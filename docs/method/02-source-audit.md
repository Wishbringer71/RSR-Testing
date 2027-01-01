# 02 · Prüfung des eigenen Quellcodes

Sein Auftrag vom 12.11.2026: „den eigenen quellcodes des Plugins vollständig prüfen, inwieweit darin probleme
existieren … alles in kompletten loops". Dieses Dokument hält fest, wie geprüft wurde und was geprüft ist – damit der
Stand eine Kontextkomprimierung übersteht und „vollständig" messbar bleibt. Zwei Prüfungen sind abgeschlossen, die vom
12.11.2026 (A728) und die vom 24.12.2026 (A1553); offen ist nur, was als Eintrag im `TODO.md` steht.

## Umfang

Der Quelltext unter `RotationSolver/`, `RotationSolver.GameData/` und `RotationSolver.SourceGenerators/`. Am 12.11.2026: 407 Dateien,
161.370 Zeilen, davon 53.526 Zeilen, die der Fork gegenüber `upstream/main` hinzugefügt hat (`git diff --numstat upstream/main...HEAD`).
Am 24.12.2026 (bfad2f868): 754 C#-Dateien im ganzen Baum mit 215.703 Zeilen, 597 davon mit zusammen 98.599 Zeilen des Forks. Nicht im Umfang: ECommons, RebornMaterial, Dalamud, die erzeugten
`*.g.cs`.

## Vorige Prüfungen

- Tiefenprüfung vom 29.09.2026 (A220 bis A224: Abwehr, Heiler, Tanks, Schadensausteiler, Infrastruktur), Stand
  ad73a6a5c. Bis zum 12.11.2026 kamen danach 906 Commits; fast der ganze Fork-Code im Umfang ist jünger (Beastmaster und Crucible,
  Tankbuster-Tabelle, Tankwechsel, Schlaf, DoT, Bewegungssperre, Tötungsregeln).
- Je Vorhaben die Loops im Archiv; sie prüfen eine Regel, nicht die Datei.

## Verfahren

Zwei Arten von Durchgang, weil sie Verschiedenes finden:

1. **Mechanisch, über jede Datei.** Ein Werkzeug liest alles; die Deckung ist 100 %, die Tiefe gering. Es findet
   Formfehler: tote Bedingungen, verschluckte Ausnahmen, vergessene Freigaben, in der eigenen Aufzählung geänderte
   Sammlungen.
2. **Lesend, Datei für Datei, gegen Fehlerklassen.** Findet, was kein Werkzeug sieht: eine Regel, die im Kampf das
   Falsche tut. Reihenfolge nach Risiko – zuerst der Code des Forks, darin zuerst der jüngste und der, der im Kampf
   entscheidet. Der Code von Upstream wird gelesen, wo Fork-Code auf ihm ruht.

Jeder Befund wird am Artefakt belegt, kommt als eigener Eintrag ins `TODO.md` (oder wird im selben Zug im Loop
behoben) und ins Archiv. Ein Durchgang ohne Befund steht mit Datum und Commit in den Tabellen unter „Stand“.

### Fehlerklassen für den lesenden Durchgang

Aus den Befunden der bisherigen Loops; jede mit dem Fall, an dem sie auffiel.

