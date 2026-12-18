namespace RotationSolver.Rotations.Tank.Gunbreaker;

public partial class GunbreakerRotation
{
	/// <summary>Concept 02, "Ein Gegner auf einem Nicht-Tank, während Herausforderung abklingt" (A1035).</summary>
	protected override bool ProvokeGCD(out IAction? act) => TankRangedPickUp(LightningShotPvE, out act);
}
