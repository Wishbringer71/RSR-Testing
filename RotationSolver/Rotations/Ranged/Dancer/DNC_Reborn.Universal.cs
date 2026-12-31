namespace RotationSolver.Rotations.Ranged.Dancer;

public sealed partial class DNC_Reborn : DancerRotation
{
	// Once Technical Step has nearly recast, while it stands ready - the opener's - and under Devilment, so the burst whose
	// weave before the dance was taken still gets it (A1454).
	protected override bool BurstMedicineWindow => TechnicalStepPvE.Cooldown.ElapsedAfter(115) || InBurstStatus
		|| WaitsFor(TechnicalStepPvE, inBurst: true);
}
