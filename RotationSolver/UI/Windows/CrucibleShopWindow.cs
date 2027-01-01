using RotationSolver.Rotations.Limited.Beastmaster;
using Dalamud.Interface;
using ECommons.DalamudServices;
using RebornMaterial;
namespace RotationSolver.UI.Windows;

/// <summary>
/// K10 of the Crucible (concept 21, Laden, A569; feed for the final fight, K14, A631): while a shop on a board is open and the
/// beastmaster rotation runs, what RSR recommends buying, why, what it weighs the protective gear against, a button that buys
/// the list, and the feed for the final fight. Nothing is bought or sold without the click (decision C, A533; A1027).
/// </summary>
internal sealed class CrucibleShopWindow : RecommendationWindow
{
	/// <summary>
	/// Creates the Crucible shop window under its fixed title; it opens and closes with DrawConditions, asked by
	/// RecommendationWindow.
	/// </summary>
	public CrucibleShopWindow() : base("RSR - Crucible shop")
	{
	}

	public override bool DrawConditions()
	{
		return Svc.ClientState.IsLoggedIn && DataCenter.CurrentRotation is BeastmasterRotation && BeastmasterRotation.CrucibleShopOpen;
	}

	/// <summary>
	/// Draws the Crucible shop window: what to buy with price, reason and the tokens left, what to sell first, and the
	/// feed for the final fight, which is bought by hand. Its button, Buy or Sell and buy, requests the purchase and is
	/// usable only when there is something to buy or sell.
	/// </summary>
	protected override void DrawContent()
	{
		var picks = BeastmasterRotation.CrucibleShopRecommendation;
		var (tokens, left) = BeastmasterRotation.CrucibleShopTokens;
		using (Section("crucible_shop", Loc.Text("Buy"), FontAwesomeIcon.ShoppingCart, Loc.Text("{0} tokens, {1} left after these", tokens, left)))
		{
			if (picks.Count == 0)
			{
				Note(Loc.Text("Nothing here adds safety within your tokens and slots."));
			}

			using (var list = List("##crucible_shop_picks", picks.Count))
			{
				for (var i = 0; i < picks.Count; i++)
				{
					list.Item(i);
					Line(picks[i].Name, $"{picks[i].Price}");
					Note(picks[i].Why.Shown);
				}
			}

			if (!BeastmasterRotation.CrucibleShopBasis.IsEmpty)
			{
				Note(Loc.Text("Gear weighed against {0}.", BeastmasterRotation.CrucibleShopBasis));
			}
		}

		// A1009: pieces with no use on the way left whose slot the spoils to come need. A1027: sold by "Sell and buy".
		var sells = BeastmasterRotation.CrucibleShopSells;
		if (sells.Count > 0)
		{
			using (Section("crucible_sell", Loc.Text("Sell"), FontAwesomeIcon.Coins, Loc.Text("sold first by Sell and buy")))
			{
				foreach (var sell in sells)
				{
					Line(sell.Name, $"+{sell.Tokens}");
					Note(sell.Why.Shown);
				}
			}
		}

		// K14 (A631, A657): feed for the final fight, for the free feed slots of its plan; bought and fed by hand.
		var feed = BeastmasterRotation.CrucibleFeedRecommendation;
		if (feed.Count > 0 || !BeastmasterRotation.CrucibleFeedNote.IsEmpty)
		{
			using (Section("crucible_feed", Loc.Text("Feed for the final fight"), FontAwesomeIcon.Utensils, Loc.Text("buy and feed by hand")))
			{
				foreach (var pick in feed)
				{
					Line($"{pick.Feed} -> {BeastmasterRotation.FamiliarName(pick.Pet)}", $"{pick.Price}",
						pick.Affordable ? M3Severity.Success : M3Severity.Warning);
					Note(pick.Affordable ? pick.Why.Shown : Loc.Text("{0}; beyond the tokens the list leaves", pick.Why));
				}

				Note(BeastmasterRotation.CrucibleFeedNote.Shown);
			}
		}

		// A816: the purchase and its status below the scrolled content, always in sight.
		Footer();
		if (Action("##crucible_shop_buy", sells.Count > 0 ? Loc.Text("Sell and buy") : Loc.Text("Buy"), FontAwesomeIcon.ShoppingCart, picks.Count > 0 || sells.Count > 0))
		{
			BeastmasterRotation.RequestCrucibleShop();
		}

		Note(BeastmasterRotation.CrucibleShopStatus.Shown);
	}
}
