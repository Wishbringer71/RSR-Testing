namespace RotationSolver.Rotations.Melee.Samurai;

[Rotation("Reborn", CombatType.PvE, GameVersion = "7.58", RotationType = RotationType.Reborn)]
[SourceCode(Path = "main/Rotations/Melee/Samurai/SAM_Reborn.cs")]

public sealed partial class SAM_Reborn : SamuraiRotation
{
	#region Config Options

	public enum STtoAOEStrategy : byte
	{
		[Description("Hagakure")] Hagakure,

		[Description("Setsugekka")] Setsugekka,
	}

	[RotationConfig(CombatType.PvE, Name = "Prevent Higanbana use if theres more than one target")]
	public bool HiganbanaTargets { get; set; } = true;

	[Range(0, 1, ConfigUnitType.Percent)]
	[RotationConfig(CombatType.PvE, Name = "Health threshold needed to use Tengentsu/ThirdEye outside of AOE mit scenarios.")]
	public float TengentsuHealth { get; set; } = 0.5f;

	[Range(0, 20, ConfigUnitType.Seconds)]
	[RotationConfig(CombatType.PvE, Name = "Meikyo Shisui countdown timing.")]
	public float MeikyoShisuiCountdown { get; set; } = 14f;

	[RotationConfig(CombatType.PvE, Name = "Use Hagakure or Midare/Tendo Setsugekka when going from single target to AOE scenarios")]
	public STtoAOEStrategy STtoAOE { get; set; } = STtoAOEStrategy.Hagakure;
	#endregion

	#region Countdown Logic

	protected override IAction? CountDownAction(float remainTime)
	{
		if (remainTime <= MeikyoShisuiCountdown && MeikyoShisuiPvE.CanUse(out var act))
		{
			return act;
		}

		if (remainTime <= 5 && TrueNorthPvE.CanUse(out act))
		{
			return act;
		}

		return base.CountDownAction(remainTime);
	}

	#endregion

	#region Additional oGCD Logic

	[RotationDesc(ActionID.HissatsuGyotenPvE)]
	protected override bool MoveForwardAbility(IAction nextGCD, out IAction? act)
	{
		if (HissatsuGyotenPvE.CanUse(out act))
		{
			return true;
		}
		return base.MoveForwardAbility(nextGCD, out act);
	}

	[RotationDesc(ActionID.ThirdEyePvE, ActionID.TengentsuPvE, ActionID.FeintPvE)]
	protected override bool DefenseAreaAbility(IAction nextGCD, out IAction? act)
	{
		// Gated on EnoughWeaveTime rather than !HasZanshinReady, which can persist for several GCDs.
		if (EnoughWeaveTime
			&& ShouldSustainMitigationDebuff(StatusID.Feint)
			&& FeintPvE.CanUse(out act, skipStatusProvideCheck: true))
		{
			return true;
		}

		// Zanshin's weave comes first - a preference, so on the universal layer: it yields when the party is in danger,
		// as every strategic hold of a protective action does (concept 08, A409).
		if (!HoldAreaDefenseForDamage(HasZanshinReady, ZanshinHoldRule))
		{
			if (FeintPvE.CanUse(out act))
			{
				return true;
			}

			// Tengentsu and Third Eye protect the samurai alone. Whether the hit that opened this path
			// reaches him is asked centrally for every such action (BaseAction.CanUse, A233), and not
			// under the player's own Defense command (concept 13).
			if (TengentsuPvE.CanUse(out act))
			{
				return true;
			}
			if (ThirdEyePvE.CanUse(out act))
			{
				return true;
			}
		}
		return base.DefenseAreaAbility(nextGCD, out act);
	}

	#endregion

	#region oGCD Logic
	private const string ZanshinHoldRule = "Samurai: Zanshin ready";

