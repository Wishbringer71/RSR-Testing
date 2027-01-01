namespace RotationSolver.Engine.Helpers;

internal static partial class DotPlanner
{
	/// <summary>
	/// Whether the due damage over time, on the target its own targeting picks, brings more than the area attack would on
	/// everything it hits: from three enemies on the area attack takes every GCD, and the damage over time runs out even on
	/// a boss (concept 03, "Fälliger DoT vor dem Flächenzauber", A1288).
	/// </summary>
	/// <param name="dot">The damage over time.</param>
	/// <param name="area">The area attack that would take the GCD, with the potency its text states for every target.</param>
	/// <returns>True when the damage over time should go first; false also when either cannot be used.</returns>
	internal static bool BeatsArea(IBaseAction dot, IBaseAction area)
	{
		return dot.CanUse(out _) && area.CanUse(out _) && BringsMoreThan(dot, area);
	}

	/// <summary>
	/// Whether the damage over time just chosen for its target gives way to the area attack: that one can go now and brings
	/// more on everything it hits (concept 14, "DoTs des Barden", A1739). Ask it after the <c>CanUse</c> of the damage over
	/// time, which may have skipped its moment; counted is only what it adds to the running one. False where a text states
	/// no figure to compare.
	/// </summary>
	internal static bool YieldsToArea(IBaseAction dot, IBaseAction area)
	{
		return dot.Setting.Dot != null && area.CanUse(out _) && ActionTooltip.TryStatedPotency(area.AdjustedID, out _)
			&& !BringsMoreThan(dot, area);
	}

	/// <summary>
	/// Compares both after their <c>CanUse</c> chose their targets. False when the damage over time states no effect, the
	/// area no potency, or an enemy that is no boss has no time to kill yet.
	/// </summary>
	private static bool BringsMoreThan(IBaseAction dot, IBaseAction area)
	{
		var effect = dot.Setting.Dot;
		var statuses = dot.Setting.TargetStatusProvide;
		if (effect == null || statuses == null || dot.Target.Target is not { } target
			|| !ActionTooltip.TryStatedPotency(area.AdjustedID, out var potency))
		{
			return false;
		}

		// No estimate yet, as at the start of every pull: a full duration is only to be expected on a boss.
		var ttk = target.GetTTK();
		if (float.IsNaN(ttk))
		{
			if (!target.IsBossFromIcon())
			{
				return false;
			}

			ttk = UnknownTtk;
		}

		var gcd = DataCenter.GCDTime(1);
		var extraGcds = effect.ExtraGcds?.Invoke() ?? 0;
		var plan = new Plan(target.GameObjectId, effect, target.StatusTime(dot.Setting.StatusFromSelf, statuses), ttk, gcd);
		var land = DataCenter.DefaultGCDRemain + (extraGcds * gcd) + dot.Info.CastTime + Arrival(dot.AdjustedID);
		var gcdCost = extraGcds + ((float)dot.Action.Recast100ms / area.Action.Recast100ms);
		return plan.Gain(land) > potency * (area.Target.AffectedTargets?.Length ?? 0) * gcdCost;
	}
}
