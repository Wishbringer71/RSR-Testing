# Changes since 7.5.8.36+wsh1

What this release changes in the fight. For the whole distance from upstream, see
[`fork-changes-in-play.md`](fork-changes-in-play.md).

## Tank

- **Orbonne Monastery, Agrias: Heavenly Shield against Divine Ruination.** With Agrias's tether on you, RSR holds up the shield against
  Divine Ruination too. The hit no longer lands. You see the shield go up as the cast runs out, if you face her.
- **Two tankbusters in a row.** How much a vulnerability makes the second hit worse is no longer read from actions that turned out to hit
  the whole party. Your cooldown for the second hit goes by the hits on the tank.
- **RSR knows whom each announced tankbuster hits** (needs BossModReborn 7.5.8.40 or later). Also when a raidwide lands first, your cooldowns stay for
  your own tankbuster, and the other tank gets Intervention, Nascent Flash, The Blackest Night or Heart of Corundum for his. A healer protects
  the tank who is named, and RSR helps a healer or a damage dealer who takes a bait.
- **A raidwide that became a tankbuster counts as one again.** Once a listed area action lands on tanks alone with another member in reach, your
  cooldowns answer it.
- **Provoke goes ahead of ordinary heals**, behind the heal on a member about to die. With a delay for Provoke set, RSR stops waiting once the
  enemy can strike the member it turned to.
- **An enemy beside you that attacks a member is provoked too.** Upstream leaves it out within 5 yalms of you, so a small boss beside a tank who was
  just raised kept hitting the healer. In a pack your area combo goes first, twice at most; after that Provoke goes, or your ranged attack
  while it recharges.
- **Packs.** Gunbreaker spends cartridges before Sonic Break and weighs No Mercy and Bow Shock for the pack. A tank in stance keeps the area combo
  for enemies another player would otherwise pull off him; on another tank's enemy he takes whichever combo hits harder.
- **Warrior: Equilibrium goes in the last seconds of Holmgang**, not only after it has run out. You leave Holmgang with about a quarter of your HP
  instead of 1.
- **Off-tank with adds on you:** a tankbuster on the main tank no longer releases your own big mitigation, Rampart and Arm's Length. They wait
  until your health needs them or a tankbuster comes at you. Reprisal still goes for the main tank.
- **Provoke and Shirk go by the tankbuster that hits the tank in question.** An announced bait on a damage dealer no longer makes you take the boss
  from the other tank.
- **Arm's Length and Surecast answer a knockback two global cooldowns ahead.** A cast that would run past it waits, so the slot is free.

## Healing and cleansing

- **Blue Mage raises with Angel Whisper in any role.** Before, only under healer mimicry. Without Angel Whisper in the set, no MP and no Swiftcast
  are kept for it.
- **Blue Mage turns Mighty Guard off again** once you are neither tank nor alone under Basic Instinct, where RSR turned it on. It cost 40% of your damage.
- **Blue Mage's Mortal Flame stays on a boss that is invulnerable for a phase** instead of moving to an add, which ended it on the boss.
- **Blue Mage, Beastmaster and Phantom Oracle cleanse.** Blue Mage uses Exuviation when the member with the status stands in its 6 yalms.
  Beastmaster uses Scouring Ash. As Phantom Oracle, a job without a cleanse of its own uses Recuperation on a status that lasts longer than
  Recuperation itself. Before, none of them cleansed.
- **A hit on a healer or a damage dealer counts the mitigation that is still up when it lands.** A Reprisal that ends during the cast no longer
  holds back the heal.
- **A member at the very end of his health is healed at once.** When the forecast of his fall has run out and he still lives, RSR reads him as
  falling now. Before, he counted as safe for up to a second.
- **An enemy RSR may not attack still counts as attacking.** An invulnerable boss, an enemy with spikes or one out of your sight that strikes a member
  now frees the emergency heals for him, puts him first among the heal targets and draws Kardia. It also keeps your own defence open without a
  living healer and counts toward a tank's pull. Before, he counted as not under attack.
- **Phantom raises, heals, defences, cleanses and interrupts no longer wait for a damage window.** Before, they stayed silent under Inner Release, Overheated,
  Reawakened and in the Red Mage's melee combo, and for a Viper without its two buffs even out of combat.
