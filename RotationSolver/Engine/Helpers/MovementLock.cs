using ECommons.DalamudServices;
using ECommons.GameHelpers;
using FFXIVClientStructs.FFXIV.Client.Game;
using RotationSolver.Integrations.IPC;
namespace RotationSolver.Engine.Helpers;

/// <summary>
/// When "Lock movement while casting" holds the character and when it yields (concept 03, "Bewegungssperre beim Wirken und
/// die KI von BossMod", A649-A652). The lock keeps movement from breaking a spell or a channel, never from taking the player
/// out of danger. During a spell a release costs nothing while nobody moves - BossMod's AI waits as long as its leeway allows,
/// the player moves only by hand - so it yields to every sign of danger. During a channel BossMod's AI does not know the
/// channel and walks off at once, so there the lock holds until walking becomes necessary.
/// </summary>
internal static class MovementLock
{
	/// <summary>
	/// A channel that ends upon moving: the status it keeps on the player; the party mitigation that lasts only while it runs
	/// (Passage of Arms' Arms Up - Collective Unconscious' reduction is given once by the cast and outlasts a break, its ring
	/// keeps only a regen); the party mitigations of the same job that replace it for an announced hit;
	/// whether it only fills a pause (Meditate); whether its main effect outlasts a break (Collective Unconscious); and the
	/// action that is all the channel is for, pressed as soon as the lock ends (Improvised Finish - Improvisation's regen
	/// stays after a break, its barrier needs the running dance; A1394).
	/// </summary>
	internal readonly record struct Channel(ActionID Action, StatusID Self, StatusID? Party, ActionID[] Replacements,
		bool PauseFiller, bool OutlastsBreak, Func<bool> Ticked, ActionID? Finish = null);

	// How long Arms Up lies on the party from the press on, also when the channel ends at once: 5.0 s in all 529 readings
	// of 27 logs, renewed every 3 s while the channel runs. The game's sheets name no duration.
	private const float ArmsUpSeconds = 5f;

	/// <summary>
	/// The channels of the jobs in play whose effect text says "Effect ends upon using another action or moving"
	/// (ActionTransient, xivapi v2, 07.11.2026); <c>check_channel_locks.py</c> holds the list against the game data.
	/// </summary>
	internal static readonly Channel[] Channels =
	[
		new(ActionID.PassageOfArmsPvE, StatusID.PassageOfArms, StatusID.ArmsUp, [ActionID.DivineVeilPvE, ActionID.ReprisalPvE],
			false, false, () => Service.Config.PosPassageOfArms),
		new(ActionID.CollectiveUnconsciousPvE, StatusID.CollectiveUnconscious_848, null, [], false, true,
			() => Service.Config.PosCollectiveUnconscious),
		new(ActionID.ImprovisationPvE, StatusID.Improvisation, null, [], false, false, () => Service.Config.PosImprovisation,
			ActionID.ImprovisedFinishPvE),
		new(ActionID.FlamethrowerPvE, StatusID.Flamethrower, null, [], false, false, () => Service.Config.PosFlameThrower),
		new(ActionID.MeditatePvE, StatusID.Meditate, null, [], true, false, () => Service.Config.PosMeditate),
		new(ActionID.PhantomFlurryPvE, StatusID.PhantomFlurry, null, [], false, false, () => Service.Config.PosPhantomFlurry),
		new(ActionID.ApokalypsisPvE, StatusID.Apokalypsis, null, [], false, false, () => Service.Config.PosApokalypsis),
		new(ActionID.ChelonianGatePvE, StatusID.ChelonianGate, null, [], false, false, () => Service.Config.PosChelonianGate),
	];

	/// <summary>
	/// The latest measurement in this session: the character came closer to the spot BossMod's AI steered it to while the
	/// lock held it. Then the game's lock does not stop the AI, and a channel started while the AI walks ends at once.
	/// </summary>
	internal static bool LockFailsAgainstAi { get; private set; }

	/// <summary>
	/// Whether no forbidden zone of BossMod lies on the player's spot, now or later, and the spot is inside its arena; true
	/// without BossMod. Before BossModReborn 7.5.8.40 its dash check answers, which also refuses every spot while a module
	/// forbids dashes.
	/// </summary>
	internal static bool BossModSpotSafe()
	{
		var player = Player.Object;
		if (player == null)
		{
			return true;
		}

		return DataCenter.BMRSpotActivation is { } activation ? activation == float.MaxValue : DataCenter.IsMovementDestinationSafe(player.Position);
	}

