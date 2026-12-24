namespace RotationSolver.Rotations.Duties;

internal partial class OrbonneDefault
{
	/// <summary>
	/// Concept 03, "Sonderaktionen und Ausnahmen einzelner Kämpfe" (A1486): before the party's mitigation. The shield takes the whole
	/// hit, and any action after it breaks it.
	/// </summary>
	public override bool EmergencyAbility(IAction nextGCD, out IAction? act)
	{
		if (InOrbonne && HeavenlyShieldPvE.CanUse(out act, checkActionManager: true, usedUp: true, skipAoeCheck: true, skipComboCheck: true, skipCastingCheck: true))
		{
			return true;
		}

		return base.EmergencyAbility(nextGCD, out act);
	}
}
