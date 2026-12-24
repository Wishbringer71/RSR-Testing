namespace RotationSolver.Rotations.Ranged.Dancer;

[Rotation("Default PVP", CombatType.PvP, GameVersion = "7.58", RotationType = RotationType.Reborn)]
[SourceCode(Path = "main/Rotations/Ranged/Dancer/DNC_Default.PVP.cs")]

public sealed class DNC_DefaultPvP : DancerRotation
{
	#region Configurations
	[RotationConfig(CombatType.PvP, Name = "Dash with En Avant for damage", Tooltip = "In a fight: RSR dashes 10 yalms forward with En Avant when a charge is to spare; your combo hits harder and opens Saber Dance.\nThe dash can end among enemies.\nOff: you dash yourself, and RSR uses the stronger combo after it.")]
	public bool EnAvantForDamage { get; set; } = false;
	#endregion

	#region oGCDs
	protected override bool EmergencyAbility(IAction nextGCD, out IAction? action)
	{
		if (StatusHelper.PlayerHasStatus(true, StatusID.HoningDance))
		{
			return base.EmergencyAbility(nextGCD, out action);
		}

		if (ClosedPositionPvP.CanUse(out action) && !StatusHelper.PlayerHasStatus(true, StatusID.ClosedPosition_2026))
		{
			return true;
		}

		if (InCombat && BraveryPvP.CanUse(out action))
		{
			return true;
		}

		if (InCombat && DervishPvP.CanUse(out action))
		{
			return true;
		}

		return base.EmergencyAbility(nextGCD, out action);
	}

	protected override bool HealAreaAbility(IAction nextGCD, out IAction? action)
	{
		if (HasHoningDance)
		{
			return base.HealAreaAbility(nextGCD, out action);
		}

		if (CuringWaltzPvP.CanUse(out action))
		{
			return true;
		}

		return base.HealAreaAbility(nextGCD, out action);
	}

	protected override bool AttackAbility(IAction nextGCD, out IAction? action)
	{
		if (HasHoningDance)
		{
			return base.AttackAbility(nextGCD, out action);
		}

		if (FanDancePvP.CanUse(out action))
		{
			return true;
		}

		if (EnAvantForDamage && nextGCD.IsTheSameTo(true, ActionID.CascadePvP, ActionID.FountainPvP) && EnAvantPvP.CanUse(out action))
		{
			return true;
		}

		if (EagleEyeShotPvP.CanUse(out action))
		{
			return true;
		}

		return base.AttackAbility(nextGCD, out action);
	}
	#endregion

	#region GCDs
	protected override bool GeneralGCD(out IAction? action)
	{
		if (HasHoningDance)
		{
			return base.GeneralGCD(out action);
		}

		if (DanceOfTheDawnPvP.CanUse(out action))
		{
			return true;
		}

		if (StarfallDancePvP.CanUse(out action))
		{
			return true;
		}

		if (NumberOfHostilesInRangeOf(EffectRangeOf((uint)ActionID.HoningDancePvP)) > 0 && HoningDancePvP.CanUse(out action))
		{
			return true;
		}

		if (SaberDancePvP.CanUse(out action))
		{
			return true;
		}

		if (FountainPvP.CanUse(out action))
		{
			return true;
		}

		if (CascadePvP.CanUse(out action))
		{
			return true;
		}

		return base.GeneralGCD(out action);
	}
	#endregion
}