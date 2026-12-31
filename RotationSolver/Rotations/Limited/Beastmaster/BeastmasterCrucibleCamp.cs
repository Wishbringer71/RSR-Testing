using System.Globalization;
using System.Text.RegularExpressions;
using ECommons.DalamudServices;
using ECommons.UIHelpers.AtkReaderImplementations;
using FFXIVClientStructs.FFXIV.Client.UI;
using FFXIVClientStructs.FFXIV.Client.UI.Agent;
using FFXIVClientStructs.FFXIV.Component.GUI;
namespace RotationSolver.Rotations.Limited.Beastmaster;

/// <summary>
/// K10 of the Crucible (concept 21, "K10 – Zwischen den Kämpfen", Campsite, A564, A661): at a campsite RSR picks who rests
/// with the player - familiars only while the player's HP after the rest still carry the heaviest way to the next campsite,
/// each fight at its learned load, full HP where a fight on those ways was never measured; the number that brings the
/// familiars the most HP, the most hurt standing, unfed ones. Resting stays the player's click.
/// </summary>
public partial class BeastmasterRotation
{
	// The campsite window: AgentXBMPetParty active in this mode with XBMPetParty visible (Daedalus 74659a6, CrucibleAutoPilot,
	// in the field 25. and 27.10.2026). FFXIVClientStructs aad0de6 calls the mode "buy feed result", so every click is
	// checked against the selection it should have made.
	internal const uint CampsiteMode = 4;

	// The whole a rest shares among the player and the familiars resting, of each one's maximum HP, where no prompt of the
	// board was read: the smallest known (board 1: 90 % alone, 45 % each with one, 30 % with two - wiki, Daedalus' field
	// note, measured runs; the First Master's Board's sixth move shares 150 %, A667).
	private const float RestAloneShare = 0.9f;

	// The share the game's rest prompt offers, by the number of familiars resting ("Rest and recover 45% of HP for you
	// and your: ...", Addon 17660): any number before a percent sign, in any client language.
	private static readonly Regex OfferedShare = new(@"(?<share>\d+)\s*%", RegexOptions.Compiled);

	// A667: the whole read at a campsite of this run - board and space - which counts there at once.
	private static readonly Dictionary<(uint Board, int Node), float> _restPoolRead = [];

	// ClientStructs 0adb2e5 names the pet party's modes: 3 buy feed, 4 buy feed result, 5 feed detail. Daedalus saw the campsite
	// window in mode 4; with 3 or 5 seen since the window opened, or a feed in it, mode 4 is a feeding, not a campsite (A631).
	internal const uint FeedBuyMode = 3;
	internal const uint FeedDetailMode = 5;
	private static bool _feedFlow;
	private static List<int>? _campsiteRequested;
	private static string _finalRestTraced = string.Empty;

	/// <summary>One familiar the campsite window recommends to rest, and why.</summary>
	public readonly record struct CrucibleCampPick(BeastmasterPet Pet, float Share, Phrase Why);

	/// <summary>Whether the campsite window is open and RSR reads it.</summary>
	public static bool CrucibleCampOpen { get; private set; }

	/// <summary>What RSR selects here without a click, and why.</summary>
	public static Phrase CrucibleCampSummary { get; private set; } = Phrase.None;

	/// <summary>K14: at the last campsite before the final fight, who should rest for it; empty elsewhere.</summary>
	public static IReadOnlyList<CrucibleCampPick> CrucibleCampRecommendation { get; private set; } = [];

	/// <summary>K14: what the recommendation leaves the player with, for the window.</summary>
	public static Phrase CrucibleCampOutcome { get; private set; } = Phrase.None;

	/// <summary>K14: while a familiar is to be fed, the familiar the feed is meant for; empty otherwise.</summary>
	public static Phrase CrucibleFeedTarget { get; private set; } = Phrase.None;

	/// <summary>The window's "Apply": the recommendation is selected, one click at a time; resting stays the player's click.</summary>
	public static void RequestCrucibleCamp()
	{
		_campsiteRequested = [];
		foreach (var pick in CrucibleCampRecommendation)
		{
			_campsiteRequested.Add((int)pick.Pet);
		}

		_campsiteHeld = false;
	}