- **White Mage heals with a lily while the Blood Lily is full.** If a member is in danger or an announced hit would put them there, you order the heal or there is no target, the lily goes at once.
  Otherwise Afflatus Misery goes first and the lily right after. Before, only Cure II, Medica or Regen were left.
- **Scholar keeps healing the party while carrying a barrier.** After one Concitation, or one Accession under Seraphism, only Physick was left for up to 30 s.
- **Gunbreaker uses the last charge of Aurora on a member in danger.** Before, one charge always stayed back.
- **Dark Knight below level 70** no longer keeps 3000 MP for The Blackest Night, which it has not learned; Darkside holds.
- **Sage uses Panhaima against a hit at any Addersgall**, after Kerachole and Holos. Before, it went only with one Addersgall or none.
- **Sage covers the tank with Haima whatever the Addersgall**, and with Kerachole when the tank does not need Taurochole's heal. Before, a healthy tank
  got neither before a tankbuster while two or three Addersgall stood, and Holos went in their place.
- **Astrologian keeps attacking before a tankbuster unless Neutral Sect is running.** Aspected Benefic lays a barrier only under it, and then it also goes
  on a tank who already has the regen. Helios Conjunction is not repeated while its barrier stands.
- **Tanks keep Rampart and the big mitigation for two tankbusters, not one.** Whichever covers a predicted tankbuster holds the other back, also when Rampart
  went first; and Rampart steps in when the big one ends before the hit.
- **Samurai from level 40 to 49 uses Tenka Goken on a single enemy.** Without Yukikaze the third Sen never comes; two stood for the rest of the fight and kept Higanbana away.
- **Dancer uses Last Dance when Technical Step is not coming.** With burst off, Technical Step switched off or enemies about to fall it no longer runs out.
- **"Stop acting while an enemy casts a Gaze/Stop action (Experimental)" holds until the gaze itself.** It also reads the cast of an untargetable helper, which
  ends a second after the boss's own.
- **Crucible: below your potion line the largest heal goes first against a boss.** The Beast Tonic, which heals 10%, went before it.
- **Beastmaster in danger replaces a familiar whose protection is spent at once.** What it gave you runs on; the next one that heals or protects comes sooner.
- **Paladin from level 68 to 71 uses Requiescat on packs too, and under Fight or Flight.**
- **Monk no longer lets a Masterful Blitz run out while waiting for Riddle of Fire.** It lasts 20 s; when Riddle of Fire comes later, as around a pause, it goes
  at once.
- **Paladin spends Shield Bash only on a cast it can stop.** A boss or an enemy immune to stuns no longer costs the combo a GCD. It also goes where Low Blow
  is switched off or not learned.
- **Gunbreaker in PvP keeps attacking when a follow-up is switched off.**
- **Reaper keeps spending Soul and uses Arcane Circle when Enshroud is switched off.**
- **Crucible: a familiar a Blessed Horn brought back no longer calls for a second horn.**
- **Spells wait less for a step you do not take.** RSR measures how early you leave a hit that reaches you and holds back a spell your step would
  break. It now also counts the hits you stand through: a player who often stays gets the spell instead of an instant.
- **Red Mage, Paladin and Summoner help heal the Reiryu of Shinryu (Unreal)** when the healers will not make it in time, also with "Use GCDs to heal"
  off. Before, that setting held the heal back.
- **A Doom that only full healing ends.** Its bearer still gets the next heals first. RSR no longer takes him for a member falling to his death:
  Benediction and its like wait for the end of the Doom, and a member who is really about to die comes first. A tank under it keeps his
  invulnerability, and Intervention, Cover and The Blackest Night go by his real HP.
- **A tank in the last seconds of his invulnerability, or under Walking Dead,** gets heals with a cast time again while enemies strike him. Before, each
  hit on its way counted him as falling, and Benediction went instead.
- **After a game patch,** Benediction and its like no longer wait because of a hit measured in the version before. Until RSR has measured the hit once in
  the new version, it counts as unknown, and a member standing low gets the full heal.
- **Two protections on one member: the longer one counts.** A tank under Hallowed Ground with a shorter protection beside it no longer draws
  heals and cooldowns. Living Dead is left out of that count while no healing is held back for it.
- **Summoner and Red Mage: Swiftcast stays for a waiting raise** even with a damage option for Swiftcast on. The option decides again once
  nobody in reach is dead.
