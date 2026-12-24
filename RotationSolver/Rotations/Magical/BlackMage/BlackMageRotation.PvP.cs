namespace RotationSolver.Rotations.Magical.BlackMage;

public partial class BlackMageRotation
{
	/// <summary>
	/// Whether to leave the fire for Wreath of Ice: it shares its recast with Wreath of Fire and goes only under Umbral Ice,
	/// and the measured course of the player's HP brings him into the critical class while it would last (concept 25,
	/// "PvP: Jobs", A1508).
	/// </summary>
	private protected bool IceForWreathPvP => !HasPvPUmbralIce && !ElementalWeavePvP.Cooldown.IsCoolingDown
		&& FallsWithin(ActionID.WreathOfIcePvP);
}
