namespace RotationSolver.Rotations.Tank.Gunbreaker;

public partial class GunbreakerRotation
{
	/// <summary>
	/// Offers Lightning Shot on an enemy that attacks a member who is no tank while Provoke does not come back within
	/// this GCD. False without the tank stance, in PvP, without an enemy to provoke, or where the area combo fetches
	/// that enemy.
	/// </summary>
	protected override bool ProvokeGCD(out IAction? act) => TankRangedPickUp(LightningShotPvE, out act);
}
