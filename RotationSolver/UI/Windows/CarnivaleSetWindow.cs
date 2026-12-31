using RotationSolver.Rotations.Limited.BlueMage;
using Dalamud.Interface;
using ECommons.DalamudServices;
using RebornMaterial;
namespace RotationSolver.UI.Windows;

/// <summary>
/// A627 (concept 22, "Satz je Stufe aus den Stufenführern"): while the Masked Carnivale briefing is open and a Blue Mage
/// rotation runs, the spells Blue Academy's guide names for the chosen stage, and a button that puts them into the active
/// set. Nothing changes without the click.
/// </summary>
internal sealed class CarnivaleSetWindow : RecommendationWindow
{
	/// <summary>
	/// Creates the Masked Carnivale window under its fixed title; it opens and closes with DrawConditions, asked by
	/// RecommendationWindow.
	/// </summary>
	public CarnivaleSetWindow() : base("RSR - Masked Carnivale set")
	{
	}

	public override bool DrawConditions()
	{
		return Svc.ClientState.IsLoggedIn && DataCenter.CurrentRotation is BlueMageRotation && BlueMageRotation.CarnivaleStage > 0;
	}

	/// <summary>
	/// Draws the Masked Carnivale window: arrows to change the stage, the guide's spells for it with whether each is in
	/// the set, would be added or is not learned, whether it is required and what it replaces, then the Apply button
	/// and its status. Only the click writes the set; the button is off without spells or while writing.
	/// </summary>
	protected override void DrawContent()
	{
		if (Action("##carnivale_previous", "", FontAwesomeIcon.ChevronLeft))
		{
			BlueMageRotation.ShiftCarnivaleStage(-1);
		}

		ImGui.SameLine();
		Title(Loc.Text("Stage {0}: {1}", BlueMageRotation.CarnivaleStage, BlueMageRotation.CarnivaleStageName));
		ImGui.SameLine();
		if (Action("##carnivale_next", "", FontAwesomeIcon.ChevronRight))
		{
			BlueMageRotation.ShiftCarnivaleStage(1);
		}

		var picks = BlueMageRotation.CarnivaleProposal;
		using (Section("carnivale_set", Loc.Text("Spells for this stage"), FontAwesomeIcon.BookOpen, Loc.Text("mage.blue stage guides")))
		{
			if (picks.Count == 0)
			{
				Note(Loc.Text("Blue Academy's guide names no spell for this stage."));
			}

			using var list = List("##carnivale_picks", picks.Count);
			for (var i = 0; i < picks.Count; i++)
			{
				list.Item(i);
				var pick = picks[i];
				Line(pick.Text.Shown, pick.Spell == 0 ? Loc.Text("not learned") : pick.InSet ? Loc.Text("in set") : Loc.Text("adds"),
					pick.Spell == 0 ? M3Severity.Warning : pick.InSet ? M3Severity.Info : M3Severity.Success);
				var weight = pick.Required ? Loc.Text("required") : Loc.Text("recommended");
				Note(pick.Replaces is { } replaced ? $"{weight} - {replaced.Shown}" : weight);
			}
		}

		Footer();
		if (Action("##carnivale_apply", Loc.Text("Apply"), FontAwesomeIcon.Check, picks.Count > 0 && !BlueMageRotation.CarnivaleApplying))
		{
			BlueMageRotation.RequestCarnivaleSet();
		}

		Note(BlueMageRotation.CarnivaleStatus.Shown);
	}
}
