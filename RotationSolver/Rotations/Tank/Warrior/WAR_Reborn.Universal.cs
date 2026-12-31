namespace RotationSolver.Rotations.Tank.Warrior;

public sealed partial class WAR_Reborn : WarriorRotation
{
	protected override bool BurstMedicineWindow => StatusHelper.PlayerHasStatus(true, StatusID.PrimalRendReady, StatusID.InnerRelease, StatusID.Berserk);
}
