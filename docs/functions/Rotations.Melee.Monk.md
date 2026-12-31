# Rotations.Melee.Monk

<!-- Written by function_docs.py; changes here are overwritten. -->

Basisklasse des Jobs Monk mit seinen Aktionen und die Rotationen für ihn.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

## ChurinMNK

Rotation "Churin MNK". (abgeleitet)

[ChurinMNK.cs](../../RotationSolver/Rotations/Melee/Monk/ChurinMNK.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AddBadge(string, bool, Vector4, Vector4) | Helper: small badge (simple rectangular label) | 1× bestätigt |
| AddTableRowColored(string, string, Vector4) | Helper: colored table row | 1× bestätigt |
| AttackAbility(IAction, out IAction?) | Asks in this order: TryUseRiddleOfWind(), TryUseForbiddenChakra(), base.AttackAbility(). | abgeleitet |
| CanBurst | = MergedStatus.HasFlag(AutoStatus.Burst) && BrotherhoodPvE.IsEnabled | abgeleitet |
| CheckFuryGaugeState() | Returns the GCD order that spends the current fury as text for the status table, judged by opo-opo fury first, then raptor, then coeurl; with no fury at all it gives "Opo, Coeurl, Raptor". | beschrieben |
| CountDownAction(float) | Prepares the pull by countdown time: Form Shift from 15 s, Meditation from 5 s until 5 chakra, True North from 2 s and Thunderclap in the last moment. | beschrieben |
| DefenseAreaAbility(IAction, out IAction?) | Asks in this order: FeintPvE, base.DefenseAreaAbility(). | abgeleitet |
| DefenseSingleAbility(IAction, out IAction?) | Asks in this order: RiddleOfEarthPvE, base.DefenseSingleAbility(). | abgeleitet |
| DisplayRotationStatus() | Displays the current rotation status in the UI. | 1× bestätigt |
| EmergencyAbility(IAction, out IAction?) | Asks in this order: TryUseBuffs(), TryUsePerfectBalance(), base.EmergencyAbility(). | abgeleitet |
| GeneralGCD(out IAction?) | Asks in this order: TryUseOpenerVariation(), TryUseOpoOpo(), TryUseWindsReply(), TryUseFiresReply(), TryGenerateNadi(), TryUseMasterfulBlitz(), TryUseFiller(), TryUseMeditations(), base.GeneralGCD(). | abgeleitet |
| GetNextBlitz() | Returns the blitz to build towards: before the first Phantom Rush from the chosen opener and the blitz count (None once the count leaves the plan), afterwards the one giving the missing nadi, or Phantom Rush with both. | beschrieben |
| HasBlitzReady | = !BeastChakrasContains(BeastChakra.None) | abgeleitet |
| HasBothNadi | = HasLunar && HasSolar | abgeleitet |
| HasNoNadi | = !HasLunar && !HasSolar | abgeleitet |
| HealAreaAbility(IAction, out IAction?) | Asks in this order: EarthsReplyPvE, MantraPvE, base.HealAreaAbility(). | abgeleitet |
| InBurst | = HasBrotherhood && HasRiddleOfFire | abgeleitet |
| IsCooldownAligned(int) | True when Brotherhood and Riddle of Fire come off cooldown in the same GCD within the next range GCDs; false when either is further away. | beschrieben |
| IsLastGCDMasterfulBlitz | = IsLastGCD(true, ElixirBurstPvE, PhantomRushPvE, RisingPhoenixPvE) | abgeleitet |
| IsLastGCDOpo | = IsLastGCD(true, DragonKickPvE, LeapingOpoPvE, BootshinePvE, ShadowOfTheDestroyerPvE, ArmOfTheDestroyerPvE) | abgeleitet |
| IsNextGCDOpo | True when the GCD chosen by the updater is an opo-opo action: Dragon Kick, Leaping Opo, Bootshine, Shadow of the Destroyer or Arm of the Destroyer. Reads the last computed decision, not the current one. | beschrieben |
| IsOpenerStart | = InCombat && CombatTime \< 5.0f | abgeleitet |
| IsReadyIndex(IBaseAction, int) | Returns the number of the first GCD from now (0 is the next weave window) by whose late weave the action is off cooldown, or -1 when that is beyond maxGCDs. | beschrieben |
| IsReadySoon(IBaseAction, int) | True when the action gets a charge within about maxGCD + 1 GCD lengths, with a small buffer for the weave. | beschrieben |
| LunarOddWindow | = NextNadiGoal == Nadi.Lunar && BrotherhoodPvE.Cooldown.RecastTimeElapsedRaw is \> 30f and \< 90f | abgeleitet |
| MoveForwardAbility(IAction, out IAction?) | Asks in this order: ThunderclapPvE, base.MoveForwardAbility(). | abgeleitet |
| MustUseOpo | = HasFormlessFist \|\| IsLastGCD(true, FiresReplyPvE, MasterfulBlitzPvE, ElixirBurstPvE, RisingPhoenixPvE, PhantomRushPvE) | abgeleitet |
| PerfectBalanceStacks(int) | = StatusHelper.PlayerStatusStack(true, StatusID.PerfectBalance) == stacks | abgeleitet |
| ResetState() | Resets blitz count and Phantom Rush memory for a new fight and sets the first blitz and nadi from the chosen opener: Rising Phoenix for Solar Lunar, Elixir Burst for the others. | beschrieben |
| RotationUpdater() | Tracks the Masterful Blitz sequence each GCD decision: counts Elixir Burst and Rising Phoenix, resets at Phantom Rush, and derives the next blitz and nadi. Starts over only out of combat with no nadi and no fury left. | beschrieben |
| SolarOddWindow | = NextNadiGoal == Nadi.Solar && BrotherhoodPvE.Cooldown.RecastTimeElapsedRaw is \> 30f and \< 90f | abgeleitet |
| TryGenerateLunarNadi(out IAction?) | Asks in this order: TryUseOpoOpo(). | abgeleitet |
| TryGenerateNadi(out IAction?) | Asks in this order: TryGenerateLunarNadi(), TryGenerateSolarNadi(). | abgeleitet |
| TryGenerateSolarNadi(out IAction?) | Asks in this order: TryUseCoeurl(), TryUseRaptor(), TryUseOpoOpo(), TryUseCoeurl(), TryUseRaptor(), TryUseOpoOpo(), TryUseRaptor(), TryUseCoeurl(). | abgeleitet |
| TryUseBrotherhood(out IAction?) | Asks in this order: BrotherhoodPvE. | abgeleitet |
| TryUseBuffs(out IAction?) | Asks in this order: TryUseBrotherhood(), TryUseRiddleOfFire(). | abgeleitet |
| TryUseCoeurl(out IAction?) | Asks in this order: RockbreakerPvE, PouncingCoeurlPvE, SnapPunchPvE, DemolishPvE. | abgeleitet |
| TryUseFiller(out IAction?) | Asks in this order: TryUseOpoOpo(), TryUseRaptor(), TryUseCoeurl(), TryUseFormShift(). | abgeleitet |
| TryUseFiresReply(out IAction?) | Asks in this order: FiresReplyPvE. | abgeleitet |
| TryUseForbiddenChakra(out IAction?) | Asks in this order: EnlightenmentPvE, TheForbiddenChakraPvE, SteelPeakPvE. | abgeleitet |
| TryUseFormShift(out IAction?) | Asks in this order: FormShiftPvE. | abgeleitet |
| TryUseMasterfulBlitz(out IAction?) | Asks in this order: PhantomRushPvE, ElixirBurstPvE, RisingPhoenixPvE. | abgeleitet |
| TryUseMeditations(out IAction?) | Asks in this order: EnlightenedMeditationPvE, ForbiddenMeditationPvE, InspiritedMeditationPvE, SteeledMeditationPvE. | abgeleitet |
| TryUseOpenerVariation(out IAction?) | Asks in this order: TryUseCoeurl(), TryUseOpoOpo(). | abgeleitet |
| TryUseOpoOpo(out IAction?) | Asks in this order: ArmOfTheDestroyerPvE, LeapingOpoPvE, BootshinePvE, DragonKickPvE. | abgeleitet |
| TryUsePerfectBalance(out IAction?) | Asks in this order: PerfectBalancePvE. | abgeleitet |
| TryUseRaptor(out IAction?) | Asks in this order: FourpointFuryPvE, RisingRaptorPvE, TrueStrikePvE, TwinSnakesPvE. | abgeleitet |
| TryUseRiddleOfFire(out IAction?) | Asks in this order: RiddleOfFirePvE. | abgeleitet |
| TryUseRiddleOfWind(out IAction?) | Asks in this order: RiddleOfWindPvE. | abgeleitet |
| TryUseSixSidedStar(out IAction?) | Asks in this order: SixsidedStarPvE. | abgeleitet |
| TryUseWindsReply(out IAction?) | Asks in this order: WindsReplyPvE. | abgeleitet |

## ChurinMNK.Blitz

One of None, ElixirBurst, RisingPhoenix, PhantomRush. (abgeleitet)

[ChurinMNK.cs](../../RotationSolver/Rotations/Melee/Monk/ChurinMNK.cs)

## ChurinMNK.Nadi

One of None, Lunar, Solar. (abgeleitet)

[ChurinMNK.cs](../../RotationSolver/Rotations/Melee/Monk/ChurinMNK.cs)

## ChurinMNK.OpenerType

One of DoubleLunar, SolarLunar, TripleLunar. (abgeleitet)

[ChurinMNK.cs](../../RotationSolver/Rotations/Melee/Monk/ChurinMNK.cs)

## ChurinMNK.OpenerVariation

One of DragonKick5, DragonKick7, Demolish7. (abgeleitet)

[ChurinMNK.cs](../../RotationSolver/Rotations/Melee/Monk/ChurinMNK.cs)

## MNK_DefaultPvP

Rotation "Default PvP". (abgeleitet)

[MNK_Default.PVP.cs](../../RotationSolver/Rotations/Melee/Monk/MNK_Default.PVP.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AttackAbility(IAction, out IAction?) | Asks in this order: RisingPhoenixPays(), EarthsReplyPvP, ThunderclapShields(), base.AttackAbility(). | abgeleitet |
| EmergencyAbility(IAction, out IAction?) | Asks in this order: EarthsReplyPvP, RiddleOfEarthPvP, BloodbathPvP, SwiftPvP, SmitePvP, base.EmergencyAbility(). | abgeleitet |
| GeneralGCD(out IAction?) | Asks in this order: FiresReplyOnPressurePoint(), PhantomRushPvP, FiresReplyPays(), WindsReplyPays(), PouncingCoeurlPvP, RisingRaptorPvP, LeapingOpoPvP, DemolishPvP, TwinSnakesPvP, DragonKickPvP, base.GeneralGCD(). | abgeleitet |

## MNK_Reborn

Defines the Reborn PvE rotation of the Monk: its options, countdown, abilities and GCDs, with the rules for Perfect Balance, the Blitz and Riddle of Fire. (beschrieben)

[MNK_Reborn.AreaForm.cs](../../RotationSolver/Rotations/Melee/Monk/MNK_Reborn.AreaForm.cs) · [MNK_Reborn.Blitz.cs](../../RotationSolver/Rotations/Melee/Monk/MNK_Reborn.Blitz.cs) · [MNK_Reborn.Chakra.cs](../../RotationSolver/Rotations/Melee/Monk/MNK_Reborn.Chakra.cs) · [MNK_Reborn.Pause.cs](../../RotationSolver/Rotations/Melee/Monk/MNK_Reborn.Pause.cs) · [MNK_Reborn.SolarOrder.cs](../../RotationSolver/Rotations/Melee/Monk/MNK_Reborn.SolarOrder.cs) · [MNK_Reborn.Universal.cs](../../RotationSolver/Rotations/Melee/Monk/MNK_Reborn.Universal.cs) · [MNK_Reborn.cs](../../RotationSolver/Rotations/Melee/Monk/MNK_Reborn.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AttackAbility(IAction, out IAction?) | Asks in this order: RiddleOfFirePvE, SpendChakra(), BrotherhoodPvE, RiddleOfFirePvE, RiddleOfWindPvE, base.AttackAbility(). | abgeleitet |
| BlitzGetsRiddleOfFire | A Blitz held for Riddle of Fire also locks Perfect Balance, which asks for empty chakras. It is held only for one that still comes: learned, enabled and the burst on. Perfect Balance waits for the same one and goes without it (A1557). | 1× bestätigt |
| BurstMedicineWindow | Behind Riddle of Fire too: it follows Brotherhood in the same weave, and a tincture between them set it a GCD back. | 1× bestätigt |
| ChakraIntoArea(IBaseAction, out IAction?) | Asks in this order: area. | abgeleitet |
| CoerlForm(out IAction?) | Asks in this order: RockbreakerPvE, PouncingCoeurlPvE, DemolishPvE, SnapPunchPvE, RockbreakerPvE. | abgeleitet |
| CoeurlSinglesBeatArea | True while the coeurl single-target weaponskills (mean of Demolish and its Fury spender, flank or rear considered) deal more than Rockbreaker on the enemies it would hit now; false when a potency is not stated or none can go. | beschrieben |
| CountDownAction(float) | Returns the countdown action: Thunderclap from beyond melee range right before the pull, True North, a chakra meditation until 5 chakra are open, then Form Shift if AutoFormShift is on; otherwise the base choice. remainTime is in seconds. | beschrieben |
| DefenseAreaAbility(IAction, out IAction?) | Asks in this order: FeintPvE, base.DefenseAreaAbility(). | abgeleitet |
| DefenseSingleAbility(IAction, out IAction?) | Asks in this order: RiddleOfEarthPvE, FeintPvE, base.DefenseSingleAbility(). | abgeleitet |
| EmergencyAbility(IAction, out IAction?) | Asks in this order: PerfectBalancePvE, base.EmergencyAbility(). | abgeleitet |
| FormForTheReturn(out IAction?) | A pause that outlasts the form leaves the first strike without its bonus and its fury; Form Shift costs nothing there (concept 03, "K6 – Aufbauende Abläufe je Job", A1472). | 1× bestätigt |
| FormHit(IBaseAction, bool, bool, out float) | Reads the potency one hit of the action has in its form from the tooltip, taking the higher Form Potency if stated and multiplying by the least critical factor where the form guarantees a critical hit. False when no potency is stated. | **verlässlich** |
| GeneralAbility(IAction, out IAction?) | Asks in this order: EarthsReplyPvE, EnlightenmentPvE, HowlingFistPvE, base.GeneralAbility(). | abgeleitet |
| GeneralGCD(out IAction?) | Asks in this order: PhantomRushPvE, TornadoKickPvE, RisingPhoenixPvE, FlintStrikePvE, ElixirBurstPvE, ElixirFieldPvE, CelestialRevolutionPvE, PhantomRushPvE, TornadoKickPvE, RisingPhoenixPvE, FlintStrikePvE, ElixirBurstPvE, ElixirFieldPvE … | abgeleitet |
| HealAreaAbility(IAction, out IAction?) | Asks in this order: EarthsReplyPvE, MantraPvE, base.HealAreaAbility(). | abgeleitet |
| HealSingleAbility(IAction, out IAction?) | Asks in this order: SecondWindPvE, BloodbathPvE, base.HealSingleAbility(). | abgeleitet |
| IsLastGCDOpo | = IsLastGCD(true, DragonKickPvE, LeapingOpoPvE, BootshinePvE, ArmOfTheDestroyerPvE) | abgeleitet |
| MoveForwardAbility(IAction, out IAction?) | Asks in this order: ThunderclapPvE, base.MoveForwardAbility(). | abgeleitet |
| OpoOpoForm(out IAction?) | Picks the opo-opo weaponskill without asking the combo: Arm of the Destroyer unless the single-target ones beat it, else Leaping Opo, Dragon Kick or Bootshine, and Arm of the Destroyer again when none of them can go. | beschrieben |
| OpoOpoSinglesBeatArea | True while the opo-opo single-target weaponskills (mean of Dragon Kick and its Fury spender) deal more than Arm of the Destroyer on the enemies it would hit now; false when a potency is not stated or no single-target one can go. | beschrieben |
| RaptorForm(out IAction?) | Asks in this order: FourpointFuryPvE, RisingRaptorPvE, TwinSnakesPvE, TrueStrikePvE, FourpointFuryPvE. | abgeleitet |
| RaptorSinglesBeatArea | True while the raptor single-target weaponskills (mean of Twin Snakes and its Fury spender) deal more than Four-point Fury on the enemies it would hit now; false when a potency is not stated or no single-target one can go. | beschrieben |
| SinglesBeat(IBaseAction, IBaseAction, IBaseAction, int, EnemyPositional, EnemyPositional) | Concept 01, MNK, "Perfect Balance in der Fläche" (A1439): whether the single-target weaponskills of a form deal more than its area one on the enemies it would hit now. | 1× bestätigt |
| SpendChakra(out IAction?) | The five chakras go into the area where it deals more than the single hit on the enemies it reaches, by the tooltips (concept 01, "Chakra in die Fläche, wo sie mehr bringt", A1603). | 1× bestätigt |
| TakeIfWeaker(IAction?, bool, ref IAction?, ref float) | Replaces act and least with the candidate when none is chosen yet or its tooltip potency is lower than least; a null candidate changes nothing, and one without a stated potency counts as float.MaxValue. | beschrieben |
| WeakestSolarStep(out IAction?) | Picks the next weaponskill of a Solar sequence: of the forms it still lacks, the one of least stated potency with its form's Fury, so the strongest falls last. | beschrieben |

## MNK_Reborn.MasterfulBlitzUse

One of UseAsAble, RiddleOfFireUse. (abgeleitet)

[MNK_Reborn.cs](../../RotationSolver/Rotations/Melee/Monk/MNK_Reborn.cs)

## MNK_Reborn.RiddleOfFireFirst

One of Brotherhood, PerfectBalance. (abgeleitet)

[MNK_Reborn.cs](../../RotationSolver/Rotations/Melee/Monk/MNK_Reborn.cs)

## MonkRotation

Provides the Monk base for rotations: gauge values, statuses, replaced-action checks and the settings of its PvE and PvP actions. (beschrieben)

[MonkRotation.PvP.cs](../../RotationSolver/Rotations/Melee/Monk/MonkRotation.PvP.cs) · [MonkRotation.cs](../../RotationSolver/Rotations/Melee/Monk/MonkRotation.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| BeastChakra1 | = JobGauge.BeastChakra1 | abgeleitet |
| BeastChakra2 | = JobGauge.BeastChakra2 | abgeleitet |
| BeastChakra3 | = JobGauge.BeastChakra3 | abgeleitet |
| BeastChakrasAllDifferent() | Determines whether all three Beast Chakra slots are different from each other. true if all slots are unique; otherwise, false. | 1× bestätigt |
| BeastChakrasAllNot(BeastChakra) | Determines whether none of the three Beast Chakra slots equal the specified value. true if none of the slots equal value; otherwise, false. | 1× bestätigt |
| BeastChakrasAllSame() | Determines whether all three Beast Chakra slots are the same. true if all slots are equal; otherwise, false. | 1× bestätigt |
| BeastChakrasContains(BeastChakra) | Determines whether the specified value is in any of the three Beast Chakra slots. true if the value is found; otherwise, false. | 1× bestätigt |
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
