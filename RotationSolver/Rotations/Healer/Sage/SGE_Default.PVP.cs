namespace RotationSolver.Rotations.Healer.Sage;

[Rotation("Default PVP", CombatType.PvP, GameVersion = "7.58", RotationType = RotationType.Reborn)]
[SourceCode(Path = "main/Rotations/Healer/Sage/SGE_Default.PVP.cs")]

public class SGE_DefaultPVP : SageRotation
{
	#region Configurations

	#endregion

	#region oGCDs
	protected override bool EmergencyAbility(IAction nextGCD, out IAction? action)
	{
		if (KardiaPvP.CanUse(out action))
		{
			return true;
		}

		if (KardionMovesPvP && KardiaPvP.CanUse(out action, skipStatusProvideCheck: true, targetOverride: TargetType.BeAttacked,
				targetFilter: IsKardionWanted))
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

		if (ToxikonIiPvP.CanUse(out action, skipStatusProvideCheck: true))
		{
			return true;
		}

		if (ToxikonPvP.CanUse(out action, usedUp: true))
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

		return base.HealSingleGCD(out action);
	}

	protected override bool GeneralGCD(out IAction? action)
	{

		// The follow-up of Phlegma III, while its enemies still stand together (concept 25, "PvP: Jobs", A1509).
		if (PsychePvP.CanUse(out action))
		{
			return true;
		}

		if (PneumaPvP.CanUse(out action))
		{
			return true;
		}

		if (PhlegmaIiiPvP.CanUse(out action))
		{
			return true;
		}

		if (EukrasiaPvP.CanUse(out action, usedUp: true) && InCombat && !(AttackTarget?.HasStatus(true, StatusID.EukrasianDosisIii_3108) ?? false))
		{
			return true;
		}

		if (DosisIiiPvP.CanUse(out action))
		{
			return true;
		}

		return base.GeneralGCD(out action);
	}
	#endregion
}