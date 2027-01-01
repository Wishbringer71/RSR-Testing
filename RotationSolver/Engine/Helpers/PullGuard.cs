using Dalamud.Game.Chat;
using ECommons.DalamudServices;

namespace RotationSolver.Engine.Helpers;

/// <summary>
/// Concept 03, "Den Kampf eröffnen: Bereitschaftsanfrage und Countdown" (A879, A1036): RSR opens no fight while a ready
/// check is open and no countdown runs, whatever the engage setting or a priority rule allows; and when RSR itself
/// opens a fight out of combat, the trace says so, with what let it.
/// </summary>
internal static class PullGuard
{
	// LogMessage rows (A1036; xivapi v2, 09.12.2026): 3790 "You have commenced a ready check.", 3791 "... have initiated a
	// ready check.", 3794 "Ready check complete." - row ids, the same in every client language.
	private const uint ReadyCheckCommenced = 3790;
	private const uint ReadyCheckInitiated = 3791;
	private const uint ReadyCheckComplete = 3794;

	// When the open ready check began; null with none open. The game's own entries (AgentReadyCheck) keep "awaiting" after
	// a check ends, so they do not tell whether one runs (A1036).
	private static DateTime? _openSince;

	private static bool _heldWritten;
	private static bool _openedWritten;

	/// <summary>Starts listening for ready checks in the game's log and for area changes.</summary>
	internal static void Enable()
	{
		Svc.Chat.LogMessage += OnLogMessage;
		Svc.ClientState.TerritoryChanged += OnTerritoryChanged;
	}

	/// <summary>Stops listening for ready checks and area changes and forgets an open ready check.</summary>
	internal static void Disable()
	{
		Svc.Chat.LogMessage -= OnLogMessage;
		Svc.ClientState.TerritoryChanged -= OnTerritoryChanged;
		_openSince = null;
	}

	/// <summary>Whether a ready check is open: begun, and not yet complete, left behind in another area or ended by a fight.</summary>
	internal static bool ReadyCheckOpen => _openSince != null;

	/// <summary>
	/// Tracks the ready check from the game's log messages: one begun by anyone opens it, its completion closes it.
	/// Works in every client language.
	/// </summary>
	private static void OnLogMessage(ILogMessage message)
	{
		switch (message.LogMessageId)
		{
			case ReadyCheckCommenced or ReadyCheckInitiated:
				_openSince = DateTime.UtcNow;
				_heldWritten = false;
				break;
			case ReadyCheckComplete:
				_openSince = null;
				break;
		}
	}

	// A check left behind in another area ends without its completion message (19:02:24 to 19:02:45 on 09.12.2026).
	private static void OnTerritoryChanged(uint territory) => _openSince = null;

	// "pull: RSR opened" names whether a check was open, and for how long.
	private static string OpenText => _openSince is { } since ? $"open {(DateTime.UtcNow - since).TotalSeconds:F0} s" : "none";

	/// <summary>
	/// Whether attacking <paramref name="enemy"/> would open a fight while the party still answers a ready check: out of
	/// combat, outside PvP, no countdown running, and the enemy not fighting yet (<see cref="DataCenter.NotFightingYet"/>).
	/// </summary>
	internal static bool HoldsPull(IBattleChara enemy)
	{
		if (DataCenter.InCombat)
		{
			// A fight began: whatever check was open is over for the pull (none can start in combat, LogMessage 3795).
			_openSince = null;
			return false;
		}

		if (DataCenter.IsPvP || Service.CountDownTime > 0 || !DataCenter.NotFightingYet(enemy) || _openSince is null)
		{
			return false;
		}

		if (!_heldWritten)
		{
			_heldWritten = true;
			DefenseTrace.Line($"pull: held - ready check {OpenText}, no countdown; {enemy.Name} is not fighting");
		}

		return true;
	}

	/// <summary>
	/// RSR's own action <paramref name="action"/> just went out. Out of combat on an enemy not fighting yet it opened the
	/// fight: one line until the next fight starts, with the engage setting, the countdown, the ready check and what admits the
	/// enemy beside the setting - a priority rule, a name set over IPC, the mode Henched - the line that tells an opening by RSR from one by the player's own press.
	/// </summary>
	internal static void NoteOwnAction(IAction action)
	{
		if (DataCenter.InCombat)
		{
			_openedWritten = false;
			return;
		}

		if (_openedWritten || action is not IBaseAction act || OpenedOn(act.Target) is not { } target)
		{
			return;
		}

		_openedWritten = true;
		var engage = DataCenter.ActiveIpcOverrides?.HostileType is { } overridden
			? $"{overridden} (set over IPC)"
			: Service.Config.HostileType.ToString();
		DefenseTrace.Line($"pull: RSR opened the fight with {act.Name} #{act.Info.ID} on {target.Name}, not fighting yet | engage {engage}"
			+ $" | countdown {Service.CountDownTime:F1} s | ready check {OpenText}"
			+ $" | party {DataCenter.PartyMembers.Count} | priority rule {target.IsTopPriorityHostile()}"
			+ $" | name set over IPC {target.IsTopPriorityNamedHostile()} | Henched {DataCenter.IsHenched}");
	}

	// The enemy not fighting yet that the action reaches: its target, or one in its area (an area around the player has
	// the player as target).
	private static IBattleChara? OpenedOn(TargetResult result)
	{
		if (result.Target is IBattleChara target && target.IsEnemy() && DataCenter.NotFightingYet(target))
		{
			return target;
		}

		if (result.AffectedTargets != null)
		{
			foreach (var affected in result.AffectedTargets)
			{
				if (affected != null && affected.IsEnemy() && DataCenter.NotFightingYet(affected))
				{
					return affected;
				}
			}
		}

		return null;
	}
}
