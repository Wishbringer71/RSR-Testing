# Rotations.Melee.Ninja

<!-- Written by function_docs.py; changes here are overwritten. -->

Basisklasse des Jobs Ninja mit seinen Aktionen und die Rotationen für ihn.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

## BeirutaNIN.ActionExecutor

Signature of a step that tries to pick an action: true with the action, false with null. Used by the ninjutsu table and the AoE or single-target chooser. (beschrieben)

[BeirutaNIN.cs](../../RotationSolver/Rotations/Melee/Ninja/BeirutaNIN.cs)

## BeirutaNIN.BurstTimingOption

One of StandardFourthGcd, StandardThirdGcd, AlignmentFourthGcd, Umad. (abgeleitet)

[BeirutaNIN.cs](../../RotationSolver/Rotations/Melee/Ninja/BeirutaNIN.cs)

## BeirutaNIN.NinjutsuExecutionDef

Recipe for one ninjutsu: the queued action it answers, the check that the mudras already form it, its final cast and the mudra steps leading there. Read by ExecuteStandardQueuedNinjutsu. (beschrieben)

[BeirutaNIN.cs](../../RotationSolver/Rotations/Melee/Ninja/BeirutaNIN.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| NinjutsuExecutionDef(IBaseAction, Func\<bool\>, ActionExecutor, StepDef\[\]) | Stores the parts of a ninjutsu recipe. Steps are tried in the given order and the first whose condition holds is pressed. | beschrieben |

## BeirutaNIN.NINPotionPreset

One of Standard0611, Standard0510. (abgeleitet)

[BeirutaNIN.cs](../../RotationSolver/Rotations/Melee/Ninja/BeirutaNIN.cs)

## BeirutaNIN.StepDef

One mudra step of a ninjutsu: the state in which it is due and the mudra to press then. Held in NinjutsuExecutionDef.Steps. (beschrieben)

[BeirutaNIN.cs](../../RotationSolver/Rotations/Melee/Ninja/BeirutaNIN.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| StepDef(Func\<bool\>, ActionExecutor) | Stores the condition under which the step is due and the executor that presses its mudra. | beschrieben |

## NIN_DefaultPvP

Rotation "Default PVP", a NinjaRotation. (abgeleitet)

[NIN_Default.PVP.cs](../../RotationSolver/Rotations/Melee/Ninja/NIN_Default.PVP.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AttackAbility(IAction, out IAction?) | As CustomRotation.AttackAbility: The ability that attacks an enemy. Asks in this order, each under conditions of its own: base.AttackAbility(), DokumoriPvP, BunshinPvP, ThreeMudraPvP, base.AttackAbility(). | Auszug |
| DefenseSingleAbility(IAction, out IAction?) | As CustomRotation.DefenseSingleAbility: The ability that defends a single character. Asks in this order, each under conditions of its own: base.DefenseSingleAbility(). | Auszug |
| EmergencyAbility(IAction, out IAction?) | As CustomRotation.EmergencyAbility: Determines if an emergency ability can be used. Asks in this order, each under conditions of its own: base.EmergencyAbility(), BloodbathPvP, SwiftPvP, SmitePvP, base.EmergencyAbility(). | Auszug |
| GeneralGCD(out IAction?) | As CustomRotation.GeneralGCD: Attempts to use the General GCD action. | Auszug |
