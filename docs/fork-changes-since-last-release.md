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
- **Regen and Aspected Benefic no longer cut themselves off.** A heal over time still running on a member was renewed up to
  5 s before its end and usually lost a tick. It is now renewed right after its last tick, early enough that the new one is
  there for the next: no tick lost, no gap, and fewer GCDs spent on it over a long pull.
- **Damage over time is timed more exactly.** Ticks of ground effects no longer disturb the target's tick clock, and the time
  between an action and its status is measured per action instead of assumed.

## White Mage
- **Liturgy of the Bell no longer goes into a series of hits that is already over.** Hits your barrier swallowed whole
  were not counted, so RSR expected more to come and placed the bell after the last one, where it healed only when it ran
  out. The same count serves Macrocosmos, Panhaima and Seraphism.

## All jobs
- **Learned area damage gets confirmed sooner.** One member with Vulnerability Up made the whole hit count as unreliable,
  so RSR kept spending party mitigation on small attacks and kept figures that were too high. The members without
  the debuff now give the reliable figure. The highest hit still counts for protection.
- **Group damage buffs no longer overwrite each other.** A second Searing Light, Battle Litany, Brotherhood, Divination,
  Chain Stratagem or any other raid buff replaces the one already running. RSR used to press it up to five seconds before
  the first one ended, and did not see a buff another player had pressed a moment ago. It now waits until the running one is
  gone. Embolden and Starry Muse did not notice a second player's buff at all; now they do. Technical Step waits so that its
  finish lands after another dancer's. The setting "GCDs left on the DoT or status when it is reapplied" starts at 0 for
  these actions; a value you changed yourself stays. Mitigation keeps its overlap, so no gap opens in front of a hit.
- **Attacks that hit you several times at once are counted in full.** RSR reads damage the game has announced but not yet
  applied, to react to a deadly hit in time. When one attack struck the same character two or three times, only the first
  hit counted. All of them do now, for tank invulnerabilities and for healing.
- **An ability with charges is no longer stuck until another ability is used.** After True North, Lightspeed, Oblation, Aurora or
  Retrace, RSR refused the next use until any other ability had gone out, even long after the effect had ended. It now waits
  only until the effect can be seen. The same lock kept a Scholar from a rescue Excogitation after Recitation was spent.
- **Ready for BossModReborn's next version.** It renames everything other plugins read from it. RSR follows the name by itself,
  also when BossModReborn is updated while the game runs, so predicted raidwides, tankbusters and safe spots stay. That
  version drops its presets: until RSR uses the new way, "Move into positionals through BossMod" pauses
  there, and "Move to end a death counter through BossMod" needs BossMod's AI switched on.
- **Mitigation is no longer spread too far apart in synced content.** Below the level that gives an ability its second charge, RSR
  took it for still running longer than it was and held back the rest of your mitigation.

## Summoner
- **Energy Drain no longer sits ready for most of a minute.** RSR used Energy Drain and Energy Siphon only while a big summon
  stood. Used late in one, they came back just after the next had ended and waited for the one after it, with an empty
  Aetherflow gauge. They now go as soon as they are ready, unless the next big summon is due within one GCD.
- **Searing Light no longer starts long before the big summon.** RSR could press it up to 7.5 s early, so the end of the summon
  phase ran without the buff. It now goes only when the summon can really follow: Carbuncle is there, the summon is ready
  by the next GCD, and the enemies live long enough. With less than 10 s left on a pack, it is saved for the next one.
- **The fight opens with the big summon when it is ready.** RSR used to open with a primal, which sends Carbuncle away and held
  the big summon back for 6 to 8 s. A filler spell now lands the first hit and the summon follows. While you are moving,
  a primal still opens.

## Red Mage
- **Vercure and Verraise no longer break the melee combo.** "Prevent healing during burst combos" and "Prevent raising during
  burst combos" did not recognise the combo's enchanted steps, the ones a fight uses. They hold through them now; healing
  still goes out when no healer lives or a member is about to die.

## Dragoon
- **Life Surge knows Chaos Thrust.** Below level 86 it takes the place of Chaotic Spring as the last strong hit before Battle
  Litany ends.
