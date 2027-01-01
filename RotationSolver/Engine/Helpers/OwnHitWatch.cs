using ECommons.ExcelServices;
using System.Collections.Concurrent;
using ECommons.Hooks.ActionEffectTypes;

namespace RotationSolver.Engine.Helpers;

/// <summary>
/// What the player's own hits show: the damage one point of potency deals, and - for spells whose effect text says they do
/// nothing to an enemy of higher level, and for the states the player's spells put on - which enemy kinds they do nothing
/// to (concept 01, "Blaumagier", "Wert statt Reihenfolge", A507).
/// </summary>
/// <remarks>
/// <para>Damage per potency: a rule that weighs a fixed amount (1000 Needles' 1,000 points) or a share of an enemy's health
/// (Launcher) against a filler spell needs the filler's damage in points, and that depends on level, gear, level sync,
/// party buffs and Basic Instinct. Measured, it follows all of them. Counted are spells whose effect text states exactly one
/// potency and no condition, on their main target - the first enemy, which takes the full potency. The figure is the sum of
/// damage over the sum of potency since the job, the level or the area last changed; critical and direct hits and the buffs a
/// filler would fall under are in it, which is what the comparison needs.</para>
///
/// <para>Immunity: an enemy kind (its base id) that a spell of the fixed-or-lethal class hit without damage, without a
/// status and without a miss does nothing to that class; a miss is the spell's low chance and says nothing. A state the game
/// reports as fully resisted (effect types 52 and 55) is resisted by the kind. Both are kept for the session: the learned
/// tables on disk carry revisions and quarantine (concept 13), and an error here costs one spell per kind and session.</para>
///
/// <para>Recognition only: no option and no threshold. The readers decide what a figure is worth.</para>
/// </remarks>
internal static class OwnHitWatch
{
	private static readonly object _gate = new();
	private static (Job Job, int Level, uint Territory) _measuredAt;
	private static double _damage;
	private static double _potency;
	private static double _weakDamage;
	private static double _weakPotency;
	private static bool _weakTraced;

	private static readonly ConcurrentDictionary<(uint Kind, CarnivaleControl By), byte> _flatImmuneKinds = new();
	private static readonly ConcurrentDictionary<(uint Kind, uint Status), byte> _resistedStates = new();
	private static readonly ConcurrentDictionary<(ulong Target, uint Action), (bool Applied, DateTime At)> _lastLanded = new();
	private static readonly ConcurrentDictionary<uint, bool> _undeadKinds = new();

	// What a measure of the own damage holds for. Without the job, a change of job at the same level in the same area would add
	// the new job's hits to the sums of the one before (concept 01, "Wert statt Reihenfolge").
	private static (Job Job, int Level, uint Territory) MeasuredFor => (DataCenter.Job, DataCenter.PlayerSyncedLevel(), DataCenter.TerritoryID);

	/// <summary>
	/// The damage one point of potency has dealt on the main target, over the player's plain hits since the job, the level or the area
	/// last changed; NaN when none has been measured there yet.
	/// </summary>
	public static float DamagePerPotency
	{
		get
		{
			lock (_gate)
			{
				return _potency > 0d && _measuredAt == MeasuredFor
					? (float)(_damage / _potency)
					: float.NaN;
			}
		}
	}

	/// <summary>
	/// Until a weak hit beside a plain one has been measured: a weakness doubles the damage of its element (Blue Academy,
	/// "Basics", a community source; the sheets state no figure). Concept 22, "Schwäche und Immunität der Stufe", A647.
	/// </summary>
	private const float AssumedWeaknessFactor = 2f;

	/// <summary>
	/// How much more damage per potency a hit deals on an enemy weak to it, in the Masked Carnivale: the damage per potency of
	/// the player's plain hits on enemies weak to them over that of the rest, since the job, the level or the area last changed; the
	/// figure the community states (2) until both have been measured there (A647).
	/// </summary>
	public static float WeaknessFactor
	{
		get
		{
			lock (_gate)
			{
				return _potency > 0d && _weakPotency > 0d && _damage > 0d
					&& _measuredAt == MeasuredFor
					? (float)(_weakDamage / _weakPotency / (_damage / _potency))
					: AssumedWeaknessFactor;
			}
		}
	}

