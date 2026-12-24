# Changes since 7.5.8.25+wsh1

What this release changes in the fight. For the whole distance from upstream, see
[`fork-changes-in-play.md`](fork-changes-in-play.md).

## In short

- **No more standing still.** Under Pyretic, Acceleration Bomb and similar statuses RSR acts until the moment that hurts.
- **Healing** reads damage the game has already reported, chooses the area heal where it closes more missing health, and
  frees the strongest heals for a member about to die.
- **Mitigation** goes out before the hit instead of waiting for the burst, is kept for the bigger hit, and counts shields.
- **Bursts** wait for an enemy in reach, and an action you switched off no longer holds others back.
- **Packs:** new targeting type `HighHPInPacks`. An existing list stays as it is; add it under Target.
- **PvP:** the attacks and defences of all 21 combat jobs follow their effect texts.
- **The Masked Crucible:** team, horns, shop, route and campsite are weighed together by what your own runs measured.
- **Settings:** translated into six languages. A broken backup no longer replaces your settings.
- **Changed default:** Lucid Dreaming goes below 6400 MP. A stored value of exactly 6000 counts as the old default and
  moves with it; set it again if you want to keep it.

## Dark Knight

- **The Blackest Night hold covers every mitigation that would starve the barrier.** On a group pull, while a barrier
  waits to be spent, Dark Missionary now waits as Reprisal already did (barrier on any party member); Oblation on
  yourself and Dark Mind wait while the barrier is on you. Arm's Length for its slow now waits only for a barrier on
  you: it slows only what hits you, so a barrier on another member no longer leaves your own pack unslowed.
- **The Blackest Night also waits for a stun on its way.** Holy's stun lands 2 to 3 s after the hit. A barrier put
  up in between stood in a stopped pack and mostly ran out, costing 3000 MP without Dark Arts.
- **Dark Knight: Darkside and full MP no longer wait ten seconds into a pull.** In the first four GCDs Edge of Shadow went only after Hard Slash or Unmend, so a pull opened with Unleash or a running combo hit without Darkside and let MP run over. Edge or Flood now goes there too when Darkside is missing or MP would overflow. Against three or more enemies the first one is Flood, and below level 74 the lower versions go.
- Dark Knight: in a pull, The Blackest Night no longer goes on a pack that is about to die. It now counts each attacker's recent damage only for as long as that enemy still lives. In the measured fights this drops 13 of 29 barriers that ran out unbroken, at the cost of 3 of 38 that broke.
- Dark Knight: before a pull, The Blackest Night goes only with your tank stance on, and is left out of later countdowns in an area where it ran out unbroken once.
- **Dark Knight: Living Dead no longer counts as cover for a tankbuster when nobody can heal you afterwards.** With Living Dead up, RSR held every mitigation back, so the hit dropped you to zero and Walking Dead killed you without a healer, without an enemy in reach, or before a downtime. RSR now presses the cheapest set that survives the hit in that case. With the healing secured, or when nothing would survive the hit, it still holds everything back.

## Summoner

- **Lux Solaris leaves one slot to Searing Flash when Ruby's Glimmer ends first.** As Refulgent Lux ran out, Lux
  Solaris took the slot even in Searing Flash's last window before Ruby's Glimmer ended, and Searing Flash was lost;
  now Searing Flash goes first and Lux Solaris takes the next slot, as it already did for Mountain Buster.
- **Searing Light alone in the party no longer misses its window before Bahamut or Phoenix.** Solar, Bahamut and
  Phoenix share one recast, so the rules "a slot before the demi" and "on cooldown" asked for a summon that was never
  ready before Bahamut or Phoenix; they now ask only for the summon that opens the burst.
- Searing Light with a second Summoner in the party no longer waits up to a minute and a half for the next Solar Bahamut
  when your GCD is faster than 2.50 s: it goes out with the next big summon, Bahamut or Phoenix, so the party has the buff
  more often. At a 2.50 s GCD nothing changes.
- With other Summoners holding every burst phase, Searing Light also falls back into Ifrit's phase from range while Garuda or Titan is still to come: the buff then carries more of your damage than one kept for Titan. With Ifrit last, the default order, it still waits for Titan unless you stand at the target.
- When Searing Light would run out during the cast of Slipstream, the instant Emerald Rites go first and Slipstream follows: two more hits under the buff instead of none. This matters mostly with the order Emerald-Topaz-Ruby.
- Searing Flash outside a big summon goes while Searing Light still stands when no big summon comes before the buff ends. It used to wait for the last moment of Ruby's Glimmer, about 10 seconds after the buff.

## Bard and Dancer

- **Empyreal Arrow is used on cooldown while a song plays.** It waited until Raging Strikes was on cooldown and more
  than 15 seconds from ready; with the burst off, Raging Strikes is never pressed and Empyreal Arrow never came. With
  its 15-second recast nearly every wait cost a use.
- **Dancer: Improvisation starts only where its barrier follows.** The next GCD or the next step ended the dance before Improvised Finish, and the party got the regen without the barrier of 5% of maximum HP. RSR now starts Improvisation in the first weave slot and while you stand, unless a party member is about to die - then at once. A danger zone that comes after the finish no longer holds it back. Flamethrower, Phantom Flurry, Apokalypsis and Chelonian Gate no longer start while you walk, where the next step ended them.
- Dancer: a dance finish, Tillana and Finishing Move no longer pull a resting pack within 15 yalms when "Don't pull new enemies with AoE", "AoE usage" on Off or your engage setting spares it, and no dance begins there outside a countdown. Tillana and Finishing Move wait for an enemy in reach instead of going off at once, and go without one only before they run out.

## Warrior and Gunbreaker

- **A tank's held help goes to anyone about to die before an unmeasured tankbuster while you are not.** Nascent Flash
  and Heart of Corundum, held for your own need, went without a measured tankbuster only to a healer or another tank;
  a damage dealer about to die got neither. A healer about to die still always gets it. A
  BossMod tankbuster you outlast under an invulnerability no longer holds Nascent Flash for yourself.
- **Holmgang covers a tankbuster only if it lasts until the hit.** Nascent Flash went to someone else while Holmgang was
  about to run out before the tankbuster landed, and the Warrior stood there without Bloodwhetting. The invulnerability now
  counts only when it outlasts every tankbuster being cast at you.
- Level 68 to 81: Shake It Off no longer goes out as a single-target heal while Raw Intuition is up, which it would
  dispel for 2 % more barrier. It still goes when someone is about to die.
- **Warrior: Orogeny no longer waits out an opener in a pack.** Upheaval, Onslaught and Orogeny were held for the first four GCDs of every fight. Where Orogeny out-damages Upheaval, from three enemies on, it now goes as soon as Surging Tempest is up.
- **Gunbreaker: Heart of Corundum saves another member about to die.** With "How to use Heart Of Stone/Heart Of Corundum" on "Full target usage", it goes to a member in the critical class without waiting for a tankbuster. Below half health it heals at once.
- **Warrior: mitigation is up when Holmgang ends.** Near 1 HP under Holmgang, RSR held every mitigation until the status was gone, and the next hit found you without one. Damnation and Bloodwhetting now go in the last GCD of Holmgang.
- **Bloodwhetting stays with the warrior in a pull.** Nascent Flash went to any member below its heal threshold while a pack was on you, and Bloodwhetting then was missing for 25 seconds. With "Keep Bloodwhetting for yourself when you need it" on, only a member about to die gets it during a pull.
- Warrior between levels 72 and 79: Chaotic Cyclone is recognised as ready (it was only from level 80, when Fell Cleave turns into Inner Chaos) and goes from two enemies on, a sure critical direct hit on both instead of one Fell Cleave.

## Healers

- **`Stop healing when enemies will die within` now holds for healers too**, as its text says: before, it stopped
  only the healing of tanks and damage dealers that heal. It still heals while a party member is in danger or an
  announced area hit would put one there, so the end of a pack saves the healing GCDs and MP the enemies' death makes
  needless without leaving a member in danger unhealed.

- **A heal over time carries only a member the measured hits leave out of danger.** Only a hit on a member no enemy
  attacks counts as measured, so a hit on the tank alone no longer lowers the line below which the heal over time is
  trusted.
- **Your own heals over time count for you as for every member.** With the single-target heal flags on, you were
  healed even while your own heal over time would carry you out of danger, and the shortcut that heals you first took
  you also under a shield or invulnerability; both now hold only where they hold for any member.
- **`Heal and protect yourself while the raise protection lasts` off lets you act at once after a raise**, as its text
  says: before, every action still waited out the 5 seconds of protection.
- **The last resort counts every area cast on screen.** A cast neither on a list nor aimed at the member was skipped,
  and a wave of such casts could kill the tank while Benediction was held; every cast now counts, an unlisted one that
  reaches the member as unmeasured, and a release by a cast holds until a GCD after its bar ends, so the hit that
  follows still frees the heal.
- **Healers keep their damage over time on a boss with adds.** With three or more enemies Holy, Gravity and, from level 72
  to 81, Dyskrasia took every GCD, and the boss lost Dia, Combust or Eukrasian Dosis for good. The due damage over time now
  goes first where it brings more than the area spell would on everything it hits. A Holy that can still stun goes first.
- **Scholar: a critical Adloquium for the party before a predicted raidwide.** With a BossMod module, Recitation, Adloquium on yourself and Deployment Tactics now replace Concitation when the raidwide is far enough away: about twice the barrier for the same GCD. New option "Spread a critical Adloquium before a predicted raidwide", on by default.
- **Scholar:** Energy Drain starts one GCD per remaining stack before Aetherflow or Dissipation instead of always two.
- **Sage:** Krasis now also goes on the tank ahead of Taurochole and Druochole, below "Health threshold tank party member needs to use Krasis", unless the tank is about to fall.
- **White Mage:** in high-end duties, Afflatus Misery no longer waits for a buff window that will not come before the target dies.
- **Scholar:** on a boss, Baneful Impaction waits for your party's raid buffs, at the latest until Chain Stratagem runs out. A damage over time keeps the buffs it was applied under.
- **Sage:** Toxikon goes in place of Dyskrasia or Dosis wherever it deals more, which is on every pack of two or more. It used to be kept for movement only, and the Addersting your barriers earned went to waste. On a single target it goes with a full gauge while your own barrier stands.
- **Area heals stop when a debuff lets almost nothing through, now in Windurst too.** The HP Recovery Down of The Third
  Walk was not recognised, and several area heals went to members on whom 1 to 2 % arrived. RSR now reads every status that
  lowers the healing you receive; the first area heal measures it, the next ones count only what still arrives.
- **Heals no longer go to a member on whom nothing arrives.** Under a debuff that nullifies healing the member stayed the
  lowest of the party and took heal after heal while someone else went without. RSR reads such debuffs from their text and
  measures the rest: when less than natural regeneration arrives, the next heal goes to someone it helps.
- **"Stop single-target GCD heals once the target is above the threshold (Experimental)" stops only for the healing of
  others.** With another healer's regen on the target it also stopped when natural regeneration lifted the target just over
  the threshold. The cast now ends only when the target would still need it without what others healed.
