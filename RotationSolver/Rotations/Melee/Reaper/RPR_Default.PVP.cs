namespace RotationSolver.Rotations.Melee.Reaper;

[Rotation("Default PVP", CombatType.PvP, GameVersion = "7.58", RotationType = RotationType.Reborn)]
[SourceCode(Path = "main/Rotations/Melee/Reaper/RPR_Default.PVP.cs")]

public sealed class RPR_DefaultPvP : ReaperRotation
{
	#region Configurations
	[Range(0, 1, ConfigUnitType.Percent)]
	[RotationConfig(CombatType.PvP, Name = "Player health threshold needed for Bloodbath use")]
	public float BloodBathPvPPercent { get; set; } = 0.75f;

	[Range(0, 1, ConfigUnitType.Percent)]
	[RotationConfig(CombatType.PvP, Name = "Enemy health threshold needed for Smite use")]
	public float SmitePvPPercent { get; set; } = 0.5f;

	[Range(0, 1, ConfigUnitType.Percent)]
	[RotationConfig(CombatType.PvP, Name = "Enemy health threshold needed for Perfectio use",
		Tooltip = "In a fight: Perfectio goes on an enemy at or below this share of HP; below 25% it defeats him outright.\nIt goes at any health when its damage defeats him, or when Perfectio Parata is about to end.")]
	public float PerfectioPvPPercent { get; set; } = 0.25f;

	[RotationConfig(CombatType.PvP, Name = "Use Communio immediately after Enshroud (For frontline)")]
	public bool UseCommunioImmediately { get; set; } = false;
	#endregion

	#region oGCDs
	protected override bool EmergencyAbility(IAction nextGCD, out IAction? action)
	{
		if (FateSealedPvP.CanUse(out action) && HasDeathWarrantPvP && WillDeathWarrantPvPEnd)
		{
			return true;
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

		return base.EmergencyAbility(nextGCD, out action);
	}

	protected override bool DefenseSingleAbility(IAction nextGCD, out IAction? action)
	{
		if (ArcaneCrestPvP.CanUse(out action))
		{
			return true;
		}

		return base.DefenseSingleAbility(nextGCD, out action);
	}

	protected override bool AttackAbility(IAction nextGCD, out IAction? action)
	{
		if (HasEnshroudedPvP)
		{
			if (LemuresSlicePvP.CanUse(out action))
			{
				return true;
			}
		}

		if (DeathWarrantPvP.CanUse(out action))
		{
			return true;
		}

		if (!HasEnshroudedPvP)
		{
			if (GrimSwathePvP.CanUse(out action))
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
		if (HasEnshroudedPvP)
		{
			if (CommunioPvP.CanUse(out action))
			{
				if (UseCommunioImmediately ||
					StatusHelper.PlayerStatusStack(true, StatusID.Enshrouded_2863) == 1 ||
					StatusHelper.PlayerWillStatusEndGCD(1, 0, true, StatusID.Enshrouded_2863))
				{
					return true;
				}
			}
		}

		if (PerfectioPvP.CanUse(out action) && (PerfectioRunsOut || PerfectioPvP.Target.Target.GetHealthRatio() <= PerfectioPvPPercent
			|| PvPDamageTaken.Kills((uint)ActionID.PerfectioPvP, PerfectioPvP.Target.Target)))
		{
			return true;
		}

		if (BridgesToCommunio(out action))
		{
			return true;
		}

		if (CrossReapingPvP.CanUse(out action))
		{
			return true;
		}

		if (VoidReapingPvP.CanUse(out action))
		{
			return true;
		}

		if (PlentifulHarvestPays(out action))
		{
			return true;
		}

		if (HarvestMoonPays(out action))
		{
			return true;
		}

		if (ExecutionersGuillotinePvP.CanUse(out action))
		{
			return true;
		}

		if (InfernalSlicePvP.CanUse(out action))
		{
			return true;
		}

		if (WaxingSlicePvP.CanUse(out action))
		{
			return true;
		}

		if (SlicePvP.CanUse(out action))
		{
			return true;
		}

		return base.GeneralGCD(out action);
	}
	#endregion
}