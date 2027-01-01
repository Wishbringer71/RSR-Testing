namespace RotationSolver.Rotations.Melee.Reaper;

public partial class ReaperRotation
{
	private static bool EnshroudPressed => DataCenter.CurrentRotation is not ReaperRotation reaper || Presses(reaper.EnshroudPvE);

	private static bool SoulIsSpent => DataCenter.CurrentRotation is not ReaperRotation reaper
		|| Presses(reaper.BloodStalkPvE) || Presses(reaper.GluttonyPvE);

	/// <summary>
	/// Whether 10 more Shroud would run over a gauge Enshroud spends. With Enshroud switched off the reaving strike goes all the same: refused, it left a GCD empty after every Blood Stalk
	/// (concept 14, "Alle Jobs: warten auf eine Aktion, die RSR nicht drückt", A1858).
	/// </summary>
	private static bool ShroudRunsOver => Shroud > 90 && EnshroudPressed;

	/// <summary>Whether the 50 Soul of Soul Slice and Soul Scythe would run over a gauge Blood Stalk or Gluttony spends.</summary>
	private static bool SoulSliceRunsOver => Soul > 50 && SoulIsSpent;

	/// <summary>Whether the 10 Soul of Harvest Moon would run over a gauge Blood Stalk or Gluttony spends.</summary>
	private static bool HarvestMoonRunsOver => Soul > 90 && SoulIsSpent;
}
