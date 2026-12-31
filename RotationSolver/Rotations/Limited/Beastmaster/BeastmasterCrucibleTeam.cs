using ECommons.DalamudServices;
using FFXIVClientStructs.FFXIV.Client.UI.Agent;

namespace RotationSolver.Rotations.Limited.Beastmaster;

/// <summary>
/// K7, "Ziel des Laufs" (concept 21, A804): what a Crucible run plays for - the team RSR
/// recommends follows it (A806: the goals differ in the team alone - on the board every goal plays safe, then for the
/// highest score). Stored by name in the rotation's settings.
/// </summary>
public enum CrucibleGoal : byte
{
	/// <summary>Every place below the level limit - the board's cap, or the next board's recommended rank where higher (A822) -, the lowest first; above it only while endangered; offered only with a familiar below the limit, else played as <see cref="SafeWin"/> (A821).</summary>
	[Description("Level")]
	Level,

	/// <summary>The full team, the lowest as long as passing is safe; the strongest in place of the weakest while endangered or unmeasured.</summary>
	[Description("Safe win")]
	SafeWin,

	/// <summary>The strongest, as few as are not endangered; a team of one kin where it scores more.</summary>
	[Description("Score")]
	Score,
}

/// <summary>
/// K7 of the Crucible (concept 21, "K7: Kader auf Wunsch", A563): with the team screen open, the team RSR recommends
/// for the board, and on request the steps that make the team that - one TogglePet at a time.
/// </summary>
public partial class BeastmasterRotation
{
	// Familiars that heal or protect you on the horns before a boss. With one, a danger that came after its stint found
	// none in 36 of 324 modelled fights; with two, no danger was covered worse than with his own horns, at 0.3 % of the
	// boss's potency on average where none came (bst_assign_model.py, 04.11.2026). B5 and K6 put that many on the horns
	// before a boss; K7 takes that many into the team.
	internal const int BossSafeFamiliars = 2;

	/// <summary>One recommended familiar and why: what it brings to the board, and whether it is in the team already.</summary>
	public readonly record struct CrucibleTeamPick(BeastmasterPet Pet, Phrase Why, bool InTeam);

	/// <summary>The name of the rotation setting that holds the goal of a Crucible run (A804).</summary>
	public const string CrucibleGoalSetting = "CrucibleGoal";

	/// <summary>K7, "Ziel des Laufs" (A804): the goal of the run, as the rotation's setting holds it; set every frame.</summary>
	public static CrucibleGoal CrucibleGoalNow { get; private protected set; } = CrucibleGoal.Level;

	/// <summary>
	/// K7 (A804): sets the goal of a Crucible run in <paramref name="rotation"/>'s setting, as the settings window would;
	/// false when the rotation has no such setting.
	/// </summary>
	public static bool ChooseCrucibleGoal(ICustomRotation rotation, CrucibleGoal goal)
	{
		foreach (var config in rotation.Configs)
		{
			if (config.Name == CrucibleGoalSetting)
			{
				config.Value = typeof(CrucibleGoal).GetField(goal.ToString())?.GetCustomAttribute<DescriptionAttribute>()?.Description
					?? goal.ToString();
				if (CrucibleGoalNow != goal)
				{
					DefenseTrace.Line($"crucible team: goal {goal} (was {CrucibleGoalNow})");
				}

				CrucibleGoalNow = goal;
				return true;
			}
		}

		return false;
	}

	/// <summary>K7 (A821): which goals hold on the board of the open team screen - Level, Safe win, Score.</summary>
	public static (bool Level, bool SafeWin, bool Score) CrucibleGoalsOffered { get; private set; } = (true, true, true);

	/// <summary>K7 (A821): the goal the recommendation plays on this board - the chosen one, or Safe win (Score) in its stead.</summary>
	public static CrucibleGoal CrucibleGoalPlayed { get; private set; } = CrucibleGoal.Level;

	/// <summary>K7 (A821): why the chosen goal is not offered on this board; empty when it is.</summary>
	public static Phrase CrucibleGoalWhyNot { get; private set; } = Phrase.None;

	/// <summary>K7 team size (A698): why the recommendation holds as many familiars as it does - the score's bonus for a smaller team, or why not.</summary>
	public static Phrase CrucibleTeamSizeNote { get; private set; } = Phrase.None;

	// K7 team size (A698): the team sizes of "In Unterzahl" I to III, read from their conditions ("Clear the board with a team
	// of 6 or 7 familiars."), once.
	private static List<(int Min, int Max, CrucibleBoard.ScoreBonus Bonus, string Name)>? _squads;
	private static readonly System.Text.RegularExpressions.Regex SquadSizes =
		new(@"team of (?<min>\d+) (?:or|to) (?<max>\d+) familiars", System.Text.RegularExpressions.RegexOptions.CultureInvariant);

	/// <summary>
	/// Returns the team size ranges that earn the three small-team score bonuses, read once from the English score
	/// bonus sheet and sorted by size; leaves out a bonus whose text does not match.
	/// </summary>
	private static List<(int Min, int Max, CrucibleBoard.ScoreBonus Bonus, string Name)> Squads()
	{
		if (_squads != null)
		{
			return _squads;
		}

		var squads = new List<(int Min, int Max, CrucibleBoard.ScoreBonus Bonus, string Name)>();
		var sheet = Svc.Data.GetExcelSheet<Lumina.Excel.Sheets.XBMScoreBonus>(Dalamud.Game.ClientLanguage.English);
		foreach (var bonus in new[] { CrucibleBoard.ScoreBonus.SquadI, CrucibleBoard.ScoreBonus.SquadII, CrucibleBoard.ScoreBonus.SquadIII })
		{
			if (sheet?.GetRowOrDefault((uint)bonus) is { } row
				&& SquadSizes.Match(row.Unknown1.ToString()) is { Success: true } size)
			{
				squads.Add((int.Parse(size.Groups["min"].Value, System.Globalization.CultureInfo.InvariantCulture),
					int.Parse(size.Groups["max"].Value, System.Globalization.CultureInfo.InvariantCulture), bonus, row.Unknown0.ToString()));
			}
		}

		squads.Sort((a, b) => a.Max.CompareTo(b.Max));
		return _squads = squads;
	}

	// K7 (A703, A807): the HP the team screen shows for each familiar of the team as it stands, and the HP they show per
	// point of vitality at the rank they fight with on this board - a familiar outside the team counts its vitality there
	// times that (concept 21, "Ziel des Laufs"); 0 per point while the screen shows none with a known rank.
	private static unsafe TeamHealth ShownHealth(List<TeamCandidate> all, int sync)
	{
		var shown = new Dictionary<BeastmasterPet, uint>();
		var party = AgentXBMPetParty.Instance();
		if (party != null)
		{
			var team = party->SelectedPets.AsSpan();
			for (var i = 0; i < team.Length && i < party->PetMaxHealth.Length; i++)
			{
				if ((BeastmasterPet)team[i].PetId != BeastmasterPet.None && party->PetMaxHealth[i] > 0)
				{
					shown[(BeastmasterPet)team[i].PetId] = party->PetMaxHealth[i];
				}
			}
		}

		// A807: the ratio the game shows, not a figure in the code - floor(VIT x 6.7) in all 57 measured pairs. The
		// smallest pair's: a stale rank too low raises a pair's ratio and would give every other familiar too many HP.
		var perVitality = 0d;
		foreach (var candidate in all)
		{
			if (shown.TryGetValue(candidate.Pet, out var hp)
				&& CrucibleBoard.FamiliarVitality(candidate.Pet, CrucibleBoard.FightingRank(candidate.Rank, candidate.OverRank, sync)) is > 0 and var vit
				&& (perVitality <= 0d || (double)hp / vit < perVitality))
			{
				perVitality = (double)hp / vit;
			}
		}

		// Each candidate's HP once for this pass: as shown, else its vitality at its fighting rank times the shown ratio,
		// rounded down (at most a point or two below the game's floor(VIT x 6.7) - the safe side); 0 where neither is known.
		var health = new Dictionary<BeastmasterPet, uint>(all.Count);
		foreach (var candidate in all)
		{
			health[candidate.Pet] = shown.TryGetValue(candidate.Pet, out var hp) ? hp
				: (uint)Math.Floor(perVitality * CrucibleBoard.FamiliarVitality(candidate.Pet,
					CrucibleBoard.FightingRank(candidate.Rank, candidate.OverRank, sync)));
		}

		return new TeamHealth(health, perVitality);
	}

	// K7 (A807): each candidate's HP on this board, and the HP per point of vitality the team screen shows.
	private readonly record struct TeamHealth(Dictionary<BeastmasterPet, uint> Health, double PerVitality)
	{
		public uint Of(TeamCandidate candidate) => Health.GetValueOrDefault(candidate.Pet);
	}

	// K7 (A703, A729): whether the first `n` of `picks` carry every use of a familiar measured on this board - with a team as
	// strong as they are, or weaker - with the one of fewest HP in reserve; null while no run on the board measured them.
	private static bool? CarriesLosses(uint board, List<TeamCandidate> picks, int n, TeamHealth health, out List<uint> uses)
	{
		var sync = CrucibleBoard.SyncRank(board);
		long ranks = 0;
		for (var i = 0; i < n; i++)
		{
			ranks += CrucibleBoard.FightingRank(picks[i].Rank, picks[i].OverRank, sync);
		}

		uses = CrucibleBoard.FamiliarUseLossesOf(board, CrucibleBoard.RankStep(ranks, n));
		if (uses.Count == 0 || health.PerVitality <= 0d || n < 1)
		{
			return null;
		}

		var left = new List<uint>();
		for (var i = 0; i < n; i++)
		{
			left.Add(health.Of(picks[i]));
		}

		left.Sort();
		left.RemoveAt(0);
		foreach (var use in uses)
		{
			var best = -1;
			for (var i = 0; i < left.Count; i++)
			{
				if (left[i] > use && (best < 0 || left[i] > left[best]))
				{
					best = i;
				}
			}

			if (best < 0)
			{
				return false;
			}

			left[best] -= use;
		}

		return true;
	}

	// Z29 (A1062): of the runs counted for a board at a team's rank step or below, how many the team would have won, the
	// points their falls left on average over those won, and whether only runs played at its size or smaller counted (a
	// lost one among them turns the replays off).
	private readonly record struct RunOdds(int Won, int Runs, double FallPoints, bool MeasuredOnly);

