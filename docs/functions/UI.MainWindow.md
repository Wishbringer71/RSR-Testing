# UI.MainWindow

<!-- Written by function_docs.py; changes here are overwritten. -->

Das Hauptfenster und seine Seiten.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

## AutoDutyPlugin

Describes a plugin AutoDuty relies on by its name and repository address; the list on the AutoDuty page is made of these. (beschrieben)

[MainWindow_AutoDuty.cs](../../RotationSolver/UI/MainWindow/MainWindow_AutoDuty.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| IsEnabled | True when an installed plugin with this name or internal name, case ignored, is loaded; scans the plugin list on each read. | beschrieben |
| IsInstalled | True when a plugin with this name or internal name, case ignored, is installed, loaded or not; scans the plugin list on each read. | beschrieben |

## MainWindow.DiagInfo

Holds the plugin version, game version, platform and client language, as the main window puts them into the copied diagnostic information. (beschrieben)

[MainWindow.cs](../../RotationSolver/UI/MainWindow/MainWindow.cs)

## MainWindow.FilterLocation

Holds where a settings filter is shown in the main window: the tab, and the collapsible section in it, both parts null when the tab has no sections. Used to jump from a search result to its page. (beschrieben)

[MainWindow_Search.cs](../../RotationSolver/UI/MainWindow/MainWindow_Search.cs)

## MainWindow.LearnedTab

One tab: its column headers and its rows, built off the draw path. (1× bestätigt)

[MainWindow_Learned.cs](../../RotationSolver/UI/MainWindow/MainWindow_Learned.cs)

## MainWindow.MovementSafetyResult

Holds the outcome of the movement safety check for the debug display: safe, not safe or not applicable, with the reason unless safe. (beschrieben)

[MainWindow_Actions.cs](../../RotationSolver/UI/MainWindow/MainWindow_Actions.cs)

## MainWindow.MovementSafetyStatus

One of Safe, NotSafe, NotApplicable. (abgeleitet)

[MainWindow_Actions.cs](../../RotationSolver/UI/MainWindow/MainWindow_Actions.cs)

## MainWindowTab

Lists the pages of the main window in navigation order, each with the description shown on it. (beschrieben)

[MainWindowTab.cs](../../RotationSolver/UI/MainWindow/MainWindowTab.cs)

## MainWindowTabExtensions

Holds the icon lookup for the main window's tabs. (beschrieben)

[MainWindowTab.cs](../../RotationSolver/UI/MainWindow/MainWindowTab.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Glyph(MainWindowTab) | Returns the navigation icon of a tab; a circle for one without its own. | beschrieben |

## TabSkipAttribute

Marks a MainWindowTab value that stays out of the navigation. (beschrieben)

[MainWindowTab.cs](../../RotationSolver/UI/MainWindow/MainWindowTab.cs)