	private static int? _campsiteLimit;
	private static bool _campsiteHeld;
	private static string? _campsiteSelection;
	private static bool _campsiteSettled;
	private static DateTime _campsiteSince;
	private static string _campsiteTraced = string.Empty;
	private static (int Position, bool Select, int Before, DateTime At)? _campsiteClick;

	/// <summary>
	/// Clicks toward the campsite pick, one at a time: as many familiars as gain most while your HP after the rest
	/// carry the way to the next campsite; those the final fight needs first, then most gain, then least HP; fed ones
	/// only where it pays. Picks none while the no-rest bonus stands and no rest is needed; stops once you change it.
	/// Never rests.
	/// </summary>
	internal static unsafe void FollowCampsite(bool pick)
	{
		var party = AgentXBMPetParty.Instance();
		var player = Player;
		var screen = (AtkUnitBase*)Svc.GameGui.GetAddonByName("XBMPetParty").Address;
		var active = party != null && ((AgentInterface*)party)->IsAgentActive();
		var visible = screen != null && screen->IsVisible;
		_feedFlow = active && (_feedFlow || party->Mode is FeedBuyMode or FeedDetailMode
			|| (visible && new ReaderXBMPetParty(screen).FeedItem.ItemId != 0));
		if (active && visible)
		{
			NoteFeedSlots(party, screen);
		}

		FollowFeeding(party, screen, _feedFlow && visible && DataCenter.IsInCrucible);
		if (!pick || !DataCenter.IsInCrucible || InCombat || party == null || player == null || player.MaxHp == 0
			|| !active || party->Mode != CampsiteMode || !visible || _feedFlow)
		{
			CrucibleCampOpen = false;
			CrucibleCampSummary = Phrase.None;
			CrucibleCampRecommendation = [];
			CrucibleCampOutcome = Phrase.None;
			_campsiteRequested = null;
			_campsiteLimit = null;
			_campsiteHeld = false;
			_campsiteSelection = null;
			_campsiteSettled = false;
			_campsiteTraced = string.Empty;
			_campsiteClick = null;
			return;
		}

		CrucibleCampOpen = true;
		var selected = new List<int>();
		foreach (var chosen in party->SelectedPetIds.AsSpan())
		{
			selected.Add((int)chosen.PetId);
		}

		// While the rest prompt is open it speaks for the selection as it stands; nothing is clicked under it. A669: the
		// familiars selected that a rest fills (Lassi Simular) may not share the whole - the reading takes them as not sharing.
		var selectedPets = party->SelectedPets.AsSpan();
		var filling = 0;
		foreach (var position in selected)
		{
			if (position >= 0 && position < selectedPets.Length && RestFills((BeastmasterPet)selectedPets[position].PetId))
			{
				filling++;
			}
		}

		if (ReadOfferedShare(selected.Count, filling))
		{
			return;
		}

		var selection = string.Join(",", selected);
		var now = DateTime.UtcNow;

		// The selection flickers to the whole team as the window opens (Daedalus, in the field): RSR acts once it has
		// stood unchanged for a GCD, and only then takes a change it did not make as his.
		if (!_campsiteSettled)
		{
			if (selection != _campsiteSelection)
			{
				_campsiteSelection = selection;
				_campsiteSince = now;
				return;
			}

			if ((now - _campsiteSince).TotalSeconds < DataCenter.DefaultGCDTotal)
			{
				return;
			}

			_campsiteSettled = true;
		}

		if (_campsiteClick is { } click)
		{
			var took = selected.Contains(click.Position) == click.Select;
			if (!took && (now - click.At).TotalSeconds < DataCenter.DefaultGCDTotal)
			{
				return;
			}

			_campsiteClick = null;
			if (click.Select && (!took || selected.Count <= click.Before))
			{
				// The window refused one more, or took it in place of another: this campsite rests no more than before.
				_campsiteLimit = click.Before;
				DefenseTrace.Line($"crucible campsite: rests at most {click.Before} familiars here - the window "
					+ (took ? "took position " + click.Position + " in place of another" : "refused position " + click.Position));
			}
			else if (!took)
			{
				_campsiteHeld = true;
				DefenseTrace.Line($"crucible campsite: the selection did not follow the click on position {click.Position} - left to you");
			}

			_campsiteSelection = selection;
		}
		else if (selection != _campsiteSelection && !_campsiteHeld)
		{
			_campsiteHeld = true;
			DefenseTrace.Line($"crucible campsite: changed by hand to positions {selection} - kept for this campsite");
		}

		if (_campsiteHeld)
		{
			return;
		}

		_campsiteSelection = selection;

		// K15 (A691): while no rest has been taken in this run and the run needs none, walk on - a rest ends the bonus
		// Schlaflose Nächte (1,000).
		if (NoRestBonusStands && NeedsNoRestOrFeed(true, out var restless))
		{
			CrucibleCampSummary = Loc.Say($"RSR advises walking on without a rest - {restless}; a rest ends the bonus {BonusWords(CrucibleBoard.ScoreBonus.SleeplessSurvival)} (1,000 points)");
			CrucibleCampRecommendation = [];
			var advice = CrucibleCampSummary.ToString();
			if (_campsiteTraced != advice)
			{
				_campsiteTraced = advice;
				DefenseTrace.Line($"crucible campsite: {CrucibleCampSummary}");
			}

			return;
		}

		var pets = party->SelectedPets.AsSpan();
		var current = party->PetCurrentHealth;
		var max = party->PetMaxHealth;
		var rows = new ReaderXBMPetParty(screen).TeamEntries;
		if (rows.Count != pets.Length)
		{
			Hold($"crucible campsite: the window lists {rows.Count} familiars, the team {pets.Length} - left to you");
			return;
		}

		var hurt = new List<Resting>();
		var useLoss = LargestUseLossAhead();
		for (var i = 0; i < pets.Length && i < current.Length && i < max.Length; i++)
		{
			// The window's rows carry the feed; they are read only where their HP is the team's at the same position.
			if (rows[i].MaxHP != max[i] || rows[i].HP != current[i])
			{
				Hold($"crucible campsite: the window's HP of position {i} ({rows[i].HP}/{rows[i].MaxHP}) is not the team's "
					+ $"({current[i]}/{max[i]}) - left to you");
				return;
			}

			// A fallen familiar is not healed there, one at full HP takes a share for nothing.
			if (current[i] == 0 || current[i] >= max[i])
			{
				continue;
			}

			var fed = new List<ushort>();
			foreach (var entry in rows[i].FedItems)
			{
				if (entry.ItemId is > 0 and <= ushort.MaxValue)
				{
					fed.Add((ushort)entry.ItemId);
				}
			}

			var (keeps, fills, feedHp, feedTaken) = FeedAtRest(fed.ToArray());
			var full = keeps || rows[i].FedCurrent == 0 ? max[i] : max[i] / Math.Max(feedHp, float.Epsilon);
			hurt.Add(new Resting(i, (BeastmasterPet)pets[i].PetId, ShortForFinal((BeastmasterPet)pets[i].PetId, current[i]),
				current[i], max[i], full, fills, rows[i].FedCurrent > 0 && !keeps, feedTaken));
		}

		// As many as the player's HP after the rest allow and the campsite takes, chosen anew for each number: what each gets
		// falls with everyone who joins, and with it who gains by resting.
		var self = player.CurrentHp / (float)player.MaxHp;
		var resting = 0;
		var bestGain = 0f;
		var wanted = new List<int>();
		_campsiteLimit ??= CrucibleRoute.CampsiteLimit();
		var need = StretchNeed();
		for (var n = 1; n <= hurt.Count && (_campsiteLimit is not { } limit || n <= limit); n++)
		{
			var share = RestShare(n);
			if (!Carries(self + share, need) || RestedBy(hurt, share, useLoss) is not { } able || able.Count < n)
			{
				continue;
			}

			var gain = 0f;
			for (var i = 0; i < n; i++)
			{
				gain += able[i].Brings(share, useLoss);
			}

			if (gain > bestGain)
			{
				bestGain = gain;
				resting = n;
				wanted.Clear();
				for (var i = 0; i < n; i++)
				{
					wanted.Add(able[i].Position);
				}
			}
		}

		hurt = RestedBy(hurt, RestShare(1), useLoss);
		CrucibleCampSummary = resting > 0
			? Loc.Say($"RSR selects {DescribeResting(pets, wanted, current, max)} - {Outcome(self + RestShare(resting), need)}")
			: hurt.Count == 0
				? Loc.Say("RSR selects nobody - no familiar here is standing, short of HP and gains by a rest what its feed is worth")
				: Loc.Say($"RSR selects nobody - {Shortfall(self, need)}");
		var ranked = new List<(int Position, float Share, bool Short, BeastmasterPet Pet)>(hurt.Count);
		foreach (var familiar in hurt)
		{
			ranked.Add((familiar.Position, familiar.Now / familiar.Max, familiar.Short, familiar.Pet));
		}

		RecommendForFinal(ranked, self);

		// The window's "Apply": the player's choice from the recommendation, clicked toward like RSR's own.
		if (_campsiteRequested is { } requested)
		{
			wanted.Clear();
			for (var i = 0; i < pets.Length; i++)
			{
				if (requested.Contains((int)pets[i].PetId))
				{
					wanted.Add(i);
				}
			}
		}

		// One click toward the pick: take off whoever should not rest, then add the next one to rest.
		var target = -1;
		var add = false;
		foreach (var position in selected)
		{
			if (!wanted.Contains(position))
			{
				target = position;
				break;
			}
		}

		for (var i = 0; target < 0 && i < wanted.Count; i++)
		{
			if (!selected.Contains(wanted[i]))
			{
				target = wanted[i];
				add = true;
			}
		}

		if (target < 0)
		{
			var plan = string.Join(",", wanted);
			if (plan != _campsiteTraced)
			{
				_campsiteTraced = plan;
				DefenseTrace.Line(resting > 0
					? $"crucible campsite: rest with {resting} ({DescribeResting(pets, wanted, current, max)}) - "
						+ $"{Outcome(self + RestShare(resting), need)}, {RestShare(resting):P0} each brings them {bestGain:P0} of their HP in all"
					: hurt.Count == 0
						? "crucible campsite: rest alone - no familiar here is standing, short of HP and gains by a rest what its feed is worth"
						: _campsiteLimit == 0
							? "crucible campsite: rest alone - this campsite takes no familiar"
							: $"crucible campsite: rest alone - {Shortfall(self, need)} ({RestShare(1):P0} each)");
			}

			return;
		}

		ReadOnlySpan<int> sent = [1, target];
		var values = stackalloc AtkValue[sent.Length];
		for (var i = 0; i < sent.Length; i++)
		{
			values[i] = default;
			values[i].Type = AtkValueType.Int;
			values[i].Int = sent[i];
		}

		screen->FireCallback((uint)sent.Length, values, true);
		_campsiteClick = (target, add, selected.Count, now);

		static void Hold(string why)
		{
			_campsiteHeld = true;
			CrucibleCampSummary = Phrase.Raw(why);
			DefenseTrace.Line(why);
		}
	}

