namespace RotationSolver.Rotations.Tank.Warrior;

[Rotation("Default PVP", CombatType.PvP, GameVersion = "7.58", RotationType = RotationType.Reborn)]
[SourceCode(Path = "main/Rotations/Tank/Warrior/WAR_Default.PVP.cs")]

public sealed class WAR_DefaultPvP : WarriorRotation
{
	#region Configurations
	#endregion

	#region oGCDs
	[RotationDesc(ActionID.BloodwhettingPvP)]
	protected override bool DefenseSingleAbility(IAction nextGCD, out IAction? action)
	{
		if (RampartPvP.CanUse(out action))
		{
			return true;
		}

		if (BloodwhettingPvP.CanUse(out action))
		{
			return true;
		}

		return base.DefenseSingleAbility(nextGCD, out action);
	}

	protected override bool AttackAbility(IAction nextGCD, out IAction? action)
	{
		// Barrier, healing and Chaotic Cyclone in one: where his weaponskills land, all three do (concept 25, A1498).
		if (InCombat && HasHostilesInRange && BloodwhettingPvP.CanUse(out action))
		{
			return true;
		}

		if (PrimalWrathPvP.CanUse(out action))
		{
			return true;
		}

		if (RampagePvP.CanUse(out action))
		{
			return true;
		}

		if (FullSwingPvP.CanUse(out action))
		{
			return true;
		}

		if (BlotaPvP.CanUse(out action))
		{
			return true;
		}

		// Both cost a tenth of his HP and hit the less the fewer he has (concept 25, "PvP: Jobs", A1506).
		var sparesHp = Player?.IsInCriticalClass() == true;
		if (!sparesHp && OnslaughtPvP.CanUse(out action))
		{
			return true;
		}

		if (!sparesHp && OrogenyPvP.CanUse(out action))
		{
			return true;
		}

		return base.AttackAbility(nextGCD, out action);
	}
	#endregion

	#region GCDs
	protected override bool GeneralGCD(out IAction? action)
	{
		if (InnerChaosPvP.CanUse(out action))
		{
			return true;
		}

		if (PrimalRuinationPvP.CanUse(out action))
		{
			return true;
		}

		if (PrimalRendPvP.CanUse(out action))
		{
			return true;
		}

		if (ChaoticCyclonePvP.CanUse(out action))
		{
			return true;
		}

		if (FellCleavePvP.CanUse(out action))
		{
			return true;
		}

		if (StormsPathPvP.CanUse(out action))
		{
			return true;
		}

		if (MaimPvP.CanUse(out action))
		{
			return true;
		}

		if (HeavySwingPvP.CanUse(out action))
		{
			return true;
		}

		return base.GeneralGCD(out action);
	}
	#endregion
}