namespace RotationSolver.Rotations.Magical.BlackMage;

[Rotation("Default PVP", CombatType.PvP, GameVersion = "7.58", RotationType = RotationType.Reborn)]
[SourceCode(Path = "main/Rotations/Magical/BlackMage/BLM_Default.PVP.cs")]

public class BLM_DefaultPVP : BlackMageRotation
{
	#region Configurations
	[Range(0, 1, ConfigUnitType.Percent)]
	[RotationConfig(CombatType.PvP, Name = "Upper HP threshold you need to be to use Xenoglossy as a damage oGCD")]
	public float XenoglossyHighHP { get; set; } = 0.8f;

	[Range(0, 1, ConfigUnitType.Percent)]
	[RotationConfig(CombatType.PvP, Name = "Lower HP threshold you need to be to use Xenoglossy as a heal oGCD")]
	public float XenoglossyLowHP { get; set; } = 0.5f;
	#endregion

	#region oGCDs
	[RotationDesc(ActionID.WreathOfIcePvP)]
	protected override bool DefenseSingleAbility(IAction nextGCD, out IAction? action)
	{
		if (WreathOfIcePvP.CanUse(out action))
		{
			return true;
		}

		return base.DefenseSingleAbility(nextGCD, out action);
	}

	protected override bool AttackAbility(IAction nextGCD, out IAction? action)
	{
		if (RustPvP.CanUse(out action))
		{
			return true;
		}

		if (PhantomDartPvP.CanUse(out action))
		{
			return true;
		}

		if (LethargyPvP.CanUse(out action))
		{
			return true;
		}

		return base.AttackAbility(nextGCD, out action);
	}

	protected override bool GeneralAbility(IAction nextGCD, out IAction? action)
	{
		if (WreathOfFirePvP.CanUse(out action) && InCombat && !FallsWithin(ActionID.WreathOfIcePvP))
		{
			return true;
		}

		return base.GeneralAbility(nextGCD, out action);
	}

	#endregion

	#region GCDs
	protected override bool GeneralGCD(out IAction? action)
	{
		if (CometPvP.CanUse(out action))
		{
			return true;
		}

		// Its barrier needs no enemy near (concept 25, "PvP: Jobs", A1508).
		if (FallsWithin(ActionID.BurstPvP) && BurstPvP.CanUse(out action, skipAoeCheck: true))
		{
			return true;
		}

		if (FlareStarPvP.CanUse(out action))
		{
			return true;
		}

		if (FrostStarPvP.CanUse(out action))
		{
			return true;
		}

		if (FlarePvP.CanUse(out action))
		{
			return true;
		}

		if (FreezePvP.CanUse(out action))
		{
			return true;
		}

		// The health now, not the forecast: the game reads it as the spell goes, and only below half it heals for twice the
		// damage (concept 25, "PvP: Prüfmittel", A1347).
		// With both charges full a third would be lost, so it goes at any health (A1513).
		if (XenoglossyPvP.CanUse(out action, usedUp: true)
			&& (XenoglossyPvP.Cooldown.CurrentCharges >= XenoglossyPvP.Cooldown.MaxCharges || Player?.GetHealthRatio() < XenoglossyLowHP || Player?.GetHealthRatio() > XenoglossyHighHP
				|| (XenoglossyPvP.Target.Target is { } struck && PvPDamageTaken.Kills(XenoglossyPvP.ID, struck))))
		{
			return true;
		}

		if (ParadoxPvP.CanUse(out action))
		{
			return true;
		}

		if (NumberOfHostilesInRangeOf(6) > 0 && BurstPvP.CanUse(out action))
		{
			return true;
		}

		// Wreath of Ice needs the ice (concept 25, "PvP: Jobs", A1508).
		if (IceForWreathPvP && BlizzardPvP.CanUse(out action))
		{
			return true;
		}

		if (HighFireIiPvP.CanUse(out action, skipAoeCheck: true))
		{
			return true;
		}

		if (HighBlizzardIiPvP.CanUse(out action))
		{
			return true;
		}

		if (IsMoving && BlizzardIvPvP.CanUse(out action))
		{
			return true;
		}

		if (IsMoving && BlizzardIiiPvP.CanUse(out action))
		{
			return true;
		}

		// Staying in the fire deals 11,250 a GCD, alternating with ice 8,625; the ice is for moving, as it has no cast time
		// (concept 25, "PvP: Jobs", A1508).
		if (FireIvPvP.CanUse(out action))
		{
			return true;
		}

		if (FireIiiPvP.CanUse(out action))
		{
			return true;
		}

		if (FirePvP.CanUse(out action))
		{
			return true;
		}

		if (BlizzardPvP.CanUse(out action))
		{
			return true;
		}

		return base.GeneralGCD(out action);
	}
	#endregion
}