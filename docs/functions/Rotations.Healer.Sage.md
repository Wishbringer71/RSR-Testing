# Rotations.Healer.Sage

<!-- Written by function_docs.py; changes here are overwritten. -->

Basisklasse des Jobs Sage mit seinen Aktionen und die Rotationen für ihn.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

## BeirutaSGE

Rotation "BeirutaSGE". (abgeleitet)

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
| AttackAbility(IAction, out IAction?) | Asks in this order: SwiftcastPvE, PsychePvE, base.AttackAbility(). | abgeleitet |
| CanDiagnose(IBattleChara?) | = target != null && IsHealableInRange(target, SingleHealRange) && !IsHealBlocked(target) && !HasSingleShield(target) && !HasSingleHealLockoutStatus(target) | abgeleitet |
| CanKardiaTarget(IBattleChara?) | = target != null && !target.IsDead && !target.HasStatus(true, StatusID.Kardion) && target.DistanceToPlayer() \<= KardiaRange | abgeleitet |
| CanReceiveEukrasianDiagnosis(IBattleChara?) | = member != null && !member.IsDead && !HasSingleShield(member) | abgeleitet |
| CanRunHealEngine | = Service.Config.AutoHeal && InCombat && !HasHealingLockout | abgeleitet |
| CanSpendAddersgall(bool) | True when Addersgall may be spent on a heal: always with two or more, never with none; the last one only if Kerachole does not need it or the caller ignores that reserve. | beschrieben |
| CanUseCountdownEukrasianDiagnosis(out IAction?) | Asks in this order: EukrasiaPvE, EukrasianDiagnosisPvE. | abgeleitet |
| CanUseCountdownEukrasianPrognosis(out IAction?) | Asks in this order: EukrasianPrognosisIiPvE, EukrasianPrognosisPvE. | abgeleitet |
| ChoiceEukrasia(out IAction?) | Asks in this order: EukrasianPrognosisIiPvE, EukrasianPrognosisPvE, EukrasianDyskrasiaPvE, DyskrasiaPvE, EukrasianDosisIiiPvE, EukrasianDyskrasiaPvE, DyskrasiaPvE, EukrasianDosisIiPvE, EukrasianDyskrasiaPvE, DyskrasiaPvE … | abgeleitet |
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
| DefenseSingleAbility(IAction, out IAction?) | Asks in this order: TryMitigationSupport(), base.DefenseSingleAbility(). | abgeleitet |
| DiagnosisThrottled | = \_lastDiagnosisCastMs != 0 && Environment.TickCount64 - \_lastDiagnosisCastMs \< DiagnosisThrottleMs | abgeleitet |
| DisplayRotationStatus() | Draws the current and last cleared Eukrasia aim and the movement state in the status window. Does not call the base display. | beschrieben |
| DoAimedEukrasianDosis(out IAction?) | Asks in this order: DoEukrasianDosisIii(), DoEukrasianDosisIi(), DoEukrasianDosis(). | abgeleitet |
| DoEukrasianDiagnosis(out IAction?) | Asks in this order: EukrasiaPvE. | abgeleitet |
| DoEukrasianDosis(out IAction?) | Asks in this order: EukrasiaPvE, EukrasianDosisPvE. | abgeleitet |
| DoEukrasianDosisIi(out IAction?) | Asks in this order: EukrasiaPvE, EukrasianDosisIiPvE. | abgeleitet |
| DoEukrasianDosisIii(out IAction?) | Asks in this order: EukrasiaPvE, EukrasianDosisIiiPvE. | abgeleitet |
| DoEukrasianDyskrasia(out IAction?) | Asks in this order: EukrasiaPvE, EukrasianDyskrasiaPvE. | abgeleitet |
| DoEukrasianPrognosis(out IAction?) | Asks in this order: EukrasiaPvE, EukrasianPrognosisPvE. | abgeleitet |
| DoEukrasianPrognosisIi(out IAction?) | Asks in this order: EukrasiaPvE, EukrasianPrognosisIiPvE. | abgeleitet |
| EffectiveHpRatio(IBattleChara) | = BeirutaHealModel.EffectiveHpRatio(member, WardMode, LandingHotPotency(member)) | abgeleitet |
| EmergencyAbility(IAction, out IAction?) | Asks in this order: TryAccretionAbility(), TryZoePepsisReshield(), ChoiceEukrasia(), ZoePvE, TryHealAbility(), base.EmergencyAbility(). | abgeleitet |
| EmergencyGCD(IAction?, out IAction?) | Asks in this order: base.EmergencyGCD(). | abgeleitet |
| EnemyAggroTarget | Returns the party member of any role that the current target is targeting; null without a target or when it targets nobody in the party. | beschrieben |
| EukrasiaAimIsDamage | True when Eukrasia is being held for a damage spell, any Eukrasian Dosis or Eukrasian Dyskrasia, rather than for a shield. | beschrieben |
| FindLowest(float, Func\<IBattleChara, bool\>) | Returns the living party member with the lowest HP ratio within the range (yalms) that passes the filter; null when none fits. Skips heal-blocked members and, with a White Mage in the party, tanks at critical HP. | beschrieben |
| GeneralAbility(IAction, out IAction?) | Asks in this order: KardiaPvE, TrySwapKardiaBack(), TrySwapKardiaToInjured(), RhizomataPvE, UseBurstMedicine(), base.GeneralAbility(). | abgeleitet |
| GeneralGCD(out IAction?) | Asks in this order: base.GeneralGCD(), TryWardModeGCD(), PneumaPvE, DoEukrasianPrognosisIi(), DoEukrasianPrognosis(), TryHealGCD(), DoEukrasianPrognosisIi(), DoEukrasianPrognosis(), DoEukrasianDiagnosis() … | abgeleitet |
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
| PrepareEarlyEukrasianDosisRefresh(out IAction?) | Asks in this order: DoEukrasianDosisIii(), DoEukrasianDosisIi(), DoEukrasianDosis(). | abgeleitet |
| PrognosisQueued | = HasEukrasia && (\_EukrasiaActionAim == EukrasianPrognosisPvE \|\| \_EukrasiaActionAim == EukrasianPrognosisIiPvE) | abgeleitet |
| QueueDiagnosis(IBattleChara) | Aims Eukrasia at Eukrasian Diagnosis, dropping any other aim, and remembers the member who is to receive it. | beschrieben |
| RaiseGCD(out IAction?) | Asks in this order: EgeiroPvE, base.RaiseGCD(). | abgeleitet |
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
| TryHealAbility(out IAction?) | Asks in this order: TryKrasisOn(), TryTaurocholeOn(), TryDruocholeOn(), TrySoteriaFor(), TryKrasisOn(), PhysisIiPvE, PhysisPvE, IxocholePvE, TryPepsis(), TryMitigationSupport(), TryKrasisOn(), TrySoteriaFor(), TryTaurocholeOn() … | abgeleitet |
| TryHealGCD(out IAction?) | Asks in this order: PneumaPvE, ToxikonPvE, DoEukrasianDiagnosis(). | abgeleitet |
| TryKardiaOn(IBattleChara?, out IAction?) | Offers Kardia on the given member and sets it as the action's target, without the usual CanUse check. False when Kardia is unavailable or the member is dead, out of range or already has the player's Kardion. | beschrieben |
| TryKrasisOn(IBattleChara, out IAction?) | Offers Krasis on the given target unless it already has a Krasis from anyone. False with a null action otherwise. | beschrieben |
| TryMitigationSupport(IBattleChara?, out IAction?) | Asks in this order: TryHaimaOn(), TryTaurocholeOn(), TryKrasisOn(). | abgeleitet |
| TryMovementGCD(out IAction?) | Asks in this order: ToxikonPvE, PhlegmaPvE, MovementPrognosisUseful(), DoEukrasianPrognosisIi(), DoEukrasianPrognosis(), DoAimedEukrasianDosis(). | abgeleitet |
| TryPepsis(out IAction?) | Asks in this order: PepsisPvE. | abgeleitet |
| TrySoteriaFor(IBattleChara, out IAction?) | Asks in this order: SoteriaPvE. | abgeleitet |
| TrySwapKardiaBack(out IAction?) | Asks in this order: TryKardiaOn(). | abgeleitet |
| TrySwapKardiaToInjured(out IAction?) | Asks in this order: TryKardiaOn(). | abgeleitet |
| TryTaurocholeOn(IBattleChara, bool, out IAction?) | Offers Taurochole on the target if the usage setting allows its role, Addersgall may be spent, and neither it nor the player is under the mitigation it shares with Kerachole. | beschrieben |
| TryWardModeGCD(out IAction?) | Asks in this order: EukrasiaPvE, prognosis. | abgeleitet |
| TryZoePepsisReshield(out IAction?) | Asks in this order: PepsisPvE. | abgeleitet |
| UpdateInfo() | Runs the per-update tracking: Ward Mode toast and switch-off on death, and the last Eukrasian Diagnosis cast. | beschrieben |
| WhmInParty | True when a living White Mage is in the party; tanks at the edge of death and after Holmgang are then left to them. | beschrieben |
| ZoeModeValue | = UseCustomHPThreshold ? ZoeMode : ZoeUsage.AutoPneuma | abgeleitet |
| ZoePepsisReshieldValue | = UseCustomHPThreshold && ZoePepsisReshield | abgeleitet |
| ZoePneumaHealValue | = UseCustomHPThreshold ? ZoePneumaHeal : 0.40f | abgeleitet |
| ZoeWantsPrognosis | = HasZoe && ZoeModeValue == ZoeUsage.SignalOnly && PartyMembersAverHP \>= ZoePneumaHealValue | abgeleitet |

