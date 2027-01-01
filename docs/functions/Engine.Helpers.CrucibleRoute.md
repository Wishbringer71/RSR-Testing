# Engine.Helpers.CrucibleRoute

<!-- Written by function_docs.py; changes here are overwritten. -->

Ein Typ aus Engine.Helpers.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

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
| CampsitesAhead() | K13 (A669): the fewest campsites on any way from where the run stands to the final fight - the campsites every way passes; the space it stands on counts while it is not done, a random space that can become one does not. | beschrieben |
| CanBe(Node, Space) | = node.Kind == kind \|\| (node.Kind == Space.Random && node.Options.Exists(o =\> o.Kind == kind)) | abgeleitet |
| CheckGround(Board, int, Space) | A window of kind opened, and of the spaces ahead only space fits it: a ground that puts the player on one that cannot be of that kind contradicts the game and is not read again for this board. | 1× bestätigt |
| Current | The space RSR follows the run on: the last battle, or a campsite, shop or treasure opened after it; -1 unknown. | 1× bestätigt |
| CurrentDone | Whether the space RSR follows the run on is done: a campsite, shop or treasure as soon as its window opened, a battle once a fight ran and ended after its horn screen named it (concept 21, K10 "Weg", "Wann"; A656). | 1× bestätigt |
| EnemyBattlesAhead() | K13 (A671): the battles of the enemy spaces - the ones a player may flee - on the shortest way from where the run stands to the final fight, as FightsAhead takes it; the space it stands on counts while it is not done. | beschrieben |
| FewestAhead(Func\<WayAhead, int\>) | K13: the way from where the run stands to the final fight on which measure is smallest, the first of equal ones; the space the run stands on counts while it is not done. Null while the board or its ways are unknown. | beschrieben |
| FightsAhead() | The fights on the shortest way from where the run stands to the final fight, the final fight included (concept 21, K13, A656): normal ones (an enemy, a random space that can be a battle) and heavy ones (elite, boss). | beschrieben |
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
| OfBoards\`1(string, Func\<RawSubrow, T\>) | Every row of a subrow sheet with what read takes from each of its subrows, in their order. | beschrieben |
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
