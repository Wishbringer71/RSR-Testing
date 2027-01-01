using ECommons.GameHelpers;

namespace RotationSolver.Engine.Helpers;

/// <summary>
/// Concept 03, "K1 – Pausen: Grundlagen" (A914, A1466, A1468): whether an own damage buff waits for the end of a downtime
/// BossModReborn announces inside its window. Both choices are played to the fall of the target, in real time: the
/// downtime takes no HP, the recasts run on. What counts is the damage the windows meet the target with - the burst goes with
/// the buff - and how long the raid buffs of the others lie over them. The same forecast answers for a player out of reach
/// (A1470): a downtime of the player alone. Game thread.
/// </summary>
internal static class DowntimeHold
{
	/// <summary>One raid buff of another member: its share of the damage, seconds until its next use (negative while it runs),
	/// how long it lasts and how often it comes.</summary>
	internal readonly record struct RaidBuff(float Share, float First, float Lasts, float Recast);

	private static readonly List<RaidBuff> _buffs = [];

	/// <summary>A buff that waits: the time of its last answer, the end of the downtime, and its window - the seconds it lasts,
	/// its recast and its share of the damage.</summary>
	private readonly record struct HeldBuff(IBaseAction Action, float At, float Until, float Lasts, float Recast, float Share);

	// The buffs that wait now.
	private static readonly List<HeldBuff> _held = [];

	// How much more the own attacks deal inside an own window than outside it: the median of twelve buffs in 27 logs (0.29 to
	// 1.09), the buff itself taken out. The job's own value would gain 0.009 s of damage per downtime (burst_downtime_model.py).
	private const float BurstSurplus = 0.65f;

	// Bounds the loops below: an enemy barely scratched has a time to kill of hours, and no fight lasts longer than this.
	private const float LongestFight = 1200f;

	// The fall of the target is a span, not a moment (A1760): eight of ten measured falls lie between 0.4 and 2.7 times the
	// forecast, and whether a hold wins turns on how many uses still come. Both choices are averaged over these many falls,
	// evenly from half the forecast to two and a half times it; while nothing is measured over a fight that lasts one to ten more minutes.
	private const int Falls = 17;
	private const float FirstFall = 0.5f;
	private const float LastFall = 2.5f;
	private const float ShortestUnknown = 60f;
	private const float LongestUnknown = 600f;

	// Seconds from Technical Step to its finish, and how long before the dance ends the rotation gives up waiting for an enemy.
	internal const float DanceSeconds = 5.5f;
	private const float DanceEndMargin = 1f;

	/// <summary>
	/// Whether <paramref name="action"/> is the dance whose finish opens a window (A1477): Technical Step, with the seconds the
	/// buff of its finish lasts and the recast of the step.
	/// </summary>
	internal static bool IsDance(IBaseAction action, out float window, out float recast)
	{
		window = 0f;
		recast = 0f;
		if (action.ID != (uint)ActionID.TechnicalStepPvE
			|| !ActionTooltip.TryStatedDuration((uint)ActionID.QuadrupleTechnicalFinishPvE, out window))
		{
			return false;
		}

		recast = action.Cooldown.RecastTimeOneChargeRaw;
		return true;
	}

	/// <summary>Seconds from the press to the window: 0 for a buff, the steps for a dance.</summary>
	internal static float Opens(IBaseAction action)
	{
		return action.ID == (uint)ActionID.TechnicalStepPvE ? DanceSeconds : 0f;
	}

	// The finish of a dance that would come in the downtime waits for the enemy as long as the dance lasts.
	private static float DanceNow(IBaseAction action, float start, float end)
	{
		return start > DanceSeconds || end <= DanceSeconds ? DanceSeconds
			: Math.Min(end, ActionTooltip.TryStatedDuration(action.ID, out var dance) ? dance - DanceEndMargin : DanceSeconds);
	}

