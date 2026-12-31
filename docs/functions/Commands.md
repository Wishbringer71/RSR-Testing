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

## RSCommands

Handles the plugin's chat commands and what they set off: switching state and special windows, changing settings, queueing actions, pressing the next action, setting the target, and turning RSR on and off by itself. (beschrieben)

[RSCommands_Actions.Raise.cs](../../RotationSolver/Commands/RSCommands_Actions.Raise.cs) · [RSCommands_Actions.cs](../../RotationSolver/Commands/RSCommands_Actions.cs) · [RSCommands_BasicInfo.cs](../../RotationSolver/Commands/RSCommands_BasicInfo.cs) · [RSCommands_OtherCommand.Refusals.cs](../../RotationSolver/Commands/RSCommands_OtherCommand.Refusals.cs) · [RSCommands_OtherCommand.cs](../../RotationSolver/Commands/RSCommands_OtherCommand.cs) · [RSCommands_StateSpecialCommand.Language.cs](../../RotationSolver/Commands/RSCommands_StateSpecialCommand.Language.cs) · [RSCommands_StateSpecialCommand.cs](../../RotationSolver/Commands/RSCommands_StateSpecialCommand.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AddTargetingType(string?) | Appends the named targeting type to the list, unless it is already in it, and reports either to chat; an unknown name gives a chat error. Saving is left to the caller. | **verlässlich** |
| AdjustStateType(StateCommandType, ref int) | Returns the state a command really leads to while RSR runs: Off in a duty replay, for PvP already on, or where ToggleManual or ToggleAuto turns a repeated command off. | beschrieben |
| AnyInCombatOrTargeted(List\<IBattleChara\>, HashSet\<ulong\>) | True when any of the members is in combat or has its id in the given set of targeted ids; null members are skipped. | beschrieben |
| ApplyState(StateCommandType, JobRole, TargetingType?, IpcStateOverrides?) | Sets every state flag in DataCenter, the targeting override (lowest HP for PvP), the IPC overrides and the state text, then reports to chat and toast. | beschrieben |
| AutodutyUpdateState(StateCommandType, JobRole, TargetingType, IpcStateOverrides?) | ApplyState(stateType, role, targetingType, ipcOverrides); | abgeleitet |
| CancelState() | Turns RSR off if it is on. In any case it also clears the combat records, the lists of party, alliance and targets, and the overrides set by other plugins. | beschrieben |
| CanDoAnAction(bool) | True when the next action may be pressed now. | beschrieben |
| CapturePulseSlots(IAction) | Finds the hotbar slots showing the action and stores them for the pulse. Returns false when there are none, KeyboardNoise is off, a pulse is still running, the action is no BaseAction or the search fails. | beschrieben |
| CollectHostileTargetObjectIds() | Returns the ids of everything a known enemy is targeting. The set is shared and refilled on every call, so a caller must not keep it. | beschrieben |
| CriticalMemberName() | The player or a party member in the heal chain's critical class (concept 07). | 1× bestätigt |
| CycleStateAuto() | Switches Auto on and off: from off or Manual to Auto, from any other running state to Off. In a PvP area with PvpStateControl it starts the PvP state instead. | beschrieben |
| CycleStateManual() | Switches Manual on and off: from Manual to Off, from every other state to Manual. In a PvP area with PvpStateControl it starts the PvP state instead. | beschrieben |
| CycleStateManualAuto() | Switches Manual and Auto on command: from off to Manual, from Manual to Auto, from any other running state to Manual. In a PvP area with PvpStateControl it starts the PvP state instead. | beschrieben |
| CycleStateWithAllTargetTypes() | Steps from off through Auto with each entry of TargetingTypes in turn, then Manual, then Off; with an empty list off leads straight to Manual. Writes the targeting index; in a PvP area with PvpStateControl it starts the PvP state instead. | beschrieben |
| CycleStateWithOneTargetTypes() | Steps from off to Auto with the first entry of TargetingTypes, then to Manual, then to Off; with an empty list off leads straight to Manual. In a PvP area with PvpStateControl it starts the PvP state instead. | beschrieben |
| DescribeCommandTarget(CommandTarget?) | Returns the end of the toast text that names the target or targeting type, or an empty string without a target; an object that is gone appears as its hexadecimal id. | beschrieben |
| Disable() | Stops pending pulses and target switches and removes the chat commands; the removal is skipped when they were not registered. | beschrieben |
| DoAction() | Presses the action the rotation chose, after switching the target to its own. | beschrieben |
| DoActionCommand(string) | Reads a line of the form name-seconds, with an optional target tag in angle brackets at the end, and queues the action. Prints a chat error when the hyphen or a readable number is missing. | beschrieben |
| DoActionCommand(string, double, CommandTarget?) | Queues the action with exactly this name, ignoring case, to be used within the given seconds, optionally on a target, and shows a toast if set. Prints a chat error when the time is not positive and finite or the action is unknown here. | beschrieben |
| DoAutodutyStateCommandType(StateCommandType, TargetingType) | DoOneCommandType(role =\> { AutodutyUpdateState(stateType, role, targetingType); }); | abgeleitet |
| DoDutyRotationCommand(DutyRotation, string) | Offers the text to each option of the duty rotation until one recognises its name at the start (case-sensitive) and applies it; prints the change to chat only with ShowToggledSettingInChat. | beschrieben |
| DoOneCommand(string) | Runs one command line: cfg commands, a state (optionally with targeting type or index), a special command or another command, in this order. | beschrieben |
| DoOneCommandType(Action\<JobRole\>, bool) | Runs the action with the player's job role. Without a player, or with a job that has no role, it does nothing unless allowed to, and then passes the role last held in DataCenter. | beschrieben |
| DoOtherCommand(OtherCommandType, string) | Runs one of the commands that are neither a state nor a special window, with the rest of the line as its argument; an unknown type does nothing. | beschrieben |
| DoRotationCommand(ICustomRotation, string) | Offers the text to each option of the rotation until one recognises its name at the start (case-sensitive) and applies it; prints the change to chat only with ShowToggledSettingInChat. | beschrieben |
| DoSettingCommand(string) | Changes a setting from chat: the first word is its name, the rest the value. TargetingTypes is handled as a list; without a name the settings window opens. | beschrieben |
| DoSpecialCommandType(SpecialCommandType, bool) | Starts a special command such as a healing or defence window, or ends the running one with EndSpecial, and sets its text; the last argument only decides whether a toast follows. Without a player only EndSpecial gets through. | beschrieben |
| DoStateCommandType(StateCommandType, int) | Applies a state command the way a typed command does: a mode already on may toggle off or move to the next targeting type, a duty replay forces Off, and with PvpStateControl a PvP area switches to the PvP state or, if that is on, to Off. | beschrieben |
| Enable() | Registers the two chat commands with their help text, allows delayed work to run and links the display text to changes of the special state. | beschrieben |
| EntryString | Returns the state text shown in the server info bar and the State window, with the running special command and its remaining seconds appended; the state alone once that time is up. | beschrieben |
| ExecuteCycleCommand() | Moves to the next state in the way the CycleType setting prescribes. | beschrieben |
| ExecuteDutyRotationCommand(string) | Passes the text to the options of the current duty rotation; without text it opens the duty rotation page of the settings. Does nothing when there is no duty rotation. | beschrieben |
| ExecuteRotationCommand(string) | Passes the text to the options of the current rotation; without text it opens the Job page of the settings. Does nothing when there is no rotation. | beschrieben |
| FormatSettingValue(object?) | Returns the value as text that the settings command can read back, with vectors and floats in invariant notation; null for null. | beschrieben |
| GetCommandableActions() | Returns the actions of the current rotation, then those of the duty rotation, without duplicates; only PvP actions in PvP and only PvE actions outside it, while items are always included. | beschrieben |
| GetCommandStr(Enum, string) | Returns the chat line that runs the command: the plugin's command, the enum name and, if given, the extra text. | beschrieben |
| HandleTargetingTypesCommand(string?) | Changes the TargetingTypes list by add, remove or removeall and prints the result to chat. Saves the config afterwards, even when the word was not recognised; without any text it only prints an error. | beschrieben |
| MaySpendRaiseProtection(IAction) | Decides in combat whether an action may end the raise protection: a heal or defence chosen as such or an HP potion, when an announced hit on the player lands only after it or a member is about to die; a raise of another always; none while … | beschrieben |
| OnCommand(string, string) | DoOneCommand(arguments ?? string.Empty); | abgeleitet |
| PulseAction(int) | Pulses the stored hotbar slots, with a sound, and schedules the next pulse after a random clicking delay in seconds. Ends the series at 0 remaining, when the commands are disabled or on an error, which shows a system warning. | beschrieben |
| PulseSimulation() | Starts a series of two or three pulses on the stored hotbar slots and marks it as running. | beschrieben |
| RaisesAnother(IAction) | A raise, the feather, or the Swiftcast pressed for a raise. | 1× bestätigt |
| RandomSeconds(float, float) | = TimeSpan.FromSeconds(Math.Min(min, max) + (random.NextDouble() \* Math.Abs(max - min))) | abgeleitet |
| RemoveTargetingType(string?) | Removes the named targeting type from the list and reports to chat, also when it was not in it; an unknown name gives a chat error. Saving is left to the caller. | beschrieben |
| ReportRefusedOption(IRotationConfigSet, string) | Says in chat why a command for an option of the rotation changed nothing: an option of that name refused the value, or none has the name (concept 03, "Chatbefehle: was RSR nicht versteht, ändert nichts"). | beschrieben |
| ResetSpecial() | DoSpecialCommandType(SpecialCommandType.EndSpecial, false); | abgeleitet |
| ResolveCommandTarget(string) | Turns a tag into a target: first as the name of a targeting type, else as a macro placeholder such as t, f, mo or 2, resolved to the object it means now. Returns null when it stands for nothing, and RSR then picks the target. | beschrieben |
| SetStateCommandType(StateCommandType) | Switches to exactly the given state, without toggling or changing the targeting type; a duty replay turns it into Off and a PvP area with PvpStateControl into PvP. | beschrieben |
| SetTargetingIndex(int) | Selects an entry of the TargetingTypes list, wrapping an index out of range, and does nothing when the list is empty. While Auto or Target Only runs, applies that state again so the choice takes effect at once. | beschrieben |
| SetTargetWithDelay(IBattleChara?) | Makes the candidate the target, at once or after a random time from TargetDelay in seconds. | beschrieben |
| State() | Returns the text of the current state, or the name of Off in the language of the moment while no change of state has set one yet; never empty. | beschrieben |
| SwitchTargetForAction(IAction?) | Makes the action's target the player's target, except for sleeps and the player himself; friends only with SwitchTargetFriendly2. | beschrieben |
| ToggleActionCommand(string) | Enables or disables an action or item by its name, longest names tried first: true, false, on or off sets it, no value toggles it. Any other value, and a name no action has, changes nothing and gives a chat error. | beschrieben |
| TryConvertValue(Type, string?, out object?) | Converts chat text to the type of a setting: enum by name or number, vectors, finite floats in invariant or local notation, everything else through Convert.ChangeType. False, never an exception, when it cannot. | beschrieben |
| TryGetOneEnum\`1(string, out T) | Reads the first word of the command as a member name of the enum, ignoring case. False for numbers, comma lists and unknown names. | beschrieben |
| TryParseNumbers(string, char\[\], CultureInfo, Span\<float\>) | Fills the span with the numbers in the text; false when their count differs from its length or one is not a finite number, in which case the span may be partly filled. | beschrieben |
| TryParseVector(Type, string?, out object?) | Reads a Vector2, Vector2Int (rounded) or Vector4 from numbers separated by commas, semicolons or spaces, with or without brackets, in invariant or else local notation; a Vector4 also from a hex color. | beschrieben |
| UpdateRotationState() | Turns RSR on and off by itself, as set: off on logout, zone change, death, cutscene, job change, match end, a cancelled countdown or some time after combat; on after a raise, at a match start or countdown, or when party, alliance or others … | beschrieben |
| UpdateSetting(string, string?) | Finds the setting by key, ignoring case, and sets it to the given text; a bool without a value is toggled and takes true, false, on or off. | beschrieben |
| UpdateState(StateCommandType, JobRole, IpcStateOverrides?) | ApplyState(stateType, role, null, ipcOverrides); | abgeleitet |
| UpdateTargetFromNextAction() | Switches the target to that of the next action without pressing it, for Target Only and teaching mode; does nothing without a player. | beschrieben |
| UpdateTargetingIndex(ref int) | Stores the targeting index in the settings and in the passed index: -1 stands for the entry after the current one, any other value wraps into the TargetingTypes list, and an empty list gives 0. | beschrieben |
| UpdateToast() | Shows the current state text as a quest toast when ShowInfoOnToast is on, unless it equals the last toast shown; remembers the text it showed. | beschrieben |
