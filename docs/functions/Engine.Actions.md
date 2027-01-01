# Engine.Actions

<!-- Written by function_docs.py; changes here are overwritten. -->

Eine Aktion des Spiels: Grunddaten, Abklingzeit, Zielwahl und die Prüfung, ob sie jetzt einsetzbar ist.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

## ActionConfig

User config. (1× bestätigt)

[ActionConfig.cs](../../RotationSolver/Engine/Actions/ActionConfig.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| IsEnabled | Gets or sets whether the user has this action switched on. The getter returns true for every action while IBaseAction.ForceEnable is set, whatever is stored. | beschrieben |
| IsIntercepted | { get =\> \_isIntercepted; set =\> \_isIntercepted = value; } | abgeleitet |
| IsRestrictedDOT | { get =\> \_isRestrictedDOT; set =\> \_isRestrictedDOT = value; } | abgeleitet |

## ActionCooldownInfo

The action cooldown information. (1× bestätigt)

[ActionCooldownInfo.Universal.cs](../../RotationSolver/Engine/Actions/ActionCooldownInfo.Universal.cs) · [ActionCooldownInfo.cs](../../RotationSolver/Engine/Actions/ActionCooldownInfo.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| ActionCooldownInfo(IBaseAction) | Initializes a new instance of the ActionCooldownInfo struct. | 1× bestätigt |
| ChargeReturned | Concept 03, "Bodenaktionen und Notfallheilungen erst, wenn sie ganz bereit sind" (A1717): whether one charge is back to the full, which HasOneCharge reports half a second early, as the game does for its queue. | beschrieben |
| CooldownCheck(bool, byte) | True while cooldown, kept charges and animation lock let the action go; otherwise writes the reason to CooldownRefusal. | beschrieben |
| CoolDownDetail | Gets the cooldown detail. | 1× bestätigt |
| CurrentCharges | Gets the current number of charges. | 1× bestätigt |
| ElapsedAfter(float) | True while the recast runs and has already run for at least time seconds, less the rest of the running GCD. False when the action is fully ready. | beschrieben |
| ElapsedAfterGCD(uint, float) | True while the recast runs and has already run for at least gcdCount GCDs plus offset seconds, less the rest of the running GCD. False when the action is fully ready. | beschrieben |
| ElapsedOneChargeAfter(float) | True while the recast runs and the current charge's recast had already run for at least time seconds when the running GCD began. False when the action is fully ready; it does not say that a charge has come back. | beschrieben |
| ElapsedOneChargeAfterGCD(uint, float) | True while the recast runs and the current charge's recast had already run for at least gcdCount GCDs plus offset seconds when the running GCD began. False when the action is fully ready; it does not say that a charge has come back. | beschrieben |
| FightEndsBeforeKeptChargesGo() | Concept 03, "F · Über den Augenblick hinaus", K2 (A916): charges kept for later go when the boss - the last enemy in range - dies by its corrected time to kill before they would cap and before the own damage buff opens another window … | 1× bestätigt |
| FullCharges | = Math.Max(ActionManager.GetMaxCharges(\_action.Info.AdjustedID, 100), (ushort)1) | abgeleitet |
| HasOneCharge | Gets a value indicating whether the action has at least one charge. | 1× bestätigt |
| ICooldown.RecastTimeElapsedRaw | = RecastTimeElapsedRaw | abgeleitet |
| ICooldown.RecastTimeOneChargeRaw | = RecastTimeOneChargeRaw | abgeleitet |
| IsCoolingDown | Gets a value indicating whether the action is cooling down. | 1× bestätigt |
| JustUsedAfter(float) | True while the last use lies less than time seconds back, the rest of the running GCD added. | beschrieben |
| MaxCharges | Gets the maximum number of charges. | 1× bestätigt |
| ReadyWithin(float) | True while one charge stands ready within seconds from now; a negative span asks for now. | beschrieben |
| RecastTime | Gets the total recast time. | **verlässlich** |
| RecastTimeElapsed | Gets the elapsed recast time minus the default GCD remain. | 1× bestätigt |
| RecastTimeElapsedOneCharge | Gets the elapsed recast time for one charge minus the default GCD elapsed. | 1× bestätigt |
| RecastTimeElapsedOneChargeRaw | Gets the raw elapsed recast time for one charge. | 1× bestätigt |
| RecastTimeElapsedRaw | Gets the raw elapsed recast time. | 1× bestätigt |
| RecastTimeOneChargeRaw | Gets the raw recast time for one charge. | **verlässlich** |
| RecastTimeRemain | Gets the seconds until the recast group's whole recast has run: for an action with charges until all of them are back, those of higher levels included, not until the next one. | beschrieben |
| RecastTimeRemainOneCharge | Gets the remaining recast time for one charge minus the default GCD remain. | 1× bestätigt |
| RecastTimeRemainOneChargeRaw | Gets the raw remaining recast time for one charge. | 1× bestätigt |
| RefuseCooldown(string) | Records which part of the cooldown check refused, for the reason CanUse reports, and always returns false. | beschrieben |
| RemainToFull | Seconds until every charge the player's synced level has is back. The game's recast also counts the charges of the levels above it, which never come there; with them a charge ready since long reads as one still missing. | 1× bestätigt |
| WillHaveOneCharge(float) | True while the action has a charge or gets one within remain seconds, counted from the next GCD, not from now. False while DowntimeHold keeps the action back for longer than that, even with a charge ready. | beschrieben |
| WillHaveOneChargeGCD(uint, float) | True while the action has a charge or gets one within gcdCount GCDs plus offset seconds, counted from the next GCD. False while DowntimeHold keeps the action back for longer than that, even with a charge ready. | beschrieben |
| WillHaveXCharges(uint, float) | True while the action has the given number of charges or gets them within remain seconds, counted from the next GCD, not from now. False when the number is above MaxCharges. | beschrieben |
| WillHaveXChargesGCD(uint, uint, float) | Determines whether the action will have the specified number of charges after the given GCD count and offset. True if the action will have the specified number of charges; otherwise, false. | 1× bestätigt |

## ActionSetting

Setting from the developer. (1× bestätigt)

[ActionSetting.cs](../../RotationSolver/Engine/Actions/ActionSetting.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| CanTarget | Can the target be targeted. | beschrieben |
| TargetType | Gets the strategy to choose the target: IBaseAction.TargetOverride while a path sets one, else the action's own type; a BeAttacked override counts only for friendly actions. The setter writes only the own type. | beschrieben |

## AreaCount

How many enemies an area attack needs before it brings more than the single target attack it stands in for, by the potencies the tooltips state at the level played (concept 03, "C3 · AoE-vs-ST-Verzweigung", A1465). One fixed number is wrong for most of them: both sides grow at different levels, and a duty played under a level sync goes back to the lower ones. (1× bestätigt)

[AreaCount.cs](../../RotationSolver/Engine/Actions/AreaCount.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| FinisherGoesFirst(IBaseAction, IBaseAction) | Whether the last step of a begun single target combo beats one GCD of area on the enemies it would hit: by potency alone, or because it fills the gauge faster while the area reaches no more than the number it asks for. | beschrieben |
| FollowsPotency(IBaseAction) | Whether the number of action follows from the potencies until the player sets one. | 1× bestätigt |
| Index() | Builds the lookup from every area action id, in all its versions and combo steps, to the exchange it belongs to. | beschrieben |
| Learned(ActionID\[\]) | Returns the last action of a list, ordered by level, that the player's synced level has, or null when none is learned. | beschrieben |
| Of(IBaseAction) | The number of enemies action has to reach: the player's own number where one is set, otherwise the one that follows from the potencies, or the default for an action without an exchange. | 1× bestätigt |
| RaijuGain() | What the Raiju that Raiton grants brings over the combo GCD it takes the place of, the combo with its stronger finisher from its side; 0 before Raiju is learned or where a text states no potency. | beschrieben |
| Situation(Exchange, ref float, ref float, ref float) | Changes the potencies by a status of the player, as the tooltips state it: Barrage replaces the area's potency and triples the single target one, Acceleration adds to Impact, a running Doton adds Hollow Nozuchi to the Ninja's area combo. | beschrieben |
| Tell(IBaseAction, int, float, float, float) | Writes the required number of enemies and its potencies to the trace, once per action until the level or the number changes. | beschrieben |
| TryAverage(ActionID\[\]\[\], out float, out float, out float) | What one GCD of a combo brings on the first and on every further enemy, over the steps the level has. | 1× bestätigt |
| TryFigures(uint, Exchange, out Figures) | Gets the potency per GCD of an area attack and of the single target one it replaces at the synced level, cached per action and level. False when either side has no learned step or a tooltip states no potency. | beschrieben |

## AreaCount.Exchange

One area attack or combo and the single target one it replaces: every step with its versions in the order they are learned; the last learned one counts. (1× bestätigt)

[AreaCount.cs](../../RotationSolver/Engine/Actions/AreaCount.cs)

## AreaCount.Figures

The potency per GCD of both sides at one level; RaiseOnly where the single target side fills its gauge faster, whose worth no tooltip names. (1× bestätigt)

[AreaCount.cs](../../RotationSolver/Engine/Actions/AreaCount.cs)

## BaseAction

The base action for all actions. (1× bestätigt)

[BaseAction.Channels.cs](../../RotationSolver/Engine/Actions/BaseAction.Channels.cs) · [BaseAction.TankProtection.cs](../../RotationSolver/Engine/Actions/BaseAction.TankProtection.cs) · [BaseAction.TimeToKill.cs](../../RotationSolver/Engine/Actions/BaseAction.TimeToKill.cs) · [BaseAction.Universal.cs](../../RotationSolver/Engine/Actions/BaseAction.Universal.cs) · [BaseAction.cs](../../RotationSolver/Engine/Actions/BaseAction.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AdjustedID | = Info.AdjustedID | abgeleitet |
| BackBefore(float) | Whether this action, pressed now, is ready again before the next tankbuster on the player needs it: a charge left after the press, or one charge's recast over before the hit less what of the action's own duration must stand before it … | 1× bestätigt |
| BaseAction(ActionID, bool) | Creates the action from its id: loads the game's row and sets up target, basic and cooldown info with fresh settings; the flag marks a duty action. Throws when the sheet has no such row. | beschrieben |
| BuildDefaultConfig() | Concept 03, "Ein Gruppen-Schadensbuff wartet, bis der laufende ganz abgelaufen ist": a second copy replaces the first, so every second the first still had is lost. | 1× bestätigt |
| CanUse(out IAction, bool, bool, bool, bool, bool, bool, bool, bool, byte, bool, TargetType, Func\<IBattleChara, bool\>?) | Tests whether the action may go now, in order: own state, cooldown, clipping, time to kill, a target (the member of AimedAt where a caller names one), then the holds of the defence, heal, raise and channel rules. | beschrieben |
| Config | Gives the player's stored settings of this action, creating them from the rotation's defaults when missing or while the debug reset is on. | beschrieben |
| DefaultConfig | Returns the rotation's own defaults for this action, built once and kept, as every CreateConfig here returns literal values. | beschrieben |
| DescribeQueued(uint) | = actionId == 0 ? "none" : $"#{actionId}" | abgeleitet |
| Description | = string.Empty | abgeleitet |
| EnoughLevel | = Info.EnoughLevel | abgeleitet |
| FollowsDefault(byte, byte?) | A stored value follows a changed default only while it is the old default, or none was recorded yet. | 1× bestätigt |
| HeldForTheNextFight(IBattleChara?) | Whether the action waits for the next fight because the enemies - or target - fall before its effect pays (concept 03, "Das Ende der Gruppe", A1292). Unknown while no loss is measured: then it does not wait. | 1× bestätigt |
| IAction.Cooldown | = Cooldown | abgeleitet |
| IconID | = Info.IconID | abgeleitet |
| ID | = Info.ID | abgeleitet |
| IsEnabled | { get =\> Config.IsEnabled; set =\> Config.IsEnabled = value; } | abgeleitet |
| IsIntercepted | { get =\> Config.IsIntercepted; set =\> Config.IsIntercepted = value; } | abgeleitet |
| IsRestrictedDOT | { get =\> Config.IsRestrictedDOT; set =\> Config.IsRestrictedDOT = value; } | abgeleitet |
| IsTimeToKillValid() | = !HeldForTheNextFight(null) | abgeleitet |
| LeavesSwiftcastAndHealsNow | Whether the action, by the game data, has no cast time - so it does not spend a running Swiftcast - and is no heal over time alone, which would heal only with its ticks (concept 11, "Die Regel", A1610). | 1× bestätigt |
| Level | = Info.Level | abgeleitet |
| MinHPFeature | { get =\> Config.MinHPFeature; set =\> Config.MinHPFeature = value; } | abgeleitet |
| MinHPPercent | { get =\> Config.MinHPPercent; set =\> Config.MinHPPercent = value; } | abgeleitet |
| Name | = Info.Name | abgeleitet |
| NoFightFollows(IBattleChara?) | No fight follows this one, so there is nothing to keep a cooldown for: target, or without one any enemy, is the last boss of the duty ( DataCenter.NoFightFollowsInThisDuty). | 1× bestätigt |
| ReachesAny(TargetResult, List\<IBattleChara\>) | A929 (concept 07, "Der Heil-GCD für ein Mitglied der kritischen Klasse"): the target is one of them, or an area heal covers one. | 1× bestätigt |
| RecordOwnPress(uint, ulong) | Records an own press when it leaves: remembers it as RSR's queued press when the game queued it, and tells the tankbuster plan (which counts it before the server confirms), the sleep watch and the deep dungeon crowd watch. | beschrieben |
| SafetyMayEndAChannel(uint) | The paths that answer a safety call, and the player's own press: they may end a damage channel (A380). | 1× bestätigt |
| SkipPositionSafetyCheck | { get =\> Config.SkipPositionSafetyCheck; set =\> Config.SkipPositionSafetyCheck = value; } | abgeleitet |
| SortKey | = Cooldown.CoolDownGroup | abgeleitet |
| SyncTimeToKill(ActionConfig) | Carries the default "Time to kill" into the stored setting. | 1× bestätigt |
| TimeToKillAsked | The "Time to kill" the single target is asked for now; zero where the caller skips the check. | 1× bestätigt |
| ToString() | = Name | abgeleitet |
| Use() | Sends the action to the game at the Target its last CanUse stored: the position for a ground area, else that object, or the player if none is set. | beschrieben |
| UseAheadOfQueue() | Runs the emergency heal ability, or the mitigation in the last gap before a hit, now (concept 07, "Hinter dem eingereihten GCD", A1036). | beschrieben |

## BaseItem

The item usage. (1× bestätigt)

[BaseItem.Universal.cs](../../RotationSolver/Engine/Actions/BaseItem.Universal.cs) · [BaseItem.cs](../../RotationSolver/Engine/Actions/BaseItem.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AdjustedID | Item Id | 1× bestätigt |
| BaseItem(Item) | Create by item. | 1× bestätigt |
| BaseItem(uint) | Create by row. | 1× bestätigt |
| CanUse(out IAction, bool) | Can Use this item. | 1× bestätigt |
| CanUseThis | True while the item class's own condition lets it go, such as the global potion setting; true unless a class overrides it. Only one part of CanUse, which also asks the switch, the bag, the game's status and ItemCheck. | beschrieben |
| Config | The item configs. | 1× bestätigt |
| Description | Returns an empty string for every item; there is no description. | beschrieben |
| EnoughLevel | Returns true for every item; the level the item needs is not checked here. | beschrieben |
| HasIt | Tells whether the player's inventory holds at least one of the item, in normal or high quality. False while the game's inventory cannot be read. | beschrieben |
| ID | Item Id. | 1× bestätigt |
| IsActionSequencer | Returns false for every item; nothing overrides or reads it. | beschrieben |
| IsEnabled | Is item enabled. | 1× bestätigt |
| IsIntercepted | { get =\> Config.IsIntercepted; set =\> Config.IsIntercepted = value; } | abgeleitet |
| IsRestrictedDOT | { get =\> Config.IsRestrictedDOT; set =\> Config.IsRestrictedDOT = value; } | abgeleitet |
| Level | Returns 0 for every item; it is not the level the item sheet asks for. | beschrieben |
| MinHPFeature | Gets or sets the stored value of the item's min HP switch. Nothing reads it for an item: CanUse does not check it and the action list shows it only for actions. | beschrieben |
| MinHPPercent | { get =\> Config.MinHPPercent; set =\> Config.MinHPPercent = value; } | abgeleitet |
| RecastSeconds | How long until any medicine can be used again after this one (Item.Cooldowns: 300 s for the gemdraughts, 75 s for an HP potion), without the tenth a high-quality one saves. | 1× bestätigt |
| SkipPositionSafetyCheck | Items never move the character; this is always false. | 1× bestätigt |
| SwitchForAllJobs | Whether this item's switch holds for every job at once (A635). | 1× bestätigt |
| ToString() | To String. | 1× bestätigt |
| TracePress() | Writes to the trace that an item was used, with its quality as far as a high quality one is still in the bag, and the area. | beschrieben |
| TraceRefusal() | Writes to the trace that the game refused an item, with its status code for both qualities, once per item and area in a session. | beschrieben |
| Use() | Use this item. | 1× bestätigt |
| UseItem() | Asks the game to use the item, the high quality one first: on the player, a Phoenix Down on the picked dead member. Returns the game's answer; false without a player, an item or, for the feather, a dead member. | beschrieben |

## BaseItem.ItemCooldown

Reads the recast of an item from the game's action manager, by its normal quality id. An item has no charges: both charge counts are always 0. (beschrieben)

[BaseItem.cs](../../RotationSolver/Engine/Actions/BaseItem.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| ICooldown.CurrentCharges | = 0 | abgeleitet |
| ICooldown.IsCoolingDown | True while the item's recast runs; false without an action manager. | beschrieben |
| ICooldown.MaxCharges | = 0 | abgeleitet |
| ICooldown.RecastTimeElapsedRaw | Gives the seconds of the item's recast that have passed, 0 without an action manager. | beschrieben |
| ICooldown.RecastTimeOneChargeRaw | Gives the item's full recast in seconds as the game reports it, 0 without an action manager. | beschrieben |

## DotEffect

The damage over time effect an action applies through ActionSetting.TargetStatusProvide, used to time refreshes from the target's DoT ticks and time to kill. (1× bestätigt)

[DotEffect.cs](../../RotationSolver/Engine/Actions/DotEffect.cs)

## ForceEnableScope

Lets actions pass although they are switched off or held by the rotation's own check while the scope lasts. Disposing always turns this off, also inside an outer scope. (beschrieben)

[ForceEnableScope.cs](../../RotationSolver/Engine/Actions/ForceEnableScope.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Dispose() | IBaseAction.ForceEnable = false; | abgeleitet |
| ForceEnableScope() | IBaseAction.ForceEnable = true; | abgeleitet |

## HpPotionItem

An HP potion, or a regeneration potion of special content. Usable with the setting on, when the player's health is below the set share and at least as much HP is missing as the potion restores. (beschrieben)

[HpPotionItem.Universal.cs](../../RotationSolver/Engine/Actions/HpPotionItem.Universal.cs) · [HpPotionItem.cs](../../RotationSolver/Engine/Actions/HpPotionItem.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| CanUse(out IAction, bool) | Lets this potion go when the player is alive, his health is at or below the potion threshold and he misses at least what it restores. | beschrieben |
| CanUseEmergency(out IAction) | Emergency variant for a confirmed incoming tankbuster: the normal CanUse only reacts to already-low current HP, but a tankbuster can exceed current HP even when it's above the configured reactive threshold. | 1× bestätigt |
| CanUseThis | = Service.Config.UseHpPotions | abgeleitet |
| DescribeBlock() | Names the first condition of the item itself that stops this potion - global setting, its switch, the bag, no player, the health threshold, missing health below what it heals, the game's refusal - or "ready". | beschrieben |
| FallsBeforeTheNextWeave() | With no healer alive the player falls before the next weave window, a GCD on: nobody else turns the measured fall around, and a potion that misses this window comes too late. | beschrieben |
| HasHq | Whether the bag holds the HQ form, which UseItem prefers. | 1× bestätigt |
| HpPotionItem(Item) | Reads share and cap of the healing for both qualities from the item's action, and whether it is one of the special content's regeneration potions. | beschrieben |
| IsContentRegenerationId(uint) | Whether the item is one of ContentRegenerationIds. | 1× bestätigt |
| ItemLevel | The potion's item level from the Item sheet - its grade. Decides between two potions that restore the same amount here: the lower grade goes first. | 1× bestätigt |
| MaxHp | What this potion restores here and now, for the form that will actually be drunk: UseItem takes the HQ one whenever the bag holds one, else the NQ one, and the two state different figures (Super-Potion 25 % against 20 %). | 1× bestätigt |
| SwitchForAllJobs | = true | abgeleitet |
| ThresholdHealthRatio() | The player's health that "Use HP potions below this HP" reads (concept 03, "Die Schwelle nach der Vorhersage, wo kein Heiler lebt", A641, A1732): now, or 0 where he falls before the next weave window. | beschrieben |

## IAction

Represents an action that can be performed. (1× bestätigt)

[IAction.cs](../../RotationSolver/Engine/Actions/IAction.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AdjustedID | Gets the adjusted ID of this action. | 1× bestätigt |
| Cooldown | Gets the cooldown information for this action. | 1× bestätigt |
| ID | Gets the ID of this action. | 1× bestätigt |
| MinHPFeature | Gets or sets a value indicating whether this action is restricted by min HP. | 1× bestätigt |
| MinHPPercent | The target's health share (0..1) above which the action may be used; read only while MinHPFeature is on. | beschrieben |
| SkipPositionSafetyCheck | When true, the BossModReborn position-safety check is skipped for this action. | **verlässlich** |
| SortKey | Gets the key used for sorting this action. | 1× bestätigt |
| Use() | Uses the action. True if the action was successfully used; otherwise, false. | 1× bestätigt |

## IBaseAction

The interface of the base action. (1× bestätigt)

[IBaseAction.Universal.cs](../../RotationSolver/Engine/Actions/IBaseAction.Universal.cs) · [IBaseAction.cs](../../RotationSolver/Engine/Actions/IBaseAction.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Action | The action itself. | 1× bestätigt |
| ActionPreview | While true, CanUse only previews the next action: it skips the casting check and leaves the action's EndSpecial mark alone. | beschrieben |
| AimedAt | Set while a rotation that chooses the member itself asks only whether the action is ready, and gives it its target afterwards: every central check judges the action on this member (concept 13, "Das Ziel, das eine Rotation selbst setzt" … | beschrieben |
| AllEmpty | While true, every CanUse may spend the last charge, as if usedUp had been passed. | beschrieben |
| AllowedDefenceOnSelf | The planned mitigations that stay free while HoldDefenceOnSelf holds the rest; null holds all. | 1× bestätigt |
| AreaDefenceRunning | Set while the area defence path runs: the hold above then spares what reaches beyond the player. | 1× bestätigt |
| AsWithSwiftcast | Set while the raise path asks whether a raise goes once Swiftcast runs: what keeps only a cast back - walking, a knockback, a hit that lands first - does not count, and a needed instant-cast status counts as there (concept 11, "Im Laufen … | 1× bestätigt |
| AutoHealCheck | While true, a heal only takes a member below the heal ratio as its reason; the heal paths set it unless the player ordered the heal. | beschrieben |
| CanUse(out IAction, bool, bool, bool, bool, bool, bool, bool, bool, byte, bool, TargetType, Func\<IBattleChara, bool\>?) | True while the action can be used now; the skip parameters leave out single checks. act is always the action itself, also on false. Writes state: PreviewTarget on the target search, and Target when it returns true. | beschrieben |
| CommandedDefenceRunning | Set while the single defence runs under the player's command: the hold above spares that path, and only that path - he commanded a defence, not every one (concept 09). | 1× bestätigt |
| Config | The current setting for this action. | 1× bestätigt |
| Cooldown | The cd information. | 1× bestätigt |
| CriticalHealTargets | Set while the heal path asks its GCDs only for a heal that reaches a member in the critical class: any other target is refused (concept 07, "Der Heil-GCD für ein Mitglied der kritischen Klasse", A929). | **verlässlich** |
| ForceEnable | While true, actions count as enabled and skip the rotation's check and several holds. Set through ForceEnableScope. | beschrieben |
| HealPathRunning | Set while a heal path runs: the hold above spares it (a tank Superbolide left at 1 HP needs the heal in Heart of Corundum). Its own flag, because TargetOverride can outlive its path. | 1× bestätigt |
| HealRatioOverride | The line AutoHealCheck filters at in place of each action's own heal ratio; null keeps the action's. | 1× bestätigt |
| HealsAtOnceOnly | Set while the heal abilities are asked for a member in the critical class: one that heals only with its ticks to come is refused, and the job's heal path goes on to its next (concept 07, "Die Notfallheilung zwischen zwei Zaubern", A1687). | **verlässlich** |
| HeldForTheNextFight(IBattleChara?) | = this is BaseAction own && own.HeldForTheNextFight(target) | abgeleitet |
| HoldDefenceOnSelf | Set for a whole cycle of the rotation while a measured tankbuster's plan, or an invulnerability that keeps the hit off, makes the player's own defence unneeded: true rejects every rated defence aimed at him outside the heal paths, except … | 1× bestätigt |
| IgnoreClipping | While true, there is no GCD to delay, so abilities also pass inside the window kept free before the next GCD. | beschrieben |
| IgnoreRotationChecks | Set while the way out of a GCD stall asks the rotation's damage GCDs without the rotation's own conditions (ActionCheck, RotationCheck); every central check stays (concept 03, "Dynamische Rotation", D2, A930). | 1× bestätigt |
| Info | The basic information of this action. | 1× bestätigt |
| InstantHealOnly | Set beside it while a running Swiftcast is kept for a raise: only a heal GCD without a cast time that heals at once answers, as it leaves the Swiftcast to the raise (concept 11, "Die Regel", A1610). | 1× bestätigt |
| KeepDefenceForTankbusterIn | Set for a cycle while the single defence is open only because no healer is alive and an enemy attacks the player: seconds until the next tankbuster on him is due (positive infinity: none). | 1× bestätigt |
| LimitBreakPathRunning | Set only while the Limit Break path of a party without other players runs (concept 03, "Limit Break allein", A628): upstream's block of every Limit Break in the basic check (54fba5714) stays for all other paths. | 1× bestätigt |
| NoFightFollows(IBattleChara?) | = this is BaseAction own && own.NoFightFollows(target) | abgeleitet |
| PlacesWhileMoving | Set while a rotation asks for an area on the ground whose own option says it goes while the player moves: the general switch for that does not hold it (concept 07, "Bodenflächen dort, wo die Gruppe steht", A1564). | 1× bestätigt |
| PreviewTarget | The target for preview. | **verlässlich** |
| ProtectiveChoices | The ids a heal or defence path found usable in this cycle of the rotation, cleared where the cycle begins. | 1× bestätigt |
| ProtectivePathRunning | Whether the path running now heals or defends: the heal paths, the area defence, the single defence. | 1× bestätigt |
| PullPreparationOnly | Set while the rotation's countdown path is asked before the first GCD of a pull without a countdown: only an action that states no damage and does not move the player may answer (concept 03, "Den Kampf eröffnen", pull without a countdown … | **verlässlich** |
| ResetOverrides() | Puts the flags a rotation path sets for its actions back to their rest values, between passes of the rotation. ActionPreview and the flags of the other file part are not among them, except the heal ratio. | beschrieben |
| SelfProtectionHitsMe | Set by the defence dispatch while a defence path runs: whether the hit that opened it reaches the player. False rejects the actions that protect only him (concept 13, A233); null outside the paths. | 1× bestätigt |
| Setting | The setting to use this action. | 1× bestätigt |
| ShouldEndSpecial | Copied by CanUse into the action it checks: while true, using that action ends the player's running special command. | beschrieben |
| Target | The target to use on. | 1× bestätigt |
| TargetInfo | The information about the target. | 1× bestätigt |
| TargetOverride | The target type that replaces every action's own while a path of the rotation runs (heal, dispel, raise and others); null when none does. | beschrieben |
| TimeToKillAsked | = this is BaseAction own ? own.TimeToKillAsked : Config.TimeToKill | abgeleitet |

## IBaseItem

The base item. (**verlässlich**)

[IBaseItem.cs](../../RotationSolver/Engine/Actions/IBaseItem.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| A4 | The extra parameter handed to the game when the item is used, 65535 for nearly every item. A Phoenix Down ignores it. | beschrieben |
| CanUse(out IAction, bool) | The item can be used. | 1× bestätigt |
| HasIt | Has this item. | 1× bestätigt |

## ICooldown

The cd information. (1× bestätigt)

[ICooldown.cs](../../RotationSolver/Engine/Actions/ICooldown.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| CurrentCharges | The current charges. | 1× bestätigt |
| IsCoolingDown | Is still in cooling down. | 1× bestätigt |
| MaxCharges | The mac charges. | 1× bestätigt |
| RecastTimeElapsedRaw | The seconds of the running recast that have passed, as the game holds them. | beschrieben |
| RecastTimeOneChargeRaw | The recast of one charge in seconds as the game holds it. | beschrieben |

## ItemConfig

The item config. (1× bestätigt)

[ItemConfig.cs](../../RotationSolver/Engine/Actions/ItemConfig.cs)

## MedicineItem

A tincture that raises one main attribute. Usable where the job's tincture setting allows it and while no channel that is to be kept runs. (beschrieben)

[MedicineItem.Tincture.cs](../../RotationSolver/Engine/Actions/MedicineItem.Tincture.cs) · [MedicineItem.cs](../../RotationSolver/Engine/Actions/MedicineItem.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| CanUseThis | True while no kept channel runs, which a tincture would end like an action (Flamethrower), and "Tincture usage" allows a tincture in this content. | beschrieben |
| EffectSeconds | How long the tincture's Medicated lasts, from the item's action (30 s for the gemdraughts). | 1× bestätigt |
| MedicineItem(Item) | Reads from the item's data which attribute the tincture raises; None for any other medicine. | beschrieben |
| SwitchForAllJobs | Switched for every job as an exclusion, like the potions (A645): whether a job drinks tinctures and where is its "Tincture usage"; which grade is a question of the item. | 1× bestätigt |

## MedicineType

The type of the medicine (1× bestätigt)

[MedicineItem.cs](../../RotationSolver/Engine/Actions/MedicineItem.cs)

## MpPotionItem

An MP potion. Usable with the setting on, when the player's MP is below the set share and at least as much MP is missing as the potion's stated amount. (beschrieben)

[MpPotionItem.Universal.cs](../../RotationSolver/Engine/Actions/MpPotionItem.Universal.cs) · [MpPotionItem.cs](../../RotationSolver/Engine/Actions/MpPotionItem.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| CanUse(out IAction, bool) | Whether this MP potion goes: the player is alive, his MP share is at or below the configured percentage, and at least the potion's full restore is missing, so none of it is wasted. | beschrieben |
| CanUseThis | = Service.Config.UseMpPotions | abgeleitet |
| HasHq | Whether the bag holds the HQ form, which UseItem prefers. | beschrieben |
| MaxMp | The MP this potion restores in the form that will be drunk: UseItem takes the HQ one whenever the bag holds one, else the NQ one (concept 03, "Die Menge der Fassung, die er trinkt", A1694). | beschrieben |
| MpPotionItem(Item) | Reads the potion's MP amounts of both qualities from the item's action. | beschrieben |
| SwitchForAllJobs | = true | abgeleitet |

## PhoenixDownItem

The Phoenix Down as an item that raises the picked dead member. Goes with the setting on, optionally only while no raiser lives, when the game accepts the body and nothing is expected to break the feather's cast. (beschrieben)

[PhoenixDownItem.cs](../../RotationSolver/Engine/Actions/PhoenixDownItem.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| CanUseThis | True when the Phoenix Down setting is on and a dead member is picked; with the option for no living raiser on, only while nobody alive, the player included, could raise. | beschrieben |
| CastCanFinish() | Whether the feather's cast can run to its end. | 1× bestätigt |
| PhoenixDownItem(Item) | Reads the feather's cast time in seconds and sets its check: a dead member the game accepts it on, and a cast that can run to its end. | beschrieben |
| PlayerOutlivesTheCast | Whether the player is expected to live through the feather's cast: his health is not falling on balance, or the self-correcting forecast puts his fall past the cast ( ObjectHelper.GetCorrectedTTK). | beschrieben |
| RaisePending | A raise with this feather is due: the setting allows it, a feather is in the bag, and the game would take it on the body RSR picked - its recast included, which the feather shares with every medicine. | 1× bestätigt |
| SwitchForAllJobs | = true | abgeleitet |
| TargetAcceptsTheFeather(IBattleChara) | Would the game let this feather go out on this corpse, right now? | 1× bestätigt |

## SpecialActionType

Specific action type for the action. (1× bestätigt)

[ActionSetting.cs](../../RotationSolver/Engine/Actions/ActionSetting.cs)

## TargetResult

The target result (1× bestätigt)

[ActionTargetInfo.cs](../../RotationSolver/Engine/Actions/ActionTargetInfo.cs)

## TargetType

Names whom an action goes to: sort orders for enemies, roles and special searches for members. The default value is Big, so an override of Big counts as none; the numeric order is part of the public package. (beschrieben)

[ActionTargetInfo.cs](../../RotationSolver/Engine/Actions/ActionTargetInfo.cs)