	// A hurt familiar at the campsite: its HP and maximum now, the maximum a rest leaves it (without its feed, unless a Lily
	// Simular keeps it), whether the rest fills it (Lassi Simular), whether it loses its feed there and the damage that
	// feed takes off.
	private readonly record struct Resting(int Position, BeastmasterPet Pet, bool Short, float Now, float Max, float FullAfter,
		bool Fills, bool LosesFeed, float FeedTaken)
	{
		// What a rest of `each` of its HP brings it, as a share of its maximum now; 0 where it should not rest. One that loses
		// its feed is weighed by its effective HP now, and without the Lassi Simular rests only so as not to fall: where
		// the costliest use ahead (`useLoss`) could fell it now and no more after the rest (A669, A1241).
		public float Brings(float each, float useLoss)
		{
			var after = Fills ? FullAfter : Math.Min(FullAfter, Now + (each * FullAfter));
			if (!LosesFeed)
			{
				return (after - Now) / Max;
			}

			return Fills || (Now <= useLoss * FeedTaken && after > useLoss)
				? Math.Max(0f, after - (Now / Math.Max(FeedTaken, float.Epsilon))) / Max
				: 0f;
		}
	}

	// The familiars a rest of `each` brings something, in K11's order (concept 21, A590): one the final fight needs and that is short of HP
	// for it, then the most a rest brings, then the least HP.
	private static List<Resting> RestedBy(List<Resting> hurt, float each, float useLoss)
	{
		var able = new List<Resting>(hurt.Count);
		foreach (var familiar in hurt)
		{
			if (familiar.Brings(each, useLoss) > 0f)
			{
				able.Add(familiar);
			}
		}

		able.Sort((a, b) => a.Short != b.Short ? b.Short.CompareTo(a.Short)
			: b.Brings(each, useLoss).CompareTo(a.Brings(each, useLoss)) is var byGain && byGain != 0 ? byGain
			: (a.Now / a.Max).CompareTo(b.Now / b.Max));
		return able;
	}

