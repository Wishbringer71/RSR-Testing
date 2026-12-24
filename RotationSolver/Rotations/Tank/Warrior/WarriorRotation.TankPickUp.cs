namespace RotationSolver.Rotations.Tank.Warrior;

public partial class WarriorRotation
{
	/// <summary>Concept 02, "Ein Gegner auf einem Nicht-Tank, während Herausforderung abklingt" (A1035).</summary>
	protected override bool ProvokeGCD(out IAction? act) => TankRangedPickUp(TomahawkPvE, out act);
}
