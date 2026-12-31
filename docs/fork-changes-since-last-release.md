# Changes since 7.5.8.33+wsh1

What this release changes in the fight. For the whole distance from upstream, see
[`fork-changes-in-play.md`](fork-changes-in-play.md).

## Healing
- **No more error from a status that shows no time.** An own weaponskill or spell that lays a status without a remaining
  time raised an exception every frame for up to three seconds (`DotPlanner.WatchArrival`, since 7.5.8.33+wsh1). The same
  calculation in the renewal of a single-target heal over time could fail the check of its target. The measurement now
  waits until a time shows, and such a heal over time is not renewed yet.
- **The big heals go into a hit series by default.** Liturgy of the Bell, Seraphism, Panhaima and Macrocosmos go into an
  enemy attack that hits in a series when that series calls for a party heal. The rule was on, but slept behind the
  limits to "multihit party stacks", which are off by default. The options are now called "… into an enemy attack that hits in a series" and stand
  on their own.
- **An attacked tank below you is healed before you.** With "Choose the heal target by danger" on and no area damage
  announced, "Heal yourself first below this HP" gives way to a healer or tank who is being attacked, under their threshold
  and lower than you.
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
- **A stunned Dark Knight under Walking Dead is healed at once.** Before, RSR waited for his own attacks.
- **Alone, neither Swiftcast nor MP are kept for a raise.** Without another member, and without an alliance "Who to raise"
  includes, both go into damage.
- **White Mage: Thin Air for a raise in any weave window where it costs no time.** It went only in the first window after a
  GCD: with Assize already in it, Raise cost 2400 MP; after a spell with a cast time it took the one place Swiftcast needed.
  Now it goes whenever Swiftcast is already out or on cooldown, when both still fit, or when your MP do not pay for this
  raise and another one.
- **Regen, Aspected Benefic or Eukrasian Diagnosis through a pull goes to the tank who holds the pack.** With two tanks, as in
  Occult Crescent, the enemies were counted around the first in the party list and the spell went to the one in stance.
- **Scholar: no attack stop when you are alone.** Below the MP threshold for emergency healing he stopped attacking even with
  nobody to raise. The threshold is 2400 by default now, the cost of a raise, instead of 2000.
- **A member who receives less healing counts with all he lacks.** Under a status that halves healing, a member at 40% counted
  as 70% for the party heal, and it came later although he needs more. He is left out only where hardly anything arrives.
- **Benediction for a Doom that only full HP ends.** With `Benediction only as the last resort` on, Benediction waited for a hit and let such a Doom run out.
  It now goes when the Doom is about to end and he is still not full; before that the other heals do the work. The same goes for the
  strongest single heals of the other healers.
- **Who is healed first when an area attack is coming.** A damage dealer at 20 % now comes before a tank at 44 %, although enemies attack the
  tank. Without an announced area attack the tank still comes first. A damage dealer whom enemies attack is now ranked like an attacked healer,
  which counts in a group without a tank. Part of `Choose the heal target by danger`.
- **Healers react from the first hit on the tank.** The game puts you into combat later than the tank, often by a second or more, and heals
  and barriers waited for that. They now go as soon as an enemy aims at a party member.
- **The Sage's pull barrier is there for the first hit.** "Keep Eukrasian Diagnosis on the tank through a pull" now also works while the
  tank is still walking up to the first pack.
- **The Astrologian heals on the run.** While you move, Aspected Benefic goes on a member below the heal threshold even if yours is still
  running on them; it is the only GCD heal you have there. Standing still it is renewed after its last tick, as before.
- **Full heals for the freshly raised.** Benediction and the like skip a raised member who gave up the raise protection by attacking early. One who
  only healed, summoned a pet or sprinted is no longer skipped when a hit that would kill them is coming.
- **Ground areas while you move.** "Use them while moving" is now on by default, and it asks whether the fight stays put: against a boss, or where the
  enemies stay in the area, Asylum, Liturgy of the Bell or Earthly Star go down while you dodge. On the way to the next pack they wait. If you
  saved this setting as off, it stays off.
