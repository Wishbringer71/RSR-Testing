# Rotations.Limited.Beastmaster.BST_Reborn

<!-- Written by function_docs.py; changes here are overwritten. -->

Ein Typ aus Rotations.Limited.Beastmaster.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

## BST_Reborn

Holds the Reborn rotation for the Beastmaster in PvE: its settings, the attack and ability order, the horn choice by the situation, Snarl and Challenge, Capture, the horns set between fights and the calls that follow a run in the Crucible of the Unbroken. (beschrieben)

[BST_Reborn.BeastMode.cs](../../RotationSolver/Rotations/Limited/Beastmaster/BST_Reborn.BeastMode.cs) · [BST_Reborn.Capture.cs](../../RotationSolver/Rotations/Limited/Beastmaster/BST_Reborn.Capture.cs) · [BST_Reborn.Chains.cs](../../RotationSolver/Rotations/Limited/Beastmaster/BST_Reborn.Chains.cs) · [BST_Reborn.Elements.cs](../../RotationSolver/Rotations/Limited/Beastmaster/BST_Reborn.Elements.cs) · [BST_Reborn.Enmity.cs](../../RotationSolver/Rotations/Limited/Beastmaster/BST_Reborn.Enmity.cs) · [BST_Reborn.Healing.cs](../../RotationSolver/Rotations/Limited/Beastmaster/BST_Reborn.Healing.cs) · [BST_Reborn.Horns.cs](../../RotationSolver/Rotations/Limited/Beastmaster/BST_Reborn.Horns.cs) · [BST_Reborn.OrderedArea.cs](../../RotationSolver/Rotations/Limited/Beastmaster/BST_Reborn.OrderedArea.cs) · [BST_Reborn.Poison.cs](../../RotationSolver/Rotations/Limited/Beastmaster/BST_Reborn.Poison.cs) · [BST_Reborn.Relief.cs](../../RotationSolver/Rotations/Limited/Beastmaster/BST_Reborn.Relief.cs) · [BST_Reborn.ShieldCharge.cs](../../RotationSolver/Rotations/Limited/Beastmaster/BST_Reborn.ShieldCharge.cs) · [BST_Reborn.cs](../../RotationSolver/Rotations/Limited/Beastmaster/BST_Reborn.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AddHorn(HornOrder) | Appends the horn to the horn order list unless it is None or already in it. | beschrieben |
| AgentHealth(BeastmasterPet) | The HP the team agent (AgentXBMPetParty) shows for \`pet\`, null when it is not in the team or the agent is not there. | 1× bestätigt |
| AntiKnockbackAbility(IAction, out IAction?) | As CustomRotation.AntiKnockbackAbility: Determines if an anti-knockback ability can be used. Asks in this order, each under conditions of its own: VileskinPvE, base.AntiKnockbackAbility(). | Auszug |
| AnyHornReadyWithFamiliar() | True when any of the three battlehorns is ready and has a familiar assigned. | beschrieben |
| AnyoneInReleaseInDanger | C3 (A1747): you, or a living member within the reach of the Release of the familiar out - a circle around the familiar -, are in danger. | beschrieben |
| ApproachSpeed(uint) | Rule 0: the speed a pulled enemy's arrival is counted by - the slowest measured for its kind in this area, else the slowest of another kind here, else your own running speed (0 when none is known: arrival at once). | 1× bestätigt |
| ArrivalPending(IBattleChara, out IBattleChara?) | Rule 5: you carry Enmity Up and your target comes to you from out of your reach - whoever provoked. Ends as soon as it stands still for a GCD, or its kind failed a pull here. | 1× bestätigt |
| AssignBetweenFights() | B5: out of combat, the familiars for the next fight on the horns - the horn of the familiar out, and a horn the player has not got yet, as they are. | 1× bestätigt |
| AttackAbility(IAction, out IAction?) | As CustomRotation.AttackAbility: The ability that attacks an enemy. | Auszug |
| BeastskinReaches | A1232: Beastskin takes a quarter off physical damage and adds critical hits for 30 s, its kinship stands for 90 s after the familiar left - so it goes once you have to take damage: an enemy attacks you, a hit on you is announced or an area … | beschrieben |
| BeforeTheCall(out IAction?) | B6 "Vorrang des Rufs" (A1238): what goes before the call of the next horn while no familiar is out - in danger Beastskin, and the Beast Mode actions whose moment the enemy sets: against a knockback, on a cast that can be interrupted, to … | 1× bestätigt |
| BestPlan(List\<HornOption\>\[\], BeastmasterPet\[\], int, HornOption) | The plan of three horns the score ranks first, from each horn's options; a familiar on one horn only. | 1× bestätigt |
| BoardCandidates(FFXIVClientStructs.FFXIV.Client.UI.Agent.AgentXBMPetParty\*) | K6 (A579, A585): the living team on the board as the horn screen weighs it - in screen order, with the HP each last left a fight with while the agent has not taken that fight over, its full HP and synced rank; a familiar below the rank the … | 1× bestätigt |
| BoardOption(BeastmasterPet, HornOrder, bool, int, CrucibleBoard.Enemy\[\], uint, uint, int, uint) | K6, K14 (A662): a familiar as the horn choice weighs it on a board - its share of HP, synced rank, whether its HP outlast the largest loss of a use on this board, and its feed: damage times its feed's pace (damage dealt, haste, critical … | 1× bestätigt |
| CallNextHorn(out IAction?) | The call of the next horn while no familiar is out - by the situation (B1 to B5), else in horn order. | 1× bestätigt |
| CallNextHornNow(out IAction?) | W1 (concept 01, A1261): a horn's 1 s cast may run into the next GCD. The familiar out deals more per second than the player's GCDs, so the GCD pushed back by up to half a second costs less than a familiar up to 1.6 s later. | 1× bestätigt |
| CaptureOwed(out IAction?) | Capture on an enemy without your mark, one mark at a time; else once more on the one that carries it. | 1× bestätigt |
| CastEnds(IBattleChara, DateTime) | When the cast \`enemy\` is in now ends; MinValue when it casts nothing. | 1× bestätigt |
| CheckPoisonRetreat(bool) | Follows the familiar the poison rule sent off: notes whether a tick took at least the HP it had last and, once it is gone, sends the next one off a GCD earlier if the poison felled it. | beschrieben |
| CloseFamiliarUse() | K11 (A585): the use of the familiar that just left - its loss into the board's measure, the HP it left with (0 when it fell) beside what the team agent shows for it now. | 1× bestätigt |
| CompassAxe(out IAction?) | Picks the axe that keeps the hearts turning clockwise. | beschrieben |
| ConfiguredHornOrder() | The horns in the configured order (First/Second/Third Horn), each once, the rest after them. | 1× bestätigt |
| Corrected(float, float) | Returns the factor on a familiar's estimated damage: the measured factor on the part its measured sources carry, 1 on the rest. | beschrieben |
| CountDownAction(float) | Returns the base class's action for the countdown; this rotation adds none of its own. | beschrieben |
| CountFight() | Counts Shield Charge, Borrow and the Beast Mode actions used in the current fight, by RSR or by hand, and the seconds Shield Charge lay ready against several enemies. Writes the totals to the trace when combat ends. | beschrieben |
| DefenseAreaAbility(IAction, out IAction?) | As CustomRotation.DefenseAreaAbility: The ability that defends an area. Asks in this order, each under conditions of its own: ScaleskinPvE, base.DefenseAreaAbility(). | Auszug |
| DefenseSingleAbility(IAction, out IAction?) | As CustomRotation.DefenseSingleAbility: The ability that defends a single character. Asks in this order, each under conditions of its own: ScaleskinPvE, base.DefenseSingleAbility(). | Auszug |
| DispelAbility(IAction, out IAction?) | As CustomRotation.DispelAbility: Determines if a dispel ability can be used. Asks in this order, each under conditions of its own: ScouringAshPvE, base.DispelAbility(). | Auszug |
| EffectiveNature(HornOrder) | Returns what the given horn spends One with Nature on: its setting, with Borrow falling back to Tempered Release and that to Neither when the action is disabled or not learned. Neither for any other horn value. | beschrieben |
| EmergencyAbility(IAction, out IAction?) | As CustomRotation.EmergencyAbility: Determines if an emergency ability can be used. | Auszug |
| EndPull() | Clears the target being pulled in with Challenge and lets the next pull be written to the trace again. | beschrieben |
| EnmityNoteDue(EnmityNote, ulong, bool) | Returns whether a trace note is due and, when it is, records its subject and time. The same subject again waits a GCD; with once, a lasting state (a Snarl held back) is written once until the subject changes or ForgetEnmityNote. | beschrieben |
| ExpectedPerPotency(BeastmasterPet, CrucibleBoard.Enemy\[\]) | K16 (A711, A1225): the factor the estimate lays on the potency of a familiar's measured sources, Trick and Release, against these enemies - the weakness bonus on the share of those two that strikes each enemy's weakness; the auto-attack is … | 1× bestätigt |
| FamiliarLeaving | A582: the familiar out has been sent off since it appeared - Parting Blow, or a Tempered Release it leaves after - and covers you only until it is gone. Snarl on it would hold the 15 s recast from the one that follows. | 1× bestätigt |
| FamiliarLossAhead(IBattleChara?, bool) | K8 item 7 (concept 21, A642): what the familiar out can lose before the next weave window - its largest hit in this fight (K9), and while enemies attack it its holding rate over a GCD's lead and the sum of what each of its attackers took … | 1× bestätigt |
| FamiliarTankSwapAbility(bool, out IAction?) | \`needOnly\` (A1021, A1236): no swap by the situation on this horn (K9 rule 6) - Snarl only for your floor, your window or an enemy about to blow up, Challenge only for a familiar the next loss would fell and for the pull of your target. | 1× bestätigt |
| Finisher(bool, out IAction?) | W3 (concept 01, A486): the finisher that does not move you first. | 1× bestätigt |
| FirstHornForEnemiesThatCame() | Returns the first ready horn, in the configured order, whose familiar hits the weakness of an enemy that came after the fight began (concept 21); null when there is none. | beschrieben |
| FirstPackStopperReadyHorn() | The first ready horn whose familiar's Tempered Release stops the pack coming at you, on a horn that spends One with Nature on it and with the Release coming with the call (C1 at the pull, concept 01, A542). | 1× bestätigt |
| FirstPartlyWardingHorn() | C4 in danger: the first ready horn that keeps off a part of the damage, while none that heals or protects is ready or back within a GCD. | **verlässlich** |
| FirstSafeReadyHorn() | Returns the first horn in the configured order that is ready, has a familiar and counts as safe (heals or protects); null when none does. | beschrieben |
| FollowEnmity() | Every frame: the reach of your target, the pull under way and the check after a Snarl. | 1× bestätigt |
| FollowFamiliarHits(bool) | Follows the familiar out each frame: its largest hit in this fight and on this board, what it and the player lose while they hold the enemies and for how long, and its use from appearing to leaving. | beschrieben |
| FollowPull(IBattleChara?) | Self-check of rule 4: after Challenge the enemy turns to you and comes closer within every GCD until it is in your reach - its own position against where you stand now, so that your dodging does not count against it. | 1× bestätigt |
| FollowReach(IBattleChara, IBattleChara) | Tracks the edge distance to the target and marks it as standing out of reach once it has not come closer over a whole GCD. Starts over with a new target or when the target turns between the familiar and the player. | beschrieben |
| FollowRelief() | B6: measures each retreat - from the sending action until no familiar is out - and the time without a familiar until the next one is called; one trace line per relief. | 1× bestätigt |
| FollowSnarl(IBattleChara?) | Self-check of rule 6 (assumption d): after a Snarl on an enemy in your reach whose familiar stood out of your reach of it - the case in which rule 6 holds Snarl back -, the enemy comes closer to the familiar within a GCD; the cast it was … | 1× bestätigt |
| FollowStretchWithoutFamiliar(DateTime) | A975: one frame of a stretch without a familiar in combat; it ends without one - the fight over, the player fallen, or RSR not run for more than a GCD - with its line, where a familiar coming would have written it. | 1× bestätigt |
| ForgetEnmityNote(EnmityNote) | \_noteSubject\[(int)note\] = 0; | abgeleitet |
| GeneralAbility(IAction, out IAction?) | As CustomRotation.GeneralAbility: The ability that can be used anywhere. Asks in this order, each under conditions of its own: BeastskinPvE, SeedsowerPvE, SnarlPvE, CallNextHornNow(), base.GeneralAbility(). | Auszug |
| GeneralGCD(out IAction?) | As CustomRotation.GeneralGCD: Attempts to use the General GCD action. Asks in this order, each under conditions of its own: CaptureOwed(), QuellingWavePvE, ShieldsplitterPvE, AxebladeBitePvE, SmashAxePvE, QuellingWavePvE, base.GeneralGCD(). | Auszug |
| GivesWayToHealer() | True when the next enemy is a boss, the current familiar's Trick does not heal and an unlocked familiar has one that does. Needs horn changes between fights to be on and Trick learned; false after such a retreat until combat starts. | beschrieben |
| HealerFamiliarHolds() | B2 (concept 01, A636): with no healer alive in the party, a familiar whose Trick heals stays out of the cycle while, without its healing, you would fall before relief comes - the enemies in combat falling, or another horn with a familiar … | 1× bestätigt |
| HealingHornWhileFalling(out float) | B2 (concept 01, "Danach wieder einer, der heilt", A639): while without healing you would fall before the enemies in combat do, the first ready horn, in the configured order, whose familiar's Trick heals - so one healing familiar follows … | 1× bestätigt |
| HealingTrickNow(out IAction?) | The healing or stopping Trick owed goes as soon as it is ready - not behind the axes, their wait for the finisher or your TP -, and Rallying Cheer when its TP are what the Trick lacks. | 1× bestätigt |
| HealingTrickOwed | The familiar out heals you with its Trick, and you need it: you are in danger, or without it you would fall before relief comes (A636). | 1× bestätigt |
| HeldForFinal(uint, List\<(BeastmasterPet Pet, int Position, uint Hp, uint Full, int Rank)\>, bool, int, CrucibleBoard.Enemy\[\], int, HornOption, uint) | Returns the familiars to keep off this fight's horns because a use here could leave them too weak for the final fight or a later interrupt. | beschrieben |
| Hits(float, bool, int) | The enemies an action reaches in the next fight: one for a single target or a boss, else the target and the measured share of the others (A1260). | 1× bestätigt |
| HoldingRate(uint, float) | A610: the HP a holder loses per second - measured while it held for at least a GCD, else the enemies' measured stream on the party (EnemyDanger, A541). | **verlässlich** |
| HornAvailable(HornOrder) | True when the player has the level and quest for the given battlehorn; false for any other horn value. | beschrieben |
| HornIsSafe(HornOrder) | Whether the familiar on \`horn\` heals or protects you, by what the player has: its Trick - one that stops your attackers only when it can fall at once and a Nightmare has landed on the kind of each in this session -, or what the horn spends … | beschrieben |
| HostileOf(IBattleChara?) | \`target\` when it is one of the enemies in combat, else null. | 1× bestätigt |
| InDanger | B2: you are in danger as the ability self-heal reads it (Second Wind: forecast to an instant heal under the line at which RSR heals you with abilities), or in the critical class. The judgement of this rotation, not of the base class. | beschrieben |
| InterruptAbility(IAction, out IAction?) | As CustomRotation.InterruptAbility: Determines if an interrupt ability can be used. Asks in this order, each under conditions of its own: SoulCrushPvE, base.InterruptAbility(). | Auszug |
| IsBattlehorn(uint) | = id == FirstBattlehornPvE.ID \|\| id == SecondBattlehornPvE.ID \|\| id == ThirdBattlehornPvE.ID | abgeleitet |
| IsInDanger(IBattleChara) | B2: \`member\` is in danger as the ability heals read it: its forecast HP to an instant heal stand under their line, or it is in the critical class. | beschrieben |
| KeptOn(HornOrder) | = TrickHealsOnHorn(horn) ? HornKept.Healing : HornIsSafe(horn) ? HornKept.Protecting : WardsPartlyOnHorn(horn) ? HornKept.WardsPartly : HornKept.Neither | abgeleitet |
| KinshipGoesWithin(float, StatusID\[\]) | Whether the kinship whose Beast Mode action waits is lost within \`seconds\`: it ends, or the next Borrow is due, which replaces it. | beschrieben |
| LearnApproach(uint, string, float, string) | Rule 0: keeps the slowest approach of the kind in this area and says when it changes. | 1× bestätigt |
| LeaveBeforePoison(out IAction?) | Without the holds of the cycle: gone it is either way, only a few seconds sooner. While you are at your floor (K9 rule 1) it goes on covering you until it falls. | 1× bestätigt |
| LossPerUse(uint) | K11 (A710): what a use costs a familiar in \`battle\` - the most learned for that fight, without a measure there the largest of any use on this board in this session; 0 before any. | 1× bestätigt |
| MeasuredPart(BeastmasterPet, HornOrder, CrucibleBoard.Enemy\[\]) | K16 (A1225): the share of a familiar's estimated damage on this horn that its Trick and Release carry - their shares of familiar damage with the bonus of the weakness they strike, over all its sources with theirs (K1); 1 while the shares … | 1× bestätigt |
| MoveForwardAbility(IAction, out IAction?) | = base.MoveForwardAbility(nextGCD, out act) | abgeleitet |
| MoveForwardGCD(out IAction?) | = base.MoveForwardGCD(out act) | abgeleitet |
| NatureNow | B0 (concept 01, A1708): what the horn of the familiar out spends One with Nature on now. | beschrieben |
| NoteFamiliarOut() | A980: a familiar is out, before or in the fight. | 1× bestätigt |
| OpenTo(CrucibleBoard.Enemy\[\]?, CrucibleBoard.Ailment) | K5 (A589, A644): whether no enemy of the battle resists \`ailment\` by the sheet; true without a battle. | 1× bestätigt |
| OpenToStop(FamiliarProfile, CrucibleBoard.Enemy\[\]?) | K5 (A589): a stopping Release protects before a battle only when no enemy of it resists the stop by the sheet. | 1× bestätigt |
| Option(BeastmasterPet, HornOrder, bool, int, CrucibleBoard.Enemy\[\]?, uint) | What \`pet\` brings on \`horn\` before the next fight: whether it heals or protects you there (a stopping Release only before a pack, C1); whether it is the kind that covers that fight best - its Trick heals before a boss, its Tempered Release … | beschrieben |
| PlanFinal(uint, List\<(BeastmasterPet Pet, int Position, uint Hp, uint Full, int Rank)\>, HornOption) | Works out which familiars the board's final fight would get on its horns and stores them in FinalTeam, FinalHealers, FinalBattle and FinalLossPerUse. Returns false, changing nothing, when the board has no known final fight. | beschrieben |
| PlayerHeldByEnemies() | A610: whether an enemy in combat attacks the player. | beschrieben |
| PoisonBeforeGone | What the ticks take from the familiar before it could be gone, if it is sent off a GCD later: one GCD to the next weave window plus the measured time of a retreat (B6) - a GCD while none has been measured. | 1× bestätigt |
| PoisonForPotion | For the potion's mark (concept 21, items, rule 7): with another horn ready the retreat costs nothing, so no potion goes for the poison. | 1× bestätigt |
| PotencyOf(ActionID) | The first potency the effect text states (an axe: at the least TP; a finisher: on each enemy), 0 without one. | 1× bestätigt |
| ProtectBeforeTP(out IAction?) | Concept 01, "Rang unter den übrigen Aktionen" (A1747): before the TP go, in danger the Release that heals or protects you or stops your attackers and the Beast Mode action that lowers their damage, at the pull the Release that stops the … | beschrieben |
| PullTarget(IBattleChara, IBattleChara, bool, out IAction?) | Rule 4: the familiar holds your target, you have stood out of your reach of it for a GCD without closing in, you hold the pull's window (rule 0), and Snarl is ready by its arrival or does not come on this horn ( snarlOnThisHorn) - … | 1× bestätigt |
| PullWindowHeld(IBattleChara, IBattleChara, IBattleChara, bool) | Rule 0 for a pull: you hold until the relief that then comes. | 1× bestätigt |
| Reach | The reach of your basic attacks (Shieldsplitter, read from the game), hitbox to hitbox. | 1× bestätigt |
| Reached(IBaseAction) | = Math.Max(1, action.Target.AffectedTargets?.Length ?? 0) | abgeleitet |
| RecordFight() | Records what the fights in this area showed: the most enemies fighting at once in the last one, and whether you were in danger in any or dead. | beschrieben |
| RefreshFinalPlan() | K14 (A662): out of combat on a board, the final fight's plan again whenever what it weighs has changed - the team's HP, the feed, the largest loss of a use, a danger in this area -, so that the campsite and the shop read the plan the final … | **verlässlich** |
| ReleaseHeldByArea | Whichever of its two actions the game offers for the Release of the familiar out. | beschrieben |
| ReliefCanFollow() | B6: whether the familiar that follows can be called as soon as the one out is gone - the retreat ends before the call window of the next GCD closes that pushes no GCD back (the GCD's rest, a whole GCD, less the horn's cast time and the … | 1× bestätigt |
| RetreatBeforeNextFight() | Sends the active familiar away with the Away pet command out of combat, so a horn can call one with One with Nature or, before Battlehorn Mastery, a healing one before a boss. | beschrieben |
| SafeBy(FamiliarProfile, OneWithNatureOrder, bool, bool, bool, bool) | Whether \`familiar\` heals or protects you on a horn that spends One with Nature on \`nature\`: its Trick heals or holds the attackers off (\`trickStops\`), once the player has Trick, or the action the horn spends it on heals, protects, or holds … | 1× bestätigt |
| SafeHornReadyWithin(float) | Whether a horn with a familiar that heals or protects you comes back within \`seconds\` (B2, concept 01, A636). | 1× bestätigt |
| ScaleskinReaches | A1238: Scaleskin's barrier takes magic only and stands 15 s on a 90 s recast, so it goes once magic reaches you: a magic cast aimed at you or whose area reaches you, or an enemy attacking you whose kind has hit you with magic in this area. | 1× bestätigt |
| Score(HornOption, HornOption, HornOption, BeastmasterPet\[\], int) | Rates a set of three horn options for comparison: how many heal or protect, last, fit, stay on their horn, interrupt, and their summed damage, HP and rank. A familiar that may fall in the fight does not count as healing or protecting. | beschrieben |
| SecondsToFallUnhealed(out float) | B2 (A636): in combat with no healer alive in the party, the seconds until you fall without healing - your HP and barrier over the damage per second the enemies in combat dealt and announce (EnemyDanger, measured before any heal). | 1× bestätigt |
| SetHornsOnHornScreen() | Assigns the familiars to the three horns on the Crucible's horn screen before a battle, one click per call, by the best plan for it. | beschrieben |
| ShieldChargeFree | Whether a charge may go as damage. With a single charge (below level 36) there is none to keep beside it. | 1× bestätigt |
| ShieldChargeWayFollows | The way to a next pack can follow this fight: not on a board of the Crucible, whose battles start apart, and not while a boss fights - no pack follows before it falls. | 1× bestätigt |
| SituationalHorn(out IAction?, out bool) | \`waits\`: no horn at all for now, unlike a false without it, which leaves the call to the configured order (A1536). | 1× bestätigt |
| Slots(float) | = WeaveSlot \> 0f ? (int)MathF.Ceiling(seconds / WeaveSlot) : 0 | abgeleitet |
| SlotsUntil(IBaseAction) | = action.Cooldown.HasOneCharge ? 0 : Slots(action.Cooldown.RecastTimeRemainOneChargeRaw) | abgeleitet |
| SnarlChosen(IBattleChara?) | The enemy a Snarl was just chosen for (any rule), for the self-check of rule 6 once it goes off. | 1× bestätigt |
| SnarlHeld(IBattleChara, IBattleChara, IBattleChara?, out IBattleChara?) | Rule 6: whether a Snarl by the situation waits, and for which enemy. | 1× bestätigt |
| SnarlLine(SnarlWhy, float, float, float, float) | Returns the trace text that says why Snarl is used: HP at the floor, HP loss expected until Snarl is ready again, an arriving enemy the familiar covers, or the general situation. | beschrieben |
| SoleInterrupterAhead(uint, List\<(BeastmasterPet Pet, int Position, uint Hp, uint Full, int Rank)\>, uint, uint) | K11 (concept 21, "Der einzige Unterbrecher für einen späteren Kampf", A643, A1215): the only Soulkin familiar of the living team and its HP, when a horn spends One with Nature on Borrow, the battle about to start has no interrupt and a … | **verlässlich** |
| SoulCrushKept | W4 (A1747): Soul Crush stays for the cast to interrupt while an enemy fights whose kind casts interruptibly - used as damage shortly before, the board's only interrupt is on its 30 s recast. | beschrieben |
| SparedForFinal(IBattleChara, bool) | K11 (concept 21, "Zähnefletschen und Campsite nach Bedarf", A590): before the final fight, no Snarl on a familiar the final fight needs to heal or protect while its HP would not keep a loss for it - under Snarl it takes all that was yours … | 1× bestätigt |
| SpendTP(out IAction?) | The next use of the TP: an axe or a finisher, Trick, Rally or Rallying Cheer, or none while waiting is worth more. A step that cannot go for a GCD - out of reach, a familiar kept from acting - leaves the slot to the other side. | 1× bestätigt |
| StartStretchWithoutFamiliar(DateTime) | A975: a stretch without a familiar starts afresh - also where the familiar fell instead of being sent off. | 1× bestätigt |
| StoppingTrickOwed | A1258: the familiar out stops the enemies attacking you with its Trick, and you are in danger. | 1× bestätigt |
| StretchDetail(DateTime) | A975: what the stretch measured, for a stretch longer than a GCD; A980: whether it began at the pull, for any. | 1× bestätigt |
| TakeStep(BeastmasterTPPlan.Step, out IAction?) | Turns a step of the TP plan into its action: an axe in compass order, else the first of the four that can go; a finisher whose required status is up, else any; Trick, but not right after Parting Blow; Rally or Rallying Cheer. | beschrieben |
| TemperedReleaseNow(out IAction?) | Uses Tempered Release through whichever of its two action ids the game currently offers. The second id is asked first, but only while Tempered Release is enabled in the settings, so that one switch governs both. | beschrieben |
| TPRules() | What the plan needs of the sheets and effect texts, read once per level and familiar. | 1× bestätigt |
| TPState(in BeastmasterTPPlan.Rules) | Builds the start state of the TP plan from the live game: own and familiar TP, instincts, combo count, the running heart or finisher glow with its time left, and in how many weave slots Rally, Rallying Cheer, Avalanche Axe and Trick are … | beschrieben |
| TraceHorn(string) | One line per decision: the choice is asked every frame until the familiar is out. | 1× bestätigt |
| TraceLongestStand(DateTime) | A1257: beside the line of a stretch longer than a GCD, how long the player stood in one piece with a horn ready. | **verlässlich** |
| TraceState() | One line whenever that changes. On 02.11.2026 RSR called 28 horns in an hour with every rule built (b83dc3ce9) and no rule wrote a line or built the catalog; the files could not tell empty slots from a switch that was off. | 1× bestätigt |
| TrickComesAtOnce | A1258: a Trick falls at once: the gauge of the familiars, one for all three, holds what it costs, or Rallying Cheer brings it there. | beschrieben |
| TrickHealsOnHorn(HornOrder) | Whether the familiar on \`horn\` heals you with its Trick - the one way of healing that lasts only while it is out. | 1× bestätigt |
| UpdateInfo() | Runs the per-frame upkeep of the Beastmaster rotation: capture, familiar hits, enmity, relief, poison and retreat tracking, Crucible items and familiar revival as far as switched on, TP recording on a board, and the fight counter. | beschrieben |
| UpdateServices() | A576: what happens between fights, RSR on or off - "Turn off after combat ends" turned RSR off 30 s after each fight, and the Crucible's horn screen, team screen, campsite and shop came later; none of them ran. | 1× bestätigt |
| WaitsForNature(OneWithNatureOrder) | Returns whether the familiar out still waits for the use its horn spends One with Nature on: true for Tempered Release, for Borrow unless this horn's own Kinship runs, false on Neither or without One with Nature. | beschrieben |
| WardsAttackersElement(FamiliarProfile) | In the fight: one of the enemies fighting now does. Outside the Crucible no element is known. | **verlässlich** |
| WardsElementOf(FamiliarProfile, CrucibleBoard.Enemy\[\]?) | Before a battle: an enemy of it strikes with an element this Release takes a share off. | 1× bestätigt |
| WardsPartlyOnHorn(HornOrder) | C4 (A644, A1239, A1242): the horn's Release comes with the call and keeps off a part of the damage no source puts a figure on: it lowers the attackers' accuracy, where that lands, or on a board takes 15 % off an element one of them strikes … | beschrieben |
| WatchChargeHeld() | Traces why Shield Charge stands ready with more than one enemy within reach and does not go, with the values at that moment: a line each time the kind of reason changes, so a kind that comes back is written again. | beschrieben |
| WatchHand() | A change of the horns that RSR did not send is his: it stays until the next fight ends. | 1× bestätigt |
| WeaveSlot | The plan counts in weave slots, two to a GCD. | 1× bestätigt |
