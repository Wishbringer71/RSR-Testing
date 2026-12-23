namespace RotationSolver.Rotations;

public partial class CustomRotation
{
	/// <summary>
	/// Whether an action held back until <paramref name="partner"/> has gone still has to wait. RSR presses a partner that is
	/// switched off, not learned or, as part of the burst, held by the player never: waiting for it would keep the held
	/// action back the whole fight (concept 14, "Alle Jobs: warten auf eine Aktion, die RSR nicht drückt", A1294).
	/// </summary>
	/// <param name="partner">The action that should go first.</param>
	/// <param name="inBurst">Whether the rotation presses the partner only while it may burst.</param>
	/// <param name="notWithin">Seconds before the partner's return from which the held action waits for it again.</param>
	private protected static bool WaitsFor(IBaseAction partner, bool inBurst = false, float notWithin = 0f)
	{
		if (!partner.IsEnabled || !partner.Info.EnoughLevelAndQuest() || (inBurst && !IsBurst))
		{
			return false;
		}

		return !partner.Cooldown.IsCoolingDown || (notWithin > 0f && partner.Cooldown.WillHaveOneCharge(notWithin));
	}
}
