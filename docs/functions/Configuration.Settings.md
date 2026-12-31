# Configuration.Settings

<!-- Written by function_docs.py; changes here are overwritten. -->

Speicher der Einstellungen mit den Ebenen Allgemein, Rolle und Job, Dateien und Chatbefehl zum Setzen.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

## ConditionSetting

Handles an on/off setting held in a ConditionBoolean: reads and writes its value, never the object. (beschrieben)

[ConfigSetting.cs](../../RotationSolver/Configuration/Settings/ConfigSetting.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| ConditionSetting(ConfigNodeInfo, PropertyInfo) | Binds the getter of the ConditionBoolean property and declares the value as a boolean. | beschrieben |
| Get(Configs) | = \_getter(config).Value | abgeleitet |
| Set(Configs, object?) | = \_getter(config).Value = (bool)value! | abgeleitet |

## ConfigCommand

Runs the chat command cfg, which lists, reads, sets and resets settings by path and returns the lines to print. (beschrieben)

[ConfigCommand.cs](../../RotationSolver/Configuration/Settings/ConfigCommand.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Describe(ConfigStore, ConfigSetting) | Returns the setting's present value as text, shortened when long, with the job for a per-job setting and a note when it is temporary or the default. | beschrieben |
| Get(ConfigStore, string) | Returns the setting's path and present value, or an error line when the path names no single setting. | beschrieben |
| Join\`1(IReadOnlyList\<T\>, Func\<T, string\>) | Returns the texts of the items joined by commas. | beschrieben |
| List(ConfigStore, string) | Returns every settings node with its number of settings, or, for a node name or a unique part of one, its settings with their values. | beschrieben |
| Reset(ConfigStore, string) | Resets a whole node, for every job, when the name is exactly that of a node; otherwise a single setting. Returns a line on what was reset, or an error line. | beschrieben |
| ResolveNode(string, bool) | Returns the settings node with that name, ignoring case, or the only one containing it unless an exact name is asked for. Otherwise the node is null and the error line says why. | beschrieben |
| ResolveSetting(string) | Returns the setting a path names, ignoring case: by full path or former key, else by exact key, else by a unique part of a key, within the named node or over all. Otherwise the setting is null and the error line says why. | beschrieben |
| Run(ConfigStore, string) | Runs one cfg command (list, get, set, reset or clear-temp) and returns the lines to print; anything else returns the usage line. | beschrieben |
| Set(ConfigStore, string) | Sets a setting from text, permanently or with --temp as an override owned by the command, and returns its new value. Returns an error line for a missing or unclear path, an invalid value or a setting that takes no override. | beschrieben |

## ConfigFiles

Names the copies kept beside a settings or list file and handles them: backup, second copy, recovery after an older version, and setting broken files aside. (beschrieben)

[ConfigFiles.cs](../../RotationSolver/Configuration/Settings/ConfigFiles.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| BackupPath(string) | = Path.ChangeExtension(path, ".bak") | abgeleitet |
| KeepPreStandardCopy(string) | Copies the settings file to its .pre-standard.json once, before it is converted; an existing copy is never replaced, and a failure is only logged. | beschrieben |
| PreStandardPath(string) | = Path.Combine(Path.GetDirectoryName(path)!, $"{Path.GetFileNameWithoutExtension(path)}.pre-standard.json") | abgeleitet |
| Quarantine(string, bool) | Sets an unreadable file aside under a .broken name with the time, by moving it or, on request, by copying. Returns the new path; null when there is no such file or it failed. | **verlässlich** |
| RecoverFromDowngrade(string, Func\<string, bool\>) | Restores a file that an older plugin version rewrote in its old format from the .standard.json copy, and returns the path the older file was copied to first. | beschrieben |
| StandardCopyPath(string) | = Path.Combine(Path.GetDirectoryName(path)!, $"{Path.GetFileNameWithoutExtension(path)}.standard.json") | abgeleitet |
| WriteAtomic(string, string) | Writes a file with the state before it and a second copy of this one beside it ( FileReplace.Write). | **verlässlich** |

## ConfigFileWriter

Writes one file on a pool thread for ConfigStore. Texts that arrive during a write replace each other, so only the newest is written next. (beschrieben)

[ConfigFiles.cs](../../RotationSolver/Configuration/Settings/ConfigFiles.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Enqueue(string) | Hands over the text to be written and returns at once; replaces a text still waiting and starts the writer when none runs. | beschrieben |
| WaitIdle(TimeSpan) | Blocks until the running writer has ended or the timeout is over; gives no sign of which it was. | beschrieben |
| WriteLoop() | Writes the waiting text and any that arrives meanwhile, until none is left; a failed write is logged and its text is not tried again. | beschrieben |

## ConfigMigrations

Holds the steps that bring a settings node from one version to the next, by node key; no node has any at present. (beschrieben)

[ConfigSetting.cs](../../RotationSolver/Configuration/Settings/ConfigSetting.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| For(string) | = Steps.GetValueOrDefault(node) ?? \[\] | abgeleitet |

## ConfigNodeInfo

Holds one section of the settings file: its key, version, settings, retired keys and migration steps. (beschrieben)

[ConfigSetting.cs](../../RotationSolver/Configuration/Settings/ConfigSetting.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Add(ConfigSetting) | Adds a setting to the node; throws when its key or a former key is retired or already taken. | beschrieben |
| Find(string) | = \_byKey.GetValueOrDefault(key) | abgeleitet |
| FindFormer(string) | = \_byFormerKey.GetValueOrDefault(key) | abgeleitet |
| Seal() | Sorts the node's settings by key once all are added; throws when a former key is also a current one. | **verlässlich** |
| Settings | = \_settings | abgeleitet |

## ConfigOverrideSlot`1

Holds the temporary value of one per-job setting. While active it hides the player's own values, which stay untouched. (beschrieben)

[ConfigOverrideSlot.cs](../../RotationSolver/Configuration/Settings/ConfigOverrideSlot.cs)

## ConfigSchema

Holds the list of all settings and nodes, built once from the attributes of Configs, and finds them by node key, property name or path. (beschrieben)

[ConfigSetting.cs](../../RotationSolver/Configuration/Settings/ConfigSetting.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Build() | Builds the nodes and settings from the properties of Configs, with their order and defaults; does nothing when already built. | beschrieben |
| FindNode(string) | = NodesByKey.GetValueOrDefault(key) | abgeleitet |
| FindPath(string?) | Returns the setting for a path of node and key, ignoring case and also accepting a former key; null when the path is null, has no node part or names nothing. | **verlässlich** |
| ForProperty(string) | = ByProperty.GetValueOrDefault(name) | abgeleitet |
| IsBuilt | = NodeList.Count \> 0 | abgeleitet |
| Nodes | = NodeList | abgeleitet |
| Settings | = SettingList | abgeleitet |

## ConfigScope

Names the job whose settings are read and written: the current job, unless another one is forced. (beschrieben)

[ConfigScope.cs](../../RotationSolver/Configuration/Settings/ConfigScope.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Current | = Forced ?? DataCenter.Job | abgeleitet |

## ConfigSetting

Describes one setting of Configs, with its path, type, range, label and default, and reads and writes it on a given instance. Base of the kinds for plain, condition, per-job and per-job-choice settings. (beschrieben)

[ConfigSetting.cs](../../RotationSolver/Configuration/Settings/ConfigSetting.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| ApplyOverride(Configs, object?) | = Set(config, value) | abgeleitet |
| Bind\`1(PropertyInfo, string, bool) | Returns a delegate that reads or, on request, writes the named instance property on the owner's declaring class; throws when the property or the accessor is missing. | beschrieben |
| ConfigSetting(ConfigNodeInfo, PropertyInfo, ConfigSettingKind, Type) | Fills the description from the property and its attributes. Temporary overrides are supported only for simple types (numbers, booleans, enums, text, two- and four-part vectors) and never for per-job choices. | beschrieben |
| Create(ConfigNodeInfo, PropertyInfo) | Creates the setting object that fits the property: condition, per-job choice, per-job or plain. | beschrieben |
| CreateDefault() | = ConfigValues.FromJson(DefaultJson, ValueType) | abgeleitet |
| DefaultText | = field ??= ConfigValues.Format(CreateDefault()) | abgeleitet |
| EndOverride(Configs, object?) | = Set(config, userValue) | abgeleitet |
| Get(Configs) | Returns the setting's value in effect on the given instance, for a per-job setting that of the current job. | beschrieben |
| GetDefault(Configs) | = Get(defaults) | abgeleitet |
| Label | = UI?.Name is { Length: \> 0 } name ? name : Key | abgeleitet |
| OverrideHeld(Configs) | = true | abgeleitet |
| RemoveScope(Configs, Job) | = false | abgeleitet |
| Scoped | = Kind is ConfigSettingKind.Job or ConfigSettingKind.JobChoice | abgeleitet |
| ScopeKeys(Configs) | = Array.Empty\<Job\>() | abgeleitet |
| Set(Configs, object?) | Writes the value to the given instance, for a per-job setting to the current job, without checking it or marking anything for saving. Throws when the type does not fit. | beschrieben |
| SetScope(Configs, Job, object?) | = throw new InvalidOperationException($"{Path} has no scopes.") | abgeleitet |
| ToString() | = Path | abgeleitet |
| TryGetScope(Configs, Job, out object?) | Returns false and null: a setting without values per job. The per-job kinds override it to return a job's stored value. | beschrieben |

## ConfigSettingKind

One of Property, Condition, Job, JobChoice. (abgeleitet)

[ConfigSetting.cs](../../RotationSolver/Configuration/Settings/ConfigSetting.cs)

## ConfigStore.OverrideState

Holds the temporary overrides on one setting in the order they were set, the last one in effect, and the user's own value to return to (null for a per-job setting, which keeps it itself). (beschrieben)

[ConfigStore.cs](../../RotationSolver/Configuration/Settings/ConfigStore.cs)

## ConfigTextWriter

Builds indented JSON text by hand, two spaces per level, from values that are already JSON. Used to write the settings file with a stable layout. (beschrieben)

[ConfigStore.cs](../../RotationSolver/Configuration/Settings/ConfigStore.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| BeginObject() | Opens a JSON object, with comma, line break and indent before it unless it follows a name. | beschrieben |
| EndObject() | Closes the current JSON object; an empty one is written on one line. | beschrieben |
| Map(SortedDictionary\<string, string\>) | Writes a JSON object from names and values that are already JSON text, in the dictionary's order. | beschrieben |
| Name(string) | Writes an escaped property name with its colon; the next thing written becomes its value. | beschrieben |
| NewLine() | = \_text.Append('\\n').Append(' ', \_first.Count \* 2) | abgeleitet |
| Property(string, string) | Writes a property whose value is already JSON text. | beschrieben |
| Raw(string) | Writes text that is already JSON as a value, without checking it. | beschrieben |
| Separate() | Writes what belongs before the next element: a comma unless it is the first in its object, a line break and the indent. Nothing after a property name or outside any object. | beschrieben |
| ToText() | = \_text.Append('\\n').ToString() | abgeleitet |

## ConfigValues

Converts setting values between objects, JSON, display text and typed input, and checks them against a setting's type and range. Used by the settings store, the chat command and the IPC. (beschrieben)

[ConfigValues.cs](../../RotationSolver/Configuration/Settings/ConfigValues.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Bits(object) | Returns an enum value's bits as an unsigned 64-bit number, negative values of signed enums included. | beschrieben |
| Compact(JToken) | = token.ToString(Formatting.None) | abgeleitet |
| Format(object?) | Returns a setting value as text for chat and IPC, independent of culture: true/false, enum names, plain numbers, strings as they are, "null" for null, JSON for anything else. | beschrieben |
| FromJson(string, Type) | = JsonConvert.DeserializeObject(json, type, Settings) | abgeleitet |
| FromToken(JToken, Type) | = token.Type == JTokenType.Null ? null : token.ToObject(type, Serializer) | abgeleitet |
| IsDefined(Type, Enum) | Checks whether an enum value exists; for a flags enum, whether it uses only bits that some member defines. | beschrieben |
| Round(double, float) | Rounds a value to as many decimals as the step has, at most six; it does not snap to multiples of the step. A step of 0 or less leaves the value as it is. | beschrieben |
| ToJson(object?) | = JsonConvert.SerializeObject(value, Formatting.None, Settings) | abgeleitet |
| TryParse(ConfigSetting, string?, out object?, out string) | Reads typed text as a setting's value: on/off/1/0/yes/no for switches, enum names in any case, invariant numbers, JSON for complex types, "null" where allowed. False with a message for the user; the setting's range is not checked. | beschrieben |
| Validate(ConfigSetting, object?, out bool) | Returns the value a setting may hold: clamped and rounded to its range and step, opaque where transparency is not allowed. | beschrieben |

## ConfigValues.SortedDictionaryConverter

JSON converter for writing only: writes any dictionary with its keys in ordinal order, so that equal settings give equal text. (beschrieben)

[ConfigValues.cs](../../RotationSolver/Configuration/Settings/ConfigValues.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| CanConvert(Type) | = typeof(IDictionary).IsAssignableFrom(objectType) | abgeleitet |
| CanRead | = false | abgeleitet |
| ReadJson(JsonReader, Type, object?, JsonSerializer) | = throw new NotSupportedException() | abgeleitet |
| WriteJson(JsonWriter, object?, JsonSerializer) | Writes a dictionary as a JSON object with its keys in ordinal order; null for anything that is no dictionary. | beschrieben |

## JobChoiceSetting`1

Handles a setting that keeps a dictionary by name for each job, such as the options per chosen rotation. It takes no temporary override. (beschrieben)

[ConfigSetting.cs](../../RotationSolver/Configuration/Settings/ConfigSetting.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Get(Configs) | = \_scopes(config).TryGetValue(ConfigScope.Current, out var value) ? value : new ConcurrentDictionary\<string, T\>() | abgeleitet |
| GetDefault(Configs) | = new ConcurrentDictionary\<string, T\>() | abgeleitet |
| JobChoiceSetting(ConfigNodeInfo, PropertyInfo) | Binds the generated per-job dictionary of the property; throws when it is missing. | beschrieben |
| RemoveScope(Configs, Job) | = \_scopes(config).TryRemove(job, out \_) | abgeleitet |
| ScopeKeys(Configs) | = \_scopes(config).Keys | abgeleitet |
| Set(Configs, object?) | = \_scopes(config)\[ConfigScope.Current\] = (ConcurrentDictionary\<string, T\>)value! | abgeleitet |
| SetScope(Configs, Job, object?) | = \_scopes(config)\[job\] = (ConcurrentDictionary\<string, T\>)value! | abgeleitet |
| TryGetScope(Configs, Job, out object?) | Returns true with the dictionary stored for the job; false with null when that job has none. | beschrieben |

## JobSetting`1

Handles a setting with a value per job, through the scope, override and default properties the source generator adds beside it. A temporary value goes to the override slot and leaves the stored values alone. (beschrieben)

[ConfigSetting.cs](../../RotationSolver/Configuration/Settings/ConfigSetting.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| ApplyOverride(Configs, object?) | Puts a temporary value in the override slot and makes it active; it applies to every job, and the stored values stay. | beschrieben |
| EndOverride(Configs, object?) | = \_slot(config).Active = false | abgeleitet |
| Get(Configs) | = \_getter(config) | abgeleitet |
| GetDefault(Configs) | = \_defaultGetter(defaults) | abgeleitet |
| JobSetting(ConfigNodeInfo, PropertyInfo) | Binds the property and its generated scope, override and default companions; throws when one is missing. | beschrieben |
| OverrideHeld(Configs) | = \_slot(config).Active | abgeleitet |
| RemoveScope(Configs, Job) | = \_scopes(config).TryRemove(job, out \_) | abgeleitet |
| ScopeKeys(Configs) | = \_scopes(config).Keys | abgeleitet |
| Set(Configs, object?) | = \_setter(config, (T)value!) | abgeleitet |
| SetScope(Configs, Job, object?) | = \_scopes(config)\[job\] = (T)value! | abgeleitet |
| TryGetScope(Configs, Job, out object?) | Returns true with the value stored for the job; false with the type's default when that job has none. | beschrieben |

## PropertySetting`1

Handles a setting stored as one plain property of Configs, the same for every job. (beschrieben)

[ConfigSetting.cs](../../RotationSolver/Configuration/Settings/ConfigSetting.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Get(Configs) | = \_getter(config) | abgeleitet |
| PropertySetting(ConfigNodeInfo, PropertyInfo) | Binds the property's getter and setter; throws when one is missing. | beschrieben |
| Set(Configs, object?) | = \_setter(config, (T)value!) | abgeleitet |
