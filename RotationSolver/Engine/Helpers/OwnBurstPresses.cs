using RotationSolver.Engine.Actions;
using RotationSolver.Engine.State;

namespace RotationSolver.Engine.Helpers;

/// <summary>
/// Concept 14, "Alle Jobs: warten auf eine Aktion, die RSR nicht drückt" (A1735): when the player's own actions took effect
/// in this fight, to tell a burst action RSR leaves alone but the player presses himself.
/// </summary>
internal static class OwnBurstPresses
{
	private static readonly Dictionary<uint, List<DateTime>> _presses = [];

	/// <summary>
	/// Notes an action of the player's that took effect, and drops what he used before this fight.
	/// </summary>
	internal static void Note(uint actionId)
	{
		if (!_presses.TryGetValue(actionId, out var times))
		{
			_presses[actionId] = times = [];
		}

		var start = FightStart();
		while (times.Count > 0 && times[0] < start)
		{
			times.RemoveAt(0);
		}

		times.Add(DateTime.UtcNow);
	}

	/// <summary>
	/// Whether the player can be expected to press <paramref name="action"/>: he did in this fight, and it has not stood
	/// ready for longer than he left it at his quickest, a GCD at least. Waiting pays only for seconds, so his quickest
	/// press counts, not his last.
	/// </summary>
	internal static bool Expected(IBaseAction action)
	{
		if (DataCenter.CombatTimeRaw <= 0f
			|| (!_presses.TryGetValue(action.ID, out var times) && !_presses.TryGetValue(action.AdjustedID, out times)))
		{
			return false;
		}

		var start = FightStart();
		var ready = start;
		var quickest = float.MaxValue;
		foreach (var time in times)
		{
			if (time < start)
			{
				continue;
			}

			quickest = Math.Min(quickest, Math.Max(0f, (float)(time - ready).TotalSeconds));
			ready = time.AddSeconds(action.Cooldown.RecastTimeOneChargeRaw);
		}

		return quickest < float.MaxValue
			&& (DateTime.UtcNow - ready).TotalSeconds < Math.Max(quickest, DataCenter.DefaultGCDTotal);
	}

	// A GCD before the fight: a burst action pressed on the pull takes effect as the fight begins.
	private static DateTime FightStart() => DateTime.UtcNow.AddSeconds(-DataCenter.CombatTimeRaw - DataCenter.DefaultGCDTotal);
}
