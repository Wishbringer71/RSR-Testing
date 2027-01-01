# Engine.Data

<!-- Written by function_docs.py; changes here are overwritten. -->

Datentypen und Aufzählungen, die Zielwahl, Automatik und Fenster teilen.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

## ActionRec

Represents an action record. (1× bestätigt)

[ActionRec.cs](../../RotationSolver/Engine/Data/ActionRec.cs)

## ActionStatus

Values returned by ActionManager.GetActionStatus, and by ActionManager.GetActionInRangeOrLoS for its range and sight (LogMessage rows of the game). (1× bestätigt)

[ActionStatus.cs](../../RotationSolver/Engine/Data/ActionStatus.cs)

## Aspect

Represents the elemental or damage aspect of an action. (1× bestätigt)

[Aspect.cs](../../RotationSolver/Engine/Data/Aspect.cs)

## AttackType

Represents the type of attack. (1× bestätigt)

[AttackType.cs](../../RotationSolver/Engine/Data/AttackType.cs)

## AttackTypeKind

How a hit of an AttackType row meets the target's defences: physical (slashing, piercing, blunt, shot) or magic; any other row (breath, sound, limit break) meets neither. One place for the tankbuster plan, the learned tankbusters, the incoming-damage checks and the Crucible. (1× bestätigt)

