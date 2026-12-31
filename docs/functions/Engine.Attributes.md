# Engine.Attributes

<!-- Written by function_docs.py; changes here are overwritten. -->

Attribute an Rotationen, Einstellungen und Aktionen, die Fenster und Auswahl lesen.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

## AllowTransparencyAttribute

Marks a colour setting that may keep its alpha value; without it the colour is made opaque when validated. (beschrieben)

[ConfigAttributes.cs](../../RotationSolver/Engine/Attributes/ConfigAttributes.cs)

## AssemblyLinkAttribute

An attribute to add the help and support link. (1× bestätigt)

[AssemblyLinkAttribute.cs](../../RotationSolver/Engine/Attributes/AssemblyLinkAttribute.cs)

## ConditionBoolAttribute

Marks a bool settings field for which a source generator builds a ConditionBoolean property with that default. (beschrieben)

[UIAttributes.cs](../../RotationSolver/Engine/Attributes/UIAttributes.cs)

## ConfigNodeAttribute

Declares one node of the settings file on the settings class: its lowercase key, its version for migrations and the retired setting names that must not be used again. (beschrieben)

[ConfigAttributes.cs](../../RotationSolver/Engine/Attributes/ConfigAttributes.cs)

## ConfigUnitType

The config unit type. (1× bestätigt)

[RangeAttribute.cs](../../RotationSolver/Engine/Attributes/RangeAttribute.cs)

## DutyTerritoryAttribute

Marks a duty rotation class with the ids of the territories it is for; RotationUpdater reads them to pick the rotation of the current duty. (beschrieben)

[DutyTerritoryAttribute.cs](../../RotationSolver/Engine/Attributes/DutyTerritoryAttribute.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| TerritoryIds | The terriotry ids. | 1× bestätigt |

## ExtraRotationAttribute

Tag for rotations that are 3rd party (Extra). (1× bestätigt)

[ExtraRotationAttribute.cs](../../RotationSolver/Engine/Attributes/ExtraRotationAttribute.cs)

## FormerKeysAttribute

Lists earlier names of a setting, so that values stored or addressed under them are still found. (beschrieben)

[ConfigAttributes.cs](../../RotationSolver/Engine/Attributes/ConfigAttributes.cs)

## IDAttribute

Carries the game's action id on a generated duty action property; duty rotations find their actions by it. (beschrieben)

[IDAttribute.cs](../../RotationSolver/Engine/Attributes/IDAttribute.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| ID | = id | abgeleitet |

## JobChoiceConfigAttribute

Marks a settings field that keeps a table of choices per job; a source generator builds the property and its per-job tables. (beschrieben)

[UIAttributes.cs](../../RotationSolver/Engine/Attributes/UIAttributes.cs)

## JobConfigAttribute

Marks a settings field that is kept per job; a source generator builds the property and its per-job values. (beschrieben)

[UIAttributes.cs](../../RotationSolver/Engine/Attributes/UIAttributes.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| JobConfigAttribute() | Does nothing. | abgeleitet |

## JobFilterType

Names the group of jobs a setting is shown for. NoJob hides it from every job, None shows it to all; Sleep covers healers, casters and melee, whose actions can stop an enemy's cast. (beschrieben)

[UIAttributes.cs](../../RotationSolver/Engine/Attributes/UIAttributes.cs)

## JobsAttribute

Names the jobs a rotation class is for; the first one is the rotation's job. (beschrieben)

[JobsAttribute.cs](../../RotationSolver/Engine/Attributes/JobsAttribute.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Jobs | = jobs | abgeleitet |

## LocalizedNamesAttribute

Marks an enum whose member names themselves are collected as texts to translate. (beschrieben)

[LocalizationAttributes.cs](../../RotationSolver/Engine/Attributes/LocalizationAttributes.cs)

## NodeAttribute

Assigns a setting to the node of the settings file it is stored under. A public settable property without it fails the schema unless marked otherwise. (beschrieben)

[ConfigAttributes.cs](../../RotationSolver/Engine/Attributes/ConfigAttributes.cs)

## NotLocalizedAttribute

Excludes a field from the texts to translate; its description is shown in English. (beschrieben)

[LocalizationAttributes.cs](../../RotationSolver/Engine/Attributes/LocalizationAttributes.cs)

## NotSettingAttribute

Marks a property of the settings class that the settings schema leaves out. (beschrieben)

[ConfigAttributes.cs](../../RotationSolver/Engine/Attributes/ConfigAttributes.cs)

## RangeAttribute

The range of the configs. (1× bestätigt)

[RangeAttribute.cs](../../RotationSolver/Engine/Attributes/RangeAttribute.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| MaxValue | Max Value | 1× bestätigt |
| MinValue | Min Value | 1× bestätigt |
| Speed | Speed | 1× bestätigt |
| UnitType | The unit type. | 1× bestätigt |

## RotationAttribute

Your custom rotation attribute. (1× bestätigt)

[RotationAttribute.cs](../../RotationSolver/Engine/Attributes/RotationAttribute.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Name | The name of this rotation. | 1× bestätigt |
| Type | The type of this rotation. | 1× bestätigt |

## RotationConfigAttribute

Makes a rotation's property an option in the settings window: its game mode, name, tooltip, parent option with the value that shows it, phantom job, and whether choices are shown as segments. (beschrieben)

[RotationConfigAttribute.cs](../../RotationSolver/Engine/Attributes/RotationConfigAttribute.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Type | The type of this config. | 1× bestätigt |

## RotationDescAttribute

Names the actions and an optional text behind a macro command. The command comes from the attribute with a DescType on the base method; tagged with actions only, a method inherits it by merging. On a rotation class it has no type, so the merge drops it: it does not mean Burst. (beschrieben)

[RotationDescAttribute.cs](../../RotationSolver/Engine/Attributes/RotationDescAttribute.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| IconID | The game icon of the description's kind in the job page: burst, healing, defence, movement or speed, and a general one for the rest. | beschrieben |
| IsOnCommand | True while the special command that belongs to this description's kind is running, such as burst or area healing. | beschrieben |
| Merge(IEnumerable\<RotationDescAttribute?\>) | Groups descriptions by kind, in the order of the kinds, leaving out nulls. | beschrieben |
| MergeToOne(IEnumerable\<RotationDescAttribute\>) | Joins several descriptions into one: the last text and kind given, and every action once. Null when none names a kind. | beschrieben |
| RotationDescAttribute() | Does nothing. | abgeleitet |
| RotationDescAttribute(ActionID\[\]) | Constructor | 1× bestätigt |
| RotationDescAttribute(DescType) | Type = descType; | abgeleitet |
| RotationDescAttribute(string, ActionID\[\]) | Constructor | 1× bestätigt |

## SourceCodeAttribute

The attribute for the rotation's source code link. (1× bestätigt)

[SourceCodeAttribute.cs](../../RotationSolver/Engine/Attributes/SourceCodeAttribute.cs)

## UIAttribute

The attribute for the UI configs. Initializes a new instance of the UIAttribute class. (1× bestätigt)

[UIAttributes.cs](../../RotationSolver/Engine/Attributes/UIAttributes.cs)