| # | Klasse | Frage an die Stelle | Fall |
|---|---|---|---|
| F1 | Messgröße hängt an dem, was die Regel steuert | Würde der gelernte Wert anders, wenn die Regel anders entschiede? | A709: Nettoverlust samt Heilgegenständen gelernt, die Regel spart sie ein |
| F2 | Messgröße hängt an Rolle oder Dauer statt am Gemessenen | Ist die Bezugsgröße (Zeit, Anzahl) für alle Vergleichsobjekte dieselbe? | A711: Schaden je Sekunde zwischen erstem und letztem Treffer |
| F3 | Regel hält ohne Ende | Welcher Zustand macht die Bedingung dauerhaft wahr – ein Wert 0, ein Fenster, das nie passt? | A708: Ruffenster ohne rollenden GCD, unter Tempo |
| F4 | Zustand wird nicht zurückgesetzt oder nicht nachgeführt | Was steht in dem Feld nach Gebietswechsel, neuem Lauf, Jobwechsel, frühem Rücksprung? | A696: Hörner im Crucible nicht gelesen |
| F5 | Einheiten gemischt | Anteil gegen LP, mit gegen ohne Ausrüstung, Sekunden gegen GCDs | A706: Senke des Bretts gegen Summe des Wegs |
| F6 | Erkennung ohne Reichweite oder Lage | Trifft das Erkannte den, für den gehandelt wird? | A701: Rückstoß in einer Linie, in der er nicht stand |
| F7 | Text und Code weichen ab | Tut der Code, was Einstellungstext, Kommentar oder Konzept sagen? | A712: Auffüllen gegen einen stehenden Bonus |
| F8 | Schlüssel und Kodierungen | Können zwei Bedeutungen denselben Schlüssel treffen; passt der Wertebereich? | A710: Kampfzeilen neben Brettzeilen in einer Datei |
| F9 | Gelernte Höchstwerte altern nicht | Was geschieht, wenn die Wirklichkeit leichter wird? | behoben A729 (Crucible), A732 (Trefferserien) |
| F10 | Nebenläufigkeit | Wird eine Sammlung vom Spiel-Thread und von einem Pool-Thread berührt, ohne Sperre? | A224 |
| F11 | Reihenfolge der Zweige | Verdrängt ein früher Zweig einen späteren, der wichtiger ist; läuft ein Pfad nie? | A693: Swiftcast hinter einem anderen oGCD |
| F12 | Annahme über das Spiel ohne Beleg | Welche Spielmechanik setzt die Stelle voraus, und wo ist sie belegt? | A707/C183 |
| F13 | Warten auf etwas, das nie kommt | Was geschieht, wenn die Aktion, auf die gewartet wird, abgewählt, noch nicht gelernt oder an eine Option gebunden ist? | A1540: ohne Kunai's Bane fiel Dream Within a Dream nie; A1539 |
| F14 | Zu früh gelesen | Hat der Client den Wert schon geändert, wenn die Stelle ihn liest – LP, Barriere, Restzeit, Todeskennzeichen? | A1551: Barriere gelesen, bevor sie gefallen war; A1537, A1542 |
| F15 | Behebung nur an einem Teil der Klasse | Welche anderen Jobs, Stufen und Leser tragen dasselbe Muster? | A1540: dieselbe Klasse war nur für fünf Jobs behoben |

## Stand

### Prüfung vom 24.12.2026 (bfad2f868)

| Durchgang | Umfang | Ergebnis |
|---|---|---|
| Mechanisch: Compiler mit allen Analysen, leere `catch`, Division durch `MaxHp`, Sammlung in der eigenen Aufzählung geändert, Zugriffe aus fremden Threads | 754 von 754 C#-Dateien | kein Defekt; gelesen CA1508 (23), CA1823, CA2000 (2), CA1851 (5), CA1304, CA1305, CA1310, CA1311; zehn `catch` ohne Anweisung: vier nennen ihren Grund, die übrigen betreffen Anzeige, Statistik, ein Prüfwerkzeug und die Verbindungslinien zwischen Figuren – dort gilt bei einem Lesefehler „keine Linie“, und `ExceptionTrace` meldet ihn |
| Lesend: `Engine/Helpers` | 136 von 136 Dateien | Befunde behoben (A1537, A1542, A1543, A1547, A1548) |
| Lesend: Zustand, `Watcher`, Eingriffe in den Client, Taktgeber, Befehle, Schnittstellen, Wurzel | 77 von 77 Dateien, Upstreams Teile nur, wo Fork-Code auf ihnen ruht | Befunde behoben (A1541, A1548, A1550) |
| Lesend: Aktionen, Rotationsbasis, Inhaltsrotationen, Blaumagier | jede Datei mit Fork-Zeilen | Befunde behoben (A1541, A1544 bis A1546) |
| Lesend: Beastmaster | 29 von 29 Dateien | Befunde behoben (A1535, A1536) |
| Lesend: Jobrotationen, Konfiguration, Oberfläche, Spieldaten, Generatoren | 230 von 230 Dateien mit Fork-Zeilen; die Übersetzungstexte in `FirstStartTutorialWindow.cs` nur überflogen | Befunde behoben (A1538 bis A1540, A1549) |

