using ECommons.GameHelpers;
using RotationSolver.Integrations.IPC;

namespace RotationSolver.Engine.Helpers;

/// <summary>
/// Concept 03, "Tödlicher Zähler" (A990): while a status that kills when its counter reaches zero runs on the player and
/// healing does not end it (<see cref="StatusHelper.IsDeathCounter"/>), BossMod's "Automatic movement" with pathfinding
/// walks him to where the fight's module puts the cure - its goal zones and inverted forbidden zones, the tiles of the
/// Taurus of the Crucible's second board among them. RSR switches its own preset on only for that time, never while
/// BossMod's AI has walked in this fight or another preset is active. It judges itself: a counter that runs out while
/// BossMod walks him is a failure, and the second one for a status stops the move for it until the area changes.
/// </summary>
internal static class DeathCounterMove
{
	private const string PresetName = BossModMove.DeathCounterPreset;

	// BossMod's preset format: module type name, then track and option names (BossModReborn d73435e, NormalMovement).
	private const string PresetJson = "{\"Name\":\"" + PresetName + "\",\"Modules\":{"
		+ "\"BossMod.Autorotation.MiscAI.NormalMovement\":[{\"Track\":\"Destination\",\"Option\":\"Pathfind\"}]}}";

	private static bool _created, _refused, _leftoverChecked;
	private static uint _status;
	private static string _statusName = string.Empty;
	private static float _left;
	private static DateTime _openedAt;

	// Review A990: a counter that ended is judged only once its last time left and a GCD have passed - the death at its
	// expiry may come a frame after the status went, and a cleansed one must show no death in that span.
	private static (uint Status, string Name, float Left, float Walked, DateTime Until)? _verdictDue;
	// code.md, "Entscheidung zur Laufzeit": a move that costs only damage when wrong stays after the first failure; the
	// second one for a status ends it until the area changes.
	private static readonly HashSet<uint> _failedOnce = [], _off = [];
	private static string? _tracedWhyNot;
	// Review A1001: the counter BossMod did not take the preset for - asked once per counter, not every frame.
	private static uint _notTakenFor;

	/// <summary>RSR's own preset walks the player now; the positional move gives way while it does.</summary>
	internal static bool Active { get; private set; }

	internal static void Update()
	{
		_ = BossModMove.AiWalks();
		if (!_leftoverChecked && BMRInfo_IPCSubscriber.IsEnabled)
		{
			_leftoverChecked = true;
			if (!Active && BMRInfo_IPCSubscriber.PresetsGetActive?.Invoke() == PresetName)
			{
				_ = BMRInfo_IPCSubscriber.PresetsClearActive?.Invoke();
				DefenseTrace.Line($"death counter move: {PresetName} was still active from an earlier session - switched off");
			}
		}

		var player = Player.Object;
		JudgeDue(player);
		var (status, left) = player == null ? (0u, 0f) : Running(player);
		if (Active && player == null)
		{
			Close("no player");
		}
		else if (Active && player!.IsDead)
		{
			// Review A1001: the counter kills only at zero - a death while it last showed more than a GCD came from elsewhere.
			if (_left > DataCenter.DefaultGCDTotal)
			{
				DefenseTrace.Line($"death counter move: you died with {_left:F1} s left on {_statusName} - not the counter");
			}
			else
			{
				Failed(_status, _statusName, (float)(DateTime.Now - _openedAt).TotalSeconds);
			}

			Close("you died");
		}
		else if (Active && Remaining(player!, _status) <= 0f)
		{
			_verdictDue = (_status, _statusName, _left, (float)(DateTime.Now - _openedAt).TotalSeconds,
				DateTime.Now.AddSeconds(_left + DataCenter.DefaultGCDTotal));
			Close("the counter ended");
		}
		else if (Active)
		{
			// A second counter with less time does not change which one RSR walks for: the move runs until this one ends.
			_left = Remaining(player!, _status);
		}

		if (status == 0)
		{
			_notTakenFor = 0;
			Close("no death counter runs");
			return;
		}

		var why = !Service.Config.MoveToEndDeathCounter ? "the option is off"
			: !DataCenter.IsActivated() ? "RSR does not play"
			: !DataCenter.InCombat ? "not in combat"
			: DataCenter.IsPvP ? "PvP"
			: _off.Contains(status) ? $"off for {StatusHelper.StatusNameOf(status)} in this area - it ran out twice"
			: !BMRInfo_IPCSubscriber.IsEnabled ? "BossMod is not running"
			: _refused ? "BossMod refused the preset"
			: BossModMove.AiWalks() ? "BossMod's AI walks you in this fight"
			: BossModMove.ForeignPreset() is { } other ? $"your BossMod preset {other} is active"
			: string.Empty;
		if (why.Length > 0)
		{
			Close(why);
			TraceWhyNot(why);
			return;
		}

		Open(status, left);
	}

