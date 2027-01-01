namespace RotationSolver.Rotations.Tank.Warrior;

public sealed partial class WAR_Reborn
{
	// The own healing below its thresholds, ahead of the burst's attack abilities (concept 03, "Schutz und Eigenheilung nach eigener Schwelle gehen vor den Schaden").
	protected override bool ProtectiveAbility(IAction nextGCD, out IAction? act)
	{
		if (InCombat && Player?.GetForecastHealthRatio(true) < HealIntuition && NumberOfHostilesInRange > 0
			&& BloodwhettingOrRawIntuition(out act))
		{
			return true;
		}

		if (InCombat && (Player?.GetForecastHealthRatio(true) < ThrillOfBattleHeal
			|| (UseThrillAheadOfFallingHealth
				&& Player?.GetHealthRatioIn(DefensiveValues.DurationOf((uint)ActionID.ThrillOfBattlePvE)) < ThrillOfBattleHeal)))
		{
			if (ThrillOfBattlePvE.CanUse(out act))
			{
				return true;
			}
		}

		// At Holmgang's floor the next hit takes the heal away again; in its last GCD the heal is what he stands on afterwards
		// (concept 09, "Solange er nicht sterben kann, wartet die Minderung", A1779).
		if (Player?.GetForecastHealthRatio(true) < EquilibriumHeal && !MitigationSparesNothing()
			&& EquilibriumPvE.CanUse(out act))
		{
			return true;
		}

		return base.ProtectiveAbility(nextGCD, out act);
	}

	private bool BloodwhettingOrRawIntuition(out IAction? act)
	{
		return BloodwhettingPvE.CanUse(out act)
			|| (!BloodwhettingPvE.Info.EnoughLevelAndQuest() && RawIntuitionPvE.CanUse(out act));
	}
}
