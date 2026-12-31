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

## MainWindow

Is RSR's settings window. This file holds its read-only tabs of the learned tables, one per store, with the value the readers see and its state under the game version; the other tabs stand in the other files of the class. (beschrieben)

[MainWindow.Hints.cs](../../RotationSolver/UI/MainWindow/MainWindow.Hints.cs) · [MainWindow.RotationReset.cs](../../RotationSolver/UI/MainWindow/MainWindow.RotationReset.cs) · [MainWindow.RotationSegments.cs](../../RotationSolver/UI/MainWindow/MainWindow.RotationSegments.cs) · [MainWindow.cs](../../RotationSolver/UI/MainWindow/MainWindow.cs) · [MainWindow_Actions.Groups.cs](../../RotationSolver/UI/MainWindow/MainWindow_Actions.Groups.cs) · [MainWindow_Actions.cs](../../RotationSolver/UI/MainWindow/MainWindow_Actions.cs) · [MainWindow_Auto.cs](../../RotationSolver/UI/MainWindow/MainWindow_Auto.cs) · [MainWindow_AutoDuty.cs](../../RotationSolver/UI/MainWindow/MainWindow_AutoDuty.cs) · [MainWindow_Basic.cs](../../RotationSolver/UI/MainWindow/MainWindow_Basic.cs) · [MainWindow_BeastmasterKinships.cs](../../RotationSolver/UI/MainWindow/MainWindow_BeastmasterKinships.cs) · [MainWindow_Debug.cs](../../RotationSolver/UI/MainWindow/MainWindow_Debug.cs) · [MainWindow_Duty.cs](../../RotationSolver/UI/MainWindow/MainWindow_Duty.cs) · [MainWindow_DutyRotation.cs](../../RotationSolver/UI/MainWindow/MainWindow_DutyRotation.cs) · [MainWindow_Extra.cs](../../RotationSolver/UI/MainWindow/MainWindow_Extra.cs) · [MainWindow_Job.cs](../../RotationSolver/UI/MainWindow/MainWindow_Job.cs) · [MainWindow_Learned.cs](../../RotationSolver/UI/MainWindow/MainWindow_Learned.cs) · [MainWindow_List.cs](../../RotationSolver/UI/MainWindow/MainWindow_List.cs) · [MainWindow_Main.cs](../../RotationSolver/UI/MainWindow/MainWindow_Main.cs) · [MainWindow_Navigation.cs](../../RotationSolver/UI/MainWindow/MainWindow_Navigation.cs) · [MainWindow_Notices.cs](../../RotationSolver/UI/MainWindow/MainWindow_Notices.cs) · [MainWindow_Search.cs](../../RotationSolver/UI/MainWindow/MainWindow_Search.cs) · [MainWindow_Target.cs](../../RotationSolver/UI/MainWindow/MainWindow_Target.cs) · [MainWindow_UI.cs](../../RotationSolver/UI/MainWindow/MainWindow_UI.cs) · [MainWindow_WindowBar.cs](../../RotationSolver/UI/MainWindow/MainWindow_WindowBar.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| \_windowActions | = \_windowActionsPerLanguage.Value | abgeleitet |
| ActionGroupName(string) | The heading of a group of actions in the player's language; Updaters.RotationUpdater.GroupActions keeps the English word as the key the groups are sorted and looked up by. | 1× bestätigt |
| ActionLabel(uint) | Returns an action as "name (id)" in the client's language, or "#id" when the sheet has no name. Names are cached. | beschrieben |
| ActionPopup(string, string, HashSet\<uint\>) | Draws the popup that adds an action to a list: at most 20 matches by name or id among the known actions not yet listed. The clicked one is added to the set, the list is saved and the popup closes. | beschrieben |
| AimedHitTab(string?) | Builds the tab of learned hits aimed at players who are no tank: share of maximum HP unmitigated and under vulnerability, series span in seconds, and the state of the figure in this game version. | beschrieben |
| AllActions | = \_allActions.Value | abgeleitet |
| AllDispelStatus | = \_allDispelStatus.Value | abgeleitet |
| AllRuns | Returns the cell text for a value of the Crucible tables that comes from all runs; a value measured at one rank is labelled by RankRuns instead. | beschrieben |
| AllStatus | = \_allStatus.Value | abgeleitet |
| AreaName(uint) | Returns the place name of a territory id in the client's language, or "?" when there is none. Names are cached. | beschrieben |
| AreaTab(string?) | Builds the tab of learned area hits: per enemy action its share of maximum HP in percent, whether that figure is confirmed in this game version, and the readings behind it. | beschrieben |
| BadStatus | = \_badStatus.Value | abgeleitet |
| BeforeDrawShell() | RefreshPages(true); | abgeleitet |
| BmrIntegrationLabel | = Loc.Text("BMR integration") | abgeleitet |
| BrandHoldSeconds | = (float)RsrIconHoldSeconds | abgeleitet |
| BrandPageId | = nameof(MainWindowTab.About) | abgeleitet |
| BuildDebugHeaderGroup() | Creates the sections of the Debug page with their icons; the two rotation sections are shown only while a rotation is loaded. | beschrieben |
| BuildDiagnosticInfo(out bool) | Builds the diagnostic text: system, versions, settings, job, last action tracer frame and enabled conflicting plugins. Reports whether one of them can cause crashes and, once per name, raises a warning for combo plugins. | beschrieben |
| BuildDutySpecificHeaderGroup() | Creates the sections of the Duty page, one per kind of content, each drawing the settings of its filter. | beschrieben |
| BuildHeaderGroup(Dictionary\<Func\<string\>, Action\>, (UiString Title, FontAwesomeIcon Icon)\[\]) | Creates a section group from the headers and registers an icon for each listed title, looked up in the current language. | beschrieben |
| BuildLearnedTabs() | Builds all tabs of the learned tables window from the current stores, in display order, for the running game version. | beschrieben |
| BuildNavigableTabs() | Returns the tabs of the navigation in enum order, without those marked TabSkip. | beschrieben |
| CenterInSidebar(float, float) | ImGui.SetCursorPosX(ImGui.GetCursorPosX() + MathF.Max(0f, (width - itemWidth) \* 0.5f)); | abgeleitet |
| CheckErrors() | True while there is something to warn about: undismissed system warnings, unless hidden by setting, a Dalamud staging build, or a crafter or gatherer job. The list of crashing plugins it also checks is never filled. | beschrieben |
| CopyAreaSeriesSpan() | = new(OtherConfiguration.AreaSeriesSpan) | abgeleitet |
| CopyHitSeriesGaps() | Returns a copy, taken under the store's lock, of the longest gap in milliseconds between two counted hits of a series on the player, per action. | beschrieben |
| CrucibleCampPoolTab() | K10 of the Crucible (concept 21, Campsite, A667): per board, the whole a campsite rest shares among the player and the familiars resting, the smallest read. | 1× bestätigt |
| CrucibleFamiliarHitsTab() | K16 of the Crucible (concept 21, A711): per fight and familiar, the damage per potency of its Trick and Release hits, summed over the sessions; the horn choice weighs a familiar by it against the others measured in the same fight. | 1× bestätigt |
| CrucibleFamiliarLossTab() | Builds the tab of the HP the familiars lost in the Crucible: per board the most in one run, per fight the most in a single use, and per board each use by size, over all runs and per team rank. | beschrieben |
| CrucibleFamiliarRankTab() | K7 of the Crucible (concept 21, "Leveln", A799): this character's familiars with the true rank the last board's result window showed. | 1× bestätigt |
| CrucibleFamiliarRunsTab() | K7 of the Crucible (concept 21, "Score mit Risiko", Z29, A1062): per board its runs kept, newest first - what Score's odds and Safe win's measured size are counted over. | 1× bestätigt |
| CrucibleFightLoadTab() | K10 of the Crucible (concept 21, Campsite, A661): per fight, the heaviest damage the player took in it, in percent of his maximum HP without his Crucible gear; the fight by its first enemy. | 1× bestätigt |
| CrucibleFightName(uint) | Returns a label for a Crucible fight: its first enemy's name with the fight number, or only the number when the fight is unknown. | beschrieben |
| CrucibleFightNetTab() | K15 of the Crucible (concept 21, A706, A709): per fight, the most the player lost and the deepest he fell below its start, both without his own healing; whether the way ahead is easy rests on them. | 1× bestätigt |
| CrucibleHpPointsTab() | A1011 of the Crucible (concept 21, "Gerade der LP-Punkte"): what a board's result gave for the HP at the end, and the points one more HP brings there - the last shop weighs gear that raises maximum HP by it. | 1× bestätigt |
| CrucibleSpoilsYieldTab() | K13 of the Crucible (concept 21, "Plätze über das Brett", A1009): what the spoils of a fight brought on average, over every run - the shop keeps item slots for it and counts its healing. | 1× bestätigt |
| DangerousAreaTab() | B5 of the beastmaster (concept 01, A638): areas where a danger came, with the highest level of the player then. | 1× bestätigt |
| DiagnosticsLabel | = Loc.Text("Copy diagnostics") | abgeleitet |
| DiagnosticsLabelFor(float) | Returns the longest of three labels for the diagnostics button that fits the given width, minus room for the trophy if it was won. The shortest is returned even if it does not fit. | beschrieben |
| DiagnosticsMediumLabel | = Loc.Text("Diagnostics") | abgeleitet |
| DiagnosticsShortLabel | = Loc.Text("Diag") | abgeleitet |
| DisplayCommandHelp\`1(T) | commandType.DisplayCommandHelp(getHelp: Engine.Data.EnumExtensions.GetDescription); | abgeleitet |
| DisplayPluginType(CompatibleType) | Draws a coloured badge with tooltip for each conflict flag set in the type: skill usage, skill selection, crash, broken. | beschrieben |
| DotOrigin(int, string, string?) | Marks a figure learned in an earlier game version than the running one (A1043); nothing while that cannot be read. | 1× bestätigt |
| DotTab(string?) | Builds the tab of damage over time measured on the party, per area and status: ticks and their strength, seen ends and the lifetime in seconds. Shows this game version's figures, or an earlier version's marked as such. | beschrieben |
| DrawAbout() | Draws the About page: the intro card with warning, tutorial, changelog, Discord and Ko-fi buttons and the click count, then the sections for supporters, commands, compatibility and links. | beschrieben |
| DrawAboutCompatibility() | Draws a card for every plugin known to conflict, whether it is installed or not, with its icon linking to its page, its load state, the kinds of conflict and a note on them. | **verlässlich** |
| DrawAboutLinks() | Draws the buttons that open the config folder in Explorer, the GitHub page, Discord and Ko-fi. | beschrieben |
| DrawAboutMacros() | Draws the chat commands for state, windows and timed special actions with their explanations; each is a button that runs the command. LimitBreak and Intercepting are not listed. | beschrieben |
| DrawAboutSettingsCommands() | Draws two lines that explain the settings commands and where to find the command of a setting; it lists no commands itself. | beschrieben |
| DrawAction(ActionID, string) | ImGui.Text($"{type}: {id}"); | abgeleitet |
| DrawActions() | Draws the Actions page: icons of the job's actions by group on the left, and on the right the settings of the selected action or item, with its raw state in debug mode. | beschrieben |
| DrawActionsList(string, HashSet\<uint\>, Dictionary\<uint, float\>?) | Draws one of the learned action lists with its add, paste and remove controls; removing an entry changes and saves the list. With potential given, as the area and the tankbuster list do, an entry shows its measured damage share. | beschrieben |
| DrawActionUsageControl() | Draws the settings for the use of actions with their introduction. | beschrieben |
| DrawAppearance() | Draws the Appearance page: the interface sections and a card for this window with pinning, clickthrough, opacity and background blur, and a button that resets them. | beschrieben |
| DrawAuto() | Draws the Auto page: its introduction and its group of sections. | beschrieben |
| DrawAutoduty() | Draws the AutoDuty page: one card per plugin AutoDuty relies on, with its state and a button to add the plugin or its repository; Boss Mod appears only while enabled, with advice to use BossModReborn. | beschrieben |
| DrawBasic() | \_baseHeader?.Draw(); | abgeleitet |
| DrawBasicAutoSwitch() | \_allSearchable.DrawItems(Configs.BasicAutoSwitch); | abgeleitet |
| DrawBasicCommands() | \_allSearchable.DrawItems(Configs.BasicCommands); | abgeleitet |
| DrawBasicTimer() | \_allSearchable.DrawItems(Configs.BasicTimer); | abgeleitet |
| DrawBeastmasterPreferredKinships() | Draws which familiar kinships help against each Crucible of the Unbroken opponent, by board, with the current opponent on top; only a hint when BossModReborn is not loaded or sent no list. | beschrieben |
| DrawBMRData() | Draws what BossModReborn delivers now: whether a module is active, the seconds to the next raidwide, tankbuster and predicted damage, planned actions and cast cancel requests. | beschrieben |
| DrawCustomizeUI() | Draws the settings for accent colour, sizes and motion, a note when Dalamud's reduced motion is active, and a button that resets text, element, padding and motion scale to their defaults. | beschrieben |
| DrawDebug() | Draws the Debug page: its settings, the buttons to open and clear the action trace, and in debug mode the debug sections, the switch to reset action configurations and a test warning. | beschrieben |
| DrawDebugBaseStatus() | DataCenter.CurrentRotation?.DisplayBaseStatus(); | abgeleitet |
| DrawDebugRotationStatus() | DataCenter.CurrentRotation?.DisplayRotationStatus(); | abgeleitet |
| DrawDutyInfo() | Draws the debug state of the current content: combat and territory, special duties and their phantom job levels, and which kinds of enemy casts are detected now. | beschrieben |
| DrawDutyRotationBody() | Draws the status and configuration sections of the duty rotation page; draws nothing while no duty rotation is active. | beschrieben |
| DrawDutyRotationConfiguration() | Draws one row per PvE option of the active duty rotation, leaving out options hidden by their parent and those of a phantom job other than the active one. | beschrieben |
| DrawDutyRotationStatus() | Draws the status readout the active duty rotation supplies itself; nothing without one. | beschrieben |
| DrawDutySpecific() | \_dutySpecificHeader.Draw(); | abgeleitet |
| DrawEventTab() | Draws the event editor: the macros for duty start and duty end, and one card per action event with a remove button. Adding or removing an event changes the config list at once but does not itself trigger a save. | beschrieben |
| DrawExtra() | Draws the Extra page: its intro text and the sections for events, internal data and tweaks. | beschrieben |
| DrawHealingActionCondition() | Draws the settings for the conditions of healing actions with their introduction. | beschrieben |
| DrawIntercept() | Draws the settings for intercepting the player's own actions with their introduction. | beschrieben |
| DrawInternalTab() | Draws the path of the config folder and the two buttons that back up and restore the configuration files. | beschrieben |
| DrawIPC() | Draws test buttons that call RSR's own IPC functions and really change its operating mode, settings or actions, and shows the setting overrides in force. | beschrieben |
| DrawItemUsageControl() | Draws the settings for the use of items with their introduction. | beschrieben |
| DrawJobPriorityList(string, string, IEnumerable\<Job\>, Action, Action\<List\<Job\>\>) | Draws a list of jobs with arrow buttons to reorder it and a button that calls the reset. Works on a copy and calls save with the new order only when an entry was moved. | beschrieben |
| DrawJobTargetPriorities() | Draws the reorderable target priority lists of the current job: Dance Partner, Kardia, Adloquium, the Spear and Balance cards, or the Beastmaster's preferred kinships. Other jobs get nothing. A changed order is stored and saved at once. | beschrieben |
| DrawKinshipTable(string, List\<BMRCrucibleOpponent\>, BMRCrucibleOpponent?, bool) | Draws a table of opponents with the kinships that help and why, one row per kinship, or one row "Any" when none is needed; with showOpponent on it has a name column and highlights the current opponent. | beschrieben |
| DrawLast() | DrawResetDialog(); | abgeleitet |
| DrawLastAction() | Draws the last action, ability, GCD and combo action, and whether the last action was an ability or a GCD. | beschrieben |
| DrawLearnedTable(LearnedTab, List\<string\[\]\>) | Only the rows in view are drawn (ImGuiListClipper, as BossModReborn's replay lists use it). | 1× bestätigt |
| DrawList() | Draws the List page: its intro and the sections for statuses, actions, territories and learned tables. The actions section is missing while UseDefenseAbility is off. | beschrieben |
| DrawListActions() | Draws the four editable lists of enemy actions: tankbusters, AoEs, knockbacks and casts to stop casting for. Beside them it shows how many hits were measured, the state of the stores on disk, and what the mitigation rules did this session. | beschrieben |
| DrawListLearned() | Draws the read-only learned tables, one tab each, with a search field, row counts and a button that copies the shown rows. Rebuilds the table copies at most once a second, only while the section is drawn. | beschrieben |
| DrawListStatuses() | Draws the four editable status lists side by side: invulnerable, priority, to be dispelled, and no casting. Each has a reset button, and one shared search field filters them all. | beschrieben |
| DrawListTerritories() | Draws the lists for the current territory: enemy names never to attack, enemy names never to provoke, and beneficial positions, with a button that adds the player's own spot. | beschrieben |
| DrawNavigationFooter(float, bool) | Draws the diagnostics button, which copies the diagnostic text, and the tic-tac-toe trophy if won. The text is refreshed once a second; the button pulses red while a plugin known to crash is enabled. | beschrieben |
| DrawNavigationHeader(float, bool) | DrawRotationCard(width, expanded, Service.Config.UiIconSidebar); | abgeleitet |
| DrawNextAction() | Draws the rotation's name, the special command state, the next action chosen, and the GCD and animation lock times in seconds. | beschrieben |
| DrawNoRotationNotice(float, bool, bool) | Draws the sidebar's hint that no rotation is loaded, as text, pill or icon depending on the room. On a crafter or gatherer it says instead that the job is not driven, and nothing at all when the sidebar is not expanded. | beschrieben |
| DrawNotices() | Draws the banners on top of every page: staging build, unsupported job, system warnings (right-click dismisses) and, with ShowHints on, a usage tip that changes every 8 seconds but stands still while there are errors. | beschrieben |
| DrawOccultWeaknesses() | Draws the elemental weaknesses recorded in Occult Crescent, with buttons to open the folder, clear them and copy them as list entries, and names the hostiles nearby without a record. | beschrieben |
| DrawPageIntro(string) | Draws the muted introduction text of a page with a small gap below; nothing for an empty text. | beschrieben |
| DrawParty() | Draws the party's debug state: health averages, each member with health and time alive or dead, card targets for an Astrologian, all hostile targets, party jobs and the current mitigation. | beschrieben |
| DrawRaiseActionCondition() | Draws the settings for the conditions of raising actions with their introduction. | beschrieben |
| DrawRaiseInfo() | Draws whether the player can raise, whom he would raise, and the dead party and alliance members. | beschrieben |
| DrawResetDialog() | Opens the confirmation for resetting all settings when requested and draws it; on confirmation the current settings are copied first, and without a written copy nothing is reset. | beschrieben |
| DrawRotation() | Draws the rotation page: a card with the current rotation's description, if it has one, then the sections for description, status and configuration. Nothing without a current rotation. | beschrieben |
| DrawRotationCard(float, bool, bool) | Draws the current rotation's card in the sidebar: job icon, phantom job badge and name. | beschrieben |
| DrawRotationConfigControl(IRotationConfig, string, float) | Draws the control for a rotation option by its kind and writes a change straight into config.Value; combos store the enum name, percentages are shown times 100 and stored as a fraction. | beschrieben |
| DrawRotationConfigRow(IRotationConfig, object, OtherCommandType, string?) | Draws one rotation option as a settings row: label, supporting text, reset mark, its control, and a right-click menu with the chat command and a reset to default. The command carries the default value except for on/off options. | beschrieben |
| DrawRotationConfiguration() | Draws the on/off switch of the current rotation and, while it is on, its options for the current PvE or PvP mode and the job's target priority lists. Nothing without a rotation or player. | beschrieben |
| DrawRotationDescription() | Draws a table of what the current rotation says about each kind of command (burst, heal, defence, movement ...) with the icons of the linked actions. A kind whose timed command is active now is written in yellow. | beschrieben |
| DrawRotationPicker(string, ICustomRotation) | Draws the popup with the current job's rotations for PvE or PvP. A click stores the choice in the config, saves it and switches the rotation at once. | beschrieben |
| DrawRotationReset(IRotationConfig, string, in M3RowInfo) | The mark every other setting has: this option differs from its default, one click resets it, and the note after it offers to undo that (concept 18, "Rotationseinstellungen"). | 1× bestätigt |
| DrawRotationStatus() | DataCenter.CurrentRotation?.DisplayRotationStatus(); | abgeleitet |
| DrawSearchResultCards() | Draws one card per found setting with its control and, where the setting's page is known, a row that jumps there and ends the search. | beschrieben |
| DrawSearchResults(string) | DrawSearchResultCards(); | abgeleitet |
| DrawSidebarIcon(float, FontAwesomeIcon, Vector4, string) | Draws a plain icon with a tooltip centred in a sidebar of the given width; it cannot be clicked. | beschrieben |
| DrawStatus() | Draws the player's debug state: levels, conditions, health, movement, party health forecasts with time to die and threats, the last area mitigation withheld, and the status table, whose stacks count only the player's own statuses. | beschrieben |
| DrawStatusList(string, HashSet\<uint\>, Status\[\]) | Draws one status list as icons with a plus button that opens the picker, and removal by right-click or the Delete key. Changes the given set directly and saves it under the name. Statuses without a sheet row or icon are not shown. | beschrieben |
| DrawTarget() | \_targetHeader?.Draw(); | abgeleitet |
| DrawTargetConfig() | \_allSearchable.DrawItems(Configs.TargetConfig); | abgeleitet |
| DrawTargetData() | Draws everything RSR knows of the current target: identity, cast, health, priorities, immunities, time to kill and its statuses, whose stacks count only the player's own; nothing without a battle target. | beschrieben |
| DrawTargetHostile() | Draws the ordered list of target selection methods, each with a combo box and with buttons, right-click menu and keys to move or remove it. New entries start as Big. Every change is saved at once. | beschrieben |
| DrawThanksToSupporters() | Draws the supporter names as chips that wrap at the page width and copy the name on click, with a button to the donation page above them. | beschrieben |
| DrawWindows() | Draws the Windows page: one card with the settings of the plugin's additional windows. | beschrieben |
| DutyRotationVisible() | = Player.Object != null && DataCenter.IsInDuty && DataCenter.CurrentDutyRotation != null | abgeleitet |
| FamiliarLossRow(uint, string, int) | Builds the row for one entry of the familiar HP loss store. The key decides what it is: the largest loss of a single use in a fight, the total loss of a run on a board, or one use of a board by its size rank. | beschrieben |
| FightNetRow(uint, string, int) | Builds the row for one entry of the Crucible net loss store, in percent of the player's HP. Keys from the stride upward are a fight's deepest dip, smaller ones its net loss. | beschrieben |
| FilterLearnedRows(LearnedTab) | Returns the rows whose first cell contains the search text, ignoring case; in tabs of enemy actions the enemy and area cells are searched too. Returns the tab's own row list when the search is blank. | beschrieben |
| FilterLocations | Maps each settings filter to its place in the main window. Must be extended by hand for a new filter; one that is missing gets no jump link in the search results. | beschrieben |
| FromClipBoardButton(string, HashSet\<uint\>) | Draws the copy and paste buttons for a list of ids. Copy writes it as JSON; paste adds the ids from JSON to the set, never removes any, and saves the named list even when the clipboard could not be read. Errors only go to the log. | beschrieben |
| GetDutyRotationStatusHead() | Returns the title of the duty rotation's status section, or an empty string while no duty rotation is active, which hides that section. | beschrieben |
| GetDutyRotationTabName() | Returns the duty rotation tab's title for the content the player is in: Occult Crescent with the phantom job, variant dungeon, Bozja, Monster Hunter duty or Orbonne, otherwise the general title. | beschrieben |
| GetDynamicHintText(int) | Returns the text for the tip banner: at every fifth index, 0 included, thanks to a randomly chosen supporter; the places between them show the usage hints in order, or a general thanks beyond the last hint. | beschrieben |
| GetFilteredActionList(string, HashSet\<uint\>) | Returns the sheet rows of the listed action ids; ids without a row are dropped. A search text only sorts the best matches to the top, it hides nothing. Cached per list name until its ids or the search change. | beschrieben |
| GetFilterMenuPath(string) | Returns the place of a settings filter as "tab \> section", or the tab alone; empty for an unknown filter. | beschrieben |
| GetMovementSafetyStatus(IBaseAction) | Asks the combat rule's movement safety check for the action's current target without recording a refusal; not applicable without a player, without the placed object it moves to, or when nothing could be measured. | beschrieben |
| GetRotationConfigTooltip(object, IRotationConfig) | Returns the tooltip of a rotation option: the translated text of its RotationConfig attribute, otherwise the Tooltip property of the config object, otherwise null. The reflection lookups are cached. | beschrieben |
| GetRotationDescriptionEntries(ICustomRotation) | Returns the rotation's descriptions, each with the matching actions from its AllBaseActions; ids the rotation does not have are dropped. The list is one shared buffer, rebuilt only when another rotation instance is passed. | beschrieben |
| GetRotationDescriptions(Type) | Collects the RotationDesc attributes of a rotation class and its methods, merged to one per description type and sorted by type; attributes without a type are dropped. Cached per class. | beschrieben |
| GetRotationStatusHead() | Returns the title of the rotation's status section, or an empty string without a current rotation, which hides that section. | beschrieben |
| GetSortedActionGroup(string, IGrouping\<string, IAction\>, IEnumerable\<IGrouping\<string, IAction\>\>) | Returns the group's actions sorted so that those the game replaces by the same action stand together, groups and members by level and then id; cached per key until the source of the groups changes. | beschrieben |
| GetSortedSupporters(string\[\]) | Returns the names in alphabetical order, ignoring case, as a copy that is kept until another array is passed. | beschrieben |
| HarmfulCastTab(string?) | Concept 08, "Andere schädliche Wirkungen" (A995): enemy actions whose landing harmed beyond the hit, so their casts are stopped; with their sightings over game versions (concept 13, "Stufe 7", A1049). | 1× bestätigt |
| HintsBefore(int) | Returns how many usage hints the tip banner has shown before this place, with every fifth place, 0 included, thanking a supporter: the number of the hint a place between them shows. | beschrieben |
| HitSeriesTab() | The hits in a row per action, with the damage of a whole series to the player, unmitigated (concept 08, "Die Menge der Serie"); "-" where no series of the action has been measured for it yet. | 1× bestätigt |
| InterruptibleKindTab() | K4 of the Crucible (concept 21, A587): enemy kinds seen casting interruptibly on a board, by name. | 1× bestätigt |
| IsInKinshipBoard(uint) | Returns whether the player is in the territory of that content finder entry; the territory is looked up once per id, and an unknown id gives false. | beschrieben |
| IsMovingSpecialType(SpecialActionType) | = ActionTargetInfo.IsMovingSpecialType(specialType) | abgeleitet |
| JobDisplayName() | Returns the current job's abbreviation when the plugin language is English, otherwise its name in the client's language. | beschrieben |
| KindLabel(uint) | The game names no enemy kind; a fighter of that kind in view lends its name. | 1× bestätigt |
| LearnedRowsAsText(string\[\], List\<string\[\]\>) | Joins the headers and rows into tab-separated text, one line each, for the clipboard. | beschrieben |
| LockText(LockState, SleepLockMark?, string?) | A sleep lock's state in words (concept 13, "Stufe 4", 4b). | 1× bestätigt |
| MainWindow() | Creates the settings window with its pages, labelled without a loaded player at first; it can be pinned, made click-through and closed with Escape. | beschrieben |
| MarkerTab(string?) | Builds the tab of head markers judged as tankbusters: per area and marker, whether a lock says it announces none in this game version, and which hit followed it after how many seconds. | beschrieben |
| MinimumDrawerWidth | = MathF.Max(M3Widgets.PillSize(BmrIntegrationLabel, FontAwesomeIcon.Link).X / Scale, M3Navigation.DrawerBreakpoint) | abgeleitet |
| NavigateToFilter(string) | Opens the tab and the section where settings with this filter are shown; does nothing for an unknown filter. A section that is currently hidden is not opened, only its tab. | beschrieben |
| NavigationFooterHeight(bool) | Returns the height in pixels of the sidebar's footer: one row, or two in the icon sidebar when the tic-tac-toe trophy is shown. Ignores the expanded argument. | beschrieben |
| OnBrandHeld() | RotationSolverPlugin.OpenTicTacToe(); | abgeleitet |
| OnClose() | Saves the configuration and clears the cached diagnostic information, animations, cards and notices when the window closes. | beschrieben |
| OnOpen() | Collects the installed and enabled incompatible plugins and the diagnostic information when the window opens; the list of crash plugins is emptied but never filled. | beschrieben |
| OnSearchChanged(string) | \_searchResults = text.Length == 0 ? \[\] : \_allSearchable.SearchItems(text); | abgeleitet |
| OnWindowAction(int) | Handles a click on one of the title bar buttons by index: 0 opens Discord, 1 Ko-fi, 2 asks for the popup that resets all settings. | beschrieben |
| OpenLinkSafely(string) | Opens the address in the browser; a failure is only logged. | beschrieben |
| OpenMacroList() | \_aboutHeaders.OpenHeaderByTitle(UiString.ConfigWindow\_About\_Macros.GetDescription()); | abgeleitet |
| PageDraw(MainWindowTab) | Returns the draw callback of a tab, which draws the notices first and then the tab's content; an unknown tab shows a notice text. | beschrieben |
| PenaltyTab(string?) | Builds the tab of enemy casts that lay a status punishing the player's actions: the status, whether spells are held for it or that was refuted, and the landings seen with and without it. | beschrieben |
| RankRuns(int, int) | = runs == 1 ? Loc.Text("{0} (1 run)", rank) : Loc.Text("{0} ({1} runs)", rank, runs) | abgeleitet |
| RefreshAutoDutyPluginCache() | Refreshes which plugins are installed and loaded and which AutoDuty plugin repositories are registered, at most once per second. | beschrieben |
| RefreshPages(bool) | Rebuilds the window's pages when the language or the label of the job or duty page changed; with live off, the general labels are used. The About and Rotation pages exist but stay out of the navigation. | beschrieben |
| ResetListTooltip | = Loc.Text("Clears your additions and removals. The built-in list updates with RSR on its own.") | abgeleitet |
| ResolveRotationConfigControlSize(IRotationConfig) | Returns the pixel size to reserve for an option's control, by its kind: switch, button row, combo box, text field or slider. Button rows and combo boxes are capped at the row's maximum control width. | beschrieben |
| RevisionState\`1(RevisionEntry\<T\>?, bool, string?, Func\<T, string\>) | What a revised entry is in the running game version (concept 13, rules 4 and 7, stage 3). | 1× bestätigt |
| RunningReadings\`1(RevisionEntry\<T\>?, string?) | Returns the readings of the running game version as text: how many were clean, how many there are and, from two clean ones on, their range in percent. "-" when there are none or the version is unreadable. | beschrieben |
| Scale | = M3.Scale | abgeleitet |
| SearchHint | = UiString.ConfigWindow\_Searching.GetDescription() | abgeleitet |
| SearchSubtitle(string) | = Loc.Text("{0} matching settings", \_searchResults.Length) | abgeleitet |
| SelectedComboIndex(RotationConfigCombo) | Returns the index of the choice the window shows for a combo option, matched against display values and enum names without regard to case; 0 when none matches. | beschrieben |
| SetActiveTab(MainWindowTab) | ShowPage(tab.ToString()); | abgeleitet |
| ShouldShowRotationConfig(IRotationConfig, IRotationConfigSet) | True when the option has no parent, or when its whole chain of parent options is set so that it applies. Uses one shared set to detect cycles, so it is not reentrant. | beschrieben |
| ShouldShowRotationConfigInternal(IRotationConfig, IRotationConfigSet, HashSet\<string\>) | Walks up an option's parents: false where an on/off parent is off, another parent's value differs from the option's ParentValue, a parent is itself hidden, or the parents form a cycle. | beschrieben |
| ShownDefault(IRotationConfig) | = config is RotationConfigCombo combo && combo.FindIndex(combo.DefaultValue) is \>= 0 and var index ? combo.Shown.Names\[index\] : config.DefaultValue | abgeleitet |
| ShowsSegments(RotationConfigCombo) | Whether a choice of a rotation shows as a row of buttons: where the rotation asks for it, and wherever its two or three values fit beside the label in the window's language (concept 03, "Hilfsfenster", A1299). | 1× bestätigt |
| SimpleActionTab\`1(string, string, Dictionary\<uint, T\>, Func\<T, string\>) | Builds a tab of enemy actions with a single value column, each value turned into text by the given function. | beschrieben |
| SleepKindTab(string?) | Builds the tab of enemy kinds that resisted a sleep: how often, and whether the resulting lock holds, is carried over from an earlier game version or was refuted by a sleep that landed. | beschrieben |
| SleepLimitTab(string?) | Builds the tab of how many sleeps an enemy kind takes in a fight before it resists: the stored limit, the one that applies now (possibly borrowed from another kind) and the state of the lock. | beschrieben |
| SleepOutcomeTab(string?) | Builds the tab of what sleeps did to enemy casts: how often an action was stopped, how often it went off anyway, and whether it counts as one that a sleep does not stop. | beschrieben |
| Sort(List\<string\[\]\>) | = rows.Sort((a, b) =\> string.CompareOrdinal(a\[0\], b\[0\])) | abgeleitet |
| SourceCells(uint) | Who used an enemy action last, and where; "-" until it comes again after a table from before A1350. | **verlässlich** |
| SourceColumns | Enemy and area stand after the action in every tab of enemy actions (A1350). | 1× bestätigt |
| StatusLabel(uint) | Returns a status as "name (id)" in the client's language, or "#id" when the sheet has no name. Names are cached. | beschrieben |
| StatusPopUp(string, Status\[\], ref string, Action\<Status\>, uint, float) | Draws the popup for choosing a status by name or id, sorted by how well it matches; the chosen one goes to the callback and the popup closes. Shows no icons until something is typed. One shared result cache serves all callers. | beschrieben |
| SupportsSearch | = true | abgeleitet |
| TankbusterTab(string?) | Builds the tab of learned tankbusters: per action the share of maximum HP unmitigated and under a vulnerability debuff, the span of a hit series in seconds, and its state, with a note when the action is also in the AoE list. | beschrieben |
| ToCommandStr(OtherCommandType, string, string) | Builds the chat command line for a setting: plugin command, command type, name and, if given, an extra value, separated by spaces. | **verlässlich** |
| WindowActions | = \_windowActions | abgeleitet |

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
