using RotationSolver.Engine.State;

namespace RotationSolver.Engine.Helpers;

/// <summary>What healing reads of the damage the game has reported and not yet taken (concept 07, "Der gemeldete Treffer").</summary>
public static partial class ObjectHelper
{
	/// <summary>
	/// The damage reported on this member and not yet taken from the health, for healing: zero with "Heal ahead of incoming
	/// damage" off, whose text promises the HP shown now.
	/// </summary>
	internal static uint ReportedLoss(this IBattleChara member)
	{
		return Service.Config.HealAheadOfDamage ? ReportedDamage.PendingOn(member.GameObjectId) : 0;
	}

	/// <summary>
	/// Whether the damage reported on this member reaches the health. A heal without a cast can still land first; one with a
	/// cast lands on a corpse. Never under an invulnerability, Walking Dead and Living Dead included: what counts is whether
	/// this hit kills, not whether the protection outlasts the next heal (A1776).
	/// </summary>
	internal static bool FallsToReportedHit(this IBattleChara member)
	{
		var loss = member.ReportedLoss();
		return loss > 0 && loss >= member.CurrentHp && !member.InvulnerableThrough(0f);
	}

	/// <summary>
	/// Whether the damage reported on this member reaches the maximum HP: no heal keeps him (177 of 179 died), so none is
	/// spent on him. Not under an invulnerability, as <see cref="FallsToReportedHit"/>.
	/// </summary>
	internal static bool IsLostToReportedHit(this IBattleChara member)
	{
		var loss = member.ReportedLoss();
		return loss > 0 && loss >= member.MaxHp && !member.InvulnerableThrough(0f);
	}

	/// <summary>
	/// This member's health as a share of the maximum once the reported damage is taken off <paramref name="hp"/>, the health
	/// with the heals on their way. Zero reads as dead everywhere, so it is kept for the member no heal can keep.
	/// </summary>
	internal static float RatioAfterReportedDamage(this IBattleChara member, uint hp)
	{
		var ratio = Math.Min(1f, hp / (float)member.MaxHp);
		var loss = member.ReportedLoss();
		if (loss == 0 || hp == 0)
		{
			return ratio;
		}

		return member.IsLostToReportedHit() ? 0f : Math.Max(1f, Math.Min(hp, member.MaxHp) - (float)loss) / member.MaxHp;
	}

	/// <summary>
	/// How long a member the forecast reads at no points has left, to order several of them (concept 08, "Der Verbraucher:
	/// vorausberechnete Gesundheit statt zweiter Mechanismus", A1277): none under a reported hit, else the corrected time to
	/// death; late where he falls before a heal of this kind can even begin.
	/// </summary>
	internal static (bool Late, float Time) LastMoments(this IBattleChara member, bool instant)
	{
		if (member.FallsToReportedHit())
		{
			return (false, 0f);
		}

		var ttk = member.GetCorrectedTTK();
		return float.IsNaN(ttk) ? (false, float.MaxValue)
			: (ttk < (instant ? GetInstantHealLeadTime() : DataCenter.DefaultGCDRemain), ttk);
	}

	/// <summary>
	/// <see cref="GetEffectiveHp"/> after the reported damage. The report has the barrier taken off already, so nothing of the
	/// barrier is left to count behind a hit that got through it.
	/// </summary>
	private static uint GetEffectiveHpAfterReport(this IBattleChara member)
	{
		var loss = member.ReportedLoss();
		return loss == 0 ? member.GetEffectiveHp()
			: loss >= member.CurrentHp ? 0
			: member.CurrentHp - loss;
	}
}
