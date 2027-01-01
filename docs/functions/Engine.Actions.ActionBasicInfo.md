# Engine.Actions.ActionBasicInfo

<!-- Written by function_docs.py; changes here are overwritten. -->

Ein Typ aus Engine.Actions.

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
| AttackKinds | Returns the kinds of attack this action is: magic where the sheet or the setting says 5, the job's own for 0, breath and limit break, else physical - from range as well for a job that only shoots, for a red or blue mage's physical action … | beschrieben |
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
| NeedsCasting(bool) | True when the action has a cast time that must not start now: movement, a running knockback, BossMod's limits, a GCD spell that would outrun the last press against a coming knockback, a danger or an acceleration penalty stand against it. | beschrieben |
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
