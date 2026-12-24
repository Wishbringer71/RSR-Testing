namespace RotationSolver.Rotations.Tank.Gunbreaker;

[Rotation("Reborn", CombatType.PvE, GameVersion = "7.58", RotationType = RotationType.Reborn)]
[SourceCode(Path = "main/Rotations/Tank/Gunbreaker/GNB_Reborn.cs")]

public sealed partial class GNB_Reborn : GunbreakerRotation
{
	#region Config Options
	[RotationConfig(CombatType.PvE, Name = "Use Arm's Length on a pull for its Slow",
		Tooltip = "In a fight: on a pack attacking you, bosses not counted, Arm's Length goes for its Slow, "
			+ "delaying every attacker's swings and casts for fifteen seconds.\nNot when BossModReborn announces "
			+ "a knockback it must be kept for.\nIt waits while \"Hold mitigation in a pull until your health needs it\" "
			+ "keeps it back.")]
	public bool UseArmsLengthOnPull { get; set; } = true;

	[RotationConfig(CombatType.PvE, Name = "How to use Aurora")]
	public AuroraUsageStrategy AuroraUsage { get; set; } = AuroraUsageStrategy.TankbusterTarget;

	[RotationConfig(CombatType.PvE, Name = "How to use Heart Of Stone/Heart Of Corundum")]
	public HeartOfStoneStrategy HeartOfStoneUsage { get; set; } = HeartOfStoneStrategy.TankbusterTarget;

	public enum HeartOfStoneStrategy : byte
	{
		[Description("Full target usage")]
		Fullusage,

		[Description("Only use on tankbuster targets prioritizing self")]
		TankbusterTarget,

		[Description("Only use on self")]
		SelfOnly,
	}

	public enum AuroraUsageStrategy : byte
	{
		[Description("Full target usage")]
		Fullusage,

		[Description("Only use on tankbuster targets prioritizing self")]
		TankbusterTarget,

		[Description("Only use on self")]
		SelfOnly,
	}

	#endregion

	#region Countdown Logic
	protected override IAction? CountDownAction(float remainTime)
	{
		if (remainTime <= 0.7 && LightningShotPvE.CanUse(out var act))
		{
			return act;
		}

		if (remainTime <= 1.2 && UseBurstMedicine(out act))
		{
			return act;
		}

		return base.CountDownAction(remainTime);
	}
	#endregion

	#region oGCD Logic
	protected override bool EmergencyAbility(IAction nextGCD, out IAction? act)
	{
		if (JugularRipPvE.CanUse(out act))
		{
			return true;
		}

		if (AbdomenTearPvE.CanUse(out act))
		{
			return true;
		}

		if (EyeGougePvE.CanUse(out act))
		{
			return true;
		}

		if (HypervelocityPvE.CanUse(out act))
		{
			return true;
		}

		if (FatedBrandPvE.CanUse(out act))
		{
			return true;
		}

		return base.EmergencyAbility(nextGCD, out act);
	}

	[RotationDesc(ActionID.TrajectoryPvE)]
	protected override bool MoveForwardAbility(IAction nextGCD, out IAction? act)
	{
		if (TrajectoryPvE.CanUse(out act, usedUp: true))
		{
			return true;
		}

		return base.MoveForwardAbility(nextGCD, out act);
	}

	[RotationDesc(ActionID.HeartOfLightPvE, ActionID.ReprisalPvE)]
	protected override bool DefenseAreaAbility(IAction nextGCD, out IAction? act)
	{
		// Gunbreaker special rules: the weave before the No Mercy opener and the No Mercy window keep
		// their slots for damage while a later weave is free before the hit; both yield when the party is in danger
		// (concept 08, "Rückhaltung für Schaden: der letzte Einschub gehört der Abwehr").
		if (HoldAreaDefenseForDamage(nextGCD.IsTheSameTo(false, (ActionID)GnashingFangPvE.ID) && !NoMercyPvE.Cooldown.IsCoolingDown,
			"Gunbreaker: No Mercy opener next"))
		{
			return base.DefenseAreaAbility(nextGCD, out act);
		}

		var noMercyHold = HoldAreaDefenseForDamage(HasNoMercy, "Gunbreaker: No Mercy window");

		// Tanks' stage: Reprisal and the party tool take turns over a run of area attacks (concept 09, rule 9).
		noMercyHold |= TankAreaDefenseStretched(HeartOfLightPvE);

		if (!noMercyHold && HeartOfLightPvE.CanUse(out act, skipAoeCheck: true))
		{
			return true;
		}

		if (!noMercyHold
			&& ShouldSustainMitigationDebuff(StatusHelper.ReprisalStatus)
			&& ReprisalPvE.CanUse(out act, skipAoeCheck: true, skipStatusProvideCheck: true))
		{
			return true;
		}

		if (!noMercyHold && ReprisalPvE.CanUse(out act, skipAoeCheck: true))
		{
			return true;
		}

		return base.DefenseAreaAbility(nextGCD, out act);
	}

