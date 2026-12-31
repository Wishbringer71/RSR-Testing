# UI.Windows.FullControlWindow

<!-- Written by function_docs.py; changes here are overwritten. -->

Ein Typ aus UI.Windows.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

## FullControlWindow

Main control window: state and AoE switches, next actions, GCD progress, burst and targeting chips and, if enabled, buttons for the special commands. Can be minimised to a small bar; its height always follows its content. (beschrieben)

[FullControlWindow.cs](../../RotationSolver/UI/Windows/FullControlWindow.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AoeSegments | = \_aoeSegmentsPerLanguage.Value | abgeleitet |
| AutoLabel() | = DataCenter.IsAutoDuty ? Loc.Text("AutoDuty") : DataCenter.IsTargetOnly ? Loc.Text("Target only") : DataCenter.IsPvPStateEnabled ? "PvP" : Loc.Text("Auto") | abgeleitet |
| BackgroundBlur | { get =\> \_backgroundBlur; set =\> \_backgroundBlur = value; } | abgeleitet |
| BeginPane(Vector2, float, float) | Paints a pane's rounded background, if a height is known from an earlier frame, and opens the ImGui group for its content; must be closed with EndPane. | beschrieben |
| Brand | = M3Brand.For("RSR - Control") | abgeleitet |
| CurrentStateIndex() | = !DataCenter.State ? 2 : DataCenter.IsManual ? 1 : 0 | abgeleitet |
| Draw() | Draws the whole window: keeps a locked one on screen, paints the background blur, content and window bar, and handles the options popup. | beschrieben |
| DrawContent() | Draws the header and the status and specials panes, side by side when the width allows, else stacked, and records the content height and minimum width used to constrain the window in the next frame. | beschrieben |
| DrawHeader(float) | Draws the state switch, the link buttons and the AoE switch and applies clicks on them; also decides how many bar actions fit. Returns the header's smallest usable width and the width it needs with icons, in pixels. | beschrieben |
| DrawIAction(IAction?, float, float, bool) | Draws a clickable action icon that uses or queues the action, with cooldown, seconds and charges if ShowCooldownsAlways is on. Returns its position and size, or defaults when no texture is found. The percent parameter has no effect. | beschrieben |
| DrawLinks(Vector2, float) | Draws the two link buttons between the state and AoE switches (Auto with Full, Manual with Cleave), plus an AOE caption where there is room, and toggles a link on click. | beschrieben |
| DrawModeChips(float) | Draws the burst chip, which toggles AutoBurst and saves it, and the targeting chip, which shows the targeting type in effect and opens the targeting menu. The targeting chip wraps to a second row when the width is too small. | beschrieben |
| DrawSpecials(float) | Draws the special buttons by group at ControlWindowSpecialsScale, with as many columns as fit (one to MaxTileColumns) and buttons stretched to at most one and a half times their size. | beschrieben |
| DrawSpecialTile(in SpecialTile, ICustomRotation?, Vector2) | Draws one special button with its icons, the seconds left while its command runs and a tooltip naming the GCD and ability it would use; a click sends the command as a chat command. The End button is disabled while no special command runs. | beschrieben |
| DrawStatus(float) | Draws the status pane: next GCD and, if different, next ability as clickable icons, the GCD progress bar with time, the mode chips and the status lines. | beschrieben |
| DrawStatusLines(float) | Draws the hostile-target mode in effect, marked as IPC when another plugin overrides it, and the current AutoStatus flags; labels go above the values when the width is too small. | **verlässlich** |
| DrawTargetingMenu() | Draws the popup listing the configured TargetingTypes and applies the chosen one through SetTargetingIndex. No entry is marked while a targeting override or danger alone picks the target. | beschrieben |
| DrawTileIcons(ImDrawListPtr, FontAwesomeIcon, IAction?, IAction?, Vector2, Vector2, Vector4, float) | Draws the action icons of a special button bottom-aligned and centred: GCD and ability, only the one that has a texture, or the fallback glyph in a tinted circle when neither has. | beschrieben |
| DrawWindowBar() | Draws the window's action bar and handles its clicks: toggles the specials pane, opens the settings, unpins, ends click-through, opens the options popup. Closing turns ShowControlWindow off; the pane and the closing are saved at once. | beschrieben |
| EndPane(string, Vector2) | Closes the group opened by BeginPane and returns the pane's height in pixels, which is also stored under the id for the background of the next frame. | beschrieben |
| FullControlWindow() | Creates the control window with pinning and click-through allowed and the close hotkey ignored. | beschrieben |
| HideSpecialsAction | = \_hideSpecialsActionPerLanguage.Value | abgeleitet |
| IsLinked(int) | = index switch { 0 =\> Service.Config.ControlWindowLinkAutoFull, 1 =\> Service.Config.ControlWindowLinkManualCleave, \_ =\> false, } | abgeleitet |
| LinkRowHeight | = M3.FitText(20f, 2f) | abgeleitet |
| Links | = \_linksPerLanguage.Value | abgeleitet |
| NextAbilitySize | = NextAbilityBaseSize \* Service.Config.ControlWindowNextSizeRatio | abgeleitet |
| NextGcdSize | = NextGcdBaseSize \* Service.Config.ControlWindowNextSizeRatio | abgeleitet |
| NextIconsWidth | = NextGcdSize + NextAbilitySize + M3.Space2 | abgeleitet |
| OnClose() | Clears DataCenter.DrawingActions and gives the fade animation back. The minimised state is reset only when ShowControlWindow is off, so a window hidden for another reason comes back minimised. | beschrieben |
| OnOpen() | Sets DataCenter.DrawingActions, so the rotation also computes the preview actions the special buttons show. | beschrieben |
| Overline(string) | Draws a small upper-case caption in the muted text colour. | beschrieben |
| PaneGap | = M3.Space1 | abgeleitet |
| PanePadding | = 6f \* M3.PaddingScale | abgeleitet |
| PostDrawThemed() | Pops the fold's style, updates the fade suppression from the fold state and lets the base class pop its colours. | beschrieben |
| PreDrawThemed() | Sets flags (pinned, click-through), size and size limits for the coming frame: height locked to the content measured last frame, width taken from a pending specials switch. | beschrieben |
| PushSpecialsScale() | = M3.PushWindowScale(Service.Config.ControlWindowSpecialsScale) | abgeleitet |
| SetState(int) | Switches RSR to Auto (0), Manual (1) or Off (any other index). If that state really became active and its link is on, sets AoEType to the linked value and saves. | **verlässlich** |
| SettingsAction | = \_settingsActionPerLanguage.Value | abgeleitet |
| ShowSpecialsAction | = \_showSpecialsActionPerLanguage.Value | abgeleitet |
| SmallSwitchWidth(ReadOnlySpan\<M3Segment\>) | Returns the width in pixels the state and AoE switches need in the small label font without icons, sized for the widest label of both. | beschrieben |
| SpecialAbilitySize | = SpecialAbilityBaseSize \* Service.Config.ControlWindowSpecialsScale | abgeleitet |
| SpecialGcdSize | = SpecialGcdBaseSize \* Service.Config.ControlWindowSpecialsScale | abgeleitet |
| SpecialGroups | = \_specialGroupsPerLanguage.Value | abgeleitet |
| SpecialsWidth(int) | Returns the width in pixels the specials pane needs for the given number of button columns, at the specials scale from the settings. | beschrieben |
| StatusLine(string, string, float, float, bool) | Draws one label and value line, side by side or stacked; a value that does not fit is truncated and shown in full as a tooltip. | beschrieben |
| StatusPaneMinimumWidth() | Returns the narrowest width in pixels at which the status pane still fits its icons, the burst chip and the widest name in the targeting list. | beschrieben |
| StatusPaneWidth() | = MathF.Max(NextIconsWidth, 232f \* M3.Scale) + (PanePadding \* 2f) | abgeleitet |
| TileIconGap | = 3f \* M3.PaddingScale | abgeleitet |
| TileLabelGap | = 4f \* M3.PaddingScale | abgeleitet |
| TilePadding | = new Vector2(4f, 4f) \* M3.PaddingScale | abgeleitet |
| TileSize() | Returns the size in pixels every special button gets: room for a GCD and an ability icon and for the widest label of all groups in the current language. | beschrieben |
| ToggleLink(int) | Toggles the link of Auto with Full (0) or Manual with Cleave (any other index) and saves; a link switched on while its state is active applies the linked AoE type at once. | beschrieben |
| TrackSpecials() | Notices a switch of ShowControlWindowSpecials since the last frame, stores the current width for the layout being left and requests the width last used (or measured) for the new one. | beschrieben |
| UpdateFoldFade(bool) | Turns the window's fade-in and fade-out off while the fold animation is active and back on afterwards; never touches a fade setting it did not change itself. | beschrieben |
| UseOrQueue(IAction?) | Reacts to a click on an action icon. With RSR off, uses the action at once if it is usable, skipping the AoE check and allowing the last charge; with RSR on, queues it as a command action for 5 seconds. Null does nothing. | beschrieben |