	// The most HP a use of a familiar has cost in a fight that can still come, the final fight's included; 0 before any was
	// measured.
	private static float LargestUseLossAhead()
	{
		var largest = FinalLossPerUse;
		if (CrucibleRoute.BattlesAhead() is { } ahead)
		{
			foreach (var battle in ahead)
			{
				largest = Math.Max(largest, CrucibleBoard.UseLossIn(battle) ?? 0u);
			}
		}

		return largest;
	}

	/// <summary>
	/// K10 (A661, A1240): the HP the heaviest way from where the run stands to the next campsite asks for - the final fight
	/// included on a way without one. The smaller of two that each suffice: every fight with the heaviest damage it ever
	/// dealt the player, which carries him with nobody healing him, or its net loss and deepest dip above the potion line,
	/// which counts the familiars' healing. Null where a fight on those ways was never measured or the ways are unknown.
	/// </summary>
	internal static float? StretchNeed()
	{
		return SmallerNeed(CrucibleRoute.WorstAhead(true, LoadNow), CrucibleRoute.WorstNeedAhead(true, NeedNow));
	}

	/// <summary>As <see cref="StretchNeed()"/>, from the finished space <paramref name="from"/> of the board, for the way ahead.</summary>
	internal static float? StretchNeed(int from)
	{
		return SmallerNeed(CrucibleRoute.WorstAhead(from, true, true, LoadNow), CrucibleRoute.WorstNeedAhead(from, true, true, NeedNow));
	}

