# GameData

<!-- Written by function_docs.py; changes here are overwritten. -->

Hilfsprogramm, das Aktionen, Zustände und Rotationsgerüste aus den Spieldaten erzeugt.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

## GameData:Program

Entry point for the RotationSolver GameData program. (beschrieben)

[Program.cs](../../RotationSolver.GameData/Program.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| FindSolutionRoot(string) | Returns the nearest directory, from the given one upwards, that contains RotationSolver.sln, or null when none does. | beschrieben |
| Main(string\[\]) | Main method to execute the program. | beschrieben |
| ResolveSqpackPath(string\[\]) | The game's sqpack directory, or null when none of the sources names an existing one. | beschrieben |

## GameData:Util

Text helpers of the GameData export: Pascal case identifiers, indentation, XML-safe descriptions, the source of an action property or a name array, and the test whether a class/job category stands for one combat job. (beschrieben)

[Util.cs](../../RotationSolver.GameData/Util.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| ArrayNames(string, string, string, string\[\]) | Generates a property with an array of names. The generated property code. | beschrieben |
| FirstCharFollowedByUpperCasesOnly() | Matches the run of capitals and digits at the end of a word that follows a capital, wherever in the word that run begins; ToPascalCase turns it into lower case. | beschrieben |
| GetDescName(Lumina.Excel.Sheets.Action) | Gets the description name for an action. The description name of the action. | beschrieben |
| InvalidCharsRgx() | Matches every character that is not an ASCII letter, a digit or an underscore; ToPascalCase deletes the matches. | beschrieben |
| IsSingleJobForCombat(ClassJobCategory) | Determines if the job category represents a single job for combat. True if the job category represents a single job for combat; otherwise, false. | beschrieben |
| LowerCaseNextToNumber() | Matches an ASCII lowercase letter directly behind a digit; ToPascalCase capitalises it. | beschrieben |
| OnlyAscii(string) | Removes non-ASCII characters from the string. The string containing only ASCII characters. | beschrieben |
| SanitizeXmlDescription(string) | Sanitizes a description string to be safe for XML documentation comments. The sanitized description safe for XML comments. | beschrieben |
| Space(string) | Inserts a space before every character that is not a lower-case letter and follows a lower-case one, so before a digit too; a run of capitals stays together. Returns the new string. | beschrieben |
| StartWithLowerCaseChar() | Matches an ASCII lowercase letter at the start of the text; ToPascalCase capitalises it. | beschrieben |
| Table(string) | Indents each line of the string with four spaces. The indented string. | beschrieben |
| ToCode(Lumina.Excel.Sheets.Action, string, string, string, bool) | Generates code for an action. The generated action code. | beschrieben |
| ToPascalCase(string) | Converts the string to PascalCase. The PascalCase string. | beschrieben |
| UpperCaseInside() | Matches the inner capitals of a run of capitals that is followed by a new capitalised word or a digit; ToPascalCase turns them into lower case. | beschrieben |
| WhiteSpace() | Matches the empty position behind each whitespace character, not the whitespace itself, so that ToPascalCase inserts an underscore there as a word break. | beschrieben |
