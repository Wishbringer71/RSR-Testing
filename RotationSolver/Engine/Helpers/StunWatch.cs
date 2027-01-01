using System.Collections.Concurrent;
using ECommons.DalamudServices;

namespace RotationSolver.Engine.Helpers;

/// <summary>
/// What a stun on each enemy still does, as the fight has shown it: how often a stun landed on it, the
/// last one that has not reached its status list yet, and whether the last attempt found it immune.
/// </summary>
/// <remarks>
/// <para>The game halves a stun with each application until the target is temporarily immune (The Balance,
/// White Mage Basic Guide, 02.10.2026: "halving its duration with each application until they become
/// temporarily immune to stun"). It shows neither the count nor that immunity as a status: Stun Resistance
/// (39, 1349, "Immune to stun effects") is the permanent immunity of certain enemies (xivapi). WrathCombo
/// counts the applications itself for the same reason - a tool, not a game source. Reading a status that is
/// not there cost the White Mage his Holy: an enemy that could no longer be stunned counted as fresh, and
/// the next Holy was held for a stun that never came, in 134 of 180 decisions after a Holy (trace of
/// 04-10 October, A272).</para>
///
/// <para>What the fight shows instead, from every action set of any source: a stun applied to an enemy, an
/// attempt the game reports as fully resisted, one it reports as without effect because a longer stun still
/// runs - no immunity, and not counted - and an action that stunned before hitting an enemy without any of
/// these. Over 26 logs every Holy on an enemy reported one of them (12,417 hits; concept 08, A1267).</para>
///
/// <para>The count corrects itself. The halving needs the count since the last immunity ended, which no
/// clock gives; when the stun shows up in the status list, its length at that moment says which application
/// it was, and that replaces the count. An immunity ends the same way - the next stun that lands - or once the last landing
/// is <see cref="SecondsUntilFresh"/> ago (A1547); an enemy no stun ever landed on stays immune.</para>
///
/// <para>A stun lands well after the effect that announces it: 2.41 s in the median, 2.14 to 2.93 s between the
/// 5th and 95th percentile. The delay is fixed per action and grows by <see cref="LandingStep"/> with each enemy the action
/// hits (concept 08, A1686); it is measured in the running session, from a known start (<see cref="LandingDelay"/>).</para>
///
/// <para>Recognition only: no option and no threshold. The readers decide what a stun is worth.</para>
/// </remarks>
public static class StunWatch
{
	/// <summary>
	/// What is known about the stuns on one enemy: how many landed since it was last immune, those still in flight,
	/// whether it is immune now, and since when the wear is counted.
	/// </summary>
	private sealed class Record
	{
		// Stuns on it since it was last immune, as its latest stun's length told.
		public int Landed;
		// Stuns seen landing, never corrected: which landings an application still in flight has missed.
		public int Landings;
		public bool Immune;
		// When the last stun landed, or when an attempt after the wear had run out was resisted all the same: the wear is
		// counted from here.
		public DateTime WornSince;
		// The action whose stun landed last: whose stun the status list shows.
		public uint LastLanded;
		public readonly List<Flight> InFlight = [];

		public int Applications => Landed + InFlight.Count;

		// The wear of the earlier stuns is over: the enemy takes a stun of full length again.
		public bool Fresh => Landings > 0 && InFlight.Count == 0
			&& (DateTime.UtcNow - WornSince).TotalSeconds > SecondsUntilFresh;
	}

	// A stun reported as put on, not in the status list yet. The game sets its length by what had landed when it hit:
	// two that hit before the first landed both run at full length (4 s, 4 s, then 1 s).
	private readonly record struct Flight(uint ActionId, DateTime Hit, float Base, int LandedBefore, int LandingsBefore, bool Clear)
	{
		// Halved with each application (The Balance): the n-th lasts base * 2^-(n-1).
		public float Length => MathF.ScaleB(Base, -LandedBefore);
	}

	// Three stuns use an enemy up: after a landed stun of 1 s, the third of Holy's, 1,579 of 1,581 further hits were
	// resisted, the latest 34.6 s later (26 logs, concept 08, A1267).
	private const int StunsUntilImmune = 3;

	// How long the wear and the immunity last from the last landing. No sheet and no status gives it: in 27 recordings the
	// latest resisted stun came 58 s after it, none later, and a stun after 104 s ran at full length (concept 08, A1547).
	internal const float SecondsUntilFresh = 60f;

