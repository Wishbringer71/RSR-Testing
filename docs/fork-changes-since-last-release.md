# Changes since 7.5.8.16+wsh1

What this release changes in the fight. For the whole distance from upstream, see
[`fork-changes-in-play.md`](fork-changes-in-play.md).

## Pulling enemies

- **Earthly Star no longer pulls new packs.** A friendly ground area that also damages
  enemies, such as Earthly Star, is not placed where its area holds an enemy that is not
  fighting yet and that the pull guard protects. RSR moves it to the party member spot that
  covers the most members and pulls nothing; with no such spot it waits. This holds for every
  job and every rotation.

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
