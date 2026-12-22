using ECommons.Logging;

namespace RotationSolver.Configuration;

/// <summary>
/// Concept 24, "Schreiben von Dateien: verweigert ist kein Fehler" (A1233): the settings are saved on the game thread, many
/// from a window being drawn. An exception there has Dalamud replace every window of RSR with its error window, and at
/// unload it left out the learned tables and everything still to be unhooked. So the game thread tries once and never
/// throws for a file; refused, a pool thread tries again.
/// </summary>
internal static class SettingsFile
{
	// Static: restoring a backup replaces the settings object, and a retry of the old one must not overwrite the new.
	private static readonly Lock _lock = new();
	private static int _saves;

	/// <summary>Whether the last save reached the file.</summary>
	internal static bool OnDisk { get; private set; } = true;

	/// <summary>The retry of the last refused save; the unload waits for it.</summary>
	internal static Task Retry { get; private set; } = Task.CompletedTask;

	internal static void Write(string path, string json)
	{
		lock (_lock)
		{
			var save = ++_saves;
			OnDisk = FileReplace.TryWrite(path, json, out var refusal);
			if (OnDisk)
			{
				return;
			}

			FileReplace.TraceRefused(path, 1, refusal);
			Retry = Task.Run(() => TryAgain(path, json, save));
		}
	}

	private static void TryAgain(string path, string json, int save)
	{
		var refusal = string.Empty;
		for (var attempt = 2; attempt <= FileReplace.Attempts; attempt++)
		{
			Thread.Sleep(FileReplace.PauseMs);
			lock (_lock)
			{
				// A newer save took over with the newer settings.
				if (save != _saves)
				{
					return;
				}

				OnDisk = FileReplace.TryWrite(path, json, out refusal);
				if (OnDisk)
				{
					FileReplace.TraceWritten(path, attempt);
					return;
				}
			}

			FileReplace.TraceRefused(path, attempt, refusal);
		}

		PluginLog.Warning($"The settings could not be written ({refusal}); the next save writes them.");
		DefenseTrace.Line($"save: {Path.GetFileName(path)} NOT written ({refusal}) - kept in memory, written with the next save");
	}
}