	/// <summary>One target of an action set, as far as stuns are concerned.</summary>
	/// <param name="Target">The target's object id.</param>
	/// <param name="Applied">A stun was put on it.</param>
	/// <param name="Resisted">The game reported a stun on it as fully resisted.</param>
	/// <param name="Outlasted">The game reported a stun on it as without effect: a longer one still runs.</param>
	/// <param name="Damaged">The action damaged it.</param>
	internal readonly record struct Observation(ulong Target, bool Applied, bool Resisted, bool Outlasted, bool Damaged);

	private static readonly ConcurrentDictionary<ulong, Record> _records = new();

	// Whether a stun is in flight on any enemy: only then is there something to watch each cycle.
	private static bool _inFlight;

	// Actions seen to stun in this session. Only these say anything by hitting without a stun.
	private static readonly ConcurrentDictionary<uint, byte> _stunningActions = new();

	// The kinds (NameId) a stun landed on in this session.
	private static readonly ConcurrentDictionary<uint, byte> _stunnedKinds = new();

	// Per action, the shortest time from a hit to its stun among the targets of the latest set measured.
	private static readonly Dictionary<uint, (DateTime Hit, float Delay)> _landingDelays = [];

	/// <summary>
	/// How much later the status lands on each further enemy one action hits, in seconds: 0.134 s in every recording, from the
	/// first enemy to the thirteenth (concept 08, "Wann eine Kontrolle greift", A1686).
	/// </summary>
	internal const float LandingStep = 0.134f;

	/// <summary>
	/// Seconds from the effect of <paramref name="actionId"/> to the stun or sleep it puts on the first enemy it hits: a stun
	/// as last measured in this session; before that, and for a sleep, the delay known from recordings, zero for an action
	/// without one.
	/// </summary>
	/// <param name="actionId">The action that stuns or puts to sleep.</param>
	/// <returns>Seconds.</returns>
	internal static float LandingDelay(uint actionId)
		=> _landingDelays.TryGetValue(actionId, out var measured) ? measured.Delay : KnownDelay(actionId);

	// The delay belongs to the action's animation; no sheet names it. From 29 recordings (concept 08, A1686).
	private static float KnownDelay(uint actionId) => (ActionID)actionId switch
	{
		ActionID.HolyPvE or ActionID.HolyIiiPvE => 2.13f,
		ActionID.SleepPvE => 1.16f,
		ActionID.ReposePvE => 0.76f,
		ActionID.LowBlowPvE or ActionID.LegSweepPvE => 0.62f,
		_ => 0f,
	};

	/// <summary>
	/// Records what one action set did to stuns. Called by the effect handler for every set.
	/// </summary>
	/// <param name="actionId">The action of the set.</param>
	/// <param name="targets">Its targets.</param>
	internal static void Observe(uint actionId, IReadOnlyList<Observation> targets)
	{
		if (!DataCenter.InCombat || targets.Count == 0)
		{
			return;
		}

		var anyApplied = false;
		for (var i = 0; i < targets.Count; i++)
		{
			anyApplied |= targets[i].Applied;
		}

		if (anyApplied)
		{
			_stunningActions[actionId] = 0;
		}
		else if (!_stunningActions.ContainsKey(actionId))
		{
			var anyResisted = false;
			for (var i = 0; i < targets.Count; i++)
			{
				anyResisted |= targets[i].Resisted;
			}

			if (!anyResisted)
			{
				return;
			}
		}

		var now = DateTime.UtcNow;
		var baseLength = DefensiveValues.DurationOf(actionId);
		for (var i = 0; i < targets.Count; i++)
		{
			var t = targets[i];
			if (t.Applied)
			{
				var record = _records.GetOrAdd(t.Target, _ => new Record());
				if (record.Immune || record.Landed >= StunsUntilImmune || record.Fresh)
				{
					// It was used up and takes a stun again: the immunity is over and the count starts anew. Stuns still in
					// flight have used nothing up yet - a fourth that hits before they land is put on as well.
					record.Immune = false;
					record.Landed = 0;
					record.InFlight.Clear();
				}

				var chara = Svc.Objects.SearchById(t.Target) as IBattleChara;
				_inFlight = true;
				record.InFlight.Add(new Flight(actionId, now, baseLength, record.Landed, record.Landings,
					record.InFlight.Count == 0 && chara != null && ListedStunLeft(chara) <= 0f));
				if (chara is { NameId: not 0u })
				{
					_stunnedKinds[chara.NameId] = 0;
				}
			}
			else if (t.Resisted || (t.Damaged && !t.Outlasted))
			{
				var record = _records.GetOrAdd(t.Target, _ => new Record());
				record.WornSince = record.Fresh ? now : record.WornSince;
				record.Immune = true;
				record.InFlight.Clear();
			}
		}
	}

