# MNK — Abhängigkeitsmatrix

Erzeugt von `.github/scripts/audit/generate_action_matrix.py` am 2026-12-24; nicht von Hand bearbeiten. Methode und Grenzen: `docs/rotation-flow/14-action-dependency-matrix.md`.

- Basisrotation: `MonkRotation`
- Rotation: `RotationSolver/Rotations/Melee/Monk/MNK_Reborn.cs`
- Matrix als Tabelle: `MNK.csv`

## Nutzung

direkt: 46 · nur gelesen: 1 · über andere Aktion: 1

| Stufe | Aktion | Id | Art | Nutzung |
|---|---|---|---|---|
| alle | Sprint (`SprintPvE`) | 3 | System | direkt |
| Nahkämpfer | Arm's Length (`ArmsLengthPvE`) | 7548 | Ability | direkt |
| Nahkämpfer | Bloodbath (`BloodbathPvE`) | 7542 | Ability | direkt |
| Nahkämpfer | Feint (`FeintPvE`) | 7549 | Ability | direkt |
| Nahkämpfer | Leg Sweep (`LegSweepPvE`) | 7863 | Ability | direkt |
| Nahkämpfer | Second Wind (`SecondWindPvE`) | 7541 | Ability | direkt |
| Nahkämpfer | True North (`TrueNorthPvE`) | 7546 | Ability | direkt |
| Job | Arm of the Destroyer (`ArmOfTheDestroyerPvE`) | 62 | Weaponskill | direkt |
| Job | Bootshine (`BootshinePvE`) | 53 | Weaponskill | direkt |
| Job | Brotherhood (`BrotherhoodPvE`) | 7396 | Ability | direkt |
| Job | Celestial Revolution (`CelestialRevolutionPvE`) | 25765 | Weaponskill | direkt |
| Job | Demolish (`DemolishPvE`) | 66 | Weaponskill | direkt |
| Job | Dragon Kick (`DragonKickPvE`) | 74 | Weaponskill | direkt |
| Job | Earth's Reply (`EarthsReplyPvE`) | 36944 | Ability | direkt |
| Job | Elixir Burst (`ElixirBurstPvE`) | 36948 | Weaponskill | direkt |
| Job | Elixir Field (`ElixirFieldPvE`) | 3545 | Weaponskill | direkt |
| Job | Enlightened Meditation (`EnlightenedMeditationPvE`) | 36943 | Ability | direkt |
| Job | Enlightenment (`EnlightenmentPvE`) | 16474 | Ability | direkt |
| Job | Fire's Reply (`FiresReplyPvE`) | 36950 | Weaponskill | direkt |
| Job | Flint Strike (`FlintStrikePvE`) | 25882 | Weaponskill | direkt |
| Job | Forbidden Meditation (`ForbiddenMeditationPvE`) | 36942 | Ability | direkt |
| Job | Form Shift (`FormShiftPvE`) | 4262 | Weaponskill | direkt |
| Job | Four-point Fury (`FourpointFuryPvE`) | 16473 | Weaponskill | direkt |
| Job | Howling Fist (`HowlingFistPvE`) | 25763 | Ability | direkt |
| Job | Inspirited Meditation (`InspiritedMeditationPvE`) | 36941 | Ability | direkt |
| Job | Leaping Opo (`LeapingOpoPvE`) | 36945 | Weaponskill | direkt |
| Job | Mantra (`MantraPvE`) | 65 | Ability | direkt |
| Job | Masterful Blitz (`MasterfulBlitzPvE`) | 25764 | Weaponskill | nur gelesen — Behälter: der Knopf wird zu anderen Aktionen |
| Job | Perfect Balance (`PerfectBalancePvE`) | 69 | Ability | direkt |
| Job | Phantom Rush (`PhantomRushPvE`) | 25769 | Weaponskill | direkt |
| Job | Pouncing Coeurl (`PouncingCoeurlPvE`) | 36947 | Weaponskill | direkt |
| Job | Riddle of Earth (`RiddleOfEarthPvE`) | 7394 | Ability | direkt |
| Job | Riddle of Fire (`RiddleOfFirePvE`) | 7395 | Ability | direkt |
| Job | Riddle of Wind (`RiddleOfWindPvE`) | 25766 | Ability | direkt |
| Job | Rising Phoenix (`RisingPhoenixPvE`) | 25768 | Weaponskill | direkt |
| Job | Rising Raptor (`RisingRaptorPvE`) | 36946 | Weaponskill | direkt |
| Job | Rockbreaker (`RockbreakerPvE`) | 70 | Weaponskill | direkt |
| Job | Shadow of the Destroyer (`ShadowOfTheDestroyerPvE`) | 25767 | Weaponskill | über Arm of the Destroyer |
| Job | Six-sided Star (`SixsidedStarPvE`) | 16476 | Weaponskill | direkt |
| Job | Snap Punch (`SnapPunchPvE`) | 56 | Weaponskill | direkt |
| Job | Steel Peak (`SteelPeakPvE`) | 25761 | Ability | direkt |
| Job | Steeled Meditation (`SteeledMeditationPvE`) | 36940 | Ability | direkt |
| Job | Thunderclap (`ThunderclapPvE`) | 25762 | Ability | direkt |
| Job | Tornado Kick (`TornadoKickPvE`) | 3543 | Weaponskill | direkt |
| Job | True Strike (`TrueStrikePvE`) | 54 | Weaponskill | direkt |
| Job | Twin Snakes (`TwinSnakesPvE`) | 61 | Weaponskill | direkt |
| Job | Wind's Reply (`WindsReplyPvE`) | 36949 | Weaponskill | direkt |
| Job | the Forbidden Chakra (`TheForbiddenChakraPvE`) | 3547 | Ability | direkt |

