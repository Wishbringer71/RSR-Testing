# Engine.Traits

<!-- Written by function_docs.py; changes here are overwritten. -->

Passive Verbesserungen eines Jobs und ihre Stufe.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

## BaseTrait

Represents a base trait with various properties and methods. (**verlässlich**)

[BaseTrait.cs](../../RotationSolver/Engine/Traits/BaseTrait.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| BaseTrait(uint) | Initializes a new instance of the BaseTrait class with the specified trait ID. | 1× bestätigt |
| Description | Returns the trait's name; no separate description text is read. | beschrieben |
| EnoughLevel | Gets a value indicating whether the player has a sufficient level for this trait. | 1× bestätigt |
| Level | Gets the level required for this trait. | 1× bestätigt |

## IBaseTrait

Represents a trait with an ID, level requirements, and texture properties. (1× bestätigt)

[IBaseTrait.cs](../../RotationSolver/Engine/Traits/IBaseTrait.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| ID | Gets the ID of the trait. | 1× bestätigt |
