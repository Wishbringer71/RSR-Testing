# Rotations.Healer.Astrologian

<!-- Written by function_docs.py; changes here are overwritten. -->

Basisklasse des Jobs Astrologian mit seinen Aktionen und die Rotationen für ihn.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

## AST_DefaultPVP

Rotation "Default PVP", a AstrologianRotation. (abgeleitet)

[AST_Default.PVP.cs](../../RotationSolver/Rotations/Healer/Astrologian/AST_Default.PVP.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AttackAbility(IAction, out IAction?) | As CustomRotation.AttackAbility: The ability that attacks an enemy. | Auszug |
| DefenseSingleGCD(out IAction?) | As CustomRotation.DefenseSingleGCD: Attempts to use the Defense Single GCD action. Asks in this order, each under conditions of its own: StoneskinIiPvP, base.DefenseSingleGCD(). | Auszug |
| EmergencyAbility(IAction, out IAction?) | As CustomRotation.EmergencyAbility: Determines if an emergency ability can be used. | Auszug |
| GeneralGCD(out IAction?) | As CustomRotation.GeneralGCD: Attempts to use the General GCD action. Asks in this order, each under conditions of its own: MacrocosmosPvP, GravityIiPvP, FallMaleficPvP, base.GeneralGCD(). | Auszug |
| HealAreaGCD(out IAction?) | As CustomRotation.HealAreaGCD: Attempts to use the Heal Area GCD action. Asks in this order, each under conditions of its own: LadyOfCrownsPvP, base.HealAreaGCD(). | Auszug |
| HealSingleAbility(IAction, out IAction?) | As CustomRotation.HealSingleAbility: The ability that heals a single character. Asks in this order, each under conditions of its own: LadyOfCrownsPvP, MicrocosmosPvP, base.HealSingleAbility(). | Auszug |
| HealSingleGCD(out IAction?) | As CustomRotation.HealSingleGCD: Offers the single-target heal GCD of a rotation, for a rotation to override; the base offers none and returns false. | Auszug |

## AST_Reborn

Rotation "Reborn", a AstrologianRotation. (abgeleitet)

[AST_Reborn.Universal.cs](../../RotationSolver/Rotations/Healer/Astrologian/AST_Reborn.Universal.cs) · [AST_Reborn.cs](../../RotationSolver/Rotations/Healer/Astrologian/AST_Reborn.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AttackAbility(IAction, out IAction?) | As CustomRotation.AttackAbility: The ability that attacks an enemy. | Auszug |
| BurstMedicineWindow | True while Divination is on the player, or in the group's burst window when RSR does not press Divination at all. The own tincture comes under Divination, not ahead of it: the party's buff does not wait for it. | beschrieben |
| CanHealAreaSpell | = base.CanHealAreaSpell && GcdHealsAllowed(GCDHeal) | abgeleitet |
| CanHealSingleSpell | = base.CanHealSingleSpell && GcdHealsAllowed(GCDHeal) | abgeleitet |
| CountDownAction(float) | Picks the pre-pull action by the seconds left: Astral Draw, Earthly Star at its configured time, the tincture, and Malefic so that it lands at the pull. Falls back to the base countdown. | beschrieben |
| DefenseAreaAbility(IAction, out IAction?) | As CustomRotation.DefenseAreaAbility: The ability that defends an area. Asks in this order, each under conditions of its own: SunSignPvE, EarthlyStarPvE, base.DefenseAreaAbility(), CollectiveUnconsciousPvE, base.DefenseAreaAbility(). | Auszug |
| DefenseAreaGCD(out IAction?) | As CustomRotation.DefenseAreaGCD: Attempts to use the Defense Area GCD action. | Auszug |
| DefenseSingleAbility(IAction, out IAction?) | As CustomRotation.DefenseSingleAbility: The ability that defends a single character. Asks in this order, each under conditions of its own: ExaltationPvE, TheBolePvE, TheSpirePvE, CelestialIntersectionPvE, base.DefenseSingleAbility(). | Auszug |
| DefenseSingleGCD(out IAction?) | As CustomRotation.DefenseSingleGCD: Attempts to use the Defense Single GCD action. Asks in this order, each under conditions of its own: base.DefenseSingleGCD(), NeutralSectPvE, AspectedBeneficPvE, base.DefenseSingleGCD(). | Auszug |
| DisplayRotationStatus() | Draws as text whether Suntouched ends within one to four GCDs, and its remaining seconds. | beschrieben |
| EmergencyAbility(IAction, out IAction?) | As CustomRotation.EmergencyAbility: Determines if an emergency ability can be used. | Auszug |
| GeneralAbility(IAction, out IAction?) | As CustomRotation.GeneralAbility: The ability that can be used anywhere. | Auszug |
| GeneralGCD(out IAction?) | As CustomRotation.GeneralGCD: Attempts to use the General GCD action. | Auszug |
| HealAreaAbility(IAction, out IAction?) | As CustomRotation.HealAreaAbility: The ability that heals an area. | Auszug |
| HealAreaGCD(out IAction?) | As CustomRotation.HealAreaGCD: Attempts to use the Heal Area GCD action. | Auszug |
| HealSingleAbility(IAction, out IAction?) | As CustomRotation.HealSingleAbility: The ability that heals a single character. | Auszug |
| HealSingleGCD(out IAction?) | As CustomRotation.HealSingleGCD: Offers the single-target heal GCD of a rotation, for a rotation to override; the base offers none and returns false. | Auszug |
| InBurstStatus | = HasDivination | abgeleitet |
| InBurstWindow | = HasDivination \|\| !DivinationPvE.EnoughLevel \|\| DivinationPvE.Cooldown.HasOneCharge \|\| DivinationPvE.Cooldown.WillHaveOneCharge(5) | abgeleitet |
| LightspeedToSpare | Whether Lightspeed may go for walking: a charge stays, the next one is there when Divination is, or a heal is wanted that could not start on the move. | beschrieben |
| RaiseGCD(out IAction?) | As CustomRotation.RaiseGCD: Offers the raise GCD of a rotation, for a rotation to override; the base offers none and returns false. Asks in this order, each under conditions of its own: AscendPvE, base.RaiseGCD(). | Auszug |
| SwiftRaisePending | No GCD method spends the Swiftcast kept for a raise, while the option for it is on. | 1× bestätigt |
| TrySustainAspectedBeneficOnTank(out IAction?) | Proactive wall-to-wall sustain: keep Aspected Benefic up on the tank as they commit to a pull. | 1× bestätigt |

## AST_Reborn.EssentialPrioStrategy

One of UseGCDs, CappedCharges, AnyCharges. (abgeleitet)

[AST_Reborn.cs](../../RotationSolver/Rotations/Healer/Astrologian/AST_Reborn.cs)

## BeirutaAST.CountdownShieldStrategy

One of None, TankAspectedBeneficIntersection, NeutralSectHeliosConjunction. (abgeleitet)

[BeirutaAST.cs](../../RotationSolver/Rotations/Healer/Astrologian/BeirutaAST.cs)

## BeirutaAST.DivinationOpenerTiming

One of ZeroSeconds, OneGcd, TwoGcd, ThreeGcd. (abgeleitet)

[BeirutaAST.cs](../../RotationSolver/Rotations/Healer/Astrologian/BeirutaAST.cs)

## BeirutaAST.EarthlyStarUsage

One of OnCooldown, Manual. (abgeleitet)

[BeirutaAST.cs](../../RotationSolver/Rotations/Healer/Astrologian/BeirutaAST.cs)

## BeirutaAST.LightspeedOtherChargeUsage

One of Manual, Movement, MovementAndCap. (abgeleitet)

[BeirutaAST.cs](../../RotationSolver/Rotations/Healer/Astrologian/BeirutaAST.cs)

## BeirutaAST.PotTiming

One of Opener, TwoMinutes. (abgeleitet)

[BeirutaAST.cs](../../RotationSolver/Rotations/Healer/Astrologian/BeirutaAST.cs)

## BeirutaAST.SwiftcastMovementPriority

One of LastResort = 0, First = 2, HealOnly = 3. (abgeleitet)

[BeirutaAST.cs](../../RotationSolver/Rotations/Healer/Astrologian/BeirutaAST.cs)
