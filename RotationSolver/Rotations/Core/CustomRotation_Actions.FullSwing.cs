using System.Text.RegularExpressions;

namespace RotationSolver.Rotations;

public partial class CustomRotation
{
	private static readonly Regex KnockbackYalms = new(@"(?<value>\d+)-yalm knockback", RegexOptions.Compiled);

	// How far healers, casters and physical ranged jobs hit in PvP.
	private const float RangedReach = 25f;

	/// <summary>
	/// Whether Full Swing helps against <paramref name="enemy"/> (concept 25, "PvP: Wechselwirkungen und Synergien", A1346):
	/// its knockback takes the enemy out of every melee's reach, the tank's own included, and one blow lost to that weighs
	/// as much as its damage. It goes when the hit kills, when it takes an enemy off a player in the critical class, when it
	/// strips Guard and a ranged member still reaches the enemy afterwards, or when a status keeps the enemy in place. The
	/// player's own press goes on anyone.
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

		if (enemy.HasStatus(false, StatusHelper.PvPGuardStatuses))
		{
			return RangedMemberReachesAfterKnockback(enemy, fullSwing);
		}

		return enemy.IsCrowdControlImmune()
			|| (ActionTooltip.TryStatedPotency(fullSwing, out var potency) && !enemy.OutlivesHit(0f)
				&& PvPDamageTaken.DamageToKill(enemy) <= potency * PvPDamageTaken.DamagePerPotency);
	}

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

	private static bool RangedMemberReachesAfterKnockback(IBattleChara enemy, uint action)
	{
		if (Player is not { } player || !ActionTooltip.TryStated(action, KnockbackYalms, out var yalms))
		{
			return false;
		}

		var away = enemy.Position - player.Position;
		away.Y = 0f;
		if (away.LengthSquared() <= 0f)
		{
			return false;
		}

		var landing = enemy.Position + (Vector3.Normalize(away) * yalms);
		foreach (var member in DataCenter.PartyMembers)
		{
			if (!member.IsDead && member.GameObjectId != player.GameObjectId
				&& (member.IsJobCategory(JobRole.Healer) || member.IsJobCategory(JobRole.RangedMagical)
					|| member.IsJobCategory(JobRole.RangedPhysical))
				&& Vector3.Distance(member.Position, landing) <= RangedReach)
			{
				return true;
			}
		}

		return false;
	}
}
