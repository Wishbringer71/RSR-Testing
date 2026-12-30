namespace RotationSolver.Rotations.Ranged.Machinist;

[Rotation("Reborn", CombatType.PvE, GameVersion = "7.58", RotationType = RotationType.Reborn)]
[SourceCode(Path = "main/Rotations/Ranged/Machinist/MCH_Reborn.cs")]

public sealed class MCH_Reborn : MachinistRotation
{
	#region Config Options
	[RotationConfig(CombatType.PvE, Name = "Use Bioblaster while moving")]
	private bool BioMove { get; set; } = true;

	[RotationConfig(CombatType.PvE, Name = "Only use Wildfire on Boss targets")]
	private bool WildfireBoss { get; set; } = false;

	[RotationConfig(CombatType.PvE, Name = "Restrict mitigations to not overlap")]
	private bool MitOverlap { get; set; } = false;

	[RotationConfig(CombatType.PvE, Name = "Use AirAnchor at 1 second remaining on countdown")]
	private bool AirAnchorCountdown { get; set; } = false;

	[RotationConfig(CombatType.PvE, Name = "Restrict Tactician to only be allowed to be used when there are multiple hostile targets")]
	private bool MultiTact { get; set; } = false;

	[RotationConfig(CombatType.PvE, Name = "BMR: Dump Heat before downtime (Experimental)")]
	public bool BmrDumpBeforeDowntime { get; set; } = true;

	[RotationConfig(CombatType.PvE, Name = "Use Flamethrower on a pack that stands still", Tooltip = "In a fight: Flamethrower replaces the filler on a still pack of enough enemies when nothing "
		+ "better comes ready during its channel and the pack lives through it.\nMoving or another action ends "
		+ "it.\nOff: RSR never uses it.")]
	public bool UseFlamethrower { get; set; } = true;
	#endregion

	#region Countdown logic
	protected override IAction? CountDownAction(float remainTime)
	{
		if (AirAnchorCountdown && remainTime < 1f && AirAnchorPvE.EnoughLevel && AirAnchorPvE.CanUse(out var act))
		{
			return act;
		}

		if (!AirAnchorCountdown && remainTime < 0.1f && AirAnchorPvE.EnoughLevel && AirAnchorPvE.CanUse(out act))
		{
			return act;
		}

		if (remainTime < 4.75f && ReassemblePvE.CanUse(out act))
		{
			return act;
		}

		// The tincture in the countdown with the burst allowed, as its switch (off by default) required; where is
		// "Tincture usage" alone (A500).
		if (AirAnchorCountdown && IsBurst && remainTime <= 1.5f && UseBurstMedicine(out act))
		{
			return act;
		}

		if (!AirAnchorCountdown && IsBurst && remainTime <= 1f && UseBurstMedicine(out act))
		{
			return act;
		}

		return base.CountDownAction(remainTime);
	}
	#endregion

	/// <summary>
	/// True when Wildfire is coming soon (within 15s) and we should save Heat.
	/// </summary>
	private bool IsPreBurst => WildfirePvE.EnoughLevel
		&& WildfirePvE.Cooldown.IsCoolingDown
		&& !WildfirePvE.Cooldown.HasOneCharge
		&& WildfirePvE.Cooldown.RecastTimeRemain <= 15;

