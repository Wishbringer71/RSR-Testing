# Rotations.Tank.Gunbreaker

<!-- Written by function_docs.py; changes here are overwritten. -->

Basisklasse des Jobs Gunbreaker mit seinen Aktionen und die Rotationen für ihn.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

## GNB_DefaultPvP

Rotation "Default PVP", a GunbreakerRotation. (abgeleitet)

[GNB_Default.PVP.cs](../../RotationSolver/Rotations/Tank/Gunbreaker/GNB_Default.PVP.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AttackAbility(IAction, out IAction?) | As CustomRotation.AttackAbility: The ability that attacks an enemy. | Auszug |
| DefenseSingleAbility(IAction, out IAction?) | As CustomRotation.DefenseSingleAbility: The ability that defends a single character. Asks in this order, each under conditions of its own: HeartOfCorundumPvP, RampartPvP, base.DefenseSingleAbility(). | Auszug |
| EmergencyAbility(IAction, out IAction?) | As CustomRotation.EmergencyAbility: Determines if an emergency ability can be used. Asks in this order, each under conditions of its own: HeartOfCorundumPvP, base.EmergencyAbility(). | Auszug |
| GeneralGCD(out IAction?) | As CustomRotation.GeneralGCD: Attempts to use the General GCD action. | Auszug |
| ReadyToRock() | Returns true while a stronger PvP follow-up is waiting (Savage Claw, Wicked Talon or Hypervelocity), so that Burst Strike and the basic combo hold. | beschrieben |
| ReadyToRoll() | Returns true while a PvP Continuation ability of the gnashing combo or Fated Circle is waiting, so that the gnashing combo and Fated Circle hold until it is spent. | beschrieben |

## GNB_Reborn

Rotation "Reborn", a GunbreakerRotation. (abgeleitet)

[GNB_Reborn.HealTarget.cs](../../RotationSolver/Rotations/Tank/Gunbreaker/GNB_Reborn.HealTarget.cs) · [GNB_Reborn.Universal.cs](../../RotationSolver/Rotations/Tank/Gunbreaker/GNB_Reborn.Universal.cs) · [GNB_Reborn.cs](../../RotationSolver/Rotations/Tank/Gunbreaker/GNB_Reborn.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AttackAbility(IAction, out IAction?) | As CustomRotation.AttackAbility: The ability that attacks an enemy. | Auszug |
| BurstMedicineWindow | = HasNoMercy | abgeleitet |
| CartridgeSpender(int, out IAction?) | A cartridge on Fated Circle where its own count of enemies is met (2 by default, the reference's too), otherwise on Burst Strike: the same spend, one hit on everybody around instead of a bigger one on the target. | 1× bestätigt |
| ChainOutdamagesAreaCombo(int) | The Gnashing Fang chain with its continuations once learned, for the count of enemies below Fated Circle. | 1× bestätigt |
| CountDownAction(float) | Returns Lightning Shot at the very end of the countdown, the burst medicine shortly before that, otherwise the base choice. remainTime is in seconds. | beschrieben |
| DefenseAreaAbility(IAction, out IAction?) | As CustomRotation.DefenseAreaAbility: The ability that defends an area. Asks in this order, each under conditions of its own: base.DefenseAreaAbility(), HeartOfLightPvE, ReprisalPvE, base.DefenseAreaAbility(). | Auszug |
| DefenseSingleAbility(IAction, out IAction?) | As CustomRotation.DefenseSingleAbility: The ability that defends a single character. | Auszug |
| EmergencyAbility(IAction, out IAction?) | As CustomRotation.EmergencyAbility: Determines if an emergency ability can be used. Asks in this order, each under conditions of its own: JugularRipPvE, AbdomenTearPvE, EyeGougePvE, HypervelocityPvE, FatedBrandPvE, base.EmergencyAbility(). | Auszug |
| EnemiesAroundMe() | Returns the enemies around the gunbreaker, where Fated Circle and the Demon Slice combo strike, counted by Demon Slice's own target selection, so an empty gauge does not matter. | beschrieben |
| GeneralGCD(out IAction?) | As CustomRotation.GeneralGCD: Attempts to use the General GCD action. | Auszug |
| GnashingFangStartsIn(int) | The reference's count once Fated Circle is learned, before that by the damage of both. | 1× bestätigt |
| HasOwnArmsLengthPullRule | = true | abgeleitet |
| HealSingleAbility(IAction, out IAction?) | As CustomRotation.HealSingleAbility: The ability that heals a single character. Asks in this order, each under conditions of its own: base.HealSingleAbility(), HeartForCriticalMember(), AuroraPvE, base.HealSingleAbility(). | Auszug |
| HeartForCriticalMember(out IAction?) | Heart of Corundum as a heal: below half health Catharsis of Corundum restores HP at once, so a member in the critical class gets it without a tankbuster, under "Full target usage" alone. | 1× bestätigt |
| MoveForwardAbility(IAction, out IAction?) | As CustomRotation.MoveForwardAbility: The ability that makes the character move forward. Asks in this order, each under conditions of its own: TrajectoryPvE, base.MoveForwardAbility(). | Auszug |
| OutdamagesAreaCombo(int, ActionID) | = OutdamagesAreaCombo(pack, 0f, single) | abgeleitet |
| OutdamagesAreaCombo(int, float, ReadOnlySpan\<ActionID\>) | Whether these GCDs on one enemy, with what their follow-ups add, deal more than as many GCDs of the Demon Slice combo on the pack, by the tooltips of the running patch; true where a text states no potency, which keeps the single target. | 1× bestätigt |
| SonicBreakWorthIn(int) | Sonic Break by the reference's counts: up to 5 enemies; at 4 and 5 only where the target it was just chosen for lives its whole stated duration by its measured time to kill, at 3 half of it; while that time is unknown, as before. | 1× bestätigt |

## GNB_Reborn.AuroraUsageStrategy

One of Fullusage, TankbusterTarget, SelfOnly. (abgeleitet)

[GNB_Reborn.cs](../../RotationSolver/Rotations/Tank/Gunbreaker/GNB_Reborn.cs)

## GNB_Reborn.HeartOfStoneStrategy

One of Fullusage, TankbusterTarget, SelfOnly. (abgeleitet)

[GNB_Reborn.cs](../../RotationSolver/Rotations/Tank/Gunbreaker/GNB_Reborn.cs)
