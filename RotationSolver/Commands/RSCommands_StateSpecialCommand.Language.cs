namespace RotationSolver.Commands;

public static partial class RSCommands
{
	// Empty until the first change of state: named at load, "Off" would stay in the language of that moment.
	/// <summary>
	/// Returns the text of the current state, or the name of Off in the language of the moment while no change of state
	/// has set one yet; never empty.
	/// </summary>
	private static string State() => _stateString.Length == 0 ? StateCommandType.Off.ToStateString() : _stateString;
}
