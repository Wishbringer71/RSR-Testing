using ECommons.DalamudServices;
using ECommons.GameHelpers;
using ECommons.Hooks;
using ECommons.Hooks.ActionEffectTypes;
namespace RotationSolver.Engine.Helpers;

/// <summary>
/// When a status that damages every action - Pyretic, Causality - will land on the player: from the enemy casts whose
/// landing has laid one on a party member before, learned in play, and from BossModReborn's imminent special mode
/// (concept 03, "Status, unter denen nicht gehandelt werden soll", A439). That mode, "Stop everything!", is given from the
/// status that announces it on, with the moment from which acting does harm; until then the player acts (A1283).
/// </summary>
/// <remarks>
/// The status is no warning: it comes with the hit, and an action still under way at that moment takes its damage at
/// once. "Heißes Herz" (#43322) killed the player that way while a Slipstream begun 0.8 s before the landing was still
/// casting (26.10.2026), and six minutes earlier a party member - whose landing would have taught it. <see cref="NoCastingStatusHelper"/>
/// reads the statuses the player carries; this adds the time before one lies. Recognition only: the press gate, the
/// cast check, the cast cancel and the auto-attack hold decide with <see cref="WouldMeetLanding"/>.
/// </remarks>
internal static class ActionPenaltyWatch
{
	// A cast of a learned action: when its bar ends, when it was last seen, whether its landing reaches the player, and its
	// target as the cast bar shows it - only on him, or on everybody hit where it is the caster itself, can a landing show
	// that the action no longer lays the status (concept 13, "Stufe 4", 4c).
	private readonly record struct Cast(uint Action, DateTime EndsAt, DateTime SeenAt, bool ReachesPlayer, ulong Target);

	private static readonly Dictionary<ulong, Cast> _casting = [];
	// Casts whose bar has ended and whose landing has not been seen yet: the effect comes after the bar, and in between
	// nothing on the enemy shows it. Kept until the landing is seen, or for a GCD after the bar if it never comes.
	private static readonly Dictionary<ulong, Cast> _landing = [];
	private static readonly HashSet<ulong> _seen = [];
	private static readonly List<ulong> _gone = [];
	// The party members the landing just read damaged and would have laid the status on.
	private static readonly List<ulong> _struck = [];
	private static DateTime _tracedLanding = DateTime.MinValue;

	/// <summary>The enemy actions learned to lay such a status, as of this update.</summary>
	internal static int LearnedCount
	{
		get
		{
			lock (OtherConfiguration.ActionPenaltyGate)
			{
				return OtherConfiguration.ActionPenaltyCasts.Count;
			}
		}
	}

	/// <summary>Of <see cref="LearnedCount"/>, the actions a game version refuted: they hold no spells (concept 13, "Stufe 4", 4c).</summary>
	internal static int RefutedCount
	{
		get
		{
			lock (OtherConfiguration.ActionPenaltyGate)
			{
				var refuted = 0;
				foreach (var action in OtherConfiguration.ActionPenaltyCasts.Keys)
				{
					refuted += SightingRules.IsRefuted(OtherConfiguration.ActionPenaltySightings, action) ? 1 : 0;
				}

				return refuted;
			}
		}
	}

