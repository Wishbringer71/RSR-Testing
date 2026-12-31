using Dalamud.Interface.Colors;
using Dalamud.Interface.Windowing;
using RotationSolver.UI.Windows;
namespace RotationSolver.UI;

/// <summary>
/// The fork's diagnostic lines, where they can be read during a fight.
///
/// They used to live only in the configuration window - the AoE store and the last rated hit in the
/// list tab, the potion reason in the action detail behind Debug Mode, the rotation's own status in
/// the rotation tab - and nobody has that window open while fighting. A line that is only visible
/// when the fight is over is a later evaluation, not a decision in the fight; this window shows the same
/// lines while the decision is being made.
/// </summary>
internal sealed class DiagnosticsWindow : Window
{
	private const ImGuiWindowFlags BaseFlags = FullCtrlWindow.BaseFlags
		| ImGuiWindowFlags.AlwaysAutoResize
		| ImGuiWindowFlags.NoCollapse
		| ImGuiWindowFlags.NoResize;

	public DiagnosticsWindow()
		: base("RSR Diagnostics###" + nameof(DiagnosticsWindow), BaseFlags)
	{
		// Escape belongs to the game, not to a display that is meant to stay (A1597).
		RespectCloseHotkey = false;
	}

	/// <summary>
	/// Sets the window's background color and its flags from the settings for no mouse input and no moving.
	/// </summary>
	public override void PreDraw()
	{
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
		base.PreDraw();
	}

	/// <summary>
	/// Restores the background color and turns the ShowDiagnosticsWindow setting off when the player closed the window
	/// by its button.
	/// </summary>
	public override void PostDraw()
	{
		ImGui.PopStyleColor();
		base.PostDraw();
		WindowCloseButton.TurnOffIfCloseButtonPressed(this, Service.Config.ShowDiagnosticsWindow);
	}

