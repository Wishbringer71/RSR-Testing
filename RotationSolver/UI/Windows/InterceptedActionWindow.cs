using Dalamud.Interface.Colors;
using Dalamud.Interface.Windowing;
using RebornMaterial;

namespace RotationSolver.UI.Windows;

internal class InterceptedActionWindow : Window
{
	private const ImGuiWindowFlags BaseFlags = FullControlWindow.BaseFlags
		| ImGuiWindowFlags.AlwaysAutoResize
		| ImGuiWindowFlags.NoCollapse
		| ImGuiWindowFlags.NoTitleBar
		| ImGuiWindowFlags.NoResize;

	public InterceptedActionWindow()
		: base(nameof(InterceptedActionWindow), BaseFlags)
	{
		// Escape belongs to the game, not to a display that is meant to stay (A1597).
		RespectCloseHotkey = false;
	}

	private M3.FontScope _font;

	public override void PreDraw()
	{
		_font = M3.PushBody();
		ImGui.PushStyleColor(ImGuiCol.WindowBg, Service.Config.InfoWindowBg);

		Flags = BaseFlags;
		if (Service.Config.IsInfoWindowNoInputs)
		{
			Flags |= ImGuiWindowFlags.NoInputs;
		}
		if (Service.Config.IsInfoWindowNoMove)
		{
			Flags |= ImGuiWindowFlags.NoMove;
		}
		ImGui.PushStyleVar(ImGuiStyleVar.WindowBorderSize, 0);
		base.PreDraw();
	}

	public override void PostDraw()
	{
		ImGui.PopStyleColor();
		ImGui.PopStyleVar();
		_font.Dispose();
		_font = default;
		base.PostDraw();
	}

	public override unsafe void Draw()
	{
		LockedWindow.KeepInSight(Service.Config.IsInfoWindowNoMove);
		var gcdWidth = FullControlWindow.NextGcdSize;
		var abilityWidth = FullControlWindow.NextAbilitySize;
		var totalWidth = gcdWidth + abilityWidth + ImGui.GetStyle().ItemSpacing.X;

		var title = Loc.Text("Intercept System");
		ImGui.SetCursorPosX(ImGui.GetCursorPosX() + MathF.Max(0f, (totalWidth - ImGui.CalcTextSize(title).X) / 2));
		ImGui.TextColored(M3.TextColor(ImGuiColors.DalamudYellow), title);

		ImGui.Spacing();

		var cur = DataCenter.CurrentInterceptedAction;

		if (cur == null || !DataCenter.IsCommanded(cur))
		{
			ImGui.TextColored(M3.TextColor(ImGuiColors.DalamudGrey), Loc.Text("No intercepted actions queued."));
			return;
		}

		ImGui.TextColored(M3.TextColor(ImGuiColors.DalamudWhite), Loc.Text("Current Intercepted Action"));
		FullControlWindow.DrawIAction(cur, gcdWidth, 1);
	}
}
