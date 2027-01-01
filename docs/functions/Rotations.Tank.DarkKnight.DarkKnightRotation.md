# Rotations.Tank.DarkKnight.DarkKnightRotation

<!-- Written by function_docs.py; changes here are overwritten. -->

Ein Typ aus Rotations.Tank.DarkKnight.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

## DarkKnightRotation

Is the base class of the Dark Knight rotations: job gauge, stacks and statuses, the settings of every Dark Knight action in PvE and PvP, the tank rules for enmity and pick-up, and the debug display. (beschrieben)

[DarkKnightRotation.PvP.cs](../../RotationSolver/Rotations/Tank/DarkKnight/DarkKnightRotation.PvP.cs) · [DarkKnightRotation.TankEnmity.cs](../../RotationSolver/Rotations/Tank/DarkKnight/DarkKnightRotation.TankEnmity.cs) · [DarkKnightRotation.TankPickUp.cs](../../RotationSolver/Rotations/Tank/DarkKnight/DarkKnightRotation.TankPickUp.cs) · [DarkKnightRotation.Universal.cs](../../RotationSolver/Rotations/Tank/DarkKnight/DarkKnightRotation.Universal.cs) · [DarkKnightRotation.cs](../../RotationSolver/Rotations/Tank/DarkKnight/DarkKnightRotation.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AreaCombo(out IAction?) | = StalwartSoulPvE.CanUse(out act) \|\| UnleashPvE.CanUse(out act) | abgeleitet |
| AreaComboPays | = HoldsForOthersOrOutdamages(UnleashPvE, StalwartSoulPvE, HardSlashPvE, SyphonStrikePvE, SouleaterPvE) | abgeleitet |
| Blood | = JobGauge.Blood | abgeleitet |
| BloodIsSpent | Whether RSR spends Blood, with Quietus or Bloodspiller (concept 14, "Alle Jobs: warten auf eine Aktion, die RSR nicht drückt", A1858). | beschrieben |
| BloodWeaponStacks | Holds the remaining amount of BloodWeapon stacks | 1× bestätigt |
| ComeuppancePvPReady | = Service.GetAdjustedActionId(ActionID.SouleaterPvP) == ActionID.ComeuppancePvP | abgeleitet |
| ComeuppanceReady | = Service.GetAdjustedActionId(ActionID.BloodspillerPvE) == ActionID.ComeuppancePvE | abgeleitet |
| DarkSideEndAfter(float) | = DarkSideTime \<= time | abgeleitet |
| DarkSideEndAfterGCD(uint, float) | = DarkSideEndAfter(GCDTime(gctCount, offset)) | abgeleitet |
| DarkSideTime | = DarkSideTimeRemainingRaw - DataCenter.DefaultGCDRemain | abgeleitet |
| DarkSideTimeRemainingRaw | = JobGauge.DarksideTimeRemaining / 1000f | abgeleitet |
| DeliriumComboStep | New with Dalamud 12 but likely unneeded as we use GetAdjustedActionId | 1× bestätigt |
| DeliriumStacks | Returns the stacks of the Delirium that turns into the Scarlet Delirium combo and Impalement (status 3836); 0 while the lower-level Delirium runs, whose stacks LowDeliriumStacks holds. 3 when the count is unreadable. | beschrieben |
| DisplayBaseStatus() | Draws the Dark Knight's debug lines: Delirium and Blood Weapon stacks, Darkside and shadow time, Blood, Dark Arts and the Delirium combo step. | beschrieben |
| EmergencyAbility(IAction, out IAction?) | As CustomRotation.EmergencyAbility: Determines if an emergency ability can be used. Asks in this order, each under conditions of its own: LivingDeadPvE, base.EmergencyAbility(). | Auszug |
| HasDarkArts | = JobGauge.HasDarkArts | abgeleitet |
| HasDarkArtsPvP | = Player != null && StatusHelper.PlayerHasStatus(true, StatusID.DarkArts\_3034) | abgeleitet |
| HasDelirium | = DeliriumStacks \> 0 | abgeleitet |
| ImpalementPays(out IAction?) | Impalement goes where the healing it absorbs fits. Under Blackblood only in the critical class: each GCD in between moves Torcleaver towards the end of the status. | **verlässlich** |
| ImpalementReady | = Service.GetAdjustedActionId(ActionID.QuietusPvE) == ActionID.ImpalementPvE | abgeleitet |
| Invulnerability | = LivingDeadPvE | abgeleitet |
| IsBursting() | Returns true while Darkside has time left, which is most of a fight rather than a burst window; read by the phantom actions. | beschrieben |
| LowDeliriumStacks | Returns the stacks of the lower-level Delirium that makes Bloodspiller and Quietus free (status 1972); 0 while the Delirium of the Scarlet Delirium combo runs, whose stacks DeliriumStacks holds. 3 when the count is unreadable. | beschrieben |
| MedicineType | = MedicineType.Strength | abgeleitet |
| ModifyAbyssalDrainPvE(ref ActionSetting) | Settings of the action AbyssalDrainPvE: sets UnlockedByQuestID, CreateConfig. | abgeleitet |
| ModifyBloodspillerPvE(ref ActionSetting) | Settings of the action BloodspillerPvE: sets ActionCheck. | abgeleitet |
| ModifyBloodWeaponPvE(ref ActionSetting) | Settings of the action BloodWeaponPvE: sets ActionCheck, StatusProvide, CreateConfig, UnlockedByQuestID, IsFriendly. | abgeleitet |
| ModifyCarveAndSpitPvE(ref ActionSetting) | Settings of the action CarveAndSpitPvE: sets UnlockedByQuestID. | abgeleitet |
| ModifyComeuppancePvE(ref ActionSetting) | Settings of the action ComeuppancePvE: sets ActionCheck, MPOverride, ComboIds. | abgeleitet |
| ModifyComeuppancePvP(ref ActionSetting) | Settings of the action ComeuppancePvP: sets ActionCheck, MPOverride. | abgeleitet |
| ModifyDarkMindPvE(ref ActionSetting) | Settings of the action DarkMindPvE: sets StatusProvide, IsFriendly. | abgeleitet |
| ModifyDarkMissionaryPvE(ref ActionSetting) | Settings of the action DarkMissionaryPvE: sets StatusProvide, CreateConfig, IsFriendly. | abgeleitet |
| ModifyDeliriumPvE(ref ActionSetting) | Settings of the action DeliriumPvE: sets StatusProvide, CreateConfig, IsFriendly. | abgeleitet |
| ModifyDisesteemPvE(ref ActionSetting) | Settings of the action DisesteemPvE: sets StatusNeed, MPOverride, CreateConfig. | abgeleitet |
| ModifyDisesteemPvP(ref ActionSetting) | Settings of the action DisesteemPvP: sets StatusNeed, MPOverride, CreateConfig. | abgeleitet |
| ModifyEdgeOfDarknessPvE(ref ActionSetting) | Settings of the action EdgeOfDarknessPvE: sets StatusProvide, UnlockedByQuestID, MPOverride. | abgeleitet |
| ModifyEdgeOfShadowPvE(ref ActionSetting) | Settings of the action EdgeOfShadowPvE: sets MPOverride, StatusProvide. | abgeleitet |
| ModifyFloodOfDarknessPvE(ref ActionSetting) | Settings of the action FloodOfDarknessPvE: sets StatusProvide, UnlockedByQuestID, MPOverride, CreateConfig. | abgeleitet |
| ModifyFloodOfShadowPvE(ref ActionSetting) | Settings of the action FloodOfShadowPvE: sets MPOverride, StatusProvide, CreateConfig. | abgeleitet |
| ModifyGritPvE(ref ActionSetting) | Settings of the action GritPvE: sets IsFriendly. | abgeleitet |
| ModifyHardSlashPvE(ref ActionSetting) | Settings of the action HardSlashPvE: changes nothing. | abgeleitet |
| ModifyImpalementPvE(ref ActionSetting) | Settings of the action ImpalementPvE: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifyImpalementPvP(ref ActionSetting) | Settings of the action ImpalementPvP: sets IsFriendly, CreateConfig. | abgeleitet |
| ModifyLivingDeadPvE(ref ActionSetting) | Settings of the action LivingDeadPvE: sets StatusProvide, ActionCheck, TargetType, UnlockedByQuestID, IsFriendly. | abgeleitet |
| ModifyLivingShadowPvE(ref ActionSetting) | Settings of the action LivingShadowPvE: sets StatusProvide. | abgeleitet |
| ModifyOblationPvE(ref ActionSetting) | Settings of the action OblationPvE: sets TargetStatusProvide, CreateConfig, IsFriendly, TargetType. | abgeleitet |
| ModifyPlungePvP(ref ActionSetting) | Settings of the action PlungePvP: sets SpecialType, CanTarget. | abgeleitet |
| ModifyQuietusPvE(ref ActionSetting) | Settings of the action QuietusPvE: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifyReleaseGritPvE(ref ActionSetting) | Settings of the action ReleaseGritPvE: sets IsFriendly. | abgeleitet |
| ModifySaltAndDarknessPvE(ref ActionSetting) | Settings of the action SaltAndDarknessPvE: sets StatusNeed, UnlockedByQuestID, CreateConfig. | abgeleitet |
| ModifySaltAndDarknessPvP(ref ActionSetting) | Settings of the action SaltAndDarknessPvP: sets ActionCheck. | abgeleitet |
| ModifySaltedEarthPvE(ref ActionSetting) | Settings of the action SaltedEarthPvE: sets UnlockedByQuestID, CreateConfig. | abgeleitet |
| ModifySaltedEarthPvP(ref ActionSetting) | Settings of the action SaltedEarthPvP: sets TargetType, CreateConfig. | abgeleitet |
| ModifyScarletDeliriumPvE(ref ActionSetting) | Settings of the action ScarletDeliriumPvE: sets ActionCheck, MPOverride. | abgeleitet |
| ModifyScarletDeliriumPvP(ref ActionSetting) | Settings of the action ScarletDeliriumPvP: sets ActionCheck, MPOverride. | abgeleitet |
| ModifyShadowbringerPvE(ref ActionSetting) | Settings of the action ShadowbringerPvE: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifyShadowbringerPvP(ref ActionSetting) | Settings of the action ShadowbringerPvP: sets ActionCheck, MPOverride, CreateConfig. | abgeleitet |
| ModifyShadowedVigilPvE(ref ActionSetting) | Settings of the action ShadowedVigilPvE: sets StatusProvide, IsFriendly. | abgeleitet |
| ModifyShadowstridePvE(ref ActionSetting) | Settings of the action ShadowstridePvE: sets UnlockedByQuestID, SpecialType. | abgeleitet |
| ModifyShadowWallPvE(ref ActionSetting) | Settings of the action ShadowWallPvE: sets StatusProvide, IsFriendly. | abgeleitet |
| ModifySouleaterPvE(ref ActionSetting) | Settings of the action SouleaterPvE: sets ComboIds. | abgeleitet |
| ModifyStalwartSoulPvE(ref ActionSetting) | Settings of the action StalwartSoulPvE: sets ActionCheck, CapOnlyWhileSpent(ref setting, static () =\> BloodIsSpent), ComboIds, CreateConfig. | abgeleitet |
| ModifySyphonStrikePvE(ref ActionSetting) | Settings of the action SyphonStrikePvE: sets ComboIds. | abgeleitet |
| ModifyTheBlackestNightPvE(ref ActionSetting) | Settings of the action TheBlackestNightPvE: sets TargetStatusProvide, StatusFromSelf, UnlockedByQuestID, IsFriendly. | abgeleitet |
| ModifyTorcleaverPvE(ref ActionSetting) | Settings of the action TorcleaverPvE: sets ActionCheck, MPOverride, ComboIds. | abgeleitet |
| ModifyTorcleaverPvP(ref ActionSetting) | Settings of the action TorcleaverPvP: sets ActionCheck, MPOverride. | abgeleitet |
| ModifyUnleashPvE(ref ActionSetting) | Settings of the action UnleashPvE: sets CreateConfig. | abgeleitet |
| ModifyUnmendPvE(ref ActionSetting) | Settings of the action UnmendPvE: sets ActionCheck. | abgeleitet |
| NoRoomForAreaCombo | True when a Delirium stack would be lost if another GCD went in between: the time left of either Delirium is no longer than its stacks need, one GCD each. False while stacks stand with time to spare. | beschrieben |
| ProvokeGCD(out IAction?) | Offers Unmend on an enemy that attacks a party member who is no tank, while Provoke does not come back within this GCD, and returns whether it can be used. | beschrieben |
| SaltAndDarknessPvPReady | = Service.GetAdjustedActionId(ActionID.SaltedEarthPvP) == ActionID.SaltAndDarknessPvP | abgeleitet |
| SaltedEarthDraws | Salted Earth draws in who stands within its radius: one enemy there is enough, he need not be in melee reach already. | 1× bestätigt |
| ScarletDeliriumPvPReady | = Service.GetAdjustedActionId(ActionID.SouleaterPvP) == ActionID.ScarletDeliriumPvP | abgeleitet |
| ScarletDeliriumReady | = Service.GetAdjustedActionId(ActionID.BloodspillerPvE) == ActionID.ScarletDeliriumPvE | abgeleitet |
| ShadowTime | = ShadowTimeRemainingRaw - DataCenter.DefaultGCDRemain | abgeleitet |
| ShadowTimeEndAfter(float) | = ShadowTimeRemainingRaw \<= time | abgeleitet |
| ShadowTimeEndAfterGCD(uint, float) | = ShadowTimeEndAfter(GCDTime(gctCount, offset)) | abgeleitet |
| ShadowTimeRemainingRaw | = JobGauge.ShadowTimeRemaining / 1000f | abgeleitet |
| TankStance | = GritPvE | abgeleitet |
| TorcleaverPvPReady | = Service.GetAdjustedActionId(ActionID.SouleaterPvP) == ActionID.TorcleaverPvP | abgeleitet |
| TorcleaverReady | = Service.GetAdjustedActionId(ActionID.BloodspillerPvE) == ActionID.TorcleaverPvE | abgeleitet |