- **A dispel delay no longer lets Doom run out.** With "Dispel delay range" above 0, RSR stopped waiting one GCD before a deadly
  status ended, often too late for Esuna to land. It now stops waiting two GCDs before.
- **"Withhold healing under Living Dead" now checks that the dark knight can survive it.** Healing is held back only while an enemy
  is in his reach, he can act, no downtime is announced and a healer stands ready. Otherwise he is healed normally. In three
  recorded cases his own attacks brought most of the healing Walking Dead asks for.
- Scholar: with Recitation up, Excogitation now heals a member at half HP or below instead of Lustrate - free and a sure
  critical, where Lustrate spent an Aetherflow.
- **Sage: "Use GCDs to heal" is on by default**, as on the other three healers. Off, a member below your healing thresholds waited beside a second healer until they were about to fall. A value you set yourself stays.
- **Sage: Kardion follows the enemies to a healer or damage dealer too.** With a living tank it only ever moved between tanks, so with a pack on you after the tank's raise it kept healing the tank nobody was hitting. It now goes to whoever takes the most danger, after one GCD. A boss turning to someone for a cast does not move it.
- **Healers: a cleanse of Doom waits for a member about to die, and the shortest Doom goes first.** Doom was cleansed before any heal even with seconds to spare, and the nearest bearer came first. The heal now goes first while one GCD per bearer and one spare remain.
- **Healers: a stunned or paralysed tank is cleansed before ordinary heals.** In a big pull his cleanse waited until nobody needed healing, so he could not mitigate for the whole duration. It now goes first unless a member is about to die.
- **Healers: a damage over time on several members is cleansed when no heal over time answers it in time.** With Whispering Dawn or Physis on cooldown, or "Heal over time against an enemy's damage over time" off, it was neither cleansed nor healed against until HP fell to the threshold.
- Out of combat, actions that only strengthen a heal now wait with it: Zoe, Krasis, Soteria, Synastry, Recitation, Emergency
  Tactics, the Arrow and Mantra. During a countdown they still go.
- "Stop single-target GCD heals once the target is above the threshold (Experimental)" now also works for the heals cast when
  there is nothing else to do, judged by their own line, and for heals begun shortly after an idle moment.
- "Heal over time against an enemy's damage over time" now counts announced hits of known size: a member the damage over time
  and the hit together would take below the heal threshold gets the heal over time before the hit instead of after it.
- Party mitigation takes turns only on small area attacks. Before one that takes 25 % of max HP or more, as measured, every ready
  tool goes out: White Mage, Astrologian and the tanks no longer hold the second one back. Scholar and Sage now take turns too.
- "AoE usage: Off" no longer keeps Assize, Macrocosmos and Pneuma back in a boss fight: they heal the party and go, as long as they would hit no enemy that is not fighting yet - also with "Don't pull new enemies with AoE" off. Earthly Star spares such enemies there too.
- **Healers on the move refresh their damage over time by the MP they have.** When no spell can be cast, Astrologian and Sage used to refresh early only in the second half of its duration. Now a full MP bar allows it at any time and it stops at the line of "Use Lucid Dreaming below this MP", so the MP stay for heals and raises. Scholar refreshes Biolysis early in its last seconds, where that beats Ruin II.
- When only one member needs healing but the whole party has taken damage, the healer now casts the area heal instead, if it restores more in total and also lifts that member over your single-target threshold. In our model this costs about two heal casts less per three minutes and fewer members die. The heal thresholds stay as you set them.
- Lucid Dreaming now goes below 6,400 MP by default instead of 6,000: a little earlier, and hardly any of it runs over a full bar. A value you set yourself stays.
- Scholar: Deployment Tactics goes only when the members around its target gain more barrier than they already carry, and the barrier lasts until the announced hit. Before, it could be spent on a party already under barriers of the same size, where the game changes nothing.
- **Members standing in Asylum or Sacred Soil count as regenerating.** The game puts the healing status only on the healer who laid the area, so everyone else in it was treated as if nothing healed them and got a heal earlier than needed. RSR now reads the area's own healing ticks: the thresholds for members with a heal over time apply, and the option that cancels a heal another healer made needless counts those ticks as well.
- **Sage: Kardion goes where the biggest enemies strike.** With enemies on several members, RSR picked the bearer by the damage
  measured so far. It now picks by the maximum HP of the enemies on each member, which named the member about to take the most
  damage more often (84 % against 80 % of the possible damage, 18 logs). The measured damage decides between equals.
- The health forecast now counts the seconds a member stood at full health, so the fall after a long safe stretch is no longer read as far too slow: more members survive repeated unannounced hits, for 0.7 to 5 more heal spells a fight.
- Astrologian, levels 80 to 95: under Neutral Sect the party now gets the Aspected Helios barrier before an announced hit, and Horoscope goes before Aspected Helios.
- A hit that lands is no longer taken off the health a second time in the frame it lands. That could mark a light series of hits as heavy or end a hold on heal over time too early.
- Healers: a member under a healing debuff is no longer dropped as a heal target because a weak area heal brought him little. RSR measures the share that arrives.
- Sacred Soil against a boss, Earthly Star as an attack and Asylum on a single member now go while you move when their own option says so; "Use them while moving" held them back.
- "Move Forward" uses Loom with nobody in front of you.

## White Mage

- **`Enemies in Holy's radius before holding` counts in Holy's radius**, as its text says, not in the whole
  25-yalm range: a boss with adds standing apart no longer makes Holy wait for a barrier.

- **The early Dia waits behind the filler heal.** With `Use DOT while moving even if it does not need refresh` on,
  Dia was put on again before it was due even while a member stood below the line of `Use GCD heals when there's
  nothing else to do`; it now steps back for that heal, as the early damage over time of every other healer already
  did.

- **BeirutaWHM no longer hard-casts Raise just because Thin Air is up.** Its own raise branch cast Raise for eight
  seconds under Thin Air whatever `Hard-cast raise` allowed, also with no hard cast at all and while a second healer
  was alive; the central raise path now decides for it as for every other rotation.
- **Another player's stun no longer holds Holy.** A tank's longer stun on one enemy made Holy wait a GCD while the rest of
  the pack was already moving again. Only the stuns Holy put on count now.

## Raise

- **Swiftcast is taken only before a raise with a cast time.** Before every raise of the content, Occult Raise
  included, which has none, Swiftcast was taken and then lapsed into the next damage spell; it was then on cooldown
  for the next raise that needs it.
- **Raise: Swiftcast waits for a heal that saves a life.** It was pressed for a raise while the next heal would have kept a member alive, and with Swiftcast up that heal was held back. "Raise first" and your own raise command still take it at once.
- **Raise: a healer just raised raises the next one at once.** "Heal and protect yourself while the raise protection lasts" held every raise for up to 5 s. It now goes while no announced hit lands within the protection.
- Whether a dead member can be reached past walls is now the game's answer, not RSR's own line. A body the game lets you raise is no
  longer left lying, and one it does not let you raise no longer keeps the others waiting.

## Machinist

- **Flamethrower waits for any announced area attack**, also one too small to mitigate: the rule asks whether you may
  have to move, not how hard the hit lands.
- **Queen Overdrive before the last enemy falls** goes by the corrected forecast of the group's end; the old one ran
  long in the last seconds, so the finisher could come too late to land.
- **Double Check and Checkmate go as soon as a charge is ready**, also with `Burst automatically` off. Before, with it off, they waited until their charges were nearly full, so the recast each Blazing Shot takes off them in Overheated was lost.
- **Reassemble takes Drill too while a damage window is open.** Under a raid buff another member set, or under your own tincture, Reassemble goes on whichever tool comes next; Drill hits as hard as the others. Against several enemies it still waits for Chain Saw or Excavator.

## Black Mage, Pictomancer and Red Mage

- **Ley Lines waits for any announced area attack**, for the same reason as Flamethrower.
- When the enemies are out of reach for a moment in a fight, you stay in Astral Fire while Flare Star is still ahead (below its level: with at least half your MP) or Manafont is ready, instead of dropping your fire phase with Transpose after 2.5 s. With no MP left and Manafont ready, Manafont goes in the pause.
- Pictomancer: in the last 30 s before Starry Muse the portrait (Mog of the Ages, Retribution of the Madeen) and the last charge of the Living Muses wait for it. A waiting portrait goes before the muse that paints the next one, and Fanged Muse no longer goes only under Starry Muse.
- Red Mage: the mana the melee combo waits for before Embolden follows from the time until it returns, your GCD and the mana a spell gives, instead of fixed steps. With the burst off or Embolden switched off the combo no longer waits.

## PvP

- Black Mage: Xenoglossy goes at any health while both charges are full. Dark Knight: Shadowbringer keeps its HP cost while you are falling towards the critical range, unless Dark Arts makes it safe.
- **Aetherial Manipulation rushes to a friend or a foe**, and **Corps-a-corps is held by the gap closer limit** like
  every other damaging jump.