	protected override bool EmergencyAbility(IAction nextGCD, out IAction? act)
	{
		// The automaton's finisher before a pause. Its effect text: "If this action is not used manually
		// while the Automaton Queen is active it will be triggered automatically immediately before
		// shutting down." When the boss turns untargetable before that shutdown, the automatic
		// finisher hits nothing. Ordered by hand in the last GCD before the predicted pause, it lands.
		// BossModReborn only: without a prediction the pause is known when it has begun, which is too
		// late. Rook Overdrive is the button; it becomes Queen Overdrive with the trait.
		if (InCombat && IsRobotActive && BMRDowntimeWithin(DataCenter.DefaultGCDTotal) && BMRDowntimeIn < SummonTime
			&& RookOverdrivePvE.CanUse(out act, skipTTKCheck: true))
		{
			return true;
		}

		// Concept 01, "Queen Overdrive vor einer Pause und vor dem Fall der Gruppe" (A591): the same finisher in the
		// last GCD before the pack falls, when the queen would outlive it - her automatic one comes "immediately before
		// shutting down" and then hits nothing. The action's time-to-kill lock (16 s) is skipped: it refused the
		// finisher exactly when it was needed. A1228: by the pack's time corrected for each enemy's measured error (concept
		// 03, "Die korrigierte Restzeit der Gruppe") - the uncorrected one ran long just before the fall.
		if (InCombat && IsRobotActive && DataCenter.IsPackTimeToKillKnown && DataCenter.PackTimeToKillCorrected <= DataCenter.DefaultGCDTotal
			&& DataCenter.PackTimeToKillCorrected < SummonTime && RookOverdrivePvE.CanUse(out act, skipTTKCheck: true))
		{
			return true;
		}

		if (InCombat)
		{
			UpdateQueenStep();
			UpdateFoundStepPair();
		}
		else
		{
			ResetQueenStep();
		}

		if (HyperchargePvE.EnoughLevel)
		{
			if (!WildfirePvE.EnoughLevel)
			{
				if (HyperchargePvE.CanUse(out act, skipTTKCheck: true))
				{
					return true;
				}
			}
			if (!FullMetalFieldPvE.EnoughLevel && (HasWildfire || (WildfirePvE.Cooldown.IsCoolingDown && Heat == 100)))
			{
				if (HyperchargePvE.CanUse(out act, skipTTKCheck: true))
				{
					return true;
				}
			}
			// A964: Wildfire without a Full Metal Field pending is followed by Hypercharge as well.
			if (HasWildfire && (IsLastAction(false, FullMetalFieldPvE) || IsLastGCD(false, FullMetalFieldPvE)
				|| (FullMetalFieldPvE.EnoughLevel && !HasFullMetalMachinist)))
			{
				if (HyperchargePvE.CanUse(out act, skipTTKCheck: true))
				{
					return true;
				}
			}

			// Hypercharged from Barrel Stabilizer is a Hypercharge without Heat. Every path above waits for
			// Wildfire; when Wildfire is held (only on bosses, or before a pause) it would run out unused.
			// Spent in its last chance rather than lost. A Reassemble waits for its tool when Hypercharged
			// still lasts to the weave after that GCD; otherwise Hypercharge goes first and Reassemble
			// lands on a Blazing Shot - five free Overheated shots outweigh it.
			if (HasHypercharged && IsLastChanceBeforeStatusEnds(HyperchargePvE, StatusID.Hypercharged)
				&& (!HasReassembled || StatusHelper.PlayerWillStatusEnd(WeaponRemain + Math.Max(DataCenter.CalculatedActionAhead, AnimationLock), true, StatusID.Hypercharged))
				&& HyperchargePvE.CanUse(out act, skipTTKCheck: true))
			{
				return true;
			}

			// === BMR: Dump Heat before downtime ===
			// If downtime is imminent (<=15s) and we're not in Wildfire, spend Heat aggressively
			// to avoid losing gauge value during the untargetable phase.
			// Skip if we're already in pre-burst window (Wildfire coming soon and downtime is far).
			if (BmrDumpBeforeDowntime && BMRDowntimeWithin(15f)
				&& !HasWildfire && !IsOverheated && (Heat >= 50 || HasHypercharged)
				&& !IsPreBurst)
			{
				if (HyperchargePvE.CanUse(out act, skipTTKCheck: true))
				{
					return true;
				}
			}
		}

		return base.EmergencyAbility(nextGCD, out act);
	}