	/// <summary>
	/// Watches stuns in flight until they land, and forgets everything once the fight is over. Called once per framework
	/// cycle.
	/// </summary>
	internal static void Update()
	{
		if (!DataCenter.InCombat)
		{
			if (_inFlight || !_records.IsEmpty)
			{
				_records.Clear();
				_inFlight = false;
			}

			return;
		}

		if (!_inFlight)
		{
			return;
		}

		_inFlight = false;

		var now = DateTime.UtcNow;
		foreach (var (id, record) in _records)
		{
			if (record.InFlight.Count > 0)
			{
				Land(id, record, now);
				_inFlight |= record.InFlight.Count > 0;
			}
		}
	}

	// The oldest stun in flight has landed when an enemy without one shows a stun; its length there is the full one. Where a
	// stun was already running, the landing hides in it: it then counts as landed once the measured delay is over, and at the
	// latest after the action's full length.
	private static void Land(ulong id, Record record, DateTime now)
	{
		var flight = record.InFlight[0];
		var since = (float)(now - flight.Hit).TotalSeconds;
		var listed = Svc.Objects.SearchById(id) is IBattleChara enemy ? ListedStunLeft(enemy) : 0f;

		if (flight.Clear && listed > 0f && SameActionInFlight(record))
		{
			// Rounded: the first sight may come a frame after the landing.
			var number = flight.Base > 0f ? Math.Max(1, (int)MathF.Round(MathF.Log2(flight.Base / listed)) + 1) : record.Landed + 1;
			record.Landed = number + record.Landings - flight.LandingsBefore;
			NoteDelay(flight, since);
		}
		else if (listed > 0f && LandingDelay(flight.ActionId) is > 0f and var delay && since > delay || since > flight.Base)
		{
			record.Landed++;
		}
		else
		{
			return;
		}

		record.LastLanded = flight.ActionId;
		record.Landings++;
		record.WornSince = now;
		record.InFlight.RemoveAt(0);
	}

	// Another action's stun that hit since may be the one listed first; then neither the delay nor the count can be read
	// from it.
	private static bool SameActionInFlight(Record record)
	{
		for (var i = 1; i < record.InFlight.Count; i++)
		{
			if (record.InFlight[i].ActionId != record.InFlight[0].ActionId)
			{
				return false;
			}
		}

		return true;
	}

	/// <summary>
	/// Stores the seconds between a stun action's hit and the first enemy showing its stun; of the enemies hit together
	/// the shortest counts, and a newer hit replaces the older figure.
	/// </summary>
	private static void NoteDelay(Flight flight, float delay)
	{
		if (!_landingDelays.TryGetValue(flight.ActionId, out var known) || known.Hit != flight.Hit || delay < known.Delay)
		{
			_landingDelays[flight.ActionId] = (flight.Hit, delay);
		}
	}

	/// <summary>
	/// How long until <paramref name="enemy"/> moves again: the stun in its status list, or one that hit it and is not
	/// listed yet, with the time it takes to land and the length the halving gives it. Zero when neither is there.
	/// </summary>
	/// <remarks>
	/// A stun without a timer is left out: it does not end, so nothing about it can be stretched or
	/// overwritten.
	/// </remarks>
	/// <param name="enemy">The enemy.</param>
	/// <returns>Seconds.</returns>
	public static float StunLeft(IBattleChara enemy)
	{
		if (enemy == null)
		{
			return 0f;
		}

		var left = ListedStunLeft(enemy);
		if (!_records.TryGetValue(enemy.GameObjectId, out var record))
		{
			return left;
		}

		var now = DateTime.UtcNow;
		for (var i = 0; i < record.InFlight.Count; i++)
		{
			var flight = record.InFlight[i];
			left = Math.Max(left, LandingDelay(flight.ActionId) + flight.Length - (float)(now - flight.Hit).TotalSeconds);
		}

		return left;
	}

