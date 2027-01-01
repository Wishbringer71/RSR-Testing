using FFXIVClientStructs.FFXIV.Client.Game.InstanceContent;
using FFXIVClientStructs.FFXIV.Client.UI.Agent;

namespace RotationSolver.Rotations.Limited.Beastmaster;

/// <summary>
/// Concept 21, K15 (A689): the bonuses of the board's score that a step of RSR would forfeit, kept while the run is safe
/// without that step. What stands is read per run from what RSR sees; the game shows the bonuses only at the end.
/// </summary>
public partial class BeastmasterRotation
{
	private static int _scoreRun = -1;
	private static int _scoreItemsHeld = -1;
	private static int _scoreItemSlots;
	private static bool _scoreItemUsed;
	private static bool? _scoreKeepTraced;
	private static bool _scoreKeep;

	// A796: the last weighing found the way known and not carried - not merely unknown.
	private static bool _scoreShortKnown;

	/// <summary>
	/// K15 (A796): whether items that do not protect - damage, TP, buffs - may go: no item bonus is at stake, or the player is
	/// known not to carry the way to the final fight. An unknown load does not free them. Once the final fight ends within a
	/// GCD they buy nothing but points, and wait while an item bonus stands (A804).
	/// </summary>
	private static bool NonSafetyItemsGo(IBattleChara player) => !(ItemBonusAtStake && FinalFightEndsNow)
		&& !KeepsNoItemBonus(player) && (!ItemBonusAtStake || _scoreShortKnown);
	private static DateTime _scoreKeepAt = DateTime.MinValue;

	/// <summary>
	/// K15: whether no crucible item has been used in this run - the bonus "Sparsamkeit" (Economic Ethos, XBMScoreBonus row
	/// 15) still stands. A use by RSR or by hand shows as one item less in the board's inventory.
	/// </summary>
	internal static bool NoItemBonusAtStake => !_scoreItemUsed;

	/// <summary>
	/// K15 (A695): whether a use of an item would cost "Sammelleidenschaft" (Habitual Hoarder, XBMScoreBonus row 16): the
	/// board grants it and every slot of the inventory is filled. Unlike the no-item bonus it comes back once ten are held
	/// again.
	/// </summary>
	internal static bool HoarderBonusAtStake => _scoreItemSlots > 0 && _scoreItemsHeld >= _scoreItemSlots
		&& CrucibleBoard.BonusPoints(CrucibleBoard.ScoreBonus.HabitualHoarder) > 0;

	/// <summary>K15 (A695): whether a use of an item now would cost a bonus of the score - "Sparsamkeit" or "Sammelleidenschaft".</summary>
	internal static bool ItemBonusAtStake => NoItemBonusAtStake || HoarderBonusAtStake;

	/// <summary>K15 (A695): the points a use of an item now costs - "Sparsamkeit" while it stands, "Sammelleidenschaft" while ten are held.</summary>
	private static int ItemBonusPointsAtStake => (NoItemBonusAtStake ? CrucibleBoard.BonusPoints(CrucibleBoard.ScoreBonus.EconomicEthos) : 0)
		+ (HoarderBonusAtStake ? CrucibleBoard.BonusPoints(CrucibleBoard.ScoreBonus.HabitualHoarder) : 0);

	/// <summary>
	/// K15 (A695): the final fight's last enemy falls before the next GCD by the time-to-kill forecast - what the score counts
	/// at the end is decided now. A1228: by the forecast corrected for each enemy's measured error (concept 03, "Die
	/// korrigierte Restzeit der Gruppe"); the uncorrected one ran long just before the fall, and the window opened late.
	/// </summary>
	private static bool FinalFightEndsNow => InCombat && CrucibleBoard.IsFinalFight && DataCenter.IsPackTimeToKillKnown && !FinalFightGoesOn
		&& DataCenter.PackTimeToKillCorrected <= DataCenter.DefaultGCDTotal;

