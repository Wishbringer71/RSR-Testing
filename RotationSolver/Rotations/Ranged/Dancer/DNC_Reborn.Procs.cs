namespace RotationSolver.Rotations.Ranged.Dancer;

public sealed partial class DNC_Reborn
{
	/// <summary>
	/// The game's Threefold Fan Dance, where RSR presses Fan Dance III: switched off, it stands its whole time and would keep
	/// Fan Dance and Flourish back (concept 14, "Alle Jobs: warten auf eine Aktion, die RSR nicht drückt", A1858).
	/// </summary>
	private new bool HasThreefoldFanDance => DancerRotation.HasThreefoldFanDance && Presses(FanDanceIiiPvE);
}
