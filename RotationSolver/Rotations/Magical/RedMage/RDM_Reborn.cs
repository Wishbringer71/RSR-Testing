namespace RotationSolver.Rotations.Magical.RedMage;

[Rotation("Reborn", CombatType.PvE, GameVersion = "7.58", RotationType = RotationType.Reborn)]
[SourceCode(Path = "main/Rotations/Magical/RedMage/RDM_Reborn.cs")]

public sealed partial class RDM_Reborn : RedMageRotation
{
	#region Config Options
	[RotationConfig(CombatType.PvE, Name = "Use GCDs to heal. (Ignored if there are no healers alive in party, or while a party member is about to fall)",
		Tooltip = "In a fight: on, your GCD heals follow the healing thresholds. Off, they go only when no "
			+ "healer is alive.\nA member about to fall still gets your heal either way.")]
	public bool GCDHeal { get; set; } = false;

	[RotationConfig(CombatType.PvE, Name = "Attempt to pool Black and White Mana for burst (Experimental)")]
	public bool Pooling { get; set; } = false;

	// A damage dealer heals when it is needed and the healers are dead or cannot
	// keep up, and raises during the burst as the Summoner does - own damage is worth nothing when others die (A283).
	[RotationConfig(CombatType.PvE, Name = "Prevent healing during burst combos",
		Tooltip = "Holds Vercure while Manafication, Embolden or the melee combo and its finishers run - unless no "
			+ "healer in the party is alive, or a member is about to die because the healers do not keep up.\n"
			+ "In a fight: the burst goes on while the healers hold the party; when they are dead or falling behind, "
			+ "Vercure goes out in the burst as well.")]
	public bool PreventHeal { get; set; } = true;

	[RotationConfig(CombatType.PvE, Name = "Prevent raising during burst combos",
		Tooltip = "Holds Verraise while Manafication, Embolden or the melee combo and its finishers run.\n"
			+ "In a fight: on, a dead member waits until the burst is through; off, they are raised at once.")]
	public bool PreventRaising { get; set; } = false;

	// Swiftcast stays ready for the raise unless the player chooses otherwise (A503): damage comes far more often than a raise.
	[RotationConfig(CombatType.PvE, Name = "Use Swiftcast for damage",
		Tooltip = "In a fight, on: Swiftcast also turns a hard-cast Jolt into an instant Verthunder or Veraero; Verraise then waits "
			+ "for Dualcast while it recovers.\nOff: it stays ready for Verraise, once learned and with someone to raise, "
			+ "at the cost of a little damage.")]
	public bool SwiftcastDamage { get; set; } = false;

	[RotationConfig(CombatType.PvE, Name = "Use Vercure for Dualcast when out of combat.")]
	public bool UseVercure { get; set; } = false;

	[RotationConfig(CombatType.PvE, Name = "Cast Reprise when moving with no instacast.")]
	public bool RangedSwordplay { get; set; } = false;

	[RotationConfig(CombatType.PvE, Name = "Only use Embolden if in Melee range.")]
	public bool AnyonesMeleeRule { get; set; } = false;

	[RotationConfig(CombatType.PvE, Name = "Use Displacement after Engagement (use at own risk).")]
	public bool SuicideByDumber { get; set; } = false;

	[RotationConfig(CombatType.PvE, Name = "Allow the use of Corpsacorps while moving (use at own risk).")]
	public bool CorpsacorpsMove { get; set; } = false;
	#endregion

	#region Countdown Logic
	protected override IAction? CountDownAction(float remainTime)
	{
		if (remainTime < VeraeroPvE.Info.CastTime + CountDownAhead)
		{
			if (VeraeroPvE.CanUse(out var act, skipStatusProvideCheck: true))
			{
				return act;
			}
		}

		return base.CountDownAction(remainTime);
	}
	#endregion

