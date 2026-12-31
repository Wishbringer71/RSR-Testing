# Rotations.Healer.Scholar.BeirutaSCH

<!-- Written by function_docs.py; changes here are overwritten. -->

Ein Typ aus Rotations.Healer.Scholar.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

## BeirutaSCH

Rotation "BeirutaSCH", a ScholarRotation. (abgeleitet)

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
| AttackAbility(IAction, out IAction?) | As CustomRotation.AttackAbility: The ability that attacks an enemy. Asks in this order, each under conditions of its own: SwiftcastPvE, TryPriorityWeaves(), EnergyDrainPvE, UseBurstMedicine(), base.AttackAbility(). | Auszug |
| AttackableHostilesInRangeOf(float) | Counts attackable enemies closer to the player than the given range in yalms; 0 without a target list. | beschrieben |
| CalculateExpectedHpToLive12Seconds() | Estimates the damage the party deals in twelve seconds, in HP, as a fixed share of the player's max HP per member and second; dead members count too. Returns 1 without a player. | beschrieben |
| CanPressRecitation | = RecitationForHealingAllowed && !HasRecitation && RecitationPvE.EnoughLevel && RecitationPvE.IsEnabled && !RecitationPvE.Cooldown.IsCoolingDown | abgeleitet |
| CanRunHealEngine | = Service.Config.AutoHeal && InCombat | abgeleitet |
| CanSpendAetherflow | = SCHAetherFlowStacks \>= 2 \|\| (SCHAetherFlowStacks == 1 && !SacredSoilReserve) | abgeleitet |
| CanStartDeploymentChain() | = DeploymentTacticsReadySoon && DeploymentAdloTarget() != null | abgeleitet |
| CanUseCountdownShieldGCD(out IAction?) | Picks the party shield for the countdown: Concitation, else Succor. Unlike the shields in combat it keeps every check of the action, the status it would give and the area count included. | beschrieben |
| CanUseCurrentBio(out IAction?, bool) | Asks for the damage over time of the player's level only: Biolysis, else Bio II, else Bio. With the flag set it also goes while the target still carries it, which the early refreshes need. | beschrieben |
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
| DefenseAreaGCD(out IAction?) | As CustomRotation.DefenseAreaGCD: Attempts to use the Defense Area GCD action. Asks in this order, each under conditions of its own: base.DefenseAreaGCD(), ConcitationPvE, SuccorPvE, base.DefenseAreaGCD(). | Auszug |
| DefenseSingleAbility(IAction, out IAction?) | As CustomRotation.DefenseSingleAbility: The ability that defends a single character. Asks in this order, each under conditions of its own: TryExcogitationOn(), TryProtractionOn(), base.DefenseSingleAbility(). | Auszug |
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
| EmergencyAbility(IAction, out IAction?) | As CustomRotation.EmergencyAbility: Determines if an emergency ability can be used. | Auszug |
| EmergencyGCD(IAction?, out IAction?) | As CustomRotation.EmergencyGCD: Attempts to use the Emergency GCD action. Asks in this order, each under conditions of its own: BeirutaAccretion.TryUseOn(), base.EmergencyGCD(). | Auszug |
| EnemyAggroTank | Returns the tank in the party that the player's current target is targeting; null without a target or when it targets someone else. | beschrieben |
| EnergyDrainStacksToKeep | = EnergyDrainUsage switch { EnergyDrainStrategy.AllInBurst =\> 0, EnergyDrainStrategy.LeaveOne =\> 1, EnergyDrainStrategy.LeaveTwo =\> 2, \_ =\> 3, } | abgeleitet |
| ExcogitationTankHealValue | = UseCustomHPThreshold ? ExcogitationTankHeal : 0.5f | abgeleitet |
| FairyAwayWindow(IBaseAction, float) | True while the fairy is still expected back from the given action (Dissipation or Summon Seraph): it was used within the duration in seconds plus a grace period and the player has not died since. | beschrieben |
| FairyReturning | = FairyAwayWindow(DissipationPvE, DissipationDuration) \|\| FairyAwayWindow(SummonSeraphPvE, SeraphDuration) | abgeleitet |
| FindLowest(float, Func\<IBattleChara, bool\>) | Returns the living party member with the lowest HP ratio within the range (yalms) that passes the filter; null when none fits. Skips heal-blocked members and, with a White Mage in the party, tanks at critical HP. | beschrieben |
| FirstConsolationAsapValue | = !UseCustomHPThreshold \|\| UseFirstConsolationAsapWhenSeraphIsOut | abgeleitet |
| FreeMovementInstantAvailable(int, float) | True when an instant better than Ruin II is available while moving: Art of War on two or more enemies, a useful Accession outside burst, or an early Biolysis refresh. | beschrieben |
| FreshAetherflowSoon | = AetherflowPvE.Cooldown.WillHaveOneChargeGCD(AetherflowSpendGcds) \|\| (DissipationUsable && DissipationPvE.Cooldown.WillHaveOneChargeGCD(AetherflowSpendGcds)) | abgeleitet |
| GeneralGCD(out IAction?) | As CustomRotation.GeneralGCD: Attempts to use the General GCD action. | Auszug |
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
| RaiseGCD(out IAction?) | As CustomRotation.RaiseGCD: Offers the raise GCD of a rotation, for a rotation to override; the base offers none and returns false. Asks in this order, each under conditions of its own: ResurrectionPvE, base.RaiseGCD(). | Auszug |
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
| ShouldUseBanefulImpaction(int, out IAction?) | Decides Baneful Impaction: with four or more enemies near the player, on a target judged a boss by its time to kill, or when its status ends within about two GCDs. | beschrieben |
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
| TryAccretionAbility(out IAction?) | Heals the Accretion member due to be filled in DMU, only with the top-up option on: Excogitation below 50 % HP unless a Recitation is kept for Deployment Tactics, then Lustrate, then Emergency Tactics so that the next Adloquium heals. | 1× bestätigt |
| TryAoeHealAbility(out IAction?) | Orders the area heal abilities, Consolation always first. | beschrieben |
| TryConsolationHeal(out IAction?) | Presses Consolation, the last charge included, while Seraph is out, fewer than half the party carry her veil, and three or more members within 20 yalms of the pet are below the threshold. | beschrieben |
| TryCountdownTankAdloquium(int, out IAction?) | Offers Adloquium on the tank at the given place of the countdown order and stamps the use. False when there is no such tank, or it already has Galvanize or is too far away. | beschrieben |
| TryEmergencyTacticsGCD(out IAction?) | Turns an active Emergency Tactics into a heal: the area shield GCD with three or more members below 90 %, else Adloquium (Manifestation under Seraphism) on the lowest member below 90 %. | 1× bestätigt |
| TryExcogitationOn(IBattleChara, out IAction?) | Puts Excogitation on the given member unless they carry one or it is on cooldown. | beschrieben |
| TryFeyBlessingHeal(out IAction?) | Presses Fey Blessing when three or more members within 20 yalms of the pet, not of the player, are below the threshold. | beschrieben |
| TryHealAbility(IAction, out IAction?) | Picks the healing ability in combat with automatic healing on. | beschrieben |
| TryHealGCD(out IAction?) | Picks a healing GCD in combat, closed during a Deployment Tactics chain. | beschrieben |
| TryIndomitability(out IAction?) | Prepares or presses Indomitability: a ready Recitation goes first where the settings allow it for healing, whatever the stacks. | beschrieben |
| TryIndomitabilityHeal(out IAction?) | Asks for Indomitability when three or more members within 15 yalms of the player are below its threshold; what comes back can be Recitation, pressed ahead of it. | beschrieben |
| TryMovementGCD(int, float, out IAction?) | Picks an instant GCD after 0.3 s of movement in combat: Art of War with two or more enemies in reach, Accession where a shield is useful outside burst, early Biolysis by option, then Ruin II. | beschrieben |
| TryOpenerChainStratagem(float, out IAction?) | Offers Chain Stratagem on the current target in the last moments of the countdown if the zero-second opener is chosen and burst is on. On success stamps its use and starts the opener weave hold. | beschrieben |
| TryPriorityWeaves(out IAction?) | Picks the timed weaves: Chain Stratagem in burst once the opener time has passed, noting when it went; Energy Drain to empty stacks before Aetherflow or Dissipation returns; with none left, those two in the order of the setting … | beschrieben |
| TryProtractionOn(IBattleChara, out IAction?) | Offers Protraction on a member other than the player who does not have it yet. False when the setting leaves Protraction to the player as a trigger only. | beschrieben |
| TryTopUpGCD(out IAction?) | Offers Adloquium, or Manifestation under Seraphism, on the Ward Mode top-up target once Aetherflow is empty and no Recitation is reserved for Deployment Tactics. | beschrieben |
| TryUseDeploymentAdloquium(out IAction?) | Offers the chain's Adloquium, or Manifestation under Seraphism, on its target when it is still due, and stores that target and the time of use. | beschrieben |
| TryWardModeGCD(out IAction?) | Keeps the party shielded in Ward Mode, or while an Accretion member in DMU is still to be filled: with four or more members in 15 yalms without a shield it casts Accession under Seraphism, else Concitation or Succor. | 1× bestätigt |
| TryWhisperingDawnHeal(out IAction?) | Presses Whispering Dawn when three or more members within 20 yalms of the pet are below the threshold and no member carries its regen, or Seraph's Angel's Whisper, from this Scholar. | beschrieben |
| UpdateActionTracking() | UpdateDeploymentChain(); | abgeleitet |
| UpdateDeploymentChain() | Starts, ends and expires the Deployment Tactics preparation. Starts when a trigger is active and the ability is nearly ready, fixes whether Recitation is used, and shows a toast, or the cooldown left if it is not ready. | beschrieben |
| UpdateInfo() | Runs the per-update tracking: Ward Mode toast and switch-off on death, raidwide preparation, and the player's last death. | beschrieben |
| WhmInParty | True when a living White Mage is in the party; tanks at the edge of death and after Holmgang are then left to them. | beschrieben |
