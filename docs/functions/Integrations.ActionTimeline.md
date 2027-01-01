# Integrations.ActionTimeline

<!-- Written by function_docs.py; changes here are overwritten. -->

Aufzeichnung der eingesetzten Aktionen für das Zeitleistenfenster und ihr Export.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

## ActionTimelineManager

Manages action timeline data for timeline visualization (1× bestätigt)

[ActionTimelineManager.cs](../../RotationSolver/Integrations/ActionTimeline/ActionTimelineManager.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| ActionFromSelf(ActionEffectSet) | Records the player's own action effects on the timeline. A GCD effect that fits a pending cast finishes that item, anything else becomes a new finished item; effects of other sources are ignored and errors are only logged. | beschrieben |
| ActionTimelineManager() | ActionEffect.ActionEffectEvent += ActionFromSelf; | abgeleitet |
| AddItem(TimelineItem) | Writes an item into the ring buffer; once the buffer is full it replaces the oldest one. | beschrieben |
| Cancel(TimelineItem, DateTime) | Marks the item as cancelled, drops its GCD time and shortens its cast time to what had run by the given time. | beschrieben |
| CancelInterruptedCast(DateTime) | Cancels the newest pending cast that is no longer on the player's cast bar and not yet clearly past its end. Called when the game reports a cancelled action of the player; does nothing when none fits. | beschrieben |
| CollectItems(DateTime, List\<TimelineItem\>) | Appends to the list, newest first, every recorded item that ends after the given UTC time. Stops at the first item that starts too long before it to still reach into the span. | beschrieben |
| CreateExportSession(DateTime) | Builds the export of a fight from the recorded items since its start: player, job, territory, duty and times, then every action in order of start. Returns a session without actions when nothing was recorded. | beschrieben |
| Current | = \_instance | abgeleitet |
| Dispose() | Unhooks the action-effect event and empties the recorded items and the pending casts. | beschrieben |
| DisposeInstance() | Disposes the current timeline manager, if one exists, and forgets it, so the next access to Instance starts a new, empty one. | beschrieben |
| DropOverdueCasts(DateTime) | Cancels and removes pending casts, oldest first, whose expected end is so long past that no effect will come for them. | beschrieben |
| GCD | Total length of the running GCD recast in seconds as the game's recast group reports it; 0 when the game's action manager or the group is missing. | beschrieben |
| GetActionType(uint, Action?) | Sorts an action into GCD, oGCD or auto attack by its recast group and category. Sprint and an unknown action count as oGCD; everything that is neither an auto attack nor an ability off the GCD counts as GCD. | beschrieben |
| GetSuggestedFilename() | Builds the file name of an export from local time, job and duty name; the territory name, or "Timeline", stands in when there is no duty. Characters not allowed in file names in the duty part become underscores. | beschrieben |
| Instance | = \_instance ??= new ActionTimelineManager() | abgeleitet |
| IsOnCastBar(TimelineItem, DateTime) | True while the player's cast bar shows this item's action with a start time that matches the item's. | beschrieben |
| SaveFight(DateTime) | Exports the actions since the start of the fight as JSON into the ActionTimeline folder of the plugin's config directory, on a background thread. Does nothing when no action was recorded. | beschrieben |
| SecondsPastCastEnd(TimelineItem, DateTime) | = (now - cast.StartTime).TotalSeconds - cast.CastingTime | abgeleitet |
| TakeCastEndingAt(DateTime, uint) | Returns the pending cast this effect belongs to, matched by action id (adjusted ids included) and by its expected end, and removes it. Every older pending cast is cancelled; without a match all of them are, and it returns null. | beschrieben |
| TryGetAction(uint, out Action) | = Svc.Data.GetExcelSheet\<Action\>().TryGetRow(actionId, out action) | abgeleitet |
| Update() | Runs one frame of the timeline: notes a newly started cast, cancels casts whose effect never came, and follows the start and end of combat, which may save the fight to a file. | beschrieben |
| UpdateCasting(DateTime) | Follows the player's cast bar and adds a casting item, also to the pending casts, when a new GCD cast starts or the same one starts over. Pending casts still far from their end are cancelled then; items and non-GCD actions are ignored. | beschrieben |
| UpdateCombatState(DateTime) | Notes the UTC time combat begins and, when it ends, saves the fight to a file if ActionTimelineSaveToFile is on. | beschrieben |
| WriteJson(string, TimelineExportSession) | Writes the session as indented JSON, creating the folder if needed and replacing an existing file. Returns false and logs the error when that fails. | beschrieben |

## ExportedAction

Represents an action in the exported timeline (1× bestätigt)

[TimelineExport.cs](../../RotationSolver/Integrations/ActionTimeline/TimelineExport.cs)

## SessionInfo

Information about the recording session (1× bestätigt)

[TimelineExport.cs](../../RotationSolver/Integrations/ActionTimeline/TimelineExport.cs)

## TimelineExportSession

Represents an exported timeline session for JSON serialization (1× bestätigt)

[TimelineExport.cs](../../RotationSolver/Integrations/ActionTimeline/TimelineExport.cs)

## TimelineItem

Represents an item in the action timeline (1× bestätigt)

[ActionTimelineManager.cs](../../RotationSolver/Integrations/ActionTimeline/ActionTimelineManager.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| EndTime | = StartTime.AddSeconds(Math.Max(CastingTime + AnimationLockTime, GCDTime)) | abgeleitet |

## TimelineItemState

State of timeline item (1× bestätigt)

[ActionTimelineManager.cs](../../RotationSolver/Integrations/ActionTimeline/ActionTimelineManager.cs)

## TimelineItemType

Type of timeline item (1× bestätigt)

[ActionTimelineManager.cs](../../RotationSolver/Integrations/ActionTimeline/ActionTimelineManager.cs)
