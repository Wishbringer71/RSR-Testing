namespace RotationSolver.Rotations;

public partial class CustomRotation
{
	/// <summary>
	/// The seconds before the next GCD at which RSR turns to True North for a side the player does not stand on, 0 without a
	/// charge or with the automatic use off (concept 02, "Nur ein Schritt, der ankommt", A1613).
	/// </summary>
	internal static float TrueNorthDue => Service.Config.AutoUseTrueNorth && DataCenter.CurrentRotation is CustomRotation rotation
		&& rotation.TrueNorthPvE is { IsEnabled: true, EnoughLevel: true } trueNorth && trueNorth.Cooldown.CurrentCharges > 0
			? TrueNorthLastWeaveRemain : 0f;
}
