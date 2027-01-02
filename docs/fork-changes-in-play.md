# What this fork does differently in a fight

The whole distance from upstream **7.5.8.37**, as of release `7.5.8.37+wsh1`. What a single release changed is in
[`fork-changes-since-last-release.md`](fork-changes-since-last-release.md), which is the text of the release
description; this document is the standing picture and takes each release's text over once it has shipped.

Settings are named as they appear in the configuration, and where a change sits behind a switch
its default is given; without that note it takes effect immediately. A setting starts at the value
that plays better, so the new rules are in use rather than waiting to be found. A job setting you
never changed takes the current default; a general setting is stored with your configuration once
saved, so there it keeps the value you had. An entry marked **Confirmed in play** was seen working
in a fight; the others are established in the code and compiled.

## Party mitigation answers raidwides

`Skip mitigation for small area casts` spares the cooldown when an area hit is too small to
matter. It asked one question only — would this hit push anyone to where healing is called for —
and a healthy party answered no to almost every raidwide, so Addle and Radiant Aegis stopped going
out on Summoner. Mitigation is meant to throttle the damage *before* a need to heal appears.

An area action costing **25 % of maximum health or more** is a big hit whatever the party's
health. The figure is read from the effect texts — it is what the largest barrier in the game
absorbs — not set by hand. Below it the buffer comparison decides, so small repeated ticks cost no
cooldown while the party is healthy. A BossModReborn raidwide that appears together with the start of
such a small cast does not open the area defence while the cast runs; one with any other cast beside
it, an unmeasured one, or one left when the cast ends is answered as before. Hits and heals above 65,535 points are read in full; before,
the low 16 bits only, and a raidwide that hit a tank harder than that could be rated small.

-  **An interruptible cast can be mitigated too** —
  `Mitigate a big area cast even when it is interruptible`, **on by default**. Area questions drop
  interruptible casts, because those are meant to be interrupted. In a dungeon where nobody does —
  and a Summoner has no interrupt — the hit lands unanswered. A cast measured at the large-barrier
  figure raises the defence anyway, within a GCD of landing.
- **A predicted mitigation is not spent on the small hit before the big one** — `Hold a predicted mitigation while a
  small cast is running`, **on by default**. BossMod gives the timing of the next event, not its size, so in an
  opening with a small cast ahead of a heavy one the barrier is eaten by the first. It waits only while the small area
  cast BossMod's prediction came with is running; any other small cast on screen holds nothing back, neither Rampart
  nor the big tank cooldowns before a tankbuster. Two small raidwides landing together count as one big one, and if a
  larger hit lands during such a hold, RSR no longer holds for that cast.
- **Area casts of invisible helpers count.** Many raidwides are cast by untargetable helpers, or by
  a boss off the field — Shinryu's Meteor Impact comes from five light spheres, each hitting the
  whole party. The area recognition reads untargetable enemies too while they cast an action on the
  AoE list, so such a raidwide opens the defence without a BossModReborn module. Their listed
  tankbusters and knockbacks are read the same way: a tankbuster a helper casts at the tank opens the
  tank's defence and gets a tankbuster plan, a knockback gets Arm's Length or Surecast without a module.
- **Area defence asks whether the party is hit; your own cooldowns ask whether you are.** Whom a
  cast from the AoE list reaches is read from the game data's shape: a single-target action with a
  cast range reaches only its target, a circle cast at a player is measured around that player, a
  line only reaches what lies inside its width, and a circle around the caster is measured from the
  caster's centre, as BossModReborn draws it (a large boss's hitbox used to be added, so a 10-yalm
  point-blank reached players 18 yalms away). Ground-targeted circles, cones and charges are still
  measured from the caster: the game data does not state where they land or how wide they open. The
  area defence opens party mitigations when the hit reaches you or at least two party members.
  Defences that protect only you — Rampart, Damnation, Raw Intuition, Arm's Length, a barrier on
  yourself, Radiant Aegis, Tempera Coat, Samurai's Tengentsu and Third Eye — go out only when the hit
  that opened the defence reaches you, in the area and the single-target defence alike and for every
  job, so a tankbuster circle on the tank no longer spends a Summoner's Radiant Aegis. Help for others
  stays: Reprisal, Shake It Off, Intervention and Heart of Corundum on the tankbuster's target are not
  held back. Your own area defence command — "Def AoE" in the control window or the defence macro —
  is not second-guessed: it casts a self-only defence even when RSR does not see the hit reaching you.
- **BossModReborn's raidwides count where they reach you or your party.** BossModReborn calls more
  than raidwides "raidwide": towers, baits, spreads and charges on single players carry the same type,
  and each prediction names whom it hits. Where RSR can read that list (the prediction is the next
  one), a raidwide that reaches neither you nor more than one party member opens nothing, and one that
  reaches the party but not you spends no defence that protects only you. Where BossModReborn names
  nobody (its timeline, or another prediction comes first), the raidwide counts as hitting everyone.
- **Markers count only on you or your own party** (Duty Support companions included); a stack
  marker in another alliance group no longer opens your mitigations. A spread marker counts only when it
  sits on you: in M9 (Vamp Fatale, normal and Savage) Aetherletting's spread on another member no longer
  spends your self-only protection, and party mitigation reads it as before.
- **Skip area defence for casts that missed you** — **on by default**. An area cast that landed last time without
  reaching you, and hit fewer than two others, does not open your area defence the next time; once it reaches you
  again, it counts again. A cleave that misses you but keeps hitting the tank and the melee opens Sacred Soil,
  Reprisal or Addle; shields that protect only you stay in reserve. Blocked, parried, absorbed or taken under
  invulnerability counts as reaching you. Healing ahead and the party's threat check are unaffected. Some listed casts
  land only on their caster and hurt nobody, and the hit comes under the same name right after, often from an
  invisible helper: a same-named hit on the party after such an empty landing counts as that landing, both for whether
  the cast reached you and for how hard it hits. A wind-up that nothing follows stays skipped.

- **Party mitigation takes turns over small area attacks** — `Spread Reprisal and the party mitigation over a run of
  area attacks`, **on by default**. White Mage, Astrologian, Scholar, Sage and the tanks (Reprisal and their party
  tool) take turns: the second waits while the first still works — a barrier until it is used up —, so two area
  attacks in a row each get one. Both go together when a member is in danger or the attack, as measured, would put an
  unprotected member there. Before an area attack that takes 25 % of max HP or more, as measured, every ready tool
  goes out.
- **Enemy debuffs on a pull follow their refresh setting.** Without a BossModReborn prediction, Reprisal,
  Feint and Addle are kept up on a pull of enough enemies and renewed as the action's own "GCDs left on
  the DoT or status when it is reapplied" says.

- **A raidwide that lands in several hits counts mitigation only to its last hit.** RSR learns how long a series of
  hits from one area attack runs - Bodyweight Exorcism's four towers land over 9 s - and counts a party mitigation only
  where it lasts until the last hit. A mitigation that ran out after the first towers no longer counts for all of them,
  and `Skip mitigation for small area casts` no longer leaves yours out while the last towers land unmitigated.
- **Astrologian, Scholar, Sage: the limit to multihit stacks leaves out neither series nor dangerous hits.** Each of
  "Limit Macrocosmos to multihit party stacks", "Limit Seraphism to multihit party stacks" and "Limit Panhaima to
  multihit party stacks" is off by default. Switched on, its sub-setting `Also before a hit that would put a party
  member in danger`, **on by default**, still lets the tool go before an area hit that would put a member in danger.
  An enemy attack that hits in a series has a setting of its own, also on by default.
- **An area series of a pack ends with the pack's round.** A listed area cast that lands several times in a row is rated
  by what the whole series takes from a member, whoever cast each landing - a mechanic's helpers and a pack land on the
  party together. In a big pull of like enemies the series ran on as long as any of them filled the gap, and its sum
  grew with the pull: three enemies recasting an 8 % area cast every 8 s could be stored at 64 %, and every later cast
  of it was then mitigated and pre-healed as a near-lethal hit. A targetable enemy that casts again within a running
  series now starts a new one; mechanic objects (untargetable helpers) keep counting together, so tower sequences stay
  one series. Each split writes a line to `DefenseTrace.log`.

- **Cones and rings are measured.** RSR counted an enemy cone or ring as a full circle, so standing behind a frontal
  cone or inside a ring's safe centre counted as hit: party and personal mitigations, Surecast and Arm's Length and
  healing ahead of the hit went there, and such a cast barred no cast start. The angle of a cone and the inner radius
  of a ring now come from the action's omen (as BossModReborn's analysis reads them; of a ring's two readings the
  smaller inner radius), towards the cast's target or the caster's facing. Shapes whose omen names neither stay
  circles. Lines of type 4, circles of type 5 and cones of type 3 now also reach past the caster's hitbox, as the
  game's shapes do; until now RSR measured them short. Cones the omen reads as one to three degrees wide, such as
  Concurrent Field in the Underkeep, count at a real width, so your defenses and the hold on starting a cast answer
  them.
- **Area casts of helpers are dodged and counted.** The dodge checks, the hit window around you and the cast block
  before a certain dodge saw only targetable enemies; many raidwides and lines come from helpers. They read every
  casting enemy figure now, and a listed area cast blocks only where it reaches you and leaves a living member
  outside.
- **Cones and lines point where the game casts them.** They were turned towards the cast's target each frame and
  counted that target as hit; they now keep the direction the game stores for the cast, and ground circles sit on the
  cast's location instead of the caster. A same-named row without a cast time counts with its own shape where it has
  an effect range: Claw and Tail is cast as a line ahead and hits as a cone behind.
- **Gaze attacks count as small.** "Skip mitigation for small area casts" covers gaze attacks: whoever looks away
  takes nothing, so Temperance, Reprisal, Addle and the like do not go out for one.
- **Large gazes raise no party mitigation in the last GCD.** The rule that spares party mitigation for gaze attacks
  covers large measured ones such as Petrifaction too.
- **Party mitigation waits when shields already hold the hit.** With "Skip mitigation for small area casts" on, RSR
  takes the shields that still stand at impact off the expected damage. A raidwide the shields absorb costs neither
  Reprisal nor a party cooldown; if one member has no shield, RSR mitigates as usual.
- **Two area attacks landing together count together.** A raidwide pair that is small one by one gets the party
  mitigation, and healing ahead of the hit reckons with both. Several enemies casting the same attack do not count
  twice when a healer decides who is about to die.
- **An area cast shorter than two GCDs is answered.** The party mitigation and healing ahead get the first GCD of the
  cast, as long as the press still lands before the hit, instead of only once the cast has been measured as a big hit.
- **Stacks get party mitigation as soon as BossModReborn announces them** (7.5.8.40 or later), like a raidwide, also where no marker shows. A tower on
  another player no longer hides the raidwide behind it.

## Healing — when it lands

- **A pull no longer starts without healing.** For roughly the first 2.5 seconds of every
  pull there was no automatic healing at all, because the time-to-kill estimate read as "the
  fight is about to end" while it was still empty.
- **The white mage heals again while a pack is dying.** At the end of every pack all heal
  flags went out: tank below 20 %, no heal attempted, Holy instead of Cure.
- **Healing ahead of the hit instead of after it** — `Heal ahead of incoming damage`, **on by default**. Every healing
  threshold reads the health a member is heading for by the time the heal lands: the heal flags, the heal target
  choice, the area-heal thresholds and the thresholds inside the job rotations (Regen, Essential Dignity, Taurochole,
  Excogitation, Clemency, Nascent Flash, Second Wind and the others). Mitigation thresholds are unchanged. A GCD heal
  looks ahead by the rest of the GCD and its cast; an off-GCD heal only as far as the current animation lock, so
  Benediction and the like no longer go out a GCD before they are needed. Synastry, Krasis, Soteria and Emergency
  Tactics heal with the next GCD and look ahead like a GCD heal. The rate is net of mitigation, barrier and healing,
  and each prediction is held against the actual course every second and corrected. A member's fall is measured from
  the last time he stood at least as high, so a hard first hit of a pull does not blind the forecast for him, and the
  seconds he stood at full health count, so the fall after a long safe stretch is not read as far too slow: more
  members survive repeated unannounced hits, for 0.7 to 5 more heal spells a fight. A single hit is not damage that
  keeps coming: the forecast acts when damage repeats, or when one more hit of the largest size seen lately would take
  the member down to the healing threshold. Tanks under steady attacks and members after a heavy hit are healed as
  early as before. The thresholds on the party's
  average in the healer rotations read it too: Horoscope and Lady of Crowns, Holos and Pneuma, Fey Blessing,
  Indomitability and Recitation with Indomitability, and the downtime heal. A member's HP counts the hits the game has
  reported and he has not yet taken, a median 0.6 s earlier than the HP bar. A member hit for more than his maximum HP
  gets no heal spent on him; one about to fall gets instant heals first and none with a cast. A hit that lands is not
  taken off the health a second time in the frame it lands.
- **The GCD length holds between GCDs.** Out of range, between pulls and before the first GCD the
  game reports no GCD length, and everything measured in GCDs collapsed: heal-ahead looked nowhere,
  the one-GCD window in which a running enemy cast is answered was closed, and the first-GCDs-of-combat
  guards did not hold. The last GCD length now stands in while none runs; before the first GCD of a pull it
  is the game's length of an ordinary GCD of your kind, with gear, materia, food and haste in it - not a shortened
  GCD such as a dance step, nor for healers and casters a weaponskill's length without their spell speed.
- **Healing ahead of an announced area cast** — `Heal ahead of an announced area cast`, **on by
  default**. 60 % in front of a 45 % raidwide is not healthy. An existing barrier counts against
  the hit it absorbs. The area heal goes out ahead of the hit only when the hit would leave someone
  about to fall and that member is missing health; otherwise it waits and heals what the hit took, so
  no Medica or Cure III lands on a full party. The White Mage's Afflatus Rapture at full lilies waits
  for an announced raidwide to land, unless a fourth lily would otherwise be lost.
- **The full heal is the last resort.** Benediction (`Benediction only as the last resort`), Excogitation as a heal,
  Taurochole as a heal and the last charge of Essential Dignity go only when the next damage that no heal spell can
  still answer would leave the member near death. RSR adds up the measured hits within one heal GCD, counts an
  attacked member as facing damage it cannot measure, and inside a raise window counts only the damage after it. Each
  has its own setting, on by default. A hold that left a member near death or dead makes that hit count as unmeasured
  in the area from then on. Every area cast on screen counts, an unlisted one that reaches the member as unmeasured,
  and a release by a cast holds until a GCD after its bar ends, so the hit that follows still frees the heal.
- **The cheaper instant heal comes first.** Every healer uses Tetragrammaton, Lustrate, Druochole or Celestial
  Intersection on the same member before the last-resort heal where its measured heal covers what is missing.
  Recitation goes on Excogitation only where Lustrate falls short. The cheaper heal loses that place in an area only
  after a member it was trusted with died or stood near death, not when one was merely heading down.
- **A heal over time is renewed right after its last tick.** Regen and Aspected Benefic still running on a member used to
  be renewed up to 5 s before their end and usually lost a tick. They now go early enough that the new one is there
  for the next tick: none lost, no gap, and fewer GCDs over a long pull.
- **Area heals centred on you read the need where they land.** Medica, Helios, Succor, Lux Solaris
  and the other area heals around the caster read the hurt, living party members inside the heal's
  radius, not whoever stands at 0 yalms — usually the caster. The AoE setting is about attacks only:
  on `Cleave` a healer casts group heals and party mitigations.
- **The tank walks into the pull with a HoT already ticking** — `Keep Regen on the tank through a pull`
  (White Mage), `Keep Aspected Benefic on the tank through a pull` (Astrologian), both **on by default**,
  each with two enemy-count thresholds. Both actions are
  instant, so nothing is lost while moving. **Confirmed in play.**
- **Scholar: Recitation is not wasted.** For a tank it asks for the same danger as the Excogitation
  that follows it (`Excogitation as a heal only as the last resort`). If its reason goes away before
  its heal comes, it goes in its last moment into an Excogitation on the tank, or with Excogitation on
  cooldown into an Adloquium barrier on him. Under Seraphism it does not go before Manifestation or Accession, which it
  does not make critical.
- **A heal is broken off only when others healed its target** — `Stop GCD heals once the target is above the threshold
  (Experimental)`, **off by default**. A single-target cast stops when its target needed the heal as
  the cast began and would no longer need it because of what others healed: another healer, an NPC, the target's own
  self-heal such as Storm's Path or Bloodbath, or a heal over time someone else put on him. What comes back on its own
  with every server tick, your own Regen, your own heal that has already gone off and a falling trend that levels out
  stop nothing, and neither does another healer's regen when natural regeneration lifted the target over the
  threshold. A barrier on a tank without need, such as the Adloquium before Recitation runs out, is not broken off,
  nor a cast whose own effect has already arrived. The setting also covers area heals, stopped when others have healed
  everybody in reach who needed it, but not while area damage on the party is announced; the heals cast when there is nothing else to do, judged by their own line, heals begun shortly after an idle moment, the Blue Mage's Pom Cure, the phantom
  jobs' Occult Cure II and Bozja's Lost Cure. When the healed target was not the only one in need, the next GCD goes
  to the one still in need. `DefenseTrace.log` names each stop with the cast time it cost, and once per cast a heal
  that runs on although its target rose above the threshold without help.
- **HP potions answer to their own settings**: the global setting, the per-item enable, its own HP percentage, the
  missing-health guard, having one in the bag, and being in combat — not the healing-action flag, which a damage
  dealer with a living healer in the party never gets. A tankbuster that reaches you lowers the percentage: one cast
  at you, or a predicted one whose targets name you — when BossModReborn names nobody, for a tank, or when the party
  has no tank alive. Of two potions the one that restores more goes first, and at equal healing the lower grade, read
  for the form that will be drunk (HQ or NQ). While a raise with a Phoenix Down is due and you live through its cast,
  the potion waits, as it would keep the feather off for 75 seconds, and your other abilities go on meanwhile; one
  with a tankbuster on its way to you still goes.

- **GCD heals do not wait on another healer while someone is about to fall.** With `Use GCDs to heal` off, and for
  Paladin, Red Mage and Summoner, the rotation still heals with its GCDs whenever a party member is in the critical
  class. It is **on by default** on all four healers, so their GCD heals and the heal over time against damage over
  time also go beside a second healer, instead of a member waiting below your healing thresholds until about to fall;
  a value you set yourself stays.
- **A heal over time against an enemy's damage over time** — `Heal over time against an enemy's damage over time`,
  **on by default**. When an enemy's damage over time alone will take a party member below the single-target heal
  threshold before a heal over time laid now would run out, White Mage and Astrologian lay Regen or Aspected Benefic
  at once, and Medica III or Helios Conjunction (Medica II or Aspected Helios below their level) when more than one
  member needs it. Every damage and heal tick on the party is measured, so a weak damage over time costs no GCD, and
  running heals over time from any healer count. Its strength and, where the status shows no timer, how long it lasts
  are learned per area and kept, so from the second pull the heal goes on the moment the debuff lands. A member Esuna
  is about to clear is left to it; each decision is written to `DefenseTrace.log`. Announced hits of known size count
  too: a member the damage over time and the hit together would take below the heal threshold gets the heal over time
  before the hit instead of after it.
- **Astrologian: Essential Dignity priority no longer stops single-target healing.** On "Any charges" or "When
  capped", `Prioritize Essential Dignity over single target GCD heals when available` held every single-target GCD
  heal while a charge was left, also the last one, which waits for a target in danger; GCD heals now wait only while
  Essential Dignity can go out. `Prioritize Microcosmos over all other healing when available` holds only heals, not
  Oracle and the potion before Divination.
- **Sage: Druochole when Taurochole waits for danger.** With `Taurochole as a heal only as the last
  resort` on (the default), a low member with nothing hitting him gets Druochole instead of neither.
- **White Mage: Liturgy of the Bell heals when the party needs it.** Its second press (`Press Liturgy of
  the Bell a second time when the party needs an area heal`, **on by default**) releases the stacks left
  at once, once the bell has healed and the party is below your area-heal thresholds. Under `Limit
  Liturgy Of The Bell to multihit party stacks` (off by default) the sub-option `Also before a hit that would put a
  party member in danger`, **on by default**, still lets it go before an announced hit that by its measured size
  would put a member in danger and that reaches you. Into an enemy attack learned to hit you and the party several
  times in a row it goes at the first hit, or just before it when an enemy cast of it reaching you lands within the
  next GCD. An attack teaches the first time it is met. Hits a barrier swallowed whole count
  too, so the bell, Macrocosmos, Panhaima and Seraphism do not go into a series that is already over.
- **Every running heal over time counts.** The heal thresholds for "Targets with Heal-over-Time" applied only to the
  heals over time on two fixed lists, so under Kerachole, Celestial Opposition, Aurora or Knight's Benediction RSR
  healed as if nothing were ticking. Any status whose own text says it regenerates HP over time counts, from whoever
  laid it. A member's single threshold reads the one on him that runs longest; the area threshold reads how much of
  the party is under one, not only whether you are. Members standing in Asylum or Sacred Soil count as regenerating:
  the game puts the healing status only on the healer who laid the area, so RSR reads the area's own healing ticks,
  for these thresholds and for the option that cancels a heal another healer made needless.
- **The emergency heal now gets out between two hard casts.** After a 2.0 s heal (Cure II, Medica II, Cure III,
  Adloquium, Succor, Prognosis) at most half a second is left before the next GCD, and abilities are never woven into
  that last half second, so a healer chaining Cure II never reached Benediction: a tank under a whole pack fell to 43
  HP with Benediction ready. When a party member would die before a GCD heal begun now could land (the critical
  class), the job's heal ability for that member now goes as soon as its own animation lock allows - also when RSR has
  already queued the next GCD in the game - and the GCD follows after it, a fraction of a second later. Which ability
  goes, and on whom, still follow each job's own thresholds and danger checks - Benediction stays the absolute
  emergency. Each such heal, and each critical member left without one, writes a line to `DefenseTrace.log`.
- **A member out of danger is left to his heal over time.** `Leave a member out of danger to his heal over time`, **on
  by default**: in a fight outside PvP, a member under a heal over time who is unhurt and unattacked gets no GCD heal
  while he stands well above the critical line. Aggro, a hit, falling health or a dangerous announced hit end it at
  once; a member who fell near death while left to it turns the rule off in that area. Only a hit on a member no enemy
  attacks counts as measured, so a hit on the tank alone does not lower the line below which the heal over time is
  trusted. Your own heals over time count for you as for every member: neither the single-target heal flags nor the
  shortcut that heals you first takes you while your own heal over time carries you out of danger, or under a shield
  or invulnerability.
- **The heal over time against damage over time follows a patch.** The learned strength of an enemy damage over time
  is kept per game version. After a patch that weakens it, the heal over time is no longer laid early against it for
  good.
- **HP potions ahead of your fall when no healer lives.** `Use HP potions below this HP` read your HP now; with a fast fall
  the potion came only at the next weave window, too late. With no healer alive in the party a potion now also goes above
  that line when you would fall before the next weave window; the guard against overhealing stays. The
  Crucible's healing items read the same.
- **A status that turns worse when it runs out is cleansed ahead of the heals.** A cleansable status
  whose text says what follows when it expires or stays (Freezing turns into a Deep Freeze, Half-asleep
  into Sleep, an Aetherochemical Bomb detonates) is now cleansed before every heal while no party member
  is about to die, and at once when it runs out within a GCD. Until now it waited behind every heal like
  any other cleanse.
- **Healed to full what only full HP ends.** A status whose text says it dissipates once fully
  healed is healed away as if its bearer stood at 1 %: until now only two Doom variants were listed;
  Gradual Petrification and Accretion are now healed to full as well.
- **A cleanse comes before a heal only where it saves more.** Upstream's Esuna goes before every heal for anything on
  the dispellable list - Slow and Bleeding among them -, one member per GCD and 400 MP each, even while a member is
  about to die; against Odin that was 22 casts and 8,800 MP, and with the MP gone there were no heals and no damage
  spells left. Here only a status that kills when it runs out (Doom, Necrosis, Throttle) is cleansed ahead of healing,
  the shortest first, and a member about to die is healed before it while one GCD per bearer and one spare remain. A
  stunned or paralysed tank is cleansed before ordinary heals, unless a member is about to die, as he cannot mitigate
  meanwhile. A damage over time on several members is left to the job's heal over time for the party while an enemy is
  in reach, and cleansed when no heal over time answers it in time - with Whispering Dawn or Physis on cooldown, or
  with "Heal over time against an enemy's damage over time" off. Everything else waits until no heal or defence is
  needed, and keeps the MP a raise needs (`Keep the MP a raise needs`). The bard's Warden's Paean is unchanged.
- **The self-heal of an attack counts on you.** Bloodbath, Storm's Path, Abyssal Drain and the like
  were read as healing on the enemy hit; RSR now counts them on you while they are on their way, as
  it does with its own heals.
- **The regeneration potion of each deep dungeon and of Eureka is used.** Sustaining, Empyrean, Orthos,
  Pilgrim's and Eurekan Potion grant Rehabilitation and share no recast with ordinary potions. RSR now
  drinks the one of the content you are in below `Use HP potions below this HP` while no Rehabilitation
  runs, next to an ordinary potion rather than instead of it: an ordinary one first, the regeneration in
  the next window. Before, Heaven-on-High and Eureka Orthos had none, and in the Palace of the Dead and
  Pilgrim's Traverse any ordinary potion in the bag won over it, so it was hardly ever drunk.
- **Phantom heals heal ahead of incoming damage.** Occult Potion, Occult Elixir, Occult Chakra,
  Occult Resuscitation, Blessing and Phantom Judgment, and the Mega Potion of the Monster Hunter
  fights, compare the health a member is heading for with their thresholds, as `Heal ahead of
  incoming damage` states for every healing threshold. With that setting off nothing changes.

- **A White Mage on the move heals a member under 30 % with Regen.** Below its health threshold Regen stayed away, for
  Cure II and Benediction heal more there. On the move neither Cure II nor Cure can be cast: at level 50, with
  Benediction on recast, you stood 7 s at 5 to 7 % HP while RSR cast Aero II three times. Below the threshold Regen now
  goes out while neither Cure II nor Cure can be cast; the setting is now "If a party member's health drops below this
  percentage, the Regen healing ability will not be used on them while Cure II or Cure can be cast".
- **Healing ahead of damage keeps watching while no enemy can be targeted.** The party's damage rate was sampled only
  while a targetable enemy stood in the list. When a boss left for a transition and the damage went on, the samples
  stopped, every forecast was stale after three seconds, and healing ahead saw nobody falling until an enemy could be
  targeted again. The party is now sampled for as long as the fight runs.

- **Starfall lands just before Phantom Rejuvenation heals** (Occult Crescent, Phantom Oracle). Starfall costs you up
  to 90% of your HP. While a Phantom Rejuvenation runs on you and the Starfall prophecy outlasts it, Starfall waits for
  the last GCD before the heal, so you are not left low until some later heal.
- **Beiruta healers heal a Dark Knight under Walking Dead.** Astrologian, Scholar and Sage of Beiruta no longer hold
  healing on a Dark Knight in Walking Dead, who dies unless healed to full before it ends.
- **Out of combat, a heal over time is all.** With "Heal party members out of combat" on, RSR healed between fights as
  in a fight, with cooldowns, lilies and charges. Out of combat your natural regeneration gives 10% of your HP every
  tick, so now only a heal over time cast as a GCD without its own cooldown goes (Regen, Aspected Benefic, Medica II
  and III); everything else waits for the fight, except where HP does not
  regenerate, as on deep dungeon floors with the Auto-heal Penalty. Not while someone carries damage over time or Doom, not in the
  Crucible. Actions that only strengthen a heal wait with it: Zoe, Krasis, Soteria, Synastry, Recitation, Emergency
  Tactics, the Arrow and Mantra. During a countdown they still go.
- **No healing spree after a job change.** Out of danger, RSR no longer spends heals,
  barriers, regens or mitigation on a member who is merely missing HP. In a sanctuary it
  spends none at all. Before, a healer who changed job in a city cast Regen, Asylum and
  Divine Benison on itself.
- **`Stop healing when enemies will die within` holds for healers too,** as its text says; upstream stops only the
  healing of tanks and damage dealers that heal. It still heals while a party member is in danger or an announced area
  hit would put one there, so the end of a pack saves the healing GCDs and MP the enemies' death makes needless
  without leaving a member in danger unhealed.
- **Sage: Krasis goes on the tank** ahead of Taurochole and Druochole too, below "Health threshold tank party member
  needs to use Krasis", unless the tank is about to fall.
- **Scholar: Excogitation under Recitation.** With Recitation up, Excogitation heals a member at half HP or below
  instead of Lustrate - free and a sure critical, where Lustrate spends an Aetherflow.
- **An area heal instead of a single one.** When only one member needs healing but the whole party has taken damage,
  the healer casts the area heal if it restores more in total and also lifts that member over your single-target
  threshold. In our model this costs about two heal casts less per three minutes and fewer members die. The heal
  thresholds stay as you set them.
- **Lucid Dreaming goes below 6,400 MP** by default, a little earlier than at 6,000, and hardly any of it runs over a
  full bar. A value you set yourself stays.
- **Ground heals on the move.** Sacred Soil against a boss, Earthly Star as an attack and Asylum on a single member go
  while you move when their own option says so; "Use them while moving" does not hold them back.
- **Occult Ether goes to whoever is short of MP** when it is not restricted to yourself.
- **A status that has just run out does not read as lasting forever** in its last second. The client shows 0 s until
  the server takes it away, so healing for a tank coming out of Hallowed Ground or Walking Dead starts in time.
- **The big heals go into a hit series by default.** Liturgy of the Bell, Seraphism, Panhaima and Macrocosmos go into an
  enemy attack that hits in a series when that series calls for a party heal. The rule was on, but slept behind the
  limits to "multihit party stacks", which are off by default. The options are now called "… into an enemy attack that hits in a series" and stand
  on their own.
- **A stunned Dark Knight under Walking Dead is healed at once.** Before, RSR waited for his own attacks.
- **A member who receives less healing counts with all he lacks.** Under a status that halves healing, a member at 40% counted
  as 70% for the party heal, and it came later although he needs more. He is left out only where hardly anything arrives.
- **Benediction for a Doom that only full HP ends.** With `Benediction only as the last resort` on, Benediction waited
  for a hit and let such a Doom run out. It now goes when the Doom is about to end and he is still not full; before
  that the other heals do the work. The same goes for the strongest single heals of the other healers.
- **Healers react from the first hit on the tank.** The game puts you into combat later than the tank, often by a second or more, and heals
  and barriers waited for that. They now go as soon as an enemy aims at a party member.
- **The Astrologian heals on the run.** While you move, Aspected Benefic goes on a member below the heal threshold even if yours is still
  running on them; it is the only GCD heal you have there. Standing still it is renewed after its last tick, as before.
- **Full heals for the freshly raised.** Benediction and the like skip a raised member who gave up the raise protection by attacking early. One who
  only healed, summoned a pet or sprinted is no longer skipped when a hit that would kill them is coming.
- **Ground areas while you move.** "Use them while moving" is now on by default, and it asks whether the fight stays put: against a boss, or where the
  enemies stay in the area, Asylum, Liturgy of the Bell or Earthly Star go down while you dodge. On the way to the next pack they wait. If you
  saved this setting as off, it stays off.
- **Doom is cleansed to the last moment by every job.** While heals or defence were due, a Bard or Blue Mage took a
  Doom with 3 seconds or less left for harmless, though the cleanse would still have landed. Necrosis and Throttle
  count as deadly for them now too.
- **The second press of Liturgy of the Bell waits for the rest of a series.** Pressed between two hits, the bell gave
  200 per stack instead of the 400 each further hit would have healed. It still goes at once when a member is about to
  fall.
- **An HP potion no longer goes before every tankbuster.** With "Use HP potions" on, a tank drank before any
  tankbuster once enough HP was missing, and blocked his next tincture. A measured tankbuster now calls for one only
  if it would leave him about to fall.
- **Sage: Kerachole for the third stack of Addersgall** where at least two members are hurt or a pack attacks the tank and no area
  hit is expected within its 30 seconds; otherwise Druochole.
- **The Sage no longer sits on three stacks of Addersgall.** At three stacks the timer of the next one stands still, so waiting there
  loses stacks for good. In a fight Druochole now goes out as soon as three stand: on the most hurt member, or on yourself while
  you are short of MP. Before an announced area attack it waits until the hit has landed.
- **An attack spell gives way to an emergency heal.** If a member is about to die, a hit on them is due before your cast ends and a heal
  ability is ready, your cast is broken off and the heal goes out. Heals and raises you are casting run on. New option
  `Stop your attack spell for an emergency heal`, on by default.
- **Healing between fights where HP does not regenerate.** On deep dungeon floors with the Auto-heal Penalty, healing spells that cost only MP
  now go out of combat too: Cure II, Physick, Diagnosis, Benefic II, Vercure, Clemency. Cooldowns, lilies and gauges still wait for the fight.
  Before, only a heal over time went there, so a Scholar or Sage healed nobody between two fights. `Heal party members out of combat` is now on
  by default: it opens this and the heal over time between two pulls, and no cooldown.
- **Esuna for a member who can neither act nor move.** Petrified, stunned or frozen in a fight, he stands in the next attack everyone else
  walks out of. The cleanse now goes before a heal, unless someone is about to die. In 29 recorded sessions 15 of 16 members left petrified
  until the end took such a hit, for half their HP on average; none of the 16 freed earlier did.
- **Esuna for a tank under Amnesia.** While enemies attack him he gets it as quickly as for a stun: Amnesia takes his mitigations.
- **Two members with a long damage over time.** White Mage and Astrologian cleanse them where the group heal over time would take as many GCDs.
- **No second Esuna behind another healer's.** For the second in which his cleanse has landed but the status still shows, yours leaves it to him.
- **Heal abilities look ahead by their own thresholds.** "Heal ahead of incoming damage" went on after a hit only where another
  hit of that size would bring the member to your spell threshold. Abilities now ask the same against the ability thresholds, so
  with those set well above the spell ones they react earlier. The text of the setting names what it reads.
- **Before a huge raidwide, mitigation goes ahead of a heal that would change nothing.** "Heal ahead of an announced
  area cast" healed a member at 95 % before a 90 % hit and took the first weave from the mitigation. It now heals
  first only where full health keeps the member out of danger or alive.
- **Blue Mage, Beastmaster and Phantom Oracle cleanse.** Blue Mage uses Exuviation when the member with the status stands in its 6 yalms.
  Beastmaster uses Scouring Ash. As Phantom Oracle, a job without a cleanse of its own uses Recuperation on a status that lasts longer than
  Recuperation itself. Before, none of them cleansed.
- **A hit on a healer or a damage dealer counts the mitigation that is still up when it lands.** A Reprisal that ends during the cast no longer
  holds back the heal.
- **A member at the very end of his health is healed at once.** When the forecast of his fall has run out and he still lives, RSR reads him as
  falling now. Before, he counted as safe for up to a second.
- **Phantom raises, heals, defences, cleanses and interrupts no longer wait for a damage window.** Before, they stayed silent under Inner Release, Overheated,
  Reawakened and in the Red Mage's melee combo, and for a Viper without its two buffs even out of combat.
- **White Mage heals with a lily while the Blood Lily is full.** If a member is in danger or an announced hit would put them there, you order the heal or there is no target, the lily goes at once.
  Otherwise Afflatus Misery goes first and the lily right after. Before, only Cure II, Medica or Regen were left.
- **Scholar keeps healing the party while carrying a barrier.** After one Concitation, or one Accession under Seraphism, only Physick was left for up to 30 s.
- **A tank in the last seconds of his invulnerability, or under Walking Dead,** gets heals with a cast time again while enemies strike him. Before, each
  hit on its way counted him as falling, and Benediction went instead.
- **After a game patch,** Benediction and its like no longer wait because of a hit measured in the version before. Until RSR has measured the hit once in
  the new version, it counts as unknown, and a member standing low gets the full heal.
- **Sage: Toxikon counts your own shield.** On one target it reckons with your own Eukrasian Prognosis, whose breaking gives Addersting
  too.
- **Sage: a heal no longer waits behind a damage over time that is due.** Diagnosis and Prognosis go first. If Eukrasia is already up and a member is
  about to die, Eukrasian Diagnosis goes on that member at once.
- **Asylum and other ground actions** no longer fail for being sent half a second early.
- **Healers:** RSR no longer adds its own Esuna while a Blue Mage's Exuviation or a Beastmaster's Scouring Ash is already taking the status off.
- **MP potions** go as soon as you miss what the potion in your bag restores. A normal quality potion no longer waits for the amount of a high
  quality one.

## Healing — who it picks

- **Choose the heal target by danger** — **on by default**. Below anyone about to fall, a healer or tank under their
  role threshold who is being attacked comes first, together with any healer or tank being attacked who stands as low
  or lower, lowest health first and a healer before a tank at equal health; then everyone else — while area damage is
  announced by the hit points left after what is coming, otherwise by lowest percentage. Area damage counts as
  announced from any source: a listed area cast reaching the party, a large one even when it can be interrupted, an
  area marker on the party, or a raidwide BossModReborn announces within the mitigation window. A damage dealer at 10
  % is no longer passed over because the tank sits at 44 %. Of several members about to die, the one with the least
  time left comes first; role only breaks a tie.
- **A party member behind the camera can be healed again** — the "only targets in view"
  filter applied to heal targets as well.
- **A target under invulnerability** gets healing at a lowered threshold and the normal one
  shortly before the status ends, instead of none at all.
- **Warrior: Nascent Flash reaches the party.** Its target filter read the invulnerability check the wrong way round
  and picked only invulnerable members. It goes to members who need it, never to one whose healing is nullified.
  `Nascent Flash target priority` defaults to `Most in danger of dying first…`. `Keep Bloodwhetting for yourself when
  you need it` (**on by default**) keeps it while a tankbuster on you comes before the shared cooldown is back, or
  while you are about to die — unless the member is about to die and is a healer, or anyone else while you are not and
  the tankbuster is unmeasured. The same holds for the help a Gunbreaker holds for his own need. During a pull only a
  member about to die gets it, as Bloodwhetting would otherwise be missing for 25 seconds. Holmgang covers a
  tankbuster only when it outlasts every tankbuster being cast at you; a tankbuster you outlast under an
  invulnerability holds nothing for yourself.
- **Gunbreaker: Aurora on `Full target usage`** picks its target like every other heal, by danger,
  not by the fewest HP points.
- **"Prefer lower-HP targets with the Big targeting type" takes effect**; among equally big targets the setting for
  small targets was read.

- **A tankbuster on several members: each help goes to the one less protected** — the target standing
  with the fewest mitigations and barriers, so a double tankbuster on both tanks no longer gets every
  help on the same one.
- **Ground heals go where the party stands** — `Place them where they cover the most party members`, **on
  by default**. Sacred Soil, Asylum, Earthly Star and Liturgy of the Bell go to the spot at a party member
  that covers more members than the stored point, arena centre, boss or tank point would: a party stacked
  at the south edge for a marker gets Sacred Soil on the stack, not in the empty middle.
