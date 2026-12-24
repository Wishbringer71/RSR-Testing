using ECommons.ExcelServices;

namespace RotationSolver.Engine.Helpers;

/// <summary>
/// Concept 03, "K1, erster Schritt – Grundlagen" (A914, A1466): whether an own damage buff waits for the end of a downtime
/// BossModReborn announces inside its window. Both choices are played to the fall of the target, in real time: the
/// downtime takes no HP, the recasts run on. What counts is how long the windows meet the target, and how long the raid
/// buffs of the others lie over them. Game thread.
/// </summary>
internal static class DowntimeHold
{
	/// <summary>One raid buff of another member: its share of the damage, seconds until its next use (negative while it runs),
	/// how long it lasts and how often it comes.</summary>
	internal readonly record struct RaidBuff(float Share, float First, float Lasts, float Recast);

	private static readonly List<RaidBuff> _buffs = [];

	// The buff that waits now, and every window buff asked about so far: two of one burst belong together.
	private static IBaseAction? _held;
	private static float _heldAt;
	private static readonly Dictionary<uint, (IBaseAction Action, float Lasts)> _windows = [];
	private static Job _job;

	// Bounds the loops below: an enemy barely scratched has a time to kill of hours, and no fight lasts longer than this.
	private const float LongestFight = 1200f;

	/// <summary>Whether <paramref name="action"/>, a buff of <paramref name="lasts"/> seconds, waits for the end of the
	/// downtime from <paramref name="start"/> to <paramref name="end"/>; <paramref name="why"/> names both sums.</summary>
	internal static bool Waits(IBaseAction action, float lasts, float recast, float start, float end, out string why)
	{
		why = string.Empty;
		if (_job != DataCenter.Job)
		{
			// The recast groups of another job mean other actions.
			_job = DataCenter.Job;
			_held = null;
			_windows.Clear();
		}

		_windows[action.ID] = (action, lasts);
		if (!NearlyReady(action) || AnotherWindowRuns(action))
		{
			return false;
		}

		GroupBurstWatch.CollectBuffs(_buffs, recast, end);
		var left = DataCenter.HostileTarget is { } target ? target.GetCorrectedTTK() : float.NaN;
		if (float.IsNaN(left))
		{
			if (_buffs.Count > 0 && start >= DataCenter.DefaultGCDTotal)
			{
				return false;
			}

			why = "the fall of the target is not known yet";
		}
		else
		{
			var fall = Fall(left, start, end);
			var now = Met(0f, start, end, fall, lasts, recast);
			var held = Met(end, start, end, fall, lasts, recast);
			if (held <= now)
			{
				return false;
			}

			why = $"{held:F1} s of buff on the target against {now:F1} s now";
		}

		_held = action;
		_heldAt = DataCenter.CombatTimeRaw;
		return true;
	}

	/// <summary>
	/// Whether <paramref name="action"/> belongs to the windows of the buff that waits and waits with it: its recast is at least
	/// the buff's, it has one charge, and the wait costs it no use before the target falls.
	/// </summary>
	internal static bool WaitsWithBuff(IBaseAction action, float start, float end)
	{
		var since = DataCenter.CombatTimeRaw - _heldAt;
		if (_held is not { } held || since < 0f || since > DataCenter.DefaultGCDTotal || !NearlyReady(held)
			|| action.Cooldown.MaxCharges > 1 || !NearlyReady(action))
		{
			return false;
		}

		var recast = action.Cooldown.RecastTimeOneChargeRaw;
		if (recast < held.Cooldown.RecastTimeOneChargeRaw || !ActionTooltip.StatesDamage(action.Info.AdjustedID))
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

	private static bool AnotherWindowRuns(IBaseAction action)
	{
		foreach (var (id, (other, lasts)) in _windows)
		{
			if (id != action.ID && other.EnoughLevel && other.Cooldown.IsCoolingDown && other.Cooldown.RecastTimeElapsedRaw < lasts)
			{
				return true;
			}
		}

		return false;
	}

	/// <summary>The seconds of all windows from the first <paramref name="use"/> on that meet the target, each raid buff over
	/// them adding its share.</summary>
	private static float Met(float use, float start, float end, float fall, float lasts, float recast)
	{
		var sum = 0f;
		for (; use < fall; use = After(use + recast, start, end))
		{
			sum += OnTarget(use, use + lasts, start, end, fall);
			foreach (var buff in _buffs)
			{
				var until = Math.Min(use + lasts, fall);
				for (var at = buff.First; at < until; at = After(at + buff.Recast, start, end))
				{
					sum += buff.Share * OnTarget(Math.Max(at, use), Math.Min(at + buff.Lasts, use + lasts), start, end, fall);
				}
			}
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
