using RotationSolver.Rotations.Limited.Beastmaster;
using Dalamud.Game;
using ECommons.DalamudServices;
using ECommons.GameHelpers;
using EffectEntry = ECommons.Hooks.ActionEffectTypes.EffectEntry;
using FFXIVClientStructs.FFXIV.Client.UI.Agent;
namespace RotationSolver.Engine.Helpers;

/// <summary>
/// The Crucible of the Unbroken as the game's sheets and the player's hits show it (concept 21, "Crucible of the Unbroken",
/// stage 1, A548, A549): the enemies of each fight with their weakness and stats, the fight in progress, the weakness each
/// action hits, and how much more a hit on a weakness deals - measured, since no source states it.
/// </summary>
/// <remarks>
/// <para>XBMBattleDetail has one row per fight and a subrow per enemy. EXDSchema (branch latest, 05.11.2026) orders its
/// columns Name, Icon, Action1, Action2, Resist, Strength, Intelligence, PhysResistance, MagResistance, Constitution,
/// Weakness; the built Lumina reads them as Unknown0 to Unknown10 (its named Experimental sheet is marked provisional). The
/// line on entering a board shows a probe.</para>
///
/// <para>Recognition only: the rules that read it - K2 holding a horn, B3 valuing a Trick, K3 ordering the targets - decide
/// what a figure is worth.</para>
/// </remarks>
internal static partial class CrucibleBoard
{
	/// <summary>
	/// One enemy of a fight: its name as the game's objects carry it, its weakness, its sheet ratings - strength and
	/// intelligence, and its physical and magic resistance grades (A582) -, its row of BNpcResist (K5, A589) and the
	/// elements of the actions the sheet names (K5, A1242).
	/// </summary>
	internal readonly record struct Enemy(uint NameId, uint Weakness, byte Strength, byte Intelligence, byte PhysResistance,
		byte MagResistance, uint Resist = 0, byte Elements = 0);

	/// <summary>
	/// The statuses BNpcResist states a resistance to, in its order (EXDSchema latest, 05.11.2026: ResistsSlow to
	/// ResistsDeath; the built Lumina reads them as Unknown0 to Unknown10). XBMPet's InflictsSlow to InflictsDeath use the
	/// same order (concept 21, K5, A589).
	/// </summary>
	internal enum Ailment
	{
		Slow,
		Petrify,
		Paralysis,
		Interrupt,
		Blind,
		Poison,
		Stun,
		Sleep,
		Bind,
		Heavy,
		Death,
	}

	/// <summary>
	/// K5 (A589): whether the enemy with <paramref name="nameId"/> in the fight in progress resists <paramref name="ailment"/>
	/// by the sheet. Null when the fight does not list it: then what the fight teaches (the learned stun immunity) decides
	/// alone.
	/// </summary>
	internal static bool? Resists(uint nameId, Ailment ailment)
	{
		return EnemyOf(nameId) is { } enemy ? Resists(enemy, ailment) : null;
	}

	/// <summary>
	/// K5 (A589): whether <paramref name="enemy"/> resists <paramref name="ailment"/> by its BNpcResist row. Null when the
	/// row cannot be read.
	/// </summary>
	internal static bool? Resists(Enemy enemy, Ailment ailment)
	{
		if (enemy.Resist == 0
			|| Svc.Data.GetExcelSheet<Lumina.Excel.Sheets.BNpcResist>()?.GetRowOrDefault(enemy.Resist) is not { } row)
		{
			return null;
		}

		return ailment switch
		{
			Ailment.Slow => row.Unknown0,
			Ailment.Petrify => row.Unknown1,
			Ailment.Paralysis => row.Unknown2,
			Ailment.Interrupt => row.Unknown3,
			Ailment.Blind => row.Unknown4,
			Ailment.Poison => row.Unknown5,
			Ailment.Stun => row.Unknown6,
			Ailment.Sleep => row.Unknown7,
			Ailment.Bind => row.Unknown8,
			Ailment.Heavy => row.Unknown9,
			Ailment.Death => row.Unknown10,
			_ => null,
		};
	}

	private static List<(uint Row, Enemy[] Enemies)>? _fights;
	private static readonly Dictionary<uint, string> _elementNames = [];

	// K8 (A553): the final fight of each board, and per fight the dangerous statuses its enemies' actions inflict.
	private static readonly HashSet<uint> _finalFights = [];
	private static readonly Dictionary<uint, List<uint>> _boardFights = [];
	private static readonly Dictionary<uint, HashSet<uint>> _fightAilments = [];

	// K8, rule 8 (A570): per fight the statuses its enemies' actions inflict that cost safety - the dangerous ones above, and
	// those that prevent actions only sometimes (Paralysis) or deal damage over time (Poison).
	private static readonly Dictionary<uint, HashSet<uint>> _fightHarms = [];
	private static readonly Dictionary<uint, HashSet<uint>> _actionElements = [];

	private static uint _fight;
	private static int _run;
	private static Enemy[] _enemies = [];
	private static readonly HashSet<uint> _atStart = [];
	private static readonly HashSet<uint> _present = [];
	private static readonly HashSet<uint> _seen = [];
	private static uint _tracedArea;

	// K1 (A549, A582): damage per potency of the player's and his familiars' hits on an enemy of the fight, kept apart for
	// hits on its weakness and on anything else, per action and resistance grade of the enemies hit (physical for slashing,
	// piercing and blunt hits, else magic), in this area; and in this fight the damage of that side in all, and of the hits
	// on each weakness.
	/// <summary>
	/// Holds the sums of damage per potency of the player's and his familiars' hits, with their number, kept apart for
	/// hits on the enemy's weakness and on anything else; one such record per action and resistance grade in this area.
	/// </summary>
	private readonly record struct Sums(double Weak, int WeakHits, double Other, int OtherHits);

	// A582: the effect entry's second parameter carries the hit's aspect in its upper half and its attack type in its lower
	// (ECommons EffectEntry.AttackType; the third byte of ACT's effect flags) - the game's layout of a hit, not a tuned value.
	private const int AspectShift = 4;

	// A582: the weakness bonus measured in 18 pairs of enemies of one resistance grade on the
	// first board, weighted 1.271 -, held against what this board
	// measures. From measurement, not a game value.
	internal const float WeaknessBonusStart = 0.27f;

	// A1250: the pairs the start value weighs against the board's own. A session with few pairs measured 9 to 27 %, those with
	// many 24 to 33 %; with 50 a session's value misses the others' by 3 points instead of 8.
	private const int WeaknessStartPairs = 50;
	private static readonly Dictionary<byte, HashSet<uint>> _hitElements = [];

	// A586: the familiars' damage by source since RSR loaded - auto-attack, Trick, Tempered Release, the rest (Parting Blow's
	// Aetheric Burst) -, and the shares measured on the first board (74,200 damage of all familiars: 32, 18, 19 and 32 %)
	// until every source has hit.
	private static double _familiarAuto, _familiarTrick, _familiarRelease, _familiarOther;
	private static readonly (float Auto, float Trick, float Release, float Parting) FamiliarSharesFallback = (0.32f, 0.18f, 0.19f, 0.32f);
	private static readonly Dictionary<uint, HashSet<uint>> _actionElementsSeen = [];

	/// <summary>K10 shop (A570): what one fight cost the player - damage by how it meets his defences - and what he healed himself.</summary>
	internal readonly record struct FightLoad(double Physical, double Magic, double Other, double Healed)
	{
		/// <summary>All the damage of the fight.</summary>
		internal double Damage => Physical + Magic + Other;
	}

	private static readonly Dictionary<(uint Action, bool Physical, byte Grade), Sums> _perPotency = [];

	// A672: the most HP each enemy kind (name) was seen with, over the session; the damage per potency of the player's damage
	// items in this area.
	private static readonly Dictionary<uint, uint> _maxHpSeen = [];
	private static (double Sum, int Hits) _itemPerPotency;
	private static uint _itemMeasuredIn;
	private static uint _measuredIn;
	private static double _ownDamage;

	// A830: the player's own damage on the enemies since RSR loaded - all of it and its physical and magic parts by the attack
	// type of each hit -, and per action his critical and his plain hits, for his share of the team's damage and what a
	// critical hit adds. As measured in 26 Crucible logs 67 % of the team's damage was the player's, and
	// until measured a critical hit deals 1.42 times a plain one - from measurement, not game values.
	private static double _playerDamage, _playerPhysical, _playerMagic;
	private static uint _largestOwnHit;
	private static uint _largestHitArea;

	/// <summary>
	/// K12 (A1217): the most damage one of the player's hits dealt one enemy in this area (a board), critical and direct
	/// hits included; 0 before a hit here.
	/// </summary>
	internal static uint LargestOwnHit => _largestHitArea == DataCenter.TerritoryID ? _largestOwnHit : 0u;

	// Review A830: the familiars' damage by its kind, and the player's damage taken in all and from enemy auto-attacks - the
	// one part of his load a faster team provably shortens - since RSR loaded.
	private static double _familiarPhysical, _familiarMagic, _takenAll, _takenAuto;
	private static readonly Dictionary<uint, (double Crit, int Crits, double Plain, int Plains)> _critByAction = [];
	private const float PlayerShareStart = 0.67f;
	private const float CritGainFallback = 0.42f;

	// A1248: the share of the player's damage taken that came from enemy auto-attacks, over 26 Crucible logs (146,433 of
	// 363,708) - from measurement, not a game value.
	private const float AutoTakenStart = 0.40f;

	// A1248: the fights the two shares measured in the logs weigh against the player's own. Over 12 sessions this foretold the
	// rest of a session better than the own fights alone, which swing from 0 to 100 % after a first fight.
	private const int ShareStartFights = 8;

	// The game's mark of a critical hit in an effect's first parameter (ACT's effect flags 0x2000, measured 15.11.2026).
	private const byte CriticalHitMark = 0x20;
	private static readonly Dictionary<uint, double> _ownDamageByElement = [];
	private static bool _bonusTraced;

	// K10 shop (A569, A570): the load of each fight on the player - the damage he took by how it meets his defences, and
	// his own healing on himself - in this area and over every board since RSR loaded; and the fights between campsites.
	private static FightLoad _fightLoad;
	private static uint _areaLoadsIn;
	private static (int Fights, FightLoad Sum, FightLoad Heaviest) _areaLoads;
	private static (int Fights, FightLoad Sum, FightLoad Heaviest) _allLoads;
	private static int _stretchFights;
	// A1222: of the fights between campsites, those on enemy spaces - the ones a piece offering escape works on.
	private static int _stretchEnemySpaces;
	private static (int Stretches, int Fights, int EnemySpaces) _stretches;

	// A668: the hits on the player in the fight in progress - seconds since its first hit, damage, kind -, and those of the
	// heaviest fight in this area and over every board, kept with the loads above, for the share a protection catches.
	private static readonly List<Hit> _fightHits = [];
	private static DateTime _fightFirstHit;
	private static List<Hit> _areaHeaviestHits = [];
	private static List<Hit> _allHeaviestHits = [];

	/// <summary>A668: how a hit on the player meets his defences, by the attack type of its action.</summary>
	internal enum HitKind : byte
	{
		Physical,
		Magic,
		Other,
	}

	/// <summary>A668: a hit on the player in a fight - seconds since its first hit, damage, kind; A1016: whether he blocked it,
	/// and its aspect (<see cref="Aspect"/>).</summary>
	internal readonly record struct Hit(double At, float Amount, HitKind Kind, bool Blocked = false, byte Aspect = 0);

	// A1016 (concept 21, "Wirkungen außerhalb der Skala"): the hits on the player since RSR loaded that landed and those he
	// blocked; per action the damage of its plain hits; the cut of each blocked hit against them per point of block strength
	// worn; the damage per aspect. Until measured, 19 Crucible ACT logs (2549 hits on the player): 28 % of
	// the hits blocked, a block cut 21 % without block strength - fallbacks from measurement, not game values.
	private static int _hitsLanded, _hitsBlocked;
	private static (double Sum, int Blocks) _blockCuts;
	private static readonly Dictionary<byte, double> _takenByAspect = [];
	private static double _takenAspected;
	private const float BlockShareFallback = 0.28f;
	private const float BlockCutFallback = 0.21f;
	private const int PlainHitsForCut = 3;
	private const int BlocksMeasured = 10;

	// A1019: the familiars felled since RSR loaded, against the fights ended. Until ten fights, as measured in 223 fights on
	// the boards: 8 falls - a fallback from measurement, not a game value.
	private static int _familiarFalls;
	private const float FallsPerFightFallback = 8f / 223f;
	private const int FightsForFalls = 10;

	/// <summary>A1019: a familiar fell in its use.</summary>
	internal static void RecordFamiliarFall()
	{
		_familiarFalls++;

		// A1062: and the run's own count, for its record.
		_runFalls++;
	}

	/// <summary>
	/// Returns the familiar falls per ended fight since RSR loaded (A1019), a familiar's every fall counted, so two in
	/// one fight count twice; measured after ten fights, else the fallback of 8 in 223.
	/// </summary>
	internal static float FallsPerFight => _allLoads.Fights >= FightsForFalls ? _familiarFalls / (float)_allLoads.Fights : FallsPerFightFallback;

	/// <summary>A1019: what <see cref="FallsPerFight"/> stands on, for the shop's line.</summary>
	internal static Phrase FallsMeasured => _allLoads.Fights >= FightsForFalls
		? Loc.Say($"{_familiarFalls} in {_allLoads.Fights} fights since RSR loaded")
		: Loc.Say("until RSR has seen enough fights: 8 in 223 logged");

	/// <summary>A1016: the block strength the gear worn adds (0.5 for +50 %), set where the gear held is read.</summary>
	internal static float WornBlockStrength { get; set; }

	/// <summary>A1016: the share of the hits that landed on the player he blocked - measured after ten blocks, else the fallback.</summary>
	internal static float BlockShare => _hitsBlocked >= BlocksMeasured ? _hitsBlocked / (float)_hitsLanded : BlockShareFallback;

	/// <summary>A1016: what a block takes off a hit per (1 + block strength) - measured after ten blocks, else the fallback.</summary>
	internal static float BlockCut => _blockCuts.Blocks >= BlocksMeasured ? (float)(_blockCuts.Sum / _blockCuts.Blocks) : BlockCutFallback;

	/// <summary>A1016: the aspect of a hit, the upper half of its second parameter (A582).</summary>
	internal static byte AspectOf(ECommons.Hooks.ActionEffectTypes.EffectEntry entry) => (byte)(entry.param1 >> AspectShift);

	/// <summary>A1016: the share of the player's damage taken that came with <paramref name="aspect"/>; 0 before any.</summary>
	internal static float AspectShare(byte aspect)
		=> _takenAspected > 0d && _takenByAspect.TryGetValue(aspect, out var taken) ? (float)(taken / _takenAspected) : 0f;

	/// <summary>A1016: the hits of the heaviest fight - in this area, else over every board, as <see cref="Loads"/>.</summary>
	internal static IReadOnlyList<Hit> HeaviestHits
		=> _areaLoadsIn == DataCenter.TerritoryID && _areaLoads.Fights > 0 ? _areaHeaviestHits : _allHeaviestHits;

	private static List<(uint Row, Enemy[] Enemies)> Fights => _fights ??= Read();

	/// <summary>The fight in progress: its XBMBattleDetail row, 0 while none is told.</summary>
	internal static uint Fight => _fight;

	/// <summary>
	/// The run on a board (A662): counted up each time the player enters one. A new run on the same board is the same area,
	/// so what holds for one run - the gear worn, the feed eaten - is kept by run, not by area.
	/// </summary>
	internal static int Run => _run;

	/// <summary>K15 (A829): the fights ended in the run on the board - what the tokens between two shops were earned in.</summary>
	internal static int RunFights => _runFights;

	private static int _runFights;

	// A661: the unit of the learned loads per fight (CrucibleFightLoads.json) - whole percent of the player's maximum HP, as
	// the window shows them; a choice of unit, not a figure of the game.
	internal const int PercentScale = 100;

	/// <summary>
	/// Returns the heaviest damage the player took in battle (an XBMBattleDetail row) as a share of his maximum HP
	/// without his Crucible gear (K10 Campsite): over the runs at or below the team's rank where two or more stand
	/// there, else over every session; null before it was measured.
	/// </summary>
	internal static float? BattleLoad(uint battle)
	{
		return LearnedLoad(battle);
	}

	/// <summary>
	/// K8 step 13 (A676): what the fight in progress can still cost the player - its learned load less what it cost him so
	/// far, both as a share of his maximum HP without his gear; null while the fight has no learned load, and once it cost
	/// him more than that: then it is heavier than any before, and what is left is unknown.
	/// </summary>
	internal static float? LoadLeft()
	{
		if (_fight == 0 || LearnedLoad(_fight) is not { } load || Player.Object is not { MaxHp: > 0u } player)
		{
			return null;
		}

		var left = load - BareShare(_fightLoad, player.MaxHp);
		return left > 0f ? left : null;
	}

	// A661: a fight's damage taken back to the player without his gear - his maximum HP, the damage he takes, his physical
	// and magic vulnerability and evasion, as the shop weighs them. A1221: without what the gear nullifies, which the load
	// holds already.
	private static float BareShare(FightLoad load, uint maxHp)
	{
		var (hp, taken, physical, magic) = Rotations.Limited.Beastmaster.BeastmasterRotation.WornFactors(true);
		var bare = maxHp / Math.Max(hp, float.Epsilon);
		return (float)(((load.Physical / Math.Max(physical, float.Epsilon)) + (load.Magic / Math.Max(magic, float.Epsilon))
			+ load.Other) / Math.Max(taken, float.Epsilon) / bare);
	}

	private static uint _fightStartHp;

	/// <summary>The share of the player's HP the fight in progress was entered with; null outside one.</summary>
	internal static float? FightEntryHp => _fightStartHp > 0 && Player.Object is { MaxHp: > 0u } player
		? Math.Min(1f, _fightStartHp / (float)player.MaxHp)
		: null;