	// Z29 (A1062): more than half of the runs counted.
	private static bool Majority(RunOdds odds) => odds.Won > odds.Runs - odds.Won;

	// Z29 (A1062): the familiars of `picks` the horn choice sends in (K6) - none of them, then all -, and their rank step, as
	// the danger check counts them (TeamEndangered, CarriesLosses).
	private static int FighterStep(uint board, List<TeamCandidate> picks, int recommended, List<TeamCandidate> fighters)
	{
		fighters.Clear();
		foreach (var pick in picks)
		{
			if (pick.OverRank || pick.Rank >= recommended)
			{
				fighters.Add(pick);
			}
		}

		if (fighters.Count == 0)
		{
			fighters.AddRange(picks);
		}

		var sync = CrucibleBoard.SyncRank(board);
		long ranks = 0;
		foreach (var fighter in fighters)
		{
			ranks += CrucibleBoard.FightingRank(fighter.Rank, fighter.OverRank, sync);
		}

		return fighters.Count > 0 ? CrucibleBoard.RankStep(ranks, fighters.Count) : 0;
	}

	private static readonly List<TeamCandidate> _oddsFighters = [];
	private static readonly List<long> _replayLeft = [];
	private static readonly List<int> _replayUses = [];

	// Z29 (A1062): the points the familiars' falls leave - No Beast Left Behind with none, Willing Sacrifice III, II and I with
	// one, two and three (XBMScoreBonus rows 3 down to 0), none past that.
	private static int FallPoints(uint board, int falls)
		=> falls >= 0 && falls <= (int)CrucibleBoard.ScoreBonus.NoBeastLeftBehind
			? CrucibleBoard.BonusPoints(board, (uint)((int)CrucibleBoard.ScoreBonus.NoBeastLeftBehind - falls))
			: 0;

	// Z29 (A1062, concept 21, "Score mit Risiko"): the team's chance over the runs kept for `board` at its rank step or
	// below - a lost run without a rank step read counts for every team. A run counts as won where it was won with a team
	// known to be no larger (measured, with its falls), or won with none fallen, every use kept, and the team's fighters
	// carry its uses (Replays); a won run neither measured at this size nor replayable is left out, any other counts as not
	// won. Once a run with a team of this size or smaller was lost here, only such runs count. Null while fewer than
	// RunsForChance count, or no HP is shown.
	private static RunOdds? RunChance(uint board, List<TeamCandidate> picks, int recommended, TeamHealth health)
	{
		if (health.PerVitality <= 0d || picks.Count == 0)
		{
			return null;
		}

		var step = FighterStep(board, picks, recommended, _oddsFighters);
		var runs = 0;
		var won = 0;
		var points = 0d;
		var measuredRuns = 0;
		var measuredWon = 0;
		var measuredPoints = 0d;
		var lostMeasured = false;
		foreach (var run in CrucibleBoard.FamiliarRunsOf(board))
		{
			if (run.RankStep <= 0 ? run.Won : run.RankStep > step)
			{
				continue;
			}

			var measured = run.TeamSize > 0 && run.TeamSize <= picks.Count;
			if (measured)
			{
				measuredRuns++;
				lostMeasured |= !run.Won;
				if (run.Won)
				{
					measuredWon++;
					measuredPoints += FallPoints(board, run.Falls);
				}
			}

			if (!run.Won)
			{
				runs++;
				continue;
			}

			if (measured)
			{
				runs++;
				won++;
				points += FallPoints(board, run.Falls);
				continue;
			}

			if (run.Falls > 0 || !run.Complete)
			{
				// Won with a larger or unknown team: a fall's use is kept only up to the fall, and an incomplete run lacks
				// uses - neither tells what this team would have done.
				if (run.Falls > 0)
				{
					runs++;
				}

				continue;
			}

			runs++;
			if (Replays(run.Uses, _oddsFighters, health))
			{
				won++;
				points += FallPoints(board, 0);
			}
		}

		if (lostMeasured)
		{
			(runs, won, points) = (measuredRuns, measuredWon, measuredPoints);
		}

		return runs >= CrucibleBoard.RunsForChance ? new RunOdds(won, runs, won > 0 ? points / won : 0d, lostMeasured) : null;
	}

	// Z29 (A1062): whether `fighters` carry a kept run's uses - the largest first onto the one with the most HP left above it,
	// HP kept from fight to fight, no rest.
	private static bool Replays(List<int> uses, List<TeamCandidate> fighters, TeamHealth health)
	{
		_replayLeft.Clear();
		foreach (var fighter in fighters)
		{
			_replayLeft.Add(health.Of(fighter));
		}

		_replayUses.Clear();
		_replayUses.AddRange(uses);
		_replayUses.Sort((a, b) => b.CompareTo(a));
		foreach (var use in _replayUses)
		{
			var best = -1;
			for (var i = 0; i < _replayLeft.Count; i++)
			{
				if (_replayLeft[i] > use && (best < 0 || _replayLeft[i] > _replayLeft[best]))
				{
					best = i;
				}
			}

			if (best < 0)
			{
				return false;
			}

			_replayLeft[best] -= use;
		}

		return true;
	}

	// Z29 (A1062): the points a team's size brings in a won run - `squad` (In Unterzahl) and what its falls left on average
	// over its runs won; without odds none falls (the envelope carries the losses with one in reserve). The win chance is
	// the bound Score keeps (Majority); within it the most points, not an expectation over lost runs.
	private static double TeamValue(uint board, int squad, RunOdds? odds)
		=> squad + (odds is { } counted ? counted.FallPoints : FallPoints(board, 0));

	// Z28 (A1062): whether a team of this size or a smaller one carried `board` in a run kept - won, none fallen, at this
	// team's rank step or below. Safe win shrinks only to such a size; the losses alone extrapolate from larger teams.
	private static bool MeasuredSize(uint board, List<TeamCandidate> picks, int recommended)
	{
		var step = FighterStep(board, picks, recommended, _oddsFighters);
		foreach (var run in CrucibleBoard.FamiliarRunsOf(board))
		{
			if (run.Won && run.Falls == 0 && run.RankStep > 0 && run.RankStep <= step && run.TeamSize > 0
				&& run.TeamSize <= picks.Count)
			{
				return true;
			}
		}

		return false;
	}

	/// <summary>
	/// K7 "Leveln" (A806, summing up A579, A796, A805): every place goes to a familiar below the
	/// board's cap (its sync rank) - first those that heal or protect as B5 asks before the boss and the interrupter, then
	/// the lowest in rank. With fewer of them than places, the lowest at or above the cap fill one by one while the team is
	/// endangered: it does not carry the board's measured losses at its rank step with one in reserve, counted on the
	/// familiars the horn choice sends in - at least the recommended rank (K6) - and unmeasured counts as endangered. A full
	/// team below the cap that is measured endangered takes, for its weakest place, the lowest outside that fights
	/// stronger - below the cap first, a role only for the same role (Strengthen). Empty with no familiar behind in rank (<paramref name="laggers"/> 0).
	/// <paramref name="learning"/> receives each familiar that lags behind: true when it fights only when too few others live.
	/// </summary>
	/// <summary>
	/// K7 (A822): the rank Level levels up to on <paramref name="board"/> - its cap, and where a next
	/// board follows, that board's recommended rank when it lies higher: below it a familiar fights there only when too few
	/// others live (K6).
	/// </summary>
	private static int LevelLimit(uint board)
	{
		var sync = CrucibleBoard.SyncRank(board);
		var next = board + 1;
		return CrucibleBoard.SyncRank(next) > 0 ? Math.Max(sync, CrucibleBoard.RecommendedRank(next)) : sync;
	}

	/// <summary>
	/// K7 (A899: the whole roster leveled evenly for the next boards): with none below this board's
	/// level limit, the next board on which familiars of known rank stand below its limit - up to its cap they draw the full
	/// share of a run, above a cap half and less (measured in the result windows, A899). Names it as the game's board screen
	/// does; empty when no later board has one. Which boards he has unlocked RSR does not read: the note chooses nothing.
	/// </summary>
	private static Phrase LevelsElsewhere(uint board, List<TeamCandidate> candidates)
	{
		for (var next = board + 1; CrucibleBoard.SyncRank(next) > 0; next++)
		{
			var limit = LevelLimit(next);
			var count = 0;
			foreach (var candidate in candidates)
			{
				count += candidate.Rank > 0 && candidate.Rank < limit ? 1 : 0;
			}

			if (count > 0)
			{
				return Loc.Say($" {count} level on the board recommended for rank {CrucibleBoard.RecommendedRank(next)} (sync from {CrucibleBoard.SyncRank(next)}).");
			}
		}

		return Phrase.None;
	}

	// K7 (A822): the familiars of known rank below the level limit.
	private static HashSet<BeastmasterPet> BelowLimit(List<TeamCandidate> all, int sync, int limit)
	{
		var below = new HashSet<BeastmasterPet>();
		foreach (var candidate in all)
		{
			if (TrueRank(candidate, sync, out var known) is var rank && known && rank < limit)
			{
				_ = below.Add(candidate.Pet);
			}
		}

		return below;
	}

