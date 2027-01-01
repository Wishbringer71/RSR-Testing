# Engine

<!-- Written by function_docs.py; changes here are overwritten. -->

Dienste des Plugins und der Beobachter der Kampfereignisse (Treffer, Wirkungen, Zustände).

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

## Service

Central access to the game client: hooks the creation of visual effects to catch enemy markers, locks and unlocks movement, holds the configuration and gives adjusted action ids, open game windows and data sheets. (beschrieben)

[Service.cs](../../RotationSolver/Engine/Service.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| ActorVfxCreateDetour(char\*, nint, nint, float, char, ushort, char) | Queues every tracked marker placed on a character, for an enemy with its remaining cast time as duration and otherwise 0, and passes it to the own-marker and gaze watches. Always calls the game's original function; errors are only logged. | beschrieben |
| CanMove | Reads whether the game's movement-block counter is zero, whoever raised it. Setting it false blocks movement once unless NoPoslock holds, setting it true lifts RSR's own block; repeating the same state changes nothing. | beschrieben |
| Config | Gets or sets the configuration. Setting it also updates its spacing default, normalizes its window appearance and hands it to the interface theme as its settings. | beschrieben |
| CountDownTime | Gets the remaining countdown time. | 1× bestätigt |
| DecrementForceDisableMovement() | Lowers the game's movement-block counter by one, never below zero; does nothing if its address was not found. | beschrieben |
| Dispose() | Disables the visual-effect hook and lifts RSR's movement block if one stands. A second call does nothing. | beschrieben |
| GetAddons\`1() | Gets the addons of the specified type. A collection of addon pointers. | 1× bestätigt |
| GetAdjustedActionId(ActionID) | Gets the adjusted action ID. The adjusted action ID. | 1× bestätigt |
| GetAdjustedActionId(uint) | Gets the adjusted action ID. The adjusted action ID. | 1× bestätigt |
| GetForceDisableMovement() | = forceDisableMovementPtr == IntPtr.Zero ? 0 : \*(int\*)(forceDisableMovementPtr + 4) | abgeleitet |
| GetSheet\`1() | Gets the Excel sheet of the specified type. The Excel sheet. | 1× bestätigt |
| IncrementForceDisableMovement() | Raises the game's own counter that blocks movement by one; does nothing if its address was not found. | beschrieben |
| IsFloorDisabled(Vector3, ulong) | = disabledFloorSectionPtr != IntPtr.Zero && ((delegate\* unmanaged\<Vector3\*, ulong, int\>)disabledFloorSectionPtr)(&position, material) \>= 0 | abgeleitet |
| IsTrackedVfxPrefix(char\*) | Checks the raw path of a new visual effect, first 64 bytes, for the marker folder or one of two duty-specific stack markers, before a string is created. False for a null pointer. | beschrieben |
| Service() | Initializes a new instance of the Service class. | 1× bestätigt |
| StartsWithAsciiIgnoreCase(ReadOnlySpan\<byte\>, ReadOnlySpan\<byte\>) | True when the bytes begin with the prefix, treating ASCII upper and lower case as equal. | beschrieben |

## Service.ActorVfxCreateDelegate2

Signature of the game function that creates a visual effect on a character: effect path, the character it sits on, a second object, and values passed on unread. (beschrieben)

[Service.cs](../../RotationSolver/Engine/Service.cs)

## Watcher.ActorControlDelegate

Signature of the game function that handles control messages for a character, such as damage or healing ticks, cancelled casts and rejected actions. (beschrieben)

[Watcher.cs](../../RotationSolver/Engine/Watcher.cs)

## Watcher.AreaLanding

One landing of an area action, from its report until every part of it is known: what it took from each member, and what it says about the action (FinishAreaLanding). Everything about caster and members is read when the report arrives. (1× bestätigt)

[Watcher.AreaDamage.cs](../../RotationSolver/Engine/Watcher.AreaDamage.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| IsFollowUp | = Listed != ActionId | abgeleitet |
| OutOfSync | = OutOfSyncReason != null | abgeleitet |

## Watcher.AreaSeries

A listed cast that lands several times - a series of hits after one cast, Bodyweight Exorcism's four in three-second steps - is rated by what the whole series takes from a member, not by its largest hit: one hit of it leaves everybody above the area heal line, the series does not, and "Skip mitigation for small area casts" mitigates in full a hit after which healing is called for (A349). A landing belongs to the series while it follows the previous one sooner than the action's own cast time: the caster could not have cast it again in between, so it is the same use, or another caster's - a mechanic's helpers, a pack -, and they reach the party together. A member's sum stops at his whole health, the most the table holds (IsWithinWholeHealth). Whoever cast it, because the readers rate one announced cast at a time and would otherwise see a single hit of the pack or the mechanic. Except a targetable enemy casting anew - it already landed in the series, and its own previous landing lies at least a cast time back: the pack's round is over, and the landing starts a new series. Without that, a big pull of like enemies kept one series running while any of them filled the gap, and its sum grew with the pull, not the attack - three enemies recasting an 8 % area cast every 8 s stood at 64 % instead of 24 % (area\_series\_model.py). Untargetable casters, the mechanic objects, keep the gap rule alone: a helper casting twice in one mechanic would split it, and part of the towers would be rated (concept 13, A480). (1× bestätigt)

[Watcher.AreaDamage.cs](../../RotationSolver/Engine/Watcher.AreaDamage.cs)

## Watcher.EmptyLanding

The last landing of a listed area cast that reached nobody in the party, and what followed it. The window belongs to the enemy, so it is the unhastened global cooldown (TankbusterTable.LeastSeriesWindow). Guarded by \_emptyLandingByName. (beschrieben)

[Watcher.AreaFollowUp.cs](../../RotationSolver/Engine/Watcher.AreaFollowUp.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| NoteNamesake(uint) | = \_hasNamesake \|= action == listed | abgeleitet |
| TryFollow(string, out uint) | A landing with a follow-up of its own name keeps to that one; once a hit of another name followed, only its namesakes belong to the same use. | beschrieben |

## Watcher.FirstPart

The last landing of each listed area cast that reached at least two party members, by name: whom it reached, and when its last part landed. Game thread only, like the landings themselves. (1× bestätigt)

[Watcher.AreaDamage.cs](../../RotationSolver/Engine/Watcher.AreaDamage.cs)