	/// <summary>
	/// K15 (A908): the final fight ends within as many GCDs as healing items are held, plus one for the item to land - the
	/// window in which the spare healing fills him up for the score. A heal that comes too early costs only an item that is
	/// worthless after the fight; one that comes too late cost "Unversehrter Bändiger" in three measured runs.
	/// </summary>
	private static bool FinalFightEndsWithin(int healItems) => InCombat && CrucibleBoard.IsFinalFight && DataCenter.IsPackTimeToKillKnown && !FinalFightGoesOn
		&& DataCenter.PackTimeToKillCorrected <= DataCenter.DefaultGCDTotal * (healItems + 1);

	/// <summary>
	/// K15 (A1847): whether an enemy of this fight's sheet lives that RSR may not attack now - invulnerable, or held back by a
	/// kill rule. The time to kill knows only those it may attack, so the fight does not end with them.
	/// </summary>
	private static bool FinalFightGoesOn
	{
		get
		{
			foreach (var enemy in DataCenter.LivingEnemies)
			{
				if (enemy.InCombat() && !DataCenter.AllHostileTargets.Contains(enemy)
					&& CrucibleBoard.EnemyOf(enemy.NameId) != null)
				{
					return true;
				}
			}

			return false;
		}
	}

	/// <summary>
	/// K11 (A585): what each familiar last left a fight with, beside what the team agent showed for it then; filled by the
	/// rotation that follows the familiar out, cleared on a new area.
	/// </summary>
	private protected static readonly Dictionary<BeastmasterPet, (uint Hp, uint AgentHp)> PetSeenHp = [];

	/// <summary>
	/// K11 (A585): a familiar's HP - what it last left a fight with while the agent has not taken that fight over (it still
	/// shows what it showed then), else the agent's.
	/// </summary>
	private protected static uint EffectiveHealth(BeastmasterPet pet, uint agentHp)
	{
		return PetSeenHp.TryGetValue(pet, out var seen) && seen.AgentHp == agentHp ? seen.Hp : agentHp;
	}

	/// <summary>
	/// K15 (A695): whether every familiar of the team but <paramref name="outPet"/> stands at full HP (K11's HP; a fallen one
	/// at 0) - with the familiar out at full too, "Unversehrte Bestien". False without the team agent.
	/// </summary>
	private static unsafe bool OthersOfTeamAtFull(BeastmasterPet outPet)
	{
		var party = AgentXBMPetParty.Instance();
		if (party == null)
		{
			return false;
		}

		var team = party->SelectedPets.AsSpan();
		var any = false;
		for (var i = 0; i < team.Length && i < party->PetCurrentHealth.Length && i < party->PetMaxHealth.Length; i++)
		{
			var pet = (BeastmasterPet)team[i].PetId;
			var max = party->PetMaxHealth[i];
			if (pet == BeastmasterPet.None || max == 0)
			{
				continue;
			}

			any = true;
			if (pet != outPet && EffectiveHealth(pet, party->PetCurrentHealth[i]) < max)
			{
				return false;
			}
		}

		return any;
	}

