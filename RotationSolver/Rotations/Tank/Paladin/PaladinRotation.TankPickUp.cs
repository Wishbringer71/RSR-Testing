namespace RotationSolver.Rotations.Tank.Paladin;

public partial class PaladinRotation
{
	/// <summary>Concept 03, "Ein Gegner auf einem Nicht-Tank, während Provozieren abklingt" (A1035).</summary>
	protected override bool ProvokeGCD(out IAction? act) => TankRangedPickUp(ShieldLobPvE, out act);
}