	internal static void AreaChanged()
	{
		Close("area changed");
		_verdictDue = null;
		_failedOnce.Clear();
		_off.Clear();
		_tracedWhyNot = null;
	}

	internal static void Dispose() => Close("RSR unloads");

	// The death counter on the player with the least time left, and that time.
	private static (uint Status, float Left) Running(IBattleChara player)
	{
		var found = 0u;
		var least = float.MaxValue;
		foreach (ref readonly var status in player.GetStatuses())
		{
			if (status.StatusId != 0 && status.RemainingTime > 0f && status.RemainingTime < least && StatusHelper.IsDeathCounter(status.StatusId))
			{
				found = status.StatusId;
				least = status.RemainingTime;
			}
		}

		return (found, found == 0 ? 0f : least);
	}

	private static float Remaining(IBattleChara player, uint statusId)
	{
		foreach (ref readonly var status in player.GetStatuses())
		{
			if (status.StatusId == statusId && status.RemainingTime > 0f)
			{
				return status.RemainingTime;
			}
		}

		return 0f;
	}

	// The counter RSR walked for ended: a death before its verdict is due is a failure, none a cleanse.
	private static void JudgeDue(IBattleChara? player)
	{
		if (_verdictDue is not { } due)
		{
			return;
		}

		if (player is { IsDead: true })
		{
			_verdictDue = null;
			Failed(due.Status, due.Name, due.Walked);
		}
		else if (DateTime.Now > due.Until)
		{
			_verdictDue = null;
			DefenseTrace.Line($"death counter move: {due.Name} ended after {due.Walked:F1} s, {due.Left:F1} s left (cleansed)");
		}
	}

	private static void Failed(uint status, string name, float walked)
	{
		var second = !_failedOnce.Add(status);
		if (second)
		{
			_ = _off.Add(status);
		}

		DefenseTrace.Line($"death counter move: {name} ran out while BossMod walked you ({walked:F1} s)"
			+ (second ? " - off for it in this area, the second time" : string.Empty));
	}

	private static void Open(uint status, float left)
	{
		if (Active)
		{
			return;
		}

		if (!_created)
		{
			// Without BossMod's preset interface (an older BossMod) nothing is decided; it is asked again next time.
			if (BMRInfo_IPCSubscriber.PresetsCreate?.Invoke(PresetJson, true) is not { } created)
			{
				TraceWhyNot("BossMod has no preset interface");
				return;
			}

			_created = true;
			_refused = !created;
			if (_refused)
			{
				DefenseTrace.Line($"death counter move: BossMod refused the preset {PresetName} - its module or option has another name now");
				return;
			}
		}

		if (status == _notTakenFor)
		{
			return;
		}

		if (BMRInfo_IPCSubscriber.PresetsSetActive?.Invoke(PresetName) != true)
		{
			_notTakenFor = status;
			TraceWhyNot("BossMod did not take the preset");
			return;
		}

		Active = true;
		(_status, _statusName, _left, _openedAt) = (status, StatusHelper.StatusNameOf(status), left, DateTime.Now);
		_tracedWhyNot = null;
		DefenseTrace.Line($"death counter move: {_statusName} runs, {left:F1} s left - BossMod walks you");
	}

	private static void Close(string why)
	{
		if (!Active)
		{
			return;
		}

		Active = false;
		_status = 0;
		if (BMRInfo_IPCSubscriber.PresetsGetActive?.Invoke() == PresetName)
		{
			_ = BMRInfo_IPCSubscriber.PresetsClearActive?.Invoke();
		}

		DefenseTrace.Line($"death counter move: off for {_statusName} - {why}");
	}

	private static void TraceWhyNot(string why)
	{
		if (_tracedWhyNot != why)
		{
			_tracedWhyNot = why;
			DefenseTrace.Line($"death counter move: not now - {why}");
		}
	}
}
