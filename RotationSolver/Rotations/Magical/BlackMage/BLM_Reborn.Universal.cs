namespace RotationSolver.Rotations.Magical.BlackMage;

public sealed partial class BLM_Reborn : BlackMageRotation
{
	// Ley Lines due in the same weave go first.
	protected override bool BurstMedicineWindow => InAstralFire && (GroupBurstWindow || HasLeyLines || CombatElapsedLess(10))
		&& !(UseLeyLines && !HasLeyLines && LeyLinesPvE.CanUse(out _));
}