- **Guard comes before a shielding Limit Break.** Phalanx, Mesotes, Sky High and Eventide went first wherever "Use Guard below this HP" was reached, spending the gauge on damage Guard would have stopped. They now go first only when you are near death, and otherwise once Guard cannot be used and you are still falling - under Primal Scream's Unguarded as well, where they never went.
- **Viper: Guard under Hardened Scales.** Hardened Scales halves the damage, Guard takes 99 % of it; RSR no longer leaves Guard out there.
- **Dark Knights under Undead Redemption and Gunbreakers in Relentless Rush are targets again.** Both counted as invulnerable, though damage reaches them. RSR now attacks a Dark Knight under Undead Redemption when nobody else is in reach - others first, as he cannot die for its 10 s - and never spends a finishing Limit Break on him.
- **Purify frees you from Bind when you ask for a move.** With "Use Purify on Bind" off, a move command or a pressed action that Bind blocks now brings Purify first, then the move. Without your command Bind runs out, as its MP heals more through Recuperate.
- **Tanks no longer punt your party's target away with Full Swing.** Its 30-yalm knockback now goes against an enemy who attacks a player about to die (you included), one it kills, one under Guard whom a ranged party member still reaches afterwards, or one who cannot be pushed. Your own press goes on anyone.
- **Self-heals in PvP follow your thresholds and your forecast health.** Lady of Crowns, Microcosmos and Meisui went at fixed values, Earth's Reply by the health shown now. Meisui now goes below your single heal threshold for spells (65% by default, 50% before).
- **"AoE Count" works for Limit Breaks around you.** Relentless Rush, Tenebrae Lemurum, Contradance, Celestial River and Seraphism ignored it; they now wait for the number of enemies you set, one by default.
- **"Move Forward" and "Move Back" move every job in PvP that has an action for it.** Only Dragoon, Samurai and Summoner moved before. Forward goes to the enemy you selected, otherwise to the farthest target inside "Movement target angle"; Reaper and Astrologian go back to where their own dash began.
- PvP: Orogeny, Rampage and Backlash no longer go off when every enemy around you is under Guard or invulnerable, and "AoE usage" on Off holds them.
- PvP: RSR turns back on when you respawn, as it was before you died (Turn back on when you respawn in PvP, on by default). Turning off automatic healing or healing as a non-healer now holds in PvP too.
- PvP: the Low HP targeting type and the finishing Limit Breaks count the barrier and the damage taken of the target: an enemy under Rampart is no longer hit before a vulnerable one that falls sooner.
- PvP: Chain Stratagem and Phantom Dart go on the enemy most of your party attacks, no longer waiting for a target under Guard; an enemy whose Guard is halved can be attacked with every action.
- PvP: an enemy under Nebula, Chiten or Wreath of Ice is attacked when the hit kills, or - except Chiten - when nobody else is in reach and the hit takes more than it costs you.
- PvP: Zantetsuken leaves out an enemy whose barrier would let them survive it and takes another one with Kuzushi.
- PvP: Full Swing strips Guard from any enemy in reach; Guard keeps that enemy in place, so no ranged party member has to be near.
- PvP: Bravery goes to whoever of your party the most enemies are attacking, or to you while nobody is attacked.
- PvP: Smite goes by default at 50 % of the target's HP instead of 25 %; Swift waits until an enemy targets you; Holy Sheltron also goes while an enemy targets you from afar.
- PvP: Southern Cross saves a member in danger, otherwise strikes or heals where it brings more; Summon Bahamut appears among enemies, Summon Phoenix among your party; Advent of Chocobastion goes once an enemy is within reach of Star Prism.
- PvP: Eventide goes for damage only where it strikes enough enemies to pay for your HP, otherwise it is kept for when Guard cannot save you; Sky High waits until an enemy targets you or two stand in its reach.
- PvP: defensive actions such as Radiant Aegis, Arcane Crest, Forte, Heart of Corundum or Stoneskin II now go whenever an enemy targets you or a party member, onto the member most enemies target; with a living healer in the party they hardly went at all. Rampart waits until your HP are falling fast.
- PvP, Viper: Snake Scales now goes when an enemy targets you and one stands close enough for Backlash, and Backlash is pressed as soon as waiting gains nothing more. You keep attacking under Hardened Scales; before, the rotation paused for its whole duration. Rattling Coil waits until both charges of Uncoiled Fury are spent.
- PvP, Samurai: Hissatsu: Chiten waits for an enemy that targets you once your limit gauge is full, because Zantetsuken needs its mark. Mineuchi now also goes on a target without Kuzushi when it will be ready again before the next Chiten; before, it stayed unused for a whole fight without one.
- PvP, Reaper: Perfectio no longer runs out unused when no enemy drops below its threshold. A moving Reaper keeps the last stack of Enshrouded for Communio while Harvest Moon can fill the gap, and Harvest Moon keeps one charge for a target below half HP or out of melee reach. Plentiful Harvest and Tenebrae Lemurum are lined up with Death Warrant.
- PvP, Dragoon: Nastrond waits until Life of the Dragon is about to end instead of cutting it short, so your strongest attacks get its bonus. Horrid Roar goes when an enemy it reaches targets you, and Chaotic Spring when you need its healing.
- PvP, Monk: Riddle of Earth starts when an enemy attacks you, and Earth's Reply waits while the damage you take still raises it. Wind's Reply is followed by Fire's Reply so Pressure Point lands, Rising Phoenix keeps a charge for Phantom Rush, and Thunderclap shields you or an attacked party member within your leap distance.
- PvP, Ninja: Three Mudra goes into Goka Mekkyaku and Hyosho Ranryu before Forked Raiju, Huton shields you when your HP are falling towards the critical range, and Meisui heals you instead of the member the target order names. Fuma Shuriken keeps its charges for the moments without an enemy in melee range.
- PvP, tanks: Paladin uses Shield Smite before Confiteor and the blades, and Intervene within your leap distance. Warrior spares his HP in the critical range. Dark Knight draws enemies in with Salted Earth from its full radius and heals with Impalement as soon as the healing fits. Gunbreaker lines Rough Divide up with Gnashing Fang and Fated Circle and keeps one charge for your own command.
- PvP, ranged: Bard spends Harmonic Arrow with all four charges or to finish a target, and casts The Warden's Paean on himself before an affliction lands. Machinist keeps a charge of Analysis for Drill and fires Scattergun earlier. Dancer has a new option "Dash with En Avant for damage" (off by default), and Honing Dance also goes under En Avant.
- PvP, casters: Black Mage stays in the fire phase while standing instead of alternating with ice, and uses Burst for its barrier when his HP is falling. Summoner keeps using Necrotize during Bahamut and Phoenix. Red Mage opens his melee combo with Corps-a-corps when already in reach. Pictomancer uses Holy in White when its heal is missing, keeps Comet in Black while moving, and shares his barrier with Tempera Grassa.
- PvP, healers: White Mage uses both charges of Cure II, and Aquaveil now also goes to party members (on by default) and shields whoever is about to fall. Scholar casts Biolysis between two Expedients, spreads his barrier with Deployment Tactics, and calls Seraph for a single hurt member. Astrologian keeps a charge of Double Cast for healing. Sage moves Kardia to the member under attack.

## Blue Mage

- **Conviction Marcato comes first among the cooldowns while Winged Redemption lasts.**
- **Masked Carnivale: Flying Sardine interrupts enemies immune to piercing.** "Don't use aspected actions on enemies immune to that aspect" also held back the interrupt, so Golden Tongue on stages 2 and 9 went through. It now holds back only spells meant for damage. If the interrupt does nothing to such an enemy, RSR stops trying on that kind.
- **Masked Carnivale: a stand-in does what the guide's example does.** Where a stage guide names a spell only as an example and it is not learned, the window proposed any spell of the same element, such as a magic spell with a cast time for the instant physical filler of stage 32. It now looks for the same kind: element or damage type, instant where the example is, a stun for a stun, a heal for a heal. Self-destruct and Final Sting are never proposed as fillers. The list is translated, and German enemy names no longer show grammar marks.
- **Masked Carnivale: "Apply" keeps the spells every stage needs.** With a full set it overwrote whatever the stage guide does not name, a heal or Flying Sardine included, because the guides take them for granted. Aetheric Mimicry, a heal, a magic and a physical filler and an interrupt are now part of every stage's list, so they stay or are added. Each spell the window would add names the one it replaces before you click.
- **Blue Mage: Flying Sardine interrupts first, stuns only where they work.** RSR cast Bomb Toss and Faze (2 s) before the instant Flying Sardine, even at enemies immune to stuns. A stun now goes only at an enemy that can be stunned and only when it lands before the cast ends. "Stop an enemy's cast with the job's stun or a sleep (experimental)" uses the stuns of your set before Sleep, against casts the game does not mark interruptible as well.
- Blue Mage: Moon Flute now waits for the best window within reach instead of taking the first one that pays, and each ability waits for it only as long as that pays. Breath of Magic and Mortal Flame get Bristle and are left alone while another Blue Mage keeps them up. The Rose of Destruction, Protean Wave and Malediction of Water no longer knock enemies out of a pack. As tank or healer, Matra Magic leaves its recast to Dragon Force and Angel's Snack. Quasar goes on a single enemy too, so J Kick jumps less often. Perpetual Ray into Sharpened Knife is used in melee range and dropped if its stun turns out too short.
- Blue Mage: "Use Low Chance abilities" is on by default. Level 5 Death goes first, then Missile, with Doom and Tail Screw only without Missile in the set, each only where the HP it can take beat the filler, and less and less often against a kind of enemy they do nothing to. Bad Breath lowers the damage of announced hits on the party by default and interrupts casts when Flying Sardine cannot. Blood Drain and Divination Rune wait until the MP for Angel Whisper or White Wind run short. The thresholds for Devour, Missile and MP are gone, and so is Snort as an interrupt, which it is not.
- Blue Mage: White and Black Knight's Tour now take turns wherever that beats the best filler; before, they never started in a set with a filler stronger than Sonic Boom. In the Masked Carnivale the proposed set adds both tours on stage 6 and Missile on stages 22 and 24, and low-chance spells leave enemies alone that the briefing lists as immune.

## Tanks and melee

- **Low Blow and Leg Sweep stop the casts your interrupt cannot take.** An interruptible cast under 2 seconds, a cone,
  a ring or a small area, or any cast with `Interrupt enemy casts` off, was stopped by healers and casters but not by a
  ready Low Blow or Leg Sweep. Low Blow now also covers casts while Interject is not yet learned.

- **An enemy of your own FATE attacking a party member is provoked again.** With `Provoke any enemy not on the Don't
  provoke list` off, RSR provoked no enemy of the FATE you take part in at all, not even one on your healer; it now
  treats them like any other enemy: one on a party member is taken, one on another player is left to them.
- **A tankbuster marker now counts until its hit lands.** It was forgotten after five seconds, but in 30 recorded evenings
  226 of 483 hits after such markers came later, up to 3.5 seconds after that. The defence, the help for the marked member and a
  planned invulnerability now stay ready until then, using the seconds the marker names and what RSR measured before.
- **One missing hit no longer costs a known tankbuster marker its defence.** When a marker brought no hit once, for example at
  a phase change, RSR ignored it the next time. A marker that has brought a hit in the area before is now ignored only after
  two misses in a row.
- **Healing before mitigation in a pull**: Reprisal, Arm's Length for its Slow, Camouflage, Bulwark, Dark Mind and
  Oblation on yourself now wait like the big mitigation and Rampart, until your health, net of every heal, is heading below
  your line. Your short mitigation still goes at once. In the model the tank dies about a fifth to a quarter less often
  when a pull presses the healer; the healer casts 1 to 3 % more heals. The settings are now called "Hold mitigation in a
  pull until your health needs it" and "Health your mitigation waits for"; your values stay.