	/// <summary>
	/// The player has to leave his spot within <paramref name="window"/> seconds: a zone of BossMod on it turns active, RSR
	/// sees a hit only a step avoids (<see cref="RaiseProtection.FirstDodgeableWithin"/>), or the game shows a mechanic that
	/// may need his feet (<see cref="DataCenter.MechanicNeedsFeet"/>). The edge of BossMod's arena alone says nothing.
	/// </summary>
	internal static bool MustLeaveWithin(float window)
		=> SpotDangerIn() <= window || RaiseProtection.FirstDodgeableWithin(window) is not null || DataCenter.MechanicNeedsFeet(window, out _);

	/// <summary>
	/// Whether the lock lets go for a spell of <paramref name="castTime"/> seconds, or for what is left of one: danger on the
	/// spot, whenever it comes (<see cref="SpellDanger"/>).
	/// </summary>
	internal static bool SpellLetsGo(float castTime) => SpellDanger(castTime, out _);

	/// <summary>
	/// Whether the player can walk during a spell of <paramref name="castTime"/> seconds: the option is off or unlocked by
	/// hand, or the lock lets go because his spot is in danger.
	/// </summary>
	internal static bool LetsWalk(float castTime) => DataCenter.NoPoslock || SpellLetsGo(castTime);

	/// <summary>
	/// The earliest enemy cast landing within <paramref name="window"/> seconds that certainly reaches the player and that a
	/// step avoids (<see cref="DataCenter.CastCertainlyDodgeable"/>): a spell ending after it is broken by the step or stands
	/// in the hit. Null when none.
	/// </summary>
	internal static AnnouncedHitOnPlayer? CertainDodgeableWithin(float window)
		=> EarliestCertainDodgeable() is { } hit && hit.LandsIn <= window ? hit : null;

	/// <summary>
	/// Whether a channel must not start now: its spot turns dangerous or a gaze to turn from lands within its purpose,
	/// BossMod's AI walks and must move or was not stopped by the lock, the player walks unlocked, or the next GCD would
	/// cut its finish. Never barred: one whose effect outlasts a break, a party one before a hit within 5 s, a finish one
	/// with a member critical.
	/// </summary>
	internal static bool ChannelStartBarred(uint actionId)
	{
		foreach (var channel in Channels)
		{
			if ((uint)channel.Action != actionId)
			{
				continue;
			}

			if (channel.OutlastsBreak)
			{
				return false;
			}

			// The party's mitigation is on with the press and covers a hit within its own time even if the player walks at once.
			if (channel.Party is not null && AnnouncedPartyHitIn(out _) <= ArmsUpSeconds)
			{
				return false;
			}

			// Improvisation's regen stays after a break, and a member in the critical class needs it at once.
			if (channel.Finish is { } finish)
			{
				if (DataCenter.AnyMemberCritical())
				{
					return false;
				}

				// The next GCD ends the channel, so its finish has to fit before it.
				var gcd = DataCenter.DefaultGCDRemain;
				if (gcd > 0f && gcd <= PurposeLeft(channel, float.MaxValue) + ActionHelper.AbilityWindowFor((uint)finish))
				{
					return true;
				}
			}

			// The next step of a walking player ends it at once, unless the lock stops him for it. A party mitigation too: pressed
			// for a hit later than its own time, it would run out before the hit and be on recast.
			if (DataCenter.IsMoving && (DataCenter.NoPoslock || !channel.Ticked()))
			{
				return true;
			}

			var duration = DefensiveValues.DurationByActionId.TryGetValue(actionId, out var seconds) ? seconds : float.MaxValue;
			var window = PurposeLeft(channel, duration);
			return SpotDangerIn() <= window || CertainDodgeableWithin(window) is not null || GazeWatch.TurnDueWithin(window)
				|| (DataCenter.BMRIsNavigating && (LockFailsAgainstAi || BossModLeeway() <= 0f));
		}

		return false;
	}

