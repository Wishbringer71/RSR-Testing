namespace RotationSolver.Rotations.Duties;

public partial class DutyRotation
{
	/// <summary>
	/// Protection and healing by a condition of the duty's own, asked ahead of the attack abilities, as
	/// <c>CustomRotation.ProtectiveAbility</c>.
	/// </summary>
	/// <param name="nextGCD">The next GCD action.</param>
	/// <param name="act">The resulting action.</param>
	/// <returns>True if the ability can be used; otherwise, false.</returns>
	public virtual bool ProtectiveAbility(IAction nextGCD, out IAction? act)
	{
		act = null;
		return false;
	}
}
