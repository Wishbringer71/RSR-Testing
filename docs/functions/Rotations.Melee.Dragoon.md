# Rotations.Melee.Dragoon

<!-- Written by function_docs.py; changes here are overwritten. -->

Basisklasse des Jobs Dragoon mit seinen Aktionen und die Rotationen für ihn.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

## DRG_DefaultPvP

Rotation "Default PVP", a DragoonRotation. (abgeleitet)

[DRG_Default.PVP.cs](../../RotationSolver/Rotations/Melee/Dragoon/DRG_Default.PVP.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AttackAbility(IAction, out IAction?) | As CustomRotation.AttackAbility: The ability that attacks an enemy. Asks in this order, each under conditions of its own: HorridRoarPvP, GeirskogulPvP, NastrondPvP, HighJumpPvP, base.AttackAbility(). | Auszug |
| EmergencyAbility(IAction, out IAction?) | As CustomRotation.EmergencyAbility: Determines if an emergency ability can be used. Asks in this order, each under conditions of its own: BloodbathPvP, SwiftPvP, SmitePvP, base.EmergencyAbility(). | Auszug |
| GeneralGCD(out IAction?) | As CustomRotation.GeneralGCD: Attempts to use the General GCD action. | Auszug |

## DRG_Reborn

Rotation "Reborn", a DragoonRotation. (abgeleitet)

[DRG_Reborn.Universal.cs](../../RotationSolver/Rotations/Melee/Dragoon/DRG_Reborn.Universal.cs) · [DRG_Reborn.cs](../../RotationSolver/Rotations/Melee/Dragoon/DRG_Reborn.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AttackAbility(IAction, out IAction?) | As CustomRotation.AttackAbility: The ability that attacks an enemy. | Auszug |
| BurstMedicineWindow | = HasBattleLitany | abgeleitet |
| CountDownAction(float) | Winged Glide deals no damage; The Balance: "use it freely whenever you need to gapclose" - at the pull only from beyond melee range (A347). | 1× bestätigt |
| DefenseAreaAbility(IAction, out IAction?) | As CustomRotation.DefenseAreaAbility: The ability that defends an area. Asks in this order, each under conditions of its own: base.DefenseAreaAbility(), UseFeint(), base.DefenseAreaAbility(). | Auszug |
| DefenseSingleAbility(IAction, out IAction?) | As CustomRotation.DefenseSingleAbility: The ability that defends a single character. Asks in this order, each under conditions of its own: base.DefenseSingleAbility(), UseFeint(), base.DefenseSingleAbility(). | Auszug |
| EmergencyAbility(IAction, out IAction?) | As CustomRotation.EmergencyAbility: Determines if an emergency ability can be used. Asks in this order, each under conditions of its own: StardiverPvE, base.EmergencyAbility(). | Auszug |
| GeneralGCD(out IAction?) | As CustomRotation.GeneralGCD: Attempts to use the General GCD action. | Auszug |
| HealSingleAbility(IAction, out IAction?) | As CustomRotation.HealSingleAbility: The ability that heals a single character. Asks in this order, each under conditions of its own: base.HealSingleAbility(), SecondWindPvE, BloodbathPvE, base.HealSingleAbility(). | Auszug |
| MoveBackAbility(IAction, out IAction?) | As CustomRotation.MoveBackAbility: The ability that makes the character move back. Asks in this order, each under conditions of its own: base.MoveBackAbility(), ElusiveJumpPvE, base.MoveBackAbility(). | Auszug |
| MoveForwardAbility(IAction, out IAction?) | As CustomRotation.MoveForwardAbility: The ability that makes the character move forward. Asks in this order, each under conditions of its own: base.MoveForwardAbility(), WingedGlidePvE, base.MoveForwardAbility(). | Auszug |