	/// <summary>
	/// True while the action, by its adjusted id as the press goes out, starts a ticked channel. A pause filler is
	/// pressed only standing and never holds the player, so it counts as none.
	/// </summary>
	internal static bool IsTickedChannelPress(ActionID action)
	{
		foreach (var channel in Channels)
		{
			if (!channel.PauseFiller && channel.Ticked() && Service.GetAdjustedActionId(channel.Action) == action)
			{
				return true;
			}
		}

		return false;
	}

	/// <summary>The ticked channel running on the player, and its seconds left.</summary>
	internal static bool ActiveTickedChannel(out Channel active, out float left)
	{
		var player = Player.Object;
		foreach (var channel in Channels)
		{
			if (player != null && channel.Ticked() && player.HasStatus(true, channel.Self))
			{
				active = channel;
				left = player.StatusTime(true, channel.Self);
				return true;
			}
		}

		active = default;
		left = 0f;
		return false;
	}

	/// <summary>
	/// Whether the lock lets go during a spell: the game has its answer (the slidecast window - moving no longer breaks it,
	/// <c>CastInfo.ResponseSourceSequence</c>), BossMod moves the player (it moves mid-spell only when its goal would
	/// otherwise be out of reach), or the spot is in danger (<see cref="SpellDanger"/>).
	/// </summary>
	internal static unsafe bool CastYields(out string reason)
	{
		reason = string.Empty;
		var player = Player.Object;
		if (player == null)
		{
			return false;
		}

		var info = ((FFXIVClientStructs.FFXIV.Client.Game.Character.Character*)player.Address)->GetCastInfo();
		if (info != null && info->SourceSequence != 0 && info->ResponseSourceSequence == info->SourceSequence)
		{
			reason = "the game has the spell";
			return true;
		}

		if (DataCenter.BMRIsMoving)
		{
			reason = "BossMod moves you";
			return true;
		}

		var left = info != null ? Math.Max(0f, info->TotalCastTime - info->CurrentCastTime) : 0f;
		return SpellDanger(left, out reason);
	}

	/// <summary>Whether the lock lets go before a spell RSR is about to press: BossMod moves, or the spot is in danger.</summary>
	internal static bool PreCastYields(float castTime, out string reason)
	{
		if (DataCenter.BMRIsMoving)
		{
			reason = "BossMod moves you";
			return true;
		}

		return SpellDanger(castTime, out reason);
	}

	/// <summary>
	/// Whether the lock lets go during a channel. The player's own key in danger always does. Without BossMod's AI walking,
	/// any danger before the channel ends does - then nobody moves but by hand. With it, only once walking becomes
	/// necessary (<see cref="AiMustMove"/>); and Passage of Arms holds on while its Arms Up decides over the life of a member
	/// in the critical class at an announced party hit (<see cref="HoldsForParty"/>). Meditate holds only against the AI.
	/// </summary>
	internal static bool ChannelYields(in Channel channel, float left, out string reason)
	{
		if (DataCenter.BMRMoveRequested && Danger(left, left, out reason))
		{
			reason = "you leave: " + reason;
			return true;
		}

		if (channel.PauseFiller)
		{
			return PauseFillerYields(left, out reason);
		}

		if (!DataCenter.BMRIsNavigating)
		{
			var purpose = channel.Finish is null ? left : PurposeLeft(channel, left);
			return Danger(purpose, purpose, out reason);
		}

		return AiMustMove(PurposeLeft(channel, left), out reason) && !HoldsForParty(channel);
	}

	// How long a channel still has to stand to pay off: a party mitigation up to the announced party hit it is for, one with
	// a finish until its own animation lock lets that go, the rest for what remains of them.
	private static float PurposeLeft(in Channel channel, float left)
		=> channel.Party is not null ? Math.Min(left, AnnouncedPartyHitIn(out _))
			: channel.Finish is not null ? Math.Min(left, ActionHelper.AbilityWindowFor((uint)channel.Action))
			: left;

