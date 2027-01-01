# Rotations.Magical.Summoner

<!-- Written by function_docs.py; changes here are overwritten. -->

Basisklasse des Jobs Summoner mit seinen Aktionen und die Rotationen für ihn.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

## ChurinSMN.ChurinSMNPotions

SMN-specific potion manager that extends base potion logic with job-specific conditions. (1× bestätigt)

[ChurinSMN.cs](../../RotationSolver/Rotations/Magical/Summoner/ChurinSMN.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| IsConditionMet() | Lets the potion go only inside a demi and in the late weave window of the running GCD. It is therefore false during a countdown, whatever opener time is set, and it does not ask whether potions are enabled. | beschrieben |
| IsTimingValid(float) | Tells whether a planned potion time (seconds of combat) is open: from that time on for 59 s. | beschrieben |

## ChurinSMN.FightPreset

One of None, CruiserweightM4S, CruiserweightM3S, CruiserweightM2S, CruiserweightM1S. (abgeleitet)

[ChurinSMN.cs](../../RotationSolver/Rotations/Magical/Summoner/ChurinSMN.cs)

## ChurinSMN.SummonOrderType

One of TopazEmeraldRuby, TopazRubyEmerald, EmeraldTopazRuby, EmeraldRubyTopaz, RubyEmeraldTopaz, RubyTopazEmerald. (abgeleitet)

[ChurinSMN.cs](../../RotationSolver/Rotations/Magical/Summoner/ChurinSMN.cs)

## SMN_DefaultPvP

Rotation "Default PVP", a SummonerRotation. (abgeleitet)

[SMN_Default.PVP.cs](../../RotationSolver/Rotations/Magical/Summoner/SMN_Default.PVP.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AttackAbility(IAction, out IAction?) | As CustomRotation.AttackAbility: The ability that attacks an enemy. Asks in this order, each under conditions of its own: RustPvP, PhantomDartPvP, DeathflarePvP, BrandOfPurgatoryPvP, NecrotizePvP, CrimsonCyclonePvP, base.AttackAbility(). | Auszug |
| DefenseSingleAbility(IAction, out IAction?) | As CustomRotation.DefenseSingleAbility: The ability that defends a single character. Asks in this order, each under conditions of its own: RadiantAegisPvP, base.DefenseSingleAbility(). | Auszug |
| GeneralGCD(out IAction?) | As CustomRotation.GeneralGCD: Attempts to use the General GCD action. | Auszug |

## SMN_Reborn.SummonOrderType

One of TopazEmeraldRuby, TopazRubyEmerald, EmeraldTopazRuby, RubyEmeraldTopaz. (abgeleitet)

[SMN_Reborn.cs](../../RotationSolver/Rotations/Magical/Summoner/SMN_Reborn.cs)

## SMN_Reborn.SwiftcastMovementPriority

One of LastResort = 0, First = 2. (abgeleitet)

[SMN_Reborn.cs](../../RotationSolver/Rotations/Magical/Summoner/SMN_Reborn.cs)

## SummonerRotation.SearingPhase

Which burst phase the Summoner is standing in, if any. Kinds, not positions: Solar occupies two of the four demi slots in a cycle, and whoever holds it holds both. (1× bestätigt)

[SummonerRotation.Universal.cs](../../RotationSolver/Rotations/Magical/Summoner/SummonerRotation.Universal.cs)
