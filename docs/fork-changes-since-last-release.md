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

## Healing and cleansing

- **Blue Mage, Beastmaster and Phantom Oracle cleanse.** Blue Mage uses Exuviation when the member with the status stands in its 6 yalms.
  Beastmaster uses Scouring Ash. As Phantom Oracle, a job without a cleanse of its own uses Recuperation on a status that lasts longer than
  Recuperation itself. Before, none of them cleansed.
- **A hit on a healer or a damage dealer counts the mitigation that is still up when it lands.** A Reprisal that ends during the cast no longer
  holds back the heal.
- **A member at the very end of his health is healed at once.** When the forecast of his fall has run out and he still lives, RSR reads him as
  falling now. Before, he counted as safe for up to a second.
- **Two protections on one member: the longer one counts.** A tank under Hallowed Ground with a shorter protection beside it no longer draws
  heals and cooldowns. Living Dead is left out of that count while no healing is held back for it.
- **Summoner and Red Mage: Swiftcast stays for a waiting raise** even with a damage option for Swiftcast on. The option decides again once
  nobody in reach is dead.
- **Beiruta's healers protect the tank from his tankbuster again.** When the hit misses the healer, RSR no longer turns down Excogitation,
  Protraction, Exaltation, Celestial Intersection, Divine Benison, Aquaveil, Haima, Taurochole and Krasis on the tank. Their heals on a member about to fall also go
  at the first call.
- **Blue Mage with Aetheric Mimicry** counts as the tank or healer he plays everywhere, also where RSR sorts the party by role.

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
