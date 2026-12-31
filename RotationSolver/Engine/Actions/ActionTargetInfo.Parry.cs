using ECommons.ExcelServices;

namespace RotationSolver.Engine.Actions;

public partial struct ActionTargetInfo
{
	/// <summary>
	/// Concept 03, "Gegner, die deine Seite pariert" (A1422): takes the enemies whose Directional Parry nullifies this attack
	/// out of its candidates while another enemy stands in reach of it or of the job's ranged attack. With no other, only
	/// what costs nothing goes on: a GCD without a recast or a gauge cost, which at least carries the combo. In manual mode
	/// the target is the player's choice, so no other enemy counts. The Beastmaster's commands are carried out by the
	/// familiar, which is not parried, so none of his actions is held.
	/// </summary>
	private readonly void LeaveParrying(List<IBattleChara> targets)
	{
		if (!ParryWatch.Any || targets.Count == 0 || action.Setting.IsFriendly || !ActionTooltip.StatesDamage(action.ID))
		{
			return;
		}

		if (!OtherEnemyInReach() && (CostsNothing || DataCenter.Job == Job.BST))
		{
			return;
		}

		for (var i = targets.Count - 1; i >= 0; i--)
		{
			if (ParryWatch.Parries(targets[i]))
			{
				targets.RemoveAt(i);
			}
		}
	}

	private readonly bool CostsNothing => action.Info.IsGeneralGCD && action.Action.PrimaryCostType is 0 or MpCost;

	// ActionCostType of the action sheet: 3 is MP; every other kind but 0 is a job gauge or a status used up.
	private const byte MpCost = 3;

	/// <summary>
	/// True when an enemy that does not parry stands within the largest of the action's range, its effect range and the
	/// job's ranged attack. Always false in manual mode, where the target is the player's choice.
	/// </summary>
	private readonly bool OtherEnemyInReach()
	{
		if (DataCenter.IsManual)
		{
			return false;
		}

		foreach (var enemy in TargetHelper.GetTargetsByRange(Math.Max(Math.Max(Range, EffectRange), ParryWatch.RangedAttackReach), false))
		{
			if (!ParryWatch.Parries(enemy))
			{
				return true;
			}
		}

		return false;
	}
}