[AttackType.cs](../../RotationSolver/Engine/Data/AttackType.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| IsMagic(uint) | Magic: met by magic mitigation and vulnerability. | 1× bestätigt |
| IsPhysical(uint) | Slashing, piercing, blunt or shot: met by physical mitigation and vulnerability. | **verlässlich** |

## AutoStatus

The status of auto. (1× bestätigt)

[AutoStatus.cs](../../RotationSolver/Engine/Data/AutoStatus.cs)

## BMRCrucibleOpponent

One opponent of the Beastmaster's Crucible as BossModReborn reports it, with its board, order, module and the kinships it prefers. Read from JSON, so the member names are bound to that plugin. (beschrieben)

[BMRCrucibleOpponent.cs](../../RotationSolver/Engine/Data/BMRCrucibleOpponent.cs)

## BMRPlannedAction

Mirrors BossMod's record for JSON deserialization over IPC (1× bestätigt)

[BMRPlannedAction.cs](../../RotationSolver/Engine/Data/BMRPlannedAction.cs)

## BMRPreferredKinship

A familiar's kinship, as BossModReborn's number, that is recommended against a Crucible opponent, with the reason to show. (beschrieben)

[BMRCrucibleOpponent.cs](../../RotationSolver/Engine/Data/BMRCrucibleOpponent.cs)

## CastType

Names the shape of an action's effect as the game's action sheet numbers it: single target, circle, cone, straight line, donut; the numbers without a known shape are kept as Unknown. (beschrieben)

[CastType.cs](../../RotationSolver/Engine/Data/CastType.cs)

## CombatRole

Represents the role of a combat participant. (1× bestätigt)

[CombatType.cs](../../RotationSolver/Engine/Data/CombatType.cs)

## CombatType

The type of the combat. (1× bestätigt)

[CombatType.cs](../../RotationSolver/Engine/Data/CombatType.cs)

## CombatTypeExtension

Holds the icon lookup for combat types; nothing in the plugin calls it. (beschrieben)

[CombatType.cs](../../RotationSolver/Engine/Data/CombatType.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| GetIcon(CombatType) | Gets the icon associated with the combat type. The icon identifier. | 1× bestätigt |

## CommandTarget

The target a queued command action was issued with: a game object, or a targeting type picked on use. (1× bestätigt)

[CommandTarget.cs](../../RotationSolver/Engine/Data/CommandTarget.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| FromObject(ulong) | Use the action on a game object. | 1× bestätigt |
| FromTargetingType(TargetingType) | Pick the target with a targeting type. | 1× bestätigt |

## CompatibleType

Enum representing different types of compatibility issues. (1× bestätigt)

[PluginCompatibility.cs](../../RotationSolver/Engine/Data/PluginCompatibility.cs)

## Countdown

Represents a countdown timer. (1× bestätigt)

[Countdown.cs](../../RotationSolver/Engine/Data/Countdown.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| CountdownActive | True while a party countdown runs, by the game's countdown dialog. | beschrieben |
| TimeRemaining | Gets the remaining time of the countdown. | 1× bestätigt |

## CycleType

Selects which states the cycle command steps through: Auto with the first or with each targeting type, Manual and Off, or only two of them. (beschrieben)

[CycleType.cs](../../RotationSolver/Engine/Data/CycleType.cs)

## DamageRec

Represents a record of damage received. (1× bestätigt)

[ActionRec.cs](../../RotationSolver/Engine/Data/ActionRec.cs)

## DescType

The type of description. (1× bestätigt)

[DescType.cs](../../RotationSolver/Engine/Data/DescType.cs)

## DTRType

Selects which states a click on the server info bar entry steps through: Auto with the first or with each targeting type, Manual and Off, or only two of them. (beschrieben)

[DTRType.cs](../../RotationSolver/Engine/Data/DTRType.cs)

## EnemyPositional

Represents the positional relationship of an enemy. (1× bestätigt)

[EnemyPositional.cs](../../RotationSolver/Engine/Data/EnemyPositional.cs)

## EnumExtensions

Gives enum values their display text from the Description attribute in the current language, cached until the localization version changes. (beschrieben)

[UiString.cs](../../RotationSolver/Engine/Data/UiString.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Describe(Enum) | Looks up the text of an enum value uncached: its English Description, or the member name without one, translated unless the member is marked NotLocalized. A value without a member of its own gives its plain ToString. | beschrieben |
| GetDescription(Enum) | Returns the localized text of an enum value whose type is only known at run time, from a cache shared by all enums and emptied when the localization version changes. | beschrieben |
| GetDescription\`1(T) | = DescriptionCache\<T\>.Get(value) | abgeleitet |

## EnumExtensions.DescriptionCache`1

Holds the display texts of one enum type, so the generic GetDescription looks them up without boxing the value. (beschrieben)

[UiString.cs](../../RotationSolver/Engine/Data/UiString.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Get(T) | Returns the localized text of the value; refreshes the localization first and empties the cache when its version has changed. | beschrieben |

## FrameCached`1

Without ttlMs the value is computed once per frame (DataCenter.Frame, concept 24, "Ein Ergebnis gilt, bis sich seine Grundlage ändert"); a ttlMs throttles a costly query on purpose and is read against the clock. (**verlässlich**)

[FrameCached.cs](../../RotationSolver/Engine/Data/FrameCached.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Reset() | \_tick = long.MinValue; | abgeleitet |
| Value | Returns the value, computed at most once per frame, or once per the given milliseconds when a time to live is set. Always computed on first use and after a reset. | beschrieben |

## HardCastRaiseType

Selects when a raise may be cast without Swiftcast: never, while Swiftcast is on cooldown, or only when that cooldown is longer than the raise's cast, the last two each also in a version that asks for no other living healer. (beschrieben)

[HardCastRaiseType.cs](../../RotationSolver/Engine/Data/HardCastRaiseType.cs)

## IconSet

The class to find the icon. (1× bestätigt)

[IconSet.cs](../../RotationSolver/Engine/Data/IconSet.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| GetJobIcon(Job) | Gets the job icon based on the job. The icon ID for the job. | 1× bestätigt |
| GetJobIcon(Job, IconType) | Gets the job icon based on the job and icon type. The icon ID for the job. | 1× bestätigt |
| GetJobIcon(JobRole, Job) | Gets the job icon based on the job role and job. The icon ID for the job. | 1× bestätigt |
| GetJobPixelArtIcon() | Gets the job pixel art icon texture. The icon texture for the job. | 1× bestätigt |
| GetOccultIcon() | Gets the occult icon texture. | 1× bestätigt |
| GetTexture(ActionID, out IDalamudTextureWrap) | Gets the texture for the specified action ID, with a fixed icon for Sprint. Falls back to the placeholder icon 0, so true means only that some texture is loaded; false while none is. | beschrieben |
| GetTexture(IAction?, out IDalamudTextureWrap, bool) | Gets the texture for the specified action, with isAdjust for the action the game shows on its button now. Falls back to icon 0 when it cannot be loaded, so true does not mean that the action's icon was found. | beschrieben |
| GetTexture(ITexture, out IDalamudTextureWrap) | Gets the texture for the icon of the specified ITexture. Falls back to icon 0 when that one cannot be loaded, so true does not mean that its own icon was found; false when nothing could be loaded. | beschrieben |
| GetTexture(string, out IDalamudTextureWrap, bool) | Gets the texture for the specified path. Falls back to the loading picture, if asked for, and then to icon 0, so true does not mean that the file was found or loaded yet; false when none could be loaded. | beschrieben |
| GetTexture(uint, out IDalamudTextureWrap, uint) | Gets the texture for the specified icon id, high resolution first. Falls back to the default id and then to icon 0, so true does not mean that the asked icon was found; false when none could be loaded. | beschrieben |
| JobToPixel(Job) | Returns a job's index in the pixel art icon table, the base class sharing its job's in most cases; -1 for jobs without one. | beschrieben |

## IconType

The type of the icon (1× bestätigt)

[IconSet.cs](../../RotationSolver/Engine/Data/IconSet.cs)

## IEnoughLevel

Represents an entity that can determine if the player's level is sufficient for an action. (1× bestätigt)

[IEnoughLevel.cs](../../RotationSolver/Engine/Data/IEnoughLevel.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| EnoughLevel | Gets a value indicating whether the player's level is sufficient for this action's usage. | 1× bestätigt |
| Level | Gets the required level for the action. | 1× bestätigt |

## IncompatiblePlugin

Struct representing an incompatible plugin. (1× bestätigt)

[PluginCompatibility.cs](../../RotationSolver/Engine/Data/PluginCompatibility.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| IsEnabled | Checks if the plugin is enabled. | 1× bestätigt |
| IsInstalled | Checks if the plugin is installed. | 1× bestätigt |

## IpcStateOverrides

Settings an IPC caller overrides for as long as the operating mode it requested stays active. A null value keeps the user's own setting. None of these are ever written to the user's config. (1× bestätigt)

[IpcStateOverrides.cs](../../RotationSolver/Engine/Data/IpcStateOverrides.cs)

## ITexture

Represents an entity that has a texture. (1× bestätigt)

[ITexture.cs](../../RotationSolver/Engine/Data/ITexture.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Description | Gets the description of the texture. | 1× bestätigt |
| IconID | Gets the icon ID associated with the texture. | 1× bestätigt |
| IsEnabled | Gets or sets whether the entry behind the icon is switched on; for an action, switched off means RSR does not use it at all. | beschrieben |
| IsIntercepted | Whether the player's own press of the action is caught and queued into the rotation while interception is on. | beschrieben |
| IsRestrictedDOT | Whether the action is kept off enemies on the list of those not worth damage over time. | beschrieben |
| Name | Gets the name of the texture. | 1× bestätigt |

## JobGaugeManager

Manages job gauges and provides thread-safe access to them. Initializes a new instance of the JobGaugeManager class. (1× bestätigt)

[JobGaugeManager.cs](../../RotationSolver/Engine/Data/JobGaugeManager.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| GetJobGauge\`1() | Gets the job gauge of the specified type. The job gauge of the specified type. | 1× bestätigt |

## JobRole

The role of jobs. (1× bestätigt)

[JobRole.cs](../../RotationSolver/Engine/Data/JobRole.cs)

## JobRoleExtension

The extension of the job. (1× bestätigt)

[JobRole.cs](../../RotationSolver/Engine/Data/JobRole.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| GetJobRole(ClassJob) | Gets the job role from a class. The job role. | 1× bestätigt |
| ToJobs(JobRole) | Gets the jobs from a role. An array of jobs corresponding to the role. | 1× bestätigt |

## MacroItem

The class to handle the event of macro. Constructer (1× bestätigt)

[MacroItem.cs](../../RotationSolver/Engine/Data/MacroItem.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| EndUseMacro() | Ends the macro once the game runs none: gives the player back the target he had before the start and marks this macro as not running. False, with nothing changed, while a macro still runs; it does not stop one. | beschrieben |
| StartUseMacro() | Starts running the macro: remembers the player's current target, sets the target to the macro's own (none clears it) and executes the macro. True if it was started; false, with nothing changed, while another macro runs. | beschrieben |
| Target | The target of this macro. | 1× bestätigt |

## NextAct

An action queued by command with the time it lapses and the target it was given for, if any. FromPlan marks one that BossMod planned; Manual keeps the player's own press that such a planned one replaced, so it can come back. (beschrieben)

[NextAct.cs](../../RotationSolver/Engine/Data/NextAct.cs)

## ObjectListDelay`1

A class to delay the object list checking. Initializes a new instance of the ObjectListDelay{T} class. (1× bestätigt)

[ObjectListDelay.cs](../../RotationSolver/Engine/Data/ObjectListDelay.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Delay(IEnumerable\<T\>) | Delays the list of objects. | 1× bestätigt |
| GetEnumerator() | Returns an enumerator that iterates through the collection. An enumerator that can be used to iterate through the collection. | 1× bestätigt |
| IEnumerable.GetEnumerator() | = \_list.GetEnumerator() | abgeleitet |
| ObjectListDelay(Func\<Vector2\>) | Initializes a new instance of the ObjectListDelay{T} class. | 1× bestätigt |

## OtherCommandType

Some Other Commands. (1× bestätigt)

[RSCommandType.cs](../../RotationSolver/Engine/Data/RSCommandType.cs)

## PluginCompatibility

Lists the plugins known to conflict and answers whether a plugin is installed or running, by display or internal name in any case, from a list refreshed at most once a second. (beschrieben)

[PluginCompatibility.cs](../../RotationSolver/Engine/Data/PluginCompatibility.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| EnsureCache() | Rereads the names of installed and loaded plugins when the last reading is a second old. The caller must hold the cache lock. | beschrieben |
| IsPluginEnabled(string) | Checks whether a plugin is loaded now, by display or internal name in any case; up to a second old. False for an empty name. | beschrieben |
| IsPluginInstalled(string) | Checks whether a plugin is installed, loaded or not, by display or internal name in any case; up to a second old. False for an empty name. | beschrieben |

## PredictedDamageType

Describes the type of incoming damage predicted by BossModReborn, used to determine appropriate mitigation or response actions. These ordinals are an interface contract, not an internal detail. The value arrives as a plain int over IPC - BossModReborn registers Hints.NextDamageType as (int)predicted\[0\].Type, the ordinal of its enum - and BossModUpdater casts it straight to this type. Inserting or reordering a member here therefore reinterprets what the other plugin sends, and nothing fails: the wrong mitigation is simply chosen. The values are written out so that is visible while editing, which is the precaution SpecialMode already carries for the same reason. Checked against the other side on 20.09.2026, and it matches. BossmodReborn declares PredictedDamageType { None, Tankbuster, Raidwide, Shared } in BossMod/BossModule/AIHints.cs, implicitly numbered 0 to 3 - the same order and the same values as below. SpecialMode agrees with its neighbour in that file as well (Normal, Pyretic, NoMovement, Freezing, Misdirection). This remark previously said the other enum was "not reachable from the build environment". That was asserted, never measured: raw.githubusercontent.com answers from here, and the file is one request away. The reachable path was found by asking for it - the same lesson as Troubadour being taken for magic-only until a search said otherwise. (1× bestätigt)

[BossModEnums.cs](../../RotationSolver/Engine/Data/BossModEnums.cs)

## RaidLangs

Describes a JSON file of per-language replacements for sync and text entries. Nothing in the plugin uses it. (beschrieben)

[RaidLangs.cs](../../RotationSolver/Engine/Data/RaidLangs.cs)

## RaidLangs.Lang

Represents a language with replaceable text and sync data. (1× bestätigt)

[RaidLangs.cs](../../RotationSolver/Engine/Data/RaidLangs.cs)

## RaiseType

Specifies who to raise. (1× bestätigt)

[RaiseType.cs](../../RotationSolver/Engine/Data/RaiseType.cs)

## RandomDelay

Delays a boolean's change to true by a random time from the given range; a change to false passes at once. Initializes a new instance of the RandomDelay struct. (beschrieben)

[RandomDelay.cs](../../RotationSolver/Engine/Data/RandomDelay.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Delay(bool) | Delays a true value: returns true only once it has been given without a break for a random time from the range, in seconds, or at once when the range's maximum is 0 or less. False passes at once and resets the delay. | beschrieben |
| Delay\`1(T?) | Delays the retrieval of an item. The delayed item. | 1× bestätigt |
| RandomDelay(Func\<Vector2\>) | Initializes a new instance of the RandomDelay struct. | **verlässlich** |

## RotationType

Which version of a job's kit a rotation is written for. (1× bestätigt)

[RotationType.cs](../../RotationSolver/Engine/Data/RotationType.cs)

## SettingOverride

How an IPC caller wants a boolean setting handled while the operating mode it requested is active. (1× bestätigt)

[SettingOverride.cs](../../RotationSolver/Engine/Data/SettingOverride.cs)

## SpecialCommandType

Special State. (1× bestätigt)

[RSCommandType.cs](../../RotationSolver/Engine/Data/RSCommandType.cs)

## SpecialMode

Defines special combat modes that restrict or alter player actions and movement in response to specific mechanic effects. The numbers are not free to choose: BossModReborn hands its own AIHints.SpecialMode across the IPC boundary as a plain int, which BossModUpdater casts straight into this enum, so every member has to sit on the same ordinal as its counterpart there. (1× bestätigt)

[BossModEnums.cs](../../RotationSolver/Engine/Data/BossModEnums.cs)

## StateCommandType

The state of the plugin. (1× bestätigt)

[RSCommandType.cs](../../RotationSolver/Engine/Data/RSCommandType.cs)

## StateCommandTypeExtensions

CN DTR strings. (1× bestätigt)

[RSCommandType.cs](../../RotationSolver/Engine/Data/RSCommandType.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| CNString(StateCommandType) | Returns the Chinese name of the states Off, Auto and Manual, for any other its English name. Nothing in the plugin calls it. | beschrieben |

## StatusCategory

The category of the status. (1× bestätigt)

[StatusCategory.cs](../../RotationSolver/Engine/Data/StatusCategory.cs)

## StatusTexture

Wraps a status of the game's sheet for display as an icon with name, id and description. Nothing in the plugin creates one. (beschrieben)

[StatusTexture.cs](../../RotationSolver/Engine/Data/StatusTexture.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Description | = \_status.Description.ToString() ?? string.Empty | abgeleitet |
| IconID | = \_status.Icon | abgeleitet |
| ID | = (StatusID)\_status.RowId | abgeleitet |
| Name | = $"{\_status.Name} ({\_status.RowId})" | abgeleitet |
| StatusTexture(StatusID) | Creates the display entry for a status given by its named id. | beschrieben |
| StatusTexture(uint) | Creates the display entry for a status given by its row number; an unknown row throws. | beschrieben |

## TargetHostileType

Hostile target. (1× bestätigt)

[TargetHostileType.cs](../../RotationSolver/Engine/Data/TargetHostileType.cs)

## TargetingType

The type of targeting. (1× bestätigt)

[TargetType.cs](../../RotationSolver/Engine/Data/TargetType.cs)

## TerritoryInfo

Represents detailed information about a specific territory, including its name, identifier, and various attributes such as PvP status and content finder details. (1× bestätigt)

[TerritoryInfo.Content.cs](../../RotationSolver/Engine/Data/TerritoryInfo.Content.cs) · [TerritoryInfo.Difficulty.cs](../../RotationSolver/Engine/Data/TerritoryInfo.Difficulty.cs) · [TerritoryInfo.cs](../../RotationSolver/Engine/Data/TerritoryInfo.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AsksForTheRunningTier() | True when the duty requires at least the item level of the running Savage tier and belongs to a duty finder group with high-end fights, or is a variant or criterion dungeon. False outside duties. | beschrieben |
| ContentOf(TerritoryType) | A807: the territory's ContentFinderCondition - the one its own row names, else the first that names the territory. | 1× bestätigt |
| HardToday() | The lowest item level asked by a flagged fight that syncs none - the running Savage tier - and the duty finder groups a flagged fight stands in: this expansion's Savage raids and high-end trials. | 1× bestätigt |
| IsCriterionDungeon() | True for a criterion dungeon: of the variant and criterion finder's entries, the ones that ask for a tank and a healer. Variant dungeons take one to four players of any role. | beschrieben |
| IsHardForNow | Tells whether the content is hard with today's gear: the game's high-end flag, or content that requires at least the running Savage tier's item level and is in a duty finder group with flagged fights or is a variant or criterion dungeon … | beschrieben |
| TerritoryInfo(TerritoryType) | Represents detailed information about a specific game territory. Contains attributes such as the territory's name, unique identifier, PvP status, content finder details, and whether it is classified as a high-end duty. | 1× bestätigt |

## TinctureUseType

Where to use tinctures. (1× bestätigt)

[TinctureUseType.cs](../../RotationSolver/Engine/Data/TinctureUseType.cs)

## UiString

Keys of the window texts: each member carries its English text in a Description attribute, which GetDescription returns translated by member name. (beschrieben)

[UiString.cs](../../RotationSolver/Engine/Data/UiString.cs)

## UsageHint

The usage tips the main window shows among its notices; each member carries its English text in a Description attribute. (beschrieben)

[UsageHint.cs](../../RotationSolver/Engine/Data/UsageHint.cs)

## Vector2Int

Represents a 2D vector with integer components. (1× bestätigt)

[Vector2Int.cs](../../RotationSolver/Engine/Data/Vector2Int.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Vector2Int(int, int) | Initializes a new instance of the Vector2Int struct. | 1× bestätigt |
| WithX(int) | Creates a new instance of Vector2Int with a modified X component. A new Vector2Int instance. | 1× bestätigt |
| WithY(int) | Creates a new instance of Vector2Int with a modified Y component. A new Vector2Int instance. | 1× bestätigt |

## VfxNewData

Represents new VFX data. (1× bestätigt)

[VfxNewData.cs](../../RotationSolver/Engine/Data/VfxNewData.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| TimeDuration | Gets the duration since the VFX data was created. | 1× bestätigt |
| ToString() | Returns a string that represents the current object. A string that represents the current object. | 1× bestätigt |
| VfxNewData(ulong, string, float) | Initializes a new instance of the VfxNewData struct. | 1× bestätigt |
