using ECommons.DalamudServices;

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
	}
}
