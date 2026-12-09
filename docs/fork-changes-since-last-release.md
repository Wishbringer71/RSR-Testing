# Changes since 7.5.8.12+wsh2

What this release changes in the fight. For the whole distance from upstream, see
[`fork-changes-in-play.md`](fork-changes-in-play.md).

## Stopping enemy casts

- **More than area attacks are worth stopping.** A sleep or stun went only for a cast that
  hits the party, or one a sleep had already stopped. Now RSR also learns from the landing:
  an enemy cast that puts a harmful status on one member, or that strengthens or heals an
  enemy, is stopped from its second cast on. Learned casts are kept between sessions. Only
  statuses the game shows count, and a cast that a sleep does not stop is not tried again.
- **Melee Leg Sweep stops casts.** Leg Sweep takes the same casts as the sleep, from an
  enemy within its reach. The tank's Low Blow and the melee's Leg Sweep go before the
  attacks of the GCD.

## Deep dungeons

- **A sleep holds.** RSR does not sleep an enemy that a party member damaged within the
  last GCD length, blocked and parried hits included. An enemy whose sleep broke early
  counts as fought until the fight ends. The old locks for the whole fight and the floor are
  gone, so one broken sleep no longer stops the sleep on other enemies.
- **Your own auto-attack no longer wakes the sleep.** The enemy RSR targets for its sleep no
  longer counts as fought, so the choice no longer jumps between enemies every frame.

## Death counters

- **BossMod walks you to the cure.** While a status runs that kills when its counter ends
  and that healing or Esuna cannot remove, RSR turns on BossModReborn's movement until it
  ends. `Move to end a death counter through BossMod` is **on by default**. When BossMod's AI
  may only move for positionals, it gets full movement for the counter, and its own setting comes
  back afterwards. Positional movement waits while a counter runs.
- **Positional movement no longer flickers with the AI on.** Once BossMod's AI takes its
  first goal in a fight, it counts as walking until the fight ends.

## Facing before a forced march

- **Your facing holds before a march or about-face order.** Actions that turn you or jump
  get no target while such an order is about to run out. This covers the time to reach the
  target, the cast, the lock and the measured lead.

## Healing out of danger

- **No healing spree after a job change.** Out of danger, RSR no longer spends heals,
  barriers, regens or mitigation on a member who is merely missing HP. In a sanctuary it
  spends none at all. Before, a healer who changed job in a city cast Regen, Asylum and
  Divine Benison on itself.

## Target update

- **No frame lost to a figure without cast data.** A rule that looks at every figure for casts that would lay a
  damaging status skipped none; one without cast data ended the target update for that frame, so the raise, cleanse,
  provoke and interrupt targets stayed a frame old. It now reads only figures that carry cast data.

## Crucible (Beastmaster)

- **Item and gear slots are planned over the whole board.** Buying, loot, treasure and use
  are counted against the inventory limit before anything is taken. The game no longer has
  to ask you what to throw away.
- **The shop sells for you.** "Sell and buy" sells what the list sells, then buys; the game still asks before each
  sale, and RSR stops if it asks about another piece. In the last shop before the final fight, pieces that do nothing
  there, such as a spare Blessed Horn with every familiar alive, are sold without a purchase. An item is not sold
  this way while Economic Ethos stands, and nothing is sold while Habitual Hoarder is at stake.
- **The shop trades.** A held piece can pay for a better offer in the same visit, several
  trades go in one visit, and several held pieces can be sold together for one or more
  purchases. In the last shop, trades also count for points.
- **Gear is weighed by everything it does.** The shop measures and values more than raw
  load:
  - block rate and block strength, measured per fight;
  - absorbing and reflecting damage;
  - statuses that trigger on a block, a hit, a crit, a kill or a combo;
  - added and counter damage, Damage Up and haste;
  - a higher loot rate, counted as the healing of the expected spoils;
  - more tokens, counted at the shop's value per token;
  - TP accumulation and TP recovery, by the TP you gain and what an axe makes of a TP;
  - rapid recast, by the abilities that wait on their recast;
  - critical hit power, once ten critical hits with it are measured;
  - movement speed, on the part of your damage taken that came from named actions.

  Each shop line names what was not weighed and why.
- **Points at the end of a run.** In the final fight, surplus healing waits until the end so
  that your remaining HP bring points. It waits only while your HP minus the heaviest
  measured hit stay above the potion line and no hit on you is announced.
- **The familiar before the value.** A damage item goes at once when the enemies in its reach
  would kill the familiar faster than they fall.
- **Blessed Horn.** A familiar that falls on the board misses every fight left, the final one
  too. RSR now uses a held Blessed Horn on it between fights, familiars of the final fight's
  plan first, and checks that the horn was taken. The shop buys a horn when a familiar is down,
  and keeps one while fights before the final fight remain.
- **Challenge saves a familiar on every horn.** With `Only use Snarl and Challenge on Last Horn`
  on, Snarl and Challenge still take the hits off a familiar that the next hit would fell, on
  every horn.
- **New familiars level.** A familiar that has never been in a run counts as rank 1 when you
  level, so a freshly caught one joins the team.
