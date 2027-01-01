using System.Diagnostics.CodeAnalysis;
using ECommons.GameHelpers;
using RotationSolver.Updaters;

namespace RotationSolver.Engine.Helpers;

/// <summary>
/// How often one enemy action hits the player in a row, spaced the way Liturgy of the Bell counts its triggers: a hit
/// that deals damage to him and reaches another party member, at most one a second, within the bell's duration from the
/// first hit. One his barrier swallows whole triggers no bell, but the series is one hit further (A1570).
/// Learned per action over every session (concept 08, "Glockenspiel", A349), together with the longest gap between two
/// counted hits and the damage the whole series did to him (concept 08, "Die Menge der Serie").
/// </summary>
/// <remarks>
/// Six kinds of party attacks hit him three to ten times in a row in six days of fights, none with a
/// marker; most are instant actions, which the area table does not measure at all. The bell is the one tool that gains
/// from every hit of such a series, and its question is exactly this count - so the window and the spacing are the
/// bell's own: its stated duration (<see cref="DefensiveValues.DurationOf"/>) and "the effect of this action can only be
/// triggered once per second". A series on the player alone is left out: the bell heals the party, and a run of hits
/// that only he takes would heal nobody who needs it.
/// </remarks>
internal static class HitSeries
{
	/// <summary>
	/// A run of hits of one enemy action on the player that is still going on: start, counted hits, longest gap and
	/// total damage as an unmitigated share of his maximum HP. Learnable is that damage, or 0 when the hits were taken
	/// above the content's level or the attacker's.
	/// </summary>
	private sealed class Series
	{
		public DateTime First;
		public DateTime LastCounted;
		public int Counted;
		public TimeSpan LongestGap;

		// He died or the fight ended before it was over: its figures may be a part, and only raise what is known (A1548).
		public bool Cut;

		// The damage of every hit of the series to the player, those closer than a second to the one before included, as
		// an unmitigated share of his maximum HP: what the series takes from the party, not what triggers the bell.
		public float Share;

		// Taken above the content's level or the attacker's: smaller than in sync, so its damage is not learned.
		public bool OutOfSync;

		// A hit of it was blocked or parried, so its damage is smaller than the action's.
		public bool Softened;

		// Who struck last.
		public ulong Source;
		public float Learnable => OutOfSync ? 0f : Share;
	}

	// A hold of the party heal tools from a series called light (concept 08, "Die Menge der Serie"): watched until the
	// series it was weighed on is over, with the lowest party level seen since.
	private sealed class Hold
	{
		public DateTime Until;
		public float Lowest = float.MaxValue;
	}

	private static readonly Dictionary<uint, Series> _open = [];

	private static readonly Dictionary<uint, Hold> _held = [];

	// Actions whose hold saw the party fall under the area threshold: no hold from them for the rest of the session.
	private static readonly HashSet<uint> _heavy = [];

	// The actions the last weighing summed up, and when a hold from each of them ends; reused, filled on the game thread.
	private static readonly List<(uint Action, DateTime Until)> _weighed = [];

	private static readonly List<uint> _ended = [];

	// "The effect of this action can only be triggered once per second" (Liturgy of the Bell, job guide 7.5).
	private const double TriggerSpacingSeconds = 1;

	private static float Window => DefensiveValues.DurationOf((uint)ActionID.LiturgyOfTheBellPvE);