## BeirutaSGE.CountdownShieldStrategy

One of None, EukrasianPrognosis, ZoeEukrasianPrognosis, EukrasianDiagnosisKardionTank, EukrasianDiagnosisBothTanks. (abgeleitet)

[BeirutaSGE.cs](../../RotationSolver/Rotations/Healer/Sage/BeirutaSGE.cs)

## BeirutaSGE.KardiaSwapMode

One of None, TanksOnly, Everyone. (abgeleitet)

[BeirutaSGE.cs](../../RotationSolver/Rotations/Healer/Sage/BeirutaSGE.cs)

## BeirutaSGE.OpenerStrategy

One of ToxikonOpener, PneumaOpener. (abgeleitet)

[BeirutaSGE.cs](../../RotationSolver/Rotations/Healer/Sage/BeirutaSGE.cs)

## BeirutaSGE.PhlegmaOpenerTiming

One of ZeroSeconds, ThreeSeconds, SixSeconds. (abgeleitet)

[BeirutaSGE.cs](../../RotationSolver/Rotations/Healer/Sage/BeirutaSGE.cs)

## BeirutaSGE.PotTiming

One of Opener, TwoMinutes. (abgeleitet)

[BeirutaSGE.cs](../../RotationSolver/Rotations/Healer/Sage/BeirutaSGE.cs)