	/// <summary>
	/// A1011 (concept 21, "Punktephase im letzten Laden"): in the last shop before the final fight - no spoils to come
	/// before it - the gear that brings the most points for <paramref name="tokens"/>: "Wettrüsten" once the pieces
	/// held and chosen fill every gear slot, and per piece the points of its maximum HP at the end (the learned points
	/// a HP times your maximum HP times its share). A choice is taken only above <paramref name="above"/> points - the
	/// no-spending bonus it would end. A1012 (review N1, N4): no piece that slows you; every choice that fits the free
	/// slots is weighed, at a tie the cheaper.
	/// <paramref name="owned"/> grows with each pick.
	/// </summary>
	private static List<CrucibleShopPick> PointPicks(List<(int Row, ushort Item, int Price)> offers, int tokens,
		List<CrucibleGear> owned, int gearSlots, List<ushort> heldItems, uint board, int above, int alsoHeld, out int spent)
	{
		spent = 0;
		var picks = new List<CrucibleShopPick>();
		// A1014: the pieces of the sale pool (alsoHeld) leave their slots free; they stay held, and count for Walking Armory,
		// unless a pick needs their slot.
		var free = gearSlots - owned.Count;
		if (SpoilsAhead() is not 0 || tokens <= 0)
		{
			return picks;
		}

		if (free <= 0)
		{
			return PointTrades(offers, tokens, owned, heldItems, board, above, out spent);
		}

		var gear = CrucibleGearTable;
		var armory = CrucibleBoard.BonusPoints(CrucibleBoard.ScoreBonus.WalkingArmory);
		var perHp = CrucibleBoard.HpPointsPerHp(CrucibleBoard.CurrentBoard) is { } slope && Player is { MaxHp: > 0 } player
			? slope * player.MaxHp
			: 0f;
		var candidates = new List<(int Row, ushort Id, int Price, CrucibleGear Piece, float Points)>();
		foreach (var (row, id, price) in Unworn(offers, owned))
		{
			if (price <= tokens && gear.TryGetValue(id, out var piece) && !piece.SelfHarm && piece.Movement >= 0f && piece.Slow <= 0f)
			{
				candidates.Add((row, id, price, piece, perHp * piece.MaxHp));
			}
		}

		var chosen = new List<int>();
		var best = new List<int>();
		var bestValue = (float)above;
		var bestCost = 0;
		Choose(0, 0, 0f);

		var fills = owned.Count + alsoHeld + best.Count >= gearSlots && armory > 0;
		foreach (var i in best)
		{
			var (row, id, price, piece, points) = candidates[i];
			owned.Add(piece);
			spent += price;
			picks.Add(new CrucibleShopPick(row, ClientItemName(id, piece.Name), price,
				!fills ? Loc.Say($"points before the final fight: +{points:0} for its maximum HP {piece.MaxHp:+0%} at the end")
				: Loc.Say($"points before the final fight: with it your gear fills all {gearSlots} places - {BonusWords(CrucibleBoard.ScoreBonus.WalkingArmory)} ({armory})")
					+ (points > 0f ? Loc.Say($", and +{points:0} for its maximum HP {piece.MaxHp:+0%} at the end") : Phrase.None)));
		}

		return picks;

		// Every choice of at most the free slots within the tokens, from candidate `from` on.
		void Choose(int from, int cost, float value)
		{
			if (chosen.Count > 0)
			{
				var total = value + (owned.Count + alsoHeld + chosen.Count >= gearSlots ? armory : 0);
				if (total > bestValue || (total == bestValue && best.Count > 0 && cost < bestCost))
				{
					best = new List<int>(chosen);
					bestValue = total;
					bestCost = cost;
				}
			}

			if (chosen.Count >= free)
			{
				return;
			}

			for (var i = from; i < candidates.Count; i++)
			{
				if (cost + candidates[i].Price > tokens)
				{
					continue;
				}

				chosen.Add(i);
				Choose(i + 1, cost + candidates[i].Price, value + candidates[i].Points);
				chosen.RemoveAt(chosen.Count - 1);
			}
		}
	}

