# Engine.Watcher

<!-- Written by function_docs.py; changes here are overwritten. -->

Ein Typ aus Engine.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

## Watcher

Watches the game's action effects and actor-control events and feeds everything that learns from them: hits on the player and party, area and tankbuster tables, stuns, sleeps, damage and heal ticks, own hits, rejected actions, and the lines of the defence trace. Enable hooks it, Disable unhooks it. (beschrieben)

[Watcher.AbsorbedDamage.cs](../../RotationSolver/Engine/Watcher.AbsorbedDamage.cs) · [Watcher.AreaDamage.cs](../../RotationSolver/Engine/Watcher.AreaDamage.cs) · [Watcher.AreaFollowUp.cs](../../RotationSolver/Engine/Watcher.AreaFollowUp.cs) · [Watcher.Crucible.cs](../../RotationSolver/Engine/Watcher.Crucible.cs) · [Watcher.HealTarget.cs](../../RotationSolver/Engine/Watcher.HealTarget.cs) · [Watcher.HitResponse.cs](../../RotationSolver/Engine/Watcher.HitResponse.cs) · [Watcher.Universal.cs](../../RotationSolver/Engine/Watcher.Universal.cs) · [Watcher.cs](../../RotationSolver/Engine/Watcher.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| ActionFromEnemy(ActionEffectSet) | Reads every action effect that arrives, whatever its source: hands it to the watches for stuns, gazes, heals, markers and tank swaps, and for an enemy's action records its damage on the player, knockbacks, tankbusters and area hits and … | beschrieben |
| ActionFromSelf(ActionEffectSet) | Reads the effects of the player's own actions, auto-attacks left out: records the action, the heal, status and MP gain on their way, and the enemies struck, feeds the watches that measure own heals and hits, and queues the macros set for … | beschrieben |
| ActionTypeOf(ActionEffectSet) | The kind of action behind an effect set, read from the one byte the game gives it. | 1× bestätigt |
| ActorControlDetour(uint, uint, uint, uint, uint, uint, uint, uint, uint, uint, ulong, byte) | Passes on what the server reports about a character after the game has handled it: damage and healing ticks, cancelled casts and rejected own actions go to the trackers that learn from them. Errors are only logged. | beschrieben |
| AddAbsorbedToSeriesAndSwap(ActionEffectSet, IBattleChara, IBattleChara, uint, uint, float) | The damage of a series of hits on the player, and the tankbuster a repeat of which the tank swap weighs. | 1× bestätigt |
| AddAreaShare(AreaLanding, ulong, float, float, bool, bool) | Enters what an area hit took from a member, scaled to an unmitigated hit and capped at his whole health; the highest value per member stays. Also marks him as giving no clean reading or as a tank. A share of zero is ignored. | beschrieben |
| AidOf(bool) | The mark of a beneficial status on an enemy or a heal of one: on the caster itself or on another enemy. | beschrieben |
| AmountsByTarget(ActionEffectSet, ActionEffectType) | What each object took of one kind of amount from one effect set. | 1× bestätigt |
| AnyDead(Dictionary\<ulong, DateTime\>.KeyCollection) | Returns whether the object table shows any of these casters dead. | beschrieben |
| ClearLandings() | Forgets, at the end of a fight, the casts that wait for a hit of their own or another name, the group hits noted by name and the landings without damage that still wait for one: a hit that wipes the party ends the fight itself. | beschrieben |
| CloseAreaSeries(uint, AreaSeries) | Stores what a finished series of area hits shows: its span in seconds and, if every landing was clean and it was not cut short, its summed damage as a clean reading. Does nothing for a series that was never measured. | beschrieben |
| CloseEndedAreaSeries() | Closes every area series whose last landing lies further back than the action's cast time: nothing can follow it any more. | beschrieben |
| DamagedPartyMembers(ActionEffectSet) | How many party members this set reached, for the trace line of an area landing: "missed you" with party members reached says he stood out of it; with none, the set carried no hit at all and the damage came another way (trace of 01.10.2026 … | 1× bestätigt |
| DamageShareOn(ActionEffectSet, ulong, uint) | Returns the damage an action did to one target as a share of the given maximum HP, all its hits summed; barriers are not included. 0 when it was not hit; can exceed 1. | beschrieben |
| Disable() | Stops listening to action effects and control messages and ends the defence trace. | beschrieben |
| Enable() | Starts listening to action effects and control messages, and writes the settings and learned tables in force to the defence trace. A failed hook for the control messages is only logged; the rest keeps working. | beschrieben |
| FinishAreaLanding(AreaLanding) | How hard a listed action hits, into its table: DataCenter.AreaCastIsWorthMitigating reads it, and the store carries it past the session - without it every login would start from nothing, and a fight progged over several evenings would … | beschrieben |
| FinishAreaLandings() | Every landing whose hits are known, but none before an earlier one of the same action: a series adds them in order. | 1× bestätigt |
| FullAmount(EffectEntry) | Amounts are read in full, never from .value alone (ActionEffectReading.FullAmount). | 1× bestätigt |
| HasDamage(TargetEffect) | Whether the effect on this target carries damage of any kind. | 1× bestätigt |
| HasNoCastOfItsOwn(ActionSheet) | = action.Cast100ms == 0 && action.GetActionCate() != ActionCate.Autoattack | abgeleitet |
| HasOpenLanding(uint) | True while a landing of this listed action still waits for its measurement, so its series must not be closed yet. | beschrieben |
| HealedCritically(ActionEffectSet, ulong) | True when the action healed this target with a critical heal. | beschrieben |
| IsCleanAreaReading(AreaLanding) | A landing that can give a clean reading: no damage up on the caster, and no hit whose absorbed part stayed open - the mitigation divided out does not know it, and it raises the figure (concept 13, rule 2). | beschrieben |
| IsDamageEntry(ActionEffectType) | Damage, blocked and parried damage (ActionEffectReading.IsDamage). | 1× bestätigt |
| IsDead(ulong) | Whether the object table shows this figure dead; one that is gone from it is not known to be. | beschrieben |
| IsHitOfOtherName(ActionSheet, string, int, out uint) | Whether a hit belongs to the last empty landing although it bears another name: it has no cast of its own, is no auto-attack, struck two party members or more and came within a global cooldown of the landing or of the namesake that … | beschrieben |
| IsHostileSource(ActionEffectSet) | True when the action comes from an enemy, or from an enemy-side figure that is untargetable or whose action reached a party member. | beschrieben |
| IsOnYourSide(ulong, IBattleChara) | The player, a party member, or an object the player owns. | 1× bestätigt |
| IsSecondPart(ActionEffectSet, string, out uint) | Returns whether this hit is the second part of a listed area cast that has just hit, and that cast's id: same name, sooner after the last part than the cast takes, on every living member the cast reached, two at least; a namesake on one or … | beschrieben |
| IsSoftened(EffectEntry) | A block or a parry takes part of the hit off, and no status carries it: the reading is smaller than the hit. | beschrieben |
| IsSoftenedOn(ActionEffectSet, ulong) | Whether any damage an action did to one target was blocked or parried. | beschrieben |
| IsStun(uint) | True when the status id is one of the known stuns. | beschrieben |
| LaysHarmfulStatus(TargetEffect, Lumina.Excel.ExcelSheet\<Lumina.Excel.Sheets.Status\>) | Whether the effect lays a detrimental status the game shows on its target. | beschrieben |
| MarkerLocksRunning() | Stage 4a (concept 13): the marker locks that hold in the running game version; the rest are taken over. | 1× bestätigt |
| MarkMeasuredUnmitigated(uint) | An action measured since the readings are stored unmitigated (A441). | 1× bestätigt |
| NoteAreaHit(AreaLanding, ActionEffectSet, IBattleChara, EffectEntry, IBattleChara?) | What an area hit takes from one member, as a share of his maximum HP - or nothing, when the reported amount reaches his whole health (A298): the report is what got through his barrier, so such a hit kills from full health and through it … | beschrieben |
| NoteFirstPart(ActionEffectSet, Lumina.Excel.Sheets.Action) | Remembers which party members a listed area cast has just reached, under its name, so that a later action of the same name can be recognised as its next part. Forgets the name when it reached fewer than two. | beschrieben |
| NoteGroupHit(ActionEffectSet, ActionSheet) | Notes when an enemy action struck two party members or more, by its name and, without a cast of its own, whatever its name: what keeps a landing without damage from being rated 0. | beschrieben |
| NoteHitOnPlayer(ActionEffectSet, IBattleChara) | Notes in combat that an enemy's action dealt damage to the player: proof for this fight that he is attacked, not only held. Also notes the hits the head markers announced ( NoteMarkerHits). | beschrieben |
| NoteMarkerHits(ActionEffectSet) | The head markers an enemy's action resolves, for the movement lock (A1338): those on everyone it reached. | beschrieben |
| NoteReachedOthers(uint, bool, int) | Records for an area action that its landing missed the player and hit at least two others, more than a single target, as in DataCenter.AreaCastReachesParty; any other landing removes the record. | beschrieben |
| NoteSeriesReading(uint, float, bool) | Returns whether a landing goes in as a clean reading at once: a single landing of an action not known as a series does, a running sum of a series does not, as the whole series goes in clean when it ends (CloseAreaSeries). | beschrieben |
| ObserveHarmfulCast(ActionEffectSet, IBattleChara, IBattleChara) | Concept 08, "Andere schädliche Wirkungen" (A995): what a landing of a cast enemy action did beyond its damage - a detrimental status on the player, a member or his objects; a beneficial status on an enemy, the caster included, or a heal of … | beschrieben |
| ObserveOwnHits(ActionEffectSet, Lumina.Excel.Sheets.Action) | Hands what an own action did to its watchers: damage on the main target against its stated potency (OwnHitWatch), PvP hits, parries, for a tank outside PvP the enemies hit (LoosePack); for the Blue Mage also whether a fixed-or-lethal spell … | beschrieben |
| ObserveSleep(ActionEffectSet, ulong) | What every Sleep or Repose did to its targets - the player's own in full, anyone's towards the halving of repeated sleeps - and every other action of another source resolving - the watched cast going off - for SleepInterruptWatch (concept … | 1× bestätigt |
| ObserveStuns(ActionEffectSet) | Passes to StunWatch what a set did to stuns, target by target: a stun put on, one fully resisted, or damage, with whether the game reported a stun as without effect because a longer one runs; an action that stunned before and now only … | beschrieben |
| PromisedTargetStatuses(uint) | The statuses an own action puts on its target by the rotation's setting, where its effect text names no chance for them: a hit without them did not land them (OwnHitWatch). | 1× bestätigt |
| RateHarmlessLandings() | Rates 0 the listed casts that took nothing from two members or more and that nothing followed within a global cooldown. One whose damage came as a hit of its own stays unrated, and unrated is mitigated. Asked every frame. | beschrieben |
| ReachedTarget(TargetEffect) | Whether the action reached this target at all: damage of any kind, or a hit that an invulnerability, an evasion or a resistance turned away. | 1× bestätigt |
| ReachedTargets(ActionEffectSet) | How many targets the action reached, party or not, each once. | 1× bestätigt |
| ReachedYourSide(ActionEffectSet, IBattleChara) | Whether the action reached the player, a party member or an object of the player's. | 1× bestätigt |
| RecordAbsorbed(ActionEffectSet, IBattleChara, IBattleChara) | Adds what a barrier took of an enemy's hit, once known, to the enemy's danger and to the floor of a heal over time, for the player also to his damage intake per second and to the damage stream a barrier would face. | beschrieben |
| RecordAreaSeriesSpan(uint, float) | How long a listed area series hits after its first landing: DataCenter.AreaShareNow counts only the mitigation that stands until its last hit (A460). | 1× bestätigt |
| RecordCrucibleHits(ActionEffectSet, IBattleChara) | Records in a Crucible fight, for actions of the player or his objects: every damage on an enemy, for the weakness bonus and each weakness's share of damage; the player's own healing on himself, for gear that adds to it; and the last own … | beschrieben |
| RecordEnemyDanger(ActionEffectSet, IBattleChara, IBattleChara) | Adds an enemy's damage on the player, party members and the player's own objects, and its heals on other enemies, to its danger per second. | beschrieben |
| RecordFollowUpOfEmptyLanding(ActionEffectSet, Lumina.Excel.Sheets.Action, IBattleChara, bool) | Reads a hit after an empty landing as that landing, under the same name or, within a global cooldown and without a cast of its own, under another: whether it reached the player, for "Skip area defence for casts that missed you", and how … | beschrieben |
| RecordHealsByOthers(ActionEffectSet, IBattleChara) | Records each heal on a party member from a source that is neither the player nor one of his objects nor an enemy - another healer, an NPC, the member himself - for the rule that breaks off a heal made needless. | beschrieben |
| ScoreSmallCastHold(ActionEffectSet, Lumina.Excel.Sheets.Action) | What an enemy action took from the party member it hit hardest, for the hold on a small cast (concept 08, "Die Zurückhaltung muss sich selbst bewerten"). | 1× bestätigt |
| SeriesShare(AreaLanding, out float, out float) | Adds the landing to its running series, or closes that and starts a new one, and returns the highest damage sum on any member, at most 1. | beschrieben |
| SoundSum(AreaSeries) | The highest sum among the members no landing of the series struck under a vulnerability, blocked or parried; 0 where only tanks are left, whose share of the same hit is smaller than the party's. | beschrieben |
| SourceCommit() | The commit this build was made from, so an uploaded trace can be matched to the code that wrote it: the version is the same for every build on the branch, and a day carries several commits. | 1× bestätigt |
| StatusesAppliedTo(ActionEffectSet, ulong) | The statuses an effect set puts on one target: the entry's value is the status id. | 1× bestätigt |
| StrikesSomeone(ActionEffectSet) | True when the action did damage to at least one target. | beschrieben |
| SubmitAreaLanding(AreaLanding) | Queues a landing of an area action for measurement and processes every one whose absorbed damage is known by now. | beschrieben |
| TraceHitFromUnreadSource(ActionEffectSet, IBattleChara) | A hit on the player from a source this handler does not read as an enemy: none at all, because the object table does not hold it (ECommons resolves the source there, Svc.Objects.SearchById, and a client with many figures around need not … | **verlässlich** |
| TryGetDamageEntry(TargetEffect, out EffectEntry) | Gets the first damage entry an action has on a target; false, with an empty entry, when it did no damage there. Further damage entries are not returned. | beschrieben |
| UnmitigatedScale(uint, IBattleChara, IBattleChara?) | What scales a hit on a member back to an unmitigated one: divided by what the mitigation on him and on the attacker let through when the effect arrived, by the figures of the effect texts, and scaled to his maximum without a raise. | 1× bestätigt |
| UnmitigatedShare(float, uint, IBattleChara, IBattleChara?) | A share of the member's maximum HP a hit took, unmitigated (A441, UnmitigatedScale), at most his whole health. | 1× bestätigt |
