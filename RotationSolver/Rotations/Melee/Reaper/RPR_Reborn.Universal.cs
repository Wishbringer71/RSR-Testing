namespace RotationSolver.Rotations.Melee.Reaper;

public sealed partial class RPR_Reborn : ReaperRotation
{
	// In front of Arcane Circle where Death's Design is renewed for it early, otherwise under it.
	protected override bool BurstMedicineWindow => HasArcaneCircle || (!ArcaneCirclePvE.EnoughLevel && GroupBurstWindow)
		|| (Pooling == PoolingType.Invasive && RefreshDDBeforeArcaneCircle && IsBurst && AttackTarget != null
			&& ArcaneCirclePvE.Cooldown.WillHaveOneCharge(3));
}