	/// <summary>
	/// One hit of <paramref name="actionId"/> on the player: part of its series when it dealt damage to him, swallowed by his
	/// barrier or not, and reached at least one other party member; counted when it came a second or more after the last
	/// counted one. Called by the effect handler on the game thread.
	/// </summary>
	/// <param name="actionId">The enemy action.</param>
	/// <param name="dealtDamage">Whether the report holds a damage entry on him, also one of zero.</param>
	/// <param name="unmitigatedShare">The share of his maximum HP it took, unmitigated, as the area table stores a hit.</param>
	/// <param name="damagedOthers">Whether it damaged at least one other party member.</param>
	/// <param name="source">Who struck: his death while the series runs cuts it short.</param>
	/// <param name="outOfSync">Whether the hit is smaller than in sync: its count and gap are learned, its damage is not.</param>
	/// <param name="softened">Whether it was blocked or parried: the damage of such a series confirms nothing.</param>
	internal static void RecordHit(uint actionId, bool dealtDamage, float unmitigatedShare, bool damagedOthers, ulong source, bool outOfSync, bool softened)
	{
		var window = Window;
		if (!dealtDamage || !damagedOthers || window <= 0f)
		{
			return;
		}

		var now = DateTime.UtcNow;
		CloseEnded(now, window);
		var share = Math.Clamp(unmitigatedShare, 0f, 1f);
		if (_open.TryGetValue(actionId, out var series))
		{
			series.Share += share;
			series.Source = source;
			series.Softened |= softened;
			if ((now - series.LastCounted).TotalSeconds >= TriggerSpacingSeconds)
			{
				var gap = now - series.LastCounted;
				if (gap > series.LongestGap)
				{
					series.LongestGap = gap;
				}

				series.Counted++;
				series.LastCounted = now;
			}

			Rise(actionId, series);
			return;
		}

		_open[actionId] = new Series { First = now, LastCounted = now, Counted = 1, Share = share, Source = source, OutOfSync = outOfSync, Softened = softened };
	}

	/// <summary>
	/// What the player's barrier took of a hit of <paramref name="actionId"/> that reached another member too, unmitigated
	/// like the rest of the series' damage, once it is known (A1281): without the barrier the party had taken it. The hit
	/// itself was counted when it was reported.
	/// </summary>
	/// <param name="actionId">The enemy action.</param>
	/// <param name="unmitigatedShare">The absorbed share of his maximum HP, unmitigated.</param>
	internal static void AddAbsorbed(uint actionId, float unmitigatedShare)
	{
		if (unmitigatedShare > 0f && _open.TryGetValue(actionId, out var series))
		{
			series.Share += Math.Min(1f, unmitigatedShare);
			Rise(actionId, series);
		}
	}

	// A rise in the middle of a series - more hits, a longer gap or more damage than the figures say - raises the figures at
	// once, as an unclean reading: it protects for the rest of this series, and only whole series confirm a figure or count
	// for a refutation (concept 13, "Stufe 6", A1047). A single counted hit is no series yet, and a run that took nothing from
	// him or his barrier is none to heal.
	private static void Rise(uint actionId, Series series)
	{
		if (series.Counted <= 1 || series.Share <= 0f)
		{
			return;
		}

		var gap = Milliseconds(series.LongestGap);
		bool higher;
		lock (OtherConfiguration.HitSeriesGate)
		{
			higher = !OtherConfiguration.HitSeriesOnPlayer.TryGetValue(actionId, out var known) || known < series.Counted
				|| !OtherConfiguration.HitSeriesGapOnPlayer.TryGetValue(actionId, out var knownGap) || knownGap < gap
				|| (!series.OutOfSync && (!OtherConfiguration.HitSeriesShareOnPlayer.TryGetValue(actionId, out var knownShare) || knownShare < series.Share));
		}

		if (higher)
		{
			OtherConfiguration.MeasureHitSeries(actionId, series.Counted, gap, series.Learnable, false, false);
		}
	}

	// The series whose window has passed are whole: their count, longest gap and damage are one clean reading each. A
	// single counted hit is no series and is not stored.
	/// <summary>
	/// Closes the series whose window has passed: their count, longest gap and damage are one clean reading each, an
	/// unclean one for a series cut short by death or the fight's end. A single counted hit or a series without damage
	/// is not stored.
	/// </summary>
	private static void CloseEnded(DateTime now, float window)
	{
		_ended.Clear();
		foreach (var (id, open) in _open)
		{
			if ((now - open.First).TotalSeconds > window)
			{
				_ended.Add(id);
			}
		}

		foreach (var id in _ended)
		{
			if (_open.Remove(id, out var ended))
			{
				Close(id, ended);
			}
		}
	}