	/// <summary>
	/// Records one own hit on its main target. Only an action whose text states one potency without a condition counts
	/// for DamagePerPotency; others are kept per action for MeasuredPotency. A Masked Carnivale hit on an enemy weak to
	/// it goes to WeaknessFactor; hits on immune enemies or under PvP Guard are dropped.
	/// </summary>
	/// <param name="actionId">The action that hit.</param>
	/// <param name="amount">The damage it dealt to its main target.</param>
	/// <param name="target">The main target, for its weakness in the Masked Carnivale; null where unknown.</param>
	internal static void Hit(uint actionId, uint amount, IBattleChara? target = null)
	{
		if (amount == 0)
		{
			return;
		}

		if (!ActionTooltip.TryPlainPotency(actionId, out var potency) || potency <= 0f)
		{
			NoteUnstated(actionId, amount);
			return;
		}

		// A PvP target under Guard takes 99 % less for 4 s; such a hit says nothing about the other targets (concept 25,
		// "PvP: Limit Break", A759).
		if (DataCenter.IsPvP && target != null && target.HasStatus(false, StatusHelper.PvPGuardStatuses))
		{
			return;
		}

		// The share his statuses let through is taken out here and put in again for the target a kill is weighed against
		// (PvPDamageTaken, A1489); 1 outside PvP.
		if (target != null)
		{
			potency *= PvPDamageTaken.FactorOf(target);
		}

		var resistance = MobResistance.Normal;
		if (target != null && DataCenter.IsInMaskedCarnivale
			&& Service.GetSheet<Lumina.Excel.Sheets.Action>().GetRowOrDefault(actionId) is { } row)
		{
			resistance = MaskedCarnivaleHelper.ResistanceTo(target.NameId, row);
		}

		if (resistance == MobResistance.Immune)
		{
			return;
		}

		var at = MeasuredFor;
		bool first;
		bool firstFactor;
		lock (_gate)
		{
			if (_measuredAt != at)
			{
				_measuredAt = at;
				_damage = 0d;
				_potency = 0d;
				_weakDamage = 0d;
				_weakPotency = 0d;
				_weakTraced = false;
			}

			if (resistance == MobResistance.Weak)
			{
				first = false;
				_weakDamage += amount;
				_weakPotency += potency;
			}
			else
			{
				first = _potency <= 0d;
				_damage += amount;
				_potency += potency;
			}

			firstFactor = !_weakTraced && _weakPotency > 0d && _potency > 0d;
			_weakTraced |= firstFactor;
		}

		if (first)
		{
			DefenseTrace.Line($"damage per potency: first measure at level {at.Level} in area {at.Territory}: action {actionId}, {amount} damage at potency {potency:F0}");
		}

		if (firstFactor)
		{
			DefenseTrace.Line($"weakness factor: first measure at level {at.Level} in area {at.Territory}: {WeaknessFactor:F2}"
				+ $" (assumed {AssumedWeaknessFactor:F0} until now)");
		}
	}

	// A1026 (concept 21): own hits whose text states no potency - the Beastmaster's combos - per
	// action since the job, the level or the area last changed, read in potency through DamagePerPotency.
	private static readonly Dictionary<uint, (double Damage, int Count)> _unstated = [];
	private static (Job Job, int Level, uint Territory) _unstatedAt;

	/// <summary>
	/// Adds the damage of an own hit whose effect text states no potency to a sum and count per action; starts over
	/// when the job, the synced level or the area has changed.
	/// </summary>
	private static void NoteUnstated(uint actionId, uint amount)
	{
		var at = MeasuredFor;
		lock (_gate)
		{
			if (_unstatedAt != at)
			{
				_unstatedAt = at;
				_unstated.Clear();
			}

			_unstated[actionId] = _unstated.TryGetValue(actionId, out var sum) ? (sum.Damage + amount, sum.Count + 1) : (amount, 1);
		}
	}

	/// <summary>
	/// The mean damage of the player's hits with any of <paramref name="actionIds"/> - actions whose text states no
	/// potency - in potency, through <see cref="DamagePerPotency"/>; NaN before both are measured for this job at this level and area.
	/// </summary>
	internal static float MeasuredPotency(ReadOnlySpan<uint> actionIds)
	{
		var perPotency = DamagePerPotency;
		if (float.IsNaN(perPotency) || perPotency <= 0f)
		{
			return float.NaN;
		}

		var damage = 0d;
		var count = 0;
		lock (_gate)
		{
			if (_unstatedAt != MeasuredFor)
			{
				return float.NaN;
			}

			foreach (var id in actionIds)
			{
				if (_unstated.TryGetValue(id, out var sum))
				{
					damage += sum.Damage;
					count += sum.Count;
				}
			}
		}

		return count > 0 ? (float)(damage / count / perPotency) : float.NaN;
	}

