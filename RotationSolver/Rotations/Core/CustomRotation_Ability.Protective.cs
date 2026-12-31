namespace RotationSolver.Rotations;

public partial class CustomRotation
{
	/// <summary>
	/// Protection and healing the rotation decides by a condition of its own, without the heal or defence flag: the player's
	/// health under the action's threshold, a raidwide announced on him, a running series of hits on the party. Asked behind
	/// every flagged heal and defence and ahead of the tincture and the attack abilities; behind them it waited until none was
	/// left, several GCDs in a burst (concept 03, "Schutz und Eigenheilung nach eigener Schwelle gehen vor den Schaden"). Upkeep and what only empties a full gauge belong to
	/// <see cref="GeneralAbility"/>.
	/// </summary>
	/// <param name="nextGCD">The next GCD action.</param>
	/// <param name="act">The resulting action.</param>
	/// <returns>True if the ability can be used; otherwise, false.</returns>
	protected virtual bool ProtectiveAbility(IAction nextGCD, out IAction? act)
	{
		act = null;
		return false;
	}
}
