# Changes since 7.5.8.33+wsh1

What this release changes in the fight. For the whole distance from upstream, see
[`fork-changes-in-play.md`](fork-changes-in-play.md).

## Healing
- **No more error from a status that shows no time.** An own weaponskill or spell that lays a status without a remaining
  time raised an exception every frame for up to three seconds (`DotPlanner.WatchArrival`, since 7.5.8.33+wsh1). The same
  calculation in the renewal of a single-target heal over time could fail the check of its target. The measurement now
  waits until a time shows, and such a heal over time is not renewed yet.

## Windows
- **Escape no longer turns RSR's display windows off for good.** With the focus on the State, Control or Diagnostics
  window - after a click on Auto or Manual, say - the next Escape closed it and switched its setting off, so it was
  missing after the next start; the gamepad back button did the same. Now only its close button, `/rotation Control` for
  the State window and the settings do that. Escape goes to the game instead, also with the Next Action or Intercepted
  Action window focused, and none of these windows takes the focus when it appears.