## BeirutaSGE.SwiftcastMovementPriority

One of LastResort, First. (abgeleitet)

[BeirutaSGE.cs](../../RotationSolver/Rotations/Healer/Sage/BeirutaSGE.cs)

## BeirutaSGE.TaurocholeUsage

One of Off, TanksOnly, Anyone. (abgeleitet)

[BeirutaSGE.cs](../../RotationSolver/Rotations/Healer/Sage/BeirutaSGE.cs)

## BeirutaSGE.ZoeUsage

One of AutoPneuma, SignalOnly. (abgeleitet)

[BeirutaSGE.cs](../../RotationSolver/Rotations/Healer/Sage/BeirutaSGE.cs)

## SageRotation

Holds what every Sage rotation shares: Eukrasia, Addersgall and Addersting from the job gauge, status checks, and the settings of all Sage actions in PvE and PvP. (beschrieben)

[SageRotation.HealTarget.cs](../../RotationSolver/Rotations/Healer/Sage/SageRotation.HealTarget.cs) · [SageRotation.Kardia.cs](../../RotationSolver/Rotations/Healer/Sage/SageRotation.Kardia.cs) · [SageRotation.PvP.cs](../../RotationSolver/Rotations/Healer/Sage/SageRotation.PvP.cs) · [SageRotation.cs](../../RotationSolver/Rotations/Healer/Sage/SageRotation.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Addersgall | Gets the amount of Addersgall available. | 1× bestätigt |
| AddersgallEndAfter(float) | Used to determine if the cooldown for the next Addersgall will end within a specified time frame. | 1× bestätigt |
| AddersgallEndAfterGCD(uint, float) | Used to determine if the cooldown for the next Addersgall will end within a specified number of GCDs. | 1× bestätigt |
| AddersgallTime | Gets the seconds until the next Addersgall, after the current GCD. | 1× bestätigt |
| AddersgallTimerRaw | Returns the seconds until the next Addersgall stack, 20 minus the gauge's timer: the gauge counts the time elapsed towards the next stack, from 0 to 20,000 ms. The White Mage's Lily timer is read the same way. | beschrieben |
| Addersting | Gets the amount of Addersting available. | 1× bestätigt |
| DisplayBaseStatus() | Draws Eukrasia, the Addersgall and Addersting stacks, and the seconds to the next Addersgall as text. | beschrieben |
| EukrasiaGcds() | Returns what Eukrasia costs ahead of a DoT, as a share of an ordinary GCD: one second over the GCD's length, 0 while Eukrasia is already up. | beschrieben |
| GroupHealOverTimeAnswers(int, float) | Physis, later Physis II (concept 07, "Wann der Gruppen-HoT des Jobs die Reinigung ersetzt", A1371). | 1× bestätigt |
| HasEukrasia | Gets a value indicating whether Eukrasia is activated. Eukrasia = 1, none = 0 | 1× bestätigt |
| HasKardia | Player has Kardia. | 1× bestätigt |
| KardiaDue() | Kardia is due while no member carries the player's Kardion, or while another living member than its bearer has held the aggro that weighs most for a GCD (concept 01, SGE, "Kardia folgt der Aggro", A567, A1362). | 1× bestätigt |
| KardionMovesPvP | True while Kardion belongs on another member in reach, whom it records as the wanted target for Kardia: an attacked member in the critical class, else whom more enemies have as their target than the bearer; at a tie it stays (concept 25 … | beschrieben |
| MedicineType | = MedicineType.Mind | abgeleitet |
| ModifyDiagnosisPvE(ref ActionSetting) | Settings of the action DiagnosisPvE: sets TargetType, ActionCheck, GCDSingleHeal, IsFriendly. | abgeleitet |
| ModifyDosisIiiPvE(ref ActionSetting) | Settings of the action DosisIiiPvE: sets IsFriendly, ActionCheck. | abgeleitet |
| ModifyDosisIiiPvP(ref ActionSetting) | Settings of the action DosisIiiPvP: changes nothing. | abgeleitet |
| ModifyDosisIiPvE(ref ActionSetting) | Settings of the action DosisIiPvE: sets IsFriendly, ActionCheck. | abgeleitet |
| ModifyDosisPvE(ref ActionSetting) | Settings of the action DosisPvE: sets IsFriendly, ActionCheck. | abgeleitet |
| ModifyDruocholePvE(ref ActionSetting) | Settings of the action DruocholePvE: sets ActionCheck, IsFriendly. | abgeleitet |
| ModifyDyskrasiaIiPvE(ref ActionSetting) | Settings of the action DyskrasiaIiPvE: sets CreateConfig, ActionCheck. | abgeleitet |
| ModifyDyskrasiaPvE(ref ActionSetting) | Settings of the action DyskrasiaPvE: sets ActionCheck, CreateConfig, IsFriendly. | abgeleitet |
| ModifyEgeiroPvE(ref ActionSetting) | Settings of the action EgeiroPvE: sets IsFriendly, ActionCheck. | abgeleitet |
| ModifyEukrasianDiagnosisPvE(ref ActionSetting) | Settings of the action EukrasianDiagnosisPvE: sets TargetStatusProvide, TargetType, StatusFromSelf, IsFriendly, CreateConfig. | abgeleitet |
| ModifyEukrasianDosisIiiPvE(ref ActionSetting) | Settings of the action EukrasianDosisIiiPvE: sets TargetStatusProvide, Dot, CreateConfig, IsFriendly. | abgeleitet |
| ModifyEukrasianDosisIiiPvP(ref ActionSetting) | Settings of the action EukrasianDosisIiiPvP: sets ActionCheck. | abgeleitet |
| ModifyEukrasianDosisIiPvE(ref ActionSetting) | Settings of the action EukrasianDosisIiPvE: sets TargetStatusProvide, Dot, CreateConfig, IsFriendly. | abgeleitet |
| ModifyEukrasianDosisPvE(ref ActionSetting) | Settings of the action EukrasianDosisPvE: sets TargetStatusProvide, Dot, CreateConfig, IsFriendly. | abgeleitet |
| ModifyEukrasianDyskrasiaPvE(ref ActionSetting) | Settings of the action EukrasianDyskrasiaPvE: sets TargetStatusProvide, Dot, CreateConfig. | abgeleitet |
| ModifyEukrasianPrognosisIiPvE(ref ActionSetting) | Settings of the action EukrasianPrognosisIiPvE: sets StatusProvide, StatusFromSelf, IsFriendly, TargetType, CreateConfig. | abgeleitet |
| ModifyEukrasianPrognosisPvE(ref ActionSetting) | Settings of the action EukrasianPrognosisPvE: sets StatusProvide, StatusFromSelf, IsFriendly, CreateConfig. | abgeleitet |
| ModifyEukrasiaPvE(ref ActionSetting) | Settings of the action EukrasiaPvE: sets ActionCheck, StatusProvide, IsFriendly, CreateConfig. | abgeleitet |
| ModifyEukrasiaPvP(ref ActionSetting) | Settings of the action EukrasiaPvP: sets StatusProvide, IsFriendly. | abgeleitet |
| ModifyHaimaPvE(ref ActionSetting) | Settings of the action HaimaPvE: sets StatusProvide, IsFriendly. | abgeleitet |
| ModifyHolosPvE(ref ActionSetting) | Settings of the action HolosPvE: sets IsFriendly, TargetType, CreateConfig. | abgeleitet |
| ModifyIcarusPvE(ref ActionSetting) | Settings of the action IcarusPvE: sets SpecialType. | abgeleitet |
| ModifyIcarusPvP(ref ActionSetting) | Settings of the action IcarusPvP: sets SpecialType. | abgeleitet |
| ModifyIxocholePvE(ref ActionSetting) | Settings of the action IxocholePvE: sets ActionCheck, IsFriendly, TargetType, CreateConfig. | abgeleitet |
| ModifyKardiaPvE(ref ActionSetting) | Settings of the action KardiaPvE: sets TargetType, TargetStatusProvide, ActionCheck, CreateConfig, IsFriendly. | abgeleitet |
| ModifyKardiaPvP(ref ActionSetting) | Settings of the action KardiaPvP: sets StatusProvide, TargetStatusProvide, TargetType. | abgeleitet |
| ModifyKeracholePvE(ref ActionSetting) | Settings of the action KeracholePvE: sets ActionCheck, StatusProvide, IsFriendly, TargetType, CreateConfig. | abgeleitet |
| ModifyKrasisPvE(ref ActionSetting) | Settings of the action KrasisPvE: sets StatusProvide, IsFriendly, HealsWithNextGcd, TargetType. | abgeleitet |
| ModifyPanhaimaPvE(ref ActionSetting) | Settings of the action PanhaimaPvE: sets StatusProvide, UnlockedByQuestID, IsFriendly, TargetType, CreateConfig. | abgeleitet |
| ModifyPepsisPvE(ref ActionSetting) | Settings of the action PepsisPvE: sets StatusNeed, IsFriendly, TargetType, CreateConfig. | abgeleitet |
| ModifyPhilosophiaPvE(ref ActionSetting) | Settings of the action PhilosophiaPvE: sets StatusProvide, TargetStatusProvide, IsFriendly, TargetType, CreateConfig. | abgeleitet |
| ModifyPhlegmaIiiPvE(ref ActionSetting) | Settings of the action PhlegmaIiiPvE: sets CreateConfig, IsFriendly. | abgeleitet |
| ModifyPhlegmaIiiPvP(ref ActionSetting) | Settings of the action PhlegmaIiiPvP: sets CreateConfig. | abgeleitet |
| ModifyPhlegmaIiPvE(ref ActionSetting) | Settings of the action PhlegmaIiPvE: sets CreateConfig, IsFriendly. | abgeleitet |
| ModifyPhlegmaPvE(ref ActionSetting) | Settings of the action PhlegmaPvE: sets CreateConfig, IsFriendly. | abgeleitet |
| ModifyPhysisIiPvE(ref ActionSetting) | Settings of the action PhysisIiPvE: sets IsFriendly, TargetType, CreateConfig. | abgeleitet |
| ModifyPhysisPvE(ref ActionSetting) | Settings of the action PhysisPvE: sets IsFriendly, CreateConfig. | abgeleitet |
| ModifyPneumaPvE(ref ActionSetting) | Settings of the action PneumaPvE: sets CreateConfig, IsFriendly. | abgeleitet |
| ModifyPneumaPvP(ref ActionSetting) | Settings of the action PneumaPvP: sets CreateConfig. | abgeleitet |
| ModifyPrognosisPvE(ref ActionSetting) | Settings of the action PrognosisPvE: sets IsFriendly, ActionCheck, CreateConfig. | abgeleitet |
| ModifyPsychePvE(ref ActionSetting) | Settings of the action PsychePvE: sets CreateConfig, IsFriendly. | abgeleitet |
| ModifyPsychePvP(ref ActionSetting) | Settings of the action PsychePvP: sets CreateConfig. | abgeleitet |
| ModifyRhizomataPvE(ref ActionSetting) | Settings of the action RhizomataPvE: sets ActionCheck, IsFriendly, TargetType. | abgeleitet |
| ModifySoteriaPvE(ref ActionSetting) | Settings of the action SoteriaPvE: sets StatusProvide, TargetType, IsFriendly, HealsWithNextGcd, ActionCheck. | abgeleitet |
| ModifyTaurocholePvE(ref ActionSetting) | Settings of the action TaurocholePvE: sets ActionCheck, IsFriendly, TargetStatusProvide, CreateConfig. | abgeleitet |
| ModifyToxikonIiPvE(ref ActionSetting) | Settings of the action ToxikonIiPvE: sets ActionCheck, CreateConfig, IsFriendly. | abgeleitet |
| ModifyToxikonIiPvP(ref ActionSetting) | Settings of the action ToxikonIiPvP: sets ActionCheck, TargetStatusProvide, CreateConfig. | abgeleitet |
| ModifyToxikonPvE(ref ActionSetting) | Settings of the action ToxikonPvE: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifyToxikonPvP(ref ActionSetting) | Settings of the action ToxikonPvP: sets TargetStatusProvide, CreateConfig. | abgeleitet |
| ModifyZoePvE(ref ActionSetting) | Settings of the action ZoePvE: sets StatusProvide, IsFriendly, TargetType. | abgeleitet |
| MoveForwardAbility(IAction, out IAction?) | Asks in this order: IcarusPvE, base.MoveForwardAbility(). | abgeleitet |
| Raise | = EgeiroPvE | abgeleitet |
| SingleTargetFiller() | Returns the potency of the best single-target filler at the player's current level (Dosis up to Dosis III), for DoT break-even checks. | beschrieben |

## SGE_DefaultPVP

Rotation "Default PVP". (abgeleitet)

[SGE_Default.PVP.cs](../../RotationSolver/Rotations/Healer/Sage/SGE_Default.PVP.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AttackAbility(IAction, out IAction?) | Asks in this order: DiabrosisPvP, ToxikonIiPvP, ToxikonPvP, base.AttackAbility(). | abgeleitet |
| DefenseSingleGCD(out IAction?) | Asks in this order: StoneskinIiPvP, base.DefenseSingleGCD(). | abgeleitet |
| EmergencyAbility(IAction, out IAction?) | Asks in this order: KardiaPvP, base.EmergencyAbility(). | abgeleitet |
| GeneralGCD(out IAction?) | Asks in this order: PsychePvP, PneumaPvP, PhlegmaIiiPvP, EukrasiaPvP, DosisIiiPvP, base.GeneralGCD(). | abgeleitet |
| HealSingleGCD(out IAction?) | Asks in this order: HaelanPvP, base.HealSingleGCD(). | abgeleitet |

## SGE_Reborn

Rotation "Reborn". (abgeleitet)

[SGE_Reborn.Toxikon.cs](../../RotationSolver/Rotations/Healer/Sage/SGE_Reborn.Toxikon.cs) · [SGE_Reborn.Universal.cs](../../RotationSolver/Rotations/Healer/Sage/SGE_Reborn.Universal.cs) · [SGE_Reborn.cs](../../RotationSolver/Rotations/Healer/Sage/SGE_Reborn.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AttackAbility(IAction, out IAction?) | Asks in this order: PsychePvE, base.AttackAbility(). | abgeleitet |
| BurstMedicineWindow | = GroupBurstWindow | abgeleitet |
| CanHealAreaSpell | = base.CanHealAreaSpell && GcdHealsAllowed(GCDHeal) | abgeleitet |
| CanHealSingleSpell | = base.CanHealSingleSpell && GcdHealsAllowed(GCDHeal) | abgeleitet |
| ChoiceEukrasia() | Chooses the spell the next Eukrasia is for: party shield, single shield, pull or pause barrier, Eukrasian Dyskrasia, then Eukrasian Dosis. Keeps the earlier choice when nothing fits. | beschrieben |
| ClearEukrasia() | Clears the planned Eukrasian action, remembering it as the last one, with its target and mark. Out of combat with no enemy in reach it also takes the Eukrasia status off the player. Does nothing while no action is planned. | beschrieben |
| CountDownAction(float) | Picks the pre-pull action by the seconds left: the opener's Pneuma or Toxikon, the tincture, and Eukrasia with the Dosis as its follow-up in the last five seconds. Falls back to the base countdown. | beschrieben |
| CountdownDosisAim() | Returns the highest Eukrasian Dosis that is learned and enabled; null when there is none. | beschrieben |
| DefenseAreaAbility(IAction, out IAction?) | Asks in this order: base.DefenseAreaAbility(), PhysisIiPvE, PanhaimaPvE, KeracholePvE, HolosPvE, base.DefenseAreaAbility(). | abgeleitet |
| DefenseSingleAbility(IAction, out IAction?) | Asks in this order: HaimaPvE, TaurocholePvE, PanhaimaPvE, KeracholePvE, HolosPvE, base.DefenseSingleAbility(). | abgeleitet |
| DisplayRotationStatus() | Draws the current Eukrasia target spell and the last one dropped as text. | beschrieben |
| DoEukrasianDiagnosis(out IAction?) | Works off a planned Eukrasian Diagnosis: presses Eukrasia first while it is not up, then the spell itself, on the kind of target kept with the plan. | beschrieben |
| DoEukrasianDosis(out IAction?) | Asks in this order: EukrasiaPvE, EukrasianDosisPvE. | abgeleitet |
| DoEukrasianDosisIi(out IAction?) | Asks in this order: EukrasiaPvE, EukrasianDosisIiPvE. | abgeleitet |
| DoEukrasianDosisIii(out IAction?) | Works off a planned Eukrasian Dosis III: presses Eukrasia first while it is not up, then the spell itself, also before it is due when it was planned because no cast can start. | beschrieben |
| DoEukrasianDyskrasia(out IAction?) | Works off a planned Eukrasian Dyskrasia: presses Eukrasia first while it is not up, then the spell itself. Returns false when another Eukrasian action or none is planned, or when neither can be used. | beschrieben |
| DoEukrasianPrognosis(out IAction?) | Works off a planned Eukrasian Prognosis: presses Eukrasia first while it is not up, then the spell itself. Returns false when another Eukrasian action or none is planned, or when neither can be used. | beschrieben |
| DoEukrasianPrognosisIi(out IAction?) | Works off a planned Eukrasian Prognosis II: presses Eukrasia first while it is not up, then the spell itself. Returns false when another Eukrasian action or none is planned, or when neither can be used. | beschrieben |
| DosisWhileCastBlocked() | Returns whether renewing the level's Eukrasian Dosis before it is due pays now, because no spell with a cast time can start. | beschrieben |
| EmergencyAbility(IAction, out IAction?) | Asks in this order: ZoePvE, base.EmergencyAbility(). | abgeleitet |
| EukrasianDosisAtLevel | Returns the Eukrasian Dosis of the current level: Eukrasian Dosis III, II or the first one, whichever is the highest learned. | beschrieben |
| GeneralAbility(IAction, out IAction?) | Asks in this order: DruocholePvE, KardiaPvE, RhizomataPvE, SoteriaPvE, base.GeneralAbility(). | abgeleitet |
| GeneralGCD(out IAction?) | Asks in this order: base.GeneralGCD(), DoEukrasianPrognosisIi(), DoEukrasianPrognosis(), DoEukrasianDiagnosis(), PneumaPvE, PhlegmaPvE, DyskrasiaPvE, ToxikonPvE, DoEukrasianDyskrasia(), DoEukrasianDosisIii(), DoEukrasianDosisIi() … | abgeleitet |
| HealAreaAbility(IAction, out IAction?) | Asks in this order: PepsisPvE, KeracholePvE, IxocholePvE, PhysisIiPvE, PhysisPvE, HolosPvE, base.HealAreaAbility(). | abgeleitet |
| HealAreaGCD(out IAction?) | Asks in this order: base.HealAreaGCD(), DyskrasiaPvE, PneumaPvE, EukrasianPrognosisPvE, EukrasiaPvE, PrognosisPvE, base.HealAreaGCD(). | abgeleitet |
| HealSingleAbility(IAction, out IAction?) | Asks in this order: KrasisPvE, PhilosophiaPvE, TaurocholePvE, DruocholePvE, SoteriaPvE, HaimaPvE, PhysisIiPvE, PhysisPvE, HolosPvE, PanhaimaPvE, base.HealSingleAbility(). | abgeleitet |
| HealSingleGCD(out IAction?) | Asks in this order: base.HealSingleGCD(), EukrasianDiagnosisPvE, EukrasiaPvE, DiagnosisPvE, base.HealSingleGCD(). | abgeleitet |
| KrasisAhead(IBaseAction, ref IAction?) | Puts Krasis on the tank ahead of the ability that heals them, in act's place; always true, the heal follows in the next weave. | 1× bestätigt |
| OnFrameUpdate() | Decides each frame which spell the next Eukrasia is for. Keeps the countdown's choice until it is used up or the countdown was cancelled, and drops Eukrasia when it stands in combat for 2 seconds with no GCD coming. | beschrieben |
| OwnBarriers() | Counts the party members who carry an Eukrasian Diagnosis barrier from the player. | beschrieben |
| PauseBarrierDue(out TargetType) | In a pause of the fight a barrier costs no damage, and once it breaks it grants the Toxikon that fills a GCD in a later move (concept 03, "K6 – Aufbauende Abläufe je Job", A1472): the tank first, whose barrier breaks on the first hits … | 1× bestätigt |
| ProtectiveAbility(IAction, out IAction?) | Asks in this order: PanhaimaPvE, base.ProtectiveAbility(). | abgeleitet |
| PullBarrierDue() | Out of combat ClearEukrasia takes Eukrasia off again while no enemy is in reach of the sage, so the pre-pull barrier waits until one is - otherwise Eukrasia would be pressed and removed in turn. | 1× bestätigt |
| RaiseGCD(out IAction?) | Asks in this order: EgeiroPvE, base.RaiseGCD(). | abgeleitet |
| SetEukrasia(IBaseAction) | Sets the Eukrasian action planned next and clears the mark for a Dosis renewed while no cast can start. Does nothing when the action is null or while the last GCD used was the action planned so far. | beschrieben |
| SwiftRaisePending | No GCD method spends the Swiftcast kept for a raise, while the option for it is on. | 1× bestätigt |
| TargetsHit(IBaseAction) | A single-target action lists no affected enemies and hits its target. | 1× bestätigt |
| ToxikonOver(IBaseAction, ref IAction?) | Puts Toxikon in the place of the filler that is about to go, where it deals more: against a pack it always does, and kept for movement alone it stayed on a full gauge while Dyskrasia, instant itself, took every GCD. | 1× bestätigt |

## SGE_Reborn.OpenerStrategy

One of ToxikonOpener, PneumaOpener. (abgeleitet)

[SGE_Reborn.cs](../../RotationSolver/Rotations/Healer/Sage/SGE_Reborn.cs)
