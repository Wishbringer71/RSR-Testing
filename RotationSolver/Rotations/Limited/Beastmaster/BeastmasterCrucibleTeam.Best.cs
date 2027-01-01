using FFXIVClientStructs.FFXIV.Client.UI.Agent;

namespace RotationSolver.Rotations.Limited.Beastmaster;

public partial class BeastmasterRotation
{
	// K7 (A807, A1758): what a team's losses on this board are weighed with - each candidate's HP there, the HP per point of
	// vitality the team screen shows, and per weakness by what share the fights take longer while nobody hits it.
	private readonly record struct TeamHealth(Dictionary<BeastmasterPet, uint> Health, double PerVitality, Dictionary<uint, double> Missed)
	{
		public uint Of(TeamCandidate candidate) => Health.GetValueOrDefault(candidate.Pet);

		/// <summary>
		/// Returns the factor by which the measured losses count for the first count of team: one plus the share each
		/// weakness of the board that none of them hits adds to the fights.
		/// </summary>
		public double Longer(List<TeamCandidate> team, int count)
		{
			var longer = 1d;
			foreach (var (element, share) in Missed)
			{
				longer += HitBy(team, count, element) ? 0d : share;
			}

			return longer;
		}

		/// <summary>Counts the board's weaknesses none of the team hits while a familiar outside it would.</summary>
		public int MissedBy(List<TeamCandidate> team)
		{
			var missed = 0;
			foreach (var element in Missed.Keys)
			{
				missed += HitBy(team, team.Count, element) ? 0 : 1;
			}

			return missed;
		}

		/// <summary>Whether one of the first count of team hits element.</summary>
		private static bool HitBy(List<TeamCandidate> team, int count, uint element)
		{
			for (var i = 0; i < count; i++)
			{
				if (team[i].Hits.Contains(element))
				{
					return true;
				}
			}

			return false;
		}
	}

	/// <summary>
	/// K7 (A1758, concept 21, "Was eine fehlende Schwäche kostet"): per weakness of the board by what share its fights take
	/// longer while nobody hits it - the bonus on the part of the team's damage that would strike it, for the share of the
	/// board's enemies that have it. Leaves out a weakness none of his familiars hits: no choice changes it.
	/// </summary>
	private static Dictionary<uint, double> MissedWeaknesses(List<TeamCandidate> all, Dictionary<uint, int> weight, int enemies)
	{
		var missed = new Dictionary<uint, double>();
		if (enemies <= 0)
		{
			return missed;
		}

		var gain = CrucibleBoard.WeaknessBonusStart * CrucibleBoard.FamiliarShareOfDamage;
		foreach (var (element, count) in weight)
		{
			var share = 0d;
			var hitters = 0;
			foreach (var candidate in all)
			{
				if (candidate.Hits.Contains(element) && FamiliarOf(candidate.Pet) is { } profile)
				{
					share += WeakShare(profile, element, release: true);
					hitters++;
				}
			}

			if (hitters > 0)
			{
				missed[element] = gain * share / hitters * count / enemies;
			}
		}

		return missed;
	}

