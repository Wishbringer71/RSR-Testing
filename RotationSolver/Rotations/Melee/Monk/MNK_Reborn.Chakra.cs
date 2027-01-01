namespace RotationSolver.Rotations.Melee.Monk;

public sealed partial class MNK_Reborn
{
	/// <summary>
	/// Whether the given area chakra ability goes instead of the single-target one: it can be used, and by the
	/// potencies in the action texts its damage over all enemies it reaches exceeds that of The Forbidden Chakra, or of
	/// Steel Peak before that is learned. Unreadable potencies count for the area.
	/// </summary>
	private bool ChakraIntoArea(IBaseAction area, out IAction? act)
	{
		return area.CanUse(out act) && ActionTooltip.AreaOutdamagesSingle(area.AdjustedID, area.Target.AffectedTargets.Length,
			(TheForbiddenChakraPvE.Info.EnoughLevelAndQuest() ? TheForbiddenChakraPvE : SteelPeakPvE).AdjustedID);
	}
}