	/// <summary>
	/// Stores a finished series - hits, longest gap and damage share - in the learned figures and traces it; the damage
	/// is left out when it was taken out of sync and counts as unclean when a hit was blocked or parried, and a series
	/// that was cut short is an unclean reading as a whole. A single hit or a series without damage is dropped.
	/// </summary>
	private static void Close(uint actionId, Series series)
	{
		if (series.Counted > 1 && series.Share > 0f)
		{
			OtherConfiguration.MeasureHitSeries(actionId, series.Counted, Milliseconds(series.LongestGap), series.Learnable, !series.Cut, !series.Cut && !series.Softened);
			float learned;
			lock (OtherConfiguration.HitSeriesGate)
			{
				learned = OtherConfiguration.HitSeriesShareOnPlayer.GetValueOrDefault(actionId);
			}

			DefenseTrace.Line($"hit series {ActionName(actionId)} #{actionId} ended: {series.Counted} hits, {series.Share:P0} of"
				+ $" your max HP unmitigated, learned {learned:P0}{(series.Cut ? " - cut short, no whole series" : string.Empty)}");
		}
	}

	/// <summary>
	/// The player died or the fight ended: every series not over by its learned gap is cut short and confirms no figure.
	/// </summary>
	internal static void CutShort() => CutShort(static _ => true);

	/// <summary>
	/// Marks every open series for which ended holds as cut short, unless its learned gap already shows it over; it
	/// then confirms no figure.
	/// </summary>
	private static void CutShort(Func<Series, bool> ended)
	{
		var now = DateTime.UtcNow;
		lock (OtherConfiguration.HitSeriesGate)
		{
			foreach (var (id, series) in _open)
			{
				series.Cut |= ended(series) && !Over(id, series, now);
			}
		}
	}

	private static int Milliseconds(TimeSpan gap) => (int)Math.Ceiling(gap.TotalMilliseconds);

	// A732 (concept 08, "Wann eine Serie vorbei ist"): a series whose last counted hit lies further back than the longest
	// gap ever measured for its action is over. Caller holds HitSeriesGate.
	private static bool Over(uint actionId, Series series, DateTime now)
	{
		return OtherConfiguration.HitSeriesGapOnPlayer.TryGetValue(actionId, out var gap)
			&& now - series.LastCounted > TimeSpan.FromMilliseconds(gap);
	}

	// A series running: within the bell's duration and not over by its learned gap. Caller holds HitSeriesGate.
	private static bool Running(uint actionId, Series series, DateTime now, float window)
		=> (now - series.First).TotalSeconds <= window && !Over(actionId, series, now);

	// An enemy cast announcing a learned series that is not running yet: it reaches the player and lands within the next
	// GCD. Caller holds HitSeriesGate.
	private static bool Announces([NotNullWhen(true)] IBattleChara? caster, DateTime now, float window, out float landsIn)
	{
		landsIn = 0f;
		if (caster == null || !caster.IsValid() || !caster.IsCasting
			|| !OtherConfiguration.HitSeriesOnPlayer.ContainsKey(caster.CastActionId)
			|| (_open.TryGetValue(caster.CastActionId, out var running) && Running(caster.CastActionId, running, now, window)))
		{
			return false;
		}

		landsIn = caster.TotalCastTime - caster.CurrentCastTime;
		return landsIn > 0f && landsIn <= DataCenter.DefaultGCDTotal && DataCenter.CastReachesPlayer(caster);
	}

