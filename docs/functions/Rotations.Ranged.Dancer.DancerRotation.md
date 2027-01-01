# Rotations.Ranged.Dancer.DancerRotation

<!-- Written by function_docs.py; changes here are overwritten. -->

Ein Typ aus Rotations.Ranged.Dancer.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

## DancerRotation

Base class of all Dancer rotations: dance steps, Esprit and Feathers gauge, dance partner, status and ready checks, and the settings of every PvE and PvP action of the job. (beschrieben)

[DancerRotation.PvP.cs](../../RotationSolver/Rotations/Ranged/Dancer/DancerRotation.PvP.cs) · [DancerRotation.Universal.cs](../../RotationSolver/Rotations/Ranged/Dancer/DancerRotation.Universal.cs) · [DancerRotation.cs](../../RotationSolver/Rotations/Ranged/Dancer/DancerRotation.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AnotherTechnicalFinishOutlastsTheDance | Concept 03, "Ein Gruppen-Schadensbuff wartet, bis der laufende ganz abgelaufen ist" (A1581): the buff of this dance comes with its finish. | 1× bestätigt |
| CompletedSteps | = JobGauge.CompletedSteps | abgeleitet |
| CurrentDancePartner | Returns the party member who carries the player's own Dance Partner status; null without Closed Position or when nobody in the party has it. | **verlässlich** |
| DanceFinishGCD(out IAction?, bool) | Offers the finish of Standard or Technical Step once all its steps are done, else returns false. If the finish itself cannot be used, it returns the step action with finishNow or in the last second of the step status. | beschrieben |
| DanceMayBegin | = Service.CountDownTime \> 0 \|\| FinishMayLand | abgeleitet |
| DanceOfTheDawnPvEReady | = Service.GetAdjustedActionId(ActionID.SaberDancePvE) == ActionID.DanceOfTheDawnPvE | abgeleitet |
| DancePartnerNeedsChange(string) | Whether the current dance partnership should be ended so Closed Position can pick again (concept 01, DNC, "Tanzpartner neu wählen"): the partner is dead or gone; or Closed Position is ready, the partner loses nothing by it … | beschrieben |
| DancePartnerRank(IBattleChara, string) | A member's place in the dance partner priority: the index of the first job of theirs in the list. The partner named in the settings stands before all of them (concept 01, DNC, "Tanzpartner neu wählen", A1695). | beschrieben |
| DisplayBaseStatus() | Draws the Dancer's debug lines: gauge, ready finishers and every proc and dance status. | beschrieben |
| Esprit | = JobGauge.Esprit | abgeleitet |
| ExecuteStepGCD(out IAction?) | Do the dancing steps. | 1× bestätigt |
| Feathers | = JobGauge.Feathers | abgeleitet |
| FinishHitsOrRunsOut(StatusID) | Tillana and Finishing Move hold nobody in the dance: they wait for an enemy in their reach, and go without one only with the last GCD their status leaves, for the Esprit and the buff they still give. | 1× bestätigt |
| FinishingMovePvEReady | = Service.GetAdjustedActionId(ActionID.StandardStepPvE) == ActionID.FinishingMovePvE | abgeleitet |
| FinishMayLand | Concept 03, "Flächen, die Gegner treffen, und Gegner, die noch nicht kämpfen", Tanzabschlüsse (A1428). | 1× bestätigt |
| HasClosedPosition | Has Closed Position status. | 1× bestätigt |
| HasDevilment | Has Devilment status. | 1× bestätigt |
| HasFlourishingFlow | Has Flourishing Flow status. | 1× bestätigt |
| HasFlourishingStarfall | Has Flourishing Starfall status. | 1× bestätigt |
| HasFlourishingSymmetry | Has Flourishing Symmetry status. | 1× bestätigt |
| HasFourfoldFanDance | Has Fourfold Fan Dance status. | 1× bestätigt |
| HasHoningDance | True while the player has Honing Dance. | beschrieben |
| HasLastDance | Able to execute Last Dance. | 1× bestätigt |
| HasSilkenFlow | Has Silken Flow status. | 1× bestätigt |
| HasSilkenSymmetry | Has Silken Symmetry status. | **verlässlich** |
| HasStandardFinish | Has Standard Finish status. | 1× bestätigt |
| HasStandardStep | Has Standard Step status. | 1× bestätigt |
| HasTechnicalFinish | Has Technical Finish status. | 1× bestätigt |
| HasTechnicalStep | Has Technical Step status. | 1× bestätigt |
| HasThreefoldFanDance | Has Threefold Fan Dance status. | 1× bestätigt |
| ImprovisedFinishPvEReady | = Service.GetAdjustedActionId(ActionID.ImprovisationPvE) == ActionID.ImprovisedFinishPvE | abgeleitet |
| IsAvailablePartner(IBattleChara, float) | Returns whether a member can be the dance partner now: not the player, alive, without Weakness, Brink of Death or Damage Down, targetable and within the given range. Another dancer and another dancer's partner count too. | beschrieben |
| IsBursting() | Returns true while the player has Standard Finish, a buff that is up for most of a fight; neither Technical Finish nor Devilment is asked. Read by the phantom actions as the burst window. | beschrieben |
| IsDancing | = JobGauge.IsDancing | abgeleitet |
| IsHamperedPartner(IBattleChara) | The statuses that make a member a poor partner - the same set the partner choice skips (ActionTargetInfo.FindDancePartner): Weakness and Brink of Death after a raise, and Damage Down. | 1× bestätigt |
| MedicineType | = MedicineType.Dexterity | abgeleitet |
| ModifyBladeshowerPvE(ref ActionSetting) | Settings of the action BladeshowerPvE: sets StatusProvide, CreateConfig. | abgeleitet |
| ModifyBloodshowerPvE(ref ActionSetting) | Settings of the action BloodshowerPvE: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifyCascadePvE(ref ActionSetting) | Settings of the action CascadePvE: sets StatusProvide. | abgeleitet |
| ModifyCascadePvP(ref ActionSetting) | Settings of the action CascadePvP: changes nothing. | abgeleitet |
| ModifyClosedPositionPvE(ref ActionSetting) | Settings of the action ClosedPositionPvE: sets IsFriendly, TargetType. | abgeleitet |
| ModifyClosedPositionPvP(ref ActionSetting) | Settings of the action ClosedPositionPvP: sets IsFriendly, StatusProvide, TargetStatusProvide, TargetType. | abgeleitet |
| ModifyContradancePvP(ref ActionSetting) | Settings of the action ContradancePvP: sets CreateConfig. | abgeleitet |
| ModifyCuringWaltzPvE(ref ActionSetting) | Settings of the action CuringWaltzPvE: sets CreateConfig, IsFriendly. | abgeleitet |
| ModifyCuringWaltzPvP(ref ActionSetting) | Settings of the action CuringWaltzPvP: sets IsFriendly, CreateConfig. | abgeleitet |
| ModifyDanceOfTheDawnPvE(ref ActionSetting) | Settings of the action DanceOfTheDawnPvE: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifyDanceOfTheDawnPvP(ref ActionSetting) | Settings of the action DanceOfTheDawnPvP: sets ActionCheck, CreateConfig, MPOverride, StatusNeed. | abgeleitet |
| ModifyDevilmentPvE(ref ActionSetting) | Settings of the action DevilmentPvE: sets CreateConfig, IsFriendly. | abgeleitet |
| ModifyDoubleStandardFinishPvE(ref ActionSetting) | Settings of the action DoubleStandardFinishPvE: sets StatusProvide, ActionCheck, CreateConfig. | abgeleitet |
| ModifyDoubleTechnicalFinishPvE(ref ActionSetting) | Settings of the action DoubleTechnicalFinishPvE: sets StatusProvide, StatusFromSelf, ActionCheck, CreateConfig. | abgeleitet |
| ModifyEmboitePvE(ref ActionSetting) | Settings of the action EmboitePvE: sets ActionCheck, IsFriendly, CreateConfig. | abgeleitet |
| ModifyEnAvantPvE(ref ActionSetting) | Settings of the action EnAvantPvE: sets TargetType, IsFriendly, SpecialType, BackstepDistance. | abgeleitet |
| ModifyEnAvantPvP(ref ActionSetting) | Settings of the action EnAvantPvP: sets TargetType, SpecialType, BackstepDistance, IsFriendly, StatusProvide, CreateConfig. | abgeleitet |
| ModifyEndingPvE(ref ActionSetting) | Settings of the action EndingPvE: sets IsFriendly. | abgeleitet |
| ModifyEntrechatPvE(ref ActionSetting) | Settings of the action EntrechatPvE: sets ActionCheck, IsFriendly, CreateConfig. | abgeleitet |
| ModifyFanDanceIiiPvE(ref ActionSetting) | Settings of the action FanDanceIiiPvE: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifyFanDanceIiPvE(ref ActionSetting) | Settings of the action FanDanceIiPvE: sets ActionCheck, StatusProvide, CreateConfig. | abgeleitet |
| ModifyFanDanceIvPvE(ref ActionSetting) | Settings of the action FanDanceIvPvE: sets ActionCheck, MPOverride, CreateConfig. | abgeleitet |
| ModifyFanDancePvE(ref ActionSetting) | Settings of the action FanDancePvE: sets ActionCheck, StatusProvide. | abgeleitet |
| ModifyFanDancePvP(ref ActionSetting) | Settings of the action FanDancePvP: sets CreateConfig, StatusProvide. | abgeleitet |
| ModifyFinishingMovePvE(ref ActionSetting) | Settings of the action FinishingMovePvE: sets ActionCheck, StatusProvide, MPOverride, CreateConfig. | abgeleitet |
| ModifyFlourishPvE(ref ActionSetting) | Settings of the action FlourishPvE: sets StatusProvide, ActionCheck, IsFriendly. | abgeleitet |
| ModifyFountainfallPvE(ref ActionSetting) | Settings of the action FountainfallPvE: sets ActionCheck. | abgeleitet |
| ModifyFountainfallPvP(ref ActionSetting) | Settings of the action FountainfallPvP: sets CreateConfig, MPOverride, StatusNeed, StatusProvide. | abgeleitet |
| ModifyFountainPvE(ref ActionSetting) | Settings of the action FountainPvE: sets ComboIds, StatusProvide. | abgeleitet |
| ModifyFountainPvP(ref ActionSetting) | Settings of the action FountainPvP: sets ComboIds. | abgeleitet |
| ModifyHoningDancePvP(ref ActionSetting) | Settings of the action HoningDancePvP: sets CreateConfig, StatusProvide. | abgeleitet |
| ModifyHoningOvationPvP(ref ActionSetting) | Settings of the action HoningOvationPvP: sets CreateConfig, StatusProvide. | abgeleitet |
| ModifyImprovisationPvE(ref ActionSetting) | Settings of the action ImprovisationPvE: sets StatusProvide, CreateConfig. | abgeleitet |
| ModifyImprovisedFinishPvE(ref ActionSetting) | Settings of the action ImprovisedFinishPvE: sets CreateConfig. | abgeleitet |
| ModifyJetePvE(ref ActionSetting) | Settings of the action JetePvE: sets ActionCheck, IsFriendly, CreateConfig. | abgeleitet |
| ModifyLastDancePvE(ref ActionSetting) | Settings of the action LastDancePvE: sets ActionCheck, MPOverride, CreateConfig. | abgeleitet |
| ModifyPirouettePvE(ref ActionSetting) | Settings of the action PirouettePvE: sets ActionCheck, IsFriendly, CreateConfig. | abgeleitet |
| ModifyQuadrupleTechnicalFinishPvE(ref ActionSetting) | Settings of the action QuadrupleTechnicalFinishPvE: sets StatusProvide, StatusFromSelf, ActionCheck, CreateConfig. | abgeleitet |
| ModifyReverseCascadePvE(ref ActionSetting) | Settings of the action ReverseCascadePvE: sets ActionCheck. | abgeleitet |
| ModifyReverseCascadePvP(ref ActionSetting) | Settings of the action ReverseCascadePvP: sets MPOverride, CreateConfig, StatusNeed, StatusProvide. | abgeleitet |
| ModifyRisingWindmillPvE(ref ActionSetting) | Settings of the action RisingWindmillPvE: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifySaberDancePvE(ref ActionSetting) | Settings of the action SaberDancePvE: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifySaberDancePvP(ref ActionSetting) | Settings of the action SaberDancePvP: sets CreateConfig, MPOverride, StatusNeed, StatusProvide. | abgeleitet |
| ModifyShieldSambaPvE(ref ActionSetting) | Settings of the action ShieldSambaPvE: sets StatusProvide, StatusFromSelf, CreateConfig. | abgeleitet |
| ModifySingleTechnicalFinishPvE(ref ActionSetting) | Settings of the action SingleTechnicalFinishPvE: sets StatusProvide, StatusFromSelf, TargetType, ActionCheck, CreateConfig. | abgeleitet |
| ModifyStandardStepPvE(ref ActionSetting) | Settings of the action StandardStepPvE: sets ActionCheck. | abgeleitet |
| ModifyStarfallDancePvE(ref ActionSetting) | Settings of the action StarfallDancePvE: sets ActionCheck, MPOverride, CreateConfig. | abgeleitet |
| ModifyStarfallDancePvP(ref ActionSetting) | Settings of the action StarfallDancePvP: sets CreateConfig, StatusProvide. | abgeleitet |
| ModifyTechnicalFinishPvE(ref ActionSetting) | Settings of the action TechnicalFinishPvE: sets StatusProvide, StatusFromSelf, TargetType, ActionCheck, CreateConfig. | abgeleitet |
| ModifyTechnicalStepPvE(ref ActionSetting) | Settings of the action TechnicalStepPvE: sets ActionCheck, UnlockedByQuestID. | abgeleitet |
| ModifyTillanaPvE(ref ActionSetting) | Settings of the action TillanaPvE: sets ActionCheck, MPOverride, CreateConfig. | abgeleitet |
| ModifyTripleTechnicalFinishPvE(ref ActionSetting) | Settings of the action TripleTechnicalFinishPvE: sets StatusProvide, StatusFromSelf, ActionCheck, CreateConfig. | abgeleitet |
| ModifyWindmillPvE(ref ActionSetting) | Settings of the action WindmillPvE: sets StatusProvide, CreateConfig. | abgeleitet |
| NamedDancePartner(string) | The member named in the rotation's settings while he can be the partner now, else null: the priority list then chooses. | beschrieben |
| OwnDancePartner() | The partner is looked up among everyone targetable, not only the party list: a Duty Support partner is not in PartyMembers unless NPCs are counted as party members, and reading it from there took a living partner for a lost one - Ending … | 1× bestätigt |
| PartnerKeepsBuffs(IBattleChara) | Whether a change now would only take from partner: Ending removes this dancer's Standard Finish and Devilment from them at once (measured, 21 of 21), and a new partner gets neither damage nor Esprit before the next Standard Finish or … | 1× bestätigt |
| StandardFinishPvEReady | = Service.GetAdjustedActionId(ActionID.StandardStepPvE) == ActionID.StandardFinishPvE | abgeleitet |
| TechnicalDanceMayBegin | = DanceMayBegin && !AnotherTechnicalFinishOutlastsTheDance | abgeleitet |
| TechnicalFinishPvEReady | = Service.GetAdjustedActionId(ActionID.TechnicalStepPvE) == ActionID.TechnicalFinishPvE | abgeleitet |
| TillanaPvEReady | = Service.GetAdjustedActionId(ActionID.TechnicalStepPvE) == ActionID.TillanaPvE | abgeleitet |
| TillanaRunsOver | Whether the 50 Esprit of Tillana would run over a gauge Saber Dance spends; with Saber Dance switched off Tillana goes at any Esprit (concept 14, "Alle Jobs: warten auf eine Aktion, die RSR nicht drückt", A1858). | beschrieben |
