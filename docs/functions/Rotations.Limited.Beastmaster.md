# Rotations.Limited.Beastmaster

<!-- Written by function_docs.py; changes here are overwritten. -->

Basisklasse des Jobs Beastmaster mit seinen Aktionen und die Rotationen für ihn.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

## BeastmasterAffinity

The affinities of Beastmaster combos and familiars: the four of the compass plus Sunstrider and Moonstalker, by their job gauge value. (beschrieben)

[BeastmasterRotation.cs](../../RotationSolver/Rotations/Limited/Beastmaster/BeastmasterRotation.cs)

## BeastmasterKinType

The kins a familiar can belong to; the kin decides which action Borrow turns into. (beschrieben)

[BeastmasterRotation.cs](../../RotationSolver/Rotations/Limited/Beastmaster/BeastmasterRotation.cs)

## BeastmasterPet

The familiars of the Beastmaster by their number in the game's bestiary; None stands for an empty horn. (beschrieben)

[BeastmasterRotation.cs](../../RotationSolver/Rotations/Limited/Beastmaster/BeastmasterRotation.cs)

## BeastmasterRotation

Is the base class of beastmaster rotations: the gauge, the horns, the familiars and their profiles, Capture, and the Crucible's rules for shop, team, items, treasure and score. (beschrieben)

