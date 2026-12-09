namespace RotationSolver.Rotations.Tank.Warrior;

public partial class WarriorRotation
{
	/// <summary>Concept 03, "Ein Gegner auf einem Nicht-Tank, während Provozieren abklingt" (A1035).</summary>
	protected override bool ProvokeGCD(out IAction? act) => TankRangedPickUp(TomahawkPvE, out act);
}
