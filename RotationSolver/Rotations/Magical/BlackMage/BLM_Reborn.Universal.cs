namespace RotationSolver.Rotations.Magical.BlackMage;

public sealed partial class BLM_Reborn : BlackMageRotation
{
	/// <summary>Whether spending a Polyglot stack leaves the one "Keep one Polyglot stack for movement" keeps; always with the option off.</summary>
	private bool PolyglotSparesMovement => !KeepOnePolyglotForMovement || PolyglotStacks > 1;

	// Ley Lines due in the same weave go first.
	/// <summary>
	/// True while the player is in Astral Fire and a raid buff window, Ley Lines or the first 10 s of the fight run,
	/// except when Ley Lines can still go in the same weave, which then go first.
	/// </summary>
	protected override bool BurstMedicineWindow => InAstralFire && (GroupBurstWindow || HasLeyLines || CombatElapsedLess(10))
		&& !(UseLeyLines && !HasLeyLines && LeyLinesPvE.CanUse(out _, usedUp: SpendsLastLeyLines));

	// One raid buff of another is the window: all of them at once overlap too rarely (GroupBurstWindow, A1603).
	/// <summary>
	/// True while Ley Lines may spend its last charge: the option to use both charges is on, another member's raid buff
	/// runs (one is enough, all at once overlap too rarely) or nobody in the party brings one, or the first 15 s of the
	/// fight run.
	/// </summary>
	private bool SpendsLastLeyLines => UseBothLeyLinesCharges || GroupBurstWindow || CombatElapsedLess(15);
}
