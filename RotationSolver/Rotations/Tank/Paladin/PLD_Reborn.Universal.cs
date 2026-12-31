namespace RotationSolver.Rotations.Tank.Paladin;

public sealed partial class PLD_Reborn : PaladinRotation
{
	protected override bool BurstMedicineWindow => HasFightOrFlight;
}
