namespace RotationSolver.Rotations.Melee.Monk;

// The replies, Rising Phoenix and Thunderclap in PvP (concept 25, "PvP: Jobs", A1504).
public partial class MonkRotation
{
	/// <summary>
	/// Rising Phoenix raises the next weaponskill by half: its last charge waits for Phantom Rush, the hardest one.
	/// </summary>
	private protected bool RisingPhoenixPays(IAction nextGCD, out IAction? act)
	{
		act = null;
		return NumberOfHostilesInRangeOf(EffectRangeOf((uint)ActionID.RisingPhoenixPvP)) > 0
			&& (RisingPhoenixPvP.CanUse(out act)
				|| (nextGCD.IsTheSameTo(false, ActionID.PhantomRushPvP) && RisingPhoenixPvP.CanUse(out act, usedUp: true)));
	}

	/// <summary>
	/// The target Wind's Reply knocked back carries Pressure Point for 4 s, and only Fire's Reply still reaches it.
	/// </summary>
	private protected bool FiresReplyOnPressurePoint(out IAction? act)
	{
		return FiresReplyPvP.CanUse(out act, usedUp: true, skipAoeCheck: true,
			targetFilter: static t => t.HasStatus(true, StatusID.PressurePoint));
	}

	/// <summary>
	/// Fire's Reply keeps its last charge for the Pressure Point of the next Wind's Reply, unless it is back before that.
	/// </summary>
	private protected bool FiresReplyPays(out IAction? act)
	{
		return FiresReplyPvP.CanUse(out act, skipAoeCheck: true)
			|| ((!WindsReplyPvP.IsEnabled || (WindsReplyPvP.Cooldown.IsCoolingDown
					&& WindsReplyPvP.Cooldown.RecastTimeRemain > FiresReplyPvP.Cooldown.RecastTimeOneChargeRaw))
				&& FiresReplyPvP.CanUse(out act, usedUp: true, skipAoeCheck: true));
	}

	/// <summary>
	/// Wind's Reply goes with a charge of Fire's Reply behind it, on a target a knockback moves - without one there is no
	/// Pressure Point -, or when it defeats its target.
	/// </summary>
	private protected bool WindsReplyPays(out IAction? act)
	{
		return WindsReplyPvP.CanUse(out act) && WindsReplyPvP.Target.Target is { } target
			&& (((FiresReplyPvP.Cooldown.HasOneCharge || !FiresReplyPvP.IsEnabled) && !target.IsCrowdControlImmune())
				|| PvPDamageTaken.Kills((uint)ActionID.WindsReplyPvP, target));
	}

	/// <summary>
	/// Thunderclap puts a barrier on the player who rushes to an enemy, or on the member he rushes to: it goes for whoever
	/// is attacked, within the distance the player allows for leaps. The last charge stays for his own movement command
	/// until he stands in the critical class.
	/// </summary>
	private protected bool ThunderclapShields(out IAction? act)
	{
		act = null;
		if (Player is not { } player)
		{
			return false;
		}

		return player.EnemiesOn() > 0
			? !StatusHelper.PlayerHasStatus(false, StatusID.Thunderclap_3173)
				&& ThunderclapPvP.CanUse(out act, usedUp: player.IsInCriticalClass(),
					targetFilter: static t => t.IsEnemy() && GapCloserAllowed(t))
			: ThunderclapPvP.CanUse(out act, targetFilter: static t => t.IsParty() && t.EnemiesOn() > 0
				&& !t.HasStatus(false, StatusID.Thunderclap_3173) && GapCloserAllowed(t));
	}
}