	// Seconds until the next announced hit on the party: BossMod's raidwide, or a listed area cast under way - a helper's
	// too (A750). The caster is that of the first such cast unless BossMod names a raidwide more than a GCD before it.
	internal static float AnnouncedPartyHitIn(out IBattleChara? caster)
	{
		caster = null;
		var raidwide = Service.Config.UseBmrTimeline && DataCenter.BMRNextRaidwideIn > 0f ? DataCenter.BMRNextRaidwideIn : float.MaxValue;
		var cast = float.MaxValue;
		var hostiles = DataCenter.AreaCasters;
		for (var i = 0; hostiles != null && i < hostiles.Count; i++)
		{
			var h = hostiles[i];
			if (h != null && h.IsCasting && OtherConfiguration.HostileCastingArea.Contains(h.CastActionId))
			{
				var lands = Math.Max(0f, h.TotalCastTime - h.CurrentCastTime);
				if (lands < cast)
				{
					cast = lands;
					caster = h;
				}
			}
		}

		if (raidwide < cast - DataCenter.DefaultGCDTotal)
		{
			caster = null;
		}

		return Math.Min(raidwide, cast);
	}

	// Meditate fills a pause in which the Samurai walks to where the fight goes on: it holds only against BossMod's AI, and
	// only while BossMod's timeline shows the pause lasting longer than the walk - never against the player's own movement.
	// Not holding is no release worth a line, so the reason stays empty then.
	private static bool PauseFillerYields(float left, out string reason)
	{
		reason = string.Empty;
		var pause = DataCenter.BMRNextDowntimeEndIn;
		if (!DataCenter.BMRIsNavigating || DataCenter.BMRMoveRequested || pause == float.MaxValue || pause <= WalkToAiDestination())
		{
			return true;
		}

		return AiMustMove(left, out reason);
	}

	// When BossMod's AI must walk: once its leeway on its own path is spent - it counts a second in reserve before every
	// landing. Where it gives none, a zone on the spot, or a hit RSR sees, before the channel ends with the walk counted in.
	private static bool AiMustMove(float left, out string reason)
	{
		if (BossModLeeway() is { } leeway)
		{
			reason = leeway <= 0f ? "BossMod's leeway on its path is spent" : string.Empty;
			return leeway <= 0f;
		}

		var horizon = left + WalkToAiDestination();
		var spot = SpotDangerIn();
		if (spot <= horizon)
		{
			reason = $"a BossMod zone on your spot turns active in {spot:F1} s";
			return true;
		}

		if (RaiseProtection.FirstDodgeableWithin(horizon) is { } hit)
		{
			reason = $"{hit.Name} lands in {hit.LandsIn:F1} s";
			return true;
		}

		reason = string.Empty;
		return false;
	}

	// How long the player may stand on BossMod's path: since 7.5.8.40 in every setting of its AI; before, only its movement
	// module reports it, as the cast limit - the classic AI leaves that unlimited, and the player's own movement keys set it
	// to zero. Null where it is not known.
	private static float? BossModLeeway()
		=> DataCenter.BMRNaviLeeway ?? (DataCenter.BMRMaxCastTime < float.MaxValue && !DataCenter.BMRMoveRequested ? DataCenter.BMRMaxCastTime : null);

	/// <summary>
	/// Seconds until BossMod's zone on the player's spot activates; float.MaxValue when the spot is safe. Where BossMod does
	/// not say it for a spot and this one is forbidden, the activation of the earliest zone anywhere. The edge of its arena alone
	/// is no zone: a module may draw the arena smaller than the floor.
	/// </summary>
	internal static float SpotDangerIn()
		=> DataCenter.BMROutsideArena ? float.MaxValue : DataCenter.BMRSpotActivation ?? (BossModSpotSafe() ? float.MaxValue : DataCenter.BMRForbiddenZonesNextActivation);

	/// <summary>
	/// Danger for a spell with <paramref name="left"/> seconds to go: any avoidable hit on the spot, whenever it lands, as the
	/// way out of a large area takes longer than what is left after a long spell - a raise of 8 s would hold the player in a
	/// circle of 8 yalms that lands at 8.3 s. A status that runs out up to a GCD after the spell counts for the same reason.
	/// </summary>
	private static bool SpellDanger(float left, out string reason)
		=> Danger(float.MaxValue, left + DataCenter.DefaultGCDTotal, out reason);

