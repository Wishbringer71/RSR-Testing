# Rotations.Core

<!-- Written by function_docs.py; changes here are overwritten. -->

Die Basisklasse aller Rotationen: Reihenfolge der Entscheidungen je GCD und Fähigkeit, gemeinsame Aktionen, Gegenstände.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

## CustomRotation.AbilityStep

Stands for one step of the ability choice that answers with an action or false; lets the late-buff rule ask the same step a second time without the held buff. (beschrieben)

[CustomRotation_LateBuff.cs](../../RotationSolver/Rotations/Core/CustomRotation_LateBuff.cs)

## CustomRotation.Consumables

Holds the tinctures, MP potions and HP potions from the game's item sheet, read once on first use. (**verlässlich**)

[CustomRotation_Items.cs](../../RotationSolver/Rotations/Core/CustomRotation_Items.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| static Consumables() | Collects from the item sheet every tincture with a known attribute, every MP potion, and every HP potion including the regenerating ones of special content. Later sheet rows come first. | beschrieben |

## CustomRotation.IHostileTally

One question asked of each hostile inside the radius of SurveyHostiles{T}. (1× bestätigt)

[CustomRotation_OtherInfo.Universal.cs](../../RotationSolver/Rotations/Core/CustomRotation_OtherInfo.Universal.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Count(IBattleChara) | Takes one hostile inside the surveyed radius into the tally. | beschrieben |

## CustomRotation.LandedStunTally

Counts how many hostiles in the surveyed radius carry a stun, from any source. (beschrieben)

[CustomRotation_OtherInfo.Universal.cs](../../RotationSolver/Rotations/Core/CustomRotation_OtherInfo.Universal.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Count(IBattleChara) | Adds one when the hostile carries a stun from any source. | beschrieben |

## CustomRotation.LastResortChoice

What the last resort question answers for one target (concept 07, "Der letzte Ausweg"). (1× bestätigt)

[CustomRotation_OtherInfo.HitResponse.cs](../../RotationSolver/Rotations/Core/CustomRotation_OtherInfo.HitResponse.cs)

## CustomRotation.OutlivingTally

Carries the status until the stun would land, and lives long enough to be stunned after it: until the status ends, the stuns it still takes and the GCD in which they pay for the wait (concept 08, "Wozu die Aussetzbedingungen da sind"). (1× bestätigt)

[CustomRotation_OtherInfo.Universal.cs](../../RotationSolver/Rotations/Core/CustomRotation_OtherInfo.Universal.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Count(IBattleChara) | Counts the hostile when it carries the status past the given time and lives long enough after it for the stuns it still takes and one more GCD. An enemy whose time to kill is unknown does not count. | beschrieben |

## CustomRotation.OutputTally

Adds up the damage output in percent of the hostiles in the surveyed radius, 100 for an enemy that is not weakened. (beschrieben)

[CustomRotation_OtherInfo.Universal.cs](../../RotationSolver/Rotations/Core/CustomRotation_OtherInfo.Universal.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Count(IBattleChara) | = Output += HostileOutputPercent(hostile) | abgeleitet |

## CustomRotation.PlanCandidate

Holds one own mitigation the tankbuster plan can spend: the action, its damage factor, barrier, cost (recast) and whether it was refused a moment ago. Reserved marks one another rule keeps for something else, such as Reprisal for an announced raidwide; it goes only when no bundle without it survives. (beschrieben)

[CustomRotation_Tankbuster.cs](../../RotationSolver/Rotations/Core/CustomRotation_Tankbuster.cs)

## CustomRotation.PlanState

The states of concept 09, "Die Zustände je Wirken", that a plan can be in. (1× bestätigt)

[CustomRotation_Tankbuster.cs](../../RotationSolver/Rotations/Core/CustomRotation_Tankbuster.cs)

## CustomRotation.Potions

Lightweight potion manager focused purely on condition tracking and timing presets. (1× bestätigt)

[CustomRotation_ChurinHelpers.cs](../../RotationSolver/Rotations/Core/CustomRotation_ChurinHelpers.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| CanUseAtTime() | Checks if potion can be used at the current combat time. Validates timing against the configured strategy and windows. True if potion can be used at this time | **verlässlich** |
| GetTimingsArray() | Gets the timing array based on the current strategy. This method encapsulates the strategy-to-timings mapping to eliminate duplication. Array of timing values in seconds for the current strategy. | 1× bestätigt |
| IsConditionMet() | Returns whether the conditions for a potion hold; here only whether potions are enabled. Rotations override it with their job's conditions. | beschrieben |
| IsOpenerPotion(float) | Checks if the specified timing represents an opener potion (timing == 0) True if the timing is 0 (opener), false otherwise | 1× bestätigt |
| IsTimingValid(float) | Checks if the given timing is valid for potion usage at the current combat time. | 1× bestätigt |
| ShouldUsePotion(CustomRotation, out IAction?, bool) | Main method to check if potion should be used based on conditions and timing True if both conditions and timing are met for potion usage | 1× bestätigt |

## CustomRotation.Potions.CustomTimingsData

Struct to hold custom potion timings (**verlässlich**)

[CustomRotation_ChurinHelpers.cs](../../RotationSolver/Rotations/Core/CustomRotation_ChurinHelpers.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| CustomTimingsData() | Initializes a new instance of the CustomTimings struct | 1× bestätigt |

## CustomRotation.PotionStrategy

Simplified potion strategy for timing-based potion usage (1× bestätigt)

[CustomRotation_ChurinHelpers.cs](../../RotationSolver/Rotations/Core/CustomRotation_ChurinHelpers.cs)

## CustomRotation.PvPLimitBreakRow

Rows of the Action sheet for the PvP Limit Breaks with a condition of their own. The generated \`ActionID\` names none of them: each job's base creates its Limit Break from the row number, as \`(ActionID)29415\`. (1× bestätigt)

[CustomRotation_LimitBreak.PvP.cs](../../RotationSolver/Rotations/Core/CustomRotation_LimitBreak.PvP.cs)

## CustomRotation.StatusInfo

Describes a raid buff or debuff that rotations track: its name, the job it comes from, its kind and its status ids. (beschrieben)

[CustomRotation_OtherInfo.cs](../../RotationSolver/Rotations/Core/CustomRotation_OtherInfo.cs)

## CustomRotation.StatusTally

Counts how many hostiles in the surveyed radius carry one of the given statuses, from any source. (beschrieben)

[CustomRotation_OtherInfo.Universal.cs](../../RotationSolver/Rotations/Core/CustomRotation_OtherInfo.Universal.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Count(IBattleChara) | Adds one when the hostile carries one of the given statuses from any source. | beschrieben |

## CustomRotation.StatusType

One of Buff, Debuff. (abgeleitet)

[CustomRotation_OtherInfo.cs](../../RotationSolver/Rotations/Core/CustomRotation_OtherInfo.cs)

## CustomRotation.StunTally

Counts the hostiles in the surveyed radius that are stunned or about to be, and notes whether any of them can still be stunned. (beschrieben)

[CustomRotation_OtherInfo.Universal.cs](../../RotationSolver/Rotations/Core/CustomRotation_OtherInfo.Universal.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Count(IBattleChara) | Counts the hostile when it is stunned or a stun that has hit is about to land, and notes whether it can still be stunned. | beschrieben |

## CustomRotation.TankbusterPlan

What the plan spends on the soonest measured tankbuster cast at the player. (1× bestätigt)

[CustomRotation_Tankbuster.cs](../../RotationSolver/Rotations/Core/CustomRotation_Tankbuster.cs)

## CustomRotation.TinctureHold

Why the general rule held a tincture in a fight (concept 03, "Warum keine kam", A881). (1× bestätigt)

[CustomRotation_Items.Universal.cs](../../RotationSolver/Rotations/Core/CustomRotation_Items.Universal.cs)
