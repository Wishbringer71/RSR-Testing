namespace RotationSolver.Engine.Helpers;

/// <summary>
/// How often one enemy action hits the player in a row, counted the way Liturgy of the Bell counts its triggers: a hit
/// that damages him and another party member, at most one a second, within the bell's duration from the first hit.
/// Learned per action over every session (concept 08, "Glockenspiel", A349).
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
	private sealed class Series
	{
		public DateTime First;
		public DateTime LastCounted;
		public int Counted;
		public TimeSpan LongestGap;

		// The share of the player's maximum HP the counted hits took, summed: their mean prices the hits still to come.
		public float ShareSum;
	}

	// Actions whose series let the party fall under the area threshold after the amount check called them light: heavy for
	// the rest of the session (concept 08, "Die Menge der Serie").
	private static readonly HashSet<uint> _heavy = [];

	// Per action, the first hit of the series the amount check last called light; a fall under the threshold within that
	// series marks the action heavy.
	private static readonly Dictionary<uint, DateTime> _judgedLight = [];

	// The series whose hold was last traced, so the trace carries one line per series and not one per frame.
	private static (uint Action, DateTime First) _heldTraced;

	private static readonly Dictionary<uint, Series> _open = [];

	// "The effect of this action can only be triggered once per second" (Liturgy of the Bell, job guide 7.5).
	private const double TriggerSpacingSeconds = 1;

	private static float Window => DefensiveValues.DurationOf((uint)ActionID.LiturgyOfTheBellPvE);

	/// <summary>
	/// One hit of <paramref name="actionId"/> on the player: counted when it damaged him and at least one other party
	/// member. Called by the effect handler on the game thread.
	/// </summary>
	/// <param name="actionId">The enemy action.</param>
	/// <param name="hitShare">The share of the player's maximum HP the hit took; zero when it did not damage him.</param>
	/// <param name="damagedOthers">Whether it damaged at least one other party member.</param>
	internal static void RecordHit(uint actionId, float hitShare, bool damagedOthers)
	{
		var window = Window;
		if (hitShare <= 0f || !damagedOthers || window <= 0f)
		{
			return;
		}

		var now = DateTime.Now;
		if (_open.TryGetValue(actionId, out var series) && (now - series.First).TotalSeconds <= window)
		{
			if ((now - series.LastCounted).TotalSeconds >= TriggerSpacingSeconds)
			{
				var gap = now - series.LastCounted;
				if (gap > series.LongestGap)
				{
					series.LongestGap = gap;
				}

				series.Counted++;
				series.ShareSum += hitShare;
				series.LastCounted = now;
				Rise(actionId, series);
			}

			return;
		}

		// A new series; the ones whose window has passed are done and go.
		List<uint>? done = null;
		foreach (var (id, open) in _open)
		{
			if ((now - open.First).TotalSeconds > window)
			{
				(done ??= []).Add(id);
			}
		}

		if (done != null)
		{
			foreach (var id in done)
			{
				if (_open.Remove(id, out var ended))
				{
					Close(id, ended);
				}
			}
		}

		_open[actionId] = new Series { First = now, LastCounted = now, Counted = 1, ShareSum = hitShare };
	}

	// A rise in the middle of a series - more hits, or a longer gap, than the figure says - raises the figure at once, as an
	// unclean reading: it protects for the rest of this series, and only whole series count for a refutation (concept 13,
	// "Stufe 6", A1047).
	private static void Rise(uint actionId, Series series)
	{
		var gap = Milliseconds(series.LongestGap);
		bool higher;
		lock (OtherConfiguration.HitSeriesGate)
		{
			higher = !OtherConfiguration.HitSeriesOnPlayer.TryGetValue(actionId, out var known) || known < series.Counted
				|| !OtherConfiguration.HitSeriesGapOnPlayer.TryGetValue(actionId, out var knownGap) || knownGap < gap;
		}

		if (higher)
		{
			OtherConfiguration.MeasureHitSeries(actionId, series.Counted, gap, false);
		}
	}

	// A series whose window has passed is whole: its count and its longest gap are one clean reading each. A single hit is no
	// series and is not stored.
	private static void Close(uint actionId, Series series)
	{
		if (series.Counted > 1)
		{
			OtherConfiguration.MeasureHitSeries(actionId, series.Counted, Milliseconds(series.LongestGap), true);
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
	internal static int TriggersLeft() => TriggersLeft(out _, out _, out _);

	/// <summary>
	/// As <see cref="TriggersLeft()"/>, with what the hits still to come are expected to take: the largest such share of
	/// the player's maximum HP over the series counted there, and the action and first hit of that series. For a series
	/// running, the mean share of its counted hits times the hits left; for one announced, the area table's share for the
	/// action (<see cref="DataCenter.LearnedAreaShare"/>) times its learned count. NaN when an announced series has no
	/// share in the table - its amount is unknown.
	/// </summary>
	/// <param name="shareLeft">The expected share still to come; NaN when unknown.</param>
	/// <param name="actionId">The action of the series that share belongs to.</param>
	/// <param name="first">The first hit of that series; <see cref="DateTime.MinValue"/> for one only announced.</param>
	/// <returns>The triggers left, as <see cref="TriggersLeft()"/>.</returns>
	internal static int TriggersLeft(out float shareLeft, out uint actionId, out DateTime first)
	{
		shareLeft = 0f;
		actionId = 0;
		first = DateTime.MinValue;
		var window = Window;
		if (window <= 0f)
		{
			return 0;
		}

		var now = DateTime.Now;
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
				if ((now - series.First).TotalSeconds <= window && !Over(id, series, now) && learnedSeries.TryGetValue(id, out var learned))
				{
					var hitsLeft = learned - series.Counted;
					left = Math.Max(left, hitsLeft);
					if (hitsLeft > 0)
					{
						Weigh(series.ShareSum / series.Counted * hitsLeft, id, series.First, ref shareLeft, ref actionId, ref first);
					}
				}
			}

			var casters = DataCenter.AreaCasters ?? [];
			for (var i = 0; i < casters.Count; i++)
			{
				var caster = casters[i];
				if (caster == null || !caster.IsValid() || !caster.IsCasting
					|| !learnedSeries.TryGetValue(caster.CastActionId, out var learned)
					|| (_open.TryGetValue(caster.CastActionId, out var running) && (now - running.First).TotalSeconds <= window
						&& !Over(caster.CastActionId, running, now)))
				{
					continue;
				}

				var landsIn = caster.TotalCastTime - caster.CurrentCastTime;
				if (landsIn > 0f && landsIn <= DataCenter.DefaultGCDTotal && DataCenter.CastReachesPlayer(caster))
				{
					left = Math.Max(left, learned);
					var share = DataCenter.LearnedAreaShare(caster.CastActionId);
					Weigh(share > 0f ? share * learned : float.NaN, caster.CastActionId, DateTime.MinValue,
						ref shareLeft, ref actionId, ref first);
				}
			}
		}

		return left;
	}

	// The largest expected share wins; an unknown one (NaN) wins over every known one, so it is never priced too low.
	private static void Weigh(float share, uint id, DateTime seriesFirst, ref float shareLeft, ref uint actionId, ref DateTime first)
	{
		if (float.IsNaN(shareLeft) || (!float.IsNaN(share) && share <= shareLeft && actionId != 0))
		{
			return;
		}

		shareLeft = share;
		actionId = id;
		first = seriesFirst;
	}

	/// <summary>
	/// Whether the series still to come calls for a party heal tool laid into it - Liturgy of the Bell, Macrocosmos,
	/// Panhaima, Seraphism (concept 08, "Die Menge der Serie"): its expected share would take the party, measured as the
	/// area heals measure it, under the area ability threshold. A series of unknown amount and an action marked heavy
	/// in this session count as calling for it, as before the check. A fall under the threshold
	/// within a series called light marks its action heavy for the rest of the session.
	/// </summary>
	/// <param name="why">The reason, for the trace line of the tool that goes or holds.</param>
	/// <returns>True when the tool goes into the series.</returns>
	internal static bool CallsForPartyHeal(out string why)
	{
		var triggers = TriggersLeft(out var share, out var actionId, out var first);
		why = $"{triggers} trigger(s) to come";
		if (triggers <= 0 || actionId == 0)
		{
			return triggers > 0;
		}

		if (float.IsNaN(share))
		{
			why += ", amount unknown";
			return true;
		}

		if (_heavy.Contains(actionId))
		{
			why += $", {share:P0} to come, heavy in this session";
			return true;
		}

		DataCenter.ComputeForecastAreaStats(true, out var average, out _, out var lowestAverage, out _);
		var party = DataCenter.PartyMembers.Count > DataCenter.LightPartySize ? lowestAverage : average;
		var threshold = Service.Config.HealthAreaAbility;
		why += $", {share:P0} to come, party at {party:P0}, area threshold {threshold:P0}";
		if (party - share < threshold)
		{
			// A series called light earlier that has taken the party under the threshold anyway is heavy from now on.
			if (party < threshold && first != DateTime.MinValue && _judgedLight.TryGetValue(actionId, out var lightFirst)
				&& lightFirst == first && _heavy.Add(actionId))
			{
				DefenseTrace.Line($"hit series: {ActionName(actionId)} #{actionId} was called light, the party fell to "
					+ $"{party:P0} under the area threshold {threshold:P0} - heavy for this session");
			}

			return true;
		}

		if (first != DateTime.MinValue)
		{
			_judgedLight[actionId] = first;
		}

		if (_heldTraced != (actionId, first))
		{
			_heldTraced = (actionId, first);
			DefenseTrace.Line($"hit series {ActionName(actionId)} #{actionId} called light: the party stays at "
				+ $"{party - share:P0} after {share:P0} to come, above the area threshold {threshold:P0} - the party heal "
				+ "tools stay for a heavier one");
		}

		return false;
	}

	private static string ActionName(uint actionId)
		=> Service.GetSheet<Lumina.Excel.Sheets.Action>().GetRowOrDefault(actionId)?.Name.ExtractText() ?? "?";
}
