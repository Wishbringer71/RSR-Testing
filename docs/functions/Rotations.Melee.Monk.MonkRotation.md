# Rotations.Melee.Monk.MonkRotation

<!-- Written by function_docs.py; changes here are overwritten. -->

Ein Typ aus Rotations.Melee.Monk.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

## MonkRotation

Provides the Monk base for rotations: gauge values, statuses, replaced-action checks and the settings of its PvE and PvP actions. (beschrieben)

[MonkRotation.Blitz.cs](../../RotationSolver/Rotations/Melee/Monk/MonkRotation.Blitz.cs) · [MonkRotation.PvP.cs](../../RotationSolver/Rotations/Melee/Monk/MonkRotation.PvP.cs) · [MonkRotation.cs](../../RotationSolver/Rotations/Melee/Monk/MonkRotation.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| BeastChakra1 | = JobGauge.BeastChakra1 | abgeleitet |
| BeastChakra2 | = JobGauge.BeastChakra2 | abgeleitet |
| BeastChakra3 | = JobGauge.BeastChakra3 | abgeleitet |
| BeastChakrasAllDifferent() | Determines whether all three Beast Chakra slots are different from each other. true if all slots are unique; otherwise, false. | 1× bestätigt |
| BeastChakrasAllNot(BeastChakra) | Determines whether none of the three Beast Chakra slots equal the specified value. true if none of the slots equal value; otherwise, false. | 1× bestätigt |
| BeastChakrasAllSame() | Determines whether all three Beast Chakra slots are the same. true if all slots are equal; otherwise, false. | 1× bestätigt |
| BeastChakrasContains(BeastChakra) | Determines whether the specified value is in any of the three Beast Chakra slots. true if the value is found; otherwise, false. | 1× bestätigt |
| BlitzTimeLeft | Seconds until the three beast chakras run out, and the Masterful Blitz they carry; 0 while it is not ready. | beschrieben |
| CelestialRevolutionPvEReady | = Service.GetAdjustedActionId(ActionID.MasterfulBlitzPvE) == ActionID.CelestialRevolutionPvE | abgeleitet |
| Chakra | = JobGauge.Chakra | abgeleitet |
| CoeurlFury | Gets the amount of available Coeurl Fury stacks. | 1× bestätigt |
| CoeurlUnlocked | = DataCenter.PlayerSyncedLevel() \>= 30 | abgeleitet |
| DisplayBaseStatus() | Draws the Monk's debug lines: beast chakras, Nadi, Fury stacks, chakra count and which Masterful Blitz action is ready. | beschrieben |
| ElixirBurstPvEReady | = Service.GetAdjustedActionId(ActionID.MasterfulBlitzPvE) == ActionID.ElixirBurstPvE | abgeleitet |
| ElixirFieldPvEReady | = Service.GetAdjustedActionId(ActionID.MasterfulBlitzPvE) == ActionID.ElixirFieldPvE | abgeleitet |
| FiresReplyOnPressurePoint(out IAction?) | The target Wind's Reply knocked back carries Pressure Point for 4 s, and only Fire's Reply still reaches it. | 1× bestätigt |
| FiresReplyPays(out IAction?) | Fire's Reply keeps its last charge for the Pressure Point of the next Wind's Reply, unless it is back before that. | 1× bestätigt |
| FlintStrikePvEReady | = Service.GetAdjustedActionId(ActionID.MasterfulBlitzPvE) == ActionID.FlintStrikePvE | abgeleitet |
| HasBrotherhood | = StatusHelper.PlayerHasStatus(true, StatusID.Brotherhood) | abgeleitet |
| HasFiresRumination | = StatusHelper.PlayerHasStatus(true, StatusID.FiresRumination) | abgeleitet |
| HasFormlessFist | = StatusHelper.PlayerHasStatus(true, StatusID.FormlessFist) | abgeleitet |
| HasLunar | = JobGauge.Nadi.HasFlag(Nadi.Lunar) | abgeleitet |
| HasPerfectBalance | = StatusHelper.PlayerHasStatus(true, StatusID.PerfectBalance) | abgeleitet |
| HasRiddleOfFire | = StatusHelper.PlayerHasStatus(true, StatusID.RiddleOfFire) | abgeleitet |
| HasSolar | = JobGauge.Nadi.HasFlag(Nadi.Solar) | abgeleitet |
| HasWindsRumination | = StatusHelper.PlayerHasStatus(true, StatusID.WindsRumination) | abgeleitet |
| InBrotherhood | = StatusHelper.PlayerHasStatus(true, StatusID.Brotherhood) | abgeleitet |
| InCoeurlForm | = StatusHelper.PlayerHasStatus(true, StatusID.CoeurlForm) | abgeleitet |
| InOpoopoForm | = StatusHelper.PlayerHasStatus(true, StatusID.OpoopoForm) | abgeleitet |
| InRaptorForm | = StatusHelper.PlayerHasStatus(true, StatusID.RaptorForm) | abgeleitet |
| MedicineType | = MedicineType.Strength | abgeleitet |
| ModifyArmOfTheDestroyerPvE(ref ActionSetting) | Settings of the action ArmOfTheDestroyerPvE: sets StatusProvide, CreateConfig. | abgeleitet |
| ModifyBootshinePvE(ref ActionSetting) | Settings of the action BootshinePvE: sets StatusProvide. | abgeleitet |
| ModifyBrotherhoodPvE(ref ActionSetting) | Settings of the action BrotherhoodPvE: sets StatusProvide, StatusFromSelf, TargetType, CreateConfig, UnlockedByQuestID. | abgeleitet |
| ModifyCelestialRevolutionPvE(ref ActionSetting) | Settings of the action CelestialRevolutionPvE: sets ActionCheck, StatusProvide, CreateConfig. | abgeleitet |
| ModifyDemolishPvE(ref ActionSetting) | Settings of the action DemolishPvE: sets ActionCheck, StatusProvide. | abgeleitet |
| ModifyDemolishPvP(ref ActionSetting) | Settings of the action DemolishPvP: changes nothing. | abgeleitet |
| ModifyDragonKickPvE(ref ActionSetting) | Settings of the action DragonKickPvE: sets StatusProvide, ActionCheck. | abgeleitet |
| ModifyDragonKickPvP(ref ActionSetting) | Settings of the action DragonKickPvP: changes nothing. | abgeleitet |
| ModifyEarthsReplyPvE(ref ActionSetting) | Settings of the action EarthsReplyPvE: sets StatusNeed, IsFriendly, CreateConfig. | abgeleitet |
| ModifyEarthsReplyPvP(ref ActionSetting) | Settings of the action EarthsReplyPvP: sets StatusNeed, CreateConfig. | abgeleitet |
| ModifyElixirBurstPvE(ref ActionSetting) | Settings of the action ElixirBurstPvE: sets ActionCheck, StatusProvide, CreateConfig. | abgeleitet |
| ModifyElixirFieldPvE(ref ActionSetting) | Settings of the action ElixirFieldPvE: sets ActionCheck, StatusProvide, CreateConfig. | abgeleitet |
| ModifyEnlightenedMeditationPvE(ref ActionSetting) | Settings of the action EnlightenedMeditationPvE: sets ActionCheck, IsFriendly. | abgeleitet |
| ModifyEnlightenmentPvE(ref ActionSetting) | Settings of the action EnlightenmentPvE: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifyFiresReplyPvE(ref ActionSetting) | Settings of the action FiresReplyPvE: sets StatusNeed, StatusProvide, CreateConfig. | abgeleitet |
| ModifyFiresReplyPvP(ref ActionSetting) | Settings of the action FiresReplyPvP: sets CreateConfig. | abgeleitet |
| ModifyFlintStrikePvE(ref ActionSetting) | Settings of the action FlintStrikePvE: sets ActionCheck, StatusProvide, CreateConfig. | abgeleitet |
| ModifyForbiddenMeditationPvE(ref ActionSetting) | Settings of the action ForbiddenMeditationPvE: sets ActionCheck, IsFriendly. | abgeleitet |
| ModifyFormShiftPvE(ref ActionSetting) | Settings of the action FormShiftPvE: sets StatusProvide, UnlockedByQuestID, IsFriendly. | abgeleitet |
| ModifyFourpointFuryPvE(ref ActionSetting) | Settings of the action FourpointFuryPvE: sets ActionCheck, StatusProvide, UnlockedByQuestID, CreateConfig. | abgeleitet |
| ModifyHowlingFistPvE(ref ActionSetting) | Settings of the action HowlingFistPvE: sets ActionCheck, UnlockedByQuestID, CreateConfig. | abgeleitet |
| ModifyInspiritedMeditationPvE(ref ActionSetting) | Settings of the action InspiritedMeditationPvE: sets ActionCheck, IsFriendly. | abgeleitet |
| ModifyLeapingOpoPvE(ref ActionSetting) | Settings of the action LeapingOpoPvE: sets StatusProvide, ActionCheck. | abgeleitet |
| ModifyLeapingOpoPvP(ref ActionSetting) | Settings of the action LeapingOpoPvP: changes nothing. | abgeleitet |
| ModifyMantraPvE(ref ActionSetting) | Settings of the action MantraPvE: sets StatusProvide, CreateConfig, IsFriendly. | abgeleitet |
| ModifyMasterfulBlitzPvE(ref ActionSetting) | Settings of the action MasterfulBlitzPvE: sets UnlockedByQuestID. | abgeleitet |
| ModifyPerfectBalancePvE(ref ActionSetting) | Settings of the action PerfectBalancePvE: sets ActionCheck, UnlockedByQuestID, StatusProvide, IsFriendly. | abgeleitet |
| ModifyPhantomRushPvE(ref ActionSetting) | Settings of the action PhantomRushPvE: sets ActionCheck, StatusProvide, CreateConfig. | abgeleitet |
| ModifyPhantomRushPvP(ref ActionSetting) | Settings of the action PhantomRushPvP: sets CreateConfig. | abgeleitet |
| ModifyPouncingCoeurlPvE(ref ActionSetting) | Settings of the action PouncingCoeurlPvE: sets StatusProvide, ActionCheck. | abgeleitet |
| ModifyPouncingCoeurlPvP(ref ActionSetting) | Settings of the action PouncingCoeurlPvP: changes nothing. | abgeleitet |
| ModifyRiddleOfEarthPvE(ref ActionSetting) | Settings of the action RiddleOfEarthPvE: sets StatusProvide, IsFriendly, CreateConfig. | abgeleitet |
| ModifyRiddleOfEarthPvP(ref ActionSetting) | Settings of the action RiddleOfEarthPvP: sets StatusProvide, IsFriendly. | abgeleitet |
| ModifyRiddleOfFirePvE(ref ActionSetting) | Settings of the action RiddleOfFirePvE: sets StatusProvide, CreateConfig, IsFriendly. | abgeleitet |
| ModifyRiddleOfWindPvE(ref ActionSetting) | Settings of the action RiddleOfWindPvE: sets StatusProvide, CreateConfig, IsFriendly. | abgeleitet |
| ModifyRisingPhoenixPvE(ref ActionSetting) | Settings of the action RisingPhoenixPvE: sets ActionCheck, StatusProvide, CreateConfig. | abgeleitet |
| ModifyRisingPhoenixPvP(ref ActionSetting) | Settings of the action RisingPhoenixPvP: sets StatusProvide, IsFriendly, CreateConfig. | abgeleitet |
| ModifyRisingRaptorPvE(ref ActionSetting) | Settings of the action RisingRaptorPvE: sets StatusProvide, ActionCheck. | abgeleitet |
| ModifyRisingRaptorPvP(ref ActionSetting) | Settings of the action RisingRaptorPvP: changes nothing. | abgeleitet |
| ModifyRockbreakerPvE(ref ActionSetting) | Settings of the action RockbreakerPvE: sets ActionCheck, StatusProvide, UnlockedByQuestID, CreateConfig. | abgeleitet |
| ModifyShadowOfTheDestroyerPvE(ref ActionSetting) | Settings of the action ShadowOfTheDestroyerPvE: sets StatusProvide. | abgeleitet |
| ModifySixsidedStarPvE(ref ActionSetting) | No chakra needed: the game charges none for it (Action sheet, row 16476: no chakra cost, where The Forbidden Chakra costs five) and each open one only adds potency (A413). | 1× bestätigt |
| ModifySnapPunchPvE(ref ActionSetting) | Settings of the action SnapPunchPvE: sets ActionCheck, StatusProvide. | abgeleitet |
| ModifySteeledMeditationPvE(ref ActionSetting) | Settings of the action SteeledMeditationPvE: sets ActionCheck, IsFriendly. | abgeleitet |
| ModifySteelPeakPvE(ref ActionSetting) | Settings of the action SteelPeakPvE: sets ActionCheck, UnlockedByQuestID. | abgeleitet |
| ModifyTheForbiddenChakraPvE(ref ActionSetting) | Settings of the action TheForbiddenChakraPvE: sets ActionCheck, UnlockedByQuestID. | abgeleitet |
| ModifyThunderclapPvE(ref ActionSetting) | Settings of the action ThunderclapPvE: sets SpecialType, UnlockedByQuestID, IsFriendly. | abgeleitet |
| ModifyThunderclapPvP(ref ActionSetting) | Settings of the action ThunderclapPvP: sets SpecialType. | abgeleitet |
| ModifyTornadoKickPvE(ref ActionSetting) | Settings of the action TornadoKickPvE: sets ActionCheck, StatusProvide, CreateConfig. | abgeleitet |
| ModifyTrueStrikePvE(ref ActionSetting) | Settings of the action TrueStrikePvE: sets ActionCheck, StatusProvide, MPOverride. | abgeleitet |
| ModifyTwinSnakesPvE(ref ActionSetting) | Settings of the action TwinSnakesPvE: sets ActionCheck, StatusProvide, MPOverride. | abgeleitet |
| ModifyTwinSnakesPvP(ref ActionSetting) | Settings of the action TwinSnakesPvP: changes nothing. | abgeleitet |
| ModifyWindsReplyPvE(ref ActionSetting) | Settings of the action WindsReplyPvE: sets StatusNeed, CreateConfig. | abgeleitet |
| ModifyWindsReplyPvP(ref ActionSetting) | Settings of the action WindsReplyPvP: sets StatusProvide, TargetStatusProvide, CreateConfig. | abgeleitet |
| NoNadi | True while neither the Lunar nor the Solar Nadi is open. | beschrieben |
| OpoOpoFury | Gets the amount of available Opo-opo Fury stacks. | 1× bestätigt |
| OpoOpoUnlocked | = DataCenter.PlayerSyncedLevel() \>= 50 | abgeleitet |
| PerfectBalanceMaxStacks | The stacks Perfect Balance grants, from the game's status sheet; zero when the sheet does not say. | 1× bestätigt |
| PhantomRushPvEReady | = Service.GetAdjustedActionId(ActionID.MasterfulBlitzPvE) == ActionID.PhantomRushPvE | abgeleitet |
| RaptorFury | Gets the amount of available Raptor Fury stacks. | 1× bestätigt |
| RaptorUnlocked | = DataCenter.PlayerSyncedLevel() \>= 18 | abgeleitet |
| RiddleOfFireDueWithinPerfectBalance | Whether Riddle of Fire comes off cooldown after the current weave window, and in time to be woven before the Masterful Blitz of a Perfect Balance pressed now - the weaponskill after its stacks. | 1× bestätigt |
| RisingPhoenixPays(IAction, out IAction?) | Rising Phoenix raises the next weaponskill by half: its last charge waits for Phantom Rush, the hardest one. | **verlässlich** |
| RisingPhoenixPvEReady | = Service.GetAdjustedActionId(ActionID.MasterfulBlitzPvE) == ActionID.RisingPhoenixPvE | abgeleitet |
| ThunderclapShields(out IAction?) | Thunderclap puts a barrier on the player who rushes to an enemy, or on the member he rushes to: it goes for whoever is attacked, within the distance the player allows for leaps. | 1× bestätigt |
| TornadoKickPvEReady | = Service.GetAdjustedActionId(ActionID.MasterfulBlitzPvE) == ActionID.TornadoKickPvE | abgeleitet |
| WindsReplyPays(out IAction?) | Wind's Reply goes with a charge of Fire's Reply behind it, on a target a knockback moves - without one there is no Pressure Point -, or when it defeats its target. | 1× bestätigt |
