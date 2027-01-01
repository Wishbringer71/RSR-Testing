using Dalamud.Interface.Windowing;
namespace RotationSolver.UI;

/// <summary>
/// Lets the close button in a window's title bar close it for good.
/// </summary>
/// <remarks>
/// The plugin sets IsOpen from the window's show setting on every framework update
/// (RotationSolverPlugin.UpdateDisplayWindow), so the X closed the window for one frame and the
/// next update opened it again: it could only be closed from the settings. Dalamud sets IsOpen to
/// false for the X, Escape and the gamepad back button while it draws the window, and calls
/// PostDraw after that in the same frame (WindowHost.Draw). The plugin closes windows from the
/// framework update instead, and a closed window is not drawn, so PostDraw never sees that case.
/// The window does not listen to Escape (RespectCloseHotkey is false), and the back button, which
/// has no such switch, is left out here: what remains is the X, and the setting follows it. The
/// other two belong to the game and only have to hit a window that still has the focus (A1597).
/// </remarks>
internal static class WindowCloseButton
{
	/// <summary>
	/// Turns the window's show setting off and saves it if the window was just closed while the setting is on, unless
	/// the gamepad's right face button is pressed. Must be called from PostDraw.
	/// </summary>
	public static void TurnOffIfCloseButtonPressed(Window window, ConditionBoolean showSetting)
	{
		if (window.IsOpen || !showSetting.Value || ImGui.IsKeyPressed(ImGuiKey.GamepadFaceRight))
		{
			return;
		}

		showSetting.Value = false;
		Service.Config.Save();
	}
}