	[RotationDesc(ActionID.HeartOfStonePvE, ActionID.NebulaPvE, ActionID.RampartPvE, ActionID.CamouflagePvE, ActionID.ReprisalPvE)]
	protected override bool DefenseSingleAbility(IAction nextGCD, out IAction? act)
	{
		// The same opener hold for the tank's own defence; it yields in the last weave before a tankbuster, and when the
		// player or another tank is in the critical class.
		if (HoldSingleDefenseForDamage(nextGCD.IsTheSameTo(false, (ActionID)GnashingFangPvE.ID) && !NoMercyPvE.Cooldown.IsCoolingDown,
			"Gunbreaker: No Mercy opener next"))
		{
			return base.DefenseSingleAbility(nextGCD, out act);
		}

		// A predicted tankbuster on the player gets its big mitigation first - or Rampart while that one is
		// spent - ahead of the short ones: the window opens a few seconds before the hit, and with the cheap ones
		// ahead the big one landed last (trace of 01.10.2026: Damnation 0.7 s before the hit, A241, A243).
		if (BMRShouldRefreshBefore(BMRTankbusterIn, DefensiveValues.DurationOf(GreatNebulaPvE.EnoughLevel ? GreatNebulaPvE.ID : NebulaPvE.ID), true, null, GreatNebulaPvE.EnoughLevel ? StatusID.GreatNebula : StatusID.Nebula)
			&& (GreatNebulaPvE.EnoughLevel ? GreatNebulaPvE.CanUse(out act, skipStatusProvideCheck: true) : NebulaPvE.CanUse(out act, skipStatusProvideCheck: true)))
		{
			return true;
		}

		if (BMRShouldRefreshBefore(BMRTankbusterIn, DefensiveValues.DurationOf((uint)ActionID.RampartPvE), true, null, StatusID.Rampart)
			&& RampartTakesPredictedTankbuster(GreatNebulaPvE.EnoughLevel ? GreatNebulaPvE : NebulaPvE, GreatNebulaPvE.EnoughLevel ? StatusID.GreatNebula : StatusID.Nebula)
			&& RampartPvE.CanUse(out act, skipStatusProvideCheck: true))
		{
			return true;
		}

		// Free of cost but its cooldown, so ahead of the paid mitigations (A194).
		if (ArmsLengthSlowsPull(UseArmsLengthOnPull, Service.Config.AutoDefenseNumber) && ArmsLengthPvE.CanUse(out act))
		{
			return true;
		}

		//10, in a pull once the measured fall needs it (A1331)
		if (!BigMitigationHeldInPull(CamouflagePvE) && CamouflagePvE.CanUse(out act))
		{
			return true;
		}
		//15

		if (HeartOfStonePvE.EnoughLevel)
		{
			switch (HeartOfStoneUsage)
			{
				case HeartOfStoneStrategy.SelfOnly:
					if (HeartOfCorundumPvE.EnoughLevel && HeartOfCorundumPvE.CanUse(out act, targetOverride: TargetType.Self))
					{
						return true;
					}
					if (!HeartOfCorundumPvE.EnoughLevel && HeartOfStonePvE.CanUse(out act, targetOverride: TargetType.Self))
					{
						return true;
					}
					break;

				case HeartOfStoneStrategy.TankbusterTarget:
					if (HeartOfCorundumPvE.EnoughLevel && HeartOfCorundumPvE.CanUse(out act, targetOverride: TargetType.Tankbuster))
					{
						return true;
					}
					if (!HeartOfCorundumPvE.EnoughLevel && HeartOfStonePvE.CanUse(out act, targetOverride: TargetType.Tankbuster))
					{
						return true;
					}
					break;

				case HeartOfStoneStrategy.Fullusage:
				default:
				{
					// "Full target usage": the tankbuster target first, the player before others; otherwise the member the
					// heal target order puts first (critical class, under the action's heal ratio; concept 07). It took the
					// member with the fewest health points, most often a caster at full health while the gunbreaker took
					// the hit. With a tankbuster on him before the heart is back, another member gets it only by winning
					// the triage, as Nascent Flash does (concept 09, A467).
					var heart = HeartOfCorundumPvE.EnoughLevel ? HeartOfCorundumPvE : HeartOfStonePvE;
					if (heart.CanUse(out act, targetOverride: TargetType.Tankbuster))
					{
						return true;
					}

					var ownNeed = TankbusterOnMeWithin(heart.Cooldown.RecastTimeOneChargeRaw);
					if (heart.CanUse(out act, targetOverride: TargetType.Heal)
						&& (!ownNeed || heart.Target.Target is not { } member || member.GameObjectId == Player?.GameObjectId
							|| HelpWinsTriage(member)))
					{
						return true;
					}
				}
					break;
			}
		}

		// The big mitigation and Rampart, spaced, or in a pull held until the measured fall needs them (A359).
		if (StaggeredBigMitigation(NebulaPvE, GreatNebulaPvE, out act))
		{
			return true;
		}

		if (ShouldSustainMitigationDebuff(StatusHelper.ReprisalStatus)
			&& ReprisalPvE.CanUse(out act, skipAoeCheck: true, skipStatusProvideCheck: true))
		{
			return true;
		}

		if (ReprisalPvE.CanUse(out act, skipAoeCheck: true))
		{
			return true;
		}

		return base.DefenseSingleAbility(nextGCD, out act);
	}

