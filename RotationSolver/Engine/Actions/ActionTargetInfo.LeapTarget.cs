using ECommons.DalamudServices;
using ECommons.GameHelpers;

namespace RotationSolver.Engine.Actions;

public partial struct ActionTargetInfo
{
	private static bool AsksForMove(TargetType type, TargetType targetOverride)
		=> (targetOverride == default ? type : targetOverride) == TargetType.Move;

	/// <summary>
	/// A leap to friend or foe (Icarus, Thunderclap, Slither) carries one side in its setting, and only that side is listed
	/// as its candidates: this adds the other. The figure the player points at always; every other one for a move-forward
	/// command, which looks ahead of the player, and for a rule that names its targets itself (concept 03, "Bewegung zu
	/// einem Ort am Boden", A1503).
	/// </summary>
	private readonly void AddOtherSide(List<IBattleChara> validTargets, bool skipStatusProvideCheck, bool skipTargetStatusNeedCheck,
		TargetType type, TargetType targetOverride, Func<IBattleChara, bool>? targetFilter)
	{
		if (action.Setting.SpecialType != SpecialActionType.HostileFriendlyMovingForward)
		{
			return;
		}

		var membersAdded = !action.Setting.IsFriendly;
		var open = targetFilter != null || AsksForMove(type, targetOverride);
		var self = Player.Object?.GameObjectId;
		var selected = Svc.Targets.Target?.GameObjectId;
		var focused = membersAdded ? Svc.Targets.FocusTarget?.GameObjectId : null;
		foreach (var target in TargetHelper.GetTargetsByRange(Range, membersAdded))
		{
			var id = target.GameObjectId;
			if (id == self || (id != selected && id != focused && (!open || (DataCenter.IsManual && !membersAdded))))
			{
				continue;
			}

			if (IsInPvPPlayerRange(target) && CheckStatus(target, skipStatusProvideCheck, skipTargetStatusNeedCheck)
				&& CheckResistance(target, Range) && (membersAdded || TargetOnScreen(target)) && CanUseTo(target)
				&& action.Setting.CanTarget(target) && (targetFilter?.Invoke(target) ?? true))
			{
				validTargets.Add(target);
			}
		}
	}

	/// <summary>
	/// The candidates of a leap on a move-forward command: an enemy not fighting yet that the player did not select is left
	/// out, or the leap would pull it. <paramref name="named"/> is the selected enemy, wherever the player looks; null where
	/// the cone chooses. For any other choice of target the list as it came.
	/// </summary>
	private readonly IEnumerable<IBattleChara> ForMoveCommand(IEnumerable<IBattleChara> candidates, TargetType type,
		TargetType targetOverride, out IBattleChara? named)
	{
		named = null;
		var special = action.Setting.SpecialType;
		if (!AsksForMove(type, targetOverride) || !IsMovingSpecialType(special))
		{
			return candidates;
		}

		var atEnemy = special is SpecialActionType.HostileMovingAttack or SpecialActionType.HostileMovingForward
			or SpecialActionType.HostileAttackBackstep;
		var selected = Svc.Targets.Target?.GameObjectId;
		List<IBattleChara> kept = [];
		foreach (var candidate in candidates)
		{
			if (candidate.GameObjectId == selected)
			{
				named = atEnemy ? candidate : null;
			}
			else if (candidate.IsEnemy() && DataCenter.NotFightingYet(candidate))
			{
				continue;
			}

			kept.Add(candidate);
		}

		return kept;
	}

	/// <summary>
	/// The target of a move-forward command after the check of its landing point refused <paramref name="refused"/>, the
	/// farthest: the next one in the cone whose landing point passes (concept 03, "Bewegung zu einem Ort am Boden", A1447).
	/// Null for any other choice of target, and where the player selected or focused the refused one: the command names
	/// that target and no other.
	/// </summary>
	private readonly IBattleChara? NextSafeMoveTarget(List<IBattleChara> candidates, IBattleChara refused, TargetType type, TargetType targetOverride)
	{
		if (!AsksForMove(type, targetOverride)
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
	/// Returns the spot of a move to a place on the ground: at the farthest figure in the cone, any but the player and
	/// enemies not fighting yet that he did not select, whose place passes the landing check where that check is on.
	/// Null without one; the move then goes as far as it reaches.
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

	/// <summary>
	/// Whether this action is a press RSR has taken over and still holds, and "Check intercepted movement actions with
	/// BossModReborn" asks for its landing point whatever the setting for RSR's own moves says (concept 03, "Was mit einem
	/// abgefangenen Tastendruck geschieht", A1694).
	/// </summary>
	private readonly bool IsCheckedPress => Service.Config.BmrSafetyCheckIntercept
		&& DataCenter.CurrentInterceptedAction?.ID == action.ID && DataCenter.CommandNextAction?.ID == action.ID;
}
