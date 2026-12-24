# Changes since 7.5.8.30+wsh1

What this release changes in the fight. For the whole distance from upstream, see
[`fork-changes-in-play.md`](fork-changes-in-play.md).

## Healers
- **Benediction and the other strongest heals stay in reserve more reliably.** RSR lets a cheaper heal such as
  Tetragrammaton go first when it covers what is missing, and stops trusting it in an area once that failed. It counted
  as failed when a member was merely heading down, even at full health. Now only a member who died or stands near death
  counts, so the 180 s heal is still there when it is needed.
- **Fewer heals after a single light hit.** "Heal ahead of incoming damage" read one hit as damage that keeps coming, so healers
  spent a GCD on members well above the threshold although nothing followed. It now acts when damage repeats, or when one
  more hit of the largest size seen lately would take the member down to the healing threshold. Tanks under steady attacks
  and members after a heavy hit are healed as early as before.

## White Mage
- **Liturgy of the Bell no longer goes into a series of hits that is already over.** Hits your barrier swallowed whole
  were not counted, so RSR expected more to come and placed the bell after the last one, where it healed only when it ran
  out. The same count serves Macrocosmos, Panhaima and Seraphism.

## All jobs
- **Learned area damage gets confirmed sooner.** One member with Vulnerability Up made the whole hit count as unreliable,
  so RSR kept spending party mitigation on small attacks and kept figures that were too high. The members without
  the debuff now give the reliable figure. The highest hit still counts for protection.

## Summoner
- **Energy Drain no longer sits ready for most of a minute.** RSR used Energy Drain and Energy Siphon only while a big summon
  stood. Used late in one, they came back just after the next had ended and waited for the one after it, with an empty
  Aetherflow gauge. They now go as soon as they are ready, unless the next big summon is due within one GCD.
