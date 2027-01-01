using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using Dalamud.Game;
using ECommons.DalamudServices;
using ECommons.UIHelpers.AtkReaderImplementations;
using FFXIVClientStructs.FFXIV.Client.Game.Event;
using FFXIVClientStructs.FFXIV.Client.Game.InstanceContent;
using FFXIVClientStructs.FFXIV.Client.UI;
using FFXIVClientStructs.FFXIV.Client.UI.Agent;
using FFXIVClientStructs.FFXIV.Component.GUI;

namespace RotationSolver.Rotations.Limited.Beastmaster;

/// <summary>
/// K10 of the Crucible (concept 21, "K10 – Zwischen den Kämpfen", Laden, A569): while a shop on a board is open, what to
/// buy - safety first, as far as tokens and slots go - and on request the purchases one row at a time. Nothing is bought
/// without the click.
/// </summary>
public partial class BeastmasterRotation
{
	/// <summary>One recommended purchase: the shop row, the item, its price, and why.</summary>
	public readonly record struct CrucibleShopPick(int Row, string Name, int Price, Phrase Why);

	// What a piece of beast gear does, read once from its English effect text (XBMItem): the shares it changes - maximum HP,
	// damage taken, physical and magic vulnerability, evasion, movement speed, slow, HP recovery, HP at the end of a
	// battle - whether it revives you, whether it inflicts a status on you, and the ailments it makes you immune to.
	private readonly record struct CrucibleGear(string Name, float MaxHp, float DamageTaken, float PhysicalVulnerability,
		float MagicVulnerability, float Evasion, float Movement, float Slow, float Recovery, float Curing, bool Life,
		bool SelfHarm, List<string> Resists, string RestItem = "", float EscapeChance = 0f, int TreasureItems = 0,
		string KillStack = "", float KillStackTaken = 0f, int KillStackMax = 0, float DamageDealt = 0f, float PhysicalDealt = 0f,
		float MagicDealt = 0f, float CritRate = 0f, float Haste = 0f, bool AlsoFamiliar = false, float BlockStrength = 0f,
		float AbsorbChance = 0f, byte AbsorbAspect = 0, List<CrucibleProc>? Procs = null, float AutoAddPotency = 0f,
		float CounterPotency = 0f, float LootRate = 0f, float TokenRate = 0f, float TPAccumulation = 0f, float TPRecover = 0f,
		float RapidRecast = 0f, float CritPower = 0f);

	/// <summary>
	/// What a set of gear makes of the player's defences and of the team's pace, folded piece by piece (A830): his maximum HP
	/// (1 + its raises), the damage he takes, his physical and magic vulnerability with evasion, his extra healing, and the
	/// pace. The way's test, the campsite and the learned loads take the defences only (review A830); the scale of shop and
	/// treasure takes the pace on the part of his load that came from enemy auto-attacks.
	/// </summary>
	private struct GearFold
	{
		private float _player, _familiar, _share, _auto;

		public float Hp, Physical, Magic, Recovery, Curing;

		/// <summary>The damage he takes, a factor, by his defences alone.</summary>
		public float Taken;

		/// <summary>A830: the factor the familiars' feed adds to their damage, the mean over the team; 1 without feed.</summary>
		public float FamiliarFeed;

		// A832: the shares and the feed hold for every set, the empty one too - a piece's pace is the ratio with and without it.
		public static GearFold Start((float Share, float Physical, float FamiliarPhysical, float CritGain, float Auto) basis, float feed = 1f)
			=> new() { Hp = 1f, Taken = 1f, Physical = 1f, Magic = 1f, _player = 1f, _familiar = 1f, FamiliarFeed = feed,
				_share = basis.Share, _auto = basis.Auto };

		/// <summary>
		/// Multiplies one piece of beast gear into the running factors for maximum HP, damage taken and damage dealt by
		/// player and familiar; recovery and curing are added up.
		/// </summary>
		public void Add(CrucibleGear piece, (float Share, float Physical, float FamiliarPhysical, float CritGain, float Auto) basis)
		{
			Hp *= 1f + piece.MaxHp;
			Taken *= 1f - piece.DamageTaken;
			Physical *= (1f - piece.PhysicalVulnerability) * (1f - piece.Evasion);
			Magic *= 1f - piece.MagicVulnerability;
			Recovery += piece.Recovery;
			Curing += piece.Curing;

			// A830: the damage with this piece - damage dealt, its physical and magic parts on the dealer's shares of them,
			// critical hit rate on what a critical hit adds, haste on weaponskills and auto-attacks, slow against them.
			var shared = (1f + piece.DamageDealt) * (1f + (piece.CritRate * basis.CritGain))
				/ Math.Max(1f - piece.Haste, float.Epsilon) / (1f + piece.Slow);
			_player *= shared * (1f + (piece.PhysicalDealt * basis.Physical)) * (1f + (piece.MagicDealt * (1f - basis.Physical)));
			if (piece.AlsoFamiliar)
			{
				_familiar *= shared * (1f + (piece.PhysicalDealt * basis.FamiliarPhysical))
					* (1f + (piece.MagicDealt * (1f - basis.FamiliarPhysical)));
			}

		}

		/// <summary>A1023: what the gear adds to his damage beyond its stats (added and counter damage, statuses).</summary>
		public void ScalePlayer(float factor) => _player *= factor;

		/// <summary>
		/// Returns the team's pace: the player's share of its damage at his factor, the familiars' share at theirs
		/// times their feed; 1 without gear only while no feed adds damage, and 1 while no share is measured.
		/// </summary>
		public readonly float Pace => _share > 0f ? (_share * _player) + ((1f - _share) * _familiar * FamiliarFeed) : 1f;

		/// <summary>
		/// The damage he takes on the shop's scale: his defences, and the pace on the part of his load from enemy auto-attacks -
		/// they come at a fixed delay, so a fight the team ends sooner brings fewer of them.
		/// </summary>
		public readonly float ScaleTaken => Taken * (1f - _auto + (_auto / Math.Max(Pace, float.Epsilon)));
	}

	// A677: gear that grants a stack on each kill whose effect lowers the damage you take (Demonic Armor: "Grants one stack
	// of High Wire upon defeating an enemy. High Wire Effect: ... reduces damage taken by 5% ... Maximum Stacks: 4").
	private static readonly Regex GearKillStack = new(
		@"Grants one stack of (?<status>[A-Z][A-Za-z' ]*?) upon defeating an enemy\.[\s\S]*?\k<status> Effect: [^\n]*?reduces damage taken by (?<share>\d+)%[\s\S]*?Maximum Stacks: (?<max>\d+)",
		RegexOptions.CultureInvariant);

	/// <summary>
	/// K8 "Auslöser" (A677): the stacking status the worn gear grants on a kill, the share of damage taken each stack takes
	/// off, and the most stacks; null without such gear.
	/// </summary>
	internal static (string Status, float Taken, int Max)? WornKillStack()
	{
		if (_gearSeen is not { } seen || seen.Run != CrucibleBoard.Run)
		{
			return null;
		}

		var gear = CrucibleGearTable;
		foreach (var id in seen.Gear)
		{
			if (gear.TryGetValue(id, out var piece) && piece.KillStack.Length > 0 && piece.KillStackMax > 0)
			{
				return (piece.KillStack, piece.KillStackTaken, piece.KillStackMax);
			}
		}

		return null;
	}

	// A671: gear that offers escape from enemy spaces (Coward's Knife) and that grants more items on treasure spaces (Thief's
	// Knife: "Grants two items on treasure spaces").
	private static readonly Regex GearEscape = new(@"(?<chance>\d+)% chance to offer escape from an enemy space", RegexOptions.CultureInvariant);
	private static readonly Regex GearTreasureItems = new(@"Grants (?<count>[a-z]+|\d+) items on treasure spaces", RegexOptions.CultureInvariant);

	// A671: what the gear the run wears does on the way - the chance an enemy space offers escape, and the items a treasure
	// space grants (1 without a piece that grants more).
	internal static (float EscapeChance, int TreasureItems) WornWayEffects()
	{
		var chance = 0f;
		var treasure = 1;
		if (_gearSeen is { } seen && seen.Run == CrucibleBoard.Run)
		{
			var gear = CrucibleGearTable;
			foreach (var id in seen.Gear)
			{
				if (gear.TryGetValue(id, out var piece))
				{
					chance = Math.Max(chance, piece.EscapeChance);
					treasure = Math.Max(treasure, piece.TreasureItems);
				}
			}
		}

		return (chance, treasure);
	}

	// A669: gear that brings an item at each rest - "Procures one random beast potion upon resting at campsites".
	private static readonly Regex GearRestItem = new(@"Procures one random (?<item>[a-z][a-z' -]*?) upon resting at campsites",
		RegexOptions.CultureInvariant);

	/// <summary>
	/// K13 (A669): the least an item of the kind <paramref name="kind"/> heals ("beast potion": G1 to G4 Beast Potion, the
	/// G1's 10 %) - which one a rest brings is chance; 0 where no healing item of that kind is known.
	/// </summary>
	private static float LeastHealOf(string kind)
	{
		var least = 0f;
		foreach (var item in CrucibleItems.Values)
		{
			if (item.Kind == CrucibleItemKind.Heal && item.Name.EndsWith(kind, StringComparison.OrdinalIgnoreCase)
				&& (least <= 0f || item.Value < least))
			{
				least = item.Value;
			}
		}

		return least;
	}

	private static readonly Regex GearStat = new(
		@"(?<stat>Maximum HP|Damage Taken|Physical Vulnerability|Magic Vulnerability|Evasion|Movement Speed|Slow|Physical Damage Dealt|Magic Damage Dealt|Damage Dealt|Critical Hit Rate|Haste) (?<sign>[+-])(?<share>\d+)%",
		RegexOptions.CultureInvariant);
	// A830: the mark of a piece whose effects reach the familiar too ("Crown of the Wild", "Staff of the Wise").
	private const string AlsoFamiliarText = "Effects also apply to summoned familiar";
	private static readonly Regex GearRecovery = new(@"Increases HP recovery via actions and crucible items by (?<share>\d+)%",
		RegexOptions.CultureInvariant);
	private static readonly Regex GearCuring = new(@"Recovers (?<share>\d+)% of maximum HP at the end of battles",
		RegexOptions.CultureInvariant);
	private static readonly Regex GearResists = new(@"(?<ailment>[A-Z][a-z]+) Resistance \+\d+%", RegexOptions.CultureInvariant);
	// "to inflict Stun on self" (Thunder Axe) as well as "Keen Edge Effect: Inflicts damage over time on self" (Wind Mask).
	private static readonly Regex GearSelfHarm = new(@"\binflicts? [^.]*? on self", RegexOptions.CultureInvariant | RegexOptions.IgnoreCase);

	// Buying row r is the shop's callback [2, r] (Daedalus 74659a6, recorded 22.10.2026; BeastHelper be40a1e, after AutoDuty's
	// Screens.ItemShop.Buy): the game's command of XBMContentsItemShop, checked after each click at the row's sold flag.
	private const int ShopBuyCallback = 2;

	private static Dictionary<ushort, CrucibleGear>? _crucibleGear;

	private static List<int>? _shopWanted;
	private static (int Row, DateTime At)? _shopLastBuy;
	private static (int Coins, int Bought, int Gear, int Items, uint Board, double Fights, float Stretch, int Feed, bool Fled)? _shopKey;
	private static string _shopTraced = string.Empty;

	// K13 (A578): the gear the last shop of this run showed held, with the slots - the treasure window does not list it.
	// A662: by run (CrucibleBoard.Run), not by area - a new run on the same board is the same area and starts without gear.
	private static (int Run, List<ushort> Gear, int Slots)? _gearSeen;

	private static readonly List<CrucibleGear> _wornScratch = [];

	// A1023: the scale's value of a token in the last shop weighed - its best offer's value per token; 0 before one.
	private static float _valuePerToken;

	// A808: the gear RSR took from a treasure in this run.
	private static (int Run, List<ushort> Gear)? _gearTaken;

	/// <summary>
	/// Stores the gear a window of the board shows held, with its slots, adding every
	/// piece RSR took from a treasure in this run that no window has listed yet; sets the worn block, TP, recast and
	/// critical values and ends the no-gear bonus. Does nothing outside the Crucible; traces each change.
	/// </summary>
	internal static void NoteGearHeld(List<ushort> gear, int slots)
	{
		// From here on the windows alone say whether a listed piece is still worn: it may be sold.
		if (_gearTaken is { } listed && listed.Run == CrucibleBoard.Run)
		{
			_ = listed.Gear.RemoveAll(gear.Contains);
		}

		StoreGearHeld(gear, slots);
	}

	/// <summary>
	/// Stores the gear held, with every piece RSR took from a treasure in this run that no window has listed yet, and what
	/// follows from it. Does nothing outside the Crucible; traces each change.
	/// </summary>
	private static void StoreGearHeld(List<ushort> gear, int slots)
	{
		if (!DataCenter.IsInCrucible)
		{
			return;
		}

		// What RSR took from a treasure in this run stays held until a window lists it - a refresh may still show the list
		// from before the take.
		if (_gearTaken is { } taken && taken.Run == CrucibleBoard.Run)
		{
			foreach (var id in taken.Gear)
			{
				if (!gear.Contains(id))
				{
					gear.Add(id);
				}
			}
		}

		var before = _gearSeen is { } seen && seen.Run == CrucibleBoard.Run ? seen.Gear : null;
		_gearSeen = (CrucibleBoard.Run, gear, slots);
		_ = NoGearBonusStands(gear.Count);

		// A1016: the block strength worn, for the cut a block is measured with. A1026: the TP accumulation, TP recovery, rapid
		// recast and critical hit power worn, for what the TP gains, recoveries and critical hits are measured with.
		float strength = 0f, accumulation = 0f, recover = 0f, rapid = 0f, power = 0f;
		foreach (var id in gear)
		{
			if (CrucibleGearTable.TryGetValue(id, out var piece))
			{
				strength += piece.BlockStrength;
				accumulation += piece.TPAccumulation;
				recover += piece.TPRecover;
				rapid += piece.RapidRecast;
				power += piece.CritPower;
			}
		}

		CrucibleBoard.WornBlockStrength = strength;
		CrucibleBoard.WornTPAccumulation = accumulation;
		CrucibleBoard.WornTPRecover = recover;
		CrucibleBoard.WornRapidRecast = rapid;
		CrucibleBoard.WornCritPower = power;
		var same = before != null && before.Count == gear.Count;
		for (var i = 0; same && i < gear.Count; i++)
		{
			same = before!.Contains(gear[i]);
		}

		if (!same)
		{
			DefenseTrace.Line($"crucible gear held: {(gear.Count > 0 ? string.Join(", ", gear.ConvertAll(OfferName)) : "none")}");
			TracePace(gear);
		}
	}

	/// <summary>
	/// K10 Campsite (A661): what the gear worn in this run makes of the player's defences - his maximum HP (1 + its raises),
	/// the damage he takes, and his physical and magic vulnerability with evasion, each as a factor, multiplied over the pieces
	/// as the shop weighs them; all 1 before the run shows any gear. No pace: these weigh what is held back (review A830).
	/// A1221: with <paramref name="nullifiedInLoad"/>, without what the gear nullifies - for taking a measured load back to
	/// no gear, as that load holds the nullified hits already.
	/// </summary>
	internal static (float Hp, float Taken, float Physical, float Magic) WornFactors(bool nullifiedInLoad = false)
	{
		// A1016: the fight's tests read this every frame - the pieces worn go into one list kept for it.
		var fold = GearFold.Start(default);
		if (_gearSeen is not { } seen || seen.Run != CrucibleBoard.Run)
		{
			return (fold.Hp, fold.Taken, fold.Physical, fold.Magic);
		}

		var gear = CrucibleGearTable;
		var worn = _wornScratch;
		worn.Clear();
		var blockStrength = 0f;
		var movement = 0f;
		foreach (var id in seen.Gear)
		{
			if (gear.TryGetValue(id, out var piece))
			{
				fold.Add(piece, default);
				worn.Add(piece);
				blockStrength += piece.BlockStrength;
				movement += piece.Movement;
			}
		}

		// A1016, A1026: as the shop's fold.
		fold.Taken *= BlockFactor(blockStrength) * (1f - EventCover(worn, nullifiedInLoad)) * MovementFactor(movement);
		fold.Physical *= ProcEvasion(worn);
		return (fold.Hp, fold.Taken, fold.Physical, fold.Magic);
	}

