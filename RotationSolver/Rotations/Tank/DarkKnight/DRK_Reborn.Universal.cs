namespace RotationSolver.Rotations.Tank.DarkKnight;

public sealed partial class DRK_Reborn : DarkKnightRotation
{
	protected override bool BurstMedicineWindow => Presses(LivingShadowPvE) ? InTwoMIsBurst
		: HasDelirium || StatusHelper.PlayerHasStatus(true, StatusID.BloodWeapon);
}
