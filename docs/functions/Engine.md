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

## Watcher

Watches the game's action effects and actor-control events and feeds everything that learns from them: hits on the player and party, area and tankbuster tables, stuns, sleeps, damage and heal ticks, own hits, rejected actions, and the lines of the defence trace. Enable hooks it, Disable unhooks it. (beschrieben)

[Watcher.AbsorbedDamage.cs](../../RotationSolver/Engine/Watcher.AbsorbedDamage.cs) · [Watcher.AreaDamage.cs](../../RotationSolver/Engine/Watcher.AreaDamage.cs) · [Watcher.Crucible.cs](../../RotationSolver/Engine/Watcher.Crucible.cs) · [Watcher.HealTarget.cs](../../RotationSolver/Engine/Watcher.HealTarget.cs) · [Watcher.HitResponse.cs](../../RotationSolver/Engine/Watcher.HitResponse.cs) · [Watcher.Universal.cs](../../RotationSolver/Engine/Watcher.Universal.cs) · [Watcher.cs](../../RotationSolver/Engine/Watcher.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| ActionFromEnemy(ActionEffectSet) | Reads every action effect that arrives, whatever its source: hands it to the watches for stuns, gazes, heals, markers and tank swaps, and for an enemy's action records its damage on the player, knockbacks, tankbusters and area hits and … | beschrieben |
| ActionFromSelf(ActionEffectSet) | Reads the effects of the player's own actions, auto-attacks left out: records the action, the heal, status and MP gain on their way, and the enemies struck, feeds the watches that measure own heals and hits, and queues the macros set for … | beschrieben |
| ActionTypeOf(ActionEffectSet) | The kind of action behind an effect set, read from the one byte the game gives it. | 1× bestätigt |
| ActorControlDetour(uint, uint, uint, uint, uint, uint, uint, uint, uint, uint, ulong, byte) | Passes on what the server reports about a character after the game has handled it: damage and healing ticks, cancelled casts and rejected own actions go to the trackers that learn from them. Errors are only logged. | beschrieben |
| AddAbsorbedToSeriesAndSwap(ActionEffectSet, IBattleChara, IBattleChara, uint, uint, float) | The damage of a series of hits on the player, and the tankbuster a repeat of which the tank swap weighs. | 1× bestätigt |
| AddAreaShare(AreaLanding, ulong, float, float, bool, bool) | Enters what an area hit took from a member, scaled to an unmitigated hit and capped at his whole health; the highest value per member stays. Also marks him as vulnerable or as a tank. A share of zero is ignored. | beschrieben |
| AmountsByTarget(ActionEffectSet, ActionEffectType) | What each object took of one kind of amount from one effect set. | 1× bestätigt |
| ClearLandings() | Forgets the casts that wait for a hit of the same name, at the end of a fight. | 1× bestätigt |
| CloseAreaSeries(uint, AreaSeries) | Stores what a finished series of area hits shows: its span in seconds and, if every landing was clean and it was not cut short, its summed damage as a clean reading. Does nothing for a series that was never measured. | beschrieben |
| CloseEndedAreaSeries() | Closes every area series whose last landing lies further back than the action's cast time: nothing can follow it any more. | 1× bestätigt |
| DamagedPartyMembers(ActionEffectSet) | How many party members this set reached, for the trace line of an area landing: "missed you" with party members reached says he stood out of it; with none, the set carried no hit at all and the damage came another way (trace of 01.10.2026 … | 1× bestätigt |
| DamageShareOn(ActionEffectSet, ulong, uint) | Returns the damage an action did to one target as a share of the given maximum HP, all its hits summed; barriers are not included. 0 when it was not hit; can exceed 1. | beschrieben |
| Disable() | Stops listening to action effects and control messages and ends the defence trace. | beschrieben |
| Enable() | Starts listening to action effects and control messages, and writes the settings and learned tables in force to the defence trace. A failed hook for the control messages is only logged; the rest keeps working. | beschrieben |
| FinishAreaLanding(AreaLanding) | How hard a listed action hits, into its table: DataCenter.AreaCastIsWorthMitigating reads it, and the store carries it past the session - without it every login would start from nothing, and a fight progged over several evenings would … | 1× bestätigt |
| FinishAreaLandings() | Every landing whose hits are known, but none before an earlier one of the same action: a series adds them in order. | 1× bestätigt |
| FullAmount(EffectEntry) | Amounts are read in full, never from .value alone (ActionEffectReading.FullAmount). | 1× bestätigt |
| HasDamage(TargetEffect) | Whether the effect on this target carries damage of any kind. | 1× bestätigt |
| HasOpenLanding(uint) | True while a landing of this listed action still waits for its measurement, so its series must not be closed yet. | beschrieben |
| HealedCritically(ActionEffectSet, ulong) | True when the action healed this target with a critical heal. | beschrieben |
| IsCleanAreaReading(AreaLanding) | A landing that can give a clean reading: no damage up on the caster, and no hit whose absorbed part stayed open - the mitigation divided out does not know it, and it raises the figure (concept 13, rule 2). | **verlässlich** |
| IsDamageEntry(ActionEffectType) | Damage, blocked and parried damage (ActionEffectReading.IsDamage). | 1× bestätigt |
| IsHostileSource(ActionEffectSet) | True when the action comes from an enemy, or from an enemy-side figure that is untargetable or whose action reached a party member. | beschrieben |
| IsOnYourSide(ulong, IBattleChara) | The player, a party member, or an object the player owns. | 1× bestätigt |
| IsSecondPart(ActionEffectSet, string, out uint) | Returns whether this hit is the second part of a listed area cast that has just hit, and that cast's id: same name, sooner after the last part than the cast takes, on every living member the cast reached, two at least; a namesake on one or … | beschrieben |
| IsStun(uint) | True when the status id is one of the known stuns. | beschrieben |
| MarkerLocksRunning() | Stage 4a (concept 13): the marker locks that hold in the running game version; the rest are taken over. | 1× bestätigt |
| MarkMeasuredUnmitigated(uint) | An action measured since the readings are stored unmitigated (A441). | 1× bestätigt |
| NoteAreaHit(AreaLanding, ActionEffectSet, IBattleChara, uint, IBattleChara?) | What an area hit takes from one member, as a share of his maximum HP - or nothing, when the reported amount reaches his whole health (A298): the report is what got through his barrier, so such a hit kills from full health and through it … | 1× bestätigt |
| NoteFirstPart(ActionEffectSet, Lumina.Excel.Sheets.Action) | Remembers which party members a listed area cast has just reached, under its name, so that a later action of the same name can be recognised as its next part. Forgets the name when it reached fewer than two. | beschrieben |
| NoteHitOnPlayer(ActionEffectSet, IBattleChara) | Notes in combat that an enemy's action dealt damage to the player: proof for this fight that he is attacked, not only held. Any such hit but an auto-attack is also noted as the hit a marker on him announced, for the movement lock. | beschrieben |
| NoteReachedOthers(uint, bool, int) | Records for an area action that its landing missed the player and hit at least two others, more than a single target, as in DataCenter.AreaCastReachesParty; any other landing removes the record. | beschrieben |
| NoteSeriesReading(uint, float, bool) | Returns whether a landing goes in as a clean reading at once: a single landing of an action not known as a series does, a running sum of a series does not, as the whole series goes in clean when it ends (CloseAreaSeries). | beschrieben |
| ObserveHarmfulCast(ActionEffectSet, IBattleChara, IBattleChara) | Concept 08, "Andere schädliche Wirkungen" (A995): what a landing of a cast enemy action did beyond its damage - a detrimental status on the player, a member or his objects; a beneficial status on an enemy, the caster included, or a heal of … | 1× bestätigt |
| ObserveOwnHits(ActionEffectSet, Lumina.Excel.Sheets.Action) | Hands what an own action did to its watchers: damage on the main target against its stated potency (OwnHitWatch), PvP hits, parries, for a tank outside PvP the enemies hit (LoosePack); for the Blue Mage also whether a fixed-or-lethal spell … | beschrieben |
| ObserveSleep(ActionEffectSet, ulong) | What every Sleep or Repose did to its targets - the player's own in full, anyone's towards the halving of repeated sleeps - and every other action of another source resolving - the watched cast going off - for SleepInterruptWatch (concept … | 1× bestätigt |
| ObserveStuns(ActionEffectSet) | Passes to StunWatch what a set did to stuns, target by target: a stun put on, one fully resisted, or damage, with whether the game reported a stun as without effect because a longer one runs; an action that stunned before and now only … | beschrieben |
| PromisedTargetStatuses(uint) | The statuses an own action puts on its target by the rotation's setting, where its effect text names no chance for them: a hit without them did not land them (OwnHitWatch). | 1× bestätigt |
| ReachedTarget(TargetEffect) | Whether the action reached this target at all: damage of any kind, or a hit that an invulnerability, an evasion or a resistance turned away. | 1× bestätigt |
| ReachedTargets(ActionEffectSet) | How many targets the action reached, party or not, each once. | 1× bestätigt |
| ReachedYourSide(ActionEffectSet, IBattleChara) | Whether the action reached the player, a party member or an object of the player's. | 1× bestätigt |
| RecordAbsorbed(ActionEffectSet, IBattleChara, IBattleChara) | Adds what a barrier took of an enemy's hit, once known, to the enemy's danger and to the floor of a heal over time, for the player also to his damage intake per second and to the damage stream a barrier would face. | beschrieben |
| RecordAreaSeriesSpan(uint, float) | How long a listed area series hits after its first landing: DataCenter.AreaShareNow counts only the mitigation that stands until its last hit (A460). | 1× bestätigt |
| RecordCrucibleHits(ActionEffectSet, IBattleChara) | Records in a Crucible fight, for actions of the player or his objects: every damage on an enemy, for the weakness bonus and each weakness's share of damage; the player's own healing on himself, for gear that adds to it; and the last own … | beschrieben |
| RecordEnemyDanger(ActionEffectSet, IBattleChara, IBattleChara) | Adds an enemy's damage on the player, party members and the player's own objects, and its heals on other enemies, to its danger per second. | beschrieben |
| RecordFollowUpOfEmptyLanding(ActionEffectSet, Lumina.Excel.Sheets.Action, IBattleChara, bool) | Reads a same-named hit after an empty landing as that landing: whether it reached the player, for "Skip area defence for casts that missed you", and how hard it hit, for the damage table. | 1× bestätigt |
| RecordHealsByOthers(ActionEffectSet, IBattleChara) | Records each heal on a party member from a source that is neither the player nor one of his objects nor an enemy - another healer, an NPC, the member himself - for the rule that breaks off a heal made needless. | beschrieben |
| ScoreSmallCastHold(ActionEffectSet, Lumina.Excel.Sheets.Action) | What an enemy action took from the party member it hit hardest, for the hold on a small cast (concept 08, "Die Zurückhaltung muss sich selbst bewerten"). | 1× bestätigt |
| SeriesShare(AreaLanding, out float, out float) | Adds the landing to its running series, or closes that and starts a new one, and returns the highest damage sum on any member, at most 1. | beschrieben |
| SoundSum(AreaSeries) | The highest sum among the members no landing of the series struck under a vulnerability; 0 where only tanks are left beside vulnerable ones, whose share of the same hit is smaller than the party's. | 1× bestätigt |
| SourceCommit() | The commit this build was made from, so an uploaded trace can be matched to the code that wrote it: the version is the same for every build on the branch, and a day carries several commits. | 1× bestätigt |
| StatusesAppliedTo(ActionEffectSet, ulong) | The statuses an effect set puts on one target: the entry's value is the status id. | 1× bestätigt |
| StrikesSomeone(ActionEffectSet) | True when the action did damage to at least one target. | beschrieben |
| SubmitAreaLanding(AreaLanding) | Queues a landing of an area action for measurement and processes every one whose absorbed damage is known by now. | beschrieben |
| TraceHitFromUnreadSource(ActionEffectSet, IBattleChara) | A hit on the player from a source this handler does not read as an enemy: none at all, because the object table does not hold it (ECommons resolves the source there, Svc.Objects.SearchById, and a client with many figures around need not … | **verlässlich** |
| TryGetDamageEntry(TargetEffect, out EffectEntry) | Gets the first damage entry an action has on a target; false, with an empty entry, when it did no damage there. Further damage entries are not returned. | beschrieben |
| UnmitigatedScale(uint, IBattleChara, IBattleChara?) | What scales a hit on a member back to an unmitigated one: divided by what the mitigation on him and on the attacker let through when the effect arrived, by the figures of the effect texts, and scaled to his maximum without a raise. | 1× bestätigt |
| UnmitigatedShare(float, uint, IBattleChara, IBattleChara?) | A share of the member's maximum HP a hit took, unmitigated (A441, UnmitigatedScale), at most his whole health. | 1× bestätigt |

## Watcher.ActorControlDelegate

Signature of the game function that handles control messages for a character, such as damage or healing ticks, cancelled casts and rejected actions. (beschrieben)

[Watcher.cs](../../RotationSolver/Engine/Watcher.cs)

## Watcher.AreaLanding

One landing of an area action, from its report until every part of it is known: what it took from each member, and what it says about the action (FinishAreaLanding). Everything about caster and members is read when the report arrives. (1× bestätigt)

[Watcher.AreaDamage.cs](../../RotationSolver/Engine/Watcher.AreaDamage.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| IsFollowUp | = Listed != ActionId | abgeleitet |

## Watcher.AreaSeries

A listed cast that lands several times - a series of hits after one cast, Bodyweight Exorcism's four in three-second steps - is rated by what the whole series takes from a member, not by its largest hit: one hit of it leaves everybody above the area heal line, the series does not, and "Skip mitigation for small area casts" mitigates in full a hit after which healing is called for (A349). A landing belongs to the series while it follows the previous one sooner than the action's own cast time: the caster could not have cast it again in between, so it is the same use, or another caster's - a mechanic's helpers, a pack -, and they reach the party together. A member's sum stops at his whole health, the most the table holds (IsWithinWholeHealth). Whoever cast it, because the readers rate one announced cast at a time and would otherwise see a single hit of the pack or the mechanic. Except a targetable enemy casting anew - it already landed in the series, and its own previous landing lies at least a cast time back: the pack's round is over, and the landing starts a new series. Without that, a big pull of like enemies kept one series running while any of them filled the gap, and its sum grew with the pull, not the attack - three enemies recasting an 8 % area cast every 8 s stood at 64 % instead of 24 % (area\_series\_model.py). Untargetable casters, the mechanic objects, keep the gap rule alone: a helper casting twice in one mechanic would split it, and part of the towers would be rated (concept 13, A480). (1× bestätigt)

[Watcher.AreaDamage.cs](../../RotationSolver/Engine/Watcher.AreaDamage.cs)

## Watcher.FirstPart

The last landing of each listed area cast that reached at least two party members, by name: whom it reached, and when its last part landed. Game thread only, like the landings themselves. (1× bestätigt)

[Watcher.AreaDamage.cs](../../RotationSolver/Engine/Watcher.AreaDamage.cs)