	/// <summary>
	/// True when the lock should let go because the player's spot is in danger: BossMod forbids it or draws its arena without
	/// it, a dodgeable hit lands within window seconds, or a shown mechanic may need his feet, a status among them that
	/// runs out within statusWindow. The reason names the first that applies and is empty when none does.
	/// </summary>
	private static bool Danger(float window, float statusWindow, out string reason)
	{
		if (!BossModSpotSafe())
		{
			reason = "BossMod forbids your spot";
			return true;
		}

		if (RaiseProtection.FirstDodgeableWithin(window) is { } hit)
		{
			reason = $"{hit.Name} lands in {hit.LandsIn:F1} s";
			return true;
		}

		return DataCenter.MechanicNeedsFeet(statusWindow, out reason);
	}

	// Seconds the AI needs to its destination at the speed it reads; zero when either is unknown.
	internal static float WalkToAiDestination()
	{
		var player = Player.Object;
		if (player == null || DataCenter.BMRNaviTargetPos is not { } target || DataCenter.BMRPlayerSpeed <= 0f)
		{
			return 0f;
		}

		var dx = target.X - player.Position.X;
		var dz = target.Z - player.Position.Z;
		return MathF.Sqrt((dx * dx) + (dz * dz)) / DataCenter.BMRPlayerSpeed;
	}

	// Whether staying in danger saves a member's life (A1392): he is in the critical class, the hit lands after the mitigation
	// that stays on him for a while anyway, he dies without it and lives with it, and no other party mitigation of the job
	// that is ready saves him too. Not while the player is in the critical class himself, nor for a hit not measured: the area
	// strikes the player for certain, that the few percent decide is unlikely.
	private static bool HoldsForParty(in Channel channel)
	{
		var player = Player.Object;
		if (channel.Party is not { } party || player == null || !DataCenter.AreaHitPending || player.IsInCriticalClass())
		{
			return false;
		}

		var landsIn = AnnouncedPartyHitIn(out var caster);
		if (caster == null)
		{
			return false;
		}

		foreach (var member in DataCenter.PartyMembers)
		{
			if (member != null && member.GameObjectId != player.GameObjectId && !member.IsDead
				&& member.HasStatus(true, party) && member.IsInCriticalClass() && member.StatusTime(true, party) < landsIn
				&& DataCenter.MitigationDecidesLife(caster, member, party, landsIn)
				&& !ReplacementSaves(channel, player.MaxHp, caster, member, landsIn))
			{
				return true;
			}
		}

		return false;
	}

	// Whether another party mitigation of the job, ready now, brings the member through the same hit: Divine Veil's barrier, or
	// Reprisal with an enemy in its reach from where the player walks to.
	private static bool ReplacementSaves(in Channel channel, float maxHp, IBattleChara caster, IBattleChara member, float landsIn)
	{
		foreach (var replacement in channel.Replacements)
		{
			if (ReadyNow(replacement) && (replacement != ActionID.ReprisalPvE || EnemyInReachAtGoal(replacement))
				&& DataCenter.SurvivesAreaHitWith((uint)replacement, maxHp, caster, member, landsIn))
			{
				return true;
			}
		}

		return false;
	}

	// Whether an enemy stands in the action's reach around the place BossMod's AI walks to, else around the player.
	private static bool EnemyInReachAtGoal(ActionID action)
	{
		var player = Player.Object;
		if (player == null)
		{
			return false;
		}

		var goal = DataCenter.BMRNaviTargetPos ?? player.Position;
		var reach = Service.GetSheet<Lumina.Excel.Sheets.Action>().GetRowOrDefault((uint)action)?.EffectRange ?? 0;
		foreach (var hostile in DataCenter.AllHostileTargets)
		{
			var dx = hostile.Position.X - goal.X;
			var dz = hostile.Position.Z - goal.Z;
			if (MathF.Sqrt((dx * dx) + (dz * dz)) - hostile.HitboxRadius <= reach)
			{
				return true;
			}
		}

		return false;
	}

	// Whether the game would take the action now on the player: learned, off cooldown, its cost paid.
	private static unsafe bool ReadyNow(ActionID action)
	{
		var player = Player.Object;
		var manager = ActionManager.Instance();
		return player != null && manager != null
			&& manager->GetActionStatus(ActionType.Action, (uint)Service.GetAdjustedActionId(action), player.GameObjectId) == 0;
	}