	/// <summary>
	/// K7 (A1758, concept 21, "Teamgröße nach Punkten"): for every size from the roles up to size the team that holds every
	/// role and brings the most - HP on the fighting rank, and the losses spared by a weakness it hits. The roles are tried
	/// in every way one familiar can hold two of them; the other places go one by one to whoever brings most. Roles stand
	/// first in each team. Out: the fewest familiars that hold every role.
	/// </summary>
	private static Dictionary<int, List<TeamCandidate>> BestTeams(uint board, int size, List<TeamCandidate> pool, Dictionary<uint, int> weight,
		KinNeeds needs, List<BeastmasterPet> lastTeam, TeamHealth health, int recommended, out int core)
	{
		var sync = CrucibleBoard.SyncRank(board);
		var kins = new List<BeastmasterKinType>();
		foreach (var kin in needs.Kins)
		{
			if (pool.Exists(candidate => KinOf(candidate.Pet) == kin))
			{
				kins.Add(kin);
			}
		}

		var safeWanted = 0;
		foreach (var candidate in pool)
		{
			safeWanted += candidate.Safe && safeWanted < BossSafeFamiliars ? 1 : 0;
		}

		// What a weakness is worth in points of vitality: the losses measured here for the strongest full team, times the
		// share its fights take longer without a hitter; 0 while none are measured - then it decides only among equals.
		var strongest = new List<TeamCandidate>(pool);
		strongest.Sort((a, b) => Strength(b).CompareTo(Strength(a)));
		strongest.RemoveRange(Math.Min(size, strongest.Count), Math.Max(0, strongest.Count - size));
		var losses = 0d;
		if (strongest.Count > 0 && health.PerVitality > 0d)
		{
			foreach (var use in CrucibleBoard.FamiliarUseLossesOf(board, FighterStep(board, strongest, recommended, _oddsFighters)))
			{
				losses += use / health.PerVitality;
			}
		}

		var best = new Dictionary<int, (List<TeamCandidate> Team, double Worth)>();
		core = int.MaxValue;

		// Bit i: the familiar for kin i also heals or protects.
		for (var mask = 0; mask < 1 << kins.Count; mask++)
		{
			var left = new List<TeamCandidate>(pool);
			var team = new List<TeamCandidate>();
			var covered = new Dictionary<uint, int>();
			var worth = 0d;
			var safe = 0;
			var holds = true;
			for (var i = 0; i < kins.Count && holds; i++)
			{
				var kin = kins[i];
				var protects = (mask & (1 << i)) != 0;
				holds = Take(candidate => candidate.Safe == protects && KinOf(candidate.Pet) == kin);
			}

			while (holds && safe < safeWanted)
			{
				holds = Take(candidate => candidate.Safe);
			}

			if (!holds || team.Count > size)
			{
				continue;
			}

			core = Math.Min(core, team.Count);
			do
			{
				if (team.Count > 0 && (!best.TryGetValue(team.Count, out var other) || worth > other.Worth))
				{
					best[team.Count] = (new List<TeamCandidate>(team), worth);
				}
			}
			while (team.Count < size && Take(_ => true));

			// The one of `left` that `fits` and brings most into the team; false where none fits.
			bool Take(Predicate<TeamCandidate> fits)
			{
				var pick = -1;
				var pickWorth = 0d;
				var pickHits = 0f;
				for (var i = 0; i < left.Count; i++)
				{
					if (!fits(left[i]))
					{
						continue;
					}

					double brings = Strength(left[i]);
					var hits = 0f;
					foreach (var element in left[i].Hits)
					{
						var hitters = covered.GetValueOrDefault(element);
						hits += weight.GetValueOrDefault(element) / (1f + hitters);
						brings += hitters == 0 && Fights(left[i]) ? losses * health.Missed.GetValueOrDefault(element) : 0d;
					}

					// At equal worth the one that hits more enemies not yet covered, then one not in the last run's team (in turns).
					if (pick < 0 || brings > pickWorth || (brings == pickWorth && (hits > pickHits
						|| (hits == pickHits && !lastTeam.Contains(left[i].Pet) && lastTeam.Contains(left[pick].Pet)))))
					{
						pick = i;
						pickWorth = brings;
						pickHits = hits;
					}
				}

				if (pick < 0)
				{
					return false;
				}

				foreach (var element in left[pick].Hits)
				{
					covered[element] = covered.GetValueOrDefault(element) + 1;
				}

				worth += pickWorth;
				safe += left[pick].Safe ? 1 : 0;
				team.Add(left[pick]);
				left.RemoveAt(pick);
				return true;
			}
		}

		core = core == int.MaxValue ? 0 : core;
		var teams = new Dictionary<int, List<TeamCandidate>>(best.Count);
		foreach (var (count, (team, _)) in best)
		{
			teams[count] = team;
		}

		return teams;

		bool Fights(TeamCandidate candidate) => candidate.OverRank || candidate.Rank >= recommended;

		long Strength(TeamCandidate candidate) => FightStrength(candidate, recommended, sync, health);
	}

	/// <summary>
	/// K7 (A1758): whether a run lost on board speaks against a team of count - lost with a team at least as large, on any
	/// rank step. With full, also one lost with the board's full team or a team of unknown size (Safe win, Level after the
	/// top rank); without, only one lost with a smaller team than the board holds (Score).
	/// </summary>
	private static bool LostAtSize(uint board, int count, bool full)
	{
		var size = CrucibleBoard.TeamSize(board);
		foreach (var run in CrucibleBoard.FamiliarRunsOf(board))
		{
			if (!run.Won && (run.TeamSize > 0 && run.TeamSize < size ? run.TeamSize >= count : full))
			{
				return true;
			}
		}

		return false;
	}

	// K7 (A1758): what the recommendation was computed from - while none of it changes the last one holds.
	private static int? _recommendedFor;
	private static List<CrucibleTeamPick> _recommended = [];

	/// <summary>
	/// Returns a number that changes with anything the recommendation reads while the team screen is open: board, goal, the
	/// team and its HP as shown, each candidate's rank, and how many opponents BossModReborn names.
	/// </summary>
	private static unsafe int RecommendationKey(uint board, CrucibleGoal goal, List<BeastmasterPet> team, List<TeamCandidate> candidates)
	{
		var key = new HashCode();
		key.Add(board);
		key.Add(goal);
		key.Add(DataCenter.BMRCrucibleOpponents.Count);
		foreach (var pet in team)
		{
			key.Add(pet);
		}

		var party = AgentXBMPetParty.Instance();
		for (var i = 0; party != null && i < party->PetMaxHealth.Length; i++)
		{
			key.Add(party->PetMaxHealth[i]);
		}

		foreach (var candidate in candidates)
		{
			key.Add(candidate.Pet);
			key.Add(candidate.Rank);
			key.Add(candidate.OverRank);
		}

		return key.ToHashCode();
	}
}
