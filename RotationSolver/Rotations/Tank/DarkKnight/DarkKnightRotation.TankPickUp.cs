namespace RotationSolver.Rotations.Tank.DarkKnight;

public partial class DarkKnightRotation
{
	/// <summary>
	/// Offers Unmend on an enemy that attacks a party member who is no tank, while Provoke does not come back within
	/// this GCD, and returns whether it can be used. Only outside PvP and with the tank stance on; not where the area
	/// combo fetches the enemy.
	/// </summary>
	protected override bool ProvokeGCD(out IAction? act) => TankRangedPickUp(UnmendPvE, out act);
}
