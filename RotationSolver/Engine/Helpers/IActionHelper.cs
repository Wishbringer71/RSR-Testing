namespace RotationSolver.Engine.Helpers;

/// <summary>
/// Helper about actions.
/// </summary>
public static class IActionHelper
{
	/// <summary>
	/// Whether the last action carried the player onto its target within the last GCD, read from that action's movement type.
	/// The client shows the own figure there about 0.7 s after the press, the next press comes from 0.6 s on: until then the
	/// target still reads as far away, and a ranged attack would go in place of the melee GCD. After a GCD the player stands
	/// there or the target is gone. A dash of a fixed distance ends anywhere, and Hell's Ingress grants the very Harpe that
	/// follows it (concept 03, "Nach einem Sprung zum Ziel kein Fernangriff", A1448).
	/// </summary>
	internal static bool LastActionMovedForward()
	{
		var last = DataCenter.LastAction;
		var actions = DataCenter.CurrentRotation?.AllBaseActions;
		if (last == 0 || actions == null || DataCenter.TimeSinceLastAction.TotalSeconds >= DataCenter.DefaultGCDTotal)
		{
			return false;
		}

		foreach (var action in actions)
		{
			if (action.Setting.SpecialType != SpecialActionType.FixedDistanceMoveForward
				&& ActionTargetInfo.IsForwardMovingSpecialType(action.Setting.SpecialType)
				&& ((ActionID)action.ID == last || (ActionID)action.AdjustedID == last))
			{
				return true;
			}
		}

		return false;
	}

	internal static ActionID[] HealingActions { get; } =
	[
        // AST
        ActionID.BeneficIiPvE,
		ActionID.BeneficPvE,
		ActionID.BeneficPvE_21608,
		ActionID.HeliosConjunctionPvE,
		ActionID.HeliosPvE,
		ActionID.AspectedHeliosPvE,
            
        // SGE
        ActionID.DiagnosisPvE,
		ActionID.DiagnosisPvE_26224,
		ActionID.PrognosisPvE,
		ActionID.PrognosisPvE_27043,
		ActionID.PneumaPvE,
            
        // WHM
        ActionID.CurePvE,
		ActionID.CureIiPvE,
		ActionID.CureIiPvE_21886,
		ActionID.MedicaPvE,
		ActionID.MedicaIiPvE,
		ActionID.MedicaIiPvE_21888,
		ActionID.MedicaIiiPvE,
		ActionID.CureIiiPvE,
            
        // SCH
        ActionID.AdloquiumPvE,
		ActionID.SuccorPvE,
		ActionID.ConcitationPvE,
		ActionID.PhysickPvE,
		ActionID.PhysickPvE_11192,
		ActionID.PhysickPvE_16230
	];

	internal static bool IsLastGCD(bool isAdjust, params ReadOnlySpan<IAction> actions)
	{
		return IsActionMatch(DataCenter.LastGCD, isAdjust, actions);
	}

	internal static bool IsLastGCD(params ReadOnlySpan<ActionID> ids)
	{
		return IsActionID(DataCenter.LastGCD, ids);
	}

	internal static bool IsLastAbility(bool isAdjust, params ReadOnlySpan<IAction> actions)
	{
		return IsActionMatch(DataCenter.LastAbility, isAdjust, actions);
	}

	internal static bool IsLastAbility(params ReadOnlySpan<ActionID> ids)
	{
		return IsActionID(DataCenter.LastAbility, ids);
	}

	internal static bool IsLastAction(bool isAdjust, params ReadOnlySpan<IAction> actions)
	{
		return IsActionMatch(DataCenter.LastAction, isAdjust, actions);
	}

	internal static bool IsLastAction(params ReadOnlySpan<ActionID> ids)
	{
		return IsActionID(DataCenter.LastAction, ids);
	}

	/// <summary>
	/// Determines if the last action was a GCD.
	/// </summary>
	/// <returns>True if the last action was a GCD, otherwise false.</returns>
	public static bool IsLastActionGCD()
	{
		return DataCenter.LastAction == DataCenter.LastGCD;
	}

