using Dalamud.Game.ClientState.Objects.SubKinds;
using ECommons.DalamudServices;
using ECommons.GameHelpers;

namespace RotationSolver.Engine.Helpers;

/// <summary>
/// Decides which enemies stay out of a deep dungeon fight: a sleeping one is spared by RSR's areas and attacked only
/// when no awake enemy is left, whoever slept it, unless it is fought. Follows the player's sleeps, party hits and
/// fought enemies, so one just pressed, just hit or woken is not slept; SleepInterruptWatch learns which kinds can
/// sleep.
/// </summary>
internal static class DeepDungeonCrowd
{
	private static ulong _pendingId;
	private static DateTime _pendingUntil = DateTime.MinValue;
	private static ulong _chosenTraced;
	private static readonly HashSet<ulong> _keptOutTraced = [];
	private static readonly HashSet<(uint Action, ulong Enemy)> _waitTraced = [];
	private static uint _territory;

	// G7 (A991): the enemies a sleep of RSR's landed on, with when and how much sleep it had at the last look.
	private static readonly Dictionary<ulong, (DateTime At, float Left)> _landed = [];
	private static readonly List<(ulong Id, float Left)> _judged = [];

	// A1032: the sleep of the player's on each enemy at the last frame - a landing is a sleep that appears or grows.
	private static readonly Dictionary<ulong, float> _ownSleep = [];
	private static readonly List<ulong> _ownSleepGone = [];

	// G7 (A994): enemies whose sleep of RSR's broke in this fight, when a party member last hit each enemy, and which were
	// traced as hit. The hits arrive with the game's action packets, the reads come from the rotation - one lock.
	private static readonly HashSet<ulong> _woken = [], _hitTraced = [];
	private static readonly Dictionary<ulong, long> _partyHitAt = [];
	private static readonly object _partyHitLock = new();

	// A992: the enemy the rule chose last for its sleep, until the sleep lands or the fight ends.
	private static ulong _ruleAim;

	/// <summary>The sleeping enemies of this frame's list build, kept out of the targets (G4) and renewed (G5).</summary>
	internal static List<IBattleChara> Sleepers { get; set; } = [];

	/// <summary>Whether the rule may put enemies to sleep here: the option is on, a deep dungeon, not PvP.</summary>
	internal static bool Enabled => Service.Config.DeepDungeonSleepAdds && DataCenter.IsInDeepDungeons && !DataCenter.IsPvP;

	private static readonly HashSet<ulong> _party = [];
	private static readonly HashSet<ulong> _fought = [];

	/// <summary>
	/// Notes, once a frame before the lists are built, who belongs to the party and which enemies are fought: every
	/// party tank's target and the player's, except one the rule chose to sleep or one asleep by him. Also follows the
	/// player's own sleeps and forgets the fight's marks out of combat. Only in a deep dungeon with the sleep option
	/// on.
	/// </summary>
	internal static void Update(List<IBattleChara> allTargets)
	{
		_party.Clear();
		_fought.Clear();
		if (!Enabled || Player.Object is not { } player)
		{
			return;
		}

		if (!DataCenter.InCombat)
		{
			// _ownSleep is not cleared here: emptied each frame out of combat, a sleep lying there would land anew every frame.
			// It drops an enemy whose sleep is gone (NoteOwnSleeps).
			_landed.Clear();
			_woken.Clear();
			_hitTraced.Clear();
			_ruleAim = 0;
			lock (_partyHitLock)
			{
				_partyHitAt.Clear();
			}
		}

		// A1008, A1032: the landing of the player's sleep, on whichever enemy it lies - fought or not, pressed by the rule, by
		// the stop of a cast or by hand, on whatever id: until A1032 only the id of the last press was watched, and on
		// 07.12.2026 two landings went unseen, so G7 marked nothing.
		NoteOwnSleeps(allTargets);
		NoteSleepCast(player);

		_ = _party.Add(player.GameObjectId);
		// A992: not what RSR targeted for the sleep itself - before each press it targets the next action's target, and the
		// chosen enemy counted as fought in the next frame, so the choice flipped every frame -, nor a sleeper of RSR's.
		if (player.TargetObjectId != 0 && player.TargetObjectId != _ruleAim && !_landed.ContainsKey(player.TargetObjectId))
		{
			_ = _fought.Add(player.TargetObjectId);
		}

		foreach (var member in allTargets)
		{
			if (member == null || !member.IsParty())
			{
				continue;
			}

			_ = _party.Add(member.GameObjectId);
			if (member.TargetObjectId != 0 && member.IsJobCategory(JobRole.Tank))
			{
				_ = _fought.Add(member.TargetObjectId);
			}
		}
	}

