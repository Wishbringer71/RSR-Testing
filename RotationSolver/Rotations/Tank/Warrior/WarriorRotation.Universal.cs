namespace RotationSolver.Rotations.Tank.Warrior;

public partial class WarriorRotation
{
	/// <summary>
	/// Whether RSR spends the Beast Gauge on one target, with Fell Cleave or, before it is learned, Inner Beast
	/// (concept 14, "Alle Jobs: warten auf eine Aktion, die RSR nicht drückt", A1858).
	/// </summary>
	private static bool BeastGaugeIsSpent => DataCenter.CurrentRotation is not WarriorRotation warrior
		|| Presses(warrior.FellCleavePvE.Info.EnoughLevelAndQuest() ? warrior.FellCleavePvE : warrior.InnerBeastPvE);
}