Nicht gelesen: Dateien, die der Fork nicht ändert und auf denen keine seiner Regeln ruht, und der Inhalt fremder Rotationen. Der lesende Durchgang ist die Arbeit
eines LLM; jeden Befund belegt der Code, „ohne Befund“ belegt nur, dass keiner gesehen wurde.

**Code-Review vom 24.12.2026 (428d32f3a gegen 30947fd06):** 470 von 470 geänderten C#-Dateien, jeder Hunk gelesen, in sechs Teilen von je einem
unabhängigen Prüfer (LLM); jeder Befund danach am Code geprüft, die zutreffenden behoben (A1554 bis A1564). Die umgebende Funktion las nicht jeder Prüfer überall;
Sprachdateien und zwei Dateien mit reinen Einstellungsattributen prüfte nur ein Skript. Die Korrekturen selbst sah kein zweiter Prüfer.

**Code-Review vom 01.01.2027 (b249b1cc4 gegen 894d8b17f):** 188 von 188 geänderten C#-Dateien, jeder Hunk gelesen, von der Sitzung, die den Code
geschrieben hat; ein Befund: Eine schadlose Landung, deren Folgetreffer den Kampf beendet, wurde mit 0 % gelernt, behoben (A1772). Ein unabhängiger
Prüfer sah diesen Umfang nicht.

### Prüfung vom 31.12.2026 und 01.01.2027 (A1825 bis A1876)

Code gegen die Konzepte, von unabhängigen Lesern (LLM) in Runden; jeder Befund danach am Code geprüft, die zutreffenden behoben.

| Durchgang | Umfang | Ergebnis |
|---|---|---|
| Runde 1: Zustand, Aktionen, `Watcher`, Updater, Schnittstellen | 125 von 125 Dateien mit Fork-Zeilen | Befunde behoben (A1825 bis A1844) |
| Runde 1: Hilfsregeln | 147 von 147 Dateien mit Fork-Zeilen; zwei Dateien bis auf ein Stück, das Runde 2 las | ebenso |
| Runde 1: Rotationsbasis, Tanks, Heiler | 112 von 113 Dateien | ebenso |
| Runde 1: Schadensjobs, Inhalte, Blaumagier | 130 von 130 Dateien; 26 PvP-Dateien und fünf weitere nur an den Fork-Zeilen | ebenso |
| Runde 1: Beastmaster und Crucible | 43 von 43 Dateien ganz | ebenso |
| Gegenlesen der Behebungen aus Runde 1 | 39 von 39 Dateien | ein Befund, Zeilenenden (A1845) |
| Runde 2: Zustand und Hilfsregeln | 101 von 259 Dateien mit Fork-Zeilen ganz, 14 zum Teil, die übrigen nur an Mustertreffern | Befunde behoben (A1846 bis A1862) |
| Runde 2: Rotationsbasis, Tanks, Heiler | 113 von 113 Dateien ganz | ebenso |
| Runde 2: Schadensjobs, Inhalte | jede gepflegte Rotation samt Teildateien ganz; sieben Basisklassen ganz, sechs zum Teil | ebenso |
| Runde 2: Beastmaster, Blaumagier, Crucible | 46 von 50 und 13 von 14 Dateien ganz, der Rest zum Teil | ebenso |
| Runde 3: Zustand, Aktionen, Updater, Hilfsregeln | 274 von 274 Dateien; Fork-Dateien ganz, Upstreams Dateien an den Fork-Zeilen | kein Befund hoher oder mittlerer Schwere; geringe behoben (A1867 bis A1870) |
| Runde 3: Behebungen aus Runde 2 | 76 von 76 Dateien, jeder Hunk | ein Befund hoher Schwere (A1863), vier geringe (A1864 bis A1866) |
| Mechanisch: alle Zugriffe auf englische Blätter; alle Leser der Zielliste | jeder Treffer der Textsuche außerhalb fremder Rotationen | behoben (A1869, A1871) |
| Runde 4: Behebungen aus Runde 3 | 26 von 26 Dateien, 67 von 67 Hunks | ein Befund mittlerer Schwere (A1872), zwei geringe und ein Verdacht behoben oder begründet (A1873 bis A1875) |
| Runde 5: Behebungen aus Runde 4 | 6 von 6 Dateien, 7 von 7 Hunks | kein Befund hoher oder mittlerer Schwere; ein geringer behoben (A1876) |

