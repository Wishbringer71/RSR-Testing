using ECommons.DalamudServices;
using FFXIVClientStructs.FFXIV.Client.Game.InstanceContent;

namespace RotationSolver.Rotations.Limited.Beastmaster;

/// <summary>
/// Concept 21, "Plätze über das Brett" (A1009): a slot of the board's inventory is spent like a token. The spoils of every
/// fight are counted, so that the shop keeps the item slots and counts the healing they bring before the final fight; with
/// no slot of its kind free, an offer is weighed against the weakest piece held; in a shop, a piece with no use on the way
/// left goes for tokens where the spoils need its slot.
/// </summary>
public partial class BeastmasterRotation
{
	/// <summary>The key of <see cref="OtherConfiguration.CrucibleSpoilsYield"/> that counts the spoils; no `XBMItem` row is 0.</summary>
	private const uint SpoilsCountedKey = 0;

	private static (int Windows, (float Items, float Gear, float Heal, int Windows)? Mean) _spoilsYield = (-1, null);

	// Whether the spoils window open now has been counted; cleared when it closes.
	private static bool _spoilsCounted;

	/// <summary>A piece a shop advises selling: its name, the tokens it brings and why; A1027: its row and kind, to sell it.</summary>
	public readonly record struct CrucibleSellAdvice(string Name, int Tokens, Phrase Why, ushort Id = 0, bool Gear = false);

	/// <summary>A1009: what the open shop advises selling; empty while none.</summary>
	public static IReadOnlyList<CrucibleSellAdvice> CrucibleShopSells { get; private set; } = [];

	/// <summary>
	/// Counts one fight's spoils into the stored yield and saves it, once a window, at the first read that shows a
	/// piece. Null (the window closed) clears the mark; an empty list does nothing.
	/// </summary>
	private static void NoteSpoilsYield(List<ushort>? pieces)
	{
		if (pieces == null)
		{
			_spoilsCounted = false;
			return;
		}

		if (pieces.Count == 0 || _spoilsCounted)
		{
			return;
		}

		_spoilsCounted = true;
		lock (OtherConfiguration.CrucibleSpoilsYieldGate)
		{
			var store = OtherConfiguration.CrucibleSpoilsYield;
			store[SpoilsCountedKey] = store.GetValueOrDefault(SpoilsCountedKey) + 1;
			foreach (var id in pieces)
			{
				store[id] = store.GetValueOrDefault(id) + 1;
			}
		}

		_ = OtherConfiguration.SaveCrucibleSpoilsYield();
		var (items, gear, heal) = YieldOf(pieces, 1);
		DefenseTrace.Line($"crucible spoils counted: {items} item(s), {gear} piece(s) of gear, healing {heal:P0} of your HP");
	}

	/// <summary>
	/// Returns the Crucible items that hold a slot, the pieces of beast gear and the healing (a share of HP) in pieces,
	/// each counted times; token and loot boosts, Temporal Sand and the Reraiser are left out, as they are used on
	/// taking them.
	/// </summary>
	private static (int Items, int Gear, float Heal) YieldOf(IEnumerable<ushort> pieces, int times)
	{
		var items = CrucibleItems;
		var gear = CrucibleGearTable;
		int itemCount = 0, gearCount = 0;
		var heal = 0f;
		foreach (var id in pieces)
		{
			if (gear.ContainsKey(id))
			{
				gearCount += times;
			}
			// A1011: what K8 spends on taking it (the eyes; Temporal Sand and the Reraiser while their status is not up) holds
			// no slot.
			else if (items.TryGetValue(id, out var item) && item.Kind is not (CrucibleItemKind.TokenBoost or CrucibleItemKind.LootBoost
				or CrucibleItemKind.Sandstill or CrucibleItemKind.Reraise))
			{
				itemCount += times;
				heal += times * HealShareOf(item);
			}
		}

		return (itemCount, gearCount, heal);
	}

