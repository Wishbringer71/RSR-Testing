namespace RotationSolver.UI;

internal static partial class ActionIcon
{
	/// <summary>
	/// The icon of the Control window: its cooldown as RebornMaterial draws it, or as the game's hotbars do under "Use
	/// the game's cooldown overlay" (concept 03, "Hilfsfenster", A1299).
	/// </summary>
	public static bool DrawOnControlWindow(string id, IAction? action, float size)
	{
		var showCooldown = Service.Config.ShowCooldownsAlways;
		if (!showCooldown || !Service.Config.UseOriginalCooldown || action is not { EnoughLevel: true, Cooldown.IsCoolingDown: true }
			|| action.Cooldown.RecastTimeOneChargeRaw <= 0f)
		{
			return Draw(id, action, size, showCooldown);
		}

		// One group, so the caller's SameLine and layout see one icon.
		ImGui.BeginGroup();
		var corner = ImGui.GetCursorPos();
		var pressed = Draw(id, action, size, false);
		var min = ImGui.GetItemRectMin();
		var after = ImGui.GetCursorPos();

		var recast = action.Cooldown.RecastTimeOneChargeRaw;
		var elapsed = action.Cooldown.RecastTimeElapsedRaw % recast;
		ImGuiHelper.DrawActionOverlay(corner, size, elapsed / recast);

		var seconds = ((int)MathF.Ceiling(recast - elapsed)).ToString();
		ImGuiHelper.TextShade(min + ((new Vector2(size, size) - ImGui.CalcTextSize(seconds)) / 2), seconds);

		ImGui.SetCursorPos(after);
		ImGui.EndGroup();
		return pressed;
	}
}
