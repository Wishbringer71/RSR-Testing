namespace RotationSolver.Rotations.Healer.Scholar;

public sealed partial class SCH_Reborn : ScholarRotation
{
	// Excogitation, after its CanUse chose the target, as a heal: with "Excogitation as a heal only as the last resort" only
	// for what the smaller heals in the time left do not answer, and Lustrate in its place where its measured heal covers
	// that (concept 07, "Die günstigere Sofortheilung je Heiler", A1045). True with act set to the action that goes.
	private bool ExcogitationAsLastResort(out IAction? act)
	{
		act = ExcogitationPvE;
		if (!ExcogitationNeedsThreat)
		{
			return true;
		}

		switch (ChooseLastResort(ExcogitationPvE, ExcogitationPvE.Target.Target, LustratePvE, false))
		{
			case LastResortChoice.LastResort:
				return true;
			case LastResortChoice.Cheaper:
				return LustratePvE.CanUse(out act);
			default:
				return false;
		}
	}
}
