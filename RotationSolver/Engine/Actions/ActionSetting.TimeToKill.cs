namespace RotationSolver.Engine.Actions;

public partial class ActionSetting
{
	/// <summary>
	/// The default "Time to kill" the action had before it got the present one, for stored settings that recorded no default:
	/// null where it never changed. Without it such a setting reads as the player's own value and never takes the new default
	/// (concept 03, "Das Ende der Gruppe", A1584).
	/// </summary>
	internal float? TimeToKillBefore { get; set; }
}