	/// <summary>
	/// A1013 (concept 21, "Plätze über das Brett", 6): with every gear slot held, the last shop trades a piece of no use on the
	/// way left (nothing on the scale, not a kept piece) for one with more maximum HP, while the points of the difference lie
	/// above <paramref name="above"/> and the tokens with what the piece sells for pay it; one trade after the other against
	/// what is then held. Walking Armory stays, the count of pieces does not change. Each trade waits for its sale
	/// (<see cref="_shopSwaps"/>). Never sold: a piece bought in the open shop or chosen by an earlier trade here.
	/// </summary>
	private static List<CrucibleShopPick> PointTrades(List<(int Row, ushort Item, int Price)> offers, int tokens,
		List<CrucibleGear> owned, List<ushort> heldItems, uint board, int above, out int spent)
	{
		spent = 0;
		var picks = new List<CrucibleShopPick>();
		var perHp = CrucibleBoard.HpPointsPerHp(CrucibleBoard.CurrentBoard) is { } slope && Player is { MaxHp: > 0 } player
			? slope * player.MaxHp
			: 0f;
		if (perHp <= 0f)
		{
			return picks;
		}

		var gear = CrucibleGearTable;
		var taken = new HashSet<int>();
		// Concept 21, "Nichts verkaufen, was eben gekauft wurde, und nichts ohne Ertrag": a piece bought in the open shop,
		// or chosen by an earlier trade of this list, is never the one sold.
		var chosen = new List<ushort>();
		while (true)
		{
			var load = BoardLoad(owned, board, out var harms);
			(int Row, ushort Id, int Price, CrucibleGear Piece, CrucibleGear Drop, ushort DropId, int Net, float Gain)? best = null;
			foreach (var (row, id, price) in Unworn(offers, owned))
			{
				if (taken.Contains(row) || !gear.TryGetValue(id, out var piece) || piece.SelfHarm || piece.Movement < 0f || piece.Slow > 0f)
				{
					continue;
				}

				foreach (var drop in owned)
				{
					var dropId = GearIdOf(drop);
					if (dropId == 0 || chosen.Contains(dropId) || !MaySellHere(dropId, heldItems, true) || KeptPiece(dropId, harms)
						|| HeldWorth(dropId, heldItems, owned, load) > 0f)
					{
						continue;
					}

					var net = price - SellPriceOf(dropId);
					var gain = perHp * (piece.MaxHp - drop.MaxHp);
					if (net <= tokens - spent && gain > above && (best is not { } known || gain > known.Gain
						|| (gain == known.Gain && net < known.Net)))
					{
						best = (row, id, price, piece, drop, dropId, net, gain);
					}
				}
			}

			if (best is not { } trade)
			{
				return picks;
			}

			_ = taken.Add(trade.Row);
			chosen.Add(trade.Id);
			_ = owned.Remove(trade.Drop);
			owned.Add(trade.Piece);
			spent += trade.Net;
			var dropName = ClientItemName(trade.DropId, trade.Drop.Name);
			_shopSwaps.Add((trade.Row, dropName));
			_shopTradeDrops.Add((trade.DropId, true, dropName));
			picks.Add(new CrucibleShopPick(trade.Row, ClientItemName(trade.Id, trade.Piece.Name), trade.Price,
				Loc.Say($"points before the final fight: +{trade.Gain:0} for its maximum HP {trade.Piece.MaxHp:+0%} against "
				+ $"{trade.Drop.MaxHp:+0%}; sell {dropName} (+{SellPriceOf(trade.DropId)} tokens) first - it brings nothing on the way left")));
		}
	}

	private static int _scoreShopRun = -1;
	private static bool _scoreTokensSpent;

	/// <summary>
	/// K15: whether no territory token has been spent in this run - the bonus "Geizhals" (Coin Clutcher, XBMScoreBonus row 19)
	/// still stands. A purchase shows as a row the open shop lists as bought.
	/// </summary>
	private static bool NoSpendBonusStands(int boughtRows)
	{
		if (CrucibleBoard.Run != _scoreShopRun)
		{
			_scoreShopRun = CrucibleBoard.Run;
			_scoreTokensSpent = false;
		}

		if (boughtRows > 0 && !_scoreTokensSpent)
		{
			_scoreTokensSpent = true;
			DefenseTrace.Line("crucible score: a purchase in this run - the no-spending bonus (Geizhals) is gone");
		}

		return !_scoreTokensSpent;
	}

	/// <summary>
	/// Returns whether the player's HP now, with withHeldHealing plus the healing items held, exceed what the heaviest
	/// way to the final fight demands without a rest or his own healing, plus his potion line. An unmeasured ordinary
	/// fight counts as the board's heaviest measured; false where the way or an elite or final fight is unknown.
	/// </summary>
	private static bool CarriesToFinal(bool withHeldHealing, out float share, out float? load)
	{
		var player = Player;
		share = 0f;
		load = null;
		if (player == null || player.MaxHp == 0)
		{
			return false;
		}

		// A709: what the heaviest way demands fight by fight - each fight's dip, or its net loss plus the demand after it,
		// both without his own healing and with the gear worn as LoadNow takes it - and above that his potion line: below
		// it a healing item goes anyway.
		load = CrucibleRoute.WorstNeedAhead(false, NeedNow) is { } need ? need + Service.Config.UseHpPotionsPercent : null;
		share = (player.CurrentHp / (float)player.MaxHp) + (withHeldHealing ? HealingHeldShare() : 0f);
		return load is { } heaviest && share > heaviest;
	}

