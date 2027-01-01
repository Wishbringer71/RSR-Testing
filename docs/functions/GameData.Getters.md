# GameData.Getters

<!-- Written by function_docs.py; changes here are overwritten. -->

Leser je Blatt der Spieldaten.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

## GameData:BNpcNameGetter

Turns the BNpcName sheet into the members of the NPCName enum, named after the singular name; the XML comment holds only the row id. Skips empty, non-ASCII and unusable names; a repeated name gets the row id appended. (beschrieben)

[BNpcNameGetter.cs](../../RotationSolver.GameData/Getters/BNpcNameGetter.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AddToList(BNpcName) | Determines whether the specified BNpcName should be added to the list. True if the BNpcName should be added; otherwise, false. | 1× bestätigt |
| BeforeCreating() | Called before creating the list of items. Clears the added names set. | 1× bestätigt |
| ToCode(BNpcName) | Converts the specified BNpcName to its code representation. The code representation of the BNpcName. | 1× bestätigt |

## GameData:ContentTypeGetter

Turns the ContentType sheet into the members of the TerritoryContentType enum. Skips rows whose name is empty, contains non-ASCII characters or yields no identifier; a repeated name gets the row id appended. (beschrieben)

[ContentTypeGetter.cs](../../RotationSolver.GameData/Getters/ContentTypeGetter.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AddToList(ContentType) | Determines whether the specified item should be added to the list. true if the item should be added; otherwise, false. | 1× bestätigt |
| BeforeCreating() | Clears the names given out so far before the enum of content types is generated again, so that a name counts as a duplicate, and gets its row number appended, only within one run. | beschrieben |
| ToCode(ContentType) | Converts the specified item to code. The generated code for the item. | 1× bestätigt |

## GameData:ExcelRowGetter`1

Base of all GameData exporters: walks one Excel sheet, keeps the rows AddToList accepts and joins their ToCode text with line breaks. GetCode returns an empty string when the sheet is missing and sets Count to the number of rows emitted. (beschrieben)

[ExcelRowGetter.cs](../../RotationSolver.GameData/Getters/ExcelRowGetter.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AddToList(T) | Determines whether the specified item should be added to the list. True if the item should be added; otherwise, false. | 1× bestätigt |
| BeforeCreating() | Called before creating the list of items. | 1× bestätigt |
| GetCode() | Gets the code representation of the filtered items. The code representation of the filtered items. | 1× bestätigt |
| ToCode(T) | Converts the specified item to code. The code representation of the item. | 1× bestätigt |

## GameData:ItemGetter

Emits the items of one item search category (43) and three fixed filter groups as lazily created IBaseItem properties for the generated CustomRotation class and collects their names in AddedNames for the AllItems array. (beschrieben)

[ItemGetter.cs](../../RotationSolver.GameData/Getters/ItemGetter.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AddToList(Item) | Determines whether the specified item should be added to the list. True if the item should be added; otherwise, false. | **verlässlich** |
| BeforeCreating() | Clears the list of added item names before creating the list of items. | 1× bestätigt |
| ToCode(Item) | Converts the specified item to its code representation. The code representation of the item. | 1× bestätigt |

## GameData:RotationGetter

Builds the generated abstract rotation class of one job: namespace, Jobs attribute, job gauge, actions, PvE and PvP limit breaks and traits. (beschrieben)

[RotationGetter.cs](../../RotationSolver.GameData/Getters/RotationGetter.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| CollectPvPLimitBreaks(Lumina.GameData) | Returns every PvP action of the limit break category (15) that has a valid class/job category, for all jobs together; an empty list when the Action sheet is missing. | beschrieben |
| FindPvPLimitBreak() | Returns the first PvP limit break this job can use, from the list given to the constructor or, without one, from a fresh sheet scan; null when the job has none. | beschrieben |
| GetCode() | Generates the rotation code. The generated rotation code. | 1× bestätigt |
| GetDesc(Lumina.Excel.Sheets.Action) | Returns the effect text of the action from the ActionTransient sheet, cleaned and split into XML para elements; an empty para element when there is no text. | beschrieben |
| GetJobGauge() | Returns the source line of the static JobGauge property for the job, or an empty string for Blue Mage and Beastmaster, which get none. | beschrieben |
| GetJobs() | Returns the argument text of the Jobs attribute: the job and, where its parent class is another row, that class too, or ADV when the parent is invalid. Scholar gets no parent. | beschrieben |
| GetLBInRotation(Lumina.Excel.Sheets.Action, int) | Returns the source of a PvE limit break action plus the LimitBreak1, 2 or 3 override (by index) that points to it; an empty string when the action is the default row 0. | beschrieben |
| GetLBInRotationPvP(Lumina.Excel.Sheets.Action?) | Returns the source of the PvP limit break action plus the LimitBreakPvP override that points to it; an empty string when the job has none. | beschrieben |
| GetLBPvE(Lumina.Excel.Sheets.Action, out string) | Returns the property source of a PvE limit break and hands back its member name, the action name in Pascal case with PvE appended; that name is not checked for duplicates. | beschrieben |
| GetLBPvP(Lumina.Excel.Sheets.Action, out string) | Returns the property source of a PvP limit break and hands back its member name, the action name in Pascal case with PvP appended; that name is not checked for duplicates. | beschrieben |
| GetName() | Gets the name of the rotation. The name of the rotation. | 1× bestätigt |
| GetNamespace() | Gets the namespace for this job rotation. The namespace name. | 1× bestätigt |
| IsJobCompatible(ClassJobCategory, ClassJob) | True when the class/job category includes the given combat job, looked up by its English abbreviation; false for base classes, crafters, gatherers and any unknown abbreviation. Beastmaster is read from the sheet column Unknown0. | beschrieben |

## GameData:StatusGetter

Turns the Status sheet into the members of the StatusID enum, documented with link, buff or debuff arrow, jobs and description. Nameless statuses are kept as UnnamedStatus\_\<id\>; named ones need an icon and an ASCII name, and a repeated name gets the row id appended. (beschrieben)

[StatusGetter.cs](../../RotationSolver.GameData/Getters/StatusGetter.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AddToList(Status) | Determines whether the specified status should be added to the list. True if the status should be added; otherwise, false. | 1× bestätigt |
| BeforeCreating() | Called before creating the list of items. Clears the added names set. | 1× bestätigt |
| ToCode(Status) | Converts the specified status to its code representation. The code representation of the status. | 1× bestätigt |

## GameData:TraitRotationGetter

Emits the traits of one job as static IBaseTrait properties for its generated rotation class: those of the job itself, of categories that include it and of its parent class (not for Scholar). Collects their names in AddedNames. (beschrieben)

[TraitRotationGetter.cs](../../RotationSolver.GameData/Getters/TraitRotationGetter.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AddToList(Trait) | Determines whether the specified item should be added to the list. True if the item should be added; otherwise, false. | 1× bestätigt |
| BeforeCreating() | Clears the trait names already given out, AddedNames included, before the list of items is created. | beschrieben |
| GetDesc(Trait) | Returns the trait's text from the TraitTransient sheet, cleaned and split into XML para elements; an empty para element when there is no text. | beschrieben |
| GetDescName(Trait) | Returns the XML documentation title of a trait: a Garland Tools link (trait ids are offset by 50000 there), the jobs in brackets if known, and the row id. | beschrieben |
| ToCode(Trait) | Converts the specified item to code. The code representation of the item. | 1× bestätigt |
| TraitRotationGetter(Lumina.GameData, ClassJob) | Initializes a new instance of the TraitRotationGetter class. | 1× bestätigt |
