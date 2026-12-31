# Engine.State

<!-- Written by function_docs.py; changes here are overwritten. -->

Zustand des Kampfes je Frame: Gruppe, Gegner, angekündigte Treffer, Zeiten, Schutz.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

## DataCenter

The signs that a mechanic needs the player's feet although nothing marks the spot he stands on: a spread, a stack, a debuff to carry away (concept 03, "Bewegungssperre beim Wirken und die KI von BossMod", A1338). They say when the movement lock must not hold him, not that a step is due: a spell may begin under them while he stands. (beschrieben)

[DataCenter.AreaDamage.cs](../../RotationSolver/Engine/State/DataCenter.AreaDamage.cs) · [DataCenter.BMR.cs](../../RotationSolver/Engine/State/DataCenter.BMR.cs) · [DataCenter.BlackestNight.cs](../../RotationSolver/Engine/State/DataCenter.BlackestNight.cs) · [DataCenter.Channels.cs](../../RotationSolver/Engine/State/DataCenter.Channels.cs) · [DataCenter.Combat.cs](../../RotationSolver/Engine/State/DataCenter.Combat.cs) · [DataCenter.HitResponse.cs](../../RotationSolver/Engine/State/DataCenter.HitResponse.cs) · [DataCenter.JobAndGcd.cs](../../RotationSolver/Engine/State/DataCenter.JobAndGcd.cs) · [DataCenter.MechanicSigns.cs](../../RotationSolver/Engine/State/DataCenter.MechanicSigns.cs) · [DataCenter.Navmesh.cs](../../RotationSolver/Engine/State/DataCenter.Navmesh.cs) · [DataCenter.PackSize.cs](../../RotationSolver/Engine/State/DataCenter.PackSize.cs) · [DataCenter.Pets.cs](../../RotationSolver/Engine/State/DataCenter.Pets.cs) · [DataCenter.PvP.cs](../../RotationSolver/Engine/State/DataCenter.PvP.cs) · [DataCenter.SmallCastHold.cs](../../RotationSolver/Engine/State/DataCenter.SmallCastHold.cs) · [DataCenter.TankProtection.cs](../../RotationSolver/Engine/State/DataCenter.TankProtection.cs) · [DataCenter.Territory.cs](../../RotationSolver/Engine/State/DataCenter.Territory.cs) · [DataCenter.Universal.cs](../../RotationSolver/Engine/State/DataCenter.Universal.cs) · [DataCenter.cs](../../RotationSolver/Engine/State/DataCenter.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AboveContentLevel | Whether the player stands above the level the current content syncs to - an unrestricted party in older content. | beschrieben |
| ActionName(uint) | = $"{Service.GetSheet\<Action\>().GetRowOrDefault(actionId)?.Name.ToString() ?? "?"} #{actionId}" | abgeleitet |
| ActiveIpcOverrides | = State ? IpcOverrides : null | abgeleitet |
| ActivePet | Returns the game's data on the player's summoned pet, or null when there is none. | beschrieben |
| AddActionRec(Action) | Records an own spell, weaponskill or ability: sets LastAction and LastGCD or LastAbility, the time of the last action, and adds it to the record, whose oldest entry drops out when full. Other categories are ignored. | beschrieben |
| AddActionRejected(uint) | \_actionRejectedTicks\[actionId\] = Environment.TickCount64; | abgeleitet |
| AddCommandAction(IAction, double, CommandTarget?, bool) | Puts an action into the queue of commanded actions for this many seconds, in place of an entry with the same id, and sorts the queue by the time it runs out. | beschrieben |
| AddDamageRec(float) | Records damage an enemy action did to the player as a share of maximum HP; zero is ignored and the oldest entry drops out when the queue is full. DPSTaken reads it. | beschrieben |
| AddStreamHit(float, ulong) | Records a hit on the player as a share of maximum HP, with time and attacker, for the damage stream; hits of zero are ignored and the oldest entry drops out when the queue is full. | beschrieben |
| AffinityOf(BeastmasterPet) | Returns the affinity of a Beastmaster pet from the built-in table; None for an id outside it. | beschrieben |
| AimedHitLeaves(IBattleChara, out uint, out float, out float, out IBattleChara?) | Whether an enemy casts a measured hit at member, a member who is no tank, within the flag's landing window ( IsHostileCastingBase), and what it takes and leaves him: the share of his maximum HP the table of aimed hits forecasts under the … | beschrieben |
| AimedTankbusterLeaves(IBattleChara, out uint, out float, out float) | What the one tankbuster aimed at member takes and leaves him, by the tankbuster table, as shares of his maximum HP: share under the mitigation that still stands at the hit ( TankbusterTable.PredictedShare), left his HP now plus the … | beschrieben |
| AimedTankbustersLandWithin(IBattleChara) | Seconds until every tankbuster aimed at member has landed, its series included; zero when none is aimed at him, and float.MaxValue when a marker on him states no time. | beschrieben |
| AloaloIsland | = IsInTerritory(1176) | abgeleitet |
| AnimationLock | Returns the current animation lock remaining time (seconds). | beschrieben |
| AnnounceAreaShare(uint, float) | Of several casts read in one frame the largest figure stays: they reach different members, and the readers ask who falls. | beschrieben |
| AnnouncedAreaAction | The action id the currently recorded area share belongs to, or 0 when none is recorded. | beschrieben |
| AnnouncedAreaShare | The share of the weakest party member's maximum health carried by the area cast that is currently announced, under the mitigation standing when it lands ( AreaShareNow), or 0 when none is announced or its size has not been measured yet. | beschrieben |
| AnnouncedAreaShareLifetime | One GCD's worth - the player's, as the game reports it (A340). The figure describes the cast that is landing now, so it must not outlive it and steer the next decision; long enough for the defensive branch of the same window to read it. | beschrieben |
| AnnouncedHitCallsForHealFirst(out string) | Whether to heal before the announced area hit lands: it would leave an unprotected member in the critical class ( AnnouncedHitDropsUnprotectedBelow at HealthForDyingTanks), and full health would keep him out of it, or alive where the hit … | beschrieben |
| AnnouncedHitDropsBelow(float, bool, bool, out string) | = HitDropsBelow(AnnouncedAreaShare, threshold, unprotectedOnly, healHelps, out who) | abgeleitet |
| AnnouncedHitDropsUnprotectedBelow(float, out string) | Whether the announced area cast would put a living party member below the given share of maximum health, his barrier counted, among the members the hit can actually take down: an invulnerable tank sits low on purpose and is not in danger … | beschrieben |
| AnnouncedHitIsLarge | Whether the announced area hit takes at least what a large shield absorbs, under the mitigation that stands when it lands. False for a hit never measured (concept 08, "Gestreckt wird vor kleinen Treffern, gestapelt vor großen"). | beschrieben |
| AnnouncedHitKills(out bool) | How many party members the measured announced area hit takes to zero by the figures - the forecast effective health against its share, the invulnerable left out (the critical class's footing) - and whether a healer is among them. | beschrieben |
| AnnouncedShareOf(uint, IBattleChara, out float) | What a listed area cast announces: its own share ( AreaShareNow) and, on the living member it reaches who loses most, that of every other listed action landing on him within a GCD of it - no heal GCD fits between the two (concept 13 … | beschrieben |
| AnyEnemyFightsParty() | Whether a living enemy fights the party, read from the game's own objects and enemy list. | beschrieben |
| AnyHostile(Func\<IBattleChara, bool\>) | Over the targetable enemies; a reader that must see the untargetable helpers too walks AreaCasters (A277, A303). | beschrieben |
| AnyHostileCasting(Func\<Action, bool\>) | = AnyHostile(h =\> h != null && h.CastActionId != 0 && TryGetCastAction(h, out var action) && check(action)) | abgeleitet |
| AnyLiving(JobRole, bool) | A blue mage counts in the role of his Aetheric Mimicry through IsJobCategory (A526, A559). | beschrieben |
| AnyLivingHealer(bool) | Whether a healer in the party is alive, the player counted unless excludeSelf. | **verlässlich** |
| AnyLivingRaiser(bool) | Is someone alive who could raise, in the set the current raise settings draw targets from? | beschrieben |
| AnyLivingRaiser(bool, bool) | True when someone alive in the party could raise; with a raise setting that includes the alliance, also someone there. healersOnly counts healer jobs alone, otherwise Summoner and Red Mage as well. MP and cooldowns are not checked. | beschrieben |
| AnyMemberAttacked(float) | Whether an enemy has the player or a living party member as his target, within yalms of the player: the sign of a hit in PvP, where nothing announces one (concept 25, "PvP: Wechselwirkungen und Synergien", A1498). | beschrieben |
| AnyMemberCritical() | Whether a living party member is in the critical class ( ObjectHelper.IsInCriticalClass(IBattleChara)): what may otherwise wait does not. | beschrieben |
| AnyMemberToHeal() | Whether a member who takes healing lacks HP. | **verlässlich** |
| AnyRecordedActionSince(DateTime, ReadOnlySpan\<ActionID\>) | True when one of the given actions was used by the player at or after the given time, as far as the limited record reaches. | beschrieben |
| AnyRecordedActionWithin(double, ReadOnlySpan\<ActionID\>) | = AnyRecordedActionSince(DateTime.UtcNow - TimeSpan.FromSeconds(seconds), ids) | abgeleitet |
| AreaCastCanReachPlayer(IBattleChara, Action) | Whether a listed area cast can reach the player (concept 13, A218). | beschrieben |
| AreaCastIsWorthMitigating(uint, IBattleChara) | Whether an incoming area cast is big enough that the party mitigation is worth its cooldown. | beschrieben |
| AreaCastReaches(IBattleChara, Action, IBattleChara) | Whether a listed area cast reaches member, from the shape the game data gives it. | beschrieben |
| AreaCastReachesParty(IBattleChara, Action) | Whether a listed area cast reaches the party in the sense the area-defence flag needs: the player, or at least two living party members - more than a single target (concept 13, A218). | beschrieben |
| AreaCastWindowLeft(IBattleChara, bool) | As above, with the window an area cast under two GCDs has of its own (IsAreaCastInWindow). | beschrieben |
| AreaDefenseOpenFor | Seconds the area defence still stays open for the earliest announced hit (concept 08, "Rückhaltung für Schaden: der letzte Einschub gehört der Abwehr"): zero where the time of the hit is unknown or the player asked for the defence himself … | beschrieben |
| AreaHitAnnounced | Whether area damage on the party is announced, from any source, without asking how hard it lands: an area marker on the party, a listed area cast reaching the party, a large measured one even when interruptible, or a BossMod raidwide … | **verlässlich** |
| AreaHitHorizon(uint, IBattleChara?) | Seconds until the last hit of the cast: a series hits for its learned span after the cast lands, and only what stands until then counts (A460). | **verlässlich** |
| AreaHitPending | An announced area hit that has not landed yet: the area-defense signal, or a BossMod raidwide still ahead inside the mitigation window - including the last moment before it, where the signal already lets go. | beschrieben |
| AreaHitReachesPlayer | Whether the area hit that opens the area defence reaches the player himself - the question for the actions that protect only him (concept 13, A218). | beschrieben |
| AreaHitReachesPlayerForDefense | The same for what the area defence spends on the player himself: under "Skip area defence for casts that missed you" a cast that missed him last time does not count, also where the flag stands for the others it hits (concept 13, A1312). | beschrieben |
| AreaMaySparePull(bool) | Whether any area may have to spare an enemy: the guard is on, or the engage setting attacks only some enemies not fighting yet (concept 03, "Flächen, die Gegner treffen, und Gegner, die noch nicht kämpfen", A884). | beschrieben |
| AreaMeasurementTally | How often each reason decided an enemy cast that hit the player, since the plugin was loaded. | beschrieben |
| AreaMeasurementTallyText | The tally as one line for the windows. | beschrieben |
| AreaShapeReaches(IBattleChara, Action, IBattleChara) | True when the area of an enemy's cast covers this member, by the shape, size and direction of the game's data and both hitboxes. A targeted single hit reaches only its target; an action without a radius counts as reaching everyone. | **verlässlich** |
| AreaShareCallsForMitigation(float, float) | The size rule of Skip mitigation for small area casts, for a measured share: whether a hit of this size calls for the party mitigation. | beschrieben |
| AreaShareNow(uint, IBattleChara?, out float) | The share of maximum HP a listed area action of caster is expected to take when it lands: its stored unmitigated figure times what gets through the mitigation that still stands then - on the caster, and on the living party member it … | beschrieben |
| AreHostilesCastingKnockback | = \_areHostilesCastingKnockback.Value | abgeleitet |
| ArkveldEX | = IsInTerritory(1306) | abgeleitet |
| ArkveldNormal | = IsInTerritory(1300) | abgeleitet |
| AskForHostileList() | A rotation service has something to do that reads the hostile lists: with RSR and its automatic start off they are built for it too, from the next frame on, as often as with the automatic start alone. | beschrieben |
| AutoFaceTargetOnActionSetting() | = Svc.GameConfig.UiControl.GetBool(UiControlOption.AutoFaceTargetOnAction.ToString()) | abgeleitet |
| AutoOffAfterCombatEnabled | = ActiveIpcOverrides?.AutoOffAfterCombat ?? Service.Config.AutoOffAfterCombat | abgeleitet |
| AutoPvpSeriesGrindEnabled | = \_autoPvpSeriesGrindEnabled.Value | abgeleitet |
| AverageTTK | Returns the mean of the estimated seconds until each hostile target dies, over those with an estimate; positive infinity while none has one. Kept for a short time. | beschrieben |
| BaseClass() | True when the player is a starting class without a job stone, such as Gladiator or Arcanist. False without a player. | beschrieben |
| BluRole | = CurrentRotation is BlueMageRotation ? BlueMageRotation.BlueId : null | abgeleitet |
| BMPet | True while the player's summoned pet is one of the Beastmaster's. | beschrieben |
| BMPetAffinity | Returns the affinity of the summoned Beastmaster pet; None without one. | beschrieben |
| BMPetKinType | Returns the kind of the summoned Beastmaster pet, such as Beastkin or Cloudkin; None without one or for an unknown kind. | beschrieben |
| BMRActiveModuleType | Returns the name of BossModReborn's running module type, asked again at most once a second; null when there is none, the interface is missing or the call fails. | beschrieben |
| BMRCrucibleOpponents | Returns the opponents BossModReborn names for the Crucible, asked again at most every ten seconds; empty while that interface is not available. | beschrieben |
| BMREnabled | = \_bmrEnabled.Value | abgeleitet |
| BMRRaidwideCasts | The enemy casts the current BossModReborn raidwide prediction came with: those that began in the update in which its landing time first appeared. | beschrieben |
| BmrRaidwideIsSmallListedCast(out float, out uint) | Whether the current BossModReborn raidwide is the landing of listed area casts that are still being cast and that the size rule of Skip mitigation for small area casts leaves unmitigated, each with what lands beside it ( AnnouncedShareOf … | beschrieben |
| BMRTankbusterHitsPlayer | Whether BossModReborn's imminent tankbuster hits the player: its answer when the next predicted damage entry is that tankbuster - the entry's mask names who is hit, and bit 0 is always the player (BossModReborn PartyState.PlayerSlot = 0) - … | beschrieben |
| BMRTankbusterImminent | BMR predicts a tankbuster inside the user's single-target mitigation window, early enough for a press made now to count ( PressReachesBeforeSnapshot). | beschrieben |
| BMRTankbusterNames(IBattleChara) | Whether BossModReborn's imminent tankbuster names member (concept 09, "Wen eine Vorhersage außer dir nennt", A1357): the player by bit 0 of its mask, another living tank of the party once BMRTankbusterNamesEveryOtherTank. | beschrieben |
| BMRTankbusterNamesEveryOtherTank | Whether BossModReborn's imminent tankbuster names at least as many party members beside the player as the party has other living tanks. | beschrieben |
| BMRTankbusterReachesPlayer | Whether BossModReborn's imminent tankbuster reaches the player: its mask when the prediction is the next hit ( BMRTankbusterHitsPlayer), otherwise for a tank unless the scene points to the other tank ( UnnamedTankbusterIsForAnotherTank … | beschrieben |
| BossInCombat | Whether an enemy with a boss icon ( ObjectHelper.IsBossFromIcon) is alive and fighting. One reading for the Crucible's items and the deep dungeon's pomanders (A625). | beschrieben |
| BossInFight | Whether an enemy of boss rank is in the fight. By the rank of the game's sheet, not by the estimated time to kill, which takes a tough pack enemy for a boss too. | beschrieben |
| CalculatedActionAhead | Calculates the action ahead time based on the default GCD total and configured multiplier. Result is clamped to non-negative. | beschrieben |
| CanRaise() | True when the player has any means to raise: a Phoenix Down allowed by its setting, a healer, Summoner or Red Mage at the raise level, or a raise from a phantom job or a Variant or Criterion dungeon. | beschrieben |
| CastAimedAt(IBattleChara) | The target a cast names, while it is another valid character than the caster. | beschrieben |
| CastCannotBeLeft(IBattleChara, float) | Whether the player cannot walk out of the area of this cast in left seconds: a circle whose edge is farther than he runs in that time, or a cast without an effect range, which reaches everyone. | beschrieben |
| CastCertainlyDodgeable(IBattleChara) | Whether an enemy cast certainly reaches the player and a step avoids it: not aimed at him, of a shape measured exactly here (a circle or a line, and a cone or a ring whose omen names its angle or inner circle - without, they count as a … | beschrieben |
| CastDirection(IBattleChara) | A766 (concept 13, "Wirkrichtung und Ort aus dem Spiel"): the direction the game keeps for the cast, as BossMod reads it (Character.CastRotation); the omen and the hit keep it while the target moves. The caster's facing without one. | beschrieben |
| CasterRadius(IBattleChara, Action) | A731: types 3, 4 and 5 reach past the caster's hitbox, 2, 12 and 13 do not (BossModReborn's analysis, "range X+R"). | beschrieben |
| CastLeavesMemberNearDeath(IBattleChara) | Whether the cast of enemy is measured and would leave a living member it reaches at or below the line of the critical class: his forecast effective health less what the area table or the table of aimed hits gives for it under the … | beschrieben |
| CastLocation(IBattleChara) | A766: the place of a ground-targeted cast as the game keeps it (CastInfo.TargetLocation); null while it gives none. | beschrieben |
| CastReachesPlayer(IBattleChara) | Whether the enemy cast h is casting reaches the player, from the shape the game data gives it - listed or not. Read by HitSeries for the first hit of a series that is announced by a cast. | beschrieben |
| CastsBegunBetween(DateTime, DateTime) | Lists the enemy casts, untargetable helpers included, that began after the first time and up to the second, judged by how long each has been running. Each caster appears once. | beschrieben |
| CastWindowLeft(IBattleChara, bool) | The cast recognition lets go one GCD before the cast ends (IsHostileCastingBase). Beside a prediction, or for a large interruptible cast, the defence stays open until a press no longer arrives in time. | beschrieben |
| CheckUnnamedTankbuster(string) | A tankbuster hit the player: one the rule had given to the other tank ends that reading for the territory. Not when the mask named him in the meantime, which his defence then followed. | **verlässlich** |
| ClosingSpeed(IBattleChara) | Yalms per second by which the distance between the player and target shrinks, from this read and the last one; 0 on a new target or after more than a GCD without a read, negative while it grows (concept 03, "C4", A605). | beschrieben |
| CollectMeasuredHitsOn(IBattleChara, float, List\<(float LandsIn, float Share)\>) | The announced hits of measured size that reach member within within seconds, in the order they land: a cast at him, and a listed area cast that reaches him and that nobody leaves any more. | beschrieben |
| CombatFrame(bool, bool) | Called by ActionUpdater every frame it reads the combat state, after it did. | beschrieben |
| ComboTime | Returns the seconds left to continue the current combo; 0 when none runs. | beschrieben |
| CommandNextAction | Returns the next action asked for by command or another plugin, or null. Entries that have expired or were just carried out are removed on the way. | beschrieben |
| ComputeForecastAreaStats(bool, out float, out float, out float, out float) | The area-heal statistics on forecast health: each member's health carried forward to the moment a heal begun now would land ( ObjectHelper.GetForecastSurvivingShare(IBattleChara, bool)). | beschrieben |
| ComputePartyHpStats(out float, out float, out float, out float, out float) | Computes lowest, average and standard deviation of the party's health ratios, and average and deviation of the four lowest. | beschrieben |
| ConfirmPendingHeal(IBattleChara) | Called for every party member whenever the refined health is read, and before any reader of the measurement. | beschrieben |
| CopyBlacklistedNameIds(HashSet\<uint\>) | Adds the name ids of all blacklisted enemies to the given set, which is not cleared first. Safe to call from another thread. | beschrieben |
| CopyTankbusterTargetIds(List\<ulong\>) | Replaces the content of the list with the ids of everyone a tankbuster marker sits on. Safe to call from another thread. | beschrieben |
| CountedBefore(int, uint, float, IBattleChara) | Whether an earlier caster of the same action already counted for the member. | beschrieben |
| CountsBeside((IBattleChara Caster, Action Action, float Share, float LandsIn), uint, float) | True when the other cast is a different action and lands within one GCD of the given time, so both hits add up. | beschrieben |
| CurrentMp | Returns the player's MP plus what the last own action restores while its effect is still on the way, at most 10000. Without a player only that gain. | beschrieben |
| CurrentTargetToHostileType | = ActiveIpcOverrides?.HostileType ?? Service.Config.HostileType | abgeleitet |
| CurrentTinctureUseType | = Service.Config.TinctureType | abgeleitet |
| DangerFirstAlone | Concept 03, "Zielart ohne Tank und Heiler" (A525, A526, A541): the job the precept names and none beside him who holds or heals. | beschrieben |
| DefaultGCDElapsed | Returns the elapsed time since the start of the default GCD. Clamped to non-negative. | beschrieben |
| DefaultGCDRemain | Returns the remaining time for the default GCD by subtracting the elapsed time from the total recast time. Clamped to non-negative; 0 while no GCD is running. | beschrieben |
| DefaultGCDTotal | Returns the total duration of the default GCD (seconds): the length of one GCD, also while none is running. | beschrieben |
| DescribeDefenseSources() | Every source that can open the player's defence, as it stands now, for the defence trace. Reads the same predicates the flags are built from; decides nothing. | beschrieben |
| DigitsAfter(string, string, out int) | The number that follows \<key\> in \<path\>, digits only. | beschrieben |
| DPSTaken | Returns the damage the player took from enemies per second, as a share of maximum HP, over the hits of the last five seconds; 2.5 seconds are added to their span, so one hit does not count as endless. 0 without hits. | beschrieben |
| Emanation | = IsInTerritory(719) | abgeleitet |
| EmanationEX | = IsInTerritory(720) | abgeleitet |
| EnemiesAttackAnotherTankOnly(ulong) | True when an enemy attacks another living tank of the party and none attacks the player. Enemies on other members do not matter. | beschrieben |
| EngageSparesUnengaged | Outside deep dungeons (their options decide there) and PvP, an engage setting other than "All targets" leaves some enemies not fighting yet unattacked; an area must not attack them either (A884). | beschrieben |
| FanAngle(string) | The angle a cone's omen names after "fan". | beschrieben |
| FindAreaDefenseOpenFor() | Returns the seconds until the open area defence closes for the earliest announced hit; 0 when that time is unknown, for a marker or a command, and float.MaxValue while the defence is not open. | beschrieben |
| FindAreaHitOnPlayer(bool) | True when an area hit is about to reach the player: a marker, a predicted raidwide in the mitigation window unless it leaves him out, or a listed area cast that reaches him, large interruptible ones included by setting. | beschrieben |
| FindMarkerBoss() | Returns the name id of the living hostile target with the most maximum HP, 0 without one. Used to tell markers of different bosses apart. | beschrieben |
| FindPackForAreaAttacks() | True when, for one of the player's enabled and learned area GCDs, enough fighting enemies stand within its radius around one of them that is in job range. False unless area actions are set to Full. | beschrieben |
| FindSingleDefenseOpenFor() | Returns the seconds until the open single-target defence closes for the earliest announced tankbuster; 0 for a marker, a command or an unknown reason. | beschrieben |
| FindUnnamedTankbusterForAnotherTank() | True when BossModReborn predicts a tankbuster without a usable target and the scene points to another tank. Remembers when it lands, so a hit on the player after all is noticed, and stays false in an area where that has happened. | beschrieben |
| FloorAt(Vector3, float) | Concept 03, "Arenagrenzen ohne BossMod-Modul" (A934, A1408, A1670): whether floor lies under point, not an abyss or a hole in the arena. | beschrieben |
| ForecastMinHp(bool) | The lowest forecast health in the party, from the same members and the same moment as ComputeForecastAreaStats: what the downtime heal's threshold reads (A358). | beschrieben |
| ForgetSmallCastHold() | Forgets the current hold for a small cast: its casts, its time and the damage it landed with. | beschrieben |
| FriendlyPartyNpcHealRaiseEnabled | = ActiveIpcOverrides?.FriendlyPartyNpcHealRaise ?? Service.Config.FriendlyPartyNpcHealRaise3 | abgeleitet |
| GCDTime(uint, float) | Calculates the total GCD time for a given number of GCDs and an optional offset. | beschrieben |
| GetActivePlannedAction(uint) | Returns the currently active planned action (if any) matching the given adjusted action id, i.e. | beschrieben |
| GetCommandTarget(IAction) | Returns the target given with a commanded action, compared by action id; null when the command has none, has expired or does not exist. | beschrieben |
| GetCompanion() | Returns the game object of the player's companion chocobo, or null without one or without a player. | beschrieben |
| GetLastHealLanding(uint) | How the last cast of this action landed, or null when none has been seen. | beschrieben |
| GetObservedHealPerCast(uint) | What one cast of this action restores to one target, in health points, or 0 when it has not been observed since the last territory change. | beschrieben |
| GetPartyMemberHPRatio(IBattleChara) | Returns a member's health ratio (0..1) with an own heal on its way added and reported damage taken off; 0 without maximum HP. Also confirms the pending heal, follows others' heals and drops the projected heal once it has landed. | beschrieben |
| GetPet() | Gets the players pet IBattleChara? pet | beschrieben |
| GuardsAgainstPull(bool) | Whether an action may not reach an enemy that is not fighting yet: in a deep dungeon its own options decide - the one for heals that also deal damage ( healsToo), which lets a heal go while a party member is in the critical class (a death … | beschrieben |
| HasAttackedTargets | True when the list of enemies the player has damaged since the last reset is not empty. | beschrieben |
| HasCompanion | True while the player's companion chocobo is out. | beschrieben |
| HasHostilesInMaxRange | = NumberOfHostilesInMaxRange \> 0 | abgeleitet |
| HasHostilesInRange | = NumberOfHostilesInRange \> 0 | abgeleitet |
| HasLivingRaiser(IEnumerable\<IBattleChara\>?, bool, bool) | True when the list holds a living healer, or without healersOnly a Summoner or Red Mage, whose level has the raise. excludeSelf leaves out the player; Arcanists do not count. False for a missing list. | beschrieben |
| HasPet() | = Svc.Buddies.PetBuddy != null | abgeleitet |
| HasSecondLimitBreakBar | = FFXIVClientStructs.FFXIV.Client.Game.UI.UIState.Instance()-\>LimitBreakController.BarCount \> 1 | abgeleitet |
| HitDropsBelow(float, float, bool, bool, out string) | Whether a hit of that share would put a living party member below the threshold. | beschrieben |
| HitDueWithin(IBattleChara, float) | Whether a hit on member is due within seconds: an enemy targets him, whose next attack has no announced time, or a cast on screen that is aimed at him or whose area reaches him ends by then (concept 07, "Ein Angriffszauber weicht der … | beschrieben |
| HorizontalDistance(Vector3, Vector3) | Returns the distance between two points in yalms, ignoring height. | beschrieben |
| HostileTarget | Gets or sets the enemy RSR attacks. Only its id is kept and looked up again at each read, first at its last place in the object table; null when none is set or it is gone. | beschrieben |
| HPNotFull | = PartyMembersMinHP \< 1 \|\| AnyMemberToHeal() | abgeleitet |
| ImperviousPastAimedTankbuster(IBattleChara) | Whether every tankbuster aimed at member lands while he stands under Hallowed Ground or Superbolide: each has a hit that is timed, a cast or a BossModReborn prediction, and the invulnerability lasts past it. | beschrieben |
| InCone(Vector3, Vector3, float, float, IBattleChara) | A731: whether \<member\> stands in a cone from \<origin\> towards \<direction\> - within its reach and its angle, its hitbox in favour of the hit. | beschrieben |
| InEffectTime | = Environment.TickCount64 \<= \_effectEndTick | abgeleitet |
| InterjectLevel | = \_interjectLevel ??= LevelOf(ActionID.InterjectPvE) | abgeleitet |
| InterjectTakes(IBattleChara) | Whether the tank's interrupt takes this cast: it can be interrupted ( ObjectHelper.CanInterrupt, which includes "Interrupt enemy casts"), and Interject is learned at the player's level and off cooldown. | beschrieben |
| InUnrestrictedParty | Whether the running content was entered as an unrestricted party: the duty finder's last popped entry is this content and was popped so. | beschrieben |
| InVariantDungeon | = TheMerchantsTaleAdvanced \|\| TheMerchantsTale \|\| AloaloIsland \|\| MountRokkon \|\| SildihnSubterrane | abgeleitet |
| IsActivated() | = Player.Available && (State \|\| IsManual \|\| Service.Config.TeachingMode) && !PvPAutomationBlocked | abgeleitet |
| IsActivatedIPC() | = Player.Available && (State \|\| IsManual) && !PvPAutomationBlocked | abgeleitet |
| IsAgriasCastingSpecialIndicator() | True while Agrias's Judgment Blade (14423) in Orbonne resolves within 2.5 seconds. | beschrieben |
| IsAnyHostileCastingArea() | True while any enemy, untargetable helpers included, casts a listed area hit in its window that reaches the party and is worth mitigating. | beschrieben |
| IsAnyHostileCastingAreaForMyDefense() | True while an enemy casts an area hit worth mitigating, leaving out casts that missed the player last time without hitting two others. Used in place of the plain check when casts that missed him are skipped. | beschrieben |
| IsAnyHostileCastingAtPlayer(ulong) | The tank's reading of an unlisted cast - an enemy casting at the one it is attacking - narrowed to casts whose target is the player. | beschrieben |
| IsAnyHostileCastingKnockback() | True while an enemy, untargetable helpers included, casts a listed knockback that can reach the player; stores that caster and action in KnockbackReachingPlayer, or null when there is none. | beschrieben |
| IsAnyHostileCastingListedTankBusterAtMe() | True while an enemy, helpers included, casts an action from the tankbuster list at the player in its window. False without a player. | beschrieben |
| IsAnyHostileCastingTank() | True while any enemy casts a tankbuster in its window: a listed one, or for a targetable enemy also any cast at its own target. Untargetable helpers count only with a listed one. | beschrieben |
| IsAreaCastEnemy(IBattleChara) | Whether h counts as an enemy for the cast recognition: targetable and hostile, or an untargetable enemy casting a listed action ( IsListedHostileCast; the area list since A277, the tankbuster and knockback lists and the measured … | beschrieben |
| IsAreaCastInWindow(IBattleChara, Func\<Action, bool\>) | The window in which a listed area cast is answered (concept 13, "Ein kurzer Cast bekommt ein Fenster von einem GCD"): the one of IsHostileCastingBase, and for a cast under two GCDs, whose window there is shorter than a GCD or none, the … | beschrieben |
| IsAreaVfxReachingPlayer() | True while a marker announces an area hit on the player: a stack or shared marker on him or his party, or a spread marker on himself. A spread on another member does not count. | beschrieben |
| IsAverageTTKKnown | False while no hostile has a time to kill yet, e.g. early in a pull or during downtime. AverageTTK is PositiveInfinity then, so a consumer comparing it with \> or \>= lets the action through. | beschrieben |
| IsBmrRaidwide(float) | Whether one of the BMR\*In values is the raidwide BMRRaidwideCasts describes. A tankbuster at the same moment takes precedence: its prediction says itself that the heavy hit is now. | beschrieben |
| IsCastingAreaVfx() | True while a queued stack, shared or spread marker sits on the player or a member of the own party, NPC members included. Markers on other groups do not count. | beschrieben |
| IsCastingMultiHit() | True while a stack marker for several hits in a row is queued, on anyone, the player's own party or not. False without a player. | beschrieben |
| IsCastingTankbuster(IBattleChara) | Whether a caster of AreaCasters is casting a tankbuster: a listed one for an untargetable helper, for a targetable enemy also one cast at its own target (A303). | beschrieben |
| IsCastingTankVfx() | Whether a tankbuster marker stands on a member of the party ( TankbusterTargetIds). | beschrieben |
| IsCastingVfx(ConcurrentQueue\<VfxNewData\>, Func\<VfxNewData, bool\>) | True when any queued visual effect passes the given check; false for an empty queue. | beschrieben |
| IsCastResolving(IBattleChara?, float, string, ReadOnlySpan\<uint\>) | True when the enemy casts one of the given actions and at most the given seconds are left. The source name only appears in the debug log. | beschrieben |
| IsConeCastType(byte) | = castType == (byte)CastType.Cone \|\| castType == ConeFromCentreCastType | abgeleitet |
| IsDashSafe(Vector3, Vector3) | Returns true if the dash from from to to is safe, or if BossModReborn IPC is unavailable. | beschrieben |
| IsExtremeCastingSpecialIndicator() | True if any hostile in M10S is currently casting action 46553 or 46554. | beschrieben |
| IsFalsifiedTankbusterMarker(string) | Whether a fight in this area has shown this marker path not to be followed by a hit. | beschrieben |
| IsFixedDashSafe(float, bool) | Returns true if a dash of range yalms along the player's facing - backwards when backwards is set - is safe, or if BossModReborn IPC is unavailable. | beschrieben |
| IsFollowUpOfKeptChannel(uint) | A733: the follow-up a kept channel lets go - Divine Cataract out of Chelonian Gate's Auspicious Trance. | beschrieben |
| IsHostileCastingAOE | = \_isHostileCastingAoe.Value | abgeleitet |
| IsHostileCastingAOEForMyDefense | IsHostileCastingAOE for the player's own area defence: under "Skip area defence for casts that missed you", a listed cast whose last landing left the living player untouched does not count (A205), unless it hit two others: the flag opens … | beschrieben |
| IsHostileCastingArea(IBattleChara) | True while the enemy casts an action from the area list that reaches the player or two party members and is large enough to mitigate, within the cast window for area casts. Asking also records the announced damage and traces a skipped cast. | beschrieben |
| IsHostileCastingAreaUnrated | An area cast is announced that will reach the player - without asking whether it is worth mitigating. | beschrieben |
| IsHostileCastingBase(IBattleChara, Func\<Action, bool\>) | True when an enemy's uninterruptible cast, longer than a GCD, has between one and two GCDs left and its action passes the check. The last GCD before the hit is not covered, as a press would hardly arrive in time. | beschrieben |
| IsHostileCastingKnockback(IBattleChara) | = IsHostileCastingBase(h, static act =\> OtherConfiguration.HostileCastingKnockback.Contains(act.RowId)) | abgeleitet |
| IsHostileCastingLargeArea | An enemy is casting an action whose measured area damage is large, that will reach the player, and that lands within about one GCD. | beschrieben |
| IsHostileCastingListedTank(IBattleChara) | Whether the hostile is casting an action from the curated tankbuster list, without the target-identity fallback that IsHostileCastingTank adds on top of it. | beschrieben |
| IsHostileCastingStop | = \_isHostileCastingStop.Value | abgeleitet |
| IsHostileCastingStopBase(IBattleChara, Func\<Action, bool\>) | True when the character's uninterruptible cast passes the check and is within CastingStopTime of its end, or at any time with "Stop for the whole cast" on. Interruptible casts never count. | beschrieben |
| IsHostileCastingTank(IBattleChara) | True while the enemy casts something from the tankbuster list, or anything at its own current target, within the window of IsHostileCastingBase. The second case also matches ordinary uninterruptible casts. | **verlässlich** |
| IsHostileCastingTankBusterAtMe | True if a hostile is casting a tankbuster at the player specifically, whatever their role. | beschrieben |
| IsHostileCastingToTank | = \_isHostileCastingToTank.Value | abgeleitet |
| IsHostileStop(IBattleChara) | = IsHostileCastingStopBase(h, static act =\> OtherConfiguration.HostileCastingStop.Contains(act.RowId)) | abgeleitet |
| IsInAllianceRaid | True in one of the listed alliance raid areas. The Cloud of Darkness (Chaotic) is not in the list. | beschrieben |
| IsInBozja | = IsInBozjanFieldOp \|\| IsInDelubrumNormal \|\| IsInDelubrumSavage | abgeleitet |
| IsInBozjanFieldOp | = Content.ContentType == ECommons.GameHelpers.ContentType.FieldOperations && Territory?.ContentType == TerritoryContentType.SaveTheQueen | abgeleitet |
| IsInBozjanFieldOpCE | = IsInBozjanFieldOp && StatusHelper.PlayerHasStatus(false, StatusID.DutiesAsAssigned) | abgeleitet |
| IsInCenoteJaJaGural | = TerritoryID == 1209 | abgeleitet |
| IsInCOD | = TerritoryID == 1241 | abgeleitet |
| IsInCrucible | = IsinFirstBoard \|\| IsinSecondBoard \|\| IsinThirdBoard \|\| IsinFirstMasterBoard \|\| IsinSecondMasterBoard | abgeleitet |
| IsInDeepDungeons | = Territory?.ContentType == TerritoryContentType.DeepDungeons | abgeleitet |
| IsInDelubrumNormal | True in Delubrum Reginae in its normal version. | beschrieben |
| IsInDelubrumSavage | True in Delubrum Reginae in its savage version. | beschrieben |
| IsInDMU | = TerritoryID == 1363 | abgeleitet |
| IsInDSR | = TerritoryID == 968 | abgeleitet |
| IsInDuty | = Svc.Condition\[ConditionFlag.BoundByDuty\] \|\| Svc.Condition\[ConditionFlag.BoundByDuty56\] | abgeleitet |
| IsInDutyReplay() | True while a duty recording is being played back; false without a player. | beschrieben |
| IsInEurekaFieldOp | = Territory?.ContentType == TerritoryContentType.Eureka | abgeleitet |
| IsInFate | = PlayerFateId != 0 && !IsInBozja && !IsInOccultCrescentOp | abgeleitet |
| IsInFieldOperations | = Content.ContentType == ECommons.GameHelpers.ContentType.FieldOperations | abgeleitet |
| IsInFieldRaid | = Content.ContentType == ECommons.GameHelpers.ContentType.FieldRaid | abgeleitet |
| IsinFirstBoard | = TerritoryID == 1339 | abgeleitet |
| IsinFirstMasterBoard | = TerritoryID == 1342 | abgeleitet |
| IsInForkedTowerBlood | = IsInOccultCrescentOp && StatusHelper.PlayerHasStatus(false, StatusID.DutiesAsAssigned\_4228) | abgeleitet |
| IsInFRU | = TerritoryID == 1238 | abgeleitet |
| IsInM10S | = TerritoryID == 1323 | abgeleitet |
| IsInM11S | = TerritoryID == 1327 | abgeleitet |
| IsInM12S | = TerritoryID == 1325 | abgeleitet |
| IsInM9S | = TerritoryID == 1321 | abgeleitet |
| IsInMaskedCarnivale | = Territory?.ContentType == TerritoryContentType.TheMaskedCarnivale | abgeleitet |
| IsInMonsterHunterDuty | = RathalosNormal \|\| RathalosEX \|\| ArkveldNormal \|\| ArkveldEX | abgeleitet |
| IsInNorthHorn | = IsInOccultCrescentOp && TerritoryID == 1346 | abgeleitet |
| IsInOccultCrescentOp | = Territory?.ContentType == TerritoryContentType.OccultCrescent | abgeleitet |
| IsInPalaceOfTheDead | True on any floor of the Palace of the Dead, by area id. | beschrieben |
| IsInPilgrimsTraverse | True in one of the ten listed areas of Pilgrim's Traverse, by area id. | beschrieben |
| IsInQuestBattle | = Territory?.ContentType == TerritoryContentType.QuestBattles | abgeleitet |
| IsinSecondBoard | = TerritoryID == 1340 | abgeleitet |
| IsinSecondMasterBoard | = TerritoryID == 1343 | abgeleitet |
| IsInSouthHorn | = IsInOccultCrescentOp && TerritoryID == 1252 | abgeleitet |
| IsInTEA | = TerritoryID == 887 | abgeleitet |
| IsInTerritory(ushort) | = TerritoryID == territoryId | abgeleitet |
| IsInTheAquapolis | = TerritoryID == 558 | abgeleitet |
| IsInTheDungeonsofLyheGhiah | = TerritoryID == 879 | abgeleitet |
| IsInTheExcitatron6000 | = TerritoryID == 1000 | abgeleitet |
| IsInTheFinalVerse | = IsInTerritory(1311) \|\| IsInTerritory(1333) | abgeleitet |
| IsInTheHiddenCanalsofUznair | = TerritoryID == 725 | abgeleitet |
| IsInTheLostCanalsofUznair | = TerritoryID == 712 | abgeleitet |
| IsInTheShiftingAltarsofUznair | = TerritoryID == 794 | abgeleitet |
| IsInTheShiftingGymnasionAgonon | = TerritoryID == 1123 | abgeleitet |
| IsInTheShiftingOubliettesofLyheGhiah | = TerritoryID == 924 | abgeleitet |
| IsinThirdBoard | = TerritoryID == 1341 | abgeleitet |
| IsInTOP | = TerritoryID == 1122 | abgeleitet |
| IsInTreasureHunt | = Territory?.ContentType == TerritoryContentType.TreasureHunt | abgeleitet |
| IsInUCoB | = TerritoryID == 733 | abgeleitet |
| IsInUwU | = TerritoryID == 777 | abgeleitet |
| IsInVaultOneiron | = TerritoryID == 1279 | abgeleitet |
| IsInWindurst | = TerritoryID == 1368 | abgeleitet |
| IsKnownTankbusterCastAt(IBattleChara?, ulong) | An enemy - a helper too - casting at the member with this id an action on the tankbuster list or one the tankbuster table has measured, in the window of the cast recognition. | beschrieben |
| IsLakshmiCastingSpecialIndicator() | True while an attack of Lakshmi that Vril is for resolves within 3 seconds, or Alluring Embrace is to come. | **verlässlich** |
| IsLichCastingSpecialIndicator() | True while the Lich's Alexandrian Quake (46419) or Alexandrian Thunder (46427) in the quest battle resolves within 3 seconds. | beschrieben |
| IsListedHostileCast(uint) | Whether an untargetable enemy casting this action is read as an enemy: the action is on the area, tankbuster or knockback list, or the tankbuster table has measured it. | beschrieben |
| IsMagicalDamageIncoming() | Determines whether any hostile is casting an action whose attack type is magical ( AttackType.RowId == 5). | beschrieben |
| IsMovementDestinationSafe(Vector3) | Returns true if the destination is safe to move to, or if BossModReborn IPC is unavailable. | beschrieben |
| IsMoving | = Player.IsMoving \|\| BMRIsMoving | abgeleitet |
| IsOnStaging() | True when Dalamud does not run on its release track, a track it does not name included; false when the version cannot be read. Stores the answer in DalamudStagingEnabled. | beschrieben |
| IsOtherPartyMember(ulong, ulong) | Whether this object is a party member other than the one with exceptId: a cast aimed at him is his. | beschrieben |
| IsOwnPartyMarker(ulong) | Whether a marker sits on the player or a member of his own party, Duty Support companions included whatever the NPC party setting says: they share the stack as a player would. | beschrieben |
| IsPackTimeToKillKnown | False while no hostile in combat has a measured fall; PackTimeToKill is PositiveInfinity then. | beschrieben |
| IsPhysicalDamageIncoming() | Determines whether any hostile is casting an action whose attack type is slashing, piercing, blunt or shot ( AttackType rows 1 to 4). | beschrieben |
| IsPluginLoaded(string, string) | True when an installed plugin with this display name or internal name is loaded; case is ignored. | beschrieben |
| IsPvP | = Territory?.IsPvP ?? false | abgeleitet |
| IsRotationTypeAllowed(Job, RotationType) | True when a rotation of this type may be used on the job: always for Blue Mage and Beastmaster, otherwise only the player's type, or Evolved for jobs that have no other. That list of jobs is empty, so the type has to be Reborn. | beschrieben |
| IsShortCast(IBattleChara?) | Under two GCDs in all: the cast window, one to two GCDs before the end, is shorter than a GCD. | beschrieben |
| IsTankbusterAimedAt(IBattleChara) | Whether a known tankbuster is aimed at member: a tankbuster marker on him ( TankbusterTargetIds), or an enemy casting at him an action on the tankbuster list or one the tankbuster table has measured; or a BossModReborn tankbuster that … | beschrieben |
| IsTankbusterMarkerPath(string) | Whether a VFX path is one of the tankbuster markers, before the learned exclusions. | beschrieben |
| IsTankbusterVfxOn(ulong) | Whether a tankbuster lock-on VFX that is not on the learned list of markers without a hit sits on objectId. A marker fixes whom its tankbuster hits, whatever the enmity (concept 09, "Wann eine Herausforderung den Treffer noch umlenkt"). | beschrieben |
| IsTankbusterVfxOnPlayer() | Whether a tankbuster lock-on VFX currently sits on the player. Read-only counterpart to IsCastingTankVfx, which also rebuilds TankbusterTargetIds and answers for the party rather than for the player alone. | beschrieben |
| IsTheUnmaking | = TerritoryID == 1362 | abgeleitet |
| IsTrackedVfxPath(string) | True for the path of a marker effect: anything in the lock-on folder, and two duty-specific stack markers that lie elsewhere. Case is ignored. | beschrieben |
| IsTyrantCastingSpecialIndicator() | True if any hostile in M11S is currently casting Charybdistopia (46117). | beschrieben |
| IsTyrantCastingSpecialIndicator2() | True from the moment the Tyrant has cast both Scythe (46115) and Axe (46114) until its next Charybdistopia (46117) finishes. | beschrieben |
| Job | = Player.Job | abgeleitet |
| JobRange | Returns the range in yalms at which the job fights: 3 for tanks and melee, 5 in PvP, and 25 for everyone else or without a player. | beschrieben |
| KeptChannelRunning | Whether a channel of the player runs that another action would end and that is still of use (concept 03, "Ein Kanal, den eine weitere Aktion beendet", A380, A733): Flamethrower and Apokalypsis while their status stands, he stands still and … | **verlässlich** |
| KnownTankbusterAtATank() | True when a tankbuster is known to be aimed at a living tank of the party, the player included: by marker, by a listed or measured cast at him, or by a BossModReborn prediction that names him. | beschrieben |
| LargeAreaCast(bool) | True in combat when a listed area cast, interruptible or not, reaches the party within the last GCD before it lands and is expected to take at least a large barrier's share of HP. Records the announced damage; sparesGazes leaves out gazes. | beschrieben |
| LargeAreaToMitigate | The same question asked for a mitigation, which spares a gaze where the size rule is on (concept 13, "Gegen einen Blick keine Gruppenminderung"). | beschrieben |
| LargeShieldShare | What a large shield absorbs, as a share of maximum HP: the point from which an area hit counts as a big one regardless of how healthy the party is. | beschrieben |
| LargestPack(float) | The most fighting enemies within a radius of one of them, that one included; the centre within the player's reach. | beschrieben |
| LastComboAction | Returns the action the game's combo stands on; None when the combo has run out or that action is neither a weaponskill nor a spell. | beschrieben |
| LastLandingMissedPlayer(IBattleChara) | A cast aimed at the player reaches him by definition, whatever happened last time. | beschrieben |
| LastResortDeficit(IBattleChara, float, out float, float) | Whether the next damage on member that no heal GCD can still answer leaves him at or below the critical class's line, and by how much ( deficit, a share of his maximum HP; the whole of it when the damage has no measured size). | beschrieben |
| LastResortDeficitNow(IBattleChara, float, out float, float, out float) | The question at this frame; castLandsIn: when the cast that made the answer true lands, -1 when no cast on screen did. | beschrieben |
| LastResortRelied | The measured hits the last LastResortDeficit found the member surviving by their sum, each with the seconds until it lands. Read right after a call that returned false; after true it means nothing. | beschrieben |
| LastResortUnlisted | The unlisted area cast that made the last LastResortDeficit answer with the whole deficit, with the seconds until it lands; no action when something else answered (concept 07, "Ungelistete Flächenwürfe im letzten Ausweg", A1077). | beschrieben |
| LastTankbusterCastLandsWithin(ulong, bool) | Seconds until the last known tankbuster cast at this member has landed: the rest of its cast, one GCD for the hit to arrive and, where asked, the span of its series. Negative without one. | beschrieben |
| LastUseOf(uint, uint) | When the player last used the action with either id, by the record of his last actions; null when it is not in the record, which holds the last QUEUECAPACITY actions and starts over after a fight. | beschrieben |
| LearnedAreaShare(uint) | The area table's figure for actionId, zero when it has none: for the danger an enemy announces ( EnemyDanger), a reader that only protects - a higher figure makes the caster more urgent, and none leaves it as it was (concept 13, "Stufe 2" … | beschrieben |
| LeastBarrierAt(float) | The smallest barrier a living party member still has in that many seconds, as a share of his maximum HP. | beschrieben |
| LevelOf(ActionID) | The level an action is learned at, from the action sheet (Raise 12, Verraise 64 today). | beschrieben |
| LowestPartyMembersAverHP | Returns the average expected health ratio (0..1) of the four lowest living party members, or of all when there are fewer. 0 when there is nobody. | beschrieben |
| LowestPartyMembersDifferHP | Returns the standard deviation of the expected health ratios of the four lowest living party members, or of all when there are fewer. 0 when there is nobody. | beschrieben |
| MarkerLockHolds(string, bool) | Whether the marker entry key is locked as "no tankbuster" in the running game version (concept 13, "Stufe 4", 4a): a lock from an earlier version, or from before stage 4, is a hypothesis and does not hold - the marker counts as a … | beschrieben |
| MechanicNeedsFeet(float, out string) | Whether the game shows a mechanic the player may have to walk for within window seconds: a head marker on him whose hit has not come, whatever its kind; a marker on another member of the party that is no tankbuster's; or a harmful status … | beschrieben |
| MergedStatus | = AutoStatus \| CommandStatus | abgeleitet |
| MitigationDecidesLife(IBattleChara, IBattleChara, StatusID, float) | Whether mitigation decides over member's life at the area hit caster announces, landing in landsIn seconds when what stands of it now has run out: he dies without it and lives with it, his barrier counted (concept 03, "Kanäle", A1392). | beschrieben |
| MobsTime | True when at least as many visible enemies stand within job range as the setting for automatic defence asks for. | beschrieben |
| MountRokkon | = IsInTerritory(1137) | abgeleitet |
| MoveModeSetting() | = Svc.GameConfig.UiControl.GetUInt(UiControlOption.MoveMode.ToString()) | abgeleitet |
| NavmeshDescribesArena() | True when vnavmesh is ready and the player himself stands on its mesh, so its answers can be trusted for this arena. False when the plugin is missing or the call fails. | beschrieben |
| NavmeshFloorAt(Vector3, float) | Returns whether vnavmesh has floor at the point within the given reach in yalms; null when it does not describe the arena, is missing or fails, so the caller has to ask elsewhere. | beschrieben |
| NextAbilityToNextGCD | Time until the next ability relative to the next GCD window. Non-negative (clamped to 0). | beschrieben |
| NextFrame() | = Frame++ | abgeleitet |
| NoFightFollowsInThisDuty | A trial or an eight-player raid: one encounter, after whose boss no fight follows. | beschrieben |
| NoPoslock | True while the movement lock must not hold: it is switched off, the player is in an event, the unlock key or R1 on the gamepad is held, or both mouse buttons with that option on. | beschrieben |
| NoTankBeside | No tank of the party is alive beside the player, a blue mage counting in his mimicry's role: nobody holds the enemies off him (concept 01, C1 at the pull, A542). | beschrieben |
| NoTankNoHealerBeside | No tank and no healer of the party is alive beside the player: nobody holds the enemies off him and nobody heals him but himself. | beschrieben |
| NoteBmrRaidwide(float) | Called with every reading of BMRNextRaidwideIn, after the hostile lists of the same update are built: keeps BMRRaidwideCasts for the prediction it describes. | beschrieben |
| NoteBmrRaidwideHeld(float, uint) | Records that the area defence was held for the current BossModReborn raidwide because it is the landing of a small listed cast: the probe of the cast path, and one trace line per prediction. | beschrieben |
| NoteCastsBeside(uint, float, float) | One trace line per cast; asked every frame, a note less than a GCD after the last is the same cast. | beschrieben |
| NoteMitigationSkipped(uint, string, float) | Notes that no area mitigation goes out for this cast, with the time, and writes one trace line per cast: a repeat within a GCD of the last note counts as the same cast. A given share is written as the expected damage. | beschrieben |
| NoteOwnMarker(VfxNewData) | A tracked effect appeared: a head marker on the player waits for its hit from now on. | beschrieben |
| NoteOwnMarkerHit() | The marker before it has resolved: an enemy's action other than an auto-attack hit the player, or the fight is over. | beschrieben |
| NoteProactiveMitigationHeld(float, uint) | As NoteBmrRaidwideHeld, for a mitigation refreshed ahead of a prediction ( Hold a predicted mitigation while a small cast is running). | beschrieben |
| NoteSmallCastHold(string, float, uint, ref DateTime) | Records that a defence is held back because BossModReborn's predicted raidwide belongs to a small cast or a gaze. The first note for a prediction closes the hold before it and writes a trace line; later ones only refresh the time. | beschrieben |
| NoteTankbusterHelpHeld(IBattleChara, uint, float, float, float) | Writes once per hit that help for member is held back: the measured tankbuster actionId takes share and leaves him left of his maximum HP. | beschrieben |
| NoteUnconfirmedReading(string, uint, float) | One trace line per cast where a reader that would leave protection out on a learned figure does not, because the running game version has not confirmed it (concept 13, "Stufe 2"). what says what happens instead. | beschrieben |
| NotFightingYet(IBattleChara) | Concept 03 (A833): whether enemy is not fighting yet - it holds no target and its figure is not in combat (a fighting enemy can hold no target for a moment, casting at the ground or between phases). | beschrieben |
| NotInCombatDelay | = \_notInCombatDelay.Delay(!InCombat) | abgeleitet |
| NumberOfAllHostilesInMaxRange | = NumberOfHostilesInMaxRange | abgeleitet |
| NumberOfAllHostilesInRange | = NumberOfHostilesInRange | abgeleitet |
| NumberOfHostilesInMaxRange | Counts the hostile targets within 25 yalms of the player, whatever the job. | beschrieben |
| NumberOfHostilesInRange | Counts the hostile targets closer to the player than the job's own range (JobRange). | beschrieben |
| NumberOfHostilesInRangeOf(float) | Counts the hostile targets closer to the player than the given range in yalms. | beschrieben |
| NumberOfPartyMembersInRangeOf(float) | Counts the party members closer than the given range in yalms, the player himself included. | beschrieben |
| OmenShape(Action) | A731 (concept 13, "Wen die Form erreicht"): the angle of a cone and the inner radius of a ring as the action's omen names them - "gl\_fan060\_1bf" a cone of 60 degrees, "gl\_sircle\_2010bf" a ring with the figures 20 and 10, as BossModReborn's … | beschrieben |
| OnlyAidsEnemy(uint) | What the game was seen to do with this action where it landed (concept 08, "Andere schädliche Wirkungen"): strengthen or heal an enemy and harm no member - an enemy's buff on itself, which has the shape of a party-wide cast. | beschrieben |
| Orbonne | = IsInTerritory(826) | abgeleitet |
| OutOfContentSync | Whether a reading taken now lies outside the content's sync - above its level, or in an unrestricted party - and is therefore stored by no learned size (A452, A466). | beschrieben |
| OutOfContentSyncReason | Why OutOfContentSync holds, in the words of the trace. | beschrieben |
| PackForAreaAttacks | Whether enough fighting enemies stand together for one of the player's own area GCDs: as many as that action asks for, within its radius around one of them. | beschrieben |
| PackTimeToKill | Concept 03, "Das Ende der Gruppe" (A591): the time until the last hostile in combat falls - their HP over their common fall per second from the health history, as if the damage went on to the others after each fall. | beschrieben |
| PackTimeToKillCorrected | Concept 03, "Die korrigierte Restzeit der Gruppe" (A1228): PackTimeToKill with each hostile's fall multiplied by how far its own forecast has been off ( ObjectHelper.GetTtkBias, 1 where none is measured). | beschrieben |
| PartyFights | Whether the party is in a fight: the player is ( InCombat), or an enemy already aims at a member. | beschrieben |
| PartyMembersAverHP | Returns the average expected health ratio (0..1) of the living party members; those an area heal cannot help count as full. 0 when there is nobody. | beschrieben |
| PartyMembersDifferHP | Returns the standard deviation of the living party members' expected health ratios, on the 0..1 scale: how unevenly the party is hurt. 0 when there is nobody. | beschrieben |
| PartyMembersHP | Yields the expected health ratio (0..1) of each valid party member above 0, computed at each enumeration. Unlike the party averages it does not count members an area heal cannot help as full. | beschrieben |
| PartyMembersMinHP | Returns the lowest expected health ratio (0..1) among living party members; those an area heal cannot help count as full. 0 when there is nobody. | beschrieben |
| PartyTank | The party's living tank: with two of them the one in tank stance, who holds the pack, otherwise the first; null if there is none (concept 02, "Lagen: kein Tank, zwei Tanks, NPC-Tank", A1618). | beschrieben |
| PartyThroughMitigation(uint, IBattleChara?, float) | What of an unmitigated share of actionId reaches the living party member the mitigation standing now protects least, counting only what stands for horizon seconds and a raise of his maximum - on him and on caster, whoever laid it … | beschrieben |
| PlainAreaShape(IBattleChara, Action) | Returns the circle or line an enemy's cast will cover, in yalms and world position; null for a cone or a ring, which cannot be described that way. | beschrieben |
| PlainAreaShape(IBattleChara, Action, IBattleChara?, float, float) | Returns the circle or line of a cast: around its target and moving with it, along the caster's direction, at the chosen place or around the caster. Null for a cone or ring whose shape is known; an unknown one counts as a full circle. | beschrieben |
| PlayerAvailable() | = Player.Available && Player.Object != null | abgeleitet |
| PlayerCurrentLevel | Returns the current job's own level as the game state holds it, 0 when that cannot be read. | beschrieben |
| PlayerFateId | Returns the id of the FATE the player is in, 0 when there is none or his level is above its maximum, so that he would have to sync first. | beschrieben |
| PlayerMaxLevel | = Player.MaxLevel | abgeleitet |
| PlayerRotationType | = RotationType.Reborn | abgeleitet |
| PlayerSyncedLevel() | Returns the level the player's actions are limited to: the synced level under level sync, otherwise his own, capped at the maximum level of his account. | beschrieben |
| PressDeadline(float) | = Math.Max(0f, hitIn - Math.Max(0f, TankbusterForecast.RoundTrip)) | abgeleitet |
| PressReachesBeforeSnapshot(float) | Would a press made now reach the server before a hit BossModReborn predicts hitIn seconds ahead? | beschrieben |
| PullsIfHit(IBattleChara, bool) | "Don't pull new enemies" (concept 03, A826, A832, A833; concept 23, A834): whether hitting enemy with an action - one that also heals with healsToo - would pull it: the enemy is not fighting yet ( NotFightingYet), and the guard is on … | beschrieben |
| PvPAutomationBlocked | = IsPvP && AutoPvpSeriesGrindEnabled | abgeleitet |
| RaidTimeRaw | Gets or sets the seconds since the fight began, 0 when none has. Setting it moves the start back by that much; a negative value clears it. | **verlässlich** |
| RaiseLevel | The level at which a healer or a Summoner has their raise, and the one at which a Red Mage has Verraise. | beschrieben |
| RathalosEX | = IsInTerritory(762) | abgeleitet |
| RathalosNormal | = IsInTerritory(761) | abgeleitet |
| ReadCastsBeside() | Collects once per frame the running casts from the area list with a known damage share above zero, with caster, action, share and seconds until they land. Gazes are left out; interruptible casts count only in their last GCD. | beschrieben |
| ReadKeptChannel() | True while a channel runs that another action would end and that is still of use: the player stands still and, for the cone channels, an enemy stands in the cone. | beschrieben |
| RealmDescribesArena() | The same for MappingTheRealm, which replaces vnavmesh (A1670). | beschrieben |
| RealmFloorAt(Vector3, float) | The square reaches back to the player, who stands on the mesh: an answer without floor below the point then means an abyss or a hole there, no answer that the arena has changed in between. | beschrieben |
| RealmFloorBelow(Vector3, float, float) | Whether floor lies straight below the point, up to reach above or below it. False only where floor was found elsewhere in the square of half the given width: with nothing in it MappingTheRealm cannot say. | beschrieben |
| RecordActions | Returns a copy of the player's recorded actions, newest first. | beschrieben |
| RecordAnnouncedAreaShare(uint, IBattleChara) | Kept separate from the verdict below, and called before it, for two reasons. | beschrieben |
| RecordAreaMeasurementOutcome(uint, string, string) | Records the outcome of one enemy cast for the damage table: reason is the tallied category, detail what the last-outcome line adds to it. | beschrieben |
| RecordHealEffect(uint, IReadOnlyList\<(ulong Id, uint Amount, uint Hp, uint MaxHp)\>) | Holds one cast of an own healing action until its health changes confirm it; see HealLanding. | beschrieben |
| RefinedHP | Returns the expected health ratio (0..1) of each valid party member by object id, with heals on their way added and reported damage taken off. Kept for a few milliseconds; the same dictionary is refilled, so callers must not keep it. | beschrieben |
| ReliedOnBefore(uint) | True when the running last-resort calculation has already counted a hit of this enemy action; the list it reads is emptied at the start of each calculation. | beschrieben |
| RemoveCommandAction(uint) | Drops a command for actionId (its row id or the id it is adjusted to); whether there was one. | beschrieben |
| RemovePlannedActions(IAction?) | Takes the actions BossMod planned out of the queue of commanded actions, or only only; a press of the player's own that the planned one replaced comes back while its time has not run out. | beschrieben |
| ResetAllRecords() | Clears the combat records and the lists of targets, hostiles, party and alliance. The list of enemies whose casts are read (AreaCasters) stays until the next target update. | beschrieben |
| ResetBmrData() | Sets everything read from BossModReborn back to "nothing known": no module, times at float.MaxValue, position and dash safety null. The planned actions of its cooldown planner stay. | beschrieben |
| ResetBmrPlanData() | Clears any cached Cooldown Planner data (called when the feature is disabled or BMR becomes unavailable). | beschrieben |
| ResetCombatRecords() | Clears everything recorded during a fight: last actions, health and damage records, projected heals, markers, tankbuster targets, holds and the caches built on them. | beschrieben |
| ResetHealMeasurements() | Clears the measured heals. | beschrieben |
| ResolvePendingHeal(bool) | Closes the measurement of the own heal waiting for confirmation once every target that could rise has, the effect window is over, or force is set. Keeps the smallest full amount seen per action, in HP, and records how that cast landed. | beschrieben |
| Role | Returns the player's role from the job sheet, for Blue Mage the one its Aetheric Mimicry gives; None for a job without one. Kept until the job changes. | beschrieben |
| SameAttackHits(Action) | A765: the rows that adjoin \<act\> without a gap, carry its name and have no cast time - the hits of a cast that lands as another action, such as Claw and Tail (#43132 cast as a line, #43131 hitting as a cone behind). | beschrieben |
| SceneNamesAnotherTank(IBattleChara) | True when another living tank is in the party and a marker or known tankbuster cast is aimed at another member, or, without such a sign, enemies attack another tank and none the player. | beschrieben |
| ScoreSmallCastHold(Action, float, int) | Every enemy hit of an action: the landing of a held cast confirms its hold, and a hit that would have called for the party mitigation refutes it when it is neither one of the held casts nor a listed action - the cast path sees those itself … | beschrieben |
| SetSpecialTypeWithDuration(SpecialCommandType, double) | Starts a special command for the given number of seconds instead of the standard duration and tells the listeners; EndSpecial ends the current one at once. | **verlässlich** |
| SettleSmallCastHold(DateTime) | Closes a hold whose time is over: its cast landed and nothing larger came with it. | beschrieben |
| ShortCastWindowLeft(IBattleChara) | = Math.Max(0f, Math.Min(DefaultGCDTotal, h.TotalCastTime) - h.CurrentCastTime) | abgeleitet |
| SildihnSubterrane | = IsInTerritory(1069) | abgeleitet |
| SingleDefenseOpenFor | The same for the single-target defence; float.MaxValue also where only a pull or an attack on a player without a living healer opens it, which has no moment it is for. | beschrieben |
| SingleHitReachesPlayer | Whether the single hit that opens the single-target defence reaches the player himself - the question for the actions that protect only him, as AreaHitReachesPlayer is for the area defence (concept 13, A233). | beschrieben |
| SmallCastHeld | Whether a mitigation waits on a small cast, or did within the last GCD. | beschrieben |
| SmallCastHoldOpen(DateTime) | Open while the mitigation waits and one GCD past it: in that time the defence, open again, is sure of a weave slot. | beschrieben |
| SomeoneToRaise | Whether anyone is with the player whom he could raise, dead or alive: another party member, or someone "Who to raise" adds. | beschrieben |
| SpecialTimeElapsed | = \_specialStateStartTimestamp == 0 ? double.MaxValue : System.Diagnostics.Stopwatch.GetElapsedTime(\_specialStateStartTimestamp).TotalSeconds | abgeleitet |
| SpecialTimeLeft | = (SpecialDurationOverride ?? Service.Config.SpecialDuration) - SpecialTimeElapsed | abgeleitet |
| SpecialType | Gets the special command that is active, EndSpecial once its time is over. Setting it starts its time with the standard duration and tells the listeners. | beschrieben |
| StartEffectTime(float) | \_effectEndTick = Environment.TickCount64 + (long)(seconds \* 1000); | abgeleitet |
| StartsWithAny(string, FrozenSet\<string\>) | Whether \`path\` starts with one of the marker paths of \`prefixes\`. Upstream dropped it with its fixed prefixes in IsTrackedVfxPath (5c0ae7580); the marker readers of the fork go on reading the lists. | beschrieben |
| StreamAhead(float) | The share of the player's maximum HP that the enemies now striking him take within the next seconds: each enemy's damage over the last two GCDs as its rate, after the mitigation that stood and with what a barrier took, for as long as it … | beschrieben |
| StreamTaken(float, uint, out bool) | What the enemies took from the player over the last seconds, as a share of his maximum HP, with what barriers took of it. struck: whether the enemy of name row enemy was among them. | beschrieben |
| StrikesFor(ulong, float) | How much of the coming seconds the enemy still strikes: none once it is dead or gone, all of them without an estimate. | beschrieben |
| StrongestEnemyName | The name row of the attackable enemy with the most maximum HP - the boss, where one stands there -, 0 with none. | beschrieben |
| SylphManagementFinished() | True when the unlock or quest with id 66049 is done on this character; false when the game state cannot be read. | beschrieben |
| TakeHostileListAsk() | Whether a service asked since the last call. Main update. | beschrieben |
| TankbusterMarkerKey(string) | The entry of a marker in OtherConfiguration.TankbusterMarkerWithoutHit and OtherConfiguration.TankbusterMarkerHits: the area, the path and the boss of the moment (A1388: in 24 of 64 pairs of area and path, one marker came before different … | beschrieben |
| TankbusterOpensDefence | A tankbuster, or the player, opens the single-target defence this frame: his command, a listed tankbuster cast at him, BossModReborn's imminent one, or for a tank a known tankbuster aimed at either tank. | **verlässlich** |
| TankbusterReserve(IBattleChara) | How often over member has what the tankbuster aimed at him takes: his HP and the barrier that stands at the hit, over the measured hit under his mitigation and the attacker's, as in the tankbuster plan. | beschrieben |
| TargetFreelyEnabled | = ActiveIpcOverrides?.TargetFreely ?? (Service.Config.TargetFreely \|\| TargetFreelyOverride) | abgeleitet |
| TargetingType | Returns how the target is chosen now: a set override first, then lowest HP for a Beastmaster or Blue Mage without a tank or healer, else the chosen entry of the player's list. An empty list is filled with defaults and saved. | beschrieben |
| TerritoryID | = (ushort)Svc.ClientState.TerritoryType | abgeleitet |
| TheMerchantsTale | = IsInTerritory(1315) | abgeleitet |
| TheMerchantsTaleAdvanced | = IsInTerritory(1316) | abgeleitet |
| TimeSinceLastAction | = DateTime.UtcNow - \_timeLastActionUsed | abgeleitet |
| TryGetAimedTankbuster(IBattleChara, out uint, out IBattleChara?, out float) | The one tankbuster aimed at this member, cast at him or by his marker, or the hit learned after the marker; false without one and where several are. | beschrieben |
| TryGetCastAction(IBattleChara, out Action) | Gets the sheet row of the action the character is casting; false, with an empty row, when there is none. | beschrieben |
| TryGetMarkerHit(string, out TankbusterMarkerHit?) | What followed the marker of key: the boss's own entry, else one without a boss from a file older than A1388, which holds for every boss of the area until he has his own. | beschrieben |
| UnnamedTankbusterIsForAnotherTank | Whether BossModReborn's imminent tankbuster, whose mask still belongs to an earlier event, is taken to be another living tank's: a marker or known tankbuster cast is aimed at another member and none at the player or in reach of him, or … | beschrieben |
| UpdateTankbusterTargets() | Rebuilds TankbusterTargetIds: every living party member a tankbuster marker stands on that is not on the learned list of markers without a hit. | beschrieben |
| VerraiseLevel | = \_verraiseLevel ??= LevelOf(ActionID.VerraisePvE) | abgeleitet |
| WasActionRejectedRecently(uint, long) | = \_actionRejectedTicks.TryGetValue(actionId, out var tick) && Environment.TickCount64 - tick \< withinMs | abgeleitet |
| XbmPetByDataId | Returns the Beastmaster pets of the game sheet by the data id of the summoned creature; read once and kept. | beschrieben |

## DataCenter.AreaShape

A920 (concept 13, "Flächenanzeige: eine richtige Anzeige je Wirken"): a circle or a line as the game lays it for an enemy cast - a line from the caster in the direction the game keeps (A766), a circle on the place the game keeps, on the target it names (moving with it) or around the caster. The reach is measured without the struck member's hitbox. Null for a cone by its omen and a ring with its inner circle, which only the hit test knows. (beschrieben)

[DataCenter.Universal.cs](../../RotationSolver/Engine/State/DataCenter.Universal.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Reaches(IBattleChara) | True when the member's hitbox touches the circle or line. A circle that follows a target is measured from where that target stands now. | beschrieben |

## DataCenter.BmrRaidwideCast

One enemy cast a BossModReborn raidwide prediction came with (A301). (beschrieben)

[DataCenter.Universal.cs](../../RotationSolver/Engine/State/DataCenter.Universal.cs)

## DataCenter.DefenseHoldDecision

One decision of a defense hold. (beschrieben)

[DataCenter.AreaDamage.cs](../../RotationSolver/Engine/State/DataCenter.AreaDamage.cs)

## DataCenter.HealLanding

How the last measured cast of a healing action landed: the share of what it restored that met missing health, whether any target was reported a larger amount than it was missing (the packet reports the gross heal), how many targets were confirmed and how many were not. (beschrieben)

[DataCenter.AreaDamage.cs](../../RotationSolver/Engine/State/DataCenter.AreaDamage.cs)

## DataCenter.MoveSafetyRefusal

One refusal of the movement safety check. (beschrieben)

[DataCenter.AreaDamage.cs](../../RotationSolver/Engine/State/DataCenter.AreaDamage.cs)

## DataCenter.PendingHealTarget

One cast waiting for its confirmation. The effect packet arrives with the amounts; whether the health seen at that moment was still the health from before the heal is not known then - the server's health update can come before or after the effect, and the heal-hp projection below (GetPartyMemberHPRatio) is built for both orders. So the cast is held, and each target is confirmed only when its health actually rises by what the heal can have added after the effect was seen. A target whose health had already risen, or that took damage in between, is never confirmed and never measured - the safe direction. (beschrieben)

[DataCenter.AreaDamage.cs](../../RotationSolver/Engine/State/DataCenter.AreaDamage.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Expected | = Math.Min(Amount, MissingBefore) | abgeleitet |
| MissingBefore | = MaxHp \> HpAtEffect ? MaxHp - HpAtEffect : 0 | abgeleitet |

## DataCenter.SelfCentredHealWeighing

One weighing of an area heal centred on the caster. (beschrieben)

[DataCenter.AreaDamage.cs](../../RotationSolver/Engine/State/DataCenter.AreaDamage.cs)
