using ECommons.ExcelServices;

namespace RotationSolver.Rotations;

public partial class CustomRotation
{
	/// <summary>
	/// The mitigation <see cref="DefenceAheadOfGcd"/> reported in this update, or null; cleared in <see cref="TryInvoke"/>.
	/// </summary>
	internal static IAction? DefenceAhead { get; private set; }

	/// <summary>
	/// Whether <paramref name="action"/> is worth the delayed GCD and goes past the closed weave window and past a GCD the
	/// game has queued: the emergency heal ability or the mitigation in the last gap before an announced hit.
	/// </summary>
	internal static bool GoesAheadOfGcd(IAction? action)
		=> IsEmergencyHealAhead(action) || (action != null && ReferenceEquals(action, DefenceAhead));

	// What the defence paths chose, by the id it is used under, with the seconds its effect lasts. Area and single target
	// apart: a barrier on the tank takes nothing off a raidwide.
	private static readonly Dictionary<uint, float> _areaDefences = [];
	private static readonly Dictionary<uint, float> _singleDefences = [];

	/// <summary>Remembers an action a defence path chose, with the duration of its effect.</summary>
	private static void NoteDefence(Dictionary<uint, float> defences, IAction? action)
	{
		if (action != null)
		{
			defences[action.AdjustedID] = Math.Max(DefensiveValues.DurationOf(action.ID), DefensiveValues.DurationOf(action.AdjustedID));
		}
	}

	/// <summary>
	/// The mitigation that goes ahead of the GCD in the last gap before an announced hit (concept 03, "Weben,
	/// Animationssperre und Latenz", A1754). After a cast of 2.0 s half a second is left to the next GCD, less than an
	/// ability's lock: in a chain of such casts none fits, and the hit landed without the healer's or caster's mitigation.
	/// Each hit delays one GCD at most - a hit an action of the same path already covers delays none.
	/// </summary>
	private bool DefenceAheadOfGcd(IAction nextGCD, out IAction? act)
	{
		act = null;
		var area = LastGapBefore(DataCenter.AreaDefenseOpenFor, _areaDefences);
		var single = LastGapBefore(DataCenter.SingleDefenseOpenFor, _singleDefences);
		if (!area && !single)
		{
			return false;
		}

		var role = DataCenter.Role;
		if (!(single && role == JobRole.Tank && TankbusterPlanAbility(out act)) && !DefenceAbility(nextGCD, role, null, area, single, out act))
		{
			return false;
		}

		DefenceAhead = act;
		return true;
	}

	/// <summary>
	/// Whether the defence stays open for <paramref name="openFor"/> seconds, no later weave comes before that and no action of
	/// <paramref name="defences"/> covers the hit yet. Without a known moment of the hit (a marker, a command: zero) never.
	/// </summary>
	private static bool LastGapBefore(float openFor, Dictionary<uint, float> defences)
		=> openFor > 0f && openFor < float.MaxValue && !LaterWeaveWithin(openFor) && !CoveredFor(openFor, defences);

	/// <summary>
	/// Whether an action of these defences the player used still acts in <paramref name="seconds"/>, or went less than a GCD
	/// ago, before its effect had time to show.
	/// </summary>
	private static bool CoveredFor(float seconds, Dictionary<uint, float> defences)
	{
		var now = DateTime.UtcNow;
		foreach (var record in DataCenter.RecordActions)
		{
			var since = (float)(now - record.UsedTime).TotalSeconds;
			if (defences.TryGetValue(record.Action.RowId, out var duration)
				&& (since < DataCenter.DefaultGCDTotal || since + seconds <= duration))
			{
				return true;
			}
		}

		return false;
	}

