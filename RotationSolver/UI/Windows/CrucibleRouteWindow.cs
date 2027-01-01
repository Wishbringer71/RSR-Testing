using RotationSolver.Rotations.Limited.Beastmaster;
using Dalamud.Interface;
using ECommons.DalamudServices;
using RebornMaterial;
namespace RotationSolver.UI.Windows;

/// <summary>
/// K10 "Weg" of the Crucible (concept 21, A632): between fights on a board and with a fork ahead, each way with where its next
/// fight leaves the player and the final fight's healers, and the way RSR recommends. Walking stays the player's.
/// </summary>
internal sealed class CrucibleRouteWindow : RecommendationWindow
{
	/// <summary>
	/// Creates the Crucible route window under its fixed title; it opens and closes with DrawConditions, asked by
	/// RecommendationWindow.
	/// </summary>
	public CrucibleRouteWindow() : base("RSR - Crucible route")
	{
	}

	public override bool DrawConditions()
	{
		return Svc.ClientState.IsLoggedIn && DataCenter.CurrentRotation is BeastmasterRotation
			&& BeastmasterRotation.CrucibleRouteHint.Count > 0;
	}

	/// <summary>
	/// Draws one line per way at the next fork of the Crucible board, marked take when recommended, else safe where it
	/// counts as safe, with the expected outcome below it. The reason and the basis of the recommendation close the
	/// section.
	/// </summary>
	protected override void DrawContent()
	{
		using (Section("crucible_route", Loc.Text("Next fork"), FontAwesomeIcon.Route))
		{
			foreach (var option in BeastmasterRotation.CrucibleRouteHint)
			{
				Line(option.Way.Shown, option.Recommended ? Loc.Text("take") : option.Safe ? Loc.Text("safe") : null,
					option.Recommended ? M3Severity.Success : M3Severity.Info);
				Note(option.Outcome.Shown);
			}

			Note(BeastmasterRotation.CrucibleRouteWhy.Shown);
			Note(BeastmasterRotation.CrucibleRouteBasis.Shown);
		}
	}
}
