namespace RotationSolver.Rotations;

public partial class CustomRotation
{
	// The enemy the melee stun aims at in this call, read by the static filter below so the call allocates nothing.
	private static ulong _stunAimId;
	private static readonly Func<IBattleChara, bool> IsStunAim = t => t.GameObjectId == _stunAimId;

	// A boss, an enemy worn out by stuns and a cast that ends before the stun holds are not stopped by Leg Sweep, in the
	// interrupt as in the stop below; its recast would be missing for the next caster (concept 08, "Entscheidung", A1667, A1686).
	static partial void ModifyLegSweepPvE(ref ActionSetting setting)
	{
		setting.CanTarget = static o => o is IBattleChara b && !b.IsBossFromIcon() && StunWatch.CanStillBeStunned(b)
			&& (!b.IsCasting || b.CanStillBeStopped(ActionID.LegSweepPvE));
	}

	/// <summary>
	/// Concept 08, "Entscheidung", Nahkämpfer (A996): the melee's Leg Sweep on a non-boss enemy's cast worth stopping
	/// (SleepInterruptWatch.IsCastWorthStopping) that the interrupt does not take - one the game does not mark
	/// interruptible, or any with "Interrupt enemy casts" off. What the interrupt takes stays with it, which presses Leg Sweep itself.
	/// Without this the rest landed where the tank's Low Blow or a healer's stun would have stopped it. Under the stop's
	/// setting, which names the job's stun; only with time to weave - the gate with which the Reaper and the Viper press
	/// Leg Sweep in the interrupt too.
	/// </summary>
	/// <param name="act">Leg Sweep, aimed at the caster.</param>
	/// <returns>True when Leg Sweep goes.</returns>
	private bool StopEnemyCastByStun(out IAction? act)
	{
		act = null;
		if (!Service.Config.SleepToStopAreaCasts || DataCenter.IsPvP || !DataCenter.InCombat || !EnoughWeaveTime
			|| !LegSweepPvE.EnoughLevel || StatusHelper.PlayerHasStatus(true, StatusID.Mudra))
		{
			return false;
		}

		// What has to be left of the cast is the time to the hit and from there until the stun holds (the stop of healers and
		// casters reckons the same).
		var needed = SleepInterruptWatch.ControlTakesHoldIn(LegSweepPvE, StopLag());
		// Review A1001: only a caster Leg Sweep reaches - a far one ending sooner hid the near one.
		var reach = LegSweepPvE.Info.Range;
		IBattleChara? aim = null;
		var aimLeft = float.MaxValue;
		foreach (var enemy in DataCenter.AllHostileTargets)
		{
			// What the interrupt takes - interruptible, with "Interrupt enemy casts" on - is left to it; it stops that
			// with Leg Sweep itself. Everything else worth stopping is this stun's (concept 08, "Entscheidung").
			if (enemy == null || !enemy.IsCasting || enemy.CanInterrupt() || enemy.IsBossFromIcon()
				|| enemy.DistanceToPlayer() > reach
				|| !StunWatch.CanStillBeStunned(enemy) || !SleepInterruptWatch.IsCastWorthStopping(enemy))
			{
				continue;
			}

			var left = enemy.TotalCastTime - enemy.CurrentCastTime;
			if (left > needed && left < aimLeft)
			{
				aim = enemy;
				aimLeft = left;
			}
		}

		if (aim == null)
		{
			return false;
		}

		_stunAimId = aim.GameObjectId;
		if (!LegSweepPvE.CanUse(out act, targetFilter: IsStunAim))
		{
			return false;
		}

		SleepInterruptWatch.JobStop(aim, LegSweepPvE, aimLeft, needed);
		return true;
	}
}
