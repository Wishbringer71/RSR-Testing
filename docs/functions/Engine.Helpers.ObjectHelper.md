# Engine.Helpers.ObjectHelper

<!-- Written by function_docs.py; changes here are overwritten. -->

Ein Typ aus Engine.Helpers.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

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
| ComputeHealthRatio(IBattleChara) | Returns the HP share (0..1) that says who needs a heal: 0.01 for a party member under a status only full healing ends, else the share he really stands at (GetActualHealthRatio). | beschrieben |
| ComputeTTK(IBattleChara, out float) | Returns the seconds a full health bar would last at a party member's rate of loss since he last stood this high, and in remaining the seconds left from now. | beschrieben |
| CountersAttacks(IBattleChara) | Whether this enemy carries a status that turns any kind of attack back on its attacker from where the player stands, while the spikes setting is on; each action asks whether its own kind is among them (Actions.ActionTargetInfo). | beschrieben |
| CountersPlayer(IBattleChara, uint) | Which attacks of the player this status of the enemy turns back from where he stands: as its text says ( StatusHelper.CounteredAttacks), and none from the front where it guards only the sides and rear (concept 03, "Gegner mit Stacheln" … | beschrieben |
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
| GetActualHealthRatio(IBattleChara) | The HP share (0..1) the character really stands at, own heals in flight counted; 0 when it is null or invalid. | beschrieben |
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
| IsHeldBack(IBattleChara) | Whether a rule of the fight keeps this enemy from being a target now: a guarded zu egg, one a kill rule holds, one BossModReborn's module forbids (concept 03, "Tötungsregeln"). | beschrieben |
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
| MustNotBeHit(IBattleChara, ICollection\<long\>) | Concept 03, "Gegner, die keine Fläche treffen darf" (A572, A588): an enemy no attack may hit, not even an area one - a stop marker while "Never attack targets with stop markers" is on, a guarded zu egg, an enemy a kill rule holds where its … | beschrieben |
| OnlyDutyRaisesReach(IBattleChara) | Concept 11, "Tote, die nur die Wiederbelebung des Inhalts aufhebt" (A616): whether only the duty's own raises bring this corpse back - it carries a status saying so, or the player does: the restriction is the duty's, every player in it … | 1× bestätigt |
| OwnEnmity(IBattleChara) | The player's enmity on this enemy in percent of the highest on its list, as the game's enemy list holds it; null when the player is not on that list. | 1× bestätigt |
| ParriesPlayerSide(IBattleChara) | Concept 03, "Gegner, die deine Seite pariert" (A734): whether this enemy's Directional Parry guards the quarter around its facing the player stands in - front, back or a flank, split at the diagonals (measured: 375 of 393 hits). | beschrieben |
| PartyEntityIds | The entity ids of the game's party list, empty when solo. The set is shared and refreshed in place at most every few milliseconds. | beschrieben |
| PhysicalKindsOf(byte) | = role == RangedRole ? AttackKinds.Physical \| AttackKinds.Ranged : AttackKinds.Physical | abgeleitet |
| PlayerAttackKinds | The kinds of attack the player's job makes: physical for a disciple of war - from range too in the ranged role - and magic for a disciple of magic; every kind for the blue mage, whose spells are of either, and when the sheet cannot be read. | 1× bestätigt |
| PlayerIsAlive() | True when the player exists, is targetable and has HP left. | beschrieben |
| PlayerIsHeldForDeathTrigger() | True while the player's healing is held back so that Living Dead can trigger: WithholdHealingForLivingDead is on, he is in that window and the healing Walking Dead needs is secured. | beschrieben |
| PlayerIsTargetOnSelf() | True when the player's current target is itself targeting the player; false without a target. | beschrieben |
| PlayerIsUnprotectedForHealing() | True when the player counts as unprotected for healing: no invulnerability that lasts, or only Living Dead while no healing is held back for it. False without a player. | beschrieben |
| PlayerPhysicalKinds | The kinds of a physical attack by the player's job: from range too in the ranged role. | 1× bestätigt |
| PlayerShootsOnly | True for a job whose every physical attack is a shot - a disciple of war in the ranged role; false for the red and blue mage, whose physical attacks include melee hits. | beschrieben |
| RatioAfterReportedDamage(IBattleChara, uint) | This member's health as a share of the maximum once the reported damage is taken off hp, the health with the heals on their way. Zero reads as dead everywhere, so it is kept for the member no heal can keep. | 1× bestätigt |
| Raycast(Vector3, Vector3, float, out RaycastHit) | Casts a ray through the game's collision geometry and returns whether it hits within the distance (yalms), with the hit. Also false when the collision module is not available, which readers take for "nothing in the way". | beschrieben |
| ReadsOwnGround() | = Player.Object is { } player && TrySnapToGround(player.Position, out \_) | abgeleitet |
| ReportedLoss(IBattleChara) | The damage reported on this member and not yet taken from the health, for healing: zero with "Heal ahead of incoming damage" off, whose text promises the HP shown now. | 1× bestätigt |
| ScoreTtkForecast(IBattleChara) | Scores the forecast made for this character earlier against what its health actually did, and files a fresh forecast for the next round. Called once per history sample. | beschrieben |
| SecondsSinceFirstSeen(ConcurrentDictionary\<ulong, DateTime\>, ulong) | Returns the seconds since this id was first asked in the given table, capped at 30; a new id is entered now and gives 0. | beschrieben |
| SideOf(IBattleChara, IGameObject) | The quarter around the enemy's facing the character stands in, split at the diagonals. | beschrieben |
| SnapToGround(Vector3) | Returns the position with its height set to the ground beneath it, or unchanged when no ground is found nearby. Does not tell whether that ground can be stood on. | beschrieben |
| SpikeOf(IBattleChara) | The status by which HasSpikes leaves this enemy alone, or null. | beschrieben |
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
