namespace RotationSolver.Rotations.Melee.Dragoon;

public sealed partial class DRG_Reborn : DragoonRotation
{
	protected override bool BurstMedicineWindow => HasBattleLitany;
}
