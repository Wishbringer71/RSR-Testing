namespace RotationSolver.Commands;

public static partial class RSCommands
{
	// Empty until the first change of state: named at load, "Off" would stay in the language of that moment.
	private static string State() => _stateString.Length == 0 ? StateCommandType.Off.ToStateString() : _stateString;
}