	/// <summary>
	/// Returns the smaller of the raw damage load and the healed need plus the potion HP threshold, as a share of
	/// maximum HP. Returns the raw load, null included, when either is unknown.
	/// </summary>
	private static float? SmallerNeed(float? raw, float? healed)
	{
		return raw is { } load && healed is { } need ? Math.Min(load, need + Service.Config.UseHpPotionsPercent) : raw;
	}

	/// <summary>
	/// K10 (A661): the heaviest damage <paramref name="battle"/> ever dealt the player, as a share of his maximum HP with the
	/// gear worn now - the learned share without gear, times the damage he takes, over his raised maximum (his
	/// vulnerabilities by kind left out: the learned share carries no kind, so it errs high); null before it was measured.
	/// </summary>
	internal static float? LoadNow(uint battle)
	{
		var (hp, taken, _, _) = WornFactors();
		return CrucibleBoard.BattleLoad(battle) is { } bare ? bare * taken / Math.Max(hp, float.Epsilon) : null;
	}

	// K10 (A661): whether the player's HP after a rest (a share, above 1 when the rest would fill more than he misses) carry
	// the way ahead - above its load, or full where that is unknown or a full bar or more.
	internal static bool Carries(float after, float? need)
	{
		return need is { } stretch && stretch < 1f ? after > stretch : after >= 1f;
	}

	/// <summary>
	/// Returns the text for the HP the player leaves a campsite with: full, or the share reached against what the
	/// heaviest way to the next rest asks for.
	/// </summary>
	private static Phrase Outcome(float after, float? need)
	{
		return after >= 1f
			? Loc.Say("you come out at full HP")
			: Loc.Say($"you come out at {after:P0}, above the {need ?? 1f:P0} the heaviest way to the next rest asks for");
	}

