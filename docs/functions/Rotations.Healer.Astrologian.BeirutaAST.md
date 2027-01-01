# Rotations.Healer.Astrologian.BeirutaAST

<!-- Written by function_docs.py; changes here are overwritten. -->

Ein Typ aus Rotations.Healer.Astrologian.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

## BeirutaAST

Rotation "BeirutaAST", a AstrologianRotation. (abgeleitet)

[BeirutaAST.cs](../../RotationSolver/Rotations/Healer/Astrologian/BeirutaAST.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AccretionGroupHealBlocked | = BeirutaAccretion.GroupHealBlocked(PartyMembers) | abgeleitet |
| AnyCritical(float) | True when any living, not heal-blocked party member within the range (yalms) is below the critical HP ratio. | beschrieben |
| AoeHealGcdPending | = BeirutaHealWindow.GcdJustUsed(ActionID.HeliosPvE, ActionID.AspectedHeliosPvE, ActionID.HeliosConjunctionPvE) | abgeleitet |
| AoeNeeded(float, float) | = CountInjured(range, threshold) \>= AoeInjuredCount | abgeleitet |
| AoeOgcdHealReady | True when an oGCD party heal is at hand: Lady of Crowns, Giant Dominance, Horoscope Helios or Celestial Opposition off cooldown. Holds back Helios GCDs outside Ward Mode. | beschrieben |
| AoeThreshold(float, float, float) | = BeirutaHealModel.Threshold(potency, HealBoost, WardMode, UseCustomHPThreshold, customWardOff, PartyMembers, wardOffCap) | abgeleitet |
| AttackAbility(IAction, out IAction?) | As CustomRotation.AttackAbility: The ability that attacks an enemy. Asks in this order, each under conditions of its own: TryPriorityWeaves(), SwiftcastPvE, LightspeedPvE, EarthlyStarPvE, LightspeedPvE, base.AttackAbility(). | Auszug |
| AutoUpgradeHoroscopeValue | = !UseCustomHPThreshold \|\| AutoUpgradeHoroscope | abgeleitet |
| BurstCardsAllowed | = !DivinationPvE.EnoughLevel \|\| HasDivination | abgeleitet |
| BurstPrep | = DivinationPvE.EnoughLevel && DivinationDueIn \<= LightspeedBurstLeadSeconds | abgeleitet |
| CanRunHealEngine | = Service.Config.AutoHeal && InCombat | abgeleitet |
| CanUseCurrentCombust(out IAction?, bool) | Asks for the damage over time of the player's level only: Combust III, else Combust II, else Combust. With the flag set it also goes while the target still carries it, which the early refreshes need. | beschrieben |
| CanUseCurrentGravity(out IAction?) | Asks for the area attack of the player's level, Gravity II or below it Gravity; the enemy count is the action's own check. | beschrieben |
| CanUseCurrentMalefic(out IAction?) | Asks for the single-target attack of the player's level only, from Fall Malefic down to Malefic. Malefic itself also counts while Malefic II is at level but its quest is not done. | beschrieben |
| ConjunctionHp | = DirectPartThreshold(ConjunctionDirectPotency, ConjunctionCountedPotency, HeliosConjunctionHeal) | abgeleitet |
| CountDownAction(float) | Turns Ward Mode off and returns the pre-pull action: Malefic timed to land at the pull, then opener Divination, potion, Earthly Star, the chosen shield or Astral Draw. Null during the first second of a countdown, else the base action. | beschrieben |
| CountdownDelayPassed(float) | Returns true once the same countdown has been seen for about a second. Restarts the wait when calls stop for half a second or the remaining time jumps up, so it writes the tracking fields on every call. | beschrieben |
| CountInjured(float, float) | Counts living party members within the range (yalms) who are not heal-blocked and count as injured: under half HP, or effective HP including incoming HoTs below the threshold (0..1). | beschrieben |
| CountInjuredWithHoroscope(float) | Counts living, not heal-blocked members at any distance who hold the player's Horoscope Helios and count as injured below the threshold (0..1). | beschrieben |
| CountsAsInjured(IBattleChara, float) | = member.GetHealthRatio() \< BeirutaHealModel.AlwaysInjuredHp \|\| EffectiveHpRatio(member) \< threshold | abgeleitet |
| CountWithoutNeutralSectShield(float) | Counts living party members within the range (yalms) who lack the Neutral Sect shield from this player. | beschrieben |
| CurrentTargetCombustMissingOrEnding(float) | True when the current target lacks the player's own Combust of the highest learned rank or it ends within the given seconds. False without a target. | beschrieben |
| CurrentTargetHasEnoughHpForCombust(float) | = CurrentTarget != null && CurrentTarget.CurrentHp \>= expectedHpToLive12Seconds | abgeleitet |
| DefenseAreaAbility(IAction, out IAction?) | As CustomRotation.DefenseAreaAbility: The ability that defends an area. Asks in this order, each under conditions of its own: TryRaidwideIntersection(), base.DefenseAreaAbility(). | Auszug |
| DefenseAreaGCD(out IAction?) | As CustomRotation.DefenseAreaGCD: Attempts to use the Defense Area GCD action. Asks in this order, each under conditions of its own: TryNeutralSectHeliosGCD(), base.DefenseAreaGCD(). | Auszug |
| DefenseSingleAbility(IAction, out IAction?) | As CustomRotation.DefenseSingleAbility: The ability that defends a single character. Asks in this order, each under conditions of its own: TryTankMitigation(), base.DefenseSingleAbility(). | Auszug |
| DirectPartThreshold(float, float, float) | = WardMode ? BeirutaHealModel.RoundToFive(BeirutaHealModel.FullUseHp(directPotency, HealBoost)) : AoeThreshold(countedPotency, customWardOff) | abgeleitet |
| DisplayRotationStatus() | Draws the Astrologian state in the status window: seconds to Divination, Lightspeed hold, Macrocosmos trigger, AoE hold and heal boost. Does not call the base display. | beschrieben |
| DivIn | = DivinationPvE.Cooldown.CurrentCharges \>= 1 ? 0f : DivinationPvE.Cooldown.RecastTimeRemainOneCharge | abgeleitet |
| DivinationDueIn | Returns the seconds until Divination may be cast: the longer of its remaining recast and what is left of the chosen opener delay (the full delay out of combat). MaxValue while Divination is not learned. | beschrieben |
| DivinationOpenerPassed | = InCombat && !CombatElapsedLess(DivinationOpenerSeconds) | abgeleitet |
| DivinationOpenerSeconds | = DivinationOpener switch { DivinationOpenerTiming.ZeroSeconds =\> 0f, DivinationOpenerTiming.OneGcd =\> 2.2f, DivinationOpenerTiming.TwoGcd =\> 5.1f, \_ =\> 7.2f, } | abgeleitet |
| DrawReadySoon(uint) | True when Astral Draw or Umbral Draw is learned and has a charge ready within the given number of GCDs. | beschrieben |
| EffectiveHpRatio(IBattleChara) | = BeirutaHealModel.EffectiveHpRatio(member, WardMode, LandingHotPotency(member)) | abgeleitet |
| EmergencyAbility(IAction, out IAction?) | As CustomRotation.EmergencyAbility: Determines if an emergency ability can be used. | Auszug |
| EmergencyGCD(IAction?, out IAction?) | As CustomRotation.EmergencyGCD: Attempts to use the Emergency GCD action. Asks in this order, each under conditions of its own: BeirutaAccretion.TryUseOn(), base.EmergencyGCD(). | Auszug |
| EnemyAggroTank | Returns the tank in the party that the player's current target is targeting; null without a target or when it targets someone else. | beschrieben |
| EssentialDignityLastValue | = UseCustomHPThreshold ? EssentialDignityLast : 0.3f | abgeleitet |
| EssentialDignityReady | = EssentialDignityPvE.EnoughLevel && EssentialDignityPvE.IsEnabled && EssentialDignityPvE.Cooldown.HasOneCharge | abgeleitet |
| EssentialDignitySecondValue | = UseCustomHPThreshold ? EssentialDignitySecond : 0.5f | abgeleitet |
| EssentialDignityThirdValue | = UseCustomHPThreshold ? EssentialDignityThird : 0.7f | abgeleitet |
| EssentialDignityThreshold | = EssentialDignityPvE.Cooldown.CurrentCharges switch { \>= 3 =\> EssentialDignityThirdValue, 2 =\> EssentialDignitySecondValue, \_ =\> EssentialDignityLastValue, } | abgeleitet |
| FindLowest(float, Func\<IBattleChara, bool\>) | Returns the living party member with the lowest HP ratio within the range (yalms) that passes the filter, skipping heal-blocked members; null when none fits. | beschrieben |
| GeneralAbility(IAction, out IAction?) | As CustomRotation.GeneralAbility: The ability that can be used anywhere. Asks in this order, each under conditions of its own: SunSignPvE, TryUtilityCards(), base.GeneralAbility(). | Auszug |
| GeneralGCD(out IAction?) | As CustomRotation.GeneralGCD: Attempts to use the General GCD action. | Auszug |
| GetExpectedHpToLive12Seconds() | Estimates the damage the living party deals in twelve seconds, in HP, as a fixed share of the player's max HP per member and second. 0 without a player; used as the HP floor for applying Combust. | beschrieben |
| HasAspectedBeneficFromSelf(IBattleChara) | = target.HasStatus(true, StatusID.AspectedBenefic) | abgeleitet |
| HasCardStatus(IBattleChara) | = member.HasStatus(false, StatusID.TheBole\_3890, StatusID.TheSpire\_3892, StatusID.TheEwer\_3891, StatusID.TheArrow\_3888) | abgeleitet |
| HasCelestialIntersection(IBattleChara) | = target.HasStatus(true, StatusID.Intersection) | abgeleitet |
| HasCheaperMovementOption | True when an instant other than Swiftcast is available while moving: Lightspeed, an early Combust refresh, or Aspected Benefic with an injured target. | beschrieben |
| HasFreshBigMitigation(IBattleChara) | True when the member has one of the listed tank cooldowns (Rampart or a 30-40% mitigation) that was pressed only seconds ago, judged from the status time left. | beschrieben |
| HasHoroscope | = StatusHelper.PlayerHasStatus(true, StatusID.Horoscope) | abgeleitet |
| HasHoroscopeHelios | = StatusHelper.PlayerHasStatus(true, StatusID.HoroscopeHelios) | abgeleitet |
| HasSufficientMovement | = InCombat && IsMoving && MovingTime \> MovementTimeThreshold | abgeleitet |
| HealBoost | = HasNeutralSect ? NeutralSectBoost : 1f | abgeleitet |
| HeliosGcdWanted | True when a Helios GCD should heal the party: enough members below the threshold, and outside Ward Mode no oGCD party heal ready unless it is an emergency. False while AoE heals are held or one was just cast. | beschrieben |
| HeliosHp | = AoeThreshold(HeliosPotency, HeliosHeal, HeliosWardOffCap) | abgeleitet |
| HoldAoe | = AccretionGroupHealBlocked \|\| (PartyBigHealSoon && !AnyCritical(PartyHealRange)) | abgeleitet |
| HoldingDamageCard | = HasBalance \|\| HasSpear \|\| HasLord | abgeleitet |
| HoldLastLightspeedForDivination | True when the only Lightspeed charge must be kept because the next one would return too late for the coming Divination. | beschrieben |
| HoroscopeHp | = AoeThreshold(HoroscopeHeliosPotency, HoroscopeHeal) | abgeleitet |
| InFirst5sAfterDivination | = \_divinationUsedAtMs != 0 && Environment.TickCount64 - \_divinationUsedAtMs \< DivinationFirst5sMs | abgeleitet |
| IntersectionAllowedOn(IBattleChara) | True when Celestial Intersection may go on the target: it has none from this player and, with the Intersection trigger on, is not the player and a charge is left over while Macrocosmos is ready soon. | beschrieben |
| IsFreshMitigatingTank(IBattleChara) | = IsTankMember(member) && !IsHealBlocked(member) && HasFreshBigMitigation(member) | abgeleitet |
| IsHealableInRange(IBattleChara?, float) | = member != null && !member.IsDead && member.DistanceToPlayer() \<= range | abgeleitet |
| IsHealBlocked(IBattleChara) | True when healing the member is pointless: Hallowed Ground, Superbolide or Living Dead is up, or Holmgang has more than about a second left. Walking Dead does not block. | beschrieben |
| IsJustOffUndead(IBattleChara) | = member.HasStatus(false, UndeadStatus) && member.StatusTime(false, UndeadStatus) \<= UndeadReleaseSeconds | abgeleitet |
| IsLightspeedLockingSwiftcastActive | = InCombat && \_lastLightspeedUseCombatTime \> float.MinValue / 2 && CombatTime - \_lastLightspeedUseCombatTime \<= LightspeedLocksSwiftcastSeconds | abgeleitet |
| IsMovementPreferredNextGCD(IAction) | True when the next GCD is Aspected Benefic, Macrocosmos or the Combust usable right now, so it needs no Swiftcast or Lightspeed to be cast on the move. False for null. | beschrieben |
| IsOpen | = InCombat && CombatTime \< DivinationOpenerSeconds | abgeleitet |
| IsPartyMedicated | True while any party member, the player included, has the Medicated status from anyone. | beschrieben |
| IsSelf(IBattleChara) | = member.GameObjectId == Player?.GameObjectId | abgeleitet |
| IsSwiftcastLockingLightspeedActive | = InCombat && \_lastSwiftcastUseCombatTime \> float.MinValue / 2 && CombatTime - \_lastSwiftcastUseCombatTime \<= SwiftcastLocksLightspeedSeconds | abgeleitet |
| IsTankMember(IBattleChara) | = member.IsJobCategory(JobRole.Tank) | abgeleitet |
| LadyHp | = AoeThreshold(LadyPotency, LadyOfHeals) | abgeleitet |
| LandingHotPotency(IBattleChara) | Returns the HoT potency of a just used Celestial Opposition or Helios Conjunction that has not yet shown up as a status on the member; 0 if none is pending or the member is out of range. | beschrieben |
| LightspeedCapping | True when the spare-charge setting allows it and Lightspeed, with at least two charges at this level, reaches its maximum within seconds in combat while its buff is not up. | beschrieben |
| LightspeedNextChargeIn | = LightspeedPvE.Cooldown.CurrentCharges \>= LightspeedPvE.Cooldown.MaxCharges ? 0f : LightspeedPvE.Cooldown.RecastTimeRemainOneCharge | abgeleitet |
| LightspeedReadyForMovement | True when Lightspeed may be used for sustained movement: the spare-charge setting is not Manual, neither Lightspeed nor Swiftcast is up, Swiftcast was not just used, and the charge is not held for Divination. | beschrieben |
| MacrocosmosReadySoon | = MacrocosmosPvE.EnoughLevel && MacrocosmosPvE.Cooldown.WillHaveOneCharge(MacrocosmosReserveSeconds) | abgeleitet |
| MacrocosmosSignalActive | True while a trigger enabled for Macrocosmos is seen on the player: own Surecast or Sprint, or a Synastry or Intersection applied within the last seconds. | beschrieben |
| MainTank | = EnemyAggroTank ?? FindLowest(SingleHealRange, static m =\> IsTankMember(m)) | abgeleitet |
| MicrocosmosFillsAccretion(IBattleChara) | = !target.IsJobCategory(JobRole.Healer) && HasMacrocosmos && target.HasStatus(false, MacrocosmosStatus) && BeirutaAccretion.MicrocosmosSafe(PartyMembers) | abgeleitet |
| MovementAspectedBeneficTarget() | Returns the lowest-HP member below full HP in single-heal range without the player's own Aspected Benefic, tanks first; null when nobody qualifies. | beschrieben |
| MovementCombustDue(float) | True when the early-refresh setting is on, the player has moved long enough, and the current target's Combust is missing or low while its HP is at least the given value (expected damage of twelve seconds). | beschrieben |
| MovingPastGrace | = InCombat && IsMoving && MovingTime \> MovementGraceSeconds | abgeleitet |
| MovingPastLead | = HasSufficientMovement && MovingTime \> MovementTimeThreshold + MovementLeadSeconds | abgeleitet |
| NeutralSectHeliosDone | = BeirutaHealWindow.UsedSince(\_neutralSectStartedAt, ActionID.HeliosConjunctionPvE, ActionID.AspectedHeliosPvE) | abgeleitet |
| NonTankTopUp | Returns the lowest non-tank worth a single top-up heal in Ward Mode once all non-tanks in range are shielded. Null outside Ward Mode, or when enough are low for an AoE heal. | beschrieben |
| OnTerritoryChanged() | Turns Ward Mode off on a zone change, then runs the base handling. | beschrieben |
| OpenerWeaveHold | = \_openerBuffSentMs != 0 && Environment.TickCount64 - \_openerBuffSentMs \< OpenerWeaveHoldMs && !IsLastGCD(true, CombustIiiPvE, CombustIiPvE, CombustPvE) | abgeleitet |
| OppositionHp | = DirectPartThreshold(OppositionDirectPotency, OppositionCountedPotency, CelestialOppositionHeal) | abgeleitet |
| OracleGatedByDivination | = DelayOracleForAlignment && InFirst5sAfterDivination | abgeleitet |
| PartyBigHealSoon | True when a large delayed party heal is about to land: a living member has Giant Dominance or Macrocosmos, or Earthly Dominance with only seconds left. Counts the player's own as well as a co-healer's. | beschrieben |
| PartyHasHeliosHot | True when a HoT Helios was just cast or is being cast, or at least half of the living members in Helios range carry the player's Helios HoT. | beschrieben |
| PlayerStatusFresh(StatusID, float) | = StatusHelper.PlayerHasStatus(true, status) && StatusHelper.PlayerStatusTime(true, status) \> duration - SignalFreshSeconds | abgeleitet |
| RaiseGCD(out IAction?) | As CustomRotation.RaiseGCD: Offers the raise GCD of a rotation, for a rotation to override; the base offers none and returns false. Asks in this order, each under conditions of its own: AscendPvE, base.RaiseGCD(). | Auszug |
| ShouldHoldRaiseSwift | = (HasSwift \|\| IsLastAction(ActionID.SwiftcastPvE)) && MergedStatus.HasFlag(AutoStatus.Raise) | abgeleitet |
| ShouldUseLightspeedForBurst | = IsBurst && InCombat && !HasLightspeed && LightspeedPvE.EnoughLevel && DivinationPvE.EnoughLevel && (BurstPrep \|\| InFirst5sAfterDivination) | abgeleitet |
| ShouldUseLightspeedForMovement(IAction) | True when Lightspeed is ready for movement and the next GCD is not already an instant. Yields to Swiftcast when that has first priority and is ready. | beschrieben |
| ShouldUseLord | = HasLord && (HasDivination \|\| !DivinationPvE.EnoughLevel) | abgeleitet |
| ShouldUsePotionInCombat | True when a combat potion may go: potions enabled, in combat, burst on, no opener weave hold, past the first 30 seconds if the two-minute timing is chosen, and either a member is medicated, Divination is up or it is due within seconds. | beschrieben |
| ShouldUseSwiftcastForMovement(IAction) | Decides whether Swiftcast goes on the next GCD while moving. The heal-only priority wants a needed Helios GCD and no pending raise; the others skip GCDs that are instant anyway, and last resort also requires that no cheaper instant exists. | beschrieben |
| SignalIntersection | = UseMacrocosmosSignals && MacrocosmosSignalIntersection | abgeleitet |
| SignalSprint | = UseMacrocosmosSignals && MacrocosmosSignalSprint | abgeleitet |
| SignalSurecast | = UseMacrocosmosSignals && MacrocosmosSignalSurecast | abgeleitet |
| SignalSynastry | = UseMacrocosmosSignals && MacrocosmosSignalSynastry | abgeleitet |
| StellarHp | = AoeThreshold(StellarDetonationPotency, StellarDetonationHeal) | abgeleitet |
| SwiftcastReadyForMovement | True when Swiftcast is enabled for movement, off cooldown and the player has been moving long enough, with neither Swiftcast nor Lightspeed up, no raise waiting for it and no recent Lightspeed use. | beschrieben |
| SynastryHealValue | = UseCustomHPThreshold ? SynastryHeal : 0.5f | abgeleitet |
| TrackNeutralSect() | Stamps the time at which Neutral Sect came up, which marks from when a Helios counts as its shield cast. | beschrieben |
| TryAccretionAbility(out IAction?) | Heals the Accretion member due to be filled in DMU, only with the top-up option on. | beschrieben |
| TryArrowBeforeHelios(IAction, out IAction?) | Offers The Arrow on the player when the next GCD is Helios, Aspected Helios or Helios Conjunction. False in the opener, without the card or while its status is already up. | beschrieben |
| TryCountdownShield(float, out IAction?) | Runs the chosen countdown shield. | beschrieben |
| TryDraw(out IAction?) | Draws the next cards, Astral or Umbral, only once no damage card is held: a Balance, Spear or Lord of Crowns still in hand blocks it, defensive cards and Lady of Crowns do not. | beschrieben |
| TryEssentialDignityOn(IBattleChara, out IAction?) | = BeirutaAccretion.TryUseOn(EssentialDignityPvE, target, out act, usedUp: true) | abgeleitet |
| TryExaltationOn(IBattleChara, out IAction?) | Offers Exaltation on the given target unless it already has the player's own Exaltation. False with a null action otherwise. | beschrieben |
| TryHealAbility(out IAction?) | Picks the healing ability in combat with automatic healing on. | beschrieben |
| TryHealGCD(out IAction?) | Picks a healing GCD in combat with automatic healing on: Benefic II or Benefic on a critical member once Essential Dignity has no charge, Aspected Benefic on the main tank below 90 % under Neutral Sect for its shield, Helios when the group … | beschrieben |
| TryHeliosGCD(bool, out IAction?) | Casts an area heal GCD without asking for need or count: with the flag Helios Conjunction or below its level Aspected Helios, even over a running regen, and plain Helios if that is refused; without the flag plain Helios only. | beschrieben |
| TryHoroscopeUpgradeGCD(out IAction?) | Casts a Helios after the player's Horoscope so that it becomes Horoscope Helios, by option. Uses the version with regen unless the party already has it, and waits while another area heal GCD is under way. | beschrieben |
| TryIntersectionOn(IBattleChara, out IAction?) | Offers Celestial Intersection on the given target, spending the last charge if needed. False with a null action when the target is not allowed or the action cannot be used. | beschrieben |
| TryMacrocosmosSignal(out IAction?) | Casts Macrocosmos when one of the player's own chosen trigger presses is seen, whatever the number of members it reaches. Closed while a Macrocosmos already runs, and in DMU while Accretion makes its later heal unsafe. | beschrieben |
| TryMovementGCD(float, out IAction?) | Picks an instant GCD after 0.3 s of movement in combat: early Combust by option, then Aspected Benefic on a hurt member without it, tanks first. | beschrieben |
| TryNeutralSectHeliosGCD(out IAction?) | Casts one Helios with regen per Neutral Sect for its party shield, once four or more members within 15 yalms lack that shield. Closed while Accretion in DMU blocks group heals. | beschrieben |
| TryOpenerDivination(float, out IAction?) | Sends the first Divination in the last 0.35 s of the countdown, with the 0 s opener chosen, burst on and no cast running. Writes the time it was sent, which starts the 3.5 s hold of the other weaves and the delay of Oracle. | beschrieben |
| TryPriorityWeaves(out IAction?) | Picks the timed weaves in combat: Divination in burst after the opener time, noting when it went; Lightspeed, potion, Balance or Spear, Lord of Crowns, Lady of Crowns with the next draw due, the draw, then Oracle, by option 5 s after … | beschrieben |
| TryRaidwideIntersection(out IAction?) | Puts Celestial Intersection on the lowest member within 30 yalms who is no tank and does not carry it. | beschrieben |
| TrySynastryPairing(IAction, out IAction?) | Offers Synastry when the next GCD is Benefic II, on another member below the Synastry HP threshold, tanks first. False while Synastry is up or serves as the Macrocosmos trigger. | beschrieben |
| TryTankMitigation(IBattleChara?, out IAction?) | Protects the given tank: Celestial Intersection first, its last charge included, then Exaltation, each only if he does not carry it from this Astrologian. | beschrieben |
| TryUtilityCards(out IAction?) | Offers The Bole or The Spire on a mitigating or low tank, before a raidwide on a non-tank, or on the main tank when the next draw is near, then The Ewer on an injured member. | beschrieben |
| UpdateInfo() | Runs the per-update tracking: Ward Mode toast and switch-off on death, raidwide preparation, and the start of Neutral Sect. | beschrieben |
| UpdateMovementCooldownTracking() | Records the combat time at which Lightspeed and Swiftcast were last seen as the last action; both stamps reset out of combat. They feed the locks that keep the two from being used right after each other. | beschrieben |
| UtilityCardsHeld | = IsOpen \|\| HasDivination \|\| OpenerWeaveHold | abgeleitet |
