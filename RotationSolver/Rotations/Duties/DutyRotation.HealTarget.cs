namespace RotationSolver.Rotations.Duties;

public partial class DutyRotation
{
	/// <summary>
	/// Whether Recuperation cleanses this member: it takes a status only when it runs out itself, so one of his has to last
	/// longer than it, and a job with a cleanse of its own takes the status with its next one before that (concept 07, "Wer
	/// reinigt", A1694). An effect text without a duration answers no.
	/// </summary>
	private static bool RecuperationCleanses(IBattleChara member)
	{
		if (DataCenter.JobCleanses || !TryRecuperationSeconds(out var seconds))
		{
			return false;
		}

		foreach (ref readonly var status in member.GetStatuses())
		{
			if (StatusHelper.CanDispel(in status, seconds))
			{
				return true;
			}
		}

		return false;
	}

	/// <summary>
	/// Reads how long Recuperation runs before it cleanses, from its effect text; false where the text names no duration.
	/// </summary>
	internal static bool TryRecuperationSeconds(out float seconds)
		=> ActionTooltip.TryStatedDuration((uint)ActionID.RecuperationPvE, out seconds);
}