	/// <summary>Whether <paramref name="enemy"/> attacks the party: its target is the player or a party member.</summary>
	internal static bool AttacksParty(IBattleChara enemy) => enemy.TargetObjectId != 0 && _party.Contains(enemy.TargetObjectId);

	/// <summary>
	/// True while enemy is fought: a party tank's target or the player's, except one the rule itself chose to sleep or
	/// one his own sleep lies on. Always false while the sleep option is off or outside a deep dungeon.
	/// </summary>
	internal static bool IsFought(IBattleChara enemy) => _fought.Contains(enemy.GameObjectId);

	/// <summary>
	/// Whether <paramref name="enemy"/> sleeps while the option is on in a deep dungeon: no area of RSR's may hit it, and it
	/// is attacked only when no awake enemy is left. Not one that is fought: slept along, it stays the target and the next
	/// attack wakes it (A836).
	/// </summary>
	internal static bool IsHeldAsleep(IBattleChara enemy)
	{
		return Enabled && !IsFought(enemy) && enemy.HasStatus(false, StatusID.Sleep);
	}

	/// <summary>
	/// Whether a sleep was just pressed on <paramref name="enemy"/> and its status cannot show yet, or the player casts one on
	/// it now (A1032: by hand or queued, a cast RSR's press did not record).
	/// </summary>
	internal static bool IsPending(IBattleChara enemy)
	{
		return (enemy.GameObjectId == _pendingId && DateTime.UtcNow <= _pendingUntil)
			|| (Player.Object is { IsCasting: true } player && player.CastTargetObjectId == enemy.GameObjectId
				&& SleepInterruptWatch.IsSleepAction(player.CastActionId));
	}

	/// <summary>
	/// A sleep was pressed on <paramref name="targetId"/> through RSR - by the rule, by the stop of a cast or as a
	/// press of the player's that RSR intercepted (one the game carries out without RSR: NoteSleepCast): held as pending
	/// for its cast time and one GCD, the time its status needs to show, so the next GCD does not choose the enemy again.
	/// Called from <c>BaseAction.Use</c>.
	/// </summary>
	internal static void RecordPress(uint actionId, ulong targetId, float castTime)
	{
		if (!SleepInterruptWatch.IsSleepAction(actionId))
		{
			return;
		}

		_pendingId = targetId;
		_pendingUntil = DateTime.UtcNow.AddSeconds(castTime + DataCenter.DefaultGCDTotal);
		if (Enabled && Svc.Objects.SearchById(targetId) is IBattleChara enemy)
		{
			DefenseTrace.Line($"deep dungeon: sleep pressed on {enemy.Name.TextValue} (kind {enemy.BaseId})");
		}
	}

	/// <summary>
	/// A1032: each enemy a sleep of the player's lies on - a sleep that appeared since the last frame or grew longer (a
	/// renewal) landed: traced, held for G7, and the pending press on it ends. Once a frame from <see cref="Update"/>.
	/// </summary>
	private static void NoteOwnSleeps(List<IBattleChara> allTargets)
	{
		_ownSleepGone.Clear();
		foreach (var id in _ownSleep.Keys)
		{
			_ownSleepGone.Add(id);
		}

		foreach (var enemy in allTargets)
		{
			// The status first: it reads the figure's own array; whether it is an enemy asks the game.
			if (enemy == null || enemy.IsDead || enemy.StatusTime(true, StatusID.Sleep) is var left && left <= 0f || !enemy.IsEnemy())
			{
				continue;
			}

			var id = enemy.GameObjectId;
			_ = _ownSleepGone.Remove(id);
			var before = _ownSleep.TryGetValue(id, out var seen) ? seen : 0f;
			_ownSleep[id] = left;
			if (before > 0f && left <= before + AnimationLockTweak.MeanFrameTime)
			{
				continue;
			}

			if (id == _pendingId)
			{
				_pendingId = 0;
				_ruleAim = 0;
			}

			_chosenTraced = 0;
			_landed[id] = (DateTime.UtcNow, left);
			DefenseTrace.Line($"deep dungeon: sleep landed on {enemy.Name.TextValue} (kind {enemy.BaseId})");
		}

		foreach (var id in _ownSleepGone)
		{
			_ = _ownSleep.Remove(id);
		}
	}

