namespace RotationSolver.Rotations;

public partial class CustomRotation
{
	/// <summary>
	/// Whether RSR presses <paramref name="action"/> at all: learned, switched on, and where it belongs to the burst, the
	/// burst on, or the player presses his burst himself (<see cref="OwnBurstPresses.Expected"/>, A1735). What only prepares it, or keeps clear of it, asks this (concept 14, "Alle Jobs: warten auf eine Aktion, die RSR
	/// nicht drückt", A1540).
	/// </summary>
	/// <param name="action">The action asked about.</param>
	/// <param name="inBurst">Whether the rotation presses it only while it may burst.</param>
	private protected static bool Presses(IBaseAction action, bool inBurst = false)
	{
		return action.Info.EnoughLevelAndQuest()
			&& ((action.IsEnabled && (!inBurst || IsBurst)) || (inBurst && OwnBurstPresses.Expected(action)));
	}

	/// <summary>
	/// Lets a gauge's upper limit hold an action back only while something spends that gauge: with every spender switched off
	/// the gauge stands full the whole fight and what runs over serves nothing (concept 14, "Alle Jobs: warten auf eine
	/// Aktion, die RSR nicht drückt", A1858). For an action whose check is the limit alone.
	/// </summary>
	/// <param name="setting">The action's setting, its limit already set.</param>
	/// <param name="spent">Whether RSR presses an action that spends the gauge.</param>
	private protected static void CapOnlyWhileSpent(ref ActionSetting setting, Func<bool> spent)
	{
		var limit = setting.ActionCheck;
		setting.ActionCheck = () => limit?.Invoke() != false || !spent();
	}

	/// <summary>
	/// Whether an action held back until <paramref name="partner"/> has gone still has to wait. RSR presses a partner that is
	/// switched off, not learned or, as part of the burst, held by the player never - a burst the player presses himself excepted: waiting for it would keep the held
	/// action back the whole fight (concept 14, "Alle Jobs: warten auf eine Aktion, die RSR nicht drückt", A1294).
	/// The same for one held for more than a GCD until an announced downtime ends: a short recast runs on in the downtime (A1673).
	/// </summary>
	/// <param name="partner">The action that should go first.</param>
	/// <param name="inBurst">Whether the rotation presses the partner only while it may burst.</param>
	/// <param name="notWithin">Seconds before the partner's return from which the held action waits for it again.</param>
	private protected static bool WaitsFor(IBaseAction partner, bool inBurst = false, float notWithin = 0f)
	{
		if (!Presses(partner, inBurst))
		{
			return false;
		}

		// WillHaveOneCharge also reads a partner that stands ready but waits for the end of a pause (DowntimeHold).
		return notWithin > 0f ? partner.Cooldown.WillHaveOneCharge(notWithin) : !partner.Cooldown.IsCoolingDown && !DowntimeHold.LongHeld(partner);
	}
}