- **Doom is cleansed to the last moment by every job.** While heals or defence were due, a Bard or Blue Mage took a Doom with 3 seconds or less left for harmless,
  though the cleanse would still have landed. Necrosis and Throttle count as deadly for them now too.
- **A companion healer counts as a healer even if you do not heal the companions.** With "Heal and raise party NPCs" off, a tank in a duty with NPC companions spent
  his defence as if nobody healed him.
- **The second press of Liturgy of the Bell waits for the rest of a series.** Pressed between two hits, the bell gave 200 per stack instead of the 400 each
  further hit would have healed. It still goes at once when a member is about to fall.
- **An HP potion no longer goes before every tankbuster.** With "Use HP potions" on, a tank drank before any tankbuster once enough HP was missing, and blocked his next tincture.
  A measured tankbuster now calls for one only if it would leave him about to fall.
- **An untested sleep no longer goes ahead of a heal.** To stop an enemy's cast, a healer or caster slept it before a heal that was due, even where nobody knew whether sleep works on it.
  Now only a cast a sleep has stopped before goes ahead of the heal; others are tried on a free GCD. Holy's stun keeps its place.
  A job without a heal of its own, as Black Mage or Pictomancer, tries it at once.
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
- **Reiryu: Benediction goes when the healing runs late.** So does the last charge of Essential Dignity, on the figure that misses
  most. While the healing is in time, both stay ready for the party, and a tank or healer under fire and low is healed before the
  figures. One heal that did nothing no longer stops the healing of every Reiryu in the duty.
- **Reiryu: non-healers help at the right time.** One who is cursed and low attacks for his own HP instead of healing the
  figure, and whether the healers fall behind is judged a GCD after the healing began, not before the first heal.
- **A heal outside the healing rules goes to the hurt member.** Afflatus Solace against full lilies, or Vercure out of combat,
  went to the member with the most HP.
- **Heal abilities look ahead by their own thresholds.** "Heal ahead of incoming damage" went on after a hit only where another
  hit of that size would bring the member to your spell threshold. Abilities now ask the same against the ability thresholds, so
  with those set well above the spell ones they react earlier. The text of the setting names what it reads.

## Defence
- **594 more raidwides and 208 more tankbusters are known before they first hit you.** RSR's lists now also carry the casts BossModReborn's fight modules
  treat as one, so mitigation opens for the first of them without a module running, and each one's size is learned from then on. That covers the
  Occult Crescent, where RSR never learned a raidwide by itself because it takes a party of four, all five Crucible boards, the Masked Carnivale and many older fights.
- **Own healing and barriers no longer wait for the attack abilities.** The Warrior's Bloodwhetting, Thrill of Battle and
  Equilibrium below their thresholds, the Samurai's Tengentsu, the Summoner's Radiant Aegis ahead of a raidwide, and Liturgy of the Bell,
  Seraphism and Panhaima into a series of hits went only when no attack ability was ready, several GCDs later in a burst.
- **Party mitigation waits for the announced raidwide.** Troubadour, Tactician, Shield Samba, Kerachole, Holos and Panhaima no
  longer go on a hit at one member who takes it covered, when BossModReborn announces a raidwide after they have run out and
  before they are back. Reprisal, Feint, Addle and Dismantle already waited.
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
- **White Mage: Holy no longer waits for The Blackest Night while a member is about to fall,** nor with a boss in the fight.
- **BossMod walks you into a positional's side only when you get there in time.** The step starts only when it fits before RSR
  decides on True North, or before the weaponskill without a charge. A later one moved you for nothing.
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
- **A tankbuster marker is not struck off when its enemy dies.** RSR learns markers no hit follows and then no longer defends
  against them. An enemy killed before its tankbuster landed counted as such, as the hands in the Necron extreme do. In 29
  fight logs 32 of 39 markers without a hit were of that kind.
- **PvP: one light hit no longer triggers Guard.** The look-ahead behind Guard, Recuperate and the heal thresholds now reacts to repeated hits, or
  to one that would leave you to be healed if it came again, as it already does in PvE.