	/// <summary>
	/// A666: whether the gear this run wears holds a piece of the English name <paramref name="name"/> ("crimson ribbon"), as an
	/// item's text names it after "When carrying".
	/// </summary>
	private static bool WearsGearNamed(string name)
	{
		if (name.Length == 0 || _gearSeen is not { } seen || seen.Run != CrucibleBoard.Run)
		{
			return false;
		}

		var sheet = Svc.Data.GetExcelSheet<Lumina.Excel.Sheets.XBMItem>(ClientLanguage.English);
		foreach (var id in seen.Gear)
		{
			if (sheet?.GetRowOrDefault(id) is { } row && string.Equals(row.Unknown2.ToString(), name, StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
		}

		return false;
	}

	// A673: whether the gear this run wears makes the player immune to the status named ("Petrification Resistance +100%").
	internal static bool WornResists(string status)
	{
		if (_gearSeen is not { } seen || seen.Run != CrucibleBoard.Run)
		{
			return false;
		}

		var gear = CrucibleGearTable;
		foreach (var id in seen.Gear)
		{
			if (gear.TryGetValue(id, out var piece) && GearResistsAilment(piece, status))
			{
				return true;
			}
		}

		return false;
	}

	// A668: whether gear holds a piece of the English name an item's text names after "When carrying" ("crimson ribbon").
	private static bool Carries(List<CrucibleGear> gear, string name)
	{
		if (name.Length == 0)
		{
			return false;
		}

		foreach (var piece in gear)
		{
			if (string.Equals(piece.Name, name, StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
		}

		return false;
	}

	// A668: whether an item held grants the status <paramref name="status"/> (Spirit of the Breathtaker).
	private static bool GrantsHeld(List<ushort> held, string status)
	{
		if (status.Length == 0)
		{
			return false;
		}

		foreach (var id in held)
		{
			if (CrucibleItems.TryGetValue(id, out var item) && item.Kind == CrucibleItemKind.Buff
				&& string.Equals(item.Status, status, StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
		}

		return false;
	}

	/// <summary>
	/// K13 (A668): what a protective item catches in the heaviest fight, as a share of your HP - the mitigation its share of the
	/// damage in the best window of its duration, the reflection the magic damage in it, Blink the physical hits in a row, as
	/// many as its stacks -, its duration as the gear gives it and its stacks with the items held; and that duration, those
	/// stacks and the share of the fight's damage of its kind caught.
	/// </summary>
	private static (float Value, double Seconds, int Stacks, float Share) ProtectionValue(CrucibleItem item, List<CrucibleGear> gear,
		List<ushort> held, (float Heavy, float HeavyPhysical, float HeavyMagic) load)
	{
		var seconds = item.LongerDuration > 0f && Carries(gear, item.LongerWith) ? item.LongerDuration
			: item.Duration > 0f ? item.Duration : double.MaxValue;
		var stacks = item.Stacks + (item.MoreStacks > 0 && GrantsHeld(held, item.GainsFrom) ? item.MoreStacks : 0);
		var (heavy, kind) = item.Kind switch
		{
			CrucibleItemKind.Mitigate => (item.Value * load.Heavy, (CrucibleBoard.HitKind?)null),
			CrucibleItemKind.NullifyPhysical => (load.HeavyPhysical, CrucibleBoard.HitKind.Physical),
			// A1223: Reflect at the share of magic hits it turned away, as measured.
			CrucibleItemKind.ReflectMagic => (load.HeavyMagic * CrucibleBoard.ReflectRate, CrucibleBoard.HitKind.Magic),
			_ => (0f, null),
		};

		if (heavy <= 0f)
		{
			return (0f, seconds, stacks, 0f);
		}

		var share = CrucibleBoard.CaughtShare(seconds, item.Kind == CrucibleItemKind.NullifyPhysical ? stacks : 0, kind);
		return (heavy * share, seconds, stacks, share);
	}

	/// <summary>
	/// Returns what an Auto-potion item is worth as a share of your HP, with its duration and the chance that the
	/// effect expires at each restore: of what you can still heal, the part below its line, for the share of the
	/// heaviest fight it lasts, over the expected restores - the first sure, each further one only if the effect
	/// stayed.
	/// </summary>
	private static (float Value, double Seconds, float Expires) AutoPotionValue(CrucibleItem item, List<CrucibleGear> gear,
		List<ushort> held, float healable, float recovery)
	{
		var seconds = item.LongerDuration > 0f && Carries(gear, item.LongerWith) ? item.LongerDuration
			: item.Duration > 0f ? item.Duration : double.MaxValue;
		var expires = item.ExpiresWith > 0f && GrantsHeld(held, item.GainsFrom) ? item.ExpiresWith : item.Expires;
		var restores = item.Value * (1f + recovery);
		var below = Math.Max(0f, healable - (1f - item.AutoBelow)) * CrucibleBoard.ShareFromStart(seconds);
		var value = 0f;
		var chance = 1f;
		while (restores > 0f && below > 0f && chance > 0f)
		{
			value += chance * Math.Min(restores, below);
			below -= restores;
			chance *= 1f - expires;
		}

		return (value, seconds, expires);
	}

	/// <summary>Whether a shop is open and the recommendation runs, for the window.</summary>
	public static bool CrucibleShopOpen { get; private set; }

	/// <summary>What the protective gear is weighed against: the damage measured here, or the board's enemies in the sheet.</summary>
	public static Phrase CrucibleShopBasis { get; private set; } = Phrase.None;

	/// <summary>The purchases RSR recommends while a shop is open, computed in the update; empty while none is open.</summary>
	public static IReadOnlyList<CrucibleShopPick> CrucibleShopRecommendation { get; private set; } = [];

	/// <summary>The tokens the open shop shows, and what the recommendation leaves of them.</summary>
	public static (int Tokens, int Left) CrucibleShopTokens { get; private set; }

	/// <summary>What the purchases did last, for the window.</summary>
	public static Phrase CrucibleShopStatus { get; private set; } = Phrase.None;

	// A1011: the trade in the list - its row and the piece to sell before it - which "Buy" leaves to the sale.
	// A1011, A1013: the rows bought only after the sale of a held piece, with that piece's name.
	private static readonly List<(int Row, string Sell)> _shopSwaps = [];

	// A1253: the sales the search over purchases and sales chose, in this weighing.
	private static readonly List<CrucibleSellAdvice> _scaleSales = [];

	// The weighings after which the search ends with the best choice so far.
	private const int ShopSearchLimit = 2000;

	// A1014: the pieces of the pool the picks need sold - Buy waits for them.
	private static List<string> _shopSales = [];

	// A1061: the pieces bought in the open shop, one entry each - no way of selling takes them in the same visit.
	private static readonly List<ushort> _boughtHere = [];

	// A1061: the rows of the click that were trades - bought even when the list, weighed again after their sale, drops them.
	private static readonly List<int> _clickTrades = [];

	// A1273: the rows of a scale choice that sells a piece as well - trades of the click like the swaps - and the slots free of
	// each kind as last read.
	private static readonly List<int> _scaleTradeRows = [];
	private static (int Items, int Gear) _shopSlotsFree;

	// A1027: the held pieces a trade of the list sells first - row, kind and name, for "Sell and buy".
	private static readonly List<(ushort Id, bool Gear, string Name)> _shopTradeDrops = [];

	// A1027: the sales asked for with the window's button, and the one sent last - with how many of it were held then and
	// when it was sent or the game last asked about it.
	private static List<(ushort Id, bool Gear, string Name)>? _sellWanted;
	private static (ushort Id, bool Gear, string Name, int Before, DateTime At)? _shopLastSell;

	// A1027 (Daedalus be2e210, recording of 04.11.2026): the shop sells the item in slot k with [3, k], the gear in slot k with
	// [4, k]; the game asks before each.
	private const int ShopSellItemCallback = 3;
	private const int ShopSellGearCallback = 4;

	/// <summary>
	/// True while this is the last shop before the final fight and a piece of the sale pool may go for tokens without a
	/// purchase: not where the pool keeps it from tokens, not an item while the no-item bonus stands. Whether it can
	/// still act in the final fight is not checked here.
	/// </summary>
	private static bool LastShopSells((ushort Id, bool Gear, int Price, bool ForTokens) piece)
		=> SpoilsAhead() is 0 && piece.ForTokens && (piece.Gear || !NoItemBonusAtStake);

	/// <summary>
	/// A1061 (concept 21, "Nichts verkaufen, was eben gekauft wurde"): of the pieces not yet <paramref name="sold"/> the last
	/// shop may sell without a purchase, the ones it sells and why. A piece that cannot act in the final fight goes (A1027).
	/// One that can - a healing or protective item, gear - goes only while the tokens at the end, <paramref name="tokens"/>,
	/// miss Talerregen without the sales and reach it with them, the best paid first until they do: after the last shop
	/// tokens count only there, and a piece sold for nothing is the reserve against a final fight heavier than measured.
	/// </summary>
	private static List<(int Index, Phrase Why)> LastShopSales(List<(ushort Id, bool Gear, int Price, bool ForTokens)> pieces,
		bool[] sold, int tokens)
	{
		var sales = new List<(int, Phrase)>();
		var acting = new List<int>();
		for (var i = 0; i < pieces.Count; i++)
		{
			if (sold[i] || !LastShopSells(pieces[i]))
			{
				continue;
			}

			if (ActsInFinalFight(pieces[i].Id, pieces[i].Gear))
			{
				acting.Add(i);
			}
			else
			{
				sales.Add((i, Loc.Say("the last shop before the final fight: it cannot act in the final fight")));
				tokens += pieces[i].Price;
			}
		}

		var needed = CrucibleBoard.BonusPoints(CrucibleBoard.ScoreBonus.RollingInRiches) > 0 ? RichesTokens : 0;
		var offered = 0;
		foreach (var i in acting)
		{
			offered += pieces[i].Price;
		}

		if (acting.Count == 0 || needed <= 0 || tokens >= needed || tokens + offered < needed)
		{
			return sales;
		}

		acting.Sort((a, b) => pieces[b].Price.CompareTo(pieces[a].Price));
		foreach (var i in acting)
		{
			if (tokens >= needed)
			{
				break;
			}

			sales.Add((i, Loc.Say($"the last shop before the final fight: its tokens reach {BonusWords(CrucibleBoard.ScoreBonus.RollingInRiches)} ({needed})")));
			tokens += pieces[i].Price;
		}

		return sales;
	}

	/// <summary>
	/// True when a piece counts as able to act in the final fight: gear while worn, an item that heals, protects,
	/// cures a familiar or raises HP, or a tome that turns the damage to another kind. False for a cure or serum, a smoke
	/// bomb, the Blessed Horn, an item for tokens or spoils, and a damage or buff item (never in the sale pool).
	/// </summary>
	private static bool ActsInFinalFight(ushort id, bool gear)
		=> gear || CrucibleItems.TryGetValue(id, out var item) && item.Kind is CrucibleItemKind.Heal or CrucibleItemKind.AutoPotion
			or CrucibleItemKind.Mitigate or CrucibleItemKind.NullifyPhysical or CrucibleItemKind.ReflectMagic
			or CrucibleItemKind.AbsorbElement or CrucibleItemKind.CureFamiliar or CrucibleItemKind.MaxHp
			or CrucibleItemKind.Convert;

	/// <summary>K10: sell what the list sells (A1027), then buy the recommended rows, one at a time, each checked before the next.</summary>
	public static void RequestCrucibleShop()
	{
		var rows = new List<int>();
		foreach (var pick in CrucibleShopRecommendation)
		{
			rows.Add(pick.Row);
		}

		var sells = new List<(ushort Id, bool Gear, string Name)>();
		foreach (var sell in CrucibleShopSells)
		{
			if (sell.Id != 0)
			{
				sells.Add((sell.Id, sell.Gear, sell.Name));
			}
		}

		sells.AddRange(_shopTradeDrops);
		_clickTrades.Clear();
		foreach (var (row, _) in _shopSwaps)
		{
			_clickTrades.Add(row);
		}

		_clickTrades.AddRange(_scaleTradeRows);

		// The trades first: their slot and tokens came from their sales, and once they are bought the list weighed again is
		// the one of the click.
		var others = rows.FindAll(static row => !_clickTrades.Contains(row));
		_ = rows.RemoveAll(static row => !_clickTrades.Contains(row));
		rows.AddRange(others);
		_sellWanted = sells;
		_shopLastSell = null;
		_shopWanted = rows;
		_shopLastBuy = null;
		CrucibleShopStatus = rows.Count == 0 && sells.Count == 0 ? Loc.Say("nothing to buy")
			: sells.Count > 0 ? Loc.Say($"selling {sells.Count}, then buying {rows.Count}...") : Loc.Say($"buying {rows.Count}...");
	}

	/// <summary>
	/// K10: every frame with the shop open - the recommendation (when <paramref name="recommend"/>), and the purchases asked
	/// for with the window's button.
	/// </summary>
	// A806: the shop window's layout as ECommons' ReaderXBMContentsItemShop reads it - the stock count at value 2, the rows
	// from value 3, five values each.
	private const int ShopStockCountValue = 2;
	private const int ShopStockFirstValue = 3;
	private const int ShopStockRowValues = 5;

	/// <summary>
	/// Runs every frame for the Crucible shop window: keeps the purchase recommendation current and carries on a
	/// requested purchase or sale one step at a time, waiting while the game asks for confirmation. Clears everything
	/// when the shop is closed, in combat or with recommendations off.
	/// </summary>
	internal static unsafe void FollowCrucibleShop(bool recommend)
	{
		var shop = (AtkUnitBase*)Svc.GameGui.GetAddonByName("XBMContentsItemShop").Address;
		if (!recommend || !DataCenter.IsInCrucible || InCombat || shop == null || !shop->IsVisible)
		{
			CrucibleShopOpen = false;
			CrucibleShopRecommendation = [];
			CrucibleShopSells = [];
			_shopWanted = null;
			_shopLastBuy = null;
			_sellWanted = null;
			_shopLastSell = null;
			_shopKey = null;
			_shopTraced = string.Empty;
			CrucibleShopStatus = Phrase.None;
			return;
		}

		CrucibleShopOpen = true;

		// A806 (cause, not symptom): the window shows before the game fills its values; ECommons' reader then throws
		// (ArgumentOutOfRangeException in AtkReader.EnsureCount). Read only once the values
		// hold the stock count and every row it names - the stock starts at value 3, five values a row.
		if (shop->AtkValuesCount <= ShopStockCountValue || shop->AtkValues[ShopStockCountValue].Type != FFXIVClientStructs.FFXIV.Component.GUI.AtkValueType.UInt
			|| shop->AtkValuesCount < ShopStockFirstValue + (shop->AtkValues[ShopStockCountValue].UInt * ShopStockRowValues))
		{
			return;
		}

		var reader = new ReaderXBMContentsItemShop(shop);
		List<ReaderXBMContentsItemShop.StockEntry> stock;
		try
		{
			stock = reader.StockEntries;
		}
		catch (Exception ex) when (ex is InvalidCastException or ArgumentOutOfRangeException)
		{
			// The window is open before the game has filled its values: ECommons' reader throws, and until A764 that ended
			// the Beastmaster's services for the frame - treasure and route included (five times on 08.11.2026). The next
			// frame reads it filled.
			return;
		}

		var prompt = (AddonSelectYesno*)Svc.GameGui.GetAddonByName("SelectYesno").Address;
		if (_shopWanted is { } wanted)
		{
			if (prompt != null && prompt->IsVisible)
			{
				// The game asks: the player's answer decides. The wait for the row starts once the prompt has closed.
				if (_shopLastBuy is { } last)
				{
					_shopLastBuy = (last.Row, DateTime.UtcNow);
				}

				CrucibleShopStatus = Loc.Say("the game asks - Yes buys on, No stops");

				// A1027: a sale - the game must name the piece RSR sent; another one stops everything, and his No ends it.
				if (_shopLastSell is { } sale)
				{
					_shopLastSell = sale with { At = DateTime.UtcNow };
					var asked = prompt->PromptText != null ? prompt->PromptText->NodeText.ToString() : string.Empty;
					if (!NamesPiece(asked, sale.Name))
					{
						StopShop(Loc.Say($"the game asks about another piece than {sale.Name} - answer No; stopped"),
							$"crucible shop: selling {sale.Name}, but the game asks \"{asked}\" - stopped");
						return;
					}

					CrucibleShopStatus = Loc.Say($"the game asks to sell {sale.Name} - Yes sells on, No stops");
				}
			}
			else if (_sellWanted is { Count: > 0 } || _shopLastSell != null)
			{
				SellNext(shop, reader);
			}
			else
			{
				BuyNext(shop, stock, wanted);
			}
		}

		try
		{
			RecommendPurchases(reader, stock);
		}
		catch (Exception ex) when (ex is InvalidCastException or ArgumentOutOfRangeException)
		{
			// Coins and owned pieces are values of the same window, filled as late as the stock (above).
		}
	}

	// A1251: whether the game's question names this piece and no other - the longest of the sheet's names in it is this one.
	// The client's names lie within one another: a potion's grade I in its grade II, a tonic in its untamed kind.
	private static bool NamesPiece(string asked, string name)
	{
		if (!asked.Contains(name, StringComparison.OrdinalIgnoreCase)
			|| Svc.Data.GetExcelSheet<Lumina.Excel.Sheets.XBMItem>() is not { } sheet)
		{
			return false;
		}

		foreach (var row in sheet)
		{
			var other = row.Unknown2.ToString();
			if (other.Length > name.Length && other.Contains(name, StringComparison.OrdinalIgnoreCase)
				&& asked.Contains(other, StringComparison.OrdinalIgnoreCase))
			{
				return false;
			}
		}

		return true;
	}

	// A1273: what this weighing chose to buy is not sold by it as well (MaySellHere).
	private static void NoteChosen(List<(int Row, ushort Item, int Price)> offers, List<CrucibleShopPick> picks)
	{
		foreach (var pick in picks)
		{
			foreach (var (row, id, _) in offers)
			{
				if (row == pick.Row)
				{
					_boughtHere.Add(id);
				}
			}
		}
	}

	// A1027: ends the purchases and sales asked for, with the window's status and a trace line.
	private static void StopShop(Phrase status, string trace)
	{
		_shopWanted = null;
		_sellWanted = null;
		_shopLastSell = null;
		CrucibleShopStatus = status;
		DefenseTrace.Line(trace);
	}

	/// <summary>
	/// A1027: the next sale of the list - the piece's slot (an item's in the board's inventory, gear's in the shop's list), the
	/// shop's callback, and after the game's question, that it is gone before the next one.
	/// </summary>
	private static unsafe void SellNext(AtkUnitBase* shop, ReaderXBMContentsItemShop reader)
	{
		if (_shopLastSell is { } last)
		{
			if (HeldCount(last.Id, last.Gear, reader) < last.Before)
			{
				_shopLastSell = null;
				_sellWanted?.RemoveAt(0);
				DefenseTrace.Line($"crucible shop: sold {last.Name}");
			}
			else if ((DateTime.UtcNow - last.At).TotalSeconds >= DataCenter.DefaultGCDTotal)
			{
				StopShop(Loc.Say($"{last.Name} was not sold - stopped"), $"crucible shop: {last.Name} not sold after the click - stopped");
			}

			return;
		}

		if (_sellWanted is not { Count: > 0 } wanted)
		{
			return;
		}

		var (id, gear, name) = wanted[0];
		var slot = SlotOf(id, gear, reader);
		if (slot < 0)
		{
			wanted.RemoveAt(0);
			return;
		}

		ReadOnlySpan<int> sent = [gear ? ShopSellGearCallback : ShopSellItemCallback, slot];
		var values = stackalloc AtkValue[sent.Length];
		for (var i = 0; i < sent.Length; i++)
		{
			values[i] = default;
			values[i].Type = AtkValueType.Int;
			values[i].Int = sent[i];
		}

		_shopLastSell = (id, gear, name, HeldCount(id, gear, reader), DateTime.UtcNow);
		shop->FireCallback((uint)sent.Length, values, true);
		CrucibleShopStatus = Loc.Say($"selling {name}...");
		DefenseTrace.Line($"crucible shop: selling {name} (slot {slot} of the {(gear ? "gear" : "items")})");
	}

	// A1027: how many of a piece are held - an item in the board's inventory, gear in the shop's list.
	private static unsafe int HeldCount(ushort id, bool gear, ReaderXBMContentsItemShop reader)
	{
		var count = 0;
		if (gear)
		{
			foreach (var piece in reader.OwnedEntries)
			{
				count += piece.Owned && piece.Id == id ? 1 : 0;
			}

			return count;
		}

		if (CrucibleInventory() is var crucible && crucible != null)
		{
			for (var i = 0; i < crucible->Inventory.Length; i++)
			{
				count += crucible->Inventory[i].ItemId == id ? 1 : 0;
			}
		}

		return count;
	}

	// A1027: the slot to sell a piece from - an item's in the board's inventory, gear's in the shop's list; -1 when not held.
	private static unsafe int SlotOf(ushort id, bool gear, ReaderXBMContentsItemShop reader)
	{
		if (gear)
		{
			var k = 0;
			foreach (var piece in reader.OwnedEntries)
			{
				if (piece.Owned && piece.Id == id)
				{
					return k;
				}

				k++;
			}

			return -1;
		}

		if (CrucibleInventory() is var crucible && crucible != null)
		{
			for (var i = 0; i < crucible->Inventory.Length; i++)
			{
				if (crucible->Inventory[i].ItemId == id)
				{
					return i;
				}
			}
		}

		return -1;
	}

	// The board's director, where the run's items are held; null off a board.
	private static unsafe InstanceContentCrucibleOfTheUnbroken* CrucibleInventory()
	{
		var director = EventFramework.Instance() is var framework && framework != null ? framework->GetInstanceContentDirector() : null;
		return director != null && director->InstanceContentType == InstanceContentType.CrucibleOfTheUnbroken
			? (InstanceContentCrucibleOfTheUnbroken*)director
			: null;
	}

	/// <summary>
	/// Takes the next step of the requested purchases: confirms the last one or stops when it did not go through, drops
	/// rows no longer recommended, stops when something must be sold first, else sends the buy click for one row.
	/// </summary>
	private static unsafe void BuyNext(AtkUnitBase* shop, List<ReaderXBMContentsItemShop.StockEntry> stock, List<int> wanted)
	{
		if (_shopLastBuy is { } last)
		{
			var bought = last.Row < stock.Count && stock[last.Row].Bought;
			if (!bought && (DateTime.UtcNow - last.At).TotalSeconds < DataCenter.DefaultGCDTotal)
			{
				return;
			}

			_shopLastBuy = null;
			if (!bought)
			{
				_shopWanted = null;
				CrucibleShopStatus = Loc.Say($"row {last.Row} was not taken - stopped");
				DefenseTrace.Line($"crucible shop: row {last.Row} not bought after the click - stopped");
				return;
			}

			_ = wanted.Remove(last.Row);
			DefenseTrace.Line($"crucible shop: bought row {last.Row}");

			// A1061: the next row waits for the list weighed with what this purchase holds now - sent in the same frame, it
			// went on the list of the click (13.12.2026: a Beast Potion Kit the list had dropped, bought and sold again).
			return;
		}

		if (wanted.Count == 0)
		{
			_shopWanted = null;
			_sellWanted = null;
			CrucibleShopStatus = Loc.Say("done");
			return;
		}

		var row = wanted[0];
		if (row >= stock.Count || stock[row].Bought || !stock[row].Listed)
		{
			_ = wanted.Remove(row);
			return;
		}

		// A1061: only a row the list still recommends with what the purchases before it hold - one it dropped brings
		// nothing, and the last shop would sell it again.
		// A trade of the click stays: its piece went before the purchases, and the list weighed again with the slot it freed
		// may fill that slot otherwise.
		var listed = _clickTrades.Contains(row);
		foreach (var pick in CrucibleShopRecommendation)
		{
			listed |= pick.Row == row;
		}

		if (!listed)
		{
			_ = wanted.Remove(row);
			DefenseTrace.Line($"crucible shop: row {row} left out - the list, weighed again with the purchases before it, "
				+ "no longer recommends it");
			return;
		}

		// A1011: a trade waits for its sale - bought with no slot free, the game asks what to part with, and on 05.12.2026 the
		// Ring of Sacrifice went for a shield.
		// A trade of the click whose slot is free has had its sale: another one the list names now is for other purchases.
		var trade = _clickTrades.Contains(row);
		var slotFree = CrucibleGearTable.ContainsKey((ushort)stock[row].Item) ? _shopSlotsFree.Gear > 0 : _shopSlotsFree.Items > 0;
		if (trade && !slotFree)
		{
			StopShop(Loc.Say("no slot free for the trade - make room, then Buy again"), $"crucible shop: row {row}, a trade, finds no slot free - stopped");
			return;
		}

		if (!trade && _shopSales.Count > 0)
		{
			_shopWanted = null;
			CrucibleShopStatus = Loc.Say($"sell {string.Join(", ", _shopSales)} in the shop first, then Buy again");
			DefenseTrace.Line($"crucible shop: row {row} waits for the sale of {string.Join(", ", _shopSales)} - stopped");
			return;
		}

		if (!trade && _shopSwaps.Find(swapped => swapped.Row == row) is { Sell: { Length: > 0 } } swap)
		{
			_shopWanted = null;
			CrucibleShopStatus = Loc.Say($"sell {swap.Sell} in the shop first, then Buy again");
			DefenseTrace.Line($"crucible shop: row {row} waits for the sale of {swap.Sell} - stopped");
			return;
		}

		ReadOnlySpan<int> sent = [ShopBuyCallback, row];
		var values = stackalloc AtkValue[sent.Length];
		for (var i = 0; i < sent.Length; i++)
		{
			values[i] = default;
			values[i].Type = AtkValueType.Int;
			values[i].Int = sent[i];
		}

		shop->FireCallback((uint)sent.Length, values, true);
		_shopLastBuy = (row, DateTime.UtcNow);
	}

	/// <summary>
	/// Weighs the open shop when tokens, holdings or loads changed and sets the recommended purchases, sales, feed and
	/// tokens left: second life, a fallen familiar's horn, cover against statuses that kill, then that take control,
	/// then gear and items by HP per token. While the no-spending bonus is kept, only cover against death.
	/// </summary>
	private static unsafe void RecommendPurchases(ReaderXBMContentsItemShop reader, List<ReaderXBMContentsItemShop.StockEntry> stock)
	{
		var budget = CountIn(reader.CoinsString);
		var gear = CrucibleGearTable;

		// What is held: the items in the director's ten slots, the gear the shop lists as owned.
		var heldItems = new List<ushort>();
		var itemSlots = 0;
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

		var gearSlots = 0;
		var listed = new List<ushort>();
		foreach (var piece in reader.OwnedEntries)
		{
			gearSlots++;
			if (piece.Owned && piece.Id <= ushort.MaxValue)
			{
				listed.Add((ushort)piece.Id);
			}
		}

		// A808: the one place that keeps the gear held - with what RSR took from a treasure in this run, should the list not
		// show it yet (A657, A662).
		NoteGearHeld(listed, gearSlots);
		var seen = _gearSeen is { } held ? held.Gear : listed;
		var owned = new List<CrucibleGear>(seen.Count);
		foreach (var id in seen)
		{
			if (gear.TryGetValue(id, out var piece))
			{
				owned.Add(piece);
			}
		}

		_shopSlotsFree = (itemSlots - heldItems.Count, gearSlots - seen.Count);

		// Weighed again only when something it weighs has changed: tokens, purchases, what is held, the board, the fights.
		var board = AgentXBMStageDetailList.Instance() is var stages && stages != null ? stages->ContentId : 0;
		var loads = CrucibleBoard.Loads;
		var stretch = CrucibleBoard.FightsPerStretch;
		var boughtRows = 0;
		_boughtHere.Clear();
		foreach (var entry in stock)
		{
			boughtRows += entry.Bought ? 1 : 0;
			if (entry.Bought && entry.Item is > 0 and <= ushort.MaxValue)
			{
				_boughtHere.Add((ushort)entry.Item);
			}
		}

		var key = (budget, boughtRows, owned.Count, heldItems.Count, board,
			loads is { } measured ? measured.Mean.Damage + measured.Heaviest.Damage + measured.Mean.Healed : 0d, stretch, _feedSlotsSeen,
			FleeStatusStands());
		if (_shopKey == key)
		{
			return;
		}

		_shopKey = key;


		var boughtBefore = _boughtHere.Count;
		var offers = new List<(int Row, ushort Item, int Price)>();
		for (var r = 0; r < stock.Count; r++)
		{
			if (stock[r].Listed && !stock[r].Bought && stock[r].Item is > 0 and <= ushort.MaxValue)
			{
				offers.Add((r, (ushort)stock[r].Item, CountIn(stock[r].PriceString.TextValue)));
			}
		}

		// K15 (A690): while no token has been spent in this run and the player carries the way to the final fight with his HP
		// and the healing he holds, only the cover against a status that kills whatever the HP - buying anything else ends the
		// bonus Geizhals (500) for no danger the loads show.
		var carries = CarriesToFinal(true, out var carried, out var heaviestWay);
		// A1012 (review N2): what the last shop's points weigh against while no token is spent - Geizhals.
		var coinStands = NoSpendBonusStands(boughtRows);
		var coinPoints = CrucibleBoard.BonusPoints(CrucibleBoard.ScoreBonus.CoinClutcher);
		var keepSpending = coinStands && carries;

		// K15 (A829, rule 2): weighed, and the tokens noted for the rate a fight, at every shop - also while Geizhals keeps it.
		var keepTokens = TokensToKeep(budget, carries);

		// A1014 ("Plätze über das Brett", 6): the pieces of no use on the way left - their slots and, where they may go for
		// tokens, their price count for the purchases; sold afterwards is only what those need.
		var tokensHeld = budget;
		var pool = keepSpending ? [] : SalePool(heldItems, owned, board);
		var poolGear = 0;
		foreach (var (id, isGear, price, forTokens) in pool)
		{
			if (isGear && gear.TryGetValue(id, out var piece))
			{
				_ = owned.Remove(piece);
				poolGear++;
			}
			else
			{
				_ = heldItems.Remove(id);
			}

			budget += forTokens ? price : 0;
		}

		var itemsBase = heldItems.Count;
		var gearBase = owned.Count;

		// A1009 ("Plätze über das Brett"): the items of the scale and of steps 5 and 6 go only into the slots the spoils before
		// the final fight leave free.
		var inflow = SpoilsInflow();
		var itemsFree = Math.Max(0, itemSlots - heldItems.Count);
		var itemReserve = Math.Min(itemsFree, (int)MathF.Ceiling(inflow.Items));
		DefenseTrace.Line(inflow.Spoils > 0
			? $"crucible slots: {itemsFree} item slot(s) free, ~{inflow.Items:0.0} item(s) and {inflow.Heal:P0} of your HP in healing "
				+ $"expected from the spoils of {inflow.Spoils} fight(s) before the final fight (over {SpoilsYield()?.Windows ?? 0} spoils "
				+ $"counted) - {itemsFree - itemReserve} slot(s) for items bought; {Math.Max(0, gearSlots - owned.Count)} gear slot(s) "
				+ $"free, ~{inflow.Gear:0.0} piece(s) expected"
			: $"crucible slots: {itemsFree} item slot(s) free - no slot kept for spoils: "
				+ (SpoilsAhead() == null ? "the way is not read" : "no spoils before the final fight"));
		_shopSwaps.Clear();
		_shopTradeDrops.Clear();
		_scaleSales.Clear();
		_scaleTradeRows.Clear();

		// A1023: what a token buys on the scale in this shop - the best offer's value per token -, for the tokens a piece
		// of beast gear earns more ("Territory Tokens Earned").
		_valuePerToken = 0f;
		foreach (var (row, id, value, _) in OfferScale(offers, owned, BoardLoad(owned, board, out _), heldItems, 0f))
		{
			foreach (var (offerRow, _, price) in offers)
			{
				if (offerRow == row && price > 0)
				{
					_valuePerToken = Math.Max(_valuePerToken, value / price);
				}
			}
		}

		// A1011 (P6): the last shop before the final fight weighs gear by its points - while you carry the way without more
		// purchases, after a second life and the cover against a status that kills (steps 1 and 2) and before the scale; else
		// with what safety leaves. While Geizhals stands, only above its points.
		List<CrucibleShopPick> picks;
		int spent;
		if (carries)
		{
			picks = RankOffers(offers, budget, int.MaxValue, owned, gearSlots, heldItems, itemSlots, board, out var coverSpent,
				deathCoverOnly: keepSpending, keep: keepSpending ? 0 : keepTokens, itemReserve: itemReserve, lifeAndCoverOnly: true);
			NoteChosen(offers, picks);
			var rest = Without(offers, picks);
			var points = PointPicks(rest, budget - coverSpent - keepTokens, owned, gearSlots, heldItems, board,
				coinStands && picks.Count == 0 ? coinPoints : 0, poolGear, out var pointSpent);
			spent = coverSpent + pointSpent;
			picks.AddRange(points);
			NoteChosen(offers, points);
			if (!keepSpending || points.Count > 0)
			{
				keepSpending = false;
				picks.AddRange(RankOffers(Without(rest, points), budget - spent, int.MaxValue, owned, gearSlots, heldItems,
					itemSlots, board, out var scaleSpent, keep: keepTokens, itemReserve: itemReserve));
				spent += scaleSpent;
			}
		}
		else
		{
			picks = RankOffers(offers, budget, int.MaxValue, owned, gearSlots, heldItems, itemSlots, board, out spent,
				deathCoverOnly: keepSpending, keep: keepSpending ? 0 : keepTokens, itemReserve: itemReserve);
			NoteChosen(offers, picks);
			if (!keepSpending)
			{
				picks.AddRange(PointPicks(Without(offers, picks), budget - spent - keepTokens, owned, gearSlots, heldItems, board,
					coinStands && picks.Count == 0 ? coinPoints : 0, poolGear, out var lateSpent));
				spent += lateSpent;
			}
		}

		// A1009: with no slot of its kind free, the offer that brings the most over the weakest piece held, per token, as the
		// last pick - the piece goes for tokens first. A1013: paid with what that piece sells for, the gain per token spent net,
		// and again against what is then held, while a trade gains. A1015: as many pieces as the slot and the price ask, the
		// offer bringing more than all of them together.
		// A1015: what the trades did to the slots of each kind - a trade may buy into a slot a piece of the sale pool frees.
		int tradeItems = 0, tradeGear = 0;
		if (!keepSpending)
		{
			_boughtHere.RemoveRange(boughtBefore, _boughtHere.Count - boughtBefore);
			NoteChosen(offers, picks);
			var tradeTaken = new HashSet<int>();
			while (true)
			{
				(int Row, ushort Id, int Price, List<ushort> Drops, string Names, float Lost, float Worth, int Net, Phrase Why)? best = null;
				var bestGain = 0f;
				foreach (var (row, id, price) in offers)
				{
					if (tradeTaken.Contains(row) || picks.Exists(pick => pick.Row == row)
						|| TradeFor(id, price, budget - spent - keepTokens, heldItems, owned, itemSlots, gearSlots, board) is not { } trade)
					{
						continue;
					}

					var net = price - trade.Proceeds;
					var gain = (trade.OfferWorth - trade.Lost) / Math.Max(net, 1);
					if (gain > bestGain)
					{
						bestGain = gain;
						best = (row, id, price, trade.Drops, trade.Names, trade.Lost, trade.OfferWorth, net, trade.Why);
					}
				}

				if (best is not { } chosen)
				{
					break;
				}

				_ = tradeTaken.Add(chosen.Row);
				var paid = chosen.Price - chosen.Net;
				picks.Add(new CrucibleShopPick(chosen.Row, ClientItemName(chosen.Id, EnglishItemName(chosen.Id)), chosen.Price,
					chosen.Drops.Count > 1
						? Loc.Say($"{chosen.Why}; sell {chosen.Names} (+{paid} tokens) first - they bring {chosen.Lost:P0} against {chosen.Worth:P0}")
						: Loc.Say($"{chosen.Why}; sell {chosen.Names} (+{paid} tokens) first - it brings {chosen.Lost:P0} against {chosen.Worth:P0}")));
				spent += chosen.Net;
				_boughtHere.Add(chosen.Id);
				_shopSwaps.Add((chosen.Row, chosen.Names));
				foreach (var drop in chosen.Drops)
				{
					_shopTradeDrops.Add((drop, gear.ContainsKey(drop), ClientItemName(drop, EnglishItemName(drop))));

					if (gear.TryGetValue(drop, out var gone))
					{
						_ = owned.Remove(gone);
						tradeGear--;
					}
					else
					{
						_ = heldItems.Remove(drop);
						tradeItems--;
					}
				}

				if (gear.TryGetValue(chosen.Id, out var piece))
				{
					owned.Add(piece);
					tradeGear++;
				}
				else
				{
					heldItems.Add(chosen.Id);
					tradeItems++;
				}
			}
		}

		// A1014: of the pool, what the picks need - per kind the slots they take beyond those free, then the tokens they cost
		// beyond those held, the best paid first; the rest stays held.
		var sales = new List<CrucibleSellAdvice>(_scaleSales);
		foreach (var sale in _scaleSales)
		{
			tradeGear -= sale.Gear ? 1 : 0;
			tradeItems -= sale.Gear ? 0 : 1;
		}

		var proceeds = 0;
		if (pool.Count > 0)
		{
			int itemPicks = 0, gearPicks = 0, poolItems = pool.Count - poolGear;
			foreach (var pick in picks)
			{
				if (_shopSwaps.Exists(trade => trade.Row == pick.Row))
				{
					continue;
				}

				foreach (var (row, id, _) in offers)
				{
					if (row == pick.Row)
					{
						gearPicks += gear.ContainsKey(id) ? 1 : 0;
						itemPicks += !gear.ContainsKey(id) && CrucibleItems.ContainsKey(id) ? 1 : 0;
					}
				}
			}

			var itemsOver = itemsBase + itemPicks + tradeItems + poolItems - itemSlots;
			var gearOver = gearBase + gearPicks + tradeGear + poolGear - gearSlots;
			var sold = new bool[pool.Count];
			for (var i = 0; i < pool.Count; i++)
			{
				if (pool[i].Gear ? gearOver > 0 : itemsOver > 0)
				{
					Sell(i, Loc.Say("makes room for the purchases"));
					gearOver -= pool[i].Gear ? 1 : 0;
					itemsOver -= pool[i].Gear ? 0 : 1;
				}
			}

			for (var i = 0; i < pool.Count && spent > tokensHeld + proceeds; i++)
			{
				if (!sold[i] && pool[i].ForTokens)
				{
					Sell(i, Loc.Say("pays for the purchases"));
				}
			}

			// A1027, A1061: the last shop - what of no use cannot act in the final fight goes, bought for or not; what can,
			// only for Talerregen.
			foreach (var (i, why) in LastShopSales(pool, sold, tokensHeld + proceeds - spent))
			{
				Sell(i, why);
			}

			for (var i = 0; i < pool.Count; i++)
			{
				if (sold[i])
				{
					continue;
				}

				if (pool[i].Gear && gear.TryGetValue(pool[i].Id, out var kept))
				{
					owned.Add(kept);
				}
				else if (!pool[i].Gear)
				{
					heldItems.Add(pool[i].Id);
				}
			}

			void Sell(int i, Phrase why)
			{
				sold[i] = true;
				proceeds += pool[i].Price;
				sales.Add(new CrucibleSellAdvice(ClientItemName(pool[i].Id, EnglishItemName(pool[i].Id)), pool[i].Price,
					Loc.Say($"{why} - it brings nothing on the way left"), pool[i].Id, pool[i].Gear));
			}
		}
		else if (keepSpending)
		{
			// A1027: Geizhals spends no token on a sale - the last shop sells there too, untouched by the purchases.
			var unsold = SalePool(heldItems, owned, board);
			foreach (var (i, why) in LastShopSales(unsold, new bool[unsold.Count], tokensHeld))
			{
				sales.Add(new CrucibleSellAdvice(ClientItemName(unsold[i].Id, EnglishItemName(unsold[i].Id)), unsold[i].Price, why,
					unsold[i].Id, unsold[i].Gear));
			}
		}

		_shopSales = sales.ConvertAll(static sale => sale.Name);

		// A1009: what the spoils to come need the slot of. A1027: sold by "Sell and buy".
		CrucibleShopSells = keepSpending ? [.. sales] : [.. sales, .. SellAdvice(heldItems, itemSlots, owned, gearSlots, board)];
		foreach (var sell in CrucibleShopSells)
		{
			DefenseTrace.Line($"crucible shop: sell {sell.Name} (+{sell.Tokens} tokens) - {sell.Why}");
		}
		if (keepSpending)
		{
			DefenseTrace.Line($"crucible score: shop kept for the no-spending bonus (Geizhals) - you carry the heaviest way to the "
				+ $"final fight with your HP and healing held ({carried:P0} against {heaviestWay:P0}); only cover against a "
				+ "status that kills is recommended");
		}

		CrucibleShopRecommendation = picks;
		CrucibleShopTokens = (tokensHeld, tokensHeld + proceeds - spent);
		RecommendFeed(offers, tokensHeld + proceeds - spent);
		// A683: what the shop offered beside what RSR picked - on 08.11.2026 nothing against the Doom of board 2 was
		// recommended, and the trace could not tell whether the shop held any.
		var offered = new List<string>(offers.Count);
		foreach (var (_, item, price) in offers)
		{
			offered.Add($"{OfferName(item)} {price}");
		}

		var traced = string.Join(", ", picks.ConvertAll(static pick => pick.Name)) + " | " + string.Join(", ", offered);
		if (traced != _shopTraced)
		{
			_shopTraced = traced;
			DefenseTrace.Line($"crucible shop: {tokensHeld} tokens, weighed against {CrucibleShopBasis} - recommends "
				+ (picks.Count > 0 ? string.Join(", ", picks.ConvertAll(static pick => pick.Name)) + $", {tokensHeld + proceeds - spent} tokens left" : "nothing")
				+ $"; offered: {string.Join(", ", offered)}");

			// A1011: each pick with its reason - the list alone did not say why a piece was bought or what a trade sells.
			foreach (var pick in picks)
			{
				DefenseTrace.Line($"crucible shop: {pick.Name} for {pick.Price} - {pick.Why}");
			}
		}
	}

	// A1011: the offers no pick has taken.
	private static List<(int Row, ushort Item, int Price)> Without(List<(int Row, ushort Item, int Price)> offers,
		List<CrucibleShopPick> picks)
	{
		var left = new List<(int Row, ushort Item, int Price)>(offers.Count);
		foreach (var offer in offers)
		{
			if (!picks.Exists(pick => pick.Row == offer.Row))
			{
				left.Add(offer);
			}
		}

		return left;
	}

	/// <summary>
	/// Returns the offers to take in the order safety asks, within budget, slots and maxPicks; with measured fights
	/// gear and items share one scale, and it may also choose held pieces to sell. owned and heldItems change with
	/// picks and sales; spentAll is what the picks cost less what those sales bring.
	/// </summary>
	private static unsafe List<CrucibleShopPick> RankOffers(List<(int Row, ushort Item, int Price)> offers, int budget, int maxPicks,
		List<CrucibleGear> owned, int gearSlots, List<ushort> heldItems, int itemSlots, uint board, out int spentAll, bool oneScale = false,
		bool deathCoverOnly = false, int keep = 0, int itemReserve = 0, bool lifeAndCoverOnly = false)
	{
		// K15 (A829, rule 2): the tokens kept for "Talerregen" are spent only on the cover against a status that kills
		// whatever the HP (step 2); every other step buys from what is above them.
		var full = budget;
		budget = full - keep;
		var picks = new List<CrucibleShopPick>();
		var gear = CrucibleGearTable;
		var items = CrucibleItems;
		var loads = CrucibleBoard.Loads;
		offers = Unworn(offers, owned);

		var load = BoardLoad(owned, board, out var harms);

		var bought = new HashSet<int>();
		var itemsHeld = heldItems.Count;
		var gearHeld = owned.Count;
		var spent = 0;
		var saleTokens = 0;

		// 1. A second life while none is held.
		var life = false;
		foreach (var piece in owned)
		{
			life |= piece.Life;
		}

		foreach (var id in heldItems)
		{
			life |= items.TryGetValue(id, out var item) && item.Kind == CrucibleItemKind.Reraise;
		}

		foreach (var (row, id, price) in offers)
		{
			if (life || deathCoverOnly)
			{
				break;
			}

			if (gear.TryGetValue(id, out var piece) && piece.Life && !piece.SelfHarm && Take(row, price, true))
			{
				picks.Add(new CrucibleShopPick(row, ClientItemName(id, piece.Name), price, Loc.Say("a second life: revives you by sacrificing your familiar")));
				owned.Add(piece);
				life = true;
			}
			else if (items.TryGetValue(id, out var item) && item.Kind == CrucibleItemKind.Reraise && Take(row, price, false))
			{
				picks.Add(new CrucibleShopPick(row, ClientItemName(id, item.Name), price, Loc.Say($"a second life: {StatusWords("Reraise")}, {item.Value:P0} chance")));
				heldItems.Add(id);
				life = true;
			}
		}

		// A1019: a fallen familiar back, first after a second life - it misses every fight left without the horn.
		// A1235: not one that would stay unused for the item bonus (ReviveGoes).
		if (!deathCoverOnly && ReviveNext() is var fallen && fallen != BeastmasterPet.None)
		{
			var hornHeld = false;
			foreach (var id in heldItems)
			{
				hornHeld |= items.TryGetValue(id, out var item) && item.Kind == CrucibleItemKind.ReviveFamiliar;
			}

			foreach (var (row, id, price) in offers)
			{
				if (!hornHeld && items.TryGetValue(id, out var item) && item.Kind == CrucibleItemKind.ReviveFamiliar
					&& Take(row, price, false))
				{
					picks.Add(new CrucibleShopPick(row, ClientItemName(id, item.Name), price,
						Loc.Say($"revives {PetWords(fallen)}, fallen in this run - it misses every fight left without it")));
					heldItems.Add(id);
					hornHeld = true;
				}
			}
		}

		// 2. Against each status of the board's fights that ends in death: neither HP nor mitigation help against it.
		budget = full;
		CoverStatuses(true);
		budget = Math.Max(spent, full - keep);

		// K15 (A690): the shop kept for the no-spending bonus recommends only that cover.
		if (deathCoverOnly)
		{
			spentAll = spent;
			return picks;
		}

		// 4 (A659: before the HP scale). Against each other status of the board's fights that takes control: what HP and
		// mitigation do not stop; the scale weighs only HP. A1255: Paralysis costs tenths of a second a fight and is bought
		// against by nothing; Poison is weighed on the scale.
		CoverStatuses(false);

		// A1011, A1012 (review M1): the last shop's points come after a second life and the covers of steps 2 and 4.
		if (lifeAndCoverOnly)
		{
			spentAll = spent;
			return picks;
		}

		// A single pick (a treasure, A656): gear and items on one scale - the HP each brings over the rest of the board - once a
		// fight is measured; the order below stays for the shop and before the first measurement.
		if (oneScale)
		{
			_offerScale = [];
		}

		if (oneScale && loads != null)
		{
			var top = -1;
			var scale = OfferScale(offers, owned, load, heldItems, 0f);
			_offerScale = scale;
			for (var i = 0; i < scale.Count && picks.Count < maxPicks; i++)
			{
				if (!bought.Contains(scale[i].Row) && scale[i].Value > 0f && (top < 0 || scale[i].Value > scale[top].Value))
				{
					top = i;
				}
			}

			if (top >= 0)
			{
				var (row, id, _, why) = scale[top];
				foreach (var offer in offers)
				{
					if (offer.Row == row && Take(row, offer.Price, gear.ContainsKey(id)))
					{
						picks.Add(new CrucibleShopPick(row, ClientItemName(id, EnglishItemName(id)), offer.Price, why));
						spentAll = spent;
						return picks;
					}
				}
			}
		}

		// 3, 5, 6 on one scale once a fight is measured (A659): gear, healing and protective items by the HP each brings over
		// the fights to the boss, piece by piece the most per token, from every start; of all choices the most, at a tie the
		// cheaper.
		if (!oneScale && loads != null)
		{
			ChooseOnScale();
			spentAll = spent - saleTokens;
			return picks;
		}

		// 3. Protective and healing gear: the choice that leaves the most HP after a stretch of fights ending with the
		// heaviest, then the most effective HP - every offer once first, then piece by piece the most gain per token; of all
		// these the best, at a tie the cheaper.
		var protective = new List<(int Row, CrucibleGear Piece, int Price, ushort Id)>();
		foreach (var (row, id, price) in offers)
		{
			if (!bought.Contains(row) && gear.TryGetValue(id, out var piece) && !piece.SelfHarm)
			{
				protective.Add((row, piece, price, id));
			}
		}

		var bestChoice = new List<int>();
		var best = ShopValue(owned, load);
		var bestCost = 0;
		for (var seed = 0; seed < protective.Count; seed++)
		{
			var (choice, value, cost) = ChooseFrom(seed);
			if (choice.Count > 0 && (Better(value, best) || (value == best && cost < bestCost)))
			{
				bestChoice = choice;
				best = value;
				bestCost = cost;
			}
		}

		var movement = 1f;
		foreach (var piece in owned)
		{
			movement *= 1f + piece.Movement;
		}

		foreach (var index in bestChoice)
		{
			movement *= 1f + protective[index].Piece.Movement;
		}

		foreach (var index in bestChoice)
		{
			var (row, piece, price, pieceId) = protective[index];
			var before = ShopValue(owned, load);
			_ = Take(row, price, true);
			owned.Add(piece);
			var after = ShopValue(owned, load);
			picks.Add(new CrucibleShopPick(row, ClientItemName(pieceId, piece.Name), price,
				(after.Left > before.Left
					? Loc.Say($"{after.Left - before.Left:+0%;-0%} of your HP left after a stretch of {load.Stretch:0.#} fights")
					: Loc.Say($"+{(after.Effective / before.Effective) - 1f:P0} effective HP against your heaviest fight"))
				+ GearPrice(piece, movement)));
		}

		// 5. Healing items, the strongest first - a soul serum among them while you carry a crimson ribbon (A668).
		foreach (var (row, id, price) in ByValue(offers, o => items.TryGetValue(o.Item, out var item)
			&& HealShareOf(item, owned) is var share && share > 0f ? share + 1f : 0f))
		{
			var item = items[id];
			if (Take(row, price, false, true))
			{
				picks.Add(new CrucibleShopPick(row, ClientItemName(id, item.Name), price,
					(item.Kind == CrucibleItemKind.Heal && item.Allies
						? Loc.Say($"heals {HealShareOf(item, owned):P0} to you and allies")
						: Loc.Say($"heals {HealShareOf(item, owned):P0}"))
					+ (item.HealCarrying.Length > 0 ? Loc.Say($" while you carry a {ItemWords(item.HealCarrying)}") : Phrase.None)));
			}
		}

		// 6. Protective items by their share.
		foreach (var (row, id, price) in ByValue(offers, o => items.TryGetValue(o.Item, out var item)
			&& (item.Kind is CrucibleItemKind.Mitigate or CrucibleItemKind.NullifyPhysical
				|| (item.Kind == CrucibleItemKind.ReflectMagic && CrucibleBoard.ReflectRate > 0f)) ? item.Value + 1f : 0f))
		{
			var item = items[id];
			if (Take(row, price, false, true))
			{
				picks.Add(new CrucibleShopPick(row, ClientItemName(id, item.Name), price, item.Kind switch
				{
					CrucibleItemKind.Mitigate => Loc.Say($"{item.Value:P0} less damage taken"),
					CrucibleItemKind.NullifyPhysical => Loc.Say("nullifies physical attacks"),
					_ => Loc.Say("reflects magic attacks"),
				}));
			}
		}

		spentAll = spent;
		return picks;

		// Steps 2 and 4: a resistance or a serum against each status of the board's fights - those ending in death, or the
		// others - that nothing held covers.
		void CoverStatuses(bool death)
		{
			foreach (var ailment in harms)
			{
				var name = StatusName(ailment);
				if (StatusHelper.EndsInDeath((StatusID)ailment) != death || name.Length == 0 || Covered(name))
				{
					continue;
				}

				foreach (var (row, id, price) in offers)
				{
					if (gear.TryGetValue(id, out var piece) && !piece.SelfHarm && GearResistsAilment(piece, name) && Take(row, price, true))
					{
						owned.Add(piece);
						picks.Add(new CrucibleShopPick(row, ClientItemName(id, piece.Name), price, Loc.Say($"immune to {StatusWords(name)}, which this board inflicts")));
						break;
					}

					if (items.TryGetValue(id, out var item) && item.Kind == CrucibleItemKind.ResistAilment && item.Status.Length > 0
						&& name.Contains(item.Status, StringComparison.OrdinalIgnoreCase) && Take(row, price, false))
					{
						heldItems.Add(id);
						picks.Add(new CrucibleShopPick(row, ClientItemName(id, item.Name), price, Loc.Say($"against {StatusWords(name)}, which this board inflicts")));
						break;
					}
				}
			}
		}

		// A659: the choice on the scale - from every start (-1: none set first), piece by piece the offer with the most HP
		// per token, the scale weighed anew on what is chosen; then taken, each with the reason it had when chosen.
		void ChooseOnScale()
		{
			var bestPicks = new List<(int Row, ushort Item, int Price, float Value, Phrase Why)>();
			var bestSales = new List<(ushort Id, bool Gear, int Pays, float Worth)>();
			var bestValue = 0f;
			var bestCost = 0;
			for (var seed = -1; seed < offers.Count; seed++)
			{
				var (chosen, value, cost) = ScaleFrom(seed);
				if (chosen.Count > 0 && (value > bestValue || (value == bestValue && cost < bestCost)))
				{
					bestPicks = chosen;
					bestValue = value;
					bestCost = cost;
				}
			}

			// A1253: the choice piece by piece misses the best set where a strong offer and a sale must go together. From it on,
			// every set of purchases and sales that can still bring more is weighed.
			var weighed = 0;
			var candidates = SaleCandidates(owned, heldItems, harms);
			// Purchases and kept items never fill more slots than the spoils leave free, or were taken before.
			var itemLimit = Math.Max(itemSlots - itemReserve, itemsHeld);
			var most = MostWithout(candidates);
			SearchSales(0, new List<CrucibleGear>(owned), new List<ushort>(heldItems), budget - spent, gearSlots - gearHeld,
				itemLimit - itemsHeld, 0f, []);
			if (weighed >= ShopSearchLimit)
			{
				DefenseTrace.Line($"crucible shop: the search over purchases and sales ended after {weighed} weighings - the best found so far stands");
			}

			foreach (var sale in bestSales)
			{
				if (sale.Gear && gear.TryGetValue(sale.Id, out var soldPiece))
				{
					_ = owned.Remove(soldPiece);
					gearHeld--;
				}
				else
				{
					_ = heldItems.Remove(sale.Id);
					itemsHeld--;
				}

				budget += sale.Pays;
				saleTokens += SellPriceOf(sale.Id);
				_scaleSales.Add(new CrucibleSellAdvice(ClientItemName(sale.Id, EnglishItemName(sale.Id)), SellPriceOf(sale.Id),
					Loc.Say($"with it the shop brings {bestValue:P0} more in all - it brings {sale.Worth:P0} itself"), sale.Id, sale.Gear));
			}

			itemReserve = itemSlots - itemLimit;

			// What each offer brings at most: against what is left without any piece that may be sold.
			List<(float Value, int Price)> MostWithout(List<(ushort Id, bool Gear, int Pays)> without)
			{
				var set = new List<CrucibleGear>(owned);
				var held = new List<ushort>(heldItems);
				foreach (var (id, isGear, _) in without)
				{
					_ = isGear && gear.TryGetValue(id, out var piece) ? set.Remove(piece) : held.Remove(id);
				}

				var open = offers.FindAll(offer => !bought.Contains(offer.Row)
					&& (gear.TryGetValue(offer.Item, out var piece) ? !piece.SelfHarm : items.ContainsKey(offer.Item)));
				return ByRate(OfferScale(open, set, load, held, 0f), open);
			}

			List<(float Value, int Price)> ByRate(List<(int Row, ushort Item, float Value, Phrase Why)> scale,
				List<(int Row, ushort Item, int Price)> open)
			{
				var rates = new List<(float Value, int Price)>();
				foreach (var (row, _, value, _) in scale)
				{
					if (value > 0f)
					{
						rates.Add((value, Math.Max(1, open.Find(offer => offer.Row == row).Price)));
					}
				}

				rates.Sort(static (a, b) => (b.Value / b.Price).CompareTo(a.Value / a.Price));
				return rates;
			}

			// The sales one after the other, those already decided before `from`: each with the purchases it allows, as long as
			// the tokens of all left could still bring more than the best choice.
			void SearchSales(int from, List<CrucibleGear> set, List<ushort> held, int tokens, int gearLeft, int itemsLeft, float lost,
				List<(ushort Id, bool Gear, int Pays, float Worth)> sold)
			{
				SearchPurchases(set, held, 0f, tokens, gearLeft, itemsLeft, 0f, 0, [], [], lost, sold);
				for (var i = from; i < candidates.Count && weighed < ShopSearchLimit; i++)
				{
					var payable = tokens;
					for (var k = i; k < candidates.Count; k++)
					{
						payable += candidates[k].Pays;
					}

					if (AtMost(most, 0, payable) - lost <= bestValue)
					{
						return;
					}

					var (id, isGear, pays) = candidates[i];
					var worth = HeldWorth(id, held, set, load);
					weighed++;
					if (AtMost(most, 0, payable) - lost - worth <= bestValue)
					{
						continue;
					}

					var restSet = new List<CrucibleGear>(set);
					var restHeld = new List<ushort>(held);
					_ = isGear && gear.TryGetValue(id, out var piece) ? restSet.Remove(piece) : restHeld.Remove(id);
					SearchSales(i + 1, restSet, restHeld, tokens + pays, gearLeft + (isGear ? 1 : 0), itemsLeft + (isGear ? 0 : 1),
						lost + worth, [.. sold, (id, isGear, pays, worth)]);
				}
			}

			void SearchPurchases(List<CrucibleGear> set, List<ushort> held, float healed, int tokens, int gearLeft, int itemsLeft,
				float total, int cost, List<(int Row, ushort Item, int Price, float Value, Phrase Why)> chosen, HashSet<int> passed,
				float lost, List<(ushort Id, bool Gear, int Pays, float Worth)> sold)
			{
				if (chosen.Count > 0 && total - lost > bestValue)
				{
					bestValue = total - lost;
					bestCost = cost;
					bestPicks = chosen;
					bestSales = sold;
				}

				if (weighed >= ShopSearchLimit)
				{
					return;
				}

				var open = new List<(int Row, ushort Item, int Price)>();
				foreach (var offer in offers)
				{
					if (!bought.Contains(offer.Row) && !passed.Contains(offer.Row) && offer.Price <= tokens
						&& (gear.TryGetValue(offer.Item, out var piece) ? !piece.SelfHarm && gearLeft > 0
							: items.ContainsKey(offer.Item) && itemsLeft > 0))
					{
						open.Add(offer);
					}
				}

				if (open.Count == 0)
				{
					return;
				}

				weighed++;
				var scale = OfferScale(open, set, load, held, healed);
				scale.RemoveAll(static offer => offer.Value <= 0f);
				scale.Sort((a, b) => (b.Value / Math.Max(1, PriceOf(b.Row))).CompareTo(a.Value / Math.Max(1, PriceOf(a.Row))));
				var rates = ByRate(scale, open);
				var out1 = new HashSet<int>(passed);
				for (var i = 0; i < scale.Count; i++)
				{
					if (total - lost + AtMost(rates, i, tokens) <= bestValue)
					{
						return;
					}

					var (row, id, value, why) = scale[i];
					var price = PriceOf(row);
					_ = out1.Add(row);
					var isGear = gear.TryGetValue(id, out var piece);
					// An Auto-potion's healing counts against what is still needed; a healing item counts there as held.
					var restores = !isGear && items.TryGetValue(id, out var item) && item.Kind == CrucibleItemKind.AutoPotion
						&& HealShareOf(item, set) <= 0f ? value : 0f;
					SearchPurchases(isGear ? [.. set, piece] : set, isGear ? held : [.. held, id], healed + restores, tokens - price,
						gearLeft - (isGear ? 1 : 0), itemsLeft - (isGear ? 0 : 1), total + value, cost + price,
						[.. chosen, (row, id, price, value, why)], [.. out1], lost, sold);
				}
			}

			int PriceOf(int row)
			{
				return offers.Find(offer => offer.Row == row).Price;
			}

			// What the tokens bring at most from the offer `from` on, the last one in part.
			static float AtMost(List<(float Value, int Price)> rates, int from, int tokens)
			{
				var sum = 0f;
				for (var i = from; i < rates.Count && tokens > 0; i++)
				{
					sum += rates[i].Value * Math.Min(1f, tokens / (float)rates[i].Price);
					tokens -= rates[i].Price;
				}

				return sum;
			}

			foreach (var (row, id, price, _, why) in bestPicks)
			{
				var isGear = gear.TryGetValue(id, out var piece);
				if (Take(row, price, isGear, true))
				{
					if (isGear)
					{
						owned.Add(piece);
					}
					else
					{
						heldItems.Add(id);
					}

					if (bestSales.Count > 0)
					{
						_scaleTradeRows.Add(row);
					}

					picks.Add(new CrucibleShopPick(row, ClientItemName(id, EnglishItemName(id)), price,
						isGear ? why + GearPrice(piece) : why));
				}
			}
		}

		(List<(int Row, ushort Item, int Price, float Value, Phrase Why)> Chosen, float Value, int Cost) ScaleFrom(int seed)
		{
			var chosen = new List<(int Row, ushort Item, int Price, float Value, Phrase Why)>();
			var set = new List<CrucibleGear>(owned);
			var held = new List<ushort>(heldItems);
			var tokens = budget - spent;
			var gearLeft = gearSlots - gearHeld;
			// A1009: the items of the scale go only into the slots the spoils before the final fight leave free.
			var itemsLeft = itemSlots - itemReserve - itemsHeld;
			var picksLeft = maxPicks - bought.Count;
			float total = 0f, healed = 0f;
			var cost = 0;
			var first = true;
			while (picksLeft > 0)
			{
				var open = new List<(int Row, ushort Item, int Price)>();
				foreach (var offer in offers)
				{
					// A668: every item, the scale weighs what it brings - a serum heals once a crimson ribbon is chosen, a buff
					// counts what it adds to an item held.
					if (!bought.Contains(offer.Row) && !chosen.Exists(c => c.Row == offer.Row) && offer.Price <= tokens
						&& (gear.TryGetValue(offer.Item, out var piece) ? !piece.SelfHarm && gearLeft > 0
							: items.ContainsKey(offer.Item) && itemsLeft > 0))
					{
						open.Add(offer);
					}
				}

				var scale = OfferScale(open, set, load, held, healed);
				var next = -1;
				var bestPerToken = 0f;
				for (var i = 0; i < scale.Count; i++)
				{
					if (scale[i].Value <= 0f)
					{
						continue;
					}

					var price = 0;
					foreach (var offer in open)
					{
						if (offer.Row == scale[i].Row)
						{
							price = offer.Price;
						}
					}

					var perToken = scale[i].Value / Math.Max(price, 1);
					if (first && seed >= 0 ? scale[i].Row == offers[seed].Row : perToken > bestPerToken)
					{
						next = i;
						bestPerToken = perToken;
					}
				}

				first = false;
				if (next < 0)
				{
					break;
				}

				var (row, id, value, why) = scale[next];
				var cost1 = 0;
				foreach (var offer in open)
				{
					if (offer.Row == row)
					{
						cost1 = offer.Price;
					}
				}

				chosen.Add((row, id, cost1, value, why));
				total += value;
				cost += cost1;
				tokens -= cost1;
				picksLeft--;
				if (gear.TryGetValue(id, out var taken))
				{
					set.Add(taken);
					gearLeft--;
				}
				else
				{
					held.Add(id);
					itemsLeft--;
					// A670: what an Auto-potion restores counts against the healing still needed, as a potion's does. A healing
					// item is in `held` already and counts there (A805 review: it was taken off twice).
					if (items.TryGetValue(id, out var item) && HealShareOf(item, set) <= 0f && item.Kind == CrucibleItemKind.AutoPotion)
					{
						healed += value;
					}
				}
			}

			return (chosen, total, cost);
		}

		// One choice of protective gear, starting with offer <paramref name="seed"/>: its pieces, value and cost.
		(List<int> Choice, (float Left, float Effective) Value, int Cost) ChooseFrom(int seed)
		{
			var tokensLeft = budget - spent;
			var slotsLeft = Math.Min(gearSlots - gearHeld, maxPicks - bought.Count);
			var start = ShopValue(owned, load);
			var first = protective[seed];
			if (first.Price > tokensLeft || slotsLeft <= 0 || !Better(ShopValue([.. owned, first.Piece], load), start))
			{
				return ([], start, 0);
			}

			var choice = new List<int>();
			var set = new List<CrucibleGear>(owned);
			var cost = 0;
			var value = start;
			var next = seed;
			while (next >= 0)
			{
				set.Add(protective[next].Piece);
				choice.Add(next);
				cost += protective[next].Price;
				value = ShopValue(set, load);

				// The next piece: the most HP left per token while any piece adds to it, else the most effective HP per token.
				next = -1;
				var bestLeft = 0f;
				var bestEffective = 0f;
				for (var i = 0; i < protective.Count; i++)
				{
					if (choice.Contains(i) || protective[i].Price > tokensLeft - cost || choice.Count >= slotsLeft)
					{
						continue;
					}

					set.Add(protective[i].Piece);
					var with = ShopValue(set, load);
					set.RemoveAt(set.Count - 1);
					var price = Math.Max(protective[i].Price, 1);
					var left = (with.Left - value.Left) / price;
					var effective = ((with.Effective / value.Effective) - 1f) / price;
					if (left > bestLeft || (bestLeft <= 0f && left <= 0f && with.Left >= value.Left && effective > bestEffective))
					{
						next = i;
						bestLeft = Math.Max(left, bestLeft);
						bestEffective = left > 0f ? bestEffective : effective;
					}
				}
			}

			return (choice, value, cost);
		}

		// A1009: a pick of the scale or of steps 5 and 6 (<paramref name="spare"/>) takes an item slot only beyond those the
		// spoils before the final fight will fill.
		bool Take(int row, int price, bool isGear, bool spare = false)
		{
			if (bought.Contains(row) || bought.Count >= maxPicks || price > budget - spent
				|| (isGear ? gearHeld >= gearSlots : itemsHeld >= itemSlots - (spare ? itemReserve : 0)))
			{
				return false;
			}

			_ = bought.Add(row);
			spent += price;
			if (isGear)
			{
				gearHeld++;
			}
			else
			{
				itemsHeld++;
			}

			return true;
		}

		bool Covered(string ailment)
		{
			foreach (var piece in owned)
			{
				if (GearResistsAilment(piece, ailment))
				{
					return true;
				}
			}

			foreach (var id in heldItems)
			{
				if (items.TryGetValue(id, out var item) && item.Kind == CrucibleItemKind.ResistAilment && item.Status.Length > 0
					&& ailment.Contains(item.Status, StringComparison.OrdinalIgnoreCase))
				{
					return true;
				}
			}

			return false;
		}

		List<(int Row, ushort Item, int Price)> ByValue(List<(int Row, ushort Item, int Price)> all,
			Func<(int Row, ushort Item, int Price), float> value)
		{
			var chosen = new List<(int Row, ushort Item, int Price)>();
			foreach (var offer in all)
			{
				if (!bought.Contains(offer.Row) && value(offer) > 0f)
				{
					chosen.Add(offer);
				}
			}

			chosen.Sort((a, b) => value(b).CompareTo(value(a)) is var byValue && byValue != 0 ? byValue : a.Price.CompareTo(b.Price));
			return chosen;
		}
	}

	// Step 3 compares two values: more HP left after the stretch, at a tie more effective HP.
	private static bool Better((float Left, float Effective) value, (float Left, float Effective) than)
	{
		return value.Left > than.Left || (value.Left == than.Left && value.Effective > than.Effective);
	}

	/// <summary>
	/// True when the gear piece makes immune to the ailment; the names match when either contains the other, case
	/// ignored.
	/// </summary>
	private static bool GearResistsAilment(CrucibleGear piece, string ailment)
	{
		foreach (var resisted in piece.Resists)
		{
			if (ailment.Contains(resisted, StringComparison.OrdinalIgnoreCase)
				|| resisted.Contains(ailment, StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
		}

		return false;
	}

	// What step 3 weighs the gear against, in shares of the player's maximum HP without gear: the damage of a mean and of the
	// heaviest fight by how it meets his defences, his own healing a fight, and the fights between two campsites.
	private readonly record struct ShopLoad(float Physical, float Magic, float Other, float HeavyPhysical, float HeavyMagic,
		float HeavyOther, float Healed, float Stretch);

	/// <summary>
	/// Returns the load the gear is weighed against: the measured fights taken back to no gear, or before the first a
	/// full HP bar split by the enemies' sheet strength against intelligence (every Crucible fight while the board is
	/// unknown). harms: the statuses that take control or kill in fights still reachable, else all of the board's.
	/// </summary>
	private static ShopLoad BoardLoad(List<CrucibleGear> owned, uint board, out HashSet<uint> harms)
	{
		var fights = board != 0 ? CrucibleBoard.FightsOfBoard(board) : [];
		if (fights.Count == 0)
		{
			fights = CrucibleBoard.AllFights();
		}

		var ahead = CrucibleRoute.BattlesAhead();
		float strength = 0f, intelligence = 0f;
		harms = [];
		foreach (var fight in fights)
		{
			foreach (var enemy in CrucibleBoard.EnemiesOf(fight))
			{
				strength += enemy.Strength;
				intelligence += enemy.Intelligence;
			}

			if (ahead is not { Count: > 0 } || ahead.Contains(fight))
			{
				harms.UnionWith(CrucibleBoard.DangersOf(fight));
			}
		}

		return LoadOf(owned, CrucibleBoard.Loads, strength, intelligence, CrucibleBoard.FightsPerStretch, board != 0);
	}

	/// <summary>
	/// Returns the measured fights taken back to the player without his gear and sets the shop's basis text; before the
	/// first measurement, or without a player, a fight counts as a full HP bar split by the board's enemies' strength
	/// against intelligence, and without a measured stretch one fight.
	/// </summary>
	private static ShopLoad LoadOf(List<CrucibleGear> owned, (CrucibleBoard.FightLoad Mean, CrucibleBoard.FightLoad Heaviest, bool HereOnly)? loads,
		float strength, float intelligence, float stretch, bool boardKnown)
	{
		var fights = Math.Max(stretch, 1f);
		var stretchText = stretch > 0f ? Loc.Say($"{stretch:0.#} fights between campsites") : Loc.Say("no stretch between campsites measured yet, one fight counts");
		var player = Player;
		if (loads is not { } measured || player == null || player.MaxHp == 0)
		{
			var all = strength + intelligence;
			var physical = all > 0f ? strength / all : 0f;
			var magic = all > 0f ? intelligence / all : 0f;
			var other = all > 0f ? 0f : 1f;
			CrucibleShopBasis = boardKnown
				? Loc.Say($"no fight measured yet - a fight counted as a full HP bar, {physical:P0} physical by this board's enemies' strength; {stretchText}")
				: Loc.Say($"no fight measured yet - a fight counted as a full HP bar, {physical:P0} physical by all Crucible enemies' strength; {stretchText}");
			return new ShopLoad(physical, magic, other, physical, magic, other, 0f, fights);
		}

		// A1221: the loads hold the hits the gear nullified; taken back without what it nullifies, or they would go twice.
		var fold = Fold(owned, true);
		var (hp, taken, physicalHeld, magicHeld, recovery) = (fold.Hp, fold.ScaleTaken, fold.Physical, fold.Magic, fold.Recovery);

		var maxHp = (float)player.MaxHp;
		var bare = maxHp / hp;
		var (mean, heaviest, hereOnly) = measured;
		CrucibleShopBasis = Loc.Say($"{(hereOnly ? Loc.Say("the fights here") : Loc.Say("the fights on every board since RSR loaded"))}: a fight cost you "
			+ $"{mean.Damage / maxHp:P0} of your HP, the heaviest {heaviest.Damage / maxHp:P0}, you healed yourself "
			+ $"{mean.Healed / maxHp:P0} a fight; {stretchText}");
		return new ShopLoad(Share(mean.Physical, physicalHeld), Share(mean.Magic, magicHeld), Share(mean.Other, 1f),
			Share(heaviest.Physical, physicalHeld), Share(heaviest.Magic, magicHeld), Share(heaviest.Other, 1f),
			(float)(mean.Healed / (1f + recovery) / bare), fights);

		float Share(double amount, float held)
		{
			return (float)(amount / Math.Max(held * taken, float.Epsilon) / bare);
		}
	}

	/// <summary>
	/// Weighs every offer on one scale, the share of your HP it brings over the rest of the board: gear by damage
	/// prevented in the fights left, its healing and other yield; healing, of gear and items alike, at most what can
	/// still be needed, one demand counted once per piece; a protective item by its share of the heaviest fight. What
	/// is not measured is named; harmful gear counts 0.
	/// </summary>
	private static List<(int Row, ushort Item, float Value, Phrase Why)> OfferScale(List<(int Row, ushort Item, int Price)> offers,
		List<CrucibleGear> owned, ShopLoad load, List<ushort> heldItems, float healedChosen)
	{
		var result = new List<(int, ushort, float, Phrase)>();
		var gear = CrucibleGearTable;
		var items = CrucibleItems;
		var (normal, heavy) = CrucibleRoute.FightsAhead() ?? (1, 1);
		var fights = normal + heavy;
		var held = HealingHeldShare();
		var now = RawLoad(owned, load);

		// A659, A661: what a healing item can still heal - the fights on the heaviest way to the boss, each with the heaviest
		// damage it ever dealt you (one never measured as heavy as your heaviest here), and what you miss now, less the
		// healing you hold and the choice has taken already.
		var holding = 0f;
		foreach (var id in heldItems)
		{
			if (items.TryGetValue(id, out var heal))
			{
				holding += HealShareOf(heal, owned);
			}
		}

		// A1214: an elite or final fight never measured as a full bar - the final fight of board 1 cost about twice the
		// heaviest fight before it.
		var ahead = CrucibleRoute.WorstAhead(false, battle => LoadNow(battle) ?? (CrucibleRoute.IsHeavyBattle(battle) ? 1f : now.Heavy))
			?? (fights * now.Heavy);

		// A671: the enemy fights on the shortest way - the ones a flight spares -, heaviest first, and the smoke bombs held,
		// which the way window spends on the heaviest of them.
		var enemyLoads = new List<float>();
		if (CrucibleRoute.EnemyBattlesAhead() is { } enemies)
		{
			foreach (var battle in enemies)
			{
				enemyLoads.Add(LoadNow(battle) ?? now.Mean);
			}
		}

		enemyLoads.Sort(static (a, b) => b.CompareTo(a));
		var bombsHeld = 0;
		foreach (var id in heldItems)
		{
			if (items.TryGetValue(id, out var bomb) && bomb.Kind == CrucibleItemKind.Escape)
			{
				bombsHeld++;
			}
		}

		var unspared = 0f;
		for (var i = bombsHeld; i < enemyLoads.Count; i++)
		{
			unspared += enemyLoads[i];
		}
		var worst = ahead + (1f - (Player is { MaxHp: > 0u } player ? player.GetHealthRatio() : 1f));
		// A1009: less the healing the spoils bring before the final fight.
		var healable = Math.Max(0f, worst - (holding * (1f + now.Recovery)) - healedChosen - SpoilsInflow().Heal);

		// A796 (an item is used to good effect or not recommended for purchase): K8 takes healing,
		// protection and smoke bombs only below the potion line while an item bonus stands, so they are worth only the part
		// of the way's demand that would take you below it - what you have above the line comes off first. A804, seventh review: K8's and the route's own tests, not a model of them. K8 holds healing and protection back
		// exactly while KeepsNoItemBonus; without that it protects against every announced hit and drinks every heal in the
		// final fight that does not overheal (A664) - up to the way's whole demand.
		var belowLine = Math.Max(0f, healable - (1f - Service.Config.UseHpPotionsPercent));
		var k8Holds = Player is { } self && KeepsNoItemBonus(self);
		var guardLine = k8Holds ? belowLine : float.MaxValue;
		var healLine = k8Holds ? belowLine : healable;
		// Smoke bombs: the route flees only where the way with the fight is not safe (eighth review, A804) - the net demand (A709, CarriesToFinal without the potion line) beyond your HP, the
		// healing held and chosen, and the fights the bombs held already spare; with a fight on the way unmeasured, by the
		// raw demand the route falls back on.
		_ = CarriesToFinal(true, out var heldShare, out var wayLoad);
		var spared = 0f;
		for (var i = 0; i < bombsHeld && i < enemyLoads.Count; i++)
		{
			spared += enemyLoads[i];
		}

		// The healing chosen in this shop beside what the inventory holds (HealingHeldShare reads only the inventory).
		var chosenHealing = Math.Max(0f, holding - held) + healedChosen;
		// With a fight on the way unmeasured the route weighs it by its learned load, else the mean of an enemy fight or
		// the heaviest (A805 review); the shop's raw demand takes the heaviest - a bomb counts at most a little too much.
		var spareLine = wayLoad is { } wayNeed
			? Math.Max(0f, wayNeed - Service.Config.UseHpPotionsPercent - heldShare - chosenHealing - spared)
			: Math.Max(0f, healable - 1f - spared);
	
		foreach (var (row, id, _) in offers)
		{
			if (gear.TryGetValue(id, out var piece))
			{
				if (piece.SelfHarm)
				{
					result.Add((row, id, 0f, Loc.Say("harms you: never taken")));
					continue;
				}

				List<CrucibleGear> withPiece = [.. owned, piece];
				var with = RawLoad(withPiece, load);
				var prevented = Math.Max(0f, (normal * (now.Mean - with.Mean)) + (heavy * (now.Heavy - with.Heavy)));
				var curing = piece.Curing > 0f
					? (normal * Math.Min(piece.Curing, with.Mean)) + (heavy * Math.Min(piece.Curing, with.Heavy))
					: 0f;

				// A1759: what you can still heal is one demand - the damage the piece prevents and what it heals after the fights
				// come off first, then each further heal counts only up to what the ones before it left.
				var need = Math.Max(0f, healable - prevented - curing);
				var healing = Math.Min(piece.Recovery * held, need);
				need -= healing;

				// A668: what the piece lets the items held do - heal (a soul serum with a crimson ribbon), up to what you can
				// still heal, or stand longer (a tannin with an ice shield), on the heaviest fight with the piece.
				var enabled = 0f;
				var extended = 0f;
				var longerNames = new List<Phrase>();
				foreach (var heldId in heldItems)
				{
					if (!items.TryGetValue(heldId, out var heldItem))
					{
						continue;
					}

					if (HealShareOf(heldItem, owned) <= 0f)
					{
						enabled += HealShareOf(heldItem, withPiece);
					}

					if (string.Equals(piece.Name, heldItem.LongerWith, StringComparison.OrdinalIgnoreCase))
					{
						var withLoad = (with.Heavy, with.HeavyPhysical, with.HeavyMagic);
						var gain = HeldValue(heldItem, withPiece, heldItems, withLoad, with.Recovery)
							- HeldValue(heldItem, owned, heldItems, withLoad, with.Recovery);
						if (gain > 0f)
						{
							extended += gain;
							longerNames.Add(Loc.Say($"{ClientItemName(heldId, heldItem.Name)} {heldItem.LongerDuration:0} s instead of {heldItem.Duration:0} s"));
						}
					}
				}

				var healingEnabled = Math.Min(enabled * (1f + with.Recovery), need);

				// A669: an item at each rest (Chemist's Satchel) - the least it can be, at each campsite on every way to the
				// final fight, up to what you can still heal besides.
				var restHealing = 0f;
				var rests = 0;
				if (piece.RestItem.Length > 0 && CrucibleRoute.CampsitesAhead() is { } campsites && campsites > 0)
				{
					rests = campsites;
					restHealing = Math.Min(campsites * LeastHealOf(piece.RestItem) * (1f + with.Recovery),
						need - healingEnabled);
				}

				// A671: an offered escape the way window tells you to take spares that fight - its chance on every enemy fight on
				// the way no smoke bomb covers.
				var escaped = piece.EscapeChance * unspared;

				var parts = new List<Phrase>();
				if (escaped > 0f)
				{
					parts.Add(Loc.Say($"offers escape from {piece.EscapeChance:P0} of the enemy spaces: ~{escaped:P0} of your HP spared on the way"));
				}

				if (prevented > 0f)
				{
					parts.Add(Loc.Say($"prevents ~{prevented:P0} of your HP in the {fights} fights left"));
				}

				if (healing > 0f)
				{
					parts.Add(Loc.Say($"+{piece.Recovery:P0} on the {held:P0} of your healing items: ~{healing:P0}"));
				}

				if (curing > 0f)
				{
					parts.Add(Loc.Say($"recovers ~{curing:P0} after the fights left"));
				}

				if (healingEnabled > 0f)
				{
					parts.Add(Loc.Say($"lets items you hold heal: ~{healingEnabled:P0}"));
				}

				if (extended > 0f)
				{
					parts.Add(Loc.Say($"{Phrase.Join(", ", longerNames)}: ~{extended:P0}"));
				}

				if (restHealing > 0f)
				{
					parts.Add(Loc.Say($"a {ItemWords(piece.RestItem)} at each of the {rests} campsite(s) on every way, the weakest counted: ~{restHealing:P0}"));
				}

				// A1023 (stage 3): the yield - the tokens more fights earn before the last shop at what a token bought in the
				// last weighing.
				var perFight = _tokenIncome.TryGetValue(CrucibleBoard.CurrentBoard, out var income) ? income : 0f;
				var moreTokens = piece.TokenRate * perFight * (SpoilsAhead() ?? 0);
				var bought = moreTokens * _valuePerToken;
				// A1252: 23 fights with loot rate worn brought 2.6 pieces each, 140 without it 2.5.
				if (piece.LootRate > 0f)
				{
					parts.Add(Loc.Say($"loot {piece.LootRate:+0%}: counts nothing - with it worn the logs show no more pieces a fight"));
				}

				if (piece.TokenRate > 0f)
				{
					parts.Add(Loc.Say($"tokens {piece.TokenRate:+0%}: ~{moreTokens:0} more ({perFight:0} a fight measured, {SpoilsAhead() ?? 0} fight(s) ahead) "
						+ $"at {_valuePerToken:P2} a token: ~{bought:P0}"));
				}

				var poison = GearResistsAilment(piece, PoisonName) && !CoversPoison(owned, heldItems) ? PoisonAhead() : 0f;
				if (poison > 0f)
				{
					parts.Add(Loc.Say($"keeps poison off you: ~{poison:P0} on the way"));
				}

				var value = prevented + healing + curing + healingEnabled + extended + restHealing + escaped + bought + poison;
				if (value <= 0f)
				{
					parts.Add(now.Mean <= 0f && now.Heavy <= 0f
						? Loc.Say("nothing to prevent: your fights cost you nothing measured")
						: Loc.Say("adds nothing against the damage your fights dealt"));
				}

				// A830: the pace a piece adds to the team - on the scale only where enemy auto-attacks hit you (review A830).
				var pace = Fold(withPiece).Pace / Math.Max(Fold(owned).Pace, float.Epsilon);
				if (pace != 1f)
				{
					parts.Add(Loc.Say($"the team deals damage x{pace:0.00} as fast"));
				}

				// A1016: what its block strength, absorbing and granted statuses rest on, measured.
				var basis = EffectBasis(piece);
				if (!basis.IsEmpty)
				{
					parts.Add(basis);
				}

				var uncounted = UncountedEffects(id);
				if (uncounted.Length > 0)
				{
					parts.Add(Loc.Say($"not weighed: {uncounted}"));
				}

				result.Add((row, id, value, Loc.Say($"lasts the whole board, ~{value:P0} in all: {Phrase.Join("; ", parts)}")));
			}
			else if (items.TryGetValue(id, out var item))
			{
				// A668: a soul serum heals while the gear weighed carries a crimson ribbon; a protection catches what falls in its
				// duration; a buff counts what its status adds to an item held (three more Blink).
				var heals = HealShareOf(item, owned);
				var full = Math.Min(1f, heals * (1f + now.Recovery));
				var nowLoad = (now.Heavy, now.HeavyPhysical, now.HeavyMagic);
				var (protects, seconds, stacks, caught) = ProtectionValue(item, owned, heldItems, nowLoad);
				var (gives, givesTo) = item.Kind == CrucibleItemKind.Buff ? GainOfHeld(item, id) : (0f, string.Empty);
				var (restores, autoSeconds, expires) = item.Kind == CrucibleItemKind.AutoPotion
					? AutoPotionValue(item, owned, heldItems, healable, now.Recovery)
					: (0f, double.MaxValue, 0f);
				var spares = item.Kind == CrucibleItemKind.Escape && bombsHeld < enemyLoads.Count ? enemyLoads[bombsHeld] : 0f;
				var value = heals > 0f ? Math.Min(full, healLine) : protects > 0f ? Math.Min(protects, guardLine)
					: restores > 0f ? restores : spares > 0f ? Math.Min(spares, spareLine) : gives;
				// A1255: a serum against poison keeps one fight's off; an antidote heals in a fight that poisons you.
				var ward = value > 0f ? 0f
					: item.Kind == CrucibleItemKind.ResistAilment && PoisonName.Contains(item.Status, StringComparison.OrdinalIgnoreCase)
						&& item.Status.Length > 0 && !CoversPoison(owned, heldItems) ? Math.Min(PoisonShare, PoisonAhead())
					: item.Kind == CrucibleItemKind.CurePoison && !HoldsKind(heldItems, CrucibleItemKind.CurePoison) && PoisonAhead() > 0f
						? Math.Min(item.Value * (1f + now.Recovery), healLine) : 0f;
				value += ward;
				var lasting = seconds < double.MaxValue ? Loc.Say($" for {seconds:0} s") : Phrase.None;
				result.Add((row, id, value, heals > 0f
					? (value < full
						? Loc.Say($"used once, heals ~{full:P0}, of which ~{value:P0} can still be needed below your potion line: the fights left and what you miss come to at most ~{worst:P0}, you hold ~{holding * (1f + now.Recovery):P0} in healing")
						: Loc.Say($"used once, heals ~{value:P0}"))
						+ (item.Kind == CrucibleItemKind.Heal && item.Allies ? Loc.Say(" to you and the allies near you") : Phrase.None)
						+ (item.Kind != CrucibleItemKind.Heal ? Loc.Say($" while you carry a {ItemWords(item.HealCarrying)}") : Phrase.None)
					: item.Kind switch
					{
						CrucibleItemKind.Mitigate => Loc.Say($"used once, {item.Value:P0} less damage{lasting}: ~{value:P0}, the {caught:P0} of your heaviest fight's damage that fell within it"),
						CrucibleItemKind.NullifyPhysical => Loc.Say($"used once, nullifies {stacks} physical hits{lasting}: ~{value:P0}, {caught:P0} of your heaviest fight's physical damage"),
						CrucibleItemKind.ReflectMagic => Loc.Say($"used once, reflects magic attacks{lasting}: ~{value:P0}, {caught:P0} of your heaviest fight's magic damage "
							+ $"at the {CrucibleBoard.ReflectRate:P0} of magic hits {StatusWords("Reflect")} turned away so far"),
						CrucibleItemKind.Reraise => Loc.Say("a second life (weighed before this scale)"),
						CrucibleItemKind.ReviveFamiliar => ReviveWhy(),
						CrucibleItemKind.AutoPotion => restores > 0f
							? Loc.Say($"used against a boss, restores {item.Value:P0} below {item.AutoBelow:P0} of your HP for {autoSeconds:0} s, expiring with {expires:P0} each time: ~{value:P0} of the ~{healable:P0} your healing leaves")
							: Loc.Say($"restores only below {item.AutoBelow:P0} of your HP, and your healing keeps you above it (~{healable:P0} left to heal)"),
						CrucibleItemKind.Buff when gives > 0f => Loc.Say($"used before {givesTo}, adds to it: ~{value:P0}"),
						CrucibleItemKind.Escape => spares > 0f
							? Loc.Say($"flee the heaviest enemy fight on the way that no smoke bomb you hold covers (the way window names it): ~{value:P0}")
							: Loc.Say("no enemy fight left on the way that the smoke bombs you hold do not cover"),
						CrucibleItemKind.ResistAilment when ward > 0f => Loc.Say($"keeps the poison of a fight on the way off you: ~{ward:P0}"),
						CrucibleItemKind.CurePoison when ward > 0f => Loc.Say($"cures the poison of a fight on the way and heals ~{ward:P0}"),
						_ => Loc.Say("no HP on this scale"),
					}));
			}
			else
			{
				result.Add((row, id, 0f, Loc.Say("not read by RSR")));
			}
		}

		return result;

		// A668: what a buff's status adds to the protective items held that gain from it (Spirit of the Breathtaker: three
		// more Blink for the Tome of the Impervious), and their names.
		(float Gain, string To) GainOfHeld(CrucibleItem buff, ushort buffId)
		{
			if (buff.Status.Length == 0)
			{
				return (0f, string.Empty);
			}

			List<ushort> withBuff = [.. heldItems, buffId];
			var nowLoad = (now.Heavy, now.HeavyPhysical, now.HeavyMagic);
			var gain = 0f;
			var names = new List<string>();
			foreach (var heldId in heldItems)
			{
				if (items.TryGetValue(heldId, out var heldItem)
					&& string.Equals(heldItem.GainsFrom, buff.Status, StringComparison.OrdinalIgnoreCase))
				{
					var more = HeldValue(heldItem, owned, withBuff, nowLoad, now.Recovery) - HeldValue(heldItem, owned, heldItems, nowLoad, now.Recovery);
					if (more > 0f)
					{
						gain += more;
						names.Add(ClientItemName(heldId, heldItem.Name));
					}
				}
			}

			return (gain, string.Join(", ", names));
		}

		// A668, A670: what an item held is worth with this gear and these items - a protection by what it catches, an
		// Auto-potion by what it restores below its line.
		float HeldValue(CrucibleItem heldItem, List<CrucibleGear> gear, List<ushort> held,
			(float Heavy, float HeavyPhysical, float HeavyMagic) heavyLoad, float recovery)
		{
			return heldItem.Kind == CrucibleItemKind.AutoPotion
				? AutoPotionValue(heldItem, gear, held, healable, recovery).Value
				: ProtectionValue(heldItem, gear, held, heavyLoad).Value;
		}
	}

	// The load of a fight with this gear, as a share of your HP: the mean, the heaviest and its physical and magic parts, and
	// the extra healing of the gear.
	private static (float Mean, float Heavy, float HeavyPhysical, float HeavyMagic, float Recovery) RawLoad(List<CrucibleGear> gear,
		ShopLoad load)
	{
		var fold = Fold(gear);
		var (hp, taken, physical, magic, recovery) = (fold.Hp, fold.ScaleTaken, fold.Physical, fold.Magic, fold.Recovery);
		var heavyPhysical = taken * load.HeavyPhysical * physical / hp;
		var heavyMagic = taken * load.HeavyMagic * magic / hp;
		return (taken * ((load.Physical * physical) + (load.Magic * magic) + load.Other) / hp,
			heavyPhysical + heavyMagic + (taken * load.HeavyOther / hp), heavyPhysical, heavyMagic, recovery);
	}

	// A1255: the share of the player's maximum HP the poison of a fight whose enemies inflict it takes: 5.2 % on average over 24
	// fights with Keimling-Ebenbild, 2.6 % over 30 with Borgny. Measured from the logs, not a game value.
	private const float PoisonShare = 0.04f;
	private const string PoisonName = "Poison";

	// The poison on the way that meets the most fights inflicting it, as a share of the player's maximum HP; 0 while no way is read.
	private static float PoisonAhead()
	{
		return CrucibleRoute.WorstAhead(false, static battle =>
		{
			foreach (var harm in CrucibleBoard.HarmsOf(battle))
			{
				if (StatusName(harm).Contains(PoisonName, StringComparison.OrdinalIgnoreCase))
				{
					return PoisonShare;
				}
			}

			return 0f;
		}) ?? 0f;
	}

	/// <summary>True when a worn piece of gear or a held resistance item protects against poison.</summary>
	private static bool CoversPoison(List<CrucibleGear> gear, List<ushort> heldItems)
	{
		foreach (var piece in gear)
		{
			if (GearResistsAilment(piece, PoisonName))
			{
				return true;
			}
		}

		foreach (var id in heldItems)
		{
			if (CrucibleItems.TryGetValue(id, out var item) && item.Kind == CrucibleItemKind.ResistAilment && item.Status.Length > 0
				&& PoisonName.Contains(item.Status, StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
		}

		return false;
	}

	/// <summary>True when any of the held items is of the given kind.</summary>
	private static bool HoldsKind(List<ushort> heldItems, CrucibleItemKind kind)
	{
		foreach (var id in heldItems)
		{
			if (CrucibleItems.TryGetValue(id, out var item) && item.Kind == kind)
			{
				return true;
			}
		}

		return false;
	}

	// What a piece of gear does that the scale does not measure, from its English effect text: a stat of its own name other
	// than those the scale reads (A830: the pace stats; A1016: block strength; A1023: loot and tokens; A1026: TP
	// accumulation, rapid recast, movement) and the resistances steps 2 and 4 weigh.
	private static string UncountedEffects(ushort id)
	{
		var text = Svc.Data.GetExcelSheet<Lumina.Excel.Sheets.XBMItem>(ClientLanguage.English)?.GetRowOrDefault(id)?.Unknown3.ToString();
		if (string.IsNullOrEmpty(text))
		{
			return string.Empty;
		}

		var names = new List<string>();
		foreach (Match stat in AnyStat.Matches(text))
		{
			var name = stat.Groups["stat"].Value.Trim();
			if (name is not ("Maximum HP" or "Damage Taken" or "Physical Vulnerability" or "Magic Vulnerability" or "Evasion" or "Slow"
				or "Damage Dealt" or "Physical Damage Dealt" or "Magic Damage Dealt" or "Critical Hit Rate" or "Haste"
				or "Block Strength" or "Loot Drop Rate" or "Territory Tokens Earned" or "TP Accumulation" or "Rapid Recast" or "Movement Speed")
				&& !name.EndsWith(" Resistance", StringComparison.Ordinal)
				&& !names.Contains(name))
			{
				names.Add(name);
			}
		}

		return string.Join(", ", names);
	}

	private static readonly Regex AnyStat = new(@"(?<stat>[A-Z][A-Za-z' ]*?) \+\d+%", RegexOptions.CultureInvariant);

	/// <summary>
	/// The offers without gear already worn (A657): a shop lists a piece you wear, and the game refuses to sell it - "You
	/// already own the Mythril Armor" - while the list weighed it as a second piece on the first.
	/// </summary>
	private static List<(int Row, ushort Item, int Price)> Unworn(List<(int Row, ushort Item, int Price)> offers, List<CrucibleGear> owned)
	{
		var gear = CrucibleGearTable;
		var left = new List<(int Row, ushort Item, int Price)>(offers.Count);
		foreach (var offer in offers)
		{
			if (!gear.TryGetValue(offer.Item, out var piece) || !owned.Contains(piece))
			{
				left.Add(offer);
			}
		}

		return left;
	}

	/// <summary>
	/// A count as the shop writes it, in the grouping of the client's language - "1.421" in German, "1,421" in English: the
	/// digits of the first number, whatever stands between its groups of three (A657). ECommons' FirstNumber knows only the
	/// comma and read "1.421" as 1. 0 where the text holds no number.
	/// </summary>
	private static int CountIn(string text)
	{
		var match = GroupedCount.Match(text);
		if (!match.Success)
		{
			return 0;
		}

		var digits = new StringBuilder(match.Length);
		foreach (var c in match.Value)
		{
			if (char.IsAsciiDigit(c))
			{
				_ = digits.Append(c);
			}
		}

		return int.TryParse(digits.ToString(), NumberStyles.None, CultureInfo.InvariantCulture, out var count) ? count : 0;
	}

	private static readonly Regex GroupedCount = new(@"\d{1,3}(?:[.,'\s\u00A0\u202F]\d{3}(?!\d))+|\d+", RegexOptions.CultureInvariant);

	// K13 (A656): the last single pick's scale, offer by offer, for the treasure window.
	private static List<(int Row, ushort Item, float Value, Phrase Why)> _offerScale = [];

	/// <summary>An item's English name from RSR's tables, or its row.</summary>
	private static string EnglishItemName(ushort id)
	{
		return CrucibleGearTable.TryGetValue(id, out var piece) ? piece.Name
			: CrucibleItems.TryGetValue(id, out var item) ? item.Name
			: CrucibleFeedTable.TryGetValue(id, out var feed) ? feed.Name
			: $"item {id}";
	}

	/// <summary>An item's name as the game shows it, in the client's language (A656); the English name where the sheet has none.</summary>
	private static string ClientItemName(ushort id, string english)
	{
		var name = Svc.Data.GetExcelSheet<Lumina.Excel.Sheets.XBMItem>()?.GetRowOrDefault(id)?.Unknown2.ToString();
		return string.IsNullOrEmpty(name) ? english : name;
	}

	// A830: the pace the gear held gives the team, and what it is weighed with - for the trace, once the gear changes.
	private static void TracePace(List<ushort> ids)
	{
		var table = CrucibleGearTable;
		var pieces = new List<CrucibleGear>(ids.Count);
		foreach (var id in ids)
		{
			if (table.TryGetValue(id, out var piece))
			{
				pieces.Add(piece);
			}
		}

		var (share, physical, familiarPhysical, critGain, auto) = CrucibleBoard.PaceBasis;
		DefenseTrace.Line($"crucible pace: the gear held speeds the team x{Fold(pieces).Pace:0.00} - your share of its damage "
			+ $"{share:P0}, physical {physical:P0} (familiars {familiarPhysical:P0}), a critical hit adds {critGain:P0}; "
			+ $"{auto:P0} of your damage taken came from auto-attacks");
	}

	// A830: the factors of a set of gear, the team's pace in them.
	private static GearFold Fold(List<CrucibleGear> gear, bool nullifiedInLoad = false)
	{
		var basis = CrucibleBoard.PaceBasis;

		// A830: the familiars' feed, as the mean over the team of each one's factor.
		float fed = 0f;
		var pets = 0;
		foreach (var pet in _feedSlots.Keys)
		{
			fed += FeedFactors(pet).Dealt;
			pets++;
		}

		var fold = GearFold.Start(basis, pets > 0 ? fed / pets : 1f);
		var blockStrength = 0f;
		var movement = 0f;
		foreach (var piece in gear)
		{
			fold.Add(piece, basis);
			blockStrength += piece.BlockStrength;
			movement += piece.Movement;
		}

		// A1016: block strength on the blocks measured, and what the set prevents or heals back on an event. A1023: what it
		// adds to your damage beyond its stats. A1026: the named actions its pace spares or brings.
		fold.Taken *= BlockFactor(blockStrength) * (1f - EventCover(gear, nullifiedInLoad)) * MovementFactor(movement);
		fold.Physical *= ProcEvasion(gear);
		fold.ScalePlayer(PaceExtra(gear));
		return fold;
	}

	// A683: the name of an offer of the shop, gear or item, as the client shows it.
	private static string OfferName(ushort id)
	{
		return CrucibleGearTable.TryGetValue(id, out var piece) ? ClientItemName(id, piece.Name)
			: CrucibleItems.TryGetValue(id, out var item) ? ClientItemName(id, item.Name)
			: ClientItemName(id, $"#{id}");
	}

	/// <summary>
	/// Rates a gear set against a board load: the share of HP left at the end of the stretch between rests, which can
	/// be negative, and an effective HP factor against the heaviest hits, or in general when none is measured.
	/// </summary>
	private static (float Left, float Effective) ShopValue(List<CrucibleGear> gear, ShopLoad load)
	{
		var fold = Fold(gear);
		var (hp, taken, physical, magic, recovery, curing) = (fold.Hp, fold.ScaleTaken, fold.Physical, fold.Magic, fold.Recovery, fold.Curing);

		var mean = taken * ((load.Physical * physical) + (load.Magic * magic) + load.Other) / hp;
		var heavyBare = load.HeavyPhysical + load.HeavyMagic + load.HeavyOther;
		var heavy = taken * ((load.HeavyPhysical * physical) + (load.HeavyMagic * magic) + load.HeavyOther) / hp;
		var healed = load.Healed * (1f + recovery) / hp;
		var left = 1f - ((load.Stretch - 1f) * Math.Max(0f, mean - healed - curing)) - Math.Max(0f, heavy - healed);
		var effective = heavyBare > 0f ? heavyBare / Math.Max(heavy, float.Epsilon) : hp / Math.Max(taken, float.Epsilon);
		return (left, effective);
	}

	/// <summary>K14 (A631): one feed for one familiar of the final fight's plan, its price and whether the tokens the list leaves
	/// pay for it.</summary>
	public readonly record struct CrucibleFeedPick(int Row, string Feed, BeastmasterPet Pet, int Price, bool Affordable, Phrase Why);

	/// <summary>K14: the feed for the final fight while a shop is open, healers and protectors first; empty without a plan.</summary>
	public static IReadOnlyList<CrucibleFeedPick> CrucibleFeedRecommendation { get; private set; } = [];

	/// <summary>K14: whether a campsite can still come before the final fight, and what that means for the feed.</summary>
	public static Phrase CrucibleFeedNote { get; private set; } = Phrase.None;

	// What a feed does, read once from its English effect text (XBMItem, kind "Feed"): the shares it changes, the share of HP
	// it restores when eaten, the damage it adds, whether it harms its eater, whether it keeps feed over a rest, and the kins
	// it suits ("[Suitable for beastkin, ... and ashkin.]").
	private readonly record struct CrucibleFeed(string Name, float MaxHp, float DamageTaken, float PhysicalVulnerability,
		float MagicVulnerability, float Evasion, float Restore, float Damage, bool SelfHarm, bool Preserves, HashSet<string> Kins,
		bool FillsAtRest = false, float PhysicalDealt = 0f, float MagicDealt = 0f, float CritRate = 0f, float Haste = 0f);

	/// <summary>
	/// K13 "Tempo" (A830): how much faster a feed makes its eater deal damage - damage dealt, its physical and magic parts on
	/// the familiars' measured shares, critical hit rate on what a critical hit adds, haste on its actions and auto-attacks;
	/// less one, so a feed without such a stat gains 0.
	/// </summary>
	private static float FeedGain(CrucibleFeed feed)
	{
		var basis = CrucibleBoard.PaceBasis;
		return ((1f + feed.Damage) * (1f + (feed.PhysicalDealt * basis.FamiliarPhysical))
			* (1f + (feed.MagicDealt * (1f - basis.FamiliarPhysical))) * (1f + (feed.CritRate * basis.CritGain))
			/ Math.Max(1f - feed.Haste, float.Epsilon)) - 1f;
	}

	// A669: a feed after which a rest at a campsite fills its eater's HP instead of the shared share (Lassi Simular).
	private const string FeedFillsAtRestText = "Completely restores HP at campsites";

	/// <summary>
	/// K10 Campsite (A669): what the feed <paramref name="ids"/> means for a rest - whether it outlasts the rest (Lily Simular),
	/// whether the rest fills the eater's HP (Lassi Simular), and the factors of its maximum HP and of the damage it takes.
	/// </summary>
	private static (bool Keeps, bool Fills, float Hp, float Taken) FeedAtRest(ReadOnlySpan<ushort> ids)
	{
		var keeps = false;
		var fills = false;
		float hp = 1f, taken = 1f;
		var feeds = CrucibleFeedTable;
		foreach (var id in ids)
		{
			if (feeds.TryGetValue(id, out var feed))
			{
				keeps |= feed.Preserves;
				fills |= feed.FillsAtRest;
				hp *= 1f + feed.MaxHp;
				taken *= 1f - feed.DamageTaken;
			}
		}

		return (keeps, fills, hp, taken);
	}

	// A669: whether a rest fills this familiar's HP, by the feed last seen on it in this run.
	private static bool RestFills(BeastmasterPet pet)
	{
		var (_, _, known, slots) = SlotsOf(pet);
		return known && FeedAtRest(slots.Items).Fills;
	}

	private static readonly Regex FeedRestore = new(@"Restores (?<share>\d+)% of HP upon consumption", RegexOptions.CultureInvariant);
	private static readonly Regex FeedKins = new(@"Suitable for (?<kins>[^\]]+)", RegexOptions.CultureInvariant);
	private const string FeedPreservesText = "Preserves the effects of feed";

	private static Dictionary<ushort, CrucibleFeed>? _crucibleFeed;
	private static string _feedTraced = string.Empty;
	private static Dictionary<ushort, CrucibleFeed> CrucibleFeedTable => _crucibleFeed ??= ReadCrucibleFeed();

	// K14 (A657, A662): each familiar's feed slots as the familiar window last showed them in this run - how many it holds, how
	// many it can hold, which - and its name in the client's language; counted up at each change for the shop's key.
	private readonly record struct FeedSlots(int Fed, int Max, ushort[] Items, string Name);

	private static readonly Dictionary<BeastmasterPet, FeedSlots> _feedSlots = [];
	private static int _feedSlotsRun;
	private static int _feedSlotsSeen;

	/// <summary>
	/// K14 (A657): while the familiar window shows - at a horn screen, a campsite, a feeding - each familiar's feed slots,
	/// read only where the window's rows are the team's (same count, same HP at each position, as at the campsite).
	/// </summary>
	internal static unsafe void NoteFeedSlots(AgentXBMPetParty* party, AtkUnitBase* screen)
	{
		if (party == null || screen == null || !screen->IsVisible || !DataCenter.IsInCrucible)
		{
			return;
		}

		if (_feedSlotsRun != CrucibleBoard.Run)
		{
			_feedSlotsRun = CrucibleBoard.Run;
			_feedSlots.Clear();
			_feedSlotsSeen++;
		}

		var pets = party->SelectedPets.AsSpan();
		var current = party->PetCurrentHealth;
		var max = party->PetMaxHealth;
		var seen = new List<(BeastmasterPet Pet, FeedSlots Slots)>(pets.Length);
		try
		{
			var rows = new ReaderXBMPetParty(screen).TeamEntries;
			if (rows.Count != pets.Length)
			{
				return;
			}

			for (var i = 0; i < rows.Count; i++)
			{
				if (i >= current.Length || i >= max.Length || rows[i].MaxHP != max[i] || rows[i].HP != current[i])
				{
					return;
				}

				var items = new List<ushort>();
				foreach (var entry in rows[i].FedItems)
				{
					if (entry.ItemId is > 0 and <= ushort.MaxValue)
					{
						items.Add((ushort)entry.ItemId);
					}
				}

				seen.Add(((BeastmasterPet)pets[i].PetId, new FeedSlots((int)rows[i].FedCurrent, (int)rows[i].FedMax, [.. items],
					rows[i].Name.TextValue)));
			}
		}
		catch (Exception ex) when (ex is InvalidCastException or ArgumentOutOfRangeException)
		{
			return;
		}

		var changed = new List<string>();
		foreach (var (pet, slots) in seen)
		{
			if (!_feedSlots.TryGetValue(pet, out var known) || known.Fed != slots.Fed || known.Max != slots.Max
				|| known.Name != slots.Name || !known.Items.AsSpan().SequenceEqual(slots.Items))
			{
				_feedSlots[pet] = slots;
				changed.Add($"{pet} {slots.Fed}/{slots.Max}");
			}
		}

		if (changed.Count > 0)
		{
			_feedSlotsSeen++;
			DefenseTrace.Line($"crucible feed slots: {string.Join(", ", changed)}");
		}
	}

	/// <summary>A familiar's name as the familiar window shows it, in the client's language; the English name before that.</summary>
	internal static string FamiliarName(BeastmasterPet pet)
	{
		return _feedSlots.TryGetValue(pet, out var slots) && slots.Name.Length > 0 ? slots.Name : pet.ToString();
	}

	// K14: a familiar's free feed slots and the feed it holds, as last seen in this run; one free slot and no feed where
	// the window was not seen here or read no maximum (Known false).
	private static (int Free, List<CrucibleFeed> Eaten, bool Known, FeedSlots Slots) SlotsOf(BeastmasterPet pet)
	{
		var eaten = new List<CrucibleFeed>();
		if (_feedSlotsRun != CrucibleBoard.Run || !_feedSlots.TryGetValue(pet, out var slots) || slots.Max <= 0
			|| slots.Fed > slots.Max)
		{
			return (1, eaten, false, default);
		}

		var feeds = CrucibleFeedTable;
		foreach (var item in slots.Items)
		{
			if (feeds.TryGetValue(item, out var feed))
			{
				eaten.Add(feed);
			}
		}

		return (slots.Max - slots.Fed, eaten, true, slots);
	}

	// K14: the familiars of the final fight's plan, healers and protectors first.
	private static List<BeastmasterPet> FeedOrder()
	{
		var order = new List<BeastmasterPet>(FinalTeam.Count);
		foreach (var pet in FinalTeam)
		{
			if (FinalHealers.Contains(pet))
			{
				order.Add(pet);
			}
		}

		foreach (var pet in FinalTeam)
		{
			if (!FinalHealers.Contains(pet))
			{
				order.Add(pet);
			}
		}

		return order;
	}

	// K14: what the final fight deals - the share of strength and intelligence among its enemies (the sheet), or all of it as
	// other damage without them - and each familiar's share of its HP now.
	private readonly record struct FeedContext(float Physical, float Magic, float Other, Dictionary<BeastmasterPet, float> Shares,
		Dictionary<BeastmasterPet, string> Health);

	/// <summary>
	/// Collects what choosing feed needs: the physical and magic share of the final fight's enemies, or all as other
	/// damage when they are unknown, and each team familiar's current HP share.
	/// </summary>
	private static unsafe FeedContext ReadFeedContext()
	{
		float strength = 0f, intelligence = 0f;
		foreach (var enemy in CrucibleBoard.EnemiesOf(FinalBattle))
		{
			strength += enemy.Strength;
			intelligence += enemy.Intelligence;
		}

		var all = strength + intelligence;
		var shares = new Dictionary<BeastmasterPet, float>();
		var health = new Dictionary<BeastmasterPet, string>();
		var party = AgentXBMPetParty.Instance();
		if (party != null)
		{
			var pets = party->SelectedPets.AsSpan();
			for (var i = 0; i < pets.Length && i < party->PetCurrentHealth.Length && i < party->PetMaxHealth.Length; i++)
			{
				if (party->PetMaxHealth[i] > 0)
				{
					// A716: the HP as K11 measures them - the agent shows a fight's losses only with the next fight.
					var pet = (BeastmasterPet)pets[i].PetId;
					var hp = EffectiveHealth(pet, party->PetCurrentHealth[i]);
					shares[pet] = hp / (float)party->PetMaxHealth[i];
					health[pet] = $"{hp}/{party->PetMaxHealth[i]}";
				}
			}
		}

		return new FeedContext(all > 0f ? strength / all : 0f, all > 0f ? intelligence / all : 0f, all > 0f ? 0f : 1f, shares, health);
	}

	// K14 (A662): a familiar as the familiar window shows it - its name and HP ("Kolibri 374/487") - so that it is not taken
	// for one of a like name.
	/// <summary>
	/// Returns a familiar's name with its HP as last measured leaving a fight, which can be ahead of what the familiar
	/// window shows; the name alone while its HP is not known.
	/// </summary>
	private static string Shown(BeastmasterPet pet, FeedContext context)
	{
		return context.Health.TryGetValue(pet, out var hp) ? $"{FamiliarName(pet)} {hp}" : FamiliarName(pet);
	}

	/// <summary>
	/// K6, K14 (A662): what the feed <paramref name="pet"/> carries in this run makes of it - its damage as a factor
	/// (1 + each feed's gain in pace, A830: damage dealt, haste, critical hit rate) and the damage it takes as one
	/// (1 - each Damage Taken), multiplied over its feed; 1 and 1 without feed or outside a board.
	/// </summary>
	internal static (float Dealt, float Taken) FeedFactors(BeastmasterPet pet)
	{
		float dealt = 1f, taken = 1f;
		if (!DataCenter.IsInCrucible)
		{
			return (dealt, taken);
		}

		foreach (var feed in SlotsOf(pet).Eaten)
		{
			dealt *= 1f + FeedGain(feed);
			taken *= 1f - feed.DamageTaken;
		}

		return (dealt, taken);
	}

	/// <summary>K14 (A662): counted up at each change of the feed slots read, for whoever weighs the feed.</summary>
	internal static int FeedSlotsSeen => _feedSlotsSeen;

	// K14 (A662): of the familiars of the final fight's plan with a free slot - its healers and protectors first, the others
	// only where none of them gains - the one the best of the offers not yet taken suits most: the most effective HP, or with
	// <paramref name="damageOnly"/> the most damage. Null where none gains.
	private static (BeastmasterPet Pet, (int Row, ushort Item, int Price, float Gain, float Bare) Fit)? NextFeed(
		List<(int Row, ushort Item, int Price)> offers, HashSet<int> taken,
		Dictionary<BeastmasterPet, (int Free, List<CrucibleFeed> Eaten, bool Known, FeedSlots Slots)> slots, FeedContext context,
		bool damageOnly)
	{
		var feeds = CrucibleFeedTable;
		foreach (var healers in (bool[])[true, false])
		{
			(BeastmasterPet Pet, (int Row, ushort Item, int Price, float Gain, float Bare) Fit)? best = null;
			foreach (var (pet, held) in slots)
			{
				if (FinalHealers.Contains(pet) != healers || held.Free <= 0
					|| BestFeed(pet, offers, taken, held.Eaten, context, damageOnly) is not { } fit)
				{
					continue;
				}

				if (best is not { } b || (damageOnly ? FeedGain(feeds[fit.Item]) > FeedGain(feeds[b.Fit.Item]) : fit.Gain > b.Fit.Gain))
				{
					best = (pet, fit);
				}
			}

			if (best != null)
			{
				return best;
			}
		}

		return null;
	}

	// K14: how long a familiar holds in the final fight - its effective HP: the share it has now plus what eating
	// <paramref name="added"/> restores, at most the new maximum, over the damage it takes after the cuts of all its feed
	// (multiplied like gear; unbelegt). The maximum HP of the feed already eaten is in the share now.
	private static float Survival(CrucibleFeed added, List<CrucibleFeed> eaten, float now, FeedContext context)
	{
		var max = 1f + added.MaxHp;
		var hp = Math.Min(max, now + (added.Restore * max));
		var taken = 1f - added.DamageTaken;
		var physicalCut = (1f - added.PhysicalVulnerability) * (1f - added.Evasion);
		var magicCut = 1f - added.MagicVulnerability;
		foreach (var feed in eaten)
		{
			taken *= 1f - feed.DamageTaken;
			physicalCut *= (1f - feed.PhysicalVulnerability) * (1f - feed.Evasion);
			magicCut *= 1f - feed.MagicVulnerability;
		}

		var hit = taken * ((context.Physical * physicalCut) + (context.Magic * magicCut) + context.Other);
		return hp / Math.Max(hit, float.Epsilon);
	}

	// K14: of the offers not yet taken that suit <paramref name="pet"/> and do not harm it, the one that keeps it longest on
	// top of its feed - or, with <paramref name="damageOnly"/>, one that adds no HP but counted damage; at a tie more damage,
	// then the cheaper. Null where none adds anything.
	private static (int Row, ushort Item, int Price, float Gain, float Bare)? BestFeed(BeastmasterPet pet,
		List<(int Row, ushort Item, int Price)> offers, HashSet<int> taken, List<CrucibleFeed> eaten, FeedContext context, bool damageOnly)
	{
		var feeds = CrucibleFeedTable;
		var kin = KinOf(pet).ToString().ToLowerInvariant();
		var share = context.Shares.TryGetValue(pet, out var known) ? known : 1f;
		var bare = Survival(default, eaten, share, context);
		(int Row, ushort Item, int Price, float Gain, float Bare)? best = null;
		var bestDamage = 0f;
		foreach (var (row, item, price) in offers)
		{
			// A679: never a feed it already ate - the game refuses a repeat (LazyCrucible's recorded pickers: every refusal was
			// one) -, nor one the plan already gives it.
			if (taken.Contains(row) || !feeds.TryGetValue(item, out var feed) || feed.SelfHarm || !feed.Kins.Contains(kin)
				|| AteAlready(eaten, feed.Name))
			{
				continue;
			}

			var gain = Survival(feed, eaten, share, context) - bare;
			if (damageOnly ? gain > 0f || FeedGain(feed) <= 0f : gain <= 0f)
			{
				continue;
			}

			if (best is not { } b || gain > b.Gain || (gain == b.Gain && (FeedGain(feed) > bestDamage
				|| (FeedGain(feed) == bestDamage && price < b.Price))))
			{
				best = (row, item, price, gain, bare);
				bestDamage = FeedGain(feed);
			}
		}

		return best;
	}

	/// <summary>True when the list of eaten feeds already contains one with exactly this name.</summary>
	private static bool AteAlready(List<CrucibleFeed> eaten, string name)
	{
		foreach (var feed in eaten)
		{
			if (string.Equals(feed.Name, name, StringComparison.Ordinal))
			{
				return true;
			}
		}

		return false;
	}

	// K14 (A631, A657): for the free feed slots of the final fight's plan, healers and protectors first, the feed on offer
	// that keeps each familiar longest in the final fight on top of what it holds - a slot each in turn - then what adds only
	// damage. Never a feed that adds neither, never one that harms its eater.
	/// <summary>
	/// Sets the feed list and note for the final fight's plan: piece by piece, each feed where it gains most, healers
	/// and protectors first until none of them gains, then the others, then feed that adds only damage. No feed while
	/// the no-feed bonus stands and the run needs none; never one that harms its eater.
	/// </summary>
	private static void RecommendFeed(List<(int Row, ushort Item, int Price)> offers, int left)
	{
		var feeds = CrucibleFeedTable;
		var picks = new List<CrucibleFeedPick>();
		if (FinalTeam.Count == 0)
		{
			CrucibleFeedRecommendation = picks;
			CrucibleFeedNote = Loc.Say("No final-fight plan yet: it is made at a horn screen before another fight.");
			return;
		}

		// K15 (A691): while no familiar has been fed in this run and the run needs no feed, none - feeding ends the bonus
		// Heilfasten (750).
		if (NoFeedBonusStands && NeedsNoRestOrFeed(false, out var unfed))
		{
			CrucibleFeedRecommendation = picks;
			CrucibleFeedNote = Loc.Say($"No feed recommended - {unfed}; feeding ends the bonus {BonusWords(CrucibleBoard.ScoreBonus.StarveTheFever)} (750 points).");
			DefenseTrace.Line($"crucible score: feed kept for the bonus Heilfasten - {unfed}");
			return;
		}

		var context = ReadFeedContext();
		var order = FeedOrder();
		var slots = new Dictionary<BeastmasterPet, (int Free, List<CrucibleFeed> Eaten, bool Known, FeedSlots Slots)>();
		var unseen = new List<string>();
		var open = 0;
		foreach (var pet in order)
		{
			var held = SlotsOf(pet);
			slots[pet] = held;
			open += held.Free;
			if (!held.Known)
			{
				unseen.Add(FamiliarName(pet));
			}
		}

		// A662: piece by piece, the healers and protectors of the plan first, each piece where it gains most - the rule the
		// feeding names its eater by, so that following this list in its order gives the same names there.
		var taken = new HashSet<int>();
		foreach (var damageOnly in (bool[])[false, true])
		{
			while (NextFeed(offers, taken, slots, context, damageOnly) is { } next)
			{
				var (pet, chosen) = next;
				var held = slots[pet];
				_ = taken.Add(chosen.Row);
				var eaten = feeds[chosen.Item];
				held.Eaten.Add(eaten);
				slots[pet] = held with { Free = held.Free - 1 };
				var affordable = chosen.Price <= left;
				left -= affordable ? chosen.Price : 0;
				var effect = chosen.Gain > 0f ? FeedEffect(chosen.Gain, chosen.Bare, pet, context) : Loc.Say("no HP");
				picks.Add(new CrucibleFeedPick(chosen.Row, ClientItemName(chosen.Item, eaten.Name), pet, chosen.Price, affordable,
					Loc.Say($"{FinalRole(pet)}: {effect}") + (FeedGain(eaten) > 0f ? Loc.Say($", damage +{FeedGain(eaten):P0}") : Phrase.None)
					+ Phrase.Raw("; ") + FeedSlotWords(held.Known, held.Slots, held.Free)));
			}
		}

		CrucibleFeedRecommendation = picks;
		var feedTrace = string.Join(", ", picks.ConvertAll(static pick => $"{pick.Feed} -> {pick.Pet}"));
		if (feedTrace != _feedTraced)
		{
			_feedTraced = feedTrace;
			DefenseTrace.Line($"crucible shop: feed for the final fight ({string.Join(", ", FinalTeam)}): "
				+ (picks.Count > 0 ? feedTrace : open == 0 ? "no free feed slot" : "none on offer adds HP or damage")
				+ $"; campsite after this shop: {CrucibleRoute.CampsiteAfterShop()?.ToString() ?? "unknown"}");
		}

		var why = picks.Count > 0 ? Phrase.None
			: open == 0 ? Loc.Say("Every familiar of the final fight's plan has its feed slots filled. ")
			: Loc.Say("Nothing on offer adds HP or damage to a familiar of the final fight's plan with a free feed slot. ");
		if (unseen.Count > 0)
		{
			why += Loc.Say($"Feed slots of {string.Join(", ", unseen)} not seen in this run yet: one each assumed. ");
		}

		CrucibleFeedNote = why + CrucibleRoute.CampsiteAfterShop() switch
		{
			false => Loc.Say("No campsite can come before the final fight: the feed lasts into it."),
			true => Loc.Say("A campsite can still come: a fed familiar that rests there loses its feed (RSR rests a fed one only where its next use could fell it; Lily Simular keeps it)."),
			_ => Loc.Say("Where this shop stands on the board is not known: a fed familiar that rests at a later campsite loses its feed."),
		};
	}

	/// <summary>
	/// Returns the text for whom a feed goes to: the healer or protector it gains most for, another familiar only where
	/// none of them gains, then the one whose damage it raises most; or why it goes to none.
	/// </summary>
	internal static Phrase FeedTargetText(ushort item)
	{
		if (!CrucibleFeedTable.TryGetValue(item, out var feed))
		{
			return Loc.Say($"Feeding: item {item} is not a feed RSR reads.");
		}

		var name = ClientItemName(item, feed.Name);
		if (FinalTeam.Count == 0)
		{
			return Loc.Say($"Feed {name}: no final-fight plan yet.");
		}

		var context = ReadFeedContext();
		var offer = new List<(int Row, ushort Item, int Price)> { (0, item, 0) };
		var none = new HashSet<int>();
		var slots = new Dictionary<BeastmasterPet, (int Free, List<CrucibleFeed> Eaten, bool Known, FeedSlots Slots)>();
		var open = 0;
		foreach (var pet in FeedOrder())
		{
			slots[pet] = SlotsOf(pet);
			open += slots[pet].Free;
		}

		// A662: the rule of the shop's list - its healers and protectors first, where it gains most.
		foreach (var damageOnly in (bool[])[false, true])
		{
			if (NextFeed(offer, none, slots, context, damageOnly) is { } next)
			{
				var (pet, fit) = next;
				var held = slots[pet];
				var effect = fit.Gain > 0f ? FeedEffect(fit.Gain, fit.Bare, pet, context) : Loc.Say($"damage +{FeedGain(feed):P0}, no HP");
				return Loc.Say($"Feed {name}: give it to {Shown(pet, context)} ({FinalRole(pet)}; {effect}; {FeedSlotWords(held.Known, held.Slots, held.Free)}).");
			}
		}

		return open == 0
			? Loc.Say($"Feed {name}: every familiar of the final fight's plan has its feed slots filled.")
			: Loc.Say($"Feed {name}: it adds no HP or counted damage to a familiar of the final fight's plan with a free feed slot.");
	}

	/// <summary>
	/// Reads every familiar feed from the English XBMItem sheet: stat changes as shares, HP restored, self-harm,
	/// special effects and the kins it suits. Reductions of damage taken count as positive; empty when a sheet is
	/// missing.
	/// </summary>
	private static Dictionary<ushort, CrucibleFeed> ReadCrucibleFeed()
	{
		var feeds = new Dictionary<ushort, CrucibleFeed>();
		var sheet = Svc.Data.GetExcelSheet<Lumina.Excel.Sheets.XBMItem>(ClientLanguage.English);
		var kinds = Svc.Data.GetExcelSheet<Lumina.Excel.Sheets.XBMItemType>(ClientLanguage.English);
		if (sheet == null || kinds == null)
		{
			return feeds;
		}

		var feedKind = uint.MaxValue;
		foreach (var kind in kinds)
		{
			if (kind.Unknown0.ToString() == "Feed")
			{
				feedKind = kind.RowId;
			}
		}

		foreach (var row in sheet)
		{
			if (row.Unknown13 != feedKind)
			{
				continue;
			}

			var text = row.Unknown3.ToString();
			float maxHp = 0f, taken = 0f, physical = 0f, magic = 0f, evasion = 0f, damage = 0f;
			float physicalDealt = 0f, magicDealt = 0f, crit = 0f, haste = 0f;
			foreach (Match stat in GearStat.Matches(text))
			{
				var share = Percent(stat.Groups["share"].Value) * (stat.Groups["sign"].Value == "-" ? -1f : 1f);
				switch (stat.Groups["stat"].Value)
				{
					case "Maximum HP": maxHp += share; break;
					case "Damage Taken": taken -= share; break;
					case "Physical Vulnerability": physical -= share; break;
					case "Magic Vulnerability": magic -= share; break;
					case "Evasion": evasion += share; break;

					// A830: whole words only - "Physical Damage Dealt +25%" (Egg Simular) is no "Damage Dealt".
					case "Damage Dealt": damage += share; break;
					case "Physical Damage Dealt": physicalDealt += share; break;
					case "Magic Damage Dealt": magicDealt += share; break;
					case "Critical Hit Rate": crit += share; break;
					case "Haste": haste += share; break;
					default: break;
				}
			}

			var kins = new HashSet<string>();
			if (FeedKins.Match(text) is { Success: true } suits)
			{
				foreach (var part in suits.Groups["kins"].Value.Replace(" and ", ",", StringComparison.Ordinal).Split(','))
				{
					var kin = part.Trim().TrimEnd('.').Trim();
					if (kin.Length > 0)
					{
						_ = kins.Add(kin.ToLowerInvariant());
					}
				}
			}

			feeds[(ushort)row.RowId] = new CrucibleFeed(row.Unknown2.ToString(), maxHp, taken, physical, magic, evasion,
				FeedRestore.Match(text) is { Success: true } restore ? Percent(restore.Groups["share"].Value) : 0f, damage,
				GearSelfHarm.IsMatch(text) || text.Contains("on self", StringComparison.Ordinal),
				text.Contains(FeedPreservesText, StringComparison.Ordinal), kins,
				text.Contains(FeedFillsAtRestText, StringComparison.Ordinal), physicalDealt, magicDealt, crit, haste);
		}

		return feeds;

		static float Percent(string digits)
		{
			_ = float.TryParse(digits, NumberStyles.Integer, CultureInfo.InvariantCulture, out var percent);
			return percent / 100f;
		}
	}

	private static Dictionary<ushort, CrucibleGear> CrucibleGearTable => _crucibleGear ??= ReadCrucibleGear();

	/// <summary>
	/// Reads every piece of beast gear from the English XBMItem sheet: stat changes as shares, resisted ailments,
	/// revival, statuses granted on events and other effects. Reductions of damage taken count as positive; empty when
	/// a sheet is missing.
	/// </summary>
	private static Dictionary<ushort, CrucibleGear> ReadCrucibleGear()
	{
		var gear = new Dictionary<ushort, CrucibleGear>();
		var sheet = Svc.Data.GetExcelSheet<Lumina.Excel.Sheets.XBMItem>(ClientLanguage.English);
		var kinds = Svc.Data.GetExcelSheet<Lumina.Excel.Sheets.XBMItemType>(ClientLanguage.English);
		if (sheet == null || kinds == null)
		{
			return gear;
		}

		// The kind of an item is its XBMItemType (Lumina's Unknown13): beast gear by the English name of that row.
		var gearKind = uint.MaxValue;
		foreach (var kind in kinds)
		{
			if (kind.Unknown0.ToString() == "Beast Gear")
			{
				gearKind = kind.RowId;
			}
		}

		foreach (var row in sheet)
		{
			if (row.Unknown13 != gearKind)
			{
				continue;
			}

			var text = row.Unknown3.ToString();
			float maxHp = 0f, taken = 0f, physical = 0f, magic = 0f, evasion = 0f, movement = 0f, slow = 0f;
			float dealt = 0f, physicalDealt = 0f, magicDealt = 0f, crit = 0f, haste = 0f;
			foreach (Match stat in GearStat.Matches(text))
			{
				var share = Percent(stat.Groups["share"].Value) * (stat.Groups["sign"].Value == "-" ? -1f : 1f);
				switch (stat.Groups["stat"].Value)
				{
					case "Maximum HP": maxHp += share; break;
					case "Damage Taken": taken -= share; break;
					case "Physical Vulnerability": physical -= share; break;
					case "Magic Vulnerability": magic -= share; break;
					case "Evasion": evasion += share; break;
					case "Movement Speed": movement += share; break;
					case "Damage Dealt": dealt += share; break;
					case "Physical Damage Dealt": physicalDealt += share; break;
					case "Magic Damage Dealt": magicDealt += share; break;
					case "Critical Hit Rate": crit += share; break;
					case "Haste": haste += share; break;
					default: slow += share; break;
				}
			}

			var resists = new List<string>();
			foreach (Match resist in GearResists.Matches(text))
			{
				resists.Add(resist.Groups["ailment"].Value);
			}

			var kill = GearKillStack.Match(text);
			var absorb = ReadAbsorb(text);
			var procs = ReadProcs(text);
			gear[(ushort)row.RowId] = new CrucibleGear(row.Unknown2.ToString(), maxHp, taken, physical, magic, evasion, movement, slow,
				GearRecovery.Match(text) is { Success: true } recovery ? Percent(recovery.Groups["share"].Value) : 0f,
				GearCuring.Match(text) is { Success: true } curing ? Percent(curing.Groups["share"].Value) : 0f,
				text.StartsWith("Revives beastmaster upon KO", StringComparison.Ordinal), GearSelfHarm.IsMatch(text), resists,
				GearRestItem.Match(text) is { Success: true } restItem ? restItem.Groups["item"].Value : string.Empty,
				GearEscape.Match(text) is { Success: true } escape ? Percent(escape.Groups["chance"].Value) : 0f,
				GearTreasureItems.Match(text) is { Success: true } more ? CountOf(more.Groups["count"].Value) : 0,
				kill.Success ? kill.Groups["status"].Value : string.Empty,
				kill.Success ? Percent(kill.Groups["share"].Value) : 0f,
				kill.Success ? CountOf(kill.Groups["max"].Value) : 0,
				dealt, physicalDealt, magicDealt, crit, haste, text.Contains(AlsoFamiliarText, StringComparison.Ordinal),
				ReadBlockStrength(text), absorb.Chance, absorb.Aspect, procs.Count > 0 ? procs : null,
				PotencyOf(GearAutoAdd, text), PotencyOf(GearCounter, text), ShareOf(GearLootRate, text), ShareOf(GearTokenRate, text),
				ShareOf(GearTPAccumulation, text), ShareOf(GearTPRecover, text), ShareOf(GearRapidRecast, text), PotencyOf(GearCritPower, text));
		}

		return gear;

		static float Percent(string digits)
		{
			_ = float.TryParse(digits, NumberStyles.Integer, CultureInfo.InvariantCulture, out var percent);
			return percent / 100f;
		}

		// A671: a count as the text writes it ("two"), by the words the item texts use (CountWords).
		static int CountOf(string count)
		{
			return int.TryParse(count, NumberStyles.None, CultureInfo.InvariantCulture, out var number) ? number
				: Math.Max(Array.IndexOf(CountWords, count), 0);
		}
	}
}