	#region oGCD Logic
	/// <summary>
	/// Wildfire or Barrel Stabilizer could be attempted this tick, so a timed Tactician must not take
	/// the weave slot. Mirrors their trigger conditions in AttackAbility; IsBurst alone is a persistent
	/// user toggle, not a burst-window signal.
	/// </summary>
	private bool BurstWeaveSlotContested =>
		(IsBurst && WildfirePvE.EnoughLevel && WildfirePvE.Cooldown.HasOneCharge
			&& !BMRDowntimeWithin(10f) && (Heat >= 50 || HasHypercharged) && WeaponRemain < (GCDTime(1) / 2))
		|| (IsBurst && BarrelStabilizerPvE.EnoughLevel && !BMRDowntimeWithin(GCDTime(2)) && BarrelStabilizerPvE.CanUse(out _));

	[RotationDesc(ActionID.TacticianPvE, ActionID.DismantlePvE)]
	protected override bool DefenseAreaAbility(IAction nextGCD, out IAction? act)
	{
		if ((!MultiTact || (MultiTact && NumberOfAllHostilesInMaxRange > 1))
			&& !HoldAreaDefenseForDamage(IsOverheated || BurstWeaveSlotContested, "Machinist: Overheat or burst weave slot")
			&& BMRShouldRefreshBefore(BMRRaidwideIn, TacticianPvE)
			&& TacticianPvE.CanUse(out act, skipStatusProvideCheck: true))
		{
			return true;
		}

		// Machinist special rule: Overheat, Wildfire and Full Metal Field keep their weave slots for
		// damage. On the universal layer, so it yields when the party is in danger (concept 08,
		// "Die Abwehrsperren").
		if (HoldAreaDefenseForDamage(IsOverheated || HasWildfire || HasFullMetalMachinist || WaitsFor(WildfirePvE, inBurst: true),
			"Machinist: Overheat or Wildfire window"))
		{
			return base.DefenseAreaAbility(nextGCD, out act);
		}

		if (!MultiTact || (MultiTact && NumberOfAllHostilesInMaxRange > 1))
		{
			if (TacticianPvE.CanUse(out act))
			{
				return true;
			}
		}

		// The option names mitigations, not ours: a bard's Troubadour or a dancer's Shield Samba overlaps
		// Dismantle exactly as our own Tactician does (A592).
		if (!MitOverlap || (MitOverlap && !StatusHelper.PlayerHasStatus(false, StatusHelper.RangePhysicalDefense)))
		{
			if (DismantlePvE.CanUse(out act))
			{
				return true;
			}
		}

		return base.DefenseAreaAbility(nextGCD, out act);
	}

	[RotationDesc(ActionID.TacticianPvE)]
	protected override bool DefenseSingleAbility(IAction nextGCD, out IAction? act)
	{
		if ((!MultiTact || (MultiTact && NumberOfAllHostilesInMaxRange > 1))
			&& !HoldSingleDefenseForDamage(IsOverheated || BurstWeaveSlotContested, "Machinist: Overheat or burst weave slot")
			&& BMRShouldRefreshBefore(BMRTankbusterIn, TacticianPvE)
			&& TacticianPvE.CanUse(out act, skipStatusProvideCheck: true))
		{
			return true;
		}

		// A tankbuster actually cast at us, with no BMR to time it: the 10% is the only lever there is.
		if ((!MultiTact || (MultiTact && NumberOfAllHostilesInMaxRange > 1))
			&& !HoldSingleDefenseForDamage(IsOverheated || BurstWeaveSlotContested, "Machinist: Overheat or burst weave slot")
			&& TacticianPvE.CanUse(out act))
		{
			return true;
		}

		return base.DefenseSingleAbility(nextGCD, out act);
	}

	[RotationDesc(ActionID.SecondWindPvE)]
	protected override bool HealSingleAbility(IAction nextGCD, out IAction? act)
	{
		if (SecondWindPvE.CanUse(out act))
		{
			return true;
		}

		return base.HealSingleAbility(nextGCD, out act);
	}

