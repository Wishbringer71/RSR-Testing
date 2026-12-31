using ECommons.ExcelServices;
using ECommons.Logging;
namespace RotationSolver.Rotations;

public partial class CustomRotation
{
	/// <summary>
	/// Whether a sleep that is only a try - on a lock taken over from an earlier game version (concept 13, rule 6) or on a
	/// cast no sleep is proven to stop (concept 08, A1666) - may take this GCD: for a healer no heal
	/// spell is due and nobody stands in the critical class; for every other job no heal of its own would go now, as a job
	/// without one gives nothing up (A1672). The sleep comes before the heals in the GCD path, and a try on a kind that most
	/// likely still resists must not cost a heal.
	/// </summary>
	/// <param name="busy">What the GCD is needed for, when it is.</param>
	/// <returns>True when the try may go.</returns>
	private bool SleepTryAllowed(out string busy)
	{
		if (DataCenter.Role != JobRole.Healer)
		{
			busy = OwnHealGcdGoes() ? "a heal spell of your own goes now" : string.Empty;
			return busy.Length == 0;
		}

		if ((DataCenter.MergedStatus & (AutoStatus.HealSingleSpell | AutoStatus.HealAreaSpell)) != 0)
		{
			busy = "a heal spell is due";
			return false;
		}

		if (Player is { IsDead: false } self && self.IsInCriticalClass())
		{
			busy = "you are in the critical class";
			return false;
		}

		if (DataCenter.AnyMemberCritical())
		{
			busy = "a party member is in the critical class";
			return false;
		}

		busy = string.Empty;
		return true;
	}

	/// <summary>
	/// Whether the heal path of this GCD would cast a heal, asked of the rotation and the duty's phantom job under the same
	/// conditions as the path itself.
	/// </summary>
	private bool OwnHealGcdGoes()
	{
		var ordered = DataCenter.CommandStatus;
		var area = DataCenter.MergedStatus.HasFlag(AutoStatus.HealAreaSpell);
		var single = DataCenter.MergedStatus.HasFlag(AutoStatus.HealSingleSpell);
		if (!area && !single)
		{
			return false;
		}

		var orderedArea = ordered.HasFlag(AutoStatus.HealAreaSpell);
		var orderedSingle = ordered.HasFlag(AutoStatus.HealSingleSpell);
		IBaseAction.AutoHealCheck = !orderedArea && !orderedSingle;
		try
		{
			if ((area && ActiveDutyRotation?.HealAreaGCD(out _) == true) || (single && ActiveDutyRotation?.HealSingleGCD(out _) == true))
			{
				return true;
			}

			return CanCastHeals && (orderedArea || orderedSingle || !RunningSwiftHeldForRaise(false))
				&& ((area && (orderedArea || CanHealAreaSpell) && HealAreaGCD(out _))
					|| (single && (orderedSingle || CanHealSingleSpell) && HealSingleGCD(out _)));
		}
		finally
		{
			IBaseAction.AutoHealCheck = false;
		}
	}
}