	/// <summary>A1009: the mean of one fight's spoils over every run counted - items, gear, healing; null before the first.</summary>
	internal static (float Items, float Gear, float Heal, int Windows)? SpoilsYield()
	{
		int windows;
		int items = 0, gear = 0;
		var heal = 0f;
		lock (OtherConfiguration.CrucibleSpoilsYieldGate)
		{
			// Kept while the count of spoils stands: it changes with every spoils counted and with a load of the file, and K8
			// asks every frame of a fight.
			var store = OtherConfiguration.CrucibleSpoilsYield;
			windows = store.GetValueOrDefault(SpoilsCountedKey);
			if (_spoilsYield.Windows == windows)
			{
				return _spoilsYield.Mean;
			}

			foreach (var (key, count) in store)
			{
				if (key != SpoilsCountedKey && key <= ushort.MaxValue)
				{
					var (i, g, h) = YieldOf([(ushort)key], count);
					items += i;
					gear += g;
					heal += h;
				}
			}
		}

		_spoilsYield = (windows, windows <= 0 ? null : ((float)items / windows, (float)gear / windows, heal / windows, windows));
		return _spoilsYield.Mean;
	}

	/// <summary>
	/// A1009: the spoils still to come before the final fight - one after each fight on the shortest way to it but the final
	/// one (the fewest, the side that keeps fewer slots); null while the way is not read.
	/// </summary>
	private static int? SpoilsAhead() => CrucibleRoute.FightsAhead() is { } ahead ? Math.Max(0, ahead.Normal + ahead.Heavy - 1) : null;

	// A1252: the mean of a fight's spoils over 178 fights on three boards, and the fights it weighs against the own count: one
	// window's items scatter by 0.74 around their mean, the means of ten sessions by about 0.15. From measurement, not game values.
	private const float SpoilsItemsStart = 1.24f;
	private const float SpoilsGearStart = 0.72f;
	private const float SpoilsHealStart = 0.13f;
	private const int SpoilsStartWindows = 20;

	/// <summary>A1252: what one fight's spoils are expected to bring - the own mean, held against the start values.</summary>
	private static (float Items, float Gear, float Heal) ExpectedSpoils()
	{
		if (SpoilsYield() is not { } mean)
		{
			return (SpoilsItemsStart, SpoilsGearStart, SpoilsHealStart);
		}

		return (Settled(mean.Items, SpoilsItemsStart), Settled(mean.Gear, SpoilsGearStart), Settled(mean.Heal, SpoilsHealStart));

		float Settled(float own, float start)
			=> ((own * mean.Windows) + (start * SpoilsStartWindows)) / (mean.Windows + SpoilsStartWindows);
	}

	/// <summary>A1009: the items, gear and healing the spoils bring before the final fight; nothing while the way is not read.</summary>
	private static (float Items, float Gear, float Heal, int Spoils) SpoilsInflow()
	{
		if (SpoilsAhead() is not { } spoils)
		{
			return (0f, 0f, 0f, 0);
		}

		var (items, gear, heal) = ExpectedSpoils();
		return (items * spoils, gear * spoils, heal * spoils, spoils);
	}

	/// <summary>
	/// K8 (A1009): whether the next spoils will not fit - fewer item slots free than a fight's spoils bring on average - and
	/// spoils are still to come before the final fight.
	/// </summary>
	private static unsafe bool SlotsShortForSpoils(InstanceContentCrucibleOfTheUnbroken* crucible, out int free, out float spoils)
	{
		free = 0;
		for (var i = 0; i < crucible->Inventory.Length; i++)
		{
			free += crucible->Inventory[i].ItemId == 0 ? 1 : 0;
		}

		// The way is walked only when the slots are short - it is the costly part, and this runs every frame in a fight.
		spoils = ExpectedSpoils().Items;
		return free < spoils && SpoilsAhead() is > 0;
	}

