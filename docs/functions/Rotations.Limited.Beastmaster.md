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

## BeastmasterRotation.CaptureWatch

An enemy in combat that would be a familiar the player lacks, followed until it falls (A2's trace, A523); when RSR last chose Capture on it (A528); the health it held just before the first Capture (A1749). (beschrieben)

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

Z29 (A1062): of the runs counted for a board at a team's rank step or below, how many the team would have won, the points their falls left on average over those won, and whether only runs played counted, none replayed (a run lost with a smaller team than the board holds turns the replays off). (beschrieben)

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

## BeastmasterRotation.StatedStats

The stats an item's text changes, as shares; what lowers the damage taken counts as positive (A830). (beschrieben)

[BeastmasterCrucibleShop.cs](../../RotationSolver/Rotations/Limited/Beastmaster/BeastmasterCrucibleShop.cs)

## BeastmasterRotation.TeamCandidate

K7: a familiar the team recommendation weighs - what it hits, whether it heals or protects, its rank on this board. (**verlässlich**)

[BeastmasterCrucibleTeam.cs](../../RotationSolver/Rotations/Limited/Beastmaster/BeastmasterCrucibleTeam.cs)

## BeastmasterRotation.TeamHealth

K7 (A807, A1758): what a team's losses on this board are weighed with - each candidate's HP there, the HP per point of vitality the team screen shows, and per weakness by what share the fights take longer while nobody hits it. (beschrieben)

[BeastmasterCrucibleTeam.Best.cs](../../RotationSolver/Rotations/Limited/Beastmaster/BeastmasterCrucibleTeam.Best.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| HitBy(List\<TeamCandidate\>, int, uint) | Whether one of the first count of team hits element. | beschrieben |
| Longer(List\<TeamCandidate\>, int) | Returns the factor by which the measured losses count for the first count of team: one plus the share each weakness of the board that none of them hits adds to the fights. | beschrieben |
| MissedBy(List\<TeamCandidate\>) | Counts the board's weaknesses none of the team hits while a familiar outside it would. | beschrieben |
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
| Close(ref State, float, float, int, in Rules, bool) | The combo a skill completes, and what it leaves: a stack for its side, its heart, one more combo in the chain. A Universality takes the finisher's heart away and leaves none: the chain ends with it. | beschrieben |
| EndChain(ref State) | Ends the combo chain of a planned state: no heart, no combos counted, no glow. | beschrieben |
| FactorOfAxe(in State) | The axe that follows a heart clockwise completes an intentional combo; no axe follows a finisher's. | 1× bestätigt |
| FactorOfTrick(in State, in Rules) | = state.Heart is \>= 0 and \< Affinities && rules.TrickAffinity == (state.Heart + 1) % Affinities ? Intentional : Instinctive | abgeleitet |
| Next(Way, in State, in Rules) | Returns the next step of the TP plan under the given strategy (stacks, pairs or alone), or Wait when that step is not ready in this state. | beschrieben |
| Pairs(in State, in Rules) | For the present combo: the weaker skill opens and the stronger completes, and a refill carries the chain on when neither side has the TP. | 1× bestätigt |
| Play(ref State, Step, in Rules) | Plays one step: the damage in potency, and the state one weave slot later. | beschrieben |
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

## BST_Reborn.BeastmasterState

What the horn choice and Capture read (concept 01, "Zustandszeile", A489). (1× bestätigt)

[BST_Reborn.Trace.cs](../../RotationSolver/Rotations/Limited/Beastmaster/BST_Reborn.Trace.cs)

## BST_Reborn.EnmityNote

The kinds of enmity events written to the trace; each has its own memory of last subject and time, so the same note is not repeated every frame. (beschrieben)

[BST_Reborn.Enmity.cs](../../RotationSolver/Rotations/Limited/Beastmaster/BST_Reborn.Enmity.cs)

## BST_Reborn.HornKept

What a familiar on a horn does for you, in the order B3 keeps it out at equal value: the healing of a Trick lasts only while it is out, the protection of a Release or Borrow runs on after it left. (1× bestätigt)

[BST_Reborn.Healing.cs](../../RotationSolver/Rotations/Limited/Beastmaster/BST_Reborn.Healing.cs)

## BST_Reborn.HornOption

A familiar on a horn, as the choice weighs it; on a Crucible board with the share of its HP left (1 elsewhere). A637: \`Lasts\` - its HP stand above the largest loss of one use measured on this board (always outside the Crucible). (1× bestätigt)

[BST_Reborn.HornPlan.cs](../../RotationSolver/Rotations/Limited/Beastmaster/BST_Reborn.HornPlan.cs)

## BST_Reborn.HornPlanKey

What the choice reads; a new plan only when one of these changes. (1× bestätigt)

[BST_Reborn.HornPlan.cs](../../RotationSolver/Rotations/Limited/Beastmaster/BST_Reborn.HornPlan.cs)

## BST_Reborn.HornPlanScore

Holds a horn plan's score, compared in this order: required familiars that heal or protect; places filled by one that wards part of the damage; the kind fitting the fight; an interrupter; more that outlast a use; damage; after a danger more that heal or protect; familiars kept; more that heal or protect; healing Tricks; HP; rank. (Concept 01, B5; A637.) (beschrieben)

[BST_Reborn.HornPlan.cs](../../RotationSolver/Rotations/Limited/Beastmaster/BST_Reborn.HornPlan.cs)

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

What a familiar brings, read from the game's sheets at the player's synced level: its Trick (the instinctual skill Trick orders) and its Tempered Release, their shape and potency, what the Trick adds on an enemy in Deep Freeze, and whether it heals or protects you (concept 01, "Begleiter nach Lage", A485). (beschrieben)

[BeastmasterFamiliars.cs](../../RotationSolver/Rotations/Limited/Beastmaster/BeastmasterFamiliars.cs)

## HornOrder

One of None = 0, FirstBattlehorn = 1, SecondBattlehorn = 2, ThirdBattlehorn = 3. (abgeleitet)

[BeastmasterRotation.cs](../../RotationSolver/Rotations/Limited/Beastmaster/BeastmasterRotation.cs)

## KinshipBorrowed

The gauge value of a borrowed kinship, combining the kin's action with the horn it was borrowed from; used only as text in the debug display. (beschrieben)

[BeastmasterRotation.cs](../../RotationSolver/Rotations/Limited/Beastmaster/BeastmasterRotation.cs)

## OneWithNatureOrder

One of Neither = 0, Tempered = 1, Borrow = 2. (abgeleitet)

[BeastmasterRotation.cs](../../RotationSolver/Rotations/Limited/Beastmaster/BeastmasterRotation.cs)

## TempGauge

The Beastmaster job gauge at fixed byte offsets, superseded by the gauge from ClientStructs; reachable only through two obsolete properties. (beschrieben)

[BeastmasterRotation.cs](../../RotationSolver/Rotations/Limited/Beastmaster/BeastmasterRotation.cs)
