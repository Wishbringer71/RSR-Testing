namespace RotationSolver.Rotations;

public partial class CustomRotation
{
	// The enemy the melee stun aims at in this call, read by the static filter below so the call allocates nothing.
	private static ulong _stunAimId;
	private static readonly Func<IBattleChara, bool> IsStunAim = t => t.GameObjectId == _stunAimId;

	/// <summary>
	/// Concept 08, "Entscheidung", Nahkämpfer (A996): the melee's Leg Sweep on a non-boss enemy's cast worth stopping that
	/// the game does not mark interruptible - an area on the party, or a cast seen to lay a harmful status on a member or
	/// to strengthen or heal an enemy (SleepInterruptWatch.IsCastWorthStopping). The interruptible cast stays with the
	/// interrupt and its setting; before A996 Leg Sweep went only there, and the rest landed where the tank's Low Blow
	/// would have stopped it. Under the stop's setting, which names the job's stun; only with time to weave - the gate
	/// with which the Reaper and the Viper press Leg Sweep in the interrupt too.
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

		// A stun takes effect when it lands: what has to be left of the cast is the time to its effect and what sleeps that
		// came too late have taught (the stop of healers and casters reckons the same, StopLag).
		var needed = StopLag() + SleepInterruptWatch.LandingMargin;
		// Review A1001: only a caster Leg Sweep reaches - a far one ending sooner hid the near one.
		var reach = LegSweepPvE.Info.Range;
		IBattleChara? aim = null;
		var aimLeft = float.MaxValue;
		foreach (var enemy in DataCenter.AllHostileTargets)
		{
			if (enemy == null || !enemy.IsCasting || enemy.IsCastInterruptible || enemy.IsBossFromIcon()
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
