using RotationSolver.Rotations.Limited.Beastmaster;
using Dalamud.Interface;
using ECommons.DalamudServices;
using RebornMaterial;
namespace RotationSolver.UI.Windows;

/// <summary>
/// K17 of the Crucible (concept 21, A892): while the spoils of a fight are open and the beastmaster rotation runs, which pieces
/// to take and why. Taking stays the player's click in the game's window.
/// </summary>
internal sealed class CrucibleSpoilsWindow : RecommendationWindow
{
	/// <summary>
	/// Creates the Crucible spoils window under its fixed title; it opens and closes with DrawConditions, asked by
	/// RecommendationWindow.
	/// </summary>
	public CrucibleSpoilsWindow() : base("RSR - Crucible spoils")
	{
	}

	public override bool DrawConditions()
	{
		return Svc.ClientState.IsLoggedIn && DataCenter.CurrentRotation is BeastmasterRotation && BeastmasterRotation.CrucibleSpoilsOpen;
	}

	/// <summary>
	/// Draws the Crucible spoils window: every piece left with take or leave and the reason, under the title Take all
	/// when every piece is worth it, or a note when nothing is left. It has no button; the player takes the pieces in
	/// the game's own window.
	/// </summary>
	protected override void DrawContent()
	{
		var offers = BeastmasterRotation.CrucibleSpoilsOffers;
		using (Section("crucible_spoils", BeastmasterRotation.CrucibleSpoilsTakeAll ? Loc.Text("Take all") : Loc.Text("Take"), FontAwesomeIcon.Gift,
			Loc.Text("each piece, what it brings you over the rest of the board")))
		{
			if (offers.Count == 0)
			{
				Note(Loc.Text("Nothing left to take."));
			}

			using var list = List("##crucible_spoils_pieces", offers.Count);
			var index = 0;
			foreach (var offer in offers)
			{
				list.Item(index++);
				Line(offer.Name, offer.Recommended ? Loc.Text("take") : Loc.Text("leave"), offer.Recommended ? M3Severity.Success : M3Severity.Neutral);
				Note(offer.Verdict.Shown);
			}
		}

		Footer();
		Note(Loc.Text("Take them in the game's window."));
	}
}
