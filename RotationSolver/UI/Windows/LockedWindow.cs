namespace RotationSolver.UI.Windows;

/// <summary>
/// Concept 03, "Hilfsfenster": a window locked against moving cannot be dragged back once a change of resolution or
/// monitor has left it outside the screen; ImGui keeps only a narrow rim of it in sight.
/// </summary>
internal static class LockedWindow
{
	/// <summary>
	/// Call inside the window's Begin. Moves a locked window whose middle lies outside the screen fully into it, onto the game's
	/// monitor; one the player pushed partly over the edge stays where it is.
	/// </summary>
	internal static void KeepInSight(bool locked)
	{
		if (!locked)
		{
			return;
		}

		var position = ImGui.GetWindowPos();
		var size = ImGui.GetWindowSize();
		var middle = position + (size / 2);
		var main = ImGui.GetMainViewport();
		if (Holds(main.WorkPos, main.WorkSize, middle))
		{
			return;
		}

		// With Dalamud's multi-monitor windows it may stand on another monitor; its own viewport moves with it and says nothing.
		if ((ImGui.GetIO().ConfigFlags & ImGuiConfigFlags.ViewportsEnable) != 0)
		{
			var monitors = ImGui.GetPlatformIO().Monitors;
			for (var i = 0; i < monitors.Size; i++)
			{
				if (Holds(monitors[i].WorkPos, monitors[i].WorkSize, middle))
				{
					return;
				}
			}
		}

		// The upper left corner wins for a window larger than the screen.
		ImGui.SetWindowPos(Vector2.Max(Vector2.Min(position, main.WorkPos + main.WorkSize - size), main.WorkPos));
	}

	/// <summary>
	/// Returns whether the point lies inside the rectangle given by its upper-left corner and size, edges included.
	/// </summary>
	private static bool Holds(Vector2 min, Vector2 size, Vector2 point)
		=> point.X >= min.X && point.Y >= min.Y && point.X <= min.X + size.X && point.Y <= min.Y + size.Y;
}
