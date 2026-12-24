using ECommons.GameHelpers;

namespace RotationSolver.Engine.Helpers;

/// <summary>
/// Concept 03, "K1, erster Schritt – Grundlagen" (A914, A1466, A1468): whether an own damage buff waits for the end of a downtime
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

	// The buffs that wait now, each with the time of its last answer and the end of the downtime.
	private static readonly List<(IBaseAction Action, float At, float Until)> _held = [];

	// How much more the own attacks deal inside an own window than outside it: the median of twelve buffs in 30 logs (0.29 to
	// 1.09), the buff itself taken out. The job's own value would gain 0.009 s of damage per downtime (burst_downtime_model.py).
	private const float BurstSurplus = 0.65f;

	// Bounds the loops below: an enemy barely scratched has a time to kill of hours, and no fight lasts longer than this.
	private const float LongestFight = 1200f;

	/// <summary>Whether <paramref name="action"/>, a buff of <paramref name="lasts"/> seconds, waits for the end of the
	/// downtime from <paramref name="start"/> to <paramref name="end"/>; <paramref name="why"/> names both sums. With
	/// <paramref name="onlyPlayer"/> the others go on hitting the target meanwhile.</summary>
	internal static bool Waits(IBaseAction action, float lasts, float recast, float start, float end, bool onlyPlayer, out string why)
	{
		why = string.Empty;
		// Two buffs of one burst belong together: once one runs, the other follows.
		if (!NearlyReady(action) || OwnWindows.AnotherRuns(action))
		{
			return false;
		}

		GroupBurstWatch.CollectBuffs(_buffs, recast, end);
		var left = DataCenter.HostileTarget is { } target ? target.GetCorrectedTTK() : float.NaN;
		if (float.IsNaN(left))
		{
			if (_buffs.Count > 0 && (onlyPlayer || start >= DataCenter.DefaultGCDTotal))
			{
				return false;
			}

			why = "the fall of the target is not known yet";
		}
		else
		{
			var fall = onlyPlayer ? Math.Min(left, LongestFight) : Fall(left, start, end);
			var own = ActionTooltip.RaidBuffShare(action.Info.AdjustedID);
			var others = ActionTooltip.ReachesParty(action.Info.AdjustedID) ? OtherLivingMembers() : 0;
			var now = Worth(0f, start, end, fall, lasts, recast, own, others, onlyPlayer);
			var held = Worth(end, start, end, fall, lasts, recast, own, others, onlyPlayer);
			if (held <= now)
			{
				return false;
			}

			why = $"{held:F1} s of own damage against {now:F1} s now";
		}

		for (var i = _held.Count - 1; i >= 0; i--)
		{
			if (_held[i].Action.ID == action.ID || !StillWaits(_held[i]))
			{
				_held.RemoveAt(i);
			}
		}

		_held.Add((action, DataCenter.CombatTimeRaw, DataCenter.CombatTimeRaw + end));
		return true;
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

	// A rotation asks for its buff at least once per GCD while it may go; without that answer nothing waits any more.
	private static bool StillWaits((IBaseAction Action, float At, float Until) held)
	{
		var since = DataCenter.CombatTimeRaw - held.At;
		return since >= 0f && since <= DataCenter.DefaultGCDTotal && NearlyReady(held.Action);
	}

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
	/// Whether <paramref name="action"/> belongs to the windows of the buff that waits and waits with it: its recast is at least
	/// the buff's, it has one charge, and the wait costs it no use before the target falls.
	/// </summary>
	internal static bool WaitsWithBuff(IBaseAction action, float start, float end)
	{
		if (_held.Count == 0 || action.Cooldown.MaxCharges > 1 || !NearlyReady(action))
		{
			return false;
		}

		var recast = action.Cooldown.RecastTimeOneChargeRaw;
		var belongs = false;
		foreach (var held in _held)
		{
			belongs |= StillWaits(held) && recast >= held.Action.Cooldown.RecastTimeOneChargeRaw;
		}

		if (!belongs || !ActionTooltip.StatesDamage(action.Info.AdjustedID))
		{
			return false;
		}

		var left = DataCenter.HostileTarget is { } target ? target.GetCorrectedTTK() : float.NaN;
		if (float.IsNaN(left))
		{
			return true;
		}

		var fall = Fall(left, start, end);
		return Uses(end, start, end, fall, recast) >= Uses(0f, start, end, fall, recast);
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

	private static int Uses(float use, float start, float end, float fall, float recast)
	{
		var uses = 0;
		for (; use < fall; use = After(use + recast, start, end))
		{
			uses++;
		}

		return uses;
	}

	private static float After(float at, float start, float end)
	{
		return at >= start && at < end ? end : at;
	}

	private static float OnTarget(float from, float to, float start, float end, float fall)
	{
		from = Math.Max(from, 0f);
		to = Math.Min(to, fall);
		return to <= from ? 0f : to - from - Math.Max(0f, Math.Min(to, end) - Math.Max(from, start));
	}
}
