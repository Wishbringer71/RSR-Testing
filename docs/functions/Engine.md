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
| Config | Gets or sets the configuration. | beschrieben |
| CountDownTime | Gets the remaining countdown time. | beschrieben |
| DecrementForceDisableMovement() | Lowers the game's movement-block counter by one, never below zero; does nothing if its address was not found. | beschrieben |
| Dispose() | Disables the visual-effect hook and lifts RSR's movement block if one stands. A second call does nothing. | beschrieben |
| GetAddons\`1() | Gets the addons of the specified type. A collection of addon pointers. | beschrieben |
| GetAdjustedActionId(ActionID) | Gets the adjusted action ID. The adjusted action ID. | beschrieben |
| GetAdjustedActionId(uint) | Gets the adjusted action ID. The adjusted action ID. | beschrieben |
| GetForceDisableMovement() | = forceDisableMovementPtr == IntPtr.Zero ? 0 : \*(int\*)(forceDisableMovementPtr + 4) | abgeleitet |
| GetSheet\`1() | Gets the Excel sheet of the specified type. The Excel sheet. | beschrieben |
| IncrementForceDisableMovement() | Raises the game's own counter that blocks movement by one; does nothing if its address was not found. | beschrieben |
| IsFloorDisabled(Vector3, ulong) | = disabledFloorSectionPtr != IntPtr.Zero && ((delegate\* unmanaged\<Vector3\*, ulong, int\>)disabledFloorSectionPtr)(&position, material) \>= 0 | abgeleitet |
| IsTrackedVfxPrefix(char\*) | Checks the raw path of a new visual effect, first 64 bytes, for the marker folder or one of two duty-specific stack markers, before a string is created. False for a null pointer. | beschrieben |
| Service() | Initializes a new instance of the Service class. | beschrieben |
| StartsWithAsciiIgnoreCase(ReadOnlySpan\<byte\>, ReadOnlySpan\<byte\>) | True when the bytes begin with the prefix, treating ASCII upper and lower case as equal. | beschrieben |

## Service.ActorVfxCreateDelegate2

Signature of the game function that creates a visual effect on a character: effect path, the character it sits on, a second object, and values passed on unread. (beschrieben)

[Service.cs](../../RotationSolver/Engine/Service.cs)

## Watcher

What a barrier took of an enemy's hit, handed to everyone who asks how hard it hit (concept 13, "Der geschluckte Teil eines Treffers", A1281). The area table reads it in its landing, the tankbuster table in its series. (beschrieben)

[Watcher.AbsorbedDamage.cs](../../RotationSolver/Engine/Watcher.AbsorbedDamage.cs) · [Watcher.AreaDamage.cs](../../RotationSolver/Engine/Watcher.AreaDamage.cs) · [Watcher.Crucible.cs](../../RotationSolver/Engine/Watcher.Crucible.cs) · [Watcher.HealTarget.cs](../../RotationSolver/Engine/Watcher.HealTarget.cs) · [Watcher.HitResponse.cs](../../RotationSolver/Engine/Watcher.HitResponse.cs) · [Watcher.Universal.cs](../../RotationSolver/Engine/Watcher.Universal.cs) · [Watcher.cs](../../RotationSolver/Engine/Watcher.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| ActionFromEnemy(ActionEffectSet) | Reads every action effect that arrives, whatever its source: hands it to the watches for stuns, gazes, heals, markers and tank swaps, and for an enemy's action records its damage on the player, knockbacks, tankbusters and area hits and … | beschrieben |
| ActionFromSelf(ActionEffectSet) | Reads the effects of the player's own actions, auto-attacks left out: records the action, the heal, status and MP gain on their way, and the enemies struck, feeds the watches that measure own heals and hits, and queues the macros set for … | beschrieben |
| ActionTypeOf(ActionEffectSet) | The kind of action behind an effect set, read from the one byte the game gives it. | beschrieben |
| ActorControlDetour(uint, uint, uint, uint, uint, uint, uint, uint, uint, uint, ulong, byte) | Passes on what the server reports about a character after the game has handled it: damage and healing ticks, cancelled casts and rejected own actions go to the trackers that learn from them. Errors are only logged. | beschrieben |
| AddAbsorbedToSeriesAndSwap(ActionEffectSet, IBattleChara, IBattleChara, uint, uint, float) | The damage of a series of hits on the player, and the tankbuster a repeat of which the tank swap weighs. | beschrieben |
| AddAreaShare(AreaLanding, ulong, float, float, bool, bool) | Enters what an area hit took from a member, scaled to an unmitigated hit and capped at his whole health; the highest value per member stays. Also marks him as vulnerable or as a tank. A share of zero is ignored. | beschrieben |
| AmountsByTarget(ActionEffectSet, ActionEffectType) | What each object took of one kind of amount from one effect set. | beschrieben |
| ClearLandings() | Forgets the casts that wait for a hit of the same name, at the end of a fight. | beschrieben |
| CloseAreaSeries(uint, AreaSeries) | Stores what a finished series of area hits shows: its span in seconds and, if every landing was clean and it was not cut short, its summed damage as a clean reading. Does nothing for a series that was never measured. | beschrieben |
| CloseEndedAreaSeries() | Closes every area series whose last landing lies further back than the action's cast time: nothing can follow it any more. | beschrieben |
| DamagedPartyMembers(ActionEffectSet) | How many party members this set reached, for the trace line of an area landing: "missed you" with party members reached says he stood out of it; with none, the set carried no hit at all and the damage came another way (trace of 01.10.2026 … | beschrieben |
| DamageShareOn(ActionEffectSet, ulong, uint) | Returns the damage an action did to one target as a share of the given maximum HP, all its hits summed; barriers are not included. 0 when it was not hit; can exceed 1. | beschrieben |
| Disable() | Stops listening to action effects and control messages and ends the defence trace. | beschrieben |
| Enable() | Starts listening to action effects and control messages, and writes the settings and learned tables in force to the defence trace. A failed hook for the control messages is only logged; the rest keeps working. | beschrieben |
| FinishAreaLanding(AreaLanding) | How hard a listed action hits, into its table: DataCenter.AreaCastIsWorthMitigating reads it, and the store carries it past the session - without it every login would start from nothing, and a fight progged over several evenings would … | beschrieben |
| FinishAreaLandings() | Every landing whose hits are known, but none before an earlier one of the same action: a series adds them in order. | beschrieben |
| FullAmount(EffectEntry) | Amounts are read in full, never from .value alone (ActionEffectReading.FullAmount). | beschrieben |
| HasDamage(TargetEffect) | Whether the effect on this target carries damage of any kind. | beschrieben |
| HasOpenLanding(uint) | True while a landing of this listed action still waits for its measurement, so its series must not be closed yet. | beschrieben |
| HealedCritically(ActionEffectSet, ulong) | True when the action healed this target with a critical heal. | beschrieben |
| IsCleanAreaReading(AreaLanding) | A landing that can give a clean reading: no damage up on the caster, and no hit whose absorbed part stayed open - the mitigation divided out does not know it, and it raises the figure (concept 13, rule 2). | beschrieben |
| IsDamageEntry(ActionEffectType) | Damage, blocked and parried damage (ActionEffectReading.IsDamage). | beschrieben |
| IsHostileSource(ActionEffectSet) | True when the action comes from an enemy, or from an enemy-side figure that is untargetable or whose action reached a party member. | beschrieben |
| IsOnYourSide(ulong, IBattleChara) | The player, a party member, or an object the player owns. | beschrieben |
| IsSecondPart(ActionEffectSet, string, out uint) | Whether this hit is the second part of a listed area cast that has just hit: the same name, sooner after the last part than the cast takes, on every living member the cast reached, two at least. | beschrieben |
| IsStun(uint) | True when the status id is one of the known stuns. | beschrieben |
| MarkerLocksRunning() | Stage 4a (concept 13): the marker locks that hold in the running game version; the rest are taken over. | beschrieben |
| MarkMeasuredUnmitigated(uint) | An action measured since the readings are stored unmitigated (A441). | beschrieben |
| NoteAreaHit(AreaLanding, ActionEffectSet, IBattleChara, uint, IBattleChara?) | What an area hit takes from one member, as a share of his maximum HP - or nothing, when the reported amount reaches his whole health (A298): the report is what got through his barrier, so such a hit kills from full health and through it … | beschrieben |
| NoteFirstPart(ActionEffectSet, Lumina.Excel.Sheets.Action) | Remembers which party members a listed area cast has just reached, under its name, so that a later action of the same name can be recognised as its next part. Forgets the name when it reached fewer than two. | beschrieben |
| NoteHitOnPlayer(ActionEffectSet, IBattleChara) | Whether a set comes from the enemy side: an enemy on the hostile list, or a figure of the enemy side (ObjectHelper.IsEnemySideFigure) that nobody can target - the helpers that resolve casts, a boss off the field - or whose action reached a … | beschrieben |
| NoteReachedOthers(uint, bool, int) | Whether a landing that missed the player hit at least two others - more than a single target, as in DataCenter.AreaCastReachesParty. | beschrieben |
| NoteSeriesReading(uint, float, bool) | Whether a landing goes in as a clean reading at once. | beschrieben |
| ObserveHarmfulCast(ActionEffectSet, IBattleChara, IBattleChara) | Concept 08, "Andere schädliche Wirkungen" (A995): what a landing of a cast enemy action did beyond its damage - a detrimental status on the player, a member or his objects; a beneficial status on an enemy, the caster included, or a heal of … | beschrieben |
| ObserveOwnHits(ActionEffectSet, Lumina.Excel.Sheets.Action) | What an own action did, for OwnHitWatch: the damage on its main target, against the potency its text states; and for the Blue Mage, whether a spell of the fixed-or-lethal class did anything and which states the targets resisted (A507). | beschrieben |
| ObserveSleep(ActionEffectSet, ulong) | What every Sleep or Repose did to its targets - the player's own in full, anyone's towards the halving of repeated sleeps - and every other action of another source resolving - the watched cast going off - for SleepInterruptWatch (concept … | beschrieben |
| ObserveStuns(ActionEffectSet) | What a set did to stuns, target by target, for StunWatch: a stun put on, a stun the game reports as fully resisted, one it reports as without effect while a longer stun runs, and damage - an action that stunned before and now only damages … | beschrieben |
| PromisedTargetStatuses(uint) | The statuses an own action puts on its target by the rotation's setting, where its effect text names no chance for them: a hit without them did not land them (OwnHitWatch). | beschrieben |
| ReachedTarget(TargetEffect) | Whether the action reached this target at all: damage of any kind, or a hit that an invulnerability, an evasion or a resistance turned away. | beschrieben |
| ReachedTargets(ActionEffectSet) | How many targets the action reached, party or not, each once. | beschrieben |
| ReachedYourSide(ActionEffectSet, IBattleChara) | Whether the action reached the player, a party member or an object of the player's. | beschrieben |
| RecordAbsorbed(ActionEffectSet, IBattleChara, IBattleChara) | The enemy's danger, the floor of a heal over time, and for the player the stream of damage a barrier would face and the open hold of a predicted mitigation. Not the largest burst in the Crucible: that asks what the health loses. | beschrieben |
| RecordAreaSeriesSpan(uint, float) | How long a listed area series hits after its first landing: DataCenter.AreaShareNow counts only the mitigation that stands until its last hit (A460). | beschrieben |
| RecordCrucibleHits(ActionEffectSet, IBattleChara) | K1 of the Crucible (concept 21, A549): every damage of the player or an object of his on an enemy of the fight in progress, for the bonus of a hit on a weakness and for the share of damage hitting each weakness. | beschrieben |
| RecordEnemyDanger(ActionEffectSet, IBattleChara, IBattleChara) | Concept 03, "Zielart ohne Tank und Heiler" (A541, A582): an enemy's damage on the player, the party members and the player's own objects, and its heals on other enemies, into its danger per second. | beschrieben |
| RecordFollowUpOfEmptyLanding(ActionEffectSet, Lumina.Excel.Sheets.Action, IBattleChara, bool) | Reads a same-named hit after an empty landing as that landing: whether it reached the player, for "Skip area defence for casts that missed you", and how hard it hit, for the damage table. | beschrieben |
| RecordHealsByOthers(ActionEffectSet, IBattleChara) | Concept 07, "Einen Heilzauber abbrechen, den andere überflüssig gemacht haben" (A545): a heal on a party member from a source that is neither the player nor one of his objects nor an enemy - another healer, an NPC, the member himself. | beschrieben |
| ScoreSmallCastHold(ActionEffectSet, Lumina.Excel.Sheets.Action) | What an enemy action took from the party member it hit hardest, for the hold on a small cast (concept 08, "Die Zurückhaltung muss sich selbst bewerten"). | beschrieben |
| SeriesShare(AreaLanding, out float, out float) | The span is the time from the series' first landing to this one: how long after its first hit the series still hits. Sound: the highest sum on a member without a vulnerability, 0 without one. | beschrieben |
| SoundSum(AreaSeries) | The highest sum among the members no landing of the series struck under a vulnerability; 0 where only tanks are left beside vulnerable ones, whose share of the same hit is smaller than the party's. | beschrieben |
| SourceCommit() | The commit this build was made from, so an uploaded trace can be matched to the code that wrote it: the version is the same for every build on the branch, and a day carries several commits. | beschrieben |
| StatusesAppliedTo(ActionEffectSet, ulong) | The statuses an effect set puts on one target: the entry's value is the status id. | beschrieben |
| StrikesSomeone(ActionEffectSet) | True when the action did damage to at least one target. | beschrieben |
| SubmitAreaLanding(AreaLanding) | Queues a landing of an area action for measurement and processes every one whose absorbed damage is known by now. | beschrieben |
| TraceHitFromUnreadSource(ActionEffectSet, IBattleChara) | A hit on the player from a source this handler does not read as an enemy: none at all, because the object table does not hold it (ECommons resolves the source there, Svc.Objects.SearchById, and a client with many figures around need not … | beschrieben |
| TryGetDamageEntry(TargetEffect, out EffectEntry) | Gets the first damage entry an action has on a target; false, with an empty entry, when it did no damage there. Further damage entries are not returned. | beschrieben |
| UnmitigatedScale(uint, IBattleChara, IBattleChara?) | What scales a hit on a member back to an unmitigated one: divided by what the mitigation on him and on the attacker let through when the effect arrived, by the figures of the effect texts, and scaled to his maximum without a raise. | beschrieben |
| UnmitigatedShare(float, uint, IBattleChara, IBattleChara?) | A share of the member's maximum HP a hit took, unmitigated (A441, UnmitigatedScale), at most his whole health. | beschrieben |

## Watcher.ActorControlDelegate

Signature of the game function that handles control messages for a character, such as damage or healing ticks, cancelled casts and rejected actions. (beschrieben)

[Watcher.cs](../../RotationSolver/Engine/Watcher.cs)

## Watcher.AreaLanding

One landing of an area action, from its report until every part of it is known: what it took from each member, and what it says about the action (FinishAreaLanding). Everything about caster and members is read when the report arrives. (beschrieben)

[Watcher.AreaDamage.cs](../../RotationSolver/Engine/Watcher.AreaDamage.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| IsFollowUp | = Listed != ActionId | abgeleitet |

## Watcher.AreaSeries

A listed cast that lands several times - a series of hits after one cast, Bodyweight Exorcism's four in three-second steps - is rated by what the whole series takes from a member, not by its largest hit: one hit of it leaves everybody above the area heal line, the series does not, and "Skip mitigation for small area casts" mitigates in full a hit after which healing is called for (A349). A landing belongs to the series while it follows the previous one sooner than the action's own cast time: the caster could not have cast it again in between, so it is the same use, or another caster's - a mechanic's helpers, a pack -, and they reach the party together. A member's sum stops at his whole health, the most the table holds (IsWithinWholeHealth). Whoever cast it, because the readers rate one announced cast at a time and would otherwise see a single hit of the pack or the mechanic. Except a targetable enemy casting anew - it already landed in the series, and its own previous landing lies at least a cast time back: the pack's round is over, and the landing starts a new series. Without that, a big pull of like enemies kept one series running while any of them filled the gap, and its sum grew with the pull, not the attack - three enemies recasting an 8 % area cast every 8 s stood at 64 % instead of 24 % (area\_series\_model.py). Untargetable casters, the mechanic objects, keep the gap rule alone: a helper casting twice in one mechanic would split it, and part of the towers would be rated (concept 13, A480). (beschrieben)

[Watcher.AreaDamage.cs](../../RotationSolver/Engine/Watcher.AreaDamage.cs)

## Watcher.FirstPart

The last landing of each listed area cast that reached at least two party members, by name: whom it reached, and when its last part landed. Game thread only, like the landings themselves. (beschrieben)

[Watcher.AreaDamage.cs](../../RotationSolver/Engine/Watcher.AreaDamage.cs)