	// The earliest certain hit, once per game frame: several readers ask for it.
	private static DateTime _certainFrame;
	private static AnnouncedHitOnPlayer? _certain;

	/// <summary>
	/// Returns the enemy cast that ends first among those certain to reach the player and avoidable by a step, with the
	/// seconds left, or null. Looks at every casting enemy, helpers included; worked out once per frame.
	/// </summary>
	private static AnnouncedHitOnPlayer? EarliestCertainDodgeable()
	{
		var frame = Svc.Framework.LastUpdate;
		if (frame == _certainFrame)
		{
			return _certain;
		}

		_certainFrame = frame;
		_certain = null;
		// Every caster of the enemy side: most areas of a boss fight are cast by helpers (A750).
		var hostiles = DataCenter.CastingEnemies;
		if (hostiles == null)
		{
			return null;
		}

		for (var i = 0; i < hostiles.Count; i++)
		{
			var h = hostiles[i];
			if (h == null || !DataCenter.CastCertainlyDodgeable(h))
			{
				continue;
			}

			var left = Math.Max(0f, h.TotalCastTime - h.CurrentCastTime);
			if (_certain is not { } earlier || left < earlier.LandsIn)
			{
				_certain = new($"#{h.CastActionId} from {h.Name.TextValue}", left);
			}
		}

		return _certain;
	}

	// The trace: one line per release, and once per hold whether the character came closer to where BossMod's AI steered it.
	private static string _lastRelease = string.Empty;
	private static DateTime _steeredSince = DateTime.MinValue;
	private static DateTime _steeredUntil = DateTime.MinValue;
	private static float _wayLeft;
	private static bool _movedWhileHeld;

	/// <summary>
	/// Notes what the lock did this frame for the trace, and measures whether the game's lock stops BossMod's AI: while
	/// the lock holds, the AI steers the character to a spot and the player presses no movement key, the character comes
	/// closer to that spot - then it does not. Standing for longer than a GCD under the AI's steering says it does; the
	/// latest measurement stands. BossMod's "Movement.IsMoving" is no measure of it - a wanted movement or held casts,
	/// also while the AI does not walk -, and being pushed by an enemy is no step of the AI (concept 03, A725).
	/// <paramref name="lockWanted"/>: the lock would hold without its releases; <paramref name="held"/>: it holds.
	/// </summary>
	internal static void Note(bool lockWanted, bool held, string reason, string what)
	{
		if (held && DataCenter.BMRIsNavigating && DataCenter.BMRNaviTargetPos is { } spot && Player.Object is { } player)
		{
			var now = DateTime.UtcNow;
			var way = Vector3.Distance(player.Position, spot);
			if (_steeredSince == DateTime.MinValue)
			{
				_steeredSince = now;
			}
			else
			{
				_movedWhileHeld |= Player.IsMoving && !DataCenter.BMRMoveRequested && way < _wayLeft;
			}

			_wayLeft = way;
			_steeredUntil = now;
		}
		else if (_steeredSince != DateTime.MinValue && !held)
		{
			var seconds = (_steeredUntil - _steeredSince).TotalSeconds;
			DefenseTrace.Line($"movement lock held for {seconds:F1} s while BossMod's AI steered; the character came closer to its spot: {(_movedWhileHeld ? "yes" : "no")}");
			if (_movedWhileHeld != LockFailsAgainstAi && (_movedWhileHeld || seconds > DataCenter.DefaultGCDTotal))
			{
				LockFailsAgainstAi = _movedWhileHeld;
				DefenseTrace.Line(_movedWhileHeld
					? "the game's movement lock does not stop BossMod's AI: ticked channels wait while it walks"
					: "the game's movement lock stops BossMod's AI: ticked channels start while it walks");
			}

			_steeredSince = DateTime.MinValue;
			_movedWhileHeld = false;
		}

		var release = lockWanted && !held && reason.Length > 0 ? $"{what}: {reason}" : string.Empty;
		if (release.Length > 0 && release != _lastRelease)
		{
			DefenseTrace.Line($"movement lock yields during {release}; spot {(BossModSpotSafe() ? "safe" : "forbidden")} by BossMod");
		}

		_lastRelease = release;
	}
}
