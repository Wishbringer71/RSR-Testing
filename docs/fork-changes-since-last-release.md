# Changes since 7.5.8.36+wsh1

What this release changes in the fight. For the whole distance from upstream, see
[`fork-changes-in-play.md`](fork-changes-in-play.md).

## Tank

- **Orbonne Monastery, Agrias: Heavenly Shield against Divine Ruination.** With Agrias's tether on you, RSR holds up the shield against
  Divine Ruination too. The hit no longer lands. You see the shield go up as the cast runs out, if you face her.
- **Two tankbusters in a row.** How much a vulnerability makes the second hit worse is no longer read from actions that turned out to hit
  the whole party. Your cooldown for the second hit goes by the hits on the tank.

## Healing and cleansing

- **Blue Mage, Beastmaster and Phantom Oracle cleanse.** Blue Mage uses Exuviation when the member with the status stands in its 6 yalms.
  Beastmaster uses Scouring Ash. As Phantom Oracle, a job without a cleanse of its own uses Recuperation on a status that lasts longer than
  Recuperation itself. Before, none of them cleansed.
- **A hit on a healer or a damage dealer counts the mitigation that is still up when it lands.** A Reprisal that ends during the cast no longer
  holds back the heal.
- **Blue Mage with Aetheric Mimicry** counts as the tank or healer he plays everywhere, also where RSR sorts the party by role.

## All jobs

- **A move you press is checked, whatever kind of move it is.** With "Check intercepted movement actions with BossModReborn (Experimental)" on, RSR
  asks about every dash, leap and backstep you press, not only about moves to a placed object. An unsafe one does not go. It works
  even with "Check where movement actions land" off.
- **A press RSR cannot take over goes to the game**, also with "Also pass your press to the game" off. A checked move follows that setting
  like any other action.
- **BossModReborn's planned actions end with their plan.** If the timeline shifts and the window closes, RSR drops the action. It also queues
  a planned action only once.
- **MP potions** go as soon as you miss what the potion in your bag restores. A normal quality potion no longer waits for the amount of a high
  quality one.
- **An Arcanist can raise**, so RSR counts an Arcanist in the party like a Summoner.
- **Flamethrower** counts the enemies in the cone in front of you.
- **Enemies that resist physical attacks** are left alone by weaponskills too, not only by actions the game marks as physical.
