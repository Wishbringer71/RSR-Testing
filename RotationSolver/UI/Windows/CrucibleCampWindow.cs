using RotationSolver.Rotations.Limited.Beastmaster;
using Dalamud.Interface;
using ECommons.DalamudServices;
using RebornMaterial;
namespace RotationSolver.UI.Windows;

/// <summary>
/// K10 and K14 of the Crucible (concept 21, A564, A631): while a campsite is open and the beastmaster rotation runs, whom RSR
/// selects to rest and why, and at the last campsite before the final fight whom to rest for it, with a button that selects
/// them; while a familiar is to be fed, whom the feed is meant for. Resting and feeding stay the player's clicks.
/// </summary>
internal sealed class CrucibleCampWindow : RecommendationWindow
{
	/// <summary>
	/// Creates the Crucible campsite window under its fixed title; it opens and closes with DrawConditions, asked by
	/// RecommendationWindow.
	/// </summary>
	public CrucibleCampWindow() : base("RSR - Crucible campsite")
	{
	}

	/// <summary>
	/// True while the player is logged in with a Beastmaster rotation and either a Crucible campsite is open or a
	/// familiar is being picked for a feed.
	/// </summary>
	public override bool DrawConditions()
	{
		return Svc.ClientState.IsLoggedIn && DataCenter.CurrentRotation is BeastmasterRotation
			&& (BeastmasterRotation.CrucibleCampOpen || !BeastmasterRotation.CrucibleFeedTarget.IsEmpty);
	}

	/// <summary>
	/// Draws the campsite window. While a familiar is being fed it shows only whom the feed is meant for. Otherwise it
	/// shows what is selected to rest and why and, if there is a recommendation for the final fight, each familiar with
	/// its share and reason, the outcome and a button that requests the selection.
	/// </summary>
	protected override void DrawContent()
	{
		if (!BeastmasterRotation.CrucibleFeedTarget.IsEmpty)
		{
			using (Section("crucible_feeding", Loc.Text("Feeding"), FontAwesomeIcon.Utensils))
			{
				Line(BeastmasterRotation.CrucibleFeedTarget.Shown);
			}

			return;
		}

		using (Section("crucible_camp", Loc.Text("Campsite"), FontAwesomeIcon.Campground))
		{
			Note(BeastmasterRotation.CrucibleCampSummary.Shown);
		}

		var picks = BeastmasterRotation.CrucibleCampRecommendation;
		if (picks.Count == 0)
		{
			return;
		}

		using (Section("crucible_camp_final", Loc.Text("Rest for the final fight"), FontAwesomeIcon.Bed, Loc.Text("last campsite before it")))
		{
			using (var list = List("##crucible_camp_picks", picks.Count))
			{
				for (var i = 0; i < picks.Count; i++)
				{
					list.Item(i);
					Line(BeastmasterRotation.FamiliarName(picks[i].Pet), $"{picks[i].Share:P0}", M3Severity.Info);
					Note(picks[i].Why.Shown);
				}
			}

			Note(BeastmasterRotation.CrucibleCampOutcome.Shown);
		}

		Footer();
		if (Action("##crucible_camp_apply", Loc.Text("Apply"), FontAwesomeIcon.Check))
		{
			BeastmasterRotation.RequestCrucibleCamp();
		}
	}
}
