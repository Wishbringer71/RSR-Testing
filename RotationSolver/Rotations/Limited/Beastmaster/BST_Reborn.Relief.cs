namespace RotationSolver.Rotations.Limited.Beastmaster;

/// <summary>
/// Concept 01, B6 "Wo der Ruf ausbleibt" (A975): the stretch without a familiar in combat, measured frame by frame, so its line
/// says where the call stops - no horn ready, a horn not chosen, the gate closed on it, or no call begun.
/// </summary>
public sealed partial class BST_Reborn
{
	// Seconds a horn with a familiar stood ready, seconds a horn was the next action, of those with the gate closed, and the
	// calls begun.
	private static float _reliefReady;
	private static float _reliefChosen;
	private static float _reliefGateClosed;
	private static int _reliefCasts;
	private static bool _reliefWasCasting;

	// A1257: the time the player has stood with a horn ready and no call begun, and the longest such time of the stretch: a
	// call waits for the next window between two GCDs at most, so a longer one means the choice refuses a cast that could go.
	private static float _reliefStood;
	private static float _reliefLongestStand;

	// A980: whether a familiar has been out since the player was last out of combat without one, and whether the stretch
	// began at the pull - then its line says so, and the count of reliefs (B6) leaves it out.
	private static bool _reliefFamiliarInFight;
	private static bool _reliefFromPull;

	// A975: a stretch without a familiar starts afresh - also where the familiar fell instead of being sent off.
	private static void StartStretchWithoutFamiliar(DateTime since)
	{
		_noneOutSince = since;
		_reliefReady = _reliefChosen = _reliefGateClosed = _reliefStood = _reliefLongestStand = 0f;
		_reliefCasts = 0;
		_reliefWasCasting = false;
		_reliefFrame = since;
		_reliefFromPull = since != DateTime.MinValue && !_reliefFamiliarInFight;
	}

	// A980: a familiar is out, before or in the fight.
	private static void NoteFamiliarOut()
	{
		_reliefFamiliarInFight = true;
	}

	// A975: one frame of a stretch without a familiar in combat; it ends without one - the fight over, the player fallen, or
	// RSR not run for more than a GCD - with its line, where a familiar coming would have written it.
	private void FollowStretchWithoutFamiliar(DateTime now)
	{
		var gap = _reliefFrame != DateTime.MinValue && (now - _reliefFrame).TotalSeconds > DataCenter.DefaultGCDTotal;
		if (_noneOutSince != DateTime.MinValue && (!InCombat || Player is not { IsDead: false } || gap))
		{
			var end = gap ? _reliefFrame : now;
			if ((end - _noneOutSince).TotalSeconds > DataCenter.DefaultGCDTotal)
			{
				DefenseTrace.Line($"horn relief: {(end - _noneOutSince).TotalSeconds:F1} s without a familiar, none came - "
					+ (gap ? "RSR did not run on" : !InCombat ? "the fight ended" : "you fell") + StretchDetail(end));
			}

			TraceLongestStand(end);
			_noneOutSince = DateTime.MinValue;
		}

		if (!InCombat)
		{
			_reliefFamiliarInFight = false;
		}

		if (!InCombat || Player is not { IsDead: false } player)
		{
			return;
		}

		if (_noneOutSince == DateTime.MinValue)
		{
			StartStretchWithoutFamiliar(now);
			return;
		}

		var delta = (float)(now - _reliefFrame).TotalSeconds;
		_reliefFrame = now;
		var ready = AnyHornReadyWithFamiliar();
		if (ready)
		{
			_reliefReady += delta;
		}

		_reliefStood = ready && !DataCenter.IsMoving && !player.IsCasting ? _reliefStood + delta : 0f;
		_reliefLongestStand = Math.Max(_reliefLongestStand, _reliefStood);

		if (Updaters.ActionUpdater.NextAction is IBaseAction next && IsBattlehorn(next.ID))
		{
			_reliefChosen += delta;
			if (Updaters.ActionUpdater.GateClosedByCastOrLock())
			{
				_reliefGateClosed += delta;
			}
		}

		var casting = player.IsCasting && IsBattlehorn(player.CastActionId);
		if (casting && !_reliefWasCasting)
		{
			_reliefCasts++;
		}

		_reliefWasCasting = casting;
	}

	// A975: what the stretch measured, for a stretch longer than a GCD; A980: whether it began at the pull, for any.
	private static string StretchDetail(DateTime end)
	{
		var pull = _reliefFromPull ? ", from the pull" : string.Empty;
		return pull + ((end - _noneOutSince).TotalSeconds > DataCenter.DefaultGCDTotal
			? $" | a horn ready {_reliefReady:F1} s, chosen {_reliefChosen:F1} s, of that with the gate closed {_reliefGateClosed:F1} s;"
				+ $" calls begun {_reliefCasts}"
			: string.Empty);
	}

	// A1257: beside the line of a stretch longer than a GCD, how long the player stood in one piece with a horn ready.
	private static void TraceLongestStand(DateTime end)
	{
		if ((end - _noneOutSince).TotalSeconds > DataCenter.DefaultGCDTotal)
		{
			DefenseTrace.Line($"horn stretch: with a horn ready {_reliefReady:F1} s, the longest stand without a call {_reliefLongestStand:F1} s");
		}
	}

	/// <summary>True when any of the three battlehorns is ready and has a familiar assigned.</summary>
	private static bool AnyHornReadyWithFamiliar()
	{
		foreach (var horn in ThreeHorns)
		{
			if (HornReady(horn) && PetOnHorn(horn) != BeastmasterPet.None)
			{
				return true;
			}
		}

		return false;
	}

	private bool IsBattlehorn(uint id)
	{
		return id == FirstBattlehornPvE.ID || id == SecondBattlehornPvE.ID || id == ThirdBattlehornPvE.ID;
	}
}
