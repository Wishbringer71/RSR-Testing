namespace RotationSolver.Rotations.Tank.Paladin;

public sealed partial class PLD_Reborn
{
	/// <summary>
	/// Offers Intervention on the member most in danger at or below the threshold; without alsoWithoutStance only on
	/// members in tank stance. While the paladin needs the Oath Gauge himself and it does not cover both, only on a
	/// member who wins the triage.
	/// </summary>
	private bool InterventionBelow(float threshold, bool alsoWithoutStance, out IAction? act)
	{
		var sheltron = HolySheltronPvE.EnoughLevel ? HolySheltronPvE : SheltronPvE;
		var keeps = OathGauge < InterventionPvE.Action.PrimaryCostValue + sheltron.Action.PrimaryCostValue
			&& NeedsHelpHimself(InterventionPvE, sheltron);
		return InterventionPvE.CanUse(out act, skipTargetStatusNeedCheck: alsoWithoutStance,
			targetFilter: t => t.GetActualHealthRatio() <= threshold && (!keeps || HelpWinsTriage(t)));
	}
}
