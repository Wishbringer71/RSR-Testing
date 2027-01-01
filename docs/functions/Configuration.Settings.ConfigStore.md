# Configuration.Settings.ConfigStore

<!-- Written by function_docs.py; changes here are overwritten. -->

Ein Typ aus Configuration.Settings.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

## ConfigStore

Holds the running settings with everything needed to save them: per-setting stored JSON per job, temporary overrides, and unknown or newer content that is written back unchanged. One instance is current; edits are found by comparing JSON and saved with a delay. (beschrieben)

[ConfigStore.cs](../../RotationSolver/Configuration/Settings/ConfigStore.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| ClearTemporary(string) | Removes every temporary override of an owner and returns how many settings it had one on. The next override or the user's own value comes back, except where the setting was changed meanwhile: that value stays. | **verlässlich** |
| Commit(ConfigSetting) | Takes over the value a setting has now as the user's own: drops its override entry, writes back the validated value, records it as stored, schedules a save and raises the change. | beschrieben |
| ConfigStore(string, Configs) | Creates an empty store for a settings file path around the given settings, with one bookkeeping slot per setting of the schema, which must be built already. Reads no file. | beschrieben |
| DetectChanges(bool, bool) | Finds settings that code changed directly by comparing their JSON with the last known one, records them as stored and, with notify, raises each change. | beschrieben |
| DetectScope(ConfigSetting, Dictionary\<Job, string\>, Job, Job?) | Compares one job's value of a per-job setting with its last known JSON and records a difference, a removed value included. Raises the change only when the job is the current one. | beschrieben |
| Dispose() | Saves the settings without raising changes, waits up to 5 s for the write, and clears the current instance when it is this one. | beschrieben |
| Extras(ConfigNodeInfo) | = \_nodeExtras.TryGetValue(node, out var map) ? map : \_nodeExtras\[node\] = new(StringComparer.Ordinal) | abgeleitet |
| FilePath | = \_writer.Path | abgeleitet |
| Flush() | = Flush(true) | abgeleitet |
| Flush(bool) | Saves all settings now and waits up to 5 s for the file to be written. With notify false no change events are raised. | beschrieben |
| ImportLegacy(string, string) | Fills the store from a settings file of the old flat format, whatever its version: migrates and validates it, keeps a copy of the file and marks the store for saving. False, with the file set aside as broken, when it cannot be deserialized. | beschrieben |
| IsStored(ConfigSetting) | = setting.Scoped ? \_scopeLast\[setting.Index\].ContainsKey(ConfigScope.Current) : \_stored\[setting.Index\] | abgeleitet |
| Load(FileInfo) | Loads the settings at plugin start from the file, its standard copy or its backup, undoing a replacement by an older plugin version first, and makes the result the current store and Service.Config. | beschrieben |
| LoadFrom(string, string\[\], out bool) | Returns a store from the first candidate file that can be read, importing the old format where needed; with none, a store of defaults and read = false. | beschrieben |
| LoadNode(ConfigNodeInfo, JToken) | Loads one node's values and per-job values into the settings, migrating an older version first. | beschrieben |
| LoadStandard(JObject, string) | Loads a settings file of the current format node by node. A node that fails goes back to defaults, with a copy of the file kept; unknown nodes and properties are remembered for saving; a file of a newer format makes the store read-only. | beschrieben |
| MarkChanged() | Marks the settings as changed now, for the delayed save, and notes the current job as one whose per-job values have to be compared. | beschrieben |
| OverrideOwner(ConfigSetting) | Returns the owner of the temporary override now in effect on the setting (the one set last), or null when there is none. | beschrieben |
| Raise(string) | Raises the Changed event for a setting path; a change raised from within a handler waits until the running one is done. A handler's exception is logged and swallowed. | beschrieben |
| Read(ConfigSetting, JToken) | Converts a stored token into a setting's value, clamped and validated. Ok is false, with a logged warning, when the value cannot be read or is invalid; a per-job choice is only checked for null. | beschrieben |
| Remember(ConfigSetting, object?) | Records a value as the setting's stored JSON, for the current job when the setting is per job. It is then written to the file even where it equals the default. | beschrieben |
| Report(string) | Logs a settings problem as a warning and queues it for the notification the next update shows. Callable from any thread. | beschrieben |
| Reset(ConfigSetting, bool) | Puts a setting back to its default, schedules a save and raises the change. A per-job setting is reset for the current job only unless all scopes are asked for. | beschrieben |
| ResetAll() | Replaces the running settings by fresh defaults for all jobs, updates Service.Config, drops every temporary override, schedules a save and raises a change for every setting. Unknown nodes of the file are kept. | beschrieben |
| ResetNode(ConfigNodeInfo) | Puts every setting of a node back to its default for all jobs, raising a change for each. Unknown content kept for the node stays. | beschrieben |
| ResetNodeState(ConfigNodeInfo) | Puts every setting of a node back to its default for all jobs and forgets the node's unknown, extra and newer-version content. Raises no change and schedules no save. | beschrieben |
| ResetSettingState(ConfigSetting, bool) | Puts a setting back to its default, ends its override and forgets its stored value; a per-job setting only for the current job unless all scopes are asked for. Raises no change and schedules no save. | beschrieben |
| Restore(string) | Puts the settings of another file in place of the running ones; false, with nothing changed, where it holds none. | 1× bestätigt |
| Save(bool, bool) | Compares the settings with their stored state and queues the file for writing in the background; a read-only store is compared but not written. Full compares every job's values instead of only the jobs touched since the last comparison. | beschrieben |
| Serialize() | Returns the settings file as text: format, nodes sorted by key, profiles and unknown content of the loaded file. Only values recorded as stored are written, defaults mostly left out. | beschrieben |
| Set(ConfigSetting, object?) | Sets a setting for good, out-of-range numbers clamped, ending any temporary override, scheduling a save and raising the change. False, with nothing changed, when the value is invalid or null is not allowed. | beschrieben |
| SetTemporary(string, ConfigSetting, object?) | Overrides a setting for a named owner without saving it; the override set last wins, one per owner. False when the owner is blank, the value is invalid or the setting's type cannot be overridden. | beschrieben |
| ShowProblems() | Shows all queued settings problems in one warning notification and empties the queue. | beschrieben |
| StillOverridden(ConfigSetting, string) | = setting.Scoped ? setting.OverrideHeld(Config) : ConfigValues.ToJson(setting.Get(Config)) == json | abgeleitet |
| StoredScopeCount(ConfigSetting) | = \_scopeLast\[setting.Index\].Count | abgeleitet |
| Unknown(ConfigNodeInfo) | = \_unknownValues.TryGetValue(node, out var map) ? map : \_unknownValues\[node\] = new(StringComparer.Ordinal) | abgeleitet |
| UnknownScope(ConfigNodeInfo, string) | Returns the map that keeps unrecognised entries of one scope of a node for writing them back, creating it when missing. | beschrieben |
| Update(bool) | Runs each frame: shows queued settings problems and, while no UI item is active, takes over held edits and saves changes once they have rested 250 ms or are 2 s old. | beschrieben |
| UserChanged(ConfigSetting, bool) | Takes over a change made in the settings window: at once, or, while the control is still held, with the first update after no item is active. | beschrieben |
| WriteNode(ConfigTextWriter, ConfigNodeInfo) | Writes one node: version, stored values, per-job values and the unknown entries kept from loading. A node loaded from a newer version is written back exactly as it was read. | beschrieben |
