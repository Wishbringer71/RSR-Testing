namespace RotationSolver.Rotations.Tank.DarkKnight;

public partial class DarkKnightRotation
{
	/// <summary>Concept 02, "Ein Gegner auf einem Nicht-Tank, während Herausforderung abklingt" (A1035).</summary>
	protected override bool ProvokeGCD(out IAction? act) => TankRangedPickUp(UnmendPvE, out act);
}