	// A709: a fight's net loss and deepest dip with the gear worn, as LoadNow takes the raw load. A799: an ordinary fight never
	// measured counts as heavy as the heaviest measured of the board, as the shop counts it (K13); an unmeasured elite or
	// final fight leaves the way unknown - it is heavier than the others (A661, A1214).
	/// <summary>
	/// Returns a fight's net loss and deepest dip with the gear worn. An ordinary fight never measured counts as heavy
	/// as the heaviest measured of the board, its final fight left out; null for an unmeasured elite or final fight, or
	/// while no fight of the board is measured, and that fight is noted as the unmeasured one.
	/// </summary>
	private static (float Through, float Peak)? NeedNow(uint battle)
	{
		if (CrucibleBoard.NetLoad(battle) is { } net && CrucibleBoard.DipLoad(battle) is { } dip)
		{
			return (WornShare(net), WornShare(dip));
		}

		if (!CrucibleRoute.IsHeavyBattle(battle) && HeaviestMeasuredOfBoard() is { } heaviest)
		{
			return (WornShare(heaviest.Net), WornShare(heaviest.Dip));
		}

		_scoreUnmeasured = battle;
		return null;
	}

	// The fight that left the way unknown at the last weighing, for the trace (A799).
	private static uint _scoreUnmeasured;

	// A799: the heaviest net loss and dip measured among the fights of the board the run is on, but its final fight.
	private static (float Net, float Dip)? HeaviestMeasuredOfBoard()
	{
		(float Net, float Dip)? heaviest = null;
		foreach (var fight in CrucibleBoard.FightsOfBoard(CrucibleBoard.CurrentBoard))
		{
			if (!CrucibleBoard.IsFinalBattle(fight) && CrucibleBoard.NetLoad(fight) is { } net && CrucibleBoard.DipLoad(fight) is { } dip)
			{
				heaviest = heaviest is { } h ? (Math.Max(h.Net, net), Math.Max(h.Dip, dip)) : (net, dip);
			}
		}

		return heaviest;
	}

	/// <summary>
	/// Converts a damage share measured without gear into the share of maximum HP it costs with the gear worn now.
	/// </summary>
	private static float WornShare(float bare)
	{
		var (hp, taken, _, _) = WornFactors();
		return bare * taken / Math.Max(hp, float.Epsilon);
	}

	private static int _scoreRestRun = -1;
	private static bool _scoreRested;

	/// <summary>
	/// K15: whether no rest has been taken in this run - the bonus "Schlaflose Nächte" (Sleepless Survival, XBMScoreBonus row
	/// 21). A rest counts once the game offers its share, the prompt before it; cancelled there, the bonus is given up all
	/// the same - the safe side.
	/// </summary>
	private static bool NoRestBonusStands
	{
		get
		{
			if (CrucibleBoard.Run != _scoreRestRun)
			{
				_scoreRestRun = CrucibleBoard.Run;
				_scoreRested = false;
			}

			return !_scoreRested;
		}
	}

	private static int _scoreGearRun = -1;
	private static bool _scoreGearTaken;

	/// <summary>
	/// K15 (A690): whether "Mit leeren Händen" (XBMScoreBonus row 13) still stands - no beast gear acquired in this run. Gear
	/// listed once in the run gives the bonus up, even after it is sold: the bonus counts what was acquired, not what is
	/// worn (concept 21, K15, "keine Ausrüstung").
	/// </summary>
	private static bool NoGearBonusStands(int gearHeld)
	{
		if (CrucibleBoard.Run != _scoreGearRun)
		{
			_scoreGearRun = CrucibleBoard.Run;
			_scoreGearTaken = false;
		}

		if (gearHeld > 0 && !_scoreGearTaken)
		{
			_scoreGearTaken = true;
			DefenseTrace.Line("crucible score: beast gear acquired in this run - the bonus Mit leeren Händen is gone");
		}

		return !_scoreGearTaken;
	}

