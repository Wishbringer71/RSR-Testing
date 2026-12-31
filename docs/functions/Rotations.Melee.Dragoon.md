# Rotations.Melee.Dragoon

<!-- Written by function_docs.py; changes here are overwritten. -->

Basisklasse des Jobs Dragoon mit seinen Aktionen und die Rotationen für ihn.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

## DragoonRotation

Provides the Dragoon base for rotations: gauge values, statuses, replaced-action checks and the settings of its PvE and PvP actions. (beschrieben)

[DragoonRotation.PvP.cs](../../RotationSolver/Rotations/Melee/Dragoon/DragoonRotation.PvP.cs) · [DragoonRotation.cs](../../RotationSolver/Rotations/Melee/Dragoon/DragoonRotation.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| DisplayBaseStatus() | Draws the Dragoon's eye and focus count, Life of the Dragon time and which combo button replacements are active as ImGui text. | beschrieben |
| DraconianFuryPvEReady | = Service.GetAdjustedActionId(ActionID.DoomSpikePvE) == ActionID.DraconianFuryPvE | abgeleitet |
| DrakesbanePvEFangReady | = Service.GetAdjustedActionId(ActionID.FangAndClawPvE) == ActionID.DrakesbanePvE | abgeleitet |
| DrakesbanePvEWheelingReady | = Service.GetAdjustedActionId(ActionID.WheelingThrustPvE) == ActionID.DrakesbanePvE | abgeleitet |
| EyeCount | = JobGauge.EyeCount | abgeleitet |
| FocusCount | Firstminds Count | 1× bestätigt |
| HasBattleLitany | = StatusHelper.PlayerHasStatus(true, StatusID.BattleLitany) | abgeleitet |
| HasDraconianFire | = StatusHelper.PlayerHasStatus(true, StatusID.DraconianFire) | abgeleitet |
| HasLanceCharge | = StatusHelper.PlayerHasStatus(true, StatusID.LanceCharge) | abgeleitet |
| HasPowerSurge | = StatusHelper.PlayerHasStatus(true, StatusID.PowerSurge\_2720) | abgeleitet |
| HorridRoarPays() | Horrid Roar halves what the enemies it strikes deal to the player: it goes with one of them on him, on the player's command at once. | 1× bestätigt |
| LOTDEndAfter(float) | = LOTDTime \<= time | abgeleitet |
| LOTDEndAfterGCD(uint, float) | = LOTDEndAfter(GCDTime(gctCount, offset)) | abgeleitet |
| LOTDTime | = LOTDTimeRaw - DataCenter.DefaultGCDRemain | abgeleitet |
| LOTDTimeRaw | = JobGauge.LOTDTimer / 1000f | abgeleitet |
| MedicineType | = MedicineType.Strength | abgeleitet |
| ModifyBattleLitanyPvE(ref ActionSetting) | Settings of the action BattleLitanyPvE: sets StatusProvide, StatusFromSelf, TargetType, UnlockedByQuestID, CreateConfig. | abgeleitet |
| ModifyChaosThrustPvE(ref ActionSetting) | Settings of the action ChaosThrustPvE: sets ComboIds, TargetStatusProvide, CreateConfig. | abgeleitet |
| ModifyChaoticSpringPvE(ref ActionSetting) | Settings of the action ChaoticSpringPvE: sets ComboIds, TargetStatusProvide, CreateConfig. | abgeleitet |
| ModifyChaoticSpringPvP(ref ActionSetting) | Settings of the action ChaoticSpringPvP: sets IgnoreGuard. | abgeleitet |
| ModifyCoerthanTormentPvE(ref ActionSetting) | Settings of the action CoerthanTormentPvE: sets StatusProvide, ComboIds, CreateConfig. | abgeleitet |
| ModifyDisembowelPvE(ref ActionSetting) | Settings of the action DisembowelPvE: sets ComboIds, StatusProvide, CreateConfig. | abgeleitet |
| ModifyDoomSpikePvE(ref ActionSetting) | Settings of the action DoomSpikePvE: sets UnlockedByQuestID, CreateConfig. | abgeleitet |
| ModifyDraconianFuryPvE(ref ActionSetting) | Settings of the action DraconianFuryPvE: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifyDragonfireDivePvE(ref ActionSetting) | Settings of the action DragonfireDivePvE: sets UnlockedByQuestID, SpecialType, StatusProvide, CreateConfig. | abgeleitet |
| ModifyDrakesbanePvE(ref ActionSetting) | Settings of the action DrakesbanePvE: sets ActionCheck, ComboIds, StatusProvide. | abgeleitet |
| ModifyDrakesbanePvP(ref ActionSetting) | Settings of the action DrakesbanePvP: changes nothing. | abgeleitet |
| ModifyElusiveJumpPvE(ref ActionSetting) | Settings of the action ElusiveJumpPvE: sets UnlockedByQuestID, StatusProvide, IsFriendly, SpecialType, BackstepDistance. | abgeleitet |
| ModifyElusiveJumpPvP(ref ActionSetting) | Settings of the action ElusiveJumpPvP: sets SpecialType, IsFriendly, BackstepDistance. | abgeleitet |
| ModifyFangAndClawPvE(ref ActionSetting) | Settings of the action FangAndClawPvE: sets ComboIds, UnlockedByQuestID. | abgeleitet |
| ModifyFangAndClawPvP(ref ActionSetting) | Settings of the action FangAndClawPvP: changes nothing. | abgeleitet |
| ModifyFullThrustPvE(ref ActionSetting) | Settings of the action FullThrustPvE: sets ComboIds. | abgeleitet |
| ModifyGeirskogulPvE(ref ActionSetting) | Settings of the action GeirskogulPvE: sets UnlockedByQuestID, StatusProvide, CreateConfig. | abgeleitet |
| ModifyGeirskogulPvP(ref ActionSetting) | Settings of the action GeirskogulPvP: sets CreateConfig. | abgeleitet |
| ModifyHeavensThrustPvE(ref ActionSetting) | Settings of the action HeavensThrustPvE: sets ComboIds. | abgeleitet |
| ModifyHeavensThrustPvP(ref ActionSetting) | Settings of the action HeavensThrustPvP: sets ActionCheck, MPOverride. | abgeleitet |
| ModifyHighJumpPvE(ref ActionSetting) | Settings of the action HighJumpPvE: sets StatusProvide. | abgeleitet |
| ModifyHighJumpPvP(ref ActionSetting) | Settings of the action HighJumpPvP: sets SpecialType, CanTarget. | abgeleitet |
| ModifyHorridRoarPvP(ref ActionSetting) | Settings of the action HorridRoarPvP: sets IsFriendly, CreateConfig. | abgeleitet |
| ModifyJumpPvE(ref ActionSetting) | Settings of the action JumpPvE: sets StatusProvide, UnlockedByQuestID. | abgeleitet |
| ModifyLanceBarragePvE(ref ActionSetting) | Settings of the action LanceBarragePvE: sets ComboIds. | abgeleitet |
| ModifyLanceChargePvE(ref ActionSetting) | Settings of the action LanceChargePvE: sets StatusProvide, UnlockedByQuestID, IsFriendly. | abgeleitet |
| ModifyLifeSurgePvE(ref ActionSetting) | Settings of the action LifeSurgePvE: sets StatusProvide, ActionCheck, IsFriendly, RaisesOwnDamage. | abgeleitet |
| ModifyMirageDivePvE(ref ActionSetting) | Settings of the action MirageDivePvE: sets StatusNeed. | abgeleitet |
| ModifyNastrondPvE(ref ActionSetting) | Settings of the action NastrondPvE: sets StatusNeed, UnlockedByQuestID, CreateConfig. | abgeleitet |
| ModifyNastrondPvP(ref ActionSetting) | Settings of the action NastrondPvP: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifyPiercingTalonPvE(ref ActionSetting) | Settings of the action PiercingTalonPvE: sets SpecialType, UnlockedByQuestID. | abgeleitet |
| ModifyRaidenThrustPvE(ref ActionSetting) | Settings of the action RaidenThrustPvE: sets ActionCheck. | abgeleitet |
| ModifyRaidenThrustPvP(ref ActionSetting) | Settings of the action RaidenThrustPvP: changes nothing. | abgeleitet |
| ModifyRiseOfTheDragonPvE(ref ActionSetting) | Settings of the action RiseOfTheDragonPvE: sets UnlockedByQuestID, StatusNeed, CreateConfig. | abgeleitet |
| ModifySonicThrustPvE(ref ActionSetting) | Settings of the action SonicThrustPvE: sets ComboIds, StatusProvide, CreateConfig. | abgeleitet |
| ModifySpiralBlowPvE(ref ActionSetting) | Settings of the action SpiralBlowPvE: sets ComboIds, StatusProvide, CreateConfig. | abgeleitet |
| ModifyStarcrossPvE(ref ActionSetting) | Settings of the action StarcrossPvE: sets StatusNeed, CreateConfig. | abgeleitet |
| ModifyStarcrossPvP(ref ActionSetting) | Settings of the action StarcrossPvP: sets ActionCheck, MPOverride, CreateConfig. | abgeleitet |
| ModifyStardiverPvE(ref ActionSetting) | Settings of the action StardiverPvE: sets ActionCheck, SpecialType, StatusProvide, CreateConfig. | abgeleitet |
| ModifyTrueThrustPvE(ref ActionSetting) | Settings of the action TrueThrustPvE: changes nothing. | abgeleitet |
| ModifyVorpalThrustPvE(ref ActionSetting) | Settings of the action VorpalThrustPvE: sets ComboIds. | abgeleitet |
| ModifyWheelingThrustPvE(ref ActionSetting) | Settings of the action WheelingThrustPvE: sets ComboIds, UnlockedByQuestID. | abgeleitet |
| ModifyWheelingThrustPvP(ref ActionSetting) | Settings of the action WheelingThrustPvP: changes nothing. | abgeleitet |
| ModifyWingedGlidePvE(ref ActionSetting) | Settings of the action WingedGlidePvE: sets SpecialType, UnlockedByQuestID. | abgeleitet |
| ModifyWyrmwindThrustPvE(ref ActionSetting) | Settings of the action WyrmwindThrustPvE: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifyWyrmwindThrustPvP(ref ActionSetting) | Settings of the action WyrmwindThrustPvP: sets ActionCheck, MPOverride, CreateConfig. | abgeleitet |
| NastrondPays() | Nastrond ends Life of the Dragon and its quarter more damage: it goes in the last GCD of that effect, earlier when it defeats its target or the player in the critical class sheds the extra damage he takes under it. | 1× bestätigt |
| RaidenThrustPvEReady | = Service.GetAdjustedActionId(ActionID.TrueThrustPvE) == ActionID.RaidenThrustPvE | abgeleitet |

## DRG_DefaultPvP

Rotation "Default PVP". (abgeleitet)

[DRG_Default.PVP.cs](../../RotationSolver/Rotations/Melee/Dragoon/DRG_Default.PVP.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AttackAbility(IAction, out IAction?) | Asks in this order: HorridRoarPvP, GeirskogulPvP, NastrondPvP, HighJumpPvP, base.AttackAbility(). | abgeleitet |
| EmergencyAbility(IAction, out IAction?) | Asks in this order: BloodbathPvP, SwiftPvP, SmitePvP, base.EmergencyAbility(). | abgeleitet |
| GeneralGCD(out IAction?) | Asks in this order: WyrmwindThrustPvP, HeavensThrustPvP, StarcrossPvP, ChaoticSpringPvP, DrakesbanePvP, WheelingThrustPvP, FangAndClawPvP, RaidenThrustPvP, base.GeneralGCD(). | abgeleitet |

## DRG_Reborn

Rotation "Reborn". (abgeleitet)

[DRG_Reborn.Universal.cs](../../RotationSolver/Rotations/Melee/Dragoon/DRG_Reborn.Universal.cs) · [DRG_Reborn.cs](../../RotationSolver/Rotations/Melee/Dragoon/DRG_Reborn.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AttackAbility(IAction, out IAction?) | Asks in this order: base.AttackAbility(), LanceChargePvE, BattleLitanyPvE, LifeSurgePvE, GeirskogulPvE, DragonfireDivePvE, WyrmwindThrustPvE, JumpPvE, HighJumpPvE, NastrondPvE, StarcrossPvE, RiseOfTheDragonPvE, MirageDivePvE … | abgeleitet |
| BurstMedicineWindow | = HasBattleLitany | abgeleitet |
| CountDownAction(float) | Winged Glide deals no damage; The Balance: "use it freely whenever you need to gapclose" - at the pull only from beyond melee range (A347). | 1× bestätigt |
| DefenseAreaAbility(IAction, out IAction?) | Asks in this order: base.DefenseAreaAbility(), FeintPvE, base.DefenseAreaAbility(). | abgeleitet |
| DefenseSingleAbility(IAction, out IAction?) | Asks in this order: base.DefenseSingleAbility(), FeintPvE, base.DefenseSingleAbility(). | abgeleitet |
| EmergencyAbility(IAction, out IAction?) | Asks in this order: StardiverPvE, base.EmergencyAbility(). | abgeleitet |
| GeneralGCD(out IAction?) | Asks in this order: CoerthanTormentPvE, SonicThrustPvE, DraconianFuryPvE, DoomSpikePvE, DrakesbanePvE, FangAndClawPvE, WheelingThrustPvE, HeavensThrustPvE, FullThrustPvE, ChaoticSpringPvE, ChaosThrustPvE, SpiralBlowPvE, DisembowelPvE … | abgeleitet |
| HealSingleAbility(IAction, out IAction?) | Asks in this order: base.HealSingleAbility(), SecondWindPvE, BloodbathPvE, base.HealSingleAbility(). | abgeleitet |
| MoveBackAbility(IAction, out IAction?) | Asks in this order: base.MoveBackAbility(), ElusiveJumpPvE, base.MoveBackAbility(). | abgeleitet |
| MoveForwardAbility(IAction, out IAction?) | Asks in this order: base.MoveForwardAbility(), WingedGlidePvE, base.MoveForwardAbility(). | abgeleitet |
