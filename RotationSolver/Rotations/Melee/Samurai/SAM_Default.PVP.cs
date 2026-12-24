namespace RotationSolver.Rotations.Melee.Samurai;

[Rotation("Default PVP", CombatType.PvP, GameVersion = "7.58", RotationType = RotationType.Reborn)]
[SourceCode(Path = "main/Rotations/Melee/Samurai/SAM_Default.PVP.cs")]

public sealed class SAM_DefaultPvP : SamuraiRotation
{
	#region Configurations
	[Range(0, 1, ConfigUnitType.Percent)]
	[RotationConfig(CombatType.PvP, Name = "Player health threshold needed for Bloodbath use")]
	public float BloodBathPvPPercent { get; set; } = 0.75f;

	[Range(0, 1, ConfigUnitType.Percent)]
	[RotationConfig(CombatType.PvP, Name = "Enemy health threshold needed for Smite use")]
	public float SmitePvPPercent { get; set; } = 0.5f;

	[RotationConfig(CombatType.PvP, Name = "Use Mineuchi on any target as soon as it is ready",
		Tooltip = "In a fight: Mineuchi stuns and marks whoever stands in reach, but may be missing when Hissatsu: Chiten marks an attacker with Kuzushi.\nOff: it goes on a target with Kuzushi, on any other only when it is back before the next Chiten.")]
	public bool MineuchiAny { get; set; } = false;

	[RotationConfig(CombatType.PvP, Name = "Allow Hissatsu Soten to be used on any target regardless of distance (good luck)")]
	public bool SotenYeet { get; set; } = false;
	#endregion

	#region oGCDs
	protected override bool EmergencyAbility(IAction nextGCD, out IAction? action)
	{
		if (MeikyoShisuiPvP.CanUse(out action))
		{
			if (StatusHelper.PlayerHasStatus(false, StatusHelper.PurifyPvPStatuses))
			{
				return true;
			}
		}

		if (BloodbathPvP.CanUse(out action))
		{
			if (Player?.GetHealthRatio() < BloodBathPvPPercent)
			{
				return true;
			}
		}

		if (SwiftPvP.CanUse(out action))
		{
			return true;
		}

		if (SmitePvP.CanUse(out action, usedUp: true) && SmitePvP.Target.Target.GetHealthRatio() <= SmitePvPPercent)
		{
			return true;
		}

		if (HissatsuSotenPvP.CanUse(out action, usedUp: true))
		{
			if (!HasHostilesInRange && SotenYeet)
			{
				return true;
			}
		}

		return base.EmergencyAbility(nextGCD, out action);
	}

	protected override bool DefenseSingleAbility(IAction nextGCD, out IAction? action)
	{
		if (HissatsuChitenPvP.CanUse(out action) && ChitenPays())
		{
			return true;
		}

		return base.DefenseSingleAbility(nextGCD, out action);
	}

	protected override bool AttackAbility(IAction nextGCD, out IAction? action)
	{
		// A charge onto the target, so within the reach the player allows damaging gap closers; "Allow Hissatsu Soten to be
		// used on any target regardless of distance" keeps its own path (concept 25, "PvP: Bewegung", A756).
		if (HissatsuSotenPvP.CanUse(out action, usedUp: true) && GapCloserAllowed(HissatsuSotenPvP.Target.Target, pressed: ActionID.HissatsuSotenPvP))
		{
			if (nextGCD.IsTheSameTo(false, ActionID.YukikazePvP, ActionID.GekkoPvP, ActionID.KashaPvP))
			{
				return true;
			}
		}

		if (ZanshinPvP.CanUse(out action, usedUp: true))
		{
			return true;
		}

		if (MineuchiPvP.CanUse(out action)
			|| ((MineuchiAny || MineuchiIsBackForChiten()) && MineuchiPvP.CanUse(out action, skipTargetStatusNeedCheck: true)))
		{
			return true;
		}

		if (HissatsuChitenPvP.CanUse(out action))
		{
			if (ChitenPays())
			{
				return true;
			}
		}

		if (MeikyoShisuiPvP.CanUse(out action))
		{
			if (HasHostilesInRange)
			{
				return true;
			}
		}

		return base.AttackAbility(nextGCD, out action);
	}
	#endregion

	#region GCDs
	protected override bool GeneralGCD(out IAction? action)
	{
		if (TendoKaeshiSetsugekkaPvP.CanUse(out action))
		{
			return true;
		}

		if (TendoSetsugekkaPvP.CanUse(out action))
		{
			return true;
		}

		if (KaeshiNamikiriPvP.CanUse(out action))
		{
			return true;
		}

		if (OgiNamikiriPvP.CanUse(out action))
		{
			return true;
		}

		if (HyosetsuPvP.CanUse(out action))
		{
			return true;
		}

		if (MangetsuPvP.CanUse(out action))
		{
			return true;
		}

		if (OkaPvP.CanUse(out action))
		{
			return true;
		}

		if (KashaPvP.CanUse(out action))
		{
			return true;
		}

		if (GekkoPvP.CanUse(out action))
		{
			return true;
		}

		if (YukikazePvP.CanUse(out action))
		{
			return true;
		}

		return base.GeneralGCD(out action);
	}
	#endregion
}