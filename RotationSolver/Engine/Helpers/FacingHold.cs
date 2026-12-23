using ECommons.GameHelpers;

namespace RotationSolver.Engine.Helpers;

/// <summary>
/// Concept 03, "Blickrichtung halten vor einem Zwangsmarsch" (A1007): a march order (Forward March, About Face, Left Face,
/// Right Face) moves the player relative to the facing when it runs out, Lauda's Unseen Force throws along it, and during
/// Forced March the facing is the march. An action that turns to its target or moves to it sets that facing at the press,
/// so close before the expiry, and during the march, such an action takes no target. RSR does not turn: the facing stays
/// as the player, BossMod or its AI set it. Holding costs damage, never life; the trace names how far the facing moved
/// from the start of the hold to the expiry.
/// </summary>
internal static class FacingHold
{
	private readonly record struct Hold(string Name, float Rotation);

	// Status id -> the facing when the hold began; written by the frame update, read only there.
	private static readonly Dictionary<uint, Hold> _held = [];
	private static readonly List<uint> _gone = [];

	/// <summary>
	/// Whether an action that faces its target, pressed now, would still set the facing a forced march reads: it goes off
	/// in <paramref name="startsIn"/> seconds, casts for <paramref name="castTime"/> and the server keeps its facing for
	/// <paramref name="keeps"/> seconds after (its lock, A809), and a march order or throw runs out within that plus the
	/// measured lead - or the player marches now.
	/// </summary>
	internal static bool Holds(float castTime, float startsIn, float keeps)
	{
		if (!Service.Config.KeepFacingBeforeForcedMarch || !DataCenter.InCombat || Player.Object is not { } player)
		{
			return false;
		}

		var reach = Math.Max(0f, startsIn) + Math.Max(0f, castTime) + Math.Max(0f, keeps) + GazeWatch.MeasuredLead();
		foreach (ref readonly var status in player.GetStatuses())
		{
			if (status.StatusId == 0)
			{
				continue;
			}

			var bound = StatusHelper.FacingBoundOf(status.StatusId);
			if (bound == FacingBound.March || (bound == FacingBound.Order && StatusCountdown.Left(in status) <= reach))
			{
				return true;
			}
		}

		return false;
	}

	/// <summary>Whether any status on the player binds its facing: the positional move, which turns him by walking, gives way.</summary>
	internal static bool Pending()
	{
		if (!Service.Config.KeepFacingBeforeForcedMarch || Player.Object is not { } player)
		{
			return false;
		}

		foreach (ref readonly var status in player.GetStatuses())
		{
			if (status.StatusId != 0 && StatusHelper.FacingBoundOf(status.StatusId) != FacingBound.None)
			{
				return true;
			}
		}

		return false;
	}

	/// <summary>
	/// Every frame: notes the facing when a facing-bound status starts holding and, when it ends, how far the facing moved
	/// meanwhile - the measure of whether the hold kept it (code.md, "Entscheidung zur Laufzeit").
	/// </summary>
	internal static void Update()
	{
		var player = Player.Object;
		if (player == null || !Service.Config.KeepFacingBeforeForcedMarch)
		{
			_held.Clear();
			return;
		}

		var lead = GazeWatch.MeasuredLead();
		foreach (ref readonly var status in player.GetStatuses())
		{
			if (status.StatusId == 0 || _held.ContainsKey(status.StatusId))
			{
				continue;
			}

			var bound = StatusHelper.FacingBoundOf(status.StatusId);
			if (bound == FacingBound.None)
			{
				continue;
			}

			// A GCD and its lock is the longest any action RSR presses reaches; a march holds from its start.
			var holding = bound == FacingBound.March || StatusCountdown.Left(in status) <= DataCenter.DefaultGCDTotal + lead;
			if (!holding)
			{
				continue;
			}

			var name = $"{StatusHelper.StatusNameOf(status.StatusId)} ({status.StatusId})";
			_held[status.StatusId] = new Hold(name, player.Rotation);
			DefenseTrace.Line($"facing hold: {name} {StatusCountdown.Left(in status):F1} s left - holding actions that turn you");
		}

		if (_held.Count == 0)
		{
			return;
		}

		_gone.Clear();
		foreach (var (id, hold) in _held)
		{
			if (!Carries(player, id))
			{
				_gone.Add(id);
				var moved = MathF.Abs(float.RadiansToDegrees(MathF.IEEERemainder(player.Rotation - hold.Rotation, MathF.Tau)));
				DefenseTrace.Line($"facing hold: {hold.Name} ran out, facing moved {moved:F0}° since the hold began");
			}
		}

		foreach (var id in _gone)
		{
			_ = _held.Remove(id);
		}
	}

	internal static void AreaChanged() => _held.Clear();

	private static bool Carries(IBattleChara player, uint statusId)
	{
		foreach (ref readonly var status in player.GetStatuses())
		{
			if (status.StatusId == statusId)
			{
				return true;
			}
		}

		return false;
	}
}
