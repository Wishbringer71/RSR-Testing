# Rotations.Tank.Gunbreaker

<!-- Written by function_docs.py; changes here are overwritten. -->

Basisklasse des Jobs Gunbreaker mit seinen Aktionen und die Rotationen für ihn.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

## GNB_DefaultPvP

Rotation "Default PVP". (abgeleitet)

[GNB_Default.PVP.cs](../../RotationSolver/Rotations/Tank/Gunbreaker/GNB_Default.PVP.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AttackAbility(IAction, out IAction?) | Asks in this order: RoughDividePays(), BlastingZonePvP, RampagePvP, FullSwingPvP, EyeGougePvP, AbdomenTearPvP, JugularRipPvP, HypervelocityPvP, FatedBrandPvP, base.AttackAbility(). | abgeleitet |
| DefenseSingleAbility(IAction, out IAction?) | Asks in this order: HeartOfCorundumPvP, RampartPvP, base.DefenseSingleAbility(). | abgeleitet |
| EmergencyAbility(IAction, out IAction?) | Asks in this order: HeartOfCorundumPvP, base.EmergencyAbility(). | abgeleitet |
| GeneralGCD(out IAction?) | Asks in this order: SavageClawPvP, WickedTalonPvP, GnashingFangPvP, FatedCirclePvP, BurstStrikePvP, SolidBarrelPvP, BrutalShellPvP, KeenEdgePvP, base.GeneralGCD(). | abgeleitet |
| ReadyToRock() | Returns true while a stronger PvP follow-up is waiting (Savage Claw, Wicked Talon or Hypervelocity), so that Burst Strike and the basic combo hold. | beschrieben |
| ReadyToRoll() | Returns true while a PvP Continuation ability of the gnashing combo or Fated Circle is waiting, so that the gnashing combo and Fated Circle hold until it is spent. | beschrieben |

## GNB_Reborn

Rotation "Reborn". (abgeleitet)

[GNB_Reborn.HealTarget.cs](../../RotationSolver/Rotations/Tank/Gunbreaker/GNB_Reborn.HealTarget.cs) · [GNB_Reborn.Universal.cs](../../RotationSolver/Rotations/Tank/Gunbreaker/GNB_Reborn.Universal.cs) · [GNB_Reborn.cs](../../RotationSolver/Rotations/Tank/Gunbreaker/GNB_Reborn.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AttackAbility(IAction, out IAction?) | Asks in this order: NoMercyPvE, DemonSlicePvE, BloodfestPvE, base.AttackAbility(), DangerZonePvE, BowShockPvE, DemonSlicePvE, BlastingZonePvE, base.AttackAbility(). | abgeleitet |
| BurstMedicineWindow | = HasNoMercy | abgeleitet |
| CartridgeSpender(int, out IAction?) | A cartridge on Fated Circle where its own count of enemies is met (2 by default, the reference's too), otherwise on Burst Strike: the same spend, one hit on everybody around instead of a bigger one on the target. | 1× bestätigt |
| ChainOutdamagesAreaCombo(int) | The Gnashing Fang chain with its continuations once learned, for the count of enemies below Fated Circle. | 1× bestätigt |
| CountDownAction(float) | Returns Lightning Shot at the very end of the countdown, the burst medicine shortly before that, otherwise the base choice. remainTime is in seconds. | beschrieben |
| DefenseAreaAbility(IAction, out IAction?) | Asks in this order: base.DefenseAreaAbility(), HeartOfLightPvE, ReprisalPvE, base.DefenseAreaAbility(). | abgeleitet |
| DefenseSingleAbility(IAction, out IAction?) | Asks in this order: base.DefenseSingleAbility(), HelpTankbusterTarget(), BigMitigationForTankbuster(), ArmsLengthPvE, CamouflagePvE, HeartOfCorundumPvE, HeartOfStonePvE, HeartOfCorundumPvE, HeartOfStonePvE, heart, HeartForCriticalMember() … | abgeleitet |
| EmergencyAbility(IAction, out IAction?) | Asks in this order: JugularRipPvE, AbdomenTearPvE, EyeGougePvE, HypervelocityPvE, FatedBrandPvE, base.EmergencyAbility(). | abgeleitet |
| EnemiesAroundMe() | Returns the enemies around the gunbreaker, where Fated Circle and the Demon Slice combo strike, counted by Demon Slice's own target selection, so an empty gauge does not matter. | beschrieben |
| GeneralGCD(out IAction?) | Asks in this order: SonicBreakPvE, ReignOfBeastsPvE, CartridgeSpender(), LionHeartPvE, NobleBloodPvE, LionHeartPvE, NobleBloodPvE, ReignOfBeastsPvE, GnashingFangPvE, DoubleDownPvE, SonicBreakPvE, GnashingFangPvE, SavageClawPvE … | abgeleitet |
| GnashingFangStartsIn(int) | The reference's count once Fated Circle is learned, before that by the damage of both. | 1× bestätigt |
| HasOwnArmsLengthPullRule | = true | abgeleitet |
| HealSingleAbility(IAction, out IAction?) | Asks in this order: base.HealSingleAbility(), HeartForCriticalMember(), AuroraPvE, base.HealSingleAbility(). | abgeleitet |
| HeartForCriticalMember(out IAction?) | Heart of Corundum as a heal: below half health Catharsis of Corundum restores HP at once, so a member in the critical class gets it without a tankbuster, under "Full target usage" alone. | 1× bestätigt |
| MoveForwardAbility(IAction, out IAction?) | Asks in this order: TrajectoryPvE, base.MoveForwardAbility(). | abgeleitet |
| OutdamagesAreaCombo(int, ActionID) | = OutdamagesAreaCombo(pack, 0f, single) | abgeleitet |
| OutdamagesAreaCombo(int, float, ReadOnlySpan\<ActionID\>) | Whether these GCDs on one enemy, with what their follow-ups add, deal more than as many GCDs of the Demon Slice combo on the pack, by the tooltips of the running patch; true where a text states no potency, which keeps the single target. | 1× bestätigt |
| SonicBreakWorthIn(int) | Sonic Break by the reference's counts: up to 5 enemies; at 4 and 5 only where the target it was just chosen for lives its whole stated duration by its measured time to kill, at 3 half of it; while that time is unknown, as before. | 1× bestätigt |

## GNB_Reborn.AuroraUsageStrategy

One of Fullusage, TankbusterTarget, SelfOnly. (abgeleitet)

[GNB_Reborn.cs](../../RotationSolver/Rotations/Tank/Gunbreaker/GNB_Reborn.cs)

## GNB_Reborn.HeartOfStoneStrategy

One of Fullusage, TankbusterTarget, SelfOnly. (abgeleitet)

[GNB_Reborn.cs](../../RotationSolver/Rotations/Tank/Gunbreaker/GNB_Reborn.cs)

## GunbreakerRotation

Base class of all Gunbreaker rotations: cartridge gauge, Continuation and combo checks, Superbolide as an emergency at low health, and the settings of every PvE and PvP action of the job. (beschrieben)

[GunbreakerRotation.PvP.cs](../../RotationSolver/Rotations/Tank/Gunbreaker/GunbreakerRotation.PvP.cs) · [GunbreakerRotation.TankEnmity.cs](../../RotationSolver/Rotations/Tank/Gunbreaker/GunbreakerRotation.TankEnmity.cs) · [GunbreakerRotation.TankPickUp.cs](../../RotationSolver/Rotations/Tank/Gunbreaker/GunbreakerRotation.TankPickUp.cs) · [GunbreakerRotation.cs](../../RotationSolver/Rotations/Tank/Gunbreaker/GunbreakerRotation.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AbdomenTearPvEReady | = Service.GetAdjustedActionId(ActionID.ContinuationPvE) == ActionID.AbdomenTearPvE | abgeleitet |
| AbdomenTearPvPReady | = Service.GetAdjustedActionId(ActionID.ContinuationPvP) == ActionID.AbdomenTearPvP | abgeleitet |
| Ammo | Gets the amount of ammo available. | 1× bestätigt |
| AmmoComboStep | = JobGauge.AmmoComboStep | abgeleitet |
| AreaCombo(out IAction?) | Asks in this order: DemonSlaughterPvE, DemonSlicePvE. | abgeleitet |
| AreaComboPays | = HoldsForOthersOrOutdamages(DemonSlicePvE, DemonSlaughterPvE, KeenEdgePvE, BrutalShellPvE, SolidBarrelPvE) | abgeleitet |
| DisplayBaseStatus() | Draws the Gunbreaker's debug lines: status flags, cartridges, combo step and which PvE and PvP follow-up actions are ready. | beschrieben |
| EmergencyAbility(IAction, out IAction?) | Asks in this order: SuperbolidePvE, base.EmergencyAbility(). | abgeleitet |
| EyeGougePvEReady | = Service.GetAdjustedActionId(ActionID.ContinuationPvE) == ActionID.EyeGougePvE | abgeleitet |
| EyeGougePvPReady | = Service.GetAdjustedActionId(ActionID.ContinuationPvP) == ActionID.EyeGougePvP | abgeleitet |
| FatedBrandPvEReady | = Service.GetAdjustedActionId(ActionID.ContinuationPvE) == ActionID.FatedBrandPvE | abgeleitet |
| FatedBrandPvPReady | = Service.GetAdjustedActionId(ActionID.ContinuationPvP) == ActionID.FatedBrandPvP | abgeleitet |
| HasBloodfest | True while the player has Bloodfest. | beschrieben |
| HasNoMercy | Has No Mercy buff. | 1× bestätigt |
| HasReadyToBlast | Able to execute Hypervelocity. | 1× bestätigt |
| HasReadyToBreak | Able to execute Sonic Break. | 1× bestätigt |
| HasReadyToGouge | Able to execute Eye Gouge. | 1× bestätigt |
| HasReadyToRaze | Able to execute Fated Brand. | 1× bestätigt |
| HasReadyToReign | Able to execute Reign of Beasts. | 1× bestätigt |
| HasReadyToRip | Able to execute Jugular Rip. | 1× bestätigt |
| HasReadyToTear | Able to execute Abdomen Tear. | 1× bestätigt |
| HasTerminalTrigger | = StatusHelper.PlayerHasStatus(true, StatusID.RelentlessRush) | abgeleitet |
| HypervelocityPvEReady | = Service.GetAdjustedActionId(ActionID.ContinuationPvE) == ActionID.HypervelocityPvE | abgeleitet |
| HypervelocityPvPReady | = Service.GetAdjustedActionId(ActionID.ContinuationPvP) == ActionID.HypervelocityPvP | abgeleitet |
| InGnashingFang | Gets whether the player is in the Gnashing Fang combo. | 1× bestätigt |
| InReignCombo | Gets whether the player is in the Reign combo. | 1× bestätigt |
| Invulnerability | = SuperbolidePvE | abgeleitet |
| IsAmmoCapped | Gets whether the current ammo is at the maximum allowed. | 1× bestätigt |
| IsBursting() | Returns true while No Mercy is up or still more than 15 seconds from being ready; false only shortly before it returns and while it stands ready unused. Read by the phantom actions. | beschrieben |
| JugularRipPvEReady | = Service.GetAdjustedActionId(ActionID.ContinuationPvE) == ActionID.JugularRipPvE | abgeleitet |
| JugularRipPvPReady | = Service.GetAdjustedActionId(ActionID.ContinuationPvP) == ActionID.JugularRipPvP | abgeleitet |
| LionHeartPvEReady | = Service.GetAdjustedActionId(ActionID.ReignOfBeastsPvE) == ActionID.LionHeartPvE | abgeleitet |
| MaxAmmo() | Gets the maximum amount of ammo available. | 1× bestätigt |
| MaxTimerDuration | Gets the max combo time of the Gnashing Fang combo. | 1× bestätigt |
| MedicineType | = MedicineType.Strength | abgeleitet |
| ModifyAbdomenTearPvE(ref ActionSetting) | Settings of the action AbdomenTearPvE: sets ActionCheck, StatusNeed. | abgeleitet |
| ModifyAbdomenTearPvP(ref ActionSetting) | Settings of the action AbdomenTearPvP: sets ActionCheck, MPOverride. | abgeleitet |
| ModifyAuroraPvE(ref ActionSetting) | Settings of the action AuroraPvE: sets TargetStatusProvide, TargetType, IsFriendly. | abgeleitet |
| ModifyBlastingZonePvE(ref ActionSetting) | Settings of the action BlastingZonePvE: changes nothing. | abgeleitet |
| ModifyBlastingZonePvP(ref ActionSetting) | Settings of the action BlastingZonePvP: changes nothing. | abgeleitet |
| ModifyBloodfestPvE(ref ActionSetting) | Settings of the action BloodfestPvE: sets StatusProvide. | abgeleitet |
| ModifyBowShockPvE(ref ActionSetting) | Settings of the action BowShockPvE: sets TargetStatusProvide. | abgeleitet |
| ModifyBrutalShellPvE(ref ActionSetting) | Settings of the action BrutalShellPvE: changes nothing. | abgeleitet |
| ModifyBurstStrikePvE(ref ActionSetting) | Settings of the action BurstStrikePvE: sets ActionCheck. | abgeleitet |
| ModifyCamouflagePvE(ref ActionSetting) | Settings of the action CamouflagePvE: sets TargetType, IsFriendly. | abgeleitet |
| ModifyContinuationPvE(ref ActionSetting) | Settings of the action ContinuationPvE: sets UnlockedByQuestID. | abgeleitet |
| ModifyContinuationPvP(ref ActionSetting) | Settings of the action ContinuationPvP: sets CreateConfig. | abgeleitet |
| ModifyDangerZonePvE(ref ActionSetting) | Settings of the action DangerZonePvE: changes nothing. | abgeleitet |
| ModifyDemonSlaughterPvE(ref ActionSetting) | Settings of the action DemonSlaughterPvE: sets CreateConfig. | abgeleitet |
| ModifyDemonSlicePvE(ref ActionSetting) | Settings of the action DemonSlicePvE: sets CreateConfig. | abgeleitet |
| ModifyDoubleDownPvE(ref ActionSetting) | Settings of the action DoubleDownPvE: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifyEyeGougePvE(ref ActionSetting) | Settings of the action EyeGougePvE: sets ActionCheck, StatusNeed. | abgeleitet |
| ModifyEyeGougePvP(ref ActionSetting) | Settings of the action EyeGougePvP: sets ActionCheck, MPOverride. | abgeleitet |
| ModifyFatedBrandPvE(ref ActionSetting) | Settings of the action FatedBrandPvE: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifyFatedBrandPvP(ref ActionSetting) | Settings of the action FatedBrandPvP: sets ActionCheck, MPOverride, IsFriendly, CreateConfig. | abgeleitet |
| ModifyFatedCirclePvE(ref ActionSetting) | Settings of the action FatedCirclePvE: sets StatusProvide, ActionCheck, CreateConfig. | abgeleitet |
| ModifyFatedCirclePvP(ref ActionSetting) | Settings of the action FatedCirclePvP: sets IsFriendly, CreateConfig. | abgeleitet |
| ModifyGnashingFangPvE(ref ActionSetting) | Settings of the action GnashingFangPvE: sets ActionCheck. | abgeleitet |
| ModifyGnashingFangPvP(ref ActionSetting) | Settings of the action GnashingFangPvP: changes nothing. | abgeleitet |
| ModifyGreatNebulaPvE(ref ActionSetting) | Settings of the action GreatNebulaPvE: sets StatusProvide, TargetType, IsFriendly. | abgeleitet |
| ModifyHeartOfCorundumPvE(ref ActionSetting) | Settings of the action HeartOfCorundumPvE: sets StatusProvide, TargetType, IsFriendly. | abgeleitet |
| ModifyHeartOfCorundumPvP(ref ActionSetting) | Settings of the action HeartOfCorundumPvP: changes nothing. | abgeleitet |
| ModifyHeartOfLightPvE(ref ActionSetting) | Settings of the action HeartOfLightPvE: sets StatusProvide, CreateConfig, IsFriendly. | abgeleitet |
| ModifyHeartOfStonePvE(ref ActionSetting) | Settings of the action HeartOfStonePvE: sets StatusProvide, TargetType, IsFriendly. | abgeleitet |
| ModifyHypervelocityPvE(ref ActionSetting) | Settings of the action HypervelocityPvE: sets ActionCheck, StatusNeed. | abgeleitet |
| ModifyHypervelocityPvP(ref ActionSetting) | Settings of the action HypervelocityPvP: sets ActionCheck, MPOverride. | abgeleitet |
| ModifyJugularRipPvE(ref ActionSetting) | Settings of the action JugularRipPvE: sets ActionCheck, StatusNeed. | abgeleitet |
| ModifyJugularRipPvP(ref ActionSetting) | Settings of the action JugularRipPvP: sets ActionCheck, MPOverride. | abgeleitet |
| ModifyKeenEdgePvE(ref ActionSetting) | Settings of the action KeenEdgePvE: changes nothing. | abgeleitet |
| ModifyLightningShotPvE(ref ActionSetting) | Settings of the action LightningShotPvE: sets SpecialType. | abgeleitet |
| ModifyLionHeartPvE(ref ActionSetting) | Settings of the action LionHeartPvE: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifyNebulaPvE(ref ActionSetting) | Settings of the action NebulaPvE: sets StatusProvide, TargetType, IsFriendly. | abgeleitet |
| ModifyNobleBloodPvE(ref ActionSetting) | Settings of the action NobleBloodPvE: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifyNoMercyPvE(ref ActionSetting) | Settings of the action NoMercyPvE: sets CreateConfig, IsFriendly. | abgeleitet |
| ModifyReignOfBeastsPvE(ref ActionSetting) | Settings of the action ReignOfBeastsPvE: sets StatusNeed, CreateConfig. | abgeleitet |
| ModifyReleaseRoyalGuardPvE(ref ActionSetting) | Settings of the action ReleaseRoyalGuardPvE: sets IsFriendly. | abgeleitet |
| ModifyRelentlessRushPvP(ref ActionSetting) | Settings of the action RelentlessRushPvP: sets CreateConfig. | abgeleitet |
| ModifyRoughDividePvP(ref ActionSetting) | Settings of the action RoughDividePvP: sets SpecialType, CanTarget. | abgeleitet |
| ModifyRoyalGuardPvE(ref ActionSetting) | Settings of the action RoyalGuardPvE: sets IsFriendly. | abgeleitet |
| ModifySavageClawPvE(ref ActionSetting) | Settings of the action SavageClawPvE: sets ActionCheck. | abgeleitet |
| ModifySavageClawPvP(ref ActionSetting) | Settings of the action SavageClawPvP: sets ActionCheck. | abgeleitet |
| ModifySolidBarrelPvE(ref ActionSetting) | Settings of the action SolidBarrelPvE: changes nothing. | abgeleitet |
| ModifySonicBreakPvE(ref ActionSetting) | Settings of the action SonicBreakPvE: sets ActionCheck, TargetStatusProvide. | abgeleitet |
| ModifySuperbolidePvE(ref ActionSetting) | Settings of the action SuperbolidePvE: sets StatusProvide, ActionCheck, TargetType, IsFriendly. | abgeleitet |
| ModifyTrajectoryPvE(ref ActionSetting) | Settings of the action TrajectoryPvE: sets SpecialType. | abgeleitet |
| ModifyWickedTalonPvE(ref ActionSetting) | Settings of the action WickedTalonPvE: sets ActionCheck. | abgeleitet |
| ModifyWickedTalonPvP(ref ActionSetting) | Settings of the action WickedTalonPvP: sets ActionCheck. | abgeleitet |
| NobleBloodPvEReady | = Service.GetAdjustedActionId(ActionID.ReignOfBeastsPvE) == ActionID.NobleBloodPvE | abgeleitet |
| NormalMaxAmmo() | Gets the maximum amount of ammo available not accounting for Bloodfest. | 1× bestätigt |
| NoRoomForAreaCombo | A combo step in between ends the cartridge chain; Sonic Break and Reign of Beasts end with their readiness. | 1× bestätigt |
| OvercappedAmmo() | = (byte)(Ammo - NormalMaxAmmo()) | abgeleitet |
| ProvokeGCD(out IAction?) | Offers Lightning Shot on an enemy that attacks a member who is no tank while Provoke does not come back within this GCD. False without the tank stance, in PvP, without an enemy to provoke, or where the area combo fetches that enemy. | beschrieben |
| RoughDividePays(IAction, out IAction?) | Rough Divide grants No Mercy: it goes ahead of Gnashing Fang and Fated Circle, whose follow-ups gain most from it, or where a charge would be lost. The last charge stays for the player's movement command (concept 25, "PvP: Jobs", A1506). | 1× bestätigt |
| SavageClawPvEReady | = Service.GetAdjustedActionId(ActionID.GnashingFangPvE) == ActionID.SavageClawPvE | abgeleitet |
| SavageClawPvPReady | Gnashing Fang 2 | 1× bestätigt |
| TankStance | = RoyalGuardPvE | abgeleitet |
| WickedTalonPvEReady | = Service.GetAdjustedActionId(ActionID.GnashingFangPvE) == ActionID.WickedTalonPvE | abgeleitet |
| WickedTalonPvPReady | Gnashing Fang 3 | 1× bestätigt |
