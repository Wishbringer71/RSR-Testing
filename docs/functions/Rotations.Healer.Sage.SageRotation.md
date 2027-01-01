# Rotations.Healer.Sage.SageRotation

<!-- Written by function_docs.py; changes here are overwritten. -->

Ein Typ aus Rotations.Healer.Sage.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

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
| IsKardionWanted | Whether this member is the one KardionMovesPvP found. | beschrieben |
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
| ModifyHaimaPvE(ref ActionSetting) | Settings of the action HaimaPvE: sets TargetStatusProvide, StatusFromSelf, IsFriendly. | abgeleitet |
| ModifyHolosPvE(ref ActionSetting) | Settings of the action HolosPvE: sets IsFriendly, TargetType, CreateConfig. | abgeleitet |
| ModifyIcarusPvE(ref ActionSetting) | Settings of the action IcarusPvE: sets SpecialType. | abgeleitet |
| ModifyIcarusPvP(ref ActionSetting) | Settings of the action IcarusPvP: sets SpecialType. | abgeleitet |
| ModifyIxocholePvE(ref ActionSetting) | Settings of the action IxocholePvE: sets ActionCheck, IsFriendly, TargetType, CreateConfig. | abgeleitet |
| ModifyKardiaPvE(ref ActionSetting) | Settings of the action KardiaPvE: sets TargetType, TargetStatusProvide, ActionCheck, CreateConfig, IsFriendly. | abgeleitet |
| ModifyKardiaPvP(ref ActionSetting) | Settings of the action KardiaPvP: sets StatusProvide, TargetStatusProvide, TargetType. | abgeleitet |
| ModifyKeracholePvE(ref ActionSetting) | Settings of the action KeracholePvE: sets ActionCheck, StatusProvide, IsFriendly, TargetType, CreateConfig. | abgeleitet |
| ModifyKrasisPvE(ref ActionSetting) | Settings of the action KrasisPvE: sets TargetStatusProvide, StatusFromSelf, IsFriendly, HealsWithNextGcd, TargetType. | abgeleitet |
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
| MoveForwardAbility(IAction, out IAction?) | = IcarusPvE.CanUse(out act) \|\| base.MoveForwardAbility(nextGCD, out act) | abgeleitet |
| Raise | = EgeiroPvE | abgeleitet |
| SingleTargetFiller() | Returns the potency of the best single-target filler at the player's current level (Dosis up to Dosis III), for DoT break-even checks. | beschrieben |
