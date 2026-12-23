using RebornMaterial;

namespace RotationSolver.UI;

public partial class MainWindow
{
	/// <summary>
	/// The mark every other setting has: this option differs from its default, one click resets it, and the note after it
	/// offers to undo that (concept 18, "Rotationseinstellungen").
	/// </summary>
	private static void DrawRotationReset(IRotationConfig config, string id, in M3RowInfo row)
	{
		if (row.AccessorySize <= 0f || config.Value == config.DefaultValue)
		{
			return;
		}

		ImGui.SetCursorScreenPos(row.AccessoryPosition);
		var tooltip = string.Format(UiString.ConfigRow_ResetTooltip.GetDescription(), ShownDefault(config));
		if (!M3Widgets.IconButton($"{id}_reset", FontAwesomeIcon.Undo, tooltip, tint: M3.Scheme.Primary, diameter: row.AccessorySize))
		{
			return;
		}

		var previous = config.Value;
		var job = ConfigScope.Current;
		config.Value = config.DefaultValue;
		M3Snackbar.Show(string.Format(UiString.ConfigRow_ResetDone.GetDescription(), config.DisplayName),
			UiString.ConfigRow_Undo.GetDescription(), () =>
			{
				// The value is stored for the job played: after a change of job the undo would write into the other one.
				if (ConfigScope.Current == job)
				{
					config.Value = previous;
				}
			});
	}

	private static string ShownDefault(IRotationConfig config)
		=> config is RotationConfigCombo combo && combo.FindIndex(combo.DefaultValue) is >= 0 and var index
			? combo.Shown.Names[index]
			: config.DefaultValue;
}