	/// <summary>
	/// Concept 23, "Nachsteuerung": a sleep the player casts holds its enemy as pressed until one GCD after the cast
	/// ends, the time its status needs to show, so the next GCD does not choose that enemy again. A cast no press of
	/// RSR's recorded - the game carried the press out without RSR - is traced here, since <see cref="RecordPress"/>
	/// never saw it. Once a frame from <see cref="Update"/>.
	/// </summary>
	private static void NoteSleepCast(IPlayerCharacter player)
	{
		var target = player.CastTargetObjectId;
		if (!player.IsCasting || target == 0 || !SleepInterruptWatch.IsSleepAction(player.CastActionId))
		{
			return;
		}

		var now = DateTime.UtcNow;
		if (target != _pendingId || now > _pendingUntil)
		{
			_pendingId = target;
			if (Svc.Objects.SearchById(target) is IBattleChara enemy)
			{
				DefenseTrace.Line($"deep dungeon: sleep cast without RSR on {enemy.Name.TextValue} (kind {enemy.BaseId})");
			}
		}

		var until = now.AddSeconds(DataCenter.DefaultGCDTotal);
		if (until > _pendingUntil)
		{
			_pendingUntil = until;
		}
	}

	/// <summary>
	/// Concept 23, "Selbstkontrolle des Schlafs" (G7, A994): each enemy a sleep of RSR's landed
	/// on, once its sleep ends. Ended with sleep left - something woke it -, the enemy counts as fought on purpose until the
	/// fight ends and is not put to sleep again. A sleep that ran out marks nothing.
	/// </summary>
	internal static void JudgeSleeps()
	{
		if (_landed.Count == 0)
		{
			return;
		}

		_judged.Clear();
		foreach (var (id, (at, left)) in _landed)
		{
			if (Svc.Objects.SearchById(id) is not IBattleChara enemy || enemy.IsDead)
			{
				_judged.Add((id, -1f));
				continue;
			}

			var now = enemy.StatusTime(false, StatusID.Sleep);
			_judged.Add((id, now > 0f ? now : 0f));
			if (now > 0f || left <= AnimationLockTweak.MeanFrameTime)
			{
				continue;
			}

			_ = _woken.Add(id);
			DefenseTrace.Line($"deep dungeon: sleep broken on {enemy.Name.TextValue} (kind {enemy.BaseId}) after "
				+ $"{(DateTime.UtcNow - at).TotalSeconds:F1} s - not slept again in this fight");
		}

		foreach (var (id, left) in _judged)
		{
			if (left <= 0f)
			{
				_ = _landed.Remove(id);
			}
			else
			{
				_landed[id] = (_landed[id].At, left);
			}
		}
	}

	/// <summary>
	/// A party member's action hit enemies with damage (every set, from any source, before the Watcher's filters): when,
	/// per enemy. The player's own hits do not count - RSR's areas spare held sleepers. Only in a deep dungeon with the
	/// sleep option on.
	/// </summary>
	internal static void ObservePartyHit(ECommons.Hooks.ActionEffectTypes.ActionEffectSet set, ulong playerId)
	{
		// Review A1001: a member's pet or companion counts as the member - its hit wakes as well.
		if (!Enabled || set.Source is not { } source || source.GameObjectId == playerId
			|| !(_party.Contains(source.GameObjectId) || _party.Contains(source.OwnerId)))
		{
			return;
		}

		var now = Environment.TickCount64;
		lock (_partyHitLock)
		{
			foreach (var effect in set.TargetEffects)
			{
				// Damage as RSR reads it everywhere, blocked and parried included (ActionEffectReading.IsDamage, A1002).
				if (effect.GetSpecificTypeEffect(ECommons.Hooks.ActionEffectTypes.ActionEffectType.Damage, out _)
					|| effect.GetSpecificTypeEffect(ECommons.Hooks.ActionEffectTypes.ActionEffectType.BlockedDamage, out _)
					|| effect.GetSpecificTypeEffect(ECommons.Hooks.ActionEffectTypes.ActionEffectType.ParriedDamage, out _))
				{
					_partyHitAt[effect.TargetID] = now;
				}
			}
		}
	}