	/// <summary>
	/// Records that a campsite was offered in this run, which ends the no-rest score bonus, and writes it to the trace.
	/// Does nothing once the bonus is already gone.
	/// </summary>
	private static void NoteRestOffered()
	{
		if (NoRestBonusStands)
		{
			_scoreRested = true;
			DefenseTrace.Line("crucible score: a rest offered in this run - the no-rest bonus (Schlaflose Nächte) is gone");
		}
	}

	/// <summary>
	/// K15: whether no familiar has been fed in this run - the bonus "Heilfasten" (Starve the Fever, XBMScoreBonus row 17): no
	/// feed slot RSR read in this run is taken.
	/// </summary>
	private static bool NoFeedBonusStands
	{
		get
		{
			if (_feedSlotsRun != CrucibleBoard.Run)
			{
				return true;
			}

			foreach (var slots in _feedSlots.Values)
			{
				if (slots.Fed > 0)
				{
					return false;
				}
			}

			return true;
		}
	}

	/// <summary>
	/// The final fight's healer with the least share of HP among the selected familiars, and its largest loss a use as a share
	/// of its HP (A663); 1 and 0 without a final healer. A716: its HP as K11 measures them - the team agent shows a
	/// fight's losses only once the next fight is told, and this is asked right after a fight.
	/// </summary>
	private static unsafe void FinalHealerShare(AgentXBMPetParty* party, out float healer, out float loss)
	{
		healer = 1f;
		loss = 0f;
		if (party == null || FinalHealers.Count == 0)
		{
			return;
		}

		var pets = party->SelectedPets.AsSpan();
		for (var i = 0; i < pets.Length && i < party->PetCurrentHealth.Length && i < party->PetMaxHealth.Length; i++)
		{
			if (FinalHealers.Contains((BeastmasterPet)pets[i].PetId) && party->PetMaxHealth[i] > 0)
			{
				var share = EffectiveHealth((BeastmasterPet)pets[i].PetId, party->PetCurrentHealth[i]) / (float)party->PetMaxHealth[i];
				if (share <= healer)
				{
					healer = share;
					loss = FinalLossPerUse / (float)party->PetMaxHealth[i];
				}
			}
		}
	}

	/// <summary>
	/// A716: whether the weakest final healer comes to the final fight with a use - its share of HP above its largest loss
	/// a use, or, with <paramref name="fullCounts"/>, full: where nothing the choice at hand brings lifts it above full HP
	/// (a way, a rest), it does not turn on that choice. A use that costs more than the smallest healer holds made every
	/// way unsafe otherwise (11.11.2026: 522 against 521 HP).
	/// </summary>
	private static bool HealerHoldsUse(float healer, float loss, bool fullCounts)
	{
		return loss == 0f || healer > loss || (fullCounts && healer >= 1f);
	}

	/// <summary>
	/// K15 (A691): whether the run needs no rest (<paramref name="rest"/>) or no feed - the player carries the heaviest way
	/// to the final fight with his HP and the healing he holds, and the weakest final healer has more than a use now (K11
	/// holds it before it falls under one, so it comes with one). A716: for a rest a full healer counts too - a rest lifts
	/// it no higher; not for feed, which raises its maximum and lowers what it takes.
	/// </summary>
	private static unsafe bool NeedsNoRestOrFeed(bool rest, out Phrase why)
	{
		var carries = CarriesToFinal(true, out var share, out var load);
		FinalHealerShare(AgentXBMPetParty.Instance(), out var healer, out var loss);
		why = Loc.Say($"you carry the heaviest way to the final fight with your HP and healing held ({share:P0} against {load:P0})")
			+ (loss > 0f ? Loc.Say($", the weakest final healer stands at {healer:P0} against {loss:P0} a use") : Phrase.None);
		return carries && HealerHoldsUse(healer, loss, rest);
	}