	/// <summary>
	/// Checks whether action, a buff of lasts seconds, waits for the end of the downtime from start to end, and then
	/// registers it as held, which HeldFor and LongHeld read. False while its recast is not nearly over or another own
	/// window runs. why names both sums, or that the target's fall is unknown; with onlyPlayer the others go on
	/// hitting.
	/// </summary>
	internal static bool Waits(IBaseAction action, float lasts, float recast, float start, float end, bool onlyPlayer, out string why)
	{
		why = string.Empty;
		// Two buffs of one burst belong together: once one runs, the other follows.
		if (!NearlyReady(action) || OwnWindows.AnotherRuns(action)
			|| !HoldWins(action, 0f, lasts, recast, start, end, onlyPlayer, out why))
		{
			return false;
		}

		for (var i = _held.Count - 1; i >= 0; i--)
		{
			if (_held[i].Action.ID == action.ID || !StillWaits(_held[i]))
			{
				_held.RemoveAt(i);
			}
		}

		_held.Add(new HeldBuff(action, DataCenter.CombatTimeRaw, DataCenter.CombatTimeRaw + end, lasts, recast,
			ActionTooltip.RaidBuffShare(EffectOf(action))));
		return true;
	}

	/// <summary>
	/// Whether the burst a tincture of <paramref name="seconds"/> s is asked for waits for the end of an announced downtime: no
	/// own window runs, and one that comes back while the tincture would work waits. Then the tincture waits with it (A1477).
	/// </summary>
	internal static bool BurstWaits(float seconds)
	{
		var start = DataCenter.BMRNextDowntimeIn;
		var end = DataCenter.BMRNextDowntimeEndIn;
		if (start == float.MaxValue || end == float.MaxValue || end <= start || !DataCenter.InCombat || OwnWindows.AnotherRuns(null))
		{
			return false;
		}

		foreach (var (action, lasts) in OwnWindows.All)
		{
			if (ComesBackAndWaits(action, lasts, action.Cooldown.RecastTimeOneChargeRaw))
			{
				return true;
			}
		}

		return OwnWindows.Dance is { } dance && IsDance(dance, out var window, out var recast) && ComesBackAndWaits(dance, window, recast);

		bool ComesBackAndWaits(IBaseAction action, float lasts, float recast)
		{
			var back = action.Cooldown.IsCoolingDown ? Math.Max(0f, action.Cooldown.RecastTimeRemain) : 0f;
			return action.IsEnabled && back < seconds && back < start && start < back + Opens(action) + lasts
				&& HoldWins(action, back, lasts, recast, start, end, false, out _);
		}
	}

	// Whether the damage of the windows is higher when the first one waits for the end of the downtime than when it goes in
	// `back` seconds, as soon as its action is ready.
	/// <summary>
	/// Checks whether the windows' damage, averaged over the span of the target's fall, is higher when the first waits for the
	/// downtime's end than when it goes in back seconds, once its action is ready. why names both averages, or that the
	/// fall is unknown and a fight of one to ten more minutes was played.
	/// </summary>
	private static bool HoldWins(IBaseAction action, float back, float lasts, float recast, float start, float end, bool onlyPlayer,
		out string why)
	{
		why = string.Empty;
		var opens = Opens(action);
		var first = back + (opens > 0f ? DanceNow(action, start - back, end - back) : 0f);
		if (opens > 0f && (end <= back + opens || first >= end))
		{
			return false;
		}

		GroupBurstWatch.CollectBuffs(_buffs, recast, end);
		var effect = EffectOf(action);
		var own = ActionTooltip.RaidBuffShare(effect);
		var others = ActionTooltip.ReachesParty(effect) ? OtherLivingMembers() : 0;
		var known = FallSpan(out var shortest, out var longest);
		var now = 0f;
		var held = 0f;
		for (var i = 0; i < Falls; i++)
		{
			var left = FallAt(shortest, longest, i);
			var fall = onlyPlayer ? Math.Min(left, LongestFight) : Fall(left, start, end);
			now += Worth(first, start, end, fall, lasts, recast, own, others, onlyPlayer) / Falls;
			held += Worth(end + opens, start, end, fall, lasts, recast, own, others, onlyPlayer) / Falls;
		}

		if (held <= now)
		{
			return false;
		}

		why = known ? $"{held:F1} s of own damage against {now:F1} s now" : "the fall of the target is not known yet";
		return true;
	}

	// The action whose text states the window: the finish for a dance, else the buff as the game presses it now.
	private static uint EffectOf(IBaseAction action)
	{
		return Opens(action) > 0f ? (uint)ActionID.QuadrupleTechnicalFinishPvE : action.Info.AdjustedID;
	}

