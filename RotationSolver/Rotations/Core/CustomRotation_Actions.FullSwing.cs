namespace RotationSolver.Rotations;

public partial class CustomRotation
{
	/// <summary>
	/// Whether Full Swing helps against <paramref name="enemy"/> (concept 25, "PvP: Wechselwirkungen und Synergien", A1346):
	/// its knockback takes the enemy out of every melee's reach, the tank's own included, and one blow lost to that weighs
	/// as much as its damage. It goes when the hit kills, when it takes an enemy off a player in the critical class, or
	/// when a status keeps the enemy in place - Guard among them, which it strips (A1493). The player's own press goes on
	/// anyone.
	/// </summary>
	private static bool FullSwingHelps(IBattleChara enemy)
	{
		const uint fullSwing = (uint)ActionID.FullSwingPvP;
		if (DataCenter.CommandNextAction?.ID == fullSwing)
		{
			return true;
		}

		if (AttacksSomeoneCritical(enemy))
		{
			return true;
		}

		return enemy.HasStatus(false, StatusHelper.PvPGuardStatuses) || enemy.IsCrowdControlImmune()
			|| (ActionTooltip.TryStatedPotency(fullSwing, out var potency) && !enemy.OutlivesHit(0f)
				&& PvPDamageTaken.DamageToKill(enemy) <= potency * PvPDamageTaken.DamagePerPotency);
	}

	/// <summary>
	/// Returns whether this enemy targets the player or a living party member who is in the critical health class.
	/// False when it targets anyone else or nobody.
	/// </summary>
	private static bool AttacksSomeoneCritical(IBattleChara enemy)
	{
		var target = enemy.TargetObjectId;
		if (Player is { } player && target == player.GameObjectId)
		{
			return player.IsInCriticalClass();
		}

		foreach (var member in DataCenter.PartyMembers)
		{
			if (member.GameObjectId == target)
			{
				return !member.IsDead && member.IsInCriticalClass();
			}
		}

		return false;
	}
}
