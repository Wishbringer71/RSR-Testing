# Rotations.Healer.WhiteMage

<!-- Written by function_docs.py; changes here are overwritten. -->

Basisklasse des Jobs White Mage mit seinen Aktionen und die Rotationen für ihn.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

## BeirutaWHM.BenedictionUsage

One of Off, CriticalOnly, CriticalAndWalkingDead. (abgeleitet)

[BeirutaWHM.cs](../../RotationSolver/Rotations/Healer/WhiteMage/BeirutaWHM.cs)

## BeirutaWHM.CountdownShieldStrategy

One of None, TankRegenBenison. (abgeleitet)

[BeirutaWHM.cs](../../RotationSolver/Rotations/Healer/WhiteMage/BeirutaWHM.cs)

## BeirutaWHM.PotTiming

One of Opener, TwoMinutes. (abgeleitet)

[BeirutaWHM.cs](../../RotationSolver/Rotations/Healer/WhiteMage/BeirutaWHM.cs)

## BeirutaWHM.PresenceOfMindOpenerTiming

One of ZeroSeconds, ThreeSeconds, SixSeconds. (abgeleitet)

[BeirutaWHM.cs](../../RotationSolver/Rotations/Healer/WhiteMage/BeirutaWHM.cs)

## BeirutaWHM.SwiftcastMovementPriority

One of LastResort = 0, First = 2, HealOnly = 3. (abgeleitet)

[BeirutaWHM.cs](../../RotationSolver/Rotations/Healer/WhiteMage/BeirutaWHM.cs)

## BeirutaWHM.ThinAirUsageStrategy

One of UseAllCharges, ReserveLastChargeForRaise, ReserveLastCharge. (abgeleitet)

[BeirutaWHM.cs](../../RotationSolver/Rotations/Healer/WhiteMage/BeirutaWHM.cs)

## WHM_DefaultPVP

Rotation "Default PVP", a WhiteMageRotation. (abgeleitet)