[BeastmasterCrucible.Words.cs](../../RotationSolver/Rotations/Limited/Beastmaster/BeastmasterCrucible.Words.cs) · [BeastmasterCrucible.cs](../../RotationSolver/Rotations/Limited/Beastmaster/BeastmasterCrucible.cs) · [BeastmasterCrucibleCamp.cs](../../RotationSolver/Rotations/Limited/Beastmaster/BeastmasterCrucibleCamp.cs) · [BeastmasterCrucibleEffects.cs](../../RotationSolver/Rotations/Limited/Beastmaster/BeastmasterCrucibleEffects.cs) · [BeastmasterCrucibleHorn.cs](../../RotationSolver/Rotations/Limited/Beastmaster/BeastmasterCrucibleHorn.cs) · [BeastmasterCrucibleItems.cs](../../RotationSolver/Rotations/Limited/Beastmaster/BeastmasterCrucibleItems.cs) · [BeastmasterCrucibleRoute.cs](../../RotationSolver/Rotations/Limited/Beastmaster/BeastmasterCrucibleRoute.cs) · [BeastmasterCrucibleScore.cs](../../RotationSolver/Rotations/Limited/Beastmaster/BeastmasterCrucibleScore.cs) · [BeastmasterCrucibleShop.cs](../../RotationSolver/Rotations/Limited/Beastmaster/BeastmasterCrucibleShop.cs) · [BeastmasterCrucibleSlots.cs](../../RotationSolver/Rotations/Limited/Beastmaster/BeastmasterCrucibleSlots.cs) · [BeastmasterCrucibleSpoils.cs](../../RotationSolver/Rotations/Limited/Beastmaster/BeastmasterCrucibleSpoils.cs) · [BeastmasterCrucibleStart.cs](../../RotationSolver/Rotations/Limited/Beastmaster/BeastmasterCrucibleStart.cs) · [BeastmasterCrucibleTeam.cs](../../RotationSolver/Rotations/Limited/Beastmaster/BeastmasterCrucibleTeam.cs) · [BeastmasterCrucibleTreasure.cs](../../RotationSolver/Rotations/Limited/Beastmaster/BeastmasterCrucibleTreasure.cs) · [BeastmasterFamiliars.cs](../../RotationSolver/Rotations/Limited/Beastmaster/BeastmasterFamiliars.cs) · [BeastmasterRotation.Chains.cs](../../RotationSolver/Rotations/Limited/Beastmaster/BeastmasterRotation.Chains.cs) · [BeastmasterRotation.cs](../../RotationSolver/Rotations/Limited/Beastmaster/BeastmasterRotation.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| ActiveBattlehorn | = Gauge-\>ActiveBattlehorn | abgeleitet |
| ActivePet | = DataCenter.ActivePet | abgeleitet |
| ActsInFinalFight(ushort, bool) | True when a piece counts as able to act in the final fight: gear while worn, an item that heals, protects, cures a familiar or raises HP, or a tome that turns the damage to another kind. | beschrieben |
| AddLaggers(uint, List\<TeamCandidate\>, int, List\<TeamCandidate\>, HashSet\<BeastmasterPet\>, KinNeeds, Dictionary\<uint, int\>, int, int, TeamHealth, Dictionary\<BeastmasterPet, bool\>) | K7 (Z27, Z28, A1060): Safe win's familiars that still level - below the level limit, of known rank, the lowest first - each into a place behind \`fixedPlaces\`, from the last, kept only while the team stays measured not endangered; the size … | 1× bestätigt |
| AgainstAilments(InstanceContentCrucibleOfTheUnbroken\*, IBattleChara, bool, out uint, out string) | 8: the serum that names a status of the fight not yet covered in it (HarmsOf: also those that only cost safety, A1011: Guttler's Thunderbolt paralysed him with the Antiparalysis Soul Serum held, as Paralysis locks nothing for good) -, else … | 1× bestätigt |
| AgainstElement(InstanceContentCrucibleOfTheUnbroken\*, IBattleChara, out string) | 9: the elements of the casts in progress aimed at him, and with an area hit reaching him of all casts in progress; the absorber of such an element with the highest chance, while its status does not stand on him. | 1× bestätigt |
| AheadSpared(CrucibleItem, HashSet\<uint\>?, float, (string Status, float Taken, int Max)?) | A676: the load a damage item spares in the best fight ahead - the fight's learned load times the share of its kinds' HP (the most seen on each) the item takes, all kinds for an item with a radius, the best one for a single target; null … | 1× bestätigt |
| AheadWorth(CrucibleItem, HashSet\<uint\>?, float) | A664: what a damage item could bring in the best fight still ahead (the final one included) - its potency times each enemy kind the sheet lists for that fight, one plus the weakness bonus where its element is the kind's weakness; an item … | 1× bestätigt |
| AnnouncedHitThreatens(IBattleChara, float) | A704 (K15): whether the hit announced on him, or the area hit reaching him, would take him below \`line\` by its measured size - an aimed one by the table of aimed hits, an area one by its announced share; one of unknown size counts, the … | 1× bestätigt |
| AnyBattlehornReady | = FirstBattleHornReady \|\| SecondBattleHornReady \|\| ThirdBattleHornReady | abgeleitet |
| AssignBattlehorns(BeastmasterPet, BeastmasterPet, BeastmasterPet) | B5 of concept 01: puts first, second and third on the three horns with the Bestiary's server command - taken out of combat only. BattlehornAssignmentPending then judges whether the server took it. | 1× bestätigt |
| AteAlready(List\<CrucibleFeed\>, string) | True when the list of eaten feeds already contains one with exactly this name. | beschrieben |
| AttackTypeAt(IBattleChara) | The attack type (Action.AttackType row) of a cast aimed at the character, 0 when none is seen. | 1× bestätigt |
| AutoPotionValue(CrucibleItem, List\<CrucibleGear\>, List\<ushort\>, float, float) | Returns what an Auto-potion item is worth as a share of your HP, with its duration and the chance that the effect expires at each restore: of what you can still heal, the part below its line, for the share of the heaviest fight it lasts … | beschrieben |
| AwayStatus | = ActionManager.Instance() is var manager && manager != null ? manager-\>GetActionStatus(ActionType.PetAction, AwayCommand) : uint.MaxValue | abgeleitet |
| AxeTPNeed | The least TP an axe spends, from its cost in the action sheet (Avalanche Axe). | 1× bestätigt |
| BattlehornAssignmentPending | Whether an assignment of AssignBattlehorns still waits for the slots: while it does, no horn is called, so a call never brings the familiar the horn held before. | 1× bestätigt |
| BeastModeOf(BeastmasterKinType) | The action Beast Mode becomes for a kin's Kinship (Borrow's effect text). | 1× bestätigt |
| BelowLimit(List\<TeamCandidate\>, int, int) | K7 (A822): the familiars of known rank below the level limit. | 1× bestätigt |
| BestFeed(BeastmasterPet, List\<(int Row, ushort Item, int Price)\>, HashSet\<int\>, List\<CrucibleFeed\>, FeedContext, bool) | K14: of the offers not yet taken that suit \<paramref name="pet"/\> and do not harm it, the one that keeps it longest on top of its feed - or, with \<paramref name="damageOnly"/\>, one that adds no HP but counted damage; at a tie more damage … | 1× bestätigt |
| BestHeal(InstanceContentCrucibleOfTheUnbroken\*, float, float, bool, bool) | The healing item that lifts the player to the line with the least, a potion before ash at the same heal; while none does, the largest. | 1× bestätigt |
| BestiaryOpen | Whether the Bestiary is open: the player may be setting the horns himself. | 1× bestätigt |
| Better((float Left, float Effective), (float Left, float Effective)) | Step 3 compares two values: more HP left after the stretch, at a tie more effective HP. | **verlässlich** |
| BlockFactor(float) | A1016: the factor block strength strength puts on the damage taken - a block (share b of the hits) takes k × (1 + strength) of a hit instead of k, with b and k measured (CrucibleBoard). | 1× bestätigt |
| BMPet | = DataCenter.BMPet | abgeleitet |
| BMPetAffinity | = DataCenter.BMPetAffinity | abgeleitet |
| BMPetKinType | = DataCenter.BMPetKinType | abgeleitet |
| BoardLoad(List\<CrucibleGear\>, uint, out HashSet\<uint\>) | Returns the load the gear is weighed against: the measured fights taken back to no gear, or before the first a full HP bar split by the enemies' sheet strength against intelligence (every Crucible fight while the board is unknown). | beschrieben |
| BonusWords(CrucibleBoard.ScoreBonus) | A bonus of the score, as the client names it. | 1× bestätigt |
| BorrowReady | = ActionManager.Instance()-\>GetActionStatus(ActionType.Action, (uint)ActionID.BorrowPvE) == 0 | abgeleitet |
| BuffReaches(in CrucibleItem, IBattleChara, out string) | A1232 (concept 21, K8 "Stärkung nur, wo sie wirkt"): a buff that runs out goes once its effect meets something - one that raises evasion while an enemy attacks the player or a hit on him is announced, every other while he can strike. | 1× bestätigt |
| BuildFamiliarRows() | B1: XBMPet leads to the familiar's Pet row through a column Lumina leaves unnamed. | 1× bestätigt |
| BuyNext(AtkUnitBase\*, List\<ReaderXBMContentsItemShop.StockEntry\>, List\<int\>) | Takes the next step of the requested purchases: confirms the last one or stops when it did not go through, drops rows no longer recommended, stops when something must be sold first, else sends the buy click for one row. | beschrieben |
| CanStartCrucibleBoard(out Phrase) | K7: whether RSR's "Start" can start the board now - the board choice open, ready, and holding a visible, enabled button with the measured start event. why says what is missing otherwise. | 1× bestätigt |
| CapturableFamiliar(IBattleChara?) | The familiar target can become (A1): its base row marked capturable - 5 in the unnamed column 10 of BNpcBase, as WrathCombo reads it - and its model that of a familiar's look. None for any other target. | 1× bestätigt |
| CaptureAimed(IBattleChara) | A2: the rotation chose Capture on target. | 1× bestätigt |
| CaptureDue(IBattleChara) | A1 and A2 of concept 01 ("Was gilt beim Anfreunden", A487, A525): target can become a familiar the player has not got, is not marked by the player, not above his level, the game would take Capture on it - and waiting for the next … | 1× bestätigt |
| CaptureLanding | How long the mark of Capture takes from pressing it to arriving on the enemy: last measured in this session, or the delay the recordings showed before the first measurement (A2, A523). | 1× bestätigt |
| CaptureNow(IBattleChara, out string) | A2 of concept 01 (A525, A527: sure enough that there is always time left): whether waiting for the next weaponskill could let target fall before that Capture's mark arrives. | 1× bestätigt |
| CapturePressedWithinGcd() | Whether the GCD now running began with Capture - its effect came after the press, so no later than the GCD began - so the time since that GCD began is the time since its press. The newest record comes first. | 1× bestätigt |
| Carries(float, float?) | K10 (A661): whether the player's HP after a rest (a share, above 1 when the rest would fill more than he misses) carry the way ahead - above its load, or full where that is unknown or a full bar or more. | 1× bestätigt |
| Carries(List\<CrucibleGear\>, string) | A668: whether gear holds a piece of the English name an item's text names after "When carrying" ("crimson ribbon"). | 1× bestätigt |
| CarriesLosses(uint, List\<TeamCandidate\>, int, TeamHealth, out List\<uint\>) | K7 (A703, A729): whether the first \`n\` of \`picks\` carry every use of a familiar measured on this board - with a team as strong as they are, or weaker - with the one of fewest HP in reserve; null while no run on the board measured them. | 1× bestätigt |
| CarriesToFinal(bool, out float, out float?) | Returns whether the player's HP now, with withHeldHealing plus the healing items held, exceed what the heaviest way to the final fight demands without a rest or his own healing, plus his potion line. | beschrieben |
| ChainCount | = Gauge-\>ChainCount | abgeleitet |
| ChooseCrucibleGoal(ICustomRotation, CrucibleGoal) | K7 (A804): sets the goal of a Crucible run in rotation's setting, as the settings window would; false when the rotation has no such setting. | 1× bestätigt |
| ChooseTeam(List\<TeamCandidate\>, int, Dictionary\<uint, int\>, KinNeeds, List\<BeastmasterPet\>, out int, int, int, HashSet\<BeastmasterPet\>?, TeamHealth?) | Picks familiars one by one into a team, removing them from the candidates: first enough that heal or protect, then the kins needed, then by weakness coverage, or by lowest or highest rank. | beschrieben |
| ClearRouteHint() | Empties the route recommendation of the Crucible map with its reason and its basis. | beschrieben |
| ClientItemName(ushort, string) | An item's name as the game shows it, in the client's language (A656); the English name where the sheet has none. | 1× bestätigt |
| CostOf(ActionID) | = Service.GetSheet\<Lumina.Excel.Sheets.Action\>()?.GetRowOrDefault((uint)action) is { } row ? row.PrimaryCostValue : 0 | abgeleitet |
| CountIn(string) | A count as the shop writes it, in the grouping of the client's language - "1.421" in German, "1,421" in English: the digits of the first number, whatever stands between its groups of three (A657). | 1× bestätigt |
| CoversPoison(List\<CrucibleGear\>, List\<ushort\>) | True when a worn piece of gear or a held resistance item protects against poison. | beschrieben |
| CrucibleFeedTable | = \_crucibleFeed ??= ReadCrucibleFeed() | abgeleitet |
| CrucibleGearTable | = \_crucibleGear ??= ReadCrucibleGear() | abgeleitet |
| CrucibleInventory() | The board's director, where the run's items are held; null off a board. | 1× bestätigt |
| CrucibleItems | = \_crucibleItems ??= ReadCrucibleItems() | abgeleitet |
| CrucibleTeamNow() | The team as the screen lists it now. | 1× bestätigt |
| CrucibleTeamRequestRunning | K7 (A821): whether a requested team is still being set, one toggle at a time. | 1× bestätigt |
| CrucibleTeamScreenOpen(out uint) | Whether the Crucible's team screen is open: the pet-party agent active, not in the horn screen, with a board in ContentId (Daedalus 74659a6, CrucibleRosterLoader), and not on a board - the team is fixed for the run, and there the same … | 1× bestätigt |
| CureThatHeals(InstanceContentCrucibleOfTheUnbroken\*, IBattleChara, float, float, out string) | K8, rule 2 (A1234): the cure for an ailment on the player heals only while the ailment stands - below the line it goes before a healing item, which still heals later, where it lifts to the line or none is held. | 1× bestätigt |
| CurrentAffinity | = (BeastmasterAffinity)(byte)Gauge-\>CurrentAffinity | abgeleitet |
| CurrentPet | The pet currently active, derived from which Battlehorn slot ( ActiveBattlehorn) is selected and the pet assigned to that slot in CurrentPets. | 1× bestätigt |
| CurrentPetAffinity() | The affinity of the pet on the active Battlehorn, i.e. the Heart status its Trick will grant. | 1× bestätigt |
| CurrentPets | = ActionManager.Instance()-\>BeastmasterPets | abgeleitet |
| DamageItem(InstanceContentCrucibleOfTheUnbroken\*, bool, uint?, out int, out IBattleChara?, out string) | Chooses the damage item for the player's target: the one that spares the most load, else the most potency. | beschrieben |
| DamageTakenElements(string, out bool) | The elements whose "damage taken" the text lowers, a bit per Aspect; \`general\` when it lowers it without naming one. | 1× bestätigt |
| DescribeResting(Span\<AgentXBMPetParty.PartyEntry\>, List\<int\>, Span\<uint\>, Span\<uint\>) | Lists the familiars at the given team positions with current and maximum HP, comma-separated, for the campsite texts. | beschrieben |
| DisplayBaseStatus() | Draws horns, familiar, TP, instincts, combo and kinship state, and the familiar's HP as ImGui text. | **verlässlich** |
| EffectBasis(CrucibleGear) | Returns the shop's line on what a piece's effects rest on: the measured rates and shares behind block strength, absorption, statuses granted on events, TP, rapid recast, critical hit power and movement. | beschrieben |
| EffectiveHealth(BeastmasterPet, uint) | K11 (A585): a familiar's HP - what it last left a fight with while the agent has not taken that fight over (it still shows what it showed then), else the agent's. | 1× bestätigt |
| ElementsOf(FamiliarProfile) | The weaknesses (XBMElement rows) the Trick, the Tempered Release and the auto-attack of profile hit (A586: the auto-attack carries a large part of a familiar's damage). | 1× bestätigt |
| ElementWords(uint) | A weakness of the Crucible, as the client names it. | 1× bestätigt |
| EndHealArrival | A1226: the share of the end window's heals since RSR loaded that arrived before the fight ended, over those used plus one - an unseen late one, so that a single arrival does not stake a bonus; null before the first is told. | 1× bestätigt |
| EndHealOutweighsBonus(IBattleChara, float, float, out float) | A1226 (concept 21, "Gegen einen erhaltenen Gegenstandsbonus"): whether the healing held, used now in the final fight's end window, is worth more than the item bonuses its use costs - the arrival measured since RSR loaded times the points … | 1× bestätigt |
| EndHealPays(float, out float) | A1226, A1227: points a heal of the final fight's end window brings, as they count against the item bonuses its use costs - times the arrival measured (worth, 0 while unmeasured); whether they outweigh them. | 1× bestätigt |
| EnemiesFighting() | The living enemies fighting you, your party or your familiar now - not those another player fights beside you in the open world. | 1× bestätigt |
| EnemiesWaitingAround(IBattleChara, float) | The enemies not fighting yet within radius of center, it among them - what an area of that radius around it would reach, counted as TrickValue counts the enemies of a fight. | 1× bestätigt |
| EnemyAttacks(IBattleChara) | True when a living enemy in combat has the given character as its target. | beschrieben |
| EnemyHpNow() | A676: the enemy HP the fight in progress stands on - the enemies fighting at their HP, and each kind of its sheet still to come at the most HP RSR saw it with; null when such a kind was never seen. | 1× bestätigt |
| EnglishItemName(ushort) | An item's English name from RSR's tables, or its row. | 1× bestätigt |
| EventCover(List\<CrucibleGear\>, bool) | Returns the expected share of the heaviest fight's damage a set of gear prevents or heals back on events: an element absorbed, and statuses granted on a block, hit, critical hit, kill or combo. | beschrieben |
| ExpectedSpoils() | A1252: what one fight's spoils are expected to bring - the own mean, held against the start values. | 1× bestätigt |
| FallenFamiliars() | A1019: the familiars of the team that are down - fallen in a use of this run, or shown by the team agent with 0 HP (it takes a fight's losses over only with the next fight, so the fall seen is the first source) -, those of the final … | 1× bestätigt |
| FallPoints(uint, int) | Z29 (A1062): the points the familiars' falls leave - No Beast Left Behind with none, Willing Sacrifice III, II and I with one, two and three (XBMScoreBonus rows 3 down to 0), none past that. | 1× bestätigt |
| Familiar | Returns the player's own summoned familiar from the pet slot or, failing that, the object table; null when none is out. | beschrieben |
| FamiliarAttackersTogether(IBattleChara) | K9 "Messung" (concept 21, A1218): what the familiar's attackers take together within a GCD when their hits land at once; under Cover the enemies attacking you hit it as well. | 1× bestätigt |
| FamiliarCatalogState | How the familiar catalog was built, for the trace. | 1× bestätigt |
| FamiliarCure(InstanceContentCrucibleOfTheUnbroken\*, IBattleChara, out string) | 10: the item that cures the ailment the familiar carries, by the English name of its status. | 1× bestätigt |
| FamiliarHasHp(IBattleChara?) | = familiar != null && !familiar.IsDead && familiar.MaxHp \> 0 | abgeleitet |
| FamiliarListLoaded | Whether the game has loaded the list of the player's familiars ( FamiliarUnlocked). | 1× bestätigt |
| FamiliarName(BeastmasterPet) | A familiar's name as the familiar window shows it, in the client's language; the English name before that. | 1× bestätigt |
| FamiliarOf(BeastmasterPet) | Returns what the familiar's Trick, Release and Borrow do at the player's synced level, cached until that level changes; null for None or a familiar missing from the game data. | beschrieben |
| FamiliarTPAtLastUse | = Gauge-\>PetTPAtLastUse | abgeleitet |
| FamiliarUnlocked(BeastmasterPet) | Whether the player has pet already, as the game's familiar list says; null while the game has not loaded that list. | 1× bestätigt |
| FeedAtRest(ReadOnlySpan\<ushort\>) | K10 Campsite (A669): what the feed ids means for a rest - whether it outlasts the rest (Lily Simular), whether the rest fills the eater's HP (Lassi Simular), and the factors of its maximum HP and of the damage it takes. | 1× bestätigt |
| FeedEffect(float, float, BeastmasterPet, FeedContext) | K14: what a feed gives a familiar with these HP. | 1× bestätigt |
| FeedFactors(BeastmasterPet) | K6, K14 (A662): what the feed pet carries in this run makes of it - its damage as a factor (1 + each feed's gain in pace, A830: damage dealt, haste, critical hit rate) and the damage it takes as one (1 - each Damage Taken), multiplied over … | 1× bestätigt |
| FeedGain(CrucibleFeed) | K13 "Tempo" (A830): how much faster a feed makes its eater deal damage - damage dealt, its physical and magic parts on the familiars' measured shares, critical hit rate on what a critical hit adds, haste on its actions and auto-attacks … | 1× bestätigt |
| FeedOrder() | K14: the familiars of the final fight's plan, healers and protectors first. | 1× bestätigt |
| FeedSlotsSeen | K14 (A662): counted up at each change of the feed slots read, for whoever weighs the feed. | 1× bestätigt |
| FeedSlotWords(bool, FeedSlots, int) | K14: the feed slot a feed goes into. | 1× bestätigt |
| FeedTargetText(ushort) | Returns the text for whom a feed goes to: the healer or protector it gains most for, another familiar only where none of them gains, then the one whose damage it raises most; or why it goes to none. | beschrieben |
| FieldName(CrucibleRoute.Node) | Returns the localized name of a board space; for a random space also the kinds it may turn into, separated by slashes. | beschrieben |
| FieldName(Space) | Returns the localized name of a kind of board space, or the enum name in lower case for a kind without one. | beschrieben |
| FighterStep(uint, List\<TeamCandidate\>, int, List\<TeamCandidate\>) | Z29 (A1062): the familiars of \`picks\` the horn choice sends in (K6) - none of them, then all -, and their rank step, as the danger check counts them (TeamEndangered, CarriesLosses). | 1× bestätigt |
| FightStrength(TeamCandidate, int, int, TeamHealth) | K7 (A807): what a familiar adds on the horns - its HP at the rank it fights with, which the danger turns on (at one rank vitality spans 130 to 197 among familiars), or that rank while the screen shows no HP per vitality; none below the … | 1× bestätigt |
| FinalFightEnding(InstanceContentCrucibleOfTheUnbroken\*, out int) | A665: in the final fight, whether it could end before every item held had its GCD - by the time until the last enemy fighting falls, else the corrected time to kill of the enemy with the most HP fighting, the one it ends with; not while … | **verlässlich** |
| FinalFightEndsNow | K15 (A695): the final fight's last enemy falls before the next GCD by the time-to-kill forecast - what the score counts at the end is decided now. | 1× bestätigt |
| FinalFightEndsWithin(int) | K15 (A908): the final fight ends within as many GCDs as healing items are held, plus one for the item to land - the window in which the spare healing fills him up for the score. | 1× bestätigt |
| FinalHealerShare(AgentXBMPetParty\*, out float, out float) | The final fight's healer with the least share of HP among the selected familiars, and its largest loss a use as a share of its HP (A663); 1 and 0 without a final healer. | 1× bestätigt |
| FinalRole(BeastmasterPet) | K14: what a familiar does in the final fight. | 1× bestätigt |
| FindBoardStart(AtkUnitBase\*) | The board choice's button that carries the measured start event, when it is visible and enabled; its event list is read, not its text or place, which the trace does not give. | 1× bestätigt |
| FinisherReady | True when the finisher trait is known, both TP gauges hold what Brutal Rage costs, both Rally cooldowns are ready and at least two Mastered and one Natural Instinct stacks are banked. | beschrieben |
| FirstBattleHornReady | = ActionManager.Instance()-\>GetActionStatus(ActionType.Action, (uint)ActionID.FirstBattlehornPvE) == 0 | abgeleitet |
| FirstOf(InstanceContentCrucibleOfTheUnbroken\*, CrucibleItemKind) | Returns the first Crucible inventory slot whose item can be used as the given kind, -1 when none can. Skips slots the game refused and items that would inflict a status the worn gear does not resist. | beschrieben |
| FleeShare(CrucibleProc) | A1222 (concept 21, "Guerrilla Tactics nach einer Flucht"): the share of the fights a status granted on fleeing stands in, one stack. | 1× bestätigt |
| FleeStatusStands() | A1222: whether a status the gear grants on fleeing stands on you - it changes what the pieces granting it weigh. | 1× bestätigt |
| Fold(List\<CrucibleGear\>, bool) | A830: the factors of a set of gear, the team's pace in them. | 1× bestätigt |
| FollowCampsite(bool) | Clicks toward the campsite pick, one at a time: as many familiars as gain most while your HP after the rest carry the way to the next campsite; those the final fight needs first, then most gain, then least HP; fed ones only where it pays. | beschrieben |
| FollowCrucible() | Follows the Crucible every frame (stage 1, A548). | 1× bestätigt |
| FollowCrucibleRoute(bool) | Follows the run on the board every frame - the campsite, shop or treasure window that opens places it, a fight that ends finishes its space - and, when hint, computes the hint for the next fork once the space is done. | 1× bestätigt |
| FollowCrucibleShop(bool) | Runs every frame for the Crucible shop window: keeps the purchase recommendation current and carries on a requested purchase or sale one step at a time, waiting while the game asks for confirmation. | beschrieben |
| FollowCrucibleSpoils(bool) | K17: every frame with the spoils open, the recommendation (when recommend). | 1× bestätigt |
| FollowCrucibleStart() | Follows a start RSR pressed: presses Commence once the duty confirmation shows and ends the start when the territory changes or the board choice shows again. | beschrieben |
| FollowCrucibleTreasure(bool) | K13: every frame with the treasure open - the recommendation (when recommend), and the pick asked for with the window's button. With a Thief's Knife the window stays open for a second pick; the offer RSR took is left out. | 1× bestätigt |
| FollowFeeding(AgentXBMPetParty\*, AtkUnitBase\*, bool) | K14 (A631): while a familiar is to be fed, the one the feed is meant for - the familiar of the final fight's plan the feed suits best (BeastmasterCrucibleShop) - shown, never clicked. | 1× bestätigt |
| FollowRemedy(IBattleChara) | The self-correction of 8: a dangerous status of the fight that comes on the player under Auto-remedy and stands for longer than a GCD is one the kit does not cure. | 1× bestätigt |
| FollowReraise() | K8 step 3: Reraise is assumed to stand until a fall, since its text names no duration. | 1× bestätigt |
| FollowRun() | Clears the lists of fallen, refused and kept-back familiars once the Crucible run has changed. | beschrieben |
| FollowScore(InstanceContentCrucibleOfTheUnbroken\*) | K15: follows the run's inventory; called every frame the board's director is read. | 1× bestätigt |
| FollowSecondCapture(IBattleChara, CaptureWatch) | Follows a second Capture on a marked enemy: when it was pressed, and whether the mark ran from the full time again. | 1× bestätigt |
| FollowTeamRequest(CrucibleGoal) | Runs every frame for the Crucible team screen: refreshes the recommendation while it is open and carries out a requested team by toggling one familiar at a time. Skips familiars the game refuses and stops when the screen closes. | **verlässlich** |
| Gambits() | Returns the score bonuses for a team of a single kin, with kin, sheet row and name; read once from the English score bonus sheet and empty when it is missing. | beschrieben |
| GambitTeam(List\<TeamCandidate\>, int, Dictionary\<uint, int\>, KinNeeds, List\<BeastmasterPet\>, uint, List\<TeamCandidate\>, int, TeamHealth, TeamSizing) | K7 (A699): the team of one kin that hits every weakness of the board the mixed team hits, holds as many that heal or protect as the mixed one needs before a boss and its interrupter, under the same size rule - the one with the most points … | 1× bestätigt |
| Gauge | The gauge as ClientStructs lays it out (A621): the field offsets come from the FFXIVClientStructs that Dalamud ships, so a patch that moves them is followed with Dalamud's update instead of reading the wrong bytes until RSR is rebuilt. | 1× bestätigt |
| GaugeFullTP | A full gauge: the TP the finishers spend (Brutal Rage, "TP Gauge Cost: 250"), where the axes reach their highest potency (1,000) and Trick its (1,250) - a refill beyond it is lost. | 1× bestätigt |
| GearIdOf(CrucibleGear) | The row of a piece of gear in XBMItem; 0 when the table does not hold it. | 1× bestätigt |
| GearPrice(CrucibleGear, float?) | What a piece of gear costs while worn, behind the reason to take it. | 1× bestätigt |
| GearResistsAilment(CrucibleGear, string) | True when the gear piece makes immune to the ailment; the names match when either contains the other, case ignored. | beschrieben |
| GetPetName(byte) | Returns the enum name of the familiar with this number, not its in-game name; an empty string for 0. | beschrieben |
| GoalWords(CrucibleGoal) | Returns the localized name of the Crucible goal; anything but Level and Score reads as Safe win. | beschrieben |
| GrantsHeld(List\<ushort\>, string) | A668: whether an item held grants the status \<paramref name="status"/\> (Spirit of the Breathtaker). | 1× bestätigt |
| HasAshKinship | = StatusHelper.PlayerHasStatus(true, StatusID.AshKinship) | abgeleitet |
| HasAshKinship2 | = StatusHelper.PlayerHasStatus(true, StatusID.AshKinship\_4651) | abgeleitet |
| HasAstralAscendancy | = StatusHelper.PlayerHasStatus(true, StatusID.AstralAscendancy) | abgeleitet |
| HasBeastKinship | = StatusHelper.PlayerHasStatus(true, StatusID.BeastKinship) | abgeleitet |
| HasBeastKinship2 | = StatusHelper.PlayerHasStatus(true, StatusID.BeastKinship\_4644) | abgeleitet |
| HasBeastskin | = StatusHelper.PlayerHasStatus(true, StatusID.Beastskin) | abgeleitet |
| HasCapturingInterest | = StatusHelper.PlayerHasStatus(true, StatusID.CapturingInterest) | abgeleitet |
| HasCloudKinship | = StatusHelper.PlayerHasStatus(true, StatusID.CloudKinship) | abgeleitet |
| HasCloudKinship2 | = StatusHelper.PlayerHasStatus(true, StatusID.CloudKinship\_4646) | abgeleitet |
| HasDurantHeart | = StatusHelper.PlayerHasStatus(false, StatusID.DurantHeart) | abgeleitet |
| HasEldritchHeart | = StatusHelper.PlayerHasStatus(false, StatusID.EldritchHeart) | abgeleitet |
| HasInterestCaptured | = StatusHelper.PlayerHasStatus(true, StatusID.InterestCaptured) | abgeleitet |
| HasLingeringVantage | = StatusHelper.PlayerHasStatus(true, StatusID.LingeringVantage) | abgeleitet |
| HasMoonstalker | = StatusHelper.PlayerHasStatus(false, StatusID.Moonstalker) | abgeleitet |
| HasOneWithNature | = StatusHelper.PlayerHasStatus(true, StatusID.OneWithNature) | abgeleitet |
| HasRampantHeart | = StatusHelper.PlayerHasStatus(false, StatusID.RampantHeart) | abgeleitet |
| HasScaleKinship | = StatusHelper.PlayerHasStatus(true, StatusID.ScaleKinship) | abgeleitet |
| HasScaleKinship2 | = StatusHelper.PlayerHasStatus(true, StatusID.ScaleKinship\_4649) | abgeleitet |
| HasScaleskin | = StatusHelper.PlayerHasStatus(true, StatusID.Scaleskin) | abgeleitet |
| HasSeedKinship | = StatusHelper.PlayerHasStatus(true, StatusID.SeedKinship) | abgeleitet |
| HasSeedKinship2 | = StatusHelper.PlayerHasStatus(true, StatusID.SeedKinship\_4647) | abgeleitet |
| HasSeedsSown | = StatusHelper.PlayerHasStatus(true, StatusID.SeedsSown) | abgeleitet |
| HasSoulKinship | = StatusHelper.PlayerHasStatus(true, StatusID.SoulKinship) | abgeleitet |
| HasSoulKinship2 | = StatusHelper.PlayerHasStatus(true, StatusID.SoulKinship\_4650) | abgeleitet |
| HasStatusId(IBattleChara, uint) | True when the character carries the status with this id, whoever applied it. | beschrieben |
| HasSunstrider | = StatusHelper.PlayerHasStatus(false, StatusID.Sunstrider) | abgeleitet |
| HasUmbralAscendancy | = StatusHelper.PlayerHasStatus(true, StatusID.UmbralAscendancy) | abgeleitet |
| HasVileKinship | = StatusHelper.PlayerHasStatus(true, StatusID.VileKinship) | abgeleitet |
| HasVileKinship2 | = StatusHelper.PlayerHasStatus(true, StatusID.VileKinship\_4645) | abgeleitet |
| HasVileskin | = StatusHelper.PlayerHasStatus(true, StatusID.Vileskin) | abgeleitet |
| HasVolantHeart | = StatusHelper.PlayerHasStatus(false, StatusID.VolantHeart) | abgeleitet |
| HasWaveKinship | = StatusHelper.PlayerHasStatus(true, StatusID.WaveKinship) | abgeleitet |
| HasWaveKinship2 | = StatusHelper.PlayerHasStatus(true, StatusID.WaveKinship\_4648) | abgeleitet |
| HasWaveringHeart | = StatusHelper.PlayerHasStatus(false, StatusID.WaveringHeart) | abgeleitet |
| HealerHoldsUse(float, float, bool) | A716: whether the weakest final healer comes to the final fight with a use - its share of HP above its largest loss a use, or, with fullCounts, full: where nothing the choice at hand brings lifts it above full HP (a way, a rest), it does … | 1× bestätigt |
| HealingHeldShare() | The healing items held for the player, as a share of his HP (K8's reading of their effect text). | 1× bestätigt |
| HealItemsHeld(InstanceContentCrucibleOfTheUnbroken\*) | A577: the healing items held, any of them - the last one stays for the player. | 1× bestätigt |
| HealShareOf(CrucibleItem, List\<CrucibleGear\>?) | Returns the share of HP an item restores: a healing item's, the Beast Tonic's own share where the gear wards off the status it lays, or that of an item that heals while a piece of beast gear is carried, by the gear worn or the gear passed … | beschrieben |
| HeartOf(string) | The heart of the affinity a tooltip states ("Instinctual Affinity: Eldritch"), 0 for none (K1, concept 01, A487). | 1× bestätigt |
| HeaviestMeasuredOfBoard() | A799: the heaviest net loss and dip measured among the fights of the board the run is on, but its final fight. | 1× bestätigt |
| HeldCount(InstanceContentCrucibleOfTheUnbroken\*, CrucibleItemKind) | How many items of kind are held in slots the game has not refused. | 1× bestätigt |
| HeldCount(ushort, bool, ReaderXBMContentsItemShop) | A1027: how many of a piece are held - an item in the board's inventory, gear in the shop's list. | 1× bestätigt |
| HeldWorth(ushort, List\<ushort\>, List\<CrucibleGear\>, ShopLoad) | A1009: what id brings on the scale of the treasure against everything else held. | 1× bestätigt |
| HitAnnouncedOn(IBattleChara) | A known tankbuster aimed at the character (list, learned table, marker, BossModReborn naming it), or a measured aimed cast at it that calls for a defence (A540) - for him (rule 6) and for the familiar (rule 7). | 1× bestätigt |
| HitsEnemyThatCame(FamiliarProfile) | K2 (A548): profile hits the weakness of an enemy here now that was not there when the fight began. | 1× bestätigt |
| HitsOf(string) | How often an action strikes as its tooltip words it ("a sixfold slashing physical attack"), 1 when it says nothing. | 1× bestätigt |
| HitsOnlyEnemiesToCome(FamiliarProfile) | K2 (A548): profile hits the weakness of an enemy of this fight that was not there when it began and is not there yet, and the weakness of none that is here. | 1× bestätigt |
| HoarderBonusAtStake | K15 (A695): whether a use of an item would cost "Sammelleidenschaft" (Habitual Hoarder, XBMScoreBonus row 16): the board grants it and every slot of the inventory is filled. Unlike the no-item bonus it comes back once ten are held again. | 1× bestätigt |
| Holds(TeamCandidate, TeamRole) | K7 (A807, A971): whether \`candidate\` can take a place holding \`role\` - a kin role only with the same kin. | 1× bestätigt |
| HoldsKind(List\<ushort\>, CrucibleItemKind) | True when any of the held items is of the given kind. | beschrieben |
| HornReady(HornOrder) | Whether horn can be used now, as the game answers it. | 1× bestätigt |
| HornRecastRemaining(HornOrder) | Returns the seconds until a horn's running recast ends; float.MaxValue while none runs, so also for a horn that is ready now or held back by its level or its familiar being out. | beschrieben |
| HornsAsAssigned | Whether the horns hold what RSR assigned last (B5): a change it did not send is the player's. | 1× bestätigt |
| HornSlot(HornOrder) | Where horn sits in CurrentPets. | 1× bestätigt |
| InReach(CrucibleItem, IBattleChara, IBattleChara) | Whether hostile stands within the reach of item thrown at target: its radius from the target plus the hostile's size. | 1× bestätigt |
| InstinctualAxeAfter(BeastmasterAffinity) | The Instinctual axe that consumes the Heart granted by affinity, i.e. the axe that should follow a Trick from a pet of that affinity. ActionID.None for an unknown affinity. | 1× bestätigt |
| InstinctualComboState | = (BeastmasterAffinity)Gauge-\>InstinctualComboState | abgeleitet |
| IsCoveredByFamiliar | = StatusHelper.PlayerHasStatus(false, StatusID.Covered\_2413) | abgeleitet |
| IsFamiliarTanking(IBattleChara?) | True when the player is under the familiar's Cover or any hostile has the familiar as its target; false for null. | beschrieben |
| IsInCrucible | = DataCenter.IsInCrucible | abgeleitet |
| IsinFirstBoard | = DataCenter.IsinFirstBoard | abgeleitet |
| IsinFirstMasterBoard | = DataCenter.IsinFirstMasterBoard | abgeleitet |
| IsinSecondBoard | = DataCenter.IsinSecondBoard | abgeleitet |
| IsinSecondMasterBoard | = DataCenter.IsinSecondMasterBoard | abgeleitet |
| IsinThirdBoard | = DataCenter.IsinThirdBoard | abgeleitet |
| IsOwnFamiliar(IBattleChara?, ulong) | True when the character is a pet owned by the player with the given id. | beschrieben |
| IsPetActive(BeastmasterPet) | True when the familiar is assigned to any of the player's battlehorns, whether or not it is summoned; false for None. | beschrieben |
| ItemBonusAtStake | K15 (A695): whether a use of an item now would cost a bonus of the score - "Sparsamkeit" or "Sammelleidenschaft". | 1× bestätigt |
| ItemBonusPointsAtStake | K15 (A695): the points a use of an item now costs - "Sparsamkeit" while it stands, "Sammelleidenschaft" while ten are held. | 1× bestätigt |
| ItemPotencyOfAction(uint) | K8 step 13 (A672): the potency of the damage item whose hit comes as action actionId - the action of the item's English name ("Fang of Wind", action 47011) -, 0 for any other action. | 1× bestätigt |
| ItemWords(string) | An item or a piece of gear an effect text names in English; as it stands where the text names no single one. | 1× bestätigt |
| JobGauge | The gauge at RSR's own fixed offsets, from before ClientStructs carried it. | 1× bestätigt |
| KeepsNoItemBonus(IBattleChara) | K15: whether the items that guard against no present danger - insurance, damage, healing nothing needs - stay in the inventory for an item bonus: "Sparsamkeit" still stands or "Sammelleidenschaft" is held (A695), and the player's HP carry … | 1× bestätigt |
| KeptPiece(ushort, HashSet\<uint\>) | True when a held piece is never to be dropped or sold: a second life, cover against one of the given statuses, Reraise, Sandstill, a familiar revival while one is down or spoils are still to come, and any id the tables do not know. | beschrieben |
| KinOf(BeastmasterPet) | Returns the kin of pet by the sheets (XBMPet's Classification); 0 when not known or the catalog could not be built. | beschrieben |
| KinshipBattlehorn | = Gauge-\>KinshipBattlehorn | abgeleitet |
| KinshipKinType | = (BeastmasterKinType)Gauge-\>KinshipClassification | abgeleitet |
| KinshipState | = Gauge-\>KinshipState | abgeleitet |
| KinshipStateText | = (KinshipBorrowed)Gauge-\>KinshipState | abgeleitet |
| KinWords(BeastmasterKinType) | = Phrase.Named(kin.ToString(), Loc.Name(kin)) | abgeleitet |
| LargestUseLossAhead() | The most HP a use of a familiar has cost in a fight that can still come, the final fight's included; 0 before any was measured. | 1× bestätigt |
| LastHitter(List\<TeamCandidate\>, int, Dictionary\<uint, int\>) | A1062 (review of Z28): whether the familiar at \`place\` is the only one of \`team\` that hits some weakness of the board. | 1× bestätigt |
| LastRunTeam(List\<BeastmasterPet\>) | K7 (A806): the last run's team for the turns among equals - the one the screen showed when it opened, else the one now. | 1× bestätigt |
| LastShopSales(List\<(ushort Id, bool Gear, int Price, bool ForTokens)\>, bool\[\], int) | A1061 (concept 21, "Nichts verkaufen, was eben gekauft wurde"): of the pieces not yet sold the last shop may sell without a purchase, the ones it sells and why. | 1× bestätigt |
| LastShopSells((ushort Id, bool Gear, int Price, bool ForTokens)) | True while this is the last shop before the final fight and a piece of the sale pool may go for tokens without a purchase: not where the pool keeps it from tokens, not an item while the no-item bonus stands. | beschrieben |
| LeastHealOf(string) | K13 (A669): the least an item of the kind kind heals ("beast potion": G1 to G4 Beast Potion, the G1's 10 %) - which one a rest brings is chance; 0 where no healing item of that kind is known. | 1× bestätigt |
| LevelLimit(uint) | Returns the rank Level levels up to on board: its sync rank, or the next board's recommended rank where a next board exists and that lies higher. | beschrieben |
| LevelsElsewhere(uint, List\<TeamCandidate\>) | K7 (A899: the whole roster leveled evenly for the next boards): with none below this board's level limit, the next board on which familiars of known rank stand below its limit - up to its cap they draw the full share of a run, above a cap … | 1× bestätigt |
| LevelTeam(uint, int, List\<TeamCandidate\>, Dictionary\<uint, int\>, KinNeeds, List\<BeastmasterPet\>, TeamHealth, Dictionary\<BeastmasterPet, bool\>, out Phrase, out int) | Builds the Crucible team for leveling: low-rank familiars and role holders first, stronger ones where the team would be in danger. Fills learning with those below maximum rank; returns an empty list when nobody lags behind. | beschrieben |
| LoadNow(uint) | K10 (A661): the heaviest damage battle ever dealt the player, as a share of his maximum HP with the gear worn now - the learned share without gear, times the damage he takes, over his raised maximum (his vulnerabilities by kind left out … | 1× bestätigt |
| LoadOf(List\<CrucibleGear\>, (CrucibleBoard.FightLoad Mean, CrucibleBoard.FightLoad Heaviest, bool HereOnly)?, float, float, float, bool) | Returns the measured fights taken back to the player without his gear and sets the shop's basis text; before the first measurement, or without a player, a fight counts as a full HP bar split by the board's enemies' strength against … | beschrieben |
| LowersAllDamageTaken(string) | True when the effect text lowers damage taken in general, not only that of single elements. | beschrieben |
| LowersAttackersAccuracy(FamiliarProfile) | True when profile's Tempered Release states a lower accuracy and no enemy in combat resists Blind by the sheet; outside the Crucible no resistance is known. | beschrieben |
| Majority(RunOdds) | Z29 (A1062): more than half of the runs counted. | 1× bestätigt |
| MasteredInstinct | = Gauge-\>MasteredInstinct | abgeleitet |
| MaxMasteredInstinct() | Returns the most stacks of Mastered Instinct the player can hold: 3 with the Wild Heart III trait, else 0. | beschrieben |
| MaxNaturalInstinct() | Returns the most stacks of Natural Instinct the player can hold: 3 with the Wild Heart IV trait, else 0. | beschrieben |
| MaySellHere(ushort, List\<ushort\>, bool) | A1061 (concept 21, "Nichts verkaufen, was eben gekauft wurde"): whether a held copy of id may be sold in the open shop - not while every copy held was bought in it: a piece bought and sold in one visit was the wrong purchase. | **verlässlich** |
| MeanStacks(double, double, int, double) | A1247: the mean number of stacks over a fight of length seconds, granted at a rate per second, none standing at its start. | 1× bestätigt |
| MeasuredLosses(uint, List\<TeamCandidate\>, int, TeamHealth) | K7 (A1059): the losses a team is weighed against - those the danger check reads for the familiars the horn choice sends in -, for the reason in the trace. | 1× bestätigt |
| MeasuredSize(uint, List\<TeamCandidate\>, int) | Z28 (A1062): whether a team of this size or a smaller one carried \`board\` in a run kept - won, none fallen, at this team's rank step or below. Safe win shrinks only to such a size; the losses alone extrapolate from larger teams. | 1× bestätigt |
| MedicineType | = MedicineType.Strength | abgeleitet |
| ModifyAvalancheAxePvE(ref ActionSetting) | Settings of the action AvalancheAxePvE: sets ActionCheck, StatusNeed, StatusFromSelf, StatusProvide, IsFriendly, TargetType, MPOverride. | abgeleitet |
| ModifyAxebladeBitePvE(ref ActionSetting) | Settings of the action AxebladeBitePvE: sets IsFriendly. | abgeleitet |
| ModifyBeastModePvE(ref ActionSetting) | Settings of the action BeastModePvE: sets IsFakeAction. | abgeleitet |
| ModifyBeastskinPvE(ref ActionSetting) | Settings of the action BeastskinPvE: sets ActionCheck, StatusNeed, StatusProvide, IsFriendly. | abgeleitet |
| ModifyBorrowPvE(ref ActionSetting) | Settings of the action BorrowPvE: sets ActionCheck, StatusNeed, MPOverride. | abgeleitet |
| ModifyBorrowPvE\_47238(ref ActionSetting) | Settings of the action BorrowPvE\_47238: sets ActionCheck, StatusNeed. | abgeleitet |
| ModifyBorrowPvE\_47239(ref ActionSetting) | Settings of the action BorrowPvE\_47239: sets ActionCheck, StatusNeed. | abgeleitet |
| ModifyBorrowPvE\_47240(ref ActionSetting) | Settings of the action BorrowPvE\_47240: sets ActionCheck, StatusNeed. | abgeleitet |
| ModifyBorrowPvE\_47241(ref ActionSetting) | Settings of the action BorrowPvE\_47241: sets ActionCheck, StatusNeed. | abgeleitet |
| ModifyBorrowPvE\_47242(ref ActionSetting) | Settings of the action BorrowPvE\_47242: sets ActionCheck, StatusNeed. | abgeleitet |
| ModifyBorrowPvE\_47243(ref ActionSetting) | Settings of the action BorrowPvE\_47243: sets ActionCheck, StatusNeed. | abgeleitet |
| ModifyBorrowPvE\_47244(ref ActionSetting) | Settings of the action BorrowPvE\_47244: sets ActionCheck, StatusNeed. | abgeleitet |
| ModifyBorrowPvE\_47245(ref ActionSetting) | Settings of the action BorrowPvE\_47245: sets ActionCheck, StatusNeed. | abgeleitet |
| ModifyBrutalRagePvE(ref ActionSetting) | Settings of the action BrutalRagePvE: sets SpecialType, CanTarget, ActionCheck, IsFriendly, StatusNeed, StatusFromSelf, StatusProvide, TargetType, CreateConfig. | abgeleitet |
| ModifyCalamityPvE(ref ActionSetting) | Settings of the action CalamityPvE: sets ActionCheck, IsFriendly, StatusNeed, StatusFromSelf, StatusProvide, TargetType, CreateConfig. | abgeleitet |
| ModifyCapturePvE(ref ActionSetting) | Settings of the action CapturePvE: sets StatusProvide, TargetStatusProvide, IsFriendly, CanTarget. | abgeleitet |
| ModifyChallengePvE(ref ActionSetting) | Settings of the action ChallengePvE: sets ActionCheck, IsFriendly. | abgeleitet |
| ModifyCloudSkimPvE(ref ActionSetting) | Settings of the action CloudSkimPvE: sets TargetType, SpecialType, ActionCheck, StatusNeed, IsFriendly. | abgeleitet |
| ModifyCloudSkimPvE\_45038(ref ActionSetting) | Settings of the action CloudSkimPvE\_45038: sets TargetType, SpecialType, StatusNeed, IsFriendly. | abgeleitet |
| ModifyCloudSkimPvE\_45039(ref ActionSetting) | Settings of the action CloudSkimPvE\_45039: sets TargetType, SpecialType, StatusNeed, IsFriendly. | abgeleitet |
| ModifyCloudSkimPvE\_45040(ref ActionSetting) | Settings of the action CloudSkimPvE\_45040: sets TargetType, SpecialType, StatusNeed, IsFriendly. | abgeleitet |
| ModifyCloudSkimPvE\_45041(ref ActionSetting) | Settings of the action CloudSkimPvE\_45041: sets TargetType, SpecialType, StatusNeed, IsFriendly. | abgeleitet |
| ModifyFirstBattlehornPvE(ref ActionSetting) | Settings of the action FirstBattlehornPvE: sets ActionCheck, IsFriendly, TargetType. | abgeleitet |
| ModifyGaleAxePvE(ref ActionSetting) | Settings of the action GaleAxePvE: sets ActionCheck, StatusNeed, StatusFromSelf, StatusProvide, IsFriendly, TargetType, MPOverride. | abgeleitet |
| ModifyGaugePvE(ref ActionSetting) | Settings of the action GaugePvE: changes nothing. | abgeleitet |
| ModifyHawkishTalonsPvE(ref ActionSetting) | Settings of the action HawkishTalonsPvE: sets SpecialType, CanTarget, ActionCheck, IsFriendly, StatusNeed, StatusFromSelf, StatusProvide, TargetType, CreateConfig. | abgeleitet |
| ModifyMistralAxePvE(ref ActionSetting) | Settings of the action MistralAxePvE: sets ActionCheck, StatusNeed, StatusFromSelf, StatusProvide, IsFriendly, TargetType, MPOverride. | abgeleitet |
| ModifyPartingBlowPvE(ref ActionSetting) | Settings of the action PartingBlowPvE: sets ActionCheck, IsFriendly, CreateConfig. | abgeleitet |
| ModifyQuellingWavePvE(ref ActionSetting) | Settings of the action QuellingWavePvE: sets ActionCheck, StatusNeed, RemovesBenefit, StatusFromSelf, IsFriendly, CreateConfig. | abgeleitet |
| ModifyRallyingCheerPvE(ref ActionSetting) | Settings of the action RallyingCheerPvE: sets ActionCheck, IsFriendly, TargetType. | abgeleitet |
| ModifyRallyPvE(ref ActionSetting) | Settings of the action RallyPvE: sets ActionCheck, IsFriendly, TargetType. | abgeleitet |
| ModifyRisenFallPvE(ref ActionSetting) | Settings of the action RisenFallPvE: sets ActionCheck, IsFriendly, StatusNeed, StatusFromSelf, StatusProvide, TargetType, CreateConfig. | abgeleitet |
| ModifyScaleskinPvE(ref ActionSetting) | Settings of the action ScaleskinPvE: sets ActionCheck, StatusNeed, StatusProvide, IsFriendly. | abgeleitet |
| ModifyScouringAshPvE(ref ActionSetting) | Settings of the action ScouringAshPvE: sets ActionCheck, StatusNeed, IsFriendly, TargetType. | abgeleitet |
| ModifySecondBattlehornPvE(ref ActionSetting) | Settings of the action SecondBattlehornPvE: sets ActionCheck, IsFriendly, TargetType. | abgeleitet |
| ModifySeedsowerPvE(ref ActionSetting) | Settings of the action SeedsowerPvE: sets ActionCheck, StatusNeed, TargetStatusProvide, IsFriendly. | abgeleitet |
| ModifyShieldChargePvE(ref ActionSetting) | Settings of the action ShieldChargePvE: sets SpecialType, HasOwnLeapBound, CanTarget, IsFriendly, CreateConfig. | abgeleitet |
| ModifyShieldsplitterPvE(ref ActionSetting) | Settings of the action ShieldsplitterPvE: sets IsFriendly. | abgeleitet |
| ModifySmashAxePvE(ref ActionSetting) | Settings of the action SmashAxePvE: sets IsFriendly. | abgeleitet |
| ModifySnarlPvE(ref ActionSetting) | Settings of the action SnarlPvE: sets ActionCheck, IsFriendly, TargetStatusNeed, StatusFromSelf, StatusProvide. | abgeleitet |
| ModifySoulCrushPvE(ref ActionSetting) | Settings of the action SoulCrushPvE: sets ActionCheck, StatusNeed, IsFriendly, CreateConfig. | abgeleitet |
| ModifySpinningAxePvE(ref ActionSetting) | Settings of the action SpinningAxePvE: sets ActionCheck, StatusNeed, StatusFromSelf, StatusProvide, IsFriendly, TargetType, MPOverride. | abgeleitet |
| ModifyTemperedReleasePvE(ref ActionSetting) | Settings of the action TemperedReleasePvE: sets StatusNeed, MPOverride, ActionCheck. | abgeleitet |
| ModifyTemperedReleasePvE\_47092(ref ActionSetting) | Settings of the action TemperedReleasePvE\_47092: sets StatusNeed, MPOverride, ActionCheck. | abgeleitet |
| ModifyThirdBattlehornPvE(ref ActionSetting) | Settings of the action ThirdBattlehornPvE: sets ActionCheck, IsFriendly, TargetType. | abgeleitet |
| ModifyTrickPvE(ref ActionSetting) | Settings of the action TrickPvE: sets ActionCheck, StatusFromSelf, StatusNeed. | abgeleitet |
| ModifyVileskinPvE(ref ActionSetting) | Settings of the action VileskinPvE: sets ActionCheck, StatusNeed, StatusProvide, IsFriendly. | abgeleitet |
| MoreCanCome(CrucibleItem, IBattleChara, int, out string) | A665: whether another enemy can still come into the reach of item thrown at target - one outside it that has neither hit nor cast (on its way, or standing after it appeared, as the shadow mites stand 4 to 6 s), or, while it reaches only … | 1× bestätigt |
| MostOf(InstanceContentCrucibleOfTheUnbroken\*, CrucibleItemKind) | Returns the Crucible inventory slot with the usable item of the given kind that has the highest value, the first of equals; -1 when none can be used. | beschrieben |
| MovementFactor(float) | Returns the factor a set's movement speed puts on the player's whole load: the share from enemy auto-attacks stays, the share from named actions counts 1 / (1 + speed). 1 without movement. | beschrieben |
| NamesPiece(string, string) | A1251: whether the game's question names this piece and no other - the longest of the sheet's names in it is this one. The client's names lie within one another: a potion's grade I in its grade II, a tonic in its untamed kind. | 1× bestätigt |
| NaturalInstinct | = Gauge-\>NaturalInstinct | abgeleitet |
| NeedNow(uint) | Returns a fight's net loss and deepest dip with the gear worn. | beschrieben |
| NeedsNoRestOrFeed(bool, out Phrase) | K15 (A691): whether the run needs no rest ( rest) or no feed - the player carries the heaviest way to the final fight with his HP and the healing he holds, and the weakest final healer has more than a use now (K11 holds it before it falls … | 1× bestätigt |
| NextEnemy() | The first enemy of the next fight, as far as RSR can see one: the nearest living enemy in its enemy list (in sight, within its range) that is not fighting yet. Null for none. | 1× bestätigt |
| NextFeed(List\<(int Row, ushort Item, int Price)\>, HashSet\<int\>, Dictionary\<BeastmasterPet, (int Free, List\<CrucibleFeed\> Eaten, bool Known, FeedSlots Slots)\>, FeedContext, bool) | K14 (A662): of the familiars of the final fight's plan with a free slot - its healers and protectors first, the others only where none of them gains - the one the best of the offers not yet taken suits most: the most effective HP, or with … | 1× bestätigt |
| NextInstinctualAxe | The Instinctual axe that should follow the current pet's Trick. | 1× bestätigt |
| NoFeedBonusStands | K15: whether no familiar has been fed in this run - the bonus "Heilfasten" (Starve the Fever, XBMScoreBonus row 17): no feed slot RSR read in this run is taken. | 1× bestätigt |
| NoGearBonusStands(int) | K15 (A690): whether "Mit leeren Händen" (XBMScoreBonus row 13) still stands - no beast gear acquired in this run. | 1× bestätigt |
| NoItemBonusAtStake | K15: whether no crucible item has been used in this run - the bonus "Sparsamkeit" (Economic Ethos, XBMScoreBonus row 15) still stands. A use by RSR or by hand shows as one item less in the board's inventory. | 1× bestätigt |
| NonSafetyItemsGo(IBattleChara) | K15 (A796): whether items that do not protect - damage, TP, buffs - may go: no item bonus is at stake, or the player is known not to carry the way to the final fight. | 1× bestätigt |
| NoRestBonusStands | K15: whether no rest has been taken in this run - the bonus "Schlaflose Nächte" (Sleepless Survival, XBMScoreBonus row 21). | 1× bestätigt |
| NoSpendBonusStands(int) | K15: whether no territory token has been spent in this run - the bonus "Geizhals" (Coin Clutcher, XBMScoreBonus row 19) still stands. A purchase shows as a row the open shop lists as bought. | 1× bestätigt |
| NoteChosen(List\<(int Row, ushort Item, int Price)\>, List\<CrucibleShopPick\>) | A1273: what this weighing chose to buy is not sold by it as well (MaySellHere). | 1× bestätigt |
| NoteEndHeal(bool) | A1226: counts a heal of the final fight's end window as arrived or late, and writes the quote to the trace. | 1× bestätigt |
| NoteFamiliarFell(BeastmasterPet) | A1019: pet fell in its use - counted for the rate, held until a horn revives it. | 1× bestätigt |
| NoteFeedSlots(AgentXBMPetParty\*, AtkUnitBase\*) | K14 (A657): while the familiar window shows - at a horn screen, a campsite, a feeding - each familiar's feed slots, read only where the window's rows are the team's (same count, same HP at each position, as at the campsite). | 1× bestätigt |
| NoteGearHeld(List\<ushort\>, int) | Stores the gear a window of the board shows held, with its slots, adding every piece RSR took from a treasure in this run that no window has listed yet; sets the worn block, TP, recast and critical values and ends the no-gear bonus. | beschrieben |
| NoteRestOffered() | Records that a campsite was offered in this run, which ends the no-rest score bonus, and writes it to the trace. Does nothing once the bonus is already gone. | beschrieben |
| NoteSpoilsYield(List\<ushort\>?) | Counts one fight's spoils into the stored yield and saves it, once a window, at the first read that shows a piece. Null (the window closed) clears the mark; an empty list does nothing. | beschrieben |
| OfferName(ushort) | A683: the name of an offer of the shop, gear or item, as the client shows it. | 1× bestätigt |
| OfferScale(List\<(int Row, ushort Item, int Price)\>, List\<CrucibleGear\>, ShopLoad, List\<ushort\>, float) | Weighs every offer on one scale, the share of your HP it brings over the rest of the board: gear by damage prevented in the fights left, its healing and other yield; a healing item by its heal, at most what can still be needed; a … | beschrieben |
| OnLastHorn | True when no horn other than the active one holds a familiar and is ready now, so also while the others are only on recast. | beschrieben |
| OnlyForEnemiesToCome(uint) | K2 for the damage items: the element is the weakness of an enemy still to come and of none here. | 1× bestätigt |
| OthersOfTeamAtFull(BeastmasterPet) | K15 (A695): whether every familiar of the team but outPet stands at full HP (K11's HP; a fallen one at 0) - with the familiar out at full too, "Unversehrte Bestien". False without the team agent. | 1× bestätigt |
| Outcome(float, float?) | Returns the text for the HP the player leaves a campsite with: full, or the share reached against what the heaviest way to the next rest asks for. | beschrieben |
| PaceExtra(List\<CrucibleGear\>) | Returns the factor a set of gear puts on the player's damage beyond its stats: damage after auto-attacks (one piece counts) and on physical hits suffered, TP gained, rapid recast, critical hit power, and the damage and haste of statuses … | beschrieben |
| PetOnHorn(HornOrder) | The familiar horn holds, from the slots the game keeps ( CurrentPets, one per horn in the order of HornOrder). | 1× bestätigt |
| PetTPCount | = Gauge-\>PetTPGauge | abgeleitet |
| PetWords(BeastmasterPet) | A familiar: its English name in the log, the client's in a window once a screen showed it. | 1× bestätigt |
| PetWords(IEnumerable\<BeastmasterPet\>) | Returns the localized names of the familiars joined by commas. | beschrieben |
| PlayerHasStatusNamed(IBattleChara, string) | True when the English name of any status on the player contains the given text, case ignored. | beschrieben |
| PointPicks(List\<(int Row, ushort Item, int Price)\>, int, List\<CrucibleGear\>, int, List\<ushort\>, uint, int, int, out int) | A1011 (concept 21, "Punktephase im letzten Laden"): in the last shop before the final fight - no spoils to come before it - the gear that brings the most points for tokens: "Wettrüsten" once the pieces held and chosen fill every gear slot … | 1× bestätigt |
| PointTrades(List\<(int Row, ushort Item, int Price)\>, int, List\<CrucibleGear\>, List\<ushort\>, uint, int, out int) | A1013 (concept 21, "Plätze über das Brett", 6): with every gear slot held, the last shop trades a piece of no use on the way left (nothing on the scale, not a kept piece) for one with more maximum HP, while the points of the difference lie … | 1× bestätigt |
| PoisonAhead() | The poison on the way that meets the most fights inflicting it, as a share of the player's maximum HP; 0 while no way is read. | 1× bestätigt |
| PotencyOf(Regex, string) | Returns the number captured by the pattern's share group as it stands, not divided by 100; 0 when the text does not match. | beschrieben |
| PotencyPerTP() | A1026: what a TP buys - an Avalanche Axe's potency over its TP cost (concept 01, "Die Rotation als Ganzes"); 0 unread. | 1× bestätigt |
| ProcEvasion(List\<CrucibleGear\>) | A1222: the factor on physical damage taken from the evasion the statuses of gear add, by their share. | 1× bestätigt |
| ProcStacks(CrucibleProc) | A1022, A1023: the stacks of a status granted on a critical hit, a kill, a combo or an evasion that stand on the mean, by the measured rates - for a status that stands a while after one trigger (Excellence), the share of the time it stands … | 1× bestätigt |
| Protection(InstanceContentCrucibleOfTheUnbroken\*, IBattleChara, out string, bool) | Returns the slot of the protective item to use, -1 while a protection stands or none is held: against a physical hit, or an unannounced attack in the final fight, the one that nullifies physical attacks; against magic the one that reflects … | beschrieben |
| ProtectionPlanned(InstanceContentCrucibleOfTheUnbroken\*) | K15 (A829, rule 1): whether the fight in progress is one the protective items held are planned for - on the way ahead with the most battles heavier than it ( WeightOf; one never measured counts heavier), there are fewer of them than such … | 1× bestätigt |
| ProtectionValue(CrucibleItem, List\<CrucibleGear\>, List\<ushort\>, (float Heavy, float HeavyPhysical, float HeavyMagic)) | K13 (A668): what a protective item catches in the heaviest fight, as a share of your HP - the mitigation its share of the damage in the best window of its duration, the reflection the magic damage in it, Blink the physical hits in a row … | 1× bestätigt |
| Protects(string, string) | What lowers the damage you take, as the effect texts word it: a lower vulnerability or damage taken, a barrier, or enemies dealing less. | 1× bestätigt |
| RallyingCheerReady | = ActionManager.Instance()-\>GetActionStatus(ActionType.Action, (uint)ActionID.RallyingCheerPvE) == 0 | abgeleitet |
| RallyingCheerTPRestore | Pet TP Rallying Cheer would restore right now, based on NaturalInstinct: its own standard figure, 30 - not Rally's 40 (A886, effect text 44904). | 1× bestätigt |
| RallyReady | = ActionManager.Instance()-\>GetActionStatus(ActionType.Action, (uint)ActionID.RallyPvE) == 0 | abgeleitet |
| RallyTPRestore | TP Rally would restore right now, based on MasteredInstinct. | 1× bestätigt |
| RankOffers(List\<(int Row, ushort Item, int Price)\>, int, int, List\<CrucibleGear\>, int, List\<ushort\>, int, uint, out int, bool, bool, int, int, bool) | Returns the offers to take in the order safety asks, within budget, slots and maxPicks; with measured fights gear and items share one scale, and it may also choose held pieces to sell. | beschrieben |
| RawLoad(List\<CrucibleGear\>, ShopLoad) | The load of a fight with this gear, as a share of your HP: the mean, the heaviest and its physical and magic parts, and the extra healing of the gear. | 1× bestätigt |
| ReadAbsorb(string) | Reads from an English gear text the chance (0..1) to absorb an element's damage as HP and that element; zero for both when the text has none or names an unknown element. | beschrieben |
| ReadBlockStrength(string) | Sums all Block Strength bonuses in an English gear text as a share (0.1 for 10%); 0 when there is none. | beschrieben |
| ReadCrucibleFeed() | Reads every familiar feed from the English XBMItem sheet: stat changes as shares, HP restored, self-harm, special effects and the kins it suits. Reductions of damage taken count as positive; empty when a sheet is missing. | beschrieben |
| ReadCrucibleGear() | Reads every piece of beast gear from the English XBMItem sheet: stat changes as shares, resisted ailments, revival, statuses granted on events and other effects. Reductions of damage taken count as positive; empty when a sheet is missing. | beschrieben |
| ReadCrucibleItems() | Reads every Crucible item from the English XBMItem sheet and sorts it by its effect text into a kind with shares, element, duration and stacks. Leaves out items whose text fits no pattern; empty when the sheet is missing. | beschrieben |
| ReadFeedContext() | Collects what choosing feed needs: the physical and magic share of the final fight's enemies, or all as other damage when they are unknown, and each team familiar's current HP share. | beschrieben |
| ReadHoldings(out List\<ushort\>, out int, out List\<CrucibleGear\>, out int, out uint) | K13, K17: what the player holds on the board - the items of the board's inventory and its slots, the gear as the board's windows last listed it and its slots (before the first shop one free slot is assumed, concept 21, K13, Gegenthese 1) … | 1× bestätigt |
| ReadOfferedShare(int, int) | Returns whether a prompt is open over the campsite window. | beschrieben |
| ReadProcs(string) | Reads the statuses a piece of beast gear grants on an event from its English text: trigger, chance, effect kind and share, duration in seconds and stacks. Skips events it does not know; an effect it does not know becomes Other. | beschrieben |
| ReadProfile(BeastmasterPet, FamiliarRow) | What the familiar's actions bring at the player's synced level, from their tooltips (ActionTooltip keeps each text per level). | 1× bestätigt |
| ReadRichesTokens() | Reads the number of territory tokens the Rolling in Riches bonus requires from its English condition text; 0 when the sheet or the number is missing. | beschrieben |
| RecastExtraPerSecond(float) | A1026: the potency a second rapid rapid recast brings beyond none - for each ability with a recast that dealt damage, the part of its uses that waits on its recast (uses a second x its recast with the rapid recast worn, at most 1) comes 1 … | 1× bestätigt |
| Recommend(List\<(int Row, ushort Item, int Price)\>) | Picks the best offer of an open Crucible treasure and writes a verdict for every offer weighed. | beschrieben |
| RecommendCrucibleTeam(uint, CrucibleGoal) | Returns the team recommended for board under goal and sets the goals offered, the goal played and the size note. | beschrieben |
| RecommendFeed(List\<(int Row, ushort Item, int Price)\>, int) | Sets the feed list and note for the final fight's plan: piece by piece, each feed where it gains most, healers and protectors first until none of them gains, then the others, then feed that adds only damage. | beschrieben |
| RecommendForFinal(List\<(int Position, float Share, bool Short, BeastmasterPet Pet)\>, float) | K14 (A631): at the last campsite before the final fight, the familiars that should rest for it - healers and protectors of the final fight's plan first, then the rest of that plan, then the others by their share of HP - as many as the … | 1× bestätigt |
| RecommendPurchases(ReaderXBMContentsItemShop, List\<ReaderXBMContentsItemShop.StockEntry\>) | Weighs the open shop when tokens, holdings or loads changed and sets the recommended purchases, sales, feed and tokens left: second life, a fallen familiar's horn, cover against statuses that kill, then that take control, then gear and … | beschrieben |
| RecommendSpoils(List\<(int Row, ushort Item, int Price)\>) | Marks for each spoil after a Crucible fight whether to take it and why, by bonus, safety, free slots or a trade for a weaker piece held, and sets the take-all recommendation. Recomputes only when offers or holdings change. | beschrieben |
| ReleaseHurtsPartyFamiliar | Whether the familiar out deals damage over time to the party with its Tempered Release (C3, concept 01, A491). | 1× bestätigt |
| ReleaseRetreatsFamiliar | Whether the familiar out leaves combat with its Tempered Release (R1, concept 01, A488): false for none out or none known. | 1× bestätigt |
| ReplacementHornReady | Whether a horn other than the one whose familiar is out holds a familiar and is ready: one to take its place should it retreat (R1, concept 01, A488). | 1× bestätigt |
| ReplacementHornReadyWithin(float) | Whether such a horn ( ReplacementHornReady) is ready now or its recast runs out within seconds (R1 in a board's final fight, concept 01, A624). | 1× bestätigt |
| Replays(List\<int\>, List\<TeamCandidate\>, TeamHealth) | Z29 (A1062): whether \`fighters\` carry a kept run's uses - the largest first onto the one with the most HP left above it, HP kept from fight to fight, no rest. | **verlässlich** |
| RequestCrucibleCamp() | The window's "Apply": the recommendation is selected, one click at a time; resting stays the player's click. | 1× bestätigt |
| RequestCrucibleShop() | K10: sell what the list sells (A1027), then buy the recommended rows, one at a time, each checked before the next. | 1× bestätigt |
| RequestCrucibleTeam(List\<BeastmasterPet\>) | K7: make the team wanted - leavers first, then joiners, one TogglePet at a time. | 1× bestätigt |
| RequestCrucibleTreasure() | K13: take the recommended offer. | 1× bestätigt |
| ResistsSelfStatus(CrucibleItem, List\<CrucibleGear\>?) | A673: whether an item's status on you does not land - none to land, or the gear worn (or weighed, \`gear\`) makes you immune to it. | 1× bestätigt |
| RestedBy(List\<Resting\>, float, float) | The familiars a rest of \`each\` brings something, in K11's order (concept 21, A590): one the final fight needs and that is short of HP for it, then the most a rest brings, then the least HP. | 1× bestätigt |
| RestFills(BeastmasterPet) | A669: whether a rest fills this familiar's HP, by the feed last seen on it in this run. | 1× bestätigt |
| RestoredByStacks(ActionID, int) | TP that action (Rally or Rallying Cheer) gives with stacks stacks, as its effect text states it at the synced level; the upstream formula where the text gives no figure. | 1× bestätigt |
| RestPool() | Returns the share of maximum HP the current campsite restores in all: the value read here this session, else the one stored for the board, else a default constant. | beschrieben |
| RestShare(int) | The share of his maximum HP each of the player and familiars familiars recover in one rest: the whole of this campsite as read here, else the smallest whole read on this board, else the smallest known, divided among everyone resting, at … | 1× bestätigt |
| ReviveFallenFamiliar() | A1019: on the board, out of a fight, a held Blessed Horn on a fallen familiar of the team. The use is checked: the horn still in its slot a second later counts as refused, and that familiar is not tried again in this run. | 1× bestätigt |
| ReviveGoes(IBattleChara, BeastmasterPet) | A1235 (concept 21, "Horn der Rückkehr", rule 1): whether a horn goes to pet. | 1× bestätigt |
| ReviveNext() | The fallen familiar the next horn goes to, asked of each one in the order of their use; none while each is kept from it. | 1× bestätigt |
| ReviveWhy() | A1019: the shop's and the treasure's line for a Blessed Horn - what it can still do, measured. | beschrieben |
| RichesTokens | = \_richesTokens ??= ReadRichesTokens() | abgeleitet |
| RiskSize(uint, List\<TeamCandidate\>, int, int, int, TeamHealth, bool, out bool) | Z29 (A1062, concept 21, "Score mit Risiko"): of the sizes from the full one down to the core in Score's order, those whose odds over the runs counted exceed half, the one of the most points in a won run (TeamValue), the larger on a tie. | **verlässlich** |
| RoleHolders(List\<TeamCandidate\>, KinNeeds) | K7 (A806, A807, A971): the roles in a team, counted as the order counts them (ChooseTeam) - the first two that heal or protect, and the first familiar of each kin the board asks for; a healer of such a kin holds both, and one among the … | 1× bestätigt |
| RunChance(uint, List\<TeamCandidate\>, int, TeamHealth) | Returns the team's chance over the runs kept for board at its rank step or below. | beschrieben |
| SaleCandidates(List\<CrucibleGear\>, List\<ushort\>, HashSet\<uint\>) | A1253: every piece the search over purchases and sales may sell, and what it pays - nothing where the piece may go only for its slot (a gear piece while the bonus for gear counts, an item while an item bonus is at stake). | 1× bestätigt |
| SalePool(List\<ushort\>, List\<CrucibleGear\>, uint) | A1014 (concept 21, "Plätze über das Brett", 6): the held pieces of no use on the way left that a shop may sell for the purchases it chooses - one by one, the best paid first, each weighed against what is left without those already taken … | 1× bestätigt |
| ScoreTeam(uint, int, List\<TeamCandidate\>, Dictionary\<uint, int\>, KinNeeds, List\<BeastmasterPet\>, TeamHealth, TeamSizing) | K7 (A806, the best bonus; A1059): smaller than the board's size only for points - the healers and the interrupter first, then for each weakness of the board the strongest that hits it anew, then the most HP at the rank they fight with … | 1× bestätigt |
| SecondBattleHornReady | = ActionManager.Instance()-\>GetActionStatus(ActionType.Action, (uint)ActionID.SecondBattlehornPvE) == 0 | abgeleitet |
| SecondCaptureDue(IBattleChara) | Concept 01, "Zweites Anfreunden" (A1259): whether target, marked by you, is due one more Capture at the lower health it holds now: its corrected time to kill is within what remains of the running weaponskill, one more and the landing. | 1× bestätigt |
| SellablePieces(bool, List\<CrucibleGear\>, List\<ushort\>, HashSet\<uint\>) | The held pieces of a kind a shop may take, each once: no kept piece, no damage or buff item, in the last shop no piece that raises maximum HP. | 1× bestätigt |
| SellAdvice(List\<ushort\>, int, List\<CrucibleGear\>, int, uint) | A1009: in a shop, the pieces held with no use on the way left where the spoils to come before the final fight need more slots of their kind than are free - at most that many, the best paid first. | 1× bestätigt |
| SellNext(AtkUnitBase\*, ReaderXBMContentsItemShop) | A1027: the next sale of the list - the piece's slot (an item's in the board's inventory, gear's in the shop's list), the shop's callback, and after the game's question, that it is gone before the next one. | 1× bestätigt |
| SellPriceOf(ushort) | A1009: the tokens a shop gives for id (\`XBMItem\` SellPrice, Lumina Unknown12). | 1× bestätigt |
| SendAway() | = ActionManager.Instance() is var manager && manager != null && manager-\>UseAction(ActionType.PetAction, AwayCommand) | abgeleitet |
| Share(string) | Turns a whole percent number into a share (0.25 for 25); 0 when the text is no whole number. | beschrieben |
| ShareOf(Regex, string) | = regex.Match(text) is { Success: true } match ? Share(match.Groups\["share"\].Value) : 0f | abgeleitet |
| ShopValue(List\<CrucibleGear\>, ShopLoad) | Rates a gear set against a board load: the share of HP left at the end of the stretch between rests, which can be negative, and an effective HP factor against the heaviest hits, or in general when none is measured. | beschrieben |
| Shortfall(float, float?) | Returns the text that says why resting with a familiar would not leave the player enough HP: below what the way asks for, a fight there never measured, or a full bar needed. | beschrieben |
| ShortForFinal(BeastmasterPet, uint, uint) | K11 (A585, A590, A710): whether pet, one the final fight needs to heal or protect, would keep less than a use in the final fight costs after a use that costs lossHere - the fight at hand; without one (the campsite) a use as large as the … | 1× bestätigt |
| Shown(BeastmasterPet, FeedContext) | Returns a familiar's name with its HP as last measured leaving a fight, which can be ahead of what the familiar window shows; the name alone while its HP is not known. | beschrieben |
| ShownHealth(List\<TeamCandidate\>, int) | K7 (A703, A807): the HP the team screen shows for each familiar of the team as it stands, and the HP they show per point of vitality at the rank they fight with on this board - a familiar outside the team counts its vitality there times … | 1× bestätigt |
| SideName(float?, bool) | Returns the localized word for the side a path turns to: left for a positive turn, right for a negative one, straight on for 0, and an empty phrase when the turn is unknown. | beschrieben |
| SizeReason(Phrase, ScorePick, int, int, uint, int) | K7 (A1059, A1060): why a Score team - or Safe win's, which starts from it - has its size. | 1× bestätigt |
| SlotOf(ushort, bool, ReaderXBMContentsItemShop) | A1027: the slot to sell a piece from - an item's in the board's inventory, gear's in the shop's list; -1 when not held. | 1× bestätigt |
| SlotsOf(BeastmasterPet) | K14: a familiar's free feed slots and the feed it holds, as last seen in this run; one free slot and no feed where the window was not seen here or read no maximum (Known false). | 1× bestätigt |
| SlotsShortForSpoils(InstanceContentCrucibleOfTheUnbroken\*, out int, out float) | K8 (A1009): whether the next spoils will not fit - fewer item slots free than a fight's spoils bring on average - and spoils are still to come before the final fight. | 1× bestätigt |
| SlotsShow(byte\[\]) | True when the game's battlehorn slots hold exactly the awaited familiars, in order; false when fewer slots are readable. | beschrieben |
| SmallerNeed(float?, float?) | Returns the smaller of the raw damage load and the healed need plus the potion HP threshold, as a share of maximum HP. Returns the raw load, null included, when either is unknown. | beschrieben |
| SmokeBombsHeld() | A671: the smoke bombs held in the board's inventory. | 1× bestätigt |
| SpareHeal(InstanceContentCrucibleOfTheUnbroken\*, IBattleChara, bool, bool, bool, float, out string) | Returns the slot of a healing item to spare, -1 for none: the largest that does not overheal from what the fights ahead do not need, or the smallest to make room for spoils. | beschrieben |
| SpoilsAhead() | A1009: the spoils still to come before the final fight - one after each fight on the shortest way to it but the final one (the fewest, the side that keeps fewer slots); null while the way is not read. | 1× bestätigt |
| SpoilsInflow() | A1009: the items, gear and healing the spoils bring before the final fight; nothing while the way is not read. | **verlässlich** |
| SpoilsYield() | A1009: the mean of one fight's spoils over every run counted - items, gear, healing; null before the first. | 1× bestätigt |
| SquadPoints(uint, int) | K7 (A698, A807): the points \`board\` grants for the "In Unterzahl" step a team of \`count\` familiars falls in; 0 for none. | 1× bestätigt |
| Squads() | Returns the team size ranges that earn the three small-team score bonuses, read once from the English score bonus sheet and sorted by size; leaves out a bonus whose text does not match. | beschrieben |
| StacksHeld(IBattleChara, string) | A677: the stacks of the status of this English name on the character; 0 without it. | 1× bestätigt |
| StacksSpare(float, double, int, int, (string Status, float Taken, int Max)?) | A676, A677: the load an item spares - the share of the enemy HP it takes of the load left, and the kill stacks it grants (one a kill, up to the most) on what is left after it, each taking its share off the damage you take. | 1× bestätigt |
| StartCrucibleBoard() | K7: presses the board choice's start button as a mouse click does; the duty confirmation follows by itself. | 1× bestätigt |
| StatusName(uint) | Returns the English name of the status from the game sheet, cached per id; an empty string for an unknown id. | beschrieben |
| StatusWords(string) | A status an effect text names in English. The sheet is searched once a name. | 1× bestätigt |
| StopKnownToLand(FamiliarProfile, IBattleChara, bool) | True when the stop of profile is known to land on enemy: with byTrick, when a Nightmare is known to hold its kind; else by its row on a board, or by a stun that landed on its kind this session. | beschrieben |
| StopOf(FamiliarProfile) | The status by which a stopping Tempered Release stops (concept 21, K5, A589): Stun, or Petrify for Petrification and Deep Freeze - XBMPet marks the chimera, whose Release "deeply freezes", as inflicting Petrify. | 1× bestätigt |
| StopsAttackers(FamiliarProfile, IBattleChara?) | = StopsPack(profile, target, false, false) | abgeleitet |
| StopShop(Phrase, string) | A1027: ends the purchases and sales asked for, with the window's status and a trace line. | 1× bestätigt |
| StopsPack(FamiliarProfile, IBattleChara?, bool, bool, bool) | True when the familiar's Release or Trick would stop every relevant enemy: all in radius around the target, none a boss or known to resist, and enough of them, or fewer if the stop is known to land and it is not the pull. | beschrieben |
| StopsPackComingAtYou(FamiliarProfile, IBattleChara?) | StopsAttackers at the pull: with no tank alive beside the player, every enemy in combat counts, whomever it targets in the first moments - it turns to him, nobody else holds it (concept 01, C1, A542). | 1× bestätigt |
| StoreGearHeld(List\<ushort\>, int) | Stores the gear held, with every piece RSR took from a treasure in this run that no window has listed yet, and what follows from it. Does nothing outside the Crucible; traces each change. | beschrieben |
| Strengthen(uint, List\<TeamCandidate\>, List\<TeamCandidate\>, KinNeeds, int, int, TeamHealth, bool) | Swaps the team's weakest places one at a time for the first of outside, in the order given, that is stronger, while the team is endangered (with unknownEndangers also while unmeasured); a place that holds a role only goes to one that holds … | beschrieben |
| StretchNeed() | K10 (A661, A1240): the HP the heaviest way from where the run stands to the next campsite asks for - the final fight included on a way without one. | 1× bestätigt |
| StretchNeed(int) | As StretchNeed(), from the finished space from of the board, for the way ahead. | 1× bestätigt |
| Survival(CrucibleFeed, List\<CrucibleFeed\>, float, FeedContext) | K14: how long a familiar holds in the final fight - its effective HP: the share it has now plus what eating \<paramref name="added"/\> restores, at most the new maximum, over the damage it takes after the cuts of all its feed (multiplied … | 1× bestätigt |
| SwapFor(ushort, List\<ushort\>, List\<CrucibleGear\>, uint) | K13, K17 (A1009): with no slot of its kind free, the held piece of that kind to part with for offer - the one the scale gives least, never a kept one - when the offer brings more than it against what is left; null otherwise, and for an … | 1× bestätigt |
| Take(AtkUnitBase\*, int, List\<(int Row, ushort Item, int Price)\>) | Clicks the given offer in the Crucible treasure window and remembers it as taken; a piece of beast gear counts as held from then on. | beschrieben |
| TeamAlive() | Counts the familiars of the selected Crucible team that have not fallen in this run; 0 when the game's pet party agent is missing. | beschrieben |
| TeamEndangered(uint, List\<TeamCandidate\>, int, TeamHealth) | K7 (A806): the one danger check of every goal - whether the familiars the horn choice sends in (over the sync or at least the recommended rank, K6) do not carry the board's measured losses at their rank step with one in reserve; null while … | 1× bestätigt |
| TeamEndangered(uint, List\<TeamCandidate\>, int, TeamHealth, out List\<uint\>) | A1059: the same check, with the uses it weighed - largest first, empty while unmeasured. | 1× bestätigt |
| TeamValue(uint, int, RunOdds?) | Z29 (A1062): the points a team's size brings in a won run - \`squad\` (In Unterzahl) and what its falls left on average over its runs won; without odds none falls (the envelope carries the losses with one in reserve). | 1× bestätigt |
| TemperedReleaseReady | = ActionManager.Instance()-\>GetActionStatus(ActionType.Action, (uint)ActionID.TemperedReleasePvE) == 0 | abgeleitet |
| ThirdBattleHornReady | = ActionManager.Instance()-\>GetActionStatus(ActionType.Action, (uint)ActionID.ThirdBattlehornPvE) == 0 | abgeleitet |
| TjobGauge | The gauge at RSR's own fixed offsets, from before ClientStructs carried it. | 1× bestätigt |
| TokensToKeep(int, bool) | Returns the tokens the shop keeps for Rolling in Riches, so that with the fights before the final one at the least measured rate the run still reaches it; 0 without the bonus, while the way is not carried or out of reach. | beschrieben |
| TomeStands | = DateTime.UtcNow \< \_tomeUntil | abgeleitet |
| TPCount | = Gauge-\>TPGauge | abgeleitet |
| TPExtraPerSecond(float, float) | A1026: the TP a second a set with accumulation and recover gains beyond none. | 1× bestätigt |
| TPRestoredByStacks(int) | Returns 40 plus 70 per Instinct stack, Rally's formula and the fallback where the effect text gives no figure; Rallying Cheer's own standard is 30, so read RestoredByStacks for it. | beschrieben |
| TraceHeldItems(InstanceContentCrucibleOfTheUnbroken\*) | A665: at the start of each fight, once it is known, and at its end, the items held - what is left after the final fight is lost. | 1× bestätigt |
| TracePace(List\<ushort\>) | A830: the pace the gear held gives the team, and what it is weighed with - for the trace, once the gear changes. | 1× bestätigt |
| TraceWaiting(CrucibleItem, ushort, string) | A665: once per run, fight and item, that a damage item waits and for whom. | **verlässlich** |
| TradeFor(ushort, int, int, List\<ushort\>, List\<CrucibleGear\>, int, int, uint) | A1015 (concept 21, "Plätze über das Brett", 6): the trade that buys offer in a shop where its kind has no slot free or tokens do not pay it - the held pieces to sell: with the kind full the one of that kind worth least, then for tokens … | 1× bestätigt |
| TradeReason((ushort Drop, string DropName, float DropWorth, float OfferWorth, Phrase Why)) | A1009: a trade at the treasure or among the spoils - what the offer brings, what goes for it. | 1× bestätigt |
| TrickStopsAttackers(FamiliarProfile, IBattleChara?) | C1 of concept 01 (A1258): whether profile's Trick would stop with its Nightmare every enemy attacking you that carries none yet, by the conditions of StopsAttackers. | 1× bestätigt |
| TrickStopsKind(IBattleChara) | A1258: whether a Nightmare holds \`enemy\`'s kind: as this session has shown, else by its row on a board - the sheets file it under Sleep, as XBMPet does for the familiar that lays it. Null when neither says. | 1× bestätigt |
| TrickTPNeed | The least familiar TP Trick spends, from its cost in the action sheet. | 1× bestätigt |
| TrickValue(FamiliarProfile, IBattleChara?, bool) | Returns what profile's Trick brings around target: its potency times the enemies it reaches (one, or every hostile in combat within its radius of the target, cones and lines too); in the Crucible each hit on a weakness counts with the … | beschrieben |
| TrueRank(TeamCandidate, int, out bool) | K7 (A803, A799): a familiar's true rank - the higher of the game's and the last result window's; \`known\` false when neither gives one, or one that contradicts the game's flag above the sync - then a familiar above the sync stands at the … | 1× bestätigt |
| TryItem(InstanceContentCrucibleOfTheUnbroken\*, int, CrucibleItemKind, out CrucibleItem) | Returns whether slot holds an item of kind, and that item; asked for a heal, also one that heals while a piece of beast gear worn is carried, seen as a heal. | beschrieben |
| UncountedEffects(ushort) | What a piece of gear does that the scale does not measure, from its English effect text: a stat of its own name other than those the scale reads (A830: the pace stats; A1016: block strength; A1023: loot and tokens; A1026: TP accumulation … | 1× bestätigt |
| Unworn(List\<(int Row, ushort Item, int Price)\>, List\<CrucibleGear\>) | The offers without gear already worn (A657): a shop lists a piece you wear, and the game refuses to sell it - "You already own the Mythril Armor" - while the list weighed it as a second piece on the first. | 1× bestätigt |
| UseCrucibleItems(float, uint, uint, bool, bool) | Uses at most one board item at a time through the soft target. | beschrieben |
| WatchCapture() | A2 (concept 01, A523, A528): follows every living enemy in combat that would be a familiar the player lacks - when the mark of Capture arrives on it, measured from the press, and whether RSR or the player pressed it; whether it falls … | 1× bestätigt |
| WaveBeatsCombo(IBattleChara?) | Returns whether, on a board, Quelling Wave deals more on target than the axe combo's mean step: its potency with the measured weakness bonus against the mean of Smash Axe, Axeblade Bite and Shieldsplitter, each with the bonus where it hits … | beschrieben |
| WeakShare(FamiliarProfile, uint, bool, bool) | K1 over every source (concept 21, A586): the share of profile's damage whose source strikes weakness - its auto-attack, Trick and, on a horn that spends One with Nature on it ( release), Tempered Release, each with its share of familiar … | 1× bestätigt |
| WearsGearNamed(string) | A666: whether the gear this run wears holds a piece of the English name name ("crimson ribbon"), as an item's text names it after "When carrying". | 1× bestätigt |
| WeightOf(uint, float) | A1243: what a protective item is worth in a battle entered with \`hp\` of the player's HP: a battle whose deepest dip takes him below his potion line before any that does not, by that dip; one of the others by the raw damage it deals, which … | 1× bestätigt |
| Without(List\<(int Row, ushort Item, int Price)\>, List\<CrucibleShopPick\>) | A1011: the offers no pick has taken. | **verlässlich** |
| WornFactors(bool) | K10 Campsite (A661): what the gear worn in this run makes of the player's defences - his maximum HP (1 + its raises), the damage he takes, and his physical and magic vulnerability with evasion, each as a factor, multiplied over the pieces … | 1× bestätigt |
| WornKillStack() | K8 "Auslöser" (A677): the stacking status the worn gear grants on a kill, the share of damage taken each stack takes off, and the most stacks; null without such gear. | 1× bestätigt |
| WornResists(string) | A673: whether the gear this run wears makes the player immune to the status named ("Petrification Resistance +100%"). | 1× bestätigt |
| WornShare(float) | Converts a damage share measured without gear into the share of maximum HP it costs with the gear worn now. | beschrieben |
| WornWayEffects() | A671: what the gear the run wears does on the way - the chance an enemy space offers escape, and the items a treasure space grants (1 without a piece that grants more). | 1× bestätigt |
| YieldOf(IEnumerable\<ushort\>, int) | Returns the Crucible items that hold a slot, the pieces of beast gear and the healing (a share of HP) in pieces, each counted times; token and loot boosts, Temporal Sand and the Reraiser are left out, as they are used on taking them. | beschrieben |

## BeastmasterRotation.CaptureWatch

An enemy in combat that would be a familiar the player lacks, followed until it falls (A2's trace, A523); when RSR last chose Capture on it (A528). (1× bestätigt)

[BeastmasterFamiliars.cs](../../RotationSolver/Rotations/Limited/Beastmaster/BeastmasterFamiliars.cs)

## BeastmasterRotation.CrucibleCampPick

One familiar the campsite window recommends to rest, and why. (1× bestätigt)

[BeastmasterCrucibleCamp.cs](../../RotationSolver/Rotations/Limited/Beastmaster/BeastmasterCrucibleCamp.cs)

## BeastmasterRotation.CrucibleFeed

What a feed does, read once from its English effect text (XBMItem, kind "Feed"): the shares it changes, the share of HP it restores when eaten, the damage it adds, whether it harms its eater, whether it keeps feed over a rest, and the kins it suits ("\[Suitable for beastkin, ... and ashkin.\]"). (1× bestätigt)

[BeastmasterCrucibleShop.cs](../../RotationSolver/Rotations/Limited/Beastmaster/BeastmasterCrucibleShop.cs)

## BeastmasterRotation.CrucibleFeedPick

K14 (A631): one feed for one familiar of the final fight's plan, its price and whether the tokens the list leaves pay for it. (**verlässlich**)

[BeastmasterCrucibleShop.cs](../../RotationSolver/Rotations/Limited/Beastmaster/BeastmasterCrucibleShop.cs)

## BeastmasterRotation.CrucibleGear

What a piece of beast gear does, read once from its English effect text (XBMItem): the shares it changes - maximum HP, damage taken, physical and magic vulnerability, evasion, movement speed, slow, HP recovery, HP at the end of a battle - whether it revives you, whether it inflicts a status on you, and the ailments it makes you immune to. (1× bestätigt)

[BeastmasterCrucibleShop.cs](../../RotationSolver/Rotations/Limited/Beastmaster/BeastmasterCrucibleShop.cs)

## BeastmasterRotation.CrucibleItem

What an item of the board does, read once from its English effect text (XBMItem): its kind; the share it heals or mitigates, the chance it revives with, or its potency; whether it reaches the allies nearby as well; its name; the status it grants, or for a serum the ailment it resists; for a damage item its element (XBMElement), radius and whether it knocks back, the status it lays on its target, and the status on a target that adds potency to it (A665: Fang of Ice lays Deep Freeze, Fang of Fire deals 1,000 more to a target in it) and the element whose resistance it lowers on its target (Celestial Sand: fire); for a buff whether it raises magic damage, which the damage items carry; the share of HP it restores while a piece of beast gear is carried, and that piece (A666: the soul serums with a crimson ribbon); and the status of the player's own its text names, which another item may grant first (A666: Spirit of the Breathtaker for the Tome of the Impervious and the Beast Potion Kit); and (A668) how long its status stands, how long while a piece of beast gear is carried and that piece ("When carrying an ice shield, duration increases to 90s"), the stacks it grants and the stacks more under the status it gains from; and whether it raises evasion, a protection rather than damage (A1232). (1× bestätigt)

[BeastmasterCrucibleItems.cs](../../RotationSolver/Rotations/Limited/Beastmaster/BeastmasterCrucibleItems.cs)

## BeastmasterRotation.CrucibleItemKind

The kinds of Crucible items by what their text does, from healing and mitigation to damage, escape and token or loot boosts; decides when RSR uses, buys or keeps one. (beschrieben)

[BeastmasterCrucibleItems.cs](../../RotationSolver/Rotations/Limited/Beastmaster/BeastmasterCrucibleItems.cs)

## BeastmasterRotation.CrucibleOfferVerdict

K13 (A656): one offer of the open treasure, its name in the client's language, and what it is worth. (1× bestätigt)

[BeastmasterCrucibleTreasure.cs](../../RotationSolver/Rotations/Limited/Beastmaster/BeastmasterCrucibleTreasure.cs)

## BeastmasterRotation.CrucibleProc

A1016: a status a piece grants - on what, by what chance, what it does (its share), how long, how many stacks. (1× bestätigt)

[BeastmasterCrucibleEffects.cs](../../RotationSolver/Rotations/Limited/Beastmaster/BeastmasterCrucibleEffects.cs)

## BeastmasterRotation.CrucibleRouteOption

One way at the next fork: its side and spaces, where it leaves the player and the healers, whether it is safe. (1× bestätigt)

[BeastmasterCrucibleRoute.cs](../../RotationSolver/Rotations/Limited/Beastmaster/BeastmasterCrucibleRoute.cs)

## BeastmasterRotation.CrucibleSellAdvice

A piece a shop advises selling: its name, the tokens it brings and why; A1027: its row and kind, to sell it. (1× bestätigt)

[BeastmasterCrucibleSlots.cs](../../RotationSolver/Rotations/Limited/Beastmaster/BeastmasterCrucibleSlots.cs)

## BeastmasterRotation.CrucibleShopPick

One recommended purchase: the shop row, the item, its price, and why. (1× bestätigt)

[BeastmasterCrucibleShop.cs](../../RotationSolver/Rotations/Limited/Beastmaster/BeastmasterCrucibleShop.cs)

## BeastmasterRotation.CrucibleTeamPick

One recommended familiar and why: what it brings to the board, and whether it is in the team already. (1× bestätigt)

[BeastmasterCrucibleTeam.cs](../../RotationSolver/Rotations/Limited/Beastmaster/BeastmasterCrucibleTeam.cs)

## BeastmasterRotation.FamiliarRow

What the sheets say of a familiar regardless of level: the actions its Trick and Tempered Release execute, the reach of the Trick, and its kin. (1× bestätigt)

[BeastmasterFamiliars.cs](../../RotationSolver/Rotations/Limited/Beastmaster/BeastmasterFamiliars.cs)

## BeastmasterRotation.FeedContext

K14: what the final fight deals - the share of strength and intelligence among its enemies (the sheet), or all of it as other damage without them - and each familiar's share of its HP now. (1× bestätigt)

[BeastmasterCrucibleShop.cs](../../RotationSolver/Rotations/Limited/Beastmaster/BeastmasterCrucibleShop.cs)

## BeastmasterRotation.FeedSlots

K14 (A657, A662): each familiar's feed slots as the familiar window last showed them in this run - how many it holds, how many it can hold, which - and its name in the client's language; counted up at each change for the shop's key. (1× bestätigt)

[BeastmasterCrucibleShop.cs](../../RotationSolver/Rotations/Limited/Beastmaster/BeastmasterCrucibleShop.cs)

## BeastmasterRotation.GambitPick

A team made up to earn a single-kin score bonus: its members, the kin and the note shown to the player. (beschrieben)

[BeastmasterCrucibleTeam.cs](../../RotationSolver/Rotations/Limited/Beastmaster/BeastmasterCrucibleTeam.cs)

## BeastmasterRotation.GearFold

What a set of gear makes of the player's defences and of the team's pace, folded piece by piece (A830): his maximum HP (1 + its raises), the damage he takes, his physical and magic vulnerability with evasion, his extra healing, and the pace. The way's test, the campsite and the learned loads take the defences only (review A830); the scale of shop and treasure takes the pace on the part of his load that came from enemy auto-attacks. (1× bestätigt)

[BeastmasterCrucibleShop.cs](../../RotationSolver/Rotations/Limited/Beastmaster/BeastmasterCrucibleShop.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Add(CrucibleGear, (float Share, float Physical, float FamiliarPhysical, float CritGain, float Auto)) | Multiplies one piece of beast gear into the running factors for maximum HP, damage taken and damage dealt by player and familiar; recovery and curing are added up. | beschrieben |
| Pace | Returns the team's pace: the player's share of its damage at his factor, the familiars' share at theirs times their feed; 1 without gear only while no feed adds damage, and 1 while no share is measured. | beschrieben |
| ScalePlayer(float) | A1023: what the gear adds to his damage beyond its stats (added and counter damage, statuses). | 1× bestätigt |
| ScaleTaken | The damage he takes on the shop's scale: his defences, and the pace on the part of his load from enemy auto-attacks - they come at a fixed delay, so a fight the team ends sooner brings fewer of them. | 1× bestätigt |
| Start((float Share, float Physical, float FamiliarPhysical, float CritGain, float Auto), float) | A832: the shares and the feed hold for every set, the empty one too - a piece's pace is the ratio with and without it. | 1× bestätigt |

## BeastmasterRotation.KinNeeds

K7 (A971): the kin a board asks for, first the one most of its enemies name - from BossModReborn's preferred kinships of its opponents (each with the mechanic it answers; knockbacks left out), and a Soulkin where RSR saw an enemy of the board cast interruptibly. (1× bestätigt)

[BeastmasterCrucibleTeam.cs](../../RotationSolver/Rotations/Limited/Beastmaster/BeastmasterCrucibleTeam.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Asks(BeastmasterKinType) | = kin != BeastmasterKinType.None && Reasons.ContainsKey(kin) | abgeleitet |
| KinNeeds(List\<BeastmasterKinType\>, Dictionary\<BeastmasterKinType, Phrase\>) | Stores the kins a board asks for and the reason given for each. | beschrieben |
| Of(uint, bool) | Collects which kins the board's enemies call for from BossMod's opponent data, most often named first, each with a reason. Leaves out Vilekin and adds Soulkin when an interruptible cast was seen on the board. | beschrieben |

## BeastmasterRotation.ProcEffect

A1016: what the granted status does, by its effect text. (1× bestätigt)

[BeastmasterCrucibleEffects.cs](../../RotationSolver/Rotations/Limited/Beastmaster/BeastmasterCrucibleEffects.cs)

## BeastmasterRotation.ProcTrigger

A1016: what makes a piece grant its status. (1× bestätigt)

[BeastmasterCrucibleEffects.cs](../../RotationSolver/Rotations/Limited/Beastmaster/BeastmasterCrucibleEffects.cs)

## BeastmasterRotation.Resting

A hurt familiar at the campsite: its HP and maximum now, the maximum a rest leaves it (without its feed, unless a Lily Simular keeps it), whether the rest fills it (Lassi Simular), whether it loses its feed there and the damage that feed takes off. (**verlässlich**)

[BeastmasterCrucibleCamp.cs](../../RotationSolver/Rotations/Limited/Beastmaster/BeastmasterCrucibleCamp.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Brings(float, float) | What a rest of \`each\` of its HP brings it, as a share of its maximum now; 0 where it should not rest. | 1× bestätigt |

## BeastmasterRotation.RouteState

The state a way is walked with (A663: to the final fight, included): the player's share of HP, the lowest share of the final fight's healers and that share as the final fight starts, how many spaces with items it passes (treasure, shop, a random space), whether it passes a campsite, the space it ends on (the boss; -1 the end), and whether a fight on it has no load known yet; (A671) the smoke bombs left and the move of the first enemy space the way flees with one. A721: \`Low\` - the lowest share of HP the way takes the player to, each fight with its deepest dip on what he stands at. (1× bestätigt)

[BeastmasterCrucibleRoute.cs](../../RotationSolver/Rotations/Limited/Beastmaster/BeastmasterCrucibleRoute.cs)

## BeastmasterRotation.RunOdds

Z29 (A1062): of the runs counted for a board at a team's rank step or below, how many the team would have won, the points their falls left on average over those won, and whether only runs played at its size or smaller counted (a lost one among them turns the replays off). (1× bestätigt)

[BeastmasterCrucibleTeam.cs](../../RotationSolver/Rotations/Limited/Beastmaster/BeastmasterCrucibleTeam.cs)

## BeastmasterRotation.ScorePick

A team chosen for score, with the smallest size that carries the measured losses, how many stronger familiars were swapped in, how many leading places are fixed, and the run odds that decided the size, if any. (beschrieben)

[BeastmasterCrucibleTeam.cs](../../RotationSolver/Rotations/Limited/Beastmaster/BeastmasterCrucibleTeam.cs)

## BeastmasterRotation.ShopLoad

What step 3 weighs the gear against, in shares of the player's maximum HP without gear: the damage of a mean and of the heaviest fight by how it meets his defences, his own healing a fight, and the fights between two campsites. (1× bestätigt)

[BeastmasterCrucibleShop.cs](../../RotationSolver/Rotations/Limited/Beastmaster/BeastmasterCrucibleShop.cs)

## BeastmasterRotation.StartStep

One of None, Pressed, Commenced. (abgeleitet)

[BeastmasterCrucibleStart.cs](../../RotationSolver/Rotations/Limited/Beastmaster/BeastmasterCrucibleStart.cs)

## BeastmasterRotation.TeamCandidate

K7: a familiar the team recommendation weighs - what it hits, whether it heals or protects, its rank on this board. (**verlässlich**)

[BeastmasterCrucibleTeam.cs](../../RotationSolver/Rotations/Limited/Beastmaster/BeastmasterCrucibleTeam.cs)

## BeastmasterRotation.TeamHealth

K7 (A807): each candidate's HP on this board, and the HP per point of vitality the team screen shows. (1× bestätigt)

[BeastmasterCrucibleTeam.cs](../../RotationSolver/Rotations/Limited/Beastmaster/BeastmasterCrucibleTeam.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Of(TeamCandidate) | = Health.GetValueOrDefault(candidate.Pet) | abgeleitet |

## BeastmasterRotation.TeamRole

Names the roles a familiar of the team holds: healing or protecting before the boss, and the kin a mechanic of the board asks for - interrupting, dispelling, cleansing; None for no kin role. (beschrieben)

[BeastmasterCrucibleTeam.cs](../../RotationSolver/Rotations/Limited/Beastmaster/BeastmasterCrucibleTeam.cs)

## BeastmasterRotation.TeamSizing

K7 (Z28, Z29, Z32; concept 21, "Angebotene Ziele"): how a team's size is chosen. Odds - Score with a familiar at the board's cap; SafeOdds - Score with none there, the odds only among sizes and teams measured not endangered; Envelope - Level once all stand on the top rank, the losses' envelope with one in reserve and no odds; Measured - Safe win. (1× bestätigt)

[BeastmasterCrucibleTeam.cs](../../RotationSolver/Rotations/Limited/Beastmaster/BeastmasterCrucibleTeam.cs)

## BeastmasterTPPlan

Concept 01, "Die Rotation als Ganzes: Wohin die TP gehen": which instinctual skill, refill or wait comes next. Two ways to spend the TP in the gauges are played forward with the measured law of the combos until their chain ends, and the first step of the one that deals more is taken. Pure arithmetic without the game: .github/tools/tpplan runs this file. (1× bestätigt)

[BeastmasterTPPlan.cs](../../RotationSolver/Rotations/Limited/Beastmaster/BeastmasterTPPlan.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Alone(in State, in Rules) | Without a familiar no Trick opens or completes a combo: an axe or a finisher as soon as the TP stand, Rally where nothing of it is lost. | 1× bestätigt |
| AxeHeart(in State, in Rules) | The axe's own heart: the one clockwise of the standing one, else the one before the Trick's (BST\_Reborn.CompassAxe). | **verlässlich** |
| Between(float, int, int, float, float) | Interpolates linearly from least at the needed TP to most at full TP, clamped at both ends; returns least when full is not above need. | beschrieben |
| CheerGives(in State, in Rules) | = rules.CheerBase + (rules.CheerEach \* state.Natural) | abgeleitet |
| Choose(in State, in Rules) | The next step for the most damage with the TP that stand now. The TP still to come, the end of the fight and the number of enemies change nothing measurable in the choice (concept 01), so none of them is asked for. | **verlässlich** |
| Close(ref State, float, float, int, in Rules, bool) | The combo a skill completes, and what it leaves: a stack for its side, its heart, one more combo in the chain. | 1× bestätigt |
| FactorOfAxe(in State) | The axe that follows a heart clockwise completes an intentional combo; no axe follows a finisher's. | 1× bestätigt |
| FactorOfTrick(in State, in Rules) | = state.Heart is \>= 0 and \< Affinities && rules.TrickAffinity == (state.Heart + 1) % Affinities ? Intentional : Instinctive | abgeleitet |
| Next(Way, in State, in Rules) | Returns the next step of the TP plan under the given strategy (stacks, pairs or alone), or Wait when that step is not ready in this state. | beschrieben |
| Pairs(in State, in Rules) | For the present combo: the weaker skill opens and the stronger completes, and a refill carries the chain on when neither side has the TP. | 1× bestätigt |
| Play(ref State, Step, in Rules) | Plays one step: the damage in potency, and the state one weave slot later. | 1× bestätigt |
| PlayForward(Way, State, in Rules, out Step) | To the end of the chain, at most until a refill is back: every skill spends its gauge and every refill goes once, so the chain runs out by itself. | 1× bestätigt |
| RallyGives(in State, in Rules) | = rules.RallyBase + (rules.RallyEach \* state.Mastered) | abgeleitet |
| Ready(in State, Step, in Rules) | Whether step can go in state. | 1× bestätigt |
| Stacks(in State, in Rules) | For the refills: whichever side still lacks stacks completes the combo, a full side refills at once, and Rally waits for the glow that makes its finisher a Universality. | **verlässlich** |
| TrickHeart(in Rules) | = rules.TrickAffinity == NoHeart ? FinisherHeart : rules.TrickAffinity | abgeleitet |

## BeastmasterTPPlan.Rules

What holds for the whole plan. Times count in steps, the length of one weave slot; affinities run clockwise (Volant, Rampant, Durant, Eldritch), NoHeart where the Trick states none. (1× bestätigt)

[BeastmasterTPPlan.cs](../../RotationSolver/Rotations/Limited/Beastmaster/BeastmasterTPPlan.cs)

## BeastmasterTPPlan.State

The gauge, the recasts and the standing heart at one step. (1× bestätigt)

[BeastmasterTPPlan.cs](../../RotationSolver/Rotations/Limited/Beastmaster/BeastmasterTPPlan.cs)

## BeastmasterTPPlan.Step

What goes next; Wait while the best way spends nothing now. (1× bestätigt)

[BeastmasterTPPlan.cs](../../RotationSolver/Rotations/Limited/Beastmaster/BeastmasterTPPlan.cs)

## BeastmasterTPPlan.Way

One of Stacks, Pairs, Alone. (abgeleitet)

[BeastmasterTPPlan.cs](../../RotationSolver/Rotations/Limited/Beastmaster/BeastmasterTPPlan.cs)

## BST_Reborn

Holds the Reborn rotation for the Beastmaster in PvE: its settings, the attack and ability order, the horn choice by the situation, Snarl and Challenge, Capture, the horns set between fights and the calls that follow a run in the Crucible of the Unbroken. (beschrieben)

[BST_Reborn.BeastMode.cs](../../RotationSolver/Rotations/Limited/Beastmaster/BST_Reborn.BeastMode.cs) · [BST_Reborn.Capture.cs](../../RotationSolver/Rotations/Limited/Beastmaster/BST_Reborn.Capture.cs) · [BST_Reborn.Chains.cs](../../RotationSolver/Rotations/Limited/Beastmaster/BST_Reborn.Chains.cs) · [BST_Reborn.Elements.cs](../../RotationSolver/Rotations/Limited/Beastmaster/BST_Reborn.Elements.cs) · [BST_Reborn.Enmity.cs](../../RotationSolver/Rotations/Limited/Beastmaster/BST_Reborn.Enmity.cs) · [BST_Reborn.Healing.cs](../../RotationSolver/Rotations/Limited/Beastmaster/BST_Reborn.Healing.cs) · [BST_Reborn.Horns.cs](../../RotationSolver/Rotations/Limited/Beastmaster/BST_Reborn.Horns.cs) · [BST_Reborn.Poison.cs](../../RotationSolver/Rotations/Limited/Beastmaster/BST_Reborn.Poison.cs) · [BST_Reborn.Relief.cs](../../RotationSolver/Rotations/Limited/Beastmaster/BST_Reborn.Relief.cs) · [BST_Reborn.ShieldCharge.cs](../../RotationSolver/Rotations/Limited/Beastmaster/BST_Reborn.ShieldCharge.cs) · [BST_Reborn.cs](../../RotationSolver/Rotations/Limited/Beastmaster/BST_Reborn.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AddHorn(HornOrder) | Appends the horn to the horn order list unless it is None or already in it. | beschrieben |
| AgentHealth(BeastmasterPet) | The HP the team agent (AgentXBMPetParty) shows for \`pet\`, null when it is not in the team or the agent is not there. | 1× bestätigt |
| AntiKnockbackAbility(IAction, out IAction?) | Asks in this order: VileskinPvE, base.AntiKnockbackAbility(). | abgeleitet |
| AnyHornReadyWithFamiliar() | True when any of the three battlehorns is ready and has a familiar assigned. | beschrieben |
| ApproachSpeed(uint) | Rule 0: the speed a pulled enemy's arrival is counted by - the slowest measured for its kind in this area, else the slowest of another kind here, else your own running speed (0 when none is known: arrival at once). | 1× bestätigt |
| ArrivalPending(IBattleChara, out IBattleChara?) | Rule 5: you carry Enmity Up and your target comes to you from out of your reach - whoever provoked. Ends as soon as it stands still for a GCD, or its kind failed a pull here. | 1× bestätigt |
| AssignBetweenFights() | B5: out of combat, the familiars for the next fight on the horns - the horn of the familiar out, and a horn the player has not got yet, as they are. | 1× bestätigt |
| AttackAbility(IAction, out IAction?) | Asks in this order: SpendTP(), ShieldChargePvE, TemperedReleaseNow(), BorrowPvE, PartingBlowPvE, ShieldChargePvE, SoulCrushPvE, base.AttackAbility(). | abgeleitet |
| BeastskinReaches | A1232: Beastskin takes a quarter off physical damage and adds critical hits for 30 s, its kinship stands for 90 s after the familiar left - so it goes once you have to take damage: an enemy attacks you, a hit on you is announced or an area … | 1× bestätigt |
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
| CompassAxe(out IAction?) | Asks in this order: AvalancheAxePvE, MistralAxePvE, SpinningAxePvE, GaleAxePvE, axe. | abgeleitet |
| ConfiguredHornOrder() | The horns in the configured order (First/Second/Third Horn), each once, the rest after them. | 1× bestätigt |
| Corrected(float, float) | Returns the factor on a familiar's estimated damage: the measured factor on the part its measured sources carry, 1 on the rest. | beschrieben |
| CountDownAction(float) | Returns the base class's action for the countdown; this rotation adds none of its own. | beschrieben |
| CountFight() | Counts Shield Charge, Borrow and the Beast Mode actions used in the current fight, by RSR or by hand, and the seconds Shield Charge lay ready against several enemies. Writes the totals to the trace when combat ends. | beschrieben |
| DefenseAreaAbility(IAction, out IAction?) | Asks in this order: ScaleskinPvE, base.DefenseAreaAbility(). | abgeleitet |
| DefenseSingleAbility(IAction, out IAction?) | Asks in this order: ScaleskinPvE, base.DefenseSingleAbility(). | abgeleitet |
| DispelAbility(IAction, out IAction?) | Asks in this order: ScouringAshPvE, base.DispelAbility(). | abgeleitet |
| EffectiveNature(HornOrder) | Returns what the given horn spends One with Nature on: its setting, with Borrow falling back to Tempered Release and that to Neither when the action is disabled or not learned. Neither for any other horn value. | beschrieben |
| EmergencyAbility(IAction, out IAction?) | Asks in this order: ScaleskinPvE, HealingHornWhileFalling(), TemperedReleaseNow(), PartingBlowPvE, HealingTrickNow(), LeaveBeforePoison(), BeforeTheCall(), CallNextHornNow(), FamiliarTankSwapAbility(), base.EmergencyAbility(). | abgeleitet |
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
| GeneralAbility(IAction, out IAction?) | Asks in this order: BeastskinPvE, SeedsowerPvE, SnarlPvE, CallNextHornNow(), base.GeneralAbility(). | abgeleitet |
| GeneralGCD(out IAction?) | Asks in this order: CaptureOwed(), CaptureNow(), QuellingWavePvE, ShieldsplitterPvE, AxebladeBitePvE, SmashAxePvE, QuellingWavePvE, base.GeneralGCD(). | abgeleitet |
| GivesWayToHealer() | True when the next enemy is a boss, the current familiar's Trick does not heal and an unlocked familiar has one that does. Needs horn changes between fights to be on and Trick learned; false after such a retreat until combat starts. | beschrieben |
| HealerFamiliarHolds() | B2 (concept 01, A636): with no healer alive in the party, a familiar whose Trick heals stays out of the cycle while, without its healing, you would fall before relief comes - the enemies in combat falling, or another horn with a familiar … | 1× bestätigt |
| HealingHornWhileFalling(out float) | B2 (concept 01, "Danach wieder einer, der heilt", A639): while without healing you would fall before the enemies in combat do, the first ready horn, in the configured order, whose familiar's Trick heals - so one healing familiar follows … | 1× bestätigt |
| HealingTrickNow(out IAction?) | The healing or stopping Trick owed goes as soon as it is ready - not behind the axes, their wait for the finisher or your TP -, and Rallying Cheer when its TP are what the Trick lacks. | 1× bestätigt |
| HealingTrickOwed | The familiar out heals you with its Trick, and you need it: you are in danger, or without it you would fall before relief comes (A636). | 1× bestätigt |
| HeldForFinal(uint, List\<(BeastmasterPet Pet, int Position, uint Hp, uint Full, int Rank)\>, bool, int, CrucibleBoard.Enemy\[\], int, HornOption, uint) | Returns the familiars to keep off this fight's horns because a use here could leave them too weak for the final fight or a later interrupt. | beschrieben |
| Hits(float, bool, int) | The enemies an action reaches in the next fight: one for a single target or a boss, else the target and the measured share of the others (A1260). | 1× bestätigt |
| HoldingRate(uint, float) | A610: the HP a holder loses per second - measured while it held for at least a GCD, else the enemies' measured stream on the party (EnemyDanger, A541). | **verlässlich** |
| HornAvailable(HornOrder) | True when the player has the level and quest for the given battlehorn; false for any other horn value. | beschrieben |
| HornIsSafe(HornOrder) | Whether the familiar on \`horn\` heals or protects you, by what the player has: its Trick, or what the horn spends One with Nature on - and that only when it comes with the call (the recast reset of Battlehorn Mastery II and III, or the … | 1× bestätigt |
| HostileOf(IBattleChara?) | \`target\` when it is one of the enemies in combat, else null. | 1× bestätigt |
| InDanger | B2: you are in danger as the ability self-heal reads it (Second Wind: forecast to an instant heal under the line at which RSR heals you with abilities), or in the critical class. The judgement of this rotation, not of the base class. | 1× bestätigt |
| InterruptAbility(IAction, out IAction?) | Asks in this order: SoulCrushPvE, base.InterruptAbility(). | abgeleitet |
| IsBattlehorn(uint) | = id == FirstBattlehornPvE.ID \|\| id == SecondBattlehornPvE.ID \|\| id == ThirdBattlehornPvE.ID | abgeleitet |
| KeptOn(HornOrder) | = TrickHealsOnHorn(horn) ? HornKept.Healing : HornIsSafe(horn) ? HornKept.Protecting : WardsPartlyOnHorn(horn) ? HornKept.WardsPartly : HornKept.Neither | abgeleitet |
| LearnApproach(uint, string, float, string) | Rule 0: keeps the slowest approach of the kind in this area and says when it changes. | 1× bestätigt |
| LeaveBeforePoison(out IAction?) | Without the holds of the cycle: gone it is either way, only a few seconds sooner. While you are at your floor (K9 rule 1) it goes on covering you until it falls. | 1× bestätigt |
| LossPerUse(uint) | K11 (A710): what a use costs a familiar in \`battle\` - the most learned for that fight, without a measure there the largest of any use on this board in this session; 0 before any. | 1× bestätigt |
| MeasuredPart(BeastmasterPet, HornOrder, CrucibleBoard.Enemy\[\]) | K16 (A1225): the share of a familiar's estimated damage on this horn that its Trick and Release carry - their shares of familiar damage with the bonus of the weakness they strike, over all its sources with theirs (K1); 1 while the shares … | 1× bestätigt |
| MoveForwardAbility(IAction, out IAction?) | Asks in this order: base.MoveForwardAbility(). | abgeleitet |
| MoveForwardGCD(out IAction?) | Asks in this order: base.MoveForwardGCD(). | abgeleitet |
| NoteFamiliarOut() | A980: a familiar is out, before or in the fight. | 1× bestätigt |
| OpenTo(CrucibleBoard.Enemy\[\]?, CrucibleBoard.Ailment) | K5 (A589, A644): whether no enemy of the battle resists \`ailment\` by the sheet; true without a battle. | 1× bestätigt |
| OpenToStop(FamiliarProfile, CrucibleBoard.Enemy\[\]?) | K5 (A589): a stopping Release protects before a battle only when no enemy of it resists the stop by the sheet. | 1× bestätigt |
| Option(BeastmasterPet, HornOrder, bool, int, CrucibleBoard.Enemy\[\]?, uint) | What \`pet\` brings on \`horn\` before the next fight: whether it heals or protects you there (a stopping Release only before a pack, C1); whether it is the kind that covers that fight best - its Trick heals before a boss, its Tempered Release … | 1× bestätigt |
| PlanFinal(uint, List\<(BeastmasterPet Pet, int Position, uint Hp, uint Full, int Rank)\>, HornOption) | Works out which familiars the board's final fight would get on its horns and stores them in FinalTeam, FinalHealers, FinalBattle and FinalLossPerUse. Returns false, changing nothing, when the board has no known final fight. | beschrieben |
| PlayerHeldByEnemies() | A610: whether an enemy in combat attacks the player. | 1× bestätigt |
| PoisonBeforeGone | What the ticks take from the familiar before it could be gone, if it is sent off a GCD later: one GCD to the next weave window plus the measured time of a retreat (B6) - a GCD while none has been measured. | 1× bestätigt |
| PoisonForPotion | For the potion's mark (concept 21, items, rule 7): with another horn ready the retreat costs nothing, so no potion goes for the poison. | 1× bestätigt |
| PotencyOf(ActionID) | The first potency the effect text states (an axe: at the least TP; a finisher: on each enemy), 0 without one. | 1× bestätigt |
| PullTarget(IBattleChara, IBattleChara, bool, out IAction?) | Rule 4: the familiar holds your target, you have stood out of your reach of it for a GCD without closing in, you hold the pull's window (rule 0), and Snarl is ready by its arrival or does not come on this horn ( snarlOnThisHorn) - … | 1× bestätigt |
| PullWindowHeld(IBattleChara, IBattleChara, IBattleChara, bool) | Rule 0 for a pull: you hold until the relief that then comes. | 1× bestätigt |
| Reach | The reach of your basic attacks (Shieldsplitter, read from the game), hitbox to hitbox. | 1× bestätigt |
| Reached(IBaseAction) | = Math.Max(1, action.Target.AffectedTargets?.Length ?? 0) | abgeleitet |
| RecordFight() | Records what the fights in this area showed: the most enemies fighting at once in the last one, and whether you were in danger in any or dead. | beschrieben |
| RefreshFinalPlan() | K14 (A662): out of combat on a board, the final fight's plan again whenever what it weighs has changed - the team's HP, the feed, the largest loss of a use, a danger in this area -, so that the campsite and the shop read the plan the final … | **verlässlich** |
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
| SparedForFinal(IBattleChara, bool) | K11 (concept 21, "Zähnefletschen und Campsite nach Bedarf", A590): before the final fight, no Snarl on a familiar the final fight needs to heal or protect while its HP would not keep a loss for it - under Snarl it takes all that was yours … | 1× bestätigt |
| SpendTP(out IAction?) | The next use of the TP: an axe or a finisher, Trick, Rally or Rallying Cheer, or none while waiting is worth more. A step that cannot go for a GCD - out of reach, a familiar kept from acting - leaves the slot to the other side. | 1× bestätigt |
| StartStretchWithoutFamiliar(DateTime) | A975: a stretch without a familiar starts afresh - also where the familiar fell instead of being sent off. | 1× bestätigt |
| StoppingTrickOwed | A1258: the familiar out stops the enemies attacking you with its Trick, and you are in danger. | 1× bestätigt |
| StretchDetail(DateTime) | A975: what the stretch measured, for a stretch longer than a GCD; A980: whether it began at the pull, for any. | 1× bestätigt |
| TakeStep(BeastmasterTPPlan.Step, out IAction?) | Asks in this order: CompassAxe(), GaleAxePvE, SpinningAxePvE, MistralAxePvE, AvalancheAxePvE, Finisher(), TrickPvE, RallyPvE, RallyingCheerPvE. | abgeleitet |
| TemperedReleaseNow(out IAction?) | Asks in this order: TemperedReleasePvE\_47092, TemperedReleasePvE. | abgeleitet |
| TPRules() | What the plan needs of the sheets and effect texts, read once per level and familiar. | 1× bestätigt |
| TPState(in BeastmasterTPPlan.Rules) | Builds the start state of the TP plan from the live game: own and familiar TP, instincts, combo count, the running heart or finisher glow with its time left, and in how many weave slots Rally, Rallying Cheer, Avalanche Axe and Trick are … | beschrieben |
| TraceHorn(string) | One line per decision: the choice is asked every frame until the familiar is out. | 1× bestätigt |
| TraceLongestStand(DateTime) | A1257: beside the line of a stretch longer than a GCD, how long the player stood in one piece with a horn ready. | **verlässlich** |
| TraceState() | One line whenever that changes. On 02.11.2026 RSR called 28 horns in an hour with every rule built (b83dc3ce9) and no rule wrote a line or built the catalog; the files could not tell empty slots from a switch that was off. | 1× bestätigt |
| TrickHealsOnHorn(HornOrder) | Whether the familiar on \`horn\` heals you with its Trick - the one way of healing that lasts only while it is out. | 1× bestätigt |
| UpdateInfo() | Runs the per-frame upkeep of the Beastmaster rotation: capture, familiar hits, enmity, relief, poison and retreat tracking, Crucible items and familiar revival as far as switched on, TP recording on a board, and the fight counter. | beschrieben |
| UpdateServices() | A576: what happens between fights, RSR on or off - "Turn off after combat ends" turned RSR off 30 s after each fight, and the Crucible's horn screen, team screen, campsite and shop came later; none of them ran. | 1× bestätigt |
| WaitsForNature(OneWithNatureOrder) | Returns whether the familiar out still waits for the use its horn spends One with Nature on: true for Tempered Release, for Borrow unless this horn's own Kinship runs, false on Neither or without One with Nature. | beschrieben |
| WardsAttackersElement(FamiliarProfile) | In the fight: one of the enemies fighting now does. Outside the Crucible no element is known. | **verlässlich** |
| WardsElementOf(FamiliarProfile, CrucibleBoard.Enemy\[\]?) | Before a battle: an enemy of it strikes with an element this Release takes a share off. | 1× bestätigt |
| WardsPartlyOnHorn(HornOrder) | C4 (A644, A1239, A1242): the horn's Release comes with the call and keeps off a part of the damage no source puts a figure on: it lowers the attackers' accuracy, where that lands, or on a board takes 15 % off an element one of them strikes … | 1× bestätigt |
| WatchChargeHeld() | Traces why Shield Charge stands ready with more than one enemy within reach and does not go, with the values at that moment: a line each time the kind of reason changes, so a kind that comes back is written again. | beschrieben |
| WatchHand() | A change of the horns that RSR did not send is his: it stays until the next fight ends. | 1× bestätigt |
| WeaveSlot | The plan counts in weave slots, two to a GCD. | 1× bestätigt |

## BST_Reborn.BeastmasterState

What the horn choice and Capture read (concept 01, "Zustandszeile", A489). (1× bestätigt)

[BST_Reborn.cs](../../RotationSolver/Rotations/Limited/Beastmaster/BST_Reborn.cs)

## BST_Reborn.EnmityNote

The kinds of enmity events written to the trace; each has its own memory of last subject and time, so the same note is not repeated every frame. (beschrieben)

[BST_Reborn.Enmity.cs](../../RotationSolver/Rotations/Limited/Beastmaster/BST_Reborn.Enmity.cs)

## BST_Reborn.HornKept

What a familiar on a horn does for you, in the order B3 keeps it out at equal value: the healing of a Trick lasts only while it is out, the protection of a Release or Borrow runs on after it left. (1× bestätigt)

[BST_Reborn.Healing.cs](../../RotationSolver/Rotations/Limited/Beastmaster/BST_Reborn.Healing.cs)

## BST_Reborn.HornOption

A familiar on a horn, as the choice weighs it; on a Crucible board with the share of its HP left (1 elsewhere). A637: \`Lasts\` - its HP stand above the largest loss of one use measured on this board (always outside the Crucible). (1× bestätigt)

[BST_Reborn.cs](../../RotationSolver/Rotations/Limited/Beastmaster/BST_Reborn.cs)

## BST_Reborn.HornPlanKey

What the choice reads; a new plan only when one of these changes. (1× bestätigt)

[BST_Reborn.cs](../../RotationSolver/Rotations/Limited/Beastmaster/BST_Reborn.cs)

## BST_Reborn.HornPlanScore

Holds a horn plan's score, compared in this order: required familiars that heal or protect; places filled by one that wards part of the damage; the kind fitting the fight; an interrupter; more that outlast a use; damage; after a danger more that heal or protect; familiars kept; more that heal or protect; healing Tricks; HP; rank. (beschrieben)

[BST_Reborn.cs](../../RotationSolver/Rotations/Limited/Beastmaster/BST_Reborn.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| CompareTo(HornPlanScore) | Orders two horn plans by criteria in fixed priority: required healers or protectors, partial protection, kin that fits, interrupt, familiars that outlast a use, damage, then safety, kept horns, healing, HP and rank. | beschrieben |

## BST_Reborn.SnarlWhy

One of Situation, Floor, Window, Arrival. (abgeleitet)

[BST_Reborn.Enmity.cs](../../RotationSolver/Rotations/Limited/Beastmaster/BST_Reborn.Enmity.cs)

## BST_Reborn.TankSwapMode

One of Thresholds, Dynamic. (abgeleitet)

[BST_Reborn.cs](../../RotationSolver/Rotations/Limited/Beastmaster/BST_Reborn.cs)

## CrucibleGoal

K7, "Ziel des Laufs" (concept 21, A804): what a Crucible run plays for - the team RSR recommends follows it (A806: the goals differ in the team alone - on the board every goal plays safe, then for the highest score). Stored by name in the rotation's settings. (1× bestätigt)

[BeastmasterCrucibleTeam.cs](../../RotationSolver/Rotations/Limited/Beastmaster/BeastmasterCrucibleTeam.cs)

## FamiliarProfile

What a familiar brings, read from the game's sheets at the player's synced level: its Trick (the instinctual skill Trick orders) and its Tempered Release, their shape and potency, and whether it heals or protects you (concept 01, "Begleiter nach Lage", A485). (**verlässlich**)

[BeastmasterFamiliars.cs](../../RotationSolver/Rotations/Limited/Beastmaster/BeastmasterFamiliars.cs)

## HornOrder

One of None, FirstBattlehorn, SecondBattlehorn, ThirdBattlehorn. (abgeleitet)

[BeastmasterRotation.cs](../../RotationSolver/Rotations/Limited/Beastmaster/BeastmasterRotation.cs)

## KinshipBorrowed

The gauge value of a borrowed kinship, combining the kin's action with the horn it was borrowed from; used only as text in the debug display. (beschrieben)

[BeastmasterRotation.cs](../../RotationSolver/Rotations/Limited/Beastmaster/BeastmasterRotation.cs)

## OneWithNatureOrder

One of Neither, Tempered, Borrow. (abgeleitet)

[BeastmasterRotation.cs](../../RotationSolver/Rotations/Limited/Beastmaster/BeastmasterRotation.cs)

## TempGauge

The Beastmaster job gauge at fixed byte offsets, superseded by the gauge from ClientStructs; reachable only through two obsolete properties. (beschrieben)

[BeastmasterRotation.cs](../../RotationSolver/Rotations/Limited/Beastmaster/BeastmasterRotation.cs)