	/// <summary>
	/// True when a held piece is never to be dropped or sold: a second life, cover against one of the given statuses,
	/// Reraise, Sandstill, a familiar revival while one is down or spoils are still to come, and any id the tables do
	/// not know.
	/// </summary>
	private static bool KeptPiece(ushort id, HashSet<uint> harms)
	{
		if (CrucibleGearTable.TryGetValue(id, out var piece))
		{
			if (piece.Life)
			{
				return true;
			}

			foreach (var harm in harms)
			{
				var name = StatusName(harm);
				if (name.Length > 0 && GearResistsAilment(piece, name))
				{
					return true;
				}
			}

			return false;
		}

		if (!CrucibleItems.TryGetValue(id, out var item))
		{
			return true;
		}

		if (item.Kind is CrucibleItemKind.Reraise or CrucibleItemKind.Sandstill)
		{
			return true;
		}

		// A1019: the Blessed Horn while a familiar is down or a fight before the final one can still fell one.
		if (item.Kind == CrucibleItemKind.ReviveFamiliar)
		{
			return FallenFamiliars().Count > 0 || SpoilsAhead() is not 0;
		}

		if (item.Kind is CrucibleItemKind.ResistAilment or CrucibleItemKind.CurePoison or CrucibleItemKind.CureBlindness
			or CrucibleItemKind.AutoRemedy)
		{
			foreach (var harm in harms)
			{
				var name = StatusName(harm);
				if (name.Length > 0 && (item.Status.Length == 0 || name.Contains(item.Status, StringComparison.OrdinalIgnoreCase)))
				{
					return true;
				}
			}
		}

		return false;
	}

	/// <summary>
	/// A1061 (concept 21, "Nichts verkaufen, was eben gekauft wurde"): whether a held copy of <paramref name="id"/> may be sold
	/// in the open shop - not while every copy held was bought in it: a piece bought and sold in one visit was the wrong
	/// purchase. What this weighing already chose to buy counts as bought (A1273). A piece of gear is held once.
	/// </summary>
	private static bool MaySellHere(ushort id, List<ushort> heldItems, bool gear)
	{
		var bought = 0;
		foreach (var here in _boughtHere)
		{
			bought += here == id ? 1 : 0;
		}

		if (bought == 0)
		{
			return true;
		}

		if (gear)
		{
			return false;
		}

		var held = 0;
		foreach (var copy in heldItems)
		{
			held += copy == id ? 1 : 0;
		}

		return held > bought;
	}

	/// <summary>The row of a piece of gear in <c>XBMItem</c>; 0 when the table does not hold it.</summary>
	private static ushort GearIdOf(CrucibleGear piece)
	{
		foreach (var (id, known) in CrucibleGearTable)
		{
			if (known == piece)
			{
				return id;
			}
		}

		return 0;
	}

	/// <summary>A1009: what <paramref name="id"/> brings on the scale of the treasure against everything else held.</summary>
	private static float HeldWorth(ushort id, List<ushort> heldItems, List<CrucibleGear> owned, ShopLoad load)
	{
		var set = owned;
		var held = heldItems;
		if (CrucibleGearTable.TryGetValue(id, out var piece))
		{
			set = new List<CrucibleGear>(owned);
			_ = set.Remove(piece);
		}
		else
		{
			held = new List<ushort>(heldItems);
			_ = held.Remove(id);
		}

		var scale = OfferScale([(-1, id, 0)], set, load, held, 0f);
		return scale.Count > 0 ? Math.Max(0f, scale[0].Value) : 0f;
	}

	/// <summary>
	/// K13, K17 (A1009): with no slot of its kind free, the held piece of that kind to part with for <paramref name="offer"/> -
	/// the one the scale gives least, never a kept one - when the offer brings more than it against what is left; null
	/// otherwise, and for an offer the scale gives nothing.
	/// </summary>
	private static (ushort Drop, string DropName, float DropWorth, float OfferWorth, Phrase Why)? SwapFor(ushort offer,
		List<ushort> heldItems, List<CrucibleGear> owned, uint board)
	{
		var load = BoardLoad(owned, board, out var harms);
		var isGear = CrucibleGearTable.ContainsKey(offer);
		ushort drop = 0;
		var least = float.MaxValue;
		if (isGear)
		{
			foreach (var piece in owned)
			{
				var id = GearIdOf(piece);
				if (id != 0 && !KeptPiece(id, harms) && HeldWorth(id, heldItems, owned, load) is var worth && worth < least)
				{
					drop = id;
					least = worth;
				}
			}
		}
		else
		{
			foreach (var id in heldItems)
			{
				if (!KeptPiece(id, harms) && HeldWorth(id, heldItems, owned, load) is var worth && worth < least)
				{
					drop = id;
					least = worth;
				}
			}
		}

		if (drop == 0)
		{
			return null;
		}

		var set = owned;
		var held = heldItems;
		if (isGear && CrucibleGearTable.TryGetValue(drop, out var gone))
		{
			set = new List<CrucibleGear>(owned);
			_ = set.Remove(gone);
		}
		else
		{
			held = new List<ushort>(heldItems);
			_ = held.Remove(drop);
		}

		var scale = OfferScale([(0, offer, 0)], set, load, held, 0f);
		return scale.Count > 0 && scale[0].Value > least
			? (drop, ClientItemName(drop, EnglishItemName(drop)), least, scale[0].Value, scale[0].Why)
			: null;
	}