	#region oGCD Logic
	[RotationDesc(ActionID.CorpsacorpsPvE)]
	protected override bool MoveForwardAbility(IAction nextGCD, out IAction? act)
	{
		if (CorpsacorpsPvE.CanUse(out act, usedUp: true))
		{
			return true;
		}

		return base.MoveForwardAbility(nextGCD, out act);
	}

	[RotationDesc(ActionID.DisplacementPvE)]
	protected override bool MoveBackAbility(IAction nextGCD, out IAction? act)
	{
		if (DisplacementPvE.CanUse(out act, usedUp: true))
		{
			return true;
		}

		return base.MoveBackAbility(nextGCD, out act);
	}

	[RotationDesc(ActionID.AddlePvE, ActionID.MagickBarrierPvE)]
	protected override bool DefenseAreaAbility(IAction nextGCD, out IAction? act)
	{
		if (UseAddle(out act))
		{
			return true;
		}

		if (MagickBarrierPvE.CanUse(out act))
		{
			return true;
		}

		return base.DefenseAreaAbility(nextGCD, out act);
	}

	protected override bool EmergencyAbility(IAction nextGCD, out IAction? act)
	{
		var AnyoneInMeleeRange = NumberOfHostilesInRangeOf(3) > 0;

		if ((HasEmbolden || EmboldenPvE.Cooldown.HasOneCharge || EmboldenPvE.Cooldown.WillHaveOneCharge(5f)) && !IsInMeleeCombo)
		{
			if (InCombat && HasHostilesInMaxRange && ManaficationPvE.CanUse(out act))
			{
				if (InCombat && HasHostilesInMaxRange && ManaficationPvE.CanUse(out act))
				{
					return true;
				}
			}
		}

		// Waiting for Embolden must not cost Manafication a use before the target dies - The Balance: "Align with Embolden
		// only if you're sure you won't lose a use" (concept 01, "Manafication wartet auf Embolden nur, wo das
		// keinen Einsatz kostet", A464). Only a use whose melee combo still lands before that counts.
		if (!HasEmbolden && !IsInMeleeCombo && HoldCostsFullUse(ManaficationPvE, EmboldenPvE.Cooldown.RecastTimeRemainOneCharge, ManaficationComboSeconds)
			&& InCombat && HasHostilesInMaxRange && ManaficationPvE.CanUse(out act))
		{
			return true;
		}

		if (!AnyonesMeleeRule)
		{
			if (IsBurst && InCombat && HasHostilesInRange && EmboldenPvE.CanUse(out act))
			{
				return true;
			}
		}
		else if (AnyonesMeleeRule)
		{
			if (IsBurst && InCombat && AnyoneInMeleeRange && EmboldenPvE.CanUse(out act))
			{
				return true;
			}
		}

		return base.EmergencyAbility(nextGCD, out act);
	}

