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

- **The early Dia waits behind the filler heal.** With `Use DOT while moving even if it does not need refresh` on,
  Dia was put on again before it was due even while a member stood below the line of `Use GCD heals when there's
  nothing else to do`; it now steps back for that heal, as the early damage over time of every other healer already
  did.

- **BeirutaWHM no longer hard-casts Raise just because Thin Air is up.** Its own raise branch cast Raise for eight
  seconds under Thin Air whatever `Hard-cast raise` allowed, also with no hard cast at all and while a second healer
  was alive; the central raise path now decides for it as for every other rotation.

## Tanks and melee

- **Low Blow and Leg Sweep stop the casts your interrupt cannot take.** An interruptible cast under 2 seconds, a cone,
  a ring or a small area, or any cast with `Interrupt enemy casts` off, was stopped by healers and casters but not by a
  ready Low Blow or Leg Sweep. Low Blow now also covers casts while Interject is not yet learned.

- **An enemy of your own FATE attacking a party member is provoked again.** With `Provoke any enemy not on the Don't
  provoke list` off, RSR provoked no enemy of the FATE you take part in at all, not even one on your healer; it now
  treats them like any other enemy: one on a party member is taken, one on another player is left to them.

## Beastmaster (The Masked Crucible)

- **A familiar about to fall no longer leaves you carrying past your window.** When the familiar's next loss would fell
  it and you would not hold your own HP above `Your HP floor` until Snarl is ready again, RSR chose neither Snarl nor
  Challenge and you kept the enemy down to the floor; it now gives the familiar everything with Snarl. While you do
  hold your window, Challenge still takes the enemy back.
- **The shop counts the HP reserve of an item that afflicts you only with gear that resists the affliction.** The
  Potion of Feral Constitution, whose Pollen no gear resists, no longer counts as a heal, and its shop line no longer
  ends in an empty "while you carry a".

## Deep dungeons

- **`Deep dungeons: put further enemies that attack your party to sleep` renews a sleep only where it holds.** A
  sleeper hit by the party within the last GCD, one whose sleep broke early this fight, or one taking damage over time
  is no longer renewed: each would wake before the renewed sleep runs out, or is not to be slept again.
- **A sleep you cast by hand is not repeated.** After your own sleep cast ends, RSR waits one GCD for its status
  before choosing that enemy again; before, a press the game carried out without RSR left that gap open and the next
  GCD could cast a second sleep on the same enemy.

## All jobs

- **Quelling Wave reaches enemies with spikes, and `Do not attack enemies whose spikes damage their attackers` off
  attacks them.** Two checks kept these enemies out of every target list: the target check let an action reach only
  enemies in the hostile list, and the built-in list of invulnerable statuses held Blaze Spikes, Paralyzing Spikes and
  Needles Out. An action that removes every spike of an enemy now reaches it, also when used for its damage, and a
  spike status from the built-in list no longer counts as invulnerability; one you add yourself still does.
