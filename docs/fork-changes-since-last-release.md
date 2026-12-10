# Changes since 7.5.8.16+wsh1

What this release changes in the fight. For the whole distance from upstream, see
[`fork-changes-in-play.md`](fork-changes-in-play.md).

## Pulling enemies

- **A ready check ends with its completion message.** The pull guard treats a ready check as
  open only from its start message until "Ready check complete", the fight or a zone change.
  Before, a finished check could stay "open" for minutes and hold your first attack.

- **Earthly Star no longer pulls new packs.** A friendly ground area that also damages
  enemies, such as Earthly Star, is not placed where its area holds an enemy that is not
  fighting yet and that the pull guard protects. RSR moves it to the party member spot that
  covers the most members and pulls nothing; with no such spot it waits. This holds for every
  job and every rotation.

## Healing

- **An emergency heal ability no longer waits behind a queued GCD.** When a party member is
  about to fall before a heal spell could land, the heal ability RSR picks for them (Benediction,
  Essential Dignity and the like) now goes as soon as its own animation lock allows - also when
  RSR has already queued the next GCD in the game. The GCD follows after the ability, a
  fraction of a second later. Before, the ability waited until after that
  GCD, one whole spell later.

## Tanks

- **The ranged attack takes an enemy off a non-tank.** While Provoke recovers, a tank uses
  Tomahawk, Shield Lob, Unmend or Lightning Shot on an enemy that attacks a member who is no
  tank, from 3 y to 20 y. It costs one GCD of a combo step, which the ranged attack keeps.

## Deep dungeons

- **Every own sleep is recognised.** RSR sees its sleep at the enemy's status, whichever
  press, rule or hand put it there. An enemy whose sleep broke is marked as fought, and no
  second sleep goes on an enemy you are already casting one on.

## Plugin loaded in a fight

- **A running fight is not taken for the pull.** When the plugin loads while you are already
  in combat, no opener rule (Pictomancer, Black Mage, Machinist), tankbuster forecast or
  second-burst timing counts that moment as the start of the fight.
