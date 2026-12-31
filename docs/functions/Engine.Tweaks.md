# Engine.Tweaks

<!-- Written by function_docs.py; changes here are overwritten. -->

Ausgleich von Animationssperre und Abklingzeit gegen Verzögerung und Bildrate.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

## AnimationLockTweak

Shortens the player's animation lock after instant actions by the measured part of the delay between request and server answer: the zone's least delay less the mean deviation plus a self-adjusting extra, never beyond its longest delay. Casts carry no such delay. Holds for the zone when another tool changes the lock; also measures the weave window. (beschrieben)

[AnimationLockTweak.Timing.cs](../../RotationSolver/Engine/Tweaks/AnimationLockTweak.Timing.cs) · [AnimationLockTweak.cs](../../RotationSolver/Engine/Tweaks/AnimationLockTweak.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AbilityWindow(uint) | Seconds an ability blocks before the GCD: its lock as the server last gave it (else the usual lock) plus the rest expected after it, before the first answer in the zone the rest of the one before. | 1× bestätigt |
| Apply(uint, float, float, float, float, out float) | Returns how much the caller should take off the animation lock, 0 unless this answer belongs to the request recorded last and the reduction is allowed; delay is the time since that request. | beschrieben |
| ConflictingTool | A tool that shortens the lock itself and is not switched off by RSR: XivAlexander in the game's process, or NoClippy while RSR does not take it over. Null when none. | 1× bestätigt |
| DelayEstimate | Gets the rest an instant action is expected to keep after its lock now: what remains of the delay after the reduction, mean plus mean deviation; 0 before the first measurement (concept 03, "Weben, Animationssperre und Latenz", A753). | 1× bestätigt |
| DelayMost | The longest delay to the server's answer measured in this zone, in seconds; 0 before the first. The lead with which RSR turns away from a gaze (concept 03, "Zeitraum und Wegdrehen", A774). | 1× bestätigt |
| Frame(ActionManager\*, float) | Once per frame from the action manager's update: frame time, clipping, GCD time with nothing queued, the fight's end. | 1× bestätigt |
| GiveBackOtherTools() | Gives the other tools their settings back, as far as RSR took them. | 1× bestätigt |
| HasTakenOver(string) | True when RSR has switched off the named setting of BossModReborn for this session and still has to give it back. | **verlässlich** |
| KeptEstimate | The rest an action is expected to keep after its lock: with RSR cutting, what the current cut leaves of the zone's delays, mean plus mean deviation; else what the zone's answers kept after every tool. 0 before the first measurement. | 1× bestätigt |
| Learn(float) | Learns the delay of an answer to the last request and returns what may come off its lock: the zone's measured envelope of the network round trip plus the controller's extra, both from the earlier answers. | 1× bestätigt |
| LookForOtherTools() | Looks for another tool that shortens the animation lock, XivAlexander or NoClippy with its compensation on, and stores its name so that RSR does not shorten as well; null when there is none or RSR has taken NoClippy over. Traces a new find. | beschrieben |
| NoClippyCompensation() | NoClippy's saved switch for its compensation (EnableAnimLockComp in its configuration file beside RSR's); on when the file has no such entry, its default; null when there is no file or it cannot be read. | 1× bestätigt |
| NoteAnswer(ushort) | Takes in the server's answer to a request sequence: every instant request skipped since the last answer counts as unanswered and shrinks the next cut; skipped casts and sequences never seen as a request do not count. | beschrieben |
| NoteReduction(float) | A reduction RSR applied, for the fight's line. | 1× bestätigt |
| NoteRequest(ActionManager\*, ActionType, uint) | Notes a request the player just sent: a cast's sequence number is kept apart, an instant one is stored with its action, kind and time since the last answer. | beschrieben |
| Observe(uint, bool, float, float, float) | An answer to the player's own instant action: the delay from the request, the lock the packet gave, and the game's lock right after every tool handled it. An item's lock says nothing about an action, and its number may be one's. | 1× bestätigt |
| RecordRequest(uint, float) | Record initial animation lock after action request | 1× bestätigt |
| ReductionAllowed | Whether the lock may be shortened now: the setting is on, no other tool shortens it, and the packet check has not found one in this zone. PvP as PvE (concept 03, A755). | 1× bestätigt |
| ResetOnZoneChange() | Starts the lock and delay measurements anew when the area has changed and looks for other lock tools again. What an action kept after its lock is carried over as an estimate until the first answer. | beschrieben |
| RestLeftBy(float) | What the cut leaves of each delay the zone saw, mean plus mean deviation: once per answer, the list one entry per answer in the zone. | 1× bestätigt |
| SanityCheck(float, float, float) | Compares the animation lock in the packet, after it and in the game, in seconds. If they differ or the value is no multiple of a hundredth, another tool changes it: RSR's lock reduction then stays off until the area changes. | beschrieben |
| SawRequest(ushort) | True when a request of the player with this sequence number, instant or cast, was recorded and not yet cleared; a false answer means an action ran past RSR's hook. | beschrieben |
| ScheduleOtherTools(bool) | Concept 24, "Fehlertoleranz" (A795): the other tools are taken over and looked for in the framework's update, not here - this runs from the game's action update and its effect handler, and BossMod's IPC, NoClippy's command and the walk … | 1× bestätigt |
| TakeOverOtherTools() | Switches BossModReborn's two lock tweaks off for the session without saving (its transient setting) and NoClippy's compensation off by its command, while RSR's own are on; gives them back when not. | 1× bestätigt |
| TakeOverWanted | = Service.Config.TakeOverOtherLockTools && Service.Config.RemoveAnimationLockDelay | abgeleitet |
| TraceFight() | Writes one trace line on the action timing of the fight that ended, with delays, weave window, shortened locks and GCDs held back, and resets the sums. Writes nothing for a fight without actions. | beschrieben |
| TraceUnanswered(ushort) | A765 (concept 03, "Weben, Animationssperre und Latenz"): an instant request without an answer, with what it was and how long after the previous answer it left, against that answer's lock - whether the server refused it as early. | 1× bestätigt |
| XivAlexanderLoaded() | True when XivAlexander is loaded into the game's process; false also when the list of modules cannot be read. | beschrieben |