	protected override bool GeneralAbility(IAction nextGCD, out IAction? act)
	{
		// The threshold is Tengentsu's and Third Eye's, as its text says. Feint protects the party and goes on the
		// defence paths, for an announced or measured hit, as for every other job; spent here on the samurai's own low
		// health, it was gone for the next raidwide (A408).
		if (Player?.GetHealthRatio() <= TengentsuHealth && !HoldSingleDefenseForDamage(HasZanshinReady, ZanshinHoldRule))
		{
			if (TengentsuPvE.CanUse(out act))
			{
				return true;
			}
			if (ThirdEyePvE.CanUse(out act))
			{
				return true;
			}
		}

		if ((HasOgiNamikiri || HasZanshinReady || (!OgiNamikiriPvE.EnoughLevel && GroupBurstWindow)) && InCombat && UseBurstMedicine(out act))
		{
			return true;
		}

		return base.GeneralAbility(nextGCD, out act);
	}

	protected override bool AttackAbility(IAction nextGCD, out IAction? act)
	{
		var MeleeMeditationcheck = nextGCD.IsTheSameTo(true, ActionID.OgiNamikiriPvE, ActionID.HiganbanaPvE, ActionID.TenkaGokenPvE, ActionID.MidareSetsugekkaPvE, ActionID.TendoGokenPvE, ActionID.TendoSetsugekkaPvE, ActionID.TendoGokenPvE);

		// Concept 01, "Meikyo Shisui und Higanbana" (A962): The Balance's use. Meikyo no longer waits while Higanbana
		// falls into its refresh window ("Higanbana refresh", GCDs) - Higanbana goes under Meikyo, Iaijutsu takes no stack.
		// And when Higanbana is due while the Sen are not one and no combo is begun, Meikyo brings the Sen, the last charge
		// included (The Balance calls it its "15 second rule"; no time is fixed here, the window is the refresh setting).
		var higanbanaOn = AttackTarget?.HasStatus(true, StatusID.Higanbana) ?? false;
		var higanbanaDue = !higanbanaOn
			|| (AttackTarget?.WillStatusEndGCD(HiganbanaPvE.Config.StatusRefreshGcdCount, 0, true, StatusID.Higanbana) ?? false);
		var higanbanaComes = HiganbanaComes;
		var senForHiganbanaLate = higanbanaDue && (higanbanaComes || !HasFugetsuAndFuka) && SenCount != 1 && !IsLastGCD(true, HakazePvE, GyofuPvE, JinpuPvE, ShifuPvE)
			&& (!HasFugetsuAndFuka || higanbanaOn);
		if (senForHiganbanaLate && HasHostilesInRange && MeikyoShisuiPvE.CanUse(out act, usedUp: true))
		{
			return true;
		}

		if (MeikyoShisuiPvE.CanUse(out act, usedUp: !EnhancedMeikyoShisuiTrait.EnoughLevel || (EnhancedMeikyoShisuiTrait.EnoughLevel && MeikyoShisuiPvE.Cooldown.WillHaveXChargesGCD(2, 1)) || TsubamegaeshiActionReady)
			&& HasHostilesInRange && (!HasFugetsuAndFuka || higanbanaOn || !higanbanaComes))
		{
			if ((!EnhancedHissatsuTrait.EnoughLevel && SenCount == 0 && !TsubamegaeshiActionReady) || !HasFugetsuAndFuka)
			{
				return true;
			}

			if (!HasFugetsuAndFuka || TsubamegaeshiActionReady || IsLastAction(false, TendoKaeshiSetsugekkaPvE, TendoKaeshiGokenPvE))
			{
				return true;
			}
		}

		if (ZanshinPvE.CanUse(out act))
		{
			return true;
		}

		if ((MeleeMeditationcheck || IkishotenPvE.Cooldown.RecastTimeElapsed < 30) && !HasZanshinReady)
		{
			if (ShohaPvE.CanUse(out act))
			{
				return true;
			}
		}

		// Concept 01, "Kenki-Verklemmung" (A925): with Zanshin ready the spenders still go while Zanshin's cost
		// stays after them. Held entirely, Kenki climbed to 100 whenever Zanshin could not go, every combo weaponskill
		// refused itself against the overflow, and no GCD came until Zanshin Ready ran out.
		if (!HasZanshinReady || Kenki >= ZanshinPvE.Action.PrimaryCostValue + HissatsuShintenPvE.Action.PrimaryCostValue)
		{
			if (!CombatElapsedLessGCD(2) && Kenki <= 50 && IkishotenPvE.CanUse(out act))
			{
				return true;
			}

			if (!WaitsFor(IkishotenPvE) && Kenki >= HissatsuGurenPvE.Action.PrimaryCostValue)
			{
				if (HissatsuGurenPvE.CanUse(out act, skipAoeCheck: !HissatsuSeneiPvE.EnoughLevel))
				{
					return true;
				}

				if (HissatsuSeneiPvE.CanUse(out act))
				{
					return true;
				}
			}

			if (Kenki >= 50 || (!IkishotenPvE.EnoughLevel && Kenki >= 25) || SavedForNothing(HissatsuGurenPvE))
			{
				if (HissatsuKyutenPvE.CanUse(out act))
				{
					return true;
				}

				if (HissatsuShintenPvE.CanUse(out act))
				{
					return true;
				}
			}
		}

		return base.AttackAbility(nextGCD, out act);
	}

