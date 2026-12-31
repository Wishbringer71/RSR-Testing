namespace RotationSolver.Rotations.Magical.BlackMage;

public sealed partial class BLM_Reborn : BlackMageRotation
{
	// Ley Lines due in the same weave go first.
	protected override bool BurstMedicineWindow => InAstralFire && (GroupBurstWindow || HasLeyLines || CombatElapsedLess(10))
		&& !(UseLeyLines && !HasLeyLines && LeyLinesPvE.CanUse(out _, usedUp: SpendsLastLeyLines));

	// One raid buff of another is the window: all of them at once overlap too rarely (GroupBurstWindow, A1603).
	private bool SpendsLastLeyLines => UseBothLeyLinesCharges || GroupBurstWindow || CombatElapsedLess(15);
}
