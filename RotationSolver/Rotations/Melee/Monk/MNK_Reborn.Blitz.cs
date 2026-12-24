namespace RotationSolver.Rotations.Melee.Monk;

// Concept 01, "Masterful Blitz wartet nur auf ein Riddle of Fire, das kommt" (A1539).
public sealed partial class MNK_Reborn
{
	// A Blitz held for Riddle of Fire also locks Perfect Balance, which asks for empty chakras. It is held only for one that
	// still comes: learned, enabled and the burst on. Perfect Balance waits for the same one and goes without it (A1557).
	private bool BlitzGetsRiddleOfFire => Presses(RiddleOfFirePvE, inBurst: true);
}
