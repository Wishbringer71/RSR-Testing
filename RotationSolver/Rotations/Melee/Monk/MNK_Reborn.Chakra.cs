namespace RotationSolver.Rotations.Melee.Monk;

public sealed partial class MNK_Reborn
{
	private bool ChakraIntoArea(IBaseAction area, out IAction? act)
	{
		return area.CanUse(out act) && ActionTooltip.AreaOutdamagesSingle(area.AdjustedID, area.Target.AffectedTargets.Length,
			(TheForbiddenChakraPvE.Info.EnoughLevelAndQuest() ? TheForbiddenChakraPvE : SteelPeakPvE).AdjustedID);
	}
}