[WHM_Default.PVP.Defense.cs](../../RotationSolver/Rotations/Healer/WhiteMage/WHM_Default.PVP.Defense.cs) · [WHM_Default.PVP.cs](../../RotationSolver/Rotations/Healer/WhiteMage/WHM_Default.PVP.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AttackAbility(IAction, out IAction?) | As CustomRotation.AttackAbility: The ability that attacks an enemy. Asks in this order, each under conditions of its own: MiracleOfNaturePvP, SeraphStrikePvP, DiabrosisPvP, base.AttackAbility(). | Auszug |
| DefenseSingleAbility(IAction, out IAction?) | Without an affliction to lift, Aquaveil is a barrier for whom the measured course of HP brings into the critical class (concept 25, "PvP: Jobs", A1509). | 1× bestätigt |
| DefenseSingleGCD(out IAction?) | As CustomRotation.DefenseSingleGCD: Attempts to use the Defense Single GCD action. Asks in this order, each under conditions of its own: StoneskinIiPvP, base.DefenseSingleGCD(). | Auszug |
| EmergencyAbility(IAction, out IAction?) | As CustomRotation.EmergencyAbility: Determines if an emergency ability can be used. Asks in this order, each under conditions of its own: AquaveilPvP, PurifyPvP, base.EmergencyAbility(). | Auszug |
| EmergencyGCD(IAction?, out IAction?) | As CustomRotation.EmergencyGCD: Attempts to use the Emergency GCD action. Asks in this order, each under conditions of its own: AquaveilPvP, PurifyPvP, base.EmergencyGCD(). | Auszug |
| FallsUnderAquaveil | = static member =\> FallsWithin(member, ActionID.AquaveilPvP) | abgeleitet |
| GeneralGCD(out IAction?) | As CustomRotation.GeneralGCD: Attempts to use the General GCD action. Asks in this order, each under conditions of its own: AfflatusMiseryPvP, GlareIvPvP, GlareIiiPvP, base.GeneralGCD(). | Auszug |
| HealSingleGCD(out IAction?) | As CustomRotation.HealSingleGCD: Offers the single-target heal GCD of a rotation, for a rotation to override; the base offers none and returns false. | Auszug |
| TakesMiracle | Its effect text leaves out every other target: "no effect on players under an effect that nullifies status afflictions \[...\] or non-player combatants". | beschrieben |

## WHM_Reborn

Rotation "Reborn", a WhiteMageRotation. (abgeleitet)

[WHM_Reborn.HitResponse.cs](../../RotationSolver/Rotations/Healer/WhiteMage/WHM_Reborn.HitResponse.cs) · [WHM_Reborn.Universal.cs](../../RotationSolver/Rotations/Healer/WhiteMage/WHM_Reborn.Universal.cs) · [WHM_Reborn.cs](../../RotationSolver/Rotations/Healer/WhiteMage/WHM_Reborn.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AttackAbility(IAction, out IAction?) | As CustomRotation.AttackAbility: The ability that attacks an enemy. Asks in this order, each under conditions of its own: PresenceOfMindPvE, AssizePvE, base.AttackAbility(). | Auszug |
| BarrierOutlastsHolyStun() | True when a tank's full-absorb barrier will still stand when the next Holy's stun lands, with at least the configured number of enemies in Holy's radius, one of them still stunnable. Always false in a boss fight. | beschrieben |
| BurstMedicineWindow | = HasPresenceOfMind \|\| (!Presses(PresenceOfMindPvE) && GroupBurstWindow) | abgeleitet |
| CanHealAreaSpell | = base.CanHealAreaSpell && GcdHealsAllowed(GCDHeal) | abgeleitet |
| CanHealSingleSpell | = base.CanHealSingleSpell && GcdHealsAllowed(GCDHeal) | abgeleitet |
| CountDownAction(float) | Returns the pre-pull action by the seconds left: Stone once its cast time plus lead is reached, burst medicine under 3 s, and between 5 and 3 s Regen or Divine Benison on the tank if the setting is on; else the base's choice. | beschrieben |
| DefenseAreaAbility(IAction, out IAction?) | As CustomRotation.DefenseAreaAbility: The ability that defends an area. | Auszug |
| DefenseSingleAbility(IAction, out IAction?) | As CustomRotation.DefenseSingleAbility: The ability that defends a single character. Asks in this order, each under conditions of its own: DivineBenisonPvE, AquaveilPvE, base.DefenseSingleAbility(). | Auszug |
| DisplayRotationStatus() | ImGui.Text("Holy while the pack is slowed: " + \_holySlowHold); | abgeleitet |
| DotGoesBeforeHoly(out IAction?) | The due damage over time ahead of Holy, where it brings more than Holy on everything in its radius - and only while no enemy there can be stunned any more: a stun still to land is protection and goes first (concept 08, "Aktionen mit … | 1× bestätigt |
| EmergencyAbility(IAction, out IAction?) | As CustomRotation.EmergencyAbility: Determines if an emergency ability can be used. Asks in this order, each under conditions of its own: ThinAirPvE, DivineCaressPvE, PlenaryIndulgencePvE, base.EmergencyAbility(). | Auszug |
| GeneralAbility(IAction, out IAction?) | As CustomRotation.GeneralAbility: The ability that can be used anywhere. Asks in this order, each under conditions of its own: DivineCaressPvE, TryChargedBarrierAtCap(), base.GeneralAbility(). | Auszug |
| GeneralGCD(out IAction?) | As CustomRotation.GeneralGCD: Attempts to use the General GCD action. | Auszug |
| HealAreaAbility(IAction, out IAction?) | As CustomRotation.HealAreaAbility: The ability that heals an area. Asks in this order, each under conditions of its own: LiturgyOfTheBellPvE\_28509, AsylumPvE, base.HealAreaAbility(). | Auszug |
| HealAreaGCD(out IAction?) | As CustomRotation.HealAreaGCD: Attempts to use the Heal Area GCD action. | Auszug |
| HealSingleAbility(IAction, out IAction?) | As CustomRotation.HealSingleAbility: The ability that heals a single character. | Auszug |
| HealSingleGCD(out IAction?) | As CustomRotation.HealSingleGCD: Offers the single-target heal GCD of a rotation, for a rotation to override; the base offers none and returns false. | Auszug |
| HoldForSlow(string, bool) | Asked every frame; the trace gets a line when a hold begins, when it ends and why, and when something other than the slow itself releases Holy into a slowed pack - the cap above all, which no other line shows. | 1× bestätigt |
| HolyStunLandsIn(IBaseAction) | The time until a Holy begun with the next GCD has its stun on the enemies: the GCD, the cast, and the delay between the hit and the stun - as this session measured it, before its first stun the one known from recordings. | beschrieben |
| LongestHolyStunInRadius(float, out int) | The longest stun of a Holy still running on a hostile inside the radius, including one that has hit and not landed yet ( StunWatch.StunLeftBy). | 1× bestätigt |
| MiseryBeforeLily(ref IAction?) | What goes in place of a lily heal the heal path just chose. | beschrieben |
| MoveForwardAbility(IAction, out IAction?) | As CustomRotation.MoveForwardAbility: The ability that makes the character move forward. Asks in this order, each under conditions of its own: AetherialShiftPvE, base.MoveForwardAbility(). | Auszug |
| NoBurstWindowLeft | The target falls before Presence of Mind is back, so no window comes that Afflatus Misery could wait for (concept 01, "Afflatus Misery am Ende eines Kampfs", A1298). False while no time to kill is measured. | **verlässlich** |
| ProtectiveAbility(IAction, out IAction?) | As CustomRotation.ProtectiveAbility: Protection and healing the rotation decides by a condition of its own, without the heal or defence flag: the player's health under the action's threshold, a raidwide announced on him, a running series … | Auszug |
| RaiseGCD(out IAction?) | As CustomRotation.RaiseGCD: Offers the raise GCD of a rotation, for a rotation to override; the base offers none and returns false. Asks in this order, each under conditions of its own: RaisePvE, base.RaiseGCD(). | Auszug |
| SecondPressWaits() | Whether the second press of Liturgy of the Bell waits: more hits of a learned series are to come, and each heals with its stack for twice what the press gives for it (concept 08, "Der zweite Druck wartet", A1663). | 1× bestätigt |
| ShouldHoldHolyForBarrier() | Whether Holy has to wait because its stun would strand a barrier that pays off only when it is spent in full. | 1× bestätigt |
| ShouldHoldHolyWhilePackSlowed() | Returns whether Holy waits because a slow already thins the pull: more than half the enemies in its radius, and at least the set minimum, still carry it when the stun would land and outlive it. | beschrieben |
| ShouldStretchHolyStun() | Whether this GCD should go to something other than Holy because the stun of the last one outlasts the landing of the next. | 1× bestätigt |
| SwiftRaisePending | No GCD method spends the Swiftcast kept for a raise, while the option for it is on. | 1× bestätigt |
| ThinAirAheadOfRaise(IAction) | Thin Air for the raise that follows: where it costs the raise no time, or where the MP do not pay for this raise and another one - then the charge is worth the animation lock the raise comes later by (concept 11, "Thin Air vor der … | 1× bestätigt |
| TraceStretch(string) | The GCD path asks every frame; a line is written when the outcome changes or once a GCD has passed. | **verlässlich** |
| TrySustainRegenOnTank(out IAction?) | Proactive wall-to-wall sustain: keep Regen up on the tank as they commit to a pull. | 1× bestätigt |
| UnderMpPressure | MP has fallen to where Lucid Dreaming would be cast, and Lucid cannot answer it: it is on cooldown, not yet learned, or switched off. | 1× bestätigt |

## WHM_Reborn.ThinAirUsageStrategy

One of UseAllCharges, ReserveLastChargeForRaise, ReserveLastCharge. (abgeleitet)

[WHM_Reborn.cs](../../RotationSolver/Rotations/Healer/WhiteMage/WHM_Reborn.cs)
