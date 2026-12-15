# Changes since 7.5.8.19+wsh1

What this release changes in the fight. For the whole distance from upstream, see
[`fork-changes-in-play.md`](fork-changes-in-play.md).

Everything here is established in the code and compiled; none of it is measured in a fight yet.

## Beastmaster on the Crucible boards: enmity where the fight takes place

`Use Snarl and Challenge based on your HP and your familiar's HP (Crucible only)`, **on by default**.
An enemy walks to whoever holds it, and the familiar barely moves. Before, a Snarl after you had
pulled an enemy out of an area attack sent it back to the familiar, out of your reach, and you dealt
no damage for a long time. Snarl and Challenge have recasts of their own (15 s each), and the rules
now follow where the fight takes place:

- **Challenge brings your target to you.** When the familiar holds your target out of your reach
  and you came no closer for a GCD, Challenge pulls it to you.
- **The pull is kept until relief really comes.** After a pull you hold the enemy until it has
  arrived and the familiar can take it over within your reach; with the familiar too far away,
  until the target dies. Without a known time to kill there is no pull.
- **Snarl no longer turns your target away.** A Snarl by your thresholds waits while a pull is
  open, and does not send your target out of your reach unless the familiar stands within reach of
  you or of the target.
- **It checks itself.** An enemy kind that does not come closer after a pull, or stays by you after
  a Snarl, ends the pull or the hold for that kind in the area, with a line in the trace.

`Only use Snarl and Challenge on Last Horn`, **on by default**: Challenge still comes on every horn
when the familiar would fall and you would not, and to bring your target to you; on the other horns
no Snarl relieves you afterwards, so the pull is brought only while your health carries that target
until it dies.

## Beastmaster on the Crucible boards: team choice by measured outcomes

- **Score plays for the win odds it has measured.** Each board keeps its last five runs. A team
  size's odds are the share of those runs it won with its fighters' health; among sizes that win
  more than half, Score takes the one with the most points in a won run, squad points included.
  A run counts as won only when its final fight ends on the board with you alive.
- **Safe win: a safe win first, then the best score, then levelling.** It starts from Score's team
  and shrinks only to a size a finished run without a fall has measured to carry. Measured safe, it
  takes a one-kin team where that is measured safe too, or fills the places behind the core with
  familiars still below the level limit, each only while the team stays measured safe.
- **Score's core order.** Roles first, then the strongest hitter per weakness, then health, so a
  lone hitter of a weakness is not pushed back by a sturdier familiar.
- A trace line names each team size and its reason.

## Crucible shop

A shop never sells a piece it bought in the same visit, and never sells for nothing. The last shop
sells a piece that can act in the final fight without a purchase only when the tokens reach
Rolling in Riches.

## Sage: Phlegma ahead of Dyskrasia

In a pack, Dyskrasia took every GCD, so Phlegma never came and its charges overflowed, although at
three enemies a Phlegma deals 1380 potency against Dyskrasia's 510. Phlegma now comes right after
the Pneuma checks and waits behind an active Eukrasia, which keeps the countdown DoT first. Its
overcap check reads the charges from the game.

## Astrologian: Earthly Star before a wandering enemy walks in

Where the pull guard spares enemies not fighting yet, a placed Earthly Star is set off while such an
enemy is still outside its reach and would reach the edge within a GCD. Before, a patrol that walked
into the star was pulled onto the party when it burst by itself. A star placed by hand counts too.

## Tanks: Provoke only for the own party

`Provoke when there is another tank in the party` and `Take the enemy from a co-tank in danger`
answered any non-tank figure within 48 y, so a tank outside its own FATE provoked enemies chasing
strangers and pulled them onto itself. A player outside the party, or a figure such a player owns,
is no longer a reason to provoke; trust companions and escorts still are.

## BossMod moves with BossModReborn 7.5.8.16 and later

BossModReborn now runs presets only through its AI. RSR read the AI's goal under RSR's own preset as
"BossMod walks you", so the positional move closed after one frame and the death counter move for
the rest of the fight. A goal under one of RSR's presets no longer counts as BossMod walking, and a
plan suspension set while RSR's preset ran is set again after clearing it. Older BossModReborn
versions behave as before.

## Gaze attacks

The gaze list is generated from a newer BossModReborn: 15 gazes added, among them Angra Mainyu,
Forgall, the Ruby Weapon and the Crucible's King Ahriman.

## Raise and emergency presses

- A timed status the client shows at 0 s, such as Transcendent in its last second, is read as
  running out, not as lasting forever. Before, the target lists stopped updating for up to a
  second after every raise.
- An emergency ability pressed ahead of the queue waits for its charge; before, the server refused
  some of these presses with "Not yet ready".

## Rotation options per rotation

A rotation's options are read and written under the rotation that actually runs. When the chosen
rotation could not be loaded and another of the job ran instead, that one took over the chosen
one's values for settings of the same name, such as a Benediction threshold of 15 % instead of 30 %.
