# Rotations.Melee.Reaper

<!-- Written by function_docs.py; changes here are overwritten. -->

Basisklasse des Jobs Reaper mit seinen Aktionen und die Rotationen für ihn.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

## RPR_DefaultPvP

Rotation "Default PVP", a ReaperRotation. (abgeleitet)

[RPR_Default.PVP.cs](../../RotationSolver/Rotations/Melee/Reaper/RPR_Default.PVP.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AttackAbility(IAction, out IAction?) | As CustomRotation.AttackAbility: The ability that attacks an enemy. Asks in this order, each under conditions of its own: LemuresSlicePvP, DeathWarrantPvP, GrimSwathePvP, base.AttackAbility(). | Auszug |
| DefenseSingleAbility(IAction, out IAction?) | As CustomRotation.DefenseSingleAbility: The ability that defends a single character. Asks in this order, each under conditions of its own: ArcaneCrestPvP, base.DefenseSingleAbility(). | Auszug |
| EmergencyAbility(IAction, out IAction?) | As CustomRotation.EmergencyAbility: Determines if an emergency ability can be used. Asks in this order, each under conditions of its own: FateSealedPvP, BloodbathPvP, SwiftPvP, SmitePvP, base.EmergencyAbility(). | Auszug |
| GeneralGCD(out IAction?) | As CustomRotation.GeneralGCD: Attempts to use the General GCD action. | Auszug |

## RPR_Reborn

Rotation "Reborn", a ReaperRotation. (abgeleitet)

[RPR_Reborn.Area.cs](../../RotationSolver/Rotations/Melee/Reaper/RPR_Reborn.Area.cs) · [RPR_Reborn.Shroud.cs](../../RotationSolver/Rotations/Melee/Reaper/RPR_Reborn.Shroud.cs) · [RPR_Reborn.Universal.cs](../../RotationSolver/Rotations/Melee/Reaper/RPR_Reborn.Universal.cs) · [RPR_Reborn.cs](../../RotationSolver/Rotations/Melee/Reaper/RPR_Reborn.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AntiKnockbackAbility(IAction, out IAction?) | A knockback and an interruptible cast are timed threats: they wait for a weave that does not clip, not for the end of the combo, which let the knockback land and the cast finish (A409). The same as the timed Feint above. | 1× bestätigt |
| ArcaneCircleSoon | = !HasArcaneCircle && Presses(ArcaneCirclePvE, inBurst: true) && ArcaneCirclePvE.Cooldown.WillHaveOneCharge(EnshroudArcaneCircleWindow + 9f) | abgeleitet |
| AreaReapPays(IBaseAction, IBaseAction, IBaseAction) | Whether Guillotine or Executioner's Guillotine, asked after its CanUse, goes ahead of the single-target reaps: unless Gallows or Gibbet beats it on the enemies it hits; that takes its enhancing status and its side, where the Reaper stands … | beschrieben |
| AtIdealPositional | True when the player stands where the next Gibbet or Gallows hits its positional: the rear with Enhanced Gallows, the flank with Enhanced Gibbet, either one without both. Also true without a target. | beschrieben |
| AttackAbility(IAction, out IAction?) | As CustomRotation.AttackAbility: The ability that attacks an enemy. | Auszug |
| BeatsFromItsSide(IBaseAction, EnemyPositional, IBaseAction) | Whether the enhanced single-target reap can go from its side now and deals more than the area on all it hits. | beschrieben |
| BurstMedicineWindow | In front of Arcane Circle where Death's Design is renewed for it early, otherwise under it. | 1× bestätigt |
| CommunioStillComes | Whether Communio can still be cast before Enshroud ends if this GCD goes to another action. | beschrieben |
| CountDownAction(float) | Returns Harpe once the seconds left fall below its cast time plus CountDownAhead, before that Soulsow if usable, otherwise the base choice. | beschrieben |
| DefenseAreaAbility(IAction, out IAction?) | As CustomRotation.DefenseAreaAbility: The ability that defends an area. Asks in this order, each under conditions of its own: GluttonyPvE, EnshroudPvE, SustainMitigationDebuff(), FeintPvE, base.DefenseAreaAbility(). | Auszug |
| DefenseSingleAbility(IAction, out IAction?) | As CustomRotation.DefenseSingleAbility: The ability that defends a single character. | Auszug |
| GeneralGCD(out IAction?) | As CustomRotation.GeneralGCD: Attempts to use the General GCD action. | Auszug |
| HarvestMoonGoes(bool, out IAction?) | Harvest Moon, as an area attack on the number of enemies it asks for or on whatever it can reach. | beschrieben |
| HasExecutioner | The game's Executioner, where RSR presses one of its strikes: switched off, it stands its whole time and would keep the combo back (A1858). | beschrieben |
| HasImmortalSacrifice | The game's Immortal Sacrifice, where RSR presses Plentiful Harvest: switched off, it stands its whole time and would keep Blood Stalk back (A1858). | beschrieben |
| HasOwnAntiKnockbackGate | = true | abgeleitet |
| HasOwnInterruptGate | = true | abgeleitet |
| HealSingleAbility(IAction, out IAction?) | As CustomRotation.HealSingleAbility: The ability that heals a single character. Asks in this order, each under conditions of its own: SecondWindPvE, BloodbathPvE, base.HealSingleAbility(). | Auszug |
| InterruptAbility(IAction, out IAction?) | As CustomRotation.InterruptAbility: Determines if an interrupt ability can be used. Asks in this order, each under conditions of its own: LegSweepPvE, base.InterruptAbility(). | Auszug |
| IsPartyBurst | A raid buff of another member that raises the player's own hit, read from its status text (concept 03, "K3", A1457). | 1× bestätigt |
| IsPartyMedicated | = StatusHelper.AnyPartyMemberHasStatus(false, StatusID.Medicated) | abgeleitet |
| MoveBackAbility(IAction, out IAction?) | As CustomRotation.MoveBackAbility: The ability that makes the character move back. Asks in this order, each under conditions of its own: HellsEgressPvE, base.MoveBackAbility(). | Auszug |
| MoveForwardAbility(IAction, out IAction?) | As CustomRotation.MoveForwardAbility: The ability that makes the character move forward. Asks in this order, each under conditions of its own: HellsIngressPvE, base.MoveForwardAbility(). | Auszug |
| ShouldUsePerfectio() | Returns whether Perfectio may go now: always with HoldPerfectio off, else in Arcane Circle, before Perfectio Parata runs out, when the target is beyond 3 yalms, or under raid buffs, medicine or a dying target as their options allow. | beschrieben |
| ShroudKeptForEnshroud(int) | Whether at least shroud Shroud stands for an Enshroud RSR presses. | beschrieben |

## RPR_Reborn.ArcaneCircleOpener

One of Balance, ZeroGCD. (abgeleitet)

[RPR_Reborn.cs](../../RotationSolver/Rotations/Melee/Reaper/RPR_Reborn.cs)

## RPR_Reborn.PoolingType

One of None, Standard, Invasive. (abgeleitet)

[RPR_Reborn.cs](../../RotationSolver/Rotations/Melee/Reaper/RPR_Reborn.cs)