- **A tankbuster only BossModReborn announces now gets the other tank your help.** Intervention, Nascent Flash, The Blackest Night and Heart of Corundum went to the co-tank only for a marker on him or a cast RSR knew. When BossModReborn's prediction names as many party members besides you as there are other living tanks, the help goes to them. A tank who stands under Hallowed Ground or Superbolide past the predicted hit gets none.
- **Tanks: a member about to fall gets your protection when your invulnerability can take the tankbuster instead.** Against a measured tankbuster you kept Heart of Corundum, Nascent Flash or Intervention for yourself unless the other one was a healer or tank. Now a damage dealer gets it too, and your invulnerability covers you. The Warrior's Shake It Off likewise goes for a raidwide that kills even one member. Living Dead does not count for this.
- **Tanks: a Dark Knight co-tank under an emergency Living Dead is relieved of the enemy.** "Take the enemy from a co-tank in danger" left it on him, so the next hit sent him into Walking Dead, which kills without a full heal. With a tankbuster aimed at him the enemy stays.
- **Tanks: a co-tank is relieved before the first tankbuster and before a harder one.** "Take the enemy from a co-tank in danger" only reckoned with the last tankbuster seen in the fight. It now uses the hardest one learned from that enemy and acts two GCDs before its cast, so healing gets its chance first.
- **Tanks keep their cooldowns when a tankbuster is the other tank's.** When BossModReborn announces a tankbuster right behind a raidwide, it cannot say yet whom it hits. RSR now reads markers, casts and whom the boss attacks before it spends Rampart or the big mitigation. If such a hit lands on you after all, RSR counts unnamed tankbusters as yours again in that duty.
- **Tankbusters of several hits are learned whole on every job.** A job with a short global cooldown, such as Monk, split a series like that into single hits, and a tank later planned for one hit instead of the sum.
- **Tank swaps also react to a resistance down from a tankbuster.** Some bosses mark the swap with a lowered resistance instead of a Vulnerability Up. RSR kept the enemy on the tank who carried it, and could pass it to a co-tank who carried it too. It now counts like a vulnerability once a tankbuster has laid it in the current area.
- **Tankbuster markers are learned per boss.** Bosses of one dungeon often share the same marker, and the tank prepared for the previous boss's hit: its size and its timing. Each boss now keeps its own entry.
- **The ranged attack on an enemy hitting the healer needs your stance.** Without it, a second tank kept throwing at that enemy for up to twelve GCDs and never pulled it off.
- **Paladin: Passage of Arms protects the party even when you have to walk.** Its mitigation lies on the party for five seconds from the press on, so RSR now starts it for a raidwide in that time even if you stand in an area. With "Lock movement while casting", it holds you in danger only when that decides whether a member survives.
- A tank's area attack around himself no longer waits for an enemy with spikes while another enemy it would hit is attacking a member who is no tank. It needs his stance, stops when his own HP are critical, and is tried at most twice per loose enemy.
- All four tanks hit every enemy around them twice before single-target chains: when the chosen weaponskill would miss an enemy that attacks a member who is no tank, or one the tank has hit at most once, the area combo goes first. Actions that hit it anyway stay, and a running Gnashing Fang chain or expiring stacks of Inner Release, Delirium or Requiescat are not interrupted. Below level 72 the Gunbreaker also uses the Gnashing Fang chain and Burst Strike in a pack only where they deal more than the Demon Slice combo.
- **The step into a positional's side stays a step.** BossMod now walks you at most an eighth of a turn around the
  target; before, it could lead you from the front all the way behind it. Without a BossMod module for the fight it only
  takes you over an edge you already stand at, because BossMod then knows only areas with a cast bar. A hit that would have
  found you at the old place too, such as a marker on you, no longer stops the move for that target. Setting: "Move into
  positionals through BossMod".
- Monk: on exactly three enemies Four-point Fury gives way to Twin Snakes and Rising Raptor, and Rockbreaker to Demolish and Pouncing Coeurl while you stand for the positional, because they deal more there. Below level 82 the same goes for Arm of the Destroyer. From four enemies on nothing changes.
- Samurai: Enpi is used out of reach from the start of a high-end fight, no longer only after the first 15 GCDs. Closing in, Samurai, Ninja and Reaper now count the gauge their ranged attack fills when they decide whether to wait for the first melee hit; Samurai waits up to 0.6 seconds less.
- **Reaper uses the instant Harpe after Hell's Ingress.** Ranged attacks of melee jobs and tanks now wait after a leap onto a target only, and for one GCD at most: after Hell's Ingress the free Harpe goes, and a target that runs off after your leap no longer leaves the GCD empty. Unmend waits after Shadowstride as well, so it no longer takes the place of a melee GCD.
- **Rampart and the big mitigation no longer wait a fixed time for each other.** Outside a pull and without a measured tankbuster, Rampart waited 30 seconds after Sentinel, Vengeance, Shadow Wall or Nebula, and those waited 60 seconds after Rampart. A tankbuster in between hit you with neither although one was ready. Now each goes once it is ready and the other has run out.
- **Gunbreaker and Dragoon use their burst in packs again.** From level 90 to 99 the Gunbreaker never used No Mercy on three or more
  enemies, and with it Double Down and Bow Shock stayed out. From level 40 to 61 the Dragoon held every ability in a pack. Life
  Surge now goes on the last step of the Dragoon's area combo.
- **Monk uses Masterful Blitz below level 68.** With the default setting it waited for Riddle of Fire, which is learned at 68; the
  first one stayed ready all fight and locked Perfect Balance as well.
- With no healer alive, a tankbuster that hits twice counts as one: mitigation is kept for the next tankbuster instead of being spent on auto-attacks.
- Monk and Ninja: with "Burst automatically" off, RSR no longer presses Riddle of Fire, Trick Attack or Kunai's Bane, and what waits for them goes on its own recast. Assassinate goes from level 40, before Suiton is learned.

## Beastmaster (The Masked Crucible)

- **A familiar about to fall no longer leaves you carrying past your window.** When the familiar's next loss would fell
  it and you would not hold your own HP above `Your HP floor` until Snarl is ready again, RSR chose neither Snarl nor
  Challenge and you kept the enemy down to the floor; it now gives the familiar everything with Snarl. While you do
  hold your window, Challenge still takes the enemy back.
- **The shop counts the HP reserve of an item that afflicts you only with gear that resists the affliction.** The
  Potion of Feral Constitution, whose Pollen no gear resists, no longer counts as a heal, and its shop line no longer
  ends in an empty "while you carry a".
- **Score with no familiar at the board's cap is offered only where it passes measured safe.** It was offered as soon as
  a smaller team would have won more than half of the runs counted, which leaves up to half of them with a fall or a
  loss. With none at the cap, Score now picks only among team sizes and teams of one kin that carry the board's
  measured losses with one in reserve, and is offered where that team does; otherwise the board plays Safe win.
- **Level once every familiar stands on rank 25 no longer takes Score's risk.** It played as Score with the odds over
  the runs counted; it now shrinks the team only as far as the measured losses are carried with one in reserve.
- **A pull's window counts the enemy's measured walk.** RSR judged whether your HP carry a pull by an arrival at your
  own running speed; the enemies measured walk slower, so the window came out short. It now counts the slowest approach
  measured for that kind in the area (after a pull or a Snarl), else the slowest of another kind there. Whether Snarl is
  ready by the arrival still counts your own speed, the earlier arrival.
- **An elite or final fight never measured counts as a full HP bar.** The shop, the way recommendation and the bonus test
  counted it as heavy as the heaviest fight measured; the final fight of board 1 cost about twice that, so the shop
  recommended about half the healing needed and the way called a branch without a rest safe. In a board's first run the
  shop now buys healing and the way recommends the rest for it; once the fight is measured, its own load counts.
- **The only Soulkin familiar is kept for a fight with an interrupt from the first run on.** RSR knew a fight's
  interruptible casters only after seeing one cast, so in a board's first run the familiar fought on a horn before the
  Administrator and was missing at Confound (confused for 12 s). The fights BossModReborn's Crucible modules name for
  Soul Crush now count as well, for the reserve, the horn choice and the team. The reserve now weighs what a use costs
  in the dearest such fight still ahead, not the largest loss on the board, so it no longer keeps the familiar off a
  horn before a light fight with an interrupt.
- **No area attack fells the abaddon piece while a morpho piece lives.** Areas that caught it were allowed for its many
  HP; once its HP fell within one of your hits, an area could fell it before the last morpho, and every further morpho
  death then confused you. Areas now leave it once its HP are within your largest hit on that board.
- **Several attackers landing together now count.** The familiar's potion mark, Challenge and Snarl read the largest
  single hit and the loss per second, so a familiar held by four enemies hitting 100 each fell at 400 HP when their
  hits landed in the same GCD. Each enemy's largest loss within a GCD, on you and on your familiar (or that of its kind
  in the area), is now summed over the enemies attacking; the potion uses the sum where one potion can cover it.
- **A damage item that saves the familiar goes under an item bonus too**, when the familiar would fall before the next
  weave window - the danger its potion already went for, at the same price. Before, the bonus held the throw back and
  the familiar fell where no potion could cover it.
- **The familiar's potion before any measured hit reads the forecast health**, as `Use HP potions below this HP` does.
- **Hits that Blink or Excellence nullified now count.** They arrive with no damage and were left out: gear granting
  Blink was weighed on hits it had already taken away, so it could be sold or swapped for less, after which those hits
  landed; and the load learned for a fight lacked what the Tome of the Impervious nullified. Each such hit now counts
  with the mean of its action's hits that landed in the fight, in the heaviest fight's hits and in the fight's load;
  taking a load back to no gear leaves out what the gear nullifies, so nothing counts twice.
- **The Coward's Knife's Guerrilla Tactics now counts.** The status it grants after fleeing (+18% damage, +4% evasion)
  was weighed with nothing, so the knife could be sold or swapped for less. It now counts in the pace and against
  physical hits by the share of fights it stands in: all of them once it is on you (the status lasts the whole run),
  otherwise from the knife's escape chance and the fights measured between two camps, one stack. The shop line names
  that share.
- **Reflect counts only as far as it is seen to work.** In the recorded fights it turned none of 19 magic hits away,
  yet every magic hit under it counted as stopped: an announced spell met the Tome of Reflection instead of Crucible
  Tannin and landed in full, and the shop bought the tome and weighed the Water Shield's Reflect as protection.
  Reflect now protects at the share of magic hits it is measured to turn away (none until it does): the tannin goes
  against a magic hit unless that share reaches its mitigation, a standing Reflect no longer holds it back, and the
  shop buys the tome only once Reflect has worked.
- **Damage, buff and healing items share the final fight's last GCDs.** Each kind counted only its own items, so with
  healing and damage items held both opened about as many GCDs before the end as their own count, the healing went
  first and the damage items waiting for more enemies expired with the board. Now damage, buff and tome items open
  as many GCDs before the end as all of them and the healing together, plus one for the item to land, and the healing
  keeps its window at the very end, where it counts for your HP.
- **The horn choice learns from Trick and Release without misjudging auto-attack weaknesses.** The measured damage per
  potency of a familiar's Trick and Release was set against an estimate that counted its auto-attack too: a familiar
  whose auto-attack strikes the weakness came out about 8% low, one whose Trick strikes it about 8% high, even where
  the estimate was right. The measurement now meets the estimate of the same two sources and corrects only their part
  of the familiar's damage; the auto-attack and Parting Blow keep the estimate.
- **Spare healing can top you off at the end of the final fight even under an item bonus.** It stayed in the
  inventory whenever Economic Ethos or Habitual Hoarder stood, though on Board 3 a heal from 56% to full brings about
  945 points against 750. It now goes in the end window when its HP points by the board's learned slope, plus the
  bonus for ending at full, times the share of such heals seen to land before the fight ended (counted since RSR
  loaded, one unseen late heal included) outweigh the bonus it costs; until such heals were seen it stays as before.
- **The familiar's heal for "all familiars at full" no longer stakes Economic Ethos blindly.** In the last GCD it went
  whenever its 1,000 points beat the 750 of the item bonus, though two of five heals in that window came after the
  end. Under an item bonus it now goes only where its points times the measured arrival of such heals outweigh the
  bonus, and the largest heal is held back for the familiar only then.
- **The end of the final fight is seen in time.** The forecast that opens the end window for healing and damage items
  used the average damage of the last 30 seconds and came out about 1.5 times too long in the last four seconds, so
  some of these items went as the last enemy fell. It now uses the forecast corrected by how far off earlier ones were
  for the same enemy; measured over 104 enemies of the boards it lands at 0.9 of the time that was left.
- **Merchant's Eye and Thief's Eye are used in the fight they pay for.** RSR used them right after a win, still in
  the arena; the way back to the board ends their status, so the next fight never paid twice the tokens or three times
  the loot. They now go during the fight, after everything that protects you.
