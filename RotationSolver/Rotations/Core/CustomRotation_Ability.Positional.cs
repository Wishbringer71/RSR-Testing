namespace RotationSolver.Rotations;

public partial class CustomRotation
{
	/// <summary>
	/// The seconds before the next GCD at which RSR turns to True North for a side the player does not stand on, 0 without a
	/// charge or with the automatic use off (concept 02, "Nur ein Schritt, der ankommt", A1613).
	/// </summary>
	internal static float TrueNorthDue => Service.Config.AutoUseTrueNorth && DataCenter.CurrentRotation is CustomRotation rotation
		&& rotation.TrueNorthPvE is { IsEnabled: true, EnoughLevel: true } trueNorth && trueNorth.Cooldown.CurrentCharges > 0
			? TrueNorthLastWeaveRemain : 0f;

	// True North for a side the next GCD needs and the player does not stand on: on the command at once, otherwise in the last
	// weave before that GCD, and there behind healing, defence and protection - it only brings the positional bonus of one GCD
	// (concept 03, "B · Die Slot-Kette (identisch für jeden Job)", A1731).
	private bool TrueNorthAbility(out IAction? act)
	{
		act = null;
		var commanded = DataCenter.CommandStatus.HasFlag(AutoStatus.Positional);
		if (!DataCenter.MergedStatus.HasFlag(AutoStatus.Positional)
			|| (!commanded && WeaponRemain > TrueNorthLastWeaveRemain)
			|| StatusHelper.PlayerHasStatus(true, StatusID.Mudra) || StatusHelper.PlayerHasStatus(true, StatusID.TrueNorth)
			|| TrueNorthPvE.Cooldown.CurrentCharges == 0
			// A819: raised only for the uncertain band at the boundary, True North keeps a charge for the mechanics.
			|| (PositionalWatch.UncertainOnly && !commanded && TrueNorthPvE.Cooldown.CurrentCharges < TrueNorthPvE.Cooldown.MaxCharges)
			|| IsLastAction(false, TrueNorthPvE))
		{
			return false;
		}

		IBaseAction.ShouldEndSpecial = commanded;
		if (TrueNorthPvE.CanUse(out act, skipComboCheck: true, usedUp: true))
		{
			return true;
		}

		IBaseAction.ShouldEndSpecial = false;
		return false;
	}
}
