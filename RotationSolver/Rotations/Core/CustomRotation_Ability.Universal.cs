using ECommons.DalamudServices;
using ECommons.ExcelServices;

namespace RotationSolver.Rotations;

public partial class CustomRotation
{
	/// <summary>
	/// An ability that keeps an area the player has placed - one that bursts on every enemy in reach later - from reaching
	/// an enemy not fighting yet, ahead of the emergency abilities: a pack pulled onto the party costs more than any of
	/// them gains (concept 03, "Flächen, die Gegner treffen, und Gegner, die noch nicht kämpfen", A1055). Only the Astrologian places such an
	/// area; for every other job there is none.
	/// </summary>
	private protected virtual bool KeepPlacedAreaOffIdleEnemies(out IAction? act)
	{
		act = null;
		return false;
	}

	/// <summary>
	/// Asks the automatic area heal abilities, the duty's before the job's, with the heal target order and the need
	/// filter. The caller sets the heal path's target override; when it returns true the need filter (AutoHealCheck)
	/// stays on, and the caller has to clear it.
	/// </summary>
	private bool AutoHealAreaAbility(IAction nextGCD, out IAction? act)
	{
		act = null;
		if (!DataCenter.AutoStatus.HasFlag(AutoStatus.HealAreaAbility) || !(CanHealAreaAbility || DataCenter.IsInOccultCrescentOp))
		{
			return false;
		}

		IBaseAction.AutoHealCheck = true;
		if (ActiveDutyRotation?.HealAreaAbility(nextGCD, out act) == true)
		{
			return true;
		}
		if (CanCastHeals && HealAreaAbility(nextGCD, out act))
		{
			return true;
		}
		IBaseAction.AutoHealCheck = false;
		return false;
	}

	/// <summary>
	/// Asks the automatic single heal abilities, the duty's before the job's, with the heal target order and the need
	/// filter. The caller sets the heal path's target override; when it returns true the need filter (AutoHealCheck)
	/// stays on, and the caller has to clear it.
	/// </summary>
	private bool AutoHealSingleAbility(IAction nextGCD, out IAction? act)
	{
		act = null;
		if (!DataCenter.AutoStatus.HasFlag(AutoStatus.HealSingleAbility) || !(CanHealSingleAbility || DataCenter.IsInOccultCrescentOp))
		{
			return false;
		}

		IBaseAction.AutoHealCheck = true;
		if (ActiveDutyRotation?.HealSingleAbility(nextGCD, out act) == true)
		{
			return true;
		}
		if (CanCastHeals && HealSingleAbility(nextGCD, out act))
		{
			return true;
		}
		IBaseAction.AutoHealCheck = false;
		return false;
	}
}