	protected override bool AttackAbility(IAction nextGCD, out IAction? act)
	{
		var Meleecheck = nextGCD.IsTheSameTo(true, ActionID.RipostePvE, ActionID.ZwerchhauPvE, ActionID.RedoublementPvE, ActionID.MoulinetPvE, ActionID.ReprisePvE);

		act = null;

		//Swiftcast usage
		if (HasEmbolden || !WaitsFor(EmboldenPvE, inBurst: true, notWithin: 30))
		{
			// Only where Swiftcast is not held for Verraise, or the player chose it for damage (A503)
			if (SwiftcastForDamage && !HasAccelerate && !HasDualcast && !Meleecheck)
			{
				if (!CanVerFire && !CanVerStone && IsLastGCD(false, VerthunderPvE, VerthunderIiiPvE, VeraeroPvE, VeraeroIiiPvE))
				{
					if (SwiftcastPvE.CanUse(out act))
					{
						return true;
					}
				}
				if (!CanVerStone && nextGCD.IsTheSameTo(false, VeraeroPvE, VeraeroIiiPvE))
				{
					if (SwiftcastPvE.CanUse(out act))
					{
						return true;
					}
				}
				if (!CanVerFire && nextGCD.IsTheSameTo(false, VerthunderPvE, VerthunderIiiPvE))
				{
					if (SwiftcastPvE.CanUse(out act))
					{
						return true;
					}
				}
			}
		}

		if (AccelerationPvE.EnoughLevel && !Meleecheck)
		{
			if (!CanMagickedSwordplay && !CanGrandImpact && !HasManafication && InCombat && HasHostilesInRange)
			{
				if (!EnhancedAccelerationTrait.EnoughLevel)
				{
					if (AccelerationPvE.CanUse(out act))
					{
						return true;
					}
				}

				if (EnhancedAccelerationTrait.EnoughLevel && !EnhancedAccelerationIiTrait.EnoughLevel)
				{
					if (AccelerationPvE.CanUse(out act, usedUp: HasEmbolden || !Presses(EmboldenPvE, inBurst: true) || AccelerationPvE.Cooldown.WillHaveXChargesGCD(2, 1) || AccelerationPvE.Cooldown.CurrentCharges == 2))
					{
						return true;
					}
				}

				if (EnhancedAccelerationIiTrait.EnoughLevel)
				{
					if (AccelerationPvE.CanUse(out act, usedUp: HasEmbolden || !Presses(EmboldenPvE, inBurst: true) || AccelerationPvE.Cooldown.WillHaveXChargesGCD(2, 1) || AccelerationPvE.Cooldown.CurrentCharges == 2))
					{
						return true;
					}
				}
			}
		}

		if (FlechePvE.CanUse(out act))
		{
			return true;
		}

		if ((HasEmbolden || StatusHelper.PlayerWillStatusEndGCD(1, 0, true, StatusID.PrefulgenceReady)) && PrefulgencePvE.CanUse(out act))
		{
			return true;
		}

		if (ViceOfThornsPvE.CanUse(out act))
		{
			return true;
		}

		if (ContreSixtePvE.CanUse(out act))
		{
			return true;
		}

		if (SuicideByDumber && EngagementPvE.Cooldown.CurrentCharges == 1 && DisplacementPvE.CanUse(out act, usedUp: true))
		{
			return true;
		}

		if (EngagementPvE.CanUse(out act, usedUp: HasEmbolden || !Presses(EmboldenPvE, inBurst: true) || EngagementPvE.Cooldown.WillHaveXChargesGCD(2, 1)))
		{
			return true;
		}

		if ((!IsMoving || CorpsacorpsMove) && CorpsacorpsPvE.CanUse(out act, usedUp: HasEmbolden || !Presses(EmboldenPvE, inBurst: true) || CorpsacorpsPvE.Cooldown.WillHaveXChargesGCD(2, 1)))
		{
			return true;
		}

		return base.AttackAbility(nextGCD, out act);
	}

	#endregion

	#region GCD Logic
	[RotationDesc(ActionID.VercurePvE)]
	protected override bool HealSingleGCD(out IAction? act)
	{
		if (PreventHeal)
		{
			if (HasManafication || HasEmbolden || ManaStacks == 3 || CanMagickedSwordplay || CanGrandImpact
				|| ScorchPvE.CanUse(out _) || ResolutionPvE.CanUse(out _)
				|| IsLastComboAction(ActionID.RipostePvE, ActionID.EnchantedRipostePvE, ActionID.EnchantedRipostePvE_45960,
					ActionID.ZwerchhauPvE, ActionID.EnchantedZwerchhauPvE, ActionID.EnchantedZwerchhauPvE_45961))
			{
				// The burst holds the heal only while the healers hold the party (A283), figures only healing defeats included (A516).
				if (HoldPartyHeal(true, "Red Mage burst combo"))
				{
					return base.HealSingleGCD(out act);
				}
			}
		}

		if (VercurePvE.CanUse(out act, skipStatusProvideCheck: true))
		{
			return true;
		}

		return base.HealSingleGCD(out act);
	}

