namespace RotationSolver.Rotations.Limited.BlueMage;

public partial class BlueMageRotation
{
	/// <summary>
	/// Flying Sardine stops a cast the game marks interruptible, at once and with "Interrupt enemy casts" on; else Bad Breath
	/// or a stun of the set that can land in time (concept 08, "Der Blaumagier stoppt mit eigenen Zaubern", A1356). Sleep comes after.
	/// </summary>
	protected override bool StopEnemyCastByJob(IBattleChara enemy, float left, float lag, out IAction? act)
	{
		var id = enemy.GameObjectId;
		var needed = FlyingSardinePvE.Info.NeededStatusMargin + lag;
		if (Service.Config.InterruptibleMoreCheck && enemy.IsCastInterruptible && left > needed
			&& FlyingSardinePvE.CanUse(out act, skipTTKCheck: true, targetFilter: t => t.GameObjectId == id))
		{
			SleepInterruptWatch.JobStop(enemy, FlyingSardinePvE, left, needed);
			return true;
		}

		return BadBreathStopsCast(enemy, left, lag, out act) || StunStopsCast(enemy, left, lag, out act);
	}

	/// <summary>
	/// Bad Breath, whose text says it interrupts, on a cast the game marks interruptible, when it lands in time: where Flying
	/// Sardine is not in the set or cannot go (concept 01, "MP, Minderung und Unterbrechung", A1513).
	/// </summary>
	private protected bool BadBreathStopsCast(IBattleChara enemy, float left, float lag, out IAction? act)
	{
		act = null;
		var needed = SleepInterruptWatch.ControlTakesHoldIn(BadBreathPvE, lag);
		if (Player is not { } player || !Service.Config.InterruptibleMoreCheck || !enemy.IsCastInterruptible || left <= needed
			|| StatusHelper.PlayerHasStatus(true, StatusID.Swiftcast) || AreaReachesNewMob(player, BadBreathPvE.Info.EffectRange))
		{
			return false;
		}

		var id = enemy.GameObjectId;
		if (!BadBreathPvE.CanUse(out act, skipAoeCheck: true, skipTTKCheck: true, skipStatusProvideCheck: true,
			targetFilter: t => t.GameObjectId == id))
		{
			act = null;
			return false;
		}

		SleepInterruptWatch.JobStop(enemy, BadBreathPvE, left, needed);
		return true;
	}

	/// <summary>
	/// A stun of the set that ends the enemy's cast before it goes off: those that deal damage first, Sticky Tongue
	/// last, as it draws the enemy in. None on an enemy immune to stuns or a boss BossModReborn's module does not name
	/// for a stun, whatever "Don't use Stun actions on immune enemies" says - as a stop it would do nothing - and none
	/// under Swiftcast, which stays for a raise.
	/// </summary>
	private protected bool StunStopsCast(IBattleChara enemy, float left, float lag, out IAction? act)
	{
		act = null;
		if (Player is not { } player || !StunWatch.TakesStun(enemy)
			|| MaskedCarnivaleHelper.IsImmuneTo(enemy, CarnivaleControl.Stun) || StatusHelper.PlayerHasStatus(true, StatusID.Swiftcast))
		{
			return false;
		}

		var id = enemy.GameObjectId;
		foreach (var stun in (ReadOnlySpan<IBaseAction>)[TatamigaeshiPvE, PerpetualRayPvE, BombTossPvE, FazePvE, StickyTonguePvE])
		{
			var needed = SleepInterruptWatch.ControlTakesHoldIn(stun, lag);
			// A cone or a line starts at the player, a circle at the enemy.
			var center = stun.Info.CastType is CastType.Cone or CastType.StraightLine ? player : enemy;
			if (left <= needed || AreaReachesNewMob(center, stun.Info.EffectRange)
				|| !stun.CanUse(out act, skipAoeCheck: true, skipTTKCheck: true, targetFilter: t => t.GameObjectId == id))
			{
				continue;
			}

			SleepInterruptWatch.JobStop(enemy, stun, left, needed);
			return true;
		}

		act = null;
		return false;
	}
}