	/// <summary>
	/// A1014 (concept 21, "Plätze über das Brett", 6): the held pieces of no use on the way left that a shop may sell for the
	/// purchases it chooses - one by one, the best paid first, each weighed against what is left without those already taken
	/// (two equal covers are each worth nothing against the other; the second stays). Never a kept piece, a damage or buff
	/// item, or in the last shop a piece that raises maximum HP (its points). <c>ForTokens</c>: whether it may go for tokens
	/// alone - not gear while Walking Armory gives points, not an item while Economic Ethos stands or Habitual Hoarder is at
	/// stake (whether a sale counts as a use is not known; a wrong guess would cost 750 points for a few tokens).
	/// </summary>
	private static List<(ushort Id, bool Gear, int Price, bool ForTokens)> SalePool(List<ushort> heldItems, List<CrucibleGear> owned,
		uint board)
	{
		var pool = new List<(ushort Id, bool Gear, int Price, bool ForTokens)>();
		var load = BoardLoad(owned, board, out var harms);
		var items = CrucibleItems;
		var lastShop = SpoilsAhead() is 0;
		var armory = CrucibleBoard.BonusPoints(CrucibleBoard.ScoreBonus.WalkingArmory) > 0;
		var itemBonus = ItemBonusAtStake;
		var candidates = new List<(ushort Id, bool Gear, int Price)>();
		// A1061: the copies bought in the open shop stay.
		var boughtHere = new List<ushort>(_boughtHere);
		foreach (var piece in owned)
		{
			var id = GearIdOf(piece);
			if (id != 0 && !boughtHere.Remove(id) && !KeptPiece(id, harms) && !(lastShop && piece.MaxHp > 0f))
			{
				candidates.Add((id, true, SellPriceOf(id)));
			}
		}

		foreach (var id in heldItems)
		{
			if (items.TryGetValue(id, out var item) && item.Kind is not (CrucibleItemKind.Damage or CrucibleItemKind.Buff)
				&& !boughtHere.Remove(id) && !KeptPiece(id, harms))
			{
				candidates.Add((id, false, SellPriceOf(id)));
			}
		}

		candidates.Sort(static (a, b) => b.Price.CompareTo(a.Price));
		var restGear = new List<CrucibleGear>(owned);
		var restHeld = new List<ushort>(heldItems);
		foreach (var (id, isGear, price) in candidates)
		{
			if (HeldWorth(id, restHeld, restGear, load) > 0f)
			{
				continue;
			}

			pool.Add((id, isGear, price, isGear ? !armory : !itemBonus));
			if (isGear && CrucibleGearTable.TryGetValue(id, out var piece))
			{
				_ = restGear.Remove(piece);
			}
			else
			{
				_ = restHeld.Remove(id);
			}
		}

		return pool;
	}