	/// <summary>
	/// Determines if the last action was an ability, i.e. whether an oGCD has already been weaved
	/// since the last GCD. The counterpart to <see cref="IsLastActionGCD"/>; both read the
	/// bookkeeping in <see cref="DataCenter"/>, which assigns <c>LastAction</c> together with either
	/// <c>LastGCD</c> or <c>LastAbility</c> depending on what was used.
	/// </summary>
	/// <returns>True if the last action was an ability, otherwise false.</returns>
	public static bool IsLastActionAbility()
	{
		return DataCenter.LastAction == DataCenter.LastAbility;
	}

	/// <summary>
	/// Determines if the action is the same as any of the provided actions.
	/// </summary>
	/// <param name="action">The action to check.</param>
	/// <param name="isAdjust">Whether to use the adjusted ID.</param>
	/// <param name="actions">The actions to check against.</param>
	/// <returns>True if the action is the same as any of the provided actions, otherwise false.</returns>
	public static bool IsTheSameTo(this IAction action, bool isAdjust, params ReadOnlySpan<IAction> actions)
	{
		return action != null && IsActionMatch(isAdjust ? (ActionID)action.AdjustedID : (ActionID)action.ID, isAdjust, actions);
	}

	/// <summary>
	/// Determines if the action is the same as any of the provided action IDs.
	/// </summary>
	/// <param name="action">The action to check.</param>
	/// <param name="isAdjust">Whether to use the adjusted ID.</param>
	/// <param name="actions">The action IDs to check against.</param>
	/// <returns>True if the action is the same as any of the provided action IDs, otherwise false.</returns>
	public static bool IsTheSameTo(this IAction action, bool isAdjust, params ReadOnlySpan<ActionID> actions)
	{
		return action != null && IsActionID(isAdjust ? (ActionID)action.AdjustedID : (ActionID)action.ID, actions);
	}

	/// <summary>
	/// Searches the provided list of lists for an action ID.
	/// </summary>
	/// <param name="id">The action ID</param>
	/// <param name="isAdjust">Whether to use the AdjustedID parameter</param>
	/// <param name="lists">The list of lists of actions to search from.</param>
	/// <returns></returns>
	public static IAction? GetActionFromID(this ActionID id, bool isAdjust, params IAction[][] lists)
	{
		foreach (var list in lists)
		{
			foreach (var action in list)
			{
				if ((isAdjust && action.AdjustedID == (uint)id) ||
					(!isAdjust && action.ID == (uint)id))
				{
					return action;
				}
			}
		}

		return null;
	}

	private static bool IsActionID(ActionID id, ReadOnlySpan<ActionID> ids)
	{
		for (var i = 0; i < ids.Length; i++)
		{
			if (ids[i] == id)
			{
				return true;
			}
		}
		return false;
	}

	private static bool IsActionMatch(ActionID id, bool isAdjust, ReadOnlySpan<IAction> actions)
	{
		for (var i = 0; i < actions.Length; i++)
		{
			var action = actions[i];
			if (action == null)
			{
				continue;
			}

			var actionId = isAdjust ? (ActionID)action.AdjustedID : (ActionID)action.ID;
			if (actionId == id)
			{
				return true;
			}
		}
		return false;
	}

	internal static bool IsLastComboAction(bool isAdjust, params ReadOnlySpan<IAction> actions)
	{
		return IsActionMatch(DataCenter.LastComboAction, isAdjust, actions);
	}

	internal static bool IsLastComboAction(params ReadOnlySpan<ActionID> ids)
	{
		return IsActionID(DataCenter.LastComboAction, ids);
	}

	/// <summary>
	/// Determines if the last action was a combo action.
	/// </summary>
	/// <returns>True if the last action was a combo action, otherwise false.</returns>
	public static bool IsLastActionCombo()
	{
		return DataCenter.LastAction == DataCenter.LastComboAction;
	}

	/// <summary>
	///
	/// </summary>
	public static bool IsNoActionCombo()
	{
		return DataCenter.LastComboAction == ActionID.None;
	}
}