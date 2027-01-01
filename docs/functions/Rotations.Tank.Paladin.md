# Rotations.Tank.Paladin

<!-- Written by function_docs.py; changes here are overwritten. -->

Basisklasse des Jobs Paladin mit seinen Aktionen und die Rotationen für ihn.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

## PLD_DefaultPvP

Rotation "Default PVP", a PaladinRotation. (abgeleitet)

[PLD_Default.PVP.cs](../../RotationSolver/Rotations/Tank/Paladin/PLD_Default.PVP.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AttackAbility(IAction, out IAction?) | As CustomRotation.AttackAbility: The ability that attacks an enemy. Asks in this order, each under conditions of its own: HolySheltronPvP, RampagePvP, FullSwingPvP, ImperatorPvP, IntervenePvP, base.AttackAbility(). | Auszug |
| DefenseSingleAbility(IAction, out IAction?) | As CustomRotation.DefenseSingleAbility: The ability that defends a single character. Asks in this order, each under conditions of its own: RampartPvP, HolySheltronPvP, base.DefenseSingleAbility(). | Auszug |
| GeneralAbility(IAction, out IAction?) | As CustomRotation.GeneralAbility: The ability that can be used anywhere. Asks in this order, each under conditions of its own: GuardianPvP, base.GeneralAbility(). | Auszug |
| GeneralGCD(out IAction?) | As CustomRotation.GeneralGCD: Attempts to use the General GCD action. | Auszug |

## PLD_DefaultPvP.GuardianUsage

One of NoGuardianUse, GuardianFree, HallowedGuardianFree. (abgeleitet)

[PLD_Default.PVP.cs](../../RotationSolver/Rotations/Tank/Paladin/PLD_Default.PVP.cs)

## PLD_Reborn

Rotation "Reborn", a PaladinRotation. (abgeleitet)

[PLD_Reborn.TankProtection.cs](../../RotationSolver/Rotations/Tank/Paladin/PLD_Reborn.TankProtection.cs) · [PLD_Reborn.Universal.cs](../../RotationSolver/Rotations/Tank/Paladin/PLD_Reborn.Universal.cs) · [PLD_Reborn.cs](../../RotationSolver/Rotations/Tank/Paladin/PLD_Reborn.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AttackAbility(IAction, out IAction?) | As CustomRotation.AttackAbility: The ability that attacks an enemy. Asks in this order, each under conditions of its own: BladeOfHonorPvE, CircleOfScornPvE, ExpiacionPvE, SpiritsWithinPvE, IntervenePvE, base.AttackAbility(). | Auszug |
| BurstMedicineWindow | = HasFightOrFlight | abgeleitet |
| CanHealSingleSpell | = base.CanHealSingleSpell && GcdHealsAllowed(GCDHeal) | abgeleitet |
| CountDownAction(float) | Returns Holy Spirit once the seconds left fall below its cast time plus CountDownAhead, before that Divine Veil with DivineVeilCountdown on, otherwise the base choice. | beschrieben |
| DefenseAreaAbility(IAction, out IAction?) | As CustomRotation.DefenseAreaAbility: The ability that defends an area. Asks in this order, each under conditions of its own: base.DefenseAreaAbility(), DivineVeilPvE, PassageOfArmsPvE, UseReprisal(), base.DefenseAreaAbility(). | Auszug |
| DefenseSingleAbility(IAction, out IAction?) | As CustomRotation.DefenseSingleAbility: The ability that defends a single character. | Auszug |
| DisplayRotationStatus() | ImGui.Text($"Use Oath: {UseOath(out \_)}"); | abgeleitet |
| EmergencyAbility(IAction, out IAction?) | As CustomRotation.EmergencyAbility: Determines if an emergency ability can be used. | Auszug |
| GeneralAbility(IAction, out IAction?) | As CustomRotation.GeneralAbility: The ability that can be used anywhere. Asks in this order, each under conditions of its own: UseOath(), base.GeneralAbility(). | Auszug |
| GeneralGCD(out IAction?) | As CustomRotation.GeneralGCD: Attempts to use the General GCD action. | Auszug |
| HasOwnArmsLengthPullRule | = true | abgeleitet |
| HealSingleGCD(out IAction?) | As CustomRotation.HealSingleGCD: Offers the single-target heal GCD of a rotation, for a rotation to override; the base offers none and returns false. Asks in this order, each under conditions of its own: ClemencyPvE, base.HealSingleGCD(). | Auszug |
| InterventionBelow(float, bool, out IAction?) | Offers Intervention on the member most in danger at or below the threshold; without alsoWithoutStance only on members in tank stance. | beschrieben |
| MoveForwardAbility(IAction, out IAction?) | As CustomRotation.MoveForwardAbility: The ability that makes the character move forward. Asks in this order, each under conditions of its own: IntervenePvE, base.MoveForwardAbility(). | Auszug |
| MyInterruptGCD(out IAction?) | As CustomRotation.MyInterruptGCD: Attempts to use the Interrupt GCD action. Asks in this order, each under conditions of its own: ShieldBashPvE, base.MyInterruptGCD(). | Auszug |
| UseOath(out IAction?) | Spends Oath Gauge: Intervention first, on a member in tank stance at or below the set HP share, then Holy Sheltron on the paladin, or Sheltron before Holy Sheltron is learned. | beschrieben |
