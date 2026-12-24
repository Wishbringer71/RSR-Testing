using ECommons.DalamudServices;
using ECommons.Logging;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace RotationSolver.Configuration;

internal partial class Configs
{
	/// <summary>Copies the current settings beside the settings file, before something replaces all of them.</summary>
	private static bool WriteSafetySave(ConfigStore store)
	{
		store.Flush();
		return FileReplace.TryWrite(
			Path.Combine(Path.GetDirectoryName(store.FilePath)!, "RotationSolver_SafetySave.json"), store.Serialize(), out _);
	}

	/// <summary>Resets every setting once their copy is written; without the copy nothing changes (A1299).</summary>
	internal static void ResetAllWithCopy()
	{
		if (ConfigStore.Instance is not { } store)
		{
			return;
		}

		if (!WriteSafetySave(store))
		{
			Svc.Toasts.ShowNormal(Loc.Text("Settings not reset: the copy of your current settings could not be written. Try again in a moment."));
			return;
		}

		store.ResetAll();
		Updaters.RotationUpdater.ApplyStoredOptions();
	}

	/// <summary>
	/// Whether a text holds settings, in the present format or the one before it. Anything else loads as defaults, which a
	/// restore would then put in place of the running settings (concept 24, "Schreiben von Dateien: verweigert ist kein Fehler", A1562).
	/// </summary>
	private static bool IsSettingsFile(string? text)
	{
		if (text == null)
		{
			return false;
		}

		try
		{
			var root = JObject.Parse(text);
			return root.ContainsKey("Format")
				|| (root.ContainsKey(nameof(Version)) && JsonConvert.DeserializeObject<Configs>(text) != null);
		}
		catch (Exception ex)
		{
			PluginLog.Warning($"Failed to read backup configs: {ex.Message}");
			return false;
		}
	}
}
