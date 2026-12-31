using RotationSolver.Integrations.IPC;

namespace RotationSolver.Updaters;

/// <summary>Reads what BossModReborn's module says about each enemy (concept 03, "BossModReborns Reihenfolge und Sperren").</summary>
internal static partial class BossModUpdater
{
	/// <summary>
	/// Fills <see cref="DataCenter.BMRTargets"/>; leaves it empty without an active module, with a BossModReborn before
	/// 7.5.8.40 and when the call fails.
	/// </summary>
	private static void ReadTargets()
	{
		var targets = DataCenter.BMRTargets;
		targets.Clear();
		if (!DataCenter.BMRHasActiveModule || BossModIpc.HasPresets || BMRTimeline_IPCSubscriber.GetTargets is not { } list)
		{
			return;
		}

		try
		{
			foreach (var target in BMRTimeline_IPCSubscriber.ReadList<BMRTimeline_IPCSubscriber.Target>(list()))
			{
				targets[target.ID] = new(target.Priority, target.ShouldBeInterrupted, target.ShouldBeStunned);
			}
		}
		catch (Exception ex)
		{
			LogIpcError("Hints.GetTargets", ex);
			targets.Clear();
		}
	}
}