Nicht gelesen: fremde Rotationen und Dateien ohne Fork-Zeilen; die Behebung A1876 sah kein zweiter Leser.

### Mechanische Durchgänge vom 12.11.2026 (alle Dateien)

| Durchgang | Werkzeug | Stand | Ergebnis |
|---|---|---|---|
| Compiler mit allen Analysen (`AnalysisMode=All`) | `dotnet build`, 12.11.2026, 3b49604d8 | durch | rund 1.500 Meldungen, fast alle Stil und Benennung. Geprüft: tote Bedingungen (CA1508, 21 Stellen: Schutzabfragen, die der Compiler für überflüssig hält; zwei auffällige am Code gelesen, ohne Wirkung), Freigaben (CA2000, 9: geteilte Texturen von Dalamud, kein Besitz), ungenutzte Felder (CA1823: `MarkingHelper._lock`, drei in Churin-Rotationen), kulturabhängiges Parsen (keines). Kein Defekt. |
| Verschluckte Ausnahmen | Musterdurchgang, 12.11.2026 | durch | 12 leere `catch`, zwei auf Fork-Zeilen (`TankbusterForecast`, `BestiaryTrace`), beide mit Grund im Kommentar. Kein Defekt. |
| Division durch `MaxHp` ohne Schutz | Musterdurchgang, 12.11.2026 | durch | 6 Stellen, drei auf Fork-Zeilen; alle mit Schutz weiter oben oder nur in Texten. Kein Defekt. |
| Sammlung in der eigenen Aufzählung geändert | Musterdurchgang, 12.11.2026 | durch | 1 Treffer, falsch positiv (Kopie). |
| Ereignis abonniert, nie abbestellt | Musterdurchgang, 12.11.2026 | durch | kein Treffer. |

Dazu laufen vor jedem Push die Prüfschritte der CI im Pre-Push-Gate (`run_ci_checks.py` über `pre_push_gate.py`),
darunter Struktur, Basisaufrufe, gelernte Dateien (geschrieben, gelesen, angezeigt), Blattsprache, feste Werte,
Konzeptverweise.

### Lesender Durchgang vom 12.11.2026 (Fork-Code nach Bereich)

Abgeschlossen am 12.11.2026 (A728): jeder Bereich gelesen, die Befunde unter „Befunde“; offen bleiben nur die als TODO
geführten.

Zeilen: gesamt / vom Fork hinzugefügt (12.11.2026). Stand: offen, in Arbeit, gelesen (Datum, Commit). Die Bereiche
heißen nach dem Baum vom 12.11.2026. Seit Upstream c170c9cd5 (17.11.2026) liegt `Basic` unter `RotationSolver/`:
Aktionen, Daten, Helfer und `DataCenter` unter `Engine/`, die Konfiguration unter `Configuration/`, die
Rotationsbasis unter `Rotations/Core/` und den Jobordnern; die Rotationen aus `RebornRotations` und `ExtraRotations`
(`Churin*`, `Beiruta*`, `RabbsBLM`) stehen in den Jobordnern unter `Rotations/<Rolle>/<Job>/`, die begrenzten Jobs unter
`Rotations/Limited/`, die Inhaltsrotationen unter `Rotations/Duties/`.

