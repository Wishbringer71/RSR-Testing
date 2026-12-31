# Rotations.Magical.RedMage

<!-- Written by function_docs.py; changes here are overwritten. -->

Basisklasse des Jobs Red Mage mit seinen Aktionen und die Rotationen für ihn.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

## BeirutaRDM

Rotation "BeirutaRDM". (abgeleitet)

[BeirutaRDM.cs](../../RotationSolver/Rotations/Magical/RedMage/BeirutaRDM.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AccelerateEndingSoon | = Player != null && HasAccelerate && StatusHelper.PlayerWillStatusEndGCD(2, 0, true, StatusID.Acceleration) | abgeleitet |
| AttackAbility(IAction, out IAction?) | Asks in this order: SwiftcastPvE, UseBurstMedicine(), FlechePvE, AccelerationPvE, SwiftcastPvE, AccelerationPvE, SwiftcastPvE, FlechePvE, ContreSixtePvE, AccelerationPvE, SwiftcastPvE, PrefulgencePvE, ViceOfThornsPvE, PrefulgencePvE … | abgeleitet |
| CanContinueTrackedMeleeCombo(out IAction?) | Asks in this order: ScorchPvE, ResolutionPvE, EnchantedMoulinetTroisPvE, EnchantedMoulinetDeuxPvE, EnchantedRedoublementPvE\_45962, EnchantedRedoublementPvE, EnchantedZwerchhauPvE\_45961, EnchantedZwerchhauPvE. | abgeleitet |
| CanHealSingleSpell | Allows single-target GCD heals only with the GCD-heal option on or when no healer in the party is alive, on top of the base conditions. | beschrieben |
| CanHoldOrWaitForMeleeRange() | True for up to 2 seconds after the player is found with no enemy within 3 yalms, so the combo waits for him to return. Starts and resets its own timer; always false with the hold option off or an enemy in range. | beschrieben |
| CanRescueMovementWithOgcd(bool, bool, bool, out IAction?) | Asks in this order: AccelerationPvE, SwiftcastPvE. | abgeleitet |
| CanUseAccelerationForWindowAlignment(bool, bool) | = AccelerationPvE.EnoughLevel && !blockAccel && !HasAccelerate && !CanGrandImpact && !blockInstantOgcds | abgeleitet |
| CanUseManaficationNow(bool) | True when Manafication fits the burst: in combat after the opening window, burst on, an enemy in maximum range, no combo or finisher running, and Embolden active or ready within 5 seconds. | beschrieben |
| CountDownAction(float) | Casts Verthunder at once whenever Dualcast is up, whatever time is left on the countdown; otherwise hardcasts Veraero so that it lands at the pull. | beschrieben |
| DefenseAreaAbility(IAction, out IAction?) | Asks in this order: AddlePvE, MagickBarrierPvE, base.DefenseAreaAbility(). | abgeleitet |
| DesiredMeleeTrackForCurrentState() | = IsMeleeAoeDesired() ? MeleeComboTrack.AoE : MeleeComboTrack.SingleTarget | abgeleitet |
| DisplayRotationStatus() | Draws the live combo state in the status tab: adjusted melee action ids, mana stacks, CanUse of the melee follow-ups, enemy counts per AoE spell, seconds until Embolden and the pooling and gating flags. | beschrieben |
| DrawStatus(string, object) | = ImGui.Text($"{label}: {value}") | abgeleitet |
| EmboldenRem() | = !EmboldenPvE.EnoughLevel ? -1f : EstimateRemainingSeconds(EmboldenPvE.Cooldown, 60f, 0.5f) | abgeleitet |
| EmergencyAbility(IAction, out IAction?) | Asks in this order: SwiftcastPvE, UseBurstMedicine(), EmboldenPvE, ManaficationPvE, base.EmergencyAbility(). | abgeleitet |
| EstimateRemainingSeconds(dynamic, float, float) | Returns the seconds, counted from the end of the running GCD and rounded up to stepSeconds, until the cooldown has a charge; 0 when one is ready, -1 when none returns within maxProbeSeconds. | beschrieben |
| GeneralAbility(IAction, out IAction?) | Asks in this order: UseBurstMedicine(), base.GeneralAbility(). | abgeleitet |
| GeneralGCD(out IAction?) | Asks in this order: TryFinisherGCD(), TryOpenerGCD(), TryContinueComboGCD(), TryStartComboGCD(), TryRepriseGCD(), TryGrandImpactGCD(), TryLongCastTwoGCD(), TryProcGCD(), TryFallbackGCD(), base.GeneralGCD(). | abgeleitet |
| GetTargetAoeCount(IBaseAction) | Returns the most enemies one cast of the action could hit, trying every visible enemy in range as the centre and counting those whose hitbox its effect radius reaches. 0 when there is none; costs a pairwise pass over all enemies. | beschrieben |
| HasAnyInstantTool | = HasSwift \|\| HasDualcast \|\| HasAccelerate \|\| (!IsOpenForGrandImpact && CanGrandImpact) | abgeleitet |
| HasInstantBuffToSpend | = HasDualcast \|\| HasSwift \|\| ((IsOpen \|\| IsZeroGcdFirst5s) && HasAccelerate) | abgeleitet |
| HasValidTarget | = InCombat && HasHostilesInMaxRange | abgeleitet |
| HealSingleGCD(out IAction?) | Asks in this order: base.HealSingleGCD(), VercurePvE, base.HealSingleGCD(). | abgeleitet |
| InCombatWithTarget | = InCombat && (HasHostilesInRange \|\| HasHostilesInMaxRange) | abgeleitet |
| InFinisherChain() | = ManaStacks == 3 \|\| IsLastGCD(ActionID.VerholyPvE, ActionID.VerflarePvE, ActionID.ScorchPvE) \|\| ScorchPvE.CanUse(out \_) \|\| ResolutionPvE.CanUse(out \_) | abgeleitet |
| InMeleeRange3 | = NumberOfHostilesInRangeOf(3) \> 0 | abgeleitet |
| IsAnyMeleeComboInProgress() | = IsInMeleeCombo \|\| IsLastSTComboStep() \|\| IsLastAoEComboStep() | abgeleitet |
| IsBurstLocked | = IsAnyMeleeComboInProgress() \|\| InFinisherChain() \|\| ManaStacks == 3 | abgeleitet |
| IsImpactAoeDesired(int) | = IsTargetAoeAtLeast(ImpactPvE, threshold) | abgeleitet |
| IsLastAoEComboStep() | = IsLastGCD(false, EnchantedMoulinetPvE, EnchantedMoulinetDeuxPvE, EnchantedMoulinetTroisPvE) | abgeleitet |
| IsLastSTComboStep() | True when the last GCD was Enchanted Riposte, Zwerchhau or Redoublement, in either the normal or the Manafication ranged version. Redoublement as the combo's last step counts too. | beschrieben |
| IsMeleeAoeDesired() | = IsTargetAoeAtLeast(EnchantedMoulinetPvE, DefaultAoeThreshold) | abgeleitet |
| IsMeleeCommitWindow(float) | = IsPoolingWindow(embRem) && !ShouldGateMeleeStarterAndManafication(embRem) | abgeleitet |
| IsOpen | = InCombat && CombatTime \< OpenWindowSeconds | abgeleitet |
| IsOpenForGrandImpact | = InCombat && CombatTime \< (OpenWindowSeconds + GrandImpactExtraDelaySeconds) | abgeleitet |
| IsPoolingWindow(float) | = Pooling && InCombat && EmboldenPvE.EnoughLevel && !HasEmbolden && embRem \>= 0f && embRem \<= PoolStartBeforeEmbolden | abgeleitet |
| IsSpellAoeDesired() | = IsTargetAoeAtLeast(VeraeroIiPvE, DefaultAoeThreshold) \|\| IsTargetAoeAtLeast(VerthunderIiPvE, DefaultAoeThreshold) | abgeleitet |
| IsTargetAoeAtLeast(IBaseAction, int) | = GetTargetAoeCount(action) \>= threshold | abgeleitet |
| IsUnsafeForManafication() | True right after any enchanted melee step, Verholy, Verflare or Scorch, or while Scorch or Resolution can be used, when Manafication would disturb the running combo. | beschrieben |
| IsZeroGcdFirst5s | = OpenWindow == OpenWindowGcd.ZeroGcd && InCombat && CombatTime \< 5f | abgeleitet |
| IsZeroGcdManaficationLock | = OpenWindow == OpenWindowGcd.ZeroGcd && InCombat && CombatTime \< 5f | abgeleitet |
| MoveBackAbility(IAction, out IAction?) | Asks in this order: DisplacementPvE, base.MoveBackAbility(). | abgeleitet |
| MoveForwardAbility(IAction, out IAction?) | Asks in this order: CorpsacorpsPvE, base.MoveForwardAbility(). | abgeleitet |
| MoveThresholdMet | = MovingTime \> MovementTimeThreshold | abgeleitet |
| MoveThresholdMetForReprise | = MovingTime \> MovementTimeThreshold | abgeleitet |
| MoveThresholdMetForRescue | = MovingTime \> MovementTimeThreshold | abgeleitet |
| NearManaCap | = (BlackMana \>= DumpCapHigh && WhiteMana \>= DumpCapLow) \|\| (WhiteMana \>= DumpCapHigh && BlackMana \>= DumpCapLow) | abgeleitet |
| NearPoolingCap | = (BlackMana \>= PoolCapHigh && WhiteMana \>= PoolCapLow) \|\| (WhiteMana \>= PoolCapHigh && BlackMana \>= PoolCapLow) | abgeleitet |
| NeedsMovementRescue(bool, bool) | = HasValidTarget && (MoveThresholdMetForRescue \|\| (IsOpen && !nextIsInstant)) && !nextIsInstant && !meleeCheck && !IsAnyMeleeComboInProgress() | abgeleitet |
| NextGcdIsAnyMeleeStep(IAction) | True when the planned GCD is a plain or enchanted sword action: Riposte, Zwerchhau, Redoublement, any Moulinet step or Reprise. Verholy, Verflare, Scorch and Resolution do not count. | beschrieben |
| NextGcdIsBlockedForInstants(IAction) | True when the planned GCD is an enchanted melee step, Enchanted Reprise, Verholy, Verflare, Scorch or Resolution, so Swiftcast and Acceleration would be wasted before it. | beschrieben |
| OpenWindowSeconds | = OpenWindow switch { OpenWindowGcd.ZeroGcd =\> 0f, OpenWindowGcd.OneGcd =\> 2.2f, \_ =\> 5.5f, } | abgeleitet |
| RaiseGCD(out IAction?) | Asks in this order: base.RaiseGCD(), VerraisePvE, base.RaiseGCD(). | abgeleitet |
| RegisterMeleeStarter(MeleeComboTrack, float) | Records that a melee combo starts on the given track, and switches the commit lock on when the start falls into the open part of the Embolden pooling window. Called when the starter is chosen, not when it has been cast. | beschrieben |
| ShouldBlockUtilityCast() | True during burst combos: under Manafication or Embolden, at 3 mana stacks, with Magicked Swordplay, Grand Impact, Scorch or Resolution available, or after Riposte or Zwerchhau. | beschrieben |
| ShouldGateMeleeStarterAndManafication(float) | True while a new melee combo and Manafication wait for Embolden in the pooling window. False under Embolden, with the commit lock on, a few seconds before Embolden, or earlier when the triple-combo option is on and its mana was reached. | beschrieben |
| ShouldHighManaDumpWithEnchantedReprise() | True when mana is close to the cap, no enemy is within 3 yalms, and neither a melee combo, finisher, mana stack, Magicked Swordplay nor the Embolden gate stands in the way, so Enchanted Reprise may spend it. | beschrieben |
| ShouldSpendAccelerationOnTwoTargetSpell(bool, bool) | True when Acceleration may go into the two-target Impact: it is active, no melee combo or finisher runs, and not both Verfire and Verstone are ready, or they are but the player has been moving long enough with no other instant. | beschrieben |
| ShouldUseAccelerationForMovement(bool, bool) | = AccelerationPvE.EnoughLevel && !blockAccel && !blockInstantOgcds && !HasSwift && !CanGrandImpact | abgeleitet |
| ShouldUseFallbackAoeSpells() | = IsSpellAoeDesired() | abgeleitet |
| ShouldUseImpactAsAccelExpirySaver() | = IsImpactAoeDesired(ImpactLowThreshold) | abgeleitet |
| ShouldUseImpactAtThreeTargets() | = IsImpactAoeDesired(DefaultAoeThreshold) | abgeleitet |
| ShouldUseImpactAtTwoTargets() | = IsImpactAoeDesired(ImpactLowThreshold) | abgeleitet |
| ShouldUseImpactInOpener() | = IsImpactAoeDesired(HasAccelerate ? ImpactLowThreshold : DefaultAoeThreshold) | abgeleitet |
| ShouldUseSwiftForMovement(bool) | = !blockSwift | abgeleitet |
| TryContinueComboGCD(out IAction?) | Asks in this order: CanContinueTrackedMeleeCombo(). | abgeleitet |
| TryFallbackGCD(out IAction?) | Asks in this order: VeraeroIiPvE, VerthunderIiPvE, VeraeroIiPvE, JoltPvE, VercurePvE. | abgeleitet |
| TryFinisherGCD(out IAction?) | Asks in this order: ResolutionPvE, ScorchPvE, VerholyPvE, VerflarePvE, VerholyPvE, VerflarePvE, VerholyPvE, VerflarePvE, VerholyPvE, VerflarePvE, VerholyPvE, VerflarePvE. | abgeleitet |
| TryGrandImpactGCD(out IAction?) | Asks in this order: GrandImpactPvE. | abgeleitet |
| TryLongCastTwoGCD(out IAction?) | Asks in this order: ImpactPvE, TrySelectTwoAimingGap11(), ScatterPvE, TrySelectTwoAimingGap11(), EnchantedReprisePvE, ImpactPvE, TrySelectTwoAimingGap11(), ImpactPvE, TrySelectTwoAimingGap11(). | abgeleitet |
| TryOpenerGCD(out IAction?) | Asks in this order: ImpactPvE, TryUse(). | abgeleitet |
| TryProcGCD(out IAction?) | Asks in this order: VerfirePvE, VerstonePvE, VerfirePvE, VerstonePvE, VerfirePvE, VerstonePvE, VerfirePvE, VerstonePvE, VerfirePvE, VerstonePvE, VerfirePvE. | abgeleitet |
| TryRepriseGCD(out IAction?) | Asks in this order: EnchantedReprisePvE, CanRescueMovementWithOgcd(), EnchantedReprisePvE. | abgeleitet |
| TrySelectTwoAimingGap11(out IAction?) | Asks in this order: TryUseAeroPair(), TryUseThunderPair(), TryUseAeroPair(), TryUseThunderPair(), TryUseAeroPair(), TryUseThunderPair(), TryUseAeroPair(), TryUseThunderPair(), TryUseAeroPair(), TryUseThunderPair(), TryUseAeroPair() … | abgeleitet |
| TryStartComboGCD(out IAction?, float) | Asks in this order: ResolutionPvE, ScorchPvE, TryStartTrackedMeleeStarter(). | abgeleitet |
| TryStartTrackedMeleeStarter(MeleeComboTrack, out IAction?, float) | Asks in this order: EnchantedMoulinetPvE, EnchantedRipostePvE, EnchantedRipostePvE\_45960. | abgeleitet |
| TryUse(out IAction?, IBaseAction\[\]) | Asks in this order: a. | abgeleitet |
| TryUseAeroPair(out IAction?, bool) | Asks in this order: TryUseSkipStatus(), TryUse(). | abgeleitet |
| TryUseSkipStatus(out IAction?, IBaseAction\[\]) | Asks in this order: a. | abgeleitet |
| TryUseThunderPair(out IAction?, bool) | Asks in this order: TryUseSkipStatus(), TryUse(). | abgeleitet |
| UpdateActiveMeleeTrack() | Sets \_activeMeleeTrack to single target or AoE from the last melee GCD, else from whichever follow-up can be used (AoE first). Clears it in the finisher chain, at 3 mana stacks or when no combo is running. | beschrieben |
| UpdateMeleeCommitLock() | Releases the melee commit lock after Embolden has been seen on the player and then ended. While the lock is on without Embolden ever appearing it stays on; nothing here sets it. | beschrieben |
| UpdateTripleComboReached(float) | Latches \_tripleComboReached once both manas reach the triple-combo amount inside the Embolden pooling window, and clears it as soon as that window is not open. embRem is the seconds until Embolden. | beschrieben |
| WantsInstantForOgcdWindow(IAction, bool, bool, bool) | True when Fleche or Contre Sixte comes back within 2 seconds after this GCD and the next GCD is a hardcast outside any melee combo, so an instant cast is worth making room for the weave. | beschrieben |

## BeirutaRDM.MeleeComboTrack

One of None, SingleTarget, AoE. (abgeleitet)

[BeirutaRDM.cs](../../RotationSolver/Rotations/Magical/RedMage/BeirutaRDM.cs)

## BeirutaRDM.OpenWindowGcd

One of ZeroGcd, OneGcd, TwoGcd. (abgeleitet)

[BeirutaRDM.cs](../../RotationSolver/Rotations/Magical/RedMage/BeirutaRDM.cs)

## RDM_DefaultPvP

Rotation "Default PVP". (abgeleitet)

[RDM_Default.PVP.cs](../../RotationSolver/Rotations/Magical/RedMage/RDM_Default.PVP.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AttackAbility(IAction, out IAction?) | Asks in this order: RustPvP, PhantomDartPvP, ViceOfThornsPvP, CorpsacorpsPvP, EmboldenPvP, base.AttackAbility(). | abgeleitet |
| DefenseSingleAbility(IAction, out IAction?) | Asks in this order: FortePvP, base.DefenseSingleAbility(). | abgeleitet |
| GeneralGCD(out IAction?) | Asks in this order: CometPvP, PrefulgencePvP, ResolutionPvP, ScorchPvP, EnchantedRedoublementPvP, EnchantedZwerchhauPvP, EnchantedRipostePvP, GrandImpactPvP, JoltIiiPvP, base.GeneralGCD(). | abgeleitet |

## RDM_Reborn

Rotation "Reborn". (abgeleitet)

[RDM_Reborn.Universal.cs](../../RotationSolver/Rotations/Magical/RedMage/RDM_Reborn.Universal.cs) · [RDM_Reborn.cs](../../RotationSolver/Rotations/Magical/RedMage/RDM_Reborn.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AttackAbility(IAction, out IAction?) | Asks in this order: SwiftcastPvE, AccelerationPvE, FlechePvE, PrefulgencePvE, ViceOfThornsPvE, ContreSixtePvE, DisplacementPvE, EngagementPvE, CorpsacorpsPvE, base.AttackAbility(). | abgeleitet |
| BurstMedicineWindow | = HasEmbolden | abgeleitet |
| CanHealSingleSpell | = base.CanHealSingleSpell && GcdHealsAllowed(GCDHeal) | abgeleitet |
| CountDownAction(float) | Returns Veraero once the countdown is down to its cast time plus lead; before that, or when it cannot be cast, the base's choice. | beschrieben |
| DefenseAreaAbility(IAction, out IAction?) | Asks in this order: UseAddle(), MagickBarrierPvE, base.DefenseAreaAbility(). | abgeleitet |
| DefenseSingleAbility(IAction, out IAction?) | Asks in this order: UseAddle(), base.DefenseSingleAbility(). | abgeleitet |
| EmergencyAbility(IAction, out IAction?) | Asks in this order: ManaficationPvE, EmboldenPvE, base.EmergencyAbility(). | abgeleitet |
| GeneralGCD(out IAction?) | Asks in this order: VerholyPvE, VerflarePvE, VerholyPvE, VerflarePvE, VerholyPvE, VerflarePvE, VerholyPvE, VerflarePvE, GrandImpactPvE, ImpactPvE, ScatterPvE, VeraeroIiiPvE, VeraeroPvE, VerthunderIiiPvE, VerthunderPvE, VerthunderIiiPvE … | abgeleitet |
| HealSingleGCD(out IAction?) | Asks in this order: ScorchPvE, ResolutionPvE, base.HealSingleGCD(), VercurePvE, base.HealSingleGCD(). | abgeleitet |
| MoveBackAbility(IAction, out IAction?) | Asks in this order: DisplacementPvE, base.MoveBackAbility(). | abgeleitet |
| MoveForwardAbility(IAction, out IAction?) | Asks in this order: CorpsacorpsPvE, base.MoveForwardAbility(). | abgeleitet |
| RaiseGCD(out IAction?) | Asks in this order: ScorchPvE, ResolutionPvE, base.RaiseGCD(), VerraisePvE, JoltPvE, VercurePvE, base.RaiseGCD(). | abgeleitet |
| SwiftcastForDamage | = (SwiftcastDamage && !SwiftcastWaitsForRaise) \|\| base.SwiftcastForDamage | abgeleitet |

## RedMageRotation

Base of the Red Mage rotations: exposes both mana gauges, mana stacks and own statuses, names Verraise as the resurrection, works out the mana wanted for the melee combo, and sets the use conditions of the Red Mage actions. (beschrieben)

[RedMageRotation.Mana.cs](../../RotationSolver/Rotations/Magical/RedMage/RedMageRotation.Mana.cs) · [RedMageRotation.PvP.cs](../../RotationSolver/Rotations/Magical/RedMage/RedMageRotation.PvP.cs) · [RedMageRotation.cs](../../RotationSolver/Rotations/Magical/RedMage/RedMageRotation.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| BlackMana | = JobGauge.BlackMana | abgeleitet |
| BlackWhiteEqual | = WhiteMana == BlackMana | abgeleitet |
| CanGrandImpact | = StatusHelper.PlayerHasStatus(true, StatusID.GrandImpactReady) | abgeleitet |
| CanInstantCast | = HasSwift | abgeleitet |
| CanMagickedSwordplay | = StatusHelper.PlayerHasStatus(true, StatusID.MagickedSwordplay) | abgeleitet |
| CanPrefulgence | = StatusHelper.PlayerHasStatus(true, StatusID.PrefulgenceReady) | abgeleitet |
| CanUseFlare | = MoreBlackMana && JobGauge.BlackMana - JobGauge.WhiteMana \< 18 | abgeleitet |
| CanUseHoly | = MoreWhiteMana && JobGauge.WhiteMana - JobGauge.BlackMana \< 18 | abgeleitet |
| CanVerBoth | = CanVerStone && CanVerFire | abgeleitet |
| CanVerEither | = CanVerFire \|\| CanVerStone | abgeleitet |
| CanVerFire | = StatusHelper.PlayerHasStatus(true, StatusID.VerfireReady) | abgeleitet |
| CanVerStone | = StatusHelper.PlayerHasStatus(true, StatusID.VerstoneReady) | abgeleitet |
| DisplayBaseStatus() | Draws both mana gauges, mana stacks, Embolden's cooldown and the mana thresholds of the melee combo as ImGui text. | beschrieben |
| EnoughManaComboNoPooling | True while Magicked Swordplay is up or both gauges reach ManaNeededNoPooling, one threshold for both colours: the cost of the combo, more while Embolden is still to come. | beschrieben |
| EnoughManaComboPooling | Enough mana for starting melee, respecting asymmetric pooling. | 1× bestätigt |
| HasAccelerate | = StatusHelper.PlayerHasStatus(true, StatusID.Acceleration) | abgeleitet |
| HasDualcast | = StatusHelper.PlayerHasStatus(true, StatusID.Dualcast) | abgeleitet |
| HasEmbolden | = StatusHelper.PlayerHasStatus(true, StatusID.Embolden) | abgeleitet |
| HasEmbolden2 | = StatusHelper.PlayerHasStatus(true, StatusID.Embolden\_1297) | abgeleitet |
| HasEnoughManaFor1Combo | = BlackMana \>= 20 && WhiteMana \>= 20 | abgeleitet |
| HasEnoughManaFor23Combo | = BlackMana \>= 15 && WhiteMana \>= 15 | abgeleitet |
| HasEnoughManaFor4Combo | = BlackMana \>= 5 && WhiteMana \>= 5 | abgeleitet |
| HasManafication | = StatusHelper.PlayerHasStatus(true, StatusID.Manafication) | abgeleitet |
| HasThornedFlourish | = StatusHelper.PlayerHasStatus(true, StatusID.ThornedFlourish) | abgeleitet |
| IsInMeleeCombo | True when the last combo action still has a follow-up at this level: Zwerchhau and Redoublement also need the mana or Magicked Swordplay, then Verholy or Verflare, Scorch and Resolution. | beschrieben |
| ManaHeldForEmbolden(int) | The mana the combo waits for before Embolden (concept 01, "Mana vor Embolden", A1478): it goes once both gauges would run over until Embolden returns, at its cost at the earliest. | 1× bestätigt |
| ManaNeeded() | Backward-compatible aggregate for callers that still use a single threshold. Returns the max of both per-color needs to remain conservative. | 1× bestätigt |
| ManaNeededBlack() | Black mana counterpart for asymmetric pooling. | **verlässlich** |
| ManaNeededNoPooling() | Returns the mana per color from which the melee combo goes: its cost at the current level, or more while Embolden is still to come, up to the point where both gauges would overflow before it returns. | beschrieben |
| ManaNeededWhite() | Returns the white mana asked for before the melee combo: 20 before Zwerchhau, 35 before Redoublement, 50 before Embolden. | beschrieben |
| ManaStacks | = JobGauge.ManaStacks | abgeleitet |
| ManaStacksMaxed | = JobGauge.ManaStacks == 3 | abgeleitet |
| MedicineType | = MedicineType.Intelligence | abgeleitet |
| ModifyAccelerationPvE(ref ActionSetting) | Settings of the action AccelerationPvE: sets StatusProvide. | abgeleitet |
| ModifyContreSixtePvE(ref ActionSetting) | Settings of the action ContreSixtePvE: sets CreateConfig. | abgeleitet |
| ModifyCorpsacorpsPvE(ref ActionSetting) | Settings of the action CorpsacorpsPvE: sets SpecialType, IsFriendly, TargetType. | abgeleitet |
| ModifyCorpsacorpsPvP(ref ActionSetting) | Settings of the action CorpsacorpsPvP: sets TargetStatusProvide, SpecialType, CanTarget. | abgeleitet |
| ModifyDisplacementPvE(ref ActionSetting) | Settings of the action DisplacementPvE: sets SpecialType, BackstepDistance. | abgeleitet |
| ModifyDisplacementPvP(ref ActionSetting) | Settings of the action DisplacementPvP: sets StatusProvide, SpecialType, BackstepDistance. | abgeleitet |
| ModifyEmboldenPvE(ref ActionSetting) | Settings of the action EmboldenPvE: sets StatusProvide, StatusFromSelf, TargetType, CreateConfig. | abgeleitet |
| ModifyEmboldenPvP(ref ActionSetting) | Settings of the action EmboldenPvP: sets StatusProvide, CreateConfig. | abgeleitet |
| ModifyEnchantedMoulinetDeuxPvE(ref ActionSetting) | Settings of the action EnchantedMoulinetDeuxPvE: sets ActionCheck, ComboIds, CreateConfig. | abgeleitet |
| ModifyEnchantedMoulinetPvE(ref ActionSetting) | Settings of the action EnchantedMoulinetPvE: sets ActionCheck. | abgeleitet |
| ModifyEnchantedMoulinetTroisPvE(ref ActionSetting) | Settings of the action EnchantedMoulinetTroisPvE: sets ActionCheck, ComboIds, CreateConfig. | abgeleitet |
| ModifyEnchantedRedoublementPvE(ref ActionSetting) | Settings of the action EnchantedRedoublementPvE: sets ActionCheck, ComboIds. | abgeleitet |
| ModifyEnchantedRedoublementPvE\_45962(ref ActionSetting) | Settings of the action EnchantedRedoublementPvE\_45962: sets ActionCheck, ComboIds, CreateConfig. | abgeleitet |
| ModifyEnchantedRedoublementPvP(ref ActionSetting) | Settings of the action EnchantedRedoublementPvP: sets ActionCheck, IgnoreGuard. | abgeleitet |
| ModifyEnchantedReprisePvE(ref ActionSetting) | Settings of the action EnchantedReprisePvE: sets ActionCheck. | abgeleitet |
| ModifyEnchantedRipostePvE(ref ActionSetting) | Settings of the action EnchantedRipostePvE: sets ActionCheck. | abgeleitet |
| ModifyEnchantedRipostePvE\_45960(ref ActionSetting) | Settings of the action EnchantedRipostePvE\_45960: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifyEnchantedRipostePvP(ref ActionSetting) | Settings of the action EnchantedRipostePvP: sets ActionCheck, StatusProvide, IgnoreGuard. | abgeleitet |
| ModifyEnchantedZwerchhauPvE(ref ActionSetting) | Settings of the action EnchantedZwerchhauPvE: sets ActionCheck, ComboIds. | abgeleitet |
| ModifyEnchantedZwerchhauPvE\_45961(ref ActionSetting) | Settings of the action EnchantedZwerchhauPvE\_45961: sets ActionCheck, ComboIds, CreateConfig. | abgeleitet |
| ModifyEnchantedZwerchhauPvP(ref ActionSetting) | Settings of the action EnchantedZwerchhauPvP: sets ActionCheck, IgnoreGuard. | abgeleitet |
| ModifyEngagementPvE(ref ActionSetting) | Settings of the action EngagementPvE: changes nothing. | abgeleitet |
| ModifyFlechePvE(ref ActionSetting) | Settings of the action FlechePvE: changes nothing. | abgeleitet |
| ModifyFortePvP(ref ActionSetting) | Settings of the action FortePvP: sets StatusProvide. | abgeleitet |
| ModifyGrandImpactPvE(ref ActionSetting) | Settings of the action GrandImpactPvE: sets StatusNeed, CreateConfig. | abgeleitet |
| ModifyGrandImpactPvP(ref ActionSetting) | Settings of the action GrandImpactPvP: sets StatusNeed, MPOverride, CreateConfig. | abgeleitet |
| ModifyImpactPvE(ref ActionSetting) | Settings of the action ImpactPvE: sets CreateConfig. | abgeleitet |
| ModifyJoltIiiPvE(ref ActionSetting) | Settings of the action JoltIiiPvE: sets ActionCheck. | abgeleitet |
| ModifyJoltIiiPvP(ref ActionSetting) | Settings of the action JoltIiiPvP: sets StatusProvide, CreateConfig. | abgeleitet |
| ModifyJoltIiPvE(ref ActionSetting) | Settings of the action JoltIiPvE: sets ActionCheck. | abgeleitet |
| ModifyJoltPvE(ref ActionSetting) | Settings of the action JoltPvE: sets StatusProvide, ActionCheck. | abgeleitet |
| ModifyMagickBarrierPvE(ref ActionSetting) | Settings of the action MagickBarrierPvE: sets CreateConfig. | abgeleitet |
| ModifyManaficationPvE(ref ActionSetting) | Settings of the action ManaficationPvE: sets ActionCheck, CreateConfig, UnlockedByQuestID, IsFriendly. | abgeleitet |
| ModifyMoulinetPvE(ref ActionSetting) | Settings of the action MoulinetPvE: sets CreateConfig. | abgeleitet |
| ModifyPrefulgencePvE(ref ActionSetting) | Settings of the action PrefulgencePvE: sets StatusNeed, CreateConfig. | abgeleitet |
| ModifyPrefulgencePvP(ref ActionSetting) | Settings of the action PrefulgencePvP: sets StatusNeed, MPOverride, CreateConfig. | abgeleitet |
| ModifyRedoublementPvE(ref ActionSetting) | Settings of the action RedoublementPvE: sets ComboIds. | abgeleitet |
| ModifyReprisePvE(ref ActionSetting) | Settings of the action ReprisePvE: changes nothing. | abgeleitet |
| ModifyResolutionPvE(ref ActionSetting) | Settings of the action ResolutionPvE: sets ComboIds, CreateConfig. | abgeleitet |
| ModifyResolutionPvP(ref ActionSetting) | Settings of the action ResolutionPvP: sets TargetStatusProvide, CreateConfig. | abgeleitet |
| ModifyRipostePvE(ref ActionSetting) | Settings of the action RipostePvE: changes nothing. | abgeleitet |
| ModifyScatterPvE(ref ActionSetting) | Settings of the action ScatterPvE: sets CreateConfig. | abgeleitet |
| ModifyScorchPvE(ref ActionSetting) | Settings of the action ScorchPvE: sets ComboIds, CreateConfig. | abgeleitet |
| ModifyScorchPvP(ref ActionSetting) | Settings of the action ScorchPvP: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifySouthernCrossPvP(ref ActionSetting) | Sets Southern Cross to aim at enemies: the sheet also allows a member as its target, which made it look for members only. On a member it goes by CustomRotation.SouthernCross. | beschrieben |
| ModifyVeraeroIiiPvE(ref ActionSetting) | Settings of the action VeraeroIiiPvE: sets StatusProvide. | abgeleitet |
| ModifyVeraeroIiPvE(ref ActionSetting) | Settings of the action VeraeroIiPvE: changes nothing. | abgeleitet |
| ModifyVeraeroPvE(ref ActionSetting) | Settings of the action VeraeroPvE: sets StatusProvide. | abgeleitet |
| ModifyVercurePvE(ref ActionSetting) | Settings of the action VercurePvE: sets StatusProvide, GCDSingleHeal. | abgeleitet |
| ModifyVerfirePvE(ref ActionSetting) | Settings of the action VerfirePvE: sets StatusNeed. | abgeleitet |
| ModifyVerflarePvE(ref ActionSetting) | Settings of the action VerflarePvE: sets ActionCheck, ComboIds, CreateConfig. | abgeleitet |
| ModifyVerholyPvE(ref ActionSetting) | Settings of the action VerholyPvE: sets UnlockedByQuestID, ActionCheck, ComboIds, CreateConfig. | abgeleitet |
| ModifyVerraisePvE(ref ActionSetting) | Settings of the action VerraisePvE: sets StatusNeed, ActionCheck. | abgeleitet |
| ModifyVerstonePvE(ref ActionSetting) | Settings of the action VerstonePvE: sets StatusNeed. | abgeleitet |
| ModifyVerthunderIiiPvE(ref ActionSetting) | Settings of the action VerthunderIiiPvE: sets StatusProvide. | abgeleitet |
| ModifyVerthunderIiPvE(ref ActionSetting) | Settings of the action VerthunderIiPvE: changes nothing. | abgeleitet |
| ModifyVerthunderPvE(ref ActionSetting) | Settings of the action VerthunderPvE: sets StatusProvide. | abgeleitet |
| ModifyViceOfThornsPvE(ref ActionSetting) | Settings of the action ViceOfThornsPvE: sets StatusNeed, CreateConfig. | abgeleitet |
| ModifyViceOfThornsPvP(ref ActionSetting) | Settings of the action ViceOfThornsPvP: sets StatusNeed, MPOverride, CreateConfig. | abgeleitet |
| ModifyZwerchhauPvE(ref ActionSetting) | Settings of the action ZwerchhauPvE: sets ComboIds. | abgeleitet |
| MoreBlackMana | = BlackMana \>= WhiteMana | abgeleitet |
| MoreWhiteMana | Is WhiteMana larger than BlackMana | 1× bestätigt |
| Raise | = VerraisePvE | abgeleitet |
| VerEndsFirst | Names which proc runs out first, "VerStone" or "VerFire", or "Equal" for the same time left; null unless both are up. | beschrieben |
| VerFireTime | Time left on VerFire. | 1× bestätigt |
| VerStoneTime | Time left on VerStone. | 1× bestätigt |
| WhiteMana | = JobGauge.WhiteMana | abgeleitet |