	/// <summary>
	/// The shortest and the longest time, in seconds of damage, the target is played to live: half to two and a half times its
	/// forecast. Returns false while it has none; then a fight that lasts one to ten more minutes.
	/// </summary>
	private static bool FallSpan(out float shortest, out float longest)
	{
		var left = DataCenter.HostileTarget is { } target ? target.GetCorrectedTTK() : float.NaN;
		var known = !float.IsNaN(left);
		(shortest, longest) = known ? (left * FirstFall, left * LastFall) : (ShortestUnknown, LongestUnknown);
		return known;
	}

	private static float FallAt(float shortest, float longest, int step)
	{
		return shortest + ((longest - shortest) * step / (Falls - 1));
	}

	/// <summary>
	/// Seconds until <paramref name="action"/> goes although its recast is over: until the end of the downtime for a buff
	/// that waits, else 0. What a rotation keeps for a buff that is about to come back waits with it. By the action the game
	/// presses now: a rotation asks Trick Attack for the recast of Kunai's Bane.
	/// </summary>
	internal static float HeldFor(IBaseAction action)
	{
		if (_held.Count == 0)
		{
			return 0f;
		}

		var id = action.Info.AdjustedID;
		foreach (var held in _held)
		{
			if (held.Action.Info.AdjustedID == id && StillWaits(held))
			{
				return Math.Max(0f, held.Until - DataCenter.CombatTimeRaw);
			}
		}

		return 0f;
	}

	/// <summary>
	/// Whether <paramref name="action"/>, ready, does not come within the next full GCD, because it is a buff that waits for
	/// the end of a downtime or an attack that waits with one. What only lets it go first need not wait that long (A1673). A
	/// buff held out of reach waits one GCD at a time and never counts.
	/// </summary>
	internal static bool LongHeld(IBaseAction action)
	{
		if (_held.Count == 0)
		{
			return false;
		}

		var patience = DataCenter.DefaultGCDRemain + DataCenter.DefaultGCDTotal;
		if (HeldFor(action) > patience)
		{
			return true;
		}

		if (action.Cooldown.MaxCharges > 1 || !ActionTooltip.StatesDamage(action.Info.AdjustedID))
		{
			return false;
		}

		var recast = action.Cooldown.RecastTimeOneChargeRaw;
		foreach (var held in _held)
		{
			if (StillWaits(held) && held.Until - DataCenter.CombatTimeRaw > patience && recast >= held.Action.Cooldown.RecastTimeOneChargeRaw)
			{
				return true;
			}
		}

		return false;
	}

	// A rotation asks for its buff at least once per GCD while it may go; without that answer nothing waits any more.
	private static bool StillWaits(HeldBuff held)
	{
		var since = DataCenter.CombatTimeRaw - held.At;
		return since >= 0f && since <= DataCenter.DefaultGCDTotal && NearlyReady(held.Action);
	}

	/// <summary>Counts the living party members other than the player.</summary>
	private static int OtherLivingMembers()
	{
		var others = 0;
		foreach (var member in DataCenter.PartyMembers)
		{
			if (!member.IsDead && member.GameObjectId != Player.Object?.GameObjectId)
			{
				others++;
			}
		}

		return others;
	}

	/// <summary>
	/// Checks whether action belongs to the windows of the buff that waits and waits with it: it states damage, is
	/// nearly ready, its recast is at least the buff's, it has one charge, and over the span of the target's fall the
	/// wait costs it nothing - its uses, each inside a window of the buff worth the buff's share more.
	/// </summary>
	internal static bool WaitsWithBuff(IBaseAction action, float start, float end)
	{
		if (_held.Count == 0 || action.Cooldown.MaxCharges > 1 || !NearlyReady(action))
		{
			return false;
		}

		var recast = action.Cooldown.RecastTimeOneChargeRaw;
		HeldBuff? buff = null;
		foreach (var held in _held)
		{
			if (StillWaits(held) && recast >= held.Action.Cooldown.RecastTimeOneChargeRaw && (buff is not { } best || held.Share > best.Share))
			{
				buff = held;
			}
		}

		if (buff is not { } with || !ActionTooltip.StatesDamage(action.Info.AdjustedID))
		{
			return false;
		}

		_ = FallSpan(out var shortest, out var longest);
		var gain = 0f;
		for (var i = 0; i < Falls; i++)
		{
			var fall = Fall(FallAt(shortest, longest, i), start, end);
			gain += UsesWorth(end, start, end, fall, recast, with) - UsesWorth(0f, start, end, fall, recast, with);
		}

		return gain >= 0f;
	}

