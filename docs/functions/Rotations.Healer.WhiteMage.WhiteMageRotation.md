# Rotations.Healer.WhiteMage.WhiteMageRotation

<!-- Written by function_docs.py; changes here are overwritten. -->

Ein Typ aus Rotations.Healer.WhiteMage.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

## WhiteMageRotation

Base of the White Mage rotations: exposes lilies, Blood Lily and Sacred Sight stacks, the lily timer and own statuses, names Raise as the resurrection, and sets the use conditions of the White Mage actions. (beschrieben)

[WhiteMageRotation.HitResponse.cs](../../RotationSolver/Rotations/Healer/WhiteMage/WhiteMageRotation.HitResponse.cs) · [WhiteMageRotation.cs](../../RotationSolver/Rotations/Healer/WhiteMage/WhiteMageRotation.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| BloodLily | Represents the number of Blood Lily stacks. | 1× bestätigt |
| DisplayBaseStatus() | Draws the Sacred Sight stacks, the seconds to the next lily, and the lily and Blood Lily counts as ImGui text. | beschrieben |
| GroupHealOverTimeAnswers(int, float) | Medica II, later Medica III (concept 07, "Wann der Gruppen-HoT des Jobs die Reinigung ersetzt", A1371). | 1× bestätigt |
| HasPresenceOfMind | Player has Presence Of Mind. | 1× bestätigt |
| HasThinAir | Player has Thin Air. | 1× bestätigt |
| HotAgainstDotByJob(out IAction?) | Regen against an enemy's damage over time on one member; Medica III, below its level Medica II, on more than one (concept 08, "Schaden über Zeit: HoT gegen DoT", A432). | 1× bestätigt |
| IsBursting() | True while Presence of Mind is active or still more than 15 s from ready; false when it is about to be ready or is ready and unused. | beschrieben |
| Lily | Represents the number of Lily stacks. | 1× bestätigt |
| LilyAfter(float) | Determines if the next lily comes within the specified time. True if the next lily comes within the specified time; otherwise, false. | beschrieben |
| LilyAfterGCD(uint, float) | Determines if the next lily comes within a specified number of GCDs and an optional offset. True if the next lily comes within the specified number of GCDs and offset; otherwise, false. | beschrieben |
| LilyTime | Gets the Lily timer value adjusted by the default GCD remain. Returns the time remaining until the next lily is generated. | 1× bestätigt |
| LilyTimeRaw | Gets the raw Lily timer value in seconds remaining until the next lily. Lily timer counts up from 0 to 20000ms, so we subtract from 20 to get remaining time. | 1× bestätigt |
| LiturgyMaxStacks | How many stacks the bell starts with, from the game's status sheet; zero when the sheet does not say. | 1× bestätigt |
| LiturgyTriggersLeft | Returns the triggers a Liturgy of the Bell laid now would still collect from a learned series on the player and another member: one running, less the hits landed, or one an enemy cast announces within the next GCD, in full. | beschrieben |
| MedicineType | = MedicineType.Mind | abgeleitet |
| ModifyAeroIiPvE(ref ActionSetting) | Settings of the action AeroIiPvE: sets TargetStatusProvide, Dot, CreateConfig. | abgeleitet |
| ModifyAeroPvE(ref ActionSetting) | Settings of the action AeroPvE: sets TargetStatusProvide, Dot, CreateConfig. | abgeleitet |
| ModifyAetherialShiftPvE(ref ActionSetting) | Settings of the action AetherialShiftPvE: sets TargetType, IsFriendly, SpecialType, BackstepDistance. | abgeleitet |
| ModifyAfflatusMiseryPvE(ref ActionSetting) | Settings of the action AfflatusMiseryPvE: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifyAfflatusMiseryPvP(ref ActionSetting) | Settings of the action AfflatusMiseryPvP: sets CreateConfig. | abgeleitet |
| ModifyAfflatusRapturePvE(ref ActionSetting) | Settings of the action AfflatusRapturePvE: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifyAfflatusSolacePvE(ref ActionSetting) | Settings of the action AfflatusSolacePvE: sets ActionCheck. | abgeleitet |
| ModifyAquaveilPvE(ref ActionSetting) | Settings of the action AquaveilPvE: sets TargetStatusProvide, StatusFromSelf. | abgeleitet |
| ModifyAquaveilPvP(ref ActionSetting) | Settings of the action AquaveilPvP: sets TargetStatusNeed, IsFriendly, TargetType. | abgeleitet |
| ModifyAssizePvE(ref ActionSetting) | Settings of the action AssizePvE: sets UnlockedByQuestID, CreateConfig. | abgeleitet |
| ModifyAsylumPvE(ref ActionSetting) | Settings of the action AsylumPvE: sets UnlockedByQuestID, IsFriendly, CreateConfig. | abgeleitet |
| ModifyBenedictionPvE(ref ActionSetting) | Settings of the action BenedictionPvE: sets UnlockedByQuestID. | abgeleitet |
| ModifyCureIiiPvE(ref ActionSetting) | Settings of the action CureIiiPvE: sets CreateConfig, UnlockedByQuestID. | abgeleitet |
| ModifyCureIiiPvP(ref ActionSetting) | Settings of the action CureIiiPvP: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifyCureIiPvE(ref ActionSetting) | Settings of the action CureIiPvE: sets UnlockedByQuestID, GCDSingleHeal. | abgeleitet |
| ModifyCureIiPvP(ref ActionSetting) | Settings of the action CureIiPvP: changes nothing. | abgeleitet |
| ModifyCurePvE(ref ActionSetting) | Settings of the action CurePvE: sets GCDSingleHeal. | abgeleitet |
| ModifyDiaPvE(ref ActionSetting) | Settings of the action DiaPvE: sets TargetStatusProvide, Dot, CreateConfig. | abgeleitet |
| ModifyDivineBenisonPvE(ref ActionSetting) | Settings of the action DivineBenisonPvE: sets TargetStatusProvide, StatusFromSelf. | abgeleitet |
| ModifyDivineCaressPvE(ref ActionSetting) | Settings of the action DivineCaressPvE: sets StatusNeed, CreateConfig. | abgeleitet |
| ModifyGlareIiiPvE(ref ActionSetting) | Settings of the action GlareIiiPvE: changes nothing. | abgeleitet |
| ModifyGlareIiiPvP(ref ActionSetting) | Settings of the action GlareIiiPvP: changes nothing. | abgeleitet |
| ModifyGlareIvPvE(ref ActionSetting) | Settings of the action GlareIvPvE: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifyGlareIvPvP(ref ActionSetting) | Settings of the action GlareIvPvP: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifyGlarePvE(ref ActionSetting) | Settings of the action GlarePvE: changes nothing. | abgeleitet |
| ModifyHolyIiiPvE(ref ActionSetting) | Settings of the action HolyIiiPvE: sets IsFriendly, CreateConfig. | abgeleitet |
| ModifyHolyPvE(ref ActionSetting) | Settings of the action HolyPvE: sets IsFriendly, UnlockedByQuestID, CreateConfig. | abgeleitet |
| ModifyLiturgyOfTheBellPvE(ref ActionSetting) | Settings of the action LiturgyOfTheBellPvE: sets StatusProvide, CreateConfig. | abgeleitet |
| ModifyLiturgyOfTheBellPvE\_28509(ref ActionSetting) | The second press: the button the game shows while the bell stands. | 1× bestätigt |
| ModifyMedicaIiiPvE(ref ActionSetting) | Settings of the action MedicaIiiPvE: sets StatusProvide, CreateConfig. | abgeleitet |
| ModifyMedicaIiPvE(ref ActionSetting) | Settings of the action MedicaIiPvE: sets StatusProvide, CreateConfig. | abgeleitet |
| ModifyMedicaPvE(ref ActionSetting) | Settings of the action MedicaPvE: sets CreateConfig. | abgeleitet |
| ModifyMiracleOfNaturePvP(ref ActionSetting) | Settings of the action MiracleOfNaturePvP: changes nothing. | abgeleitet |
| ModifyPlenaryIndulgencePvE(ref ActionSetting) | Settings of the action PlenaryIndulgencePvE: sets UnlockedByQuestID, StatusProvide, CreateConfig. | abgeleitet |
| ModifyPresenceOfMindPvE(ref ActionSetting) | Settings of the action PresenceOfMindPvE: sets ActionCheck, CreateConfig, UnlockedByQuestID, StatusProvide, IsFriendly. | abgeleitet |
| ModifyRaisePvE(ref ActionSetting) | Settings of the action RaisePvE: sets ActionCheck. | abgeleitet |
| ModifyRegenPvE(ref ActionSetting) | Settings of the action RegenPvE: sets TargetStatusProvide, UnlockedByQuestID, TargetType. | abgeleitet |
| ModifySeraphStrikePvP(ref ActionSetting) | Settings of the action SeraphStrikePvP: sets SpecialType, CreateConfig, CanTarget. | abgeleitet |
| ModifyStoneIiiPvE(ref ActionSetting) | Settings of the action StoneIiiPvE: sets UnlockedByQuestID. | abgeleitet |
| ModifyStoneIiPvE(ref ActionSetting) | Settings of the action StoneIiPvE: changes nothing. | abgeleitet |
| ModifyStoneIvPvE(ref ActionSetting) | Settings of the action StoneIvPvE: changes nothing. | abgeleitet |
| ModifyStonePvE(ref ActionSetting) | Settings of the action StonePvE: changes nothing. | abgeleitet |
| ModifyTemperancePvE(ref ActionSetting) | Settings of the action TemperancePvE: sets StatusProvide, IsFriendly. | abgeleitet |
| ModifyTetragrammatonPvE(ref ActionSetting) | Settings of the action TetragrammatonPvE: sets UnlockedByQuestID. | abgeleitet |
| ModifyThinAirPvE(ref ActionSetting) | Settings of the action ThinAirPvE: sets UnlockedByQuestID, StatusProvide, IsFriendly. | abgeleitet |
| Raise | = RaisePvE | abgeleitet |
| SacredSightStacks | Gets the remaining number of Sacred Sight stacks. | 1× bestätigt |
| SingleTargetFiller() | Returns the potency of the best single-target filler at the player's current level (Stone up to Glare III), for DoT break-even checks. | beschrieben |
| StopEnemyCastByJob(IBattleChara, float, float, out IAction?) | Holy or Holy III stops an enemy's cast by stunning it - and every other enemy in its radius that can still be stunned. | beschrieben |
| ThinAirState() | True while the player has Thin Air or used it as the last action, so the time until the status appears is covered. | beschrieben |