- **Downtime healing heals only those below its line.** "Use GCD heals when there's nothing else to do" started when the
  lowest member fell below "When the lowest party HP is below", but then healed anybody not at full health: with the
  tank at 75 % already carrying Regen, Regen went on a black mage at 95 %, and three members at 95 % were enough for an
  area heal. It now heals only members under that line, by the same danger order as every other heal, and casts an area
  heal only when more than two stand under it. Each downtime heal writes a line to `DefenseTrace.log`.
- **The game decides whether a party member is in sight.** Whether a heal, a buff or a raise reaches a
  member behind a pillar is now the game's own answer, the check the hotbar uses to mark an action out of
  range. RSR's own ray, with one eye height for every race and enemy size, decides only where the game
  gives no clear answer, such as a member out of range. Before, a heal the ray allowed and the game refused
  was chosen again every frame while the member stood hidden, and a member the ray missed got no heal at
  all. Where the two disagree, `DefenseTrace.log` writes a line.
- **Kardia follows whoever the biggest enemies strike.** Upstream puts Kardion on the first tank in stance by job
  order and never moves it, so after a tank swap it heals the tank who no longer takes damage. Here Kardion goes to
  the member the enemies with the most HP target - by maximum HP, which named the member about to take the most damage
  more often than the damage measured so far (84 % against 80 % of the possible damage, 18 logs); the measured damage
  decides between equals - and moves after one GCD, to a healer or damage dealer too, for instance with a pack on you
  after the tank's raise. A boss turning to someone for a cast does not move it. The job order of `Kardia Tank
  Priority` decides only at a tie or when no enemy targets a tank. Kardia is not pressed at a tank out of reach.
- **A blue mage counts in the role of his Aetheric Mimicry.** Every question RSR asks about a party
  member's role (`IsJobCategory`) now answers a blue mage under "Aetheric Mimicry: Healer" as a healer
  and one under "Aetheric Mimicry: Tank" as a tank. With such a healer in the party, a tank or damage
  dealer no longer spends his defence on every attack as if no healer lived, and heals wait for him as
  for any healer; a blue mage tank counts as the party's tank.
- **Figures that only healing defeats are healed.** Some fights bring in friendly figures that die
  only when healed to full with single-target heals, such as the four Reiryu in Shinryu (Unreal).
  They appear at 1 HP, tether a player each and fly off at the end of their cast unless healed in
  time. RSR now recognises such a figure: it appears at 1 HP, or it tethers a party member. A healer
  then heals it with pure single-target heals, after any member about to die and before everyone
  else. The figure nearest full goes first, or the one tethering a member who is about to die.
  Party values, area heals and mitigation never count these figures. A Red Mage, Paladin or
  Summoner helps with Vercure, Clemency or Physick only when the healing so far would not finish
  them before their cast ends: `Help heal figures only healing defeats as a non-healer`, **on by
  default**.
- **No area heals spent on members whom healing barely reaches.** A status that lowers HP recovery (HP Recovery Down -
  that of The Third Walk in Windurst included -, Infirmity, Healing Magic Down and the like: every status whose text
  says so) is measured on your own heals: how much reached its bearer against a member without one in the same cast.
  Area heals then leave a bearer out only where hardly anything arrives, so after a mechanic that puts three members
  on 10 % under such an HP Recovery Down the first area heal measures it and the next go into damage instead of
  bringing 1 to 2 % each; anyone else counts with all he lacks. A weak area heal alone does not drop a member as a
  heal target. Single heals, emergency heals and members about to die are unchanged: a member whom healing reaches
  less needs more of it.
- **No heals on players whom healing cannot reach.** The Worm's Curse (the Reiryu's tether), Primordial Crust and
  Mounted nullify all healing. Such a bearer would stay the lowest of the party and take heal after heal while someone
  else went without. RSR reads these debuffs from their text and measures the rest: when less than natural
  regeneration arrives, the next heal goes to someone it helps, and the bearer no longer raises the heal flags.

- **Non-healers help with figures only healing defeats when the healers are in fact behind.** Whether the healing keeps
  pace with the cast on such a figure - the Reiryu of Shinryu - is the HP the wave's figures have gained over the time
  it has run. A figure healed to full left that sum, so the moment a healer finished the first and began the second,
  the pace read as zero and every non-healer dropped damage to heal. A finished figure now stays in the sum with all
  it had missed.
- **A member about to fall gets the heal GCD.** When a party member's health, carried forward to when a heal cast now
  lands, falls into the critical class, every heal GCD - of a healer, red mage, summoner, paladin or blue mage - first
  goes to that member, or to an area that covers them; only if none can reach them does the usual heal order follow.
  A white mage no longer puts Regen on two others while the tank, who already carries Regen, stands at the edge. The
  trace writes "critical heal GCD -> ...".
- **Battle Bell and Ringing Respite only in reach.** Like Kardia, the Phantom Geomancer's Battle Bell and Ringing
  Respite are not pressed at a tank out of reach.
- **Duty Support companions are recognised by role.** If a companion does not carry its job itself, RSR reads it from
  the game's party list, so a companion tank counts as the tank and is healed as one.
- **An attacked tank below you is healed before you.** With "Choose the heal target by danger" on and no area damage
  announced, "Heal yourself first below this HP" gives way to a healer or tank who is being attacked, under their threshold
  and lower than you.
- **Regen, Aspected Benefic or Eukrasian Diagnosis through a pull goes to the tank who holds the pack.** With two tanks, as in
  Occult Crescent, the enemies were counted around the first in the party list and the spell went to the one in stance.
- **Who is healed first when an area attack is coming.** A damage dealer at 20 % now comes before a tank at 44 %, although enemies attack the
  tank. Without an announced area attack the tank still comes first. A damage dealer whom enemies attack is now ranked like an attacked healer,
  which counts in a group without a tank. Part of `Choose the heal target by danger`.
- **Reiryu: Benediction goes when the healing runs late.** So does the last charge of Essential Dignity, on the figure that misses
  most. While the healing is in time, both stay ready for the party, and a tank or healer under fire and low is healed before the
  figures. One heal that did nothing no longer stops the healing of every Reiryu in the duty.
- **Reiryu: non-healers help at the right time.** One who is cursed and low attacks for his own HP instead of healing the
  figure, and whether the healers fall behind is judged a GCD after the healing began, not before the first heal.
- **A heal outside the healing rules goes to the hurt member.** Afflatus Solace against full lilies, or Vercure out of combat,
  went to the member with the most HP.
- **An enemy RSR may not attack still counts as attacking.** An invulnerable boss, an enemy with spikes or one out of your sight that strikes a member
  now frees the emergency heals for him, puts him first among the heal targets and draws Kardia. It also keeps your own defence open without a
  living healer and counts toward a tank's pull. Before, he counted as not under attack.
- **Gunbreaker uses the last charge of Aurora on a member in danger.** Before, one charge always stayed back.
- **Red Mage, Paladin and Summoner help heal the Reiryu of Shinryu (Unreal)** when the healers will not make it in time, also with "Use GCDs to heal"
  off. Before, that setting held the heal back.
- **A Doom that only full healing ends.** Its bearer still gets the next heals first. RSR no longer takes him for a member falling to his death:
  Benediction and its like wait for the end of the Doom, and a member who is really about to die comes first. A tank under it keeps his
  invulnerability, and Intervention, Cover and The Blackest Night go by his real HP.
- **Two protections on one member: the longer one counts.** A tank under Hallowed Ground with a shorter protection beside it no longer draws
  heals and cooldowns. Living Dead is left out of that count while no healing is held back for it.

## Shields and barriers

- **The shield list knows the common barriers** — fifteen were missing, among them Divine Benison
  and The Blackest Night.
- **A shield is not credited against the healing threshold.** A shield prevents damage, it does
  not restore health: a tank at 40 % stands at 40 % whether a barrier is running or not.
-  **Sage: a barrier on the tank through a dungeon pull** —
  `Keep Eukrasian Diagnosis on the tank through a pull`, **on by default**. In dungeons Eukrasian
  Diagnosis goes on the tank as they close in on a group and is renewed whenever the barrier runs
  out or breaks, for as long as the pull lasts; each renewal takes a GCD from Dosis, and in a large
  pull, where the barrier breaks within a few hits, that is most of the sage's GCDs. White Mage,
  Astrologian and Sage share one rule for this upkeep, and none of them spends the MP their raise
  needs on it.
- **Dancer: Improvisation ends with its barrier.** Improvised Finish follows Improvisation, so the party gets the 5 %
  barrier beside the regen. RSR starts Improvisation in the first weave slot and while you stand, since the next GCD
  or step would end the dance before the finish - at once only when a party member is about to die. A danger zone that
  comes after the finish does not hold it back. Flamethrower, Phantom Flurry, Apokalypsis and Chelonian Gate do not
  start while you walk either, where the next step ends them.
- **White Mage and Astrologian: no barrier charge left at the cap.** At both charges Divine Benison and
  Celestial Intersection go onto the member an enemy is attacking, where none of their barrier stands; the
  second charge stays for the next danger, and the single-target defence takes it for a tankbuster — as
  The Balance's White Mage guide recommends.
- **A shield that still stands is not cast again after a summon.** Radiant Aegis is put on by
  Carbuncle, and every summon, a demi or a primal, replaces Carbuncle with a new one. The shield then
  no longer counted as the player's own, so the next area or single-target defence spent the second
  charge on a shield with 12 to 15 seconds left, often right before the raidwide it was cast for.
  A status now counts as the player's while its source is any object the player has owned in this
  area. This holds for every job whose statuses come from a pet or summon.
- **Scholar: a critical Adloquium for the party before a predicted raidwide.** With a BossMod module, Recitation,
  Adloquium on yourself and Deployment Tactics replace Concitation when the raidwide is far enough away: about twice
  the barrier for the same GCD. Option "Spread a critical Adloquium before a predicted raidwide", **on by default**.
- **Astrologian, levels 80 to 95: barriers under Neutral Sect.** The party gets the Aspected Helios barrier before an
  announced hit, and Horoscope goes before Aspected Helios.
- **A familiar you replace while RSR is off is remembered as yours.** Turned on again, RSR does not put a second
  Radiant Aegis over the one your earlier Carbuncle laid. This holds for all jobs.
- **The Sage's pull barrier is there for the first hit.** "Keep Eukrasian Diagnosis on the tank through a pull" now also works while the
  tank is still walking up to the first pack.
- **Shields for a member no heal reaches.** Under a status that nullifies healing, a member attacked without an announced hit got
  nothing once he was about to fall. The healer's single-target defence now goes on him.
- **Astrologian keeps attacking before a tankbuster unless Neutral Sect is running.** Aspected Benefic lays a barrier only under it, and then it also goes
  on a tank who already has the regen. Helios Conjunction is not repeated while its barrier stands.
- **No second copy of the same protection.** Divine Benison, Aquaveil, Exaltation, Haima, Krasis, The Blackest Night and Heart of Corundum wait while the target still has the same effect from another player, because the game would only replace it.

## Raising

- **It happens at once instead of after a long delay.** Swiftcast was only spent on a raise once the raise was already
  reported as the next GCD — which it could not be without Swiftcast. It now also falls when a raise is pending and
  would be castable. **Confirmed in play.** Swiftcast is taken only before a raise with a cast time - not before
  Occult Raise, which has none, where it would lapse into the next damage spell and be missing for the next raise that
  needs it.
- **No raise race with another healer.** RSR reads another player's raise cast and its target and
  leaves that body alone; Swiftcast stays for a body nobody is raising. When both raises are already
  being cast, RSR stops its own as soon as the other lands first. A body carrying the second form of
  the Raise status counts as raised. A member another healer is casting Esuna on is not cleansed unless
  more than that one effect is left.
- **Red Mage raises in the burst**: `Prevent raising during burst combos` is **off by default**. In
  the burst, Vercure still waits under `Prevent healing during burst combos`, but no longer when no
  healer is alive or a member is about to die because the healers do not keep up. Both settings know the combo's
  enchanted steps, so a Vercure or Verraise does not break the melee combo after its first or second hit.
- **A raise no longer stalls the target lists.** A timed status the client shows at 0 s, such as Transcendent in its
  last second, is read as running out, not as lasting forever; before, the target lists stopped updating for up to a
  second after every raise. An emergency ability pressed ahead of the queue waits for its charge instead of being
  refused with "Not yet ready".
- **Phoenix Down** is wired up and checks target eligibility. **Off by default.** Since patch 7.3 it can be
  thrown in combat in four-player content as an 8-second cast that holds every action and shares its recast
  with the medicines; it waits while you move, while a tankbuster on you would land within the cast, and
  while the heal forecast says you would fall before it ends.
- **White Mage: Thin Air no longer overrides `Hard-cast raise`.** Whether Raise is hard cast is decided by that
  setting alone, as for every healer; Thin Air still makes it cost no MP, and while moving Dia and the Lilies go as
  before. BeirutaWHM follows it too: its own raise branch hard-cast Raise for eight seconds under Thin Air whatever
  the setting allowed.
- **No raise delay by default.** `Raise delay range` starts at no delay; when the fallen member gets up is his choice
  when he accepts. A value you set yourself stays.
- **`Raise everyone.` counts the alliance's living raisers** the way `Raise everyone in the duty.` does: the
  healer-only hard-cast modes and the Phoenix Down wait while one of them lives. Strangers outside a
  duty never count.
- **The healer-only hard-cast modes** hold the Swiftcast reservation their text promises:
  with Swiftcast ready, nothing is hard-cast any more.
- Swiftcast is not spent for damage in the Summoner rotation; it stays reserved for raises —
  `Use Crimson Cyclone at any range…` and Swiftcast on Ruby Ruin and Ruby Outburst below Ruby
  Rite's level are off by default. Whether a raise is swiftcast follows `Raise with Swiftcast or Dualcast`
  alone, kept per job; the Summoner's own option for Swiftcast on Resurrection is gone.
- **A job that can raise keeps the MP for it.** In combat and in a party, healers, Summoner and Red Mage spend MP on
  damage only while the raise's cost - or "Don't raise below this MP" where that is higher - is left. A healer at
  2600 MP does not cast the damage spell that would take him below 2400 and leave a dead member waiting for MP; heals
  and free casts go on. Setting "Keep the MP a raise needs", on by default.
- **Swiftcast stays ready for the raise.** While a job's raise is learned and "Raise with Swiftcast or Dualcast" is on,
  damage no longer takes Swiftcast unless you switch it on yourself: Red Mage used it for Verthunder and Veraero in
  every burst and for any hard-cast Verthunder III or Veraero III; it now does so only with the new option "Use
  Swiftcast for damage" (off by default), so a dead member is raised at once even while you move. Summoner's Swiftcast
  switches already were off by default.
- **With "Raise with Swiftcast or Dualcast" off, a running Swiftcast is not wasted.** A Swiftcast or Dualcast already
  running now goes to your next spells, as the setting says, and into a pending raise only when it would otherwise run
  out unused. Before, the raise took it at once: a Summoner who pressed Swiftcast for Slipstream while moving lost it
  to Resurrection. The healers' "Swiftcast restriction" holds their other GCDs only while the raise takes it, so a
  healer who presses Swiftcast by hand at a corpse keeps casting.
- **Red Mage raises with no enemy around.** Verraise needs Dualcast or Swiftcast; in a fight the next Jolt
  gives Dualcast. Between two packs or while the boss cannot be targeted no spell gave it, and without
  Swiftcast the raise waited up to Swiftcast's whole recast. RSR now casts Vercure on you there (no
  enemy needed, also at full HP) and Verraise with the Dualcast it brings - where `Hard-cast raise`
  allows a hard cast, and standing.
- **No job raise where only the duty's own raises work.** In the Forked Tower, Delubrum Reginae
  (Savage) and the Baldesion Arsenal everyone carries Resurrection Restricted, and only the duty's
  raises (Revive, Occult Raise, Lost Arise, Raise L) or a healer limit break bring the dead back.
  RSR still picked the dead for Raise, Resurrection, Ascend, Egeiro, Verraise, Angel Whisper and the
  Phoenix Down, spending Swiftcast and casts on raises that bring nobody back while the next GCD
  waited. Those now leave such a body to the duty's own raise, and the mana kept back for the job's
  raise is free for heals and damage there. `DefenseTrace.log` notes each such body and when the
  rule starts and ends.
- **The seconds of protection after a raise are used to heal up when a hit comes right after them.** After a raise you
  are invulnerable to most damage for 5 s, until you begin any action - a cast ends it as it starts. RSR used to press
  nothing in that time. Now, when an enemy cast at you or reaching you lands only after those seconds, or a party
  member is about to die, RSR heals and protects in them: heals, defences and an HP potion, chosen as usual; damage
  and buffs still wait. A healer raises the next member at once while no announced hit lands within the protection. It
  keeps waiting while any announced hit, a marker on you or a BossModReborn prediction could land within the
  protection. `Heal and protect yourself while the raise protection lasts`, **on by default**; off, you act at once
  after a raise. Example: raised at 21 % with a 60 % hit cast at you that lands half a second after the protection
  ends, you get those 5 s to heal instead of none.
- **RSR comes back on when you are raised in a fight.** `Turn off when you die` switched RSR off and
  left it off after a raise. `Turn back on when you are raised in combat`, **on by default**: RSR
  comes back as it was - Auto, Manual or targeting only - once you stand up while the fight goes on.
  Not after you switched it yourself, changed zones or the fight ended. `DefenseTrace.log` notes the
  switch-off, the switch-on and every decision about the protection.

- **Swiftcast for a raise comes late in the GCD, not right after it.** It waited for the first weave window after a
  GCD; when that window went to another ability – Thin Air, which the White Mage takes there for a pending raise, or
  Assize – Swiftcast came one GCD later, and the damage spell in between used up Thin Air (6.6 and 7.6 s from death to
  raise instead of about 2 s). When it fell early, almost a whole GCD lay before the raise, and five times another
  healer raised the same member instantly in that span; Swiftcast then went into a damage spell, and the next raise
  within its recast was cast in full (8.0 s instead of about 1 s). Swiftcast now falls in the late weave window: the
  raise comes with the next GCD as early as before, the first window stays for Thin Air, which the raise then takes,
  and another healer's raise has at most the late window to come first.
- **With your Swiftcast running, a slower raise by another no longer holds yours back.** RSR left a member to another
  healer's raise in progress even with its own Swiftcast already up; that raise landed 9 s later and Swiftcast went
  into a damage spell. With Swiftcast running, RSR raises the member itself when the other raise lands later than its
  next GCD plus one GCD.
- **The trace names why a dead member is not raised.** For each dead party member, `DefenseTrace.log` writes a line
  whenever the reason changes – beyond 30 y, out of sight, not targetable, moving, left to another raise, raise denied
  – with the seconds since RSR saw it dead and the distance; "a candidate" means it is the raise target.
- **Every check sees the same answer on a dead member who is still moving.** The movement of a body was answered only
  to the first question per frame; the raise target choice and the trace asked later and read it as standing.
- **Swiftcast stays for raises there too (Churin and Beiruta).** "[Movement] Use Swiftcast" in the Beiruta
  astrologian, sage and white mage rotations and Swiftcast on Ruby Ruin and Ruby Outburst in the Churin summoner
  rotation are now off by default; the Beiruta red mage uses Swiftcast for damage or movement only when "Raise with
  Swiftcast or Dualcast" is off or Verraise is not learned. Acceleration and every other instant stay as they were.
- **Swiftcast for a raise waits for a heal that saves a life,** as a heal with a cast time would be held back while
  Swiftcast is up. "Raise first" and your own raise command still take it at once.
- **Whether a dead member can be reached past walls is the game's answer,** not RSR's own line. A body the game lets
  you raise is not left lying, and one it does not let you raise does not keep the others waiting.
- **Raise order:** when no tank of your party stands, a dead tank is raised before a dead healer, in light parties
  too.
- **Red Mage, Summoner:** a running Swiftcast or Dualcast goes to the pending raise instead of Vercure or Physick. A
  Red Mage still heals a party member about to die first, because Dualcast comes back with the next spell.
- **Criterion dungeons (normal):** RSR uses Variant Raise II there, on every job.
- **An instant heal goes to a dying member while Swiftcast waits for a raise.** Afflatus Solace and Rapture, Aspected
  Benefic, Eukrasia with its barrier and the Seraphism heals leave Swiftcast running, so the raise follows one GCD later.
  Before, every heal GCD waited for the raise.
- **Swiftcast goes for a raise while you walk.** RSR asked beforehand whether the raise could be cast, and a cast cannot start
  on the move, before an area that lands within its 8 s or under BossMod's cast limit; so Swiftcast stayed unused until you
  stood. In 29 fight logs RSR pressed it on the move in 2 of 189 raises, other players in 63 of 352. The raises of Variant
  Dungeons and Bozja follow the same rule.
- **Swiftcast goes for a raise between chained heals.** After a heal with a cast of about 2 s no ability fits before the next
  GCD, and the raise stood behind every heal: while anyone living was under the heal threshold, the dead player lay there with
  Swiftcast ready. Swiftcast now goes before the next heal, except one that saves a member about to die.
- **Red Mage: Swiftcast raises too.** Verraise went only with Dualcast, although Swiftcast was kept for it. Now it goes with
  either, which brings the dead player up sooner when no Dualcast runs, also on the move. With "Raise with Swiftcast or
  Dualcast" off, Verraise is hard-cast as "Hard-cast raise" says.
- **No Swiftcast for a raise your rotation holds back.** With Red Mage's "Prevent raising during burst combos" on or Summoner's
  "Raise while in solar bahamut" off, Swiftcast went at once and was gone when the burst ended.
- **Astrologian: barriers wait too while Swiftcast runs for a raise.** Helios Conjunction under Neutral Sect could take it, and
  every barrier put the raise off by a GCD. All four healers stop waiting once that raise could not go: too far, out of sight, too
  little MP.
- **Two dead, one already being raised: yours goes to the other.** With Swiftcast running, RSR could pick the one another
  player was raising. The only tank of your party still comes first.
- **Alone, neither Swiftcast nor MP are kept for a raise.** Without another member, and without an alliance "Who to raise"
  includes, both go into damage.
- **White Mage: Thin Air for a raise in any weave window where it costs no time.** It went only in the first window after a
  GCD: with Assize already in it, Raise cost 2400 MP; after a spell with a cast time it took the one place Swiftcast needed.
  Now it goes whenever Swiftcast is already out or on cooldown, when both still fit, or when your MP do not pay for this
  raise and another one.
- **Scholar: no attack stop when you are alone.** Below the MP threshold for emergency healing he stopped attacking even with
  nobody to raise. The threshold is 2400 by default now, the cost of a raise, instead of 2000.
- **Summoner and Red Mage: Swiftcast stays for a waiting raise** even with a damage option for Swiftcast on. The option decides again once
  nobody in reach is dead.
- **Red Mage with no enemy to hit:** the Vercure that brings Dualcast for the raise waits until you have the MP for Verraise.
- **The raise command** uses Swiftcast first when it is ready, also while no global cooldown runs.
- **Phoenix Down** waits for your own raise from the duty: a phantom Chemist or White Mage, or Variant Raise while it is ready.
- **Raises follow the party list you see**, from the top. With "Raise non-healers from the bottom of the party list up" they start at the bottom.
  Healers go from the top either way.
- **An Arcanist can raise**, so RSR counts an Arcanist in the party like a Summoner.

## Mitigation and defensives

- **Two tanks no longer stack Reprisal**, and the second one keeps the 60 seconds of cooldown
  it used to throw away. The same applies to Addle and Feint with two casters or two melees.
- **Paladin and Warrior give Reprisal on raidwides too.**
- **The mitigation debuffs are sustained rather than applied once**, with the duration
  following the level 98 trait.
- **A buster aimed at a damage dealer gets an answer.** Twelve jobs use their reactive line —
  Feint, Addle, Troubadour, Tactician, Shield Samba, Third Eye — when a cast is aimed at them. For a
  tankbuster BossModReborn announces as the next hit, BossModReborn's own list of who is hit decides.
- **Self-healing for damage dealers** (Second Wind, Bloodbath) across ten jobs.
- **Defensive holds give way to the hit.** Dark Knight, Gunbreaker, Machinist, Reaper, Viper, Samurai and Dragoon keep
  weaves free for their burst, but Reprisal, Dark Missionary, Heart of Light, Tactician, Dismantle or Feint for an
  announced hit wait only while a later weave is still free before it; the last one belongs to the mitigation, and a
  defence you ask for by command never waits. These holds and the White Mage's and Astrologian's turns between two
  party mitigations also give way when a party member is at the dying-tank threshold (`Use invulnerability below this
  HP`) or the announced area cast would put someone there; a single-target hold gives way for you or a tank at that
  level. White Mage and Astrologian wait as long as the effect that started the wait lasts (Astrologian 15 s after
  Macrocosmos, 10 s after Collective Unconscious), and only ahead of small area attacks. The Bard, Painter and Dancer
  setting "Prevent the use of defense abilties during burst" is **off by default**, so a raidwide inside the burst
  gets Troubadour, Shield Samba, Tempera or Addle; switched on, it holds without exception. Knockback protection and
  interrupts of Reaper (Soul Reaver, Enshroud, Executioner), Viper (a ready follow-up ability) and Samurai (Zanshin
  ready) wait only for a weave that does not clip.
- **Samurai: Feint stays for the hits the party takes.** The threshold `Health threshold needed to use
  Tengentsu/ThirdEye outside of AOE mit scenarios.` uses Tengentsu and Third Eye only; Feint goes out for
  announced or measured hits, as for every job.
- **Tankbuster markers**: every tank lock-on marker and shared tank laser is recognised, plus two more party-stack
  markers. A marker after which no enemy action reaches the marked member goes on `TankbusterMarkerWithoutHit.json`
  and is no longer treated as a tankbuster - one that has brought a hit in the area before only after two misses in a
  row; a later hit takes it off again. A marker counts until its hit lands, by the seconds it names and what RSR
  measured before: in 30 recorded evenings 226 of 483 hits after such markers came more than five seconds after it. A
  confirmed marker is watched until it has gone, and an action that has once hit the whole party is not taken for a
  marker's hit.
- **Channel locks hold actions only until the announced hit lands.** `Don't break Passage of Arms` is **on by
  default**: Passage of Arms ends with the paladin's next action, and RSR casts it only for an announced area hit, so
  without the lock the next GCD or weave often ended the channel before the hit. `Don't break Collective Unconscious`
  stays off by default. Passage of Arms protects the party even when you have to walk: its mitigation lies on the
  party for five seconds from the press on, so RSR starts it for a raidwide in that time even if you stand in an area.
- **Help for the one a tankbuster is aimed at.** When a tankbuster marker sits on another party member — most often
  the other tank — or an enemy casts a known tankbuster at them, every tank puts its help for others on them before
  the hit: Intervention (`Use Intervention on another party member a tankbuster is aimed at`), Nascent Flash (`Use Nascent Flash on
  another party member a tankbuster is aimed at`), The Blackest Night (`Use The Blackest Night on another party member
  a tankbuster is aimed at`), all **on by default**, and Heart of Corundum. Healers put their single-target mitigation
  on the same member instead of whoever the boss is attacking, and Heart of Corundum and Aurora on `Only use on
  tankbuster targets prioritizing self` reach the other tank. Intervention needs no tank stance on its target. Help is
  not given to a member who takes the hit under Hallowed Ground or Superbolide while `Spend only the mitigation a
  measured tankbuster needs` is on; with it on, a healer's single-target mitigation and a tank's help also stay off a
  tank whose measured tankbuster takes less than a large shield absorbs and leaves him at or above your single-target
  heal threshold, and a BossModReborn prediction beside it no longer sends them anyway. Reprisal and the party
  mitigation some jobs spend in the single-target defence wait the same way while such a tankbuster on someone else is
  all that is coming. The first time a tankbuster is met nothing changes: it is measured with that hit. The help also
  goes to the other tank for a tankbuster only BossModReborn announces, when its prediction names as many party
  members besides you as there are other living tanks; a tank who stands under Hallowed Ground or Superbolide past the
  predicted hit gets none.
- **An enemy's cast is stopped by the job's stun first (experimental)** — `Stop an enemy's cast with the job's stun or
  a sleep (experimental)`, **on by default**. Healers and casters stop an area attack of an enemy that is not a boss
  reaching you or two party members, any cast the game marks interruptible — cones, rings and small areas
  included —, and a single-target cast, such as a debuff on you, that a sleep has
  stopped before, when enough of it is left to land in time. An enemy that fully resists a sleep you cast yourself is
  remembered as immune too. A White Mage uses Holy when the caster stands in its radius and can still be stunned;
  otherwise Repose or Sleep goes on the enemy. Swiftcast is never spent on it, a healer does not use it while a member
  is about to die, and with `Don't pull new enemies with AoE` on no area stop reaches an enemy not yet fighting. What
  sleeps show is kept over every session: enemy kinds that resist are not slept again, nor an enemy slept as often as
  its kind takes before it resists, nor an attack that went off although the sleep landed in time; one that landed too
  late makes the next land earlier. A stop counts only when no effect follows within a GCD. `DefenseTrace.log` records
  every stop and sleep and what came of it. Low Blow and Leg Sweep stop the casts an interrupt cannot take, and
  every cast with `Interrupt enemy casts` off.
  Low Blow also covers casts while Interject is not yet learned. An enemy worn out by stuns can be stunned again 60
  seconds after the last one landed.
- **Without a living healer, your defence keeps you alive** — `Without a living healer, spend your defence to stay
  alive longer`, **on by default**. With no healer of the party alive, the single-target defence opens while an enemy
  attacks you, whatever your role, and a mitigation goes as soon as it will be ready again before the next tankbuster
  on you is due — by BossModReborn's prediction, otherwise by the spacing of the tankbusters on you in this fight. A
  tank drops the pull hold and the fixed spacing, and against a tankbuster everything ready goes on it. A tankbuster
  that hits twice counts as one, so mitigation is kept for the next tankbuster instead of being spent on auto-attacks.
- **Interrupt and provoke delays** do what their text says: `Interrupt delay range` and `Provoke delay
  range` delay the interrupt and the provoke, by default not at all, and an interrupt never waits past the
  cast it is meant to stop. A configuration saved earlier keeps its value.
- **Statuses that forbid acting hold you only as long as they must.** Under Pyretic and similar debuffs RSR takes no
  action and cancels a running cast for as long as the debuff lasts, recognised by the debuff's own text, with or
  without a BossModReborn module and also where the "No-casting debuffs" list lacks it, such as a status that turns
  into Pyretic. Before a debuff that punishes when it runs out, such as Acceleration Bomb, only what would still be
  under way at that moment is held; casts that fit and auto-attacks go on. If a bomb hits you after an action of
  yours, RSR stops 3 s before the end of that status from then on. BossMod's announcement of such a moment holds the
  same way: RSR acts until it, instead of standing still from the announcement on, up to 18 s without a heal or an
  attack.
- **The BossModReborn timeline is only read when it is switched on**, and a defence pressed for a hit
  it announces goes out only while a press made now still reaches the server before the end of the
  cast, from your measured round trip — no fixed margin.
- **An enemy cast missing from the game data is passed over.** The area attack and sleep checks skip a
  cast the action sheet has no entry for; before, looking it up failed, and for every frame of that cast
  the rest of the update step was skipped.
- **Each ability picks its own target.** A target rule set by the GCD no longer carries over to the
  commanded action, the emergency abilities, the tankbuster plan and the tank swap: the Paladin's
  emergency Intervention goes to the co-tank, not to whoever has the least HP.
- **No spell runs into Pyretic.** A status that damages every action - Pyretic, Causality - comes with the hit that
  lays it, and an action still under way at that moment takes its damage at once. RSR learns, from every landing on you
  or a party member, which enemy casts lay such a status, and before one of them lands on you it starts no spell that
  would still be casting, presses nothing that would still be under way, and cancels a running cast that would meet it
  - each counted with your measured round trip. Instant actions and casts that finish in time go on, and an enemy cast
  stopped before its end releases at once. BossModReborn's imminent Pyretic counts too. The learned casts are kept in
  `ActionPenaltyCasts.json` beside the other learned tables; a status taken off `No-casting debuffs` is no longer learned
  or waited for.
- **A tankbuster on both tanks gets help on both.** A White Mage's Divine Benison and Aquaveil, and an Astrologian's
  barrier after Macrocosmos or Collective Unconscious, wait for each other only on a target that still carries the
  other's effect. Under a tankbuster on both tanks, Aquaveil goes on the tank without Divine Benison at once instead of
  waiting 15 s, and a tank whose barrier the last hit took gets the next help for the next hit.
- **Gunbreaker: Heart of Corundum on "Full target usage" goes to who needs it.** This is the default. It goes to the
  tankbuster's target first, then to a member about to die, then to the gunbreaker while enemies hit him, otherwise to
  the member the heal target order puts first - not to the member with the fewest hit points, most often a caster at
  full health with a small pool. With "How to use Heart Of Stone/Heart Of Corundum" on "Full target usage" it also
  goes to a member in the critical class without waiting for a tankbuster; below half health it heals at once.
- **Delays never make an action too late.** The provoke delay does not apply when taking an enemy from a co-tank, and
  otherwise ends with the enemy's first hit on the party member it turned to. The dispel delay ("Dispel delay range")
  ends two GCDs before a dangerous status would run out, so Esuna still lands before Doom does. The interrupt delay
  already ended with one GCD of the cast left. A stored interrupt or provoke delay still at the old default of 0.5 to
  1 s is set to none on load.
- **The first raidwide and tankbuster of a fight are known before they hit.** RSR put an area cast on
  its list only after it had hit every member of a party of four or more, and learned a tankbuster
  without a marker only after its first cast at the tank; until then only a BossModReborn
  prediction opened the defence. The shipped lists now also hold the casts cactbot announces as a
  raidwide or a tankbuster, so their first appearance opens mitigation, the heal ahead
  and the tank's own defence where no module predicts them - Occult Crescent's field fights among
  them, where RSR never listed a cast because the owner plays them without a party.
- **A boss behind an invulnerability still counts when it casts.** A targetable enemy carrying a status
  of the invincible list (Storm Wall, Invulnerable and the like) is no target for attacks, and its
  casts went unseen as well: a listed raidwide or tankbuster from it opened no defence and no heal
  ahead. Its listed casts now count like any other enemy's; it is still not attacked.
- **A big cast aimed at a healer or a damage dealer opens his defence.** Until now only a listed
  tankbuster, a marker or BossModReborn did. RSR now learns, across sessions, what each enemy cast
  aimed at a player who is no tank does to him, scaled back to unmitigated - also when an invisible
  helper casts it, one per player, as in many spread mechanics. When such a cast comes at you again
  and would take as much as a large shield or leave you under your single-heal line, your own
  single-target defence opens; aimed at another member, a healer's single defence opens and its help
  goes to that member instead of the tank the boss attacks. Small hits - most trash bolts - open
  nothing. The list window shows the table under "Aimed hits on non-tanks"; `DefenseTrace.log`
  names each measurement and each cast that opened a defence.
- **Long unlisted casts on a tank are learned too.** A cast at its own target, a tank, counts as a
  tankbuster once it reaches the window where RSR takes it for one; before, only casts seen first
  within that window were learned, so none longer than about two GCDs.
- **A bard's, machinist's or dancer's party mitigation is not cast over another one.** Troubadour, Tactician
  and Shield Samba cannot stack, and the game replaces a standing one with the new one whoever cast it. Ahead of a
  raidwide or tankbuster that BossMod announces, RSR now casts yours only when none of the three still covers the hit.
  Before, with a second of these jobs in the party, yours went out over theirs as soon as your own had run out: the
  hit was covered anyway, and the next raidwide inside the 90 to 120 seconds of the cooldown came without it. With
  `Restrict mitigations to not overlap`, the machinist's Dismantle now also waits while another player's Troubadour
  or Shield Samba stands, not only your own Tactician.
- **Deployment Tactics only where it adds a shield.** A scholar's Deployment Tactics spreads the target's Galvanize to
  the party members within its radius. It goes only when the members around its target gain more barrier than they
  already carry and the barrier lasts until the announced hit; upstream spends it with nobody within the radius or on
  a party already under barriers of the same size, where the game changes nothing, and its 90-second cooldown is
  missing at the next raidwide.
- **Each interrupt and provoke picks an enemy it can reach.** RSR used to choose one caster per moment
  from every enemy within 48 yalms, in no particular order, and only then check whether Interject, Head
  Graze, Leg Sweep or a Phantom interrupt could reach it. When that one stood out of range - or was an
  enemy your `Engage settings` leave alone - nothing was interrupted, even with a second caster right
  in front of you. Now every enemy worth interrupting is a candidate, and each action takes the first
  one in its own range. The same for Provoke: an enemy on your healer 10 yalms away is taken even while
  another one 30 yalms away attacks a mage. `Interrupt delay range` and `Provoke delay range` work as
  before.
- **The ranged attack takes an enemy off a non-tank.** While Provoke recovers, a tank uses Tomahawk, Shield Lob,
  Unmend or Lightning Shot on an enemy that attacks a member who is no tank, at any distance up to 20 y. It
  costs one GCD of a combo step, which the ranged attack keeps. It needs your tank stance; without it a second tank
  would keep throwing for GCDs and never pull the enemy off.
- **No interrupt, stun or sleep on an enemy that is not fighting.** An enemy that has not been pulled -
  in the combat state, with a target, or casting at someone - and casts for itself is left alone:
  stopping it protects nobody and pulls it, which in a deep dungeon brings a second pack. This applies
  to every interrupt, to Low Blow on a cast that cannot be interrupted, and to the healer and caster
  stop of `Stop an enemy's cast with the job's stun or a sleep (experimental)`. An area attack that
  reaches you or two party members is still stopped, whoever casts it.

- **More than area attacks are worth stopping.** A sleep or stun went only for a cast that
  hits the party, or one a sleep had already stopped. Now RSR also learns from the landing:
  an enemy cast that puts a harmful status on one member, or that strengthens or heals an
  enemy, is stopped from its second cast on. Learned casts are kept between sessions. Only
  statuses the game shows count, and a cast that a sleep does not stop is not tried again.
- **Melee Leg Sweep stops casts.** Leg Sweep takes the same casts as the sleep, from an
  enemy within its reach. The tank's Low Blow and the melee's Leg Sweep go before the
  attacks of the GCD.
- **A sleep holds.** RSR does not sleep an enemy that a party member damaged within the
  last GCD length, blocked and parried hits included. An enemy whose sleep broke early
  counts as fought until the fight ends. The old locks for the whole fight and the floor are
  gone, so one broken sleep no longer stops the sleep on other enemies.
- **Your own auto-attack no longer wakes the sleep.** The enemy RSR targets for its sleep no
  longer counts as fought, so the choice no longer jumps between enemies every frame.
- **Every own sleep is recognised.** RSR sees its sleep at the enemy's status, whichever press, rule or hand put it
  there. An enemy whose sleep broke is marked as fought, and no second sleep goes on an enemy you are already casting
  one on.

