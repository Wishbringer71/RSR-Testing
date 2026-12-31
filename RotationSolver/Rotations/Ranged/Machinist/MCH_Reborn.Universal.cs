namespace RotationSolver.Rotations.Ranged.Machinist;

public sealed partial class MCH_Reborn : MachinistRotation
{
	// Not in the weave right behind Wildfire while Full Metal Field is to follow at once.
	protected override bool BurstMedicineWindow => HasWildfire
		&& !(FullMetalFieldPvE.EnoughLevel && HasFullMetalMachinist && IsLastAction(false, WildfirePvE));
}
