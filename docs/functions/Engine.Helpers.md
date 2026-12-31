# Engine.Helpers

<!-- Written by function_docs.py; changes here are overwritten. -->

Gemeinsame Funktionen und Regeln: Ziele, Schaden, Heilung, Zeit bis zum Tod, Bewegung, Bestiarium, Protokolle.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

## AbsorbedDamage

What a barrier took of a hit (concept 13, "Der geschluckte Teil eines Treffers", A1281). The game reports only the part that got through - zero where the barrier took all of it -, so a hit read by its report alone looks as small as the party's barriers were large: measured over 6,216 hits partly absorbed, the health fell by the reported amount in 6,208. The barrier shown when the report arrives, less what earlier hits still under way take of it, less the barrier left once the game has applied the hit. It is known a median 0.62 s after the report, so whoever measures a hit asks for it with Hit.Then. The client can confirm the hit before the barrier it shows falls: read at once, five of seven tankbusters on a tank behind a barrier counted 0 % absorbed (A1551), so a hit waits until the barrier has moved. The game shows a barrier in whole per cent of the maximum HP; no finer figure exists. Effect handler and target update, both on the game thread. (1× bestätigt)

[AbsorbedDamage.cs](../../RotationSolver/Engine/Helpers/AbsorbedDamage.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Expire() | Closes every open hit that has waited longer than the longest wait for a report, with the barrier loss seen so far; it counts as exact only for a hit too small to move the displayed barrier. | beschrieben |
| Follow(ActionEffectSet, IBattleChara) | Returns the hit of set on member as one whose absorbed part is still to be known, and keeps it open until settled; a hit already open is returned again. | beschrieben |
| Settle(Hit, int, int, bool) | Removes the hit from the open list, takes its absorbed percent (at least 0) off the starting barrier of every other open hit on the same member and reports the result to the hit's readers. | beschrieben |
| TrySettle(Hit, int) | Updates the barrier readings of one open hit and settles it once the game has applied it and its barrier has moved, or once the member is gone or the wait is over. Returns whether the hit was settled and so removed from the open list. | beschrieben |
| Update() | Every frame: which open hits the game has applied, and what their barriers lost. | 1× bestätigt |

## AbsorbedDamage.Hit

One hit whose absorbed part is not known yet. (1× bestätigt)

[AbsorbedDamage.cs](../../RotationSolver/Engine/Helpers/AbsorbedDamage.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Absorbed | Gives what the barrier took of the hit in HP, the share times the maximum HP; 0 until the hit is settled, so read it in Then. | beschrieben |
| BelowDisplay | Applied, nothing got through and the barrier never moved: smaller than the per cent the game shows, a true zero. | 1× bestätigt |
| Settle(int, bool) | Stores the absorbed part, given in percent of maximum HP and kept as a 0..1 share, with whether it is exact, then calls every reader registered through Then. | beschrieben |
| Then(Action\<Hit\>) | Calls reader once the absorbed part is known; always, at the latest when the wait is over. | 1× bestätigt |

## ActionEffectReading

How one entry of an action effect is read - its amount, whether it is damage, whether it lands on the source. One place for the protocol bits, read by the effect handler ( Watcher) and by the client's list of reported effects ( ReportedDamage, A617). (1× bestätigt)

[ActionEffectReading.cs](../../RotationSolver/Engine/Helpers/ActionEffectReading.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| DamageOnTarget(EffectEntry) | The damage this entry does to the target it stands under: its full amount for damage, blocked and parried damage, nothing for any other effect or for a part that lands on the source. | 1× bestätigt |
| FullAmount(EffectEntry) | Amounts of damage and healing are read through FullAmount, never from .value alone. | 1× bestätigt |
| IsDamage(ActionEffectType) | Damage the game reports as blocked or parried is damage taken all the same, at a reduced amount: effect types 5 and 6 beside 3 (ECommons ActionEffectType). | 1× bestätigt |
| IsPlainHit(EffectEntry) | Whether a damage entry is neither a critical nor a direct hit (bits 0x20 and 0x40 of the byte ECommons calls param0; on 2,674 recorded hits the two bits part them as the recording's own marks do). | 1× bestätigt |
| LandsOnSource(EffectEntry) | An entry the game marks as landing on the source - bit 0x80 of the byte ECommons calls flags, BossModReborn's ActionEffect.AtSource: the self-heal of an attack (Storm's Path), the damage a spiked enemy returns. | 1× bestätigt |

## ActionHelper

Reads facts from an action's sheet row - cast time in seconds, category, recast group, whether it is a GCD, whether the current job has it - and tells whether a GCD may be pressed now. (beschrieben)

[ActionHelper.Timing.cs](../../RotationSolver/Engine/Helpers/ActionHelper.Timing.cs) · [ActionHelper.cs](../../RotationSolver/Engine/Helpers/ActionHelper.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AbilityClipWindow | The window before the GCD in which no ability starts, so that its animation lock does not run into the GCD: the lock the server gives most actions plus the rest the player's actions keep after it, as measured in this zone or, at its start … | 1× bestätigt |
| AbilityStillFits | Whether an ability still fits before the GCD after "Action ahead" reports the GCD: the measured window ends before the GCD is ready. Before the first measurement never, as before A753. | 1× bestätigt |
| AbilityWindowFor(uint) | The same window for one action: its own lock where the server has given it. | 1× bestätigt |
| AbilityWindowMeasured | Whether the window is measured, not upstream's fixed one. | 1× bestätigt |
| CanUseGCD | = DataCenter.DefaultGCDRemain \<= DataCenter.CalculatedActionAhead | abgeleitet |
| CastSeconds(Action) | The action's cast time in seconds, from the sheet: no new cast of it lands sooner, so a further landing within it belongs to the same use - the series of the area and of the tankbuster measurement (A349, A454). | 1× bestätigt |
| GetActionCate(Action) | Gets the action category of the specified action. The action category. | 1× bestätigt |
| GetCoolDownGroup(Action) | Returns the recast group that is the action's own: the additional group for an action on the GCD group, else its main group; the GCD group when that value is 0. | beschrieben |
| IsGeneralGCD(Action) | = action.CooldownGroup == GCDCooldownGroup | abgeleitet |
| IsInJob(Action) | = action.ClassJobCategory.ValueNullable?.DoesJobMatchCategory(DataCenter.Job) ?? true | abgeleitet |
| IsRealGCD(Action) | = action.CooldownGroup == GCDCooldownGroup \|\| action.AdditionalCooldownGroup == GCDCooldownGroup | abgeleitet |
| WeaveLimit | The least GCD left for an ability to weave: the measured window, or "Action ahead" before the first measurement. | 1× bestätigt |

## ActionIdHelper

The helper for the action id. (1× bestätigt)

[ActionIdHelper.cs](../../RotationSolver/Engine/Helpers/ActionIdHelper.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| GetCastTime(ActionID) | Gets the cast time of the action. The cast time of the action in seconds. | 1× bestätigt |
| GetCoolDownDetail(byte) | Gets the cooldown details. A pointer to the cooldown details. | 1× bestätigt |
| IsCoolingDown(ActionID) | Checks if the action is cooling down. True if the action is cooling down, otherwise false. | **verlässlich** |
| IsCoolingDownGroup(byte) | Checks if the action is cooling down. True if the action is cooling down, otherwise false. | 1× bestätigt |

## ActionManagerEx

Applies the animation lock and cooldown delay tweaks to every action the client sends, whether RSR or the player used it. Its hook also turns the player to a safe facing for a gaze due, and refuses the action where there is none. (beschrieben)

[ActionManagerEx.Timing.cs](../../RotationSolver/Engine/Helpers/ActionManagerEx.Timing.cs) · [ActionManagerEx.cs](../../RotationSolver/Engine/Helpers/ActionManagerEx.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| ActionManagerEx() | Hooks and enables the game's action update, action use and effect receipt. If any hook fails, all three are disposed and only an error is logged; the instance then stays without effect. | beschrieben |
| AdjustRecast(ActionManager\*, int, float) | Moves a running recast group forward by the given seconds, never past its total; does nothing for a negative group or one that is not running. | beschrieben |
| CurrentLockTweak | The lock tweak of the running instance, or null while none runs - without creating one, as Instance would while the plugin unloads (concept 03, "Weben, Animationssperre und Latenz", A753). | 1× bestätigt |
| Dispose() | Releases all resources used by the ActionManagerEx instance. | 1× bestätigt |
| DisposeInstance() | Disposes the singleton, which removes its hooks and gives other tools their animation lock handling back; does nothing when none was created. A later access to Instance creates a new one. | beschrieben |
| Enable() | \_ = Instance; | abgeleitet |
| GetAnimationLockDelayEstimate() | Get animation lock delay estimate for rotation timing | 1× bestätigt |
| GetCooldownAdjustment() | Get current cooldown adjustment | 1× bestätigt |
| GetRemainingCooldown(ActionManager\*, ActionType, uint) | Returns the seconds until the action is usable again: the longer of its main group's remaining time, up to the next charge, and its additional group's; 0 when neither runs. An action's id is adjusted first, an item's is not. | beschrieben |
| Instance | Gets the singleton instance of ActionManagerEx. | **verlässlich** |
| KeepsRequestLock(ActionEffectHandler.Header\*) | True for Ten, Chi and Jin (both id sets) unless the packet forces its animation lock: the game then keeps the lock of the request and ignores the one in the packet. | beschrieben |
| ReceiveActionEffectDetour(uint, Character\*, Vector3\*, ActionEffectHandler.Header\*, ActionEffectHandler.TargetEffects\*, GameObjectId\*) | Lets the game process an arriving effect; for the answer to one of the player's own requests it then measures the round trip and shortens the animation lock by what the lock tweak returns. Ten, Chi and Jin are left out of the shortening. | beschrieben |
| UpdateDetour(ActionManager\*) | Runs around the game's per-frame action update: with RemoveCooldownDelay on and an action queued it starts the cooldown delay adjustment before and always stops it after; it also feeds the frame time to the animation lock measurement. | beschrieben |
| UseActionLocationDetour(ActionManager\*, ActionType, uint, ulong, Vector3\*, uint, byte) | Passes every action to the game with a safe facing while a gaze is due, or returns false without using it when no safe facing exists. | beschrieben |

## ActionManagerEx.ReceiveActionEffectDelegate

Signature of the game function that handles an arriving action effect, for its hook. (beschrieben)

[ActionManagerEx.cs](../../RotationSolver/Engine/Helpers/ActionManagerEx.cs)

## ActionManagerEx.UpdateDelegate

Signature of the game's per-frame ActionManager update, for its hook. (beschrieben)

[ActionManagerEx.cs](../../RotationSolver/Engine/Helpers/ActionManagerEx.cs)

## ActionManagerEx.UseActionLocationDelegate

Signature of the game function every executed action passes through, whether RSR, the game's queue or the player pressed it; returns whether the game accepted the action. (beschrieben)

[ActionManagerEx.cs](../../RotationSolver/Engine/Helpers/ActionManagerEx.cs)

## ActionManagerHelper

Reads recast times and elapsed recast in seconds from the game's ActionManager, 0 while it is not available. The default recast is that of Heated Split Shot, which stands for the GCD. (beschrieben)

[ActionManagerHelper.Universal.cs](../../RotationSolver/Engine/Helpers/ActionManagerHelper.Universal.cs) · [ActionManagerHelper.cs](../../RotationSolver/Engine/Helpers/ActionManagerHelper.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| GetActionManager() | = ActionManager.Instance() | abgeleitet |
| GetAdjustedRecastTime(uint) | The recast the game names for this action at the player's speed, in seconds; for a charged one the time of one charge, whatever the synced level. | 1× bestätigt |
| GetDefaultAdjustedRecastTime() | The length of one ordinary GCD of the player's kind at the player's speed as the game computes it now, whether or not a GCD is running: a spell (Cure, recast 2.5 s) for healers and casters, whose GCD runs on spell speed, a weaponskill … | **verlässlich** |
| GetDefaultRecastTime() | Gets the length in seconds of the GCD now running, read on the machinist's Heated Split Shot; 0 while no GCD runs. | beschrieben |
| GetDefaultRecastTimeElapsed() | Gets the elapsed recast time for the default action. The elapsed recast time for the default action. | 1× bestätigt |
| GetRecastTime(ActionType, uint) | Gets the total recast time in seconds now running for an action's recast group; 0 while the recast is not running, so not the action's recast as its tooltip names it. | beschrieben |
| GetRecastTimeElapsed(ActionType, uint) | Gets the elapsed recast time for a specific action. The elapsed recast time for the specified action. | 1× bestätigt |

## ActionPenaltyWatch

When a status that damages every action - Pyretic, Causality - will land on the player: from the enemy casts whose landing has laid one on a party member before, learned in play, and from BossModReborn's imminent special mode (concept 03, "Status, unter denen nicht gehandelt werden soll", A439). That mode, "Stop everything!", is given from the status that announces it on, with the moment from which acting does harm; until then the player acts (A1283). The status is no warning: it comes with the hit, and an action still under way at that moment takes its damage at once. "Heißes Herz" (#43322) killed the player that way while a Slipstream begun 0.8 s before the landing was still casting (26.10.2026), and six minutes earlier a party member - whose landing would have taught it. NoCastingStatusHelper reads the statuses the player carries; this adds the time before one lies. Recognition only: the press gate, the cast check, the cast cancel and the auto-attack hold decide with WouldMeetLanding. (1× bestätigt)

[ActionPenaltyWatch.cs](../../RotationSolver/Engine/Helpers/ActionPenaltyWatch.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Clear() | Forgets the casts and awaited landings being watched; what was learned stays. | beschrieben |
| LandsOnPlayerIn() | Seconds until acting does harm: the earliest landing on the player of a status that damages every action (0 while a cast has ended and its landing has not been seen), a status he carries, or BossModReborn's "Stop everything!" … | 1× bestätigt |
| Learn(Lumina.Excel.Sheets.Action, uint) | Stores that an enemy action lays a status that damages every action, and notes the sighting for the current game version, which lifts an earlier refutation. The trace names only a new or changed entry and a lifted refutation. | beschrieben |
| LearnedCount | The enemy actions learned to lay such a status, as of this update. | 1× bestätigt |
| NoteHold(string) | One trace line per coming landing, when a press, a cast or an auto-attack is held for it. | 1× bestätigt |
| ObserveLanding(ActionEffectSet) | An enemy action's landing: it resolves the wait for it; if it laid a status that damages every action on a party member, the action is learned; and if a learned action hit its target, a party member, without laying it, that is counted … | 1× bestätigt |
| RefutedCount | Of LearnedCount, the actions a game version refuted: they hold no spells (concept 13, "Stufe 4", 4c). | 1× bestätigt |
| SeenWithout(Lumina.Excel.Sheets.Action, ulong) | A learned action landed on its target, a party member, with damage and laid the status on nobody. A target that carried it already says nothing; nor does a landing in a game version that cannot be read. | 1× bestätigt |
| StopIn() | Seconds until acting does harm: under a status the player carries ( NoCastingStatusHelper.Stop) or under BossModReborn's "Stop everything!", whichever is sooner; float.MaxValue for neither. | 1× bestätigt |
| StopModeIn() | Seconds until acting does harm under BossModReborn's "Stop everything!"; 0 once that moment has passed or cannot be read while the mode is given; float.MaxValue without the mode (A1283). | 1× bestätigt |
| Update() | Follows, once per update in combat, the casts of learned actions by every enemy-side figure, helpers included, and keeps an ended cast up to a GCD until its landing is seen. | beschrieben |
| WouldMeetLanding(float, uint, bool) | Whether an action that takes castTime seconds, pressed now, would still be under way when acting does harm - with the measured time a press needs to reach the server before its snapshot. | 1× bestätigt |

## ActionPenaltyWatch.Cast

A cast of a learned action: when its bar ends, when it was last seen, whether its landing reaches the player, and its target as the cast bar shows it - the one landing that can show the action no longer lays the status (concept 13, "Stufe 4", 4c). (1× bestätigt)

[ActionPenaltyWatch.cs](../../RotationSolver/Engine/Helpers/ActionPenaltyWatch.cs)

## ActionTooltip

An action's effect text as its tooltip shows it at the player's synced level: the client's effect text (ActionTransient, English sheet) evaluated by Dalamud's SeString evaluator. The evaluation fills in the figures a level or trait decides, which the raw text - and ActionId.resx made from it - leaves blank ("a potency of .", "Duration: s"). English whatever the client language, so a German client reads the same figures (A316, A342). What the game gives at runtime weighs more than a table fetched beforehand: it shows the patch that is running. Whether the evaluation follows a level sync is not documented; a reader whose answer depends on it says how it guards against a figure of the unsynced level. (1× bestätigt)

[ActionTooltip.AreaCount.cs](../../RotationSolver/Engine/Helpers/ActionTooltip.AreaCount.cs) · [ActionTooltip.BlueMage.cs](../../RotationSolver/Engine/Helpers/ActionTooltip.BlueMage.cs) · [ActionTooltip.RaidBuff.cs](../../RotationSolver/Engine/Helpers/ActionTooltip.RaidBuff.cs) · [ActionTooltip.cs](../../RotationSolver/Engine/Helpers/ActionTooltip.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AppliesCrowdControl(uint) | Whether the tooltip of actionId says it sets a crowd control Purify lifts on its target ("Additional Effect: Stun", Bind, Heavy, Silence, Deep Freeze, or Miracle of Nature's "Forcibly transforms target") - which a target under Resilience … | 1× bestätigt |
| AreaAtLeastSingle(uint, int, uint) | AreaOutdamagesSingle with a tie going to the area: for a choice where the area spreads the same damage over every enemy it reaches, as a tank's spender does with enmity (A473). | 1× bestätigt |
| AreaOutdamagesSingle(uint, int, uint) | Whether area on targets enemies deals more than single on one, by the potencies their tooltips state ( TryPotencyOn). True when either cannot be read, so a caller falls back to what it did without the comparison. | 1× bestätigt |
| CareOf(uint) | A1010: whether actionId heals (HP restored, healing over time, Regen) or protects (a barrier, less damage taken) or only strengthens a heal to come, by its English effect text; protection first where a text names both. | 1× bestätigt |
| CompareAreaToSingle(uint, int, uint, bool) | Compares the total tooltip potency of an area action on the given number of enemies with that of a single-target action on one; true when either potency cannot be read, and on a tie only with tieToArea. | beschrieben |
| DamagesEnemiesAround(uint) | Whether the effect text of actionId says the action itself deals damage to the enemies around the player, as Holy, Assize and Macrocosmos do (concept 03, "Flächen, die Gegner treffen", A826, A832). | 1× bestätigt |
| DeliversAttackAround(uint) | Whether the effect text of actionId delivers an attack to the enemies around the player, the wording of a weaponskill (Standard Finish, Tenka Goken; concept 03, A1428). Read as DamagesEnemiesAround. | 1× bestätigt |
| GaugeGain(uint) | The points actionId puts on its job's gauge, as its tooltip states them; 0 without any (A1440). | 1× bestätigt |
| GaugeGainOfAll(uint) | The points actionId puts on every gauge its tooltip names, added up (A1465). | 1× bestätigt |
| GrantsRepertoire(uint) | Whether actionId is a song: its text grants Repertoire while it runs. | 1× bestätigt |
| HandlesGuard(uint) | Whether the tooltip of actionId says it deals with Guard in PvP: it ignores it ("Ignores the effects of Guard"), removes it ("Removes target's Guard", "Removes Guard from enemies") or halves it ("Halves the defensive bonus of Guard"). | 1× bestätigt |
| HasLowChance(uint) | Whether the text of actionId calls its chance to land low. | 1× bestätigt |
| HealsOnlyOverTime(uint) | Whether actionId heals and does so only with its ticks to come: Asylum, Aurora, Whispering Dawn, Physis, Aetherpact, Improvisation. | 1× bestätigt |
| HealsParty(string) | = RestoresHp.IsMatch(text) && text.Contains("party members", StringComparison.Ordinal) | abgeleitet |
| HealsToo(uint) | A834: whether the effect text of actionId also heals the party - Assize, Macrocosmos, Pneuma -, kept per action. | beschrieben |
| HitsOf(uint) | How many hits one use of actionId lands on its target: three for "a threefold attack, each hit with a potency of 150", one where the text names no such count. | 1× bestätigt |
| IgnoresHigherLevel(uint) | Whether the text of actionId says it has no effect on enemies of higher level than the player: the Blue Mage's class of fixed, percentage and lethal spells (Missile, Launcher, Dimensional Shift, Tail Screw, Doom, Level 5 Death … | 1× bestätigt |
| IgnoresStunResistance(uint) | Whether the text says the action's stun lands on a target that resists stuns (Perpetual Ray). | 1× bestätigt |
| IncapacitatesSelf(uint) | Whether the tooltip of actionId says it takes the player down (Self-destruct, Final Sting). | 1× bestätigt |
| InterruptsTarget(uint) | Whether the tooltip of actionId says it interrupts its target (Flying Sardine). | 1× bestätigt |
| IsBarredWhileBound(uint) | Whether the tooltip of actionId bars it under Bind (concept 25, "PvP: Gemeinsame Aktionen", A1345). False while the text cannot be read. | 1× bestätigt |
| KnocksBack(uint) | Whether the text says the action knocks its targets back. | 1× bestätigt |
| KnocksMembersBack(uint) | Whether the text says the knockback takes party members too (Malediction of Water). | 1× bestätigt |
| LaysDamageArea(uint) | Whether actionId lays a damage area as its own effect: an area that stays where it is laid and damages "any enemies who enter" it - Salted Earth, Doton - and not as the additional effect of a hit, as Slipstream's windstorm (concept 03 … | 1× bestätigt |
| LeavesDamageArea(uint) | Whether actionId leaves a damage area behind, as its own effect or as the additional effect of a hit - Salted Earth, Doton, Slipstream's windstorm. | 1× bestätigt |
| OnlyInvestigates(uint) | Whether actionId only tells something about its target and does nothing in a fight (concept 03, "Bereit, aber nicht genutzt", A1523). Read as DamagesEnemiesAround. | 1× bestätigt |
| PotencyPerGaugePoint(uint) | What a point of the gauge is worth when spenderId spends it: its stated potency over its stated cost; 0 where the tooltip states either not (A1440). | 1× bestätigt |
| RaidBuffShare(uint) | Gives what the damage buff of actionId adds to the damage under it, as a share: its stated percent, the full one where it grows by Coda or steps, else critical hits times 0.4 plus direct hits times 0.25. | beschrieben |
| RaisesDamage(uint) | Whether actionId says itself that it raises the player's damage: No Mercy, Fight or Flight, Devilment, Starry Muse, Trick Attack and Kunai's Bane carry no status whose text says it (concept 03, "K1, erster Schritt – Grundlagen", A1474). | 1× bestätigt |
| ReachesParty(uint) | Whether the damage buff of actionId reaches the party: it lies on the members, or on the enemy for whoever hits it - not only for the caster, as Kunai's Bane does. | 1× bestätigt |
| StatedShapeBeforeYou(uint) | The shape before the player that the text of actionId names - "in a cone before you", "in a straight line before you" - for an action the sheet types as aimed at the caster, as Flamethrower and Apokalypsis are; null when it names neither … | 1× bestätigt |
| StatesDamage(uint) | Whether the text of actionId states damage - a potency, or that it deals or delivers something. | 1× bestätigt |
| StatusDiminishes(uint) | Whether the text of actionId says its status wears off with repeated use until targets become immune for a while (Peripheral Synthesis' Lightheaded): a resisted status then says nothing about the enemy's kind. | 1× bestätigt |
| StrikesEnemiesWithoutTarget(uint) | Tells whether the effect text of actionId strikes or afflicts enemies without one as its target, by PvP wordings; ask it only of PvP actions, since 'to all enemies in a straight line' also stands in PvE texts. | beschrieben |
| Text(uint) | The evaluated effect text of actionId, empty when the sheet has no row for it or the evaluation fails. | 1× bestätigt |
| TextMatches(uint, Regex) | Tests the action's English tooltip text against the pattern; false when the sheet or the row is missing or reading it throws. | beschrieben |
| TryBarragePotency(uint, out float) | The potency actionId has under Barrage, as its tooltip states it; false where it names none. | 1× bestätigt |
| TryChainRise(uint, out float) | What each use raises the next one of the same action by, in percent (Surpanakha). | 1× bestätigt |
| TryControlledPotency(uint, out float) | The potency the text raises the action to on enemies under a control effect (both Knight's Tours). | 1× bestätigt |
| TryFixedDamage(uint, out float) | The fixed damage the text of actionId states ("Deals a fixed 1,000 points of physical damage"), false when it states none. | 1× bestätigt |
| TryHealthShare(uint, out float) | The share of each enemy's health the text of actionId states it deals, as a fraction: "damage equal to 30% of their current HP" gives 0.3, and "randomly dealing 50%, 30%, 20%, or 10% of their HP" the mean of the four. | 1× bestätigt |
| TryHitPotency(uint, bool, bool, out float) | The same; with positionalMet false, the first figure the text states, the one from any side. | 1× bestätigt |
| TryHitPotency(uint, bool, out float) | The potency one hit of actionId deals as its tooltip states it, with its positional met: the highest of "a potency of 310" and "370 when executed from a target's flank"; with fury, the highest "Fury Potency" (Pouncing Coeurl's "Coeurl's … | 1× bestätigt |
| TryImpactBonus(uint, out float) | What actionId adds to Impact ("Increases the potency of Impact by 50"); false where it names nothing. | 1× bestätigt |
| TryLevelMultiple(uint, out int) | The number an enemy's level must be a multiple of for actionId to affect it ("Enemy level must be a multiple of 5", Level 5 Death and Level 5 Petrify); false when the text states none. | 1× bestätigt |
| TryMimicryPotency(uint, out float) | The potency the text raises the action to under damage mimicry (Matra Magic). | 1× bestätigt |
| TryNextSpellPotency(uint, out float) | What the action adds to each hit of the next spell, in potency (Tingle). | 1× bestätigt |
| TryNextSpellShare(uint, out float) | What the action raises the next spell by, in percent (Bristle, Whistle). | 1× bestätigt |
| TryPlainPotency(uint, out float) | The potency of actionId when its text states exactly one and no condition on it - no "when", "increased", damage over time, multiple hits, combo, positional or bonus wording - so that one hit on the main target deals that potency and … | 1× bestätigt |
| TryPotencyOn(uint, int, out float) | The potency one use of actionId deals over targets enemies, as its tooltip states it: the first enemy's potency, every further one less by the stated falloff ("30% less for all remaining enemies"), every one alike where the text states … | 1× bestätigt |
| TryRaisedPotencyLowHealth(uint, out float) | The potency the tooltip of actionId says it rises to while the player's HP is below a share ("Potency is increased to 500 when your HP is below 20%", Revenge Blast); the share itself comes from TryStatedHealthBelow. | 1× bestätigt |
| TrySecondStatedDuration(uint, out float) | The second "Duration" the text of actionId states, in seconds: the effect that follows the first one, as Moon Flute's Waning Nocturne follows its Waxing Nocturne; false when the text states fewer than two. | 1× bestätigt |
| TrySecondUsePotency(uint, out float) | The potency on the first enemy of the second use that ends a channel (Phantom Flurry). | 1× bestätigt |
| TryStackPotency(uint, out float, out float) | The potency of the last use in a chain of stacks, and the stacks it takes (Winged Reprobation). | 1× bestätigt |
| TryStated(uint, Regex, out float) | The figure the first match of pattern captures as "value" in the text of actionId; false when the text states none. | **verlässlich** |
| TryStatedComboPotency(uint, out float) | The potency actionId deals as the next step of its combo ("Combo Potency: 160"); false when the text states none (A1426). | **verlässlich** |
| TryStatedCurePotency(uint, out float) | The healing the tooltip of actionId first states ("Cure Potency: 16,000"); in PvP one potency is one HP (concept 25, "PvP: Gemeinsame Aktionen", A756). | 1× bestätigt |
| TryStatedDamageOverTime(uint, out float, out float) | The potency of each tick and the seconds of the damage over time the tooltip of actionId states ("Additional Effect: Poison, Potency: 20, Duration: 45s"); false when it states none. | 1× bestätigt |
| TryStatedDamageUp(uint, out float) | The damage increase in percent a buff of actionId states ("increasing damage dealt by 50%"), false when it states none. | 1× bestätigt |
| TryStatedDirectHeal(uint, out float) | The potency of the heal actionId gives the moment it lands: its tooltip begins with it. False for a heal over time, and where the heal comes with an attack. | 1× bestätigt |
| TryStatedDuration(uint, out float) | The first "Duration" the text of actionId states, in seconds; false when it states none. | 1× bestätigt |
| TryStatedHealerCurePotency(uint, out float) | The healing a Blue Mage spell gives under Aetheric Mimicry: Healer, as its tooltip states it (Pom Cure 500, else 100); false when the text names none. | 1× bestätigt |
| TryStatedHealthBelow(uint, out float) | Reads the first 'HP is below N%' in the tooltip of actionId as a ratio: the share below which it defeats a target ('incapacitating foes whose HP is below 50%'), or the share of the player's own HP where the text names that (Revenge Blast). | beschrieben |
| TryStatedHealthCost(uint, out float) | The share of the player's maximum HP the tooltip of actionId says it consumes ("Consumes 50% of your maximum HP when executed", Wild Rage), as a ratio; false when it states none (concept 01, A941). | 1× bestätigt |
| TryStatedHighestKept(uint, Regex, out float) | The highest figure a pattern matches in the text, kept like TryStatedKept. | 1× bestätigt |
| TryStatedHighestPotency(uint, out float) | The potency actionId reaches at a full gauge ("Potency increases up to 1,000 as TP nears maximum", the Beastmaster's axes and Tricks); false when the text states none (A1533). | 1× bestätigt |
| TryStatedKept(uint, Regex, out float) | A figure read once per action and level, for a check asked every frame (Revenge Blast's and Wild Rage's ActionCheck): the text does not change at a level, and a Match per frame allocates. | **verlässlich** |
| TryStatedManaGain(uint, out float) | The mana the text of actionId adds to a gauge of the red mage. | 1× bestätigt |
| TryStatedPeakHealth(uint, out float) | The share of its HP at which actionId reaches its highest potency on a target ("reaching its maximum value when the target has 50% HP or less"), as a ratio; false when it states none (concept 25, "PvP: Jobs", A1501). | 1× bestätigt |
| TryStatedPotency(uint, out float) | The potency the tooltip of actionId first states, without a trace line when it states none: for a reader that expects actions without potency, as a familiar's Tempered Release that only protects (B5, A522). | 1× bestätigt |
| TryStatedTotalPotency(uint, out float) | Adds up every 'potency of N' in the tooltip of actionId: an attack and the additional damage it deals after it, as Meteodrive's two hits. | beschrieben |
| TryStepPotency(uint, out float, out float) | What one step of a combo hits for: its combo potency where the tooltip states one, otherwise its potency, and what every further enemy takes after the stated falloff (A1465). False when the tooltip states no potency. | 1× bestätigt |
| TryStunnedPotency(uint, out float) | The potency the text raises the action to on a stunned target (Sharpened Knife). | 1× bestätigt |
| TryUndeadPotency(uint, out float) | The potency actionId deals against undead enemies, beside its first stated potency ("Potency increases to 500 when used against undead enemies", Saintly Beam); false when the text states none. | 1× bestätigt |
| TryWeatherPotency(uint, string, out float) | The potency the text raises the action to in one of the weathers it names, when weather - its English name - is one of them (Sea Shanty). Whole words: "Thunder" is not "thunderstorms". | 1× bestätigt |

## ActionTooltip.CareKind

A1010: how an action cares for HP by its effect text. (1× bestätigt)

[ActionTooltip.cs](../../RotationSolver/Engine/Helpers/ActionTooltip.cs)

## ActionTracer

Writes per frame which actions CanUse tried, refused and accepted and what was chosen to actiontrace\_\*.log in the config folder's Traces directory, in files of limited size and number. Only while Enabled, but refusals and acceptances always reach the other watchers. (beschrieben)

[ActionTracer.cs](../../RotationSolver/Engine/Helpers/ActionTracer.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Accept(IBaseAction) | Reports to BurstWatch that CanUse agreed to the action, unless suppressed, and writes it to the trace file while the tracer is on. | beschrieben |
| BeginFrame() | Starts a new numbered frame in the trace and empties the text collected for the last one; does nothing while the tracer is off. | beschrieben |
| ClearTrace() | Closes the current trace file, resets the frame counter and the last frame's text, and deletes every action trace file in the trace directory. | beschrieben |
| CurrentFilePath | = \_currentFilePath | abgeleitet |
| EndFrame(IAction?) | Writes the chosen action, or \<null\>, as the frame's last line, keeps the frame's text in LastFrameSummary and flushes the file; does nothing while the tracer is off. | beschrieben |
| EnsureWriter() | Opens a new time-stamped trace file with a header line and deletes the oldest files beyond the limit; does nothing when a file is open or the trace directory is unknown. | beschrieben |
| Format(IAction?) | = a == null ? "\<null\>" : $"{a.Name}({a.ID})" | abgeleitet |
| HasAnyTraceFiles() | True when the trace directory holds at least one action trace file; false when the directory is missing or cannot be read. | beschrieben |
| Init() | Sets the trace directory below the plugin's config folder; if that fails, the directory stays null and no file is written. Creates nothing on disk. | beschrieben |
| PruneOldFiles() | Deletes the oldest action trace files, by creation time, until only the retained number is left; a file that cannot be deleted is logged and skipped. | beschrieben |
| Reject(IBaseAction, string) | Always returns false, so CanUse can return it directly. Reports the refusal and its reason to DefenseTrace, BurstWatch and GcdIdleWatch even while suppressed, and writes it to the trace file only while the tracer is on and not suppressed. | beschrieben |
| RolloverWriter() | Ends the full trace file with a closing note and drops the writer; the next line written opens a new file. | beschrieben |
| Shutdown() | Flushes and closes the trace file; the next written line would open a new one. | beschrieben |
| TraceDirectory | = \_traceDirectory | abgeleitet |
| Try(IBaseAction) | Writes that CanUse examines this action; nothing while the tracer is off or suppressed. | beschrieben |
| Write(string) | Appends a time-stamped line to the current frame's text and to the trace file, opening the file if needed and closing it once it is full, so the next line starts a new one. | beschrieben |

## AnnouncedHitOnPlayer

An announced hit on the player: what it is, and in how many seconds it lands. (1× bestätigt)

[RaiseProtection.cs](../../RotationSolver/Engine/Helpers/RaiseProtection.cs)

## Approach

Enemies that run to another enemy, when each arrives and whether its arrival reaches the player's side (concept 21, K3, "Gegner, die zu einem Verbündeten laufen", A660, A724; the Ogre's wisps fly from four sides to the Ogre and hurt the player when they reach him). The goal is the enemy with the most HP that could be fought in this combat; it stays the goal while it lives, also while it cannot be targeted - the Ogre stands untargetable while its wisps march, and only they can be targeted then. An enemy runs to the goal when it has a target of its enmity, has looked at none of the player's side since it was first seen, has closed in on the goal by more than its own size and has been watched for longer than a GCD. The gaze tells it from an attacker running at a player who stands at the goal: an enemy that attacks someone looks at him from its first step, one that follows a script looks at nobody (measured: none of 24 wisps ever took a gaze target, every attacking kind did within one reading of its first step; approach\_model.py). It arrives at its distance now less the distance at which one of its kind arrived, over the rate it has closed in at during the last one to two GCDs - a wisp stands for a moment before it walks, and the rate since it was first seen put its arrival late. Where its kind arrives and whether that reaches one of the player's side shows the first action of one running; until then the distance is not known. Learned per kind for the stay in the territory. Updated by the target update and by the watcher's enemy actions, read by the rotation. (1× bestätigt)

[Approach.cs](../../RotationSolver/Engine/Helpers/Approach.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Eta(Track, float) | Seconds until the track is within the distance; null while it does not close in. | 1× bestätigt |
| Follow(Track, IBattleChara, float, DateTime) | Records the enemy's distance to the goal and moves the marks for its closing rate on once per GCD. Whether it has looked at the player's side is kept for good once true; until then its having a target is read anew. | beschrieben |
| Goal(List\<IBattleChara\>) | Returns the living enemy with the highest maximum HP in the list, whatever its current HP; the goal so far stays it while it lives and is in the list or cannot be targeted, unless one with a higher maximum has come. Null without one. | beschrieben |
| LooksAtYourSide(IBattleChara) | The gaze target (Character.LookAt, the torso's; what a recording shows as PCTargetID) is a figure that is not on the enemy's side: the player, a party member, one of their objects - or a figure of a kind enemies have that the game does not … | 1× bestätigt |
| ObserveAction(IBattleChara, bool) | An enemy's action landed. The first one of an enemy that runs to another is its arrival: its kind arrives at that distance, and reachedYours tells whether the arrival reaches the player's side. A kind seen to reach it stays so. | 1× bestätigt |
| Running(Track) | Tells whether the track runs to the goal: it has a target, has looked at none of the player's side, has not acted yet, has closed in on the goal by more than its own size and has been watched for longer than a GCD - an attacker may lack a … | beschrieben |
| TryNextArrival(out float, out bool) | Whether an enemy runs to another and its kind has not been seen to arrive without reaching the player's side; seconds until the first such arrival, to the edges touching where learned is false - one of them is of a kind whose arrival … | 1× bestätigt |
| Update(List\<IBattleChara\>) | Takes this update's enemies and the goal they may run to. | 1× bestätigt |

## Approach.Track

What is known of one enemy that may be running to the goal enemy: its distances over time in yalms, and whether it has a target, has looked at the player's side or has already acted. (beschrieben)

[Approach.cs](../../RotationSolver/Engine/Helpers/Approach.cs)

## AreaDisplay

Concept 13, "Flächenanzeige: eine richtige Anzeige je Wirken" (A920, A921): each enemy area cast is shown by the one source that knows its shape, and no second one contradicts it. With a ground marker the game draws it. A ring Splatoon's projection would draw against that marker (it reads the omen's digits as yalms), or a cone whose angle it cannot read and draws as a half circle, goes into Splatoon's projection blacklist; the game's marker stays. A cast without one that the running module lists, while BossMod projects it into the world: BossMod alone, Splatoon's projection is silenced for the cast. Any other circle or line without one: Splatoon's projection, which draws them as RSR would, except the circles it leaves out by size; else RSR, through Splatoon ( DataCenter.PlainAreaShape, the shape DataCenter.CastReachesPlayer tests). An action in Splatoon's blacklist RSR never draws, and a fixed circle only while one can still leave it. Cones and rings without a marker name no angle or inner circle anywhere and are left out. Nothing happens without Splatoon. (1× bestätigt)

[AreaDisplay.cs](../../RotationSolver/Engine/Helpers/AreaDisplay.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| BlockHalfCone(IBattleChara, Lumina.Excel.Sheets.Action) | Concept 13 (A1480): the same for a cone the projection draws as a half circle over the game's marker. | 1× bestätigt |
| BlockMisreadRing(IBattleChara, Lumina.Excel.Sheets.Action) | Concept 13: a ring Splatoon's projection draws against the game's marker goes into its blacklist, while the projection draws here; the marker shows the ring. | 1× bestätigt |
| BossModDrawsInWorld() | BossMod's "Enable projecting radar into the 3D world" draws a running module in the world; read through its settings interface again only when those change. | 1× bestätigt |
| Build(DataCenter.AreaShape) | Turns an area shape into a filled Splatoon element: a line with its half width, a circle that follows an actor, or a circle at a fixed place. The lifetime is set by the caller. | beschrieben |
| CanLeave(DataCenter.AreaShape, float) | A fixed circle is worth drawing while one can still leave it: its depth at the player's place is less than the way BossMod's speed covers in the cast time left. Without a speed every circle is drawn. | 1× bestätigt |
| Drawable(IBattleChara, Lumina.Excel.Sheets.Action, float) | Returns the shape RSR draws for a cast without a marker; null for a ring or cone, for a shape nobody knows, for an action on Splatoon's blacklist, where Splatoon's projection draws it, and for a fixed circle the player can no longer leave. | beschrieben |
| LeftToBossMod(IBattleChara, Lumina.Excel.Sheets.Action) | Concept 13 (A1479): the running module knows the shape from recordings, or judged that there is none to show. | 1× bestätigt |
| PruneEnded(List\<IBattleChara\>) | A caster that stopped casting is forgotten, so its next cast of the same action draws again. | 1× bestätigt |
| TraceSource(string) | Writes which source draws the areas to the trace when it differs from the last one written. Compares by reference, so callers must pass constant strings. | beschrieben |
| Update() | Goes through the enemy casts that are new and settles who shows each area: the game's marker, BossMod, Splatoon's projection, or a shape RSR draws through Splatoon until the cast ends. | beschrieben |

## ArenaEdgeWatch

Concept 03, "Arenagrenzen ohne BossMod-Modul" (A935): the first runtime contact with a death wall - an enemy ring with no cast and no name in the action sheet that reaches a party member. Written once per action and area, with how far the member stood from the ring's source and how far the ring reaches, so the learning rule by sectors can be built on what the game shows. Nothing decides on it yet. (1× bestätigt)

[ArenaEdgeWatch.cs](../../RotationSolver/Engine/Helpers/ArenaEdgeWatch.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AreaChanged() | = \_traced.Clear() | abgeleitet |
| ObserveLanding(ActionEffectSet) | Writes one trace line per action and area when an enemy ring without a name and without a cast time hits a party member: the member's distance to the source and the ring's range in yalms. Nothing decides on it. | beschrieben |

## ArrivingStatuses

Holds the statuses actions of others have just laid and the status lists do not show yet: an action arrives 0.8 to 2.0 s before its status, and a second copy in between goes over the first. Read by refusals that count others' copies, the Dancer's dance hold and a trace line; whether a status works now must not be asked here. Game thread. (beschrieben)

[ArrivingStatuses.cs](../../RotationSolver/Engine/Helpers/ArrivingStatuses.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Arrives(IBattleChara, StatusID) | Whether status is on its way to receiver from another than the player. | 1× bestätigt |
| Blocks(bool, IBattleChara, StatusID\[\]?) | Whether one of statuses is on its way to receiver, for an action that counts the copies of others; onlyOwn is its StatusFromSelf. | 1× bestätigt |
| Observe(ActionEffectSet, ulong) | Every action effect: the statuses another than the player lays, for one GCD. | 1× bestätigt |

## AttackKinds

The kinds of attack a status turns back on its attackers, and the kinds an action or a job attacks with (concept 03, "Gegner mit Stacheln", A588, A1335). (1× bestätigt)

[AttackKinds.cs](../../RotationSolver/Engine/Helpers/AttackKinds.cs)

## BasicWarningHelper

Adds texts to the system warnings the plugin shows the user. (beschrieben)

[BasicWarningHelper.cs](../../RotationSolver/Engine/Helpers/BasicWarningHelper.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AddSystemWarning(string) | Adds the warning with the current time to DataCenter.SystemWarnings; false when the same text is already there or adding failed. Throws InvalidOperationException when the dictionary does not exist. | beschrieben |

## BeirutaAccretion

Order of healing while members carry Accretion in Dancing Mad (Ultimate): who may be healed to full next and which heals would fill someone out of turn. Used by the Beiruta healer rotations. (beschrieben)

[BeirutaHealerHelper.cs](../../RotationSolver/Engine/Helpers/BeirutaHealerHelper.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AnyMember(IEnumerable\<IBattleChara\>, Func\<IBattleChara, bool\>) | True when at least one living member matches the condition. | beschrieben |
| AreaSafe(IEnumerable\<IBattleChara\>?, System.Numerics.Vector3, float, float) | True when an area heal of healHp around the center (radius in yalms) would fill no Accretion bearer out of order; always true while the mechanic is not running. | beschrieben |
| FindLowest(IEnumerable\<IBattleChara\>, Func\<IBattleChara, bool\>) | Returns the lowest member of the asked role within 30 yalms who bears Accretion, has no Earth Resistance Down II and is not at full health; null if none. | beschrieben |
| FindTarget(IEnumerable\<IBattleChara\>?, bool) | Returns the Accretion bearer to heal to full now: the lowest healer within 30 yalms, then the lowest damage dealer once no healer bears it and nobody has Earth Resistance Down II. | beschrieben |
| GroupHealBlocked(IEnumerable\<IBattleChara\>?) | True while a non-tank who still has to be healed to full for Accretion has more than half his health, so that a group heal could fill him out of turn. False outside that duty. | beschrieben |
| GuardActive(IEnumerable\<IBattleChara\>?) | = party != null && DataCenter.IsInDMU && AnyMember(party, HasAccretionToFill) | abgeleitet |
| HasAccretionToFill(IBattleChara) | True for a living non-tank who bears Accretion and has no Earth Resistance Down II yet. | beschrieben |
| LowestMatching(IEnumerable\<IBattleChara\>, Func\<IBattleChara, bool\>) | Returns the member with the lowest health share among those who match; null if none does. | beschrieben |
| MicrocosmosSafe(IEnumerable\<IBattleChara\>?) | True when Microcosmos may go: outside the Accretion mechanic always; within it once the bearers have settled and none is left, or one while nobody has Earth Resistance Down II. Resets the tracking outside that duty. | beschrieben |
| NextToFill(IEnumerable\<IBattleChara\>) | Returns whose Accretion may be filled next: the lowest healer bearing it, else the lowest damage dealer. Null when nobody bears it, or while no healer does and someone has Earth Resistance Down II. | beschrieben |
| PartySafeForTopUp(IEnumerable\<IBattleChara\>, IBattleChara) | True when at least three living non-tanks other than the target have more than 30 percent health. | beschrieben |
| ReadState(IEnumerable\<IBattleChara\>) | Counts the living Accretion bearers and whether anyone has Earth Resistance Down II. Settling is true for three seconds after the count changed, unless that debuff is up. Stores the count, so it depends on being called regularly. | beschrieben |
| TryUseOn(IBaseAction, IBattleChara, out IAction?, bool) | Asks in this order: action. | abgeleitet |
| WouldFillOutOfOrder(IEnumerable\<IBattleChara\>?, IBattleChara?, float) | True when a heal of healHp hit points would bring this Accretion bearer to full although another is next in order or nobody may be filled yet. | beschrieben |

## BeirutaCritical

Decides when a member counts as critical for a healer's GCD: a tank at once, anyone else only after staying low for a moment, so that a short dip triggers no heal. (beschrieben)

[BeirutaHealerHelper.cs](../../RotationSolver/Engine/Helpers/BeirutaHealerHelper.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| ForGcd(IBattleChara, float) | = member.GetHealthRatio() \< criticalHp && (member.IsJobCategory(JobRole.Tank) \|\| HeldBelow(member, criticalHp, NonTankDelaySeconds)) | abgeleitet |
| HeldBelow(IBattleChara, float, float) | True once the member's health share has been below hpRatio for the given seconds. Starts anew when he rises above it or was not asked about for half a second. Keeps one timer per member, whatever threshold is asked. | beschrieben |

## BeirutaHealModel

How the Beiruta healer rotations judge health: converts potency to a share of a reference maximum HP, credits running party heals over time and derives the heal thresholds. (beschrieben)

[BeirutaHealerHelper.cs](../../RotationSolver/Engine/Helpers/BeirutaHealerHelper.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| EffectiveHpRatio(IBattleChara, bool, float) | Returns the member's health share, at most 1, plus what running heals over time and an own heal about to land (in potency) will restore. In ward mode the plain share without these; 1 for a character without maximum HP. | beschrieben |
| FullUseHp(float, float) | = 1f - PotencyToRatio(potency \* healBoost) | abgeleitet |
| HotCreditPotency(IBattleChara) | Sums the potency of the next three ticks at most of each known party heal over time on the member, whoever cast it. | beschrieben |
| NonTankTopUpTarget(IEnumerable\<IBattleChara\>?, float, Func\<IBattleChara, float\>, Func\<IBattleChara, bool\>, int) | Returns the lowest non-tank in range below 90 percent health to top up with a single heal. Null when at least aoeCount are that low, so that an area heal fits instead. Blocked members and Accretion bearers do not count. | beschrieben |
| PartnerGcdPotency(IEnumerable\<IBattleChara\>?) | Returns the potency expected from the GCD heal of the first other living healer in the party, by his job; 0 without one. | beschrieben |
| PotencyToRatio(float) | = potency \* HpPerPotency / ReferenceMaxHp | abgeleitet |
| RoundToFive(float) | = MathF.Round(ratio \* 20f) / 20f | abgeleitet |
| Threshold(float, float, bool, bool, float, IEnumerable\<IBattleChara\>?, float) | Returns the health share below which a heal of this potency is used. | beschrieben |

## BeirutaHealWindow

Tells the Beiruta healer rotations whether a heal was just used, so that they do not heal the same damage twice before it lands. (beschrieben)

[BeirutaHealerHelper.cs](../../RotationSolver/Engine/Helpers/BeirutaHealerHelper.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Contains(ReadOnlySpan\<ActionID\>, uint) | True when the id is among the given actions. | beschrieben |
| GcdJustUsed(ReadOnlySpan\<ActionID\>) | = IsCasting(ids) \|\| UsedWithin(GcdSeconds, ids) | abgeleitet |
| IsCasting(ReadOnlySpan\<ActionID\>) | = ECommons.GameHelpers.Player.Object is { IsCasting: true } player && Contains(ids, player.CastActionId) | abgeleitet |
| OgcdJustUsed(ReadOnlySpan\<IBaseAction\>) | True when one of these abilities was used within the last five seconds, read from the elapsed recast of its current charge. An ability not yet learned or not on cooldown does not count. | beschrieben |
| UsedSince(DateTime, ReadOnlySpan\<ActionID\>) | = IsCasting(ids) \|\| DataCenter.AnyRecordedActionSince(since, ids) | abgeleitet |
| UsedWithin(double, ReadOnlySpan\<ActionID\>) | = DataCenter.AnyRecordedActionWithin(seconds, ids) | abgeleitet |

## BeirutaRaidwide

Guesses for the Beiruta healer rotations that a raidwide is coming: area defence is called for, or part of the party has just received mitigation or shields. (beschrieben)

[BeirutaHealerHelper.cs](../../RotationSolver/Engine/Helpers/BeirutaHealerHelper.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Coming | = DataCenter.MergedStatus.HasFlag(AutoStatus.DefenseArea) \|\| (\_sinceMs != 0 && Environment.TickCount64 - \_sinceMs \<= WindowMs) | abgeleitet |
| PrepStatusesUp(IEnumerable\<IBattleChara\>?) | True when at least half, and no fewer than two, of the living non-tanks within 30 yalms carry a shield or party mitigation from the list. | beschrieben |
| Track(bool, IEnumerable\<IBattleChara\>?) | Called once per update: starts the ten-second window when the party's preparation statuses first appear in combat and ends it when they are gone. | beschrieben |

## BeirutaWard

Ward mode of the Beiruta healer rotations, in which they shield ahead instead of healing to full: switches the option and counts who has a shield. (beschrieben)

[BeirutaHealerHelper.cs](../../RotationSolver/Engine/Helpers/BeirutaHealerHelper.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| CountMissing(IEnumerable\<IBattleChara\>?, float, Func\<IBattleChara, bool\>) | Counts the living members within range (yalms) on whom hasEffect is false; 0 without a party. | beschrieben |
| NonTanksShielded(IEnumerable\<IBattleChara\>?, float) | True when every living non-tank within range carries Galvanize or Eukrasian Prognosis, from any healer. False when there is none in range. | beschrieben |
| SetWardMode(ICustomRotation, bool) | Writes the rotation's WardMode option; does nothing in a rotation without one. | beschrieben |
| StanceTank(IEnumerable\<IBattleChara\>?, float) | Returns the first living tank within range with his stance on, else the first living tank within range, else null. | beschrieben |
| Track(ICustomRotation, bool, ref bool) | Switches ward mode off when the player is dead and shows a message whenever it has changed since the last call; lastWardMode is updated. | beschrieben |

## BestiaryHelper

Holds three enums that name values of the Bestiary sheets: the elements with the physical damage types, the item types, and the shapes of an action's area. No code uses them. (beschrieben)

[BestiaryHelper.cs](../../RotationSolver/Engine/Helpers/BestiaryHelper.cs)

## BestiaryHelper.ActionEffectType

XBMActionEffectType (1× bestätigt)

[BestiaryHelper.cs](../../RotationSolver/Engine/Helpers/BestiaryHelper.cs)

## BestiaryHelper.Element

XBMElement (1× bestätigt)

[BestiaryHelper.cs](../../RotationSolver/Engine/Helpers/BestiaryHelper.cs)

## BestiaryHelper.ItemType

XBMItemType (1× bestätigt)

[BestiaryHelper.cs](../../RotationSolver/Engine/Helpers/BestiaryHelper.cs)

## BestiaryTrace

Writes what the game does while the Master's Bestiary is open to BestiaryTrace.log in the plugin's config folder: every event an agent receives, every click on the Bestiary and the context menu, every context menu with its entries, every server command the client sends through GameMain.ExecuteCommand, and the three battlehorn slots as they change (concept 01, "Aufzeichnung des Bestienbuchs", A488, A505). Records how the player assigns familiars to the battlehorns, starting when the Bestiary opens and stopping when it closes. Daedalus assigns them through the Bestiary's own callbacks out of combat; whether the same values and menu run on a German client, and whether the game allows it in combat, only a client in play can show. The recorder only listens - it fires no callback and changes nothing. (1× bestätigt)

[BestiaryTrace.cs](../../RotationSolver/Engine/Helpers/BestiaryTrace.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Decoded(List\<byte\>) | A787: bytes from memory the game may have reused need not be a valid SeString; the parser's error stays a word in the line. | 1× bestätigt |
| Disable() | Stops listening for the Bestiary, ends a running recording and disposes the hook on the client's server commands. | beschrieben |
| Enable() | Listens for the Bestiary to open and close; nothing is written until it opens. | 1× bestätigt |
| ExecuteCommandDetour(int, int, int, int, int) | Passes a server command on to the game unchanged and, while a recording runs, counts it and writes its values and result to the log. | beschrieben |
| FilePath | The trace file's full path. | **verlässlich** |
| Horns() | Returns the current battlehorn slots as text, number and familiar name each, or a note with the exception type when they cannot be read. | beschrieben |
| Line(string) | Write($"{LocalClock.Now:HH:mm:ss.fff} {(\_inCombat ? "combat" : "peace")} {text}"); | abgeleitet |
| ListenToCommands() | Enables the hook on GameMain.ExecuteCommand, creating it on first use, and resets the command count; when the address is unknown or hooking fails, only a line in the log says so. | beschrieben |
| OnAddonClick(AddonEvent, AddonArgs) | Writes each input event of the Bestiary or the context menu to the log, leaving out events that only come from the pointer or the focus moving. | **verlässlich** |
| OnAgentEvent(AgentEvent, AgentArgs) | Writes a line with agent, event kind and values for every event any agent receives while the Bestiary is open; the callback a click in the Bestiary or the menu sends arrives here that way. | beschrieben |
| OnBestiaryClosed(AddonEvent, AddonArgs) | Stop($"bestiary closed ({type})"); | abgeleitet |
| OnBestiaryOpened(AddonEvent, AddonArgs) | Starts a recording when the Bestiary opens, unless one runs: opens the log file, anew on the first opening after loading and appending later, writes a header and registers the listeners. If the file cannot be opened, nothing is recorded. | beschrieben |
| OnFrame(Dalamud.Plugin.Services.IFramework) | Writes a line each frame combat has started or ended or the battlehorn slots have changed since the last one. An assignment goes through the server, so the slots change about a second after the menu entry is picked. | beschrieben |
| OnMenu(AddonEvent, AddonArgs) | Writes the values of a context menu to the log when it is set up or refreshed. | beschrieben |
| PointerOnly(AtkEventType) | True for events of the pointer moving over a window or a list item, of the mouse wheel and of the focus coming or going: no click, and they come by themselves in great number. | beschrieben |
| Separate(StringBuilder) | = text.Length == 0 ? text : text.Append(" \| ") | abgeleitet |
| SourceCommit() | Returns the commit the plugin was built from, taken from the assembly metadata, or "unknown" when it is not there. | beschrieben |
| Stop(string) | Ends the running recording: disables the command hook, removes the listeners, writes the final battlehorn slots, the command count and the reason, and closes the file. Does nothing when none runs. | beschrieben |
| Text(byte\*) | The text a window value points to, read through Dalamud's Dalamud.SafeMemory one page at a time up to its null byte; "unreadable" where a page cannot be read. | 1× bestätigt |
| TryReadValue(AtkValue\*, uint, int, out AtkValue) | Reads one window value through Dalamud.SafeMemory as Values does; false when there are no values, the index lies outside the count, the value cannot be read or its type is none the game knows. | beschrieben |
| UndefinedNote(int) | = undefined == 0 ? string.Empty : $" ({undefined} without a type left out)" | abgeleitet |
| Values(AtkValue\*, uint) | Returns a window's values as one line of numbered entries, read through SafeMemory so a bad pointer cannot crash the game. Values without a type are only counted, and the text ends at the first one that is unreadable or of an unknown type. | beschrieben |
| Version() | = typeof(BestiaryTrace).Assembly.GetName().Version?.ToString() ?? "unknown" | abgeleitet |
| Write(string) | Appends a line to the open log; does nothing without one. If writing fails, it logs a warning and closes the file for the rest of the recording. | beschrieben |

## BestiaryTrace.ExecuteCommandDelegate

GameMain.ExecuteCommand is the client's general server command. Whether a horn assignment goes through it decides whether RSR could set the horns directly, as BOCCHI sets the phantom job with ChangeSupportJob (A505). The hook is created on the first open of the Bestiary, enabled only while it is open, and passes every call on unchanged. (1× bestätigt)

[BestiaryTrace.cs](../../RotationSolver/Engine/Helpers/BestiaryTrace.cs)

## BossModActions

Concept 13, "Flächenanzeige: eine richtige Anzeige je Wirken" (A1479): the actions the running BossMod module knows. A module lists every action of its fight in an enum AID of its own namespace; what it lists without drawing it has judged - an ally's attack, a movement, a cast without damage. BossMod's interface does not hand the list out, so it is read once per module from the loaded assembly. (1× bestätigt)

[BossModActions.cs](../../RotationSolver/Engine/Helpers/BossModActions.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Knows(uint) | Whether the running module lists the action; null when no module runs or its list is not readable. | 1× bestätigt |
| Read(string) | Returns the action ids of the AID enum in the given BossMod module type's namespace, taken from the loaded assembly last in order that has the type; null when the type or a uint enum of that name is missing or reading throws. | beschrieben |

## BossModMove

Concept 03, "Tödlicher Zähler" (A990): what RSR's moves through BossMod share - the move into a positional's side ( PositionalMove) and the move to end a death counter ( DeathCounterMove). (1× bestätigt)

[BossModMove.Ai.cs](../../RotationSolver/Engine/Helpers/BossModMove.Ai.cs) · [BossModMove.cs](../../RotationSolver/Engine/Helpers/BossModMove.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AiWalks() | Tells whether BossMod's AI walks the player. | beschrieben |
| Clear(string, string) | Ends RSR's hold on BossMod: gives the AI back where RSR had switched it on for preset, else switches preset off while it is BossMod's active one. | beschrieben |
| ForeignAiRuns | = \_aiHeldFor == null && BMRInfo\_IPCSubscriber.AiIsEnabled?.Invoke() == true | abgeleitet |
| ForeignPreset() | The active BossMod preset when it is not one of RSR's own - the player's, which RSR does not touch - or BossMod's force disable: up to 7.5.8.15 the empty preset ( RotationModuleManager.ForceDisable), from 7.5.8.16 the plan suspension … | 1× bestätigt |
| GiveAiBack() | Switches BossMod's AI off if a move of RSR had taken it, and clears every temporary AI setting RSR had made. | beschrieben |
| MovementPaused | Tells whether movement is paused in BossMod's settings, by the player or another plugin, so its AI would not walk. Asked only of a BossMod without presets; always false for one with presets, paused or not. | beschrieben |
| OwnPresetRuns() | Tells whether the active BossMod preset is one of RSR's. Only asks BossMod while PositionalMove or DeathCounterMove is active, since an enabled AI may put its own preset in place; false otherwise and without BossMod's presets. | beschrieben |
| SetForMove(string, ReadOnlySpan\<(string Name, string Value)\>) | Sets the given BossMod AI settings temporarily under RSR's name and remembers each accepted one for giving back. False when any was refused, which is traced; the accepted ones stay set. | beschrieben |
| TakeAi(string, ReadOnlySpan\<(string Name, string Value)\>, ReadOnlySpan\<(string Name, string Value)\>) | Switches BossMod's AI on for move with these settings; ends the hold of another RSR move first, and for a move that holds it already changes only the settings. | beschrieben |

## BurstClock

Concept 03, "Der Burst des Jobs als Uhr" (A885): when the rotation's own burst begins, read from its asks for the burst medicine - every rotation asks for the tincture in its burst, so the asks are the one job-independent signal of it. For a buff of gap seconds a burst begins with an ask after a gap longer than that: what lasts that long no longer covers the asks before. The cadence is the median gap between two beginnings in the same fight, per job over the session. The asks are kept once, as windows of asks no more than a GCD apart, per fight of this job's session; each clock reads its beginnings from them when an ask opened a new window, so a clock made late misses nothing. (1× bestätigt)

[BurstClock.cs](../../RotationSolver/Engine/Helpers/BurstClock.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| BurstClock(Func\<float\>) | The clock for a buff lasting gap seconds, at least a GCD; read when it recounts. | 1× bestätigt |
| Cadence | The measured cadence of this job's bursts; NaN before two began in one fight this session. | 1× bestätigt |
| Count() | Recounts the beginnings for this clock's gap when a window, fight or job changed since the last count. | 1× bestätigt |
| CountFight(IReadOnlyList\<(float Start, float End)\>, float, out int, out float, out float) | Counts the bursts in one fight's ask windows: the first window and each one that follows a longer pause than the gap. | beschrieben |
| InBurstNow | Whether the rotation asked within the last GCD: its burst runs now. | 1× bestätigt |
| LaterBurstAt | The combat second of this fight's first burst after a gap counted from the pull - the pull counts as an ask, so a first ask later than the gap is one (the tincture's later burst, A780); NaN without one. | 1× bestätigt |
| NoteAsk() | The rotation asks for its burst medicine now, in combat ( UseBurstMedicine). | 1× bestätigt |
| SecondsToNext | Seconds until the next burst is due: the last beginning in this fight plus the cadence. NaN without either, and once the burst is more than a GCD late - it did not come, and nothing should wait for it. | 1× bestätigt |
| StartsThisFight | How many bursts began in this fight. | 1× bestätigt |
| Sync() | A new fight starts from the pull: out of combat, a lower combat time, or another last pull (a short pull can leave the combat time higher than the one seen last, code review A883). Another job starts its history anew. | 1× bestätigt |

## BurstWatch

Cooldowns that stood ready in a fight and did not come (concept 03, "Bereit, aber nicht genutzt", A820). Every job or role action of the running rotation for the current mode with a recast group of its own beside the GCD - abilities and GCDs like Technical Step - counts while a charge of it is ready, the player is in combat and a hostile is in range; defence and movement do not, the damaging leaps do (A960). Each stretch longer than a GCD is added up with the reasons CanUse refused it for ( Refused, fed by ActionTracer.Reject), and one trace line per fight names them. It decides nothing: it shows where a rotation waits on purpose - charges pooled, a window awaited - and where a check holds it. (1× bestätigt)

[BurstWatch.cs](../../RotationSolver/Engine/Helpers/BurstWatch.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Accepted(IBaseAction) | CanUse agreed to action; whether it was taken shows at the end of the choice. | **verlässlich** |
| Chosen(IAction?, IAction?) | The frame's choice is made: an action CanUse agreed to that is neither the next action nor the next GCD was dropped by a check behind it (A1452). | 1× bestätigt |
| Close(Watched, float) | A stretch ends and counts when it outlasted a GCD; the refusals count over all the fight's ready time. | **verlässlich** |
| EndFight() | The fight ended: one line with every action that stood ready longer than a GCD, longest first. | 1× bestätigt |
| Frame() | Once per frame: how long each watched action has stood ready without coming. | 1× bestätigt |
| Rebuild(ICustomRotation?) | Fills the watch list anew for the given rotation with the current job's PvE and PvP actions that have a recast group beside the GCD, leaving out defence, movement without damage and investigating actions; empty for null. | beschrieben |
| Refused(IBaseAction, string) | CanUse refused action for reason (a fixed string): counted while it is ready and waits. | 1× bestätigt |

## BurstWatch.Watched

One watched cooldown with what the current fight gathered on it: seconds ready now and in counted stretches, how often CanUse refused it and why, and how often it was accepted but not taken. (beschrieben)

[BurstWatch.cs](../../RotationSolver/Engine/Helpers/BurstWatch.cs)

## CarnivaleControl

A control effect the Masked Carnivale briefing lists per enemy (the sheet AOZContentBriefingBNpc). (1× bestätigt)

[MaskedCarnivaleHelper.Immunity.cs](../../RotationSolver/Engine/Helpers/MaskedCarnivaleHelper.Immunity.cs)

## CleanseByOthers

Cleanses other players have landed on the party whose status still shows (concept 07, "Reinigung oder Heilung", "Fremde Reinigung zählt", A1644). Esuna has no cast to read ahead, but the status goes only about a second after the effect; in between a cleanse of the player's own would find nothing left to take. (1× bestätigt)

[CleanseByOthers.cs](../../RotationSolver/Engine/Helpers/CleanseByOthers.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Clear() | Forgets every landing: on leaving an area, where nothing of it carries over. | 1× bestätigt |
| Dispellable(IBattleChara) | Counts the statuses on the member that the game marks as dispellable and that still have time left; one that shows no remaining time is not counted. | beschrieben |
| Note(ActionEffectSet) | Notes a cleanse by another player on a party member. The caller leaves out the player's own actions. | 1× bestätigt |
| Pending(IBattleChara) | How many of the statuses on member are about to go to cleanses others landed. A cleanse whose status did not go within a GCD took nothing. | 1× bestätigt |

## CleanseByOthers.Landed

A cleanse of others on one member: when it landed, how many dispellable statuses the member had then and how many of them are awaited to go. (beschrieben)

[CleanseByOthers.cs](../../RotationSolver/Engine/Helpers/CleanseByOthers.cs)

## ConfigurationHelper

Holds fixed tables - the positional of each melee action and the action statuses that count as refused for items and for actions - and maps modifier keys and job categories. (**verlässlich**)

[ConfigurationHelper.cs](../../RotationSolver/Engine/Helpers/ConfigurationHelper.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| DoesJobMatchCategory(ClassJobCategory, Job) | Tells whether a job category includes the job by reading the category's column for it; false for a job the switch does not know. | beschrieben |
| ToVirtual(ConsoleModifiers) | = modifiers switch { ConsoleModifiers.Alt =\> VirtualKey.MENU, ConsoleModifiers.Shift =\> VirtualKey.SHIFT, \_ =\> VirtualKey.CONTROL, } | abgeleitet |

## CrucibleBoard

The Crucible of the Unbroken as the game's sheets and the player's hits show it (concept 21, "Crucible of the Unbroken", stage 1, A548, A549): the enemies of each fight with their weakness and stats, the fight in progress, the weakness each action hits, and how much more a hit on a weakness deals - measured, since no source states it. XBMBattleDetail has one row per fight and a subrow per enemy. EXDSchema (branch latest, 05.11.2026) orders its columns Name, Icon, Action1, Action2, Resist, Strength, Intelligence, PhysResistance, MagResistance, Constitution, Weakness; the built Lumina reads them as Unknown0 to Unknown10 (its named Experimental sheet is marked provisional). The line on entering a board shows a probe. Recognition only: the rules that read it - K2 holding a horn, B3 valuing a Trick, K3 ordering the targets - decide what a figure is worth. (1× bestätigt)

[CrucibleBoard.Elements.cs](../../RotationSolver/Engine/Helpers/CrucibleBoard.Elements.cs) · [CrucibleBoard.Nullified.cs](../../RotationSolver/Engine/Helpers/CrucibleBoard.Nullified.cs) · [CrucibleBoard.Runs.cs](../../RotationSolver/Engine/Helpers/CrucibleBoard.Runs.cs) · [CrucibleBoard.cs](../../RotationSolver/Engine/Helpers/CrucibleBoard.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AbilityUses(List\<(uint Action, float PerSecond, float Recast)\>) | A1026: the player's abilities with a recast that dealt damage in the fights since RSR loaded - each with its uses per second and its recast by the sheet, in seconds -, into into. | 1× bestätigt |
| AddFightHit(float, HitKind, bool, byte) | Appends a hit on the player to the running fight's hits, timed in seconds since the first of them. | beschrieben |
| AddLoad(HitKind, double) | Adds the amount to the running fight's damage load of its kind, physical, magic or other; a negative amount corrects it. | beschrieben |
| AddRunEntry(int) | A1062: an entry of the run; past the room of a run the run is no longer complete, so it is never replayed. | 1× bestätigt |
| Ailments | The dangerous statuses the enemies of the fight in progress inflict, as the sheet lists their two actions (A553): detrimental, and taking control from their target (it cannot act or does not act on its own will) or ending in death by their … | 1× bestätigt |
| AllFights() | K10 shop (A569): every fight the sheets list, for when the board is not known. | 1× bestätigt |
| AspectOf(ECommons.Hooks.ActionEffectTypes.EffectEntry) | A1016: the aspect of a hit, the upper half of its second parameter (A582). | 1× bestätigt |
| AspectShare(byte) | A1016: the share of the player's damage taken that came with aspect; 0 before any. | 1× bestätigt |
| AutoAttacksPerSecond | A1023: the player's auto-attacks per second of fight - his actions the sheet files as auto-attacks. | 1× bestätigt |
| BareShare(FightLoad, uint) | A661: a fight's damage taken back to the player without his gear - his maximum HP, the damage he takes, his physical and magic vulnerability and evasion, as the shop weighs them. | 1× bestätigt |
| BattleLoad(uint) | Returns the heaviest damage the player took in battle (an XBMBattleDetail row) as a share of his maximum HP without his Crucible gear (K10 Campsite): over the runs at or below the team's rank where two or more stand there, else over every … | beschrieben |
| BlockCut | A1016: what a block takes off a hit per (1 + block strength) - measured after ten blocks, else the fallback. | 1× bestätigt |
| BlockShare | A1016: the share of the hits that landed on the player he blocked - measured after ten blocks, else the fallback. | 1× bestätigt |
| BoardsWithRuns() | A1062: the boards with runs kept, for the learned tables. | 1× bestätigt |
| BonusPoints(ScoreBonus) | K15 (A695): the points the board the player is on grants for bonus - XBMContent's BonusPoints, one per XBMScoreBonus row and the sheet's first 33 columns (EXDSchema latest; Lumina's Experimental sheet names them); 0 where the board grants … | 1× bestätigt |
| BonusPoints(uint) | K15 (A699): the points the board the player is on grants for the XBMScoreBonus row bonusRow - by the row, for bonuses RSR finds by their condition (the kin of "a team of only beastkin"). | 1× bestätigt |
| BonusPoints(uint, uint) | K7 (A807): the points board grants for the XBMScoreBonus row bonusRow - for the team window, which names its board in the agent while the player stands on none. | 1× bestätigt |
| ByRankEntries(Dictionary\<uint, int\>) | A729: the values of a store by rank as the learned tables show them - the key of the store it extends, the rank, the value and the runs counted there. | 1× bestätigt |
| CastsInterruptibly(Enemy\[\]) | K4 (A587): whether any of enemies is a kind seen casting interruptibly on a board. | 1× bestätigt |
| CastsInterruptibly(uint) | K4 (A587, A1215): whether battle (an XBMBattleDetail row) is a fight with an interrupt - an enemy kind seen casting interruptibly, or one BossModReborn's module names as the caster on its board. | 1× bestätigt |
| CaughtShare(double, int, HitKind?) | K13 (A668): of the damage of kind (every kind with null) the heaviest fight dealt the player - in this area, else over every board, as Loads -, the largest share that falls within seconds of one of its hits, counting at most hits hits of … | 1× bestätigt |
| ClearNullified() | Empties what the fight gathered for estimating nullified hits, the summary of the last fight included; the Reflect count stays. | beschrieben |
| CloseRunLosses() | A1050 (concept 13, "Stufe 7"): the run before is over - the next one reports its first loss -, so its values by rank are whole: the run's loss, its uses by size and each fight's heaviest use go in as clean readings, one each. | 1× bestätigt |
| CloseRunRecord() | Writes the current Crucible run as lost if it has entries and was not written yet; called when a run ends without its final fight having ended. | beschrieben |
| ContentOf(uint) | K7 (A971): the ContentFinderCondition of the board board (XBMContent row) - BossModReborn's group of its modules; 0 without the row. | 1× bestätigt |
| CostsSafety(Lumina.Excel.Sheets.Status) | A570: detrimental, and by its English effect text it prevents actions, if only sometimes (Paralysis: "sometimes preventing the execution of actions"), or deals damage over time (Poison: "causing damage over time"). | 1× bestätigt |
| CritGainOf(Dictionary\<uint, (double Crit, int Crits, double Plain, int Plains)\>) | A830, A1026: a critical hit's extra damage over a plain one per action, summed weighted by its critical hits. | 1× bestätigt |
| CritPowerPerPoint | A1026: what a point of critical hit power adds to a critical hit's extra damage - the gain with it worn against the gain without, per point worn; NaN before ten critical hits with it are measured. | 1× bestätigt |
| CritsPerSecond | A1022: the player's critical hits per second of fight; 0 before a fight was timed. | 1× bestätigt |
| CritsWithPower | A1026: the critical hits measured with critical hit power worn, for the shop's line. | 1× bestätigt |
| CurrentBoard | K15 (A695): the XBMContent row of the board the player is on - the row whose ContentFinderCondition is the current one; 0 outside the Crucible. | 1× bestätigt |
| DangersOf(uint) | K10 shop, step 4 (A1255): the statuses the fight in XBMBattleDetail row battleRow inflicts that take control from their target or end in death - what neither HP nor mitigation covers. | 1× bestätigt |
| DipLoad(uint) | Returns the deepest battle took the player below its start without his own healing, as a share of his HP without gear (K15): at the ranks the net loss is read at where two or more runs stand there, else over all runs; null before it was … | beschrieben |
| ElementBit(byte) | The bit of an aspect in a set of elements; 0 for one that is none of fire to water. | **verlässlich** |
| ElementName(uint) | = \_elementNames.TryGetValue(element, out var name) ? name : "nothing" | abgeleitet |
| ElementNamed(string) | The XBMElement row whose English name is name, ignoring case; 0 when none is. | 1× bestätigt |
| ElementsOf(uint) | The weakness (XBMElement row) an action hits: once a hit of it was seen in a Crucible fight, what that hit carried (A582); before, by the action sheet - its element (Fire to Water), else its physical attack type (Slashing, Piercing … | 1× bestätigt |
| ElementsOfHit(EffectEntry) | A582: the weakness a hit strikes, by what the hit carries - its aspect (fire to water) in the upper half of the effect entry's second parameter, else its attack type (slashing, piercing, blunt) in the lower -, as rows of XBMElement. | 1× bestätigt |
| ElementsOnSheet(Lumina.Excel.ExcelSheet\<Lumina.Excel.Sheets.XBMBattleDetailAction\>?, ushort, ushort) | The elements of up to two rows of XBMBattleDetailAction (Unknown0 its action, EXDSchema: Action). | **verlässlich** |
| EndFight(bool) | Ends the fight in progress, if any: stores its loads, familiar hits, net loss and dip, after the final fight also the familiars' loss and the run's record, then clears the fight's state. | beschrieben |
| EndStretch() | A570: a campsite, or the board's end, closes the stretch of fights since the last one. | 1× bestätigt |
| Enemies | The enemies of the fight in progress, as the sheet lists them. | 1× bestätigt |
| EnemiesOf(uint) | The enemies the sheet lists for the fight in XBMBattleDetail row battleRow. | 1× bestätigt |
| EnemiesPerFight(uint) | A1022: the enemies the fights of board list, on the mean - each must fall for its fight to end. | 1× bestätigt |
| EnemyName(uint) | Returns the enemy's name as EnemyNames shows it, or "#" and the id when the sheet has no such row. | beschrieben |
| EnemyOf(uint) | The listed enemy of the fight in progress with this name, null when it is not listed. | 1× bestätigt |
| EnemySpaceShare | A1222: the share of the fights between campsites that stood on enemy spaces, which a piece may flee; 0 before the first. | 1× bestätigt |
| EvadesPerSecond | A1023: the hits the player evaded per second of fight; 0 before a fight was timed. | 1× bestätigt |
| FallsMeasured | A1019: what FallsPerFight stands on, for the shop's line. | 1× bestätigt |
| FallSpeedup(uint) | Returns by how much the weakness bonus speeds the fall of an enemy of the fight in progress (K3) - one plus the bonus, before a measurement its start value, times the share of the player's side's damage in this fight that hit its weakness … | beschrieben |
| FallsPerFight | Returns the familiar falls per ended fight since RSR loaded (A1019), a familiar's every fall counted, so two in one fight count twice; measured after ten fights, else the fallback of 8 in 223. | beschrieben |
| FamiliarDamageShares | A586 (concept 21, "K1 über alle Schadensquellen"): the share of familiar damage each source carries - measured over every familiar's hits since RSR loaded once each source has hit, else the shares measured on the first board. | 1× bestätigt |
| FamiliarHitFactor(uint, BeastmasterPet, Func\<BeastmasterPet, float\>) | K16 (A711): how a familiar's measured damage per potency in battle stands against what the estimate expects of it ( expected: the estimate's factor on a familiar's potency there), over the mean of that ratio among the familiars measured … | 1× bestätigt |
| FamiliarLossOf(uint) | K7 team size (A698): the most HP the familiars lost together in one run on board; null before one was measured. | 1× bestätigt |
| FamiliarRunsOf(uint) | A1062: the runs kept for board, newest first; empty before one was written. The list is reused - read it before the next call for the same board after a run is written. | 1× bestätigt |
| FamiliarUseLossesOf(uint, int) | Returns the losses of the familiars' uses on board, largest first, each place the largest seen there (K7 team size): over the runs at or below teamRank where two or more stand there, else over every run; empty before one was measured. | beschrieben |
| FamiliarVitality(BeastmasterPet, int) | K7 (A807): pet's vitality at rank - XBMPetParamGrow's Constitution (Lumina's Unknown4) in the row XBMPet's ParamGrow names (Lumina's Unknown8, the byte 0x19 the game reads), subrow rank - 1, the last subrow above the sheet's ranks; the … | 1× bestätigt |
| Fight | The fight in progress: its XBMBattleDetail row, 0 while none is told. | 1× bestätigt |
| FightEntryHp | The share of the player's HP the fight in progress was entered with; null outside one. | 1× bestätigt |
| FightingRank(int, bool, int) | A729: a familiar's rank as it fights on a board of sync rank sync - its synced rank, at most the sync rank, and that when it stands above it. | 1× bestätigt |
| Fights | = \_fights ??= Read() | abgeleitet |
| FightsOfBoard(uint) | K7 (A563): the fights of a board (XBMContentBattle row = XBMContent row), its final fight first. | 1× bestätigt |
| FightsPerStretch | K10 shop (A570): the mean number of fights between two campsites (or a board's entry and exit); 0 before the first. | 1× bestätigt |
| FightsTimed | A1022: the fights ended and timed since RSR loaded - what the rates below stand on. | 1× bestätigt |
| FinalFightOver | A714: whether the final fight of the run in progress is over - the board is done, nothing after it counts for the run. | 1× bestätigt |
| FinishLoad(bool) | A570: the fight just over joins the loads of its area and of every board. A661: and, without the gear worn, the learned load of this fight, should it be its heaviest. | 1× bestätigt |
| Follow() | Follows the Crucible every frame: on entering a board starts a new run and traces whether the sheets were read; in combat tells which fight is in progress and who is there; out of combat ends the fight and learns from it; off the board … | beschrieben |
| FollowHornScreen() | Follows the pet-party window: while the horn screen (mode 2) is open keeps the battle it names as the upcoming one and tells it to the route; when it opens writes one probe line and reads the team's rank; when the campsite mode opens … | beschrieben |
| FollowKillStacks() | A677: follows the item hits to a kill and the player's kill stacks after it, every frame while the gear is worn. | 1× bestätigt |
| FollowPlayerHp() | A706, A709 (K15): the player's HP when the fight is told, and since then his HP without his own healing - items and his actions, taken off the moment his HP rise by it -, the lowest and the last, for the fight's net loss and deepest dip. | 1× bestätigt |
| HarmsOf(uint) | K8, rule 8 (A570): the statuses the fight in XBMBattleDetail row battleRow inflicts that cost safety: the dangerous ones, and those that prevent actions only sometimes or deal damage over time. | 1× bestätigt |
| HeaviestAt(Dictionary\<uint, int\>, uint, (int Top, int Bottom)) | A729: the heaviest value of \<key\> over the measured ranks of \<ranks\>; null where none holds it. The caller holds the store's gate. | 1× bestätigt |
| HeaviestHits | A1016: the hits of the heaviest fight - in this area, else over every board, as Loads. | 1× bestätigt |
| HitKey(uint, BeastmasterPet, HitSlot) | K16 (A711): the key of a fight's and a familiar's sum in CrucibleFamiliarHits. | 1× bestätigt |
| HitOf(uint) | K16 (A711): the fight, familiar and sum a key of CrucibleFamiliarHits names. | 1× bestätigt |
| HitRankKey(uint, int) | A729: the key of a familiar's hit sum at its rank (CrucibleFamiliarHitsByRank). | 1× bestätigt |
| HitRankOf(uint) | A729: the hit key and the familiar's rank a key of CrucibleFamiliarHitsByRank names. | 1× bestätigt |
| HpPointsPerHp(uint) | A1011 (concept 21, "Gerade der LP-Punkte"): the points one more HP at the end brings on board - the slope of the line through the results kept for it (least squares); null before two results with different HP. | 1× bestätigt |
| IsDangerous(Lumina.Excel.Sheets.Status) | Detrimental, and it takes control from its bearer or its English effect text names death (Doom, Stone Curse). | 1× bestätigt |
| IsFinalBattle(uint) | Whether XBMBattleDetail row battleRow is a board's final fight (A553). | **verlässlich** |
| IsFinalFight | Whether the fight in progress is the board's final one, against its boss: subrow 0 of the board's row in XBMContentBattle (A553). The board's items are lost after the run. | 1× bestätigt |
| IsHere(uint) | Whether an enemy of this name is here now. | 1× bestätigt |
| IsRankValueKey(uint) | A1050: whether a key of a store by rank holds a value, not the runs counted - the revision of the store (concept 13, "Stufe 7") revises only the values. | 1× bestätigt |
| IsToCome(uint) | True while a fight is told and no enemy of this name was seen in it yet - for a name the fight lists: it is still to come. | beschrieben |
| IsUseLossKey(uint, out uint) | Whether a key of CrucibleFamiliarLoss holds a fight's largest loss of a use, and that fight (A710). | 1× bestätigt |
| ItemDamagePerPotency | K8 step 13 (A672): the damage per potency of the player's damage items, measured on their hits in this area without the weakness bonus; null before the first. | 1× bestätigt |
| KindOf(uint) | = AttackTypeKind.IsPhysical(attackType) ? HitKind.Physical : AttackTypeKind.IsMagic(attackType) ? HitKind.Magic : HitKind.Other | abgeleitet |
| KnownRank(BeastmasterPet) | K7 (A799): a familiar's true rank as the last board's result window showed it for this character; 0 unknown. | 1× bestätigt |
| LargestOwnHit | K12 (A1217): the most damage one of the player's hits dealt one enemy in this area (a board), critical and direct hits included; 0 before a hit here. | 1× bestätigt |
| LearnByRank(Dictionary\<uint, int\>, OtherConfiguration.CrucibleRankStore, uint, int, int, bool, bool) | A729: a value at its rank, and a run counted there. | 1× bestätigt |
| LearnedLoad(uint) | Returns the heaviest damage the player was measured to take in this battle, as a share of his maximum HP without Crucible gear, read for the team's rank where that is known; null before it was measured. | beschrieben |
| LearnFamiliarHits() | K16 (A711): each familiar's measured hits of the fight just over into its sums for this fight, over every session. | 1× bestätigt |
| LearnFamiliarLoss() | K7 team size (A698, A703): the run's familiar loss into the board's learned heaviest - the whole under the board's row, each use under the board's row times FamiliarKeyStride plus its rank (largest first), each rank the largest seen. | 1× bestätigt |
| LearnLoad(bool) | Stores the damage of the fight just over as its learned load if it is the heaviest so far, and at the team's rank: taken back to the player without his gear as the shop weighs it, in whole percent rounded up. | beschrieben |
| LearnNetAndDip(bool) | A706, A709 (K15): the fight's net loss (start less end) and its deepest dip below the start, both without his own healing, into the learned heaviest, in whole percent of his HP without gear. | 1× bestätigt |
| LearnUseLoss(uint, uint) | K11 (A710): the loss of a use into the largest learned for the fight it was in. | **verlässlich** |
| LoadLeft() | K8 step 13 (A676): what the fight in progress can still cost the player - its learned load less what it cost him so far, both as a share of his maximum HP without his gear; null while the fight has no learned load, and once it cost him … | 1× bestätigt |
| Loads | K10 shop (A570): the player's load per fight - the mean and the heaviest fight - in this area, else over every board since RSR loaded ( HereOnly false); null before the first fight ended. | **verlässlich** |
| MaxHpSeen(uint) | A672: the most HP an enemy of this name was seen with in the session; 0 before it was hit. | 1× bestätigt |
| MaxRank | K7 (A579): the highest beast rank - the highest board's sync rank (XBMContent's SyncRank, Lumina's Unknown36: 5, 10, 15, 20, 25). A familiar there gains nothing more from a run. | 1× bestätigt |
| MeanFightSeconds | A1022: the mean length of a fight in seconds, from its telling to its end; 0 before the first. | 1× bestätigt |
| MeasuredWeaknessBonus | K1 (A549, A582): the weakness bonus measured in this area - per action and resistance grade that hit both a weakness and an enemy of that grade without it, the mean damage per potency on the weakness against the rest, weighted by the … | 1× bestätigt |
| MeasureTome(Lumina.Excel.Sheets.Action, IBattleChara, EffectEntry, uint, HashSet\<uint\>) | True when this hit came converted by the tome RSR took, in the tome's kind while its action has the other. | beschrieben |
| NamesCaster(string, string) | K4 (A1215): whether \`reason\` names \`name\` as a caster - "\<name\>'s" at the start of a word, in any case. | 1× bestätigt |
| NetLoad(uint) | Returns the most HP the player lost in battle from its start to its end without his own healing, as a share of his HP without gear (K15): over the runs at or below the team's rank where two or more stand there, else over all runs; null … | beschrieben |
| NoteElement(uint, byte) | A hit of the enemy named nameId on the player carried aspect. | 1× bestätigt |
| NoteInterruptibleCasts() | K4 (A587): an enemy of the fight casting a spell the game marks interruptible - its kind is stored once per fight, with a trace line. Called every frame with the frame's hostile list. | 1× bestätigt |
| NoteOutsideBoard() | Notes that RSR has seen the player outside a board since it loaded, so that the next run counts as followed from the board's entry. | beschrieben |
| NoteReflect(IBattleChara, uint, uint, uint) | A1223: a magic hit of amount on player while Reflect stands on him - turned away when it dealt 0 and its action landed with damage in this fight before, landed when it dealt damage; a hit of 0 without such a comparison does not count, as … | 1× bestätigt |
| NoteRunUse(uint) | A1062: a use's loss, in the run's order; a run already written (the final fight over) is written again with it. | 1× bestätigt |
| Nullified(IBattleChara, uint) | Tells whether a hit of attackType on player that dealt 0 was nullified by a status on him: Blink for a physical one, Reflect for a magic one, Excellence for any. Does not check the amount; the caller asks only for a hit of 0. | beschrieben |
| NullifiedEstimate(uint, HitOutcome, HitKind) | Estimates what a nullified hit would have dealt in HP: the mean of this fight's landed hits of the same action and outcome, else of the action, else of the kind; 0 without any. | beschrieben |
| NullifiedNote() | A1221: the part of the trace line "crucible hits:" on the fight just ended. | 1× bestätigt |
| Outcome(bool, bool) | = blocked ? HitOutcome.Blocked : parried ? HitOutcome.Parried : HitOutcome.Plain | abgeleitet |
| PaceBasis | A830: what the team's pace is weighed with - the player's share of the team's damage, the physical part of his own damage and of the familiars', what a critical hit of his adds over a plain one (per action, weighted by its critical hits) … | 1× bestätigt |
| PetRank(AgentXBMPetParty\*, BeastmasterPet) | K7 (A803): a familiar's true rank as the game holds it - the rank above a board's sync too; 0 when the game gives none. | 1× bestätigt |
| PetSpan | K7 (A799): one more than the highest familiar id, so a character's familiars share one block of keys. | 1× bestätigt |
| PlayerCritRate | A1026: the share of the player's own hits that were critical; 0 before one. | **verlässlich** |
| PlayerDamagePerSecond | A1023: the player's own damage per second of fight; 0 before a fight was timed. | 1× bestätigt |
| PresentNow(uint) | A581: whether an enemy named nameId stands in the hostile list now - before a fight is told, at its pull. Read only while the list is built in this frame. | 1× bestätigt |
| RankKey(uint, int, RankSlot) | A729: the key of a value or of its runs at a rank in a store by rank; null where it leaves a uint. | 1× bestätigt |
| RankOf(BeastmasterPet) | A729: a familiar's rank on this board as last read in this run; 0 when not read. | 1× bestätigt |
| RankOwnerKey(BeastmasterPet) | K7 (A799): the key of a familiar's learned rank - the character (another keeps its own) and the familiar; 0 while no character is logged in. | 1× bestätigt |
| RankStep(long, int) | A729: the rank step of a team - the mean of its fighting ranks, rounded down; 0 for none. | 1× bestätigt |
| RanksToRead(Dictionary\<uint, int\>, uint, int) | A729: the ranks to read for a team at \<rank\> - the measured ones at or below it, nearest first, until they count the runs that show a spread; null with fewer, and then the heaviest over all runs holds. | 1× bestätigt |
| Read() | Reads the Crucible's fights and their enemies from the game sheets, and on the way fills the element names, each fight's ailments and harms, each board's fights and the final fights. Returns an empty list when the battle sheet is missing. | beschrieben |
| ReadByRank(Dictionary\<uint, int\>, Dictionary\<uint, int\>, uint, int) | A729: \<key\> of a store read for the team at \<rank\> - by rank where enough runs stand at or below it, else the heaviest over all runs. The caller holds the gate both stores share. | 1× bestätigt |
| ReadTeamRank() | A729: the team's ranks, where the team window shows the board of this run. | 1× bestätigt |
| RecommendedRank(uint) | K7 (A579): the beast rank the game recommends for a board - XBMContent's RecommendedRank (Lumina's Unknown35) as the board screen shows it; 0 when the row is missing. | **verlässlich** |
| RecordCastStopped(uint, uint, uint, uint, uint) | K4 probe (A557): the server stopped the cast of entityId (ActorControl 15). | 1× bestätigt |
| RecordEvaded() | A1023: a hit of an enemy on the player in a fight of the Crucible missed him. Effect handler. | 1× bestätigt |
| RecordFamiliarDamage(Lumina.Excel.Sheets.Action, uint) | Adds a hit of the current familiar to the damage of its source - auto-attack, Trick, Release or other - and, in a Crucible fight, a Trick or Release hit with its sheet potency to that familiar's measure. | beschrieben |
| RecordFamiliarFall() | A1019: a familiar fell in its use. | 1× bestätigt |
| RecordFamiliarLoss(uint) | K7 team size (A698): HP a familiar lost in one use on a board - what it came out with less what it left with, 0 when it fell. Summed per run; once the final fight is over, a later use (the familiar out leaves after the end) still counts. | 1× bestätigt |
| RecordFamiliarRanks(List\<(BeastmasterPet Pet, int Before, int After)\>) | K7 (A799): keeps the true ranks a board's result window shows - each only rising - and writes what changed to the trace. | 1× bestätigt |
| RecordHealed(uint) | K10 shop (A570): the player's own healing on himself in a fight of the Crucible - his actions and items. Effect handler, game thread. | 1× bestätigt |
| RecordHit(Lumina.Excel.Sheets.Action, IBattleChara, EffectEntry, uint, bool) | Records a hit of the player or a familiar on target in a Crucible fight, by the aspect and attack type its effect entry carries: every hit into the damage totals, elements seen, most HP and item measures; into the sums per potency for the … | beschrieben |
| RecordHpPoints(uint, uint, uint) | Keeps what a board's result window gave for the player's HP at the end - the HP and the points they brought, one entry per board and HP - and writes it to the trace (A1011). | beschrieben |
| RecordNullified(uint, bool, bool, byte, uint) | A1221: a hit on the player in a fight of the Crucible that a status on him nullified - into the fight's hits and load with the estimate from the hits landed so far, settled at the fight's end; not into the block share or the block cut … | 1× bestätigt |
| RecordOwnAction(uint, uint, List\<byte\>) | K4 probe (A557): an action of the player's side reached targetId. Effect handler. | 1× bestätigt |
| RecordPlayerDamage(uint, EffectEntry, uint) | Records a hit of the player's own (A830): the largest hit in this area, his damage by physical and magic, hits and critical hits per action, those with critical hit power worn apart, and a use of the action at most once a GCD - after a … | beschrieben |
| RecordPlayerTP(int) | A1026: the player's TP gauge, every frame on the board - a rise in a fight is a gain, or a recovery. | 1× bestätigt |
| RecordRun(bool) | A1062: the run into its slot - on its first write the oldest slot of the board, after that the same one. A won run without a loss counts too: it is the run every team carries. | 1× bestätigt |
| RecordTaken(uint, uint, bool, bool, bool, byte, uint) | K10 shop (A569): a hit of an enemy on the player in a fight of the Crucible, amount damage of an action of attackType (the action sheet's AttackType). Effect handler, game thread. | 1× bestätigt |
| RecordTakenOverTime(uint) | K10 (A722): a tick of damage over time on the player in a fight of the Crucible - the game reports it apart from the hits (ActorControl 0x605), and without it a fight's load left out its poison. | 1× bestätigt |
| RecoveryAmount(float) | A1026: what a recovery gives with accumulation, rounded down as every TP gain. | 1× bestätigt |
| ReflectNote() | Returns the trace text on how many magic hits Reflect turned away since RSR loaded; empty while none was seen under it. | beschrieben |
| ReflectRate | A1223: the share of the magic hits on the player under Reflect that it turned away, as measured since RSR loaded; 0 before the first. Reflect protects by this share only - the logs show it turning none away. | 1× bestätigt |
| RefreshBmrInterrupts() | K4 (A1215): a module that prefers the Soulkin for Soul Crush names its caster in the reason ("Interrupt Demon Piece's Void Paralyze"), else its opponent is the caster ("Interrupt Confound"). | 1× bestätigt |
| Resists(Enemy, Ailment) | K5 (A589): whether enemy resists ailment by its BNpcResist row. Null when the row cannot be read. | 1× bestätigt |
| Resists(uint, Ailment) | K5 (A589): whether the enemy with nameId in the fight in progress resists ailment by the sheet. Null when the fight does not list it: then what the fight teaches (the learned stun immunity) decides alone. | 1× bestätigt |
| Run | The run on a board (A662): counted up each time the player enters one. A new run on the same board is the same area, so what holds for one run - the gear worn, the feed eaten - is kept by run, not by area. | 1× bestätigt |
| RunComplete | A1062: every use of the run kept - followed from the board's entry, no more entries than room. | 1× bestätigt |
| RunFights | K15 (A829): the fights ended in the run on the board - what the tokens between two shops were earned in. | 1× bestätigt |
| RunKey(uint, int, uint) | A1062: the key of a run's field; null where it leaves a uint. | 1× bestätigt |
| RunsForChance | A1062: the fewest runs at a team's rank step or below that give it a chance - the spread threshold (A729). | 1× bestätigt |
| SettledShare(double, float) | A1248: a share measured over the fights since RSR loaded, held against its start value. | 1× bestätigt |
| SettleNullified() | A1221: at the fight's end, each nullified hit with the whole fight's estimate - the load takes the difference, a hit without any estimate leaves the hits. | 1× bestätigt |
| ShareFromStart(double) | K13 (A670): of the damage the heaviest fight dealt the player, the share within seconds of its first hit - what an item set at the start of a fight and standing that long (the Beast Potion Kit) is there for. 1 while no hit was recorded. | 1× bestätigt |
| SheetDanger(uint) | K3 before the first measurement (A549): the larger of the sheet's Strength and Intelligence of an enemy of the fight in progress, 0 when it is not listed. | 1× bestätigt |
| StartRunRecord(uint) | A1062: a new run on a board - called where the run counter moves on. | 1× bestätigt |
| StateAndConditions() | A576: whether RSR was on and which of the game's states that turn it off or end its update were set - RSR turned on at the horn screen did not stay on. | 1× bestätigt |
| StrikesWith(Enemy, byte) | Whether enemy strikes with one of elements, by its actions on the fight sheet or by a hit seen. | 1× bestätigt |
| StrikesWith(uint, byte) | As above, for an enemy of the fight in progress by its name row; no outside a fight on a board. | 1× bestätigt |
| SyncRank(uint) | A729: the sync rank of board (XBMContent's SyncRank, Lumina's Unknown36); 0 when the row is missing. | 1× bestätigt |
| TakeRecovery() | A1026: a gain of a recovery's size and a combo within a GCD of each other - the gain moves to the recoveries. | 1× bestätigt |
| TeamRank | A729: the rank step of the run's team - the mean of its familiars' ranks rounded down, each its synced rank, at most the board's sync rank and that when it stands above it; 0 while the team window did not show the board in this run. | **verlässlich** |
| TeamSize(uint) | K7 (A563): how many familiars a board's team holds - XBMContent's TeamSize (EXDSchema latest: after the 33 bonus points and ContentFinderCondition, Lumina's Unknown34); 0 when the row is missing. | 1× bestätigt |
| Tells(int, bool) | A1535: whether a reading may stand as the first one of a fight. | 1× bestätigt |
| TomeGain(bool) | Returns what a tome of this kind multiplied the damage by on this board (A678) - the mean over converted hits against the same action in its own kind on enemies of the same resistance grade -, null until measured. | beschrieben |
| TomeUsed(bool, float) | A678: RSR took a tome that makes every attack magic (or physical) for seconds. | 1× bestätigt |
| TPGainPerSecond(float) | A1026: the TP the player gains per second of fight with accumulation, each gain rounded down as the game does (+5 % leaves 13 and 15 as they are); recoveries apart. 0 before a fight was timed. | 1× bestätigt |
| TPRecoveryMeasured | A1026: what TPRecoveryRate stands on, for the shop's line. | 1× bestätigt |
| TPRecoveryRate | A1026: the recoveries seen against those the chance worn let expect - measured after five, else the chance as stated. | 1× bestätigt |
| TraceTeamAndField(string) | K11 probe (A556, A561): what the game's agents hold on a board - the team with each familiar's HP and the horns chosen ( AgentXBMPetParty: SelectedPets is the team in screen order with PetCurrentHealth and PetMaxHealth per position … | 1× bestätigt |
| TrueRankOf(AgentXBMPetParty\*, BeastmasterPet) | K7 (A803, A799): a familiar's true rank - the higher of the game's and the last result window's; 0 unknown. | 1× bestätigt |
| Upcoming | A581: the battle the horn screen named last, while no fight is told; 0 otherwise. | 1× bestätigt |
| UpcomingBattle() | K6 (A562): the battle about to start - the first battle entry of the stage list; 0 when it lists none. | 1× bestätigt |
| UseLossIn(uint) | Returns the most HP a use cost a familiar in battle (an XBMBattleDetail row; K11): over the runs at or below the team's rank where two or more stand there, else over every session; null before a use there was measured. | beschrieben |
| UseLossKey(uint) | K11 (A710): the key of a fight's largest loss of a use in CrucibleFamiliarLoss - beyond the boards' rows and their ranked uses. | 1× bestätigt |
| UsesPerSecond(uint\[\]) | A1022: the player's uses of actions per second of fight; 0 before a fight was timed. | 1× bestätigt |
| WasThereAtStart(uint) | Whether an enemy of this name was here when the fight was told. | 1× bestätigt |
| WeaknessBonus | K1 (A549, A582): how much more a hit on a weakness deals on this board - what this board has measured, held against the start value by the pairs behind it (A1250). 0 outside the Crucible before a measurement. | 1× bestätigt |
| WeaknessOf(uint) | The weakness of an enemy of the fight in progress, 0 when none or not in the fight. | 1× bestätigt |
| WeighPace() | Weighs the damage seen since RSR loaded: the player's share of it, the physical share of his and of the familiars' damage, the mean gain of a critical hit and the auto-attack share of the damage taken. | beschrieben |

## CrucibleBoard.Ailment

The statuses BNpcResist states a resistance to, in its order (EXDSchema latest, 05.11.2026: ResistsSlow to ResistsDeath; the built Lumina reads them as Unknown0 to Unknown10). XBMPet's InflictsSlow to InflictsDeath use the same order (concept 21, K5, A589). (1× bestätigt)

[CrucibleBoard.cs](../../RotationSolver/Engine/Helpers/CrucibleBoard.cs)

## CrucibleBoard.Enemy

One enemy of a fight: its name as the game's objects carry it, its weakness, its sheet ratings - strength and intelligence, and its physical and magic resistance grades (A582) -, its row of BNpcResist (K5, A589) and the elements of the actions the sheet names (K5, A1242). (1× bestätigt)

[CrucibleBoard.cs](../../RotationSolver/Engine/Helpers/CrucibleBoard.cs)

## CrucibleBoard.FamiliarRun

A1062: one run of a board as kept - Uses each use's loss in HP in the order of the run, all of them only where Complete. (1× bestätigt)

[CrucibleBoard.Runs.cs](../../RotationSolver/Engine/Helpers/CrucibleBoard.Runs.cs)

## CrucibleBoard.FightLoad

K10 shop (A570): what one fight cost the player - damage by how it meets his defences - and what he healed himself. (1× bestätigt)

[CrucibleBoard.cs](../../RotationSolver/Engine/Helpers/CrucibleBoard.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Damage | All the damage of the fight. | 1× bestätigt |

## CrucibleBoard.Hit

A668: a hit on the player in a fight - seconds since its first hit, damage, kind; A1016: whether he blocked it, and its aspect ( Aspect). (1× bestätigt)

[CrucibleBoard.cs](../../RotationSolver/Engine/Helpers/CrucibleBoard.cs)

## CrucibleBoard.HitKind

A668: how a hit on the player meets his defences, by the attack type of its action. (1× bestätigt)

[CrucibleBoard.cs](../../RotationSolver/Engine/Helpers/CrucibleBoard.cs)

## CrucibleBoard.HitOutcome

A1221: the outcome of a hit - the estimate of a nullified hit reads the hits of its own outcome first. (1× bestätigt)

[CrucibleBoard.Nullified.cs](../../RotationSolver/Engine/Helpers/CrucibleBoard.Nullified.cs)

## CrucibleBoard.HitSlot

K16 (A711): the two sums kept per fight and familiar in CrucibleFamiliarHits. (1× bestätigt)

[CrucibleBoard.cs](../../RotationSolver/Engine/Helpers/CrucibleBoard.cs)

## CrucibleBoard.RankSlot

A729: the two values kept per key and rank in the stores by rank but the hits. (1× bestätigt)

[CrucibleBoard.cs](../../RotationSolver/Engine/Helpers/CrucibleBoard.cs)

## CrucibleBoard.RunField

A1062: the values of one run in CrucibleFamiliarRuns, each at its run's key plus the field. (1× bestätigt)

[CrucibleBoard.Runs.cs](../../RotationSolver/Engine/Helpers/CrucibleBoard.Runs.cs)

## CrucibleBoard.RunsRead

A1062: the runs read per board, each held while the store is the same dictionary and nothing was written since - the team window and the learned tables read different boards in the same frame. (**verlässlich**)

[CrucibleBoard.Runs.cs](../../RotationSolver/Engine/Helpers/CrucibleBoard.Runs.cs)

## CrucibleBoard.ScoreBonus

K15 (A695): rows of XBMScoreBonus that RSR's rules read; the row is also the index into XBMContent's BonusPoints. (1× bestätigt)

[CrucibleBoard.cs](../../RotationSolver/Engine/Helpers/CrucibleBoard.cs)

## CrucibleBoard.Sums

Holds the sums of damage per potency of the player's and his familiars' hits, with their number, kept apart for hits on the enemy's weakness and on anything else; one such record per action and resistance grade in this area. (beschrieben)

[CrucibleBoard.cs](../../RotationSolver/Engine/Helpers/CrucibleBoard.cs)

## CrucibleRoute

K14 of the Crucible (concept 21, "K14 – Endkampf vorbereiten", A631): a board's spaces and the ways between them, from the sheets, and where the run stands on them - the game keeps no current space anywhere a plugin reads: the horn screen names the battle, a campsite, shop or treasure opens its window, and the ground tells which of several spaces that fit it is. The sheets carry no column names (EXDSchema has no XBM schemas); they are read raw as Daedalus c4a788f reads them, checked by its author against the client (31.10.2026) and two board layouts of the wiki: XBMContentStageEvent per board a subrow per space with column 0 the move, 1 the kind, 2 an index (a battle's XBMContentBattle subrow, a random space's XBMContentRandomStageEvent subrow); XBMContentStageEventMap the drawn board, rows of kind above 1 a way from one space to the next; XBMRandomStageEvent what a random space can turn out to be (kind, index). (1× bestätigt)

[CrucibleRoute.Ground.cs](../../RotationSolver/Engine/Helpers/CrucibleRoute.Ground.cs) · [CrucibleRoute.cs](../../RotationSolver/Engine/Helpers/CrucibleRoute.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AsNeed(Func\<uint, float?\>) | A load that only adds up: what a battle takes for good is also the most it takes at any moment. | 1× bestätigt |
| BattlesAhead() | The battles (XBMBattleDetail rows) still reachable on the board's ways after the last battle, what a random space can become included, the boss's too (concept 21, K11, "Der einzige Unterbrecher für einen späteren Kampf", A643). | **verlässlich** |
| Boards | = \_boards ??= Read() | abgeleitet |
| CampsiteAfterAnotherBattle() | Whether a campsite - or a random space that can become one - can still come after another battle, from the last battle on. | 1× bestätigt |
| CampsiteAfterShop() | Returns whether a shop can be reached from the last battle without passing another battle and a campsite - or a random space that can become one - lies anywhere on the ways after it, also behind later battles: what is fed at that shop may … | beschrieben |
| CampsiteAhead() | K14 (A662): whether a campsite - or a random space that can become one - can still come before the final fight from where the run stands; the space it stands on counts while it is not done. | 1× bestätigt |
| CampsiteLimit() | Returns how many familiars may rest at the campsite of this stretch: the fewest any campsite reached from the last battle without passing another allows (XBMContentCamp). | beschrieben |
| CampsiteReachable(Board, int) | True when a campsite, or a random space that can become one, lies on any way onward from the given space; the space itself is not asked. | beschrieben |
| CampsitesAhead() | K13 (A669): the fewest campsites on any way from where the run stands to the final fight - the campsites every way passes; the space it stands on counts while it is not done, a random space that can become one does not. | 1× bestätigt |
| CanBe(Node, Space) | = node.Kind == kind \|\| (node.Kind == Space.Random && node.Options.Exists(o =\> o.Kind == kind)) | abgeleitet |
| CheckGround(Board, int, Space) | A window of kind opened, and of the spaces ahead only space fits it: a ground that puts the player on one that cannot be of that kind contradicts the game and is not read again for this board. | 1× bestätigt |
| Current | The space RSR follows the run on: the last battle, or a campsite, shop or treasure opened after it; -1 unknown. | 1× bestätigt |
| CurrentDone | Whether the space RSR follows the run on is done: a campsite, shop or treasure as soon as its window opened, a battle once a fight ran and ended after its horn screen named it (concept 21, K10 "Weg", "Wann"; A656). | 1× bestätigt |
| EnemyBattlesAhead() | K13 (A671): the battles of the enemy spaces - the ones a player may flee - on the shortest way from where the run stands to the final fight, as FightsAhead takes it; the space it stands on counts while it is not done. | 1× bestätigt |
| FightsAhead() | The fights on the shortest way from where the run stands to the final fight, the final fight included (concept 21, K13, A656): normal ones (an enemy, a random space that can be a battle) and heavy ones (elite, boss). | 1× bestätigt |
| FirstAhead(Board, int, Func\<Node, bool\>) | A715: on every way on from \`from\`, the first space that \`wanted\` holds for; empty for none. A fixed fight ends a way: the run cannot have passed it unnoticed. | 1× bestätigt |
| Fit(Board, List\<Vector2\>) | Every space but the start on its point - its column's x and its row's z -, each point taken once; null when they do not fit. | 1× bestätigt |
| Ground(uint, Board) | Returns the spaces' places on the ground for the board, read once and kept until another board is asked; points are null when the ground could not be read or was dropped as contradicting the game. | beschrieben |
| GroundKnown | Whether the ground tells where the player stands on the board of this run. | 1× bestätigt |
| HoldsBattle(Node, uint) | A715: whether a space holds this battle - its own, or one a random space can become (the sheets list those only as the random space's option). | 1× bestätigt |
| IsHeavyBattle(uint) | K10 (A1214): whether battle (an XBMBattleDetail row) is an elite or a final fight on any board - a space the board sheet files as elite or boss, or an elite a random space can become. | 1× bestätigt |
| LastBattle | The board and space of the last battle the horn screen named in this run; board 0 before the first. | 1× bestätigt |
| LastBattleOnEnemySpace | A1222: whether the last battle the horn screen named stands on an enemy space - the only kind a piece offering escape works on (not elite or boss spaces; a random space that became a battle is not proven to); false while unknown. | 1× bestätigt |
| Map | The spaces of the board the run is on, the ways between them and where each is drawn; null while none is known. | 1× bestätigt |
| MostAhead(Func\<uint, bool\>) | K15 (A829, review A830): on the way from the last battle that holds the most of them, how many battles counts - a random space once when one of the battles it can become counts. Null while no battle is known or the ways were not read. | 1× bestätigt |
| NoteBattle(uint) | The horn screen named battleDetail (an XBMBattleDetail row): the space it stands on - one with that battle, or a random space that can become it (A715); the first such space on the ways on from where the run stands, else the first on any … | 1× bestätigt |
| NoteCombat(bool) | Every frame on a board: a fight that ends after the horn screen named the battle finishes its space. | 1× bestätigt |
| NoteSpace(Space, bool) | A window of kind shows (campsite, shop, treasure; opened: it was not there the frame before): the run stands on the space ahead that is of that kind or, a random space, can become it - the first such space on the ways on, over spaces whose … | 1× bestätigt |
| Reach(Vector2?\[\]) | Returns half the smallest distance between two placed spaces in yalms, within which the player counts as standing on one; half of float.MaxValue with fewer than two. | beschrieben |
| Read() | Builds every Crucible board from the raw game sheets: its spaces, what random ones can become, the ways between them, their grid places and the rest counts of its campsites. On an error it traces it and returns the boards read so far. | beschrieben |
| ReadGround(uint, Board) | Reads the spaces' places from the current zone's planmap.lgb - the pop ranges in its route layers - and matches them to the board's grid. Returns no points when the file is missing, they do not fit or reading fails. | beschrieben |
| Reset() | Forgets the run: on entering or leaving a board. | 1× bestätigt |
| StandingOn() | The space of the run's board the player stands on by the ground; -1 between spaces, in an arena or while the ground is unknown. | 1× bestätigt |
| Steps(List\<float\>, int) | The values in \`count\` groups, ascending, cut at the widest gaps: the points of one row stand on nearly one line. Null with too few values, or where a group would be wider than the gap that ends it. | 1× bestätigt |
| StretchEnds(Node) | The stretch from the last battle ends at a space that may be a fight or the boss. | 1× bestätigt |
| TryStart(out Board, out int) | Gives the board and the space of the last battle, from which the ways onward are walked. False with an empty board when no battle was placed yet. | beschrieben |
| Walk(Board, int, Func\<int, Node, Visit\>) | A739: the one breadth-first search over the ways on from \`from\` (its own space not included), each space once; \`visit\` says per space whether the search goes past it. It stood in five copies, each with its own conditions. | 1× bestätigt |
| WorstAhead(bool, Func\<uint, float?\>) | K10 Campsite and shop (concept 21, A661): the load of the heaviest way from where the run stands - each battle with load of its XBMBattleDetail row, a random space with its heaviest battle - to the next campsite ( toCampsite; a way without … | 1× bestätigt |
| WorstAhead(int, bool, bool, Func\<uint, float?\>) | As WorstAhead(bool, Func{uint, float?}), from space from of the board the run is on, counting that space itself unless fromDone - for the way window's look ahead. | 1× bestätigt |
| WorstNeedAhead(bool, Func\<uint, (float Through, float Peak)?\>) | K15 (concept 21, A709): what the heaviest way from where the run stands demands at its worst moment - each battle with what it takes for good ( Through) and the most it takes at any moment ( Peak): a battle's peak, or what it takes for … | 1× bestätigt |
| WorstNeedAhead(int, bool, bool, Func\<uint, (float Through, float Peak)?\>) | As WorstNeedAhead(bool, Func{uint, ValueTuple{float, float}?}), from space from of the board, counting that space itself unless fromDone. | 1× bestätigt |

## CrucibleRoute.Board

Camps: how many familiars rest with the player at each campsite of the board (XBMContentCamp, a subrow per campsite index - the index of a campsite space or of a random space's campsite option). Cells: where each space is drawn on the board's grid (column east, row south; -1 where the map draws none). (1× bestätigt)

[CrucibleRoute.cs](../../RotationSolver/Engine/Helpers/CrucibleRoute.cs)

## CrucibleRoute.Node

Describes a space: its move, kind, battle (XBMBattleDetail row), whether it can be a campsite or a battle, the indices into the board's Camps (rest limits) of the campsites it is or can be, and what a random space can become. (beschrieben)

[CrucibleRoute.cs](../../RotationSolver/Engine/Helpers/CrucibleRoute.cs)

## CrucibleRoute.Space

The kinds of space on a Crucible board, numbered as in the game's sheets. (beschrieben)

[CrucibleRoute.cs](../../RotationSolver/Engine/Helpers/CrucibleRoute.cs)

## CrucibleRoute.Visit

What a search over the board does after a space (A739, concept 24, "Eine Suche, austauschbare Bedingungen"). (1× bestätigt)

[CrucibleRoute.cs](../../RotationSolver/Engine/Helpers/CrucibleRoute.cs)

## CrucibleWindowTrace

Writes each window of the Crucible (name begins with "XBM") with its values to DefenseTrace.log at its first setup and refresh in a run, the shop and the team screen before a board at every opening, and clicks on the windows that start a board. Also learns ranks and HP points from the result window and the gear held. (beschrieben)

[CrucibleWindowTrace.cs](../../RotationSolver/Engine/Helpers/CrucibleWindowTrace.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Disable() | Removes the window listeners and the territory handler; what was seen stays in memory. | beschrieben |
| Enable() | Registers the listeners for the Crucible's windows, for input on the windows that may start a board and for territory changes. | beschrieben |
| GearListStart(string) | Returns the index of the first value of the held-gear list in the named Crucible window, or -1 for a window without one. | beschrieben |
| OnTeamWindowEvent(AddonEvent, AddonArgs) | Traces each click or input on the windows that may start a Crucible board, with event type, parameter and node. The duty confirmation counts only after a Crucible window had an event in this territory. | beschrieben |
| OnTerritoryChanged(uint) | \_crucibleEventSeen = false; | abgeleitet |
| OnWindow(AddonEvent, AddonArgs) | Writes the values of each Crucible window to the trace once per run, the shop and the team screen at every opening. Also takes the familiar ranks and HP points from the result window and the held gear from the windows that list it. | beschrieben |
| ReadGearHeld(AtkValue\*, uint, int) | K13 (A808): the gear the window shows held; nothing when the window is not filled yet or a place does not read as the layout says - then what was known stays. | 1× bestätigt |
| ReadResultHpPoints(AtkValue\*, uint) | Hands the player's HP at the end and the points they brought from the result window's values to CrucibleBoard and returns true; false without recording while one is missing, not a number or the HP are 0. | beschrieben |
| ReadResultRanks(AtkValue\*, uint) | Learns each familiar's rank after the run from the result window's values. | beschrieben |

## DeathCounterMove

Lets BossMod walk the player to the cure while a status that kills at zero and healing does not end runs on him: by RSR's own preset or, where BossMod has no presets, its AI; never while the player's own AI walks or another preset is active. Sets AI mode "Positional only" to "Full", unsaved. A second failure stops it for that status in the area. (beschrieben)

[DeathCounterMove.cs](../../RotationSolver/Engine/Helpers/DeathCounterMove.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Acting | RSR acts for a counter: its preset walks the player or it set BossMod's AI to full movement. | 1× bestätigt |
| AreaChanged() | Ends the move and forgets the pending verdict and the statuses that failed or were switched off, so each is tried again in the new area. | beschrieben |
| AwaitsWay(IAction?) | Whether the press of this spell waits for BossMod's answer: cast upon cast leaves no frame without one, and BossMod would never find the way (A1396). Only the press waits, a few frames; the rotation's choice stays. | 1× bestätigt |
| Begin(uint, float) | The counter RSR acts for, kept until it ends: what the verdict is judged against. | 1× bestätigt |
| ClosePreset() | Takes RSR's walk away from BossMod if it is active; the counter stays followed and a lent AI movement mode stays. | beschrieben |
| CountCastFree(IBattleChara?) | Counts the frames since the player last cast, up to the number BossMod needs to answer. When BossMod's way appears only just after a cast has begun, that number grows by one, as long as the wait stays under a GCD. | beschrieben |
| Dispose() | = Stop("RSR unloads") | abgeleitet |
| Failed(uint, string, float) | Notes that a counter ran out while BossMod walked the player; the second failure of the same status switches the move off for it until the area changes. | beschrieben |
| GiveModeBack() | The mode back, unsaved, as RSR gives back BossMod's lock tweaks - only while it still stands on RSR's "Full". | 1× bestätigt |
| HoldsCasts | No spell with a cast time starts now (concept 03, "Tödlicher Zähler", A1396): BossMod has a way to the cure, and a cast would hold the player on it, or he stands for a gaze and walks on right after it. | 1× bestätigt |
| JudgeDue(IBattleChara?) | The counter RSR walked for ended: a death before its verdict is due is a failure, none a cleanse. | 1× bestätigt |
| LendFullMovement(uint, float) | Concept 03, the section on BossMod's AI in "Positional only" mode (A1003): in that mode BossMod's AI only walks to positionals, and while it is on BossMod's own movement module - RSR's preset - does nothing. | 1× bestätigt |
| ModeLent(uint, float) | Notes that BossMod's AI movement mode was changed from positional only to full for this counter, starts acting for it and traces it. The mode itself is set by the caller. | beschrieben |
| Open(uint, float) | Starts the walk to the cure with RSR's own BossMod preset, created on first use, or with BossMod's AI where it has no presets. Does nothing while it runs or after BossMod refused it for this status. | beschrieben |
| OverrideGivenBack(string) | An override another plugin removed or changed meanwhile is no longer RSR's. Since the renamed interface each plugin holds its own: with RSR's gone, the other one counts again without RSR setting it anew (A1593). | 1× bestätigt |
| Running(IBattleChara) | The death counter on the player with the least time left, and that time. | 1× bestätigt |
| SettingGivenBack(string) | Sets BossMod's AI movement mode back to original, unsaved and this one field only, and returns true; returns false and changes nothing when the mode no longer stands on RSR's "Full" or cannot be read. | beschrieben |
| StandsForGaze(float) | Walking turns the player, and BossMod drops its movement only for the gazes it knows: RSR's own preset rests for the lead in which the gaze watch turns him away (A1396). | 1× bestätigt |
| Stop(string) | Ends everything RSR does for the current counter: closes the preset, gives the AI movement mode back and traces the reason. Does nothing when RSR acts for none. | beschrieben |
| TraceWhyNot(string) | Traces why the move does not run, once until the reason changes. | beschrieben |
| Update() | Per frame: follows the death counter on the player, judges the last one, and starts, pauses or ends BossMod's walk to the cure. | beschrieben |

## DeepDungeonCrowd

Decides which enemies stay out of a deep dungeon fight: a sleeping one is spared by RSR's areas and attacked only when no awake enemy is left, whoever slept it, unless it is fought. Follows the player's sleeps, party hits and fought enemies, so one just pressed, just hit or woken is not slept; SleepInterruptWatch learns which kinds can sleep. (beschrieben)

[DeepDungeonCrowd.cs](../../RotationSolver/Engine/Helpers/DeepDungeonCrowd.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AttacksParty(IBattleChara) | Whether enemy attacks the party: its target is the player or a party member. | 1× bestätigt |
| Enabled | Whether the rule may put enemies to sleep here: the option is on, a deep dungeon, not PvP. | 1× bestätigt |
| IsFought(IBattleChara) | True while enemy is fought: a party tank's target or the player's, except one the rule itself chose to sleep or one his own sleep lies on. Always false while the sleep option is off or outside a deep dungeon. | beschrieben |
| IsHeldAsleep(IBattleChara) | Whether enemy sleeps while the option is on in a deep dungeon: no area of RSR's may hit it, and it is attacked only when no awake enemy is left. Not one that is fought: slept along, it stays the target and the next attack wakes it (A836). | 1× bestätigt |
| IsPending(IBattleChara) | Whether a sleep was just pressed on enemy and its status cannot show yet, or the player casts one on it now (A1032: by hand or queued, a cast RSR's press did not record). | 1× bestätigt |
| JudgeSleeps() | Concept 23, "Selbstkontrolle des Schlafs" (G7, A994): each enemy a sleep of RSR's landed on, once its sleep ends. | 1× bestätigt |
| KeepsOut(IBattleChara) | Whether, in a deep dungeon fight with "Deep dungeons: damage doesn't pull new enemies" on, enemy is not fighting yet and so no new target; traced once per enemy and floor. | 1× bestätigt |
| NewFloor() | Each floor is its own territory; what was traced on the last one is let go. | 1× bestätigt |
| NoteChosen(IBattleChara, IBaseAction, string) | Remembers enemy as the one the rule chose sleep for, so that targeting it for the sleep does not count as fighting it; traced once per enemy chosen in a row. | beschrieben |
| NoteOwnSleeps(List\<IBattleChara\>) | A1032: each enemy a sleep of the player's lies on - a sleep that appeared since the last frame or grew longer (a renewal) landed: traced, held for G7, and the pending press on it ends. Once a frame from Update. | 1× bestätigt |
| NoteSleepCast(IPlayerCharacter) | Concept 23, "Nachsteuerung": a sleep the player casts holds its enemy as pressed until one GCD after the cast ends, the time its status needs to show, so the next GCD does not choose that enemy again. | 1× bestätigt |
| NotToSleep(IBattleChara) | G7 (A994): whether enemy is not to be put to sleep - a party member hit it within the last GCD length (the beat in which a tank's areas hit the same enemies again; its next hit would wake it), or a sleep of RSR's on it broke before its … | 1× bestätigt |
| ObservePartyHit(ECommons.Hooks.ActionEffectTypes.ActionEffectSet, ulong) | A party member's action hit enemies with damage (every set, from any source, before the Watcher's filters): when, per enemy. | 1× bestätigt |
| PartyInDanger() | Whether a party member is in the heal chain's critical class: a heal that also deals damage does not wait then. | 1× bestätigt |
| RecordPress(uint, ulong, float) | A sleep was pressed on targetId through RSR - by the rule, by the stop of a cast or as a press of the player's that RSR intercepted (one the game carries out without RSR: NoteSleepCast): held as pending for its cast time and one GCD, the … | 1× bestätigt |
| TakesDamageOverTime(IBattleChara) | Whether enemy carries damage over time from anyone: its next tick would wake it. | 1× bestätigt |
| TraceWait(uint, IBattleChara) | A heal or attack of actionId waits because it would reach enemy, not fighting yet. Traced once per action, enemy and floor. | 1× bestätigt |
| Update(List\<IBattleChara\>) | Notes, once a frame before the lists are built, who belongs to the party and which enemies are fought: every party tank's target and the player's, except one the rule chose to sleep or one asleep by him. | beschrieben |

## DeepDungeonPomanders

A625 (concept 23, "Tiefe Gewölbe: Pomander"): alone in a deep dungeon, the pomanders that guard against a hit or stave off a death, for every job. Against a boss Steel, Strength and Haste - before the pull once it stands in sight, so the lock of each use costs no GCD; in combat the critical class takes Raising, then Witching on an attacker in its radius. Never in a party: the dungeon's inventory is shared, and what a party member means to do with it is an assumption. A pomander is recognised by the English tooltip of its DeepDungeonItem row, like a status, so a protomander of the same effect counts the same. Which item a slot holds comes from the DeepDungeon sheet's PomanderSlot column for the dungeon the director names, as BossModReborn reads it; count and the active bit come from the dungeon itself. UsePomander is hooked by BossModReborn, which queues the use and runs it - the two never use the same pomander twice, since its own automation uses pomanders only against overflow. (1× bestätigt)

[DeepDungeonPomanders.cs](../../RotationSolver/Engine/Helpers/DeepDungeonPomanders.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Alone(InstanceContentDeepDungeon\*) | The dungeon's own party record and RSR's party list must both say alone. | 1× bestätigt |
| AttackedWithin(IBattleChara, float) | An enemy that is no boss, fighting, aimed at you and within the radius. | 1× bestätigt |
| BossInSight() | Out of combat: an enemy with a boss icon in the list of enemies (in sight, within its range), the pull still to come. | 1× bestätigt |
| Describe(uint) | Which of the effects an item has, and the radius of its action; -1 for none of them. Read once per item. | **verlässlich** |
| Free(IBattleChara) | No animation lock and no cast: the game takes a pomander or a stone only then. | 1× bestätigt |
| NoteUse() | A pomander or a stone went out. | 1× bestätigt |
| RaisingStands(InstanceContentDeepDungeon\*, Lumina.Excel.Sheets.DeepDungeon) | Raising works on the floor: the next death is caught already. | 1× bestätigt |
| SparesTheNextGcd() | Whether a use now delays the next GCD as little as it can. | 1× bestätigt |
| Use() | Called every frame RSR runs, from the rotation's update. Uses at most one pomander; true while one is used this frame or pending, so the dungeon's stones wait ( DeepDungeonStones). | 1× bestätigt |

## DeepDungeonPomanders.Moment

One of AgainstBoss, BeforeDeath, AgainstAttacker. (abgeleitet)

[DeepDungeonPomanders.cs](../../RotationSolver/Engine/Helpers/DeepDungeonPomanders.cs)

## DeepDungeonStones

A626 (concept 23, "Tiefe Gewölbe: Magicite, Demiklone und Weihrauch"): alone in a deep dungeon, the dungeon's stones - magicite, demiclones, incense - for every job, after the pomanders. In the critical class a stone that kills the floor's enemies and makes the party invulnerable for 10 s, Elder Magicite only when no other is left and no Raising stands (A1328); against a boss Elder Magicite or a demiclone in combat, Barkbalm before the pull once the boss stands in sight. Never Mazeroot, and never in a party. The sheets carry only names and story text; the effects come from the wiki, so a stone is known by its English name. A slot's value names its kind, counted from 1 in the dungeon's MagiciteSlot list, 0 empty; a used stone moves the others up. The list names rows of the sheet DeepDungeonType selects (concept 23, "Welcher Stein auf welchem Platz", A737). A line per floor shows the values and the kind read. (1× bestätigt)

[DeepDungeonStones.cs](../../RotationSolver/Engine/Helpers/DeepDungeonStones.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Copies(InstanceContentDeepDungeon\*, byte) | Counts the stone slots that hold this slot value, which names a kind of stone. | beschrieben |
| KindOf(string) | Returns the index of the first stone kind whose name occurs in the given English stone name, ignoring case; -1 when none does, as for an empty slot. | beschrieben |
| Read(InstanceContentDeepDungeon\*, Lumina.Excel.Sheets.DeepDungeon, int, out string) | The English name of the stone on a slot, or empty: its value counts from 1 in the dungeon's MagiciteSlot list. | 1× bestätigt |
| SheetOf(Lumina.Excel.Sheets.DeepDungeon, int) | A737: the sheet of the list's entry at \<index\>, by DeepDungeonType as EXDSchema switches it - 1 magicite (Heaven-on-High), 2 demiclones (Eureka Orthos) - and for Pilgrim's Traverse (3) as measured. | 1× bestätigt |
| TraceFloor(InstanceContentDeepDungeon\*, string\[\], string\[\]) | Writes one trace line per floor: each slot's value, the stone name read for it and the entry and row of the dungeon's list it was read from - an upload settles the mapping. | beschrieben |
| Use() | Called every frame RSR runs, after the pomanders had none to use. Uses at most one stone. | 1× bestätigt |

## DeepDungeonStones.Purpose

One of Never, Rescue, RescueOffBossFloor, KillBoss, Ally, BossFloor. (abgeleitet)

[DeepDungeonStones.cs](../../RotationSolver/Engine/Helpers/DeepDungeonStones.cs)

## DeepDungeonStones.StoneSheet

A737: the stone sheets a MagiciteSlot list names. (1× bestätigt)

[DeepDungeonStones.cs](../../RotationSolver/Engine/Helpers/DeepDungeonStones.cs)

## DefenseTrace

Keeps RSR's plain-text trace, DefenseTrace.log in the plugin's config folder: why the defensive chain chose an action, with every source standing, the enemy hits on the player, and the lines of many other rules. Kept across loads, each session headed by date, time and commit. Written through one open writer under a lock. (beschrieben)

[DefenseTrace.cs](../../RotationSolver/Engine/Helpers/DefenseTrace.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| BeginPath() | Starts collecting what the defence path about to run refuses; Decision or NothingChosen writes it and ends the collection. | 1× bestätigt |
| ChosenTarget(IAction) | Whom the choice goes to, when that is someone else: the single defence picks a member, and a line without the member left the trace of 18.-22.10.2026 unable to say who got Divine Benison or Aquaveil (A334). | 1× bestätigt |
| CloseQuietly() | Under the lock. | 1× bestätigt |
| Decision(string, IAction?) | The defensive chain chose act on the way named by path. | 1× bestätigt |
| EndPath() | The refusals of the path and the holds standing now, as the tail of its line; ends the collection. | 1× bestätigt |
| EnsureOpen(string) | Opens the file again if this session's trace was started and has no writer any more, and says so in it (A417). | 1× bestätigt |
| Executed(uint, string) | The player's own action id landed. | 1× bestätigt |
| FilePath | The trace file's full path. | 1× bestätigt |
| GameStatus(IAction) | What the game says to the chosen action right now (ActionManager.GetActionStatus, the id of the message it would show, LogMessage sheet): 0 usable, 580 casting, 582 recast. | 1× bestätigt |
| Line(string) | Adds one line with the time of day in front. | 1× bestätigt |
| NoteRefused(IAction, string) | An action the running defence path asked for was refused, with the reason CanUse gave. | 1× bestätigt |
| NothingChosen(string) | The defensive path path was open and chose nothing - every action it asked was refused or none was there to ask. | 1× bestätigt |
| Open() | Opens the trace file for appending, with every line written through at once, and returns the writer; an error reaches the caller. The caller holds the lock. | beschrieben |
| Potion(IAction, bool) | An HP potion goes out, with the path that let it: its own threshold, or the emergency of a tankbuster that reaches the player (A284). | 1× bestätigt |
| Reopen(string) | Under the lock. True when the file is open again. | 1× bestätigt |
| Start(string) | Starts this session's section of the trace, after whatever earlier sessions wrote. | 1× bestätigt |
| Stop(string) | Writes a last line and closes the file. | 1× bestätigt |

## DotOnParty

Enemy damage over time on the party: measured tick by tick, learned per area and status, and how low it alone takes each member before a heal over time laid now would run out (concept 08, "Schaden über Zeit: HoT gegen DoT", A432). The game reports one aggregated tick per target for all its damage over time and one for all its heals over time, and a ground effect's tick apart with its status: ActorControl 0x605 and 0x604, the amount in the second parameter, the ground effect's status in the first (DeathRecap reads them so; cactbot LogGuide, line 24). The amount stands after a barrier - a tick a barrier swallowed whole reads 0 (measured). Before the first tick of a status its strength comes from earlier hits in the same area; a status that states no end of its own counts with the lifetime it was seen to have there, and without one it is left to the heal thresholds. Guessing the rest from the ticks so far was tried in the model and refuted (A431). This class answers what is coming; whether that calls for a heal - threshold, exclusions, Esuna - is the decision's, in CustomRotation. (1× bestätigt)

[DotOnParty.cs](../../RotationSolver/Engine/Helpers/DotOnParty.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AnyDot | Whether any party member carries an enemy damage over time. | 1× bestätigt |
| BearerAlive(uint) | Tells whether the party member with this entity id is alive; false when no party member has the id. | beschrieben |
| BorneByAnother(IBattleChara, uint) | A damage over time another member bears as well is left to the heal over time, not to Esuna (concept 07, "Reinigung oder Heilung", A565) - so it does not count as one Esuna is about to clear. | 1× bestätigt |
| Clear() | Forgets everything followed - on leaving an area or a fight, where nothing of it carries over. | 1× bestätigt |
| Forget\`1(Dictionary\<uint, T\>) | Removes the entries of everyone who is not in the party as last recorded. | **verlässlich** |
| HealingAreaLeft(uint) | How long the healing area ticking on the member entityId still runs, by the status on the one who laid it; 0 when none ticks on him. Concept 07, "Ein laufender HoT senkt die Heilschwellen" (A1521). | 1× bestätigt |
| HealsAnyone(uint, DateTime) | True while the last heal tick of this status on any party member is recent enough that it still counts as ticking. | beschrieben |
| HotNow(uint, DateTime) | What still ticks on him, by the bound a healing area counts by, so one that counts always has its size: the aggregated tick and each ground effect's; 0 where none did. | 1× bestätigt |
| IsEnemyDot(in GameStatus) | An enemy's damage over time: the status says so in its own text, and nobody of the party put it on. | 1× bestätigt |
| JobOf(IBattleChara) | The job of member, for a trace line in place of his name. | 1× bestätigt |
| Learned(uint, uint) | Returns what was learned of a status in an area: the count and strength of its ticks and the count and length of its observed lifetimes, by the current game version once that has measured one; all 0 when unknown. | beschrieben |
| LongestCarried(uint) | Returns the longest remaining time in seconds of this status on any party member; 0 when nobody carries it. | beschrieben |
| OnlyDispellable(IBattleChara) | True when every enemy damage over time on member is one Esuna is about to clear: dispellable, with enough time left, and borne by no other party member - one that is stays with the heal over time. True as well when he carries none. | beschrieben |
| Project(float) | Every living party member whose enemy damage over time is known ahead, with the lowest share of his maximum HP it alone takes him to within hotSeconds - the time of a heal over time laid now -, the heals over time already on him counted … | 1× bestätigt |
| Reading(uint, uint) | Returns the learned reading of a status in an area and creates empty entries for area and status where none is stored, so it writes to the store. Called under the store's gate. | beschrieben |
| RecordDotTick(uint, uint, uint) | A damage-over-time tick on entityId (ActorControl 0x605): the aggregated one with statusId 0. A ground effect's tick, with its status, is left out: it lasts as long as he stands in it, not as long as a status runs. | 1× bestätigt |
| RecordHotTick(uint, uint, uint) | A heal-over-time tick on entityId (ActorControl 0x604): the aggregated one with statusId 0, a ground effect's with its status. | 1× bestätigt |
| StandsOutside(uint, uint) | Whether the healing area statusId heals others and not entityId, who carries its status as the one who laid it. Before its first tick on anyone it is taken to reach him. | 1× bestätigt |
| StillTicks(Tick, DateTime) | Halfway between the next tick being due and the one after it: measured, the next comes after 3.0 s and one left out shows as 6. | 1× bestätigt |
| TraceAreaBegan(DateTime) | The line for a healing area that began to tick, with what is left of it. Nobody in the party carrying it while its tick still counts: the one who laid it belongs to another party. | 1× bestätigt |
| TryDamageAhead(IBattleChara, uint, DateTime, out float, out float, out bool, out float) | The tick he takes, how long it still runs, and each instance's time left with its learned strength (\_parts). | 1× bestätigt |
| TryOnlyInstance(uint, out Instance) | The one enemy damage over time instance on him, false where there are none or more. | 1× bestätigt |
| TryOnlySource(uint, out uint) | Concept 03, "Zielart ohne Tank und Heiler" (A723): the enemy that laid the one enemy damage over time entityId carries - the one an aggregated tick on him belongs to; false for a member with none or several, whose tick cannot be told apart. | 1× bestätigt |
| TryWeighed(IBattleChara, out Weighed) | How member's damage ahead was weighed last, for the trace of a decision. | 1× bestätigt |
| Update() | Follows the enemy damage over time on every party member, once per update after the party list: an instance seen for the first time is noted, and one that stated no end of its own teaches its lifetime when it goes - from its start to the … | 1× bestätigt |

## DotOnParty.Instance

Names one instance of a status: the member, the status and its source - the same status from two enemies is two. (beschrieben)

[DotOnParty.cs](../../RotationSolver/Engine/Helpers/DotOnParty.cs)

## DotOnParty.Seen

What is known of one enemy damage over time on a member: since when and until when it was seen, whether the game states no end for it, the area, and whether its beginning was missed. (beschrieben)

[DotOnParty.cs](../../RotationSolver/Engine/Helpers/DotOnParty.cs)

## DotOnParty.Tick

One damage or heal over time tick: when it came and how many HP it changed. (beschrieben)

[DotOnParty.cs](../../RotationSolver/Engine/Helpers/DotOnParty.cs)

## DotOnParty.Weighed

How one member's damage ahead was weighed, for the trace of a decision. (1× bestätigt)

[DotOnParty.cs](../../RotationSolver/Engine/Helpers/DotOnParty.cs)

## DotPlanner

Decides when a damage or heal over time is due again and whether a due one goes before an area attack, by the ticks a wait would lose and a renewal cuts off; measures per action how long after an own GCD its status stands on the target (about 1.0 s Regen, 1.3 s Dia), since a wrong delay costs ticks. Game thread. (beschrieben)

[DotPlanner.Area.cs](../../RotationSolver/Engine/Helpers/DotPlanner.Area.cs) · [DotPlanner.Arrival.cs](../../RotationSolver/Engine/Helpers/DotPlanner.Arrival.cs) · [DotPlanner.Heal.cs](../../RotationSolver/Engine/Helpers/DotPlanner.Heal.cs) · [DotPlanner.cs](../../RotationSolver/Engine/Helpers/DotPlanner.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Arrival(uint) | The measured time between the action and its status, or the default until the first measurement. | 1× bestätigt |
| BeatsArea(IBaseAction, IBaseAction) | Whether the due damage over time, on the target its own targeting picks, brings more than the area attack would on everything it hits: from three enemies on the area attack takes every GCD, and the damage over time runs out even on a boss … | 1× bestätigt |
| HealDue(IBaseAction, IBattleChara) | Whether the player's heal over time on target is due: waiting one more GCD would lose more ticks than renewing now cuts off. | 1× bestätigt |
| NoteOwnEffect(Action, IGameObject?) | An own action's effect has arrived: when it is a GCD that lays a status on its target, its arrival is measured. | 1× bestätigt |
| OnlyHealWhileMoving(IBaseAction, IBattleChara) | The plan spares a GCD for damage. | 1× bestätigt |
| OwnLeft(IBattleChara, StatusID) | 0 too for a status that shows no time yet, or never will: float.MaxValue is no reading a rise can be measured from, and a time span cannot hold it (A1596). | 1× bestätigt |
| RenewsHealOnTicks(IBaseAction) | Whether action is a GCD that lays a heal over time on one target. The heals over time on the party are asked by the player's own status and stay with the lead of the action's settings. | 1× bestätigt |
| ShouldApply(IBaseAction, IBattleChara) | Decides whether to apply or renew the action's damage over time on the target now: false when it was just applied, when waiting a GCD loses no more, or when it brings less potency than the filler GCDs it replaces before the target dies. | **verlässlich** |
| TicksOn(IBattleChara, float, float) | Counts the ticks that fall on the target between two moments given in seconds from now; a fraction by length when no tick on it has been seen yet, 0 for an empty span. | beschrieben |
| WatchArrival() | Every frame: whether the status laid last stands now. | 1× bestätigt |

## DotPlanner.Applied

The own GCD whose status is on its way: at most one, since the status stands before the next GCD goes. (1× bestätigt)

[DotPlanner.Arrival.cs](../../RotationSolver/Engine/Helpers/DotPlanner.Arrival.cs)

## DotPlanner.Plan

Values one damage over time on one target in potency - ticks, damage-taken bonus and hit - given the running one's time left, the target's expected death and the duration cap. (beschrieben)

[DotPlanner.cs](../../RotationSolver/Engine/Helpers/DotPlanner.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Gain(float) | = \_hit + Value(Math.Max(land, \_expiry), Math.Min(NewExpiry(land), \_death)) | abgeleitet |
| Loss(float) | Returns the potency lost if the effect is renewed at this time, in seconds from now: the gap in which none runs plus the duration cut off by the cap, both only up to the target's death. | beschrieben |
| NewExpiry(float) | = land + Math.Min(Math.Max(\_expiry - land, 0) + \_duration, \_maxDuration) | abgeleitet |
| Plan(ulong, DotEffect, float, float, float) | Fixes the plan's basis: expiry, death and GCD in seconds from now, and the effect's potencies read once. Without a stated tick potency a tick counts as 1, or 0 when the effect only raises the damage taken. | beschrieben |
| Value(float, float) | Returns the potency the running effect deals between two times in seconds from now, from its ticks and its damage-taken bonus; 0 for an empty span. | beschrieben |

## DotTickTracker

Keeps the time of the last damage or heal over time tick per object, from which the fixed 3 s tick clock of each is predicted. (beschrieben)

[DotTickTracker.cs](../../RotationSolver/Engine/Helpers/DotTickTracker.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Clear() | \_lastTicks.Clear(); | abgeleitet |
| CountTicks(ulong, long, long) | Counts the ticks after the first time up to and including the second, both in milliseconds, on the object's tick clock; without a tick seen it returns the span in tick lengths as a fraction, and 0 for an empty span. | beschrieben |
| FloorDiv(long, long) | = (long)Math.Floor((double)value / divisor) | abgeleitet |
| RecordTick(ulong, long) | Stores the time of a tick on the object in milliseconds; once many objects are kept, it first drops those without a tick for minutes. | beschrieben |
| TryGetNextTick(ulong, long, out long) | Predicts the first tick on the object after the given time, in milliseconds; false with 0 when no tick on it was ever seen. | beschrieben |

## DowntimeHold

Concept 03, "K1, erster Schritt – Grundlagen" (A914, A1466, A1468): whether an own damage buff waits for the end of a downtime BossModReborn announces inside its window. Both choices are played to the fall of the target, in real time: the downtime takes no HP, the recasts run on. What counts is the damage the windows meet the target with - the burst goes with the buff - and how long the raid buffs of the others lie over them. The same forecast answers for a player out of reach (A1470): a downtime of the player alone. Game thread. (1× bestätigt)

[DowntimeHold.cs](../../RotationSolver/Engine/Helpers/DowntimeHold.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| After(float, float, float) | = at \>= start && at \< end ? end : at | abgeleitet |
| BurstWaits(float) | Whether the burst a tincture of seconds s is asked for waits for the end of an announced downtime: no own window runs, and one that comes back while the tincture would work waits. Then the tincture waits with it (A1477). | 1× bestätigt |
| DanceNow(IBaseAction, float, float) | The finish of a dance that would come in the downtime waits for the enemy as long as the dance lasts. | 1× bestätigt |
| Fall(float, float, float) | The measured rest counts HP over their loss; the downtime ahead adds its length. | 1× bestätigt |
| HeldFor(IBaseAction) | Seconds until action goes although its recast is over: until the end of the downtime for a buff that waits, else 0. | 1× bestätigt |
| HoldWins(IBaseAction, float, float, float, float, float, bool, out string) | Checks whether the windows' damage is higher when the first waits for the downtime's end than when it goes in back seconds, once its action is ready. | beschrieben |
| IsDance(IBaseAction, out float, out float) | Whether action is the dance whose finish opens a window (A1477): Technical Step, with the seconds the buff of its finish lasts and the recast of the step. | 1× bestätigt |
| LongHeld(IBaseAction) | Whether action, ready, does not come within the next full GCD, because it is a buff that waits for the end of a downtime or an attack that waits with one. | 1× bestätigt |
| NearlyReady(IBaseAction) | = !action.Cooldown.IsCoolingDown \|\| action.Cooldown.RecastTimeRemain \< DataCenter.DefaultGCDTotal | abgeleitet |
| OnTarget(float, float, float, float, float) | Returns the seconds of a span that can hit the target: from now on, before it falls and without the part inside the downtime; 0 when nothing is left. | beschrieben |
| Opens(IBaseAction) | Seconds from the press to the window: 0 for a buff, the steps for a dance. | 1× bestätigt |
| OtherLivingMembers() | Counts the living party members other than the player. | beschrieben |
| StillWaits((IBaseAction Action, float At, float Until)) | A rotation asks for its buff at least once per GCD while it may go; without that answer nothing waits any more. | 1× bestätigt |
| Uses(float, float, float, float, float) | Counts how often an action is used from its first use until the target falls, one recast apart; a use due during the downtime waits for its end. All times in seconds from now. | beschrieben |
| Waits(IBaseAction, float, float, float, float, bool, out string) | Checks whether action, a buff of lasts seconds, waits for the end of the downtime from start to end, and then registers it as held, which HeldFor and LongHeld read. | beschrieben |
| WaitsWithBuff(IBaseAction, float, float) | Checks whether action belongs to the windows of the buff that waits and waits with it: it states damage, is nearly ready, its recast is at least the buff's, it has one charge, and the wait costs it no use before the target falls (true … | beschrieben |
| Worth(float, float, float, float, float, float, float, int, bool) | What the windows from the first use on bring until the target falls, in seconds of the own damage outside them: the buff over the burst bound to it, the same for the others it reaches, the burst itself once per use, and the raid buffs of … | 1× bestätigt |

## DowntimeHold.RaidBuff

One raid buff of another member: its share of the damage, seconds until its next use (negative while it runs), how long it lasts and how often it comes. (1× bestätigt)

[DowntimeHold.cs](../../RotationSolver/Engine/Helpers/DowntimeHold.cs)

## DynamicRotation

Concept 03, "Dynamische Rotation: geht eine Aktion nicht, kommt eine Alternative" (A930), D1: an action the game refused when pressed, with a reason it names for that action and target, is left out of the choice until the game takes it again - asked of the game only for the actions it refused, so nothing is asked per frame otherwise. Without a reason (the game takes it when asked again) nothing is held: a matter of timing, not of the action. (1× bestätigt)

[DynamicRotation.cs](../../RotationSolver/Engine/Helpers/DynamicRotation.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AreaChanged() | Another area: what the game refused here says nothing there. | 1× bestätigt |
| FightEnded() | A fight ended: the next one writes its refusals without a reason again. | 1× bestätigt |
| HeldByEndlessStatus(uint) | Writes a trace line, once per area for each status, that a status without an end that sets LockActions holds every action of the player. It holds nothing itself. | beschrieben |
| PressFailed(IBaseAction) | Asks the game why it refused action on its target: with a reason named, the action is left out for that target until the game takes it; without one only a trace line is written. Does nothing for an action aimed at the ground. | beschrieben |
| ServerRejected(uint, uint) | Writes a trace line, once per area for each action and message, that the server rejected actionId with log message message after the client sent it. The action is not left out of the choice by it. | beschrieben |
| StillRefused(IBaseAction, ulong) | Whether action on targetId is still left out: the game refused it and names a reason still. Once it names none, the action is taken again. | 1× bestätigt |

## EncounterGuard

Concept 03, "Sonderaktionen und Ausnahmen einzelner Kämpfe" (A1486): when the protective duty action of one encounter answers a cast - Heavenly Shield against Agrias and her Sword Knights in the Orbonne Monastery, Vril against Lakshmi. (1× bestätigt)

[EncounterGuard.cs](../../RotationSolver/Engine/Helpers/EncounterGuard.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| EmbraceAhead() | Whether Alluring Embrace is still to come in this fight: announced since it began, and no Vril taken since. | 1× bestätigt |
| HeavenlyShieldTakesAHit() | Whether Heavenly Shield pressed now takes a hit: one of the three casts it blocks lands within a GCD, reaches the player and its caster stands in front of him. Not in front, the shield would cost the GCD and protect nothing. | 1× bestätigt |
| HoldsHeavenlyShield() | Whether the shield is up, or just pressed, for a hit that has not landed: every action breaks it. | 1× bestätigt |
| IsPendingShieldHit(IBattleChara?, IBattleChara) | Divine Ruination hits along the line to each tethered player; the two others hit whoever stands in their circle. | 1× bestätigt |
| JustPressedShield() | True while Heavenly Shield was the last action and its recast has not run out since. | beschrieben |
| ObserveLanding(in ActionEffectSet) | Notes that Alluring Embrace is announced when Jagadishwari lands in Lakshmi's duties, as neither has a cast; EmbraceAhead reads it. Alluring Embrace kills everyone without Vril. Every other packet is ignored. | beschrieben |

## EncounterImmunity

Decides per encounter whether an enemy counts as immune to the player and so should not be attacked, mostly from a table of rules on names, statuses and roles. Many encounters have their own setting that switches them off. (beschrieben)

[EncounterImmunity.cs](../../RotationSolver/Engine/Helpers/EncounterImmunity.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| CellRules() | Builds one rule per cell of M9S: the enemy with that cell's status is immune to a player who is not in the matching cell. | beschrieben |
| GauntletRules() | Builds the rules for the gauntlets of The Unmaking: for each of eight status pairs, a gauntlet is immune when exactly one of the two - gauntlet or player - carries its half of the pair. | beschrieben |
| IsAlive(uint) | True when a hostile target with this name id has HP left. | beschrieben |
| IsColossusRubricatusImmune(IBattleChara) | = Service.Config.ColossusRubricatusImmune && DataCenter.TerritoryID == 1174 && target.NameId == 7887 && target.CastActionId == 14574 | abgeleitet |
| IsDrakeImmune(IBattleChara) | True for a drake in territory 1069 while the one before it in the fixed order is still alive; only with the DrakeImmune setting. | beschrieben |
| IsHanselOrGretelShielded(IBattleChara) | True in territory 966 for an enemy with Strong of Shield unless the player stands in front of it; only with the HanselorGretelShieldedImmune setting. | beschrieben |
| IsImmune(IBattleChara) | True when an active encounter's rule or one of the special cases says that attacking this target does nothing or should not happen now; false without a player. | beschrieben |
| IsJagdDollImmune(IBattleChara) | = Service.Config.TeaJagdDoll && DataCenter.TerritoryID == 887 && target.NameId == 9214 && target.GetEffectiveHpPercent() \< 25f | abgeleitet |
| IsNumberedMobImmune(IBattleChara) | True in a treasure dungeon for a numbered enemy while any living target has a lower number above its head; only with the TreasuredungeonnumberedStrict setting. Enemies without a number are never immune by it. | beschrieben |
| IsSpikedSahaginImmune(IBattleChara) | = Service.Config.CrucibleYmir && DataCenter.IsinThirdBoard && target.NameId == 14571 && target.HasStatus(false, StatusID.ParalyzingSpikes) && IsAlive(14569) | abgeleitet |
| IsTinyMageImmune(IBattleChara) | True in North Horn for an enemy casting Meteor that is more than 5 yalms away and whose cast does not end first, so that the one ending first is attacked; only with the NorthHornTinyMage setting. | beschrieben |
| LogImmune(string, IBattleChara) | Writes to the debug log which encounter made the target count as immune; only with the InDebug setting on. | **verlässlich** |
| Matches(Rule, IBattleChara) | Tests a rule against the target and the player; true only when every part the rule states holds. The statuses count whoever laid them. | beschrieben |

## EncounterImmunity.Encounter

An encounter with its immunity rules and the test for when they apply, by setting and territory; the name is only for the log. (beschrieben)

[EncounterImmunity.cs](../../RotationSolver/Engine/Helpers/EncounterImmunity.cs)

## EncounterImmunity.Rule

One immunity condition: the target's name, statuses it must have or lack, and statuses or roles of the player. Every part given must hold; within a status list any one is enough. (beschrieben)

[EncounterImmunity.cs](../../RotationSolver/Engine/Helpers/EncounterImmunity.cs)

## EnemyDanger

Rates how dangerous each enemy is to the party a second and orders targets by it against HP, for a beastmaster or blue mage without living tank or healer. Rate counts damage dealt and heal gain since the first hit, plus an announced hit; the order counts them over the time the enemy fights, with a GCD of what its kind or the others showed. (beschrieben)

[EnemyDanger.Order.cs](../../RotationSolver/Engine/Helpers/EnemyDanger.Order.cs) · [EnemyDanger.Revive.cs](../../RotationSolver/Engine/Helpers/EnemyDanger.Revive.cs) · [EnemyDanger.Summons.cs](../../RotationSolver/Engine/Helpers/EnemyDanger.Summons.cs) · [EnemyDanger.cs](../../RotationSolver/Engine/Helpers/EnemyDanger.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AddAbsorbed(ulong, uint, bool) | What a barrier took of a hit already recorded, or the whole of one it swallowed ( swallowed), which the game reported as zero (concept 13, "Der geschluckte Teil eines Treffers", A1281). | 1× bestätigt |
| AddSummons(IBattleChara, ref float, ref float) | The danger of every summoned enemy on top of the last starter's; the uncertainties of independent counts add in squares. | 1× bestätigt |
| AnnouncedRate(IBattleChara) | A hit the enemy announces by its cast now: at the player, or reaching him, with the share the learned tables give it - an aimed one under the mitigation still standing when it lands -, over the cast time left (at least a GCD). | beschrieben |
| CanFallBeforeCastEnds(IBattleChara) | Whether the enemy can fall before the cast it runs ends, with every hit on it: only then does striking it prevent the hit it announces (A1391). Yes while no enemy has lost HP measurably. | 1× bestätigt |
| Clear() | Forgets every record: out of combat, or when the lists are cleared. A674: what each enemy with a hit showed stays for its kind, for the enemies of that kind still unmeasured. | 1× bestätigt |
| Compare(IBattleChara, IBattleChara) | Compares for the target selection: the larger priority first; while neither has one, the Crucible sheet's strength over HP where it rates both, else the fewer HP first. | beschrieben |
| Elapsed(Record) | Returns the seconds from the enemy's first hit to now, or to when it was last seen or hit once it is gone from the hostile list, at least a GCD: one hit right now is no rate of its own. | beschrieben |
| End(Record) | A674: an enemy that stood in the hostile list and is gone from it has fallen (or left), and its time ends where it was last seen or hit. | 1× bestätigt |
| EndsSummons(IBattleChara) | = \_lastStarter != 0 && enemy.GameObjectId == \_lastStarter && (\_outlivedIn != DataCenter.TerritoryID \|\| !\_outlived.Contains(enemy.NameId)) | abgeleitet |
| Estimate(IBattleChara, out float, out int) | The mean danger of the other enemies of the fight that have hit, each scaled in the Crucible by the sheet's rating of this enemy over its own where the sheet rates both. | 1× bestätigt |
| Expected(IBattleChara, out float, out int, out bool) | What is expected of an enemy before its own hits tell: its kind's danger in this area, else that of the other enemies of this fight; the number of hits it stands on. False when neither has hit. | 1× bestätigt |
| FollowSummons(List\<IBattleChara\>) | Follows, in a fight in the Crucible only, which enemies stood there from the start and which of them is the last alive; notes the kinds that summoned enemies outlived, whose fall then no longer counts as ending the summons. | beschrieben |
| HasActed(ulong) | Whether source has hit the player, a party member or one of the player's own objects, or healed another enemy, since the records were last cleared (concept 21, K8, "Zeitpunkt im Kampf", A665). | 1× bestätigt |
| Keep(Record) | Adds the enemy's danger per second and its hits to the figures kept for its kind, which hold for one area only; skips one that never hit, has no name or never stood among the hostile targets. | beschrieben |
| KindRate(IBattleChara, out float, out int) | A674: the danger per second of enemies of this kind measured in this area - its other enemies in this fight and those of earlier fights, each until it fell -, and their hits; false when none of the kind has hit. | 1× bestätigt |
| MeasuredRate(IBattleChara, out int) | The part of it that has landed: the enemy's own hits and the heal gain, since the first of them. | 1× bestätigt |
| Nearer(IBattleChara, IBattleChara) | A660 (concept 21, K3): of two equally urgent enemies - the same danger over the same HP, as six alike wisps - the one nearer to the player: the way there is damage lost, and one running at him meets him instead of arriving first. | 1× bestätigt |
| NewRecord(ulong, IBattleChara?) | Starts an enemy's record at the current time and area; its name id is 0 when the enemy is neither given nor found by its id. | beschrieben |
| NoteLead(IBattleChara?) | A line when the enemy the order puts first changes, at most once a GCD. | 1× bestätigt |
| OwnDanger(IBattleChara, out float) | The enemy's own danger per second for the order of the targets, with a hit its fall still prevents, and its relative uncertainty. What it dealt and one GCD of what is expected of it, over the time it fights and that GCD. | **verlässlich** |
| OwnRate(ulong) | Damage per second from the enemy's own hits alone, for the gain of a heal on it. | 1× bestätigt |
| Priority(IBattleChara, out float) | Danger per second over HP, and its relative uncertainty: a count of n hits scatters by 1/sqrt(n); an announced hit is known; with neither there is nothing to rank by. | 1× bestätigt |
| Rate(IBattleChara, out int, out bool) | The enemy's danger to the party per second (HP points): its measured rate, the heal gain over the same time, and a hit it announces now. hits is the number of its measured hits; announced whether an announced hit counts in it. | 1× bestätigt |
| RateSinceEngaged(Record) | The danger per second an enemy shows on average while it fights, at least a GCD. | 1× bestätigt |
| RecordHeal(ulong, IBattleChara, uint) | An enemy healed another enemy for amount HP. | 1× bestätigt |
| RecordHit(ulong, uint) | An enemy's hit on the player or a party member, for amount HP. Effect handler. | 1× bestätigt |
| ReviveNote(IBattleChara) | = CanFallBeforeCastEnds(lead) && ReviveRate(lead) \> 0f ? "; it is raising a fallen enemy and can fall before that" : string.Empty | abgeleitet |
| ReviveRate(IBattleChara) | The damage of the fallen one's second life - its danger per second, measured or its kind's, over the time its full HP take to go down - spread over the cast time left (at least a GCD). | 1× bestätigt |
| Seen(List\<IBattleChara\>) | Takes the hostile targets of this update: starts a record for each one in combat without one, marks those with a record as seen now, and clears all records, kept for their kinds, on a change of area and once nobody fights any more. | beschrieben |
| StartStream(Record) | The first hit or heal of an enemy that already fought without one. | **verlässlich** |
| SumEnemyLoss() | Adds up the HP all hostile targets lose per second, each from its HP over its time to kill; 0 while none has a finite one. | beschrieben |
| SummonsNote(IBattleChara) | Returns the trace text on how many summoned enemies end with this enemy's fall; empty when it is not the one whose fall ends them or no other enemy is there. | beschrieben |

## EnemyDanger.Record

What one enemy did to the party in this fight: damage and hits, healing of other enemies and what it gained them, and the moments its rate per second is counted from. (beschrieben)

[EnemyDanger.cs](../../RotationSolver/Engine/Helpers/EnemyDanger.cs)

## EnemyNames

The names of enemies as a window shows them (concept 24, "Begründungen, die Fenster und Protokoll zugleich tragen", A1354). (1× bestätigt)

[EnemyNames.cs](../../RotationSolver/Engine/Helpers/EnemyNames.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Nominative(string, sbyte) | gender as the German sheet numbers it: 0 masculine, 1 feminine, 2 neuter. | 1× bestätigt |
| Shown(BNpcName) | The name in the client's language. The German sheet leaves its endings to the sentence - "recht\[a\] Klaue", "Gogo \[t\] Mime" - and this is the plain form, the nominative: "rechte Klaue", "Gogo der Mime". Empty without a name. | 1× bestätigt |

## ExceptionTrace

Concept 24, "Ursachen, nicht nur Symptome" (A798): a caught exception prevents only the crash, it treats the symptom, and the cause still has to be found. Every .NET exception that arises in RSR's code - caught later or not - is reported the first time per place and session, in the defence trace and with its stack as an error in the Dalamud log, which shows at every log level. A catch keeps the game alive; this keeps the cause visible. (1× bestätigt)

[ExceptionTrace.cs](../../RotationSolver/Engine/Helpers/ExceptionTrace.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Disable() | Stops reporting exceptions; what was already reported stays known for the session. | beschrieben |
| Enable() | Starts reporting every exception that arises in RSR's code, caught or not, once per place and session; does nothing if it already runs. | beschrieben |
| OnFirstChance(object?, System.Runtime.ExceptionServices.FirstChanceExceptionEventArgs) | Runs on the throwing thread before the stack unwinds, for every exception of the process (all plugins share it): it must never throw, and an exception inside it must not report itself. | 1× bestätigt |

## FacingBound

How a status on the player binds its facing (concept 03, "Blickrichtung halten vor einem Zwangsmarsch", A1007). (1× bestätigt)

[StatusHelper.FacingHold.cs](../../RotationSolver/Engine/Helpers/StatusHelper.FacingHold.cs)

## FacingHold

Concept 03, "Blickrichtung halten vor einem Zwangsmarsch" (A1007): a march order (Forward March, About Face, Left Face, Right Face) moves the player relative to the facing when it runs out, other statuses throw him or fire along it, and during Forced March the facing is the march. An action that turns to its target or moves to it sets that facing at the press, so close before the expiry, and during the march, such an action takes no target. RSR does not turn: the facing stays as the player, BossMod or its AI set it. Holding costs damage, never life; the trace names how far the facing moved from the start of the hold to the expiry. (1× bestätigt)

[FacingHold.cs](../../RotationSolver/Engine/Helpers/FacingHold.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AnswersFor(uint) | Whether the hold answers for a built-in row of "No-casting debuffs": its end reads the facing alone, so only what turns the player waits, not every press (A1413). | 1× bestätigt |
| AreaChanged() | = \_held.Clear() | abgeleitet |
| Carries(IBattleChara, uint) | True when the player still has the status, whatever time is left. | beschrieben |
| Holds(float, float, float) | Whether an action that faces its target, pressed now, would still set the facing a forced march reads: it goes off in startsIn seconds, casts for castTime and the server keeps its facing for keeps seconds after (its lock, A809), and such a … | 1× bestätigt |
| Pending() | Whether any status on the player binds its facing: the positional move, which turns him by walking, gives way. | 1× bestätigt |
| TimeToTurnBack() | Every action that turns the player undoes the facing he took by hand, and he cannot tell which one is the last: one GCD lies between it and the end. BossMod's AI turns him in the next frame and needs none (A1413). | 1× bestätigt |
| Update() | Every frame: notes the facing when a facing-bound status starts holding and, when it ends, how far the facing moved meanwhile - the measure of whether the hold kept it (code.md, "Entscheidung zur Laufzeit"). | 1× bestätigt |

## FacingHold.Hold

The name of a status that binds the player's facing and his rotation in radians when the hold began. (beschrieben)

[FacingHold.cs](../../RotationSolver/Engine/Helpers/FacingHold.cs)

## FallGrounds

Whether the health forecast of a party member has grounds: a single hit is no fall that goes on. Concept 08, "Ein einzelner Treffer ist noch kein Fall" (A1574). Read by ObjectHelper.GetForecastSurvivingShare(IBattleChara, bool), so every heal threshold follows. After one large hit the forecast's correction stands at its limit and reads the hit as a stream that runs on: of the seconds in which it read a member other than a tank under 65 % who stood above it, 8 % came true. It counts with either ground: the falls repeat within the reach of a heal, or one more hit of the largest size a member of his kind took lately would leave him at the threshold of the heal that asks or under it. So only a hit whose like would not bring him to be healed either is left alone. A lower line spares more heals and loses members in the heal model wherever a large hit comes without a cast bar. Learning ( code.md, "Entscheidung zur Laufzeit"): a member whose heal was held is watched for the reach of a heal; dead or near death in it ( ObjectHelper.StandsNearDeath), the forecast counts every fall again in this area, which is the behaviour without the rule. (1× bestätigt)

[FallGrounds.cs](../../RotationSolver/Engine/Helpers/FallGrounds.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AreaChanged() | A new area: what hit elsewhere, and what failed there, does not hold here. | 1× bestätigt |
| Clear() | Forgets the members: out of a party. | 1× bestätigt |
| Count(IBattleChara, bool) | Whether the forecast counts for member. True as well where nothing is measured - enemies, figures outside the party, a member just seen - and after it failed in this area. | 1× bestätigt |
| Kind(IBattleChara) | = member.IsJobCategory(JobRole.Tank) ? 0 : 1 | abgeleitet |
| NoteHeld(IBattleChara, long) | A heal spell held: he stands at or above the single spell threshold and the forecast on every fall reads him under it. Noted where the heal is the player's own to give: on himself, and on the party as a healer. | 1× bestätigt |
| ReachMs | How far a heal looks ahead at most: the rest of a GCD and a full one. | **verlässlich** |
| Sample(List\<IBattleChara\>, long, long) | One health sample of the party, right after DataCenter.RecordedHP took it, every interval ms. | 1× bestätigt |
| Update() | Watches, every frame after the party list, the members whose heal was held: one dead or near death switches the rule off in this area, so every fall counts again; one past his watch time or gone from the party is no longer watched. | beschrieben |

## FallGrounds.Course

The latest health sample of a party member as a 0..1 ratio, with the times in milliseconds of that sample and of his last two drops. (beschrieben)

[FallGrounds.cs](../../RotationSolver/Engine/Helpers/FallGrounds.cs)

## FamiliarAreas

Concept 01, B5 "Flächen treffen nicht das ganze Rudel" (A1260): which share of the other enemies fighting your side an area of the familiar reaches beside its target, measured with every Trick and Tempered Release of this session; and how long its Release takes to come. (1× bestätigt)

[FamiliarAreas.cs](../../RotationSolver/Engine/Helpers/FamiliarAreas.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Observe(ActionEffectSet, ulong) | Counts one action of the player's familiar. Called by the effect handler with every set. | 1× bestätigt |
| Settle(Reach, float) | = (start + reach.Reached) / (1 + reach.Others) | abgeleitet |
| ShareOfOthers(float) | The share of the other enemies an area of radius reaches: its own uses, held against the share of all areas as one more enemy, and that against the whole pack. | 1× bestätigt |

## FamiliarAreas.Reach

Counts over uses of a familiar's area: how many other enemies were in the fight and how many of them it reached. (beschrieben)

[FamiliarAreas.cs](../../RotationSolver/Engine/Helpers/FamiliarAreas.cs)

## FamiliarDot

Concept 01, B7 (A1263): the damage over time on your familiar, read from its last tick - the game reports one aggregated tick per target every three seconds ( DotTickTracker) -, and what it takes until a moment ahead. (1× bestätigt)

[FamiliarDot.cs](../../RotationSolver/Engine/Helpers/FamiliarDot.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Ahead(IBattleChara?, float) | What the ticks take from familiar within seconds, at the size of the last one and for as long as a damage over time still runs on it; 0 before the first tick and once none has come for two tick lengths. | 1× bestätigt |
| Last | The last tick on your familiar: when, and what it took. | 1× bestätigt |
| Record(uint, uint) | An aggregated damage-over-time tick on entityId; kept while it is your familiar. | 1× bestätigt |

## GazeWatch

Gazes that reach the player, whether an action would look into one, and turning away before one lands (concept 03, "Nicht in einen Blick drehen", "Zeitraum und Wegdrehen" and "Umkehrung und Auge zur Laufzeit", A770, A772, A774, A776). An action that needs to face its target turns the player towards it when pressed, and the player keeps that heading; a gaze hits whoever looks at its eye as it lands, an inverted gaze whoever looks away. Every gaze is an eye with a place, a sense and the seconds left, from four sources: casts: the sheet's gaze mark, BossModReborn's lists (GazeActions) and the names of either, the eye at the cast's location as BossModReborn places it, else at the caster; statuses on the player whose text names the enemy to look at or away from (Nymeia's Arcane Attraction); "look" and "no look" markers on the player (the Windurst alliance raid's last boss), the eye at the largest enemies casting; a party member whose status makes them the eye when it expires (Glassy-eyed). It works without BossModReborn running. (**verlässlich**)

[GazeWatch.cs](../../RotationSolver/Engine/Helpers/GazeWatch.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| ActionName(uint) | Returns the action's name in the client's language, kept per id; empty when the sheet has no such row. | beschrieben |
| AddArc(float, float) | Adds the arc from \<start\> to \<end\> (shorter than a full turn) on \[0, 2π), split where it wraps. | 1× bestätigt |
| AddCasts() | Adds each enemy cast that is a gaze and reaches the player to this frame's gazes, with its eye at the cast's place if ground-targeted, else at the caster. Also notes when the bar of every enemy cast ends, gaze or not. | beschrieben |
| AddLandings(float) | A786: a cast gaze whose bar ended stays due, at no seconds left, until its packet (Landed), its caster is gone, or the longest delay measured in this zone plus the lead has passed. | 1× bestätigt |
| AddMargins(IBattleChara, float) | A789: the angle by which the player's and each eye's movement over the last frame, carried over the lead and the zone's longest delay to the packet, can shift a gaze's edge; 0 while both stand. | 1× bestätigt |
| AddMarkers(float) | Adds the gazes of the look and no-look markers on the player: matches each marker to the largest enemies whose cast ends with it, keeps those as its eyes and drops markers past their time. | beschrieben |
| AddMemberEyes(IBattleChara, Texts) | A party member whose status makes them the eye for everyone else when it expires (A776). | **verlässlich** |
| AddPlayerStatuses(IBattleChara, Texts) | A status on the player whose text names the enemy to look at or away from when it expires (A776). | 1× bestätigt |
| AnyPending() | Whether a gaze on the player is due: walking turns the figure (concept 02, A928). | 1× bestätigt |
| AreaTargeted(uint) | True when the sheet marks the action as targeting a place on the ground, kept per id; false for an unknown action. | beschrieben |
| BarEndsAhead(IBattleChara) | How long before it resolves this cast's bar ends: the zone's longest delay from a bar's end to its packet, and before one is measured what the cast itself states - its time on the sheet less the bar the game shows (concept 03, A1320). | 1× bestätigt |
| CastAim(IBattleChara, out float) | The direction of the player's own cast while it still needs it: an oriented spell the game has not taken yet (ResponseSourceSequence, as MovementLock reads it), towards its target or its place. | 1× bestätigt |
| CheckTurnHeld(IBattleChara, float) | Checks whether the facing RSR set last frame was undone, without the player moving, into one that looks into a gaze again; if so, every action that faces waits until that gaze resolves, with one trace line per gaze. | beschrieben |
| Close(int) | Ends the wait of a judged gaze, and with it that RSR turned for it: the enemy's next cast of the same gaze is a new one. | beschrieben |
| CloseAvoided(float) | Marker, status and member gazes RSR acted on: while the gaze is seen its deadline moves on with it; once it is gone, without harm from any enemy within the longest delay measured in this zone plus the lead, it passed (A809, sixth review … | beschrieben |
| CloseWindow(float) | The seconds after a marker, status or member gaze is gone within which its packet may still come: the longest delay measured in this zone plus the lead, else a frame (A809). | 1× bestätigt |
| Describe(Gazer) | Returns the trace text on where a gaze comes from: a cast, a status on the player, a status on a party member or a head marker. The name stays empty when the figure is gone. | beschrieben |
| Difference(float, float) | The signed difference a - b, folded into (-π, π\]. | 1× bestätigt |
| EndFight() | What a fight registered ends with it (A809, seventh review, M2): called where RSR measures the fight's end every frame (ActionUpdater), whether RSR is on or not - after a wipe RSR switches itself off, and an open registration was read as … | 1× bestätigt |
| EnglishName(uint) | Returns the English singular name of an enemy name id, kept per id; empty when the sheet has no such row. | beschrieben |
| EyeNames(List\<IBattleChara\>) | Returns the names of the given figures with the action id each is casting, separated by commas, for the trace. | beschrieben |
| Face(float) | As BossModReborn turns (ActionManagerEx.FaceDirection): the game's own facing call, with "Auto face target" on for the call and set back after it. | 1× bestätigt |
| Find(ulong) | Returns the gaze with this key among those last built (\_gazers) and the casts whose bar ended and that wait for their packet; null when none has it. | beschrieben |
| GazeNamesOfBoth(Lumina.Excel.ExcelSheet\<Lumina.Excel.Sheets.Action\>, HashSet\<string\>) | Inverted names that a normal gaze also carries. | 1× bestätigt |
| Gazers() | Every gaze on the player with its eye and the seconds left, once per frame. | 1× bestätigt |
| Harmed(ActionEffectSet, ulong) | A harmful status on \<targetId\> in the packet - a gaze works through its status (Doom, Stone, Paralysis). | 1× bestätigt |
| Idle() | Each update RSR does not run (A809, eighth review): the gap between two updates, which lengthens the lead, starts anew - after a pause in the fight it was the pause's length. | 1× bestätigt |
| KindOf(uint) | Returns what the action is: BossModReborn's runtime-built gazes first (none), then its inverted and normal lists, the sheet's gaze mark, and, only for an action without a cast mark and a ground area, the name of a gaze or inverted gaze; a … | beschrieben |
| Landed(ActionEffectSet, ulong, uint) | A786: a cast gaze's own packet ends its wait, and RSR writes who it hit and whether they faced the eye as RSR places it - a hit on someone who faced away says the sense or the eye is wrong, before it costs the player. | 1× bestätigt |
| LandsIn() | Seconds until the next gaze on the player lands; float.MaxValue without one (concept 03, A1396). | 1× bestätigt |
| Lead() | The lead before a gaze lands from which RSR holds actions turning into it and turns the player away: the longest delay to the server's answer measured in this zone plus a frame. | 1× bestätigt |
| Learn(Pending, string, bool) | The one rule of learning (A809, concept 03, "Lernen und gestufter Rückfall"), per gaze for the build: nothing learned yet - RSR only holds for it, or leaves it where the packet refutes RSR's eye and sense; only holding - a second hit after … | 1× bestätigt |
| LearnKey(Gazer) | What a failure is learned under: the gaze itself - a cast's row, a marker's kind, a status's id. | 1× bestätigt |
| LearnKey(Origin, uint) | = (ulong)(uint)HashCode.Combine(from, id) | abgeleitet |
| Live(ulong) | The figure behind an id held past its frame, from the object table; null once it is gone (A827, concept 03, "Dritte Invariante"). | 1× bestätigt |
| LookAtText() | Matches a status text that punishes looking at a named enemy when the effect expires - a normal gaze - and captures the enemy's name. | beschrieben |
| LookAwayText() | Matches a status text that punishes looking away from a named enemy when the effect expires - an inverted gaze - and captures the enemy's name. | beschrieben |
| LookMarker() | A head marker's effect: vfx/lockon/eff/\<name\>.avfx; "\_no\_lk\_" is the marker to look away, "\_lk\_" to look at, and "\_\<n\>s\_" its seconds (Lockon 680 and 681, the only two the sheet names so). | 1× bestätigt |
| MeasuredLead() | The longest delay to the server's answer measured in this zone plus the time between two updates; infinite without a measure. Also the lead of the facing hold before a forced march (A1007). | 1× bestätigt |
| MemberEyeText() | Matches the text of a status that makes its bearer send out a petrifying attack in all directions, so the bearer is an eye. | beschrieben |
| MissesWhoLooksAway(uint) | Checks whether a cast of this action misses whoever looks away: one read as a normal gaze, unless RSR leaves that gaze alone in this session - a packet refuted the reading, or it hit a second time while RSR only held actions. | beschrieben |
| NearestNamed(IBattleChara, string) | Finds the living enemy-side figure with this English name, ignoring case, that is nearest to the player; null when none is there. | beschrieben |
| NoteLandingDelay(ulong, uint) | A786: the seconds from a cast's bar end to its packet, the longest in this zone. | 1× bestätigt |
| NoteVfx(VfxNewData) | A visual effect created on a figure (Service.ActorVfxCreateDetour): a "look" or "no look" marker on the player is remembered here, so no frame walks the effect queue (A789). | 1× bestätigt |
| ObserveLanding(ActionEffectSet) | An enemy's effect packet (A783, A786). | beschrieben |
| OthersRefuted(ActionEffectSet, ulong, ulong, uint, string, DateTime, bool, ulong) | A809: for the related cast gazes the packet is not the own packet of, it refutes only where it refutes every one of them that is still seen. | **verlässlich** |
| PrepareFacing(Vector3, float, out bool) | Prepares the facing for an oriented action while a gaze is within the lead: keeps a safe one with the target in the action's cone, else turns to the middle of the cone's widest safe stretch, and switches Auto face target off, returning its … | beschrieben |
| PrepareFacingFor(uint, ulong, Vector3\*, out bool) | Where the game runs an action (ActionManagerEx.UseActionLocation, A786): RSR's own press, the game's queue and the player's own press alike. For an action that faces its target, PrepareFacing; null otherwise. | 1× bestätigt |
| ReadTexts() | Reads the names of gaze casts and the statuses about looking from the English sheets. A name that both a normal and an inverted gaze carry is kept in neither name set, only in the list of all inverted names. | beschrieben |
| Refuted(ActionEffectSet, Gazer, ulong) | A791, A813: whether the packet refutes RSR's eye and sense: others it hit faced the safe way as RSR places it, and none faced into it. Without others hit nothing refutes it. | 1× bestätigt |
| Related(Pending, ulong, uint, string, DateTime) | A809: a packet belongs to a pending gaze when it is the gaze's own cast, a cast of the same name (a helper resolving it), or - for a marker, status or member gaze - any enemy packet from its deadline on, a frame early (sixth review, M4 … | 1× bestätigt |
| RestoreFacing(uint?) | Puts "Auto face target" back after PrepareFacing. | 1× bestätigt |
| SafeFor(float, IBattleChara, float) | True when a player facing this rotation is safe from every gaze that lands within the given seconds, movement margin included. | beschrieben |
| SafeNear(IBattleChara, float, float, float) | Returns the rotation in radians at the middle of the widest safe stretch within the half width around the centre, against every gaze that lands within the given seconds; null when no safe rotation lies there. | beschrieben |
| SafeRotation(IBattleChara, float) | Returns the middle of the widest safe gap among the gazes within lead, which keeps the most room to every eye; null when none is safe, and also when no gaze falls within lead. | beschrieben |
| SecondHit(ulong) | A809: a hit counts as the second only after the first failure's mechanic has resolved - within the longest delay to the packet plus the lead after it, a packet belongs to the same mechanic (#3281 and #3499; two eyes of a marker). | 1× bestätigt |
| StartsIn(bool) | Seconds until the game runs an action pressed now: the rest of the animation lock, for a GCD also the rest of the GCD - pressed earlier, the game queues it (A786). | 1× bestätigt |
| Survived(Pending, string) | Writes the trace line for a gaze RSR acted on that passed without harm: 'avoided' where RSR turned for it, else 'held' - after an earlier failure, with turning off, without a measured lead or with no turn needed. | beschrieben |
| TargetAim(IBattleChara, out float) | The direction of the player's current enemy target, which the next attacks face. | 1× bestätigt |
| Texts\_() | Returns the gaze texts read from the sheets, or null until they are there: the first call starts reading them in the background, and a failed read is only logged here. | beschrieben |
| TurnAway() | Turns a player who faces into a gaze due within the lead: to the middle of the widest safe stretch near the running cast's or the targeted enemy's direction, else of the widest safe gap overall. | beschrieben |
| TurnsIntoGaze(Vector3, float, float, bool, float) | Checks whether an action must wait because of a gaze landing within the lead plus keeps seconds, counted from when it goes off: with turning on, where no safe facing lies within its cone around towards; without it, where it faces into the … | beschrieben |
| Unsafe(float, IBattleChara, Gazer, bool) | Whether facing \<rotation\> looks into \<gazer\>: at its eye for a gaze, away from it for an inverted one. With \<margin\>, the half width grows by the gaze's margin for movement (the player's own facing; not for other members). | 1× bestätigt |
| Watch(Gazer) | A809: a gaze RSR acted on waits for its judgement, whatever its origin and whether it is trusted or only holds - once while it is pending, so a status that comes again in the fight is watched again. | 1× bestätigt |
| Watch(List\<Gazer\>, float) | A783 (concept 03, "Lernen und gestufter Rückfall"): every gaze within the reach when RSR turned, chose a facing or refused an action. | 1× bestätigt |

## GazeWatch.Gazer

What the eye came from, kept as values so a frame builds no text; Describe writes it for the trace. Trusted is false for a gaze that hit despite RSR's facing in this build (A786, A809): it still holds actions over the whole cast, and RSR no longer turns for it - a facing chosen for another gaze still keeps clear of it. Margin (A789) widens the gaze's half width by the angle the player's and the eye's movement makes until it resolves. Who is the id of the figure the gaze comes from, read when the gaze was built (A827): a gaze outlives its frame, and a figure held past it may be gone - every property of it, the id included, then calls through a dead table. (1× bestätigt)

[GazeWatch.cs](../../RotationSolver/Engine/Helpers/GazeWatch.cs)

## GazeWatch.Kind

One of None, Gaze, Inverted. (abgeleitet)

[GazeWatch.cs](../../RotationSolver/Engine/Helpers/GazeWatch.cs)

## GazeWatch.Landing

A786: a cast gaze whose bar ended: the server resolves it about 0.3 s later, so it stays due until its packet. (1× bestätigt)

[GazeWatch.cs](../../RotationSolver/Engine/Helpers/GazeWatch.cs)

## GazeWatch.MarkerWatch

A "look" or "no look" marker and the eyes it was matched to, kept after their cast ends until it resolves (A789). (1× bestätigt)

[GazeWatch.cs](../../RotationSolver/Engine/Helpers/GazeWatch.cs)

## GazeWatch.Origin

One of Cast, PlayerStatus, MemberStatus, Marker. (abgeleitet)

[GazeWatch.cs](../../RotationSolver/Engine/Helpers/GazeWatch.cs)

## GazeWatch.Pending

A783, A786, A809: a gaze RSR acted on, until a packet judges it (Learn). Source and Action name a cast gaze's own cast, whose packet resolves it; Action 0 for a marker, status or member gaze, which any enemy packet from its Due on judges, Due moving on with the gaze while it is seen (CloseAvoided). (1× bestätigt)

[GazeWatch.cs](../../RotationSolver/Engine/Helpers/GazeWatch.cs)

## GazeWatch.Texts

What the English game sheets say about gazes: the names of normal and inverted gaze casts, the statuses on the player that name an enemy to look at or away from, and the statuses that make a party member an eye. (beschrieben)

[GazeWatch.cs](../../RotationSolver/Engine/Helpers/GazeWatch.cs)

## GcdIdleWatch

Follows a stretch in which the GCD stood free in a fight, a hostile was in range, RSR played and the player was not casting, yet no GCD came. After more than a GCD its end writes one trace line: how long, which GCDs were chosen, which CanUse refused and why. IdleSeconds is also read by the dynamic fallback, which then picks a substitute GCD. (beschrieben)

[GcdIdleWatch.cs](../../RotationSolver/Engine/Helpers/GcdIdleWatch.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Close() | Ends the current stretch without a GCD and forgets what was gathered; if it lasted longer than a GCD, a trace line names its length, the GCDs chosen in it and those refused with their reasons. | beschrieben |
| Frame(IBaseAction?) | Adds, once per frame after the rotation chose, the time since the last call to the stretch the GCD stands free, and notes nextGcd, its GCD if any, as chosen; ends the stretch when the GCD is not free any more or more than a GCD passed … | beschrieben |
| IdleSeconds | Seconds the GCD has stood free in a fight without one coming; zero outside such a stretch. | 1× bestätigt |
| Refused(IBaseAction, string) | CanUse refused action for reason: counted while a stall runs. | 1× bestätigt |

## GroupBurstWatch

Observes when the group's raid buffs come, from other members' actions: one that raises the damage dealt on more than two members, or the damage an enemy takes. It comes back after the sheet's recast, a GCD after the measured gap between two uses. Own burst buffs, tinctures and the downtime forecast read it. (beschrieben)

[GroupBurstWatch.Downtime.cs](../../RotationSolver/Engine/Helpers/GroupBurstWatch.Downtime.cs) · [GroupBurstWatch.Own.cs](../../RotationSolver/Engine/Helpers/GroupBurstWatch.Own.cs) · [GroupBurstWatch.cs](../../RotationSolver/Engine/Helpers/GroupBurstWatch.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| ActiveOn(IBattleChara?, IBattleChara?) | Concept 03, K6 (A1078): whether a raid buff another member was seen to set in this fight lies now on player, or - for one that raises the damage an enemy takes - on target. | 1× bestätigt |
| AnySeen | Concept 12 (A974): whether another member has set a raid buff in this fight - the two-minute grid a buff of one's own can fall on. Without one there is no grid, and a buff fired on cooldown falls beside every burst phase. | 1× bestätigt |
| CollectBuffs(List\<DowntimeHold.RaidBuff\>, float, float) | Every raid buff seen in this fight, for the forecast around a downtime that ends in downtimeEnd s (concept 03, "K1, erster Schritt – Grundlagen", A1466). | 1× bestätigt |
| IsMember(ulong) | True when the object id belongs to a party member. | beschrieben |
| LaysRaidBuff(ActionEffectSet, ulong, out uint, out int, out bool) | A raid buff in the effect: laid on an enemy, or on more members than the caster and one other - Standard Finish reaches the dancer and the partner, a card one member. | **verlässlich** |
| NextIn | Returns the seconds until the earliest raid buff of the group observed in this fight comes back, 0 while one is up to a GCD overdue; NaN while none is observed, none has a known recast, or all are more than a GCD overdue. | beschrieben |
| Observe(ActionEffectSet, ulong) | Every action effect: a raid buff of another member of the party, in combat. | 1× bestätigt |
| Sync() | A new fight starts the list anew: a lower combat time or another last pull (as BurstClock). | 1× bestätigt |
| TraceOwn(ActionEffectSet, IBattleChara) | The player's own action: where it lays a raid buff, how much of the same buff of another it goes over (concept 03, "Ein Gruppen-Schadensbuff wartet, bis der laufende ganz abgelaufen ist", A1581). | 1× bestätigt |

## GroupBurstWatch.Use

One raid buff use of another member in this fight: caster, status, action, the combat second it was used, its recast in seconds and whether it lies on an enemy. (beschrieben)

[GroupBurstWatch.cs](../../RotationSolver/Engine/Helpers/GroupBurstWatch.cs)

## HarmfulCast

What an enemy action was seen to do when it landed (concept 08, "Andere schädliche Wirkungen", A995). (**verlässlich**)

[HarmfulCasts.cs](../../RotationSolver/Engine/Helpers/HarmfulCasts.cs)

## HarmfulCasts

The enemy actions whose landing harmed beyond an area on the party: a detrimental status on a member, a beneficial status on an enemy, a heal of one - harm beyond the hit that is worth avoiding where it can be. The action sheet names no status an enemy action lays on its target, so the landing is the only source; the effect handler reports it, and SleepInterruptWatch.IsCastWorthStopping reads it. Over game versions (concept 13, "Stufe 7", A1049): a mark the running version refutes - the action reached where what it was learned for would show at least twice without it, never with it, and more often than it was seen with it before - opens no try any more ( OtherConfiguration.HarmfulCastSightings). Without that a stop that succeeds came back with every cast of an action a patch made harmless; a sleep that does not stop it is locked for the sleep as every other ( SleepInterruptWatch.IsUnstoppable). (1× bestätigt)

[HarmfulCasts.cs](../../RotationSolver/Engine/Helpers/HarmfulCasts.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Learn(Lumina.Excel.Sheets.Action, string, HarmfulCast, uint, HarmfulCast) | A landing of action by sourceName did marks: stored, saved and written to the trace when it adds a mark. | 1× bestätigt |
| LearnedShown(int) | Whether a stored value was learned from shown statuses only (A1001) - the store keeps no other. | 1× bestätigt |
| Of(uint) | Returns the marks of what actionId was seen to do; HarmfulCast.None before its first such landing and also while the running game version refutes what was learned. | beschrieben |
| SeenWithout(uint, string, string, HarmfulCast, string) | A landing of a learned action that did nothing it was learned for (concept 13, "Stufe 7", A1049): a sighting without only where it reached the place of every learned mark - a landing on enemies alone says nothing about a status on members. | 1× bestätigt |

## HeadMarker

The game's target markers in the order of the marking controller's array; the value is the index into it, so Attack6 to Attack8 follow the shapes. (**verlässlich**)

[MarkingHelper.cs](../../RotationSolver/Engine/Helpers/MarkingHelper.cs)

## HealFromOthers

When healing by anyone but the player and his objects last landed on a party member (concept 07, "Einen Heilzauber abbrechen, den andere überflüssig gemacht haben", A545). An action's effect arrives before the health it brings - measured, a Cure's 1.0 s and Storm's Path's 1.5 s before the rise. So a heal is held from its effect until the member's health has risen by it, counted from the lowest health since; that moment is its landing, and a heal reported before a cast began still lands during it. A heal over time arrives as one tick for all of them, without its sources (cactbot LogGuide, line 24): it lands with the tick, and counts as another's while the member carries a heal over time that is not the player's. Natural regeneration - 1 % of maximum HP per server tick in combat, measured in the same log - comes with neither, and the player's own heals and his objects' are never recorded. This answers what landed; whether that ends a heal of the player's is the decision's, in CancelCastUpdater. (1× bestätigt)

[HealFromOthers.cs](../../RotationSolver/Engine/Helpers/HealFromOthers.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| CarriesHealOverTimeOfOthers(IBattleChara, uint, ulong) | True when a heal over time tick on the member can come from someone else: he carries the status - any heal over time for id 0 - from another than the player, or he carries none and only others' copies are in the party. | beschrieben |
| Clear() | Forgets every held and landed heal: at the end of a fight and on a change of area. | 1× bestätigt |
| Follow(IBattleChara) | Follows member's health: a held heal lands once his health has risen by it since its effect. Called wherever party health is read (DataCenter.RefinedHP) and by the rule that asks. | 1× bestätigt |
| Land(ulong, uint) | \_landed\[id\] = (DateTime.UtcNow, LandedTotal(id) + amount); | abgeleitet |
| LandedSince(ulong, DateTime) | Whether healing by another landed on the member id at or after since. | 1× bestätigt |
| LandedTotal(ulong) | Returns the HP healing by another has landed on the member id in this fight, 0 without any; the difference of two readings is what landed between them. | beschrieben |
| OnlyOthersCarry(uint, ulong) | A tick whose status the member himself does not carry - a healing area's, Kardia's: another's while a member carries that status from another and nobody carries the player's. | 1× bestätigt |
| RecordEffect(IBattleChara, uint) | An action of another reported amount of healing on member. Effect handler, game thread. | 1× bestätigt |
| RecordTick(uint, uint, uint) | Records a heal-over-time tick on the party member entityId (ActorControl 0x604): the aggregated one with statusId 0, a ground effect's with its status. | beschrieben |

## HealFromOthers.Held

A heal reported and not yet seen in the health: how much it can add, at most what was missing, the lowest health since its effect, from which its rise is counted, and when it was reported. One that does not show within a GCD was taken by a hit at the same moment; kept, a later rise by another heal would pass for it (A1548). (1× bestätigt)

[HealFromOthers.cs](../../RotationSolver/Engine/Helpers/HealFromOthers.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Lost | = (DateTime.UtcNow - At).TotalSeconds \> DataCenter.DefaultGCDTotal | abgeleitet |

## HealPrediction

Tells whether an awaited heal, the player's or another's, already shows in a target's HP. (beschrieben)

[HealPrediction.cs](../../RotationSolver/Engine/Helpers/HealPrediction.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| HasLanded(uint, uint, ref uint, uint) | True when the target is at full HP or has gained the expected heal, capped at what was missing, since the baseline. Lowers the baseline whenever the current HP is below it. | beschrieben |

## HealReduction

How much of the player's own healing reaches a member who carries a status that lowers HP recovery, measured in play, and whether an area heal is worth anything to him (concept 07, "Heilung, die nur geschwächt ankommt", A544, A1609). The status sheet names some fifty such statuses ("HP recovery is reduced", "Healing effects received are reduced"), most without a figure. Their figure is measured on the player's own area heals: what reached a bearer against the smallest of what the same heal brought, in the same set, to the members carrying none of them. Unmeasured, the full heal is assumed - healing as before. The share never shrinks a deficit: a member healing reaches less needs more of it, not later. It decides whether he counts at all - for the area heal while its strongest brings him more than a tick of natural regeneration ( AreaHealRatio), for a single heal until nothing arrives ( HealingDoesNothing) - and what a heal is worth to him where two are compared. (1× bestätigt)

[HealReduction.cs](../../RotationSolver/Engine/Helpers/HealReduction.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AreaHealRatio(IBattleChara, float) | The health ratio member counts with where the party's need for an area heal is asked: his own, or full where an area heal brings him nothing - no heal target at all, or even the strongest own area heal would bring less than a tick of … | 1× bestätigt |
| BringsNothing(float, IBattleChara) | = \_strongest \> 0 && share \* \_strongest \< member.MaxHp \* NaturalRegenerationTick | abgeleitet |
| BuildReducing() | Collects the ids of all statuses whose English text says the healing received is reduced or nullified, and adds the nullifying ones to their own set as well; empty when the sheet is missing. | beschrieben |
| Factor(IBattleChara) | The share of the player's healing that reaches member: the smallest measured share over the lowering statuses he carries, one when none is measured or he carries none. | 1× bestätigt |
| HealingDoesNothing(IBattleChara) | Whether a heal on member is wasted, so he is no heal target: a status of StatusHelper.HealingIneffectiveStatus, one whose text nullifies healing, or one that lets so little through that even the strongest own heal would bring less than a … | 1× bestätigt |
| LowersHealingReceived() | What a status says of the healing its bearer receives, in one sentence: "HP recovery via healing magic is reduced", "Healing effects received are reduced", "All HP restoration is nullified". | 1× bestätigt |
| NoteArrived(IBattleChara, uint, uint) | What an own heal brought a bearer of exactly one lowering status; with two, it is not known which one lowered it. | 1× bestätigt |
| NullifiesHealingReceived() | Healing nullified outright: "All HP restoration is nullified", "HP recovery is reduced by 100%". Not "HP recovered via most healing actions is nullified" (A1317). | 1× bestätigt |
| RecordOwnHeal(uint, IReadOnlyList\<(ulong Target, uint Amount, bool Critical)\>, bool) | Records the player's own heal on one or several members: the share that reached each bearer of a lowering status against the smallest of the same kind, critical or not, on members without one, into that status's figure. | beschrieben |
| ReducingStatuses | The statuses whose text says HP recovery is lowered or nullified, read once from the status sheet. | 1× bestätigt |
| Trace(uint, float, IBattleChara) | A line when a status is first measured in the session. | 1× bestätigt |

## HealToDefeat

Figures that only single-target healing defeats: friendly battle figures outside the party that the fight brings in to be healed to full - the Reiryu of Shinryu (Unreal), which appear at 1 HP, tether a player each and fly off at the end of their cast unless healed to full first (concept 07, "Heilziele außerhalb der Gruppe", A516). Recognition, per frame after the target lists: a battle figure that is neither a party nor an alliance member, no pet, chocobo or NPC party member, that the game does not let the player attack, alive and below full health - and that carries one of two signs: it was first seen at 1 HP, the least a living figure holds, or it tethers a party member (the tether sits in its own effect list). A heal of the player's that lands for 0 on one that has gained nothing takes that figure out, a second one its kind for this area; a gain seen on one of them later brings the kind back once (A1640). The list is the figures' own: party values, area thresholds and mitigation do not read it. The deadline for non-healers: the remaining time of a cast on a figure; the need, the health the figures still miss; the rate, the health they gained over the time since the healing began - a GCD before the first gain. Behind when the rate does not cover the need within the deadline. Before the first cast there is no deadline and nobody is behind, nor before a GCD has passed since the first gain or, without one, since the cast began (A1608). (1× bestätigt)

[HealToDefeat.cs](../../RotationSolver/Engine/Helpers/HealToDefeat.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| CallsForNonHealer | Whether this player, not a healer, is to help: the option is on, the healers are behind, and he can spare the attack. | 1× bestätigt |
| CallsForPlayer | Whether the player is to heal the figures now: a healer whenever one stands, anyone else when called. | 1× bestätigt |
| EndFiguresGone() | A figure no longer in the table has died - healed to full - or flown off at the end of its cast. Gone after its cast had ended, it was not healed in time. When the last one of a wave is gone, one line says how the wave went. | 1× bestätigt |
| IsFigure(IBattleChara?) | Whether chara is one of the figures standing now. | 1× bestätigt |
| IsFriendlyFigure(IBattleChara) | A battle figure on the party's side that is not in it: no party or alliance member, pet, chocobo or NPC party member, and the game does not let the player attack it. | 1× bestätigt |
| IsNeediest(IBattleChara) | Whether chara is the figure that misses most: the one a last resort - Benediction, the last charge of Essential Dignity - goes to while the healing is behind (A1640). | 1× bestätigt |
| NoteOwnHeals(IReadOnlyDictionary\<ulong, uint\>?) | Records the heals of one own action: a heal on a figure counts for the wave's line, and a heal that lands for 0 on one that has gained nothing since it appeared takes it out, and the second such figure its kind for this area. | 1× bestätigt |
| Observe(IBattleChara, List\<IBattleChara\>) | Adds the character to the list if it is a wounded friendly figure to be healed to full, first recognising it as one that appeared at 1 HP or tethers a party member. One that heals did nothing to is left out. | beschrieben |
| ResetWave() | Clears the counters and verdicts of the current group of figures; the figures themselves and the refused kinds stay. | beschrieben |
| TakesNoHealing(IBattleChara) | Whether heals did nothing to this figure or to two of its kind. A figure among them that gains health after all takes healing: its kind comes back, once per area, since a figure that merely regenerates would cost a wasted heal each time. | 1× bestätigt |
| TetheredMember(IBattleChara) | The party member a tether of the figure's own reaches, or null. | beschrieben |
| Update() | Brings the figures up to date. Called once a frame after the target lists. | 1× bestätigt |
| UpdateDeadline(List\<IBattleChara\>) | Sets the neediest figure and whether the healing so far, in HP per second, will finish all figures before the first of their casts ends: Behind if not, InTime if even with a GCD to spare. | beschrieben |

## HealToDefeat.Figure

One friendly figure outside the party that must be healed to full: name, kind, HP when recognised and last seen, whether it stands this frame and when its cast ends. (beschrieben)

[HealToDefeat.cs](../../RotationSolver/Engine/Helpers/HealToDefeat.cs)

## HitBurst

The most HP one enemy took within one GCD - the shortest heal lead - from the player, or from the player's own objects (the beastmaster's familiar), in this fight; and per enemy kind in this area. Summed over the enemies attacking a holder, it is what the holder loses in a lead when their hits land together (concept 21, K9, "Messung", A1218). A measured rate spreads the hits of several attackers over time, and the largest hit is one attacker's: four enemies hitting 100 every 3 s take 400 in a GCD of 2.5 s when they land together, while the rate gives 333 and the largest hit 100. Recorded by the effect handler and read by the rotation, both on the game thread. (1× bestätigt)

[HitBurst.cs](../../RotationSolver/Engine/Helpers/HitBurst.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Clear() | Forgets the enemies of this fight; the kinds stay for the area. | 1× bestätigt |
| HitsPlayerWithMagic(IBattleChara) | Whether enemy's kind has hit the player with magic in this area. | **verlässlich** |
| Record(bool, ulong, uint, bool) | An enemy's hit on the player ( onPlayer) or on one of his own objects, for amount HP, magic when the packet marks it as magic. Effect handler. | 1× bestätigt |
| Sum(bool, ulong, ulong) | The sum of Worst over the hostile targets attacking holder or alsoAttacking (zero for none): what the player ( onPlayer) or his own object loses in a lead when their hits land together. | 1× bestätigt |
| Worst(bool, IBattleChara) | The most enemy or an enemy of its kind in this area took within one GCD from the player ( onPlayer) or from his own objects; zero while neither has hit them. | 1× bestätigt |

## HitBurst.Source

The hits of one enemy on one holder within the last GCD with their sum in HP, the largest such sum so far and the enemy's name id. (beschrieben)

[HitBurst.cs](../../RotationSolver/Engine/Helpers/HitBurst.cs)

## HitSeries

How often one enemy action hits the player in a row, spaced the way Liturgy of the Bell counts its triggers: a hit that deals damage to him and reaches another party member, at most one a second, within the bell's duration from the first hit. One his barrier swallows whole triggers no bell, but the series is one hit further (A1570). Learned per action over every session (concept 08, "Glockenspiel", A349), together with the longest gap between two counted hits and the damage the whole series did to him (concept 08, "Die Menge der Serie"). Six kinds of party attacks hit him three to ten times in a row in six days of fights, none with a marker; most are instant actions, which the area table does not measure at all. The bell is the one tool that gains from every hit of such a series, and its question is exactly this count - so the window and the spacing are the bell's own: its stated duration ( DefensiveValues.DurationOf) and "the effect of this action can only be triggered once per second". A series on the player alone is left out: the bell heals the party, and a run of hits that only he takes would heal nobody who needs it. (1× bestätigt)

[HitSeries.cs](../../RotationSolver/Engine/Helpers/HitSeries.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| ActionName(uint) | = Service.GetSheet\<Lumina.Excel.Sheets.Action\>().GetRowOrDefault(actionId)?.Name.ToString() ?? "?" | abgeleitet |
| AddAbsorbed(uint, float) | What the player's barrier took of a hit of actionId that reached another member too, unmitigated like the rest of the series' damage, once it is known (A1281): without the barrier the party had taken it. | 1× bestätigt |
| Announces(IBattleChara?, DateTime, float, out float) | An enemy cast announcing a learned series that is not running yet: it reaches the player and lands within the next GCD. Caller holds HitSeriesGate. | 1× bestätigt |
| CallsForPartyHeal(out string) | Whether the series still to come calls for a party heal tool laid into it - Liturgy of the Bell, Macrocosmos, Panhaima, Seraphism (concept 08, "Die Menge der Serie"): with Keep the party heal tools out of a light hit series, only when the … | 1× bestätigt |
| Close(uint, Series) | Stores a finished series - hits, longest gap and damage share - in the learned figures and traces it; one that was cut short only counts as an unclean reading. A single hit or a series without damage is dropped. | beschrieben |
| CloseEnded(DateTime, float) | Closes the series whose window has passed: their count, longest gap and damage are one clean reading each, an unclean one for a series cut short by death or the fight's end. A single counted hit or a series without damage is not stored. | beschrieben |
| CutShort() | The player died or the fight ended: every series not over by its learned gap is cut short and confirms no figure. | 1× bestätigt |
| DamageLeft(DateTime, float, out bool) | The damage the running and announced learned series still bring, summed, read under the mitigation standing now that lasts until each one is over; the actions summed and when a hold from each ends go to \_weighed. | 1× bestätigt |
| Milliseconds(TimeSpan) | = (int)Math.Ceiling(gap.TotalMilliseconds) | abgeleitet |
| Over(uint, Series, DateTime) | A732 (concept 08, "Wann eine Serie vorbei ist"): a series whose last counted hit lies further back than the longest gap ever measured for its action is over. Caller holds HitSeriesGate. | 1× bestätigt |
| RecordHit(uint, bool, float, bool) | One hit of actionId on the player: part of its series when it dealt damage to him, swallowed by his barrier or not, and reached at least one other party member; counted when it came a second or more after the last counted one. | 1× bestätigt |
| Rise(uint, Series) | A rise in the middle of a series - more hits, a longer gap or more damage than the figures say - raises the figures at once, as an unclean reading: it protects for the rest of this series, and only whole series confirm a figure or count … | 1× bestätigt |
| Running(uint, Series, DateTime, float) | A series running: within the bell's duration and not over by its learned gap. Caller holds HitSeriesGate. | 1× bestätigt |
| TriggersLeft() | The triggers a Liturgy of the Bell laid now would still collect from a learned series on the player - the most of them; 0 when none runs or is announced: a series running: for each action that hit him within the bell's duration, what it … | 1× bestätigt |
| Update() | Once per frame, after the party list: closes the series whose window has passed, and judges every hold of the party heal tools against the party's level now - a fall under the area heal ability threshold before its series is over is a … | 1× bestätigt |
| Window | = DefensiveValues.DurationOf((uint)ActionID.LiturgyOfTheBellPvE) | abgeleitet |

## HitSeries.Hold

A hold of the party heal tools from a series called light (concept 08, "Die Menge der Serie"): watched until the series it was weighed on is over, with the lowest party level seen since. (1× bestätigt)

[HitSeries.cs](../../RotationSolver/Engine/Helpers/HitSeries.cs)

## HitSeries.Series

A run of hits of one enemy action on the player that is still going on: start, counted hits, longest gap and total damage as an unmitigated share of his maximum HP. (beschrieben)

[HitSeries.cs](../../RotationSolver/Engine/Helpers/HitSeries.cs)

## HookFault

Writes a fault caught in a hook detour, once per place and session (concept 24, "Fehlertoleranz: Code, den das Spiel aufruft", A794). A .NET exception that left a detour would close the game; caught, the game goes on without RSR's part at that place, and this says where and why - in the Dalamud log with the stack, and in the defence trace. (1× bestätigt)

[HookFault.cs](../../RotationSolver/Engine/Helpers/HookFault.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Report(string, Exception) | Reports ex caught at where; later faults there stay quiet. Never throws. | 1× bestätigt |

## HostileMovement

Where the enemies have been over the player's last GCD, so a damage area can be laid where they stay: at least one has been inside it throughout that GCD, and no fewer are inside now than, of those still alive, were inside at its start; and the tank has gathered the pack - no enemy out of combat in the area or, in a duty, within a tank's area attack reach, none come into combat there within that GCD (concept 03, "Schadensflächen erst, wo die Gegner bleiben", A350-A354). Enemies move about inside an area without leaving it; and in a big pull not all fit into it - one pushing in pushes another out and takes its place - while enemies die over time, so a plain count of the enemies inside the area cannot be it. What wastes an area is the pack moving on, not an enemy shifting inside it, a swap at its edge or a death. The count compares the same enemies: a swap leaves it, a death leaves both sides, a pack moving on takes it down. A rule that let nobody leave was open only 14-51 % of the time a big pull stayed in the model; this one 61-75 %, and it closes on a pack moving on within the GCD (damage\_area\_model.py). A tank stops on the way to pick up the next group with an area attack that draws enmity and, since his rotation may be elsewhere just then, waits until it has gone out before he moves on. That group stood idle where it was - by its track it has stayed - and the pack he brought settles around him while he waits; in the model the area went out at every such stop. An enemy out of combat in the area or within the tank's reach is one he is about to pick up, and a group just come into combat there is one he moves on with; laid on an idle group, the area would also pull it. Out of combat is the enemy's own combat flag with no target - WrathCombo reads the same flag for "Only Attack Targets Already In Combat" (not a game source). One first seen already in combat counts as just come into combat: a group pulled out of the player's sight shows up that way. Only where it stands counts - in the area or at a tank -, so an add wave across the room holds nothing up. An idle enemy at a tank counts only in a duty that is not a field operation: there every enemy a tank stands at is about to be pulled, in the open world a passive one may stand there for good. A striking dummy never moves and is left out. The game gives no movement state for an enemy - only for the player (AgentMap) - so the track is the position the client shows at each target update, a new point whenever it changes. A GCD in the area is what tells a stop from a pause: a pack following its tank at run speed crosses an area of 5 y in under a second. An enemy seen for the first time within that GCD has not stayed anywhere yet; one arriving does not hold the area up. Updated by the target update, read there by the rotation. (1× bestätigt)

[HostileMovement.cs](../../RotationSolver/Engine/Helpers/HostileMovement.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AreaHolds(Vector3, float, List\<IBattleChara\>) | Whether an area of radius around centre holds its enemies: at least one of hostiles - the living ones - has been inside it throughout the last GCD, and no fewer are inside it now than were inside at the start of that GCD; no enemy out of … | 1× bestätigt |
| AreaLaid(string, Vector3, float, float, List\<IBattleChara\>) | An area the player laid: name, radius around centre for duration seconds. | 1× bestätigt |
| Clear() | Forgets every enemy, when there are none; an area still being graded is written as it stands. | 1× bestätigt |
| Finish() | Ends the watch on the laid area and traces how many seconds enemies were in it and how many they were alive outside it; does nothing without one. | beschrieben |
| Grade(List\<IBattleChara\>, DateTime) | Adds the time since the last look to the player's laid area, as held while an enemy is in it or as left while those it was laid on live outside it, and reports it when it ends. After a gap longer than a GCD the area is dropped ungraded. | beschrieben |
| IdleArrival(Vector3, float, bool, out bool, out float) | Returns seconds until the first enemy not fighting yet that a hit would pull reaches the area's edge, at its pace over the last GCD; float.MaxValue when none closes in. | beschrieben |
| IdleWalkedIn(Vector3, float, bool, out float) | Whether an enemy not fighting yet that is inside the area now, as IdleArrival counts it, stood outside it a GCD ago and came closer in both halves of that GCD: the approach the rule is there to see, unlike one that set off at the edge or … | 1× bestätigt |
| Inside(Vector3, Vector3, float, float) | = Vector3.Distance(centre, pos) - hitbox \<= radius | abgeleitet |
| Keep(List\<(DateTime At, Vector3 Pos)\>, DateTime, DateTime, Vector3) | A new point whenever the position changes; the last position held before the window began stays: it is where the enemy stood at its start. | 1× bestätigt |
| LongestEffectRange(ActionID\[\]) | Returns the largest effect range in yalms among the actions, from the sheet; 0 when none is found. | beschrieben |
| NearTank(Vector3, float) | True when the position, with the enemy's hitbox radius, is within reach of a living tank of the party. | beschrieben |
| PositionAt(List\<(DateTime At, Vector3 Pos)\>, DateTime) | Where the figure stood at a moment its track covers: a point holds until the next one. | 1× bestätigt |
| PullsEveryEnemy | Where a tank stands at an enemy he is about to pull with his area attack: in a duty, not in the open world or a field operation, where passive enemies stand about. | 1× bestätigt |
| TankReach | How far a tank's area attack reaches around him: the effect range of the four tanks' first area attack, from the action sheet (5 y each in 7.5). Kept once read; a sheet not ready yet is asked again. | 1× bestätigt |
| TrackIdle(List\<IBattleChara\>) | Takes the positions of every figure not fighting yet ( DataCenter.NotFightingYet) in figures - all targetable ones, since an engage setting leaves such enemies out of the hostile list while an area hits them all the same. | 1× bestätigt |
| Update(List\<IBattleChara\>) | Takes the positions of this update's enemies, and when each came into combat. | 1× bestätigt |
| Window | = TimeSpan.FromSeconds(DataCenter.DefaultGCDTotal) | abgeleitet |

## HostileMovement.LaidArea

A damage area the player laid, with its place, size and duration, the enemies it was laid on and the seconds measured so far with enemies in it and with those enemies outside it. (beschrieben)

[HostileMovement.cs](../../RotationSolver/Engine/Helpers/HostileMovement.cs)

## HotCarry

"Leave a member out of danger to his heal over time": whether a member is left to his heal over time, decided once per member and frame, with what it measures - the hits on the party and each member's health over the last server tick -, its learning and its trace. Concept 07, "Ohne Gefahr trägt der HoT" (A1041). Read by the heal flags ( StateUpdater.ShouldHealSingle, the area count) and by the heal target choice with the need filter ( ActionTargetInfo), so the flag and the target agree. With no aggro on a member and no damage event coming, successive HoTs are enough to heal him; only aggro or a damage event calls for the stronger heal. The floor: the critical line plus the largest damage a member nobody attacked took in this area within one server tick. What reached an unattacked member here can reach him again unannounced - an area cast missing from the list, a hit without a cast bar, BossModReborn without a module. Before such a hit in the area none is left alone: a hit on a member an enemy attacks says nothing about what reaches the others. Learning ( code.md, "Entscheidung zur Laufzeit"): a member left alone stays watched until he stands above the single heal threshold again, the line below which he would have been healed without the rule. Dead, or in the critical class after his health sank, in that time: the rule took the buffer a heal would have given, and it is off in this area from then on, which is the behaviour without it. (1× bestätigt)

[HotCarry.cs](../../RotationSolver/Engine/Helpers/HotCarry.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AreaChanged() | A new area: what failed or was measured elsewhere does not hold here. | 1× bestätigt |
| CarriesOutOfDanger(IBattleChara) | Whether member is left to his heal over time: in a fight outside PvP he carries one, no enemy targets him or hit him within the last server tick, his HP is not below any level of that tick, no announced damage would leave him at or below … | 1× bestätigt |
| Clear() | Forgets the members: out of a party. | 1× bestätigt |
| Decide(IBattleChara, bool) | Keeps the decision for this frame, so every reader in it gets the same answer. | 1× bestätigt |
| FellWithinTick(ulong, uint) | True while his HP now is below a level he had within the last tick; true as well for a member without a recorded course, so an unknown one counts as fallen. | beschrieben |
| Floor(out float) | The floor: the critical line plus the largest damage on an unattacked member here within a tick; out of reach while nothing was measured, so none is left alone. | 1× bestätigt |
| Follow(IBattleChara, long) | Records the member's HP whenever it changes and keeps the changes of the last 3 s tick plus the level that tick began with. Time in milliseconds. | beschrieben |
| HitWithinTick(ulong) | True when a hit on this member was recorded within the last 3 s tick of heals and damage over time. | beschrieben |
| NoteHit(ulong, float, bool) | An enemy's damage on a party member, from the effect handler: share of his maximum HP; attacked when an enemy had him targeted. | 1× bestätigt |
| NoteLeftAlone(IBattleChara) | A heal flag held its heal back for member because he is left to his heal over time: he is watched until he stands above the single heal threshold again, and noted once per stretch of frames in which a heal is held for him. | 1× bestätigt |
| OffInArea | Whether the rule failed in this area: a member it left to his heal over time came near death. | 1× bestätigt |
| Update() | Once per frame, after the party list and before the heal flags: each member's course, and the members watched. | 1× bestätigt |

## IActionHelper

Helper about actions. (1× bestätigt)

[IActionHelper.cs](../../RotationSolver/Engine/Helpers/IActionHelper.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| GetActionFromID(ActionID, bool, IAction\[\]\[\]) | Searches the provided list of lists for an action ID. | 1× bestätigt |
| IsActionID(ActionID, ReadOnlySpan\<ActionID\>) | True when the id is among the given ids; false for an empty list. | beschrieben |
| IsActionMatch(ActionID, bool, ReadOnlySpan\<IAction\>) | True when one of the actions has this id, compared by its adjusted id if asked, else by its own; null entries are skipped. | beschrieben |
| IsLastAbility(bool, ReadOnlySpan\<IAction\>) | = IsActionMatch(DataCenter.LastAbility, isAdjust, actions) | abgeleitet |
| IsLastAbility(ReadOnlySpan\<ActionID\>) | = IsActionID(DataCenter.LastAbility, ids) | abgeleitet |
| IsLastAction(bool, ReadOnlySpan\<IAction\>) | = IsActionMatch(DataCenter.LastAction, isAdjust, actions) | abgeleitet |
| IsLastAction(ReadOnlySpan\<ActionID\>) | = IsActionID(DataCenter.LastAction, ids) | abgeleitet |
| IsLastActionAbility() | True while the last recorded action is the last recorded ability, i.e. | beschrieben |
| IsLastActionCombo() | True while the last recorded action is the step the game holds as the running combo's last action (DataCenter.LastComboAction). | beschrieben |
| IsLastActionGCD() | Determines if the last action was a GCD. True if the last action was a GCD, otherwise false. | **verlässlich** |
| IsLastComboAction(bool, ReadOnlySpan\<IAction\>) | = IsActionMatch(DataCenter.LastComboAction, isAdjust, actions) | abgeleitet |
| IsLastComboAction(ReadOnlySpan\<ActionID\>) | = IsActionID(DataCenter.LastComboAction, ids) | abgeleitet |
| IsLastGCD(bool, ReadOnlySpan\<IAction\>) | = IsActionMatch(DataCenter.LastGCD, isAdjust, actions) | abgeleitet |
| IsLastGCD(ReadOnlySpan\<ActionID\>) | = IsActionID(DataCenter.LastGCD, ids) | abgeleitet |
| IsNoActionCombo() | = DataCenter.LastComboAction == ActionID.None | abgeleitet |
| IsTheSameTo(IAction, bool, ReadOnlySpan\<ActionID\>) | Determines if the action is the same as any of the provided action IDs. True if the action is the same as any of the provided action IDs, otherwise false. | **verlässlich** |
| IsTheSameTo(IAction, bool, ReadOnlySpan\<IAction\>) | Determines if the action is the same as any of the provided actions. True if the action is the same as any of the provided actions, otherwise false. | 1× bestätigt |
| LastActionMovedForward() | Whether the last action carried the player onto its target within the last GCD, read from that action's movement type. | **verlässlich** |

## KillOrder

Concept 03, "Tötungsregeln", rules 2 and 3 (A588), with the fights in concept 21, K12: enemies that must fall together, after another, only in a place, or only at a time. Worked out once per frame from every battle character before the target lists are built; a held enemy is no target, and where its fall itself harms, no area attack may catch it. (1× bestätigt)

[KillOrder.cs](../../RotationSolver/Engine/Helpers/KillOrder.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Add(IBattleChara, bool, string) | Marks one enemy as held (no target) with the reason, and with noArea set also as one no area attack may hit; a later reason overwrites the earlier one. | beschrieben |
| AnyLiving(uint) | True when an enemy with this name id is in this update's list of living ones. | beschrieben |
| Beat | = \_beat \> 0d ? \_beat : BeatFallback | abgeleitet |
| BeatBeforeTurn | = \_beatBeforeTurn \> 0d ? \_beatBeforeTurn : BeatBeforeTurnFallback | abgeleitet |
| CollectLiving() | A683: every enemy of the object table with HP left, targetable or not. | 1× bestätigt |
| DoomResisted() | Gear that makes the player immune to Death's Doom: the hourglass then falls as soon as it can. | 1× bestätigt |
| Faces(int, Vector3, Vector3, float) | True while the player stands within reach of the needle and the needle at this heading points into his half: no cone narrower than 180 degrees reaches him from the side or behind, and the sheet gives Death no angle. | beschrieben |
| FollowNeedle() | Reads the needle from the whole object table - it is no target - and follows its turns: the beat between two, the sense of the turn, and how long after a seen Death the turn came. | 1× bestätigt |
| Hold(List\<IBattleChara\>, uint, bool, string) | Puts every living enemy with the given name id on the held list with this reason and, with noArea set, also on the list no area attack may hit. | beschrieben |
| HoldAgainstTheNeedle(List\<IBattleChara\>) | Holds the final hourglass back from targeting and areas while a press now could break it on a beat that points Death at the player and a safe press still fits before its cast ends; otherwise puts it first. | beschrieben |
| HoldAreaUnderOwnHit(IBattleChara) | Forbids area attacks on the enemy while its HP are no more than the largest hit the player has landed in this area; does nothing for a dead or healthier enemy. Traces it once per enemy and area. | beschrieben |
| HoldAreaUnderOwnHit(List\<IBattleChara\>, uint) | A1217: no area on a held enemy whose HP one of the player's hits could take - the largest in this area. | 1× bestätigt |
| HoldOutsidePuddles(List\<IBattleChara\>) | Rule 3, a place: a myconid piece outside every live water puddle, while the mindflayer piece lives. | 1× bestätigt |
| HoldTogether(int) | Rule 2: every member at or below the reserve waits while another living member stands above it, and one the player's largest hit here could fell waits while another is fuller by more than the reserve (A1386): damage comes in hits, and from … | 1× bestätigt |
| IsFirst(IBattleChara) | Whether a kill rule puts this enemy before every other: its fall is wanted now, because a later one harms as much as one at the wrong time (concept 03, rule 3, A675). | 1× bestätigt |
| IsHeld(IBattleChara) | Whether a kill rule holds this enemy back: no target of any action. | 1× bestätigt |
| MeasureOwnSpeed() | Called once per frame to measure the player's horizontal running speed (yalms per second): sums path and time while he moves and, when he stops, stores the average if the movement lasted at least a GCD. | **verlässlich** |
| MustNotBeHit(IBattleChara) | Whether a kill rule also keeps every area attack off this enemy. | 1× bestätigt |
| NameOf(uint) | Returns the display name of a living enemy with this name id, or the id as text when none is in this update's list. | beschrieben |
| ObserveAction(uint) | An action's effect seen, from any source: the needle's Death, for the beat's place before its turn (A675). | 1× bestätigt |
| OwnSpeed | The player's running speed in yalms per second: BossModReborn's, else the one measured on the last movement of at least a GCD; 0 before either. | 1× bestätigt |
| PressAims(double, float, Vector3, Vector3, float) | Whether a press x seconds from now could break the hourglass on a beat that points Death at the player. | 1× bestätigt |
| QuarterOf(float) | Rounds a rotation in radians to the nearest quarter turn and returns it as 0 to 3. | beschrieben |
| SeenTargetable(ulong) | Whether this figure has been targetable since the player entered the area. | 1× bestätigt |
| Trace() | One line when an enemy is held and one when it is released, at most once a GCD per enemy. | 1× bestätigt |
| Update(List\<IBattleChara\>) | Works out the held enemies; called once per frame by the target update before it builds the lists of targets. | 1× bestätigt |
| WaitForSafePress(float, Vector3, Vector3, float) | Seconds from now until a press can no longer break the hourglass on a beat that points Death at the player: 0 when a press now cannot, infinity when no beat in a full turn of the needle is safe. | 1× bestätigt |
| WaySeconds(IBattleChara, IBattleChara) | A730: the seconds from fallen to within reach of survivor - their distance less the job's range and the survivor's hitbox, over the player's speed (BossModReborn's, else measured); 0 within reach or with no speed known. | 1× bestätigt |

## KillOrder.AreaRule

Whether an area attack may hit an enemy a kill rule holds. (1× bestätigt)

[KillOrder.cs](../../RotationSolver/Engine/Helpers/KillOrder.cs)

## LastResortHeal

What the last-resort heal of every healer - Benediction, Excogitation as a heal, Taurochole as a heal, the last charge of Essential Dignity - needs to know beyond the next hit itself: how long a member's raise protection window still runs, and which measured hits proved larger than their figure in this area (concept 07, "Der letzte Ausweg", A1040). The raise protection (Transcendent, status 418) ends with the first action its bearer begins. What lands before its natural end is covered, or lost by his own early attack, which the last resort does not answer: the window is then kept until its original end, even after the status fell. Ended by anything but an attack - a heal, a raise, a pet - it is over with the status, and hits count again (A1653). Learning: when the rule held the heal back because measured hits looked survivable, each of them is noted; is the member dead or near death as he stands ( ObjectHelper.StandsNearDeath) at any frame from a hit's landing until a GCD after it, that action counts as unmeasured in this area from then on, which is the behaviour without the rule ( code.md, "Entscheidung zur Laufzeit"). Not the critical class, which reads the forecast: it failed holds on members at 65 to 100 % of their health, and the cheaper heal then counted no more in the area (A1568). Every frame, not the last only: a member dropped to a few percent and caught by the heal then freed stands above the line at the end, and the hold would repeat. A hold that rested on a cheaper heal covering what was missing (Tetragrammaton before Benediction) is scored the same way: does it fail, that cover counts no more in this area. When the fight ends, a hold whose hit has landed fails if the member is dead; the others lapse unscored (concept 07, "Lernen im Spiel"). (1× bestätigt)

[LastResortHeal.cs](../../RotationSolver/Engine/Helpers/LastResortHeal.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AreaChanged() | A new area: what was learned about its hits does not hold elsewhere. | 1× bestätigt |
| Clear() | Forgets everything but what was learned in this area: out of a party. | 1× bestätigt |
| CoverFailed(uint) | Whether the cheaper heal held back the last resort healId in this area and the member still came near death. | 1× bestätigt |
| IsAttack(uint) | By its effect text: an action that states a damage potency. | **verlässlich** |
| IsUnderestimated(uint) | Whether a hit by actionId left a member near death in this area although its figure said otherwise. | 1× bestätigt |
| NameOf(uint) | = Service.GetSheet\<Action\>().GetRowOrDefault(actionId)?.Name.ToString() ?? "?" | abgeleitet |
| NoteCovered(IBattleChara, uint, float, float) | The last-resort heal healId was held back for member because the cheaper heal the job has ready covers cover of his maximum HP against shortfall. | 1× bestätigt |
| NoteFreed(IBattleChara, uint, float, uint) | The last-resort heal healId is free for member because the unlisted area cast actionId, landing in landsIn seconds, reaches him with no measured size (concept 07, "Ungelistete Flächenwürfe im letzten Ausweg", A1077). | 1× bestätigt |
| NoteHeld(IBattleChara, uint, float, uint) | The last-resort heal healId was held back for member because the measured hit actionId, landing in landsIn seconds, looked survivable. Written once per member and hit. | 1× bestätigt |
| ObserveAction(ActionEffectSet) | Notes that a member attacked under the raise protection: an own action with a stated damage potency, landing while his window is kept, so RaiseWindowLeft keeps the window until its natural end. Returns nothing. | beschrieben |
| RaiseWindowLeft(IBattleChara) | Seconds until member's raise protection would end by itself; zero when he was not raised within it. Kept after an early attack of his ended the status, not after another action. | 1× bestätigt |
| ScoreHolds(DateTime, IReadOnlyList\<IBattleChara\>, bool) | Judges each held-back last-resort heal from its hit's landing until a GCD later: if the member is dead or near death (after combat only dead counts), its action counts as underestimated, or the cheaper heal as failed cover, for this area. | beschrieben |
| Update() | Once per frame, after the party list: the raise windows, and the holds whose hit has landed. | 1× bestätigt |

## LastResortHeal.Hold

One occasion on which a last-resort heal was held back: the enemy action expected (0 when a cheaper heal was trusted to cover the gap), when it lands, and the heal kept back. Scored after the landing. (beschrieben)

[LastResortHeal.cs](../../RotationSolver/Engine/Helpers/LastResortHeal.cs)

## LateBuff

Where inside the GCD an own damage buff goes (concept 03, "Der eigene Verstärker spät im GCD", A1475): its time starts with the landing, so a later press covers one GCD more at some GCD lengths. It waits only where that extra GCD costs less than it brings (late\_buff\_model.py), with the lag from press to landing measured at every use. Game thread. (1× bestätigt)

[LateBuff.cs](../../RotationSolver/Engine/Helpers/LateBuff.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Crowds(IAction?) | Whether the lock of act would run past the last press of the buff that waits. | 1× bestätigt |
| InOrdinaryGcd() | True while a GCD of the ordinary length runs in combat outside PvP; a GCD of another length, as after a dancer's finish, has another rhythm than the ones the buff will cover. | beschrieben |
| Named(uint, uint) | The status of these buffs carries the name of its action and raises damage by its own text. | 1× bestätigt |
| TryRest(uint, out float) | The seconds left of the action's status on the player, from the list the server fills: StatusHelper counts a status as there from the effect packet on, before its time starts. | 1× bestätigt |
| Update() | Measures the lag of a buff that was just pressed: the first frame its status lies on the player. | 1× bestätigt |
| Waits(IAction?) | True while act is an own damage buff of the player alone that covers one GCD more when pressed later in this GCD, and that moment is still ahead; marks it as the waiting buff Crowds reads this frame. | beschrieben |

## LearnedSources

Which enemy used a learned action last, and where, for the learned tables' tabs (concept 13, "Stufe 5: Anzeige", A1350): action names repeat across bosses, and a row without its enemy and area does not say what it is about. Noted for every enemy action of the session, written once at the end of a fight and only for the actions a store holds. (1× bestätigt)

[LearnedSources.cs](../../RotationSolver/Engine/Helpers/LearnedSources.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| EndFight() | Writes what the fight added. What was seen stays for the session: a series is measured after its last hit, which can be after the end of the fight, and its action is written at the end of the next. | 1× bestätigt |
| Note(uint, IBattleChara) | An enemy used an action: at its landing, or where a sleep stopped it and it never lands. | 1× bestätigt |
| Of(uint) | Enemy and area of an action, null where it was not seen since they are recorded. | 1× bestätigt |
| TankbustersOf(IBattleChara) | The measured tankbusters of an enemy of this name in this area. By name, because a boss's hits often come from an untargetable copy that carries it. Empty for an enemy without a name. | 1× bestätigt |

## LocalClock

The time of day for what a person reads: windows, logs, file names. It jumps by an hour when the clocks change, so no delay or duration is measured with it; those use DateTime.UtcNow, and the build bans DateTime.Now (concept 24, "Uhren: Dauern in Weltzeit, Anzeigen in Ortszeit", A1675). (1× bestätigt)

[LocalClock.cs](../../RotationSolver/Engine/Helpers/LocalClock.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Now | = DateTime.UtcNow.ToLocalTime() | abgeleitet |

## LoosePack

Concept 03, "Gegner, die keine Fläche treffen darf" (A1423): the enemies a tank's area around himself fetches back from members who are no tank although it also hits an enemy with spikes, and whether it does. One that two such areas did not turn is no reason for another. (1× bestätigt)

[LoosePack.cs](../../RotationSolver/Engine/Helpers/LoosePack.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AttacksNoTank(IBattleChara) | True when the enemy's target is a living party member who is no tank; false without a target or when it attacks anyone outside the party list. | beschrieben |
| Forget() | Clears what was gathered on the loose enemies of a pull: area hits, own hits, held enemies and those whose enmity the player leads in vain. | beschrieben |
| HitsOn(ulong) | How many own damaging actions hit this enemy in this fight. | 1× bestätigt |
| IsLedInVain(IBattleChara) | Whether this enemy attacks a member for another reason than enmity (concept 02, "Ein Gegner auf einem Nicht-Tank, während Herausforderung abklingt", A1620): the player leads its enmity already, so no further hit of his turns it. | 1× bestätigt |
| IsLoose(IBattleChara) | Whether this enemy attacks a party member who is no tank, enmity can turn it, and fewer than two areas went to fetch it. | 1× bestätigt |
| MayEscape(IBattleChara, ulong) | Concept 02, "Ein Gegner, den der Tank erst einmal getroffen hat, geht vor den Einzelzielketten" (A1426): whether this enemy is about to leave the tank - it attacks a member who is no tank, or it attacks him and he has hit it at most once. | 1× bestätigt |
| NoteArea(List\<IBattleChara\>) | An own weaponskill or spell with an area landed: it counts for each loose enemy it hit, and is traced where it also hit one with spikes. | 1× bestätigt |
| NoteHits(List\<IBattleChara\>) | An own action other than an auto-attack dealt damage to these enemies. | 1× bestätigt |
| TankMayRecall(IBattleChara) | True while the player is in combat outside PvP, a tank in his stance and not in the critical class, which the hit turned back would fell. Out of combat it also forgets the fight's counts of hits and areas. | beschrieben |
| Update() | A fight is over: the counts belong to it. | 1× bestätigt |

## MarkingHelper

Reads the target markers set in the game: which object carries which sign, the attack-marked and stop-marked targets, and a filter that drops stop-marked enemies. (beschrieben)

[MarkingHelper.cs](../../RotationSolver/Engine/Helpers/MarkingHelper.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| FilterStopCharacters(IEnumerable\<IBattleChara\>) | Returns a new list without the enemies that carry a stop marker; friendly characters stay even when marked. Reads no setting, the caller asks FilterStopMark2. | beschrieben |
| GetAttackSignTargets() | Returns the object ids of the Attack1 to Attack8 markers in that order, 0 for none. The array is shared and refreshed in place at most every few milliseconds, so callers must not keep or change it. | beschrieben |
| GetMarker(HeadMarker) | Returns the object id carrying the marker, or 0 when the marking controller is not available. An unset marker's id is passed on as the game stores it. | beschrieben |
| GetStopTargets() | Returns the object ids of the two stop markers, 0 for none. The array is shared and refreshed in place at most every few milliseconds, so callers must not keep or change it. | beschrieben |
| HaveAttackChara | True when any of the eight attack markers has a non-zero object id. | beschrieben |

## MaskedCarnivaleHelper

Provides per-mob elemental/physical resistance and status-vulnerability data sourced from the AOZContentBriefingBNpc game sheet, used in the Masked Carnivale (AOZ) content. (1× bestätigt)

[MaskedCarnivaleHelper.Immunity.cs](../../RotationSolver/Engine/Helpers/MaskedCarnivaleHelper.Immunity.cs) · [MaskedCarnivaleHelper.cs](../../RotationSolver/Engine/Helpers/MaskedCarnivaleHelper.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| BuildMobDataDictionary() | Reads the whole Masked Carnivale briefing sheet into a dictionary by enemy name id; rows without a name are skipped, and a later row replaces an earlier one of the same name. | beschrieben |
| GetAspectResistance(IBattleChara, Aspect) | Returns the MobResistance of the specified target against the given aspect, using data from the AOZContentBriefingBNpc sheet. Returns MobResistance.Normal when the target is not found in the database. | 1× bestätigt |
| GetAspectResistance(uint, Aspect) | Returns the MobResistance of the mob with the given nameId against the specified aspect. | 1× bestätigt |
| GetAttackTypeResistance(IBattleChara, Data.AttackType) | Returns the MobResistance of the specified target against the given attackType. | 1× bestätigt |
| GetAttackTypeResistance(uint, Data.AttackType) | Returns the MobResistance of the mob with the given nameId against the specified attackType. | 1× bestätigt |
| HasNoResistancesOrImmunities(IBattleChara) | Returns true if the target mob has no aspect or attack-type resistances at all, meaning every elemental and physical resistance value is MobResistance.Normal. Also returns true when the target is not found in the database. | 1× bestätigt |
| ImmuneFlag(MobData, CarnivaleControl) | Returns the briefing field for this control effect; true means the enemy is immune to it, although the fields are named "...Vuln". False for an unknown effect. | beschrieben |
| IsActionAspectAllowed(IBattleChara, IBaseAction) | Returns true if the mob is not immune to any element or attack type of the action, or the action still serves an effect there: its text states no damage, or it interrupts a running interruptible cast. | beschrieben |
| IsActionAspectWeak(IBattleChara, IBaseAction) | Returns true if at least one of the action's aspects is a weakness of the target mob, meaning the action will be especially effective. | 1× bestätigt |
| IsImmuneTo(IBattleChara?, CarnivaleControl) | Whether the briefing lists the enemy as immune to the effect. | 1× bestätigt |
| IsImmuneTo(uint, CarnivaleControl) | IsImmuneTo(IBattleChara?, CarnivaleControl) for an enemy known only by its name row, as the briefing lists it. | 1× bestätigt |
| IsImmuneToAspect(IBattleChara, Aspect) | Returns true if the target mob is immune to the specified aspect, meaning actions of that aspect will deal no damage and should be avoided. | 1× bestätigt |
| IsListedAndNotImmune(IBattleChara?, CarnivaleControl) | Listed by the briefing and not immune: what the IsVulnerableTo... methods have meant to answer. | 1× bestätigt |
| IsVulnerableToBind(IBattleChara) | Returns true if the target mob is vulnerable to Bind. | 1× bestätigt |
| IsVulnerableToBlind(IBattleChara) | Returns true if the target mob is vulnerable to Blind. | 1× bestätigt |
| IsVulnerableToFlatOrDeath(IBattleChara) | Returns true if the target mob is vulnerable to flat-damage or instant-death effects (e.g. ActionID.TailScrewPvE, ActionID.MissilePvE, ActionID.Level5DeathPvE). | 1× bestätigt |
| IsVulnerableToHeavy(IBattleChara) | Returns true if the target mob is vulnerable to Heavy. | 1× bestätigt |
| IsVulnerableToInterruption(IBattleChara) | Returns true if the target mob can be Interrupted. | 1× bestätigt |
| IsVulnerableToParalysis(IBattleChara) | Returns true if the target mob is vulnerable to Paralysis. | 1× bestätigt |
| IsVulnerableToPetrification(IBattleChara) | Returns true if the target mob is vulnerable to Petrification. | 1× bestätigt |
| IsVulnerableToSleep(IBattleChara) | Returns true if the target mob is vulnerable to Sleep. | 1× bestätigt |
| IsVulnerableToSlow(IBattleChara) | Returns true if the target mob is vulnerable to Slow in the Masked Carnivale. | 1× bestätigt |
| IsVulnerableToStun(IBattleChara) | Returns true if the target mob is vulnerable to Stun. | 1× bestätigt |
| IsWeakToAspect(IBattleChara, Aspect) | Returns true if the target mob is weak to the specified aspect, meaning actions of that aspect will deal increased damage or be more effective. | 1× bestätigt |
| LostOn(IBattleChara?, CarnivaleControl) | Whether a spell that lives on the effect is lost on the enemy: in the Masked Carnivale the briefing lists it as immune (concept 22, "Kontrollketten im Satz", A1514). | 1× bestätigt |
| MobDataByNameId | The Masked Carnivale briefing data by enemy name id, built from the sheet on first access and kept from then on. | beschrieben |
| NoteInterrupt(IBattleChara, Lumina.Excel.Sheets.Action, IReadOnlyList\<byte\>) | An own action hit target. An interrupt on an enemy immune to its damage shows here whether it stops a cast all the same; where it does not, the immunity block holds it back from that kind for the session. | 1× bestätigt |
| ResistanceTo(IBattleChara?, IBaseAction?) | What a briefing enemy does to an action, from the AOZContentBriefingBNpc sheet: immune when it is immune to one of the action's elements or attack types (slashing, piercing, blunt, magic), weak when it is weak to one, else normal (concept … | 1× bestätigt |
| ResistanceTo(uint, Lumina.Excel.Sheets.Action) | ResistanceTo(IBattleChara?, IBaseAction?) for an action known only by its sheet row - an own hit the watcher sees: its one element and one attack type. | 1× bestätigt |
| ServesAnEffect(IBattleChara, IBaseAction) | Whether the action is worth its press on an enemy immune to its element or attack type (concept 22, "Was die Immunitätssperre nicht sperrt", A1353): that immunity is about damage, and the sheet lists effects apart. | 1× bestätigt |

## MaskedCarnivaleHelper.MobData

One enemy's row of the Masked Carnivale briefing sheet: the resistance values per element and damage type, and ten control flags that are set where the enemy is immune, despite their "Vuln" names. (beschrieben)

[MaskedCarnivaleHelper.cs](../../RotationSolver/Engine/Helpers/MaskedCarnivaleHelper.cs)

## MobResistance

Represents the resistance level of a Masked Carnivale mob to a particular damage type. (1× bestätigt)

[MaskedCarnivaleHelper.cs](../../RotationSolver/Engine/Helpers/MaskedCarnivaleHelper.cs)

## MoveForecast

Concept 03, "Zauberbeginn vor dem eigenen Gehen: gelernter Vorlauf und Pause" (A880): when the player walks, measured on him, so that RSR begins no spell his walking will break - how many seconds before a hit that reaches him he steps off, and how long he stands, after a walk broke a spell, before he walks again. Learned per session; without a measurement the rule is the one before it. (1× bestätigt)

[MoveForecast.cs](../../RotationSolver/Engine/Helpers/MoveForecast.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Learn(List\<float\>, float, string) | Adds a measured value in seconds to the samples, traces it and returns the new median. | beschrieben |
| Median(List\<float\>) | Returns the median of the samples without reordering the list; with an even count the mean of the middle two. The list must not be empty. | beschrieben |
| MustLeaveIn() | Seconds until a hit that reaches the player lands: RSR's certain one, or BossMod's zone on his spot. | 1× bestätigt |
| Observe() | Once per game frame, from the movement update (every frame, the spell's own frames included - the rotation does not ask for spells while one runs): the walking, the spell, and what to learn from them. | 1× bestätigt |
| Refuses(float) | Whether a spell of castTime seconds must not begin: it is longer than the time until a hit that reaches the player, or, by his measured leads before a hit or his measured pauses after a broken spell, beginning it costs more than an instant … | beschrieben |
| StartCostsMore(List\<float\>, float, float, float) | Whether the expected loss of beginning a spell now is at least that of an instant GCD. | 1× bestätigt |
| WalksWithin(float, float) | Whether the player is likely walking off a hit during the span that begins in from seconds and ends in to: the hit lands after the span begins, and he steps off by his measured lead before it ends. | 1× bestätigt |

## MovementLock

When "Lock movement while casting" holds the character and when it yields (concept 03, "Bewegungssperre beim Wirken und die KI von BossMod", A649-A652). The lock keeps movement from breaking a spell or a channel, never from taking the player out of danger. During a spell a release costs nothing while nobody moves - BossMod's AI waits as long as its leeway allows, the player moves only by hand - so it yields to every sign of danger. During a channel BossMod's AI does not know the channel and walks off at once, so there the lock holds until walking becomes necessary. (1× bestätigt)

[MovementLock.cs](../../RotationSolver/Engine/Helpers/MovementLock.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| ActiveTickedChannel(out Channel, out float) | The ticked channel running on the player, and its seconds left. | 1× bestätigt |
| AiMustMove(float, out string) | When BossMod's AI must walk. | 1× bestätigt |
| AnnouncedPartyHitIn(out IBattleChara?) | Seconds until the next announced hit on the party: BossMod's raidwide, or a listed area cast under way - a helper's too (A750). The caster is that of the first such cast unless BossMod names a raidwide more than a GCD before it. | 1× bestätigt |
| BossModLeewayKnown() | BossMod's movement module reports its leeway as the cast limit; the classic AI leaves it unlimited, and the player's own movement keys set it to zero. | 1× bestätigt |
| BossModSpotSafe() | Whether BossMod leaves the player's spot outside its forbidden zones; true without BossMod. | 1× bestätigt |
| CastYields(out string) | Whether the lock lets go during a spell: the game has its answer (the slidecast window - moving no longer breaks it, CastInfo.ResponseSourceSequence), BossMod moves the player (it moves mid-spell only when its goal would otherwise be out … | 1× bestätigt |
| CertainDodgeableWithin(float) | The earliest enemy cast landing within window seconds that certainly reaches the player and that a step avoids ( DataCenter.CastCertainlyDodgeable): a spell ending after it is broken by the step or stands in the hit. Null when none. | 1× bestätigt |
| ChannelStartBarred(uint) | Whether a channel must not start now: its spot turns dangerous within its purpose, BossMod's AI walks and must move or was not stopped by the lock, the player walks unlocked, or the next GCD would cut its finish. | beschrieben |
| ChannelYields(in Channel, float, out string) | Whether the lock lets go during a channel. | 1× bestätigt |
| Danger(float, out string) | True when the player's spot is in danger within the window (seconds): BossMod forbids it now, a dodgeable hit lands in time, or a shown mechanic may need his feet. The reason names the first that applies and is empty when none does. | beschrieben |
| EarliestCertainDodgeable() | Returns the enemy cast that ends first among those certain to reach the player and avoidable by a step, with the seconds left, or null. Looks at every casting enemy, helpers included; worked out once per frame. | beschrieben |
| EnemyInReachAtGoal(ActionID) | Whether an enemy stands in the action's reach around the place BossMod's AI walks to, else around the player. | 1× bestätigt |
| HoldsForParty(in Channel) | Whether staying in danger saves a member's life (A1392): he is in the critical class, the hit lands after the mitigation that stays on him for a while anyway, and - where the hit is measured - he dies without it and lives with it. | 1× bestätigt |
| IsTickedChannelPress(ActionID) | True while the action, by its adjusted id as the press goes out, starts a ticked channel. A pause filler is pressed only standing and never holds the player, so it counts as none. | beschrieben |
| LetsWalk(float) | Whether the player can walk during a spell of castTime seconds: the option is off or unlocked by hand, or the lock lets go because his spot is in danger before the spell ends. | 1× bestätigt |
| Note(bool, bool, string, string) | Notes what the lock did this frame for the trace, and measures whether the game's lock stops BossMod's AI: while the lock holds, the AI steers the character to a spot and the player presses no movement key, the character comes closer to … | 1× bestätigt |
| PauseFillerYields(float, out string) | Meditate fills a pause in which the Samurai walks to where the fight goes on: it holds only against BossMod's AI, and only while BossMod's timeline shows the pause lasting longer than the walk - never against the player's own movement. | 1× bestätigt |
| PreCastYields(float, out string) | Whether the lock lets go before a spell RSR is about to press: BossMod moves, or the spot is in danger. | 1× bestätigt |
| PurposeLeft(in Channel, float) | How long a channel still has to stand to pay off: a party mitigation up to the announced party hit it is for, one with a finish until its own animation lock lets that go, the rest for what remains of them. | 1× bestätigt |
| ReadyNow(ActionID) | Whether the game would take the action now on the player: learned, off cooldown, its cost paid. | 1× bestätigt |
| SpotDangerIn() | Seconds until BossMod's zone on the player's spot activates; float.MaxValue when the spot is safe. Where the zone list cannot be read and the spot is forbidden, the activation of the earliest zone anywhere. | beschrieben |
| SpotInDanger(float) | The player's spot is in danger: BossMod forbids it, or RSR sees a hit only a step avoids landing within window seconds ( RaiseProtection.FirstDodgeableWithin), or the game shows a mechanic that may need his feet … | 1× bestätigt |
| SpotZoneActivation() | Seconds until a BossMod zone on the player's spot turns active, float.MaxValue when none; null when the zones cannot be read (no BossMod, or its list unreadable - then BossMod's IPC answers). | 1× bestätigt |
| WalkToAiDestination() | Seconds the AI needs to its destination at the speed it reads; zero when either is unknown. | 1× bestätigt |

## MovementLock.Channel

A channel that ends upon moving: the status it keeps on the player; the party mitigation that lasts only while it runs (Passage of Arms' Arms Up - Collective Unconscious' reduction is given once by the cast and outlasts a break, its ring keeps only a regen); the party mitigations of the same job that replace it for an announced hit; whether it only fills a pause (Meditate); whether its main effect outlasts a break (Collective Unconscious); and the action that is all the channel is for, pressed as soon as the lock ends (Improvised Finish - Improvisation's regen stays after a break, its barrier needs the running dance; A1394). (1× bestätigt)

[MovementLock.cs](../../RotationSolver/Engine/Helpers/MovementLock.cs)

## NightmareWatch

Concept 01, C1 "Albtraum der Dressur" (A1258): which kinds of enemies a Nightmare holds, as this session has shown it - one that landed, one the game reported as fully resisted, and one that ended with time left on a living enemy, which a hit has woken. No sheet states it outside the boards. Recognition only; the readers decide what it is worth. (1× bestätigt)

[NightmareWatch.cs](../../RotationSolver/Engine/Helpers/NightmareWatch.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| HoldsKind(IBattleChara) | Whether a Nightmare holds enemy's kind; null while this session has not shown it. | 1× bestätigt |
| Learn(IBattleChara, bool, string) | Stores for this session whether a Nightmare holds this enemy's kind (name id) and traces it; does nothing when that is already known. | beschrieben |
| Observe(ulong, bool) | Records a Nightmare that landed on a target or that it fully resisted. Called by the effect handler. | 1× bestätigt |
| Update() | Follows the Nightmares running, to see one that ends before its time. Called once per framework cycle. | 1× bestätigt |

## NoCastingStatusHelper

The statuses under which acting harms the player, told by their own effect text: damage with every action, or a moment at which acting sets off the penalty (concept 03, "Status, unter denen nicht gehandelt werden soll", A1284). (1× bestätigt)

[NoCastingStatusHelper.StopMoment.cs](../../RotationSolver/Engine/Helpers/NoCastingStatusHelper.StopMoment.cs) · [NoCastingStatusHelper.cs](../../RotationSolver/Engine/Helpers/NoCastingStatusHelper.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| DamagesEveryAction(uint) | Whether the status deals damage with every action for as long as it lasts, whatever language the client shows. True for such a status; false when the sheet cannot be read. | 1× bestätigt |
| Judge() | The penalty of a moment, hit and end within a GCD of each other. | 1× bestätigt |
| KindOf(uint) | Classifies a status by its English effect text: every action does harm, acting at one moment does harm, or neither. Kept per status; an unreadable sheet counts as neither for the rest of the session. | beschrieben |
| NoteEnded() | A moment that has passed, with the player's last action before it: one trace line, and what a penalty is read against. | 1× bestätigt |
| ObserveHitOnSelf(ActionEffectSet, ulong) | Notes damage of the player to himself: as such a moment passes, that is its penalty ( Judge). | 1× bestätigt |
| Read() | Reads the player's statuses for the seconds until acting harms him: Harm is 0 under a status that hurts with every action, else the next harmful moment; Window is the start of the last stretch of any other listed status. | beschrieben |
| SecondsBefore(DateTime, DateTime) | = (moment - action).TotalSeconds | abgeleitet |
| Stop | = \_stop.Value | abgeleitet |
| TakenOffTheList(uint) | Whether the player took a built-in row off "No-casting debuffs": it holds nothing for him then. | 1× bestätigt |

## NoCastingStatusHelper.StopKind

One of None, EveryAction, Moment. (abgeleitet)

[NoCastingStatusHelper.StopMoment.cs](../../RotationSolver/Engine/Helpers/NoCastingStatusHelper.StopMoment.cs)

## NoCastingStatusHelper.StopTimes

Seconds until acting does harm under the statuses the player carries. Harm: 0 under one that damages every action, else until the next moment a text names. Window: until the last ResolveWindow of any other listed status. float.MaxValue for none. (1× bestätigt)

[NoCastingStatusHelper.StopMoment.cs](../../RotationSolver/Engine/Helpers/NoCastingStatusHelper.StopMoment.cs)

## ObjectHelper

Get the information from object. (1× bestätigt)

[ObjectHelper.CastStop.cs](../../RotationSolver/Engine/Helpers/ObjectHelper.CastStop.cs) · [ObjectHelper.CombatAndGeometry.cs](../../RotationSolver/Engine/Helpers/ObjectHelper.CombatAndGeometry.cs) · [ObjectHelper.Ground.cs](../../RotationSolver/Engine/Helpers/ObjectHelper.Ground.cs) · [ObjectHelper.HealTarget.cs](../../RotationSolver/Engine/Helpers/ObjectHelper.HealTarget.cs) · [ObjectHelper.HitResponse.cs](../../RotationSolver/Engine/Helpers/ObjectHelper.HitResponse.cs) · [ObjectHelper.Jobs.cs](../../RotationSolver/Engine/Helpers/ObjectHelper.Jobs.cs) · [ObjectHelper.PriorityAndImmunity.Crucible.cs](../../RotationSolver/Engine/Helpers/ObjectHelper.PriorityAndImmunity.Crucible.cs) · [ObjectHelper.PriorityAndImmunity.cs](../../RotationSolver/Engine/Helpers/ObjectHelper.PriorityAndImmunity.cs) · [ObjectHelper.Raise.cs](../../RotationSolver/Engine/Helpers/ObjectHelper.Raise.cs) · [ObjectHelper.ReportedDamage.cs](../../RotationSolver/Engine/Helpers/ObjectHelper.ReportedDamage.cs) · [ObjectHelper.Tethers.cs](../../RotationSolver/Engine/Helpers/ObjectHelper.Tethers.cs) · [ObjectHelper.TethersAndBoss.cs](../../RotationSolver/Engine/Helpers/ObjectHelper.TethersAndBoss.cs) · [ObjectHelper.Universal.cs](../../RotationSolver/Engine/Helpers/ObjectHelper.Universal.cs) · [ObjectHelper.cs](../../RotationSolver/Engine/Helpers/ObjectHelper.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AngleTo(Vector3, Vector3) | Returns the angle between two vectors in radians (0 to pi); 0 when either has no length. | beschrieben |
| AnyHostileHasNameId(uint) | True when any enemy in the hostile list has this name id, dead ones still listed included. | beschrieben |
| AnyLivingHostile(uint, Func\<IBattleChara, bool\>?) | True when a living enemy with this name id is in the hostile list and passes the optional condition. | beschrieben |
| AnyPartyMemberFallingWithinHealWindow() | Whether any living party member is forecast to reach zero HP within the heal lead time, the rest of this GCD plus one, by the corrected time to death. | beschrieben |
| BoundByCrawlingPiece() | True while the player carries the bind of the Crucible's crawling piece (Bind\_5710); traces the moment it begins. | beschrieben |
| CanBeRaised(IBattleChara) | True when the game would allow Raise on this targetable character; range and MP are not checked. | beschrieben |
| CanInterrupt(IBattleChara) | True when the enemy's cast is marked interruptible, can still be stopped in time and threatens the party. Always false with InterruptibleMoreCheck off. | beschrieben |
| CanProvoke(IBattleChara, Func\<bool\>?) | Should this enemy be provoked? | 1× bestätigt |
| CanSee(IBattleChara, float, float) | True when no terrain blocks the line from the player to the target, both raised by their offsets in yalms; false without either. Uses RSR's own ray, not the game's sight check. | beschrieben |
| CanSeeFrom(IBattleChara, Vector3, float) | True when no terrain blocks the line from the given eye position to the target, raised by the offset in yalms. The answer is kept a few milliseconds while both ends barely move; false without target or player. | beschrieben |
| CanSeePosition(Vector3, float, float) | True when no terrain blocks the line from the player's eye height to the position, both raised by their offsets in yalms; false without a player. Not cached. | beschrieben |
| CanStillBeStopped(IBattleChara, ActionID) | Whether an instant interrupt or stun pressed now stops this enemy's cast: more of the cast is left than a press takes to the server and back, as measured (concept 03, "Unterbrechen, Betäuben, Provozieren: welcher Gegner", A1667), and for a … | 1× bestätigt |
| CarriesResurrectionRestriction(IBattleChara) | = StatusHelper.Carries(battleChara, static id =\> StatusHelper.RestrictsResurrection(id)) | abgeleitet |
| CastAreaReachesParty(IBattleChara) | Whether enemy is casting an area attack that reaches the party - the player or two living members, by the shape of the action ( DataCenter.AreaCastReachesParty). True for such a cast. | 1× bestätigt |
| CastThreatensParty(IBattleChara) | Whether stopping enemy's cast protects anyone: the enemy takes part in the fight ( IsEngaged), or its cast is an area attack that reaches the party ( CastAreaReachesParty). | 1× bestätigt |
| ClearTrackingCaches() | Empties the per-character caches: last positions, first-seen alive and dead times, health ratios and line-of-sight results. | **verlässlich** |
| ComputeHealthRatio(IBattleChara) | Returns the HP share (0..1) that rules act on: 0.01 for a party member under a Doom that healing removes, else the refined figure that counts pending changes, else current over maximum HP; 0 when unreadable. | beschrieben |
| ComputeTTK(IBattleChara, out float) | Returns the seconds a full health bar would last at a party member's rate of loss since he last stood this high, and in remaining the seconds left from now. | beschrieben |
| CountersAttacks(IBattleChara) | A1335: whether this enemy carries a status that turns any kind of attack back on its attacker, while the spikes setting is on; each action asks whether its own kind is among them ( Actions.ActionTargetInfo). | 1× bestätigt |
| CoveredBy(IBattleChara, IAction, float, float) | Whether the cheaper heal the job has ready for member lifts him above the critical class's line against shortfall: its cover, a share of his maximum HP, must exceed what is missing - restoring exactly to the line leaves him at it, which is … | 1× bestätigt |
| DiesToNextHit(IBattleChara) | Concept 03, "Tötungsregeln", rule 1 (A588): whether the next damage kills this enemy - a status whose text says so, Stone Curse on a petrified enemy. | **verlässlich** |
| DistanceToPet(IBattleChara) | Returns the ground-plane distance in yalms from the player's pet to the hitbox edge of battleChara, never below 0, height left out; float.MaxValue without either or without a pet. | beschrieben |
| DistanceToPlayer(IBattleChara) | Returns the ground-plane distance from battleChara to the player in yalms between their hitbox edges, never below 0. More than 30 yalms apart in height it returns the height difference; float.MaxValue without either. | beschrieben |
| DotTicksBetween(IBattleChara, float, float) | DoT ticks on the target between two times in seconds from now. Exact once one of its ticks has been seen, otherwise one per 3 seconds on average. | 1× bestätigt |
| DutyRestrictsResurrection | Whether the player carries a status by which only the duty's own raises bring anyone back here (A616). | 1× bestätigt |
| EdgeDistance(IBattleChara, IBattleChara) | Hitbox-to-hitbox distance of two figures on the ground plane, as the game measures action range: tank protection (who stands in reach of an attacker) and the Beastmaster's enmity rules in the Crucible (concept 21, K9). | 1× bestätigt |
| EnemiesOn(IBattleChara) | How many enemies have battleChara as their target, itself left out. | 1× bestätigt |
| FallsToReportedHit(IBattleChara) | Whether the damage reported on this member reaches the health. A heal without a cast can still land first; one with a cast lands on a corpse. Never under a protection that keeps the member from dying. | 1× bestätigt |
| FateId(IBattleChara) | Returns the id of the FATE the character belongs to; 0 for none or an invalid object. | beschrieben |
| FightsYourSide(IBattleChara) | Whether an enemy attacks you, your party or what you command - not one another player fights beside you in the open world. | 1× bestätigt |
| FindEnemyPositional(IBattleChara) | Determines the positional relationship of the player relative to the enemy. An EnemyPositional value indicating whether the player is in front, at the rear, or on the flank of the enemy. | 1× bestätigt |
| ForgetStaleTtkForecasts() | Drops the scoring state of characters that have not been seen for a while. | 1× bestätigt |
| ForgetTimeToKill() | Drops the time-to-kill answers of this frame; called when a new health sample is recorded. | 1× bestätigt |
| GetAllTethers() | Returns every tether in the zone, each once: the game keeps it on the figure it starts from. | 1× bestätigt |
| GetBattleNPCSubKind(IBattleChara) | Returns the game's sub-kind of a battle NPC (combatant, part, pet, chocobo, party NPC); the default value for an invalid object. Other objects' raw sub-kind is cast without a check. | beschrieben |
| GetCachedRegex(string) | Returns the compiled regex for a pattern from a cache, with a short match timeout; null for an invalid pattern, which is logged once. | beschrieben |
| GetCorrectedTTK(IBattleChara) | GetTTK corrected by how wrong it has been lately, counted from now - the value a rule should read. | 1× bestätigt |
| GetEffectiveHp(IBattleChara) | Returns object's calculated effective HP. | 1× bestätigt |
| GetEffectiveHpAfterReport(IBattleChara) | GetEffectiveHp after the reported damage. The report has the barrier taken off already, so nothing of the barrier is left to count behind a hit that got through it. | 1× bestätigt |
| GetEffectiveHpPercent(IBattleChara) | Returns HP plus shield as a percentage of max HP, rounded down to the nearest whole number; above 100 where a shield lies on nearly full health. Returns 0 if MaxHp is 0 or not an ICharacter. | beschrieben |
| GetEventType(IBattleChara) | Returns the kind of game content the character belongs to (FATE, quest, leve, public content), read from its event id; the default value for an invalid object. | beschrieben |
| GetFaceVector(IBattleChara) | Returns the horizontal unit vector the character faces; the zero vector for an invalid one. | beschrieben |
| GetForecastEffectiveHp(IBattleChara, bool) | GetEffectiveHp carried forward to the moment a heal begun now would land. | 1× bestätigt |
| GetForecastEffectiveHpPercent(IBattleChara) | GetEffectiveHpPercent carried forward to the moment a heal begun now would land. | 1× bestätigt |
| GetForecastHealthRatio(IBattleChara) | GetHealthRatio carried forward to the moment a heal begun now would land. With "Heal ahead of incoming damage" off it is exactly GetHealthRatio. Every healing threshold reads this, as that setting's text promises. | 1× bestätigt |
| GetForecastHealthRatio(IBattleChara, bool) | GetForecastHealthRatio(IBattleChara) for a heal of the given kind: an off-GCD heal (instant) looks ahead only until the current animation lock and any cast in progress have ended. | beschrieben |
| GetForecastPlayerHealthRatio(bool) | GetPlayerHealthRatio carried forward the same way, for the paths that ask about the player without holding an object reference. | 1× bestätigt |
| GetForecastSurvivingShare(IBattleChara) | The share of its health a character is expected to hold when a GCD heal begun now lands: 1 when nothing says it is falling, the fall has no grounds or "Heal ahead of incoming damage" is off, 0 when it would be dead before - also once the … | beschrieben |
| GetForecastSurvivingShare(IBattleChara, bool) | GetForecastSurvivingShare(IBattleChara) for a heal of the given kind. | 1× bestätigt |
| GetHealLeadTime() | How far ahead the decision for a heal GCD looks: what is left of this GCD, plus one GCD - until then the healer decides once, whether the heal has a cast or lands at once (concept 08, "Der Verbraucher: vorausberechnete Gesundheit statt … | 1× bestätigt |
| GetHealthRatio(IBattleChara) | Returns the character's current HP as a share from 0 to 1, not in percent, kept for 15 ms; 0 when it is null or invalid, and 0.01 for a party member whose doom needs healing. | beschrieben |
| GetHealthRatioIn(IBattleChara, float) | The health ratio expected seconds from now at the measured net rate, with the forecast error taken out (GetCorrectedTTK). | beschrieben |
| GetIncomingTethers(IGameObject) | Returns incoming tethers (where object is target). | beschrieben |
| GetInstantHealLeadTime() | How long an off-GCD heal decided on now takes to go out: until the current animation lock and any cast in progress have ended - nothing is woven over a hard cast (concept 08, A217). | 1× bestätigt |
| GetMeasuredSurvivingShare(IBattleChara, bool) | GetForecastSurvivingShare(IBattleChara, bool) on every fall, a single hit among them, and whatever "Heal ahead of incoming damage" says; 1 without a forecast, 0 once the forecast time to death has run out: it falls now (A1695). | beschrieben |
| GetNamePlateIcon(IBattleChara) | Returns the id of the icon the game shows above the name plate; 0 for none or an invalid object. | beschrieben |
| GetNamePlateIconPriority(uint) | = icon switch { 60687 =\> 1, 60688 =\> 2, 60689 =\> 3, 60690 =\> 4, 60691 =\> 5, \_ =\> int.MaxValue } | abgeleitet |
| GetObjectKind(IGameObject) | Get the object kind. | 1× bestätigt |
| GetObjectNPC(IBattleChara) | = battleChara == null ? null : Service.GetSheet\<Lumina.Excel.Sheets.BNpcBase\>().GetRowOrDefault(battleChara.BaseId) | abgeleitet |
| GetObjectShield(IBattleChara) | Returns object's calculated shield value. | 1× bestätigt |
| GetOutgoingTethers(IGameObject) | Returns outgoing tethers (where object is source). | beschrieben |
| GetPlayerHealthRatio() | Gets the player's current HP as a share of the maximum, 0 to 1, from DataCenter.RefinedHP where it holds him; 0 without a player or maximum HP. | beschrieben |
| GetPlayerMPRatio() | Gets the player's current MP as a share of the maximum, 0 to 1; 0 without a player or maximum MP. | beschrieben |
| GetReportedEffectiveHpPercent(IBattleChara) | Effective health in percent after the damage the server already reported and the health bar does not show yet. | 1× bestätigt |
| GetTethersFor(IGameObject) | Returns tethers where the object is either source or target. | beschrieben |
| GetTimedTreasureMobIndex(IBattleChara) | = Service.Config.Treasuredungeontimed && DataCenter.IsInTreasureHunt ? Array.IndexOf(TimedTreasureMobs, (NPCName)battleChara.NameId) : -1 | abgeleitet |
| GetTopPriorityOrder(IBattleChara) | Returns the rank among priority targets, lower first: 1 to 5 for the numbered treasure hunt icons, 100 upwards for the timed treasure dungeon enemies, int.MaxValue for everything else. | beschrieben |
| GetTTK(IBattleChara, bool) | Calculates the estimated time to kill the specified battle character from its damage rate over the last 30 seconds. | 1× bestätigt |
| GetTtkBias(IBattleChara) | How far GetTTK has been off for this character lately: 1 means its forecasts held, above 1 means health fell faster than predicted, below 1 slower. | 1× bestätigt |
| GroundAt(Vector3, float) | Whether floor that is not switched off lies at point, up to reach above or below it. Null when the ray does not describe this arena ( GroundReadable). | 1× bestätigt |
| GroundReadable | Whether the ray that looks for the floor describes this arena: it finds the floor the player stands on. Without that its answer about any other point is worth nothing. | 1× bestätigt |
| HasDeadlyDoornail | True if a Deadly Doornail (NameId 14303) is currently in AllHostileTargets. | 1× bestätigt |
| HasFatalFlail | True if a Fatal Flail (NameId 14302) is currently in AllHostileTargets. | 1× bestätigt |
| HasNativeState(IBattleChara) | Whether the native object behind this character carries the cast and status state Dalamud's getters read. | 1× bestätigt |
| HasPositional(IBattleChara) | True when the enemy takes positional attacks: a living enemy that its sheet row does not mark omnidirectional and that is not under Directional Disregard. False when the row cannot be read. | beschrieben |
| HasSpikes(IBattleChara) | Whether this enemy carries a status that turns the player's attacks back on him - spikes, a counter or a reflection of the kind of attack his job makes - while "Do not attack enemies whose spikes damage their attackers" is on: a target … | beschrieben |
| HasTetherTo(IBattleChara, IBattleChara) | True while a tether starts from the first figure and ends at the second, read from the game's effect list. | beschrieben |
| InCombat(IBattleChara) | = battleChara != null && battleChara.Struct() != null && battleChara.Struct()-\>Character.InCombat | abgeleitet |
| InSightFor(IBattleChara, uint) | Whether actionId reaches target past walls, by the game's own range and sight check (concept 03, "Sichtlinie: das Urteil des Spiels zuerst", A621): in sight or blocked as the game answers; any other answer - out of range among them - … | 1× bestätigt |
| IsAlive(IBattleChara) | True when the character is targetable and has HP left; false for null. | beschrieben |
| IsAllianceMember(ICharacter) | True in an alliance raid, a Bozjan critical engagement or the Occult Crescent for any player character the game allows Cure or Raise on; always false in PvP and elsewhere. Party members and the player himself pass too. | beschrieben |
| IsAttackable(IBattleChara, bool) | True when RSR may choose this enemy as a target. | beschrieben |
| IsBossFromIcon(IBattleChara) | Whether the target is a boss: its BNpcBase row has rank 2 or 6, or it is a striking dummy while the dummy-as-boss setting is on. The nameplate icon is not read. | beschrieben |
| IsBossFromTTK(IBattleChara) | Whether the enemy is a boss: by its rank in the game's sheet ( IsBossFromIcon), without a boss rank by its time to kill. The estimate alone missed a boss in a third of the seconds of its fight (concept 18, A1483). | **verlässlich** |
| IsBozjanCEMob(IBattleChara) | True in the Bozjan field operations for an enemy that belongs to public content, which marks those of critical engagements. | beschrieben |
| IsConditionCannotTarget(IBattleChara) | True when the character's online status is row 5 or 15; such a character is skipped as a target of friendly actions. | beschrieben |
| IsCrucibleThirdBoardPriority(IBattleChara) | True on the third Crucible board for the piece to kill next: with CrucibleYmir a Sahagin without Paralyzing Spikes, then the Ymir shell, then Ymir; with CrucibleSiren the crawling piece while its bind holds the player. | beschrieben |
| IsCurrent(IGameObject?) | Whether obj still is the figure its object table slot holds now (concept 03, "Dritte Invariante", A827, A845). | 1× bestätigt |
| IsCurrent(IGameObject?, ulong) | A832: IsCurrent(IGameObject?), and the figure in the slot is still the one of id, read when it was held - a figure that takes over a freed slot of the fixed block gets the same address. | 1× bestätigt |
| IsDummy(IBattleChara) | = battleChara?.NameId == 541 | abgeleitet |
| IsDying(IBattleChara) | Is object dying. | 1× bestätigt |
| IsEnemy(IGameObject) | True when the game would allow Blizzard on this object, so it is hostile to the player. Always false for one that is invalid or cannot be targeted. | beschrieben |
| IsEnemySideFigure(IBattleChara) | True for a battle NPC of the enemy side - combatants, their parts and the invisible helpers that cast for bosses - whether or not it can be targeted. Pets, chocobos and party NPCs are not. | beschrieben |
| IsEngaged(IBattleChara) | Whether enemy takes part in a fight: the game counts it in combat, it has a target, or its cast aims at someone other than itself. | 1× bestätigt |
| IsEngagedByPlayer(IBattleChara) | True once the player's first recorded damaging action on this enemy is at least one second old; false before that and for an enemy not on the attacked list. | beschrieben |
| IsEngagedWithParty(IBattleChara) | Concept 03, the section on "Previously engaged" (A976): the text of "Engage settings" binds - an enemy already fighting, not only one holding a target now. | 1× bestätigt |
| IsFocusTarget(IBattleChara) | = Svc.Targets.FocusTarget != null && Svc.Targets.FocusTarget.GameObjectId == battleChara.GameObjectId | abgeleitet |
| IsForlorn(IBattleChara) | True for the Forlorn enemies of FATEs, by their two name ids. | beschrieben |
| IsForlornSipInRange() | True when a targetable Forlorn enemy stands within 25 yalms of the player. Searches the object table, with the answer kept for a few milliseconds. | beschrieben |
| IsFriendly(IGameObject) | True when the game would allow Cure or Raise on this targetable object, the player included. | beschrieben |
| IsFriendlyBattleNPC(IBattleChara) | True when the name plate shows the character as a friendly battle NPC; false for the player's pet and always in the Tower of Zot. | beschrieben |
| IsGuardedZuEgg(IBattleChara) | Concept 21, K12 (A572): a zu egg while a zu piece lives and "Crucible of the Unbroken - Zu logic" is on - no target, and no area attack may catch it. | 1× bestätigt |
| IsHeldForDeathTrigger(IBattleChara) | Whether healing is being withheld from battleChara so that the death its own ability is waiting for can happen - the user's WithholdHealingForLivingDead setting together with StatusHelper.InDeathTriggerWindow, and only where the healing he … | 1× bestätigt |
| IsInCriticalClass(IBattleChara) | Whether this member stands in the heal chain's critical class: unprotected as the heal decision reads it, at or below HealthForDyingTanks in effective health forecast to when a heal begun now lands, and not lost to a reported hit no heal … | beschrieben |
| IsInCriticalClass(IBattleChara, bool) | IsInCriticalClass(IBattleChara) for a caller that has already read whether the member is protected, so the status list is not walked twice and the answer cannot change between the two reads. | 1× bestätigt |
| IsLostToReportedHit(IBattleChara) | Whether the damage reported on this member reaches the maximum HP: no heal keeps him (177 of 179 died), so none is spent on him. | 1× bestätigt |
| IsM10SavagePriority(IBattleChara) | M10 (Normal and Savage) priority: Red Hot while the player has Firesnaking, Deep Blue while the player has Watersnaking. | 1× bestätigt |
| IsM9SavagePriority(IBattleChara) | M9S add priority: the Charnel Cell matching the player's Hell in a Cell, and Deadly Doornail or Fatal Flail depending on role. | 1× bestätigt |
| IsNamed(IBattleChara, NPCName) | Checks if the battle character has the specified NPC name. True if the battle character's NameId matches the specified NPC name; otherwise, false. | 1× bestätigt |
| IsNpcPartyMember(IBattleChara) | True for an NPC the game lists as a party member (Duty Support, Trust), the player's own pet excluded. | beschrieben |
| IsOCBlindImmuneTarget(IBattleChara) | Check to see if target is immune to Blind. | 1× bestätigt |
| IsOccultCEMob(IBattleChara) | True in the Occult Crescent for an enemy that belongs to public content, which marks those of critical encounters. | beschrieben |
| IsOccultFateMob(IBattleChara) | True in the Occult Crescent for an enemy that belongs to a FATE. | beschrieben |
| IsOCDoomImmuneTarget(IBattleChara) | Check to see if target is immune to Phantom Doom. | 1× bestätigt |
| IsOCFreezeImmuneTarget(IBattleChara) | Check to see if target is immune to Freeze. | 1× bestätigt |
| IsOCParalysisImmuneTarget(IBattleChara) | Check to see if target is immune to Paralysis. | 1× bestätigt |
| IsOCSlowgaImmuneTarget(IBattleChara) | Check to see if target is immune to Slowga. | 1× bestätigt |
| IsOCStunImmuneTarget(IBattleChara) | Check to see if target is immune to Stun. | 1× bestätigt |
| IsOCUndeadTarget(IBattleChara) | Check to see if Occult Crecent target is Undead. | 1× bestätigt |
| IsOtherPlayerOutOfDuty(ICharacter) | True outside PvP for any player character the game allows Cure or Raise on. It checks neither duty nor party, so party members and the player himself pass too. | beschrieben |
| IsOthersPlayersMob(IBattleChara) | True for an enemy of a quest, leve or treasure hunt that carries no icon for the player and is not tied to him: it targets neither him nor his pet and no party member owns it. | beschrieben |
| IsOutsider(IBattleChara) | Concept 03, "Provoziert wird nur für die eigene Gruppe" (A1055): a player outside the party, or a figure such a player owns. | 1× bestätigt |
| IsParty(IBattleChara) | True for the player and everyone treated as his party: party list members and, by setting, Duty Support NPCs, chocobos, friendly battle NPCs and an alliance member on focus target. | beschrieben |
| IsPet(IBattleChara) | True when the character is the player's own current pet; other players' pets are not recognised. | beschrieben |
| IsPlayer(IBattleChara) | = battleChara == Player.Object | abgeleitet |
| IsPlayerCharacterChocobo(IBattleChara) | = battleChara.GetBattleNPCSubKind() == BattleNpcSubKind.Buddy | abgeleitet |
| IsPlayerInParty() | True when the player is targetable and listed in the game's party; false when playing solo, as the party list is empty then. | beschrieben |
| IsPlayersCharnelCell(IBattleChara) | True when this cell's Heel of the Cell status matches the Hell in a Cell status the player carries: the cell he is locked in. | beschrieben |
| IsSoloDeepDungeonSmartAttackable(IBattleChara) | Decides for the solo deep dungeon engage setting: in combat, in a group, or with an engaged enemy nearby only enemies already fighting the party; otherwise only the single nearest enemy. | beschrieben |
| IsSpecialExceptionImmune(IBattleChara) | True for Castrum gates, which are never attacked. | beschrieben |
| IsSpecialImmune(IBattleChara) | Checks if the target is immune due to any special mob/boss. True if the target is immune due to any special mechanic; otherwise, false. | 1× bestätigt |
| IsSpecialInclusionPriority(IBattleChara) | True for a few enemies hard-coded by name id, partly only in their duty or under a status, that are always killed first. No setting switches it off. The enemy must not be null. | **verlässlich** |
| IsTargetMoving(IBattleChara) | True when the character's position changed between the last two samples, taken at a fixed short interval; every caller within an interval gets the same answer. False on first sight. | beschrieben |
| IsTargetOnSelf(IBattleChara) | = battleChara.TargetObject?.TargetObject == battleChara | abgeleitet |
| IsTetheredToPlayer(IBattleChara) | Returns true if the specified battleChara is tethered to the player. | beschrieben |
| IsTetheredToSpecificTarget(IBattleChara, IBattleChara) | Returns true if a tether runs between the two, whichever of them it starts from. | 1× bestätigt |
| IsTopPriorityHostile(IBattleChara) | True when the enemy ranks before all others by the kill rules, encounter rules, icons or lists; false for party and alliance. The answer is kept for a few milliseconds per enemy. | beschrieben |
| IsTopPriorityHostileCore(IBattleChara) | Whether this enemy goes before all others: the next damage kills it, a kill rule wants it first, or a mechanic, priority status, attack sign or the settings for FATE, hunt, quest, PvP tomeliths and enemy parts name it; never a party or … | beschrieben |
| IsTopPriorityNamedHostile(IBattleChara) | True when the enemy's name id is on the prioritized list (DataCenter.PrioritizedNameIds), regardless of setting or state. | beschrieben |
| IsUnprotectedForHealing(IBattleChara) | Whether this member counts as unprotected for the heal decision - its threshold, the heal target order, the critical class and the heal-first reading of an announced hit. | beschrieben |
| JobInParty(IBattleChara) | The job of a character: the one the character carries, and for a party NPC that carries none the one the client's party list names. | 1× bestätigt |
| LastMoments(IBattleChara, bool) | How long a member the forecast reads at no points has left, to order several of them (concept 08, "Der Verbraucher: vorausberechnete Gesundheit statt zweiter Mechanismus", A1277): none under a reported hit, else the corrected time to … | 1× bestätigt |
| LastResortShortfall(IBattleChara, IAction) | How far the next damage no heal GCD can still answer would leave member at or below the critical class's line, as a share of his maximum HP ( DataCenter.LastResortDeficit); zero when it leaves him above it, the whole when nobody is named. | 1× bestätigt |
| LeadsEnmityOn(IBattleChara) | Whether the player leads this enemy's enmity: whom it then attacks, another hit of his does not decide. | 1× bestätigt |
| LivingDeadIsNoProtection(IBattleChara) | Living Dead spares its bearer nothing while no healing is held back for it: the setting is off, or the healing Walking Dead asks for is not secured. | 1× bestätigt |
| MaybeResetLosCache() | Empties all line-of-sight caches, the ray's and the game's answers, while the player changes areas or once the ray's cache has grown too large. | beschrieben |
| MemberHoldingAggro() | Returns the living party member who holds the aggro that weighs most: the highest sum of maximum HP of the enemies targeting him, at equal HP the measured danger per second. | beschrieben |
| MustNotBeHit(IBattleChara, ICollection\<long\>) | Concept 03, "Gegner, die keine Fläche treffen darf" (A572, A588): an enemy no attack may hit, not even an area one - a stop marker while "Never attack targets with stop markers" is on, a guarded zu egg, an enemy a kill rule holds where its … | 1× bestätigt |
| OnlyDutyRaisesReach(IBattleChara) | Concept 11, "Tote, die nur die Wiederbelebung des Inhalts aufhebt" (A616): whether only the duty's own raises bring this corpse back - it carries a status saying so, or the player does: the restriction is the duty's, every player in it … | 1× bestätigt |
| OwnEnmity(IBattleChara) | The player's enmity on this enemy in percent of the highest on its list, as the game's enemy list holds it; null when the player is not on that list. | 1× bestätigt |
| ParriesPlayerSide(IBattleChara) | Concept 03, "Gegner, die deine Seite pariert" (A734): whether this enemy's Directional Parry guards the quarter around its facing the player stands in - front, back or a flank, split at the diagonals (measured: 375 of 393 hits). | 1× bestätigt |
| PartyEntityIds | The entity ids of the game's party list, empty when solo. The set is shared and refreshed in place at most every few milliseconds. | beschrieben |
| PhysicalKindsOf(byte) | = role == RangedRole ? AttackKinds.Physical \| AttackKinds.Ranged : AttackKinds.Physical | abgeleitet |
| PlayerAttackKinds | The kinds of attack the player's job makes: physical for a disciple of war - from range too in the ranged role - and magic for a disciple of magic; every kind for the blue mage, whose spells are of either, and when the sheet cannot be read. | 1× bestätigt |
| PlayerIsAlive() | True when the player exists, is targetable and has HP left. | beschrieben |
| PlayerIsHeldForDeathTrigger() | True while the player's healing is held back so that Living Dead can trigger: WithholdHealingForLivingDead is on, he is in that window and the healing Walking Dead needs is secured. | beschrieben |
| PlayerIsTargetOnSelf() | True when the player's current target is itself targeting the player; false without a target. | beschrieben |
| PlayerIsUnprotectedForHealing() | True when the player counts as unprotected for healing: no invulnerability that lasts, or only Living Dead while no healing is held back for it. False without a player. | beschrieben |
| PlayerPhysicalKinds | The kinds of a physical attack by the player's job: from range too in the ranged role. | 1× bestätigt |
| RatioAfterReportedDamage(IBattleChara, uint) | This member's health as a share of the maximum once the reported damage is taken off hp, the health with the heals on their way. Zero reads as dead everywhere, so it is kept for the member no heal can keep. | 1× bestätigt |
| Raycast(Vector3, Vector3, float, out RaycastHit) | Casts a ray through the game's collision geometry and returns whether it hits within the distance (yalms), with the hit. Also false when the collision module is not available, which readers take for "nothing in the way". | beschrieben |
| ReadsOwnGround() | = Player.Object is { } player && TrySnapToGround(player.Position, out \_) | abgeleitet |
| ReportedLoss(IBattleChara) | The damage reported on this member and not yet taken from the health, for healing: zero with "Heal ahead of incoming damage" off, whose text promises the HP shown now. | 1× bestätigt |
| ScoreTtkForecast(IBattleChara) | Scores the forecast made for this character earlier against what its health actually did, and files a fresh forecast for the next round. Called once per history sample. | 1× bestätigt |
| SecondsSinceFirstSeen(ConcurrentDictionary\<ulong, DateTime\>, ulong) | Returns the seconds since this id was first asked in the given table, capped at 30; a new id is entered now and gives 0. | beschrieben |
| SnapToGround(Vector3) | Returns the position with its height set to the ground beneath it, or unchanged when no ground is found nearby. Does not tell whether that ground can be stood on. | beschrieben |
| SpikeOf(IBattleChara) | The status by which HasSpikes leaves this enemy alone, or null. | 1× bestätigt |
| StandsInTable(IGameObject) | Whether a figure stands at the address of obj in any slot of the object table (concept 03, "Dritte Invariante"). | 1× bestätigt |
| StandsNearDeath(IBattleChara) | Whether this member is near death as he stands: the line of IsInCriticalClass(IBattleChara) without the forecast. | 1× bestätigt |
| TakesEnemyFromCoTank(IBattleChara) | The setting "Take the enemy from a co-tank in danger" (concept 09, "Tankwechsel nach einem Tankbuster"). | 1× bestätigt |
| TargetCharaCondition(IBattleChara) | Returns the row id of the character's online status, 0 for none. Used only for the debug window. | beschrieben |
| TimeAlive(IBattleChara?) | Returns the seconds since this character was first seen alive, capped at 30; 0 when it is dead or the player changes areas, NaN for null. The clock starts with the first call for it. | beschrieben |
| TimeDead(IBattleChara) | Returns the seconds since this character was first seen dead, capped at 30; 0 when it is alive or the player changes areas, NaN for null. The clock starts with the first call for it. | beschrieben |
| TimeToNextDotTick(IBattleChara) | Seconds until the next DoT tick on the target, or float.NaN until one of its ticks has been seen. | 1× bestätigt |
| TryGetOwnedObjectPosition(uint, out Vector3) | Finds the first object with this base id that the player owns and returns its position; false and the zero vector when there is none. Searches the whole object table. | beschrieben |
| TryHealSingleThreshold(IBattleChara, float, out float) | The single-heal threshold for battleChara from normal, capped at HealthProtectedRatio under a protective status, or false where a heal on him is excluded: healing does nothing on him, the recovery penalty in Windurst, reported damage no … | beschrieben |
| TryIsMatch(string, string) | True when the input matches the regex pattern; false for an invalid pattern or when matching takes too long. | beschrieben |
| TrySnapToGround(Vector3, out Vector3, float, float) | Finds the ground from a little above to a few yalms below the position and writes it to ground, which stays the input when none is found. True only when ground was found and the game does not mark that floor as disabled. | beschrieben |

## ObjectHelper.LosCacheEntry

One remembered line-of-sight answer: the positions of player and target it holds for, when it expires (milliseconds, TickCount64) and whether the target was visible. (beschrieben)

[ObjectHelper.CombatAndGeometry.cs](../../RotationSolver/Engine/Helpers/ObjectHelper.CombatAndGeometry.cs)

## ObjectHelper.ParrySide

One of None, Front, Back, Left, Right. (abgeleitet)

[ObjectHelper.Universal.cs](../../RotationSolver/Engine/Helpers/ObjectHelper.Universal.cs)

## OwnHitWatch

What the player's own hits show: the damage one point of potency deals, and - for spells whose effect text says they do nothing to an enemy of higher level, and for the states the player's spells put on - which enemy kinds they do nothing to (concept 01, "Blaumagier", "Wert statt Reihenfolge", A507). Damage per potency: a rule that weighs a fixed amount (1000 Needles' 1,000 points) or a share of an enemy's health (Launcher) against a filler spell needs the filler's damage in points, and that depends on level, gear, level sync, party buffs and Basic Instinct. Measured, it follows all of them. Counted are spells whose effect text states exactly one potency and no condition, on their main target - the first enemy, which takes the full potency. The figure is the sum of damage over the sum of potency since the level or the area last changed; critical and direct hits and the buffs a filler would fall under are in it, which is what the comparison needs. Immunity: an enemy kind (its base id) that a spell of the fixed-or-lethal class hit without damage, without a status and without a miss does nothing to that class; a miss is the spell's low chance and says nothing. A state the game reports as fully resisted (effect types 52 and 55) is resisted by the kind. Both are kept for the session: the learned tables on disk carry revisions and quarantine (concept 13), and an error here costs one spell per kind and session. Recognition only: no option and no threshold. The readers decide what a figure is worth. (1× bestätigt)

[OwnHitWatch.cs](../../RotationSolver/Engine/Helpers/OwnHitWatch.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| DamagePerPotency | The damage one point of potency has dealt on the main target, over the player's plain hits since the level or the area last changed; NaN when none has been measured there yet. | 1× bestätigt |
| EndFight() | Forgets what the last hits put on each enemy, at the end of a fight. | 1× bestätigt |
| FlatOrLethalDoesNothing(IBattleChara?) | Whether a spell of the fixed-or-lethal class has been seen to do nothing to this enemy's kind. | 1× bestätigt |
| Hit(uint, uint, IBattleChara?) | Records one own hit on its main target. | beschrieben |
| IsUndead(IBattleChara?) | Whether this enemy's kind has been seen to take a spell's raised potency against undead. | 1× bestätigt |
| Landed(ulong, uint, bool) | Records whether an own spell put a status on one target when it last hit it, for a status that wears off with repeated use (Lightheaded): a hit without it says this enemy is immune for now, not its kind. | 1× bestätigt |
| LastLanded(IBattleChara?, uint) | Whether the spell put a status on this target when it last hit it; null when it has not hit it in this fight, or so long ago that a worn-out stun would land again ( StunWatch.SecondsUntilFresh): how long the immunity to Lightheaded lasts … | 1× bestätigt |
| MeasuredPotency(ReadOnlySpan\<uint\>) | The mean damage of the player's hits with any of actionIds - actions whose text states no potency - in potency, through DamagePerPotency; NaN before both are measured at this level and area. | 1× bestätigt |
| NoteUnstated(uint, uint) | Adds the damage of an own hit whose effect text states no potency to a sum and count per action; starts over when the synced level or the area has changed. | beschrieben |
| Outcome(uint, IBattleChara, bool, bool, bool, bool, bool, IReadOnlyList\<uint\>, IReadOnlyList\<uint\>) | Records what one own spell did to one target, for the immunity of its kind. | 1× bestätigt |
| Resists(IBattleChara?, StatusID) | Whether this enemy's kind has been seen to resist the status fully. | 1× bestätigt |
| StunChain(uint, ActionEffectSet) | Reads from Sharpened Knife's hit right after Perpetual Ray which of its two potencies it dealt. | 1× bestätigt |
| StunChainFails | Whether Perpetual Ray's 1 s stun has been seen to end before Sharpened Knife's hit: twice at the plain potency and never at the raised one. Kept for the session (concept 01, "Perpetueller Strahl", A1511). | 1× bestätigt |
| Tried(uint, IBattleChara, bool) | Counts how often in a row an own spell of low chance did nothing to an enemy kind, a miss included: how the game answers the failed chance of a spell that puts on a status is not known, so the count, not the answer, bounds the tries … | 1× bestätigt |
| TriesInVain(IBattleChara?, uint) | How often in a row the low-chance spell did nothing to this enemy's kind (concept 01, A1513). | 1× bestätigt |
| UndeadHit(uint, IBattleChara, uint, float, float) | Records a hit of a spell whose text raises its potency against undead (Saintly Beam): the damage, against the measured damage per potency, says which of the two potencies it dealt - nearer the raised one, the kind is undead. | 1× bestätigt |
| WeaknessFactor | How much more damage per potency a hit deals on an enemy weak to it, in the Masked Carnivale: the damage per potency of the player's plain hits on enemies weak to them over that of the rest, since the level or the area last changed; the … | 1× bestätigt |

## OwnSpeed

The player's own speed, determined instead of assumed (concept 03, "Die eigene Geschwindigkeit", A872): a method to measure what a GCD takes, where seconds were assumed before. At the start of a fight: skill speed, spell speed and haste from gear, materia and the meal (gear cannot change in a fight, so once), the meal buff checked for existence, effect and duration, as for any buff, and the recast and cast time the game gives each GCD of the rotation at that speed. When the meal's time runs out in the fight, it is read again - eaten again, the new end counts; gone, the line names the values and the GCD after it. It decides nothing - every time RSR uses comes from the game with all of this in it - and it does not eat. (1× bestätigt)

[OwnSpeed.cs](../../RotationSolver/Engine/Helpers/OwnSpeed.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AnyWatchedMoved() | True when any watched attribute differs from its value when watching began. | beschrieben |
| AppendGcdTable(StringBuilder) | Every GCD of the rotation the player has, enabled: recast and cast time as the game adjusts them now, grouped by the pair so the line names each timing once ("2.47/0.00 s: A, B; 2.47/1.48 s: C"). | 1× bestätigt |
| AppendMeal(StringBuilder, DateTime) | Appends the active meal to the trace text - its row, quality, seconds left and each bonus - or "no food". Also remembers when it ends and starts watching the attributes it raises. | beschrieben |
| Attribute(int) | Returns the player's current value of an attribute by its BaseParam row; 0 for an unknown row or before the character is loaded. | beschrieben |
| CombatEnded() | The fight ended: a meal that ended in it without a moved value is written now. | 1× bestätigt |
| CombatStarted(DateTime, float) | The start of a fight: speeds, haste and meal, and the GCD table, as the part of the "combat started" line after the ordinary GCD. Remembers when the meal ends. | 1× bestätigt |
| Frame(DateTime) | Once per frame in a fight. | 1× bestätigt |
| TryReadMeal(out ushort, out float) | Finds the player's running Well Fed status and returns its meal parameter and the seconds left; false with both 0 when he has none. | beschrieben |
| Watch(int) | Starts watching an attribute (BaseParam row) with its present value; does nothing when it is watched already. | beschrieben |
| WriteEnd() | Writes the trace line for a meal that ran out in combat, with every watched attribute that changed and the GCD before and after, and clears the pending state. | beschrieben |

## OwnWindows

The own damage buffs that open a window ( ActionBasicInfo.IsOwnDamageWindow) of the running rotation, for the questions about the time beyond the next GCD: does one run, does one still come before the target falls (concept 03, "K1, erster Schritt – Grundlagen" and "K2 – Kampfende: Grundlagen", A1466, A1467). Game thread. (1× bestätigt)

[OwnWindows.cs](../../RotationSolver/Engine/Helpers/OwnWindows.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| All | The windows of the running rotation, each with the seconds it lasts. | 1× bestätigt |
| AnotherRuns(IBaseAction?) | Whether another window than action's runs, any without one: they belong to one burst. | 1× bestätigt |
| Dance | The dance of the running rotation whose finish opens a window; null without one at this level. | 1× bestätigt |
| OpensBefore(float, out float) | Whether a window opens before the target falls in ttk s: a recast ends while the target still lives as long as the action asks of it. nextIn is the seconds until the first recast ends, NaN when the job has no window at this level. | 1× bestätigt |
| Sync() | The list changes only with the rotation and the level (a level sync). | 1× bestätigt |

## ParryWatch

Concept 03, "Gegner, die deine Seite pariert" (A734, A1422): the enemies whose Directional Parry guards the side the player stands on. A hit from there is nullified whole - no damage, no status (measured: 88 of 88 without damage, nine of nine without their status) -, while damage over time already running goes through. The enemy stays in the hostile list; each attack asks here. (1× bestätigt)

[ParryWatch.cs](../../RotationSolver/Engine/Helpers/ParryWatch.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Any | Whether any enemy parries the player's side now. | 1× bestätigt |
| NoteHit(ulong, bool, uint) | An own attack landed on this enemy. In full while it counts as parrying for at least one GCD - earlier ones may have left from a free side -, it speaks against the reading; parried, for it. | 1× bestätigt |
| Parries(IBattleChara) | Whether this enemy nullifies what the player hits it with from where he stands. | 1× bestätigt |
| RangedAttackReach | How far the job's attacks reach at most: for tanks and melee jobs their ranged attack once learned, from the action sheet; for a Monk, who has none, and every ranged job the job's range. | 1× bestätigt |
| Update(List\<IBattleChara\>) | Reads every enemy of this update once; what it learned about one ends with its status. | 1× bestätigt |
| Watching | Whether an enemy carries Directional Parry, its reading refuted or not: own hits on it are judged. | 1× bestätigt |

## ParryWatch.State

What is known about one enemy with Directional Parry: since when it guards the player's side, when it was last seen, the full hits landed against that reading, and whether they refuted it or a parry confirmed it. (beschrieben)

[ParryWatch.cs](../../RotationSolver/Engine/Helpers/ParryWatch.cs)

## PositionalMove

Concept 02, "Bewegung in die Seite über BossMods Bewegungsmodul" (A928): while the next GCD of a melee needs a side the player is not on and True North does not cover it, BossMod's "Automatic movement" with "Goes to specified positional" walks him into that side - BossMod's pathfinding, danger map, special modes and input handling, no hook of RSR's own. RSR switches its own preset on only for that window and off when the GCD is pressed or a condition falls, and never while BossMod's AI steers or another preset is active; a BossMod without presets has its AI switched on for the window instead (A1614). The step is short (A1432): at most an eighth of a turn around the target, and without a BossMod module of the fight only over an edge the player already stands at. It judges itself: a press from a reported place on the side that the game still judges a miss, or an enemy hit the step may have caused, stops it for that target, a second one for the area. (1× bestätigt)

[PositionalMove.cs](../../RotationSolver/Engine/Helpers/PositionalMove.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Active | True while BossMod walks the player into a positional's side for RSR: by RSR's own preset, or in a BossMod without presets by its AI, lent for the window. | beschrieben |
| AreaChanged() | Ends a running positional walk and clears everything learned for the area: enemies it was stopped for, their first facings, the failure count and the pending judgement. | beschrieben |
| Close(string) | Ends the open positional walk, takes RSR's preset off BossMod, measures how far the player came and, when the GCD was pressed, marks it for judgement. Does nothing when no walk is open. | beschrieben |
| Dispose() | = Close("RSR unloads") | abgeleitet |
| Fail(ulong, string) | Ends the walk after a failure and blocks it for this target; the second failure blocks it for the whole area. | **verlässlich** |
| Flat(Vector3) | = new Vector2(way.X, way.Z).Length() | abgeleitet |
| HitOnPlayer(ActionEffectSet, Lumina.Excel.Sheets.Action, bool) | An enemy action other than a raidwide reached the player: while BossMod walks him for a positional, the move stops, unless the hit would have found him where he stood before (concept 02, "Welcher Treffer zählt", A1432). | 1× bestätigt |
| HitsOldPlaceToo(ActionEffectSet, Lumina.Excel.Sheets.Action) | What is aimed at the player follows him; a circle covers both places or not. A cone, a line and a ring hit by side and direction, and their shape is not known for every action: they count. | 1× bestätigt |
| Judged(uint, ulong, float, bool, bool, bool, bool) | Takes the game's verdict on a positional press, margin radians inside its side (negative outside): only for the press that ended a walk it traces the verdict, and a miss on the side, without True North and from a reported place, stops the … | beschrieben |
| MeasureAfterWindow() | Concept 02, "Tragende Annahmen" (A1432): whether BossMod stopped walking with the window, or the player walked on by his own keys. | 1× bestätigt |
| Open(Window) | Starts the walk for this window: creates RSR's BossMod preset on first use and hands BossMod the side to go to. Does nothing when the window is open already; a refusal is traced and, without preset support, blocks the target for this area. | beschrieben |
| TooFar(IBattleChara, IGameObject, EnemyPositional, bool) | Concept 02, "Höchstweg" and "Ohne laufendes BossMod-Modul" (A1432): the edge of the needed side is the nearest one, or the player would be led around the target; without a module BossMod's map only knows areas with a cast bar. | 1× bestätigt |
| TraceWhyNot(string) | Writes why no positional walk starts to the trace, only when the reason differs from the last one written. | beschrieben |
| TurnsWithPlayer(IBattleChara, IGameObject) | = target.TargetObjectId == player.GameObjectId && \_firstFacing.TryGetValue(target.GameObjectId, out var first) && target.Rotation != first | abgeleitet |
| Update() | Runs the walk into a positional each frame: turns RSR's own BossMod preset off if an earlier session left it on, measures the time after a closed window, then opens the window the next GCD needs or closes the open one. | beschrieben |
| Walks(EnemyPositional) | Hands BossMod the side to go to and returns whether it accepted: through RSR's preset, switched on if it is not yet; without presets by taking BossMod's AI in the mode that only goes to the side: no dodging, no following, no target of its … | beschrieben |
| Wanted(out string) | Returns the positional walk the next GCD calls for, or null with the reason in why. | beschrieben |

## PositionalMove.Window

One occasion for a positional walk: the GCD, its target, the side it needs and the action's name. (beschrieben)

[PositionalMove.cs](../../RotationSolver/Engine/Helpers/PositionalMove.cs)

## PositionalWatch

Positionals as the game judges them (concept 02, "Positionals: wo stehen, wer bewegt, wann True North", A819). The sectors are quarter turns around the target's facing, measured from its centre to the player's; a player on the boundary between rear and flank is a fraction of a step from either side, and there a small turn of the target between press and judgement flips the side. The game's damage entry carries the bonus percent of the hit (combo and positional together) and no flag of its own, so the values that mean a hit are learned here per action, combo state and level: under True North, or standing deeper in the needed side than its boundary, the positional landed; standing deep in the wrong side without True North, it did not. Where the game then judges against RSR's measure, the boundary is less certain than it looks, and a band of that width makes RSR use True North there while its charges are full. (1× bestätigt)

[PositionalWatch.cs](../../RotationSolver/Engine/Helpers/PositionalWatch.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Add(Dictionary\<Key, HashSet\<byte\>\>, Key, byte) | Records a bonus percent as seen for this action, combo state and level, in the table given (hits or misses). | beschrieben |
| AreaChanged() | A new area: another fight's turns, the band starts over. What a bonus means stays, it belongs to the action. | **verlässlich** |
| DeepIn(float, EnemyPositional) | Deeper in the side than at its boundary: nearer to the side's centre line than to its edge. | 1× bestätigt |
| FromFront(IBattleChara) | Radians from the target's front to the player, 0 in front and pi behind; null with the player on its centre. | 1× bestätigt |
| InBand(IBattleChara, EnemyPositional) | Whether the player stands on the needed side, but within the band where the game has judged otherwise before. | 1× bestätigt |
| Landed(uint, ulong, byte) | The effect of the pressed positional action reached its target with this bonus percent: learn what it means and judge it. | 1× bestätigt |
| MarginTo(IBattleChara, EnemyPositional) | How far inside side of target the player stands, in radians around it, negative outside; null with the player on its centre. | 1× bestätigt |
| Pressed(ActionManager\*, uint, ulong) | A positional action left for the server ( ActionManagerEx.UseActionLocationDetour): where the player stood against the side it needs, kept until its effect arrives. | 1× bestätigt |
| SideAt(float) | = angle \< HalfQuarter ? EnemyPositional.Front : angle \> MathF.PI - HalfQuarter ? EnemyPositional.Rear : EnemyPositional.Flank | abgeleitet |
| SideMargin(float, EnemyPositional) | How far inside the side the player stands, negative outside it. | **verlässlich** |
| TrueNorthCovers(float) | Whether the player's True North still lasts time seconds from now. | 1× bestätigt |

## PositionalWatch.Key

What a learned positional bonus belongs to: action, whether it was pressed in combo, and the player's level. (beschrieben)

[PositionalWatch.cs](../../RotationSolver/Engine/Helpers/PositionalWatch.cs)

## PositionalWatch.Press

A positional action sent and awaiting the game's answer: target, needed side, margin inside that side in radians (negative outside), whether deep in the right or wrong side, True North, and whether the server already knew the place. (beschrieben)

[PositionalWatch.cs](../../RotationSolver/Engine/Helpers/PositionalWatch.cs)

## PullGuard

Concept 03, "Den Kampf eröffnen: Bereitschaftsanfrage und Countdown" (A879, A1036): RSR opens no fight while a ready check is open and no countdown runs, whatever the engage setting or a priority rule allows; and when RSR itself opens a fight out of combat, the trace says so, with what let it. (1× bestätigt)

[PullGuard.cs](../../RotationSolver/Engine/Helpers/PullGuard.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Disable() | Stops listening for ready checks and area changes and forgets an open ready check. | beschrieben |
| Enable() | Starts listening for ready checks in the game's log and for area changes. | beschrieben |
| HoldsPull(IBattleChara) | Whether attacking enemy would open a fight while the party still answers a ready check: out of combat, outside PvP, no countdown running, and the enemy not fighting yet ( DataCenter.NotFightingYet). | 1× bestätigt |
| NoteOwnAction(IAction) | RSR's own action action just went out. | 1× bestätigt |
| OnLogMessage(ILogMessage) | Tracks the ready check from the game's log messages: one begun by anyone opens it, its completion closes it. Works in every client language. | beschrieben |
| OnTerritoryChanged(uint) | A check left behind in another area ends without its completion message (19:02:24 to 19:02:45 on 09.12.2026). | 1× bestätigt |
| OpenedOn(TargetResult) | The enemy not fighting yet that the action reaches: its target, or one in its area (an area around the player has the player as target). | 1× bestätigt |
| OpenText | "pull: RSR opened" names whether a check was open, and for how long. | 1× bestätigt |
| ReadyCheckOpen | Whether a ready check is open: begun, and not yet complete, left behind in another area or ended by a fight. | 1× bestätigt |

## PvPDamageTaken

The share of a hit a PvP target takes under its statuses: 0.5 under Rampart, 1.25 under Rampage (concept 25, "PvP: Wechselwirkungen und Synergien", A1489). The status sheet states only the direction ("Damage taken is increased"); the text of the PvP action that grants the status states the figure. Both are joined by the status' name, once a session, from the client's English sheets, so a patch that changes a figure needs no change here. Guard counts only once it is halved ( GuardHalved): a target under full Guard is chosen only by an action that ignores, removes or halves it. A status whose figure no text states counts as 1, and so does every status until the sheets are read. (1× bestätigt)

[PvPDamageTaken.Counter.cs](../../RotationSolver/Engine/Helpers/PvPDamageTaken.Counter.cs) · [PvPDamageTaken.Guard.cs](../../RotationSolver/Engine/Helpers/PvPDamageTaken.Guard.cs) · [PvPDamageTaken.cs](../../RotationSolver/Engine/Helpers/PvPDamageTaken.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AnotherWithin(float, IBattleChara) | True when an enemy other than the target stands within the range (yalms) that the player could hit instead: it counters no attack and is not under a full Guard. | beschrieben |
| AtItsPeak(uint, IBattleChara) | Whether actionId gains nothing more by waiting for target to lose HP: it defeats him, or he stands where its text puts its highest potency (concept 25, "PvP: Jobs", A1501). | 1× bestätigt |
| Changes() | Returns the PvP damage-taken table by status id, or null until it is read. The first call starts the reading in the background; if that fails, it stays null for the session. | beschrieben |
| CounterPays(uint, float, IBattleChara) | Whether actionId is worth its counter on target: it kills him and the player outlives the counter; or nobody else it may hit stands within range, it takes more than it costs, the counter puts no mark on the player and leaves him above the … | 1× bestätigt |
| DamagePerPotency | The player's damage per potency, from his own hits with the target's statuses taken out; one HP a potency before the first (concept 25, "PvP: Limit Break", A759). | **verlässlich** |
| DamageToKill(IBattleChara, bool) | The damage that takes target down: its HP and barrier over its factor. A halved Guard is left out for an action that ignores or removes Guard ( throughGuard). | 1× bestätigt |
| DiesToAllHisHp(IBattleChara) | Whether damage equal to all of his maximum HP defeats target: nothing reduces it, a barrier absorbs it (Zantetsuken; concept 25, "PvP: Limit Break", A1492). | 1× bestätigt |
| FactorOf(IBattleChara) | The factor on the player's damage against target; 1 outside PvP. Kept for the frame: the target choice of every action asks for the same enemies. Game thread. | 1× bestätigt |
| Figure(Match) | = float.Parse(match.Groups\["value"\].Value, CultureInfo.InvariantCulture) | abgeleitet |
| GrantedBy(string, uint, string, string, bool) | Where an action's text states what the status does: under its own heading ("Catalyze Effect: ..."), in the text of the action of the same name (Rampart), or after the sentence that grants it ("Grants Protect to self ..."). | 1× bestätigt |
| GuardHalved(IBattleChara) | Whether the Guard target stands under is halved: by an own hit that said so, or by a status of such an action - anyone's - that is younger than the Guard. One put on before it raised the damage taken and leaves the Guard whole. Game thread. | 1× bestätigt |
| GuardLeft(IBattleChara) | Returns the seconds left on the target's PvP Guard, the longest of its statuses; 0 without one. | beschrieben |
| HalfGuard | Returns half of the share of damage Guard takes off (0 to 1), as Guard's own text states it: what a halved Guard still takes off, and what halving it frees. 0 until the texts are read. | beschrieben |
| IndexOrEnd(string, string, int) | Returns the position of a part in the text from the given index on, or the text's length when it does not occur. | beschrieben |
| IsActionOf(string, string) | Rampart grants Rampart, Hissatsu: Chiten grants Chiten. | 1× bestätigt |
| Kills(uint, IBattleChara) | Whether actionId defeats target with its stated potency, by the share of HP its text names, or by taking all of it - that one asks for its own condition elsewhere (Kuzushi). | 1× bestätigt |
| NoteOwnHit(uint, ulong) | Notes the targets under Guard an own action hit that halves it. Game thread, from the effect handler. | 1× bestätigt |
| Read() | Builds the PvP damage-taken table from the client's English action and status texts, joined by the status name; statuses without a stated figure are left out. | beschrieben |
| ReadCounter(uint, string, List\<(uint Id, string Name, string Text)\>) | Looks for the PvP action that states a countering status' figure and stores its counter potency and whether it also marks the attacker; stores nothing when the status counters no attack or no text states a figure. | beschrieben |
| Seconds(string) | Returns the first duration a text states ("Duration: 10s") in seconds; 0 when it states none. | beschrieben |
| Share(float) | = percent / 100f | abgeleitet |
| VulnerabilityWorth(uint, IBattleChara) | Returns what an action's vulnerability brings on a target in seconds of one attacker's damage: attackers (members targeting it, plus the player) times its share times the seconds it adds. | beschrieben |

## PvPDamageTaken.Change

How a status changes the damage its bearer takes in PvP: share per stack (positive for more damage), most stacks, whether only its caster's hits count, the granting action, whether it halves Guard, and its duration in seconds. (beschrieben)

[PvPDamageTaken.cs](../../RotationSolver/Engine/Helpers/PvPDamageTaken.cs)

## PvPDamageTaken.Grant

What one action text says about a status: how reliable the place is where it stands, the stated percent, the most stacks, the action and its whole text. (beschrieben)

[PvPDamageTaken.cs](../../RotationSolver/Engine/Helpers/PvPDamageTaken.cs)

## PvPDamageTaken.Place

Where an action states what a status does; the first named place wins. (1× bestätigt)

[PvPDamageTaken.cs](../../RotationSolver/Engine/Helpers/PvPDamageTaken.cs)

## RaiseProtection

What the raise protection (Transcendent, status 418) is worth right now: which announced hit on the player lands while it lasts, and which lands after it (concept 11, "Nach der eigenen Wiederbelebung", A539). The protection ends with the first action the player begins - a cast at its start, an instant, an item, the mount - so it is worth something only against hits that land before he acts. Measured in 896 windows of 29 fight logs: an enemy action reached the bearer in 133 while it lasted, 98 of them announced by a cast of the same action. Detection only: no option, no threshold. Whether the protection is spent is the dispatch's decision. (1× bestätigt)

[RaiseProtection.cs](../../RotationSolver/Engine/Helpers/RaiseProtection.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| FirstAfter(float, float, float) | Returns an announced hit on the player that lands after remaining seconds: the first such cast in the casters' order, else a BossModReborn raidwide, else its tankbuster, these two only within the window given. | beschrieben |
| FirstCast(float, bool) | A cast of an enemy aimed at the player, or one whose shape reaches him, listed or not. | 1× bestätigt |
| FirstCastWhere\`1(T, Func\<IBattleChara, ulong, float, T, bool\>) | The first enemy cast \`wanted\` takes - given the caster, the player's id and the seconds left - named for the trace. Over every caster of the enemy side, helpers and unlisted casts included (A750). | 1× bestätigt |
| FirstDodgeableWithin(float) | The first announced hit within remaining seconds the player could only avoid by moving: a stack or hit series marker on him, or an enemy cast whose shape reaches him and that is not aimed at him. | 1× bestätigt |
| FirstWithin(float) | The first announced hit that can land on the player within remaining seconds: a cast at him or reaching him that ends by then, a tankbuster or area marker on him - its moment is not known, so it counts as landing within -, or a … | 1× bestätigt |
| NoteHitOnPlayer(uint, float) | Notes that actionId hit the player for share of his maximum HP. The share is what the game reports, the part behind his barrier, so his HP alone tell whether he survived it (A1563). | 1× bestätigt |
| RaidwideHitsPlayer | Unless the prediction names whom it hits and leaves him out (A273). | 1× bestätigt |
| Remaining | Seconds the protection has left; zero when the player does not carry it. | 1× bestätigt |
| TankbusterHitsPlayer | True when BossModReborn's predicted tankbuster counts as one on the player: when its mask names him, or, without a mask, when he is a tank or the party has no tank. | beschrieben |

## ReflectionHelper

Finds public static properties and methods, and all methods, of a type together with its base types; the two list lookups are cached per type. (beschrieben)

[ReflectionHelper.cs](../../RotationSolver/Engine/Helpers/ReflectionHelper.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| GetAllMethodInfo(Type?) | Returns the methods of a type and of every base type, public or not, static or not, the type's own first. Inherited methods appear once per level, so the list holds duplicates. Cached; empty for null. | beschrieben |
| GetMethodInfo(Type?, string) | Returns the public static method of this name from the type or its nearest base that has it, or null, also for a null type. Throws for an empty name. | beschrieben |
| GetPropertyInfo(Type, string) | Returns the public static property of this name from the type or its nearest base that has it, or null. Throws for a null type or an empty name. | beschrieben |
| GetStaticProperties\`1(Type?) | Returns the public static properties of a type and its bases whose value can be used as T, without obsolete ones, the type's own first. Cached; the array is shared. Empty for null. | beschrieben |

## ReportedDamage

Damage the game has reported on the player or a party member and not yet taken from his health (concept 09, "Ein gemeldeter Treffer, der tötet", A617; concept 07, "Der gemeldete Treffer", A1276). The game reports a hit (its action effect) before it takes the health: measured over 690 hits on the player, the result came 0.58 s later in the median, within 1.34 s for 95 %, at the longest 3.6 s (ACT line 21/22 against line 37 of the same sequence). The client keeps the reported effects per character and marks each confirmed once its result arrives ( BattleChara.ActionEffectHandler.IncomingEffects, TargetConfirmed; ClientStructs 0adb2e5). This reads that list for the player and for every member of his party. The report names what is left after the barrier: over 4,765 hits on members behind one, the health alone fell by it in 4,580 (A1275). So it is held against the health, never against health and barrier. An entry counts until the game confirms it or the health has fallen by it since it was first seen. Each fall belongs to one entry, the confirmed one or else the oldest it covers, and lowers the health the others are held against: over 59,624 landed hits, one landing ended 4,902 others still on their way when each was held against the whole fall, 42 this way (A1537). One that never lands - damage past death, under an invulnerability - ends after a GCD, or after the longest wait from report to damage measured in this session where that is longer. What stood in the list when the reading began - on loading, after a death, in a new area - never counts: the server's sequence only rises. An action that hits one character several times lists each hit under the same sequence with its own target index, and each lands and is confirmed by itself (196 of 67,800 reports, A1582): an entry is the sequence and the index. This answers what is on its way; what to do about it is the tank rule's ( CustomRotation.InvulnerabilityAgainstReportedDeath) and healing's ( ObjectHelper.ReportedLoss). (1× bestätigt)

[ReportedDamage.cs](../../RotationSolver/Engine/Helpers/ReportedDamage.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| DamageOf(FFXIVClientStructs.FFXIV.Client.Game.Character.ActionEffectHandler.TargetEffects) | Returns the damage of all effects one action has on a target, in HP; 0 when it does none. | beschrieben |
| LongestWaitMs | How long an entry may stay unconfirmed: the longest wait measured in this session, never below a GCD - a small early maximum would end an entry before it lands. | 1× bestätigt |
| MeasureWait(long) | Raises the longest wait between a hit's report and its damage (milliseconds) seen this session, and traces a new maximum. | beschrieben |
| Pending | The damage reported on the player and not yet taken from his health, in HP. | 1× bestätigt |
| PendingOn(ulong) | The damage reported on this character and not yet taken from the health: the player or a party member, else 0. | 1× bestätigt |
| StateOf(IBattleChara, uint) | Where the effect of sequence stands in the client's list of who; an action that hits him several times is open until all its hits are confirmed. | 1× bestätigt |
| Update(bool) | Reads the client's list once per frame, on the game thread; the party's too where its list was read this frame ( party), as an older one may name a member who is gone. | 1× bestätigt |

## ReportedDamage.Seen

When each unconfirmed entry was first seen, and the health then, less what other entries took since: its landing is a fall by its amount. (1× bestätigt)

[ReportedDamage.cs](../../RotationSolver/Engine/Helpers/ReportedDamage.cs)

## ReportedDamage.Watch

One character's list. (1× bestätigt)

[ReportedDamage.cs](../../RotationSolver/Engine/Helpers/ReportedDamage.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Forget() | Drops everything known about this character's reported hits, so that the next reading starts from a new baseline. | beschrieben |
| Land((uint Sequence, byte Index), Seen, long) | This entry has landed: its fall of the health is spent for the others still on their way. | **verlässlich** |
| Read(IBattleChara) | Reads the game's list of hits reported on a character and sets Pending to the damage, in HP, not yet taken from his health. | beschrieben |
| TraceFatal(IBattleChara, long) | One line when the reported damage reaches the health, one for what came of it. By job, never by name. | 1× bestätigt |

## ReportState

Where a reported effect stands in the client's list ( ReportedDamage.StateOf). (1× bestätigt)

[ReportedDamage.cs](../../RotationSolver/Engine/Helpers/ReportedDamage.cs)

## RotationHelper

Display helpers for rotations: the colour of a rotation's name and cached lookups of its attributes, used by the windows. (beschrieben)

[RotationHelper.cs](../../RotationSolver/Engine/Helpers/RotationHelper.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| GetAttributes(ICustomRotation) | Returns the rotation class' Rotation attribute (name, combat type and further details), or null when it has none; cached per type. | beschrieben |
| GetColor(ICustomRotation) | Returns the colour of a rotation's name: grey when disabled, red once it has failed with an error, violet for an extra rotation, else white. | beschrieben |
| IsExtra(ICustomRotation) | True when the rotation's class carries the ExtraRotation attribute; cached per type. | beschrieben |

## SleepInterruptWatch

What a Sleep or Repose aimed at an enemy's cast did, as the fight shows it: whether it landed, whether the cast stopped or went on, and how long a sleep takes from the end of its cast to its effect (concept 08, "Ein gegnerisches Wirken stoppen"): can Sleep stop enemy casts, and which? No game text says that Sleep interrupts a cast. Its status (row 3) locks actions and movement as Stun (row 2) does, and a stun stops the cast of an enemy that is not immune (the tree's Low Blow rule); community sources say the same of Sleep (Final Fantasy Wiki: "Sleep can potentially be used to interrupt casting if the target is vulnerable to the status"). Traces over four days show it stopping casts the game marks uninterruptible, when it lands early enough (A334). What it learns is kept over every session, after the model of the learned area table: the enemy kinds that resisted a sleep as a status ( OtherConfiguration.SleepResistantKinds), and per enemy action the casts a sleep stopped and the ones that went off ( OtherConfiguration.SleepOutcomes). The conclusions - how long a sleep takes to stop a cast, how much of a cast it has to leave, which action it cannot stop - are worked out from those observations at each decision, so a later observation corrects an earlier conclusion instead of being shut out by it. Each outcome is a line in the defence trace. The three locks among them - a resistant kind, a sleep limit, an action a sleep did not stop - hold in the game version that saw them (concept 13, "Stufe 4", 4b): one from an earlier version, or from before stage 4, gets one try in the running one; a sleep that lands refutes the kind or the limit, one that stops a cast refutes the action. The marks for that are OtherConfiguration.SleepLocks, the logic SleepLockRules. Recognition and its own measure only; the rule that presses the sleep decides ( CustomRotation.StopEnemyCast). (1× bestätigt)

[SleepInterruptWatch.cs](../../RotationSolver/Engine/Helpers/SleepInterruptWatch.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AimAt(IBattleChara, IBaseAction, float, float, IReadOnlyList\<SleepLockKey\>) | The rule chose a sleep for this enemy's cast. Written to the trace once per cast; the effect of the sleep is matched against it. | 1× bestätigt |
| CanStillBeSlept(IBattleChara) | Whether a sleep could still land on enemy: nothing of this fight or session bars it ( IsOpenToSleep), and no stored lock on its kind stands - one taken over from an earlier game version counts as standing here; only the rule's own try … | 1× bestätigt |
| ConfirmLock(Action\<SleepLockMarks\>) | Records an observation that confirms a lock in the running game version, and saves the marks. | 1× bestätigt |
| ControlTakesHoldIn(IBaseAction, float, int) | Seconds from now that have to be left on an enemy's cast bar for action, a stun or a sleep, to stop the cast: the GCD still running, its own cast, the way to its effect and the time from there until the status stands, less what the cast … | 1× bestätigt |
| CountApplications(IReadOnlyList\<Observation\>) | Counts the sleeps that landed on each target of a sleep from any source - the player's or another player's - and refutes and saves a stored lock that said the sleep would not land. | beschrieben |
| Derive() | The hold time and the landing margin from the stored outcomes; again whenever an outcome was added or the table was loaded. | 1× bestätigt |
| Describe(IReadOnlyList\<SleepLockKey\>) | The locks a list of keys names, for the trace. | 1× bestätigt |
| HasStopped(uint) | True when a sleep has stopped this enemy action at least once, in this or an earlier session. | beschrieben |
| IsCastToStop(IBattleChara) | Whether a sleep is worth trying on enemy's cast: it is worth stopping ( IsCastWorthStopping), and the stored outcomes do not show that a sleep cannot stop the action ( IsUnstoppable). True for such a cast. | 1× bestätigt |
| IsCastWorthStopping(IBattleChara) | Returns whether an enemy's cast is worth stopping by any means: an area attack that reaches the party, from any enemy and even if sleeps failed on it; or, from an enemy in the fight, a cast marked interruptible, a single-target cast a … | beschrieben |
| IsKnownHarmful(uint) | Concept 08, "Andere schädliche Wirkungen" (A995): a cast whose landing was seen to strengthen or heal an enemy, in any shape, or to lay a harmful status on a member, on a single target - the debuff an area that misses the party does not … | 1× bestätigt |
| IsKnownStoppedOnOne(uint) | A cast on a single target - a debuff on one member - that a sleep has stopped before: known to be stoppable. | 1× bestätigt |
| IsOnOneTarget(uint) | An action on a single target: an area cast counts only while it reaches the party, and stopping one that reaches nobody costs a GCD for nothing. | 1× bestätigt |
| IsOpenToSleep(IBattleChara) | Whether nothing of this fight or session bars a sleep on enemy: not a boss (BNpcBase rank), no Sleep Resistance (row 1354, "Immune to sleep effects"), not of a kind a sleep could not reach this session, not worn down by repeated sleeps in … | 1× bestätigt |
| IsProvenStoppable(IBattleChara) | Whether a sleep is proven to stop this enemy's cast: one has stopped the action before. | 1× bestätigt |
| IsSleepAction(uint) | Whether actionId is the casters' Sleep or the healers' Repose. True for either. | 1× bestätigt |
| IsUnstoppable(uint) | Whether a sleep cannot stop actionId: it went off although a sleep had landed at least as long before its end as the longest a cut-off cast took to stop, and no cast of it was ever stopped. | 1× bestätigt |
| JobStop(IBattleChara, IBaseAction, float, float) | The rule chose the job's own stopper for this enemy's cast. Written to the trace once per cast. | 1× bestätigt |
| LandingMargin | Seconds of the enemy's cast a sleep has to leave when it lands: the most a sleep had left when a cast still went off, among the sleeps that came too late - those that landed sooner before the end than the longest a cut-off cast took to … | 1× bestätigt |
| LearnRefusal(ulong, string, uint, Observation) | Learns from a sleep that did not take. Resisted after earlier sleeps of the fight: stores the kind's sleep limit; resisted at the first: stores the kind as immune; otherwise the kind is not tried again this session. | beschrieben |
| LocksOn(IBattleChara, List\<SleepLockKey\>?, bool) | The stored locks on a sleep at enemy (concept 13, "Stufe 4", 4b): its kind resisted a first sleep; the sleeps that landed on it in this fight reached the limit learned for its kind, otherwise the lowest learned for any; and with withCast … | 1× bestätigt |
| LockSummary() | Returns the sleep locks for the trace's head line: for resistant kinds and sleep limits how many hold, are taken over and are refuted; for actions a sleep did not stop only how many hold and are taken over; plus the game version. | beschrieben |
| NoteLapse(IBattleChara?, string) | The rule did not choose the sleep this time, for reason: kept for the aim it had chosen it for, the first since the choice and the last, so a choice that lapses says why (concept 08, "Protokoll"). | 1× bestätigt |
| ObserveEnemyAction(ulong, uint) | An enemy's action resolved: if it is the watched cast, the sleep did not stop it. Called by the effect handler for every set from the enemy side, on the game thread. | 1× bestätigt |
| ObserveOwnSleep(uint, IReadOnlyList\<Observation\>) | The effect of the player's Sleep or Repose arrived: measures its lag, learns a resistance from every target that refused it - whether the rule chose the sleep or the player pressed it himself - and for the enemy it was aimed at starts … | 1× bestätigt |
| Record(uint, Action\<SleepReading\>) | Adds one outcome to the stored table and saves it, as the area table does after each rated hit. | **verlässlich** |
| RecordPress(uint, float) | Notes that the player pressed a sleep, the start of the time to its effect, and spends the one try in this game version on each taken-over lock the current aim tries, saving the marks. | beschrieben |
| RefuteLocks(IBattleChara, int) | A sleep that landed, from any source, refutes a lock that said it would not (concept 13, "Stufe 4", 4b): its kind stored as resistant, or a limit at or below the sleeps it had taken in this fight. | 1× bestätigt |
| RestNeededAtHit(uint, int) | Seconds an enemy's cast bar has to have left when actionId hits it for the stun or sleep to stop the cast: a cast stops when the status stands, not at the hit. | 1× bestätigt |
| TraceNotCast(Aim?) | A choice the GCD never carried out, with the reason the rule last gave for not choosing it again. | 1× bestätigt |
| Update() | Follows the player's own sleep cast and settles the watched cast. Called once per framework cycle. | 1× bestätigt |

## SleepInterruptWatch.Aim

The enemy cast the player's sleep is meant to stop: enemy, its kind, the action, when it ends and whether it can be interrupted; plus whether the sleep's cast has begun and which locks of an earlier game version it puts to the test. (beschrieben)

[SleepInterruptWatch.cs](../../RotationSolver/Engine/Helpers/SleepInterruptWatch.cs)

## SleepInterruptWatch.Observation

One target of the player's Sleep or Repose. (1× bestätigt)

[SleepInterruptWatch.cs](../../RotationSolver/Engine/Helpers/SleepInterruptWatch.cs)

## SleepInterruptWatch.Watch

A sleep that landed on an aimed enemy, followed to see whether it stops the cast: when it landed, how much of the cast was left, the expected end, and how early and under what the cast bar vanished. (beschrieben)

[SleepInterruptWatch.cs](../../RotationSolver/Engine/Helpers/SleepInterruptWatch.cs)

## SplatoonProjection

Concept 13, "Flächenanzeige: eine richtige Anzeige je Wirken" (A921): Splatoon's projection settings. Splatoon offers no interface for them, so they are reached through the plugin object ECommons' Splatoon connects to. All of it fails closed: settings that cannot be read count as "projection off, nothing blocked", and nothing is written. Runs on the framework thread, like Splatoon's own projection, so the lists never change under its loop. (1× bestätigt)

[SplatoonProjection.cs](../../RotationSolver/Engine/Helpers/SplatoonProjection.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Bind() | Reads the members once per connection to Splatoon; a reconnect may bring another build. | 1× bestätigt |
| Blacklisted(uint) | Whether the action stands in Splatoon's projection blacklist, his one list of what he does not want drawn. | 1× bestätigt |
| Block(IBattleChara, uint, uint) | Enters the cast's action into Splatoon's projection blacklist, as Splatoon's own button does. False when it stands there already or the settings cannot be written. | 1× bestätigt |
| Casts(List\<IBattleChara\>, uint) | True when any of the figures is casting this action now. | beschrieben |
| Config() | = Bind() && \_config != null ? \_config.GetValue(Splatoon.Instance) : null | abgeleitet |
| DrawsIn(uint) | Whether Splatoon's projection is on and draws in territory. | 1× bestätigt |
| HalfCone(Lumina.Excel.Sheets.Action) | Whether Splatoon draws the cone of act as a half circle: the three characters after "fan" in the omen's path are no number (Projection.DetermineConeAngle, A1480). | 1× bestätigt |
| MisreadRing(Lumina.Excel.Sheets.Action) | The ring Splatoon draws for act when it contradicts the game: Splatoon takes the omen's first pair of digits as the outer edge in yalms, the ring reaches as far as the action (BossModReborn's module code for every ring where the two … | 1× bestätigt |
| RaidwideSize | Circles of this reach or more Splatoon's projection leaves out as raidwides; float.MaxValue unread. | 1× bestätigt |
| ReleaseEnded(List\<IBattleChara\>?) | Takes the actions of Silence that none of casters casts out of the blacklist. | 1× bestätigt |
| Silence(IBattleChara, uint, uint) | Keeps the action out of the projection until ReleaseEnded finds no caster of it. | 1× bestätigt |
| TraceUnreadable(string) | Traces once that Splatoon's projection settings cannot be read, with the reason; later calls do nothing. | beschrieben |

## StaleFigures

Concept 03, "Dritte Invariante" (A827): at the start of each pass, every figure RSR still holds from an earlier frame that is no longer the figure of its object table slot is dropped, before anything reads it. Within a pass no figure leaves the table, so what remains is valid for the pass. Lists that the pass rebuilds lose nothing they would keep; lists read without being rebuilt - RSR off, a skipped pass - no longer hand out a figure that is gone. (1× bestätigt)

[StaleFigures.cs](../../RotationSolver/Engine/Helpers/StaleFigures.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Prune() | Removes from every kept target list, and from the single targets such as interrupt, Provoke, raise and dispel, the characters that no longer exist in the game's object table, so that no rule reads a freed object. | beschrieben |
| Prune(List\<IBattleChara\>?) | \_ = figures?.RemoveAll(static figure =\> !figure.IsCurrent()); | abgeleitet |

## StatusCountdown

When a status on the player runs out, where the game speeds its countdown up (concept 03, "Status, unter denen nicht gehandelt werden soll", "Beschleunigte Frist", A1352). Althyk's Time and Tide lays the running status anew with another parameter and the time it had left; from then on the server counts it down five times as fast as shown. (1× bestätigt)

[StatusCountdown.cs](../../RotationSolver/Engine/Helpers/StatusCountdown.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Follow() | Compares the player's statuses with the previous reading to find a countdown the game has sped up, and works out its real end; one that outlasts it is read as shown from then on. Run once per frame; always returns true. | beschrieben |
| Left(in GameStatus) | Seconds until the player's status runs out: the shown time, or less while the game counts it down faster. | 1× bestätigt |
| ParamSaysNothingElse(uint) | True when the status sheet gives the status's parameter no meaning of its own - no stacks, no strength of an effect -, so a change of it can tell a sped-up countdown. False for any other status and without a sheet row. | beschrieben |
| Update() | Once per update, asked or not: the change shows only against the reading before it. | 1× bestätigt |

## StatusCountdown.Hurried

A status whose countdown the game has sped up: since when, the seconds shown then, and when it really runs out. (beschrieben)

[StatusCountdown.cs](../../RotationSolver/Engine/Helpers/StatusCountdown.cs)

## StatusCountdown.Laid

By its source too: the same status laid by two enemies stands twice, each with its own parameter and time. (1× bestätigt)

[StatusCountdown.cs](../../RotationSolver/Engine/Helpers/StatusCountdown.cs)

## StatusHelper

The helper for the status. (1× bestätigt)

[StatusHelper.FacingHold.cs](../../RotationSolver/Engine/Helpers/StatusHelper.FacingHold.cs) · [StatusHelper.GroupBurst.cs](../../RotationSolver/Engine/Helpers/StatusHelper.GroupBurst.cs) · [StatusHelper.HealTarget.cs](../../RotationSolver/Engine/Helpers/StatusHelper.HealTarget.cs) · [StatusHelper.Invulnerability.cs](../../RotationSolver/Engine/Helpers/StatusHelper.Invulnerability.cs) · [StatusHelper.Lasting.cs](../../RotationSolver/Engine/Helpers/StatusHelper.Lasting.cs) · [StatusHelper.PvP.cs](../../RotationSolver/Engine/Helpers/StatusHelper.PvP.cs) · [StatusHelper.Raise.cs](../../RotationSolver/Engine/Helpers/StatusHelper.Raise.cs) · [StatusHelper.Removable.cs](../../RotationSolver/Engine/Helpers/StatusHelper.Removable.cs) · [StatusHelper.Tables.cs](../../RotationSolver/Engine/Helpers/StatusHelper.Tables.cs) · [StatusHelper.TankProtection.cs](../../RotationSolver/Engine/Helpers/StatusHelper.TankProtection.cs) · [StatusHelper.Universal.cs](../../RotationSolver/Engine/Helpers/StatusHelper.Universal.cs) · [StatusHelper.cs](../../RotationSolver/Engine/Helpers/StatusHelper.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AnyOutlasts(IBattleChara, float, ReadOnlySpan\<StatusID\>) | Whether any of statusIDs on battleChara is still up after seconds: the longest counts, since each protects by itself, where StatusTime names the shortest (concept 07, "Geschützte zuletzt: das Vorzeichen der Schutzprüfung", A1695). | beschrieben |
| AnyPartyMemberHasStatus(bool, ReadOnlySpan\<StatusID\>) | True when any party member, the player included, carries one of the statuses; with isFromSelf only those put on by the player or what he owns. | beschrieben |
| AnyStatusMatches(IBattleChara?, bool, ReadOnlySpan\<StatusID\>) | True when the character carries one of the statuses; with isFromSelf only one put on by the player or something he owns, and false without a player. | beschrieben |
| CanBeHealed(IBattleChara) | True when the target has no NoNeedHealingStatus (an invulnerability) lasting beyond 2 GCDs; of several the longest counts. The list holds genuine invulnerabilities only; what blocks healing outright is HealingIneffectiveStatus. | beschrieben |
| CanDispel(in GameStatus, float) | = status.StatusId != 0 && status.RemainingTime \> minRemaining && TryGetStatusRow(status.StatusId, out var row) && row.CanDispel | abgeleitet |
| CanDispel(IStatus) | True while the status can be dispelled and has more left than one second beyond the rest of the GCD; false for null and for one that runs out sooner. | beschrieben |
| CanStatusOff(IStatus) | = status != null && status.GameData.IsValid && status.GameData.Value.CanStatusOff == true && status.RemainingTime \> 1 + DataCenter.DefaultGCDRemain | abgeleitet |
| Carries(IBattleChara, Func\<uint, bool\>) | Whether battleChara carries a status for which isOfKind holds; the one loop for such questions, used by tank protection, healing targets, raise, PvP and deep dungeons (concept 24). | 1× bestätigt |
| CarriesDamageUp(IBattleChara) | Whether battleChara carries any damage-up status. | 1× bestätigt |
| CarriesTankbusterVulnerability(IBattleChara) | Whether battleChara carries what makes the next tankbuster hit harder. | 1× bestätigt |
| CarriesVulnerabilityUp(IBattleChara) | Whether battleChara carries any vulnerability debuff. | 1× bestätigt |
| ContainsId(uint, ReadOnlySpan\<StatusID\>) | True when the id is one of the statuses given. | beschrieben |
| CounteredAttacks(uint) | Which attacks this status turns back on whoever makes them, by its own text in the English status sheet: spikes, counters and reflections (concept 03, "Gegner mit Stacheln", A571, A588). | 1× bestätigt |
| DeathStillLikely(IBattleChara, float) | Is the fall to zero still the likely continuation for a bearer at this health? | 1× bestätigt |
| DiesToAnyHit(uint) | Whether the next damage kills the bearer of this status, by its own text in the English status sheet: "Turned into stone. | 1× bestätigt |
| DoomNeedHealing(IBattleChara) | True when the target, looked up anew in the object table, carries a status only full healing ends: a Doom of DoomHealStatus, or any status whose text says it ends once fully healed (Gradual Petrification, Accretion, True Walking Dead). | beschrieben |
| EndsInDeath(StatusID) | True when the status's English text contains "KO" or "death". | beschrieben |
| EndsWhenFullyHealed(uint) | Concept 07, "Reinigung oder Heilung" (A573): whether this status ends only once its bearer is fully healed, by its own text in the English status sheet ("Effect dissipates once fully healed": Doom 1769 and 5473, Gradual Petrification 1628 … | 1× bestätigt |
| FacingBoundOf(uint) | Returns how a status binds the player's facing: Order for those of the fixed list FacingThrowStatus, whose text does not say so, otherwise by its English text; none when the sheet cannot be read. | beschrieben |
| ForgetRunOut(DateTime, float) | Forgets remembered status ends that lie more than one GCD in the past. | beschrieben |
| FullHealingDeadline(IBattleChara) | Seconds until character dies of a status only full HP ends - Doom 1769 and 5473, True Walking Dead -; float.MaxValue without one (concept 07, "Der letzte Ausweg", A1646). | 1× bestätigt |
| GetStatuses(IBattleChara?) | Returns the character's status slots in use, straight from game memory without a copy; empty for an invalid character. Slots can hold id 0, and the span must not be kept beyond the frame. | beschrieben |
| GetStatusName(StatusID) | Returns a status' name in the client's language; empty when it has no row. | beschrieben |
| HasApplyStatus(IBattleChara, ReadOnlySpan\<StatusID\>) | Checks if the specified battleChara currently has any of the statuses being applied, as tracked by DataCenter.ApplyStatus during effect time. | 1× bestätigt |
| HasEnemyInWeaponskillReach(IBattleChara) | Reach is the game's range for Hard Slash, his basic weaponskill, hitbox to hitbox. | **verlässlich** |
| HasHealerReadyFor(IBattleChara) | True when a living healer of the party, the player included, stands within Cure range of the member and can act; the player does not count while his healing is punished. | beschrieben |
| HasInvincibleStatus(IBattleChara) | True when the character carries a status that makes it invulnerable, by the game's own text or by the player's list of invincible statuses. | beschrieben |
| HasKnownOccultWeakness(uint) | True when the built-in table of the Occult Crescent zone the player is in lists a weakness for this enemy name id; false elsewhere. Learned weaknesses do not count here. | beschrieben |
| HasKnownOccultWeakness(uint, StatusID) | True when this status is a known weakness of the enemy: listed for the Occult Crescent zone the player is in, or learned from fights. | beschrieben |
| HasLearnedOccultWeakness(uint, StatusID) | Whether Occult Libra once showed status on this kind of enemy (concept 03, "Gelernte Elementarschwächen", A1293). The hand-kept tables answer first; this one covers the enemies they leave out. | 1× bestätigt |
| HasPriorityStatus(IBattleChara) | True when the character carries a status of the player's priority list; false when the list is empty. | beschrieben |
| HasRemovableBenefit(IBattleChara, float) | Whether the enemy carries a removable benefit that lasts longer than this many seconds. | 1× bestätigt |
| HasStatus(IBattleChara, bool, ReadOnlySpan\<StatusID\>) | Returns whether the character has any of the statuses, or an own action just used is still putting one on it; isFromSelf counts only those from the player or his pets and summons. | beschrieben |
| HasStatusEndedByFullHealing(IBattleChara) | A573: whether the character carries a status that ends only at full HP. | 1× bestätigt |
| HealOverTimeLeft(IBattleChara) | How long the heal over time running longest on battleChara lasts, from any source - the healer's, the co-healer's, a tank's own (Aurora), a ground effect's (Kerachole); float.MaxValue while an action that lays one is on its way to it, or … | 1× bestätigt |
| HoldsActionsUntilCleansed(StatusID) | Concept 07, "Reinigung oder Heilung" (A1366): whether this status keeps its bearer from his actions, by its own text in the English status sheet - a stun, a paralysis, a petrification, Amnesia, which takes a tank's abilities and with them … | 1× bestätigt |
| HoldsInPlaceUntilCleansed(StatusID) | Concept 07, "Festgesetzt vor dem nächsten Angriff" (A1642): whether this status keeps its bearer from acting and walking, by its own text in the English status sheet - a petrification, a stun, a Deep Freeze. | **verlässlich** |
| IconOf(StatusID) | The icon the client's status sheet gives this status; one no status has when it cannot be read. | 1× bestätigt |
| IdsByName(Func\<string, bool\>) | Returns the ids of all statuses whose English identifier in the code meets the condition; it looks at the names, not at the game's sheet. | beschrieben |
| IdsByNamePrefix(string\[\]) | = IdsByName(name =\> Array.Exists(prefixes, prefix =\> name.StartsWith(prefix, StringComparison.Ordinal))) | abgeleitet |
| ImperviousThrough(IBattleChara, float) | Whether battleChara stands under an ImperviousStatus that is still up in seconds. | beschrieben |
| InDeathTriggerWindow(IBattleChara) | Whether battleChara is inside a death-triggered window that still has room for the death to arrive - that is, DeathTriggeredStatus is up and not about to expire. | beschrieben |
| InvulnerableThrough(IBattleChara, float) | Whether battleChara stands under an InvulnerabilityStatus that is still up in seconds. | beschrieben |
| IsAnyHealOverTime(StatusID) | Whether this status heals over time for the heal thresholds: by its own text ( IsHealOverTime), or as one of AreaHots and SingleHots - kept as the fallback for a status whose text says it another way and for a sheet that cannot be read. | 1× bestätigt |
| IsApplyingStatus(ulong, ReadOnlySpan\<StatusID\>) | = DataCenter.ApplyStatus.TryGetValue(objectId, out var statusId) && ContainsId(statusId, statusIDs) | abgeleitet |
| IsCrowdControlImmune(IBattleChara) | Whether the character carries a status that nullifies the crowd control Purify lifts. | 1× bestätigt |
| IsDamageOverTime(ReadOnlySpan\<StatusID\>) | Whether any of these statuses deals damage over time, by its own text in the English status sheet ("Sustaining damage over time.", "Toxins are causing damage over time.", "Sustaining lightning damage over time."). | 1× bestätigt |
| IsDamageUp(uint) | The game's "damage dealt is increased" statuses - Damage Up, Physical and Magic Damage Up - by the generator's names from the status sheet, as IsVulnerabilityUp does for the debuffs. | 1× bestätigt |
| IsDangerous(in GameStatus, float) | True when a debuff that can be dispelled and lasts longer than minRemaining (seconds) should go first: it ends in death, has more than two stacks, runs longer than 20 seconds or is on the dangerous list. | beschrieben |
| IsDangerous(IStatus) | Check if the status needs to be dispelled immediately. True if the status needs to be dispelled, otherwise false. | 1× bestätigt |
| IsDeathCounter(uint) | Concept 03, "Tödlicher Zähler" (A990): a status whose English text says the counter kills when it reaches zero - 22 rows of the sheet on 29.11.2026, Doom among them - that Esuna cannot end ( CanDispel) and healing to full HP does not end … | 1× bestätigt |
| IsFromPlayer(in GameStatus, ulong) | Whether status comes from the player or from an object the player owns or has owned in this area - the test SourceId == playerId \|\| SourceObject?.OwnerId == playerId, without a search of the object table per status, and true still after … | 1× bestätigt |
| IsHealingArea(StatusID) | Whether this status is a healing area on the ground, by its own text in the English status sheet ("A veil of succor is healing party members in the area.": Asylum, Sacred Soil, Collective Unconscious). | 1× bestätigt |
| IsHealOverTime(StatusID) | Whether this status heals over time, by its own text in the English status sheet ("Regenerating HP over time.", "Self and nearby party members are regenerating HP over time.") - 84 statuses of every job, the healers' and the tanks' own … | 1× bestätigt |
| IsInvincible(IStatus) | Check if the status is invincible. True if the status is invincible, otherwise false. | 1× bestätigt |
| IsInvincibleByRemovableOnly(IBattleChara) | Whether this enemy is invulnerable, and by nothing but statuses an action can remove. | 1× bestätigt |
| IsInvincibleStatus(uint) | = TellsInvulnerability(statusId) \|\| IsListedInvincible(statusId) | abgeleitet |
| IsKeptFromActing(IBattleChara) | True when the character carries a status that locks its actions, however long it lasts. | beschrieben |
| IsListedInvincible(uint) | Whether the list of invulnerable statuses holds this one as invulnerability. | 1× bestätigt |
| IsOccultWeaknessStatus(StatusID) | = Array.IndexOf(OccultWeaknessStatuses, status) \>= 0 | abgeleitet |
| IsPlayerOrOwned(ulong, ulong) | Whether objectId is the player or an object the player owns or has owned in this area - pet, summons, companions -, read from the same ids as the "from self" test of the statuses. | 1× bestätigt |
| IsPriority(IStatus) | Check if the status is a priority. True if the status is a priority, otherwise false. | 1× bestätigt |
| IsRemovableBenefit(uint) | Whether an action that "removes one beneficial status from target" can take this one, by the client's status sheet: the column is still unnamed in the schema, and it is set for every benefit seen removed and for none seen to stay. | 1× bestätigt |
| IsStatusCapped(IBattleChara) | Determines if the specified battle character has reached the maximum number of status effects. true if the character's status list is at the cap (30 for players, 60 for NPCs); otherwise, false. | 1× bestätigt |
| IsTankbusterVulnerability(uint) | Whether a status makes the next tankbuster hit harder: a vulnerability, or a resistance down a tankbuster laid in this area ( NoteTankbusterStatuses). | 1× bestätigt |
| IsTether(IStatus) | True when the status sheet's unnamed column Unknown3 marks the status as a tether and it still runs longer than 1 s plus the rest of the GCD; a status shown without remaining time answers no. | beschrieben |
| IsVulnerabilityUp(uint) | The game's "damage taken is increased" debuffs, recognised by the names the generator gives them from the status sheet (Vulnerability Up, Physical and Magic Vulnerability Up) rather than by a hand-kept id list. | 1× bestätigt |
| LeftOrLasting(IBattleChara, in GameStatus) | Seconds left on status of bearer; float.MaxValue for one without an end, shown as 0 or less. | 1× bestätigt |
| LivingDeadLeft(IBattleChara) | Not pressed yet, all of it lies ahead: the plan asks before it draws Living Dead. | 1× bestätigt |
| LockActions(IStatus) | = status != null && status.GameData.IsValid && status.GameData.Value.LockActions == true && status.RemainingTime \> 1 + DataCenter.DefaultGCDRemain | abgeleitet |
| LockControl(IStatus) | = status != null && status.GameData.IsValid && status.GameData.Value.LockControl == true && status.RemainingTime \> 1 + DataCenter.DefaultGCDRemain | abgeleitet |
| LockMovement(IStatus) | = status != null && status.GameData.IsValid && status.GameData.Value.LockMovement == true && status.RemainingTime \> 1 + DataCenter.DefaultGCDRemain | abgeleitet |
| LocksActions(in GameStatus, float) | True when the status keeps its bearer from acting for longer than minRemaining seconds, by the game's sheet, its text or a few known ids; a remaining time of 0 counts as endless. | beschrieben |
| MinStatusRemainingTime(IBattleChara?, bool, ReadOnlySpan\<StatusID\>, out bool) | Returns the shortest seconds left among the character's matching statuses; MaxValue when none matches (found is false) or only endless ones do. One the client shows with a negative time comes back negative. | beschrieben |
| MinStatusStack(IBattleChara?, bool, ReadOnlySpan\<StatusID\>, out bool) | Returns the lowest stack count among the character's matching statuses; a status without stacks counts as 255, which is also returned with found false when none matches. | beschrieben |
| NoteOwnedObjects() | Brings the ids of the player's objects up to date: adds every object the player owns now, drops an id the table shows under another owner, and forgets them all when the player or the area changes. | 1× bestätigt |
| NoteOwnedObjectsWhileOff() | NoteOwnedObjects while RSR is off and no automatic start is set, at the pace the hostile list is built then: a familiar replaced in that time leaves its status standing, and turned on again, RSR would take a Carbuncle's Radiant Aegis for … | 1× bestätigt |
| NoteTankbusterStatuses(List\<uint\>) | Notes the resistance downs among applied, the statuses a tankbuster laid on a tank. | 1× bestätigt |
| NullifiedAttacks(uint) | Which attacks on its bearer this status nullifies, by its own text in the English status sheet: "Impervious to most physical attacks" (Blink 4849) physical ones, "Impervious to most attacks" (Excellence 3301, 5463) every one. | 1× bestätigt |
| NullifiesCrowdControl(uint) | Whether the status nullifies the crowd control Purify lifts, read from its English text: Guard and Swift ("All Stun, Heavy, Bind, Silence ... | 1× bestätigt |
| NullifiesEveryHit(uint) | A1221: whether this status nullifies any hit on its bearer, magic and other kinds included. | 1× bestätigt |
| NullifiesMagicHit(uint) | A1223: whether this status turns a magic hit away from its bearer - Reflect, and every status nullifying any hit. | 1× bestätigt |
| NullifiesPhysicalHit(uint) | A1221: whether this status nullifies a physical hit on its bearer. | 1× bestätigt |
| OutlastsNextHeal(IBattleChara, ReadOnlySpan\<StatusID\>) | Whether any of statusIDs covers the next GCD and the one after it, the GCD in which a cast heal lands (concept 07, "Geschützte zuletzt: das Vorzeichen der Schutzprüfung"). | beschrieben |
| OutlivesHit(IBattleChara, float) | Whether no hit landing in landsIn seconds kills the bearer: Undead Redemption keeps the HP at 1 or more for 10 s. | 1× bestätigt |
| PlayerAbilitiesLocked(out float) | Whether the player can use no ability right now, and for how much longer: a status that holds every action as LocksActions reads it - LockActions in the client's status sheet (a stun, sleep, petrification and some 260 others), Out of the … | 1× bestätigt |
| PlayerCanBeHealed() | True when the player has no NoNeedHealingStatus (an invulnerability) lasting beyond 2 GCDs; the longest counts. False without a player. | beschrieben |
| PlayerDoomNeedHealing() | True when the player carries a status only full healing ends: a Doom of DoomHealStatus, or any status whose text says it ends once fully healed (Gradual Petrification, Accretion, True Walking Dead). | beschrieben |
| PlayerHasApplyStatus(ReadOnlySpan\<StatusID\>) | Checks if the player currently has any of the statuses being applied, as tracked by DataCenter.ApplyStatus during effect time. true if any of the specified statuses are currently being applied to the character; otherwise, false. | 1× bestätigt |
| PlayerHasStatus(bool, ReadOnlySpan\<StatusID\>) | Returns whether the player has any of the statuses, or an own action just used is still putting one on him; isFromSelf counts only those from him or his pets and summons. False without a player. | beschrieben |
| PlayerHealingPunished() | Whether a heal from the player would be punished or wasted right now: Scalebound (1495: "unable to heal wounds via any method save mega potions"), or Shackled Healing (4564: "Use of HP-restoring actions will inflict Shackles of Penitence … | 1× bestätigt |
| PlayerInDeathTriggerWindow() | True while the player is under Living Dead with time left for the death to come: more than two GCDs remain, or he is low enough that it is still likely. | beschrieben |
| PlayerStatusStack(bool, ReadOnlySpan\<StatusID\>) | Gets the lowest stack count among the given statuses on the player; 255 while one was only just applied or shows no stack figure, 0 when he carries none of them. | beschrieben |
| PlayerStatusTime(bool, ReadOnlySpan\<StatusID\>) | Returns the seconds left on the player's earliest-ending matching status, without taking off the GCD's rest; 0 when there is none or it has just run out; float.MaxValue for one shown at 0 because it has no end, and while one is just being … | beschrieben |
| PlayerWillStatusEnd(float, bool, ReadOnlySpan\<StatusID\>) | True when none of the statuses will be on the player any more in time seconds: none is there now, or the one ending first ends by then. False while one is just being applied or has no end. | beschrieben |
| PlayerWillStatusEndGCD(uint, float, bool, ReadOnlySpan\<StatusID\>) | True when none of the statuses will be on the player any more in gcdCount GCDs plus offset seconds: none is there now, or the one ending first ends by then. False while one is just being applied or has no end; False without a player. | beschrieben |
| RaisesDamageDealt(StatusID) | K3 (A904): whether this status raises a member's damage as a raid buff does, by its own text in the English status sheet - damage dealt, critical hit rate or direct hit rate increased. | **verlässlich** |
| RaisesDamageTaken(StatusID) | K3 (A904): whether this status on an enemy raises the damage it takes - "Damage taken is increased.", "Rate at which critical hits are taken is increased." - by its own text in the English status sheet. | 1× bestätigt |
| ReflectsMagic(uint) | A1223: whether this status turns magic away and nothing else - Reflect, whose rate is measured. | 1× bestätigt |
| RestrictsResurrection(uint) | Concept 11, "Tote, die nur die Wiederbelebung des Inhalts aufhebt" (A616): whether this status lets only the duty's own means raise its bearer, by its text in the English status sheet - "making resurrection by certain means impossible" … | 1× bestätigt |
| StatesInvulnerability(uint) | Whether this status keeps all damage from its bearer, by its own text in the English status sheet: a statement ending in "to all damage." or "to all attacks." (Magitek Field 1444, Sapling's Crown 4723). | 1× bestätigt |
| StatusNameOf(uint) | The name of a status in the client's language, empty without a row (A864: the sheet's row read safely, as every other status reader does). | 1× bestätigt |
| StatusOff(StatusID) | Removes the specified status from the player by the /statusoff chat command, only while RSR is active and he has it; otherwise does nothing. | beschrieben |
| StatusStack(IBattleChara, bool, ReadOnlySpan\<StatusID\>) | Returns the lowest stack count among the matching statuses on the character; 0 when there is none, 255 while one is just being applied and for a status that carries no stack number. | beschrieben |
| StatusTime(IBattleChara, bool, ReadOnlySpan\<StatusID\>) | Returns the seconds left on the character's earliest-ending matching status, without taking off the GCD's rest; 0 when there is none or it has just run out; float.MaxValue for one shown at 0 because it has no end, and while one is just … | beschrieben |
| StopsRegeneration(uint) | Concept 07, "Heilung außerhalb des Kampfes" (A1647): whether this status turns the natural regeneration off, by its own text in the English status sheet - the Auto-heal Penalty of deep dungeon floors. A sheet that cannot be read answers no. | 1× bestätigt |
| TankbusterVulnerabilityRemaining(IBattleChara) | Seconds the longest status that makes the next tankbuster hit harder ( IsTankbusterVulnerability) still runs on battleChara: 0 without one, float.MaxValue for one that names no end. | 1× bestätigt |
| TellsInvulnerability(uint) | Whether the client's sheet tells that this status makes invulnerable, by its icon or its text. A status of the built-in list is left to that list: a player who took it out attacks its bearer. | 1× bestätigt |
| TextHolds(System.Collections.Concurrent.ConcurrentDictionary\<uint, bool\>, StatusID, System.Text.RegularExpressions.Regex) | True when the status' English effect text matches the wording and does not describe a sleep; false when the sheet cannot be read. Answers are kept in the table given, failures included. | beschrieben |
| TextSays(System.Collections.Concurrent.ConcurrentDictionary\<uint, bool\>, StatusID, string) | Whether the status's own text in the English sheet holds the phrase, once per status and phrase. | 1× bestätigt |
| TextSaysAny(uint, string\[\]) | One read of the status's English text against several phrases; TextSays caches one phrase per status. | 1× bestätigt |
| TimedStatusLeft(IBattleChara, uint) | Seconds left on a timed status as the client counts them, any source; 0 when it is not there or has counted out. | 1× bestätigt |
| TryGetStatusRow(uint, out StatusRow) | = (\_statusSheet ??= Service.GetSheet\<StatusRow\>()).TryGetRow(statusId, out row) | abgeleitet |
| TurnsWorseOnExpiry(StatusID) | Concept 07, "Reinigung oder Heilung" (A574): whether this status turns into something worse when it runs out, by its own text in the English status sheet - a Deep Freeze, a Sleep, a detonation. | 1× bestätigt |
| UnableToExecuteActions(uint) | Whether the status's own effect text in the client's English sheet says the bearer is "unable to execute actions", whatever language the client shows: Out of the Action without the LockActions flag, Fetters 3755, Bonds of Loathing and … | 1× bestätigt |
| WalkingDeadCarriedBySelfHeal(IBattleChara, out string) | Whether a Walking Dead bearer is still carried by his own attacks, and if not, why. | 1× bestätigt |
| WalkingDeadIsSecured(IBattleChara) | Whether the healing Walking Dead asks of darkKnight - his maximum HP within its ten seconds - is secured, so that the death his Living Dead waits for may come (concept 09, "Die Living-Dead-Rückhaltung", case 1b, A1324): he carries himself … | 1× bestätigt |
| WalkingDeadRisk(IBattleChara) | What leaves the healing of WalkingDeadIsSecured open; empty when it is secured. | 1× bestätigt |
| WillStatusEnd(IBattleChara, float, bool, ReadOnlySpan\<StatusID\>) | True when none of the statuses will be on the character any more in time seconds: none is there now, or the one ending first ends by then. False while one is just being applied or has no end. | beschrieben |
| WillStatusEndGCD(IBattleChara, uint, float, bool, ReadOnlySpan\<StatusID\>) | True when none of the statuses will be on the character any more in gcdCount GCDs plus offset seconds: none is there now, or the one ending first ends by then. False while one is just being applied or has no end. | beschrieben |
| Without(StatusID\[\], StatusID\[\]) | Returns the first list without the statuses of the second, in the same order. | beschrieben |

## StatusHelper.Laid

One status as laid: its bearer, its id and the object that put it on. Key for remembered end times. (beschrieben)

[StatusHelper.Lasting.cs](../../RotationSolver/Engine/Helpers/StatusHelper.Lasting.cs)

## StunWatch

What a stun on each enemy still does, as the fight has shown it: how often a stun landed on it, the last one that has not reached its status list yet, and whether the last attempt found it immune. The game halves a stun with each application until the target is temporarily immune (The Balance, White Mage Basic Guide, 02.10.2026: "halving its duration with each application until they become temporarily immune to stun"). It shows neither the count nor that immunity as a status: Stun Resistance (39, 1349, "Immune to stun effects") is the permanent immunity of certain enemies (xivapi). WrathCombo counts the applications itself for the same reason - a tool, not a game source. Reading a status that is not there cost the White Mage his Holy: an enemy that could no longer be stunned counted as fresh, and the next Holy was held for a stun that never came, in 134 of 180 decisions after a Holy (trace of 04-10 October, A272). What the fight shows instead, from every action set of any source: a stun applied to an enemy, an attempt the game reports as fully resisted, one it reports as without effect because a longer stun still runs - no immunity, and not counted - and an action that stunned before hitting an enemy without any of these. Over 26 logs every Holy on an enemy reported one of them (12,417 hits; concept 08, A1267). The count corrects itself. The halving needs the count since the last immunity ended, which no clock gives; when the stun shows up in the status list, its length at that moment says which application it was, and that replaces the count. An immunity ends the same way - the next stun that lands - or once the last landing is SecondsUntilFresh ago (A1547); an enemy no stun ever landed on stays immune. A stun lands well after the effect that announces it: 2.41 s in the median, 2.14 to 2.93 s between the 5th and 95th percentile. The delay is fixed per action and grows by LandingStep with each enemy the action hits (concept 08, A1686); it is measured in the running session, from a known start ( LandingDelay). Recognition only: no option and no threshold. The readers decide what a stun is worth. (1× bestätigt)

[StunWatch.cs](../../RotationSolver/Engine/Helpers/StunWatch.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Applications(IBattleChara) | How many stuns have hit enemy since it was last immune. The count, zero when none is known. | 1× bestätigt |
| CanStillBeStunned(IBattleChara) | Whether another stun could still land on enemy: it is neither permanently immune nor found immune by the last attempt, and its three stuns are not used up - or the wear of them has run out. | 1× bestätigt |
| HasLandedOnKind(IBattleChara) | Whether a stun has landed on an enemy of enemy's kind in this session. True once one landed. | 1× bestätigt |
| KnownDelay(uint) | The delay belongs to the action's animation; no sheet names it. From 29 recordings (concept 08, A1686). | 1× bestätigt |
| Land(ulong, Record, DateTime) | The oldest stun in flight has landed when an enemy without one shows a stun; its length there is the full one. | 1× bestätigt |
| LandingDelay(uint) | Seconds from the effect of actionId to the stun or sleep it puts on the first enemy it hits: a stun as last measured in this session; before that, and for a sleep, the delay known from recordings, zero for an action without one. Seconds. | 1× bestätigt |
| ListedStunLeft(IBattleChara) | Returns the seconds left on the enemy's longest listed stun; 0 without one or when the status list cannot be read. A stun without a timer is left out. | beschrieben |
| NoteDelay(Flight, float) | Stores the seconds between a stun action's hit and the first enemy showing its stun; of the enemies hit together the shortest counts, and a newer hit replaces the older figure. | beschrieben |
| Observe(uint, IReadOnlyList\<Observation\>) | Records what one action set did to stuns. Called by the effect handler for every set. | 1× bestätigt |
| SameActionInFlight(Record) | Another action's stun that hit since may be the one listed first; then neither the delay nor the count can be read from it. | 1× bestätigt |
| StunLeft(IBattleChara) | How long until enemy moves again: the stun in its status list, or one that hit it and is not listed yet, with the time it takes to land and the length the halving gives it. | 1× bestätigt |
| StunLeftBy(IBattleChara, uint, uint) | As StunLeft, but only a stun that first or second put on. Seconds. | 1× bestätigt |
| StunSecondsLeft(IBattleChara, float) | How long the stuns enemy still takes would hold it in sum, the next one at the length the halving gives it. Seconds; zero when none can land any more. | 1× bestätigt |
| Update() | Watches stuns in flight until they land, and forgets everything once the fight is over. Called once per framework cycle. | 1× bestätigt |

## StunWatch.Flight

A stun reported as put on, not in the status list yet. The game sets its length by what had landed when it hit: two that hit before the first landed both run at full length (4 s, 4 s, then 1 s). (1× bestätigt)

[StunWatch.cs](../../RotationSolver/Engine/Helpers/StunWatch.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Length | Halved with each application (The Balance): the n-th lasts base \* 2^-(n-1). | 1× bestätigt |

## StunWatch.Observation

One target of an action set, as far as stuns are concerned. (1× bestätigt)

[StunWatch.cs](../../RotationSolver/Engine/Helpers/StunWatch.cs)

## StunWatch.Record

What is known about the stuns on one enemy: how many landed since it was last immune, those still in flight, whether it is immune now, and since when the wear is counted. (beschrieben)

[StunWatch.cs](../../RotationSolver/Engine/Helpers/StunWatch.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Applications | = Landed + InFlight.Count | abgeleitet |
| Fresh | The wear of the earlier stuns is over: the enemy takes a stun of full length again. | 1× bestätigt |

## TankbusterForecast

Measures what a tankbuster now being cast at the player, a tank in combat, is expected to do to him against his HP and barriers that stand at impact; detection only, no option is applied. The figure needs an action the table has measured: a cast names it, or a marker on him with a hit learned after it; a BossModReborn prediction gives none. (beschrieben)

[TankbusterForecast.cs](../../RotationSolver/Engine/Helpers/TankbusterForecast.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AddLearnedCast(IBattleChara, float, float) | The learned hit as a cast for the plan. | 1× bestätigt |
| AimedAtOtherMember(ulong, ulong) | Whether a cast aimed at this object is aimed at a party member other than the player: then it is that member's. | 1× bestätigt |
| AttackTypeOf(uint) | = Service.GetSheet\<Lumina.Excel.Sheets.Action\>().TryGetRow(actionId, out var row) ? row.AttackType.RowId : 0u | abgeleitet |
| BarrierAt(IBattleChara, float, float) | The barrier counts only when it still stands at the horizon; the earliest barrier's end decides, so a short one beside a long one counts none, and one without a known status counts none. | 1× bestätigt |
| Casts | Returns every known tankbuster now being cast at the player, the soonest first, including a learned hit announced only by a marker on him. Always empty when he is no tank, is dead or is out of combat. | beschrieben |
| ClosestHitsOnPlayer | The fewest seconds between two tankbuster hits on the player in this fight, the parts of one tankbuster included; positive infinity before the second. Hits within one GCD of each other count as one. | **verlässlich** |
| FactsOfAction(uint) | The action's own statuses: where it lands, the statuses its effect text is tied to and its setting's TargetStatusProvide (The Blackest Night's barrier has no mitigation figure, only a status); on its user, its setting's StatusProvide - … | 1× bestätigt |
| Follow(uint, ulong, bool) | Starts the record of one of the tank player's own mitigations, barriers or invulnerabilities of known duration in combat, with how long an own copy of its statuses ran then, and drops expired records. | beschrieben |
| GivesInvulnerability(StatusID\[\]) | True when one of the statuses is an invulnerability. | beschrieben |
| IsLearned(uint) | True when the learned table knows this action as a tankbuster; false for actions known as party-wide and for figures learned only from casts at the enemy's own target. | beschrieben |
| IsRunning(int) | Whether the cast with serial is still coming at the player. | 1× bestätigt |
| LongestCopy(IBattleChara?, StatusID\[\], bool) | The longest any copy of the statuses still runs on chara, read from the status list itself - never the status a confirming packet predicts - and guarded; -1 when there is none or it has no end. | 1× bestätigt |
| LongestOwnCopy(IBattleChara, ulong, StatusID\[\], bool, float) | Returns the seconds left on the player's longest own copy of the statuses where the action lands: on himself, on the target, or with outward on any battle NPC. -1 when there is none; the search stops at the first above enough. | beschrieben |
| NextOnPlayerIn | Seconds until the next tankbuster on the player is due. | 1× bestätigt |
| Now | The clock of this forecast: high resolution, monotonic. | 1× bestätigt |
| OwnCopy(IBattleChara, StatusID\[\]) | The longest of the action's statuses an own copy of which runs on \<paramref name="chara"/\> - an action can put several on, of different lengths (Bloodwhetting and Stem the Flow), and the longest is its own. | 1× bestätigt |
| OwnPending(uint, bool) | For the gap between one of the player's own actions going out and its status showing: its latest record while the new status has not been seen yet - for at most one GCD while the server has not confirmed it; default once the status has … | 1× bestätigt |
| PlayerInvulnerableThrough(float) | Whether an invulnerability on the player - Hallowed Ground, Holmgang, Superbolide, Living Dead, Walking Dead or Undead Rebirth - is still up in seconds, so that it covers a hit landing then. | 1× bestätigt |
| PlayerInvulnerableThroughEveryCast() | Whether an invulnerability on the player outlasts every tankbuster now cast at him, each until its last hit ( Cast.Horizon). | 1× bestätigt |
| PruneStale() | Drops the casts whose source is no longer the figure of its slot (A827), at the start of each pass. | 1× bestätigt |
| RecordHitOnPlayer() | A tankbuster reached the player: a listed one, or any enemy action after a tankbuster marker on him. Called from the effect handler, on the game thread. | 1× bestätigt |
| RecordOwnAction(uint, ulong) | An action of the player went out, as the effect handler saw it: it confirms the press it belongs to, or - pressed by hand or by another tool - starts its own record. Called on the game thread. | 1× bestätigt |
| RecordOwnPress(uint, ulong) | RSR executed one of the player's actions ( BaseAction.Use succeeded). Called on the game thread. | 1× bestätigt |
| RecordRequest(ushort) | A request of the player left for the server without starting a cast ( ActionManagerEx: its sequence changed) - the moment the round trip and the spacing are measured from. | 1× bestätigt |
| RecordRequestAnswered(ushort) | The effect of one of the player's requests arrived and carries its sequence back: the round trip of the latest request, if it is that one. Called on the game thread. | 1× bestätigt |
| RecordStatusesSeen(IBattleChara) | Marks every execution whose new status shows: an own copy of what the action puts on its user, on the player (Holmgang, whatever it was aimed at), or of what it puts where it lands - on its target, or for an effect around the player … | 1× bestätigt |
| SecondsSince(long, long) | Seconds between two readings of Now. | 1× bestätigt |
| ShortestCopy(IBattleChara?, StatusID\[\]) | The shortest any copy of the statuses still runs on chara, read like LongestCopy: from the status list itself, guarded, copies without an end left out; -1 when there is none. | 1× bestätigt |
| SinceReading | Seconds since the last reading of the casts: what a reader has to take off their remaining time to compare it with a status or cooldown read now, on the same clock. | 1× bestätigt |
| TableKnows(uint, out bool) | Whether the table holds a reading of actionId that is no raidwide, and whether it knows it only from the landings of an enemy's cast at its own target, a tank ( TankbusterReading.AimedOnly, A452): the plan reads such a cast at the player … | 1× bestätigt |
| TookCastFor(uint) | Whether a cast of actionId was taken as coming at the player until at most one GCD ago - the time the hit needs to arrive after its cast. | 1× bestätigt |
| Trace(Cast) | One line per cast, written when it is first seen, so the file shows what the plan was built on. | 1× bestätigt |
| Update() | Rebuilds every frame the tankbusters coming at the player, the soonest measured one and whether he is impervious to all; measures the press spacing and marks own statuses that have shown. | beschrieben |

## TankbusterForecast.Cast

One tankbuster being cast at the player, and the figures on it. (1× bestätigt)

[TankbusterForecast.cs](../../RotationSolver/Engine/Helpers/TankbusterForecast.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Measured | Measured at all: the table has a figure for the action. | 1× bestätigt |

## TankbusterForecast.Execution

The player's own actions that put a status on, from RSR's press on (or, for one RSR did not press, from the server's confirmation): action, target, when (monotonic, so a clock change does not stretch anything), whether the server confirmed it, its statuses, how long an own copy of them still ran at that moment, and whether the new one has shown since. Kept while the effect can last. (1× bestätigt)

[TankbusterForecast.cs](../../RotationSolver/Engine/Helpers/TankbusterForecast.cs)

## TankbusterForecast.Pending

An own action pressed or gone out whose new status has not shown yet. (1× bestätigt)

[TankbusterForecast.cs](../../RotationSolver/Engine/Helpers/TankbusterForecast.cs)

## TankbusterHelp

Whether help from the player for another member's tankbuster is called for: the decision both the target selection ( ActionTargetInfo) and the check of an outward mitigation in the single defence ( BaseAction) read, so the two cannot disagree (concept 09, "Hilfe für das Ziel eines Tankbusters", A373). The facts come from DataCenter - whom a tankbuster is aimed at, whether he stands impervious past it, what the measured hit leaves him -; the options and thresholds are read here. (1× bestätigt)

[TankbusterHelp.cs](../../RotationSolver/Engine/Helpers/TankbusterHelp.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AimedHitCallsForDefence(IBattleChara, out string) | Whether a measured cast aimed at member, a member who is no tank, calls for a defence: by the same verdict as help for a measured tankbuster ( MeasuredHitCallsForNoHelp) - its share reaches a large shield's, or it would leave him under the … | 1× bestätigt |
| AimedHitCallsForDefenceInParty(bool) | Whether a measured cast aimed at the player, a non-tank, calls for a defence ( AimedHitCallsForDefence), or with members one aimed at any other party member - the help a healer gives (A540). | 1× bestätigt |
| EveryTankbusterIsCovered() | Whether a tankbuster is aimed at someone and everyone aimed at takes it covered: without help on the enemy he does not end in the critical class. | 1× bestätigt |
| IsTargetToProtect(IBattleChara) | A member a tankbuster is aimed at ( DataCenter.IsTankbusterAimedAt) who needs help from you for it. | 1× bestätigt |
| MeasuredHitCallsForNoHelp(IBattleChara) | True when another member's measured tankbuster needs no help from you: confirmed in this game version, below a large shield's share and leaving him at or above the single heal line; writes a trace line. | beschrieben |
| NeedsNothingFromYou(IBattleChara) | A member a tankbuster is aimed at whom IsTargetToProtect passed over, in the single defence the player has not commanded. | 1× bestätigt |
| OnlyForMembersNeedingNothing() | Whether the single defence is open for tankbusters that only reach members who need nothing from you: at least one tankbuster is aimed at a party member, every one of them at a member NeedsNothingFromYou, and no BossModReborn tankbuster is … | 1× bestätigt |
| OnlyProtectionHelps(IBattleChara) | Whether nothing but a barrier or mitigation keeps member alive: an enemy attacks him, he is in the critical class, and no heal reaches him (concept 07, "Heilung, die nur geschwächt ankommt", A1641). | 1× bestätigt |
| OnlyProtectionHelpsSomeone() | Whether a party member stands whom OnlyProtectionHelps. | 1× bestätigt |
| TakesTankbusterCovered(IBattleChara, bool) | True when a tankbuster on this member needs no help: the learned figure is confirmed and leaves him above the dying line or, for a tank, Rampart lasts until every hit has landed. False when he would fall below that line. | beschrieben |

## TankbusterMarkerWatch

Learns which tankbuster markers are not tankbusters (concept 09, "Tankbuster-Marker: Erkennung und Negativliste"): a negative list built in play once a marker is falsified as a tankbuster after the fact, stored safely. Every marker that the tankbuster paths catch on a party member opens a watch, for the area and boss it appears at: one path serves many fights (DataCenter.TankbusterMarkerKey, A338). An enemy action that reaches the marked member - damage of any amount, blocked, parried or swallowed by a barrier, or a hit turned away by invulnerability or evasion; auto-attacks excluded - confirms it. A watch that closes without such a hit falsifies the path, and it goes on the list; the recognition (DataCenter.UpdateTankbusterTargets, IsTankbusterVfxOn) then ignores it, and with it every reader of the two. The watch keeps running for listed paths: a later hit after the same marker takes the path off the list again. A wrong entry therefore costs one missed mitigation, on the next occurrence, and then corrects itself. That is the reason a single observation is enough where no hit has followed the marker in the area yet. Where one has, the first miss is only noted and a second in a row lists it (A1322): in 29 recordings 5 of 497 markers brought no hit while the enemy lived, all of paths that usually bring one. When a watch closes: once the marker has left the VFX queue - the queue decides how long a marker counts as announcing a hit, and the decision reads the same queue - and every enemy cast that ran while the marker stood has ended, plus one GCD for the hit to arrive. Both errors lean the safe way: a window that is too long lets other damage confirm a marker, so it stays a tankbuster, as before. A confirmed watch stays until its marker has left the queue, so the same marker does not open a second one (A340). Inconclusive, and dropped without a verdict: the marked member dead or gone when the window closes, the fight ending first, and an enemy of the marker's moment dead or no longer targetable: its hit did not come because it fell, which says nothing about the marker (A1632; 32 of the 39 markers without a hit). Detection and decision are kept apart: this records what the fight showed; the readers of the list decide what to do about it. (1× bestätigt)

[TankbusterMarkerWatch.cs](../../RotationSolver/Engine/Helpers/TankbusterMarkerWatch.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AllStillStand(ulong\[\]) | True when every one of these enemies still exists, lives and can be targeted; true for an empty list. | beschrieben |
| EnemiesNow() | Returns the object ids of all enemies in the hostile list at this moment. | beschrieben |
| HasLanded(VfxNewData) | True when the hit announced by this marker has arrived; false when it has not or the marker is not watched. | beschrieben |
| InQueue(IEnumerable\<VfxNewData\>, Watch) | True when the watch's marker is still in the queue of effects given. | beschrieben |
| IsOf(Watch, VfxNewData) | = watch.Target == vfx.ObjectId && watch.Seen == vfx.Time && string.Equals(watch.Path, vfx.Path, StringComparison.OrdinalIgnoreCase) | abgeleitet |
| IsWatched(VfxNewData) | True when this marker already has an open watch. | beschrieben |
| KeyOf(VfxNewData) | The entry the marker's watch was opened under - the boss of that moment -, else the one it would open now. | 1× bestätigt |
| Learn(Watch) | What hit after the marker, for the tank plan to meet the marker when no cast comes with it (concept 09, A340). | **verlässlich** |
| LearnAs(ulong, uint, uint) | The first hit after a marker on targetId, hitId, counts in the tankbuster table under key - the id of the cast it landed from (A454): learned as that, so the plan for a marker with no cast reads the whole series the table keeps there. | 1× bestätigt |
| LearnedHitOn(ulong, out uint, out float, out float) | The hit learned for a tankbuster marker standing on objectId (not on the list of markers without a hit), with the seconds left until it by the shortest learned time - the marker whose hit comes first when several stand. | 1× bestätigt |
| LongestEnemyCastRemaining() | The targetable enemies and the untargetable helpers: a helper often casts the hit a marker announces, and read from the hostile list alone the window closed one GCD after the marker left the queue, before such a hit (A334). | 1× bestätigt |
| NamedSeconds(string) | Returns the seconds a marker's effect path names until its hit; 0 when it names none. | beschrieben |
| RecordHit(ulong, uint, bool) | An enemy action that is not an auto-attack damaged targetId. | 1× bestätigt |
| SecondsInPath() | The seconds in a marker's path: "tank\_lockonae\_6m\_8s\_01x", "tank\_laser\_7sec\_lockon01p", "tank\_lockon04\_7sk1", "sharelaser2tank5sec\_c0k1". A radius ("6m") is none. | 1× bestätigt |
| StillDue(VfxNewData, double) | Whether a tankbuster marker on a party member still announces its hit after usual seconds, the time any marker is kept: until the hit has come, at most until one GCD past the longest of that time, the seconds its path names and the longest … | 1× bestätigt |
| Update() | Opens watches for new markers and settles the ones whose window has closed. Called once per framework cycle, on the game thread. | 1× bestätigt |

## TankbusterMarkerWatch.Watch

A tankbuster marker seen on a party member and followed until its hit comes or stays out: who, marker path, when, the enemies then, the end of running casts, and what hit after which delay. (beschrieben)

[TankbusterMarkerWatch.cs](../../RotationSolver/Engine/Helpers/TankbusterMarkerWatch.cs)

## TankbusterTable

Learns what each tankbuster does unmitigated - all hits of one cast on one tank and their span - and forecasts its share on a target now. Hits are scaled back by the mitigation that stood; unrated mitigation leaves the figure too low, never too high. Casts aimed at non-tanks go to a table of their own. Detection only: readers decide. (beschrieben)

[TankbusterTable.cs](../../RotationSolver/Engine/Helpers/TankbusterTable.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| CarriedVulnerability(IBattleChara, List\<uint\>) | True when the target carried a tankbuster vulnerability before this hit, leaving out the statuses the hit itself applied. | beschrieben |
| CastOf(IBattleChara, ulong, Lumina.Excel.Sheets.Action, bool, DateTime) | The followed cast a hit belongs to (concept 13, A454): its own id, else its name - a boss's visual cast and its hits share it -, aimed at the struck player or at none, whose window is open; the caster's own before another's, which counts … | 1× bestätigt |
| ClearCasts() | Stores the series still open - out of combat they are complete, but for a hit whose absorbed part is still to be known - and forgets the casts followed by UpdateCasts, with the rest of the target lists. | 1× bestätigt |
| CopyMeasured(List\<uint\>) | The actions of all measured tankbusters. | 1× bestätigt |
| DebuffCarrierOf(IBattleChara) | The enemy whose debuffs reduce the hits of attacker beside its own: for a figure nobody can target, the one enemy of its name that has been targetable in this area. | 1× bestätigt |
| Expire(DateTime) | Casts whose window has passed explain no further hit; a series whose window has passed is complete and stored. | 1× bestätigt |
| HardestVulnerabilityRatio() | The hardest a vulnerability is known to make a tankbuster: the greatest ratio of a figure under one to the same action's without; 0 while no action has both. | beschrieben |
| HpPool(IBattleChara) | The maximum HP modifier of the member's job against White Mage's, both from the job sheet: the same hit is a smaller share of a Dragoon's pool than of a mage's. | **verlässlich** |
| IsPartyWide(uint) | True when the action is on the area list: it has hit every party member at least once, so it is a raidwide, whatever the table holds for it. | beschrieben |
| KindOf(uint) | = AttackTypeKind.IsPhysical(attackType) ? DamageKind.Physical : AttackTypeKind.IsMagic(attackType) ? DamageKind.Magical : DamageKind.Other | abgeleitet |
| Later(FollowedCast, FollowedCast, DateTime) | Whether cast a ended its bar later before the hit than b; one whose bar has ended before one still running. | 1× bestätigt |
| LatestCast(ulong, uint) | The newest instance of a caster's cast of an action. | 1× bestätigt |
| LeastSeriesWindow | The least window a series stays open: the unhastened global cooldown by the sheet of a plain weaponskill, or the observer's own where it is longer. | 1× bestätigt |
| MaxHpRaise(IBattleChara, float) | By how much the target's maximum HP is raised (0.2 for +20 %) by statuses standing now and, with a horizon, still standing then - read from the effect texts of the actions that put them there ( DefensiveValue.MaxHp). Raises multiply. | 1× bestätigt |
| MayCount(IBattleChara, ulong, Lumina.Excel.Sheets.Action, bool) | Whether a hit from source on targetId can count as a tankbuster: list or marker name it, a followed cast explains it, or a series is open on that target. | 1× bestätigt |
| MeasuredCount | How many tankbusters are measured; with it a list made from them knows when it is out of date. | 1× bestätigt |
| MitigationFactor(uint, IBattleChara, IBattleChara?, float) | The share of a hit that gets through the mitigation standing now: on the target, and on the attacker by the action's damage type, for a helper also on the enemy it belongs to ( DebuffCarrierOf). | 1× bestätigt |
| NameOf(Lumina.Excel.Sheets.Action) | An action's name, read once: every hit on a player compares it. | 1× bestätigt |
| OnlyMeasuredWithoutVulnerability(uint) | Whether actionId is measured only without a vulnerability on the one it struck: what it takes from a tank who carries one is then not known (concept 09, "Tankwechsel nach einem Tankbuster", A1612). | 1× bestätigt |
| OpenSeries(ulong, FollowedCast?, Lumina.Excel.Sheets.Action, IBattleChara, bool, DateTime) | The series a hit continues on the struck tank: its cast's, while open; without a cast, an open one of the hit's id or name from the same source or a helper, or for a hit list or marker names, the open series of a tankbuster cast. | 1× bestätigt |
| PredictedAimedShare(uint, IBattleChara, IBattleChara?, float) | The share of target's maximum HP a cast aimed at him, a member who is no tank, is expected to take: the figure of the table of aimed hits (the one under vulnerability when he carries one and it is known) times the mitigation standing now … | beschrieben |
| PredictedShare(uint, IBattleChara, IBattleChara?, float) | The share of target's maximum HP the tankbuster is expected to take: its stored unmitigated figure (the one under vulnerability when the target carries one and it is known) times the mitigation standing now and still standing in horizon … | 1× bestätigt |
| Record(Lumina.Excel.Sheets.Action, IBattleChara, IBattleChara, float, List\<uint\>, bool, int, AbsorbedDamage.Hit?) | Counts an enemy hit on a player toward a hit series and returns the id it counts under, 0 when none: named by list or marker, from a cast taken for a tankbuster, or continuing a series. | beschrieben |
| SeriesSpan(uint) | The longest time from the first to the last hit of actionId's series on a tank, in seconds; zero for one hit or an action not measured. | **verlässlich** |
| StatusesOf(IBattleChara, float) | Returns the ids of the character's statuses; with a horizon above 0 only those still standing then, where a status without an end always counts and one that has counted out never does. Without a horizon every status counts. | beschrieben |
| Store(Series) | Stores an ended hit series: its sum, under vulnerability or without, and its span go into the tankbuster table's revisions, for a non-tank into the table of aimed hits. | beschrieben |
| StoreAimedHit(Series, float, string) | Stores an ended series on a non-tank in the table of aimed hits, its sum scaled to White Mage's HP pool so that members of other jobs can read it, under vulnerability or without, with its span, and traces whether it raised the stored value. | beschrieben |
| UpdateCasts() | Follows every cast of the enemies the cast recognition reads ( DataCenter.AreaCasters) but a raidwide's, so a hit can be told as the landing of its cast - under the cast's own id, or under another row of its name, from the caster or from a … | 1× bestätigt |

## TankbusterTable.DamageKind

Sorts an attack type into physical, magical or any other kind. Used to keep a hit from being explained by a cast of a different definite kind, since the forecast lays mitigation on by the cast's kind. (beschrieben)

[TankbusterTable.cs](../../RotationSolver/Engine/Helpers/TankbusterTable.cs)

## TankbusterTable.FollowedCast

A cast followed so its hits can be told as its landing (A454): who cast what at whom - a player, or none -, its name and attack type, when its bar ends, the time a further hit may follow the previous one, and how the plan takes it now. A new cast of the same action by the same caster - its elapsed time went back - is a new instance; the old one keeps its hits until its window has passed. (1× bestätigt)

[TankbusterTable.cs](../../RotationSolver/Engine/Helpers/TankbusterTable.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Open(DateTime) | = now \<= (LastHit \> EndsAt ? LastHit : EndsAt).AddSeconds(Window) | abgeleitet |

## TankbusterTable.Match

One of OwnId, OwnName, OtherId, OtherName, None. (abgeleitet)

[TankbusterTable.cs](../../RotationSolver/Engine/Helpers/TankbusterTable.cs)

## TankbusterTable.Series

The hits one cast lands on one tank in a row (A454): the id the reading is kept under, the name a further hit carries, the cast or the first hit's source it continues from, until when, their unmitigated sum, whether the first came under a vulnerability the tank carried, whether every hit so far came only through a cast at its own target, and why it may not be stored - a hit that made it unfit (Spoiled) or one that did no damage (Incomplete). Stored when it ends. (1× bestätigt)

[TankbusterTable.cs](../../RotationSolver/Engine/Helpers/TankbusterTable.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Open(DateTime) | = now \<= Last.AddSeconds(Window) | abgeleitet |

## TankSwapWatch

What the fight shows about a tank swap after a tankbuster on the player: whether a repeat of that buster would kill him, and which other tank in the party would hold its source after a Shirk. Concept 09, "Tankwechsel nach einem Tankbuster". Detection only: nothing here reads the option or casts. The consumer ( CustomRotation.TankSwapAbility) decides, and writes the decision into the trace. Whether Shirk moves the enemy at all is measured, not assumed. Its effect text moves a share s of the user's enmity to the target ( DefensiveValues.EnmityTransferOf, 25%), so the receiver becomes the target from this side alone only when it held more than 1 - 2s of the user's enmity beforehand. The party's enmity on the player's current target is in the game's own list ( UIState.Hate, the party list's enmity figures, 0 to 100 relative to the leader). Below that the Shirk would change nothing about who takes the next hit and only cost the action for the planned swap, so no candidate is named. Self-correcting: the first auto-attack of the source after a swap Shirk shows whom it now attacks. A Shirk that did not move it raises the margin the next one needs, for the rest of the fight, by exactly the margin that failed. (1× bestätigt)

[TankSwapWatch.BlackestNight.cs](../../RotationSolver/Engine/Helpers/TankSwapWatch.BlackestNight.cs) · [TankSwapWatch.cs](../../RotationSolver/Engine/Helpers/TankSwapWatch.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AddAbsorbedToLeastShare(uint, float, float) | Adds what a barrier took of the last hit of actionId, known only after its report. A part that belongs to an earlier hit of a series is left out: the least stays too low, and the barrier stays with the plan. | 1× bestätigt |
| AnnouncedTankbusterIn() | Seconds until the tankbuster BossModReborn announces next; float.MaxValue without one. | 1× bestätigt |
| AnyAttacking(IBattleChara) | True when a living enemy of the hostile list currently targets this character. | beschrieben |
| AttackerOf(IBattleChara, IBattleChara, out bool) | The enemy attacking the holder: the player's own target when it is one of them, otherwise the only one. Several without the player's target among them leave it open - BossModReborn names no caster for its announcement. | **verlässlich** |
| DangerAt(IBattleChara, IBattleChara?, float) | Why the holder is in danger at the announced tankbuster, or empty. | 1× bestätigt |
| DangerOf(IBattleChara) | Returns why the player is in danger after a tankbuster - a vulnerability it left is still on him, or a repeat would kill him at his present HP and barrier - or an empty text when he is not. Needs a recorded tankbuster. | beschrieben |
| DangerSource | The source of the last tankbuster on the player while the danger holds. | 1× bestätigt |
| Describe(List\<uint\>) | Lists statuses for the trace as "name #id", separated by commas; only the id when the sheet has no row. | beschrieben |
| ExpectedShare(IBattleChara, IBattleChara?) | Returns the share of maximum HP a repeat of the last tankbuster is expected to take from a target: a co-tank's own measured share if it hit him this fight, else the higher of the hardest measured on the player and the table's prediction. | beschrieben |
| HardestExpectedOn(IBattleChara, IBattleChara, out uint) | The hardest tankbuster measured of this enemy, on this target: BossModReborn announces a time, not an action (concept 09, "Womit B rechnet", A1367). The one it last hit with counts beside those kept under its name and area. | 1× bestätigt |
| HardestShare() | Returns the hardest share of maximum HP (0..1 and above) the last tankbuster's action took from the player this fight, else that of the last hit. Needs a recorded tankbuster. | beschrieben |
| HolderOfEnmity(IBattleChara) | The enemy whose enmity list decides where the tankbuster of source goes: for a helper nobody can target the one enemy of its name (A1616), otherwise the figure itself. | 1× bestätigt |
| LeastShareOnPlayer(uint) | The least share of his maximum HP one hit of tankbuster actionId took from the player this fight, after the mitigation that stood and with what barriers took; 0 before the first. | 1× bestätigt |
| LethalAtFullHealth(IBattleChara, IBattleChara) | A repeat takes his whole health whatever he stands at: nothing but an invulnerability or a barrier carried the last one. | 1× bestätigt |
| Moved(Pending) | Records that a Shirk moved the enemy to the other tank, so that taking it back can be judged from here on, and traces it. Called with the lock held. | beschrieben |
| NoteLeastShare(uint, float) | Records the share of maximum HP this tankbuster's latest hit took from the player, beside the least of the hits before it. | beschrieben |
| PlanSwapShirk(ulong, IBattleChara, float) | The consumer chose Shirk on receiver for a swap. | 1× bestätigt |
| ProvokeLanded(ulong) | The player's Provoke reached target. | 1× bestätigt |
| PruneStale() | Forgets a swap target or source that is no longer the figure of its slot (A827), at the start of each pass. | 1× bestätigt |
| RaiseHardestShare(uint, float) | The whole of a tankbuster recorded on the player, share of his maximum HP, once it is known what his barrier took of it: a repeat may find no barrier (A1281). | 1× bestätigt |
| RecordAutoAttack(ulong, ulong) | An auto-attack from source reached target. Settles an open swap Shirk: the auto-attack goes to whoever holds the enemy now. | 1× bestätigt |
| RecordBusterOnOther(ulong, ulong, string, uint, float) | A tankbuster from source reached target, someone other than the player. | 1× bestätigt |
| RecordHitOnPlayer(uint, string, ulong, float, bool, bool, List\<uint\>) | Records a tankbuster on the player: source, share, the vulnerabilities it laid; settles an open take-over. | beschrieben |
| RecordShirkOnPlayer(ulong, string) | A party member's Shirk reached the player. | 1× bestätigt |
| SettleSwapHeld(IBattleChara) | The enemy a swap moved is back on the player before the co-tank took its tankbuster, and he did not hand it back: the margin was too small, the next swap needs more. | 1× bestätigt |
| SettleTakeOver(ulong, ulong, string) | The enemy's next tankbuster after a take-over shows whether it followed the enmity. | 1× bestätigt |
| ShareToMeet(uint, IBattleChara, IBattleChara?) | What one action is expected to take of him: as it arrived on him this fight, his mitigation in it, which he mostly presses during the cast; before that the table's figure. | 1× bestätigt |
| ShirkLanded() | The player's Shirk went out. Only now is the swap open to be settled: a choice the game never carried out must not count against the margin. | 1× bestätigt |
| TakeOverChosen() | The consumer pressed Provoke on TakeOverSourceId. | 1× bestätigt |
| TakeOverHeld(IBattleChara, IBattleChara?, IBattleChara, bool, float, bool) | Why the take-over does not go, or empty. | 1× bestätigt |
| TankbusterLeavesPlayerVulnerableIn(float) | Whether a vulnerability a tankbuster of this fight laid on the player still stands in seconds - one of a failed mechanic does not count (concept 09, "Tankwechsel nach einem Tankbuster", A1612). | 1× bestätigt |
| TimeToTakeOver(uint, float) | Two GCDs before the cast of the tankbuster reckoned with: earlier the healing can still lift him over the line, and from the start of the cast its target is fixed. Without a cast time its start is unknown, and it is time at once. | 1× bestätigt |
| TraceHeld(string) | Writes why a danger has no receiver, once per tankbuster. | 1× bestätigt |
| TraceReclaimHeld(string) | Writes why the enemy is not yet taken back, once per reason and swap. | 1× bestätigt |
| Update() | Recomputes the danger and the receiver. Called once per framework cycle. | **verlässlich** |
| UpdateReclaim(IBattleChara) | Decides whether the enemy handed to the co-tank may be taken back: after he took its tankbuster and the series is over, and not while an invulnerability covers him. | beschrieben |
| UpdateTakeOver(IBattleChara) | The other side of a swap (concept 09, "Tankwechsel nach einem Tankbuster"): an enemy attacking another tank of the party is to be taken from him when he shirked to the player (D), or when BossModReborn announces the next tankbuster and he … | 1× bestätigt |

## TankSwapWatch.Buster

The last tankbuster that hit the player: its source, action and name, the share of his maximum HP it took, and when. (beschrieben)

[TankSwapWatch.cs](../../RotationSolver/Engine/Helpers/TankSwapWatch.cs)

## TankSwapWatch.Pending

A tank swap by Shirk: the enemy, the tank it should go to, and the receiver's enmity after the transfer relative to the player's. (beschrieben)

[TankSwapWatch.cs](../../RotationSolver/Engine/Helpers/TankSwapWatch.cs)

## TankSwapWatch.TakeOver

An enemy to take from another tank with Provoke: source, the tank holding it, why, and whether that tank handed it over with Shirk. (beschrieben)

[TankSwapWatch.cs](../../RotationSolver/Engine/Helpers/TankSwapWatch.cs)

## TargetFilter

The filter for target. (1× bestätigt)

[TargetFilter.cs](../../RotationSolver/Engine/Helpers/TargetFilter.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| GetDeath(IEnumerable\<IBattleChara\>) | Yields the dead characters a raise can go to now: party members, and alliance members or, under the out-of-duty setting, strangers, within 30 yalms, in sight, not moving, not raised already nor left to another's raise, and not barred by … | beschrieben |
| GetJobCategory(IEnumerable\<IBattleChara\>, JobRole\[\]) | The members of the given roles; a blue mage counts in the role of his Aetheric Mimicry ( IsJobCategory). The objects that match the roles. | beschrieben |
| GetObjectInRadius\`1(IEnumerable\<T\>, float) | Returns the objects within the radius in yalms around the player, measured by their distance to him. | beschrieben |
| GetRoleMap() | Returns the job ids of each role from the game's job sheet, read once and then shared; empty when the sheet is missing. | beschrieben |
| IsJobCategory(IBattleChara, JobRole) | Is the target the role. True if the object is of the specified role, otherwise false. | 1× bestätigt |
| IsJobs(IBattleChara, HashSet\<byte\>) | True when the character's job is one of the given job ids; for a party NPC without a job of its own the one the party list names counts. | beschrieben |
| IsJobs(IBattleChara, ReadOnlySpan\<Job\>) | Is the target in the jobs. True if the object is in the valid jobs, otherwise false. | 1× bestätigt |
| NoteDeath(IBattleChara, string) | Traces why a dead party member is or is not a raise candidate, only when the reason changes, with the seconds since he was first seen dead and his distance. Does nothing for others. | beschrieben |
| PlayerIsJobs(ReadOnlySpan\<Job\>) | Is the Player in the jobs. True if the object is in the valid jobs, otherwise false. | 1× bestätigt |
| PlayerJobCategory(JobRole) | Is the player the role; a blue mage counts in the role of his Aetheric Mimicry ( IsJobCategory). True if the object is of the specified role, otherwise false. | beschrieben |

## TargetHelper

Target helper to get calculated targets within range with additional caching within a data refresh interval. (1× bestätigt)

[TargetHelper.cs](../../RotationSolver/Engine/Helpers/TargetHelper.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| GetBlacklisted() | Returns the name ids that must not be targeted. One shared set, refilled on each call, so it must not be kept. | beschrieben |
| GetTargetsByRange(float, bool?) | Retrieves a collection of valid battle characters that can be targeted based on the specified criteria. A List{IBattleChara} containing the valid targets. | 1× bestätigt |
| GetValidTargets(List\<IBattleChara\>, float, bool) | Returns the characters of the source list that may be targeted, without regard to range. Kept in DataCenter.TargetsByRange under a negative key per group until that cache is cleared. | beschrieben |
| ValidityCheck(IBattleChara, HashSet\<uint\>, bool?) | True when the character may be targeted: it is targetable, not blacklisted and, if an enemy, attackable, or, if friendly, not kept out by its online status. Without knownFriendly the game decides which of the two it is. | beschrieben |

## TimeToKillTracker

Samples the health of all hostile targets, estimates each one's fall rate over the last 30 seconds, and keeps per area the largest falls in HP points seen on enemies fighting the player's side. Read for time to kill and for what an enemy can lose in a time. (beschrieben)

[TimeToKillTracker.Jobs.cs](../../RotationSolver/Engine/Helpers/TimeToKillTracker.Jobs.cs) · [TimeToKillTracker.Universal.cs](../../RotationSolver/Engine/Helpers/TimeToKillTracker.Universal.cs) · [TimeToKillTracker.cs](../../RotationSolver/Engine/Helpers/TimeToKillTracker.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AreaFall(float) | The largest fall in health points any enemy of this area took within span seconds - between two samples at most the span plus the sampling interval apart, its killing blow and the hit from full health included (concept 01, A2; A527). | 1× bestätigt |
| Clear() | Ends the tracking of a fight: counts the deaths of tracked enemies lying at 0 HP, then drops all histories and full-health times. The area's largest falls stay. | beschrieben |
| FitRate(Queue\<(long Tick, float Ratio)\>) | Fits a straight line through the health samples and returns the share of maximum HP lost per second. NaN with fewer than three samples or when health is not falling. | beschrieben |
| FollowSide(History, IBattleChara, long) | Keeps since when the enemy counts as yours: from the last sample before it turned to your side or you targeted it, as the hit that turned it fell between them, or from its last full health. | beschrieben |
| GetRate(ulong) | = \_histories.TryGetValue(id, out var history) ? history.Rate : float.NaN | abgeleitet |
| LargestFall(ulong, float, float) | The largest share of its health the enemy has lost within span seconds: from its last sample at full health over its recorded history to held, its health now - between any two of these at most the span plus the widest gap between … | 1× bestätigt |
| LearnAreaFall(long, float) | Keeps the largest HP loss seen in this area over a time span, indexed by the number of sampling intervals it covers; ignores spans and losses of zero or less. | beschrieben |
| LearnDeath(ulong, long) | Counts an enemy's death as a fall to zero HP for what the group's damage can take in a time, once per enemy; does nothing for an untracked one. | beschrieben |
| LearnFall(History, long, float) | Feeds into the area's largest falls every fall in health this sample shows against the enemy's earlier samples and its last full health, but only from the moment the enemy counts as yours; before that, or without known maximum HP, it does … | beschrieben |
| Record(List\<IBattleChara\>, long) | Takes one health sample of every listed enemy at the given tick, refits its rate and learns falls and deaths. | beschrieben |

## TimeToKillTracker.History

One enemy's health record: its samples of the last 30 seconds, the fitted fall rate (NaN while unknown), when it was last at full health, its maximum HP, since when it fights the player's side (-1 if it does not) and whether its death was counted. (beschrieben)

[TimeToKillTracker.cs](../../RotationSolver/Engine/Helpers/TimeToKillTracker.cs)

## TraitDurations

Durations a trait sets where the action's effect text leaves the number blank ("Duration: s") - Reprisal, Feint, Addle, Sheltron, Nascent Flash -, read in the game from the client's own trait sheets: "Extends the duration of Reprisal to 15 seconds", learned at the trait's level. The same for a damage reduction a trait raises and the effect text leaves blank ("by %"): "Improves Troubadour's damage reduction effect to 15%" (A286, G6). What the game gives at runtime weighs more than a table fetched beforehand: it shows the patch that is running. The fetched table ( DefensiveValues.TraitDurationByActionId) stays as the fallback where the game gives nothing - weighting, not exclusion. The sentence is read in the English sheet, whatever the client language, so a German client reads the same figure. (1× bestätigt)

[TraitDurations.cs](../../RotationSolver/Engine/Helpers/TraitDurations.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Add(Dictionary\<string, List\<(float Seconds, int Level)\>\>, string, float, int) | Appends a trait's value under the action name and keeps that list sorted by trait level, lowest first. | beschrieben |
| Of(uint, bool) | Looks up, by the action's English name, the traits that set its duration, or with shares those that raise its damage reduction. Cached per action, a miss and a sheet that could not be read included; null when no trait names it. | beschrieben |
| Pick(List\<(float Seconds, int Level)\>?, out (float Seconds, int Level)) | Picks the trait with the highest level the player's synced level reaches; if none is reached yet, the one with the lowest level, so the caller has to check the level. False only when the list is null or empty. | beschrieben |
| Read() | Reads the English trait texts and collects per action name the durations in seconds and the damage reductions (0..1) that traits set, each with the trait's level. | beschrieben |
| TryBelowTrait(uint, float, out float) | Below the level of the trait that sets an action's duration: the duration its own tooltip states at the player's synced level, read in the game - the client's effect text (ActionTransient, English sheet) evaluated by Dalamud's SeString … | 1× bestätigt |
| TryInGame(uint, out (float Seconds, int Level)) | Whether the game states a trait duration for actionId: the trait with the highest level the player's synced level has, or - when none is learned yet - the lowest one, so that the caller's level check still answers no. | 1× bestätigt |
| TryShareInGame(uint, out (float Share, int Level)) | Whether the game states a trait that raises the damage reduction of actionId: the share (0.15 for 15 %) and level, chosen as in TryInGame. | 1× bestätigt |