	/// <summary>K15: follows the run's inventory; called every frame the board's director is read.</summary>
	private static unsafe void FollowScore(InstanceContentCrucibleOfTheUnbroken* crucible)
	{
		if (CrucibleBoard.Run != _scoreRun)
		{
			_scoreRun = CrucibleBoard.Run;
			_scoreItemsHeld = -1;
			_scoreItemUsed = false;
			_scoreKeepTraced = null;
			_scoreKeepAt = DateTime.MinValue;
		}

		var held = 0;
		for (var i = 0; i < crucible->Inventory.Length; i++)
		{
			if (crucible->Inventory[i].ItemId != 0)
			{
				held++;
			}
		}

		if (_scoreItemsHeld >= 0 && held < _scoreItemsHeld && !_scoreItemUsed)
		{
			_scoreItemUsed = true;
			DefenseTrace.Line("crucible score: an item went from the inventory - the no-item bonus (Sparsamkeit) is gone for this run");
		}

		_scoreItemsHeld = held;
		_scoreItemSlots = crucible->Inventory.Length;
	}

	/// <summary>
	/// K15: whether the items that guard against no present danger - insurance, damage, healing nothing needs - stay in the
	/// inventory for an item bonus: "Sparsamkeit" still stands or "Sammelleidenschaft" is held (A695), and the player's HP
	/// carry the heaviest way to the final fight, included, without a rest (A661's learned loads with the gear worn). Unknown
	/// loads keep nothing - the safe side.
	/// </summary>
	private static bool KeepsNoItemBonus(IBattleChara player)
	{
		if (!ItemBonusAtStake || player.MaxHp == 0)
		{
			// Traced again once a bonus is at stake anew - "Sammelleidenschaft" returns with ten items held.
			if (_scoreKeepTraced == true)
			{
				_scoreKeepTraced = null;
			}

			return false;
		}

		// Weighed again at most once a GCD: the way ahead is walked anew each time.
		var now = DateTime.UtcNow;
		if ((now - _scoreKeepAt).TotalSeconds < DataCenter.DefaultGCDTotal)
		{
			return _scoreKeep;
		}

		_scoreKeepAt = now;
		_scoreUnmeasured = 0;
		var keep = CarriesToFinal(false, out var share, out var load);
		if (_scoreKeepTraced != keep)
		{
			_scoreKeepTraced = keep;
			var bonus = NoItemBonusAtStake ? "the no-item bonus (Sparsamkeit)" : "the bonus for ten items held (Sammelleidenschaft)";
			DefenseTrace.Line(keep
				? $"crucible score: items kept for {bonus} - you at {share:P0} carry the heaviest way to the final fight, {load:P0}"
				: load is { } need
					? $"crucible score: items go again - the heaviest way to the final fight, {need:P0}, is more than your {share:P0}"
					: _scoreUnmeasured != 0
						? CrucibleBoard.IsFinalBattle(_scoreUnmeasured)
							? $"crucible score: items go again - fight {_scoreUnmeasured} on the way, the final fight, was never measured on this board"
							: $"crucible score: items go again - fight {_scoreUnmeasured} on the way was never measured, nor any other on this board"
						: "crucible score: items go again - where the run stands on the board is not known before its first fight is told");
		}

		_scoreKeep = keep;
		_scoreShortKnown = !keep && load != null;
		return keep;
	}

	// K15 (A829, rule 2): the tokens the shop showed last in this run and the fights the run had ended by then; by board, the
	// least tokens a fight earned between two shops of one run over the session.
	private static (int Run, int Tokens, int Fights) _tokensSeen = (-1, 0, 0);
	// A1230: the fights since the last shop in which Merchant's Eye was used.
	private static int _tokenBoostedFights;
	private static readonly Dictionary<uint, float> _tokenIncome = [];
	// A1031: what the Talerregen line said last in which run - written again in each run's first shop and on each change.
	private static (int Run, string State) _richesTraced = (-1, string.Empty);

