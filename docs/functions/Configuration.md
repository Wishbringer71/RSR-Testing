# Configuration

<!-- Written by function_docs.py; changes here are overwritten. -->

Einstellungen, ihre Speicherung und Übernahme alter Namen, dazu die gelernten Tabellen auf der Platte.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

## ActionEventInfo

Represents information about a special action event. (1× bestätigt)

[ActionEventInfo.cs](../../RotationSolver/Configuration/ActionEventInfo.cs)

## ConditionBoolean

Holds a stored on/off setting with its default and its key. Read as a bool it is Value alone; Enable and Disable are stored but no longer change the result. (beschrieben)

[ConditionBoolean.cs](../../RotationSolver/Configuration/ConditionBoolean.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| operator bool(ConditionBoolean) | Implicitly converts a ConditionBoolean to a bool. | 1× bestätigt |
| ResetValue() | Resets the value of the condition to its default value. | **verlässlich** |
| ToString() | Returns a string that represents the current object. A string that represents the current object. | 1× bestätigt |

## Configs

Holds every plugin setting, each assigned to a node of the settings file by attribute; job settings come from fields the source generator turns into properties. The live instance is Service.Config, stored by ConfigStore. (beschrieben)

[Configs.Migration.cs](../../RotationSolver/Configuration/Configs.Migration.cs) · [Configs.RotationOptions.cs](../../RotationSolver/Configuration/Configs.RotationOptions.cs) · [Configs.SafetySave.cs](../../RotationSolver/Configuration/Configs.SafetySave.cs) · [Configs.cs](../../RotationSolver/Configuration/Configs.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Backup() | Writes the settings held in memory to RotationSolver\_Backup.json beside the settings file and tells the result in a toast; replaces an earlier backup. | beschrieben |
| FormerRotationConfiguration(Type, bool, string) | The value of the setting under a name type had before ( Updaters.RotationUpdater.FormerlyNamed). | 1× bestätigt |
| IM3Settings.UiDescriptionTooltips | = !UiInlineDescriptions | abgeleitet |
| IsSettingsFile(string?) | Whether a text holds settings, in the present format or the one before it. | 1× bestätigt |
| Migrate(Configs) | Brings settings read from the format before nodes to the current version, in place, and returns them. | beschrieben |
| NormalizeWindowAppearance() | Replaces the stored opacity and blur per window with the values RebornMaterial normalizes them to, after settings are loaded. | beschrieben |
| ResetAllWithCopy() | Resets every setting once their copy is written; without the copy nothing changes (A1299). | 1× bestätigt |
| Restore() | Replaces the settings with RotationSolver\_Backup.json, after saving the present ones as RotationSolver\_SafetySave.json, and hands the options to the running rotation. | beschrieben |
| Save() | Marks the settings as changed so that ConfigStore writes them later; does nothing on an instance other than the one the store holds. | beschrieben |
| StoredRotationConfiguration(string, string) | The stored value of the rotation setting name under the choice choiceKey for the job whose settings are read, or null; adds no entry. | 1× bestätigt |
| StoreRotationConfiguration(string, string, string) | Stores value for the rotation setting name under the choice choiceKey for that job. | 1× bestätigt |
| UpdateSpacingDefault() | Moves a UI spacing still at the former default to the present one, once per settings file; a flag in the settings records that it ran. | beschrieben |
| WriteSafetySave(ConfigStore) | Copies the current settings beside the settings file, before something replaces all of them. | 1× bestätigt |

## ConfigTypes

Contains various types used in the configuration. (1× bestätigt)

[ConfigTypes.cs](../../RotationSolver/Configuration/ConfigTypes.cs)

## ConfigTypes.AoEType

The type of AoE actions to use. (1× bestätigt)

[ConfigTypes.cs](../../RotationSolver/Configuration/ConfigTypes.cs)

## DotArea

The enemy damage over time learned in one area, by status id. (1× bestätigt)

[DotReading.cs](../../RotationSolver/Configuration/DotReading.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Copy() | A deep copy, for a save that writes off the game thread. | 1× bestätigt |
| Merge(DotArea, DotArea) | Every status of both, each by DotReading.Higher - the merge a save applies with the file. | 1× bestätigt |

## DotReading

What one enemy damage over time on a party member was seen to do in one area - learned in play over every session (concept 08, "Schaden über Zeit: HoT gegen DoT", A432). The strength is an amount of HP per tick, not a share of the member's maximum: a tank loses the same amount and a smaller share, so the share is taken per member when it is read. Both figures keep the highest seen within a game version, like the other learned tables: a tick a barrier swallowed in part, a tank's mitigation or a status cut short by its mechanic would pull a mean below what the damage over time can do, and the reading is the one that decides before the first tick has been measured - the party's safety first (A432). Per game version (concept 08, "Spielversion", A1043): each figure has two layers, each with its version - the running one and the version before's. The first tick, or end, measured in a new version moves that figure's running layer to the place before, where it holds any, and starts a new one; until it holds a reading, the one before counts. A patch that weakened the damage over time would otherwise keep laying a heal over time before its first tick on every application, for good - learned data must not stand unchallenged (concept 13, rule 5). A figure too low costs no more than the lead before the first tick: the measured tick decides from then on, and the heal thresholds hold throughout. The fields of before A1043 are the running layers, so an older RSR reads and writes them as before. (1× bestätigt)

[DotReading.cs](../../RotationSolver/Configuration/DotReading.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Add(Layer, Layer, float, string?) | A reading in another version than the running layer's moves it to the place before, where it holds any; an unreadable version moves nothing, and its reading joins the running layer. | 1× bestätigt |
| AddEnd(float, string?) | One more end, seen in game (null while the version cannot be read). | 1× bestätigt |
| AddTick(float, string?) | One more tick, measured in game (null while the version cannot be read). | 1× bestätigt |
| Copy() | A copy, for a save that writes off the game thread. | 1× bestätigt |
| EndRead() | The lifetime that counts, with its version: the running layer once it saw an end, else the one before. | 1× bestätigt |
| Higher(DotReading, DotReading) | The merge a save applies with the file, per figure: running is the layer of the newest version, before it the newest older layer that holds readings; layers of one version join at their higher values. | 1× bestätigt |
| Join(Layer, Layer) | Two layers of one version: the readings counted as the larger count, the higher value kept. | 1× bestätigt |
| Merge(Layer, Layer, Layer, Layer) | Joins the two layers of two readings: the newest game version becomes the running layer and the newest older version with readings the one before. Layers of one version keep the higher count and the higher value. | beschrieben |
| SetEnd(Layer, Layer) | Writes the running and the previous layer of the status lifetime into the stored properties. | beschrieben |
| SetTick(Layer, Layer) | Writes the running and the previous layer of the tick strength into the stored properties. | beschrieben |
| TickRead() | The strength that counts, with its version: the running layer once it measured a tick, else the one before. | 1× bestätigt |

## DotReading.Layer

One layer of a figure: the game version it is of (empty before A1043, the oldest), how many readings, the highest. (**verlässlich**)

[DotReading.cs](../../RotationSolver/Configuration/DotReading.cs)

## FileReplace

Concept 24, "Schreiben von Dateien: verweigert ist kein Fehler" (A1233): writes a file beside the old one and puts it in its place. On Windows a virus scanner or the indexer that holds either file has the replacement refused for a moment. File.Move(string, string, bool) throws then, and ExceptionTrace reports every exception of RSR as an error; MoveFileEx answers with an error code, so a refusal that the next attempt cures stays no error. The one way of every file RSR keeps: settings, lists and learned tables. (1× bestätigt)

[FileReplace.cs](../../RotationSolver/Configuration/FileReplace.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| CopyFile(string, string, bool) | Copies a file through the Windows API; returns false on refusal instead of throwing, or when the target exists and overwriting is ruled out. | beschrieben |
| MoveFileEx(string, string, uint) | Moves or renames a file through the Windows API; returns false on refusal instead of throwing, with the reason in the last system error. | beschrieben |
| ReadText(string) | The content of a file, or none where there is none. | 1× bestätigt |
| TraceRefused(string, int, string) | Writes the trace line of a refused write attempt: file name, attempt number and the reason. The line of the attempt that ended the refusal is written by TraceWritten. | beschrieben |
| TraceWritten(string, int) | = DefenseTrace.Line($"save: {Path.GetFileName(path)} written on attempt {attempt} of {Attempts}") | abgeleitet |
| TryWrite(string, string, out string) | Writes text to path in one attempt. Whether the file holds the text now; if not, it is as it was. | 1× bestätigt |
| Write(string, string, bool) | Writes a file, an attempt refused by another program made again after a pause: only on a pool thread, where the pause holds no frame. | 1× bestätigt |

## LearnedSource

Holds who used an enemy action last and in which area. Shown in the learned tables' tabs, and read by the tank swap rule, which finds a boss's measured tankbusters by it. (beschrieben)

[LearnedSource.cs](../../RotationSolver/Configuration/LearnedSource.cs)

## LockState

What a learned lock does in the running game version (concept 13, "Stufe 4"). (1× bestätigt)

[LearnedLocks.cs](../../RotationSolver/Configuration/LearnedLocks.cs)

## MacroInfo

Names an individual or shared game macro by its index, for the duty start and end settings and, as a base class, for the action events. (beschrieben)

[MacroInfo.cs](../../RotationSolver/Configuration/MacroInfo.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AddMacro(IGameObject?) | Queues the macro for the macro updater to run, with an optional target. Returns false when the index is outside 0 to 99, the game's macro module is not available or reading the macro fails. | beschrieben |
| MacroInfo() | Creates a reference to no macro: index -1, individual page. | beschrieben |

## OtherConfiguration.BuiltInList`2

Stores a list that ships with built-in entries: the file holds only the player's changes, so new built-in entries reach him on an update. Base of the set, map and order lists. (beschrieben)

[OtherConfiguration.cs](../../RotationSolver/Configuration/OtherConfiguration.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Apply(T, TChanges) | Returns a new list made of the built-in entries with the player's changes applied. | beschrieben |
| Copy(T) | Returns an independent copy of the list, so that edits do not reach the built-in one. | **verlässlich** |
| Diff(T, T) | Returns the player's changes: what turns the built-in list into the current one. | beschrieben |
| FilePath | = GetChangesPath(Name) | abgeleitet |
| Load() | Sets the list to its built-in entries with the player's stored changes applied, taking an old whole-list file over when there are none. A file that could not be read and was kept in place is not written this session. | beschrieben |
| Migrate(T, T) | = null | abgeleitet |
| MigrateLegacyFile() | Turns an old file holding the whole list into a file of changes, then deletes it, and returns the changes. Returns null when there is no readable old file or nothing is taken over; the old file stays if the new one was not written. | beschrieben |
| Reset() | = set(Copy(BuiltIn)) | abgeleitet |
| Serialize() | = JsonConvert.SerializeObject(Diff(BuiltIn, get()), Formatting.Indented, SerializerSettings) | abgeleitet |

## OtherConfiguration.CrucibleRankStore

The Crucible's stores by rank whose values revise over game versions (concept 13, "Stufe 7", A1050). (1× bestätigt)

[OtherConfiguration.Crucible.cs](../../RotationSolver/Configuration/OtherConfiguration.Crucible.cs)

## OtherConfiguration.LearnedFile`1

A table learned in play: nothing to download, merged with its file on every save ( SaveTracked{T}), and its load and save reported in words for the list window. prune removes what the table's own measurement would not store, and returns how many it removed; it runs in the same step as the load, because the loads run in parallel. With revision, the table the readers see is set from the revisions alone, and the old file goes on being written beside them (concept 13, "Stufe 1"). (1× bestätigt)

[OtherConfiguration.cs](../../RotationSolver/Configuration/OtherConfiguration.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| FilePath | = GetFilePath(Name) | abgeleitet |
| Load() | Reads a learned table from its file, or from its .bak copy when the file is there but unreadable, drops the entries its rule rejects and, where the table keeps revisions, sets it from those. | beschrieben |
| PrepareWrite() | Copies the learned table on the calling thread and returns the save for a pool thread. | beschrieben |
| Reset() | Learned in play, never reset: there is no built-in table to return to, and no button discards it. | 1× bestätigt |
| Serialize() | = JsonConvert.SerializeObject(copy(), Formatting.Indented, SerializerSettings) | abgeleitet |

## OtherConfiguration.ListFile

Stands for one stored list or table with its file: base of the kinds OtherConfiguration loads, resets and saves by name. (beschrieben)

[OtherConfiguration.cs](../../RotationSolver/Configuration/OtherConfiguration.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| FilePath | The full path of the file the store reads and writes. | beschrieben |
| Load() | Reads the store from its file into memory and marks it as loaded, unless the file is there but could not be read; only a loaded store is written later. | **verlässlich** |
| PrepareWrite() | Takes what is to be written on the caller's thread and returns the write for a pool thread. | 1× bestätigt |
| Reset() | Returns the store in memory to its built-in or empty state without writing the file; learned tables ignore it. | beschrieben |
| Serialize() | Returns the JSON to be written: the whole content, or for a list with built-in entries only the difference from them. | beschrieben |

## OtherConfiguration.LocalFile`1

Stores a list or table that has no built-in entries as one whole JSON file; resetting it leaves it empty. (beschrieben)

[OtherConfiguration.cs](../../RotationSolver/Configuration/OtherConfiguration.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| FilePath | = GetFilePath(Name) | abgeleitet |
| Load() | Reads the whole value from its file or, if that is unreadable, from a copy beside it; without either it starts empty. A file that is there but held by another program keeps the store from being saved this session. | beschrieben |
| Reset() | = set(new T()) | abgeleitet |
| Serialize() | = JsonConvert.SerializeObject(get(), Formatting.Indented, SerializerSettings) | abgeleitet |

## OtherConfiguration.MapChanges`1

Holds what a player added to and removed from a built-in map, as items per key. (beschrieben)

[OtherConfiguration.cs](../../RotationSolver/Configuration/OtherConfiguration.cs)

## OtherConfiguration.MapList`1

Stores a built-in map from an id, such as a territory, to several items, as the items the player added and removed per key. Used for the enemy name lists and the beneficial positions. (beschrieben)

[OtherConfiguration.cs](../../RotationSolver/Configuration/OtherConfiguration.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Apply(Dictionary\<uint, TItem\[\]\>, MapChanges\<TItem\>) | Returns the built-in map without the removed and with the added items per key. Blank and duplicate additions are left out; a key whose items are all removed stays with an empty array. | beschrieben |
| Copy(Dictionary\<uint, TItem\[\]\>) | Returns a copy of the map with arrays of its own; a null array becomes an empty one. | beschrieben |
| Diff(Dictionary\<uint, TItem\[\]\>, Dictionary\<uint, TItem\[\]\>) | Returns the items per key that only one of the two maps holds, as added or removed. Blank items are ignored, and keys without a difference are left out. | beschrieben |
| Except(TItem\[\], TItem\[\]?, bool) | Returns the items that are not in the other array, each once and in order; on request without null and empty strings. A null other array excludes nothing. | beschrieben |
| Migrate(Dictionary\<uint, TItem\[\]\>, Dictionary\<uint, TItem\[\]\>) | Returns only the items an old file has beyond the built-in map; what is missing from the old file does not count as removed. | beschrieben |

## OtherConfiguration.OrderList

Stores a job priority order. The file holds the whole order once the player changed it, and an empty list while it equals the built-in one. (beschrieben)

[OtherConfiguration.cs](../../RotationSolver/Configuration/OtherConfiguration.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Apply(List\<Job\>, List\<Job\>) | Returns the stored order cut to the jobs the built-in order knows, without duplicates, and puts the missing built-in jobs at the end. | beschrieben |
| Copy(List\<Job\>) | = \[.. value\] | abgeleitet |
| Diff(List\<Job\>, List\<Job\>) | Returns the whole current order, or an empty list when it equals the built-in one. | beschrieben |
| Migrate(List\<Job\>, List\<Job\>) | = Diff(builtIn, Apply(builtIn, legacy)) | abgeleitet |

## OtherConfiguration.RevisedStore`1

A learned table with revisions (concept 13, "Stufe 1: Speicher, Übernahme, Sicherung"): per entry a running layer - the readings of the game version and measuring method that run - and a taken-over one - the readings before, the old file's values, and those taken while the version could not be read. The table the readers see is set from it alone: per entry the higher of the two layers. Stage 2 lets a saving reader use only a confirmed entry; stage 3 moves a taken-over layer the running version refuted (rules 5 and 5b, the steady drop) to a refuted place that is kept and never read. Saved in "\<name\>.rev.json" beside the old file, which LearnedFile{TValue} goes on writing as before - an older RSR finds everything in it, and it is the second store when the new file and its backup fail. Every way in which this could lose a reading - a version change, the merge with the file, the old file taken over again, the backup, an unreadable version - is played through in learned\_store\_model.py, and against this code in revision\_harness/run.sh, refutations included. With revised, only the keys it accepts have layers; the others pass from the old file to the table as they are - the run counts beside the values in the Crucible's stores by rank (concept 13, "Stufe 7", A1050), written by their own code. fixedFigure is false for a figure that falls without a change of the game - the player walked out of the series -: the clear drop, rule 5b, which lowers after one reading, does not apply to it. (beschrieben)

[OtherConfiguration.Revision.cs](../../RotationSolver/Configuration/OtherConfiguration.Revision.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Add(RevisionLayer\<TValue\>, TValue, bool) | Adds one reading to the layer: raises its value and count and, for a clean reading with a figure to compare, its clean count and its lowest and highest clean figure. | beschrieben |
| Broken(Dictionary\<uint, RevisionEntry\<TValue\>\>, Dictionary\<uint, RevisionEntry\<TValue\>\>) | Returns what a save would lose against the file it replaces, in words, or null when nothing: an entry, all its readings, its set-aside value, its highest value (the refuted place counts) or part of its number of readings. | beschrieben |
| Combine(RevisionLayer\<TValue\>?, RevisionLayer\<TValue\>, bool) | Readings of another history: counted together. The label is the younger one's at a version change, and the layer's own when the old file's values join it. | 1× bestätigt |
| Confirmed(uint) | True when the entry has at least one clean reading in the running layer, taken in the running game version with the running method. Nothing is confirmed while the version cannot be read; it is read again here as long as it is missing. | beschrieben |
| FilePath | = GetFilePath(name + ".rev") | abgeleitet |
| KeepEvidence(RevisionEntry\<TValue\>, RevisionLayer\<TValue\>, RevisionLayer\<TValue\>) | What the next version is measured against (concept 13, rule 2): not the sum over all versions, which no weakened hit would ever reach. | beschrieben |
| Load(Dictionary\<uint, TValue\>) | Builds the layers from the new file - or its backup, when the file is there but cannot be read - and takes over what the old file adds to them. Returns the table for the readers. | 1× bestätigt |
| Measure(uint, TValue, bool) | One reading. Its validity, the layer it goes to and the table the readers see are settled here. | 1× bestätigt |
| Merge(Dictionary\<uint, RevisionEntry\<TValue\>\>, Dictionary\<uint, RevisionEntry\<TValue\>\>) | Merges the entries on disk into those of memory and returns the memory dictionary, changed in place. | beschrieben |
| MergeSame(RevisionLayer\<TValue\>, RevisionLayer\<TValue\>) | The same history seen from memory and from the file: the higher of each count, since a sum would count twice. | 1× bestätigt |
| Quarantine(RevisionEntry\<TValue\>, TValue) | Sets an invalid value aside in the entry as text, replacing the one set aside before, and counts it. | beschrieben |
| Raise(RevisionLayer\<TValue\>?, ref TValue, ref bool) | Raises value to the layer's where there is one, by the store's rule for the higher of two, and notes that a value was found. | beschrieben |
| RaiseToKnown(Dictionary\<uint, TValue\>) | Raises table - the old file's snapshot - to everything the entries know, the refuted place included: the old file stays the highest of all valid readings (concept 13, rule 7), so a lost revision file falls back to the old values, which … | 1× bestätigt |
| Readings(RevisionEntry\<TValue\>) | Returns the number of readings in an entry over its running, taken-over, refuted and set-aside parts. | beschrieben |
| Refute(uint, RevisionEntry\<TValue\>) | Checks whether the running version's clean readings, alone or together with the evidence earlier versions began, refute the taken-over layer by rule 5, rule 5b or the steady drop (concept 13). | beschrieben |
| RuleAgainst(RevisionLayer\<TValue\>, RevisionLayer\<TValue\>) | The rule by which these readings refute the taken-over layer, null when none does. | beschrieben |
| Same(TValue, TValue) | = Text(first) == Text(second) | abgeleitet |
| SameHistory(RevisionLayer\<TValue\>, RevisionLayer\<TValue\>) | = first.Game == second.Game && first.Method == second.Method | abgeleitet |
| Sanitize(Dictionary\<uint, RevisionEntry\<TValue\>\>) | A layer without a value or with one no reader may take - a file edited by hand - is set aside, on both sides of a merge alike, so the invariants compare like with like. | beschrieben |
| Save((Dictionary\<uint, RevisionEntry\<TValue\>\> Entries, string? Game)) | Merged with the file, checked against it, written, read back, and only then copied as the backup. Nothing is written that would lose an entry, a layer or a reading the file holds. | 1× bestätigt |
| Snapshot() | The layers as they are now, for a save off this thread; values are shared, never changed in place. | 1× bestätigt |
| Spread(RevisionLayer\<TValue\>) | Highest clean reading over the lowest; 1 with fewer than two. | 1× bestätigt |
| Spread(RevisionLayer\<TValue\>, RevisionLayer\<TValue\>) | Widens the first layer's lowest and highest clean reading, in place, by those of the second; a side without a clean reading gives none. Has to run before the clean counts are joined. | beschrieben |
| Summary() | Returns a status line on the table: game version, method, the number of entries measured, confirmed, known only from earlier versions, refuted and set aside, and how the last load and save went. | beschrieben |
| TakeOver(Dictionary\<uint, RevisionEntry\<TValue\>\>, uint, TValue) | A value of the old file that adds to what the layers hold - unknown to them, or above their highest - joins the taken-over layer as one clean reading without spread. | 1× bestätigt |
| Text(TValue) | = JsonConvert.SerializeObject(value, SerializerSettings) | abgeleitet |
| Transition(RevisionEntry\<TValue\>, string?) | A version or method other than the running layer's: its readings join the taken-over layer. | beschrieben |
| TryKnown(RevisionEntry\<TValue\>, out TValue) | Everything the entry knows, the refuted place included: what the old file may not bring back, and what a save may not lose. | 1× bestätigt |
| TryReadOnDisk(out Dictionary\<uint, RevisionEntry\<TValue\>\>) | False when the file is there but cannot be read, or is of a newer form; true with nothing when there is none. | 1× bestätigt |
| TryShow(RevisionEntry\<TValue\>, out TValue) | What the readers see: the highest of the two layers and the evidence begun, which stands alone after a refutation. The set-aside value never. | beschrieben |

## OtherConfiguration.RevisedStore`1.TakenOver

One of Nothing, Value, SetAside. (abgeleitet)

[OtherConfiguration.Revision.cs](../../RotationSolver/Configuration/OtherConfiguration.Revision.cs)

## OtherConfiguration.SetChanges

Holds the ids a player added to and removed from a built-in id list, as stored in its file. (beschrieben)

[OtherConfiguration.cs](../../RotationSolver/Configuration/OtherConfiguration.cs)

## OtherConfiguration.SetList

Stores a built-in list of status or action ids as the ids the player added and removed. Ids named as retired are left out when an old whole-list file is taken over. (beschrieben)

[OtherConfiguration.cs](../../RotationSolver/Configuration/OtherConfiguration.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Apply(HashSet\<uint\>, SetChanges) | Returns the built-in ids without the removed and with the added ones; an id in both sets stays in. | beschrieben |
| Copy(HashSet\<uint\>) | = \[.. value\] | abgeleitet |
| Diff(HashSet\<uint\>, HashSet\<uint\>) | Returns the ids only the current list has as added and those only the built-in list has as removed. | beschrieben |
| Migrate(HashSet\<uint\>, HashSet\<uint\>) | Returns only the ids an old file has beyond the built-in list, without the retired ones; ids missing from the old file do not count as removed. | beschrieben |

## RefutedGaze

A gaze cast whose own packet refuted how RSR reads it ( OtherConfiguration.RefutedGazes, concept 03, "Blickangriffe: nicht in einen Blick drehen"): in which game version, and as which kind RSR read it. It holds only while both are the same. A change of where RSR places an eye renames the store, or the old verdict outlives it. (beschrieben)

[RefutedGaze.cs](../../RotationSolver/Configuration/RefutedGaze.cs)

## RevisionEntry`1

One learned entry: the readings of the running revision, those of the ones before, and the invalid ones. (1× bestätigt)

[LearnedRevision.cs](../../RotationSolver/Configuration/LearnedRevision.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Copy() | Returns a copy of the entry with its own layers and quarantine record; the values inside the layers are shared. | beschrieben |

## RevisionFile`1

The file of a learned table with revisions (concept 13, "Stufe 1: Speicher, Übernahme, Sicherung"): per entry a running and a taken-over layer, and what was set aside as invalid. Written beside the table's old file, which goes on holding the highest value alone. (1× bestätigt)

[LearnedRevision.cs](../../RotationSolver/Configuration/LearnedRevision.cs)

## RevisionLayer`1

The readings of one revision - or of several, in the taken-over layer - of one entry. Value is never changed in place: a reading replaces it with a new value, so a copy may share it. (1× bestätigt)

[LearnedRevision.cs](../../RotationSolver/Configuration/LearnedRevision.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Copy() | Returns a copy of the layer; its value is shared, as a reading replaces the value rather than changing it. | beschrieben |

## RevisionQuarantine

An invalid value, as text: a value that is not finite does not survive every JSON reader as a number. (1× bestätigt)

[LearnedRevision.cs](../../RotationSolver/Configuration/LearnedRevision.cs)

## RotationSolverRecord

Records usage statistics for the Rotation Solver. (1× bestätigt)

[RotationSolverRecord.cs](../../RotationSolver/Configuration/RotationSolverRecord.cs)

## Sighting

What the landings of one learned enemy action showed about the property it was learned for, kept beside a learned list that only rises (concept 13, "Stufe 4", 4c, and "Stufe 7"): a status that damages every action ( OtherConfiguration.ActionPenaltyCasts), or harm worth stopping the cast ( OtherConfiguration.HarmfulEnemyCasts). (1× bestätigt)

[LearnedLocks.cs](../../RotationSolver/Configuration/LearnedLocks.cs)

## SightingRules

When a learned enemy action is refuted (concept 13, rule 6, "Pyretisch-Wirken", and "Stufe 7"): only after it landed without its property at least twice since the last version that showed it, more often than it was seen with the property in that version, and in the running one never with it. What counts as a landing without the property is the caller's: it must have reached where the property would show. Pure, as SleepLockRules. (beschrieben)

[LearnedLocks.cs](../../RotationSolver/Configuration/LearnedLocks.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Copy(Dictionary\<uint, Sighting\>) | A deep copy, for a save off the game thread. | 1× bestätigt |
| IsRefuted(Dictionary\<uint, Sighting\>, uint) | True while a refutation of the action stands, set in the running game version or in an earlier one: a new version does not lift it, only a landing that shows the property again does. | beschrieben |
| Running(Dictionary\<uint, Sighting\>, uint, bool, string) | The sighting of the running version. | beschrieben |
| SeenWith(Dictionary\<uint, Sighting\>, uint, bool, string?) | A landing of action showed the property. True when this lifted a refutation. | 1× bestätigt |
| SeenWithout(Dictionary\<uint, Sighting\>, uint, string?) | A landing of a learned action reached where the property would show, and did not show it. True when this refuted it. | 1× bestätigt |
| Whole(Dictionary\<uint, Sighting\>?) | The sightings as read, with what a broken or hand-edited file can leave null dropped or emptied. | 1× bestätigt |

## SleepLockKey

One sleep lock: its type and the enemy kind (base id) or action it is about. (1× bestätigt)

[LearnedLocks.cs](../../RotationSolver/Configuration/LearnedLocks.cs)

## SleepLockMark

One sleep lock's latest decisive observation, kept beside the learned file, which only rises or falls (concept 13, "Stufe 4", 4b). (1× bestätigt)

[LearnedLocks.cs](../../RotationSolver/Configuration/LearnedLocks.cs)

## SleepLockMarks

The marks of the three sleep locks, stored as SleepLocks.json. (1× bestätigt)

[LearnedLocks.cs](../../RotationSolver/Configuration/LearnedLocks.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Copy() | A deep copy, for a save off the game thread. | 1× bestätigt |
| Of(SleepLockType) | The marks of one lock type. | 1× bestätigt |
| Whole() | This, with what a broken or hand-edited file can leave null dropped or emptied, as read. | 1× bestätigt |

## SleepLockRules

The sleep locks under the game version (concept 13, "Stufe 4", 4b): which hold, which are a hypothesis with one try, and what an observation confirms or refutes. Pure: the learned files and the marks are passed in, so the logic runs outside the game (revision\_harness). (1× bestätigt)

[LearnedLocks.cs](../../RotationSolver/Configuration/LearnedLocks.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| ActionState(bool, SleepLockMarks, uint, string?) | Returns how the lock of an enemy action as one a sleep does not stop stands: None when the stored outcomes do not say so, Holds when it was seen or tried in the running game version or the version is unreadable, else TakenOver, which still … | beschrieben |
| ConfirmAction(SleepLockMarks, uint, string?) | A cast of action went off although a sleep landed in time: the lock holds in this version. | 1× bestätigt |
| ConfirmKind(Dictionary\<uint, int\>, SleepLockMarks, uint, string?) | An enemy of kind resisted a first sleep, counted in the file: the lock holds in this version. | 1× bestätigt |
| ConfirmLimit(SleepLockMarks, uint, int, string?) | An enemy of kind resisted after slept sleeps in this fight: the limit holds in this version, the lowest seen in it. | 1× bestätigt |
| KindState(Dictionary\<uint, int\>, SleepLockMarks, uint, string?) | Returns how the lock of an enemy kind as resistant to sleep stands: None when nothing was learned or it was refuted since, Holds when it was seen or tried in the running game version or the version is unreadable, else TakenOver, which … | beschrieben |
| LimitFor(Dictionary\<uint, int\>, SleepLockMarks, uint, string?, out LockState) | The sleeps an enemy of kind takes in a fight before it resists, and how that limit holds: its own, otherwise the lowest of the other kinds above any limit refuted for it. Null when none is known. | 1× bestätigt |
| MarkOf(Dictionary\<uint, SleepLockMark\>, uint) | Returns the mark stored for the id, adding an empty one to the dictionary when there is none. | beschrieben |
| OwnLimit(Dictionary\<uint, int\>, SleepLockMarks, uint, string?, out int) | A kind's own limit: the one its mark learned, otherwise the file's. A refuted mark leaves none, and the count it was refuted at as the floor. | 1× bestätigt |
| RefuteKind(Dictionary\<uint, int\>, SleepLockMarks, uint, string?) | A sleep landed on an enemy of a kind locked as resistant: the lock is refuted. True when this refuted it. | **verlässlich** |
| RefuteLimit(Dictionary\<uint, int\>, SleepLockMarks, uint, int, string?) | A sleep landed on an enemy of kind after sleptBefore sleeps in this fight: a limit at or below that count is refuted. True when this refuted it. | 1× bestätigt |
| Standing(bool, SleepLockMark?, string?) | A lock seen in the running version holds. One that was not is a hypothesis with one try there - none while the version is unreadable, where "one per version" cannot be kept. | 1× bestätigt |
| Try(SleepLockMarks, IReadOnlyList\<SleepLockKey\>, string?) | A sleep was pressed on these taken-over locks: their one try in this version is spent. False when the version is unreadable and nothing was marked. | 1× bestätigt |

## SleepLockType

Which of the three sleep locks a key names. (1× bestätigt)

[LearnedLocks.cs](../../RotationSolver/Configuration/LearnedLocks.cs)

## SleepReading

What sleeps did to one enemy action in OtherConfiguration.SleepOutcomes, over every session (concept 08, "Ein gegnerisches Wirken stoppen"). Raw observations only; what follows from them - how long a sleep takes to stop a cast, how much of a cast it has to leave, which action it cannot stop - Helpers.SleepInterruptWatch works out at each decision, so a later observation corrects an earlier conclusion instead of being shut out by it. (1× bestätigt)

[SleepReading.cs](../../RotationSolver/Configuration/SleepReading.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Higher(SleepReading, SleepReading) | Every figure at its higher value - the merge a save applies with the file. | 1× bestätigt |

## SwitchText

The value of a switch in a chat command (concept 03, "Chatbefehle: was RSR nicht versteht, ändert nichts"). (beschrieben)

[SwitchText.cs](../../RotationSolver/Configuration/SwitchText.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| TryRead(string?, bool, out bool) | Reads what a command sets a switch to: true, false, on or off, and the opposite of current without a text. False for any other text: a macro that means "off" must never turn a switch on. | beschrieben |

## TankbusterMarkerHit

What followed a tankbuster marker in OtherConfiguration.TankbusterMarkerHits: the action whose hit confirmed the marker and the time from the marker to that hit (concept 09, A340). (1× bestätigt)

[TankbusterMarkerHit.cs](../../RotationSolver/Configuration/TankbusterMarkerHit.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| IsScattered | Scatters, or for an entry from before it was noted, whether its longest delay lies further behind the shortest than a set delay scatters while no later reading of a new version waits. | beschrieben |
| Latest | Seconds after the marker until which its hit can still come: never before Delay. | 1× bestätigt |
| Scatter | Seconds after Delay for which the hit can still come: where the delay scatters, or while later readings of a new version wait, until Latest; otherwise none, since the longest delay never falls and a patch may have laid the hit earlier. | beschrieben |

## TankbusterReading

One tankbuster's learned figures in OtherConfiguration.TankbusterPotential, each a share of the maximum HP of the one it hit, scaled back to what it would have done unmitigated: what one cast's hits took together on one tank, a series of hits summed (A454). Its figures are set once, when it is made: the table's revisions share one value between their layers, their saves and the table the readers see, so a change in place would change all of them unseen (concept 13, "Stufe 1"). (1× bestätigt)

[TankbusterReading.cs](../../RotationSolver/Configuration/TankbusterReading.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Higher(TankbusterReading, TankbusterReading) | Every figure at its higher value, aimed only while both are, tanks alone once either is - the merge a save applies with the file. | beschrieben |
| IsValid(TankbusterReading) | Whether every figure is one the table can hold: finite and not negative. Above a whole maximum HP is valid here - the hit that only an invulnerability survives is what the table is for (concept 13, rule 7). | 1× bestätigt |