	// A1022 (concept 21, "Wirkungen außerhalb der Skala", stage 2): when the fight in progress was told; the seconds of the
	// fights ended since RSR loaded and how many; the player's critical hits and his uses per action in them (one use per
	// action within a GCD, however many it hits).
	private static DateTime _fightToldAt = DateTime.MinValue;
	private static double _foughtSeconds;
	private static int _fightsTimed;
	private static int _playerCrits;
	private static readonly Dictionary<uint, (int Uses, DateTime Last)> _ownUses = [];

	// A1023: the hits on the player he evaded (a Miss), for the statuses granted on an evasion.
	private static int _playerEvades;

	/// <summary>A1023: a hit of an enemy on the player in a fight of the Crucible missed him. Effect handler.</summary>
	internal static void RecordEvaded()
	{
		if (_fight != 0)
		{
			_playerEvades++;
		}
	}

	/// <summary>A1023: the hits the player evaded per second of fight; 0 before a fight was timed.</summary>
	internal static float EvadesPerSecond => _foughtSeconds > 0d ? (float)(_playerEvades / _foughtSeconds) : 0f;

	// A1026 (concept 21, "Wirkungen außerhalb der Skala", stage 4): the player's TP gains in fights by size, each taken back to
	// what it is without the TP accumulation worn; the TP recovered after an Intentional Combo against the recoveries the
	// chance worn let expect; his hits; his crits with critical hit power worn apart from the others. A recovery gives 100
	// TP (measured: every one of ten, 125 with +25 % TP accumulation), and until five are expected the stated chance
	// holds: 10 recoveries over about 70 combos in the ACT logs against 11.4 expected (A1246).
	private static int _tpLast = -1;
	private static DateTime _tpLastAt;
	private static readonly Dictionary<int, int> _tpGains = [];
	private static int _tpRecoveries;
	private static double _tpRecoveriesExpected;
	private static DateTime _comboAt = DateTime.MinValue;
	private static int _playerHits;
	private static readonly Dictionary<uint, (double Crit, int Crits, double Plain, int Plains)> _critPowered = [];
	private static double _critPowerWorn;
	private static int _critPowerCrits;
	internal const int TPRecovered = 100;
	private const double RecoveriesMeasured = 5d;
	private const int PoweredCritsMeasured = 10;

	/// <summary>A1026: the TP accumulation the gear worn adds (0.25 for +25 %), set where the gear held is read.</summary>
	internal static float WornTPAccumulation { get; set; }

	/// <summary>A1026: the chance to recover TP after a combo the gear worn gives.</summary>
	internal static float WornTPRecover { get; set; }

	/// <summary>A1026: the rapid recast the gear worn gives.</summary>
	internal static float WornRapidRecast { get; set; }

	/// <summary>A1026: the critical hit power the gear worn gives, in the points its text states.</summary>
	internal static float WornCritPower { get; set; }

	/// <summary>A1026: the player's TP gauge, every frame on the board - a rise in a fight is a gain, or a recovery.</summary>
	internal static void RecordPlayerTP(int tp)
	{
		var now = DateTime.UtcNow;
		if (_fight != 0 && _tpLast >= 0 && tp > _tpLast && (now - _tpLastAt).TotalSeconds <= DataCenter.DefaultGCDTotal)
		{
			// A recovery is the exact amount with the accumulation worn - Rally's 110 and 180 are not -, within a GCD of an
			// combo, whichever the game reports first; until the combo is seen it counts as a gain.
			var gain = tp - _tpLast;
			var bare = (int)Math.Round(gain / (1d + WornTPAccumulation));
			_tpGains[bare] = _tpGains.GetValueOrDefault(bare) + 1;
			_recoveryLike = gain == RecoveryAmount(WornTPAccumulation) ? (now, bare) : _recoveryLike;
			TakeRecovery();
		}

		_tpLast = tp;
		_tpLastAt = now;
	}

	private static (DateTime At, int Bare) _recoveryLike = (DateTime.MinValue, 0);

	/// <summary>A1026: what a recovery gives with <paramref name="accumulation"/>, rounded down as every TP gain.</summary>
	internal static int RecoveryAmount(float accumulation) => (int)Math.Floor((TPRecovered * (1d + accumulation)) + TPRounding);

	// A1026: a gain of a recovery's size and a combo within a GCD of each other - the gain moves to the recoveries.
	private static void TakeRecovery()
	{
		if (_recoveryLike.At != DateTime.MinValue && _comboAt != DateTime.MinValue
			&& Math.Abs((_recoveryLike.At - _comboAt).TotalSeconds) <= DataCenter.DefaultGCDTotal
			&& _tpGains.GetValueOrDefault(_recoveryLike.Bare) > 0)
		{
			_tpGains[_recoveryLike.Bare]--;
			_tpRecoveries++;
			_recoveryLike = (DateTime.MinValue, 0);
			_comboAt = DateTime.MinValue;
		}
	}

	/// <summary>
	/// A1026: the TP the player gains per second of fight with <paramref name="accumulation"/>, each gain rounded down as the
	/// game does (+5 % leaves 13 and 15 as they are); recoveries apart. 0 before a fight was timed.
	/// </summary>
	internal static float TPGainPerSecond(float accumulation)
	{
		if (_foughtSeconds <= 0d)
		{
			return 0f;
		}

		var sum = 0d;
		foreach (var (size, count) in _tpGains)
		{
			sum += count * Math.Floor((size * (1d + accumulation)) + TPRounding);
		}

		return (float)(sum / _foughtSeconds);
	}

	// A1026: what keeps 15 x 1.2 at 18 against the float's last digit - far below one TP.
	private const double TPRounding = 1e-6;

	/// <summary>A1026: the recoveries seen against those the chance worn let expect - measured after five, else the chance as stated.</summary>
	internal static float TPRecoveryRate => _tpRecoveriesExpected >= RecoveriesMeasured
		? (float)(_tpRecoveries / _tpRecoveriesExpected)
		: 1f;

	/// <summary>A1026: what <see cref="TPRecoveryRate"/> stands on, for the shop's line.</summary>
	internal static Phrase TPRecoveryMeasured => _tpRecoveriesExpected >= RecoveriesMeasured
		? Loc.Say($"{_tpRecoveries} in {_tpRecoveriesExpected:0.0} expected since RSR loaded")
		: Loc.Say("the chance as stated, until five are expected");

	/// <summary>A1026: the share of the player's own hits that were critical; 0 before one.</summary>
	internal static float PlayerCritRate => _playerHits > 0 ? _playerCrits / (float)_playerHits : 0f;

	/// <summary>
	/// A1026: what a point of critical hit power adds to a critical hit's extra damage - the gain with it worn against the gain
	/// without, per point worn; NaN before ten critical hits with it are measured.
	/// </summary>
	internal static float CritPowerPerPoint
	{
		get
		{
			var (powered, poweredWeight) = CritGainOf(_critPowered);
			var (plain, plainWeight) = CritGainOf(_critByAction);
			return _critPowerCrits >= PoweredCritsMeasured && poweredWeight > 0 && plainWeight > 0 && _critPowerWorn > 0d
				? (float)(((powered / poweredWeight) - (plain / plainWeight)) / (_critPowerWorn / _critPowerCrits))
				: float.NaN;
		}
	}

	/// <summary>A1026: the critical hits measured with critical hit power worn, for the shop's line.</summary>
	internal static int CritsWithPower => _critPowerCrits;

	/// <summary>
	/// A1026: the player's abilities with a recast that dealt damage in the fights since RSR loaded - each with its uses per
	/// second and its recast by the sheet, in seconds -, into <paramref name="into"/>.
	/// </summary>
	internal static void AbilityUses(List<(uint Action, float PerSecond, float Recast)> into)
	{
		into.Clear();
		if (_foughtSeconds <= 0d)
		{
			return;
		}

		var sheet = Service.GetSheet<Lumina.Excel.Sheets.Action>();
		foreach (var (action, seen) in _ownUses)
		{
			if (sheet.GetRowOrDefault(action) is { } row && row.GetActionCate() == ActionCate.Ability && row.Recast100ms > 0)
			{
				into.Add((action, (float)(seen.Uses / _foughtSeconds), row.Recast100ms / 10f));
			}
		}
	}

	/// <summary>A1023: the player's auto-attacks per second of fight - his actions the sheet files as auto-attacks.</summary>
	internal static float AutoAttacksPerSecond
	{
		get
		{
			if (_foughtSeconds <= 0d)
			{
				return 0f;
			}

			var sheet = Service.GetSheet<Lumina.Excel.Sheets.Action>();
			var uses = 0;
			foreach (var (action, seen) in _ownUses)
			{
				uses += sheet.GetRowOrDefault(action) is { } row && row.GetActionCate() == ActionCate.Autoattack ? seen.Uses : 0;
			}

			return (float)(uses / _foughtSeconds);
		}
	}

	/// <summary>A1023: the player's own damage per second of fight; 0 before a fight was timed.</summary>
	internal static float PlayerDamagePerSecond => _foughtSeconds > 0d ? (float)(_playerDamage / _foughtSeconds) : 0f;

	/// <summary>A1022: the fights ended and timed since RSR loaded - what the rates below stand on.</summary>
	internal static int FightsTimed => _fightsTimed;

	/// <summary>A1022: the mean length of a fight in seconds, from its telling to its end; 0 before the first.</summary>
	internal static float MeanFightSeconds => _fightsTimed > 0 ? (float)(_foughtSeconds / _fightsTimed) : 0f;

	/// <summary>A1022: the player's critical hits per second of fight; 0 before a fight was timed.</summary>
	internal static float CritsPerSecond => _foughtSeconds > 0d ? (float)(_playerCrits / _foughtSeconds) : 0f;

	/// <summary>A1022: the player's uses of <paramref name="actions"/> per second of fight; 0 before a fight was timed.</summary>
	internal static float UsesPerSecond(uint[] actions)
	{
		if (_foughtSeconds <= 0d)
		{
			return 0f;
		}

		var uses = 0;
		foreach (var action in actions)
		{
			uses += _ownUses.TryGetValue(action, out var seen) ? seen.Uses : 0;
		}

		return (float)(uses / _foughtSeconds);
	}

	/// <summary>A1022: the enemies the fights of <paramref name="board"/> list, on the mean - each must fall for its fight to end.</summary>
	internal static float EnemiesPerFight(uint board)
	{
		var fights = FightsOfBoard(board);
		if (fights.Count == 0)
		{
			return 0f;
		}

		var enemies = 0;
		foreach (var fight in fights)
		{
			enemies += EnemiesOf(fight).Length;
		}

		return enemies / (float)fights.Count;
	}

	private static uint _fightPrevHp;
	private static long _fightLowHp;
	private static long _fightLastHp;
	private static long _fightOwnPending;
	private static long _fightOwnApplied;
	private static DateTime _fightOwnReported = DateTime.MinValue;

	// A706, A709 (K15): the player's HP when the fight is told, and since then his HP without his own healing - items and
	// his actions, taken off the moment his HP rise by it -, the lowest and the last, for the fight's net loss and deepest
	// dip. A familiar's healing stays in.
	private static void FollowPlayerHp()
	{
		if (_fight == 0 || Player.Object is not { MaxHp: > 0u } player)
		{
			_fightStartHp = 0;
			_fightOwnPending = 0;
			_fightOwnApplied = 0;
			return;
		}

		var hp = player.CurrentHp;
		if (_fightStartHp == 0)
		{
			_fightToldAt = DateTime.UtcNow;
			_fightStartHp = Math.Max(1u, hp);
			_fightPrevHp = hp;
			_fightLowHp = hp;
			_fightOwnApplied = 0;
		}

		// A720: what did not show as a rise within a GCD of its report - a hit at the same moment took it - is gone; kept,
		// it took a familiar's later healing for his own.
		if (_fightOwnPending > 0 && (DateTime.UtcNow - _fightOwnReported).TotalSeconds > DataCenter.DefaultGCDTotal)
		{
			_fightOwnPending = 0;
		}

		// His own healing shows as a rise of his HP after its effect was reported; what a full bar cannot take is gone.
		if (hp > _fightPrevHp && _fightOwnPending > 0)
		{
			var own = Math.Min(hp - _fightPrevHp, _fightOwnPending);
			_fightOwnApplied += own;
			_fightOwnPending -= own;
		}

		if (hp >= player.MaxHp)
		{
			_fightOwnPending = 0;
		}

		_fightPrevHp = hp;
		_fightLastHp = hp - _fightOwnApplied;
		_fightLowHp = Math.Min(_fightLowHp, _fightLastHp);
	}

	// A1535: whether a reading may stand as the first one of a fight. A fight the player fell in or left tells only what it cost
	// at least, no more than the HP he entered with; an unmeasured fight counts as heavier than that until a full bar is told.
	private static bool Tells(int percent, bool whole) => whole || percent >= PercentScale;

	// A706, A709 (K15): the fight's net loss (start less end) and its deepest dip below the start, both without his own
	// healing, into the learned heaviest, in whole percent of his HP without gear.
	private static void LearnNetAndDip(bool whole)
	{
		if (_fightStartHp == 0 || Player.Object is not { MaxHp: > 0u } player)
		{
			return;
		}

		var end = player.IsDead ? -_fightOwnApplied : _fightLastHp;
		var net = Math.Max(0L, _fightStartHp - end);
		var dip = Math.Max(0L, _fightStartHp - Math.Min(_fightLowHp, end));
		var netPercent = (int)Math.Ceiling(BareShare(new FightLoad(0d, 0d, net, 0d), player.MaxHp) * PercentScale);
		var dipPercent = (int)Math.Ceiling(BareShare(new FightLoad(0d, 0d, dip, 0d), player.MaxHp) * PercentScale);
		var changed = false;
		var byRank = false;
		lock (OtherConfiguration.CrucibleFightNetGate)
		{
			if (OtherConfiguration.CrucibleFightNet.TryGetValue(_fight, out var knownNet) ? knownNet < netPercent : Tells(netPercent, whole))
			{
				OtherConfiguration.CrucibleFightNet[_fight] = netPercent;
				changed = true;
			}

			var dipKey = _fight * FamiliarKeyStride;
			if (OtherConfiguration.CrucibleFightNet.TryGetValue(dipKey, out var knownDip) ? knownDip < dipPercent : Tells(dipPercent, whole))
			{
				OtherConfiguration.CrucibleFightNet[dipKey] = dipPercent;
				changed = true;
			}

			// A729: and at the team's rank, the run counted with the net loss.
			// A1050: a fight won is a whole reading; a cut one only raises and counts no run (A1535).
			byRank = LearnByRank(OtherConfiguration.CrucibleFightNetByRank, OtherConfiguration.CrucibleRankStore.Net, _fight,
				_teamRank, netPercent, whole, whole);
			byRank |= LearnByRank(OtherConfiguration.CrucibleFightNetByRank, OtherConfiguration.CrucibleRankStore.Net, dipKey,
				_teamRank, dipPercent, false, whole);
		}

		if (changed)
		{
			DefenseTrace.Line($"crucible fight {_fight}: net loss {netPercent} %, deepest dip {dipPercent} % of your HP without gear, "
				+ $"your own healing of {_fightOwnApplied} HP taken off - the heaviest so far stored");
			_ = OtherConfiguration.SaveCrucibleFightNet();
		}

		if (byRank)
		{
			_ = OtherConfiguration.SaveCrucibleFightNetByRank();
		}
	}

	/// <summary>
	/// Returns the most HP the player lost in battle from its start to its end without his own healing, as a share of
	/// his HP without gear (K15): over the runs at or below the team's rank where two or more stand there, else over
	/// all runs; null before it was measured.
	/// </summary>
	internal static float? NetLoad(uint battle)
	{
		lock (OtherConfiguration.CrucibleFightNetGate)
		{
			return ReadByRank(OtherConfiguration.CrucibleFightNet, OtherConfiguration.CrucibleFightNetByRank, battle, _teamRank) is { } percent
				? percent / (float)PercentScale
				: null;
		}
	}

	/// <summary>
	/// Returns the deepest battle took the player below its start without his own healing, as a share of his HP without
	/// gear (K15): at the ranks the net loss is read at where two or more runs stand there, else over all runs; null
	/// before it was measured.
	/// </summary>
	internal static float? DipLoad(uint battle)
	{
		lock (OtherConfiguration.CrucibleFightNetGate)
		{
			// A729: the dip at the ranks the net loss is read at - both from the same runs.
			var dip = _teamRank > 0 && RanksToRead(OtherConfiguration.CrucibleFightNetByRank, battle, _teamRank) is { } ranks
				? HeaviestAt(OtherConfiguration.CrucibleFightNetByRank, battle * FamiliarKeyStride, ranks)
				: null;
			return (dip ?? (OtherConfiguration.CrucibleFightNet.TryGetValue(battle * FamiliarKeyStride, out var percent) ? percent : null))
				is { } read
				? read / (float)PercentScale
				: null;
		}
	}

	/// <summary>
	/// Returns the heaviest damage the player was measured to take in this battle, as a share of his maximum HP without
	/// Crucible gear, read for the team's rank where that is known; null before it was measured.
	/// </summary>
	private static float? LearnedLoad(uint battle)
	{
		lock (OtherConfiguration.CrucibleFightLoadsGate)
		{
			return ReadByRank(OtherConfiguration.CrucibleFightLoads, OtherConfiguration.CrucibleFightLoadsByRank, battle, _teamRank) is { } percent
				? percent / (float)PercentScale
				: null;
		}
	}

	/// <summary>The enemies of the fight in progress, as the sheet lists them.</summary>
	internal static Enemy[] Enemies => _enemies;

	/// <summary>Whether an enemy of this name was here when the fight was told.</summary>
	internal static bool WasThereAtStart(uint nameId) => _atStart.Contains(nameId);

	/// <summary>Whether an enemy of this name is here now.</summary>
	internal static bool IsHere(uint nameId) => _present.Contains(nameId);

	/// <summary>
	/// True while a fight is told and no enemy of this name was seen in it yet - for a name the fight lists: it is
	/// still to come. Does not check that the fight lists it, any other unseen name is true too. One that came and fell
	/// does not come again (A553).
	/// </summary>
	internal static bool IsToCome(uint nameId) => _fight != 0 && !_seen.Contains(nameId);

