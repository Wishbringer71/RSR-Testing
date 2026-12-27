using Action = Lumina.Excel.Sheets.Action;

namespace RotationSolver.Engine.Helpers;

/// <summary>
/// Concept 07, "Ein Einzel-HoT wird nach seinem letzten Tick erneuert" (A1583): how long after an own GCD its status stands on
/// the target. It belongs to the action - 1.03 s for Regen (1,872 casts, 5th to 95th percentile 1.02 to 1.03 s), 1.29 s for Dia
/// (5,412) - and a wrong one costs ticks: with 0.6 s assumed for both, a tenth to a fifth of a tick per renewal in the model.
/// Game thread.
/// </summary>
internal static partial class DotPlanner
{
	private static readonly Dictionary<uint, float> _arrivals = [];
	private static Applied? _applied;

	// The own GCD whose status is on its way: at most one, since the status stands before the next GCD goes.
	private sealed record Applied(uint Action, string Name, IBattleChara Target, StatusID Status, float Before, long At);

	/// <summary>The measured time between the action and its status, or the default until the first measurement.</summary>
	private static float Arrival(uint actionId)
	{
		return _arrivals.TryGetValue(actionId, out var seconds) ? seconds : ApplyDelay;
	}

	/// <summary>An own action's effect has arrived: when it is a GCD that lays a status on its target, its arrival is measured.</summary>
	internal static void NoteOwnEffect(Action action, IGameObject? target)
	{
		if (!action.IsRealGCD() || target is not IBattleChara receiver
			|| !DataCenter.ApplyStatus.TryGetValue(receiver.GameObjectId, out var status) || status == 0)
		{
			return;
		}

		_applied = new Applied(action.RowId, action.Name.ExtractText(), receiver, (StatusID)status,
			OwnLeft(receiver, (StatusID)status), Environment.TickCount64);
	}

	/// <summary>
	/// Every frame: whether the status laid last stands now. It shows as a rise of its time by more than a tick, which neither
	/// its running down nor the server's corrections bring. A pause in the reading only lengthens a measurement, so the
	/// shortest one holds.
	/// </summary>
	internal static void WatchArrival()
	{
		if (_applied is not { } applied)
		{
			return;
		}

		var waited = Environment.TickCount64 - applied.At;
		if (waited > DotTickTracker.TickMs || !applied.Target.IsValid())
		{
			_applied = null;
			return;
		}

		var left = OwnLeft(applied.Target, applied.Status);
		if (TimeSpan.FromSeconds(left - applied.Before).TotalMilliseconds <= DotTickTracker.TickMs)
		{
			return;
		}

		_applied = null;
		var seconds = (float)TimeSpan.FromMilliseconds(waited).TotalSeconds;
		_arrivals[applied.Action] = _arrivals.TryGetValue(applied.Action, out var known) ? Math.Min(known, seconds) : seconds;
		if (StatusHelper.IsAnyHealOverTime(applied.Status))
		{
			var end = applied.At + (long)TimeSpan.FromSeconds(applied.Before).TotalMilliseconds;
			var now = applied.At + waited;
			var cut = DotTickTracker.CountTicks(applied.Target.GameObjectId, now, end);
			var missed = applied.Before > 0f ? DotTickTracker.CountTicks(applied.Target.GameObjectId, end, now) : 0f;
			DefenseTrace.Line($"heal over time renewed: {applied.Name}, {applied.Before:F1} s left, cut {cut:F1} tick(s),"
				+ $" missed {missed:F1}, status after {seconds:F2} s");
		}
	}

	// 0 too for a status that shows no time yet, or never will: float.MaxValue is no reading a rise can be measured from, and
	// a time span cannot hold it (A1596).
	private static float OwnLeft(IBattleChara target, StatusID status)
	{
		var left = StatusHelper.MinStatusRemainingTime(target, true, [status], out var found);
		return found && left < float.MaxValue ? Math.Max(left, 0f) : 0f;
	}
}