## AnimationLockTweak.FightTiming

The sums of one fight's action timing: answers, delays and rest after the lock in seconds, how often and by how much the lock was shortened, GCDs and abilities, GCDs a lock held back, idle time and requests without an answer. Written out by TraceFight. (beschrieben)

[AnimationLockTweak.Timing.cs](../../RotationSolver/Engine/Tweaks/AnimationLockTweak.Timing.cs)

## CooldownDelayTweak

Framerate-dependent cooldown reduction. Imagine game is running at exactly 100fps (10ms frame time), and action is queued when remaining cooldown is 5ms. On next frame (+10ms), cooldown will be reduced and clamped to 0, action will be executed and it's cooldown set to X ms - so next time it can be pressed at X+10 ms. If we were running with infinite fps, cooldown would be reduced to 0 and action would be executed slightly (5ms) earlier. We can't fix that easily, but at least we can fix the cooldown after action execution - so that next time it can be pressed at X+5ms. We do that by reducing actual cooldown by difference between previously-remaining cooldown and frame delta, if action is executed at first opportunity. (1× bestätigt)

[CooldownDelayTweak.cs](../../RotationSolver/Engine/Tweaks/CooldownDelayTweak.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| CalculateAdjustment(float, float, float) | Returns the seconds by which a frame overshot the moment the action was ready, to be credited to its cooldown: 0 when the setting is off or nothing had to be waited for, at most one mean frame. | beschrieben |
| MaxCooldownAdjust | At most one mean frame of the zone: what a frame costs is credited back (A753). | 1× bestätigt |
| StartAdjustment(float, float, float) | Start adjustment calculation based on previous conditions | 1× bestätigt |
| StopAdjustment() | Stop the current adjustment | 1× bestätigt |