	/// <summary>
	/// Builds the Crucible team for leveling: low-rank familiars and role holders first, stronger ones where the team
	/// would be in danger. Fills learning with those below maximum rank; returns an empty list when nobody lags behind.
	/// </summary>
	private static List<TeamCandidate> LevelTeam(uint board, int size, List<TeamCandidate> all, Dictionary<uint, int> weight,
		KinNeeds needs, List<BeastmasterPet> team, TeamHealth health, Dictionary<BeastmasterPet, bool> learning, out Phrase note,
		out int laggers)
	{
		var maxRank = CrucibleBoard.MaxRank;
		var sync = CrucibleBoard.SyncRank(board);
		var recommended = CrucibleBoard.RecommendedRank(board);
		laggers = 0;
		foreach (var candidate in all)
		{
			var rank = TrueRank(candidate, sync, out var known);
			laggers += rank > 0 && (known ? rank < maxRank : sync < maxRank) ? 1 : 0;
		}

		if (laggers == 0)
		{
			note = Loc.Say("No familiar lags behind in rank: the team for the board's fights and the score.");
			return [];
		}

		// In order: below the level limit - the roles, then the lowest -, then at or above it, the lowest first (A822: the
		// limit is the cap, or the next board's recommended rank where that lies higher).
		var limit = LevelLimit(board);
		var belowLimit = BelowLimit(all, sync, limit);
		var order = ChooseTeam(new List<TeamCandidate>(all), all.Count, weight, needs, LastRunTeam(team), out _, sync, recommended,
			belowLimit);
		var chosen = new List<TeamCandidate>(size);
		var above = new List<TeamCandidate>();
		var roles = RoleHolders(order, needs);
		foreach (var pick in order)
		{
			if (chosen.Count < size && (BelowCap(pick) || roles.ContainsKey(pick.Pet)))
			{
				chosen.Add(pick);
			}
			else if (!BelowCap(pick))
			{
				above.Add(pick);
			}
		}

		var filled = 0;
		var swapped = 0;
		var next = 0;
		while (chosen.Count < size && next < above.Count && TeamEndangered(board, chosen, recommended, health) != false)
		{
			chosen.Add(above[next++]);
			filled++;
		}

		if (chosen.Count == size)
		{
			// The rest of the order (below the cap, then at or above it, the lowest first) - the lowest that fights stronger.
			var outside = new List<TeamCandidate>();
			foreach (var pick in order)
			{
				if (!chosen.Contains(pick))
				{
					outside.Add(pick);
				}
			}

			swapped = Strengthen(board, chosen, outside, needs, sync, recommended, health, false);
		}

		var below = 0;
		foreach (var pick in chosen)
		{
			below += BelowCap(pick) ? 1 : 0;
		}

		var offHorns = 0;
		foreach (var pick in chosen)
		{
			var rank = TrueRank(pick, sync, out var known);
			if (rank > 0 && (known ? rank < maxRank : sync < maxRank))
			{
				var learns = !pick.OverRank && pick.Rank < recommended;
				learning[pick.Pet] = learns;
				offHorns += learns ? 1 : 0;
			}
		}

		var squad = SquadPoints(board, chosen.Count);
		note = (limit > sync
				? Loc.Say($"{below} below the next board's recommended rank ({limit}) level")
				: Loc.Say($"{below} below the board's cap ({sync}) level"))
			+ (filled > 0 ? Loc.Say($"; {filled} at or above it fill places") : Phrase.None)
			+ (swapped > 0 ? Loc.Say($"; {swapped} stronger in place of weaker ones") : Phrase.None)
			+ (filled + swapped > 0
				? Loc.Say(" - against danger: the team below the limit does not carry the losses measured on this board, or none are measured yet")
				: Phrase.None)
			+ Loc.Say($"; {offHorns} below the recommended rank ({recommended}) fight only when too few others live")
			+ (chosen.Count < size && squad > 0 ? Loc.Say($"; {chosen.Count} familiars bring {squad} points for a small team") : Phrase.None)
			+ Phrase.Raw(".");
		return chosen;

		bool BelowCap(TeamCandidate candidate) => belowLimit.Contains(candidate.Pet);
	}

	// K7 (A806): the one danger check of every goal - whether the familiars the horn choice sends in (over the sync or at
	// least the recommended rank, K6) do not carry the board's measured losses at their rank step with one in reserve; null
	// while unmeasured.
	private static bool? TeamEndangered(uint board, List<TeamCandidate> picks, int recommended, TeamHealth health)
		=> TeamEndangered(board, picks, recommended, health, out _);

	// A1059: the same check, with the uses it weighed - largest first, empty while unmeasured.
	private static bool? TeamEndangered(uint board, List<TeamCandidate> picks, int recommended, TeamHealth health,
		out List<uint> uses)
	{
		var fighters = new List<TeamCandidate>(picks.Count);
		foreach (var pick in picks)
		{
			if (pick.OverRank || pick.Rank >= recommended)
			{
				fighters.Add(pick);
			}
		}

		// With none that fights: endangered where losses are measured, unknown where not.
		var carries = fighters.Count > 0 ? CarriesLosses(board, fighters, fighters.Count, health, out uses)
			: CarriesLosses(board, picks, picks.Count, health, out uses) == null ? null : false;
		return carries == null ? null : !carries.Value;
	}

	// K7 (A806, the best bonus; A1059): smaller than the board's size only for points - the healers and the interrupter
	// first, then for each weakness of the board the strongest that hits it anew, then the most HP at the rank they fight
	// with (A807); from the fewest that carry the board's measured losses with one in reserve, the largest of the same
	// points for a small team. With no points from a smaller size, or unmeasured (the safe side), the full size - fewer
	// would only give up reserve: the highest fighting rank first and the weaknesses among equals, a stronger one in the
	// weakest place only while that team is measured endangered (Strengthen). Still endangered after that, the largest
	// smaller team that carries.
	// Z29 (A1062): by the odds (Score), a size whose odds over the runs counted exceed half wins where it brings the most
	// points in a won run (RiskSize); while those runs are kept, the losses' envelope no longer shrinks the team. With no
	// familiar at the board's cap (Z32), only sizes measured not endangered count among them. By the envelope (Level once
	// all stand on the top rank) the losses' envelope with one in reserve, never the odds. Measured (Safe win, Z28), the
	// envelope shrinks only to a size measured to carry (MeasuredSize).
	private static ScorePick ScoreTeam(uint board, int size, List<TeamCandidate> pool, Dictionary<uint, int> weight,
		KinNeeds needs, List<BeastmasterPet> team, TeamHealth health, TeamSizing sizing)
	{
		var risk = sizing != TeamSizing.Measured;
		var sync = CrucibleBoard.SyncRank(board);
		var recommended = CrucibleBoard.RecommendedRank(board);
		var order = ChooseTeam(new List<TeamCandidate>(pool), pool.Count, weight, needs, LastRunTeam(team), out var roles, -Math.Max(sync, 1),
			recommended, null, health);
		var full = Math.Min(size, order.Count);
		var measured = false;
		if (sizing is TeamSizing.Odds or TeamSizing.SafeOdds
			&& RiskSize(board, order, full, roles, recommended, health, sizing == TeamSizing.SafeOdds, out measured) is { } riskPick)
		{
			return riskPick;
		}

		// `carrying` the fewest the envelope says carry the losses - the places that fight (Fixed); `fewest` the fewest a
		// team may shrink to, which under Safe win must also have been measured to carry (A1062).
		var keep = full;
		var fewest = 0;
		var carrying = 0;
		for (var n = Math.Max(Math.Min(roles, full), 1); n < full; n++)
		{
			if (TeamEndangered(board, order.GetRange(0, n), recommended, health) == false)
			{
				if (carrying == 0)
				{
					carrying = n;
				}

				if (risk || MeasuredSize(board, order.GetRange(0, n), recommended))
				{
					fewest = n;
					break;
				}
			}
		}

		var points = fewest > 0 && !measured ? SquadPoints(board, fewest) : 0;
		if (points > 0)
		{
			// The largest of the same step that is still measured to carry - more in reserve at no cost in points; the full
			// number counts where it lies in that step (a team of one kin of at most seven).
			keep = fewest;
			for (var n = fewest + 1; n <= full && SquadPoints(board, n) == points; n++)
			{
				if (TeamEndangered(board, order.GetRange(0, n), recommended, health) == false
					&& (risk || n == full || MeasuredSize(board, order.GetRange(0, n), recommended)))
				{
					keep = n;
				}
			}

			if (keep < full)
			{
				return new ScorePick(order.GetRange(0, keep), fewest, 0, Math.Max(Math.Min(roles, keep), fewest), null);
			}
		}

		var byRank = ChooseTeam(new List<TeamCandidate>(pool), pool.Count, weight, needs, LastRunTeam(team), out var core, -Math.Max(sync, 1),
			recommended);
		var chosen = byRank.GetRange(0, full);
		var swapped = Strengthen(board, chosen, byRank.GetRange(full, byRank.Count - full), needs, sync, recommended, health, false);
		if (carrying > 0 && TeamEndangered(board, chosen, recommended, health) == true)
		{
			// The team that would play is measured endangered where a smaller one carries: the full team reads its losses at
			// its own rank step, and the weaker it adds lower that step onto heavier runs. The largest that carries - the
			// most reserve -, points or none; under Safe win first the largest also measured to carry, else the largest the
			// same envelope that calls the full team endangered says carries (A1062).
			var largest = 0;
			for (var n = full; n >= carrying; n--)
			{
				if (TeamEndangered(board, order.GetRange(0, n), recommended, health) != false)
				{
					continue;
				}

				if (risk || MeasuredSize(board, order.GetRange(0, n), recommended))
				{
					largest = n;
					break;
				}

				largest = Math.Max(largest, n);
			}

			if (largest > 0)
			{
				return new ScorePick(order.GetRange(0, largest), fewest, 0, Math.Max(Math.Min(roles, largest), carrying), null);
			}
		}

		// A1062 (review of Z28): the places that carry - the core, and the fewest the envelope says carry the losses.
		return new ScorePick(chosen, fewest, swapped, Math.Min(Math.Max(core, carrying), full), null);
	}

	// Z29 (A1062, concept 21, "Score mit Risiko"): of the sizes from the full one down to the core in Score's order, those
	// whose odds over the runs counted exceed half, the one of the most points in a won run (TeamValue), the larger on a tie.
	// `measured` once any size has odds. A pick only where it lies in a higher step of squad points than the full size -
	// else the full size plays as before. `safeOnly` (Z32: no familiar at the cap) admits only sizes measured not endangered.
	private static ScorePick? RiskSize(uint board, List<TeamCandidate> order, int full, int core, int recommended,
		TeamHealth health, bool safeOnly, out bool measured)
	{
		measured = false;
		var best = 0;
		var bestValue = double.MinValue;
		RunOdds bestOdds = default;
		for (var n = full; n >= Math.Max(Math.Min(core, full), 1); n--)
		{
			var team = order.GetRange(0, n);
			if (RunChance(board, team, recommended, health) is not { } odds)
			{
				continue;
			}

			measured = true;
			if (!Majority(odds) || safeOnly && TeamEndangered(board, team, recommended, health) != false)
			{
				continue;
			}

			var value = TeamValue(board, SquadPoints(board, n), odds);
			if (value > bestValue)
			{
				best = n;
				bestValue = value;
				bestOdds = odds;
			}
		}

		return best > 0 && SquadPoints(board, best) > SquadPoints(board, full)
			? new ScorePick(order.GetRange(0, best), best, 0, best, bestOdds)
			: null;
	}

