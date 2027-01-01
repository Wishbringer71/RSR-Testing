# Rotations.Ranged.Machinist.MachinistRotation

<!-- Written by function_docs.py; changes here are overwritten. -->

Ein Typ aus Rotations.Ranged.Machinist.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

## MachinistRotation

Base class of all Machinist rotations: Heat, Battery and Overheat gauge, ready checks, the Battery measurement between fights, and the settings of every PvE and PvP action of the job. (beschrieben)

[MachinistRotation.Channels.cs](../../RotationSolver/Rotations/Ranged/Machinist/MachinistRotation.Channels.cs) · [MachinistRotation.cs](../../RotationSolver/Rotations/Ranged/Machinist/MachinistRotation.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AutoCrossbowOutdamagesBlazingShot(int) | Returns whether Auto Crossbow on this many enemies deals more than Blazing Shot (Heat Blast below its level) with the Overheated bonus and the hits its recast cut brings. | beschrieben |
| Battery | Gets the current Battery level. | 1× bestätigt |
| BatteryKeptBetweenFights | Whether the Battery has been seen to stay between two fights in the same area (concept 01, "Die Automaton Queen auf einer fallenden Gruppe", A591). | beschrieben |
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
| ModifyDetonatorPvE(ref ActionSetting) | Settings of the action DetonatorPvE: sets ActionCheck, IsFriendly, TargetType. | abgeleitet |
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