	// Logic for using attack abilities outside of GCD, focusing on burst windows and cooldown management.
	protected override bool AttackAbility(IAction nextGCD, out IAction? act)
	{
		if (FullMetalFieldPvE.EnoughLevel && HasFullMetalMachinist && IsLastAction(false, WildfirePvE))
		{
			return base.AttackAbility(nextGCD, out act);
		}

		// The tincture in the burst whenever it is usable and at hand; where is "Tincture usage" alone (A500). Before, only in the countdown and only with a switch that was off.
		if (HasWildfire && InCombat && UseBurstMedicine(out act))
		{
			return true;
		}

		var spreadReassembleCount = !DrillPvE.Info.EnoughLevelAndQuest() || (BioblasterPvE.EnoughLevel && !AirAnchorPvE.EnoughLevel) ? 3
			: SpreadShotMasteryTrait.EnoughLevel ? 4 : 5;

		// Reassemble Logic
		// Check next GCD action and conditions for Reassemble.
		var isReassembleUsable =
			//Reassemble current # of charges and double proc protection
			ReassemblePvE.Cooldown.CurrentCharges > 0 && !HasReassembled &&
			(nextGCD.IsTheSameTo(true, [ChainSawPvE, ExcavatorPvE])
			|| (!ChainSawPvE.EnoughLevel && nextGCD.IsTheSameTo(true, SpreadShotPvE) && ((IBaseAction)nextGCD).Target.AffectedTargets.Length >= spreadReassembleCount)
			|| nextGCD.IsTheSameTo(false, [AirAnchorPvE])
			|| (!ChainSawPvE.EnoughLevel && nextGCD.IsTheSameTo(true, DrillPvE))
			// Under an open damage window the next of the four tools, all of one potency, takes it, Drill too; against several
			// enemies it stays with Chain Saw and Excavator, which carry the guaranteed hit to all of them (concept 17, A1458).
			|| (DamageWindowOpen && NumberOfHostilesInMaxRange <= 1 && nextGCD.IsTheSameTo(true, DrillPvE))
			|| (!DrillPvE.EnoughLevel && nextGCD.IsTheSameTo(true, CleanShotPvE))
			|| (!CleanShotPvE.EnoughLevel && nextGCD.IsTheSameTo(false, HotShotPvE)));
		// Attempt to use Reassemble if it's ready
		if (isReassembleUsable)
		{
			if (ReassemblePvE.CanUse(out act, usedUp: true))
			{
				return true;
			}
		}

		// Start Ricochet/Gauss cooldowns rolling if they are not already
		if (!RicochetPvE.Cooldown.IsCoolingDown)
		{
			if (CheckmatePvE.EnoughLevel && CheckmatePvE.CanUse(out act))
			{
				return true;
			}
			if (!CheckmatePvE.EnoughLevel && RicochetPvE.CanUse(out act))
			{
				return true;
			}
		}
		if (!GaussRoundPvE.Cooldown.IsCoolingDown)
		{
			if (DoubleCheckPvE.EnoughLevel && DoubleCheckPvE.CanUse(out act))
			{
				return true;
			}
			if (!DoubleCheckPvE.EnoughLevel && GaussRoundPvE.CanUse(out act))
			{
				return true;
			}
		}

		if (IsBurst)
		{
			var bmrBlockBarrel = BMRDowntimeWithin(GCDTime(2));
			if (!bmrBlockBarrel && BarrelStabilizerPvE.CanUse(out act))
			{
				return true;
			}
		}

		var LowLevelHyperCheck = !AutoCrossbowPvE.EnoughLevel && SpreadShotPvE.CanUse(out _);
		var bmrBlockWildfire = BMRDowntimeWithin(10f);
		if (IsBurst && !bmrBlockWildfire)
		{
			if (FullMetalFieldPvE.EnoughLevel)
			{
				if (Heat >= 50 || HasHypercharged)
				{
					// Concept 14, "Maschinist", row "Wildfire im Zwei-Minuten-Fenster" (A957): late in the weave before
					// Full Metal Field, or - when Full Metal Field went while Wildfire was still in its last half
					// second - in the weave right after it, ahead of Hypercharge (The Balance: "Excavator > Full Metal
					// Field > (Hypercharge + Wildfire)"). Before, it then waited two minutes for the next Full Metal
					// Field.
					if (WeaponRemain < (GCDTime(1) / 2) && nextGCD.IsTheSameTo(false, FullMetalFieldPvE))
					{
						if (WildfirePvE.CanUse(out act))
						{
							if ((WildfirePvE.Target.Target.IsBossFromIcon() && WildfireBoss) || !WildfireBoss)
							{
								return true;
							}
						}
					}

					if (!IsOverheated && IsLastGCD(false, FullMetalFieldPvE) && WildfirePvE.CanUse(out act)
						&& (!WildfireBoss || WildfirePvE.Target.Target.IsBossFromIcon()))
					{
						return true;
					}

					// Concept 14, "Maschinist", row "Wildfire im Zwei-Minuten-Fenster" (A964): with no Full Metal Field
					// pending and Barrel Stabilizer not back within Wildfire's duration, Wildfire goes with the next
					// Overheat, once Hypercharge may (The Balance: "Not drifting ... Wildfire"). It waited for the next
					// Full Metal Field; a window without one carries the same six stacks.
					if (!IsOverheated && !HasFullMetalMachinist && CanLateWeave
						&& !WaitsFor(BarrelStabilizerPvE, notWithin: DefensiveValues.DurationOf(WildfirePvE.ID))
						&& ToolChargeSoon(out _) && WildfirePvE.CanUse(out act)
						&& (!WildfireBoss || WildfirePvE.Target.Target.IsBossFromIcon()))
					{
						return true;
					}
				}
			}
			if (!FullMetalFieldPvE.EnoughLevel)
			{
				if ((Heat >= 50 || HasHypercharged) && ToolChargeSoon(out _) && !LowLevelHyperCheck)
				{
					if (WeaponRemain < (GCDTime(1) / 2))
					{
						if (WildfirePvE.CanUse(out act))
						{
							if ((WildfirePvE.Target.Target.IsBossFromIcon() && WildfireBoss) || !WildfireBoss)
							{
								return true;
							}
						}
					}
				}
			}
		}

		if (UseQueen(out act, nextGCD))
		{
			return true;
		}

		// Heat is held for Wildfire (below) only where Wildfire will be cast: with "Only use Wildfire on
		// Boss targets" it never comes on anything else, and holding for it there only lets Heat run
		// over. The combo must still outlast the Overheat (Hypercharge's duration, from its effect text).
		if (WildfireBoss && !(AttackTarget?.IsBossFromIcon() ?? false) && !LowLevelHyperCheck && !HasReassembled
			&& !(LiveComboTime > 0f && LiveComboTime <= DefensiveValues.DurationOf(HyperchargePvE.ID))
			&& ToolChargeSoon(out act))
		{
			return true;
		}

		// Use Hypercharge if wildfire will not be up in 30 seconds or if you hit 100 heat
		if (!LowLevelHyperCheck && !HasReassembled && (!WaitsFor(WildfirePvE, inBurst: true, notWithin: 30) || (Heat == 100) || SavedForNothing(WildfirePvE)))
		{
			if (!(LiveComboTime <= 9f && LiveComboTime > 0f) && ToolChargeSoon(out act))
			{
				return true;
			}
		}

		// Decide which oGCD to use based on which has more RecastTimeElapsed
		var whichToUse = RicochetPvE.EnoughLevel switch
		{
			true when RicochetPvE.Cooldown.RecastTimeElapsed > GaussRoundPvE.Cooldown.RecastTimeElapsed => "Ricochet",
			true when GaussRoundPvE.Cooldown.RecastTimeElapsed > RicochetPvE.Cooldown.RecastTimeElapsed => "GaussRound",
			true => "Ricochet", // Default to Ricochet if equal
			_ => "GaussRound"
		};

		// Concept 01, "MCH" (A1336): a charge goes as soon as it is ready. Kept for the group's buffs it meets the next
		// Overheat full, and the recast Heat Blast and Blazing Shot take off both actions is lost - more than the buffs add.
		if (!FullMetalFieldPvE.EnoughLevel || (FullMetalFieldPvE.EnoughLevel && !nextGCD.IsTheSameTo(false, FullMetalFieldPvE)))
		{
			switch (whichToUse)
			{
				case "Ricochet":
				if (CheckmatePvE.EnoughLevel && CheckmatePvE.CanUse(out act, usedUp: true))
				{
					return true;
				}
				if (!CheckmatePvE.EnoughLevel && RicochetPvE.CanUse(out act, usedUp: true))
				{
					return true;
				}
				break;
				case "GaussRound":
				if (DoubleCheckPvE.EnoughLevel && DoubleCheckPvE.CanUse(out act, usedUp: true))
				{
					return true;
				}
				if (!DoubleCheckPvE.EnoughLevel && GaussRoundPvE.CanUse(out act, usedUp: true))
				{
					return true;
				}
				break;
			}
		}

		return base.AttackAbility(nextGCD, out act);
	}
	#endregion

