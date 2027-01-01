using ECommons.DalamudServices;

namespace RotationSolver.Engine.Helpers;

internal static partial class TimeToKillTracker
{
	private static uint _areaTerritory;

	private static long _sampleGap;

	// A527: every fall this sample shows against the earlier ones of the same enemy, and against its last full health.
	/// <summary>
	/// Feeds into the area's largest falls every fall in health this sample shows against the enemy's earlier samples
	/// and its last full health, but only from the moment the enemy counts as yours; before that, or without known
	/// maximum HP, it does nothing.
	/// </summary>
	private static void LearnFall(History history, long now, float ratio)
	{
		if (history.MaxHp == 0 || history.YoursSince < 0)
		{
			return;
		}

		if (history.FullTick >= history.YoursSince)
		{
			LearnAreaFall(now - history.FullTick, (1f - ratio) * history.MaxHp);
		}

		foreach ((var tick, var earlier) in history.Samples)
		{
			if (tick >= history.YoursSince)
			{
				LearnAreaFall(now - tick, (earlier - ratio) * history.MaxHp);
			}
		}
	}

	// The last sample before this one counts as yours already: the hit that turned the enemy to you fell between them, and at
	// full health it is the start of the whole fall.
	/// <summary>
	/// Keeps since when the enemy counts as yours: from the last sample before it turned to your side or you targeted
	/// it, as the hit that turned it fell between them, or from its last full health. Resets it while it has never
	/// fought your side and is not your target.
	/// </summary>
	private static void FollowSide(History history, IBattleChara target, long now)
	{
		history.AttackedYourSide = history.AttackedYourSide || target.FightsYourSide();
		if (!history.AttackedYourSide && ECommons.GameHelpers.Player.Object?.TargetObjectId != target.GameObjectId)
		{
			history.YoursSince = -1;
		}
		else if (history.YoursSince < 0)
		{
			history.YoursSince = history.LastTick > 0 ? history.LastTick : history.FullTick >= 0 ? history.FullTick : now;
		}
	}

	/// <summary>
	/// Counts an enemy's death as a fall to zero HP for what the group's damage can take in a time, once per enemy;
	/// does nothing for an untracked one.
	/// </summary>
	private static void LearnDeath(ulong id, long now)
	{
		if (_histories.TryGetValue(id, out var history) && !history.Ended)
		{
			history.Ended = true;
			LearnFall(history, now, 0f);
		}
	}

	/// <summary>
	/// Keeps the largest HP loss seen in this area over a time span, indexed by the number of sampling intervals it
	/// covers; ignores spans and losses of zero or less.
	/// </summary>
	private static void LearnAreaFall(long distance, float fall)
	{
		if (fall <= 0f || distance <= 0 || _sampleGap <= 0)
		{
			return;
		}

		// Counted in intervals, not seconds: the samples come a little more than a second apart, and four intervals
		// read in whole seconds would land beside the span of four.
		var index = (int)Math.Round((double)distance / _sampleGap);
		while (_areaFall.Count <= index)
		{
			_areaFall.Add(0f);
		}

		_areaFall[index] = Math.Max(_areaFall[index], fall);
	}

	private static readonly List<(long Tick, float Ratio)> _points = [];
}