	/// <summary>
	/// Returns the text that says why resting with a familiar would not leave the player enough HP: below what the way
	/// asks for, a fight there never measured, or a full bar needed.
	/// </summary>
	private static Phrase Shortfall(float self, float? need)
	{
		var one = Math.Min(1f, self + RestShare(1));
		return need is { } stretch && stretch < 1f
			? Loc.Say($"with a familiar you would come out at {one:P0}, not above the {stretch:P0} the heaviest way to the next rest asks for")
			: need == null
				? Loc.Say($"with a familiar you would come out at {one:P0}, not full - a fight on the ways to the next rest was never measured with RSR")
				: Loc.Say($"with a familiar you would come out at {one:P0}, not full - the way to the next rest asks for a full bar");
	}

	/// <summary>
	/// The share of his maximum HP each of the player and <paramref name="familiars"/> familiars recover in one rest: the
	/// whole of this campsite as read here, else the smallest whole read on this board, else the smallest known, divided
	/// among everyone resting, at most all of one's HP (concept 21, K10 Campsite, A667).
	/// </summary>
	private static float RestShare(int familiars)
	{
		return Math.Min(1f, RestPool() / (1 + familiars));
	}

	/// <summary>
	/// Returns the share of maximum HP the current campsite restores in all: the value read here this session, else the
	/// one stored for the board, else a default constant.
	/// </summary>
	private static float RestPool()
	{
		var board = CrucibleRoute.LastBattle.Board;
		if (_restPoolRead.TryGetValue((board, CrucibleRoute.Current), out var here))
		{
			return here;
		}

		lock (OtherConfiguration.CrucibleCampPoolsGate)
		{
			return OtherConfiguration.CrucibleCampPools.TryGetValue(board, out var percent)
				? percent / (float)CrucibleBoard.PercentScale
				: RestAloneShare;
		}
	}

	// The rest prompt, while the campsite window is open: the share it offers for the familiars selected now, of which
	// <paramref name="filling"/> a rest fills (A669: taken as not sharing the whole - the smaller whole). True while a prompt
	// is open over the window.
	/// <summary>
	/// Returns whether a prompt is open over the campsite window. From a rest prompt it learns the campsite's whole
	/// from the share offered for the familiars selected (those a rest fills taken as not sharing), stores the smallest
	/// per board, and marks that a rest was offered, which ends the no-rest bonus.
	/// </summary>
	private static unsafe bool ReadOfferedShare(int familiars, int filling)
	{
		var prompt = (AddonSelectYesno*)Svc.GameGui.GetAddonByName("SelectYesno").Address;
		if (prompt == null || !prompt->IsVisible)
		{
			return false;
		}

		if (prompt->PromptText == null
			|| OfferedShare.Match(prompt->PromptText->NodeText.ToString()) is not { Success: true } match
			|| !float.TryParse(match.Groups["share"].Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var percent))
		{
			// The question on leaving without a rest names no share and gives no bonus up (A1535).
			return true;
		}

		// K15 (A691): the game offers the rest's share - the prompt before a rest.
		NoteRestOffered();

		// Capped at all of one's HP, a share tells only "at least": the whole is known from a share below it.
		var share = percent / (float)CrucibleBoard.PercentScale;
		var key = (CrucibleRoute.LastBattle.Board, CrucibleRoute.Current);
		var pool = share * (1 + familiars - filling);
		if (share < 1f && (!_restPoolRead.TryGetValue(key, out var known) || known != pool))
		{
			var expected = RestShare(familiars);
			_restPoolRead[key] = pool;
			DefenseTrace.Line($"crucible campsite: the game offers {share:P0} each with {familiars} familiars, RSR expected {expected:P0}"
				+ (filling > 0 ? $" ({filling} of them filled by their feed, counted as not sharing)" : string.Empty)
				+ $" - a rest here shares {pool:P0}");
			var whole = (int)Math.Round(pool * CrucibleBoard.PercentScale);
			var learned = false;
			lock (OtherConfiguration.CrucibleCampPoolsGate)
			{
				if (!OtherConfiguration.CrucibleCampPools.TryGetValue(key.Board, out var stored) || whole < stored)
				{
					OtherConfiguration.CrucibleCampPools[key.Board] = whole;
					learned = true;
				}
			}

			if (learned)
			{
				_ = OtherConfiguration.SaveCrucibleCampPools();
			}
		}

		return true;
	}

