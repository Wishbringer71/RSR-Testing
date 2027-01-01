# Updaters

<!-- Written by function_docs.py; changes here are overwritten. -->

Was je Frame läuft: Ziele, Zustand, Bewegung, nächste Aktion, Automatik an und aus.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

## ActionQueueManager

Hooks the game's UseAction, so that action presses in combat are caught and queued for RSR's rotation instead of being executed at once, depending on the Intercept settings. (beschrieben)

[ActionQueueManager.Universal.cs](../../RotationSolver/Updaters/ActionQueueManager.Universal.cs) · [ActionQueueManager.cs](../../RotationSolver/Updaters/ActionQueueManager.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| BlackListedInterceptActionsContains(ActionID) | Returns whether the action is on the list of presses never intercepted: Ninja mudras, dance steps and finishes, and the Eukrasia actions. | beschrieben |
| CanInterceptAction(IAction) | Returns whether the action's cooldown allows queuing it: always with InterceptCooldown on, else only with a charge ready or one coming within InterceptActionTime seconds. | beschrieben |
| Disable() | DisposeActionHooks(); | abgeleitet |
| DisposeActionHooks() | Disables and releases the UseAction hook; a failure is only logged. | beschrieben |
| Enable() | InitializeActionHooks(); | abgeleitet |
| HandleInterceptedAction(IAction, uint, CommandTarget?) | Records the action as the current intercepted one, starts the Intercepting special command and queues the action with its target for InterceptActionTime seconds; does not execute it. Errors are logged, not thrown. | beschrieben |
| InitializeActionHooks() | Creates and enables the UseAction hook; a failure is only logged, and interception then stays off for the session. | beschrieben |
| PressedFriendlyTarget(IAction, ulong) | The party member the game was given with a press of a friendly action (concept 03, "Ein abgefangener Tastendruck auf einen Verbündeten behält sein Ziel"); null where RSR picks: a hostile action, no member, or - under "Hard target for all … | 1× bestätigt |
| PressedMoveIsUnsafe(IBaseAction, ulong) | Whether "Check intercepted movement actions with BossModReborn" keeps this press from going anywhere: the action moves the player, and the landing point measured now - against the target it goes to ( PressedMoveTarget), or at the placed … | beschrieben |
| PressedMoveTarget(IBaseAction, ulong) | The figure a pressed move goes to: the pressed target, else the hard target. | beschrieben |
| ShouldInterceptAction(uint) | Returns whether a press may be intercepted by kind: false for RSR's own next action, auto-attacks, limit breaks, the common PvP actions, unknown ids and the spell, weaponskill or ability kinds switched off in the settings. | beschrieben |
| UseActionDetour(ActionManager\*, uint, uint, ulong, uint, uint, int, bool\*) | Handles every UseAction call. | beschrieben |

## ActionQueueManager.UseActionDelegate

Signature of the game's ActionManager.UseAction for the hook; returns whether the game accepted the action. (beschrieben)

[ActionQueueManager.cs](../../RotationSolver/Updaters/ActionQueueManager.cs)

## ActionUpdater

Asks the current rotation for the next action each frame, tracks combat, movement and life times and Blue Mage and duty slots, and decides whether RSR may press now. Publishes changes of the next action over IPC. (beschrieben)

[ActionUpdater.Cost.cs](../../RotationSolver/Updaters/ActionUpdater.Cost.cs) · [ActionUpdater.Universal.cs](../../RotationSolver/Updaters/ActionUpdater.Universal.cs) · [ActionUpdater.cs](../../RotationSolver/Updaters/ActionUpdater.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| CalculateDesiredPositional() | Returns the positional of the next GCD, from its settings or the positional table; None without a GCD, while True North lasts past the current GCD or when the target has no positionals. | beschrieben |
| CanDoAction() | Returns whether RSR may press NextAction in this frame: player alive and free to act, no lock, cast or manual ground placement in the way, and the click delay over. A true result starts the next click delay. | beschrieben |
| ClearNextAction() | Clears the next action, the next GCD and the desired positional, raising their IPC events where they change. | beschrieben |
| DesiredPositional | The side of the enemy the next GCD wants the player on; None when standing there would gain nothing. A change raises the DesiredPositionalChanged IPC event. | beschrieben |
| DesiredPositionalChanged | = delegate { } | abgeleitet |
| Dispose() | = IPCSubscriber\_Common.DisposeAll(\_disposalTokens) | abgeleitet |
| DropGoneTargets() | Drops the next action and its GCD when the figure chosen for it has left the object table (concept 03, "Dritte Invariante"): True North and the windows read that target before the rotation chooses again. | 1× bestätigt |
| GateClosedByCastOrLock() | Whether the cast or the animation lock keeps the next action from being pressed (A744, concept 24): more of the running cast left than the lead, or the lock still running. | 1× bestätigt |
| HoldForManualPlacement(bool) | Concept 03, "Zielkreis von Hand: RSR drückt nicht dazwischen" (A1203, A1204): whether RSR holds its press because the game shows the circle of a ground-targeted action placed by hand. | 1× bestätigt |
| IsPlayerOccupied() | Returns whether the game keeps the player from acting: untargetable or missing, cutscene, mounted, swimming, unconscious and the like, or another action already queued in the game, which only the emergency heal ability and the mitigation … | beschrieben |
| LogError(string, Exception) | Reports a failure both in the plugin's system warnings and in the log. | beschrieben |
| ManualPlacementOpen(ActionManager\*) | Returns whether the circle of a ground action placed by hand is open. | beschrieben |
| MarkAreaChange() | \_changedArea = true; | abgeleitet |
| NextAction | The action RSR would press next, GCD or ability, or null. A change raises the NextActionChanged IPC event with the unadjusted action id, 0 for none. | beschrieben |
| NextActionChanged | = delegate { } | abgeleitet |
| NextGCDAction | The next GCD the rotation chose, or null. A change raises the NextGCDActionChanged IPC event with the adjusted action id (0 for none) and recomputes DesiredPositional. | beschrieben |
| NextGCDActionChanged | = delegate { } | abgeleitet |
| PlacementOutcome(ActionManager\*) | What closed the circle. | 1× bestätigt |
| PlayerHasLockActions(bool) | Returns whether a status keeps the player from acting for more than one second beyond the remaining GCD; statuses without an end count as lasting. Always false in PvP. trace notes an endless status in the trace file. | beschrieben |
| static ActionUpdater() | \_disposalTokens = EzIPC.Init(typeof(ActionUpdater), "RotationSolverReborn.ActionUpdater"); | abgeleitet |
| UpdateCombatInfo() | Refreshes per frame what the rotation reads about the fight: combat time, Blue Mage and duty slots, movement and life times, and the burst and speed records. | beschrieben |
| UpdateCombatTime(long) | Follows the game's combat flag, notes start and end of a fight in the trace and the learning records, and sets DataCenter.CombatTimeRaw in seconds (0 out of combat). | beschrieben |
| UpdateLifetime(long) | Sets the seconds the player has been dead or alive in DataCenter, each capped at 10 and 0 while the other applies; both are 0 without a player. A change of area restarts the alive time. Notes the moment of each death (LastOwnDeathTick). | beschrieben |
| UpdateMoving(long) | Sets how long the player has been moving or standing still in DataCenter, in seconds, each capped at 10 and 0 while the other applies. | beschrieben |
| UpdateNextAction() | Runs the current rotation and stores its next action and next GCD; both become null without a player or rotation, with no result or on an exception, which is logged. Afterwards feeds the action trace and the idle and burst watches. | beschrieben |
| UpdateSlots() | Reads the active Blue Mage spells and the duty actions into DataCenter; clears each list once the player leaves the job or the duty. | beschrieben |

## AutoAttackUpdater

Keeps the player's auto-attacks off while acting would do harm: hooks the game's auto-attack switch to refuse switching on, and switches running auto-attacks off. (beschrieben)

[AutoAttackUpdater.Target.cs](../../RotationSolver/Updaters/AutoAttackUpdater.Target.cs) · [AutoAttackUpdater.cs](../../RotationSolver/Updaters/AutoAttackUpdater.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Disable() | Disables and releases the auto-attack hook; a failure is only logged. | beschrieben |
| Enable() | Creates and enables the auto-attack hook; a failure is only logged. | beschrieben |
| MustNotAutoAttack() | Whether no auto-attack may run now: a status forbids every action, or BossModReborn's module forbids hitting the player's target (concept 03, "BossModReborns Reihenfolge und Sperren"). | beschrieben |
| PlayerHasNoCastingStatus() | Returns whether an auto-attack now would do harm: under Motion Tracker, or when ActionPenaltyWatch sees a penalty for acting that is active or lands before the attack does. False on an error or without a player. | beschrieben |
| SetAutoAttackStateDetour(AutoAttackState\*, bool, bool, bool) | Suppresses switching auto-attacks on, reporting success to the game, while RSR is on and MustNotAutoAttack holds; passes every other call on to the game. | beschrieben |
| Update() | Switches running auto-attacks off with the game's own toggle while MustNotAutoAttack holds, at most every ToggleCooldownMs milliseconds. | beschrieben |

## AutoAttackUpdater.SetAutoAttackStateDelegate

Signature of the game function that switches auto-attacks on or off, for the hook. (beschrieben)

[AutoAttackUpdater.cs](../../RotationSolver/Updaters/AutoAttackUpdater.cs)

## BlueMageSetTrace

Traces the Blue Mage's set: the active set whenever it changes and every own Blue Mage spell that lands without being in it, so a cast from outside the set can be explained. Also writes the enemies the Masked Carnivale briefing shows, once per stage. (beschrieben)

[BlueMageSetTrace.cs](../../RotationSolver/Updaters/BlueMageSetTrace.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| BriefingRead() | Writes the stage the Masked Carnivale briefing shows and, per act, the enemy ids it holds with the briefing sheet's name for each, once per stage chosen (concept 22, "Masked Carnivale", A510). | 1× bestätigt |
| Landed(Lumina.Excel.Sheets.Action) | Called when an own action lands. A Blue Mage spell not in the set is written, unless a set spell turns into it right now (White Death on Cold Fog, Divine Cataract on Chelonian Gate) - read through the game's adjusted id. | 1× bestätigt |
| Name(uint) | Returns the action's name in the client's language, "empty" for id 0 and "unknown" for an id without a row. | beschrieben |
| SlotsRead(uint\[\]) | Called after the slots were read; writes the set when it differs from the last one written. | 1× bestätigt |

## BMRPlanUpdater

A planned action leaves the queue with its window (concept 03, "Eine geplante Aktion von BossMod verfällt mit ihrem Plan"). (beschrieben)

[BMRPlanUpdater.ClosedWindows.cs](../../RotationSolver/Updaters/BMRPlanUpdater.ClosedWindows.cs) · [BMRPlanUpdater.cs](../../RotationSolver/Updaters/BMRPlanUpdater.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Disable() | Unsubscribes from the plan-changed event and resets the state; does nothing if not subscribed. | beschrieben |
| DropClosedActions() | Takes every queued planned action out of the queue whose window the current plan no longer holds open, for example after a phase change moved it, which BossMod does not announce. | beschrieben |
| DropQueuedActions() | Forgets which planned actions were queued and, if any was, takes all of them out of the queue of commanded actions. | beschrieben |
| Enable() | Subscribes to BossModReborn's plan-changed event; does nothing if already subscribed, and logs a failure, so that the next call tries again. | beschrieben |
| IsActive(in BMRPlannedAction, float, out float) | Returns whether the planned entry is a normal action whose window is open now, corrected by the seconds since the plan was read; windowEndIn is the time left in the window in seconds. | beschrieben |
| OnActionsChanged() | Marks the plan as changed, so the next update reads it again and may queue its actions once more. | beschrieben |
| QueueActiveActions(long) | Queues every planned action whose window is open, once per window and until the window ends, and drops queued ones whose window has closed. | beschrieben |
| Reset() | Takes all planned actions out of the queue of commanded actions and forgets when the plan was read, so the next update reads it anew; the plan stored in DataCenter stays. | beschrieben |
| Update() | Reads the plan from BossModReborn after a change or when FallbackPollIntervalSeconds have passed, then queues the actions whose window is open. | beschrieben |

## BossModUpdater

Reads BossModReborn's predicted hits into DataCenter.BMRHits (concept 08, "Die ganze Trefferliste"). (beschrieben)

[BossModUpdater.Hits.cs](../../RotationSolver/Updaters/BossModUpdater.Hits.cs) · [BossModUpdater.Targets.cs](../../RotationSolver/Updaters/BossModUpdater.Targets.cs) · [BossModUpdater.cs](../../RotationSolver/Updaters/BossModUpdater.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| \_safeIsDashSafe | Asks BossMod whether a dash from one position to another is safe. Gives true (safe) when BossMod does not offer the question or the call fails; a failure is logged at most every 10 s. | beschrieben |
| \_safeIsFixedDashSafe | Asks BossMod whether a dash of a fixed distance, forward or backward, is safe. Gives true (safe) when BossMod does not offer the question or the call fails; a failure is logged at most every 10 s. | beschrieben |
| \_safeIsPositionSafe | Asks BossMod whether a position is safe. Gives true (safe) when BossMod does not offer the question or the call fails; a failure is logged at most every 10 s. | beschrieben |
| CountParty(List\<ulong\>) | How many of the player's party, himself included, are among these entity ids. | beschrieben |
| DiscardPastEvent(float) | Turns a time of zero or less until a predicted damage event into float.MaxValue, no prediction, and passes any other on: an event already past would win the minimum against a valid prediction. | beschrieben |
| ListOf\`1(Func\<string\>?, string) | The entries of one of BossModReborn's lists; null when it has none to ask or the call fails. The version that renamed its functions brought the lists; the one before would refuse every call with an exception. | beschrieben |
| LogIpcError(string, Exception) | Logs a failed BossModReborn call at debug level, at most once per ErrorLogIntervalMs for each endpoint. | beschrieben |
| NormalizeTimer(float) | = float.IsFinite(value) && value \> 0f ? value : float.MaxValue | abgeleitet |
| ReadDirections() | Fills DataCenter.BMRDirections, asking for the list only while there is one; a duty can forbid a direction without an active module. | beschrieben |
| ReadHits(float, PredictedDamageType, ulong) | Fills DataCenter.BMRHits: every predicted hit with those it names, or, from a BossModReborn before 7.5.8.40, what its single values tell. nextIn, nextType and nextPlayers describe its soonest hit; hits already due are left out. | beschrieben |
| ReadSpot() | What BossModReborn says of the player's spot since 7.5.8.40: when a zone on it turns active, whether it lies outside the arena, and how long he may stand before its AI has to walk. All unknown before, without a player and when a call fails. | beschrieben |
| ReadTargets() | Fills DataCenter.BMRTargets; leaves it empty without an active module, with a BossModReborn before 7.5.8.40 and when the call fails. | beschrieben |
| SafeCall\`1(Func\<T\>?, T, string) | Calls a BossModReborn function and returns its result, or the fallback when the function is not bound or throws; a failure is logged. | beschrieben |
| Update() | Refreshes all BossModReborn values in DataCenter, the ranks of the enemies, the forbidden directions and the danger on the player's spot among them, or resets them when it is not available. | beschrieben |

## CancelCastUpdater

Cancels the player's running cast when it has become useless or harmful, such as a dead target, a raise already done or a penalty for acting. (beschrieben)

[CancelCastUpdater.Heal.cs](../../RotationSolver/Updaters/CancelCastUpdater.Heal.cs) · [CancelCastUpdater.Universal.cs](../../RotationSolver/Updaters/CancelCastUpdater.Universal.cs) · [CancelCastUpdater.cs](../../RotationSolver/Updaters/CancelCastUpdater.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AnyoneNeedsHeal(IBattleChara) | Whether somebody the heal reaches now needs it: one who stepped hurt into an area heal's reach during the cast counts. | beschrieben |
| AreaHealReaches(IBattleChara, IBattleChara?) | The edge of his hitbox counts as reached: where the game draws the line closer, the heal only runs to its end. | beschrieben |
| EmergencyHealOverCast(IPlayerCharacter) | The heal ability the running attack spell is broken off for, or null (concept 07, "Ein Angriffszauber weicht der Notfallheilung", A1649). | 1× bestätigt |
| HealMadeNeedlessByOthers(IPlayerCharacter, IBattleChara?) | "Stop GCD heals once the target is above the threshold": whoever the heal being cast reaches needed it when the cast began, healing by others has landed on him since, his health is above what it was then, and nobody in its reach needs it … | beschrieben |
| NeedsHeal(IBattleChara, float) | Whether he calls for the heal being cast: under the healing threshold of its kind, or for a downtime heal under that heal's own line - its line may lie above the threshold, and by the threshold alone every such cast would be needless from … | beschrieben |
| NoteHealNeed(IBattleChara) | Records the member with his HP and what others have healed him by so far, when he needs the heal whose cast just began. | beschrieben |
| NoteHealNeeds(IBattleChara) | Records everybody the heal reaches who needs it as its cast begins. | beschrieben |
| OthersMadeItNeedless(IBattleChara, uint, uint) | Whether he would still need the heal without what others brought him since the cast began - at most his whole rise, as a heal beyond the maximum raises nothing (concept 07, "Einen Heilzauber abbrechen, den andere überflüssig gemacht … | beschrieben |
| PartyMember(ulong) | Returns the living or dead party member with the given object id, or null when the party has none. | beschrieben |
| RaiseLandsFirstElsewhere(IPlayerCharacter, IBattleChara?) | Whether the player is casting a raise on a body another player's raise lands on first. | 1× bestätigt |
| SettleEmergencyCancel() | Forgets the cancel once its ability has gone out, asked each frame: the record of own actions holds only the latest. | 1× bestätigt |
| ShouldStopHealing(IPlayerCharacter, IBattleChara?) | = HealMadeNeedlessByOthers(player, castTarget) | abgeleitet |
| TraceCancel(IBattleChara, string) | One line per cast RSR cancels, with the reason, so an upload tells RSR's cancels from BossMod's and the game's (A629). | 1× bestätigt |
| UpdateCancelCast() | Cancels the running cast, with RSR on, if the target died, is already raised or guards in PvP, another's raise lands first, acting does harm before it ends, BossModReborn asks for it, an emergency heal needs the slot or the heal is no … | beschrieben |

## MacroUpdater

Runs the macros queued in DataCenter.Macros one after the other. (beschrieben)

[MacroUpdater.cs](../../RotationSolver/Updaters/MacroUpdater.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Clear() | Forgets the current macro and empties the queue; a macro the game already runs is not stopped, and its original target is not restored. | beschrieben |
| UpdateMacro() | Takes the next queued macro when none is held, starts it as soon as the game runs no other macro, and drops it once it has finished; called every frame. | beschrieben |

## MajorUpdater

The plugin's per-frame handler: loads the rotations, runs the updaters in their fixed order (targets, state, next action, press, watches, display) and cleans up when the player is not available. One updater's exception does not stop the others. (beschrieben)

[MajorUpdater.cs](../../RotationSolver/Updaters/MajorUpdater.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| ActivatedCoreUpdate(bool, bool) | Builds the target lists when RSR is on, or when auto-on or another reader needs them. | beschrieben |
| ActivatedHighlightUpdate(bool) | Marks the next action on the hotbars in teaching mode and tints the disabled actions if that setting is on. With RSR off it removes both. | beschrieben |
| CleanupUpdate() | Removes system warnings older than ten minutes and visual effects past their duration (5 s for those without one) from the queue. A tankbuster marker whose hit is still due stays longer. | beschrieben |
| CommonUpdate() | Runs what every valid cycle needs whether RSR is on or off: the fall damage setting, the macros, the display windows and the hotbar key binds. | beschrieben |
| Dispose() | Detaches the frame handler on unload, unlocks movement, releases Wrath and disposes duty rotation, macros, server bar entry, BossMod plan and auto-attack handling. | beschrieben |
| Enable() | Svc.Framework.Update += OnUpdate; | abgeleitet |
| InvalidUpdate() | Runs instead of the normal cycle while the player is loading: drops the next action, unlocks movement, releases Wrath and the BossMod data if they were in use, marks an area change and lets the state switch itself off. | beschrieben |
| IsValid | True while the player is loaded and neither changes area nor logs out. | beschrieben |
| LogOnce(string, Exception) | Logs an exception as an error the first time this context, type and message occur; in debug mode it also shows a system warning. Forgets all known ones when 256 are stored. | beschrieben |
| MiscAndTargetFreelyUpdate() | Updates the server bar entry and the cast cancelling. Then, with the setting to target freely, RSR on and in PvE combat with neither target nor next action, it targets the nearest enemy of the hostile list, delayed if so configured. | beschrieben |
| OnUpdate(IFramework) | Runs one whole update cycle on each framework tick, unless MinUpdatingTime has not passed yet. While the player is loading or changing area only the reset part and the rotation's services run. | beschrieben |
| ResetBmrDataIfLive() | Clears the values taken from BossMod and its plan once after they were last filled; does nothing when none are held. | beschrieben |
| RotationServices() | A576: the rotation's services, every frame the player is loaded - RSR on or off, between areas too, where the Crucible's screens may open. Each service guards what it needs itself. | 1× bestätigt |
| Run(string, Action) | Runs an updater and catches any exception, which is logged once under the given context. | beschrieben |
| ShouldRunThisCycle(IFramework, out bool) | Decides whether this frame gets an update cycle: false until MinUpdatingTime (seconds) has passed since the last one, or after an exception. | beschrieben |
| StateUpdate() | Updates RSR's on/off state by its automatic rules and, in teaching mode, the highlight settings. | beschrieben |

## MiscUpdater

Keeps the entry in the server info bar and finds or pulses the hotbar slots of an action for the simulated key press. (beschrieben)

[MiscUpdater.cs](../../RotationSolver/Updaters/MiscUpdater.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Dispose() | Removes the server bar entry and forgets its text and click handler, so that a later update creates it anew. | **verlässlich** |
| FindActionBarSlots(uint, List\<ActionBarSlotRef\>) | Fills the list, cleared first, with every hotbar slot that shows the action with this adjusted id, over all hotbar windows that exist. The list stays empty when the game's hotbar data cannot be read. | beschrieben |
| GetJobIcon(Job) | Returns the text icon of a job, class or crafter; an exclamation mark for an unknown one. | beschrieben |
| HideEntry() | Hides the server bar entry if it exists and is shown; it is not removed. | beschrieben |
| IsActionSlotRight(ActionBarSlot, RaptureHotbarModule.HotbarSlot?, uint) | True when the slot holds the action: its id, adjusted by the game, equals actionID. A PvP combo slot is compared by the action it currently shows; slots with items, macros and the like never match. | beschrieben |
| PulseActionBarSlots(List\<ActionBarSlotRef\>) | Plays the press animation and its sound on each listed slot whose icon is visible. Slots of a missing window or past its end are skipped. | beschrieben |
| UpdateEntry() | Shows job icon, state and running special command in the server info bar and sets the click action chosen in DTRType. Hides the entry when ShowInfoOnDtr is off or there is no text; text and handler are written only on a change. | beschrieben |
| UpdateMisc() | Updates the server bar entry and then checks whether the running cast should be cancelled. | beschrieben |

## MiscUpdater.ActionBarSlotRef

One slot on a hotbar window, by the window's index in HotbarAddonHelper and the slot's position in it. Kept between searching for the slots and pulsing them. (beschrieben)

[MiscUpdater.cs](../../RotationSolver/Updaters/MiscUpdater.cs)

## MovingUpdater

Decides each cycle, while RSR presses, whether the game may move the player: locked during a spell or ticked channel and just before RSR starts one, unless MovementLock yields. Also feeds MoveForecast. (beschrieben)

[MovingUpdater.cs](../../RotationSolver/Updaters/MovingUpdater.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Settle(bool, string, string) | The lock holds unless it yields; the trace notes a release only while the option is on and not unlocked by hand. | 1× bestätigt |
| UpdateCanMove(bool) | Sets the game's movement lock for "Lock movement while casting": during a spell, during a ticked channel and before RSR presses either - each time unless MovementLock says it yields (concept 03, "Bewegungssperre beim Wirken und die KI von … | 1× bestätigt |

## NoFallDamageUpdater

"No fall damage": the game's fall damage function returns zero while the setting is on. (1× bestätigt)

[NoFallDamageUpdater.cs](../../RotationSolver/Updaters/NoFallDamageUpdater.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Disable() | Switches the fall damage hook off and disposes it when the plugin unloads; a failure is logged. | beschrieben |
| Enable() | Creates the hook on the game's fall damage function without switching it on; Update does that. If the signature is not found, it logs an error and no hook exists. | beschrieben |
| FallDamageDetour(nint, uint) | = 0 | abgeleitet |
| Update() | Follows the setting, once per framework cycle. | 1× bestätigt |

## NoFallDamageUpdater.FallDamageDelegate

Signature of the game's hooked fall damage function: takes the address of the falling actor and a flag word, returns the damage. (beschrieben)

[NoFallDamageUpdater.cs](../../RotationSolver/Updaters/NoFallDamageUpdater.cs)

## RotationUpdater

Finds the rotation classes of this library, creates them per job on demand, picks the job and duty rotation that run, and holds their actions. Also groups the actions for the settings window. (beschrieben)

[RotationUpdater.Universal.cs](../../RotationSolver/Updaters/RotationUpdater.Universal.cs) · [RotationUpdater.cs](../../RotationSolver/Updaters/RotationUpdater.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AllGroupedActions | The actions of the current job and duty rotation, grouped for the settings window. Rebuilt when rotation, PvP state or job changes, otherwise once a second. | beschrieben |
| ApplyStoredOptions() | Reads the stored options into the rotations that run now. A rotation keeps them in its own properties and takes them over when it is chosen, so settings replaced as a whole acted on it only after a change of job (A1562). | 1× bestätigt |
| ChangeRotation(ICustomRotation) | Makes this the current rotation: loads its stored options, tells it about the territory, takes over its actions and compiles it in the background. Does not save the choice. | beschrieben |
| CompiledAhead(Job, out bool) | Whether the game's thread may build the rotations of job now (concept 24, "Der erste Aufbau der Rotationen eines Jobs", A1071): once their group is compiled on a background thread, or in a fight after waiting one GCD - longer, and the … | 1× bestätigt |
| Fallback(List\<ICustomRotation\>) | The rotation that runs when none of rotations is the chosen one: the first that is no extra rotation, else the first. | 1× bestätigt |
| FormerlyNamed\`1(IEnumerable\<KeyValuePair\<string, TSettings\>\>, Type, bool, string) | The value of the setting name stored under a name type had before, or null: the same class in another namespace, a listed former name, and with unchosen the empty choice (concept 03, "Jede Rotation ihre eigenen Werte", A1296). | 1× bestätigt |
| GetChosenType(Type\[\], string) | Returns the first type that goes by the stored name, else the first of the list; null only for an empty list. | beschrieben |
| GetRotation(Type, bool) | Creates a rotation from its type; null when the constructor fails, which is shown and logged only with reportFailure. | beschrieben |
| GetRotations(Job, CombatType) | Returns the rotations of a job for PvE or PvP, creating them on the calling thread if that has not happened yet. Empty without a player or when there are none. | beschrieben |
| GroupActions(IEnumerable\<IAction\>) | Groups actions by kind (GCD or oGCD with friend or foe, role, limit break, duty, system, item) and sorts the groups by name. | beschrieben |
| InitReferenceDict(Job) | Creates the enabled, allowed rotations of every job in the group this job belongs to and stores them by PvE and PvP; failures go on the retry list. A job without a group gets an empty entry. | beschrieben |
| LoadBuiltInRotations() | Finds the duty and job rotation classes in this library and registers them. Creates none of them, and drops the job rotations created before. | beschrieben |
| LoadCustomRotationGroup(List\<Assembly\>) | Collects the rotation classes with an empty constructor and groups them by the first job of their Jobs attribute, by name and extra rotations last. Also clears the rotations created so far and the list of failed ones. | beschrieben |
| LoadDutyRotationGroup(List\<Assembly\>) | Returns the duty rotation classes with an empty constructor, grouped by the territory ids of their DutyTerritory attribute. One without that attribute is left out. | beschrieben |
| MatchesRotationName(Type, string?) | True when a stored name means this rotation: its full name, its class name alone, or the same class name in another namespace. A name on the renamed list matches only the type listed there; an empty name never matches. | beschrieben |
| OwnsUnchosenValues(ICustomRotation, CombatType) | Whether the values a player who never chose a rotation stored under the empty choice belong to rotation: the first registered for the player's job and the combat type that is no extra rotation. | **verlässlich** |
| RefreshActions() | Reads the action lists of the current job and duty rotation again, at most once a second unless a new duty rotation has reset the timer. | beschrieben |
| RetryFailedRotations() | Tries every five seconds to create the rotations whose constructor failed before and puts each back in its place in the list. True when at least one now works. | beschrieben |
| TryGetTypes(Assembly) | Returns the types of an assembly, or an empty array with a warning in the log if any of them cannot be loaded. | beschrieben |
| UnchosenOwner(Job, CombatType) | Returns the first registered rotation type of the job for this combat type that is neither disabled, nor of a type not allowed for the job, nor an extra rotation; null if there is none. Creates no rotation. | beschrieben |
| UpdateCustomRotation() | Picks the job rotation on a change of job or of PvE/PvP, or after a failed one was recovered: the stored choice, else the first that is no extra rotation. | beschrieben |
| UpdateDutyRotation() | Creates the duty rotation of the current territory: the one stored in DutyRotationChoice, else the first registered. | beschrieben |
| UpdateRotation() | Runs once per cycle: picks the job rotation, then the duty rotation, then refreshes their action lists. | beschrieben |
| UpdateRotationFrame() | Lets the current job rotation work out its frame; nothing without a player or rotation. | beschrieben |

## RotationUpdater.CustomRotationGroup

All rotation classes of one job, extra ones last, with the jobs and classes that use them (such as PLD and GLA). (beschrieben)

[RotationUpdater.cs](../../RotationSolver/Updaters/RotationUpdater.cs)

## RotationUpdater.FailedRotation

A rotation whose constructor failed, kept so that it can be tried again. GroupOrder is the order it has to be put back into. (beschrieben)

[RotationUpdater.cs](../../RotationSolver/Updaters/RotationUpdater.cs)

## RotationUpdater.RotationBuild

One build of a job's rotations on the game's thread, for the line that names what it cost there and how much of it was compiling (concept 24, "Der erste Aufbau der Rotationen eines Jobs", A1071). (1× bestätigt)

[RotationUpdater.Universal.cs](../../RotationSolver/Updaters/RotationUpdater.Universal.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Report(int) | Writes one line to DefenseTrace.log: how many rotations the build created, how many fit the combat type, its time in ms, the share spent compiling and whether they were compiled ahead. | beschrieben |

## RotationUpdater.SimpleGrouping`2

A key with its elements as an IGrouping; carries the action groups GroupActions returns. (beschrieben)

[RotationUpdater.cs](../../RotationSolver/Updaters/RotationUpdater.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| GetEnumerator() | = \_elements.GetEnumerator() | abgeleitet |
| System.Collections.IEnumerable.GetEnumerator() | = \_elements.GetEnumerator() | abgeleitet |

## StateUpdater

Works out each cycle what RSR should do next beside damage - heal, defend, raise, cleanse, interrupt, provoke, sprint - and writes it as flags to DataCenter.AutoStatus and CommandStatus. (beschrieben)

[StateUpdater.AreaDamage.cs](../../RotationSolver/Updaters/StateUpdater.AreaDamage.cs) · [StateUpdater.HealTarget.cs](../../RotationSolver/Updaters/StateUpdater.HealTarget.cs) · [StateUpdater.Universal.cs](../../RotationSolver/Updaters/StateUpdater.Universal.cs) · [StateUpdater.cs](../../RotationSolver/Updaters/StateUpdater.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AnnouncedAreaCastIsUpForHealing() | Returns whether an area cast that reaches the party is announced, with its measured share recorded on the way; false with the heal-ahead option off. | beschrieben |
| AntiKnockbackReason() | The way that calls for the anti-knockback actions now, in words; null for none. | beschrieben |
| AnyBelowNotCarried(float, bool) | Whether some member below the area threshold is not left to his heal over time: the area heal is for him. | 1× bestätigt |
| AnyOtherPartyTankWithStance() | True when a living party tank other than the player has his tank stance on. | beschrieben |
| AnyPartyTankSprinting() | True when any tank of the party, the player included, has Sprint. | beschrieben |
| AreaAbilityThreshold() | The threshold under which the party calls for an area heal ability now: the area ability threshold, lowered toward its value under heals over time by how far the party carries them, as the area ability flag reads it - for the readers that … | 1× bestätigt |
| AreaHotRatio(int) | How far the party carries heals over time, for the area thresholds: none below upstream's gate of area healing, more than two members - the same as ShouldHealArea's own partyCount \<= 2 (A442). | 1× bestätigt |
| Below(IBattleChara?, float, bool) | = member != null && !member.IsDead && member.MaxHp \> 0 && member.GetForecastHealthRatio(instant) \< threshold | abgeleitet |
| CanUseHealAction | True while automatic healing is allowed: AutoHeal is on and the player is a healer or may heal as another role. | beschrieben |
| CountPartyTanks() | Counts the tanks of the party, dead ones and the player included. | beschrieben |
| EnemyAttacksPlayer() | An enemy holding the player as its target: it attacks him, or is on its way to. | 1× bestätigt |
| GetHealingOfTimeRatio(IBattleChara) | Returns how far the character is covered by a heal over time: 0 without one, 1 from fifteen seconds left, in proportion between. | beschrieben |
| HealersTankHelpIsDue() | Whether a healer's single-target defence has a hit to cover (concept 09, "Wann die Einzelabwehr der Heiler öffnet"): a known tankbuster aimed at a member who needs help, however many enemies attack him; or an unlisted cast at whom the … | 1× bestätigt |
| Lerp(float, float, float) | = a + ((b - a) \* ratio) | abgeleitet |
| NeedsAreaHealSpell(IBattleChara, float) | Returns whether the member's health calls for an area heal spell: below the area spell threshold or the single one, as either calls for it once the party's average or three members are; one whom an area heal brings nothing does not. | beschrieben |
| NeedsSingleHealSpell(IBattleChara, float) | Returns whether the member's health calls for a single-target heal spell, by the thresholds of the single heal spell flag, but also where the flag leaves him to his heal over time. | beschrieben |
| NonHealerHealLogic() | False when a non-healer should leave the healing to others: OnlyHealAsNonHealIfNoHealers is on and a healer of the party lives. True in every other case. | beschrieben |
| PartyHealingOfTimeRatio() | How far the party is under heals over time, for the area thresholds: the mean over the living members of each one's own ratio. | 1× bestätigt |
| ShouldAddAntiKnockback() | True when a listed knockback, BossMod's timeline or the Windurst winds call for an anti-knockback action. Writes one trace line each time this starts. | beschrieben |
| ShouldAddDefenseArea() | True in combat, with area defence on, when an enemy's area cast calls for mitigation, measured aimed hits worth it land on two or more non-tanks at once, a large interruptible cast does, or BossMod predicts a raidwide the press still … | beschrieben |
| ShouldAddDefenseSingle() | True in combat, with single-target defence on, when a tankbuster or aimed hit calls for protection as the player's role sees it, a tank holds a pull, or he is attacked with no healer alive. | beschrieben |
| ShouldAddDispel() | True while DataCenter.DispelTarget names someone to cleanse. | beschrieben |
| ShouldAddInterrupt() | = DataCenter.InCombat && DataCenter.InterruptTarget != null && Service.Config.InterruptibleMoreCheck | abgeleitet |
| ShouldAddNoCasting() | = DataCenter.IsHostileCastingStop | abgeleitet |
| ShouldAddPositional() | True when a melee's next GCD needs a side or the rear, its target has one and the player stands wrong, so True North is worth it; false for a dying target. | beschrieben |
| ShouldAddProvoke() | True when an enemy to provoke is chosen, in combat or with ProvokeAnything set, for a tank or a player holding the Variant Ultimatum. | beschrieben |
| ShouldAddRaise() | = DataCenter.DeathTarget != null | abgeleitet |
| ShouldAddSpeed() | True when a speed action such as Sprint is wanted while moving: in PvP without a target, out of combat as set for in and outside duties, or for a non-tank while a tank of the party sprints. | beschrieben |
| ShouldAddTankStance() | = Service.Config.AutoTankStance && DataCenter.Role == JobRole.Tank && !CustomRotation.HasTankStance && !AnyOtherPartyTankWithStance() | abgeleitet |
| ShouldHealArea(int, float, float, float, bool) | True when the forecast mean health lies below the area threshold, the spread below HealthDifference, and someone below it is not safely carried by his heal over time. Above four members only the four lowest count; never with two or fewer. | beschrieben |
| ShouldHealSelf(float, float, bool) | True when the player himself needs a single-target heal by the same threshold rules as a member. False when dead, mounted in PvP, or left to his heal over time while out of danger. | beschrieben |
| ShouldHealSingle(float, float, bool, bool) | Counts the party members below their single-target heal threshold. The thresholds are health shares without and with a heal over time; with restorable, a member an area heal brings nothing is left out. | beschrieben |
| ShouldHealSingle(IBattleChara, float, float, bool, bool, bool, float) | Returns whether the member's forecast health is below the single heal threshold, lowered by his heals over time and by protective statuses. | beschrieben |
| StatusFromAutomatic() | Asks each automatic rule in turn and returns all flags that apply together; None when nothing is called for. | **verlässlich** |
| StatusFromCmdOrCondition() | Translates the running special command into its flags and adds Burst whenever AutoBurst is on. A command without flags here, such as LimitBreak, yields nothing more. | beschrieben |
| StatusFromHealing() | Returns which heals are called for now, area or single and ability or spell each on its own, from forecast health, Doom, heals over time and an announced area hit. | beschrieben |
| StatusFromHealToDefeat() | Figures only healing defeats (concept 07, A516): a reason to heal of their own, apart from the party's health and from the settings that let a non-healer heal the party - a healer whenever one stands, anyone else when the option and the … | 1× bestätigt |
| TankbusterTargetsAllImpervious() | Whether every member a tankbuster is now being cast at stands under Hallowed Ground or Superbolide past the hit. | 1× bestätigt |
| UpdateState() | Sets the flags from the player's command and from the automatic rules. Once a fight has ended, or five seconds after the last action if attacked targets are still on record out of combat, it clears the combat records. | beschrieben |

## TargetUpdater

Builds each cycle the lists everything else reads - party, alliance, hostiles and the enemies held back - and picks whom to raise, cleanse, interrupt and provoke. Also samples health once a second. (beschrieben)

[TargetUpdater.AreaDamage.cs](../../RotationSolver/Updaters/TargetUpdater.AreaDamage.cs) · [TargetUpdater.HealTarget.cs](../../RotationSolver/Updaters/TargetUpdater.HealTarget.cs) · [TargetUpdater.Universal.cs](../../RotationSolver/Updaters/TargetUpdater.Universal.cs) · [TargetUpdater.cs](../../RotationSolver/Updaters/TargetUpdater.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AddDispelTargets(List\<IBattleChara\>?, List\<IBattleChara\>, float) | Adds to the list every member with a cleansable status that lasts beyond the given seconds and that is left over after the cleanses other players already have on their way to him. | beschrieben |
| CleansableFrom() | The seconds a status has to last so that the player's cleanse still takes it: past the next GCD and the second its effect needs, and for a job without a cleanse of its own as long as Recuperation runs. | beschrieben |
| CollectHostileTargets(List\<IBattleChara\>, Func\<IBattleChara, bool\>) | Every hostile target that satisfies the predicate, in the order of the hostile list. | 1× bestätigt |
| CollectTargets(List\<IBattleChara\>?, List\<IBattleChara\>, Func\<IBattleChara, bool\>) | Adds every enemy of the first list that satisfies the predicate to the second list, without clearing it; an enemy whose check throws is logged and skipped, and a missing first list adds nothing. | beschrieben |
| DangerousStatusEndsWithin(IBattleChara, float) | Returns whether a status on the member that can be cleansed and kills, or turns into something worse, when it runs out does so within the given seconds. A status that just ends does not count. | beschrieben |
| DropCaredFor(List\<IBattleChara\>) | A corpse another player is already raising goes last: while one nobody cares for lies there, the own raise is that one's, and both stand up (concept 11, "Zeitlicher Ablauf: Wirken, Landen, Annehmen", A1630). | 1× bestätigt |
| FillReady(List\<IBattleChara\>, List\<IBattleChara\>, bool, Func\<IBattleChara, bool\>) | The qualifying enemies that may be acted on now: all of them once the delay has run, otherwise those that cannot wait. | 1× bestätigt |
| ForgetProvokeTurns() | Keeps the turn of each enemy that still qualifies for a provoke and drops the others, so an enemy that qualifies again later starts a new turn. | 1× bestätigt |
| GetAllTargets() | Returns the targetable characters of the object table without the player's own pet and, if set, without target dummies. The list is one shared instance, refilled on each call. | beschrieben |
| GetDeathTarget() | Returns the dead character to raise: those RaiseType allows, after the raise delay. | **verlässlich** |
| GetDispelTarget() | Returns the party member to cleanse, after the Esuna delay, which a dangerous status about to run out skips. | beschrieben |
| GetPriorityDeathTarget(List\<IBattleChara\>, RaiseType) | Picks from the dead: a tank first if no tank of the own party stands, else healer, tank, Summoner or Red Mage if set, then the rest, each group in the order of the party list shown; H2 turns that order except for the healers. | beschrieben |
| HealerDispelTarget(List\<IBattleChara\>, bool) | A healer's cleanse (concept 07, "Reinigung oder Heilung", A565): one that saves a life - a status that kills when it runs out - goes before every heal, except that it yields to a member of the critical class while every such cleanse still … | 1× bestätigt |
| NamedInterruptsFirst(List\<IBattleChara\>) | Of several casts an interrupt could take, the one BossModReborn's module names goes first; the others keep their order. | beschrieben |
| NoTankHoldsForTheParty(List\<IBattleChara\>, out IBattleChara?) | Concept 11, "Vorgabe des Auftraggebers (25.09.2026)" (A1278): a tank of the own party lies and none stands to hold the enemy, so he is raised ahead of a healer. | 1× bestätigt |
| PartyListPlace(IBattleChara) | The place of a member in the party list as the player sees it, 0 at the top; null for whoever is not in it. The client keeps the player himself first in its own array, so the place is the entry's index, not its position there. | beschrieben |
| ProvokeCannotWait(IBattleChara) | Whether the provoke on enemy must go now, whatever its delay says: the enemy attacks a tank (the provoke takes it from a co-tank, where waiting risks him) or nobody, or it can strike the member it turned to from where it stands, casts at … | beschrieben |
| RefreshTargets() | Rebuilds all target lists and the watches that depend on them in a fixed order and chooses the raise, cleanse, provoke and interrupt targets, the last two with their delays; of several interrupts the one BossModReborn names goes first. | beschrieben |
| SortByPartyList(List\<IBattleChara\>, bool) | Puts the corpses into the order of the party list the player sees, from its top or its bottom. | beschrieben |
| TraceDutyOnlyRaise() | Concept 11, "Tote, die nur die Wiederbelebung des Inhalts aufhebt" (A616): one line per change in DefenseTrace.log - the corpse RSR picked is one only the duty's own raises bring back, and the mana kept for the job's raise is free here. | 1× bestätigt |
| TraceSpiked(IBattleChara) | Writes one trace line when an enemy is left out of the targets for its spikes, once per enemy until no spiked enemy is left in reach. | beschrieben |
| UpdateAbsorbedDamage() | Updates, once the damage on its way was read, what barriers took of the hits applied since the last frame. | beschrieben |
| UpdateAreaCasters() | The enemies whose casts the cast recognition reads: the hostile list, and every untargetable enemy casting an action on the area list (A277), on the tankbuster or knockback list, or a tankbuster the table has measured (A303 … | 1× bestätigt |
| UpdateCastsByOthers() | Whom other players are casting a raise on right now (A293). | 1× bestätigt |
| UpdatedThisFrame | = \_lastTargetFrame == Svc.Framework.LastUpdateUTC | abgeleitet |
| UpdateLists() | Sorts all characters into party, alliance, hostiles and players outside the duty. | beschrieben |
| UpdateOccultWeaknesses() | Records in Occult Crescent the elemental weaknesses an enemy shows by status, unless the enemy is already in the built-in table. | beschrieben |
| UpdateTargets() | Builds the target lists and dependent choices anew every cycle while RSR is on, then books the damage absorbed by barriers. | beschrieben |
| UpdateTargetsForAutoOn() | Builds the lists while RSR is off but auto-on or a reader needs them: every cycle in combat, otherwise every 200 ms. In the cycles between, only reported and absorbed damage are updated. | beschrieben |
| UpdateTimeToKill() | Once a second, records the health of hostiles and party for the time-to-kill estimates and scores the earlier forecasts against it. The party is recorded only in combat or while an enemy is listed. | beschrieben |

## UpdateCost

What one RSR update cycle costs, measured from the start of the framework handler to its end on the same frame, and written to DefenseTrace.log once a fight ends. It answers in play whether what walks the party or the hostiles on every read costs enough to be felt (A286, H2). Only fights are counted, because that is where the hot paths run. The share is of the frame time of the frames RSR ran on, so a throttle ( MinUpdatingTime) does not dilute it. (1× bestätigt)

[UpdateCost.cs](../../RotationSolver/Updaters/UpdateCost.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Begin() | Called when a cycle that runs begins. | 1× bestätigt |
| CloseStep(long) | Adds the time since the running step began, in ms, to that step's sum for the cycle; nothing when no step runs. | beschrieben |
| End(IFramework) | Called when the same cycle ends. | 1× bestätigt |
| NoteGateClosed(bool) | Before the rotation step: whether the gate that presses would refuse this cycle anyway (a cast running past the lead, or the animation lock), read the way ActionUpdater.CanDoAction reads it. | 1× bestätigt |
| Step(string) | A step of the cycle begins; the time since the previous one began is booked to that one. Called by the handlers and between the larger updaters inside them. | 1× bestätigt |
| Steps\`1(Dictionary\<string, T\>, Func\<T, double\>, int, Func\<T, double\>?) | The steps, the most expensive first: the value divided by the count, and the second value beside it when given. | 1× bestätigt |

## WarmUp

Compiles methods ahead of their first call, on a background thread (A739, concept 24, "Der erste Pull"). .NET compiles a method on its first call. The first fight of a session calls hundreds of rules for the first time on the game's thread, and the frame waits: the stalls of 21 to 64 ms in the traces fell into the first fight or onto a new path, never with a garbage collection. Here the core - everything but the windows and the rotations - is compiled once the plugin has loaded, and a rotation with its base classes when it is chosen; the game's thread then finds them compiled. The cost line after each fight names the compile time that was left on the game's thread. (1× bestätigt)

[WarmUp.cs](../../RotationSolver/Updaters/WarmUp.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Core() | The core: every type of this library outside the windows and the rotations. | 1× bestätigt |
| Dispose() | Stops the threads still compiling; called when the plugin unloads. | 1× bestätigt |
| Group(string, Type\[\], out long) | The rotations of a job before the game's thread builds them: every rotation of the group with the classes it derives from (concept 24, "Der erste Aufbau der Rotationen eines Jobs", A1071). | 1× bestätigt |
| Prepare(MethodBase, ref int, ref int) | Compiles one method ahead of its first call and counts it as compiled or refused. Abstract, open generic and native methods are skipped uncounted. | beschrieben |
| Rotation(Type) | A rotation when it is chosen: its class and the classes it derives from, with their nested types. | 1× bestätigt |
| Run(string, Func\<List\<Type\>\>, CancellationToken, Action?) | Compiles the methods of the selected types and their nested types, each type only once per session, until done or cancelled, and writes the count and time to the trace. Calls done in every case. | beschrieben |
| Start(string, Func\<List\<Type\>\>, Action?) | Starts a background thread of low priority that compiles the types the selector returns; done runs when it ends, also after a failure or cancellation. | beschrieben |
| TypesOf(Assembly) | Returns the types of an assembly; when some cannot be loaded, those that can. | beschrieben |
