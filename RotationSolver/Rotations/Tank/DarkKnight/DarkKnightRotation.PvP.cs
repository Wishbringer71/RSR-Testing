namespace RotationSolver.Rotations.Tank.DarkKnight;

// Salted Earth and Impalement in PvP (concept 25, "PvP: Jobs", A1506).
public partial class DarkKnightRotation
{
	/// <summary>
	/// Salted Earth draws in who stands within its radius: one enemy there is enough, he need not be in melee reach already.
	/// </summary>
	private protected static bool SaltedEarthDraws => NumberOfHostilesInRangeOf(EffectRangeOf((uint)ActionID.SaltedEarthPvP)) > 0;

	/// <summary>
	/// Impalement goes where the healing it absorbs fits. Under Blackblood only in the critical class: each GCD in between
	/// moves Torcleaver towards the end of the status.
	/// </summary>
	private protected bool ImpalementPays(out IAction? act)
	{
		return ImpalementPvP.CanUse(out act)
			&& (Player?.IsInCriticalClass() == true
				|| (!StatusHelper.PlayerHasStatus(true, StatusID.Blackblood) && AbsorbedHealingFits(ImpalementPvP)));
	}
}
