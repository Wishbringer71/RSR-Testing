using RotationSolver.Updaters;

namespace RotationSolver.Engine.Helpers;

/// <summary>
/// Concept 07, "Ein Einzel-HoT wird nach seinem letzten Tick erneuert" (A1583): a member's heals and damage over time tick on
/// one 3 s clock that applying them does not move. The renewal goes with the last GCD that loses no tick: after the last tick
/// of the running one, before the first tick that would be missing.
/// </summary>
internal static partial class DotPlanner
{
	/// <summary>
	/// Whether <paramref name="action"/> is a GCD that lays a heal over time on one target. The heals over time on the party
	/// are asked by the player's own status and stay with the lead of the action's settings.
	/// </summary>
	internal static bool RenewsHealOnTicks(IBaseAction action)
	{
		if (action.Setting is not { StatusFromSelf: true, Dot: null, TargetStatusProvide: { } statuses } || !action.Info.IsRealGCD)
		{
			return false;
		}

		foreach (var status in statuses)
		{
			if (StatusHelper.IsAnyHealOverTime(status))
			{
				return true;
			}
		}

		return false;
	}

	/// <summary>
	/// Whether the player's heal over time on <paramref name="target"/> is due: waiting one more GCD would lose more ticks
	/// than renewing now cuts off. True where none runs, and where the GCD would stay empty and he needs the heal it also
	/// gives at once (<see cref="OnlyHealWhileMoving"/>).
	/// </summary>
	internal static bool HealDue(IBaseAction action, IBattleChara target)
	{
		var statuses = action.Setting.TargetStatusProvide;
		if (statuses == null || target.HasApplyStatus(statuses))
		{
			return false;
		}

		var expiry = target.StatusTime(true, statuses);
		// A heal over time that shows no time has only just been laid; a time span cannot hold float.MaxValue (A1596).
		if (expiry is < 0f or float.MaxValue)
		{
			return false;
		}

		if (OnlyHealWhileMoving(action, target))
		{
			return true;
		}

		var land = DataCenter.DefaultGCDRemain + action.Info.CastTime + Arrival(action.AdjustedID);
		var next = land + DataCenter.GCDTime(1) + DeferMargin;
		return expiry <= land || TicksOn(target, land, expiry) < TicksOn(target, expiry, next);
	}

	/// <summary>
	/// The plan spares a GCD for damage. While no spell with a cast time can start there is none to spare: an instant heal
	/// over time that also heals at once, as Aspected Benefic does by its text, then goes on a member under the threshold of
	/// the single heal spell whatever is left of the running one (concept 07, A1652). Not on one left to his heal over time.
	/// </summary>
	private static bool OnlyHealWhileMoving(IBaseAction action, IBattleChara target)
		=> DataCenter.PartyFights && CustomRotation.CastStartBlocked && action.Info.CastTime <= 0f
			&& ActionTooltip.TryStatedDirectHeal(action.AdjustedID, out var potency) && potency > 0f
			&& StateUpdater.NeedsSingleHealSpell(target) && !HotCarry.CarriesOutOfDanger(target);

	/// <summary>
	/// Counts the ticks that fall on the target between two moments given in seconds from now; a fraction by length
	/// when no tick on it has been seen yet, 0 for an empty span.
	/// </summary>
	private static float TicksOn(IBattleChara target, float from, float to)
	{
		var now = Environment.TickCount64;
		return DotTickTracker.CountTicks(target.GameObjectId, now + (long)TimeSpan.FromSeconds(from).TotalMilliseconds,
			now + (long)TimeSpan.FromSeconds(to).TotalMilliseconds);
	}
}
