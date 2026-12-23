namespace RotationSolver.Rotations.Healer.Scholar;

public sealed partial class SCH_Reborn : ScholarRotation
{
	// Excogitation, after its CanUse chose the target, as a heal: with "Excogitation as a heal only as the last resort" only
	// for what the smaller heals in the time left do not answer, and Lustrate in its place where its measured heal covers
	// that (concept 07, "Die günstigere Sofortheilung je Heiler", A1045) - unless Recitation makes Excogitation the cheaper
	// one (A1329). True with act set to the action that goes.
	private bool ExcogitationAsLastResort(out IAction? act)
	{
		act = ExcogitationPvE;
		if (!ExcogitationNeedsThreat)
		{
			return true;
		}

		switch (ChooseLastResort(ExcogitationPvE, ExcogitationPvE.Target.Target, LustratePvE, false))
		{
			case LastResortChoice.LastResort:
				return true;
			case LastResortChoice.Cheaper when RecitationMakesExcogitationCheaper(ExcogitationPvE.Target.Target):
				return true;
			case LastResortChoice.Cheaper:
				return LustratePvE.CanUse(out act);
			default:
				return false;
		}
	}

	// Excogitation heals at once only on a member at half his HP or below (effect text: "restoring HP when member's HP
	// falls to 50% or below").
	private const float ExcogitationHealsAtOnce = 0.5f;

	/// <summary>
	/// Whether the running Recitation makes Excogitation the cheaper heal than Lustrate for <paramref name="target"/>: it
	/// then costs no Aetherflow and is a sure critical, while Lustrate still costs one. Only where Excogitation heals at
	/// once - above half his HP Lustrate heals before the hit, Excogitation after it - and only while Recitation is not
	/// up for Indomitability or for the barrier spread before a raidwide.
	/// </summary>
	private bool RecitationMakesExcogitationCheaper(IBattleChara? target)
	{
		return HasRecitation && target != null && target.GetForecastHealthRatio(true) <= ExcogitationHealsAtOnce && !ShieldSpreadDue
			&& (IndomitabilityPvE.Cooldown.IsCoolingDown || PartyMembersForecastAverHP(true) > ReciteIndomitability);
	}
}
