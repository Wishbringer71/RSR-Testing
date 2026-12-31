# Plugin

<!-- Written by function_docs.py; changes here are overwritten. -->

Einstieg des Plugins: Laden und Entladen, Fenster, Zeichnen, Meldungen.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

## RotationSolverPlugin

Stands for the plugin itself: Dalamud creates, loads and disposes it, and it owns RSR's windows, the IPC functions and the start and stop of every updater. (beschrieben)

[RotationSolverPlugin.Universal.cs](../../RotationSolver/RotationSolverPlugin.Universal.cs) · [RotationSolverPlugin.cs](../../RotationSolver/RotationSolverPlugin.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AnyHostileTargetWithinDistance(float) | Returns whether any hostile target is closer to the player than the given distance in yalms. | beschrieben |
| ChangeUITranslation() | Sets the main window's title with the plugin's full version and registers the chat commands anew, so that both use the current language. | beschrieben |
| ClientState\_TerritoryChanged(uint) | Clears everything recorded for the old area, stores the new territory, writes it to the trace and tells the rotation. With id 0 or an unknown id the records are cleared but the old territory stays set. | beschrieben |
| DisposeAsync() | Shuts the plugin down: stops its watchers, saves settings, window appearance and lists, unhooks every event, and releases IPC and drawing. Waits for the lists to be written; most failures while saving are only logged. | beschrieben |
| DutyState\_DutyCompleted(IDutyStateEventArgs) | Notes the victory at once, then after four or five seconds runs the duty-end macro and switches RSR off if AutoOffWhenDutyCompleted is on. | beschrieben |
| DutyState\_DutyStarted(IDutyStateEventArgs) | Shows the high-end duty warning when a high-end duty starts and the player is a tank or healer. | beschrieben |
| DutyState\_DutyWiped(IDutyStateEventArgs) | Clears all combat records after a wipe; does nothing while the player is not available. | beschrieben |
| FollowOccasions() | Lets each window tied to an occasion - the Crucible's team, shop, camp, route, treasure and spoils, and the Masked Carnivale's spell set - open or close itself by what is happening in the game. Called once per display update. | beschrieben |
| HasOpenWindow() | Returns whether any window of the plugin's window system is open. | beschrieben |
| LoadAsync(CancellationToken) | Loads the settings and the other stored lists, then starts all updaters, watchers and duty hooks on the game's thread and applies the current territory. | **verlässlich** |
| Name | = "Rotation Solver Reborn" | abgeleitet |
| OnActivePluginsChanged(IActivePluginsChangedEventArgs) | Removes the temporary setting overrides another plugin held when that plugin is unloaded. | beschrieben |
| OnDraw() | Draws the plugin's windows each frame and restores minimised ones that were asked for. Draws nothing while the game UI is hidden, and stops shortly after the last window has closed. | beschrieben |
| OnOpenConfigUi() | OpenConfigWindow(); | abgeleitet |
| OpenChangelog() | \_updateNotesWindow?.IsOpen = true; | abgeleitet |
| OpenConfigWindow() | Toggles the main window; a minimised one is restored on the next draw instead. | beschrieben |
| OpenFirstStartTutorial() | Opens the first-start tutorial; does nothing when it is already open. | beschrieben |
| OpenStateControlWindow() | Switches the state control window on in the settings and restores it if it is minimised; does nothing before the windows exist. | beschrieben |
| OpenTicTacToe() | \_easterEggWindow?.IsOpen = true; | abgeleitet |
| RotationSolverPlugin(IDalamudPluginInterface) | Creates RSR's windows, IPC functions and window system and hooks the plugin's drawing and plugin-list events. The settings are loaded and the updaters started later, in LoadAsync. | beschrieben |
| ShowChangelogIfUpdated() | \_updateNotesWindow?.OpenIfUpdated(); | abgeleitet |
| ShowConfigWindow(MainWindowTab?) | Opens the main window, restores it if minimised and, if one is given, switches to a tab. | beschrieben |
| ShowFirstStartTutorialIfNeeded() | \_firstStartTutorialWindow?.OpenIfFirstStart(); | abgeleitet |
| ShowStateControlWindow(bool) | Writes the player's choice for the State window; the window follows its setting (A1597). | 1× bestätigt |
| ToggleStateControlWindow() | Toggles the state control window by its stored setting; a minimised one is restored on the next draw instead. | beschrieben |
| UpdateActionTimeline(bool) | Keeps the action timeline running and its window open while ShowActionTimelineWindow is on, limited by the options for active state and combat. With the option off, the window closes and the recorded actions are discarded. | beschrieben |
| UpdateConfig() | = ConfigStore.Instance?.Update(ImGui.IsAnyItemActive()) | abgeleitet |
| UpdateDisplayWindow() | Opens and closes RSR's helper windows each update by their settings. They need a valid rotation and, with OnlyShowWithHostileOrInDuty, a duty or a hostile within 25 yalms; the windows tied to an occasion decide for themselves. | beschrieben |
