# Rotations.Melee.Monk

<!-- Written by function_docs.py; changes here are overwritten. -->

Basisklasse des Jobs Monk mit seinen Aktionen und die Rotationen für ihn.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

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

Rotation "Default PvP", a MonkRotation. (abgeleitet)

[MNK_Default.PVP.cs](../../RotationSolver/Rotations/Melee/Monk/MNK_Default.PVP.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AttackAbility(IAction, out IAction?) | As CustomRotation.AttackAbility: The ability that attacks an enemy. Asks in this order, each under conditions of its own: RisingPhoenixPays(), EarthsReplyPvP, ThunderclapShields(), base.AttackAbility(). | Auszug |
| EmergencyAbility(IAction, out IAction?) | As CustomRotation.EmergencyAbility: Determines if an emergency ability can be used. Asks in this order, each under conditions of its own: EarthsReplyPvP, RiddleOfEarthPvP, BloodbathPvP, SwiftPvP, SmitePvP, base.EmergencyAbility(). | Auszug |
| GeneralGCD(out IAction?) | As CustomRotation.GeneralGCD: Attempts to use the General GCD action. | Auszug |

## MNK_Reborn

Defines the Reborn PvE rotation of the Monk: its options, countdown, abilities and GCDs, with the rules for Perfect Balance, the Blitz and Riddle of Fire. (beschrieben)

[MNK_Reborn.AreaForm.cs](../../RotationSolver/Rotations/Melee/Monk/MNK_Reborn.AreaForm.cs) · [MNK_Reborn.Blitz.cs](../../RotationSolver/Rotations/Melee/Monk/MNK_Reborn.Blitz.cs) · [MNK_Reborn.Chakra.cs](../../RotationSolver/Rotations/Melee/Monk/MNK_Reborn.Chakra.cs) · [MNK_Reborn.Pause.cs](../../RotationSolver/Rotations/Melee/Monk/MNK_Reborn.Pause.cs) · [MNK_Reborn.SolarOrder.cs](../../RotationSolver/Rotations/Melee/Monk/MNK_Reborn.SolarOrder.cs) · [MNK_Reborn.Universal.cs](../../RotationSolver/Rotations/Melee/Monk/MNK_Reborn.Universal.cs) · [MNK_Reborn.cs](../../RotationSolver/Rotations/Melee/Monk/MNK_Reborn.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AttackAbility(IAction, out IAction?) | As CustomRotation.AttackAbility: The ability that attacks an enemy. Asks in this order, each under conditions of its own: RiddleOfFirePvE, SpendChakra(), BrotherhoodPvE, RiddleOfFirePvE, RiddleOfWindPvE, base.AttackAbility(). | Auszug |
| BlitzGetsRiddleOfFire | A Blitz held for Riddle of Fire also locks Perfect Balance, which asks for empty chakras. | beschrieben |
| BlitzLastsToRiddleOfFire | Whether the finished Blitz still stands when Riddle of Fire comes - after its recast and the pause that holds it - with a GCD to spare. The three chakras run out 20 s after the last one, and the Blitz with them (concept 01, A1837). | beschrieben |
| BurstMedicineWindow | Behind Riddle of Fire too: it follows Brotherhood in the same weave, and a tincture between them set it a GCD back. | 1× bestätigt |
| ChakraIntoArea(IBaseAction, out IAction?) | Whether the given area chakra ability goes instead of the single-target one: it can be used, and by the potencies in the action texts its damage over all enemies it reaches exceeds that of The Forbidden Chakra, or of Steel Peak before that … | beschrieben |
| CoerlForm(out IAction?) | Coeurl weaponskill: Rockbreaker where its target count is met and the single hits do not deal more by the tooltips; else Pouncing Coeurl, Demolish or Snap Punch, whichever Coeurl's Fury and level allow. | beschrieben |
| CoeurlSinglesBeatArea | True while the coeurl single-target weaponskills (mean of Demolish and its Fury spender, flank or rear considered) deal more than Rockbreaker on the enemies it would hit now; false when a potency is not stated or none can go. | beschrieben |
| CountDownAction(float) | Returns the countdown action: Thunderclap from beyond melee range right before the pull, True North, a chakra meditation until 5 chakra are open, then Form Shift if AutoFormShift is on; otherwise the base choice. remainTime is in seconds. | beschrieben |
| DefenseAreaAbility(IAction, out IAction?) | As CustomRotation.DefenseAreaAbility: The ability that defends an area. Asks in this order, each under conditions of its own: UseFeint(), base.DefenseAreaAbility(). | Auszug |
| DefenseSingleAbility(IAction, out IAction?) | As CustomRotation.DefenseSingleAbility: The ability that defends a single character. Asks in this order, each under conditions of its own: RiddleOfEarthPvE, UseFeint(), base.DefenseSingleAbility(). | Auszug |
| EmergencyAbility(IAction, out IAction?) | As CustomRotation.EmergencyAbility: Determines if an emergency ability can be used. Asks in this order, each under conditions of its own: PerfectBalancePvE, base.EmergencyAbility(). | Auszug |
| FormForTheReturn(out IAction?) | A pause that outlasts the form leaves the first strike without its bonus and its fury; Form Shift costs nothing there (concept 03, "K6 – Aufbauende Abläufe je Job", A1472). | 1× bestätigt |
| FormHit(IBaseAction, bool, bool, out float) | Reads the potency one hit of the action has in its form from the tooltip, taking the higher Form Potency if stated and multiplying by the least critical factor where the form guarantees a critical hit. False when no potency is stated. | **verlässlich** |
| GeneralAbility(IAction, out IAction?) | As CustomRotation.GeneralAbility: The ability that can be used anywhere. Asks in this order, each under conditions of its own: EarthsReplyPvE, EnlightenmentPvE, HowlingFistPvE, base.GeneralAbility(). | Auszug |
| GeneralGCD(out IAction?) | As CustomRotation.GeneralGCD: Attempts to use the General GCD action. | Auszug |
| HealAreaAbility(IAction, out IAction?) | As CustomRotation.HealAreaAbility: The ability that heals an area. Asks in this order, each under conditions of its own: EarthsReplyPvE, MantraPvE, base.HealAreaAbility(). | Auszug |
| HealSingleAbility(IAction, out IAction?) | As CustomRotation.HealSingleAbility: The ability that heals a single character. Asks in this order, each under conditions of its own: SecondWindPvE, BloodbathPvE, base.HealSingleAbility(). | Auszug |
| IsLastGCDOpo | = IsLastGCD(true, DragonKickPvE, LeapingOpoPvE, BootshinePvE, ArmOfTheDestroyerPvE) | abgeleitet |
| MoveForwardAbility(IAction, out IAction?) | As CustomRotation.MoveForwardAbility: The ability that makes the character move forward. Asks in this order, each under conditions of its own: ThunderclapPvE, base.MoveForwardAbility(). | Auszug |
| OpoOpoForm(out IAction?) | Picks the opo-opo weaponskill without asking the combo: Arm of the Destroyer unless the single-target ones beat it, else Leaping Opo, Dragon Kick or Bootshine, and Arm of the Destroyer again when none of them can go. | beschrieben |
| OpoOpoSinglesBeatArea | True while the opo-opo single-target weaponskills (mean of Dragon Kick and its Fury spender) deal more than Arm of the Destroyer on the enemies it would hit now; false when a potency is not stated or no single-target one can go. | beschrieben |
| PackFallsBeforeRiddleOfFire | Whether the pack in reach falls before Riddle of Fire is back: its Blitz then goes at once into the pack it was built for (concept 01, MNK, "Perfect Balance in der Fläche", A1742). False while no fall is measured. | beschrieben |
| RaptorForm(out IAction?) | Raptor weaponskill: Four-point Fury where its target count is met and the single hits do not deal more by the tooltips; else Rising Raptor, Twin Snakes or True Strike, whichever Raptor's Fury and level allow. | beschrieben |
| RaptorSinglesBeatArea | True while the raptor single-target weaponskills (mean of Twin Snakes and its Fury spender) deal more than Four-point Fury on the enemies it would hit now; false when a potency is not stated or no single-target one can go. | beschrieben |
| SinglesBeat(IBaseAction, IBaseAction, IBaseAction, int, EnemyPositional, EnemyPositional) | Concept 01, MNK, "Perfect Balance in der Fläche" (A1439): whether the single-target weaponskills of a form deal more than its area one on the enemies it would hit now. | 1× bestätigt |
| SpendChakra(out IAction?) | The five chakras go into the area where it deals more than the single hit on the enemies it reaches, by the tooltips (concept 01, "Chakra in die Fläche, wo sie mehr bringt", A1603). | 1× bestätigt |
| TakeIfWeaker(IAction?, bool, ref IAction?, ref float) | Replaces act and least with the candidate when none is chosen yet or it deals less than least ( FormHit, on every enemy it strikes); a null candidate changes nothing, and one without a stated potency counts as float.MaxValue. | beschrieben |
| WeakestSolarStep(out IAction?) | Picks the next weaponskill of a Solar sequence: of the forms it still lacks, the one of least stated potency with its form's Fury, so the strongest falls last. | beschrieben |

## MNK_Reborn.MasterfulBlitzUse

One of UseAsAble, RiddleOfFireUse. (abgeleitet)

[MNK_Reborn.cs](../../RotationSolver/Rotations/Melee/Monk/MNK_Reborn.cs)

## MNK_Reborn.RiddleOfFireFirst

One of Brotherhood, PerfectBalance. (abgeleitet)

[MNK_Reborn.cs](../../RotationSolver/Rotations/Melee/Monk/MNK_Reborn.cs)