	[RotationDesc(ActionID.AuroraPvE)]
	protected override bool HealSingleAbility(IAction nextGCD, out IAction? act)
	{
		// The opener hold again, for the heals on self or a tank (Heart of Corundum, Aurora); it
		// yields when the player or a tank is in the critical class (concept 08).
		if (HoldSingleDefense(nextGCD.IsTheSameTo(false, (ActionID)GnashingFangPvE.ID) && !NoMercyPvE.Cooldown.IsCoolingDown,
			"Gunbreaker: No Mercy opener next"))
		{
			return base.HealSingleAbility(nextGCD, out act);
		}

		if (HeartForCriticalMember(out act))
		{
			return true;
		}

		if (!IsLastAbility(ActionID.AuroraPvE))
		{
			switch (AuroraUsage)
			{
				case AuroraUsageStrategy.SelfOnly:
					if (AuroraPvE.CanUse(out act, targetOverride: TargetType.Self))
					{
						return true;
					}
					break;

				case AuroraUsageStrategy.TankbusterTarget:
					if (AuroraPvE.CanUse(out act, targetOverride: TargetType.Tankbuster))
					{
						return true;
					}
					break;

				case AuroraUsageStrategy.Fullusage:
				default:
					// Aurora is a heal, not a barrier against one hit: it goes by the heal target order (concept 07),
					// not to whoever has the fewest points, which was a barely hurt damage dealer as often as the
					// member the heal flag was raised for (A283).
					if (AuroraPvE.CanUse(out act, targetOverride: TargetType.Heal))
					{
						return true;
					}
					break;
			}
		}

		return base.HealSingleAbility(nextGCD, out act);
	}

