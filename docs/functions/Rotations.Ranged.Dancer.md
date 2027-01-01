# Rotations.Ranged.Dancer

<!-- Written by function_docs.py; changes here are overwritten. -->

Basisklasse des Jobs Dancer mit seinen Aktionen und die Rotationen für ihn.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

## ChurinDNC.ChurinDNCPotions

DNC-specific potion manager that extends base potion logic with job-specific conditions. (1× bestätigt)

[ChurinDNC.cs](../../RotationSolver/Rotations/Ranged/Dancer/ChurinDNC.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| IsConditionMet() | Lets the potion go only during a dance: by the setting from the moment a Standard or Technical Step runs, or only once all its steps are done. False outside combat without a dance and with an empty timing list. | beschrieben |
| IsOddMinuteWindow(float) | True when the time in seconds falls into an odd minute of the fight (60 to 119 s, 180 to 239 s and so on). | beschrieben |
| IsTimingValid(float) | Tells whether a planned potion time (seconds of combat) is open. | beschrieben |

## ChurinDNC.DancerOpener

Defines the available opener strategies for Dancer (1× bestätigt)

[ChurinDNC.cs](../../RotationSolver/Rotations/Ranged/Dancer/ChurinDNC.cs)

## ChurinDNC.HoldStrategy

Defines strategies for holding dance steps and finishes based on target presence and type. Each strategy determines whether to hold Step and/or Finish actions when no targets are in range, with specific conditions for Technical and Standard steps. (1× bestätigt)

[ChurinDNC.cs](../../RotationSolver/Rotations/Ranged/Dancer/ChurinDNC.cs)

## ChurinDNC.PotsDuringStepStrategy

Defines when to use potions in relation to dance steps during combat, allowing for strategic timing of potion effects either before or after executing dance steps. (1× bestätigt)

[ChurinDNC.cs](../../RotationSolver/Rotations/Ranged/Dancer/ChurinDNC.cs)

## DNC_DefaultPvP

Rotation "Default PVP", a DancerRotation. (abgeleitet)

[DNC_Default.PVP.cs](../../RotationSolver/Rotations/Ranged/Dancer/DNC_Default.PVP.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AttackAbility(IAction, out IAction?) | As CustomRotation.AttackAbility: The ability that attacks an enemy. Asks in this order, each under conditions of its own: base.AttackAbility(), FanDancePvP, EnAvantPvP, EagleEyeShotPvP, base.AttackAbility(). | Auszug |
| EmergencyAbility(IAction, out IAction?) | As CustomRotation.EmergencyAbility: Determines if an emergency ability can be used. Asks in this order, each under conditions of its own: base.EmergencyAbility(), ClosedPositionPvP, BraveryPvP, DervishPvP, base.EmergencyAbility(). | Auszug |
| GeneralGCD(out IAction?) | As CustomRotation.GeneralGCD: Attempts to use the General GCD action. | Auszug |
| HealAreaAbility(IAction, out IAction?) | As CustomRotation.HealAreaAbility: The ability that heals an area. Asks in this order, each under conditions of its own: base.HealAreaAbility(), CuringWaltzPvP, base.HealAreaAbility(). | Auszug |

## DNC_Reborn

Rotation "Reborn", a DancerRotation. (abgeleitet)

[DNC_Reborn.Pause.cs](../../RotationSolver/Rotations/Ranged/Dancer/DNC_Reborn.Pause.cs) · [DNC_Reborn.Procs.cs](../../RotationSolver/Rotations/Ranged/Dancer/DNC_Reborn.Procs.cs) · [DNC_Reborn.Universal.cs](../../RotationSolver/Rotations/Ranged/Dancer/DNC_Reborn.Universal.cs) · [DNC_Reborn.cs](../../RotationSolver/Rotations/Ranged/Dancer/DNC_Reborn.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AttackAbility(IAction, out IAction?) | Override the method for handling attack abilities | 1× bestätigt |
| AttackGCD(out IAction?, bool) | Picks the next attack GCD, burst dances and finishers before the basic combo, and returns whether one was found. | beschrieben |
| BurstMedicineWindow | Once Technical Step has nearly recast, while it stands ready - the opener's - and under Devilment, so the burst whose weave before the dance was taken still gets it (A1454). | 1× bestätigt |
| CountDownAction(float) | Override the method for actions to be taken during countdown phase of combat | 1× bestätigt |
| DanceFitsThePause | In a pause of the fight the steps cost no attack, and the finish waits for the returning enemy (concept 03, "K6 – Aufbauende Abläufe je Job", A1472). | 1× bestätigt |
| DanceSeconds | Returns how many seconds a dance waits for its finish, read from the Standard Step tooltip because both dances state the same; 0 when the tooltip states no readable duration. | beschrieben |
| DefenseAreaAbility(IAction, out IAction?) | As CustomRotation.DefenseAreaAbility: The ability that defends an area. Asks in this order, each under conditions of its own: RefreshBeforeHit(), ShieldSambaPvE, base.DefenseAreaAbility(). | Auszug |
| DefenseSingleAbility(IAction, out IAction?) | As CustomRotation.DefenseSingleAbility: The ability that defends a single character. Asks in this order, each under conditions of its own: RefreshBeforeHit(), ShieldSambaPvE, base.DefenseSingleAbility(). | Auszug |
| DisplayRotationStatus() | Draws the results of the rotation's own decisions: burst status, Last Dance use, and whether Standard Step, Closed Position, the dance finish and Tillana would go now. | beschrieben |
| EmergencyAbility(IAction, out IAction?) | Override the method for handling emergency abilities | 1× bestätigt |
| FinishTheDance(out IAction?) | Offers the dance finish once all steps are done: with an enemy nearer than 14 yalms, or without one in the last second of the step status. Returns false before the last step and while it holds the finish. | beschrieben |
| GeneralGCD(out IAction?) | Override the method for handling general Global Cooldown (GCD) actions | 1× bestätigt |
| HandleTillana(out IAction?) | Handles the logic for using the Tillana. | 1× bestätigt |
| HasThreefoldFanDance | The game's Threefold Fan Dance, where RSR presses Fan Dance III: switched off, it stands its whole time and would keep Fan Dance and Flourish back (concept 14, "Alle Jobs: warten auf eine Aktion, die RSR nicht drückt", A1858). | beschrieben |
| HealAreaAbility(IAction, out IAction?) | As CustomRotation.HealAreaAbility: The ability that heals an area. Asks in this order, each under conditions of its own: CuringWaltzPvE, ImprovisationPvE, base.HealAreaAbility(). | Auszug |
| HealSingleAbility(IAction, out IAction?) | As CustomRotation.HealSingleAbility: The ability that heals a single character. Asks in this order, each under conditions of its own: SecondWindPvE, base.HealSingleAbility(). | Auszug |
| InBurstStatus | = StatusHelper.PlayerHasStatus(true, StatusID.Devilment) | abgeleitet |
| LastDanceNeedNotWait | Whether Last Dance gains nothing by waiting for Technical Step: RSR does not press the dance (burst off, switched off, not learned), it waits for the end of a pause, it stands ready and did not go - for another dancer's finish or because … | beschrieben |
| MoveForwardAbility(IAction, out IAction?) | As CustomRotation.MoveForwardAbility: The ability that makes the character move forward. Asks in this order, each under conditions of its own: EnAvantPvE, base.MoveForwardAbility(). | Auszug |
| ReturnKnownWithinDance | = PauseEndIn is { } end && end \<= DanceSeconds | abgeleitet |
| UseClosedPosition(out IAction) | Returns whether Closed Position is to be pressed: it can be used and the player has no partner yet. The target is the member named in the partner option while he can be the partner, in combat too; otherwise the one the priority list chose. | beschrieben |
| UseStandardStep(out IAction) | Method for Standard Step Logic | 1× bestätigt |