- **A sleep that did not go out names the first reason.** "sleep not cast …" names the first reason the rule gave
  after the sleep was chosen, and the last when it differs; "the cast ended" follows every lapsed sleep and no longer
  hides the reason the GCD went elsewhere.
- **No defence at a training dummy.** A dummy targets you and never hits, and RSR counted that as being attacked:
  every role kept its single-target defence open, and a tank alone pressed its mitigation on cooldown. An enemy now
  counts as attacking only once it hit you in this fight. The Warrior's Bloodwhetting alone in the party follows the
  same rule: on cooldown while an enemy attacks and no healer lives, never at a dummy.
- **A sleep you cast by hand is not repeated.** After your own sleep cast ends, RSR waits one GCD for its status
  before choosing that enemy again, so a press the game carried out without RSR is not followed by a second sleep on
  the same enemy.
- **Healers: single-target defence for a tankbuster opens under several attackers.** An unlisted cast opens it only
  when its caster is the tank's only attacker or a boss, so trash in a pack does not, and several enemies on the same
  tank do not shut it.
- **Dark Knight: Oblation is checked on its target.** The second charge does not land on someone who already has it,
  and one on yourself does not keep it from others.
- **Reprisal, Addle and Feint on a boss count for the hits of its invisible helpers.** Many raidwides and some
  tankbusters are cast by a helper you cannot target. The logs show that a debuff on the boss reduces them just as
  much, so the predicted size of the hit, the plan for a tankbuster and the learned damage figures include it.
- **On a double tankbuster the help goes to the tank it is more likely to kill.** RSR compares health, barrier and
  mitigation with the hit itself instead of counting the protective effects on each tank, so one under Rampart and
  Intervention, who takes more, gets the help before one under Damnation.
- **A countdown the game speeds up is read at its real pace.** Althyk's Time and Tide (Euphrosyne) makes the status
  before Pyretic, and the one that turns your gaze into Seduced, run out five times as fast as shown. RSR stops acting
  and turns away from Nymeia at the real moment, with or without a BossMod module, and keeps fighting until then.
- **The Orbonne Monastery and Lakshmi: the duty actions.** RSR raises Heavenly Shield against Mortal Blow and Divine
  Ruination too, not only against Judgment Blade, and only while the caster stands in front of you, where the shield
  protects; two Mortal Blows at once are lethal.
  - Heavenly Sword is used up to 60 degrees off your facing and from the edge of the target, instead of only straight
    ahead.
  - Against Lakshmi, Vril is not spent on an ordinary Stotram or on a tankbuster aimed at someone else, and it is used
    before Alluring Embrace, which kills without it.
- **Heavenly Shield ends with your step.** After a step has ended it, RSR acts again at once instead of holding
  everything until the cast lands.
- **A companion healer counts as a healer even if you do not heal the companions.** With "Heal and raise party NPCs"
  off, a tank in a duty with NPC companions spent his defence as if nobody healed him.
- **An untested sleep no longer goes ahead of a heal.** To stop an enemy's cast, a healer or caster slept it before a
  heal that was due, even where nobody knew whether sleep works on it. Now only a cast a sleep has stopped before goes
  ahead of the heal; others are tried on a free GCD. Holy's stun keeps its place. A job without a heal of its own, as
  Black Mage or Pictomancer, tries it at once.
- **Own healing and barriers no longer wait for the attack abilities.** The Warrior's Bloodwhetting, Thrill of Battle and
  Equilibrium below their thresholds, the Samurai's Tengentsu, the Summoner's Radiant Aegis ahead of a raidwide, and Liturgy of the Bell,
  Seraphism and Panhaima into a series of hits went only when no attack ability was ready, several GCDs later in a burst.
- **Party mitigation waits for the announced raidwide.** Troubadour, Tactician, Shield Samba, Kerachole, Holos and Panhaima no
  longer go on a hit at one member who takes it covered, when BossModReborn announces a raidwide after they have run out and
  before they are back. Reprisal, Feint, Addle and Dismantle already waited.
- **Held single-target defences go out before a tankbuster that would leave the tank nearly dead.** The White Mage
  keeps Aquaveil back while Divine Benison still stands on the tank, and other jobs hold a defence for their damage.
  That now ends when the measured tankbuster would drop him to "Use invulnerability below this HP" or below. It used
  to end only once he was already that low.
- **Interrupts stop every interruptible cast that threatens you.** Interject, Head Graze, Leg Sweep and the phantom
  interrupts skipped cones, rings, small areas and casts under 2 seconds. Now they stop them while there is time. Leg
  Sweep and Low Blow no longer go on an enemy a stun cannot hold; Leg Sweep never goes on a boss.
- **Mitigation before a hit goes ahead of a heal over time.** Asylum, Whispering Dawn, Physis, Aurora and other
  abilities that only heal over time took the last weave before an area attack, and the mitigation came too late to
  count. They now wait until the open defence has gone. A member about to die gets a heal that works at once, and no
  weaponskill or spell is put off for a heal over time any more.
- **A stun to stop a cast goes only while it can still take hold in time.** Holy stuns about two seconds after its
  hit, a sleep one second, Low Blow and Leg Sweep half a second, and RSR did not count that. 14 of 21 Holies meant to
  stop a cast in the recorded fights came too late. White Mage now uses Repose where that still arrives and attacks on
  otherwise. Holy as an area attack is unchanged.
- **RSR knows whom each announced tankbuster hits** (needs BossModReborn 7.5.8.40 or later). Also when a raidwide lands first, your cooldowns stay for
  your own tankbuster, and the other tank gets Intervention, Nascent Flash, The Blackest Night or Heart of Corundum for his. A healer protects
  the tank who is named, and RSR helps a healer or a damage dealer who takes a bait.
- **Paladin spends Shield Bash only on a cast it can stop.** A boss or an enemy immune to stuns no longer costs the combo a GCD. It also goes where Low Blow
  is switched off or not learned.
- **Low Blow on the move:** a tank who is running now stuns an enemy whose cast would hit the party or do other harm. An ordinary spell at the tank
  still does not hold back the pack he is gathering.
- **Reprisal is kept when the announced tankbuster needs no help.** When BossModReborn names only members who are covered, such as a tank under Hallowed Ground, Reprisal stays ready for the next hit.
- **Tanks:** with Interject switched off, Low Blow and Shield Bash now stop an interruptible cast; before, nothing did.
- **Sage uses Panhaima against a hit at any Addersgall**, after Kerachole and Holos. Before, it went only with one Addersgall or none.
- **Sage covers the tank with Haima whatever the Addersgall**, and with Kerachole when the tank does not need Taurochole's heal. Before, a healthy tank
  got neither before a tankbuster while two or three Addersgall stood, and Holos went in their place.
- **Beiruta's healers protect the tank from his tankbuster again.** When the hit misses the healer, RSR no longer turns down Excogitation,
  Protraction, Exaltation, Celestial Intersection, Divine Benison, Aquaveil, Haima, Taurochole and Krasis on the tank. Their heals on a member about to fall also go
  at the first call.
- **Short tankbusters get help in time.** Most tankbusters RSR has measured are cast for less than 5 seconds, and help for the tank was due for only
  about a second. Now Nascent Flash, Intervention, Heart of Corundum and the healers' shields can go through the first global cooldown of the cast. The
  same holds for a measured hit aimed at a healer or a damage dealer.
- **Hits aimed at several members at once** open the party mitigation, each by what it was measured to do.
- **Casts BossModReborn says to stun are stunned**, on a boss too, for instance Mortal Ray in the Sunken Temple of Qarn. Of several casts to
  interrupt, the one BossModReborn names goes first.
- **BossModReborn's planned actions end with their plan.** If the timeline shifts and the window closes, RSR drops the action. It also queues
  a planned action only once.
- **Statuses that forbid acting:** if the game shortens one, RSR follows. One that hit you for acting just after its end gets a longer wait.
- **"Stop acting while an enemy casts a Gaze/Stop action (Experimental)" holds until the gaze itself.** It also reads the cast of an untargetable helper, which
  ends a second after the boss's own.

## Tank self-protection

- **A tankbuster on the other tank no longer spends your own cooldowns.** The single-target defence
  opened for every tankbuster BossModReborn announced and for every cast an enemy aimed at its own
  target, so Damnation and Rampart went out for a buster BossModReborn had marked as not hitting you.
  It now spends a defence that protects only you only when the hit reaches you (see "Area defence asks
  whether the party is hit; your own cooldowns ask whether you are."); an announced tankbuster whose targets BossModReborn does not name still
  counts as hitting a tank.
- **A measured tankbuster gets the mitigation it needs** — `Spend only the mitigation a measured tankbuster needs`,
  **on by default**. When a tankbuster the table has measured is cast at you, RSR works out what it takes under what
  will still stand when it lands — your own mitigation, a co-tank's Reprisal, a healer's mitigation or barrier —
  against your HP now, and spends the cheapest set of your own ready mitigations, by cooldown, that lets you survive
  it: one if one is enough, two or more stacked if not, none if the hit is survivable as it stands, each pressed late
  enough to still stand when the hit lands. Party tools such as Shake It Off or Divine Veil are left to the area
  defence. While that tankbuster is the only one known to be coming at you, everything else aimed at you is held for
  the next one, from whichever part of the rotation would have used it; help for another party member, heals and area
  defence that reaches beyond you still go out. If a planned mitigation has not gone out by the last GCD before the
  hit, the hold opens. The plan is recomputed all the time, so a heal or a Reprisal that lands before the hit makes it
  smaller. A measured tankbuster cast at no other party member while a tankbuster marker stands on you is planned like
  one cast at you. A set counts only if it leaves you above `Use invulnerability below this HP`; otherwise the plan
  takes the invulnerability. Reprisal joins a set only when no set without it survives, so it stays for the next
  raidwide. The plan stops pressing one measured round trip before the end of the cast, retries a press refused under
  a stun as soon as the stun ends, and takes the invulnerability when the presses left are too few for the cheapest
  set. Below the level of the trait that sets their duration, Reprisal, Sheltron, Nascent Flash and Intervention count
  with the duration their tooltip shows at your synced level. Living Dead counts as cover only while somebody can heal
  you afterwards: with no healer, no enemy in reach or a downtime ahead, Walking Dead would kill you, so RSR presses
  the cheapest set that survives the hit; with the healing secured, or when nothing would survive the hit, it holds
  everything back. Tankbusters announced only by BossModReborn, and actions not yet measured, keep the ordinary
  single-target defence. A member about to fall gets Heart of Corundum, Nascent Flash or Intervention, a damage dealer
  included, when your invulnerability can take the measured tankbuster instead; Living Dead does not count for this.
-  **The invulnerability only when nothing less survives** —
  `Use the invulnerability before a tankbuster nothing less survives`, **on by default**. Only when
  no set of your mitigations would get you through does RSR use Hallowed Ground, Holmgang, Living
  Dead or Superbolide before the hit — no earlier than its ten seconds less one GCD. With the
  mitigation setting off, only what already stands counts. It does not depend on the dying-tank
  threshold: setting that to 0 switches off only the old reactive use. Only if nothing survives and
  the invulnerability is not there to use — on cooldown, switched off or refused with no retry left
  before the last GCD before the hit — does everything go, in the hope of someone else's debuff or
  barrier; never on top of the invulnerability. Under Hallowed Ground or Superbolide past the hit,
  nothing aimed at you is spent, and a healer spends no single-target mitigation for a tankbuster on
  a tank standing under one of them past the hit.
- **A marker without a cast is met with the hit that followed it before.** RSR learns per boss and marker - bosses of
  one dungeon often share one - which hit followed and how soon, and plans the next one like a tankbuster with a cast:
  the least mitigation that survives it, or the invulnerability if nothing less does. Mitigation is held back only
  under a planned invulnerability.
- **The time a press needs to reach the server** is measured from the moment the request actually leaves,
  matched to the effect that answers it; every press counts, your own too.
- **Pull mitigation counts what attacks you.** `Use tank mitigation when this many enemies target you`
  opens the pull defence whenever that many enemies within 3 yalms target you and you have attacked one of
  them; unpulled packs nearby, casters at range or the other tank's adds no longer keep it shut.
- **Healing before mitigation in a pull** — `Hold mitigation in a pull until your health needs it`, **on by default**,
  with `Health your mitigation waits for` (25 %). Your short mitigation goes at once; the big mitigation and Rampart,
  Reprisal, Arm's Length for its Slow, Camouflage, Bulwark, Dark Mind and Oblation on yourself wait until your health,
  at the rate measured net of every heal and mitigation, would fall below that line within their duration, and then
  each goes as soon as it is needed. In the model the tank dies about a fifth to a quarter less often when a pull
  presses the healer; the healer casts 1 to 3 % more heals. A tankbuster, a cast aimed at you, a BossModReborn
  tankbuster and danger to you or a tank open them as before; a trash mob's spell at you does not — only a known
  tankbuster on a tank (a marker, a cast from the tankbuster list or one RSR has measured).
- **Mitigation is not spread too far apart in synced content.** Below the level that gives an ability its second charge, RSR
  took it for still running longer than it was and held back the rest of the mitigation.
- **Attacks that hit several times at once are counted in full.** RSR reads damage the game has announced but not yet
  applied, to react to a deadly hit in time. When one attack strikes the same character two or three times, every hit
  counts, for tank invulnerabilities and for healing.
- **One big mitigation per predicted tankbuster, first in line.** For a tankbuster BossModReborn predicts on you,
  every tank casts its big mitigation (Damnation, Guardian, Shadowed Vigil, Great Nebula and their lower forms) before
  the smaller ones, and Rampart only when the big one is not taking that tankbuster, so with tankbusters about a
  minute apart they alternate instead of both landing on one hit and neither on the next. Outside a pull neither waits
  a fixed time for the other: each goes once it is ready and the other has run out, so no tankbuster in between meets
  you with neither. Reprisal, Feint, Addle and Dismantle wait for a raidwide BossModReborn announces that the debuff
  would otherwise miss, on every role, as long as whoever the tankbuster strikes stays out of danger without it - by
  the measured hit or by a tank's big mitigation lasting until it lands. When BossModReborn announces a tankbuster
  right behind a raidwide and cannot say yet whom it hits, RSR reads markers, casts and whom the boss attacks before
  it spends Rampart or the big mitigation; if such a hit lands on you after all, unnamed tankbusters count as yours
  again in that duty.
- **Shirk hands the boss to your co-tank when the next tankbuster would kill you** — `Shirk the co-tank after a
  tankbuster that leaves you in danger`, **on by default**. With another tank in the party, RSR Shirks that tank after
  a tankbuster on you - with the next one announced by BossModReborn not before two GCDs ahead of its cast, so healing
  can answer first - when the buster left you with a vulnerability debuff or so low that a repeat of the hardest
  buster measured would kill you, and your invulnerability is not ready. It does so only when the party's enmity on
  the boss shows the co-tank will take it over: Shirk moves a quarter of your enmity, so below half of yours nothing
  would change. A co-tank in danger themselves gets nothing; of several candidates it picks the one the fewest enemies
  are attacking, then the one with the most HP. Once your co-tank has taken the next tankbuster, your debuff has run
  out, you are above that line again and your invulnerability is ready, RSR provokes the boss back - without waiting
  for the invulnerability when he would take his next tankbuster still vulnerable while you carry nothing; while you
  are still in danger, the automatic Provoke no longer takes the boss off a co-tank who drops low. A Shirk that did
  not move the boss raises the bar for the rest of the fight. The manual Shirk command no longer targets you yourself.
  A lowered resistance counts like a vulnerability, for this and for taking the enemy over, once a tankbuster has laid
  it in the current area: some bosses mark the swap that way.
- **The Blackest Night** repays its 3000 MP only when the barrier is fully absorbed. `When to use The Blackest Night
  on yourself` defaults to a tankbuster, a big pull with no other mitigation, or below the health threshold; in a pull
  it also waits until the damage you took over the barrier's duration reached the share its text names (`In a pull,
  use The Blackest Night only once the damage you take would break it`, **on by default**), so a soft pack keeps the
  MP for Edge of Shadow. On a pull it waits while a White Mage's Holy keeps the pack stunned, also while a stun is on
  its way, as Holy's stun lands 2 to 3 s after the hit — one GCD after the stun ends, longer only while a Holy is
  visibly being cast into the pack. The white mage can hold Holy while a tank carries the barrier (`Hold Holy while a
  tank carries The Blackest Night`). It and Oblation on a low party member are not held in the burst window, and they
  pick their target among the members under their health threshold, a member just raised included: his raise
  protection ends with his first action, before the barrier would. While a barrier waits to be spent on a group pull,
  what would starve it waits: Dark Missionary and Reprisal for a barrier on any party member, Oblation on yourself,
  Dark Mind and Arm's Length for its slow for one on you. It does not go on a pack that is about to die, as each
  attacker's recent damage counts only for as long as that enemy still lives; in the measured fights this drops 13 of
  29 barriers that ran out unbroken, at the cost of 3 of 38 that broke. Before a pull it goes only with your tank
  stance on, and not at a boss whose first seconds have not broken it.
- **Dark Knight: `Keep at least 3000 MP` also when Darkside runs out.** Edge of Shadow keeps what The
  Blackest Night costs, unless Dark Arts makes it free; with little MP, Darkside may lapse until there is
  enough.
- **Living Dead and Walking Dead.** `Withhold healing under Living Dead` is **off by default**, since RSR also fires
  Living Dead as a last-ditch save: then Living Dead counts as protection nowhere RSR decides on healing, and the dark
  knight is healed normally, as the setting's text promises. With it on, a lowered healing threshold applies while
  more than two GCDs of Living Dead remain, so the death effect can occur - only while an enemy is in his reach, he
  can act, no downtime is announced and a healer stands ready, otherwise he is healed normally; within two GCDs the
  normal threshold returns. Under Walking Dead the dark knight heals himself by attacking: healers give him a HoT, and
  full healing starts once the timer runs out, no enemy is in reach, BossMod announces a downtime, a tank limit break
  is up, or his own course will not reach full health in time.
- **Warrior: Thrill of Battle and Bloodwhetting before the hit.** `Use Thrill of Battle before a tankbuster on you`
  (**on by default**) casts it ahead of an announced tankbuster on you: 20 % more maximum HP, and the healing after
  the hit 20 % stronger; it stacks with Bloodwhetting instead of waiting behind it. On a pull, `Use Thrill of Battle
  when your health will fall below its threshold within its duration` (**on by default**) casts it as soon as your
  health, falling at the measured rate, would pass `Thrill Of Battle Heal Threshold` within its ten seconds; where the
  healers hold you steady, it waits. `Use Bloodwhetting/Raw intuition on single enemies` is **on by default**, so
  Bloodwhetting also goes out for a lone boss's tankbuster. A running Bloodwhetting no longer stops the defence or
  counts as one of the big mitigations Rampart and Damnation wait for; outside a pull each of those two goes once the
  other has run out.
- **Warrior: Shake It Off keeps your Damnation for the tankbuster.** Shake It Off dispels Damnation, Bloodwhetting and
  Thrill of Battle. As a heal for a single party member it waits while Damnation or Bloodwhetting runs, or while a
  raidwide is announced after its barrier would end and before it is back; at a raidwide it waits only when a
  tankbuster on you lands before Damnation ends. Both give way when a party member is about to die. Dispelling Thrill
  of Battle is allowed: the barrier is sized on the raised maximum HP. Between levels 68 and 81 it does not go out as
  a single-target heal while Raw Intuition is up, which it would dispel for 2 % more barrier, unless someone is about
  to die.
- **Arm's Length goes out for its Slow, not for a boss's tankbuster** (`Use Arm's Length on a pull for its Slow`, all
  four tanks, **on by default**): +20 % recast on every enemy that strikes you. A pull is the global
  "Use tank mitigation when this many enemies target you" for defensive abilities, counted on ordinary enemies only — bosses do not count;
  a slowed pack is left alone, and a BossModReborn knockback in the gap keeps it. The single-target
  defence no longer casts it as a last resort on a boss alone in the arena, where it softens nothing and
  is then missing for the next knockback, and for Paladin, Warrior, Dark Knight and Gunbreaker this
  setting has the last word.
- **The co-tank Provoke** no longer pulls the boss off a tank standing under Superbolide,
  Living Dead or Holmgang.
- **Taking the enemy from a co-tank in danger** has its own setting, `Take the enemy from a co-tank in danger` (**on
  by default**): at your invulnerability HP; when BossModReborn announces his next tankbuster and he would take it
  still vulnerable or would not survive it by his HP trend, reckoned with the hardest one learned from that enemy, the
  first of the fight included — two GCDs before its cast, so healing gets its chance first, since a cast already aimed
  at him or a marker on him cannot be turned away; and when he shirks to you. Not while you are in danger or
  vulnerable, not while he is impervious, not when the announced tankbuster hits you anyway. Your stance goes on first
  if it is off. If the enemy's next tankbuster still hits him, RSR stops taking that enemy on an announcement for the
  rest of the fight. `Provoke when there is another tank in the party` does only what its text names, and `Provoke any
  enemy not on the Don't provoke list` respects the list. A Dark Knight co-tank under an emergency Living Dead is
  relieved too, as the next hit would send him into Walking Dead; with a tankbuster aimed at him the enemy stays.
- **Provoke only for the own party.** An enemy attacking a player outside the party, or a figure such a player owns,
  is no longer a reason to provoke - neither as an enemy on a non-tank (`Provoke when there is another tank in the
  party`) nor as an enemy taken from a co-tank in danger; trust companions and escorts still are. Before, both asked
  only whether the enemy's target was a tank, whoever's it was, so outside its own FATE a tank provoked enemies
  chasing strangers. An enemy of your own FATE is treated like any other, also with `Provoke any enemy not on the
  Don't provoke list` off: one on a party member is provoked, one on another player is left to them.
- **A tankbuster of several hits is planned as one.** The tankbuster table adds up what all hits of one cast take on a
  tank - also hits that land under another id or from a helper, matched to the cast by its name - and keeps the sum
  under the cast the plan reads, with the time from the first hit to the last. The plan sizes its mitigation for the sum
  and counts only mitigation that still stands at the last hit, and it presses the invulnerability late enough to last
  through the series, at the latest one GCD before the cast ends. An invulnerability that runs out before the last hit
  no longer holds the rest of your defence back. A tankbuster of one hit is planned as before.
- **The invulnerability against a hit already on its way.** The game reports a hit some tenths of a second before it
  takes the HP (0.58 s in the median in the owner's logs). Once the damage reported on a tank and not yet taken
  reaches his HP - the game reports what a barrier leaves of a hit, so HP alone count -, Holmgang or Living Dead
  goes out at once, ahead of every other emergency action, instead of waiting for an HP
  under the threshold that never shows. Option `Use the invulnerability when damage already reported would kill you`,
  on by default. Heals on their way are not counted. Several hits on their way are all counted, for the
  invulnerability and for the priority of a heal; when one lands, the smaller ones still to come stay counted.
- **Warrior: mitigation is up when Holmgang ends.** Near 1 HP under Holmgang, Damnation and Bloodwhetting go in the
  last GCD of Holmgang, so the next hit does not find you without mitigation.
- **A tank's area attack around himself does not wait for an enemy with spikes** while another enemy it would hit is
  attacking a member who is no tank. It needs his stance, stops when his own HP are critical, and is tried at most
  twice per loose enemy.
- **All four tanks hit every enemy around them twice before single-target chains.** When the chosen weaponskill would
  miss an enemy that attacks a member who is no tank, or one the tank has hit at most once, the area combo goes first.
  Actions that hit it anyway stay, and a running Gnashing Fang chain or expiring stacks of Inner Release, Delirium or
  Requiescat are not interrupted. Below level 72 the Gunbreaker also uses the Gnashing Fang chain and Burst Strike in
  a pack only where they deal more than the Demon Slice combo.
- **Warrior and Dark Knight defend themselves as the second tank too.** Bloodwhetting, Raw Intuition, Vengeance and Shadow Wall
  went only while the boss looked at you - not on a tankbuster marker of your own beside the other tank. Equilibrium was
  missing below its threshold and Dark Missionary at every raidwide for the same reason.
- **The enemy comes back from a vulnerable co-tank at once.** After a swap RSR provokes it back as soon as the co-tank has
  taken his tankbuster and would take the next one still vulnerable while you carry nothing. Before, it always waited for
  your invulnerability, up to seven minutes. It waits while he is invulnerable and until a series of hits on him is over.
- **A swap after a tankbuster worth more than your whole health ends.** You counted as in danger for the rest of the fight:
  the enemy never came back, a full co-tank was no receiver, and a dying co-tank kept his enemy. Now the line is what the hit
  took through your mitigation.
- **The enemy goes to the co-tank only when healing cannot answer.** With the next tankbuster announced by BossModReborn, Shirk
  waits until two GCDs before its cast: healed by then, you keep the enemy. Before, it went right after every tankbuster that
  left you low. What the co-tank would take is read from the hits he took this fight, with his own mitigation in them; an
  enemy that jumps back to you raises the margin for the next swap; and bosses whose tankbuster comes from an unseen helper
  can now be swapped too.
- **The second tankbuster under a vulnerability is reckoned harder.** When a tankbuster still leaves you vulnerable and the
  next one was never measured under that, RSR reckons with the hardest vulnerability it knows: a set of mitigation where that
  is enough, otherwise the invulnerability, otherwise everything. It holds nothing back beside it.
- **Dark Knight: The Blackest Night goes on a measured tankbuster that breaks it.** Once every hit of the same tankbuster took at
  least a quarter of your health this fight, the barrier goes up beside the planned mitigation: it breaks, and Dark Arts
  returns its cost. Before, it stayed back when you survived without it. A tankbuster on another member at the same time keeps
  it for them.
- **Dark Knight: in a pull the barrier goes first and alone.** It came behind Reprisal, Oblation and Arm's Length and stood under
  them, where fewer barriers break. Now they follow it. It waits for one of your own still running, unless you are in
  danger or no healer lives. Low health and an unmeasured tankbuster also bring the barrier ahead of the smaller mitigations.
- **Dark Knight: a barrier holds mitigation back only where that pays.** Not with a boss in the fight, not under a tankbuster on you,
  not without a living healer, and only while your pack attacks whoever carries it.
- **Dark Knight: The Blackest Night in the countdown is judged per boss.** One barrier that ran out kept it out of every later
  countdown in the area. Now the first seconds of each fight count, and a boss who opens harder brings it back.
- **Warrior: Holmgang without a living healer no longer holds the mitigation back.** Holmgang lets the tankbuster through and
  leaves 1 HP, and nobody heals him after it. RSR now presses the cheapest mitigation the hit is survived with, as it already
  does for Living Dead.
- **A tank gives a needed mitigation away only if he stands after it.** His invulnerability takes the tankbuster over for a
  member about to fall. With Holmgang that needs a living healer, with Living Dead an enemy in reach and a healer.
- **Gunbreaker: Heart of Corundum and Heart of Stone go on yourself in a pull.** By default they went only on the target of a
  tankbuster, and a pull has none, so the 25 s mitigation stayed unused there. "How to use Heart Of Stone/Heart Of Corundum"
  and "How to use Aurora" now start on "Full target usage": the target of a tankbuster, then a member about to die, then you while enemies hit
  you, then whoever needs healing most. A choice you have saved stays.
- **Paladin: Intervention goes to who needs it.** The rule for saving someone looked at the member with the most HP and so almost
  never fired. It now takes the member most in danger, keeps the gauge while you need Holy Sheltron yourself, and helps any
  member a tankbuster is aimed at, not only the other tank.
- **Dark Knight: Oblation helps the target of a tankbuster** when The Blackest Night cannot, or beside it. Only with both charges
  up; "Use Oblation on another party member a tankbuster is aimed at" turns it off.
- **In a pull your big mitigation waits a little longer.** `Health your mitigation waits for` is 25% by default instead of 30%: in
  a model on the same random runs fewer tanks die, for about 2% more healing GCDs. A value you set yourself stays.
- **The big mitigation goes first on every tankbuster RSR sees coming.** Without a BossModReborn module, a marker or a listed cast got
  the short mitigation first and the big one a weave later, sometimes after the hit.
- **No mitigation while you cannot die.** Under Hallowed Ground and Superbolide, and low under Holmgang or Walking Dead, your own
  defence waits until the last GCD of it and then covers the hits after it.
- **Paladin and Gunbreaker keep their invulnerability when it comes too late.** Hallowed Ground and Superbolide do not stop a hit
  the game has already reported; RSR spent them on it and you fell all the same. Holmgang and Living Dead still go.
- **Warrior: Shake It Off no longer strips Damnation or Bloodwhetting in a pull** for an area cast that endangers nobody; Reprisal
  goes instead.
- **The invulnerability waits for the rest of your defence.** With "Spend only the mitigation a measured tankbuster needs" off,
  it was drawn ahead of a ready mitigation that survives the hit. It now waits until the last GCD before the hit.
- **Tanks: an enemy on a healer or damage dealer is fetched at any distance while Provoke is on cooldown.** Shield Lob,
  Tomahawk and Lightning Shot skipped an enemy within 3 yalms. The area combo now goes first where it reaches that enemy,
  and nothing more goes to it once you lead its enmity: then a mechanic holds it, not enmity.
- **Tanks: the area combo against two enemies only where you hold them for others.** Alone, or without your stance, it now
  starts where it deals at least as much per GCD as the single-target combo at your level: three enemies from level 94.
  In a party with your stance it stays at two, for the enmity on the second enemy, unless another living tank holds that
  one already.
- **Orbonne Monastery, Agrias: Heavenly Shield against Divine Ruination.** With Agrias's tether on you, RSR holds up the shield against
  Divine Ruination too. The hit no longer lands. You see the shield go up as the cast runs out, if you face her.
- **Two tankbusters in a row.** How much a vulnerability makes the second hit worse is no longer read from actions that turned out to hit
  the whole party. Your cooldown for the second hit goes by the hits on the tank.
- **A raidwide that became a tankbuster counts as one again.** Once a listed area action lands on tanks alone with another member in reach, your
  cooldowns answer it.
- **Provoke goes ahead of ordinary heals**, behind the heal on a member about to die. With a delay for Provoke set, RSR stops waiting once the
  enemy can strike the member it turned to.
- **An enemy beside you that attacks a member is provoked too.** Upstream leaves it out within 5 yalms of you, so a small boss beside a tank who was
  just raised kept hitting the healer. In a pack your area combo goes first, twice at most; after that Provoke goes, or your ranged attack
  while it recharges.
- **Warrior: Equilibrium goes in the last seconds of Holmgang**, not only after it has run out. You leave Holmgang with about a quarter of your HP
  instead of 1.
- **Off-tank with adds on you:** a tankbuster on the main tank no longer releases your own big mitigation, Rampart and Arm's Length. They wait
  until your health needs them or a tankbuster comes at you. Reprisal still goes for the main tank.
- **Provoke and Shirk go by the tankbuster that hits the tank in question.** An announced bait on a damage dealer no longer makes you take the boss
  from the other tank.
- **Tanks keep Rampart and the big mitigation for two tankbusters, not one.** Whichever covers a predicted tankbuster holds the other back, also when Rampart
  went first; and Rampart steps in when the big one ends before the hit.

## Movement safety

With `Check where movement actions land`, **on by default** (it was off and named after BossModReborn alone), RSR asks
before every action that moves you on its own - Elusive Jump, Hell's Ingress and Egress, Hissatsu: Yaten, Displacement,
Repelling Shot, En Avant, Smudge, Aetherial Shift, Shukuchi - BossModReborn's danger zones and, with vnavmesh or MappingTheRealm
running, whether there is floor where you land:
- **Jumps and fixed dashes land outside danger and on floor.** The landing point is computed from the distance in the
  effect text; Repelling Shot jumps away from the enemy. A jump over an abyss or into a hole in the arena stays out,
  with or without a BossMod module; where neither has a mesh for the place you stand, nothing changes. The game
  itself is asked for floor too: leaps onto a target, dashes and backsteps stay out over an arena section that broke
  away, without either plugin and right up to the edge. On `/rotation MoveForward` or `MoveBack` a fixed dash waits while its
  landing point lies in a danger zone, for as long as the command lasts ("Special state duration", 3 s by default),
  like every dash onto a target. "Skip the check where this movement action lands (BossModReborn, vnavmesh or MappingTheRealm)" in the
  action's settings turns it off for that action. The trace writes "movement check: ... held - ...". When a nameless
  enemy ring without a cast - a death wall - reaches you or a party member, the trace writes "arena edge: ..." once
  per action and area.
- **Without BossModReborn, RSR looks at the casts itself.** A leap, dash or backstep waits while it would end in an area an
  enemy is casting right now and you stand outside it. Standing in the area already, you may leave by it.
- **Regress and Between the Lines ask for the floor,** so they do not carry you to a platform that has broken away.
- **A gap closer is not withheld when there is nothing to close** — at 0 yalms between the
  hitboxes, the distance the game shows. The check measured the line to the boss's centre, so an
  area under a large boss refused the dash, and on Summoner Crimson Strike with it.
- **Leaps count as movement**: Dragonfire Dive, Stardiver and Forked Raiju.

**Gap closers that leap onto the target keep to your distance.** `Only use damaging gap closers within
this distance` (3 yalms by default) holds for the leaps as for the dashes — Intervene, Primal Rend,
Crimson Cyclone, Stardiver, Dragonfire Dive —, together with any limit their rotation sets. A move-forward
command, your own press, the countdown and the switches marked "Dangerous" or "at any range" are not
limited; standing at the enemy, a leap is only damage.

**Monk, Viper and Dragoon dash to the target at the pull only from out of range** — `Dash to the target
at the end of the countdown when out of melee range`, **on by default**: in the last half second of the
countdown, only when the target stands beyond melee range, and only to it.

`No fall damage` under Extra (off by default): the game's fall damage function returns zero, so a
fall from a height costs no HP. The hook and its signature come from Henchman's hacks (AGPL-3.0,
credited in the file). If the game version does not have that function, the setting switches itself
off.
- **No ranged attack right after every dash to the target.** Lightning Shot after Trajectory, Writhing Snap after
  Slither, Unmend after Shadowstride, Tomahawk after Primal Rend, Piercing Talon after Stardiver or Winged Glide and
  Throwing Dagger after Forked Raiju are held for one GCD at most, as after Intervene, Onslaught or Dragonfire Dive:
  the player stands at the target now. A target that runs off after your leap does not leave the GCD empty. After a
  jump that is no leap onto a target the ranged follow-up goes: Piercing Talon after Elusive Jump, the Reaper's free
  Harpe after Hell's Ingress - unless Hell's Ingress ends at an enemy, then Slice goes first.
- **No spell that BossMod already knows you must leave.** When BossModReborn reports how long you may still cast
  before you have to move (its cast limit: set by its movement module from the leeway on its path, and to zero while a
  knockback is pending or casts are held), RSR no longer starts a spell that lasts longer - BossMod's own rotation
  skips such spells the same way. An instant GCD goes instead. No spell is started either while BossMod's AI asks to
  cancel casts. While you hold a movement key yourself, that zero is not counted, so the movement lock works as you
  set it. Each time a spell is held for this, `DefenseTrace.log` writes one line.
- **Casters take their instant when no spell fits.** When even the job's shortest spell does not fit under
  that limit, or would still be casting when a status that damages every action lands, RSR now counts it as
  "no spell can start", like moving: a Black Mage spends Polyglot, an Astrologian or Sage puts the damage over
  time on again where that pays. Before, only each spell was held, and the GCD could stay empty.
- **`Lock movement while casting` no longer holds you in danger.** During a spell it lets go once the game has the
  spell (the slidecast window, where moving no longer breaks it), while BossMod's AI moves you, or when your spot is
  in danger before the spell ends: BossMod forbids it, or RSR sees a hit only a step avoids. It also lets go while any
  head marker stands on you, until its hit has landed, while a marker other than a tankbuster's stands on a party
  member, and when a harmful status on you runs out before the spell ends. Before a spell the same, and while you walk
  out of danger RSR starts no spell that would stop you there. Before, the lock held you - and BossMod's AI - in the
  area to the end of the cast bar.
- **Every channel that ends on moving is held against BossMod's walking for position, until walking is needed.** Beside
  Passage of Arms, Flamethrower and Improvisation the lock now knows Collective Unconscious, Meditate, and the Blue
  Mage's Phantom Flurry, Apokalypsis and Chelonian Gate, all ticked by default. With BossMod's movement module the
  channel runs as long as BossMod's own leeway on its path lasts - the limit up to which BossMod lets its own spell
  finish; with the classic AI it lets go when a zone on your spot, read from BossMod's zone list, or a hit RSR sees
  lands before the channel ends. Without the AI it lets go at any danger. Passage of Arms holds on against the AI only
  while its Arms Up covers a party member about to die before an announced party hit, you are not about to die, and
  neither Divine Veil nor Reprisal is ready - with one of them you leave and RSR uses it for the hit. Meditate holds
  only against the AI, only while BossMod's timeline shows the pause outlasting the walk, and never against your own
  movement. RSR does not start one of these channels where its first step would end it: on a spot BossMod forbids,
  before a cast that certainly reaches you, or while BossMod's AI walks once the game's lock has been seen not to stop
  it. Each release, and each hold while BossMod wanted to move you, writes a line to `DefenseTrace.log`.
- **No spell that a hit you must step out of would break.** When an enemy cast certainly reaches you - a circle or a
  line, not aimed at you, and leaving a party member outside - and lands before a spell would end, RSR does not start
  that spell; an instant goes instead, and when no spell fits, the caster's instant paths take over. A cast that
  reaches the whole party is a raidwide and holds nothing back.
- **Blue Mage and Phantom leaps keep to the gap-closer distance.** J Kick and Flying Frenzy (Blue
  Mage) and Phantom Kick (Phantom Monk) leap onto the target. They now follow `Only use damaging gap
  closers within this distance` like every other damaging gap closer: from farther away they go out
  only on a move-forward command, in the countdown, or when you press them yourself. With
  `Check where movement actions land` on, their path is checked too. Occult Featherfoot
  (15 yalms forward) has its landing point checked like En Avant.
- **Moves to a spot on the ground go where you look, and your own press stays yours.** Loom (Blue Mage), Shukuchi
  (Ninja) and Cloud Skim (Beastmaster) are not placed like a ground heal or an area attack, under the boss or onto
  enemies. They go ahead - the full range with `Move as far as possible with ground-targeted movement actions`,
  otherwise to the farthest party member or enemy ahead whose place is safe, and to the end of their range when nobody
  is there - with their path checked, and RSR does not take over a press of yours, so the spot you place is kept. They
  do not carry you into a resting pack you did not select. On a move-forward command, leaps such as Intervene or J
  Kick reach the farthest target in that cone within their range instead of only one within 3 yalms, as `Only use
  damaging gap closers within this distance` states, and pick the next safe target too, unless you selected the unsafe
  one.
- **A gap closer distance of 0 now means "only onto a target you touch", not "never".** `Only use
  damaging gap closers within this distance` now includes the distance itself. Set to 0, a leap such
  as Shield Charge, Intervene or Stardiver goes onto an enemy you already stand against, where it moves
  you nowhere and only deals damage; before, no leap went at all.

