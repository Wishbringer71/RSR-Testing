# Rotations.Melee.Monk.ChurinMNK

<!-- Written by function_docs.py; changes here are overwritten. -->

Ein Typ aus Rotations.Melee.Monk.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

## ChurinMNK

Rotation "Churin MNK", a MonkRotation. (abgeleitet)

[ChurinMNK.cs](../../RotationSolver/Rotations/Melee/Monk/ChurinMNK.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AddBadge(string, bool, Vector4, Vector4) | Helper: small badge (simple rectangular label) | 1× bestätigt |
| AddTableRowColored(string, string, Vector4) | Helper: colored table row | 1× bestätigt |
| AttackAbility(IAction, out IAction?) | = TryUseRiddleOfWind(out act) \|\| TryUseForbiddenChakra(out act) \|\| base.AttackAbility(nextGCD, out act) | abgeleitet |
| CanBurst | = MergedStatus.HasFlag(AutoStatus.Burst) && BrotherhoodPvE.IsEnabled | abgeleitet |
| CheckFuryGaugeState() | Returns the GCD order that spends the current fury as text for the status table, judged by opo-opo fury first, then raptor, then coeurl; with no fury at all it gives "Opo, Coeurl, Raptor". | beschrieben |
| CountDownAction(float) | Prepares the pull by countdown time: Form Shift from 15 s, Meditation from 5 s until 5 chakra, True North from 2 s and Thunderclap in the last moment. | beschrieben |
| DefenseAreaAbility(IAction, out IAction?) | As CustomRotation.DefenseAreaAbility: The ability that defends an area. Asks in this order, each under conditions of its own: FeintPvE, base.DefenseAreaAbility(). | Auszug |
| DefenseSingleAbility(IAction, out IAction?) | As CustomRotation.DefenseSingleAbility: The ability that defends a single character. Asks in this order, each under conditions of its own: RiddleOfEarthPvE, base.DefenseSingleAbility(). | Auszug |
| DisplayRotationStatus() | Displays the current rotation status in the UI. | 1× bestätigt |
| EmergencyAbility(IAction, out IAction?) | = TryUseBuffs(out act) \|\| TryUsePerfectBalance(out act) \|\| base.EmergencyAbility(nextGCD, out act) | abgeleitet |
| GeneralGCD(out IAction?) | As CustomRotation.GeneralGCD: Attempts to use the General GCD action. | Auszug |
| GetNextBlitz() | Returns the blitz to build towards: before the first Phantom Rush from the chosen opener and the blitz count (None once the count leaves the plan), afterwards the one giving the missing nadi, or Phantom Rush with both. | beschrieben |
| HasBlitzReady | = !BeastChakrasContains(BeastChakra.None) | abgeleitet |
| HasBothNadi | = HasLunar && HasSolar | abgeleitet |
| HasNoNadi | = !HasLunar && !HasSolar | abgeleitet |
| HealAreaAbility(IAction, out IAction?) | As CustomRotation.HealAreaAbility: The ability that heals an area. Asks in this order, each under conditions of its own: EarthsReplyPvE, MantraPvE, base.HealAreaAbility(). | Auszug |
| InBurst | = HasBrotherhood && HasRiddleOfFire | abgeleitet |
| IsCooldownAligned(int) | True when Brotherhood and Riddle of Fire come off cooldown in the same GCD within the next range GCDs; false when either is further away. | beschrieben |
| IsLastGCDMasterfulBlitz | = IsLastGCD(true, ElixirBurstPvE, PhantomRushPvE, RisingPhoenixPvE) | abgeleitet |
| IsLastGCDOpo | = IsLastGCD(true, DragonKickPvE, LeapingOpoPvE, BootshinePvE, ShadowOfTheDestroyerPvE, ArmOfTheDestroyerPvE) | abgeleitet |
| IsNextGCDOpo | True when the GCD chosen by the updater is an opo-opo action: Dragon Kick, Leaping Opo, Bootshine, Shadow of the Destroyer or Arm of the Destroyer. Reads the last computed decision, not the current one. | beschrieben |
| IsOpenerStart | = InCombat && CombatTime \< 5.0f | abgeleitet |
| IsReadyIndex(IBaseAction, int) | Returns the number of the first GCD from now (0 is the next weave window) by whose late weave the action is off cooldown, or -1 when that is beyond maxGCDs. | beschrieben |
| IsReadySoon(IBaseAction, int) | True when the action gets a charge within about maxGCD + 1 GCD lengths, with a small buffer for the weave. | beschrieben |
| LunarOddWindow | = NextNadiGoal == Nadi.Lunar && BrotherhoodPvE.Cooldown.RecastTimeElapsedRaw is \> 30f and \< 90f | abgeleitet |
| MoveForwardAbility(IAction, out IAction?) | = ThunderclapPvE.CanUse(out act) \|\| base.MoveForwardAbility(nextGCD, out act) | abgeleitet |
| MustUseOpo | = HasFormlessFist \|\| IsLastGCD(true, FiresReplyPvE, MasterfulBlitzPvE, ElixirBurstPvE, RisingPhoenixPvE, PhantomRushPvE) | abgeleitet |
| PerfectBalanceStacks(int) | = StatusHelper.PlayerStatusStack(true, StatusID.PerfectBalance) == stacks | abgeleitet |
| ResetState() | Resets blitz count and Phantom Rush memory for a new fight and sets the first blitz and nadi from the chosen opener: Rising Phoenix for Solar Lunar, Elixir Burst for the others. | beschrieben |
| RotationUpdater() | Tracks the Masterful Blitz sequence each GCD decision: counts Elixir Burst and Rising Phoenix, resets at Phantom Rush, and derives the next blitz and nadi. Starts over only out of combat with no nadi and no fury left. | beschrieben |
| SolarOddWindow | = NextNadiGoal == Nadi.Solar && BrotherhoodPvE.Cooldown.RecastTimeElapsedRaw is \> 30f and \< 90f | abgeleitet |
| TryGenerateLunarNadi(out IAction?) | Opo-opo GCD that fills the beast chakras with one kind for the Lunar Nadi. False when all three chakras are filled or the goal is not Lunar. | beschrieben |
| TryGenerateNadi(out IAction?) | GCD under Perfect Balance while a beast chakra is still open: opo-opo weaponskills for a Lunar goal, three different forms for a Solar one. False when no Nadi is the goal. | 1× bestätigt |
| TryGenerateSolarNadi(out IAction?) | Next GCD toward three different beast chakras for the Solar Nadi, skipping kinds already held. | beschrieben |
| TryUseBrotherhood(out IAction?) | Decides when Brotherhood goes: burst on, early weave, Riddle of Fire ready within 0.5 s. | beschrieben |
| TryUseBuffs(out IAction?) | = TryUseBrotherhood(out act) \|\| TryUseRiddleOfFire(out act) | abgeleitet |
| TryUseCoeurl(out IAction?) | Coeurl GCD in that form, under Formless Fist or Perfect Balance: Rockbreaker if its target count is met, else Pouncing Coeurl (Snap Punch before it is learned) with Coeurl's Fury and Demolish without. | beschrieben |
| TryUseFiller(out IAction?) | = TryUseOpoOpo(out act) \|\| TryUseRaptor(out act) \|\| TryUseCoeurl(out act) \|\| TryUseFormShift(out act) | abgeleitet |
| TryUseFiresReply(out IAction?) | Decides when Fire's Reply goes; never under Perfect Balance or with a blitz ready. | beschrieben |
| TryUseForbiddenChakra(out IAction?) | Spends 5 chakra, held while Brotherhood or Riddle of Fire is ready within about 2 GCDs, except in the first 5 s of combat. | beschrieben |
| TryUseFormShift(out IAction?) | Form Shift when no form, Formless Fist or Perfect Balance is held, and only out of combat or with no enemy in range. | beschrieben |
| TryUseMasterfulBlitz(out IAction?) | Spends three filled beast chakras: Phantom Rush with both Nadi, Elixir Burst with three alike, Rising Phoenix with three different. | beschrieben |
| TryUseMeditations(out IAction?) | Fills chakra below 5 with the Meditation of the level, only out of combat or in combat with no enemy in range. Steeled Meditation is asked only while Forbidden Meditation is not learned. | beschrieben |
| TryUseOpenerVariation(out IAction?) | First GCD of the fight by the opener variation: a coeurl weaponskill for Demolish 7s, an opo-opo weaponskill for both Dragon Kick variants. False once one GCD of combat has passed. | beschrieben |
| TryUseOpoOpo(out IAction?) | Opo-opo GCD in that form, under Formless Fist or Perfect Balance: Arm of the Destroyer if its target count is met, else the spender with Opo-opo's Fury and Dragon Kick without. Before Dragon Kick is learned nothing goes without Fury. | beschrieben |
| TryUsePerfectBalance(out IAction?) | Decides when Perfect Balance goes. | beschrieben |
| TryUseRaptor(out IAction?) | Raptor GCD in that form, under Formless Fist or Perfect Balance: Four-point Fury if its target count is met, else Rising Raptor (True Strike before it is learned) with Raptor's Fury and Twin Snakes without. | beschrieben |
| TryUseRiddleOfFire(out IAction?) | Riddle of Fire in the late weave only. | beschrieben |
| TryUseRiddleOfWind(out IAction?) | Riddle of Wind after an opo-opo weaponskill while Riddle of Fire runs or both burst buffs are on cooldown; under Riddle of Fire also after a blitz. Needs enough weave time. | beschrieben |
| TryUseSixSidedStar(out IAction?) | Six-sided Star on a boss at 10 % health or less in a high-end duty, without Perfect Balance or Formless Fist. Nothing in the rotation calls it. | beschrieben |
| TryUseWindsReply(out IAction?) | Decides when Wind's Reply goes: only after an opo-opo weaponskill, never under Perfect Balance, and with burst on not while a blitz is ready. | beschrieben |
