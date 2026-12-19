# Changes since 7.5.8.25+wsh1

What this release changes in the fight. For the whole distance from upstream, see
[`fork-changes-in-play.md`](fork-changes-in-play.md).

## Dark Knight

- **The Blackest Night hold covers every mitigation that would starve the barrier.** On a group pull, while a barrier
  waits to be spent, Dark Missionary now waits as Reprisal already did (barrier on any party member); Oblation on
  yourself and Dark Mind wait while the barrier is on you. Arm's Length for its slow now waits only for a barrier on
  you: it slows only what hits you, so a barrier on another member no longer leaves your own pack unslowed.

## Healers

- **`Stop healing when enemies will die within` now holds for healers too**, as its text says: before, it stopped
  only the healing of tanks and damage dealers that heal. It still heals while a party member is in danger or an
  announced area hit would put one there, so the end of a pack saves the healing GCDs and MP the enemies' death makes
  needless without leaving a member in danger unhealed.

## White Mage

- **`Enemies in Holy's radius before holding` counts in Holy's radius**, as its text says, not in the whole
  25-yalm range: a boss with adds standing apart no longer makes Holy wait for a barrier.

## Tanks and melee

- **Low Blow and Leg Sweep stop the casts your interrupt cannot take.** An interruptible cast under 2 seconds, a cone,
  a ring or a small area, or any cast with `Interrupt enemy casts` off, was stopped by healers and casters but not by a
  ready Low Blow or Leg Sweep. Low Blow now also covers casts while Interject is not yet learned.

## Deep dungeons

- **`Deep dungeons: put further enemies that attack your party to sleep` renews a sleep only where it holds.** A
  sleeper hit by the party within the last GCD, one whose sleep broke early this fight, or one taking damage over time
  is no longer renewed: each would wake before the renewed sleep runs out, or is not to be slept again.
- **A sleep you cast by hand is not repeated.** After your own sleep cast ends, RSR waits one GCD for its status
  before choosing that enemy again; before, a press the game carried out without RSR left that gap open and the next
  GCD could cast a second sleep on the same enemy.
