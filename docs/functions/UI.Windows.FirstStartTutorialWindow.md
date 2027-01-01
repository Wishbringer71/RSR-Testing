# UI.Windows.FirstStartTutorialWindow

<!-- Written by function_docs.py; changes here are overwritten. -->

Ein Typ aus UI.Windows.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

## FirstStartTutorialWindow

The guided tour shown on the first start and from the About page: a list of steps on the left, the current page on the right. Its switches and sliders change the real settings, except the practice ones. (beschrieben)

[FirstStartTutorialWindow.cs](../../RotationSolver/UI/Windows/FirstStartTutorialWindow.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| \_steps | = \_stepsPerLanguage.Value | abgeleitet |
| ChapterName(Chapter) | Returns the localized chapter name; every value other than GettingStarted and Configure counts as the wrap-up. | beschrieben |
| Commands | = \_commandsPerLanguage.Value | abgeleitet |
| CopyToClipboard(string, string) | Copies the text to the clipboard and shows the confirmation as a snackbar; a failure is only logged. | beschrieben |
| CurrentState() | Returns the name and color of RSR's current state for the live display, with the targeting rule for Auto and Target Only. Henched shows as Henched, although it runs with Manual on. | beschrieben |
| Draw() | Lays out the window: banner and title, the step list on the left (only numbers if the window is narrow), the page beside it, the footer buttons and snackbar messages. | beschrieben |
| DrawAccentPicker() | Draws the preset accent colors plus a custom choice; picking one changes UiAccentColor at once. | beschrieben |
| DrawActionsStep() | Draws the step on the Actions page: enabling, tuning and intercepting actions. Explanations only, nothing to change here. | beschrieben |
| DrawAdvancedStep() | Draws the step that explains the Basic, Extra and Debug pages; text only. | beschrieben |
| DrawAoECard() | Draws the choice Off, Cleave or Full, which sets AoEType at once, with an explanation of the selected one. | beschrieben |
| DrawAppearance() | Draws the appearance step, whose controls change accent color, text and control size, inline descriptions and tips at once. Its reset button covers only the color and the two sizes. | beschrieben |
| DrawAutoStep() | Draws the step on the Auto page: the AoE choice and switches for when RSR turns itself on and off, all changing the real settings. | beschrieben |
| DrawBullets(ReadOnlySpan\<string\>) | Draws the texts as a bulleted list with slightly wider line spacing. | beschrieben |
| DrawCloseButton(float, float) | Draws the close button inside the given top right corner; pressing it closes the tour. | beschrieben |
| DrawConditions() | = DataCenter.PlayerAvailable() | abgeleitet |
| DrawConnector(ImDrawListPtr, float, float, float, bool) | Draws the vertical line between two step circles, in the primary color if the step it leads to has been reached; nothing if there is no room. | beschrieben |
| DrawCurrentRotation() | Draws a card with the loaded rotation's name, job, mode, patch and the first line of its description, and a button to pick another. Without a rotation it shows a notice instead, worded differently for crafting and gathering jobs. | beschrieben |
| DrawElementScaleRow() | Draws the slider for the size of buttons and other controls (UiElementScale), applied at once and rounded to two decimals. | beschrieben |
| DrawFinishStep() | Draws the last step with links to the settings, the state window, the update notes and the Discord server. | beschrieben |
| DrawFooter() | Draws the bottom row: Skip (not on the last step), progress if there is room, Previous, and Next, which becomes Finish on the last step. Skip and Finish both close the tour. | beschrieben |
| DrawHeader() | Draws the banner image with the close button on it, and logo and title below. | beschrieben |
| DrawIdentity() | Draws logo, title and subtitle of the tour, both texts shortened if the window is too narrow. | beschrieben |
| DrawInfoCard(string, string, FontAwesomeIcon, ReadOnlySpan\<string\>) | Draws a titled card containing the given texts as bullet points. | beschrieben |
| DrawListsStep() | Draws the step that explains the List and Duty pages; text only. | beschrieben |
| DrawMacro(int, StarterMacro) | Draws a card with the macro's lines and a button that copies all of them; lines too long for the card are shortened on screen only. | beschrieben |
| DrawMacrosStep() | Draws the macro step: the starter macros with copy buttons and a list of commands; clicking a command copies it. | beschrieben |
| DrawModes() | Draws the step on RSR's modes: the live state, what Auto, Manual, Target Only and Off do, and the ways to switch, with a button that opens the state window. | beschrieben |
| DrawNote(string) | Draws an info banner with a light bulb and a small gap below; its id comes from the text, so the same note must not appear twice on a page. | beschrieben |
| DrawOverlaysStep() | Draws the step on overlays, with switches for the control, next action and timeline windows, their hiding outside of combat areas, and teaching mode. | **verlässlich** |
| DrawPage(float) | Draws the current step in its scrollable area: header, then the step's own content, faded and slid in for a moment after a change. | beschrieben |
| DrawPracticePopup(in M3RowInfo, string, string, Action) | Adds an imitation of the real settings' right-click menu to a practice row: "Execute" only resets the practice value, "Copy" copies a command that has no effect. | beschrieben |
| DrawPracticeSettings() | Draws a toggle and a slider to practise on, right-click menu included; they change nothing in RSR and are kept only until the plugin is unloaded. | beschrieben |
| DrawProgress(float, float, float, float) | Draws "Step x of y" with an animated progress bar, centered between left and right. | beschrieben |
| DrawRotationStep() | Draws the rotation step: the card of the current rotation and where to tune it. | beschrieben |
| DrawScaleRow(string, string, string, ref float, float, float) | Draws a settings row with a slider for a scale factor in steps of 0.05; returns true if the value changed in this frame. | beschrieben |
| DrawSettingsTour() | Draws the step that explains the settings window, with shortcuts, the practice settings and a warning about the button that resets everything. | beschrieben |
| DrawStepHeader(Step) | Draws a step's icon, chapter, title and summary, plus a button for each linked settings page; a button opens the settings window there and runs the link's extra action. | beschrieben |
| DrawStepNumber(ImDrawListPtr, Vector2, int, Vector4) | Writes a step's number centered on the given point. | beschrieben |
| DrawStepper(float, float, bool) | Draws the clickable list of steps with number or check mark and connecting lines, and scrolls the current one into view after a change. Compact shows only the circles, with the title as tooltip. | beschrieben |
| DrawSwitch(string, string, string, ConditionBoolean) | Draws a settings row with a switch that writes straight into the given setting; saving happens when the tour closes or another change triggers it. | beschrieben |
| DrawTargetingRules() | Draws the configured targeting rules as clickable pills with the active one highlighted; a click makes a rule the active one. An empty list shows a note instead. | beschrieben |
| DrawTargetStep() | Draws the targeting step: the list of hostile targeting rules to pick from and what else the Target page offers. | beschrieben |
| DrawTextScaleRow() | Draws the slider for the text size (UiTextScale), applied at once and rounded to two decimals. | beschrieben |
| DrawTile(in Tile, Vector2, Vector2, float, float) | Paints one tile, box, icon, title and text, at a screen position; it does not move the ImGui cursor. | beschrieben |
| DrawTiles(ReadOnlySpan\<Tile\>, float) | Lays the tiles out in an even grid with as many columns as the minimum width (unscaled) allows, tiles of a row equally high; nothing for an empty list. | beschrieben |
| DrawWelcome() | Draws the welcome step: how RSR works, the plugin's warning and what the tour covers. | beschrieben |
| FirstParagraph(string?, int) | Returns the text up to its first line break, cut with an ellipsis if longer than maxLength characters; empty for null or blank text. | beschrieben |
| FirstStartTutorialWindow() | Creates the window with its size limits and defines the steps of the tour, which are rebuilt when the language changes. | beschrieben |
| FlowSameLine(float, float, float) | Keeps the next item on the current line if its width still fits before the right edge (screen x); otherwise it wraps to a new line. | beschrieben |
| Gap(float) | ImGui.Dummy(new Vector2(0f, dp \* M3.Scale)); | abgeleitet |
| OnClose() | Marks the tour as done, however it was closed, and saves the settings, including those changed during the tour. | beschrieben |
| OnOpen() | Starts the tour at the first step with no step marked as seen. | beschrieben |
| OpenIfFirstStart() | Opens the tour if it has never been closed (TutorialDone is off); checks only on the first call per plugin load, all later calls do nothing. | beschrieben |
| OpenLink(string) | Opens a web address in the default browser; a failure is only logged. | beschrieben |
| PreDrawThemed() | Sets the window's first-use size, at most 90 % of the screen, and centers it on the main viewport each time it appears. | beschrieben |
| Reached(int) | = index == \_stepIndex \|\| \_seen\[index\] | abgeleitet |
| ShowStep(int) | Switches to a step, the index clamped to the valid range: marks it as seen, scrolls the page to the top and restarts the page transition. | beschrieben |
| StarterMacros | = \_starterMacrosPerLanguage.Value | abgeleitet |
| TileHeight(in Tile, float, float) | Returns the height in pixels a tile needs for icon, wrapped title and wrapped text at the given text width; must match the layout of DrawTile. | beschrieben |
| TileIconDiameter | = 36f \* M3.Scale | abgeleitet |
