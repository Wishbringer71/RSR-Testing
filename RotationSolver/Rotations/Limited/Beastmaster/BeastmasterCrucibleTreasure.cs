using ECommons.DalamudServices;
using FFXIVClientStructs.FFXIV.Client.Game.Event;
using FFXIVClientStructs.FFXIV.Client.Game.InstanceContent;
using FFXIVClientStructs.FFXIV.Component.GUI;

namespace RotationSolver.Rotations.Limited.Beastmaster;

/// <summary>
/// K13 of the Crucible (concept 21, "K13 – Schatz", A578): while a treasure on a board is open, which offer to take - the
/// shop's order with no price and one pick - and on request that pick. Nothing is taken without the click.
/// </summary>
public partial class BeastmasterRotation
{
	// The treasure window XBMContentsTreasure: up to four offers, each an XBMItem row at the window's values 6 + 5·i; taking
	// offer i is the window's callback [2, i] (Daedalus 74659a6, CrucibleAutoPilot.TakeTreasure and CrucibleAutoPilotRules,
	// recorded 25.10.2026). The game's layout of the window, not a tuned value.
	private const int TreasureFirstOffer = 6;
	private const int TreasureOfferStride = 5;
	private const int TreasureOffers = 4;
	private const int TreasureTakeCallback = 2;

	private static readonly HashSet<int> _treasureTaken = [];
	private static int? _treasureWanted;
	private static string _treasureKey = string.Empty;

	/// <summary>Whether a treasure is open and the recommendation runs, for the window.</summary>
	public static bool CrucibleTreasureOpen { get; private set; }

	/// <summary>The offer RSR recommends while a treasure is open; null when none is open or none is worth it.</summary>
	public static CrucibleShopPick? CrucibleTreasureRecommendation { get; private set; }

	/// <summary>What the take did last, for the window.</summary>
	public static Phrase CrucibleTreasureStatus { get; private set; } = Phrase.None;

	/// <summary>K13 (A656): one offer of the open treasure, its name in the client's language, and what it is worth.</summary>
	public readonly record struct CrucibleOfferVerdict(int Row, string Name, Phrase Verdict, bool Recommended);

	/// <summary>K13 (A656): every offer of the open treasure with its verdict, the recommended one marked; empty while none is open.</summary>
	public static IReadOnlyList<CrucibleOfferVerdict> CrucibleTreasureOffers { get; private set; } = [];

	/// <summary>K13: take the recommended offer.</summary>
	public static void RequestCrucibleTreasure()
	{
		_treasureWanted = CrucibleTreasureRecommendation?.Row;
	}

	/// <summary>
	/// K13: every frame with the treasure open - the recommendation (when <paramref name="recommend"/>), and the pick asked for
	/// with the window's button. With a Thief's Knife the window stays open for a second pick; the offer RSR took is left out.
	/// </summary>
	internal static unsafe void FollowCrucibleTreasure(bool recommend)
	{
		var treasure = (AtkUnitBase*)Svc.GameGui.GetAddonByName("XBMContentsTreasure").Address;
		if (!recommend || !DataCenter.IsInCrucible || InCombat || treasure == null || !treasure->IsVisible)
		{
			CrucibleTreasureOpen = false;
			CrucibleTreasureRecommendation = null;
			CrucibleTreasureOffers = [];
			_treasureTaken.Clear();
			_treasureWanted = null;
			_treasureKey = string.Empty;
			CrucibleTreasureStatus = Phrase.None;
			return;
		}

		CrucibleTreasureOpen = true;
		var offers = new List<(int Row, ushort Item, int Price)>();
		for (var i = 0; i < TreasureOffers; i++)
		{
			var index = TreasureFirstOffer + (TreasureOfferStride * i);
			if (index >= treasure->AtkValuesCount || _treasureTaken.Contains(i))
			{
				continue;
			}

			var value = treasure->AtkValues[index];
			var id = value.Type == AtkValueType.UInt ? value.UInt : value.Type == AtkValueType.Int && value.Int > 0 ? (uint)value.Int : 0u;
			if (id is > 0 and <= ushort.MaxValue)
			{
				offers.Add((i, (ushort)id, 0));
			}
		}

		if (_treasureWanted is { } wanted)
		{
			_treasureWanted = null;
			var known = false;
			foreach (var offer in offers)
			{
				known |= offer.Row == wanted;
			}

			if (known)
			{
				Take(treasure, wanted, offers);
			}
		}

		Recommend(offers);
	}

