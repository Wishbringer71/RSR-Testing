# Engine.Helpers.GazeWatch

<!-- Written by function_docs.py; changes here are overwritten. -->

Ein Typ aus Engine.Helpers.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

## GazeWatch

Gazes that reach the player, whether an action would look into one, and turning away before one lands (concept 03, "Nicht in einen Blick drehen", "Zeitraum und Wegdrehen" and "Umkehrung und Auge zur Laufzeit", A770, A772, A774, A776). An action that needs to face its target turns the player towards it when pressed, and the player keeps that heading; a gaze hits whoever looks at its eye as it lands, an inverted gaze whoever looks away. Every gaze is an eye with a place, a sense and the seconds left, from five sources: casts: the sheet's gaze mark, BossModReborn's lists (GazeActions) and the names of either, the eye at the cast's location as BossModReborn places it, else at the caster; statuses on the player whose text names the enemy to look at or away from (Nymeia's Arcane Attraction); "look" and "no look" markers on the player (the Windurst alliance raid's last boss), the eye at the largest enemies casting; a party member whose status makes them the eye when it expires (Glassy-eyed); the directions BossModReborn forbids and RSR does not know itself (GazeWatch.Directions): kept clear of, never turned for alone and never learned from. It works without BossModReborn running. (beschrieben)

[GazeWatch.Directions.cs](../../RotationSolver/Engine/Helpers/GazeWatch.Directions.cs) · [GazeWatch.Markers.cs](../../RotationSolver/Engine/Helpers/GazeWatch.Markers.cs) · [GazeWatch.cs](../../RotationSolver/Engine/Helpers/GazeWatch.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| ActionName(uint) | Returns the action's name in the client's language, kept per id; empty when the sheet has no such row. | beschrieben |
| AddArc(float, float) | Adds the arc from \<start\> to \<end\> (shorter than a full turn) on \[0, 2π), split where it wraps. | 1× bestätigt |
| AddCasts() | Adds each enemy cast that is a gaze and reaches the player to this frame's gazes, with its eye at the cast's place if ground-targeted, else at the caster. Also notes when the bar of every enemy cast ends, gaze or not. | beschrieben |
| AddDirections(IBattleChara, float) | Adds each direction BossModReborn forbids that no gaze known here covers, as an eye one yalm away on its centre. Called after RSR's own sources and before their distrust, so that a gaze RSR let go of does not come back this way. | beschrieben |
| AddLandings(float) | A786: a cast gaze whose bar ended stays due, at no seconds left, until its packet (Landed), its caster is gone, or the longest delay measured in this zone plus the lead has passed. | beschrieben |
| AddMargins(IBattleChara, float) | A789: the angle by which the player's and each eye's movement over the last frame, carried over the lead and the zone's longest delay to the packet, can shift a gaze's edge; 0 while both stand and for a direction BossModReborn forbids. | beschrieben |
| AddMarkers(float) | Adds the gazes of the look and no-look markers on the player: matches each marker to the largest enemies whose cast ends with it, keeps those as its eyes and drops markers past their time. | beschrieben |
| AddMemberEyes(IBattleChara, Texts) | A party member whose status makes them the eye for everyone else when it expires (A776). | **verlässlich** |
| AddPlayerStatuses(IBattleChara, Texts) | A status on the player whose text names the enemy to look at or away from when it expires (A776). | 1× bestätigt |
| AnyPending() | Whether a gaze RSR knows itself is due on the player: walking turns the figure (concept 02, A928). | beschrieben |
| AreaTargeted(uint) | True when the sheet marks the action as targeting a place on the ground, kept per id; false for an unknown action. | beschrieben |
| BarEndsAhead(IBattleChara) | How long before it resolves this cast's bar ends: the zone's longest delay from a bar's end to its packet, and before one is measured what the cast itself states - its time on the sheet less the bar the game shows (concept 03, A1320). | 1× bestätigt |
| CastAim(IBattleChara, out float) | The direction of the player's own cast while it still needs it: an oriented spell the game has not taken yet (ResponseSourceSequence, as MovementLock reads it), towards its target or its place. | 1× bestätigt |
| CheckTurnHeld(IBattleChara, float) | Checks whether the facing RSR set last frame was undone, without the player moving, into one that looks into a gaze again; if so, every action that faces waits until that gaze resolves, with one trace line per gaze. | beschrieben |
| Close(int) | Ends the wait of a judged gaze, and with it that RSR turned for it: the enemy's next cast of the same gaze is a new one. | beschrieben |
| CloseAvoided(float) | Marker, status and member gazes RSR acted on: while the gaze is seen its deadline moves on with it; once it is gone, without harm from any enemy within the longest delay measured in this zone plus the lead, it passed (A809, sixth review … | beschrieben |
| CloseWindow(float) | The seconds after a marker, status or member gaze is gone within which its packet may still come: the longest delay measured in this zone plus the lead, else a frame (A809). | beschrieben |
| Describe(Gazer) | Returns the trace text on where a gaze comes from: a cast, a status on the player, a status on a party member, a direction BossModReborn forbids or a head marker. The name stays empty when the figure is gone. | beschrieben |
| Difference(float, float) | The signed difference a - b, folded into (-π, π\]. | 1× bestätigt |
| DirectionLead() | How long before it counts a direction only BossModReborn knows holds actions where RSR does not turn for it: the lead alone, as a module may name it many seconds ahead, and with turning away off a GCD more, in which the player turns. | beschrieben |
| DropDirections() | Takes the directions only BossModReborn knows out of this frame's gazes; true when there were any. | beschrieben |
| EndFight() | What a fight registered ends with it (A809, seventh review, M2): called where RSR measures the fight's end every frame (ActionUpdater), whether RSR is on or not - after a wipe RSR switches itself off, and an open registration was read as … | 1× bestätigt |
| EnglishName(uint) | Returns the English singular name of an enemy name id, kept per id; empty when the sheet has no such row. | beschrieben |
| EyeNames(List\<IBattleChara\>) | Returns the names of the given figures with the action id each is casting, separated by commas, for the trace. | beschrieben |
| Face(float) | As BossModReborn turns (ActionManagerEx.FaceDirection): the game's own facing call, with "Auto face target" on for the call and set back after it. | 1× bestätigt |
| Find(ulong) | Returns the gaze with this key among those last built (\_gazers) and the casts whose bar ended and that wait for their packet; null when none has it. | beschrieben |
| GazeNamesOfBoth(Lumina.Excel.ExcelSheet\<Lumina.Excel.Sheets.Action\>, HashSet\<string\>) | Inverted names that a normal gaze also carries. | 1× bestätigt |
| Gazers() | Every gaze on the player with its eye and the seconds left, once per frame, the directions BossModReborn forbids and RSR does not know included; empty out of combat. | beschrieben |
| Harmed(ActionEffectSet, ulong) | A harmful status on \<targetId\> in the packet - a gaze works through its status (Doom, Stone, Paralysis). | 1× bestätigt |
| Idle() | Each update RSR does not run (A809, eighth review): the gap between two updates, which lengthens the lead, starts anew - after a pause in the fight it was the pause's length. | 1× bestätigt |
| IsDirection | = static gazer =\> gazer.From == Origin.Module | abgeleitet |
| IsKnown(DataCenter.BmrDirection, IBattleChara, int, float) | Whether one of RSR's own gazes - the first \<own\> of the list - is this direction: its centre lies on the eye, for an inverted gaze opposite it, and both end together. BossModReborn counts to the effect, RSR to the end of the bar. | beschrieben |
| KindOf(uint) | Returns what the action is: BossModReborn's runtime-built gazes first (none), then its inverted and normal lists, the sheet's gaze mark, and, only for an action without a cast mark and a ground area, the name of a gaze or inverted gaze; a … | beschrieben |
| Landed(ActionEffectSet, ulong, uint) | A786: a cast gaze's own packet ends its wait, and RSR writes who it hit and whether they faced the eye as RSR places it - a hit on someone who faced away says the sense or the eye is wrong, before it costs the player. | 1× bestätigt |
| LandsIn() | Seconds until the next gaze on the player lands; float.MaxValue without one (concept 03, A1396). A direction only BossModReborn knows is left out: the callers ask for BossModReborn's own walking, which minds it. | beschrieben |
| LayForbidden(IBattleChara, float, float) | Fills the forbidden arcs, sorted by their start: what every gaze landing within the lead bars, its margin and the measured edge included, as angles from the given origin on one turn. | beschrieben |
| Lead() | The lead before a gaze lands from which RSR holds actions turning into it and turns the player away: the longest delay to the server's answer measured in this zone plus a frame. | 1× bestätigt |
| Learn(Pending, string, bool) | The one rule of learning (A809, concept 03, "Lernen und gestufter Rückfall"), per gaze for the build: nothing learned yet - RSR only holds for it, or leaves it where the packet refutes RSR's eye and sense, which for a cast is also kept … | beschrieben |
| LearnKey(Gazer) | What a failure is learned under: the gaze itself - a cast's row, a marker's kind, a status's id. | 1× bestätigt |
| LearnKey(Origin, uint) | = (ulong)(uint)HashCode.Combine(from, id) | abgeleitet |
| Live(ulong) | The figure behind an id held past its frame, from the object table; null once it is gone (A827, concept 03, "Dritte Invariante"). | 1× bestätigt |
| LookAtText() | Matches a status text that punishes looking at a named enemy when the effect expires - a normal gaze - and captures the enemy's name. | beschrieben |
| LookAwayText() | Matches a status text that punishes looking away from a named enemy when the effect expires - an inverted gaze - and captures the enemy's name. | beschrieben |
| LookMarker() | A head marker's effect: vfx/lockon/eff/\<name\>.avfx; "\_no\_lk\_" is the marker to look away, "\_lk\_" to look at, and "\_\<n\>s\_" its seconds (Lockon 680 and 681, the only two the sheet names so). | 1× bestätigt |
| MeasuredLead() | The longest delay to the server's answer measured in this zone plus the time between two updates; infinite without a measure. Also the lead of the facing hold before a forced march (A1007). | 1× bestätigt |
| MemberEyeText() | Matches the text of a status that makes its bearer send out a petrifying attack in all directions, so the bearer is an eye. | beschrieben |
| MissesWhoLooksAway(uint) | Checks whether a cast of this action misses whoever looks away: one read as a normal gaze, unless RSR leaves that gaze alone - a packet refuted the reading in this game version, or it hit a second time in this session while RSR only held … | beschrieben |
| NearestNamed(IBattleChara, string) | Finds the living enemy-side figure with this English name, ignoring case, that is nearest to the player; null when none is there. | beschrieben |
| NoteLandingDelay(ulong, uint) | A786: the seconds from a cast's bar end to its packet, the longest in this zone. | beschrieben |
| NoteVfx(VfxNewData) | A visual effect created on a figure (Service.ActorVfxCreateDetour): a "look" or "no look" marker on the player is remembered here, so no frame walks the effect queue (A789). | 1× bestätigt |
| ObserveLanding(ActionEffectSet) | An enemy's effect packet (A783, A786). | beschrieben |
| OrFrame(float) | The lead, or one frame while none is known: without a measured delay, and with turning away off. | beschrieben |
| OthersRefuted(ActionEffectSet, ulong, ulong, uint, string, DateTime, bool, ulong) | A809: for the related cast gazes the packet is not the own packet of, it refutes only where it refutes every one of them that is still seen. | **verlässlich** |
| PrepareFacing(Vector3, float, out bool) | Prepares the facing for an oriented action while a gaze is within the lead: keeps a safe one with the target in the action's cone, else turns to the middle of the cone's widest safe stretch, and switches Auto face target off, returning its … | beschrieben |
| PrepareFacingFor(uint, ulong, Vector3\*, out bool) | Where the game runs an action (ActionManagerEx.UseActionLocation, A786): RSR's own press, the game's queue and the player's own press alike. For an action that faces its target, PrepareFacing; null otherwise. | 1× bestätigt |
| ReadTexts() | Reads the names of gaze casts and the statuses about looking from the English sheets. A name that both a normal and an inverted gaze carry is kept in neither name set, only in the list of all inverted names. | beschrieben |
| Refuted(ActionEffectSet, Gazer, ulong) | A791, A813: whether the packet refutes RSR's eye and sense: others it hit faced the safe way as RSR places it, and none faced into it. Without others hit nothing refutes it. | 1× bestätigt |
| Related(Pending, ulong, uint, string, DateTime) | A809: a packet belongs to a pending gaze when it is the gaze's own cast, a cast of the same name (a helper resolving it), or - for a marker, status or member gaze - any enemy packet from its deadline on, a frame early (sixth review, M4 … | 1× bestätigt |
| RestoreFacing(uint?) | Puts "Auto face target" back after PrepareFacing. | 1× bestätigt |
| SafeFacing(IBattleChara, float) | The facing to turn to within the lead: near the running cast's or the target's direction, else the middle of the widest safe gap; null when none is safe. | beschrieben |
| SafeFor(float, IBattleChara, float) | True when a player facing this rotation is safe from every gaze that lands within the given seconds, movement margin included. | beschrieben |
| SafeNear(IBattleChara, float, float, float) | Returns the rotation in radians at the middle of the widest safe stretch within the half width around the centre, against every gaze that lands within the given seconds; null when no safe rotation lies there. | beschrieben |
| SafeRotation(IBattleChara, float) | Returns the middle of the widest safe gap among the gazes within lead, which keeps the most room to every eye; null when none is safe, and also when no gaze falls within lead. | beschrieben |
| SecondHit(ulong) | A809: a hit counts as the second only after the first failure's mechanic has resolved - within the longest delay to the packet plus the lead after it, a packet belongs to the same mechanic (#3281 and #3499; two eyes of a marker). | beschrieben |
| StartsIn(bool) | Seconds until the game runs an action pressed now: the rest of the animation lock, for a GCD also the rest of the GCD - pressed earlier, the game queues it (A786). | 1× bestätigt |
| Survived(Pending, string) | Writes the trace line for a gaze RSR acted on that passed without harm: 'avoided' where RSR turned for it, else 'held' - after an earlier failure, with turning off, without a measured lead or with no turn needed. | beschrieben |
| TargetAim(IBattleChara, out float) | The direction of the player's current enemy target, which the next attacks face. | 1× bestätigt |
| Texts\_() | Returns the gaze texts read from the sheets, or null until they are there: the first call starts reading them in the background, and a failed read is only logged here. | beschrieben |
| TurnAway() | Turns a player who faces into a gaze due within the lead: to the middle of the widest safe stretch near the running cast's or the targeted enemy's direction, else of the widest safe gap overall. | beschrieben |
| TurnDueWithin(float) | Whether the player has to turn for a gaze that lands within window seconds: he faces into it now. A turn ends a channel like a step (concept 03, "Kanalbeginn"). | beschrieben |
| TurnsIntoGaze(Vector3, float, float, bool, float) | Checks whether an action must wait because of a gaze landing within the lead plus keeps seconds, counted from when it goes off: with turning on, where no safe facing lies within its cone around towards; without it, where it faces into the … | beschrieben |
| Unsafe(float, IBattleChara, Gazer, bool) | Whether facing \<rotation\> looks into \<gazer\>: within its half width of the eye for a gaze, outside it for an inverted one. | beschrieben |
| Watch(Gazer) | A809: a gaze RSR acted on waits for its judgement, whatever its origin and whether it is trusted or only holds - once while it is pending, so a status that comes again in the fight is watched again. | beschrieben |
| Watch(List\<Gazer\>, float) | A783 (concept 03, "Lernen und gestufter Rückfall"): every gaze within the reach when RSR turned, chose a facing or refused an action. | 1× bestätigt |
| WidenMarkers(IBattleChara, float) | Widens the gaze of every marker to look away from to what is known to be safe, as long as a safe direction is left then; otherwise they keep the width of a cast gaze. A marker to look at keeps its width: within it nobody was hit. | beschrieben |
