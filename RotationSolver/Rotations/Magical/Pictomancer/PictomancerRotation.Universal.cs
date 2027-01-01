namespace RotationSolver.Rotations.Magical.Pictomancer;

public partial class PictomancerRotation
{
	/// <summary>
	/// Whether Monochrome Tones stands for a Comet in Black RSR casts. With the comet switched off the status never leaves
	/// and holds nothing back (concept 14, "Alle Jobs: warten auf eine Aktion, die RSR nicht drückt", A1858).
	/// </summary>
	private static bool TonesKeptForComet => HasMonochromeTones
		&& DataCenter.CurrentRotation is PictomancerRotation pictomancer && Presses(pictomancer.CometInBlackPvE);
}