	/// <summary>
	/// A1015 (concept 21, "Plätze über das Brett", 6): the trade that buys <paramref name="offer"/> in a shop where its kind has
	/// no slot free or <paramref name="tokens"/> do not pay it - the held pieces to sell: with the kind full the one of that
	/// kind worth least, then for tokens those worth least per token, each weighed against what is left without those already
	/// taken. Null when no trade is needed (a plain purchase), when the pieces that may go cannot pay it, or when the offer
	/// against what is then held brings no more than the pieces sold together.
	/// </summary>
	private static (List<ushort> Drops, string Names, float Lost, float OfferWorth, int Proceeds, Phrase Why)? TradeFor(ushort offer,
		int price, int tokens, List<ushort> heldItems, List<CrucibleGear> owned, int itemSlots, int gearSlots, uint board)
	{
		var gear = CrucibleGearTable;
		var isGear = gear.ContainsKey(offer);
		var slotNeeded = isGear ? owned.Count >= gearSlots : heldItems.Count >= itemSlots;
		if (!slotNeeded && price <= tokens)
		{
			return null;
		}

		var load = BoardLoad(owned, board, out var harms);
		var armory = CrucibleBoard.BonusPoints(CrucibleBoard.ScoreBonus.WalkingArmory) > 0;
		var itemBonus = ItemBonusAtStake;
		var restGear = new List<CrucibleGear>(owned);
		var restHeld = new List<ushort>(heldItems);
		var drops = new List<ushort>();
		var names = new List<string>();
		var lost = 0f;
		var proceeds = 0;

		// The slot: the piece of the offer's kind worth least.
		if (slotNeeded)
		{
			ushort least = 0;
			var leastWorth = float.MaxValue;
			foreach (var id in SellablePieces(isGear, restGear, restHeld, harms))
			{
				var worth = HeldWorth(id, restHeld, restGear, load);
				if (worth < leastWorth)
				{
					least = id;
					leastWorth = worth;
				}
			}

			if (least == 0)
			{
				return null;
			}

			Take(least, isGear, leastWorth);
		}

		// The tokens: those worth least per token that may go for tokens alone.
		while (tokens + proceeds < price)
		{
			ushort next = 0;
			var nextGear = false;
			var nextWorth = 0f;
			var nextRate = float.MaxValue;
			foreach (var kind in (ReadOnlySpan<bool>)[true, false])
			{
				if (kind ? armory : itemBonus)
				{
					continue;
				}

				foreach (var id in SellablePieces(kind, restGear, restHeld, harms))
				{
					var pays = SellPriceOf(id);
					if (pays <= 0)
					{
						continue;
					}

					var worth = HeldWorth(id, restHeld, restGear, load);
					if (worth / pays < nextRate)
					{
						next = id;
						nextGear = kind;
						nextWorth = worth;
						nextRate = worth / pays;
					}
				}
			}

			if (next == 0)
			{
				return null;
			}

			Take(next, nextGear, nextWorth);
		}

		var scale = OfferScale([(0, offer, 0)], restGear, load, restHeld, 0f);
		return scale.Count > 0 && scale[0].Value > lost
			? (drops, string.Join(", ", names), lost, scale[0].Value, proceeds, scale[0].Why)
			: null;

		void Take(ushort id, bool ofGear, float worth)
		{
			drops.Add(id);
			names.Add(ClientItemName(id, EnglishItemName(id)));
			lost += Math.Max(0f, worth);
			proceeds += SellPriceOf(id);
			if (ofGear && gear.TryGetValue(id, out var piece))
			{
				_ = restGear.Remove(piece);
			}
			else
			{
				_ = restHeld.Remove(id);
			}
		}
	}

	// The held pieces of a kind a shop may take, each once: no kept piece, no damage or buff item, in the last shop no piece
	// that raises maximum HP.
	private static List<ushort> SellablePieces(bool ofGear, List<CrucibleGear> restGear, List<ushort> restHeld, HashSet<uint> harms)
	{
		var ids = new List<ushort>();
		if (ofGear)
		{
			var lastShop = SpoilsAhead() is 0;
			foreach (var piece in restGear)
			{
				var id = GearIdOf(piece);
				if (id != 0 && MaySellHere(id, restHeld, true) && !KeptPiece(id, harms) && !(lastShop && piece.MaxHp > 0f))
				{
					ids.Add(id);
				}
			}

			return ids;
		}

		foreach (var id in restHeld)
		{
			if (CrucibleItems.TryGetValue(id, out var item) && item.Kind is not (CrucibleItemKind.Damage or CrucibleItemKind.Buff)
				&& !ids.Contains(id) && MaySellHere(id, restHeld, false) && !KeptPiece(id, harms))
			{
				ids.Add(id);
			}
		}

		return ids;
	}

