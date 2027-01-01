# Rotations.Tank.Warrior.WarriorRotation

<!-- Written by function_docs.py; changes here are overwritten. -->

Ein Typ aus Rotations.Tank.Warrior.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

## WarriorRotation

Base class of all Warrior rotations: Beast Gauge, Inner Release stacks, ready checks, Holmgang as invulnerability, and the settings of every PvE and PvP action of the job. (beschrieben)

[WarriorRotation.TankEnmity.cs](../../RotationSolver/Rotations/Tank/Warrior/WarriorRotation.TankEnmity.cs) · [WarriorRotation.TankPickUp.cs](../../RotationSolver/Rotations/Tank/Warrior/WarriorRotation.TankPickUp.cs) · [WarriorRotation.Universal.cs](../../RotationSolver/Rotations/Tank/Warrior/WarriorRotation.Universal.cs) · [WarriorRotation.cs](../../RotationSolver/Rotations/Tank/Warrior/WarriorRotation.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AreaCombo(out IAction?) | = MythrilTempestPvE.CanUse(out act) \|\| OverpowerPvE.CanUse(out act) | abgeleitet |
| AreaComboPays | = HoldsForOthersOrOutdamages(OverpowerPvE, MythrilTempestPvE, HeavySwingPvE, MaimPvE, StormsPathPvE) | abgeleitet |
| BeastGauge | = JobGauge.BeastGauge | abgeleitet |
| BeastGaugeIsSpent | Whether RSR spends the Beast Gauge on one target, with Fell Cleave or, before it is learned, Inner Beast (concept 14, "Alle Jobs: warten auf eine Aktion, die RSR nicht drückt", A1858). | beschrieben |
| BerserkStacks | Holds the remaining amount of Berserk stacks | 1× bestätigt |
| ChaoticCyclonePvEReady | = Service.GetAdjustedActionId(ActionID.DecimatePvE) == ActionID.ChaoticCyclonePvE | abgeleitet |
| DisplayBaseStatus() | Draws the Warrior's debug lines: Inner Release and Berserk stacks, Beast Gauge, Onslaught charges and which follow-up actions are ready. | beschrieben |
| EmergencyAbility(IAction, out IAction?) | As CustomRotation.EmergencyAbility: Determines if an emergency ability can be used. Asks in this order, each under conditions of its own: HolmgangPvE, base.EmergencyAbility(). | Auszug |
| InnerChaosPvEeady | = Service.GetAdjustedActionId(ActionID.FellCleavePvE) == ActionID.InnerChaosPvE | abgeleitet |
| InnerReleaseStacks | Holds the remaining amount of InnerRelease stacks | 1× bestätigt |
| Invulnerability | = HolmgangPvE | abgeleitet |
| IsBursting() | = StatusHelper.PlayerHasStatus(true, StatusID.SurgingTempest) | abgeleitet |
| MedicineType | = MedicineType.Strength | abgeleitet |
| ModifyBerserkPvE(ref ActionSetting) | Settings of the action BerserkPvE: sets ActionCheck, StatusProvide, CreateConfig, IsFriendly. | abgeleitet |
| ModifyBloodwhettingPvE(ref ActionSetting) | Settings of the action BloodwhettingPvE: sets StatusProvide, IsFriendly. | abgeleitet |
| ModifyBloodwhettingPvP(ref ActionSetting) | Settings of the action BloodwhettingPvP: sets IsFriendly. | abgeleitet |
| ModifyBlotaPvP(ref ActionSetting) | Settings of the action BlotaPvP: changes nothing. | abgeleitet |
| ModifyChaoticCyclonePvE(ref ActionSetting) | Settings of the action ChaoticCyclonePvE: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifyChaoticCyclonePvP(ref ActionSetting) | Settings of the action ChaoticCyclonePvP: sets StatusNeed, MPOverride, IsFriendly, CreateConfig. | abgeleitet |
| ModifyDamnationPvE(ref ActionSetting) | Settings of the action DamnationPvE: sets StatusProvide, CreateConfig. | abgeleitet |
| ModifyDecimatePvE(ref ActionSetting) | Settings of the action DecimatePvE: sets ActionCheck, UnlockedByQuestID, CreateConfig. | abgeleitet |
| ModifyDefiancePvE(ref ActionSetting) | Settings of the action DefiancePvE: sets IsFriendly. | abgeleitet |
| ModifyEquilibriumPvE(ref ActionSetting) | Settings of the action EquilibriumPvE: sets UnlockedByQuestID, StatusProvide, IsFriendly. | abgeleitet |
| ModifyFellCleavePvE(ref ActionSetting) | Settings of the action FellCleavePvE: sets ActionCheck, UnlockedByQuestID, StatusProvide. | abgeleitet |
| ModifyFellCleavePvP(ref ActionSetting) | Settings of the action FellCleavePvP: sets StatusNeed. | abgeleitet |
| ModifyHeavySwingPvE(ref ActionSetting) | Settings of the action HeavySwingPvE: changes nothing. | abgeleitet |
| ModifyHolmgangPvE(ref ActionSetting) | Settings of the action HolmgangPvE: sets StatusProvide, TargetType, ActionCheck, IsFriendly. | abgeleitet |
| ModifyInfuriatePvE(ref ActionSetting) | Settings of the action InfuriatePvE: sets StatusProvide, ActionCheck, CreateConfig, UnlockedByQuestID, IsFriendly. | abgeleitet |
| ModifyInnerBeastPvE(ref ActionSetting) | Settings of the action InnerBeastPvE: sets ActionCheck, UnlockedByQuestID. | abgeleitet |
| ModifyInnerChaosPvE(ref ActionSetting) | Settings of the action InnerChaosPvE: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifyInnerChaosPvP(ref ActionSetting) | Settings of the action InnerChaosPvP: sets StatusNeed, MPOverride. | abgeleitet |
| ModifyInnerReleasePvE(ref ActionSetting) | Settings of the action InnerReleasePvE: sets CreateConfig, UnlockedByQuestID, StatusProvide, IsFriendly. | abgeleitet |
| ModifyMaimPvE(ref ActionSetting) | Settings of the action MaimPvE: sets ComboIds. | abgeleitet |
| ModifyMythrilTempestPvE(ref ActionSetting) | Settings of the action MythrilTempestPvE: sets ComboIds, CreateConfig, UnlockedByQuestID. | abgeleitet |
| ModifyNascentFlashPvE(ref ActionSetting) | Settings of the action NascentFlashPvE: sets StatusProvide, TargetStatusProvide, IsFriendly. | abgeleitet |
| ModifyOnslaughtPvE(ref ActionSetting) | Settings of the action OnslaughtPvE: sets SpecialType. | abgeleitet |
| ModifyOnslaughtPvP(ref ActionSetting) | Settings of the action OnslaughtPvP: sets SpecialType, CanTarget. | abgeleitet |
| ModifyOrogenyPvE(ref ActionSetting) | Settings of the action OrogenyPvE: sets CreateConfig. | abgeleitet |
| ModifyOrogenyPvP(ref ActionSetting) | Settings of the action OrogenyPvP: sets CreateConfig. | abgeleitet |
| ModifyOverpowerPvE(ref ActionSetting) | Settings of the action OverpowerPvE: sets CreateConfig. | abgeleitet |
| ModifyPrimalRendPvE(ref ActionSetting) | Settings of the action PrimalRendPvE: sets SpecialType, StatusNeed, StatusProvide, MPOverride, CreateConfig. | abgeleitet |
| ModifyPrimalRendPvP(ref ActionSetting) | Settings of the action PrimalRendPvP: sets SpecialType, CreateConfig, CanTarget. | abgeleitet |
| ModifyPrimalRuinationPvE(ref ActionSetting) | Settings of the action PrimalRuinationPvE: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifyPrimalRuinationPvP(ref ActionSetting) | Settings of the action PrimalRuinationPvP: sets StatusNeed, MPOverride, CreateConfig. | abgeleitet |
| ModifyPrimalWrathPvE(ref ActionSetting) | Settings of the action PrimalWrathPvE: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifyPrimalWrathPvP(ref ActionSetting) | Settings of the action PrimalWrathPvP: sets IsFriendly, MPOverride, StatusNeed, CreateConfig. | abgeleitet |
| ModifyRawIntuitionPvE(ref ActionSetting) | Settings of the action RawIntuitionPvE: sets StatusProvide, UnlockedByQuestID, IsFriendly. | abgeleitet |
| ModifyReleaseDefiancePvE(ref ActionSetting) | Settings of the action ReleaseDefiancePvE: sets IsFriendly. | abgeleitet |
| ModifyShakeItOffPvE(ref ActionSetting) | Settings of the action ShakeItOffPvE: sets StatusProvide, TargetType, CreateConfig, IsFriendly. | abgeleitet |
| ModifySteelCyclonePvE(ref ActionSetting) | Settings of the action SteelCyclonePvE: sets ActionCheck, CreateConfig, UnlockedByQuestID. | abgeleitet |
| ModifyStormsEyePvE(ref ActionSetting) | Settings of the action StormsEyePvE: sets ComboIds, StatusProvide, CreateConfig. | abgeleitet |
| ModifyStormsPathPvE(ref ActionSetting) | Settings of the action StormsPathPvE: sets ActionCheck, CapOnlyWhileSpent(ref setting, static () =\> BeastGaugeIsSpent), ComboIds. | abgeleitet |
| ModifyThrillOfBattlePvE(ref ActionSetting) | Settings of the action ThrillOfBattlePvE: sets StatusProvide, UnlockedByQuestID, IsFriendly. | abgeleitet |
| ModifyTomahawkPvE(ref ActionSetting) | Settings of the action TomahawkPvE: sets SpecialType, UnlockedByQuestID. | abgeleitet |
| ModifyUpheavalPvE(ref ActionSetting) | Settings of the action UpheavalPvE: sets StatusNeed. | abgeleitet |
| ModifyVengeancePvE(ref ActionSetting) | Settings of the action VengeancePvE: sets StatusProvide, IsFriendly. | abgeleitet |
| MoveForwardAbility(IAction, out IAction?) | = OnslaughtPvE.CanUse(out act) \|\| base.MoveForwardAbility(nextGCD, out act) | abgeleitet |
| MoveForwardGCD(out IAction?) | = PrimalRendPvE.CanUse(out act, skipAoeCheck: true) \|\| base.MoveForwardGCD(out act) | abgeleitet |
| NoRoomForAreaCombo | True when a stack of Inner Release or Berserk would be lost if another GCD went in between: the time left is no longer than its stacks need, one GCD each. False while stacks stand with time to spare. | beschrieben |
| OnslaughtMax | = EnhancedOnslaughtTrait.EnoughLevel ? (byte)3 : (byte)2 | abgeleitet |
| PrimalRuinationPvEReady | = Service.GetAdjustedActionId(ActionID.PrimalRendPvE) == ActionID.PrimalRuinationPvE | abgeleitet |
| PrimalWrathPvEReady | = Service.GetAdjustedActionId(ActionID.InnerReleasePvE) == ActionID.PrimalWrathPvE | abgeleitet |
| ProvokeGCD(out IAction?) | Offers Tomahawk on an enemy that attacks a member who is no tank while Provoke does not come back within this GCD. False without the tank stance, in PvP, without an enemy to provoke, or where the area combo fetches that enemy. | beschrieben |
| TankStance | = DefiancePvE | abgeleitet |
