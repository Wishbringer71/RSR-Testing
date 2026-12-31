# Integrations.IPC

<!-- Written by function_docs.py; changes here are overwritten. -->

Austausch mit anderen Plugins, vor allem BossMod und vnavmesh, und RSRs eigene Schnittstelle.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

## BMRCrucible_IPCSubscriber

Holds the IPC functions BossModReborn offers for the Crucible: the preferred kinships per opponent, and the type of the active module. The fields stay unusable while BossModReborn does not answer. (beschrieben)

[BMRCrucible_IPCSubscriber.cs](../../RotationSolver/Integrations/IPC/BMRCrucible_IPCSubscriber.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Dispose() | = IPCSubscriber\_Common.DisposeAll(\_disposalTokens) | abgeleitet |
| GetCrucibleOpponents() | Asks BossModReborn for the Crucible opponents with their preferred kinships and parses its JSON. Returns an empty list when the function is not bound, answers nothing or fails. | **verlässlich** |
| IsEnabled | = IPCSubscriber\_Common.IsReady("BossModReborn") | abgeleitet |

## BMRInfo_IPCSubscriber

Binds BossModReborn's IPC functions apart from timeline and plan: forced cast cancel, movement and longest cast time, AI navigation, on/off switch and movement mode, configuration and its temporary overrides, presets. Which of switch and presets exist depends on the version (BossModIpc.HasPresets). (beschrieben)

[BMRInfo_IPCSubscriber.cs](../../RotationSolver/Integrations/IPC/BMRInfo_IPCSubscriber.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Dispose() | = IPCSubscriber\_Common.DisposeAll(\_disposalTokens) | abgeleitet |
| IsEnabled | = IPCSubscriber\_Common.IsReady("BossModReborn") | abgeleitet |

## BMRPlan_IPCSubscriber

Holds the IPC connection to BossModReborn's cooldown plan: the upcoming planned actions and the event that they changed. (beschrieben)

[BMRPlan_IPCSubscriber.Log.cs](../../RotationSolver/Integrations/IPC/BMRPlan_IPCSubscriber.Log.cs) · [BMRPlan_IPCSubscriber.cs](../../RotationSolver/Integrations/IPC/BMRPlan_IPCSubscriber.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Dispose() | Removes the plan-changed subscription and the IPC bindings. | beschrieben |
| GetUpcomingPlannedActions(float) | Asks BossMod for the actions planned within lookAheadSeconds; null when the call failed or gave no answer, which is not an empty plan (concept 03, "Eine geplante Aktion von BossMod verfällt mit ihrem Plan"). | beschrieben |
| IsEnabled | = IPCSubscriber\_Common.IsReady("BossModReborn") | abgeleitet |
| LogChange(string) | Writes a debug line to the plugin log unless it is the same as the last one written here. | beschrieben |
| LogPlan(List\<BMRPlannedAction\>) | Writes the number and names of the planned actions to the debug log, only when the text differs from the last line logged. | **verlässlich** |
| OnActionsChanged() | = \_actionsChangedCallback?.Invoke() | abgeleitet |
| SubscribeActionsChanged(Action) | Registers the callback for BossModReborn's event that the plan changed, replacing an earlier one. Returns false, with nothing registered, when subscribing throws. | beschrieben |
| UnsubscribeActionsChanged() | Removes the subscription to the plan-changed event and forgets the callback; a failure is only logged. Safe to call without a subscription. | beschrieben |

## BMRTimeline_IPCSubscriber

What BossModReborn sends as lists since 7.5.8.40 (concept 08, "Die ganze Trefferliste"). (beschrieben)

[BMRTimeline_IPCSubscriber.Hints.cs](../../RotationSolver/Integrations/IPC/BMRTimeline_IPCSubscriber.Hints.cs) · [BMRTimeline_IPCSubscriber.cs](../../RotationSolver/Integrations/IPC/BMRTimeline_IPCSubscriber.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Dispose() | = IPCSubscriber\_Common.DisposeAll(\_disposalTokens) | abgeleitet |
| IsEnabled | = IPCSubscriber\_Common.IsReady("BossModReborn") | abgeleitet |
| ReadList\`1(string?) | Reads one of BossModReborn's lists from its JSON text; empty for an empty text. | beschrieben |

## BMRTimeline_IPCSubscriber.PredictedDamage

One entry of Hints.GetPredictedDamage, named as BossModReborn names its fields: the kind by its enum member's name, the seconds until it lands, the entity ids of those it hits. check\_bmr\_contract.py holds the names. (beschrieben)

[BMRTimeline_IPCSubscriber.Hints.cs](../../RotationSolver/Integrations/IPC/BMRTimeline_IPCSubscriber.Hints.cs)

## BMRTimeline_IPCSubscriber.Target

One enemy of Hints.GetTargets, the fields RSR reads (concept 03, "BossModReborns Reihenfolge und Sperren"). (beschrieben)

[BMRTimeline_IPCSubscriber.Hints.cs](../../RotationSolver/Integrations/IPC/BMRTimeline_IPCSubscriber.Hints.cs)

## BMRZones_Reflection

BossModReborn's forbidden zones with their activation, read from its hints object (concept 03, "Bewegungssperre beim Wirken und die KI von BossMod", A652). The IPC names only the earliest zone anywhere ( Hints.ForbiddenZonesNextActivation), so a channel ended for a zone elsewhere; the hints carry each zone's shape and activation ( AIHints.ForbiddenZones, BossmodReborn 27be422). Any failure - BossMod absent, a field renamed, a shape that throws - gives null until BossMod is loaded anew, and the caller falls back to the IPC, which only lets go earlier, never later. (1× bestätigt)

[BMRZones_Reflection.cs](../../RotationSolver/Integrations/IPC/BMRZones_Reflection.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| ActivationAt(Vector3) | Seconds until the earliest of BossMod's forbidden zones that covers position turns active - zero or less when one is active now, float.MaxValue when none covers it; null when the zones cannot be read. | 1× bestätigt |
| Resolve(object) | Looks up by reflection the BossMod fields and methods needed to read its forbidden zones and stores them. Returns false when one the zone query needs is missing or has another type; BossMod's own clock is optional. | beschrieben |

## BossModIpc

Concept 03, "Bewegungssperre beim Wirken und die KI von BossMod", interface under a new name (A1593): BossModReborn renames every function after 7.5.8.39 from "BossMod." to "BossModReborn.". Bound to one name, RSR loses all of its predictions with the other, and that looks like a quiet fight. Dalamud may update a plugin while the game runs, so the name is asked again each frame and everything is bound anew when it changes. (1× bestätigt)

[BossModIpc.cs](../../RotationSolver/Integrations/IPC/BossModIpc.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Answering() | The new name goes first: under the former one the original BossMod may answer. | 1× bestätigt |
| Bind(Type, SafeWrapper) | Binds the IPC fields of type to the current name and to every later one. | 1× bestätigt |
| HasPresets | True while the interface is bound under BossMod's former name, whose versions still have presets; the version that renames its functions drops them. Also true when no BossMod answers, as the former name is the default. | beschrieben |
| Update() | Follows a change of the name; true when everything was bound anew. | 1× bestätigt |

## ConfigIpc

Offers RSR's settings to other plugins over IPC: read, set, set for a time, reset, and an event whenever a setting changes. (beschrieben)

[ConfigIpc.cs](../../RotationSolver/Integrations/IPC/ConfigIpc.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| ClearTemporary(string) | = OnFrameworkThread(() =\> ConfigStore.Instance?.ClearTemporary(owner) ?? 0) | abgeleitet |
| ConfigIpc() | Registers the Config functions under the RotationSolverReborn prefix and starts forwarding the settings store's change events. | beschrieben |
| Dispose() | Stops forwarding setting changes and removes the Config functions from IPC. | beschrieben |
| Get(string) | Returns the current value of the setting at this path as text; null when the path is unknown or the settings are not loaded. | beschrieben |
| OnChanged(string) | Tells IPC subscribers the path of a setting that changed; an exception from a subscriber is only logged at debug level. | beschrieben |
| OnFrameworkThread\`1(Func\<T\>) | = Svc.Framework.RunOnFrameworkThread(action).GetAwaiter().GetResult() | abgeleitet |
| Reset(string) | Puts the setting at this path back to its default, on the framework thread. Returns false when the path is unknown or the settings are not loaded. | beschrieben |
| Set(string, string?) | Sets and saves the setting at this path from its text, on the framework thread, and waits for it. Returns false for a null value, an unknown path or a text the setting cannot read. | beschrieben |
| SetTemporary(string, string, string?) | Sets the setting at this path for the given owner without saving it, on the framework thread, until the owner clears it. Returns false for a null value, an unknown path or a text the setting cannot read. | beschrieben |

## IPCProvider

Offers RSR's functions to other plugins over IPC under the RotationSolverReborn prefix: operating mode, special states, commands, enemy priority and blacklist, and queries. Holds the IPC for settings as well. (beschrieben)

[IPCProvider.cs](../../RotationSolver/Integrations/IPC/IPCProvider.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| ActionCommand(string, float) | Queues the action with this name, upper or lower case alike, as the player's command for the given number of seconds. An unknown name or a time not above 0 prints an error in chat. Ignored in PvP. | beschrieben |
| AddBlacklistNameID(uint) | Adds an enemy name id to the list of enemies not to attack, once; it is not saved with the settings. | beschrieben |
| AddPriorityNameID(uint) | Adds an enemy name id to the list of prioritised enemies, once; it is not saved with the settings. | beschrieben |
| AutodutyChangeOperatingMode(StateCommandType, TargetingType) | Sets RSR's operating mode with a targeting type; the type only takes effect in the AutoDuty and TargetOnly modes. In PvP only Off is carried out. | beschrieben |
| AutodutyChangeOperatingModeWithOverrides(StateCommandType, TargetingType, TargetHostileType, SettingOverride, SettingOverride, SettingOverride) | Sets RSR's operating mode with a targeting type, used only in the AutoDuty and TargetOnly modes, and with overrides for hostile type, targeting the nearest enemy without a target, switching off after combat and NPC healing. | beschrieben |
| AutorotationActive() | = DataCenter.IsActivatedIPC() | abgeleitet |
| ChangeOperatingMode(StateCommandType) | Sets RSR's operating mode for another plugin. In PvP only Off is carried out; any other mode is logged and ignored. | beschrieben |
| ChangeOperatingModeWithOverrides(StateCommandType, TargetHostileType, SettingOverride, SettingOverride, SettingOverride) | Sets RSR's operating mode together with overrides for which enemies count as hostile, targeting the nearest enemy without a target, switching off after combat, and healing and raising friendly NPCs. In PvP only Off is carried out. | beschrieben |
| CreateOverrides(TargetHostileType, SettingOverride, SettingOverride, SettingOverride) | = new(targetHostileType, ToOverrideValue(targetFreely), ToOverrideValue(autoOffAfterCombat), ToOverrideValue(friendlyPartyNpcHealRaise)) | abgeleitet |
| DisableTargetFreelyOverride() | Takes back the override that lets RSR target the nearest enemy without a target. It does not forbid it: the user's TargetFreely setting applies again. | beschrieben |
| Dispose() | Removes the settings IPC and all functions offered to other plugins; a second call does nothing. | beschrieben |
| EnableTargetFreelyOverride() | Lets RSR target the nearest enemy when there is no target, even with the user's TargetFreely setting off, until the override is taken back. An override set with an operating mode still goes first. | beschrieben |
| GetDesiredPositional() | = (byte)ActionUpdater.DesiredPositional | abgeleitet |
| IPCProvider() | \_disposalTokens = EzIPC.Init(this, prefix: "RotationSolverReborn"); | abgeleitet |
| OtherCommand(OtherCommandType, string) | Runs one of RSR's other chat commands, such as settings, rotations or inserting an action, with the given text as its arguments. Ignored in PvP. | beschrieben |
| RemoveBlacklistNameID(uint) | Removes an enemy name id from the list of enemies not to attack; logs a warning when it was not in it. | beschrieben |
| RemovePriorityNameID(uint) | Removes an enemy name id from the list of prioritised enemies; logs a warning when it was not in it. | beschrieben |
| Test(string) | PluginLog.Debug($"IPC Test! Param:{param}"); | abgeleitet |
| ToOverrideValue(SettingOverride) | = setting switch { SettingOverride.ForceOn =\> true, SettingOverride.ForceOff =\> false, \_ =\> null, } | abgeleitet |
| TriggerSpecialState(SpecialCommandType) | Starts a special state such as burst or area healing for the duration set in the settings, without a toast. Ignored in PvP. | beschrieben |
| TriggerSpecialStateWithDuration(SpecialCommandType, float) | Starts a special state for the given number of seconds instead of the configured duration. Ignored in PvP and when the duration is not a positive number, except for EndSpecial, which ends the state. | beschrieben |

## IPCSubscriber_Common

Holds what all IPC connections share: whether another plugin is loaded, and the removal of IPC bindings. (beschrieben)

[IPCSubscriber.cs](../../RotationSolver/Integrations/IPC/IPCSubscriber.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| DisposeAll(EzIPCDisposalToken\[\]) | Disposes every IPC binding; one that fails is logged and does not stop the rest. | beschrieben |
| IsReady(string) | Returns whether a plugin with this internal or display name is loaded, upper or lower case alike. The answer is kept for one second. | beschrieben |

## MappingTheRealm_IPCSubscriber

Concept 03, "Arenagrenzen ohne BossMod-Modul" (A1670): MappingTheRealm replaces vnavmesh. Its bridge for vnavmesh's channels leaves out Query.Mesh.IsPointOnMesh, so its own channels are asked (PunishXIV/MappingTheRealm ef0706ecf, TravelHost.NavigationEndpoints). (1× bestätigt)

[MappingTheRealm_IPCSubscriber.cs](../../RotationSolver/Integrations/IPC/MappingTheRealm_IPCSubscriber.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Dispose() | = IPCSubscriber\_Common.DisposeAll(\_disposalTokens) | abgeleitet |
| IsEnabled | = IPCSubscriber\_Common.IsReady("MappingTheRealm") | abgeleitet |

## Navmesh_IPCSubscriber

Concept 03, "Arenagrenzen ohne BossMod-Modul" (A934): vnavmesh's mesh, built from the zone's collision, says whether a landing point has floor under it (awgil/ffxiv\_navmesh 38d2a24, IPCProvider). (1× bestätigt)

[Navmesh_IPCSubscriber.cs](../../RotationSolver/Integrations/IPC/Navmesh_IPCSubscriber.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Dispose() | = IPCSubscriber\_Common.DisposeAll(\_disposalTokens) | abgeleitet |
| IsEnabled | = IPCSubscriber\_Common.IsReady("vnavmesh") | abgeleitet |

## Wrath_IPCSubscriber

Holds the IPC connection to WrathCombo, through which RSR takes a lease and switches Wrath's auto rotation off so that both do not act at once. Its enums mirror Wrath's own. (beschrieben)

[IPCSubscriber.cs](../../RotationSolver/Integrations/IPC/IPCSubscriber.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| CheckResult(SetResult) | Returns true when WrathCombo accepted a request. An invalid lease is dropped and a new one requested, a blacklisted one is only dropped; both return false. | beschrieben |
| DisableAutoRotation() | Switches WrathCombo's auto rotation off through a lease, at most once a second. Does nothing when Wrath is not loaded, its auto rotation is already off or no lease is granted. | beschrieben |
| Dispose() | Gives the lease back to WrathCombo and removes the IPC bindings. | beschrieben |
| DoThing(Func\<SetResult\>) | Runs a request to WrathCombo and returns whether it was accepted. When the lease was invalid and a new one was granted, the request runs a second time. | beschrieben |
| IsEnabled | = IPCSubscriber\_Common.IsReady("WrathCombo") | abgeleitet |
| LeaseCancelled(CancellationReason, string) | \_curLease = null; | abgeleitet |
| Register() | Makes sure RSR holds a lease from WrathCombo and returns whether it does. Asks for a new one only every few seconds and only while Wrath is loaded. | beschrieben |
| Release() | Gives the lease back to WrathCombo and forgets it, even when the call fails; does nothing without one. | beschrieben |

## Wrath_IPCSubscriber.AutoRotationConfigOption

Lists the options of WrathCombo's auto rotation with the numbers Wrath uses in its IPC. (beschrieben)

[IPCSubscriber.cs](../../RotationSolver/Integrations/IPC/IPCSubscriber.cs)

## Wrath_IPCSubscriber.CancellationReason

One of WrathUserManuallyCancelled, LeaseePluginDisabled, WrathPluginDisabled, LeaseeReleased, AllServicesSuspended. (abgeleitet)

[IPCSubscriber.cs](../../RotationSolver/Integrations/IPC/IPCSubscriber.cs)

## Wrath_IPCSubscriber.DPSRotationMode

Lists how WrathCombo's auto rotation picks a damage target, with the numbers Wrath uses in its IPC. (beschrieben)

[IPCSubscriber.cs](../../RotationSolver/Integrations/IPC/IPCSubscriber.cs)

## Wrath_IPCSubscriber.HealerRotationMode

One of Manual = 0, Highest\_Current = 1, Lowest\_Current = 2. (abgeleitet)

[IPCSubscriber.cs](../../RotationSolver/Integrations/IPC/IPCSubscriber.cs)

## Wrath_IPCSubscriber.SetResult

Lists WrathCombo's answers to a request to change a setting; only Okay and OkayWorking mean success. (beschrieben)

[IPCSubscriber.cs](../../RotationSolver/Integrations/IPC/IPCSubscriber.cs)
