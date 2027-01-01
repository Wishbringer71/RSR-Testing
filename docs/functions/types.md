# Typen von A bis Z

<!-- Written by function_docs.py; changes here are overwritten. -->

[Inhaltsverzeichnis](README.md)

| Typ | Was er ist | Seite |
|---|---|---|
| CustomRotation.AbilityStep | Stands for one step of the ability choice that answers with an action or false; lets the late-buff rule ask the same step a second time without the held buff. | [Rotations.Core](Rotations.Core.md#customrotationabilitystep) |
| AbsorbedDamage | What a barrier took of a hit (concept 13, "Der geschluckte Teil eines Treffers", A1281). | [Engine.Helpers](Engine.Helpers.md#absorbeddamage) |
| AccentColorSearch | Setting control for the accent colour: a row of preset swatches plus a free colour, instead of a single colour field. | [UI.SearchableConfigs](UI.SearchableConfigs.md#accentcolorsearch) |
| MiscUpdater.ActionBarSlotRef | One slot on a hotbar window, by the window's index in HotbarAddonHelper and the slot's position in it. Kept between searching for the slots and pulsing them. | [Updaters](Updaters.md#miscupdateractionbarslotref) |
| ActionBasicInfo | The action info for the Lumina.Excel.Sheets.Action. | [Engine.Actions.ActionBasicInfo](Engine.Actions.ActionBasicInfo.md#actionbasicinfo) |
| GameData:ActionCategoryGetter | Turns the ActionCategory sheet into the enum members of ActionCate for the GameData export. | [GameData.Getters.Actions](GameData.Getters.Actions.md#gamedataactioncategorygetter) |
| ActionConfig | User config. | [Engine.Actions](Engine.Actions.md#actionconfig) |
| ActionContextMenu | Adds an entry to the game's context menu of action windows that enables or disables the action last hovered, and saves the setting; active only with … | [UI](UI.md#actioncontextmenu) |
| ActionCooldownInfo | The action cooldown information. | [Engine.Actions](Engine.Actions.md#actioncooldowninfo) |
| GameData:ActionDutyRotationGetter | Emits the PvE actions shared by several jobs that are neither role, system nor limit break actions, as members of the generated DutyRotation class. | [GameData.Getters.Actions](GameData.Getters.Actions.md#gamedataactiondutyrotationgetter) |
| ActionEffectReading | How one entry of an action effect is read - its amount, whether it is damage, whether it lands on the source. | [Engine.Helpers](Engine.Helpers.md#actioneffectreading) |
| BestiaryHelper.ActionEffectType | XBMActionEffectType | [Engine.Helpers](Engine.Helpers.md#bestiaryhelperactioneffecttype) |
| ActionEventInfo | Represents information about a special action event. | [Configuration](Configuration.md#actioneventinfo) |
| BeirutaNIN.ActionExecutor | Signature of a step that tries to pick an action: true with the action, false with null. Used by the ninjutsu table and the AoE or single-target chooser. | [Rotations.Melee.Ninja](Rotations.Melee.Ninja.md#beirutaninactionexecutor) |
| GameData:ActionGetterBase | Base of the getters that export the Action sheet. | [GameData.Getters.Actions](GameData.Getters.Actions.md#gamedataactiongetterbase) |
| ActionHelper | Reads facts from an action's sheet row - cast time in seconds, category, recast group, whether it is a GCD, whether the current job has it - and tells whether … | [Engine.Helpers](Engine.Helpers.md#actionhelper) |
| ActionIcon | Draws RSR actions as clickable icons with an optional cooldown display. | [UI](UI.md#actionicon) |
| GameData:ActionIdGetter | Turns the filtered Action sheet into the members of the ActionID enum, each with its Garland Tools link and effect text as XML documentation. | [GameData.Getters.Actions](GameData.Getters.Actions.md#gamedataactionidgetter) |
| ActionIdHelper | The helper for the action id. | [Engine.Helpers](Engine.Helpers.md#actionidhelper) |
| ActionLists | The built-in ids of enemy casts that need an answer: area damage, tankbusters, knockbacks, and casts during which attacks stop. | [Engine.Data.Resources](Engine.Data.Resources.md#actionlists) |
| ActionManagerEx | Applies the animation lock and cooldown delay tweaks to every action the client sends, whether RSR or the player used it. | [Engine.Helpers](Engine.Helpers.md#actionmanagerex) |
| ActionManagerHelper | Reads recast times and elapsed recast in seconds from the game's ActionManager, 0 while it is not available. | [Engine.Helpers](Engine.Helpers.md#actionmanagerhelper) |
| GameData:ActionMultiRotationGetter | Base for the getters of actions that no single combat job owns; IsADutyAction separates duty actions from role, PvP, system and limit break actions. | [GameData.Getters.Actions](GameData.Getters.Actions.md#gamedataactionmultirotationgetter) |
| ActionPenaltyWatch | When a status that damages every action - Pyretic, Causality - will land on the player: from the enemy casts whose landing has laid one on a party member … | [Engine.Helpers](Engine.Helpers.md#actionpenaltywatch) |
| ActionQueueManager | Hooks the game's UseAction, so that action presses in combat are caught and queued for RSR's rotation instead of being executed at once, depending on the … | [Updaters](Updaters.md#actionqueuemanager) |
| ActionRec | Represents an action record. | [Engine.Data](Engine.Data.md#actionrec) |
| GameData:ActionRoleRotationGetter | Emits the shared actions that are not duty actions - role actions, multi-job PvP actions and system actions - as members of the generated CustomRotation class. | [GameData.Getters.Actions](GameData.Getters.Actions.md#gamedataactionrolerotationgetter) |
| GameData:ActionRotationGetterBase | Base of the getters that emit actions as lazily created IBaseAction properties of a rotation class instead of enum members; subclasses choose the actions and … | [GameData.Getters.Actions](GameData.Getters.Actions.md#gamedataactionrotationgetterbase) |
| ActionSetting | Setting from the developer. | [Engine.Actions](Engine.Actions.md#actionsetting) |
| GameData:ActionSingleRotationGetter | Emits the actions belonging to one combat job for its generated rotation class; actions shared by several jobs are left out, except those of the shared … | [GameData.Getters.Actions](GameData.Getters.Actions.md#gamedataactionsinglerotationgetter) |
| ActionStatus | Values returned by ActionManager.GetActionStatus, and by ActionManager.GetActionInRangeOrLoS for its range and sight (LogMessage rows of the game). | [Engine.Data](Engine.Data.md#actionstatus) |
| ActionTargetInfo | The target info | [Engine.Actions.ActionTargetInfo](Engine.Actions.ActionTargetInfo.md#actiontargetinfo) |
| ActionTimelineManager | Manages action timeline data for timeline visualization | [Integrations.ActionTimeline](Integrations.ActionTimeline.md#actiontimelinemanager) |
| ActionTimelineWindow | Overlay window that scrolls the player's recent actions along a time axis: a lane for GCDs with cast bars, an optional one for oGCDs, and dots for auto-attacks. | [UI.Windows](UI.Windows.md#actiontimelinewindow) |
| ActionTooltip | An action's effect text as its tooltip shows it at the player's synced level: the client's effect text (ActionTransient, English sheet) evaluated by Dalamud's … | [Engine.Helpers.ActionTooltip](Engine.Helpers.ActionTooltip.md#actiontooltip) |
| ActionTracer | Writes per frame which actions CanUse tried, refused and accepted and what was chosen to actiontrace\_\*.log in the config folder's Traces directory, in files of … | [Engine.Helpers](Engine.Helpers.md#actiontracer) |
| ActionUpdater | Asks the current rotation for the next action each frame, tracks combat, movement and life times and Blue Mage and duty slots, and decides whether RSR may … | [Updaters](Updaters.md#actionupdater) |
| Watcher.ActorControlDelegate | Signature of the game function that handles control messages for a character, such as damage or healing ticks, cancelled casts and rejected actions. | [Engine](Engine.md#watcheractorcontroldelegate) |
| Service.ActorVfxCreateDelegate2 | Signature of the game function that creates a visual effect on a character: effect path, the character it sits on, a second object, and values passed on unread. | [Engine](Engine.md#serviceactorvfxcreatedelegate2) |
| CrucibleBoard.Ailment | The statuses BNpcResist states a resistance to, in its order (EXDSchema latest, 05.11.2026: ResistsSlow to ResistsDeath; the built Lumina reads them as … | [Engine.Helpers](Engine.Helpers.md#crucibleboardailment) |
| SleepInterruptWatch.Aim | The enemy cast the player's sleep is meant to stop: enemy, its kind, the action, when it ends and whether it can be interrupted; plus whether the sleep's cast … | [Engine.Helpers](Engine.Helpers.md#sleepinterruptwatchaim) |
| AllowTransparencyAttribute | Marks a colour setting that may keep its alpha value; without it the colour is made opaque when validated. | [Engine.Attributes](Engine.Attributes.md#allowtransparencyattribute) |
| AnimationLockTweak | Shortens the player's animation lock after instant actions by the measured part of the delay between request and server answer: the zone's least delay less the … | [Engine.Tweaks](Engine.Tweaks.md#animationlocktweak) |
| AnnouncedHitOnPlayer | An announced hit on the player: what it is, and in how many seconds it lands. | [Engine.Helpers](Engine.Helpers.md#announcedhitonplayer) |
| StateControlWindow.AoeOption | One AoE choice of the tab shown in Manual, with its label and tooltip. | [UI.Windows](UI.Windows.md#statecontrolwindowaoeoption) |
| ConfigTypes.AoEType | The type of AoE actions to use. | [Configuration](Configuration.md#configtypesaoetype) |
| DotPlanner.Applied | The own GCD whose status is on its way: at most one, since the status stands before the next GCD goes. | [Engine.Helpers](Engine.Helpers.md#dotplannerapplied) |
| Approach | Enemies that run to another enemy, when each arrives and whether its arrival reaches the player's side (concept 21, K3, "Gegner, die zu einem Verbündeten … | [Engine.Helpers](Engine.Helpers.md#approach) |
| RPR\_Reborn.ArcaneCircleOpener | One of Balance, ZeroGCD. | [Rotations.Melee.Reaper](Rotations.Melee.Reaper.md#rpr_rebornarcanecircleopener) |
| AreaCount | How many enemies an area attack needs before it brings more than the single target attack it stands in for, by the potencies the tooltips state at the level … | [Engine.Actions](Engine.Actions.md#areacount) |
| AreaDisplay | Concept 13, "Flächenanzeige: eine richtige Anzeige je Wirken" (A920, A921): each enemy area cast is shown by the one source that knows its shape, and no second … | [Engine.Helpers](Engine.Helpers.md#areadisplay) |
| Watcher.AreaLanding | One landing of an area action, from its report until every part of it is known: what it took from each member, and what it says about the action … | [Engine](Engine.md#watcherarealanding) |
| KillOrder.AreaRule | Whether an area attack may hit an enemy a kill rule holds. | [Engine.Helpers](Engine.Helpers.md#killorderarearule) |
| Watcher.AreaSeries | A listed cast that lands several times - a series of hits after one cast, Bodyweight Exorcism's four in three-second steps - is rated by what the whole series … | [Engine](Engine.md#watcherareaseries) |
| DataCenter.AreaShape | A920 (concept 13, "Flächenanzeige: eine richtige Anzeige je Wirken"): a circle or a line as the game lays it for an enemy cast - a line from the caster in the … | [Engine.State](Engine.State.md#datacenterareashape) |
| ArenaEdgeWatch | Concept 03, "Arenagrenzen ohne BossMod-Modul" (A935): the first runtime contact with a death wall - an enemy ring with no cast and no name in the action sheet … | [Engine.Helpers](Engine.Helpers.md#arenaedgewatch) |
| ArrivingStatuses | Holds the statuses actions of others have just laid and the status lists do not show yet: an action arrives 0.8 to 2.0 s before its status, and a second copy … | [Engine.Helpers](Engine.Helpers.md#arrivingstatuses) |
| Aspect | Represents the elemental or damage aspect of an action. | [Engine.Data](Engine.Data.md#aspect) |
| AssemblyLinkAttribute | An attribute to add the help and support link. | [Engine.Attributes](Engine.Attributes.md#assemblylinkattribute) |
| AST\_DefaultPVP | Rotation "Default PVP", a AstrologianRotation. | [Rotations.Healer.Astrologian](Rotations.Healer.Astrologian.md#ast_defaultpvp) |
| AST\_Reborn | Rotation "Reborn", a AstrologianRotation. | [Rotations.Healer.Astrologian](Rotations.Healer.Astrologian.md#ast_reborn) |
| AstrologianRotation | Holds what every Astrologian rotation shares: the cards and draw state from the job gauge, status checks, and the settings of all Astrologian actions in PvE … | [Rotations.Healer.Astrologian.AstrologianRotation](Rotations.Healer.Astrologian.AstrologianRotation.md#astrologianrotation) |
| AttackKinds | The kinds of attack a status turns back on its attackers, and the kinds an action or a job attacks with (concept 03, "Gegner mit Stacheln", A588, A1335). | [Engine.Helpers](Engine.Helpers.md#attackkinds) |
| AttackType | Represents the type of attack. | [Engine.Data](Engine.Data.md#attacktype) |
| AttackTypeKind | How a hit of an AttackType row meets the target's defences: physical (slashing, piercing, blunt, shot) or magic; any other row (breath, sound, limit break) … | [Engine.Data](Engine.Data.md#attacktypekind) |
| GNB\_Reborn.AuroraUsageStrategy | One of Fullusage, TankbusterTarget, SelfOnly. | [Rotations.Tank.Gunbreaker](Rotations.Tank.Gunbreaker.md#gnb_rebornaurorausagestrategy) |
| AutoAttackUpdater | Keeps the player's auto-attacks off while acting would do harm: hooks the game's auto-attack switch to refuse switching on, and switches running auto-attacks … | [Updaters](Updaters.md#autoattackupdater) |
| AutoDutyPlugin | Describes a plugin AutoDuty relies on by its name and repository address; the list on the AutoDuty page is made of these. | [UI.MainWindow](UI.MainWindow.md#autodutyplugin) |
| AutoHealCheckBox | Setting control for AutoHeal: the switch and, while it is on, a table of the eight HP thresholds for healing (area or single, ability or spell, with and … | [UI.SearchableConfigs](UI.SearchableConfigs.md#autohealcheckbox) |
| Wrath\_IPCSubscriber.AutoRotationConfigOption | Lists the options of WrathCombo's auto rotation with the numbers Wrath uses in its IPC. | [Integrations.IPC](Integrations.IPC.md#wrath_ipcsubscriberautorotationconfigoption) |
| AutoStatus | The status of auto. | [Engine.Data](Engine.Data.md#autostatus) |
| ActionTimelineWindow.Axis | The time scale of one frame: maps times and durations in seconds to screen pixels, with the horizontal position of now and the left and right edges. | [UI.Windows](UI.Windows.md#actiontimelinewindowaxis) |
| BardRotation | Provides the Bard base for rotations: gauge values, song durations, statuses and the settings of its PvE and PvP actions. | [Rotations.Ranged.Bard.BardRotation](Rotations.Ranged.Bard.BardRotation.md#bardrotation) |
| BaseAction | The base action for all actions. | [Engine.Actions](Engine.Actions.md#baseaction) |
| BaseItem | The item usage. | [Engine.Actions](Engine.Actions.md#baseitem) |
| BaseTrait | Represents a base trait with various properties and methods. | [Engine.Traits](Engine.Traits.md#basetrait) |
| BlueMageRotation.Basic | The set the guides take for granted and do not name (concept 22, "Das Grundset", A1355). | [Rotations.Limited.BlueMage](Rotations.Limited.BlueMage.md#bluemagerotationbasic) |
| BasicWarningHelper | Adds texts to the system warnings the plugin shows the user. | [Engine.Helpers](Engine.Helpers.md#basicwarninghelper) |
| BeastmasterAffinity | The affinities of Beastmaster combos and familiars: the four of the compass plus Sunstrider and Moonstalker, by their job gauge value. | [Rotations.Limited.Beastmaster](Rotations.Limited.Beastmaster.md#beastmasteraffinity) |
| BeastmasterKinType | The kins a familiar can belong to; the kin decides which action Borrow turns into. | [Rotations.Limited.Beastmaster](Rotations.Limited.Beastmaster.md#beastmasterkintype) |
| BeastmasterPet | The familiars of the Beastmaster by their number in the game's bestiary; None stands for an empty horn. | [Rotations.Limited.Beastmaster](Rotations.Limited.Beastmaster.md#beastmasterpet) |
| BeastmasterRotation | Is the base class of beastmaster rotations: the gauge, the horns, the familiars and their profiles, Capture, and the Crucible's rules for shop, team, items … | [Rotations.Limited.Beastmaster.BeastmasterRotation](Rotations.Limited.Beastmaster.BeastmasterRotation.md#beastmasterrotation) |
| BST\_Reborn.BeastmasterState | What the horn choice and Capture read (concept 01, "Zustandszeile", A489). | [Rotations.Limited.Beastmaster](Rotations.Limited.Beastmaster.md#bst_rebornbeastmasterstate) |
| BeastmasterTPPlan | Concept 01, "Die Rotation als Ganzes: Wohin die TP gehen": which instinctual skill, refill or wait comes next. | [Rotations.Limited.Beastmaster](Rotations.Limited.Beastmaster.md#beastmastertpplan) |
| BeirutaAccretion | Order of healing while members carry Accretion in Dancing Mad (Ultimate): who may be healed to full next and which heals would fill someone out of turn. | [Engine.Helpers](Engine.Helpers.md#beirutaaccretion) |
| BeirutaAST | Rotation "BeirutaAST", a AstrologianRotation. | [Rotations.Healer.Astrologian.BeirutaAST](Rotations.Healer.Astrologian.BeirutaAST.md#beirutaast) |
| BeirutaCritical | Decides when a member counts as critical for a healer's GCD: a tank at once, anyone else only after staying low for a moment, so that a short dip triggers no … | [Engine.Helpers](Engine.Helpers.md#beirutacritical) |
| BeirutaHealModel | How the Beiruta healer rotations judge health: converts potency to a share of a reference maximum HP, credits running party heals over time and derives the … | [Engine.Helpers](Engine.Helpers.md#beirutahealmodel) |
| BeirutaHealWindow | Tells the Beiruta healer rotations whether a heal was just used, so that they do not heal the same damage twice before it lands. | [Engine.Helpers](Engine.Helpers.md#beirutahealwindow) |
| BeirutaNIN | Rotation "BeirutaNIN", a NinjaRotation. | [Rotations.Melee.Ninja.BeirutaNIN](Rotations.Melee.Ninja.BeirutaNIN.md#beirutanin) |
| BeirutaPCT | Rotation "BeirutaPCT", a PictomancerRotation. | [Rotations.Magical.Pictomancer.BeirutaPCT](Rotations.Magical.Pictomancer.BeirutaPCT.md#beirutapct) |
| BeirutaRaidwide | Guesses for the Beiruta healer rotations that a raidwide is coming: area defence is called for, or part of the party has just received mitigation or shields. | [Engine.Helpers](Engine.Helpers.md#beirutaraidwide) |
| BeirutaRDM | Rotation "BeirutaRDM", a RedMageRotation. | [Rotations.Magical.RedMage.BeirutaRDM](Rotations.Magical.RedMage.BeirutaRDM.md#beirutardm) |
| BeirutaSCH | Rotation "BeirutaSCH", a ScholarRotation. | [Rotations.Healer.Scholar.BeirutaSCH](Rotations.Healer.Scholar.BeirutaSCH.md#beirutasch) |
| BeirutaSGE | Rotation "BeirutaSGE", a SageRotation. | [Rotations.Healer.Sage.BeirutaSGE](Rotations.Healer.Sage.BeirutaSGE.md#beirutasge) |
| BeirutaWard | Ward mode of the Beiruta healer rotations, in which they shield ahead instead of healing to full: switches the option and counts who has a shield. | [Engine.Helpers](Engine.Helpers.md#beirutaward) |
| BeirutaWHM | Rotation "BeirutaWHM", a WhiteMageRotation. | [Rotations.Healer.WhiteMage.BeirutaWHM](Rotations.Healer.WhiteMage.BeirutaWHM.md#beirutawhm) |
| BeirutaWHM.BenedictionUsage | One of Off, CriticalOnly, CriticalAndWalkingDead. | [Rotations.Healer.WhiteMage](Rotations.Healer.WhiteMage.md#beirutawhmbenedictionusage) |
| BestiaryHelper | Holds three enums that name values of the Bestiary sheets: the elements with the physical damage types, the item types, and the shapes of an action's area. | [Engine.Helpers](Engine.Helpers.md#bestiaryhelper) |
| BestiaryTrace | Writes what the game does while the Master's Bestiary is open to BestiaryTrace.log in the plugin's config folder: every event an agent receives, every click on … | [Engine.Helpers](Engine.Helpers.md#bestiarytrace) |
| DRK\_Reborn.BlackestNightStrategy | One of WheneverDefensesOpen, TankbusterOrHeavyPull, TankbusterHeavyPullOrLowHealth. | [Rotations.Tank.DarkKnight](Rotations.Tank.DarkKnight.md#drk_rebornblackestnightstrategy) |
| BlackMageRotation | Base of the Black Mage rotations: exposes the job gauge, own statuses and the count of instant casts at hand, and sets the use conditions of the Black Mage … | [Rotations.Magical.BlackMage.BlackMageRotation](Rotations.Magical.BlackMage.BlackMageRotation.md#blackmagerotation) |
| ChurinMNK.Blitz | One of None, ElixirBurst, RisingPhoenix, PhantomRush. | [Rotations.Melee.Monk](Rotations.Melee.Monk.md#churinmnkblitz) |
| BLM\_DefaultPVP | Rotation "Default PVP", a BlackMageRotation. | [Rotations.Magical.BlackMage](Rotations.Magical.BlackMage.md#blm_defaultpvp) |
| BLM\_Reborn | Rotation "Reborn", a BlackMageRotation. | [Rotations.Magical.BlackMage.BLM_Reborn](Rotations.Magical.BlackMage.BLM_Reborn.md#blm_reborn) |
| ChurinDRK.BloodStrategy | One of Automatic, Asap, Conserve, OnlyBloodspiller, OnlyQuietus. | [Rotations.Tank.DarkKnight](Rotations.Tank.DarkKnight.md#churindrkbloodstrategy) |
| BLU\_Reborn | Rotation "Reborn", a BlueMageRotation. | [Rotations.Limited.BlueMage.BLU_Reborn](Rotations.Limited.BlueMage.BLU_Reborn.md#blu_reborn) |
| BlueMageRotation | Base of the Blue Mage rotations: exposes Aetheric Mimicry and burst statuses, derives the role from the mimicry, corrects spell data and holds the spell set … | [Rotations.Limited.BlueMage.BlueMageRotation](Rotations.Limited.BlueMage.BlueMageRotation.md#bluemagerotation) |
| BlueMageSetTrace | Traces the Blue Mage's set: the active set whenever it changes and every own Blue Mage spell that lands without being in it, so a cast from outside the set can … | [Updaters](Updaters.md#bluemagesettrace) |
| BMRCrucible\_IPCSubscriber | Holds the IPC functions BossModReborn offers for the Crucible: the preferred kinships per opponent, and the type of the active module. | [Integrations.IPC](Integrations.IPC.md#bmrcrucible_ipcsubscriber) |
| BMRCrucibleOpponent | One opponent of the Beastmaster's Crucible as BossModReborn reports it, with its board, order, module and the kinships it prefers. | [Engine.Data](Engine.Data.md#bmrcrucibleopponent) |
| DataCenter.BmrDirection | A facing the player must not have in In seconds: its centre and half width in radians. | [Engine.State](Engine.State.md#datacenterbmrdirection) |
| DataCenter.BmrHit | One predicted hit: its kind, the seconds until it lands, whether it hits the player (null: not named), how many of the party it hits, and the entity ids of … | [Engine.State](Engine.State.md#datacenterbmrhit) |
| BMRInfo\_IPCSubscriber | Binds BossModReborn's IPC functions apart from timeline and plan: forced cast cancel, movement and longest cast time, AI navigation, on/off switch and movement … | [Integrations.IPC](Integrations.IPC.md#bmrinfo_ipcsubscriber) |
| BMRPlan\_IPCSubscriber | Holds the IPC connection to BossModReborn's cooldown plan: the upcoming planned actions and the event that they changed. | [Integrations.IPC](Integrations.IPC.md#bmrplan_ipcsubscriber) |
| BMRPlannedAction | Mirrors BossMod's record for JSON deserialization over IPC | [Engine.Data](Engine.Data.md#bmrplannedaction) |
| BMRPlanUpdater | A planned action leaves the queue with its window (concept 03, "Eine geplante Aktion von BossMod verfällt mit ihrem Plan"). | [Updaters](Updaters.md#bmrplanupdater) |
| BMRPreferredKinship | A familiar's kinship, as BossModReborn's number, that is recommended against a Crucible opponent, with the reason to show. | [Engine.Data](Engine.Data.md#bmrpreferredkinship) |
| DataCenter.BmrRaidwideCast | One enemy cast a BossModReborn raidwide prediction came with (A301). | [Engine.State](Engine.State.md#datacenterbmrraidwidecast) |
| DataCenter.BmrTarget | One enemy: its rank (above 0 first, 0 as any, -1 to -3 only when no other is in reach, -4 never) and whether its cast is to be interrupted or stunned. | [Engine.State](Engine.State.md#datacenterbmrtarget) |
| BMRTimeline\_IPCSubscriber | What BossModReborn sends as lists since 7.5.8.40 (concept 08, "Die ganze Trefferliste"). | [Integrations.IPC](Integrations.IPC.md#bmrtimeline_ipcsubscriber) |
| GameData:BNpcNameGetter | Turns the BNpcName sheet into the members of the NPCName enum, named after the singular name; the XML comment holds only the row id. | [GameData.Getters](GameData.Getters.md#gamedatabnpcnamegetter) |
| CrucibleRoute.Board | Camps: how many familiars rest with the player at each campsite of the board (XBMContentCamp, a subrow per campsite index - the index of a campsite space or of … | [Engine.Helpers](Engine.Helpers.md#cruciblerouteboard) |
| BossModActions | Concept 13, "Flächenanzeige: eine richtige Anzeige je Wirken" (A1479): the actions the running BossMod module knows. | [Engine.Helpers](Engine.Helpers.md#bossmodactions) |
| BossModIpc | Concept 03, "Bewegungssperre beim Wirken und die KI von BossMod", interface under a new name (A1593): BossModReborn renames every function after 7.5.8.39 from … | [Integrations.IPC](Integrations.IPC.md#bossmodipc) |
| BossModMove | Concept 03, "Tödlicher Zähler" (A990): what RSR's moves through BossMod share - the move into a positional's side ( PositionalMove) and the move to end a death … | [Engine.Helpers](Engine.Helpers.md#bossmodmove) |
| BossModOrder | Concept 03, "BossModReborns Reihenfolge und Sperren" (A1702): the rank BossModReborn's module gives each enemy, read into DataCenter.BMRTargets. | [Engine.Helpers](Engine.Helpers.md#bossmodorder) |
| BossModPreset | One of RSR's own BossMod presets and what happens to it over a session: created on first use, refused or not, and switched off once when an earlier session … | [Engine.Helpers](Engine.Helpers.md#bossmodpreset) |
| BossModUpdater | Reads BossModReborn's predicted hits into DataCenter.BMRHits (concept 08, "Die ganze Trefferliste"). | [Updaters](Updaters.md#bossmodupdater) |
| BozjaReborn | Rotation "Bozja Reborn", a BozjaRotation. | [Rotations.Duties](Rotations.Duties.md#bozjareborn) |
| BozjaRotation | Serves as the empty base class of the duty rotations for the Bozjan Southern Front, Delubrum Reginae and Zadnor; it adds nothing to DutyRotation but those … | [Rotations.Duties](Rotations.Duties.md#bozjarotation) |
| BRD\_DefaultPvP | Defines the default PvP rotation of the Bard: its options, abilities and GCDs. | [Rotations.Ranged.Bard](Rotations.Ranged.Bard.md#brd_defaultpvp) |
| BRD\_Reborn | Rotation "Reborn", a BardRotation. | [Rotations.Ranged.Bard](Rotations.Ranged.Bard.md#brd_reborn) |
| BST\_Reborn | Holds the Reborn rotation for the Beastmaster in PvE: its settings, the attack and ability order, the horn choice by the situation, Snarl and Challenge … | [Rotations.Limited.Beastmaster.BST_Reborn](Rotations.Limited.Beastmaster.BST_Reborn.md#bst_reborn) |
| OtherConfiguration.BuiltInList\`2 | Stores a list that ships with built-in entries: the file holds only the player's changes, so new built-in entries reach him on an update. | [Configuration](Configuration.md#otherconfigurationbuiltinlist2) |
| Rabbs\_BLM.Burstchoice | One of Leylines, XenoOnly, Both. | [Rotations.Magical.BlackMage](Rotations.Magical.BlackMage.md#rabbs_blmburstchoice) |
| BurstClock | Concept 03, "Der Burst des Jobs als Uhr" (A885): when the rotation's own burst begins, read from its asks for the burst medicine - every rotation asks for the … | [Engine.Helpers](Engine.Helpers.md#burstclock) |
| BeirutaNIN.BurstTimingOption | One of StandardFourthGcd, StandardThirdGcd, AlignmentFourthGcd, Umad. | [Rotations.Melee.Ninja](Rotations.Melee.Ninja.md#beirutaninbursttimingoption) |
| BurstWatch | Cooldowns that stood ready in a fight and did not come (concept 03, "Bereit, aber nicht genutzt", A820). | [Engine.Helpers](Engine.Helpers.md#burstwatch) |
| Rabbs\_BLM.BurstWhen | One of Never, PreventCap, WithOthers, Q2M, Allday. | [Rotations.Magical.BlackMage](Rotations.Magical.BlackMage.md#rabbs_blmburstwhen) |
| TankSwapWatch.Buster | The last tankbuster that hit the player: its source, action and name, the share of his maximum HP it took, and when. | [Engine.Helpers](Engine.Helpers.md#tankswapwatchbuster) |
| CancelCastUpdater | Cancels the player's running cast when it has become useless or harmful, such as a dead target, a raise already done or a penalty for acting. | [Updaters](Updaters.md#cancelcastupdater) |
| Wrath\_IPCSubscriber.CancellationReason | One of WrathUserManuallyCancelled, LeaseePluginDisabled, WrathPluginDisabled, LeaseeReleased, AllServicesSuspended. | [Integrations.IPC](Integrations.IPC.md#wrath_ipcsubscribercancellationreason) |
| BeastmasterRotation.CaptureWatch | An enemy in combat that would be a familiar the player lacks, followed until it falls (A2's trace, A523); when RSR last chose Capture on it (A528); the health … | [Rotations.Limited.Beastmaster](Rotations.Limited.Beastmaster.md#beastmasterrotationcapturewatch) |
| ActionTooltip.CareKind | A1010: how an action cares for HP by its effect text. | [Engine.Helpers](Engine.Helpers.md#actiontooltipcarekind) |
| CarnivaleControl | A control effect the Masked Carnivale briefing lists per enemy (the sheet AOZContentBriefingBNpc). | [Engine.Helpers](Engine.Helpers.md#carnivalecontrol) |
| CarnivalePick | One point of a stage guide as the window shows it: the spell RSR would put in, or what is missing. | [Rotations.Limited.BlueMage](Rotations.Limited.BlueMage.md#carnivalepick) |
| CarnivaleSetWindow | A627 (concept 22, "Satz je Stufe aus den Stufenführern"): while the Masked Carnivale briefing is open and a Blue Mage rotation runs, the spells Blue Academy's … | [UI.Windows](UI.Windows.md#carnivalesetwindow) |
| ActionPenaltyWatch.Cast | A cast of a learned action: when its bar ends, when it was last seen, whether its landing reaches the player, and its target as the cast bar shows it - only on … | [Engine.Helpers](Engine.Helpers.md#actionpenaltywatchcast) |
| TankbusterForecast.Cast | One tankbuster being cast at the player, and the figures on it. | [Engine.Helpers](Engine.Helpers.md#tankbusterforecastcast) |
| CastType | Names the shape of an action's effect as the game's action sheet numbers it: single target, circle, cone, straight line, donut; the numbers without a known … | [Engine.Data](Engine.Data.md#casttype) |
| EasterEggWindow.Cell | One of Empty, X, O. | [UI.Windows](UI.Windows.md#eastereggwindowcell) |
| BeirutaSCH.ChainStratagemOpenerTiming | One of ZeroSeconds, ThreeSeconds, FiveSeconds. | [Rotations.Healer.Scholar](Rotations.Healer.Scholar.md#beirutaschchainstratagemopenertiming) |
| PvPDamageTaken.Change | How a status changes the damage its bearer takes in PvP: share per stack (positive for more damage), most stacks, whether only its caster's hits count, the … | [Engine.Helpers](Engine.Helpers.md#pvpdamagetakenchange) |
| ChangelogData | Holds the update notes and credits read from the plugin's embedded JSON files, with versions and icon names already parsed; shown by UpdateNotesWindow. | [UI.Windows](UI.Windows.md#changelogdata) |
| ChangelogEntry | The notes of one plugin version: version, title, date as text, optional message and sections. | [UI.Windows](UI.Windows.md#changelogentry) |
| ChangelogFile | Mirrors the embedded changelog.json: a tagline and the list of versions with their notes. | [UI.Windows](UI.Windows.md#changelogfile) |
| ChangelogSection | A headed group of bullet points in the notes of one version; the icon name from the file is resolved into ResolvedIcon after loading. | [UI.Windows](UI.Windows.md#changelogsection) |
| MovementLock.Channel | A channel that ends upon moving: the status it keeps on the player; the party mitigation that lasts only while it runs (Passage of Arms' Arms Up - Collective … | [Engine.Helpers](Engine.Helpers.md#movementlockchannel) |
| FirstStartTutorialWindow.Chapter | One of GettingStarted, Configure, WrapUp. | [UI.Windows](UI.Windows.md#firststarttutorialwindowchapter) |
| CheckBoxCondition | On/off setting control for config properties of type ConditionBoolean. | [UI.SearchableConfigs](UI.SearchableConfigs.md#checkboxcondition) |
| CheckBoxSearch | Base of the on/off setting controls: a switch row that can carry child settings, shown only while it is on, and the icon of a game action. | [UI.SearchableConfigs](UI.SearchableConfigs.md#checkboxsearch) |
| CheckBoxSearchNoCondition | On/off setting control for plain bool properties of the config, among them the per-job ones. | [UI.SearchableConfigs](UI.SearchableConfigs.md#checkboxsearchnocondition) |
| ChurinBRD | Rotation "Churin BRD", a BardRotation. | [Rotations.Ranged.Bard.ChurinBRD](Rotations.Ranged.Bard.ChurinBRD.md#churinbrd) |
| ChurinBRD.ChurinBRDPotions | BRD-specific potion manager that extends base potion logic with job-specific conditions. | [Rotations.Ranged.Bard](Rotations.Ranged.Bard.md#churinbrdchurinbrdpotions) |
| ChurinDNC | Rotation "Churin DNC", a DancerRotation. | [Rotations.Ranged.Dancer.ChurinDNC](Rotations.Ranged.Dancer.ChurinDNC.md#churindnc) |
| ChurinDNC.ChurinDNCPotions | DNC-specific potion manager that extends base potion logic with job-specific conditions. | [Rotations.Ranged.Dancer](Rotations.Ranged.Dancer.md#churindncchurindncpotions) |
| ChurinDRK | Rotation "ChurinDRK", a DarkKnightRotation. | [Rotations.Tank.DarkKnight](Rotations.Tank.DarkKnight.md#churindrk) |
| ChurinDRK.ChurinDRKPotions | DRK-specific potion manager that extends base potion logic with job-specific conditions. | [Rotations.Tank.DarkKnight](Rotations.Tank.DarkKnight.md#churindrkchurindrkpotions) |
| ChurinMCH | Rotation "Churin MCH", a MachinistRotation. | [Rotations.Ranged.Machinist.ChurinMCH](Rotations.Ranged.Machinist.ChurinMCH.md#churinmch) |
| ChurinMCH.ChurinMCHPotions | MCH-specific potion manager that extends base potion logic with job-specific conditions. | [Rotations.Ranged.Machinist](Rotations.Ranged.Machinist.md#churinmchchurinmchpotions) |
| ChurinMNK | Rotation "Churin MNK", a MonkRotation. | [Rotations.Melee.Monk.ChurinMNK](Rotations.Melee.Monk.ChurinMNK.md#churinmnk) |
| ChurinSMN | Rotation "Churin SMN", a SummonerRotation. | [Rotations.Magical.Summoner.ChurinSMN](Rotations.Magical.Summoner.ChurinSMN.md#churinsmn) |
| ChurinSMN.ChurinSMNPotions | SMN-specific potion manager that extends base potion logic with job-specific conditions. | [Rotations.Magical.Summoner](Rotations.Magical.Summoner.md#churinsmnchurinsmnpotions) |
| CleanseByOthers | Cleanses other players have landed on the party whose status still shows (concept 07, "Reinigung oder Heilung", "Fremde Reinigung zählt", A1644). | [Engine.Helpers](Engine.Helpers.md#cleansebyothers) |
| CollapsingHeaderGroup | Holds a list of titled sections drawn as expandable cards, of which at most one is open; used by the pages of the main window. | [UI](UI.md#collapsingheadergroup) |
| ColorEditSearch | Setting control for colours stored as a Vector4: one swatch that opens a colour picker. | [UI.SearchableConfigs](UI.SearchableConfigs.md#coloreditsearch) |
| CombatRole | Represents the role of a combat participant. | [Engine.Data](Engine.Data.md#combatrole) |
| CombatType | The type of the combat. | [Engine.Data](Engine.Data.md#combattype) |
| CombatTypeExtension | Holds the icon lookup for combat types; nothing in the plugin calls it. | [Engine.Data](Engine.Data.md#combattypeextension) |
| FirstStartTutorialWindow.CommandHelp | A chat command with its explanation, listed on the Macros step. | [UI.Windows](UI.Windows.md#firststarttutorialwindowcommandhelp) |
| CommandTarget | The target a queued command action was issued with: a game object, or a targeting type picked on use. | [Engine.Data](Engine.Data.md#commandtarget) |
| CommandTypeExtensions | Gives the display texts of state and special commands in the chosen language, for the server info bar, toasts and windows. | [Commands](Commands.md#commandtypeextensions) |
| CompatibleType | Enum representing different types of compatibility issues. | [Engine.Data](Engine.Data.md#compatibletype) |
| ConditionBoolAttribute | Marks a bool settings field for which a source generator builds a ConditionBoolean property with that default. | [Engine.Attributes](Engine.Attributes.md#conditionboolattribute) |
| ConditionBoolean | Holds a stored on/off setting with its default and its key. Read as a bool it is Value alone; Enable and Disable are stored but no longer change the result. | [Configuration](Configuration.md#conditionboolean) |
| SourceGenerators:ConditionBoolGenerator | Source generator for creating properties from fields marked with the ConditionBoolAttribute. | [SourceGenerators](SourceGenerators.md#sourcegeneratorsconditionboolgenerator) |
| SourceGenerators:ConditionBoolGenerator.ConditionBoolModel | Holds what the ConditionBool generator needs for one marked field: namespace, enclosing types, field and property name, copied attributes, or the diagnostic to … | [SourceGenerators](SourceGenerators.md#sourcegeneratorsconditionboolgeneratorconditionboolmodel) |
| ConditionSetting | Handles an on/off setting held in a ConditionBoolean: reads and writes its value, never the object. | [Configuration.Settings](Configuration.Settings.md#conditionsetting) |
| ConfigCommand | Runs the chat command cfg, which lists, reads, sets and resets settings by path and returns the lines to print. | [Configuration.Settings](Configuration.Settings.md#configcommand) |
| ConfigFiles | Names the copies kept beside a settings or list file and handles them: backup, second copy, recovery after an older version, and setting broken files aside. | [Configuration.Settings](Configuration.Settings.md#configfiles) |
| ConfigFileWriter | Writes one file on a pool thread for ConfigStore. Texts that arrive during a write replace each other, so only the newest is written next. | [Configuration.Settings](Configuration.Settings.md#configfilewriter) |
| ConfigIpc | Offers RSR's settings to other plugins over IPC: read, set, set for a time, reset, and an event whenever a setting changes. | [Integrations.IPC](Integrations.IPC.md#configipc) |
| ConfigMigrations | Holds the steps that bring a settings node from one version to the next, by node key; no node has any at present. | [Configuration.Settings](Configuration.Settings.md#configmigrations) |
| ConfigNodeAttribute | Declares one node of the settings file on the settings class: its lowercase key, its version for migrations and the retired setting names that must not be used … | [Engine.Attributes](Engine.Attributes.md#confignodeattribute) |
| ConfigNodeInfo | Holds one section of the settings file: its key, version, settings, retired keys and migration steps. | [Configuration.Settings](Configuration.Settings.md#confignodeinfo) |
| ConfigOverrideSlot\`1 | Holds the temporary value of one per-job setting. While active it hides the player's own values, which stay untouched. | [Configuration.Settings](Configuration.Settings.md#configoverrideslot1) |
| Configs | Holds every plugin setting, each assigned to a node of the settings file by attribute; job settings come from fields the source generator turns into properties. | [Configuration](Configuration.md#configs) |
| ConfigSchema | Holds the list of all settings and nodes, built once from the attributes of Configs, and finds them by node key, property name or path. | [Configuration.Settings](Configuration.Settings.md#configschema) |
| ConfigScope | Names the job whose settings are read and written: the current job, unless another one is forced. | [Configuration.Settings](Configuration.Settings.md#configscope) |
| ConfigSetting | Describes one setting of Configs, with its path, type, range, label and default, and reads and writes it on a given instance. | [Configuration.Settings](Configuration.Settings.md#configsetting) |
| ConfigSettingKind | One of Property, Condition, Job, JobChoice. | [Configuration.Settings](Configuration.Settings.md#configsettingkind) |
| ConfigStore | Holds the running settings with everything needed to save them: per-setting stored JSON per job, temporary overrides, and unknown or newer content that is … | [Configuration.Settings.ConfigStore](Configuration.Settings.ConfigStore.md#configstore) |
| ConfigTextWriter | Builds indented JSON text by hand, two spaces per level, from values that are already JSON. Used to write the settings file with a stable layout. | [Configuration.Settings](Configuration.Settings.md#configtextwriter) |
| ConfigTypes | Contains various types used in the configuration. | [Configuration](Configuration.md#configtypes) |
| ConfigUnitType | The config unit type. | [Engine.Attributes](Engine.Attributes.md#configunittype) |
| ConfigurationHelper | Holds fixed tables - the positional of each melee action and the action statuses that count as refused for items and for actions - and maps modifier keys and … | [Engine.Helpers](Engine.Helpers.md#configurationhelper) |
| ConfigValues | Converts setting values between objects, JSON, display text and typed input, and checks them against a setting's type and range. | [Configuration.Settings](Configuration.Settings.md#configvalues) |
| CustomRotation.Consumables | Holds the tinctures, MP potions and HP potions from the game's item sheet, read once on first use. | [Rotations.Core](Rotations.Core.md#customrotationconsumables) |
| GameData:ContentTypeGetter | Turns the ContentType sheet into the members of the TerritoryContentType enum. | [GameData.Getters](GameData.Getters.md#gamedatacontenttypegetter) |
| CooldownDelayTweak | Framerate-dependent cooldown reduction. | [Engine.Tweaks](Engine.Tweaks.md#cooldowndelaytweak) |
| Countdown | Represents a countdown timer. | [Engine.Data](Engine.Data.md#countdown) |
| BeirutaSCH.CountdownOpenerStrategy | Setting values for what Scholar casts during the countdown: nothing, Adloquium on one or both tanks, Adloquium spread by Deployment Tactics, or Succor / … | [Rotations.Healer.Scholar](Rotations.Healer.Scholar.md#beirutaschcountdownopenerstrategy) |
| BeirutaAST.CountdownShieldStrategy | One of None, TankAspectedBeneficIntersection, NeutralSectHeliosConjunction. | [Rotations.Healer.Astrologian](Rotations.Healer.Astrologian.md#beirutaastcountdownshieldstrategy) |
| BeirutaSGE.CountdownShieldStrategy | One of None, EukrasianPrognosis, ZoeEukrasianPrognosis, EukrasianDiagnosisKardionTank, EukrasianDiagnosisBothTanks. | [Rotations.Healer.Sage](Rotations.Healer.Sage.md#beirutasgecountdownshieldstrategy) |
| BeirutaWHM.CountdownShieldStrategy | One of None, TankRegenBenison. | [Rotations.Healer.WhiteMage](Rotations.Healer.WhiteMage.md#beirutawhmcountdownshieldstrategy) |
| BeirutaSCH.CountdownTankPickStrategy | One of Stance, PriorityList. | [Rotations.Healer.Scholar](Rotations.Healer.Scholar.md#beirutaschcountdowntankpickstrategy) |
| FallGrounds.Course | The latest health sample of a party member as a 0..1 ratio, with the times in milliseconds of that sample and of his last two drops. | [Engine.Helpers](Engine.Helpers.md#fallgroundscourse) |
| CreditCategory | A named group of contributors in the credits; the icon name from the file is resolved into ResolvedIcon after loading. | [UI.Windows](UI.Windows.md#creditcategory) |
| CreditEntry | One line of the credits: name, role and an optional link. | [UI.Windows](UI.Windows.md#creditentry) |
| CreditsFile | Mirrors the embedded credits.json: the list of credit categories. | [UI.Windows](UI.Windows.md#creditsfile) |
| CrucibleBoard | The Crucible of the Unbroken as the game's sheets and the player's hits show it (concept 21, "Crucible of the Unbroken", stage 1, A548, A549): the enemies of … | [Engine.Helpers.CrucibleBoard](Engine.Helpers.CrucibleBoard.md#crucibleboard) |
| BeastmasterRotation.CrucibleCampPick | One familiar the campsite window recommends to rest, and why. | [Rotations.Limited.Beastmaster](Rotations.Limited.Beastmaster.md#beastmasterrotationcruciblecamppick) |
| CrucibleCampWindow | K10 and K14 of the Crucible (concept 21, A564, A631): while a campsite is open and the beastmaster rotation runs, whom RSR selects to rest and why, and at the … | [UI.Windows](UI.Windows.md#cruciblecampwindow) |
| BeastmasterRotation.CrucibleFeed | What a feed does, read once from its English effect text (XBMItem, kind "Feed"): the shares it changes, the share of HP it restores when eaten, the damage it … | [Rotations.Limited.Beastmaster](Rotations.Limited.Beastmaster.md#beastmasterrotationcruciblefeed) |
| BeastmasterRotation.CrucibleFeedPick | K14 (A631): one feed for one familiar of the final fight's plan, its price and whether the tokens the list leaves pay for it. | [Rotations.Limited.Beastmaster](Rotations.Limited.Beastmaster.md#beastmasterrotationcruciblefeedpick) |
| BeastmasterRotation.CrucibleGear | What a piece of beast gear does, read once from its English effect text (XBMItem): the shares it changes - maximum HP, damage taken, physical and magic … | [Rotations.Limited.Beastmaster](Rotations.Limited.Beastmaster.md#beastmasterrotationcruciblegear) |
| CrucibleGoal | K7, "Ziel des Laufs" (concept 21, A804): what a Crucible run plays for - the team RSR recommends follows it (A806: the goals differ in the team alone - on the … | [Rotations.Limited.Beastmaster](Rotations.Limited.Beastmaster.md#cruciblegoal) |
| BeastmasterRotation.CrucibleItem | What an item of the board does, read once from its English effect text (XBMItem): its kind; the share it heals or mitigates, the chance it revives with, or its … | [Rotations.Limited.Beastmaster](Rotations.Limited.Beastmaster.md#beastmasterrotationcrucibleitem) |
| BeastmasterRotation.CrucibleItemKind | The kinds of Crucible items by what their text does, from healing and mitigation to damage, escape and token or loot boosts; decides when RSR uses, buys or … | [Rotations.Limited.Beastmaster](Rotations.Limited.Beastmaster.md#beastmasterrotationcrucibleitemkind) |
| BeastmasterRotation.CrucibleOfferVerdict | K13 (A656): one offer of the open treasure, its name in the client's language, and what it is worth. | [Rotations.Limited.Beastmaster](Rotations.Limited.Beastmaster.md#beastmasterrotationcrucibleofferverdict) |
| BeastmasterRotation.CrucibleProc | A1016: a status a piece grants - on what, by what chance, what it does (its share), how long, how many stacks. | [Rotations.Limited.Beastmaster](Rotations.Limited.Beastmaster.md#beastmasterrotationcrucibleproc) |
| OtherConfiguration.CrucibleRankStore | The Crucible's stores by rank whose values revise over game versions (concept 13, "Stufe 7", A1050). | [Configuration](Configuration.md#otherconfigurationcruciblerankstore) |
| CrucibleRoute | K14 of the Crucible (concept 21, "K14 – Endkampf vorbereiten", A631): a board's spaces and the ways between them, from the sheets, and where the run stands on … | [Engine.Helpers.CrucibleRoute](Engine.Helpers.CrucibleRoute.md#crucibleroute) |
| BeastmasterRotation.CrucibleRouteOption | One way at the next fork: its side and spaces, where it leaves the player and the healers, whether it is safe. | [Rotations.Limited.Beastmaster](Rotations.Limited.Beastmaster.md#beastmasterrotationcruciblerouteoption) |
| CrucibleRouteWindow | K10 "Weg" of the Crucible (concept 21, A632): between fights on a board and with a fork ahead, each way with where its next fight leaves the player and the … | [UI.Windows](UI.Windows.md#crucibleroutewindow) |
| BeastmasterRotation.CrucibleSellAdvice | A piece a shop advises selling: its name, the tokens it brings and why; A1027: its row and kind, to sell it. | [Rotations.Limited.Beastmaster](Rotations.Limited.Beastmaster.md#beastmasterrotationcrucibleselladvice) |
| BeastmasterRotation.CrucibleShopPick | One recommended purchase: the shop row, the item, its price, and why. | [Rotations.Limited.Beastmaster](Rotations.Limited.Beastmaster.md#beastmasterrotationcrucibleshoppick) |
| CrucibleShopWindow | K10 of the Crucible (concept 21, Laden, A569; feed for the final fight, K14, A631): while a shop on a board is open and the beastmaster rotation runs, what RSR … | [UI.Windows](UI.Windows.md#crucibleshopwindow) |
| CrucibleSpoilsWindow | K17 of the Crucible (concept 21, A892): while the spoils of a fight are open and the beastmaster rotation runs, which pieces to take and why. | [UI.Windows](UI.Windows.md#cruciblespoilswindow) |
| BeastmasterRotation.CrucibleTeamPick | One recommended familiar and why: what it brings to the board, and whether it is in the team already. | [Rotations.Limited.Beastmaster](Rotations.Limited.Beastmaster.md#beastmasterrotationcrucibleteampick) |
| CrucibleTeamWindow | Shows, while a Crucible board's team screen is open and the beastmaster rotation runs, the goal of the runs to choose, the recommended team with reasons, and a … | [UI.Windows](UI.Windows.md#crucibleteamwindow) |
| CrucibleTreasureWindow | K13 of the Crucible (concept 21, A578): while a treasure on a board is open and the beastmaster rotation runs, the offer RSR recommends, why, and a button that … | [UI.Windows](UI.Windows.md#crucibletreasurewindow) |
| CrucibleWindowTrace | Writes each window of the Crucible (name begins with "XBM") with its values to DefenseTrace.log at its first setup and refresh in a run, the shop and the team … | [Engine.Helpers](Engine.Helpers.md#cruciblewindowtrace) |
| CustomRotation | Represents a custom rotation for a specific job. | [Rotations.Core.CustomRotation](Rotations.Core.CustomRotation.md#customrotation) |
| RotationUpdater.CustomRotationGroup | All rotation classes of one job, extra ones last, with the jobs and classes that use them (such as PLD and GLA). | [Updaters](Updaters.md#rotationupdatercustomrotationgroup) |
| CustomRotation.Potions.CustomTimingsData | Struct to hold custom potion timings | [Rotations.Core](Rotations.Core.md#customrotationpotionscustomtimingsdata) |
| CycleType | Selects which states the cycle command steps through: Auto with the first or with each targeting type, Manual and Off, or only two of them. | [Engine.Data](Engine.Data.md#cycletype) |
| TankbusterTable.DamageKind | Sorts an attack type into physical, magical or any other kind. | [Engine.Helpers](Engine.Helpers.md#tankbustertabledamagekind) |
| DamageRec | Represents a record of damage received. | [Engine.Data](Engine.Data.md#damagerec) |
| ChurinDNC.DancerOpener | Defines the available opener strategies for Dancer | [Rotations.Ranged.Dancer](Rotations.Ranged.Dancer.md#churindncdanceropener) |
| DancerRotation | Base class of all Dancer rotations: dance steps, Esprit and Feathers gauge, dance partner, status and ready checks, and the settings of every PvE and PvP … | [Rotations.Ranged.Dancer.DancerRotation](Rotations.Ranged.Dancer.DancerRotation.md#dancerrotation) |
| DarkKnightRotation | Is the base class of the Dark Knight rotations: job gauge, stacks and statuses, the settings of every Dark Knight action in PvE and PvP, the tank rules for … | [Rotations.Tank.DarkKnight.DarkKnightRotation](Rotations.Tank.DarkKnight.DarkKnightRotation.md#darkknightrotation) |
| PhantomDefault.DarkShockCannonImmuneStrategy | One of DarkCannon, ShockCannon. | [Rotations.Duties](Rotations.Duties.md#phantomdefaultdarkshockcannonimmunestrategy) |
| PhantomDefault.DarkShockCannonStrategy | One of DarkCannon, ShockCannon. | [Rotations.Duties](Rotations.Duties.md#phantomdefaultdarkshockcannonstrategy) |
| DashLanding | Where a dash of a fixed distance along the facing ends, and whether the last action left the player at an enemy (concept 03, "Nach einem Sprung zum Ziel kein … | [Engine.Helpers](Engine.Helpers.md#dashlanding) |
| DataCenter | Holds the plugin's shared combat state, read and written everywhere: party, alliance and enemy lists, interrupt, provoke, raise and dispel targets, command … | [Engine.State.DataCenter](Engine.State.DataCenter.md#datacenter) |
| DeathCounterMove | Lets BossMod walk the player to the cure while a status that kills at zero and healing does not end runs on him: by RSR's own preset or, where BossMod has no … | [Engine.Helpers](Engine.Helpers.md#deathcountermove) |
| DeepDungeonCrowd | Decides which enemies stay out of a deep dungeon fight: a sleeping one is spared by RSR's areas and attacked only when no awake enemy is left, whoever slept … | [Engine.Helpers](Engine.Helpers.md#deepdungeoncrowd) |
| DeepDungeonDefault | Rotation "Deep Dungeon", a DeepDungeonRotation. | [Rotations.Duties](Rotations.Duties.md#deepdungeondefault) |
| DeepDungeonPomanders | A625 (concept 23, "Tiefe Gewölbe: Pomander"): alone in a deep dungeon, the pomanders that guard against a hit or stave off a death, for every job. | [Engine.Helpers](Engine.Helpers.md#deepdungeonpomanders) |
| DeepDungeonRotation | Marks the base for duty rotations that run in the deep dungeons; its territories are listed in its attribute. | [Rotations.Duties](Rotations.Duties.md#deepdungeonrotation) |
| DeepDungeonStones | A626 (concept 23, "Tiefe Gewölbe: Magicite, Demiklone und Weihrauch"): alone in a deep dungeon, the dungeon's stones - magicite, demiclones, incense - for … | [Engine.Helpers](Engine.Helpers.md#deepdungeonstones) |
| DataCenter.DefenseHoldDecision | One decision of a defense hold. | [Engine.State](Engine.State.md#datacenterdefenseholddecision) |
| DefenseTrace | Keeps RSR's plain-text trace, DefenseTrace.log in the plugin's config folder: why the defensive chain chose an action, with every source standing, the enemy … | [Engine.Helpers](Engine.Helpers.md#defensetrace) |
| SCH\_Reborn.DeploymentTacticsUsageStrategy | One of CatalyzeOnly, CatalyzeOrGalvanize. | [Rotations.Healer.Scholar](Rotations.Healer.Scholar.md#sch_reborndeploymenttacticsusagestrategy) |
| EnumExtensions.DescriptionCache\`1 | Holds the display texts of one enum type, so the generic GetDescription looks them up without boxing the value. | [Engine.Data](Engine.Data.md#enumextensionsdescriptioncache1) |
| DescType | The type of description. | [Engine.Data](Engine.Data.md#desctype) |
| MainWindow.DiagInfo | Holds the plugin version, game version, platform and client language, as the main window puts them into the copied diagnostic information. | [UI.MainWindow](UI.MainWindow.md#mainwindowdiaginfo) |
| SourceGenerators:DiagnosticSpec | Holds a diagnostic as plain values - id, file, position and an optional argument - so that generator models can be compared and cached without keeping a syntax … | [SourceGenerators](SourceGenerators.md#sourcegeneratorsdiagnosticspec) |
| DiagnosticsWindow | The fork's diagnostic lines, where they can be read during a fight. | [UI](UI.md#diagnosticswindow) |
| BeirutaAST.DivinationOpenerTiming | One of ZeroSeconds, OneGcd, TwoGcd, ThreeGcd. | [Rotations.Healer.Astrologian](Rotations.Healer.Astrologian.md#beirutaastdivinationopenertiming) |
| DNC\_DefaultPvP | Rotation "Default PVP", a DancerRotation. | [Rotations.Ranged.Dancer](Rotations.Ranged.Dancer.md#dnc_defaultpvp) |
| DNC\_Reborn | Rotation "Reborn", a DancerRotation. | [Rotations.Ranged.Dancer](Rotations.Ranged.Dancer.md#dnc_reborn) |
| DotArea | The enemy damage over time learned in one area, by status id. | [Configuration](Configuration.md#dotarea) |
| DotEffect | The damage over time effect an action applies through ActionSetting.TargetStatusProvide, used to time refreshes from the target's DoT ticks and time to kill. | [Engine.Actions](Engine.Actions.md#doteffect) |
| DotOnParty | Enemy damage over time on the party: measured tick by tick, learned per area and status, and how low it alone takes each member before a heal over time laid … | [Engine.Helpers](Engine.Helpers.md#dotonparty) |
| DotPlanner | Decides when a damage or heal over time is due again and whether a due one goes before an area attack, by the ticks a wait would lose and a renewal cuts off … | [Engine.Helpers](Engine.Helpers.md#dotplanner) |
| DotReading | What one enemy damage over time on a party member was seen to do in one area - learned in play over every session (concept 08, "Schaden über Zeit: HoT gegen … | [Configuration](Configuration.md#dotreading) |
| DotTickTracker | Keeps the time of the last damage or heal over time tick per object, from which the fixed 3 s tick clock of each is predicted. | [Engine.Helpers](Engine.Helpers.md#dotticktracker) |
| DowntimeHold | Concept 03, "K1 – Pausen: Grundlagen" (A914, A1466, A1468): whether an own damage buff waits for the end of a downtime BossModReborn announces inside its … | [Engine.Helpers](Engine.Helpers.md#downtimehold) |
| Wrath\_IPCSubscriber.DPSRotationMode | Lists how WrathCombo's auto rotation picks a damage target, with the numbers Wrath uses in its IPC. | [Integrations.IPC](Integrations.IPC.md#wrath_ipcsubscriberdpsrotationmode) |
| DragFloatRangeSearch | Setting control for a range of two numbers stored as a Vector2 (X lowest, Y highest): a slider with two handles. Used for random delays, among others. | [UI.SearchableConfigs](UI.SearchableConfigs.md#dragfloatrangesearch) |
| DragFloatSearch | Setting control for a float: a slider within the limits of the property's Range attribute, as a full row or as a compact one for table cells. | [UI.SearchableConfigs](UI.SearchableConfigs.md#dragfloatsearch) |
| DragIntRangeSearch | Setting control for a range of two whole numbers stored as a Vector2Int: a slider with two handles. No setting has that type at present. | [UI.SearchableConfigs](UI.SearchableConfigs.md#dragintrangesearch) |
| DragIntSearch | Setting control for a whole number: a slider within the limits of the property's Range attribute. | [UI.SearchableConfigs](UI.SearchableConfigs.md#dragintsearch) |
| DragoonRotation | Provides the Dragoon base for rotations: gauge values, statuses, replaced-action checks and the settings of its PvE and PvP actions. | [Rotations.Melee.Dragoon.DragoonRotation](Rotations.Melee.Dragoon.DragoonRotation.md#dragoonrotation) |
| PhantomDefault.DrainTouchStatusStrategy | One of DrainTouchOnly, NoDrainTouch, EitherDrainTouch. | [Rotations.Duties](Rotations.Duties.md#phantomdefaultdraintouchstatusstrategy) |
| DrawingHighlightHotbar | Draws the teaching mode highlight: a tinted frame around every visible hotbar and cross hotbar slot that holds one of the actions or items to show. | [UI.TeachingMode](UI.TeachingMode.md#drawinghighlighthotbar) |
| DrawingHighlightHotbarBase | Base of the elements drawn on the overlay: each registers itself in the plugin's element list on creation and leaves it on disposal, and can be switched off … | [UI.TeachingMode.ElementSpecial](UI.TeachingMode.ElementSpecial.md#drawinghighlighthotbarbase) |
| DRG\_DefaultPvP | Rotation "Default PVP", a DragoonRotation. | [Rotations.Melee.Dragoon](Rotations.Melee.Dragoon.md#drg_defaultpvp) |
| DRG\_Reborn | Rotation "Reborn", a DragoonRotation. | [Rotations.Melee.Dragoon](Rotations.Melee.Dragoon.md#drg_reborn) |
| DRK\_DefaultPvP | Rotation "Default PVP", a DarkKnightRotation. | [Rotations.Tank.DarkKnight](Rotations.Tank.DarkKnight.md#drk_defaultpvp) |
| DRK\_Reborn | Rotation "Reborn", a DarkKnightRotation. | [Rotations.Tank.DarkKnight](Rotations.Tank.DarkKnight.md#drk_reborn) |
| DTRType | Selects which states a click on the server info bar entry steps through: Auto with the first or with each targeting type, Manual and Off, or only two of them. | [Engine.Data](Engine.Data.md#dtrtype) |
| DutyRotation | Represents the base class for duty rotations. | [Rotations.Duties.DutyRotation](Rotations.Duties.DutyRotation.md#dutyrotation) |
| DutyTerritoryAttribute | Marks a duty rotation class with the ids of the territories it is for; RotationUpdater reads them to pick the rotation of the current duty. | [Engine.Attributes](Engine.Attributes.md#dutyterritoryattribute) |
| DynamicRotation | Concept 03, "Dynamische Rotation: geht eine Aktion nicht, kommt eine Alternative" (A930), D1: an action the game refused when pressed, with a reason it names … | [Engine.Helpers](Engine.Helpers.md#dynamicrotation) |
| BeirutaAST.EarthlyStarUsage | One of OnCooldown, Manual. | [Rotations.Healer.Astrologian](Rotations.Healer.Astrologian.md#beirutaastearthlystarusage) |
| EasterEggWindow | Hidden window with a game of tic-tac-toe: the player is X and moves first, RSR is O and plays perfectly except in about one game in a thousand. | [UI.Windows](UI.Windows.md#eastereggwindow) |
| BestiaryHelper.Element | XBMElement | [Engine.Helpers](Engine.Helpers.md#bestiaryhelperelement) |
| EmanationDefault | Rotation "Beauty's Wicked Wiles", a EmanationRotation. | [Rotations.Duties](Rotations.Duties.md#emanationdefault) |
| EmanationRotation | Serves as the empty base class of the duty rotations for the Emanation trial and its extreme version; it adds nothing to DutyRotation but those territories. | [Rotations.Duties](Rotations.Duties.md#emanationrotation) |
| Watcher.EmptyLanding | The last landing of a listed area cast that reached nobody in the party, and what followed it. | [Engine](Engine.md#watcheremptylanding) |
| EncounterImmunity.Encounter | An encounter with its immunity rules and the test for when they apply, by setting and territory; the name is only for the log. | [Engine.Helpers](Engine.Helpers.md#encounterimmunityencounter) |
| EncounterGuard | Concept 03, "Sonderaktionen und Ausnahmen einzelner Kämpfe" (A1486): when the protective duty action of one encounter answers a cast - Heavenly Shield against … | [Engine.Helpers](Engine.Helpers.md#encounterguard) |
| EncounterImmunity | Decides per encounter whether an enemy counts as immune to the player and so should not be attacked, mostly from a table of rules on names, statuses and roles. | [Engine.Helpers](Engine.Helpers.md#encounterimmunity) |
| CrucibleBoard.Enemy | One enemy of a fight: its name as the game's objects carry it, its weakness, its sheet ratings - strength and intelligence, and its physical and magic … | [Engine.Helpers](Engine.Helpers.md#crucibleboardenemy) |
| EnemyDanger | Rates how dangerous each enemy is to the party a second and orders targets by it against HP, for a beastmaster or blue mage without living tank or healer. | [Engine.Helpers](Engine.Helpers.md#enemydanger) |
| EnemyNames | The names of enemies as a window shows them (concept 24, "Begründungen, die Fenster und Protokoll zugleich tragen", A1354). | [Engine.Helpers](Engine.Helpers.md#enemynames) |
| EnemyPositional | Represents the positional relationship of an enemy. | [Engine.Data](Engine.Data.md#enemypositional) |
| BeirutaSCH.EnergyDrainStrategy | One of AllInBurst, LeaveOne, LeaveTwo, CappingOnly. | [Rotations.Healer.Scholar](Rotations.Healer.Scholar.md#beirutaschenergydrainstrategy) |
| EnglishSheet | Single rows of the client's English sheets, whatever language the client shows (concept 24). | [Engine.Helpers](Engine.Helpers.md#englishsheet) |
| BST\_Reborn.EnmityNote | The kinds of enmity events written to the trace; each has its own memory of last subject and time, so the same note is not repeated every frame. | [Rotations.Limited.Beastmaster](Rotations.Limited.Beastmaster.md#bst_rebornenmitynote) |
| SourceGenerators:LocalizationGenerator.EntryList | Holds the key and text pairs found at one place in the code. Compares by content, so that the generator runs again only when a text has changed. | [SourceGenerators](SourceGenerators.md#sourcegeneratorslocalizationgeneratorentrylist) |
| EnumExtensions | Gives enum values their display text from the Description attribute in the current language, cached until the localization version changes. | [Engine.Data](Engine.Data.md#enumextensions) |
| EnumSearch | Setting control for enums: a combo box of their translated descriptions, with a right-click menu that offers a chat command per value. | [UI.SearchableConfigs](UI.SearchableConfigs.md#enumsearch) |
| AST\_Reborn.EssentialPrioStrategy | One of UseGCDs, CappedCharges, AnyCharges. | [Rotations.Healer.Astrologian](Rotations.Healer.Astrologian.md#ast_rebornessentialpriostrategy) |
| GameData:ExcelRowGetter\`1 | Base of all GameData exporters: walks one Excel sheet, keeps the rows AddToList accepts and joins their ToCode text with line breaks. | [GameData.Getters](GameData.Getters.md#gamedataexcelrowgetter1) |
| ExceptionTrace | Concept 24, "Ursachen, nicht nur Symptome" (A798): a caught exception prevents only the crash, it treats the symptom, and the cause still has to be found. | [Engine.Helpers](Engine.Helpers.md#exceptiontrace) |
| AreaCount.Exchange | One area attack or combo and the single target one it replaces: every step with its versions in the order they are learned; the last learned one counts. | [Engine.Actions](Engine.Actions.md#areacountexchange) |
| BestiaryTrace.ExecuteCommandDelegate | GameMain.ExecuteCommand is the client's general server command. | [Engine.Helpers](Engine.Helpers.md#bestiarytraceexecutecommanddelegate) |
| TankbusterForecast.Execution | The player's own actions that put a status on, from RSR's press on (or, for one RSR did not press, from the server's confirmation): action, target, when … | [Engine.Helpers](Engine.Helpers.md#tankbusterforecastexecution) |
| ExportedAction | Represents an action in the exported timeline | [Integrations.ActionTimeline](Integrations.ActionTimeline.md#exportedaction) |
| ExtraRotationAttribute | Tag for rotations that are 3rd party (Extra). | [Engine.Attributes](Engine.Attributes.md#extrarotationattribute) |
| FacingBound | How a status on the player binds its facing (concept 03, "Blickrichtung halten vor einem Zwangsmarsch", A1007). | [Engine.Helpers](Engine.Helpers.md#facingbound) |
| FacingHold | Concept 03, "Blickrichtung halten vor einem Zwangsmarsch" (A1007): a march order (Forward March, About Face, Left Face, Right Face) moves the player relative … | [Engine.Helpers](Engine.Helpers.md#facinghold) |
| RotationUpdater.FailedRotation | A rotation whose constructor failed, kept so that it can be tried again. GroupOrder is the order it has to be put back into. | [Updaters](Updaters.md#rotationupdaterfailedrotation) |
| NoFallDamageUpdater.FallDamageDelegate | Signature of the game's hooked fall damage function: takes the address of the falling actor and a flag word, returns the damage. | [Updaters](Updaters.md#nofalldamageupdaterfalldamagedelegate) |
| FallGrounds | Whether the health forecast of a party member has grounds: a single hit is no fall that goes on. | [Engine.Helpers](Engine.Helpers.md#fallgrounds) |
| FamiliarAreas | Concept 01, B5 "Flächen treffen nicht das ganze Rudel" (A1260): which share of the other enemies fighting your side an area of the familiar reaches beside its … | [Engine.Helpers](Engine.Helpers.md#familiarareas) |
| FamiliarDot | Concept 01, B7 (A1263): the damage over time on your familiar, read from its last tick - the game reports one aggregated tick per target every three seconds … | [Engine.Helpers](Engine.Helpers.md#familiardot) |
| FamiliarProfile | What a familiar brings, read from the game's sheets at the player's synced level: its Trick (the instinctual skill Trick orders) and its Tempered Release … | [Rotations.Limited.Beastmaster](Rotations.Limited.Beastmaster.md#familiarprofile) |
| BeastmasterRotation.FamiliarRow | What the sheets say of a familiar regardless of level: the actions its Trick and Tempered Release execute, the reach of the Trick, and its kin. | [Rotations.Limited.Beastmaster](Rotations.Limited.Beastmaster.md#beastmasterrotationfamiliarrow) |
| CrucibleBoard.FamiliarRun | A1062: one run of a board as kept - Uses each use's loss in HP in the order of the run, all of them only where Complete. | [Engine.Helpers](Engine.Helpers.md#crucibleboardfamiliarrun) |
| BeastmasterRotation.FeedContext | K14: what the final fight deals - the share of strength and intelligence among its enemies (the sheet), or all of it as other damage without them - and each … | [Rotations.Limited.Beastmaster](Rotations.Limited.Beastmaster.md#beastmasterrotationfeedcontext) |
| BeastmasterRotation.FeedSlots | K14 (A657, A662): each familiar's feed slots as the familiar window last showed them in this run - how many it holds, how many it can hold, which - and its … | [Rotations.Limited.Beastmaster](Rotations.Limited.Beastmaster.md#beastmasterrotationfeedslots) |
| CrucibleBoard.FightLoad | K10 shop (A570): what one fight cost the player - damage by how it meets his defences - and what he healed himself. | [Engine.Helpers](Engine.Helpers.md#crucibleboardfightload) |
| ChurinSMN.FightPreset | One of None, CruiserweightM4S, CruiserweightM3S, CruiserweightM2S, CruiserweightM1S. | [Rotations.Magical.Summoner](Rotations.Magical.Summoner.md#churinsmnfightpreset) |
| FightStart | When each enemy in sight was first seen fighting (concept 03, "Ein Kampf, der vor dem Laden begann", A1755): the pull is the enemy's, not the player's combat … | [Engine.Helpers](Engine.Helpers.md#fightstart) |
| AnimationLockTweak.FightTiming | The sums of one fight's action timing: answers, delays and rest after the lock in seconds, how often and by how much the lock was shortened, GCDs and … | [Engine.Tweaks](Engine.Tweaks.md#animationlocktweakfighttiming) |
| HealToDefeat.Figure | One friendly figure outside the party that must be healed to full: name, kind, HP when recognised and last seen, whether it stands this frame and when its cast … | [Engine.Helpers](Engine.Helpers.md#healtodefeatfigure) |
| AreaCount.Figures | The potency per GCD of both sides at one level; RaiseOnly where the single target side fills its gauge faster, whose worth no tooltip names. | [Engine.Actions](Engine.Actions.md#areacountfigures) |
| FileReplace | Concept 24, "Schreiben von Dateien: verweigert ist kein Fehler" (A1233): writes a file beside the old one and puts it in its place. | [Configuration](Configuration.md#filereplace) |
| MainWindow.FilterLocation | Holds where a settings filter is shown in the main window: the tab, and the collapsible section in it, both parts null when the tab has no sections. | [UI.MainWindow](UI.MainWindow.md#mainwindowfilterlocation) |
| Watcher.FirstPart | The last landing of each listed area cast that reached at least two party members, by name: whom it reached, and when its last part landed. | [Engine](Engine.md#watcherfirstpart) |
| BeirutaPCT.FirstPotionTiming | One of Opener, SecondBurst. | [Rotations.Magical.Pictomancer](Rotations.Magical.Pictomancer.md#beirutapctfirstpotiontiming) |
| FirstStartTutorialWindow | The guided tour shown on the first start and from the About page: a list of steps on the left, the current page on the right. | [UI.Windows.FirstStartTutorialWindow](UI.Windows.FirstStartTutorialWindow.md#firststarttutorialwindow) |
| SourceGenerators:FlatJson | Minimal JSON reader and writer for a single object of string keys and string values, used for the localization files. | [SourceGenerators](SourceGenerators.md#sourcegeneratorsflatjson) |
| StunWatch.Flight | A stun reported as put on, not in the status list yet. | [Engine.Helpers](Engine.Helpers.md#stunwatchflight) |
| TankbusterTable.FollowedCast | A cast followed so its hits can be told as its landing (A454): who cast what at whom - a player, or none -, its name and attack type, when its bar ends, the … | [Engine.Helpers](Engine.Helpers.md#tankbustertablefollowedcast) |
| BMRTimeline\_IPCSubscriber.ForbiddenDirection | One entry of Hints.GetForbiddenDirections: a facing in radians, its half width and the seconds until it counts. | [Integrations.IPC](Integrations.IPC.md#bmrtimeline_ipcsubscriberforbiddendirection) |
| ForceEnableScope | Lets actions pass although they are switched off or held by the rotation's own check while the scope lasts. | [Engine.Actions](Engine.Actions.md#forceenablescope) |
| FormerKeysAttribute | Lists earlier names of a setting, so that values stored or addressed under them are still found. | [Engine.Attributes](Engine.Attributes.md#formerkeysattribute) |
| FrameCached\`1 | Without ttlMs the value is computed once per frame (DataCenter.Frame, concept 24, "Ein Ergebnis gilt, bis sich seine Grundlage ändert"); a ttlMs throttles a … | [Engine.Data](Engine.Data.md#framecached1) |
| FullControlWindow | Main control window: state and AoE switches, next actions, GCD progress, burst and targeting chips and, if enabled, buttons for the special commands. | [UI.Windows.FullControlWindow](UI.Windows.FullControlWindow.md#fullcontrolwindow) |
| FullCtrlWindow | Base class for the control window: applies the locked or unlocked background colour and blocks moving and resizing while IsControlWindowLock is on. | [UI.Windows](UI.Windows.md#fullctrlwindow) |
| GameWindow | Clicks in the game's own windows and the values they are filled with (concept 24). | [Engine.Helpers](Engine.Helpers.md#gamewindow) |
| GazeWatch.Gazer | What the eye came from, kept as values so a frame builds no text; Describe writes it for the trace. | [Engine.Helpers](Engine.Helpers.md#gazewatchgazer) |
| GazeWatch | Gazes that reach the player, whether an action would look into one, and turning away before one lands (concept 03, "Nicht in einen Blick drehen", "Zeitraum und … | [Engine.Helpers.GazeWatch](Engine.Helpers.GazeWatch.md#gazewatch) |
| GcdIdleWatch | Follows a stretch in which the GCD stood free in a fight, a hostile was in range, RSR played and the player was not casting, yet no GCD came. | [Engine.Helpers](Engine.Helpers.md#gcdidlewatch) |
| BeastmasterRotation.GearFold | What a set of gear makes of the player's defences and of the team's pace, folded piece by piece (A830): his maximum HP (1 + its raises), the damage he takes … | [Rotations.Limited.Beastmaster](Rotations.Limited.Beastmaster.md#beastmasterrotationgearfold) |
| GNB\_DefaultPvP | Rotation "Default PVP", a GunbreakerRotation. | [Rotations.Tank.Gunbreaker](Rotations.Tank.Gunbreaker.md#gnb_defaultpvp) |
| GNB\_Reborn | Rotation "Reborn", a GunbreakerRotation. | [Rotations.Tank.Gunbreaker](Rotations.Tank.Gunbreaker.md#gnb_reborn) |
| PvPDamageTaken.Grant | What one action text says about a status: how reliable the place is where it stands, the stated percent, the most stacks, the action and its whole text. | [Engine.Helpers](Engine.Helpers.md#pvpdamagetakengrant) |
| GroupBurstWatch | Observes when the group's raid buffs come, from other members' actions: one that raises the damage dealt on more than two members, or the damage an enemy takes. | [Engine.Helpers](Engine.Helpers.md#groupburstwatch) |
| PLD\_DefaultPvP.GuardianUsage | One of NoGuardianUse, GuardianFree, HallowedGuardianFree. | [Rotations.Tank.Paladin](Rotations.Tank.Paladin.md#pld_defaultpvpguardianusage) |
| GunbreakerRotation | Base class of all Gunbreaker rotations: cartridge gauge, Continuation and combo checks, Superbolide as an emergency at low health, and the settings of every … | [Rotations.Tank.Gunbreaker.GunbreakerRotation](Rotations.Tank.Gunbreaker.GunbreakerRotation.md#gunbreakerrotation) |
| HardboiledDefault | Rotation "Hardboiled Reborn", a HardboiledRotation. | [Rotations.Duties](Rotations.Duties.md#hardboileddefault) |
| HardboiledRotation | Serves as base for the rotation of the Hardboiled quest battle and names its actions, which replace the normal hotbar and so are not found in the duty action … | [Rotations.Duties](Rotations.Duties.md#hardboiledrotation) |
| HardCastRaiseType | Selects when a raise may be cast without Swiftcast: never, while Swiftcast is on cooldown, or only when that cooldown is longer than the raise's cast, the last … | [Engine.Data](Engine.Data.md#hardcastraisetype) |
| HarmfulCast | What an enemy action was seen to do when it landed (concept 08, "Andere schädliche Wirkungen", A995). | [Engine.Helpers](Engine.Helpers.md#harmfulcast) |
| HarmfulCasts | The enemy actions whose landing harmed beyond an area on the party: a detrimental status on a member, a beneficial status on an enemy, a heal of one - harm … | [Engine.Helpers](Engine.Helpers.md#harmfulcasts) |
| HeadMarker | The game's target markers in the order of the marking controller's array; the value is the index into it, so Attack6 to Attack8 follow the shapes. | [Engine.Helpers](Engine.Helpers.md#headmarker) |
| Wrath\_IPCSubscriber.HealerRotationMode | One of Manual = 0, Highest\_Current = 1, Lowest\_Current = 2. | [Integrations.IPC](Integrations.IPC.md#wrath_ipcsubscriberhealerrotationmode) |
| HealFromOthers | When healing by anyone but the player and his objects last landed on a party member (concept 07, "Einen Heilzauber abbrechen, den andere überflüssig gemacht … | [Engine.Helpers](Engine.Helpers.md#healfromothers) |
| DataCenter.HealLanding | How the last measured cast of a healing action landed: the share of what it restored that met missing health, whether any target was reported a larger amount … | [Engine.State](Engine.State.md#datacenterheallanding) |
| HealPrediction | Tells whether an awaited heal, the player's or another's, already shows in a target's HP. | [Engine.Helpers](Engine.Helpers.md#healprediction) |
| HealReduction | How much of the player's own healing reaches a member who carries a status that lowers HP recovery, measured in play, and whether an area heal is worth … | [Engine.Helpers](Engine.Helpers.md#healreduction) |
| HealToDefeat | Figures that only single-target healing defeats: friendly battle figures outside the party that the fight brings in to be healed to full - the Reiryu of … | [Engine.Helpers](Engine.Helpers.md#healtodefeat) |
| GNB\_Reborn.HeartOfStoneStrategy | One of Fullusage, TankbusterTarget, SelfOnly. | [Rotations.Tank.Gunbreaker](Rotations.Tank.Gunbreaker.md#gnb_rebornheartofstonestrategy) |
| HealFromOthers.Held | A heal reported and not yet seen in the health: how much it can add, at most what was missing, the lowest health since its effect, from which its rise is … | [Engine.Helpers](Engine.Helpers.md#healfromothersheld) |
| DowntimeHold.HeldBuff | A buff that waits: the time of its last answer, the end of the downtime, and its window - the seconds it lasts, its recast and its share of the damage. | [Engine.Helpers](Engine.Helpers.md#downtimeholdheldbuff) |
| TimeToKillTracker.History | One enemy's health record: its samples of the last 30 seconds, the fitted fall rate (NaN while unknown), when it was last at full health, its maximum HP, since … | [Engine.Helpers](Engine.Helpers.md#timetokilltrackerhistory) |
| AbsorbedDamage.Hit | One hit whose absorbed part is not known yet. | [Engine.Helpers](Engine.Helpers.md#absorbeddamagehit) |
| CrucibleBoard.Hit | A668: a hit on the player in a fight - seconds since its first hit, damage, kind; A1016: whether he blocked it, and its aspect ( Aspect). | [Engine.Helpers](Engine.Helpers.md#crucibleboardhit) |
| HitBurst | The most HP one enemy took within one GCD - the shortest heal lead - from the player, or from the player's own objects (the beastmaster's familiar), in this … | [Engine.Helpers](Engine.Helpers.md#hitburst) |
| CrucibleBoard.HitKind | A668: how a hit on the player meets his defences, by the attack type of its action. | [Engine.Helpers](Engine.Helpers.md#crucibleboardhitkind) |
| CrucibleBoard.HitOutcome | A1221: the outcome of a hit - the estimate of a nullified hit reads the hits of its own outcome first. | [Engine.Helpers](Engine.Helpers.md#crucibleboardhitoutcome) |
| HitSeries | How often one enemy action hits the player in a row, spaced the way Liturgy of the Bell counts its triggers: a hit that deals damage to him and reaches another … | [Engine.Helpers](Engine.Helpers.md#hitseries) |
| CrucibleBoard.HitSlot | K16 (A711): the two sums kept per fight and familiar in CrucibleFamiliarHits. | [Engine.Helpers](Engine.Helpers.md#crucibleboardhitslot) |
| FacingHold.Hold | The name of a status that binds the player's facing and his rotation in radians when the hold began. | [Engine.Helpers](Engine.Helpers.md#facingholdhold) |
| HitSeries.Hold | A hold of the party heal tools from a series called light (concept 08, "Die Menge der Serie"): watched until the series it was weighed on is over, with the … | [Engine.Helpers](Engine.Helpers.md#hitserieshold) |
| LastResortHeal.Hold | One occasion on which a last-resort heal was held back: the enemy action expected (0 when a cheaper heal was trusted to cover the gap), when it lands, and the … | [Engine.Helpers](Engine.Helpers.md#lastresorthealhold) |
| ChurinDNC.HoldStrategy | Defines strategies for holding dance steps and finishes based on target presence and type. | [Rotations.Ranged.Dancer](Rotations.Ranged.Dancer.md#churindncholdstrategy) |
| HookFault | Writes a fault caught in a hook detour, once per place and session (concept 24, "Fehlertoleranz: Code, den das Spiel aufruft", A794). | [Engine.Helpers](Engine.Helpers.md#hookfault) |
| BST\_Reborn.HornKept | What a familiar on a horn does for you, in the order B3 keeps it out at equal value: the healing of a Trick lasts only while it is out, the protection of a … | [Rotations.Limited.Beastmaster](Rotations.Limited.Beastmaster.md#bst_rebornhornkept) |
| BST\_Reborn.HornOption | A familiar on a horn, as the choice weighs it; on a Crucible board with the share of its HP left (1 elsewhere). | [Rotations.Limited.Beastmaster](Rotations.Limited.Beastmaster.md#bst_rebornhornoption) |
| HornOrder | One of None = 0, FirstBattlehorn = 1, SecondBattlehorn = 2, ThirdBattlehorn = 3. | [Rotations.Limited.Beastmaster](Rotations.Limited.Beastmaster.md#hornorder) |
| BST\_Reborn.HornPlanKey | What the choice reads; a new plan only when one of these changes. | [Rotations.Limited.Beastmaster](Rotations.Limited.Beastmaster.md#bst_rebornhornplankey) |
| BST\_Reborn.HornPlanScore | Holds a horn plan's score, compared in this order: required familiars that heal or protect; places filled by one that wards part of the damage; the kind … | [Rotations.Limited.Beastmaster](Rotations.Limited.Beastmaster.md#bst_rebornhornplanscore) |
| HostileMovement | Where the enemies have been over the player's last GCD, so a damage area can be laid where they stay: at least one has been inside it throughout that GCD, and … | [Engine.Helpers](Engine.Helpers.md#hostilemovement) |
| HotbarAddonHelper | Finds the game's hotbar windows (ten normal bars, cross hotbar, double cross hotbars) and matches their slots with RSR's actions and items; used by highlight … | [UI.TeachingMode](UI.TeachingMode.md#hotbaraddonhelper) |
| HotbarDisabledColor | Tints the hotbar icons of actions switched off in RSR by writing the color into the game's own icon nodes, and restores them to white; active only with … | [UI.TeachingMode](UI.TeachingMode.md#hotbardisabledcolor) |
| HotbarHighlightManager | Holds the teaching mode highlight: takes the ids of RSR's next action, spaces out quick changes so each stays visible, and provides the drawings for the … | [UI.TeachingMode](UI.TeachingMode.md#hotbarhighlightmanager) |
| HotbarID | Identifies what a hotbar slot holds: the slot type (action, item, general action) and its row id. | [UI.TeachingMode](UI.TeachingMode.md#hotbarid) |
| HotbarKeybindHelper | Finds the key bound to RSR's next action on the hotbars, for the next action window; computed in the framework update and read while drawing. | [UI.TeachingMode](UI.TeachingMode.md#hotbarkeybindhelper) |
| HotCarry | "Leave a member out of danger to his heal over time": whether a member is left to his heal over time, decided once per member and frame, with what it measures … | [Engine.Helpers](Engine.Helpers.md#hotcarry) |
| HpPotionItem | An HP potion, or a regeneration potion of special content. | [Engine.Actions](Engine.Actions.md#hppotionitem) |
| StatusCountdown.Hurried | A status whose countdown the game has sped up: since when, the seconds shown then, and when it really runs out. | [Engine.Helpers](Engine.Helpers.md#statuscountdownhurried) |
| IAction | Represents an action that can be performed. | [Engine.Actions](Engine.Actions.md#iaction) |
| IActionHelper | Helper about actions. | [Engine.Helpers](Engine.Helpers.md#iactionhelper) |
| IBaseAction | The interface of the base action. | [Engine.Actions](Engine.Actions.md#ibaseaction) |
| IBaseItem | The base item. | [Engine.Actions](Engine.Actions.md#ibaseitem) |
| IBaseTrait | Represents a trait with an ID, level requirements, and texture properties. | [Engine.Traits](Engine.Traits.md#ibasetrait) |
| IconSet | The class to find the icon. | [Engine.Data](Engine.Data.md#iconset) |
| IconType | The type of the icon | [Engine.Data](Engine.Data.md#icontype) |
| ICooldown | The cd information. | [Engine.Actions](Engine.Actions.md#icooldown) |
| ICustomRotation | Represents a custom rotation with various properties and methods. | [Rotations.Core.ICustomRotation](Rotations.Core.ICustomRotation.md#icustomrotation) |
| IDAttribute | Carries the game's action id on a generated duty action property; duty rotations find their actions by it. | [Engine.Attributes](Engine.Attributes.md#idattribute) |
| IDrawing2D | An element the overlay window draws on the screen, such as the hotbar highlight; collected by HotbarHighlightManager. | [UI.TeachingMode](UI.TeachingMode.md#idrawing2d) |
| IEnoughLevel | Represents an entity that can determine if the player's level is sufficient for an action. | [Engine.Data](Engine.Data.md#ienoughlevel) |
| CustomRotation.IHostileTally | One question asked of each hostile inside the radius of SurveyHostiles{T}. | [Rotations.Core](Rotations.Core.md#customrotationihostiletally) |
| ImageDrawing | Overlay element that draws a tinted texture, or a part of it, into a screen rectangle; used for the hotbar highlight frames. | [UI.TeachingMode](UI.TeachingMode.md#imagedrawing) |
| ImGuiHelper | Drawing helpers shared by the settings windows: command buttons, macro and event editors, image buttons, action overlays, and context menus with hotkeys. | [UI](UI.md#imguihelper) |
| ImguiTooltips | Shows tooltips at the mouse in a borderless window of its own; nothing is shown while the ShowTooltips setting is off. | [UI](UI.md#imguitooltips) |
| IncompatiblePlugin | Struct representing an incompatible plugin. | [Engine.Data](Engine.Data.md#incompatibleplugin) |
| DotOnParty.Instance | Names one instance of a status: the member, the status and its source - the same status from two enemies is two. | [Engine.Helpers](Engine.Helpers.md#dotonpartyinstance) |
| InterceptedActionWindow | Small info window that shows the action press RSR last intercepted until RSR has pressed that action, or a line saying that none is queued. | [UI.Windows](UI.Windows.md#interceptedactionwindow) |
| IPCProvider | Offers RSR's functions to other plugins over IPC under the RotationSolverReborn prefix: operating mode, special states, commands, enemy priority and blacklist … | [Integrations.IPC](Integrations.IPC.md#ipcprovider) |
| IpcStateOverrides | Settings an IPC caller overrides for as long as the operating mode it requested stays active. | [Engine.Data](Engine.Data.md#ipcstateoverrides) |
| IPCSubscriber\_Common | Holds what all IPC connections share: whether another plugin is loaded, and the removal of IPC bindings. | [Integrations.IPC](Integrations.IPC.md#ipcsubscriber_common) |
| IRotationConfig | Represents a single configuration setting for rotation. | [Configuration.RotationConfig](Configuration.RotationConfig.md#irotationconfig) |
| IRotationConfigSet | Represents a set of rotation configurations. | [Configuration.RotationConfig](Configuration.RotationConfig.md#irotationconfigset) |
| ISearchable | A setting the main window can draw and its search can find; implemented by all setting controls through Searchable. | [UI.SearchableConfigs](UI.SearchableConfigs.md#isearchable) |
| ItemConfig | The item config. | [Engine.Actions](Engine.Actions.md#itemconfig) |
| BaseItem.ItemCooldown | Reads the recast of an item from the game's action manager, by its normal quality id. An item has no charges: both charge counts are always 0. | [Engine.Actions](Engine.Actions.md#baseitemitemcooldown) |
| GameData:ItemGetter | Emits the items of one item search category (43) and three fixed filter groups as lazily created IBaseItem properties for the generated CustomRotation class … | [GameData.Getters](GameData.Getters.md#gamedataitemgetter) |
| BestiaryHelper.ItemType | XBMItemType | [Engine.Helpers](Engine.Helpers.md#bestiaryhelperitemtype) |
| ITexture | Represents an entity that has a texture. | [Engine.Data](Engine.Data.md#itexture) |
| JobChoiceConfigAttribute | Marks a settings field that keeps a table of choices per job; a source generator builds the property and its per-job tables. | [Engine.Attributes](Engine.Attributes.md#jobchoiceconfigattribute) |
| SourceGenerators:JobChoiceConfigGenerator | Source generator for fields marked with JobChoiceConfig: creates a property whose value is stored per job and per chosen rotation, with separate rotation … | [SourceGenerators](SourceGenerators.md#sourcegeneratorsjobchoiceconfiggenerator) |
| SourceGenerators:JobChoiceConfigGenerator.JobChoiceConfigModel | Holds what the JobChoiceConfig generator needs for one marked field: namespace, enclosing types, names, type, whether it can be created with new, copied … | [SourceGenerators](SourceGenerators.md#sourcegeneratorsjobchoiceconfiggeneratorjobchoiceconfigmodel) |
| JobChoiceSetting\`1 | Handles a setting that keeps a dictionary by name for each job, such as the options per chosen rotation. It takes no temporary override. | [Configuration.Settings](Configuration.Settings.md#jobchoicesetting1) |
| JobConfigAttribute | Marks a settings field that is kept per job; a source generator builds the property and its per-job values. | [Engine.Attributes](Engine.Attributes.md#jobconfigattribute) |
| SourceGenerators:JobConfigGenerator | Source generator for creating job configuration properties. | [SourceGenerators](SourceGenerators.md#sourcegeneratorsjobconfiggenerator) |
| SourceGenerators:JobConfigGenerator.JobConfigModel | Holds what the JobConfig generator needs for one marked field: namespace, enclosing types, names, type, whether it can be created with new, copied attributes … | [SourceGenerators](SourceGenerators.md#sourcegeneratorsjobconfiggeneratorjobconfigmodel) |
| JobFilter | Says for which jobs a setting is shown, built from roles and single jobs. | [UI.SearchableConfigs](UI.SearchableConfigs.md#jobfilter) |
| JobFilterType | Names the group of jobs a setting is shown for. | [Engine.Attributes](Engine.Attributes.md#jobfiltertype) |
| JobGaugeManager | Manages job gauges and provides thread-safe access to them. Initializes a new instance of the JobGaugeManager class. | [Engine.Data](Engine.Data.md#jobgaugemanager) |
| JobPriorityLists | The built-in job orders for the Dancer's partner, the Astrologian's cards, Kardia and Adloquium, best first. | [Engine.Data.Resources](Engine.Data.Resources.md#jobprioritylists) |
| JobRole | The role of jobs. | [Engine.Data](Engine.Data.md#jobrole) |
| JobRoleExtension | The extension of the job. | [Engine.Data](Engine.Data.md#jobroleextension) |
| JobsAttribute | Names the jobs a rotation class is for; the first one is the rotation's job. | [Engine.Attributes](Engine.Attributes.md#jobsattribute) |
| JobSetting\`1 | Handles a setting with a value per job, through the scope, override and default properties the source generator adds beside it. | [Configuration.Settings](Configuration.Settings.md#jobsetting1) |
| BeirutaSGE.KardiaSwapMode | One of None, TanksOnly, Everyone. | [Rotations.Healer.Sage](Rotations.Healer.Sage.md#beirutasgekardiaswapmode) |
| PositionalWatch.Key | What a learned positional bonus belongs to: action, whether it was pressed in combo, and the player's level. | [Engine.Helpers](Engine.Helpers.md#positionalwatchkey) |
| HotbarKeybindHelper.KeybindEntry | The next action together with its keybind text, replaced as one object so that text and action always belong together. | [UI.TeachingMode](UI.TeachingMode.md#hotbarkeybindhelperkeybindentry) |
| KillOrder | Concept 03, "Tötungsregeln", rules 2 and 3 (A588), with the fights in concept 21, K12: enemies that must fall together, after another, only in a place, or only … | [Engine.Helpers](Engine.Helpers.md#killorder) |
| GazeWatch.Kind | One of None, Gaze, Inverted. | [Engine.Helpers](Engine.Helpers.md#gazewatchkind) |
| BeastmasterRotation.KinNeeds | K7 (A971): the kin a board asks for, first the one most of its enemies name - from BossModReborn's preferred kinships of its opponents (each with the mechanic … | [Rotations.Limited.Beastmaster](Rotations.Limited.Beastmaster.md#beastmasterrotationkinneeds) |
| KinshipBorrowed | The gauge value of a borrowed kinship, combining the kin's action with the horn it was borrowed from; used only as text in the debug display. | [Rotations.Limited.Beastmaster](Rotations.Limited.Beastmaster.md#kinshipborrowed) |
| StatusCountdown.Laid | By its source too: the same status laid by two enemies stands twice, each with its own parameter and time. | [Engine.Helpers](Engine.Helpers.md#statuscountdownlaid) |
| StatusHelper.Laid | One status as laid: its bearer, its id and the object that put it on. Key for remembered end times. | [Engine.Helpers](Engine.Helpers.md#statushelperlaid) |
| HostileMovement.LaidArea | A damage area the player laid, with its place, size and duration, the enemies it was laid on and the seconds measured so far with enemies in it and with those … | [Engine.Helpers](Engine.Helpers.md#hostilemovementlaidarea) |
| CleanseByOthers.Landed | A cleanse of others on one member: when it landed, how many dispellable statuses the member had then and how many of them are awaited to go. | [Engine.Helpers](Engine.Helpers.md#cleansebyotherslanded) |
| CustomRotation.LandedStunTally | Counts how many hostiles in the surveyed radius carry a stun, from any source. | [Rotations.Core](Rotations.Core.md#customrotationlandedstuntally) |
| GazeWatch.Landing | A786: a cast gaze whose bar ended: the server resolves it about 0.3 s later, so it stays due until its packet. | [Engine.Helpers](Engine.Helpers.md#gazewatchlanding) |
| RaidLangs.Lang | Represents a language with replaceable text and sync data. | [Engine.Data](Engine.Data.md#raidlangslang) |
| CustomRotation.LastResortChoice | What the last resort question answers for one target (concept 07, "Der letzte Ausweg"). | [Rotations.Core](Rotations.Core.md#customrotationlastresortchoice) |
| LastResortHeal | What the last-resort heal of every healer - Benediction, Excogitation as a heal, Taurochole as a heal, the last charge of Essential Dignity - needs to know … | [Engine.Helpers](Engine.Helpers.md#lastresortheal) |
| LateBuff | Where inside the GCD an own damage buff goes (concept 03, "Der eigene Verstärker spät im GCD", A1475): its time starts with the landing, so a later press … | [Engine.Helpers](Engine.Helpers.md#latebuff) |
| DotReading.Layer | One layer of a figure: the game version it is of (empty before A1043, the oldest), how many readings, the highest. | [Configuration](Configuration.md#dotreadinglayer) |
| OtherConfiguration.LearnedFile\`1 | A table learned in play: nothing to download, merged with its file on every save ( SaveTracked{T}), and its load and save reported in words for the list window. | [Configuration](Configuration.md#otherconfigurationlearnedfile1) |
| LearnedSource | Holds who used an enemy action last and in which area. | [Configuration](Configuration.md#learnedsource) |
| LearnedSources | Which enemy used a learned action last, and where, for the learned tables' tabs (concept 13, "Stufe 5: Anzeige", A1350): action names repeat across bosses, and … | [Engine.Helpers](Engine.Helpers.md#learnedsources) |
| MainWindow.LearnedTab | One tab: its column headers and its rows, built off the draw path. | [UI.MainWindow](UI.MainWindow.md#mainwindowlearnedtab) |
| BeirutaAST.LightspeedOtherChargeUsage | One of Manual, Movement, MovementAndCap. | [Rotations.Healer.Astrologian](Rotations.Healer.Astrologian.md#beirutaastlightspeedotherchargeusage) |
| OtherConfiguration.ListFile | Stands for one stored list or table with its file: base of the kinds OtherConfiguration loads, resets and saves by name. | [Configuration](Configuration.md#otherconfigurationlistfile) |
| RecommendationWindow.ListScope | A list of the window (A816): Item before each item moves to the next column where due. | [UI.Windows](UI.Windows.md#recommendationwindowlistscope) |
| Loc | Holds the interface language and its texts: looks up translations by key with English as fallback, follows the plugin setting or Dalamud's language, counts … | [Engine.Localization](Engine.Localization.md#loc) |
| LocalClock | The time of day for what a person reads: windows, logs, file names. | [Engine.Helpers](Engine.Helpers.md#localclock) |
| OtherConfiguration.LocalFile\`1 | Stores a list or table that has no built-in entries as one whole JSON file; resetting it leaves it empty. | [Configuration](Configuration.md#otherconfigurationlocalfile1) |
| SourceGenerators:LocalizationGenerator.LocalizationFile | Holds one localization JSON file: language code (the file name without extension), path and raw text. Compares by value for the generator's cache. | [SourceGenerators](SourceGenerators.md#sourcegeneratorslocalizationgeneratorlocalizationfile) |
| SourceGenerators:LocalizationGenerator | Source generator that collects every translatable text of the code, checks it against en.json and the translation files, reports gaps as warnings RS005 to … | [SourceGenerators](SourceGenerators.md#sourcegeneratorslocalizationgenerator) |
| SourceGenerators:LocalizationKeys | Finds the translatable texts in the code and gives them their keys; used by the localization generator and by the export that writes en.json. | [SourceGenerators](SourceGenerators.md#sourcegeneratorslocalizationkeys) |
| LocalizedNamesAttribute | Marks an enum whose member names themselves are collected as texts to translate. | [Engine.Attributes](Engine.Attributes.md#localizednamesattribute) |
| LockedWindow | Concept 03, "Hilfsfenster": a window locked against moving cannot be dragged back once a change of resolution or monitor has left it outside the screen; ImGui … | [UI.Windows](UI.Windows.md#lockedwindow) |
| LockState | What a learned lock does in the running game version (concept 13, "Stufe 4"). | [Configuration](Configuration.md#lockstate) |
| LoosePack | Concept 03, "Gegner, die keine Fläche treffen darf" (A1423): the enemies a tank's area around himself fetches back from members who are no tank although it … | [Engine.Helpers](Engine.Helpers.md#loosepack) |
| ObjectHelper.LosCacheEntry | One remembered line-of-sight answer: the positions of player and target it holds for, when it expires (milliseconds, TickCount64) and whether the target was … | [Engine.Helpers](Engine.Helpers.md#objecthelperloscacheentry) |
| MachinistRotation | Base class of all Machinist rotations: Heat, Battery and Overheat gauge, ready checks, the Battery measurement between fights, and the settings of every PvE … | [Rotations.Ranged.Machinist.MachinistRotation](Rotations.Ranged.Machinist.MachinistRotation.md#machinistrotation) |
| MacroInfo | Names an individual or shared game macro by its index, for the duty start and end settings and, as a base class, for the action events. | [Configuration](Configuration.md#macroinfo) |
| MacroItem | The class to handle the event of macro. Constructer | [Engine.Data](Engine.Data.md#macroitem) |
| MacroUpdater | Runs the macros queued in DataCenter.Macros one after the other. | [Updaters](Updaters.md#macroupdater) |
| MainWindow | Is RSR's settings window. | [UI.MainWindow.MainWindow](UI.MainWindow.MainWindow.md#mainwindow) |
| MainWindowTab | Lists the pages of the main window in navigation order, each with the description shown on it. | [UI.MainWindow](UI.MainWindow.md#mainwindowtab) |
| MainWindowTabExtensions | Holds the icon lookup for the main window's tabs. | [UI.MainWindow](UI.MainWindow.md#mainwindowtabextensions) |
| MajorUpdater | The plugin's per-frame handler: loads the rotations, runs the updaters in their fixed order (targets, state, next action, press, watches, display) and cleans … | [Updaters](Updaters.md#majorupdater) |
| OtherConfiguration.MapChanges\`1 | Holds what a player added to and removed from a built-in map, as items per key. | [Configuration](Configuration.md#otherconfigurationmapchanges1) |
| OtherConfiguration.MapList\`1 | Stores a built-in map from an id, such as a territory, to several items, as the items the player added and removed per key. | [Configuration](Configuration.md#otherconfigurationmaplist1) |
| MappingTheRealm\_IPCSubscriber | Concept 03, "Arenagrenzen ohne BossMod-Modul" (A1670): MappingTheRealm replaces vnavmesh. | [Integrations.IPC](Integrations.IPC.md#mappingtherealm_ipcsubscriber) |
| GazeWatch.MarkerWatch | A "look" or "no look" marker and the eyes it was matched to, kept after their cast ends until it resolves (A789). | [Engine.Helpers](Engine.Helpers.md#gazewatchmarkerwatch) |
| MarkingHelper | Reads the target markers set in the game: which object carries which sign, the attack-marked and stop-marked targets, and a filter that drops stop-marked … | [Engine.Helpers](Engine.Helpers.md#markinghelper) |
| MaskedCarnivaleHelper | Provides per-mob elemental/physical resistance and status-vulnerability data sourced from the AOZContentBriefingBNpc game sheet, used in the Masked Carnivale … | [Engine.Helpers](Engine.Helpers.md#maskedcarnivalehelper) |
| MNK\_Reborn.MasterfulBlitzUse | One of UseAsAble, RiddleOfFireUse. | [Rotations.Melee.Monk](Rotations.Melee.Monk.md#mnk_rebornmasterfulblitzuse) |
| TankbusterTable.Match | One of OwnId, OwnName, OtherId, OtherName, None. | [Engine.Helpers](Engine.Helpers.md#tankbustertablematch) |
| MCH\_DefaultPvP | Rotation "Default PVP", a MachinistRotation. | [Rotations.Ranged.Machinist](Rotations.Ranged.Machinist.md#mch_defaultpvp) |
| MCH\_Reborn | Concept 14, "Maschinist": Wildfire deals nothing on an enemy that dies under it. | [Rotations.Ranged.Machinist](Rotations.Ranged.Machinist.md#mch_reborn) |
| MedicineItem | A tincture that raises one main attribute. Usable where the job's tincture setting allows it and while no channel that is to be kept runs. | [Engine.Actions](Engine.Actions.md#medicineitem) |
| MedicineType | The type of the medicine | [Engine.Actions](Engine.Actions.md#medicinetype) |
| BeirutaRDM.MeleeComboTrack | One of None = 0, SingleTarget = 1, AoE = 2. | [Rotations.Magical.RedMage](Rotations.Magical.RedMage.md#beirutardmmeleecombotrack) |
| MiscUpdater | Keeps the entry in the server info bar and finds or pulses the hotbar slots of an action for the simulated key press. | [Updaters](Updaters.md#miscupdater) |
| MNK\_DefaultPvP | Rotation "Default PvP", a MonkRotation. | [Rotations.Melee.Monk](Rotations.Melee.Monk.md#mnk_defaultpvp) |
| MNK\_Reborn | Defines the Reborn PvE rotation of the Monk: its options, countdown, abilities and GCDs, with the rules for Perfect Balance, the Blitz and Riddle of Fire. | [Rotations.Melee.Monk](Rotations.Melee.Monk.md#mnk_reborn) |
| MaskedCarnivaleHelper.MobData | One enemy's row of the Masked Carnivale briefing sheet: the resistance values per element and damage type, and ten control flags that are set where the enemy … | [Engine.Helpers](Engine.Helpers.md#maskedcarnivalehelpermobdata) |
| MobResistance | Represents the resistance level of a Masked Carnivale mob to a particular damage type. | [Engine.Helpers](Engine.Helpers.md#mobresistance) |
| DeepDungeonPomanders.Moment | One of AgainstBoss, BeforeDeath, AgainstAttacker. | [Engine.Helpers](Engine.Helpers.md#deepdungeonpomandersmoment) |
| MonkRotation | Provides the Monk base for rotations: gauge values, statuses, replaced-action checks and the settings of its PvE and PvP actions. | [Rotations.Melee.Monk.MonkRotation](Rotations.Melee.Monk.MonkRotation.md#monkrotation) |
| MonsterHunterDefault | Rotation "Monster Hunter", a MonsterHunterRotation. | [Rotations.Duties](Rotations.Duties.md#monsterhunterdefault) |
| MonsterHunterRotation | Serves as the empty base class of the duty rotations for the Monster Hunter fights (Rathalos, Arkveld); it adds nothing to DutyRotation but those territories. | [Rotations.Duties](Rotations.Duties.md#monsterhunterrotation) |
| BlueMageRotation.MoonFlutePlan | The best Moon Flute window within reach. | [Rotations.Limited.BlueMage](Rotations.Limited.BlueMage.md#bluemagerotationmoonfluteplan) |
| MoveForecast | Concept 03, "Zauberbeginn vor dem eigenen Gehen: gelernter Vorlauf und Pause" (A880): when the player walks, measured on him, so that RSR begins no spell his … | [Engine.Helpers](Engine.Helpers.md#moveforecast) |
| MovementLock | When "Lock movement while casting" holds the character and when it yields (concept 03, "Bewegungssperre beim Wirken und die KI von BossMod", A649-A652). | [Engine.Helpers](Engine.Helpers.md#movementlock) |
| MainWindow.MovementSafetyResult | Holds the outcome of the movement safety check for the debug display: safe, not safe or not applicable, with the reason unless safe. | [UI.MainWindow](UI.MainWindow.md#mainwindowmovementsafetyresult) |
| MainWindow.MovementSafetyStatus | One of Safe, NotSafe, NotApplicable. | [UI.MainWindow](UI.MainWindow.md#mainwindowmovementsafetystatus) |
| DataCenter.MoveSafetyRefusal | One refusal of the movement safety check. | [Engine.State](Engine.State.md#datacentermovesafetyrefusal) |
| MovingUpdater | Decides each cycle, while RSR presses, whether the game may move the player: locked during a spell or ticked channel and just before RSR starts one, unless … | [Updaters](Updaters.md#movingupdater) |
| MpPotionItem | An MP potion. Usable with the setting on, when the player's MP is below the set share and at least as much MP is missing as the potion's stated amount. | [Engine.Actions](Engine.Actions.md#mppotionitem) |
| ChurinDRK.MpStrategy | Player option for when MP goes into Edge or Flood of Darkness: by burst timing, at a fixed MP amount, only near the cap, or whenever affordable. | [Rotations.Tank.DarkKnight](Rotations.Tank.DarkKnight.md#churindrkmpstrategy) |
| ChurinMNK.Nadi | One of None, Lunar, Solar. | [Rotations.Melee.Monk](Rotations.Melee.Monk.md#churinmnknadi) |
| WAR\_Reborn.NascentFlashTargetStrategy | One of LowestHP, HealerFirst, HealerOnly, ByDanger. | [Rotations.Tank.Warrior](Rotations.Tank.Warrior.md#war_rebornnascentflashtargetstrategy) |
| Navmesh\_IPCSubscriber | Concept 03, "Arenagrenzen ohne BossMod-Modul" (A934): vnavmesh's mesh, built from the zone's collision, says whether a landing point has floor under it … | [Integrations.IPC](Integrations.IPC.md#navmesh_ipcsubscriber) |
| NextAct | An action queued by command with the time it lapses and the target it was given for, if any. | [Engine.Data](Engine.Data.md#nextact) |
| NextActionWindow | Small info window that shows the next action as a clickable icon under a GCD progress bar, optionally with its hotbar key and, in teaching mode, its target. | [UI.Windows](UI.Windows.md#nextactionwindow) |
| NightmareWatch | Concept 01, C1 "Albtraum der Dressur" (A1258): which kinds of enemies a Nightmare holds, as this session has shown it - one that landed, one the game reported … | [Engine.Helpers](Engine.Helpers.md#nightmarewatch) |
| NIN\_DefaultPvP | Rotation "Default PVP", a NinjaRotation. | [Rotations.Melee.Ninja](Rotations.Melee.Ninja.md#nin_defaultpvp) |
| NIN\_Reborn | Concept 01, NIN, "Meisui geht erst, wenn seine 50 Ninki in die Leiste passen" and "Flächenwahl nach Potenz" (A1764). | [Rotations.Melee.Ninja.NIN_Reborn](Rotations.Melee.Ninja.NIN_Reborn.md#nin_reborn) |
| NinjaRotation | Provides the Ninja base for rotations: gauge values, mudra and replaced-action checks, area against single-target choices by potency, and the settings of its … | [Rotations.Melee.Ninja.NinjaRotation](Rotations.Melee.Ninja.NinjaRotation.md#ninjarotation) |
| BeirutaNIN.NinjutsuExecutionDef | Recipe for one ninjutsu: the queued action it answers, the check that the mudras already form it, its final cast and the mudra steps leading there. | [Rotations.Melee.Ninja](Rotations.Melee.Ninja.md#beirutaninninjutsuexecutiondef) |
| BeirutaNIN.NINPotionPreset | One of Standard0611, Standard0510. | [Rotations.Melee.Ninja](Rotations.Melee.Ninja.md#beirutaninninpotionpreset) |
| NoCastingStatusHelper | The statuses under which acting harms the player, told by their own effect text: damage with every action, or a moment at which acting sets off the penalty … | [Engine.Helpers](Engine.Helpers.md#nocastingstatushelper) |
| CrucibleRoute.Node | Describes a space: its move, kind, battle (XBMBattleDetail row), whether it can be a campsite or a battle, the indices into the board's Camps (rest limits) of … | [Engine.Helpers](Engine.Helpers.md#crucibleroutenode) |
| NodeAttribute | Assigns a setting to the node of the settings file it is stored under. A public settable property without it fails the schema unless marked otherwise. | [Engine.Attributes](Engine.Attributes.md#nodeattribute) |
| NoFallDamageUpdater | "No fall damage": the game's fall damage function returns zero while the setting is on. | [Updaters](Updaters.md#nofalldamageupdater) |
| NotLocalizedAttribute | Excludes a field from the texts to translate; its description is shown in English. | [Engine.Attributes](Engine.Attributes.md#notlocalizedattribute) |
| NotSettingAttribute | Marks a property of the settings class that the settings schema leaves out. | [Engine.Attributes](Engine.Attributes.md#notsettingattribute) |
| ObjectHelper | Get the information from object. | [Engine.Helpers.ObjectHelper](Engine.Helpers.ObjectHelper.md#objecthelper) |
| ObjectListDelay\`1 | A class to delay the object list checking. Initializes a new instance of the ObjectListDelay{T} class. | [Engine.Data](Engine.Data.md#objectlistdelay1) |
| SleepInterruptWatch.Observation | One target of the player's Sleep or Repose. | [Engine.Helpers](Engine.Helpers.md#sleepinterruptwatchobservation) |
| StunWatch.Observation | One target of an action set, as far as stuns are concerned. | [Engine.Helpers](Engine.Helpers.md#stunwatchobservation) |
| OneWithNatureOrder | One of Neither = 0, Tempered = 1, Borrow = 2. | [Rotations.Limited.Beastmaster](Rotations.Limited.Beastmaster.md#onewithnatureorder) |
| Rabbs\_BLM.Openchoice | One of Standard, AltFlare. | [Rotations.Magical.BlackMage](Rotations.Magical.BlackMage.md#rabbs_blmopenchoice) |
| DRK\_Reborn.OpenerActionStrategy | One of Unmend, Shadowstride. | [Rotations.Tank.DarkKnight](Rotations.Tank.DarkKnight.md#drk_rebornopeneractionstrategy) |
| BLM\_Reborn.OpenerChoice | One of Standard57, AltFlare. | [Rotations.Magical.BlackMage](Rotations.Magical.BlackMage.md#blm_rebornopenerchoice) |
| BeirutaSGE.OpenerStrategy | One of ToxikonOpener, PneumaOpener. | [Rotations.Healer.Sage](Rotations.Healer.Sage.md#beirutasgeopenerstrategy) |
| SGE\_Reborn.OpenerStrategy | One of ToxikonOpener, PneumaOpener. | [Rotations.Healer.Sage](Rotations.Healer.Sage.md#sge_rebornopenerstrategy) |
| ChurinMNK.OpenerType | One of DoubleLunar, SolarLunar, TripleLunar. | [Rotations.Melee.Monk](Rotations.Melee.Monk.md#churinmnkopenertype) |
| ChurinMNK.OpenerVariation | One of DragonKick5, DragonKick7, Demolish7. | [Rotations.Melee.Monk](Rotations.Melee.Monk.md#churinmnkopenervariation) |
| Rabbs\_BLM.OpenWhen | One of Never, BossInRoom, BossIsTarget, Allday. | [Rotations.Magical.BlackMage](Rotations.Magical.BlackMage.md#rabbs_blmopenwhen) |
| BeirutaRDM.OpenWindowGcd | One of ZeroGcd, OneGcd, TwoGcd. | [Rotations.Magical.RedMage](Rotations.Magical.RedMage.md#beirutardmopenwindowgcd) |
| BeirutaPCT.OpenWindowMode | One of Balance, ZeroGcd. | [Rotations.Magical.Pictomancer](Rotations.Magical.Pictomancer.md#beirutapctopenwindowmode) |
| OrbonneDefault | Rotation "Orbonne Monastery", a OrbonneRotation. | [Rotations.Duties](Rotations.Duties.md#orbonnedefault) |
| OrbonneRotation | Serves as the empty base class of the duty rotations for the Orbonne Monastery; it adds nothing to DutyRotation but that territory. | [Rotations.Duties](Rotations.Duties.md#orbonnerotation) |
| OtherConfiguration.OrderList | Stores a job priority order. The file holds the whole order once the player changed it, and an empty list while it equals the built-in one. | [Configuration](Configuration.md#otherconfigurationorderlist) |
| GazeWatch.Origin | One of Cast, PlayerStatus, MemberStatus, Marker, Module. | [Engine.Helpers](Engine.Helpers.md#gazewatchorigin) |
| OtherCommandType | Some Other Commands. | [Engine.Data](Engine.Data.md#othercommandtype) |
| OtherConfiguration | Holds the lists and learned tables kept in files beside the settings - action, status and territory lists, job orders, everything learned in play - and loads … | [Configuration.OtherConfiguration](Configuration.OtherConfiguration.md#otherconfiguration) |
| CustomRotation.OutlivingTally | Carries the status until the stun would land, and lives long enough to be stunned after it: until the status ends, the stuns it still takes and the GCD in … | [Rotations.Core](Rotations.Core.md#customrotationoutlivingtally) |
| CustomRotation.OutputTally | Adds up the damage output in percent of the hostiles in the surveyed radius, 100 for an enemy that is not weakened. | [Rotations.Core](Rotations.Core.md#customrotationoutputtally) |
| OverlayWindow | Invisible full-screen window without inputs that paints the hotbar highlights of the teaching mode over the game. | [UI.Windows](UI.Windows.md#overlaywindow) |
| ConfigStore.OverrideState | Holds the temporary overrides on one setting in the order they were set, the last one in effect, and the user's own value to return to (null for a per-job … | [Configuration.Settings](Configuration.Settings.md#configstoreoverridestate) |
| OwnBurstPresses | Concept 14, "Alle Jobs: warten auf eine Aktion, die RSR nicht drückt" (A1735): when the player's own actions took effect in this fight, to tell a burst action … | [Engine.Helpers](Engine.Helpers.md#ownburstpresses) |
| OwnHitWatch | What the player's own hits show: the damage one point of potency deals, and - for spells whose effect text says they do nothing to an enemy of higher level … | [Engine.Helpers](Engine.Helpers.md#ownhitwatch) |
| OwnSpeed | The player's own speed, determined instead of assumed (concept 03, "Die eigene Geschwindigkeit", A872): a method to measure what a GCD takes, where seconds … | [Engine.Helpers](Engine.Helpers.md#ownspeed) |
| OwnWindows | The own damage buffs that open a window ( ActionBasicInfo.IsOwnDamageWindow) of the running rotation, for the questions about the time beyond the next GCD … | [Engine.Helpers](Engine.Helpers.md#ownwindows) |
| FirstStartTutorialWindow.PageLink | A button in a step's header: its label, the settings page it opens and an optional action run after opening. | [UI.Windows](UI.Windows.md#firststarttutorialwindowpagelink) |
| PaladinRotation | Base class of all Paladin rotations: Oath Gauge, status and ready checks, Hallowed Ground as invulnerability, and the settings of every PvE and PvP action of … | [Rotations.Tank.Paladin.PaladinRotation](Rotations.Tank.Paladin.PaladinRotation.md#paladinrotation) |
| ObjectHelper.ParrySide | One of None = 0, Front = 1, Back = 2, Left = 4, Right = 8. | [Engine.Helpers](Engine.Helpers.md#objecthelperparryside) |
| ParryWatch | Concept 03, "Gegner, die deine Seite pariert" (A734, A1422): the enemies whose Directional Parry guards the side the player stands on. | [Engine.Helpers](Engine.Helpers.md#parrywatch) |
| PCT\_DefaultPvP | Rotation "Default PvP", a PictomancerRotation. | [Rotations.Magical.Pictomancer](Rotations.Magical.Pictomancer.md#pct_defaultpvp) |
| PCT\_Reborn | Rotation "Reborn", a PictomancerRotation. | [Rotations.Magical.Pictomancer](Rotations.Magical.Pictomancer.md#pct_reborn) |
| GazeWatch.Pending | A783, A786, A809: a gaze RSR acted on, until a packet judges it (Learn). | [Engine.Helpers](Engine.Helpers.md#gazewatchpending) |
| TankSwapWatch.Pending | A tank swap by Shirk: the enemy, the tank it should go to, and the receiver's enmity after the transfer relative to the player's. | [Engine.Helpers](Engine.Helpers.md#tankswapwatchpending) |
| TankbusterForecast.Pending | An own action pressed or gone out whose new status has not shown yet. | [Engine.Helpers](Engine.Helpers.md#tankbusterforecastpending) |
| DataCenter.PendingHealTarget | Holds one target of a heal cast that waits for confirmation: its id, the reported amount and its health and maximum when the effect was seen. | [Engine.State](Engine.State.md#datacenterpendinghealtarget) |
| PerLanguage\`1 | A list with texts that is built once: on the first read, and again when the language changes. Built at load it would stay in the language of that moment. | [Engine.Localization](Engine.Localization.md#perlanguage1) |
| PhantomDefault | Serves as the default rotation of the phantom jobs of the Occult Crescent: offers their attacks, heals, raises, mitigation, interrupts and dispels by the … | [Rotations.Duties.PhantomDefault](Rotations.Duties.PhantomDefault.md#phantomdefault) |
| DutyRotation.PhantomJob | Lists the phantom jobs of the Occult Crescent; None stands for no phantom job or another area. Its numbers index the array of phantom levels. | [Rotations.Duties](Rotations.Duties.md#dutyrotationphantomjob) |
| PhantomJobExtensions | Holds the extension that gives phantom jobs their Chinese names. | [Rotations.Duties](Rotations.Duties.md#phantomjobextensions) |
| PhantomRotation | Represents a rotation for phantom duties in the game. | [Rotations.Duties](Rotations.Duties.md#phantomrotation) |
| BeirutaPCT.Phase112 | One of None, Armed, Filler, Second. | [Rotations.Magical.Pictomancer](Rotations.Magical.Pictomancer.md#beirutapctphase112) |
| BeirutaSGE.PhlegmaOpenerTiming | One of ZeroSeconds, ThreeSeconds, SixSeconds. | [Rotations.Healer.Sage](Rotations.Healer.Sage.md#beirutasgephlegmaopenertiming) |
| PhoenixDownItem | The Phoenix Down as an item that raises the picked dead member. | [Engine.Actions](Engine.Actions.md#phoenixdownitem) |
| Phrase | A reason for two readers: English in the log ( ToString), the language of the interface in a window ( Shown). | [Engine.Localization](Engine.Localization.md#phrase) |
| PhraseHandler | Takes an interpolated string apart: the sentence with a placeholder for each value, and the values. | [Engine.Localization](Engine.Localization.md#phrasehandler) |
| PictomancerRotation | Base of the Pictomancer rotations: exposes paint, palette, canvas and creature flags, own statuses and button replacements, and sets the use conditions of the … | [Rotations.Magical.Pictomancer.PictomancerRotation](Rotations.Magical.Pictomancer.PictomancerRotation.md#pictomancerrotation) |
| PvPDamageTaken.Place | Where an action states what a status does; the first named place wins. | [Engine.Helpers](Engine.Helpers.md#pvpdamagetakenplace) |
| DotPlanner.Plan | Values one damage over time on one target in potency - ticks, damage-taken bonus and hit - given the running one's time left, the target's expected death and … | [Engine.Helpers](Engine.Helpers.md#dotplannerplan) |
| CustomRotation.PlanCandidate | Holds one own mitigation the tankbuster plan can spend: the action, its damage factor, barrier, cost (recast) and whether it was refused a moment ago. | [Rotations.Core](Rotations.Core.md#customrotationplancandidate) |
| CustomRotation.PlanState | The states of concept 09, "Die Zustände je Wirken", that a plan can be in. | [Rotations.Core](Rotations.Core.md#customrotationplanstate) |
| PLD\_DefaultPvP | Rotation "Default PVP", a PaladinRotation. | [Rotations.Tank.Paladin](Rotations.Tank.Paladin.md#pld_defaultpvp) |
| PLD\_Reborn | Rotation "Reborn", a PaladinRotation. | [Rotations.Tank.Paladin](Rotations.Tank.Paladin.md#pld_reborn) |
| PluginCompatibility | Lists the plugins known to conflict and answers whether a plugin is installed or running, by display or internal name in any case, from a list refreshed at … | [Engine.Data](Engine.Data.md#plugincompatibility) |
| PluginLanguage | The languages the interface can be shown in; Auto follows Dalamud's own language setting. The descriptions are the names shown in the settings. | [Engine.Localization](Engine.Localization.md#pluginlanguage) |
| PolylineDrawing | Overlay element made of connected points: filled if the thickness is 0, a closed line if positive, an open line of its absolute value if negative. | [UI.TeachingMode](UI.TeachingMode.md#polylinedrawing) |
| RPR\_Reborn.PoolingType | One of None, Standard, Invasive. | [Rotations.Melee.Reaper](Rotations.Melee.Reaper.md#rpr_rebornpoolingtype) |
| PositionalMove | Concept 02, "Bewegung in die Seite über BossMods Bewegungsmodul" (A928): while the next GCD of a melee needs a side the player is not on and True North does … | [Engine.Helpers](Engine.Helpers.md#positionalmove) |
| PositionalWatch | Positionals as the game judges them (concept 02, "Positionals: wo stehen, wer bewegt, wann True North", A819). | [Engine.Helpers](Engine.Helpers.md#positionalwatch) |
| Rabbs\_BLM.Potchoice | One of Never, WithOthers, Q2M, Allday. | [Rotations.Magical.BlackMage](Rotations.Magical.BlackMage.md#rabbs_blmpotchoice) |
| CustomRotation.Potions | Lightweight potion manager focused purely on condition tracking and timing presets. | [Rotations.Core](Rotations.Core.md#customrotationpotions) |
| CustomRotation.PotionStrategy | Simplified potion strategy for timing-based potion usage | [Rotations.Core](Rotations.Core.md#customrotationpotionstrategy) |
| ChurinDNC.PotsDuringStepStrategy | Defines when to use potions in relation to dance steps during combat, allowing for strategic timing of potion effects either before or after executing dance … | [Rotations.Ranged.Dancer](Rotations.Ranged.Dancer.md#churindncpotsduringstepstrategy) |
| BeirutaAST.PotTiming | One of Opener, TwoMinutes. | [Rotations.Healer.Astrologian](Rotations.Healer.Astrologian.md#beirutaastpottiming) |
| BeirutaSCH.PotTiming | One of Opener, TwoMinutes. | [Rotations.Healer.Scholar](Rotations.Healer.Scholar.md#beirutaschpottiming) |
| BeirutaSGE.PotTiming | One of Opener, TwoMinutes. | [Rotations.Healer.Sage](Rotations.Healer.Sage.md#beirutasgepottiming) |
| BeirutaWHM.PotTiming | One of Opener, TwoMinutes. | [Rotations.Healer.WhiteMage](Rotations.Healer.WhiteMage.md#beirutawhmpottiming) |
| BMRTimeline\_IPCSubscriber.PredictedDamage | One entry of Hints.GetPredictedDamage, named as BossModReborn names its fields: the kind by its enum member's name, the seconds until it lands, the entity ids … | [Integrations.IPC](Integrations.IPC.md#bmrtimeline_ipcsubscriberpredicteddamage) |
| PredictedDamageType | Describes the type of incoming damage predicted by BossModReborn, used to determine appropriate mitigation or response actions. | [Engine.Data](Engine.Data.md#predicteddamagetype) |
| BeirutaWHM.PresenceOfMindOpenerTiming | One of ZeroSeconds, ThreeSeconds, SixSeconds. | [Rotations.Healer.WhiteMage](Rotations.Healer.WhiteMage.md#beirutawhmpresenceofmindopenertiming) |
| PositionalWatch.Press | A positional action sent and awaiting the game's answer: target, needed side, margin inside that side in radians (negative outside), whether deep in the right … | [Engine.Helpers](Engine.Helpers.md#positionalwatchpress) |
| BeastmasterRotation.ProcEffect | A1016: what the granted status does, by its effect text. | [Rotations.Limited.Beastmaster](Rotations.Limited.Beastmaster.md#beastmasterrotationproceffect) |
| BeastmasterRotation.ProcTrigger | A1016: what makes a piece grant its status. | [Rotations.Limited.Beastmaster](Rotations.Limited.Beastmaster.md#beastmasterrotationproctrigger) |
| GameData:Program | Entry point for the RotationSolver GameData program. | [GameData](GameData.md#gamedataprogram) |
| PropertySetting\`1 | Handles a setting stored as one plain property of Configs, the same for every job. | [Configuration.Settings](Configuration.Settings.md#propertysetting1) |
| BeirutaSCH.ProtractionUsageStrategy | One of SignalOnly, HelpOnly, Both. | [Rotations.Healer.Scholar](Rotations.Healer.Scholar.md#beirutaschprotractionusagestrategy) |
| PullGuard | Concept 03, "Den Kampf eröffnen: Bereitschaftsanfrage und Countdown" (A879, A1036): RSR opens no fight while a ready check is open and no countdown runs … | [Engine.Helpers](Engine.Helpers.md#pullguard) |
| DeepDungeonStones.Purpose | One of Never, Rescue, RescueOffBossFloor, KillBoss, Ally, BossFloor. | [Engine.Helpers](Engine.Helpers.md#deepdungeonstonespurpose) |
| PvPDamageTaken | The share of a hit a PvP target takes under its statuses: 0.5 under Rampart, 1.25 under Rampage (concept 25, "PvP: Wechselwirkungen und Synergien", A1489). | [Engine.Helpers](Engine.Helpers.md#pvpdamagetaken) |
| CustomRotation.PvPLimitBreakRow | Rows of the Action sheet for the PvP Limit Breaks with a condition of their own. | [Rotations.Core](Rotations.Core.md#customrotationpvplimitbreakrow) |
| Rabbs\_BLM | Rotation "Rabbs Blackest Mage", a BlackMageRotation. | [Rotations.Magical.BlackMage](Rotations.Magical.BlackMage.md#rabbs_blm) |
| DowntimeHold.RaidBuff | One raid buff of another member: its share of the damage, seconds until its next use (negative while it runs), how long it lasts and how often it comes. | [Engine.Helpers](Engine.Helpers.md#downtimeholdraidbuff) |
| RaidLangs | Describes a JSON file of per-language replacements for sync and text entries. Nothing in the plugin uses it. | [Engine.Data](Engine.Data.md#raidlangs) |
| RaiseProtection | What the raise protection (Transcendent, status 418) is worth right now: which announced hit on the player lands while it lasts, and which lands after it … | [Engine.Helpers](Engine.Helpers.md#raiseprotection) |
| RaiseType | Specifies who to raise. | [Engine.Data](Engine.Data.md#raisetype) |
| RandomDelay | Delays a boolean's change to true by a random time from the given range; a change to false passes at once. Initializes a new instance of the RandomDelay struct. | [Engine.Data](Engine.Data.md#randomdelay) |
| RangeAttribute | The range of the configs. | [Engine.Attributes](Engine.Attributes.md#rangeattribute) |
| CrucibleBoard.RankSlot | A729: the two values kept per key and rank in the stores by rank but the hits. | [Engine.Helpers](Engine.Helpers.md#crucibleboardrankslot) |
| RDM\_DefaultPvP | Rotation "Default PVP", a RedMageRotation. | [Rotations.Magical.RedMage](Rotations.Magical.RedMage.md#rdm_defaultpvp) |
| RDM\_Reborn | Rotation "Reborn", a RedMageRotation. | [Rotations.Magical.RedMage](Rotations.Magical.RedMage.md#rdm_reborn) |
| FamiliarAreas.Reach | Counts over uses of a familiar's area: how many other enemies were in the fight and how many of them it reached. | [Engine.Helpers](Engine.Helpers.md#familiarareasreach) |
| ReadableText | The readable line length of RSR's text, in one place for windows and tooltips (concept 03, "Hilfsfenster", A654): a text of up to LongestSingleLine characters … | [UI](UI.md#readabletext) |
| ReaperRotation | Base class of all Reaper rotations: soul gauges, status and ready checks, and the settings of every PvE and PvP action of the job. | [Rotations.Melee.Reaper.ReaperRotation](Rotations.Melee.Reaper.ReaperRotation.md#reaperrotation) |
| ActionManagerEx.ReceiveActionEffectDelegate | Signature of the game function that handles an arriving action effect, for its hook. | [Engine.Helpers](Engine.Helpers.md#actionmanagerexreceiveactioneffectdelegate) |
| RecommendationWindow | The one frame of RSR's recommendation windows (Crucible team, shop, treasure, spoils, campsite, route; Masked Carnivale set): the scheme of RebornMaterial … | [UI.Windows](UI.Windows.md#recommendationwindow) |
| EnemyDanger.Record | What one enemy did to the party in this fight: damage and hits, healing of other enemies and what it gained them, and the moments its rate per second is … | [Engine.Helpers](Engine.Helpers.md#enemydangerrecord) |
| StunWatch.Record | What is known about the stuns on one enemy: how many landed since it was last immune, those still in flight, whether it is immune now, and since when the wear … | [Engine.Helpers](Engine.Helpers.md#stunwatchrecord) |
| RedMageRotation | Base of the Red Mage rotations: exposes both mana gauges, mana stacks and own statuses, names Verraise as the resurrection, works out the mana wanted for the … | [Rotations.Magical.RedMage.RedMageRotation](Rotations.Magical.RedMage.RedMageRotation.md#redmagerotation) |
| ReflectionHelper | Finds public static properties and methods, and all methods, of a type together with its base types; the two list lookups are cached per type. | [Engine.Helpers](Engine.Helpers.md#reflectionhelper) |
| RefutedGaze | A gaze cast whose own packet refuted how RSR reads it ( OtherConfiguration.RefutedGazes, concept 03, "Blickangriffe: nicht in einen Blick drehen"): in which … | [Configuration](Configuration.md#refutedgaze) |
| ReportedDamage | Damage the game has reported on the player or a party member and not yet taken from his health (concept 09, "Ein gemeldeter Treffer, der tötet", A617; concept … | [Engine.Helpers](Engine.Helpers.md#reporteddamage) |
| ReportState | Where a reported effect stands in the client's list ( ReportedDamage.StateOf). | [Engine.Helpers](Engine.Helpers.md#reportstate) |
| BeastmasterRotation.Resting | A hurt familiar at the campsite: its HP and maximum now, the maximum a rest leaves it (without its feed, unless a Lily Simular keeps it), whether the rest … | [Rotations.Limited.Beastmaster](Rotations.Limited.Beastmaster.md#beastmasterrotationresting) |
| OtherConfiguration.RevisedStore\`1 | A learned table with revisions (concept 13, "Stufe 1: Speicher, Übernahme, Sicherung"): per entry a running layer - the readings of the game version and … | [Configuration](Configuration.md#otherconfigurationrevisedstore1) |
| RevisionEntry\`1 | One learned entry: the readings of the running revision, those of the ones before, and the invalid ones. | [Configuration](Configuration.md#revisionentry1) |
| RevisionFile\`1 | The file of a learned table with revisions (concept 13, "Stufe 1: Speicher, Übernahme, Sicherung"): per entry a running and a taken-over layer, and what was … | [Configuration](Configuration.md#revisionfile1) |
| RevisionLayer\`1 | The readings of one revision - or of several, in the taken-over layer - of one entry. | [Configuration](Configuration.md#revisionlayer1) |
| RevisionQuarantine | An invalid value, as text: a value that is not finite does not survive every JSON reader as a number. | [Configuration](Configuration.md#revisionquarantine) |
| MNK\_Reborn.RiddleOfFireFirst | One of Brotherhood, PerfectBalance. | [Rotations.Melee.Monk](Rotations.Melee.Monk.md#mnk_rebornriddleoffirefirst) |
| RotationAttribute | Your custom rotation attribute. | [Engine.Attributes](Engine.Attributes.md#rotationattribute) |
| RotationUpdater.RotationBuild | One build of a job's rotations on the game's thread, for the line that names what it cost there and how much of it was compiling (concept 24, "Der erste Aufbau … | [Updaters](Updaters.md#rotationupdaterrotationbuild) |
| RotationConfigAttribute | Makes a rotation's property an option in the settings window: its game mode, name, tooltip, parent option with the value that shows it, phantom job, and … | [Engine.Attributes](Engine.Attributes.md#rotationconfigattribute) |
| RotationConfigBase | Base class for rotation configuration. | [Configuration.RotationConfig](Configuration.RotationConfig.md#rotationconfigbase) |
| RotationConfigBoolean | Represents an on/off option of a rotation. As a command it takes true or false; any other text, or none, flips the value. | [Configuration.RotationConfig](Configuration.RotationConfig.md#rotationconfigboolean) |
| RotationConfigCombo | Represents a rotation option with the members of an enum as choices, shown as a list or, on request with two or three choices, as segments. | [Configuration.RotationConfig](Configuration.RotationConfig.md#rotationconfigcombo) |
| RotationConfigComparer | Compares rotation options by name only, so a set of options holds each name once. | [Configuration.RotationConfig](Configuration.RotationConfig.md#rotationconfigcomparer) |
| RotationConfigFloat | Represents a decimal option of a rotation with its range, step and unit; without a range attribute it is a share from 0 to 1. | [Configuration.RotationConfig](Configuration.RotationConfig.md#rotationconfigfloat) |
| RotationConfigInt | Represents a whole-number option of a rotation with its range and step, 0 to 10 without a range attribute. | [Configuration.RotationConfig](Configuration.RotationConfig.md#rotationconfigint) |
| RotationConfigSet | Represents a set of rotation configurations. | [Configuration.RotationConfig](Configuration.RotationConfig.md#rotationconfigset) |
| RotationConfigString | Represents a text option of a rotation. As a command it takes everything after the name, trimmed; the name alone changes nothing. | [Configuration.RotationConfig](Configuration.RotationConfig.md#rotationconfigstring) |
| RotationDescAttribute | Names the actions and an optional text behind a macro command. | [Engine.Attributes](Engine.Attributes.md#rotationdescattribute) |
| GameData:RotationGetter | Builds the generated abstract rotation class of one job: namespace, Jobs attribute, job gauge, actions, PvE and PvP limit breaks and traits. | [GameData.Getters](GameData.Getters.md#gamedatarotationgetter) |
| RotationHelper | Display helpers for rotations: the colour of a rotation's name and cached lookups of its attributes, used by the windows. | [Engine.Helpers](Engine.Helpers.md#rotationhelper) |
| RotationSolverPlugin | Stands for the plugin itself: Dalamud creates, loads and disposes it, and it owns RSR's windows, the IPC functions and the start and stop of every updater. | [Plugin](Plugin.md#rotationsolverplugin) |
| RotationSolverRecord | Records usage statistics for the Rotation Solver. | [Configuration](Configuration.md#rotationsolverrecord) |
| RotationType | Which version of a job's kit a rotation is written for. | [Engine.Data](Engine.Data.md#rotationtype) |
| RotationUpdater | Finds the rotation classes of this library, creates them per job on demand, picks the job and duty rotation that run, and holds their actions. | [Updaters](Updaters.md#rotationupdater) |
| BeastmasterRotation.RouteState | The state a way is walked with (A663: to the final fight, included): the player's share of HP, the lowest share of the final fight's healers and that share as … | [Rotations.Limited.Beastmaster](Rotations.Limited.Beastmaster.md#beastmasterrotationroutestate) |
| RPR\_DefaultPvP | Rotation "Default PVP", a ReaperRotation. | [Rotations.Melee.Reaper](Rotations.Melee.Reaper.md#rpr_defaultpvp) |
| RPR\_Reborn | Rotation "Reborn", a ReaperRotation. | [Rotations.Melee.Reaper](Rotations.Melee.Reaper.md#rpr_reborn) |
| RSCommands | Handles the plugin's chat commands and what they set off: switching state and special windows, changing settings, queueing actions, pressing the next action … | [Commands.RSCommands](Commands.RSCommands.md#rscommands) |
| EncounterImmunity.Rule | One immunity condition: the target's name, statuses it must have or lack, and statuses or roles of the player. | [Engine.Helpers](Engine.Helpers.md#encounterimmunityrule) |
| BeastmasterTPPlan.Rules | What holds for the whole plan. | [Rotations.Limited.Beastmaster](Rotations.Limited.Beastmaster.md#beastmastertpplanrules) |
| CrucibleBoard.RunField | A1062: the values of one run in CrucibleFamiliarRuns, each at its run's key plus the field. | [Engine.Helpers](Engine.Helpers.md#crucibleboardrunfield) |
| BeastmasterRotation.RunOdds | Z29 (A1062): of the runs counted for a board at a team's rank step or below, how many the team would have won, the points their falls left on average over … | [Rotations.Limited.Beastmaster](Rotations.Limited.Beastmaster.md#beastmasterrotationrunodds) |
| CrucibleBoard.RunsRead | A1062: the runs read per board, each held while the store is the same dictionary and nothing was written since - the team window and the learned tables read … | [Engine.Helpers](Engine.Helpers.md#crucibleboardrunsread) |
| SageRotation | Holds what every Sage rotation shares: Eukrasia, Addersgall and Addersting from the job gauge, status checks, and the settings of all Sage actions in PvE and … | [Rotations.Healer.Sage.SageRotation](Rotations.Healer.Sage.SageRotation.md#sagerotation) |
| SAM\_DefaultPvP | Rotation "Default PVP", a SamuraiRotation. | [Rotations.Melee.Samurai](Rotations.Melee.Samurai.md#sam_defaultpvp) |
| SAM\_Reborn | Rotation "Reborn", a SamuraiRotation. | [Rotations.Melee.Samurai](Rotations.Melee.Samurai.md#sam_reborn) |
| SamuraiRotation | Base class of all Samurai rotations: Sen, Kenki and Kaeshi gauge, buff times, ready checks, and the settings of every PvE and PvP action of the job. | [Rotations.Melee.Samurai.SamuraiRotation](Rotations.Melee.Samurai.SamuraiRotation.md#samurairotation) |
| SCH\_DefaultPVP | Concept 25, "PvP: Jobs", A1509. | [Rotations.Healer.Scholar](Rotations.Healer.Scholar.md#sch_defaultpvp) |
| SCH\_Reborn | Rotation "Reborn", a ScholarRotation. | [Rotations.Healer.Scholar](Rotations.Healer.Scholar.md#sch_reborn) |
| ScholarRotation | Base of the Scholar rotations: exposes the job gauge (Aetherflow, Fairy Gauge, Seraph timer), own statuses and button replacements, and sets the use conditions … | [Rotations.Healer.Scholar.ScholarRotation](Rotations.Healer.Scholar.ScholarRotation.md#scholarrotation) |
| CrucibleBoard.ScoreBonus | K15 (A695): rows of XBMScoreBonus that RSR's rules read; the row is also the index into XBMContent's BonusPoints. | [Engine.Helpers](Engine.Helpers.md#crucibleboardscorebonus) |
| BeastmasterRotation.ScorePick | A team chosen for score, with the smallest size that carries the measured losses, how many stronger familiars were swapped in, how many leading places are … | [Rotations.Limited.Beastmaster](Rotations.Limited.Beastmaster.md#beastmasterrotationscorepick) |
| Searchable | Base of the settings rows: binds one property of Configs to its name, description, job filter, chat command, search text, reset button and right-click popup. | [UI.SearchableConfigs](UI.SearchableConfigs.md#searchable) |
| SearchableCollection | Holds the controls of all settings in Configs that carry a UI attribute, nested under their parents, and draws them by filter or finds them by text. | [UI](UI.md#searchablecollection) |
| SearchPair | Holds one setting of the main window: its UI attribute, with filter, section, order and parent, and the control that draws it. | [UI](UI.md#searchpair) |
| SummonerRotation.SearingPhase | Which burst phase the Summoner is standing in, if any. | [Rotations.Magical.Summoner](Rotations.Magical.Summoner.md#summonerrotationsearingphase) |
| RecommendationWindow.SectionScope | A card of the window; closing it closes the card and ends its spacing. | [UI.Windows](UI.Windows.md#recommendationwindowsectionscope) |
| DotOnParty.Seen | What is known of one enemy damage over time on a member: since when and until when it was seen, whether the game states no end for it, the area, and whether … | [Engine.Helpers](Engine.Helpers.md#dotonpartyseen) |
| ReportedDamage.Seen | When each unconfirmed entry was first seen, and the health then, less what other entries took since: its landing is a fall by its amount. | [Engine.Helpers](Engine.Helpers.md#reporteddamageseen) |
| StateControlWindow.Segment | One position of the Auto, Manual and Off switch: the state it sets, its label and the colours for its fill, text and status line. | [UI.Windows](UI.Windows.md#statecontrolwindowsegment) |
| DataCenter.SelfCentredHealWeighing | One weighing of an area heal centred on the caster. | [Engine.State](Engine.State.md#datacenterselfcentredhealweighing) |
| HitSeries.Series | A run of hits of one enemy action on the player that is still going on: start, counted hits, longest gap and total damage as an unmitigated share of his … | [Engine.Helpers](Engine.Helpers.md#hitseriesseries) |
| TankbusterTable.Series | The hits one cast lands on one tank in a row (A454): the id the reading is kept under, the name a further hit carries, the cast or the first hit's source it … | [Engine.Helpers](Engine.Helpers.md#tankbustertableseries) |
| Service | Central access to the game client: hooks the creation of visual effects to catch enemy markers, locks and unlocks movement, holds the configuration and gives … | [Engine](Engine.md#service) |
| SessionInfo | Information about the recording session | [Integrations.ActionTimeline](Integrations.ActionTimeline.md#sessioninfo) |
| AutoAttackUpdater.SetAutoAttackStateDelegate | Signature of the game function that switches auto-attacks on or off, for the hook. | [Updaters](Updaters.md#autoattackupdatersetautoattackstatedelegate) |
| OtherConfiguration.SetChanges | Holds the ids a player added to and removed from a built-in id list, as stored in its file. | [Configuration](Configuration.md#otherconfigurationsetchanges) |
| OtherConfiguration.SetList | Stores a built-in list of status or action ids as the ids the player added and removed. | [Configuration](Configuration.md#otherconfigurationsetlist) |
| Wrath\_IPCSubscriber.SetResult | Lists WrathCombo's answers to a request to change a setting; only Okay and OkayWorking mean success. | [Integrations.IPC](Integrations.IPC.md#wrath_ipcsubscribersetresult) |
| SettingOverride | How an IPC caller wants a boolean setting handled while the operating mode it requested is active. | [Engine.Data](Engine.Data.md#settingoverride) |
| SGE\_DefaultPVP | Rotation "Default PVP", a SageRotation. | [Rotations.Healer.Sage](Rotations.Healer.Sage.md#sge_defaultpvp) |
| SGE\_Reborn | Rotation "Reborn", a SageRotation. | [Rotations.Healer.Sage.SGE_Reborn](Rotations.Healer.Sage.SGE_Reborn.md#sge_reborn) |
| BeastmasterRotation.ShopLoad | What step 3 weighs the gear against, in shares of the player's maximum HP without gear: the damage of a mean and of the heaviest fight by how it meets his … | [Rotations.Limited.Beastmaster](Rotations.Limited.Beastmaster.md#beastmasterrotationshopload) |
| Sighting | What the landings of one learned enemy action showed about the property it was learned for, kept beside a learned list that only rises (concept 13, "Stufe 4" … | [Configuration](Configuration.md#sighting) |
| SightingRules | When a learned enemy action is refuted (concept 13, rule 6, "Pyretisch-Wirken", and "Stufe 7"): only after it landed without its property at least twice since … | [Configuration](Configuration.md#sightingrules) |
| RotationUpdater.SimpleGrouping\`2 | A key with its elements as an IGrouping; carries the action groups GroupActions returns. | [Updaters](Updaters.md#rotationupdatersimplegrouping2) |
| SleepInterruptWatch | What a Sleep or Repose aimed at an enemy's cast did, as the fight shows it: whether it landed, whether the cast stopped or went on, and how long a sleep takes … | [Engine.Helpers](Engine.Helpers.md#sleepinterruptwatch) |
| SleepLockKey | One sleep lock: its type and the enemy kind (base id) or action it is about. | [Configuration](Configuration.md#sleeplockkey) |
| SleepLockMark | One sleep lock's latest decisive observation, kept beside the learned file, which only rises or falls (concept 13, "Stufe 4", 4b). | [Configuration](Configuration.md#sleeplockmark) |
| SleepLockMarks | The marks of the three sleep locks, stored as SleepLocks.json. | [Configuration](Configuration.md#sleeplockmarks) |
| SleepLockRules | The sleep locks under the game version (concept 13, "Stufe 4", 4b): which hold, which are a hypothesis with one try, and what an observation confirms or … | [Configuration](Configuration.md#sleeplockrules) |
| SleepLockType | Which of the three sleep locks a key names. | [Configuration](Configuration.md#sleeplocktype) |
| SleepReading | What sleeps did to one enemy action in OtherConfiguration.SleepOutcomes, over every session (concept 08, "Ein gegnerisches Wirken stoppen"). | [Configuration](Configuration.md#sleepreading) |
| SMN\_DefaultPvP | Rotation "Default PVP", a SummonerRotation. | [Rotations.Magical.Summoner](Rotations.Magical.Summoner.md#smn_defaultpvp) |
| SMN\_Reborn | Defines the Reborn PvE rotation of the Summoner: its options, countdown, abilities and GCDs, with the rules for Searing Light, the big summons, Lux Solaris and … | [Rotations.Magical.Summoner.SMN_Reborn](Rotations.Magical.Summoner.SMN_Reborn.md#smn_reborn) |
| BST\_Reborn.SnarlWhy | One of Situation, Floor, Window, Arrival. | [Rotations.Limited.Beastmaster](Rotations.Limited.Beastmaster.md#bst_rebornsnarlwhy) |
| ChurinBRD.SongTiming | One of Standard, AdjustedStandard, Cycle369, Custom. | [Rotations.Ranged.Bard](Rotations.Ranged.Bard.md#churinbrdsongtiming) |
| BardRotation.SongTrack | One of None = 0, MagesBallad = 1, ArmysPaeon = 2, WanderersMinuet = 3. | [Rotations.Ranged.Bard](Rotations.Ranged.Bard.md#bardrotationsongtrack) |
| ConfigValues.SortedDictionaryConverter | JSON converter for writing only: writes any dictionary with its keys in ordinal order, so that equal settings give equal text. | [Configuration.Settings](Configuration.Settings.md#configvaluessorteddictionaryconverter) |
| HitBurst.Source | The hits of one enemy on one holder within the last GCD with their sum in HP, the largest such sum so far and the enemy's name id. | [Engine.Helpers](Engine.Helpers.md#hitburstsource) |
| SourceCodeAttribute | The attribute for the rotation's source code link. | [Engine.Attributes](Engine.Attributes.md#sourcecodeattribute) |
| CrucibleRoute.Space | The kinds of space on a Crucible board, numbered as in the game's sheets. | [Engine.Helpers](Engine.Helpers.md#crucibleroutespace) |
| SpecialActionType | Specific action type for the action. | [Engine.Actions](Engine.Actions.md#specialactiontype) |
| SpecialCommandType | Special State. | [Engine.Data](Engine.Data.md#specialcommandtype) |
| FullControlWindow.SpecialGroup | A titled row group of special-command buttons in the specials pane of the control window. | [UI.Windows](UI.Windows.md#fullcontrolwindowspecialgroup) |
| SpecialMode | Defines special combat modes that restrict or alter player actions and movement in response to specific mechanic effects. | [Engine.Data](Engine.Data.md#specialmode) |
| FullControlWindow.SpecialTile | One button of the specials pane: the special command it sends, its label, fallback icon and colour, and optional readers for the GCD and ability the rotation … | [UI.Windows](UI.Windows.md#fullcontrolwindowspecialtile) |
| SplatoonProjection | Concept 13, "Flächenanzeige: eine richtige Anzeige je Wirken" (A921): Splatoon's projection settings. | [Engine.Helpers](Engine.Helpers.md#splatoonprojection) |
| DataCenter.Spot | A place an area may reach: a member where he stands, or where he would land. | [Engine.State](Engine.State.md#datacenterspot) |
| StaleFigures | Concept 03, "Dritte Invariante" (A827): at the start of each pass, every figure RSR still holds from an earlier frame that is no longer the figure of its … | [Engine.Helpers](Engine.Helpers.md#stalefigures) |
| FirstStartTutorialWindow.StarterMacro | A ready-made chat macro offered on the Macros step: title, description, icon and its lines, separated by carriage return and line feed. | [UI.Windows](UI.Windows.md#firststarttutorialwindowstartermacro) |
| BeastmasterRotation.StartStep | One of None, Pressed, Commenced. | [Rotations.Limited.Beastmaster](Rotations.Limited.Beastmaster.md#beastmasterrotationstartstep) |
| BeastmasterTPPlan.State | The gauge, the recasts and the standing heart at one step. | [Rotations.Limited.Beastmaster](Rotations.Limited.Beastmaster.md#beastmastertpplanstate) |
| ParryWatch.State | What is known about one enemy with Directional Parry: since when it guards the player's side, when it was last seen, the full hits landed against that reading … | [Engine.Helpers](Engine.Helpers.md#parrywatchstate) |
| StateCommandType | The state of the plugin. | [Engine.Data](Engine.Data.md#statecommandtype) |
| StateCommandTypeExtensions | CN DTR strings. | [Engine.Data](Engine.Data.md#statecommandtypeextensions) |
| StateControlWindow | Compact window with a switch for Auto, Manual and Off; while Manual is on, a tab above it chooses between Cleave and Full AoE. Can be minimised to a small bar. | [UI.Windows](UI.Windows.md#statecontrolwindow) |
| BeastmasterRotation.StatedStats | The stats an item's text changes, as shares; what lowers the damage taken counts as positive (A830). | [Rotations.Limited.Beastmaster](Rotations.Limited.Beastmaster.md#beastmasterrotationstatedstats) |
| FullControlWindow.StateLink | Id and the two tooltips of one link button in the control window's header; index 0 couples Auto with AoE Full, index 1 couples Manual with AoE Cleave. | [UI.Windows](UI.Windows.md#fullcontrolwindowstatelink) |
| StateUpdater | Works out each cycle what RSR should do next beside damage - heal, defend, raise, cleanse, interrupt, provoke, sprint - and writes it as flags to … | [Updaters](Updaters.md#stateupdater) |
| SourceGenerators:StaticCodeGenerator | A source generator that generates static code for various enums and classes. | [SourceGenerators](SourceGenerators.md#sourcegeneratorsstaticcodegenerator) |
| SourceGenerators:StaticStartOrderAnalyzer | Refuses a start value of a static member that reads another start value of its class from another file, or from further down in the same file (RS010, concept … | [SourceGenerators](SourceGenerators.md#sourcegeneratorsstaticstartorderanalyzer) |
| StatusCategory | The category of the status. | [Engine.Data](Engine.Data.md#statuscategory) |
| StatusCountdown | When a status on the player runs out, where the game speeds its countdown up (concept 03, "Status, unter denen nicht gehandelt werden soll", "Beschleunigte … | [Engine.Helpers](Engine.Helpers.md#statuscountdown) |
| GameData:StatusGetter | Turns the Status sheet into the members of the StatusID enum, documented with link, buff or debuff arrow, jobs and description. | [GameData.Getters](GameData.Getters.md#gamedatastatusgetter) |
| StatusHelper | The helper for the status. | [Engine.Helpers.StatusHelper](Engine.Helpers.StatusHelper.md#statushelper) |
| CustomRotation.StatusInfo | Describes a raid buff or debuff that rotations track: its name, the job it comes from, its kind and its status ids. | [Rotations.Core](Rotations.Core.md#customrotationstatusinfo) |
| StatusLists | The built-in status ids for dispels (dangerous and priority), invincible enemies, and statuses under which acting is punished. | [Engine.Data.Resources](Engine.Data.Resources.md#statuslists) |
| CustomRotation.StatusTally | Counts how many hostiles in the surveyed radius carry one of the given statuses, from any source. | [Rotations.Core](Rotations.Core.md#customrotationstatustally) |
| StatusTexture | Wraps a status of the game's sheet for display as an icon with name, id and description. Nothing in the plugin creates one. | [Engine.Data](Engine.Data.md#statustexture) |
| CustomRotation.StatusType | One of Buff, Debuff. | [Rotations.Core](Rotations.Core.md#customrotationstatustype) |
| BeastmasterTPPlan.Step | What goes next; Wait while the best way spends nothing now. | [Rotations.Limited.Beastmaster](Rotations.Limited.Beastmaster.md#beastmastertpplanstep) |
| FirstStartTutorialWindow.Step | One page of the tour: title, icon, chapter, summary, the method that draws its content and optional links into the settings window. | [UI.Windows](UI.Windows.md#firststarttutorialwindowstep) |
| BeirutaNIN.StepDef | One mudra step of a ninjutsu: the state in which it is due and the mudra to press then. Held in NinjutsuExecutionDef.Steps. | [Rotations.Melee.Ninja](Rotations.Melee.Ninja.md#beirutaninstepdef) |
| DeepDungeonStones.StoneSheet | A737: the stone sheets a MagiciteSlot list names. | [Engine.Helpers](Engine.Helpers.md#deepdungeonstonesstonesheet) |
| NoCastingStatusHelper.StopKind | One of None, EveryAction, Moment. | [Engine.Helpers](Engine.Helpers.md#nocastingstatushelperstopkind) |
| NoCastingStatusHelper.StopTimes | Seconds until acting does harm under the statuses the player carries. | [Engine.Helpers](Engine.Helpers.md#nocastingstatushelperstoptimes) |
| SAM\_Reborn.STtoAOEStrategy | One of Hagakure, Setsugekka. | [Rotations.Melee.Samurai](Rotations.Melee.Samurai.md#sam_rebornsttoaoestrategy) |
| CustomRotation.StunTally | Counts the hostiles in the surveyed radius that are stunned or about to be, and notes whether any of them can still be stunned. | [Rotations.Core](Rotations.Core.md#customrotationstuntally) |
| StunWatch | What a stun on each enemy still does, as the fight has shown it: how often a stun landed on it, the last one that has not reached its status list yet, and … | [Engine.Helpers](Engine.Helpers.md#stunwatch) |
| SummonerRotation | Base of the Summoner rotations: exposes the job gauge, summon and attunement timers and own statuses, names Resurrection as the raise, keeps the Searing Light … | [Rotations.Magical.Summoner.SummonerRotation](Rotations.Magical.Summoner.SummonerRotation.md#summonerrotation) |
| ChurinSMN.SummonOrderType | One of TopazEmeraldRuby, TopazRubyEmerald, EmeraldTopazRuby, EmeraldRubyTopaz, RubyEmeraldTopaz, RubyTopazEmerald. | [Rotations.Magical.Summoner](Rotations.Magical.Summoner.md#churinsmnsummonordertype) |
| SMN\_Reborn.SummonOrderType | One of TopazEmeraldRuby, TopazRubyEmerald, EmeraldTopazRuby, RubyEmeraldTopaz. | [Rotations.Magical.Summoner](Rotations.Magical.Summoner.md#smn_rebornsummonordertype) |
| CrucibleBoard.Sums | Holds the sums of damage per potency of the player's and his familiars' hits, with their number, kept apart for hits on the enemy's weakness and on anything … | [Engine.Helpers](Engine.Helpers.md#crucibleboardsums) |
| BeirutaAST.SwiftcastMovementPriority | One of LastResort = 0, First = 2, HealOnly = 3. | [Rotations.Healer.Astrologian](Rotations.Healer.Astrologian.md#beirutaastswiftcastmovementpriority) |
| BeirutaPCT.SwiftcastMovementPriority | One of LastResort = 0, First = 2. | [Rotations.Magical.Pictomancer](Rotations.Magical.Pictomancer.md#beirutapctswiftcastmovementpriority) |
| BeirutaSGE.SwiftcastMovementPriority | One of LastResort = 0, First = 2. | [Rotations.Healer.Sage](Rotations.Healer.Sage.md#beirutasgeswiftcastmovementpriority) |
| BeirutaWHM.SwiftcastMovementPriority | One of LastResort = 0, First = 2, HealOnly = 3. | [Rotations.Healer.WhiteMage](Rotations.Healer.WhiteMage.md#beirutawhmswiftcastmovementpriority) |
| SMN\_Reborn.SwiftcastMovementPriority | One of LastResort = 0, First = 2. | [Rotations.Magical.Summoner](Rotations.Magical.Summoner.md#smn_rebornswiftcastmovementpriority) |
| SwitchText | The value of a switch in a chat command (concept 03, "Chatbefehle: was RSR nicht versteht, ändert nichts"). | [Configuration](Configuration.md#switchtext) |
| TabSkipAttribute | Marks a MainWindowTab value that stays out of the navigation. | [UI.MainWindow](UI.MainWindow.md#tabskipattribute) |
| OtherConfiguration.RevisedStore\`1.TakenOver | One of Nothing, Value, SetAside. | [Configuration](Configuration.md#otherconfigurationrevisedstore1takenover) |
| TankSwapWatch.TakeOver | An enemy to take from another tank with Provoke: source, the tank holding it, why, and whether that tank handed it over with Shirk. | [Engine.Helpers](Engine.Helpers.md#tankswapwatchtakeover) |
| TankbusterForecast | Measures what a tankbuster now being cast at the player, a tank in combat, is expected to do to him against his HP and barriers that stand at impact; detection … | [Engine.Helpers](Engine.Helpers.md#tankbusterforecast) |
| TankbusterHelp | Whether help from the player for another member's tankbuster is called for: the decision both the target selection ( ActionTargetInfo) and the check of an … | [Engine.Helpers](Engine.Helpers.md#tankbusterhelp) |
| TankbusterMarkerHit | What followed a tankbuster marker in OtherConfiguration.TankbusterMarkerHits: the action whose hit confirmed the marker and the time from the marker to that … | [Configuration](Configuration.md#tankbustermarkerhit) |
| TankbusterMarkerWatch | Learns which tankbuster markers are not tankbusters (concept 09, "Tankbuster-Marker: Erkennung und Negativliste"): a negative list built in play once a marker … | [Engine.Helpers](Engine.Helpers.md#tankbustermarkerwatch) |
| CustomRotation.TankbusterPlan | What the plan spends on the soonest measured tankbuster cast at the player. | [Rotations.Core](Rotations.Core.md#customrotationtankbusterplan) |
| TankbusterReading | One tankbuster's learned figures in OtherConfiguration.TankbusterPotential, each a share of the maximum HP of the one it hit, scaled back to what it would have … | [Configuration](Configuration.md#tankbusterreading) |
| TankbusterTable | Learns what each tankbuster does unmitigated - all hits of one cast on one tank and their span - and forecasts its share on a target now. | [Engine.Helpers](Engine.Helpers.md#tankbustertable) |
| BST\_Reborn.TankSwapMode | One of Thresholds, Dynamic. | [Rotations.Limited.Beastmaster](Rotations.Limited.Beastmaster.md#bst_reborntankswapmode) |
| TankSwapWatch | What the fight shows about a tank swap after a tankbuster on the player: whether a repeat of that buster would kill him, and which other tank in the party … | [Engine.Helpers](Engine.Helpers.md#tankswapwatch) |
| BMRTimeline\_IPCSubscriber.Target | One enemy of Hints.GetTargets, the fields RSR reads (concept 03, "BossModReborns Reihenfolge und Sperren"). | [Integrations.IPC](Integrations.IPC.md#bmrtimeline_ipcsubscribertarget) |
| TargetFilter | The filter for target. | [Engine.Helpers](Engine.Helpers.md#targetfilter) |
| TargetHelper | Target helper to get calculated targets within range with additional caching within a data refresh interval. | [Engine.Helpers](Engine.Helpers.md#targethelper) |
| NextActionWindow.TargetHint | Target of the next action as shown under its icon: the figure, its name, and whether it is the player himself or already the game's current target. | [UI.Windows](UI.Windows.md#nextactionwindowtargethint) |
| TargetHostileType | Hostile target. | [Engine.Data](Engine.Data.md#targethostiletype) |
| TargetingType | The type of targeting. | [Engine.Data](Engine.Data.md#targetingtype) |
| TargetResult | The target result | [Engine.Actions](Engine.Actions.md#targetresult) |
| TargetType | Names whom an action goes to: sort orders for enemies, roles and special searches for members. | [Engine.Actions](Engine.Actions.md#targettype) |
| TargetUpdater | Builds each cycle the lists everything else reads - party, alliance, hostiles and the enemies held back - and picks whom to raise, cleanse, interrupt and … | [Updaters](Updaters.md#targetupdater) |
| BeirutaSGE.TaurocholeUsage | One of Off, TanksOnly, Anyone. | [Rotations.Healer.Sage](Rotations.Healer.Sage.md#beirutasgetaurocholeusage) |
| BeastmasterRotation.TeamCandidate | K7: a familiar the team recommendation weighs - what it hits, whether it heals or protects, its rank on this board. | [Rotations.Limited.Beastmaster](Rotations.Limited.Beastmaster.md#beastmasterrotationteamcandidate) |
| BeastmasterRotation.TeamHealth | K7 (A807, A1758): what a team's losses on this board are weighed with - each candidate's HP there, the HP per point of vitality the team screen shows, and per … | [Rotations.Limited.Beastmaster](Rotations.Limited.Beastmaster.md#beastmasterrotationteamhealth) |
| BeastmasterRotation.TeamRole | Names the roles a familiar of the team holds: healing or protecting before the boss, and the kin a mechanic of the board asks for - interrupting, dispelling … | [Rotations.Limited.Beastmaster](Rotations.Limited.Beastmaster.md#beastmasterrotationteamrole) |
| BeastmasterRotation.TeamSizing | K7 (Z28, Z29, Z32; concept 21, "Angebotene Ziele"): how a team's size is chosen. | [Rotations.Limited.Beastmaster](Rotations.Limited.Beastmaster.md#beastmasterrotationteamsizing) |
| TempGauge | The Beastmaster job gauge at fixed byte offsets, superseded by the gauge from ClientStructs; reachable only through two obsolete properties. | [Rotations.Limited.Beastmaster](Rotations.Limited.Beastmaster.md#tempgauge) |
| TerritoryInfo | Represents detailed information about a specific territory, including its name, identifier, and various attributes such as PvP status and content finder … | [Engine.Data](Engine.Data.md#territoryinfo) |
| TerritoryLists | The built-in entries per territory: spots for friendly ground areas, and names never attacked or never provoked, both empty. | [Engine.Data.Resources](Engine.Data.Resources.md#territorylists) |
| GazeWatch.Texts | What the English game sheets say about gazes: the names of normal and inverted gaze casts, the statuses on the player that name an enemy to look at or away … | [Engine.Helpers](Engine.Helpers.md#gazewatchtexts) |
| BeirutaWHM.ThinAirUsageStrategy | One of UseAllCharges, ReserveLastChargeForRaise, ReserveLastCharge. | [Rotations.Healer.WhiteMage](Rotations.Healer.WhiteMage.md#beirutawhmthinairusagestrategy) |
| WHM\_Reborn.ThinAirUsageStrategy | One of UseAllCharges, ReserveLastChargeForRaise, ReserveLastCharge. | [Rotations.Healer.WhiteMage](Rotations.Healer.WhiteMage.md#whm_rebornthinairusagestrategy) |
| DotOnParty.Tick | One damage or heal over time tick: when it came and how many HP it changed. | [Engine.Helpers](Engine.Helpers.md#dotonpartytick) |
| FirstStartTutorialWindow.Tile | A small info box with icon, title, text and accent color, laid out in a grid by DrawTiles. | [UI.Windows](UI.Windows.md#firststarttutorialwindowtile) |
| TimelineExportSession | Represents an exported timeline session for JSON serialization | [Integrations.ActionTimeline](Integrations.ActionTimeline.md#timelineexportsession) |
| TimelineItem | Represents an item in the action timeline | [Integrations.ActionTimeline](Integrations.ActionTimeline.md#timelineitem) |
| TimelineItemState | State of timeline item | [Integrations.ActionTimeline](Integrations.ActionTimeline.md#timelineitemstate) |
| TimelineItemType | Type of timeline item | [Integrations.ActionTimeline](Integrations.ActionTimeline.md#timelineitemtype) |
| TimeToKillTracker | Samples the health of all hostile targets, estimates each one's fall rate over the last 30 seconds, and keeps per area the largest falls in HP points seen on … | [Engine.Helpers](Engine.Helpers.md#timetokilltracker) |
| CustomRotation.TinctureHold | Why the general rule held a tincture in a fight (concept 03, "Warum keine kam", A881). | [Rotations.Core](Rotations.Core.md#customrotationtincturehold) |
| TinctureUseType | Where to use tinctures. | [Engine.Data](Engine.Data.md#tinctureusetype) |
| Approach.Track | What is known of one enemy that may be running to the goal enemy: its distances over time in yalms, and whether it has a target, has looked at the player's … | [Engine.Helpers](Engine.Helpers.md#approachtrack) |
| TraitDurations | Durations a trait sets where the action's effect text leaves the number blank ("Duration: s") - Reprisal, Feint, Addle, Sheltron, Nascent Flash -, read in the … | [Engine.Helpers](Engine.Helpers.md#traitdurations) |
| GameData:TraitRotationGetter | Emits the traits of one job as static IBaseTrait properties for its generated rotation class: those of the job itself, of categories that include it and of its … | [GameData.Getters](GameData.Getters.md#gamedatatraitrotationgetter) |
| SourceGenerators:TypeHierarchyPart | Holds one level of a nesting of types - its keyword and its name with type parameters - from which the generators write the partial declarations around a … | [SourceGenerators](SourceGenerators.md#sourcegeneratorstypehierarchypart) |
| UIAttribute | The attribute for the UI configs. Initializes a new instance of the UIAttribute class. | [Engine.Attributes](Engine.Attributes.md#uiattribute) |
| UiString | Keys of the window texts: each member carries its English text in a Description attribute, which GetDescription returns translated by member name. | [Engine.Data](Engine.Data.md#uistring) |
| UnitSearchable | Base of the numeric settings rows that carry a unit and a step from their Range attribute; adds the unit to the description and formats values with it. | [UI.SearchableConfigs](UI.SearchableConfigs.md#unitsearchable) |
| UpdateCost | What one RSR update cycle costs, measured from the start of the framework handler to its end on the same frame, and written to DefenseTrace.log once a fight … | [Updaters](Updaters.md#updatecost) |
| ActionManagerEx.UpdateDelegate | Signature of the game's per-frame ActionManager update, for its hook. | [Engine.Helpers](Engine.Helpers.md#actionmanagerexupdatedelegate) |
| UpdateNotesWindow | Window with the changelog and credits of the running version, opened by itself after an update or by command, and closed with the Got it button. | [UI.Windows](UI.Windows.md#updatenoteswindow) |
| UsageHint | The usage tips the main window shows among its notices; each member carries its English text in a Description attribute. | [Engine.Data](Engine.Data.md#usagehint) |
| GroupBurstWatch.Use | One raid buff use of another member in this fight: caster, status, action, the combat second it was used, its recast in seconds and whether it lies on an enemy. | [Engine.Helpers](Engine.Helpers.md#groupburstwatchuse) |
| ActionQueueManager.UseActionDelegate | Signature of the game's ActionManager.UseAction for the hook; returns whether the game accepted the action. | [Updaters](Updaters.md#actionqueuemanageruseactiondelegate) |
| ActionManagerEx.UseActionLocationDelegate | Signature of the game function every executed action passes through, whether RSR, the game's queue or the player pressed it; returns whether the game accepted … | [Engine.Helpers](Engine.Helpers.md#actionmanagerexuseactionlocationdelegate) |
| GameData:Util | Text helpers of the GameData export: Pascal case identifiers, indentation, XML-safe descriptions, the source of an action property or a name array, and the … | [GameData](GameData.md#gamedatautil) |
| SourceGenerators:Util | Helpers of the source generators: names and nesting of types, copied attributes, file name prefixes, comparison and hashes of immutable arrays, indentation and … | [SourceGenerators](SourceGenerators.md#sourcegeneratorsutil) |
| VariantDefault | Rotation "Variant Default", a VariantRotation. | [Rotations.Duties](Rotations.Duties.md#variantdefault) |
| VariantRotation | Represents a rotation for variant duties in the game. | [Rotations.Duties](Rotations.Duties.md#variantrotation) |
| Vector2Int | Represents a 2D vector with integer components. | [Engine.Data](Engine.Data.md#vector2int) |
| VfxNewData | Represents new VFX data. | [Engine.Data](Engine.Data.md#vfxnewdata) |
| ViperRotation | Provides the Viper base for rotations: gauge values, combo states, statuses, replaced-action checks and the settings of its PvE and PvP actions. | [Rotations.Melee.Viper.ViperRotation](Rotations.Melee.Viper.ViperRotation.md#viperrotation) |
| CrucibleRoute.Visit | What a search over the board does after a space (A739, concept 24, "Eine Suche, austauschbare Bedingungen"). | [Engine.Helpers](Engine.Helpers.md#crucibleroutevisit) |
| VPR\_DefaultPvP | Rotation "Default PVP", a ViperRotation. | [Rotations.Melee.Viper](Rotations.Melee.Viper.md#vpr_defaultpvp) |
| VPR\_Reborn | Rotation "Reborn", a ViperRotation. | [Rotations.Melee.Viper](Rotations.Melee.Viper.md#vpr_reborn) |
| SourceGenerators:StaticStartOrderAnalyzer.Walk | What a start value reads when it runs: its own text and every method, property and constructor of this project it calls. | [SourceGenerators](SourceGenerators.md#sourcegeneratorsstaticstartorderanalyzerwalk) |
| ChurinBRD.WandererWeave | One of Early, Late. | [Rotations.Ranged.Bard](Rotations.Ranged.Bard.md#churinbrdwandererweave) |
| WAR\_DefaultPvP | Rotation "Default PVP", a WarriorRotation. | [Rotations.Tank.Warrior](Rotations.Tank.Warrior.md#war_defaultpvp) |
| WAR\_Reborn | Rotation "Reborn", a WarriorRotation. | [Rotations.Tank.Warrior](Rotations.Tank.Warrior.md#war_reborn) |
| WarmUp | Compiles methods ahead of their first call, on a background thread (A739, concept 24, "Der erste Pull"). | [Updaters](Updaters.md#warmup) |
| WarriorRotation | Base class of all Warrior rotations: Beast Gauge, Inner Release stacks, ready checks, Holmgang as invulnerability, and the settings of every PvE and PvP action … | [Rotations.Tank.Warrior.WarriorRotation](Rotations.Tank.Warrior.WarriorRotation.md#warriorrotation) |
| ReportedDamage.Watch | One character's list. | [Engine.Helpers](Engine.Helpers.md#reporteddamagewatch) |
| SleepInterruptWatch.Watch | A sleep that landed on an aimed enemy, followed to see whether it stops the cast: when it landed, how much of the cast was left, the expected end, and how … | [Engine.Helpers](Engine.Helpers.md#sleepinterruptwatchwatch) |
| TankbusterMarkerWatch.Watch | A tankbuster marker seen on a party member and followed until its hit comes or stays out: who, marker path, when, the enemies then, the end of running casts … | [Engine.Helpers](Engine.Helpers.md#tankbustermarkerwatchwatch) |
| BurstWatch.Watched | One watched cooldown with what the current fight gathered on it: seconds ready now and in counted stretches, how often CanUse refused it and why, and how often … | [Engine.Helpers](Engine.Helpers.md#burstwatchwatched) |
| Watcher | Watches the game's action effects and actor-control events and feeds everything that learns from them: hits on the player and party, area and tankbuster … | [Engine.Watcher](Engine.Watcher.md#watcher) |
| BeastmasterTPPlan.Way | One of Stacks, Pairs, Alone. | [Rotations.Limited.Beastmaster](Rotations.Limited.Beastmaster.md#beastmastertpplanway) |
| CrucibleRoute.WayAhead | What lies on a way: normal fights (an enemy, a random space that can be a battle), heavy ones (elite, boss), campsites, and the battles of the enemy spaces. | [Engine.Helpers](Engine.Helpers.md#crucibleroutewayahead) |
| DotOnParty.Weighed | How one member's damage ahead was weighed, for the trace of a decision. | [Engine.Helpers](Engine.Helpers.md#dotonpartyweighed) |
| WhiteMageRotation | Base of the White Mage rotations: exposes lilies, Blood Lily and Sacred Sight stacks, the lily timer and own statuses, names Raise as the resurrection, and … | [Rotations.Healer.WhiteMage.WhiteMageRotation](Rotations.Healer.WhiteMage.WhiteMageRotation.md#whitemagerotation) |
| WHM\_DefaultPVP | Rotation "Default PVP", a WhiteMageRotation. | [Rotations.Healer.WhiteMage](Rotations.Healer.WhiteMage.md#whm_defaultpvp) |
| WHM\_Reborn | Rotation "Reborn", a WhiteMageRotation. | [Rotations.Healer.WhiteMage](Rotations.Healer.WhiteMage.md#whm_reborn) |
| PositionalMove.Window | One occasion for a positional walk: the GCD, its target, the side it needs and the action's name. | [Engine.Helpers](Engine.Helpers.md#positionalmovewindow) |
| WindowCloseButton | Lets the close button in a window's title bar close it for good. | [UI](UI.md#windowclosebutton) |
| BlueMageRotation.WindowSpell | One damaging spell as the Moon Flute plan weighs it. | [Rotations.Limited.BlueMage](Rotations.Limited.BlueMage.md#bluemagerotationwindowspell) |
| Wrath\_IPCSubscriber | Holds the IPC connection to WrathCombo, through which RSR takes a lease and switches Wrath's auto rotation off so that both do not act at once. | [Integrations.IPC](Integrations.IPC.md#wrath_ipcsubscriber) |
| BeirutaSGE.ZoeUsage | One of AutoPneuma, SignalOnly. | [Rotations.Healer.Sage](Rotations.Healer.Sage.md#beirutasgezoeusage) |
