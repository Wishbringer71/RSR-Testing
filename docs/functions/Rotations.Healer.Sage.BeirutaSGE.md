# Rotations.Healer.Sage.BeirutaSGE

<!-- Written by function_docs.py; changes here are overwritten. -->

Ein Typ aus Rotations.Healer.Sage.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

## BeirutaSGE

Rotation "BeirutaSGE", a SageRotation. (abgeleitet)

[BeirutaSGE.cs](../../RotationSolver/Rotations/Healer/Sage/BeirutaSGE.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AccretionGroupHealBlocked | = BeirutaAccretion.GroupHealBlocked(PartyMembers) | abgeleitet |
| AddersgallMpUseful | = CurrentMp \<= AddersgallDumpMaxMp | abgeleitet |
| AddersgallOvercapSoon | True when Addersgall is full or about to overflow, by its timer or a ready Rhizomata, and the player's MP is low enough to profit from the refund. | beschrieben |
| AddersgallRich | = Addersgall \>= 3 \|\| (Addersgall \>= 2 && (AddersgallTime \<= AddersgallRichSeconds \|\| RhizomataReady)) | abgeleitet |
| AnyCritical(float) | True when any living, not heal-blocked party member within the range (yalms) is below the critical HP ratio. | beschrieben |
| AoeNeeded(float, float) | = CountInjured(range, threshold) \>= AoeInjuredCount | abgeleitet |
| AoeThreshold(float, float, float) | = BeirutaHealModel.Threshold(potency, HealBoost, WardMode, UseCustomHPThreshold, customWardOff, PartyMembers, wardOffCap) | abgeleitet |
| AttackAbility(IAction, out IAction?) | As CustomRotation.AttackAbility: The ability that attacks an enemy. Asks in this order, each under conditions of its own: SwiftcastPvE, PsychePvE, base.AttackAbility(). | Auszug |
| CanDiagnose(IBattleChara?) | = target != null && IsHealableInRange(target, SingleHealRange) && !IsHealBlocked(target) && !HasSingleShield(target) && !HasSingleHealLockoutStatus(target) | abgeleitet |
| CanKardiaTarget(IBattleChara?) | = target != null && !target.IsDead && !target.HasStatus(true, StatusID.Kardion) && target.DistanceToPlayer() \<= KardiaRange | abgeleitet |
| CanReceiveEukrasianDiagnosis(IBattleChara?) | = member != null && !member.IsDead && !HasSingleShield(member) | abgeleitet |
| CanRunHealEngine | = Service.Config.AutoHeal && InCombat && !HasHealingLockout | abgeleitet |
| CanSpendAddersgall(bool) | True when Addersgall may be spent on a heal: always with two or more, never with none; the last one only if Kerachole does not need it or the caller ignores that reserve. | beschrieben |
| CanUseCountdownEukrasianDiagnosis(out IAction?) | Shields a tank during the countdown: Eukrasia first, then Eukrasian Diagnosis with its target set to the member the countdown shield setting names, the Kardion holder or either tank with the Kardion holder first. | beschrieben |
| CanUseCountdownEukrasianPrognosis(out IAction?) | Gives Eukrasian Prognosis II, or Eukrasian Prognosis where the second is not learned, disabled or cannot go, as the countdown shield. | beschrieben |
| ChoiceEukrasia(out IAction?) | Decides which Eukrasian spell is queued as the aim and gives Eukrasia if it is not up. | beschrieben |
| ClearEukrasia(IAction) | Drops the current Eukrasia aim, keeping it for display. If one was set, also cancels the Eukrasia status when no GCD has been chosen for two seconds in combat, or out of combat with no enemy in range. | beschrieben |
| CoHealerBigHealSoon | True when a large delayed Astrologian heal is about to land: a living member has Giant Dominance or Macrocosmos, or Earthly Dominance with only seconds left. | beschrieben |
| CoHealerInParty | True when a living healer other than the player is in the party. | beschrieben |
| CountDownAction(float) | Turns Ward Mode off and returns the pre-pull action by remaining time: Pneuma or Toxikon at the pull, potion, Kardia, the chosen shield with or without Zoe, and Eukrasia in the last seconds. Null during the first second of a countdown. | beschrieben |
| CountdownDelayPassed(float) | Returns true once the same countdown has been seen for about a second. Restarts the wait when calls stop for half a second or the remaining time jumps up, so it writes the tracking fields on every call. | beschrieben |
| CountInjured(float, float) | Counts living party members within the range (yalms) who are not heal-blocked and count as injured: under half HP, or effective HP including incoming HoTs below the threshold (0..1). | beschrieben |
| CountNonTankInjured(float, float) | Counts living, not heal-blocked non-tanks within the range (yalms) whose effective HP is below the threshold (0..1). Unlike CountInjured it has no rule that half HP always counts. | beschrieben |
| CountOwnPrognosisShields() | Counts living members in Pepsis range who hold this player's Eukrasian Prognosis shield. | beschrieben |
| CountPepsisTargets(float) | Counts injured members in Pepsis range who hold an Eukrasian shield from this player, that is, how many Pepsis would usefully heal below the threshold (0..1). | beschrieben |
| CountsAsInjured(IBattleChara, float) | = member.GetHealthRatio() \< BeirutaHealModel.AlwaysInjuredHp \|\| EffectiveHpRatio(member) \< threshold | abgeleitet |
| CurrentKardionHolder | Returns the party member carrying this player's Kardion, dead or alive; null when nobody has it. | beschrieben |
| CurrentTargetDiesWithin(float) | True when the current target's estimated time to kill is below the given seconds. False without a target, without an estimate or for zero and less. | beschrieben |
| CurrentTargetEukrasianDosisMissingOrEnding(float) | True when the current target lacks the player's own Eukrasian Dosis of the highest learned rank or it ends within the given seconds. False without a target. | beschrieben |
| CurrentTargetTTK | = CurrentTarget?.GetTTK() ?? float.NaN | abgeleitet |
| DefenseSignalActive | = MergedStatus.HasFlag(AutoStatus.DefenseArea) \|\| MergedStatus.HasFlag(AutoStatus.DefenseSingle) | abgeleitet |
| DefenseSingleAbility(IAction, out IAction?) | As CustomRotation.DefenseSingleAbility: The ability that defends a single character. Asks in this order, each under conditions of its own: TryMitigationSupport(), base.DefenseSingleAbility(). | Auszug |
| DiagnosisThrottled | = \_lastDiagnosisCastMs != 0 && Environment.TickCount64 - \_lastDiagnosisCastMs \< DiagnosisThrottleMs | abgeleitet |
| DisplayRotationStatus() | Draws the current and last cleared Eukrasia aim and the movement state in the status window. Does not call the base display. | beschrieben |
| DoAimedEukrasianDosis(out IAction?) | Asks the three Eukrasian Dosis steps from the highest rank down, so whichever rank is queued as the Eukrasia aim gives its next press: Eukrasia first, then the spell. False when no Eukrasian Dosis is the aim or its press cannot go. | beschrieben |
| DoEukrasianDiagnosis(out IAction?) | Carries out a queued Eukrasian Diagnosis on the member stored with it: Eukrasia while that is not up, then the shield on exactly that member. | beschrieben |
| DoEukrasianDosis(out IAction?) | Carries out a queued Eukrasian Dosis: Eukrasia while that is not up, then the spell itself if its own check finds a target that needs it. False when another spell, or none, is the Eukrasia aim. The higher ranks have functions of their own. | beschrieben |
| DoEukrasianDosisIi(out IAction?) | Carries out a queued Eukrasian Dosis II: Eukrasia while that is not up, then the spell itself if its own check finds a target that needs it. False when another spell, or none, is the Eukrasia aim. | beschrieben |
| DoEukrasianDosisIii(out IAction?) | Carries out a queued Eukrasian Dosis III: Eukrasia while that is not up, then the spell itself if its own check finds a target that needs it. False when another spell, or none, is the Eukrasia aim. | beschrieben |
| DoEukrasianDyskrasia(out IAction?) | Carries out a queued Eukrasian Dyskrasia: Eukrasia while that is not up, then the spell itself, the damage over time for a pack. False when another spell, or none, is the Eukrasia aim. | beschrieben |
| DoEukrasianPrognosis(out IAction?) | Carries out a queued Eukrasian Prognosis: Eukrasia while that is not up, then the spell itself, the rank used before Eukrasian Prognosis II is learned. False when another spell, or none, is the Eukrasia aim. | beschrieben |
| DoEukrasianPrognosisIi(out IAction?) | Carries out a queued Eukrasian Prognosis II: Eukrasia while that is not up, then the spell itself. False when another spell, or none, is the Eukrasia aim. | beschrieben |
| EffectiveHpRatio(IBattleChara) | = BeirutaHealModel.EffectiveHpRatio(member, WardMode, LandingHotPotency(member)) | abgeleitet |
| EmergencyAbility(IAction, out IAction?) | As CustomRotation.EmergencyAbility: Determines if an emergency ability can be used. | Auszug |
| EmergencyGCD(IAction?, out IAction?) | As CustomRotation.EmergencyGCD: Attempts to use the Emergency GCD action. Asks in this order, each under conditions of its own: BeirutaAccretion.TryUseOn(), base.EmergencyGCD(). | Auszug |
| EnemyAggroTarget | Returns the party member of any role that the current target is targeting; null without a target or when it targets nobody in the party. | beschrieben |
| EukrasiaAimIsDamage | True when Eukrasia is being held for a damage spell, any Eukrasian Dosis or Eukrasian Dyskrasia, rather than for a shield. | beschrieben |
| FindLowest(float, Func\<IBattleChara, bool\>) | Returns the living party member with the lowest HP ratio within the range (yalms) that passes the filter; null when none fits. Skips heal-blocked members and, with a White Mage in the party, tanks at critical HP. | beschrieben |
| GeneralAbility(IAction, out IAction?) | As CustomRotation.GeneralAbility: The ability that can be used anywhere. | Auszug |
| GeneralGCD(out IAction?) | As CustomRotation.GeneralGCD: Attempts to use the General GCD action. | Auszug |
| GetCountdownDiagnosisTarget() | Returns who gets the countdown Eukrasian Diagnosis: the Kardion holder, or for both tanks the first unshielded one with the Kardion holder preferred. Null for other strategies or when already shielded. | beschrieben |
| HasCheaperMovementOption | = HasEukrasia \|\| Addersting \> 0 \|\| PhlegmaSpareChargeAvailable \|\| MovementPrognosisUseful(out \_) \|\| MovementDotRefreshDue | abgeleitet |
| HasEukrasianPrognosis | = StatusHelper.PlayerHasStatus(true, StatusID.EukrasianPrognosis) | abgeleitet |
| HasEukrasianShield(IBattleChara?) | = member != null && (member.HasStatus(false, StatusID.EukrasianPrognosis) \|\| member.HasStatus(false, StatusID.Galvanize)) | abgeleitet |
| HasFreshBigMitigation(IBattleChara) | True when the member has one of the listed tank cooldowns (Rampart or a 30-40% mitigation) that was pressed only seconds ago, judged from the status time left. | beschrieben |
| HasHealingLockout | = MacrocosmosLockValue && HasMacrocosmos | abgeleitet |
| HasKerachole | = StatusHelper.PlayerHasStatus(true, StatusID.Kerachole) | abgeleitet |
| HasMacrocosmos | = StatusHelper.PlayerHasStatus(false, CoHealerMacrocosmosStatus) | abgeleitet |
| HasMedicated | = StatusHelper.PlayerHasStatus(true, StatusID.Medicated) | abgeleitet |
| HasPhilosophia | = StatusHelper.PlayerHasStatus(true, StatusID.Philosophia) | abgeleitet |
| HasSingleHealLockoutStatus(IBattleChara?) | True when the target has an invulnerability from the shared no-heal list, so single heals and shields are wasted. Also true for null or when reading the status fails. | beschrieben |
| HasSingleShield(IBattleChara?) | = HasEukrasianShield(member) \|\| (member != null && member.HasStatus(false, StatusID.EukrasianDiagnosis)) | abgeleitet |
| HasSufficientMovement | = InCombat && IsMoving && MovingTime \> MovementTimeThreshold | abgeleitet |
| HasZoe | = StatusHelper.PlayerHasStatus(true, StatusID.Zoe) | abgeleitet |
| HealBoost | = HasPhilosophia ? PhilosophiaBoost : 1f | abgeleitet |
| HealSingleDruocholeHealValue | = UseCustomHPThreshold ? HealSingleDruocholeHeal : 0.8f | abgeleitet |
| HealSingleTaurocholeHealValue | = UseCustomHPThreshold ? HealSingleTaurocholeHeal : 0.7f | abgeleitet |
| HoldAoeForCoHealer(float) | = AccretionGroupHealBlocked \|\| (CoHealerBigHealSoon && !AnyCritical(range)) | abgeleitet |
| IsBigMitigatingTank(IBattleChara) | = IsTankMember(member) && !IsHealBlocked(member) && HasFreshBigMitigation(member) | abgeleitet |
| IsHealableInRange(IBattleChara?, float) | = member != null && !member.IsDead && member.DistanceToPlayer() \<= range | abgeleitet |
| IsHealBlocked(IBattleChara) | True when healing the member is pointless: Hallowed Ground, Superbolide or Living Dead is up, or Holmgang, which blocks to its end with a White Mage in the party and otherwise until its last second. | beschrieben |
| IsJustOffUndead(IBattleChara) | = !WhmInParty && member.HasStatus(false, UndeadStatus) && member.StatusTime(false, UndeadStatus) \<= UndeadReleaseSeconds | abgeleitet |
| IsMitigatingTank(IBattleChara) | = IsTankMember(member) && !IsHealBlocked(member) && (HasFreshBigMitigation(member) \|\| member.HasStatus(false, TankMitigationStatus)) | abgeleitet |
| IsMovementPreferredNextGCD(IAction) | True when the next GCD is one of the listed instants, Eukrasia actions or Esuna, so Swiftcast for movement would be wasted. False for null. | beschrieben |
| IsPartyBurst | = PartyHasStatus(static id =\> PartyRaidBuffStatusIds.Contains(id)) | abgeleitet |
| IsPartyMedicated | = PartyHasStatus(static id =\> id == (uint)StatusID.Medicated) | abgeleitet |
| IsPhlegmaAoeAtLeast(int) | True when at least the given number of attackable enemies stand within Phlegma's splash radius of the current target, the target included. Always false with the multi-target Phlegma / Toxikon setting off. | beschrieben |
| IsTankMember(IBattleChara) | = member.IsJobCategory(JobRole.Tank) | abgeleitet |
| IxocholeCanCover | = IxocholeFirst \|\| (IxocholeReady && AoeNeeded(IxocholeRange, IxocholeHp)) | abgeleitet |
| IxocholeFirst | True when Ixochole should go before Physis: outside Ward Mode, Addersgall plentiful, enough members hurt for its full potency but not heavily. Uses the full-use threshold even with custom HP settings on. | beschrieben |
| IxocholeHp | = AoeThreshold(IxocholePotency, IxocholeHeal) | abgeleitet |
| IxocholeReady | = IxocholePvE.EnoughLevel && CanSpendAddersgall(AnyCritical(IxocholeRange)) && IxocholePvE.CanUse(out \_) | abgeleitet |
| KardiaAllowedOn(IBattleChara) | = KardiaSwapValue switch { KardiaSwapMode.TanksOnly =\> IsTankMember(member), KardiaSwapMode.Everyone =\> true, \_ =\> false, } | abgeleitet |
| KardiaSwapValue | = UseCustomHPThreshold ? KardiaSwap : KardiaSwapMode.None | abgeleitet |
| KeracholeNeedsReserve | = KeracholePvE.EnoughLevel && !(RhizomataPvE.EnoughLevel && !RhizomataPvE.Cooldown.IsCoolingDown) && KeracholePvE.Cooldown.WillHaveOneCharge(AddersgallTime) | abgeleitet |
| LandingHotPotency(IBattleChara) | Returns the HoT potency of a just used Physis II or Kerachole that has not yet shown up as a status on the member; 0 if none is pending or the member is dead or out of range. | beschrieben |
| LowestKardiaCandidate() | Returns the lowest-HP member Kardia could move to, limited by the swap setting (tanks or everyone), in range, without Kardion and not invulnerable. Always null with the swap off. | beschrieben |
| MacrocosmosLockValue | = !UseCustomHPThreshold \|\| LockHealingActionsDuringMacrocosmos | abgeleitet |
| MostPartyLacksEukrasianShield() | True when at least half of the living members in Prognosis range have neither Eukrasian Prognosis nor Galvanize; false when nobody is in range. | beschrieben |
| MovementDotRefreshDue | = EarlyDotRefreshWhenMoving && !ShouldSkipDotForTTK && CurrentTarget != null && CurrentTargetEukrasianDosisMissingOrEnding(EarlyDotRefreshSeconds) | abgeleitet |
| MovementPrognosisUseful(out IBaseAction?) | Returns whether Eukrasian Prognosis is worth casting as a movement GCD and hands out the learned rank. Requires the setting, average party HP below nearly full, nobody in range shielded, no raid buffs and no healing lockout. | beschrieben |
| MovementShieldHealingValue | = !UseCustomHPThreshold \|\| MovementShieldHealing | abgeleitet |
| MovingPastGrace | = InCombat && IsMoving && MovingTime \> MovementGraceSeconds | abgeleitet |
| NonTankTopUp | Returns the lowest non-tank worth a single top-up heal in Ward Mode once all non-tanks in range are shielded. Null outside Ward Mode, or when enough are low for an AoE heal. | beschrieben |
| OnTerritoryChanged() | Turns Ward Mode off on a zone change, then runs the base handling. | beschrieben |
| PartyHasOwnEukrasianShield | True when a living party member holds an Eukrasian Diagnosis or Eukrasian Prognosis shield cast by this player. | beschrieben |
| PartyHasStatus(Func\<uint, bool\>) | True when any party member carries a status whose id satisfies the predicate, whoever applied it; dead members are not excluded. | beschrieben |
| PepsisHealValue | = UseCustomHPThreshold ? PepsisHeal : 0.6f | abgeleitet |
| PhlegmaOpenerAllowed | = InCombat && !CombatElapsedLess(PhlegmaOpenerSeconds) | abgeleitet |
| PhlegmaOpenerSeconds | = PhlegmaOpener switch { PhlegmaOpenerTiming.ZeroSeconds =\> 0f, PhlegmaOpenerTiming.SixSeconds =\> 6f, \_ =\> 3f, } | abgeleitet |
| PhlegmaSpareChargeAvailable | = IsBurst && PhlegmaOpenerAllowed && PhlegmaPvE.EnoughLevel && PhlegmaPvE.Cooldown.CurrentCharges \> 0 | abgeleitet |
| PhysisCanCover | = PhysisReady && AoeNeeded(PhysisRange, PhysisHp) | abgeleitet |
| PhysisHp | = AoeThreshold(PhysisIiCountedPotency, PhysisHeal) | abgeleitet |
| PhysisReady | = PhysisIiPvE.EnoughLevel ? PhysisIiPvE.CanUse(out \_) : PhysisPvE.CanUse(out \_) | abgeleitet |
| PneumaHp | = AoeThreshold(PneumaPotency, PneumaHeal, PneumaWardOffCap) | abgeleitet |
| PrepareEarlyEukrasianDosisRefresh(out IAction?) | Renews Eukrasian Dosis early under the player's own potion: in combat, when the target's own Dosis is missing or has 12 s or less left and the target does not die within 15 s. | beschrieben |
| PrognosisQueued | = HasEukrasia && (\_EukrasiaActionAim == EukrasianPrognosisPvE \|\| \_EukrasiaActionAim == EukrasianPrognosisIiPvE) | abgeleitet |
| QueueDiagnosis(IBattleChara) | Aims Eukrasia at Eukrasian Diagnosis, dropping any other aim, and remembers the member who is to receive it. | beschrieben |
| RaiseGCD(out IAction?) | As CustomRotation.RaiseGCD: Offers the raise GCD of a rotation, for a rotation to override; the base offers none and returns false. Asks in this order, each under conditions of its own: EgeiroPvE, base.RaiseGCD(). | Auszug |
| RhizomataReady | = RhizomataPvE.EnoughLevel && !RhizomataPvE.Cooldown.IsCoolingDown | abgeleitet |
| SetEukrasia(IBaseAction) | Sets which Eukrasian action the next Eukrasia is meant for. Does nothing for null or while the current aim was the last GCD cast. | beschrieben |
| SetEukrasianDosisAim() | Sets the Eukrasia aim to the highest learned and enabled rank of Eukrasian Dosis, dropping any previous aim. Returns false with no aim when none is available. | beschrieben |
| ShieldEukrasiaOnRetryCooldown | = \_shieldEukrasiaFailedMs != 0 && Environment.TickCount64 - \_shieldEukrasiaFailedMs \< ShieldEukrasiaRetryMs | abgeleitet |
| ShouldDeferToRaise() | = (HasSwift \|\| IsLastAction(ActionID.SwiftcastPvE)) && MergedStatus.HasFlag(AutoStatus.Raise) | abgeleitet |
| ShouldDumpPhlegmaForTTK | = CurrentTargetDiesWithin(PhlegmaDumpTTKSeconds) | abgeleitet |
| ShouldEarlyRefreshEukrasianDosis() | True when Eukrasian Dosis should be renewed early to catch the potion: the player is Medicated in combat, the DoT is low or missing, and the target will live long enough. | beschrieben |
| ShouldSkipDotForTTK | = CurrentTargetDiesWithin(DotRefreshTTKSeconds) | abgeleitet |
| ShouldSwiftcastForMovement(IAction) | Decides whether Swiftcast goes on the next GCD while moving. First priority only requires that Eukrasia is not up; last resort requires that no cheaper instant exists. False while a raise claims Swiftcast. | beschrieben |
| ShouldUsePotionInCombat | True when a combat potion may go: enabled, burst on, past the first 30 seconds if the two-minute timing is chosen, a raid buff or potion seen in the party, a Phlegma charge at hand and Psyche ready within 30 seconds. | beschrieben |
| SkipSingleHeal(IBattleChara) | = IsHealBlocked(member) \|\| (WhmInParty && IsTankMember(member) && member.GetHealthRatio() \< ExtremeLowTankHp) | abgeleitet |
| SoteriaHealValue | = UseCustomHPThreshold ? SoteriaHeal : 0.8f | abgeleitet |
| SwiftcastOutranksMovementGCDs | = SwiftcastMovement == SwiftcastMovementPriority.First && SwiftcastReadyForMovement | abgeleitet |
| SwiftcastReadyForMovement | True when Swiftcast is enabled for movement and off cooldown, the player has moved long enough and no raise is waiting for it. | beschrieben |
| TaurocholeAllowedOn(IBattleChara) | = TaurocholeModeValue switch { TaurocholeUsage.TanksOnly =\> IsTankMember(target), TaurocholeUsage.Anyone =\> true, \_ =\> false, } | abgeleitet |
| TaurocholeModeValue | = UseCustomHPThreshold ? TaurocholeMode : TaurocholeUsage.TanksOnly | abgeleitet |
| TrackDiagnosisCast() | Stamps the moment Eukrasian Diagnosis becomes the last GCD, which starts the throttle on further ones. | beschrieben |
| TryAccretionAbility(out IAction?) | Offers a single heal for the member whose Accretion debuff must be filled next: Krasis, then Druochole, then Taurochole. False with the top-up setting off or without such a member. | beschrieben |
| TryDruocholeOn(IBattleChara, bool, out IAction?) | Offers Druochole on the given target if Addersgall may be spent; the flag allows using the one reserved for Kerachole. | beschrieben |
| TryHaimaOn(IBattleChara, out IAction?) | Offers Haima on the given target unless it already has a Haima from anyone. False with a null action otherwise. | beschrieben |
| TryHealAbility(out IAction?) | Picks the healing oGCD in combat, unless auto-heal is off or Macrocosmos locks healing. | beschrieben |
| TryHealGCD(out IAction?) | Picks the healing GCD: Pneuma for 3 injured when neither Ixochole nor Physis covers it or someone is below 30%, then Diagnosis on a non-tank in Ward Mode without Addersgall to spend, then Eukrasian Diagnosis on a tank in the first 6 s of a … | beschrieben |
| TryKardiaOn(IBattleChara?, out IAction?) | Offers Kardia on the given member and sets it as the action's target, without the usual CanUse check. False when Kardia is unavailable or the member is dead, out of range or already has the player's Kardion. | beschrieben |
| TryKrasisOn(IBattleChara, out IAction?) | Offers Krasis on the given target unless it already has a Krasis from anyone. False with a null action otherwise. | beschrieben |
| TryMitigationSupport(IBattleChara?, out IAction?) | Supports one tank who is mitigating or about to be hit, one action per call: Haima, then Taurochole where the settings, the Addersgall reserve and existing Kerachole or Taurochole allow it, then Krasis below 80% HP. | beschrieben |
| TryMovementGCD(out IAction?) | Picks an instant GCD once the player has moved in combat for over 0.3 s: Toxikon, a Phlegma charge, Eukrasian Prognosis (II) when that is useful, and after 1 s an early Eukrasian Dosis on a target whose own has 12 s or less left. | beschrieben |
| TryPepsis(out IAction?) | Uses Pepsis as a group heal when at least 3 members within 15 yalms carry the player's Eukrasian shield and count as injured: below 50% HP, or below the Pepsis threshold (60% by default) with running regeneration counted outside Ward Mode. | beschrieben |
| TrySoteriaFor(IBattleChara, out IAction?) | Uses Soteria only when the given member carries the player's Kardion, because it strengthens the healing that goes there. The HP threshold is the caller's; this checks none. | beschrieben |
| TrySwapKardiaBack(out IAction?) | Returns Kardia in combat to the tank the player's current target is attacking, once the present holder is at 99% HP or more and no member the swap setting allows is below 95%. | 1× bestätigt |
| TrySwapKardiaToInjured(out IAction?) | Moves Kardia in combat to the lowest member the Kardia swap setting allows, within 30 yalms and open to healing. | beschrieben |
| TryTaurocholeOn(IBattleChara, bool, out IAction?) | Offers Taurochole on the target if the usage setting allows its role, Addersgall may be spent, and neither it nor the player is under the mitigation it shares with Kerachole. | beschrieben |
| TryWardModeGCD(out IAction?) | Keeps the party shielded while Ward Mode is on or the Accretion guard in DMU is active: at 4 or more living members within 20 yalms without Eukrasian Prognosis or Galvanize it queues the highest usable Eukrasian Prognosis and gives … | beschrieben |
| TryZoePepsisReshield(out IAction?) | Uses Pepsis in combat to turn old shields into healing before a Zoe-boosted Eukrasian Prognosis replaces them: at least 3 living members within 15 yalms carry the player's Eukrasian Prognosis, Zoe is up in the mode that waits for the … | beschrieben |
| UpdateInfo() | Runs the per-update tracking: Ward Mode toast and switch-off on death, and the last Eukrasian Diagnosis cast. | beschrieben |
| WhmInParty | True when a living White Mage is in the party; tanks at the edge of death and after Holmgang are then left to them. | beschrieben |
| ZoeModeValue | = UseCustomHPThreshold ? ZoeMode : ZoeUsage.AutoPneuma | abgeleitet |
| ZoePepsisReshieldValue | = UseCustomHPThreshold && ZoePepsisReshield | abgeleitet |
| ZoePneumaHealValue | = UseCustomHPThreshold ? ZoePneumaHeal : 0.40f | abgeleitet |
| ZoeWantsPrognosis | = HasZoe && ZoeModeValue == ZoeUsage.SignalOnly && PartyMembersAverHP \>= ZoePneumaHealValue | abgeleitet |