- **Beiruta's healers protect the tank from his tankbuster again.** When the hit misses the healer, RSR no longer turns down Excogitation,
  Protraction, Exaltation, Celestial Intersection, Divine Benison, Aquaveil, Haima, Taurochole and Krasis on the tank. Their heals on a member about to fall also go
  at the first call.
- **Reprisal is kept when the announced tankbuster needs no help.** When BossModReborn names only members who are covered, such as a tank under Hallowed Ground, Reprisal stays ready for the next hit.
- **No second copy of the same protection.** Divine Benison, Aquaveil, Exaltation, Haima, Krasis, The Blackest Night and Heart of Corundum wait while the target still has the same effect from another player, because the game would only replace it.
- **Short tankbusters get help in time.** Most tankbusters RSR has measured are cast for less than 5 seconds, and help for the tank was due for only
  about a second. Now Nascent Flash, Intervention, Heart of Corundum and the healers' shields can go through the first global cooldown of the cast. The
  same holds for a measured hit aimed at a healer or a damage dealer.
- **Low Blow on the move:** a tank who is running now stuns an enemy whose cast would hit the party or do other harm. An ordinary spell at the tank
  still does not hold back the pack he is gathering.
- **Blue Mage as the tank puts Mighty Guard on before the pull,** also without a countdown, so it covers the first hit.
- **Blue Mage with Aetheric Mimicry** counts as the tank or healer he plays everywhere, also where RSR sorts the party by role.
- **Mitigation goes in the last gap before an announced hit**, even when that gap lies past the usual weaving window. It no longer comes too late
  between two hard casts.
- **Hits aimed at several members at once** open the party mitigation, each by what it was measured to do.
- **"Stop GCD heals once the target is above the threshold (Experimental)" covers area heals too.** RSR stops one when others have healed everybody in reach who
  needed it. It casts on while area damage on the party is announced.
- **Scholar** keeps the fairy while the party needs her and uses Baneful Impaction before the first party buff ends. Recitation no longer goes
  under Seraphism, where Manifestation and Accession do not use it.
- **Sage** uses Kerachole for the third Addersgall when it reaches two hurt members or the tank holds a pack. Toxikon on one target counts your
  own Eukrasian Prognosis, whose breaking gives Addersting too.
- **Sage: a heal no longer waits behind a damage over time that is due.** Diagnosis and Prognosis go first. If Eukrasia is already up and a member is
  about to die, Eukrasian Diagnosis goes on that member at once.
- **Astrologian** keeps the last charge of Lightspeed for the burst while moving. White Mage's early Dia goes by your MP.
- **Summoner settings:** the switches that use Swiftcast for damage and "Raise while in solar bahamut" now explain what they do and what they cost.
- **Summoner with the burst off:** Summon Solar Bahamut is no longer delayed by a primal at the start of a fight.
- **Red Mage with no enemy to hit:** the Vercure that brings Dualcast for the raise waits until you have the MP for Verraise.
- **The raise command** uses Swiftcast first when it is ready, also while no global cooldown runs.
- **Phoenix Down** waits for your own raise from the duty: a phantom Chemist or White Mage, or Variant Raise while it is ready.
- **No healer alive:** an HP potion above its line goes only right before you would fall.
- **Asylum and other ground actions** no longer fail for being sent half a second early.

## Damage dealers

- **Viper: the second coil after a ranged attack.** If you throw a ranged attack between the two coils, RSR now asks for the coil that is still
  open.
- **Dancer: your named partner comes first in combat too.** Once the partner from "Dance Partner Name" is back without Weakness, he takes over
  again before the next Standard Finish.

- **Beastmaster, last shop of the Crucible.** RSR no longer sells the grimoires that turn your damage to another kind. They work in the final fight.
- **Beastmaster, gear from a treasure** that you sell later frees its slot in RSR's count. A treasure with full item slots no longer recommends
  a damage item you cannot take.

- **Beastmaster: your familiar no longer breaks the zu's eggs.** Parting Blow, Trick and Tempered Release go to an enemy with no egg in
  the familiar's area, or wait. A horn whose release cannot go uses Borrow or leaves without it. In critical danger the protecting ones still go.
