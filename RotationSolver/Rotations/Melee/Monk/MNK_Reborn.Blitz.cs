namespace RotationSolver.Rotations.Melee.Monk;

// Concept 01, "Masterful Blitz wartet nur auf ein Riddle of Fire, das kommt" (A1539).
public sealed partial class MNK_Reborn
{
	// A Blitz held for Riddle of Fire also locks Perfect Balance, which asks for empty chakras. It is held only for one that
	// still comes: learned, enabled and the burst on, and back before the pack in reach has fallen. Perfect Balance waits for the same one and goes without it (A1557).
	private bool BlitzGetsRiddleOfFire => Presses(RiddleOfFirePvE, inBurst: true) && !PackFallsBeforeRiddleOfFire;

	/// <summary>
	/// Whether the finished Blitz still stands when Riddle of Fire comes - after its recast and the pause that holds it -
	/// with a GCD to spare. The three chakras run out 20 s after the last one, and the Blitz with them (concept 01, A1837).
	/// </summary>
	private bool BlitzLastsToRiddleOfFire => BlitzTimeLeft
		> Math.Max(RiddleOfFirePvE.Cooldown.RecastTimeRemainOneCharge, DowntimeHold.HeldFor(RiddleOfFirePvE)) + DataCenter.DefaultGCDTotal;

	/// <summary>
	/// Whether the pack in reach falls before Riddle of Fire is back: its Blitz then goes at once into the pack it was built for
	/// (concept 01, MNK, "Perfect Balance in der Fläche", A1742). False while no fall is measured.
	/// </summary>
	private bool PackFallsBeforeRiddleOfFire => NumberOfHostilesInRange > 1 && !IsLongerThan(RiddleOfFirePvE.Cooldown.RecastTimeRemain);
}