- **Surecast and Arm's Length wait for a knockback that reaches you.** Any listed knockback cast in reach of RSR's
  enemy list pressed them; in the Tower of Babil Ground and Pound took Surecast for 120 s while you stood outside its
  line. A listed knockback now counts only when its shape reaches you - a circle or line exactly, a cone or ring as a
  full circle, a cast aimed at one player only when aimed at you. It is answered two global cooldowns ahead, and a cast that would run
  past it waits. One from BossMod's timeline always counts, as the timeline does not say whom it hits. Each time
  the protection is called for, `DefenseTrace.log` names the way: the cast and its caster, BossMod's timeline, or the
  winds in Windurst.
- **The movement lock measures BossMod's AI by where the AI steers.** Whether the game's movement lock stops BossMod's AI
  is measured during a channel: the lock holds, the AI steers you to a spot, you press no movement key, and you come
  closer to that spot all the same - then it does not, and ticked channels wait while the AI walks. Being pushed by an
  enemy during a channel no longer counts as a step of the AI, and a later channel in which you stood for longer than a
  GCD under the AI's steering sets the answer right again.

- **Spells start by your own walking.** RSR measures how many seconds before a hit that reaches you - one RSR sees or
  a BossModReborn zone on your spot - you step off, and how long you stand after your walking broke a spell before you
  walk again. A hit you stand through counts as one you do not leave. It weighs the loss: short spells start as long as your usual step would not break them, a hard-cast
  raise waits when even a rare early step would throw away most of its cast; no spell begins within such a pause. With
  "Lock movement while casting" on, the same holds wherever the lock lets you go. A movement key BossModReborn reports
  holds a spell before your character moves. Instant spells fill the gap. `DefenseTrace.log` writes "cast broken by
  moving" and what was learned; without a measurement, the rule is the one before.
- **Sprint and Peloton go right after a fight,** without a wait of two to three seconds, which tells nothing about
  whether the fight is over and only makes the way to the next pack longer.
- **Move Forward takes your target first.** In PvE and PvP it takes the target you selected, or the party member in
  your focus, and otherwise the farthest one in the cone in front of you, as "Movement target angle" says. Icarus can
  reach the enemy you selected; Thunderclap and Slither reach party members in PvE and enemies in PvP. No leap goes to
  an enemy that is not fighting yet unless you selected it.
- **RSR no longer turns you into a direction BossModReborn forbids** (7.5.8.40 or later): a bait, an arrow you stand on, an orb to look at or away
  from. Just before it counts, RSR attacks from a safe angle or waits. Examples are Neuro Squama in the Lost City of Amdapor (Hard) and
  Suzaku's arrow platforms. BossModReborn still does the turning.
- **"Lock movement while casting" goes by the danger on your own spot** with BossModReborn 7.5.8.40 or later. With an older version it may let go
  earlier, for a zone elsewhere.
- **A move you press is checked, whatever kind of move it is.** With "Check intercepted movement actions with BossModReborn (Experimental)" on, RSR
  asks about every dash, leap and backstep you press, not only about moves to a placed object. An unsafe one does not go. It works
  even with "Check where movement actions land" off. A dash that only goes to allies, like Aetherial Manipulation, is measured against the
  ally it goes to, not against the boss you have targeted.
- **A Passage of Arms on the move** starts only for a hit within its own 5 seconds.
- **Spells wait less for a step you do not take.** RSR measures how early you leave a hit that reaches you and holds back a spell your step would
  break. It now also counts the hits you stand through: a player who often stays gets the spell instead of an instant.

### Gaze attacks

- **RSR turns away from a gaze just before it lands.** A gaze is an action with the sheet's gaze mark, an enemy action
  of the same name (Angra Mainyu's second Mortal Gaze in the World of Darkness comes from a helper without the mark),
  or one of the gazes and inverted gazes BossModReborn's fight modules name (Beatrice's Death Foreseen, Angra Mainyu,
  Forgall, the Ruby Weapon, the Dragon's Gaze and the Dragon's Glory of Thordan, Unreal included, and the Crucible's
  King Ahriman among them). RSR keeps fighting until the measured server delay plus a frame before the gaze lands,
  then turns you to the middle of the widest safe stretch through the game's own facing call, as BossModReborn does.
  For a "look" or "no look" marker the turn follows the cast bar of the enemy behind it, about 0.2 s earlier than the
  marker's own time, so it reaches the server before the gaze falls, and for "no look" it keeps 76 degrees from the enemy
  where it can, because members 60 degrees beside it were still hit. Setting `Turn away from gaze attacks`, **on by
  default**; without a measured delay or with it off, actions that would turn you into the eye wait for the whole cast
  instead.