	/// <summary>As <see cref="StunLeft"/>, but only a stun that <paramref name="first"/> or <paramref name="second"/> put on.</summary>
	/// <param name="enemy">The enemy.</param>
	/// <param name="first">The stunning action.</param>
	/// <param name="second">Its upgrade.</param>
	/// <returns>Seconds.</returns>
	internal static float StunLeftBy(IBattleChara enemy, uint first, uint second)
	{
		if (enemy == null || !_records.TryGetValue(enemy.GameObjectId, out var record))
		{
			return 0f;
		}

		var left = record.LastLanded == first || record.LastLanded == second ? ListedStunLeft(enemy) : 0f;
		var now = DateTime.UtcNow;
		for (var i = 0; i < record.InFlight.Count; i++)
		{
			var flight = record.InFlight[i];
			if (flight.ActionId == first || flight.ActionId == second)
			{
				left = Math.Max(left, LandingDelay(flight.ActionId) + flight.Length - (float)(now - flight.Hit).TotalSeconds);
			}
		}

		return left;
	}

	/// <summary>
	/// Whether another stun could still land on <paramref name="enemy"/>: it is neither permanently immune nor
	/// found immune by the last attempt, and its three stuns are not used up - or the wear of them has run out. A stun running
	/// now does not count against it.
	/// </summary>
	/// <param name="enemy">The enemy.</param>
	/// <returns>True while a stun can still land.</returns>
	public static bool CanStillBeStunned(IBattleChara enemy)
	{
		if (enemy == null || enemy.HasStatus(false, StatusHelper.StunResistanceStatus))
		{
			return false;
		}

		return !_records.TryGetValue(enemy.GameObjectId, out var record)
			|| record.Fresh || (!record.Immune && record.Applications < StunsUntilImmune);
	}

	/// <summary>
	/// Whether a stun is worth a try on <paramref name="enemy"/>: one can still land, and it is no boss - or one whose cast
	/// BossModReborn's module says to stun (concept 08, "Ausgeschlossen", A1702).
	/// </summary>
	/// <param name="enemy">The enemy.</param>
	/// <returns>True for such an enemy.</returns>
	internal static bool TakesStun(IBattleChara enemy)
		=> CanStillBeStunned(enemy) && (!enemy.IsBossFromIcon() || BossModOrder.ShouldBeStunned(enemy));

	/// <summary>
	/// How long the stuns <paramref name="enemy"/> still takes would hold it in sum, the next one at the length the halving gives it.
	/// </summary>
	/// <param name="enemy">The enemy.</param>
	/// <param name="full">The length of the first stun, in seconds.</param>
	/// <returns>Seconds; zero when none can land any more.</returns>
	internal static float StunSecondsLeft(IBattleChara enemy, float full)
	{
		if (!CanStillBeStunned(enemy))
		{
			return 0f;
		}

		var sum = 0f;
		for (var used = Applications(enemy); used < StunsUntilImmune; used++)
		{
			sum += MathF.ScaleB(full, -used);
		}

		return sum;
	}

	/// <summary>Whether a stun has landed on an enemy of <paramref name="enemy"/>'s kind in this session.</summary>
	/// <param name="enemy">The enemy.</param>
	/// <returns>True once one landed.</returns>
	internal static bool HasLandedOnKind(IBattleChara enemy)
		=> _stunnedKinds.ContainsKey(enemy.NameId);

	/// <summary>How many stuns have hit <paramref name="enemy"/> since it was last immune.</summary>
	/// <param name="enemy">The enemy.</param>
	/// <returns>The count, zero when none is known.</returns>
	public static int Applications(IBattleChara enemy)
		=> enemy != null && _records.TryGetValue(enemy.GameObjectId, out var record) && !record.Immune && !record.Fresh
			? record.Applications
			: 0;

	/// <summary>
	/// Returns the seconds left on the enemy's longest listed stun; 0 without one or when the status list cannot be
	/// read. A stun without a timer is left out.
	/// </summary>
	private static float ListedStunLeft(IBattleChara enemy)
	{
		var longest = 0f;
		try
		{
			foreach (ref readonly var status in enemy.GetStatuses())
			{
				if (status.StatusId == 0 || status.RemainingTime <= 0f)
				{
					continue;
				}

				foreach (var stun in StatusHelper.StunStatus)
				{
					if ((uint)stun == status.StatusId)
					{
						longest = Math.Max(longest, status.RemainingTime);
						break;
					}
				}
			}
		}
		catch
		{
			return 0f;
		}

		return longest;
	}
}