	/// <summary>
	/// Follows, once per update in combat, the casts of learned actions by every enemy-side figure, helpers included,
	/// and keeps an ended cast up to a GCD until its landing is seen. Skips actions whose status the player took off
	/// the list and those the game version refuted; out of combat it forgets all casts.
	/// </summary>
	internal static void Update()
	{
		// Read once per update, so the end of a carried status is seen whether or not anything is about to be pressed.
		_ = NoCastingStatusHelper.Stop;
		var player = Player.Object;
		if (player == null || !DataCenter.InCombat)
		{
			Clear();
			return;
		}

		var now = DateTime.UtcNow;
		_seen.Clear();
		lock (OtherConfiguration.ActionPenaltyGate)
		{
			if (OtherConfiguration.ActionPenaltyCasts.Count > 0)
			{
				foreach (var obj in Svc.Objects)
				{
					// A learned action the running game version refuted holds nothing until it lays the status again (concept 13,
					// "Stufe 4", 4c).
					// A1028: the whole table holds figures without cast info (A291) - read only those that carry it.
					if (obj is not IBattleChara caster || !caster.HasNativeState() || !caster.IsCasting || !caster.IsEnemySideFigure()
						|| !OtherConfiguration.ActionPenaltyCasts.TryGetValue(caster.CastActionId, out var status)
						|| NoCastingStatusHelper.TakenOffTheList(status)
						|| SightingRules.IsRefuted(OtherConfiguration.ActionPenaltySightings, caster.CastActionId))
					{
						continue;
					}

					var reaches = caster.CastTargetObjectId == player.GameObjectId || DataCenter.CastReachesPlayer(caster);
					_casting[caster.GameObjectId] = new Cast(caster.CastActionId,
						now.AddSeconds(Math.Max(0f, caster.TotalCastTime - caster.CurrentCastTime)), now, reaches, caster.CastTargetObjectId);
					_ = _seen.Add(caster.GameObjectId);
				}
			}
		}

		// A bar gone at least one update before its end was stopped - interrupted, or its caster died - and lands nothing.
		// One gone at its end waits for the landing, which comes after the bar; a cast stopped there cannot be told from
		// one whose effect is late, and the wait is a GCD at most.
		_gone.Clear();
		foreach (var (caster, cast) in _casting)
		{
			if (!_seen.Contains(caster))
			{
				_gone.Add(caster);
				if (now + (now - cast.SeenAt) >= cast.EndsAt)
				{
					_landing[caster] = cast;
				}
			}
		}

		foreach (var caster in _gone)
		{
			_ = _casting.Remove(caster);
		}

		_gone.Clear();
		foreach (var (caster, cast) in _landing)
		{
			if (now > cast.EndsAt.AddSeconds(DataCenter.DefaultGCDTotal))
			{
				_gone.Add(caster);
			}
		}

		foreach (var caster in _gone)
		{
			_ = _landing.Remove(caster);
		}
	}

	/// <summary>
	/// An enemy action's landing: it resolves the wait for it; if it laid a status that damages every action on a party
	/// member, the action is learned; and if a learned action hit its target, a party member, or as an area around its
	/// caster any member, without laying it on anyone, that is counted towards refuting it (concept 13, "Stufe 4", 4c).
	/// </summary>
	internal static void ObserveLanding(ActionEffectSet set)
	{
		if (set.Action is not { } action || action.GetActionCate() == ActionCate.Autoattack)
		{
			return;
		}

		// The cast this landing ends, by the same caster: its target, as the cast bar showed it. The landing can come before
		// the bar is seen gone.
		var sourceId = set.Source?.GameObjectId ?? 0;
		var castTarget = 0ul;
		if (sourceId != 0 && _casting.TryGetValue(sourceId, out var running) && running.Action == action.RowId)
		{
			castTarget = running.Target;
		}

		_gone.Clear();
		foreach (var (caster, cast) in _landing)
		{
			if (cast.Action == action.RowId && (sourceId == 0 || caster == sourceId))
			{
				_gone.Add(caster);
				if (caster == sourceId)
				{
					castTarget = cast.Target;
				}
			}
		}

		foreach (var caster in _gone)
		{
			_ = _landing.Remove(caster);
		}

		var player = Player.Object;
		if (player == null)
		{
			return;
		}

		// A cast at a player shows it on him alone; one at the caster itself, an area around it, on everybody it damages.
		var around = castTarget != 0 && castTarget == sourceId;
		var laid = 0u;
		var laidOutside = false;
		_struck.Clear();
		foreach (var effect in set.TargetEffects)
		{
			var onParty = effect.TargetID == player.GameObjectId;
			foreach (var member in DataCenter.PartyMembers)
			{
				onParty |= member != null && member.GameObjectId == effect.TargetID;
			}

			var isTarget = onParty && castTarget != 0 && (around || effect.TargetID == castTarget);
			var targetHit = false;
			var targetUnclear = false;
			effect.ForEach(entry =>
			{
				if (entry.type == ActionEffectType.ApplyStatusEffectTarget && entry.value != 0
					&& NoCastingStatusHelper.DamagesEveryAction(entry.value) && !NoCastingStatusHelper.TakenOffTheList(entry.value))
				{
					laid = onParty ? entry.value : laid;
					laidOutside |= !onParty;
				}
				else if (isTarget && entry.type is ActionEffectType.Damage or ActionEffectType.BlockedDamage or ActionEffectType.ParriedDamage)
				{
					targetHit = true;
				}
				// A status resisted or without effect, an invulnerable or missed target: the landing does not say whether
				// the action still lays the status.
				else if (isTarget && entry.type is ActionEffectType.FullResistStatus or ActionEffectType.FullResistStatus2
					or ActionEffectType.StatusNoEffect or ActionEffectType.Invulnerable or ActionEffectType.PartialInvulnerable
					or ActionEffectType.FullResist or ActionEffectType.Miss)
				{
					targetUnclear = true;
				}
			});

			if (targetHit && !targetUnclear)
			{
				_struck.Add(effect.TargetID);
			}
		}

		if (laid != 0)
		{
			Learn(action, laid);
			return;
		}

		// On anybody outside the party it shows as well that the action still lays it.
		if (_struck.Count > 0 && !laidOutside)
		{
			SeenWithout(action);
		}
	}