- **Summoner, Ninja and Beastmaster: areas made by a summon count as areas.** Enkindle, the level 90 primals, Phantom Kamaitachi and the
  familiar's actions spare sleeping, marked and held enemies, and follow "Don't pull new enemies with AoE".

- **Bard: in the burst, Rain of Death goes on a pack**, and Heartbreak Shot on a single enemy.
- **Black Mage on the move** uses up every instant spell, Paradox and Firestarter among them, before Triplecast or Swiftcast. With "Keep one Polyglot stack for
  movement" on, waiting for Transpose no longer spends the last stack.
- **Phantom Oracle with "Use Starfall" off** plays the card before it. RSR no longer lets that card pass and then has to play Starfall, which costs up to
  90 % of your HP.
- **Area or single target goes by the potency of both**, for the Bard's Iron Jaws, the Reaper, area Thunder and the Ninja, whose ninjutsu each
  count the enemies they reach. Monk and Samurai follow in packs.
- **Machinist:** Detonator goes before the target dies, tools go before Bioblaster, and a combo finisher goes before the area attack. Flamethrower
  starts from three enemies.
- **Bard:** Empyreal Arrow waits only for a song that can come by the next global cooldown. Abilities no longer stop for Battle Voice while
  Radiant Finale is still cooling down.
- **Dancer:** another Dancer can be your partner.
- **Summoner:** Lux Solaris no longer runs out unused; RSR keeps one more chance in reserve.
- **Red Mage, Pictomancer, Black Mage:** waiting for Embolden counts only Manafications whose combo still lands. The last muse waits no longer than
  Starry Muse lasts. The fire phase stays up between packs while its MP still reach Flare Star. Retrace goes after a whole global cooldown outside.
- **Ninja:** Ninki goes out before Meisui would overflow the gauge. **Dragoon** at level 26 to 29 keeps Life Surge for Full Thrust. **Reaper** keeps
  the last shroud for Communio.
- **When your rotation finds no global cooldown**, RSR picks the attack with the most potency for its time.
- **A burst you press yourself:** what depends on it waits for your press, as long as you usually take.
- **Tinctures** treat criterion dungeons, the Forked Tower: Blood and the Forked Tower: Magic (Extreme) as hard content.
- **Fight end and pauses.** Holding a cooldown before a break in the fight goes by how surely the target still lives then. In a pack it goes by
  the last enemy's fall. An attack on several enemies keeps its charge when another fight follows.
- **Blue Mage:** White Wind goes where it fills, and MP for a raise stay. Moon Flute follows measured raidwides. Cold Fog goes before a hit, and Doom
  before Missile. Ultravibration follows what each enemy of the Masked Carnivale can be petrified by.
- **Beastmaster, fights:** without a healer, the swap to a healing familiar ahead of the danger waits until it can follow. Protection comes before TP in danger, and Soul Crush waits for the caster it can stop. The strongest Trick goes first
  when its TP are there, the Chimera's on frozen enemies. Seedsower goes from one enemy on, once the pack is in reach.
- **Beastmaster, Crucible:** the team window picks the best team for each size from the roles up. A missed weakness counts as the time it costs, and a
  size you lost with is not offered again. The shop counts a piece's extra healing only as far as the run needs it.
- **An action you switched off no longer holds back others, for every job:** a full gauge, a proc or a buff that only the switched-off action would use is ignored. Viper without
  Reawaken, or with the burst off, keeps using Vicewinder; Pictomancer without Comet in Black keeps Subtractive Palette; Ninja without Armor Crush ends the combo with Aeolian Edge; Dragoon without
  Disembowel uses its damage abilities. The same holds for Bard, Black Mage, Dancer, Dark Knight, Reaper, Red Mage, Samurai and Warrior.
- **Tanks:** with Interject switched off, Low Blow and Shield Bash now stop an interruptible cast; before, nothing did.
- **Beastmaster:** a battlehorn you switched off is no longer chosen, and no familiar leaves for it. Before, you could stand without a familiar. A switched-off Trick no longer counts as a familiar's healing, stun or damage.
- **Healers:** RSR no longer adds its own Esuna while a Blue Mage's Exuviation or a Beastmaster's Scouring Ash is already taking the status off.
- **Deep dungeons, alone: a stone the game refuses no longer uses up the moment.** If another stone could save you, it goes next.
- **Phantom jobs under "Save Phantom Attacks for class specific damage bonus?":** Occult Dispel, Counterstance and Hasty Mirage deal no damage and no longer wait
  for your burst. A Ninja opens an invulnerable Guardian Knight at once.
