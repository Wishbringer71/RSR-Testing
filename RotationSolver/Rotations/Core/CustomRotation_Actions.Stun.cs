namespace RotationSolver.Rotations;

public partial class CustomRotation
{
	/// <summary>
	/// Whether the tank's interrupt takes this cast: it can be interrupted (<see cref="ObjectHelper.CanInterrupt"/>, which includes
	/// "Interrupt enemy casts"), and RSR presses Interject and it is off cooldown. Every other threatening cast is Low Blow's or
	/// Shield Bash's (concept 08, "Entscheidung"); with Interject switched off nothing stopped an interruptible one (A1859).
	/// </summary>
	private protected static bool InterjectTakes(IBattleChara enemy)
		=> enemy.CanInterrupt()
			&& DataCenter.CurrentRotation is CustomRotation rotation && Presses(rotation.InterjectPvE)
			&& !ActionID.InterjectPvE.IsCoolingDown();
}