	// K7 (A1059, A1060): a Score team - `Fewest` the fewest that carry the board's measured losses, 0 when none smaller does;
	// `Swapped` the stronger ones taken into the full team; `Fixed` the leading places that carry the weaknesses, the roles
	// and the losses (the core, or the fewest that carry), which a familiar that still levels never takes (Safe win).
	// `Odds` (Z29, A1062): the odds over the runs counted that chose the size under Score; null where the losses' envelope did.
	/// <summary>
	/// A team chosen for score, with the smallest size that carries the measured losses, how many stronger familiars
	/// were swapped in, how many leading places are fixed, and the run odds that decided the size, if any.
	/// </summary>
	private readonly record struct ScorePick(List<TeamCandidate> Team, int Fewest, int Swapped, int Fixed, RunOdds? Odds);

	// K7 (Z28, Z29, Z32; concept 21, "Angebotene Ziele"): how a team's size is chosen. Odds - Score with a familiar at the
	// board's cap; SafeOdds - Score with none there, the odds only among sizes and teams measured not endangered; Envelope -
	// Level once all stand on the top rank, the losses' envelope with one in reserve and no odds; Measured - Safe win.
	private enum TeamSizing : byte
	{
		Odds,
		SafeOdds,
		Envelope,
		Measured,
	}

	// K7 (Z27, Z28, A1060): Safe win's familiars that still level - below the level limit, of known rank, the lowest first -
	// each into a place behind `fixedPlaces`, from the last, kept only while the team stays measured not endangered; the
	// size, and with it the points for a small team, never changes. None while the team is not measured safe. A role place
	// keeps its holder; so does the last in the team that hits a weakness of the board (A1062). Each placed into `learning`
	// as Level marks it: true where it fights only when too few others live. The number placed.
	private static int AddLaggers(uint board, List<TeamCandidate> chosen, int fixedPlaces, List<TeamCandidate> all,
		HashSet<BeastmasterPet> belowLimit, KinNeeds needs, Dictionary<uint, int> weight, int sync, int recommended,
		TeamHealth health, Dictionary<BeastmasterPet, bool> learning)
	{
		if (TeamEndangered(board, chosen, recommended, health) != false)
		{
			return 0;
		}

		var laggers = new List<TeamCandidate>();
		foreach (var candidate in all)
		{
			if (belowLimit.Contains(candidate.Pet) && !chosen.Exists(pick => pick.Pet == candidate.Pet))
			{
				laggers.Add(candidate);
			}
		}

		laggers.Sort((a, b) => TrueRank(a, sync, out _).CompareTo(TrueRank(b, sync, out _)));
		var roles = RoleHolders(chosen, needs);
		var added = 0;
		for (var place = chosen.Count - 1; place >= fixedPlaces && laggers.Count > 0; place--)
		{
			var held = chosen[place];
			if (roles.ContainsKey(held.Pet) || belowLimit.Contains(held.Pet) || LastHitter(chosen, place, weight))
			{
				continue;
			}

			for (var i = 0; i < laggers.Count; i++)
			{
				chosen[place] = laggers[i];
				if (TeamEndangered(board, chosen, recommended, health) == false)
				{
					learning[laggers[i].Pet] = !laggers[i].OverRank && laggers[i].Rank < recommended;
					laggers.RemoveAt(i);
					added++;
					break;
				}

				chosen[place] = held;
			}
		}

		return added;
	}

	// A1062 (review of Z28): whether the familiar at `place` is the only one of `team` that hits some weakness of the board.
	private static bool LastHitter(List<TeamCandidate> team, int place, Dictionary<uint, int> weight)
	{
		foreach (var element in team[place].Hits)
		{
			if (!weight.ContainsKey(element))
			{
				continue;
			}

			var others = false;
			for (var i = 0; i < team.Count && !others; i++)
			{
				others = i != place && team[i].Hits.Contains(element);
			}

			if (!others)
			{
				return true;
			}
		}

		return false;
	}

	// K7 (A1059, A1060): why a Score team - or Safe win's, which starts from it - has its size.
	// A1062: with `laggers`, those places hold familiars that still level, not the strongest (review of Z28); with the odds
	// of Z29, the runs kept that chose the size.
	private static Phrase SizeReason(Phrase goal, ScorePick pick, int size, int pool, uint board, int laggers = 0)
	{
		var count = pick.Team.Count;
		var squad = SquadPoints(board, count);
		var who = laggers > 0 ? Loc.Say($"{count - laggers} of the strongest and {laggers} that still level") : Loc.Say($"the {count} strongest");
		return pick.Odds is { } odds
			? Loc.Say($"{goal}: {who} would have won {odds.Won} of {odds.Runs} runs counted on this board")
				+ (odds.MeasuredOnly ? Loc.Say(" (only runs played at this size or smaller, one of them lost)") : Phrase.None)
				+ Loc.Say($" - {squad} points for a small team; more than half, the most points in a won run")
			: squad > 0
			? Loc.Say($"{goal}: {who} carry the losses measured on this board with one in reserve - {squad} points for a small team")
				+ (count > pick.Fewest ? Loc.Say($"; {pick.Fewest} would carry, {count} keep those points with more in reserve") : Phrase.None)
			: count < Math.Min(size, pool)
				? Loc.Say($"{goal}: {who} - the full team is measured not to carry this board, these carry it with one in reserve")
			: pick.Fewest > 0
				? Loc.Say($"{goal}: the full team of {count} - {pick.Fewest} would carry the losses measured on this board, and no smaller team brings points")
				: Loc.Say($"{goal}: the full team of {count} - no smaller team is measured to carry this board");
	}

	// K7 (A1059): the losses a team is weighed against - those the danger check reads for the familiars the horn choice sends
	// in -, for the reason in the trace.
	private static Phrase MeasuredLosses(uint board, List<TeamCandidate> team, int recommended, TeamHealth health)
	{
		_ = TeamEndangered(board, team, recommended, health, out var uses);
		if (uses.Count == 0)
		{
			return Loc.Say(" (no losses measured for this team yet)");
		}

		long sum = 0;
		foreach (var use in uses)
		{
			sum += use;
		}

		return Loc.Say($" (losses measured for this team: {sum} HP over {uses.Count} uses, the heaviest {uses[0]})");
	}

	// K7 (A807): what a familiar adds on the horns - its HP at the rank it fights with, which the danger turns on (at one rank
	// vitality spans 130 to 197 among familiars), or that rank while the screen shows no HP per vitality; none below the
	// recommended rank (K6). A1059: Score orders by it to shrink the team, as Strengthen swaps by it. Counted in points of
	// vitality (HP over the shown ratio, rounded): the team shows its HP exactly, the others are estimated up to two below
	// (ShownHealth), and in HP a familiar in the team always won over an equal one outside - over the turns (Z9) and the
	// weaknesses. Whether a team carries stays counted in HP (CarriesLosses).
	private static long FightStrength(TeamCandidate candidate, int recommended, int sync, TeamHealth health)
		=> !(candidate.OverRank || candidate.Rank >= recommended) ? 0
			: health.PerVitality > 0d ? (long)Math.Round(health.Of(candidate) / health.PerVitality)
			: CrucibleBoard.FightingRank(candidate.Rank, candidate.OverRank, sync);

	// K7 (A806, A807; the lowest go first unless the team is endangered): while the team is endangered (with
	// `unknownEndangers`, also while unmeasured), the first of `outside` - in its order, the lowest first - that is
	// stronger takes the team's weakest place, one at a time: the fewest HP at the rank it fights with, at equal the later
	// in the team's order (the one it wanted last); a place that holds a role only goes to one that holds the same. The
	// number of such swaps.
	private static int Strengthen(uint board, List<TeamCandidate> team, List<TeamCandidate> outside, KinNeeds needs, int sync,
		int recommended, TeamHealth health, bool unknownEndangers)
	{
		var swaps = 0;
		while (TeamEndangered(board, team, recommended, health) is var danger && (danger == true || (unknownEndangers && danger == null)))
		{
			var roles = RoleHolders(team, needs);
			var place = -1;
			var stronger = -1;
			var weakest = long.MaxValue;

			// From the end: at equal strength the later place is found first and kept.
			for (var i = team.Count - 1; i >= 0; i--)
			{
				var strength = Strength(team[i]);
				if (strength >= weakest)
				{
					continue;
				}

				var role = roles.GetValueOrDefault(team[i].Pet);
				for (var j = 0; j < outside.Count; j++)
				{
					if (Strength(outside[j]) > strength && Holds(outside[j], role))
					{
						place = i;
						stronger = j;
						weakest = strength;
						break;
					}
				}
			}

			if (place < 0)
			{
				break;
			}

			team[place] = outside[stronger];
			outside.RemoveAt(stronger);
			swaps++;
		}

		return swaps;

		long Strength(TeamCandidate candidate) => FightStrength(candidate, recommended, sync, health);
	}

	// K7 (A807, A971): the roles a familiar of the team holds - healing or protecting before the boss (B5), and the kin a
	// mechanic of the board asks for (interrupting, K4; dispelling, cleansing, ignoring a knockback); None for no kin role.
	private readonly record struct TeamRole(bool Safe, BeastmasterKinType Kin);

	// K7 (A807, A971): whether `candidate` can take a place holding `role` - a kin role only with the same kin.
	private static bool Holds(TeamCandidate candidate, TeamRole role)
		=> (!role.Safe || candidate.Safe)
		&& (role.Kin == BeastmasterKinType.None || KinOf(candidate.Pet) == role.Kin);

	// K7 (A806, A807, A971): the roles in a team, counted as the order counts them (ChooseTeam) - the first two that heal or
	// protect, and the first familiar of each kin the board asks for; a healer of such a kin holds both, and one among the
	// first two that heal holds its kin's role. A third healer, or a second of a kin, holds none.
	private static Dictionary<BeastmasterPet, TeamRole> RoleHolders(List<TeamCandidate> team, KinNeeds needs)
	{
		var roles = new Dictionary<BeastmasterPet, TeamRole>();
		var safe = 0;
		var seen = new HashSet<BeastmasterKinType>();
		foreach (var pick in team)
		{
			var kin = KinOf(pick.Pet);
			var role = new TeamRole(pick.Safe && safe < BossSafeFamiliars,
				needs.Asks(kin) && !seen.Contains(kin) ? kin : BeastmasterKinType.None);
			safe += pick.Safe ? 1 : 0;
			_ = seen.Add(kin);
			if (role.Safe || role.Kin != BeastmasterKinType.None)
			{
				roles[pick.Pet] = role;
			}
		}

		return roles;
	}

