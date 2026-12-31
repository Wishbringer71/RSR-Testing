namespace RotationSolver.Updaters;

/// <summary>A planned action leaves the queue with its window (concept 03, "Eine geplante Aktion von BossMod verfällt mit ihrem Plan").</summary>
internal static partial class BMRPlanUpdater
{
	/// <summary>When the plan now known was read; 0 before the first one.</summary>
	private static long _planTimestamp;

	/// <summary>
	/// Takes every queued planned action out of the queue whose window the current plan no longer holds open, for example
	/// after a phase change moved it, which BossMod does not announce.
	/// </summary>
	private static void DropClosedActions()
	{
		_closedActionIds.Clear();
		foreach (var id in _queuedActions.Keys)
		{
			if (!_activeActionIds.Contains(id))
			{
				_closedActionIds.Add(id);
			}
		}

		foreach (var id in _closedActionIds)
		{
			DataCenter.RemovePlannedActions(_queuedActions[id]);
			_ = _queuedActions.Remove(id);
		}
	}
}
