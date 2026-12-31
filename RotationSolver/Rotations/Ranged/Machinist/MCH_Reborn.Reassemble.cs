namespace RotationSolver.Rotations.Ranged.Machinist;

public sealed partial class MCH_Reborn
{
	/// <summary>
	/// Whether Spread Shot or Scattergun takes Reassemble below Chain Saw: where it deals more on the enemies it reaches than
	/// the tool the charge would go to otherwise, by the tooltips (concept 17, "Entscheidung", A1603). Air Anchor returns more
	/// often than a charge does; before it Drill, until Bioblaster takes Drill's charge in a pack; with neither the area's
	/// own AoE count decides.
	/// </summary>
	private bool SpreadTakesReassemble(IAction nextGCD)
	{
		if (ChainSawPvE.EnoughLevel || !nextGCD.IsTheSameTo(true, SpreadShotPvE) || nextGCD is not IBaseAction spread)
		{
			return false;
		}

		var tool = AirAnchorPvE.Info.EnoughLevelAndQuest() ? AirAnchorPvE
			: DrillPvE.Info.EnoughLevelAndQuest() && !BioblasterPvE.Info.EnoughLevelAndQuest() ? DrillPvE
			: null;
		return tool == null || ActionTooltip.AreaOutdamagesSingle(spread.AdjustedID, spread.Target.AffectedTargets.Length, tool.AdjustedID);
	}
}