	// The measured rest counts HP over their loss; the downtime ahead adds its length.
	private static float Fall(float left, float start, float end)
	{
		return Math.Min(left > start ? left + end - start : left, LongestFight);
	}

	private static bool NearlyReady(IBaseAction action)
	{
		return !action.Cooldown.IsCoolingDown || action.Cooldown.RecastTimeRemain < DataCenter.DefaultGCDTotal;
	}

	/// <summary>
	/// What the windows from the first <paramref name="use"/> on bring until the target falls, in seconds of the own damage
	/// outside them: the buff over the burst bound to it, the same for the <paramref name="others"/> it reaches, the burst
	/// itself once per use, and the raid buffs of the others over all of it (burst_downtime_model.py, forecast). With
	/// <paramref name="onlyPlayer"/> neither the hits nor the raid buffs of the others stop from start to end.
	/// </summary>
	private static float Worth(float use, float start, float end, float fall, float lasts, float recast, float own, int others,
		bool onlyPlayer)
	{
		var sum = 0f;
		for (; use < fall; use = After(use + recast, start, end))
		{
			var onTarget = OnTarget(use, use + lasts, start, end, fall);
			var othersOnTarget = onlyPlayer ? OnTarget(use, use + lasts, 0f, 0f, fall) : onTarget;
			var underBuffs = 0f;
			var othersUnderBuffs = 0f;
			var longest = 0f;
			foreach (var buff in _buffs)
			{
				var over = 0f;
				var othersOver = 0f;
				var until = Math.Min(use + lasts, fall);
				for (var at = buff.First; at < until; at = onlyPlayer ? at + buff.Recast : After(at + buff.Recast, start, end))
				{
					var from = Math.Max(at, use);
					var to = Math.Min(at + buff.Lasts, use + lasts);
					var met = OnTarget(from, to, start, end, fall);
					over += met;
					othersOver += onlyPlayer ? OnTarget(from, to, 0f, 0f, fall) : met;
				}

				underBuffs += buff.Share * over;
				othersUnderBuffs += buff.Share * othersOver;
				longest = Math.Max(longest, othersOver);
			}

			sum += own * (((1f + BurstSurplus) * onTarget) + (others * (othersOnTarget + (BurstSurplus * longest))));
			sum += BurstSurplus * Math.Min(lasts, OnTarget(use, use + recast, start, end, fall));
			sum += (underBuffs * ((own * (1f + BurstSurplus)) + BurstSurplus))
				+ (othersUnderBuffs * own * others * (1f + BurstSurplus));
		}

		return sum;
	}

	/// <summary>
	/// What the uses of an attack bring from its first one until the target falls, one recast apart, in uses without a buff;
	/// one due during the downtime waits for its end. A use inside a window of the buff, the first one after the
	/// downtime, counts the buff's share more. All times in seconds from now.
	/// </summary>
	private static float UsesWorth(float use, float start, float end, float fall, float recast, HeldBuff buff)
	{
		var worth = 0f;
		var window = end + Opens(buff.Action);
		for (; use < fall; use = After(use + recast, start, end))
		{
			while (window + buff.Lasts <= use)
			{
				window += buff.Recast;
			}

			worth += use >= window ? 1f + buff.Share : 1f;
		}

		return worth;
	}

	private static float After(float at, float start, float end)
	{
		return at >= start && at < end ? end : at;
	}

	/// <summary>
	/// Returns the seconds of a span that can hit the target: from now on, before it falls and without the part inside
	/// the downtime; 0 when nothing is left.
	/// </summary>
	private static float OnTarget(float from, float to, float start, float end, float fall)
	{
		from = Math.Max(from, 0f);
		to = Math.Min(to, fall);
		return to <= from ? 0f : to - from - Math.Max(0f, Math.Min(to, end) - Math.Max(from, start));
	}
}
