# Commands

<!-- Written by function_docs.py; changes here are overwritten. -->

Chatbefehle und Ausführung der gewählten Aktion je Frame.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

## CommandTypeExtensions

Gives the display texts of state and special commands in the chosen language, for the server info bar, toasts and windows. (beschrieben)

[CommandTypeExtensions.Names.cs](../../RotationSolver/Commands/CommandTypeExtensions.Names.cs) · [CommandTypeExtensions.cs](../../RotationSolver/Commands/CommandTypeExtensions.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| StateName(StateCommandType) | The names the state and control windows show, so the server bar and the toast say the same word. | 1× bestätigt |
| ToSpecialString(SpecialCommandType) | Returns the short translated label of a special command, as shown with its remaining time; an unknown value gives its enum name. | beschrieben |
| ToStateString(StateCommandType) | Returns the display name of the state; for Auto and Target Only the current targeting type follows in brackets. | beschrieben |