- **Damage and protection buffs go when they do something.** In the final fight RSR drank every timed potion at once,
  even while you ran to the enemy or out of an area. A potion that raises your damage now waits until an enemy stands
  within your reach and you do not have to leave your spot; the evasion potion waits until an enemy attacks you. Beastskin
  no longer goes the moment Borrow grants it but when you have to take damage - or for its critical hits before it runs
  out.
- **The route window drops the way you did not take.** There is no way back on a board. Where both ways of a fork began
  with the same kind of space, RSR could not tell which one you took and kept offering both until the next fight. It now
  reads the space you stand on from the board itself: the window closes when you leave the fork, and shop, campsite and
  item advice count only the way you are on. It also waits until you are back on the board after a fight.

- **Capture is blocked only by your own Interest Captured mark**, not by another player's.
- **Snarl against status 2552 follows `Use Snarl and Challenge ...` and `Only use Snarl and Challenge on Last Horn`**,
  and spares a Snarl for the final fight like the other Snarl path.
- **No item is bought for tokens alone while Economic Ethos stands**, and the last shop's point trades never sell a
  piece bought in the open shop or chosen by an earlier trade of the same list.
- **Item rule 7 protects the familiar against a measured aimed hit too**, and gear sold off no longer revives an
  empty-handed bonus already lost.
- **Eye drops no longer cost the score's item bonus for nothing.** Blind only lowers your accuracy; while an item bonus
  stands and you carry the way, the drops stay. Below your potion line they heal a quarter of your HP while Blind stands,
  and an antidote does while Poison stands, so that cure now goes before a healing item that still works later.
- **A Blessed Horn no longer costs the item bonus for a familiar the team replaces.** While an item bonus stands and you
  carry the way, the horn goes only to a healer of the final fight or when fewer familiars stand than there are horns.
  The shop and the treasure offer it on the same terms.
- **Snarl saves you on every horn.** With `Only use Snarl and Challenge on Last Horn` on, an earlier horn gave no Snarl at
  all, not even at your HP floor or before an enemy blows up next to you. Those now come on every horn; the setting limits
  only the swap by the HP settings.
- **The last enemy from a fight's start counts with everyone it called.** In the Crucible summoned enemies are gone with it,
  so once it is nearly down it is attacked before them and takes them along. If one ever outlives it, that enemy goes
  back to the old order.
- **Healing and protection go before damage in danger.** A familiar's healing Trick no longer waits for the axes, a
  finisher or a combo chain while you are in danger, and Rallying Cheer fills up its TP for it. With no familiar out,
  Beastskin in danger, Vileskin against a knockback, Soul Crush on an interruptible cast and Scouring Ash to cleanse go
  before the next horn. Of two equally strong familiars, the one that heals stays out longest.
- **Scaleskin waits for magic.** Its barrier takes magic only; it now goes when a magic hit reaches you or an enemy
  attacking you is known to hit with magic, instead of at any attack.
- **A stunning familiar also protects against a single enemy** when that enemy is known to be open to it.
- **Lowered accuracy ranks below real protection.** A familiar whose release only lowers the enemies' accuracy is called in
  danger, or put on a horn for safety, only when none that heals, protects or stops the enemies is available.
- **Familiars rest with you more often before a heavy fight.** The campsite now also counts how much your familiars heal you
  on the way ahead, instead of only the raw damage of each fight, as long as you stay above your potion threshold.
- **A fed familiar about to fall rests at a campsite.** Until now a fed one never rested without a Lassi or Lily Simular; now
  it does where its next use could fell it and the rest lifts it out of that danger.
- **Elemental protection counts on the boards.** Strut (earth) and Formic Pheromones (water, earth, ice) are now used as
  protection against enemies that strike with those elements, when no familiar that heals or protects is available.
- **Protective items go where they catch the most.** With no item bonus at stake, a held protective item is saved for a fight
  that would take you below your potion threshold, else for the one that deals the most damage, usually the final fight.
- **No team place is kept for knockbacks.** The recommended team no longer reserves a Vilekin for enemies that push you
  back; those knockbacks cost next to no HP, and the place now goes to a familiar that helps or to a smaller team's bonus.
- **TP recovery on beast gear is weighed at its full stated chance.** It counted for less than half of it until enough
  recoveries were measured, so the shop undervalued such pieces.
- **Stacking effects of beast gear are weighed as the game stacks them.** Each new stack renews all of them, and none stand
  when a fight begins: Thunder Armor counted for too much, Beastly Knife for too little.
- **Haste, damage and movement speed on beast gear are weighed steadily from the first fight.** One fight without enemy
  auto-attacks, or with nothing else, swung their worth in the shop to almost nothing or far too much.
- **How much a weakness counts no longer swings with the first few hits.** A board's first pair of hits set it to anything
  from 11 to 35 %, and with it which familiar stays out longest; it now starts from the measured 27 %.
- **"Sell and buy" tells potion grades apart.** A question about grade II passed as one about grade I.
- **Thief's gear no longer counts its loot rate as healing.** In 23 fights with it worn, a fight brought as many pieces as
  without. The shop also keeps slots for spoils from the first run on, and one odd fight no longer decides how many.
- **The shop now weighs purchases and sales together.** It used to pick one offer after another and trade afterwards; a
  strong piece that needs a sale or two is no longer missed for smaller ones bought first.
- **The shop no longer pays up front for protection from Paralysis and Poison.** In 51 measured fights Paralysis cost
  tenths of a second, yet Genji Gloves were bought against it for 1,190 tokens. Poison now counts with the HP it takes,
  about 4% a fight; only statuses that take control or kill are covered before everything else.
- The battlehorn is no longer held back in the seconds before an area hits your spot. RSR learns how early you walk off a
  hit and starts no spell in that time; the horn's one-second cast was held the same way, for about six seconds before
  every area, even while you stood still. A broken horn costs no GCD, so it is now called. Parting Blow waits instead
  when you are likely to be walking at the moment the next familiar could be called.
- The Treant's Acorn Bomb counts as protection: its Nightmare stops the target and every enemy around it for up to 30 s
  and does not end when they are hit. In danger RSR calls the Treant and uses that Trick first against enemies it can
  hold, on the boards by the resistance the game's sheet lists. RSR learns per kind of enemy where it does not work.
- Capture goes once more on a marked beast just before it falls, at the lower HP it has then; the first, safe mark stays
  as it was. If the game does not take the second one, RSR stops using it for the session.
- Kills by other players nearby no longer make RSR mark a beast at full HP.
- RSR now measures how many enemies the area attacks of your familiars really hit and picks the familiars for the horns by
  that. Before, every area counted as hitting the whole pack, which put area familiars ahead of stronger single hits.
- Below level 18, a familiar without a healing Trick leaves before a boss when you have one that heals.
- A battlehorn no longer waits for the next GCD when it comes up late: the familiar out deals more than the fraction of a
  GCD it costs.
- In a board's final fight, Final Sting now waits until shortly before the pack falls, so the Vespula fights on until then.
- A familiar poisoned so badly that it would fall is now sent off before that, so it stays available for the rest of the board; the
  Beast Potion counts the poison where no other horn is ready.
- **Shop: "Sell and buy" now buys what it sold for.** A sale could free a slot that was then kept for spoils, and the purchase
  was dropped.
- **Familiars sent off before poison fells them** are no longer counted as fallen, which made every later one leave earlier.
- **Blessed Horn:** a fallen healer is found behind another fallen familiar the item bonus keeps the horn from.
- **Shield Charge picks the middle of the pack again.** With "Only use damaging gap closers within this distance" at 0, it went to the enemy you touch, even at the edge of the pack. It has its own reach of 3 yalms and now picks the enemy there whose 6 yalms cover the most others.
- **Paired enemies fall together even when your hits are large.** With "Kill rules of known fights" on, RSR now also spares the weaker of two such enemies once your largest hit on this board could fell it while the other is far fuller. Before, one big hit could kill the first and set off the other's enrage.
- Beastmaster and Blue Mage without a tank and healer: an enemy raising a fallen one counts with the damage of that second life, so it is attacked first while it can still fall before the cast ends (the Lamia in the Medusa fight).
- Beastmaster: "Set the battlehorns between fights for the next one" also works once RSR has turned itself off after a fight, so a long way to the boss no longer ends with the pack's familiars on the horns.
- Enemy areas without a ground marker: with a BossMod module projected into the world, only the casts that module lists are left to it; every other one is drawn as without a module. Splatoon's projection no longer draws a second shape beside the module.
- Cones the game marks on the ground are no longer covered by a half circle from Splatoon's projection where it cannot read their angle.
- Sprint and Peloton no longer wait two to three seconds after a fight. Waiting told nothing about whether the fight was over and only made the way to the next pack longer.
- A settings file from before 7.5.8.29 no longer keeps old defaults nobody chose: the three-second wait before a raise, the wait after a fight and Lucid Dreaming at 6000 MP take the current defaults. Any other value stays.
- **Shield Charge keeps one charge for the way to the next pack.** RSR spent all three as damage, so none was left when you ran on. It now uses the others on the pack and leaves the last one to you. In the Crucible and while a boss fights, no pack follows, and every charge goes as before.
- **Alone, you strike the more dangerous enemy first more often.** The danger of an enemy now counts over the time it fights, not from its first hit, so an enemy that has just landed its first hit no longer jumps to the front. Replaying 147 Crucible battles, you and your familiars take about 4 % less damage. Beastmaster and Blue Mage without a living tank or healer.
- **Your TP now go where the combos hit hardest.** A combo's extra damage is a multiple of the skill that completes it, so the
  weaker of axe and Trick now opens and the stronger completes. RSR works out from both gauges, the standing heart and the
  recasts whether an axe, a finisher, Trick, Rally or Rallying Cheer comes next. Modelled against the rule before, your TP deal
  5 to 26 % more, by level and number of enemies. The two settings of the old rules are gone.
- **A lost fight no longer counts as measured.** Falling in a fight, or leaving it, tells only what it costs at least. RSR stored
  it as the fight's full cost, so campsite, shop and route sent you in too low the next time. It now keeps planning with a full
  HP bar until you have won that fight once.
- **Leaving a campsite without resting keeps the no-rest bonus.** RSR took the question on leaving for a rest and then advised
  resting at the next campsite.
- **The Beast Remedy Kit is judged only by an ailment that comes after it.** One that already stood when you used the kit ruled
  it out for the rest of the session.
- **In danger, RSR waits for the familiar that heals or protects you.** When its horn was less than one GCD away, RSR called
  another familiar and sent it off again a second later, which spent that horn for 90 s.
- **Danger measured in one area no longer counts for enemies of the same name in another.**

## Deep dungeons

- **`Deep dungeons: put further enemies that attack your party to sleep` renews a sleep only where it holds.** A
  sleeper hit by the party within the last GCD, one whose sleep broke early this fight, or one taking damage over time
  is no longer renewed: each would wake before the renewed sleep runs out, or is not to be slept again.
