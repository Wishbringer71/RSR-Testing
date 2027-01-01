# UI.TeachingMode.ElementSpecial

<!-- Written by function_docs.py; changes here are overwritten. -->

Grundlage der gezeichneten Hervorhebung.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

## DrawingHighlightHotbarBase

Base of the elements drawn on the overlay: each registers itself in the plugin's element list on creation and leaves it on disposal, and can be switched off with Enable. (beschrieben)

[DrawingHighlightHotbarBase.cs](../../RotationSolver/UI/TeachingMode/ElementSpecial/DrawingHighlightHotbarBase.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Dispose() | Takes the element out of the plugin's list of drawn elements; further calls do nothing. | beschrieben |
| Dispose(bool) | Marks the element as disposed, once and under a lock, and removes it from the plugin's element list if called from Dispose. | beschrieben |
| DrawingHighlightHotbarBase() | RotationSolverPlugin.\_drawingElements.Add(this); | abgeleitet |
| To2D() | Returns what the element wants drawn at this moment; called through To2DMain only while it is enabled. | beschrieben |
| To2DMain() | = !Enable ? \[\] : To2D() | abgeleitet |
| UpdateOnFrame() | Lets a subclass update its state before its drawings are collected; called only while it is enabled. | beschrieben |
| UpdateOnFrameMain() | Runs the element's per-refresh update if it is enabled; called by HotbarHighlightManager before it collects the drawings. | beschrieben |