	[RotationDesc(ActionID.VerraisePvE)]
	protected override bool RaiseGCD(out IAction? act)
	{
		if (PreventRaising)
		{
			if (HasManafication || HasEmbolden || ManaStacks == 3 || CanMagickedSwordplay || CanGrandImpact
				|| ScorchPvE.CanUse(out _) || ResolutionPvE.CanUse(out _)
				|| IsLastComboAction(ActionID.RipostePvE, ActionID.EnchantedRipostePvE, ActionID.EnchantedRipostePvE_45960,
					ActionID.ZwerchhauPvE, ActionID.EnchantedZwerchhauPvE, ActionID.EnchantedZwerchhauPvE_45961))
			{
				return base.RaiseGCD(out act);
			}
		}

		// With "Raise with Swiftcast or Dualcast" off it is cast, as "Hard-cast raise" says (concept 11, A1630).
		if (VerraisePvE.CanUse(out act, skipStatusNeed: !Service.Config.RaisePlayerBySwift))
		{
			return true;
		}

		// Concept 11, "Wiederbelebung ohne Swiftcast" (A615): Verraise needs Swiftcast or Dualcast, which in a fight the next Jolt hands
		// out. With no enemy to cast it on - between pulls, the boss untargetable - no spell did, and the raise waited for
		// Swiftcast up to its whole recast. Vercure needs no enemy and brings Dualcast in one cast; on the player, who need
		// not be hurt. The raise path offers it where it would offer a hard cast, so the hard cast setting still decides.
		// Not below Verraise's own cost: Vercure then brings nobody back sooner and only takes its MP from the raise (A1790).
		if (!HasDualcast && !HasSwift && CurrentMp >= VerraisePvE.Info.MPNeed && !JoltPvE.CanUse(out _)
			&& VercurePvE.CanUse(out act, skipStatusProvideCheck: true, targetOverride: TargetType.Self))
		{
			return true;
		}

		return base.RaiseGCD(out act);
	}

