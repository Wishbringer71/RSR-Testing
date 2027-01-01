# Engine.Helpers.CrucibleBoard

<!-- Written by function_docs.py; changes here are overwritten. -->

Ein Typ aus Engine.Helpers.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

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
| InterruptibleCasterFights | K4 (A1747): whether an enemy of the board's fight is in combat whose kind casts interruptibly - seen doing so on a board, or named by BossModReborn. | beschrieben |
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
| RefreshBmrInterrupts() | K4 (A1215): a module that prefers the Soulkin for Soul Crush names its caster in the reason ("Interrupt Demon Piece's Void Paralyze"), else its opponent is the caster ("Interrupt Confound"). | beschrieben |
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