	// K7 (A803, A799): a familiar's true rank - the higher of the game's and the last result window's; `known` false when
	// neither gives one, or one that contradicts the game's flag above the sync - then a familiar above the sync stands at
	// the sync, one below it at 0 (no place without a rank).
	private static int TrueRank(TeamCandidate candidate, int sync, out bool known)
	{
		var rank = Math.Max(candidate.Rank, CrucibleBoard.KnownRank(candidate.Pet));
		if (candidate.OverRank && rank <= sync)
		{
			known = false;
			return Math.Max(sync, 0);
		}

		known = rank > 0;
		return rank;
	}

	// K7: rank and role of each familiar of the last recommendation, for the trace line of a requested team.
	private static readonly Dictionary<BeastmasterPet, string> _teamRanks = [];

	// K7 (A806): the team the screen showed when it opened, null while it is closed.
	private static List<BeastmasterPet>? _teamAtOpen;

	// K7 (A806): the last run's team for the turns among equals - the one the screen showed when it opened, else the one now.
	private static List<BeastmasterPet> LastRunTeam(List<BeastmasterPet> now) => _teamAtOpen ?? now;

	// K7 (A803): where each candidate's rank came from - the game, the last result window, or neither.
	private static readonly Dictionary<BeastmasterPet, string> _rankSources = [];

	private static List<BeastmasterPet>? _teamWanted;

	/// <summary>K7 (A821): whether a requested team is still being set, one toggle at a time.</summary>
	public static bool CrucibleTeamRequestRunning => _teamWanted != null;
	private static (BeastmasterPet Pet, bool Add, DateTime At)? _teamLastToggle;
	private static readonly HashSet<BeastmasterPet> _teamRefused = [];

	/// <summary>What the team change did last, for the window.</summary>
	public static Phrase CrucibleTeamStatus { get; private set; } = Phrase.None;

	/// <summary>The recommendation while the team screen is open, computed in the update (it asks the game for ranks);
	/// the window only reads it. Empty while the screen is closed.</summary>
	public static IReadOnlyList<CrucibleTeamPick> CrucibleTeamRecommendation { get; private set; } = [];

	/// <summary>
	/// Whether the Crucible's team screen is open: the pet-party agent active, not in the horn screen, with a board in
	/// ContentId (Daedalus 74659a6, CrucibleRosterLoader), and not on a board - the team is fixed for the run, and there the
	/// same agent stands at the campsite, while feeding and between fights (A634).
	/// <paramref name="board"/> is that XBMContent row.
	/// </summary>
	public static unsafe bool CrucibleTeamScreenOpen(out uint board)
	{
		board = 0;
		var party = AgentXBMPetParty.Instance();
		if (DataCenter.IsInCrucible || party == null || !((AgentInterface*)party)->IsAgentActive()
			|| party->Mode == CrucibleBoard.HornScreenMode || party->ContentId == 0)
		{
			return false;
		}

		board = party->ContentId;
		return true;
	}

	/// <summary>The team as the screen lists it now.</summary>
	public static unsafe List<BeastmasterPet> CrucibleTeamNow()
	{
		var team = new List<BeastmasterPet>();
		var party = AgentXBMPetParty.Instance();
		if (party == null)
		{
			return team;
		}

		foreach (var member in party->SelectedPets.AsSpan())
		{
			if (member.PetId != 0 && member.PetId <= byte.MaxValue)
			{
				team.Add((BeastmasterPet)member.PetId);
			}
		}

		return team;
	}