## Beziehungen

### Aus den Wirktexten (Spiel)

| Aktion | Beziehung | zu |
|---|---|---|
| Arm of the Destroyer | Ausbau (Arm of the Destroyer Mastery) | Shadow of the Destroyer |
| Bootshine | Ausbau (Beast Chakra Mastery) | Leaping Opo |
| Celestial Revolution | Bedingung (kein Status) | three Beast Chakra |
| Demolish | Bedingung (kein Status) | coeurl form |
| Earth's Reply | braucht Earth's Rumination | Riddle of Earth |
| Elixir Burst | Bedingung (kein Status) | three of the same Beast Chakra |
| Elixir Field | Ausbau (Beast Chakra Mastery) | Elixir Burst |
| Elixir Field | Bedingung (kein Status) | three of the same Beast Chakra |
| Enlightened Meditation | Bedingung (kein Status) | less than five chakra are open |
| Enlightenment | Bedingung (kein Status) | combat and under the effect of five Chakra |
| Fire's Reply | braucht Fire's Rumination | Eigenschaft Enhanced Riddle of Fire |
| Flint Strike | Ausbau (Flint Strike Mastery) | Rising Phoenix |
| Flint Strike | Bedingung (kein Status) | three distinct Beast Chakra |
| Forbidden Meditation | Bedingung (kein Status) | less than five chakra are open |
| Four-point Fury | Bedingung (kein Status) | raptor form |
| Howling Fist | Ausbau (Howling Fist Mastery) | Enlightenment |
| Howling Fist | Bedingung (kein Status) | combat and under the effect of five Chakra |
| Inspirited Meditation | Ausbau (Howling Fist Mastery) | Enlightened Meditation |
| Inspirited Meditation | Bedingung (kein Status) | less than five chakra are open |
| Masterful Blitz | Knopf wird zu | Celestial Revolution |
| Masterful Blitz | Knopf wird zu | Elixir Burst |
| Masterful Blitz | Knopf wird zu | Elixir Field |
| Masterful Blitz | Knopf wird zu | Flint Strike |
| Masterful Blitz | Knopf wird zu | Phantom Rush |
| Masterful Blitz | Knopf wird zu | Rising Phoenix |
| Masterful Blitz | Knopf wird zu | Tornado Kick |
| Phantom Rush | braucht Lunar Nadi and Solar Nadi, as well as three Beast Chakra (Erzeuger nicht im Text) | Lunar Nadi and Solar Nadi, as well as three Beast Chakra |
| Pouncing Coeurl | Bedingung (kein Status) | coeurl form |
| Rising Phoenix | Bedingung (kein Status) | three distinct Beast Chakra |
| Rising Raptor | Bedingung (kein Status) | raptor form |
| Rockbreaker | Bedingung (kein Status) | coeurl form |
| Snap Punch | Ausbau (Beast Chakra Mastery) | Pouncing Coeurl |
| Snap Punch | Bedingung (kein Status) | coeurl form |
| Steel Peak | Ausbau (Steel Peak Mastery) | the Forbidden Chakra |
| Steel Peak | Bedingung (kein Status) | combat and under the effect of five Chakra |
| Steeled Meditation | Ausbau (Steel Peak Mastery) | Forbidden Meditation |
| Steeled Meditation | Bedingung (kein Status) | less than five chakra are open |
| the Forbidden Chakra | Bedingung (kein Status) | combat and under the effect of five Chakra |
| Tornado Kick | braucht Lunar Nadi and Solar Nadi, as well as three Beast Chakra (Erzeuger nicht im Text) | Lunar Nadi and Solar Nadi, as well as three Beast Chakra |
| Tornado Kick | Ausbau (Tornado Kick Mastery) | Phantom Rush |
| True Strike | Ausbau (Beast Chakra Mastery) | Rising Raptor |
| True Strike | Bedingung (kein Status) | raptor form |
| Twin Snakes | Bedingung (kein Status) | raptor form |
| Wind's Reply | braucht Wind's Rumination | Eigenschaft Enhanced Riddle of Wind |

### Aus dem Code (RSR)

