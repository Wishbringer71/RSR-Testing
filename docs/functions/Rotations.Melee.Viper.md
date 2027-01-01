# Rotations.Melee.Viper

<!-- Written by function_docs.py; changes here are overwritten. -->

Basisklasse des Jobs Viper mit seinen Aktionen und die Rotationen für ihn.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

## VPR_DefaultPvP

Rotation "Default PVP", a ViperRotation. (abgeleitet)

[VPR_Default.PVP.cs](../../RotationSolver/Rotations/Melee/Viper/VPR_Default.PVP.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AttackAbility(IAction, out IAction?) | As CustomRotation.AttackAbility: The ability that attacks an enemy. | Auszug |
| DefenseSingleAbility(IAction, out IAction?) | As CustomRotation.DefenseSingleAbility: The ability that defends a single character. Asks in this order, each under conditions of its own: SnakeScalesPvP, base.DefenseSingleAbility(). | Auszug |
| EmergencyAbility(IAction, out IAction?) | As CustomRotation.EmergencyAbility: Determines if an emergency ability can be used. | Auszug |
| GeneralGCD(out IAction?) | As CustomRotation.GeneralGCD: Attempts to use the General GCD action. | Auszug |

## VPR_Reborn

Rotation "Reborn", a ViperRotation. (abgeleitet)

[VPR_Reborn.Universal.cs](../../RotationSolver/Rotations/Melee/Viper/VPR_Reborn.Universal.cs) · [VPR_Reborn.cs](../../RotationSolver/Rotations/Melee/Viper/VPR_Reborn.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AntiKnockbackAbility(IAction, out IAction?) | A knockback and an interruptible cast are timed threats: they wait for a weave that does not clip, not for the follow-up abilities to be spent (A409). The same check as the timed Feint above. | 1× bestätigt |
| AttackAbility(IAction, out IAction?) | As CustomRotation.AttackAbility: The ability that attacks an enemy. Asks in this order, each under conditions of its own: SerpentsIrePvE, base.AttackAbility(). | Auszug |
| BurstMedicineWindow | From 5 seconds before Serpent's Ire comes off cooldown on, and while it stands ready (A342). | 1× bestätigt |
| CountDownAction(float) | The Balance's opener dashes with Slither at -0.5 s; only from beyond melee range (A347). | 1× bestätigt |
| DefenseAreaAbility(IAction, out IAction?) | As CustomRotation.DefenseAreaAbility: The ability that defends an area. Asks in this order, each under conditions of its own: SerpentsIrePvE, SustainMitigationDebuff(), FeintPvE, base.DefenseAreaAbility(). | Auszug |
| DefenseSingleAbility(IAction, out IAction?) | As CustomRotation.DefenseSingleAbility: The ability that defends a single character. Asks in this order, each under conditions of its own: SerpentsIrePvE, SustainMitigationDebuff(), FeintPvE, base.DefenseSingleAbility(). | Auszug |
| DisplayRotationStatus() | Draws whether no combo action is stored and which coil weaponskill the rotation has locked in. | beschrieben |
| EmergencyAbility(IAction, out IAction?) | As CustomRotation.EmergencyAbility: Determines if an emergency ability can be used. | Auszug |
| GeneralGCD(out IAction?) | As CustomRotation.GeneralGCD: Attempts to use the General GCD action. | Auszug |
| HasOwnAntiKnockbackGate | = true | abgeleitet |
| HasOwnInterruptGate | = true | abgeleitet |
| HealSingleAbility(IAction, out IAction?) | As CustomRotation.HealSingleAbility: The ability that heals a single character. Asks in this order, each under conditions of its own: SecondWindPvE, BloodbathPvE, base.HealSingleAbility(). | Auszug |
| InterruptAbility(IAction, out IAction?) | As CustomRotation.InterruptAbility: Determines if an interrupt ability can be used. Asks in this order, each under conditions of its own: LegSweepPvE, base.InterruptAbility(). | Auszug |
| MoveForwardAbility(IAction, out IAction?) | As CustomRotation.MoveForwardAbility: The ability that makes the character move forward. Asks in this order, each under conditions of its own: SlitherPvE, base.MoveForwardAbility(). | Auszug |
