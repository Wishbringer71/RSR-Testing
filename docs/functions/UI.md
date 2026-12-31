# UI

<!-- Written by function_docs.py; changes here are overwritten. -->

Bausteine der Fenster: Symbole, Kopfzeilen, Tooltips, lesbarer Text.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

## ActionContextMenu

Adds an entry to the game's context menu of action windows that enables or disables the action last hovered, and saves the setting; active only with ShowContext and never for crafters and gatherers. (beschrieben)

[ActionContextMenu.cs](../../RotationSolver/UI/ActionContextMenu.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AddActionMenu(IMenuOpenedArgs) | Adds an entry to the context menu of the action window that enables or disables the hovered action in RSR and saves the settings on click. | beschrieben |
| Dispose() | Unhooks the context menu and the hover events and forgets the hovered action; does nothing when not initialized. | beschrieben |
| Init() | Hooks the context menu and the game's hover events; does nothing when already initialized. | beschrieben |
| OnHoveredActionChanged(object?, HoveredAction) | Remembers the hovered action for the context menu entry; cleared when ShowContext is off, no player is there, or the hovered thing is not a plain action or cannot be built. | beschrieben |
| OnHoveredItemChanged(object?, ulong) | Forgets the remembered action as soon as the game reports a hovered item change, so the context menu entry does not appear for it. | beschrieben |

## ActionIcon

Draws RSR actions as clickable icons with an optional cooldown display. (beschrieben)

[ActionIcon.GameCooldown.cs](../../RotationSolver/UI/ActionIcon.GameCooldown.cs) · [ActionIcon.cs](../../RotationSolver/UI/ActionIcon.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Draw(string, IAction?, float, bool, string?) | Draws the action's icon as a button and returns whether it was clicked. A null action gives an empty icon, too low a level a locked look; without a tooltip text the action's name is shown. | beschrieben |
| DrawOnControlWindow(string, IAction?, float) | The icon of the Control window: its cooldown as RebornMaterial draws it, or as the game's hotbars do under "Use the game's cooldown overlay" (concept 03, "Hilfsfenster", A1299). | 1× bestätigt |
| ToM3(ICooldown) | = new M3Cooldown(cooldown.IsCoolingDown, cooldown.RecastTimeOneChargeRaw, cooldown.RecastTimeElapsedRaw, cooldown.CurrentCharges, cooldown.MaxCharges) | abgeleitet |

## CollapsingHeaderGroup

Holds a list of titled sections drawn as expandable cards, of which at most one is open; used by the pages of the main window. (beschrieben)

[CollapsingHeaderGroup.Icons.cs](../../RotationSolver/UI/CollapsingHeaderGroup.Icons.cs) · [CollapsingHeaderGroup.cs](../../RotationSolver/UI/CollapsingHeaderGroup.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AddCollapsingHeader(Func\<string\>, Action) | Adds a section, or replaces the content of the one registered under the same title delegate; throws on null. | beschrieben |
| ClearCollapsingHeader() | Removes all sections and their icons; which position was open is kept. | beschrieben |
| Draw() | Draws every section as an expandable card and the content of the open one, remembering clicks. Sections with an empty title are skipped, and an error in one section is logged without stopping the others. | beschrieben |
| IconOf(string) | Returns the icon registered for a header title in the language shown now; the default icon value when none is registered. | beschrieben |
| OpenHeaderByTitle(string?, bool) | Opens the first section whose current title equals the given one, closing the other; without a match, or with an empty title, nothing changes. | beschrieben |
| SetHeaderIcon(Func\<string\>, FontAwesomeIcon) | \_icons.Add((title, icon)); | abgeleitet |
| SetHeaderIcon(string, FontAwesomeIcon) | For a title that is the same in every language. | 1× bestätigt |

## DiagnosticsWindow

The fork's diagnostic lines, where they can be read during a fight. They used to live only in the configuration window - the AoE store and the last rated hit in the list tab, the potion reason in the action detail behind Debug Mode, the rotation's own status in the rotation tab - and nobody has that window open while fighting. A line that is only visible when the fight is over is a later evaluation, not a decision in the fight; this window shows the same lines while the decision is being made. (1× bestätigt)

[DiagnosticsWindow.cs](../../RotationSolver/UI/DiagnosticsWindow.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| DiagnosticsWindow() | : base("RSR Diagnostics###" + nameof(DiagnosticsWindow), BaseFlags) { RespectCloseHotkey = false; } | abgeleitet |
| Draw() | Draws the live diagnostics: the rotation's own status, the area damage table, the last area heal weighed, held defenses, Walking Dead, withheld movement actions and why each enabled HP potion does not go. | beschrieben |
| PostDraw() | Restores the background color and turns the ShowDiagnosticsWindow setting off when the player closed the window by its button. | beschrieben |
| PreDraw() | Sets the window's background color and its flags from the settings for no mouse input and no moving. | beschrieben |

## ImGuiHelper

Drawing helpers shared by the settings windows: command buttons, macro and event editors, image buttons, action overlays, and context menus with hotkeys. (beschrieben)

[ImGuiHelper.cs](../../RotationSolver/UI/ImGuiHelper.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| CopyCommand(string) | Copies the command to the clipboard and shows a success notice. | beschrieben |
| DeleteHint | = \_deleteHintPerLanguage.Value | abgeleitet |
| DisplayCommandHelp(Enum, string, Func\<Enum, string\>?, bool) | Draws a button with the chat command: a left click runs it, a right click copies it. The help text, if any, follows an arrow beside it, or below it with sameLine off. | beschrieben |
| DisplayEvent(ActionEventInfo) | Draws the editor for the action name of an event and its macro; saves the configuration when the text field is left after an edit. | beschrieben |
| DisplayMacro(MacroInfo) | Draws the editor for a macro number (-1 to 99) and the switch for a shared macro; saves the configuration on change. | **verlässlich** |
| Draw(CombatType) | Draws the names of the content types a rotation is for, PvE and PvP in their colors on one line, or a red notice when it is for neither. | beschrieben |
| DrawActionOverlay(Vector2, float, float) | Draws the game's icon frame over an action icon. percent is the recast done: below 0 another frame, 0 to 1 the recast sweep, 1 the plain frame, above 1 the frame with the sweep of the next charge. Errors are swallowed. | beschrieben |
| DrawHotKeys(string, Action, bool, string\[\]) | Draws one row of a context menu; a click runs the action and closes the menu. The key names go in a second column with showKeys on; a null action draws nothing. | beschrieben |
| DrawHotKeysPopup(string, string, (string name, Action action, string\[\] keys)\[\]) | Draws the context menu opened under the key: the given entries with their hotkeys, then entries to run and to copy the command unless it is empty. | beschrieben |
| ExecuteCommand(string) | \_ = Svc.Commands.ProcessCommand(command); | abgeleitet |
| ExecuteHotKeys(Action, VirtualKey\[\]) | Runs the action once when all its keys come to be held down together; the state is remembered per key combination, so holding them does not repeat it. | beschrieben |
| ExecuteHotKeysPopup(string, string, bool, (Action action, VirtualKey\[\] keys)\[\]) | Gives the item drawn last a tooltip, a right click that opens the popup of that key, and hotkeys, all only while it is hovered. | beschrieben |
| ExecuteHotKeysPopupAt(bool, string, string, bool, (Action action, VirtualKey\[\] keys)\[\]) | While hovered is true, shows the tooltip and hand cursor, opens the popup of that key on a right click, and runs the hotkey actions, those only with the window focused. | beschrieben |
| NoPaddingImageButton(IDalamudTextureWrap, Vector2, Vector2, Vector2, string) | Draws a part of the image, given by texture coordinates from 0 to 1, as a button without padding and shows a hand cursor over it. Returns whether it was clicked; false when the image is null, not loaded or failed to draw. | beschrieben |
| NoPaddingNoColorImageButton(IDalamudTextureWrap, Vector2, string) | Draws the whole image as a button without padding or background color; returns whether it was clicked, false for a null image. | beschrieben |
| NoPaddingNoColorImageButton(IDalamudTextureWrap, Vector2, Vector2, Vector2, string) | Draws a part of the image, given by texture coordinates from 0 to 1, as a button without padding or background color; returns whether it was clicked, false for a null image. | beschrieben |
| PrepareGroup(string, string, Action) | Draws the context menu under the key with the entry to reset to the default value and those to run and copy the command; throws when reset is null. | beschrieben |
| PushOverlayStyle() | Pushes the paddings, spacing and roundings the overlay windows share; the style lasts until the returned object is disposed. | beschrieben |
| ReactPopup(string, bool) | ExecuteHotKeysPopup(key, string.Empty, showHand); | abgeleitet |
| ReactPopupAt(bool, string, bool) | For custom-drawn rows where the hovered area isn't the last ImGui item. | **verlässlich** |
| SelectableButton(string, ImFontPtr?, Vector4?) | Draws a button without a background that is tinted only while hovered or pressed, with an optional font and text color; returns whether it was clicked. | beschrieben |
| SelectableCombo(string, string\[\], ref int, ImFontPtr?, Vector4?) | Draws the current entry as a button: with fewer than three entries a click moves to the next, otherwise it opens a list. Returns true when index changed or an entry was picked, also when an out-of-range index was corrected. | beschrieben |
| TextShade(Vector2, string, float) | Draws white text with a black outline at a screen position in the current window; width is the outline's offset in pixels. | beschrieben |
| ToSymbol(ConfigUnitType) | Returns the suffix shown after a value of that unit, with a leading space except for the multiplier; empty for units without one. | beschrieben |

## ImguiTooltips

Shows tooltips at the mouse in a borderless window of its own; nothing is shown while the ShowTooltips setting is off. (beschrieben)

[ImguiTooltips.cs](../../RotationSolver/UI/ImguiTooltips.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| HoveredTooltip(string?) | Shows the text as a tooltip while the item drawn last is hovered. | beschrieben |
| ShowTooltip(Action?) | Opens the tooltip window at the mouse and lets the callback draw its content; does nothing for a null callback or with ShowTooltips off. | beschrieben |
| ShowTooltip(string?) | Shows the text as a tooltip at the mouse, wrapped at a readable length; nothing for an empty text or with ShowTooltips off. | beschrieben |

## ReadableText

The readable line length of RSR's text, in one place for windows and tooltips (concept 03, "Hilfsfenster", A654): a text of up to LongestSingleLine characters stays on one line, a longer one breaks at LineMeasure, and a window never sets one narrower than ShortestLine. Characters are those of the text itself - its width over its length, paragraph by paragraph - so no character width is assumed. (1× bestätigt)

[ReadableText.cs](../../RotationSolver/UI/ReadableText.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Column(string) | The width, in pixels of the current font, the text takes at its readable line length. | 1× bestätigt |
| Draw(string) | The text, broken at its readable line length from where it starts. The break comes from the text, not from the window's edge, so a window that sizes itself to its content (a tooltip) grows with it instead of shrinking it. | 1× bestätigt |
| Shortest(string) | The width below which the text's lines would get shorter than readable. | 1× bestätigt |
| Widest(string, int, int) | Per paragraph: its whole width up to single characters, else measure of them. | 1× bestätigt |

## SearchableCollection

Holds the controls of all settings in Configs that carry a UI attribute, nested under their parents, and draws them by filter or finds them by text. The main window uses one shared instance. (beschrieben)

[SearchableCollection.cs](../../RotationSolver/UI/SearchableCollection.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| CreateSearchable(PropertyInfo) | Creates the control that fits a setting's type, with special ones for AutoHeal and UiAccentColor. Returns null for a type without a control, and the setting then does not appear in the window. | beschrieben |
| DrawItems(string) | Draws all top-level settings with this filter, grouped by section with dividers between; child settings are drawn by their parents. | beschrieben |
| GetChildren(ISearchable) | Yields the setting itself and then, depth first, all settings nested under it. | beschrieben |
| GetParent(ISearchable) | = searchable.Parent == null ? searchable : GetParent(searchable.Parent) | abgeleitet |
| GetSections(string) | Returns the top-level settings with this filter, grouped and ordered by their section number. Cached per filter; empty for an unknown one. | beschrieben |
| SearchableCollection() | Builds a control for every Configs property with a UI attribute, sorts them stably by Order and hangs each under its parent. Only on/off settings can be parents; with any other or an unknown parent the setting stands at the top level. | beschrieben |
| SearchItems(string) | Finds settings whose name or description contains any word of the text and returns their topmost parents, each once, at most 20, in page order and not by quality of match. Empty for an empty text. | beschrieben |
| Similarity(string, string\[\]) | Scores how well a text matches the search words: 3 for each pair of text word and search word where the text word starts with it, 1 where it only contains it, ignoring case. 0 means no match. | beschrieben |
| SplitQuery(string) | = query.Split(\_splitChar, StringSplitOptions.RemoveEmptyEntries) | abgeleitet |

## SearchPair

Holds one setting of the main window: its UI attribute, with filter, section, order and parent, and the control that draws it. (beschrieben)

[SearchableCollection.cs](../../RotationSolver/UI/SearchableCollection.cs)

## WindowCloseButton

Lets the close button in a window's title bar close it for good. The plugin sets IsOpen from the window's show setting on every framework update (RotationSolverPlugin.UpdateDisplayWindow), so the X closed the window for one frame and the next update opened it again: it could only be closed from the settings. Dalamud sets IsOpen to false for the X, Escape and the gamepad back button while it draws the window, and calls PostDraw after that in the same frame (WindowHost.Draw). The plugin closes windows from the framework update instead, and a closed window is not drawn, so PostDraw never sees that case. The window does not listen to Escape (RespectCloseHotkey is false), and the back button, which has no such switch, is left out here: what remains is the X, and the setting follows it. The other two belong to the game and only have to hit a window that still has the focus (A1597). (1× bestätigt)

[WindowCloseButton.cs](../../RotationSolver/UI/WindowCloseButton.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| TurnOffIfCloseButtonPressed(Window, ConditionBoolean) | Turns the window's show setting off and saves it if the window was just closed while the setting is on, unless the gamepad's right face button is pressed. Must be called from PostDraw. | beschrieben |
