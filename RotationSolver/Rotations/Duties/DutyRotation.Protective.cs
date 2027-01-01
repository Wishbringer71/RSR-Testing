namespace RotationSolver.Rotations.Duties;

public partial class DutyRotation
{
	private static readonly StatusID[] SequenceStatus = [StatusID.Mudra, StatusID.TenChiJin, StatusID.Eukrasia];

	/// <summary>
	/// True while the player is between two steps of a sequence that any other action would spoil: a mudra, Ten Chi Jin,
	/// Eukrasia. Raises, heals, defences, cleanses and interrupts of a duty wait for these alone; a damage window of the job
	/// (<see cref="HasLockoutStatus"/>) leaves room for them (concept 03, "Ein Schadensfenster hält keine Phantom-Hilfe
	/// zurück", A1827).
	/// </summary>
	internal static bool HasSequenceStatus => StatusHelper.PlayerHasStatus(true, SequenceStatus);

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
