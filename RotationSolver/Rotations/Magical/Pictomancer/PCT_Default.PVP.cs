namespace RotationSolver.Rotations.Magical.Pictomancer;

[Rotation("Default PvP", CombatType.PvP, GameVersion = "7.58", RotationType = RotationType.Reborn)]
[SourceCode(Path = "main/Rotations/Magical/Pictomancer/PCT_Default.PVP.cs")]

public class PCT_DefaultPvP : PictomancerRotation
{
	#region Configurations
	[Range(0, 1, ConfigUnitType.Percent)]
	[RotationConfig(CombatType.PvP, Name = "Health threshold needed to use Tempura Coat")]
	public float TempuraThreshold { get; set; } = 1f;

	[RotationConfig(CombatType.PvP, Name = "Freely use burst damage oGCDs")]
	public bool FreeBurst { get; set; } = true;

	[Range(0, 1, ConfigUnitType.Percent)]
	[RotationConfig(CombatType.PvP, Name = "Enemy HP threshold needed to use burst oGCDs on if previous config disabled")]
	public float BurstThreshold { get; set; } = 0.55f;
	#endregion

	#region oGCDs
	protected override bool DefenseSingleAbility(IAction nextGCD, out IAction? action)
	{
		if (TemperaCoatPvP.CanUse(out action) && Player?.GetHealthRatio() <= TempuraThreshold)
		{
			return true;
		}

		if (OtherMemberAttackedPvP && TemperaGrassaPvP.CanUse(out action))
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

		if (TemperaCoatEndsPvP && TemperaGrassaPvP.CanUse(out action))
		{
			return true;
		}

		if (FreeBurst || AttackTarget?.GetHealthRatio() <= BurstThreshold)
		{
			// Use all Muses in sequence for maximum burst
			if (PomMusePvP.CanUse(out action, usedUp: true))
			{
				return true;
			}

			if (WingedMusePvP.CanUse(out action, usedUp: true))
			{
				return true;
			}

			if (ClawedMusePvP.CanUse(out action, usedUp: true))
			{
				return true;
			}

			if (FangedMusePvP.CanUse(out action, usedUp: true))
			{
				return true;
			}
		}

		// Comet in Black has no cast time, so its charge keeps the palette while moving; without a charge the palette's
		// other spells need standing (concept 25, "PvP: Jobs", A1508).
		if (PaletteWantedPvP ? SubtractivePalettePvP.CanUse(out action) : ReleaseSubtractivePalettePvP.CanUse(out action))
		{
			return true;
		}

		return base.AttackAbility(nextGCD, out action);
	}

	#endregion

	#region GCDs
	protected override bool GeneralGCD(out IAction? action)
	{
		if (CometPvP.CanUse(out action))
		{
			return true;
		}

		if (StarPrismPvP.CanUse(out action))
		{
			return true;
		}

		if (MogOfTheAgesPvP.CanUse(out action))
		{
			return true;
		}

		if (RetributionOfTheMadeenPvP.CanUse(out action))
		{
			return true;
		}

		if (HolyHealsPvP && HolyInWhitePvP.CanUse(out action, usedUp: true))
		{
			return true;
		}

		if (CometInBlackPvP.CanUse(out action, usedUp: true))
		{
			return true;
		}

		if (PomMotifPvP.CanUse(out action))
		{
			return true;
		}

		if (WingMotifPvP.CanUse(out action))
		{
			return true;
		}

		if (ClawMotifPvP.CanUse(out action))
		{
			return true;
		}

		if (MawMotifPvP.CanUse(out action))
		{
			return true;
		}

		if (FireInRedPvP.CanUse(out action))
		{
			return true;
		}

		return base.GeneralGCD(out action);
	}
	#endregion
}