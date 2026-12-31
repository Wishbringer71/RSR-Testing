# GameData.Getters.Actions

<!-- Written by function_docs.py; changes here are overwritten. -->

Leser der Aktionen und Erzeuger ihrer Einstellungen je Job.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

## GameData:ActionCategoryGetter

Turns the ActionCategory sheet into the enum members of ActionCate for the GameData export. Skips rows whose name is empty, contains non-ASCII characters or yields no identifier; a repeated name gets the row id appended. (beschrieben)

[ActionCategoryGetter.cs](../../RotationSolver.GameData/Getters/Actions/ActionCategoryGetter.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AddToList(ActionCategory) | Determines whether the specified ActionCategory item should be added to the list. True if the item should be added; otherwise, false. | beschrieben |
| BeforeCreating() | Called before creating the list of items. Clears the list of added names. | beschrieben |
| ToCode(ActionCategory) | Converts the specified ActionCategory item to its code representation. The code representation of the item. | beschrieben |

## GameData:ActionDutyRotationGetter

Emits the PvE actions shared by several jobs that are neither role, system nor limit break actions, as members of the generated DutyRotation class. (beschrieben)

[ActionRotationGetters.cs](../../RotationSolver.GameData/Getters/Actions/ActionRotationGetters.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AddToList(Lumina.Excel.Sheets.Action) | Adds the specified action to the list if it meets the criteria. True if the action is added; otherwise, false. | beschrieben |
| IsDutyAction | Gets a value indicating whether the action is a duty action. | beschrieben |

## GameData:ActionGetterBase

Base of the getters that export the Action sheet. Drops nameless and non-ASCII rows, unusable icons and categories and, outside the all-classes category, anything a crafter or gatherer can use; always keeps four fixed ids. Builds unique member names ending in PvE or PvP, recorded in AddedNames, and XML descriptions. (beschrieben)

[ActionGetterBase.cs](../../RotationSolver.GameData/Getters/Actions/ActionGetterBase.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AddToList(Action) | Determines whether the specified action should be added to the list. True if the action should be added; otherwise, false. | beschrieben |
| BeforeCreating() | Called before creating the list of items. | beschrieben |
| GetDesc(Action) | Returns the action's description from the transient sheet as an XML documentation fragment: sanitized, each line wrapped in para tags and prefixed as a doc comment; an empty para element when the action has no row. | beschrieben |
| GetName(Action) | Gets the name of the specified action. The name of the action. | beschrieben |
| IsJobCompatible(ClassJobCategory, string) | Checks if a job is compatible with a class job category. True if compatible; otherwise, false. | beschrieben |
| IsNonCombatJobCompatible(ClassJobCategory, string) | True when the class/job category includes the crafter or gatherer given by its English three-letter abbreviation; false for every other abbreviation, combat jobs included. | beschrieben |

## GameData:ActionIdGetter

Turns the filtered Action sheet into the members of the ActionID enum, each with its Garland Tools link and effect text as XML documentation. (beschrieben)

[ActionIdGetter.cs](../../RotationSolver.GameData/Getters/Actions/ActionIdGetter.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| ToCode(Action) | Converts the specified action to its code representation. The code representation of the action. | beschrieben |

## GameData:ActionMultiRotationGetter

Base for the getters of actions that no single combat job owns; IsADutyAction separates duty actions from role, PvP, system and limit break actions. (beschrieben)

[ActionRotationGetters.cs](../../RotationSolver.GameData/Getters/Actions/ActionRotationGetters.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AddToList(Lumina.Excel.Sheets.Action) | Adds the specified action to the list if it meets the criteria. True if the action is added; otherwise, false. | beschrieben |
| IsADutyAction(Lumina.Excel.Sheets.Action) | Determines whether the specified action is a duty action. True if the action is a duty action; otherwise, false. | beschrieben |

## GameData:ActionRoleRotationGetter

Emits the shared actions that are not duty actions - role actions, multi-job PvP actions and system actions - as members of the generated CustomRotation class. (beschrieben)

[ActionRotationGetters.cs](../../RotationSolver.GameData/Getters/Actions/ActionRotationGetters.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AddToList(Lumina.Excel.Sheets.Action) | Adds the specified action to the list if it meets the criteria. True if the action is added; otherwise, false. | beschrieben |
| IsDutyAction | Gets a value indicating whether the action is a duty action. | beschrieben |

## GameData:ActionRotationGetterBase

Base of the getters that emit actions as lazily created IBaseAction properties of a rotation class instead of enum members; subclasses choose the actions and state through IsDutyAction whether they are duty actions. (beschrieben)

[ActionRotationGetterBase.cs](../../RotationSolver.GameData/Getters/Actions/ActionRotationGetterBase.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| IsDutyAction | Gets a value indicating whether the action is a duty action. | beschrieben |
| ToCode(Lumina.Excel.Sheets.Action) | Converts the specified action item to its code representation. The code representation of the action item. | beschrieben |

## GameData:ActionSingleRotationGetter

Emits the actions belonging to one combat job for its generated rotation class; actions shared by several jobs are left out, except those of the shared Arcanist, Summoner and Scholar category. (beschrieben)

[ActionRotationGetters.cs](../../RotationSolver.GameData/Getters/Actions/ActionRotationGetters.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AddToList(Lumina.Excel.Sheets.Action) | Adds the specified action to the list if it meets the criteria. True if the action is added; otherwise, false. | beschrieben |
| IsDutyAction | Gets a value indicating whether the action is a duty action. | beschrieben |