	#region GCD Logic
	protected override bool GeneralGCD(out IAction? act)
	{
		// ensure combo is not broken, okay to drop during overheat
		if (IsLastComboAction(true, SlugShotPvE) && LiveComboTime >= GCDTime(1) && LiveComboTime <= GCDTime(2) && !IsOverheated)
		{
			// 3
			if (HeatedCleanShotPvE.EnoughLevel && HeatedCleanShotPvE.CanUse(out act))
			{
				return true;
			}
			if (!HeatedCleanShotPvE.EnoughLevel && CleanShotPvE.CanUse(out act))
			{
				return true;
			}
		}

		// ensure combo is not broken, okay to drop during overheat
		if (IsLastComboAction(true, SplitShotPvE) && LiveComboTime >= GCDTime(1) && LiveComboTime <= GCDTime(2) && !IsOverheated)
		{
			// 2
			if (HeatedSlugShotPvE.EnoughLevel && HeatedSlugShotPvE.CanUse(out act))
			{
				return true;
			}
			if (!HeatedSlugShotPvE.Info.EnoughLevelAndQuest() && SlugShotPvE.CanUse(out act))
			{
				return true;
			}
		}

		// Overheated AOE, where it out-damages Blazing Shot and the Double Check and Checkmate recast that brings
		if (AutoCrossbowPvE.CanUse(out act) && AutoCrossbowOutdamagesBlazingShot(AutoCrossbowPvE.Target.AffectedTargets.Length))
		{
			return true;
		}

		// Overheated ST
		if (BlazingShotPvE.EnoughLevel && BlazingShotPvE.CanUse(out act))
		{
			return true;
		}
		if (!BlazingShotPvE.EnoughLevel && HeatBlastPvE.CanUse(out act))
		{
			return true;
		}

		if (IsLastAction(false, HyperchargePvE) && HeatBlastPvE.Info.EnoughLevelAndQuest())
		{
			return base.GeneralGCD(out act);
		}

		// Drill AOE
		if ((BioMove || (!IsMoving && !BioMove)) && BioblasterPvE.CanUse(out act, usedUp: true))
		{
			return true;
		}

		// ST Big GCDs
		if (HotShotMasteryTrait.EnoughLevel && AirAnchorPvE.CanUse(out act))
		{
			return true;
		}

		// for opener: only use the first charge of Drill after AirAnchor when there are two
		if (DrillPvE.CanUse(out act, usedUp: false))
		{
			return true;
		}

		if (!HotShotMasteryTrait.EnoughLevel && HotShotPvE.CanUse(out act))
		{
			return true;
		}

		// use combo finisher asap
		if (ExcavatorPvE.CanUse(out act))
		{
			return true;
		}

		// ChainSaw is always used after Drill
		if (ChainSawPvE.CanUse(out act))
		{
			return true;
		}

		if (!AirAnchorPvE.CanUse(out _) && !ChainSawPvE.CanUse(out _) && !ExcavatorPvE.CanUse(out _) && !HasExcavatorReady
			&& !IsLastGCD(false, ChainSawPvE) && DrillPvE.Cooldown.CurrentCharges < 2 && (!WildfirePvE.Cooldown.IsCoolingDown || IsLastAction(false, WildfirePvE)))
		{
			if (FullMetalFieldPvE.CanUse(out act))
			{
				return true;
			}
		}

		if (DrillPvE.CanUse(out act, usedUp: true))
		{
			return true;
		}

		if (StatusHelper.PlayerWillStatusEnd(3, true, StatusID.FullMetalMachinist))
		{
			if (FullMetalFieldPvE.CanUse(out act))
			{
				return true;
			}
		}

		if (StatusHelper.PlayerWillStatusEnd(3, true, StatusID.ExcavatorReady))
		{
			if (ExcavatorPvE.CanUse(out act))
			{
				return true;
			}
		}

		// Flamethrower in place of the filler, on a pack that stands (A380)
		if (UseFlamethrower && FlamethrowerFits(wildfireHeld: WildfireBoss && !(AttackTarget?.IsBossFromIcon() ?? false))
			&& FlamethrowerPvE.CanUse(out act))
		{
			return true;
		}

		// 1 AOE
		if (!IsOverheated)
		{
			if (ScattergunPvE.EnoughLevel)
			{
				if (ScattergunPvE.CanUse(out act))
				{
					return true;
				}
			}
			if (!ScattergunPvE.EnoughLevel)
			{
				if (SpreadShotPvE.CanUse(out act))
				{
					return true;
				}
			}
		}

		// 3 ST
		if (HeatedCleanShotPvE.EnoughLevel && HeatedCleanShotPvE.CanUse(out act))
		{
			return true;
		}
		if (!HeatedCleanShotPvE.EnoughLevel && CleanShotPvE.CanUse(out act))
		{
			return true;
		}
		// 2 ST
		if (HeatedSlugShotPvE.EnoughLevel && HeatedSlugShotPvE.CanUse(out act))
		{
			return true;
		}
		if (!HeatedSlugShotPvE.Info.EnoughLevelAndQuest() && SlugShotPvE.CanUse(out act))
		{
			return true;
		}
		// 1 ST
		if (HeatedSplitShotPvE.EnoughLevel && HeatedSplitShotPvE.CanUse(out act))
		{
			return true;
		}
		if (!HeatedSplitShotPvE.Info.EnoughLevelAndQuest() && SplitShotPvE.CanUse(out act))
		{
			return true;
		}

		return base.GeneralGCD(out act);
	}
	#endregion