- **White Mage: Holy goes into a slowed pack that will not outlive the slow.** "Hold Holy while the pack is slowed" now counts only enemies that live long
  enough to be stunned afterwards. In 50 recorded pulls half the enemies were dead 20 seconds after Arm's Length, and waiting lost almost half
  of what the stun prevents. A pack that stands longer is still kept waiting.
- **Held single-target defences go out before a tankbuster that would leave the tank nearly dead.** The White Mage keeps Aquaveil back while Divine Benison still stands on the
  tank, and other jobs hold a defence for their damage. That now ends when the measured tankbuster would drop him to "Use invulnerability below this HP" or
  below. It used to end only once he was already that low.
- **Before a huge raidwide, mitigation goes ahead of a heal that would change nothing.** "Heal ahead of an announced area cast" healed a member at 95 % before a 90 % hit
  and took the first weave from the mitigation. It now heals first only where full health keeps the member out of danger or alive.
- **Interrupts stop every interruptible cast that threatens you.** Interject, Head Graze, Leg Sweep and the phantom interrupts skipped cones, rings, small areas and casts under 2 seconds.
  Now they stop them while there is time. Leg Sweep and Low Blow no longer go on an enemy a stun cannot hold; Leg Sweep never goes on a boss.
- **Mitigation before a hit goes ahead of a heal over time.** Asylum, Whispering Dawn, Physis, Aurora and other abilities that only heal over time took the last weave
  before an area attack, and the mitigation came too late to count. They now wait until the open defence has gone. A member about to die gets a heal
  that works at once, and no weaponskill or spell is put off for a heal over time any more.
- **A stun to stop a cast goes only while it can still take hold in time.** Holy stuns about two seconds after its hit, a sleep one second, Low Blow and Leg Sweep
  half a second, and RSR did not count that. 14 of 21 Holies meant to stop a cast in the recorded fights came too late. White Mage now uses Repose
  where that still arrives and attacks on otherwise. Holy as an area attack is unchanged.
- **Shields for a member no heal reaches.** Under a status that nullifies healing, a member attacked without an announced hit got
  nothing once he was about to fall. The healer's single-target defence now goes on him.

- **Movement actions know holes in the floor with MappingTheRealm too.** vnavmesh is being replaced by it, and RSR asked only
  vnavmesh. The game itself is still asked first and needs neither.

- **Invulnerable enemies are recognised again by their status.** RSR compared the status icon with a number the game no longer uses, so an enemy
  whose Invincibility was missing from the built-in list was attacked for nothing - the Guardian Knight in the Forked Tower: Blood, the King Ahriman
  piece on the fifth board of the Crucible while its helpers live. It now reads the icon and the text from the game.
- **Numbered treasure mobs keep their order under area attacks.** With `Treasure dungeons - Strict numbered mob order` on, a higher number is no target while a
  lower one lives, but area attacks could still kill it early. They now leave it alone once your largest hit there could kill it.
- **Bonus mobs of the Aquapolis are attacked first,** like those of the later treasure dungeons.
- **Occult Dispel opens the Guardian Knight.** A Phantom Time Mage of level 4 takes his Invincibility off as soon as he is in range; before, RSR never
  used the spell on him.
- **Dispels take every benefit the game lets them take.** Quelling Wave, Occult Dispel and Eerie Soundwave went by short hand-kept lists. They now ask the
  game which statuses can be removed. On the Crucible boards a beastmaster with a wavekin familiar also strips Physical and Magic Vulnerability Down, Fire
  Resistance Up, Life Siphon and Ice Spikes, for 50 TP each. Quelling Wave no longer tries to remove Needles Out, which cannot be removed. Occult Dispel and Eerie
  Soundwave deal no damage, so they skip a benefit or an enemy that ends within the next weaponskill.

## Clock change
- **The night the clocks change no longer breaks timers.** Every delay and "just used" ran on local time, so after the change to
  winter time they held for up to an hour. They now run on universal time; clock times on screen and in logs stay local.