	// A581: the battle the horn screen named last, until a fight is told - so K2 knows the enemies of a fight at its pull,
	// before combat tells it (on 05.11.2026 the Raptor came against the Seelenlose at the pull, 55 s before the fire-weak adds).
	private static uint _upcoming;

	/// <summary>A581: the battle the horn screen named last, while no fight is told; 0 otherwise.</summary>
	internal static uint Upcoming => _fight == 0 ? _upcoming : 0;

	/// <summary>
	/// A581: whether a living enemy named <paramref name="nameId"/> stands here now - before a fight is told, at its
	/// pull. Read only while the list is built in this frame.
	/// </summary>
	internal static bool PresentNow(uint nameId)
	{
		if (!DataCenter.HostileListLive)
		{
			return false;
		}

		foreach (var hostile in DataCenter.LivingEnemies)
		{
			if (hostile != null && !hostile.IsDead && hostile.NameId == nameId)
			{
				return true;
			}
		}

		return false;
	}

	/// <summary>
	/// Whether the fight in progress is the board's final one, against its boss: subrow 0 of the board's row in
	/// XBMContentBattle (A553). The board's items are lost after the run.
	/// </summary>
	internal static bool IsFinalFight => _fight != 0 && _finalFights.Contains(_fight);

	/// <summary>
	/// The dangerous statuses the enemies of the fight in progress inflict, as the sheet lists their two actions (A553):
	/// detrimental, and taking control from their target (it cannot act or does not act on its own will) or ending in death
	/// by their English effect text. Empty while no fight is told.
	/// </summary>
	internal static IReadOnlyCollection<uint> Ailments => _fight != 0 && _fightAilments.TryGetValue(_fight, out var ailments)
		? ailments
		: [];

	/// <summary>
	/// K10 shop, step 4 (A1255): the statuses the fight in XBMBattleDetail row <paramref name="battleRow"/> inflicts that take
	/// control from their target or end in death - what neither HP nor mitigation covers.
	/// </summary>
	internal static IReadOnlyCollection<uint> DangersOf(uint battleRow)
	{
		_ = Fights;
		return _fightAilments.TryGetValue(battleRow, out var ailments) ? ailments : [];
	}

	/// <summary>
	/// K8, rule 8 (A570): the statuses the fight in XBMBattleDetail row <paramref name="battleRow"/> inflicts that cost safety:
	/// the dangerous ones, and those that prevent actions only sometimes or deal damage over time.
	/// </summary>
	internal static IReadOnlyCollection<uint> HarmsOf(uint battleRow)
	{
		_ = Fights;
		return _fightHarms.TryGetValue(battleRow, out var harms) ? harms : [];
	}

	/// <summary>K10 shop (A569): every fight the sheets list, for when the board is not known.</summary>
	internal static List<uint> AllFights()
	{
		var rows = new List<uint>();
		foreach (var (row, _) in Fights)
		{
			rows.Add(row);
		}

		return rows;
	}

	/// <summary>The enemies the sheet lists for the fight in XBMBattleDetail row <paramref name="battleRow"/>.</summary>
	internal static Enemy[] EnemiesOf(uint battleRow)
	{
		foreach (var (row, enemies) in Fights)
		{
			if (row == battleRow)
			{
				return enemies;
			}
		}

		return [];
	}

	/// <summary>K7 (A563): the fights of a board (XBMContentBattle row = XBMContent row), its final fight first.</summary>
	internal static IReadOnlyList<uint> FightsOfBoard(uint board)
	{
		_ = Fights;
		return _boardFights.TryGetValue(board, out var fights) ? fights : [];
	}

	/// <summary>K7 (A563): how many familiars a board's team holds - XBMContent's TeamSize (EXDSchema latest: after the 33
	/// bonus points and ContentFinderCondition, Lumina's Unknown34); 0 when the row is missing.</summary>
	internal static int TeamSize(uint board)
	{
		return Svc.Data.GetExcelSheet<Lumina.Excel.Sheets.XBMContent>()?.GetRowOrDefault(board) is { } content
			? content.Unknown34
			: 0;
	}

	/// <summary>
	/// K15 (A695): rows of XBMScoreBonus that RSR's rules read; the row is also the index into XBMContent's BonusPoints.
	/// </summary>
	internal enum ScoreBonus : byte
	{
		/// <summary>"Keine Verluste" (No Beast Left Behind): no familiar incapacitated (A1062).</summary>
		NoBeastLeftBehind = 3,

		/// <summary>"In Unterzahl I" (Beast Squad I): a team of the sizes its condition names (6 or 7).</summary>
		SquadI = 4,

		/// <summary>"In Unterzahl II" (Beast Squad II): 4 or 5.</summary>
		SquadII = 5,

		/// <summary>"In Unterzahl III" (Beast Squad III): 1 to 3.</summary>
		SquadIII = 6,

		/// <summary>"Unversehrter Bändiger" (Self-preservation): the player at 100 % HP.</summary>
		SelfPreservation = 7,

		/// <summary>"Unversehrte Bestien" (Selfless): every familiar at 100 % HP.</summary>
		Selfless = 8,

		/// <summary>"Mit leeren Händen" (Nameday Attire): no beast gear acquired (A690).</summary>
		NamedayAttire = 13,

		/// <summary>"Wettrüsten" (Walking Armory): the board ended with at least ten pieces of beast gear (A1011).</summary>
		WalkingArmory = 14,

		/// <summary>"Sparsamkeit" (Economic Ethos): no crucible item used.</summary>
		EconomicEthos = 15,

		/// <summary>"Sammelleidenschaft" (Habitual Hoarder): ten crucible items held.</summary>
		HabitualHoarder = 16,

		/// <summary>"Heilfasten" (Starve the Fever): no familiar fed (A691).</summary>
		StarveTheFever = 17,

		/// <summary>"Geizhals" (Coin Clutcher): no territory token spent (A1011: what the last shop's points weigh against).</summary>
		CoinClutcher = 19,

		/// <summary>"Talerregen" (Rolling in Riches): at least 2,000 territory tokens held (A829).</summary>
		RollingInRiches = 20,

		/// <summary>"Schlaflose Nächte" (Sleepless Survival): no rest at a campsite (A691).</summary>
		SleeplessSurvival = 21,
	}

	private static uint _boardContent;
	private static uint _board;

	/// <summary>K7 (A971): the ContentFinderCondition of the board <paramref name="board"/> (XBMContent row) - BossModReborn's
	/// group of its modules; 0 without the row.</summary>
	internal static uint ContentOf(uint board)
	{
		var sheet = Svc.Data.GetExcelSheet<Lumina.Excel.Sheets.XBMContent>();
		return sheet != null && sheet.TryGetRow(board, out var row) ? (uint)row.Unknown33 : 0;
	}

	/// <summary>
	/// K15 (A695): the XBMContent row of the board the player is on - the row whose ContentFinderCondition is the current
	/// one; 0 outside the Crucible.
	/// </summary>
	internal static uint CurrentBoard
	{
		get
		{
			var content = DataCenter.IsInCrucible ? DataCenter.Territory?.ContentFinderConditionId ?? 0 : 0;
			if (content == _boardContent)
			{
				return _board;
			}

			_boardContent = content;
			_board = 0;
			var sheet = content == 0 ? null : Svc.Data.GetExcelSheet<Lumina.Excel.Sheets.XBMContent>();
			if (sheet != null)
			{
				foreach (var row in sheet)
				{
					if (row.Unknown33 == content)
					{
						_board = row.RowId;
						break;
					}
				}
			}

			return _board;
		}
	}

	/// <summary>
	/// K15 (A695): the points the board the player is on grants for <paramref name="bonus"/> - XBMContent's BonusPoints, one
	/// per XBMScoreBonus row and the sheet's first 33 columns (EXDSchema latest; Lumina's Experimental sheet names them);
	/// 0 where the board grants none, outside the Crucible, or without the row.
	/// </summary>
	internal static int BonusPoints(ScoreBonus bonus) => BonusPoints(CurrentBoard, (uint)bonus);

	/// <summary>
	/// K7 (A807): the points <paramref name="board"/> grants for the XBMScoreBonus row <paramref name="bonusRow"/> - for the
	/// team window, which names its board in the agent while the player stands on none.
	/// </summary>
	internal static int BonusPoints(uint board, uint bonusRow)
	{
#pragma warning disable PendingExcelSchema // the sheet's named BonusPoints; the regular sheet holds them as Unknown0 to Unknown32
		return board != 0
			&& Svc.Data.GetExcelSheet<Lumina.Excel.Sheets.Experimental.XBMContent>()?.GetRowOrDefault(board) is { } row
			&& bonusRow < row.BonusPoints.Count
			? row.BonusPoints[(int)bonusRow]
			: 0;
#pragma warning restore PendingExcelSchema
	}

	// XBMContent's recommended rank is stored two above what the board screen shows: "Take this value subtract 2. It is how
	// the exe is doing it." (EXDSchema latest, XBMContent.RecommendedRank); board 2 stores 8 and shows "Recommended Beast
	// Rank: 6 (Sync from 10)" (Daedalus 74659a6, field note). The game's own definition, not a tuned value (A579).
	private const int RecommendedRankStored = 2;

	/// <summary>
	/// K7 (A579): the beast rank the game recommends for a board - XBMContent's RecommendedRank (Lumina's Unknown35) as the
	/// board screen shows it; 0 when the row is missing.
	/// </summary>
	internal static int RecommendedRank(uint board)
	{
		return Svc.Data.GetExcelSheet<Lumina.Excel.Sheets.XBMContent>()?.GetRowOrDefault(board) is { } content
			? Math.Max(1, content.Unknown35 - RecommendedRankStored)
			: 0;
	}

	/// <summary>
	/// K7 (A579): the highest beast rank - the highest board's sync rank (XBMContent's SyncRank, Lumina's Unknown36: 5, 10,
	/// 15, 20, 25). A familiar there gains nothing more from a run.
	/// </summary>
	internal static int MaxRank
	{
		get
		{
			if (_maxRank > 0)
			{
				return _maxRank;
			}

			var sheet = Svc.Data.GetExcelSheet<Lumina.Excel.Sheets.XBMContent>();
			if (sheet != null)
			{
				foreach (var row in sheet)
				{
					_maxRank = Math.Max(_maxRank, (int)row.Unknown36);
				}
			}

			return _maxRank;
		}
	}

	private static int _maxRank;

	/// <summary>Whether XBMBattleDetail row <paramref name="battleRow"/> is a board's final fight (A553).</summary>
	internal static bool IsFinalBattle(uint battleRow)
	{
		_ = Fights;
		return _finalFights.Contains(battleRow);
	}

	/// <summary>The XBMElement row whose English name is <paramref name="name"/>, ignoring case; 0 when none is.</summary>
	internal static uint ElementNamed(string name)
	{
		_ = Fights;
		foreach (var (row, element) in _elementNames)
		{
			if (string.Equals(element, name, StringComparison.OrdinalIgnoreCase))
			{
				return row;
			}
		}

		return 0;
	}

	/// <summary>
	/// Reads the Crucible's fights and their enemies from the game sheets, and on the way fills the element names, each
	/// fight's ailments and harms, each board's fights and the final fights. Returns an empty list when the battle
	/// sheet is missing.
	/// </summary>
	private static List<(uint Row, Enemy[] Enemies)> Read()
	{
		var fights = new List<(uint Row, Enemy[] Enemies)>();
		var elements = Svc.Data.GetExcelSheet<Lumina.Excel.Sheets.XBMElement>(ClientLanguage.English);
		if (elements != null)
		{
			foreach (var element in elements)
			{
				var name = element.Unknown0.ToString().Trim();
				if (name.Length > 0)
				{
					_elementNames[element.RowId] = name;
				}
			}
		}

		var sheet = Svc.Data.GetSubrowExcelSheet<Lumina.Excel.Sheets.XBMBattleDetail>();
		if (sheet == null)
		{
			return fights;
		}

		var actions = Svc.Data.GetExcelSheet<Lumina.Excel.Sheets.XBMBattleDetailAction>();
		var statuses = Svc.Data.GetExcelSheet<Lumina.Excel.Sheets.Status>(ClientLanguage.English);
		var enemies = new List<Enemy>();
		foreach (var row in sheet)
		{
			enemies.Clear();
			var ailments = new HashSet<uint>();
			var harms = new HashSet<uint>();
			foreach (var enemy in row)
			{
				if (enemy.Unknown0 != 0)
				{
					enemies.Add(new Enemy(enemy.Unknown0, enemy.Unknown10, enemy.Unknown5, enemy.Unknown6, enemy.Unknown7,
						enemy.Unknown8, enemy.Unknown4, ElementsOnSheet(actions, enemy.Unknown2, enemy.Unknown3)));
					AddAilment(enemy.Unknown2);
					AddAilment(enemy.Unknown3);
				}
			}

			if (enemies.Count > 0)
			{
				fights.Add((row.RowId, enemies.ToArray()));
				if (ailments.Count > 0)
				{
					_fightAilments[row.RowId] = ailments;
				}

				if (harms.Count > 0)
				{
					_fightHarms[row.RowId] = harms;
				}
			}

			// XBMBattleDetailAction: Action, Status, ActionTarget, ActionEffectType (EXDSchema latest, 05.11.2026).
			void AddAilment(ushort action)
			{
				if (action == 0 || actions?.GetRowOrDefault(action) is not { } detail || detail.Unknown1 == 0
					|| statuses?.GetRowOrDefault(detail.Unknown1) is not { } status)
				{
					return;
				}

				if (IsDangerous(status))
				{
					_ = ailments.Add(detail.Unknown1);
					_ = harms.Add(detail.Unknown1);
				}
				else if (CostsSafety(status))
				{
					_ = harms.Add(detail.Unknown1);
				}
			}
		}

		// XBMContentBattle: one row per board, a subrow per fight naming its XBMBattleDetail row; subrow 0 is the boss.
		var boards = Svc.Data.GetSubrowExcelSheet<Lumina.Excel.Sheets.XBMContentBattle>();
		if (boards != null)
		{
			foreach (var board in boards)
			{
				var ofBoard = new List<uint>();
				foreach (var fight in board)
				{
					if (fight.Unknown0 == 0)
					{
						continue;
					}

					ofBoard.Add(fight.Unknown0);
					if (fight.SubrowId == 0)
					{
						_ = _finalFights.Add(fight.Unknown0);
					}
				}

				_boardFights[board.RowId] = ofBoard;
			}
		}

		return fights;
	}

	// Detrimental, and it takes control from its bearer or its English effect text names death (Doom, Stone Curse).
	private static bool IsDangerous(Lumina.Excel.Sheets.Status status)
	{
		return status.StatusCategory == (byte)StatusCategory.Detrimental
			&& (status.LockActions || status.LockControl
				|| status.Description.ToString().Contains("death", StringComparison.OrdinalIgnoreCase));
	}

	// A570: detrimental, and by its English effect text it prevents actions, if only sometimes (Paralysis: "sometimes
	// preventing the execution of actions"), or deals damage over time (Poison: "causing damage over time"). Blind, which
	// only lowers accuracy, is neither.
	private static bool CostsSafety(Lumina.Excel.Sheets.Status status)
	{
		if (status.StatusCategory != (byte)StatusCategory.Detrimental)
		{
			return false;
		}

		var text = status.Description.ToString();
		return text.Contains("execution of actions", StringComparison.OrdinalIgnoreCase)
			|| text.Contains("damage over time", StringComparison.OrdinalIgnoreCase);
	}

	/// <summary>A718: counted up each time a hit teaches an action's elements anew - for whoever keeps what it read of them.</summary>
	internal static int ElementsLearned { get; private set; }

	/// <summary>
	/// The weakness (XBMElement row) an action hits: once a hit of it was seen in a Crucible fight, what that hit carried
	/// (A582); before, by the action sheet - its element (Fire to Water), else its physical attack type (Slashing, Piercing,
	/// Blunt), matched by the English names; none for an action without either.
	/// </summary>
	internal static HashSet<uint> ElementsOf(uint actionId)
	{
		// A582: what a hit of the action carried, once one was seen - the sheet gives the beastmaster's axes no attack type,
		// though they strike as slashing.
		if (_actionElementsSeen.TryGetValue(actionId, out var seen))
		{
			return seen;
		}

		if (_actionElements.TryGetValue(actionId, out var known))
		{
			return known;
		}

		_ = Fights;
		var hits = new HashSet<uint>();
		if (actionId != 0 && Service.GetSheet<Lumina.Excel.Sheets.Action>()?.GetRowOrDefault(actionId) is { } action)
		{
			var aspect = (Aspect)action.Aspect;
			var name = aspect is >= Aspect.Fire and <= Aspect.Water
				? aspect.ToString()
				: action.AttackType.RowId is >= (uint)AttackType.Slashing and <= (uint)AttackType.Blunt
					? ((AttackType)action.AttackType.RowId).ToString()
					: string.Empty;
			foreach (var (row, element) in _elementNames)
			{
				if (name.Length > 0 && string.Equals(element, name, StringComparison.OrdinalIgnoreCase))
				{
					_ = hits.Add(row);
				}
			}
		}

		_actionElements[actionId] = hits;
		return hits;
	}

	/// <summary>The weakness of an enemy of the fight in progress, 0 when none or not in the fight.</summary>
	internal static uint WeaknessOf(uint nameId)
	{
		foreach (var enemy in _enemies)
		{
			if (enemy.NameId == nameId)
			{
				return enemy.Weakness;
			}
		}

		return 0;
	}

	/// <summary>K4 (A587): whether any of <paramref name="enemies"/> is a kind seen casting interruptibly on a board.</summary>
	internal static bool CastsInterruptibly(Enemy[] enemies)
	{
		lock (OtherConfiguration.InterruptibleKindsGate)
		{
			foreach (var enemy in enemies)
			{
				if (OtherConfiguration.InterruptibleCasterKinds.ContainsKey(enemy.NameId))
				{
					return true;
				}
			}
		}

		return false;
	}