	#endregion

	#region GCD Logic
	protected override bool GeneralGCD(out IAction? act)
	{
		return UseOgiAndHiganbana(out act)
			|| UseAoeFinishers(out act)
			|| UseAoeCombo(out act)
			|| UseSetsugekka(out act)
			|| UseSingleTargetFinishers(out act)
			|| UseSingleTargetBuffs(out act)
			|| UseComboStarters(out act)
			|| UseMeditateInPause(out act)
			|| base.GeneralGCD(out act);
	}

	private bool UseOgiAndHiganbana(out IAction? act)
	{
		var isTargetBoss = AttackTarget?.IsBossFromTTK() ?? false;

		if (OgiNamikiriPvE.CanUse(out act) && OgiNamikiriPvE.Target.Target != null)
		{
			if ((!isTargetBoss || !HiganbanaComes || (OgiNamikiriPvE.Target.Target?.HasStatus(true, StatusID.Higanbana) ?? false)) && HasFugetsuAndFuka)
			{
				return true;
			}

			// On a boss Ogi waits for Higanbana and the buffs. When Higanbana never comes (switched off,
			// or its conditions never meet), Ogi Namikiri Ready would run out and take Kaeshi with it.
			if (IsLastChanceBeforeStatusEnds(OgiNamikiriPvE, StatusID.OgiNamikiriReady))
			{
				return true;
			}
		}

		if (HiganbanaComes && HasFugetsuAndFuka && !WillFugetsuEnd && !WillFukaEnd && !MidareSetsugekkaReady)
		{
			if (HiganbanaPvE.CanUse(out act, skipComboCheck: true, skipTTKCheck: IsInHighEndDuty))
			{
				return true;
			}
		}

		act = null;
		return false;
	}