	/// <summary>
	/// The triggers a Liturgy of the Bell laid now would still collect from a learned series on the player - the most
	/// of them; 0 when none runs or is announced:
	/// <list type="bullet">
	/// <item>a series running: for each action that hit him within the bell's duration, what it has been seen to reach
	/// less what has landed so far;</item>
	/// <item>a series announced: an enemy cast of an action learned to hit in series, reaching him and landing within
	/// the next GCD - what it has been seen to reach. A cast of an action whose series already runs is part of that
	/// series and counted there.</item>
	/// </list>
	/// </summary>
	/// <remarks>
	/// The announced first hit (A365): Chort's towers in the Klyteum hit the party four times, three seconds apart, each
	/// from a cast of its own (Ersticken des Fleisches). A bell laid at the first hit collects
	/// from the three after it; laid just before, it collects from all four - one stack heals 400 with the first hit
	/// instead of 200 when the bell ends, and a weave window missed right after the first hit no longer costs the
	/// second as well (three seconds apart). The cast is read within the next GCD - a
	/// weave window comes in it, and the later the bell goes, the more of its duration is left for the rest of the
	/// series. Only learned series are read: a first sight of several casts of one action in a row does not show
	/// whether they are to be taken together or dodged one by one, and a bell before a dodged run heals nobody.
	/// </remarks>
	internal static int TriggersLeft()
	{
		var window = Window;
		if (window <= 0f)
		{
			return 0;
		}

		var now = DateTime.UtcNow;
		var left = 0;
		lock (OtherConfiguration.HitSeriesGate)
		{
			var learnedSeries = OtherConfiguration.HitSeriesOnPlayer;
			if (learnedSeries.Count == 0)
			{
				return 0;
			}

			foreach (var (id, series) in _open)
			{
				if (Running(id, series, now, window) && learnedSeries.TryGetValue(id, out var learned))
				{
					left = Math.Max(left, learned - series.Counted);
				}
			}

			var casters = DataCenter.AreaCasters ?? [];
			for (var i = 0; i < casters.Count; i++)
			{
				var caster = casters[i];
				if (Announces(caster, now, window, out _))
				{
					left = Math.Max(left, learnedSeries[caster.CastActionId]);
				}
			}
		}

		return left;
	}

	// The damage the running and announced learned series still bring, summed, read under the mitigation standing now that
	// lasts until each one is over; the actions summed and when a hold from each ends go to _weighed. Unknown when one of
	// them has no damage the running game version has confirmed with a whole series - read to hold a tool back, an
	// unconfirmed figure counts as no figure (concept 13, "Maßstab: wofür ein gelernter Wert gelesen wird").
	private static float DamageLeft(DateTime now, float window, out bool unknown)
	{
		unknown = false;
		_weighed.Clear();
		var left = 0f;
		lock (OtherConfiguration.HitSeriesGate)
		{
			var learnedSeries = OtherConfiguration.HitSeriesOnPlayer;
			foreach (var (id, series) in _open)
			{
				if (!Running(id, series, now, window) || !learnedSeries.ContainsKey(id))
				{
					continue;
				}

				var until = series.First.AddSeconds(window);
				_weighed.Add((id, until));
				if (!OtherConfiguration.HitSeriesShareConfirmed(id)
					|| !OtherConfiguration.HitSeriesShareOnPlayer.TryGetValue(id, out var learned))
				{
					unknown = true;
					continue;
				}

				// The attacker of a running series is not kept: its mitigation does not count, and the rest reads high.
				left += Math.Max(0f, learned - series.Share)
					* DataCenter.PartyThroughMitigation(id, null, (float)(until - now).TotalSeconds);
			}

			var casters = DataCenter.AreaCasters ?? [];
			for (var i = 0; i < casters.Count; i++)
			{
				var caster = casters[i];
				if (!Announces(caster, now, window, out var landsIn))
				{
					continue;
				}

				var id = caster.CastActionId;
				_weighed.Add((id, now.AddSeconds(landsIn + window)));
				if (!OtherConfiguration.HitSeriesShareConfirmed(id)
					|| !OtherConfiguration.HitSeriesShareOnPlayer.TryGetValue(id, out var learned))
				{
					unknown = true;
					continue;
				}

				left += learned * DataCenter.PartyThroughMitigation(id, caster, landsIn + window);
			}
		}

		return left;
	}