	// A1253: every piece the search over purchases and sales may sell, and what it pays - nothing where the piece may go only
	// for its slot (a gear piece while the bonus for gear counts, an item while an item bonus is at stake).
	private static List<(ushort Id, bool Gear, int Pays)> SaleCandidates(List<CrucibleGear> owned, List<ushort> heldItems,
		HashSet<uint> harms)
	{
		var candidates = new List<(ushort Id, bool Gear, int Pays)>();
		var restGear = new List<CrucibleGear>(owned);
		var restHeld = new List<ushort>(heldItems);
		var gearForSlot = CrucibleBoard.BonusPoints(CrucibleBoard.ScoreBonus.WalkingArmory) > 0;
		var itemForSlot = ItemBonusAtStake;
		foreach (var id in SellablePieces(true, restGear, restHeld, harms))
		{
			candidates.Add((id, true, gearForSlot ? 0 : SellPriceOf(id)));
		}

		// Items may be held more than once.
		while (SellablePieces(false, restGear, restHeld, harms) is { Count: > 0 } ids)
		{
			foreach (var id in ids)
			{
				candidates.Add((id, false, itemForSlot ? 0 : SellPriceOf(id)));
				_ = restHeld.Remove(id);
			}
		}

		return candidates;
	}

	/// <summary>A1009: the tokens a shop gives for <paramref name="id"/> (`XBMItem` SellPrice, Lumina Unknown12).</summary>
	private static int SellPriceOf(ushort id)
	{
		return Svc.Data.GetExcelSheet<Lumina.Excel.Sheets.XBMItem>()?.GetRowOrDefault(id)?.Unknown12 ?? 0;
	}

	/// <summary>
	/// A1009: in a shop, the pieces held with no use on the way left where the spoils to come before the final fight need
	/// more slots of their kind than are free - at most that many, the best paid first. No use: nothing on the scale against
	/// the rest held, not a damage or buff item (K8 spends them in the final fight), not a kept piece.
	/// </summary>
	private static List<CrucibleSellAdvice> SellAdvice(List<ushort> heldItems, int itemSlots, List<CrucibleGear> owned,
		int gearSlots, uint board)
	{
		var advice = new List<CrucibleSellAdvice>();
		var inflow = SpoilsInflow();
		if (inflow.Spoils <= 0)
		{
			return advice;
		}

		var load = BoardLoad(owned, board, out var harms);
		var items = CrucibleItems;
		Choose(false, (int)MathF.Ceiling(heldItems.Count + inflow.Items - itemSlots));
		Choose(true, (int)MathF.Ceiling(owned.Count + inflow.Gear - gearSlots));
		return advice;

		void Choose(bool gear, int needed)
		{
			if (needed <= 0)
			{
				return;
			}

			var useless = new List<(ushort Id, int Tokens)>();
			var seen = new HashSet<ushort>();
			if (gear)
			{
				foreach (var piece in owned)
				{
					var id = GearIdOf(piece);
					if (id != 0 && seen.Add(id) && MaySellHere(id, heldItems, true) && !KeptPiece(id, harms)
						&& HeldWorth(id, heldItems, owned, load) <= 0f)
					{
						useless.Add((id, SellPriceOf(id)));
					}
				}
			}
			else
			{
				foreach (var id in heldItems)
				{
					if (seen.Add(id) && items.TryGetValue(id, out var item) && item.Kind is not (CrucibleItemKind.Damage or CrucibleItemKind.Buff)
						&& MaySellHere(id, heldItems, false) && !KeptPiece(id, harms) && HeldWorth(id, heldItems, owned, load) <= 0f)
					{
						useless.Add((id, SellPriceOf(id)));
					}
				}
			}

			useless.Sort(static (a, b) => b.Tokens.CompareTo(a.Tokens));
			for (var i = 0; i < useless.Count && i < needed; i++)
			{
				var (id, tokens) = useless[i];
				advice.Add(new CrucibleSellAdvice(ClientItemName(id, EnglishItemName(id)), tokens,
					gear ? Loc.Say($"it brings nothing on the way left, and the spoils to come ({inflow.Gear:0.0} pieces of gear before the final fight) need its slot")
						: Loc.Say($"it brings nothing on the way left, and the spoils to come ({inflow.Items:0.0} items before the final fight) need its slot"),
					id, gear));
			}
		}
	}
}
