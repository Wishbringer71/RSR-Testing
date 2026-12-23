namespace RotationSolver.Commands;

public static partial class CommandTypeExtensions
{
	// The names the state and control windows show, so the server bar and the toast say the same word.
	private static string StateName(StateCommandType stateType) => stateType switch
	{
		StateCommandType.Off => Loc.Text("Off"),
		StateCommandType.Auto => Loc.Text("Auto"),
		StateCommandType.TargetOnly => Loc.Text("Target only"),
		StateCommandType.Manual => Loc.Text("Manual"),
		StateCommandType.Henched => Loc.Text("Henched"),
		_ => stateType.ToString(),
	};
}
