# Rotations.Ranged.Dancer.ChurinDNC

<!-- Written by function_docs.py; changes here are overwritten. -->

Ein Typ aus Rotations.Ranged.Dancer.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

## ChurinDNC

Rotation "Churin DNC", a DancerRotation. (abgeleitet)

[ChurinDNC.cs](../../RotationSolver/Rotations/Ranged/Dancer/ChurinDNC.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AboutToDance | = CanUseTechStep \|\| CanUseActiveStandard | abgeleitet |
| ActiveStandard | = CanFinishingMove ? FinishingMovePvE : StandardStepPvE | abgeleitet |
| ActiveStandardNextGCD | = ActiveStandard.Cooldown.RecastTimeRemain \< WeaponTotal && IsTimingOk(ActiveStandardRecastRemain, ActiveStandard) | abgeleitet |
| ActiveStandardRecastRemain | = ActiveStandard.Cooldown.RecastTimeRemain | abgeleitet |
| ActiveStandardWillHaveCharge | = ActiveStandard.Cooldown.WillHaveOneCharge(SecondsToCompleteTech + WeaponTotal) | abgeleitet |
| AreDanceTargetsInRange | True while a hostile target stands within 15 yalms, the reach of the dance finishers; always false out of combat unless the player is dancing. | beschrieben |
| AttackAbility(IAction, out IAction?) | As CustomRotation.AttackAbility: The ability that attacks an enemy. Asks in this order, each under conditions of its own: base.AttackAbility(), TryUseFlourish(), TryUseFeatherProcs(), TryUseFeathers(). | Auszug |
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
| EmergencyAbility(IAction, out IAction?) | As CustomRotation.EmergencyAbility: Determines if an emergency ability can be used. | Auszug |
| EspritThreshold | Returns the Esprit needed before Saber Dance: 50 in the burst or under a potion, more while Standard Step, Last Dance or an expiring Starfall comes first; outside it 70, or 100 when Standard Step is about to return. | beschrieben |
| FirstPotionTiming | First custom potion time in seconds of combat; 0 means the opener potion. Setting it rebuilds the timing list of the shared potion manager, which only the Custom strategy reads. | beschrieben |
| GeneralGCD(out IAction?) | As CustomRotation.GeneralGCD: Attempts to use the General GCD action. Asks in this order, each under conditions of its own: TryFinishDance(), TryUseStep(), TryUseBurstGCD(), TryUseFillerGCD(), base.GeneralGCD(). | Auszug |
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
| SwapDancePartner(out IAction?) | Meant to release a dead or weakened dance partner with Ending so another can be taken. It asks for a replacement through Closed Position, whose target choice names nobody while a partner exists, so it always gives false. | beschrieben |
| TechnicalRecastRemain | = TechnicalStepPvE.Cooldown.RecastTimeRemain | abgeleitet |
| ThirdPotionTiming | Third custom potion time in seconds of combat; 0 is treated as an opener potion. Setting it rebuilds the timing list of the shared potion manager, which only the Custom strategy reads. | beschrieben |
| TryFinishDance(out IAction?, bool) | Picks the next action of the dance under way: its remaining steps, then a potion if one is due, then the full finish when the hold strategy allows it or the step status is about to end. False without the matching step status. | beschrieben |
| TryUseBasicGCD(out IAction?) | Picks procs before combo and each area version before its single-target one: Bloodshower, Fountainfall, Rising Windmill, Reverse Cascade, then Bladeshower, Fountain, Windmill, Cascade. While a dance is due it asks for the step instead. | beschrieben |
| TryUseBurstGCD(out IAction?) | Determines the optimal Global Cooldown (GCD) action to use during a burst phase, prioritizing dance finishers and procs based on the player's current status, available resources, and configuration settings. | 1× bestätigt |
| TryUseClosedPosition(out IAction?) | Partners a member through Closed Position when the player has no partner and is not dancing. Only the member the target choice names is considered: if they are weakened or, with the DPS restriction on, no DPS, nobody is partnered. | beschrieben |
| TryUseDanceOfTheDawn(out IAction?) | Presses Dance of the Dawn when it is ready and Esprit is both 50 or more and at the threshold of the moment, as Saber Dance would be. | beschrieben |
| TryUseDevilment(out IAction?) | Picks Devilment right after Technical Finish, or after Standard Finish below Technical Step's level. While Devilment is ready but neither finish is up it returns true with a null action, so EmergencyAbility ends without an ability. | beschrieben |
| TryUseFeatherGCD(out IAction?) | With all four feathers held it keeps the next GCD from granting another: Saber Dance from 50 Esprit on when only Silken procs wait, below the usual threshold too, otherwise Fountain or Cascade. | beschrieben |
| TryUseFeatherProcs(out IAction?) | Presses the fan dance procs whenever a weave fits before the next GCD, Fan Dance III before Fan Dance IV; burst is not asked. | beschrieben |
| TryUseFeathers(out IAction?) | Spends a feather, area version first, in burst, when all four are held and a proc or Flourish could add one, or under a potion with Technical Step more than 30 s away. The overcap case waits while Technical Step can go now. | beschrieben |
| TryUseFillerGCD(out IAction?) | Orders the GCDs outside a dance: spending ahead of Technical Step, Saber Dance, Tillana, the GCD that avoids a fifth feather, Last Dance, then combo and procs. Gives nothing while a dance runs or is due. | beschrieben |
| TryUseFlourish(out IAction?) | Presses Flourish in burst, whenever ready if Technical Step is not used (burst off, disabled or not learned), else only while Technical Step stays on cooldown for more than 35 s. | beschrieben |
| TryUseLastDance(out IAction?) | Presses Last Dance when ShouldUseLastDance opens it: held for a Technical Step within 15 s, behind a due Saber Dance, and in burst behind Starfall Dance and Tillana unless Standard Step comes back soon. | beschrieben |
| TryUseProcs(out IAction?) | Empties procs and Esprit in the last five GCDs before Technical Step, outside burst. | beschrieben |
| TryUseSaberDance(out IAction?) | Presses Saber Dance at 50 Esprit or more once Esprit also reaches the threshold of the moment, 50 to 100 by burst, potion and the next Standard Step. Closed while a dance runs or is due. | beschrieben |
| TryUseStarfallDance(out IAction?) | Presses Starfall Dance unless Saber Dance is due, a dance is running or about to start, or Last Dance has to go first because Standard Step or Finishing Move comes back within about 7 s and a GCD. | beschrieben |
| TryUseStep(out IAction?) | Determines whether to use a dance step (Technical or Standard) based on the current combat situation, player status, and configuration settings. | 1× bestätigt |
| TryUseTillana(out IAction?) | Presses Tillana only where its Esprit does not overflow: held at 40 Esprit or more, from 30 on when Standard Step or Finishing Move comes back within about 7 s and a GCD, and while Saber Dance is due. | beschrieben |
| UpdateCustomTimings() | ChurinPotions.CustomTimings = new Potions.CustomTimingsData { Timings = \[FirstPotionTiming, SecondPotionTiming, ThirdPotionTiming\] }; | abgeleitet |
| UseActiveStandard | = ActiveStandard | abgeleitet |
| ValueRow\`1(string, T) | Draws a label with its value, or N/A when the value is null. | beschrieben |
| WeaponLock | Returns the length of a GCD less the calculated animation lock; not the time remaining on the running one. | beschrieben |
