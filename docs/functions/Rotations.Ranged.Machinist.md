# Rotations.Ranged.Machinist

<!-- Written by function_docs.py; changes here are overwritten. -->

Basisklasse des Jobs Machinist mit seinen Aktionen und die Rotationen für ihn.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

## ChurinMCH

Rotation "Churin MCH". (abgeleitet)

[ChurinMCH.cs](../../RotationSolver/Rotations/Ranged/Machinist/ChurinMCH.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AreToolsComingOffCooldown() | True when Air Anchor or Chain Saw is ready or back within 8 seconds, Drill at one charge regains its second in that time, or Excavator can be used, so Hypercharge waits. | beschrieben |
| AttackAbility(IAction, out IAction?) | Asks in this order: TryUseReassemble(), TryUsePingPong(), TryUseBarrelStabilizer(), base.AttackAbility(). | abgeleitet |
| BurstSoon | = WildfirePvE.Cooldown.IsCoolingDown && WildfirePvE.Cooldown.WillHaveOneCharge(40) | abgeleitet |
| CanDoubleHypercharge | = HasHypercharged && Heat \>= 50 | abgeleitet |
| CountDownAction(float) | Prepares the pull: Reassemble in the last 5 seconds and Air Anchor at the pull, with a potion first if its condition holds. Resets the Queen tracking. | beschrieben |
| EmergencyAbility(IAction, out IAction?) | Asks in this order: TryUseQueen(), TryUseWildfire(), TryUseHypercharge(), base.EmergencyAbility(). | abgeleitet |
| FirstPotionTiming | First custom potion time in seconds of combat; 0 means the opener potion. Setting it rebuilds the timing list of the potion manager, which only the Custom strategy reads. | beschrieben |
| GeneralGCD(out IAction?) | Asks in this order: TryUseTools(), TryUseFullMetalField(), TryUseOverheatedGCD(), TryUseCombo(), TryUseAOEGCDs(), TryUseFillerGCD(), base.GeneralGCD(). | abgeleitet |
| InFiller | = !AreToolsComingOffCooldown() && !BurstSoon && WildfirePvE.Cooldown.IsCoolingDown && WildfirePvE.Cooldown.ElapsedAfter(30) | abgeleitet |
| InOddMinuteWindow | = !InTwoMinuteWindow && AirAnchorPvE.Cooldown.IsCoolingDown && AirAnchorPvE.Cooldown.WillHaveOneChargeGCD(1) | abgeleitet |
| InTwoMinuteWindow | True shortly before the two-minute burst: Wildfire on cooldown and back within 5 GCDs, Air Anchor on cooldown and back within 1. False when either is ready. Used as a potion condition. | beschrieben |
| IsBurstWindow() | True when Hypercharge belongs to the burst: right after Full Metal Field or Wildfire, while Wildfire runs, for the second Hypercharge after Blazing Shot, or with high heat and the free Hypercharge up after the tools. | beschrieben |
| IsHeatOvercapRisk() | = Heat \>= 95 | abgeleitet |
| IsMedicated | = StatusHelper.PlayerHasStatus(true, StatusID.Medicated) \|\| !StatusHelper.PlayerWillStatusEnd(0, true, StatusID.Medicated) | abgeleitet |
| IsOptimalHeatThreshold() | True with 50 or more heat in the first minute of the fight or in the filler phase; false when Wildfire returns within 40 seconds, so heat is saved for it. | beschrieben |
| IsWildfireTargetAllowed() | = !WildfireBoss \|\| (WildfirePvE.Target.Target?.IsBossFromIcon() ?? false) | abgeleitet |
| OnTerritoryChanged() | Resets the Queen tracking on a zone change. | beschrieben |
| OpenerPotionTime | Seconds before the pull for the opener potion, kept in the potion manager. It has no effect in a normal countdown, because the potion condition requires Air Anchor to be on cooldown. | beschrieben |
| PotionUsageEnabled | { get =\> \_churinPotions.Enabled; set =\> \_churinPotions.Enabled = value; } | abgeleitet |
| PotionUsagePresets | { get =\> \_churinPotions.Strategy; set =\> \_churinPotions.Strategy = value; } | abgeleitet |
| RecastTime | = ActionManager.GetAdjustedRecastTime(ActionType.Action, (uint)ActionID.HeatedCleanShotPvE, false) / 1000.00 | abgeleitet |
| ResetQueenTracking() | Puts the Queen battery plan back to its first step and clears the fallback limits; a robot already out does not count as a new summon. | beschrieben |
| SecondPotionTiming | Second custom potion time in seconds of combat; 0 is treated as an opener potion. Setting it rebuilds the timing list of the potion manager, which only the Custom strategy reads. | beschrieben |
| SetActToNull(out IAction?) | Sets the action to null and returns false, as the common ending of the TryUse methods. | beschrieben |
| ShouldUseHypercharge() | True when Hypercharge is wanted: no tool returns soon, and a burst window is open, the heat threshold for this phase is met or heat is about to cap. The action itself is not checked. | beschrieben |
| ThirdPotionTiming | Third custom potion time in seconds of combat; 0 is treated as an opener potion. Setting it rebuilds the timing list of the potion manager, which only the Custom strategy reads. | beschrieben |
| TryUseAirAnchor(out IAction?) | Asks in this order: AirAnchorPvE, HotShotPvE. | abgeleitet |
| TryUseAOEGCDs(out IAction?) | Asks in this order: SetActToNull(), BioblasterPvE, SpreadShotPvE. | abgeleitet |
| TryUseBarrelStabilizer(out IAction?) | Asks in this order: BarrelStabilizerPvE, SetActToNull(). | abgeleitet |
| TryUseChainSaw(out IAction?) | Asks in this order: ChainSawPvE. | abgeleitet |
| TryUseCheckmate(out IAction?) | Asks in this order: CheckmatePvE. | abgeleitet |
| TryUseCombo(out IAction?) | Asks in this order: CleanShotPvE, SlugShotPvE, SetActToNull(). | abgeleitet |
| TryUseDoubleCheck(out IAction?) | Asks in this order: DoubleCheckPvE. | abgeleitet |
| TryUseDrill(out IAction?) | Asks in this order: DrillPvE. | abgeleitet |
| TryUseExcavator(out IAction?) | Asks in this order: ExcavatorPvE. | abgeleitet |
| TryUseFillerGCD(out IAction?) | Asks in this order: SetActToNull(), HeatedCleanShotPvE, HeatedSlugShotPvE, HeatedSplitShotPvE, base.GeneralGCD(). | abgeleitet |
| TryUseFullMetalField(out IAction?) | Asks in this order: FullMetalFieldPvE, SetActToNull(). | abgeleitet |
| TryUseHypercharge(out IAction?) | Core hypercharge decision logic | 1× bestätigt |
| TryUseOverheatedGCD(out IAction?) | Asks in this order: SetActToNull(), AutoCrossbowPvE, HeatBlastPvE. | abgeleitet |
| TryUsePingPong(out IAction?) | Asks in this order: TryUseCheckmate(), TryUseDoubleCheck(), FullMetalFieldPvE, RicochetPvE, FullMetalFieldPvE, GaussRoundPvE, SetActToNull(). | abgeleitet |
| TryUseQueen(out IAction?) | Asks in this order: SetActToNull(), RookAutoturretPvE, SetActToNull(). | abgeleitet |
| TryUseReassemble(IAction, out IAction?) | Asks in this order: SetActToNull(), ReassemblePvE, SetActToNull(). | abgeleitet |
| TryUseTools(out IAction?) | Asks in this order: TryUseAirAnchor(), TryUseDrill(), TryUseChainSaw(), TryUseExcavator(). | abgeleitet |
| TryUseWildfire(out IAction?) | Asks in this order: WildfirePvE, HyperchargePvE, WildfirePvE. | abgeleitet |
| UpdateCustomTimings() | \_churinPotions.CustomTimings = new Potions.CustomTimingsData { Timings = \[FirstPotionTiming, SecondPotionTiming, ThirdPotionTiming\] }; | abgeleitet |
| UpdateQueenStep() | Advances the planned Queen step by one each time the robot appears. Must run every frame in combat before UpdateQueenStepPair. | beschrieben |
| UpdateQueenStepPair() | Compares the last summon's battery and the current battery with the planned Queen step and sets \_foundQueenStepPair on an exact match. After a 50-battery summon it also sets the battery limits of the fallback. | beschrieben |

## ChurinMCH.ChurinMCHPotions

MCH-specific potion manager that extends base potion logic with job-specific conditions. (1× bestätigt)

[ChurinMCH.cs](../../RotationSolver/Rotations/Ranged/Machinist/ChurinMCH.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| IsConditionMet() | As Potions.IsConditionMet: Validates current game state conditions for potion usage True if conditions are met for potion usage  | abgeleitet |
| IsTimingValid(float) | As Potions.IsTimingValid: Checks if the given timing is valid for potion usage at the current combat time.  | abgeleitet |

## MachinistRotation

Base class of all Machinist rotations: Heat, Battery and Overheat gauge, ready checks, the Battery measurement between fights, and the settings of every PvE and PvP action of the job. (beschrieben)

[MachinistRotation.Channels.cs](../../RotationSolver/Rotations/Ranged/Machinist/MachinistRotation.Channels.cs) · [MachinistRotation.cs](../../RotationSolver/Rotations/Ranged/Machinist/MachinistRotation.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AutoCrossbowOutdamagesBlazingShot(int) | Returns whether Auto Crossbow on this many enemies deals more than Blazing Shot (Heat Blast below its level) with the Overheated bonus and the hits its recast cut brings. | beschrieben |
| Battery | Gets the current Battery level. | 1× bestätigt |
| BatteryKeptBetweenFights | Whether the Battery has been seen to stay between two fights in the same area (concept 01, "Die Königin auf einer fallenden Gruppe", A591). | 1× bestätigt |
| DetonatorPvEReady | = Service.GetAdjustedActionId(ActionID.WildfirePvE) == ActionID.DetonatorPvE | abgeleitet |
| DisplayBaseStatus() | Draws the Machinist's debug lines: Overheat and robot state with their times, Heat, Battery and whether Detonator and Excavator are ready. | beschrieben |
| ExcavatorPvEReady | = Service.GetAdjustedActionId(ActionID.ChainSawPvE) == ActionID.ExcavatorPvE | abgeleitet |
| FlamethrowerFits(bool) | Whether Flamethrower beats the GCD it replaces and nothing waits on the channel. | 1× bestätigt |
| HasExcavatorReady | = StatusHelper.PlayerHasStatus(true, StatusID.ExcavatorReady) | abgeleitet |
| HasFullMetalMachinist | = StatusHelper.PlayerHasStatus(true, StatusID.FullMetalMachinist) | abgeleitet |
| HasHypercharged | = StatusHelper.PlayerHasStatus(true, StatusID.Hypercharged) | abgeleitet |
| HasOverheated | = StatusHelper.PlayerHasStatus(true, StatusID.Overheated) | abgeleitet |
| HasReassembled | = StatusHelper.PlayerHasStatus(true, StatusID.Reassembled) | abgeleitet |
| HasWildfire | = StatusHelper.PlayerHasStatus(true, StatusID.Wildfire\_1946) | abgeleitet |
| Heat | Gets the current Heat level. | 1× bestätigt |
| IsOverheated | Gets a value indicating whether the player is currently Overheated. | 1× bestätigt |
| IsRobotActive | Gets a value indicating whether the player has an active Robot. | 1× bestätigt |
| LastSummonBatteryPower | Gets the battery level of the last summon (robot). | 1× bestätigt |
| MedicineType | = MedicineType.Dexterity | abgeleitet |
| ModifyAetherMortarPvP(ref ActionSetting) | Settings of the action AetherMortarPvP: sets CreateConfig. | abgeleitet |
| ModifyAirAnchorPvE(ref ActionSetting) | Settings of the action AirAnchorPvE: changes nothing. | abgeleitet |
| ModifyAirAnchorPvP(ref ActionSetting) | Settings of the action AirAnchorPvP: sets StatusNeed. | abgeleitet |
| ModifyAnalysisPvP(ref ActionSetting) | Settings of the action AnalysisPvP: sets IsFriendly, StatusProvide. | abgeleitet |
| ModifyArmPunchPvE(ref ActionSetting) | Settings of the action ArmPunchPvE: sets CreateConfig. | abgeleitet |
| ModifyAutoCrossbowPvE(ref ActionSetting) | Settings of the action AutoCrossbowPvE: sets UnlockedByQuestID, ActionCheck, CreateConfig. | abgeleitet |
| ModifyAutomatonQueenPvE(ref ActionSetting) | Settings of the action AutomatonQueenPvE: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifyBarrelStabilizerPvE(ref ActionSetting) | Settings of the action BarrelStabilizerPvE: sets StatusProvide, ActionCheck, IsFriendly. | abgeleitet |
| ModifyBioblasterPvE(ref ActionSetting) | Settings of the action BioblasterPvE: sets TargetStatusProvide, CreateConfig. | abgeleitet |
| ModifyBioblasterPvP(ref ActionSetting) | Settings of the action BioblasterPvP: sets StatusNeed, CreateConfig. | abgeleitet |
| ModifyBishopAutoturretPvP(ref ActionSetting) | Settings of the action BishopAutoturretPvP: sets CreateConfig. | abgeleitet |
| ModifyBlazingShotPvE(ref ActionSetting) | Settings of the action BlazingShotPvE: sets ActionCheck. | abgeleitet |
| ModifyChainSawPvE(ref ActionSetting) | Settings of the action ChainSawPvE: sets StatusProvide, CreateConfig. | abgeleitet |
| ModifyChainSawPvP(ref ActionSetting) | Settings of the action ChainSawPvP: sets StatusNeed, CreateConfig. | abgeleitet |
| ModifyCheckmatePvE(ref ActionSetting) | Settings of the action CheckmatePvE: sets CreateConfig. | abgeleitet |
| ModifyCleanShotPvE(ref ActionSetting) | Settings of the action CleanShotPvE: sets ComboIds, CreateConfig. | abgeleitet |
| ModifyCrownedColliderPvE(ref ActionSetting) | Settings of the action CrownedColliderPvE: sets CreateConfig. | abgeleitet |
| ModifyDetonatorPvE(ref ActionSetting) | Settings of the action DetonatorPvE: sets ActionCheck. | abgeleitet |
| ModifyDismantlePvE(ref ActionSetting) | Settings of the action DismantlePvE: sets TargetStatusProvide, StatusFromSelf, CreateConfig. | abgeleitet |
| ModifyDoubleCheckPvE(ref ActionSetting) | Settings of the action DoubleCheckPvE: sets CreateConfig. | abgeleitet |
| ModifyDrillPvE(ref ActionSetting) | Settings of the action DrillPvE: sets UnlockedByQuestID, CreateConfig. | abgeleitet |
| ModifyDrillPvP(ref ActionSetting) | Settings of the action DrillPvP: sets StatusNeed, IgnoreGuard. | abgeleitet |
| ModifyExcavatorPvE(ref ActionSetting) | Settings of the action ExcavatorPvE: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifyFlamethrowerPvE(ref ActionSetting) | Settings of the action FlamethrowerPvE: sets ActionCheck, UnlockedByQuestID, IsFriendly, CreateConfig. | abgeleitet |
| ModifyFullMetalFieldPvE(ref ActionSetting) | Settings of the action FullMetalFieldPvE: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifyFullMetalFieldPvP(ref ActionSetting) | Settings of the action FullMetalFieldPvP: sets CreateConfig. | abgeleitet |
| ModifyGaussRoundPvE(ref ActionSetting) | Settings of the action GaussRoundPvE: sets CreateConfig. | abgeleitet |
| ModifyHeatBlastPvE(ref ActionSetting) | Settings of the action HeatBlastPvE: sets ActionCheck, UnlockedByQuestID. | abgeleitet |
| ModifyHeatedCleanShotPvE(ref ActionSetting) | Settings of the action HeatedCleanShotPvE: sets ComboIds. | abgeleitet |
| ModifyHeatedSlugShotPvE(ref ActionSetting) | Settings of the action HeatedSlugShotPvE: sets ComboIds, UnlockedByQuestID. | abgeleitet |
| ModifyHeatedSplitShotPvE(ref ActionSetting) | Settings of the action HeatedSplitShotPvE: sets UnlockedByQuestID. | abgeleitet |
| ModifyHotShotPvE(ref ActionSetting) | Settings of the action HotShotPvE: changes nothing. | abgeleitet |
| ModifyHyperchargePvE(ref ActionSetting) | Settings of the action HyperchargePvE: sets ActionCheck, StatusProvide, UnlockedByQuestID, CreateConfig, IsFriendly. | abgeleitet |
| ModifyPileBunkerPvE(ref ActionSetting) | Settings of the action PileBunkerPvE: sets CreateConfig. | abgeleitet |
| ModifyQueenOverdrivePvE(ref ActionSetting) | Settings of the action QueenOverdrivePvE: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifyReassemblePvE(ref ActionSetting) | Settings of the action ReassemblePvE: sets StatusProvide, ActionCheck. | abgeleitet |
| ModifyRicochetPvE(ref ActionSetting) | Settings of the action RicochetPvE: sets UnlockedByQuestID, CreateConfig. | abgeleitet |
| ModifyRollerDashPvE(ref ActionSetting) | Settings of the action RollerDashPvE: sets CreateConfig. | abgeleitet |
| ModifyRookAutoturretPvE(ref ActionSetting) | Settings of the action RookAutoturretPvE: sets ActionCheck, UnlockedByQuestID, CreateConfig. | abgeleitet |
| ModifyRookOverdrivePvE(ref ActionSetting) | Settings of the action RookOverdrivePvE: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifyRookOverloadPvE(ref ActionSetting) | Settings of the action RookOverloadPvE: sets CreateConfig. | abgeleitet |
| ModifyScattergunPvE(ref ActionSetting) | Settings of the action ScattergunPvE: sets CreateConfig. | abgeleitet |
| ModifySlugShotPvE(ref ActionSetting) | Settings of the action SlugShotPvE: sets ComboIds. | abgeleitet |
| ModifySplitShotPvE(ref ActionSetting) | Settings of the action SplitShotPvE: changes nothing. | abgeleitet |
| ModifySpreadShotPvE(ref ActionSetting) | Settings of the action SpreadShotPvE: sets CreateConfig. | abgeleitet |
| ModifyTacticianPvE(ref ActionSetting) | Settings of the action TacticianPvE: sets UnlockedByQuestID, StatusProvide, StatusFromSelf, CreateConfig. | abgeleitet |
| ModifyWildfirePvE(ref ActionSetting) | Settings of the action WildfirePvE: sets TargetStatusProvide, StatusProvide, ActionCheck, CreateConfig. | abgeleitet |
| OverheatedEndAfter(float) | = OverheatTime \<= time | abgeleitet |
| OverheatedEndAfterGCD(uint, float) | = OverheatedEndAfter(GCDTime(gctCount, offset)) | abgeleitet |
| OverheatedStacks | Gets the current Overheated Stacks. | 1× bestätigt |
| OverheatTime | Gets the time remaining for Overheat in seconds minus the DefaultGCDRemain. | 1× bestätigt |
| OverheatTimeRemainingRaw | = JobGauge.OverheatTimeRemaining / 1000f | abgeleitet |
| SummonTime | Gets the time remaining for the Rook or Queen in seconds minus the DefaultGCDRemain. | 1× bestätigt |
| SummonTimeRemainingRaw | = JobGauge.SummonTimeRemaining / 1000f | abgeleitet |
| UpdateServices() | Updates the base state and measures whether the Battery stays between two fights: compares its value at the end of one with that at the start of the next in the same territory, once per session, and writes the result to the trace. | beschrieben |

## MCH_DefaultPvP

Rotation "Default PVP". (abgeleitet)

[MCH_Default.PvP.cs](../../RotationSolver/Rotations/Ranged/Machinist/MCH_Default.PvP.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AttackAbility(IAction, out IAction?) | Asks in this order: AnalysisPvP, WildfirePvP, BishopAutoturretPvP, EagleEyeShotPvP, base.AttackAbility(). | abgeleitet |
| EmergencyAbility(IAction, out IAction?) | Asks in this order: BraveryPvP, DervishPvP, base.EmergencyAbility(). | abgeleitet |
| GeneralGCD(out IAction?) | Asks in this order: FullMetalFieldPvP, BlazingShotPvP, DrillPvP, BioblasterPvP, ScattergunPvP, AirAnchorPvP, ChainSawPvP, BlastChargePvP, base.GeneralGCD(). | abgeleitet |

## MCH_Reborn

Rotation "Reborn". (abgeleitet)

[MCH_Reborn.Reassemble.cs](../../RotationSolver/Rotations/Ranged/Machinist/MCH_Reborn.Reassemble.cs) · [MCH_Reborn.Universal.cs](../../RotationSolver/Rotations/Ranged/Machinist/MCH_Reborn.Universal.cs) · [MCH_Reborn.cs](../../RotationSolver/Rotations/Ranged/Machinist/MCH_Reborn.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AdvanceStep() | \_currentStep++; | abgeleitet |
| AttackAbility(IAction, out IAction?) | Logic for using attack abilities outside of GCD, focusing on burst windows and cooldown management. | 1× bestätigt |
| BurstMedicineWindow | True while the player's Wildfire runs, except in the weave right after Wildfire while Full Metal Field is ready to follow. | beschrieben |
| BurstWeaveSlotContested | Wildfire or Barrel Stabilizer could be attempted this tick, so a timed Tactician must not take the weave slot. Mirrors their trigger conditions in AttackAbility; IsBurst alone is a persistent user toggle, not a burst-window signal. | 1× bestätigt |
| CountDownAction(float) | Returns the countdown action: Air Anchor in the last second, or only at the pull with AirAnchorCountdown off, Reassemble before that, and the tincture while burst is allowed; otherwise the base choice. remainTime is in seconds. | beschrieben |
| DefenseAreaAbility(IAction, out IAction?) | Asks in this order: TacticianPvE, base.DefenseAreaAbility(), TacticianPvE, DismantlePvE, base.DefenseAreaAbility(). | abgeleitet |
| DefenseSingleAbility(IAction, out IAction?) | Asks in this order: TacticianPvE, base.DefenseSingleAbility(). | abgeleitet |
| DisplayRotationStatus() | Draws the current step of the Automaton Queen battery sequence and whether the battery matches it now. | beschrieben |
| EmergencyAbility(IAction, out IAction?) | Asks in this order: RookOverdrivePvE, HyperchargePvE, base.EmergencyAbility(). | abgeleitet |
| GeneralGCD(out IAction?) | Asks in this order: HeatedCleanShotPvE, CleanShotPvE, HeatedSlugShotPvE, SlugShotPvE, AutoCrossbowPvE, BlazingShotPvE, HeatBlastPvE, base.GeneralGCD(), BioblasterPvE, AirAnchorPvE, DrillPvE, HotShotPvE, ExcavatorPvE, ChainSawPvE … | abgeleitet |
| HealSingleAbility(IAction, out IAction?) | Asks in this order: SecondWindPvE, base.HealSingleAbility(). | abgeleitet |
| IsPreBurst | True when Wildfire is coming soon (within 15s) and we should save Heat. | 1× bestätigt |
| ResetQueenStep() | Sets the battery sequence back to its first step and takes over whether the robot is out now; called out of combat. | beschrieben |
| SpreadTakesReassemble(IAction) | Whether Spread Shot or Scattergun takes Reassemble below Chain Saw: where it deals more on the enemies it reaches than the tool the charge would go to otherwise, by the tooltips (concept 17, "Entscheidung", A1603). | 1× bestätigt |
| ToolChargeSoon(out IAction?) | Offers Hypercharge, without the time-to-kill check, and returns whether it can be used. | beschrieben |
| UpdateFoundStepPair() | Sets the field foundStepPair: true when the battery of the last summon and the current battery match the current step of the battery plan, false otherwise and after the last step. Returns nothing. | beschrieben |
| UpdateQueenStep() | Moves the battery sequence on by one step in the frame the Automaton Queen or Rook Autoturret appears; called while in combat. | beschrieben |
| UseQueen(out IAction?, IAction) | Asks in this order: AutomatonQueenPvE, RookAutoturretPvE, AutomatonQueenPvE, RookAutoturretPvE, AutomatonQueenPvE, RookAutoturretPvE. | abgeleitet |
