namespace RotationSolver.Rotations.Healer.Scholar;

[Rotation("Default PVP", CombatType.PvP, GameVersion = "7.58", RotationType = RotationType.Reborn)]
[SourceCode(Path = "main/Rotations/Healer/Scholar/SCH_Default.PVP.cs")]

public partial class SCH_DefaultPVP : ScholarRotation
{
	#region Configurations

	#endregion

	#region oGCDs
	protected override bool EmergencyAbility(IAction nextGCD, out IAction? action)
	{
		if (ChainStratagemPvP.CanUse(out action))
		{
			return true;
		}

		return base.EmergencyAbility(nextGCD, out action);
	}

	protected override bool AttackAbility(IAction nextGCD, out IAction? action)
	{
		if (DiabrosisPvP.CanUse(out action))
		{
			return true;
		}

		if (!IsLastAction(false, DeploymentTacticsPvP))
		{
			if (DeploymentTacticsPvP.CanUse(out action, usedUp: true, targetFilter: SpreadsBiolysis))
			{
				return true;
			}
		}

		if (ExpedientPvP.CanUse(out action, usedUp: true))
		{
			return true;
		}

		return base.AttackAbility(nextGCD, out action);
	}

	protected override bool HealAreaAbility(IAction nextGCD, out IAction? action)
	{
		if (SummonSeraphPvP.CanUse(out action, usedUp: true))
		{
			return true;
		}

		return base.HealAreaAbility(nextGCD, out action);
	}
	#endregion

	#region GCDs
	protected override bool DefenseSingleGCD(out IAction? action)
	{
		if (StoneskinIiPvP.CanUse(out action, usedUp: true))
		{
			return true;
		}

		// One charge stays for the healing (concept 25, "PvP: Jobs", A1509).
		if (AdloquiumPvP.CanUse(out action, targetFilter: WithoutGalvanize))
		{
			return true;
		}

		return base.DefenseSingleGCD(out action);
	}

	protected override bool HealSingleGCD(out IAction? action)
	{
		if (HaelanPvP.CanUse(out action))
		{
			return true;
		}

		if (AdloquiumPvP.CanUse(out action, usedUp: true))
		{
			return true;
		}

		return base.HealSingleGCD(out action);
	}

	protected override bool GeneralGCD(out IAction? action)
	{
		if (BiolysisPays && BiolysisPvP.CanUse(out action))
		{
			return true;
		}

		if (AccessionPvP.CanUse(out action))
		{
			return true;
		}

		if (SeraphicHaloPvP.CanUse(out action))
		{
			return true;
		}

		if (BroilIvPvP.CanUse(out action))
		{
			return true;
		}

		return base.GeneralGCD(out action);
	}
	#endregion
}