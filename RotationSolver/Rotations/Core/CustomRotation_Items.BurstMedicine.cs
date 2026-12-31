namespace RotationSolver.Rotations;

public partial class CustomRotation
{
	/// <summary>
	/// Whether the rotation's burst window for a tincture is open in the running fight. The rotation says only when; the
	/// ability chain asks behind defence, heals, the HP potion and the Phoenix Down, and ahead of every attack ability:
	/// behind them it waited until none was left, and its 30 s missed the strongest GCDs under the burst's 15 to 20 s
	/// (concept 03, "Im Kampf trinken"). An own damage buff due in the same weave goes first. With no enemy
	/// in reach it waits: the 30 s would run while the boss cannot be hit (A1672).
	/// </summary>
	protected virtual bool BurstMedicineWindow => false;

	private bool BurstMedicineAheadOfAttacks(out IAction? act)
	{
		act = null;
		return InCombat && HasHostilesInMaxRange && BurstMedicineWindow && UseBurstMedicine(out act);
	}
}
