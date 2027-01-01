# Rotations.Healer.Sage

<!-- Written by function_docs.py; changes here are overwritten. -->

Basisklasse des Jobs Sage mit seinen Aktionen und die Rotationen für ihn.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

## BeirutaSGE.CountdownShieldStrategy

One of None, EukrasianPrognosis, ZoeEukrasianPrognosis, EukrasianDiagnosisKardionTank, EukrasianDiagnosisBothTanks. (abgeleitet)

[BeirutaSGE.cs](../../RotationSolver/Rotations/Healer/Sage/BeirutaSGE.cs)

## BeirutaSGE.KardiaSwapMode

One of None, TanksOnly, Everyone. (abgeleitet)

[BeirutaSGE.cs](../../RotationSolver/Rotations/Healer/Sage/BeirutaSGE.cs)

## BeirutaSGE.OpenerStrategy

One of ToxikonOpener, PneumaOpener. (abgeleitet)

[BeirutaSGE.cs](../../RotationSolver/Rotations/Healer/Sage/BeirutaSGE.cs)

## BeirutaSGE.PhlegmaOpenerTiming

One of ZeroSeconds, ThreeSeconds, SixSeconds. (abgeleitet)

[BeirutaSGE.cs](../../RotationSolver/Rotations/Healer/Sage/BeirutaSGE.cs)

## BeirutaSGE.PotTiming

One of Opener, TwoMinutes. (abgeleitet)

[BeirutaSGE.cs](../../RotationSolver/Rotations/Healer/Sage/BeirutaSGE.cs)

## BeirutaSGE.SwiftcastMovementPriority

One of LastResort = 0, First = 2. (abgeleitet)

[BeirutaSGE.cs](../../RotationSolver/Rotations/Healer/Sage/BeirutaSGE.cs)

## BeirutaSGE.TaurocholeUsage

One of Off, TanksOnly, Anyone. (abgeleitet)

[BeirutaSGE.cs](../../RotationSolver/Rotations/Healer/Sage/BeirutaSGE.cs)

## BeirutaSGE.ZoeUsage

One of AutoPneuma, SignalOnly. (abgeleitet)

[BeirutaSGE.cs](../../RotationSolver/Rotations/Healer/Sage/BeirutaSGE.cs)

## SGE_DefaultPVP

Rotation "Default PVP", a SageRotation. (abgeleitet)

[SGE_Default.PVP.cs](../../RotationSolver/Rotations/Healer/Sage/SGE_Default.PVP.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AttackAbility(IAction, out IAction?) | As CustomRotation.AttackAbility: The ability that attacks an enemy. Asks in this order, each under conditions of its own: DiabrosisPvP, ToxikonIiPvP, ToxikonPvP, base.AttackAbility(). | Auszug |
| DefenseSingleGCD(out IAction?) | As CustomRotation.DefenseSingleGCD: Attempts to use the Defense Single GCD action. Asks in this order, each under conditions of its own: StoneskinIiPvP, base.DefenseSingleGCD(). | Auszug |
| EmergencyAbility(IAction, out IAction?) | As CustomRotation.EmergencyAbility: Determines if an emergency ability can be used. Asks in this order, each under conditions of its own: KardiaPvP, base.EmergencyAbility(). | Auszug |
| GeneralGCD(out IAction?) | As CustomRotation.GeneralGCD: Attempts to use the General GCD action. Asks in this order, each under conditions of its own: PsychePvP, PneumaPvP, PhlegmaIiiPvP, EukrasiaPvP, DosisIiiPvP, base.GeneralGCD(). | Auszug |
| HealSingleGCD(out IAction?) | As CustomRotation.HealSingleGCD: Offers the single-target heal GCD of a rotation, for a rotation to override; the base offers none and returns false. Asks in this order, each under conditions of its own: HaelanPvP, base.HealSingleGCD(). | Auszug |

## SGE_Reborn.OpenerStrategy

One of ToxikonOpener, PneumaOpener. (abgeleitet)

[SGE_Reborn.cs](../../RotationSolver/Rotations/Healer/Sage/SGE_Reborn.cs)