	private bool UseAoeFinishers(out IAction? act)
	{
		if (KaeshiNamikiriPvE.CanUse(out act))
		{
			return true;
		}

		if (AoeComboReaches)
		{
			if (TendoKaeshiSetsugekkaPvE.CanUse(out act) || KaeshiSetsugekkaPvE.CanUse(out act))
			{
				return true;
			}

			switch (STtoAOE)
			{
				case STtoAOEStrategy.Hagakure:
				default:
				if (TendoSetsugekkaPvE.CanUse(out act) || (MidareSetsugekkaPvE.CanUse(out _) && HagakurePvE.CanUse(out act)))
				{
					return true;
				}

				break;

				case STtoAOEStrategy.Setsugekka:
				if (TendoSetsugekkaPvE.CanUse(out act))
				{
					return true;
				}

				if (MidareSetsugekkaPvE.CanUse(out act))
				{
					return true;
				}

				break;
			}
		}

		if (!HagakurePvE.EnoughLevel && AoeComboReaches && MidareSetsugekkaPvE.CanUse(out act))
		{
			return true;
		}

		if (OgiNamikiriPvE.CanUse(out act) && OgiNamikiriPvE.Target.AffectedTargets.Length > 1)
		{
			return true;
		}

		if (TendoKaeshiGokenPvE.CanUse(out act, skipAoeCheck: true))
		{
			return true;
		}

		if (TendoGokenPvE.CanUse(out act, skipComboCheck: true))
		{
			return true;
		}

		if (KaeshiGokenPvE.CanUse(out act, skipComboCheck: true, skipAoeCheck: true))
		{
			return true;
		}

		if (TenkaGokenPvE.CanUse(out act, skipComboCheck: true))
		{
			return true;
		}

		act = null;
		return false;
	}

	private bool UseAoeCombo(out IAction? act)
	{
		if (HasFugetsuAndFuka)
		{
			if (!OkaPvE.EnoughLevel && MangetsuPvE.CanUse(out act, skipStatusProvideCheck: true, skipComboCheck: HasMeikyoShisui && !HasGetsu))
			{
				return true;
			}

			switch (FugetsuOrFukaEndsFirst)
			{
				case "Fugetsu":
				if (MangetsuPvE.CanUse(out act, skipStatusProvideCheck: true, skipComboCheck: HasMeikyoShisui && !HasGetsu))
				{
					return true;
				}

				break;
				case "Fuka":
				if (OkaPvE.CanUse(out act, skipStatusProvideCheck: true, skipComboCheck: HasMeikyoShisui && !HasKa))
				{
					return true;
				}

				break;
				case "Equal":
				case null:
				if (MangetsuPvE.CanUse(out act, skipStatusProvideCheck: true, skipComboCheck: HasMeikyoShisui && !HasGetsu))
				{
					return true;
				}

				if (OkaPvE.CanUse(out act, skipStatusProvideCheck: true, skipComboCheck: HasMeikyoShisui && !HasKa))
				{
					return true;
				}

				break;
			}
		}
		if (!HasFugetsuAndFuka)
		{
			if (!OkaPvE.EnoughLevel && MangetsuPvE.CanUse(out act, skipStatusProvideCheck: true, skipComboCheck: HasMeikyoShisui && !HasGetsu))
			{
				return true;
			}

			if (!HasFugetsu && MangetsuPvE.CanUse(out act, skipComboCheck: HasMeikyoShisui && !HasGetsu))
			{
				return true;
			}

			if (!HasFuka && OkaPvE.CanUse(out act, skipComboCheck: HasMeikyoShisui && !HasKa))
			{
				return true;
			}
		}

		if (!HasMeikyoShisui)
		{
			if (FugaMasteryTrait.EnoughLevel)
			{
				if (FukoPvE.CanUse(out act))
				{
					return true;
				}
			}
			else if (FugaPvE.CanUse(out act))
			{
				return true;
			}
		}

		act = null;
		return false;
	}

	private bool UseSetsugekka(out IAction? act)
	{
		if (TendoSetsugekkaPvE.CanUse(out act, skipComboCheck: true))
		{
			return true;
		}

		if (MidareSetsugekkaPvE.CanUse(out act, skipComboCheck: true))
		{
			return true;
		}

		// use 2nd finisher combo spell first
		if (KaeshiSetsugekkaPvE.CanUse(out act))
		{
			return true;
		}

		if (TendoKaeshiSetsugekkaPvE.CanUse(out act))
		{
			return true;
		}

		act = null;
		return false;
	}