	/// <summary>
	/// K7: the team RSR recommends for <paramref name="board"/> - as many as it holds; first as many that heal or protect as
	/// B5 wants before a boss, then one by one the familiar that hits the weakness of the most enemies of the board's fights
	/// not yet covered (each enemy of a weakness counts one, shared by the familiars already chosen that hit it); at equal
	/// worth one above the board's rank first, then the higher true rank, then one in the team already. The
	/// <paramref name="goal"/> (A804) decides the rest: under <see cref="CrucibleGoal.Level"/> familiars that lag behind
	/// fill the team (A796), under <see cref="CrucibleGoal.Score"/> it shrinks for the score where the measured losses allow
	/// it (A698, A699, A1062), under <see cref="CrucibleGoal.SafeWin"/> it takes Score's team, smaller only to a size measured
/// to carry, and strengthens it while it is not measured safe (Z28, A1060, A1062).
	/// </summary>
	internal static unsafe List<CrucibleTeamPick> RecommendCrucibleTeam(uint board, CrucibleGoal goal)
	{
		// A1059: each pass says its own reason; a board without a size kept the last screen's, and the trace repeated it.
		CrucibleTeamSizeNote = Phrase.None;
		var picks = new List<CrucibleTeamPick>();
		var size = CrucibleBoard.TeamSize(board);
		if (size <= 0)
		{
			return picks;
		}

		var weight = new Dictionary<uint, int>();
		var interrupting = false;
		foreach (var fight in CrucibleBoard.FightsOfBoard(board))
		{
			// K4 (A587, A1215): a fight with an interrupt asks for a Soulkin familiar (Soul Crush); A971:
			// with the kin BossModReborn names for the board's opponents (KinNeeds.Of below).
			interrupting |= CrucibleBoard.CastsInterruptibly(fight);
			foreach (var enemy in CrucibleBoard.EnemiesOf(fight))
			{
				if (enemy.Weakness != 0)
				{
					weight[enemy.Weakness] = weight.GetValueOrDefault(enemy.Weakness) + 1;
				}
			}
		}

		var needs = KinNeeds.Of(board, interrupting);
		var team = CrucibleTeamNow();
		var party = AgentXBMPetParty.Instance();
		var candidates = new List<TeamCandidate>();
		_teamRanks.Clear();
		_rankSources.Clear();
		foreach (var pet in Enum.GetValues<BeastmasterPet>())
		{
			if (pet == BeastmasterPet.None || _teamRefused.Contains(pet) || FamiliarUnlocked(pet) != true || FamiliarOf(pet) is not { } profile)
			{
				continue;
			}

			var safe = profile.TrickHeals || profile.ReleaseHeals || profile.ReleaseProtects || profile.BorrowProtects;
			var overRank = party != null && party->IsPetOverSyncedRank((uint)pet);
			// A803: the higher of the game's rank and the last result window's (A799); the trace names which.
			var game = CrucibleBoard.PetRank(party, pet);
			var learned = CrucibleBoard.KnownRank(pet);
			_rankSources[pet] = game > 0 && game >= learned ? "game" : learned > 0 ? "learned" : "unknown";
			candidates.Add(new TeamCandidate(pet, ElementsOf(profile), safe, overRank, Math.Max(game, learned)));
		}

		// A1018: a familiar below the sync the game gives no rank and no result window has shown has never stood in a run - it
		// is new, on the lowest rank -, as long as the game gave a rank for another in this query (on 14.11.2026 every query
		// gave 0). Without it a freshly caught Behemoth and Dullahan read 0 and stayed out of a Level team.
		var anyGame = false;
		foreach (var pet in _rankSources.Keys)
		{
			anyGame |= _rankSources[pet] == "game";
		}

		for (var i = 0; anyGame && i < candidates.Count; i++)
		{
			if (candidates[i].Rank == 0 && !candidates[i].OverRank)
			{
				candidates[i] = candidates[i] with { Rank = NewFamiliarRank };
				_rankSources[candidates[i].Pet] = "new";
			}
		}

		var all = new List<TeamCandidate>(candidates);

		// A804: the window says when no rank is known at all - then leveling counts by the board's sync alone.
		var anyRank = false;
		foreach (var candidate in candidates)
		{
			anyRank |= candidate.Rank > 0;
		}

		// A806: the goals differ in the team alone. Level - every place below the board's cap, above
		// it only against danger; Safe win - the lowest as long as passing is safe; Score - the best, as few as pass safely.
		var learning = new Dictionary<BeastmasterPet, bool>();
		var leveled = false;
		List<TeamCandidate> chosen = [];
		var recommended = CrucibleBoard.RecommendedRank(board);
		var sync = CrucibleBoard.SyncRank(board);
		var health = ShownHealth(all, sync);

		// A821: only the goals that hold on this board are offered. Level while a familiar of known
		// rank stands below the level limit (A822: the cap, or the next board's recommended rank) - else it has no place to fill, and Safe win takes more familiars along (all on
		// the highest rank: Score without its odds). Score where one has reached the cap; with none there, only while its team
		// is measured not endangered. A goal chosen and not offered plays as Safe win here.
		var belowCap = false;
		var reachedCap = false;
		var allAtTop = candidates.Count > 0;
		var levelLimit = LevelLimit(board);
		foreach (var candidate in candidates)
		{
			var rank = TrueRank(candidate, sync, out var known);
			belowCap |= known && rank < levelLimit;
			reachedCap |= rank >= sync && (known || candidate.OverRank);
			allAtTop &= known && rank >= CrucibleBoard.MaxRank;
		}

		// Z32: with none at the cap, Score chooses only among sizes and teams measured not endangered (SafeOdds), and is
		// offered where the team it would play is measured not endangered - its odds alone are not a safe pass.
		var scoreSizing = reachedCap ? TeamSizing.Odds : TeamSizing.SafeOdds;
		var scoreOffered = reachedCap
			|| ScoreTeam(board, size, all, weight, needs, team, health, scoreSizing) is var offered
				&& TeamEndangered(board, GambitTeam(all, size, weight, needs, team, board, offered.Team, offered.Team.Count, health,
					scoreSizing) is { } offeredKin ? offeredKin.Team : offered.Team, recommended, health) == false;
		CrucibleGoalsOffered = (belowCap, true, scoreOffered);
		var chosenGoal = goal;
		goal = goal switch
		{
			CrucibleGoal.Level when !belowCap => allAtTop && scoreOffered ? CrucibleGoal.Score : CrucibleGoal.SafeWin,
			CrucibleGoal.Score when !scoreOffered => CrucibleGoal.SafeWin,
			_ => goal,
		};
		CrucibleGoalPlayed = goal;
		CrucibleGoalWhyNot = chosenGoal == goal ? Phrase.None
			: chosenGoal == CrucibleGoal.Level
				? Loc.Say($"Level is not offered: no familiar of known rank stands below {levelLimit}, this board's cap or the next board's recommended rank; plays as {GoalWords(goal)}.")
					+ LevelsElsewhere(board, candidates)
				: Loc.Say("Score is not offered: no familiar has reached this board's cap, and no team it would play is measured to pass safely; plays as Safe win.");

		if (goal == CrucibleGoal.Level && party != null)
		{
			chosen = LevelTeam(board, size, all, weight, needs, team, health, learning, out var levelNote, out var laggers);
			leveled = laggers > 0;
			CrucibleTeamSizeNote = levelNote;
		}

		if (goal == CrucibleGoal.SafeWin)
		{
			// Z28 (A1060): a safe win, then the most points, then familiars that still level. Score's team by the losses'
			// envelope, smaller only to a size measured to carry (A1062, not Score's odds); while it is not
			// measured safe - endangered or unmeasured -, the lowest outside that fights stronger takes its weakest place, a
			// role only for the same role (Strengthen). Measured safe: a team of one kin where that one is measured safe too,
			// else familiars that still level in the places behind the core and the fewest that carry (AddLaggers).
			var pick = ScoreTeam(board, size, all, weight, needs, team, health, TeamSizing.Measured);
			chosen = pick.Team;
			var swapped = pick.Swapped;
			GambitPick? gambit = null;
			if (TeamEndangered(board, chosen, recommended, health) != false)
			{
				var lowFirst = ChooseTeam(new List<TeamCandidate>(all), all.Count, weight, needs, LastRunTeam(team), out _, int.MaxValue,
					recommended);
				var outside = new List<TeamCandidate>();
				foreach (var candidate in lowFirst)
				{
					if (!chosen.Exists(member => member.Pet == candidate.Pet))
					{
						outside.Add(candidate);
					}
				}

				swapped += Strengthen(board, chosen, outside, needs, sync, recommended, health, true);
			}
			else if (GambitTeam(all, size, weight, needs, team, board, chosen, chosen.Count, health, TeamSizing.Measured) is { } kinTeam)
			{
				gambit = kinTeam;
				chosen = kinTeam.Team;
			}

			var laggers = gambit == null
				? AddLaggers(board, chosen, pick.Fixed, all, BelowLimit(all, sync, LevelLimit(board)), needs, weight, sync, recommended,
					health, learning)
				: 0;
			CrucibleTeamSizeNote = gambit is { } kin
				? Loc.Say("Safe win") + Phrase.Raw(": ") + kin.Note
				: SizeReason(Loc.Say("Safe win"), pick with { Team = chosen }, size, all.Count, board, laggers)
					+ (swapped > 0 ? Loc.Say($"; {swapped} stronger in place of low ones - the team does not carry the losses measured on this board, "
						+ $"or none are measured yet") : Phrase.None)
					+ (laggers > 0 ? Loc.Say($"; {laggers} that still level in places held in reserve - the team still carries these losses") : Phrase.None)
					+ (TeamEndangered(board, chosen, recommended, health) == true
						? Loc.Say("; still measured not to carry this board - no stronger one outside for a role place") : Phrase.None);
			CrucibleTeamSizeNote += MeasuredLosses(board, chosen, recommended, health) + Phrase.Raw(".");
		}
		else if (!leveled)
		{
			// Score, and Level once none lags behind: the strongest first, smaller only for points - with the runs kept, the
			// size of the most points in a won run among those that would have won more than half of them (Z29, A1062);
			// before, only as far as the board's measured losses are carried with one in reserve; unmeasured, the full team
			// (the safe side).
			// Level once all stand on the top rank (after the highest rank): the envelope with one in reserve, never Score's odds.
			var sizing = chosenGoal == CrucibleGoal.Level ? TeamSizing.Envelope : scoreSizing;
			var pick = ScoreTeam(board, size, all, weight, needs, team, health, sizing);
			chosen = pick.Team;

			// A1059: the size, why, and the losses it was weighed against - the trace of a full team gave no reason for it.
			CrucibleTeamSizeNote = (goal == CrucibleGoal.Level ? CrucibleTeamSizeNote + Phrase.Raw(" ") : Phrase.None)
				+ SizeReason(sizing == TeamSizing.Envelope ? Loc.Say("Level after the top rank, as Score without its odds - Score") : Loc.Say("Score"), pick, size,
					all.Count, board)
				+ (pick.Swapped > 0
					? Loc.Say($"; {pick.Swapped} stronger in place of weaker ones - the team by rank does not carry these losses")
					: Phrase.None)
				+ MeasuredLosses(board, chosen, recommended, health) + Phrase.Raw(".");

			// A699: a team of one kin where one holds what the mixed one holds - its bonus on top.
			if (GambitTeam(all, size, weight, needs, team, board, chosen, chosen.Count, health, sizing) is { } gambit)
			{
				chosen = gambit.Team;
				CrucibleTeamSizeNote = gambit.Note + MeasuredLosses(board, chosen, recommended, health) + Phrase.Raw(".");
			}
		}

		if (!anyRank && candidates.Count > 0)
		{
			CrucibleTeamSizeNote = (CrucibleTeamSizeNote.IsEmpty ? Phrase.None : CrucibleTeamSizeNote + Phrase.Raw(" "))
				+ Loc.Say("The game gave no familiar's rank, and no result window showed one: ranks count by the board's sync only.");
		}

		var holders = RoleHolders(chosen, needs);
		foreach (var pick in chosen)
		{
			var hit = new List<Phrase>();
			foreach (var element in pick.Hits)
			{
				if (weight.TryGetValue(element, out var enemies))
				{
					hit.Add(ElementWords(element) + Phrase.Raw($" ({enemies})"));
				}
			}

			// A971: the mechanic only on the familiar that holds the kin's role - a second of the kin holds none.
			var roleKin = holders.TryGetValue(pick.Pet, out var held) ? held.Kin : BeastmasterKinType.None;
			var why = (pick.Safe ? Loc.Say("heals or protects; ") : Phrase.None)
				+ (needs.Reasons.TryGetValue(roleKin, out var mechanic) ? Loc.Say($"{KinWords(roleKin)} the board asks for ({mechanic}); ") : Phrase.None)
				+ (hit.Count > 0 ? Loc.Say($"hits {Phrase.Join(", ", hit)}") : Loc.Say("no weakness of this board"))
				+ (pick.OverRank ? Phrase.None : Loc.Say("; below the board's rank"))
				+ (learning.TryGetValue(pick.Pet, out var learns)
					? learns ? Loc.Say($"; levels, rank {pick.Rank}") : Loc.Say($"; levels in reserve, rank {pick.Rank}")
					: Phrase.None);
			picks.Add(new CrucibleTeamPick(pick.Pet, why, team.Contains(pick.Pet)));
			_teamRanks[pick.Pet] = $"{pick.Rank}{(pick.OverRank ? "+" : string.Empty)} {_rankSources.GetValueOrDefault(pick.Pet, "unknown")}"
				+ (learning.ContainsKey(pick.Pet) ? " levels" : string.Empty)
				// A828: why one above the level limit came - a role holder heals or protects.
				+ (pick.Safe ? " protects" : string.Empty);
		}

		return picks;
	}

