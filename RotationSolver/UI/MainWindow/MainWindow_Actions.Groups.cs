namespace RotationSolver.UI;

public partial class MainWindow
{
	/// <summary>
	/// The heading of a group of actions in the player's language; <see cref="Updaters.RotationUpdater.GroupActions"/>
	/// keeps the English word as the key the groups are sorted and looked up by.
	/// </summary>
	private static string ActionGroupName(string key) => key switch
	{
		"System Action" => Loc.Text("System actions"),
		"Role Action" => Loc.Text("Role actions"),
		"PvP Limit Break" => Loc.Text("PvP Limit Break"),
		"Limit Break" => Loc.Text("Limit Break"),
		"Duty Action" => Loc.Text("Duty actions"),
		"GCD-Friendly" => Loc.Text("GCD - friendly"),
		"GCD-Attack" => Loc.Text("GCD - attack"),
		"oGCD-Friendly" => Loc.Text("oGCD - friendly"),
		"oGCD-Attack" => Loc.Text("oGCD - attack"),
		"Item" => Loc.Text("Items"),
		_ => key,
	};
}
