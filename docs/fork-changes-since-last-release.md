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

- **The full heal is the last resort.** Benediction, Excogitation, Taurochole as a heal and the
  last charge of Essential Dignity go only when the next damage that no heal spell can still
  answer would leave the member near death. RSR adds up the measured hits within one heal GCD,
  counts an attacked member as facing damage it cannot measure, and inside a raise window counts
  only the damage after it. Before, these heals went whenever any area cast was coming, the target
  was attacked or its health fell at all. A hold that left a member near death or dead makes that
  hit count as unmeasured in the area from then on.

- **The cheaper instant heal comes first.** Every healer uses Tetragrammaton, Lustrate, Druochole
  or Celestial Intersection on the same member before the last-resort heal where its measured heal
  covers what is missing. Recitation goes on Excogitation only where Lustrate falls short.

- **A member out of danger is left to his heal over time.** New option, on by default: in a fight
  outside PvP, a member under a heal over time who is unhurt and unattacked gets no GCD heal while
  he stands well above the critical line. Aggro, a hit, falling health or a dangerous announced hit
  end it at once; a member who fell near death while left to it turns the rule off in that area.

- **The heal over time against damage over time follows a patch.** The learned strength of an
  enemy damage over time is kept per game version. After a patch that weakens it, the heal over
  time is no longer laid early against it for good.

## Tanks

- **The ranged attack takes an enemy off a non-tank.** While Provoke recovers, a tank uses
  Tomahawk, Shield Lob, Unmend or Lightning Shot on an enemy that attacks a member who is no
  tank, from 3 y to 20 y. It costs one GCD of a combo step, which the ranged attack keeps.

- **Dark Knight: The Blackest Night and Oblation also on a raised member.** A member just raised
  counts like any other member below the threshold; his raise protection ends with his first
  action, before the barrier would.

## Learned values after a patch

- **Learned figures follow a patch down, not only up.** Hit series, the gaps between their hits,
  the span of area series, the delay of a tankbuster after its marker, the harmful enemy casts
  RSR stops, and the Crucible values by rank (heaviest load, net loss, familiar loss) are now
  revised per game version. After a patch that shortens a series, delays a tankbuster, removes a
  status from a cast or eases a board, RSR stops planning for the old figure: no protection laid
  for hits that no longer come, no plan that ends before the later hit, fewer rests and purchases
  than the old board needed.

## Deep dungeons

- **Every own sleep is recognised.** RSR sees its sleep at the enemy's status, whichever
  press, rule or hand put it there. An enemy whose sleep broke is marked as fought, and no
  second sleep goes on an enemy you are already casting one on.

## Plugin loaded in a fight

- **A running fight is not taken for the pull.** When the plugin loads while you are already
  in combat, no opener rule (Pictomancer, Black Mage, Machinist), tankbuster forecast or
  second-burst timing counts that moment as the start of the fight.
