# Rotations.Healer.Scholar

<!-- Written by function_docs.py; changes here are overwritten. -->

Basisklasse des Jobs Scholar mit seinen Aktionen und die Rotationen für ihn.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

## BeirutaSCH

Rotation "BeirutaSCH". (abgeleitet)

[BeirutaSCH.cs](../../RotationSolver/Rotations/Healer/Scholar/BeirutaSCH.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AccretionGroupHealBlocked | = BeirutaAccretion.GroupHealBlocked(PartyMembers) | abgeleitet |
| AccretionLinkBlocked(IBattleChara) | = DataCenter.IsInDMU && member.HasStatus(false, StatusID.Accretion) | abgeleitet |
| AetherflowSpendGcds | = (uint)SCHAetherFlowStacks + 1 | abgeleitet |
| AnyCritical(float) | True when any living, not heal-blocked party member within the range (yalms) is below the critical HP ratio. | beschrieben |
| AnyPartyMemberDead | True when at least one party member is dead. | beschrieben |
| AoeEmergency | = AoeNeeded(IndomitabilityRange, 0f) \|\| (AnyCritical(IndomitabilityRange) && AoeNeeded(IndomitabilityRange, IndomitabilityHp)) | abgeleitet |
| AoeNeeded(float, float) | = CountInjured(range, threshold) \>= AoeInjuredCount | abgeleitet |
| AoeThreshold(float, float, float) | = BeirutaHealModel.Threshold(potency, HealBoost, WardMode, UseCustomHPThreshold, customWardOff, PartyMembers, wardOffCap) | abgeleitet |
| AttackAbility(IAction, out IAction?) | Asks in this order: SwiftcastPvE, TryPriorityWeaves(), EnergyDrainPvE, UseBurstMedicine(), base.AttackAbility(). | abgeleitet |
| AttackableHostilesInRangeOf(float) | Counts attackable enemies closer to the player than the given range in yalms; 0 without a target list. | beschrieben |
| CalculateExpectedHpToLive12Seconds() | Estimates the damage the party deals in twelve seconds, in HP, as a fixed share of the player's max HP per member and second; dead members count too. Returns 1 without a player. | beschrieben |
| CanPressRecitation | = RecitationForHealingAllowed && !HasRecitation && RecitationPvE.EnoughLevel && RecitationPvE.IsEnabled && !RecitationPvE.Cooldown.IsCoolingDown | abgeleitet |
| CanRunHealEngine | = Service.Config.AutoHeal && InCombat | abgeleitet |
| CanSpendAetherflow | = SCHAetherFlowStacks \>= 2 \|\| (SCHAetherFlowStacks == 1 && !SacredSoilReserve) | abgeleitet |
| CanStartDeploymentChain() | = DeploymentTacticsReadySoon && DeploymentAdloTarget() != null | abgeleitet |
| CanUseCountdownShieldGCD(out IAction?) | Asks in this order: ConcitationPvE, SuccorPvE. | abgeleitet |
| CanUseCurrentBio(out IAction?, bool) | Asks in this order: BiolysisPvE, BioIiPvE, BioPvE. | abgeleitet |
| ChainStratagemOpenerSeconds | = ChainStratagemOpener switch { ChainStratagemOpenerTiming.ZeroSeconds =\> 0f, ChainStratagemOpenerTiming.ThreeSeconds =\> 3f, \_ =\> 5f, } | abgeleitet |
| CoHealerBigHealSoon | True when a large delayed Astrologian heal is about to land: a living member has Giant Dominance or Macrocosmos, or Earthly Dominance with only seconds left. | beschrieben |
| CountDownAction(float) | Turns Ward Mode off and returns the pre-pull action by remaining time: Summon Eos, Ruin timed to the pull, opener Chain Stratagem, potion, or the steps of the chosen shield strategy. Null during the first second of a countdown. | beschrieben |
| CountdownDelayPassed(float) | Returns true once the same countdown has been seen for about a second. Restarts the wait when calls stop for half a second or the remaining time jumps up, so it writes the tracking fields on every call. | beschrieben |
| CountdownTanksInOrder() | Returns the living tanks in the order for the countdown Adloquium: by the configured job priority, with tanks in stance first if the setting says so. Tanks of unlisted jobs come last in their group. | beschrieben |
| CountInjured(float, float) | Counts living party members within the range (yalms) who are not heal-blocked and count as injured: under half HP, or effective HP including incoming HoTs below the threshold (0..1). | beschrieben |
| CountInjuredAroundPet(float, float) | Counts injured, living, not heal-blocked members within the radius (yalms) of the fairy or Seraph rather than of the player. 0 when no pet is out. | beschrieben |
| CountsAsInjured(IBattleChara, float) | = member.GetHealthRatio() \< BeirutaHealModel.AlwaysInjuredHp \|\| EffectiveHpRatio(member) \< threshold | abgeleitet |
| CountUnshielded(float) | Counts living party members within the range (yalms) with neither Galvanize nor Eukrasian Prognosis from anyone. | beschrieben |
| CurrentTargetBioMissingOrEnding(float) | True when the current target lacks the player's own Bio of the highest learned rank or it ends within the given seconds. False without a target. | beschrieben |
| CurrentTargetInLast5sOfChainStratagem | True when the current target has this player's Chain Stratagem and it ends within five seconds. | beschrieben |
| DefenseAreaGCD(out IAction?) | Asks in this order: base.DefenseAreaGCD(), ConcitationPvE, SuccorPvE, base.DefenseAreaGCD(). | abgeleitet |
| DefenseSingleAbility(IAction, out IAction?) | Asks in this order: TryExcogitationOn(), TryProtractionOn(), base.DefenseSingleAbility(). | abgeleitet |
| DeploymentAdloDone | = IsCastingDeploymentAdlo \|\| DeploymentAdloUsedAt != null | abgeleitet |
| DeploymentAdloTarget() | Returns who gets the Adloquium that will be spread: the lowest non-tank with the player's Protraction, else the lowest injured non-tank, else the player. | beschrieben |
| DeploymentAdloUsedAt | Returns when the latest Adloquium or Manifestation since the start of the last Deployment Tactics chain was used (UTC); null if there was none or no chain has started yet. | beschrieben |
| DeploymentChainActive | = \_deploymentChainStartedAtMs != 0 && Environment.TickCount64 - \_deploymentChainStartedAtMs \< DeploymentChainWindowMs | abgeleitet |
| DeploymentChainNeedsRecitation | = \_deploymentChainUsesRecitation | abgeleitet |
| DeploymentChainWantsRecitation | = RecitationPvE.EnoughLevel | abgeleitet |
| DeploymentGalvanizeTarget | Returns the member holding the fresh Galvanize from the chain's Adloquium, recognised by its remaining time, with the planned target checked first. Null before the cast or when no such shield is found. | beschrieben |
| DeploymentSignalActive | True while any trigger enabled for Deployment Tactics is seen: own Protraction, Recitation, Surecast, Sprint or Swiftcast (not for a raise), Fey Illumination, or the raidwide warning. | beschrieben |
| DeploymentTacticsReadySoon | = DeploymentTacticsPvE.EnoughLevel && DeploymentTacticsPvE.Cooldown.WillHaveOneChargeGCD(2) | abgeleitet |
| DissipationSoonForAetherpact | = DissipationUsable && DissipationPvE.Cooldown.WillHaveOneCharge(AetherpactDissipationLeadSeconds) | abgeleitet |
| DissipationUsable | = IsBurst && DissipationPvE.EnoughLevel && DissipationPvE.IsEnabled | abgeleitet |
| EffectiveHpRatio(IBattleChara) | = BeirutaHealModel.EffectiveHpRatio(member, WardMode, LandingHotPotency(member)) | abgeleitet |
| EmergencyAbility(IAction, out IAction?) | Asks in this order: TryPriorityWeaves(), TryAccretionAbility(), RecitationPvE, SwiftcastPvE, ConsolationPvE, TryHealAbility(), ConsolationPvE, base.EmergencyAbility(). | abgeleitet |
| EmergencyGCD(IAction?, out IAction?) | Asks in this order: base.EmergencyGCD(). | abgeleitet |
| EnemyAggroTank | Returns the tank in the party that the player's current target is targeting; null without a target or when it targets someone else. | beschrieben |
| EnergyDrainStacksToKeep | = EnergyDrainUsage switch { EnergyDrainStrategy.AllInBurst =\> 0, EnergyDrainStrategy.LeaveOne =\> 1, EnergyDrainStrategy.LeaveTwo =\> 2, \_ =\> 3, } | abgeleitet |
| ExcogitationTankHealValue | = UseCustomHPThreshold ? ExcogitationTankHeal : 0.5f | abgeleitet |
| FairyAwayWindow(IBaseAction, float) | True while the fairy is still expected back from the given action (Dissipation or Summon Seraph): it was used within the duration in seconds plus a grace period and the player has not died since. | beschrieben |
| FairyReturning | = FairyAwayWindow(DissipationPvE, DissipationDuration) \|\| FairyAwayWindow(SummonSeraphPvE, SeraphDuration) | abgeleitet |
| FindLowest(float, Func\<IBattleChara, bool\>) | Returns the living party member with the lowest HP ratio within the range (yalms) that passes the filter; null when none fits. Skips heal-blocked members and, with a White Mage in the party, tanks at critical HP. | beschrieben |
| FirstConsolationAsapValue | = !UseCustomHPThreshold \|\| UseFirstConsolationAsapWhenSeraphIsOut | abgeleitet |
| FreeMovementInstantAvailable(int, float) | True when an instant better than Ruin II is available while moving: Art of War on two or more enemies, a useful Accession outside burst, or an early Biolysis refresh. | beschrieben |
| FreshAetherflowSoon | = AetherflowPvE.Cooldown.WillHaveOneChargeGCD(AetherflowSpendGcds) \|\| (DissipationUsable && DissipationPvE.Cooldown.WillHaveOneChargeGCD(AetherflowSpendGcds)) | abgeleitet |
| GeneralGCD(out IAction?) | Asks in this order: base.GeneralGCD(), TryUseDeploymentAdloquium(), TryEmergencyTacticsGCD(), TryWardModeGCD(), TryHealGCD(), SummonEosPvE, CanUseCurrentBio(), BioPvE, RuinPvE, BioPvE, BioIiPvE, RuinPvE, BioIiPvE, ArtOfWarPvE, RuinPvE … | abgeleitet |
| GetAoWBreakevenTargets() | Returns the number of nearby enemies from which Art of War beats applying the DoT, by learned traits. Returns 100 while Art of War is not learned. | beschrieben |
| HasAngelsWhisper | = HasPartyMemberWithOwnStatus(StatusID.AngelsWhisper) | abgeleitet |
| HasDefenseAreaSignal | = MergedStatus.HasFlag(AutoStatus.DefenseArea) | abgeleitet |
| HasFreshBigMitigation(IBattleChara) | True when the member has one of the listed tank cooldowns (Rampart or a 30-40% mitigation) that was pressed only seconds ago, judged from the status time left. | beschrieben |
| HasGalvanize | = StatusHelper.PlayerHasStatus(true, StatusID.Galvanize) | abgeleitet |
| HasPartyMemberWithOwnStatus(StatusID) | True when any party member, dead or alive, carries the given status from this player. | beschrieben |
| HasPartyShield(IBattleChara) | = member.HasStatus(false, StatusID.Galvanize, StatusID.EukrasianPrognosis) | abgeleitet |
| HasProtraction | = StatusHelper.PlayerHasStatus(true, StatusID.Protraction) | abgeleitet |
| HasSeraphism | = StatusHelper.PlayerHasStatus(true, StatusID.Seraphism) | abgeleitet |
| HasSufficientMovement | = InCombat && IsMoving && MovingTime \> MovementTimeThreshold | abgeleitet |
| HasWhisperingDawn | = HasPartyMemberWithOwnStatus(StatusID.WhisperingDawn) | abgeleitet |
| HealBoost | = HasDissipation ? DissipationBoost : 1f | abgeleitet |
| HoldAoe | = AccretionGroupHealBlocked \|\| (CoHealerBigHealSoon && !AnyCritical(SingleHealRange)) | abgeleitet |
| InChainStratagemBurstWindow | = ChainStratagemPvE.EnoughLevel && ChainStratagemPvE.Cooldown.IsCoolingDown && !ChainStratagemPvE.Cooldown.WillHaveOneCharge(100f) | abgeleitet |
| InDamageBurst | = InChainStratagemBurstWindow \|\| IsPartyBurst | abgeleitet |
| IndomitabilityHp | Returns the HP ratio below which members count for Indomitability. With Recitation available for healing and Ward Mode off it is the full-use line and the custom setting is not read. | beschrieben |
| InFirst20sAfterChainStratagem | = \_chainStratagemUsedAtMs != 0 && Environment.TickCount64 - \_chainStratagemUsedAtMs \< ChainStratagemDotRefreshMs | abgeleitet |
| InFirst5sAfterAdloquium | = \_adloquiumUsedAtMs != 0 && Environment.TickCount64 - \_adloquiumUsedAtMs \< DeploymentTacticsAfterAdloquiumWindowMs | abgeleitet |
| InFirst5sAfterChainStratagem | = \_chainStratagemUsedAtMs != 0 && Environment.TickCount64 - \_chainStratagemUsedAtMs \< ChainStratagemBanefulBlockMs | abgeleitet |
| IsCastingDeploymentAdlo | True while the player is casting Adloquium or Manifestation, whatever it is meant for. | beschrieben |
| IsFreshMitigatingTank(IBattleChara) | = IsTankMember(member) && !IsHealBlocked(member) && HasFreshBigMitigation(member) | abgeleitet |
| IsHealableInRange(IBattleChara?, float) | = member != null && !member.IsDead && member.DistanceToPlayer() \<= range | abgeleitet |
| IsHealBlocked(IBattleChara) | True when healing the member is pointless: Hallowed Ground, Superbolide or Living Dead is up, or Holmgang, which blocks to its end with a White Mage in the party and otherwise until its last second. | beschrieben |
| IsJustOffUndead(IBattleChara) | = !WhmInParty && member.HasStatus(false, UndeadStatus) && member.StatusTime(false, UndeadStatus) \<= UndeadReleaseSeconds | abgeleitet |
| IsMovementPreferredNextGCD(IAction) | True when the next GCD is Art of War, Manifestation, Accession or a Bio rank, so Swiftcast for movement would be wasted. False for null. | beschrieben |
| IsPartyBurst | = PartyHasStatus(static id =\> PartyRaidBuffStatusIds.Contains(id)) | abgeleitet |
| IsPartyMedicated | = PartyHasStatus(static id =\> id == (uint)StatusID.Medicated) | abgeleitet |
| IsTankMember(IBattleChara) | = member.IsJobCategory(JobRole.Tank) | abgeleitet |
| LandingHotPotency(IBattleChara) | Returns the HoT potency of a just used Whispering Dawn that has not yet shown up as a status on the member; 0 if none is pending or the member is dead or too far from the player. | beschrieben |
| MostPartyVeiled() | True when at least half of the living members in fairy heal range of the player carry Seraphic Veil; false when nobody is in range. | beschrieben |
| MovementAccessionUseful | = HasSeraphism && !HasGalvanize && CountInjured(SuccorRange, MovementShieldHealHp) \>= AoeInjuredCount | abgeleitet |
| MovementBiolysisDue(float, int) | True when Biolysis should be renewed early on the move: setting on, sustained movement, target HP at least the given value, DoT missing or low, and fewer enemies nearby than Art of War needs to beat it. | beschrieben |
| MovingPastGrace | = InCombat && IsMoving && MovingTime \> MovementGraceSeconds | abgeleitet |
| NonTankTopUp | Returns the lowest non-tank worth a single top-up heal in Ward Mode once all non-tanks in range are shielded. Null outside Ward Mode, or when enough are low for an AoE heal. | beschrieben |
| OnTerritoryChanged() | Turns Ward Mode off on a zone change, then runs the base handling. | beschrieben |
| OpenerWeaveHold | = \_openerBuffSentMs != 0 && Environment.TickCount64 - \_openerBuffSentMs \< OpenerWeaveHoldMs && !IsLastGCD(true, BiolysisPvE, BioIiPvE, BioPvE) | abgeleitet |
| PartyHasStatus(Func\<uint, bool\>) | True when any party member carries a status whose id satisfies the predicate, whoever applied it; dead members are not excluded. | beschrieben |
| ProtectRecitationForDeployment | = HasRecitation && DeploymentChainActive | abgeleitet |
| ProtractionHelpAllowed | = ProtractionUsageValue != ProtractionUsageStrategy.SignalOnly | abgeleitet |
| ProtractionUsageValue | = UseCustomHPThreshold ? ProtractionUsage : ProtractionUsageStrategy.Both | abgeleitet |
| RaiseGCD(out IAction?) | Asks in this order: ResurrectionPvE, base.RaiseGCD(). | abgeleitet |
| RecitationAvailableForHealing | = HasRecitation && RecitationForHealingAllowed | abgeleitet |
| RecitationForHealingAllowed | = !RestrictRecitation && !SignalRecitation && !DeploymentChainActive | abgeleitet |
| RecitationReadyForChain | = HasRecitation \|\| RecitationPvE.Cooldown.WillHaveOneChargeGCD(1) | abgeleitet |
| SacredSoilReserve | = SacredSoilPvE.EnoughLevel && !FreshAetherflowSoon && SacredSoilPvE.Cooldown.WillHaveOneCharge(Math.Max(5f, AetherflowPvE.Cooldown.RecastTimeRemainOneCharge)) | abgeleitet |
| SeraphismAoeHealNeeded | = HasSeraphism && !HoldAoe && CountInjured(SuccorRange, AoeThreshold(AccessionPotency, AccessionHeal, AccessionWardOffCap)) \>= AoeInjuredCount | abgeleitet |
| ShouldDeferToRaise() | = (HasSwift \|\| IsLastAction(ActionID.SwiftcastPvE)) && MergedStatus.HasFlag(AutoStatus.Raise) | abgeleitet |
| ShouldRemoveAetherpact() | True when Aetherpact should be ended because its target is dead, invulnerable or healed high enough. Always false during a damage burst. | beschrieben |
| ShouldSwiftcastForAdloquium() | = SwiftForDeploymentValue && !HasSeraphism && HasSufficientMovement && SwiftcastAvailable && ShouldUseDeploymentAdloquium() | abgeleitet |
| ShouldSwiftcastForMovement(IAction) | True when Swiftcast should cover a damage cast on the move: enabled for that, available, sustained movement, and neither the next GCD nor another free instant already solves it. | beschrieben |
| ShouldSwiftcastForSuccor() | = SwiftForSuccorValue && !SignalSwiftcast && HasSufficientMovement && SwiftcastAvailable && SuccorShieldWanted | abgeleitet |
| ShouldUseBanefulImpaction(int, out IAction?) | Asks in this order: BanefulImpactionPvE. | abgeleitet |
| ShouldUseDeploymentAdloquium() | = DeploymentChainActive && !DeploymentAdloDone && (HasRecitation \|\| !DeploymentChainNeedsRecitation) | abgeleitet |
| ShouldUseDeploymentTactics() | = DeploymentGalvanizeTarget != null && (DeploymentChainActive \|\| InFirst5sAfterAdloquium) | abgeleitet |
| ShouldUsePotionInCombat | True when a potion may go: enabled, burst on, no opener weave hold, past the first 30 seconds if the two-minute timing is chosen, and a member is medicated or Chain Stratagem is ready within 5 seconds. | beschrieben |
| ShouldUseRecitationForDeploymentTactics() | = DeploymentChainActive && DeploymentChainNeedsRecitation && !HasRecitation && !DeploymentAdloDone | abgeleitet |
| ShouldUseSummonEos() | = !FairyReturning | abgeleitet |
| SignalDefenseArea | = UseCustomDeploymentSignals && DeploymentSignalDefenseArea | abgeleitet |
| SignalFeyIllumination | = UseCustomDeploymentSignals && DeploymentSignalFeyIllumination | abgeleitet |
| SignalProtraction | = (!UseCustomDeploymentSignals \|\| DeploymentSignalProtraction) && ProtractionUsageValue != ProtractionUsageStrategy.HelpOnly | abgeleitet |
| SignalRecitation | = RestrictRecitation \|\| (UseCustomDeploymentSignals && DeploymentSignalRecitation) | abgeleitet |
| SignalSprint | = UseCustomDeploymentSignals && DeploymentSignalSprint | abgeleitet |
| SignalSurecast | = UseCustomDeploymentSignals && DeploymentSignalSurecast | abgeleitet |
| SignalSwiftcast | = UseCustomDeploymentSignals && DeploymentSignalSwiftcast | abgeleitet |
| SkipSingleHeal(IBattleChara) | = IsHealBlocked(member) \|\| (WhmInParty && IsTankMember(member) && member.GetHealthRatio() \< ExtremeLowTankHp) | abgeleitet |
| StampAdloquiumUse() | = \_adloquiumUsedAtMs = Environment.TickCount64 | abgeleitet |
| StampChainStratagemUse() | = \_chainStratagemUsedAtMs = Environment.TickCount64 | abgeleitet |
| SuccorShieldWanted | True when a party shield GCD is due: enough members unshielded in Succor range, and Ward Mode, an Accretion debuff to fill or a raidwide warning asks for it. False during Seraphism, Emergency Tactics or a Deployment Tactics chain. | beschrieben |
| SwiftcastAvailable | True when Swiftcast is learned, enabled, off cooldown, not already up or just used, and not claimed by a raise; with the keep-for-raise setting also only while nobody in the party is dead. | beschrieben |
| SwiftcastPlannedForMovement | = SwiftForMovementValue && !SignalSwiftcast && SwiftcastAvailable | abgeleitet |
| SwiftForDeploymentValue | = !UseCustomSwiftcast \|\| SwiftcastForDeployment | abgeleitet |
| SwiftForMovementValue | = UseCustomSwiftcast && SwiftcastForMovement | abgeleitet |
| SwiftForSuccorValue | = !UseCustomSwiftcast \|\| SwiftcastForSuccor | abgeleitet |
| SwiftKeepForRaiseValue | = !UseCustomSwiftcast \|\| SwiftcastKeepForRaise | abgeleitet |
| TrackDeath() | Keeps the time at which the player was last seen dead, so that the fairy counts as gone after a raise. | beschrieben |
| TryAccretionAbility(out IAction?) | Asks in this order: EmergencyTacticsPvE. | abgeleitet |
| TryAoeHealAbility(out IAction?) | Asks in this order: TryConsolationHeal(), TryFeyBlessingHeal(), TryIndomitabilityHeal(), TryWhisperingDawnHeal(), TryFeyBlessingHeal(), TryWhisperingDawnHeal(), TryIndomitabilityHeal(), TryWhisperingDawnHeal(), TryFeyBlessingHeal() … | abgeleitet |
| TryConsolationHeal(out IAction?) | Asks in this order: ConsolationPvE. | abgeleitet |
| TryCountdownTankAdloquium(int, out IAction?) | Offers Adloquium on the tank at the given place of the countdown order and stamps the use. False when there is no such tank, or it already has Galvanize or is too far away. | beschrieben |
| TryEmergencyTacticsGCD(out IAction?) | Asks in this order: AccessionPvE, ConcitationPvE, SuccorPvE. | abgeleitet |
| TryExcogitationOn(IBattleChara, out IAction?) | Asks in this order: RecitationPvE. | abgeleitet |
| TryFeyBlessingHeal(out IAction?) | Asks in this order: FeyBlessingPvE. | abgeleitet |
| TryHealAbility(IAction, out IAction?) | Asks in this order: TryExcogitationOn(), TryProtractionOn(), TryExcogitationOn(), TryProtractionOn(), TryAoeHealAbility(), RecitationPvE, TryExcogitationOn(). | abgeleitet |
| TryHealGCD(out IAction?) | Asks in this order: AccessionPvE, TryTopUpGCD(). | abgeleitet |
| TryIndomitability(out IAction?) | Asks in this order: RecitationPvE, IndomitabilityPvE. | abgeleitet |
| TryIndomitabilityHeal(out IAction?) | Asks in this order: TryIndomitability(). | abgeleitet |
| TryMovementGCD(int, float, out IAction?) | Asks in this order: ArtOfWarPvE, AccessionPvE, CanUseCurrentBio(), RuinIiPvE. | abgeleitet |
| TryOpenerChainStratagem(float, out IAction?) | Offers Chain Stratagem on the current target in the last moments of the countdown if the zero-second opener is chosen and burst is on. On success stamps its use and starts the opener weave hold. | beschrieben |
| TryPriorityWeaves(out IAction?) | Asks in this order: ChainStratagemPvE, EnergyDrainPvE, AetherflowPvE, DissipationPvE, AetherflowPvE, ShouldUseBanefulImpaction(). | abgeleitet |
| TryProtractionOn(IBattleChara, out IAction?) | Offers Protraction on a member other than the player who does not have it yet. False when the setting leaves Protraction to the player as a trigger only. | beschrieben |
| TryTopUpGCD(out IAction?) | Offers Adloquium, or Manifestation under Seraphism, on the Ward Mode top-up target once Aetherflow is empty and no Recitation is reserved for Deployment Tactics. | beschrieben |
| TryUseDeploymentAdloquium(out IAction?) | Offers the chain's Adloquium, or Manifestation under Seraphism, on its target when it is still due, and stores that target and the time of use. | beschrieben |
| TryWardModeGCD(out IAction?) | Asks in this order: AccessionPvE, ConcitationPvE, SuccorPvE. | abgeleitet |
| TryWhisperingDawnHeal(out IAction?) | Asks in this order: WhisperingDawnPvE. | abgeleitet |
| UpdateActionTracking() | UpdateDeploymentChain(); | abgeleitet |
| UpdateDeploymentChain() | Starts, ends and expires the Deployment Tactics preparation. Starts when a trigger is active and the ability is nearly ready, fixes whether Recitation is used, and shows a toast, or the cooldown left if it is not ready. | beschrieben |
| UpdateInfo() | Runs the per-update tracking: Ward Mode toast and switch-off on death, raidwide preparation, and the player's last death. | beschrieben |
| WhmInParty | True when a living White Mage is in the party; tanks at the edge of death and after Holmgang are then left to them. | beschrieben |

## BeirutaSCH.ChainStratagemOpenerTiming

One of ZeroSeconds, ThreeSeconds, FiveSeconds. (abgeleitet)

[BeirutaSCH.cs](../../RotationSolver/Rotations/Healer/Scholar/BeirutaSCH.cs)

## BeirutaSCH.CountdownOpenerStrategy

Setting values for what Scholar casts during the countdown: nothing, Adloquium on one or both tanks, Adloquium spread by Deployment Tactics, or Succor / Concitation, the latter two also with Recitation. (beschrieben)

[BeirutaSCH.cs](../../RotationSolver/Rotations/Healer/Scholar/BeirutaSCH.cs)

## BeirutaSCH.CountdownTankPickStrategy

One of Stance, PriorityList. (abgeleitet)

[BeirutaSCH.cs](../../RotationSolver/Rotations/Healer/Scholar/BeirutaSCH.cs)

## BeirutaSCH.EnergyDrainStrategy

One of AllInBurst, LeaveOne, LeaveTwo, CappingOnly. (abgeleitet)

[BeirutaSCH.cs](../../RotationSolver/Rotations/Healer/Scholar/BeirutaSCH.cs)

## BeirutaSCH.PotTiming

One of Opener, TwoMinutes. (abgeleitet)

[BeirutaSCH.cs](../../RotationSolver/Rotations/Healer/Scholar/BeirutaSCH.cs)

## BeirutaSCH.ProtractionUsageStrategy

One of SignalOnly, HelpOnly, Both. (abgeleitet)

[BeirutaSCH.cs](../../RotationSolver/Rotations/Healer/Scholar/BeirutaSCH.cs)

## SCH_DefaultPVP

Concept 25, "PvP: Jobs", A1509. (1× bestätigt)

[SCH_Default.PVP.Defense.cs](../../RotationSolver/Rotations/Healer/Scholar/SCH_Default.PVP.Defense.cs) · [SCH_Default.PVP.cs](../../RotationSolver/Rotations/Healer/Scholar/SCH_Default.PVP.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AttackAbility(IAction, out IAction?) | Asks in this order: DiabrosisPvP, DeploymentTacticsPvP, ExpedientPvP, base.AttackAbility(). | abgeleitet |
| DefenseSingleAbility(IAction, out IAction?) | Deployment Tactics on a member spreads Galvanize; the last charge stays for Biolysis. | 1× bestätigt |
| DefenseSingleGCD(out IAction?) | Asks in this order: StoneskinIiPvP, AdloquiumPvP, base.DefenseSingleGCD(). | abgeleitet |
| EmergencyAbility(IAction, out IAction?) | Asks in this order: ChainStratagemPvP, base.EmergencyAbility(). | abgeleitet |
| GeneralGCD(out IAction?) | Asks in this order: BiolysisPvP, AccessionPvP, SeraphicHaloPvP, BroilIvPvP, base.GeneralGCD(). | abgeleitet |
| HealAreaAbility(IAction, out IAction?) | Asks in this order: SummonSeraphPvP, base.HealAreaAbility(). | abgeleitet |
| HealSingleAbility(IAction, out IAction?) | Seraph heals whom it finds, so one member in need is enough. | 1× bestätigt |
| HealSingleGCD(out IAction?) | Asks in this order: HaelanPvP, AdloquiumPvP, base.HealSingleGCD(). | abgeleitet |

## SCH_Reborn

Rotation "Reborn". (abgeleitet)

[SCH_Reborn.BanefulImpaction.cs](../../RotationSolver/Rotations/Healer/Scholar/SCH_Reborn.BanefulImpaction.cs) · [SCH_Reborn.Dissipation.cs](../../RotationSolver/Rotations/Healer/Scholar/SCH_Reborn.Dissipation.cs) · [SCH_Reborn.EarlyBio.cs](../../RotationSolver/Rotations/Healer/Scholar/SCH_Reborn.EarlyBio.cs) · [SCH_Reborn.HealTarget.cs](../../RotationSolver/Rotations/Healer/Scholar/SCH_Reborn.HealTarget.cs) · [SCH_Reborn.HitResponse.cs](../../RotationSolver/Rotations/Healer/Scholar/SCH_Reborn.HitResponse.cs) · [SCH_Reborn.ShieldSpread.cs](../../RotationSolver/Rotations/Healer/Scholar/SCH_Reborn.ShieldSpread.cs) · [SCH_Reborn.Universal.cs](../../RotationSolver/Rotations/Healer/Scholar/SCH_Reborn.Universal.cs) · [SCH_Reborn.cs](../../RotationSolver/Rotations/Healer/Scholar/SCH_Reborn.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AttackAbility(IAction, out IAction?) | Asks in this order: BanefulImpactionPvE, ChainStratagemPvE, DissipationPvE, EnergyDrainPvE, AetherflowPvE, base.AttackAbility(). | abgeleitet |
| BallparkAllows(IBattleChara?, float) | The ballpark estimate stands in only while no time to kill is measured for the target; a measured one the targeting already weighs against the action's own time to kill (A387). | 1× bestätigt |
| BanefulImpactionDue | A damage over time keeps the buffs it was applied under, so Baneful Impaction waits for the raid buffs this party has - no longer than the own Chain Stratagem lasts, and not on a target that falls before Impact Imminent ends (concept 01 … | 1× bestätigt |
| BurstMedicineWindow | A Chain Stratagem due in the same weave goes first: the party's buff does not wait for the own tincture. | **verlässlich** |
| CanHealAreaSpell | = base.CanHealAreaSpell && GcdHealsAllowed(GCDHeal) | abgeleitet |
| CanHealSingleSpell | = base.CanHealSingleSpell && GcdHealsAllowed(GCDHeal) | abgeleitet |
| CountDownAction(float) | Picks the pre-pull action: the fairy first, then by the seconds left Recitation, Adloquium on a tank and Deployment Tactics, the tincture, and Ruin so that it lands at the pull. Falls back to the base countdown. | beschrieben |
| DefenseAreaAbility(IAction, out IAction?) | Asks in this order: DeploymentTacticsPvE, ConsolationPvE, base.DefenseAreaAbility(), ShouldUseSacredSoil(), ExpedientPvE, SeraphismPvE, SummonSeraphPvE, FeyIlluminationPvE, base.DefenseAreaAbility(). | abgeleitet |
| DefenseAreaGCD(out IAction?) | Asks in this order: base.DefenseAreaGCD(), SpreadShieldGCD(), base.DefenseAreaGCD(), AccessionPvE, ConcitationPvE, SuccorPvE, base.DefenseAreaGCD(). | abgeleitet |
| DefenseSingleAbility(IAction, out IAction?) | Asks in this order: ProtractionPvE, ExcogitationPvE, ShouldUseSacredSoil(), base.DefenseSingleAbility(). | abgeleitet |
| DisplayRotationStatus() | ImGui.Text($"Max Targets to apply Bio to rather than spamming AoW: {GetAoWBreakevenTargets() - 1}"); | abgeleitet |
| DissipationDue | Whether Dissipation goes once the gauge is empty (concept 01, "Energy Drain vor Aetherflow und Dissipation", A1603): in the burst with Aetherflow recasting, and either the fairy has nothing left to give up, or the boss dies and the stacks … | 1× bestätigt |
| EarlyBio(float, out IAction?) | While no spell with a cast time can start: Biolysis before it is due, where the later Broil it saves is worth more than Ruin II now - its last nine seconds or so at level 100 - and before Ruin II is learned where the MP allow it (concept … | 1× bestätigt |
| EmergencyAbility(IAction, out IAction?) | Asks in this order: SpreadShieldAbility(), RecitationPvE, EmergencyTacticsPvE, DissolveUnionPvE, ExcogitationPvE, ConsolationPvE, base.EmergencyAbility(). | abgeleitet |
| ExcogitationAsLastResort(out IAction?) | Excogitation, after its CanUse chose the target, as a heal: with "Excogitation as a heal only as the last resort" only for what the smaller heals in the time left do not answer, and Lustrate in its place where its measured heal covers that … | 1× bestätigt |
| GeneralGCD(out IAction?) | Asks in this order: base.GeneralGCD(), SummonEosPvE, base.GeneralGCD(), AdloquiumPvE, SpreadShieldGCD(), BioPvE, RuinPvE, BioPvE, BioIiPvE, RuinPvE, BioIiPvE, ArtOfWarPvE, RuinPvE, BioIiPvE, ArtOfWarPvE, BroilPvE, ArtOfWarPvE, BioIiPvE … | abgeleitet |
| GetAoWBreakevenTargets() | Returns the number of nearby enemies from which Art of War is preferred over the damage over time, by level and lowered by DotOffsetMobs; 100 before Art of War is learned. | beschrieben |
| HealAreaAbility(IAction, out IAction?) | Asks in this order: IndomitabilityPvE, ConsolationPvE, FeyBlessingPvE, IndomitabilityPvE, WhisperingDawnPvE, FeyBlessingPvE, SummonSeraphPvE, ShouldUseSacredSoil(), SeraphismPvE, IndomitabilityPvE, base.HealAreaAbility(). | abgeleitet |
| HealAreaGCD(out IAction?) | Asks in this order: base.HealAreaGCD(), SuccorPvE, AccessionPvE, ConcitationPvE, SuccorPvE, base.HealAreaGCD(). | abgeleitet |
| HealSingleAbility(IAction, out IAction?) | Asks in this order: DissolveUnionPvE, ExcogitationPvE, ExcogitationAsLastResort(), AetherpactPvE, ExcogitationPvE, ExcogitationAsLastResort(), ShouldUseSacredSoil(), LustratePvE, WhisperingDawnPvE, FeyBlessingPvE, AetherpactPvE … | abgeleitet |
| HealSingleGCD(out IAction?) | Asks in this order: base.HealSingleGCD(), ManifestationPvE, AdloquiumPvE, PhysickPvE, base.HealSingleGCD(). | abgeleitet |
| ProtectiveAbility(IAction, out IAction?) | Asks in this order: SeraphismPvE, base.ProtectiveAbility(). | abgeleitet |
| RaiseGCD(out IAction?) | Asks in this order: ResurrectionPvE, base.RaiseGCD(). | abgeleitet |
| RecitationMakesExcogitationCheaper(IBattleChara?) | Whether the running Recitation makes Excogitation the cheaper heal than Lustrate for target: it then costs no Aetherflow and is a sure critical, while Lustrate still costs one. | 1× bestätigt |
| ShieldSpreadDue | Whether a predicted raidwide is just far enough away for Recitation, Adloquium on the scholar and Deployment Tactics: the barrier spread is about twice the one of Concitation, but it needs the next two GCDs (concept 01, "Kritisches … | 1× bestätigt |
| ShieldSpreadPending | The critical barrier lies on the scholar and Deployment Tactics has not spread it yet. Ends with the next GCD, so a spread that does not come holds Concitation back once at most. | 1× bestätigt |
| ShouldUseRecitation(IAction) | Returns whether Recitation should go now: Excogitation is ready and a living, unprotected tank is low enough for it or a single-target defence is asked for; Indomitability is ready and the party's average HP is low; or the next GCD is … | beschrieben |
| ShouldUseSacredSoil(out IAction?) | Asks in this order: CanUseWhileMoving(), SacredSoilPvE. | abgeleitet |
| SpeedAbility(IAction, out IAction?) | Asks in this order: ExpedientPvE, base.SpeedAbility(). | abgeleitet |
| SpreadShieldAbility(out IAction?) | Asks in this order: RecitationPvE, DeploymentTacticsPvE. | abgeleitet |
| SpreadShieldGCD(out IAction?) | Asks in this order: AdloquiumPvE. | abgeleitet |
| SwiftRaisePending | No GCD method spends the Swiftcast kept for a raise, while the option for it is on. | 1× bestätigt |

## SCH_Reborn.DeploymentTacticsUsageStrategy

One of CatalyzeOnly, CatalyzeOrGalvanize. (abgeleitet)

[SCH_Reborn.cs](../../RotationSolver/Rotations/Healer/Scholar/SCH_Reborn.cs)

## ScholarRotation

Base of the Scholar rotations: exposes the job gauge (Aetherflow, Fairy Gauge, Seraph timer), own statuses and button replacements, and sets the use conditions and targeting of the Scholar actions. (beschrieben)

[ScholarRotation.HealTarget.cs](../../RotationSolver/Rotations/Healer/Scholar/ScholarRotation.HealTarget.cs) · [ScholarRotation.PvP.cs](../../RotationSolver/Rotations/Healer/Scholar/ScholarRotation.PvP.cs) · [ScholarRotation.cs](../../RotationSolver/Rotations/Healer/Scholar/ScholarRotation.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AccessionReady | = Service.GetAdjustedActionId(ActionID.ConcitationPvE) == ActionID.AccessionPvE | abgeleitet |
| AnotherWithout(IReadOnlyList\<IBattleChara\>, IBattleChara, StatusID) | True when at least one living character other than the centre stands within the effect radius of Deployment Tactics (PvP) around it and lacks the given status applied by the player. | beschrieben |
| BiolysisPays | Whether Biolysis may go: strengthened by Recitation, or while Expedient, which grants it, stays away longer than the gap Biolysis leaves between its own damage and its recast. | 1× bestätigt |
| DisplayBaseStatus() | Draws the Scholar gauge values, fairy state, replaced spells, the current Excogitation target and the cooldown state of Recitation, Excogitation, Whispering Dawn and Fey Blessing as ImGui text. | beschrieben |
| FairyDismissed | = JobGauge.DismissedFairy \> 0 | abgeleitet |
| FairyGauge | = JobGauge.FairyGauge | abgeleitet |
| GroupHealOverTimeAnswers(int, float) | Whispering Dawn, while the fairy is out (concept 07, "Wann der Gruppen-HoT des Jobs die Reinigung ersetzt", A1371). | 1× bestätigt |
| HasAetherflow | = JobGauge.Aetherflow \> 0 | abgeleitet |
| HasDissipation | Has Dissipation. | 1× bestätigt |
| HasEmergencyTactics | Has EmergencyTactics. | 1× bestätigt |
| HasImpactImminent | Has Impact Imminent. | 1× bestätigt |
| HasRecitation | Has Recitation. | 1× bestätigt |
| ManifestationReady | = Service.GetAdjustedActionId(ActionID.AdloquiumPvE) == ActionID.ManifestationPvE | abgeleitet |
| MedicineType | = MedicineType.Mind | abgeleitet |
| ModifyAccessionPvE(ref ActionSetting) | Settings of the action AccessionPvE: sets ActionCheck, StatusProvide, StatusFromSelf, IsFriendly, CreateConfig. | abgeleitet |
| ModifyAccessionPvP(ref ActionSetting) | Settings of the action AccessionPvP: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifyAdloquiumPvE(ref ActionSetting) | Settings of the action AdloquiumPvE: sets StatusFromSelf, TargetStatusProvide, IsFriendly, GCDSingleHeal, UnlockedByQuestID. | abgeleitet |
| ModifyAdloquiumPvP(ref ActionSetting) | Settings of the action AdloquiumPvP: changes nothing. | abgeleitet |
| ModifyAetherflowPvE(ref ActionSetting) | Settings of the action AetherflowPvE: sets ActionCheck, IsFriendly. | abgeleitet |
| ModifyAetherpactPvE(ref ActionSetting) | Settings of the action AetherpactPvE: sets ActionCheck, UnlockedByQuestID. | abgeleitet |
| ModifyArtOfWarIiPvE(ref ActionSetting) | Settings of the action ArtOfWarIiPvE: sets CreateConfig. | abgeleitet |
| ModifyArtOfWarPvE(ref ActionSetting) | Settings of the action ArtOfWarPvE: sets CreateConfig. | abgeleitet |
| ModifyBanefulImpactionPvE(ref ActionSetting) | Settings of the action BanefulImpactionPvE: sets StatusNeed, CreateConfig. | abgeleitet |
| ModifyBioIiPvE(ref ActionSetting) | Settings of the action BioIiPvE: sets TargetStatusProvide, Dot, CreateConfig. | abgeleitet |
| ModifyBiolysisPvE(ref ActionSetting) | Settings of the action BiolysisPvE: sets TargetStatusProvide, Dot, CreateConfig. | abgeleitet |
| ModifyBiolysisPvP(ref ActionSetting) | Settings of the action BiolysisPvP: changes nothing. | abgeleitet |
| ModifyBioPvE(ref ActionSetting) | Settings of the action BioPvE: sets TargetStatusProvide, Dot, CreateConfig. | abgeleitet |
| ModifyBroilIiiPvE(ref ActionSetting) | Settings of the action BroilIiiPvE: changes nothing. | abgeleitet |
| ModifyBroilIiPvE(ref ActionSetting) | Settings of the action BroilIiPvE: changes nothing. | abgeleitet |
| ModifyBroilIvPvE(ref ActionSetting) | Settings of the action BroilIvPvE: changes nothing. | abgeleitet |
| ModifyBroilIvPvP(ref ActionSetting) | Settings of the action BroilIvPvP: changes nothing. | abgeleitet |
| ModifyBroilPvE(ref ActionSetting) | Settings of the action BroilPvE: sets UnlockedByQuestID. | abgeleitet |
| ModifyChainStratagemPvE(ref ActionSetting) | Settings of the action ChainStratagemPvE: sets ActionCheck, TargetStatusProvide, StatusFromSelf, CreateConfig, IsFriendly. | abgeleitet |
| ModifyChainStratagemPvP(ref ActionSetting) | Settings of the action ChainStratagemPvP: sets IsFriendly, IgnoreGuard. | abgeleitet |
| ModifyConcitationPvE(ref ActionSetting) | Settings of the action ConcitationPvE: sets StatusProvide, StatusFromSelf, IsFriendly, CreateConfig. | abgeleitet |
| ModifyConsolationPvE(ref ActionSetting) | Settings of the action ConsolationPvE: sets ActionCheck, IsFriendly. | abgeleitet |
| ModifyDeploymentTacticsPvE(ref ActionSetting) | Settings of the action DeploymentTacticsPvE: sets TargetType, UnlockedByQuestID, CreateConfig, ActionCheck. | abgeleitet |
| ModifyDeploymentTacticsPvP(ref ActionSetting) | Settings of the action DeploymentTacticsPvP: sets CreateConfig, IsFriendly, TargetStatusNeed. | abgeleitet |
| ModifyDissipationPvE(ref ActionSetting) | Settings of the action DissipationPvE: sets StatusProvide, ActionCheck, UnlockedByQuestID, IsFriendly. | abgeleitet |
| ModifyDissolveUnionPvE(ref ActionSetting) | Settings of the action DissolveUnionPvE: sets IsFriendly. | abgeleitet |
| ModifyEmergencyTacticsPvE(ref ActionSetting) | Settings of the action EmergencyTacticsPvE: sets StatusProvide, UnlockedByQuestID, IsFriendly, HealsWithNextGcd. | abgeleitet |
| ModifyEnergyDrainPvE(ref ActionSetting) | Settings of the action EnergyDrainPvE: sets ActionCheck. | abgeleitet |
| ModifyExcogitationPvE(ref ActionSetting) | Settings of the action ExcogitationPvE: sets ActionCheck. | abgeleitet |
| ModifyExpedientPvE(ref ActionSetting) | Settings of the action ExpedientPvE: sets StatusProvide, CreateConfig. | abgeleitet |
| ModifyExpedientPvP(ref ActionSetting) | Settings of the action ExpedientPvP: sets CreateConfig. | abgeleitet |
| ModifyFeyBlessingPvE(ref ActionSetting) | Settings of the action FeyBlessingPvE: sets ActionCheck, IsFriendly. | abgeleitet |
| ModifyFeyIlluminationPvE(ref ActionSetting) | Settings of the action FeyIlluminationPvE: sets ActionCheck, IsFriendly, CreateConfig. | abgeleitet |
| ModifyIndomitabilityPvE(ref ActionSetting) | Settings of the action IndomitabilityPvE: sets ActionCheck, UnlockedByQuestID, CreateConfig. | abgeleitet |
| ModifyLustratePvE(ref ActionSetting) | Settings of the action LustratePvE: sets ActionCheck, UnlockedByQuestID. | abgeleitet |
| ModifyManifestationPvE(ref ActionSetting) | Settings of the action ManifestationPvE: sets ActionCheck, TargetStatusProvide, StatusFromSelf, IsFriendly, GCDSingleHeal. | abgeleitet |
| ModifyPhysickPvE(ref ActionSetting) | Settings of the action PhysickPvE: sets IsFriendly, GCDSingleHeal. | abgeleitet |
| ModifyProtractionPvE(ref ActionSetting) | Settings of the action ProtractionPvE: sets StatusProvide. | abgeleitet |
| ModifyRecitationPvE(ref ActionSetting) | Settings of the action RecitationPvE: sets StatusProvide, IsFriendly. | abgeleitet |
| ModifyResurrectionPvE(ref ActionSetting) | Settings of the action ResurrectionPvE: sets IsFriendly, ActionCheck. | abgeleitet |
| ModifyRuinIiPvE(ref ActionSetting) | Settings of the action RuinIiPvE: changes nothing. | abgeleitet |
| ModifyRuinPvE(ref ActionSetting) | Settings of the action RuinPvE: changes nothing. | abgeleitet |
| ModifySacredSoilPvE(ref ActionSetting) | Settings of the action SacredSoilPvE: sets ActionCheck, UnlockedByQuestID, IsFriendly, CreateConfig. | abgeleitet |
| ModifySeraphicHaloPvP(ref ActionSetting) | Settings of the action SeraphicHaloPvP: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifySeraphicVeilPvP(ref ActionSetting) | Settings of the action SeraphicVeilPvP: sets CreateConfig. | abgeleitet |
| ModifySeraphismPvE(ref ActionSetting) | Settings of the action SeraphismPvE: sets ActionCheck, IsFriendly. | abgeleitet |
| ModifySeraphismPvP(ref ActionSetting) | Settings of the action SeraphismPvP: sets CreateConfig. | abgeleitet |
| ModifySuccorPvE(ref ActionSetting) | Settings of the action SuccorPvE: sets StatusFromSelf, StatusProvide, IsFriendly, UnlockedByQuestID, CreateConfig. | abgeleitet |
| ModifySummonEosPvE(ref ActionSetting) | Settings of the action SummonEosPvE: sets ActionCheck, IsFriendly. | abgeleitet |
| ModifySummonSeraphPvE(ref ActionSetting) | Settings of the action SummonSeraphPvE: sets ActionCheck, IsFriendly. | abgeleitet |
| ModifySummonSeraphPvP(ref ActionSetting) | Settings of the action SummonSeraphPvP: sets IsFriendly, CreateConfig. | abgeleitet |
| ModifyWhisperingDawnPvE(ref ActionSetting) | Settings of the action WhisperingDawnPvE: sets ActionCheck, IsFriendly, CreateConfig. | abgeleitet |
| Raise | = ResurrectionPvE | abgeleitet |
| SCHAetherFlowStacks | = JobGauge.Aetherflow | abgeleitet |
| SeraphTime | = SeraphTimeRaw - DataCenter.DefaultGCDRemain | abgeleitet |
| SeraphTimeRaw | = JobGauge.SeraphTimer / 1000f | abgeleitet |
| SingleTargetFiller() | Returns the potency of the best single-target filler at the player's current level (Ruin up to Broil IV), for DoT break-even checks. | beschrieben |
