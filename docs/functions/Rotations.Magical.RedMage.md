# Rotations.Magical.RedMage

<!-- Written by function_docs.py; changes here are overwritten. -->

Basisklasse des Jobs Red Mage mit seinen Aktionen und die Rotationen für ihn.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

## BeirutaRDM.MeleeComboTrack

One of None = 0, SingleTarget = 1, AoE = 2. (abgeleitet)

[BeirutaRDM.cs](../../RotationSolver/Rotations/Magical/RedMage/BeirutaRDM.cs)

## BeirutaRDM.OpenWindowGcd

One of ZeroGcd, OneGcd, TwoGcd. (abgeleitet)

[BeirutaRDM.cs](../../RotationSolver/Rotations/Magical/RedMage/BeirutaRDM.cs)

## RDM_DefaultPvP

Rotation "Default PVP", a RedMageRotation. (abgeleitet)

[RDM_Default.PVP.cs](../../RotationSolver/Rotations/Magical/RedMage/RDM_Default.PVP.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AttackAbility(IAction, out IAction?) | As CustomRotation.AttackAbility: The ability that attacks an enemy. Asks in this order, each under conditions of its own: RustPvP, PhantomDartPvP, ViceOfThornsPvP, CorpsacorpsPvP, EmboldenPvP, base.AttackAbility(). | Auszug |
| DefenseSingleAbility(IAction, out IAction?) | As CustomRotation.DefenseSingleAbility: The ability that defends a single character. Asks in this order, each under conditions of its own: FortePvP, base.DefenseSingleAbility(). | Auszug |
| GeneralGCD(out IAction?) | As CustomRotation.GeneralGCD: Attempts to use the General GCD action. | Auszug |

## RDM_Reborn

Rotation "Reborn", a RedMageRotation. (abgeleitet)

[RDM_Reborn.Universal.cs](../../RotationSolver/Rotations/Magical/RedMage/RDM_Reborn.Universal.cs) · [RDM_Reborn.cs](../../RotationSolver/Rotations/Magical/RedMage/RDM_Reborn.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AttackAbility(IAction, out IAction?) | As CustomRotation.AttackAbility: The ability that attacks an enemy. | Auszug |
| BurstMedicineWindow | = HasEmbolden | abgeleitet |
| CanHealSingleSpell | = base.CanHealSingleSpell && GcdHealsAllowed(GCDHeal) | abgeleitet |
| CanVerBoth | Both procs stand for a spell RSR casts. | beschrieben |
| CanVerEither | One of the two procs stands for a spell RSR casts. | beschrieben |
| CanVerFire | The game's Verfire Ready, where RSR casts Verfire. Switched off, the status stands its whole time and would keep Jolt back (concept 14, "Alle Jobs: warten auf eine Aktion, die RSR nicht drückt", A1858). | beschrieben |
| CanVerStone | The game's Verstone Ready, where RSR casts Verstone; see CanVerFire. | beschrieben |
| CountDownAction(float) | Returns Veraero once the countdown is down to its cast time plus lead; before that, or when it cannot be cast, the base's choice. | beschrieben |
| DefenseAreaAbility(IAction, out IAction?) | As CustomRotation.DefenseAreaAbility: The ability that defends an area. Asks in this order, each under conditions of its own: UseAddle(), MagickBarrierPvE, base.DefenseAreaAbility(). | Auszug |
| DefenseSingleAbility(IAction, out IAction?) | As CustomRotation.DefenseSingleAbility: The ability that defends a single character. Asks in this order, each under conditions of its own: UseAddle(), base.DefenseSingleAbility(). | Auszug |
| EmergencyAbility(IAction, out IAction?) | As CustomRotation.EmergencyAbility: Determines if an emergency ability can be used. Asks in this order, each under conditions of its own: ManaficationPvE, EmboldenPvE, base.EmergencyAbility(). | Auszug |
| GeneralGCD(out IAction?) | As CustomRotation.GeneralGCD: Attempts to use the General GCD action. | Auszug |
| HealSingleGCD(out IAction?) | As CustomRotation.HealSingleGCD: Offers the single-target heal GCD of a rotation, for a rotation to override; the base offers none and returns false. | Auszug |
| ManaficationComboSeconds | What a Manafication needs of the target's life: the GCD under way, the three strikes and with them the first finisher, by their recasts (concept 01, "Manafication wartet auf Embolden nur, wo das keinen Einsatz kostet"). | beschrieben |
| MoveBackAbility(IAction, out IAction?) | As CustomRotation.MoveBackAbility: The ability that makes the character move back. Asks in this order, each under conditions of its own: DisplacementPvE, base.MoveBackAbility(). | Auszug |
| MoveForwardAbility(IAction, out IAction?) | As CustomRotation.MoveForwardAbility: The ability that makes the character move forward. Asks in this order, each under conditions of its own: CorpsacorpsPvE, base.MoveForwardAbility(). | Auszug |
| RaiseGCD(out IAction?) | As CustomRotation.RaiseGCD: Offers the raise GCD of a rotation, for a rotation to override; the base offers none and returns false. | Auszug |
| SwiftcastForDamage | = (SwiftcastDamage && !SwiftcastWaitsForRaise) \|\| base.SwiftcastForDamage | abgeleitet |
