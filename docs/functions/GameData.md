# GameData

<!-- Written by function_docs.py; changes here are overwritten. -->

Hilfsprogramm, das Aktionen, Zustände und Rotationsgerüste aus den Spieldaten erzeugt.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

## GameData:Program

Entry point for the RotationSolver GameData program. (beschrieben)

[Program.Sqpack.cs](../../RotationSolver.GameData/Program.Sqpack.cs) · [Program.cs](../../RotationSolver.GameData/Program.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| FindSolutionRoot(string) | Returns the nearest directory, from the given one upwards, that contains RotationSolver.sln, or null when none does. | beschrieben |
| Main(string\[\]) | Reads the game's sheets, overwrites the generated .resx files under RotationSolver.SourceGenerators/Properties and downloads the opcode list for the last one. | beschrieben |
| ResolveSqpackPath(string\[\]) | The game's sqpack directory, or null when none of the sources names an existing one. | beschrieben |

## GameData:Util

Text helpers of the GameData export: Pascal case identifiers, indentation, XML-safe descriptions, the source of an action property or a name array, and the test whether a class/job category stands for one combat job. (beschrieben)

[Util.cs](../../RotationSolver.GameData/Util.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| ArrayNames(string, string, string, string\[\]) | Generates a property that holds the named members themselves in an array of the given type, built on first use; with an override modifier the base property's items follow them. | beschrieben |
| FirstCharFollowedByUpperCasesOnly() | Matches the run of capitals and digits at the end of a word that follows a capital, wherever in the word that run begins; ToPascalCase turns it into lower case. | beschrieben |
| GetDescName(Lumina.Excel.Sheets.Action) | Gets the description name for an action. The description name of the action. | 1× bestätigt |
| InvalidCharsRgx() | Matches every character that is not an ASCII letter, a digit or an underscore; ToPascalCase deletes the matches. | beschrieben |
| IsSingleJobForCombat(ClassJobCategory) | True when the category's name without spaces is three or six capital letters - a job, or a class with its job - and for row 68 (ACN SMN SCH). Only the form of the name is tested: a crafting or gathering job passes too. | beschrieben |
| LowerCaseNextToNumber() | Matches an ASCII lowercase letter directly behind a digit; ToPascalCase capitalises it. | beschrieben |
| OnlyAscii(string) | Removes non-ASCII characters from the string. The string containing only ASCII characters. | 1× bestätigt |
| SanitizeXmlDescription(string) | Sanitizes a description string to be safe for XML documentation comments. The sanitized description safe for XML comments. | 1× bestätigt |
| Space(string) | Inserts a space before every character that is not a lower-case letter and follows a lower-case one, so before a digit too; a run of capitals stays together. Returns the new string. | beschrieben |
| StartWithLowerCaseChar() | Matches an ASCII lowercase letter at the start of the text; ToPascalCase capitalises it. | beschrieben |
| Table(string) | Indents each line of the string with four spaces. The indented string. | 1× bestätigt |
| ToCode(Lumina.Excel.Sheets.Action, string, string, string, bool) | Generates code for an action. The generated action code. | 1× bestätigt |
| ToPascalCase(string) | Converts the string to PascalCase. The PascalCase string. | 1× bestätigt |
| UpperCaseInside() | Matches the inner capitals of a run of capitals that is followed by a new capitalised word or a digit; ToPascalCase turns them into lower case. | beschrieben |
| WhiteSpace() | Matches the empty position behind each whitespace character, not the whitespace itself, so that ToPascalCase inserts an underscore there as a word break. | beschrieben |