- **Phantom Oracle:** Invulnerability goes to a party member, before a tankbuster or when they are about to fall. Before, RSR kept it for you, which the game
  does not allow, and Starfall waited for it in vain. The setting for it is gone.
- **Phantom jobs:** the Necromancer casts its dooming spells only at full HP with a living healer. Lance goes at once. Starfall goes only where you
  survive it.

## All jobs

- **RSR follows BossModReborn's target order** (7.5.8.40 or later). In a fight BossModReborn knows, RSR attacks the enemies it puts first before the
  others in reach. It never attacks one that BossModReborn calls dangerous to hit, and your auto-attack stops on it. In The Weapon's Refrain
  (Ultimate), for instance, the spiny plume without a tether stays with the off tank. Your targeting type decides among enemies of the same rank. "Follow BossModReborn's target order" is on by default.
- **Casts BossModReborn says to stun are stunned**, on a boss too, for instance Mortal Ray in the Sunken Temple of Qarn. Of several casts to
  interrupt, the one BossModReborn names goes first.
- **RSR no longer turns you into a direction BossModReborn forbids** (7.5.8.40 or later): a bait, an arrow you stand on, an orb to look at or away
  from. Just before it counts, RSR attacks from a safe angle or waits. Examples are Neuro Squama in the Lost City of Amdapor (Hard) and
  Suzaku's arrow platforms. BossModReborn still does the turning.
- **"Lock movement while casting" goes by the danger on your own spot** with BossModReborn 7.5.8.40 or later. With an older version it may let go
  earlier, for a zone elsewhere.
- **Stacks get party mitigation as soon as BossModReborn announces them** (7.5.8.40 or later), like a raidwide, also where no marker shows. A tower on
  another player no longer hides the raidwide behind it.
- **Raises follow the party list you see**, from the top. With "Raise non-healers from the bottom of the party list up" they start at the bottom.
  Healers go from the top either way.
- **A move you press is checked, whatever kind of move it is.** With "Check intercepted movement actions with BossModReborn (Experimental)" on, RSR
  asks about every dash, leap and backstep you press, not only about moves to a placed object. An unsafe one does not go. It works
  even with "Check where movement actions land" off. A dash that only goes to allies, like Aetherial Manipulation, is measured against the
  ally it goes to, not against the boss you have targeted.
- **A press RSR cannot take over goes to the game**, also with "Also pass your press to the game" off. A checked move follows that setting
  like any other action.
- **BossModReborn's planned actions end with their plan.** If the timeline shifts and the window closes, RSR drops the action. It also queues
  a planned action only once.
- **MP potions** go as soon as you miss what the potion in your bag restores. A normal quality potion no longer waits for the amount of a high
  quality one.
- **An Arcanist can raise**, so RSR counts an Arcanist in the party like a Summoner.
- **Flamethrower** counts the enemies in the cone in front of you.
- **Enemies that resist physical attacks** are left alone by weaponskills too, not only by actions the game marks as physical.
- **A fight starts with its enemy.** If you join late or are raised, RSR no longer takes that moment for the pull, so no opener and no opening
  tincture goes then.
- **True North goes behind healing and mitigation**, unless you command it.
- **Leaps** check running casts without BossModReborn too, and the floor at objects you leap to. One that only moves you takes a global cooldown only
  when it carries you farther than you would run meanwhile.
- **"Lock movement while casting"** lets go for any avoidable hit it sees on your spot, whenever it lands. A Passage of Arms on the move starts
  only for a hit within its own 5 seconds.
- **Attacks turned back from the sides and rear** leave the front open. With "High HP" targeting, a boss comes after his adds.
- **Statuses that forbid acting:** if the game shortens one, RSR follows. One that hit you for acting just after its end gets a longer wait.
- **What RSR learns from hits** is steadier. Blocked and parried hits, misses and series cut short no longer lower a learned value, and a game
  update no longer resets what was seen before. Cross and charge shapes are measured as they land.
- **RSR's shorter action lock** rises again in larger steps after a zone change, until the server first refuses.

## Commands and windows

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