	/// <summary>
	/// Records what one own spell did to one target, for the immunity of its kind.
	/// </summary>
	/// <param name="actionId">The spell.</param>
	/// <param name="target">The enemy it hit.</param>
	/// <param name="ignoresHigherLevelClass">Whether its effect text puts it in the fixed-or-lethal class
	/// (<see cref="ActionTooltip.IgnoresHigherLevel"/>).</param>
	/// <param name="damaged">It dealt damage.</param>
	/// <param name="statusApplied">It put a status on the target.</param>
	/// <param name="missed">The game reported a miss.</param>
	/// <param name="invulnerable">The target could not be affected right now - a phase, not an immunity of the kind.</param>
	/// <param name="resistedStatuses">The statuses the game reported as fully resisted.</param>
	/// <param name="promisedStatuses">The statuses the spell's text promises without a chance, for a spell that damaged the
	/// target and put no status on it: the game does not report every immune target (StunWatch), and such a state did not
	/// land.</param>
	internal static void Outcome(uint actionId, IBattleChara target, bool ignoresHigherLevelClass, bool damaged, bool statusApplied,
		bool missed, bool invulnerable, IReadOnlyList<uint> resistedStatuses, IReadOnlyList<uint> promisedStatuses)
	{
		if (target == null || target.BaseId == 0)
		{
			return;
		}

		foreach (var status in resistedStatuses)
		{
			if (_resistedStates.TryAdd((target.BaseId, status), 0))
			{
				DefenseTrace.Line($"state resisted: {target.Name.TextValue} (kind {target.BaseId}) resisted status {status} from action {actionId}"
					+ " - a chain that needs it no longer starts against this kind in this session");
			}
		}

		if (damaged && !statusApplied && !invulnerable && resistedStatuses.Count == 0)
		{
			foreach (var status in promisedStatuses)
			{
				if (_resistedStates.TryAdd((target.BaseId, status), 0))
				{
					DefenseTrace.Line($"state did not land: {target.Name.TextValue} (kind {target.BaseId}) took action {actionId} without status {status}"
						+ " - a chain that needs it no longer starts against this kind in this session");
				}
			}
		}

		if (ignoresHigherLevelClass && !damaged && !statusApplied && !missed && !invulnerable
			&& _flatImmuneKinds.TryAdd((target.BaseId, MaskedCarnivaleHelper.LethalControlOf(actionId)), 0))
		{
			DefenseTrace.Line($"fixed or lethal spell without effect: action {actionId} on {target.Name.TextValue} (kind {target.BaseId})"
				+ " - no spell of that class goes against this kind in this session");
		}
	}

	private static readonly ConcurrentDictionary<(uint Kind, uint Action), int> _inVain = new();

	/// <summary>
	/// Counts how often in a row an own spell of low chance did nothing to an enemy kind, a miss included: how the game
	/// answers the failed chance of a spell that puts on a status is not known, so the count, not the answer, bounds the
	/// tries against an immune kind.
	/// </summary>
	internal static void Tried(uint actionId, IBattleChara target, bool worked)
	{
		if (target.BaseId == 0)
		{
			return;
		}

		if (worked)
		{
			_ = _everWorked.TryAdd((target.BaseId, actionId), 0);
		}

		var tries = _inVain.AddOrUpdate((target.BaseId, actionId), worked ? 0 : 1, (_, n) => worked ? 0 : n + 1);
		DefenseTrace.Line(worked
			? $"low-chance spell landed: action {actionId} on {target.Name.TextValue} (kind {target.BaseId})"
			: $"low-chance spell in vain: action {actionId} on {target.Name.TextValue} (kind {target.BaseId}),"
				+ $" {tries} in a row - each halves what the next is worth against this kind");
	}

	private static readonly ConcurrentDictionary<(uint Kind, uint Action), byte> _everWorked = new();

	/// <summary>Whether the low-chance spell has taken effect on this enemy's kind in this session (A1751).</summary>
	public static bool HasWorked(IBattleChara? target, uint actionId)
		=> target != null && _everWorked.ContainsKey((target.BaseId, actionId));

	/// <summary>How often in a row the low-chance spell did nothing to this enemy's kind (concept 01, A1513).</summary>
	public static int TriesInVain(IBattleChara? target, uint actionId)
		=> target != null && _inVain.TryGetValue((target.BaseId, actionId), out var tries) ? tries : 0;

	/// <summary>
	/// Records whether an own spell put a status on one target when it last hit it, for a status that wears off with
	/// repeated use (Lightheaded): a hit without it says this enemy is immune for now, not its kind.
	/// </summary>
	internal static void Landed(ulong targetId, uint actionId, bool statusApplied)
		=> _lastLanded[(targetId, actionId)] = (statusApplied, DateTime.UtcNow);

	/// <summary>
	/// Whether the spell put a status on this target when it last hit it; null when it has not hit it in this fight, or so
	/// long ago that a worn-out stun would land again (<see cref="StunWatch.SecondsUntilFresh"/>): how long the immunity to
	/// Lightheaded lasts is not measured, and a try in vain costs no more than a filler spell (A1548).
	/// </summary>
	public static bool? LastLanded(IBattleChara? target, uint actionId)
		=> target != null && _lastLanded.TryGetValue((target.GameObjectId, actionId), out var last)
			&& (DateTime.UtcNow - last.At).TotalSeconds <= StunWatch.SecondsUntilFresh ? last.Applied : null;

