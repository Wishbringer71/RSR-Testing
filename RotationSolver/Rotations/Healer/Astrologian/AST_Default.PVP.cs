namespace RotationSolver.Rotations.Healer.Astrologian;

[Rotation("Default PVP", CombatType.PvP, GameVersion = "7.58", RotationType = RotationType.Reborn)]
[SourceCode(Path = "main/Rotations/Healer/Astrologian/AST_Default.PVP.cs")]

public class AST_DefaultPVP : AstrologianRotation
{
	#region Configurations

	#endregion

	#region oGCDs
	protected override bool EmergencyAbility(IAction nextGCD, out IAction? action)
	{
		if (StatusHelper.PlayerWillStatusEndGCD(1, 0, true, StatusID.Macrocosmos_3104) && MicrocosmosPvP.CanUse(out action))
		{
			return true;
		}

		if (StatusHelper.PlayerWillStatusEndGCD(1, 0, true, StatusID.LadyOfCrowns_4328) && LadyOfCrownsPvP.CanUse(out action))
		{
			return true;
		}

		if (AspectedBeneficPvP_29247.CanUse(out action, usedUp: true))
		{
			return true;
		}

		if (Player?.GetForecastHealthRatio(true) < HealthSingleAbility && LadyOfCrownsPvP.CanUse(out action))
		{
			return true;
		}

		if (Player?.GetForecastHealthRatio(true) < HealthSingleAbility && MicrocosmosPvP.CanUse(out action))
		{
			return true;
		}

		if (OraclePvP.CanUse(out action))
		{
			return true;
		}

		return base.EmergencyAbility(nextGCD, out action);
	}

	protected override bool HealSingleAbility(IAction nextGCD, out IAction? action)
	{
		if (LadyOfCrownsPvP.CanUse(out action))
		{
			return true;
		}

		if (MicrocosmosPvP.CanUse(out action))
		{
			return true;
		}

		return base.HealSingleAbility(nextGCD, out action);
	}

	protected override bool AttackAbility(IAction nextGCD, out IAction? action)
	{
		if (DiabrosisPvP.CanUse(out action))
		{
			return true;
		}

		if (MinorArcanaPvP.CanUse(out action))
		{
			return true;
		}

		if (LordOfCrownsPvP.CanUse(out action))
		{
			return true;
		}

		// The last charge of Double Cast is for Aspected Benefic, or to defeat a target (concept 25, "PvP: Jobs", A1509).
		if (GravityIiPvP_29248.CanUse(out action) || FallMaleficPvP_29246.CanUse(out action))
		{
			return true;
		}

		if (GravityIiPvP_29248.CanUse(out action, usedUp: true) && GravityIiPvP_29248.Target.Target is { } weighed
			&& PvPDamageTaken.Kills(GravityIiPvP_29248.ID, weighed))
		{
			return true;
		}

		if (FallMaleficPvP_29246.CanUse(out action, usedUp: true) && FallMaleficPvP_29246.Target.Target is { } struck
			&& PvPDamageTaken.Kills(FallMaleficPvP_29246.ID, struck))
		{
			return true;
		}

		return base.AttackAbility(nextGCD, out action);
	}
	#endregion

	#region GCDs
	protected override bool DefenseSingleGCD(out IAction? action)
	{
		if (StoneskinIiPvP.CanUse(out action))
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

		if (AspectedBeneficPvP.CanUse(out action, usedUp: true))
		{
			return true;
		}

		return base.HealSingleGCD(out action);
	}

	protected override bool HealAreaGCD(out IAction? action)
	{
		if (LadyOfCrownsPvP.CanUse(out action))
		{
			return true;
		}

		return base.HealAreaGCD(out action);
	}

	protected override bool GeneralGCD(out IAction? action)
	{
		if (NumberOfHostilesInRangeOf(20) > 0 && MacrocosmosPvP.CanUse(out action))
		{
			return true;
		}

		if (GravityIiPvP.CanUse(out action))
		{
			return true;
		}

		if (FallMaleficPvP.CanUse(out action))
		{
			return true;
		}

		return base.GeneralGCD(out action);
	}
	#endregion
}