	#region Tracking Properties
	public override void DisplayRotationStatus()
	{
		ImGui.Text($"QueenStep: {_currentStep}");
		ImGui.Text($"Step Pair Found: {foundStepPair}");
	}
	#endregion

	// Logic for Hypercharge
	private bool ToolChargeSoon(out IAction? act)
	{
		var REST_TIME = 8f;
		if
			//Cannot AOE
			(!SpreadShotPvE.CanUse(out _)
			&&
			// AirAnchor Enough Level % AirAnchor 
			(WaitsFor(AirAnchorPvE, notWithin: REST_TIME)
			||
			// HotShot Charge Detection
			(!AirAnchorPvE.EnoughLevel && WaitsFor(HotShotPvE, notWithin: REST_TIME))
			||
			// Drill Charge Detection
			(Presses(DrillPvE) && DrillPvE.Cooldown.WillHaveXCharges(DrillPvE.Cooldown.MaxCharges, REST_TIME))
			||
			// Chainsaw Charge Detection
			WaitsFor(ChainSawPvE, notWithin: REST_TIME)))
		{
			act = null;
			return false;
		}
		else
		{
			return HyperchargePvE.CanUse(out act, skipTTKCheck: true);
		}
	}

	private readonly (byte from, byte to, int step)[] _stepPairs =
	[
		(0, 60, 0),
		(60, 90, 1),
		(90, 100, 2),
		(100, 50, 3),
		(50, 60, 4),
		(60, 100, 5),
		(100, 50, 6),
		(50, 70, 7),
		(70, 100, 8),
		(100, 50, 9),
		(50, 80, 10),
		(80, 100, 11),
		(100, 50, 12),
		(50, 60, 13)
	];

