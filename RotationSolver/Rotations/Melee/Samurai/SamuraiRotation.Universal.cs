namespace RotationSolver.Rotations.Melee.Samurai;

public partial class SamuraiRotation
{
	/// <summary>
	/// Whether RSR spends Kenki as fast as the combos bring it: that is Hissatsu: Shinten. Senei, Guren and Zanshin take it once or twice a minute
	/// (concept 14, "Alle Jobs: warten auf eine Aktion, die RSR nicht drückt", A1858).
	/// </summary>
	private static bool KenkiIsSpent => DataCenter.CurrentRotation is not SamuraiRotation samurai || Presses(samurai.HissatsuShintenPvE);
}