- **A sleep you cast by hand is not repeated.** After your own sleep cast ends, RSR waits one GCD for its status
  before choosing that enemy again; before, a press the game carried out without RSR left that gap open and the next
  GCD could cast a second sleep on the same enemy.
- Heaven-on-High alone: with no other magicite left and no Raising up, Elder Magicite now saves you from dying too
  instead of waiting for the boss.
- Deep dungeons: demiclones, Barkbalm and the pomanders against a boss are used in combat right after a weaponskill or spell, so their 2.1 s lock costs almost no time.
- Alone in a deep dungeon, a second magicite, demiclone or incense of the same kind can be used again in the same fight; it was taken for refused when it moved up into the used slot.
- Deep dungeons: against a boss, RSR uses one pomander or stone per GCD. Several in a row pushed the next GCD by about two seconds each.

## All jobs

- **A ground-targeted action you press by hand now lands where you click.** Every action without a ground target that
  runs while the game shows the placement circle closes it, and RSR kept pressing, so a caster's Limit Break such as
  Teraflare never went off, and Sacred Soil or Asylum by hand only when you clicked before RSR's next action. RSR now
  presses nothing while the circle is open and takes its own queued GCD out of the game's queue, which would otherwise
  close the circle the moment it fires. Only what saves a life goes past: a heal or shield that reaches a party member
  about to die, the tank's invulnerability against a reported lethal hit, and the tankbuster plan's mitigation.
- **GCD counts use the running GCD length again.** Inside Overheated, Enshroud and dance steps, upstream's change made
  every "within N GCDs" use the long length, so windows counted in GCDs came too early.
- **Rules that hold for the boss read your enemy target.** The hold that costs a use, the return of a buff after death,
  the fight-end charge release, the last weaponskill on a target and the Blue Mage's fight end read the game's
  target, which for a healer is often a party member; they now read the enemy you fight.
- **NoClippy loaded with its compensation off no longer holds `Remove lag-induced animation lock delay from instant
  casts`.** Nobody shortened the lock then, so oGCDs had the full lock.
- **A stored option value the rotation cannot take no longer throws at every start.** It is read as a member name or
  a display text; one that is neither runs the default, the window shows the applied value, and the member name is
  stored from then on.
- **The first build of a job's rotations no longer stalls the game.** It ran about 1,000 methods through the JIT on
  the game thread, a 447 ms frame after login and 821 ms when the plugin loaded in combat; the job's rotations are
  now compiled in the background and built once that is done, in combat after one GCD at the latest.
- **Rules read the state of the current frame.** The forecasts of party health, time to kill, area danger and gazers
  were kept for 15 ms; above about 66 frames per second a rule could act on the previous frame. They are now renewed
  every frame.
- **A saved file that cannot be read at load is kept as it is.** When another program held a learned table or a
  setting file while the plugin loaded, RSR started with an empty one, and the next save wrote over the file and lost
  what it held. It now retries the read three times; if the file still cannot be read, it leaves it untouched, does not
  write it in this session, and shows a warning.
- **Quelling Wave reaches enemies with spikes, and `Do not attack enemies whose spikes damage their attackers` off
  attacks them.** Two checks kept these enemies out of every target list: the target check let an action reach only
  enemies in the hostile list, and the built-in list of invulnerable statuses held Blaze Spikes, Paralyzing Spikes and
  Needles Out. An action that removes every spike of an enemy now reaches it, also when used for its damage, and a
  spike status from the built-in list no longer counts as invulnerability; one you add yourself still does.
- **The settings window shows this version's own option texts again in every language.** With
  Dalamud set to German, French, Japanese, Korean or Traditional Chinese it showed the original plugin's English text for
  twenty options whose behaviour or wording this version changed, and Simplified Chinese a translation of it. Such an
  outdated text now gives way to the current one.
- **A settings file held by another program no longer takes the windows down.** A virus scanner or the indexer can hold a
  file for a moment, and Windows then refuses to replace it. For the settings that ended in an error window in place of
  every window of the plugin, and at unload it left out the learned tables. The save is now tried again in the background,
  and the log no longer shows an error for a refusal the next attempt cures.
- **The log no longer repeats the BossMod plan every five seconds.** It names the planned actions when they change.
- When a patch moves the hit after a tankbuster marker, RSR now relearns the time from a shift of more than 0.2 seconds
  (before: about 10 % of the delay), so the defence plan no longer ends before the hit.
- Turning away from (or towards) the eye of a "no look" or "look" marker now follows the cast bar of the enemy behind it, about 0.2 s
  earlier than the marker's own time, so the turn reaches the server before the gaze falls.
- Attacks that only share a gaze's name - Erratic Blaster of the Crucible's Flauros, Paradise Lost of Eden Prime, Headlight of Doomtrain -
  no longer make RSR turn away or hold actions; the list comes from BossModReborn's modules, and an attack that draws its area on the
  ground never counts by name.
- "Skip mitigation for small area casts" now covers gaze attacks: whoever looks away takes nothing, so Temperance, Reprisal, Addle and
  the like no longer go out for one.
- White Mage: Holy now also waits for The Blackest Night and for Arm's Length while the pack already stands in a stun, and it goes out
  again about two seconds before the barrier or the Slow ends, so its stun lands right behind it. After three stuns on every enemy it is
  no longer held back.
- When a rotation chose no GCD, the fallback no longer presses a button that shows another action (a Summoner's Astral Flow sent Crimson
  Cyclone at yourself, which the game refused while nothing else could go), and it never takes an attack that would carry you to the target.
- Dancer: changing a living dance partner now waits until the next Standard Step, Finishing Move or Technical Step is due. Ending takes
  Standard Finish and Devilment from the old partner at once, and a new one gets nothing before the next finish.
- **Targeting: `HighHPInPacks` (High HP in packs, else Low HP).** While enough enemies stand together for one of your own area attacks,
  single-target attacks go to the enemy with the most HP, so the whole pack falls sooner; below that they go to the one with
  the least HP, so fewer enemies hit the tank. "Enough" is what your area attacks ask for. First in the list of a new
  configuration; an existing list stays as it is – add it under Target.
- **Large gazes no longer raise party mitigation in the last GCD.** The rule that spares party mitigation for gaze attacks
  missed large measured ones such as Petrifaction.
- **Holy's stun hold is no longer misled** by another player's stun landing in between, nor by a fourth stun hitting before
  the first has landed.
- **Tank invulnerability against reported damage** now fires behind a barrier too. The game reports what the barrier leaves of
  a hit, so the damage is held against HP alone.
- **Healing reads damage the game has already reported.** Under `Heal ahead of incoming damage`, a member's HP counts the hits
  reported and not yet taken, a median 0.6 s earlier than the HP bar. A member hit for more than his maximum HP gets no heal
  spent on him; one about to fall gets instant heals first and none with a cast.
- **Heal target:** of several members about to die, the one with the least time left comes first; role only breaks a tie.
- **Raise order:** when no tank of your party stands, a dead tank is raised before a dead healer, in light parties too.
- **Red Mage, Summoner:** a running Swiftcast or Dualcast goes to the pending raise instead of Vercure or Physick. A Red
  Mage still heals a party member about to die first, because Dualcast comes back with the next spell.
- **Learned damage counts what a barrier absorbed.** The game reports only the part of a hit that got through a barrier, so
  raidwides and tankbusters learned behind shields looked half their size, and mitigation or an invulnerability could stay
  out. RSR now adds what the barrier lost. Values learned before keep protecting, but save no mitigation until one new clean
  reading confirms them.
- **BossMod's call to stop no longer stops you from the first second.** When BossMod announces a moment at which acting does
  harm - Acceleration Bomb, a status that turns into Pyretic - RSR stood still from the announcement on, up to 18 s without a
  heal or an attack. It now acts until that moment and holds only what would still be under way then.
- **Statuses that forbid acting hold you only as long as they must.** Under Acceleration Bomb and its kind RSR stopped 3 s
  before the end, broke off casts that would have fitted and kept auto-attacks off for the whole status. It now goes by the
  status's own text: nothing goes out under Pyretic, and before a bomb runs out only what would still be under way. This also
  covers statuses missing from the "No-casting debuffs" list, such as those that turn into Pyretic. If a bomb hits you after
  an action of yours, RSR goes back to 3 s for that status.
- **Healers: single-target defence for a tankbuster no longer stays shut** when several enemies hit the same tank. An unlisted cast
  opens it only when its caster is the tank's only attacker or a boss, so trash in a pack no longer does.
- **Your press keeps its target.** When you select a party member and press a friendly action that RSR takes over, it goes to
  that member instead of whom RSR would pick.
- **Criterion dungeons (normal):** RSR uses Variant Raise II there, on every job.
- Sage: Kardia is no longer pressed at a tank out of reach. The Phantom Geomancer's Battle Bell and Ringing Respite likewise.
- No spell is started while BossMod's AI asks to cancel casts.
- A locked Control, Next Action, Intercepted Action or Diagnostics window that ended up off screen comes back into view.
- The Delete and arrow keys change lists in the settings only while the window has the focus.
- True North no longer reads a target that has just disappeared.
- **Debuffs are kept for the next pack.** Mug, Dokumori, Trick Attack, Kunai's Bane, Wildfire and Chain Stratagem no longer go onto enemies that fall within ten seconds, and Higanbana not onto one that falls before it pays. Their "Time to kill needed to use this action" was silently reset to 0. The bosses of trials and eight-player raids and the last boss of a dungeon are excepted, as no fight follows them. A stored 0 of these actions takes the default once.
- **Your own action settings survive an update.** A target count, refresh or time to kill you chose is no longer replaced when the rotation's default changes.
- **Samurai: Meikyo Shisui no longer waits for a Higanbana that cannot go** (several enemies, or one that falls soon).
- **Phantom attacks wait for your burst on every job.** "Save Phantom Attacks for class specific damage bonus?" did nothing for Dark Knight, Warrior, Samurai, Dancer and Viper, whose "burst" is a buff they never drop. Each attack now decides by itself, and only waits when that costs no use before the target falls. Occult Libra, Mesmerize, Pilfer Weapon and Occult Counter no longer wait.
- **Phantom Aim** counts only uses that run their full 30 seconds before the target falls.
- **Phantom debuffs of others count.** Silver Cannon and Mesmerize leave a target alone that already carries either debuff, and every Mystic Knight keeps their own Blazing Spellblade buff up.
- **Occult Ether goes to whoever is short of MP** when it is not restricted to yourself.
- **Learned elemental weaknesses are used.** What Occult Libra once showed on an enemy decides which elemental phantom action goes first. "Occult Crescent - Track elemental weaknesses" is on by default now.
- **Dark Knight: Oblation is checked on its target.** The second charge no longer lands on someone who already has it, and one on yourself no longer keeps it from others.
- **Damage over time only where it pays.** Bard bites and Iron Jaws and the Black Mage's single-target Thunder are skipped on an enemy that falls before they beat the attack they replace, and are renewed on the last GCD that loses no tick. Black Mage now spreads Thunder over enemies that stand apart, like every other job.
- **No ability waits for one RSR never presses.** With "Burst automatically" off, or an action switched off, Sidewinder, Blast Arrow, Jump, High Jump, Dragonfire Dive, Blasting Zone, Bow Shock, Circle of Scorn, Expiacion, Senei and Guren used to stay unused for the whole fight.
- **"Burst automatically" off now holds every job's burst.** No Mercy, Fight or Flight, Inner Release, Berserk and Presence of Mind went off anyway.
- **The Ghimlyt Dark:** "Colossus Rubricatus logic" now recognises the right enemy; it never took effect before.
- **Smaller rotation fixes.** Blue Mage uses Angel's Snack ahead of the weaker party heals. Bard keeps your set song time from Army's Paeon to Mage's Ballad. White Mage's Asylum option for single heals works while you move, as its text says, where the enemies stay put. Dark Knight's Shadowstride opener leaves in the last half second and only at a target out of reach. Viper picks the coil for the side you stand on, not the side you stood on earlier.
- **Rotation settings survive a renamed or newly picked rotation.** Picking the rotation you were already running, or picking one again after the plugin's rotations moved, no longer resets its options to their defaults. Options of duty rotations (Occult Crescent, Bozja, variant dungeons) set before that move are read again.
- **"Stop single-target GCD heals once the target is above the threshold (Experimental)"** now also covers the Blue Mage's Pom Cure and the phantom jobs' Occult Cure II and Bozja's Lost Cure.
- **The settings are translated.** German, French, Japanese, Korean and Traditional Chinese were English throughout;
  Simplified Chinese lacked nearly half of the texts and had wrong action names in others. Every setting, note, menu and
  hint now has a text in all six languages, the options of the rotations with their notes and choices included. Action,
  status and duty names are those of the game client where its data is available. So have the introduction shown
  at the first start, buttons, tooltips, window titles in the text, chat messages, pop-ups and the server info entry. So
  have the reasons the Crucible and Masked Carnivale windows give; only what BossMod Reborn says about a kinship stays
  English. RSR follows Dalamud's language unless you
  choose another one, also when you change it while playing.