	private int _currentStep = 0; // Track the current step
	private bool foundStepPair = false;

	/// <summary>
	/// Checks if the current battery transition matches the current step only.
	/// </summary>
	private void UpdateFoundStepPair()
	{
		// Only check the current step
		if (_currentStep < _stepPairs.Length)
		{
			(var from, var to, var _) = _stepPairs[_currentStep];
			foundStepPair = (LastSummonBatteryPower == from && Battery == to);
		}
		else
		{
			foundStepPair = false;
		}
	}

	private bool _wasRobotActive = false;

	public void UpdateQueenStep()
	{
		// Advance once per summon; LastSummonBatteryPower can repeat between pulls.
		if (IsRobotActive && !_wasRobotActive)
		{
			AdvanceStep();
		}
		_wasRobotActive = IsRobotActive;
	}

	private void ResetQueenStep()
	{
		_currentStep = 0;
		foundStepPair = false;
		_wasRobotActive = IsRobotActive;
	}

	private void AdvanceStep()
	{
		_currentStep++;
	}
	private bool UseQueen(out IAction? act, IAction nextGCD)
	{
		act = null;
		if (!InCombat || IsRobotActive)
		{
			return false;
		}

		// Concept 01, "Die Königin auf einer fallenden Gruppe" (A591): once the Battery is seen to stay between fights,
		// the queen keeps her action's time-to-kill lock against the time until the pack falls, and waits out a
		// predicted pause within it - her Battery then pays in full in the next fight. While that is unknown, she comes
		// as before: a part beats none.
		var holdable = BatteryKeptBetweenFights;
		var deploy = AutomatonQueenPvE.EnoughLevel ? AutomatonQueenPvE : RookAutoturretPvE;
		if (holdable && BMRDowntimeWithin(deploy.Config.TimeToKill))
		{
			return false;
		}

		// Opener
		if (Battery == 60 && IsLastGCD(false, ExcavatorPvE) && CombatElapsedLess(15))
		{
			if (AutomatonQueenPvE.EnoughLevel && AutomatonQueenPvE.CanUse(out act, skipTTKCheck: !holdable))
			{
				return true;
			}

			if (!AutomatonQueenPvE.EnoughLevel && RookAutoturretPvE.CanUse(out act, skipTTKCheck: !holdable))
			{
				return true;
			}
		}

		// Only allow battery usage if the current transition matches the expected step
		if (foundStepPair)
		{
			if (AutomatonQueenPvE.EnoughLevel && AutomatonQueenPvE.CanUse(out act, skipTTKCheck: !holdable))
			{
				return true;
			}

			if (!AutomatonQueenPvE.EnoughLevel && RookAutoturretPvE.CanUse(out act, skipTTKCheck: !holdable))
			{
				return true;
			}
		}

		// overcap protection
		if ((nextGCD.IsTheSameTo(false, CleanShotPvE, HeatedCleanShotPvE) && Battery > 90)
			|| (nextGCD.IsTheSameTo(false, HotShotPvE, AirAnchorPvE, ChainSawPvE, ExcavatorPvE) && Battery > 80))
		{
			if (AutomatonQueenPvE.EnoughLevel && AutomatonQueenPvE.CanUse(out act, skipTTKCheck: !holdable))
			{
				return true;
			}

			if (!AutomatonQueenPvE.EnoughLevel && RookAutoturretPvE.CanUse(out act, skipTTKCheck: !holdable))
			{
				return true;
			}
		}
		return false;
	}
}