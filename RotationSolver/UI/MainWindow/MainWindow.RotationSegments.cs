using RebornMaterial;
using RotationSolver.Configuration.RotationConfig;

namespace RotationSolver.UI;

public partial class MainWindow
{
	/// <summary>
	/// Whether a choice of a rotation shows as a row of buttons: where the rotation asks for it, and wherever its two or
	/// three values fit beside the label in the window's language (concept 03, "Hilfsfenster", A1299).
	/// </summary>
	private static bool ShowsSegments(RotationConfigCombo combo)
	{
		return combo.IsSegmented
			|| (combo.OffersSegments && M3Widgets.SegmentedWidth(combo.Shown.Segments)
				+ ImGui.CalcTextSize(combo.DisplayName).X + M3.Space4 <= M3SettingRow.MaxControlWidth());
	}
}