	protected override bool AttackAbility(IAction nextGCD, out IAction? act)
	{
		// The tincture in the burst whenever it is usable and at hand; where is "Tincture usage" alone (A500). Before, only in the countdown.
		if (HasNoMercy && InCombat && UseBurstMedicine(out act))
		{
			return true;
		}

		// ST No Mercy Logic
		if (IsBurst && NoMercyPvE.CanUse(out act))
		{
			if ((ReignOfBeastsPvE.EnoughLevel && HasBloodfest) || !BloodfestPvE.IsEnabled)
			{
				return true;
			}

			if (!ReignOfBeastsPvE.EnoughLevel && nextGCD.IsTheSameTo(false, (ActionID)GnashingFangPvE.ID, (ActionID)ReignOfBeastsPvE.ID))
			{
				return true;
			}

			if (!GnashingFangPvE.EnoughLevel && nextGCD.IsTheSameTo(false, (ActionID)BurstStrikePvE.ID))
			{
				return true;
			}

			if (!BurstStrikePvE.EnoughLevel && nextGCD.IsTheSameTo(false, (ActionID)SolidBarrelPvE.ID))
			{
				return true;
			}

			if (!SolidBarrelPvE.EnoughLevel && nextGCD.IsTheSameTo(false, (ActionID)BrutalShellPvE.ID))
			{
				return true;
			}

			if (!BrutalShellPvE.EnoughLevel && nextGCD.IsTheSameTo(false, (ActionID)KeenEdgePvE.ID))
			{
				return true;
			}
		}

		// AOE No Mercy Logic
		if (IsBurst && NoMercyPvE.CanUse(out act))
		{
			if (DemonSlicePvE.CanUse(out _) && nextGCD.IsTheSameTo(false, (ActionID)DoubleDownPvE.ID))
			{
				return true;
			}

			// Double Down asks for No Mercy, so where Gnashing Fang does not start in the pack, only Fated Circle can open it (A1538).
			if ((!DoubleDownPvE.EnoughLevel || (!ReignOfBeastsPvE.EnoughLevel && !GnashingFangStartsIn(EnemiesAroundMe())))
				&& nextGCD.IsTheSameTo(false, (ActionID)FatedCirclePvE.ID))
			{
				return true;
			}

			if (!FatedCirclePvE.EnoughLevel && nextGCD.IsTheSameTo(false, (ActionID)DemonSlaughterPvE.ID))
			{
				return true;
			}

			if (!DemonSlaughterPvE.EnoughLevel && nextGCD.IsTheSameTo(false, (ActionID)DemonSlicePvE.ID))
			{
				return true;
			}
		}

		// No Mercy goes only under Bloodfest: while it waits for the end of a pause, Bloodfest would run out before it (A1474).
		if (DowntimeHold.HeldFor(NoMercyPvE) <= 0f && BloodfestPvE.CanUse(out act))
		{
			return true;
		}

		if (nextGCD.IsTheSameTo(false, (ActionID)GnashingFangPvE.ID) && !NoMercyPvE.Cooldown.IsCoolingDown)
		{
			return base.AttackAbility(nextGCD, out act);
		}

		if (DangerZonePvE.CanUse(out act) && !DoubleDownPvE.EnoughLevel)
		{

			if (!IsFullParty && !(DangerZonePvE.Target.Target?.IsBossFromTTK() ?? false))
			{
				return true;
			}

			if (!GnashingFangPvE.EnoughLevel && (HasNoMercy || !WaitsFor(NoMercyPvE, inBurst: true, notWithin: 15)))
			{
				return true;
			}

			if (HasNoMercy && !GnashingFangPvE.Cooldown.HasOneCharge)
			{
				return true;
			}

			if (!HasNoMercy && !GnashingFangPvE.Cooldown.WillHaveOneCharge(20))
			{
				return true;
			}
		}

		if (HasNoMercy && BowShockPvE.CanUse(out act, skipAoeCheck: true))
		{
			//AOE CHECK
			if (DemonSlicePvE.CanUse(out _) && !IsFullParty)
			{
				return true;
			}

			if (!SonicBreakPvE.EnoughLevel && HasNoMercy)
			{
				return true;
			}

			if (HasNoMercy && !WaitsFor(SonicBreakPvE))
			{
				return true;
			}
		}

		if (HasNoMercy && IsLastGCD(ActionID.DoubleDownPvE) && BlastingZonePvE.CanUse(out act))
		{
			return true;
		}

		if (!WaitsFor(NoMercyPvE, inBurst: true) && !WaitsFor(BloodfestPvE) && BlastingZonePvE.CanUse(out act))
		{
			return true;
		}

		return base.AttackAbility(nextGCD, out act);
	}
	#endregion

