# Rotations.Healer.Astrologian

<!-- Written by function_docs.py; changes here are overwritten. -->

Basisklasse des Jobs Astrologian mit seinen Aktionen und die Rotationen für ihn.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

## AST_DefaultPVP

Rotation "Default PVP". (abgeleitet)

[AST_Default.PVP.cs](../../RotationSolver/Rotations/Healer/Astrologian/AST_Default.PVP.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AttackAbility(IAction, out IAction?) | Asks in this order: DiabrosisPvP, MinorArcanaPvP, LordOfCrownsPvP, GravityIiPvP\_29248, FallMaleficPvP\_29246, GravityIiPvP\_29248, FallMaleficPvP\_29246, base.AttackAbility(). | abgeleitet |
| DefenseSingleGCD(out IAction?) | Asks in this order: StoneskinIiPvP, base.DefenseSingleGCD(). | abgeleitet |
| EmergencyAbility(IAction, out IAction?) | Asks in this order: MicrocosmosPvP, LadyOfCrownsPvP, AspectedBeneficPvP\_29247, LadyOfCrownsPvP, MicrocosmosPvP, OraclePvP, base.EmergencyAbility(). | abgeleitet |
| GeneralGCD(out IAction?) | Asks in this order: MacrocosmosPvP, GravityIiPvP, FallMaleficPvP, base.GeneralGCD(). | abgeleitet |
| HealAreaGCD(out IAction?) | Asks in this order: LadyOfCrownsPvP, base.HealAreaGCD(). | abgeleitet |
| HealSingleAbility(IAction, out IAction?) | Asks in this order: LadyOfCrownsPvP, MicrocosmosPvP, base.HealSingleAbility(). | abgeleitet |
| HealSingleGCD(out IAction?) | Asks in this order: HaelanPvP, AspectedBeneficPvP, base.HealSingleGCD(). | abgeleitet |

## AST_Reborn

Rotation "Reborn". (abgeleitet)

[AST_Reborn.Universal.cs](../../RotationSolver/Rotations/Healer/Astrologian/AST_Reborn.Universal.cs) · [AST_Reborn.cs](../../RotationSolver/Rotations/Healer/Astrologian/AST_Reborn.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AttackAbility(IAction, out IAction?) | Asks in this order: LordOfCrownsPvE, DivinationPvE, AstralDrawPvE, LightspeedPvE, CanUseWhileMoving(), EarthlyStarPvE, LordOfCrownsPvE, base.AttackAbility(). | abgeleitet |
| BurstMedicineWindow | True while Divination is on the player, or in the group's burst window when RSR does not press Divination at all. The own tincture comes under Divination, not ahead of it: the party's buff does not wait for it. | beschrieben |
| CanHealAreaSpell | = base.CanHealAreaSpell && GcdHealsAllowed(GCDHeal) | abgeleitet |
| CanHealSingleSpell | = base.CanHealSingleSpell && GcdHealsAllowed(GCDHeal) | abgeleitet |
| CountDownAction(float) | Picks the pre-pull action by the seconds left: Astral Draw, Earthly Star at its configured time, the tincture, and Malefic so that it lands at the pull. Falls back to the base countdown. | beschrieben |
| DefenseAreaAbility(IAction, out IAction?) | Asks in this order: SunSignPvE, EarthlyStarPvE, base.DefenseAreaAbility(), CollectiveUnconsciousPvE, base.DefenseAreaAbility(). | abgeleitet |
| DefenseAreaGCD(out IAction?) | Asks in this order: base.DefenseAreaGCD(), NeutralSectPvE, (HeliosConjunctionPvE.EnoughLevel ? HeliosConjunctionPvE : AspectedHeliosPvE), MacrocosmosPvE, base.DefenseAreaGCD(). | abgeleitet |
| DefenseSingleAbility(IAction, out IAction?) | Asks in this order: ExaltationPvE, TheBolePvE, TheSpirePvE, CelestialIntersectionPvE, base.DefenseSingleAbility(). | abgeleitet |
| DefenseSingleGCD(out IAction?) | Asks in this order: base.DefenseSingleGCD(), NeutralSectPvE, AspectedBeneficPvE, base.DefenseSingleGCD(). | abgeleitet |
| DisplayRotationStatus() | Draws as text whether Suntouched ends within one to four GCDs, and its remaining seconds. | beschrieben |
| EmergencyAbility(IAction, out IAction?) | Asks in this order: base.EmergencyAbility(), OraclePvE, NeutralSectPvE, HoroscopePvE, SynastryPvE, StellarDetonationPvE, base.EmergencyAbility(). | abgeleitet |
| GeneralAbility(IAction, out IAction?) | Asks in this order: SunSignPvE, LadyOfCrownsPvE, TheEwerPvE, TheBolePvE, TheArrowPvE, TheSpirePvE, AstralDrawPvE, UmbralDrawPvE, TheBalancePvE, TheSpearPvE, TryChargedBarrierAtCap(), base.GeneralAbility(). | abgeleitet |
| GeneralGCD(out IAction?) | Asks in this order: base.GeneralGCD(), MacrocosmosPvE, TrySustainAspectedBeneficOnTank(), dueCombust, GravityIiPvE, GravityPvE, CombustIiiPvE, CombustIiPvE, CombustPvE, FallMaleficPvE, MaleficIvPvE, MaleficIiiPvE, MaleficIiPvE, MaleficPvE … | abgeleitet |
| HealAreaAbility(IAction, out IAction?) | Asks in this order: StellarDetonationPvE, MicrocosmosPvE, base.HealAreaAbility(), CelestialOppositionPvE, StellarDetonationPvE, HoroscopePvE\_16558, HoroscopePvE, LadyOfCrownsPvE, base.HealAreaAbility(). | abgeleitet |
| HealAreaGCD(out IAction?) | Asks in this order: base.HealAreaGCD(), HeliosConjunctionPvE, AspectedHeliosPvE, HeliosPvE, TrySustainAspectedBeneficOnTank(), base.HealAreaGCD(). | abgeleitet |
| HealSingleAbility(IAction, out IAction?) | Asks in this order: base.HealSingleAbility(), TheArrowPvE, TheEwerPvE, EssentialDignityPvE, CelestialIntersectionPvE, LastResortOnFigure(), CelestialIntersectionPvE, base.HealSingleAbility(). | abgeleitet |
| HealSingleGCD(out IAction?) | Asks in this order: base.HealSingleGCD(), EssentialDignityPvE, base.HealSingleGCD(), AspectedBeneficPvE, TrySustainAspectedBeneficOnTank(), BeneficIiPvE, BeneficPvE, base.HealSingleGCD(). | abgeleitet |
| InBurstStatus | = HasDivination | abgeleitet |
| InBurstWindow | = HasDivination \|\| !DivinationPvE.EnoughLevel \|\| DivinationPvE.Cooldown.HasOneCharge \|\| DivinationPvE.Cooldown.WillHaveOneCharge(5) | abgeleitet |
| RaiseGCD(out IAction?) | Asks in this order: AscendPvE, base.RaiseGCD(). | abgeleitet |
| SwiftRaisePending | No GCD method spends the Swiftcast kept for a raise, while the option for it is on. | 1× bestätigt |
| TrySustainAspectedBeneficOnTank(out IAction?) | Proactive wall-to-wall sustain: keep Aspected Benefic up on the tank as they commit to a pull. | 1× bestätigt |

## AST_Reborn.EssentialPrioStrategy

One of UseGCDs, CappedCharges, AnyCharges. (abgeleitet)

[AST_Reborn.cs](../../RotationSolver/Rotations/Healer/Astrologian/AST_Reborn.cs)

## AstrologianRotation

Holds what every Astrologian rotation shares: the cards and draw state from the job gauge, status checks, and the settings of all Astrologian actions in PvE and PvP. (beschrieben)

[AstrologianRotation.HealTarget.cs](../../RotationSolver/Rotations/Healer/Astrologian/AstrologianRotation.HealTarget.cs) · [AstrologianRotation.PvP.cs](../../RotationSolver/Rotations/Healer/Astrologian/AstrologianRotation.PvP.cs) · [AstrologianRotation.Universal.cs](../../RotationSolver/Rotations/Healer/Astrologian/AstrologianRotation.Universal.cs) · [AstrologianRotation.cs](../../RotationSolver/Rotations/Healer/Astrologian/AstrologianRotation.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| ActiveDraw | Can use Umbral or Astral draw, active draw matching what the next draw will be, ASTRAL, UMBRAL | 1× bestätigt |
| Card1 | = JobGauge.Card1 | abgeleitet |
| Card2 | = JobGauge.Card2 | abgeleitet |
| Card3 | = JobGauge.Card3 | abgeleitet |
| DisplayBaseStatus() | Draws the three cards, the crown card, the next draw and the minimum MP for a raise as text. | beschrieben |
| DrawnCrownCard | Indicates the state of Minor Arcana and which card will be used next when activating Minor Arcana, LORD = 7, LADY = 8 | 1× bestätigt |
| GroupHealOverTimeAnswers(int, float) | Aspected Helios, later Helios Conjunction (concept 07, "Wann der Gruppen-HoT des Jobs die Reinigung ersetzt", A1371). | 1× bestätigt |
| HasArrow | = HasCard(CardType.Arrow) | abgeleitet |
| HasBalance | = HasCard(CardType.Balance) | abgeleitet |
| HasBole | = HasCard(CardType.Bole) | abgeleitet |
| HasCard(CardType) | Whether any of the three drawn cards is card. | 1× bestätigt |
| HasCollectiveUnconscious | Is holding bubble. | **verlässlich** |
| HasDivination | Has Divination. | 1× bestätigt |
| HasEarthlyDominance | Able to execute Earthly Dominance Stellar Detonation. | 1× bestätigt |
| HasEwer | = HasCard(CardType.Ewer) | abgeleitet |
| HasGiantDominance | Able to execute Giant Dominance Stellar Detonation. | 1× bestätigt |
| HasLady | = DrawnCrownCard == CardType.Lady | abgeleitet |
| HasLightspeed | Has Lightspeed. | 1× bestätigt |
| HasLord | = DrawnCrownCard == CardType.Lord | abgeleitet |
| HasMacrocosmos | Has Macrocosmos. | 1× bestätigt |
| HasNeutralSect | Has NeutralSect | 1× bestätigt |
| HasSpear | = HasCard(CardType.Spear) | abgeleitet |
| HasSpire | = HasCard(CardType.Spire) | abgeleitet |
| HasSynastry | Has Synastry. | 1× bestätigt |
| HotAgainstDotByJob(out IAction?) | Aspected Benefic against an enemy's damage over time on one member; Helios Conjunction, below its level Aspected Helios, on more than one (concept 08, "Schaden über Zeit: HoT gegen DoT", A432). | 1× bestätigt |
| KeepPlacedAreaOffIdleEnemies(out IAction?) | Sets the player's Earthly Star off while an enemy not fighting yet that the pull guard spares is still outside its reach and, at the rate it has closed in over the last GCD, reaches the edge within one GCD - the longest wait for the next … | 1× bestätigt |
| MedicineType | = MedicineType.Mind | abgeleitet |
| ModifyAscendPvE(ref ActionSetting) | Settings of the action AscendPvE: sets IsFriendly, ActionCheck. | abgeleitet |
| ModifyAspectedBeneficPvE(ref ActionSetting) | Settings of the action AspectedBeneficPvE: sets TargetStatusProvide, GCDSingleHeal, IsFriendly. | abgeleitet |
| ModifyAspectedBeneficPvP(ref ActionSetting) | Settings of the action AspectedBeneficPvP: changes nothing. | abgeleitet |
| ModifyAspectedBeneficPvP\_29247(ref ActionSetting) | Settings of the action AspectedBeneficPvP\_29247: sets ActionCheck, MPOverride. | abgeleitet |
| ModifyAspectedHeliosPvE(ref ActionSetting) | Settings of the action AspectedHeliosPvE: sets StatusProvide, UnlockedByQuestID, IsFriendly, CreateConfig. | abgeleitet |
| ModifyAstralDrawPvE(ref ActionSetting) | Settings of the action AstralDrawPvE: sets ActionCheck, IsFriendly. | abgeleitet |
| ModifyBeneficIiPvE(ref ActionSetting) | Settings of the action BeneficIiPvE: sets IsFriendly, GCDSingleHeal. | abgeleitet |
| ModifyBeneficPvE(ref ActionSetting) | Settings of the action BeneficPvE: sets IsFriendly, GCDSingleHeal. | abgeleitet |
| ModifyCelestialIntersectionPvE(ref ActionSetting) | Settings of the action CelestialIntersectionPvE: sets TargetStatusProvide, IsFriendly. | abgeleitet |
| ModifyCelestialOppositionPvE(ref ActionSetting) | Settings of the action CelestialOppositionPvE: sets TargetStatusProvide, UnlockedByQuestID, IsFriendly, CreateConfig. | abgeleitet |
| ModifyCelestialRiverPvP(ref ActionSetting) | Settings of the action CelestialRiverPvP: sets CreateConfig. | abgeleitet |
| ModifyCollectiveUnconsciousPvE(ref ActionSetting) | Settings of the action CollectiveUnconsciousPvE: sets TargetStatusProvide, UnlockedByQuestID, IsFriendly, CreateConfig. | abgeleitet |
| ModifyCombustIiiPvE(ref ActionSetting) | Settings of the action CombustIiiPvE: sets TargetStatusProvide, Dot, CreateConfig. | abgeleitet |
| ModifyCombustIiPvE(ref ActionSetting) | Settings of the action CombustIiPvE: sets TargetStatusProvide, Dot, CreateConfig. | abgeleitet |
| ModifyCombustPvE(ref ActionSetting) | Settings of the action CombustPvE: sets TargetStatusProvide, Dot, CreateConfig. | abgeleitet |
| ModifyDivinationPvE(ref ActionSetting) | Settings of the action DivinationPvE: sets StatusProvide, StatusFromSelf, TargetType, CreateConfig. | abgeleitet |
| ModifyDoubleCastPvP(ref ActionSetting) | Settings of the action DoubleCastPvP: sets ActionCheck, IsFriendly, CreateConfig. | abgeleitet |
| ModifyEarthlyStarPvE(ref ActionSetting) | Settings of the action EarthlyStarPvE: sets StatusProvide, IsFriendly, CreateConfig. | abgeleitet |
| ModifyEpicyclePvP(ref ActionSetting) | Settings of the action EpicyclePvP: sets SpecialType, IsFriendly, BackstepDistance. | abgeleitet |
| ModifyEssentialDignityPvE(ref ActionSetting) | Settings of the action EssentialDignityPvE: sets IsFriendly. | abgeleitet |
| ModifyExaltationPvE(ref ActionSetting) | Settings of the action ExaltationPvE: sets TargetStatusProvide, IsFriendly. | abgeleitet |
| ModifyFallMaleficPvE(ref ActionSetting) | Settings of the action FallMaleficPvE: changes nothing. | abgeleitet |
| ModifyFallMaleficPvP(ref ActionSetting) | Settings of the action FallMaleficPvP: changes nothing. | abgeleitet |
| ModifyFallMaleficPvP\_29246(ref ActionSetting) | Settings of the action FallMaleficPvP\_29246: sets ActionCheck, MPOverride. | abgeleitet |
| ModifyGravityIiPvE(ref ActionSetting) | Settings of the action GravityIiPvE: sets CreateConfig. | abgeleitet |
| ModifyGravityIiPvP(ref ActionSetting) | Settings of the action GravityIiPvP: sets CreateConfig. | abgeleitet |
| ModifyGravityIiPvP\_29248(ref ActionSetting) | Settings of the action GravityIiPvP\_29248: sets ActionCheck, MPOverride, CreateConfig. | abgeleitet |
| ModifyGravityPvE(ref ActionSetting) | Settings of the action GravityPvE: sets UnlockedByQuestID, CreateConfig. | abgeleitet |
| ModifyHeliosConjunctionPvE(ref ActionSetting) | Settings of the action HeliosConjunctionPvE: sets StatusProvide, IsFriendly, CreateConfig. | abgeleitet |
| ModifyHeliosPvE(ref ActionSetting) | Settings of the action HeliosPvE: sets IsFriendly, CreateConfig. | abgeleitet |
| ModifyHoroscopePvE(ref ActionSetting) | Settings of the action HoroscopePvE: sets TargetStatusProvide, IsFriendly, CreateConfig. | abgeleitet |
| ModifyHoroscopePvE\_16558(ref ActionSetting) | Settings of the action HoroscopePvE\_16558: sets StatusNeed, IsFriendly, CreateConfig. | abgeleitet |
| ModifyLadyOfCrownsPvE(ref ActionSetting) | Settings of the action LadyOfCrownsPvE: sets ActionCheck, IsFriendly, CreateConfig. | abgeleitet |
| ModifyLadyOfCrownsPvP(ref ActionSetting) | Settings of the action LadyOfCrownsPvP: sets ActionCheck, IsFriendly, MPOverride, CreateConfig. | abgeleitet |
| ModifyLightspeedPvE(ref ActionSetting) | Settings of the action LightspeedPvE: sets StatusProvide, ActionCheck, CreateConfig. | abgeleitet |
| ModifyLordOfCrownsPvE(ref ActionSetting) | Settings of the action LordOfCrownsPvE: sets ActionCheck, IsFriendly, CreateConfig. | abgeleitet |
| ModifyLordOfCrownsPvP(ref ActionSetting) | Settings of the action LordOfCrownsPvP: sets ActionCheck, IsFriendly, MPOverride, CreateConfig. | abgeleitet |
| ModifyMacrocosmosPvE(ref ActionSetting) | Settings of the action MacrocosmosPvE: sets TargetStatusProvide, StatusProvide, CreateConfig. | abgeleitet |
| ModifyMacrocosmosPvP(ref ActionSetting) | Settings of the action MacrocosmosPvP: sets IsFriendly, CreateConfig. | abgeleitet |
| ModifyMaleficIiiPvE(ref ActionSetting) | Settings of the action MaleficIiiPvE: changes nothing. | abgeleitet |
| ModifyMaleficIiPvE(ref ActionSetting) | Settings of the action MaleficIiPvE: sets UnlockedByQuestID. | abgeleitet |
| ModifyMaleficIvPvE(ref ActionSetting) | Settings of the action MaleficIvPvE: changes nothing. | abgeleitet |
| ModifyMaleficPvE(ref ActionSetting) | Settings of the action MaleficPvE: changes nothing. | abgeleitet |
| ModifyMicrocosmosPvE(ref ActionSetting) | Settings of the action MicrocosmosPvE: sets StatusNeed, IsFriendly, CreateConfig. | abgeleitet |
| ModifyMicrocosmosPvP(ref ActionSetting) | Settings of the action MicrocosmosPvP: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifyMinorArcanaPvE(ref ActionSetting) | Settings of the action MinorArcanaPvE: changes nothing. | abgeleitet |
| ModifyMinorArcanaPvP(ref ActionSetting) | Settings of the action MinorArcanaPvP: sets IsFriendly. | abgeleitet |
| ModifyNeutralSectPvE(ref ActionSetting) | Settings of the action NeutralSectPvE: sets CreateConfig, IsFriendly, StatusProvide. | abgeleitet |
| ModifyOraclePvE(ref ActionSetting) | Settings of the action OraclePvE: sets StatusNeed, CreateConfig. | abgeleitet |
| ModifyOraclePvP(ref ActionSetting) | Settings of the action OraclePvP: sets ActionCheck, MPOverride, CreateConfig. | abgeleitet |
| ModifyPlayIiiPvE(ref ActionSetting) | Settings of the action PlayIiiPvE: changes nothing. | abgeleitet |
| ModifyPlayIiPvE(ref ActionSetting) | Settings of the action PlayIiPvE: changes nothing. | abgeleitet |
| ModifyPlayIPvE(ref ActionSetting) | Settings of the action PlayIPvE: changes nothing. | abgeleitet |
| ModifyRetrogradePvP(ref ActionSetting) | Settings of the action RetrogradePvP: sets ActionCheck, IsFriendly, MPOverride, SpecialType, ObjectBasedMovementObjectOID. | abgeleitet |
| ModifyStellarDetonationPvE(ref ActionSetting) | Settings of the action StellarDetonationPvE: sets StatusNeed, CreateConfig. | abgeleitet |
| ModifySunSignPvE(ref ActionSetting) | Settings of the action SunSignPvE: sets StatusNeed, StatusProvide, MPOverride, IsFriendly, TargetType, CreateConfig. | abgeleitet |
| ModifySynastryPvE(ref ActionSetting) | Settings of the action SynastryPvE: sets TargetType, TargetStatusProvide, StatusProvide, UnlockedByQuestID, IsFriendly, HealsWithNextGcd. | abgeleitet |
| ModifyTheArrowPvE(ref ActionSetting) | Settings of the action TheArrowPvE: sets ActionCheck, TargetStatusProvide, TargetType, IsFriendly. | abgeleitet |
| ModifyTheBalancePvE(ref ActionSetting) | Settings of the action TheBalancePvE: sets ActionCheck, TargetStatusProvide, TargetType, IsFriendly. | abgeleitet |
| ModifyTheBolePvE(ref ActionSetting) | Settings of the action TheBolePvE: sets ActionCheck, TargetStatusProvide, TargetType, IsFriendly. | abgeleitet |
| ModifyTheEwerPvE(ref ActionSetting) | Settings of the action TheEwerPvE: sets ActionCheck, TargetStatusProvide, TargetType, IsFriendly. | abgeleitet |
| ModifyTheSpearPvE(ref ActionSetting) | Settings of the action TheSpearPvE: sets ActionCheck, TargetStatusProvide, TargetType, IsFriendly. | abgeleitet |
| ModifyTheSpirePvE(ref ActionSetting) | Settings of the action TheSpirePvE: sets ActionCheck, TargetStatusProvide, TargetType, IsFriendly. | abgeleitet |
| ModifyUmbralDrawPvE(ref ActionSetting) | Settings of the action UmbralDrawPvE: sets ActionCheck, IsFriendly. | abgeleitet |
| OwnStar() | The player's own star, while one stands: only then does the player carry one of the two dominance effects. | 1× bestätigt |
| Raise | = AscendPvE | abgeleitet |
| SingleTargetFiller() | Returns the potency of the best single-target filler at the player's current level (Malefic up to Fall Malefic), for DoT break-even checks. | beschrieben |

## BeirutaAST

Rotation "BeirutaAST". (abgeleitet)

[BeirutaAST.cs](../../RotationSolver/Rotations/Healer/Astrologian/BeirutaAST.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AccretionGroupHealBlocked | = BeirutaAccretion.GroupHealBlocked(PartyMembers) | abgeleitet |
| AnyCritical(float) | True when any living, not heal-blocked party member within the range (yalms) is below the critical HP ratio. | beschrieben |
| AoeHealGcdPending | = BeirutaHealWindow.GcdJustUsed(ActionID.HeliosPvE, ActionID.AspectedHeliosPvE, ActionID.HeliosConjunctionPvE) | abgeleitet |
| AoeNeeded(float, float) | = CountInjured(range, threshold) \>= AoeInjuredCount | abgeleitet |
| AoeOgcdHealReady | True when an oGCD party heal is at hand: Lady of Crowns, Giant Dominance, Horoscope Helios or Celestial Opposition off cooldown. Holds back Helios GCDs outside Ward Mode. | beschrieben |
| AoeThreshold(float, float, float) | = BeirutaHealModel.Threshold(potency, HealBoost, WardMode, UseCustomHPThreshold, customWardOff, PartyMembers, wardOffCap) | abgeleitet |
| AttackAbility(IAction, out IAction?) | Asks in this order: TryPriorityWeaves(), SwiftcastPvE, LightspeedPvE, EarthlyStarPvE, LightspeedPvE, base.AttackAbility(). | abgeleitet |
| AutoUpgradeHoroscopeValue | = !UseCustomHPThreshold \|\| AutoUpgradeHoroscope | abgeleitet |
| BurstCardsAllowed | = !DivinationPvE.EnoughLevel \|\| HasDivination | abgeleitet |
| BurstPrep | = DivinationPvE.EnoughLevel && DivinationDueIn \<= LightspeedBurstLeadSeconds | abgeleitet |
| CanRunHealEngine | = Service.Config.AutoHeal && InCombat | abgeleitet |
| CanUseCurrentCombust(out IAction?, bool) | Asks in this order: CombustIiiPvE, CombustIiPvE, CombustPvE. | abgeleitet |
| CanUseCurrentGravity(out IAction?) | Asks in this order: GravityIiPvE, GravityPvE. | abgeleitet |
| CanUseCurrentMalefic(out IAction?) | Asks in this order: FallMaleficPvE, MaleficIvPvE, MaleficIiiPvE, MaleficIiPvE, MaleficPvE. | abgeleitet |
| ConjunctionHp | = DirectPartThreshold(ConjunctionDirectPotency, ConjunctionCountedPotency, HeliosConjunctionHeal) | abgeleitet |
| CountDownAction(float) | Turns Ward Mode off and returns the pre-pull action: Malefic timed to land at the pull, then opener Divination, potion, Earthly Star, the chosen shield or Astral Draw. Null during the first second of a countdown, else the base action. | beschrieben |
| CountdownDelayPassed(float) | Returns true once the same countdown has been seen for about a second. Restarts the wait when calls stop for half a second or the remaining time jumps up, so it writes the tracking fields on every call. | beschrieben |
| CountInjured(float, float) | Counts living party members within the range (yalms) who are not heal-blocked and count as injured: under half HP, or effective HP including incoming HoTs below the threshold (0..1). | beschrieben |
| CountInjuredWithHoroscope(float) | Counts living, not heal-blocked members at any distance who hold the player's Horoscope Helios and count as injured below the threshold (0..1). | beschrieben |
| CountsAsInjured(IBattleChara, float) | = member.GetHealthRatio() \< BeirutaHealModel.AlwaysInjuredHp \|\| EffectiveHpRatio(member) \< threshold | abgeleitet |
| CountWithoutNeutralSectShield(float) | Counts living party members within the range (yalms) who lack the Neutral Sect shield from this player. | beschrieben |
| CurrentTargetCombustMissingOrEnding(float) | True when the current target lacks the player's own Combust of the highest learned rank or it ends within the given seconds. False without a target. | beschrieben |
| CurrentTargetHasEnoughHpForCombust(float) | = CurrentTarget != null && CurrentTarget.CurrentHp \>= expectedHpToLive12Seconds | abgeleitet |
| DefenseAreaAbility(IAction, out IAction?) | Asks in this order: TryRaidwideIntersection(), base.DefenseAreaAbility(). | abgeleitet |
| DefenseAreaGCD(out IAction?) | Asks in this order: TryNeutralSectHeliosGCD(), base.DefenseAreaGCD(). | abgeleitet |
| DefenseSingleAbility(IAction, out IAction?) | Asks in this order: TryTankMitigation(), base.DefenseSingleAbility(). | abgeleitet |
| DirectPartThreshold(float, float, float) | = WardMode ? BeirutaHealModel.RoundToFive(BeirutaHealModel.FullUseHp(directPotency, HealBoost)) : AoeThreshold(countedPotency, customWardOff) | abgeleitet |
| DisplayRotationStatus() | Draws the Astrologian state in the status window: seconds to Divination, Lightspeed hold, Macrocosmos trigger, AoE hold and heal boost. Does not call the base display. | beschrieben |
| DivIn | = DivinationPvE.Cooldown.CurrentCharges \>= 1 ? 0f : DivinationPvE.Cooldown.RecastTimeRemainOneCharge | abgeleitet |
| DivinationDueIn | Returns the seconds until Divination may be cast: the longer of its remaining recast and what is left of the chosen opener delay (the full delay out of combat). MaxValue while Divination is not learned. | beschrieben |
| DivinationOpenerPassed | = InCombat && !CombatElapsedLess(DivinationOpenerSeconds) | abgeleitet |
| DivinationOpenerSeconds | = DivinationOpener switch { DivinationOpenerTiming.ZeroSeconds =\> 0f, DivinationOpenerTiming.OneGcd =\> 2.2f, DivinationOpenerTiming.TwoGcd =\> 5.1f, \_ =\> 7.2f, } | abgeleitet |
| DrawReadySoon(uint) | True when Astral Draw or Umbral Draw is learned and has a charge ready within the given number of GCDs. | beschrieben |
| EffectiveHpRatio(IBattleChara) | = BeirutaHealModel.EffectiveHpRatio(member, WardMode, LandingHotPotency(member)) | abgeleitet |
| EmergencyAbility(IAction, out IAction?) | Asks in this order: TryPriorityWeaves(), TryAccretionAbility(), TryHealAbility(), TrySynastryPairing(), TryArrowBeforeHelios(), base.EmergencyAbility(). | abgeleitet |
| EmergencyGCD(IAction?, out IAction?) | Asks in this order: base.EmergencyGCD(). | abgeleitet |
| EnemyAggroTank | Returns the tank in the party that the player's current target is targeting; null without a target or when it targets someone else. | beschrieben |
| EssentialDignityLastValue | = UseCustomHPThreshold ? EssentialDignityLast : 0.3f | abgeleitet |
| EssentialDignityReady | = EssentialDignityPvE.EnoughLevel && EssentialDignityPvE.IsEnabled && EssentialDignityPvE.Cooldown.HasOneCharge | abgeleitet |
| EssentialDignitySecondValue | = UseCustomHPThreshold ? EssentialDignitySecond : 0.5f | abgeleitet |
| EssentialDignityThirdValue | = UseCustomHPThreshold ? EssentialDignityThird : 0.7f | abgeleitet |
| EssentialDignityThreshold | = EssentialDignityPvE.Cooldown.CurrentCharges switch { \>= 3 =\> EssentialDignityThirdValue, 2 =\> EssentialDignitySecondValue, \_ =\> EssentialDignityLastValue, } | abgeleitet |
| FindLowest(float, Func\<IBattleChara, bool\>) | Returns the living party member with the lowest HP ratio within the range (yalms) that passes the filter, skipping heal-blocked members; null when none fits. | beschrieben |
| GeneralAbility(IAction, out IAction?) | Asks in this order: SunSignPvE, TryUtilityCards(), base.GeneralAbility(). | abgeleitet |
| GeneralGCD(out IAction?) | Asks in this order: base.GeneralGCD(), TryMacrocosmosSignal(), TryNeutralSectHeliosGCD(), TryHoroscopeUpgradeGCD(), TryHealGCD(), CanUseCurrentGravity(), CanUseCurrentCombust(), TryMovementGCD(), CanUseCurrentMalefic(), base.GeneralGCD(). | abgeleitet |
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
| RaiseGCD(out IAction?) | Asks in this order: AscendPvE, base.RaiseGCD(). | abgeleitet |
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
| TryAccretionAbility(out IAction?) | Asks in this order: MicrocosmosPvE. | abgeleitet |
| TryArrowBeforeHelios(IAction, out IAction?) | Offers The Arrow on the player when the next GCD is Helios, Aspected Helios or Helios Conjunction. False in the opener, without the card or while its status is already up. | beschrieben |
| TryCountdownShield(float, out IAction?) | Asks in this order: TryIntersectionOn(), NeutralSectPvE, TryHeliosGCD(). | abgeleitet |
| TryDraw(out IAction?) | Asks in this order: AstralDrawPvE, UmbralDrawPvE. | abgeleitet |
| TryEssentialDignityOn(IBattleChara, out IAction?) | = BeirutaAccretion.TryUseOn(EssentialDignityPvE, target, out act, usedUp: true) | abgeleitet |
| TryExaltationOn(IBattleChara, out IAction?) | Offers Exaltation on the given target unless it already has the player's own Exaltation. False with a null action otherwise. | beschrieben |
| TryHealAbility(out IAction?) | Asks in this order: TryEssentialDignityOn(), TryRaidwideIntersection(), TryTankMitigation(), TryIntersectionOn(), TryEssentialDignityOn(), LadyOfCrownsPvE, StellarDetonationPvE, HoroscopePvE\_16558, CelestialOppositionPvE … | abgeleitet |
| TryHealGCD(out IAction?) | Asks in this order: TryHeliosGCD(). | abgeleitet |
| TryHeliosGCD(bool, out IAction?) | Asks in this order: HeliosConjunctionPvE, AspectedHeliosPvE, HeliosPvE. | abgeleitet |
| TryHoroscopeUpgradeGCD(out IAction?) | Asks in this order: TryHeliosGCD(). | abgeleitet |
| TryIntersectionOn(IBattleChara, out IAction?) | Offers Celestial Intersection on the given target, spending the last charge if needed. False with a null action when the target is not allowed or the action cannot be used. | beschrieben |
| TryMacrocosmosSignal(out IAction?) | Asks in this order: MacrocosmosPvE. | abgeleitet |
| TryMovementGCD(float, out IAction?) | Asks in this order: CanUseCurrentCombust(). | abgeleitet |
| TryNeutralSectHeliosGCD(out IAction?) | Asks in this order: TryHeliosGCD(). | abgeleitet |
| TryOpenerDivination(float, out IAction?) | Asks in this order: DivinationPvE. | abgeleitet |
| TryPriorityWeaves(out IAction?) | Asks in this order: DivinationPvE, LightspeedPvE, UseBurstMedicine(), TheBalancePvE, TheSpearPvE, LordOfCrownsPvE, LadyOfCrownsPvE, TryDraw(), OraclePvE. | abgeleitet |
| TryRaidwideIntersection(out IAction?) | Asks in this order: TryIntersectionOn(). | abgeleitet |
| TrySynastryPairing(IAction, out IAction?) | Offers Synastry when the next GCD is Benefic II, on another member below the Synastry HP threshold, tanks first. False while Synastry is up or serves as the Macrocosmos trigger. | beschrieben |
| TryTankMitigation(IBattleChara?, out IAction?) | Asks in this order: TryIntersectionOn(), TryExaltationOn(). | abgeleitet |
| TryUtilityCards(out IAction?) | Offers The Bole or The Spire on a mitigating or low tank, before a raidwide on a non-tank, or on the main tank when the next draw is near, then The Ewer on an injured member. | beschrieben |
| UpdateInfo() | Runs the per-update tracking: Ward Mode toast and switch-off on death, raidwide preparation, and the start of Neutral Sect. | beschrieben |
| UpdateMovementCooldownTracking() | Records the combat time at which Lightspeed and Swiftcast were last seen as the last action; both stamps reset out of combat. They feed the locks that keep the two from being used right after each other. | beschrieben |
| UtilityCardsHeld | = IsOpen \|\| HasDivination \|\| OpenerWeaveHold | abgeleitet |

## BeirutaAST.CountdownShieldStrategy

One of None, TankAspectedBeneficIntersection, NeutralSectHeliosConjunction. (abgeleitet)

[BeirutaAST.cs](../../RotationSolver/Rotations/Healer/Astrologian/BeirutaAST.cs)

## BeirutaAST.DivinationOpenerTiming

One of ZeroSeconds, OneGcd, TwoGcd, ThreeGcd. (abgeleitet)

[BeirutaAST.cs](../../RotationSolver/Rotations/Healer/Astrologian/BeirutaAST.cs)

## BeirutaAST.EarthlyStarUsage

One of OnCooldown, Manual. (abgeleitet)

[BeirutaAST.cs](../../RotationSolver/Rotations/Healer/Astrologian/BeirutaAST.cs)

## BeirutaAST.LightspeedOtherChargeUsage

One of Manual, Movement, MovementAndCap. (abgeleitet)

[BeirutaAST.cs](../../RotationSolver/Rotations/Healer/Astrologian/BeirutaAST.cs)

## BeirutaAST.PotTiming

One of Opener, TwoMinutes. (abgeleitet)

[BeirutaAST.cs](../../RotationSolver/Rotations/Healer/Astrologian/BeirutaAST.cs)

## BeirutaAST.SwiftcastMovementPriority

One of LastResort, First, HealOnly. (abgeleitet)

[BeirutaAST.cs](../../RotationSolver/Rotations/Healer/Astrologian/BeirutaAST.cs)