	/// <summary>
	/// Draws the live diagnostics: the rotation's own status, the area damage table, the last area heal weighed, held
	/// defenses, Walking Dead, withheld movement actions and why each enabled HP potion does not go.
	/// </summary>
	public override void Draw()
	{
		LockedWindow.KeepInSight(Service.Config.IsInfoWindowNoMove);
		var rotation = DataCenter.CurrentRotation;
		if (rotation != null)
		{
			ImGui.TextColored(ImGuiColors.DalamudViolet, rotation.Name);
			rotation.DisplayRotationStatus();
			ImGui.Separator();
		}

		ImGui.TextColored(ImGuiColors.DalamudViolet, "AoE damage table");
		ImGui.Text($"Damage potential recorded: {OtherConfiguration.HostileCastingAreaPotential.Count}"
			+ $" of {OtherConfiguration.HostileCastingArea.Count}");
		var store = OtherConfiguration.AreaPotentialStoreState;
		ImGui.TextColored(
			store.Contains("FAILED") || store.Contains("MISMATCH") || store.Contains("NOT SAVED") ? ImGuiColors.DalamudRed : ImGuiColors.DalamudGrey,
			"Store: " + store);
		ImGui.TextColored(ImGuiColors.DalamudGrey, "Last hit: " + DataCenter.AreaMeasurementLastOutcome);
		ImGui.TextColored(ImGuiColors.DalamudGrey, "Casts this session: " + DataCenter.AreaMeasurementTallyText);
		ImGui.TextColored(DataCenter.EffectHandlerErrors > 0 ? ImGuiColors.DalamudRed : ImGuiColors.DalamudGrey,
			"Effect handler: " + $"{DataCenter.EffectSetsReceived} sets, {DataCenter.EnemyEffectSets} from enemies, "
			+ $"{DataCenter.EnemyHitsOnPlayer} hit you, {DataCenter.EffectHandlerErrors} errors");
		if (DataCenter.EffectHandlerFirstError.Length > 0)
		{
			ImGui.TextColored(ImGuiColors.DalamudRed, "First error: " + DataCenter.EffectHandlerFirstError);
		}
		if (OtherConfiguration.HostileCastingArea.Count == 0)
		{
			ImGui.TextColored(ImGuiColors.DalamudRed, "AoE list empty - nothing can be measured");
		}
		ImGui.Separator();

		ImGui.TextColored(ImGuiColors.DalamudViolet, "Area heal around you");
		if (DataCenter.LastSelfCentredHeal is { } heal)
		{
			var verdict = heal.HurtInRadius < heal.Required
				? "too few in the radius who can take it"
				: heal.InNeed ? "someone in the radius is under its heal ratio - it may go" : "nobody in the radius under its heal ratio";
			ImGui.Text($"{heal.Action}: {heal.HurtInRadius} in the radius who can take it (hurt, alive, without its effect), {heal.Required} asked for - {verdict}"
				+ $" ({(DateTime.UtcNow - heal.At).TotalSeconds:F0} s ago)");
		}
		else
		{
			ImGui.TextColored(ImGuiColors.DalamudGrey, "No area heal around you has been weighed for healing yet.");
		}
		ImGui.Separator();

		// A defense that waits looks exactly like one that was never asked; this says, per job rule,
		// whether it last held or gave way because a member was in danger. Cleared with the fight.
		if (!DataCenter.DefenseHolds.IsEmpty)
		{
			ImGui.TextColored(ImGuiColors.DalamudViolet, "Defense hold");
			foreach (var hold in DataCenter.DefenseHolds.Values)
			{
				ImGui.Text($"{hold.Rule}: {(hold.Held ? "held" : "gave way - " + hold.Why)} ({(DateTime.UtcNow - hold.At).TotalSeconds:F0} s ago)");
			}
			ImGui.Separator();
		}

		// The same verdict the AoE list shows, here because that list is closed during a fight.
		if (Service.Config.HoldProactiveMitigationForSmallCast)
		{
			ImGui.Text("Predicted mitigation held for the small cast it came with, this session: "
				+ $"{DataCenter.ProactiveMitigationHeld.Count} action(s); no longer held after a larger hit: {DataCenter.SmallCastHoldRefuted.Count}");
			ImGui.Separator();
		}

		// Shown only while someone is under Walking Dead: whether the heal hold still trusts his own
		// attacks, and if not, which condition released it.
		foreach (var member in DataCenter.PartyMembers)
		{
			if (member != null && member.HasStatus(false, StatusID.WalkingDead))
			{
				member.WalkingDeadCarriedBySelfHeal(out var why);
				ImGui.TextColored(ImGuiColors.DalamudViolet, "Walking Dead");
				ImGui.Text($"{member.Name}: {why}");
				ImGui.Separator();
			}
		}

		ImGui.TextColored(ImGuiColors.DalamudViolet, "Movement safety");
		if (DataCenter.LastMoveSafetyRefusal is { } refusal)
		{
			ImGui.Text($"Last withheld: {refusal.Action} - {refusal.Why} ({(DateTime.UtcNow - refusal.At).TotalSeconds:F0} s ago)");
		}
		else
		{
			ImGui.TextColored(ImGuiColors.DalamudGrey, Service.Config.BmrSafetyCheckAuto
				? "Nothing withheld yet. A gap closer at 0 y to its target is never withheld."
				: "The check is off: nothing is withheld.");
		}

		if (DataCenter.LastMoveSafetyUnmeasured is { } unmeasured)
		{
			ImGui.Text($"Withheld without a target to measure: {unmeasured.Action} ({(DateTime.UtcNow - unmeasured.At).TotalSeconds:F0} s ago)");
		}
		ImGui.Separator();

		ImGui.TextColored(ImGuiColors.DalamudViolet, "HP potions");
		var gate = !DataCenter.InCombat
			? "out of combat - potions are not offered"
			: DataCenter.IsHostileCastingTankBusterAtMe || DataCenter.BMRTankbusterImminent
				? "in combat, tankbuster: the HP threshold is dropped"
				: "in combat: the HP threshold applies";
		ImGui.Text("Trigger: " + gate);

		var anyEnabled = false;
		foreach (var potion in CustomRotation.HpPotions)
		{
			if (!potion.IsEnabled)
			{
				continue;
			}

			anyEnabled = true;
			ImGui.Text($"{potion.Name}: {potion.DescribeBlock()}");
		}

		if (!anyEnabled)
		{
			ImGui.TextColored(ImGuiColors.DalamudGrey, "No HP potion is enabled in the action list.");
		}
	}
}