	/// <summary>
	/// Stores that an enemy action lays a status that damages every action, and notes the sighting for the current game
	/// version, which lifts an earlier refutation. The trace names only a new or changed entry and a lifted refutation.
	/// </summary>
	private static void Learn(Lumina.Excel.Sheets.Action action, uint status)
	{
		var game = OtherConfiguration.GameVersion;
		bool known, lifted;
		lock (OtherConfiguration.ActionPenaltyGate)
		{
			var learned = OtherConfiguration.ActionPenaltyCasts.TryGetValue(action.RowId, out var was);
			known = learned && was == status;
			if (!known)
			{
				OtherConfiguration.ActionPenaltyCasts[action.RowId] = status;
			}

			lifted = SightingRules.SeenWith(OtherConfiguration.ActionPenaltySightings, action.RowId, learned, game);
		}

		_ = OtherConfiguration.SaveActionPenaltySightings();
		if (lifted)
		{
			DefenseTrace.Line($"{action.Name.ToString()} #{action.RowId} laid status #{status} again: no longer refuted"
				+ " - no action under way when it lands from now on");
		}

		if (known)
		{
			return;
		}

		_ = OtherConfiguration.SaveActionPenaltyCasts();
		DefenseTrace.Line($"learned: {action.Name.ToString()} #{action.RowId} lays status #{status}, which damages every action"
			+ " - no action under way when it lands from now on");
	}

	// A learned action landed with damage on those it would lay the status on (_struck) and laid it on nobody. One who
	// carried it already says nothing; nor does a landing in a game version that cannot be read.
	private static void SeenWithout(Lumina.Excel.Sheets.Action action)
	{
		var game = OtherConfiguration.GameVersion;
		uint status;
		lock (OtherConfiguration.ActionPenaltyGate)
		{
			if (game == null || !OtherConfiguration.ActionPenaltyCasts.TryGetValue(action.RowId, out status))
			{
				return;
			}
		}

		var shows = false;
		foreach (var id in _struck)
		{
			shows |= Svc.Objects.SearchById(id) is not IBattleChara member || !member.HasStatus(false, (StatusID)status);
		}

		if (!shows)
		{
			return;
		}

		bool refuted;
		Sighting? sighting;
		lock (OtherConfiguration.ActionPenaltyGate)
		{
			refuted = SightingRules.SeenWithout(OtherConfiguration.ActionPenaltySightings, action.RowId, game);
			sighting = OtherConfiguration.ActionPenaltySightings.GetValueOrDefault(action.RowId);
		}

		if (sighting == null || sighting.Game != game)
		{
			return;
		}

		_ = OtherConfiguration.SaveActionPenaltySightings();
		DefenseTrace.Line($"{action.Name.ToString()} #{action.RowId} hit its target without status #{status}: {sighting.Without} landing(s) without it since the last"
			+ $" version with it, {sighting.With} with it in game version {game}, {sighting.Before} with it before"
			+ (refuted ? " - refuted: it holds no spells until it lays the status again" : string.Empty));
	}

