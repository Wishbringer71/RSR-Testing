namespace RotationSolver.Rotations.Ranged.Dancer;

public sealed partial class DNC_Reborn : DancerRotation
{
	// Once Technical Step has nearly recast, while it stands ready - the opener's - and under Devilment, so the burst whose
	// weave before the dance was taken still gets it (A1454).
	protected override bool BurstMedicineWindow => TechnicalStepPvE.Cooldown.ElapsedAfter(115) || InBurstStatus
		|| WaitsFor(TechnicalStepPvE, inBurst: true);

	/// <summary>
	/// Whether Last Dance gains nothing by waiting for Technical Step: RSR does not press the dance (burst off, switched off,
	/// not learned), it waits for the end of a pause, it stands ready and did not go - for another dancer's finish or
	/// because the enemies fall too soon -, or the last boss falls before it is back. Waiting on would let Last Dance
	/// run out (concept 01, "Wann Last Dance auf den Burst wartet", A1477, A1581, A1832).
	/// </summary>
	private bool LastDanceNeedNotWait => !Presses(TechnicalStepPvE, inBurst: true)
		|| DowntimeHold.HeldFor(TechnicalStepPvE) > 0f
		|| !TechnicalStepPvE.Cooldown.IsCoolingDown
		|| SavedForNothing(TechnicalStepPvE);
}
