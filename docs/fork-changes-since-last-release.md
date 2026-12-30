# Changes since 7.5.8.33+wsh1

What this release changes in the fight. For the whole distance from upstream, see
[`fork-changes-in-play.md`](fork-changes-in-play.md).

## Healing
- **No more error from a status that shows no time.** An own weaponskill or spell that lays a status without a remaining
  time raised an exception every frame for up to three seconds (`DotPlanner.WatchArrival`, since 7.5.8.33+wsh1). The same
  calculation in the renewal of a single-target heal over time could fail the check of its target. The measurement now
  waits until a time shows, and such a heal over time is not renewed yet.

## Defence
- **Party mitigation waits for the announced raidwide.** Troubadour, Tactician, Shield Samba, Kerachole, Holos and Panhaima no
  longer go on a hit at one member who takes it covered, when BossModReborn announces a raidwide after they have run out and
  before they are back. Reprisal, Feint, Addle and Dismantle already waited.

## Rotations
- **Red Mage: Dualcast raises before it sleeps.** With a member down, Sleep on an enemy's cast or on a further attacker in a
  deep dungeon took the running Dualcast, and the raise came two GCDs later. Sleep still goes first when the cast is
  measured to bring a living member near death.
- **Damage charges are no longer left over when a boss dies.** RSR releases charges kept for a burst once no such burst comes
  before the boss falls. Ley Lines, Life Surge, Meikyo Shisui and Ten counted as friendly actions and were left out.
- **Black Mage: the second Ley Lines charge waits for a raid buff.** One raid buff of another member on you or the target
  releases it, as do the first 15 seconds and a party without raid buffs. Before, both charges went at once, whatever "Use
  all Ley Lines charges on cooldown" said.
- **White Mage: Thin Air before a raise only when the raise follows.** It goes with Swiftcast ready or running, or where a
  hard cast is allowed and you stand still, and then gives the last charge too. Before, a charge went with every death,
  mostly into the next attack.
- **Scholar: Energy Drain empties the gauge for Dissipation only when Dissipation goes.** While Dissipation waited for Chain
  Stratagem, every Aetherflow stack went into Energy Drain at once and none was left to heal with.
- **Sage: in a pack the last Phlegma charge goes too.** Dyskrasia is instant, so nothing has to be kept for moving: 1,380
  against 510 potency on three enemies.
- **Monk: five chakras go into Enlightenment or Howling Fist where that deals more**, by the tooltips: from three and five
  enemies on.
- **Ninja: Ninki is spent before the next weaponskill would overfill the gauge**, by the gain its tooltip states.
- **Machinist: below level 90 Reassemble goes to Spread Shot or Scattergun only where that deals more than the tool it would
  go to otherwise** - from six or seven enemies on, and in any pack at the levels where no tool takes it.
- **Bard: Apex Arrow no longer waits for a damage over time that is not there**, as in a pack or after a change of target.
- **Dark Knight below level 90: Edge of Shadow or Darkness is used in the burst.** The condition asked for Shadowbringer and
  Living Shadow at levels that do not have them.
- **Blue Mage: Whistle and Tingle go only with an enemy in Triple Trident's reach.** From afar both ran out unused.

## Windows
- **Escape no longer turns RSR's display windows off for good.** With the focus on the State, Control or Diagnostics
  window - after a click on Auto or Manual, say - the next Escape closed it and switched its setting off, so it was
  missing after the next start; the gamepad back button did the same. Now only its close button, `/rotation Control` for
  the State window and the settings do that. Escape goes to the game instead, also with the Next Action or Intercepted
  Action window focused, and none of these windows takes the focus when it appears.
- **RSR's windows no longer load the East Asian font for the language list.** Every text size of every window held its own
  copy of a 19.5 MB font file, only so that the Language setting can name Chinese, Japanese and Korean in their own
  script. The list now has one font of its own, loaded when the setting is first shown; its names may miss a character
  for a moment then. With RSR in English, French or German no other window loads the file: by calculation 136 MB less with
  the settings open and 58 MB less with the State and Control windows. In Chinese, Japanese and Korean the windows still
  need it.

## Other plugins
- **An empty value from another plugin is answered, not thrown back.** `Config.Set`, `Config.SetTemporary` and
  `OtherCommand` raised an exception in the calling plugin when it passed no text; the settings calls now answer "not
  set", and the command acts like one typed without a parameter.
