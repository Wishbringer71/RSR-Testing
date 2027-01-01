using RotationSolver.Rotations.Limited.Beastmaster;
using Dalamud.Interface;
using ECommons.DalamudServices;
using RebornMaterial;
namespace RotationSolver.UI.Windows;

/// <summary>
/// K13 of the Crucible (concept 21, A578): while a treasure on a board is open and the beastmaster rotation runs, the offer RSR
/// recommends, why, and a button that takes it. Nothing is taken without the click.
/// </summary>
internal sealed class CrucibleTreasureWindow : RecommendationWindow
{
	/// <summary>
	/// Creates the Crucible treasure window under its fixed title; it opens and closes with DrawConditions, asked by
	/// RecommendationWindow.
	/// </summary>
	public CrucibleTreasureWindow() : base("RSR - Crucible treasure")
	{
	}

	public override bool DrawConditions()
	{
		return Svc.ClientState.IsLoggedIn && DataCenter.CurrentRotation is BeastmasterRotation && BeastmasterRotation.CrucibleTreasureOpen;
	}

	/// <summary>
	/// Draws the treasure window: every offer with its verdict, the recommended one first and marked, or a note that
	/// nothing is recommended. The button requests taking the recommended offer and is disabled without one; below it
	/// stands what the last take did.
	/// </summary>
	protected override void DrawContent()
	{
		var pick = BeastmasterRotation.CrucibleTreasureRecommendation;
		using (Section("crucible_treasure", Loc.Text("Take"), FontAwesomeIcon.Gift, Loc.Text("each offer, what it brings you over the rest of the board")))
		{
			if (pick == null)
			{
				Note(Loc.Text("Nothing recommended: no offer adds safety or damage, and the gear here would harm you."));
			}

			// A656: every offer with its reason, the recommended one first and marked.
			var offers = BeastmasterRotation.CrucibleTreasureOffers;
			using var list = List("##crucible_treasure_offers", offers.Count);
			var index = 0;
			foreach (var offer in offers)
			{
				if (offer.Recommended)
				{
					list.Item(index++);
					Line(offer.Name, Loc.Text("take"));
					Note(offer.Verdict.Shown);
				}
			}

			foreach (var offer in offers)
			{
				if (!offer.Recommended)
				{
					list.Item(index++);
					Line(offer.Name, Loc.Text("offer {0}", offer.Row + 1), M3Severity.Neutral);
					Note(offer.Verdict.Shown);
				}
			}
		}

		Footer();
		if (Action("##crucible_treasure_take", Loc.Text("Take"), FontAwesomeIcon.HandHolding, pick != null))
		{
			BeastmasterRotation.RequestCrucibleTreasure();
		}

		Note(BeastmasterRotation.CrucibleTreasureStatus.Shown);
	}
}
