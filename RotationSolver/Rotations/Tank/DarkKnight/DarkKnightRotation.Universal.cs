namespace RotationSolver.Rotations.Tank.DarkKnight;

public partial class DarkKnightRotation
{
	/// <summary>
	/// Whether RSR spends Blood, with Quietus or Bloodspiller
	/// (concept 14, "Alle Jobs: warten auf eine Aktion, die RSR nicht drückt", A1858).
	/// </summary>
	private static bool BloodIsSpent => DataCenter.CurrentRotation is not DarkKnightRotation dark
		|| Presses(dark.BloodspillerPvE) || Presses(dark.QuietusPvE);
}