	/// <summary>
	/// G7 (A994): whether <paramref name="enemy"/> is not to be put to sleep - a party member hit it within the last GCD
	/// length (the beat in which a tank's areas hit the same enemies again; its next hit would wake it), or a sleep of
	/// RSR's on it broke before its counter ran out in this fight. Traced once per enemy and fight.
	/// </summary>
	internal static bool NotToSleep(IBattleChara enemy)
	{
		var id = enemy.GameObjectId;
		if (_woken.Contains(id))
		{
			return true;
		}

		long at;
		lock (_partyHitLock)
		{
			if (!_partyHitAt.TryGetValue(id, out at))
			{
				return false;
			}
		}

		var ago = (float)TimeSpan.FromMilliseconds(Environment.TickCount64 - at).TotalSeconds;
		if (ago > DataCenter.DefaultGCDTotal)
		{
			return false;
		}

		if (_hitTraced.Add(id))
		{
			DefenseTrace.Line($"deep dungeon: {enemy.Name.TextValue} (kind {enemy.BaseId}) not slept - hit by the party {ago:F1} s ago");
		}

		return true;
	}

	/// <summary>
	/// Remembers enemy as the one the rule chose sleep for, so that targeting it for the sleep does not count as
	/// fighting it; traced once per enemy chosen in a row.
	/// </summary>
	internal static void NoteChosen(IBattleChara enemy, IBaseAction sleep, string why)
	{
		_ruleAim = enemy.GameObjectId;
		if (enemy.GameObjectId == _chosenTraced)
		{
			return;
		}

		_chosenTraced = enemy.GameObjectId;
		DefenseTrace.Line($"deep dungeon: sleep chosen for {enemy.Name.TextValue} (kind {enemy.BaseId}) with {sleep.Name}: {why}");
	}

	/// <summary>
	/// A heal or attack of <paramref name="actionId"/> waits because it would reach <paramref name="enemy"/>, not fighting
	/// yet. Traced once per action, enemy and floor.
	/// </summary>
	internal static void TraceWait(uint actionId, IBattleChara enemy)
	{
		if (!DataCenter.IsInDeepDungeons)
		{
			return;
		}

		NewFloor();
		if (!_waitTraced.Add((actionId, enemy.GameObjectId)))
		{
			return;
		}

		DefenseTrace.Line($"deep dungeon: {(ActionID)actionId} waits - it would reach {enemy.Name.TextValue} (kind {enemy.BaseId}), not fighting yet");
	}

	/// <summary>
	/// Whether, in a deep dungeon fight with "Deep dungeons: damage doesn't pull new enemies" on, <paramref name="enemy"/>
	/// is not fighting yet and so no new target; traced once per enemy and floor.
	/// </summary>
	internal static bool KeepsOut(IBattleChara enemy)
	{
		if (!DataCenter.InCombat || !DataCenter.IsInDeepDungeons || !Service.Config.DeepDungeonNoPullDamage
			|| !DataCenter.NotFightingYet(enemy))
		{
			return false;
		}

		NewFloor();
		if (_keptOutTraced.Add(enemy.GameObjectId))
		{
			DefenseTrace.Line($"deep dungeon: {enemy.Name.TextValue} (kind {enemy.BaseId}) is not a new target - not fighting yet");
		}

		return true;
	}

	// Each floor is its own territory; what was traced on the last one is let go.
	private static void NewFloor()
	{
		var territory = DataCenter.TerritoryID;
		if (territory != _territory)
		{
			_territory = territory;
			_keptOutTraced.Clear();
			_waitTraced.Clear();
		}
	}

	/// <summary>Whether a party member is in the heal chain's critical class: a heal that also deals damage does not wait then.</summary>
	internal static bool PartyInDanger()
	{
		foreach (var member in DataCenter.PartyMembers)
		{
			if (member != null && !member.IsDead && member.MaxHp > 0 && member.IsInCriticalClass())
			{
				return true;
			}
		}

		return false;
	}

	/// <summary>Whether <paramref name="enemy"/> carries damage over time from anyone: its next tick would wake it.</summary>
	internal static bool TakesDamageOverTime(IBattleChara enemy)
	{
		return StatusHelper.Carries(enemy, static id => StatusHelper.IsDamageOverTime([(StatusID)id]));
	}
}
