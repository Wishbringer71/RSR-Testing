namespace RotationSolver.Rotations.Tank.Gunbreaker;

public partial class GunbreakerRotation
{
	/// <summary>Concept 03, "Ein Gegner auf einem Nicht-Tank, während Provozieren abklingt" (A1035).</summary>
	protected override bool ProvokeGCD(out IAction? act) => TankRangedPickUp(LightningShotPvE, out act);
}