- **Where the eye is and which way is safe come from the game.** The eye sits at the cast's place for ground-targeted
  gazes, otherwise on the caster. For a "look" or "no look" marker only a cast that ends with the marker counts as the
  eye's, from the first cast in a zone. Inverted gazes (look at the eye) are read from their names (Kefka's Ave
  Maria), from statuses whose text says to look at or away from an enemy (Nymeia), from "look" and "no look" markers
  on you (the Windurst alliance raid's last boss) and from a party member whose status makes them the eye
  (Glassy-eyed).
- **You keep hitting while you look away.** An action whose target lies within 45 degrees keeps your facing when it is
  safe, or turns you within that cone; the game's own option to face the target is switched off for that one press. A
  spell still casting turns only within 75 degrees of its target, the limit BossModReborn measured, so it lands and
  the gaze misses. Every action the game runs passes this guard – RSR's press, the game's queue and your own press. An
  action waits only when no safe facing reaches its target, above all on the eye's own caster. Dashes and leaps are
  checked on the exact direction to where they land.
- **RSR learns in the fight whether turning helped.** Each gaze is judged by its own effect packet. A harmful status
  on you after RSR turned is a failure: from then on that gaze only holds actions back; after a second failure RSR
  leaves it alone, per cast row and until RSR is loaded again. Where other members hit by the packet faced the safe way
  and none faced the eye as RSR placed it, the model counts as refuted and RSR leaves the gaze at once, for this game version and over a restart; the learned
  tables list it under "Gazes left to you".
  `DefenseTrace.log` writes "gaze: avoided" and "gaze: hit despite" for each one.

- **Only gazes are treated as gazes.** An enemy attack that only shares its name with a gaze - such as the Taurus's
  Mortal Ray in the Crucible, which hits everyone with Doom - no longer turns you away or holds your actions back. Nor
  do attacks that share only a gaze's name: Erratic Blaster of the Crucible's Flauros, Paradise Lost of Eden Prime,
  Headlight of Doomtrain; the list comes from BossModReborn's modules, and an attack that draws its area on the ground
  never counts by name. A gaze's own helper casts, which carry no mark of their own, still count.
- **One right picture per enemy area (needs Splatoon).** Circles and lines an enemy casts without the game's orange
  marker are drawn through Splatoon at the place and in the direction the game keeps for the cast, until it lands -
  unless Splatoon's own projection already draws them, or BossMod projects its running module into the world and that
  module lists the cast; every other one is drawn as without a module, and Splatoon's projection draws no second shape
  beside the module. Circles you cannot leave before they land, such as raidwides, are not drawn. Cones and rings
  without a marker are left out, as nothing names their angle or inner circle. Setting: "Draw enemy areas without a
  ground marker through Splatoon", on by default.
- **Splatoon's wrong rings are blocked.** Splatoon's projection reads a ring's radii from the marker's name as yalms;
  the ring reaches as far as the action does. Where the two differ - Bedrock Uplift on the first Crucible board shows
  36-48 yalms at Splatoon for a ring at 18-24 - RSR adds the action to Splatoon's projection blacklist while the
  projection is on; the game's own marker stays. Cones the game marks on the ground are not covered by a half circle
  from the projection where it cannot read their angle. Actions in that blacklist are not drawn by RSR either.

### Death counters and forced marches

- **BossMod walks you to the cure.** While a status runs that kills when its counter ends and that healing or Esuna
  cannot remove, RSR turns on BossModReborn's movement until it ends. `Move to end a death counter through BossMod` is
  **on by default**. When BossMod's AI may only move for positionals, it gets full movement for the counter, and its
  own setting comes back afterwards; RSR reads the mode the AI really uses, so this also works when another plugin
  sets it. RSR leaves BossMod the moment without a cast it needs to find the way, starts no cast while you are walked,
  and lets you stand for a gaze only RSR knows. True Walking Dead (Warrior of Light) is healed until it is gone
  instead of being walked. Positional movement waits while a counter runs.
- **Positional movement no longer flickers with the AI on.** Once BossMod's AI takes its
  first goal in a fight, it counts as walking until the fight ends. BossModReborn 7.5.8.16 and later run presets only
  through the AI: a goal under one of RSR's presets does not count as the AI walking, so the positional and death
  counter moves keep working, and a plan suspension set while RSR's preset ran is set again after clearing it.
- **Works with BossModReborn before and after 7.5.8.40.** That version renamed everything other plugins read from it and dropped its
  presets. RSR follows the name by itself, also when BossModReborn is updated while the game runs, so predicted raidwides,
  tankbusters and safe spots stay. RSR's two moves through BossMod do not need presets.
- **Your facing holds before a march or about-face order.** Actions that turn you or jump get no target while such an
  order is about to run out. This covers the time to reach the target, the cast, the lock and the measured lead. "Keep
  your facing before a forced march" also covers throws and attacks that go off along your facing when a debuff ends,
  for instance Wingmark, Flesh Forward, Forward with Thee or Eye of the Gorgon. Only actions that turn you wait;
  healing and protecting yourself go on. If you move by hand, the wait starts one GCD earlier, so you have time to
  turn. What protects the party by turning you - Reprisal, Feint, Addle, Provoke, interrupts, healing circles - does not
  wait that extra GCD, and party mitigation for a hit that lands after the march goes out before it.
- **RSR's two moves through BossMod work without presets too.** BossModReborn has none since 7.5.8.40. RSR then switches BossMod's
  AI on only while it walks you into a positional's side or to the cure of a death counter, and off again; an AI you switched on
  stays yours.

## The learned lists

- **The damage table measures at all.** The effect handler read the action type four bytes wide,
  so no area action was ever rated. Measuring no longer depends on `Record enemy AoE actions` or on the
  party size; that setting decides only whether new actions are added. Every enemy-side figure is
  read, casts and hits alike — the helpers and parts through which many bosses hit included — so their
  raidwides join the AoE list and their tankbusters are measured.
- **Tankbusters are learned, from every tank they hit.** Every hit of a listed tankbuster, or of one whose marker was
  confirmed, counts on any tank — you, your co-tank, or tanks of other parties in large content — scaled back to
  unmitigated by the mitigation that stood on the target and on the boss (each status by its own text, Intervention,
  Taurochole, Third Eye and the 15 % of Troubadour, Tactician and Shield Samba from level 98 included), and stored per
  action as a share of maximum HP; a hit taken under a vulnerability debuff is kept apart, and hits from an enemy
  carrying a Damage Up status are not stored. A hit on a player who is not a tank lacks the tank trait and is not
  stored. The tank swap and the tankbuster plan read this table, so a tankbuster from an earlier evening or from your
  co-tank is known. The list shows each entry's figure and the store's state. A tankbuster of several hits is learned
  whole on every job, also on one with a short global cooldown such as Monk.
- **A series of hits counts as one attack.** A listed area cast whose landings follow faster than the enemy could cast
  it again is rated by what the series takes from a member, added up, not by its largest hit. It is measured by the
  whole series once it is over, so after a patch that weakens it its figure can come down again and stops costing a
  party mitigation at every cast.
- **An area cast without damage is rated zero.** A landing at zero on at least two members of whom none
  carried a barrier rates the cast at zero, so `Skip mitigation for small area casts` lets it through; a
  later landing with damage rates it again.
- **No reading is lost on the way to disk.** Every save merges memory and file and keeps the higher
  reading; a file that cannot be read is left alone; a list whose load did not finish is not written
  on unload. The AoE, knockback, tankbuster and tankbuster marker lists are saved the same way.
- **A member who missed a kill mechanic no longer sets an area cast's size.** A hit that reaches a
  member's whole health and his barrier is not measured; one he survived only behind his barrier counts
  as his whole health. Readings above a whole maximum HP are dropped when the table loads.
- **The AoE list window** shows the store state under `Store:`, `Casts this session` by what decided
  them, `Last hit:` with the reason a cast was or was not rated, and the effect handler's counts.
- To start over after a patch, delete `HostileCastingAreaPotential.json` or `TankbusterPotential.json`
  while the game is closed.
- **A list whose load did not finish is not saved**, so a cancelled start cannot write "every entry removed"
  over your list changes; an unreadable list file is set aside and the built-in list stands.
- **The area and tankbuster tables count every reading under the game version it was taken in.** Nothing changes in a
  fight: every rule still reads the highest valid reading. Each reading is kept, not only one that raises the value, in
  `HostileCastingAreaPotential.rev.json` and `TankbusterPotential.rev.json` beside the old files, which RSR goes on
  writing; after the next patch RSR can tell which values the new version has confirmed. To start one of these tables
  over by hand, delete both of its files with the game closed.
- **A learned table that cannot be read comes back from its backup.** Every learned table keeps a copy of its last save
  that was read back (`.bak`). A file that cannot be read is set aside, and the backup is loaded instead of starting
  empty. A file you deleted stays deleted.
- **A tankbuster nothing names is learned from its first hit.** A tankbuster that neither the tankbuster list nor a
  marker names - RSR knows it only because the enemy casts it at its target, a tank - is learned from its hit on a tank
  like any tankbuster's, and from the next cast at you the plan spends what it needs, the invulnerability included.
  Nothing else is held for it, it does not count as a known tankbuster for opening the defence or for help from others,
  and a hit that reaches more than one member is not learned as one.
- **A raidwide landing on a tank under Hallowed Ground or Superbolide joins the area list,** although the tank's hit
  carries no damage then; a tankbuster that a patch turned into a raidwide no longer draws the tankbuster plan.
- **Nothing measured outside the content's sync is learned.** Above the content's level, or in an unrestricted party
  from the duty finder at the same level, every hit is smaller than in sync. The area table, the tankbuster table and the
  damage over time on the party skip such readings; the open world counts as in sync.
- **An area hit counts at its unmitigated size.** The damage table divides out the mitigation that stood when a
  raidwide landed - on the member and on the boss, by the figures the effect texts state -, so a raidwide first seen
  under three mitigations is no longer rated small. Every rule that reads the table reads it under the mitigation that
  will still stand when the cast lands: what others have already laid makes the hit smaller, and your own party
  mitigation goes out where the rest of the hit would still push someone to where healing is called for, or is at
  least the size of a large barrier. What a barrier absorbed is added, read after it has dropped, so a tankbuster
  behind The Blackest Night does not count as harmless: the game reports only the part of a hit that got through it,
  so raidwides and tankbusters learned behind shields would look half their size. Values learned without it keep
  protecting, but save no mitigation until one new clean reading confirms them. Sacred Soil, Arms Up, Knight's
  Resolve, Stem the Flow, Clarity of Corundum, Nascent Glint, Tengentsu's Foresight and the tank limit breaks are
  divided out too; without them a hit would be remembered 10 to 15 % too small, or far smaller under a limit break.
- **A learned figure from an earlier game version saves no protection until it is confirmed.** The area and tankbuster
  tables now tell a figure the running game version has measured cleanly from one taken over from an earlier version
  (or from the file before the revisions). A taken-over figure still protects - a big raidwide, a lethal tankbuster, a
  long series are met as before - but it no longer leaves protection out: a small raidwide is mitigated like an unrated
  one, a small tankbuster holds nothing back beside the plan, and help for the tank is not held, until the action lands
  cleanly again. A patch that made a hit harder can no longer take the first cast's cover. Each such case writes a line
  to `DefenseTrace.log`, and the trace's head line counts the confirmed entries.
- **A hit a patch weakened lets go of its old figure.** In the area and tankbuster tables the running game version now
  refutes a figure taken over from an earlier one: a fixed hit after one clean landing more than a damage roll below it,
  a varying one after as many clean landings as the old figure had, and a figure from the file before the revisions only
  after three clean landings that agree with each other. From then on the new figure counts, protecting and saving; a
  harder hit raises it again at once. The old figure is kept, not read, and the old file still holds the highest of all
  readings. Each refutation writes a line to `DefenseTrace.log`.
- **A tankbuster marker locked in an earlier game version counts again.** A marker the fight once showed with no hit on
  the marked member is locked as "no tankbuster" only in the game version that saw it. After a patch, and on the first
  start of this build, it counts as a tankbuster until it goes without a hit again - one defence per marker and version
  for a tank that a patch may have turned it against.
- **Sleep locks from an earlier game version get one try.** An enemy kind that resisted a sleep, a sleep limit, and an
  action a sleep did not stop held for good, since those files only grow. Now each holds in the game version that saw
  it; one from an earlier version, or from before this build, gets one sleep in the running version - only when no heal
  spell is due and nobody is in the critical class, so the try never costs a heal. A resistance holds it again until the
  next patch; a sleep that lands, from anyone, ends the lock for a kind or a limit, and a stopped cast for an action.
  Each try, confirmation and refutation writes a line to `DefenseTrace.log`, and the head line counts the locks.
- **A cast that no longer lays Pyretic stops holding spells.** A learned action that lays a status damaging every
  action keeps holding spells after a patch. It lets go only when the running version sees it land on its target, a
  party member, without the status at least twice, more often than it laid it before, and never with it; it holds again
  the moment it lays the status. BossModReborn's Pyretic announcement holds regardless.
- **The learned tables can be seen.** The list window has a new section, "Learned tables", with one tab per store:
  area hits, tankbusters, area and hit series, sleep outcomes, sleep-resistant kinds and limits, damage over time,
  casts laying Pyretic and tankbuster markers. Each entry shows the value the rules read and its state in the running
  game version - confirmed, taken over, refuted, a lock with its try left or spent. Eight tabs name the enemy and the
  area of each action, as an action's name can belong to several bosses; entries from before show "-" until the action
  comes again. Search, which finds both, and copy; nothing can be changed there.
- **The marker and lock files keep a backup.** The tankbuster marker files and the new lock files fall back to their
  last read-back copy when unreadable, so a measured hit after a marker is not lost with a broken file.

- **Learned figures follow a patch down, not only up.** Hit series, the gaps between their hits, the span of area
  series, the delay of a tankbuster after its marker, the harmful enemy casts RSR stops, and the Crucible values by
  rank (heaviest load, net loss, familiar loss) are revised per game version; the time from a tankbuster marker to its
  hit is learned anew from a shift of more than 0.2 seconds. After a patch that shortens a series, delays a
  tankbuster, removes a status from a cast or eases a board, RSR stops planning for the old figure: no protection laid
  for hits that no longer come, no plan that ends before the later hit, fewer rests and purchases than the old board
  needed.
- **A series of hits ends with its own rhythm.** RSR learns how often an enemy action hits you and the party in a row
  and kept a series open for the whole duration of Liturgy of the Bell. A series that ended early – part of it dodged,
  another phase – still counted hits to come, and Liturgy of the Bell, Panhaima, Macrocosmos or Seraphism could go after
  the last hit. RSR now also learns the longest gap between two hits of each action (tab "Hit series gap") and treats a
  series as over once that gap has passed since its last hit.
- **One vulnerable member does not spoil a measurement.** A member with Vulnerability Up made the whole hit count as unreliable,
  so RSR kept figures that were too high and spent party mitigation on small attacks. The members without the debuff give
  the reliable figure; the highest hit still counts for protection.
- **Hits aimed at one member are rated for that member's job.** RSR learns how hard such a cast hits and converts the
  value by the jobs' HP: one learned on a melee job is too small for a healer or caster with less HP, and a hit just
  over the limit would go unmitigated.
- **Area attacks that land in two parts are rated by both.** Some raidwides hit once and again about a second later
  under another id. The second hit counts when it reaches everyone the first one reached, so an attack taking over
  half your health does not pass as a small one without group mitigation.
- **What is remembered within a fight ends with it.** A hit series cut short by a death does not count as a whole one,
  another healer's heal that never showed is not credited later, and Peripheral Synthesis is tried again after a while
  on an enemy that shook it off.
- **Special cases are read as they are:** a single hit announced on a member who carries a resistance down, a hit
  survived behind a barrier, a tankbuster marker followed by a raidwide, the tankbusters known of an enemy, the order
  of a Monk's Solar sequence, and a member who has just left a healing area.
- **594 more raidwides and 208 more tankbusters are known before they first hit you.** RSR's lists now also carry the
  casts BossModReborn's fight modules treat as one, so mitigation opens for the first of them without a module
  running, and each one's size is learned from then on. That covers the Occult Crescent, where RSR never learned a
  raidwide by itself because it takes a party of four, all five Crucible boards, the Masked Carnivale and many older
  fights.
- **A tankbuster marker is not struck off when its enemy dies.** RSR learns markers no hit follows and then no longer defends
  against them. An enemy killed before its tankbuster landed counted as such, as the hands in the Necron extreme do. In 29
  fight logs 32 of 39 markers without a hit were of that kind.
- **What RSR learns from hits** is steadier. Blocked and parried hits, misses and series cut short no longer lower a learned value, and a game
  update no longer resets what was seen before. Cross and charge shapes are measured as they land.

## Damage and rotation

- **A running fight is not taken for the pull.** When the plugin loads while you are already in combat, no opener rule
  (Pictomancer, Black Mage, Machinist), tankbuster forecast or second-burst timing counts that moment as the start of
  the fight. The tincture goes in the first burst seen instead of waiting for the next one, and a leftover combat
  status without an enemy fighting your party does not cost the next pull its opener. Raised in the middle of a
  fight or joining one under way, you get no opener either: the fight counts from the moment its enemy was seen to begin.
  If that enemy was already hurt at first sight, the start counts as unknown.
- **Mitigation no longer misses the hit in a chain of casts.** Between two casts of 2.0 s or more no ability fits. When
  such a gap is the last one before an announced hit and no mitigation of yours covers it yet, the mitigation goes there
  and the next GCD comes 0.15 to 0.6 s later, once per hit. Emergency heals start as soon as the weave window closes.
- **RSR replaces XivAlexander, NoClippy and BossMod's action tweaks, without a value to set.** The delay to each of
  your own actions' answers is measured always, per zone. The animation lock is cut by the zone's lowest measured
  round trip plus a controller's extra that rises with each answer and falls with each instant request the server
  leaves unanswered - in large steps until the zone's first such request, so a high frame rate no longer takes hundreds
  of actions to get there; it never takes off more than the zone's longest delay. The weave window is the action's server
  lock plus what the cut leaves, and abilities that still fit go after "Action ahead" too. Weaving is planned with the
  lock most actions have, not with the last one, so a potion's 1.1 s do not stop a healer's abilities; a new area
  starts with the timing measured in the one before. The frame rate adjustment is capped at the zone's mean frame
  time. BossMod's two lock tweaks are switched off while RSR runs and given back as they were, NoClippy only if it was
  on and compensating - loaded with its compensation off, it does not hold `Remove lag-induced animation lock delay
  from instant casts` back; while XivAlexander runs, or another tool changes the lock between packet and game, RSR
  holds its own cut until the next zone. A trace line per fight names delay, rest, cut, weave window, frame time,
  weaves per GCD, GCDs a lock held back, idle GCD time and requests without an answer.
- **Positionals.** While True North covers the next GCD, or the target can be hit fully from anywhere, RSR names no
  side to BossModReborn's AI and Avarice, so they no longer walk you for nothing. RSR learns from the game's damage
  entry which side each positional press really hit, and where the game judged against RSR's angle it keeps a band in
  that area where True North goes only at full charges.
- **Black Mage: Manafont does not wait for Thunderhead.** Upstream refuses it for the 30 s Thunderhead runs after
  every Fire III: two uses in seven minutes instead of four.
- **Summoner: Searing Light stays with the burst.** It goes in the weave behind the burst summon (Solar Bahamut;
  Demi-Bahamut below level 100), and no summon waits for it. As the only Summoner it also goes in Bahamut or Phoenix
  when it comes back there, and between two summons in a fight in which raid buffs of others were seen. With other Summoners the charge stays
  with Solar Bahamut until another Summoner takes it: Bahamut and Phoenix open only after another Summoner's Searing
  Light stood in your last Solar Bahamut window, or stands in the current one; otherwise the charge waits for the next
  Solar Bahamut, at most one demi longer - unless your GCD is faster than 2.50 s, where that would take up to a minute
  and a half: then it goes out with the next big summon, Bahamut or Phoenix. With other Summoners holding every burst
  phase it falls back to Titan — or Ifrit when you stand at your current target, or from range while Garuda or Titan
  is still to come — and never waits for a buff blocked by theirs. `Prefer Titan while moving` (**on by default**)
  brings Titan forward while you are moving. Which demi comes next is read from the job gauge first, then the summon
  button, then the order seen, each checked against the demi that actually comes; a source that named the wrong one is
  not asked again for the session.
- **Summoner: Searing Light is saved for the next pack** when less than 10 s are left on this one.
- **Summoner: the fight opens with the big summon when it is ready.** A filler spell lands the first hit and the summon
  follows, instead of a primal that sends Carbuncle away and holds the big summon back for 6 to 8 s. While you are
  moving, a primal still opens.
- **Summoner: Searing Flash does not expire unused.** Outside a big summon it goes while Searing Light still stands
  when no big summon comes before the buff ends, instead of waiting for a dying boss — the case beside other
  Summoners, where Searing Light can fall into a Titan or Ifrit block. As the only Summoner it falls inside Solar
  Bahamut.
- **Summoner: the odd-minute Necrotizes wait for the two-minute window.** The two Necrotizes from the
  odd-minute Energy Drain wait until the burst summon and Searing Light are back no later than Energy
  Drain, which follows them by a weave — as The Balance's Summoner guide describes.
- **Summoner: Energy Drain and Energy Siphon go as soon as they are ready,** unless the next big summon is due within one GCD.
  Used only inside a big summon, they came back just after the next had ended and stood ready for most of a minute.
- **Summoner: Radiant Aegis goes out before a demi**, which replaces Carbuncle for 15 seconds; the
  big summon waits for a due shield. During a demi it is not chosen, since the game allows it only
  while Carbuncle is summoned, and Addle comes in its place.
- **Summoner: Lux Solaris** goes out only when it does some good inside its radius, the same way on every path: never
  under Scalebound or Shackled Healing with others near, or while a Dark Knight in its radius waits for Living Dead to
  trigger; when as many are hurt as its AoE count asks; when your own missing health or everyone else's takes a full
  heal; at once for someone in danger; and before Refulgent Lux runs out whenever anyone in the radius is hurt, while
  one more GCD with room to weave is left in reserve (with Ifrit first, behind Crimson Cyclone) - one
  slot later when Ruby's Glimmer ends first, so Searing Flash is not lost. The heal amount is the smallest full heal
  measured since the last zone change.
- **Summoner: Rekindle** picks by share, not by points, goes on the caster when nobody needs it, and
  its last-resort fallback waits for the end of the Phoenix phase, read from the job gauge.
- **Damage over time on several enemies: most HP first, then by expiry** — `Spread damage over time by
  HP, then by expiry`, **on by default**. Every job's damage over time, recognised by the status's own
  text, goes first on the enemy with the most HP, and once each carries it, it is renewed in the order it
  runs out; not where a rotation uses the action for something else or names the target. Direct
  single-target attacks keep the targeting type you chose, unless the action brings its own order: Red
  Mage's Corps-a-corps jumps to the nearest enemy.
- **Damage over time refreshed by its ticks** — `Time DoT refreshes from DoT ticks and time to kill (Experimental)`,
  **on by default** (off upstream). White Mage, Astrologian, Scholar, Sage, Black Mage and Reaper refresh on the last
  GCD that loses no tick, and leave a DoT off a target that will die before it out-damages the filler. Bard bites and
  Iron Jaws and the Black Mage's Thunder, single and area, follow the same rule, on an enemy that falls before they beat
  the attack they replace included. On a pack that is the area attack on everything it hits: Iron Jaws goes there only on
  an enemy that lives long enough, as a boss with adds does. Black Mage spreads Thunder over enemies that stand apart, like every other job.
- **Damage over time is timed more exactly.** Ticks of ground effects do not disturb the target's tick clock, and the time
  between an action and its status is measured per action instead of assumed.
- **Damage areas wait until the pack stays** — `Lay damage areas only where the enemies stay`, **on by
  default**. Salted Earth, Doton and Slipstream wait until an enemy has been in their radius for a GCD and
  no fewer are in it than were at the start of that GCD; also while an enemy not yet in combat stands in
  the area or, in an instanced duty, within a tank's reach, and for a GCD after one came into combat.
  Doton gives way to Katon meanwhile.
- **Granted windows no longer run out unused.** An action that needs a status of yours is usable as
  long as the status lasts until it goes off, not locked out for the last two GCDs. Ogi Namikiri,
  Sonic Break, Reign of Beasts, Phantom Kamaitachi and Hypercharged are spent before their Ready runs
  out; Retrace only while Ley Lines outlasts the next GCD.
- **Abilities when no GCD is coming** no longer wait out the last half second of the GCD timer — while
  you move as a caster, say; that half second only keeps an ability from delaying a GCD.
- **Line attacks count the enemies on the way to their target.** Doom Spike, Draconian Fury and Coerthan
  Torment, Chain Saw, Apex Arrow and Blast Arrow, Shadowbringer and Enlightenment were counted along the way
  you faced; they are counted towards the target, and of several targets the one whose line hits the most
  is taken.
- **Samurai and Dark Knight: AoE decisions count what the AoE hits.** The Samurai's AoE Iaijutsu and
  Hagakure count the enemies within the AoE combo's radius against its AoE count; Ogi Namikiri on the AoE
  path goes when it hits more than one. Abyssal Drain takes Carve and Spit's place where it out-damages it
  on the enemies it reaches, by their tooltips.
- **Machinist: Flamethrower on a pack that stands still** — `Use Flamethrower on a pack that stands still`, **on by
  default**. It goes in place of the filler when at least three enemies stand in the cone (its AoE count), the pack has
  stopped, no area attack is announced, also one too small to mitigate, Hypercharge is not available and no tool,
  Wildfire or Barrel Stabilizer comes ready in its ten seconds — The Balance's rule. While it channels, RSR keeps its
  own actions and medicine back; heals, defence, interrupts, cleanses, raises, provokes and your presses still go.
- **Machinist: Auto Crossbow only where it out-damages Blazing Shot**, weighed with the potencies the
  tooltips state and the enemies Double Check and Checkmate reach: from six enemies with all of them in
  reach, from four with one outside; the AoE count stays the lower limit.
- **Ninja: area actions from two enemies where they deal more** — Hellfrog Medium (Deathfrog Medium)
  instead of Bhavacakra (Zesho Meppo) on two enemies unless Meisui raises the single hit, Goka Mekkyaku
  instead of Hyosho Ranryu under Kassatsu, counted on the enemies Goka reaches; Doton only while the
  enemies live through its duration, otherwise Katon.
- **Black Mage: Foul from two enemies**, weighed against Xenoglossy with the tooltip potencies.
- **Black Mage: Ley Lines by default** — `Use Ley Lines automatically`, **on by default**. It goes down once you stand
  still in combat, keeps the second charge for raid buffs and burst unless `Use all Ley Lines charges on cooldown` is
  on, and waits while any area attack is announced, also one too small to mitigate, as you may have to leave the
  circle. If you place it yourself, turn the setting off.
- **Scholar: Bio by the measured time to kill.** The ballpark estimate of `Enable ballpark DoT time-to-kill
  estimator` holds Bio back only until a time to kill is measured for the enemy.
- **Tinctures wait for the fight or its countdown.** No rotation drinks one out of combat unless a countdown runs:
  waiting at a boss without a countdown or between two packs, a ready burst ability does not set it off before the
  pull.
- **Viper: the tincture with Serpent's Ire.** In combat the tincture goes from 5 seconds before Serpent's Ire comes off
  cooldown and while it stands ready, so in the opener too, wherever `Tincture usage` allows one; the Viper's own
  switch for it is removed (see "A tincture in every burst window of a hard fight where it is ready and in your
  inventory").
- **Viper and Monk: "just used" no longer means "ready".** Uncoiled Fury after Serpent's Ire waits for
  Serpent's Ire instead of spending coils beside a ready one; the overcap rule still spends at the cap. The
  Monk's odd-minute Perfect Balance is no longer kept back with both charges full, and Phantom Rush no
  longer counts a ready Riddle of Fire as used.
- **Monk: both Perfect Balances of the two-minute window.** Perfect Balance goes after the opo-opo
  weaponskill one to three weaponskills before Riddle of Fire, as The Balance has it, whenever Brotherhood
  comes with that Riddle of Fire; the first no longer slips under Riddle of Fire and the second no longer
  misses Brotherhood.
- **Monk: Six-sided Star as the last hit** — `Use Six-sided Star as the last weaponskill before the target
  dies or goes untargetable`, **on by default**: when only one more weaponskill lands before the last enemy
  in range dies by its time to kill or BossModReborn's timeline predicts a downtime; a ready Fire's Reply
  or Wind's Reply goes first. It needs no open chakra, as in the game.
- **Machinist:** with `Only use Wildfire on Boss targets`, Heat is not held for Wildfire on trash;
  Wildfire cannot go out as Detonator; Queen Overdrive lands before a predicted untargetable phase.
- **Samurai:** Meditate when no enemy is within 25 yalms in combat.
- **Reaper: the last Lemure Shroud stays for Communio.** While you move, or a cast does not fit, Shadow of Death fills the
  GCD until Communio can be cast. Only when Enshroud would end before that does a Reaping take the shroud.
- **Reaper:** Hell's Ingress and Egress cannot go out as Regress. Soulsow also goes out in combat
  while no enemy is within 25 yalms, so every Harvest Moon after the first is there; with a
  BossModReborn module running and `Use BossModReborn's timeline for proactive mitigation` on, it waits
  when its 5-second cast would not finish before the predicted end of the pause.
- **Dark Knight:** Blood is pooled for the burst — Bloodspiller and Quietus under Delirium, in the
  two-minute window or above 70 Blood.
- **Dancer:** when the dance partner dies or carries a raise's weakness, Closed Position picks a partner within range;
  a partner chosen by name is replaced only for death or weakness. Changing a living partner waits until the next
  Standard Step, Finishing Move or Technical Step is due: ending takes Standard Finish and Devilment from the old
  partner at once, and a new one gets nothing before the next finish. Another Dancer and the partner of another Dancer
  are chosen by their place in your list like everyone else, since two partnerships work beside each other.
- **White mage, Holy.** `Stretch the Holy stun` (**on by default**): right after Holy, the next GCD goes to a DoT
  where one is due, otherwise to Glare, while Holy's stun would still be running when a second Holy lands, so the
  second stun starts where the first ends — about 7 instead of 5.5 seconds of stun per pull for one GCD of Holy
  damage. RSR reads from the fight which enemies a stun landed on, how often, and which turned it away - only the
  stuns Holy put on count, not a tank's longer one on a single enemy -, and holds only while the last stun would
  outlast the next Holy; a pack the game no longer stuns is not held for. The same reading decides when the White
  Mage's other two Holy holds and the Dark Knight's barrier hold see nothing left to stun. Holy is held while the dark
  knight's barrier is meant to be filled (`Enemies in Holy's radius before holding` applies to that hold only and
  counts in Holy's radius, as its text says, not in the whole 25-yalm range), and while more than half the enemies in
  radius are slowed (`Hold Holy while the pack is slowed`). Both also hold while the pack already stands in a stun,
  and Holy goes out again about two seconds before the barrier or the Slow ends, so its stun lands right behind it;
  after three stuns on every enemy it is not held back. The hold is not misled by another player's stun landing in
  between, nor by a fourth stun hitting before the first has landed.
- **Thin Air** is only spent under real MP pressure that Lucid Dreaming cannot answer
  (`Thin Air only under MP pressure`, **on by default**). A raise still takes a charge regardless.
- **Gunbreaker: cartridges go into the pack.** In a pull a cartridge goes on Fated Circle once its number of enemies is
  met, Gnashing Fang does not start against three or more, and Sonic Break goes on up to five, at four and five only
  when the target lives its whole duration by its measured time to kill, at three half of it - as The Balance's guide
  has it. Before, most GCDs under No Mercy went into one enemy, and the damage dealers drew the rest.
  On three or more, cartridges go before Sonic Break while No Mercy runs, and Bow Shock no longer waits for Sonic Break.
- **The time an enemy has left is measured.** The self-correcting time to kill was kept for party members only. It is
  kept for enemies too: the Monk's Six-sided Star as the last weaponskill comes before the target dies, and the Scholar
  holds Bio only where the target's measured time is too short.
- **Red Mage: Manafication waits for Embolden only where that costs no use.** When the boss's measured time to kill
  says the wait would cost the last Manafication whose melee combo still lands, it goes at once; until then, and while no time to kill is measured, it
  waits as before.
- **Pictomancer: no motif under Starry Muse in the opener.** Below level 92 Starry Muse comes two seconds into the
  fight, inside the opener's first five seconds; the opener's priorities end once Starry Muse is up, as the rest of the
  rotation already does.
- **Warrior and Dark Knight spend into the pack only where it pays.** On two or three enemies their area spenders deal
  less than the single-target ones: on two enemies Decimate deals 360 where Fell Cleave deals 580, Chaotic Cyclone 400
  where Inner Chaos deals 700. Each goes out from the count where it deals at least as much, by the tooltips of the
  running patch: Decimate and Chaotic Cyclone from four, Orogeny, Steel Cyclone, Quietus, Flood of Shadow and
  Impalement from three. Between levels 72 and 79, where Fell Cleave does not turn into Inner Chaos yet, Chaotic
  Cyclone goes from two enemies on, a sure critical direct hit on both. Below that the single-target spender goes in
  the same place, so the gauge is spent as before; the area combo still holds the enemies from two on. Upheaval and
  Onslaught are held for the first four GCDs of a fight; Orogeny, where it out-damages Upheaval, goes as soon as
  Surging Tempest is up.
- **Summoner keeps summoning while a follow-up is held back.** Upstream's new "Do not summon a new primal while attuned
  or holding Ifrit's/Garuda's Favor" is removed here, as is its "Dynamic primal order": the follow-ups already go first
  whenever they can, so the block only waited where movement or the Crimson Cyclone distance held one back - with that
  distance kept, an unused Ifrit's Favor held every later primal until the next demi-summon. "Prefer Titan while
  moving" and "Summon Ifrit first while Crimson Cyclone can follow" cover the order.
- **Summoner summons Ifrit first while Crimson Cyclone can follow.** Ifrit's Favor ends with the next summon, and as
  the last primal Ifrit lost Crimson Cyclone and Crimson Strike to the demi-summon in most rounds. New option "Summon
  Ifrit first while Crimson Cyclone can follow" (on by default): while you stand within your Crimson Cyclone distance,
  Ifrit comes ahead of the configured order and both go out at once; Garuda then comes last. Not under Searing Light,
  not while moving unless "Use Crimson Cyclone when moving" is on, and not with "Use Crimson Cyclone at any range" on.
  The Cyclone never goes beyond your distance setting.
- **A tincture in every burst window of a hard fight where it is ready and in your inventory.** A tincture is for
  coming through a hard fight and ending it sooner, and it costs money. Only "Tincture usage" decides where (never,
  high-end duties - the default -, anywhere); high-end is what the game marks so - the current Savage tier, the Unreal
  trial, the Chaotic raid, the Ultimates - and content that asks for at least the item level of the running Savage
  tier: Hell on Rails (Extreme), the Unmaking (Extreme) and the Merchant's Tale criterion dungeons, as no Extreme
  trial carries the game's mark. The other criterion dungeons, the Forked Tower: Blood and the Forked Tower: Magic
  (Extreme) count as well: they sync your item level and stay as hard as they were. Older Savage and Extreme fights are not synced to their item level and get none, nor
  does a training dummy any more under "high-end duties". Gunbreaker, Dark Knight, Bard and Machinist drank one only
  in a countdown - with no countdown, and in every later burst such as the sixth minute, never; they now drink it
  under No Mercy, in the two-minute window, under the Bard's buffs and under Wildfire. Sage, Scholar and Black Mage
  drink with the first raid buff of the party instead of waiting until every one is up at the same moment; the Dancer
  also asks in the opener, and Samurai, Viper, Reaper, Warrior and Dark Knight ask at synced levels below their own
  burst action. With "Burst automatically" off, no tincture goes in the countdown, and White Mage and Astrologian
  drink none without their burst. The rotations' own tincture switches are removed: Summoner's "Use potion", "Potion
  timing" and "Only use potion during a big summon", White Mage's "Use Tincture/Gemdraught when about to use Presence
  of Mind", Viper's "Experimental Pot Usage", Machinist's "Use burst medicine in countdown", the Black Mage's for
  Intelligence potions, and Reaper's "Use potion" and "First Potion timing".
- **The first tincture by measured damage, not by habit.** FFLogs' best pulls of all 21 jobs on three current savage
  bosses were measured with the tincture taken out. In a duty not yet cleared, the first burst's tincture waits unless
  the last pull there reached the second burst, so a wipe while learning costs no tincture. Reaper, Viper, Bard,
  Dragoon and Dancer carry more damage in their two-minute burst than in the opener: their first tincture waits for it
  only when at least two victories in this duty this session show that no tincture is lost by it; the length of a wipe
  says nothing about that.
- **Tinctures and potions share one recast.** "Tincture usage", "Use HP potions" and "Use MP potions" now say so: a
  tincture blocks HP and MP potions for 5 minutes, an HP potion the tincture for its own recast.
- **Potions can wait for the tincture.** Option "Hold HP and MP potions for the tincture" (per job, off by default):
  on, an HP or MP potion waits only if its recast would reach into the burst the tincture is due in, where your
  rotation drinks tinctures, "Tincture usage" allows one and one is in your inventory; an HP potion against a
  tankbuster on you still goes, and with no healer alive one goes before you fall. It holds nothing while the burst is
  switched off, or when the first burst does not come with the pull. Off, a potion goes at its threshold, even if the
  tincture then misses its burst. Potions of Eureka and the deep dungeons have a recast of their own and never wait.
- **Each job keeps its own settings from the first time you play it.** The action list, the items and
  the rotation settings are kept per job. A job or rotation you used for the first time shared one list
  with every other one first used in the same session: switching `Use GCDs to heal …` off on a new
  astrologian switched it off on a new scholar too, and `Limit Panhaima to multihit party stacks` on a
  new sage also switched on `Limit Macrocosmos to multihit party stacks` on a new astrologian, the two
  settings being stored under one name; switching off a role action such as Swiftcast or Arm's Length
  switched it off on every such job. Each job and rotation now starts from its own defaults, and a change
  stays where you make it. Settings saved before keep their values.
- **A rotation reads only its own settings.** When the chosen rotation of a job could not be loaded and another ran
  in its place, that one took over the chosen one's stored values for settings of the same name, such as a Benediction
  threshold of 15 % instead of 30 %. Each rotation now reads and writes under its own key.
- **The full Limit Break bar is used when no other player is in the party.** New option `Use the Limit Break when no
  other player is in the party`, on by default: in Duty Support or with a Trust, the job's Limit Break of the full bar
  (the level the game names for your class). Before, the bar stood full for the rest of the duty. When the enemies
  will fall before the next bar is full, it uses the bars that are, so the second bar that opens at the last boss does
  not keep it waiting.
  - A damage dealer uses it once no announced hit on you lands within its cast and animation lock and you are not
    about to die.
  - A tank uses it against an announced hit on the party or on you (a raidwide, a tankbuster, a pull that calls for
    defence, or attacks with no healer alive), while its status still stands when the hit lands and you are not about
    to die; before the job's own mitigations, which stay for the next.
  - A healer uses it when more than one member is about to die, or at level 3 when a member is dead and not being
    raised - after any instant emergency heal, since the Limit Break casts for 2 seconds.
  - Never while BossMod's AI is moving you or would have to move you within the cast and animation lock, and for tanks
    and healers never while a hit you would have to step out of lands in that time. Where RSR keeps no list of area
    attacks, such as alone in Occult Crescent, limit breaks and long channels stop waiting for a raidwide once it has
    hit you without killing you and its edge is farther than you can run.
  - The lock and a tank's status duration are measured on your first use; until then an upper bound per level from
    logged Limit Breaks and the duration the effect text states count. With another player in the party nothing
    changes; a Limit Break you press yourself is untouched by this rule.
- **A Limit Break you press is no longer intercepted.** RSR used to queue it like any other press and
  then never ran it; with `Also pass your press to the game` off it was lost. It now goes to the game
  as you pressed it, on the target you chose. Each cast RSR itself cancels writes a line to
  `DefenseTrace.log` with the reason, so a cast that keeps breaking off shows whether RSR or BossMod
  stopped it.
- **Time to kill now runs until the last enemy falls.** An action's time-to-kill threshold, and every rule
  that asks how long the fight lasts (the Ninja's Mug, Dokumori and Doton, Flamethrower, a tank's invulnerability, the
  heal lock at the end of a fight), read the average of the enemies' times to kill. An enemy nobody had hit yet dropped out of
  that average - hit one of four and its 3 seconds counted as the fight's - and a boss beside a few adds averaged
  with them. It now reads the HP of every enemy in combat over their common fall per second: the time until there
  is nothing left to hit.
- **The Machinist's queen and the falling pack.** Queen Overdrive (Rook Overdrive) now goes in the last GCD before the
  pack falls when the queen would outlive it - her automatic finisher otherwise hits nothing - and the action's
  16-second lock does not refuse it then. The group's end is the corrected forecast, so the finisher lands in time.
  RSR measures whether your Battery stays from one fight to the next in the same area; once it does, the queen keeps
  her time-to-kill lock against a pack about to fall and waits out a predicted pause, so her Battery pays in full in
  the next fight. Until then she comes as before.
- **One switch per potion and tincture, for every job.** HP and MP potions, Phoenix Down and tinctures are
  switched in the action list for all jobs at once, and none is off by default; `Use HP potions`, `Use MP
  potions`, `Use Phoenix Down (Experimental)` and each job's `Tincture usage` decide when they go. Before, every job kept
  its own switch per item, off until switched on by hand, so with `Use HP potions` on a job drank nothing
  where its potions had not been switched on - a beastmaster alone among them - and no job drank a
  tincture in a high-end fight unless it had been switched on there. Switching an item off now takes it
  out for every job; the earlier per-job switches of these items are no longer read. To keep a job
  without tinctures, set its `Tincture usage` to not use them.
- **Enemies with spikes are left alone.** An enemy whose status returns damage to its attackers (Blaze, Ice, Shock or
  Paralyzing Spikes, by the status text) is no target of an attack while the spikes stand, for every job. An action
  that removes the spikes may still target the enemy: Quelling Wave reaches the drake piece with Blaze Spikes, also
  when used for its damage. Counters and reflections count too, by the kind of attack they turn back, decided per
  action: one that counters physical attacks (the barbmole piece's Needles Out, Counter, Ice Spikes that answer
  physical hits) spares weaponskills and leaves spells free. Paladin, Dark Knight, Ninja and Reaper hold their spells
  back from an enemy that reflects magic and keep using their weaponskills; casters and healers attack Leviathan's
  head, whose reflection of ranged attacks does not concern spells. The ranged attack of tanks and melee jobs
  (Lightning Shot, Tomahawk, Enpi and the like) is held against such a reflection. Provoke, interrupts, stuns,
  Reprisal, Feint and Addle reach such an enemy, so a tank can pull it off the healer. `Do not attack enemies whose
  spikes damage their attackers`, **on by default**; off, RSR attacks them, as a spike status of the built-in list
  does not count as invulnerability; one you add yourself does. `DefenseTrace.log` names each enemy left alone and
  which attacks it turns back. A shield that turns attacks back only from the sides and rear (Hansel and Gretel, in both of
  its statuses) leaves the front open: you attack while you stand before it and stop beside and behind it.
- **An enemy the next hit kills comes first.** A petrified enemy whose status says that taking damage
  means instant death (Stone Curse - the cyclops piece under Medusa's gaze) is taken off the field with
  one hit before it recovers, for every job.
- **Enemies that must fall together, or after another, are held back.** A pair whose survivor enrages or raises the
  other when one falls (the tablitaur pair, the lamias) is brought down evenly: each is held at a reserve - your
  measured damage over half the survivor's cast, and at least your largest hit on this board while the other is far
  fuller - until all are there, so the last falls before the enrage or raise lands. A morpho piece is not killed while
  an abaddon piece lives (its death confuses you), the abaddon not while a morpho lives, and a myconid piece only in
  the mindflayer's water puddles, where its death spills no spores. Held enemies are no target, and no area attack
  catches one whose fall would harm: areas leave the abaddon once its HP are within your largest hit on that board.
  `Kill rules of known fights`, **on by default**; `DefenseTrace.log` notes each hold and release.
- **Area attacks spare what may not be hit.** An area attack no longer catches an enemy RSR must not
  attack: one with spikes, one with a stop marker while `Never attack targets with stop markers` is on
  (until now only the target was spared - the area still woke a sleeping enemy), and in the Crucible a
  zu egg while the zu piece lives. The area finds another centre or waits, by its shape - circle, cone,
  line or ring - around you, a target or a spot on the ground. The zu eggs are no target either:
  every egg broken before it hatches makes the Zu stronger. `Crucible of the Unbroken - Zu logic`,
  **on by default**.
- **Xenoglossy on the move.** When no spell with a cast time can start - you move without the
  movement lock, BossMod's AI moves you, a knockback runs - and Triplecast and Paradox are spent, the
  Black Mage now uses Xenoglossy (or Foul where it hits harder) and, in Astral Fire, a Firestarter
  Fire III before Scathe. Polyglot was otherwise held until it overflowed while Scathe took the GCD for
  800 MP; the Powerdox rotation used nothing.
- **Retrace on by default.** `Use Retrace when outside Ley Lines` is now on
  in the Black Mage rotation: once you have stood outside your Ley Lines for a whole GCD in combat, Retrace brings the
  circle back under you while it still lasts beyond the next GCD. A short dodge does not move it.
- **No ranged attack while closing in.** A Samurai, Dragoon, Ninja, Reaper or Viper running at its target no longer
  throws its ranged attack when the first melee hit is only a moment away: it waits while reaching melee range takes
  less than a GCD times one minus the ranged attack's potency over the combo starter's, by the tooltips; for Samurai,
  Ninja and Reaper the gauge the ranged attack fills counts too. Samurai uses Enpi out of reach from the start of a
  high-end fight, not only after the first 15 GCDs. Standing, stepping aside or with Enhanced Enpi or Enhanced
  Piercing Talon up, the ranged attack goes as before; tanks keep theirs for the pull.
- **Kunai's Bane spares a pack about to fall.** It now carries Trick Attack's time-to-kill threshold, which it
  replaces from level 92 with the same 60 s recast and the same debuff; upstream sends it onto every pack.
- **Striking Muse no longer waits with full charges.** It still waits for Starry Muse, but only while its
  two charges would not both stand full before it; then one goes now and the other is back for Starry
  Muse. With the burst off RSR never presses Starry Muse, and Striking Muse had waited for it for the
  rest of the fight.
- **Sage: Phlegma ahead of Dyskrasia.** In a pack Dyskrasia took every GCD, so Phlegma never came and its charges
  overflowed, although at three enemies a Phlegma deals 1380 potency against Dyskrasia's 510. Phlegma now comes after
  the Pneuma checks and waits behind an active Eukrasia; its overcap check reads the charges from the game.
- **Astrologian: the last charge of Lightspeed is there for your burst.** While moving it goes only if the next one is back when
  Divination is, or while someone needs a heal you cannot cast on the move: `Use the last charge of Lightspeed while moving, when it
  is back for your burst`, **on by default** (renamed).
- **White Mage: an early Dia costs MP only while you have them to spare.** `Use DOT while moving even if it does not need refresh`
  weighs what the early Dia brings against the MP you have spent, like the other healers; near the Lucid Dreaming line none goes.
- **Combust and Eukrasian Dosis on the move.** When no spell with a cast time can start and Lightspeed, Toxikon or
  Phlegma are not there, the Astrologian puts Combust and the Sage Eukrasian Dosis on again before they are due,
  instead of leaving the GCD empty - as early as the MP allow: a full MP bar allows it at any time, and it stops at
  the line of "Use Lucid Dreaming below this MP", so the MP stay for heals and raises -, on a target that outlives it,
  and not while `Use GCD heals when there's nothing else to do` would heal. White Mage's early Dia (`Use DOT while
  moving even if it does not need refresh`) steps back for that heal too, and Scholar refreshes Biolysis early in its
  last seconds, where that beats Ruin II.
- **Items and actions the game refuses in this place are no longer chosen.** RSR read only refusals of the moment –
  recast, no item, a status. A potion usable only in its own content stood ready everywhere else: as a Beastmaster
  without a healer, RSR chose the Pilgrim's Potion of Pilgrim's Traverse 17 times in five areas, every 2.5 s while your
  HP fell, and it never healed. RSR now reads the game's refusals for a place – not usable here, only in PvP, not in PvP,
  only in duels or Frontline – for every item and action. When the game still refuses an item, `DefenseTrace.log`
  names the item, the area and the game's answer, once per item and area.
- **An enemy that parries your side waits while another can be attacked.** A hit from a side an enemy's Directional
  Parry guards deals nothing: on the first Crucible board twelve of your attacks on the bone knight from its front
  came to 0 in 11 s. RSR passes such an enemy over while you stand on a guarded side and another enemy is in reach,
  for every job, also when it is attacking you. With no other enemy, only GCDs without a cooldown or gauge cost go on;
  everything else waits until you stand on a free side or the parry ends. Interrupts, Provoke and your defences keep
  counting that enemy. You are not moved.
- **Reaper: Harvest Moon out of melee reach without Death's Design.** Upstream's new "Only use Harvest Moon on a target
  with Death's Design" now holds only in melee reach. Out of it Harvest Moon is the ranged GCD of a Reaper who has to
  keep away, and it no longer waits for a debuff that can only be applied in melee.
- **An item counts as refused when the game refuses the quality RSR sends.** RSR blocked an item only when the game
  refused both its normal and its high quality. An Ultra-Potion refused as normal ("You do not have that item.") passed
  on the answer for a high quality you did not hold, and RSR chose it again in the same area – each try took a weave a
  defence or another potion could have had. RSR now asks about the quality it sends, as for the Phoenix Down.
- **A kill rule holds while the other enemy cannot be targeted.** Enemies that must fall together (the tablitaurs of
  board 2, the lamias) or only after another (morpho and abaddon, the myconids while the mindflayer lives) counted only
  while they could be targeted. The elder tablitaur cannot be targeted for 26 s of its Endless Swing; RSR let the
  younger one go then and brought it to 176 HP before the elder came back, about 3 s from its fall and the elder's
  enrage. Every enemy alive that has been targetable in the area now counts, targetable at the moment or not; the
  invisible helpers that carry the tablitaurs' names (six with 44 HP in each fight) never were and do not count. The
  trace says "it is gone" only when it is.
- **The pair's reserve keeps the highest stream measured.** The reserve a member waits at is half the survivor's
  window times your stream, read from the enemies' health histories. A history begins anew when its enemy regains
  health, and the stream could fall from 155 to 12 HP per second in under a second: on board 2 the elder was released
  at 526 HP, and the younger fell 0.85 s before the end of its Endless Slashes. The stream now keeps its highest value
  while a member of the pair lives.
- **The pair's reserve allows for the way to the survivor.** With the pair standing apart, the time to reach the
  survivor came out of its window and the reserve did not cover it. The reserve is now your stream over half of what
  is left of the window after the way: the distance less your job's range and the survivor's hitbox, at your speed –
  BossModReborn's, else measured on your last movement of at least a GCD. A ranged job in reach has no way.
- **The King Ahriman piece's hourglass is broken only when it is safe.** Breaking the final hourglass makes the roulette
  needle's next beat fire Death along it, and its Doom kills; left alone, Death fires when its cast ends. RSR now puts
  the hourglass before every other enemy, and once it is hit holds every attack on it - area attacks too - while a press
  could break it on a beat that points into your half. It reads the needle's heading and beat from the game, measures the
  round trip of your presses, and lets go when gear makes you immune to Doom, when the needle is not readable, or when
  waiting would outlast the cast. Setting "Kill rules of known fights".
- **Adds that run to their boss are met, not chased.** RSR recognises enemies that run to another enemy: in combat with
  you, looking at none of you and closing in on the main enemy - which stays the main enemy while it cannot be targeted,
  as the Ogre while its wisps march. An attacker running at you looks at you and is not taken for one. Where a kind
  arrives and whether its arrival hits you, RSR learns from the first one that gets there. Of equally urgent enemies, the
  one nearest to you comes first, so you meet the Ogre's wisps instead of running after the one that arrives next. Before
  the first of them arrives and blows up - a GCD ahead once its kind's arrival is learned, as soon as it is seen running
  before that - the Beastmaster snarls so the familiar's Cover takes the blast and its Vulnerability Up, unless the next
  loss would fell the familiar.

- **The AoE settings hold for every area that hits enemies.** Assize, Macrocosmos, Pneuma and Lord of Crowns deal
  damage to all nearby enemies and count as attacks, so they spare an enemy no area may touch, such as a sleeping one.
  `AoE usage` set to Off stops Lord of Crowns; Assize, Macrocosmos and Pneuma heal the party and still go, as long as
  they would hit no enemy that is not fighting yet - also with "Don't pull new enemies with AoE" off. `Don't pull new
  enemies with AoE` is asked by every area, those around you included (Overpower, Total Eclipse, Holy and every
  other), and by a rotation that skips the minimum enemy count. A dance finish, Tillana and Finishing Move pull no
  resting pack within 15 yalms either, and no dance begins there outside a countdown; Tillana and Finishing Move wait
  for an enemy in reach and go without one only before they run out.
- **Earthly Star no longer pulls new packs.** A friendly ground area that also damages enemies, such as Earthly Star,
  is not placed where its area holds an enemy that is not fighting yet and that the pull guard protects. RSR moves it to
  the party member spot that covers the most members and pulls nothing; with no such spot it waits. This holds for
  every job and every rotation.
- **A placed Earthly Star goes off before a wandering enemy walks in.** The star stands up to 20 s and bursts by itself
  on every enemy in reach. Where the pull guard spares enemies not fighting yet, the Astrologian sets it off while such
  an enemy is still outside and would reach its edge within a GCD; a star placed by hand counts too.
- **Areas spare the enemies your engage setting does not attack.** With "Previously engaged targets (non-tanks)", or
  the default in a party, no area reaches an enemy that is not fighting yet and that RSR would not attack itself; a
  priority target, or an object RSR attacks anyway, stays in reach. With "All targets that are in range for any
  abilities (Tanks/Autoduty)" only "Don't pull new enemies with AoE" decides.
- **No fight opened while a ready check waits for an answer.** Out of combat and without a countdown, RSR attacks no
  enemy that is not fighting yet while a party member has not answered a ready check - whatever the engage setting or
  a priority rule allows. A countdown is the signal to pull. `DefenseTrace.log` writes "pull: RSR opened ..." whenever
  RSR's own action opens a fight, with the engage setting, countdown and ready check, and whether another plugin started it
  through Henched mode or named the target. A ready check counts as open only
  from its start message until "Ready check complete", the fight or a zone change, so a finished one no longer holds
  your first attack for minutes.
- **Why a tincture did not come.** When the rule holds a tincture in a fight, the trace says why, once per pull:
  "Tincture usage" allows none in this content, none of your job's kind is in the bags, the one you hold is switched
  off in the item list, or it waits for a later burst.
- **Phantom Aim waits for your burst** (Occult Crescent, Phantom Ranger). With "Hold Phantom Aim for your burst while
  that costs no use in the fight", **on by default**, it waits for your job's next burst when the time until
  the last enemy falls gives the same number of Aims either way, counting only uses that run their full 30 seconds, so each lands in a
  burst and none is lost. RSR reads your burst from where your rotation asks for the tincture, for every job, and
  learns its cadence in your fights; the tincture's own rule reads the same. In a short fight, or before two bursts
  were seen in one fight, Aim goes at once.
- **Phantom attacks wait for your burst on every job (Occult Crescent).** "Save Phantom Attacks for class specific
  damage bonus?" also holds for the jobs whose rotation states no burst window of its own, by the burst RSR reads from
  where your rotation asks for the tincture, and for Dark Knight, Warrior, Samurai, Dancer and Viper, whose "burst" is
  a buff they never drop. Each attack decides by itself, and only waits when that costs no use before the last
  enemy falls. Occult Libra, Mesmerize, Lance, Pilfer Weapon, Occult Counter,
  Occult Dispel, Counterstance and Hasty Mirage do not wait. The trace writes "phantom attacks:
  held for the burst ...".
- **The Phantom Necromancer does not kill himself (Occult Crescent).** Deep Freeze, Hell Wind, Chaos Drive and Doomsday
  doom their caster for 10 seconds, and only full HP end it. They now go only at full HP with a living healer in your
  party, you included. Drain Touch follows each of them and heals you; under the other two values of "How to handle
  Necromancer spells" it goes first. If the Doom kills you once, these spells stay off in that zone.
- **Raid buffs of others are read as they come.** In high-end duties the White Mage's Afflatus Misery and the Black
  Mage's Polyglot stacks for the burst go under the first raid buff another member sets, or under your own tincture;
  all of the party's buffs were up at once in little more than a third of the bursts measured. The Reaper's "> Release
  Perfectio under other raid buffs" counts the bard's Radiant Finale on the party and Chain Stratagem and Dokumori on
  your target.
- **Group damage buffs do not overwrite each other.** A second Searing Light, Battle Litany, Brotherhood, Divination, Chain
  Stratagem or any other raid buff replaces the one already running. RSR waits until the running one is gone, also when
  another player has pressed it a moment ago; Embolden and Starry Muse see a second player's buff as well, and Technical
  Step waits so that its finish lands after another dancer's. The setting "GCDs left on the DoT or status when it is
  reapplied" starts at 0 for these actions; a value you changed yourself stays. Mitigation keeps its overlap, so no gap
  opens in front of a hit.
- **Burst buffs do not run into a downtime.** Before a downtime BossModReborn announces, your own damage buff waits
  only where that keeps more of it, and of the burst that goes with it, on the target until the target falls, counted
  with the raid buffs the others were seen to use and the length of the downtime. When it waits, the whole burst waits
  with it, the big attacks of its window and Enshroud of the Reaper included, an attack only where the wait costs it no
  more uses than the buff makes up for. The fall of the target is played as a span, from half its time to kill to two and
  a half times it, and as a fight of one to ten more minutes while nothing is measured. Songs, dance finishes and buffs you keep
  up all the time do not wait. The trace writes "downtime hold: ...". With no enemy in your reach during a fight, the
  buff waits by the same count, and goes at once where the wait would cost more. No Mercy, Fight or Flight, Devilment,
  Starry Muse, Kunai's Bane and Trick Attack wait like the others for the end of a pause BossMod knows, or until an
  enemy is in reach; Bloodfest waits with No Mercy. So does Technical Step for the end of an announced pause, and the
  tincture waits with any burst that waits.
- **No charges lost when the boss dies.** A cooldown with charges that waits only so as not to waste them goes when
  the boss, the last enemy in range, will fall before its charges are full. A charge kept for your own damage buff
  goes free only when none of your buffs comes back before the boss falls. Not for heals, protection or movement, and
  while another fight follows in the duty not for an attack on several enemies, which hits the next pack instead. The
  trace writes "fight end: ... charges released".
- **Area attacks count only who lives to be hit.** An enemy that dies, by its estimated time to kill, before an area
  attack lands - its cast and the rest of the GCD - no longer counts toward the number of enemies the area needs. A
  Holy III that would have landed on two, because the third fell during the cast, becomes Glare.
- **Area attacks at a row of training dummies.** The dummies next to the one you hit counted as enemies not fighting
  yet, so every area that grazed them waited: at the dummies in Living Memory the samurai left Ogi Namikiri and Zanshin
  unused after Ikishoten and stood up to 28 s with auto-attacks only: with Zanshin ready but blocked, the samurai saved
  its Kenki up to 100, and every combo weaponskill refused itself against the overflow. Now the Kenki above Zanshin's
  cost is spent while Zanshin waits. A training dummy never fights and pulls nothing;
  areas hit past it as at a single dummy. When no weaponskill or spell comes for longer than a GCD although one could,
  the trace now writes "gcd idle: ..." with what was chosen and why each one was refused.
- **A pull without a countdown is prepared like one with it.** Attacking an enemy in the open world, in a dungeon or at a
  dummy, RSR now first uses what the rotation prepares at the end of a countdown, as long as it deals no damage and does
  not move you: the samurai opens with Meikyo Shisui and then Gekko instead of Hakaze, the machinist with Reassemble, the
  dancer with Standard Step. The first damaging weaponskill or spell follows. Not for the ninja. The trace writes
  "pull prepared: ...".
- **Melee: BossMod walks you into the side your next weaponskill needs.** When the next weaponskill needs rear or
  flank, you stand elsewhere and True North does not cover it, RSR switches on BossMod's automatic movement with its
  positional goal until that weaponskill is pressed: BossMod walks you 0.5 yalms inside the side by its own
  pathfinding, at most an eighth of a turn around the target, and stops. Without a BossMod module for the fight it
  only takes you over an edge you already stand at, because BossMod then knows only areas with a cast bar. Not while
  BossMod's AI moves you, another BossMod preset is active, a gaze is due or the target faces you. A hit while you are
  walked there, or a miss on the side, stops it for that target; a second one for the area. A hit that would have
  found you at the old place too, such as a marker on you, does not count. Needs BossMod; it adds the BossMod preset
  RSR Positionals. Setting: "Move into positionals through BossMod", on by default. The trace writes "positional move:
  ...".
- **When an action cannot go, another one comes.** An action the game refuses when pressed - out of sight, a status
  that forbids it, a target it cannot be used on - is left out of the choice until the game takes it again, so the
  rotation's next action follows at once instead of the same press failing frame after frame. And when the rotation's
  own conditions hold back every weaponskill or spell, RSR steps in after one empty GCD and then without another gap,
  prefers GCDs the rotation has used itself, otherwise takes the strongest one the game takes, with every safety check
  kept. This holds for limited jobs and in PvP too. Blue Mage's Final Sting and Self-destruct are never picked this
  way, nor a button that shows another action, nor an attack that would carry you to the target. Not during mudras,
  Ten Chi Jin or dance steps, nor when RSR pauses on purpose: Phantom Flurry runs to its finisher, and Passage of Arms
  and Collective Unconscious stand until the announced hit. The trace writes "dynamic rotation: ...".
  The stand-in is the one with the most potency for the time it takes, under Perfect Balance only a weaponskill with a
  form, never Six-sided Star.
- **White mage: a lily while moving instead of an early Dia.** While you move and no spell can start, a lily (Afflatus
  Rapture, else Afflatus Solace) now goes before Dia refreshed with time left, as long as two lilies are ready and no
  raidwide is announced; one lily stays for healing. Lilies grow back on time, so this costs no heal over the fight and
  each one brings Afflatus Misery a step closer. Setting: "Use a lily instead of an early Dia while moving", on by
  default.
- **Black mage: the fork's rules on the new rotation.** The black mage now plays upstream's new rotation, and it keeps
  what the fork's did: when you move or no spell can start, Paradox, Xenoglossy or Foul, Thunder, Triplecast or
  Swiftcast and a Firestarter Fire III in Astral Fire come before Scathe, also while BossMod's AI moves you or a
  knockback runs; Foul only where it hits harder than Xenoglossy on the enemies it reaches; Addle in both defense
  branches; Retrace on by default. Between two packs it refills Umbral Ice, hearts and MP with Umbral Soul. Its count of
  enemies for Flare and Foul now uses RSR's one check for enemies not fighting yet: with "Don't pull new enemies with
  AoE" on, an enemy casting at the ground or a row of training dummies no longer turns the area spells into single
  target ones.
- **Dragoon: Life Surge on Heavens' Thrust and Drakesbane in the burst.** Under Battle Litany both charges went to
  whichever finisher came next, Wheeling Thrust or Lance Barrage included, while Heavens' Thrust and Drakesbane followed
  in the same window. A lesser finisher now takes Life Surge only when Battle Litany ends before the next weaponskill.
  Below level 86 Chaos Thrust counts there like Chaotic Spring.
- **Distances read from the target being fought (Churin).** The Churin summoner measured Crimson Cyclone's reach, and the Churin
  dark knight Disesteem's, from the target of their last use; before the first use that read as out of reach, and
  Disesteem went at the first chance in the burst.
- **Dark Knight: Darkside and full MP do not wait into a pull.** In the first four GCDs Edge or Flood of Shadow goes
  after any weaponskill when Darkside is missing or MP would overflow, not only after Hard Slash or Unmend. Against
  three or more enemies the first one is Flood, and below level 74 the lower versions go.
- **Summoner: Emerald Rites before Slipstream when Searing Light runs out.** When the buff would end during the cast
  of Slipstream, the instant Emerald Rites go first and Slipstream follows: two more hits under the buff instead of
  none. This matters mostly with the order Emerald-Topaz-Ruby.
- **Empyreal Arrow is used on cooldown while a song plays.** Upstream holds it until Raging Strikes is on cooldown and
  more than 15 seconds from ready; with the burst off, Raging Strikes is never pressed and Empyreal Arrow never comes.
  With its 15-second recast nearly every wait costs a use. Without a song it waits only for one that comes by the next
  GCD, not for the up to forty seconds after a raise. And the Bard's abilities no longer stop while Battle Voice stands
  ready and Radiant Finale still cools down.
- **Healers keep their damage over time on a boss with adds.** With three or more enemies the due damage over time
  goes first where it brings more than the area spell would on everything it hits, so the boss does not lose Dia,
  Combust or Eukrasian Dosis to Holy, Gravity or, from level 72 to 81, Dyskrasia. A Holy that can still stun goes
  first.
- **Scholar: Energy Drain** starts one GCD per remaining stack before Aetherflow or Dissipation instead of always two.
- **White Mage: Afflatus Misery at the end of a target.** In high-end duties it does not wait for a buff window that
  will not come before the target dies.
- **Scholar: Baneful Impaction** waits on a boss for your party's raid buffs, at the latest until the first of them or
  Chain Stratagem runs out. A damage over time keeps the buffs it was applied under.
- **Sage: Toxikon where it deals more.** It goes in place of Dyskrasia or Dosis on every pack of two or more, not only
  while moving, so the Addersting your barriers earned does not go to waste. On a single target it goes with a full
  gauge while your own barrier stands.
- **Double Check and Checkmate go as soon as a charge is ready** Also with `Burst automatically` off, where upstream
  waits until their charges are nearly full and the recast each Blazing Shot takes off them in Overheated is lost.
- **Reassemble takes Drill too while a damage window is open.** Under a raid buff another member set, or under your
  own tincture, Reassemble goes on whichever tool comes next; Drill hits as hard as the others. Against several
  enemies it still waits for Chain Saw or Excavator.
- **Black Mage: the fire phase survives a short pause.** When the enemies are out of reach for a moment in a fight,
  you stay in Astral Fire while Flare Star is still ahead (below its level: with at least half your MP) or Manafont is
  ready, instead of dropping your fire phase with Transpose after 2.5 s. With no MP left and Manafont ready, Manafont
  goes in the pause. Between two packs out of combat the fire phase stays too while its MP still reach Flare Star.
- **Pictomancer: portrait and muses wait for Starry Muse.** In the last 30 s before it the portrait (Mog of the Ages,
  Retribution of the Madeen) waits for it, and in the last 20 s the last charge of the Living Muses. A waiting portrait goes before the
  muse that paints the next one, and Fanged Muse does not go only under Starry Muse.
- **Red Mage: the mana the melee combo waits for before Embolden** follows from the time until it returns, your GCD
  and the mana a spell gives, instead of fixed steps. With the burst off or Embolden switched off the combo does not
  wait.
- **Monk: single targets on exactly three enemies.** Four-point Fury gives way to Twin Snakes and Rising Raptor, and
  Rockbreaker to Demolish and Pouncing Coeurl while you stand for the positional, because they deal more there. Below
  level 82 the same goes for Arm of the Destroyer. From four enemies on the area ones go.
- **Gunbreaker and Dragoon use their burst in packs.** The Gunbreaker uses No Mercy on three or more enemies from
  level 90 to 99 too, and with it Double Down and Bow Shock; the Dragoon uses his abilities in a pack from level 40 to
  61. Life Surge goes on the last step of the Dragoon's area combo.
- **Monk uses Masterful Blitz below level 68.** It does not wait for Riddle of Fire, which is learned at 68, so
  Perfect Balance is not locked behind an unused first one.
- **Monk and Ninja with "Burst automatically" off:** RSR does not press Riddle of Fire, Trick Attack or Kunai's Bane,
  and what waits for them goes on its own recast. Assassinate goes from level 40, before Suiton is learned.
- **A ground-targeted action you press by hand lands where you click.** Every action without a ground target that runs
  while the game shows the placement circle closes it, so a caster's Limit Break such as Teraflare, or Sacred Soil and
  Asylum by hand, would not go off. RSR presses nothing while the circle is open and takes its own queued GCD out of
  the game's queue, which would otherwise close the circle the moment it fires. Only what saves a life goes past: a
  heal or shield that reaches a party member about to die, the tank's invulnerability against a reported lethal hit,
  and the tankbuster plan's mitigation.
- **GCD counts use the running GCD length.** Inside Overheated, Enshroud and dance steps, upstream counts every
  "within N GCDs" with the long length, so such windows come too early there.
- **Rules that hold for the boss read your enemy target.** The hold that costs a use, the return of a buff after
  death, the fight-end charge release, the last weaponskill on a target and the Blue Mage's fight end read the enemy
  you fight, not the game's target, which for a healer is often a party member.
- **Targeting: `HighHPInPacks` (High HP in packs, else Low HP).** While enough enemies stand together for one of your
  own area attacks, single-target attacks go to the enemy with the most HP, so the whole pack falls sooner; a boss
  in the pack comes after its adds; below that
  they go to the one with the least HP, so fewer enemies hit the tank. "Enough" is what your area attacks ask for.
  First in the list of a new configuration; an existing list stays as it is – add it under Target.
- **Your press keeps its target.** When you select a party member and press a friendly action that RSR takes over, it
  goes to that member instead of whom RSR would pick.
- **True North** does not read a target that has just disappeared.
- **An ability with charges does not wait for another ability.** After True North, Lightspeed, Oblation, Aurora or Retrace, RSR
  refused the next use until any other ability had gone out, even long after the effect had ended. It waits only until the
  effect can be seen. The same lock kept a Scholar from a rescue Excogitation after Recitation was spent.
- **Debuffs are kept for the next pack.** Mug, Dokumori, Trick Attack, Kunai's Bane, Wildfire and Chain Stratagem do
  not go onto enemies that fall within ten seconds, by their "Time to kill needed to use this action", and Higanbana
  not onto one that falls before it pays. The bosses of trials and eight-player raids and the last boss of a dungeon
  are excepted, as no fight follows them. A stored 0 of these actions takes the default once.
- **Samurai: Meikyo Shisui does not wait for a Higanbana that cannot go** (several enemies, or one that falls soon).
- **Phantom debuffs of others count.** Silver Cannon and Mesmerize leave a target alone that already carries either
  debuff, and every Mystic Knight keeps their own Blazing Spellblade buff up.
- **Learned elemental weaknesses are used.** What Occult Libra once showed on an enemy decides which elemental phantom
  action goes first. "Occult Crescent - Track elemental weaknesses" is **on by default**.
- **No ability waits for one RSR never presses.** With "Burst automatically" off, or an action switched off,
  Sidewinder, Blast Arrow, Jump, High Jump, Dragonfire Dive, Blasting Zone, Bow Shock, Circle of Scorn, Expiacion,
  Senei and Guren still go.
- **Your own burst is waited for.** With "Burst automatically" off, or a buff switched off, the abilities behind it keep
  for it again once you have pressed it yourself in this fight: until it is back, and then for as long as you took at
  your quickest, a GCD at least. From your first own Kunai's Bane on, the Suiton before it is laid as well.
- **"Burst automatically" off holds every job's burst,** No Mercy, Fight or Flight, Inner Release, Berserk and
  Presence of Mind included.
- **The Ghimlyt Dark:** "Colossus Rubricatus logic" recognises the right enemy, so it takes effect.
- **Smaller rotation points.** Blue Mage uses Angel's Snack ahead of the weaker party heals. Bard keeps your set song
  time from Army's Paeon to Mage's Ballad. White Mage's Asylum option for single heals works while you move, as its
  text says, where the enemies stay put. Dark Knight's Shadowstride opener leaves in the last half second and only at
  a target out of reach. Viper picks the coil for the side you stand on, not the side you stood on earlier.
- **Ground-targeted attacks on a large enemy** at the edge of the range are placed where they still hit, instead of
  being refused by the game over and over (Blue Mage: Feather Rain, Eruption).
- **Delubrum Reginae (Savage):** The duty rotation loads there.
- **Saved gauge does not die with the boss.** When the burst a gauge is saved for only comes back after the last boss
  falls, the gauge goes at once: Shroud, Serpent Offerings, Soul Voice, Esprit and feathers, cartridges, Blood, Heat,
  Kenki, Ninki, the astrologian's cards and Lord of Crowns, and Comet in Black. The black mage spends its Polyglot in
  the last GCDs. This holds in trials, eight-player raids and at the last boss of a dungeon; at any other boss the
  gauge is kept for the next pack.
- **Your burst does not wait while a party member is your target.** RSR keeps attacking when you select a party
  member, or when `Hard target for all actions` is on. Arcane Circle, Battle Voice, Higanbana, Ogi Namikiri,
  Dissipation and Baneful Impaction, and the resources spent before a boss dies, follow the enemy you attack instead
  of asking that member whether it is a boss, about to die or carries your debuff.
- **Pictomancer spends paint after the burst with a lowered limit.** With "Paint overcap protection limit..." below 5,
  paint that rose above it under Starry Muse goes from the limit upwards, and with Hyperphantasia left the limit
  waits, as its text says, up to the full 5. Holy in White goes there only where it hits two or more enemies; at a
  single one it goes while you move, since the spells it replaces deal more.
- **Alone as Beastmaster or Blue Mage, RSR does not jump to an enemy that finishes its cast anyway.** Its announced
  hit moves it to the front only while it can still fall before the cast ends; otherwise your attacks stay on the
  enemy that matters most.
- **The width of your cone attacks is the one the game uses:** 90 degrees for the Bard and for Flamethrower, 180
  degrees for the Reaper, 120 degrees for the rest. The Bard does not use the area attack on two enemies of which it
  hits one, and the Reaper counts the enemies beside you, also the ones an attack must not pull.
- **Filler area attacks go from the number of enemies on which they beat the single target attack** at your level, by
  their tooltips, also under level sync, instead of a fixed 3: two enemies for Gravity, Holy and Dyskrasia below level
  72, most Dancer and Bard area attacks and Impact below level 82; four or more for Outburst and Tri-disaster from
  level 54, Death Blossom and Spinning Scythe. A number you set yourself for an action stays. Bard: Stormbite and
  Caustic Bite go ahead of the area attack where they bring more, so a boss with adds gets them.
- **Reaper: area or single target by potency.** Unveiled Gibbet and Gallows go ahead of Grim Swathe on three enemies where
  they deal more, and so do the enhanced Gibbet and Gallows ahead of Guillotine while you stand on their side or under True
  North.
- **In a pause of the fight the rotations prepare for the return:** the Dancer dances Standard Step and holds the
  finish for the enemy, the Monk takes Form Shift once no form is left, the Sage puts Eukrasian Diagnosis on the tank
  and on itself, whose breaking barrier grants Toxikon. Technical Step begins in a pause only when BossModReborn says
  that it ends within the dance.
- **Buffs go where they cover one more GCD.** No Mercy, Fight or Flight, Lance Charge, Raging Strikes and Riddle of
  Fire go later inside the GCD where that puts one more GCD under them (with a 2.40 to 2.44 s GCD for a buff of 20 s
  every 60 s); at other GCD lengths they go at once.
- **What counts as a boss follows the rank in the game's own data.** An estimate from its HP missed a boss in a third
  of the seconds of its fight and took a fifth of a dungeon pack for bosses at the start of a pull, so Arm's Length
  came late or not at all.
- **Samurai and Viper at the end of a boss.** Higanbana is not cast on a boss that falls before it pays, and Meikyo
  Shisui and Ogi Namikiri do not wait for it there. Rattling Coils go in the last weaponskills of the last boss and
  stay for the next pack elsewhere.
- **An action you switch off does not block the ones that wait for it.** Among them: raises without Swiftcast, a
  tank's ranged attack to pick up an enemy without Provoke, Kerachole and Druochole without Taurochole, the Bard's
  other buffs without Battle Voice, Hypercharge without one of the tools, Ten Chi Jin without Kunai's Bane, and the
  Blue Mage's burst without Moon Flute.
- **An action on yourself waits for its own status to run out,** as on any other target: the second Oblation or Aurora
  does not cover the running first, and Emanation (Extreme) does not spend every charge of Vril on one attack.
- **With "Burst automatically" off, the actions behind a buff still go.** Paladin, Red Mage, Dancer, Bard, Reaper,
  Gunbreaker, Scholar and Blue Mage: actions do not wait the whole fight for one you switched off or for the buff you
  press yourself; Paladin uses Imperator and its Confiteor chain then.
- **White Mage: Holy no longer waits for The Blackest Night while a member is about to fall,** nor with a boss in the fight.
- **BossMod walks you into a positional's side only when you get there in time.** The step starts only when it fits before RSR
  decides on True North, or before the weaponskill without a charge. A later one moved you for nothing.
- **White Mage: Holy goes into a slowed pack that will not outlive the slow.** "Hold Holy while the pack is slowed"
  now counts only enemies that live long enough to be stunned afterwards. In 50 recorded pulls half the enemies were
  dead 20 seconds after Arm's Length, and waiting lost almost half of what the stun prevents. A pack that stands
  longer is still kept waiting.
- **Invulnerable enemies are recognised again by their status.** RSR compared the status icon with a number the game no longer uses, so an enemy
  whose Invincibility was missing from the built-in list was attacked for nothing - the Guardian Knight in the Forked Tower: Blood, the King Ahriman
  piece on the fifth board of the Crucible while its helpers live. It now reads the icon and the text from the game.
- **Numbered treasure mobs keep their order under area attacks.** With `Treasure dungeons - Strict numbered mob order`
  on, a higher number is no target while a lower one lives, but area attacks could still kill it early. They now leave
  it alone once your largest hit there could kill it.
- **Bonus mobs of the Aquapolis are attacked first,** like those of the later treasure dungeons.
- **Occult Dispel opens the Guardian Knight.** A Phantom Time Mage of level 4 takes his Invincibility off as soon as he is in range; before, RSR never
  used the spell on him.
- **Dispels take every benefit the game lets them take.** Quelling Wave, Occult Dispel and Eerie Soundwave went by
  short hand-kept lists. They now ask the game which statuses can be removed. On the Crucible boards a beastmaster
  with a wavekin familiar also strips Physical and Magic Vulnerability Down, Fire Resistance Up, Life Siphon and Ice
  Spikes, for 50 TP each. Quelling Wave no longer tries to remove Needles Out, which cannot be removed. Occult Dispel
  and Eerie Soundwave deal no damage, so they skip a benefit or an enemy that ends within the next weaponskill.
- **An enemy behind an energy field can be hit again once you stand close.** In the Final Coil of Bahamut, Turn 2, the
  nodes and Kaliya turn away ranged attacks and spells; standing in melee range lifts that for you. RSR did not
  notice, so healers, casters and ranged damage dealers who stood right did nothing from 59 % on. Provoke, interrupts
  and dashes are no longer held back by the field at all.
- **Short attacks no longer wait out an announced downtime with their buff.** While No Mercy, Fight or Flight, Raging Strikes or
  Lance Charge waited for the end of a downtime BossModReborn announced, Blasting Zone, Circle of Scorn, Expiacion, Sidewinder and
  Jump stood still with it. They now go before the boss leaves and are back when he is.
- **Gunbreaker: with burst off, defence no longer skips the weave before Gnashing Fang** for a No Mercy that does not come.
- **The tincture goes ahead of the attack abilities on every job.** Reaper, Samurai, Paladin, Warrior, Red Mage, Pictomancer,
  Summoner, Sage and Scholar drank only when no attack ability was left, and part of its 30 seconds fell behind the burst.
  Dragoon, Monk, Ninja, Viper, Dancer, White Mage and Astrologian drank ahead of mitigation and heals; those now go first. An
  own damage buff due in the same weave also goes first: Riddle of Fire, Chain Stratagem, Ley Lines, Divination.
  With no enemy in reach it waits.
- **Summoner: Searing Light goes right behind the summon, and no summon waits for it.** It went ahead of Solar Bahamut and lay over
  the summon's own GCD, which deals no damage. Now it is up before the first Umbral Impulse and covers a second primal GCD
  behind the demi. With a faster GCD the summons keep their pace; when the buff comes back while the demi stands, Enkindle
  and the finisher wait for it.
- **Summoner: no Searing Light with burst off**, as the party buffs of every other job.
- **Summoner: Painflare, Necrotize and Fester go under any running Searing Light**, not only while Solar Bahamut stands, and
  the tincture goes in the burst phase even when another Summoner's buff stands there.
- **A second Summoner no longer keeps a loose Searing Light from the raid buffs of the others.** While one of them runs and
  nobody holds the Solar phase, it goes at once.
- **Party damage buffs do not replace the same buff on other members.** If you were dead or out of range when another
  player of your job buffed the party, RSR now waits until his buff has run out on the members around you too.
- **Red Mage: Dualcast raises before it sleeps.** With a member down, Sleep on an enemy's cast or on a further attacker in a
  deep dungeon took the running Dualcast, and the raise came two GCDs later. Sleep still goes first when the cast is
  measured to bring a living member near death.
- **Damage charges are no longer left over when a boss dies.** RSR releases charges kept for a burst once no such burst comes
  before the boss falls. Ley Lines, Life Surge, Meikyo Shisui and Ten counted as friendly actions and were left out.
- **Black Mage: the second Ley Lines charge waits for a raid buff.** One raid buff of another member on you or the target
  releases it, as do the first 15 seconds and a party without raid buffs. Before, both charges went at once, whatever "Use
  all Ley Lines charges on cooldown" said.
- **White Mage: Thin Air before a raise only when the raise follows.** It goes with Swiftcast ready or running, or where a
  hard cast is allowed and you stand still, and then gives the last charge too. Before, a charge went with every death,
  mostly into the next attack.
- **Scholar: Energy Drain empties the gauge for Dissipation only when Dissipation goes.** While Dissipation waited for Chain
  Stratagem, every Aetherflow stack went into Energy Drain at once and none was left to heal with. Under Chain Stratagem
  Dissipation waits while an area hit is expected within its 30 seconds or someone needs healing, because it sends the
  fairy away.
- **Sage: in a pack the last Phlegma charge goes too.** Dyskrasia is instant, so nothing has to be kept for moving: 1,380
  against 510 potency on three enemies.
- **Monk: five chakras go into Enlightenment or Howling Fist where that deals more**, by the tooltips: from three and five
  enemies on.
- **Ninja: each ninjutsu counts its own enemies**, from the tooltips at your level: Katon from three (two below level 90), Huton instead of Suiton from
  three, Doton from two that stand still and live through it. In a pack too the last mudra charge stays for Suiton while Trick Attack or Kunai's Bane is
  near. With Kassatsu up and no Shadow Walker, Hyosho Ranryu or Goka Mekkyaku takes Kassatsu and Suiton follows on the charge.
- **Monk: Perfect Balance in packs** goes after an opo-opo weaponskill, and with a boss in the fight only in the burst window. When the pack falls before
  Riddle of Fire is back, its Blitz does not wait for it.
- **Reaper: Harvest Moon goes at once on two or more enemies** and is otherwise kept for when you have to leave melee reach.
- **Samurai below level 86:** an enemy counts for the area combo only where both Fuga's cone and the circle of Mangetsu and Oka reach it.
- **Ninja: Ninki is spent before the next weaponskill would overfill the gauge**, by the gain its tooltip states.
- **Machinist: below level 90 Reassemble goes to Spread Shot or Scattergun only where that deals more than the tool it would
  go to otherwise** - from six or seven enemies on, and in any pack at the levels where no tool takes it.
- **Machinist: Detonator goes before the Wildfire target dies.** Wildfire on an enemy that falls under it deals nothing; RSR now sets it off at the
  last weave the forecast leaves. While the enemy lives on, Wildfire runs its full time as before.
- **Machinist: on a pack Excavator and Chain Saw go before Bioblaster**, and on three enemies Air Anchor too.
- **Machinist, Ninja, Reaper: the last step of a begun combo goes before the area attack** when the enemy that makes it worth an area attack joins just then
  and the step brings more. Setting your own number of targets for the area attack switches this off.
- **Bard: Apex Arrow no longer waits for a damage over time that is not there**, as in a pack or after a change of target.
- **Dark Knight below level 90: Edge of Shadow or Darkness is used in the burst.** The condition asked for Shadowbringer and
  Living Shadow at levels that do not have them.
- **Paladin from level 68 to 71 uses Requiescat on packs too, and under Fight or Flight.**
- **Dark Knight below level 70** no longer keeps 3000 MP for The Blackest Night, which it has not learned; Darkside holds.
- **Viper: the second coil after a ranged attack.** If you throw a ranged attack between the two coils, RSR now asks for the coil that is still
  open.
- **Dancer: your named partner comes first in combat too.** Once the partner from "Dance Partner Name" is back without Weakness, he takes over
  again before the next Standard Finish.
- **Summoner, Ninja and Beastmaster: areas made by a summon count as areas.** Enkindle, the level 90 primals, Phantom Kamaitachi and the
  familiar's actions spare sleeping, marked and held enemies, and follow "Don't pull new enemies with AoE".
- **Bard: in the burst, Rain of Death goes on a pack**, and Heartbreak Shot on a single enemy.
- **Black Mage on the move** uses up every instant spell, Paradox and Firestarter among them, before Triplecast or Swiftcast. With "Keep one Polyglot stack for
  movement" on, waiting for Transpose no longer spends the last stack.
- **Dragoon at level 26 to 29 keeps Life Surge for Full Thrust.**
- **An action you switched off no longer holds back others, for every job:** a full gauge, a proc or a buff that only the switched-off action would use is ignored. Viper without
  Reawaken, or with the burst off, keeps using Vicewinder; Pictomancer without Comet in Black keeps Subtractive Palette; Ninja without Armor Crush ends the combo with Aeolian Edge; Dragoon without
  Disembowel uses its damage abilities. The same holds for Bard, Black Mage, Dancer, Dark Knight, Reaper, Red Mage, Samurai and Warrior.
- **Samurai from level 40 to 49 uses Tenka Goken on a single enemy.** Without Yukikaze the third Sen never comes; two stood for the rest of the fight and kept Higanbana away.
- **Dancer uses Last Dance when Technical Step is not coming.** With burst off, Technical Step switched off or enemies about to fall it no longer runs out.
- **Monk no longer lets a Masterful Blitz run out while waiting for Riddle of Fire.** It lasts 20 s; when Riddle of Fire comes later, as around a pause, it goes
  at once.
- **Reaper keeps spending Soul and uses Arcane Circle when Enshroud is switched off.**
- **Summoner with the burst off:** Summon Solar Bahamut is no longer delayed by a primal at the start of a fight.
- **RSR follows BossModReborn's target order** (7.5.8.40 or later). In a fight BossModReborn knows, RSR attacks the enemies it puts first before the
  others in reach. It never attacks one that BossModReborn calls dangerous to hit, and your auto-attack stops on it. In The Weapon's Refrain
  (Ultimate), for instance, the spiny plume without a tether stays with the off tank. Your targeting type decides among enemies of the same rank. "Follow BossModReborn's target order" is on by default.
- **Enemies that resist physical attacks** are left alone by weaponskills too, not only by actions the game marks as physical.
- **True North goes behind healing and mitigation**, unless you command it.
- **Phantom jobs under "Save Phantom Attacks for class specific damage bonus?":** Occult Dispel, Counterstance and Hasty Mirage deal no damage and no longer wait
  for your burst. A Ninja opens an invulnerable Guardian Knight at once.
- **Phantom Oracle:** Invulnerability goes to a party member, before a tankbuster or when they are about to fall. Before, RSR kept it for you, which the game
  does not allow, and Starfall waited for it in vain. The setting for it is gone.
- **Starfall goes only where you survive it** (Phantom Oracle).
- **Phantom Oracle with "Use Starfall" off** plays the card before it. RSR no longer lets that card pass and then has to play Starfall, which costs up to
  90 % of your HP.

## PvP

- **PvP plays to the same optimum as PvE.** Restrictions without a technical need are lifted: the animation lock cut,
  the frame rate adjustment, the penalty landing watch, the spiked-enemy avoidance, the stop marker filter and the
  emergency heal ahead of the GCD apply as in PvE; guards against unattended play stay. Every job's PvP Limit Break
  goes, with a condition per kind: finishing blows only where the stated potency kills (Marksman's Spite and
  Meteodrive by your measured damage per potency; Zantetsuken on a target with Kuzushi), shields only when you are
  near death, or once Guard cannot be used and you are still falling (Phalanx, Mesotes, Sky High, Eventide; under
  Primal Scream's Unguarded as well), so the gauge is not spent on damage Guard would have stopped, area ones by the
  enemies they reach; follow-up actions on the button (Terminal Trigger, Sky Shatter) are left to their rotation.
  Guard goes on the health forecast and not where it is wasted; Recuperate and Haelan keep the MP for one Purify
  unless you are in danger; actions that ignore, remove or halve Guard may pick a guarded target; crowd control
  prefers targets without immunity. Leaps carry their movement type and the gap closer limit; Guard, Purify,
  Recuperate, Elixir and Sprint pass through as you press them.
- **Xenoglossy and Shadowbringer.** Black Mage: Xenoglossy goes at any health while both charges are full. Dark
  Knight: Shadowbringer keeps its HP cost while you are falling towards the critical range, unless Dark Arts makes it
  safe.
- **Gap closers.** Aetherial Manipulation rushes to a friend or a foe, and Corps-a-corps is held by the gap closer
  limit like every other damaging jump.
- **Viper: Guard under Hardened Scales.** Hardened Scales halves the damage, Guard takes 99 % of it, so RSR uses Guard
  there too.
- **Dark Knights under Undead Redemption and Gunbreakers in Relentless Rush are targets.** Damage reaches them, though
  upstream counts both as invulnerable. RSR attacks a Dark Knight under Undead Redemption when nobody else is in reach
  - others first, as he cannot die for its 10 s - and never spends a finishing Limit Break on him.
- **Purify frees you from Bind when you ask for a move.** With "Use Purify on Bind" off, a move command or a pressed
  action that Bind blocks brings Purify first, then the move. Without your command Bind runs out, as its MP heals more
  through Recuperate.
- **Tanks do not punt your party's target away with Full Swing.** Its 30-yalm knockback goes against an enemy who
  attacks a player about to die (you included), one it kills, one under Guard, or one who cannot be pushed. Your own
  press goes on anyone.
- **Self-heals in PvP follow your thresholds and your forecast health.** Lady of Crowns, Microcosmos and Meisui follow
  them instead of fixed values, Earth's Reply the forecast health instead of the health shown. Meisui goes below your
  single heal threshold for spells (65 % by default).
- **"AoE Count" works for Limit Breaks around you.** Relentless Rush, Tenebrae Lemurum, Contradance, Celestial River
  and Seraphism wait for the number of enemies you set, one by default.
- **`/rotation MoveForward` and `MoveBack` move every job in PvP that has an action for it.** Forward goes to the enemy you
  selected, otherwise to the farthest target inside "Movement target angle"; Reaper and Astrologian go back to where
  their own dash began.
- **Area attacks around you ask whom they hit.** Orogeny, Rampage and Backlash do not go off when every enemy around
  you is under Guard or invulnerable, and "AoE usage" on Off holds them.
- **RSR turns back on when you respawn,** as it was before you died (`Turn back on when you respawn in PvP`, **on by
  default**). Turning off automatic healing or healing as a non-healer holds in PvP too.
- **Barrier and damage taken count.** The Low HP targeting type and the finishing Limit Breaks count both for the
  target: an enemy under Rampart is not hit before a vulnerable one that falls sooner.
- **Chain Stratagem and Phantom Dart go on the enemy most of your party attacks,** without waiting for a target under
  Guard; an enemy whose Guard is halved can be attacked with every action.
- **Enemies that strike back.** One under Nebula, Chiten or Wreath of Ice is attacked when the hit kills, or - except
  Chiten - when nobody else is in reach and the hit takes more than it costs you.
- **Zantetsuken** leaves out an enemy whose barrier would let them survive it and takes another one with Kuzushi.
- **Full Swing against Guard.** Full Swing strips Guard from any enemy in reach; Guard keeps that enemy in place, so
  no ranged party member has to be near.
- **Bravery** goes to whoever of your party the most enemies are attacking, or to you while nobody is attacked.
- **Smite, Swift and Holy Sheltron.** Smite goes by default at 50 % of the target's HP; Swift waits until an enemy
  targets you; Holy Sheltron also goes while an enemy targets you from afar.
- **Limit Breaks that choose their moment.** Southern Cross saves a member in danger, otherwise strikes or heals where
  it brings more; Summon Bahamut appears among enemies, Summon Phoenix among your party; Advent of Chocobastion goes
  once an enemy is within reach of Star Prism.
- **Eventide and Sky High.** Eventide goes for damage only where it strikes enough enemies to pay for your HP,
  otherwise it is kept for when Guard cannot save you; Sky High waits until an enemy targets you or two stand in its
  reach.
- **Defensive actions go whenever an enemy targets you or a party member,** such as Radiant Aegis, Arcane Crest,
  Forte, Heart of Corundum or Stoneskin II, onto the member most enemies target, also with a living healer in the
  party. Rampart waits until your HP are falling fast.
- **Viper.** Snake Scales goes when an enemy targets you and one stands close enough for Backlash, and Backlash is
  pressed as soon as waiting gains nothing more. You keep attacking under Hardened Scales. Rattling Coil waits until
  both charges of Uncoiled Fury are spent.
- **Samurai.** Hissatsu: Chiten waits for an enemy that targets you once your limit gauge is full, because Zantetsuken
  needs its mark. Mineuchi also goes on a target without Kuzushi when it will be ready again before the next Chiten.
- **Reaper.** Perfectio does not run out unused when no enemy drops below its threshold. A moving Reaper keeps the
  last stack of Enshrouded for Communio while Harvest Moon can fill the gap, and Harvest Moon keeps one charge for a
  target below half HP or out of melee reach. Plentiful Harvest and Tenebrae Lemurum are lined up with Death Warrant.
- **Dragoon.** Nastrond waits until Life of the Dragon is about to end instead of cutting it short, so your strongest
  attacks get its bonus. Horrid Roar goes when an enemy it reaches targets you, and Chaotic Spring when you need its
  healing.
- **Monk.** Riddle of Earth starts when an enemy attacks you, and Earth's Reply waits while the damage you take still
  raises it. Wind's Reply is followed by Fire's Reply so Pressure Point lands, Rising Phoenix keeps a charge for
  Phantom Rush, and Thunderclap shields you or an attacked party member within your leap distance.
- **Ninja.** Three Mudra goes into Goka Mekkyaku and Hyosho Ranryu before Forked Raiju, Huton shields you when your HP
  are falling towards the critical range, and Meisui heals you instead of the member the target order names. Fuma
  Shuriken keeps its charges for the moments without an enemy in melee range.
- **Tanks.** Paladin uses Shield Smite before Confiteor and the blades, and Intervene within your leap distance.
  Warrior spares his HP in the critical range. Dark Knight draws enemies in with Salted Earth from its full radius and
  heals with Impalement as soon as the healing fits. Gunbreaker lines Rough Divide up with Gnashing Fang and Fated
  Circle and keeps one charge for your own command.
- **Physical ranged.** Bard spends Harmonic Arrow with all four charges or to finish a target, and casts The Warden's
  Paean on himself before an affliction lands. Machinist keeps a charge of Analysis for Drill and fires Scattergun
  early. Dancer: option "Dash with En Avant for damage", **off by default**, and Honing Dance also goes under En
  Avant.
- **Casters.** Black Mage stays in the fire phase while standing instead of alternating with ice, and uses Burst for
  its barrier when his HP is falling. Summoner keeps using Necrotize during Bahamut and Phoenix. Red Mage opens his
  melee combo with Corps-a-corps when already in reach. Pictomancer uses Holy in White when its heal is missing, keeps
  Comet in Black while moving, and shares his barrier with Tempera Grassa.
- **Healers.** White Mage uses both charges of Cure II, and Aquaveil also goes to party members (**on by default**)
  and shields whoever is about to fall. Scholar casts Biolysis between two Expedients, spreads his barrier with
  Deployment Tactics, and calls Seraph for a single hurt member. Astrologian keeps a charge of Double Cast for
  healing. Sage moves Kardia to the member under attack.
- **PvP: one light hit no longer triggers Guard.** The look-ahead behind Guard, Recuperate and the heal thresholds now reacts to repeated hits, or
  to one that would leave you to be healed if it came again, as it already does in PvE.
- **Gunbreaker in PvP keeps attacking when a follow-up is switched off.**

## Beastmaster and the Crucible

- **Beastmaster calls its familiars by the situation and by what you have.** Among the ready battlehorns the familiar
  whose Trick brings least against the enemies in combat around your target is called first, so an area familiar on a
  pack keeps the long stint until a horn is back. With 100 familiar TP in the gauge at the call the strongest Trick
  comes first, as a short fight holds only one. The Chimera stays while enemies stand in its Deep Freeze and its Trick,
  which hits them harder, goes before the axes. When your health is falling below the line at which RSR heals you
  with abilities, a familiar that heals you (Digest, Blood Drain) or protects you (Tempered Release or Borrow) is
  called first, one that does neither leaves by Parting Blow for it, a healing one stays out while the danger lasts,
  and Scaleskin goes up when a magic hit reaches you or an enemy attacking you is known to hit with magic, as its
  barrier takes magic only. Only the familiars on your horns and only the actions you have at your level count. New
  option "Choose the battlehorn by the situation", on by default.
- **Beastmaster no longer keeps a familiar out for good.** A horn set to Borrow before level 22, or to "Neither", never
  spent One with Nature, and Parting Blow waited for it: the familiar stayed and the other horns sat idle. A horn now waits
  only for the action it spends One with Nature on, and Borrow that cannot come yet is Tempered Release.
- **Beastmaster no longer rushes back into danger for a finisher.** Shield Charge, Brutal Rage and Hawkish Talons carry
  you to the target from up to 20 and 25 yalms; they now keep to "Only use damaging gap closers within this distance"
  (3 yalms by default) and check the landing point. Risen Fall, the same 1,200 without the rush, now goes before Brutal
  Rage, and Calamity before Hawkish Talons unless the rush reaches more enemies.
- **A battlehorn no longer pushes back your next weaponskill.** Its 1 s summon starts where it ends before the half
  second kept free ahead of the GCD, or when the horn comes up late: the familiar out deals more than the fraction of
  a GCD it costs; when you are in danger a healing or protecting familiar still comes at once. A horn is called in the
  seconds before an area hits your spot too, as a broken one costs no GCD; Parting Blow waits instead when you are
  likely to be walking at the moment the next familiar could be called.
- **Soul Crush interrupts.** It goes to a caster whose cast can be interrupted first: 1,000 instead of 300, and 100 TP. On
  a Crucible board RSR keeps it while an enemy fights whose kind is known to cast such a spell, and spends it as damage
  only once its kinship would go anyway.
- **Beastmaster: protection before the TP.** In danger, a Release that stops your attackers, heals or protects, and then
  Beastskin and Seedsower, go before axes and Trick. At the pull a Release that stops the pack does too.
- **Beastmaster: your TP go where the combos hit hardest.** A combo's extra damage is a multiple of the skill that
  completes it, so the weaker of axe and Trick opens and the stronger completes. RSR works out from both gauges, the
  standing heart and the recasts whether an axe, a finisher, Trick, Rally or Rallying Cheer comes next. Modelled
  against always turning the Inner Compass clockwise, your TP deal 5 to 26 % more, by level and number of enemies.
- **Beastmaster captures familiars you do not have yet.** On the last weaponskill before such an enemy falls, Capture
  marks it at the least HP it will have alive; the lower its HP when marked, the likelier the pact. It recognises the
  beast from the game data and asks the game's familiar list, so a familiar you have is never tried again. New option
  "Capture familiars you do not have yet", on by default; it costs one weaponskill per attempt. Only your own Interest
  Captured mark blocks it, not another player's.
- **Beastmaster no longer sends a familiar away with nobody to follow.** In combat a horn's 90 s start only when its
  familiar retreats, so the horn of the familiar out is never its replacement. Parting Blow, and a Tempered Release
  after which the familiar leaves (Wespe's Final Sting), now go only when another horn's familiar is ready; until then
  the familiar keeps fighting. "Only use Snarl and Challenge on Last Horn" reads the same: no other horn ready.
- **Beastmaster counts a stopped enemy as protection, an element-only shield only where it fits.** In a danger, a
  familiar whose Tempered Release stops the enemies it reaches - Stun (War Cry), Petrification (Petribreath), Deep
  Freeze (The Ram's Voice) - is called like one that protects, when the enemies that attack you are all within its
  reach, none a boss and, for the stun, none stunned since its last immunity; a single enemy counts when it is known
  to be open to it. Strut (earth) and Formic Pheromones (water, earth, ice) count as protection only on the Crucible
  boards, against enemies that strike with those elements, when no familiar that heals or protects is available. A
  Release that deals damage over time to the party (Hypodermic Hustle) waits while you, or a member it reaches, are in
  danger.
- **A dungeon's danger is remembered (Beastmaster).** Where a danger came, RSR keeps the area and the highest
  level it came at (`DangerousAreas.json`, tab `Dangerous areas`). Entering it again at that level or lower,
  the battlehorns take one more familiar that heals or protects from the first pull, not only after the first
  danger of the run.
- **A familiar sent off is no longer counted as fallen (Crucible).** Its object reads as dead while it
  leaves; RSR took that for a fall, so the largest loss of one use stood at a familiar's full HP after the first
  retreat, and the reserve for the final fight, the campsite, the feed and the route hint all weighed with it.
- **A familiar that could fall in this fight counts last (Crucible).** On the horn screen a familiar whose HP do
  not exceed the largest loss of one use on this board no longer counts as one that heals or protects, and plans
  with familiars that outlast their use come before more damage.
- **A healing familiar stays while you could not outlast its absence (alone).** With no healer alive, a familiar whose
  Trick heals you is no longer sent off for the next horn while, without its healing - your HP and barrier against the
  damage per second the enemies deal - you would fall before the enemies do or before another healing familiar's horn
  is back. In danger, a horn that would be sent off again at once is no longer called when a healing or protecting one
  is back within a GCD - RSR waits for that one, as another familiar would spend its horn for 90 s -, and the danger
  counts before the pull too. When it leaves because another healing familiar's horn is back, that one comes next:
  while you would fall before the enemies, a familiar whose Trick heals is called before the others, instead of after
  a short stint of one that does not heal. Under the same condition a familiar that neither heals nor protects makes
  way for one whose Trick heals as soon as that horn is ready - after it has spent One with Nature, or with Final
  Sting -, not only once your forecast health is under the line.
- **The familiar's Beast Potion by its loss per second (Crucible).** The Beast Potion for the familiar also reads its
  measured loss per second while enemies attack it, over a GCD's lead, not only its largest hit: several small hits
  can fell it before one large one shows.
- **Final Sting instead of Parting Blow when the wasp makes way in danger.** In danger a familiar that neither
  heals nor protects leaves for one that does; the wasp left by Parting Blow (1,000 potency) while its Final
  Sting (2,000 to 3,000, and Lingering Vantage for the next Parting Blow) was ready and retreats it the same
  way. It now leaves with Final Sting.
- **Final Sting before the last fight of a board ends.** Final Sting waits for another horn to be ready, so you are
  never left without a familiar. In a board's final fight it goes shortly before the enemies fall when no other horn
  would be back before then, so the Vespula fights on until that moment; held, it was lost, and after that fight no
  horn is needed. Parting Blow goes in the same last seconds, unless the familiar covers you or its Trick is needed.
- **The gauge is read where the game keeps it.** TP, the familiar's TP, the active horn, the compass,
  the combo count, Kinship and the instincts now come from the gauge layout Dalamud ships, not from a copy
  with fixed offsets. After a patch that moves them, the Beastmaster keeps choosing axes, horns and combos
  from the right values as soon as Dalamud updates.
- **Snarl and Challenge where the fight takes place (Crucible).** The two have recasts of their own (15 s each), and
  an enemy walks to whoever holds it while the familiar barely moves. Whoever holds after a swap holds until the
  relief that really comes: after you pulled an enemy, until it has arrived - by the slowest approach measured for
  that kind in the area, else the slowest of another kind there - and the familiar can take it over within your reach,
  or with the familiar too far away until the target dies; without a known time to kill there is no pull. No Snarl
  goes onto a familiar whose damage taken per second while holding, over that time, or its largest hit would fell it;
  Challenge takes the enemies back only when you would stay above your HP floor, and Snarl goes when you would not but
  the familiar would. When neither would - its next loss would fell the familiar and you would not hold your HP above
  `Your HP floor` until Snarl is ready again -, Snarl goes and the familiar takes it all. Rates are measured per
  fight, per familiar, and fall back to the enemies' measured damage before one has held for a GCD. Several attackers
  landing together count: each enemy's largest loss within a GCD, on you and on your familiar (or that of its kind in
  the area), is summed over the enemies attacking, for Challenge, Snarl and the familiar's potion, where one potion
  can cover the sum.
- **Challenge brings your target to you (Crucible).** When the familiar holds your target out of your reach and you
  came no closer for a GCD, Challenge pulls it to you. A Snarl by your thresholds waits while that pull is open and
  does not send your target out of your reach unless the familiar stands within reach of you or of the target. An enemy
  kind that does not come closer after a pull, or stays by you after a Snarl, ends the pull or the hold for that kind
  in the area; the trace says so ("pull-in: ...", "Snarl check: ...").
- **Familiars by the situation now work.** The familiar catalog was never built: RSR looked for the
  link from a familiar to its actions in the wrong two columns of the game data. Every rule that picks
  a horn by the situation - a healing or protecting familiar when you are in danger, the area familiar
  for the long stint on a pack, Trick by affinity, holding back a familiar whose Release would leave -
  now has the data it reads. Before, only your horn order counted.
- **Battlehorns set for the next fight.** `Set the battlehorns between fights for the next one`, **on by default**:
  out of combat - the server takes no horn change in a fight, measured on 04.11.2026 - RSR puts on your horns the
  familiars you have that suit what comes next. Before a pack the most damage against it, area Tricks and Tempered
  Releases counted by the enemies they reach; before a boss (the nearest enemy you have not fought yet carries a boss
  icon) two familiars that heal or protect you, one while a healer of your party lives, one whose Trick heals among them - below level 18 the familiar out
  makes way for one that heals; after a danger in the area one more, before every fight there. The familiar out keeps
  its horn, horns you changed yourself stay until the next fight ends, and nothing changes while the Bestiary is open
  or in the Crucible. It works once RSR has turned itself off after a fight too, so a long way to the boss does not
  end with the pack's familiars on the horns. `DefenseTrace.log` names every plan and whether the server took it.
- **Between fights, RSR works with RSR off.** The horns on a Crucible board's horn screen, the team
  recommendation, the campsite and shop windows, the horns between fights and the Blue Mage set
  improvement ran only while RSR was on - and RSR turns itself off 30 s after a fight, on an area change
  and in cutscenes, so on a board none of them ever ran. They now run every frame you are loaded, on or
  off, each under its own setting; the horns between fights outside the Crucible need the target lists,
  which RSR builds while it is on or an automatic start is set. Opening the horn screen writes to
  `DefenseTrace.log` whether RSR was on and which game states were set, and the horn screen says when it
  cannot read the coming battle or the team.
- **Capture comes first and is sure to land.** A pact needs the enemy to fall marked, and the mark arrives about 0.6 s
  after Capture goes off. Capture now comes before every other weaponskill as soon as waiting one more could let the
  enemy fall before that mark arrives - judged by the largest drop in health it has taken within that time, counted
  from its full health, or by the largest drop any enemy in the area took in that time, killing blows included - but
  not kills by other players nearby -, or by its time to kill - with the landing measured from your own presses. Trash
  that falls within seconds is marked with the pull, on the enemy RSR attacks anyway. The mark comes at somewhat more
  HP than at the very last moment, which lowers the chance per attempt a little; a missed mark loses the attempt
  altogether. `DefenseTrace.log` gives the reason, when the mark arrived and at how much HP, whether RSR or you
  pressed it, whether the enemy fell marked and whether the pact came - judged once the enemy's body is gone, as the
  game enters a pact a moment after the fall. The time to kill is now counted from the moment it is read for every
  rule that uses it, as Six-sided Star's last-hit check. Capture goes once more on a marked beast just before it
  falls, at the lower HP it has then; the first, safe mark stays. If the game does not take the second one, RSR stops
  using it for the session.
- **A pack that comes at you is stopped first.** With no tank alive beside you, when a pack of two or more enemies is
  fighting and a familiar on a ready horn has a Tempered Release that stops them all (War Cry, Petribreath, The Ram's
  Voice), RSR calls that familiar first, before any danger and whatever your horn order says. Before, the order
  decided between equal familiars: the Raptor came first, spent its Release on damage, and when the pack had you in
  danger 1.5 s later War Cry was in the shared recast. With a tank, only enemies that target you count.
- **The most dangerous enemy first when you fight alone.** As a Beastmaster or a Blue Mage with no tank and no healer
  alive in your party, RSR attacks first the enemy whose danger per second is largest against its HP, whatever your
  targeting setting: the damage it has dealt to you and your party in this fight per second, a hit it is casting at
  you with the size RSR has learned for it, and for an enemy that heals the others, the damage its heals let them
  deal. One raising a fallen enemy counts with the damage of that second life, so it is attacked first while it can
  still fall before the cast ends (the Lamia in the Medusa fight). Until any enemy has hit, that is the enemy with the
  least HP. The enemy you attack stays your target until another is surely more urgent beyond the measuring error, so
  the target does not jump. The danger counts over the time an enemy fights, not from its first hit: replaying 147
  Crucible battles, you and your familiars take about 4 % less damage. Example: a guard hitting for 30 HP a second
  goes down before six soldiers hitting for 5 each, though each soldier has less HP. With a tank or a healer alive
  your setting applies; a Blue Mage beside you counts as the tank or healer his Aetheric Mimicry makes him. Other jobs
  keep your setting. `DefenseTrace.log` notes each change of the lead.
- **Shield Charge on a pack, Seedsower at once.** Shield Charge hitting more than one enemy goes before Trick and the
  axes instead of after everything else, where a short pull rarely leaves it a slot. It keeps one charge for the way
  to the next pack; in the Crucible and while a boss fights, no pack follows, and every charge goes. It has its own
  reach of 3 yalms, whatever `Only use damaging gap closers within this distance` says, and picks the enemy there
  whose 6 yalms cover the most others; every other gap closer keeps that setting. Seedsower goes out as soon as Borrow
  grants it. `DefenseTrace.log` counts Shield Charge, Borrow and every Beast Mode action per fight, by RSR or by hand,
  with how long Shield Charge stood ready with several enemies in range, and names the reason when it stands ready and
  does not go.
- **A horn waits for the enemies that come later (Crucible).** RSR now reads every fight of the
  boards from the game data: its enemies and their weaknesses, and which weakness each familiar's
  Trick and Tempered Release hits. In a fight where enemies join later - the Soulless one calls her
  succubi after about 45 s - a familiar that hits only their weakness is kept on its horn while
  another horn is ready, and called first once they appear (after danger and stopping a pack). On
  04.11.2026 the Raptor's fire went to the boss 40 s before the fire-weak succubi came. With
  `Choose the battlehorn by the situation` on. `DefenseTrace.log` says on entering a board whether the fights
  were read, names each fight with the enemies still to come, and every hold.
- **Weaknesses count, measured (Crucible).** No source states how much more a hit on a weakness deals, so RSR measures
  it on a board: each of your and your familiars' hits carries its element and attack type (your axes and auto-attacks
  strike as slashing, though the action sheet lists no type), and an action's damage on a weak enemy is set against
  its damage on others of the same armour grade. It starts from +27 %, measured on 18 such pairs, so a board's first
  few hits do not swing it. A Trick counts every weak enemy it hits with that bonus when the horn is chosen and on the
  horn screen, and with no tank and healer beside you an enemy whose weakness your damage hits counts as falling that
  much sooner. Before any enemy has hit, the board ranks enemies by the strength and intelligence the game rates them
  with, over their HP. `DefenseTrace.log` names the first measurement on each board.
- **A familiar's worth counts every source of its damage (Crucible).** Its auto-attack (the familiar's own action in
  the game data) carries about a third of its damage, Parting Blow another third, the Release and the Trick the rest.
  The weakness bonus now counts on the share whose source strikes the weakness - auto-attack, Trick, and the Release
  on a horn that uses it - when the horns are chosen, on the horn screen and in the team recommendation. The shares
  are measured from the familiars' hits, and so is how many enemies each area attack of a familiar really hits: areas
  do not count as hitting the whole pack ahead of stronger single hits.
- **A familiar that interrupts, where a fight needs one (Crucible).** RSR remembers over every session which enemy
  kinds on a board cast spells the game marks interruptible (`InterruptibleCasterKinds.json`); the fights
  BossModReborn's Crucible modules name for Soul Crush count from a board's first run on. Before a fight with such a
  kind, a Soulkin familiar on a horn set to Borrow - its Soul Crush interrupts - counts on the horn screen ahead of
  damage, and the team recommendation includes one when a fight of the board needs it.
- **A familiar that lowers the enemies' accuracy by a stated figure protects, after the others (Crucible and
  outside).** Sticky Tongue and Ultrasonics state "Reduces target(s)' accuracy by 10%"; such a Tempered Release counts
  as protection in the danger swap, between fights and on the horn screen only when no familiar that heals, protects
  or stops the enemies is available - on a board only where no enemy resists Blind by the sheet. Slow, Paralysis and
  Blind without a figure still count as damage only.
- **A stunning or petrifying familiar counts only against enemies it can stop (Crucible).** The game
  states for every enemy of the boards which statuses it resists; most elites and every final boss shrug
  off a stun. A Tempered Release that stuns, petrifies or deep-freezes no longer counts as protection on
  the horn screen before a fight whose enemies resist it, and is no longer called first at a pull of
  such enemies - before, RSR learned the immunity only after the first try.
- **Challenge only when the familiar could fall (Crucible).** A familiar retreating after Parting
  Blow shows 0 HP for a moment; that no longer counts as the largest hit of the fight, so Challenge no
  longer takes the damage back from a familiar at full HP every 15 s, and no Beast Potion goes into a
  full familiar.
- **The only interrupter kept for a later battle (Crucible).** When the team holds exactly one Soulkin familiar
  (Soul Crush over Borrow, the board's only interrupt), a horn spends One with Nature on Borrow, and a battle still
  reachable on the board's ways has an enemy kind seen casting interruptibly while the one about to start has none, the
  horn screen keeps it back like the final fight's healers - by the same measure, as long as the horns fill.
- **Healers kept for the final fight (Crucible).** Before any fight but the board's final, the familiars
  that heal or protect in the plan the final would get sit out when one more use as costly as the largest
  measured on the board would leave them too little for the final - as long as the horns still fill and
  this fight gets as many that heal or protect as it needs. The horn screen now chooses with the HP each
  familiar really has: the team list in the game takes a fight's losses over only when the next fight
  begins, so RSR keeps the HP each familiar left its last fight with. Those healers also take no Snarl in
  an earlier fight while they are that short - under Snarl a familiar takes all that was yours, and only
  items and the campsite give its HP back - unless your HP are at the floor; and at a campsite they rest
  first.
- **No Snarl on a familiar that is leaving (Crucible).** After Parting Blow, or a Release the familiar
  leaves after, Snarl waits for the familiar that follows instead of covering you for the last few
  seconds and holding its recast from the next one.
- **Danger counts the hits on your familiar (Beastmaster, Blue Mage alone).** With no tank and healer
  beside you, an enemy's danger counts its hits on your familiar too - under Snarl it takes all of
  them -, and an enemy that has not hit yet counts with the danger estimated from those that have
  (in the Crucible scaled by the game's ratings), instead of falling behind any measured enemy.
- **The board's items that keep you and your familiar alive (Crucible).** With `Use the board's items that keep you
  and your familiar alive (Crucible only)`, **on by default**, RSR uses, one at a time: below `Use HP potions below
  this HP` in combat the Beast Potion or Crucible Ash that lifts you back to that line with the least (the board locks
  normal potions); an antidote or eye drops against poison or blindness on you - while an item bonus stands and you
  carry the way, the eye drops stay, as Blind only lowers your accuracy; below your potion line, where each heals a
  quarter of your HP while its ailment stands, they go before a healing item that still works later; a Beastmaster
  Reraiser while no Reraise stands, the stronger first - only against a boss once Reraise is seen to go without a
  fall; Temporal Sand out of combat while no Sandstill stands; a Beast Potion Kit against a boss; against an announced
  hit on you the Tome of the Impervious (physical), Crucible Tannin, or the Tome of Reflection (magic) only once
  Reflect is measured to turn away as large a share of magic hits as the tannin mitigates - in the recorded fights it
  turned away none of 19, so until then the shop does not buy the tome, and a standing Reflect holds nothing back; for
  your familiar, when it holds no more HP than the largest hit it took this fight, the Beast Potion that lifts it
  above that with the least - before any measured hit by its forecast health, as for you, and counting poison where no
  other horn is ready -, never your last healing item, which stays for you - then the same protection when the hit
  could fell it; against the statuses the fight's enemies inflict that take control from you or end in death (read
  from the board's sheets) the soul serum that names one, else a Beast Remedy Kit; against a hit on you whose cast
  carries an element the weakener of that element; a Crucible Needle for your petrified familiar; against a boss a
  Potion of Tempered Constitution. In the final fight, whose items are lost after the run, protection also goes
  whenever an enemy attacks you. Each item's kind and size come from its own text. `DefenseTrace.log` names each use,
  and a slot the game did not take is not tried again in that fight. The Beast Remedy Kit is judged only by an ailment
  that comes after it, not by one that already stood when it was used.
- **The horn screen waits until it is ready (Crucible).** The horn screen first shows the last battle's
  horns and clears them a moment later; RSR took that clearing for your hand and left the horns alone
  for the battle. It now reads the screen only once the field list is built and the battle readable.
- **A familiar for enemies still to come waits from the pull (Crucible).** The battle the horn screen
  named counts until the fight is told, so a familiar that only hits the weakness of enemies that
  come later is held at the pull as well.
- **Goal of a run: Level, Safe win, Score (Crucible).** The team window offers the goals that hold on this board and
  stores your choice (`Goal of a Crucible run (also the three buttons of the team window)`, **Level by default**).
  Level fills every place below the board's cap, or the next board's recommended rank where higher, lowest rank first;
  Safe win plays for a safe win, then the best score, then familiars that still level; Score for the most points.
  Which team size Safe win and Score take stands under "The team size follows the board's measured runs". Once every
  familiar stands on rank 25, Level shrinks the team only as far as the measured losses are carried with one in
  reserve, without Score's risk. On the board every goal plays safe, then for points. Level is offered only while a
  familiar of known rank stands below that limit, Score with no familiar at the board's cap only where a team size
  carries the board's measured losses with one in reserve; otherwise the board plays Safe win. On
  the horn screen a familiar below the board's recommended rank fights only when fewer others live than horns.
- **The true rank of each familiar is read (Crucible).** RSR reads it with the game function's full set of arguments
  and also learns each familiar's rank from the board's result window, rising only.
- **The team (Crucible).** Roles go to familiars the horn choice sends in; against danger a swap takes the lowest
  familiar that fights stronger, measured by HP at its fighting rank. The board's content row is found through the
  condition that names it, so board bonuses, team rank and losses per board count on the board. With the team as
  recommended the window shows "Team ready" instead of Apply.
- **Shop and items: only what gets used (Crucible).** Healing and protection count only the part of the way's demand
  that would take you below the potion line, smoke bombs only what the route would flee from; gear you already wear,
  from any window that lists it, is not recommended. Damage, TP and buff items wait while an item bonus stands, except
  what the final fight's last GCD buys. An elite or final fight never measured counts as a full HP bar, so in a
  board's first run the shop buys healing and the way recommends the rest for it; any other one counts as the board's
  heaviest.
- **The next horn comes first (Crucible)** after a familiar leaves, ahead of other abilities.
- **The way shows when it is settled (Crucible)**: only once no window of the board is open (shop, treasure, loot
  after a fight, campsite, result, team screen) and you can move, back on the board after a fight. RSR reads the space
  you stand on from the board itself: the window closes when you leave the fork, and shop, campsite and item advice
  count only the way you are on.
- **What to take from a treasure (Crucible).** `Recommend what to take from a Crucible treasure or spoils`, **on by
  default**: while a treasure is open, a window names the offer to take and why, in the order of the shop
  recommendation with no price - a second life, cover against a deadly status of the board, the gear that
  leaves you the most HP after a stretch of fights, cover against the other statuses, healing, then
  protective items; when none adds safety a damage item or buff, never gear that harms you. `Take` takes
  it; with a Thief's Knife the window stays open for the second pick.
- **The board's damage items and buffs (Crucible).** With `Use the board's damage items and buffs: each in the fight
  where it does the most, all of them in the final fight (Crucible only)`, **on by default**, RSR throws a fang or
  Celestial Sand on your target in the fight where it does the most (see "Crucible items are spent over the whole
  board" and "Damage items go where they spare you the most HP"). An enemy weak to its element counts the measured
  weakness bonus more. In the final fight - the board's items are lost after the run - it also uses on you every
  potion or item that grants you a status (strength, magic, intensity, evasion, haste, TP, Life Siphon), never one
  that inflicts a status on you. A potion that raises your damage waits until an enemy stands within your reach and
  you do not have to leave your spot, the evasion potion until an enemy attacks you. Beastskin goes when you have to
  take damage, or for its critical hits before it runs out.
- **Quelling Wave against a water weakness (Crucible).** On a board Quelling Wave now goes before the axe
  combo when the target is weak to water and its potency with the measured weakness bonus beats the
  combo's mean step; elsewhere it stays the filler for when no axe reaches the target.
- **The horns on the Crucible's horn screen.** The game asks for the horns before each battle on a
  board and keeps none from the last. With `Set the battlehorns between fights for the next one` (on
  by default) RSR now picks from your team for the battle about to start - the final fight counts as a
  boss, the pack is the battle's enemies, a familiar that hits their weakness counts the measured bonus,
  among equals the one with more HP left - and clicks them in one at a time. Picked by hand there,
  your horns stay; you start the battle.
- **A recommended team on the Crucible's team screen.** While you pick a board's team as a beastmaster, a small window
  `RSR - Crucible team` lists the team RSR recommends for that board - as many as it holds: two that heal or protect
  you, then those that hit the weaknesses of the most enemies across the board's fights - with the reason for each and
  who would leave. No place is kept for knockbacks, which cost next to no HP. Its `Apply` button changes the team one
  familiar at a time; nothing changes without the click, and you confirm the team yourself.
- **Who rests with you at a Crucible campsite.** A rest shares its healing - alone you recover 90% of
  your HP, with one familiar each 45%, with two each 30%. With `Pick who rests with you at a Crucible
  campsite (Crucible only)`, **on by default**, RSR selects familiars while your HP after the rest still
  carry the heaviest way to the next campsite (see "More familiars rest with you at a campsite"); then as many as bring them the most HP, up
  to what the campsite allows: those not fallen, not at full HP and not fed (resting ends a feed), the
  most hurt first. It reads the share from the game's prompt once it is open. A selection you change
  by hand stays; resting or leaving is your click. A window `RSR - Crucible campsite` now shows that
  selection and why, and how many may rest comes from the game data (each campsite of the board has its
  own limit).
- **The last campsite before the final fight recommends whom to rest for it.** RSR reads each board's
  spaces and the ways between them from the game data and knows the last battle you went into, so it
  sees when no further campsite can come before the boss. There the campsite window recommends who
  should rest for the final fight - the familiars that heal or protect in RSR's plan for it first, then
  the rest of that plan, then the most hurt - as many as the campsite takes, with the HP you come out
  with; `Apply` selects them, resting stays your click.
- **Which way to take on a Crucible board.** With `Recommend which way to take on a Crucible board`,
  **on by default**, a window `RSR - Crucible route` shows between fights, at the next fork, each way by
  its space (campsite, shop, treasure, random, enemy, elite) and where its next fight leaves you and the
  healers of RSR's final-fight plan - from the measured load of a fight, your own healing, the healing
  items you hold and what a campsite restores - whether that is safe (one more heaviest fight in reserve,
  no final healer short), and which way it recommends: among safe ways the one with items, else the one
  that leaves you the most HP. It follows the run space by space (the battle at the horn screen, the
  campsite, shop or treasure window that opens) and computes one stretch ahead, again on every space.
- **No clicks while you feed a familiar.** The game shows the familiar window when feed is given too;
  RSR no longer reads it as a campsite there and clicks nothing. Its window names the familiar the feed
  was meant for.
- **What to buy in a Crucible shop.** With `Recommend what to buy in a Crucible shop (Crucible only)`, **on by
  default**, a small window `RSR - Crucible shop` lists what to buy and why while a board's shop is open, safety first
  as far as your tokens and slots go: a second life while you hold none; cover against each status of the board's
  fights that ends in death (Doom); cover against the board's other statuses that take control; then, until a fight is
  measured, protective gear by the effective HP it gives you, healing items, protective items, and from then on gear,
  healing items and protective items together on one scale ("The shop weighs gear and items on one scale"). Never
  feed, never gear that harms you (such as Thunder Axe or Wind Mask). A piece that slows you says so. `Buy` buys the
  list row by row; when the game asks, your answer decides. Without the click RSR buys nothing. What the shop sells,
  and that it never sells for nothing, stands under "The shop sells for you (Crucible)".
- **Feed for the final fight.** Below the shop list the window recommends one feed for each familiar of
  RSR's plan for the final fight - healers and protectors first - from the feed on offer that suits its
  kin, by how much longer it keeps the familiar standing there: maximum HP, HP restored on eating,
  less damage taken, less physical or magic vulnerability against the final enemies' strength and
  intelligence; at a tie more damage. Never feed that harms its eater. It says whether the tokens the
  list leaves pay for it and whether a campsite can still come (resting there ends a feed). You buy and
  feed it yourself.
- **Snarl and Challenge are on by default (Crucible).** Without a tank the enemies attack only you, and your fall ends
  the run, while a fallen familiar costs only that familiar. `Use Snarl and Challenge based on your HP and your
  familiar's HP (Crucible only)` is now **on by default**, and so is `Only use Snarl and Challenge on Last Horn`:
  Snarl goes on the last horn only - except at your HP floor or before an enemy blows up next to you, where it goes on
  every horn. Challenge comes on every horn as soon as the familiar would fall before Challenge is ready again - by
  its measured loss while holding, at least its largest hit in this fight - and you would stay above your HP floor,
  since a fallen familiar misses every fight left on the board, and it brings your target to you when the familiar
  holds it out of your reach. On the other horns no Snarl relieves you afterwards, so that pull goes only while your
  HP carry the target until it dies. Snarl against status 2552 follows both settings and spares a Snarl for the final
  fight like the other Snarl path.
- **A familiar that covers you stays (Crucible).** After Snarl - pressed by you or by `Use Snarl and
  Challenge …` - the familiar takes all damage meant for you for 45 s. RSR no longer sends it off with
  Parting Blow, or with a Tempered Release after which it leaves, to call the next horn while that cover
  lasts; the cover ends with its time, with Challenge or with the familiar's fall. The next horn comes
  up to 45 s later. `DefenseTrace.log` notes the hold once per cover.
- **A familiar left out after a fight goes before the next one.** A familiar that ended a fight without One with
  Nature stayed out until the next pull, left there by Parting Blow, and only the call after it brought a Release or
  Borrow. Out of combat, RSR now sends it away with the pet command Away – a retreat outside of combat starts no recast
  – and calls the next familiar with One with Nature before the pull. The pull opens with its Release or Borrow, and
  all three horns can be set for the next fight. Not for the familiar of your Kinship, and only from level 18, where a
  call grants One with Nature. If the game refuses the command or the familiar stays out, RSR writes it to
  `DefenseTrace.log` and keeps the old order. Not on a Crucible board: its horn screen sets the horns before every
  fight, and the familiar out goes with them.
- **Gauge is no longer used.** Its answer does not count the beast's HP: two Chimeras answered "not easy" at full HP
  and at 6 and 7 %. The stage is the beast's own difficulty, and the best moment to mark is the last safe one at every
  stage, so no rule needs it.
- **Leaving a board is not a change of the horns by hand.** The game clears the horns after each fight on a board; RSR
  saw the cleared horns on leaving as your change, wrote "battlehorns changed by hand to ..." with empty horns after every board and set
  no familiars until the next fight ended, so a fight outside right after a board began with empty horns. RSR now
  follows the horns on the board without judging them.  Since 7.58 the game puts the horns from before the board
  back when you leave; that first change shows exactly them and is not taken as yours either.
- **A familiar leaves only when the next one can follow.** After Parting Blow a familiar takes about 2.3 s to be gone, and
  the next horn - a 1 s cast - can only begin early in a GCD and while you stand. A blow late in a GCD left you 4.1 s
  without a familiar instead of 2.5 s, and when you walked after it, up to 12 s. In the cycle RSR now sends a familiar
  off only while a horn's cast could begin, and, for one GCD at most, waits for the moment from which the next familiar
  comes as early; until then the one out fights on. In danger nothing changes. The trace names each relief's length.
- **An easy way is recognised by what you actually lose.** Whether your HP carry the way to the final fight - the test
  behind keeping the no-item, no-spending, no-gear, no-rest and no-feeding bonuses - summed the raw damage of each
  fight, with none of the healing your familiars give you; at the start of a board that sum was always more than your
  HP. RSR now learns per fight what you lose and how deep you fall below its start, with your familiars' healing and
  without your own items, and the way carries when you would stay above "Use HP potions below this HP" in every fight
  ahead. By your runs of 11.11 that holds before the final fight - on board 1 from about 52 % HP, on board 2 from about
  88 %: there rest, feed and purchases are not needed. Where the way ahead is heavier, RSR decides as before. The
  route recommendation counts each fight the same way and asks that you live through every fight on a way, not only
  that the sum after the final fight is above zero; a way with more fights is no longer called unsafe for damage your
  familiars heal.
- **A Reraiser goes in every run.** Leaving a board takes Reraise with it, and RSR read that as Reraise running out on
  its own: from the second run of a session on, it kept every Reraiser for a boss - on 11.11 from the pick-up to the
  final fight of board 2, through both elite fights. Reraise is now followed in every frame, RSR on or off ("Turn off
  when you die" must not hide the fall), and judged only within one run and without a break. Once the final fight is
  over RSR uses no item any more.
- **The route knows where you stand after a random space.** A fight on a random space is listed in the game's data
  only as what that space can become; RSR did not find it and went on counting from the space before - the fight still
  ahead, a campsite still possible - until the next fixed fight. Windows are now placed on the first fitting space on
  the ways ahead, also past a space whose window RSR did not see.
- **A way is not unsafe for a healer that is full.** "Safe" asks that the weakest healer of the final fight's plan
  outlasts one use. When a use cost more than the smallest healer holds (522 against 521 HP on 11.11) no way could be
  safe, and the route fell back to the campsite. A full healer now counts: no way brings it more. The same holds for
  the advice to walk on without a rest; feed is still recommended then, since it raises what the healer holds. The
  healers' HP are the measured ones - the game's team window shows a fight's losses only when the next fight starts.
- **The maximum-HP potion does not replace the last heal.** Against a boss the Potion of Tempered Constitution goes
  before a healing item. Not any more before the heal for your familiar, and not once the final fight ends within a
  GCD: there it raised the maximum the heal was to fill, and the bonus for full HP was lost with the item bonus.
- **The board's score counts.** Remnants and familiar EXP grow with the score the board gives after its final fight.
  While no item has been used in the run (the bonus "Sparsamkeit", 750 points) and your HP carry the heaviest way to the
  final fight with the loads RSR learned, items that guard against no present danger stay in the inventory: Temporal
  Sand, a Reraiser, the Auto-potion against a boss, maximum HP against a boss, damage items, tomes and buffs, healing no
  fight needs. Healing below your potion line, cures, protection against an announced hit and the familiar's care go
  as before, and once an item has gone everything does. Among safe ways the route takes the one with more points (an
  enemy space 250, an elite space 800), then, while the bonus stands, the one safe without items. The trace names when
  items are kept, when they go again and when the bonus falls.
- **The team size follows the board's measured runs.** A team of 6 or 7, 4 or 5, or 1 to 3 familiars gives 1,250,
  2,500 or 4,250 points ("In Unterzahl"). Each board keeps its last five runs; a run counts as won only when its final
  fight ends on the board with you alive. A size's odds are the share of those runs its fighters' health carries;
  Score takes, among sizes winning more than half, the most points in a won run. Each size is its own best team: every
  role filled - two that heal or protect, one of each kin a mechanic of the board asks for, one familiar may do both -,
  then the most health. A weakness nobody hits no longer fixes a place; it makes the fights against its enemies longer,
  and the measured losses count that much more. Safe win shrinks only to a size a finished run without a fall measured
  to carry and fills places behind the roles with familiars still below the level limit while the team stays measured
  safe. After a run lost with a small team, RSR takes no team of that size or smaller for points while that run is among
  the last five; Safe win does so after any lost run. Until a run on the board was measured it recommends the full
  team; the window and a trace line say which size and why.
- **Healers are held back for the final fight by what the fight at hand costs.** The reserve measured with the largest
  loss of any use on the board - 500 HP after one run - and from then on kept the final fight's healers off the horns
  from the first fight, which costs a familiar 187 HP at most; in 17 of 25 horn screens familiars were held. RSR now
  learns per fight the most a use cost a familiar there: a healer goes on a horn when, after a use in the fight at hand,
  it still holds a use in the final fight.
- **Ten items held count as well, and the run ends at full HP where it can.** On boards 2 to 5 ten crucible items held
  at the end give 1,000 points ("Sammelleidenschaft"); with ten in the inventory, items that guard against no present
  danger now stay there as for the no-item bonus, while your HP carry the way. Once no item bonus is at stake, the
  healing left in the final fight takes, just before its last enemy falls, the smallest item that brings you to full:
  250 points for full HP ("Unversehrter Bändiger") and the HP the score counts. Before that, when every other familiar
  of the team stands at full HP, a Beast Potion brings the familiar out to full for 1,000 points ("Unversehrte
  Bestien"), where those outweigh the item bonuses the use costs. The points of every bonus are read from
  the game's data for the board you are on. Each Crucible window, the score at the end among them, is written to
  `DefenseTrace.log` once per run with its values.
- **Protection items only against a hit that would hurt.** While an item bonus is kept and your HP carry the way, a
  protection or element item goes against an announced hit only when the hit, by its measured size, would take you
  below your potion line, or when its size was never measured. On board 1 the Tome of the Impervious went at 78 % HP
  and the Wildfire Weakener at 63 %, against hits that never took more than 17 % of your HP, and each cost the no-item
  bonus. The same rule protects the familiar against a measured aimed hit, and gear sold off does not revive an
  empty-handed bonus already lost.
- **The shop and the treasure keep their bonuses too.** While nothing has been bought in the run ("Geizhals", 500) and
  your HP with the healing you hold carry the heaviest way to the final fight, the shop recommends only cover against a
  status that kills whatever your HP, such as Doom on board 2. While no beast gear has come in the run ("Mit leeren
  Händen", 750), the treasure recommends the best offer without gear, when there is one.
- **Rest and feed only where the run needs them.** While no rest has been taken ("Schlaflose Nächte", 1,000) and the
  run needs none - your HP and healing held carry the heaviest way to the final fight, and the weakest final healer
  has more than a use - the campsite window advises walking on and selects nobody. Leaving a campsite without resting
  keeps the bonus. While no familiar has been fed ("Heilfasten", 750) under the same condition, the shop recommends no
  feed.
- **The horn choice learns from the fight.** RSR measures per fight and familiar the damage of its Trick and Release
  hits against their potency, summed over every session - per hit, so it does not matter how long a familiar was out.
  The horn screen corrects a familiar's estimate by how that measure stands against what the estimate expects of the
  same two sources - its auto-attack and Parting Blow keep the estimate -, compared with the others measured in the
  same fight: a familiar that strikes a weakness the estimate does not credit it with rises, one below the board's
  rank falls. A familiar never measured keeps its estimate. The learned values show in the tab "Crucible familiars".
- **Learned Crucible values follow the familiars' rank.** Your load per fight, your net loss and deepest dip, the
  familiars' loss per run, use and fight, and each familiar's damage per potency are also learned per rank step: the
  team's mean rank, each familiar at its synced rank and at most the board's sync rank, read from the team window on
  entering a board and before every fight (line "crucible team rank" in `DefenseTrace.log`). RSR reads the nearest
  measured steps at or below your team's, until they hold two runs; with fewer, or with the rank unread, it reads the
  heaviest over all runs as before. Once your familiars are stronger, a board they made easier stops counting as hard:
  rests, purchases and familiars that only the runs with the weaker team needed drop away. The horn choice weighs each
  familiar by its hits at its current rank. The learned tables show a column for the rank.
- **The route window says left or right, and why.** At a fork it names each way by its side as seen from the start
  towards the final boss, with the spaces up to where the ways meet again, and weighs them up to the next campsite or
  the boss after that: your HP and your final fight's healers' HP there, and what the other way would have brought. It
  appears once the fight of the space you stand on is over, not before it.
- **A treasure shows every offer with its reason.** Gear and items are weighed on one scale: the share of your HP each
  brings over the fights left on the shortest way to the boss – what gear prevents and its extra healing on the potions
  you hold as far as you can still need it, what an item heals or wards off once. What the scale does not count (movement, haste, block, critical
  hits) is named. Names are shown in your client's language.
- **The shop reads 1,000 tokens and more in every client language**, whatever separates the thousands.
- **The shop no longer recommends gear you already wear.** A shop lists it again and the game refuses the purchase; a
  piece taken from a treasure on the board counts as worn.
- **Feed only for free feed slots, and only when it helps.** RSR reads each familiar's feed slots from the familiar
  window whenever it shows and recommends feed for free slots only, and only feed that adds effective HP, or damage
  after those. Piece by piece, the healers and protectors of the final fight's plan come first, each piece where it
  helps most; while you feed, the window names the eater by the same rule, so following the shop's list in its order
  gives the same names there. Familiars are named with their HP as the familiar window shows them (Kolibri 374/487).
- **The final fight's plan is the final fight's choice.** The plan the campsite and the feed prepare is now worked out
  by the very choice the final fight's horn screen makes, again whenever HP, feed or a measured loss change, and feed
  counts in every horn choice on a board (damage dealt, damage taken). A familiar fed for the final fight stays on its
  horn there.
- **Protection is weighed by what it catches.** The shop and treasure scale counted a protective item as your whole
  heaviest fight. On board 1 fights last 61 to 148 s, and the best 30 s held 55 % of the final fight's damage, the five
  hits in a row 48 %. The scale now counts what falls within the item's duration (Blink: its stacks) in the heaviest fight
  measured, with the duration your gear gives it (Ice Shield, Hexed Hat). While you wear or choose a Crimson Ribbon, soul
  serums count as 50 % heals, and the ribbon counts the serums you hold; the Potion of Breathtaking Swiftness counts the
  three Blink it adds to a held Tome of the Impervious.
- **Feral potions under protection.** RSR read no feral potion. It now uses one like its tempered counterpart while
  the gear you wear makes you immune to the status it lays on you: the Umbral Wristlet against Stun, the Crimson
  Ribbon against Petrification and Blind, Silver Specs against Blind. Feral Magic (Nightmare) and Feral Constitution
  (Pollen) have no such gear and stay unused; their HP reserve counts for nothing in the shop.
- **Damage items stop counting overkill.** A fang counted its full potency on every enemy it reached; three shadow mites
  with 522 HP took 1,304 to 1,600 each. RSR now measures what its damage items deal per potency on their hits and counts
  each enemy at most at its HP left - in a fight ahead at the most HP it saw that kind with -, so an item waits for the
  fight where it is not wasted.
- **Damage items go where they spare you the most HP.** Where RSR knows the fights' loads, a damage item is weighed by
  the load it spares: the load a fight can still cost you times the share of the enemies' HP the item takes. In the fight
  in progress that is its learned load less what it cost you so far; in a fight ahead its learned load. Potency on a
  harmless enemy with many HP spares nothing, so items no longer wait for the final fight by default. Without a learned
  load, the damage per potency or a kind's HP, potency decides as before.
- **Kill stacks count once RSR has seen them.** With Demonic Armor a kill grants a stack of High Wire (5 % less damage
  taken, up to four). A damage item that kills now also counts what its stacks spare you in the rest of the fight - but
  only after RSR has seen, in this session, that a kill by an item grants a stack; the trace names the result.
- **Tomes in the final fight, measured.** RSR never used the Spellforge and Steelsting Tomes. Like a buff they now go in
  the final fight only: unmeasured when the fight ends (they would expire, and their use measures them), at its start
  once RSR measured on that board that they raise the damage, never once they did not. RSR compares each hit a tome
  converted with the same action in its own kind on the same enemy kind, and the trace names whether the converted hit
  keeps its element.
- **No feed twice.** The game refuses a feed a familiar has already eaten. The feed list and the feeding hint no longer
  name such a feed for it, nor one the list already gives it.
- **An enemy that has not hit yet counts with its kind.** Before its first hit an enemy ranked by the mean danger of
  the fight's other enemies, even when another of its kind had hit already: a second Aetheric Charge stood like an
  average enemy. It now counts with the danger its kind showed in this area - each enemy measured until it fell -;
  only enemies that stood in the target list count, not hidden helpers carrying a boss's name, and danger measured in
  one area does not count for enemies of the same name in another.
- **The way window plans a flight.** With a Beastly Smokebomb held, the way window weighs fighting and fleeing at each
  enemy space ahead and names the fight to flee ("Flee the fight at move N with a smoke bomb"); elites and bosses cannot
  be fled. While the Coward's Knife is worn it tells you to take the escape when offered. A treasure counts two items
  with the Thief's Knife. On the shop scale a smoke bomb counts the heaviest enemy fight on the way no bomb you hold
  covers, the Coward's Knife its chance on the others.
- **The Beast Potion Kit has a value on the scale.** It counted nothing before. It now counts what it restores below
  its 50 % line: of the healing your potions leave you short, the part that would take you below half, within its
  duration from the start of the heaviest fight, with the chance each restore expires. Thief's Garb counts its longer
  duration, the Potion of Breathtaking Swiftness its lower chance to expire.
- **Fed familiars rest where their feed allows it.** A familiar fed a Lily Simular keeps its feed through a rest, and
  RSR now lets it rest like an unfed one; before, no fed familiar ever rested. A rest fills a familiar fed a Lassi
  Simular; without the Lily it rests only when it comes out with more effective HP than it has, or where its next use
  could fell it and the rest lifts it out of that danger. The Chemist's Satchel counts the weakest beast potion at
  each campsite every way passes.
- **A campsite rest is read per board.** The rest shares a different whole on each board (board 1: 90 %, 45 % each
  with one familiar; the First Master's Board: 150 %, 75 % each). RSR now learns it per board from the rest prompt,
  caps each share at 100 %, and assumes the smallest known until it has read the board – a reading from one board no
  longer makes a rest on another look larger than it is (tab "Crucible campsites").
- **More familiars rest with you at a campsite.** RSR learns, over every session, the heaviest damage each fight of a
  board dealt you, without your gear (tab "Crucible fights"). A campsite lets familiars rest with you while your HP
  after the rest still carry the heaviest way to the next campsite – or to the final fight on a way without one – with
  each fight at its own load; how much your familiars heal you on the way counts too, as long as you stay above your
  potion threshold; only where a fight on those ways was never measured do you have to come out at full HP. A lost or
  left fight does not count as measured, as it tells only what the fight costs at least. The way window and the shop's
  limit for healing items use the same loads, so the final fight no longer counts as heavy as the heaviest fight
  before it.
- **The way window weighs every fight up to the final one.** Each way is walked to the end of the board, each fight at
  its learned load, with the rests on it. A way is safe when you live through all of them with the items you hold and
  the final fight's weakest healer can take one use there; RSR's reserve keeps that healer off earlier fights instead of
  counting its losses. Among safe ways the one with more spaces with items wins, so a shop every way passes no longer
  tips it to the campsite.
- **Crucible items are spent over the whole board.** Healing beyond what the fights up to the final one can cost you is
  used without overhealing, also above your potion line, and in the final fight all of it. A damage item goes where it
  brings most: in this fight if it hits as much here as in the best fight ahead, else it waits; one with knockback only
  when it hits every enemy fighting. Against a boss the Beast Tonic comes before a healing item, which then
  heals more - except below your potion line, where the largest heal goes first.
- **A damage item waits for the enemies still coming.** A fang no longer goes the moment a second enemy is in reach:
  while an enemy outside its reach has neither hit nor cast yet – the shadow mites stand still for seconds after they
  appear, then run in – or, while it reaches only its target, a kind of the fight has not appeared yet (the final
  boss's succubi), it waits. In the final fight it goes at the latest when the fight could end before every item held
  had its turn, a knockback fang included: damage, buff and tome items open as many GCDs before the end as all of them
  and the healing together, plus one for the item to land, and the healing keeps its window at the very end. The trace
  names the items you hold at the start and the end of each fight.
- **Crucible items in the order their texts reward.** The Potion of Tempered Magic goes right before the first fang;
  Fang of Ice before Fang of Fire, which deals 1,000 potency more to a target in Deep Freeze; Celestial Sand, which
  lowers its target's fire resistance, before Fang of Fire; the Potion of Breathtaking Swiftness right before the Tome
  of the Impervious (three more Blink stacks) or the Beast Potion Kit (Auto-potion rarely expires). While you carry a
  crimson ribbon, the soul serums count as the 50 % heals they then are.
- **Gear and feed belong to the run.** A new run on the same board no longer inherits the gear and feed slots of the
  last one.
- **A familiar is healed before a first hit could fell it.** Before a familiar takes its first hit in a fight, RSR
  measures it against the largest hit any familiar took on the board so far, instead of your potion line, and gives it
  a Beast Potion when its HP do not cover that hit. Your last healing item still stays for you.
- **The shop weighs gear and items on one scale.** Once a fight is measured, gear, healing items and protective items
  are chosen together by the share of your HP each brings over the fights to the boss, piece by piece the most per
  token. A healing item counts only as far as you could still need it: the fights on the heaviest way to the boss,
  each with its learned load (one never measured as under "Shop and items: only what gets used (Crucible)"), plus what
  you miss now, less the healing you hold. Only covers against statuses that take control or kill come before this
  scale. Paralysis, which cost tenths of a second in 51 measured fights, is not paid for up front, and Poison counts
  with the HP it takes, about 4 % a fight.
- **Crucible: start a board from RSR's team window.** With the team as recommended, "Start" presses the board choice's
  start button and commences the duty confirmation; if the start does not reach the board, it is not offered again
  that session.
- **Crucible: protective items go where they catch the most.** With no item bonus at stake, a held protective item is
  saved for a fight that would take you below your potion threshold, else for the one that deals the most damage,
  usually the final fight; there it goes as soon as an enemy attacks you.
- **Crucible: the shop keeps tokens for Rolling in Riches.** While you carry the way to the final fight, it keeps as
  many tokens as you need to end with 2,000, counting what the fights still ahead earn, and buys only from what is
  above that. Cover against a status that kills still comes from all your tokens.
- **Crucible: attack stats and feed are weighed.** Damage Dealt, Physical and Magic Damage Dealt, Critical Hit Rate,
  Haste and Slow give a piece, and a feed its familiar, a pace: how much faster the team deals damage, from your share
  of it and what a critical hit adds, both measured from your own hits. The shop and treasure window name it; on the
  safety scale it counts for the enemy auto-attacks a faster team takes fewer of. Physical Damage Dealt on a feed no
  longer reads as damage of every kind.
- **Spoils after a fight (Crucible).** A window "RSR - Crucible spoils" now shows which spoils to take and why. It
  says "Take all" when everything fits and nothing costs more than it brings. It names a piece to leave when your
  slots are full, when you already wear it, when it would harm you, or when gear would cost the bonus Mit leeren
  Händen while you carry the way without it. You take the pieces in the game's window. Setting: "Recommend what to
  take from a Crucible treasure or spoils".
- **Leveling takes the whole roster up to the board's cap (Crucible).** Under the goal "Level", every familiar up to
  the cap of the board comes along, the lowest first; above the cap only while the team is endangered. Each familiar's
  experience depends on its rank against the cap and is divided by the team size, so a familiar above the cap takes a
  share from every one still below it. When no familiar on this board is below the cap, the team window names the next
  board that levels them and how many there are, and the trace writes why the goal is not played.
- **Items used where they count (Crucible).** During the fight they pay for, after everything that protects you, RSR
  uses Merchant's Eye (in the final fight only where the board awards Talerregen) and Thief's Eye (never in the final
  fight), since the way back to the board ends their status; both wait while an item bonus is at stake. Without an
  item bonus, the top-off at the end of the final fight starts one GCD per healing item ahead, plus one, instead of in
  the last GCD, by a forecast of the end corrected by how far off earlier ones were for the same enemy; the largest
  heal that reaches your familiar waits for it while Unversehrte Bestien can still be earned - under an item bonus
  only where its points times the measured arrival of such heals outweigh that bonus. In the final fight, an enemy
  attacking you without an announced hit now counts as a physical auto-attack, so Tome of the Impervious goes instead
  of staying unused. Spare healing tops you off at the end under an item bonus too, when its HP points by the board's
  learned slope, plus the bonus for ending at full, times the share of such heals seen to land in time, outweigh the
  bonus it costs; until such heals were seen it stays.
- **The board starts as it should (Crucible).** RSR waits for the server's confirmation after pressing Start in the
  board choice instead of counting the closing window as a failed start.
- **Item and gear slots are planned over the whole board (Crucible).** Buying, loot, treasure and use are counted
  against the inventory limit before anything is taken. The game no longer has to ask you what to throw away. The shop
  keeps slots for spoils from the first run on, but not the slot a sale of "Sell and buy" freed for its purchase.
- **The shop sells for you (Crucible).** "Sell and buy" sells what the list sells, then buys; the game still asks
  before each sale, and RSR stops if it asks about another piece; grades of the same potion are told apart. In the
  last shop before the final fight, pieces that do nothing there, such as a spare Blessed Horn with every familiar
  alive, are sold without a purchase. An item is not sold this way while Economic Ethos stands, and nothing is sold
  while Habitual Hoarder is at stake. A shop never sells a piece it bought in the same visit, and the last shop sells
  a piece that could still act in the final fight without a purchase only where the sale makes the tokens reach
  Rolling in Riches.
- **The shop trades (Crucible).** A held piece can pay for a better offer in the same visit, several trades go in one
  visit, and several held pieces can be sold together for one or more purchases. Purchases and sales are weighed
  together, so a strong piece that needs a sale or two is not missed for smaller ones bought first. In the last shop,
  trades also count for points, but never sell a piece bought in the open shop or chosen by an earlier trade of the
  same list, and no item is bought for tokens alone while Economic Ethos stands.
- **Gear is weighed by everything it does (Crucible).** The shop measures and values more than raw load:
  - block rate and block strength, measured per fight;
  - absorbing and reflecting damage;
  - statuses that trigger on a block, a hit, a crit, a kill or a combo;
  - added and counter damage, Damage Up and haste;
  - more tokens, counted at the shop's value per token;
  - TP accumulation and TP recovery, by the TP you gain and what an axe makes of a TP;
  - rapid recast, by the abilities that wait on their recast;
  - critical hit power, once ten critical hits with it are measured;
  - movement speed, on the part of your damage taken that came from named actions.

  A higher loot rate counts for nothing: in 23 fights with thief's gear worn, a fight brought as many pieces as
  without. TP recovery counts at its full stated chance. Stacking effects are weighed as the game stacks them: each
  new stack renews all of them, and none stand when a fight begins. The Coward's Knife's Guerrilla Tactics count by
  the share of fights they stand in, and hits that Blink or Excellence nullified count with the mean of their action's
  hits that landed. Haste, damage and movement speed are weighed steadily from the first fight, not by a single one
  without auto-attacks. Each shop line names what was not weighed and why.
- **Points at the end of a run (Crucible).** In the final fight, surplus healing waits until the end so
  that your remaining HP bring points. It waits only while your HP minus the heaviest
  measured hit stay above the potion line and no hit on you is announced.
- **The familiar before the value (Crucible).** A damage item goes at once when the enemies in its reach would kill
  the familiar faster than they fall, and under an item bonus too when the familiar would fall before the next weave
  window.
- **Blessed Horn (Crucible).** A familiar that falls on the board misses every fight left, the final one too. RSR now
  uses a held Blessed Horn on it between fights, familiars of the final fight's plan first, and checks that the horn
  was taken. While an item bonus stands and you carry the way, the horn goes only to a healer of the final fight, also
  behind another fallen familiar, or when fewer familiars stand than there are horns; the shop and the treasure offer
  it on the same terms. The shop buys a horn when a familiar is down, and keeps one while fights before the final
  fight remain.
- **New familiars level (Crucible).** A familiar that has never been in a run counts as rank 1 when you
  level, so a freshly caught one joins the team.
- **The Crawling Piece first only while it binds you (Crucible).** "Crucible of the Unbroken - Siren logic" put the Crawling Piece
  ahead of every enemy all the time. Its bind lasts until it falls, so it still comes first while it holds you; unbound,
  the most dangerous enemy comes first, as everywhere else. The trace writes "crucible siren: bound - ..." once per bind.
- **The last enemy from a fight's start counts with everyone it called (Crucible).** Summoned enemies are gone with
  it, so once it is nearly down it is attacked before them and takes them along. If one ever outlives it, that enemy
  goes back to the usual order.
- **Healing and protection go before damage in danger.** While you are in danger, a familiar's healing Trick goes
  before the axes, a finisher or a combo chain, and Rallying Cheer fills up its TP for it. With no familiar out,
  Beastskin in danger, Vileskin against a knockback, Soul Crush on an interruptible cast and Scouring Ash to cleanse
  go before the next horn. Of two equally strong familiars, the one that heals stays out longest.
- **The Treant's Acorn Bomb counts as protection.** Its Nightmare stops the target and every enemy around it for up to
  30 s and does not end when they are hit. In danger RSR calls the Treant and uses that Trick first against enemies it
  can hold, on the boards by the resistance the game's sheet lists - when the familiar TP for it are there, and behind a
  familiar with proven protection until a Nightmare has landed on that kind of enemy. RSR learns per kind of enemy where
  it does not work.
- **A familiar poisoned so badly that it would fall is sent off before that,** so it stays available for the rest of
  the board; the Beast Potion counts the poison where no other horn is ready. It does not count as fallen, which would
  make every later one leave earlier.
- **Crucible: below your potion line the largest heal goes first against a boss.** The Beast Tonic, which heals 10%, went before it.
- **Beastmaster in danger replaces a familiar whose protection is spent at once.** What it gave you runs on; the next one that heals or protects comes sooner.
- **Crucible: a familiar a Blessed Horn brought back no longer calls for a second horn.**
- **Beastmaster, last shop of the Crucible.** RSR no longer sells the grimoires that turn your damage to another kind. They work in the final fight.
- **Beastmaster, gear from a treasure** that you sell later frees its slot in RSR's count. A treasure with full item slots no longer recommends
  a damage item you cannot take.
- **Beastmaster: your familiar no longer breaks the zu's eggs.** Parting Blow, Trick and Tempered Release go to an enemy with no egg in
  the familiar's area, or wait. A horn whose release cannot go uses Borrow or leaves without it. In critical danger the protecting ones still go.
- **Beastmaster, without a healer:** the swap to a healing familiar ahead of the danger waits until it can follow.
- **Beastmaster:** a battlehorn you switched off is no longer chosen, and no familiar leaves for it. Before, you could stand without a familiar. A switched-off Trick no longer counts as a familiar's healing, stun or damage.

## Blue Mage and the Masked Carnivale

- **Masked Carnivale: control effects go where they work.** The stage data marks enemies *immune* to a control effect,
  and RSR read it the other way round, holding back exactly the enemies it works on. Interrupts and the Vibe Check are
  read from the stage guides, and the set adds a filler for an enemy no damaging spell can hurt.
- **Blue Mage: Moon Flute only when it pays and is safe.** Moon Flute no longer goes again every time Waning Nocturne
  ends. It goes when the damage it adds to what falls into Waxing Nocturne - the cooldown spells ready by then, one
  per shared recast, read from their tooltips - is more than Waning costs, and it waits for the best such window
  within reach instead of taking the first one; just before a fight ends it costs only its own GCD. Each burst ability
  waits for it only as long as that pays, Whistle and Tingle go before it when Triple Trident falls into the window,
  and the wait ends once it would cost more than the window brings (for instance while you keep moving). New option
  "Moon Flute only when it is safe…" (on by default): no Moon Flute as tank or healer of a party, while a party member
  is in danger, while your own health would fall too low over the window, or while BossModReborn announces a
  tankbuster on you within it - or a raidwide, when one as large as the largest of this fight would put a member in
  danger or none has come yet. Diamondback at the end of Waxing now goes only when your health would otherwise
  fall that low during Waning; before, it ended every window early and rooted you.
- **Blue Mage: fixed and percentage damage by value.** RSR measures the damage one point of potency deals on your own
  hits. 1000 Needles, Launcher and Dimensional Shift go only where they deal more than Sonic Boom in the same time;
  none of the fixed or lethal spells goes against an enemy of higher level, and an enemy kind they have been seen to
  do nothing to is not tried again in the session. Missile needs "Use Low Chance abilities", as its tooltip names a
  low chance; Launcher, whose tooltip does not, goes without it.
- **Blue Mage: fillers, enhancers and Knight's Tours.** Sonic Boom is the filler; another spell goes before it only
  with more potency per second over the enemies it hits, and on one target without a longer cast. Perpetual Ray is no
  filler; into Sharpened Knife it is used in melee range and dropped if its stun turns out too short. Whistle no
  longer goes before Song of Torment, where it was lost; Whistle and Tingle now go before Triple Trident (Tingle never
  went before). The Knight's Tours now read Bind instead of Blind, and the two take turns wherever that beats the best
  filler, against an enemy kind not seen to resist Bind or Slow. In the Masked Carnivale the proposed set adds both on
  stage 6 and Missile on stages 22 and 24, and low-chance spells leave enemies alone that the briefing lists as
  immune. Tatami-gaeshi now counts as a stun.
- **Blue Mage: spell chains.** Conviction Marcato now follows the fourth Winged Reprobation while Winged Redemption
  lasts (440 instead of 220), first among the cooldowns. Bristle goes before Matra Magic under DPS mimicry; as tank or
  healer, Matra Magic leaves its recast to Dragon Force and Angel's Snack. Peripheral Synthesis goes only on a target
  without Lightheaded on which it last landed, and Mustard Bomb follows on the Lightheaded target; before, Peripheral
  Synthesis went ahead of every filler. The Ram's Voice goes for Ultravibration only where Ultravibration can kill the
  target. Where you already stand within Sharpened Knife's reach, Faze, Tatami-gaeshi or Bomb Toss stun first. Level 5
  Petrify joins the low-chance spells, and Level 5 Death and Petrify skip enemies whose level is not a multiple of
  five. Saintly Beam learns undead enemy kinds from its own hits and then goes against them on one target too.
- **Blue Mage: the active set improves itself from your learned spells.** New option "Improve the Blue Mage set from
  your learned spells" (on by default). Out of combat, without a target and while RSR is on, it adds Sonic Boom where it
  is missing, the partners of spell chains one part of which is in your set (Whistle and Tingle with Triple Trident,
  Conviction Marcato with Winged Reprobation, Ultravibration with the Ram's Voice, the other Knight's Tour, Mustard Bomb
  with Peripheral Synthesis, Bristle with Matra Magic or Song of Torment), and damage spells with a recast from recast
  groups your set lacks. It uses only free slots and plain fillers RSR does not cast at your level; damage cooldowns,
  heals, defence, movement, mimicry, raises, interrupts and every spell with an additional effect stay, and a slot changes
  only while its spell is ready. One slot at a time; each change is written to `DefenseTrace.log`. Once you change
  your set yourself, and inside the Masked Carnivale, RSR leaves it alone for the session. Saved sets and hotbars are
  not touched.
- **A set per Masked Carnivale stage, on your click.** With the Carnivale briefing open as a Blue Mage, the window
  `RSR - Masked Carnivale set` shows the spells Blue Academy's guide (mage.blue) names as required and recommended for
  the chosen stage - the first one you have learned of each point, for an example you lack a learned spell of the same
  kind: element or damage type, instant where the example is, a stun for a stun, a heal for a heal, never
  Self-destruct or Final Sting - and which are missing. `Apply` puts the missing ones into your active set: free slots
  first, then from the last slot back the slots holding a spell the guide does not name; each spell names the one it
  replaces before you click. Aetheric Mimicry, a heal, a magic and a physical filler and an interrupt are part of
  every stage's list, so they stay or are added. Nothing changes without the click, and the set improver leaves the
  set alone afterwards. The stage name shows beside the briefing's; two buttons switch the stage.
- **Weaknesses and immunities of the Carnivale enemies count.** In the Masked Carnivale each filler is weighed against
  Sonic Boom with what its target does to it, as the briefing lists it: nothing against an immune enemy, double
  against a weak one. Against Zipacna (weak to water) RSR now casts Water Cannon for 400 instead of Sonic Boom for
  210; against an enemy immune to wind and weak to ice a learned ice spell goes instead of Water Cannon at plain
  damage. The doubling is measured from your own hits once a weak and a plain one have landed in the stage. `Don't use
  aspected actions on enemies immune to that aspect` now also reads the attack type, so a physical spell does not go
  against an enemy immune to it; it holds back only spells meant for damage, so Flying Sardine interrupts such an
  enemy (Golden Tongue on stages 2 and 9), until it is seen to do nothing to that kind. The set window adds a filler
  for each element an enemy of the stage is weak to that the guide does not name, and says which enemies are immune to
  a proposed spell.
- **Apokalypsis and Chelonian Gate run their full channel.** When you pressed either as a Blue Mage, RSR's next action
  ended it ("Effect ends upon using another action or moving"). RSR now keeps them as it keeps the Machinist's
  Flamethrower: Apokalypsis while an enemy stands within its range before you, Chelonian Gate while it stands. Healing,
  defence, interrupts, cleanses, raises, provokes, knockback guards, Divine Cataract out of the gate and whatever you
  press still go. Each such channel's end is written to `DefenseTrace.log` with how long it ran.
- **Blue Mage: Flying Sardine interrupts first, stuns only where they work.** A stun - Bomb Toss or Faze, 2 s of cast
  against the instant Flying Sardine - goes only at an enemy that can be stunned and only when it lands before the
  cast ends. "Stop an enemy's cast with the job's stun or a sleep (experimental)" uses the stuns of your set before
  Sleep, against casts the game does not mark interruptible as well.
- **Blue Mage: spells that keep the pack and the buffs together.** Breath of Magic and Mortal Flame get Bristle and
  are left alone while another Blue Mage keeps them up. The Rose of Destruction, Protean Wave and Malediction of Water
  do not knock enemies out of a pack. Quasar goes on a single enemy too, so J Kick jumps less often.
- **Blue Mage: low-chance spells by default.** "Use Low Chance abilities" is **on by default**. Level 5 Death goes
  first, then Missile, with Tail Screw only without Missile in the set and Doom before it only in a long fight, each only where the HP it can take
  beat the filler, and less and less often against a kind of enemy they do nothing to. Bad Breath lowers the damage of
  announced hits on the party by default and interrupts casts when Flying Sardine cannot. Blood Drain and Divination
  Rune wait until the MP for Angel Whisper or White Wind run short, and Launcher and Level 5 Death leave those MP.
  White Wind comes before Angel's Snack only where your own HP fill everyone hurt in its reach. Wild Rage goes only
  where its cost leaves you clear of a deadly hit. Devour, Missile and MP have no thresholds of their
  own, and Snort is not used as an interrupt, which it is not.
- **Blue Mage: Whistle and Tingle go only with an enemy in Triple Trident's reach.** From afar both ran out unused.
- **Blue Mage: more out of the set.** Whistle and Tingle also go before each throw of Winged Reprobation outside the
  Moon Flute window. Song of Torment and Aetherial Spark no longer go right before Nightbloom replaces them. Cold Fog
  goes before a hit on you, or while something attacks you, and White Death then takes the filler's place for 15 s.
  Ruby Dynamics takes the recast it shares with the Rose of Destruction from two enemies on. Level 5 Death leaves that
  recast to the Ram's Voice and Ultravibration where they kill. In a long fight Doom goes before Missile once Missile
  has worked on that enemy. Under Mighty Guard, Breath of Magic and Mortal Flame are left to another Blue Mage.
- **Masked Carnivale: the Ram's Voice and Ultravibration where the guide is silent.** The set for stage 24 suggests both
  for the Viking. Ultravibration no longer counts as useless against enemies immune to death that die to it frozen, such
  as Kreios and the manticores.
- **Blue Mage: Apokalypsis is used, and Phantom Flurry no longer blocks your burst.** Both hit once a second while you
  stand, and one begun in Waxing Nocturne keeps its raised damage to the last tick. One of them now closes the Moon
  Flute window and runs on into Waning, where nothing else could go. Outside the window Apokalypsis goes where it
  deals more than Being Mortal and the spells it holds back, mostly on two or more enemies in a line. Phantom Flurry
  goes after your other abilities instead of among the first. New option, on by default: `Use Apokalypsis where it
  deals more than what it holds back`.
- **Blue Mage: Being Mortal no longer delays a spell.** RSR pressed this ability in place of a GCD; now it goes between two.
- **Blue Mage as the tank puts Mighty Guard on before the pull,** also without a countdown, so it covers the first hit.
- **Blue Mage raises with Angel Whisper in any role.** Before, only under healer mimicry. Without Angel Whisper in the set, no MP and no Swiftcast
  are kept for it.
- **Blue Mage turns Mighty Guard off again** once you are neither tank nor alone under Basic Instinct, where RSR turned it on. It cost 40% of your damage.
- **Blue Mage's Mortal Flame stays on a boss that is invulnerable for a phase** instead of moving to an add, which ended it on the boss.
- **Blue Mage with Aetheric Mimicry** counts as the tank or healer he plays everywhere, also where RSR sorts the party by role.

## Deep dungeons

- **Transformed in a deep dungeon, RSR attacks with the form.** As Manticore, Succubus, Kuribu,
  Dreadnaught or Bomb your job's actions are locked, and RSR used to do nothing until the form ended.
  It now uses the form's attack the game allows - Pummel, Void Fire II, Heavenly Judge, Wrecking Ball
  where enough enemies stand or Rotosmash, Big Burst - through the duty rotation "Deep Dungeon"
  (`Use duty actions`). Rocky Roll, the Mudball's 25-yalm dash, goes only on a move-forward command.
  Each transformation writes a line to `DefenseTrace.log` naming the attacks the game allowed.
- **Alone in a deep dungeon, RSR uses the pomanders that keep you alive.** New option `Use the deep dungeon's
  pomanders against bosses and in danger when alone`, on by default, for every job: Steel, Strength and Haste against
  a boss - before the pull once it stands in sight, so their lock costs no attack in the fight, else in the fight one
  per GCD - and, when you are about to die, Raising while none is active, then Witching on an enemy that attacks you
  within its 20 yalms, once until you have left that danger. Never in a party, since the stock is shared. Before,
  Steel and Raising stayed in the stock while the boss hit and the run ended. Each use and each refusal writes a line
  to `DefenseTrace.log`.
- **Alone in a deep dungeon, RSR uses magicite, demiclones and incense.** New option `Use the deep dungeon's magicite,
  demiclones and incense against bosses and in danger when alone`, on by default, after the pomanders: when you are
  about to die, Inferno, Crag or Vortex Magicite - or Poisonfruit Incense off a boss floor - so the floor's enemies
  fall and you stand invulnerable for 10 s; against a boss in combat Elder Magicite or a demiclone (Unei, then Onion
  Knight, then Doga), as the pomanders right after a weaponskill or spell, so their 2.1 s lock costs almost no time;
  Elder Magicite also when you are about to die, with no other magicite left and no Raising up; Barkbalm Incense
  before a boss pull, so you enter with double HP. A second stone of the same kind can go in the same fight. Mazeroot
  stays with you. Which stone a slot holds is read from the dungeon's status data, else from the game sheets; once per
  floor `DefenseTrace.log` notes what each slot was read as.
- **Deep dungeon stones are read by their place in the dungeon's list.** A slot's value names the kind counted from 1 in
  the dungeon's list of stones, not a row of a sheet. In Pilgrim's Traverse every slot read as nothing, so no incense was
  ever burned when alone; in Heaven-on-High and Eureka Orthos the old reading matched only because their lists start
  at 1. Pilgrim's Traverse: 1 Barkbalm, 2 Mazeroot, 3 Poisonfruit, measured in the owner's run.
- **Aggro control of its own in deep dungeons.** Three options under Deep dungeon, **on by default**, leave every
  other content as it was. *Heals that also deal damage don't pull new enemies:* Assize, Macrocosmos and Pneuma wait
  while they would hit an enemy that is not fighting yet, except while a party member is about to die. *Damage doesn't
  pull new enemies:* no area of yours reaches a resting enemy - the caster's Sleep included - and during a fight RSR
  picks no resting enemy as a new target; the enemy you pull yourself stays your target. *Put further enemies that
  attack your party to sleep:* a healer or caster whose party two or more enemies attack sleeps the ones nobody fights
  with Repose or Sleep, renews a sleep just before it runs out while an awake enemy is fought - not one hit by the
  party within the last GCD, broken early this fight or under damage over time, which would wake first -, spares every
  sleeping enemy with its areas and attacks it only when no awake enemy is left; a kind that resists is learned. A
  caster's Sleep goes on the enemy whose area puts the most attackers to sleep and cuts short the fewest sleeps
  already running. "Don't pull new enemies with AoE" also sees every resting enemy in an area now, not only those RSR
  would attack.
- **Deep dungeons, alone: a stone the game refuses no longer uses up the moment.** If another stone could save you, it goes next.

## Seeing what the rules decide

- **Diagnostics window** — Settings → UI → Windows → **Show Diagnostics Window** (off by default):
  the rotation's status, the damage table's store state and last rated hit, the last area heal
  weighed, the last movement action withheld, why each HP potion is or is not used, and per hold
  whether it last held or gave way. Its close button turns it off; Escape and the gamepad back button
  turn off neither it nor the Control window.
- **`DefenseTrace.log`** in the plugin's config folder records every action the defensive chain chose,
  with every source standing at that moment and the game's status for that action, and every enemy hit
  on you. It keeps every session; each starts with its date and time and the commit the plugin was built
  from. Delete the file to start over. A chosen defence is followed by a `used` line when it actually
  goes out. It names the pull rule and unlisted casts at a tank's target as sources, marks an
  untargetable caster "(untargetable)", says whether the single hit reaches you, records each landing of
  a listed area cast with whether it reached you, and writes "open, nothing chosen" with the sources
  standing when a defence is open but nothing it asks for can go out. For a BossModReborn raidwide it
  names the module, the source and whether the raidwide hits you; for a tankbuster the measurement, the
  plan and every press, and for a tank swap why it held and whether the boss moved. Each decision and
  each "open, nothing chosen" ends with the actions the defence refused and the game's reason, and the
  holds standing; each HP potion is written with the branch that allowed it. After each fight a line
  gives RSR's update cost per frame and a second one splits it by step, with what the slowest cycle was
  made of and whether a garbage collection ran during it, with the size of the party in the fight. It
  names whom a chosen defence goes to, writes a line when a small area cast is let through without party
  mitigation, notes for each Dark Knight barrier whether it broke, names each Liturgy of the Bell laid into
  a series, writes one line per damage area laid, and counts the party members a listed area cast
  reached.
- **The right-click entry "Reset to Default Value." restores the default value**. Plain and per-job
  switches used to end up off instead, `Heal ahead of incoming damage` and `Raise with Swiftcast or
  Dualcast` among them.
- **Two settings that did nothing were removed**: `How early before next GCD should RSR use swiftcast for
  raise` and `Target color`; nothing had read them since upstream dropped their code.
- **The action window shows the movement check that decides in combat**, including that a dash onto a target at 0
  yalms is only damage; it asks the same check as the press.
- **A chosen sleep that never went out says why** in the trace's "sleep not cast" line: moving, or a party member in
  danger, which both come first.
- **Blue Mage: the active set in the trace.** `DefenseTrace.log` now lists the Blue Mage's 24 active spells whenever
  they change, and every own Blue Mage spell that lands although it is not in that set (a follow-up a set spell turns
  into, such as White Death, does not count).
- **Blue Mage: the Masked Carnivale briefing in the trace.** With the briefing open, `DefenseTrace.log` lists for each
  stage you select the enemy ids of every act and the name the briefing sheet gives each.
- **Beastmaster: a record of the Master's Bestiary.** While the Bestiary is open, RSR writes to `BestiaryTrace.log`
  next to `DefenseTrace.log` what the game receives from each click, every context menu with its entries, every server
  command the client sends through its general command function, and the battlehorn slots as they change. It only
  listens and passes every command on unchanged; it opens and closes with the Bestiary. `DefenseTrace.log` also
  gets a "beastmaster state" line whenever what the horn choice and Capture read changes: the familiars on the horns,
  the one out, both options, whether Capture is enabled, and whether the familiar list and catalog are loaded.
- **The recommendation windows look like the rest of RSR.** The Crucible team, shop, treasure,
  campsite and route windows and the Masked Carnivale set window now share RebornMaterial's look: each
  part a titled card, each recommendation a line with a badge (take, safe, joins, not learned, beyond
  your tokens), the reasons in muted text, the action as a Material button that is greyed out while
  there is nothing to do. What they recommend is unchanged.

- **The recommendation windows are readable and resizable.** The Crucible team, shop, treasure, campsite and route
  windows and the Masked Carnivale set window opened as narrow as their narrowest button, broke names letter by letter,
  cut their titles off and could not be resized. Each now opens as wide as its texts need: a text of up to 75
  characters on one line, a longer one broken at 65, never narrower than 50 characters. Width and height can be dragged
  and are remembered. The height follows the content until you drag it shorter, then the window scrolls until you
  drag it back. A narrow size saved by the old windows is replaced on first opening. Card titles are a size above the
  text, each recommendation's verdict is a chip in text size, and a line's reason sits right under it with a line of
  space before the next recommendation.
- **Tooltips are broken at a readable length.** A setting's description in its tooltip (with "Inline
  descriptions" off) ran on in one line up to 1200 px and was cut off there; the longest have over 2000
  characters. Every tooltip text now breaks at 65 characters (up to 75 stay on one line), and the tooltip grows with
  it. The rotation tooltip in the navigation no longer wraps its description at the width of its shortest lines.
- **The shop line names every offer.** `DefenseTrace.log` gave only what the Crucible shop recommended, not what it
  offered, so a missing piece of gear could not be told from one that was not for sale. The line now lists each offer
  with its price.
- **The trace names every item pressed.** "item pressed: …" with its quality, beside the potion line that names only the
  choice.
- **Recommendation windows fit the screen.** No window is taller than the screen, the action and its status stay below
  the scrolled list, and long lists spread over columns.
- **Cooldowns that stood ready are traced.** One line per fight names every cooldown that stood ready longer than a GCD
  while RSR played, how long, and why the rotation refused it, or "not asked".
- **Every exception in RSR's code is reported once per place,** caught or not, in `DefenseTrace.log` and with its
  stack in the Dalamud log.
- **Recommendation windows come back.** A recommendation window you close (team, shop, campsite, route, treasure,
  spoils, Masked Carnivale set) stays closed for that occasion only and opens again with the next one; before, it
  stayed closed until the plugin was reloaded.
- **Shorter explanations.** Every setting this fork adds now explains itself in at most three short lines: what RSR
  does in a fight, the one limit to know, and what Off or a value does. They were up to 2,500 characters long; the
  full reasoning stays in the documentation.
- **Item settings in one place.** The fork's potion and item settings stand with the game items under Item Usage.
- **The log names the BossMod plan when it changes,** not every five seconds.

## Settings, windows and languages

- **Old defaults nobody chose are not kept.** From a settings file from before 7.5.8.29, the three-second wait before
  a raise, the wait after a fight and Lucid Dreaming at 6000 MP take the current defaults. Any other value stays.
- **A stored option value the rotation cannot take does not throw at every start.** It is read as a member name or a
  display text; one that is neither runs the default, the window shows the applied value, and the member name is
  stored from then on.
- **The settings window shows this version's own option texts in every language.** Where this version changed the
  behaviour or the wording of an option of the original plugin, an outdated text - the English one with Dalamud set to
  German, French, Japanese, Korean or Traditional Chinese, or its Simplified Chinese translation - gives way to the
  current one.
- **A window that ended up off screen comes back.** This holds for a locked Control, Next Action, Intercepted Action
  or Diagnostics window.
- **The Delete and arrow keys change lists only with the focus** of the settings window.
- **Your own action settings survive an update.** A target count, refresh or time to kill you chose is not replaced
  when the rotation's default changes.
- **Rotation settings survive a renamed or newly picked rotation.** Picking the rotation you are already running, or
  picking one again after the plugin's rotations moved, does not reset its options to their defaults. Options of duty
  rotations (Occult Crescent, Bozja, variant dungeons) set before that move are read again.
- **The settings are translated.** Every setting, note, menu and hint has a text in German, French, Japanese, Korean
  and Simplified and Traditional Chinese, the options of the rotations with their notes and choices included; so have
  the introduction shown at the first start, buttons, tooltips, window titles in the text, chat messages, pop-ups, the
  server info entry and the reasons the Crucible and Masked Carnivale windows give. Only what BossMod Reborn says
  about a kinship stays English. Action, status and duty names are those of the game client where its data is
  available. RSR follows Dalamud's language unless you choose another one, also when you change it while playing.
- **Rotation options show when they differ from their default.** One click on the mark resets the option, and the
  message after it offers to undo that, as with every other setting. The notes of duty rotation options are shown as
  well.
- **A game patch does not switch No fall damage off for good.** When RSR cannot find the function in a new game
  version, the setting is held off for that session only and applies again once it can.
- **The State window does not change your "AoE usage".** Clicking Auto keeps what you have chosen instead of setting
  it to Full. The window's own choice for Manual applies only while Manual is on, and yours comes back afterwards.
- **Rotation options with two or three choices** show them as buttons where they fit.
- **"Use the game's cooldown overlay"** works on the Control window, and teaching mode highlights high-quality
  potions.
- **"Reset everything"** first copies your settings to `RotationSolver_SafetySave.json`, and does nothing if it
  cannot.
- **A rotation that stands in for the default one does not take its settings.** If you never chose a rotation, its
  settings belong to the job's default rotation alone. When that one cannot be loaded, the one running in its place
  uses its own values.
- **Restoring the settings backup keeps your settings when it cannot be read,** instead of putting every default in
  place. A restore and a reset of all settings also act on the running rotation at once.
- **Escape no longer turns RSR's display windows off for good.** With the focus on the State, Control or Diagnostics
  window - after a click on Auto or Manual, say - the next Escape closed it and switched its setting off, so it was
  missing after the next start; the gamepad back button did the same. Now only its close button, `/rotation Control` for
  the State window and the settings do that. Escape goes to the game instead, also with the Next Action or Intercepted
  Action window focused, and none of these windows takes the focus when it appears.
- **Summoner settings:** the switches that use Swiftcast for damage and "Raise while in solar bahamut" now explain what they do and what they cost.
- **A press RSR cannot take over goes to the game**, also with "Also pass your press to the game" off. A checked move follows that setting
  like any other action.
- **A chat command RSR does not understand changes nothing** and says so in chat. That covers a value it cannot read, an action nobody has and an
  option the rotation does not know. Before, such a command switched the setting over. `on` and `off` work beside `true` and `false`.
- **`/rotation Auto` with a targeting type RSR does not know** starts Auto with the type you have now and says so in chat. Before, it moved
  to the next type or switched RSR off.
- **`/rotation TargetOnly` with a number** sets the targeting type while RSR is running too.
- **A choice in the control windows is saved at once**: burst, the specials pane, the lock of the timeline, and the AoE choice for Manual.
- **The window for intercepted actions** shows only what still waits.
- **Dark Knight options**: "Health threshold for The Blackest Night" shows below the choice that uses it, and only then. The number of enemies that
  make a pull big enough now says that Arm's Length and the wait for a barrier to break go by it too.
- **"Reset" for a choice from a list** now also offers to reset it for all jobs.

## Frame time and stability

RSR keeps only the visual effects it reads — the stack, spread and tankbuster markers and the lock-on
markers — instead of every effect of every character, checks whether a status is your own without searching the object table per
status, and works out each enemy's time-to-kill once per frame. Most of the difference shows in
alliance content, where 24 or 48 players' effects used to be walked several times a frame.

**No crash from RSR's windows at a loading screen.** When RSR rebuilt its window fonts after a zone change - at
character select or a teleport - a font still being drawn could already be released, and the game crashed in the
control window. RSR uses a RebornMaterial (7.5.7.5 or later) that keeps each font until the frame is drawn.

- **Less stutter on the first pull of a session.** .NET compiles each method on its first call, on the game's thread,
  which held single frames of a session's first fight for 21 to 64 ms and one after login for 447 ms. RSR now compiles
  its core ahead after loading, and each rotation with its base classes when it is chosen, on a low-priority
  background thread (about 7,000 methods in half a second, measured on the built library). The job's rotations are
  built once their compiling is done, in combat after one GCD at the latest. The fight's cost line names the compile
  time left on the game's thread.
- **Code structure.** One breadth-first search over a Crucible board replaces five copies; the campsite question asked
  every frame out of combat keeps its answer while board, space and progress stay the same. One walk over enemy casts
  serves both raise-protection checks. A store of held tankbuster help no longer grows over a session. The debug window
  no longer throws for an action id the sheet does not hold.
  The fork's own members of DataCenter, ObjectHelper, StatusHelper and CustomRotation_OtherInfo moved into partial files
  per concept (for example `DataCenter.AreaDamage.cs`); no signature changed.
- **The cost line names the decision work the gate throws away.** After each fight: how many cycles, and how much of the
  rotation step's time, fell where nothing could be pressed anyway (a cast past the lead, the animation lock).
- **No fault in RSR's code reaches the game.** Every hook RSR places runs only the game's original outside a guard that
  catches every fault, and reports a fault once per place ("hook fault"). Board windows of the Crucible are read
  through Dalamud's SafeMemory; a board whose way leads back no longer overflows the stack; taking over other tools'
  lock functions runs on the next frame instead of inside the game's action update.
- **More code structure.** The fork's own members of further upstream classes moved into partial files per concept; no
  signature changed.

- **No crash at the first action after loading, nor at a figure that left the game.** Two lists built on start-up
  read another list before it existed; both are in order, and the build refuses such a read. Figures kept from an
  earlier frame - a gaze's caster, party and enemy lists, the tankbuster plan, a tank swap - are held by their id, read
  from the object table where used, and dropped once gone; whether a figure is gone is read from the object table alone.
- **What RSR learned is saved even when another program holds the file for a moment**, such as a virus scanner; the
  save is retried. The settings are saved the same way, so no window of the plugin goes down over it. An unreadable
  settings file is kept as `RotationSolver_LoadFailed.json` by upstream's backup. A learned table or setting file that
  cannot be read while the plugin loads is tried three more times; if it still cannot be read, it stays untouched, is
  not written in this session, and a warning shows.

- **No frame lost to a figure without cast data.** A rule that looks at every figure for casts that would lay a
  damaging status skipped none; one without cast data ended the target update for that frame, so the raise, cleanse,
  provoke and interrupt targets stayed a frame old. It now reads only figures that carry cast data.
- **Rules read the state of the current frame.** The forecasts of party health, time to kill, area danger and gazers
  are renewed every frame; kept for 15 ms, above about 66 frames per second a rule could act on the previous frame.
- **With no RSR window open, nothing is drawn,** which saves a little time each frame.
- **Your own key press handed on to the game is not sent twice** when another plugin fails while handling it.
- **The night the clocks change no longer breaks timers.** Every delay and "just used" ran on local time, so after the change to
  winter time they held for up to an hour. They now run on universal time; clock times on screen and in logs stay local.
- **RSR's windows no longer load the East Asian font for the language list.** Every text size of every window held its own
  copy of a 19.5 MB font file, only so that the Language setting can name Chinese, Japanese and Korean in their own
  script. The list now has one font of its own, loaded when the setting is first shown; its names may miss a character
  for a moment then. With RSR in English, French or German no other window loads the file: by calculation 136 MB less with
  the settings open and 58 MB less with the State and Control windows. In Chinese, Japanese and Korean the windows still
  need it.

## Defects of the original

Defects of upstream's code that were costing something in the fight, fixed here:

| Site | What happened in the fight |
|---|---|
| Black mage, Thunder | From level sync 92 a fresh area DoT was cut short on every cast |
| Red mage, Impact | Impact never fired |
| Reaper and Viper | Leg Sweep and Arm's Length were given up to the combo gate, and the role default then took them ungated anyway |
| Nine dispatch overrides | Defensive and healing calls silently continued in the wrong chain |
| Restricted DoT guard | Targets excluded from DoTs got them anyway |
| Movement abilities | Double call, in the wrong order against the duty rotation |

## For rotation authors

Release by release since 7.5.6.9+wsh1, every change to the public surface that a derived rotation has to act on - a
public or protected member added, changed or removed, or behaviour of the base classes it inherits - stands in
`CHANGELOG.md`. The standing picture:

- `BeastmasterRotation` gains what the Crucible windows read: `CrucibleTreasureOffers` (each treasure offer as a
  `CrucibleOfferVerdict` with its verdict), `CrucibleTeamSizeNote` and `CrucibleRouteWhy`.
- `GetCurrentMitigationPercent` counts Troubadour, Tactician and Shield Samba at 15 % and includes
  Confession; `IsPhysicalDamageIncoming` tests the physical attack types.
- `ObjectHelper.GetForecastHealthRatio` is public, with an `instant` overload for off-GCD heals;
  `ActionSetting.HealsWithNextGcd` marks an off-GCD action whose healing lands with the next GCD.
- `SpecialActionType.HostileAttackBackstep` with `ActionSetting.BackstepDistance`.
- `StunWatch` (`StunLeft`, `CanStillBeStunned`, `Applications`) reads from the fight which enemies a
  stun landed on and which can still be stunned; recognition only, no option and no threshold.
- `DataCenter.AreaHitAnnounced` answers whether area damage on the party is announced from any source,
  without rating it; `DataCenter.SingleHitReachesPlayer` whether the single hit reaches the player;
  `DataCenter.AreaCasters` holds the hostile list plus the untargetable enemies casting a listed area
  action. `DataCenter.DefaultGCDTotal` keeps the last GCD length between GCDs instead of 0, and
  before the first GCD it is the game's length of an ordinary GCD of the player's kind.
- `ActionTargetInfo.FindTarget` orders the candidates of a damage-over-time action itself (most HP
  first, then by expiry; `Configs.DotTargetByHpThenExpiry`); `TargetFilter.GetDeath` leaves out the dead
  someone else is raising; the area heal flags rise ahead of an announced hit only when it endangers
  someone; `CustomRotation.TankbusterOnMe` asks whom BossModReborn's tankbuster hits;
  `DefensiveValues` reads four more mitigation phrasings and the trait-set reductions, and rates a status
  by its own text.
- `TargetType.Tankbuster` and `TargetType.BeAttacked` follow whom a tankbuster is aimed at;
  `CustomRotation.HelpTankbusterTarget` puts an action on another member a tankbuster is aimed at.
  `Configs.SleepToStopAreaCasts` and `SleepInterruptWatch` carry the sleep on an enemy's area cast.
  `DataCenter.AnyLivingRaiser` counts the alliance under `RaiseType.AllOutOfDuty`.
- `CanUse` refuses a defence aimed at the player with no effect radius while the hit that opened the
  defence does not reach him (`ProtectsOnlyYouAndTheHitMissesYou`), and a rated defence aimed at him
  while the tankbuster plan holds them (`HeldForTheInvulnerability`) — in a derived rotation as in the
  shipped ones.
- **latest.zip holds the plugin and nothing else.** The release package of 7.5.7.13+wsh1 also carried the build's source
  generator (5.7 MB, never loaded), and a local build packed whatever earlier builds had left in its output folder, such
  as the old RotationSolver.Basic.dll. The package is now made from a fixed list - the plugin, its manifest, ECommons
  and RebornMaterial -, and a release is not published unless its zip holds exactly that.
- `CustomRotation.InClearedDuty` and `CustomRotation.LastPullTime` say whether the duty is cleared and how long the last
  pull in this territory lasted. `BeastmasterRotation` gains the goal of a Crucible run (`CrucibleGoal`,
  `CrucibleGoalNow`, `CrucibleGoalPlayed`, `CrucibleGoalsOffered`, `CrucibleGoalWhyNot`, `ChooseCrucibleGoal`,
  `CrucibleGoalSetting`, `CrucibleTeamRequestRunning`). `MaskedCarnivaleHelper.IsImmuneTo` with `CarnivaleControl`;
  `StatusHelper.PvPGuardStatuses` and `StatusHelper.GuardWastedStatuses`.
- `BeastmasterRotation.RallyingCheerTPRestore` gives 30 TP plus 70 per stack of Natural Instinct, as Rallying Cheer's
  effect text states (it gave Rally's 40 before); it and `RallyTPRestore` read their figures from the effect text.
- **An empty value from another plugin is answered, not thrown back.** `Config.Set`, `Config.SetTemporary` and
  `OtherCommand` raised an exception in the calling plugin when it passed no text; the settings calls now answer "not
  set", and the command acts like one typed without a parameter.
