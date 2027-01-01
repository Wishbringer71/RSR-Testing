namespace RotationSolver.Rotations.Ranged.Machinist;

public sealed partial class MCH_Reborn : MachinistRotation
{
	// Not in the weave right behind Wildfire while Full Metal Field is to follow at once.
	/// <summary>
	/// True while the player's Wildfire runs, except in the weave right after Wildfire while Full Metal Field is ready
	/// to follow.
	/// </summary>
	protected override bool BurstMedicineWindow => HasWildfire
		&& !(FullMetalFieldPvE.EnoughLevel && HasFullMetalMachinist && IsLastAction(false, WildfirePvE));
}
