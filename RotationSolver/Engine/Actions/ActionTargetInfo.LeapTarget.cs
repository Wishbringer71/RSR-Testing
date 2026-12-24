using ECommons.DalamudServices;
using ECommons.GameHelpers;

namespace RotationSolver.Engine.Actions;

public partial struct ActionTargetInfo
{
	/// <summary>
	/// The target of a move-forward command after the check of its landing point refused <paramref name="refused"/>, the
	/// farthest: the next one in the cone whose landing point passes (concept 03, "Bewegung zu einem Ort am Boden", A1447).
	/// Null for any other choice of target, and where the player selected or focused the refused one: the command names
	/// that target and no other.
	/// </summary>
	private readonly IBattleChara? NextSafeMoveTarget(List<IBattleChara> candidates, IBattleChara refused, TargetType type, TargetType targetOverride)
	{
		if ((targetOverride == default ? type : targetOverride) != TargetType.Move
			|| refused.GameObjectId == Svc.Targets.Target?.GameObjectId || refused.GameObjectId == Svc.Targets.FocusTarget?.GameObjectId)
		{
			return null;
		}

		List<IBattleChara> left = [.. candidates];
		while (left.Remove(refused))
		{
			if (FindTargetByType(left, type, HealRatio, action.Setting.SpecialType, targetOverride, action.Setting.IsFriendly) is not { } next)
			{
				return null;
			}

			if (MovementSafety(next.Position, next).Safe)
			{
				return next;
			}

			refused = next;
		}

		return null;
	}

	/// <summary>
	/// The spot of a move to a place on the ground: at the farthest party member or fighting enemy in the cone whose place
	/// passes the check of the landing point. An enemy not fighting yet counts only when the player selected it, or the move
	/// would pull it. Null without one; the move then goes as far as it reaches (concept 03, "Bewegung zu einem Ort am
	/// Boden", A1447).
	/// </summary>
	private readonly TargetResult? AreaMoveAtCandidate(float range, TargetType targetOverride)
	{
		List<IBattleChara> candidates = [];
		foreach (var candidate in DataCenter.AllTargets)
		{
			if (candidate.GameObjectId != Player.Object?.GameObjectId
				&& (candidate.GameObjectId == Svc.Targets.Target?.GameObjectId || !candidate.IsEnemy() || !DataCenter.NotFightingYet(candidate)))
			{
				candidates.Add(candidate);
			}
		}

		candidates = [.. TargetFilter.GetObjectInRadius(candidates, range)];
		while (FindTargetByType(candidates, TargetType.Move, HealRatio, action.Setting.SpecialType, targetOverride, true) is { } target)
		{
			if (!ShouldCheckMoveSafety() || MovementSafety(target.Position).Safe)
			{
				return new TargetResult(target, [], target.Position);
			}

			if (!candidates.Remove(target))
			{
				break;
			}
		}

		return null;
	}

	/// <summary>
	/// The candidates a leap onto the target picks from: those <see cref="CustomRotation.GapCloserAllowed"/> lets it reach,
	/// whenever at least one of them stands there; otherwise all of them. Concept 03, "Abstand für Sprungangriffe"
	/// (A961). The bound itself lifts for a move-forward command, the countdown and the player's own press of
	/// <paramref name="pressed"/>, and then nothing narrows. A list only when it narrows.
	/// </summary>
	/// <param name="candidates">The targets in range.</param>
	/// <param name="pressed">The leap asking, so the player's own press of it lifts the bound.</param>
	/// <returns>The candidates within the bound, or all of them.</returns>
	private static IEnumerable<IBattleChara> WithinGapCloserBound(IEnumerable<IBattleChara> candidates, ActionID pressed)
	{
		var all = 0;
		var within = 0;
		foreach (var candidate in candidates)
		{
			all++;
			if (CustomRotation.GapCloserAllowed(candidate, pressed: pressed))
			{
				within++;
			}
		}

		if (within == 0 || within == all)
		{
			return candidates;
		}

		var narrowed = new List<IBattleChara>(within);
		foreach (var candidate in candidates)
		{
			if (CustomRotation.GapCloserAllowed(candidate, pressed: pressed))
			{
				narrowed.Add(candidate);
			}
		}

		return narrowed;
	}
}
