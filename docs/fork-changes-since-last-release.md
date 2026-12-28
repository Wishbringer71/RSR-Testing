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