	/// <summary>
	/// Clicks the given offer in the Crucible treasure window and remembers it as taken; a piece of beast gear counts
	/// as held from then on.
	/// </summary>
	private static unsafe void Take(AtkUnitBase* treasure, int row, List<(int Row, ushort Item, int Price)> offers)
	{
		ReadOnlySpan<int> sent = [TreasureTakeCallback, row];
		var values = stackalloc AtkValue[sent.Length];
		for (var i = 0; i < sent.Length; i++)
		{
			values[i] = default;
			values[i].Type = AtkValueType.Int;
			values[i].Int = sent[i];
		}

		treasure->FireCallback((uint)sent.Length, values, true);
		_ = _treasureTaken.Add(row);
		foreach (var offer in offers)
		{
			if (offer.Row == row && CrucibleGearTable.ContainsKey(offer.Item))
			{
				// A808: what RSR took counts as held until a window of the board lists it.
				if (_gearTaken is not { } taken || taken.Run != CrucibleBoard.Run)
				{
					taken = (CrucibleBoard.Run, []);
				}

				taken.Gear.Add(offer.Item);
				_gearTaken = taken;
				var known = _gearSeen is { } seen && seen.Run == CrucibleBoard.Run;
				StoreGearHeld(known ? new List<ushort>(_gearSeen!.Value.Gear) : [], known ? _gearSeen!.Value.Slots : 0);
			}
		}

		CrucibleTreasureStatus = Loc.Say($"took offer {row + 1}");
		DefenseTrace.Line($"crucible treasure: took offer {row + 1}");
	}

	/// <summary>
	/// K13, K17: what the player holds on the board - the items of the board's inventory and its slots, the gear as the board's
	/// windows last listed it and its slots (before the first shop one free slot is assumed, concept 21, K13, Gegenthese 1),
	/// and the board being run.
	/// </summary>
	private static unsafe void ReadHoldings(out List<ushort> heldItems, out int itemSlots, out List<CrucibleGear> owned, out int gearSlots,
		out uint board)
	{
		heldItems = [];
		itemSlots = 0;
		var director = EventFramework.Instance() is var framework && framework != null ? framework->GetInstanceContentDirector() : null;
		if (director != null && director->InstanceContentType == InstanceContentType.CrucibleOfTheUnbroken)
		{
			var crucible = (InstanceContentCrucibleOfTheUnbroken*)director;
			itemSlots = crucible->Inventory.Length;
			for (var i = 0; i < itemSlots; i++)
			{
				if (crucible->Inventory[i].ItemId != 0)
				{
					heldItems.Add(crucible->Inventory[i].ItemId);
				}
			}
		}

		var gear = CrucibleGearTable;
		owned = [];
		gearSlots = 0;
		var listed = _gearSeen is { } seen && seen.Run == CrucibleBoard.Run;
		if (listed)
		{
			seen = _gearSeen!.Value;
			gearSlots = seen.Slots;
			foreach (var id in seen.Gear)
			{
				if (gear.TryGetValue(id, out var piece))
				{
					owned.Add(piece);
				}
			}
		}

		// A1009: one free slot is assumed only before a window of the run has listed the gear; with ten of ten listed none is
		// free (03.12.2026: the treasure recommended gear four times with ten held, and the game asked what to part with).
		if (!listed && gearSlots <= owned.Count)
		{
			gearSlots = owned.Count + 1;
		}

		board = FFXIVClientStructs.FFXIV.Client.UI.Agent.AgentXBMStageDetailList.Instance() is var stages && stages != null
			? stages->ContentId : 0;
	}

