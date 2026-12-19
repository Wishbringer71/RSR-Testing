# Changes since 7.5.8.25+wsh1

What this release changes in the fight. For the whole distance from upstream, see
[`fork-changes-in-play.md`](fork-changes-in-play.md).

## Dark Knight

- **The Blackest Night hold covers every mitigation that would starve the barrier.** On a group pull, while a barrier
  waits to be spent, Dark Missionary now waits as Reprisal already did (barrier on any party member); Oblation on
  yourself and Dark Mind wait while the barrier is on you. Arm's Length for its slow now waits only for a barrier on
  you: it slows only what hits you, so a barrier on another member no longer leaves your own pack unslowed.

## White Mage

- **`Enemies in Holy's radius before holding` counts in Holy's radius**, as its text says, not in the whole
  25-yalm range: a boss with adds standing apart no longer makes Holy wait for a barrier.

## Tanks and melee

- **Low Blow and Leg Sweep stop the casts your interrupt cannot take.** An interruptible cast under 2 seconds, a cone,
  a ring or a small area, or any cast with `Interrupt enemy casts` off, was stopped by healers and casters but not by a
  ready Low Blow or Leg Sweep. Low Blow now also covers casts while Interject is not yet learned.
