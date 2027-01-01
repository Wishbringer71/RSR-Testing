# Rotations.Healer.Astrologian.AstrologianRotation

<!-- Written by function_docs.py; changes here are overwritten. -->

Ein Typ aus Rotations.Healer.Astrologian.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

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
| ModifyExaltationPvE(ref ActionSetting) | Settings of the action ExaltationPvE: sets TargetStatusProvide, StatusFromSelf, IsFriendly. | abgeleitet |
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