	/// <summary>
	/// Whether the series still to come calls for a party heal tool laid into it - Liturgy of the Bell, Macrocosmos,
	/// Panhaima, Seraphism (concept 08, "Die Menge der Serie"): with <c>Keep the party heal tools out of a light hit
	/// series</c>, only when the damage the running and announced series still bring would take the party, measured as
	/// the area heals measure it, under the area heal ability threshold. A series without a confirmed damage, and an
	/// action whose hold saw the party fall under that threshold in this session, count as calling for it. A tool held
	/// is watched until its series is over (<see cref="Update"/>).
	/// </summary>
	/// <param name="why">Why the tool goes, for its trace line; empty when it is held - the hold has a line of its own,
	/// once, and a reason built in every frame of a hold would cost an allocation each.</param>
	/// <returns>True when the tool goes into the series.</returns>
	internal static bool CallsForPartyHeal(out string why)
	{
		why = string.Empty;
		var triggers = TriggersLeft();
		var window = Window;
		if (triggers <= 0)
		{
			return false;
		}

		if (window <= 0f || !Service.Config.HoldPartyHealToolsFromLightSeries)
		{
			why = $"{triggers} trigger(s) to come";
			return true;
		}

		var now = DateTime.UtcNow;
		var left = DamageLeft(now, window, out var unknown);
		if (unknown)
		{
			why = $"{triggers} trigger(s) to come, damage not confirmed in this game version";
			return true;
		}

		foreach (var (id, _) in _weighed)
		{
			if (_heavy.Contains(id))
			{
				why = $"{triggers} trigger(s) to come, {ActionName(id)} #{id} fell under the threshold when held in this session";
				return true;
			}
		}

		DataCenter.ComputeForecastAreaStats(true, out var average, out _, out var lowestAverage, out _);
		var party = DataCenter.PartyMembers.Count > DataCenter.LightPartySize ? lowestAverage : average;
		var threshold = StateUpdater.AreaAbilityThreshold();
		if (party - left < threshold)
		{
			why = $"{triggers} trigger(s) to come, {left:P0} to come, party at {party:P0}, area threshold {threshold:P0}";
			return true;
		}

		foreach (var (id, until) in _weighed)
		{
			if (!_held.TryGetValue(id, out var hold))
			{
				_held[id] = new Hold { Until = until };
				DefenseTrace.Line($"hit series {ActionName(id)} #{id} called light: the party stays at {party - left:P0} after"
					+ $" {left:P0} to come, above the area threshold {threshold:P0} - the party heal tools stay for a heavier one");
			}
			else if (until > hold.Until)
			{
				hold.Until = until;
			}
		}

		return false;
	}

	/// <summary>
	/// Once per frame, after the party list: cuts short the series whose striker died, or all when the player died,
	/// closes those whose window has passed, and judges every hold of the party heal tools: a fall of the party under
	/// the area heal ability threshold before its series is over is a failure, and that action is not held from again
	/// in this session; a series over without one is a success. Both go to the trace.
	/// </summary>
	internal static void Update()
	{
		var window = Window;
		var now = DateTime.UtcNow;
		if (window > 0f && _open.Count > 0)
		{
			if (Player.Object?.IsDead == true)
			{
				CutShort();
			}
			else
			{
				CutShort(static series => Watcher.IsDead(series.Source));
			}

			CloseEnded(now, window);
		}

		if (_held.Count == 0)
		{
			return;
		}

		var party = DataCenter.PartyMembers.Count > DataCenter.LightPartySize
			? DataCenter.LowestPartyMembersAverHP
			: DataCenter.PartyMembersAverHP;
		var threshold = StateUpdater.AreaAbilityThreshold();
		_ended.Clear();
		foreach (var (id, hold) in _held)
		{
			if (now > hold.Until)
			{
				DefenseTrace.Line($"hit series {ActionName(id)} #{id} held to its end: the party lowest at "
					+ (hold.Lowest <= 1f ? $"{hold.Lowest:P0}" : "- (out of combat)") + $", area threshold {threshold:P0}");
				_ended.Add(id);
				continue;
			}

			if (!DataCenter.InCombat)
			{
				continue;
			}

			hold.Lowest = Math.Min(hold.Lowest, party);
			if (party < threshold)
			{
				_ = _heavy.Add(id);
				DefenseTrace.Line($"hit series {ActionName(id)} #{id} was held, the party fell to {party:P0} under the area"
					+ $" threshold {threshold:P0} - no hold from it for the rest of this session");
				_ended.Add(id);
			}
		}

		foreach (var id in _ended)
		{
			_ = _held.Remove(id);
		}
	}

	private static string ActionName(uint actionId)
		=> Service.GetSheet<Lumina.Excel.Sheets.Action>().GetRowOrDefault(actionId)?.Name.ToString() ?? "?";
}