	// K7: the greedy choice over `candidates`, which loses each pick - first as many that heal or protect as B5 wants before
	// a boss, then, where enemies cast interruptibly, a Soulkin, then one by one the familiar that hits the weakness of the
	// most enemies not yet covered (each enemy of a weakness counts one, shared by the familiars already chosen that hit it);
	// at equal worth one above the board's rank first, then below it the higher rank, then one in the team already. `core`
	// counts up to the last pick that covers a weakness anew or fills a role the team needs - one of the heals or
	// protections B5 wants before a boss, or the role of a kin (A698).
	/// <summary>
	/// Picks familiars one by one into a team, removing them from the candidates: first enough that heal or protect,
	/// then the kins needed, then by weakness coverage, or by lowest or highest rank. The out value core counts the
	/// picks up to the last needed one.
	/// </summary>
	private static List<TeamCandidate> ChooseTeam(List<TeamCandidate> candidates, int size, Dictionary<uint, int> weight,
		KinNeeds needs, List<BeastmasterPet> team, out int core, int lowFirstFrom = 0, int fightsFrom = 0,
		HashSet<BeastmasterPet>? levelFirst = null, TeamHealth? health = null)
	{
		var lowFirst = lowFirstFrom > 0;

		// A806: a negative value orders the strongest first, by the rank they fight with on a board of that sync (Score); A1059:
		// by their HP there where `health` is given.
		var highFirst = lowFirstFrom < 0;
		var strongSync = -lowFirstFrom;
		var chosen = new List<TeamCandidate>();
		var covered = new Dictionary<uint, int>();
		var safeTaken = 0;
		var kinsTaken = new HashSet<BeastmasterKinType>();
		core = 0;
		while (chosen.Count < size && candidates.Count > 0)
		{
			// A805 review: only while one that heals or protects is left - with fewer than the boss asks for, the phase would
			// otherwise last the whole team, and no weakness, interrupter or core would count.
			var needSafe = safeTaken < BossSafeFamiliars && HasSafe();
			var needKin = needSafe ? BeastmasterKinType.None : NextKin();
			var best = -1;
			var bestWorth = -1f;
			var bestCovers = false;
			for (var i = 0; i < candidates.Count; i++)
			{
				var candidate = candidates[i];
				if ((needSafe && !candidate.Safe) || (needKin != BeastmasterKinType.None && KinOf(candidate.Pet) != needKin))
				{
					continue;
				}

				var worth = 0f;
				var covers = false;
				foreach (var element in candidate.Hits)
				{
					worth += weight.GetValueOrDefault(element) / (1f + covered.GetValueOrDefault(element));
					covers |= weight.ContainsKey(element) && covered.GetValueOrDefault(element) == 0;
				}

				// A806: for leveling, one below the cap (`lowFirstFrom`) first, then the lowest in
				// rank; a weakness covered anew only at equal rank (not asked while a healer or the interrupter is wanted - any
				// of those is needed), then worth, then one not in the last run's team (in turns). Whether the team carries the
				// board, LevelTeam measures.
				covers &= !needSafe && needKin == BeastmasterKinType.None;
				var adequate = Adequate(candidate);

				// A806 (review, high): a role goes first to one the horn choice sends in - over the sync or at least the
				// recommended rank (K6); one below only where none at it carries the role.
				if ((lowFirst || highFirst) && (needSafe || needKin != BeastmasterKinType.None) && best >= 0 && Fights(candidate) != Fights(candidates[best]))
				{
					if (Fights(candidate))
					{
						best = i;
						bestWorth = worth;
						bestCovers = covers;
					}

					continue;
				}

				var better = highFirst
					? best < 0 || (health != null && FirstCover(candidate, covers) != FirstCover(candidates[best], bestCovers)
						? FirstCover(candidate, covers)
						: Strength(candidate) != Strength(candidates[best]) ? Strength(candidate) > Strength(candidates[best])
						: covers != bestCovers ? covers
						: worth != bestWorth ? worth > bestWorth
						: !team.Contains(candidate.Pet) && team.Contains(candidates[best].Pet))
					: !lowFirst
					? best < 0 || worth > bestWorth || (worth == bestWorth && Before(candidate, candidates[best]))
					: best < 0 || (adequate != Adequate(candidates[best]) ? adequate
						: LevelRank(candidate) != LevelRank(candidates[best]) ? LevelRank(candidate) < LevelRank(candidates[best])
						: covers != bestCovers ? covers
						: worth != bestWorth ? worth > bestWorth
						: !team.Contains(candidate.Pet) && team.Contains(candidates[best].Pet));
				if (better)
				{
					best = i;
					bestWorth = worth;
					bestCovers = covers;
				}
			}

			var pick = candidates[best];
			candidates.RemoveAt(best);
			chosen.Add(pick);
			var anew = false;
			foreach (var element in pick.Hits)
			{
				anew |= weight.ContainsKey(element) && covered.GetValueOrDefault(element) == 0;
				covered[element] = covered.GetValueOrDefault(element) + 1;
			}

			safeTaken += pick.Safe ? 1 : 0;
			_ = kinsTaken.Add(KinOf(pick.Pet));

			// A796: the core ends with the last pick that covers a weakness anew (A698). Counting every pick that hits one at
			// all made the core the whole team: no smaller team for points, and no room for familiars that lag behind.
			if (anew || needSafe || needKin != BeastmasterKinType.None)
			{
				core = chosen.Count;
			}
		}

		return chosen;

		bool HasSafe()
		{
			foreach (var candidate in candidates)
			{
				if (candidate.Safe)
				{
					return true;
				}
			}

			return false;
		}

		// A971: the first kin the board asks for that no pick holds yet and a candidate still has; None when none is left.
		BeastmasterKinType NextKin()
		{
			foreach (var kin in needs.Kins)
			{
				if (kinsTaken.Contains(kin))
				{
					continue;
				}

				foreach (var candidate in candidates)
				{
					if (KinOf(candidate.Pet) == kin)
					{
						return kin;
					}
				}
			}

			return BeastmasterKinType.None;
		}

		// At equal worth: above the board's rank first, then below it the higher rank (A804), then one in the team already.
		bool Fights(TeamCandidate candidate) => candidate.OverRank || candidate.Rank >= fightsFrom;

		// A1059: with the team's HP, the strongest by HP at the rank it fights with (A807) - at one sync every familiar over it
		// fights at the same rank, and the order fell to the weaknesses; without, by that rank. Before the HP, one that fights
		// and hits a weakness anew: the core (roles and each weakness) stays as small as the weaknesses and as strong as
		// their strongest hitters - by HP alone a lone hitter of a weakness moved back, the core with it, and no smaller team
		// for points was ever tried.
		bool FirstCover(TeamCandidate candidate, bool anew) => anew && Fights(candidate);

		long Strength(TeamCandidate candidate) => health is { } shown ? FightStrength(candidate, fightsFrom, strongSync, shown)
			: CrucibleBoard.FightingRank(candidate.Rank, candidate.OverRank, strongSync);

		// A805: a rank to level by - unknown counts as the highest.
		static int LevelRank(TeamCandidate candidate) => candidate.Rank > 0 ? candidate.Rank : int.MaxValue;

		// A806: preferred for leveling - a known rank below the cap.
		// A822: Level names them - below its level limit, which may lie above the cap.
		bool Adequate(TeamCandidate candidate) => levelFirst?.Contains(candidate.Pet)
			?? (!candidate.OverRank && candidate.Rank > 0 && candidate.Rank < lowFirstFrom);

		// Two above the sync fight at the sync - equally strong.
		bool Before(TeamCandidate a, TeamCandidate b)
			=> a.OverRank != b.OverRank ? a.OverRank
				: !a.OverRank && a.Rank != b.Rank ? a.Rank > b.Rank
				: team.Contains(a.Pet) && !team.Contains(b.Pet);
	}

	// K7 (A699): the kin of each "team of only ..." bonus and its XBMScoreBonus row and name, read from their conditions once.
	private static List<(BeastmasterKinType Kin, uint Row, string Name)>? _gambits;
	private static readonly System.Text.RegularExpressions.Regex OnlyKin =
		new(@"team of only (?<kin>\w+)\.", System.Text.RegularExpressions.RegexOptions.CultureInvariant);

	/// <summary>
	/// Returns the score bonuses for a team of a single kin, with kin, sheet row and name; read once from the English
	/// score bonus sheet and empty when it is missing.
	/// </summary>
	private static List<(BeastmasterKinType Kin, uint Row, string Name)> Gambits()
	{
		if (_gambits != null)
		{
			return _gambits;
		}

		var gambits = new List<(BeastmasterKinType Kin, uint Row, string Name)>();
		var sheet = Svc.Data.GetExcelSheet<Lumina.Excel.Sheets.XBMScoreBonus>(Dalamud.Game.ClientLanguage.English);
		if (sheet != null)
		{
			foreach (var row in sheet)
			{
				if (OnlyKin.Match(row.Unknown1.ToString()) is { Success: true } only
					&& Enum.TryParse<BeastmasterKinType>(only.Groups["kin"].Value, true, out var kin) && kin != BeastmasterKinType.None)
				{
					gambits.Add((kin, row.RowId, row.Unknown0.ToString()));
				}
			}
		}

		return _gambits = gambits;
	}

	// K7 (A698, A807): the points `board` grants for the "In Unterzahl" step a team of `count` familiars falls in; 0 for none.
	private static int SquadPoints(uint board, int count)
	{
		foreach (var (min, max, bonus, _) in Squads())
		{
			if (count >= min && count <= max)
			{
				return CrucibleBoard.BonusPoints(board, (uint)bonus);
			}
		}

		return 0;
	}

	/// <summary>
	/// A team made up to earn a single-kin score bonus: its members, the kin and the note shown to the player.
	/// </summary>
	private readonly record struct GambitPick(List<TeamCandidate> Team, BeastmasterKinType Kin, Phrase Note);

	// K7 (A699): the team of one kin that hits every weakness of the board the mixed team hits, holds as many that heal or
	// protect as the mixed one needs before a boss and its interrupter, under the same size rule - the one with the most
	// points beyond the mixed team's; null where none holds that.
	// Z28, Z29 (A1062): measured (Safe win) and with no familiar at the cap (Z32) only a team measured not endangered, of
	// any size - the best of those, not the best one alone; by the odds (Score) a team whose odds over the runs counted
	// exceed half where they are kept, weighed by its points in a won run (TeamValue) against the mixed team's; by the
	// envelope (Level once all stand on the top rank) no odds, smaller than the board's size only measured not endangered.
	private static GambitPick? GambitTeam(List<TeamCandidate> all, int size, Dictionary<uint, int> weight, KinNeeds needs,
		List<BeastmasterPet> team, uint board, List<TeamCandidate> mixed, int mixedKeep, TeamHealth health, TeamSizing sizing)
	{
		var risk = sizing is TeamSizing.Odds or TeamSizing.SafeOdds;
		var recommended = CrucibleBoard.RecommendedRank(board);
		var needed = new HashSet<uint>();
		var safe = 0;
		var roleKins = new HashSet<BeastmasterKinType>();
		foreach (var pick in mixed)
		{
			foreach (var element in pick.Hits)
			{
				if (weight.ContainsKey(element))
				{
					_ = needed.Add(element);
				}
			}

			safe += pick.Safe ? 1 : 0;
			if (needs.Asks(KinOf(pick.Pet)))
			{
				_ = roleKins.Add(KinOf(pick.Pet));
			}
		}

		var safeNeeded = Math.Min(safe, BossSafeFamiliars);
		var mixedSquad = mixedKeep < size ? SquadPoints(board, mixedKeep) : 0;
		var bestPoints = TeamValue(board, mixedSquad, risk ? RunChance(board, mixed, recommended, health) : null);
		GambitPick? best = null;
		foreach (var (kin, row, name) in Gambits())
		{
			var points = CrucibleBoard.BonusPoints(board, row);
			// A kin role only where the board asks for that kin - one of another kin in the mixed team by chance bars no team
			// of one kin; one the board asks for does, as the interrupter did (A971).
			if (points <= 0 || RolesOfOtherKin(kin))
			{
				continue;
			}

			var pool = new List<TeamCandidate>();
			foreach (var candidate in all)
			{
				if (KinOf(candidate.Pet) == kin)
				{
					pool.Add(candidate);
				}
			}

			var kinPick = ScoreTeam(board, size, pool, weight, needs, team, health, sizing);
			var picks = kinPick.Team;
			var keep = picks.Count;
			var odds = risk ? kinPick.Odds ?? RunChance(board, picks, recommended, health) : null;

			// A806 (review): smaller than the board's size only where measured not endangered - unmeasured, the full size.
			// A1062: under Safe win measured not endangered at any size; under Score more than half of the runs counted won.
			if (sizing is TeamSizing.Measured or TeamSizing.SafeOdds ? TeamEndangered(board, picks, recommended, health) != false
					|| odds is { } safeOdds && !Majority(safeOdds)
				: odds is { } kinOdds ? !Majority(kinOdds)
				: picks.Count < size && TeamEndangered(board, picks, recommended, health) != false)
			{
				continue;
			}

			var sizeNote = keep >= size ? Phrase.None
				: odds is { } counted
					? Loc.Say($". {keep} familiars would have won {counted.Won} of {counted.Runs} runs counted on this board")
						+ (counted.MeasuredOnly ? Loc.Say(" (only runs played at this size or smaller)") : Phrase.None)
					: Loc.Say($". {keep} familiars carry the losses measured on this board with one in reserve");

			var hits = new HashSet<uint>();
			var kinSafe = 0;
			foreach (var pick in picks)
			{
				hits.UnionWith(pick.Hits);
				kinSafe += pick.Safe && (pick.OverRank || pick.Rank >= recommended) ? 1 : 0;
			}

			var kinSquad = keep < size ? SquadPoints(board, keep) : 0;
			var total = points + TeamValue(board, kinSquad, odds);
			if (picks.Count == 0 || !hits.IsSupersetOf(needed) || kinSafe < safeNeeded || total <= bestPoints)
			{
				continue;
			}

			bestPoints = total;
			best = new GambitPick(picks, kin, Loc.Say($"\"{BonusWords((CrucibleBoard.ScoreBonus)row)}\": a team of only {KinWords(kin)}, {points} points - it hits every weakness the mixed "
				+ $"team hits, heals or protects as much and holds the kin the board asks for where that one does") + sizeNote);
		}

		return best;

		bool RolesOfOtherKin(BeastmasterKinType kin)
		{
			foreach (var held in roleKins)
			{
				if (held != kin)
				{
					return true;
				}
			}

			return false;
		}
	}