	// K14 (A631): at the last campsite before the final fight, the familiars that should rest for it - healers and protectors
	// of the final fight's plan first, then the rest of that plan, then the others by their share of HP - as many as the
	// campsite takes, with the share the player comes out with.
	private static void RecommendForFinal(List<(int Position, float Share, bool Short, BeastmasterPet Pet)> hurt, float self)
	{
		if (CrucibleRoute.CampsiteAfterAnotherBattle() != false || hurt.Count == 0)
		{
			CrucibleCampRecommendation = [];
			CrucibleCampOutcome = Phrase.None;
			return;
		}

		var ranked = new List<(int Position, float Share, bool Short, BeastmasterPet Pet)>(hurt);
		ranked.Sort((a, b) =>
		{
			var order = FinalHealers.Contains(b.Pet).CompareTo(FinalHealers.Contains(a.Pet));
			if (order == 0)
			{
				order = FinalTeam.Contains(b.Pet).CompareTo(FinalTeam.Contains(a.Pet));
			}

			return order != 0 ? order : a.Share.CompareTo(b.Share);
		});

		var count = Math.Min(ranked.Count, _campsiteLimit ?? ranked.Count);
		var picks = new List<CrucibleCampPick>();
		for (var i = 0; i < count; i++)
		{
			var (_, share, _, pet) = ranked[i];
			picks.Add(new CrucibleCampPick(pet, share, FinalHealers.Contains(pet)
				? Loc.Say("heals or protects in the final fight's plan")
				: FinalTeam.Contains(pet) ? Loc.Say("fights in the final fight's plan") : Loc.Say("the most hurt of the others")));
		}

		CrucibleCampRecommendation = picks;
		var traced = string.Join(", ", picks.ConvertAll(static pick => pick.Pet.ToString()));
		if (traced != _finalRestTraced)
		{
			_finalRestTraced = traced;
			DefenseTrace.Line($"crucible campsite: last before the final fight - for it rest with {traced} "
				+ $"(final plan {string.Join(", ", FinalTeam)}, healers {string.Join(", ", FinalHealers)}; at most {_campsiteLimit?.ToString() ?? "unknown"})");
		}

		var each = RestShare(count);
		var after = Math.Min(1f, self + each);
		CrucibleCampOutcome = Loc.Say($"Last campsite before the final fight: each gets {each:P0} of their HP; you come out at {after:P0}")
			+ (after < 1f ? Loc.Say($" instead of full (resting alone: {Math.Min(1f, self + RestShare(0)):P0})") : Phrase.None)
			+ (FinalTeam.Count == 0 ? Loc.Say(" - no final-fight plan yet (it is made at a horn screen before another fight)") : Phrase.None);

	}

	// K14 (A631): while a familiar is to be fed, the one the feed is meant for - the familiar of the final fight's plan the feed
	// suits best (BeastmasterCrucibleShop) - shown, never clicked.
	private static unsafe void FollowFeeding(AgentXBMPetParty* party, AtkUnitBase* screen, bool feeding)
	{
		if (!feeding || party == null || screen == null)
		{
			CrucibleFeedTarget = Phrase.None;
			return;
		}

		var item = (ushort)new ReaderXBMPetParty(screen).FeedItem.ItemId;
		CrucibleFeedTarget = item == 0 ? Loc.Say("Feeding: no feed read in the window") : FeedTargetText(item);
	}

	/// <summary>
	/// Lists the familiars at the given team positions with current and maximum HP, comma-separated, for the campsite
	/// texts.
	/// </summary>
	private static string DescribeResting(Span<AgentXBMPetParty.PartyEntry> pets, List<int> wanted, Span<uint> current, Span<uint> max)
	{
		var parts = new List<string>();
		foreach (var position in wanted)
		{
			parts.Add($"{FamiliarName((BeastmasterPet)pets[position].PetId)} ({current[position]}/{max[position]})");
		}

		return string.Join(", ", parts);
	}
}
