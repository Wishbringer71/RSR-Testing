# Rotations.Ranged.Machinist

<!-- Written by function_docs.py; changes here are overwritten. -->

Basisklasse des Jobs Machinist mit seinen Aktionen und die Rotationen für ihn.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

## ChurinMCH.ChurinMCHPotions

MCH-specific potion manager that extends base potion logic with job-specific conditions. (1× bestätigt)

[ChurinMCH.cs](../../RotationSolver/Rotations/Ranged/Machinist/ChurinMCH.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| IsConditionMet() | Allows a potion only when Air Anchor is on cooldown and back within one GCD: in the two-minute window, with Wildfire on cooldown and back within five GCDs, or in the odd window without that. | beschrieben |
| IsTimingValid(float) | True when the combat clock is at or up to 59 s past the given potion time in seconds, or, for an opener potion, while the countdown runs and has no more than the configured opener lead left. | 1× bestätigt |

## MCH_DefaultPvP

Rotation "Default PVP", a MachinistRotation. (abgeleitet)

[MCH_Default.PvP.cs](../../RotationSolver/Rotations/Ranged/Machinist/MCH_Default.PvP.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AttackAbility(IAction, out IAction?) | As CustomRotation.AttackAbility: The ability that attacks an enemy. Asks in this order, each under conditions of its own: AnalysisPvP, WildfirePvP, BishopAutoturretPvP, EagleEyeShotPvP, base.AttackAbility(). | Auszug |
| EmergencyAbility(IAction, out IAction?) | As CustomRotation.EmergencyAbility: Determines if an emergency ability can be used. Asks in this order, each under conditions of its own: BraveryPvP, DervishPvP, base.EmergencyAbility(). | Auszug |
| GeneralGCD(out IAction?) | As CustomRotation.GeneralGCD: Attempts to use the General GCD action. | Auszug |

## MCH_Reborn

Concept 14, "Maschinist": Wildfire deals nothing on an enemy that dies under it. (beschrieben)

[MCH_Reborn.Detonator.cs](../../RotationSolver/Rotations/Ranged/Machinist/MCH_Reborn.Detonator.cs) · [MCH_Reborn.Pack.cs](../../RotationSolver/Rotations/Ranged/Machinist/MCH_Reborn.Pack.cs) · [MCH_Reborn.Reassemble.cs](../../RotationSolver/Rotations/Ranged/Machinist/MCH_Reborn.Reassemble.cs) · [MCH_Reborn.Universal.cs](../../RotationSolver/Rotations/Ranged/Machinist/MCH_Reborn.Universal.cs) · [MCH_Reborn.cs](../../RotationSolver/Rotations/Ranged/Machinist/MCH_Reborn.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AdvanceStep() | \_currentStep++; | abgeleitet |
| AttackAbility(IAction, out IAction?) | Picks the Machinist's damage weave: Detonator first while the Wildfire target is about to die, then Reassemble before a fitting tool, a Gauss Round and Ricochet charge that keeps the recast running, the burst - Barrel Stabilizer, Wildfire … | beschrieben |
| BurstMedicineWindow | True while the player's Wildfire runs, except in the weave right after Wildfire while Full Metal Field is ready to follow. | beschrieben |
| BurstWeaveSlotContested | Wildfire or Barrel Stabilizer could be attempted this tick, so a timed Tactician must not take the weave slot. Mirrors their trigger conditions in AttackAbility; IsBurst alone is a persistent user toggle, not a burst-window signal. | 1× bestätigt |
| CountDownAction(float) | Returns the countdown action: Air Anchor in the last second, or only at the pull with AirAnchorCountdown off, Reassemble before that, and the tincture while burst is allowed; otherwise the base choice. remainTime is in seconds. | beschrieben |
| DefenseAreaAbility(IAction, out IAction?) | As CustomRotation.DefenseAreaAbility: The ability that defends an area. Asks in this order, each under conditions of its own: RefreshBeforeHit(), base.DefenseAreaAbility(), TacticianPvE, DismantlePvE, base.DefenseAreaAbility(). | Auszug |
| DefenseSingleAbility(IAction, out IAction?) | As CustomRotation.DefenseSingleAbility: The ability that defends a single character. Asks in this order, each under conditions of its own: RefreshBeforeHit(), TacticianPvE, base.DefenseSingleAbility(). | Auszug |
| DetonatorDue | True while the enemy under the player's Wildfire carries a stack and is forecast to die before the next weave: the rest of this GCD and the lock of the weaponskill after it. | beschrieben |
| DisplayRotationStatus() | Draws the current step of the Automaton Queen battery sequence and whether the battery matches it now. | beschrieben |
| EmergencyAbility(IAction, out IAction?) | As CustomRotation.EmergencyAbility: Determines if an emergency ability can be used. Asks in this order, each under conditions of its own: RookOverdrivePvE, HyperchargePvE, base.EmergencyAbility(). | Auszug |
| GeneralGCD(out IAction?) | As CustomRotation.GeneralGCD: Attempts to use the General GCD action. | Auszug |
| HealSingleAbility(IAction, out IAction?) | As CustomRotation.HealSingleAbility: The ability that heals a single character. Asks in this order, each under conditions of its own: SecondWindPvE, base.HealSingleAbility(). | Auszug |
| IsPreBurst | True when Wildfire is coming soon (within 15s) and we should save Heat. | 1× bestätigt |
| ResetQueenStep() | Sets the battery sequence back to its first step and takes over whether the robot is out now; called out of combat. | beschrieben |
| SpreadTakesReassemble(IAction) | Whether Spread Shot or Scattergun takes Reassemble below Chain Saw: where it deals more on the enemies it reaches than the tool the charge would go to otherwise, by the tooltips (concept 17, "Entscheidung", A1603). | 1× bestätigt |
| ToolChargeSoon(out IAction?) | Offers Hypercharge, without the time-to-kill check, and returns whether it can be used. | beschrieben |
| ToolOnPack(out IAction?) | Picks the GCD while Bioblaster can go: Excavator and Chain Saw first, which bring more on any number of enemies, then Air Anchor while Bioblaster reaches no more than the number it asks for (660 potency and 20 Battery against 300 on each) … | beschrieben |
| UpdateFoundStepPair() | Sets the field foundStepPair: true when the battery of the last summon and the current battery match the current step of the battery plan, false otherwise and after the last step. Returns nothing. | beschrieben |
| UpdateQueenStep() | Moves the battery sequence on by one step in the frame the Automaton Queen or Rook Autoturret appears; called while in combat. | beschrieben |
| UseQueen(out IAction?, IAction) | Deploys the Automaton Queen (Rook Autoturret below its level) in three cases: at 60 Battery after Excavator in the first 15 s, when the Battery matches the current step of the fixed sequence, or when the next GCD would overcap it. | beschrieben |