	// K7 (A971): the kin a board asks for, first the one most of its enemies name - from BossModReborn's preferred kinships of
	// its opponents (each with the mechanic it answers; knockbacks left out), and a Soulkin where RSR saw an enemy of the board cast interruptibly.
	internal sealed class KinNeeds
	{
		internal static readonly KinNeeds None = new([], []);

		/// <summary>Stores the kins a board asks for and the reason given for each.</summary>
		internal KinNeeds(List<BeastmasterKinType> kins, Dictionary<BeastmasterKinType, Phrase> reasons)
		{
			Kins = kins;
			Reasons = reasons;
		}

		/// <summary>The kin asked for, in their order.</summary>
		internal IReadOnlyList<BeastmasterKinType> Kins { get; }

		/// <summary>Why, per kin: the mechanics BossModReborn names, or the interruptible casts RSR saw.</summary>
		internal IReadOnlyDictionary<BeastmasterKinType, Phrase> Reasons { get; }

		internal bool Asks(BeastmasterKinType kin) => kin != BeastmasterKinType.None && Reasons.ContainsKey(kin);

		/// <summary>
		/// Collects which kins the board's enemies call for from BossMod's opponent data, most often named first, each
		/// with a reason. Leaves out Vilekin and adds Soulkin when an interruptible cast was seen on the board.
		/// </summary>
		internal static KinNeeds Of(uint board, bool interruptibleSeen)
		{
			var count = new Dictionary<BeastmasterKinType, int>();
			var reasons = new Dictionary<BeastmasterKinType, List<Phrase>>();
			var content = CrucibleBoard.ContentOf(board);
			foreach (var opponent in DataCenter.BMRCrucibleOpponents)
			{
				if (content == 0 || opponent.GroupID != content || opponent.Kinships == null)
				{
					continue;
				}

				foreach (var kinship in opponent.Kinships)
				{
					var kin = (BeastmasterKinType)kinship.Kinship;
					// A1245: no place for a Vilekin against a knockback - 113 of them in 225 fights cost at most 2 % HP in the 5 s
					// after, and Vileskin, which needs its familiar borrowed at that moment, was never used.
					if (kin is BeastmasterKinType.None or BeastmasterKinType.Vilekin || !Enum.IsDefined(kin))
					{
						continue;
					}

					count[kin] = count.GetValueOrDefault(kin) + 1;
					if (!reasons.TryGetValue(kin, out var list))
					{
						reasons[kin] = list = [];
					}

					list.Add(Phrase.Raw($"{opponent.Opponent}: {kinship.Reason}"));
				}
			}

			if (interruptibleSeen && !count.ContainsKey(BeastmasterKinType.Soulkin))
			{
				count[BeastmasterKinType.Soulkin] = 1;
				reasons[BeastmasterKinType.Soulkin] = [Loc.Say("an enemy of this board was seen casting interruptibly")];
			}

			List<BeastmasterKinType> kins = [.. count.Keys];
			kins.Sort((a, b) => count[a] != count[b] ? count[b].CompareTo(count[a]) : a.CompareTo(b));
			// The window names the first mechanic and how many more ask for the kin - all of them ran to eight on a board.
			var joined = new Dictionary<BeastmasterKinType, Phrase>(reasons.Count);
			foreach (var (kin, list) in reasons)
			{
				joined[kin] = list.Count > 1 ? Loc.Say($"{list[0]}; {list.Count - 1} more") : list[0];
			}

			return new KinNeeds(kins, joined);
		}
	}

	// A1018: the rank of a familiar that has never stood in a run - the game's lowest (rank 1 before the first run in his
	// result window of 06.12.2026, values 121 and 125).
	private const int NewFamiliarRank = 1;

	// K7: a familiar the team recommendation weighs - what it hits, whether it heals or protects, its rank on this board.
	private readonly record struct TeamCandidate(BeastmasterPet Pet, HashSet<uint> Hits, bool Safe, bool OverRank, int Rank);

	/// <summary>K7: make the team <paramref name="wanted"/> - leavers first, then joiners, one TogglePet at a time.</summary>
	public static void RequestCrucibleTeam(List<BeastmasterPet> wanted)
	{
		_teamWanted = wanted;
		_teamLastToggle = null;
		CrucibleTeamStatus = Loc.Say("Setting the team...");
		var named = new List<string>(wanted.Count);
		foreach (var pet in wanted)
		{
			named.Add(_teamRanks.TryGetValue(pet, out var rank) ? $"{pet} {rank}" : pet.ToString());
		}

		// A1031: the goal played on this board; a goal chosen and not offered here follows at the end.
		DefenseTrace.Line($"crucible team: goal {CrucibleGoalPlayed} - requested {string.Join(", ", named)}"
			+ (CrucibleGoalPlayed != CrucibleGoalNow ? $"; chosen {CrucibleGoalNow}, not offered on this board" : string.Empty));
	}

	// K7: one step of a requested change each time the team has taken the last one, at most one GCD after it; a joiner the
	// game does not take leaves the recommendation for this session, a leaver it does not take ends the change.
	private static bool _teamScreenTraced;

	private static string _sizeTraced = string.Empty;

	/// <summary>
	/// Runs every frame for the Crucible team screen: refreshes the recommendation while it is open and carries out a
	/// requested team by toggling one familiar at a time. Skips familiars the game refuses and stops when the screen
	/// closes.
	/// </summary>
	internal static void FollowTeamRequest(CrucibleGoal goal)
	{
		// A806: the team the screen showed when it opened - the last run's - for the turns among equals; after an Apply the
		// screen shows the requested team, and comparing with it flipped the recommendation on every click (traced: Uragnite
		// and Sabotender, then Salamander and Worm, then back).
		var open = CrucibleTeamScreenOpen(out var board);
		if (!open)
		{
			_teamAtOpen = null;
		}
		else if (_teamAtOpen == null)
		{
			_teamAtOpen = CrucibleTeamNow();
		}

		var opened = open && _teamAtOpen != null && !_teamScreenTraced;
		CrucibleTeamRecommendation = open ? RecommendCrucibleTeam(board, goal) : [];
		// A896: what the screen offered when it opened - an empty recommendation hides the window, so the trace tells it from
		// a window the player closed.
		_teamScreenTraced = open;
		if (opened)
		{
			DefenseTrace.Line($"crucible team screen open: board {board}, team size {CrucibleBoard.TeamSize(board)}, "
				+ $"{CrucibleTeamRecommendation.Count} picks, goal {goal}");
			if (!CrucibleGoalWhyNot.IsEmpty)
			{
				// A899: why the chosen goal is not played here, and with Level the next board that levels.
				DefenseTrace.Line("crucible team: " + CrucibleGoalWhyNot);
			}
		}

		// A1059: the size the goal chose and the losses it was weighed against, once per screen and again when it changes -
		// the trace of a full team gave no reason for the size.
		if (!open)
		{
			_sizeTraced = string.Empty;
		}
		else if (CrucibleTeamSizeNote.ToString() is { Length: > 0 } sizeNote && sizeNote != _sizeTraced)
		{
			_sizeTraced = sizeNote;
			DefenseTrace.Line("crucible team: size - " + sizeNote);
		}

		if (_teamWanted == null)
		{
			return;
		}

		if (!CrucibleTeamScreenOpen(out _))
		{
			_teamWanted = null;
			CrucibleTeamStatus = Loc.Say("Stopped: the team screen was closed.");
			DefenseTrace.Line("crucible team: " + CrucibleTeamStatus);
			return;
		}

		var team = CrucibleTeamNow();
		if (_teamLastToggle is { } last)
		{
			var took = team.Contains(last.Pet) == last.Add;
			if (!took && (DateTime.UtcNow - last.At).TotalSeconds < DataCenter.DefaultGCDTotal)
			{
				return;
			}

			_teamLastToggle = null;
			if (!took && last.Add)
			{
				_ = _teamRefused.Add(last.Pet);
				_ = _teamWanted.Remove(last.Pet);
				DefenseTrace.Line($"crucible team: the game did not add {last.Pet} - left out for this session");
			}
			else if (!took)
			{
				_teamWanted = null;
				CrucibleTeamStatus = Loc.Say($"The game did not remove {PetWords(last.Pet)} - finish by hand.");
				DefenseTrace.Line("crucible team: " + CrucibleTeamStatus);
				return;
			}
		}

		BeastmasterPet? leave = null;
		foreach (var member in team)
		{
			if (!_teamWanted.Contains(member))
			{
				leave = member;
				break;
			}
		}

		BeastmasterPet? join = null;
		if (leave == null)
		{
			foreach (var wantedPet in _teamWanted)
			{
				if (!team.Contains(wantedPet))
				{
					join = wantedPet;
					break;
				}
			}
		}

		if (leave == null && join == null)
		{
			_teamWanted = null;
			CrucibleTeamStatus = Loc.Say($"Team set: {team.Count} familiars. Confirm it on the screen.");
			DefenseTrace.Line("crucible team: " + CrucibleTeamStatus);
			return;
		}

		var pet = leave ?? join!.Value;
		unsafe
		{
			var party = AgentXBMPetParty.Instance();
			if (party == null)
			{
				return;
			}

			party->TogglePet((uint)pet);
		}

		_teamLastToggle = (pet, leave == null, DateTime.UtcNow);
		CrucibleTeamStatus = leave == null ? Loc.Say($"Adding {PetWords(pet)}...") : Loc.Say($"Removing {PetWords(pet)}...");
		DefenseTrace.Line($"crucible team: {(leave == null ? "adding" : "removing")} {pet}");
	}
}