| Bereich | Dateien | Zeilen | Fork | Stand |
|---|---|---|---|---|
| `Basic/Helpers` | 51 | 22.094 | 15.663 | gelesen (12.11.2026): die Fork-Dateien ganz (A713 bis A726); in `StatusHelper`, `ObjectHelper`, `TargetFilter` die seit der Tiefenprüfung vom 29.09. neuen Abschnitte (ohne Befund; „Interrupt enemy casts" heißt im Code `InterruptibleMoreCheck` – aus bedeutet richtig „nicht unterbrechen") |
| `Basic/Rotations` | 53 | 39.201 | 14.541 | gelesen (12.11.2026): alle Fork-Zeilen – die Beastmaster- und Crucible-Dateien (A714 bis A721), die Rotationsbasis `CustomRotation_*` (Tankbuster, Abwehr-Zurückhalten, OtherInfo, Fähigkeit, GCD, Limit Break, Gegenstände, Aufruf, Grundinfos), die Job-Grundlagen (Beschwörer, Blaumagier samt Carnivale-Set, Maschinist, Ninja, Tänzer, Weißmagier, Weiser, Mönch, Schwarzmagier) und `DeepDungeonRotation`; ohne weiteren Befund (`HostileOutputPercent` nimmt bei Addle den physischen Anteil – gewollt, der Strom eines Packs sind Auto-Angriffe) |
| `Basic` (DataCenter u. a.) | 4 | 5.763 | 3.447 | gelesen (12.11.2026): alle 1.902 Fork-Zeilen von `DataCenter.cs` ohne Kommentare (ohne Befund; `ClosingSpeed` ergäbe bei zwei Lesungen im selben Bild null, wird aber je Bild einmal gelesen; die Beschreibung von `BMRIsMoving` auf BossModReborns Bedeutung gebracht), `Service.cs` |
| `Basic/Configuration` | 24 | 6.357 | 3.309 | gelesen (12.11.2026, ohne Befund): `OtherConfiguration` (Laden, Zusammenführen, Sicherung), `OtherConfiguration.Revision` (Schichten; dazu das CI-Modell `revision_harness`), `LearnedLocks`, die Lesungsklassen; in `Configs.cs` die Voreinstellungen der neuen Schalter (aus ab Werk nur „Hold HP and MP potions for the tincture“ – seine Regel –, „Show Diagnostics Window“, „No fall damage“ – A276); die Texte gegen den Code prüfen die CI-Schritte und je Regel ihr Loop |
| `RebornRotations/Limited Jobs` | 2 | 4.131 | 2.814 | `BST_Reborn.cs` gelesen (12.11.2026, 6ae686837; die Schleifen über `AllHostileTargets` ohne Nullprüfung sind kein Defekt, die Liste trägt konstruktionsbedingt keine leeren Einträge), `BLU_Reborn.cs` gelesen (12.11.2026, ohne Befund); dazu `Duty/DeepDungeonDefault`, `PhantomDefault`, `MonsterHunterDefault` |
| `Basic/Actions` | 18 | 6.939 | 1.945 | gelesen (12.11.2026, ohne Befund): die Fork-Zeilen von `ActionTargetInfo` (bis Zeile 430 der kommentarlosen Fassung von 683; Rest Heilzielwahl gesondert gelesen), `ActionBasicInfo`, `BaseAction`, `HpPotionItem`, `BaseItem`, `PhoenixDownItem`; `IBaseAction`, `ActionSetting` sind Deklarationen |
| `Updaters` | 16 | 5.186 | 1.801 | gelesen (12.11.2026): die Fork-Abschnitte von `TargetUpdater` (A727), `StateUpdater`, `CancelCastUpdater`, `BossModUpdater`, `MajorUpdater`, dazu `NoFallDamageUpdater` (A276, seine Entscheidung), `UpdateCost`, `BlueMageSetTrace` (Spur) |
| Wurzel (`Watcher`, Plugin) | 3 | 2.212 | 1.468 | gelesen (12.11.2026): `Watcher.cs` (7dc3f8237; A722, A723, A724), `RotationSolverPlugin.cs` (Fenster, Sicherung der Konfiguration beim Versionswechsel; ohne Befund) |
| `Basic/Data` | 40 | 3.912 | 1.176 | gelesen (12.11.2026, ohne Befund): die vier Dateien mit Fork-Zeilen; `DefensiveValues.g.cs` ist erzeugt und außerhalb des Umfangs |
| `RebornRotations/Healer` | 4 | 3.959 | 1.161 | gelesen (12.11.2026, ohne Befund) |
| `RebornRotations/Tank` | 4 | 2.880 | 1.111 | gelesen (12.11.2026, ohne Befund) |
| `RebornRotations/Magical` | 5 | 3.899 | 1.032 | gelesen (12.11.2026, ohne Befund) |
| `UI/MainWindow` | 20 | 6.448 | 1.024 | gelesen (12.11.2026, ohne Befund) auf zustandsändernde Wege und Threads: die Lerntabellen-Ansicht liest nur, Knöpfe gehen über die `Request*`-Aufrufe der Rotationen; das Layout prüft `window_layout_model.py` |
| `UI/ExtraWindows` | 18 | 5.894 | 663 | gelesen wie `UI/MainWindow` (12.11.2026, ohne Befund) |
| `Helpers` | 4 | 544 | 447 | gelesen (12.11.2026, ohne Befund): `NoCastingStatusHelper`, `CrucibleWindowTrace`, `BestiaryTrace` (meldet alle Hörer und den Hook beim Entladen ab) |
| `RebornRotations/Melee` | 6 | 4.560 | 447 | gelesen (12.11.2026, ohne Befund; dazu die Fork-Zeilen von `Ranged/MCH`, `BRD`, `DNC`) |
| übrige (je unter 300 Fork-Zeilen) | 138 | 37.391 | 1.477 | gelesen (12.11.2026, ohne Befund): `Commands/RSCommands_Actions` (Reraise-Schutz, Abschalten beim Tod), die IPC-Abonnenten, `RSCommands_BasicInfo`, die Generator-Änderungen; in `ExtraRotations` nur die zentral bedingten Zeilen (die übrigen Rotationen bearbeitet der Fork nur, wo sie mit seinen Änderungen verträglich sind; CLAUDE.md, „Nutzungsprofil“) |