	/// <summary>
	/// K4 (A587, A1215): whether <paramref name="battle"/> (an XBMBattleDetail row) is a fight with an interrupt - an enemy
	/// kind seen casting interruptibly, or one BossModReborn's module names as the caster on its board.
	/// </summary>
	internal static bool CastsInterruptibly(uint battle)
	{
		if (battle == 0)
		{
			return false;
		}

		if (CastsInterruptibly(EnemiesOf(battle)))
		{
			return true;
		}

		RefreshBmrInterrupts();
		return _bmrInterruptBattles.Contains(battle);
	}

	// K4 (A1215): the fights in which BossModReborn names an interruptible caster, from the list they were read from.
	private static IReadOnlyList<BMRCrucibleOpponent>? _bmrInterruptSource;
	private static readonly HashSet<uint> _bmrInterruptBattles = [];
	private static readonly HashSet<uint> _bmrInterruptBefore = [];

	// K4 (A1747): the kinds of those casters.
	private static readonly HashSet<uint> _bmrInterruptKinds = [];

	/// <summary>
	/// K4 (A1747): whether an enemy of the board's fight is in combat whose kind casts interruptibly - seen doing so on a
	/// board, or named by BossModReborn.
	/// </summary>
	internal static bool InterruptibleCasterFights
	{
		get
		{
			if (_fight == 0)
			{
				return false;
			}

			RefreshBmrInterrupts();
			lock (OtherConfiguration.InterruptibleKindsGate)
			{
				foreach (var hostile in DataCenter.AllHostileTargets)
				{
					if (hostile is { IsDead: false } && hostile.InCombat()
						&& (OtherConfiguration.InterruptibleCasterKinds.ContainsKey(hostile.NameId) || _bmrInterruptKinds.Contains(hostile.NameId)))
					{
						return true;
					}
				}
			}

			return false;
		}
	}

	// K4 (A1215): a module that prefers the Soulkin for Soul Crush names its caster in the reason ("Interrupt Demon Piece's
	// Void Paralyze"), else its opponent is the caster ("Interrupt Confound"). The IPC carries names, no kind ids: the
	// opponent is the English BNpcName in title case. A fight of the module's board holds a caster when one of its kinds
	// has that English name - only that board, since names recur across boards.
	private static void RefreshBmrInterrupts()
	{
		var opponents = DataCenter.BMRCrucibleOpponents;
		if (ReferenceEquals(opponents, _bmrInterruptSource))
		{
			return;
		}

		_bmrInterruptSource = opponents;
		_bmrInterruptBefore.Clear();
		_bmrInterruptBefore.UnionWith(_bmrInterruptBattles);
		_bmrInterruptBattles.Clear();
		_bmrInterruptKinds.Clear();
		_ = Fights;
		var names = Svc.Data.GetExcelSheet<Lumina.Excel.Sheets.BNpcName>(ClientLanguage.English);
		foreach (var opponent in opponents)
		{
			string? reason = null;
			foreach (var kinship in opponent.Kinships ?? [])
			{
				if (kinship.Kinship == (int)BeastmasterKinType.Soulkin)
				{
					reason = kinship.Reason ?? string.Empty;
					break;
				}
			}

			if (reason == null)
			{
				continue;
			}

			var namesCaster = reason.Contains("'s", StringComparison.Ordinal);
			foreach (var (board, fights) in _boardFights)
			{
				if (ContentOf(board) != opponent.GroupID)
				{
					continue;
				}

				foreach (var fight in fights)
				{
					foreach (var enemy in EnemiesOf(fight))
					{
						var name = names?.GetRowOrDefault(enemy.NameId)?.Singular.ToString();
						if (!string.IsNullOrEmpty(name)
							&& (namesCaster ? NamesCaster(reason, name) : string.Equals(name, opponent.Opponent, StringComparison.OrdinalIgnoreCase)))
						{
							_ = _bmrInterruptBattles.Add(fight);
							_ = _bmrInterruptKinds.Add(enemy.NameId);
						}
					}
				}
			}
		}

		if (!_bmrInterruptBattles.SetEquals(_bmrInterruptBefore))
		{
			DefenseTrace.Line(_bmrInterruptBattles.Count > 0
				? $"crucible: BossModReborn names an interruptible caster in battles {string.Join(", ", _bmrInterruptBattles)} - each counts as a fight with an interrupt"
				: "crucible: BossModReborn names no interruptible caster - only the kinds seen casting count");
		}
	}

	// K4 (A1215): whether `reason` names `name` as a caster - "<name>'s" at the start of a word, in any case.
	private static bool NamesCaster(string reason, string name)
	{
		var at = 0;
		while ((at = reason.IndexOf(name + "'s", at, StringComparison.OrdinalIgnoreCase)) >= 0)
		{
			if (at == 0 || !char.IsLetter(reason[at - 1]))
			{
				return true;
			}

			at++;
		}

		return false;
	}

	// K4 (A587): the kinds already counted in this fight.
	private static readonly HashSet<uint> _interruptibleNoted = [];
	private static uint _interruptibleFight;

	/// <summary>
	/// K4 (A587): an enemy of the fight casting a spell the game marks interruptible - its kind is stored once per fight,
	/// with a trace line. Called every frame with the frame's hostile list.
	/// </summary>
	internal static void NoteInterruptibleCasts()
	{
		if (_fight == 0 || !DataCenter.HostileListLive)
		{
			return;
		}

		if (_interruptibleFight != _fight)
		{
			_interruptibleFight = _fight;
			_interruptibleNoted.Clear();
		}

		foreach (var hostile in DataCenter.AllHostileTargets)
		{
			if (hostile == null || !hostile.IsCasting || !hostile.IsCastInterruptible || hostile.NameId == 0
				|| !_interruptibleNoted.Add(hostile.NameId))
			{
				continue;
			}

			lock (OtherConfiguration.InterruptibleKindsGate)
			{
				OtherConfiguration.InterruptibleCasterKinds[hostile.NameId] = OtherConfiguration.InterruptibleCasterKinds.GetValueOrDefault(hostile.NameId) + 1;
			}

			_ = OtherConfiguration.SaveInterruptibleCasterKinds();
			DefenseTrace.Line($"crucible: {hostile.Name.TextValue} (kind {hostile.NameId}) casts interruptibly ({hostile.CastActionId}) - stored for the horns and the team");
		}
	}

	/// <summary>
	/// K3 before the first measurement (A549): the larger of the sheet's Strength and Intelligence of an enemy of the fight
	/// in progress, 0 when it is not listed.
	/// </summary>
	internal static float SheetDanger(uint nameId)
	{
		foreach (var enemy in _enemies)
		{
			if (enemy.NameId == nameId)
			{
				return Math.Max(enemy.Strength, enemy.Intelligence);
			}
		}

		return 0f;
	}

	/// <summary>
	/// Follows the Crucible every frame: on entering a board starts a new run and traces whether the sheets were read;
	/// in combat tells which fight is in progress and who is there; out of combat ends the fight and learns from it;
	/// off the board also closes the stretch and the run's record and resets the route.
	/// </summary>
	internal static void Follow()
	{
		FollowKillStacks();
		FollowPlayerHp();
		if (!DataCenter.IsInCrucible)
		{
			EndFight(false);
			EndStretch();

			// A1062: a run left without its final fight's end - fallen or left - into the record as lost.
			CloseRunRecord();
			NoteOutsideBoard();
			_tracedArea = 0;
			_upcoming = 0;
			CrucibleRoute.Reset();
			return;
		}

		var fights = Fights;
		if (_tracedArea != DataCenter.TerritoryID)
		{
			EndFight(false);
			EndStretch();
			CloseRunRecord();
			_run++;
			StartRunRecord(CurrentBoard);
			_runFights = 0;
			_teamRank = 0;
			_petRanks.Clear();
			_useRunCounted.Clear();
			_upcoming = 0;
			CrucibleRoute.Reset();
			_tracedArea = DataCenter.TerritoryID;
			var count = 0;
			foreach (var (_, enemies) in fights)
			{
				count += enemies.Length;
			}

			var probe = fights.Count > 0 ? fights[0].Enemies[0] : default;
			DefenseTrace.Line(fights.Count == 0 || _elementNames.Count == 0
				? "crucible: no fights read from the sheets - the rules reading them stay idle"
				: $"crucible: {fights.Count} fights with {count} enemies read from the sheets, {_elementNames.Count} weaknesses; "
					+ $"first enemy {EnemyName(probe.NameId)}, weak to {ElementName(probe.Weakness)}, strength {probe.Strength}, "
					+ $"intelligence {probe.Intelligence}");
			TraceTeamAndField("entering the board");
			ReadTeamRank();
		}

		FollowHornScreen();
		if (!DataCenter.InCombat)
		{
			EndFight();
			return;
		}

		// Every living enemy: one behind an invulnerability or a kill rule from the start is here, not still to come (A1847).
		_present.Clear();
		foreach (var hostile in DataCenter.LivingEnemies)
		{
			if (hostile != null && !hostile.IsDead && hostile.NameId != 0)
			{
				_ = _present.Add(hostile.NameId);
			}
		}

		if (_fight != 0)
		{
			_seen.UnionWith(_present);
			return;
		}

		if (_present.Count == 0)
		{
			return;
		}

		// The row naming most of the enemies here, the one with the fewest if several do: a row naming all of them wins, and
		// an enemy the sheet does not list (a helper with a name of its own) does not hide the fight.
		var bestOverlap = 0;
		foreach (var (row, enemies) in fights)
		{
			var overlap = 0;
			foreach (var present in _present)
			{
				foreach (var enemy in enemies)
				{
					if (enemy.NameId == present)
					{
						overlap++;
						break;
					}
				}
			}

			if (overlap > bestOverlap || (overlap == bestOverlap && overlap > 0 && enemies.Length < _enemies.Length))
			{
				bestOverlap = overlap;
				_fight = row;
				_enemies = enemies;
				_upcoming = 0;
			}
		}

		if (_fight == 0)
		{
			return;
		}

		_atStart.UnionWith(_present);
		_seen.UnionWith(_present);
		var coming = new List<string>();
		foreach (var enemy in _enemies)
		{
			if (!_atStart.Contains(enemy.NameId))
			{
				coming.Add($"{EnemyName(enemy.NameId)} ({ElementName(enemy.Weakness)})");
			}
		}

		DefenseTrace.Line($"crucible fight {_fight}: {bestOverlap} of {_present.Count} kind(s) here listed, "
			+ (coming.Count == 0 ? "nobody to come" : $"to come: {string.Join(", ", coming)}"));
		TraceTeamAndField($"fight {_fight} told");
	}

