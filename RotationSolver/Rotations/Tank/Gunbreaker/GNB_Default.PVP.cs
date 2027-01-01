namespace RotationSolver.Rotations.Tank.Gunbreaker;

[Rotation("Default PVP", CombatType.PvP, GameVersion = "7.58", RotationType = RotationType.Reborn)]
[SourceCode(Path = "main/Rotations/Tank/Gunbreaker/GNB_Default.PVP.cs")]

public sealed class GNB_DefaultPvP : GunbreakerRotation
{
	#region Configurations
	#endregion

	#region Gunbreaker Utilities

	[RotationDesc(ActionID.HeartOfCorundumPvP)]
	protected override bool DefenseSingleAbility(IAction nextGCD, out IAction? action)
	{
		if (HeartOfCorundumPvP.CanUse(out action))
		{
			return true;
		}

		if (RampartPvP.CanUse(out action))
		{
			return true;
		}

		return base.DefenseSingleAbility(nextGCD, out action);
	}

	// A follow-up RSR does not press holds nothing back (concept 14, "Alle Jobs: warten auf eine Aktion, die RSR nicht drückt", A1839).
	private bool ReadyToRock()
	{
		if (SavageClawPvPReady && Presses(SavageClawPvP))
		{
			return true;
		}

		if (WickedTalonPvPReady && Presses(WickedTalonPvP))
		{
			return true;
		}

		if (HypervelocityPvPReady && Presses(HypervelocityPvP))
		{
			return true;
		}

		return false;
	}
	private bool ReadyToRoll()
	{
		if (EyeGougePvPReady && Presses(EyeGougePvP))
		{
			return true;
		}

		if (AbdomenTearPvPReady && Presses(AbdomenTearPvP))
		{
			return true;
		}

		if (JugularRipPvPReady && Presses(JugularRipPvP))
		{
			return true;
		}

		if (FatedBrandPvPReady && Presses(FatedBrandPvP))
		{
			return true;
		}

		return false;
	}
	#endregion

	#region oGCDs
	protected override bool EmergencyAbility(IAction nextGCD, out IAction? action)
	{
		//You WILL try to save yourself. Configs be damned!
		if (FallsWithin(ActionID.HeartOfCorundumPvP) && HeartOfCorundumPvP.CanUse(out action, targetOverride: TargetType.Self))
		{
			return true;
		}
		return base.EmergencyAbility(nextGCD, out action);
	}

	protected override bool AttackAbility(IAction nextGCD, out IAction? action)
	{
		if (RoughDividePays(nextGCD, out action))
		{
			return true;
		}

		if (BlastingZonePvP.CanUse(out action) && BlastingZonePvP.Target.Target is { } zoned
			&& PvPDamageTaken.AtItsPeak((uint)ActionID.BlastingZonePvP, zoned))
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

		if (EyeGougePvP.CanUse(out action))
		{
			return true;
		}

		if (AbdomenTearPvP.CanUse(out action))
		{
			return true;
		}

		if (JugularRipPvP.CanUse(out action))
		{
			return true;
		}

		if (HypervelocityPvP.CanUse(out action))
		{
			return true;
		}

		if (FatedBrandPvP.CanUse(out action))
		{
			return true;
		}

		return base.AttackAbility(nextGCD, out action);
	}

	#endregion

	#region GCDs
	protected override bool GeneralGCD(out IAction? action)
	{
		// I could totally collapse these into one function but *dab*
		if (!ReadyToRoll())
		{
			if (SavageClawPvP.CanUse(out action, usedUp: true))
			{
				return true;
			}

			if (WickedTalonPvP.CanUse(out action, usedUp: true))
			{
				return true;
			}

			if (GnashingFangPvP.CanUse(out action, usedUp: true))
			{
				return true;
			}
		}

		if (!ReadyToRoll() && FatedCirclePvP.CanUse(out action))
		{
			return true;
		}

		if (!ReadyToRock())
		{
			if (BurstStrikePvP.CanUse(out action))
			{
				return true;
			}

			if (SolidBarrelPvP.CanUse(out action))
			{
				return true;
			}

			if (BrutalShellPvP.CanUse(out action))
			{
				return true;
			}

			if (KeenEdgePvP.CanUse(out action))
			{
				return true;
			}
		}

		return base.GeneralGCD(out action);
	}
	#endregion
}