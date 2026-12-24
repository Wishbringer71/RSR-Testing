namespace RotationSolver.Rotations.Melee.Monk;

public sealed partial class MNK_Reborn
{
	/// <summary>
	/// A pause that outlasts the form leaves the first strike without its bonus and its fury; Form Shift costs nothing there
	/// (concept 03, "K6 – Aufbauende Abläufe je Job", A1472). While a form stands it would only bring one opo-opo strike
	/// forward, and an enemy back within its GCD costs more.
	/// </summary>
	private bool FormForTheReturn(out IAction? act)
	{
		act = null;
		return AutoFormShift && InCombatPause && !InOpoopoForm && !InRaptorForm && !InCoeurlForm && FormShiftPvE.CanUse(out act);
	}
}
