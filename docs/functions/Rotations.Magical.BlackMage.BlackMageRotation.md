# Rotations.Magical.BlackMage.BlackMageRotation

<!-- Written by function_docs.py; changes here are overwritten. -->

Ein Typ aus Rotations.Magical.BlackMage.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

## BlackMageRotation

Base of the Black Mage rotations: exposes the job gauge, own statuses and the count of instant casts at hand, and sets the use conditions of the Black Mage actions. (**verlässlich**)

[BlackMageRotation.PvP.cs](../../RotationSolver/Rotations/Magical/BlackMage/BlackMageRotation.PvP.cs) · [BlackMageRotation.Thunder.cs](../../RotationSolver/Rotations/Magical/BlackMage/BlackMageRotation.Thunder.cs) · [BlackMageRotation.cs](../../RotationSolver/Rotations/Magical/BlackMage/BlackMageRotation.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AreaLineMean() | The potency of the mean GCD of the area line on the first and on every further enemy: Freeze, the Flares one set of Umbral Hearts pays for, and Flare Star; before Flare, a Fire II under Astral Fire III. 0 where a text states none. | beschrieben |
| AreaThunderFiller() | What an area Thunder displaces on each enemy: the mean GCD of the line the rotation plays on the pack, over all its enemies, divided by their number (concept 14, "Blitz: welches Ziel, wann, und wann nicht mehr", A1739). | beschrieben |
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