## Rotations
- **An enemy behind an energy field can be hit again once you stand close.** In the Final Coil of Bahamut, Turn 2, the nodes and Kaliya turn away
  ranged attacks and spells; standing in melee range lifts that for you. RSR did not notice, so healers, casters and ranged damage dealers who stood right did
  nothing from 59 % on. Provoke, interrupts and dashes are no longer held back by the field at all.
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
  Stratagem, every Aetherflow stack went into Energy Drain at once and none was left to heal with.
- **Sage: in a pack the last Phlegma charge goes too.** Dyskrasia is instant, so nothing has to be kept for moving: 1,380
  against 510 potency on three enemies.
- **Monk: five chakras go into Enlightenment or Howling Fist where that deals more**, by the tooltips: from three and five
  enemies on.
- **Ninja: Ninki is spent before the next weaponskill would overfill the gauge**, by the gain its tooltip states.
- **Machinist: below level 90 Reassemble goes to Spread Shot or Scattergun only where that deals more than the tool it would
  go to otherwise** - from six or seven enemies on, and in any pack at the levels where no tool takes it.
- **Bard: Apex Arrow no longer waits for a damage over time that is not there**, as in a pack or after a change of target.
- **Dark Knight below level 90: Edge of Shadow or Darkness is used in the burst.** The condition asked for Shadowbringer and
  Living Shadow at levels that do not have them.
- **Blue Mage: Whistle and Tingle go only with an enemy in Triple Trident's reach.** From afar both ran out unused.
- **Blue Mage: Apokalypsis is used, and Phantom Flurry no longer blocks your burst.** Both hit once a second while you stand, and one begun in Waxing Nocturne
  keeps its raised damage to the last tick. One of them now closes the Moon Flute window and runs on into Waning, where nothing else could go. Outside
  the window Apokalypsis goes where it deals more than Being Mortal and the spells it holds back, mostly on two or more enemies in a line. Phantom Flurry goes
  after your other abilities instead of among the first. New option, on by default: `Use Apokalypsis where it deals more than what it holds back`.
- **Blue Mage: Being Mortal no longer delays a spell.** RSR pressed this ability in place of a GCD; now it goes between two.
- **Tanks: an enemy on a healer or damage dealer is fetched at any distance while Provoke is on cooldown.** Shield Lob,
  Tomahawk and Lightning Shot skipped an enemy within 3 yalms. The area combo now goes first where it reaches that enemy,
  and nothing more goes to it once you lead its enmity: then a mechanic holds it, not enmity.
- **Tanks: the area combo against two enemies only where you hold them for others.** Alone, or without your stance, it now
  starts where it deals at least as much per GCD as the single-target combo at your level: three enemies from level 94.
  In a party with your stance it stays at two, for the enmity on the second enemy.

## Windows
- **Escape no longer turns RSR's display windows off for good.** With the focus on the State, Control or Diagnostics
  window - after a click on Auto or Manual, say - the next Escape closed it and switched its setting off, so it was
  missing after the next start; the gamepad back button did the same. Now only its close button, `/rotation Control` for
  the State window and the settings do that. Escape goes to the game instead, also with the Next Action or Intercepted
  Action window focused, and none of these windows takes the focus when it appears.
- **RSR's windows no longer load the East Asian font for the language list.** Every text size of every window held its own
  copy of a 19.5 MB font file, only so that the Language setting can name Chinese, Japanese and Korean in their own
  script. The list now has one font of its own, loaded when the setting is first shown; its names may miss a character
  for a moment then. With RSR in English, French or German no other window loads the file: by calculation 136 MB less with
  the settings open and 58 MB less with the State and Control windows. In Chinese, Japanese and Korean the windows still
  need it.

## Other plugins
- **RSR's two moves through BossMod work without presets too.** The next BossModReborn drops presets. RSR then switches BossMod's
  AI on only while it walks you into a positional's side or to the cure of a death counter, and off again; an AI you switched on
  stays yours.
- **An empty value from another plugin is answered, not thrown back.** `Config.Set`, `Config.SetTemporary` and
  `OtherCommand` raised an exception in the calling plugin when it passed no text; the settings calls now answer "not
  set", and the command acts like one typed without a parameter.