	private bool UseSingleTargetFinishers(out IAction? act)
	{
		// single target 123 combo's 3 or used 3 directly during burst when MeikyoShisui is active, while also trying to start with the one that player is in position for extra DMG
		if (GekkoPvE.CanUse(out act, skipComboCheck: HasMeikyoShisui && !HasGetsu) && GekkoPvE.Target.Target != null && CanHitPositional(EnemyPositional.Rear, GekkoPvE.Target.Target))
		{
			return true;
		}

		if (KashaPvE.CanUse(out act, skipComboCheck: HasMeikyoShisui && !HasKa) && KashaPvE.Target.Target != null && CanHitPositional(EnemyPositional.Flank, KashaPvE.Target.Target))
		{
			return true;
		}

		if (!HasSetsu && HasFugetsuAndFuka &&
			YukikazePvE.CanUse(out act, skipComboCheck: HasMeikyoShisui))
		{
			return true;
		}

		if (GekkoPvE.CanUse(out act, skipComboCheck: HasMeikyoShisui && !HasGetsu))
		{
			return true;
		}

		if (KashaPvE.CanUse(out act, skipComboCheck: HasMeikyoShisui && !HasKa))
		{
			return true;
		}

		act = null;
		return false;
	}

	private bool UseSingleTargetBuffs(out IAction? act)
	{
		if (HasFugetsuAndFuka)
		{
			switch (FugetsuOrFukaEndsFirst)
			{
				case "Fugetsu":
				if (JinpuPvE.CanUse(out act, skipStatusProvideCheck: true))
				{
					return true;
				}

				break;
				case "Fuka":
				if (ShifuPvE.CanUse(out act, skipStatusProvideCheck: true))
				{
					return true;
				}

				break;
				case "Equal":
				case null:
				if (JinpuPvE.CanUse(out act, skipStatusProvideCheck: true))
				{
					return true;
				}

				if (ShifuPvE.CanUse(out act, skipStatusProvideCheck: true))
				{
					return true;
				}

				break;
			}
		}
		if (!HasFugetsuAndFuka)
		{
			if (!HasFugetsu && JinpuPvE.CanUse(out act) && JinpuPvE.Target.Target != null && CanHitPositional(EnemyPositional.Rear, JinpuPvE.Target.Target))
			{
				return true;
			}

			if (!HasFuka && ShifuPvE.CanUse(out act) && ShifuPvE.Target.Target != null && CanHitPositional(EnemyPositional.Flank, ShifuPvE.Target.Target))
			{
				return true;
			}

			if (!HasFugetsu && JinpuPvE.CanUse(out act))
			{
				return true;
			}

			if (!HasFuka && ShifuPvE.CanUse(out act))
			{
				return true;
			}

			if (!HasFugetsu)
			{
				if (JinpuPvE.CanUse(out act))
				{
					return true;
				}
			}

			if (!HasFuka)
			{
				if (ShifuPvE.CanUse(out act))
				{
					return true;
				}
			}
		}

		act = null;
		return false;
	}

	private bool UseComboStarters(out IAction? act)
	{
		if (!HasMeikyoShisui && !TsubamegaeshiActionReady)
		{
			if (HakazePvE.CanUse(out act))
			{
				return true;
			}
		}

		// It does not open a high-end fight, the pull belongs to the tank there; from the pull on an empty GCD out of reach is
		// worth less than Enpi, in the opener as well (concept 01, SAM, "Fernangriff", A1440).
		if (!IsInHighEndDuty || InCombat)
		{
			// Closing on the target: the melee GCD a moment later beats the ranged one (concept 03, "C4", A605).
			if ((StatusHelper.PlayerHasStatus(true, StatusID.EnhancedEnpi) || !MeleeWorthWaitingFor(HakazePvE, EnpiPvE, HissatsuShintenPvE))
				&& EnpiPvE.CanUse(out act))
			{
				return true;
			}
		}

		if (!HasSetsu && HasGetsu && HasKa && HasMeikyoShisui && YukikazePvE.CanUse(out act, skipComboCheck: HasMeikyoShisui))
		{
			return true;
		}

		act = null;
		return false;
	}

	#endregion
}