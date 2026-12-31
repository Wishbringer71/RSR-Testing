# Rotations.Magical.BlackMage

<!-- Written by function_docs.py; changes here are overwritten. -->

Basisklasse des Jobs Black Mage mit seinen Aktionen und die Rotationen für ihn.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

## BlackMageRotation

Base of the Black Mage rotations: exposes the job gauge, own statuses and the count of instant casts at hand, and sets the use conditions of the Black Mage actions. (**verlässlich**)

[BlackMageRotation.PvP.cs](../../RotationSolver/Rotations/Magical/BlackMage/BlackMageRotation.PvP.cs) · [BlackMageRotation.Thunder.cs](../../RotationSolver/Rotations/Magical/BlackMage/BlackMageRotation.Thunder.cs) · [BlackMageRotation.cs](../../RotationSolver/Rotations/Magical/BlackMage/BlackMageRotation.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AstralDefecit | Calculates the deficit between the number of available instant casts and the current Astral Soul stacks. | 1× bestätigt |
| AstralFireStacks | = JobGauge.AstralFireStacks | abgeleitet |
| AstralSoulStacks | = JobGauge.AstralSoulStacks | abgeleitet |
| CanMakeInstant | Determines if the player can make the next action instant by checking the availability of Triplecast or Swiftcast. | 1× bestätigt |
| DisplayBaseStatus() | Draws instant casts at hand, Polyglot, fire and ice stacks, Umbral Hearts, Enochian time, Paradox state and the PvP stances as ImGui text. | beschrieben |
| EnochianEndAfter(float) | = EnochianTime \<= time | abgeleitet |
| EnochianEndAfterGCD(uint, float) | = EnochianEndAfter(GCDTime(gcdCount, offset)) | abgeleitet |
| EnochianTime | = EnochianTimeRaw - DataCenter.DefaultGCDRemain | abgeleitet |
| EnochianTimeRaw | = JobGauge.EnochianTimer / 1000f | abgeleitet |
| HasFire | = StatusHelper.PlayerHasStatus(true, StatusID.Firestarter) | abgeleitet |
| HasLeyLines | = StatusHelper.PlayerHasStatus(true, StatusID.LeyLines) | abgeleitet |
| HasPvPAstralFire | = StatusHelper.PlayerHasStatus(true, StatusID.AstralFire\_3212, StatusID.AstralFireIi\_3213, StatusID.AstralFireIii\_3381) | abgeleitet |
| HasPvPSoulResonance | = StatusHelper.PlayerHasStatus(true, StatusID.SoulResonance) | abgeleitet |
| HasPvPUmbralIce | = StatusHelper.PlayerHasStatus(true, StatusID.UmbralIce\_3214, StatusID.UmbralIceIi\_3215, StatusID.UmbralIceIii\_3382) | abgeleitet |
| HasThunder | = StatusHelper.PlayerHasStatus(true, StatusID.Thunderhead) | abgeleitet |
| IceForWreathPvP | Whether to leave the fire for Wreath of Ice: it shares its recast with Wreath of Fire and goes only under Umbral Ice, and the measured course of the player's HP brings him into the critical class while it would last (concept 25, "PvP … | 1× bestätigt |
| InAstralFire | = JobGauge.InAstralFire | abgeleitet |
| InUmbralIce | = JobGauge.InUmbralIce | abgeleitet |
| IsBursting() | True while Enochian is active and Ley Lines are down or have no charge for more than 15 s; false when Ley Lines are ready but not placed. | beschrieben |
| IsEnochianActive | = JobGauge.IsEnochianActive | abgeleitet |
| IsParadoxActive | = JobGauge.IsParadoxActive | abgeleitet |
| IsPolyglotStacksMaxed | A check with variable max stacks of Polyglot based on the trait level. | 1× bestätigt |
| IsSoulStacksMaxed | A check with variable max stacks of Astral Fire stacks and Umbral Ice based on the trait level. | 1× bestätigt |
| MaxSoulCount | Returns the most Astral Fire or Umbral Ice stacks the synced level allows: 3 from level 35, 2 from level 20, else 1. | beschrieben |
| MedicineType | = MedicineType.Intelligence | abgeleitet |
| ModifyAetherialManipulationPvE(ref ActionSetting) | Settings of the action AetherialManipulationPvE: sets SpecialType. | abgeleitet |
| ModifyAetherialManipulationPvP(ref ActionSetting) | Settings of the action AetherialManipulationPvP: sets SpecialType. | abgeleitet |
| ModifyAmplifierPvE(ref ActionSetting) | Settings of the action AmplifierPvE: sets ActionCheck, IsFriendly. | abgeleitet |
| ModifyBetweenTheLinesPvE(ref ActionSetting) | Settings of the action BetweenTheLinesPvE: sets SpecialType, ObjectBasedMovementObjectOID, IsFriendly, CreateConfig. | abgeleitet |
| ModifyBlizzardIiiPvE(ref ActionSetting) | Settings of the action BlizzardIiiPvE: sets UnlockedByQuestID. | abgeleitet |
| ModifyBlizzardIiiPvP(ref ActionSetting) | Settings of the action BlizzardIiiPvP: sets StatusNeed, StatusProvide, ActionCheck. | abgeleitet |
| ModifyBlizzardIiPvE(ref ActionSetting) | Settings of the action BlizzardIiPvE: sets CreateConfig. | abgeleitet |
| ModifyBlizzardIvPvE(ref ActionSetting) | Settings of the action BlizzardIvPvE: sets ActionCheck, UnlockedByQuestID. | abgeleitet |
| ModifyBlizzardIvPvP(ref ActionSetting) | Settings of the action BlizzardIvPvP: sets StatusNeed, StatusProvide, ActionCheck. | abgeleitet |
| ModifyBlizzardPvE(ref ActionSetting) | Settings of the action BlizzardPvE: changes nothing. | abgeleitet |
| ModifyBlizzardPvP(ref ActionSetting) | Settings of the action BlizzardPvP: sets StatusProvide, ActionCheck. | abgeleitet |
| ModifyBurstPvP(ref ActionSetting) | Settings of the action BurstPvP: sets CreateConfig. | abgeleitet |
| ModifyDespairPvE(ref ActionSetting) | Settings of the action DespairPvE: sets ActionCheck. | abgeleitet |
| ModifyElementalWeavePvP(ref ActionSetting) | Settings of the action ElementalWeavePvP: sets CreateConfig, IsFriendly. | abgeleitet |
| ModifyFireIiiPvE(ref ActionSetting) | Settings of the action FireIiiPvE: sets MPOverride. | abgeleitet |
| ModifyFireIiiPvP(ref ActionSetting) | Settings of the action FireIiiPvP: sets StatusNeed, StatusProvide, ActionCheck. | abgeleitet |
| ModifyFireIiPvE(ref ActionSetting) | Settings of the action FireIiPvE: sets CreateConfig. | abgeleitet |
| ModifyFireIvPvE(ref ActionSetting) | Settings of the action FireIvPvE: sets ActionCheck, UnlockedByQuestID. | abgeleitet |
| ModifyFireIvPvP(ref ActionSetting) | Settings of the action FireIvPvP: sets StatusNeed, StatusProvide, ActionCheck. | abgeleitet |
| ModifyFirePvE(ref ActionSetting) | Settings of the action FirePvE: sets StatusProvide. | abgeleitet |
| ModifyFirePvP(ref ActionSetting) | Settings of the action FirePvP: sets StatusProvide, ActionCheck. | abgeleitet |
| ModifyFlarePvE(ref ActionSetting) | Settings of the action FlarePvE: sets ActionCheck, UnlockedByQuestID, CreateConfig. | abgeleitet |
| ModifyFlarePvP(ref ActionSetting) | Settings of the action FlarePvP: sets StatusNeed, CreateConfig, MPOverride. | abgeleitet |
| ModifyFlareStarPvE(ref ActionSetting) | Settings of the action FlareStarPvE: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifyFlareStarPvP(ref ActionSetting) | Settings of the action FlareStarPvP: sets StatusNeed, ActionCheck, CreateConfig, MPOverride. | abgeleitet |
| ModifyFoulPvE(ref ActionSetting) | Settings of the action FoulPvE: sets ActionCheck, UnlockedByQuestID, CreateConfig. | abgeleitet |
| ModifyFreezePvE(ref ActionSetting) | Settings of the action FreezePvE: sets ActionCheck, UnlockedByQuestID, CreateConfig. | abgeleitet |
| ModifyFreezePvP(ref ActionSetting) | Settings of the action FreezePvP: sets StatusNeed, CreateConfig, MPOverride. | abgeleitet |
| ModifyFrostStarPvP(ref ActionSetting) | Settings of the action FrostStarPvP: sets StatusNeed, ActionCheck, CreateConfig, MPOverride. | abgeleitet |
| ModifyHighBlizzardIiPvE(ref ActionSetting) | Settings of the action HighBlizzardIiPvE: sets CreateConfig. | abgeleitet |
| ModifyHighBlizzardIiPvP(ref ActionSetting) | Settings of the action HighBlizzardIiPvP: sets StatusNeed, StatusProvide, CreateConfig, ActionCheck. | abgeleitet |
| ModifyHighFireIiPvE(ref ActionSetting) | Settings of the action HighFireIiPvE: sets CreateConfig. | abgeleitet |
| ModifyHighFireIiPvP(ref ActionSetting) | Settings of the action HighFireIiPvP: sets StatusNeed, StatusProvide, ActionCheck. | abgeleitet |
| ModifyHighThunderIiPvE(ref ActionSetting) | Settings of the action HighThunderIiPvE: sets ActionCheck, TargetStatusProvide, Dot, CreateConfig, MPOverride. | abgeleitet |
| ModifyHighThunderPvE(ref ActionSetting) | Settings of the action HighThunderPvE: sets ActionCheck, TargetStatusProvide, Dot, MPOverride. | abgeleitet |
| ModifyLethargyPvP(ref ActionSetting) | Settings of the action LethargyPvP: sets TargetStatusProvide. | abgeleitet |
| ModifyLeyLinesPvE(ref ActionSetting) | Settings of the action LeyLinesPvE: sets ActionCheck, StatusProvide, UnlockedByQuestID, IsFriendly, RaisesOwnDamage, CreateConfig. | abgeleitet |
| ModifyManafontPvE(ref ActionSetting) | Settings of the action ManafontPvE: sets UnlockedByQuestID, IsFriendly. | abgeleitet |
| ModifyManawardPvE(ref ActionSetting) | Settings of the action ManawardPvE: sets StatusProvide, UnlockedByQuestID, IsFriendly. | abgeleitet |
| ModifyParadoxPvE(ref ActionSetting) | Settings of the action ParadoxPvE: sets ActionCheck, StatusProvide. | abgeleitet |
| ModifyParadoxPvP(ref ActionSetting) | Settings of the action ParadoxPvP: sets StatusNeed, MPOverride. | abgeleitet |
| ModifyRetracePvE(ref ActionSetting) | Settings of the action RetracePvE: sets ActionCheck, StatusNeed, IsFriendly, CreateConfig. | abgeleitet |
| ModifyScathePvE(ref ActionSetting) | Settings of the action ScathePvE: sets UnlockedByQuestID. | abgeleitet |
| ModifyThunderIiiPvE(ref ActionSetting) | Settings of the action ThunderIiiPvE: sets TargetStatusProvide, Dot, ActionCheck, UnlockedByQuestID, MPOverride. | abgeleitet |
| ModifyThunderIiPvE(ref ActionSetting) | Settings of the action ThunderIiPvE: sets ActionCheck, TargetStatusProvide, Dot, MPOverride, CreateConfig. | abgeleitet |
| ModifyThunderIvPvE(ref ActionSetting) | Settings of the action ThunderIvPvE: sets TargetStatusProvide, Dot, ActionCheck, CreateConfig, MPOverride. | abgeleitet |
| ModifyThunderPvE(ref ActionSetting) | Settings of the action ThunderPvE: sets ActionCheck, TargetStatusProvide, Dot, MPOverride. | abgeleitet |
| ModifyTransposePvE(ref ActionSetting) | Settings of the action TransposePvE: sets IsFriendly. | abgeleitet |
| ModifyTriplecastPvE(ref ActionSetting) | Settings of the action TriplecastPvE: sets StatusProvide, IsFriendly. | abgeleitet |
| ModifyUmbralSoulPvE(ref ActionSetting) | Settings of the action UmbralSoulPvE: sets ActionCheck, UnlockedByQuestID. | abgeleitet |
| ModifyWreathOfFirePvP(ref ActionSetting) | Settings of the action WreathOfFirePvP: sets ActionCheck. | abgeleitet |
| ModifyWreathOfIcePvP(ref ActionSetting) | Settings of the action WreathOfIcePvP: sets ActionCheck, IsFriendly. | abgeleitet |
| ModifyXenoglossyPvE(ref ActionSetting) | Settings of the action XenoglossyPvE: sets ActionCheck. | abgeleitet |
| ModifyXenoglossyPvP(ref ActionSetting) | Settings of the action XenoglossyPvP: changes nothing. | abgeleitet |
| NextGCDisInstant | Indicates whether the next GCD (Global Cooldown) action is instant. | 1× bestätigt |
| ParadoxPvEReady | = Service.GetAdjustedActionId(ActionID.FirePvE) == ActionID.ParadoxPvE | abgeleitet |
| PolyglotStacks | = JobGauge.PolyglotStacks | abgeleitet |
| SoulStackCount | Returns the higher value between Astral Fire stacks and Umbral Ice stacks. | 1× bestätigt |
| SpellLineMean() | Returns the potency of the mean GCD of the fire and ice line that a single Thunder replaces: six Fire IV under Astral Fire III, Fire III and Blizzard III each under the other element, and Blizzard IV. | beschrieben |
| ThisManyInstantCasts | Calculates the total number of instant casts available based on Triplecast charges, active Triplecast status, and Swiftcast charges. | 1× bestätigt |
| UmbralHearts | = JobGauge.UmbralHearts | abgeleitet |
| UmbralIceStacks | = JobGauge.UmbralIceStacks | abgeleitet |
| UpdateInfo() | Records the full cast time of Fire IV in Fire4Time at the start of each cast, then runs the base's update. | beschrieben |
| WreathOfFireReady | = Service.GetAdjustedActionId(ActionID.ElementalWeavePvP) == ActionID.WreathOfFirePvP | abgeleitet |
| WreathOfIceReady | = Service.GetAdjustedActionId(ActionID.ElementalWeavePvP) == ActionID.WreathOfIcePvP | abgeleitet |

## BLM_DefaultPVP

Rotation "Default PVP". (abgeleitet)

[BLM_Default.PVP.cs](../../RotationSolver/Rotations/Magical/BlackMage/BLM_Default.PVP.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AttackAbility(IAction, out IAction?) | Asks in this order: RustPvP, PhantomDartPvP, LethargyPvP, base.AttackAbility(). | abgeleitet |
| DefenseSingleAbility(IAction, out IAction?) | Asks in this order: WreathOfIcePvP, base.DefenseSingleAbility(). | abgeleitet |
| GeneralAbility(IAction, out IAction?) | Asks in this order: WreathOfFirePvP, base.GeneralAbility(). | abgeleitet |
| GeneralGCD(out IAction?) | Asks in this order: CometPvP, BurstPvP, FlareStarPvP, FrostStarPvP, FlarePvP, FreezePvP, XenoglossyPvP, ParadoxPvP, BurstPvP, BlizzardPvP, HighFireIiPvP, HighBlizzardIiPvP, BlizzardIvPvP, BlizzardIiiPvP, FireIvPvP, FireIiiPvP, FirePvP … | abgeleitet |

## BLM_Reborn

Rotation "Reborn". (abgeleitet)

[BLM_Reborn.Pause.cs](../../RotationSolver/Rotations/Magical/BlackMage/BLM_Reborn.Pause.cs) · [BLM_Reborn.Universal.cs](../../RotationSolver/Rotations/Magical/BlackMage/BLM_Reborn.Universal.cs) · [BLM_Reborn.cs](../../RotationSolver/Rotations/Magical/BlackMage/BLM_Reborn.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AoeTargetCount | = \_cachedAoeTargetCount | abgeleitet |
| AttackAbility(IAction, out IAction?) | Asks in this order: AmplifierPvE, LeyLinesPvE, RetracePvE, LucidDreamingPvE, base.AttackAbility(). | abgeleitet |
| BurstMedicineWindow | True while the player is in Astral Fire and a raid buff window, Ley Lines or the first 10 s of the fight run, except when Ley Lines can still go in the same weave, which then go first. | beschrieben |
| CanBridgeDoubleFlareStarViaManafont | True when Manafont is ready and the current MP reach five Astral Soul stacks, so that its refill completes the Flare Star. False at the opener's Despair-before-Manafont point and once Flare Star is earned. | beschrieben |
| CanCastMoreFireST | True while the single-target fire phase still has a cast to make with the current MP: a pending Flare Star, Fire IV, Flare, Paradox or Despair, or Fire at low level. | beschrieben |
| CanReachDoubleFlareStarPostManafont | = CanUseFlareStar && AstralSoulStacks \> 0 && AstralSoulStacks \< 6 && CurrentMp \>= (uint)MpForFireIvs(12 - AstralSoulStacks, UmbralHearts) | abgeleitet |
| CanReachFlareStarViaFireIvST | = CanUseFlareStar && (AstralSoulStacks \>= 6 \|\| CurrentMp \>= (uint)MpForFireIvs(6 - AstralSoulStacks, UmbralHearts) \|\| CanBridgeDoubleFlareStarViaManafont) | abgeleitet |
| CanReachFlareStarViaFlareST | True when Flare Star is out of reach with Fire IV alone but the MP suffice for Fire IV up to three Astral Soul stacks plus one Flare. | beschrieben |
| CanUseFlareStar | = FlareStarPvE.EnoughLevel && Service.Config.AoEType != ConfigTypes.AoEType.Off | abgeleitet |
| CountDownAction(float) | Returns the pre-pull action by the seconds left: burst medicine just before the opening cast, then, if the setting is on, Fire III or at low level Fire timed to land at the pull; else the base's choice. | beschrieben |
| DefenseAreaAbility(IAction, out IAction?) | Asks in this order: UseAddle(), ManawardPvE, base.DefenseAreaAbility(). | abgeleitet |
| DefenseSingleAbility(IAction, out IAction?) | Asks in this order: ManawardPvE, UseAddle(), base.DefenseSingleAbility(). | abgeleitet |
| DisplayRotationStatus() | Draws the rotation's own state as ImGui text: area target count, MP and gauge stacks, and which Flare Star, Paradox, Manafont and Transpose conditions hold. | beschrieben |
| EmergencyAbility(IAction, out IAction?) | Asks in this order: ManafontPvE, TransposePvE, SwiftcastPvE, TriplecastPvE, TransposePvE, SwiftcastPvE, TriplecastPvE, TransposePvE, SwiftcastPvE, TriplecastPvE, base.EmergencyAbility(). | abgeleitet |
| FireIvCost | = UmbralHearts \> 0 ? HeartFireIvCost : BaseFireIvCost | abgeleitet |
| GeneralAbility(IAction, out IAction?) | Asks in this order: TriplecastPvE, SwiftcastPvE, RetracePvE, base.GeneralAbility(). | abgeleitet |
| GeneralGCD(out IAction?) | Asks in this order: TryDowntimeMaintenance(), base.GeneralGCD(), TryEnterStanceFromNeutral(), TryAoeGCD(), TrySingleTargetGCD(), TryMovementFallbackGCD(), base.GeneralGCD(). | abgeleitet |
| GetAoeTargetCount(IBaseAction) | Returns the most enemies one cast of the area action could hit without pulling new ones; in manual mode counted around the current target only. With area actions limited in the settings it returns 1 or 0 for any hostile in range. | beschrieben |
| HasPendingFlareStar | = CanUseFlareStar && AstralSoulStacks \>= 6 | abgeleitet |
| IsAltFlarePreManafontDespair | True at the one point of the alternative Flare opener where Despair goes before Manafont: early in combat, Manafont ready, four Astral Soul stacks and MP for Despair but at most one full-cost Fire IV. | beschrieben |
| IsAoeMode | True when enough enemies stand together for the area rotation: 2 or 3, depending on the spells and traits known at the current level. | beschrieben |
| IsDowntimeReady | True during downtime: out of combat once enough seconds have passed since the last action, in combat once no hostile has been there for a while. | beschrieben |
| IsThunderAction(IAction) | True when the action is any spell of the Thunder line, single-target or area, in its adjusted form. | beschrieben |
| KeepsFirePhase | Whether the fire phase under way is worth more after a pause in combat than the best preparation in Umbral Ice (concept 01, "BLM", A1464). | 1× bestätigt |
| ManafontInPause(out IAction?) | Manafont in a pause in combat, once the fire phase has no MP left: full MP, three hearts and Paradox before the enemy is back, and no GCD spent on ice (concept 01, "BLM", A1464). | 1× bestätigt |
| ManafontReady | = WaitsFor(ManafontPvE) | abgeleitet |
| MaxPolyglotStacks | = EnhancedPolyglotIiTrait.EnoughLevel ? 3 : EnhancedPolyglotTrait.EnoughLevel ? 2 : 1 | abgeleitet |
| MoveBackAbility(IAction, out IAction?) | Asks in this order: BetweenTheLinesPvE, base.MoveBackAbility(). | abgeleitet |
| MoveForwardAbility(IAction, out IAction?) | Asks in this order: AetherialManipulationPvE, base.MoveForwardAbility(). | abgeleitet |
| MpForFireIvs(int, int) | Returns the MP that the given number of Fire IV casts costs in Astral Fire, with one Umbral Heart halving the cost of each cast while they last; 0 for no casts. | beschrieben |
| NeedManafont | True when Manafont is ready in Astral Fire and the MP no longer pay for the next fire spell of the current single-target or area rotation. False while a Flare Star is pending, and in the area rotation while Freeze is learned but not Flare. | beschrieben |
| NeedsThunderRefreshSoon() | True when any enemy in range that lives long enough lacks the player's Thunder effect or loses it within 3 s. False until Thunder II is learned. | beschrieben |
| OnTerritoryChanged() | Resets the no-enemies timer and the stored area target count on a zone change. | beschrieben |
| ReadyToGoIceST | = !IsAoeMode && InAstralFire && !NeedManafont && !CanCastMoreFireST | abgeleitet |
| ReadyToTransposeToFireST | True when the ice phase is complete and Firestarter is up, so Transpose can start the fire phase: maximum ice stacks, full MP, three Umbral Hearts if learned and no Paradox left. Single target only. | beschrieben |
| ShouldCastAfParadox | True when Paradox in Astral Fire leaves enough MP for what is planned after it: the Fire IV casts to the next Flare Star, the Manafont bridge, Flare or Despair. False without Paradox or with Flare Star already earned. | beschrieben |
| ShouldUseAoeThunder | True when enough enemies stand together for the area Thunder spell: 3 while Thunder III is the best one known, else 2. | beschrieben |
| SpendsLastLeyLines | True while Ley Lines may spend its last charge: the option to use both charges is on, another member's raid buff runs (one is enough, all at once overlap too rarely) or nobody in the party brings one, or the first 15 s of the fight run. | beschrieben |
| TryAoeGCD(out IAction?) | Asks in this order: TryAoeModernIceGCD(), TryAoeModernFireGCD(), TryAoeLv50IceGCD(), TryAoeLv50FireGCD(), TryAoeLv40IceGCD(), TryAoeLv40FireGCD(), TryAoeLv35IceGCD(), TryAoeLv35FireGCD(), TryAoeLv18IceGCD(), TryAoeLv18FireGCD() … | abgeleitet |
| TryAoeLv18FireGCD(out IAction?) | Asks in this order: TryUseThunder(), FireIiPvE, ManafontPvE, TransposePvE. | abgeleitet |
| TryAoeLv18IceGCD(out IAction?) | Asks in this order: TryUseThunder(), BlizzardIiPvE, TransposePvE, BlizzardIiPvE. | abgeleitet |
| TryAoeLv35FireGCD(out IAction?) | Asks in this order: TryUseThunder(), FireIiPvE, ManafontPvE, BlizzardIiPvE. | abgeleitet |
| TryAoeLv35IceGCD(out IAction?) | Asks in this order: BlizzardIiPvE, TryUseThunder(), BlizzardIiPvE, FireIiPvE. | abgeleitet |
| TryAoeLv40FireGCD(out IAction?) | Asks in this order: TryUseThunder(), TransposePvE, FireIiPvE, BlizzardIiPvE. | abgeleitet |
| TryAoeLv40IceGCD(out IAction?) | Asks in this order: TryUseThunder(), TransposePvE, FreezePvE. | abgeleitet |
| TryAoeLv50FireGCD(out IAction?) | Asks in this order: TryUseThunder(), FireIiPvE, FlarePvE, ManafontPvE, TransposePvE. | abgeleitet |
| TryAoeLv50IceGCD(out IAction?) | Asks in this order: TryUseThunder(), FreezePvE, TransposePvE, FreezePvE. | abgeleitet |
| TryAoeModernFireGCD(out IAction?) | Asks in this order: FlareStarPvE, FlarePvE, TryUsePolyglot(), TryUseThunder(), ManafontPvE, TryUseThunder(), TryUsePolyglot(), TransposePvE. | abgeleitet |
| TryAoeModernIceGCD(out IAction?) | Asks in this order: FreezePvE, BlizzardIvPvE, FreezePvE, TryUseThunder(), ParadoxPvE, TryUsePolyglot(), TransposePvE, FreezePvE, BlizzardIvPvE, FreezePvE. | abgeleitet |
| TryCastAoeBlizzard(out IAction?) | Asks in this order: HighBlizzardIiPvE, BlizzardIiPvE. | abgeleitet |
| TryCastAoeFire(out IAction?) | Asks in this order: HighFireIiPvE, FireIiPvE. | abgeleitet |
| TryDowntimeMaintenance(out IAction?) | Asks in this order: UmbralSoulPvE, ManafontInPause(), TransposePvE. | abgeleitet |
| TryEnterStanceFromNeutral(out IAction?) | Asks in this order: TryCastAoeBlizzard(), BlizzardIiiPvE, BlizzardIiPvE, TryCastAoeFire(), TryCastAoeBlizzard(), FireIiiPvE, BlizzardIiiPvE, FirePvE, BlizzardPvE. | abgeleitet |
| TryMovementFallbackGCD(out IAction?) | Asks in this order: ParadoxPvE, TryUsePolyglot(), TryUseThunder(), TriplecastPvE, SwiftcastPvE, ParadoxPvE, FireIiiPvE, ScathePvE. | abgeleitet |
| TrySingleTargetFireGCD(out IAction?) | Asks in this order: FireIiiPvE, ParadoxPvE, FireIiiPvE, FlareStarPvE, TryUsePolyglot(), TryUseThunder(), DespairPvE, FireIvPvE, ParadoxPvE, FlarePvE, FireIvPvE, ParadoxPvE, DespairPvE, FireIvPvE, ParadoxPvE, DespairPvE, FireIvPvE … | abgeleitet |
| TrySingleTargetGCD(out IAction?) | Asks in this order: TryStLv30IceGCD(), TryStLv30FireGCD(), TrySingleTargetIceGCD(), TrySingleTargetFireGCD(). | abgeleitet |
| TrySingleTargetIceGCD(out IAction?) | Asks in this order: BlizzardIiiPvE, TryUsePolyglot(), BlizzardIvPvE, BlizzardPvE, TryUseThunder(), ParadoxPvE, TryUsePolyglot(), TransposePvE, FireIiiPvE. | abgeleitet |
| TryStLv30FireGCD(out IAction?) | Asks in this order: TryUseThunder(), FirePvE, ManafontPvE, TransposePvE. | abgeleitet |
| TryStLv30IceGCD(out IAction?) | Asks in this order: TryUseThunder(), BlizzardPvE, TransposePvE, BlizzardPvE. | abgeleitet |
| TryUsePolyglot(out IAction?, bool) | Asks in this order: FoulPvE, XenoglossyPvE. | abgeleitet |
| TryUseThunder(out IAction?, bool, bool) | Asks in this order: thunderAction. | abgeleitet |
| UpdateInfo() | Refreshes the base's info and stores how many enemies Flare would hit, for all area decisions of this frame. | beschrieben |

## BLM_Reborn.OpenerChoice

One of Standard57, AltFlare. (abgeleitet)

[BLM_Reborn.cs](../../RotationSolver/Rotations/Magical/BlackMage/BLM_Reborn.cs)

## Rabbs_BLM

Rotation "Rabbs Blackest Mage". (abgeleitet)

[RabbsBLM.cs](../../RotationSolver/Rotations/Magical/BlackMage/RabbsBLM.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AttackAbility(IAction, out IAction?) | Asks in this order: SwiftcastPvE, AmplifierPvE, UseBurstMedicine(), AmplifierPvE, ManafontPvE, SwiftcastPvE, LucidDreamingPvE, base.AttackAbility(). | abgeleitet |
| CountDownAction(float) | Returns Fire III timed to land at the pull, or Swiftcast when the player is moving and it is too late for the hard cast. Falls to the base action, also when the countdown setting is off. | beschrieben |
| DefenseAreaAbility(IAction, out IAction?) | Asks in this order: ManawardPvE, base.DefenseAreaAbility(). | abgeleitet |
| DefenseSingleAbility(IAction, out IAction?) | Asks in this order: ManawardPvE, AddlePvE, base.DefenseSingleAbility(). | abgeleitet |
| DisplayRotationStatus() | Draws raw debug values in the status window: GCD time, last action id, MP, cast state and Flare target count, followed by the base display. | beschrieben |
| EmergencyAbility(IAction, out IAction?) | Asks in this order: TransposePvE, TriplecastPvE, SwiftcastPvE, TriplecastPvE, SwiftcastPvE, LeyLinesPvE, SwiftcastPvE, AmplifierPvE, UseBurstMedicine(), TriplecastPvE, ManafontPvE, base.EmergencyAbility(). | abgeleitet |
| GeneralAbility(IAction, out IAction?) | Asks in this order: LeyLinesPvE, base.GeneralAbility(). | abgeleitet |
| GeneralGCD(out IAction?) | Asks in this order: UmbralSoulPvE, TransposePvE, ThunderIiPvE, ThunderPvE, FireIiPvE, FirePvE, BlizzardIiPvE, BlizzardPvE, FireIiiPvE, FirePvE, BlizzardIiiPvE, BlizzardPvE, TransposePvE, FoulPvE, FlarePvE, FireIiPvE, FirePvE, ParadoxPvE … | abgeleitet |
| GetAoeCount(IBaseAction) | Returns the most enemies the action would hit around any visible target in range; in manual mode only around the current target, 0 without one. Automatic mode measures with the centre's hitbox, not that of the enemy hit. | beschrieben |
| GetTimeSinceNoHostilesInCombat() | Returns the seconds since no enemy has been in maximum range during combat, 0 otherwise. Starts and stops its own timer, so the time counts from the first call that found none. | beschrieben |
| IsAnyBossinRange | True when any current hostile target counts as a boss by its icon or time to kill. Checks no distance of its own. | beschrieben |
| IsBurstReady | True when the burst setting's condition holds: a raid buff in the party, the first 15 seconds of an even combat minute, or always. False for Never and for the cap-prevention mode. | beschrieben |
| IsCurrentTargetBoss | = CurrentTarget is not null && (CurrentTarget.IsBossFromIcon() \|\| CurrentTarget.IsBossFromTTK()) | abgeleitet |
| IsInOpener | = IsOpenerChosen && CombatTime \> 0 && CombatTime \< 60 && InCombat && !StatusHelper.PlayerHasStatus(false, StatusID.BrinkOfDeath, StatusID.Weakness) | abgeleitet |
| IsOpenerChosen | = (When2Open == OpenWhen.BossIsTarget && IsCurrentTargetBoss) \|\| (When2Open == OpenWhen.BossInRoom && IsAnyBossinRange) \|\| When2Open == OpenWhen.Allday | abgeleitet |
| IsPartyBurst | = StatusHelper.AnyPartyMemberHasStatus(false, burstStatusIds) | abgeleitet |
| IsPartyMedicated | = StatusHelper.AnyPartyMemberHasStatus(false, StatusID.Medicated) | abgeleitet |
| IsPotReady | True when the potion setting's condition holds: a medicated party member, the first 15 seconds of an even combat minute, or always. False for Never. | beschrieben |
| MissingThunderAoE | Checks if the Thunder DoT is missing on at least 3 enemies within AoE range. | 1× bestätigt |
| MoveBackAbility(IAction, out IAction?) | Asks in this order: BetweenTheLinesPvE, base.MoveBackAbility(). | abgeleitet |
| MoveForwardAbility(IAction, out IAction?) | Asks in this order: AetherialManipulationPvE, base.MoveForwardAbility(). | abgeleitet |
| ShouldLeyLine | True when Ley Lines should be used: not already standing, chosen as a burst ability, and either at full charges in the cap-prevention mode or with a charge in the chosen burst window. | beschrieben |
| ShouldThunder | True when Thunder should be cast with Thunderhead up: in the opener within a fixed window of GCDs, on three or more targets when enough lack the DoT, otherwise when the target's DoT is missing or nearly over. | beschrieben |
| ShouldTranspose | Decides whether Transpose is due at level 100: in downtime without Paradox or Thunderhead, after an instant filler on two or more targets, or on one target when the fire phase is spent or the ice phase complete. | beschrieben |
| ShouldTransposeLowLevel | Decides whether Transpose is due below level 99, by level bracket, target count, MP and element, or in downtime. False while Transpose recasts and always at level 99 and above. | beschrieben |
| ShouldXeno | True when a Polyglot stack should be spent: at three stacks, in the chosen burst window after the first minute if Xenoglossy is part of it, or at the fixed points of the chosen opener. | beschrieben |
| TargetHasThunderDebuff | = ThunderDuration.HasValue | abgeleitet |
| ThunderBuffAboutToFallOff | = ThunderDuration is \< 3.0 | abgeleitet |
| ThunderBuffMoreThan10 | = ThunderDuration is \> 10.0 | abgeleitet |
| ThunderDuration | Time remaining on Thunder DoT for the current target. Returns null if no target or no Thunder present. | 1× bestätigt |
| WillBeAbleToFlareStarMT | True when six Astral Soul stacks can be reached by at most two Flares with the current MP and Umbral Hearts, or Manafont is ready. | beschrieben |
| WillBeAbleToFlareStarST | True when six Astral Soul stacks can be reached by Fire IV with the current MP and Umbral Hearts, or Manafont is ready. Assumes fixed MP costs. | beschrieben |
| WillHave2PolyglotWithin2GCDs | = (PolyglotStacks == 1 && EnochianTime \< 2 \* 2.5) \|\| PolyglotStacks \>= 2 | abgeleitet |
| WillHave2PolyglotWithin6GCDs | = (PolyglotStacks == 1 && EnochianTime \< 6 \* 2.5) \|\| PolyglotStacks \>= 2 | abgeleitet |

## Rabbs_BLM.Burstchoice

One of Leylines, XenoOnly, Both. (abgeleitet)

[RabbsBLM.cs](../../RotationSolver/Rotations/Magical/BlackMage/RabbsBLM.cs)

## Rabbs_BLM.BurstWhen

One of Never, PreventCap, WithOthers, Q2M, Allday. (abgeleitet)

[RabbsBLM.cs](../../RotationSolver/Rotations/Magical/BlackMage/RabbsBLM.cs)

## Rabbs_BLM.Openchoice

One of Standard, AltFlare. (abgeleitet)

[RabbsBLM.cs](../../RotationSolver/Rotations/Magical/BlackMage/RabbsBLM.cs)

## Rabbs_BLM.OpenWhen

One of Never, BossInRoom, BossIsTarget, Allday. (abgeleitet)

[RabbsBLM.cs](../../RotationSolver/Rotations/Magical/BlackMage/RabbsBLM.cs)

## Rabbs_BLM.Potchoice

One of Never, WithOthers, Q2M, Allday. (abgeleitet)

[RabbsBLM.cs](../../RotationSolver/Rotations/Magical/BlackMage/RabbsBLM.cs)