	#region GCD Logic
	protected override bool GeneralGCD(out IAction? act)
	{
		// In a pack the cartridges go into the area and the single-target chain stops where the reference says so (The
		// Balance, Gunbreaker Basic Guide: Fated Circle on 2 targets or more, no Gnashing Fang on 3 or more, Sonic Break on
		// up to 5 - at 4 only for its whole duration, at 3 for half of it). Before, Burst Strike, the Gnashing Fang chain
		// and Sonic Break came ahead of the area whatever the count, and in a wall-to-wall pull most GCDs under No Mercy
		// went into one enemy while the damage dealers drew the rest (concept 01, "Feindseligkeit im Pull"; A471).
		var pack = EnemiesAroundMe();
		var gnashingFangInPack = GnashingFangStartsIn(pack);

		// Sonic Break and Reign of Beasts wait for No Mercy below. Should No Mercy pass without room for
		// them (a window without a GCD, downtime), Ready to Break or Ready to Reign would run out unused;
		// its last GCD goes to them, ahead of everything else, since every other GCD here can still come
		// a GCD later.
		if (IsLastChanceBeforeStatusEnds(SonicBreakPvE, StatusID.ReadyToBreak) && SonicBreakPvE.CanUse(out act) && SonicBreakWorthIn(pack))
		{
			return true;
		}

		// Not inside a cartridge or Reign combo: Reign of Beasts would take over the combo step and cost
		// Savage Claw and Wicked Talon with their continuations.
		if (!InReignCombo && !InGnashingFang && IsLastChanceBeforeStatusEnds(ReignOfBeastsPvE, StatusID.ReadyToReign)
			&& ReignOfBeastsPvE.CanUse(out act, skipComboCheck: true))
		{
			return true;
		}

		if (CartridgeSpender(pack, out act))
		{
			if (IsAmmoCapped && BloodfestPvE.EnoughLevel && NoMercyPvE.Cooldown.WillHaveOneChargeGCD(1))
			{
				return true;
			}
		}

		if (InReignCombo)
		{
			if (LionHeartPvE.CanUse(out act, skipComboCheck: true))
			{
				return true;
			}

			if (NobleBloodPvE.CanUse(out act, skipComboCheck: true))
			{
				return true;
			}
		}

		if (!InGnashingFang && GnashingFangPvE.Cooldown.CurrentCharges < 2 && HasNoMercy && DoubleDownPvE.Cooldown.IsCoolingDown)
		{
			if (LionHeartPvE.CanUse(out act, skipComboCheck: true))
			{
				return true;
			}

			if (NobleBloodPvE.CanUse(out act, skipComboCheck: true))
			{
				return true;
			}

			if (ReignOfBeastsPvE.CanUse(out act, skipComboCheck: true))
			{
				return true;
			}
		}

		if (!InReignCombo)
		{
			if (gnashingFangInPack && AmmoComboStep == 0 && GnashingFangPvE.CanUse(out act, skipComboCheck: true))
			{
				return true;
			}

			if (HasNoMercy && DoubleDownPvE.CanUse(out act))
			{
				return true;
			}

			if (HasNoMercy && SonicBreakPvE.CanUse(out act) && SonicBreakWorthIn(pack))
			{
				return true;
			}

			if (gnashingFangInPack && AmmoComboStep == 0 && GnashingFangPvE.CanUse(out act, skipComboCheck: true, usedUp: HasNoMercy || GnashingFangPvE.Cooldown.WillHaveXChargesGCD(2, 1)))
			{
				return true;
			}

			if (SavageClawPvE.CanUse(out act, skipComboCheck: true))
			{
				return true;
			}

			if (WickedTalonPvE.CanUse(out act, skipComboCheck: true))
			{
				return true;
			}
		}

		if (CartridgeSpender(pack, out act))
		{
			if (Ammo > 3 && OvercappedAmmo() > 0)
			{
				if (StatusHelper.PlayerWillStatusEndGCD(OvercappedAmmo(), 0, true, StatusID.Bloodfest))
				{
					return true;
				}
			}

			if (
				// Condition 1: No Mercy is active, AmmoComboStep is 0, and Gnashing Fang cooldown won't have a charge
				(HasNoMercy && AmmoComboStep == 0 && !GnashingFangPvE.Cooldown.WillHaveOneCharge(1)) ||

				// Condition 2: Last combo action was Brutal Shell, and either Ammo is capped or Bloodfest conditions are met
				(IsLastComboAction((ActionID)BrutalShellPvE.ID) &&
				(IsAmmoCapped || (BloodfestPvE.Cooldown.WillHaveOneCharge(6) && Ammo <= 2 && !NoMercyPvE.Cooldown.WillHaveOneCharge(10) && BloodfestPvE.EnoughLevel))) ||

				// Condition 3: Ammo is capped and one of the following is true:
				// - Last GCD was Brutal Shell
				// - Ready to Reign and last combo action was Keen Edge
				// - Gnashing Fang is available and No Mercy is active
				(IsAmmoCapped && (IsLastGCD(ActionID.BrutalShellPvE) || (HasReadyToReign && IsLastComboAction(false, KeenEdgePvE)) || (GnashingFangPvE.EnoughLevel && HasNoMercy))) ||

				// Condition 4: No Mercy comes back only after the last boss falls. The cartridges go, but the one Gnashing
				// Fang needs stays while it still comes back in time.
				(AmmoComboStep == 0 && SavedForNothing(NoMercyPvE)
					&& (!GnashingFangPvE.EnoughLevel || Ammo > GnashingFangPvE.Action.PrimaryCostValue || SavedForNothing(GnashingFangPvE)))
				)
			{
				return true;
			}
		}

		if (!InGnashingFang && !InReignCombo)
		{
			if (FatedCirclePvE.CanUse(out act))
			{
				return true;
			}

			if (DemonSlaughterPvE.CanUse(out act))
			{
				return true;
			}

			if (DemonSlicePvE.CanUse(out act))
			{
				return true;
			}

			if (SolidBarrelPvE.CanUse(out act))
			{
				return true;
			}

			if (BrutalShellPvE.CanUse(out act))
			{
				return true;
			}

			if (KeenEdgePvE.CanUse(out act))
			{
				return true;
			}
		}

		if (LightningShotPvE.CanUse(out act))
		{
			return true;
		}

		return base.GeneralGCD(out act);
	}

	#endregion
}