# Rotations.Tank.Warrior

<!-- Written by function_docs.py; changes here are overwritten. -->

Basisklasse des Jobs Warrior mit seinen Aktionen und die Rotationen für ihn.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

## WAR_DefaultPvP

Rotation "Default PVP". (abgeleitet)

[WAR_Default.PVP.cs](../../RotationSolver/Rotations/Tank/Warrior/WAR_Default.PVP.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AttackAbility(IAction, out IAction?) | Asks in this order: BloodwhettingPvP, PrimalWrathPvP, RampagePvP, FullSwingPvP, BlotaPvP, OnslaughtPvP, OrogenyPvP, base.AttackAbility(). | abgeleitet |
| DefenseSingleAbility(IAction, out IAction?) | Asks in this order: RampartPvP, BloodwhettingPvP, base.DefenseSingleAbility(). | abgeleitet |
| GeneralGCD(out IAction?) | Asks in this order: InnerChaosPvP, PrimalRuinationPvP, PrimalRendPvP, ChaoticCyclonePvP, FellCleavePvP, StormsPathPvP, MaimPvP, HeavySwingPvP, base.GeneralGCD(). | abgeleitet |

## WAR_Reborn

Rotation "Reborn". (abgeleitet)

[WAR_Reborn.Protective.cs](../../RotationSolver/Rotations/Tank/Warrior/WAR_Reborn.Protective.cs) · [WAR_Reborn.TankProtection.cs](../../RotationSolver/Rotations/Tank/Warrior/WAR_Reborn.TankProtection.cs) · [WAR_Reborn.Universal.cs](../../RotationSolver/Rotations/Tank/Warrior/WAR_Reborn.Universal.cs) · [WAR_Reborn.cs](../../RotationSolver/Rotations/Tank/Warrior/WAR_Reborn.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AttackAbility(IAction, out IAction?) | Asks in this order: InfuriatePvE, InnerReleasePvE, BerserkPvE, InfuriatePvE, OrogenyPvE, UpheavalPvE, PrimalWrathPvE, OnslaughtPvE, MoveForwardAbility(), base.AttackAbility(). | abgeleitet |
| BloodwhettingForDefense | Whether the single-target defence casts Bloodwhetting (Raw Intuition before level 82): the one condition, read by that path and by the Nascent Flash hold, so the two cannot disagree (A226). | 1× bestätigt |
| BloodwhettingOrRawIntuition(out IAction?) | Asks in this order: BloodwhettingPvE, RawIntuitionPvE. | abgeleitet |
| BurstMedicineWindow | = StatusHelper.PlayerHasStatus(true, StatusID.PrimalRendReady, StatusID.InnerRelease, StatusID.Berserk) | abgeleitet |
| CountDownAction(float) | Returns Tomahawk at the very end of the countdown, otherwise the base choice. remainTime is in seconds. | beschrieben |
| DefenseAreaAbility(IAction, out IAction?) | Asks in this order: base.DefenseAreaAbility(), ShakeItOffPvE, ReprisalPvE, base.DefenseAreaAbility(). | abgeleitet |
| DefenseSingleAbility(IAction, out IAction?) | Asks in this order: NascentFlashForOther(), BigMitigationForTankbuster(), ArmsLengthPvE, RawIntuitionPvE, ThrillOfBattlePvE, StaggeredBigMitigation(), ReprisalPvE, NascentFlashForOther(), base.DefenseSingleAbility(). | abgeleitet |
| GeneralAbility(IAction, out IAction?) | Asks in this order: BloodwhettingOrRawIntuition(), base.GeneralAbility(). | abgeleitet |
| GeneralGCD(out IAction?) | Asks in this order: ChaoticCyclonePvE, InnerChaosPvE, DecimatePvE, SteelCyclonePvE, FellCleavePvE, InnerBeastPvE, PrimalRendPvE, PrimalRuinationPvE, DecimatePvE, FellCleavePvE, SteelCyclonePvE, InnerBeastPvE, MythrilTempestPvE … | abgeleitet |
| HasOwnArmsLengthPullRule | = true | abgeleitet |
| HealSingleAbility(IAction, out IAction?) | Asks in this order: ShakeItOffPvE, NascentFlashCanUse(), base.HealSingleAbility(). | abgeleitet |
| HoldShakeItOffForTankbuster() | Returns whether Shake It Off waits at a raidwide: while the tankbuster plan needs a mitigation it dispels, while Damnation or Vengeance runs for a tankbuster that lands before it ends, or in a pull without a boss while such a mitigation … | beschrieben |
| HoldShakeItOffInHeal() | Whether Shake It Off waits in the single-target heal: a party tool spent for one member below the heal threshold (concept 09, "Krieger: die übrige Abwehr", rule 6). | 1× bestätigt |
| IsBurstStatus | = !StatusHelper.PlayerWillStatusEndGCD(0, 0, false, StatusID.InnerStrength) | abgeleitet |
| NascentFlashCanUse(out IAction?, bool, bool) | Picks a party member under the Nascent Flash threshold: by the lowest HP%, optionally healers only, or by the heal target order (concept 07). | 1× bestätigt |
| NascentFlashForOther(out IAction?) | Nascent Flash on another member a tankbuster is aimed at, after his own defence and Bloodwhetting, with which it shares the cooldown (concept 09, "Hilfe für das Ziel eines Tankbusters"). The Balance: "Most often on the co-tank". | 1× bestätigt |
| NascentFlashForTankbuster(out IAction?) | Nascent Flash on another member a tankbuster is aimed at: while he needs Bloodwhetting himself, only on a member who wins the triage, as for the heal path. | 1× bestätigt |
| NeedsBloodwhettingHimself() | Whether the warrior needs Bloodwhetting himself, which Nascent Flash on someone else would put on its shared cooldown (concept 09, "Krieger: Urimpuls für sich oder Urflackern für andere"). | 1× bestätigt |
| ProtectiveAbility(IAction, out IAction?) | The own healing below its thresholds, ahead of the burst's attack abilities (concept 03, "Schutz und Eigenheilung nach eigener Schwelle gehen vor den Schaden"). | 1× bestätigt |
| ShakeItOffTakesNeeded() | Whether Shake It Off would dispel what the tankbuster plan cannot do without - Damnation, Vengeance, Bloodwhetting, Raw Intuition or Thrill of Battle, standing or pressed and still on its way (concept 09, K1). | 1× bestätigt |

## WAR_Reborn.NascentFlashTargetStrategy

One of LowestHP, HealerFirst, HealerOnly, ByDanger. (abgeleitet)

[WAR_Reborn.cs](../../RotationSolver/Rotations/Tank/Warrior/WAR_Reborn.cs)

## WarriorRotation

Base class of all Warrior rotations: Beast Gauge, Inner Release stacks, ready checks, Holmgang as invulnerability, and the settings of every PvE and PvP action of the job. (beschrieben)

[WarriorRotation.TankEnmity.cs](../../RotationSolver/Rotations/Tank/Warrior/WarriorRotation.TankEnmity.cs) · [WarriorRotation.TankPickUp.cs](../../RotationSolver/Rotations/Tank/Warrior/WarriorRotation.TankPickUp.cs) · [WarriorRotation.cs](../../RotationSolver/Rotations/Tank/Warrior/WarriorRotation.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AreaCombo(out IAction?) | Asks in this order: MythrilTempestPvE, OverpowerPvE. | abgeleitet |
| AreaComboPays | = HoldsForOthersOrOutdamages(OverpowerPvE, MythrilTempestPvE, HeavySwingPvE, MaimPvE, StormsPathPvE) | abgeleitet |
| BeastGauge | = JobGauge.BeastGauge | abgeleitet |
| BerserkStacks | Holds the remaining amount of Berserk stacks | 1× bestätigt |
| ChaoticCyclonePvEReady | = Service.GetAdjustedActionId(ActionID.DecimatePvE) == ActionID.ChaoticCyclonePvE | abgeleitet |
| DisplayBaseStatus() | Draws the Warrior's debug lines: Inner Release and Berserk stacks, Beast Gauge, Onslaught charges and which follow-up actions are ready. | beschrieben |
| EmergencyAbility(IAction, out IAction?) | Asks in this order: HolmgangPvE, base.EmergencyAbility(). | abgeleitet |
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
| ModifyStormsPathPvE(ref ActionSetting) | Settings of the action StormsPathPvE: sets ActionCheck, ComboIds. | abgeleitet |
| ModifyThrillOfBattlePvE(ref ActionSetting) | Settings of the action ThrillOfBattlePvE: sets StatusProvide, UnlockedByQuestID, IsFriendly. | abgeleitet |
| ModifyTomahawkPvE(ref ActionSetting) | Settings of the action TomahawkPvE: sets SpecialType, UnlockedByQuestID. | abgeleitet |
| ModifyUpheavalPvE(ref ActionSetting) | Settings of the action UpheavalPvE: sets StatusNeed. | abgeleitet |
| ModifyVengeancePvE(ref ActionSetting) | Settings of the action VengeancePvE: sets StatusProvide, IsFriendly. | abgeleitet |
| MoveForwardAbility(IAction, out IAction?) | Asks in this order: OnslaughtPvE, base.MoveForwardAbility(). | abgeleitet |
| MoveForwardGCD(out IAction?) | Asks in this order: PrimalRendPvE, base.MoveForwardGCD(). | abgeleitet |
| NoRoomForAreaCombo | True when a stack of Inner Release or Berserk would be lost if another GCD went in between: the time left is no longer than its stacks need, one GCD each. False while stacks stand with time to spare. | beschrieben |
| OnslaughtMax | = EnhancedOnslaughtTrait.EnoughLevel ? (byte)3 : (byte)2 | abgeleitet |
| PrimalRuinationPvEReady | = Service.GetAdjustedActionId(ActionID.PrimalRendPvE) == ActionID.PrimalRuinationPvE | abgeleitet |
| PrimalWrathPvEReady | = Service.GetAdjustedActionId(ActionID.InnerReleasePvE) == ActionID.PrimalWrathPvE | abgeleitet |
| ProvokeGCD(out IAction?) | Offers Tomahawk on an enemy that attacks a member who is no tank while Provoke does not come back within this GCD. False without the tank stance, in PvP, without an enemy to provoke, or where the area combo fetches that enemy. | beschrieben |
| TankStance | = DefiancePvE | abgeleitet |
