# UI.Windows

<!-- Written by function_docs.py; changes here are overwritten. -->

Alle übrigen Fenster: nächste Aktion, Steuerung, Zeitleiste, Bestiarium, Overlay.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

## ActionTimelineWindow

Overlay window that scrolls the player's recent actions along a time axis: a lane for GCDs with cast bars, an optional one for oGCDs, and dots for auto-attacks. Reads its items from ActionTimelineManager. (beschrieben)

[ActionTimelineWindow.cs](../../RotationSolver/UI/Windows/ActionTimelineWindow.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| ActionTimelineWindow() | Creates the window with its first-use size and position, without title bar, pinning, click-through or closing by Escape. | beschrieben |
| AxisLabel(int) | = seconds \< \_axisLabels.Length ? \_axisLabels\[seconds\] ??= $"-{seconds}s" : $"-{seconds}s" | abgeleitet |
| Contains(Vector2, Vector2, Vector2) | True if the point lies in the rectangle from min to max, edges included. | beschrieben |
| Describe(TimelineItem) | Returns the details line of an action: its kind plus cast time, recast and animation lock in seconds where present; for a cancelled cast only after how many seconds it ended. | beschrieben |
| Draw() | Draws lanes, axis, actions, the now line and the tooltip of the hovered action, plus the button bar while the window is hovered. Also measures the height and minimum width that PreDraw enforces in the next frame. | beschrieben |
| DrawAutoAttack(ImDrawListPtr, TimelineItem, in Axis, float, out Vector2, out Vector2) | Draws an auto-attack as a dot at height y and returns a hover rectangle twice as large as the dot; false if it lies outside the axis. | beschrieben |
| DrawAxis(ImDrawListPtr, in Axis, float, float, float, float) | Draws vertical lines and labels in seconds before now, at the smallest step from AxisSteps whose labels do not overlap; a label cut off at the left edge is omitted. | beschrieben |
| DrawEmpty(ImDrawListPtr, in Axis, float, float) | Writes the hint that actions will show up here, centered left of the now line; nothing if it does not fit. | beschrieben |
| DrawFuture(ImDrawListPtr, in Axis, float, float) | Dims the part of a lane right of the now line, over the actions already drawn there; nothing if now is at the right edge. | beschrieben |
| DrawGcd(ImDrawListPtr, TimelineItem, in Axis, float, float, out Vector2, out Vector2) | Draws a GCD as a block from start to end, at least as wide as high, with cast part, animation lock line and icon, colored by whether it is casting, cancelled or finished. Returns false if it lies outside the axis. | beschrieben |
| DrawIcon(ImDrawListPtr, TimelineItem, Vector2, float, float) | Draws the action's icon as a square with outline, or an empty slot if it has no icon or the texture is not available yet. | beschrieben |
| DrawLaneTrack(ImDrawListPtr, in Axis, float, float) | Draws the background of a lane over the full width. | beschrieben |
| DrawLock(ImDrawListPtr, TimelineItem, in Axis, float, float) | Draws the animation lock as a thin line that begins where the cast ends; nothing for a cancelled action or one without a lock. | beschrieben |
| DrawNowLine(ImDrawListPtr, in Axis, float, float, float) | Draws the vertical line at the present moment with a dot on top and the label "now", which is kept inside the right edge. | beschrieben |
| DrawOgcd(ImDrawListPtr, TimelineItem, in Axis, float, float, out Vector2, out Vector2) | Draws an oGCD as an icon with its animation lock as a line below; the returned rectangle spans the longer of the two. Returns false if it lies outside the axis. | beschrieben |
| DrawPill(Vector2) | Draws the button bar at the top right: lock or unlock the timeline, open the Windows settings page, or hide the timeline, which turns its setting off. Locking and hiding are saved at once. | beschrieben |
| DrawTooltip(TimelineItem, DateTime) | Writes an action's tooltip: name, details, and either that it is being cast or how many seconds ago it started. | beschrieben |
| EmptyText | = Loc.Text("Actions show up here as you use them.") | abgeleitet |
| FillFrom(ImDrawListPtr, Vector2, Vector2, float, Vector4, float) | Fills a block from its left edge to the given x, rounding the right corners only when the fill nearly reaches the block's end; nothing if the end is left of the block. | beschrieben |
| LockedActions | = \_lockedActionsPerLanguage.Value | abgeleitet |
| PostDraw() | Undoes the color, theme and scale that PreDraw pushed. | beschrieben |
| PreDraw() | Applies the window's own scale, theme and background, blocks moving and resizing while the timeline is locked, and fixes the height to the content measured in the last frame. | beschrieben |
| Skip(out Vector2, out Vector2) | Stands in for the draw methods of an item kind that is switched off: draws nothing, returns an empty rectangle and false. | beschrieben |
| UnlockedActions | = \_unlockedActionsPerLanguage.Value | abgeleitet |

## ActionTimelineWindow.Axis

The time scale of one frame: maps times and durations in seconds to screen pixels, with the horizontal position of now and the left and right edges. (beschrieben)

[ActionTimelineWindow.cs](../../RotationSolver/UI/Windows/ActionTimelineWindow.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Width(float) | = seconds \* SecondWidth | abgeleitet |
| X(DateTime) | = NowX + ((float)(time - Now).TotalSeconds \* SecondWidth) | abgeleitet |

## CarnivaleSetWindow

A627 (concept 22, "Satz je Stufe aus den Stufenführern"): while the Masked Carnivale briefing is open and a Blue Mage rotation runs, the spells Blue Academy's guide names for the chosen stage, and a button that puts them into the active set. Nothing changes without the click. (1× bestätigt)

[CarnivaleSetWindow.cs](../../RotationSolver/UI/Windows/CarnivaleSetWindow.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| CarnivaleSetWindow() | Creates the Masked Carnivale window under its fixed title; it opens and closes with DrawConditions, asked by RecommendationWindow. | beschrieben |
| DrawConditions() | = Svc.ClientState.IsLoggedIn && DataCenter.CurrentRotation is BlueMageRotation && BlueMageRotation.CarnivaleStage \> 0 | abgeleitet |
| DrawContent() | Draws the Masked Carnivale window: arrows to change the stage, the guide's spells for it with whether each is in the set, would be added or is not learned, whether it is required and what it replaces, then the Apply button and its status. | beschrieben |

## ChangelogData

Holds the update notes and credits read from the plugin's embedded JSON files, with versions and icon names already parsed; shown by UpdateNotesWindow. (beschrieben)

[ChangelogData.cs](../../RotationSolver/UI/Windows/ChangelogData.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| ChangelogData(ChangelogFile, CreditsFile) | Stores the two parsed files; only Load and Empty create instances. | **verlässlich** |
| Load() | Reads update notes and credits from the embedded resources and resolves versions and icons; a missing or unreadable file counts as empty. | beschrieben |
| ParseIcon(string?) | = !string.IsNullOrWhiteSpace(name) && Enum.TryParse\<FontAwesomeIcon\>(name, true, out var icon) ? icon : FontAwesomeIcon.None | abgeleitet |
| ParseVersion(string?) | Parses a version text, a leading v allowed; null if it is empty or not a version number. | beschrieben |
| Read\`1(string) | Reads an embedded JSON resource of the plugin into the given type; logs a warning and returns null if it is missing or broken. | beschrieben |

## ChangelogEntry

The notes of one plugin version: version, title, date as text, optional message and sections. ParsedVersion is filled after loading and is null if the version text is no number. (beschrieben)

[ChangelogData.cs](../../RotationSolver/UI/Windows/ChangelogData.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| DisplayVersion | = Version.Length \> 0 && char.IsDigit(Version\[0\]) ? $"v{Version}" : Version | abgeleitet |

## ChangelogFile

Mirrors the embedded changelog.json: a tagline and the list of versions with their notes. (beschrieben)

[ChangelogData.cs](../../RotationSolver/UI/Windows/ChangelogData.cs)

## ChangelogSection

A headed group of bullet points in the notes of one version; the icon name from the file is resolved into ResolvedIcon after loading. (beschrieben)

[ChangelogData.cs](../../RotationSolver/UI/Windows/ChangelogData.cs)

## CreditCategory

A named group of contributors in the credits; the icon name from the file is resolved into ResolvedIcon after loading. (beschrieben)

[ChangelogData.cs](../../RotationSolver/UI/Windows/ChangelogData.cs)

## CreditEntry

One line of the credits: name, role and an optional link. (beschrieben)

[ChangelogData.cs](../../RotationSolver/UI/Windows/ChangelogData.cs)

## CreditsFile

Mirrors the embedded credits.json: the list of credit categories. (beschrieben)

[ChangelogData.cs](../../RotationSolver/UI/Windows/ChangelogData.cs)

## CrucibleCampWindow

K10 and K14 of the Crucible (concept 21, A564, A631): while a campsite is open and the beastmaster rotation runs, whom RSR selects to rest and why, and at the last campsite before the final fight whom to rest for it, with a button that selects them; while a familiar is to be fed, whom the feed is meant for. Resting and feeding stay the player's clicks. (1× bestätigt)

[CrucibleCampWindow.cs](../../RotationSolver/UI/Windows/CrucibleCampWindow.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| CrucibleCampWindow() | Creates the Crucible campsite window under its fixed title; it opens and closes with DrawConditions, asked by RecommendationWindow. | beschrieben |
| DrawConditions() | True while the player is logged in with a Beastmaster rotation and either a Crucible campsite is open or a familiar is being picked for a feed. | beschrieben |
| DrawContent() | Draws the campsite window. | beschrieben |

## CrucibleRouteWindow

K10 "Weg" of the Crucible (concept 21, A632): between fights on a board and with a fork ahead, each way with where its next fight leaves the player and the final fight's healers, and the way RSR recommends. Walking stays the player's. (1× bestätigt)

[CrucibleRouteWindow.cs](../../RotationSolver/UI/Windows/CrucibleRouteWindow.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| CrucibleRouteWindow() | Creates the Crucible route window under its fixed title; it opens and closes with DrawConditions, asked by RecommendationWindow. | beschrieben |
| DrawConditions() | = Svc.ClientState.IsLoggedIn && DataCenter.CurrentRotation is BeastmasterRotation && BeastmasterRotation.CrucibleRouteHint.Count \> 0 | abgeleitet |
| DrawContent() | Draws one line per way at the next fork of the Crucible board, marked take when recommended, else safe where it counts as safe, with the expected outcome below it. The reason and the basis of the recommendation close the section. | beschrieben |

## CrucibleShopWindow

K10 of the Crucible (concept 21, Laden, A569; feed for the final fight, K14, A631): while a shop on a board is open and the beastmaster rotation runs, what RSR recommends buying, why, what it weighs the protective gear against, a button that buys the list, and the feed for the final fight. Nothing is bought or sold without the click (decision C, A533; A1027). (1× bestätigt)

[CrucibleShopWindow.cs](../../RotationSolver/UI/Windows/CrucibleShopWindow.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| CrucibleShopWindow() | Creates the Crucible shop window under its fixed title; it opens and closes with DrawConditions, asked by RecommendationWindow. | beschrieben |
| DrawConditions() | = Svc.ClientState.IsLoggedIn && DataCenter.CurrentRotation is BeastmasterRotation && BeastmasterRotation.CrucibleShopOpen | abgeleitet |
| DrawContent() | Draws the Crucible shop window: what to buy with price, reason and the tokens left, what to sell first, and the feed for the final fight, which is bought by hand. | beschrieben |

## CrucibleSpoilsWindow

K17 of the Crucible (concept 21, A892): while the spoils of a fight are open and the beastmaster rotation runs, which pieces to take and why. Taking stays the player's click in the game's window. (1× bestätigt)

[CrucibleSpoilsWindow.cs](../../RotationSolver/UI/Windows/CrucibleSpoilsWindow.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| CrucibleSpoilsWindow() | Creates the Crucible spoils window under its fixed title; it opens and closes with DrawConditions, asked by RecommendationWindow. | beschrieben |
| DrawConditions() | = Svc.ClientState.IsLoggedIn && DataCenter.CurrentRotation is BeastmasterRotation && BeastmasterRotation.CrucibleSpoilsOpen | abgeleitet |
| DrawContent() | Draws the Crucible spoils window: every piece left with take or leave and the reason, under the title Take all when every piece is worth it, or a note when nothing is left. | beschrieben |

## CrucibleTeamWindow

Shows, while a Crucible board's team screen is open and the beastmaster rotation runs, the goal of the runs to choose, the recommended team with reasons, and a button that applies it, or Start once the team matches, which starts the board. Nothing changes without a click. (beschrieben)

[CrucibleTeamWindow.cs](../../RotationSolver/UI/Windows/CrucibleTeamWindow.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| CrucibleTeamWindow() | Creates the Crucible team window under its fixed title; it opens and closes with DrawConditions, asked by RecommendationWindow. | beschrieben |
| DrawConditions() | = Svc.ClientState.IsLoggedIn && DataCenter.CurrentRotation is BeastmasterRotation && BeastmasterRotation.CrucibleTeamRecommendation.Count \> 0 | abgeleitet |
| DrawContent() | Draws the Crucible team window: the goals offered on this board, the recommended team with who stays, joins or leaves and why, and one button. | beschrieben |
| Goals | A804: the goals of a run, in the order of CrucibleGoal. | 1× bestätigt |

## CrucibleTreasureWindow

K13 of the Crucible (concept 21, A578): while a treasure on a board is open and the beastmaster rotation runs, the offer RSR recommends, why, and a button that takes it. Nothing is taken without the click. (1× bestätigt)

[CrucibleTreasureWindow.cs](../../RotationSolver/UI/Windows/CrucibleTreasureWindow.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| CrucibleTreasureWindow() | Creates the Crucible treasure window under its fixed title; it opens and closes with DrawConditions, asked by RecommendationWindow. | beschrieben |
| DrawConditions() | = Svc.ClientState.IsLoggedIn && DataCenter.CurrentRotation is BeastmasterRotation && BeastmasterRotation.CrucibleTreasureOpen | abgeleitet |
| DrawContent() | Draws the treasure window: every offer with its verdict, the recommended one first and marked, or a note that nothing is recommended. | beschrieben |

## EasterEggWindow

Hidden window with a game of tic-tac-toe: the player is X and moves first, RSR is O and plays perfectly except in about one game in a thousand. (beschrieben)

[EasterEggWindow.cs](../../RotationSolver/UI/Windows/EasterEggWindow.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AIMove() | Makes RSR's move, the best one or once in a blunder game the worst, and sets result, status and whose turn it is. An error is logged and hands the turn back to the player. | beschrieben |
| CheckWin(Cell\[\], Cell) | True if the given mark fills one of the eight lines. | beschrieben |
| Draw() | Draws the board, the status line and the Reset and Close buttons, and handles the player's click including RSR's answer. A win is saved permanently as TicTacToeWinStar, which the main window's navigation displays. | beschrieben |
| DrawConditions() | = Svc.ClientState.IsLoggedIn | abgeleitet |
| EasterEggWindow() | Creates the window with its first-use size; it can be closed with Escape and its position is not remembered by ImGui. | beschrieben |
| EvaluateTerminal(Cell\[\], int) | Says whether the game is over and its score for O: 10 minus depth for a win, depth minus 10 for a loss, 0 for a draw, so quick wins and late losses score higher. | beschrieben |
| FindBestMoveMinimax() | Returns the index of the free cell with the best outcome for O against perfect play, the first of equals; -1 on a full board. Tries moves on the live board and takes them back. | beschrieben |
| FindWorstMoveMinimax() | Returns the index of the free cell with the worst outcome for O, used for the deliberate mistake; -1 on a full board. Tries moves on the live board and takes them back. | beschrieben |
| IsDraw(Cell\[\]) | True if no cell is empty; it does not look for a winner, so callers must check wins first. | beschrieben |
| Minimax(Cell\[\], bool, int, int, int) | Returns the score of the position for O if both sides play perfectly, positive for a win of O, negative for X, 0 for a draw; searches with alpha-beta pruning and restores the board. | beschrieben |
| OnOpen() | Starts a new game each time the window is opened. | beschrieben |
| RenderCell(Cell) | = c switch { Cell.X =\> "X", Cell.O =\> "O", \_ =\> " ", } | abgeleitet |
| Reset() | Clears the board, gives the player the first move and draws by lot whether RSR makes one deliberate mistake in this game (1 in 1000). | beschrieben |

## EasterEggWindow.Cell

One of Empty, X, O. (abgeleitet)

[EasterEggWindow.cs](../../RotationSolver/UI/Windows/EasterEggWindow.cs)

## FirstStartTutorialWindow.Chapter

One of GettingStarted, Configure, WrapUp. (abgeleitet)

[FirstStartTutorialWindow.cs](../../RotationSolver/UI/Windows/FirstStartTutorialWindow.cs)

## FirstStartTutorialWindow.CommandHelp

A chat command with its explanation, listed on the Macros step. (beschrieben)

[FirstStartTutorialWindow.cs](../../RotationSolver/UI/Windows/FirstStartTutorialWindow.cs)

## FirstStartTutorialWindow.PageLink

A button in a step's header: its label, the settings page it opens and an optional action run after opening. (beschrieben)

[FirstStartTutorialWindow.cs](../../RotationSolver/UI/Windows/FirstStartTutorialWindow.cs)

## FirstStartTutorialWindow.StarterMacro

A ready-made chat macro offered on the Macros step: title, description, icon and its lines, separated by carriage return and line feed. (beschrieben)

[FirstStartTutorialWindow.cs](../../RotationSolver/UI/Windows/FirstStartTutorialWindow.cs)

## FirstStartTutorialWindow.Step

One page of the tour: title, icon, chapter, summary, the method that draws its content and optional links into the settings window. (**verlässlich**)

[FirstStartTutorialWindow.cs](../../RotationSolver/UI/Windows/FirstStartTutorialWindow.cs)

## FirstStartTutorialWindow.Tile

A small info box with icon, title, text and accent color, laid out in a grid by DrawTiles. (beschrieben)

[FirstStartTutorialWindow.cs](../../RotationSolver/UI/Windows/FirstStartTutorialWindow.cs)

## FullControlWindow.SpecialGroup

A titled row group of special-command buttons in the specials pane of the control window. (beschrieben)

[FullControlWindow.cs](../../RotationSolver/UI/Windows/FullControlWindow.cs)

## FullControlWindow.SpecialTile

One button of the specials pane: the special command it sends, its label, fallback icon and colour, and optional readers for the GCD and ability the rotation would use for that command. (beschrieben)

[FullControlWindow.cs](../../RotationSolver/UI/Windows/FullControlWindow.cs)

## FullControlWindow.StateLink

Id and the two tooltips of one link button in the control window's header; index 0 couples Auto with AoE Full, index 1 couples Manual with AoE Cleave. (beschrieben)

[FullControlWindow.cs](../../RotationSolver/UI/Windows/FullControlWindow.cs)

## FullCtrlWindow

Base class for the control window: applies the locked or unlocked background colour and blocks moving and resizing while IsControlWindowLock is on. Its BaseFlags are shared by the info windows. (beschrieben)

[FullCtrlWindow.cs](../../RotationSolver/UI/Windows/FullCtrlWindow.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| PostDrawThemed() | Pops the background colour and border style pushed by PreDrawThemed. | beschrieben |
| PreDrawThemed() | Pushes the background colour for the locked or unlocked state and a zero border, and rebuilds Flags from BaseFlags, adding no-move and no-resize while IsControlWindowLock is on. | beschrieben |

## InterceptedActionWindow

Small info window that shows the action press RSR last intercepted until RSR has pressed that action, or a line saying that none is queued. (beschrieben)

[InterceptedActionWindow.cs](../../RotationSolver/UI/Windows/InterceptedActionWindow.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Draw() | Draws the title and the icon of the intercepted action, which can be clicked to use or queue it, while its command still waits; otherwise a hint that none is queued. First keeps a locked window on screen. | beschrieben |
| InterceptedActionWindow() | : base(nameof(InterceptedActionWindow), BaseFlags) { RespectCloseHotkey = false; } | abgeleitet |
| PostDraw() | Pops the style and font pushed by PreDraw. | beschrieben |
| PreDraw() | Pushes font, background colour and border style and sets the window flags from IsInfoWindowNoInputs and IsInfoWindowNoMove. | **verlässlich** |

## LockedWindow

Concept 03, "Hilfsfenster": a window locked against moving cannot be dragged back once a change of resolution or monitor has left it outside the screen; ImGui keeps only a narrow rim of it in sight. (1× bestätigt)

[LockedWindow.cs](../../RotationSolver/UI/Windows/LockedWindow.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Holds(Vector2, Vector2, Vector2) | Returns whether the point lies inside the rectangle given by its upper-left corner and size, edges included. | beschrieben |
| KeepInSight(bool) | Call inside the window's Begin. Moves a locked window whose middle lies outside the screen fully into it, onto the game's monitor; one the player pushed partly over the edge stays where it is. | 1× bestätigt |

## NextActionWindow

Small info window that shows the next action as a clickable icon under a GCD progress bar, optionally with its hotbar key and, in teaching mode, its target. (beschrieben)

[NextActionWindow.cs](../../RotationSolver/UI/Windows/NextActionWindow.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Draw() | Draws the GCD bar and the next action's icon, whose click uses or queues it, and below them the key and the target hint where their settings ask for them; first keeps a locked window on screen. | beschrieben |
| DrawGcdProgress(float, bool, float) | Draws the elapsed share of the GCD as a bar, with a marker where RSR may press the next action; no marker with the GCD idle or while the player's cast lasts past that point. showTime adds remaining and total seconds below. | beschrieben |
| DrawKeyCap(string) | Draws the key text in a bordered box that looks like a keyboard key. | beschrieben |
| DrawTargetHint(in TargetHint) | Draws the target's name as a pill, coloured by whether it is the player, already targeted or neither. A click makes it the game's target; the pill of the player himself is not clickable. | beschrieben |
| GetTargetHint(IAction?) | Returns the target of the action for the hint under the icon, or null when the action has no target, the target has no name or the figure can no longer be read. | beschrieben |
| KeyCapSize(string) | = ImGui.CalcTextSize(keybind) + (new Vector2(8f, 3f) \* M3.Scale \* 2f) | abgeleitet |
| NextActionWindow() | : base(nameof(NextActionWindow), BaseFlags) { RespectCloseHotkey = false; } | abgeleitet |
| PostDraw() | Pops the background colour, theme and scale pushed by PreDraw. | beschrieben |
| PreDraw() | Pushes the window scale from NextActionWindowScale, the theme and the background colour, and sets the flags from IsInfoWindowNoInputs and IsInfoWindowNoMove. | beschrieben |

## NextActionWindow.TargetHint

Target of the next action as shown under its icon: the figure, its name, and whether it is the player himself or already the game's current target. (beschrieben)

[NextActionWindow.cs](../../RotationSolver/UI/Windows/NextActionWindow.cs)

## OverlayWindow

Invisible full-screen window without inputs that paints the hotbar highlights of the teaching mode over the game. (beschrieben)

[OverlayWindow.cs](../../RotationSolver/UI/Windows/OverlayWindow.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Draw() | Draws every element of HotbarHighlightManager.Elements2D with anti-aliased fill switched off for that time; does nothing without elements or a player, and logs a failing element instead of throwing, which skips the rest of that frame. | beschrieben |
| DrawConditions() | = HotbarHighlightManager.Enable && HotbarHighlightManager.Elements2D.Length \> 0 && Svc.Objects.LocalPlayer != null | abgeleitet |
| OverlayWindow() | Creates the overlay closed, without sounds, fades, inputs or a reaction to the close hotkey. | beschrieben |
| PostDraw() | Pops the window padding pushed by PreDraw. | beschrieben |
| PreDraw() | Removes the window padding and stretches the window over the main viewport. | beschrieben |

## RecommendationWindow

The one frame of RSR's recommendation windows (Crucible team, shop, treasure, spoils, campsite, route; Masked Carnivale set): the scheme of RebornMaterial pushed for the whole window, sections as cards, a recommended line with a chip, reasons and notes in the muted role, actions as Material buttons (concept 03, "Hilfsfenster", A633). Size and type follow the general rules of legibility, not a library's defaults (A654). The window is resizable in both directions. It opens as wide as its texts need - one line up to 75 characters, longer ones broken at 65 - and never gets narrower than 50 characters of a text or than a title, chip or button, so nothing is cut off. Its height is its content's down to the bottom of the screen and follows a change of content or width, until the player drags it shorter; dragged back to the content, it follows again. The widths are measured in characters of the text itself while it is drawn, and applied before the next frame. \`window\_layout\_model.py\` runs this frame in Dear ImGui. A816: the window is never taller than the screen and moves up where it would reach past its bottom; what follows Footer - the action and its status - stands below the scrolled content, always in sight; a List spreads over as many columns as keep the window no taller than wide while every column keeps 50 characters and all fit the screen. It used to size itself with ImGuiWindowFlags.AlwaysAutoResize while the cards wrapped their text at the window's edge, so the content never asked for more width than it had: in Dear ImGui the team window opened 116 px wide, its title cut off, and could not be resized (A654). (1× bestätigt)

[RecommendationWindow.cs](../../RotationSolver/UI/Windows/RecommendationWindow.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Action(string, string, FontAwesomeIcon, bool) | The window's action: a filled Material button. | 1× bestätigt |
| CellSides() | A column's padding on its left and its right. | 1× bestätigt |
| Chip(string, M3Severity) | The verdict of a line in the body's size on the scheme's container role. RebornMaterial's badge sets it in 11 px, below the smallest Axis size the game uses (9.6 pt); the word carries the meaning, the color only repeats it. | 1× bestätigt |
| Choice(string, M3Segment\[\], int) | One of a few choices as Material segmented buttons, the chosen one marked (A804); the index picked this frame, else -1. As wide as its labels need, at most the room left; the window keeps room for all of it. | 1× bestätigt |
| Columns() | A816: the fewest columns that keep the window no taller than wide, as long as every column keeps its 50 characters and all fit the screen; where none does, the most that fit. | 1× bestätigt |
| Draw() | Draws the window's content in a scrolling body with the footer below it, and measures the needed height and widths and the window's place, from which the next frame derives its size and columns. Derived windows fill DrawContent instead. | beschrieben |
| DrawContent() | The window's content, drawn with Section, Line, Note, Title and Action. | 1× bestätigt |
| EndBody() | Closes the scrolled body once, with the height its content needs. | 1× bestätigt |
| EndCell(bool) | Closes a column, noting its height. | 1× bestätigt |
| EndList(bool) | The list's end: its columns' width becomes the window's, its tallest column its height. | 1× bestätigt |
| Extent() | The last item does not wrap: the window keeps room for all of it. | 1× bestätigt |
| Fit() | Size limits and, where due, the size for the coming frame (Dalamud applies both after PreDraw, scaled by the global scale). | 1× bestätigt |
| FollowOccasion() | Opens the window when its condition starts to hold - the next team screen, shop or spoils - and closes it when it ends; one the player closed stays closed for that occasion. | 1× bestätigt |
| Footer() | A816: what is drawn after this - the window's action and its status - stands below the scrolled content, always in sight; without it the whole content scrolls. | 1× bestätigt |
| Gap() | A line-height between two recommendations - the paragraph space of 1 em; a reason stays close to its line. | 1× bestätigt |
| InsetRight() | What lies right of the content: the card's inset, the window padding, a scrollbar when one shows. | 1× bestätigt |
| InsetRightOuter() | What lies right of the content in the outer window: the card's inset and the window padding. | 1× bestätigt |
| Line(string, string?, M3Severity) | One line of the recommendation: an optional chip (success, warning or info), then the text. | 1× bestätigt |
| List(string, int) | A816: a list of count items, spread top to bottom over the columns chosen for the window; call ListScope.Item before each item and dispose the scope after the last. | 1× bestätigt |
| ListWidth(int, float) | The lists' width with this many columns of this width each. | 1× bestätigt |
| NextCell() | The next column of a list: its text wraps at the column's edge. | 1× bestätigt |
| Note(string) | A reason, a basis or a status, in the muted role; right under the line it explains. | **verlässlich** |
| OnClose() | A896: a close by the player goes into the trace, so an upload tells it from a window that never showed. | 1× bestätigt |
| PostDraw() | Pops the theme pushed by PreDraw. | beschrieben |
| PreDraw() | Pushes the compact theme and sets size, position, limits and column count from what the last frame measured. | beschrieben |
| ProjectedWidth(int) | The width the window opens at with this many columns. | 1× bestätigt |
| RecommendationWindow(string) | : base(name, ImGuiWindowFlags.NoCollapse \| ImGuiWindowFlags.NoScrollbar \| ImGuiWindowFlags.NoScrollWithMouse) { RespectCloseHotkey = false; } | abgeleitet |
| Section(string, string, FontAwesomeIcon, string?) | A titled card for one part of the window; dispose it to close the card. | 1× bestätigt |
| Text(string, M3TextStyle) | A text that wraps at the card's or window's edge. The window opens at the text's readable line length and never gets narrower than its shortest readable line ( ReadableText). | 1× bestätigt |
| Title(string) | The window's heading outside a card, in the title size. | 1× bestätigt |
| TitleFont() | The smallest of RebornMaterial's title roles that is larger than the body text. | 1× bestätigt |

## RecommendationWindow.ListScope

A list of the window (A816): Item before each item moves to the next column where due. (1× bestätigt)

[RecommendationWindow.cs](../../RotationSolver/UI/Windows/RecommendationWindow.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Dispose() | = window.EndList(tabled) | abgeleitet |
| Item(int) | Moves to the next column when the item with this index starts one; must be called before each item. Does nothing for the first item or in a list drawn without columns. | beschrieben |

## RecommendationWindow.SectionScope

A card of the window; closing it closes the card and ends its spacing. (1× bestätigt)

[RecommendationWindow.cs](../../RotationSolver/UI/Windows/RecommendationWindow.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Dispose() | Closes the card and ends its spacing state in the window, so later content is laid out as outside a card. | beschrieben |

## StateControlWindow

Compact window with a switch for Auto, Manual and Off; while Manual is on, a tab above it chooses between Cleave and Full AoE. Can be minimised to a small bar. (beschrieben)

[StateControlWindow.ManualAoe.cs](../../RotationSolver/UI/Windows/StateControlWindow.ManualAoe.cs) · [StateControlWindow.cs](../../RotationSolver/UI/Windows/StateControlWindow.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Actions | = \_actionsPerLanguage.Value | abgeleitet |
| AoeOptions | = \_aoeOptionsPerLanguage.Value | abgeleitet |
| BackgroundBlur | { get =\> \_backgroundBlur; set =\> \_backgroundBlur = value; } | abgeleitet |
| Brand | = M3Brand.For("RSR - Autorotation") | abgeleitet |
| CurrentIndex() | = !DataCenter.State ? 2 : DataCenter.IsManual ? 1 : 0 | abgeleitet |
| Draw() | Draws blur, content, window bar and options popup and handles the bar: settings, unpin, end of click-through, close, which also turns the setting off. | **verlässlich** |
| DrawCheck(Vector2, float, uint, float) | Draws a check mark of the given size in pixels around the centre. | beschrieben |
| DrawConditions() | = MajorUpdater.IsValid && base.DrawConditions() | abgeleitet |
| DrawContent() | Draws header and switch and records the minimum width and the height without the AoE tab, which constrain the window in the next frame. | beschrieben |
| DrawHeader(float, float, int) | Draws logo, title and the status text of RSR coloured by the current state, and places the window bar beside them. Returns the width in pixels at which the title fits untruncated. | beschrieben |
| DrawSegmentedButton(float, float, int) | Draws the state switch with its sliding marker and the AoE tab above Manual, and applies clicks on both; the tab reacts only once it is mostly open. Returns the smallest width in pixels that holds the widest labels and the tab. | beschrieben |
| DrawTabChoices(ImDrawListPtr, Vector2, Vector2, float, float, float, int, int) | Draws the Cleave and Full choices with their sliding marker, clipped to the tab and faded in as it opens; painting only, clicks are handled by the caller. | beschrieben |
| DrawTabSurface(ImDrawListPtr, Vector2, Vector2, float, float, uint, uint) | Paints the tab's background and outline, with rounded upper corners and curved transitions into the switch below it. | beschrieben |
| Ease(float) | = t \< 0.5f ? 4f \* t \* t \* t : 1f - (MathF.Pow((-2f \* t) + 2f, 3f) \* 0.5f) | abgeleitet |
| EnterManualAoe(AoEType) | Puts the switch's own AoE choice for Manual in place of "AoE usage", keeps what the player had there and saves both. | beschrieben |
| IsMinimized | = \_fold.IsMinimized | abgeleitet |
| LeaveManualAoe() | Gives "AoE usage" back, unless the player has set it to something else in the meantime, and saves it. | beschrieben |
| ManualAoeIndex() | = Service.Config.StateWindowManualAoEType == AoEType.Full ? 1 : 0 | abgeleitet |
| OnClose() | Restores a minimised window and ends the fold's suppression of the fade animation. | beschrieben |
| OnOpen() | Resets the switch animations, so that the window appears in its final position with the AoE tab already open in Manual. | beschrieben |
| PostDrawThemed() | Pops the fold's style and updates the fade suppression from the fold state; does not call the base class. | beschrieben |
| PreDrawThemed() | Advances the animation of the AoE tab, sets the window flags and limits, and moves the window up by as much as the tab has grown, so the switch itself stays in place on screen. | beschrieben |
| PreOpenCheck() | Opens or closes the window to match ShowStateControlWindow every frame, so nothing but that setting decides whether it is shown. | beschrieben |
| Restore() | \_fold.Restore(); | abgeleitet |
| Segments | = \_segmentsPerLanguage.Value | abgeleitet |
| SetManualAoe(int) | Stores the AoE choice for Manual (0 Cleave, 1 Full) and, while Manual is active, applies it to AoEType at once. | beschrieben |
| SetState(int, int) | Switches RSR to the chosen state and, if it became active, swaps the AoE setting: entering Manual applies the window's own choice, leaving it restores what was set before unless the player changed it meanwhile. | beschrieben |
| StateControlWindow() | Creates the state window with its default size, pinning and click-through allowed and the close hotkey ignored. | beschrieben |
| TabFillet | = 8f \* M3.Scale | abgeleitet |
| TabHeight | = TabSegmentHeight + (TabPadding \* 2f) | abgeleitet |
| TabPadding | = 4f \* M3.Scale | abgeleitet |
| TabSegmentHeight | = M3.FitText(28f, 4f) | abgeleitet |
| Title | = Loc.Text("Autorotation") | abgeleitet |
| UpdateFoldFade(bool) | Turns the window's fade-in and fade-out off while the fold animation is active and back on afterwards; never touches a fade setting it did not change itself. | beschrieben |

## StateControlWindow.AoeOption

One AoE choice of the tab shown in Manual, with its label and tooltip. (beschrieben)

[StateControlWindow.cs](../../RotationSolver/UI/Windows/StateControlWindow.cs)

## StateControlWindow.Segment

One position of the Auto, Manual and Off switch: the state it sets, its label and the colours for its fill, text and status line. (beschrieben)

[StateControlWindow.cs](../../RotationSolver/UI/Windows/StateControlWindow.cs)

## UpdateNotesWindow

Window with the changelog and credits of the running version, opened by itself after an update or by command, and closed with the Got it button. (beschrieben)

[UpdateNotesWindow.cs](../../RotationSolver/UI/Windows/UpdateNotesWindow.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Draw() | Draws the header, the tagline, the tabs for changelog and credits (only if there are credits), the scrolling body and the footer. | beschrieben |
| DrawBody(ChangelogData) | Draws the selected tab in a scrolling area that leaves room for the footer, and jumps to the top once after opening or changing the tab. | beschrieben |
| DrawChangelog(ChangelogFile) | Draws all changelog entries as fold-out cards with a link to the older releases, or an empty state with that link when there are no entries. | beschrieben |
| DrawConditions() | = DataCenter.PlayerAvailable() | abgeleitet |
| DrawCredit(string, CreditEntry) | Draws one contributor with an initial, name and, where room is left, role; an entry with a URL opens it on click. | beschrieben |
| DrawCredits(CreditsFile) | Draws the contributors by category as cards, followed by a thank-you panel that links to the contributors page. | beschrieben |
| DrawEntry(int, ChangelogEntry) | Draws one version as a fold-out card, marked as New if newer than the last seen version, or as Latest if it is the first entry; the body is drawn only while unfolded. | beschrieben |
| DrawEntryBody(ChangelogEntry) | Draws an entry's message, if any, and its sections; the message is not wrapped by the code. | beschrieben |
| DrawFooter() | Draws the centred Got it button, which closes the window. | beschrieben |
| DrawHeader() | Draws the banner with its link buttons and, below it, the plugin's name and version. | beschrieben |
| DrawHeaderActions(float, float) | Draws the link and close buttons at the banner's upper right corner; opens the matching web page or closes the window. | beschrieben |
| DrawIdentity() | Draws logo, name and subtitle and, right-aligned, the version pill and the number of new updates; each pill is left out when there is no room for it. | beschrieben |
| DrawSection(ChangelogSection) | Draws a section's heading, if it has a title, and its items as unwrapped bullets. | beschrieben |
| DrawSectionHeading(string, FontAwesomeIcon) | Draws a section title on a tinted bar with an optional icon, truncated to the bar's width. | beschrieben |
| DrawWhatsNew(string) | Draws the What's New heading with the changelog's tagline beside it, truncated to the free width; an empty tagline is left out. | beschrieben |
| GetBanner() | = Svc.Texture.GetFromManifestResource(typeof(UpdateNotesWindow).Assembly, BannerResource) .TryGetWrap(out var banner, out \_) ? banner : null | abgeleitet |
| Initial(string) | = string.IsNullOrWhiteSpace(name) ? "?" : StringInfo.GetNextTextElement(name.Trim()).ToUpperInvariant() | abgeleitet |
| IsNew(ChangelogEntry) | = \_lastSeen != null && entry.ParsedVersion != null && entry.ParsedVersion \> \_lastSeen | abgeleitet |
| Links | = \_linksPerLanguage.Value | abgeleitet |
| OnClose() | Records the running version as seen, saves the settings if that changed, and releases the header's state. | beschrieben |
| OnOpen() | Loads the notes on first use, marks the entries newer than the last seen version as new, unfolds these and the latest one, and starts at the top of the changelog tab. Without a recorded version nothing counts as new. | beschrieben |
| OpenIfUpdated() | Opens the notes once per session if this version's notes were not seen yet and ChangelogPopup is on. With the tutorial not finished it only marks the version as seen, without opening. | beschrieben |
| OpenLink(string) | Opens the URL in the browser; a failure is logged as a warning and not thrown. | beschrieben |
| PageTabs | = \_pageTabsPerLanguage.Value | abgeleitet |
| PreDrawThemed() | Gives the window its default size, at most nine tenths of the screen, on first use, and centres it on the main viewport each time it appears. | beschrieben |
| UpdateNotesWindow() | Creates the window with its size limits; unlike the plugin's permanent displays it closes with the game's close hotkey. | beschrieben |