- **Rotation options show when they differ from their default.** One click on the mark resets the option, and the message
  after it offers to undo that, as with every other setting. The notes of duty rotation options are shown as well.
- **A game patch no longer switches No fall damage off for good.** When RSR cannot find the function in a new game version,
  the setting is held off for that session only and applies again once it can.
- **The State window no longer changes your "AoE usage".** Clicking Auto always set it to Full, whatever you had chosen. Its own choice for Manual now applies only while Manual is on, and yours comes back afterwards.
- **Rotation options with two or three choices** show them as buttons where they fit.
- **"Use the game's cooldown overlay"** works on the Control window again, and teaching mode highlights high-quality potions.
- **"Reset everything"** first copies your settings to `RotationSolver_SafetySave.json`, and does nothing if it cannot.
- With no RSR window open, nothing is drawn any more, which saves a little time each frame.
- **Ground-targeted attacks on a large enemy** at the edge of the range are placed where they still hit, instead of being refused by the game over and over (Blue Mage: Feather Rain, Eruption).
- **Delubrum Reginae (Savage):** the duty rotation now loads there.
- **Saved gauge no longer dies with the boss.** When the burst a gauge is saved for only comes back after the last boss falls, the gauge now goes at once: Shroud, Serpent Offerings, Soul Voice, Esprit and feathers, cartridges, Blood, Heat, Kenki, Ninki, the astrologian's cards and Lord of Crowns, and Comet in Black. The black mage spends its Polyglot in the last GCDs. This holds in trials, eight-player raids and at the last boss of a dungeon; at any other boss the gauge is kept for the next pack.
- **Mitigation held back for damage now goes out before the hit.** Dark Knight, Gunbreaker, Machinist, Reaper, Viper,
  Samurai and Dragoon kept weaves free for their burst and skipped Reprisal, Dark Missionary, Heart of Light, Tactician,
  Dismantle or Feint for an announced hit altogether. They now wait only while a later weave is still free before it; the
  last one belongs to the mitigation. A defence you ask for by command never waits.
- **Reprisal, Addle and Feint on a boss now count for the hits of its invisible helpers.** Many raidwides and some
  tankbusters are cast by a helper you cannot target. The logs show that a debuff on the boss reduces them just as much, so
  the predicted size of the hit, the plan for a tankbuster and the learned damage figures now include it.
- **Area attacks that keep hitting others but not you get your party mitigation again.** With "Skip area defence for casts
  that missed you" a cleave on the tank and the melee never opened Sacred Soil, Reprisal or Addle for someone standing clear
  of it. A cast that missed you but hit two others last time now counts; shields that protect only you stay in reserve.
- **On a double tankbuster the help goes to the tank it is more likely to kill.** RSR counted the protective effects on
  each tank, so one under Damnation got the help before one under Rampart and Intervention, who takes more. It now compares
  health, barrier and mitigation with the hit itself.
- **Reprisal, Feint, Addle and Dismantle wait for the raidwide when the tankbuster is covered anyway.** Until now only a tank
  struck himself kept Reprisal. When BossModReborn announces a raidwide the debuff would miss, every role now keeps it as
  long as whoever the tankbuster strikes stays out of danger without it, by the measured hit or by a tank's big mitigation
  lasting until it lands.
- **A gaze marker picks the right eye from the first cast in a zone.** With "Turn away from gaze attacks", any enemy casting
  anything could count as the eye of a "look" or "no look" marker until the first cast in the zone had landed, and RSR could
  turn you away from the real one. Now only a cast that ends with the marker counts, from the start.
- **Your burst no longer waits while a party member is your target.** RSR keeps attacking when you select a party member,
  or when `Hard target for all actions` is on, but several rotations then asked that member whether it is a boss, about to
  die or carries your debuff. Arcane Circle, Battle Voice, Higanbana, Ogi Namikiri, Dissipation and Baneful Impaction, and
  the resources spent before a boss dies, now follow the enemy you attack.
- **Enemies that turn attacks back on you** (spikes, counters, reflections; "Do not attack enemies whose spikes damage their attackers"): RSR now decides per action instead of per job. Casters and healers attack Leviathan's head again - a reflection of ranged attacks does not concern spells. Paladin, Dark Knight, Ninja and Reaper hold their spells back from an enemy that reflects magic and keep using their weaponskills. Provoke, interrupts, stuns, Reprisal, Feint and Addle reach such an enemy, so a tank can pull it off the healer. Ice Spikes that answer physical hits are recognised.
- **Pictomancer spends paint again after the burst with a lowered limit.** With "Paint overcap protection limit..." below 5, paint that rose above it under Starry Muse was never spent again and ran over at 5. It now goes from the limit upwards, and with Hyperphantasia left the limit waits, as its text says, up to the full 5.
- **"Lock movement while casting" lets go for every head marker.** It released you only for a zone on your spot, a hit a step avoids and the few markers RSR has listed. It now also lets go while any head marker stands on you, until its hit has landed, while a marker other than a tankbuster's stands on a party member, and when a harmful status on you runs out before the spell ends.
- **Long casts wait when you are about to step out.** RSR already measured how early you walk before a hit and began no spell your usual step would break. It now weighs the loss instead of the middle value: short spells start as before, a hard-cast raise waits when even a rare early step would throw away most of its cast. The same now holds with "Lock movement while casting" on, wherever the lock lets you go.
- **The learned tables name the enemy and the area of each action.** Eight tabs showed only the action, whose name can belong to several bosses. The search field finds both. Entries from before show "-" until the action comes again.
- **A countdown the game speeds up is read at its real pace.** Althyk's Time and Tide (Euphrosyne) makes the status before Pyretic, and the one that turns your gaze into Seduced, run out five times as fast as shown. RSR now stops acting and turns away from Nymeia at the real moment, with or without a BossMod module, and keeps fighting until then.
- **Party mitigation waits when shields already hold the hit.** With "Skip mitigation for small area casts" on, RSR now takes the shields that still stand at impact off the expected damage. A raidwide the shields absorb no longer costs Reprisal or a party cooldown; if one member has no shield, RSR mitigates as before.
- **Limit breaks and long channels no longer wait for every raidwide in solo content.** Where RSR keeps no list of area attacks, such as alone in Occult Crescent, it treated each raidwide as something to step out of. Once one has hit you without killing you, and its edge is farther than you can run, RSR stops waiting for it.
- **Hits aimed at one member are rated for that member's job.** RSR learns how hard such a cast hits. A value learned on a melee job was too small for a healer or caster with less HP, so a hit just over the limit went unmitigated. It is now converted by the jobs' HP.
- **Duty Support companions are recognised by role.** If a companion does not carry its job itself, RSR now reads it from the game's party list, so a companion tank counts as the tank and is healed as one.
- **Area attacks that land in two parts are now rated by both.** Some raidwides hit once and again about a second later under another id. RSR rated them by the first hit alone, so an attack taking over half your health could pass as a small one and get no group mitigation. The second hit now counts when it reaches everyone the first one reached.
- **Alone as Beastmaster or Blue Mage, RSR no longer jumps to an enemy that finishes its cast anyway.** Its announced hit moves it to the front only while it can still fall before the cast ends; otherwise your attacks stay on the enemy that matters most.
- **Hits are learned at full size under Sacred Soil, Passage of Arms and the tanks' second mitigation.** Sacred Soil, Arms Up, Knight's Resolve, Stem the Flow, Clarity of Corundum, Nascent Glint, Tengentsu's Foresight and the tank limit breaks were not counted, so a hit landing under them was remembered 10 to 15 % too small, or far smaller under a limit break, and RSR saved mitigation it needed. Stored figures rise with the next hit.
- With a deadly counter that BossMod walks you out of (`Move to end a death counter through BossMod`), RSR leaves BossMod
  the moment without a cast it needs to find the way, starts no cast while you are walked, and lets you stand for a gaze
  only RSR knows. True Walking Dead (Warrior of Light) is healed until it is gone instead of being walked.
- A mitigation waits for a bigger hit only while the small area cast BossMod's prediction came with is running. Before, any
  small cast on screen held it back, even Rampart and the big tank cooldowns before a tankbuster. Two small raidwides landing
  together now count as one big one. If a larger hit lands during such a hold, RSR no longer holds for that cast.
- Two different area attacks landing together now count together: a raidwide pair that is small one by one gets the party
  mitigation, and healing ahead of the hit reckons with both. Several enemies casting the same attack no longer count twice
  when a healer decides who is about to die.
- An area cast shorter than two GCDs is now answered: the party mitigation and healing ahead get the first GCD of the cast,
  as long as the press still lands before the hit. Before, a listed cast of up to one GCD opened them only once it had been
  measured as a big hit.
- The learned damage of an area attack that hits several times is now measured by the whole series once it is over. After a
  patch that weakens such an attack, its figure can come down again and stops costing a party mitigation at every cast.
- "Check where movement actions land" also asks the game itself whether there is floor: leaps onto a target, dashes and backsteps
  stay out over an arena section that broke away, without vnavmesh and right up to the edge.
- Some cone attacks were read as one to three degrees wide and never counted as hitting you, for instance Concurrent Field in the
  Underkeep. Your defenses and the hold on starting a cast now answer them.
