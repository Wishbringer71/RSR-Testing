# Configuration.RotationConfig

<!-- Written by function_docs.py; changes here are overwritten. -->

Die Optionen einer Rotation: Typen, Anzeigegrenzen, Speichern je Rotation.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

## IRotationConfig

Represents a single configuration setting for rotation. (beschrieben)

[IRotationConfig.cs](../../RotationSolver/Configuration/RotationConfig/IRotationConfig.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Configs | Gets or sets the collection of sub-configurations associated with this configuration. | beschrieben |
| DefaultValue | Gets the default value for this configuration. | beschrieben |
| DisplayName | Gets the display name of this setting. | beschrieben |
| DoCommand(IRotationConfigSet, string) | Executes a command to update the configuration. true if the command was executed successfully; otherwise, false. | beschrieben |
| Name | Gets the name of this setting. | beschrieben |
| Parent | Gets the parent of this configuration for hierarchical display. | beschrieben |
| Type | Gets the type of this configuration, indicating whether it is for PvP, PvE, or both. | beschrieben |
| Value | Gets or sets the current value of this configuration. | beschrieben |

## IRotationConfigSet

Represents a set of rotation configurations. (beschrieben)

[IRotationConfigSet.cs](../../RotationSolver/Configuration/RotationConfig/IRotationConfigSet.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Configs | Gets the collection of rotation configurations. | **verlässlich** |

## RotationConfigBase

Base class for rotation configuration. (beschrieben)

[RotationConfigBase.Universal.cs](../../RotationSolver/Configuration/RotationConfig/RotationConfigBase.Universal.cs) · [RotationConfigBase.cs](../../RotationSolver/Configuration/RotationConfig/RotationConfigBase.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AppliedValue | The value the rotation runs with, as the enum member name or number text the store also takes. Differs from Value when the stored value is one the rotation cannot take and its default applies. | beschrieben |
| ApplyStoredValue() | SetValue(Value); | abgeleitet |
| ChangeType(string, Type) | Converts the stored text to the option's type; enums by member name or description, numbers with a decimal point in the invariant or the local format. Throws when the text does not fit. | **verlässlich** |
| DisplayName | Gets the display name of the configuration. | beschrieben |
| DoCommand(IRotationConfigSet, string) | Executes a command. true if the command was executed; otherwise, false. | beschrieben |
| FormerValue() | The value under a name this rotation was stored by before; the empty choice is that of the job's own default rotation. | beschrieben |
| GetDutyConfigKey(DutyRotation) | Returns the full type name of the duty rotation, the key its settings are stored under. | beschrieben |
| IsCommandFor(string, string?) | True when the command text starts with exactly this option name, followed by white space or the end; case matters. | beschrieben |
| OwnChoiceKey() | The key this rotation's settings are stored under for the player's job: the choice when it names this rotation, otherwise its full type name, which the window writes when it is chosen. | beschrieben |
| Property | = \_property | abgeleitet |
| ReportUnusableStoredValue(string) | Once per rotation and setting in a session: the stored value names no member of the setting's enum - a value written for another rotation before A1057, or a description upstream has since reworded - so the default applies. | **verlässlich** |
| RotationConfigBase(DutyRotation, PropertyInfo) | Reads name, default and display data of a duty rotation's option from its property and attribute, and applies the value stored under the rotation's present name. The property's value at this moment becomes the default. | beschrieben |
| RotationConfigBase(ICustomRotation, PropertyInfo) | Initializes a new instance of the RotationConfigBase class. | beschrieben |
| RunsInPvP(ICustomRotation) | True when the rotation is for PvP, or is for both and the player is in PvP; a rotation without the attribute counts as PvE. | beschrieben |
| SetValue(string) | Sets the option on the rotation instance from its text, without storing it. An enum text that names no member, or one that cannot be converted, applies the default instead and is logged or traced. | **verlässlich** |
| ToString() | Returns a string that represents the current object. A string that represents the current object. | beschrieben |
| Translated(PropertyInfo, string, string) | An option's text in the language of the window, part naming the attribute's member. | beschrieben |
| TryParseEnum(string, Type, out object?) | The enum member value names: by its member name, which the window stores, or by the text of its DescriptionAttribute, which it stored before (concept 03, "Ein gespeicherter Wert, den die Rotation nicht nehmen kann", A1071). | beschrieben |
| Value | Gets or sets the value of the configuration. | beschrieben |

## RotationConfigBoolean

Represents an on/off option of a rotation. As a command it takes true or false; any other text, or none, flips the value. (beschrieben)

[RotationConfigBoolean.cs](../../RotationSolver/Configuration/RotationConfig/RotationConfigBoolean.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| DoCommand(IRotationConfigSet, string) | Executes a command to update the boolean configuration. true if the command was executed; otherwise, false. | beschrieben |
| RotationConfigBoolean(DutyRotation, PropertyInfo) | Initializes a new instance of the RotationConfigBoolean class. | beschrieben |
| RotationConfigBoolean(ICustomRotation, PropertyInfo) | Initializes a new instance of the RotationConfigBoolean class. | beschrieben |

## RotationConfigCombo

Represents a rotation option with the members of an enum as choices, shown as a list or, on request with two or three choices, as segments. As a command it takes a number or a name; anything else moves to the next choice. (beschrieben)

[RotationConfigCombo.Universal.cs](../../RotationSolver/Configuration/RotationConfig/RotationConfigCombo.Universal.cs) · [RotationConfigCombo.cs](../../RotationSolver/Configuration/RotationConfig/RotationConfigCombo.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| BuildOptions(PropertyInfo) | Builds the shown texts, member names and segments of an enum option; the text is the member's description, else its name. | beschrieben |
| DoCommand(IRotationConfigSet, string) | Executes a command to update the combo box configuration. true if the command was executed; otherwise, false. | beschrieben |
| FindIndex(string?) | Returns the index of the choice with that shown text or member name, matching case; -1 when there is none. | beschrieben |
| MatchesValue(string?, object?) | True when both values are the same text or name the same choice, one by its shown text and the other by its member name. | beschrieben |
| OffersSegments | Few enough choices for a row of buttons, the number upstream allows for IsSegmented. | beschrieben |
| ResolveIndex(string\[\], string\[\], string, string) | Returns the index of the choice a command argument names, by number (wrapped into range) or by shown text or member name, ignoring case. Any other argument gives the choice after the current one; 0 when there are none. | beschrieben |
| RotationConfigCombo(DutyRotation, PropertyInfo) | Initializes a new instance of the RotationConfigCombo class. | beschrieben |
| RotationConfigCombo(ICustomRotation, PropertyInfo) | Initializes a new instance of the RotationConfigCombo class. | beschrieben |
| Shown | The choices as the window shows them, in its language. DisplayValues stays English, because a stored value and a command are recognised by it (concept 18, "Rotationseinstellungen"). A rotation of another assembly shows its own texts. | beschrieben |
| ShownValue | The value the window shows and the parent check reads: the stored one while it names a choice, otherwise the default the rotation runs with (concept 03, "Ein gespeicherter Wert, den die Rotation nicht nehmen kann", A1071). | beschrieben |
| ToString() | Returns a string that represents the current object. A string that represents the current object. | beschrieben |

## RotationConfigComparer

Compares rotation options by name only, so a set of options holds each name once. (beschrieben)

[RotationConfigComparer.cs](../../RotationSolver/Configuration/RotationConfig/RotationConfigComparer.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Equals(IRotationConfig?, IRotationConfig?) | Determines whether the specified IRotationConfig objects are equal. true if the specified IRotationConfig objects are equal; otherwise, false. | beschrieben |
| GetHashCode(IRotationConfig) | Returns a hash code for the specified IRotationConfig. A hash code for the specified IRotationConfig. | beschrieben |

## RotationConfigFloat

Represents a decimal option of a rotation with its range, step and unit; without a range attribute it is a share from 0 to 1. A command value for a percent option is given in percent and clamped to the range. (beschrieben)

[RotationConfigFloat.cs](../../RotationSolver/Configuration/RotationConfig/RotationConfigFloat.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| DoCommand(IRotationConfigSet, string) | Executes a command to update the float configuration. true if the command was executed; otherwise, false. | beschrieben |
| RotationConfigFloat(DutyRotation, PropertyInfo) | Initializes a new instance of the RotationConfigFloat class. | beschrieben |
| RotationConfigFloat(ICustomRotation, PropertyInfo) | Initializes a new instance of the RotationConfigFloat class. | beschrieben |
| TryParseValue(string?, out float) | Reads a decimal number in the invariant format, else in the local one; false for anything that is not a finite number. | beschrieben |

## RotationConfigInt

Represents a whole-number option of a rotation with its range and step, 0 to 10 without a range attribute. A command value is clamped to the range; without a number the command fails. (beschrieben)

[RotationConfigInt.cs](../../RotationSolver/Configuration/RotationConfig/RotationConfigInt.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| DoCommand(IRotationConfigSet, string) | Executes a command to update the integer configuration. true if the command was executed; otherwise, false. | beschrieben |
| RotationConfigInt(DutyRotation, PropertyInfo) | Initializes a new instance of the RotationConfigInt class. | beschrieben |
| RotationConfigInt(ICustomRotation, PropertyInfo) | Initializes a new instance of the RotationConfigInt class. | beschrieben |

## RotationConfigSet

Represents a set of rotation configurations. (beschrieben)

[RotationConfigSet.cs](../../RotationSolver/Configuration/RotationConfig/RotationConfigSet.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| GetEnumerator() | Returns an enumerator that iterates through the collection. An enumerator that can be used to iterate through the collection. | beschrieben |
| IEnumerable.GetEnumerator() | Returns an enumerator that iterates through a collection. An enumerator that can be used to iterate through the collection. | beschrieben |
| RotationConfigSet(DutyRotation) | Initializes a new instance of the RotationConfigSet class. | beschrieben |
| RotationConfigSet(ICustomRotation) | Initializes a new instance of the RotationConfigSet class. | beschrieben |

## RotationConfigString

Represents a text option of a rotation. As a command it takes everything after the name, trimmed; the name alone changes nothing. (beschrieben)

[RotationConfigString.cs](../../RotationSolver/Configuration/RotationConfig/RotationConfigString.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| DoCommand(IRotationConfigSet, string) | Executes a command to update the string configuration. true if the command was executed; otherwise, false. | beschrieben |
| RotationConfigString(DutyRotation, PropertyInfo) | Initializes a new instance of the RotationConfigString class. | beschrieben |
| RotationConfigString(ICustomRotation, PropertyInfo) | Initializes a new instance of the RotationConfigString class. | beschrieben |