	/// <summary>Forgets what the last hits put on each enemy, at the end of a fight.</summary>
	internal static void EndFight() => _lastLanded.Clear();

	/// <summary>
	/// Records a hit of a spell whose text raises its potency against undead (Saintly Beam): the damage, against the measured
	/// damage per potency, says which of the two potencies it dealt - nearer the raised one, the kind is undead. Nothing
	/// is recorded while no damage per potency is measured.
	/// </summary>
	internal static void UndeadHit(uint actionId, IBattleChara target, uint amount, float basePotency, float undeadPotency)
	{
		var perPotency = DamagePerPotency;
		if (target == null || target.BaseId == 0 || amount == 0 || float.IsNaN(perPotency) || undeadPotency <= basePotency)
		{
			return;
		}

		var dealt = amount / perPotency;
		var undead = Math.Abs(dealt - undeadPotency) < Math.Abs(dealt - basePotency);
		if (_undeadKinds.TryAdd(target.BaseId, undead) && undead)
		{
			DefenseTrace.Line($"undead kind: {target.Name.TextValue} (kind {target.BaseId}) took {amount} from action {actionId}"
				+ $" - about {undeadPotency:F0} potency, not {basePotency:F0}");
		}
	}

	private static uint _lastBlueSpell;
	private static bool _stunChainPaid;
	private static int _stunChainMissed;

	/// <summary>
	/// Whether Perpetual Ray's 1 s stun has been seen to end before Sharpened Knife's hit: twice at the plain potency and
	/// never at the raised one. Kept for the session (concept 01, "Perpetueller Strahl", A1511).
	/// </summary>
	public static bool StunChainFails => !_stunChainPaid && _stunChainMissed > 1;

	/// <summary>
	/// Reads from Sharpened Knife's hit right after Perpetual Ray which of its two potencies it dealt. Only a hit that is
	/// neither critical nor direct, outside Waxing Nocturne - half as much again puts the plain potency beside the
	/// raised one - and with a damage per potency measured.
	/// </summary>
	internal static void StunChain(uint actionId, ActionEffectSet set)
	{
		if (set.Action?.CooldownGroup != ActionHelper.GCDCooldownGroup)
		{
			return;
		}

		var before = _lastBlueSpell;
		_lastBlueSpell = actionId;
		var perPotency = DamagePerPotency;
		if (actionId != (uint)ActionID.SharpenedKnifePvE || before != (uint)ActionID.PerpetualRayPvE || _stunChainPaid
			|| float.IsNaN(perPotency) || StatusHelper.PlayerHasStatus(true, StatusID.WaxingNocturne)
			|| !ActionTooltip.TryPotencyOn(actionId, 1, out var plain) || !ActionTooltip.TryStunnedPotency(actionId, out var raised))
		{
			return;
		}

		foreach (var effect in set.TargetEffects)
		{
			var amount = 0u;
			effect.ForEach(entry =>
			{
				if (ActionEffectReading.IsPlainHit(entry))
				{
					amount += ActionEffectReading.DamageOnTarget(entry);
				}
			});
			if (amount == 0)
			{
				continue;
			}

			var dealt = amount / perPotency;
			_stunChainPaid = Math.Abs(dealt - raised) < Math.Abs(dealt - plain);
			_stunChainMissed += _stunChainPaid ? 0 : 1;
			DefenseTrace.Line($"stun chain: Sharpened Knife after Perpetual Ray dealt about {dealt:F0} potency - "
				+ (_stunChainPaid ? $"the stun held ({raised:F0})" : $"the stun was over ({plain:F0}), time {_stunChainMissed}"));
			return;
		}
	}

	/// <summary>Whether this enemy's kind has been seen to take a spell's raised potency against undead.</summary>
	public static bool IsUndead(IBattleChara? target)
		=> target != null && _undeadKinds.TryGetValue(target.BaseId, out var undead) && undead;

	/// <summary>
	/// Whether a spell of the fixed-or-lethal class like this one has been seen to do nothing to this enemy's kind.
	/// Ultravibration, which kills frozen enemies immune to the others, learns for itself (A1752).
	/// </summary>
	public static bool FlatOrLethalDoesNothing(IBattleChara? target, uint actionId)
		=> target != null && _flatImmuneKinds.ContainsKey((target.BaseId, MaskedCarnivaleHelper.LethalControlOf(actionId)));

	/// <summary>Whether this enemy's kind has been seen to resist the status fully.</summary>
	public static bool Resists(IBattleChara? target, StatusID status)
		=> target != null && _resistedStates.ContainsKey((target.BaseId, (uint)status));
}
