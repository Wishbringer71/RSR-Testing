# Engine.Actions

<!-- Written by function_docs.py; changes here are overwritten. -->

Eine Aktion des Spiels: Grunddaten, Abklingzeit, Zielwahl und die Prüfung, ob sie jetzt einsetzbar ist.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

## ActionBasicInfo

The action info for the Lumina.Excel.Sheets.Action. (1× bestätigt)

[ActionBasicInfo.Raise.cs](../../RotationSolver/Engine/Actions/ActionBasicInfo.Raise.cs) · [ActionBasicInfo.Universal.cs](../../RotationSolver/Engine/Actions/ActionBasicInfo.Universal.cs) · [ActionBasicInfo.cs](../../RotationSolver/Engine/Actions/ActionBasicInfo.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| ActionBasicInfo(IBaseAction, bool) | Initializes a new instance of the ActionBasicInfo struct. | 1× bestätigt |
| ActionManagerStatusValid() | Whether the action manager says the current ability is ready and valid. | 1× bestätigt |
| AdjustedID | Gets the adjusted ID of the action, considering any modifications. | 1× bestätigt |
| Aspect | Gets the aspect of the action. Returns ActionSetting.AspectOverride when set; otherwise falls back to the game data value. For multi-aspect actions use Aspects or HasAspect. | **verlässlich** |
| Aspects | Gets all aspects for this action, including any additional aspects set via ActionSetting.AdditionalAspects. | 1× bestätigt |
| AttackKinds | Returns the kinds of attack this action is: magic where the sheet or the setting says 5, the job's own for 0, breath and limit break, else physical - from range as well for a job in the ranged role and for a tank's or melee's thrown … | beschrieben |
| AttackType | Gets the attack type of the action: ActionSetting.AttackTypeOverride when set, otherwise the game data value, and 255 - no defined member, not Unknown - where the sheet names none. For multi-type actions use AttackTypes or HasAttackType. | beschrieben |
| AttackTypes | Gets all attack types for this action, including any additional types set via ActionSetting.AdditionalAttackTypes. | 1× bestätigt |
| BasicCheck(bool, bool, bool, bool, bool, TargetType) | Checks everything that needs no target or cooldown: level, enabled, slot, MP, quest, status, combo, job, casting, the rotation's own checks and the holds. A refusal leaves its part in BasicRefusal; the target override is not used. | beschrieben |
| BossModCastLimitRefuses(float) | The test of ExceedsBossModCastLimit, without its trace line. | 1× bestätigt |
| BreaksCombo | Gets a value indicating whether using this action will break an active combo chain. | 1× bestätigt |
| CanTargetAlliance | Gets a value indicating whether this action can target alliance members outside the player's party. | 1× bestätigt |
| CanTargetAlly | Gets a value indicating whether this action can target friendly (ally) entities. | 1× bestätigt |
| CanTargetHostile | Gets a value indicating whether this action can target hostile (enemy) entities. | 1× bestätigt |
| CanTargetOwnPet | Gets a value indicating whether this action can target the player's own pet. | 1× bestätigt |
| CanTargetParty | Gets a value indicating whether this action can target party members. | 1× bestätigt |
| CanTargetPartyPet | Gets a value indicating whether this action can target a party member's pet. | 1× bestätigt |
| CanTargetSelf | Gets a value indicating whether this action can target the player themselves. | 1× bestätigt |
| CastCouldStartNow | True when nothing would keep a cast of this action from beginning now, also when it needs no cast. | beschrieben |
| CastsBetweenGcds | Whether this is an ability whose cast time fits between two GCDs (in PvE the battlehorns, 1 s). | **verlässlich** |
| CastStartBlockedNow(bool) | Whether no spell with a cast time may start now, whatever the spell: no-casting is commanded, a knockback runs, the player moves without the movement lock, BossMod walks him to the end of a death counter, or its AI moves or cancels. | 1× bestätigt |
| CastTime | Gets the casting time of the action. | 1× bestätigt |
| CastType | Gets the cast type of the action. | 1× bestätigt |
| CheckForCombo() | Checks the combo: false when the last combo action excludes this one, is none of those it follows, or the combo runs out before the next GCD. True when it follows no other action or the combo check is off for it. | beschrieben |
| CleanseSavesNoLife() | A cleanse whose target - the one the dispel choice holds - bears no status that kills when it runs out. | 1× bestätigt |
| EffectRange | Gets the effect range of the action. | 1× bestätigt |
| EnoughLevel | Determines whether the player's level is sufficient to use the action. | 1× bestätigt |
| EnoughLevelAndQuest() | Determines whether the player meets both the level requirement and has unlocked this action via its associated quest. | 1× bestätigt |
| ExceedsBossModCastLimit(float, string) | Whether BossMod needs the player to move before a cast of this length could end ( Hints.MaxCastTime: "maximal time we can spend casting before we need to move"). | 1× bestätigt |
| GivesDamageBuff(ActionSetting) | Whether a status in setting raises the damage of the one who carries it, or the damage the target takes. | 1× bestätigt |
| GrantsHealOverTime() | Whether the action lays a heal over time on its target, on itself or on the party, by the statuses' own texts. | 1× bestätigt |
| HasAspect(Aspect) | Returns true if this action has the specified aspect, accounting for all values in Aspects. | 1× bestätigt |
| HasAttackType(AttackType) | Returns true if this action has the specified attack type, accounting for all values in AttackTypes. | 1× bestätigt |
| HasEnoughMP() | Determines whether the player has enough MP to use the action. | 1× bestätigt |
| HeldForDowntime() | True in combat while an own damage buff waits because a downtime BossMod predicts with its end falls into its window, or no enemy is in reach, and waiting brings more of it onto the target; attacks of its window wait too. | beschrieben |
| IconID | Gets the icon ID of the action. | 1× bestätigt |
| ID | Gets the unique identifier of the action. | 1× bestätigt |
| IsActionCheckValid() | = \_action.Setting.ActionCheck?.Invoke() ?? true | abgeleitet |
| IsActionEnabled() | = \_action.Config?.IsEnabled ?? false | abgeleitet |
| IsActionJobValid() | Checks whether the player's current job may use the action, by the game's job category for it. | beschrieben |
| IsComboValid(bool) | = skipComboCheck \|\| !IsGeneralGCD \|\| CheckForCombo() | abgeleitet |
| IsFollowUpShown() | Concept 03, "Folgeaktion auf demselben Knopf": an action that gives a status is chosen for that status. | 1× bestätigt |
| IsInstinctualAxe(uint) | = (ActionID)id is ActionID.AvalancheAxePvE or ActionID.SpinningAxePvE or ActionID.MistralAxePvE or ActionID.GaleAxePvE | abgeleitet |
| IsOnSlot | True while the action is available in the current set: a Blue Mage spell (or the parent spell of a morph) in an active slot, a duty action among the duty actions, a quest battle action in a quest battle. | beschrieben |
| IsOwnDamageBuff() | A status the action gives that raises your damage, critical or direct hit rate, or the damage the target takes - by its English text, as the group's raid buffs are known (K3). | 1× bestätigt |
| IsOwnDamageWindow(out float, out float) | A buff that opens a window: it ends before its action is back. One that is kept up all the time (Storm's Eye, Darkside, Standard Finish) and a finish of a dance that already runs have none, nor has a song, whose worth is the Repertoire. | 1× bestätigt |
| IsPvP | Gets a value indicating whether this action is a PvP action. | 1× bestätigt |
| IsQuestUnlocked() | Determines whether the action has been unlocked by completing any associated quests or unlock links. | 1× bestätigt |
| IsRotationCheckValid() | = IBaseAction.ForceEnable \|\| (\_action.Setting.RotationCheck?.Invoke() ?? true) | abgeleitet |
| IsStatusNeeded(bool) | True when a status the action needs on the player is missing or runs out before the action goes off. False when it needs none, the check is skipped or the action is asked about as under Swiftcast. | beschrieben |
| IsStatusProvided(bool) | True when the player already has a status the action grants for longer than the refresh setting (in GCDs), one is about to arrive, or the buff would replace the same one on a member. Off when skipped or status checks are off for the action. | beschrieben |
| IsStatusProvidedDuringGCD() | True when a friendly action that grants the player a status was itself the last GCD less than 3 s ago, so it is not repeated before the status shows. | beschrieben |
| KindsOf(uint) | Maps an attack type of the game's sheet to attack kinds: magic for magic, the player's job's own kinds for unknown, darkness and limit breaks, the job's physical kinds for the rest. | beschrieben |
| LeavesMpForRaise() | Whether this action leaves the MP a raise needs (concept 11, "Das Mana für die Wiederbelebung", A469): for a job that raises, in combat and with someone to raise, a hostile action that costs MP goes only while the raise's cost - or "Don't … | 1× bestätigt |
| Level | Gets the level required to use the action. | 1× bestätigt |
| MPNeed | Gets the MP required to use the action. | 1× bestätigt |
| NeededStatusMargin | How long a status the action needs has to last from now: until the action goes off and its cast ends. | 1× bestätigt |
| NeedsCasting(bool) | True when the action has a cast time that must not start now: movement, a knockback, BossMod's limits, a danger or an acceleration penalty stand against it. False for instant actions, under Swiftcast-type statuses and without a player. | beschrieben |
| NeedsInstantCast | Whether the action needs one of the statuses that take its cast time away (Verraise): with it there is no cast to outlast, and Swiftcast's 10 s would never cover the 10 s cast (concept 11, A1630). | 1× bestätigt |
| NeedToFaceTarget | Gets a value indicating whether the player must be facing the target to use this action. | 1× bestätigt |
| NoCastFitsNow() | True when even the rotation's shortest cast cannot start: it exceeds BossMod's cast limit, would run when a status that damages every action lands, the player walks under the movement lock into danger, an avoidable hit lands before its … | beschrieben |
| OutOfCombatHealHeld() | Concept 07, "Heilung außerhalb des Kampfes" (A915, A1010): out of combat the natural regeneration gives 10 % of max HP per tick, so whatever heals or protects waits for the fight - where enemies can attack, in a duty or the open world, but … | 1× bestätigt |
| PreparesPull() | Concept 03, "Den Kampf eröffnen", pull without a countdown (A924): whether this action may go before the first GCD of a pull without a countdown - it states no damage and does not move the player; an attack or a gap closer is the pull … | 1× bestätigt |
| PullUpkeepDue() | Lets this action pass the out-of-combat hold for the running frame. | 1× bestätigt |
| RaiseAction | Determines if the action has the "Raise" behavior, which allows it to target dead allies for resurrection. | 1× bestätigt |
| RaiseReserve(IBaseAction?) | The MP a raise needs to be cast: its cost, or "Don't raise below this MP" where that is higher. | 1× bestätigt |
| Range | Gets the range of the action. | 1× bestätigt |
| RefuseBasic(string) | Records which part of the basic check refused, for the reason CanUse reports, and always returns false. | beschrieben |
| RefusedByGame | True while the game's status for the action, asked without recast and running cast, is one of the refusals in ConfigurationHelper.BadStatusAction (place, class, not learned, unmet requirement, no charges), or there is no action manager. | beschrieben |
| ReplacesBuffOnMember() | Concept 03, "Ein Gruppen-Schadensbuff wartet, bis der laufende ganz abgelaufen ist": whether a living member this action reaches carries the same damage buff from another, or is about to. | 1× bestätigt |
| RequiresLineOfSight | Gets a value indicating whether this action requires an unobstructed line of sight to its target. | 1× bestätigt |
| ShortestCastNow() | The shortest cast time among the rotation's enabled GCDs at the player's level, as the game adjusts it now (a proc that makes a spell instant takes it out); float.MaxValue when the rotation has none. Once per game frame. | 1× bestätigt |
| TargetAreaAction | Gets a value indicating whether this action targets a ground area rather than a specific entity. | 1× bestätigt |
| TraceHold(string, float) | One line per hold: the next one for this action only after the time the hold lasts at most. | 1× bestätigt |
| UnlockLink | Gets the row ID of the unlock link associated with this action, used to check quest or unlock requirements. | 1× bestätigt |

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
| TargetType | Gets the strategy to choose the target: IBaseAction.TargetOverride while a path sets one, else the action's own type; a BeAttacked override counts only for friendly actions. The setter writes only the own type. | beschrieben |

## ActionTargetInfo

The target info (**verlässlich**)

[ActionTargetInfo.AreaDamage.cs](../../RotationSolver/Engine/Actions/ActionTargetInfo.AreaDamage.cs) · [ActionTargetInfo.Cone.cs](../../RotationSolver/Engine/Actions/ActionTargetInfo.Cone.cs) · [ActionTargetInfo.Deployment.cs](../../RotationSolver/Engine/Actions/ActionTargetInfo.Deployment.cs) · [ActionTargetInfo.Filtering.cs](../../RotationSolver/Engine/Actions/ActionTargetInfo.Filtering.cs) · [ActionTargetInfo.HostileGround.cs](../../RotationSolver/Engine/Actions/ActionTargetInfo.HostileGround.cs) · [ActionTargetInfo.Invulnerability.cs](../../RotationSolver/Engine/Actions/ActionTargetInfo.Invulnerability.cs) · [ActionTargetInfo.LeapTarget.cs](../../RotationSolver/Engine/Actions/ActionTargetInfo.LeapTarget.cs) · [ActionTargetInfo.Parry.cs](../../RotationSolver/Engine/Actions/ActionTargetInfo.Parry.cs) · [ActionTargetInfo.PvP.cs](../../RotationSolver/Engine/Actions/ActionTargetInfo.PvP.cs) · [ActionTargetInfo.Recall.cs](../../RotationSolver/Engine/Actions/ActionTargetInfo.Recall.cs) · [ActionTargetInfo.Result.Navmesh.cs](../../RotationSolver/Engine/Actions/ActionTargetInfo.Result.Navmesh.cs) · [ActionTargetInfo.Result.cs](../../RotationSolver/Engine/Actions/ActionTargetInfo.Result.cs) · [ActionTargetInfo.Scoring.cs](../../RotationSolver/Engine/Actions/ActionTargetInfo.Scoring.cs) · [ActionTargetInfo.Universal.cs](../../RotationSolver/Engine/Actions/ActionTargetInfo.Universal.cs) · [ActionTargetInfo.cs](../../RotationSolver/Engine/Actions/ActionTargetInfo.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AddInvincibleTargets(List\<IBattleChara\>, bool, bool, Func\<IBattleChara, bool\>?) | The invulnerable enemies in reach this action opens to the party's attacks. | 1× bestätigt |
| AddOtherSide(List\<IBattleChara\>, bool, bool, TargetType, TargetType, Func\<IBattleChara, bool\>?) | A leap to friend or foe (Icarus, Thunderclap, Slither) carries one side in its setting, and only that side is listed as its candidates: this adds the other. | 1× bestätigt |
| AddSpikedAffects(List\<IBattleChara\>, float, bool, bool) | A1335: an area without damage (Reprisal) reaches the enemies spikes keep out of the hostile list as well. | 1× bestätigt |
| AddSpikedTargets(List\<IBattleChara\>, bool, bool, Func\<IBattleChara, bool\>?) | The enemies spikes keep out of the hostile list that this action may take (concept 03, "Gegner mit Stacheln", A571, A1335): one that removes the spikes, or that deals no damage, as any other enemy; an attack of a kind they do not turn back … | 1× bestätigt |
| AreaChanged() | Another area: a refusal there is new again. | 1× bestätigt |
| AreaMoveAtCandidate(float, TargetType) | Returns the spot of a move to a place on the ground: at the farthest figure in the cone, any but the player and enemies not fighting yet that he did not select, whose place passes the landing check where that check is on. | beschrieben |
| AsksForMove(TargetType, TargetType) | = (targetOverride == default ? type : targetOverride) == TargetType.Move | abgeleitet |
| BarredByAoEOff | True while "AoE usage" is Off and this is an attack that does not also heal the party (Assize, Macrocosmos, Pneuma do; they go where they hit no enemy not fighting yet). | beschrieben |
| CanUseTo(IBattleChara) | Asks the game whether the action can be used on a figure, a few listed actions excepted. An enemy must also be on the hostile lists and not turn this attack back; an ally must be in sight. | beschrieben |
| CheckMovementSafety(Vector3, IBattleChara?) | Checks whether a movement action may land where it would. A refusal is recorded with its reason for the diagnostics and the trace; false without a player. | beschrieben |
| CheckResistance(IBattleChara, float) | False when the target would ignore the attack: Blue Mage immunities and level rules, Guard in PvP, magic or physical resistance by the action's attack kinds, or a field against ranged attacks (from 20 yalms). | beschrieben |
| CheckStatus(IBattleChara, bool, bool) | Checks the target's statuses: one the action needs must last until it goes off, and one it applies must be missing or due for renewal, with room below the status cap. Also false when the action would bring the target nothing. | beschrieben |
| CheckTimeToKill(IBattleChara, float) | Checks whether an enemy is expected to live at least the given seconds. True for friendly actions, without a threshold or an estimate, and when no fight follows this enemy. | beschrieben |
| CompareHitboxThenHp(IBattleChara, IBattleChara, bool, bool) | Compares two figures by hitbox radius, smaller or larger first, and between equal ones by current HP, lower or higher first. | beschrieben |
| ConeHalfAngle(uint) | Half the width of the cone \<actionId\> hits. | 1× bestätigt |
| CostsNothing | = action.Info.IsGeneralGCD && action.Action.PrimaryCostType is 0 or MpCost | abgeleitet |
| DeploymentPays(IBattleChara) | Whether Deployment Tactics on center gives the living members in its radius more new barrier than they already carry, and the barrier lasts until an announced party hit lands (concept 01, "Deployment Tactics nur mit jemandem, der den … | 1× bestätigt |
| DotSpreadOrder(bool, TargetType, TargetingType?) | The order in which this action spreads its damage over time, or null when it is not spreading one. | 1× bestätigt |
| EffectRange | The effect range of this action. | 1× bestätigt |
| EnergyFieldDeflects(IBattleChara) | Whether this enemy's energy field turns the action's damage away (concept 03, "Gegner hinter einem Energiefeld", A1681): it does until the player stands in melee range and carries Energy Field Down, for spells as well. | 1× bestätigt |
| FilterAffectsByFacing(List\<IBattleChara\>) | Keeps the figures a cone, line or ring around the player would hit with his present facing; other shapes return the list unchanged. The outer reach is not checked, only the shape. | beschrieben |
| FindBeneficialPosition(float, IPlayerCharacter) | Returns the nearest stored spot for friendly areas in this territory, or in trials and full-party raids the usual arena centre, shifted at random by up to 2 yalms. Null when there is none or its area is out of reach. | beschrieben |
| FindCardTarget(List\<Job\>, StatusID, bool, IEnumerable\<IBattleChara\>?) | Picks whom an Astrologian's damage card goes to: by job priority, then higher HP, else at random by role, leaving out weakened members and those with the card. Alone or with a chocobo, the player; null for other jobs or without a candidate. | beschrieben |
| FindCommandObjectTarget(ulong, IEnumerable\<IBattleChara\>, bool, bool, Func\<IBattleChara, bool\>?) | Returns the result for one given object as target, or as the spot of a ground area; null when it is gone, out of range, refused by the action's own checks, or the move there is unsafe. Area counts are not asked. | beschrieben |
| FindMimicryTarget() | Returns the nearest visible player within 25 yalms whose role matches the Blue Mage's chosen Aetheric Mimicry role, or null. | beschrieben |
| FindsBenefit(IBattleChara, bool) | True while an action that removes a benefit finds one on this enemy that still stands when the action lands; for one without damage the benefit and the enemy have to outlast one GCD more. | beschrieben |
| FindTarget(bool, bool, bool, TargetType, Func\<IBattleChara, bool\>?) | Picks the target or spot for the action and whom it will hit, by its target type, command targets, area counts and the safety check of moves. | beschrieben |
| FindTargetArea(IEnumerable\<IBattleChara\>, IEnumerable\<IBattleChara\>, float, IPlayerCharacter, TargetType, bool) | Finds the spot for a ground-placed action: a move, an attack, or a friendly area where the settings allow one. While the player moves, a friendly one only where the fight stays put. Null when there is no spot. | beschrieben |
| FindTargetAreaFriend(float, IEnumerable\<IBattleChara\>, IPlayerCharacter, TargetType) | Picks the spot for a friendly ground area: on the player, at the tank, the usual place, or the one covering the most members, by the settings. | beschrieben |
| FindTargetAreaHostile(IEnumerable\<IBattleChara\>, IEnumerable\<IBattleChara\>, int, TargetType) | Finds the hostile target area based on the specified criteria. A TargetResult containing the target and affected characters, or null if no target is found. | 1× bestätigt |
| FindTargetAreaMove(float, TargetType) | Returns where a ground-placed move lands: at a candidate, or, when there is none or the setting asks for the farthest spot, at full range along the camera's or the character's facing. Null when unsafe. | beschrieben |
| FindTargetAreaTank(float, IEnumerable\<IBattleChara\>, IPlayerCharacter) | Returns a spot whose area covers another living tank, one in tank stance first, moved into range where needed; null when no such tank can be reached. The player himself does not count. | beschrieben |
| FindTargetByType(IEnumerable\<IBattleChara\>, TargetType, float, SpecialActionType, TargetType, bool) | Finds the target based on the specified type and criteria. | 1× bestätigt |
| FindTargetByType(IEnumerable\<IBattleChara\>, TargetType, float, SpecialActionType, TargetType, bool, bool) | FindTargetByType(IEnumerable{IBattleChara}, TargetType, float, SpecialActionType, TargetType, bool) for a heal of the given kind: instantHeal is true for an off-GCD action, whose heal-ahead reading looks no further than the animation lock … | 1× bestätigt |
| FindTargetByType(IEnumerable\<IBattleChara\>, TargetType, float, SpecialActionType, TargetType, bool, bool, TargetingType?, Comparison\<IBattleChara\>?) | Chooses the target among the candidates by the action's movement type and target type, override and command included; null if nobody fits. | beschrieben |
| FinishHitsSpared() | Concept 03, "Flächen, die Gegner treffen, und Gegner, die noch nicht kämpfen" (A1428): whether a Dancer's finish - an attack on every enemy around him that counts as friendly, because it ends the dance and gives its buff without one - … | 1× bestätigt |
| FirstByJobPriority(List\<Job\>, Func\<IBattleChara, bool\>) | Returns the first living, targetable party member, in the order of the job list, that meets the condition; null when none does. The player counts unless the condition excludes him. | beschrieben |
| FlatDistance(Vector3, Vector3) | Returns the distance between two points in yalms, ignoring height. | beschrieben |
| ForMoveCommand(IEnumerable\<IBattleChara\>, TargetType, TargetType, out IBattleChara?) | The candidates of a leap on a move-forward command: an enemy not fighting yet that the player did not select is left out, or the leap would pull it. | 1× bestätigt |
| GetAffectsTarget(IBattleChara, IEnumerable\<IBattleChara\>) | Returns the figures the action would hit when used on the given target, by its shape. | beschrieben |
| GetAffectsVector(Vector3?, IEnumerable\<IBattleChara\>) | Returns the figures whose hitbox lies within the action's effect range around a point; none for a null point. | beschrieben |
| GetCanAffects(bool, bool, TargetType, TargetType) | Retrieves a list of battle characters that can be affected based on the specified criteria. A List{IBattleChara} containing the valid targets. | 1× bestätigt |
| GetCanTarget(IBattleChara, IBattleChara) | Checks whether the action used on one target also reaches another figure, by the shape it works in - the sheet's circle, cone, line or ring, or the cone its text states for a channel aimed by the facing - and by hitbox sizes. | beschrieben |
| GetCanTargetCount(IBattleChara, IEnumerable\<IBattleChara\>) | Counts the figures the action would hit when used on a target, the target itself included if it is among them. -1 when the area would pull an enemy that is not fighting yet, 0 for null input. | beschrieben |
| GetCanTargets(bool, bool, TargetType, TargetType, Func\<IBattleChara, bool\>?) | Retrieves a collection of valid battle characters that can be targeted based on the specified criteria. A List{IBattleChara} containing the valid targets. | 1× bestätigt |
| GetMostCanTargetObjects(IEnumerable\<IBattleChara\>, IEnumerable\<IBattleChara\>, int) | Returns the targets whose area hits the most figures, all of them when tied, and none below the required count. Drops centres that would hit forbidden or idle enemies; the AoE settings can leave none. For a single target action all pass. | beschrieben |
| GetTargetingComparison(TargetType) | Returns the comparison for a sort order. Big and every type without an order of its own sort by large hitbox; the HP order between equal hitboxes follows the settings, and lowest HP in PvP takes who falls first. | beschrieben |
| GrantsSingleHot() | Whether this action grants its target a heal over time ( StatusHelper.IsAnyHealOverTime). | 1× bestätigt |
| GroundAreaCoveringMost(float, IEnumerable\<IBattleChara\>, IPlayerCharacter) | The spot within range of the player, at one of canAffects, whose area covers the most of them; among equals the one they stand closest around. Null when nobody can be covered. | 1× bestätigt |
| HealRatio | The line the heal-need filter (AutoHealCheck) reads: the action's own heal ratio, unless the running heal path sets its own (the downtime heal, IBaseAction.HealRatioOverride). | 1× bestätigt |
| HitsFrom(Vector3, IBattleChara) | Without the height: the floor under a hovering enemy lies below it, up to the depth the placement looks (A1408). | 1× bestätigt |
| HitsUntouchable(IBattleChara) | Returns whether this area attack, centred on centre, would catch another enemy no attack may hit, or one that turns this kind of attack back; for a cone around the player by his facing. | beschrieben |
| HostileInFacingCone(uint, float) | Whether a hostile stands within range of the player and in the cone of actionId before him, as the targeting of a cone cast from the player counts it - for a running channel that still reaches someone (A380). | 1× bestätigt |
| HpPercent(IBattleChara) | = c.MaxHp == 0 ? 0 : (float)c.CurrentHp / c.MaxHp | abgeleitet |
| InCone(uint, Vector3, Vector3, float) | Whether the cone of \<actionId\> along \<axis\> (unit length) touches a hitbox of \<radius\> at \<toEnemy\>: the apex moves back until the edge of the cone lies one radius further out. | 1× bestätigt |
| InstantHeal | An off-GCD heal lands as soon as the animation lock lets it go out, so its heal-ahead reading looks no further than that; a GCD heal looks ahead by the rest of the GCD and its cast (A213). | 1× bestätigt |
| IsCheckedPress | Whether this action is a press RSR has taken over and still holds, and "Check intercepted movement actions with BossModReborn" asks for its landing point whatever the setting for RSR's own moves says (concept 03, "Was mit einem … | beschrieben |
| IsForwardMovingSpecialType(SpecialActionType) | True while the movement type leaves the player at an enemy or ahead of where he stood: a dash to an enemy, one to friend or foe, a movement attack, a dash forward. | beschrieben |
| IsInCandidates(IEnumerable\<IBattleChara\>?, IBattleChara?) | Checks by object id whether a figure is among the candidates; false when either is null. | beschrieben |
| IsInPvPPlayerRange(IBattleChara) | Checks the shorter range that applies in PvP between players: the player's own hitbox counts against the range. True outside PvP, for areas, and for targets that are no other player. | beschrieben |
| IsMovingSpecialType(SpecialActionType) | Returns true for any SpecialActionType that physically moves the character, regardless of whether the movement is a pure repositioning action or an attack with built-in movement. | 1× bestätigt |
| IsNeededRole(IBattleChara) | True when the figure is another player on a full (not limited) job whose role is the one chosen for the Blue Mage's Aetheric Mimicry. False on any other job or without a chosen role. | beschrieben |
| IsOnScreen(IBattleChara) | Checks a figure against the camera view and the cone before the player's facing, each only when its setting is on; the cone's setting is the full angle in degrees. | beschrieben |
| IsSingleTarget | Is this action single target. | 1× bestätigt |
| IsSortType(TargetType) | True for target types that only name a sort order or a PvP role. Big, the default value, is not among them. | beschrieben |
| IsSpecialAbility(uint) | = \_specialActions.Contains((ActionID)iD) | abgeleitet |
| IsTargetArea | Is this action target area. | 1× bestätigt |
| IsTargetFriendly | Is this action friendly. | 1× bestätigt |
| KeepBraveryTarget(List\<IBattleChara\>) | Bravery adds a quarter to what its bearer deals and takes a quarter off what each attacker deals to him: it goes on whom the most enemies have as their target, equal ones by who falls first, and on the player while nobody is attacked. | 1× bestätigt |
| KeepVulnerabilityTarget(List\<IBattleChara\>) | Chain Stratagem and Phantom Dart raise what everyone deals to their target: only the one where the most of it lands stays, by the members that attack it, equal ones by who falls first; none where nothing is added, so the action waits … | 1× bestätigt |
| LeaveParrying(List\<IBattleChara\>) | Takes the enemies whose Directional Parry nullifies this attack out of its candidates while another enemy stands in reach of it or of the job's ranged attack, for a Beastmaster too. | beschrieben |
| LineReachesBehind | Whether the effect text lets this line reach "before and behind you" (Eventide, concept 25, A1497). | beschrieben |
| LivesUntilItLands(IBattleChara) | Concept 03, "F · Über den Augenblick hinaus", K5 (A917): whether an enemy in an area attack's reach still lives when the hit lands - its estimated time to kill against the cast time plus, for a GCD, the rest of the running GCD. | 1× bestätigt |
| MinBy(IEnumerable\<IBattleChara\>, Comparison\<IBattleChara\>, Func\<IBattleChara, bool\>?) | Returns the candidate that comes first in the given order, the earliest among equals, optionally only of those the filter accepts; null when none is left. | beschrieben |
| MostAttacked(IEnumerable\<IBattleChara\>) | Whom a protection goes to in PvP: the member the most enemies have as their target, equal ones by who falls first; no one under Guard or whom no hit kills. | 1× bestätigt |
| MovementSafety(Vector3, IBattleChara?) | The movement safety check as the combat path makes it, without recording a refusal: whether the move is safe, why not, and whether a landing point was measured at all. | 1× bestätigt |
| NeedsTargetStatus(IBattleChara) | True when the status the action puts on the target is due: by the planned ticks for damage or healing over time, otherwise when it ends within the refresh setting (in GCDs) and none is about to arrive. | beschrieben |
| NextSafeMoveTarget(List\<IBattleChara\>, IBattleChara, TargetType, TargetType) | The target of a move-forward command after the check of its landing point refused refused, the farthest: the next one in the cone whose landing point passes (concept 03, "Bewegung zu einem Ort am Boden", A1447). | 1× bestätigt |
| OpensInvincible(IBattleChara) | Whether this action takes off everything that makes this enemy, left out of the hostile list for it, invulnerable. | 1× bestätigt |
| OtherEnemyInReach() | True when an enemy that does not parry stands within the largest of the action's range, its effect range and the job's ranged attack. Always false in manual mode, where the target is the player's choice. | beschrieben |
| PickByTargeting(IEnumerable\<IBattleChara\>, TargetType) | Picks one candidate by a sort order (hitbox, HP, distance); null when there are none. The PvP role types take the nearest of that role, else the nearest of all; any type that is no sort order counts as Big. | beschrieben |
| PlaceGroundAreaFriend(float, IEnumerable\<IBattleChara\>, IPlayerCharacter, TargetType) | The usual placement after the player's own choices: a stored point or the arena centre, the boss, a point by the attacked member, the player himself. | 1× bestätigt |
| PlaceOnSelf(IEnumerable\<IBattleChara\>, IPlayerCharacter) | Returns the player's own ground position as the spot for an area, with the figures it reaches; never null, even when no ground is found. | beschrieben |
| PreferMortalTargets(List\<IBattleChara\>) | Narrows the PvP targets in place: leaves out enemies no hit kills before this action lands while another one stands within reach. | beschrieben |
| PullsAround(IBattleChara, bool) | True when the attack's area around the centre (or around the player, by his facing) would hit another enemy that is not fighting yet, while the settings spare such enemies. Always false for friendly actions; writes the wait to the trace. | beschrieben |
| PullsAt(Vector3) | True while this friendly area - one that heals or protects and whose text states a potency and names enemies, as Earthly Star - placed at spot would reach an enemy that is not fighting yet and that the pull guard spares; writes that wait … | beschrieben |
| RandomMagicalTarget(IEnumerable\<IBattleChara\>) | Returns a random targetable figure from a fixed list of casters and healers, else from a second list of other jobs, else any; null when there is none. | beschrieben |
| RandomMeleeTarget(IEnumerable\<IBattleChara\>) | Returns a random targetable figure of the first role present: melee, caster, physical ranged, tank, healer, then any; null when there is none. | beschrieben |
| RandomObject(IEnumerable\<IBattleChara\>) | Returns a random one of the figures that can be targeted now, or null. | **verlässlich** |
| RandomPhysicalTarget(IEnumerable\<IBattleChara\>) | Returns a random targetable figure from a fixed list of mostly physical jobs (tanks included), else from a second list, else any; null when there is none. | beschrieben |
| RandomPickByJobs(IEnumerable\<IBattleChara\>, Job\[\]) | Returns a random targetable figure among those on one of the given jobs, whatever the order of the jobs; null when there is none. | beschrieben |
| RandomPickByJobs(IEnumerable\<IBattleChara\>, JobRole\[\]) | Returns a random targetable figure of the first of the given roles that is present, in the order given; null when none is. | beschrieben |
| RandomRangeTarget(IEnumerable\<IBattleChara\>) | Returns a random targetable figure of the first role present: caster, physical ranged, melee, tank, healer, then any; null when there is none. | beschrieben |
| Range | The range of this action. | 1× bestätigt |
| RecallsLoosePack(IBattleChara) | Concept 03, "Gegner, die keine Fläche treffen darf" (A1423): whether this is a tank's area around himself that would hit an enemy now attacking a member who is no tank. | 1× bestätigt |
| Refused(string, bool) | Records why the movement safety check withheld this action, for the diagnostics window, and answers false. | 1× bestätigt |
| Resists(IBattleChara, StatusID\[\]) | A1335: whether the enemy carries one of these resistances. The lists hold spikes and reflections beside immunities (Ice Spikes, Repelling Spray, Magitek Field); those answer to the spikes setting, so with it off they bar no attack. | **verlässlich** |
| SelfAimedShape | A channel aimed by the player's facing - Flamethrower, Apokalypsis - is typed in the sheet as aimed at the caster (cast type 1, range 0, an effect range); its effect text names the shape before him. Read only for that form (A380). | 1× bestätigt |
| SelfStillCarriesGrant(TargetType, bool) | Whether the action goes to the player - its own target type, or the caller's targetOverride - and the status it gives its target still stands there. | 1× bestätigt |
| ShouldCheckMoveSafety() | Determines whether the movement safety check should be performed for the current action: one that moves the player and is not exempt, with the check for RSR's own moves on, or pressed by the player with the check for intercepted moves on. | beschrieben |
| StandsAtTarget(IBattleChara) | Whether the player stands at target: 0 yalms hitbox to hitbox, the distance the game shows. A gap closer onto such a target does not move the player. | 1× bestätigt |
| TargetOnScreen(IBattleChara) | Checks whether a figure passes the settings "only attack in view" and "in vision cone", with the answer kept for 15 ms per figure. True when both are off. | beschrieben |
| ToTargetType(TargetingType) | Translates the player's targeting mode into a target type. "High HP in packs" becomes highest HP while there is a pack for area attacks, otherwise lowest HP; unknown modes become Big. | beschrieben |
| TraceRefusal(string, string) | Writes to the trace file why a movement action was held, only when the reason differs from the last one written for that action. | beschrieben |
| TryGetGroundPosition(Vector3, float, IPlayerCharacter, out Vector3, bool) | Moves a wished spot to half a yalm inside the range and onto the ground. False when there is no ground, the height difference exceeds the range or the spot is out of sight; for attacks the ground is searched only 10 yalms down. | beschrieben |
| TryPlaceOnHostile(IBattleChara, out Vector3) | Where a ground-targeted attack goes so that the game takes it and it still hits target: on the enemy, or on the edge of its hitbox towards the player where its centre is out of reach or sight (concept 03, "Was das Spiel hier ablehnt" … | 1× bestätigt |
| TurnedBackBy(IBattleChara) | True while hitting this enemy with this action turns back on the player: a status of the enemy counters the action's kind of attack and the action does not remove it (Quelling Wave on Blaze Spikes does). | beschrieben |
| UseArenaCenterFallback() | True in trials, and in raids while the party holds at least eight players: there an arena centre may stand in for a stored spot. | beschrieben |
| WithinGapCloserBound(IEnumerable\<IBattleChara\>, ActionID) | The candidates a leap onto the target picks from: those CustomRotation.GapCloserAllowed lets it reach, whenever at least one of them stands there; otherwise all of them. | 1× bestätigt |
| WithoutFloor(Vector3, float) | Concept 03, "Arenagrenzen ohne BossMod-Modul" (A934): a landing point RSR computes itself that the client or a navmesh says has no floor under it - an abyss or a hole in the arena - refuses the move, with BossModReborn's module or without … | 1× bestätigt |
| WithoutGround(Vector3, float) | The same for a leap onto a target, asked of the client alone: a navmesh can be missing around a boss on a pedestal where the leap lands safely (A1408). | 1× bestätigt |

## AreaCount

How many enemies an area attack needs before it brings more than the single target attack it stands in for, by the potencies the tooltips state at the level played (concept 03, "C3 · AoE-vs-ST-Verzweigung", A1465). One fixed number is wrong for most of them: both sides grow at different levels, and a duty played under a level sync goes back to the lower ones. (1× bestätigt)

[AreaCount.cs](../../RotationSolver/Engine/Actions/AreaCount.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| FollowsPotency(IBaseAction) | Whether the number of action follows from the potencies until the player sets one. | 1× bestätigt |
| Index() | Builds the lookup from every area action id, in all its versions and combo steps, to the exchange it belongs to. | beschrieben |
| Learned(ActionID\[\]) | Returns the last action of a list, ordered by level, that the player's synced level has, or null when none is learned. | beschrieben |
| Of(IBaseAction) | The number of enemies action has to reach: the player's own number where one is set, otherwise the one that follows from the potencies, or the default for an action without an exchange. | 1× bestätigt |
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
| CanUse(out IAction, bool, bool, bool, bool, bool, bool, bool, bool, byte, bool, TargetType, Func\<IBattleChara, bool\>?) | As IBaseAction.CanUse: Can I use this action.  | abgeleitet |
| Config | As IBaseAction.Config: The current setting for this action.  | abgeleitet |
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
| Use() | As IAction.Use: Uses the action.  | abgeleitet |
| UseAheadOfQueue() | Runs the emergency heal ability now (concept 07, "Hinter dem eingereihten GCD", A1036). | 1× bestätigt |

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
| HasIt | As IBaseItem.HasIt: Has this item.  | abgeleitet |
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
| CanUse(out IAction, bool) | As BaseItem.CanUse: Can Use this item. Asks in this order: base. | abgeleitet |
| CanUseEmergency(out IAction) | Emergency variant for a confirmed incoming tankbuster: the normal CanUse only reacts to already-low current HP, but a tankbuster can exceed current HP even when it's above the configured reactive threshold. | 1× bestätigt |
| CanUseThis | = Service.Config.UseHpPotions | abgeleitet |
| DescribeBlock() | Names the first condition of the item itself that stops this potion - global setting, its switch, the bag, no player, the health threshold, missing health below what it heals, the game's refusal - or "ready". | beschrieben |
| HasHq | Whether the bag holds the HQ form, which UseItem prefers. | 1× bestätigt |
| HpPotionItem(Item) | Reads share and cap of the healing for both qualities from the item's action, and whether it is one of the special content's regeneration potions. | beschrieben |
| IsContentRegenerationId(uint) | Whether the item is one of ContentRegenerationIds. | 1× bestätigt |
| ItemLevel | The potion's item level from the Item sheet - its grade. Decides between two potions that restore the same amount here: the lower grade goes first. | 1× bestätigt |
| MaxHp | What this potion restores here and now, for the form that will actually be drunk: UseItem takes the HQ one whenever the bag holds one, else the NQ one, and the two state different figures (Super-Potion 25 % against 20 %). | 1× bestätigt |
| SwitchForAllJobs | = true | abgeleitet |
| ThresholdHealthRatio() | The player's health that "Use HP potions below this HP" reads (concept 03, "Die Schwelle nach der Vorhersage, wo kein Heiler lebt", A641): now, and - with no healer alive in the party - the lower forecast for the next weave window, a GCD … | 1× bestätigt |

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
| CanUse(out IAction, bool) | As BaseItem.CanUse: Can Use this item. Asks in this order: base. | abgeleitet |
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
| CanUseThis | As BaseItem.CanUseThis: Can I use this item.  | abgeleitet |
| CastCanFinish() | Whether the feather's cast can run to its end. | 1× bestätigt |
| PhoenixDownItem(Item) | Reads the feather's cast time in seconds and sets its check: a dead member the game accepts it on, and a cast that can run to its end. | beschrieben |
| PlayerOutlivesTheCast | Whether the player is expected to live through the feather's cast: his health is not falling on balance, or the self-correcting forecast puts his fall past the cast ( ObjectHelper.GetCorrectedTTK). | 1× bestätigt |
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
