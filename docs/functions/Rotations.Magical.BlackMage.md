# Rotations.Magical.BlackMage

<!-- Written by function_docs.py; changes here are overwritten. -->

Basisklasse des Jobs Black Mage mit seinen Aktionen und die Rotationen für ihn.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

## BLM_DefaultPVP

Rotation "Default PVP", a BlackMageRotation. (abgeleitet)

[BLM_Default.PVP.cs](../../RotationSolver/Rotations/Magical/BlackMage/BLM_Default.PVP.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AttackAbility(IAction, out IAction?) | As CustomRotation.AttackAbility: The ability that attacks an enemy. Asks in this order, each under conditions of its own: RustPvP, PhantomDartPvP, LethargyPvP, base.AttackAbility(). | Auszug |
| DefenseSingleAbility(IAction, out IAction?) | As CustomRotation.DefenseSingleAbility: The ability that defends a single character. Asks in this order, each under conditions of its own: WreathOfIcePvP, base.DefenseSingleAbility(). | Auszug |
| GeneralAbility(IAction, out IAction?) | As CustomRotation.GeneralAbility: The ability that can be used anywhere. Asks in this order, each under conditions of its own: WreathOfFirePvP, base.GeneralAbility(). | Auszug |
| GeneralGCD(out IAction?) | As CustomRotation.GeneralGCD: Attempts to use the General GCD action. | Auszug |

## BLM_Reborn.OpenerChoice

One of Standard57, AltFlare. (abgeleitet)

[BLM_Reborn.cs](../../RotationSolver/Rotations/Magical/BlackMage/BLM_Reborn.cs)

## Rabbs_BLM

Rotation "Rabbs Blackest Mage", a BlackMageRotation. (abgeleitet)

[RabbsBLM.cs](../../RotationSolver/Rotations/Magical/BlackMage/RabbsBLM.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AttackAbility(IAction, out IAction?) | As CustomRotation.AttackAbility: The ability that attacks an enemy. | Auszug |
| CountDownAction(float) | Returns Fire III timed to land at the pull, or Swiftcast when the player is moving and it is too late for the hard cast. Falls to the base action, also when the countdown setting is off. | beschrieben |
| DefenseAreaAbility(IAction, out IAction?) | As CustomRotation.DefenseAreaAbility: The ability that defends an area. Asks in this order, each under conditions of its own: ManawardPvE, base.DefenseAreaAbility(). | Auszug |
| DefenseSingleAbility(IAction, out IAction?) | As CustomRotation.DefenseSingleAbility: The ability that defends a single character. Asks in this order, each under conditions of its own: ManawardPvE, AddlePvE, base.DefenseSingleAbility(). | Auszug |
| DisplayRotationStatus() | Draws raw debug values in the status window: GCD time, last action id, MP, cast state and Flare target count, followed by the base display. | beschrieben |
| EmergencyAbility(IAction, out IAction?) | As CustomRotation.EmergencyAbility: Determines if an emergency ability can be used. | Auszug |
| GeneralAbility(IAction, out IAction?) | As CustomRotation.GeneralAbility: The ability that can be used anywhere. Asks in this order, each under conditions of its own: LeyLinesPvE, base.GeneralAbility(). | Auszug |
| GeneralGCD(out IAction?) | As CustomRotation.GeneralGCD: Attempts to use the General GCD action. | Auszug |
| GetAoeCount(IBaseAction) | Returns the most enemies the action would hit around any visible target in range; in manual mode only around the current target, 0 without one. Automatic mode measures with the centre's hitbox, not that of the enemy hit. | beschrieben |
| GetTimeSinceNoHostilesInCombat() | Returns the seconds since no enemy has been in maximum range during combat, 0 otherwise. Starts and stops its own timer, so the time counts from the first call that found none. | beschrieben |
| IsAnyBossinRange | True when any current hostile target counts as a boss by its icon or time to kill. Checks no distance of its own. | beschrieben |
| IsBurstReady | True when the burst setting's condition holds: a raid buff in the party, the first 15 seconds of an even combat minute, or always. False for Never and for the cap-prevention mode. | beschrieben |
| IsCurrentTargetBoss | = CurrentTarget is not null && (CurrentTarget.IsBossFromIcon() \|\| CurrentTarget.IsBossFromTTK()) | abgeleitet |
| IsInOpener | = IsOpenerChosen && CombatTime \> 0 && CombatTime \< 60 && InCombat && !StatusHelper.PlayerHasStatus(false, StatusID.BrinkOfDeath, StatusID.Weakness) | abgeleitet |
| IsOpenerChosen | = (When2Open == OpenWhen.BossIsTarget && IsCurrentTargetBoss) \|\| (When2Open == OpenWhen.BossInRoom && IsAnyBossinRange) \|\| When2Open == OpenWhen.Allday | abgeleitet |
| IsPartyBurst | = StatusHelper.AnyPartyMemberHasStatus(false, burstStatusIds) | abgeleitet |
| IsPartyMedicated | = StatusHelper.AnyPartyMemberHasStatus(false, StatusID.Medicated) | abgeleitet |
| IsPotReady | True when the potion setting's condition holds: a medicated party member, the first 15 seconds of an even combat minute, or always. False for Never. | beschrieben |
| MissingThunderAoE | Checks if the Thunder DoT is missing on at least 3 enemies within AoE range. | 1× bestätigt |
| MoveBackAbility(IAction, out IAction?) | As CustomRotation.MoveBackAbility: The ability that makes the character move back. Asks in this order, each under conditions of its own: BetweenTheLinesPvE, base.MoveBackAbility(). | Auszug |
| MoveForwardAbility(IAction, out IAction?) | As CustomRotation.MoveForwardAbility: The ability that makes the character move forward. Asks in this order, each under conditions of its own: AetherialManipulationPvE, base.MoveForwardAbility(). | Auszug |
| ShouldLeyLine | True when Ley Lines should be used: not already standing, chosen as a burst ability, and either at full charges in the cap-prevention mode or with a charge in the chosen burst window. | beschrieben |
| ShouldThunder | True when Thunder should be cast with Thunderhead up: in the opener within a fixed window of GCDs, on three or more targets when enough lack the DoT, otherwise when the target's DoT is missing or nearly over. | beschrieben |
| ShouldTranspose | Decides whether Transpose is due at level 100: in downtime without Paradox or Thunderhead, after an instant filler on two or more targets, or on one target when the fire phase is spent or the ice phase complete. | beschrieben |
| ShouldTransposeLowLevel | Decides whether Transpose is due below level 99, by level bracket, target count, MP and element, or in downtime. False while Transpose recasts and always at level 99 and above. | beschrieben |
| ShouldXeno | True when a Polyglot stack should be spent: at three stacks, in the chosen burst window after the first minute if Xenoglossy is part of it, or at the fixed points of the chosen opener. | beschrieben |
| TargetHasThunderDebuff | = ThunderDuration.HasValue | abgeleitet |
| ThunderBuffAboutToFallOff | = ThunderDuration is \< 3.0 | abgeleitet |
| ThunderBuffMoreThan10 | = ThunderDuration is \> 10.0 | abgeleitet |
| ThunderDuration | Time remaining on Thunder DoT for the current target. Returns null if no target or no Thunder present. | 1× bestätigt |
| WillBeAbleToFlareStarMT | True when six Astral Soul stacks can be reached by at most two Flares with the current MP and Umbral Hearts, or Manafont is ready. | beschrieben |
| WillBeAbleToFlareStarST | True when six Astral Soul stacks can be reached by Fire IV with the current MP and Umbral Hearts, or Manafont is ready. Assumes fixed MP costs. | beschrieben |
| WillHave2PolyglotWithin2GCDs | = (PolyglotStacks == 1 && EnochianTime \< 2 \* 2.5) \|\| PolyglotStacks \>= 2 | abgeleitet |
| WillHave2PolyglotWithin6GCDs | = (PolyglotStacks == 1 && EnochianTime \< 6 \* 2.5) \|\| PolyglotStacks \>= 2 | abgeleitet |

## Rabbs_BLM.Burstchoice

One of Leylines, XenoOnly, Both. (abgeleitet)

[RabbsBLM.cs](../../RotationSolver/Rotations/Magical/BlackMage/RabbsBLM.cs)

## Rabbs_BLM.BurstWhen

One of Never, PreventCap, WithOthers, Q2M, Allday. (abgeleitet)

[RabbsBLM.cs](../../RotationSolver/Rotations/Magical/BlackMage/RabbsBLM.cs)

## Rabbs_BLM.Openchoice

One of Standard, AltFlare. (abgeleitet)

[RabbsBLM.cs](../../RotationSolver/Rotations/Magical/BlackMage/RabbsBLM.cs)

## Rabbs_BLM.OpenWhen

One of Never, BossInRoom, BossIsTarget, Allday. (abgeleitet)

[RabbsBLM.cs](../../RotationSolver/Rotations/Magical/BlackMage/RabbsBLM.cs)

## Rabbs_BLM.Potchoice

One of Never, WithOthers, Q2M, Allday. (abgeleitet)

[RabbsBLM.cs](../../RotationSolver/Rotations/Magical/BlackMage/RabbsBLM.cs)