	/// <summary>
	/// Seconds until acting does harm: the earliest landing on the player of a status that damages every action (0 while a
	/// cast has ended and its landing has not been seen), a status he carries, or BossModReborn's "Stop everything!";
	/// <see cref="float.MaxValue"/> when none is coming.
	/// </summary>
	internal static float LandsOnPlayerIn()
	{
		var now = DateTime.UtcNow;
		var best = float.MaxValue;
		foreach (var cast in _casting.Values)
		{
			if (cast.ReachesPlayer)
			{
				best = Math.Min(best, Math.Max(0f, (float)(cast.EndsAt - now).TotalSeconds));
			}
		}

		foreach (var cast in _landing.Values)
		{
			if (cast.ReachesPlayer)
			{
				best = 0f;
			}
		}

		return Math.Min(best, Math.Min(StopIn(), NoCastingStatusHelper.Stop.Window));
	}

	/// <summary>
	/// Seconds until acting does harm: under a status the player carries (<see cref="NoCastingStatusHelper.Stop"/>) or under
	/// BossModReborn's "Stop everything!", whichever is sooner; <see cref="float.MaxValue"/> for neither.
	/// </summary>
	private static float StopIn() => Math.Min(NoCastingStatusHelper.Stop.Harm, StopModeIn());

	/// <summary>
	/// Seconds until acting does harm under BossModReborn's "Stop everything!"; 0 once that moment has passed or cannot be
	/// read while the mode is given; <see cref="float.MaxValue"/> without the mode (A1283).
	/// </summary>
	private static float StopModeIn()
	{
		if (DataCenter.BMRSpecialModeType != SpecialMode.Pyretic)
		{
			return float.MaxValue;
		}

		// A passed moment arrives as "none" (BossModUpdater.NormalizeTimer), and so does an unreadable one.
		return DataCenter.BMRSpecialModeIn < float.MaxValue ? Math.Max(0f, DataCenter.BMRSpecialModeIn) : 0f;
	}

	/// <summary>
	/// Whether an action that takes <paramref name="castTime"/> seconds, pressed now, would still be under way when acting
	/// does harm - with the measured time a press needs to reach the server before its snapshot. At the end of a carried
	/// status or of BossModReborn's "Stop everything!" the state at that moment counts, not the press - an action that
	/// landed 0.09 s before set an Acceleration Bomb off - so there it is under way for its animation lock too.
	/// </summary>
	/// <param name="castTime">The cast time, or what is left of it; 0 for an action without a cast and an auto-attack.</param>
	/// <param name="actionId">The action, for its own animation lock; 0 for the general one.</param>
	/// <param name="running">A cast already running: its lock does not count, so a wavering round trip breaks none that fitted.</param>
	internal static bool WouldMeetLanding(float castTime, uint actionId = 0, bool running = false)
	{
		var landsIn = LandsOnPlayerIn();
		if (landsIn == float.MaxValue)
		{
			return false;
		}

		var sent = castTime + Math.Max(0f, TankbusterForecast.RoundTrip);
		return sent >= landsIn
			|| (!running && sent + ActionHelper.AbilityWindowFor(castTime > 0f ? 0 : actionId) >= StopIn());
	}

	/// <summary>One trace line per coming landing, when a press, a cast or an auto-attack is held for it.</summary>
	internal static void NoteHold(string what)
	{
		var landsIn = LandsOnPlayerIn();
		if (landsIn == float.MaxValue)
		{
			return;
		}

		// A989: the landing only after "none" is out - DateTime.UtcNow.AddSeconds(float.MaxValue) throws.
		var landing = DateTime.UtcNow.AddSeconds(landsIn);
		if (Math.Abs((landing - _tracedLanding).TotalSeconds) < DataCenter.DefaultGCDTotal)
		{
			return;
		}

		_tracedLanding = landing;
		DefenseTrace.Line((StopModeIn() <= landsIn ? "held for BossMod's stop mode"
				: Math.Min(StopIn(), NoCastingStatusHelper.Stop.Window) <= landsIn ? "held for a status you carry"
				: "held for a status that damages every action")
			+ $": {what}, it lands in {landsIn:F1} s"
			+ $" (round trip {Math.Max(0f, TankbusterForecast.RoundTrip):F2} s)");
	}

	/// <summary>Forgets the casts and awaited landings being watched; what was learned stays.</summary>
	internal static void Clear()
	{
		_casting.Clear();
		_landing.Clear();
	}
}
