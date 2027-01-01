# Rotations.Magical.Pictomancer

<!-- Written by function_docs.py; changes here are overwritten. -->

Basisklasse des Jobs Pictomancer mit seinen Aktionen und die Rotationen für ihn.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

## BeirutaPCT.FirstPotionTiming

One of Opener, SecondBurst. (abgeleitet)

[BeirutaPCT.cs](../../RotationSolver/Rotations/Magical/Pictomancer/BeirutaPCT.cs)

## BeirutaPCT.OpenWindowMode

One of Balance, ZeroGcd. (abgeleitet)

[BeirutaPCT.cs](../../RotationSolver/Rotations/Magical/Pictomancer/BeirutaPCT.cs)

## BeirutaPCT.Phase112

One of None, Armed, Filler, Second. (abgeleitet)

[BeirutaPCT.cs](../../RotationSolver/Rotations/Magical/Pictomancer/BeirutaPCT.cs)

## BeirutaPCT.SwiftcastMovementPriority

One of LastResort = 0, First = 2. (abgeleitet)

[BeirutaPCT.cs](../../RotationSolver/Rotations/Magical/Pictomancer/BeirutaPCT.cs)

## PCT_DefaultPvP

Rotation "Default PvP", a PictomancerRotation. (abgeleitet)

[PCT_Default.PVP.cs](../../RotationSolver/Rotations/Magical/Pictomancer/PCT_Default.PVP.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AttackAbility(IAction, out IAction?) | As CustomRotation.AttackAbility: The ability that attacks an enemy. | Auszug |
| DefenseSingleAbility(IAction, out IAction?) | As CustomRotation.DefenseSingleAbility: The ability that defends a single character. Asks in this order, each under conditions of its own: TemperaCoatPvP, TemperaGrassaPvP, base.DefenseSingleAbility(). | Auszug |
| GeneralGCD(out IAction?) | As CustomRotation.GeneralGCD: Attempts to use the General GCD action. | Auszug |

## PCT_Reborn

Rotation "Reborn", a PictomancerRotation. (abgeleitet)

[PCT_Reborn.StarryHold.cs](../../RotationSolver/Rotations/Magical/Pictomancer/PCT_Reborn.StarryHold.cs) · [PCT_Reborn.Universal.cs](../../RotationSolver/Rotations/Magical/Pictomancer/PCT_Reborn.Universal.cs) · [PCT_Reborn.cs](../../RotationSolver/Rotations/Magical/Pictomancer/PCT_Reborn.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AttackAbility(IAction, out IAction?) | As CustomRotation.AttackAbility: The ability that attacks an enemy. | Auszug |
| BurstMedicineWindow | = HasStarryMuse | abgeleitet |
| CountDownAction(float) | Defines logic for actions to take during the countdown before combat starts. | 1× bestätigt |
| CreaturesWaitForStarry | The portrait and the last charge of the muses go under Starry Muse, where the raid buffs lie too (concept 01, "PCT", A1476), the portrait while it is no further off than the recast the portraits share, the muse while MuseReachesStarry. | beschrieben |
| DefenseAreaAbility(IAction, out IAction?) | As CustomRotation.DefenseAreaAbility: The ability that defends an area. Asks in this order, each under conditions of its own: TemperaCoatPvE, TemperaGrassaPvE, UseAddle(), base.DefenseAreaAbility(). | Auszug |
| DefenseSingleAbility(IAction, out IAction?) | As CustomRotation.DefenseSingleAbility: The ability that defends a single character. Asks in this order, each under conditions of its own: TemperaCoatPvE, UseAddle(), base.DefenseSingleAbility(). | Auszug |
| DrawMotifs(out IAction?) | Paints motifs in time for their muse. | beschrieben |
| DrawMotifWithSwiftcast(out IAction?) | Under Swiftcast with a canvas empty it paints the one motif chosen in the settings, skipping the cast check for it, so it also goes while moving. Any other missing motif is not painted here. | beschrieben |
| EmergencyAbility(IAction, out IAction?) | As CustomRotation.EmergencyAbility: Determines if an emergency ability can be used. Asks in this order, each under conditions of its own: SwiftcastPvE, base.EmergencyAbility(). | Auszug |
| GeneralAbility(IAction, out IAction?) | As CustomRotation.GeneralAbility: The ability that can be used anywhere. Asks in this order, each under conditions of its own: TemperaGrassaPvE, base.GeneralAbility(). | Auszug |
| GeneralGCD(out IAction?) | As CustomRotation.GeneralGCD: Attempts to use the General GCD action. | Auszug |
| InBurstStatus | = StatusHelper.PlayerHasStatus(true, StatusID.StarryMuse) | abgeleitet |
| MoveForwardAbility(IAction, out IAction?) | As CustomRotation.MoveForwardAbility: The ability that makes the character move forward. Asks in this order, each under conditions of its own: SmudgePvE, base.MoveForwardAbility(). | Auszug |
| MuseReachesStarry | Whether Starry Muse is back within its own duration, the bound for holding the last charge of the muses: one that goes earlier recharges into the window, and a held one is lost more often to the end of a fight (pictomancer\_muse\_model.py … | beschrieben |
| PaintWhileMoving(out IAction?) | Picks an instant GCD while moving without Swiftcast: the hammer combo, then, by option, Comet in Black before Holy in White. | beschrieben |
| RefreshMotifsAsFallback(out IAction?) | Paints any missing motif, creature first, then Hammer, then Starry Sky, once no other GCD could be used. It keeps no time for the muses and does not check for Starry Muse. | beschrieben |
| SpendPaint(out IAction?) | Spends paint that would overflow, then falls to the colour spells. | beschrieben |
| UseOpenerAndPriority(out IAction?) | Picks what goes before motifs and colour spells. | beschrieben |
