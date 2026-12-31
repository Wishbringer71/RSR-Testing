# Rotations.Magical.RedMage.BeirutaRDM

<!-- Written by function_docs.py; changes here are overwritten. -->

Ein Typ aus Rotations.Magical.RedMage.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

## BeirutaRDM

Rotation "BeirutaRDM", a RedMageRotation. (abgeleitet)

[BeirutaRDM.cs](../../RotationSolver/Rotations/Magical/RedMage/BeirutaRDM.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AccelerateEndingSoon | = Player != null && HasAccelerate && StatusHelper.PlayerWillStatusEndGCD(2, 0, true, StatusID.Acceleration) | abgeleitet |
| AttackAbility(IAction, out IAction?) | As CustomRotation.AttackAbility: The ability that attacks an enemy. | Auszug |
| CanContinueTrackedMeleeCombo(out IAction?) | Gives the next step of the melee combo tracked in \_activeMeleeTrack, step 3 asked before step 2, judged by the last GCD or the mana stacks; in the single-target line the Manafication versions go first. | beschrieben |
| CanHealSingleSpell | Allows single-target GCD heals only with the GCD-heal option on or when no healer in the party is alive, on top of the base conditions. | beschrieben |
| CanHoldOrWaitForMeleeRange() | True for up to 2 seconds after the player is found with no enemy within 3 yalms, so the combo waits for him to return. Starts and resets its own timer; always false with the hold option off or an enemy in range. | beschrieben |
| CanRescueMovementWithOgcd(bool, bool, bool, out IAction?) | Gives an ability that makes the next spell instant while moving: Acceleration first, unless blocked or Swiftcast or Grand Impact is ready, then Swiftcast unless blocked or kept for raises. | beschrieben |
| CanUseAccelerationForWindowAlignment(bool, bool) | = AccelerationPvE.EnoughLevel && !blockAccel && !HasAccelerate && !CanGrandImpact && !blockInstantOgcds | abgeleitet |
| CanUseManaficationNow(bool) | True when Manafication fits the burst: in combat after the opening window, burst on, an enemy in maximum range, no combo or finisher running, and Embolden active or ready within 5 seconds. | beschrieben |
| CountDownAction(float) | Casts Verthunder at once whenever Dualcast is up, whatever time is left on the countdown; otherwise hardcasts Veraero so that it lands at the pull. | beschrieben |
| DefenseAreaAbility(IAction, out IAction?) | As CustomRotation.DefenseAreaAbility: The ability that defends an area. Asks in this order, each under conditions of its own: AddlePvE, MagickBarrierPvE, base.DefenseAreaAbility(). | Auszug |
| DesiredMeleeTrackForCurrentState() | = IsMeleeAoeDesired() ? MeleeComboTrack.AoE : MeleeComboTrack.SingleTarget | abgeleitet |
| DisplayRotationStatus() | Draws the live combo state in the status tab: adjusted melee action ids, mana stacks, CanUse of the melee follow-ups, enemy counts per AoE spell, seconds until Embolden and the pooling and gating flags. | beschrieben |
| DrawStatus(string, object) | = ImGui.Text($"{label}: {value}") | abgeleitet |
| EmboldenRem() | = !EmboldenPvE.EnoughLevel ? -1f : EstimateRemainingSeconds(EmboldenPvE.Cooldown, 60f, 0.5f) | abgeleitet |
| EmergencyAbility(IAction, out IAction?) | As CustomRotation.EmergencyAbility: Determines if an emergency ability can be used. Asks in this order, each under conditions of its own: SwiftcastPvE, UseBurstMedicine(), EmboldenPvE, ManaficationPvE, base.EmergencyAbility(). | Auszug |
| EstimateRemainingSeconds(dynamic, float, float) | Returns the seconds, counted from the end of the running GCD and rounded up to stepSeconds, until the cooldown has a charge; 0 when one is ready, -1 when none returns within maxProbeSeconds. | beschrieben |
| GeneralAbility(IAction, out IAction?) | As CustomRotation.GeneralAbility: The ability that can be used anywhere. Asks in this order, each under conditions of its own: UseBurstMedicine(), base.GeneralAbility(). | Auszug |
| GeneralGCD(out IAction?) | As CustomRotation.GeneralGCD: Attempts to use the General GCD action. | Auszug |
| GetTargetAoeCount(IBaseAction) | Returns the most enemies one cast of the action could hit, trying every visible enemy in range as the centre and counting those whose hitbox its effect radius reaches. 0 when there is none; costs a pairwise pass over all enemies. | beschrieben |
| HasAnyInstantTool | = HasSwift \|\| HasDualcast \|\| HasAccelerate \|\| (!IsOpenForGrandImpact && CanGrandImpact) | abgeleitet |
| HasInstantBuffToSpend | = HasDualcast \|\| HasSwift \|\| ((IsOpen \|\| IsZeroGcdFirst5s) && HasAccelerate) | abgeleitet |
| HasValidTarget | = InCombat && HasHostilesInMaxRange | abgeleitet |
| HealSingleGCD(out IAction?) | As CustomRotation.HealSingleGCD: Offers the single-target heal GCD of a rotation, for a rotation to override; the base offers none and returns false. | Auszug |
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
| MoveBackAbility(IAction, out IAction?) | As CustomRotation.MoveBackAbility: The ability that makes the character move back. Asks in this order, each under conditions of its own: DisplacementPvE, base.MoveBackAbility(). | Auszug |
| MoveForwardAbility(IAction, out IAction?) | As CustomRotation.MoveForwardAbility: The ability that makes the character move forward. Asks in this order, each under conditions of its own: CorpsacorpsPvE, base.MoveForwardAbility(). | Auszug |
| MoveThresholdMet | = MovingTime \> MovementTimeThreshold | abgeleitet |
| MoveThresholdMetForReprise | = MovingTime \> MovementTimeThreshold | abgeleitet |
| MoveThresholdMetForRescue | = MovingTime \> MovementTimeThreshold | abgeleitet |
| NearManaCap | = (BlackMana \>= DumpCapHigh && WhiteMana \>= DumpCapLow) \|\| (WhiteMana \>= DumpCapHigh && BlackMana \>= DumpCapLow) | abgeleitet |
| NearPoolingCap | = (BlackMana \>= PoolCapHigh && WhiteMana \>= PoolCapLow) \|\| (WhiteMana \>= PoolCapHigh && BlackMana \>= PoolCapLow) | abgeleitet |
| NeedsMovementRescue(bool, bool) | = HasValidTarget && (MoveThresholdMetForRescue \|\| (IsOpen && !nextIsInstant)) && !nextIsInstant && !meleeCheck && !IsAnyMeleeComboInProgress() | abgeleitet |
| NextGcdIsAnyMeleeStep(IAction) | True when the planned GCD is a plain or enchanted sword action: Riposte, Zwerchhau, Redoublement, any Moulinet step or Reprise. Verholy, Verflare, Scorch and Resolution do not count. | beschrieben |
| NextGcdIsBlockedForInstants(IAction) | True when the planned GCD is an enchanted melee step, Enchanted Reprise, Verholy, Verflare, Scorch or Resolution, so Swiftcast and Acceleration would be wasted before it. | beschrieben |
| OpenWindowSeconds | = OpenWindow switch { OpenWindowGcd.ZeroGcd =\> 0f, OpenWindowGcd.OneGcd =\> 2.2f, \_ =\> 5.5f, } | abgeleitet |
| RaiseGCD(out IAction?) | As CustomRotation.RaiseGCD: Offers the raise GCD of a rotation, for a rotation to override; the base offers none and returns false. Asks in this order, each under conditions of its own: base.RaiseGCD(), VerraisePvE, base.RaiseGCD(). | Auszug |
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
| TryContinueComboGCD(out IAction?) | Gives the next step of a melee combo in progress and clears the hold timer. | beschrieben |
| TryFallbackGCD(out IAction?) | Gives the last-resort hard cast when neither Swiftcast nor a Verfire or Verstone proc is up: from 3 targets Veraero II or Verthunder II, the lower mana colour first, else Jolt. | beschrieben |
| TryFinisherGCD(out IAction?) | Gives the melee finisher: Resolution, then Scorch, then at 3 mana stacks Verholy or Verflare. | 1× bestätigt |
| TryGrandImpactGCD(out IAction?) | Gives Grand Impact once the opening window plus 3 s has passed. False during a melee combo, the finisher chain or at 3 mana stacks, and while Acceleration is about to run out, so that is spent first. | beschrieben |
| TryLongCastTwoGCD(out IAction?) | Spends an instant cast on Impact, Scatter or a Verthunder/Veraero chosen by mana gap. | beschrieben |
| TryOpenerGCD(out IAction?) | Gives the instant GCD of the opening window, which lasts as long as the opener option sets: Impact at 3 targets, or 2 under Acceleration, else Verthunder III or Verthunder. | beschrieben |
| TryProcGCD(out IAction?) | Gives Verfire or Verstone when no Dualcast, Swiftcast or opener Acceleration waits to be spent. | beschrieben |
| TryRepriseGCD(out IAction?) | Gives Enchanted Reprise in two cases: to dump mana near the cap when no enemy is within 3 yalms and no combo is held for Embolden, whatever the option says; or, with the movement option on, after moving past the set time without mana … | beschrieben |
| TrySelectTwoAimingGap11(out IAction?) | Picks Veraero or Verthunder by the mana gap, the other as fallback, without checking for an existing proc. | beschrieben |
| TryStartComboGCD(out IAction?, float) | Decides whether a melee combo may begin now: burst on, opening window over, no Swiftcast, finisher or combo running, enough mana, and a reason such as Manafication, Magicked Swordplay about to end or up under Embolden, mana near its cap … | beschrieben |
| TryStartTrackedMeleeStarter(MeleeComboTrack, out IAction?, float) | Gives the first step of a melee combo on the wanted track, never under Swiftcast or Dualcast, and records track, time and commit lock. | beschrieben |
| TryUse(out IAction?, IBaseAction\[\]) | Gives the first of the passed actions, in the order given, whose CanUse allows it with default checks. False with a null action when none does. | beschrieben |
| TryUseAeroPair(out IAction?, bool) | = skipStatus ? TryUseSkipStatus(out act, VeraeroIiiPvE, VeraeroPvE) : TryUse(out act, VeraeroIiiPvE, VeraeroPvE) | abgeleitet |
| TryUseSkipStatus(out IAction?, IBaseAction\[\]) | Gives the first of the passed actions, in the order given, that can be used without the check for the status the action provides, so a Verthunder or Veraero goes even while its Verfire or Verstone proc is already up. | beschrieben |
| TryUseThunderPair(out IAction?, bool) | = skipStatus ? TryUseSkipStatus(out act, VerthunderIiiPvE, VerthunderPvE) : TryUse(out act, VerthunderIiiPvE, VerthunderPvE) | abgeleitet |
| UpdateActiveMeleeTrack() | Sets \_activeMeleeTrack to single target or AoE from the last melee GCD, else from whichever follow-up can be used (AoE first). Clears it in the finisher chain, at 3 mana stacks or when no combo is running. | beschrieben |
| UpdateMeleeCommitLock() | Releases the melee commit lock after Embolden has been seen on the player and then ended. While the lock is on without Embolden ever appearing it stays on; nothing here sets it. | beschrieben |
| UpdateTripleComboReached(float) | Latches \_tripleComboReached once both manas reach the triple-combo amount inside the Embolden pooling window, and clears it as soon as that window is not open. embRem is the seconds until Embolden. | beschrieben |
| WantsInstantForOgcdWindow(IAction, bool, bool, bool) | True when Fleche or Contre Sixte comes back within 2 seconds after this GCD and the next GCD is a hardcast outside any melee combo, so an instant cast is worth making room for the weave. | beschrieben |