	/// <summary>
	/// Returns the tokens the shop keeps for Rolling in Riches, so that with the fights before the final one at the
	/// least measured rate the run still reaches it; 0 without the bonus, while the way is not carried or out of reach.
	/// Also stores tokens and fights as the last shop's and learns the board's tokens per fight.
	/// </summary>
	private static int TokensToKeep(int tokens, bool carries)
	{
		var board = CrucibleBoard.CurrentBoard;
		var run = CrucibleBoard.Run;
		var fights = CrucibleBoard.RunFights;
		if (_tokensSeen.Run == run && fights > _tokensSeen.Fights && tokens >= _tokensSeen.Tokens)
		{
			// Review A830: the least earned a fight between two shops - treasure and random spaces make the mean too large.
			// A1230: a fight won under Merchant's Eye paid twice, so it counts as two.
			var each = (tokens - _tokensSeen.Tokens) / (float)(fights - _tokensSeen.Fights + _tokenBoostedFights);
			_tokenIncome[board] = _tokenIncome.TryGetValue(board, out var known) ? Math.Min(known, each) : each;
			DefenseTrace.Line($"crucible tokens: {tokens - _tokensSeen.Tokens} earned in {fights - _tokensSeen.Fights} fight(s) since the last shop, "
				+ $"{_tokenBoostedFights} of them with Merchant's Eye");
		}

		if (_tokensSeen.Run != run || fights > _tokensSeen.Fights)
		{
			_tokenBoostedFights = 0;
		}

		_tokensSeen = (run, tokens, fights);
		var needed = RichesTokens;
		if (needed <= 0 || CrucibleBoard.BonusPoints(CrucibleBoard.ScoreBonus.RollingInRiches) <= 0)
		{
			TraceRiches(run, "none", "crucible score: Talerregen is not awarded on this board - no tokens kept for it");
			return 0;
		}

		if (!carries)
		{
			TraceRiches(run, "carry", $"crucible score: no tokens kept for Talerregen ({needed}) - you do not carry the way to the final "
				+ "fight with your HP and healing held, so the tokens go to safety");
			return 0;
		}

		var perFight = _tokenIncome.TryGetValue(board, out var income) ? income : 0f;
		var earned = CrucibleRoute.FightsAhead() is { } ahead ? (int)(perFight * Math.Max(0, ahead.Normal + ahead.Heavy - FinalFights)) : 0;
		var keep = tokens + earned >= needed ? Math.Max(0, needed - earned) : 0;
		TraceRiches(run, $"keep {keep}", keep > 0
			? $"crucible score: shop keeps {keep} of {tokens} tokens for Talerregen ({needed}) - {earned} to come at {perFight:0} a fight; you carry the way"
			: $"crucible score: Talerregen ({needed}) not at stake in the shop - {tokens} tokens and {earned} to come");
		return keep;

		// A1031: the line once a run and on each change of what the shop does for the bonus.
		static void TraceRiches(int run, string state, string line)
		{
			if (_richesTraced != (run, state))
			{
				_richesTraced = (run, state);
				DefenseTrace.Line(line);
			}
		}
	}

	// The final fight on the way: its tokens come with the board's end, not before it (A829: not measured, the safe side).
	private const int FinalFights = 1;

	// K15 (A829): the tokens "Talerregen" asks for, read from its English condition ("at least 2,000 territory tokens");
	// 0 while the sheet does not name them.
	private static int RichesTokens => (_richesTokens ??= ReadRichesTokens()) ?? 0;
	private static int? _richesTokens;

	/// <summary>
	/// Reads the number of territory tokens the Rolling in Riches bonus requires from its English condition text; 0
	/// when the number is missing, null when the sheet could not be read.
	/// </summary>
	private static int? ReadRichesTokens()
	{
		if (!EnglishSheet.TryRow<Lumina.Excel.Sheets.XBMScoreBonus>((uint)CrucibleBoard.ScoreBonus.RollingInRiches, out var bonus))
		{
			return null;
		}

		var text = bonus?.Unknown1.ToString() ?? string.Empty;
		var start = 0;
		while (start < text.Length && !char.IsAsciiDigit(text[start]))
		{
			start++;
		}

		var end = start;
		while (end < text.Length && (char.IsAsciiDigit(text[end]) || text[end] == ','))
		{
			end++;
		}

		_ = int.TryParse(text.AsSpan(start, end - start).TrimEnd(','), System.Globalization.NumberStyles.AllowThousands,
			System.Globalization.CultureInfo.InvariantCulture, out var value);
		return value;
	}
}
