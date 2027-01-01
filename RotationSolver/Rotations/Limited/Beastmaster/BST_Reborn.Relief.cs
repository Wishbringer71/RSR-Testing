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

	// B6 (concept 01, A708): how long a familiar sent off took to be gone - the longest of this session -, when the one
	// out was sent off, and since when none has been out in this fight.
	private static float _leaveSeconds;
	private static DateTime _sentOffAt = DateTime.MinValue;
	private static DateTime _noneOutSince = DateTime.MinValue;
	private static bool _wasLeaving;
	private static string _reliefHold = string.Empty;
	private static DateTime _windowHoldSince = DateTime.MinValue;

	// A975 (concept 01, B6 "Wo der Ruf ausbleibt"): the last frame of a stretch without a familiar (BST_Reborn.Relief.cs).
	private static DateTime _reliefFrame = DateTime.MinValue;

	// B6: measures each retreat - from the sending action until no familiar is out - and the time without a familiar
	// until the next one is called; one trace line per relief.
	private void FollowRelief()
	{
		var now = DateTime.UtcNow;
		var leaving = ActiveBattlehorn != 0 && FamiliarLeaving;
		if (leaving && !_wasLeaving)
		{
			_sentOffAt = now;
		}

		_wasLeaving = leaving;
		if (ActiveBattlehorn == 0)
		{
			FollowStretchWithoutFamiliar(now);
			if (_sentOffAt != DateTime.MinValue)
			{
				var took = (float)(now - _sentOffAt).TotalSeconds;

				// A retreat seen within a few GCDs; beyond that the familiar fell or the fight ended meanwhile.
				if (took < DataCenter.DefaultGCDTotal + DataCenter.DefaultGCDTotal)
				{
					_leaveSeconds = Math.Max(_leaveSeconds, took);
				}

				_sentOffAt = DateTime.MinValue;
				StartStretchWithoutFamiliar(InCombat ? now : DateTime.MinValue);
				if (InCombat)
				{
					DefenseTrace.Line($"horn relief: the familiar was gone {took:F2} s after it was sent off (longest {_leaveSeconds:F2} s)");
				}
			}

			return;
		}

		NoteFamiliarOut();
		if (_noneOutSince != DateTime.MinValue)
		{
			if (InCombat)
			{
				DefenseTrace.Line($"horn relief: {(now - _noneOutSince).TotalSeconds:F1} s without a familiar until "
					+ $"{(HornOrder)ActiveBattlehorn} ({CurrentPet}) came{StretchDetail(now)}");
				TraceLongestStand(now);
			}

			_noneOutSince = DateTime.MinValue;
		}
	}

	// B6: whether the familiar that follows can be called as soon as the one out is gone - the retreat ends before the
	// call window of the next GCD closes that pushes no GCD back (the GCD's rest, a whole GCD, less the horn's cast time and the window kept free
	// ahead of the GCD), a cast could begin now, and the player is not walking off a hit by then (his measured lead, moved
	// ahead by the time the retreat takes). Asked for the cycle's retreats and the swap to a healing familiar ahead of the danger (A642), never in danger. The window
	// holds only while a GCD rolls - without one the horn is called whenever the familiar is gone - and for one GCD at
	// most: where the next GCD's first window does not fit either (a shorter GCD under haste), waiting gains nothing.
	private bool ReliefCanFollow()
	{
		var horn = FirstBattlehornPvE;
		var why = string.Empty;
		var now = DateTime.UtcNow;
		var missesWindow = _leaveSeconds > 0f && WeaponRemain > 0f
			&& _leaveSeconds > WeaponRemain + WeaponTotal - horn.Info.CastTime - ActionHelper.AbilityClipWindow;
		if (!missesWindow)
		{
			_windowHoldSince = DateTime.MinValue;
		}
		else if (_windowHoldSince == DateTime.MinValue)
		{
			_windowHoldSince = now;
		}

		if (!horn.Info.CastCouldStartNow)
		{
			why = "a horn's cast cannot begin now (you are moving, or your spot is in danger)";
		}
		else if (DataCenter.NoPoslock && MoveForecast.WalksWithin(_leaveSeconds, _leaveSeconds + horn.Info.CastTime))
		{
			why = "by your measured lead you step off the next hit when its successor could be called";
		}
		else if (missesWindow && (now - _windowHoldSince).TotalSeconds <= WeaponTotal)
		{
			why = $"it would be gone in {_leaveSeconds:F2} s, after the call window of the next GCD - after that GCD the "
				+ "next familiar comes as early and this one fights on until then";
		}

		// Only while a familiar is out: with none, nothing is sent off, and the line said "None (None)" (A800).
		if (why.Length > 0 && why != _reliefHold && ActiveBattlehorn != 0)
		{
			TraceHorn($"{(HornOrder)ActiveBattlehorn} ({CurrentPet}) is not sent off yet: {why}");
		}

		_reliefHold = why;
		return why.Length == 0;
	}
}
