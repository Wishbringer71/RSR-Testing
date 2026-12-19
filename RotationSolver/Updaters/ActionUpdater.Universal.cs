using FFXIVClientStructs.FFXIV.Client.Game;

namespace RotationSolver.Updaters;

internal static partial class ActionUpdater
{
	private static uint _placementOpen;
	private static long _placementOpenedAt;
	private static ushort _placementSequence;

	/// <summary>
	/// Whether the game shows the circle of a ground-targeted action pressed by hand (concept 03, "Zielkreis von Hand: RSR
	/// drückt nicht dazwischen"). Every action without a ground target that runs while the circle is open closes it
	/// (UseActionLocation clears AreaTargetingActionId), so a press here would take the placed action from the player.
	/// Writes one trace line when a circle opens and one when it closes, with what followed: UseActionLocation counts
	/// every request it sends in LastUsedActionSequence, the click on the circle included.
	/// </summary>
	private static unsafe bool ManualPlacementOpen(ActionManager* am)
	{
		var open = am == null ? 0u : am->AreaTargetingActionId;
		if (open == _placementOpen)
		{
			return open != 0;
		}

		var now = Environment.TickCount64;
		if (_placementOpen != 0)
		{
			DefenseTrace.Line($"manual placement of #{_placementOpen} closed after {(now - _placementOpenedAt) * 0.001f:F2} s: "
				+ PlacementOutcome(am, _placementOpen));
		}

		if (open != 0)
		{
			DefenseTrace.Line($"manual placement of #{open} open: RSR holds its presses");
		}

		_placementOpen = open;
		_placementOpenedAt = now;
		_placementSequence = am == null ? (ushort)0 : am->LastUsedActionSequence;
		return open != 0;
	}

	/// <summary>
	/// What closed the circle: the cast of the placed action, another request sent meanwhile (the placed action without a
	/// cast, or the emergency heal), or no request at all (cancelled).
	/// </summary>
	private static unsafe string PlacementOutcome(ActionManager* am, uint actionId)
	{
		if (am == null)
		{
			return "unknown";
		}

		if (am->LastUsedActionSequence == _placementSequence)
		{
			return "no request";
		}

		// A cast left over from earlier carries no new request, so the request count decides first.
		return am->CastActionId == actionId && am->CastTimeTotal > 0f ? "cast of it" : "request sent";
	}
}
