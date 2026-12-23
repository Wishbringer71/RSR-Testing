namespace RotationSolver.Rotations.Healer.Scholar;

public sealed partial class SCH_Reborn : ScholarRotation
{
	/// <summary>
	/// Whether a predicted raidwide is just far enough away for Recitation, Adloquium on the scholar and Deployment
	/// Tactics: the barrier spread is about twice the one of Concitation, but it needs the next two GCDs (concept 01,
	/// "Kritisches Adloquium vor einem vorhergesagten Raidwide verbreiten", A1298). Later, Concitation covers the hit.
	/// </summary>
	private bool ShieldSpreadDue
	{
		get
		{
			var afterNextGcd = BMRRaidwideIn - WeaponRemain;
			var spreadTakes = WeaponTotal + WeaponTotal;
			return SpreadBeforeRaidwide && InCombat && !IsMoving
				&& RecitationPvE.EnoughLevel && DeploymentTacticsPvE.EnoughLevel && !DeploymentTacticsPvE.Cooldown.IsCoolingDown
				&& (HasRecitation || !RecitationPvE.Cooldown.IsCoolingDown)
				&& BMRRaidwideWithin(WeaponRemain + spreadTakes + WeaponTotal) && afterNextGcd >= spreadTakes
				&& DataCenter.BMRRaidwideHitsPlayer != false
				&& !MergedStatus.HasFlag(AutoStatus.DefenseSingle)
				&& !StatusHelper.PlayerHasStatus(false, StatusID.Galvanize, StatusID.EukrasianDiagnosis, StatusID.EukrasianPrognosis);
		}
	}

	/// <summary>The critical barrier lies on the scholar and Deployment Tactics has not spread it yet. Ends with the next
	/// GCD, so a spread that does not come holds Concitation back once at most.</summary>
	private bool ShieldSpreadPending =>
		SpreadBeforeRaidwide && IsLastGCD(true, AdloquiumPvE) && !DeploymentTacticsPvE.Cooldown.IsCoolingDown
		&& StatusHelper.PlayerHasStatus(true, StatusID.Catalyze);

	private bool SpreadShieldGCD(out IAction? act)
	{
		act = null;
		return HasRecitation && ShieldSpreadDue && AdloquiumPvE.CanUse(out act, targetOverride: TargetType.Self);
	}

	private bool SpreadShieldAbility(out IAction? act)
	{
		act = null;
		return (!HasRecitation && ShieldSpreadDue && RecitationPvE.CanUse(out act))
			|| (ShieldSpreadPending && DeploymentTacticsPvE.CanUse(out act, targetOverride: TargetType.Self));
	}
}
