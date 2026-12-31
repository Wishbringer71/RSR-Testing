# Rotations.Tank.DarkKnight

<!-- Written by function_docs.py; changes here are overwritten. -->

Basisklasse des Jobs Dark Knight mit seinen Aktionen und die Rotationen für ihn.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

## ChurinDRK

Rotation "ChurinDRK". (abgeleitet)

[ChurinDRK.cs](../../RotationSolver/Rotations/Tank/DarkKnight/ChurinDRK.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AttackAbility(IAction, out IAction?) | Asks in this order: TryUseSaltedEarth(), TryUseShadowbringer(), TryUseEdgeOfShadow(), base.AttackAbility(). | abgeleitet |
| CanBurst | = MergedStatus.HasFlag(AutoStatus.Burst) && LivingShadowPvE.IsEnabled | abgeleitet |
| CountDownAction(float) | Returns the countdown action: the potion first; without Facepull The Blackest Night from 3 s if the stance is on, then Unmend beyond 3 yalms or Hard Slash within; with Facepull Shadowstride, then Hard Slash. Otherwise the base countdown. | beschrieben |
| CurrentParty | Holds a list of party members. Setting it stores the given list, then refills that same list from the live party if the two differ, with the player alone as the last resort. Nothing in the plugin uses it. | beschrieben |
| DefenseAreaAbility(IAction, out IAction?) | Asks in this order: DarkMissionaryPvE, ReprisalPvE, TheBlackestNightPvE, base.DefenseAreaAbility(). | abgeleitet |
| DefenseSingleAbility(IAction, out IAction?) | Asks in this order: OblationPvE, TheBlackestNightPvE, DarkMindPvE, ShadowWallPvE, ShadowedVigilPvE, RampartPvE, ReprisalPvE, base.DefenseSingleAbility(). | abgeleitet |
| DisplayRotationStatus() | Draws the status tab: Disesteem, burst and odd-minute window, potion state, combo and Delirium stacks, seconds until the next planned potion and whether this is high-end content. | beschrieben |
| EmergencyAbility(IAction, out IAction?) | Asks in this order: TryUseLivingShadow(), TryUseDelirium(), TryUseCarveAndSpit(), base.EmergencyAbility(). | abgeleitet |
| FirstPotionTiming | First custom potion time in seconds of combat; 0 means the opener potion. Setting it rebuilds the timing list of the shared potion manager, which only the Custom strategy reads. | beschrieben |
| GeneralGCD(out IAction?) | Asks in this order: TryUseDisesteem(), TryUseBlood(), TryUseDeliriumCombo(), TryUseFiller(), base.GeneralGCD(). | abgeleitet |
| HasDisesteem | = StatusHelper.PlayerHasStatus(true, StatusID.Scorn) | abgeleitet |
| InBurstWindow | = LivingShadowPvE.EnoughLevel && ShadowTime is \> 2.5f and \<= 20f \|\| !LivingShadowPvE.EnoughLevel \|\| HasBuffs | abgeleitet |
| InOddWindow(IBaseAction) | = action.Cooldown.IsCoolingDown && action.Cooldown.ElapsedAfter(30f) && !action.Cooldown.ElapsedAfter(90f) | abgeleitet |
| IsMedicated | = StatusHelper.PlayerHasStatus(true, StatusID.Medicated) && !StatusHelper.PlayerWillStatusEnd(0, true, StatusID.Medicated) | abgeleitet |
| MoveForwardAbility(IAction, out IAction?) | Asks in this order: ShadowstridePvE, base.MoveForwardAbility(). | abgeleitet |
| NoCombo | = !IsLastGCD(ActionID.HardSlashPvE, ActionID.SyphonStrikePvE) | abgeleitet |
| OpenerPotionTime | Seconds before the pull for the opener potion, kept in the shared potion manager. At 0 the potion goes within the first 5 GCDs of the fight instead, before Darkside is up. | beschrieben |
| PotionUsageEnabled | { get =\> \_churinPotions.Enabled; set =\> \_churinPotions.Enabled = value; } | abgeleitet |
| PotionUsagePresets | { get =\> \_churinPotions.Strategy; set =\> \_churinPotions.Strategy = value; } | abgeleitet |
| SecondPotionTiming | Second custom potion time in seconds of combat; 0 is treated as an opener potion. Setting it rebuilds the timing list of the shared potion manager, which only the Custom strategy reads. | beschrieben |
| ShouldUseBlood(BloodStrategy, IBattleChara?) | Decides whether Bloodspiller or Quietus may go now. Automatic wants a target in melee range, Darkside, no open combo, and Delirium far off, party buffs or nearly full Blood; Conserve only the buffs or full Blood, Asap only enough Blood. | beschrieben |
| ShouldUseMp(MpStrategy) | Decides whether MP may be spent now on Edge or Flood of Darkness, and in this rotation also on The Blackest Night. Optimal goes by MP, Delirium and burst window, the others by a fixed amount. Always false below Flood of Shadow's level. | beschrieben |
| ThirdPotionTiming | Third custom potion time in seconds of combat; 0 is treated as an opener potion. Setting it rebuilds the timing list of the shared potion manager, which only the Custom strategy reads. | beschrieben |
| TryUseBlood(out IAction?) | Asks in this order: QuietusPvE, BloodspillerPvE, QuietusPvE, BloodspillerPvE, QuietusPvE, BloodspillerPvE, QuietusPvE. | abgeleitet |
| TryUseCarveAndSpit(out IAction?) | Asks in this order: AbyssalDrainPvE, CarveAndSpitPvE. | abgeleitet |
| TryUseDelirium(out IAction?) | Asks in this order: BloodWeaponPvE, DeliriumPvE. | abgeleitet |
| TryUseDeliriumCombo(out IAction?) | Asks in this order: BloodspillerPvE, ImpalementPvE, TorcleaverPvE, ComeuppancePvE, ScarletDeliriumPvE, ImpalementPvE, TorcleaverPvE, ComeuppancePvE, ScarletDeliriumPvE. | abgeleitet |
| TryUseDisesteem(out IAction?) | Asks in this order: DisesteemPvE. | abgeleitet |
| TryUseEdgeOfShadow(out IAction?) | Asks in this order: FloodOfDarknessPvE, EdgeOfDarknessPvE. | abgeleitet |
| TryUseFiller(out IAction?) | Asks in this order: StalwartSoulPvE, UnleashPvE, SouleaterPvE, SyphonStrikePvE, HardSlashPvE, UnmendPvE. | abgeleitet |
| TryUseLivingShadow(out IAction?) | Asks in this order: LivingShadowPvE. | abgeleitet |
| TryUseSaltedEarth(out IAction?) | Asks in this order: SaltAndDarknessPvE, SaltedEarthPvE. | abgeleitet |
| TryUseShadowbringer(out IAction?) | Asks in this order: ShadowbringerPvE. | abgeleitet |
| UpdateCustomTimings() | \_churinPotions.CustomTimings = new Potions.CustomTimingsData { Timings = \[FirstPotionTiming, SecondPotionTiming, ThirdPotionTiming\] }; | abgeleitet |

## ChurinDRK.BloodStrategy

One of Automatic, Asap, Conserve, OnlyBloodspiller, OnlyQuietus. (abgeleitet)

[ChurinDRK.cs](../../RotationSolver/Rotations/Tank/DarkKnight/ChurinDRK.cs)

## ChurinDRK.ChurinDRKPotions

DRK-specific potion manager that extends base potion logic with job-specific conditions. (1× bestätigt)

[ChurinDRK.cs](../../RotationSolver/Rotations/Tank/DarkKnight/ChurinDRK.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| IsConditionMet() | As Potions.IsConditionMet: Validates current game state conditions for potion usage True if conditions are met for potion usage  | abgeleitet |
| IsTimingValid(float) | As Potions.IsTimingValid: Checks if the given timing is valid for potion usage at the current combat time.  | abgeleitet |
| NextPotionTime | Returns the seconds until the next planned potion of the chosen strategy, opener excluded. 0 means none: potions are off or all planned times have passed. | beschrieben |

## ChurinDRK.MpStrategy

Player option for when MP goes into Edge or Flood of Darkness: by burst timing, at a fixed MP amount, only near the cap, or whenever affordable. ShouldUseMp reads it, and it also gates The Blackest Night. (beschrieben)

[ChurinDRK.cs](../../RotationSolver/Rotations/Tank/DarkKnight/ChurinDRK.cs)

## DarkKnightRotation

Is the base class of the Dark Knight rotations: job gauge, stacks and statuses, the settings of every Dark Knight action in PvE and PvP, the tank rules for enmity and pick-up, and the debug display. (beschrieben)

[DarkKnightRotation.PvP.cs](../../RotationSolver/Rotations/Tank/DarkKnight/DarkKnightRotation.PvP.cs) · [DarkKnightRotation.TankEnmity.cs](../../RotationSolver/Rotations/Tank/DarkKnight/DarkKnightRotation.TankEnmity.cs) · [DarkKnightRotation.TankPickUp.cs](../../RotationSolver/Rotations/Tank/DarkKnight/DarkKnightRotation.TankPickUp.cs) · [DarkKnightRotation.cs](../../RotationSolver/Rotations/Tank/DarkKnight/DarkKnightRotation.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AreaCombo(out IAction?) | Asks in this order: StalwartSoulPvE, UnleashPvE. | abgeleitet |
| AreaComboPays | = HoldsForOthersOrOutdamages(UnleashPvE, StalwartSoulPvE, HardSlashPvE, SyphonStrikePvE, SouleaterPvE) | abgeleitet |
| Blood | = JobGauge.Blood | abgeleitet |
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
| EmergencyAbility(IAction, out IAction?) | Asks in this order: LivingDeadPvE, base.EmergencyAbility(). | abgeleitet |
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
| ModifyStalwartSoulPvE(ref ActionSetting) | Settings of the action StalwartSoulPvE: sets ActionCheck, ComboIds, CreateConfig. | abgeleitet |
| ModifySyphonStrikePvE(ref ActionSetting) | Settings of the action SyphonStrikePvE: sets ComboIds. | abgeleitet |
| ModifyTheBlackestNightPvE(ref ActionSetting) | Settings of the action TheBlackestNightPvE: sets TargetStatusProvide, UnlockedByQuestID, IsFriendly. | abgeleitet |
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

## DRK_DefaultPvP

Rotation "Default PVP". (abgeleitet)

[DRK_Default.PVP.cs](../../RotationSolver/Rotations/Tank/DarkKnight/DRK_Default.PVP.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AttackAbility(IAction, out IAction?) | Asks in this order: RampagePvP, FullSwingPvP, SaltedEarthPvP, PlungePvP, ShadowbringerPvP, SaltAndDarknessPvP, base.AttackAbility(). | abgeleitet |
| DefenseSingleAbility(IAction, out IAction?) | Asks in this order: RampartPvP, TheBlackestNightPvP, base.DefenseSingleAbility(). | abgeleitet |
| EmergencyAbility(IAction, out IAction?) | Asks in this order: TheBlackestNightPvP, base.EmergencyAbility(). | abgeleitet |
| GeneralGCD(out IAction?) | Asks in this order: DisesteemPvP, ImpalementPays(), TorcleaverPvP, ComeuppancePvP, ScarletDeliriumPvP, SouleaterPvP, SyphonStrikePvP, HardSlashPvP, base.GeneralGCD(). | abgeleitet |

## DRK_Reborn

Rotation "Reborn". (abgeleitet)

[DRK_Reborn.BlackestNight.cs](../../RotationSolver/Rotations/Tank/DarkKnight/DRK_Reborn.BlackestNight.cs) · [DRK_Reborn.HealTarget.cs](../../RotationSolver/Rotations/Tank/DarkKnight/DRK_Reborn.HealTarget.cs) · [DRK_Reborn.TankProtection.cs](../../RotationSolver/Rotations/Tank/DarkKnight/DRK_Reborn.TankProtection.cs) · [DRK_Reborn.Universal.cs](../../RotationSolver/Rotations/Tank/DarkKnight/DRK_Reborn.Universal.cs) · [DRK_Reborn.cs](../../RotationSolver/Rotations/Tank/DarkKnight/DRK_Reborn.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AreaStunBeingCastOnPack(int) | A party member casting an action that stuns in a radius around them (A560: a cast time, an effect radius, not aimed at a spot, and "Stun Duration" in its text - today Holy and Holy III; Occult Falcon is instant and aimed at a spot, so its … | 1× bestätigt |
| AttackAbility(IAction, out IAction?) | Asks in this order: DeliriumPvE, BloodWeaponPvE, LivingShadowPvE, EdgeOrFlood(), base.AttackAbility(), EdgeOrFlood(), SaltedEarthPvE, ShadowbringerPvE, AbyssalDrainPvE, CarveAndSpitPvE, ShadowbringerPvE, SaltAndDarknessPvE … | abgeleitet |
| BarrierAnswersDanger() | Against a tankbuster, and with the low-health strategy in an emergency. It takes more than any lesser mitigation, so it goes ahead of them. | 1× bestätigt |
| BarrierBreaksInPull | The barrier on a pull that breaks it: enough enemies, no own mitigation beside it, no stun that stops the stream and no Slow that thins it, and by the measured stream the break itself. | 1× bestätigt |
| BarrierPaysInOpener | True when The Blackest Night in the countdown pays: the tank stance is on, so the boss strikes the player, and this boss is not recorded as one whose opening blows stayed too weak to break the barrier. | beschrieben |
| BarrierThatPaysForItself | Not beside the plan while a tankbuster is aimed at another member the help would shield: the plan holds the player through his hit without the barrier, and nothing says so of the other (concept 10, "Neben dem Plan geht die Barriere"). | 1× bestätigt |
| BarrierWaitsToBeSpent(bool) | Returns whether damage mitigation should wait so that a barrier of The Blackest Night breaks: a pack strikes its bearer, a healer lives, no boss or tankbuster is there and he is above HealthForDyingTanks. | beschrieben |
| BurstMedicineWindow | = Presses(LivingShadowPvE) ? InTwoMIsBurst : HasDelirium \|\| StatusHelper.PlayerHasStatus(true, StatusID.BloodWeapon) | abgeleitet |
| CanHealSingleAbility | Indicates whether the Dark Knight can heal using a single ability. | 1× bestätigt |
| CanUseOnLowestBelow(IBaseAction, float, bool, out IAction?) | "Use ... | 1× bestätigt |
| CheckDarkSide | True when Edge or Flood of Darkness may be spent now: Darkside ends within three GCDs and the MP for The Blackest Night stays, Dark Arts is held in the burst or under the barrier, the burst's other weaves are spent and that MP stays, or … | beschrieben |
| CountDownAction(float) | Returns the countdown action: Provoke when its option and the tank stance are on, the burst medicine in the last second, The Blackest Night on the player where it pays, then Unmend or Shadowstride by the opener option. | beschrieben |
| DarksideOrMpRunsOut | The two reasons to spend MP in the first GCDs of a fight as well, where the other weaves wait for the opener's buffs. | 1× bestätigt |
| DefenseAreaAbility(IAction, out IAction?) | Asks in this order: CanUseOnLowestBelow(), DarkMissionaryPvE, ReprisalPvE, OblationPvE, base.DefenseAreaAbility(). | abgeleitet |
| DefenseSingleAbility(IAction, out IAction?) | Asks in this order: HelpForTankbusterTarget(), BigMitigationForTankbuster(), TheBlackestNightPvE, OblationPvE, ArmsLengthPvE, TheBlackestNightPvE, DarkMindPvE, StaggeredBigMitigation(), ReprisalPvE, HelpForTankbusterTarget() … | abgeleitet |
| EdgeKeepsBlackestNightMp | "Keep at least 3000 MP" keeps what The Blackest Night costs: Edge or Flood spends only what lies above it, both costs read from the game. | 1× bestätigt |
| EdgeOrFlood(out IAction?) | Flood of Darkness, or Flood of Shadow where it has replaced it, only where it deals at least Edge on the enemies it reaches - from 3 at patch 7.5 (concept 02, "Ausgaben in der Fläche erst, wo sie mindestens so viel bringen"; A473). | 1× bestätigt |
| EmergencyAbility(IAction, out IAction?) | Offers Edge or Flood of Darkness in the first three GCDs of the fight right after Unmend or Hard Slash, otherwise what the base rotation offers. | beschrieben |
| GeneralGCD(out IAction?) | Asks in this order: SouleaterPvE, SyphonStrikePvE, HardSlashPvE, DisesteemPvE, ImpalementPvE, QuietusPvE, TorcleaverPvE, ComeuppancePvE, ScarletDeliriumPvE, BloodspillerPvE, StalwartSoulPvE, UnleashPvE, SouleaterPvE, SyphonStrikePvE … | abgeleitet |
| GroupStunRunning() | Whether an area stun is currently keeping the damage stream down, or the next one of a chain is visibly on its way. | 1× bestätigt |
| HasOwnArmsLengthPullRule | = true | abgeleitet |
| HealSingleAbility(IAction, out IAction?) | Asks in this order: base.HealSingleAbility(). | abgeleitet |
| HelpForTankbusterTarget(out IAction?) | On another member a tankbuster is aimed at, after his own defence and the barrier on himself (concept 09, "Hilfe für das Ziel eines Tankbusters"). | 1× bestätigt |
| HoldMitigationForBarrier(bool, bool) | Hold a damage mitigation because a barrier is waiting to be spent - group pulls only. | 1× bestätigt |
| InTwoMIsBurst | Determines if currently in a burst phase based on cooldowns of key abilities. | 1× bestätigt |
| IsGroupStun(int, int) | = stunned \>= 2 && stunned \* 2 \>= inRange | abgeleitet |
| MoveForwardAbility(IAction, out IAction?) | Asks in this order: ShadowstridePvE, base.MoveForwardAbility(). | abgeleitet |
| MpOverflowsNextGcd | The most one GCD brings is 1400 MP: 600 from Syphon Strike or Stalwart Soul, 600 from a stack of Blood Weapon, 200 from the natural recovery (measured, 12./13.12.2026; the tooltips state no figure). | 1× bestätigt |
| OwnLesserMitigationRuns | The Oblation, Dark Mind, Dark Missionary or Reprisal of the player himself: each lowers the stream that has to break the barrier. Another tank's Reprisal does not count; when it goes is not his to say, and the measured stream has it. | 1× bestätigt |
| PackStrikes(IBattleChara) | Whether as many enemies in the player's reach as make a pull attack the member. | 1× bestätigt |
| ReadOpening(float) | Once per fight, when the seconds a countdown barrier would have covered are over: what the enemies took from the player, with what barriers took. | 1× bestätigt |
| ShouldUseArmsLengthOnPull() | Whether Arm's Length is worth spending on the pull rather than kept for a knockback. | 1× bestätigt |
| StreamWouldBreakBarrier() | The barrier breaks, and grants Dark Arts, only when it absorbs its share of maximum HP within its duration (effect text: 25 % in 7 s). | 1× bestätigt |
| StunsAroundCaster(Lumina.Excel.Sheets.Action) | Returns whether an action has a cast time, stuns by its text and hits an area not aimed at a spot on the ground, as Holy does; remembered per action id. | beschrieben |
| UpdateInfo() | Follows each frame the player's Blackest Night and writes a trace line when it ends in combat, broken or not. Also reads the fight's opening blows, which records or clears the boss as too weak for a countdown barrier. | beschrieben |
| UseBlood | True when Bloodspiller or Quietus may spend Blood now: below Delirium's level, under Delirium, inside the burst, when the Blood would not fit into the next Delirium, or when saving it for Delirium would lose it. | beschrieben |
| WaitsForOwnMitigation | In a pull the barrier stands alone. A big mitigation holds it for its whole duration, a lesser one while nobody is in danger and a healer carries the stream; otherwise the barrier goes at once (concept 10, "Keine eigene Minderung", A1627). | 1× bestätigt |

## DRK_Reborn.BlackestNightStrategy

One of WheneverDefensesOpen, TankbusterOrHeavyPull, TankbusterHeavyPullOrLowHealth. (abgeleitet)

[DRK_Reborn.TankProtection.cs](../../RotationSolver/Rotations/Tank/DarkKnight/DRK_Reborn.TankProtection.cs)

## DRK_Reborn.OpenerActionStrategy

One of Unmend, Shadowstride. (abgeleitet)

[DRK_Reborn.cs](../../RotationSolver/Rotations/Tank/DarkKnight/DRK_Reborn.cs)
