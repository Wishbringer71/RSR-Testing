namespace RotationSolver.Rotations.Melee.Monk;

public sealed partial class MNK_Reborn : MonkRotation
{
	// Behind Riddle of Fire too: it follows Brotherhood in the same weave, and a tincture between them set it a GCD back.
	protected override bool BurstMedicineWindow => HasBrotherhood && !(IsBurst && RiddleOfFirePvE.CanUse(out _));
}