	/// <summary>
	/// K11 probe (A556, A561): what the game's agents hold on a board - the team with each familiar's HP and the horns chosen
	/// (<c>AgentXBMPetParty</c>: <c>SelectedPets</c> is the team in screen order with <c>PetCurrentHealth</c> and
	/// <c>PetMaxHealth</c> per position, <c>SelectedPetIds</c> the chosen positions - as Daedalus 74659a6 reads them on the
	/// horn screen, mode 2) and the board's fields (<c>AgentXBMStageDetailList</c>: its battle entries, at horn time the
	/// battle about to start). Written on entering a board, when the horn screen opens, and when a fight is told and over.
	/// Fields only, no calls.
	/// </summary>
	private static unsafe void TraceTeamAndField(string when)
	{
		var team = "no team agent";
		var party = AgentXBMPetParty.Instance();
		if (party != null)
		{
			var pets = party->SelectedPets.AsSpan();
			var current = party->PetCurrentHealth;
			var max = party->PetMaxHealth;
			var members = new List<string>();
			for (var i = 0; i < pets.Length; i++)
			{
				var hp = i < current.Length && i < max.Length ? $" {current[i]}/{max[i]}" : string.Empty;
				members.Add($"{(pets[i].PetId <= byte.MaxValue ? ((Rotations.Limited.Beastmaster.BeastmasterPet)pets[i].PetId).ToString() : "#" + pets[i].PetId)}{hp}");
			}

			var horns = new List<uint>();
			foreach (var chosen in party->SelectedPetIds.AsSpan())
			{
				horns.Add(chosen.PetId);
			}

			team = $"team mode {party->Mode}, content {party->ContentId}, {pets.Length} in the team: {string.Join(", ", members)}; "
				+ $"horn positions {string.Join(" ", horns)}; {party->CandidatePets.Count} candidates";
		}

		var field = "no field agent";
		var stages = AgentXBMStageDetailList.Instance();
		if (stages != null)
		{
			var entries = stages->Entries;
			var stageRows = 0;
			var battles = new List<uint>();
			for (var i = 0; i < entries.Length; i++)
			{
				ref readonly var entry = ref entries[i];
				if (entry.EntryType == BattleEntryKind && entry.BattleDetailId != 0)
				{
					if (!battles.Contains(entry.BattleDetailId))
					{
						battles.Add(entry.BattleDetailId);
					}
				}
				else if (entry.StageEventId != 0 || entry.EntryType != 0)
				{
					stageRows++;
				}
			}

			var selected = new List<int>();
			var selection = stages->EntrySelection;
			for (var i = 0; i < selection.Length; i++)
			{
				if (selection[i] != 0)
				{
					selected.Add(i);
				}
			}

			field = $"field mode {stages->Mode}, content {stages->ContentId}, built {stages->AddonInitState}, {stageRows} stage rows, "
				+ $"battles {string.Join(" ", battles)}, selected {string.Join(" ", selected)}";
		}

		DefenseTrace.Line($"crucible agents ({when}): {team} | {field} | {StateAndConditions()}");
	}

	// A576: whether RSR was on and which of the game's states that turn it off or end its update were set - RSR turned on
	// at the horn screen did not stay on.
	private static string StateAndConditions()
	{
		var flags = new List<string>();
		foreach (var flag in (ReadOnlySpan<Dalamud.Game.ClientState.Conditions.ConditionFlag>)[
			Dalamud.Game.ClientState.Conditions.ConditionFlag.BetweenAreas,
			Dalamud.Game.ClientState.Conditions.ConditionFlag.BetweenAreas51,
			Dalamud.Game.ClientState.Conditions.ConditionFlag.OccupiedInCutSceneEvent,
			Dalamud.Game.ClientState.Conditions.ConditionFlag.WatchingCutscene,
			Dalamud.Game.ClientState.Conditions.ConditionFlag.OccupiedInEvent,
			Dalamud.Game.ClientState.Conditions.ConditionFlag.OccupiedInQuestEvent,
			Dalamud.Game.ClientState.Conditions.ConditionFlag.Occupied])
		{
			if (Svc.Condition[flag])
			{
				flags.Add(flag.ToString());
			}
		}

		return $"RSR {(DataCenter.IsActivated() ? "on" : "off")}, conditions {(flags.Count == 0 ? "none of the blocking ones" : string.Join(" ", flags))}";
	}

	// K4 probe (A557): per target the last action of the player's side on it, the kinds of its entries, and when.
	private static readonly Dictionary<uint, (uint Action, List<byte> Kinds, DateTime At)> _lastOwnAction = [];

	/// <summary>K4 probe (A557): an action of the player's side reached <paramref name="targetId"/>. Effect handler.</summary>
	internal static void RecordOwnAction(uint actionId, uint targetId, List<byte> kinds)
	{
		if (_fight != 0 && targetId != 0)
		{
			_lastOwnAction[targetId] = (actionId, kinds, DateTime.UtcNow);
		}
	}

	/// <summary>
	/// K4 probe (A557): the server stopped the cast of <paramref name="entityId"/> (ActorControl 15). Writes the enemy, the
	/// control's parameters and the last action of the player's side on it, with the kinds of its entries and how long
	/// before - the answer to which familiar action interrupts, which no text states.
	/// </summary>
	internal static void RecordCastStopped(uint entityId, uint p1, uint p2, uint p3, uint p4)
	{
		if (_fight == 0 || Svc.Objects.SearchByEntityId(entityId) is not IBattleChara enemy || !enemy.IsEnemy())
		{
			return;
		}

		var last = _lastOwnAction.TryGetValue(entityId, out var own)
			? $"last own action on it {own.Action} (entry kinds {string.Join(" ", own.Kinds)}) {(DateTime.UtcNow - own.At).TotalSeconds:F2} s before"
			: "no own action on it in this fight";
		DefenseTrace.Line($"crucible: {enemy.Name} stopped its cast (control {p1} {p2} {p3} {p4}); {last}");
	}

	private static uint _hornScreenMode;

	// A561: one probe line when the horn screen (pet-party agent active in mode 2) opens before a battle.
	/// <summary>
	/// Follows the pet-party window: while the horn screen (mode 2) is open keeps the battle it names as the upcoming
	/// one and tells it to the route; when it opens writes one probe line and reads the team's rank; when the campsite
	/// mode opens closes the stretch of fights.
	/// </summary>
	private static unsafe void FollowHornScreen()
	{
		var party = AgentXBMPetParty.Instance();
		var mode = party != null && ((AgentInterface*)party)->IsAgentActive() ? party->Mode : uint.MaxValue;
		if (mode == HornScreenMode && UpcomingBattle() is var battle and not 0)
		{
			_upcoming = battle;
			CrucibleRoute.NoteBattle(battle);
		}

		if (mode != _hornScreenMode)
		{
			_hornScreenMode = mode;
			if (mode == HornScreenMode)
			{
				TraceTeamAndField("horn screen open");
				ReadTeamRank();
			}
			else if (mode == BeastmasterRotation.CampsiteMode)
			{
				// A570: a campsite closes the stretch of fights since the board's entry or the last campsite.
				EndStretch();
			}
		}
	}

	/// <summary>AgentXBMPetParty.Mode 2: the party preview from content - the horn screen before a battle (FFXIVClientStructs
	/// aad0de66).</summary>
	internal const uint HornScreenMode = 2;

	/// <summary>AgentXBMStageDetailList entry kind 3: a battle detail (FFXIVClientStructs aad0de66).</summary>
	internal const uint BattleEntryKind = 3;

	/// <summary>K6 (A562): the battle about to start - the first battle entry of the stage list; 0 when it lists none.</summary>
	internal static unsafe uint UpcomingBattle()
	{
		var stages = AgentXBMStageDetailList.Instance();
		if (stages == null)
		{
			return 0;
		}

		foreach (ref readonly var entry in stages->Entries)
		{
			if (entry.EntryType == BattleEntryKind && entry.BattleDetailId != 0)
			{
				return entry.BattleDetailId;
			}
		}

		return 0;
	}

	private static int _finalOverRun = -1;

	/// <summary>A714: whether the final fight of the run in progress is over - the board is done, nothing after it counts for the run.</summary>
	internal static bool FinalFightOver => _finalOverRun == _run;

	// `onBoard`: the fight ended with the player still on the board (combat over), not by leaving it (A1062).
	/// <summary>
	/// Ends the fight in progress, if any: stores its loads, familiar hits, net loss and dip, after the final fight
	/// also the familiars' loss and the run's record, then clears the fight's state. onBoard: it ended with the player
	/// still on the board (combat over), not by leaving it (A1062); only then, and alive, is it whole.
	/// </summary>
	private static void EndFight(bool onBoard = true)
	{
		if (_fight != 0)
		{
			TraceTeamAndField($"fight {_fight} over");
			var whole = onBoard && Player.Object is { IsDead: false };
			FinishLoad(whole);
			LearnFamiliarHits();
			LearnNetAndDip(whole);
			if (_finalFights.Contains(_fight))
			{
				_finalOverRun = _run;
				_lossFinalOver = true;
				LearnFamiliarLoss();

				// A1062: won only where the final fight ended on the board with the player alive; fallen, or left during it,
				// the run is lost.
				RecordRun(whole);
			}
		}

		_familiarFight.Clear();
		if (_fight != 0)
		{
			_lastFight = _fight;
		}

		_fight = 0;
		_enemies = [];
		_atStart.Clear();
		_present.Clear();
		_seen.Clear();
		_lastOwnAction.Clear();
		_ownDamage = 0d;
		_ownDamageByElement.Clear();
	}

	/// <summary>
	/// Records a hit of the player or a familiar on target in a Crucible fight, by the aspect and attack type its
	/// effect entry carries: every hit into the damage totals, elements seen, most HP and item measures; into the sums
	/// per potency for the weakness bonus only hits of a listed enemy with an element and a fixed potency or an
	/// auto-attack.
	/// </summary>
	internal static void RecordHit(Lumina.Excel.Sheets.Action action, IBattleChara target, EffectEntry entry, uint amount,
		bool byFamiliar = false)
	{
		if (_fight == 0 || amount == 0)
		{
			return;
		}

		if (byFamiliar)
		{
			RecordFamiliarDamage(action, amount);
			_paceHits++;
			if (AttackTypeKind.IsPhysical(entry.AttackType))
			{
				_familiarPhysical += amount;
			}
			else if (AttackTypeKind.IsMagic(entry.AttackType))
			{
				_familiarMagic += amount;
			}
		}
		else
		{
			RecordPlayerDamage(action.RowId, entry, amount);
		}

		var elements = ElementsOfHit(entry);

		// A678: a hit a tome converted measures the tome, and does not teach the elements of its action.
		var converted = MeasureTome(action, target, entry, amount, elements);
		if (!converted && (elements.Count > 0 || _elementNames.Count > 0)
			&& (!_actionElementsSeen.TryGetValue(action.RowId, out var before) || !before.SetEquals(elements)))
		{
			_actionElementsSeen[action.RowId] = elements;
			ElementsLearned++;
		}

		_ownDamage += amount;
		foreach (var element in elements)
		{
			_ownDamageByElement[element] = (_ownDamageByElement.TryGetValue(element, out var dealt) ? dealt : 0d) + amount;
		}

		// A672: the most HP each enemy kind was seen with, and the damage per potency of the player's damage items - their hit
		// is the action of the item's name -, taken back from a hit on a weakness by its bonus; by area, as K1.
		if (target.MaxHp > 0u)
		{
			_maxHpSeen[target.NameId] = Math.Max(_maxHpSeen.TryGetValue(target.NameId, out var seen) ? seen : 0u, target.MaxHp);
		}

		// A677: an item's hit, for whether a kill by an item grants a kill stack.
		if (!byFamiliar && Rotations.Limited.Beastmaster.BeastmasterRotation.ItemPotencyOfAction(action.RowId) > 0f)
		{
			_itemHits[target.GameObjectId] = DateTime.UtcNow;
		}

		if (!byFamiliar && Rotations.Limited.Beastmaster.BeastmasterRotation.ItemPotencyOfAction(action.RowId) is var itemPotency && itemPotency > 0f
			&& EnemyOf(target.NameId) is { } hitEnemy)
		{
			if (_itemMeasuredIn != DataCenter.TerritoryID)
			{
				_itemMeasuredIn = DataCenter.TerritoryID;
				_itemPerPotency = default;
			}

			var weak = hitEnemy.Weakness != 0 && elements.Contains(hitEnemy.Weakness);
			var perItemPotency = amount / (itemPotency * (weak ? 1f + WeaknessBonus : 1f));
			_itemPerPotency = (_itemPerPotency.Sum + perItemPotency, _itemPerPotency.Hits + 1);
		}

		var potency = 1f;
		if (elements.Count == 0 || (action.GetActionCate() != ActionCate.Autoattack
			&& (!ActionTooltip.TryPlainPotency(action.RowId, out potency) || potency <= 0f)))
		{
			return;
		}

		if (_measuredIn != DataCenter.TerritoryID)
		{
			_measuredIn = DataCenter.TerritoryID;
			_perPotency.Clear();
			_bonusTraced = false;
		}

		var enemy = EnemyOf(target.NameId);
		if (enemy is not { } listed)
		{
			return;
		}

		var physical = AttackTypeKind.IsPhysical(entry.AttackType);
		var key = (action.RowId, physical, physical ? listed.PhysResistance : listed.MagResistance);
		var perPotency = amount / (double)potency;
		var sums = _perPotency.TryGetValue(key, out var known) ? known : default;
		sums = listed.Weakness != 0 && elements.Contains(listed.Weakness)
			? sums with { Weak = sums.Weak + perPotency, WeakHits = sums.WeakHits + 1 }
			: sums with { Other = sums.Other + perPotency, OtherHits = sums.OtherHits + 1 };
		_perPotency[key] = sums;

		if (!_bonusTraced && MeasuredWeaknessBonus is { } measured)
		{
			_bonusTraced = true;
			DefenseTrace.Line($"crucible: a hit on a weakness deals {measured.Bonus:P0} more, weighed as {WeaknessBonus:P0}, first measured on action {action.RowId}");
		}
	}

	// K16 (A692, A711): the stride of a fight and a familiar in the learned Crucible files - the fight's XBMBattleDetail row times this stride
	// plus the familiar's pet row; the pet rows of the familiars lie below it (Pet rows 47 to 97). An encoding, not a figure
	// of the game.
	internal const uint FamiliarKeyStride = 1000;

	// A729 (concept 21, "Gelernte Werte und der Rang der Begleiter"): the stride of a rank in the stores by rank - a key of
	// the store it extends times this stride plus the rank. XBMPetParamGrow holds 30 ranks per familiar (subrows 0 to 29), so
	// every rank fits below it; an encoding, not a figure of the game. The largest key it extends, a fight's use loss
	// (UseLossKey), stays within a uint up to fight row 67 with the two slots; XBMBattleDetail ends at row 45.
	internal const uint RankStride = 32;

	// A729: the fewest runs that show a spread - the same threshold as for lowering a layer (concept 13, rule 5, A475). A
	// value by rank stands only on at least as many runs at or below the team's rank; with fewer, the heaviest over all runs.
	private const int SpreadRuns = 2;

	/// <summary>A729: the two values kept per key and rank in the stores by rank but the hits.</summary>
	internal enum RankSlot : uint
	{
		/// <summary>The heaviest value at this rank.</summary>
		Value,

		/// <summary>The runs measured at this rank.</summary>
		Runs,
	}

	private static readonly uint RankSlots = (uint)Enum.GetValues<RankSlot>().Length;

	/// <summary>
	/// A1050: whether a key of a store by rank holds a value, not the runs counted - the revision of the store (concept 13,
	/// "Stufe 7") revises only the values.
	/// </summary>
	internal static bool IsRankValueKey(uint code) => code % RankSlots == (uint)RankSlot.Value;

	// A729: the key of a value or of its runs at a rank in a store by rank; null where it leaves a uint.
	private static uint? RankKey(uint key, int rank, RankSlot slot)
	{
		var wide = ((((ulong)key * RankStride) + (ulong)rank) * RankSlots) + (uint)slot;
		return wide <= uint.MaxValue ? (uint)wide : null;
	}

	/// <summary>
	/// A729: the values of a store by rank as the learned tables show them - the key of the store it extends, the rank, the
	/// value and the runs counted there.
	/// </summary>
	internal static List<(uint Key, int Rank, int Value, int Runs)> ByRankEntries(Dictionary<uint, int> byRank)
	{
		var entries = new List<(uint Key, int Rank, int Value, int Runs)>();
		foreach (var (code, value) in byRank)
		{
			if (code % RankSlots != (uint)RankSlot.Value)
			{
				continue;
			}

			var keyAndRank = code / RankSlots;
			var key = keyAndRank / RankStride;
			var rank = (int)(keyAndRank % RankStride);
			var runs = RankKey(key, rank, RankSlot.Runs) is { } counted ? byRank.GetValueOrDefault(counted) : 0;
			entries.Add((key, rank, value, runs));
		}

		return entries;
	}

	/// <summary>A729: the hit key and the familiar's rank a key of CrucibleFamiliarHitsByRank names.</summary>
	internal static (uint HitKey, int Rank) HitRankOf(uint key) => (key / RankStride, (int)(key % RankStride));

	// A729: the key of a familiar's hit sum at its rank (CrucibleFamiliarHitsByRank).
	private static uint? HitRankKey(uint hitKey, int rank)
	{
		var wide = ((ulong)hitKey * RankStride) + (ulong)rank;
		return wide <= uint.MaxValue ? (uint)wide : null;
	}

	// A729: a value at its rank, and a run counted there. A1050 (concept 13, "Stufe 7"): every reading goes into the store's
	// revision, the lower one too - only it can refute a value of an earlier game version -, and the revision sets and saves
	// the value; clean only for a whole value. Returns whether a run was counted, which the caller saves. The caller holds
	// the store's gate.
	private static bool LearnByRank(Dictionary<uint, int> store, OtherConfiguration.CrucibleRankStore which, uint key, int rank,
		int value, bool countRun, bool clean)
	{
		if (rank <= 0 || RankKey(key, rank, RankSlot.Value) is not { } at || RankKey(key, rank, RankSlot.Runs) is not { } runs)
		{
			return false;
		}

		OtherConfiguration.MeasureCrucibleByRank(which, at, value, clean);
		if (!countRun)
		{
			return false;
		}

		store[runs] = store.GetValueOrDefault(runs) + 1;
		return true;
	}

	// A729: the ranks to read for a team at <rank> - the measured ones at or below it, nearest first, until they count the
	// runs that show a spread; null with fewer, and then the heaviest over all runs holds. The span from the team's rank
	// down to the last one read, without a list (A807: read every frame on the board since the team rank is known).
	// The caller holds the store's gate.
	private static (int Top, int Bottom)? RanksToRead(Dictionary<uint, int> store, uint key, int rank)
	{
		var top = Math.Min(rank, (int)RankStride - 1);
		var runs = 0;
		for (var r = top; r > 0; r--)
		{
			if (RankKey(key, r, RankSlot.Value) is not { } at || !store.ContainsKey(at))
			{
				continue;
			}

			runs += RankKey(key, r, RankSlot.Runs) is { } counted ? store.GetValueOrDefault(counted) : 0;
			if (runs >= SpreadRuns)
			{
				return (top, r);
			}
		}

		return null;
	}

	// A729: the heaviest value of <key> over the measured ranks of <ranks>; null where none holds it. The caller holds the
	// store's gate.
	private static int? HeaviestAt(Dictionary<uint, int> store, uint key, (int Top, int Bottom) ranks)
	{
		int? heaviest = null;
		for (var rank = ranks.Top; rank >= ranks.Bottom; rank--)
		{
			if (RankKey(key, rank, RankSlot.Value) is { } at && store.TryGetValue(at, out var value)
				&& (heaviest is not { } before || value > before))
			{
				heaviest = value;
			}
		}

		return heaviest;
	}

	// A729: <key> of a store read for the team at <rank> - by rank where enough runs stand at or below it, else the heaviest
	// over all runs. The caller holds the gate both stores share.
	private static int? ReadByRank(Dictionary<uint, int> all, Dictionary<uint, int> byRank, uint key, int rank)
	{
		return rank > 0 && RanksToRead(byRank, key, rank) is { } ranks && HeaviestAt(byRank, key, ranks) is { } value
			? value
			: all.TryGetValue(key, out var heaviest) ? heaviest : null;
	}

	// A729: the rank step of the run's team (0 unknown) and each familiar's rank, read where the team window shows the board.
	private static int _teamRank;
	private static readonly Dictionary<BeastmasterPet, int> _petRanks = [];

	/// <summary>
	/// A729: the rank step of the run's team - the mean of its familiars' ranks rounded down, each its synced rank, at most
	/// the board's sync rank and that when it stands above it; 0 while the team window did not show the board in this run.
	/// </summary>
	internal static int TeamRank => _teamRank;

	/// <summary>A729: a familiar's rank on this board as last read in this run; 0 when not read.</summary>
	internal static int RankOf(BeastmasterPet pet) => _petRanks.GetValueOrDefault(pet);

	private static uint _petSpan;

	// K7 (A799): one more than the highest familiar id, so a character's familiars share one block of keys.
	private static uint PetSpan
	{
		get
		{
			if (_petSpan == 0)
			{
				foreach (var pet in Enum.GetValues<BeastmasterPet>())
				{
					_petSpan = Math.Max(_petSpan, (uint)pet + 1);
				}
			}

			return _petSpan;
		}
	}

	/// <summary>
	/// K7 (A799): the key of a familiar's learned rank - the character (another keeps its own) and the familiar; 0 while no
	/// character is logged in.
	/// </summary>
	internal static uint RankOwnerKey(BeastmasterPet pet)
	{
		var character = Player.CID;
		return character == 0 ? 0u : ((uint)(character % (uint.MaxValue / PetSpan)) * PetSpan) + (uint)pet;
	}

	/// <summary>
	/// K7 (A803): a familiar's true rank as the game holds it - the rank above a board's sync too; 0 when the game gives
	/// none. ClientStructs declares the game function behind <c>GetSyncedRank</c> with the pet alone; it takes two flags
	/// more - clamp to the board, and read the content's pet data - and the game passes both at each of its 15 calls (its
	/// binary of 13.11.2026). Without them they hold whatever the registers held, and on 14.11.2026 every rank read 0. This
	/// passes clamp off and the agent's own content flag, as <c>IsPetOverSyncedRank</c> does inside before it compares the
	/// same rank with the board's limit.
	/// </summary>
	internal static unsafe int PetRank(AgentXBMPetParty* party, BeastmasterPet pet)
	{
		if (party == null || pet == BeastmasterPet.None)
		{
			return 0;
		}

		var address = AgentXBMPetParty.Addresses.GetSyncedRank.Value;
		if (address == 0)
		{
			return 0;
		}

		var rank = ((delegate* unmanaged<AgentXBMPetParty*, uint, byte, byte, uint>)(void*)address)(party, (uint)pet, 0,
			party->UsesContentPetData ? (byte)1 : (byte)0);
		return rank <= int.MaxValue ? (int)rank : 0;
	}

	/// <summary>K7 (A803, A799): a familiar's true rank - the higher of the game's and the last result window's; 0 unknown.</summary>
	internal static unsafe int TrueRankOf(AgentXBMPetParty* party, BeastmasterPet pet) => Math.Max(PetRank(party, pet), KnownRank(pet));

	/// <summary>K7 (A799): a familiar's true rank as the last board's result window showed it for this character; 0 unknown.</summary>
	internal static int KnownRank(BeastmasterPet pet)
	{
		var key = RankOwnerKey(pet);
		if (key == 0)
		{
			return 0;
		}

		lock (OtherConfiguration.CrucibleFamiliarRankGate)
		{
			return OtherConfiguration.CrucibleFamiliarRank.GetValueOrDefault(key);
		}
	}

	/// <summary>
	/// K7 (A799): keeps the true ranks a board's result window shows - each only rising - and writes what changed to the
	/// trace.
	/// </summary>
	internal static void RecordFamiliarRanks(List<(BeastmasterPet Pet, int Before, int After)> ranks)
	{
		var learned = new List<string>();
		lock (OtherConfiguration.CrucibleFamiliarRankGate)
		{
			foreach (var (pet, _, after) in ranks)
			{
				var key = RankOwnerKey(pet);
				if (key != 0 && after > OtherConfiguration.CrucibleFamiliarRank.GetValueOrDefault(key))
				{
					OtherConfiguration.CrucibleFamiliarRank[key] = after;
					learned.Add($"{pet} {after}");
				}
			}
		}

		if (learned.Count > 0)
		{
			DefenseTrace.Line($"crucible result: true ranks learned - {string.Join(", ", learned)}");
			_ = OtherConfiguration.SaveCrucibleFamiliarRank();
		}
	}

	/// <summary>
	/// Keeps what a board's result window gave for the player's HP at the end - the HP and the points they brought, one
	/// entry per board and HP - and writes it to the trace (A1011). A result of 0 points is only traced, not kept:
	/// below a threshold the points are capped at 0, off the line in which they rise with the HP.
	/// </summary>
	internal static void RecordHpPoints(uint board, uint hp, uint points)
	{
		if (board == 0 || hp == 0 || hp > ushort.MaxValue || board > ushort.MaxValue || points > int.MaxValue)
		{
			return;
		}

		// A1012 (review N5): below a threshold the points are capped at 0 (15.11.2026, board 1: 252 HP, 0 points) - off the
		// line, so not learned.
		if (points == 0)
		{
			DefenseTrace.Line($"crucible result: {hp} HP at the end brought 0 points on board {board} - capped at 0, not learned");
			return;
		}

		lock (OtherConfiguration.CrucibleHpPointsGate)
		{
			OtherConfiguration.CrucibleHpPoints[(board << 16) | hp] = (int)points;
			_hpPointsSlope = (0, -1, null);
		}

		DefenseTrace.Line($"crucible result: {hp} HP at the end brought {points} points on board {board}"
			+ (HpPointsPerHp(board) is { } slope ? $" - {slope:0.000} points a HP over the results kept" : " - one result, no slope yet"));
		_ = OtherConfiguration.SaveCrucibleHpPoints();
	}

	private static (uint Board, int Count, float? Slope) _hpPointsSlope = (0, -1, null);

	/// <summary>
	/// A1011 (concept 21, "Gerade der LP-Punkte"): the points one more HP at the end brings on <paramref name="board"/>
	/// - the slope of the line through the results kept for it (least squares); null before two results with different
	/// HP.
	/// </summary>
	internal static float? HpPointsPerHp(uint board)
	{
		lock (OtherConfiguration.CrucibleHpPointsGate)
		{
			var store = OtherConfiguration.CrucibleHpPoints;
			if (_hpPointsSlope.Board == board && _hpPointsSlope.Count == store.Count)
			{
				return _hpPointsSlope.Slope;
			}

			double n = 0, sx = 0, sy = 0, sxx = 0, sxy = 0;
			foreach (var (key, points) in store)
			{
				if (key >> 16 != board)
				{
					continue;
				}

				double hp = key & 0xFFFF;
				n++;
				sx += hp;
				sy += points;
				sxx += hp * hp;
				sxy += hp * points;
			}

			var spread = (n * sxx) - (sx * sx);
			float? slope = n >= 2 && spread > 0 ? (float)(((n * sxy) - (sx * sy)) / spread) : null;
			_hpPointsSlope = (board, store.Count, slope is > 0f ? slope : null);
			return _hpPointsSlope.Slope;
		}
	}

	/// <summary>A729: the sync rank of <paramref name="board"/> (XBMContent's SyncRank, Lumina's Unknown36); 0 when the row is missing.</summary>
	internal static int SyncRank(uint board)
	{
		return Svc.Data.GetExcelSheet<Lumina.Excel.Sheets.XBMContent>()?.GetRowOrDefault(board) is { } content ? content.Unknown36 : 0;
	}

	/// <summary>
	/// A729: a familiar's rank as it fights on a board of sync rank <paramref name="sync"/> - its synced rank, at most the
	/// sync rank, and that when it stands above it.
	/// </summary>
	internal static int FightingRank(int synced, bool overRank, int sync)
	{
		return sync <= 0 ? synced : overRank ? sync : Math.Min(synced, sync);
	}

	/// <summary>
	/// K7 (A807): <paramref name="pet"/>'s vitality at <paramref name="rank"/> - XBMPetParamGrow's Constitution (Lumina's
	/// Unknown4) in the row XBMPet's ParamGrow names (Lumina's Unknown8, the byte 0x19 the game reads), subrow rank - 1, the
	/// last subrow above the sheet's ranks; the team window shows exactly it ("VIT"). 0 without the rows or a rank.
	/// </summary>
	internal static int FamiliarVitality(BeastmasterPet pet, int rank)
	{
		if (rank <= 0
			|| Svc.Data.GetExcelSheet<Lumina.Excel.Sheets.XBMPet>()?.GetRowOrDefault((uint)pet) is not { } row
			|| Svc.Data.GetSubrowExcelSheet<Lumina.Excel.Sheets.XBMPetParamGrow>()?.GetRowOrDefault(row.Unknown8) is not { Count: > 0 } grow)
		{
			return 0;
		}

		return grow[Math.Min(rank, grow.Count) - 1].Unknown4;
	}

	/// <summary>A729: the rank step of a team - the mean of its fighting ranks, rounded down; 0 for none.</summary>
	internal static int RankStep(long sum, int count) => count > 0 ? (int)(sum / count) : 0;

	// A729: the team's ranks, where the team window shows the board of this run.
	private static unsafe void ReadTeamRank()
	{
		var party = AgentXBMPetParty.Instance();
		var board = CurrentBoard;
		if (party == null || board == 0 || party->ContentId != board)
		{
			return;
		}

		var sync = SyncRank(board);
		var recommended = RecommendedRank(board);
		long sum = 0;
		var count = 0;
		long allSum = 0;
		var allCount = 0;
		var size = 0;
		var ranks = new Dictionary<BeastmasterPet, int>();
		foreach (var member in party->SelectedPets.AsSpan())
		{
			if (member.PetId == 0 || member.PetId > byte.MaxValue)
			{
				continue;
			}

			size++;

			var trueRank = TrueRankOf(party, (BeastmasterPet)member.PetId);
			var over = party->IsPetOverSyncedRank(member.PetId);
			var rank = FightingRank(trueRank, over, sync);
			if (rank <= 0)
			{
				continue;
			}

			ranks[(BeastmasterPet)member.PetId] = rank;
			allSum += rank;
			allCount++;

			// A807: the step over the familiars the horn choice sends in (K6), as the team's danger check reads it.
			if (over || trueRank >= recommended)
			{
				sum += rank;
				count++;
			}
		}

		// A1062: the team's size, for the run's record.
		_runTeamSize = size;
		var step = count > 0 ? RankStep(sum, count) : RankStep(allSum, allCount);
		if (step <= 0)
		{
			return;
		}

		_petRanks.Clear();
		var named = new List<string>();
		foreach (var (pet, rank) in ranks)
		{
			_petRanks[pet] = rank;
			named.Add($"{pet} {rank}");
		}

		if (step == _teamRank)
		{
			return;
		}

		_teamRank = step;
		DefenseTrace.Line($"crucible team rank {step} on board {board} (sync rank {sync}): {string.Join(", ", named)} - "
			+ "the learned values are read for this rank");
	}

	// A729: once per run and fight - a fight's use loss counts its run once.
	private static readonly HashSet<uint> _useRunCounted = [];

	// K16 (A711): each familiar's Trick and Release hits in the fight under way - their damage and the potency of those hits.
	private static readonly Dictionary<BeastmasterPet, (double Damage, double Potency)> _familiarFight = [];

	/// <summary>K16 (A711): the two sums kept per fight and familiar in CrucibleFamiliarHits.</summary>
	internal enum HitSlot : uint
	{
		/// <summary>The damage of the familiar's Trick and Release hits.</summary>
		Damage,

		/// <summary>The potency of those hits.</summary>
		Potency,
	}

	private static readonly uint HitSlots = (uint)Enum.GetValues<HitSlot>().Length;

	// K16 (A711): the key of a fight's and a familiar's sum in CrucibleFamiliarHits.
	private static uint HitKey(uint battle, BeastmasterPet pet, HitSlot slot)
		=> (((battle * FamiliarKeyStride) + (uint)pet) * HitSlots) + (uint)slot;

	/// <summary>K16 (A711): the fight, familiar and sum a key of CrucibleFamiliarHits names.</summary>
	internal static (uint Battle, BeastmasterPet Pet, HitSlot Slot) HitOf(uint key)
		=> (key / HitSlots / FamiliarKeyStride, (BeastmasterPet)(key / HitSlots % FamiliarKeyStride), (HitSlot)(key % HitSlots));

	// A586: a familiar's hit by its source, the familiar out being the player's current one.
	// A830: a hit of the player's own - its kind and whether it was critical.
	/// <summary>
	/// Records a hit of the player's own (A830): the largest hit in this area, his damage by physical and magic, hits
	/// and critical hits per action, those with critical hit power worn apart, and a use of the action at most once a
	/// GCD - after a combo also the TP recovery expected.
	/// </summary>
	private static void RecordPlayerDamage(uint action, EffectEntry entry, uint amount)
	{
		// A1217: the largest single hit in this area - a board, each with its own rank.
		if (_largestHitArea != DataCenter.TerritoryID)
		{
			_largestHitArea = DataCenter.TerritoryID;
			_largestOwnHit = 0u;
		}

		_largestOwnHit = Math.Max(_largestOwnHit, amount);
		_paceHits++;
		_playerDamage += amount;
		if (AttackTypeKind.IsPhysical(entry.AttackType))
		{
			_playerPhysical += amount;
		}
		else if (AttackTypeKind.IsMagic(entry.AttackType))
		{
			_playerMagic += amount;
		}

		// A1022: a critical hit for the statuses granted on one; a use per action within a GCD for those granted on a combo.
		var critical = (entry.param0 & CriticalHitMark) != 0;
		_playerCrits += critical ? 1 : 0;
		_playerHits++;
		var now = DateTime.UtcNow;
		var used = _ownUses.GetValueOrDefault(action);
		if ((now - used.Last).TotalSeconds > DataCenter.DefaultGCDTotal)
		{
			used.Uses++;

			// A1026, A1246: a combo, any of the seven, as for Excellence - the worn chance to recover TP after it.
			if (Array.IndexOf(Rotations.Limited.Beastmaster.BST_Reborn.ComboActions, action) >= 0)
			{
				_comboAt = now;
				_tpRecoveriesExpected += WornTPRecover;
				TakeRecovery();
			}
		}

		_ownUses[action] = (used.Uses, now);

		// A1026: the hits with critical hit power worn apart, so the gain without it stays its own.
		var crits = WornCritPower > 0f ? _critPowered : _critByAction;
		if (WornCritPower > 0f && critical)
		{
			_critPowerWorn += WornCritPower;
			_critPowerCrits++;
		}

		var seen = crits.GetValueOrDefault(action);
		crits[action] = critical
			? (seen.Crit + amount, seen.Crits + 1, seen.Plain, seen.Plains)
			: (seen.Crit, seen.Crits, seen.Plain + amount, seen.Plains + 1);
	}

	/// <summary>
	/// A830: what the team's pace is weighed with - the player's share of the team's damage, the physical part of his
	/// own damage and of the familiars', what a critical hit of his adds over a plain one (per action, weighted by its
	/// critical hits), and the share of the player's damage taken that came from enemy auto-attacks; measured since RSR
	/// loaded, the two shares held against their start values (A1248).
	/// </summary>
	internal static (float Share, float Physical, float FamiliarPhysical, float CritGain, float Auto) PaceBasis
	{
		get
		{
			// A832: weighed again only after a hit changed what it reads.
			if (_paceBasisAt == _paceHits)
			{
				return _paceBasis;
			}

			_paceBasisAt = _paceHits;
			_paceBasis = WeighPace();
			return _paceBasis;
		}
	}

	private static long _paceHits, _paceBasisAt = -1;
	private static (float Share, float Physical, float FamiliarPhysical, float CritGain, float Auto) _paceBasis;

	// A830, A1026: a critical hit's extra damage over a plain one per action, summed weighted by its critical hits.
	private static (double Gain, int Weight) CritGainOf(Dictionary<uint, (double Crit, int Crits, double Plain, int Plains)> byAction)
	{
		double gain = 0d;
		var weight = 0;
		foreach (var (_, hits) in byAction)
		{
			if (hits.Crits > 0 && hits.Plains > 0 && hits.Plain > 0d)
			{
				gain += hits.Crits * ((hits.Crit / hits.Crits / (hits.Plain / hits.Plains)) - 1d);
				weight += hits.Crits;
			}
		}

		return (gain, weight);
	}

	/// <summary>
	/// Weighs the damage seen since RSR loaded: the player's share of it, the physical share of his and of the
	/// familiars' damage, the mean gain of a critical hit and the auto-attack share of the damage taken. Shares lean on
	/// start values that count less with each fight.
	/// </summary>
	private static (float Share, float Physical, float FamiliarPhysical, float CritGain, float Auto) WeighPace()
	{
		var familiarTyped = _familiarPhysical + _familiarMagic;
		var familiar = _familiarAuto + _familiarTrick + _familiarRelease + _familiarOther;
		var share = _playerDamage > 0d ? SettledShare(_playerDamage / (_playerDamage + familiar), PlayerShareStart) : PlayerShareStart;
		var typed = _playerPhysical + _playerMagic;
		var physical = typed > 0d ? (float)(_playerPhysical / typed) : 1f;
		var (gain, weight) = CritGainOf(_critByAction);

		return (share, physical, familiarTyped > 0d ? (float)(_familiarPhysical / familiarTyped) : physical,
			weight > 0 ? (float)(gain / weight) : CritGainFallback, _takenAll > 0d ? SettledShare(_takenAuto / _takenAll, AutoTakenStart) : AutoTakenStart);
	}

	/// <summary>
	/// The share of the team's damage the familiars deal, over the fights since RSR loaded and the start value (A1248).
	/// </summary>
	internal static float FamiliarShareOfDamage => 1f - WeighPace().Share;

	// A1248: a share measured over the fights since RSR loaded, held against its start value.
	private static float SettledShare(double measured, float start)
	{
		var fights = Math.Max(1, _fightsTimed);
		return (float)(((measured * fights) + (start * ShareStartFights)) / (fights + ShareStartFights));
	}

	/// <summary>
	/// Adds a hit of the current familiar to the damage of its source - auto-attack, Trick, Release or other - and, in
	/// a Crucible fight, a Trick or Release hit with its sheet potency to that familiar's measure.
	/// </summary>
	private static void RecordFamiliarDamage(Lumina.Excel.Sheets.Action action, uint amount)
	{
		var pet = BeastmasterRotation.CurrentPet;
		var profile = BeastmasterRotation.FamiliarOf(pet);

		// K16 (A711): a hit of its Trick or Release, with the potency its sheet states - measured per hit, whatever the
		// familiar's time out and role in the fight.
		var potency = profile == null ? 0f
			: action.RowId == profile.TrickId ? profile.TrickPotency
			: action.RowId == profile.ReleaseId ? profile.ReleasePotency
			: 0f;
		if (_fight != 0 && pet != BeastmasterPet.None && potency > 0f)
		{
			var seen = _familiarFight.GetValueOrDefault(pet);
			_familiarFight[pet] = (seen.Damage + amount, seen.Potency + potency);
		}

		if (action.GetActionCate() == ActionCate.Autoattack)
		{
			_familiarAuto += amount;
		}
		else if (profile != null && action.RowId == profile.TrickId)
		{
			_familiarTrick += amount;
		}
		else if (profile != null && action.RowId == profile.ReleaseId)
		{
			_familiarRelease += amount;
		}
		else
		{
			_familiarOther += amount;
		}
	}

	/// <summary>
	/// A586 (concept 21, "K1 über alle Schadensquellen"): the share of familiar damage each source carries - measured over
	/// every familiar's hits since RSR loaded once each source has hit, else the shares measured on the first board.
	/// </summary>
	internal static (float Auto, float Trick, float Release, float Parting) FamiliarDamageShares
	{
		get
		{
			var all = _familiarAuto + _familiarTrick + _familiarRelease + _familiarOther;
			return _familiarAuto > 0d && _familiarTrick > 0d && _familiarRelease > 0d && _familiarOther > 0d
				? ((float)(_familiarAuto / all), (float)(_familiarTrick / all), (float)(_familiarRelease / all),
					(float)(_familiarOther / all))
				: FamiliarSharesFallback;
		}
	}

	/// <summary>
	/// A582: the weakness a hit strikes, by what the hit carries - its aspect (fire to water) in the upper half of the effect
	/// entry's second parameter, else its attack type (slashing, piercing, blunt) in the lower -, as rows of XBMElement.
	/// </summary>
	internal static HashSet<uint> ElementsOfHit(EffectEntry entry)
	{
		if (_hitElements.TryGetValue(entry.param1, out var known))
		{
			return known;
		}

		_ = Fights;
		var aspect = (Aspect)(entry.param1 >> AspectShift);
		var type = (AttackType)entry.AttackType;
		var name = aspect is >= Aspect.Fire and <= Aspect.Water
			? aspect.ToString()
			: type is >= AttackType.Slashing and <= AttackType.Blunt ? type.ToString() : string.Empty;
		var hits = new HashSet<uint>();
		foreach (var (row, element) in _elementNames)
		{
			if (name.Length > 0 && string.Equals(element, name, StringComparison.OrdinalIgnoreCase))
			{
				_ = hits.Add(row);
			}
		}

		// Before the element names are read there is nothing to map; do not keep the empty answer.
		if (_elementNames.Count > 0)
		{
			_hitElements[entry.param1] = hits;
		}

		return hits;
	}

	/// <summary>The listed enemy of the fight in progress with this name, null when it is not listed.</summary>
	internal static Enemy? EnemyOf(uint nameId)
	{
		foreach (var enemy in _enemies)
		{
			if (enemy.NameId == nameId)
			{
				return enemy;
			}
		}

		return null;
	}

	/// <summary>
	/// K10 shop (A569): a hit of an enemy on the player in a fight of the Crucible, <paramref name="amount"/> damage of an
	/// action of <paramref name="attackType"/> (the action sheet's AttackType). Effect handler, game thread.
	/// </summary>
	internal static void RecordTaken(uint attackType, uint amount, bool autoAttack = false, bool blocked = false, bool parried = false,
		byte aspect = 0, uint action = 0)
	{
		if (_fight == 0 || amount == 0)
		{
			return;
		}

		// A1016: the block share, the cut of a block against the plain hits of the same action, the damage per aspect. A1020:
		// in the same fight - the gear does not change within one, and a new piece between fights read as a stronger block.
		_hitsLanded++;
		if (blocked)
		{
			_hitsBlocked++;
			if (_landedByAction.TryGetValue((action, HitOutcome.Plain), out var plain) && plain.Hits >= PlainHitsForCut && plain.Sum > 0d)
			{
				var cut = 1d - (amount / (plain.Sum / plain.Hits));
				_blockCuts = (_blockCuts.Sum + (Math.Max(0d, cut) / (1d + WornBlockStrength)), _blockCuts.Blocks + 1);
			}
		}

		// A1221: per action and outcome, and per kind, what landed in this fight - the estimate of a nullified hit, and the
		// plain hits a block is cut against.
		var outcome = Outcome(blocked, parried);
		_landedByAction[(action, outcome)] = _landedByAction.TryGetValue((action, outcome), out var landed)
			? (landed.Sum + amount, landed.Hits + 1) : (amount, 1);

		_takenByAspect[aspect] = (_takenByAspect.TryGetValue(aspect, out var byAspect) ? byAspect : 0d) + amount;
		_takenAspected += amount;

		_paceHits++;
		_takenAll += amount;
		_takenAuto += autoAttack ? amount : 0u;

		var kind = KindOf(attackType);
		AddLoad(kind, amount);
		_landedByKind[(int)kind] = (_landedByKind[(int)kind].Sum + amount, _landedByKind[(int)kind].Hits + 1);
		AddFightHit(amount, kind, blocked, aspect);
	}

	/// <summary>
	/// K10 (A722): a tick of damage over time on the player in a fight of the Crucible - the game reports it apart from the
	/// hits (ActorControl 0x605), and without it a fight's load left out its poison. Into the load only: what a protection
	/// catches is counted over the hits. Game thread.
	/// </summary>
	internal static void RecordTakenOverTime(uint amount)
	{
		if (_fight != 0 && amount != 0)
		{
			_fightLoad = _fightLoad with { Other = _fightLoad.Other + amount };
		}
	}

	/// <summary>
	/// K13 (A668): of the damage of <paramref name="kind"/> (every kind with null) the heaviest fight dealt the player - in
	/// this area, else over every board, as <see cref="Loads"/> -, the largest share that falls within
	/// <paramref name="seconds"/> of one of its hits, counting at most <paramref name="hits"/> hits of that kind in a row (0:
	/// any number): what a protection of that duration, or of that many stacks, catches when it stands from that hit on. 1
	/// while no hit of that kind was recorded.
	/// </summary>
	internal static float CaughtShare(double seconds, int hits, HitKind? kind)
	{
		var series = _areaLoadsIn == DataCenter.TerritoryID && _areaLoads.Fights > 0 ? _areaHeaviestHits : _allHeaviestHits;
		double total = 0d, best = 0d;
		foreach (var hit in series)
		{
			if (kind == null || hit.Kind == kind)
			{
				total += hit.Amount;
			}
		}

		if (total <= 0d)
		{
			return 1f;
		}

		for (var first = 0; first < series.Count; first++)
		{
			if (kind != null && series[first].Kind != kind)
			{
				continue;
			}

			var caught = 0d;
			var counted = 0;
			for (var next = first; next < series.Count && series[next].At - series[first].At < seconds; next++)
			{
				if (kind != null && series[next].Kind != kind)
				{
					continue;
				}

				if (hits > 0 && counted >= hits)
				{
					break;
				}

				caught += series[next].Amount;
				counted++;
			}

			best = Math.Max(best, caught);
		}

		return (float)(best / total);
	}

	/// <summary>
	/// K13 (A670): of the damage the heaviest fight dealt the player, the share within <paramref name="seconds"/> of its first
	/// hit - what an item set at the start of a fight and standing that long (the Beast Potion Kit) is there for. 1 while no
	/// hit was recorded.
	/// </summary>
	internal static float ShareFromStart(double seconds)
	{
		var series = _areaLoadsIn == DataCenter.TerritoryID && _areaLoads.Fights > 0 ? _areaHeaviestHits : _allHeaviestHits;
		double total = 0d, early = 0d;
		foreach (var hit in series)
		{
			total += hit.Amount;
			if (hit.At < seconds)
			{
				early += hit.Amount;
			}
		}

		return total > 0d ? (float)(early / total) : 1f;
	}

	/// <summary>
	/// K10 shop (A570): the player's own healing on himself in a fight of the Crucible - his actions and items. Effect
	/// handler, game thread.
	/// </summary>
	internal static void RecordHealed(uint amount)
	{
		if (_fight != 0 && amount != 0)
		{
			_fightLoad = _fightLoad with { Healed = _fightLoad.Healed + amount };
			_fightOwnPending += amount;
			_fightOwnReported = DateTime.UtcNow;
		}
	}

	/// <summary>
	/// K8 step 13 (A672): the damage per potency of the player's damage items, measured on their hits in this area without
	/// the weakness bonus; null before the first.
	/// </summary>
	internal static float? ItemDamagePerPotency
		=> _itemMeasuredIn == DataCenter.TerritoryID && _itemPerPotency.Hits > 0 ? (float)(_itemPerPotency.Sum / _itemPerPotency.Hits) : null;

	/// <summary>A672: the most HP an enemy of this name was seen with in the session; 0 before it was hit.</summary>
	internal static uint MaxHpSeen(uint nameId) => _maxHpSeen.TryGetValue(nameId, out var hp) ? hp : 0u;

	// A678: the tome RSR took and until when it stands; the gain measured per tome kind on this board; whether the first
	// converted hit was traced.
	private static (bool ToMagic, DateTime Until)? _tome;
	private static readonly Dictionary<bool, (double Sum, int Samples)> _tomeGain = [];
	private static uint _tomeGainIn;
	private static bool _tomeTraced;

	/// <summary>A678: RSR took a tome that makes every attack magic (or physical) for <paramref name="seconds"/>.</summary>
	internal static void TomeUsed(bool toMagic, float seconds)
	{
		if (seconds > 0f)
		{
			_tome = (toMagic, DateTime.UtcNow.AddSeconds(seconds));
			_tomeTraced = false;
		}
	}

	/// <summary>
	/// Returns what a tome of this kind multiplied the damage by on this board (A678) - the mean over converted hits
	/// against the same action in its own kind on enemies of the same resistance grade -, null until measured.
	/// </summary>
	internal static float? TomeGain(bool toMagic)
	{
		return _tomeGainIn == DataCenter.TerritoryID && _tomeGain.TryGetValue(toMagic, out var gain) && gain.Samples > 0
			? (float)(gain.Sum / gain.Samples) : null;
	}

	// A678: whether this hit came converted by the tome RSR took - in the tome's kind while its action has the other -, and
	// if so its gain over the same action in its own kind on the same enemy kind, the same weakness counted on both sides.
	/// <summary>
	/// True when this hit came converted by the tome RSR took, in the tome's kind while its action has the other. Then
	/// stores, where a comparison exists, its gain per potency over the same action in its own kind on enemies of the
	/// same resistance, the same weakness counted on both sides; traces the first one.
	/// </summary>
	private static bool MeasureTome(Lumina.Excel.Sheets.Action action, IBattleChara target, EffectEntry entry, uint amount,
		HashSet<uint> elements)
	{
		if (_tome is not { } tome || DateTime.UtcNow > tome.Until)
		{
			return false;
		}

		var hitPhysical = AttackTypeKind.IsPhysical(entry.AttackType);
		var ownPhysical = AttackTypeKind.IsPhysical(action.AttackType.RowId);
		if (hitPhysical == tome.ToMagic || hitPhysical == ownPhysical)
		{
			return false;
		}

		if (!_tomeTraced)
		{
			_tomeTraced = true;
			DefenseTrace.Line($"crucible: a hit the {(tome.ToMagic ? "magic" : "physical")} tome converted (action {action.RowId}) carries "
				+ (elements.Count > 0 ? $"element(s) {string.Join(", ", elements)}" : "no element"));
		}

		var potency = 1f;
		if (EnemyOf(target.NameId) is not { } listed
			|| (action.GetActionCate() != ActionCate.Autoattack && (!ActionTooltip.TryPlainPotency(action.RowId, out potency) || potency <= 0f))
			|| !_perPotency.TryGetValue((action.RowId, ownPhysical, ownPhysical ? listed.PhysResistance : listed.MagResistance), out var own))
		{
			return true;
		}

		var normallyWeak = listed.Weakness != 0 && _actionElementsSeen.TryGetValue(action.RowId, out var normal) && normal.Contains(listed.Weakness);
		var (sum, hits) = normallyWeak ? (own.Weak, own.WeakHits) : (own.Other, own.OtherHits);
		if (hits == 0 || sum <= 0d)
		{
			return true;
		}

		if (_tomeGainIn != DataCenter.TerritoryID)
		{
			_tomeGainIn = DataCenter.TerritoryID;
			_tomeGain.Clear();
		}

		var (gainSum, samples) = _tomeGain.TryGetValue(tome.ToMagic, out var known) ? known : default;
		_tomeGain[tome.ToMagic] = (gainSum + (amount / (double)potency / (sum / hits)), samples + 1);
		return true;
	}

	/// <summary>
	/// K8 "Auslöser" (A677): whether a kill by a damage item grants the worn gear's kill stack - measured this session: an
	/// enemy fell within a GCD of an item's hit, and the stacks rose within a GCD after (true) or stayed below the most
	/// (false); null until then.
	/// </summary>
	internal static bool? ItemKillsStack { get; private set; }

	private static readonly Dictionary<ulong, DateTime> _itemHits = [];
	private static DateTime _itemKill = DateTime.MinValue;
	private static int _stacksSeen;

	// A719: the stacks the frame before, while the watch runs.
	private static int? _stacksBefore;

	// A677: follows the item hits to a kill and the player's kill stacks after it, every frame while the gear is worn.
	private static void FollowKillStacks()
	{
		if (ItemKillsStack != null || _itemHits.Count == 0 && _itemKill == DateTime.MinValue)
		{
			_stacksBefore = null;
			return;
		}

		var now = DateTime.UtcNow;
		var gcd = DataCenter.DefaultGCDTotal;
		if (Rotations.Limited.Beastmaster.BeastmasterRotation.WornKillStack() is not { } stack || Player.Object is not { } player)
		{
			_itemHits.Clear();
			_itemKill = DateTime.MinValue;
			_stacksBefore = null;
			return;
		}

		// A719: the fall is held against the stacks of the frame before it was seen - the stack may come in the same frame.
		var stacks = Rotations.Limited.Beastmaster.BeastmasterRotation.StacksHeld(player, stack.Status);
		var before = _stacksBefore ?? stacks;
		_stacksBefore = stacks;
		List<ulong>? done = null;
		foreach (var (id, at) in _itemHits)
		{
			var gone = Svc.Objects.SearchById(id) is not IBattleChara hit || hit.IsDead || hit.CurrentHp == 0u;
			if (gone && _itemKill == DateTime.MinValue)
			{
				_itemKill = now;
				_stacksSeen = before;
			}

			if (gone || (now - at).TotalSeconds > gcd)
			{
				(done ??= []).Add(id);
			}
		}

		foreach (var id in done ?? [])
		{
			_ = _itemHits.Remove(id);
		}

		if (_itemKill == DateTime.MinValue)
		{
			return;
		}

		if (stacks > _stacksSeen)
		{
			ItemKillsStack = true;
			DefenseTrace.Line($"crucible: a kill by an item granted {stack.Status} ({_stacksSeen} -> {stacks}) - its stacks count in the item worth");
		}
		else if ((now - _itemKill).TotalSeconds > gcd && _stacksSeen < stack.Max)
		{
			ItemKillsStack = false;
			DefenseTrace.Line($"crucible: a kill by an item granted no {stack.Status} ({stacks} of {stack.Max}) - its stacks do not count");
		}
		else if ((now - _itemKill).TotalSeconds > gcd)
		{
			_itemKill = DateTime.MinValue;
		}
	}

	/// <summary>
	/// K10 shop (A570): the player's load per fight - the mean and the heaviest fight - in this area, else over every board
	/// since RSR loaded (<c>HereOnly</c> false); null before the first fight ended.
	/// </summary>
	internal static (FightLoad Mean, FightLoad Heaviest, bool HereOnly)? Loads
	{
		get
		{
			var (fights, sum, heaviest) = _areaLoadsIn == DataCenter.TerritoryID && _areaLoads.Fights > 0 ? _areaLoads : _allLoads;
			if (fights == 0)
			{
				return null;
			}

			var mean = new FightLoad(sum.Physical / fights, sum.Magic / fights, sum.Other / fights, sum.Healed / fights);
			return (mean, heaviest, _areaLoadsIn == DataCenter.TerritoryID && _areaLoads.Fights > 0);
		}
	}

	/// <summary>K10 shop (A570): the mean number of fights between two campsites (or a board's entry and exit); 0 before the first.</summary>
	internal static float FightsPerStretch => _stretches.Stretches > 0 ? _stretches.Fights / (float)_stretches.Stretches : 0f;

	/// <summary>A1222: the share of the fights between campsites that stood on enemy spaces, which a piece may flee; 0 before the first.</summary>
	internal static float EnemySpaceShare => _stretches.Fights > 0 ? _stretches.EnemySpaces / (float)_stretches.Fights : 0f;

	// A570: the fight just over joins the loads of its area and of every board. A661: and, without the gear worn, the
	// learned load of this fight, should it be its heaviest.
	private static void FinishLoad(bool whole)
	{
		// A1221: the nullified hits with the whole fight's estimate, before the load is learned.
		SettleNullified();
		LearnLoad(whole);

		// A1022: the fight's length, from its telling.
		if (_fightToldAt != DateTime.MinValue)
		{
			_foughtSeconds += (DateTime.UtcNow - _fightToldAt).TotalSeconds;
			_fightsTimed++;
			_paceHits++;
			_fightToldAt = DateTime.MinValue;
		}

		// A1016: what the gear's block strength and absorbing are weighed with (concept 21, "Wirkungen außerhalb der Skala").
		if (_hitsLanded > 0 || _nullified.Count > 0)
		{
			var aspects = new List<string>();
			foreach (var (aspect, taken) in _takenByAspect)
			{
				if (aspect != 0 && taken > 0d)
				{
					aspects.Add($"{(Aspect)aspect} {taken / _takenAspected:P0}");
				}
			}

			DefenseTrace.Line($"crucible hits: {_hitsBlocked} of {_hitsLanded} hits on you blocked - {BlockShare:P0}"
				+ (_hitsBlocked >= BlocksMeasured ? string.Empty : " (fallback, fewer than ten blocks)") + $"; a block cuts {BlockCut:P0} "
				+ $"x (1 + block strength) over {_blockCuts.Blocks} measured" + (_blockCuts.Blocks >= BlocksMeasured ? string.Empty : " (fallback)")
				+ $"; damage by aspect: {(aspects.Count > 0 ? string.Join(", ", aspects) : "none aspected")}" + NullifiedNote());
		}
		if (_areaLoadsIn != _tracedArea)
		{
			_areaLoadsIn = _tracedArea;
			_areaLoads = default;
			_areaHeaviestHits = [];
		}

		// A668: the hits of the heaviest fight, by the same test as its load below.
		if (_fightLoad.Damage > _areaLoads.Heaviest.Damage)
		{
			_areaHeaviestHits = [.. _fightHits];
		}

		if (_fightLoad.Damage > _allLoads.Heaviest.Damage)
		{
			_allHeaviestHits = [.. _fightHits];
		}

		_areaLoads = Add(_areaLoads, _fightLoad);
		_allLoads = Add(_allLoads, _fightLoad);
		_fightLoad = default;
		_fightHits.Clear();
		ClearNullified();
		_stretchFights++;
		_stretchEnemySpaces += CrucibleRoute.LastBattleOnEnemySpace ? 1 : 0;
		_runFights++;

		static (int Fights, FightLoad Sum, FightLoad Heaviest) Add((int Fights, FightLoad Sum, FightLoad Heaviest) loads, FightLoad load)
		{
			return (loads.Fights + 1,
				new FightLoad(loads.Sum.Physical + load.Physical, loads.Sum.Magic + load.Magic, loads.Sum.Other + load.Other,
					loads.Sum.Healed + load.Healed),
				load.Damage > loads.Heaviest.Damage ? load : loads.Heaviest);
		}
	}

	private static int _lossRun = -1;
	private static long _runFamiliarLoss;
	private static bool _lossFinalOver;
	private static readonly List<uint> _runUseLosses = [];

	/// <summary>
	/// K7 team size (A698): HP a familiar lost in one use on a board - what it came out with less what it left with, 0 when
	/// it fell. Summed per run; once the final fight is over, a later use (the familiar out leaves after the end) still
	/// counts.
	/// </summary>
	internal static void RecordFamiliarLoss(uint loss)
	{
		if (!DataCenter.IsInCrucible || loss == 0)
		{
			return;
		}

		if (_lossRun != _run)
		{
			CloseRunLosses();
			_lossRun = _run;
			_runFamiliarLoss = 0;

			// A807: a run's first loss after its final fight ended (the familiar out leaving) still closes it.
			_lossFinalOver = _finalOverRun == _run;
			_runUseLosses.Clear();
			_runUseMax.Clear();
		}

		_runFamiliarLoss += loss;
		_runUseLosses.Add(loss);
		NoteRunUse(loss);
		LearnUseLoss(_fight != 0 ? _fight : _lastFight, loss);
		if (_lossFinalOver)
		{
			LearnFamiliarLoss();
		}
	}

	// The fight last in progress: a familiar that leaves after its end closes its use for that fight (A710).
	private static uint _lastFight;

	// K11 (A710): the key of a fight's largest loss of a use in CrucibleFamiliarLoss - beyond the boards' rows and their
	// ranked uses.
	private static uint UseLossKey(uint battle) => battle * FamiliarKeyStride * FamiliarKeyStride;

	// K11 (A710): the loss of a use into the largest learned for the fight it was in.
	private static void LearnUseLoss(uint battle, uint loss)
	{
		if (battle == 0)
		{
			return;
		}

		var key = UseLossKey(battle);
		var value = (int)Math.Min(int.MaxValue, loss);
		if (!_runUseMax.TryGetValue(battle, out var runMax) || runMax < loss)
		{
			_runUseMax[battle] = loss;
		}

		bool heaviest;
		bool byRank;
		lock (OtherConfiguration.CrucibleFamiliarLossGate)
		{
			heaviest = !OtherConfiguration.CrucibleFamiliarLoss.TryGetValue(key, out var known) || known < loss;
			if (heaviest)
			{
				OtherConfiguration.CrucibleFamiliarLoss[key] = value;
			}

			// A729: and at the team's rank, the run counted once per fight. A1050: a use is no whole reading - the fight's
			// heaviest use is, once the run is over (CloseRunLosses).
			byRank = LearnByRank(OtherConfiguration.CrucibleFamiliarLossByRank, OtherConfiguration.CrucibleRankStore.FamiliarLoss, key,
				_teamRank, value, _teamRank > 0 && _useRunCounted.Add(battle), false);
		}

		if (byRank)
		{
			_ = OtherConfiguration.SaveCrucibleFamiliarLossByRank();
		}

		if (!heaviest)
		{
			return;
		}

		DefenseTrace.Line($"crucible fight {battle}: a use cost a familiar {loss} HP, the most in this fight so far - stored");
		_ = OtherConfiguration.SaveCrucibleFamiliarLoss();
	}

	/// <summary>
	/// Returns the most HP a use cost a familiar in battle (an XBMBattleDetail row; K11): over the runs at or below the
	/// team's rank where two or more stand there, else over every session; null before a use there was measured.
	/// </summary>
	internal static uint? UseLossIn(uint battle)
	{
		lock (OtherConfiguration.CrucibleFamiliarLossGate)
		{
			return battle != 0 && ReadByRank(OtherConfiguration.CrucibleFamiliarLoss, OtherConfiguration.CrucibleFamiliarLossByRank,
				UseLossKey(battle), _teamRank) is { } loss
				? (uint)loss
				: null;
		}
	}

	/// <summary>Whether a key of CrucibleFamiliarLoss holds a fight's largest loss of a use, and that fight (A710).</summary>
	internal static bool IsUseLossKey(uint key, out uint battle)
	{
		battle = key / (FamiliarKeyStride * FamiliarKeyStride);
		return battle != 0 && key % (FamiliarKeyStride * FamiliarKeyStride) == 0;
	}

	// K7 team size (A698, A703): the run's familiar loss into the board's learned heaviest - the whole under the board's
	// row, each use under the board's row times FamiliarKeyStride plus its rank (largest first), each rank the largest seen.
	private static void LearnFamiliarLoss()
	{
		var board = CurrentBoard;
		if (board == 0 || _lossRun != _run || _runFamiliarLoss <= 0)
		{
			return;
		}

		var loss = (int)Math.Min(int.MaxValue, _runFamiliarLoss);
		var uses = new List<uint>(_runUseLosses);
		uses.Sort((a, b) => b.CompareTo(a));
		var changed = false;
		var byRank = false;
		lock (OtherConfiguration.CrucibleFamiliarLossGate)
		{
			if (!OtherConfiguration.CrucibleFamiliarLoss.TryGetValue(board, out var known) || known < loss)
			{
				OtherConfiguration.CrucibleFamiliarLoss[board] = loss;
				changed = true;
			}

			for (var i = 0; i < uses.Count && i < FamiliarKeyStride - 1; i++)
			{
				var key = (board * FamiliarKeyStride) + (uint)i + 1;
				var use = (int)uses[i];
				if (!OtherConfiguration.CrucibleFamiliarLoss.TryGetValue(key, out var seen) || seen < use)
				{
					OtherConfiguration.CrucibleFamiliarLoss[key] = use;
					changed = true;
				}

				byRank |= LearnByRank(OtherConfiguration.CrucibleFamiliarLossByRank, OtherConfiguration.CrucibleRankStore.FamiliarLoss,
					key, _teamRank, use, false, false);
			}

			// A729: the run at the team's rank, counted once: the final fight's end closes it, a later use only adds to it.
			// A1050: so its values are whole only when the next run begins (CloseRunLosses); until then they rise unclean.
			byRank |= LearnByRank(OtherConfiguration.CrucibleFamiliarLossByRank, OtherConfiguration.CrucibleRankStore.FamiliarLoss,
				board, _teamRank, loss, _rankRunLearned != _run, false);
			_rankRunLearned = _run;
			_closingBoard = board;
			_closingRank = _teamRank;
		}

		if (byRank)
		{
			_ = OtherConfiguration.SaveCrucibleFamiliarLossByRank();
		}

		if (!changed)
		{
			return;
		}

		DefenseTrace.Line($"crucible board {board}: the familiars lost {loss} HP in this run over {uses.Count} uses, "
			+ $"{(uses.Count > 0 ? uses[0] : 0)} the largest; the heaviest so far stored");
		_ = OtherConfiguration.SaveCrucibleFamiliarLoss();
	}

	// A729: the run whose loss was last counted at its rank.
	private static int _rankRunLearned = -1;

	// A1050: the board and team rank of the run whose final fight closed its familiar loss; 0 when none waits to be closed.
	private static uint _closingBoard;
	private static int _closingRank;

	// A1050: per fight of the run, its heaviest use.
	private static readonly Dictionary<uint, uint> _runUseMax = [];

	// A1050 (concept 13, "Stufe 7"): the run before is over - the next one reports its first loss -, so its values by rank are
	// whole: the run's loss, its uses by size and each fight's heaviest use go in as clean readings, one each. A run its final
	// fight did not close (left, or the familiar loss started in another run) has none.
	private static void CloseRunLosses()
	{
		var board = _closingBoard;
		_closingBoard = 0;
		if (board == 0 || _closingRank <= 0 || _lossRun < 0 || _rankRunLearned != _lossRun || _runFamiliarLoss <= 0)
		{
			return;
		}

		var uses = new List<uint>(_runUseLosses);
		uses.Sort((a, b) => b.CompareTo(a));
		lock (OtherConfiguration.CrucibleFamiliarLossGate)
		{
			_ = LearnByRank(OtherConfiguration.CrucibleFamiliarLossByRank, OtherConfiguration.CrucibleRankStore.FamiliarLoss, board,
				_closingRank, (int)Math.Min(int.MaxValue, _runFamiliarLoss), false, true);
			for (var i = 0; i < uses.Count && i < FamiliarKeyStride - 1; i++)
			{
				_ = LearnByRank(OtherConfiguration.CrucibleFamiliarLossByRank, OtherConfiguration.CrucibleRankStore.FamiliarLoss,
					(board * FamiliarKeyStride) + (uint)i + 1, _closingRank, (int)uses[i], false, true);
			}

			foreach (var (battle, heaviest) in _runUseMax)
			{
				_ = LearnByRank(OtherConfiguration.CrucibleFamiliarLossByRank, OtherConfiguration.CrucibleRankStore.FamiliarLoss,
					UseLossKey(battle), _closingRank, (int)Math.Min(int.MaxValue, heaviest), false, true);
			}
		}
	}

	/// <summary>K7 team size (A698): the most HP the familiars lost together in one run on <paramref name="board"/>; null before one was measured.</summary>
	internal static int? FamiliarLossOf(uint board)
	{
		lock (OtherConfiguration.CrucibleFamiliarLossGate)
		{
			return OtherConfiguration.CrucibleFamiliarLoss.TryGetValue(board, out var loss) ? loss : null;
		}
	}

	/// <summary>
	/// Returns the losses of the familiars' uses on board, largest first, each place the largest seen there (K7 team
	/// size): over the runs at or below teamRank where two or more stand there, else over every run; empty before one
	/// was measured.
	/// </summary>
	internal static List<uint> FamiliarUseLossesOf(uint board, int teamRank)
	{
		var uses = new List<uint>();
		lock (OtherConfiguration.CrucibleFamiliarLossGate)
		{
			// A729: the uses of the runs at or below the team's rank where enough stand there, else of every run.
			var ranks = teamRank > 0 ? RanksToRead(OtherConfiguration.CrucibleFamiliarLossByRank, board, teamRank) : null;
			for (var rank = 1u; rank < FamiliarKeyStride; rank++)
			{
				var key = (board * FamiliarKeyStride) + rank;
				int? use = ranks is { } span
					? HeaviestAt(OtherConfiguration.CrucibleFamiliarLossByRank, key, span)
					: OtherConfiguration.CrucibleFamiliarLoss.TryGetValue(key, out var all) ? all : null;
				if (use is not { } loss)
				{
					break;
				}

				uses.Add((uint)loss);
			}
		}

		uses.Sort((a, b) => b.CompareTo(a));
		return uses;
	}

	// K16 (A711): each familiar's measured hits of the fight just over into its sums for this fight, over every session.
	private static void LearnFamiliarHits()
	{
		var learned = new List<string>();
		var byRank = false;
		lock (OtherConfiguration.CrucibleFamiliarHitsGate)
		{
			foreach (var (pet, (damage, potency)) in _familiarFight)
			{
				if (damage <= 0d || potency <= 0d)
				{
					continue;
				}

				var damageKey = HitKey(_fight, pet, HitSlot.Damage);
				var potencyKey = HitKey(_fight, pet, HitSlot.Potency);
				var allDamage = OtherConfiguration.CrucibleFamiliarHits.GetValueOrDefault(damageKey) + (long)Math.Round(damage);
				var allPotency = OtherConfiguration.CrucibleFamiliarHits.GetValueOrDefault(potencyKey) + (long)Math.Round(potency);
				if (allDamage > int.MaxValue || allPotency > int.MaxValue)
				{
					continue;
				}

				OtherConfiguration.CrucibleFamiliarHits[damageKey] = (int)allDamage;
				OtherConfiguration.CrucibleFamiliarHits[potencyKey] = (int)allPotency;
				learned.Add($"{pet} {allDamage / (double)allPotency:F2} over {allPotency} potency");

				// A729: and at the familiar's own rank.
				var rank = RankOf(pet);
				if (rank > 0 && HitRankKey(damageKey, rank) is { } damageAt && HitRankKey(potencyKey, rank) is { } potencyAt)
				{
					var rankDamage = OtherConfiguration.CrucibleFamiliarHitsByRank.GetValueOrDefault(damageAt) + (long)Math.Round(damage);
					var rankPotency = OtherConfiguration.CrucibleFamiliarHitsByRank.GetValueOrDefault(potencyAt) + (long)Math.Round(potency);
					if (rankDamage <= int.MaxValue && rankPotency <= int.MaxValue)
					{
						OtherConfiguration.CrucibleFamiliarHitsByRank[damageAt] = (int)rankDamage;
						OtherConfiguration.CrucibleFamiliarHitsByRank[potencyAt] = (int)rankPotency;
						byRank = true;
					}
				}
			}
		}

		if (byRank)
		{
			_ = OtherConfiguration.SaveCrucibleFamiliarHitsByRank();
		}

		if (learned.Count > 0)
		{
			_ = OtherConfiguration.SaveCrucibleFamiliarHits();
			DefenseTrace.Line($"crucible fight {_fight}: familiar damage per potency, summed over the sessions - {string.Join(", ", learned)}");
		}
	}

	/// <summary>
	/// K16 (A711): how a familiar's measured damage per potency in <paramref name="battle"/> stands against what the
	/// estimate expects of it (<paramref name="expected"/>: the estimate's factor on a familiar's potency there), over the
	/// mean of that ratio among the familiars measured there - 1 while it or no other was measured.
	/// </summary>
	internal static float FamiliarHitFactor(uint battle, BeastmasterPet pet, Func<BeastmasterPet, float> expected)
	{
		if (battle == 0 || pet == BeastmasterPet.None)
		{
			return 1f;
		}

		var measured = new Dictionary<BeastmasterPet, (double Damage, double Potency)>();
		lock (OtherConfiguration.CrucibleFamiliarHitsGate)
		{
			foreach (var (key, sum) in OtherConfiguration.CrucibleFamiliarHits)
			{
				var (fight, familiar, slot) = HitOf(key);
				if (fight != battle || sum <= 0)
				{
					continue;
				}

				var seen = measured.GetValueOrDefault(familiar);
				measured[familiar] = slot == HitSlot.Damage ? (sum, seen.Potency) : (seen.Damage, sum);
			}

			// A729: a familiar whose rank is read counts its hits at that rank, else at the nearest measured below it.
			foreach (var familiar in new List<BeastmasterPet>(measured.Keys))
			{
				for (var rank = Math.Min(RankOf(familiar), (int)RankStride - 1); rank > 0; rank--)
				{
					if (HitRankKey(HitKey(battle, familiar, HitSlot.Damage), rank) is { } damageAt
						&& HitRankKey(HitKey(battle, familiar, HitSlot.Potency), rank) is { } potencyAt
						&& OtherConfiguration.CrucibleFamiliarHitsByRank.GetValueOrDefault(damageAt) is var rankDamage and > 0
						&& OtherConfiguration.CrucibleFamiliarHitsByRank.GetValueOrDefault(potencyAt) is var rankPotency and > 0)
					{
						measured[familiar] = (rankDamage, rankPotency);
						break;
					}
				}
			}
		}

		double ratios = 0d;
		var count = 0;
		double? own = null;
		foreach (var (familiar, (damage, potency)) in measured)
		{
			var expects = expected(familiar);
			if (damage <= 0d || potency <= 0d || expects <= 0f)
			{
				continue;
			}

			var ratio = damage / potency / expects;
			ratios += ratio;
			count++;
			if (familiar == pet)
			{
				own = ratio;
			}
		}

		return own is { } mine && count > 1 ? (float)(mine / (ratios / count)) : 1f;
	}

	// A661: the damage of the fight just over, taken back to the player without his gear - his maximum HP, the damage he
	// takes, his physical and magic vulnerability and evasion, as the shop weighs them -, in whole percent rounded up.
	/// <summary>
	/// Stores the damage of the fight just over as its learned load if it is the heaviest so far, and at the team's
	/// rank: taken back to the player without his gear as the shop weighs it, in whole percent rounded up. A fight not
	/// whole only raises it, or stands as a first value from 100 % on.
	/// </summary>
	private static void LearnLoad(bool whole)
	{
		if (_fight == 0 || _fightLoad.Damage <= 0d || Player.Object is not { MaxHp: > 0u } player)
		{
			return;
		}

		var share = BareShare(_fightLoad, player.MaxHp);
		var percent = (int)Math.Ceiling(share * PercentScale);
		bool heaviest;
		bool byRank;
		lock (OtherConfiguration.CrucibleFightLoadsGate)
		{
			heaviest = OtherConfiguration.CrucibleFightLoads.TryGetValue(_fight, out var known) ? known < percent : Tells(percent, whole);
			if (heaviest)
			{
				OtherConfiguration.CrucibleFightLoads[_fight] = percent;
			}

			// A729: and at the team's rank, the run counted.
			// A1050: a fight won is a whole reading; a cut one only raises and counts no run (A1535).
			byRank = LearnByRank(OtherConfiguration.CrucibleFightLoadsByRank, OtherConfiguration.CrucibleRankStore.Load, _fight,
				_teamRank, percent, whole, whole);
		}

		if (byRank)
		{
			_ = OtherConfiguration.SaveCrucibleFightLoadsByRank();
		}

		if (!whole)
		{
			DefenseTrace.Line($"crucible fight {_fight}: cut short, cost you at least {percent} % of your HP without gear - "
				+ (heaviest ? "stored" : "not taken as its measure"));
		}

		if (!heaviest)
		{
			return;
		}

		_ = OtherConfiguration.SaveCrucibleFightLoads();
		DefenseTrace.Line($"crucible fight {_fight}: cost you {_fightLoad.Damage:F0} HP, {percent} % of your HP without gear - "
			+ "its heaviest so far, stored");
	}

	// A570: a campsite, or the board's end, closes the stretch of fights since the last one.
	private static void EndStretch()
	{
		if (_stretchFights > 0)
		{
			_stretches = (_stretches.Stretches + 1, _stretches.Fights + _stretchFights, _stretches.EnemySpaces + _stretchEnemySpaces);
			_stretchFights = 0;
			_stretchEnemySpaces = 0;
		}
	}

	/// <summary>
	/// K1 (A549, A582): how much more a hit on a weakness deals on this board - what this board has measured, held against the
	/// start value by the pairs behind it (A1250). 0 outside the Crucible before a measurement.
	/// </summary>
	internal static float WeaknessBonus
	{
		get
		{
			if (MeasuredWeaknessBonus is not { } measured)
			{
				return DataCenter.IsInCrucible ? WeaknessBonusStart : 0f;
			}

			return ((measured.Bonus * measured.Pairs) + (WeaknessBonusStart * WeaknessStartPairs))
				/ (measured.Pairs + WeaknessStartPairs);
		}
	}

	/// <summary>
	/// K1 (A549, A582): the weakness bonus measured in this area - per action and resistance grade that hit both a weakness
	/// and an enemy of that grade without it, the mean damage per potency on the weakness against the rest, weighted by the
	/// smaller of the two counts, and that weight in all, the pairs behind it; null until one has.
	/// </summary>
	internal static (float Bonus, int Pairs)? MeasuredWeaknessBonus
	{
		get
		{
			if (_measuredIn != DataCenter.TerritoryID)
			{
				return null;
			}

			double weighted = 0d;
			var pairs = 0;
			foreach (var (_, sums) in _perPotency)
			{
				if (sums.WeakHits == 0 || sums.OtherHits == 0 || sums.Other <= 0d)
				{
					continue;
				}

				var ratio = sums.Weak / sums.WeakHits / (sums.Other / sums.OtherHits);
				var weight = Math.Min(sums.WeakHits, sums.OtherHits);
				weighted += ratio * weight;
				pairs += weight;
			}

			return pairs > 0 ? (Math.Max(0f, (float)(weighted / pairs) - 1f), pairs) : null;
		}
	}

	/// <summary>
	/// Returns by how much the weakness bonus speeds the fall of an enemy of the fight in progress (K3) - one plus the
	/// bonus, before a measurement its start value, times the share of the player's side's damage in this fight that
	/// hit its weakness; 1 while it has none or no hit struck it.
	/// </summary>
	internal static float FallSpeedup(uint nameId)
	{
		var weakness = WeaknessOf(nameId);
		var bonus = WeaknessBonus;
		if (weakness == 0 || bonus <= 0f || _ownDamage <= 0d || !_ownDamageByElement.TryGetValue(weakness, out var dealt))
		{
			return 1f;
		}

		return 1f + (bonus * (float)(dealt / _ownDamage));
	}

	/// <summary>
	/// Returns the enemy's name as EnemyNames shows it, or "#" and the id when the sheet has no such row.
	/// </summary>
	internal static string EnemyName(uint nameId)
	{
		return Service.GetSheet<Lumina.Excel.Sheets.BNpcName>()?.GetRowOrDefault(nameId) is { } row
			? EnemyNames.Shown(row)
			: $"#{nameId}";
	}

	internal static string ElementName(uint element)
	{
		return _elementNames.TryGetValue(element, out var name) ? name : "nothing";
	}
}