| Aktion | Beziehung | zu |
|---|---|---|
| Brotherhood | Regel prüft | Riddle of Fire |
| Celestial Revolution | Regel prüft | Riddle of Fire |
| Earth's Reply | StatusNeed EarthsRumination | Riddle of Earth |
| Elixir Burst | Regel prüft | Riddle of Fire |
| Elixir Field | Regel prüft | Riddle of Fire |
| Enlightened Meditation | Regel sperrt vorher | Perfect Balance |
| Fire's Reply | Regel prüft | Bootshine |
| Fire's Reply | Regel prüft | Dragon Kick |
| Fire's Reply | Regel prüft | Leaping Opo |
| Fire's Reply | StatusNeed FiresRumination | Riddle of Fire |
| Fire's Reply | Regel prüft | Six-sided Star |
| Fire's Reply | Regel prüft | Wind's Reply |
| Flint Strike | Regel prüft | Riddle of Fire |
| Forbidden Meditation | Regel sperrt vorher | Perfect Balance |
| Inspirited Meditation | Regel sperrt vorher | Perfect Balance |
| Perfect Balance | Regel prüft | Bootshine |
| Perfect Balance | Regel prüft | Brotherhood |
| Perfect Balance | Regel prüft | Dragon Kick |
| Perfect Balance | Regel prüft | Leaping Opo |
| Perfect Balance | Regel prüft | Riddle of Fire |
| Phantom Rush | Regel prüft | Riddle of Fire |
| Riddle of Fire | Regel prüft | Brotherhood |
| Riddle of Fire | Regel prüft | Perfect Balance |
| Rising Phoenix | Regel prüft | Riddle of Fire |
| Six-sided Star | Regel prüft | Fire's Reply |
| Six-sided Star | Regel prüft | Wind's Reply |
| Steel Peak | Regel prüft | Brotherhood |
| Steel Peak | Regel prüft | the Forbidden Chakra |
| Steeled Meditation | Regel prüft | Forbidden Meditation |
| Steeled Meditation | Regel sperrt vorher | Perfect Balance |
| the Forbidden Chakra | Regel prüft | Brotherhood |
| Tornado Kick | Regel prüft | Riddle of Fire |
| Wind's Reply | Regel prüft | Fire's Reply |
| Wind's Reply | StatusNeed WindsRumination | Riddle of Wind |
| Wind's Reply | Regel prüft | Six-sided Star |

## Wechselwirkungen und Zeit

Aus den Wirktexten; Art je Aktion: Abwehr (bewertet in `DefensiveValues` oder Wirktext), Heilung, Angriff, sonstige. Bewertung im Konzept 14.

### Abwehr, Angriff und Heilung beenden oder sperren einander

keine

### Verlängerung, Aufbau, Umschalten

- Demolish: 2 Stapel Coeurl's Fury
- Perfect Balance: 3 Stapel Perfect Balance

### Ressourcen: wer erzeugt, wer verbraucht

keine

### Kandidaten für Selbsterhaltung

keine im Wirktext

### Fenster, deren Verbraucher an Bedingungen hängt

Jeder Aufruf der Aktion trägt eine eigene Bedingung; hält sie an, verfällt das Fenster (Konzept 14, „Werden die Fenster genutzt"). Kandidaten, von Hand bewertet.

- Fire's Reply: 2 Aufruf(e), mit Rückfall vor Ablauf
- Four-point Fury: 2 Aufruf(e), **ohne Rückfall vor Ablauf**
- Leaping Opo: 1 Aufruf(e), **ohne Rückfall vor Ablauf**
- Pouncing Coeurl: 1 Aufruf(e), **ohne Rückfall vor Ablauf**
- Rising Raptor: 1 Aufruf(e), **ohne Rückfall vor Ablauf**
- Rockbreaker: 2 Aufruf(e), **ohne Rückfall vor Ablauf**
- Wind's Reply: 2 Aufruf(e), mit Rückfall vor Ablauf

### Unvollständige Beschreibungen

Der Wirktext lässt Werte aus, die eine Eigenschaft oder die Stufe setzt (Potenz, Dauer): Bootshine (1), Demolish (1), Dragon Kick (1), Feint (1), Phantom Rush (1), Six-sided Star (1), Snap Punch (1), True Strike (1), Twin Snakes (1), the Forbidden Chakra (1)

## Nicht in der Matrix: Limit Breaks

Ohne Eintrag in `ActionId.resx` und ohne Wirktext; RSR wirkt den Limit Break der vollen Leiste nur ohne anderen Spieler in der Gruppe, über die Stufe, die das Spiel nennt, nicht über die Aktion je Job (Konzept 03, „Limit Break allein“). `BladedancePvE`, `BraverPvE`, `FinalHeavenPvE`

## Nicht direkt genutzt

Maschinelle Liste; die Bewertung je Eintrag steht im Konzept.

- Masterful Blitz (`MasterfulBlitzPvE`, Weaponskill): nur gelesen — Behälter: der Knopf wird zu anderen Aktionen