	/// <summary>
	/// Picks the best offer of an open Crucible treasure and writes a verdict for every offer weighed. When none adds
	/// safety it takes a damage item or buff while an item slot is free, else harmless gear, or a trade when slots are
	/// full; recomputes only when offers or holdings change.
	/// </summary>
	private static void Recommend(List<(int Row, ushort Item, int Price)> offers)
	{
		ReadHoldings(out var heldItems, out var itemSlots, out var owned, out var gearSlots, out var board);
		var gear = CrucibleGearTable;
		var key = $"{string.Join(",", offers)}|{heldItems.Count}|{owned.Count}|{board}|{CrucibleBoard.FightsPerStretch}|{FleeStatusStands()}";
		if (key == _treasureKey)
		{
			return;
		}

		_treasureKey = key;

		// K15 (A690): while no beast gear has come in this run and the player carries the way to the final fight, an offer
		// without gear keeps the bonus Mit leeren Händen (750) - when there is one.
		if (NoGearBonusStands(owned.Count) && CarriesToFinal(true, out var carried, out var heaviestWay))
		{
			var bare = offers.FindAll(offer => !gear.ContainsKey(offer.Item));
			if (bare.Count > 0 && bare.Count < offers.Count)
			{
				offers = bare;
				DefenseTrace.Line($"crucible score: treasure without gear for the bonus Mit leeren Händen - you carry the heaviest way "
					+ $"to the final fight ({carried:P0} against {heaviestWay:P0})");
			}
		}

		var picks = RankOffers(offers, int.MaxValue, 1, owned, gearSlots, heldItems, itemSlots, board, out _, true);
		CrucibleShopPick? pick = picks.Count > 0 ? picks[0] : null;

		// Nothing adds safety: a damage item or a buff (K8 spends them in the final fight), else gear that does not harm you.
		if (pick == null)
		{
			var items = CrucibleItems;
			foreach (var (row, id, _) in offers)
			{
				if (heldItems.Count < itemSlots && items.TryGetValue(id, out var item) && item.Kind is CrucibleItemKind.Damage or CrucibleItemKind.Buff)
				{
					pick = new CrucibleShopPick(row, ClientItemName(id, item.Name), 0, Loc.Say("nothing here adds safety; for damage in the final fight"));
					break;
				}
			}

			foreach (var (row, id, _) in offers)
			{
				if (pick == null && owned.Count < gearSlots && gear.TryGetValue(id, out var piece) && !piece.SelfHarm && !owned.Contains(piece))
				{
					pick = new CrucibleShopPick(row, ClientItemName(id, piece.Name), 0, Loc.Say("nothing here adds safety; it does not harm you"));
				}
			}
		}

		// A1009 ("Plätze über das Brett"): an offer of a kind with no slot free, against the weakest piece of that kind held - taken
		// when it brings more over that piece than the pick brings on its own.
		if (heldItems.Count >= itemSlots || owned.Count >= gearSlots)
		{
			var pickWorth = 0f;
			foreach (var weighed in _offerScale)
			{
				if (pick is { } p && weighed.Row == p.Row)
				{
					pickWorth = weighed.Value;
				}
			}

			foreach (var (row, id, _) in offers)
			{
				var isGear = gear.ContainsKey(id);
				if ((isGear ? owned.Count < gearSlots : heldItems.Count < itemSlots) || SwapFor(id, heldItems, owned, board) is not { } trade)
				{
					continue;
				}

				if (trade.OfferWorth - trade.DropWorth > pickWorth)
				{
					pickWorth = trade.OfferWorth - trade.DropWorth;
					pick = new CrucibleShopPick(row, ClientItemName(id, EnglishItemName(id)), 0, TradeReason(trade));
				}
			}
		}

		CrucibleTreasureRecommendation = pick;

		// Every offer with its verdict (A656): what the scale gives it, else why it stands behind the pick.
		var verdicts = new List<CrucibleOfferVerdict>(offers.Count);
		foreach (var (row, id, _) in offers)
		{
			var chosenRow = pick is { } p && p.Row == row;
			var verdict = chosenRow ? pick!.Value.Why : Phrase.None;
			if (!chosenRow)
			{
				foreach (var weighed in _offerScale)
				{
					if (weighed.Row == row)
					{
						verdict = weighed.Why;
					}
				}
			}

			if (verdict.IsEmpty)
			{
				verdict = gear.TryGetValue(id, out var worn) && owned.Contains(worn) ? Loc.Say("you already wear it")
					: CrucibleBoard.Loads == null ? Loc.Say("behind the pick in the order before a fight is measured: a second life, a fallen familiar's horn, deadly statuses, "
						+ "other statuses, protective gear, healing, protection")
					: Loc.Say("behind the pick");
			}

			verdicts.Add(new CrucibleOfferVerdict(row, ClientItemName(id, EnglishItemName(id)), verdict, chosenRow));
		}

		CrucibleTreasureOffers = verdicts;
		DefenseTrace.Line($"crucible treasure: {offers.Count} offers, weighed against {CrucibleShopBasis} - recommends "
			+ (pick is { } chosen ? $"{chosen.Name} (offer {chosen.Row + 1}): {chosen.Why}" : "nothing"));
	}
}
