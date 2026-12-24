using FFXIVClientStructs.FFXIV.Client.Game;

namespace RotationSolver.Updaters;

internal static partial class ActionUpdater
{
	/// <summary>
	/// Drops the next action and its GCD when the figure chosen for it has left the object table (concept 03, "Dritte
	/// Invariante"): True North and the windows read that target before the rotation chooses again.
	/// </summary>
	internal static void DropGoneTargets()
	{
		if (NextGCDAction is { } gcd && gcd.Target.Target is { } gcdTarget && !gcdTarget.StandsInTable())
		{
			NextGCDAction = null;
		}

		if (NextAction is IBaseAction next && next.Target.Target is { } target && !target.StandsInTable())
		{
			NextAction = null;
		}
	}

	private static uint _placementOpen;
	private static ActionType _placementType;
	private static long _placementOpenedAt;
	private static ushort _placementSequence;
	private static bool _placementRecastActive;
	private static uint _placementCharges;

	/// <summary>
	/// Concept 03, "Zielkreis von Hand: RSR drückt nicht dazwischen" (A1203, A1204): whether RSR holds its press because
	/// the game shows the circle of a ground-targeted action placed by hand. Every action without a ground target that
	/// runs closes the circle (UseActionLocation clears AreaTargetingActionId), so a press now would take the placed
	/// action from the player. Only an action that saves a life goes past; in PvP also Purify under a control it lifts.
	/// Checked before every other lock in <see cref="CanDoAction"/>, so the PvP purify path does not skip it.
	/// </summary>
	private static unsafe bool HoldForManualPlacement(bool purifyNeeded)
	{
		if (!ManualPlacementOpen(ActionManager.Instance()))
		{
			return false;
		}

		var next = NextAction;
		return !CustomRotation.SavesALife(next)
			&& !(purifyNeeded && next is IBaseAction { ID: (uint)ActionID.PurifyPvP });
	}

	/// <summary>
	/// Whether a circle is open, with one trace line when it opens and one when it closes. On opening, a press RSR gave
	/// the game's queue is taken out of it: ActionManager.Update runs a queued action through UseAction as soon as its
	/// recast allows, without looking at the circle, and so closes it. RSR presses it again once the circle is gone.
	/// </summary>
	private static unsafe bool ManualPlacementOpen(ActionManager* am)
	{
		if (am == null)
		{
			return false;
		}

		// Only an entry the queue has held without a break since RSR's own press is RSR's.
		if (!am->ActionQueued || am->QueuedActionType != ActionType.Action || am->QueuedActionId != BaseAction.OwnQueuedPress)
		{
			BaseAction.OwnQueuedPress = 0;
		}

		var open = am->AreaTargetingActionId;
		if (open == _placementOpen)
		{
			return open != 0;
		}

		var now = Environment.TickCount64;
		if (_placementOpen != 0)
		{
			var outcome = PlacementOutcome(am);
			DefenseTrace.Line($"manual placement of #{_placementOpen} closed after {(now - _placementOpenedAt) * 0.001f:F2} s: "
				+ outcome);
			if (outcome == NoRequest && DataCenter.RemoveCommandAction(_placementOpen))
			{
				DefenseTrace.Line($"manual placement of #{_placementOpen} cancelled: RSR's command for it dropped");
			}
		}

		if (open != 0)
		{
			var removed = string.Empty;
			if (BaseAction.OwnQueuedPress != 0)
			{
				removed = $", removed RSR's queued #{BaseAction.OwnQueuedPress}";
				am->ActionQueued = false;
				BaseAction.OwnQueuedPress = 0;
			}

			DefenseTrace.Line($"manual placement of #{open} open: RSR holds its presses{removed}");
		}

		_placementOpen = open;
		_placementType = am->AreaTargetingActionType;
		_placementOpenedAt = now;
		_placementSequence = am->LastUsedActionSequence;
		_placementRecastActive = open != 0 && _placementType == ActionType.Action && am->IsRecastTimerActive(ActionType.Action, open);
		_placementCharges = open != 0 && _placementType == ActionType.Action ? am->GetCurrentCharges(open) : 0u;
		return open != 0;
	}

	private const string NoRequest = "no request";

	/// <summary>
	/// What closed the circle. UseActionLocation counts every request it sends in LastUsedActionSequence, the click on the
	/// circle included, and writes the cast fields of an action with a cast before the circle is cleared; an action without
	/// a cast shows in its recast or a spent charge. A request that is none of these is another action that closed it.
	/// </summary>
	private static unsafe string PlacementOutcome(ActionManager* am)
	{
		if (am->LastUsedActionSequence == _placementSequence)
		{
			return NoRequest;
		}

		if (_placementType != ActionType.Action)
		{
			return "other request";
		}

		// A cast left over from earlier carries no new request, so the request count decides first.
		if (am->CastActionId == _placementOpen && am->CastTimeTotal > 0f)
		{
			return "cast of it";
		}

		var used = (!_placementRecastActive && am->IsRecastTimerActive(ActionType.Action, _placementOpen))
			|| am->GetCurrentCharges(_placementOpen) < _placementCharges;
		return used ? "used" : "other request";
	}
}
