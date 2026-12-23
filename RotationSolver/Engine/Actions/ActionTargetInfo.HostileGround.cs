using ECommons.GameHelpers;

namespace RotationSolver.Engine.Actions;

public partial struct ActionTargetInfo
{
	/// <summary>
	/// Where a ground-targeted attack goes so that the game takes it and it still hits <paramref name="target"/>: on the
	/// enemy, or on the edge of its hitbox towards the player where its centre is out of reach or sight (concept 03, "Was
	/// das Spiel hier ablehnt", A1300).
	/// </summary>
	private readonly bool TryPlaceOnHostile(IBattleChara target, out Vector3 place)
	{
		place = target.Position;
		if (Player.Object is not { } player)
		{
			return false;
		}

		if (TryGetGroundPosition(target.Position, Range, player, out place) && HitsFrom(place, target))
		{
			return true;
		}

		var towardsPlayer = player.Position - target.Position;
		towardsPlayer.Y = 0;
		var distance = towardsPlayer.Length();
		return distance > target.HitboxRadius
			&& TryGetGroundPosition(target.Position + (towardsPlayer * (target.HitboxRadius / distance)), Range, player, out place)
			&& HitsFrom(place, target);
	}

	private readonly bool HitsFrom(Vector3 place, IBattleChara target)
	{
		return Vector3.Distance(place, target.Position) - target.HitboxRadius <= EffectRange;
	}
}
