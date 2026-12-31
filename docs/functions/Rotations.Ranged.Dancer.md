# Rotations.Ranged.Dancer

<!-- Written by function_docs.py; changes here are overwritten. -->

Basisklasse des Jobs Dancer mit seinen Aktionen und die Rotationen für ihn.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

## ChurinDNC

Rotation "Churin DNC". (abgeleitet)

[ChurinDNC.cs](../../RotationSolver/Rotations/Ranged/Dancer/ChurinDNC.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AboutToDance | = CanUseTechStep \|\| CanUseActiveStandard | abgeleitet |
| ActiveStandard | = CanFinishingMove ? FinishingMovePvE : StandardStepPvE | abgeleitet |
| ActiveStandardNextGCD | = ActiveStandard.Cooldown.RecastTimeRemain \< WeaponTotal && IsTimingOk(ActiveStandardRecastRemain, ActiveStandard) | abgeleitet |
| ActiveStandardRecastRemain | = ActiveStandard.Cooldown.RecastTimeRemain | abgeleitet |
| ActiveStandardWillHaveCharge | = ActiveStandard.Cooldown.WillHaveOneCharge(SecondsToCompleteTech + WeaponTotal) | abgeleitet |
| AreDanceTargetsInRange | True while a hostile target stands within 15 yalms, the reach of the dance finishers; always false out of combat unless the player is dancing. | beschrieben |
| AttackAbility(IAction, out IAction?) | Asks in this order: base.AttackAbility(), TryUseFlourish(), TryUseFeatherProcs(), TryUseFeathers(). | abgeleitet |
| BoolRow(string, bool) | ImGui.Text($"{label}: {(value ? "Yes" : "No")}"); | abgeleitet |
| CalculatedAnimationLock | Calculates the effective animation lock duration taking the maximum of the base AnimationLock and an estimated value, | 1× bestätigt |
| CanFinishingMove | Determines if the player can use Finishing Move as a finisher for their dance based on various conditions such as level requirements, combat status, cooldowns, and whether they have the necessary buffs active. | 1× bestätigt |
| CanHoldFinishOnly(HoldStrategy) | Returns whether a finish may go under the hold-finish strategy: true when no finish, Tillana or Finishing Move is concerned, otherwise only with an enemy within 15 yalms. True means use, not hold. | beschrieben |
| CanHoldStepOnly(HoldStrategy) | Returns whether a step may go under the hold-step strategy: true when no new Technical or Standard Step is concerned, otherwise only with an enemy within 15 yalms. True means use, not hold. | beschrieben |
| CanSaberDance | = Esprit \>= SaberDanceEspritCost | abgeleitet |
| CanSpendEspritNow | = Esprit \>= EspritThreshold | abgeleitet |
| CanStandardFinish | = HasStandardStep && CompletedSteps \> 1 | abgeleitet |
| CanTechnicalFinish | = HasTechnicalStep && CompletedSteps \> 3 | abgeleitet |
| CanUseActiveStandard | True when Standard Step or Finishing Move should go now, whichever applies. Not with Last Dance up, Technical Step due or, in the burst, Esprit to spend; with BossModReborn's timeline it may click off the Finishing Move proc. | beschrieben |
| CanUseStandardStepInBurst | True when Standard Step or Finishing Move may be used in the burst: the option to disable it is off, Finishing Move is not learnt yet, or its proc is up. | beschrieben |
| CanUseStepHoldCheck(HoldStrategy) | True while the step or finish may go under the given strategy: always when it does not hold what is due, else only with a target in range. False means hold. | beschrieben |
| CanUseTechStep | True when Technical Step should start now: burst on, not dancing, no Technical Finish or Tillana pending, Devilment ready in time, Standard Finish not due for a refresh, recast fitting this GCD and the hold strategy satisfied. | beschrieben |
| ColoredTextRow(string, bool) | Draws a label with Yes in green or No in red. | beschrieben |
| CountDownAction(float) | Override the method for actions to be taken during the countdown phase of combat | 1× bestätigt |
| CountDownStandardOpener(float) | Picks the countdown action of the Standard opener: Standard Step at its configured time, then the two steps, then the finish at its own time. Null while waiting. | beschrieben |
| CountDownTechOpener(float) | Picks the countdown action of the Tech opener: Standard Step and its finish first if there is time (finished only with no enemy within 15 yalms), then Technical Step, four steps and the finish at their configured times. Null while waiting. | beschrieben |
| DevilmentReady | True when Devilment will be ready by the time Technical Step is danced out, about 7 seconds. False if both are on cooldown too far apart, burst is off, or Technical Step is disabled or not learnt. | beschrieben |
| DisplayRotationStatus() | Draws collapsible status sections on dance steps, Saber Dance, burst procs, potions and dance partner. Evaluating CanUseActiveStandard here can click off the Finishing Move proc when BossModReborn's timeline is used. | beschrieben |
| EmergencyAbility(IAction, out IAction?) | Asks in this order: TryUseDevilment(), SwapDancePartner(), TryUseClosedPosition(), base.EmergencyAbility(). | abgeleitet |
| EspritThreshold | Returns the Esprit needed before Saber Dance: 50 in the burst or under a potion, more while Standard Step, Last Dance or an expiring Starfall comes first; outside it 70, or 100 when Standard Step is about to return. | beschrieben |
| FirstPotionTiming | First custom potion time in seconds of combat; 0 means the opener potion. Setting it rebuilds the timing list of the shared potion manager, which only the Custom strategy reads. | beschrieben |
| GeneralGCD(out IAction?) | Asks in this order: TryFinishDance(), TryUseStep(), TryUseBurstGCD(), TryUseFillerGCD(), base.GeneralGCD(). | abgeleitet |
| HasActiveStatus(StatusID) | Checks if the player currently has an active status from the provided StatusID, True if the player has the specified status active, and it is not about to expire; otherwise, false. | 1× bestätigt |
| HasActiveStatus(StatusID\[\]) | Checks if the player currently has any active status from the provided array of StatusIDs, and ensures that the status is not about to expire, True if the player has any of the specified statuses active, and they are not about to expire … | 1× bestätigt |
| HasAnyProc | = HasSilkenProcs \|\| HasFlourishingProcs | abgeleitet |
| HasAvailableDancePartner(bool) | Checks whether the one partner Closed Position's own targeting picks is alive and without Weakness, Brink of Death or Damage Down, and a DPS if so restricted; other members are not tried. | beschrieben |
| HasDanceOfTheDawn | = (HasActiveStatus(StatusID.DanceOfTheDawnReady) \|\| IsLastGCD(\_techFinishes)) && !IsLastGCD(ActionID.DanceOfTheDawnPvE) | abgeleitet |
| HasEnoughFeathers | = Feathers \> 3 | abgeleitet |
| HasEnoughLevelForBurst | Determines if the player has the necessary level to execute both Devilment and Technical Finish. | 1× bestätigt |
| HasFeatherProcs | = HasThreefoldFanDance \|\| HasFourfoldFanDance | abgeleitet |
| HasFinishingMove | = (HasActiveStatus(StatusID.FinishingMoveReady) \|\| IsLastAbility(ActionID.FlourishPvE)) && !IsLastGCD(ActionID.FinishingMovePvE) | abgeleitet |
| HasFlourishingProcs | = HasActiveStatus(FlourishingProcs) \|\| IsLastAbility(ActionID.FlourishPvE) | abgeleitet |
| HasSilkenProcs | = HasActiveStatus(SilkenProcs) | abgeleitet |
| HasStarfall | = (HasActiveStatus(StatusID.FlourishingStarfall) \|\| IsLastAbility(ActionID.DevilmentPvE)) && !IsLastGCD(ActionID.StarfallDancePvE) | abgeleitet |
| HasTechFromOtherDancer | = StatusHelper.PlayerHasStatus(false, StatusID.TechnicalFinish) | abgeleitet |
| HasTillana | = (HasActiveStatus(StatusID.FlourishingFinish) \|\| IsLastGCD(\_techFinishes)) && !IsLastGCD(ActionID.TillanaPvE) | abgeleitet |
| HasToRefreshStandardFinish | Determines if the player needs to refresh their Standard Finish status based on various conditions such as combat status. | 1× bestätigt |
| IsBurstMedicine | Returns false in every case: it means to tell whether the medicine now active is the right potion just used, but asks for an empty array of actions and for every medicine in the list to match. | beschrieben |
| IsBurstPhase | True while Devilment is up or was the last ability, together with Technical Finish up or just cast; below the level of Technical Step, Standard Finish takes its place. | beschrieben |
| IsDPSinParty(IBattleChara?) | True while the given character is in the party and has the DPS role; whether it is alive is not checked. | beschrieben |
| IsLowLevelBurst | Checks if the player is in a low-level burst scenario, | 1× bestätigt |
| IsMedicated | = HasActiveStatus(StatusID.Medicated) | abgeleitet |
| IsSaberDancePrimed | = CanSpendEspritNow && CanSaberDance | abgeleitet |
| IsTimingOk(float, IBaseAction) | Decide if the recast timing is acceptable to attempt a step given weapon/animation locks. | 1× bestätigt |
| IsValidDancePartner(IBattleChara?) | Checks if the specified party member is a valid dance partner, ensuring they are alive and do not have any negative statuses that would prevent them from being an effective partner. | 1× bestätigt |
| JustMedicated | = IsMedicated && IsBurstMedicine | abgeleitet |
| OpenerPotionTime | Seconds before the pull for the opener potion, kept in the shared potion manager; 0 switches the opener potion off. | beschrieben |
| PotionUsageEnabled | { get =\> ChurinPotions.Enabled; set =\> ChurinPotions.Enabled = value; } | abgeleitet |
| PotionUsagePresets | { get =\> ChurinPotions.Strategy; set =\> ChurinPotions.Strategy = value; } | abgeleitet |
| RemoveFinishingMove() | Clicks off the Finishing Move proc when BossModReborn's timeline shows a downtime too soon to use it or ending within 15 seconds, so Standard Step becomes available again. Nothing calls it. | beschrieben |
| SecondPotionTiming | Second custom potion time in seconds of combat; 0 is treated as an opener potion. Setting it rebuilds the timing list of the shared potion manager, which only the Custom strategy reads. | beschrieben |
| ShouldSwapDancePartner | = CurrentDancePartner != null && !IsValidDancePartner(CurrentDancePartner) && HasAvailableDancePartner(RestrictDPTarget) | abgeleitet |
| ShouldUseLastDance | True when Last Dance should go before other fillers: normally when Saber Dance is not due, in the burst also when Standard Step returns within 5 seconds. False when Technical Step is due within 15 seconds. | beschrieben |
| ShouldUseTechStep | = TechnicalStepPvE.IsEnabled && TechnicalStepPvE.EnoughLevel && MergedStatus.HasFlag(AutoStatus.Burst) | abgeleitet |
| Showtime | True while the player is dancing, a Technical or Standard Step can be used now, or the last GCD was a dance step. The exclusion after a finish has no effect. | beschrieben |
| StarfallEndingSoon | = HasStarfall && StatusHelper.PlayerWillStatusEnd(7f, true, StatusID.FlourishingStarfall) | abgeleitet |
| SwapDancePartner(out IAction?) | Asks in this order: EndingPvE. | abgeleitet |
| TechnicalRecastRemain | = TechnicalStepPvE.Cooldown.RecastTimeRemain | abgeleitet |
| ThirdPotionTiming | Third custom potion time in seconds of combat; 0 is treated as an opener potion. Setting it rebuilds the timing list of the shared potion manager, which only the Custom strategy reads. | beschrieben |
| TryFinishDance(out IAction?, bool) | Picks the next action of the dance under way: its remaining steps, then a potion if one is due, then the full finish when the hold strategy allows it or the step status is about to end. False without the matching step status. | beschrieben |
| TryUseBasicGCD(out IAction?) | Asks in this order: TryUseStep(), base.GeneralGCD(), BloodshowerPvE, FountainfallPvE, RisingWindmillPvE, ReverseCascadePvE, BladeshowerPvE, FountainPvE, WindmillPvE, CascadePvE, base.GeneralGCD(). | abgeleitet |
| TryUseBurstGCD(out IAction?) | Determines the optimal Global Cooldown (GCD) action to use during a burst phase, prioritizing dance finishers and procs based on the player's current status, available resources, and configuration settings. | 1× bestätigt |
| TryUseClosedPosition(out IAction?) | Asks in this order: ClosedPositionPvE. | abgeleitet |
| TryUseDanceOfTheDawn(out IAction?) | Asks in this order: DanceOfTheDawnPvE. | abgeleitet |
| TryUseDevilment(out IAction?) | Picks Devilment right after Technical Finish, or after Standard Finish below Technical Step's level. While Devilment is ready but neither finish is up it returns true with a null action, so EmergencyAbility ends without an ability. | beschrieben |
| TryUseFeatherGCD(out IAction?) | Asks in this order: SaberDancePvE, FountainPvE, CascadePvE. | abgeleitet |
| TryUseFeatherProcs(out IAction?) | Asks in this order: FanDanceIiiPvE, FanDanceIvPvE. | abgeleitet |
| TryUseFeathers(out IAction?) | Asks in this order: FanDanceIiPvE, FanDancePvE. | abgeleitet |
| TryUseFillerGCD(out IAction?) | Asks in this order: TryUseProcs(), TryUseSaberDance(), TryUseTillana(), TryUseFeatherGCD(), TryUseLastDance(), TryUseBasicGCD(). | abgeleitet |
| TryUseFlourish(out IAction?) | Asks in this order: FlourishPvE. | abgeleitet |
| TryUseLastDance(out IAction?) | Asks in this order: LastDancePvE. | abgeleitet |
| TryUseProcs(out IAction?) | Asks in this order: TryUseSaberDance(), TryUseBasicGCD(), SaberDancePvE, LastDancePvE. | abgeleitet |
| TryUseSaberDance(out IAction?) | Asks in this order: SaberDancePvE. | abgeleitet |
| TryUseStarfallDance(out IAction?) | Asks in this order: StarfallDancePvE. | abgeleitet |
| TryUseStep(out IAction?) | Determines whether to use a dance step (Technical or Standard) based on the current combat situation, player status, and configuration settings. | 1× bestätigt |
| TryUseTillana(out IAction?) | Asks in this order: TillanaPvE. | abgeleitet |
| UpdateCustomTimings() | ChurinPotions.CustomTimings = new Potions.CustomTimingsData { Timings = \[FirstPotionTiming, SecondPotionTiming, ThirdPotionTiming\] }; | abgeleitet |
| UseActiveStandard | = ActiveStandard | abgeleitet |
| ValueRow\`1(string, T) | Draws a label with its value, or N/A when the value is null. | beschrieben |
| WeaponLock | Returns the length of a GCD less the calculated animation lock; not the time remaining on the running one. | beschrieben |

## ChurinDNC.ChurinDNCPotions

DNC-specific potion manager that extends base potion logic with job-specific conditions. (1× bestätigt)

[ChurinDNC.cs](../../RotationSolver/Rotations/Ranged/Dancer/ChurinDNC.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| IsConditionMet() | As Potions.IsConditionMet: Validates current game state conditions for potion usage True if conditions are met for potion usage  | abgeleitet |
| IsOddMinuteWindow(float) | True when the time in seconds falls into an odd minute of the fight (60 to 119 s, 180 to 239 s and so on). | beschrieben |
| IsTimingValid(float) | As Potions.IsTimingValid: Checks if the given timing is valid for potion usage at the current combat time.  | abgeleitet |

## ChurinDNC.DancerOpener

Defines the available opener strategies for Dancer (1× bestätigt)

[ChurinDNC.cs](../../RotationSolver/Rotations/Ranged/Dancer/ChurinDNC.cs)

## ChurinDNC.HoldStrategy

Defines strategies for holding dance steps and finishes based on target presence and type. Each strategy determines whether to hold Step and/or Finish actions when no targets are in range, with specific conditions for Technical and Standard steps. (1× bestätigt)

[ChurinDNC.cs](../../RotationSolver/Rotations/Ranged/Dancer/ChurinDNC.cs)

## ChurinDNC.PotsDuringStepStrategy

Defines when to use potions in relation to dance steps during combat, allowing for strategic timing of potion effects either before or after executing dance steps. (1× bestätigt)

[ChurinDNC.cs](../../RotationSolver/Rotations/Ranged/Dancer/ChurinDNC.cs)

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
| DisplayBaseStatus() | Draws the Dancer's debug lines: gauge, ready finishers and every proc and dance status; the TechnicalFinishPvE line shows the action itself, not whether it is ready. | beschrieben |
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
| IsAvailablePartner(IBattleChara, float) | Returns whether a member can be the dance partner now: not the player, alive, without Weakness, Brink of Death or Damage Down, targetable, within the given range and without Dance Partner or Closed Position. | beschrieben |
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

## DNC_DefaultPvP

Rotation "Default PVP". (abgeleitet)

[DNC_Default.PVP.cs](../../RotationSolver/Rotations/Ranged/Dancer/DNC_Default.PVP.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AttackAbility(IAction, out IAction?) | Asks in this order: base.AttackAbility(), FanDancePvP, EnAvantPvP, EagleEyeShotPvP, base.AttackAbility(). | abgeleitet |
| EmergencyAbility(IAction, out IAction?) | Asks in this order: base.EmergencyAbility(), ClosedPositionPvP, BraveryPvP, DervishPvP, base.EmergencyAbility(). | abgeleitet |
| GeneralGCD(out IAction?) | Asks in this order: base.GeneralGCD(), DanceOfTheDawnPvP, StarfallDancePvP, HoningDancePvP, SaberDancePvP, FountainPvP, CascadePvP, base.GeneralGCD(). | abgeleitet |
| HealAreaAbility(IAction, out IAction?) | Asks in this order: base.HealAreaAbility(), CuringWaltzPvP, base.HealAreaAbility(). | abgeleitet |

## DNC_Reborn

Rotation "Reborn". (abgeleitet)

[DNC_Reborn.Pause.cs](../../RotationSolver/Rotations/Ranged/Dancer/DNC_Reborn.Pause.cs) · [DNC_Reborn.Universal.cs](../../RotationSolver/Rotations/Ranged/Dancer/DNC_Reborn.Universal.cs) · [DNC_Reborn.cs](../../RotationSolver/Rotations/Ranged/Dancer/DNC_Reborn.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AttackAbility(IAction, out IAction?) | Override the method for handling attack abilities | 1× bestätigt |
| AttackGCD(out IAction?, bool) | Picks the next attack GCD, burst dances and finishers before the basic combo, and returns whether one was found. | beschrieben |
| BurstMedicineWindow | Once Technical Step has nearly recast, while it stands ready - the opener's - and under Devilment, so the burst whose weave before the dance was taken still gets it (A1454). | 1× bestätigt |
| CountDownAction(float) | Override the method for actions to be taken during countdown phase of combat | 1× bestätigt |
| DanceFitsThePause | In a pause of the fight the steps cost no attack, and the finish waits for the returning enemy (concept 03, "K6 – Aufbauende Abläufe je Job", A1472). | 1× bestätigt |
| DanceSeconds | Returns how many seconds a dance waits for its finish, read from the Standard Step tooltip because both dances state the same; 0 when the tooltip states no readable duration. | beschrieben |
| DefenseAreaAbility(IAction, out IAction?) | Asks in this order: ShieldSambaPvE, base.DefenseAreaAbility(). | abgeleitet |
| DefenseSingleAbility(IAction, out IAction?) | Asks in this order: ShieldSambaPvE, base.DefenseSingleAbility(). | abgeleitet |
| DisplayRotationStatus() | Draws the results of the rotation's own decisions: burst status, Last Dance use, and whether Standard Step, Closed Position, the dance finish and Tillana would go now. | beschrieben |
| EmergencyAbility(IAction, out IAction?) | Override the method for handling emergency abilities | 1× bestätigt |
| FinishTheDance(out IAction?) | Offers the dance finish once all steps are done: with an enemy nearer than 14 yalms, or without one in the last second of the step status. Returns false before the last step and while it holds the finish. | beschrieben |
| GeneralGCD(out IAction?) | Override the method for handling general Global Cooldown (GCD) actions | 1× bestätigt |
| HandleTillana(out IAction?) | Handles the logic for using the Tillana. | 1× bestätigt |
| HealAreaAbility(IAction, out IAction?) | Asks in this order: CuringWaltzPvE, ImprovisationPvE, base.HealAreaAbility(). | abgeleitet |
| HealSingleAbility(IAction, out IAction?) | Asks in this order: SecondWindPvE, base.HealSingleAbility(). | abgeleitet |
| InBurstStatus | = StatusHelper.PlayerHasStatus(true, StatusID.Devilment) | abgeleitet |
| MoveForwardAbility(IAction, out IAction?) | Asks in this order: EnAvantPvE, base.MoveForwardAbility(). | abgeleitet |
| ReturnKnownWithinDance | = PauseEndIn is { } end && end \<= DanceSeconds | abgeleitet |
| UseClosedPosition(out IAction) | Returns whether Closed Position is to be pressed: it can be used and the player has no partner yet. The target is the member named in the partner option while he can be the partner, in combat too; otherwise the one the priority list chose. | beschrieben |
| UseStandardStep(out IAction) | Method for Standard Step Logic | 1× bestätigt |
