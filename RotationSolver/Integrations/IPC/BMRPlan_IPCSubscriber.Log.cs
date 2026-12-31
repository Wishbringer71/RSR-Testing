using ECommons.Logging;

namespace RotationSolver.Integrations.IPC;

internal static partial class BMRPlan_IPCSubscriber
{
	private static string? _lastLogged;

	// The plan is polled every few seconds: a line per poll pushed the lines that show a fault out of the log (concept 24,
	// "Schreiben von Dateien: verweigert ist kein Fehler", A1233). The seconds left are not named; they change every poll.
	/// <summary>
	/// Writes a debug line to the plugin log unless it is the same as the last one written here. The plan is polled
	/// every few seconds, and a line per poll pushed the lines that show a fault out of the log; callers leave out the
	/// seconds left, which change every poll.
	/// </summary>
	private static void LogChange(string line)
	{
		if (line != _lastLogged)
		{
			_lastLogged = line;
			PluginLog.LogDebug($"[BMRPlan_IPCSubscriber] {line}");
		}
	}

	/// <summary>
	/// Writes the number and names of the planned actions to the debug log, only when the text differs from the last
	/// line logged.
	/// </summary>
	private static void LogPlan(List<BMRPlannedAction> plan)
	{
		List<string> actions = new(plan.Count);
		foreach (var action in plan)
		{
			actions.Add($"{action.OptionName} ({action.ActionId})");
		}

		LogChange($"{plan.Count} planned action(s){(plan.Count > 0 ? ": " : string.Empty)}{string.Join(", ", actions)}");
	}
}