	/// <summary>
	/// The mitigation the area and the single-target defence call for, area first: the duty's, the job's, and Arm's Length
	/// against a pull. Each scope is asked only where its parameter and its status say so.
	/// </summary>
	/// <param name="nextGCD">The GCD that follows.</param>
	/// <param name="role">The player's role.</param>
	/// <param name="waitingHeal">A heal over time that gave its weave to the defence, for the trace.</param>
	/// <param name="area">Whether to ask the area defence.</param>
	/// <param name="single">Whether to ask the single-target defence.</param>
	/// <param name="act">The mitigation, if one goes.</param>
	private bool DefenceAbility(IAction nextGCD, JobRole role, IAction? waitingHeal, bool area, bool single, out IAction? act)
	{
		act = null;
		IBaseAction.TargetOverride = TargetType.BeAttacked;

		if (DataCenter.CommandStatus.HasFlag(AutoStatus.DefenseArea))
		{
			IBaseAction.ShouldEndSpecial = true;
		}
		if (area && DataCenter.MergedStatus.HasFlag(AutoStatus.DefenseArea))
		{
			// A command from the player is not second-guessed; the automatic flag asks for the party,
			// so the actions that protect only the player ask whether the hit reaches him (A233).
			IBaseAction.SelfProtectionHitsMe = DataCenter.CommandStatus.HasFlag(AutoStatus.DefenseArea)
				|| DataCenter.AreaHitReachesPlayerForDefense;
			IBaseAction.AreaDefenceRunning = true;
			DefenseTrace.BeginPath();
			if (ActiveDutyRotation?.DefenseAreaAbility(nextGCD, out act) == true)
			{
				IBaseAction.SelfProtectionHitsMe = null;
				IBaseAction.AreaDefenceRunning = false;
				DefenseTrace.Decision("area defence (duty)", act);
				NoteDefence(_areaDefences, act);
				TraceHealBehindDefence(waitingHeal, act);
				return true;
			}
			// A damage dealer's single-target defence protects only himself, so under the area flag -
			// which asks whether the party is hit - it runs only when the hit reaches him (A218).
			if (DefenseAreaAbility(nextGCD, out act) || (role is JobRole.Melee or JobRole.RangedPhysical or JobRole.RangedMagical
				&& DataCenter.AreaHitReachesPlayerForDefense && DefenseSingleAbility(nextGCD, out act)))
			{
				IBaseAction.SelfProtectionHitsMe = null;
				IBaseAction.AreaDefenceRunning = false;
				DefenseTrace.Decision("area defence", act);
				NoteDefence(_areaDefences, act);
				TraceHealBehindDefence(waitingHeal, act);
				return true;
			}
			DefenseTrace.NothingChosen("area defence");
			IBaseAction.SelfProtectionHitsMe = null;
			IBaseAction.AreaDefenceRunning = false;
		}
		IBaseAction.ShouldEndSpecial = false;

		if (DataCenter.CommandStatus.HasFlag(AutoStatus.DefenseSingle))
		{
			IBaseAction.ShouldEndSpecial = true;
		}
		if (single && DataCenter.MergedStatus.HasFlag(AutoStatus.DefenseSingle))
		{
			// The single-target flag also carries help for the other tank, so it stays; the actions that
			// protect only the player ask whether the single hit reaches him (A233).
			IBaseAction.SelfProtectionHitsMe = DataCenter.CommandStatus.HasFlag(AutoStatus.DefenseSingle)
				|| DataCenter.SingleHitReachesPlayer;
			IBaseAction.CommandedDefenceRunning = DataCenter.CommandStatus.HasFlag(AutoStatus.DefenseSingle);
			DefenseTrace.BeginPath();
			try
			{
				if (ActiveDutyRotation?.DefenseSingleAbility(nextGCD, out act) == true)
				{
					IBaseAction.SelfProtectionHitsMe = null;
					DefenseTrace.Decision("single defence (duty)", act);
					NoteDefence(_singleDefences, act);
					TraceHealBehindDefence(waitingHeal, act);
					return true;
				}
				if (DefenseSingleAbility(nextGCD, out act)
					// Arm's Length as the last resort only for its Slow on a pack of ordinary enemies: it does not
					// touch the hit that strikes it, and on a boss's tankbuster - where it was seen cast - it
					// does nothing and is then missing for a knockback. A rotation that runs the pull rule itself
					// has already asked, with its own option and holds, and declined (A236).
					|| (!HasOwnArmsLengthPullRule && ArmsLengthSlowsPull(true, Service.Config.AutoDefenseNumber) && !StatusHelper.PlayerHasStatus(true, StatusID.Vengeance) && !StatusHelper.PlayerHasStatus(true, StatusID.Damnation) && ArmsLengthPvE.CanUse(out act)))
				{
					IBaseAction.SelfProtectionHitsMe = null;
					DefenseTrace.Decision("single defence", act);
					NoteDefence(_singleDefences, act);
					TraceHealBehindDefence(waitingHeal, act);
					return true;
				}
			}
			finally
			{
				IBaseAction.CommandedDefenceRunning = false;
			}
			DefenseTrace.NothingChosen("single defence");
			IBaseAction.SelfProtectionHitsMe = null;
		}
		IBaseAction.ShouldEndSpecial = false;

		IBaseAction.TargetOverride = null;
		return false;
	}
}
