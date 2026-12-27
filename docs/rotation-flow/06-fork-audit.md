# 06 · Was dieser Fork gegenüber dem Original ändert — vollständig, mit Beleg

**Leitfrage:** Worin wich der Fork im ersten Durchgang von Upstream ab?

Dieses Dokument existiert, weil der Autor des Originals die Änderungen als
„Trial & Error ohne Verständnis der Codebasis, über 4000 Zeilen die nichts
richtig machen" bezeichnet hat. Es beantwortet das nachprüfbar: jede
Abweichung, ihr Zweck, und wo sie sich als falsch erwiesen hat, was daraus
geworden ist.

Stand: Upstream `f5c8432`, Fork-Seite `f107eda9e` (Prüfung vom 05.09.2026). Die Zahlen in §1 gelten für
`git diff f5c8432 f107eda9e` (nachgemessen 18.12.2026: 4474 eingefügte Zeilen, davon 1094 C# in 43 Dateien, 106
entfernte C#-Zeilen). Die danach am selben Tag abgearbeiteten Punkte der zweiten Tabelle in §6 reichen bis `e6731011f`.
`git diff upstream/main` zeigt heute einen anderen, späteren Abstand. Spätere Stände tragen ein eigenes Datum: die
Pull-Barriere des Weisen (§2.1), Wirktexte und Statusblätter (§2.1, §2.2, §6, gelesen 17.12.2026), die Abwehr der Damage
Dealer und die Dauer der Abwehr-Debuffs (§4) und die Prüfschritte der CI (§7).

**Dieses Dokument beschreibt den ersten Durchgang; berichtigt werden nur Tatsachen des Spiels, mit Datum.** Seine Zahlen
— 4474 Zeilen Diff, rund 500 Anweisungen über 43 Dateien — gelten für `f5c8432` und für keinen späteren Stand; der
Gegenstand ist die damalige Prüfung, nicht der heutige Abstand. **Der aktuelle Abstand zum Original steht in
`docs/fork-changes-in-play.md`,** gegliedert nach dem, was im Kampf geschieht. Was hier steht, bleibt gültig als
Nachweis dessen, was damals geprüft und was daraufhin zurückgebaut wurde.

---

## 1 · Der Umfang, richtig gezählt

| | |
|---|---|
| hinzugefügte Zeilen gegen `f5c8432` | 4474 |
| davon **Markdown** (`TODO.md`, `AUDIT_LOG.md`, `docs/`) | **3112** — wird nicht ausgeliefert |
| davon CI (Prüfskript + Workflow-Job) | 268 — läuft nicht im Spiel |
| davon **C#** | **1094**, 43 Dateien (dazu 106 entfernte C#-Zeilen, nicht in der Summe) |
| von den 1094 C#-Zeilen leer / Klammern / Kommentar | 156 / 234 / 201 |
| **tatsächliche Anweisungen** | **503**, rund 500 |

Die Zahl „über 4000" stimmt für den Rohdiff. Für Produktivcode stimmt sie
nicht: das sind rund 500 Anweisungen über 43 Dateien, im Schnitt zwölf pro
Datei. (Stand nach dem zweiten Durchgang, §6; davor ~470 — der Zuwachs sind
im Wesentlichen die vervollständigte Schild-Statusliste und die
Reprisal-Statusprüfung.)

---

## 2 · Was sich als falsch erwiesen hat

Diese vier Punkte waren echte Fehler. Sie sind entfernt oder
zurückgebaut — nicht verteidigt.

### 2.1 SGE-Sustain stand vor jedem Schaden und ohne MP-Reserve

Der damalige eigene Zweig legte Eukrasian Diagnosis auf den Tank, sobald `WillStatusEndGCD` den Status als abgelaufen
meldete. `EukrasianDiagnosisPvE.Setting.TargetStatusProvide` ist `[EukrasianDiagnosis, Galvanize]` — der
**Schildstatus selbst** und der des Gelehrten (`SageRotation.ModifyEukrasianDiagnosisPvE`); Eukrasian Prognosis
stapelt laut Wirktext ebenfalls nicht mit der Barriere („Effect cannot be stacked with Eukrasian Prognosis or
scholar's Galvanize“, xivapi Action 24291, gelesen 17.12.2026) und fehlte in der Liste. Ein Schild wird durch Schaden
aufgebraucht: Im Wall-to-Wall, wofür die Funktion geschrieben war, platzt die Barriere in Sekunden, und jede
Erneuerung kostet Eukrasia (1 s) und Eukrasian Diagnosis (1,5 s), zusammen 2,5 s, so lange wie ein GCD (beide setzen
die Wiederverwendung aller Waffenfertigkeiten und Zauber; Job-Guide, 17.12.2026), statt Phlegma oder Dosis. Der Fehler war die Stellung und der Preis des Zweigs: Er stand in
`GeneralGCD` **vor** Phlegma und allem Schaden, gab MP ohne Reserve für die eigene Wiederbelebung aus und lief ohne
Auftrag. **Feature entfernt.**

Die Erneuerung bei Verbrauch selbst ist kein Defekt. Die Pull-Barriere des Weisen kam auf seine Vorgabe zurück (A184,
A251): Sie erneuert bei Ablauf wie bei Verbrauch, solange der Tank eine Gruppe anläuft oder bindet, und gibt nie das MP
der eigenen Wiederbelebung aus; ihr geltender Stand steht in Konzept 01, „SGE“, und Konzept 02,
„Pflege auf dem Tank im Pull“. WHMs Regen und ASTs Aspected Benefic sind HoTs und ticken ihre Dauer ab; sie lösen die
Erneuerung nur bei Ablauf aus.

### 2.2 Weakness-Schwellenfaktor heilte praktisch immer

Weakness senkt Stärke, Geschick, Intelligenz und Willenskraft um 25 %, Brink of Death um 50 % (xivapi Status 43
und 44, gelesen 17.12.2026); empfangene Heilung ändern beide nicht. Der Fork nahm trotzdem an, Weakness halbiere die
empfangene Heilung, und multiplizierte die Heilschwelle Geschwächter mit 1,5. Mit den Standardwerten
(`_healthSingleAbility = 0.7`, `_healthSingleSpell = 0.65`, `Configs`) wurde die Fähigkeitsschwelle 1,05, auf 1,0
geklemmt – ein geschwächter Spieler galt für Fähigkeiten bei **jeder** HP unter voll als heilbedürftig –, die
Zauberschwelle 0,975; das galt nach jeder Wiederbelebung, solange Weakness oder Brink of Death lag.

Die Prämisse war falsch, der Faktor ohne Grund: Er brachte Überheilung und verdrängte Schaden des Heilers. Ein
geschwächter Heiler heilt schwächer, und darauf reagieren die bestehenden Schwellen von selbst, weil die HP langsamer
steigen. **Entfernt, samt der nur dafür angelegten `IsWeakened`-Helfer.**

### 2.3 WHM-DoT-Guard prüfte das Ziel des vorigen Casts

`BaseAction.Target` ist eine schlichte Auto-Property, die **ausschließlich in
`CanUse`** zugewiesen wird (`BaseAction.cs:335`). Der Guard las
`DiaPvE.Target.Target` **vor** dem ersten `CanUse` des Frames und prüfte damit
das Ziel des letzten erfolgreichen Casts und schützte so nichts von dem, was er sollte. Seine Absicht war, dass
ein DoT des Heilers einem Gegner, der schon einen anderen angreift, keinen Grund gibt, zum Heiler zu wechseln; ob das
im Spiel geschieht, hat diese Prüfung nicht beantwortet. **Auf Upstream-Form zurückgebaut.**

### 2.4 Ein Upstream-Feature war gelöscht

Upstreams WHM castet zwischen 5 s und 3 s auf dem Countdown einen Pre-Pull-Regen
**und Divine Benison** auf den Tank. Der Fork hatte das entfernt, mit der
Begründung, Dungeons hätten keinen Countdown. Den Countdown kann jede Gruppe in jedem Inhalt setzen; in Dungeons
wird meist ohne ihn gepullt, in Prüfungen und Raids regelmäßig mit ihm, und wo er läuft, tut der Zweig genau das
Richtige. Ohne Countdown deckt der GeneralGCD-Filler den Pull ab; beides ergänzt sich.
**Wiederhergestellt, `CountDownAction` ist wieder deckungsgleich.**

### 2.5 Nebenbefunde derselben Art

- Ein `[WSH 16/18]`-Marker im Fenstertitel täuschte eine Versionierung vor und
  wurde nie aktualisiert. Entfernt; `RotationSolverPlugin.cs` ist wieder
  identisch mit Upstream.
- Der Befehlspfad (`IBaseAction.ForceEnable = true`) hatte
  `skipStatusProvideCheck: true` verloren. Das ist Upstreams bewusste
  Entscheidung für eine **ausdrücklich befohlene** Aktion. Zurückgenommen —
  zunächst nur im oGCD-Pfad; der GCD-Zwilling folgte im zweiten Durchgang
  (§6).
- Zwei Kommentare behaupteten Entfernungen (SGE-, AST-Countdown), die es nie
  gab. Entfernt.
- Zwei erfundene Konstanten ersetzt: der Co-Tank-Notfallwert durch
  `Service.Config.HealthForDyingTanks`, das der Nutzer ohnehin einstellt; die
  unerklärte 1-Yalm-Zugabe auf die Gap-Closer-Reichweite ersatzlos.

---

## 3 · Was Fehlerbehebungen **in** Upstream-Code sind

Diese Änderungen beheben Fehler, die im Original stehen. Sie sind der Grund,
warum dieser Fork überhaupt existiert.

| Datei | Fehler im Original | Wirkung |
|---|---|---|
| `ActionTargetInfo.GetCanTargets`, Guard `IsRestrictedDOT` | `continue` in einer inneren `for`-Schleife statt in der äußeren `foreach` — der Block war wirkungslos | Ziele auf der Restricted-DoT-Sperrliste wurden nicht übersprungen. Die **korrekte** Fassung desselben Guards steht in `GetCanAffects` derselben Datei |
| `DataCenter.AverageTTK` | Fallback `0f`, wenn noch kein Ziel eine Schätzung hat | Jeder TTK-Verbraucher las „Kampf endet sofort" und blockierte u. a. Auto-Heilung am Anfang jedes Pulls, bis das erste Ziel eine Schätzung hatte (Dauer unbelegt) |
| 9 × `base.X`-Aufrufe | Overrides riefen eine **andere** Basismethode (z. B. `DefenseSingleGCD` → `base.DefenseAreaGCD`) | Dispatch-Kette lief still an falscher Stelle weiter. Kompiliert, im Diff unsichtbar |
| `RDM_Reborn` Impact | `!ImpactPvE.EnoughLevel && ImpactPvE.CanUse` | Bedingung nie wahr, Zweig tot |
| `BLM_Default` Thunder | Refresh-Gate listete `HighThunder_3872` nicht | Ab Sync 92 wurde ein frischer AoE-DoT bei jedem Cast abgeschnitten |
| `MoveBackAbility` | Methode im `if`-Kopf **und** im Rumpf aufgerufen | Doppelaufruf, falsche Reihenfolge gegenüber der Duty-Rotation |
| `MyInterruptAbility` / `AntiKnockback` | Rollen-Default lief **vor** dem Job-Override | RPR/VPR gaben Leg Sweep bzw. Arm's Length wegen ihres Combo-Gates ab, der Default nahm sie ungegatet trotzdem |
| `PhantomDefault` | Occult Ether/Potion mit `out _` statt `out act` | Aktion wurde erkannt, aber nie zurückgegeben |
| 4 × `BMR*Within` | prüften `Service.Config.UseBmrTimeline` nicht | Reagierten, obwohl der Nutzer die BMR-Zeitleiste abgeschaltet hatte |
| `StateUpdater.CanUseHealAction` | Das TTK-Gate `AutoHealTimeToKill` (8 s) griff für Heiler ohne Ausnahme bei Gefahr | Sobald der Mittelwert der Gegner-TTK in einem Pack unter 8 s fiel, gingen **alle** Heil-Flags aus — der gemeldete WHM-Ausfall: Tank unter 20 %, kein Heilversuch, Holy statt Cure. Heute gilt das Gate für jede Rolle, wie der Text der Option sagt, und weicht, sobald ein Mitglied in Gefährdungsklasse 1 steht oder ein angekündigter Treffer eines dorthin brächte (Konzept 18, „Heilung“) |
| Reprisal (`CustomRotation_Actions`) | Kein `TargetStatusProvide`, anders als Addle/Feint | Zwei Tanks legten Reprisal übereinander; der zweite verschenkte 60 s Cooldown |
| `CalculateDamageFactor` | `foreach` über die Party ohne Rumpf (seit 0246bea5) | Toter Code; `partyStatuses` wird darunter lazy gefüllt |
| `DataCenter._lastHp` | Nie beschrieben | Der Abgleich „Heilung ist im echten HP-Wert angekommen" konnte nie zutreffen |
| `ChurinDRK` Oblation | Der Guard aus 7b8a2f5 fehlte in der Extra-Rotation | Beide Ladungen konnten auf dasselbe Ziel gehen |
| PLD/WAR Reprisal | Nur in `DefenseSingleAbility`; WARs eigene `RotationDesc` versprach es für Area | Raidwides ohne Reprisal, anders als bei DRK/GNB |
| MCH/BRD Second Wind, MNK `HealSingleAbility`, DNC `DefenseSingleAbility` | Rollenaktionen deklariert, nie genutzt | Kein Selbstheil bzw. keine Antwort auf einen Buster |
| `ActionTargetInfo.GetCanTargets` | „Only attack targets on screen" galt auch für Heilziele | Mit eingeschalteter Option war ein Mitspieler hinter der Kamera nicht heilbar |

Drei dieser Klassen sind zusätzlich per CI ausgeschlossen, damit sie nicht
wiederkehren (`.github/scripts/check_base_calls.py`): falsches `base.`-Ziel,
widersprüchliches Level-Prädikat, und wirkungslose Guard-Schleife (auch
`foreach` und klammerloses `continue`). Der Wächter läuft in unter zehn
Sekunden und ist gegen den jeweils behobenen Fall validiert — er meldet ihn
vor dem Fix und schweigt danach; die `foreach`-Erweiterung fand sofort den
Fall in `CalculateDamageFactor`.

---

## 4 · Was Erweiterungen sind, und woran sie hängen

Alle Erweiterungen bauen auf **vorhandenen** Strukturen auf statt neue
einzuziehen: keine neue Vererbungsebene, keine neuen Dispatch-Slots, keine
Änderung an generierten Artefakten.

| Erweiterung | Umfang | Aufhängung |
|---|---|---|
| `BMRShouldRefreshBefore` — Status vor einem vorhergesagten Ereignis erneuern | 1 Helfer, 13 Aufrufstellen | Alle 13 Horizonte gegen die Wirkdauer aus den Spieldaten geprüft, kein einziger Abweichler (A5) |
| `ShouldSustainMitigationDebuff` — Addle/Feint/Reprisal aufrechterhalten | 1 Helfer statt 25 Kopien der Bedingung | die Dauer je Debuff aus dem Spiel (`MitigationDebuffDurationOf` über `DefensiveValues.DurationOf`: Merkmal, darunter der Wirktext auf der synchronisierten Stufe; A338) |
| `TankApproachingMobGroup` — Tank-Sustain im Wall-to-Wall | 1 Helfer, 2 Heiler | Im Spiel vom Nutzer verifiziert; Schwellen als Job-Config, nicht fest verdrahtet |
| Schild auf Effective-HP anrechnen | 2 Properties in `StateUpdater` | Nur wenn ein Grund für erwarteten Schaden vorliegt, sonst zählt ein frischer Schild ewig |
| DPS-Selbstschutz (Second Wind / Bloodbath) | je 3–4 Zeilen bei 10 Jobs | Füllt `HealSingleAbility`, die dort leer war |
| Reaktive Antwort auf einen Buster, der auf einen DPS zielt | je 4 Zeilen bei 12 Jobs | `DefenseSingle` wird für DPS nur bei einem tatsächlich auf sie gerichteten Cast gesetzt; die Antwort ist die reaktive Zeile, die derselbe Job schon für Raidwides hat (Feint · Addle · Troubadour · Tactician · Shield Samba, SAM zusätzlich Third Eye). Preis: Feint und Addle (90 s, xivapi Action 7549 und 7560) und die Gruppenabwehr fehlen danach dem nächsten Raidwide, und die eigene Abwehr der übrigen Damage Dealer – Arcane Crest, Shade Shift, Riddle of Earth, Manaward, Radiant Aegis, Tempera Coat – nutzte die Zeile nicht; wie die Abwehr heute zwischen Einzeltreffer und Raidwide abwägt, steht in Konzept 08, „Die Sonderregeln je Job“ |
| Bewegungsslots GNB · WHM · BRD · SAM | je 8 Zeilen | Laufen nur unter `AutoStatus.MoveForward`/`MoveBack`, können die Schadensrotation nicht erreichen |
| `SwiftRaisePending` | 1 Property je Heiler | Ersetzt 13 wortgleiche Kopien derselben Bedingung |
| Lange `GeneralGCD`-Ketten in benannte Stufen (BLU · PhantomDefault · PCT · SAM · SMN) | 208 eingefügte, 5 gelöschte, **0 verschobene** Zeilen | Nur Methodengrenzen eingefügt, `GeneralGCD` wird zum `\|\|`-Dispatcher wie in `ChurinDRK`; Reihenfolge und Verhalten unverändert, MCH wegen eines Abbruch-`return base` in der Kette bewusst ausgelassen |

---

## 5 · Was offen bleibt

Für den hier geprüften Diff nichts: Die WHM-Ursache (`CanUseHealAction`, §3) ist über die gesamte Kette vom Heil-Flag
bis zur Zielwahl im Code belegt (A7, Registerzeile „#54 WHM heilt nicht“); ein Spieltest steht der Fork-Seite nicht zur
Verfügung und ist nicht Bedingung. Versionierung: Release `7.5.5.41+wsh1` auf `ba269301`, Schema `<upstream>+wsh<n>`.

Offene Arbeit aus **späteren** Durchgängen führt `TODO.md`, nicht dieses Dokument. Die 73 Commits ohne Merges und 5
Merge-Commits vom 11. und 12.09.2026 liegen nach diesem Durchgang; nachgeprüft am 13.09. und 14.10.2026 in zehn
Gegenstandsketten, ihre Befunde stehen in den Konzepten ihrer Gegenstände.

---

## 6 · Der gesamte Diff, Hunk für Hunk gegengelesen

Über die Abschnitte 2 bis 4 hinaus wurde der komplette Diff mit anderen Mustern geprüft: Mehrspieler-Interaktion (zwei
Tanks, zwei Melees, zwei Caster in einer Gruppe), Randbedingungen (Null-Ziel, Unverwundbarkeit, Level-Sync), Duplikate,
tote Symbole, Diff-Rauschen. Ergebnis: zwölf Commits — vier Verhaltensfehler und eine Lücke im Fork-Code, ein Verhaltensfehler im Upstream-Code, toter
Code je einmal in Fork und Upstream, der Rest Hygiene.

| Commit | Fund | Art |
|---|---|---|
| `5bb4d39f` | Der Gegnerzahl-Zweig des Sustain-Helfers ignorierte den Zielstatus; mit `skipStatusProvideCheck` überschrieb der zweite Tank/Melee/Caster den laufenden Reprisal/Feint/Addle | Fehler, Fork |
| `f107eda9` | Reprisal hatte kein `TargetStatusProvide`, die reaktive Zeile feuerte trotz Co-Tank-Reprisal. Das Statusblatt führt drei Status „Reprisal“ (753, 1193, 2101; xivapi, 17.12.2026); die Aktion setzt 1193 (BossModReborn `e12406745`, `ClassShared.cs`: „applied by Reprisal to target“, Werkzeugquelle), die Herkunft von 753 und 2101 ist unbelegt. Geprüft wurden 753 und 1193 | Fehler, Upstream |
| `451d9e90` | Der Co-Tank-Provoke zog den Boss von einem Tank unter Superbolide / Living Dead / Holmgang; Hallowed Ground (Paladin) nennt der Fund nicht | Fehler, Fork |
| `5b778336` | Der GCD-Befehlspfad hatte `skipStatusProvideCheck` weiter verloren; nur der oGCD-Zwilling war zurückgesetzt | Fehler, Fork |
| `28c0e1fc` | NIN fehlte das `HasHostileCountAoeMitigation`-Flag, das alle anderen Sustain-Jobs setzen | Fehler, Fork |
| `990daaeb` | `ShieldStatus` kannte weder Divine Benison noch The Blackest Night — die Schild-Anrechnung war für die häufigsten Tank-Schilde blind | Lücke, Fork |
| `c1d0ba45` | `foreach` in `CalculateDamageFactor` ohne jede Wirkung (seit 0246bea5) | toter Code, Upstream |
| `2df7dc4e` | `TargetType.SafeDotTarget` ohne Aufrufer | toter Code, Fork |
| `bd65f0d4` | UTF-8-BOM in elf Dateien, die Upstream ohne BOM führt | Rauschen |
| `3b5e50d5`, `bfc52584` | doppelter Slot-Konflikt-Block (MCH), dreifach ausgeschriebene BMR-Bedingung, Einzeiler-Wrapper | Duplikate |
| `ff0d8d43` | Prüfskript: `foreach`, klammerloses `continue`, Expression-Bodied-Overrides | CI |

Ein weiterer Durchgang mit denselben Mustern über den bereinigten Diff fand
nichts mehr: jedes neu deklarierte Symbol wird referenziert, jede der 38
`skipStatusProvideCheck: true`-Stellen steht hinter einer statusprüfenden
Bedingung, jede Spiegel-Behauptung in einem Kommentar wurde gegen den
referenzierten Code geprüft.

Danach wurden die offenen Punkte aus `TODO.md` mit demselben Loop
abgearbeitet (Herleitungen in `AUDIT_LOG.md`):

| Commit | Punkt | Ergebnis |
|---|---|---|
| `c6a0a40c` | WHM heilte nicht (Nutzer-Meldung) | Ursache: TTK-Heil-Gate galt auch für Heiler, §3. Kette im Code geprüft, keine offene Spielbestätigung (C6) |
| `a2a3ec35` | `_lastHp` | toter Abgleich entfernt |
| `52a0817d` | ChurinDRK Oblation | Upstream-Guard nachgezogen |
| `00bc9c6f` | Reprisal-Platzierung PLD/WAR | in `DefenseAreaAbility` wie DRK/GNB |
| `4b3c9412` | Buster auf einen DPS; Rollen-Lücken MCH/BRD/MNK/DNC | reaktive Zeile je Job, Second Wind, `HealSingleAbility`, `DefenseSingleAbility` |
| `f90c7bf7` | SAM Yaten ungenutzt | `MoveBackAbility` |
| — | WHM-Schwelle 0,3, AST-Schwelle 0,4 | kein Fehler: Regen geht reaktiv nur über der Schwelle (reiner HoT), Aspected Benefic nur darunter (Sofortheilung und HoT); die Sustain-Grenze liegt bei beiden lückenlos darüber |
| — | DRG-Trait-Gates | kein Fehler: die Gates schützen die Einstellung je Aktion (heutiger Stand: Konzept 04, „C1 · DRG-Trait-Paare — der Fund, der die Vereinfachung blockiert“) |
| — | PLD-Invuln-Ort | kein Fehler: durch Cover begründet |
| — | „ungenutzte“ Aktionen | Shade Shift, Shukuchi, Horoscope waren falsch gelistet (Basisteile nicht durchsucht); Tsubame, Tridisaster, Play, Emergency Tactics (37037) sind über Umwandlung oder Zweit-Id genutzt; Meditate, Flamethrower, Six-sided Star, Overdrives, Liturgy, Dissolve Union sind Funktionen ohne Auslöser, kein Fehler (heutiger Stand: Konzept 14, „Antwort“ und „Die übrigen Kandidaten, bewertet“) |
| `4889395f`, `157a9ad3`, `e6428c19`, `e07ceb4b`, `672e92ee` | A4a — `GeneralGCD` von BLU · PhantomDefault · PCT · SAM · SMN in benannte Stufen | nur Methodengrenzen eingefügt (§4) |
| `d045e47f5` | Sichtfeld-Filter galt für Heilziele | `IsTargetFriendly \|\| TargetOnScreen` |

---

## 7 · Wie man das nachprüft

```
git remote add upstream https://github.com/FFXIV-CombatReborn/RotationSolverReborn.git
git fetch upstream
git diff f5c8432 f107eda9e -- '*.cs'     # der damals geprüfte Produktivcode-Unterschied
python3 .github/scripts/check_base_calls.py
```

Der Build läuft in der CI dieses Forks gegen dieselbe Dalamud-Version wie im Original: die aktuelle Veröffentlichung aus
`dalamud-distrib/latest.zip` (`.github/workflows/build.yaml`). Der Workflow hat seit diesem Durchgang weitere
Prüfschritte bekommen; die Liste steht in der Datei selbst. Den heutigen Abstand zum Original führt
`docs/fork-changes-in-play.md`.