	protected override bool GeneralGCD(out IAction? act)
	{
		if (ManaStacks == 3)
		{
			var diff = BlackMana - WhiteMana;
			var gap = Math.Abs(diff);

			var forceBalance = HasEmbolden || gap >= 19;

			if (forceBalance)
			{
				// Balance first
				if (diff > 0 && VerholyPvE.CanUse(out act))
				{
					return true;  // Black leads -> add White
				}

				if (diff < 0 && VerflarePvE.CanUse(out act))
				{
					return true; // White leads -> add Black
				}
			}
			else
			{
				// Slight imbalance: proc-aware preference to avoid overwriting existing procs
				if (CanVerFire && !CanVerStone && VerholyPvE.CanUse(out act))
				{
					return true;
				}

				if (CanVerStone && !CanVerFire && VerflarePvE.CanUse(out act))
				{
					return true;
				}
			}

			// Fallbacks
			if (diff > 0 && VerholyPvE.CanUse(out act))
			{
				return true;
			}

			if (diff < 0 && VerflarePvE.CanUse(out act))
			{
				return true;
			}

			if (VerholyPvE.CanUse(out act))
			{
				return true;
			}

			if (VerflarePvE.CanUse(out act))
			{
				return true;
			}
		}

		if (CanInstantCast || HasAccelerate)
		{
			if (EnhancedAccelerationIiTrait.EnoughLevel)
			{
				if (GrandImpactPvE.CanUse(out act, skipStatusProvideCheck: CanGrandImpact, skipCastingCheck: true))
				{
					return true;
				}
			}

			if (ImpactPvE.EnoughLevel)
			{
				if (ImpactPvE.CanUse(out act, skipCastingCheck: HasAccelerate))
				{
					return true;
				}
			}

			if (!ImpactPvE.EnoughLevel)
			{
				if (ScatterPvE.CanUse(out act))
				{
					return true;
				}
			}

			if (WhiteMana < BlackMana)
			{
				if (VeraeroIiiPvE.EnoughLevel && VeraeroIiiPvE.CanUse(out act, skipCastingCheck: HasAccelerate, usedUp: true) && BlackMana - WhiteMana != 6)
				{
					return true;
				}

				if (!VeraeroIiiPvE.EnoughLevel && VeraeroPvE.CanUse(out act, skipCastingCheck: HasAccelerate, usedUp: true) && BlackMana - WhiteMana != 6)
				{
					return true;
				}
			}

			if (BlackMana < WhiteMana)
			{
				if (VerthunderIiiPvE.EnoughLevel && VerthunderIiiPvE.CanUse(out act, skipCastingCheck: HasAccelerate, usedUp: true) && WhiteMana - BlackMana != 6)
				{
					return true;
				}

				if (!VerthunderIiiPvE.EnoughLevel && VerthunderPvE.CanUse(out act, skipCastingCheck: HasAccelerate, usedUp: true) && WhiteMana - BlackMana != 6)
				{
					return true;
				}
			}

			if (VerthunderIiiPvE.EnoughLevel && VerthunderIiiPvE.CanUse(out act, skipCastingCheck: HasAccelerate, usedUp: true))
			{
				return true;
			}

			if (!VerthunderIiiPvE.EnoughLevel && VerthunderPvE.CanUse(out act, skipCastingCheck: HasAccelerate, usedUp: true))
			{
				return true;
			}

			if (VeraeroIiiPvE.EnoughLevel && VeraeroIiiPvE.CanUse(out act, skipCastingCheck: HasAccelerate, usedUp: true))
			{
				return true;
			}

			if (!VeraeroIiiPvE.EnoughLevel && VeraeroPvE.CanUse(out act, skipCastingCheck: HasAccelerate, usedUp: true))
			{
				return true;
			}
		}

		// Hardcode Resolution & Scorch to avoid double melee without finishers
		if (ResolutionPvE.CanUse(out act, skipStatusProvideCheck: true))
		{
			return true;
		}

		if (ScorchPvE.CanUse(out act, skipStatusProvideCheck: true))
		{
			return true;
		}

		//Melee AOE combo
		if (EnchantedMoulinetTroisPvE.CanUse(out act, skipAoeCheck: true))
		{
			return true;
		}

		if (EnchantedMoulinetDeuxPvE.CanUse(out act, skipAoeCheck: true))
		{
			return true;
		}

		if (EnchantedRedoublementPvE_45962.CanUse(out act))
		{
			return true;
		}

		if (EnchantedRedoublementPvE.CanUse(out act))
		{
			return true;
		}

		if (EnchantedZwerchhauPvE_45961.CanUse(out act))
		{
			return true;
		}

		if (EnchantedZwerchhauPvE.CanUse(out act))
		{
			return true;
		}

		var EnoughMana = (!Pooling && EnoughManaComboNoPooling) || (Pooling && EnoughManaComboPooling);
		//Check if you can start melee combo
		if (EnoughMana)
		{
			if (!IsLastGCD(true, EnchantedMoulinetPvE) && EnchantedMoulinetPvE.CanUse(out act))
			{
				return true;
			}

			if (EnchantedRipostePvE.Config.IsEnabled && !IsLastGCD(true, EnchantedRipostePvE_45960) && ((HasEmbolden && CanMagickedSwordplay) || StatusHelper.PlayerWillStatusEndGCD(4, 0, true, StatusID.MagickedSwordplay)) && EnchantedRipostePvE_45960.CanUse(out act))
			{
				return true;
			}

			if (!IsLastGCD(true, EnchantedRipostePvE) && EnchantedRipostePvE.CanUse(out act))
			{
				return true;
			}
		}
		//Grand impact usage if not interrupting melee combo
		if (EnhancedAccelerationIiTrait.EnoughLevel)
		{
			if (GrandImpactPvE.CanUse(out act, skipStatusProvideCheck: CanGrandImpact, skipCastingCheck: true))
			{
				return true;
			}
		}

		if (ManaStacks == 3)
		{
			return base.GeneralGCD(out act);
		}

		//Reprise logic
		if (IsMoving && RangedSwordplay &&
			//Check to not use Reprise when player can do melee combo, to not break it
			ManaStacks == 0 && (BlackMana < 50 || WhiteMana < 50) &&
			 //Check if dualcast active
			 !HasDualcast &&
			 //Bunch of checks if anything else can be used instead of Reprise
			 !AccelerationPvE.CanUse(out _) &&
			 !HasAccelerate &&
			 // A Swiftcast held for Verraise is no instant cast for damage (A503)
			 !(SwiftcastForDamage && SwiftcastPvE.CanUse(out _)) &&
			 !HasSwift &&
			 !GrandImpactPvE.CanUse(out _) &&
			 !CanGrandImpact &&
			 //If nothing else to use and player moving - fire reprise.
			 EnchantedReprisePvE.CanUse(out act))
		{
			return true;
		}

		if (WhiteMana < BlackMana)
		{
			if (VeraeroIiPvE.CanUse(out act))
			{
				return true;
			}
		}
		if (WhiteMana >= BlackMana)
		{
			if (VerthunderIiPvE.CanUse(out act))
			{
				return true;
			}
		}

		// Single Target
		if (VerstonePvE.EnoughLevel)
		{
			if (CanVerBoth && !CanInstantCast)
			{
				switch (VerEndsFirst)
				{
					case "VerFire":
					if (VerfirePvE.CanUse(out act))
					{
						return true;
					}

					break;
					case "VerStone":
					if (VerstonePvE.CanUse(out act))
					{
						return true;
					}

					break;
					case "Equal":
					if (WhiteMana < BlackMana)
					{
						if (VerstonePvE.CanUse(out act))
						{
							return true;
						}
					}
					if (WhiteMana >= BlackMana)
					{
						if (VerfirePvE.CanUse(out act))
						{
							return true;
						}
					}
					break;
				}
			}
			if (!CanVerBoth)
			{
				if (VerfirePvE.CanUse(out act))
				{
					return true;
				}

				if (VerstonePvE.CanUse(out act))
				{
					return true;
				}
			}
		}
		if (!VerstonePvE.EnoughLevel && VerfirePvE.CanUse(out act))
		{
			return true;
		}

		if (!CanInstantCast && !CanVerEither)
		{
			if (WhiteMana < BlackMana)
			{
				if (VeraeroIiPvE.CanUse(out act))
				{
					return true;
				}
			}
			if (WhiteMana >= BlackMana)
			{
				if (VerthunderIiPvE.CanUse(out act))
				{
					return true;
				}
			}
			if (JoltPvE.CanUse(out act))
			{
				return true;
			}
		}

		if (UseVercure && !InCombat && !HasDualcast && VercurePvE.CanUse(out act))
		{
			return true;
		}

		if (CanInstantCast && CanVerBoth)
		{
			switch (VerEndsFirst)
			{
				case "VerFire":
				if (VerfirePvE.CanUse(out act))
				{
					return true;
				}

				break;
				case "VerStone":
				if (VerstonePvE.CanUse(out act))
				{
					return true;
				}

				break;
				case "Equal":
				if (WhiteMana < BlackMana)
				{
					if (VerstonePvE.CanUse(out act))
					{
						return true;
					}
				}
				if (WhiteMana >= BlackMana)
				{
					if (VerfirePvE.CanUse(out act))
					{
						return true;
					}
				}
				break;
			}
		}

		return base.GeneralGCD(out act);
	}
	#endregion

}
