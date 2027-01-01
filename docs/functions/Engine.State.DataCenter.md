# Engine.State.DataCenter

<!-- Written by function_docs.py; changes here are overwritten. -->

Ein Typ aus Engine.State.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

## DataCenter

Holds the plugin's shared combat state, read and written everywhere: party, alliance and enemy lists, interrupt, provoke, raise and dispel targets, command queue and special commands, on/off and manual state, combat times, combo, average time to kill, and in its other files the predictions and defence signs. (beschrieben)

[DataCenter.AreaDamage.cs](../../RotationSolver/Engine/State/DataCenter.AreaDamage.cs) · [DataCenter.BMR.cs](../../RotationSolver/Engine/State/DataCenter.BMR.cs) · [DataCenter.BlackestNight.cs](../../RotationSolver/Engine/State/DataCenter.BlackestNight.cs) · [DataCenter.BmrHits.cs](../../RotationSolver/Engine/State/DataCenter.BmrHits.cs) · [DataCenter.Channels.cs](../../RotationSolver/Engine/State/DataCenter.Channels.cs) · [DataCenter.Combat.cs](../../RotationSolver/Engine/State/DataCenter.Combat.cs) · [DataCenter.HardFight.cs](../../RotationSolver/Engine/State/DataCenter.HardFight.cs) · [DataCenter.HealTarget.cs](../../RotationSolver/Engine/State/DataCenter.HealTarget.cs) · [DataCenter.HitResponse.cs](../../RotationSolver/Engine/State/DataCenter.HitResponse.cs) · [DataCenter.JobAndGcd.cs](../../RotationSolver/Engine/State/DataCenter.JobAndGcd.cs) · [DataCenter.Knockback.cs](../../RotationSolver/Engine/State/DataCenter.Knockback.cs) · [DataCenter.MechanicSigns.cs](../../RotationSolver/Engine/State/DataCenter.MechanicSigns.cs) · [DataCenter.Navmesh.cs](../../RotationSolver/Engine/State/DataCenter.Navmesh.cs) · [DataCenter.PackSize.cs](../../RotationSolver/Engine/State/DataCenter.PackSize.cs) · [DataCenter.Pets.cs](../../RotationSolver/Engine/State/DataCenter.Pets.cs) · [DataCenter.PvP.cs](../../RotationSolver/Engine/State/DataCenter.PvP.cs) · [DataCenter.SmallCastHold.cs](../../RotationSolver/Engine/State/DataCenter.SmallCastHold.cs) · [DataCenter.TankProtection.cs](../../RotationSolver/Engine/State/DataCenter.TankProtection.cs) · [DataCenter.Territory.cs](../../RotationSolver/Engine/State/DataCenter.Territory.cs) · [DataCenter.Universal.cs](../../RotationSolver/Engine/State/DataCenter.Universal.cs) · [DataCenter.cs](../../RotationSolver/Engine/State/DataCenter.cs)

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
| AimedHitLeaves(IBattleChara, out uint, out float, out float, out IBattleChara?) | Whether an enemy casts a measured hit at member, a member who is no tank, within the answer window of a known cast ( IsCastInAnswerWindow), and what it takes and leaves him: the share of his maximum HP the table of aimed hits forecasts … | beschrieben |
| AimedTankbusterLeaves(IBattleChara, out uint, out float, out float) | Says what the one tankbuster aimed at the member takes and leaves him, as shares of his maximum HP, under what stands until its last hit; no coming heal counted. | beschrieben |
| AimedTankbustersLandWithin(IBattleChara) | Seconds until every tankbuster aimed at member has landed, its series included; zero when none is aimed at him, and float.MaxValue when a marker on him states no time. | beschrieben |
| AloaloIsland | = IsInTerritory(1176) | abgeleitet |
| AnimationLock | Returns the current animation lock remaining time (seconds). | 1× bestätigt |
| AnnounceAreaShare(uint, float) | Stores the share and action of an announced area cast with the current time. Of several casts read in one frame the largest figure stays: they reach different members, and the readers ask who falls. | beschrieben |
| AnnouncedAreaAction | The action id the currently recorded area share belongs to, or 0 when none is recorded. | 1× bestätigt |
| AnnouncedAreaShare | Returns the share of maximum health the announced area cast takes from the member the standing mitigation protects least, with what lands beside it; of several casts the largest. | beschrieben |
| AnnouncedAreaShareLifetime | One GCD's worth - the player's, as the game reports it (A340). The figure describes the cast that is landing now, so it must not outlive it and steer the next decision; long enough for the defensive branch of the same window to read it. | 1× bestätigt |
| AnnouncedHitCallsForHealFirst(out string) | Whether to heal before the announced area hit lands: it would leave an unprotected member in the critical class ( AnnouncedHitDropsUnprotectedBelow at HealthForDyingTanks), and full health would keep him out of it, or alive where the hit … | 1× bestätigt |
| AnnouncedHitDropsBelow(float, bool, bool, out string) | = HitDropsBelow(AnnouncedAreaShare, threshold, unprotectedOnly, healHelps, out who) | abgeleitet |
| AnnouncedHitDropsUnprotectedBelow(float, out string) | Whether the announced area cast would put a living party member below the given share of maximum health, his barrier counted, among the members the hit can actually take down: an invulnerable tank sits low on purpose and is not in danger … | 1× bestätigt |
| AnnouncedHitIsLarge | Whether the announced area hit takes at least what a large shield absorbs, under the mitigation that stands when it lands. False for a hit never measured (concept 08, "Gestreckt wird vor kleinen Treffern, gestapelt vor großen"). | 1× bestätigt |
| AnnouncedHitKills(out bool) | How many party members the measured announced area hit takes to zero by the figures - the forecast effective health against its share, the invulnerable left out (the critical class's footing) - and whether a healer is among them. | 1× bestätigt |
| AnnouncedShareOf(uint, IBattleChara, out float) | What a listed area cast announces: its own share ( AreaShareNow) and, on the living member it reaches who loses most, that of every other listed action landing on him within a GCD of it - no heal GCD fits between the two (concept 13 … | 1× bestätigt |
| AnswerWindowLeft(IBattleChara, bool) | As above, with the window a known cast under two GCDs has of its own (IsCastInAnswerWindow). | beschrieben |
| AnyCasting(Func\<IBattleChara, bool\>) | Whether any enemy casting now, an untargetable helper included, meets the condition: a boss often only shows the cast while a helper's, up to a second longer, brings the gaze or the hit (concept 13, the stop list, A1833). | beschrieben |
| AnyEnemyAttacks(ulong) | Whether a living enemy has the object id for its target, one RSR may not attack included. | beschrieben |
| AnyEnemyFightsParty() | Whether a living enemy fights the party, read from the game's own objects and enemy list. | 1× bestätigt |
| AnyHostile(Func\<IBattleChara, bool\>) | Over the living enemies, one no attack may hit for a phase included (A1846); a reader that must see the untargetable helpers too walks AreaCasters (A277, A303). | beschrieben |
| AnyHostileCasting(Func\<Action, bool\>) | = AnyCasting(h =\> h.CastActionId != 0 && TryGetCastAction(h, out var action) && check(action)) | abgeleitet |
| AnyLiving(JobRole, bool) | True while a living party member has the role, the player left out when asked. With healing and raising of party NPCs turned off, living NPC companions of that role count too. A blue mage counts in the role of his Aetheric Mimicry. | beschrieben |
| AnyLivingHealer(bool) | Whether a healer in the party is alive, the player counted unless excludeSelf. | **verlässlich** |
| AnyLivingRaiser(bool) | Is someone alive who could raise, in the set the current raise settings draw targets from? | 1× bestätigt |
| AnyLivingRaiser(bool, bool) | True when someone alive in the party could raise; with a raise setting that includes the alliance, also someone there. | beschrieben |
| AnyMarkerPending | Whether a marker on any member still waits for its hit. | beschrieben |
| AnyMemberAttacked(float) | Whether an enemy has the player or a living party member as his target, within yalms of the player: the sign of a hit in PvP, where nothing announces one (concept 25, "PvP: Wechselwirkungen und Synergien", A1498). | 1× bestätigt |
| AnyMemberCritical() | Whether a living party member is in the critical class ( ObjectHelper.IsInCriticalClass(IBattleChara)): what may otherwise wait does not. | 1× bestätigt |
| AnyMemberToHeal() | Whether a member who takes healing lacks HP. | **verlässlich** |
| AnyRecordedActionSince(DateTime, ReadOnlySpan\<ActionID\>) | True when one of the given actions was used by the player at or after the given time, as far as the limited record reaches. | beschrieben |
| AnyRecordedActionWithin(double, ReadOnlySpan\<ActionID\>) | = AnyRecordedActionSince(DateTime.UtcNow - TimeSpan.FromSeconds(seconds), ids) | abgeleitet |
| AreaCastCanReachPlayer(IBattleChara, Action) | Whether a listed area cast can reach the player (concept 13, A218). | 1× bestätigt |
| AreaCastIsWorthMitigating(uint, IBattleChara) | True when the area cast is worth the party mitigation: a large hit, or one that would call for healing; also when unmeasured, not confirmed in this game version, or with the small-cast rule off. | beschrieben |
| AreaCastReaches(IBattleChara, Action, IBattleChara) | True when the area cast reaches the member by the shape the game data gives it, his hitbox counted, or when another hit of the same attack does: adjacent rows of the same name without a cast time. | beschrieben |
| AreaCastReaches(IBattleChara, Action, in Spot) | The same question for a place instead of a member where he stands. | beschrieben |
| AreaCastReachesParty(IBattleChara, Action) | Whether a listed area cast reaches the party in the sense the area-defence flag needs: the player, or at least two living party members - more than a single target (concept 13, A218). | 1× bestätigt |
| AreaDefenseOpenFor | Seconds the area defence still stays open for the earliest announced hit (concept 08, "Rückhaltung für Schaden: der letzte Einschub gehört der Abwehr"): zero where the time of the hit is unknown or the player asked for the defence himself … | 1× bestätigt |
| AreaHitAnnounced | Whether area damage on the party is announced, from any source, without asking how hard it lands: an area marker on the party, a listed area cast reaching the party, a large measured one even when interruptible, or a BossMod raidwide … | **verlässlich** |
| AreaHitHorizon(uint, IBattleChara?) | Seconds until the last hit of the cast: a series hits for its learned span after the cast lands, and only what stands until then counts (A460). | **verlässlich** |
| AreaHitPending | An announced area hit that has not landed yet: the area-defense signal, or a BossMod raidwide still ahead inside the mitigation window - including the last moment before it, where the signal already lets go. | 1× bestätigt |
| AreaHitReachesPlayer | True when an announced area hit reaches the player: a stack marker, a spread marker on him, a listed area cast in its window that reaches him and is worth mitigating or, by setting, large though interruptible, or a due BossModReborn … | beschrieben |
| AreaHitReachesPlayerForDefense | The same for what the area defence spends on the player himself: under "Skip area defence for casts that missed you" a cast that missed him last time does not count, also where the flag stands for the others it hits (concept 13, A1312). | 1× bestätigt |
| AreaMaySparePull(bool) | Whether any area may have to spare an enemy: the guard is on, or the engage setting attacks only some enemies not fighting yet (concept 03, "Flächen, die Gegner treffen, und Gegner, die noch nicht kämpfen", A884). | 1× bestätigt |
| AreaMeasurementTally | Counts how often each reason decided whether an enemy cast was measured for the area table, since the plugin was loaded: casts that hurt the player and landings of listed area casts on the party. | beschrieben |
| AreaMeasurementTallyText | The tally as one line for the windows. | 1× bestätigt |
| AreaShapeReaches(IBattleChara, Action, in Spot) | True when the area of an enemy's cast covers this member, by the shape, size and direction of the game's data and both hitboxes. | beschrieben |
| AreaShareCallsForMitigation(float, float) | The size rule of Skip mitigation for small area casts, for a measured share: whether a hit of this size calls for the party mitigation. | 1× bestätigt |
| AreaShareNow(uint, IBattleChara?, out float) | The share of maximum HP a listed area action of caster is expected to take when it lands: its stored unmitigated figure times what gets through the mitigation that still stands then - on the caster, and on the living party member it … | 1× bestätigt |
| AreHostilesCastingKnockback | = \_areHostilesCastingKnockback.Value | abgeleitet |
| ArkveldEX | = IsInTerritory(1306) | abgeleitet |
| ArkveldNormal | = IsInTerritory(1300) | abgeleitet |
| AskForHostileList() | A rotation service has something to do that reads the hostile lists: with RSR and its automatic start off they are built for it too, from the next frame on, as often as with the automatic start alone. | 1× bestätigt |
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
| BMRNextAreaHit | The soonest predicted hit on the player's party as a whole; null without one. | beschrieben |
| BMRNextListedTankbuster | The soonest predicted tankbuster of the list, whomever it hits; null without one. | beschrieben |
| BMRRaidwideCasts | The enemy casts the current BossModReborn raidwide prediction came with: those that began in the update in which its landing time first appeared. | 1× bestätigt |
| BmrRaidwideIsSmallListedCast(out float, out uint) | Whether the current BossModReborn raidwide is the landing of listed area casts that are still being cast and that the size rule of Skip mitigation for small area casts leaves unmitigated, each with what lands beside it ( AnnouncedShareOf … | 1× bestätigt |
| BMRTankbusterExpectedOnIn(IBattleChara) | Seconds until the first predicted tankbuster to expect on this member; float.MaxValue without one. | beschrieben |
| BMRTankbusterHitsPlayer | Whether BossModReborn's imminent tankbuster hits the player, as its list of hits names him inside the mitigation window; null when the next tankbuster names nobody - only the timeline announces it, or an earlier hit hides its names in a … | beschrieben |
| BMRTankbusterImminent | BMR predicts a tankbuster inside the user's single-target mitigation window, early enough for a press made now to count ( PressReachesBeforeSnapshot). | 1× bestätigt |
| BMRTankbusterLeavesTargetOpen | Whether BossModReborn announces a tankbuster inside the mitigation window without saying whom of the party it hits: only its timeline names it, a BossModReborn before 7.5.8.40 names the player alone, or one it names is outside the party. | beschrieben |
| BMRTankbusterNames(IBattleChara) | Whether BossModReborn's tankbuster inside the mitigation window names member (concept 09, "Wen eine Vorhersage außer dir nennt", A1357). Of another member an older BossModReborn says nothing: false. | beschrieben |
| BMRTankbusterNamesOthers() | For the trace: whom of the party beside the player the next tankbuster names - "names every other tank" where each other living tank is among them, otherwise their number; empty when it names no other. | beschrieben |
| BMRTankbusterOnIn(IBattleChara) | Seconds until the first predicted tankbuster that names this member; float.MaxValue when none does, also where BossModReborn names nobody. | beschrieben |
| BMRTankbusterOnPlayerIn | Seconds until the first predicted tankbuster that hits the player, or that names nobody; float.MaxValue when every one is somebody else's. | beschrieben |
| BMRTankbusterReachesPlayer | Whether BossModReborn's imminent tankbuster reaches the player ( BMRTankbusterTakenOnPlayerIn). | beschrieben |
| BMRTankbusterTakenOnPlayerIn | Seconds until the next predicted tankbuster to take as one on the player; float.MaxValue without one. | beschrieben |
| BMRTankbusterTargetsKnown | Whether BossModReborn says whom its next tankbuster hits. Not where its timeline, which names nobody, announces one more than a GCD ahead of the first in the list: that is another hit. Within a GCD one defence answers both. | beschrieben |
| BossInCombat | Whether an enemy with a boss icon ( ObjectHelper.IsBossFromIcon) is alive and fighting. One reading for the Crucible's items and the deep dungeon's pomanders (A625). | 1× bestätigt |
| BossInFight | Whether an enemy of boss rank is in the fight. | beschrieben |
| CalculatedActionAhead | Calculates the action ahead time based on the default GCD total and configured multiplier. Result is clamped to non-negative. | 1× bestätigt |
| CanCleanse | Whether anything the player has can cleanse: his job, or Recuperation as Phantom Oracle. Only then does RSR look for a member to cleanse (concept 07, "Wer reinigt", A1694). | beschrieben |
| CanRaise() | True when the player has any means to raise: a Phoenix Down allowed by its setting, a healer, Summoner, Arcanist or Red Mage at the raise level, or a raise from a phantom job or a Variant or Criterion dungeon. | beschrieben |
| CanStrike(IBattleChara, IBattleChara) | Whether the enemy can strike this member from where both stand: hitbox to hitbox within the reach of its auto-attack, as seen this fight or the plain one of the action sheet, or while it casts at him. | beschrieben |
| CastAimedAt(IBattleChara) | The target a cast names, while it is another valid character than the caster. | 1× bestätigt |
| CastCannotBeLeft(IBattleChara, float) | Whether the player cannot walk out of the area of this cast in the seconds left: a circle whose edge is farther than he runs in that time, or a cast without an effect range, which reaches everyone - a charge with a width excepted, whose … | beschrieben |
| CastCertainlyDodgeable(IBattleChara) | Whether an enemy cast certainly reaches the player and a step avoids it: not aimed at him, of a shape measured exactly here (a circle, a line, a cross or a charge with a width, and a cone or a ring whose omen names its angle or inner … | beschrieben |
| CastCoversOnly(Vector3, IBattleChara?) | The name of an enemy cast running now whose area covers landing and not the place the player stands on; null without one. | beschrieben |
| CastDirection(IBattleChara) | A766 (concept 13, "Wirkrichtung und Ort aus dem Spiel"): the direction the game keeps for the cast, as BossMod reads it (Character.CastRotation); the omen and the hit keep it while the target moves. The caster's facing without one. | 1× bestätigt |
| CasterRadius(IBattleChara, Action) | A731: types 3, 4 and 5 reach past the caster's hitbox, 2, 12 and 13 do not (BossModReborn's analysis, "range X+R"). | 1× bestätigt |
| CastLeavesMemberNearDeath(IBattleChara) | Whether the cast of enemy is measured and would leave a living member it reaches at or below the line of the critical class: his forecast effective health less what the area table or the table of aimed hits gives for it under the … | beschrieben |
| CastLocation(IBattleChara) | A766: the place of a ground-targeted cast as the game keeps it (CastInfo.TargetLocation); null while it gives none. | 1× bestätigt |
| CastReachesPlayer(IBattleChara) | Whether the enemy cast h is casting reaches the player, from the shape the game data gives it - listed or not. Read by HitSeries for the first hit of a series that is announced by a cast. | 1× bestätigt |
| CastsBegunBetween(DateTime, DateTime) | Lists the enemy casts, untargetable helpers included, that began after the first time and up to the second, judged by how long each has been running. Each caster appears once. | beschrieben |
| CastWindowLeft(IBattleChara, bool) | The cast recognition lets go one GCD before the cast ends (IsHostileCastingBase). Beside a prediction, or for a large interruptible cast, the defence stays open until a press no longer arrives in time. | 1× bestätigt |
| ChargeEnd(IBattleChara, IBattleChara?) | Where a charge ends: the place the game keeps for the cast, else the target it names; null without either. | beschrieben |
| CheckUnnamedTankbuster(string) | A tankbuster hit the player: one the rule had given to the other tank ends that reading for the territory. Not when the mask named him in the meantime, which his defence then followed. | **verlässlich** |
| ClearMarkers() | The fight is over, and every marker with it. | beschrieben |
| ClosingSpeed(IBattleChara) | Yalms per second by which the distance between the player and target shrinks, from this read and the last one; 0 on a new target or after more than a GCD without a read, negative while it grows (concept 03, "C4", A605). | 1× bestätigt |
| CollectMeasuredHitsOn(IBattleChara, float, List\<(float LandsIn, float Share)\>) | Fills the list with the measured hits that reach the member within the given seconds, in landing order: casts at him, and listed area casts that reach him and cannot be left. | beschrieben |
| CombatFrame(bool, bool, long, long) | Tracks how the fight began, once per frame after the combat state is read, and returns the tick its time counts from. | beschrieben |
| ComboTime | Returns the seconds left to continue the current combo; 0 when none runs. | beschrieben |
| CommandNextAction | Returns the next action asked for by command or another plugin, or null. Entries that have expired or were just carried out are removed on the way. | beschrieben |
| ComputeForecastAreaStats(bool, out float, out float, out float, out float) | The area-heal statistics on forecast health: each member's health carried forward to the moment a heal begun now would land ( ObjectHelper.GetForecastSurvivingShare(IBattleChara, bool)). | 1× bestätigt |
| ComputePartyHpStats(out float, out float, out float, out float, out float) | Computes lowest, average and standard deviation of the party's health ratios, and average and deviation of the four lowest. | beschrieben |
| ConfirmPendingHeal(IBattleChara) | Called for every party member whenever the refined health is read, and before any reader of the measurement. | 1× bestätigt |
| CopyBlacklistedNameIds(HashSet\<uint\>) | Adds the name ids of all blacklisted enemies to the given set, which is not cleared first. Safe to call from another thread. | beschrieben |
| CopyTankbusterTargetIds(List\<ulong\>) | Replaces the content of the list with the ids of everyone a tankbuster marker sits on. Safe to call from another thread. | beschrieben |
| CountedBefore(int, uint, float, IBattleChara) | Whether an earlier caster of the same action already counted for the member. | 1× bestätigt |
| CountsBeside((IBattleChara Caster, Action Action, float Share, float LandsIn), uint, float) | True when the other cast is a different action and lands within one GCD of the given time, so both hits add up. | beschrieben |
| CurrentMp | Returns the player's MP plus what the last own action restores while its effect is still on the way, at most 10000. Without a player only that gain. | beschrieben |
| CurrentTargetToHostileType | = ActiveIpcOverrides?.HostileType ?? Service.Config.HostileType | abgeleitet |
| CurrentTinctureUseType | = Service.Config.TinctureType | abgeleitet |
| DangerFirstAlone | Concept 03, "Zielart ohne Tank und Heiler" (A525, A526, A541): the job the precept names and none beside him who holds or heals. | 1× bestätigt |
| DefaultGCDElapsed | Returns the elapsed time since the start of the default GCD. Clamped to non-negative. | 1× bestätigt |
| DefaultGCDRemain | Returns the remaining time for the default GCD by subtracting the elapsed time from the total recast time. Clamped to non-negative; 0 while no GCD is running. | 1× bestätigt |
| DefaultGCDTotal | Returns the total duration of the default GCD (seconds): the length of one GCD, also while none is running. | 1× bestätigt |
| DescribeDefenseSources() | Every source that can open the player's defence, as it stands now, for the defence trace. Reads the same predicates the flags are built from; decides nothing. | beschrieben |
| DigitsAfter(string, string, out int) | The number that follows \<key\> in \<path\>, digits only. | 1× bestätigt |
| DPSTaken | Returns the damage the player took from enemies per second, as a share of maximum HP, over the hits of the last five seconds; 2.5 seconds are added to their span, so one hit does not count as endless. 0 without hits. | beschrieben |
| Emanation | = IsInTerritory(719) | abgeleitet |
| EmanationEX | = IsInTerritory(720) | abgeleitet |
| EnemiesAttackAnotherTankOnly(ulong) | True when an enemy attacks another living tank of the party and none attacks the player. Enemies on other members do not matter. | beschrieben |
| EngageSparesUnengaged | Outside deep dungeons (their options decide there) and PvP, an engage setting other than "All targets" leaves some enemies not fighting yet unattacked; an area must not attack them either (A884). | 1× bestätigt |
| FanAngle(string) | The angle a cone's omen names after "fan". | 1× bestätigt |
| FindAreaDefenseOpenFor() | Returns the seconds until the open area defence closes for the earliest announced hit, or until a forced march holds back what protects by turning the player, whichever is sooner; 0 when that time is unknown, for a marker or a command, and … | beschrieben |
| FindAreaHitOnPlayer(bool) | True when an area hit is about to reach the player: a marker, a predicted raidwide in the mitigation window unless it leaves him out, or a listed area cast that reaches him, large interruptible ones included by setting. | beschrieben |
| FindHardForkedTower() | True in the Forked Tower: Blood or Magic (Extreme) once the player has left its first room: the raid encounter runs and he may no longer change his job. | beschrieben |
| FindListedKnockback() | The listed, uninterruptible knockback cast of an enemy or helper that reaches the player and lands first, with the seconds left to it; null for none. Without a window: its readers set theirs. | beschrieben |
| FindMarkerBoss() | Returns the name id of the living enemy with the most maximum HP, 0 without one. Used to tell markers of different bosses apart; a boss no attack may hit for a phase still gives the marker (A1846). | beschrieben |
| FindPackForAreaAttacks() | True when, for one of the player's enabled and learned area GCDs, enough fighting enemies stand within its radius around one of them that is in job range. False unless area actions are set to Full. | beschrieben |
| FindSingleDefenseOpenFor() | Returns the seconds until the open single-target defence closes for the earliest announced tankbuster; 0 for a marker, a command or an unknown reason. | beschrieben |
| FindUnnamedTankbusterForAnotherTank() | True when BossModReborn predicts a tankbuster without a usable target and the scene points to another tank. Remembers when it lands, so a hit on the player after all is noticed, and stays false in an area where that has happened. | beschrieben |
| FloorAt(Vector3, float) | Concept 03, "Arenagrenzen ohne BossMod-Modul" (A934, A1408, A1670): whether floor lies under point, not an abyss or a hole in the arena. | 1× bestätigt |
| ForecastMinHp(bool) | The lowest forecast health in the party, from the same members and the same moment as ComputeForecastAreaStats: what the downtime heal's threshold reads (A358). | 1× bestätigt |
| ForgetSmallCastHold() | Forgets the current hold for a small cast: its casts, its time and the damage it landed with. | beschrieben |
| FriendlyPartyNpcHealRaiseEnabled | = ActiveIpcOverrides?.FriendlyPartyNpcHealRaise ?? Service.Config.FriendlyPartyNpcHealRaise3 | abgeleitet |
| GCDTime(uint, float) | Calculates the total GCD time for a given number of GCDs and an optional offset. | 1× bestätigt |
| GetActivePlannedAction(uint) | Returns the first planned game action (ActionType 1) with the given adjusted action id whose window is open by the times of the last poll: activation at or below 0, window end above 0; null when none. | beschrieben |
| GetCommandTarget(IAction) | Returns the target given with a commanded action, compared by action id; null when the command has none, has expired or does not exist. | beschrieben |
| GetCompanion() | Returns the game object of the player's companion chocobo, or null without one or without a player. | beschrieben |
| GetLastHealLanding(uint) | How the last cast of this action landed, or null when none has been seen. | 1× bestätigt |
| GetObservedHealPerCast(uint) | What one cast of this action restores to one target, in health points, or 0 when it has not been observed since the last territory change. | 1× bestätigt |
| GetPartyMemberHPRatio(IBattleChara) | Returns a member's health ratio (0..1) with an own heal on its way added and reported damage taken off; 0 without maximum HP. Also confirms the pending heal, follows others' heals and drops the projected heal once it has landed. | beschrieben |
| GetPet() | Gets the players pet IBattleChara? pet | 1× bestätigt |
| GuardsAgainstPull(bool) | Whether an action may not reach an enemy that is not fighting yet: in a deep dungeon its own options decide - the one for heals that also deal damage ( healsToo), which lets a heal go while a party member is in the critical class (a death … | 1× bestätigt |
| HasAttackedTargets | True when the list of enemies the player has damaged since the last reset is not empty. | beschrieben |
| HasCompanion | True while the player's companion chocobo is out. | beschrieben |
| HasHostilesInMaxRange | = NumberOfHostilesInMaxRange \> 0 | abgeleitet |
| HasHostilesInRange | = NumberOfHostilesInRange \> 0 | abgeleitet |
| HasLivingRaiser(IEnumerable\<IBattleChara\>?, bool, bool) | True when the list holds a living healer, or without healersOnly a Summoner, Arcanist or Red Mage, whose level has the raise. excludeSelf leaves out the player. False for a missing list. | beschrieben |
| HasPet() | = Svc.Buddies.PetBuddy != null | abgeleitet |
| HasSecondLimitBreakBar | = FFXIVClientStructs.FFXIV.Client.Game.UI.UIState.Instance()-\>LimitBreakController.BarCount \> 1 | abgeleitet |
| HitComesBeforeALaterHeal(IBattleChara) | Whether announced damage would leave member in the critical class unless a heal that could go now goes now: the question of the last resort ( LastResortDeficit), two GCDs ahead, as the heal before a smaller area hit closes a GCD before it … | beschrieben |
| HitDropsBelow(float, float, bool, bool, out string) | Whether a hit of that share would put a living party member below the threshold. | 1× bestätigt |
| HitDueWithin(IBattleChara, float) | Whether a hit on member is due within seconds: an enemy targets him, whose next attack has no announced time, or a cast on screen that is aimed at him or whose area reaches him ends by then (concept 07, "Ein Angriffszauber weicht der … | 1× bestätigt |
| HorizontalDistance(Vector3, Vector3) | Returns the distance between two points in yalms, ignoring height. | beschrieben |
| HostileTarget | Gets or sets the enemy RSR attacks. Only its id is kept and looked up again at each read, first at its last place in the object table; null when none is set or it is gone. | beschrieben |
| HPNotFull | = PartyMembersMinHP \< 1 \|\| AnyMemberToHeal() | abgeleitet |
| ImperviousPastAimedTankbuster(IBattleChara) | Whether every tankbuster aimed at member lands while he stands under Hallowed Ground or Superbolide: each has a hit that is timed, a cast or a BossModReborn prediction, and the invulnerability lasts past it. | beschrieben |
| InCone(Vector3, Vector3, float, float, in Spot) | A731: whether \<member\> stands in a cone from \<origin\> towards \<direction\> - within its reach and its angle, its hitbox in favour of the hit. | beschrieben |
| InEffectTime | = Environment.TickCount64 \<= \_effectEndTick | abgeleitet |
| InThisFight(DateTime) | = (DateTime.UtcNow - at).TotalSeconds \<= CombatTimeRaw | abgeleitet |
| InUnrestrictedParty | Whether the running content was entered as an unrestricted party: the duty finder's last popped entry is this content and was popped so. | 1× bestätigt |
| InVariantDungeon | = TheMerchantsTaleAdvanced \|\| TheMerchantsTale \|\| AloaloIsland \|\| MountRokkon \|\| SildihnSubterrane | abgeleitet |
| IsActivated() | = Player.Available && (State \|\| IsManual \|\| Service.Config.TeachingMode) && !PvPAutomationBlocked | abgeleitet |
| IsActivatedIPC() | = Player.Available && (State \|\| IsManual) && !PvPAutomationBlocked | abgeleitet |
| IsAgriasCastingSpecialIndicator() | True while Agrias's Judgment Blade (14423) in Orbonne resolves within 2.5 seconds. | 1× bestätigt |
| IsAnyHostileCastingArea() | True while any enemy, untargetable helpers included, casts a listed area hit in its window that reaches the party and is worth mitigating. | beschrieben |
| IsAnyHostileCastingAreaForMyDefense() | True while an enemy casts an area hit worth mitigating, leaving out casts that missed the player last time without hitting two others. Used in place of the plain check when casts that missed him are skipped. | beschrieben |
| IsAnyHostileCastingAtPlayer(ulong) | The tank's reading of an unlisted cast - an enemy casting at the one it is attacking - narrowed to casts whose target is the player. | beschrieben |
| IsAnyHostileCastingKnockback() | True while a listed knockback is to be answered now: from two GCDs before it lands, or earlier when the next spell would end too late, until a press no longer arrives before it. | beschrieben |
| IsAnyHostileCastingListedTankBusterAtMe() | True while an enemy, helpers included, casts an action from the tankbuster list at the player in its window. False without a player. | beschrieben |
| IsAnyHostileCastingTank() | True while any enemy casts a tankbuster in its window: a known one, or for a targetable enemy also any cast at its own target. Untargetable helpers count only with a known one. | beschrieben |
| IsAreaCastEnemy(IBattleChara) | Whether h counts as an enemy for the cast recognition: targetable and hostile, or an untargetable enemy casting a listed action ( IsListedHostileCast; the area list since A277, the tankbuster and knockback lists and the measured … | 1× bestätigt |
| IsAreaCastInWindow(IBattleChara, Func\<Action, bool\>) | The answer window of an area cast: IsCastInAnswerWindow, and earlier where a forced march would keep the protection on the enemy back in it ( FacingHold.ShieldBefore). | beschrieben |
| IsAreaVfxReachingPlayer() | True while a marker announces an area hit on the player: a stack or shared marker on him or his party, or a spread marker on himself. A spread on another member does not count. | beschrieben |
| IsAverageTTKKnown | False while no hostile has a time to kill yet, e.g. early in a pull or during downtime. AverageTTK is PositiveInfinity then, so a consumer comparing it with \> or \>= lets the action through. | 1× bestätigt |
| IsBlissfulSpearUnderChanchala() | True while Lakshmi has Chanchala and one of the two large areas of Blissful Spear (8532, 8534) that reaches the player resolves within 3 seconds. | beschrieben |
| IsBmrRaidwide(float) | Whether one of the BMR\*In values is the raidwide BMRRaidwideCasts describes. A tankbuster at the same moment takes precedence: its prediction says itself that the heavy hit is now. | 1× bestätigt |
| IsCastInAnswerWindow(IBattleChara?, Func\<Action, bool\>) | The window in which a known cast, a listed area action or a tankbuster, is answered (concept 13, "Ein kurzer Cast bekommt ein Fenster von einem GCD"): the one of IsHostileCastingBase, and for a cast under two GCDs, whose window there is … | beschrieben |
| IsCastingAreaVfx() | True while a queued stack, shared or spread marker sits on the player or a member of the own party, NPC members included. Markers on other groups do not count. | beschrieben |
| IsCastingMultiHit() | True while a stack marker for several hits in a row is queued, on anyone, the player's own party or not. False without a player. | beschrieben |
| IsCastingTankbuster(IBattleChara) | True while the caster casts a tankbuster in the answer window: a known one for an untargetable helper, for a targetable enemy also any cast at its own target. False for interruptible casts. | beschrieben |
| IsCastingTankVfx() | Whether a tankbuster marker stands on a member of the party ( TankbusterTargetIds). | 1× bestätigt |
| IsCastingVfx(ConcurrentQueue\<VfxNewData\>, Func\<VfxNewData, bool\>) | True when any queued visual effect passes the given check; false for an empty queue. | beschrieben |
| IsCastResolving(IBattleChara?, float, string, ReadOnlySpan\<uint\>) | True when the enemy casts one of the given actions and at most the given seconds are left. The source name only appears in the debug log. | beschrieben |
| IsCharge(Action) | = act.CastType == ChargeCastType && act.XAxisModifier \> 0 | abgeleitet |
| IsCommanded(IAction) | Whether a command for this action still waits in the queue and its time has not run out. | beschrieben |
| IsConeCastType(byte) | = castType == (byte)CastType.Cone \|\| castType == ConeFromCentreCastType | abgeleitet |
| IsCross(Action) | = act.CastType == CrossCastType && act.XAxisModifier \> 0 | abgeleitet |
| IsDashSafe(Vector3, Vector3) | Returns true if the dash from from to to is safe, or if BossModReborn IPC is unavailable. | 1× bestätigt |
| IsExtremeCastingSpecialIndicator() | True if any hostile in M10S is currently casting action 46553 or 46554. | 1× bestätigt |
| IsFalsifiedTankbusterMarker(string) | True when the marker path is locked as no tankbuster for this area and the boss of the moment: a fight in the running game version has shown that no hit follows it. A lock from an earlier version does not count. | beschrieben |
| IsFixedDashSafe(float, bool) | Returns true if a dash of range yalms along the player's facing - backwards when backwards is set - is safe, or if BossModReborn IPC is unavailable. | 1× bestätigt |
| IsFollowUpOfKeptChannel(uint) | A733: the follow-up a kept channel lets go - Divine Cataract out of Chelonian Gate's Auspicious Trance. | 1× bestätigt |
| IsHostileCastingAOE | = \_isHostileCastingAoe.Value | abgeleitet |
| IsHostileCastingAOEForMyDefense | IsHostileCastingAOE for the player's own area defence: under "Skip area defence for casts that missed you", a listed cast whose last landing left the living player untouched does not count (A205), unless it hit two others: the flag opens … | 1× bestätigt |
| IsHostileCastingArea(IBattleChara) | True while the enemy casts an action from the area list that reaches the player or two party members and is large enough to mitigate, within the cast window for area casts. Asking also records the announced damage and traces a skipped cast. | beschrieben |
| IsHostileCastingAreaUnrated | True in combat when a listed area cast in its window reaches the player or at least two party members, without asking whether it is worth mitigating: readers such as the healing rule apply their own threshold. | beschrieben |
| IsHostileCastingBase(IBattleChara, Func\<Action, bool\>) | True when an enemy's uninterruptible cast, longer than a GCD, has between one and two GCDs left and its action passes the check. The last GCD before the hit is not covered, as a press would hardly arrive in time. | beschrieben |
| IsHostileCastingKnockback(IBattleChara) | = IsHostileCastingBase(h, static act =\> OtherConfiguration.HostileCastingKnockback.Contains(act.RowId)) | abgeleitet |
| IsHostileCastingLargeArea | True in combat when a listed area cast, interruptible or not, that lands within one GCD reaches the player or two party members and is measured at or above a large shield's share. | beschrieben |
| IsHostileCastingListedTank(IBattleChara) | True while the hostile casts an action from the curated tankbuster list in the answer window ( IsCastInAnswerWindow); false earlier, later and for interruptible casts. Leaves out the target-identity fallback that IsHostileCastingTank adds. | beschrieben |
| IsHostileCastingStop | = \_isHostileCastingStop.Value | abgeleitet |
| IsHostileCastingStopBase(IBattleChara, Func\<Action, bool\>) | True when the character's uninterruptible cast passes the check and is within CastingStopTime of its end, or at any time with "Stop for the whole cast" on. Interruptible casts never count. | beschrieben |
| IsHostileCastingTank(IBattleChara) | True while the enemy casts a known tankbuster in its answer window, or anything at its own current target within the window of IsHostileCastingBase. | beschrieben |
| IsHostileCastingTankBusterAtMe | True in combat while a tankbuster marker stands on the player or an enemy or helper casts a listed tankbuster at him in the answer window, one to two GCDs before the cast ends, whatever his role. | beschrieben |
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
| IsInHardContent | True in content that is hard with today's gear: the territory's own ( TerritoryInfo.IsHardForNow), or one of the two hard Forked Towers of the Occult Crescent, which share their horn's territory. | beschrieben |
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
| IsKnownTankbusterCast(IBattleChara) | True while the caster, a helper too, casts an action on the tankbuster list or one the tankbuster table has measured, in the answer window of a known cast ( IsCastInAnswerWindow, A1787): most of them are cast for less than two GCDs, and … | beschrieben |
| IsKnownTankbusterCastAt(IBattleChara?, ulong) | An enemy - a helper too - casting a known tankbuster at the member with this id. | beschrieben |
| IsLakshmiCastingSpecialIndicator() | True while an attack of Lakshmi that Vril is for resolves within 3 seconds, or Alluring Embrace is to come. | beschrieben |
| IsLichCastingSpecialIndicator() | True while the Lich's Alexandrian Quake (46419) or Alexandrian Thunder (46427) in the quest battle resolves within 3 seconds. | 1× bestätigt |
| IsLineCastType(byte) | Whether a cast type of the Action sheet is a line from the caster: type 4, or 12, which the enum does not name. | beschrieben |
| IsListedHostileCast(uint) | Whether an untargetable enemy casting this action is read as an enemy: the action is on the area, tankbuster or knockback list, or the tankbuster table has measured it. | 1× bestätigt |
| IsMagicalDamageIncoming() | Determines whether any hostile is casting an action whose attack type is magical ( AttackType.RowId == 5). | 1× bestätigt |
| IsMovementDestinationSafe(Vector3) | Returns true if the destination is safe to move to, or if BossModReborn IPC is unavailable. | 1× bestätigt |
| IsMoving | = Player.IsMoving \|\| BMRIsMoving | abgeleitet |
| IsOnStaging() | True when Dalamud does not run on its release track, a track it does not name included; false when the version cannot be read. Stores the answer in DalamudStagingEnabled. | beschrieben |
| IsOtherPartyMember(ulong, ulong) | Whether this object is a party member other than the one with exceptId: a cast aimed at him is his. | 1× bestätigt |
| IsOwnPartyMarker(ulong) | Whether a marker sits on the player or a member of his own party, Duty Support companions included whatever the NPC party setting says: they share the stack as a player would. | 1× bestätigt |
| IsPackTimeToKillKnown | False while no hostile in combat has a measured fall; PackTimeToKill is PositiveInfinity then. | 1× bestätigt |
| IsPhysicalDamageIncoming() | Determines whether any hostile is casting an action whose attack type is slashing, piercing, blunt or shot ( AttackType rows 1 to 4). | beschrieben |
| IsPluginLoaded(string, string) | True when an installed plugin with this display name or internal name is loaded; case is ignored. | beschrieben |
| IsPvP | = Territory?.IsPvP ?? false | abgeleitet |
| IsRotationTypeAllowed(Job, RotationType) | True when a rotation of this type may be used on the job: always for Blue Mage and Beastmaster, otherwise only the player's type, or Evolved for jobs that have no other. That list of jobs is empty, so the type has to be Reborn. | beschrieben |
| IsShortCast(IBattleChara?) | Under two GCDs in all: the cast window, one to two GCDs before the end, is shorter than a GCD. | 1× bestätigt |
| IsSteadyCast(IBattleChara) | A cast nobody can interrupt, by an enemy whose casts count. | beschrieben |
| IsTankbusterAimedAt(IBattleChara) | Whether a known tankbuster is aimed at member: a tankbuster marker on him ( TankbusterTargetIds), or an enemy casting at him an action on the tankbuster list or one the tankbuster table has measured; or a BossModReborn tankbuster that … | 1× bestätigt |
| IsTankbusterMarkerPath(string) | Whether a VFX path is one of the tankbuster markers, before the learned exclusions. | 1× bestätigt |
| IsTankbusterVfxOn(ulong) | Whether a tankbuster lock-on VFX that is not on the learned list of markers without a hit sits on objectId. A marker fixes whom its tankbuster hits, whatever the enmity (concept 09, "Wann eine Herausforderung den Treffer noch umlenkt"). | 1× bestätigt |
| IsTankbusterVfxOnPlayer() | Whether a tankbuster lock-on VFX currently sits on the player. Read-only counterpart to IsCastingTankVfx, which also rebuilds TankbusterTargetIds and answers for the party rather than for the player alone. | 1× bestätigt |
| IsTheUnmaking | = TerritoryID == 1362 | abgeleitet |
| IsTrackedVfxPath(string) | True for the path of a marker effect: anything in the lock-on folder, and two duty-specific stack markers that lie elsewhere. Case is ignored. | beschrieben |
| IsTyrantCastingSpecialIndicator() | True if any hostile in M11S is currently casting Charybdistopia (46117). | 1× bestätigt |
| IsTyrantCastingSpecialIndicator2() | True from the moment the Tyrant has cast both Scythe (46115) and Axe (46114) until its next Charybdistopia (46117) finishes. | 1× bestätigt |
| Job | = Player.Job | abgeleitet |
| JobCleanses | Whether the player's own job has a cleanse for others: the healers, Conjurer, Bard, Blue Mage and Beastmaster (concept 07, "Wer reinigt", A1694). Not whether it is learned, slotted or ready. | beschrieben |
| JobRange | Returns the range in yalms at which the job fights: 3 for tanks and melee, 5 in PvP, and 25 for everyone else or without a player. | beschrieben |
| KeptChannelRunning | Whether a channel of the player runs that another action would end and that is still of use (concept 03, "Ein Kanal, den eine weitere Aktion beendet", A380, A733): Flamethrower and Apokalypsis while their status stands, he stands still and … | **verlässlich** |
| KnockbackCallsNow(float, float) | Whether a knockback in hitIn seconds is to be answered now: within lead, or before the next GCD's spell when that would end after the last press that still arrives, and no earlier than the answer's effect lasts. | beschrieben |
| KnockbackIn | Seconds until the next knockback the anti-knockback actions answer: a listed cast that reaches the player, or the one BossModReborn names where its timeline is used. float.MaxValue without one. | beschrieben |
| KnockbackOutruns(float) | Whether a spell of castTime begun now would keep the player from answering a knockback: it ends after the last press that still arrives, while his anti-knockback action is ready and not yet up. | beschrieben |
| KnownTankbusterAtATank() | True when a tankbuster is known to be aimed at a living tank of the party, the player included: by marker, by a listed or measured cast at him, or by a BossModReborn prediction that names him. | beschrieben |
| KnownTankbusterAtPlayer() | True when a tankbuster is known to be aimed at the player: by marker, by a listed or measured cast, or by a BossModReborn prediction that names him. | beschrieben |
| LargeAreaCast(bool) | True in combat when a listed area cast, interruptible or not, reaches the party within the last GCD before it lands and is expected to take at least a large barrier's share of HP. Records the announced damage; sparesGazes leaves out gazes. | beschrieben |
| LargeAreaToMitigate | The same question asked for a mitigation, which spares a gaze where the size rule is on (concept 13, "Gegen einen Blick keine Gruppenminderung"). | 1× bestätigt |
| LargeShieldShare | What a large shield absorbs, as a share of maximum HP: the point from which an area hit counts as a big one regardless of how healthy the party is. | beschrieben |
| LargestPack(float) | The most fighting enemies within a radius of one of them, that one included; the centre within the player's reach. | 1× bestätigt |
| LargestPartyHitEndangers(out string) | Whether a raidwide as large as the largest this fight has shown would put an unprotected member into the critical class, named in who; true without a name while the fight has shown none (concept 01, "Mondflöte", \*Sicherheit\*). | beschrieben |
| LastComboAction | Returns the action the game's combo stands on; None when the combo has run out or that action is neither a weaponskill nor a spell. | beschrieben |
| LastLandingMissedPlayer(IBattleChara) | True when the last landing of the action this enemy casts did not reach the player. False when none was seen yet and for a cast aimed at him, which reaches him by definition. | beschrieben |
| LastResortDeficit(IBattleChara, float, out float, float) | Whether the next damage on member that no heal GCD can still answer leaves him at or below the critical class's line, and by how much ( deficit, a share of his maximum HP; the whole of it when the damage has no measured size). | 1× bestätigt |
| LastResortDeficitNow(IBattleChara, float, out float, float, out float, bool) | The question at this frame; castLandsIn: when the cast that made the answer true lands, -1 when no cast on screen did. attacks: whether an enemy that targets him counts as damage of unknown size. | beschrieben |
| LastResortRelied | The measured hits the last LastResortDeficit found the member surviving by their sum, each with the seconds until it lands. Read right after a call that returned false; after true it means nothing. | 1× bestätigt |
| LastResortUnlisted | The unlisted area cast that made the last LastResortDeficit answer with the whole deficit, with the seconds until it lands; no action when something else answered (concept 07, "Ungelistete Flächenwürfe im letzten Ausweg", A1077). | 1× bestätigt |
| LastTankbusterCastLandsWithin(ulong, bool) | Seconds until the last known tankbuster cast at this member has landed: the rest of its cast, one GCD for the hit to arrive and, where asked, the span of its series. Negative without one. | 1× bestätigt |
| LastUseOf(uint, uint) | When the player last used the action with either id, by the record of his last actions; null when it is not in the record, which holds the last QUEUECAPACITY actions and starts over after a fight. | 1× bestätigt |
| LearnedAreaShare(uint) | The area table's figure for actionId, zero when it has none: for the danger an enemy announces ( EnemyDanger), a reader that only protects - a higher figure makes the caster more urgent, and none leaves it as it was (concept 13, "Stufe 2" … | 1× bestätigt |
| LeastBarrierAt(float) | The smallest barrier a living party member still has in that many seconds, as a share of his maximum HP. | 1× bestätigt |
| LevelOf(ActionID) | The level an action is learned at, from the action sheet (Raise 12, Verraise 64 today). | 1× bestätigt |
| LowestPartyMembersAverHP | Returns the average expected health ratio (0..1) of the four lowest living party members, or of all when there are fewer. 0 when there is nobody. | beschrieben |
| LowestPartyMembersDifferHP | Returns the standard deviation of the expected health ratios of the four lowest living party members, or of all when there are fewer. 0 when there is nobody. | beschrieben |
| MarkerLockHolds(string, bool) | Whether the marker entry key is locked as "no tankbuster" in the running game version (concept 13, "Stufe 4", 4a): a lock from an earlier version, or from before stage 4, is a hypothesis and does not hold - the marker counts as a … | 1× bestätigt |
| MechanicNeedsFeet(float, out string) | True in combat when a mechanic may need the player to walk: a head marker on him whose hit has not come, one but a tankbuster's on another living party member whose hit has not come, or a harmful status on him that runs out within the … | beschrieben |
| MergedStatus | = AutoStatus \| CommandStatus | abgeleitet |
| MitigationDecidesLife(IBattleChara, IBattleChara, StatusID, float) | Whether mitigation decides over member's life at the area hit caster announces, landing in landsIn seconds when what stands of it now has run out: he dies without it and lives with it, his barrier counted (concept 03, "Kanäle", A1392). | beschrieben |
| MobsTime | True when at least as many visible enemies stand within job range as the setting for automatic defence asks for. | beschrieben |
| MountRokkon | = IsInTerritory(1137) | abgeleitet |
| MoveModeSetting() | = Svc.GameConfig.UiControl.GetUInt(UiControlOption.MoveMode.ToString()) | abgeleitet |
| NavmeshDescribesArena() | True when vnavmesh is ready and the player himself stands on its mesh, so its answers can be trusted for this arena. False when the plugin is missing or the call fails. | beschrieben |
| NavmeshFloorAt(Vector3, float) | Returns whether vnavmesh has floor at the point within the given reach in yalms; null when it does not describe the arena, is missing or fails, so the caller has to ask elsewhere. | beschrieben |
| NextAbilityToNextGCD | Returns the seconds of the running GCD left once the animation lock ends, the room for abilities before the next GCD; 0 when the lock outlasts it or no GCD runs. | beschrieben |
| NextFrame() | = Frame++ | abgeleitet |
| NoFightFollowsInThisDuty | A trial or an eight-player raid: one encounter, after whose boss no fight follows. | 1× bestätigt |
| NoPoslock | True while the movement lock must not hold: it is switched off, the player is in an event, the unlock key or R1 on the gamepad is held, or both mouse buttons with that option on. | beschrieben |
| NoTankBeside | No tank of the party is alive beside the player, a blue mage counting in his mimicry's role: nobody holds the enemies off him (concept 01, C1 at the pull, A542). | 1× bestätigt |
| NoTankNoHealerBeside | No tank and no healer of the party is alive beside the player: nobody holds the enemies off him and nobody heals him but himself. | 1× bestätigt |
| NoteBmrRaidwide(float) | Keeps BMRRaidwideCasts for the prediction read now: finds the enemy casts begun since the last reading when the landing time is new, clears them when nothing is predicted. | beschrieben |
| NoteBmrRaidwideHeld(float, uint) | Records that the area defence was held for the current BossModReborn raidwide because it is the landing of a small listed cast: the probe of the cast path, and one trace line per prediction. | 1× bestätigt |
| NoteCastsBeside(uint, float, float) | One trace line per cast; asked every frame, a note less than a GCD after the last is the same cast. | 1× bestätigt |
| NoteMarker(VfxNewData) | A tracked effect appeared: a head marker on the player waits for his next hit from now on, one on another member for that member's, unless it announces a tankbuster - that one is not the player's to solve. | beschrieben |
| NoteMarkerHit(ulong) | The marker on this member has resolved: an enemy's action other than an auto-attack resolved it (Watcher.NoteMarkerHits). | beschrieben |
| NoteMitigationSkipped(uint, string, float) | Notes that no area mitigation goes out for this cast, with the time, and writes one trace line per cast: a repeat within a GCD of the last note counts as the same cast. A given share is written as the expected damage. | beschrieben |
| NotePartyHit(float, ICollection\<ulong\>) | Keeps the largest area hit of this fight that took from every living party member, as the share of maximum HP it took unmitigated. One that struck only some of them could be dodged and says nothing about the next raidwide (A1750). | beschrieben |
| NoteProactiveMitigationHeld(float, uint) | As NoteBmrRaidwideHeld, for a mitigation refreshed ahead of a prediction ( Hold a predicted mitigation while a small cast is running). | 1× bestätigt |
| NoteSmallCastHold(string, float, uint, ref DateTime) | Records that a defence is held back because BossModReborn's predicted raidwide belongs to a small cast or a gaze. The first note for a prediction closes the hold before it and writes a trace line; later ones only refresh the time. | beschrieben |
| NoteTankbusterHelpHeld(IBattleChara, uint, float, float, float) | Writes once per hit that help for member is held back: the measured tankbuster actionId takes share and leaves him left of his maximum HP. | 1× bestätigt |
| NoteUnconfirmedReading(string, uint, float) | One trace line per cast where a reader that would leave protection out on a learned figure does not, because the running game version has not confirmed it (concept 13, "Stufe 2"). what says what happens instead. | 1× bestätigt |
| NotFightingYet(IBattleChara) | True while the enemy is not fighting yet: it holds no target and its figure is not in combat (a fighting enemy can hold no target for a moment, casting at the ground or between phases). Never true for a training dummy. | beschrieben |
| NotInCombatDelay | = \_notInCombatDelay.Delay(!InCombat) | abgeleitet |
| NumberOfAllHostilesInMaxRange | = NumberOfHostilesInMaxRange | abgeleitet |
| NumberOfAllHostilesInRange | = NumberOfHostilesInRange | abgeleitet |
| NumberOfHostilesInMaxRange | Counts the hostile targets within 25 yalms of the player, whatever the job. | beschrieben |
| NumberOfHostilesInRange | Counts the hostile targets closer to the player than the job's own range (JobRange). | beschrieben |
| NumberOfHostilesInRangeOf(float) | Counts the hostile targets closer to the player than the given range in yalms. | beschrieben |
| NumberOfPartyMembersInRangeOf(float) | Counts the party members closer than the given range in yalms, the player himself included. | beschrieben |
| OmenShape(Action) | A731 (concept 13, "Wen die Form erreicht"): the angle of a cone and the inner radius of a ring as the action's omen names them - "gl\_fan060\_1bf" a cone of 60 degrees, "gl\_sircle\_2010bf" a ring with the figures 20 and 10, as BossModReborn's … | 1× bestätigt |
| OnlyAidsEnemy(uint) | What the game was seen to do with this action where it landed (concept 08, "Andere schädliche Wirkungen"): strengthen or heal an enemy and harm no member - an enemy's buff on itself, which has the shape of a party-wide cast. | 1× bestätigt |
| Orbonne | = IsInTerritory(826) | abgeleitet |
| OutOfSyncReason(IBattleChara?) | Why what attacker's hit takes now is stored by no learned size, in the words of the trace: the player stands above the level the content syncs to, in the open world - which names none - above the attacker's own, or in an unrestricted … | beschrieben |
| PackForAreaAttacks | True when enough fighting enemies stand together for one of the player's enabled and learned area GCDs: as many as it asks for, within its radius around one of them in job range. Always false unless area actions are set to Full. | beschrieben |
| PackTimeToKill | Concept 03, "Das Ende der Gruppe" (A591): the time until the last hostile in combat falls - their HP over their common fall per second from the health history, as if the damage went on to the others after each fall. | 1× bestätigt |
| PackTimeToKillCorrected | Concept 03, "Die korrigierte Restzeit der Gruppe" (A1228): PackTimeToKill with each hostile's fall multiplied by how far its own forecast has been off ( ObjectHelper.GetTtkBias, 1 where none is measured). | 1× bestätigt |
| PartyFights | Whether the party is in a fight: the player is ( InCombat), or an enemy already aims at a member. | 1× bestätigt |
| PartyMembersAverHP | Returns the average expected health ratio (0..1) of the living party members; those an area heal cannot help count as full. 0 when there is nobody. | beschrieben |
| PartyMembersDifferHP | Returns the standard deviation of the living party members' expected health ratios, on the 0..1 scale: how unevenly the party is hurt. 0 when there is nobody. | beschrieben |
| PartyMembersHP | Yields the expected health ratio (0..1) of each valid party member above 0, computed at each enumeration. Unlike the party averages it does not count members an area heal cannot help as full. | beschrieben |
| PartyMembersMinHP | Returns the lowest expected health ratio (0..1) among living party members; those an area heal cannot help count as full. 0 when there is nobody. | beschrieben |
| PartyTank | The party's living tank: with two of them the one in tank stance, who holds the pack, otherwise the first; null if there is none (concept 02, "Lagen: kein Tank, zwei Tanks, NPC-Tank", A1618). | 1× bestätigt |
| PartyThroughMitigation(uint, IBattleChara?, float) | What of an unmitigated share of actionId reaches the living party member the mitigation standing now protects least, counting only what stands for horizon seconds and a raise of his maximum - on him and on caster, whoever laid it … | 1× bestätigt |
| PlainAreaShape(IBattleChara, Action) | Returns the circle, line or cross an enemy's cast will cover, in yalms and world position; null for a cone or a ring, which cannot be described that way. | beschrieben |
| PlainAreaShape(IBattleChara, Action, IBattleChara?, float, float) | Returns the circle, line or cross of a cast: around its target and moving with it, along the caster's direction, from the caster to where a charge ends, at the chosen place or around the caster. | beschrieben |
| PlayerAvailable() | = Player.Available && Player.Object != null | abgeleitet |
| PlayerCurrentLevel | Returns the current job's own level as the game state holds it, 0 when that cannot be read. | beschrieben |
| PlayerFateId | Returns the id of the FATE the player is in, 0 when there is none or his level is above its maximum, so that he would have to sync first. | beschrieben |
| PlayerMaxLevel | = Player.MaxLevel | abgeleitet |
| PlayerRaisesByDuty(bool) | Whether a phantom job or an action of the duty gives the player a raise, whatever his job (concept 11, "Die Phönixfeder", A1789). | beschrieben |
| PlayerRaisesByJob(bool) | Whether the player's job raises: his rotation names a raise ( CustomRotation.RaiseAction) and he has its level. | beschrieben |
| PlayerRotationType | = RotationType.Reborn | abgeleitet |
| PlayerSyncedLevel() | Returns the level the player's actions are limited to: the synced level under level sync, otherwise his own, capped at the maximum level of his account. | beschrieben |
| PressDeadline(float) | = Math.Max(0f, hitIn - Math.Max(0f, TankbusterForecast.RoundTrip)) | abgeleitet |
| PressReachesBeforeSnapshot(float) | Would a press made now reach the server before a hit BossModReborn predicts hitIn seconds ahead? | 1× bestätigt |
| PullsIfHit(IBattleChara, bool) | "Don't pull new enemies" (concept 03, A826, A832, A833; concept 23, A834): whether hitting enemy with an action - one that also heals with healsToo - would pull it: the enemy is not fighting yet ( NotFightingYet), and the guard is on … | 1× bestätigt |
| PvPAutomationBlocked | = IsPvP && AutoPvpSeriesGrindEnabled | abgeleitet |
| RaidTimeRaw | Gets or sets the seconds since the fight began, 0 when none has. Setting it moves the start back by that much; a negative value clears it. | **verlässlich** |
| RaiseLevel | Returns the level at which a healer or Summoner learns their raise, read from the action sheet and kept; Red Mage's Verraise has a level of its own. Applied to the player and other members alike, so that a raiser below it does not count. | beschrieben |
| RathalosEX | = IsInTerritory(762) | abgeleitet |
| RathalosNormal | = IsInTerritory(761) | abgeleitet |
| ReadCastsBeside() | Collects once per frame the running casts from the area list with a known damage share above zero, with caster, action, share and seconds until they land. Gazes are left out; interruptible casts count only in their last GCD. | beschrieben |
| ReadKeptChannel() | True while a channel runs that another action would end and that is still of use: the player stands still and, for the cone channels, an enemy stands in the cone. | beschrieben |
| RealmDescribesArena() | The same for MappingTheRealm, which replaces vnavmesh (A1670). | 1× bestätigt |
| RealmFloorAt(Vector3, float) | The square reaches back to the player, who stands on the mesh: an answer without floor below the point then means an abyss or a hole there, no answer that the arena has changed in between. | 1× bestätigt |
| RealmFloorBelow(Vector3, float, float) | Whether floor lies straight below the point, up to reach above or below it. False only where floor was found elsewhere in the square of half the given width: with nothing in it MappingTheRealm cannot say. | 1× bestätigt |
| RecordActions | Returns a copy of the player's recorded actions, newest first. | beschrieben |
| RecordAnnouncedAreaShare(uint, IBattleChara) | Records the share the listed area cast announces, with its time and action, for the readers of the announced share; does nothing while the action is unmeasured. | beschrieben |
| RecordAreaMeasurementOutcome(uint, string, string) | Records the outcome of one enemy cast for the damage table: reason is the tallied category, detail what the last-outcome line adds to it. | 1× bestätigt |
| RecordHealEffect(uint, IReadOnlyList\<(ulong Id, uint Amount, uint Hp, uint MaxHp)\>) | Holds one cast of an own healing action until its health changes confirm it; see HealLanding. | 1× bestätigt |
| RefinedHP | Returns the expected health ratio (0..1) of each valid party member by object id, with heals on their way added and reported damage taken off. Kept for a few milliseconds; the same dictionary is refilled, so callers must not keep it. | beschrieben |
| ReliedOnBefore(uint) | True when the running last-resort calculation has already counted a hit of this enemy action; the list it reads is emptied at the start of each calculation. | beschrieben |
| RemoveCommandAction(uint) | Drops a command for actionId (its row id or the id it is adjusted to); whether there was one. | 1× bestätigt |
| RemovePlannedActions(IAction?) | Takes the actions BossMod planned out of the queue of commanded actions, or only only; a press of the player's own that the planned one replaced comes back while its time has not run out. | beschrieben |
| ResetAllRecords() | Clears the combat records and the lists of targets, hostiles, party and alliance. The list of enemies whose casts are read (AreaCasters) stays until the next target update. | beschrieben |
| ResetBmrData() | Sets everything read from BossModReborn back to "nothing known": no module, times at float.MaxValue, position and dash safety null, the lists of hits, enemy ranks and forbidden directions empty. | beschrieben |
| ResetBmrPlanData() | Clears any cached Cooldown Planner data (called when the feature is disabled or BMR becomes unavailable). | 1× bestätigt |
| ResetCombatRecords() | Clears everything recorded during a fight: last actions, health and damage records, projected heals, markers, tankbuster targets, holds and the caches built on them. | beschrieben |
| ResetHealMeasurements() | Clears the measured heals. | 1× bestätigt |
| ResolvePendingHeal(bool) | Closes the measurement of the own heal waiting for confirmation once every target that could rise has, the effect window is over, or force is set. Keeps the smallest full amount seen per action, in HP, and records how that cast landed. | beschrieben |
| Role | Returns the player's role from the job sheet, for Blue Mage the one its Aetheric Mimicry gives; None for a job without one. Kept until the job changes. | beschrieben |
| SameAttackHits(Action) | A765: the rows that adjoin \<act\> without a gap, carry its name and have no cast time - the hits of a cast that lands as another action, such as Claw and Tail (#43132 cast as a line, #43131 hitting as a cone behind). | 1× bestätigt |
| SceneNamesAnotherTank(IBattleChara) | True when another living tank is in the party and a marker or known tankbuster cast is aimed at another member, or, without such a sign, enemies attack another tank and none the player. | beschrieben |
| ScoreSmallCastHold(Action, float, int) | Every enemy hit of an action: the landing of a held cast confirms its hold, and a hit that would have called for the party mitigation refutes it when it is neither one of the held casts nor a listed action - the cast path sees those itself … | 1× bestätigt |
| SetSpecialTypeWithDuration(SpecialCommandType, double) | Starts a special command for the given number of seconds instead of the standard duration and tells the listeners; EndSpecial ends the current one at once. | **verlässlich** |
| SettleSmallCastHold(DateTime) | Closes a small-cast hold whose time is over. Where its cast landed, it writes that the hold was confirmed, as nothing larger came with it; a hold whose cast never landed ends without a line. | beschrieben |
| ShortCastWindowLeft(IBattleChara) | = Math.Max(0f, Math.Min(DefaultGCDTotal, h.TotalCastTime) - h.CurrentCastTime) | abgeleitet |
| SildihnSubterrane | = IsInTerritory(1069) | abgeleitet |
| SingleDefenseOpenFor | The same for the single-target defence; float.MaxValue also where only a pull or an attack on a player without a living healer opens it, which has no moment it is for. | 1× bestätigt |
| SingleHitReachesPlayer | True in combat when the hit that opens the single-target defence reaches the player: a tankbuster marker or listed tankbuster on him, for a tank any cast at him or a pull, for others a measured cast calling for defence, an attack without a … | beschrieben |
| SmallCastHeld | Whether a mitigation waits on a small cast, or did within the last GCD. | 1× bestätigt |
| SmallCastHoldOpen(DateTime) | Open while the mitigation waits and one GCD past it: in that time the defence, open again, is sure of a weave slot. | 1× bestätigt |
| SomeoneToRaise | Whether anyone is with the player whom he could raise, dead or alive: another party member, or someone "Who to raise" adds. | 1× bestätigt |
| SpecialTimeElapsed | = \_specialStateStartTimestamp == 0 ? double.MaxValue : System.Diagnostics.Stopwatch.GetElapsedTime(\_specialStateStartTimestamp).TotalSeconds | abgeleitet |
| SpecialTimeLeft | = (SpecialDurationOverride ?? Service.Config.SpecialDuration) - SpecialTimeElapsed | abgeleitet |
| SpecialType | Gets the special command that is active, EndSpecial once its time is over. Setting it starts its time with the standard duration and tells the listeners. | beschrieben |
| StartEffectTime(float) | \_effectEndTick = Environment.TickCount64 + (long)(seconds \* 1000); | abgeleitet |
| StartsWithAny(string, FrozenSet\<string\>) | Whether \`path\` starts with one of the marker paths of \`prefixes\`. Upstream dropped it with its fixed prefixes in IsTrackedVfxPath (5c0ae7580); the marker readers of the fork go on reading the lists. | 1× bestätigt |
| StreamAhead(float) | The share of the player's maximum HP that the enemies now striking him take within the next seconds: each enemy's damage over the last two GCDs as its rate, after the mitigation that stood and with what a barrier took, for as long as it … | 1× bestätigt |
| StreamTaken(float, uint, out bool) | What the enemies took from the player over the last seconds, as a share of his maximum HP, with what barriers took of it. struck: whether the enemy of name row enemy was among them. | 1× bestätigt |
| StrikesFor(ulong, float) | How much of the coming seconds the enemy still strikes: none once it is dead or gone, all of them without an estimate. | 1× bestätigt |
| StrongestEnemyName | The name row of the living enemy with the most maximum HP - the boss, where one stands there -, 0 with none. | beschrieben |
| SurvivesAreaHitWith(uint, float, IBattleChara, IBattleChara, float) | Whether member lives through the measured area hit of caster once the party tool actionId of a player with sourceMaxHp is on: its mitigation, its barrier, and its debuff unless the caster bears it already. False for a hit not measured. | beschrieben |
| SylphManagementFinished() | True when the unlock or quest with id 66049 is done on this character; false when the game state cannot be read. | beschrieben |
| TakeHostileListAsk() | Whether a service asked since the last call. Main update. | 1× bestätigt |
| TankbusterMarkerKey(string) | The entry of a marker in OtherConfiguration.TankbusterMarkerWithoutHit and OtherConfiguration.TankbusterMarkerHits: the area, the path and the boss of the moment (A1388: in 24 of 64 pairs of area and path, one marker came before different … | 1× bestätigt |
| TankbusterOnPlayerOpensDefence | As TankbusterOpensDefence, for what protects the player alone: one on the other tank does not count. It released the player's own big mitigation in his pull for a hit it does nothing about (concept 09, "Die Abwehr im Pull", A1780). | beschrieben |
| TankbusterOpensDefence | A tankbuster, or the player, opens the single-target defence this frame: his command, a listed tankbuster cast at him, BossModReborn's imminent one, or for a tank a known tankbuster aimed at either tank. | beschrieben |
| TankbusterReserve(IBattleChara) | How often over member has what the tankbuster aimed at him takes: his HP and the barrier that stands at the hit, over the measured hit under his mitigation and the attacker's, as in the tankbuster plan. | beschrieben |
| TargetFreelyEnabled | = ActiveIpcOverrides?.TargetFreely ?? (Service.Config.TargetFreely \|\| TargetFreelyOverride) | abgeleitet |
| TargetingType | Returns how the target is chosen now: a set override first, then lowest HP for a Beastmaster or Blue Mage without a tank or healer, else the chosen entry of the player's list. An empty list is filled with defaults and saved. | beschrieben |
| TerritoryID | = (ushort)Svc.ClientState.TerritoryType | abgeleitet |
| TheMerchantsTale | = IsInTerritory(1315) | abgeleitet |
| TheMerchantsTaleAdvanced | = IsInTerritory(1316) | abgeleitet |
| TimeSinceLastAction | = DateTime.UtcNow - \_timeLastActionUsed | abgeleitet |
| TryGetAimedTankbuster(IBattleChara, out uint, out IBattleChara?, out float) | The one tankbuster aimed at this member, cast at him or by his marker, or the hit learned after the marker; false without one and where several are. | beschrieben |
| TryGetCastAction(IBattleChara, out Action) | Gets the sheet row of the action the character is casting; false, with an empty row, when there is none. | beschrieben |
| TryGetMarkerHit(string, out TankbusterMarkerHit?) | What followed the marker of key: the boss's own entry, else one without a boss from a file older than A1388, which holds for every boss of the area until he has his own. | 1× bestätigt |
| TryMeasuredHitOn(IBattleChara, IBattleChara, float, out float, out float, out uint) | What the caster's area hit takes of the member's maximum HP under what stands on him then, and what he holds against it, his barrier counted. False for a hit not measured unmitigated, or not in this game version. | beschrieben |
| UnnamedTankbusterIsForAnotherTank | Whether BossModReborn's imminent tankbuster, whose mask still belongs to an earlier event, is taken to be another living tank's: a marker or known tankbuster cast is aimed at another member and none at the player or in reach of him, or … | 1× bestätigt |
| UpdateTankbusterTargets() | Rebuilds TankbusterTargetIds: every living party member a tankbuster marker stands on that is not on the learned list of markers without a hit. | 1× bestätigt |
| VerraiseLevel | = \_verraiseLevel ??= LevelOf(ActionID.VerraisePvE) | abgeleitet |
| WasActionRejectedRecently(uint, long) | = \_actionRejectedTicks.TryGetValue(actionId, out var tick) && Environment.TickCount64 - tick \< withinMs | abgeleitet |
| XbmPetByDataId | Returns the Beastmaster pets of the game sheet by the data id of the summoned creature; read once and kept. | beschrieben |