### Befunde

| Befund | Klasse | Wo | Stand |
|---|---|---|---|
| Hornwahl-Messung belohnt kurze Einsätze | F2 | `CrucibleBoard.LearnFamiliarDps` | behoben, A711 |
| Wegtest lernt mit den Mitteln, die er einspart | F1, F5 | `CrucibleBoard.LearnNetAndDip`, `CarriesToFinal` | behoben, A709 |
| Auffüllen gegen einen stehenden Gegenstandsbonus | F7 | `BeastmasterCrucibleItems.SpareHeal` | behoben, A712 |
| Reserve misst mit dem größten Verlust des Bretts | F2 | `BST_Reborn.HeldForFinal`, `ShortForFinal` | behoben, A710 |
| Gelernte Lasten sinken nicht | F9 | `CrucibleBoard.Learn*` | behoben, A729 |
| Zufallsfeld wird Kampf: die Brettposition blieb auf dem vorigen Feld; an drei Gabelungen mit Schatz auf beiden Seiten stand sie auf dem falschen Abzweig | F4 | `CrucibleRoute.NoteBattle`, `NoteSpace` | behoben, A715 (Modell `crucible_route_model.py`) |
| Zwei Maße für dieselbe Frage „tragen die LP den Weg": K15 misst Nettoverlust und Senke (A709), die Wegempfehlung zählte den Bruttoschaden und nur den Stand nach dem Endkampf | F5 | `FollowCrucibleRoute.Apply`, `IsSafe` | behoben, A721; Rast, Laden und überzählige Heilung bleiben beim Brutto (dosieren Mittel, A709) |
| Modell zu A709 zog die eigene Heilung mit der Meldung ab: Senken der Kämpfe mit Heiltrank zu tief, Zahlen in Konzept, Archiv und Release-Text falsch (der Code maß richtig) | F1 | `netdip.py` (Notizordner) | berichtigt, A721, C186 |
| Heiler-Kriterium der Wegempfehlung und von „keine Rast nötig" unerfüllbar, sobald ein Einsatz mehr kostet, als der kleinste Endkampf-Heiler LP hat (Lauf 3, 15:31:20; 522 gegen Puk 521) | F3 | `FollowCrucibleRoute.IsSafe`, `NeedsNoRestOrFeed` | behoben, A716 |
| LP der Endkampf-Heiler aus dem Teamfenster gelesen, das einen Kampf nachhängt (A585) | F4 | `FinalHealerShare`, `ReadFeedContext` | behoben, A716 |
| Reraise „ging ohne Sturz", weil er das Brett verließ: danach ein Reraiser nur noch gegen einen Boss, die ganze Sitzung; derselbe Weg über „Turn off when you die" | F4 | `BeastmasterRotation.FollowReraise` | behoben, A714 |
| Am Ende des Endkampfs ersetzte das Bestien-Ausdauermittel die Heilung für den Begleiter und ging auf ihn | F11 | `UseCrucibleItems` | behoben, A717 |
| Elemente eines Begleiters einmal je Sitzung gemerkt | F4 | `BeastmasterRotation.ElementsOf(FamiliarProfile)` | behoben, A718 |
| Tötungsstapel einer Gegenstandstötung: Stapel im Bild des Falls gelesen, die Gewährung kann schon darin stehen | F12 | `CrucibleBoard.FollowKillStacks` | behoben, A719 |
| Gemeldete eigene Heilung blieb ohne Ablauf vorgemerkt und nahm später fremde Heilung mit | F4 | `CrucibleBoard.FollowPlayerHp` | behoben, A720 |
| Treffer der Begleiter über Sitzungen summiert, gegen die Erwartung von heute gehalten | F9 | `CrucibleBoard.LearnFamiliarHits` | behoben, A729 |
| Last je Kampf im Crucible zählte nur Treffer, nicht die Ticks von Schaden über Zeit (Elitekampf Brett 1: rund die Hälfte fehlte) | F2 | `Watcher.ActorControlDetour`, `CrucibleBoard.RecordTaken` | behoben, A722 |
| Gefahr je Sekunde eines Gegners ohne seinen Schaden über Zeit, entgegen Konzept 03, „Zielart ohne Tank und Heiler“ | F7 | `EnemyDanger`, `Watcher` | behoben, A723 |
| „Gegner läuft zu einem anderen Gegner" traf jeden, der auf den Spieler am Hauptgegner zulief; Ziel verlangte Anvisierbarkeit; Verschwinden am Kampfende als Ankunft gelernt (vier Fehlauslösungen von Zähnefletschen am 11.11.) | F6, F7, F12, F2 | `Approach`, `BST_Reborn` K9 | behoben, A724 (Modell `approach_model.py`) |
| „Die Sperre hält BossMods KI nicht" galt nach einer Messung für die ganze Sitzung, gemessen an `Movement.IsMoving`, das auch zurückgehaltene Zauber meldet; ein Rückstoß im Kanal zählte als Schritt der KI | F12, F4 | `MovementLock.Note` | behoben, A725 |
| „Im Rückstand" bei Figuren, die nur Heilung besiegt: die Rate ohne die schon Vollgeheilten – Nichtheiler sprangen ein, sobald die erste Figur fertig war | F7 | `HealToDefeat.UpdateDeadline` | behoben, A726 |
| Gelernte Trefferserien wachsen nur: nach einer kürzeren Serie gelten bis zum Ende der Glockendauer Auslösungen als ausstehend | F9 | `HitSeries` | behoben, A732 |
| Schadensrate der Gruppe nur aufgezeichnet, solange anvisierbare Gegner da sind: in einer Phase ohne sie sah die vorausschauende Heilung niemanden fallen | F6 | `TargetUpdater.UpdateTimeToKill` | behoben, A727 |
| Fehlgeschlagene Wirktext-Auswertung für die Sitzung gemerkt; Steinnamen je Frame aus den Blättern; verrutschte Methodenbeschreibung | F4, – | `ActionTooltip.Text`, `DeepDungeonStones`, `TankbusterHelp` | behoben, A726 |