- The width of your cone attacks is now the one the game uses: 90 degrees for the Bard and for Flamethrower, 180 degrees for the
  Reaper, 120 degrees for the rest. The Bard no longer uses the area attack on two enemies of which it hits one, and the Reaper
  counts the enemies beside you, also the ones an attack must not pull.
- "Keep your facing before a forced march" now also covers throws and attacks that go off along your facing when a debuff ends, for
  instance Wingmark, Flesh Forward, Forward with Thee or Eye of the Gorgon. Only actions that turn you wait; healing and
  protecting yourself go on. If you move by hand, the wait starts one GCD earlier, so you have time to turn.
- Your own key press handed on to the game can no longer be sent twice when another plugin fails while handling it.
- Thordan (Unreal): the gaze protection now covers the Dragon's Gaze and the Dragon's Glory, as it already did in Extreme.
- Directional Parry: an enemy that guards the side you stand on no longer takes your attacks while another enemy is in reach, now also when it is attacking you. With no other enemy, only GCDs without a cooldown or gauge cost go on; everything else waits until you stand on a free side or the parry ends. Interrupts, Provoke and your defences keep counting that enemy.
- "Do not attack enemies whose spikes damage their attackers" now also holds the ranged attack of tanks and melee jobs (Lightning Shot, Tomahawk, Enpi and the like) against an enemy that reflects ranged attacks, such as Leviathan's head.
- All jobs: a familiar you replace while RSR is off is remembered as yours. Turned on again, RSR no longer puts a second Radiant Aegis over the one your earlier Carbuncle laid.
- **With NPC companions, the Limit Break no longer goes to waste at the last boss.** A second bar opens there and often never fills. When the enemies will fall before the next bar is full, "Use the Limit Break when no other player is in the party" now uses the bars that are.
- **Move Forward no longer does nothing when the farthest spot is dangerous.** Shukuchi, Loom and Cloud Skim now go to the farthest party member or enemy ahead whose place is safe, and to the end of their range when nobody is there. They no longer carry you into a resting pack you did not select. Leaps to a target pick the next safe one too, unless you selected the unsafe one.
- **A rotation that blocks itself is filled without gaps.** When the own conditions of a rotation refuse every GCD, RSR steps in after one empty GCD as before, but no longer waits another one before each further GCD, prefers GCDs the rotation has used itself, and does so for limited jobs and in PvP as well. Blue Mage's Final Sting and Self-destruct are never picked this way.
- **Loading the plugin in the middle of a fight.** The tincture goes in the first burst seen instead of waiting for the next one, and rotations that compare the combat time no longer start their opener there. A leftover combat status without an enemy fighting your party no longer costs the next pull its opener.
- **"Hold HP and MP potions for the tincture" holds less.** A potion now waits only if its recast would reach into the burst the tincture is due in; before, it waited as long as the tincture was ready, up to two minutes while learning a fight. With no healer alive, an HP potion goes before you fall even with the option on.
- **Tinctures reach every burst.** Sage, Scholar and Black Mage no longer wait until every raid buff of the party is up at the same moment; the first one opens the window. The Dancer also asks in the opener, and Samurai, Viper, Reaper, Warrior and Dark Knight ask at synced levels below their own burst action. With "Burst automatically" off, no tincture goes in the countdown, and White Mage and Astrologian no longer drink one without their burst. The Black Mage's own switch for Intelligence potions is gone: "Tincture usage" alone decides.
- **Tinctures also go in the current Extreme trials.** "Use in high-end duties" followed the game's flag, which no Extreme trial carries. Content that asks for at least the item level of the running Savage tier now counts too: Hell on Rails (Extreme), the Unmaking (Extreme) and the Merchant's Tale criterion dungeons. Older Extremes stay without.
- **Reaper, Viper, Bard, Dragoon and Dancer no longer lose a tincture after a wipe.** They save the first tincture for the two-minute burst only when at least two victories in this duty this session show that no tincture is lost by it. Before, the length of the last pull decided, a wipe included.
- **White Mage and Black Mage use the party's burst.** In high-end duties Afflatus Misery, and the Polyglot stacks for the burst, go under the first raid buff another member sets, or under your own tincture. Before, they waited until every raid buff of the party was up at once, which happened in little more than a third of the bursts measured. Reaper: the option to release Perfectio under other raid buffs now also counts Chain Stratagem and Dokumori on your target.
- **A rotation that stands in for the default one no longer takes its settings.** If you never chose a rotation, its settings now belong to the job's default rotation alone. When that one cannot be loaded, the one running in its place uses its own values.
- A potion no longer stops your abilities. Weaving is planned with the lock most actions have, not with the last one: a potion locks for 1.1 s, and between spells with a cast time of 1.5 s a healer used no ability after it until the next instant. A new area also starts with the timing measured in the one before instead of a fixed half second that was too short.
- Filler area attacks now go from the number of enemies on which they beat the single target attack at your level, by their tooltips, also under level sync, instead of a fixed 3: two enemies for Gravity, Holy and Dyskrasia below level 72, most Dancer and Bard area attacks and Impact below level 82; four or more for Outburst and Tri-disaster from level 54, Death Blossom and Spinning Scythe. A number you set yourself for an action stays. Bard: Stormbite and Caustic Bite go ahead of the area attack where they bring more, so a boss with adds gets them.
- Before a downtime BossModReborn announces, your own damage buff now waits only where that keeps more of it on the target until the target falls, counted with the raid buffs the others were seen to use and the length of the downtime; before, only a downtime within one GCD counted in a group. The big attacks of its window wait with it. Songs, dance finishes and buffs you keep up all the time no longer wait at all.
- At the end of a boss, a charge kept for your own damage buff now goes free only when none of your buffs comes back before the boss falls; before, the pace of the tincture decided, which for a Dragoon is Battle Litany and not Lance Charge.
- Before an announced downtime, the choice whether your own damage buff waits now counts the burst that goes with it, not only the seconds of the buff. In a group it waits less often, and when it waits, the whole burst waits with it, including Enshroud of the Reaper.
- With no enemy in your reach during a fight, your own damage buff now waits where that brings more damage until the target falls, counted with the raid buffs of the others; it goes at once where the wait would cost more.
- In a pause of the fight the rotations prepare for the return: the Dancer dances Standard Step and holds the finish for the enemy, the Monk takes Form Shift once no form is left, the Sage puts Eukrasian Diagnosis on the tank and on itself, whose breaking barrier grants Toxikon. Technical Step begins in a pause only when BossModReborn says that it ends within the dance.
- No Mercy, Fight or Flight, Devilment, Starry Muse, Kunai's Bane and Trick Attack now also wait for the end of a pause BossMod knows, or until an enemy is in reach, where that brings more damage. Bloodfest waits with No Mercy.
- No Mercy, Fight or Flight, Lance Charge, Raging Strikes and Riddle of Fire go later inside the GCD where that puts one more GCD under them (with a 2.40 to 2.44 s GCD for a buff of 20 s every 60 s); at other GCD lengths they go at once as before.
- With a pause announced by BossModReborn, Technical Step waits for its end where that brings more until the target falls, as the own damage buffs already do, and the tincture waits with any burst that waits.
- What counts as a boss now follows the rank in the game's own data. The old estimate missed a boss in a third of the seconds of its fight and took a fifth of a dungeon pack for bosses at the start of a pull, so Arm's Length came late or not at all.
- Samurai: Higanbana is no longer cast on a boss that falls before it pays, and Meikyo Shisui and Ogi Namikiri no longer wait for it there. Viper: Rattling Coils go in the last weaponskills of the last boss and stay for the next pack elsewhere.
- In the Orbonne Monastery RSR now raises Heavenly Shield against Mortal Blow and Divine Ruination too, not only against Judgment Blade, and only while the caster stands in front of you, where the shield protects. Two Mortal Blows at once were lethal.\n- Heavenly Sword is used up to 60 degrees off your facing and from the edge of the target, instead of only straight ahead.\n- Against Lakshmi, Vril is no longer spent on an ordinary Stotram or on a tankbuster aimed at someone else, and it is used before Alluring Embrace, which kills without it.
- "Move Forward" in PvE and PvP takes the target you selected, or the party member in your focus, and otherwise the farthest one in the cone in front of you, as "Movement target angle" says. Icarus can reach the enemy you selected; Thunderclap and Slither reach party members in PvE and enemies in PvP. No leap goes to an enemy that is not fighting yet unless you selected it.
- **The walk to a cure works when another plugin sets BossMod's movement mode.** While a death counter runs, RSR needs BossMod's AI in full movement. It now reads the mode the AI really uses, not only your setting, and gives the mode back afterwards.
- **Several hits on their way are now all counted.** When one of them landed, RSR also dropped the smaller ones still to come.
  In 104 of 270 recorded moments in which the hits together would kill, neither the invulnerability nor the priority of the
  heal saw it. It now sees all of them.
- An action you switch off no longer blocks the ones that wait for it. Among them: raises without Swiftcast, a tank's ranged attack to pick up an enemy without Provoke, Kerachole and Druochole without Taurochole, the Bard's other buffs without Battle Voice, Hypercharge without one of the tools, Ten Chi Jin without Kunai's Bane, and the Blue Mage's burst without Moon Flute.
- When RSR pauses on purpose, its way out of a stalled rotation no longer breaks the pause: Phantom Flurry runs to its finisher, and Passage of Arms and Collective Unconscious stand until the announced hit.
- A status that has just run out no longer reads as lasting forever in its last second. The client shows 0 s until the server takes it away, so healing for a tank coming out of Hallowed Ground or Walking Dead now starts in time.
- "Hold HP and MP potions for the tincture" no longer holds potions while the burst is switched off, or when the first burst does not come with the pull.
- An enemy worn out by stuns can be stunned again 60 seconds after the last one landed, instead of not for the rest of the fight.
- What is remembered within a fight now ends with it: a hit series cut short by a death no longer counts as a whole one, another healer's heal that never showed is no longer credited later, and Peripheral Synthesis is tried again after a while on an enemy that shook it off.
- Tankbusters and area attacks that a barrier absorbed in part are measured whole again: the barrier is read after it has dropped, so a tankbuster behind The Blackest Night no longer counts as harmless.
- With "Hold HP and MP potions for the tincture" on, a healing potion that waited for a Phoenix Down raise stopped every ability until the dead player was up. Abilities now go on.
- An action on yourself waits for its own status to run out, as on any other target: the second Oblation or Aurora no longer covers the running first, and Emanation (Extreme) no longer spends every charge of Vril on one attack.
- Paladin, Red Mage, Dancer, Bard, Reaper, Gunbreaker, Scholar and Blue Mage: more actions no longer wait the whole fight for one you switched off or, with "Burst automatically" off, for the buff you press yourself; Paladin uses Imperator and its Confiteor chain then.
- Orbonne Monastery: after a step has ended Heavenly Shield, RSR acts again at once instead of holding everything until the cast lands.
- Restoring the settings backup keeps your settings when it cannot be read, instead of putting every default in place. A restore and a reset of all settings now also act on the running rotation at once.
- Several readings are corrected: a single hit announced on a member who carries a resistance down, a hit survived behind a barrier, a tankbuster marker followed by a raidwide, the tankbusters known of an enemy, the order of a Monk's Solar sequence, and a member who has just left a healing area.
