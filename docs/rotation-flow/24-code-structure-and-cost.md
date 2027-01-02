# 24 · Code: Struktur und Rechenkosten

**Leitfrage:** Wo kann der Code modularer, allgemeiner, sparsamer an Rechenzeit und Speicher und robuster gegen eigene
Fehler werden, ohne dass sich im Kampf etwas verschlechtert – woran wird das gemessen, und was halten und kosten die
Prüfmittel des Repositorys (Build, Abhängigkeiten, CI, Sitzungsbrief, Prüferrunden)?

Sein Auftrag (13.11.2026): „im vollen kritischen loop prüfen, wie man den code weiter optimieren kann, ohne seinen
funktionsumfang zu verschlechtern: opjectorientiert, modular, rednundanten code, allgemeine funktionen mit mehr
austauschbaren parametern, weniger ressourcenverbrauch (cpu, speicher), du hast u.a. die berechnung schon auf ein bild
reduziert. wo ist sowas variabel möglich? recherchiere nach programmierrichtlinien und standards zur codeoptimierung.
dann erstelle ein umfassendes konzept. audit, codereview, fehlerbeseitigung". Die Laufzeitregeln des Frames stehen in
Konzept 03, „Was ein Frame kostet"; dieses Konzept trägt Maßstab, Messung und die Entscheidungen zur Struktur, dazu die
Fehlertoleranz des Codes, seine Kommentare und die Prüfmittel des Repositorys, weil kein anderes Konzept sie trägt.

## Maßstab

- **ISO/IEC 25010** (Produktqualität): *Leistungseffizienz* mit Zeitverhalten, Ressourcennutzung (CPU, Speicher) und
  Kapazität; *Wartbarkeit* mit Modularität, Wiederverwendbarkeit, Analysierbarkeit, Änderbarkeit und Testbarkeit. Der
  Auftrag nennt genau diese: „modular", „allgemeine Funktionen" (Wiederverwendbarkeit), „redundanter Code"
  (Änderbarkeit), „CPU, Speicher" (Ressourcennutzung). Quelle: Sekundärliteratur zur Norm (SonarSource, TMAP); der
  Normtext selbst liegt nicht vor.
- **Microsoft, .NET** (Learn, „Reduce memory allocations using new C# features",
  „Writing Large, Responsive .NET Framework Apps", „Code quality rules"): Leistungsarbeit nur auf *heißen Pfaden*, die
  oft laufen; vorher eine Basislinie messen, nach jeder Änderung erneut. Allokationen kosten Speicherbereinigung; LINQ,
  Boxing über Schnittstellen und Abschlüsse sind ihre häufigsten unsichtbaren Quellen. Die Analyzer der Kategorien
  Performance (CA18xx) und Maintainability (CA15xx) prüfen das mechanisch.
- **Framework Design Guidelines** (Microsoft, nach Cwalina/Abrams): Werttyp statt Referenztyp nur für kleine,
  unveränderliche Daten; die öffentliche Schnittstelle einer Bibliothek ist ein Vertrag.
- **Refactoring** (Fowler): die Gerüche *Duplicated Code*, *Large Class*, *Long Method*; die Behandlungen *Extract
  Function*, *Parameterize Function* (eine Funktion mit austauschbarem Parameter statt mehrerer Kopien), *Move
  Function*.
- **Spielschleife:** Dalamuds `Framework.Update` läuft im Spielthread, jeden Frame; bei 60 Bildern je Sekunde bleiben
  16,7 ms für Spiel und alle Plugins. Spiel-Engines empfehlen null Allokationen je Frame im Dauerbetrieb (Unity,
  „Garbage collection best practices"; Werkzeugquelle, nicht für Dalamud geschrieben).
- **Grenzen dieses Repositorys:** LINQ ist gesperrt (`BannedSymbols.txt`); keine festen Werte (`code.md`); öffentliche
  Signaturen in `RotationSolver.Engine`, `RotationSolver.Configuration` und den Basisklassen der Rotationen (bis
  Upstream c170c9cd5 `RotationSolver.Basic`) sind Vertrag mit Autoren abgeleiteter Rotationen; jede Fork-Zeile in einer
  Datei von Upstream ist Merge-Logistik (Skill `upstream-sync`); der Funktionsumfang bleibt (sein Auftrag). Knuths Satz
  von der verfrühten Optimierung gilt hier als Messgebot: Ohne Messung, welcher Teil trägt, wird nicht umgebaut (A310).

## Anforderungen und tragende Annahmen

Die Regeln dieses Konzepts mit ihrer Herkunft, ihrem prüfbaren Kriterium und dem Weg, auf dem ein Lauf oder eine Prüfung
sie bestätigt oder widerlegt. Ins Spielgeschehen greifen drei ein: der Aufschub des Baus der Rotationen (bis zu einem
GCD keine Aktion, auch keine Heilung), die Fangstellen der Hooks (ohne sie endet das Spiel) und die Grenze der
Startwerte (ohne sie fällt RSR nach dem Laden ganz aus). „Unbelegt“ heißt: Das Konzept nennt keinen Messweg.

| Nr. | Vorgabe | prüfbares Kriterium | Konzeptstelle | Beleg | Messweg |
|---|---|---|---|---|---|
| K1 | Sein Auftrag (13.11.2026): optimieren, „ohne seinen funktionsumfang zu verschlechtern“ | Ein Umbau ändert im Kampf keine gewählte Aktion und kein Ziel; umgebaut wird nur, was je Frame im Kampf läuft oder messbar trägt | „Maßstab“; „Ein Ergebnis gilt, bis sich seine Grundlage ändert“; „Entscheiden erst, wenn gedrückt werden kann“ | A310, A739, A767 | Kostenzeile je Schritt nach jedem Kampf |
| K2 | Sein Auftrag (13.11.2026): optimieren, „ohne seinen funktionsumfang zu verschlechtern“, weniger Rechenzeit | Kein Durchlauf des ersten Kampfes nach dem Laden erreicht ein Bild bei 60 Bildern (16,7 ms) | „Der erste Pull: Übersetzung beim ersten Aufruf“ | A739, A765 | Kostenzeile mit Übersetzungszeit, Zeile „warm-up“ |
| K3 | Sein Auftrag (13.11.2026): optimieren, „ohne seinen funktionsumfang zu verschlechtern“, weniger Rechenzeit | Der erste Bau der Rotationen eines Jobs hält das Bild nicht an; im Kampf wartet er höchstens einen GCD | „Der erste Aufbau der Rotationen eines Jobs“ | A1071 | Zeile „rotations of … built on the game thread“; Vorhersage „rotation-build-compiled-ahead“ |
| K4 | Sein Auftrag (13.11.2026): optimieren, „ohne seinen funktionsumfang zu verschlechtern“: allgemeine Funktionen mit austauschbaren Parametern, kein redundanter Code | Eine Suche, Schleife oder Abfrage steht einmal, die abweichende Bedingung ist ihr Parameter; keine Statusliste über Dalamuds `StatusList` in Fork-Zeilen; keine getauschte Einstellung | „Eine Suche, austauschbare Bedingungen“ | A739, A825, A971 | `check_status_list.py`, `check_setting_swap.py`; Klonsuche bei jedem Audit |
| K5 | Sein Auftrag (13.11.2026): optimieren, „ohne seinen funktionsumfang zu verschlechtern“: modular; dazu die Merge-Logistik (Skill `upstream-sync`) | Ein ganzer Fork-Member einer Klasse von Upstream steht in einer Teildatei, außer den Arten unter *Was in Upstreams Datei bleibt*; kein Startwert liest vor seiner Belegung; kein Zeilenende weicht von Upstream ab | „Fork-Code in eigenen Teildateien“ | A740, A825, A878, A882, A891, A1845 | `check_fork_placement.py`; CS8600 bis CS8604 als Fehler im Build der CI |
| K6 | Sein Auftrag (14.11.2026): „es darf nicht sein, dass der part nun jedes mal crashed“ | Kein Fehler in RSR beendet das Spiel: Ein Detour führt außer dem Originalaufruf alles im try aus; eine Schleife über die Objekttabelle liest Cast-Daten nur hinter `HasNativeState` | „Fehlertoleranz: Code, den das Spiel aufruft“ | A793, A794, A1028 | `check_hook_guards.py`, `check_object_table_casts.py`; Vorhersage „hook-no-fault“ |
| K7 | Seine Vorgabe (14.11.2026): „ursachenforschung muss dennoch sein“ | Jede .NET-Ausnahme in RSRs Code steht beim ersten Mal je Ausnahmetyp, Stelle und Sitzung in `DefenseTrace.log` | „Fehlertoleranz: Code, den das Spiel aufruft“, *Ursachen, nicht nur Symptome* | A798, A987 | Vorhersage „exception-none“ |
| K8 | Seine Vorgabe (11.12.2026): Kommentare „zum verständnis des codes“ | Kein Kommentar und kein Docstring schreibt eine Regel einer Person zu | „Kommentare: Wirkung statt Zuschreibung“ | A1051, A1076 | `check_code_comments.py` |
| K9 | Sein Hinweis (17.11.2026): der robuste allgemeine Teil der Bibliotheken ist zu bevorzugen | Status liest der Fork nur über `StatusHelper`; ein neuer Zugriff auf Spieldaten nimmt zuerst Dalamud oder ECommons | „Spieldaten lesen: gemeinsame Bibliothek oder direkt“ | Dalamud 43b3411, ClientStructs 76f44d77 | `check_status_list.py` |
| K10 | Seine Vorgabe (15.12.2026): „updates kommen nicht ohne grund“ | Jede Abhängigkeit mit Fassung steht auf der neuesten stabilen; Generator und Compiler auf derselben Roslyn-Fassung; ein Generator, der nicht lädt, hält den Build an | „Ein Source Generator, der nicht läuft“; „Abhängigkeiten auf dem neuesten Stand“ | A1073 | `check_package_updates.py` im Pre-Push-Gate; CS8032, CS8784, CS8785, CS9057 als Fehler |
| K11 | Skill `upstream-sync`, Schritt 5 | Jede Referenz von ECommons, RebornMaterial und RSR auf Dalamud löst gegen die laufende Dalamud-Verteilung auf | „Referenzen fertig gebauter Bibliotheken gegen Dalamud“ | A972 | `refscan` mit Selbsttest, nach jedem Build im Pre-Push-Gate und in `build.yaml` |
| K12 | Seine Vorgabe (19.11.2026): CI-Minuten senken | Ein Push startet keinen Lauf auf GitHub; ein Lauf baut auf Linux, ein Modell läuft nur bei geändertem Code | „Kosten der CI“ | A895, A1056 | Dauer der Jobs je Lauf |
| K13 | Meine Ableitung aus einem Schaden an seinem lokalen Stand (29.11.2026) | Keine Prüfung, die das Gate startet, schreibt in das pushende Repository | „Pre-Push-Gate: keine Prüfung schreibt in das pushende Repository“ | A986 | `gitenv.py --self-test` |
| K14 | CLAUDE.md, „Zustand messen“ | Der Sitzungsbrief nennt jeden Remote-Branch, den `origin/main` ganz enthält, oder ausdrücklich keinen | „Zustand der Remote-Branches“ | A1082 | Selbsttest von `check_sync_state.py` |
| K15 | CLAUDE.md, „Prüfgrad“ | Eine Prüferrunde je Konzept und Anforderungen, gezählt nur für das ausdrücklich erklärte Konzept | „Zählung der Runden unabhängiger Prüfer“ | A815, A1084 | Selbsttest von `review_once.py` |
| K16 | Meine Ableitung aus K6 und K7 (seine Meldung vom 22.12.2026) | Ein verweigertes Schreiben einer Datei wirft nicht: Es wird wiederholt, die Fenster bleiben, das Entladen läuft zu Ende | „Schreiben von Dateien: verweigert ist kein Fehler“ | A1233 | Vorhersagen „save-refused-without-exception“, „save-refused-ends“ |
| K17 | Meine Ableitung aus Upstreams neuer Ablage (7.5.8.29) | Kein Start mit lauter Voreinstellungen, weil einer Einstellung der Bereich fehlt; keine Übernahme verliert einen Wert | „Schreiben von Dateien: verweigert ist kein Fehler“, „Jede Einstellung braucht einen Bereich“ | A1289 | `settingscheck` mit Selbsttest, in Gate und CI |
| K18 | Meine Ableitung: Das Testprogramm der gelernten Tabellen baute zweimal unbemerkt nicht (A878, A1289) | Was der Kampf lehrt, übersteht Speichern, Laden und Spielversionen, geprüft am Code jedes Pushs | Konzept 13, „Stufe 1: Speicher, Übernahme, Sicherung“ | A1289 | `revision_harness` im Gate |
| K19 | Seine Vorgabe (28.10., 17.11. und 23.12.2026) | Jede gemergte Upstream-Änderung ist danach bewertet, ob sie besser ist, welche Synergie sie bringt und was sie am Konzept verbessert | „Bewertung jeder Upstream-Änderung“ | A1290 | `check_upstream_reviews.py` mit Selbsttest, in Gate und CI |

**Tragende Annahmen**, je mit dem, was geschieht, wenn sie nicht stimmt, und dem Lauf, der sie prüft:
- *Dalamud fängt eine Ausnahme aus einem Detour nicht ab:* Der Detour wird direkt als Funktionszeiger aufgerufen; belegt
  durch den Absturz A793. Stimmt es nicht, kostet das try nur Code.
- *Die Ereignisquellen fangen je Abonnent ab* (`Framework.Update`, `AddonLifecycle`, ECommons' `ActionEffect`, IPC;
  Werkzeugquellen, „Fehlertoleranz: Code, den das Spiel aufruft“). Stimmt es nicht, beendet eine Ausnahme in einem
  Schritt von RSR das Spiel. Lauf: eine Zeile „exception:“ in einer Sitzung, die danach weiterläuft.
- *Die Startwerte über Teildateien laufen in der Reihenfolge, in der der Build die Dateien aufzählt, und die
  unterscheidet sich zwischen Windows und Linux* (gemessen 18.11.2026, `Configs.DutiesAndPvP.cs`). Stimmt es nicht,
  kostet das nichts: Kein Startwert hängt mehr an einer Reihenfolge der Dateien, der Compiler weist ihn ab (RS010,
  „Prüfungen der Struktur und Messung im Kampf“).
- *Die Ruckler am ersten Pull und beim ersten Aufbau der Rotationen sind überwiegend Übersetzung, nicht das erste Lesen
  der Blätter:* für den Pull im Spiel bestätigt (A765), für den Aufbau unbelegt (A1071). Stimmt es für den Aufbau nicht,
  bleibt das stehende Bild, und die Zeile „rotations of … built on the game thread“ zeigt wenig Übersetzung; dann folgt
  das Vorladen der Blätter. Lauf: diese Zeile; Vorhersage „rotation-build-compiled-ahead“.
- *Ein abgefangener Fehler in einem Detour lässt keinen halben Zustand zurück:* je Detour geprüft
  („Fehlertoleranz: Code, den das Spiel aufruft“, *Falsifikation*). Stimmt es für einen künftigen Detour nicht, läuft
  nach dem Fehler ein Teil der Regel weiter, etwa eine nicht zurückgestellte Blickrichtung. Lauf: unbelegt; die Prüfung
  je Detour ist Lesen, keine Messung.

## Ausgangsstand der Codebasis

Gemessen am 13.11.2026, vor dem Umbau. Diese Zahlen sind die Basislinie, an der die Regeln im Einzelnen gemessen sind;
die geltenden Stände stehen bei der Regel: Analyzer unter „Analyzer auf Fork-Zeilen“, Klone unter
„Eine Suche, austauschbare Bedingungen“, Fork-Zeilen unter „Fork-Code in eigenen Teildateien“.

**Laufzeit**, aus den Kostenzeilen seiner Protokolle (`DefenseTrace.log`, 759 Kämpfe vom 25.10. bis 12.11.2026):

| Größe | Wert |
|---|---|
| Mittel je Durchlauf, über alle Kämpfe gewichtet | 0,35 ms |
| Anteil an der Framezeit, Median der Kämpfe | 3,8 % |
| Mittel je Schritt (Gewichtung unbelegt; zusammen mehr als das Mittel je Durchlauf, also keine Teile davon) | Rotation 0,25 ms · Ziele 0,13 · Zustand 0,07 · übrige je unter 0,04 |
| Durchläufe über einem Frame (16,7 ms) | 10 verschiedene, 21 bis 64 ms |
| davon im ersten Kampf der Sitzung | 8; die anderen zwei im ersten Kampf auf einem neuen Pfad (vierter Kampf im Turm von Babil, 41. Kampf im Crucible) |
| davon mit Speicherbereinigung | keiner |
| langsamste Durchläufe mit Speicherbereinigung | 451 von 759, Median 3,9 ms, höchstens 15,1 ms |

Was das im Kampf heißt: Im Dauerbetrieb kostet RSR weniger als ein Zwanzigstel eines Frames bei 60 Bildern je Sekunde.
Die Speicherbereinigung läuft oft mit und bleibt bei 60 Bildern unter einem Frame (höchstens 15,1 ms); bei 120 Bildern
(8,3 ms je Bild) kostet der langsamste Durchlauf mit Bereinigung bis zu zwei Bilder, bei 144 (6,9 ms) bis zu drei.
Spürbar war ein einmaliger Ruckler: der erste Pull einer Sitzung – ein Durchlauf von bis zu 64 ms hielt das Bild für bis
zu vier Frames an (Thok ast Thok, 11.11.2026, 45 ms davon im Schritt der Rotation); behoben, im Spiel bestätigt am
13.11.2026 (A765; „Der erste Pull: Übersetzung beim ersten Aufruf“). Ein zweiter, der erste Aufbau der Rotationen eines
Jobs (rund 0,45 s nach dem Login, 1,1 s beim Laden im Kampf), ist erst am 15.12.2026 gemessen und steht nicht in der
Tabelle, weil ein Aufbau außerhalb des Kampfes keine Kostenzeile hat; Behebung unter
„Der erste Aufbau der Rotationen eines Jobs“.

**Statisch**, am Quelltext (Stand b0ab17a15):

- *Analyzer* (`AnalysisModePerformance` und `AnalysisModeMaintainability` auf `All`): 643 Befunde, 64 davon auf
  Fork-Zeilen. Inhaltlich zählen: CA1508 (Bedingung immer gleich, 3 Fork-Stellen), CA1822 (könnte statisch sein, 2),
  CA1875 (`Regex.Count`, 1), CA1852 (versiegeln, 10), CA1802 (Konstante statt `static readonly`, 27), CA1805 (unnötige
  Vorbelegung, 11), CA1819 (Eigenschaft gibt ein Feld zurück, 9). Auf Upstream-Zeilen 579, davon 75 in fremden
  Rotationen.
- *Doppelter Code* (jscpd 4.0.5, ab 70 Token, ohne `ExtraRotations`): 946 von 78.647 Zeilen, 1,2 %, in 45 Klonen; die
  meisten in Upstreams PvP-Rotationen und Konfigurationsklassen. Mit Fork-Zeilen: die Brettsuche in `CrucibleRoute`
  (fünf Fassungen derselben Breitensuche), zwei Schleifen in `RaiseProtection`, das Fensterverhalten von
  `DiagnosticsWindow` gegen zwei Fenster von Upstream, zwei Stellen in `PCT_Reborn`.
- *Fork-Zeilen in Dateien von Upstream:* `DataCenter.cs` 3.581 von 5.609 Zeilen, `ActionTargetInfo.cs` 1.142,
  `ObjectHelper.cs` 1.149, `CustomRotation_OtherInfo.cs` 1.191, `StatusHelper.cs` 1.156. Davon in ganzen Fork-Membern
  (Methode, Eigenschaft, Feld, die Upstream nicht kennt): 2.873, 164, 974, 1.070 und 931 Zeilen.
- *Speicher:* 40 statische Sammlungen mit einer Objekt-Id als Schlüssel; 36 räumen an Kampfende, beim Gebietswechsel
  oder über Verfall auf. Von den übrigen vier räumen drei auf anderem Weg (`LastStrikeByEnemy` in `TargetUpdater`,
  `_parriedTraced` über `RemoveWhere`, `_tankbusterHelpHeld`), eine gar nicht (`_lastHp`, Upstream); Einzelheiten unter
  „Speicher“.

## Die Regeln im Einzelnen

### Der erste Pull: Übersetzung beim ersten Aufruf

*Gebaut und im Spiel bestätigt:* RSR übersetzt beim Laden auf einem Hintergrundthread jede Methode des Kerns vor – alles
außer Oberfläche und Rotationen; eine Rotation ist, was `ICustomRotation` umsetzt, nicht ein Namensraum: Seit Upstreams
Umbau c170c9cd5 stehen in den Namensräumen der Jobs auch Hilfstypen wie `FamiliarProfile` und `CarnivalePick`, die sonst
erst im ersten Crucible- oder Carnivale-Kampf übersetzt würden (A878) –, und beim Wechsel der Rotation deren Klasse samt
Basisklassen; der Spielthread findet sie fertig vor. Im ersten Kampf danach kostete der teuerste Frame 8,8 und 6,8 ms
(25 ms Übersetzung über 800 und 3.000 Durchläufe verteilt), am 12.11.2026 mit einem Build ohne Vorübersetzen 27,2 ms
(13.11.2026, A765). Kein Frame des ersten Kampfes erreicht damit ein Bild bei 60 Bildern (16,7 ms); der teuerste lag
knapp über der Hälfte. Auf seinem Rechner übersetzte das Vorübersetzen 10.561 und 10.584 Methoden des Kerns in 13 bis
15 s im Hintergrund, die Rotation in 0,05 bis 0,5 s, keine abgelehnt; der Kampf begann jeweils Minuten danach. Die 13
bis 15 s statt der 0,5 s im Container sind seine Maschine unter dem laufenden Spiel.

*Befund, der den Bau auslöste:* .NET übersetzt eine Methode beim ersten Aufruf (JIT). Der erste Kampf ruft hunderte
Regeln zum ersten Mal, im Spielthread, und das Bild wartet. In den Kostenzeilen lagen acht der zehn Durchläufe über
einem Frame im ersten Kampf der Sitzung, die anderen zwei im ersten Kampf auf einem neuen Pfad, keiner mit
Speicherbereinigung („Ausgangsstand der Codebasis“). Das Muster ließ zwei Ursachen offen: Übersetzung oder ein Blatt des
Clients, das beim ersten Zugriff von der Platte geladen wird und ebenfalls nur einmal kostet. *Messmittel:* Die
Kostenzeile nennt je Kampf die Übersetzungszeit und die Zahl übersetzter Methoden im Spielthread, die Zeile des
langsamsten Durchlaufs dasselbe für ihn (`System.Runtime.JitInfo`, je Thread); die Zeile „warm-up“ nennt Zahl und Dauer
des Vorübersetzens.

*Optionen:* (0) nichts; (1) Vorübersetzen im Hintergrund; (2) ReadyToRun, also vorübersetzte Bibliotheken; (3) die
gestufte Übersetzung abschalten. *Abwägung im Kampf:* (0) lässt den Ruckler am Pull, der genau dann fällt, wenn der Tank
zieht und der erste GCD zählt. (2) scheidet aus, geprüft am 13.11.2026 (A748): Dalamud lädt jedes Plugin in einen
entladbaren AssemblyLoadContext und aus dem Speicher (`LocalPlugin.SetupLoaderConfig`: `IsUnloadable = true`,
`LoadInMemory = true`, `ManagedLoadContext.LoadAssemblyFromFilePath` dann über `LoadFromStream`; goatcorp/Dalamud
43b34118, 10.11.2026), und in einem entladbaren Kontext „ReadyToRun generated code will be ignored" (Microsoft Learn,
„How to use and debug assembly unloadability in .NET"). Damit fällt auch statisches PGO weg, das seine Profile über
ReadyToRun mitliefert. NativeAOT kennt keine nachgeladene verwaltete Bibliothek. Eine Ablage des Maschinencodes über
Starts hinweg, wie Python ihren Bytecode als `.pyc` ablegt, gibt es in .NET Core nicht – das Gegenstück zu `.pyc` ist
die IL der DLL, die der Build schon erzeugt; den Maschinencode legte nur `ngen.exe` des alten .NET Framework ab
(Baltes-Götz und Frischknecht, „Einführung in das Programmieren mit C# 14", Abschnitt 2.5). Die Optimierung zur Laufzeit
nach gemessenem Verhalten – das, was Visual Studio für C++ als profilgesteuerte Optimierung anbietet – macht .NET 10 von
selbst: Dynamisches PGO ist seit .NET 8 voreingestellt, und Dalamuds Laufzeitkonfiguration
(`Dalamud.runtimeconfig.json`) schaltet weder die gestufte Übersetzung noch PGO ab; es misst und übersetzt in jeder
Sitzung neu, im Hintergrund. (3) übersetzt jede Methode beim ersten Aufruf voll optimiert – teurer, der Ruckler würde
länger. *Gewählt:* (1). *Gemessen* an der gebauten Bibliothek (Testprogramm, das dieselbe Auswahl übersetzt, 13.11.2026,
Linux-Container): der Kern 6.959 Methoden in 0,5 s, keine abgelehnt; die Rotation des Weißmagiers mit Basisklassen 1.083
Methoden in 70 ms – im Mittel 0,07 ms je Methode; ein erster Pull, der einige hundert Regeln zum ersten Mal ruft, kommt
damit auf die gemessenen 20 bis 64 ms. *Preis:* einmalig eine halbe Sekunde eines Kerns beim Laden (bei ihm 13 bis 15 s)
und unter 0,1 s je Rotationswechsel, im Hintergrund mit niedriger Priorität; Speicher für Maschinencode, den der Kampf
sonst später anlegen würde, dazu der für Methoden, die nie laufen (nicht gemessen; bei einigen hundert Byte je Methode
wenige MB).

*Falsifikation.* Kein Defekt? Widerlegt: Ein Bild, das 64 ms stand, sah er am Pull; die Zeile belegte es achtmal. Option
falsch? Widerlegt: Mit dem Vorübersetzen fiel der teuerste Frame des ersten Kampfes unter ein halbes Bild; wäre der
Ruckler das Laden eines Blatts gewesen, wäre er geblieben. Ausgeliefert, und nichts ändert sich? Möglich bleibt es, wenn
ein Kampf vor dem Ende des Vorübersetzens beginnt oder ein Ruckler in Bibliotheken liegt, die RSR nicht übersetzt
(ECommons, Dalamud); beides zeigen die Zeilen „warm-up" und die JIT-Zahl des langsamsten Durchlaufs.

### Der erste Aufbau der Rotationen eines Jobs

*Befund* (15.12.2026, A1071): Nach jedem Login stand das Bild einmal fast eine halbe Sekunde – Dalamud meldet
`MajorUpdater::OnUpdate` mit 446,98 und 447,72 ms, je eine Meldung je Start, um 18:28:00 in Build 1e910399c und um
19:57:35 in 7.5.8.25, beide Male im Frame, in dem die Rotation des Jobs zum ersten Mal entstand. Das Vorübersetzen des
Kerns war Minuten vorher fertig. Lud das Plugin mitten im Kampf (18:52:19, Thok ast Thok), kostete der Schritt
„rotation load“ 821 ms und der Frame 1,1 s; die Übersetzung im Spielthread betrug über diesen Kampf 1,5 s für 1.628
Methoden. Über alle 32 Kämpfe mit Kostenzeile des Uploads blieb „rotation load“ sonst unter 12 ms. *Ursache:* Der
Spielthread baut beim ersten Wechsel auf einen Job jede Rotation dieses Jobs (`InitReferenceDict`), und `ChangeRotation`
liest ihre Optionen und Aktionen. Dabei läuft fast jede Methode der Basisklassen zum ersten Mal: Eigenschaften der
Aktionen, ihre `Modify`-Teile, die Optionen. Das Vorübersetzen schließt Rotationen samt Basisklassen aus dem Kern aus
und übersetzt die gewählte Rotation erst nach dem Aufbau. Gemessen an der gebauten Bibliothek (Testprogramm, Container,
15.12.2026): Die Konstruktoren der Weißmagier-Gruppe samt Basisklassen kosten 24 ms, die Basisklassen haben 1.017
Methoden. Auf seinem Rechner übersetzte das Vorübersetzen derselben Klassen nach dem Aufbau 1.151 Methoden in 329 ms.
Das passt zu den 447 ms; was davon Übersetzung ist und was das erste Lesen der Blätter, ist unbelegt.
*Im Kampf:* Ein stehendes Bild hält auch das Spiel des Spielers an. Er kann nicht ausweichen, während der Kampf auf dem
Server weiterläuft. Außerhalb des Kampfes sieht er nur einen Ruckler beim Betreten des Gebiets.
*Optionen:* (0) Nichts tun. (a) Nach dem Kern alle Rotationen aller Jobs vorübersetzen: gemessen 12.013 Methoden in 10
bis 11 s im Container, auf seinem Rechner nach dem Verhältnis beim Kern (13 bis 15 s gegen 0,5 s im Container) 26- bis
30-mal so lang [Schätzung: vier bis fünf Minuten Rechenzeit eines Kerns je Start], dazu der Speicher für Rotationen, die
er in dieser Sitzung nie spielt. (b) Die Gruppe des Jobs vorübersetzen, sobald der Spielthread sie bauen will, und den
Bau bis dahin aufschieben. Ohne Kampf wird nicht begrenzt. Im Kampf wartet der Bau höchstens einen GCD und läuft dann
ohne Aufschub. (c) Die Rotationen im Hintergrund bauen: Ihre Konstruktoren lesen Blätter und den Zustand des Spiels,
deshalb verworfen.
*Gewählt:* (b). Im Kampf ändert sich gegenüber (0): Die Rotation setzt ihre erste Aktion nach der Übersetzung der Gruppe
im Hintergrund statt nach einem stehenden Bild gleicher Größenordnung, und das Spiel läuft weiter. *Messung* (zwölf
Spuren vom 05. bis 22.12.2026, sein Rechner): Das Vorübersetzen der Gruppe dauerte in 60 Fällen 0,21 bis 2,18 s, im Median 0,48 s (Weißmagier höchstens 1,18 s,
Beastmaster als längste 2,18 s), der Bau danach 2 bis 62 ms, im Median 6 ms; jeder fand die Gruppe übersetzt, keiner lief im Kampf. Die Wartezeit liegt also in der Größe
des vermiedenen stehenden Bilds (0,45 bis 1,1 s), und die Frist von einem GCD (2,35 bis 2,5 s) griff nie. Sie ist nur die Grenze für den
Fall, dass das Vorübersetzen hängt oder ein langsamerer Rechner es dehnt, und so gewählt: Mehr als ein GCD-Platz geht
durch das Warten nie verloren. Sie läuft ab dem Beginn des Vorübersetzens, auch wenn der Kampf erst danach beginnt; das verkürzt das
Warten im Kampf. Verworfen: die Frist an die Dauer des letzten Baus im Spielthread zu binden – der dauert seit dem Vorübersetzen nur
noch Millisekunden, die Frist liefe sofort ab, und das stehende Bild käme zurück. Läuft die Frist ab, übersetzt der
Spielthread den Rest der Gruppe selbst. *Preis:* Nach dem Login und nach
jedem ersten Wechsel auf einen Job handelt die Rotation erst nach der Übersetzung der Gruppe (bei ihm 0,3 bis 0,5 s für
eine Rotation samt Basisklassen). Übersetzt werden dabei auch die nicht gewählten Rotationen der Gruppe; ihre
Konstruktoren und Aktionen laufen beim Bau ohnehin. Das Fenster „Rotation wechseln“ baut die Gruppe beim Öffnen weiter
sofort (`GetRotations`); es öffnet nur auf seinen Klick.
*Messmittel:* Die Zeile „rotations of … built on the game thread“ nennt je Bau die Dauer im Spielthread und die
Übersetzung darin, und ob die Gruppe vorübersetzt war.
*Falsifikation.* Kein Defekt? Ein Bild, das 0,45 s steht, meldet Dalamud als Ruckler, und im Kampf stand es 1,1 s.
Option falsch? Ist der Bau überwiegend das erste Lesen der Blätter, bleibt die Dauer hoch, und die Übersetzung in der
Zeile ist klein; dann ist der nächste Schritt, die Blätter vorzuladen. Ausgeliefert, und nichts ändert sich? Möglich,
wenn der Bau Methoden außerhalb der Gruppe zum ersten Mal ruft, etwa der Oberfläche oder fremder Bibliotheken. Die
Übersetzung in der Zeile zeigt das.
*Vorhersage:* `predictions/2026-12-15.json`, „rotation-build-compiled-ahead“.

### Ein Ergebnis gilt, bis sich seine Grundlage ändert

*Der Grundsatz* hinter „auf ein Bild reduziert": Eine Antwort wird so lange behalten, wie sich das nicht ändert, wovon
sie abhängt. Hängt sie am Zustand der Figuren, ist das der Frame: `DataCenter.Frame` zählt jeden Durchlauf von
`MajorUpdater.OnUpdate`, auch einen, den „Minimum update interval“ überspringt, und `FrameCached` ohne Zeitspanne
rechnet einmal je Frame. Eine Zeitspanne von 15 ms statt des Frames lieferte ab rund 66 Bildern je Sekunde eine Antwort
aus dem vorigen Bild. Upstreams eigene Zwischenspeicher mit 15 ms (`PartyHpStatsTtlMs`, `HealthRatioTtlMs`,
`TopPriorityTtlMs`, `MarkerCacheTtlMs`, `SipInRangeTtlMs`, `RefinedHpTtlMs`, `AverageTtkTtlMs`, dazu die Zeitstempel der
Buffliste in `CustomRotation.StatusList`, der Phantomstufen in `DutyRotation.RefreshPhantomLevels`, der
Bildschirmprüfung in `ActionTargetInfo.TargetOnScreen` und der Gruppen-Ids in `ObjectHelper.PartyEntityIds`) behalten
diese Spanne: Ihr Preis ist eine Antwort, die bei hoher Bildrate ein Bild alt sein kann, im Kampf gegen einen GCD von
2,5 s nicht zu sehen; jede Zeile in Upstreams Dateien wäre dagegen Merge-Logistik. Die Restzeit bis zum Tod eines
Gruppenmitglieds gilt bis zur nächsten Probe seiner HP (`ObjectHelper.ForgetTimeToKill`, Konzept 03, „Was ein Frame
kostet“). Hängt sie an einem Ereignis – ein betretenes Feld, ein Kampf, ein geladener Plan –, ist es die Fassung dieses
Zustands, und die Antwort gilt über viele Frames. Variabel ist damit der *Schlüssel*, nicht der Mechanismus.

*Angewandt:* `CrucibleRoute.CampsiteAhead` wird außerhalb des Kampfes jeden Frame gefragt (im Schlüssel des
Endkampfplans, `BST_Reborn.RefreshFinalPlan`); ohne den Schlüssel legte jede Frage zwei Sammlungen an und durchlief das
Brett (A739). Die Antwort hängt am Brett, am Feld und daran, ob es erledigt ist – genau diese drei sind ihr Schlüssel,
und sie gilt, bis sich einer ändert.
*Nicht angewandt, mit Grund:* die Erkennungsabfragen von `DataCenter` und `HostileTarget`. Ein Merken öffentlicher
Eigenschaften ändert ihren Zeitbezug für abgeleitete Rotationen und ist verworfen, solange kein Beleg zeigt, dass sie
die Zeit tragen (A310); die Kostenzeile weist sie nicht als eigenen Posten aus. Schwelle und Messweg: Konzept 03,
„Nicht umgestellt, mit Grund“.

### Entscheiden erst, wenn gedrückt werden kann

*Entschieden: Die Rotation entscheidet jeden Frame, auch wenn das Tor nicht drücken lässt (Option 0, A767).* In 50 bis
55 % der Durchläufe sperrte das Tor ohnehin, und diese Durchläufe trugen 50 bis 55 % der Zeit des Rotationsschritts.
Das Tor sperrt, solange vom laufenden Zauber mehr bleibt als der Vorlauf (`CalculatedActionAhead`), und in der
Animationssperre (`ActionUpdater.CanDoAction`); gemessen wurde mit einem Tor, das den ganzen Zauber sperrte, sobald er
länger war als der Vorlauf. Heute öffnet es im letzten Vorlauf jedes Zaubers, der Anteil ist also kleiner. Überspringen
spräche 0,1 bis 0,2 ms je Frame frei, rund 1 % der Framezeit bei 60 Bildern (gemessen
13.11.2026, A765; Weißmagier und Beschwörer, Builds f16ff5976 und dca6fb8e8, 40 Kämpfe; der Schritt kostet im Mittel
0,21 bis 0,39 ms je Frame). Im Kampf ist das nicht zu sehen, und die Ruckler am ersten Pull (Übersetzung) berührt es
nicht.

*Grund:* Gedrückt wird in gesperrten Frames nichts – auch Fähigkeiten lässt das Spiel dort nicht zu –, gelesen wird die
Entscheidung trotzdem:
- Das Abfangen eines eigenen Tastendrucks (`ActionQueueManager`) vergleicht den gedrückten Knopf mit
  `ActionUpdater.NextAction`. Gedrückt wird gerade während eines Zaubers, für den nächsten GCD. Mit der Aktion von vor
  dem Zauber fiele der Vergleich anders aus: Ein Druck, der zur neuen Entscheidung passt, würde abgefangen.
- Der Zielwechsel nach der nächsten Aktion (`UpdateTargetFromNextAction`, Modus „Target only“ und Lehrmodus).
- Das Fenster „Next Action“ und die Markierung im Lehrmodus. Er sieht sie.
- True North für Nahkämpfer (`StateUpdater.ShouldAddPositional`) liest den nächsten GCD.

Dazu stehen im Entscheidungspfad 29 Zeitstempel in 16 Dateien der Rotationen und 58 in Hilfsklassen, dazu 186
Protokollaufrufe (Zählung 13.11.2026). Ein Teil merkt sich, seit wann eine Lage besteht, etwa das Zurückhalten einer
Abwehr (`CustomRotation_DefenseHold`); würde während eines Zaubers nicht entschieden, begänne eine solche Frist erst
nach ihm, und die Regel ließe im Kampf später los. Andere schreiben beim Entscheiden Zustand (Protokollzeilen einer
Wahl, der Grund eines verfallenen Schlafs, Phasenbücher) und sähen weniger Frames. Überspringen ohne Wirkung auf den
Kampf setzte voraus, dass jede Beobachtung im Schritt läuft, der jeden Frame rechnet (Ziele, Zustand), und die
Entscheidung nur liest – die Regel „Erkennung und Entscheidung trennen“ (`code.md`).

*Anlass, sein Vorschlag (13.11.2026, „nur ein gedankenspiel"):* Wenn bekannt ist, wann der nächste GCD und die nächste
Fähigkeit gehen, genügt es, kurz davor zu entscheiden – unter Beachtung der Rechen- und Entscheidungszeit; jeden Frame
zu rechnen, was verworfen wird, weil noch nichts gedrückt werden kann, ist Arbeit ohne Ergebnis. *Am Code:*
`ActionUpdater.UpdateNextAction` ruft jeden Frame die ganze Entscheidung (`TryInvoke`, Schritt „next action (rotation)",
im Mittel 0,25 ms je Durchlauf, in dem er lief; „Ausgangsstand der Codebasis“); erst danach prüft `CanDoAction`, ob
gedrückt werden darf. *Entscheidungszeit:* Der Klickverzug zählt ab dem letzten Klick, nicht ab der Entscheidung
(`RSCommands.CanDoAnAction`), und der Rotationsschritt läuft im selben Durchlauf vor dem Schritt, der drückt. Wer erst
im Frame entscheidet, in dem das Tor aufgeht, drückt also im selben Frame wie mit der Entscheidung in jedem Frame; einen
Vorlauf für die Rechenzeit braucht es nicht, solange ein Durchlauf unter einem Frame bleibt (Median 3,8 %).

*Optionen:* (0) jeden Frame entscheiden: gewählt. (a) Überspringen und die Leser in Kauf nehmen: verworfen, ändert das
Abfangen im Kampf. (b) Nur auf Anfrage entscheiden, wenn ein Leser fragt: Das Fenster fragt jedes Bild, und die 29 plus
58 Zeitstempel im Entscheidungspfad müssten trotzdem erst heraus. (c) In gesperrten Frames seltener entscheiden: Ein
Leser sieht eine Aktion, die ein Bild älter ist, und die Beobachtungen werden gröber; es spart die Hälfte von 0,1 bis
0,2 ms und braucht eine neue feste Rate. *Bilanz:* Jede Variante zahlt mit Verhalten oder mit einem Umbau an 87 Stellen;
der Gewinn ist 1 % der Framezeit, im Kampf nicht zu sehen.

*Messmittel* (A744): Die Kostenzeile nennt, wie viele Durchläufe und welchen Anteil der Zeit des Rotationsschritts das
Tor ohnehin sperrte („rotation step while the gate would not press"). Steigt der Anteil oder der Rotationsschritt
deutlich, ist die Entscheidung neu zu prüfen.

*Falsifikation:* Kein Defekt? Widerlegt: Die Hälfte der Durchläufe rechnet eine Entscheidung, die nicht gedrückt wird
(gemessen). Option falsch? Hält gegen (a): Überspringen änderte das Abfangen eines Tastendrucks während eines Zaubers
und verschöbe Fristen; deshalb Option 0. Ausgeliefert, und nichts ändert sich? Für Option 0 so gewollt; das Messmittel
zeigt, ob sich die Lage ändert.

### Eine Suche, austauschbare Bedingungen

`CrucibleRoute` durchsucht das Brett mit einer Suche (`Walk`) und einem Besucher, der je Feld sagt: weiter, hier nicht
weiter oder fertig – statt fünf Fassungen derselben Breitensuche, je mit eigener Fund- und Abbruchbedingung (A739). Im
Kampf ändert sich nichts; eine Korrektur an der Suche gilt für alle fünf Fragen. `RaiseProtection` geht in einer
Schleife über die wirkenden Gegner, mit der Auswahl als Parameter, statt zweimal mit fast gleicher Auswahl – eine
statische Bedingung, die ihre Werte als Zustand bekommt, damit der allgemeine Weg je Frage nichts anlegt.

Status über die ganze Gruppe und Unverwundbarkeit fragt der Fork über die gemeinsamen Funktionen von `StatusHelper`, die
Upstream 7.5.8.4 eingeführt hat (`AnyPartyMemberHasStatus`, `HasInvincibleStatus`), statt eigener Schleifen über
`StatusList`: der Tank-Limit-Break auf der Gruppe (Konzept 09, „Living Dead ist ein Zeitproblem, kein Zustandsproblem“)
und die Unverwundbarkeit eines getroffenen Ziels (Konzept 08, „Heilung vor dem angekündigten Treffer“). Ebenso lesen die
Schleifen, die je Frame über die Status der Gruppe laufen, die Status über
`StatusHelper.GetStatuses` (Code-Review des Merges, 17.11.2026): DoTs auf der Gruppe (`DotOnParty`), gemessene
Heilminderung (`HealReduction`), Heilung anderer (`HealFromOthers`), die Wahl des Reinigungsziels
(`TargetUpdater.HealTarget`) und die Statusbedingung jeder Aktion (`ActionBasicInfo.IsStatusNeeded`, wie Upstream ohne
die zusätzliche Prüfung der Liste). Dasselbe gilt für jede andere Fork-Stelle, die Status liest: Die meisten laufen
ebenfalls je Frame und Figur – Zielwahl (Stacheln, Parade, Tod beim nächsten Treffer, Schutz auf Gruppenmitgliedern),
Betäubungsdauer, Verwundbarkeit und Schadensbonus, Tankbuster-Vorhersage, Blicke, Reinigungsfrist, Schlaf in den Tiefen
Gewölben, Sperre der eigenen Fähigkeiten –, die übrigen bei einem Ereignis, und keine braucht etwas, das nur Dalamuds
Objekt liefert: Name und Flags des Status kommen aus dem Statusblatt (`TryGetStatusRow`, Clientsprache wie `GameData`),
die Quelle aus `SourceObject.ObjectId`. Alle lesen deshalb `GetStatuses`; wo nur die Bedingung je Status abweicht, über
die eine Schleife `StatusHelper.Carries` mit der Bedingung als Parameter. Im Kampf gleich, ohne ein Objekt je Status.
Was Dalamuds `StatusList` je Zugriff anlegt und warum der Fork Status nur über `StatusHelper` liest, steht unter
„Spieldaten lesen: gemeinsame Bibliothek oder direkt“; welcher Fehlerweg dabei entfällt, unter
„Fehlertoleranz: Code, den das Spiel aufruft“, *Ausnahmen beim Lesen einer Figur*. Dalamuds Weg bleibt nur in Upstreams
Zeilen – der Phantomjob in Kreszentia (`DutyRotation`, gedrosselt) und das Diagnosefenster –, weil jede Fork-Zeile dort
Merge-Logistik wäre und keine je Frame im Kampf läuft.

*Prüfmittel:* `check_status_list.py` weist jede Stelle mit `.StatusList` außerhalb dieser beiden Dateien und der fremden
Rotationen (die der Fork nicht bearbeitet, `layout.is_third_party`) ab. Anforderung: Ein Upstream-Merge oder eine neue
Regel bringt die Schleife sonst unbemerkt zurück – sie kompiliert, antwortet richtig und kostet nur Framezeit; diese
Klasse fand das Code-Review des Merges an fünf Stellen, und 25 weitere standen noch (17.11.2026). Aufwand ein
Textvergleich je Datei.

*Gegner im Umkreis (A825):* Die Klonsuche vom 15.11.2026 (jscpd 4.0.5, Einstellungen wie unter
„Ausgangsstand der Codebasis“: 1.269 von 94.882 Zeilen, 1,34 %, 58 Klone; die Zunahme seit A739 sind die Köpfe der
Teildateien, gleiche `using`-Zeilen ohne Code) fand mit Fork-Zeilen einen echten Klon: `SurveyStuns`,
`SurveyHostileOutput` und `SurveyHostileStatus` (`CustomRotation_OtherInfo.Universal.cs`) gingen dieselbe Gegnerliste im
selben Umkreis durch und unterschieden sich nur in dem, was sie je Gegner zählen. Sie gehen über eine Schleife
`SurveyHostiles` mit einem Zähler als Parameter (eine Struktur je Frage, über eine Schnittstelle als generische
Einschränkung, damit kein Abschluss und keine Anlage je Aufruf entsteht). Die drei geschützten Methoden bleiben als
Schnittstelle für abgeleitete Rotationen, mit gleichem Verhalten. Grund: Eine Korrektur am Umkreis oder an der Liste
(Helfer, Tote) gälte sonst nur für eine Kopie.
*Nicht angewandt:* das Fensterverhalten der Infofenster – zwei der drei Fenster gehören Upstream, und eine gemeinsame
Hilfe nur im Fork-Fenster spart nichts; `DiagnosticsWindow` gegen `NextActionWindow` ist Fensterrahmen ohne Wirkung im
Kampf. Die Klone in Upstreams PvP-Rotationen, Konfigurationsklassen und Jobrotationen behandelt
„Analyzer auf Fork-Zeilen“.

**Was ein Status laut englischem Wirktext tut, beantwortet ein Leser** (A1807). Die Fragen daran – verhindert er jeden
Schaden, tötet ihn der nächste Treffer, hält er Aktionen auf, endet er bei voller Heilung, ist er Stachel, Todeszähler,
Marschbefehl – unterscheiden sich nur im Urteil über den Text. Das Lesen selbst steht einmal: `StatusHelper.TextAnswer`
(`StatusHelper.Text.cs`) nimmt den Zwischenspeicher der Frage, die Status-Id und das Urteil.
*Was behalten wird:* die Antwort auf einen gelesenen Text, auch „nein“ für eine Zeile, die das Blatt nicht führt. Ein Lesen,
das scheitert, antwortet „nein“ und wird beim nächsten Mal erneut versucht; eine Antwort aus einem Fehlschlag gälte sonst bis
zum Ende der Sitzung, und ein unverwundbarer Gegner bliebe solange Ziel. Führt der Client keine englischen Blätter
(`UnsupportedLanguageException`), ist das eine Eigenschaft der Installation: Es wird einmal festgestellt und nicht je Status
und Frame als Ausnahme wiederholt.
*Gegenthese:* „Jeden Fehlschlag behalten ist billiger“: Der Preis einer Ausnahme je Frame entsteht nur bei dauerhaftem Fehlen,
und das ist der behaltene Fall.
*Der Name ebenso* (A1808): Ob ein Status in der englischen Fassung genau so heißt – die Regeneration eines Inhaltstranks
(„Rehabilitation“), die Gestalt in den Tiefen Gewölben („Transfiguration“) –, beantwortet `StatusHelper.NamedInEnglish` auf
demselben Leseweg, je getragenem Status statt über eine Suche durch alle Zeilen. Amnesia, erhöhter erlittener und verursachter
Schaden bleiben bei den Namen des Generators (`IdsByNamePrefix`): Er führt sie vollständig und antwortet auch ohne englische
Blätter.
*Nicht darüber:* Fragen an Spalten des Blatts (`TryGetStatusRow`, sprachunabhängig) und Suchen über alle Zeilen.

**Beastmaster: eine Suche nach den drei Hörnern, ein Druck je Horn** (A1809). Der Plan vor einem Kampf in der Welt, der des
Hornfensters und der des Endkampfs im Crucible wählen aus den Möglichkeiten je Horn die Dreierbelegung mit der besten Wertung, kein
Begleiter auf zwei Hörnern: `BestPlan`. Er sagt „keine“, wenn keine Belegung zulässig ist, und jeder Aufrufer behält dann, was er
hat – in der Welt die Hörner, wie sie sind. Ein Horn ruft `CallHorn`, in der Lage, in der eingestellten Reihenfolge und im
Rückfall gleich. Grund: Was eine Belegung besser macht, gälte sonst nur vor einem der drei Kämpfe.

**Fenster des Spiels bedienen und lesen: `GameWindow`** (A1810). Ein Klick in einem Fenster des Crucible – Horn wählen, rasten,
Schatz nehmen, kaufen, verkaufen – ist derselbe Rückruf mit ganzen Zahlen: `GameWindow.Click`. Was ein Fenster beim Aufbau und
beim Auffrischen an Werten bekommt, liest `GameWindow.ValuesOf`. Grund: Ein Zahlenwert mit falschem Typ oder falscher Anzahl
trifft das Spiel selbst, nicht RSR; die Bauart steht deshalb einmal.

**RSRs Presets in BossMod: eine Klasse, zwei Bewegungen** (A1811). Der Gang auf die Seite des Gegners und der Gang zum Ende
eines tödlichen Zählers legen ihr Preset gleich an: beim ersten Bedarf, einmal je Sitzung, mit derselben Antwort auf eine Ablehnung und auf
ein BossMod ohne diese Schnittstelle; ein Preset, das eine abgestürzte Sitzung eingeschaltet ließ, schalten beide einmal aus.
Das trägt `BossModPreset`; die Bewegung behält, was sie unterscheidet: wann sie geht und was sie BossMod sagt.

**Die größte Angabe mehrerer Aktionen liest `ActionHelper.Longest`** (A1813): wie weit ein Ansturm der Tanks reicht, wie weit ihr
erster Flächenangriff um sie greift. Die Spalte ist der Parameter. Null heißt „noch nicht lesbar“ und wird nicht behalten: Mit
einer behaltenen Null erkennte RSR für die ganze Sitzung nicht mehr, dass der Tank ein Rudel zusammenzieht.

**Was eine Aktion laut englischem Wirktext tut, folgt demselben Muster** (A1814). `ActionTooltip.KeptAnswer` nimmt den Zwischenspeicher der
Frage, den Leser und das Urteil. Es gibt zwei Leser: den Text des Blatts, auf jedem Thread und ohne Stufe, und den vom Spiel
ausgewerteten, der die Zahlen der Stufe trägt. Ein gescheitertes Lesen wird nie behalten: Bliebe für die Totalabwehr
(endet erst bei erneutem Einsatz) ein „nein“ stehen, legte der Blaumagier sie bis zum Ende der Sitzung nicht vor dem Kampf an. Die Zeile selbst
holt `EnglishSheet.TryRow`, für Aktionen und Status; es stellt einmal fest, ob der Client überhaupt englische Blätter führt.

*Dasselbe gilt für jede Antwort, die aus einem Blatt entsteht* (A1862): ob eine Aktion den eigenen Schaden hebt (`IsOwnDamageBuff`) und welche Dauer oder Minderung ein Merkmal setzt
(`TraitDurations`), wird erst behalten, wenn das Blatt gelesen ist. Ein ganzes englisches Blatt öffnet `EnglishSheet.TrySheet`, eine Zeile daraus `EnglishSheet.TryRow`; jeder Zwischenspeicher einer Blattfrage geht über eines der beiden und behält nur, was aus einem gelesenen Blatt stammt (A1869). *Ausnahme:* Die Kampftabelle des Crucible (`CrucibleBoard.Read`) behält die Kämpfe auch dann, wenn nur das Element- oder Statusblatt nicht lesbar ist (A1874). Ein Spielpatch, der eines dieser Blätter umbaut, macht es auf Dauer unlesbar; die Kämpfe ohne Schwächen tragen dann noch die übrigen Regeln des Bretts, und ein neuer Versuch je Bild läse alle Blätter jedes Mal ganz. *Preis:* Scheitert das Lesen nur einen Augenblick lang, fehlen die Schwächen bis zum Neuladen; beobachtet ist das nicht.
Eine Tabelle, deren Durchgang länger dauert als ein Bild (Blickwarnungen, Schadensaufnahme in PvP), liest ein Hintergrundlauf; scheitert er, versucht es erst das nächste Gebiet wieder, nicht jedes Bild.

**Das Profil eines Begleiters gilt je Job und Stufe seines Wirktexts** (A1843, `BeastmasterRotation.FamiliarOf`): Schlüssel ist `ActionTooltip.TextState`, und behalten wird es
erst, wenn die Texte von Dressur, Entfesseln und Borrow da sind. Ein leerer Text hieße sonst für die ganze Stufe „heilt nicht, schützt nicht“, und die Hornwahl ließe den
Heiler stehen.

**Was ein Wirken auf ein Mitglied diesem nimmt, fragt jede Regel an einer Stelle** (A1815). Ob die Tankbuster-Tabelle oder die der
gezielten Treffer gilt, hängt am Getroffenen, nicht an der Regel: `TankbusterTable.PredictedShareOf` wählt sie. Flächenheilung vor dem
Treffer, Gefahr eines Gegners, letzter Ausweg und Vorausschau auf den Tod eines Mitglieds lesen dort. Regeln, die nur Tanks oder nur
andere betreffen, nennen ihre Tabelle selbst.

**Die verbotenen Blickrichtungen legt eine Stelle aus** (A1816). `GazeWatch.LayForbidden` trägt je fälligem Blickangriff den Bogen ein,
von einem Nullpunkt aus, den der Frager wählt: die ganze Runde für den freien Blick, die Gegenrichtung des Ziels für das Angreifen mit
abgewandtem Blick. Der Rand und die umgekehrten Blicke gelten damit für beide gleich; eine nur an einer Stelle berichtigte Breite drehte
den Spieler im einen Fall sicher und im anderen in den Blick. Die Suche nach der breitesten Lücke bleibt getrennt: einmal über die
volle Runde, einmal in einem Ausschnitt.

**Was der Spieler im Crucible hält, liest eine Stelle** (A1817). Die Instanz mit dem Inventar des Bretts holt
`BeastmasterRotation.CrucibleInventory`, ihre Gegenstände und Plätze `ReadInventory`. Laden, Schatz, Weg, Horn der Rückkehr und die
Gegenstandsregel fragen dort; außerhalb eines Bretts antwortet sie mit nichts.

**Die Werte eines Crucible-Gegenstands liest ein Leser** (A1818). Ausrüstung und Futter tragen dieselben Angaben in denselben Worten;
`ItemsOfKind` wählt die Zeilen nach der Art, `ReadStats` summiert die Anteile, und jede Art nimmt, was sie führt. Ob ein Leiden schon
abgedeckt ist, durch getragene Ausrüstung oder einen Gegenstand in der Tasche, beantwortet `CoversAilment` für jedes Leiden.

**Ob Begleiter gemessene Einsätze tragen, rechnet eine Stelle** (A1819). Die Kaderprüfung (K7) und die Gewinnchance aus nachgespielten
Läufen (Z29) verteilen die Einsätze gleich – den schwersten zuerst auf den mit den meisten LP – und unterscheiden sich in dem, was sie
hineingeben: K7 hält den Schwächsten zurück, Z29 nimmt alle. `BeastmasterRotation.Bears` verteilt.

**Den Weg zum Endkampf sucht eine Stelle** (A1821). Wie viele Kämpfe kommen, welche davon man fliehen kann und wie viele Lager auf jedem
Weg liegen, fragt nach demselben Weg: dem mit den wenigsten Kämpfen oder den wenigsten Lagern. `CrucibleRoute.FewestAhead` sucht ihn mit dem Maß
als Parameter und zählt auf ihm alles zugleich. Die Kampfzahl und die Liste der Gegner kommen so sicher vom selben Weg.

**Was im Laden zu kaufen ist, sagt eine Bedingung** (A1822). Die Suche über alle Käufe und die Wahl Stück für Stück lassen dasselbe zu:
bezahlbar, Platz der eigenen Art frei, keine Ausrüstung, die dem Träger schadet. `Buyable` prüft es, der Aufrufer schließt nur aus, was er schon
gewählt hat.

**Eine Zielbedingung je Aufruf geht als Zielfilter, nie als getauschte Einstellung** (A971). `CanUse` nimmt seit
Upstream 7.5.8.11 (38afb1730, 21.11.2026) einen Filter, den die Zielwahl zusätzlich zu `CanTarget` der Aktion fragt, für
diesen einen Aufruf. Ohne ihn tauschten Nascent Flash des Kriegers, die Barriere des Dunkelritters auf das schwächste
Mitglied unter der Schwelle (`CanUseOnLowestBelow`), der Schlaf auf den gewählten Gegner
(`CustomRotation_GCD.HitResponse`) und die Hilfe für das Ziel eines Tankbusters (`HelpTankbusterTarget`) `CanTarget` der
geteilten Einstellung aus und stellten es im `finally` zurück. Im Kampf wählt der Filter dieselben Ziele; anders wird
der Bau: Keine geteilte Einstellung trägt während eines Aufrufs die Bedingung eines Aufrufers, und vier Stellen
schreiben den Tausch nicht selbst, die Upstream an seiner eigenen (Nascent Flash) schon ersetzt hat und die sonst bei
jedem Merge gegen seine Fassung stünden. Einen Leser, der den getauschten Wert im Kampf falsch las, gab es nicht (alles
läuft im Frame nacheinander). Der Filter wirkt auf jedem Weg, der `CanTarget` fragt: auf den gewöhnlichen Kandidaten,
den Figuren, die nur Heilung besiegt, den Gegnern mit Stacheln, einem Ziel aus dem Befehlsfenster, dem Ziel einer Regel
(`RuleTargetId`) und, bei einer Flächenheilung um den Wirker, auf dem Wirker selbst. Ohne die beiden Fork-Wege hätte
Nascent Flash mit „By danger“ (`TargetType.Heal`) eine Figur über der Schwelle wählen können, die der getauschte Filter
ausgeschlossen hatte. Nicht als Filter: die eigene Sprungweite einer Rotation (Konzept 03, „Abstand für Sprungangriffe“,
*Warum kein harter Filter*) – ein Filter ist so hart wie der Tausch und setzte die Schalter für Sprünge auf jeden
Abstand außer Kraft. *Prüfmittel:* `check_setting_swap.py` weist jeden Tausch ab – ein Mitglied einer Einstellung
gesichert, anders gesetzt und zurückgesetzt –, außer in den fremden Rotationen. Am Stand vor der Umstellung meldet es
die vier Fork-Stellen und Upstreams frühere in `PhantomDefault`. Anforderung: Eine neue Regel oder ein Merge brächte den
Tausch sonst unbemerkt zurück; er kompiliert und wählt dieselben Ziele. Aufwand ein Textvergleich je Datei.

### Fork-Code in eigenen Teildateien

*Regel:* Ein ganzer Member, den der Fork einer Klasse von Upstream hinzufügt (Methode, Eigenschaft, Feld, die Upstream
nicht kennt), steht in einer Teildatei `Name.Thema.cs`; das Thema ist das Konzept, das sein Kommentar am häufigsten
nennt, ohne Nennung das des Members davor (etwa `DataCenter.AreaHits.cs` für Konzept 13). Die Klasse wird dafür
`partial`. Keine Signatur ändert sich, kein Aufrufer. In der Datei von Upstream bleibt ein Wort Fork-Änderung je Klasse
(`partial`) neben den Änderungen in Upstreams eigenen Membern.

*Zeilenenden:* Jede Zeile einer Datei von Upstream behält deren Zeilenende (A1845). Wechselt es, gilt die ganze Datei als geändert, und jede
Upstream-Änderung darin wird beim nächsten Sync zum Konflikt, obwohl der Inhalt gleich ist. `check_fork_placement.py` zählt je Datei
die Zeilen der Merge-Basis, die mit anderem Ende dastehen.

*Was in Upstreams Datei bleibt:* Einstellungen (`RotationConfig`, `UI`), weil das Einstellungsfenster sie in der
Reihenfolge ihrer Deklaration zeigt – ein Umzug trennte eine Option von ihrer Gruppe und ihrer Elternoption (A891);
Startwerte, soweit die Grenze sie bindet; `OtherConfiguration` (statische Felder mit Startwert); die Instanzmember von
`ActionTargetInfo`: Ein Struct mit Primärkonstruktor – sein Parameter `action` gilt nur im Teil mit der Parameterliste,
und diese Member lesen ihn alle. Statische Member ohne ihn stehen in einer Teildatei (`ActionTargetInfo.AreaDamage.cs`,
A826). Felder und Eigenschaften mit Startwert müssen nicht umziehen; ziehen sie um, gilt die Grenze.

*Grenze der Startwerte:* Ein statischer Startwert, der kein anderes statisches Mitglied liest und den kein anderer
Startwert liest, ist an keine Datei gebunden und steht in der Teildatei, die ihn liest. Liest einer den anderen, stehen
beide in derselben Datei, der Leser hinter dem Gelesenen. Für Instanzfelder mit Startwert gilt dasselbe: Ihre Reihenfolge über
Teildateien ist ebenso offen; eines mit leerer Sammlung, leerem Text oder einem Enum-Wert hängt an keiner und zieht mit seinem Leser um. Ein Lambda oder eine übergebene Methodengruppe liest
erst bei ihrem Aufruf und hängt an keiner Reihenfolge. *Grund:* Startwerte laufen in der Reihenfolge des Texts, über
Teildateien in der Reihenfolge, in der der Compiler die Dateien liest – die C#-Spezifikation legt sie nicht fest
(„Static field initialization"). Sie folgt der Reihenfolge, in der der Build die Dateien aufzählt, und die unterscheidet
sich zwischen Windows und Linux (`Configs.DutiesAndPvP.cs`, 18.11.2026, *Upstreams eigene Aufteilung*); kein Startwert
darf an ihr hängen. Ein Startwert, der dabei `null` liest, wirft im Typinitialisierer, und die Klasse fällt beim ersten
Zugriff ganz aus; bei `DataCenter` oder `StatusHelper` ist das RSR als Ganzes, gleich nach dem Laden. Fall (A878):
`DataCenter._channelSince` und `_channelSeen` blieben in `DataCenter.cs`, während `KeptChannels`, dessen Länge sie
lesen, nach `DataCenter.Channels.cs` zog; das ging nur gut, weil diese Datei vor `DataCenter.cs` übersetzt wurde, und
brach, als Upstreams Aufteilung sie nach `DataCenter.BMR.cs` brachte.

*Grund der Regel:* Vor dem Umzug standen rund 6.000 Zeilen ganzer Fork-Member in fünf Dateien von Upstream, 5.850 davon
in vieren (`DataCenter`, `ObjectHelper`, `CustomRotation_OtherInfo`, `StatusHelper`), allein in `DataCenter.cs` 2.873
von 5.609 Zeilen (gezählt 13.11.2026, „Ausgangsstand der Codebasis“). Jede Änderung von Upstream neben ihnen war beim
Sync ein möglicher Konflikt, und wer eine Regel des Forks suchte, suchte im Text von Upstream. `DataCenter.cs` hat
seither 670 Zeilen (gezählt am 16.12.2026).

*Optionen:* (0) Fork-Member in Upstreams Dateien lassen: Jeder Sync neben ihnen bleibt ein möglicher Konflikt. (1)
Teildateien je Thema: gewählt. (2) Eigene Fork-Klassen neben denen von Upstream: Jeder Aufrufer und jede abgeleitete
Rotation müsste den neuen Typ nennen, und die öffentlichen Signaturen sind Vertrag („Maßstab“). *Preis* von (1): ein
großer, rein verschiebender Commit je Runde; ein Sync, der zeitgleich neben einem verschobenen Block ändert, kann einmal
einen Konflikt bringen. *Falsifikation:* Kein Defekt? Widerlegt: Der Sync 7.5.8.4 brachte zwölf Konflikte allein in
`StatusHelper.Tables.cs`, der Datei mit den meisten Fork-Feldern (A853). Option falsch? Die Teildateien machten die
Reihenfolge der Startwerte offen; eingetreten beim Fall `KeptChannels`, gehalten durch die Grenze und die Sperren RS010 und
CS8600 bis CS8604 („Prüfungen der Struktur und Messung im Kampf“). Ausgeliefert, und nichts ändert sich? Wenn neue Fork-Member
wieder in Upstreams Dateien landen; dagegen `check_fork_placement.py`.

*Umfang* (Runden A740, A746, A749, A825; Zeilenzahlen je Runde im Archiv): `DataCenter` in `DataCenter.AreaDamage.cs`
(13), `.BlackestNight.cs` (10), `.Channels.cs` (14), `.HitResponse.cs` (08), `.TankProtection.cs` (09), `.Universal.cs`
(03 und ohne Verweis); `ObjectHelper` in `.HealTarget`, `.HitResponse`, `.Jobs`, `.Raise`, `.Universal`; `StatusHelper`
in `.HealTarget`, `.Raise`, `.TankProtection`, `.Universal`; `CustomRotation_OtherInfo` in `.Channels`, `.HitResponse`,
`.Roles`, `.Universal`; dazu `Watcher`, `TargetUpdater`, `CustomRotation_GCD`, `CustomRotation_Ability`,
`SummonerRotation`, `BlueMageRotation`, die Rotationen `WHM_Reborn`, `SMN_Reborn`, `DRK_Reborn`, `WAR_Reborn`,
`SGE_Reborn`, `SAM_Reborn`, 15 weitere Klassen (darunter `StateUpdater`, `TimeToKillTracker`, `CancelCastUpdater`,
`HpPotionItem`, `BaseItem`, `RotationSolverPlugin` und die Basisklassen von Maschinist, Weißmagier und Tänzer),
`ActionBasicInfo` (`.Universal` für die Sperren des Zauberbeginns, `.Raise` für die MP-Reserve der Wiederbelebung),
`BaseAction` und `IBaseAction` (statische Pfadflaggen). Jede Teildatei trägt den Namensraum ihrer Klasse. Nachgewiesen
je Runde: jede Codezeile steht danach genau einmal da (Vergleich der Zeilenmengen vor und nach), Compile ohne Warnung,
alle Prüfungen. Fork-Zeilen in den vier Dateien von Upstream nach der ersten Runde: 1.431 statt 7.088 (gezählt
13.11.2026, A740). `ActionTargetInfo` blieb in der ersten Runde: Von seinen 1.142 Fork-Zeilen standen nur 164 in ganzen
Fork-Membern (gezählt 13.11.2026). Die Aktionsliste einer Rotation erzeugt der Source Generator aus den Basisklassen;
eine gewanderte Eigenschaft ändert sie nicht.

*Beastmaster* (A1804): `BST_Reborn.cs` trug vor dem Umzug 2.412 Zeilen gegen 536 bei Upstream (gezählt am 01.01.2027). Die Blöcke des Forks stehen je
Thema in `.TankSwap.cs` (Konzept 21, K9), `.Axes.cs`, `.HornChoice.cs` (Konzept 01, B2 und B3), `.Relief.cs` (B6), `.Trace.cs` und `.HornPlan.cs`
(Hornbelegung zwischen den Kämpfen, A2 und B5, Konzept 21, K11). Nicht umgezogen sind in anderen Rotationen die Methoden, in die der Fork Upstreams eigene Zweige geteilt hat
(`PCT_Reborn`, `SAM_Reborn`, `SMN_Reborn`, `PhantomDefault`): Sie tragen Upstreams Text, und neben ihm findet ein Sync dessen Änderungen leichter.

*Freie Startwerte* (A882): Vor dem Umzug standen 467 Zeilen Fork-Felder mit Startwert in 35 Dateien von Upstream, die
meisten in `StatusHelper.Tables.cs` (172 Zeilen, 24 Listen) – die Datei, die Upstream am häufigsten ändert (viermal seit
dem 18.08.2026) (gezählt 18.11.2026). 19 dieser Listen und 14 Felder aus `DataCenter.cs`, `.BMR.cs` und `.Combat.cs`
stehen in der Fork-Teildatei, die sie liest (Heilziel, Wiederbelebung, Tankschutz, Flächen, Kanäle, allgemein); jede
Zeile ist danach genau einmal da, kein Startwert liest vor seiner Belegung. Gebunden bleiben die, die etwas lesen
(`NoNeedHealingStatus` und was darauf baut, die Gruppe der Heilprognose mit `_hpBuffer`, `ShieldStatus` und
`StunStatus`, die Upstreams Listen lesen), und öffentliche Listen, die viele Teile lesen.

*Upstreams eigene Aufteilung (c170c9cd5, A878):* Upstream teilte sechs Klassen selbst in Teildateien (`DataCenter` in
`.BMR`, `.Combat`, `.JobAndGcd`, `.Pets`, `.Territory`; `ObjectHelper`, `ActionTargetInfo`, `StatusHelper`, `Configs`,
`CustomRotation_OtherInfo`) und verschob den Namensraum `RotationSolver.Basic`. Jeder Fork-Member ging in die Teildatei
von Upstream, in der sein Nachbar landete, in der Reihenfolge des Forks, jeder hinter seinem Vorgänger; die Teildateien
des Forks blieben. Die Reihenfolge der Einstellungen im Fenster ist je Filtergruppe unverändert (316 von 316, gemessen
18.11.2026); zwei Gruppen reichen über `Configs.CombatAndTarget.cs` und `Configs.cs`, deren Übersetzungsreihenfolge
unter Windows und Linux dieselbe ist – `Configs.DutiesAndPvP.cs` steht unter Windows vor, unter Linux hinter
`Configs.cs`, trägt aber keine geteilte Gruppe.

*Prüfmittel:* `check_fork_placement.py` und die Sperre der Startwerte („Prüfungen der Struktur und Messung im Kampf“).
Prüfskripte, die eine Klasse lesen, lesen sie samt Teildateien (`classfile.read`, Selbsttest; Regel in
`pruefmittel.md`): Der Matrix-Generator las nur die Hauptdatei und hätte beim Beschwörer Addle als ungenutzt geführt;
`check_marker_lists`, `check_set_lookups`, `check_heal_target_order` und `scan13` hätten still weniger geprüft (A746).
`check_invuln_polarity` und `fixed_values.json` nennen die Teildatei.

*Verworfen:* die Crucible- und Carnivale-Helfer des Forks in die Jobordner zu ziehen – Upstream lässt seine eigenen
(`BestiaryHelper`, `MaskedCarnivaleHelper`) in `Engine/Helpers` und legt in die Jobordner nur Typen aus den Dateien der
Basisklasse; Fork-Dateien kosten keine Merge-Logistik. Die Generatoren fassen Einstellungen je Typ zusammen und
vertrügen Teildateien; die Grenze für Einstellungen bleibt, weil das Fenster ihre Deklarationsreihenfolge zeigt.

### Speicher

`_tankbusterHelpHeld` (Fork) behält je Gegner und Aktion einen Zeitpunkt, gelesen nur innerhalb eines GCD; Einträge, die
älter als ein GCD sind, räumt jeder neue (A739). `_lastHp` (Upstream) wächst um ein Mitglied je gesehenem Mitglied,
einige KB über eine lange Sitzung: unverändert, kein Nutzen im Kampf gegen eine Zeile Merge-Logistik. Die Sammlungen der
wirkenden Gegner (`TargetUpdater.UpdateAreaCasters`: `AreaCasters`, `AreaCastHelperIds`, `CastingEnemies`) werden je
Bild geleert und neu gefüllt, nicht neu angelegt (A750). Ihre Leser lesen sie nur im selben Bild.

*Schriften der Fenster* (A1598, A1600). Ostasiatische Zeichen, die der Spielschrift fehlen, holt RSR aus der Datei Noto
Sans CJK: 19,5 MB (Größe der Datei in DalamudAssets, gemessen 28.12.2026), je Schriftgröße eine eigene Kopie, solange die
Größe geladen ist. Zwei Texte brauchen sie: die Oberfläche in Chinesisch, Japanisch oder Koreanisch und die
Sprachauswahl, die jede Sprache in deren eigener Schrift nennt.
- *Regel:* Die Fenster tragen die Zusatzschrift nur, wenn die Oberfläche selbst in einer dieser Sprachen steht
  (`Loc.ApplyFonts`). Die Sprachauswahl hat eine eigene Schrift in einem eigenen Atlas (`Loc.PushLanguageNames`),
  geladen, sobald die Zeile zum ersten Mal gezeichnet wird, und behalten bis zum Entladen des Plugins.
- *Mechanik* (Dalamud c55be22, Werkzeugquelle): Jede Zusatzschrift wird je Größe neu in den Speicher des Spiels gelesen
  und gehört dem Schriftatlas bis zu dessen Ende. Ein Neuaufbau – nach dem ersten Gebrauch einer Größe, bei geänderter
  Textgröße – baut den neuen Atlas, während der alte noch steht; so lange liegt beides im Speicher. Ein eigener Atlas
  baut nur seine eigene Schrift, die Schriften der übrigen Fenster bleiben unberührt; Dalamud baut ihn bei geänderter
  Standardschrift selbst neu und gibt ihn mit dem Plugin frei.
- *Rechnung, nicht gemessen,* für einen Client in Deutsch, Englisch oder Französisch:

  | Stand | Einstellungsfenster (11, 12, 14, 16, 19, 22 px und Fließtext) | Zustands- und Kontrollfenster (drei Größen) |
  |---|---|---|
  | RebornMaterial bis 7.5.8.29, vier Kopien je Größe | 546 MB | 234 MB |
  | ab 7.5.8.30, eine Kopie je Größe | 136 MB | 58 MB |
  | eigene Schrift der Sprachauswahl | 0 MB, 19,5 MB ab dem ersten Blick auf die Zeile | 0 MB |

  Steht die Oberfläche in Chinesisch, Japanisch oder Koreanisch, bleibt die zweite Zeile, dazu 19,5 MB nach dem ersten
  Blick auf die Sprachauswahl.
- *Ob der Speicher darüber hinaus wächst, ist unbelegt.* Am Quelltext gibt Dalamud einen abgelösten Atlas frei, sobald ihn
  niemand mehr hält; Upstream nennt dieselbe Stelle ein Leck (Nachricht des Commits 0c4535801) und berichtet von
  steigendem Verbrauch und Abstürzen, vor allem auf chinesischen Clients. Gemessen ist beides nicht. Wo keine
  Zusatzschrift geladen wird, trifft es den Spieler in keinem der beiden Fälle.
- *Eine Kopie reicht für alle vier Namen:* Jede Teilschrift der Datei enthält alle ihre Zeichen (Zeichentabellen gelesen,
  28.12.2026). Ein Zeichen, das in Japan, China und Korea verschieden aussieht, erscheint in der Form der gewählten
  Teilschrift; bei den Namen ist das die erste, japanische, dieselbe Form wie bei den Zeichen, die die Spielschrift
  selbst mitbringt.
- *Bilanz:* Besser wird der Speicher über die ganze Sitzung, in der im Kampf nur Zustands- und Kontrollfenster offen
  sind. Schlechter: Beim ersten Blick auf die Sprachauswahl fehlen einzelne Zeichen in „简体中文“, „繁體中文“ und „한국어“,
  bis die Schrift im Hintergrund fertig ist. Der Fließtext steht in Dalamuds Standardschrift statt in einer auf ganze
  Pixel gerundeten Kopie davon, ein Unterschied unter einem halben Pixel.
- *Verworfen:*
  - *Die Namen in jeder Größe (Nullvariante):* sieben Kopien für eine Zeile, die der Spieler einmal einstellt.
  - *Die Namen mit dem ersten Öffnen des Einstellungsfensters in jede Größe laden und behalten:* spart nur bis dahin und
    verwirft in diesem Moment alle Schriften, sodass jedes Fenster kurz in einer anderen steht.
  - *Mit jedem Öffnen laden, beim Schließen entladen:* derselbe Schriftwechsel bei jedem Öffnen.
  - *Die Namen lateinisch schreiben,* wie Dalamud „Korean“: ganz ohne Kopie, aber wer die Sprache verstellt hat, findet
    seine eigene nicht wieder.
- *Falsifikation:* (1) Kein Defekt, weil der Rechner genug Speicher hat – die Kopien nützen keinem Text, den der Spieler
  liest, und verlängern jeden Schriftaufbau. (2) Falsche Option – jede andere lädt mehr oder nimmt der Auswahl ihre
  Lesbarkeit. (3) Ausgeliefert, und nichts ändert sich – nur wenn eine zweite Stelle die Zusatzschrift verlangt;
  `M3Fonts.SetExtraGlyphs` ruft allein `Loc.ApplyFonts`, und die Fenster zeigen die Sprachnamen nur in der Zeile
  `UiLanguage` (Suche nach dem Typ, 28.12.2026).

### Fehlertoleranz: Code, den das Spiel aufruft

*Anforderung (A794).* Kein Fehler in RSR beendet das Spiel. Geschützt wird der Spieler und, in einem Inhalt mit Gruppe,
die Gruppe: Ein Absturz trennt ihn mitten im Kampf, die Gruppe verliert einen Spieler bis zur Rückkehr, im Crucible ist
der Lauf verloren. Sein Auftrag (14.11.2026): „alles mit den änderungen crucible seit dem letzten erfolgreichen crucible
ingame lauf kritisch prüfen. es darf nicht sein, dass der part nun jedes mal crashed“. Zwischen dem Lauf ohne Absturz
vom 11.11.2026 (Build 03af7190f) und dem 14.11.2026 endete jeder Versuch im Crucible mit einem Absturz, zweimal beim
Lesen von Fensterwerten (A764, A787), einmal durch eine Ausnahme aus einem Hook (A793). Jede Behebung schloss die eine
Stelle, nicht die Klasse.

*Die Klassen und was sie trifft* (ISO/IEC 25010, Zuverlässigkeit: Fehlertoleranz):
1. *Ausnahme in einem Hook.* Ein Hook ersetzt eine Funktion des Spiels; sein Ersatz (Detour) läuft in nativem Code. Eine
   .NET-Ausnahme, die ihn verlässt, beendet das Spiel (A793: Überlauf in `GazeWatch.AddMargins`, Absturz bei der ersten
   Aktion jedes Kampfes). Fängt Dalamud nicht ab: Der Detour wird direkt als Funktionszeiger aufgerufen.
2. *Lesen über einen ungültigen Zeiger* (AccessViolation): von .NET nicht abfangbar; ein try hilft nicht, nur ein
   geprüfter Zeiger oder ein Lesen über `SafeMemory` (A787).
3. *Stapelüberlauf, Endlosschleife*: ebenfalls nicht abfangbar.
4. *Ausnahme in einem Ereignis* (`Framework.Update`, `AddonLifecycle`, ECommons' `ActionEffect`, IPC): Die Quelle fängt
   ab und schreibt ins Protokoll; das Spiel läuft weiter, RSRs Teil fällt für dieses Ereignis aus.

*Gewählt für Klasse 1:* In jedem Detour läuft außerhalb eines try, dessen catch jede Ausnahme nimmt, nur der Aufruf der
Originalfunktion; Locals, Parameter und Literale dürfen stehen, weil sie keine .NET-Ausnahme werfen. Jeder Aufruf, jeder
Konstruktor, jedes gelesene Member außer `.Original` steht im try. Ein `finally` schützt nicht: Was es ausführt, bekommt
sein eigenes try. Der Originalaufruf bleibt außerhalb: In einem try würde eine Ausnahme aus dem Detour eines anderen
Plugins weiter unten in der Kette abgefangen und die Funktion des Spiels danach ein zweites Mal aufgerufen. Ein Fehler
wird je Stelle einmal je Sitzung geschrieben, ins Dalamud-Protokoll mit Stapel und ins `DefenseTrace.log` als
„hook fault: <Stelle> …" (`HookFault.Report`); danach läuft das Spiel ohne RSRs Teil an dieser Stelle weiter. Über einen
ungültigen Zeiger ungleich `null` hilft kein try (Klasse 2).

*Lesen über einen Zeiger* (A1418): Ein Feld einer Spielstruktur, ein Element und ein dereferenzierter Zeiger stehen im try wie
jeder Aufruf. Ist der Zeiger `null`, wirft die Lesung eine `NullReferenceException` – derselbe Mechanismus wie bei Dalamuds
Gettern (*Ausnahmen beim Lesen einer Figur*) –, sie verließe den Detour, und das Spiel endete. Ausgenommen ist nur ein Feld des
Objekts, auf dem das Spiel die Funktion aufruft, also des ersten Parameters: Wäre es `null`, scheiterte schon die
Originalfunktion. Außerhalb eines try liest RSR nur zweimal `self->LastUsedActionSequence`, beide über dieses Objekt.

*Der Originalaufruf im try* (A1418): Der Abfang eines eigenen Tastendrucks (`UseActionDetour`) reicht den Druck in sieben Lagen
unverändert weiter. Jede verlässt dafür zuerst den try-Block; der eine Originalaufruf steht dahinter. Stünde er darin, finge RSR
die Ausnahme eines anderen Plugins ab und riefe die Funktion noch einmal auf: Derselbe Tastendruck ginge zweimal an das Spiel.
*Wahrscheinlichkeit:* gering; beobachtet ist kein Fall. *Preis:* sieben geänderte Zeilen in einer Datei von Upstream.

*Ausnahmen beim Lesen einer Figur* (Klasse 4, im Schritt eines Frames): Dalamuds Getter einer Figur lesen die
Spielstruktur ohne Prüfung. `StatusList` ist nie `null`; Dalamud legt die Liste um `GetStatusManager()` an und liest bei
einer Figur ohne Statusverwaltung über einen Nullzeiger (goatcorp/Dalamud, `BattleChara.cs`, 17.11.2026) – Prüfungen auf
`null` an solchen Stellen schützten nie. `IsCasting` und die übrigen Cast-Getter lesen `Struct->GetCastInfo()` ohne
Prüfung; eine Figur, deren Klasse keine Cast-Info liefert, wirft. Beides wird eine `NullReferenceException`, und der
Schritt fällt für den Frame aus: Die Zielaktualisierung bricht ab, und die Ziele dieses Frames fehlen (A291); das Spiel
läuft weiter. *Gilt:* Die Ziellisten lassen solche Figuren aus (`HasNativeState`). Status liest der Fork über
`StatusHelper.GetStatuses`, das das Feld der Figur selbst liest und keine virtuelle Funktion ruft. Eine Schleife direkt
über `Svc.Objects`, die jede Figur des Spiels sieht, fragt vor einem Cast-Getter `HasNativeState` im selben Rumpf.
*Fall:* Seine Meldung vom 06.12.2026 zeigt den Abbruch zweimal, aus `ActionPenaltyWatch.Update` (seit ce7866f7c,
29.10.2026); von den zwölf Schleifen über die Tabelle (gezählt 06.12.2026, A1028) las nur diese Cast-Daten, die übrigen
lesen keine; `TankbusterForecast.LongestCopy` liest Status aus dem Feld der Figur und fängt dazu jede Ausnahme selbst.
*Bleibt:* Dalamuds
`StatusList` in Upstreams Zeilen (Phantomjob, Diagnosefenster; „Eine Suche, austauschbare Bedingungen“); ob sie Figuren
ohne Statusverwaltung lesen, ist unbelegt; tun sie es, fällt dort ein Frame des Phantomjobs oder des Fensters aus.

*Prüfmittel:* `check_object_table_casts.py` weist jede Schleife über `Svc.Objects` ab, die einen Cast-Getter liest, ohne
`HasNativeState` im selben Rumpf. Anforderung: Die Klasse ist zweimal aufgetreten (A291, A1028). Eine neue Schleife
kompiliert und läuft, bis eine solche Figur in der Tabelle steht; dann fehlen die Ziele dieses Frames. Aufwand ein
Textvergleich je Datei. Nicht erfasst ist ein Cast-Getter in einer aufgerufenen Funktion; die Erhebung von A1028 fand keinen solchen Weg.

*Gilt für jeden Detour, auch die von Upstream:* Die Gefahr kommt über die Aufgerufenen. Upstreams Bild-Hook
(`ActionManagerEx.UpdateDetour`) rief vor seinem try `CooldownDelayTweak.StartAdjustment` auf, dessen Grenze der Fork
seit A753 aus `AnimationLockTweak.MeanFrameTime` nimmt; eine Ausnahme dort hätte jedes Bild mit einer gedrückten Aktion
das Spiel beendet. Preis: einige Zeilen Merge-Logistik in vier Dateien von Upstream.
*Optionen:* (0) Nullvariante, jede Stelle bei ihrem Absturz absichern – dreimal gescheitert, jede neue Fork-Zeile in
einem Aufgerufenen öffnet die Klasse wieder. (1) Gewählt: ganzer Detour außer dem Originalaufruf im try, lexikalisch in
der CI geprüft. (2) Die Aufgerufenen transitiv auf Fork-Änderungen prüfen – ein Aufrufgraph über Eigenschaften,
Schnittstellen und Delegaten ist ohne Compiler unvollständig, und eine Lücke bliebe still. (3) Auch den Originalaufruf
in das try – doppelter Aufruf der Spielfunktion („Gewählt für Klasse 1“). (4) Rückbau: die Hooks des Forks entfernen –
nimmt die Blickwache, die Zeitmessung der Aktionen und den Ausgleich der Bildrate.
*Prüfmittel:* `check_hook_guards.py` (CI) findet die Detours an ihrer Anmeldung (`HookFrom…`, `[EzHook(…, nameof(…))]`),
nicht an ihrem Namen; ein angemeldeter Detour ohne gefundenen Rumpf schlägt an, ebenso eine Lesung über einen anderen Zeiger als
das eigene Objekt außerhalb eines try und ein Originalaufruf in einem try, der jede Ausnahme fängt. Selbsttest gegen konstruierte Fehler.
*Falsifikation.* Kein Defekt? Widerlegt: A793 und der ungeschützte Aufruf im Bild-Hook. Option falsch? Ein abgefangener
Fehler lässt einen halben Zustand zurück – geprüft je Detour: die Blickrichtung stellt ein eigenes, geschütztes
`finally` zurück, der Bildratenausgleich wird im `finally` beendet, die übrigen schreiben nur eigene Messungen.
Ausgeliefert, und nichts ändert sich? Möglich, wenn der nächste Absturz aus Klasse 2 oder 3 kommt; dafür die Prüfung der
Zeiger und Schleifen („Klassen 2 bis 4 über alle Änderungen seit 03af7190f“). *Vorhersage*
(`predictions/2026-11-14.json`, „hook-no-fault"): In keiner Sitzung mit Kampf steht „hook fault:"; steht eine, nennt sie
Stelle und Ausnahme, und das Spiel lief weiter.

*Ursachen, nicht nur Symptome (A798, seine Vorgabe vom 14.11.2026):* „die ausnahme verhindert ja nur das ergebnis crash.
es ist also nur symptombehandlung. ursachenforschung muss dennoch sein, damit ursachen beseitigt werden können." Ein
`catch` hält das Spiel am Leben; die Ursache bleibt. Von 154 Fangstellen in RSR schrieben am 14.11.2026 60 nur eine
Warnung ins Dalamud-Protokoll, und sein Protokoll vom 14.11.2026 führt keine einzige Warnung (Protokollstufe): Was RSR
dort abfing, blieb unsichtbar. *Gewählt:* `ExceptionTrace` meldet jede .NET-Ausnahme, die in RSRs Code entsteht – auch
eine, die später abgefangen wird –, beim ersten Mal je Ausnahmetyp, Stelle und Sitzung (zwei Typen an derselben Stelle sind zwei Ursachen): im `DefenseTrace.log` („exception: <Typ> in
<Methode> …"), das er hochlädt, und mit Stapel als Fehler im Dalamud-Protokoll, das jede Stufe zeigt. Mittel ist .NETs
`AppDomain.FirstChanceException`; ob die Ausnahme RSR betrifft, sagt der Stapel des werfenden Threads (der erste Rahmen
aus RSRs Assembly).

*Nicht RSRs Ausnahme* ist eine, deren Stapel zwischen Wurfstelle und erstem RSR-Rahmen den Rahmen eines anderen Plugins
trägt (A987). Dalamud lädt jedes Plugin in einen eigenen `AssemblyLoadContext`, Geteiltes (Dalamud, FFXIVClientStructs)
in den Standardkontext (Dalamud d0e9348, `PluginLoader`, `ManagedLoadContext`). Ein Rahmen aus einem Kontext, der weder
RSRs noch der Standardkontext ist, gehört einem fremden Plugin – samt dessen eigener ECommons-Kopie. Fall (sein
Protokoll, 29.11.2026): NoSillyReborn liegt in der Hook-Kette von `UseAction` hinter RSRs
`ActionQueueManager.UseActionDetour`; sein `EzIPC.Init` setzte nachträglich ein `static readonly`-Feld
(`FieldAccessException`), und RSR meldete das als eigenen Fehler. RSRs eigenes ECommons liegt in RSRs Kontext; eine
Ausnahme dort, die RSR auslöst, bleibt gemeldet, ebenso eine in RSRs IPC-Anbietern, die ein fremdes Plugin ruft.

*Leere Angaben eines fremden Plugins* sind kein Fehler von RSR, sondern eine Antwort „nicht gesetzt“: `Config.Get`,
`Config.Set`, `Config.SetTemporary` und `Config.Reset` antworten auf einen leeren Pfad mit „nicht gefunden“ (Upstream
54f9fb84c) und auf einen leeren Wert mit „nicht gesetzt“ (`ConfigValues.TryParse`, A1600); `OtherCommand` und
`ActionCommand` behandeln einen leeren Text wie einen Befehl ohne Angabe. Eine Ausnahme liefe sonst durch
den Aufruf in das fremde Plugin und bräche dort ab, was es gerade tut, etwa das Umstellen von RSR vor einem Kampf.

*Optionen:* (0) Nullvariante – Ursachen bleiben unsichtbar. (1) Jede der 154 Fangstellen umbauen – Merge-Logistik in
Upstreams Dateien, und eine neue Fangstelle fällt wieder heraus. (2) Gewählt: eine Stelle für alle, auch künftige.
*Kosten:* ein Stapel je geworfener Ausnahme im Prozess (alle Plugins teilen ihn), auch einer fremden, die der Melder
danach verwirft. Diese Kosten fallen außerhalb von RSRs Durchlauf an und stehen in keiner Kostenzeile. Gemessen mit der
Klasse selbst in einem Testprogramm, die Ausnahme aus einem zweiten Ladekontext (24.12.2026, A1515): 13 µs und 9 KB
bei 20 Rahmen Stapeltiefe, 18 bis 19 µs und 19 KB bei 60, 32 bis 52 µs und 40 KB bei 150; ohne Melder 1,4 bis 2,4 µs.
Wirft ein Plugin in jedem Bild einmal, sind das bei 120 Bildern je Sekunde 0,2 bis 0,6 % der Bildzeit. Spürbar, ab
rund 1 ms je Bild, wird es erst mit 20 bis 80 Ausnahmen in jedem Bild; wie oft fremde Plugins werfen, ist unbelegt.
*Verworfen:* Zahl und Zeit in die Kostenzeile zu schreiben: Sie änderten keine Entscheidung, solange die Kosten je
Ausnahme so klein sind. Den Melder bei vielen fremden Ausnahmen abzuschalten, verbärge RSRs eigene Ursachen gerade in
der Sitzung, in der vieles fehlschlägt.

*Sicherheit:* Der Melder fängt alles selbst ab und ruft sich nicht erneut auf (eine Ausnahme im Melder würde sonst
wieder gemeldet). *Vorhersage* („exception-none", `predictions/2026-11-14.json`): In einer Sitzung mit Kampf steht keine
Zeile „exception:"; steht eine, ist sie eine Ursache zum Beseitigen. Eine verweigerte Speicherung steht nicht mehr darin
(„Schreiben von Dateien: verweigert ist kein Fehler“).

*Kein Fehler ohne Fehler* (A988): Eine Fehlerzeile, die RSR schreiben lässt, obwohl nichts fehlt, ist dieselbe falsche
Spur von der anderen Seite. Fall (sein Protokoll, 29.11.2026, in allen acht Sitzungen): Beim Start meldete Dalamud
„Command /rotation not found“ und „Command /rsr not found“. `ChangeUITranslation` ruft `RSCommands.Disable()` vor dem
ersten `Enable()`, und `Disable` entfernte die Befehle ungeprüft. Es entfernt sie nur, wenn `Enable` sie angelegt hat;
das leistet Upstreams Fassung (ab85a41d0, 30.11.2026) ohne Fork-Zeile (A998).

*Klassen 2 bis 4 über alle Änderungen seit 03af7190f* (am Code geprüft, A795; Fremdquellen: ECommons 3.2.1.26, Dalamud
15.0.3.9, FFXIVClientStructs 80cb4a7b, Werkzeugquellen):
- *Ereignisquellen fangen ab:* ECommons' `ProcessActionEffectDetour` je Abonnent, Dalamuds `AddonLifecycle` je Listener
  (`InvokeListenersSafely`), `Framework.Update` je Delegat (`ProfileAndInvoke`), `UiBuilder.Draw`, die IPC über `EzIPC`
  mit `SafeWrapper.AnyException`. Eine Ausnahme dort kostet RSRs Teil für dieses Ereignis, nicht das Spiel.
- *Figuren über Bilder gehalten – ein Absturzweg (A827):* Dalamuds `IsValid()` prüft nur, ob der eigene Charakter
  geladen ist, nicht ob die Figur noch besteht, und fast jede Eigenschaft einer Figur ruft über die virtuelle Tabelle
  der Spielstruktur: `GameObjectId`, `Name`, `IsDead`, `IsTargetable`, `StatusList` und jede Wirk-Eigenschaft über
  `GetCastInfo` (Platz 80; Dalamud 43b3411, ClientStructs 80cb4a7). Dass der Speicherblock der Kampffiguren bestehen
  bleibt, schützt nicht. Fall: Absturz vom 15.11.2026, 18:54 (Build 77af8f6d6, Crucible, Ahriman-Ebenbilder):
  `GazeWatch.AddLandings` fragte eine gehaltene Figur nach `IsCasting`, zwei Sekunden nach ihrem Blick; `IsDead` lief
  noch, der Aufruf über Platz 80 nicht – der Platz gehörte inzwischen keiner Kampffigur mehr, und eine
  Zugriffsverletzung fängt .NET nicht ab. Innerhalb einer Sitzung bleibt der Speicher lesbar, die Funktionstabelle
  nicht; beim Ausloggen gibt das Spiel auch den Speicher frei, und das Lesen eines Felds der Figur (`ObjectIndex` in
  `IsCurrent`) beendete am 16.11.2026 das Spiel (A845). Die Prüfung liest deshalb nur die Tabelle.
  *Regel:* Was über ein Bild hinaus lebt und wie es gelesen wird – die Id halten und die Figur im lesenden Frame über
  die Objekttabelle auflösen, samt den abgesicherten Ausnahmen –, führt Konzept 03, „Dritte Invariante“; die Blickwache
  hält sie typsicher ein (der Blick trägt nur die Id).
- *Rekursion im Brett* (`CrucibleRoute.WorstNeedAhead`): Der Platz wurde erst nach dem Abstieg gemerkt; ein Rückweg in
  den Spieldaten (`XBMContentStageEventMap`) liefe bis zum Stapelüberlauf, den .NET nicht abfängt. Die Bretter führen
  heute nur vorwärts – darauf darf das Spiel nicht hängen. Behoben wie in der Breitensuche daneben (`Walk`, die die
  übrigen Fragen an das Brett stellt): Der Platz zählt sich selbst, bevor die Wege dahinter gesucht werden; ein Rückweg
  endet dort.
- *Fremde Plugins im Hook des Spiels:* Die Übernahme der Sperrzeit-Werkzeuge (BossModReborn per IPC, NoClippy per
  Befehl, die Modulliste des Prozesses auf XivAlexander) lief beim Gebietswechsel aus dem Bild-Hook des Aktionsmanagers.
  Ihre Ausnahmen fängt das `try` dort, nicht aber was sie an eigenen Hooks auf dieselbe Spielfunktion umschalten,
  während deren Aufruf läuft. Verlegt in `Framework.Update` (`RunOnTick`); Preis: ein Bild lang gilt nach dem
  Gebietswechsel die Feststellung des vorigen Gebiets, ob ein anderes Werkzeug die Sperre selbst kürzt.
- *Bleibt, mit Grund:* `AgentXBMPetParty.GetSyncedRank` ruft beim Betreten des Bretts native Funktionen ohne Prüfung, ob
  der Agent offen ist – der Agent besteht, solange das Spiel läuft, die Aufrufe standen schon im Lauf vom 11.11. ohne
  Absturz; was die Funktion intern liest, ist unbelegt. Fensterwerte ohne Obergrenze von Anzahl und Textlänge
  (`BestiaryTrace.Values`): Die Anzahl ist die des Spiels, das sie selbst durchläuft, und jede Seite liest `SafeMemory`;
  ein Text ohne Nullbyte über viele Seiten ist unwahrscheinlich (Schluss, nicht gemessen). Die Lücke unbeantworteter
  Anfragen (`AnimationLockTweak.NoteAnswer`) ist so groß wie die gesendeten Anfragen ohne Antwort.
- *Threads, Hooks beim Entladen, Arithmetik mit Startwerten:* ohne Befund (WarmUp-Thread in `try`, Abbruch über Token;
  jeder Hook wird beim Entladen freigegeben; `AddMargins` war die einzige ungeprüfte Rechnung mit einem Startwert).

### Texte der Spielblätter: `ToString()`, nicht `ExtractText()`

Luminas `ExtractText()` gilt ab 88c106d (24.11.2026) als veraltet, und der Prüfbau (`cloud_build.sh`) behandelt veraltete Aufrufe als Fehler: Mit der
Dalamud-Fassung, die sie mitbringt, bräche er an jedem Aufruf. RSR liest den Text eines Blatts deshalb mit `ToString()`. In der Fassung, die Dalamud
heute liefert (7.7.0, b92c0cb), ruft `ToString()` selbst `ExtractText()` auf (`ReadOnlySeStringSpan`): derselbe Text, Zeichen für Zeichen, auch mit Makros.
Der Build sperrt `ExtractText()` (`BannedSymbols.txt`), damit ein Sync keine neue Stelle hereinbringt (A1676).

### Uhren: Dauern in Weltzeit, Anzeigen in Ortszeit

*Anforderung:* Eine Dauer im Kampf hängt nicht daran, was Windows mit der Ortszeit tut. *Gegen:* die Umstellung auf Winterzeit
um 3 Uhr (Ortszeit springt eine Stunde zurück) und auf Sommerzeit um 2 Uhr (eine Stunde vor). *Für:* jeden, der in
diesen Nächten spielt. *Schaden ohne sie:* Nach dem Rücksprung gilt jede Sperre und jedes „gerade benutzt“ bis zu eine
Stunde zu lange – eine zurückgehaltene Abwehr oder Heilung bleibt zurückgehalten –, nach dem Vorsprung ist jede Frist
sofort um.

*Was gilt (A1675):*
- Jede Frist und jede Dauer rechnet mit `DateTime.UtcNow`. Sie springt an keiner Zeitumstellung.
- Was jemand liest – Uhrzeit in Fenstern und Protokollen, Dateinamen –, kommt aus `LocalClock.Now`. Kein Vergleich nutzt sie.
- `DateTime.Now`, `DateTime.Today` und `DateTimeOffset.Now` sperrt der Build (`BannedSymbols.txt`). Eine Mischung wäre
  ganzjährig um ein bis zwei Stunden falsch; bringt ein Sync eine neue Stelle mit Ortszeit, bricht der Build genau dort.
- BossModReborn führt seine Zeitpunkte auf eigener Uhr. Zu RSR kommen über die Schnittstelle nur Restzeiten in Sekunden, nie ein
  Zeitpunkt; keine Uhr von außen mischt sich also in eine Frist.
- Zeiten, die Basisklassen abgeleiteten Rotationen geben (`LastNextGCDChange`, `ActionRec.UsedTime`, `NextAct.DeadTime`),
  sind Weltzeit; `CHANGELOG.md` nennt es.

*Verworfen:* (0) warten, bis Upstream umstellt – seine Stellen sind wenige Dutzend, und der Fehler bliebe bis dahin; (B) eine eigene Uhr aus dem
Leistungszähler – sie überstünde auch eine von Hand verstellte Uhr, aber jede neue Stelle müsste sie kennen, und `UtcNow` kennt jeder. *Preis:* Jede
umgestellte Zeile in Upstreams Dateien kann einen Merge berühren.
*Falsifikation:* (1) *Kein Defekt:* `DateTime.Now` liefert die Ortszeit ohne Versatz; die Differenz zweier Werte über die
Umstellung enthält die Stunde. (2) *Option falsch, eine Stelle bleibt übersehen:* Der Compiler zählt sie, nicht die Suche. Von außen kommen nur
der Stempel von BossModReborns Einstellungen (nur auf Gleichheit geprüft) und `Framework.LastUpdate` (ebenso). (3) *Ausgeliefert, und
nichts ändert sich:* an jedem anderen Tag gewollt.

### Schreiben von Dateien: verweigert ist kein Fehler

*Lage:* RSR schreibt eine Datei zuerst neben die alte und legt sie dann darüber. Hält ein anderes Programm die alte oder
die neue Datei gerade offen – unter Windows etwa Virenscanner oder Indexer –, verweigert Windows das Ersetzen. In seinen
Spuren bis zum 16.12.2026 steht das dreimal mit Ausgang (`HitSeriesOnPlayer.json`, `TankbusterPotential.json`,
`HarmfulCastSightings.json`), jedes Mal schrieb der zweite Versuch nach einer Sekunde. RSR selbst hält die Datei nicht:
Schreiben und Zurücklesen eines Speichers laufen nacheinander auf einem Thread unter seiner Sperre, und je Datei
schreibt nur einer.

*Drei Arten von Dateien, ein Schreibweg:*
- *Einstellungen* (`RotationSolver.json`): Upstreams Ablage (7.5.8.29, `ConfigStore`). Eine Änderung wird im Spielthread
  nur vermerkt; 250 ms nach der letzten, spätestens nach 2 s, geht der ganze Stand als Text an einen Pool-Thread, der ihn
  schreibt. Eine Ausnahme beim Schreiben erreicht damit weder ein Fenster noch eine Rotation noch das Entladen. Vorher
  schrieb jeder Klick die Datei im Spielthread, und eine Verweigerung ersetzte alle Fenster durch Dalamuds Fehlerfenster
  oder brach das Entladen vor den gelernten Tabellen ab.
- *Listen, die Upstream auch führt oder die ihnen gleichen* (`SetList`, `OrderList`, `LocalFile`): Upstreams Format, eine
  Hülle aus Formatnummer und Daten; vor jedem Ersetzen bleibt der vorige Stand als `.bak`, der neue liegt zusätzlich als
  `.standard.json`. Schreibt eine Fassung vor 7.5.8.29 die Datei neu, erkennt das nächste Laden das an der fehlenden
  Hülle, holt den eigenen letzten Stand zurück und hebt die fremde Datei auf. Die fremde wird dafür kopiert, nicht verschoben
  (A1696): Scheitert das Zurückholen, liegt weiter eine Datei an ihrem Platz. Fehlte sie, gälte die Liste als gelöscht, und
  das nächste Speichern legte die leere über die letzte gute Kopie.
- *Ein Stand, der abseits des Spielthreads geschrieben wird, ist eine ganze Kopie:* Trägt eine Tabelle veränderliche Werte (Schlaf, DoT, Sichtungen), werden
  auch die Werte kopiert; sonst schriebe der Pool-Thread Zahlen, die sich beim Schreiben ändern.
- *Ein Zurücksetzen gilt als geladen* (`MarkLoaded`), auch wo die Datei beim Laden gehalten wurde: Es ist ein eigener Stand. Sonst
  käme das Zurückgesetzte mit der nächsten Sitzung wieder.
- *Gelernte Tabellen* (`LearnedFile`, `RevisedStore`): das eigene Format ohne Hülle (Konzept 13, „Stufe 1: Speicher,
  Übernahme, Sicherung“). Sie gibt es nur im Fork, sie tragen ihre Formatnummer selbst, und eine ältere Fassung liest
  darin alles Gelernte; mit der Hülle begänne sie leer.

*Optionen für die Verweigerung:* (0) Upstreams Fassung – die Einstellungen werden nach einer Verweigerung erst mit der
nächsten Änderung geschrieben, beim Entladen gar nicht, und jede Verweigerung steht als Fehler im Protokoll. (1) Die
Ausnahme fangen und wiederholen – `ExceptionTrace` sieht jede Ausnahme auch vor dem Fangen und meldet sie weiter. (2) Die
Stelle im Melder ausnehmen – dann bliebe dort auch ein echter Fehler unsichtbar. (3) Vorher prüfen, ob die Datei frei
ist – zwischen Prüfen und Ersetzen kann sie jemand öffnen. (4) Gewählt: kopieren und ersetzen über die
Windows-Funktionen `CopyFileW` und `MoveFileExW`; sie geben eine Verweigerung als Ergebnis zurück. Eine Stelle für alle
drei Arten (`FileReplace.Write`).

*Regel:*
- Jede Datei: dreimal im Abstand von einer Sekunde, immer auf einem Pool-Thread. Scheitert auch der letzte Versuch,
  bleibt der Stand im Speicher, und das nächste Speichern schreibt ihn ganz (Konzept 13, „Die Werte und ihr Schutz“).
- Beim Laden dasselbe: Eine gehaltene Datei wird dreimal gelesen. Bleibt sie unlesbar und an ihrem Platz, wird sie in
  dieser Sitzung nicht geschrieben; die Einstellungen kommen dann aus der Kopie des
  letzten geschriebenen Standes, sonst aus der des vorigen, und gelten nur für die Sitzung.
  Ohne das legte die neue Ablage bei der ersten gehaltenen Datei ohne `.bak` die Voreinstellungen über alles Eingestellte.
- Eine fehlende Liste bleibt gelöscht; ihre `.bak` bringt sie nicht zurück (Konzept 13, Regel 7). Eine unlesbare fällt
  auf den letzten geschriebenen Stand zurück (`.standard.json`), dann auf den vorigen (`.bak`), zuletzt auf die Sicherung einer Fassung vor
  7.5.8.29 (`.json.bak`).
- *Sicherung der Einstellungen:* „Backup“ und die Kopie vor dem Wiederherstellen schreiben den Stand aus dem Speicher,
  nicht die Datei; steht ein Schreiben noch aus, hielte die Datei den alten Stand. Scheitert das Schreiben der Kopie,
  sagt RSR es, statt sie zu bestätigen.
- *Wiederherstellen* (A1562): Eine Sicherung, die sich nicht lesen lässt oder keine Einstellungen enthält, ändert nichts; RSR sagt es, und die Datei bleibt,
  wo sie liegt. Sonst liefen nach „Restore configs“ lauter Voreinstellungen, bestätigt als wiederhergestellt. Eine lesbare gilt sofort, auch für die
  Optionen der laufenden Rotation und der des Inhalts: Eine Rotation hält ihre Werte in eigenen Feldern und liest sie
  sonst erst beim Jobwechsel. Dasselbe gilt nach dem Zurücksetzen aller Einstellungen.
- Die Spur nennt jede Verweigerung mit Dateiname und Windows-Fehlernummer und den Ausgang; ins Dalamud-Protokoll kommt
  nur der endgültige Fehlschlag als Warnung.

*Jede Einstellung braucht einen Bereich.* Die neue Ablage ordnet jede Einstellung einem Bereich zu (`Node`) und wirft beim
Start, wenn einer fehlt; dann gelten für die Sitzung lauter Voreinstellungen, und nichts wird gespeichert. Der Build
merkt das nicht. `settingscheck` lädt deshalb in Gate und CI das fertige Plugin außerhalb des Spiels: Jede Einstellung hat
ihren Bereich, jede Voreinstellung liegt in ihrem Wertebereich – sonst zöge das Laden sie hinein –, eine Datei der früheren
Ablage mit verstellten Werten kommt vollständig an, Schreiben und Lesen ergeben denselben Stand, und eine Datei ohne Einstellungen gilt nicht als Sicherung. Mit einer Datei als
Argument vergleicht es deren Werte vor und nach der Übernahme.

*Bilanz:* Besser: Kein Klick kostet mehr die Fenster oder ein Schreiben im Spielthread, das Entladen läuft zu Ende, ein
roter Eintrag im Protokoll ist wieder ein Fehler; eine Korrektur einer Voreinstellung erreicht jeden, der sie nie
geändert hat (Konzept 18, „Gespeicherte Werte bei einem Versionswechsel“). Schlechter: Bei einem Absturz fehlt eine
Änderung der letzten höchstens 2 s, dazu die Zeit eines ausstehenden Versuchs; ein Stand mehr je Liste auf der Platte.

*Falsifikation:*
- *Kein Defekt?* Für die gelernten Tabellen nur eine falsche Fehlerzeile; für die Einstellungen am Code belegt, im Spiel
  nicht beobachtet.
- *Falsche Option?* Eine Platte ohne Platz oder ein fehlender Ordner wirft weiter beim Schreiben der Zwischendatei; das
  wird gefangen, wiederholt und bleibt als Ausnahme gemeldet, weil es ein Fehler ist. Reißt ein Absturz das Kopieren nach
  `.bak` ab, ist nur diese Kopie unvollständig, die Datei selbst steht noch.
- *Ausgeliefert, und nichts ändert sich?* Hält ein Programm die Datei länger als zwei Sekunden, bleibt es beim Stand auf
  der Platte, bis das nächste Speichern sie erreicht; die Zeile mit „NOT written“ zeigt es.

*Protokollzeilen je Abfrage* (A1233): Die Abfrage des BossMod-Plans schrieb alle fünf Sekunden zwei Zeilen, auch ohne
geplante Aktion, und schob die Zeilen mit Inhalt aus dem Protokoll. Sie schreibt nur, wenn sich die geplanten Aktionen
ändern (`BMRPlan_IPCSubscriber`); der rohe Text steht nur bei einem Lesefehler.

### Analyzer auf Fork-Zeilen

- *Stand (gemessen am 15.11.2026 auf efa5580c5, A825, Einstellungen wie unter „Ausgangsstand der Codebasis“):* 639
  Befunde, 50 auf Fork-Zeilen (Zeilen, die `upstream/main...HEAD` hinzufügt); alle sind die unter *Bleibt* geführten
  Ausnahmen. Kein Befund mit Wirkung.
- *Behoben (am Stand vom 13.11.2026):* `MainWindow_Debug` las ein Aktionsblatt mit `GetRow`, das für eine unbekannte Id
  eine Ausnahme wirft; die Prüfung auf `null` danach war tot (CA1508) – es liest mit `GetRowOrDefault`. Versiegelt: zehn
  Fork-Klassen (CA1852); `DRK_Reborn.GroupStunRunning` statisch (CA1822); `Regex.Count` statt einer Trefferliste
  (CA1875); elf Vorbelegungen mit dem Standardwert entfernt (CA1805). Im Kampf ohne messbare Wirkung, ohne Preis.
- *Bleibt:* CA1802 in den `Configs`-Dateien – die Felder sind das Muster, aus dem der Source Generator die Einstellungen
  baut; CA1822 an `RunningSwiftGoesToRaise` – geschützte Eigenschaft, die abgeleitete Rotationen lesen; CA1819 an den
  öffentlichen Statuslisten von `StatusHelper`, dazu `PvPGuardStatuses` und `GuardWastedStatuses` – die Felder sind
  öffentliche Schnittstelle für abgeleitete Rotationen; CA1508 an `Player.Object` ist falsch positiv (`Player.Object`
  ist beim Login `null`, obwohl die Signatur es nicht sagt); CA1508 an der Abwehr gegen einen ungenannten Wert von
  `HornOrder` ist eine gewollte Abwehr; CA1852 an zwei öffentlichen Klassen, die abgeleitete Rotationen erweitern
  dürfen.
- *Nicht angefasst:* 589 Befunde auf Upstream-Zeilen (15.11.2026) und die Klone in Upstreams PvP-Rotationen – keine
  Wirkung im Kampf, jede Zeile Merge-Logistik. PvP gehört seit dem 13.11.2026 zu seinem Profil (CLAUDE.md,
  „Nutzungsprofil“); ein Klon ändert dort nichts am Kampf, Fehler darin behandelt Konzept 25. CA1851 in
  `ActionTargetInfo`: Die Folge ist an diesen Stellen schon eine Liste, der zweite Lauf kostet keine neue Auswahl.
- *Keine Prüfung in der CI:* Ein zweiter Build mit allen Regeln kostete jeden Lauf rund 40 s für Befunde ohne Wirkung im
  Kampf; die Zahlen dieses Abschnitts gelten für den genannten Stand.

### Kommentare: Wirkung statt Zuschreibung

- *Seine Vorgabe (11.12.2026):*
  „die codekommentare sind zum verständnis des codes da, was er bewirken soll, nicht für persönliche anmerkungen“.
  Regel: `.claude/rules/code.md`, „Kommentare“.
- *Befund (11.12.2026, A1051, Commit vor der Behebung):* 489 Kommentarzeilen in 179 von 707 geprüften Dateien trugen
  Zuschreibungen – „the owner's rule (29.09.2026)“ an jeder Voreinstellung, seine Notizen, Fragen und Vorschläge mit
  Datum, deutsche Zitate aus dem Gespräch, „his ACT log of …“ an Messwerten, „my“ und „I found“ für eigene
  Arbeitsschritte; im C#-Code wie in Prüfskripten, Modellen, Hooks und Workflows. Upstreams Kommentare tragen keine
  (dieselben Muster, 0 Treffer in 358 Dateien). Gelesen als persönlich: jede Zuschreibung an eine Person, Zitate aus dem
  Gespräch, seine Sitzungen und Mitschnitte als seine („his log“). Nicht persönlich und deshalb stehen gelassen:
  Verweise auf Konzept und Archiv (sie führen zur Begründung), das Datum, an dem eine Spieldatenquelle gelesen wurde (es
  sagt, welcher Stand eine Zahl trägt), eine datierte Spur als Beleg ohne Person („trace of 18.10.2026, A327“ –
  Geschichte des Gegenstands, keine Anmerkung über jemanden), „he“, „his“ für den Spieler im Spielgeschehen
  („his maximum HP“) und „the user“ für den Nutzer des Plugins oder des Hooks, wo der Code mit dessen Eingabe arbeitet
  („the user's last message“).
- *Keine Geschichte des Codes (A1803):* Ein Kommentar sagt auch nicht, was die Stelle früher tat (die Stelle „used to“ etwas, „earlier
  version“). Gefunden am 01.01.2027 an 27 Stellen des Forks, in Upstreams Code an keiner. Der Grund bleibt, als Aussage über die
  Sache: statt „fragte früher nach aktuellen LP“ steht da, warum aktuelle LP den Falschen wählen. Wer so eine Stelle liest, muss sonst erst
  trennen, was gilt und was nicht mehr. `check_code_comments.py` sperrt beide Formen; „is used to“ und eine Regel der
  Spielversionen („from an earlier version“) bleiben erlaubt.
- *Wogegen die Prüfung schützt, für wen:* Wer den Code liest – er, Autoren abgeleiteter Rotationen, Upstream bei einer
  Übernahme – sucht im Kommentar, was die Stelle bewirkt. Eine Zuschreibung ersetzt diese Erklärung
  („On by default - the owner's rule“ sagt nicht, warum der Wert im Kampf besser ist) und veraltet mit jeder neuen Angabe
  von ihm. Im Kampf ändert sie nichts; der Schaden liegt in der Pflege: Eine Stelle, deren Grund nur eine Person nennt,
  ist beim nächsten Umbau nicht prüfbar.
- *Prüfmittel:* `check_code_comments.py` in der CI: die Muster der Zuschreibung (der Eigentümer; seine Regel, Notiz,
  Frage, sein Vorschlag, Wunsch, Entscheid; seine Mitschnitte, Läufe, Sitzungen, Ergebnisse, Bilder; eine Angabe mit
  Datum wie „proposal of 06.11.2026“; „he asked“, „the user warned“ und Verwandte; „my“, „of mine“, „I found“; deutsche
  Anführungszeichen und Wörter wie „Vorgabe“) in jedem Kommentar des C#-Codes unter `RotationSolver*/` (erzeugte Dateien
  eingeschlossen, die Vorlage im Generator), in Kommentaren und Docstrings der Python-Skripte unter `.github/` und
  `.githooks/` und in den Kommentaren der Shell-Skripte und Workflows. Ein Titel in geraden Anführungszeichen mit großem
  Anfangsbuchstaben gilt als Verweis und wird vor den Mustern ausgeblendet; die Anführungszeichen eines Docstrings
  werden vorher entfernt, sonst blendete die Ausblendung jeden einzeiligen Docstring aus. Selbsttest beider Seiten: jede
  Zuschreibung wird gefunden, auch in einem einzeiligen Docstring; „his maximum HP“, „the user's own setting“, ein
  Konzeptverweis mit deutschem Titel, ein Lesedatum einer Quelle, ein Zeichenkettenliteral und Python-Daten nicht.
  *Grenze:* Eine Zuschreibung ohne Schlüsselwort („as asked on 12.10.“, „the reason is the user's“) findet kein Muster;
  eine Handsuche über den Baum mit weiteren Wörtern (user, owner, request, proposal, reported, datierte Angaben)
  ergänzte die Muster am 11.12.2026 (A1051). Die Muster lesen je Zeile: Eine Zuschreibung, die über den Zeilenumbruch
  läuft („the adaptation the user / asks for“), findet keines. Die Muster erfassen auch die Formen „the user states“,
  „the user had called“, „The user's bound“, „is the user's too“, „his ranking“ und „a figure I invented“ (17 Zeilen in
  neun Dateien, gefunden am 16.12.2026, A1076, vor allem an der Holy-Regel des Weißmagiers); der Selbsttest hält ihre
  Gegenstücke „the user set“ für einen Wert der Einstellung, „the user's enmity“ und
  „the user's single-target mitigation window“ für den Spieler im Kampf. Aufwand: ein Skript ohne Build, unter einer
  Sekunde.

### Spieldaten lesen: gemeinsame Bibliothek oder direkt

*Sein Hinweis (17.11.2026):* „entweder passt der rsr entwickler sein plugin an den gamepatch bei größeren umbauten im
spiel an, oder die entwickler von dalamud oder ecommons oder structs. da mehrere plugins auf den gemeinsamen libraries
basieren, ist eher der robuste und allgemeine teil zu bevorzugen. prüfe im loop mit antithese". Anlass: Upstream 7.5.8.4
liest die Status einer Figur direkt aus FFXIVClientStructs (`StatusHelper.GetStatuses`) statt über Dalamuds
`StatusList`.

*Grundlagen (belegt):*
- Dalamuds `StatusList` liest dieselbe Struktur über dieselbe Bibliothek (`StatusManager`, `NumValidStatuses`; Dalamud
  43b3411, `StatusList.cs`) und legt je Zugriff ein Objekt für die Liste und eines je Status an (`new Status(address)`).
- Speicherabstände stehen in keinem der beiden Wege in RSR; der JIT liest sie aus der geladenen ClientStructs. Die
  Verschiebung von `NumValidStatuses` mit 7.2 (0x2E8 → 0x3D8, ClientStructs 9cdd35dd, 25.03.2025) traf beide Wege gleich
  und keinen davon.
- Was nur den direkten Weg trifft, sind umbenannte oder entfernte Member: `Status.SourceId` wurde am 25.07.2025 zum
  Fehler erklärt und am 10.08.2025 entfernt (ClientStructs 76f44d77, 4a5ebdf0), nach Monaten als Warnung; Dalamuds
  `IStatus.SourceId` blieb. Ein Plugin, das das Feld direkt las, fiel nach dem Dalamud-Update bis zum Neubau aus.
- RSR hängt schon heute direkt an ClientStructs: 97 Dateien, 63 davon vom Fork (gezählt 17.11.2026).

*These (sein Hinweis):* Der allgemeine Teil wird von den Bibliotheken für alle Plugins nachgezogen, also ist er der
robustere. Für Umbenennungen zwischen zwei RSR-Builds trifft das zu (Beleg `SourceId`).
*Antithese 1 – Kosten je Frame:* Dalamuds Weg legt bei jeder Statusprüfung Objekte an; RSR prüft Status hunderte Male je
Frame (A325). Das ist Speicherbereinigung im Spielthread (`code.md`, „Struktur und Kosten“). Wie viel davon die
Statusprüfung trägt, ist nicht gemessen (unbelegt; Upstream nennt
„drastically improved performance … on larger pulls and weaker hardware“ ohne Zahl).
*Antithese 2 – das Risiko ist angekündigt und abgedeckt:* ClientStructs entfernt einen Member erst nach einer Zeit als
Warnung. Er baut den Branch vor dem Spielen; ein entfernter Member wird dann ein Fehler beim Bauen, nicht im Kampf –
sofern Dalamud nicht erst danach aktualisiert wird [Schätzung: Der Launcher aktualisiert Dalamud beim Start des Spiels,
nach seinem Bau]. Der Abgleich mit Upstream prüft die Referenzen gegen die laufende Dalamud-Fassung (Skill
`upstream-sync`, `refscan`).
*Antithese 3 – Logistik:* Zurück zu Dalamuds Weg hieße, Upstreams Kerndatei dauerhaft abweichend zu führen; jeder Sync
brächte Konflikte an derselben Stelle.
*Ergebnis:* Upstreams direkter Weg bleibt, eingeschränkt auf die zentrale Stelle: Status liest der Fork nur über
`StatusHelper` (dort `GetStatuses`), nicht mit eigenen ClientStructs-Zugriffen in Regeln, damit eine Umbenennung an
einer Stelle zu beheben ist. Seine These gilt, wo der allgemeine Weg nichts kostet: Für jeden neuen Zugriff auf
Spieldaten nimmt der Fork zuerst Dalamud oder ECommons, ClientStructs nur, wo es dort keinen Weg gibt oder er je Frame
anlegt.
*Preis:* Entfernt ein Dalamud-Update einen genutzten Member, fällt die Statusprüfung aus, bis RSR gegen die neue Fassung
gebaut ist – für Nutzer eines fertigen Releases bis zum nächsten Release, bei einem eigenen Bau vor dem Update bis zum
nächsten Bau; dasselbe gilt heute schon für jeden der übrigen ClientStructs-Zugriffe.

### Übersetzungen: jeder heutige Text in jeder Sprache

*Sachstand:* Die Oberfläche zeigt eine Übersetzung nur, wenn sie zum heutigen englischen Text im Code gehört. Zwei Quellen
liefern sie: `Localization/<Sprache>.json` von Upstream, geführt nach Schlüssel, und `Localization/Fork/<Sprache>.json` des
Forks, geführt nach dem englischen Text selbst. Der Fork deckt, was Upstream nicht übersetzt hat, was er geändert oder
neu geschrieben hat und was an Upstreams Übersetzung falsch ist; sein Eintrag geht vor.
*Grund:* Der Text einer Einstellung sagt, was RSR im Kampf tut. Wer ihn nicht versteht oder die Übersetzung eines alten
Textes liest, stellt etwas anderes ein, als er meint.
*Befund (22. und 23.12.2026):* `de.json`, `fr.json`, `ja.json`, `ko.json` und `zh-Hant.json` tragen für jeden Schlüssel den
englischen Text; niemand hat sie übersetzt. Die Namen der Rotationsoptionen und ihre Hinweise erfasste die Übersetzung
gar nicht, ebenso fest im Code stehende Fenstertexte. Mit deutscher Dalamud-Sprache (`UiLanguage` ab Werk `Auto`) verdeckte
die englische Kopie außerdem 20 vom Fork geänderte Texte.
*Regel:*
- `LocalizationGenerator` nimmt einen Eintrag von Upstream nur auf, wenn der Schlüssel im Code steht, sein Text in
  `en.json` dem des Codes gleicht und die Übersetzung nicht der englische Text selbst ist.
- Darüber legt er den Eintrag des Forks, dessen Schlüssel der heutige englische Text ist. Ändert sich der Text, passt der
  Eintrag nicht mehr, und die Prüfung verlangt einen neuen; eine alte Übersetzung kann nicht stehen bleiben. Derselbe Text
  an mehreren Stellen braucht einen Eintrag.
- *Der Text des Forks geht vor, auch wenn Upstream später selbst übersetzt.* Eine Lieferung von Crowdin wird Text für Text
  verglichen; ist dort einer besser, wandert er in die Datei des Forks. Grund: Crowdin liefert auch ungeprüfte
  Maschinentexte. Von den 105 japanischen vom 28.12.2026 war keiner besser, mehrere sind falsch (A1602): „für die
  Wiederbelebung aufheben“ wurde „für die Gehaltserhöhung aufheben“, die Vorlaufzeit vor einem Tankbuster trägt den
  Hinweis für gruppenweiten Schaden, „auf beide Tanks“ heißt „auf den Haupttank“, und Aktionen tragen Namen, die der
  japanische Client nicht kennt.
- Die Warnung RS008 nennt je Sprache, wie viele Texte keine Übersetzung haben, wie viele Einträge zu keinem Text mehr
  gehören und wo Platzhalter (`{0}`) oder Zeilenumbrüche abweichen. `cloud_build.sh` macht sie zum Fehler und lässt davor
  ihren Selbsttest laufen (`Localization/Fork/SelfTest.cs`); ausgenommen ist `main`, das Upstreams neue Texte erst
  aufnimmt (`RSR_TEXTS_MAY_LACK_TRANSLATION`, gesetzt vom Pre-Push-Gate und von `build.yaml`). Ob eine Übersetzung den
  Text richtig wiedergibt, prüft sie nicht; das leistet nur das Gegenlesen.
- Ein Text mit `NotLocalized` bleibt englisch und braucht keinen Eintrag. Upstream setzt es an den Debug-Reiter mit seinen
  Einstellungen und an Befehle, deren Hinweis kein Fenster zeigt (A1598). Der Debug-Reiter schreibt seinen ganzen Inhalt
  englisch; eine übersetzte Überschrift darüber hülfe niemandem.
- Optionen der Rotationen (`RotationConfig`, Name und Hinweis) sind Texte wie jede Einstellung, mit dem Schlüssel aus Typ
  und Eigenschaft. Eine Rotation aus einer fremden Bibliothek zeigt ihren eigenen Text, weil eine gleichnamige sonst eine
  Übersetzung bekäme, die nicht zu ihr gehört.
- Spielbegriffe – Aktionen, Status, Inhalte – tragen den Namen des Clients dieser Sprache aus den Spielblättern; gibt es
  für eine Sprache kein zugängliches Blatt, bleibt der englische Name stehen, wo kein Beleg vorliegt. Ein erfundener Name
  wäre im Spiel nicht zu finden.
*`en.json` bleibt Upstreams Fassung,* weil sie das einzige Zeugnis davon ist, aus welchem Text Upstream übersetzt hat: Neu
erzeugt gliche jeder Eintrag dem Code, und die alten Übersetzungen stünden wieder da. Es bezeugt den Text, nicht die
Richtigkeit: 88 chinesische Einträge zu unverändertem Text waren falsch oder überholt (falsche Aktionsnamen, eine
fehlende Bedingung) und stehen berichtigt in der Datei des Forks. Die Warnung RS005, die das
Neuerzeugen verlangt, ist deshalb im Projekt abgestellt (`NoWarn` in `RotationSolver.csproj`); was sie anzeigte, behandeln
Regel und RS008. Der Fork speist kein Crowdin.
*Optionen:* (0) Nullvariante: fünf Sprachen bleiben englisch. (1) Die Dateien von Upstream füllen: Jede Lieferung von
Crowdin überschreibt sie oder wird zum Konflikt, und Fork-Texte haben dort keinen Schlüssel. (2) Eigene Dateien nach
Schlüssel, dazu der englische Text zum Vergleich: braucht zwei Angaben je Eintrag und eine Prüfung mehr; gleiche Texte
stünden mehrfach. (3) Gewählt: eigene Dateien nach dem englischen Text. Der Text ist zugleich Schlüssel und Zeugnis, woraus
übersetzt wurde, und Upstreams Dateien bleiben unberührt. (4) Übersetzung zur Laufzeit durch einen Dienst: schickte Texte
nach außen und bräuchte Netz.
*Falsifikation:* Kein Defekt? Widerlegt am Vergleich der Dateien. Option falsch, weil eine falsche Übersetzung schlechter ist
als der englische Text? Das gilt für jeden Eintrag einzeln; deshalb Namen nur aus Blättern, Platzhalter geprüft, jede
Sprache gegen den englischen Text gegengelesen. Ausgeliefert, und nichts ändert sich? Es wirkt nur, wenn die Dalamud-Sprache
oder `UiLanguage` auf der Sprache steht; geprüft an der erzeugten Tabelle.
*Preis:* Jeder neue oder geänderte Text braucht vor dem Push einen Eintrag je Sprache. Kein Muttersprachler hat die
Übersetzungen gelesen; ein holpriger Satz bleibt möglich. Längere Namen brechen in ihrer Zeile um, und ein Bedienelement,
neben dem zu wenig Platz bleibt, rückt darunter (`M3SettingRow.Begin` in RebornMaterial).

**Texte, die ein Fenster selbst zeichnet** (A1305). Einführung, Knöpfe, Rubriken, Tooltips und Meldungen standen als
englische Zeichenketten im Aufruf, der sie zeichnet; kein Schlüssel nannte sie, also konnte keine Datei sie übersetzen.
- *Regel:* Ein fester Text steht als `Loc.Text("…")` im Aufruf. Der Generator sammelt jedes dieser Argumente als Text der
  Oberfläche; Schlüssel ist der englische Text selbst. Von da an gilt alles Obige: Fehlt eine Übersetzung oder ist ein
  Eintrag übrig, bricht der Build ab. Werte stehen als Platzhalter darin, damit die Sprache ihre Stelle im Satz
  bestimmt.
- *Einmal angelegte Listen* (Knöpfe, Reiter, Schritte der Einführung) hält `PerLanguage<T>`: Es baut die Liste beim ersten
  Lesen und neu, sobald die Sprache wechselt. Grund: Eine beim Laden übersetzte Liste bliebe in der Sprache des Starts,
  wenn jemand sie im Spiel umstellt; eine je Bild gebaute legte im Kampf Speicher an.
- *Etwas anderes als ein fester Text im Aufruf* meldet der Generator als Fehler (RS009): Er könnte es nicht sammeln, und der
  Text bliebe still englisch.
- *Umfang:* Fenster, Tooltips, Knöpfe, die Eingabehilfen, Meldungen im Chat, Einblendungen, die Zeile in der Serverleiste
  und die Benachrichtigungen. Zustand, Zielart und Sonderbefehl heißen überall gleich, weil Fenster, Serverleiste und
  Chat denselben Text lesen.
- *Was englisch bleibt, mit Grund:*
  - Diagnosefenster, Debugseite und die Werteliste einer Aktion im Debugmodus: Ihre Zeilen nennen Bezeichner des Codes
    und gehen so in Fehlerberichte.
  - Die Statuszeilen, die eine Rotation über sich ausgibt, auch die Dienstrotationen: Sie nennen ihre Werte mit den Namen
    aus dem Code und dienen dem, der an der Rotation arbeitet.
  - Fehlermeldungen, die den Text einer Ausnahme tragen, und die Antworten von `/rotation cfg`: Wer sie weitergibt, muss
    im Quelltext danach suchen können.
  - Die Warnung, dass die Einstellungsdatei nicht lesbar war: Die Sprache steht in eben dieser Datei.
  - Die Versionsnotizen, die Upstream je Release neu schreibt; Namen von Plugins, Unterstützern und Chatbefehlen; der Name
    eines Fensters, unter dem Dear ImGui seinen Platz speichert.
  - Texte, die RebornMaterial selbst zeichnet und nicht als Parameter annimmt, etwa der Zurücksetzen-Hinweis an einem
    Regler oder „No matches“ in einer Auswahlliste: Die Bibliothek kommt fertig gebaut und kennt keine Sprache. Was sie
    annimmt – Suchhinweis, Schließen, Kopieren, die Knöpfe der Titelleiste –, ist übersetzt.
  - Die Gründe, mit denen BossModReborn eine Gattung verlangt: Sie kommen als fertiger englischer Text aus dessen Modulen.
- *Ein Wort, zwei Bedeutungen:* Der Schlüssel ist der englische Text; steht er für zweierlei, bekommt eine Stelle einen
  eigenen Text. So heißt der Knopf der Einführung „Previous“, weil „Back“ den Schritt nach hinten im Kampf meint, und
  die Spalte der Statuswirkung „Status effect“, weil „Status“ der Zustand einer Rotation ist. „Auto“ bleibt in jeder
  Sprache ein Wort für Seite und Betriebsart, wie im Englischen.
- *Verweise:* Nennt ein Text einen Knopf oder eine Rubrik, trägt er deren übersetzten Namen. `check_ui_texts.py` prüft das
  im Englischen für zitierte Einstellungen; in den Übersetzungen hält es nur das Gegenlesen.
- *Rubriksymbole:* `CollapsingHeaderGroup` merkt sich je Symbol die Frage nach dem Titel, nicht den Titel. Sonst fände es
  nach einem Sprachwechsel im Spiel kein Symbol mehr, bis zum Neustart.
- *Grenze:* Die Zustandszeile der Serverleiste entsteht beim Wechsel des Zustands; nach einem Sprachwechsel steht dort bis
  zum nächsten Wechsel das Wort der alten Sprache.
- *Neue Texte aus einem Sync:* `check_ui_texts.py` liest die Zeichenaufrufe der Fenster, Befehle und Einblendungen und
  meldet jeden festen Text, der nicht über `Loc` geht; was englisch bleibt, steht mit Grund in `ui_texts.json`. Ohne
  diese Prüfung kämen mit jedem Upstream-Fenster neue englische Texte hinzu, die kein Build
  bemerkt.
- *Optionen:* (0) Nullvariante: Wer Deutsch einstellt, bekommt eine deutsche Einstellungsliste unter einer englischen
  Einführung. (1) Jeden Text in die Aufzählung `UiString` umziehen, wie Upstream es tut: zwei Stellen je Text, und der
  Aufruf sagt nicht mehr, was dort steht. (2) Aufrufe beim Übersetzen des Codes abfangen (Interceptors): keine
  geänderte Zeile bei Upstream, aber nur für Aufrufe mit festem Text, nicht für Listen und Datensätze; zwei Wege
  nebeneinander. (3) Erst beim Zeichnen nachschlagen, ohne Kennzeichnung im Code: Der Generator sähe nicht, was ein
  Text der Oberfläche ist, und die Prüfung auf Vollständigkeit entfiele. (4) Gewählt.
- *Preis:* Jede geänderte Zeile in Upstreams Fenstern ist Merge-Logistik. Ändert Upstream eine davon, entsteht ein Konflikt
  genau dort, wo die Übersetzung ohnehin neu zu machen ist.
- *Falsifikation:* Kein Defekt? Widerlegt: Die Texte stehen in keiner Datei. Option falsch, weil Deutsch länger ist und
  Knöpfe abschneidet? Knöpfe, Kacheln, Reiter und Mindestbreiten rechnen mit der gemessenen Textbreite und
  wachsen mit; nur die Überschrift des Fensters für abgefangene Aktionen lief links hinaus und beginnt jetzt am Rand. Ausgeliefert, und nichts ändert sich? Mit Dalamud auf Englisch ist das gewollt.

**Begründungen, die Fenster und Protokoll zugleich tragen** (A1306). Warum ein Weg, ein Zelt, ein Kauf, ein Schatz, eine
Beute, eine Formation oder ein Zauberset empfohlen wird, entsteht in der Rotation und geht an zwei Leser: an das Fenster
und an `DefenseTrace.log`. Das Fenster soll die Sprache des Spielers zeigen; das Protokoll bleibt englisch, weil
`evaluate_predictions.py` und jeder Vergleich zwischen zwei Mitschnitten feste Worte brauchen.
- *Regel:* Eine solche Begründung ist ein `Phrase`, geschrieben als `Loc.Say($"…")`. Er behält den Satz und seine Werte
  getrennt: `ToString()` gibt Englisch, `Shown` die Sprache der Oberfläche. Ein `Phrase` in einem anderen wird mit
  übersetzt; `+` hängt Satzteile aneinander.
- *Schlüssel* ist wieder der englische Satz, mit Platzhaltern an der Stelle der Werte. Der Generator liest ihn aus dem
  eingesetzten Text im Code, die Laufzeit bildet ihn aus denselben Teilen; so bleibt der Satz im Code lesbar, wie er war.
- *Sicherung:* Ein Fenster nimmt nur Text an, kein `Phrase`; wer `Shown` vergisst, baut nicht. Ein Text ohne festen Satz
  bricht den Build ab (RS009), eine fehlende Übersetzung ebenso (RS008).
- *Namen aus dem Spiel*, die RSR englisch führt – Begleiter, Element, Status und Gegenstände aus Wirktexten –, stehen im
  Protokoll englisch und im Fenster so, wie der Client sie schreibt (`Phrase.Named`). Angebote des Ladens und die Boni
  der Wertung stehen in beiden, wie der Client sie nennt; die Vorhersagen lesen sie im Protokoll des deutschen Clients.
- *Beugung deutscher Gegnernamen* (A1354): Das deutsche Blatt schreibt die Endung als Marke, „recht[a] Klaue“, und der Client
  setzt sie im Satz ein. Die ersten 15.000 Namen tragen rund 5.000 solcher Marken (xivapi v2, 23.12.2026), in der Großen Maskerade 9 von 62.
  Ein Fenster zeigt den ersten Fall: `[a]` wird nach dem Geschlecht des Blatts (`Pronoun`) zu „er“, „e“, „es“, hinter dem
  Artikel zu „e“; `[t]` wird der Artikel, „Gogo der Mime“; `[p]` entfällt. Eine Stelle für alle Fenster: `EnemyNames.Shown`.
  Andere Sprachen tragen solche Marken nicht; das Protokoll liest denselben Namen.
- *Umfang:* Weg, Zelt, Futter, Schatz, Beute, Laden mit Verkäufen und Maßstab, Formation mit Größe, Ziel und Status,
  Brettstart, Karneval-Status und die Punkte des Karnevalfensters. Englisch bleiben darin die Gründe, mit denen BossModReborn eine Gattung verlangt, und
  Wirkungen eines Gegenstands, die RSR nicht wägt: Beide kommen als fertiger englischer Text
  an. Die Gründe für eine Aktion im Kampf stehen nur im Protokoll und bleiben Zeichenketten.
- *Kosten:* Der Satz wird erst gebildet, wenn ihn jemand liest. Die Suche nach dem besten Einkauf bewertet viele
  Angebote und zeigt wenige; bisher formte sie jeden Satz aus.
- *Optionen:* (0) Nullvariante: Die Empfehlung steht deutsch da, ihr Grund englisch; wer kein Englisch liest, folgt ihr
  blind oder gar nicht. (1) Beide Fassungen als zwei Zeichenketten bauen: doppelter Aufwand je Stelle und zwei Texte, die
  auseinanderlaufen. (2) Das Protokoll in der Sprache des Spielers schreiben: Die Vorhersagen träfen in fünf Sprachen
  nicht. (3) Den fertigen englischen Satz beim Anzeigen zurück in Satz und Werte zerlegen: mehrdeutig, sobald zwei Sätze
  gleich beginnen. (4) Gewählt.
- *Preis:* Ein Satz aus mehreren Teilen behält die englische Reihenfolge der Teile. Die Teile sind deshalb ganze
  Halbsätze, keine einzelnen Wörter; wo Einzahl und Mehrzahl sich unterscheiden, stehen zwei Sätze.
- *Falsifikation:* Kein Defekt? Widerlegt: Die Fenster zeigen den Text der Rotation. Option falsch, weil das Protokoll
  sich ändert? Der englische Text entsteht aus demselben Satz und denselben Werten; `Localization/Fork/SelfTest.cs` hält
  die Schlüssel von Generator und Laufzeit gegeneinander. Ausgeliefert, und nichts ändert sich? Dann fände die Laufzeit
  den Schlüssel nicht – dafür steht derselbe Selbsttest.

## Prüfmittel: was gemessen bleibt und was es kostet

### Ein Source Generator, der nicht läuft

Die Aufzählungen `ActionID`, `StatusID`, `NPCName`, die Aktionen jeder Basisklasse samt ihrer `Modify…`-Methoden und die
Einstellungen in `Configs` erzeugt `RotationSolver.SourceGenerators` beim Übersetzen. Lädt der Compiler den Generator
nicht, fehlen sie alle. Der Build meldet dann tausende Folgefehler (CS0759, CS0103, CS0246, CS0115, CS0535), und die
Ursache steht nur als Warnung dazwischen: CS8032 (keine Instanz), CS9057 (Generator verlangt einen neueren Compiler),
CS8784 und CS8785 (Generator scheitert). Ein Fehler im Generator selbst steht dagegen als
`#error Source generation failed` im Code (`StaticCodeGenerator.Execute`).

*Gilt:* `RotationSolver.csproj` behandelt CS8032, CS8784, CS8785 und CS9057 als Fehler: Lädt oder läuft ein Generator
nicht, steht die Ursache als Fehler da, nicht als Warnung zwischen tausenden Folgefehlern; das trifft auch die fremden
Analyzer (BannedApiAnalyzers), die sonst still nichts prüften. Die Eigenschaft `RoslynVersion` hält Generator und
Compiler auf derselben Fassung. Fall, Optionen, Preis und Rückbau folgen.

*Fall* (15.12.2026, A1071): Sein Build in Visual Studio 2026 endete mit 877 × CS0759, 539 × CS0115, 429 × CS0103 und 161
× CS0246, ohne `#error`. Der Generator lief also gar nicht. Sein letzter erfolgreicher Build war 1e910399c (14.12.2026);
seither ist am Generator und an seiner Einbindung nichts geändert (`git diff 1e910399c` über
`RotationSolver.SourceGenerators/`, `RotationSolver.csproj` bis auf RebornMaterial, `Directory.Build.props` bis auf die
Version). Derselbe Baum baut im Linux-Container mit .NET SDK 10.0.405 in Debug und Release über die Projektmappe ohne
Fehler. Ein Compiler älter als Roslyn 5 scheidet aus: Dalamud.NET.Sdk 15 setzt C# 14, und ein älterer hätte CS1617
gemeldet. Mit CS9057 als Fehler nannte sein nächster Build die Ursache (15.12.2026, 21:23): Der Generator verweist auf
Compiler 5.13.0.0, Visual Studio 2026 führt 5.12.0.0 aus. `RotationSolver.SourceGenerators.csproj` nannte
`Microsoft.CodeAnalysis.CSharp` 5.0.0; NuGet liest eine Version ohne Klammern als Untergrenze. Im Container löste sie
auf 5.0.0 auf (Verweis des gebauten Generators: `Microsoft.CodeAnalysis` 5.0.0.0), auf nuget.org gab es 5.12.0 und
5.13.0. Bei ihm wurde also eine höhere Fassung gewählt; ob aus einer Paketquelle ohne 5.0.0 oder einer Änderung seiner
Projektdatei in Visual Studio, ist unbelegt.
*Gebaut, auf seine Vorgabe (15.12.2026, A1073: „sorge dafür, dass mit 5.13 alles läuft“):* Eine Eigenschaft
`RoslynVersion` in `Directory.Build.props` nennt eine Fassung für zwei Pakete: `Microsoft.CodeAnalysis.CSharp`, gegen
das der Generator gebaut wird, und `Microsoft.Net.Compilers.Toolset`, dessen Compiler `RotationSolver.csproj` statt des
mitgebrachten von Visual Studio oder SDK nutzt. Der Compiler, der den Generator lädt, hat damit überall genau die
Fassung, auf die der Generator verweist: mit SDK 11.0.101 (eigener Compiler 5.12), mit SDK 10.0.405 (5.9) und in der CI;
in Visual Studio 2026 (eigener Compiler 5.12) ebenso: Das Paket wählt unter dem MSBuild von Visual Studio seinen
eigenen Compiler (`Microsoft.Net.Compilers.Toolset.props`), und seine Spur vom 18. bis 22.12.2026 trägt zwei Builds mit
dieser Einstellung (5b45834cd, 34201546a), die ohne laufenden Generator nicht entstanden wären. Die Klammern halten beide genau; fehlt
eine in den Paketquellen, bricht die Wiederherstellung mit NU1102, statt still eine andere zu nehmen. Welche Fassung
gilt, hält „Abhängigkeiten auf dem neuesten Stand“. Gemessen (15.12.2026): Mit `RoslynVersion` 5.13.0 baut der Baum mit
SDK 10 in Release und mit SDK 11 in Release und Debug ohne Fehler, `csc.dll` kommt aus dem Paket, der Generator verweist
auf `Microsoft.CodeAnalysis` 5.13.0.0. Ohne das Compilerpaket meldet derselbe Build CS9057 gegen Compiler 5.9.0.0.
*Verworfen:* (0) den Generator auf der Fassung von Upstream (5.0.0) lassen oder genau darauf festlegen – das
widerspricht seiner Vorgabe, die neueste Fassung zu nutzen, und die Festlegung auf genau 5.0.0 behob CS9057 bei ihm
nicht (C254); (a) offene Fassungen (`*`) – die Lock-Datei hielte das Compilerpaket fest, der Generator stiege ohne sie,
und CS9057 käme zurück. *Ausgeliefert, und nichts ändert sich:* wenn seine Projektdatei lokal geändert ist oder er vor
dem Abgleich baut. *Preis:* Das Compilerpaket ist laut seiner Beschreibung für schnelle Korrekturen gedacht; als
Dauerlösung für einen neueren Compiler unter älterem MSBuild unterstützt Microsoft es ausdrücklich nicht
(„can and will break on a regular basis“, Paketbeschreibung 5.13.0, gelesen 15.12.2026). Werkzeuge, die den Generator
mit eigenem Roslyn laden, sehen ihn nur, wenn ihr Roslyn mindestens so neu ist: Der Editor von Visual Studio nutzt für
IntelliSense seinen eigenen Compiler; [Schätzung: Bis Visual Studio selbst `RoslynVersion` mitbringt, lädt er den
Generator dort nicht und unterstreicht erzeugte Member, obwohl der Build gelingt.] csharp-ls 0.30.0 bringt Roslyn 5.12:
Mit dem Generator für 5.13 bleibt der Hover auf `ActionID.SwiftcastPvE` in einer Rotation leer, mit dem für 5.12 zeigt
er den erzeugten Text (gemessen 16.12.2026, A1075). `lsp_query.py` baut den Generator deshalb für seinen Lauf gegen die
Roslyn-Fassung von csharp-ls. Ein Symbol, das nur der Generator anlegt, findet die Symbolsuche von csharp-ls nie (`refs`
und `hover` über den Namen); seine Verwendungen sucht man als Text. Hebt Upstream seine Fassung (5.0.0 seit c79f584a5,
Stand `upstream/main` 2141ce16d, 15.12.2026), steht der Konflikt in der Zeile des Generators. *Rückbau:* Bringen Visual
Studio und das SDK der CI selbst mindestens `RoslynVersion` mit, entfällt das Compilerpaket.
*Preis der Fehlerstufe:* Ein Analyzer, der nur für eine neuere Compilerfassung gebaut ist, hält den Build an, statt
still zu fehlen.

### Abhängigkeiten auf dem neuesten Stand

*Anlass, seine Vorgabe (15.12.2026, A1073):*
„wenn ein neues compilerpaket kommt und ein neuer generator, sind diese zu nutzen“;
„updates kommen nicht ohne grund. entweder feature erweiterungen oder fehlerbeseitigungen. das ist zu nutzen“. Das
Beispiel nennt Compiler und Generator; der Grund gilt für jede Abhängigkeit des Builds.
*Anforderung:* Jede Abhängigkeit, die das Repository mit Fassung nennt, steht auf der neuesten stabilen Fassung ihrer
Quelle: jedes NuGet-Paket und MSBuild-SDK einer Projektdatei, jedes Paket eines Dateiskripts (`#:package` in
`Localization/Export.cs`), der Kanal des .NET SDK in `cloud_build.sh` und in `setup-dotnet` der Workflows, jede Action
der Workflows mit ihrer Hauptfassung, eine an einen Commit gebundene mit ihrer vollen Fassung und dem Commit dazu. Eine Vorabfassung zählt nicht: Sie ist vom Hersteller als unfertig gekennzeichnet.
Was ohne Fassung läuft (`imgui-bundle` des Fenstermodells, csharp-ls in `lsp_query.py`), holt bei jedem Lauf die
neueste.
*Gebaut:* `check_package_updates.py` misst jede dieser Angaben gegen nuget.org, den Freigabeindex von .NET und die Tags
der Action, und jede `packages.lock.json` gegen ihre Projektdatei (die Wiederherstellung läuft im Gate, in
`build.yaml` und in `publish.yaml` gesperrt: Passt die Lock-Datei nicht, schlägt schon der Push fehl, nicht erst das Release). Eine Eigenschaft wie `RoslynVersion`, die mehrere Pakete lesen, hält es
auf der neuesten Fassung, die alle haben. Ein Dateiskript, das ein Paket einer solchen Eigenschaft liest, muss deren
Fassung nennen: `Export.cs` bindet den Generator ein, und zwei Fassungen von Roslyn in einem Lauf scheitern mit CS1705
(gemessen 16.12.2026: Mit `RoslynVersion` 5.13.0 und `#:package Microsoft.CodeAnalysis.CSharp@5.0.0` lief der Export
nicht). Es läuft in `build.yaml` und damit im Pre-Push-Gate: Erscheint eine neue Fassung, nimmt kein Push sie aus, bis
sie eingetragen, gebaut und geprüft ist. Eine unerreichbare Quelle nennt es als nicht gemessen, ohne den Lauf scheitern
zu lassen; ein Ausfall von nuget.org sagt nichts über das Repository. Selbsttest beider Seiten: ältere Fassung, älterer
Kanal, ältere Action, falscher Eintrag der Lock-Datei werden gemeldet; die aktuelle Fassung, eine neuere Vorabfassung,
eine Eigenschaft, deren neuere Fassung nur eines ihrer Pakete hat, und eine unerreichbare Quelle nicht; ein Skriptpaket
wird gegen seine Eigenschaft oder die neueste Fassung gemeldet, eines auf ihr nicht. Gegenprobe am Stand vor der
Umstellung (15.12.2026): gemeldet wurden `Microsoft.CodeAnalysis.CSharp` 5.0.0 statt 5.13.0, der SDK-Kanal 10.0 statt
11.0 in beiden Workflows und `actions/checkout@v6` statt v7; am 16.12.2026 nach der Erweiterung `Export.cs` mit 5.0.0
statt 5.13.0 und ECommons 3.2.1.28 statt 3.2.1.30.
*Grenze, technisch:* Das Plugin zielt auf `net10.0`, weil Dalamud .NET 10 ausführt; das SDK 11 baut dieses Ziel, und
`cloud_build.sh` holt die Laufzeit 10 für die eigenen Werkzeuge daneben (`refscan`, `revision_harness`). Eine neue
Fassung von ECommons, RebornMaterial oder Dalamud.NET.Sdk kann gegen eine andere Dalamud-Fassung gebaut sein und braucht
deshalb `refscan`; das läuft nach jedem Build im Pre-Push-Gate und in `build.yaml` („Referenzen fertig gebauter
Bibliotheken gegen Dalamud“).
*Gleichnamige Methoden:* Eine neue Erweiterungsmethode der Bibliothek kann einen Aufruf in RSR umlenken, ohne dass der
Build es meldet. Sie tut es nicht, wo der Typ eine passende eigene Methode hat, denn C# nimmt diese zuerst. So liegt es
bei `AddOrUpdate`, das ECommons 3.2.1.32 für jedes Wörterbuch mitbringt: `SleepInterruptWatch` und `OwnHitWatch` zählen
mit der eigenen Methode von `ConcurrentDictionary`, die eine Funktion statt nur eines Werts nimmt. Vor dem Eintragen
einer Fassung wird deshalb ihr Unterschied im Quelltext gelesen und jede neue öffentliche Methode in RSR gesucht.
*Begründete Ausnahme* (A1516): Eine neue Fassung, die nicht baut oder ein Dalamud verlangt, das beim Spieler noch nicht
läuft, ist keine Verbesserung für ihn: Eingetragen lädt RSR bei ihm nicht; nicht eingetragen sperrte sie jeden Push,
auch eine dringende Korrektur einer Kampfregel [Schätzung: Ein neues Dalamud.NET.Sdk erscheint um den Patchtag, die
Verteilung, gegen die gebaut wird, kann Tage später folgen]. Eine solche Fassung steht deshalb in
`package_exceptions.json` mit Abhängigkeit, abgelehnter Fassung, der Dalamud-Fassung, an der sie scheiterte, und dem
technischen Grund; hier im Abschnitt steht sie mit Name, Fassung und Grund. Das Prüfskript nennt sie, statt zu sperren.
Die Ausnahme endet von selbst: Erscheint eine andere neueste Fassung oder eine andere Dalamud-Verteilung, sperrt es
wieder, und die Fassung wird erneut versucht; ist die Abhängigkeit nicht mehr zurück, verlangt es, den Eintrag zu
entfernen. Ohne Grund oder ohne Stelle hier gilt sie nicht. Derzeit besteht keine Ausnahme.
*Optionen dazu:* (0) keine Ausnahme – der Push bliebe gesperrt, und der einzige Ausweg wäre, die Prüfung zu umgehen. (1)
eine Ausnahme mit Ablaufdatum – das Datum sagt nichts darüber, ob die Fassung jetzt läuft. (2) gewählt: gebunden an die
abgelehnte Fassung und die Dalamud-Verteilung, weil nur ein Wechsel von einem der beiden das Ergebnis des Versuchs
ändern kann. *Preis:* Scheitert eine Fassung aus einem Grund im Code von RSR, bleibt die Ausnahme stehen, bis eine neue
erscheint; das Prüfskript nennt sie so lange bei jedem Push.
*Preis:* Eine neue Fassung kann Verhalten ändern oder brechen; Build, Prüfungen und `refscan` fangen, was übersetzt oder
verweist, nicht was erst im Spiel anders wirkt. Hebt Upstream eine Fassung anders, steht der Konflikt in der einen
Zeile.

### Referenzen fertig gebauter Bibliotheken gegen Dalamud

ECommons und RebornMaterial kommen fertig gebaut, gegen die Dalamud-Fassung ihres Builds. Fehlt einer ihrer Member im
Dalamud, das beim Spieler läuft, baut RSR trotzdem, und erst der Pfad, der den Member ruft, fällt im Spiel aus
(`MissingMethodException`): ein Fenster, eine Regel, im Kampf. *Anforderung:* Nach jeder Änderung, nach der sich eine
Referenz anders auflösen kann, prüft `.github/tools/refscan` jede Referenz dieser Bibliotheken und von RSR selbst auf
eine andere Assembly gegen die Dalamud-Bibliotheken. Solche Änderungen sind eine neue Fassung von ECommons,
RebornMaterial oder Dalamud.NET.Sdk, über einen Upstream-Sync oder über „Abhängigkeiten auf dem neuesten Stand“, und
eine neue Dalamud-Verteilung, die `cloud_build.sh` holt, ohne dass sich am Repository etwas ändert. Geprüft werden Name
und Signatur am Typ oder an einem Basistyp, Weiterleitungen gefolgt. Ein Selbsttest baut zwei Fassungen einer
Bibliothek, von denen die zweite eine gerufene Methode nicht mehr hat, und verlangt genau diesen einen Befund. Ungeprüft
bleiben nur Referenzen innerhalb derselben Assembly und die Array-Zugriffe der Laufzeit; das Werkzeug zählt sie
getrennt. Es ersetzt `RefCheck` aus Retainer-Repricer, das eine zweite Sitzung mit diesem Repository verlangte (A423),
und ist eigener Code (A972). *Wann es läuft* (A1341): nach jedem Build im Pre-Push-Gate und in `build.yaml`, samt
Selbsttest. Gemessen kostet es 4,8 s (23.12.2026, vier kleine Builds und drei Bibliotheken).
*Optionen:* (0) nur von Hand im Upstream-Sync – eine neue Fassung über das Prüfskript der Abhängigkeiten oder eine neue
Dalamud-Verteilung erreicht den Spieler ungeprüft, und ein fehlender Member wirft erst auf dem Pfad, der ihn ruft. (1) im
Gate nur, wenn sich eine Bibliothek oder die Verteilung geändert hat, mit festgehaltenem Stand – braucht einen Speicher, den
ein neuer Container verliert, und spart fünf Sekunden. (2) bei jedem Lauf – gewählt. *Grenze:* Das Gate prüft gegen die
Dalamud-Verteilung, die es beim Push holt; kommt danach eine neue zum Spieler, prüft sie erst der nächste Push.

### Zustand der Remote-Branches

*Anlass:* Eine Aussage über Remote-Branches ohne Messung trägt einen alten Stand weiter: Am 16.12.2026 wurden ihm zwei
Branches als Löschfälle genannt, die schon gelöscht waren (A1082). Misst das Skript nur lokale Branches gegen ihren
Remote, widerspricht einer solchen Aussage nichts.
*Anforderung:* Jede Aussage über Remote-Branches stützt sich auf eine Messung im selben Abschnitt der Sitzung. Der
Sitzungsbrief nennt bei jedem Sitzungsbeginn und nach jeder Komprimierung jeden Remote-Branch von `origin`, dessen
Änderungen `origin/main` vollständig enthält, unter derselben Id oder als gleicher Patch. Das sind die Löschfälle nach
CLAUDE.md, „Commits und Branches“. Gibt es keinen, steht das ausdrücklich da. Nicht genannt werden `main` und der
Branch, den HEAD verfolgt.
*Schaden ohne Schutz:* Ihm wird ein Handgriff aufgetragen, den es nicht mehr gibt. Umgekehrt bleibt ein gemergter Branch
ungemeldet, wenn ich ihn nie messe.
*Gebaut:* `check_sync_state.py` misst die Remote-Branches nach dem Fetch mit `--prune`, also gegen den Stand des
Remotes. Sein Selbsttest verlangt:
- einen gemergten Branch als Löschfall, auch einen, den `main` nur als gleichen Patch enthält;
- einen Branch mit eigener Änderung nicht als Löschfall;
- einen frisch von `main` angelegten Branch gesondert, nicht als Löschfall;
- „keiner“, wenn keiner gemergt ist.

`session_brief.py` gibt die Ausgabe ab den lokalen Branches vollständig wieder; eine feste Zahl letzter Zeilen
schnitte eine längere Liste ab.
*Preis:* ein `git cherry` je Remote-Branch, beim Sitzungsbeginn und nach einer Komprimierung. Ob ich eine Aussage
trotzdem ohne Messung mache, entscheidet kein Skript. Der Brief stellt der Aussage aber die Messung daneben.
*Branch ohne eigene Änderung* (A1518): Ein Branch, der auf einem Stand steht, den `main` selbst einmal hatte, trägt keinen
Commit für sich: frisch angelegt, etwa nach einem Release oder von einer anderen Sitzung. Er steht in einer eigenen Zeile
„ohne eigene Änderung“, nicht unter den Löschfällen, denn an ihm kann gearbeitet werden; ob er gebraucht wird, sagt
keine Messung. Erkannt wird er an der Kette der ersten Eltern von `origin/main`: Ein über einen Merge-Commit
aufgenommener Branch steht dort nicht, nur neben ihr. *Preis:* Ein Branch, den `main` ohne Merge-Commit übernahm
(Fast-Forward), steht auch in dieser Zeile, weil Git beide Fälle gleich abbildet; er bleibt sichtbar, nur nicht als
Löschfall.

### Ein Prüfmittel, das nicht gemessen hat, sagt es

*Anforderung* (A1879): Ein Hook oder Prüfskript, das seine Frage nicht beantworten konnte, meldet das und gilt nicht als bestanden. *Schaden ohne sie:* Code
entsteht auf altem Stand von Upstream, oder ein Auftrag endet mit offenen Punkten, während die Regel als durchgesetzt gilt. Vier Stellen:
- *Abgleich ohne Upstream:* Fehlt der Remote `upstream`, wie in jedem frischen Klon, endet `check_sync_state.py` mit 1 und nennt den Befehl, der ihn anlegt.
  Die Zeile steht am Schluss, weil der Sitzungsbrief die Ausgabe erst ab den lokalen Branches wiedergibt.
- *Offene Punkte am Zugende:* `stop_check.py` liest beide Formen eines TODO-Punkts, `- **Titel**` und `### Titel`.
- *Späte Hook-Eingabe:* Der Hook wartet 5 s auf den ersten Teil seiner Eingabe und 3 s auf den Rest; zusammen weniger als das kürzeste Zeitlimit eines
  Hooks, das hält der Selbsttest. Eine um 1,5 s verspätete Eingabe wird gelesen. *Preis:* Ein Aufruf von Hand mit offener, leerer Eingabe dauert 5 s.
- *Sitzungsbrief:* Sein Zeitlimit liegt über der Summe der Zeitgrenzen seiner Teile; sonst bräche ein langsames Netz ihn ab, und der ganze Brief fehlte.

### Konzept vor Code: was der Hook als Konzept zählt

*Anforderung* (A1880): Eine Codeänderung geht erst, wenn das Konzept dazu geändert ist. `concept_first.py` hält sie an, solange unter `docs/rotation-flow/`
nichts offen ist. Ein offener Release-Text oder ein Register unter `docs/` ist kein Konzept und öffnet nichts. Als Schreiben auf Code zählen auch `cp` und
`mv` mit einer Codedatei als Ziel und eine Umleitung in einen Pfad in Anführungszeichen; Code aus dem Baum heraus zu kopieren ist Lesen.
*Grenze:* Ein Ordner als Ziel, `cp -t` und ein Skript, das seinen Pfad nicht im Befehl nennt, werden nicht erkannt. Ob das offene Konzept zur Änderung gehört,
entscheidet kein Skript.
*Ausfall des Hooks:* Startet er nicht, sperrt er Edit und Write, nicht aber die Shell. Sonst ließe sich ein Fehler in ihm selbst in der Sitzung nicht beheben.
*Preis:* Solange er defekt ist, geht ein schreibender Shell-Befehl ungeprüft durch; der defekte Hook fällt beim ersten Edit auf.

### Schutz von Identität, Zugangsdaten und Release

*Zweck:* Das Repository ist öffentlich. Ein Name, ein Zugang oder ein falsches Release, das einmal draußen ist, lässt sich nicht zurückholen. Gefangen werden
Irrtümer dieser Arbeit; gegen jemanden, der die Prüfung absichtlich umgeht, schützt nichts davon.

| # | Geschützt | Wie es hinausginge | Wo es angehalten wird | Was offen bleibt |
|---|---|---|---|---|
| S1 | Klarname und private Adresse | Commit mit fremder Identität | `.githooks/pre-commit`, am Push erneut (`check_commit_identity.py`) | Text in einer Datei oder Nachricht |
| S2 | Der Zugang zur FFLogs-API | das Geheimnis in einer vorgemerkten Zeile; in der Argumentliste eines Programms | `pre-commit` vergleicht jede hinzugefügte Zeile mit dem Wert der Umgebung und nennt ihn nie; `tincture_windows.py` gibt Geheimnis und Token über die Standardeingabe | kodierte Form, Binärdatei, Commit-Nachricht, das kurzlebige Token |
| S3 | Ungeprüfter Code auf `origin` | `git push --no-verify`; ein Rechner ohne Python | Deny-Regel in `.claude/settings.json`; `pre-push` weist ohne Python ab, denn auf einen Push folgt kein Lauf auf GitHub | ein Skript, das `git` selbst ruft, `bash -c`, eine abgekürzte Option, ein umgestelltes `core.hooksPath` |
| S4 | Namen anderer Spieler aus Uploads | Zeilen aus Mitschnitten in Archiv oder Konzept | Textregel (Skill `upload-auswertung`); ein Spielername sieht aus wie jedes Wort, kein Muster erkennt ihn | der ganze Fall |
| S5 | Das Release, das jeder Spieler lädt | ein Release von einem ungeprüften Stand oder einem anderen Branch als `main`; ein Release-Text des vorigen Releases; eine fremde Action, deren Tag jemand verschiebt | `publish.yaml` ruft zuerst `build.yaml` ganz auf und baut das Release nur, wenn alles grün ist, und nur von `main` oder einem gepushten Tag; `softprops/action-gh-release` ist an einen Commit gebunden; nur dieser eine Job darf schreiben | GitHubs eigene Actions laufen über ihren Major-Tag |

*Zu S2:* Muster bekannter Anbieter weist GitHub in öffentlichen Repositories beim Push selbst ab; das Geheimnis von FFLogs ist eine Zeichenfolge ohne
Kennzeichen [Schätzung: Es steht nicht auf der Partnerliste]. Deshalb der Vergleich mit dem Wert statt eines Musters. Ohne gesetzte Variable ändert sich nichts.
*Zu S3:* `git commit --no-verify` bleibt möglich; was danach kommt, hält der Push an. Gemessen am 01.01.2027 mit Claude Code 2.1.358: Die Regel weist den Push
mit der Option davor, dahinter, in einer Befehlskette und mit `git -C` ab, den gewöhnlichen Push und den Commit nicht.
*Zu S5:* Ein Release lässt sich hier nicht zurücknehmen: Tag und Release sind für diese Umgebung nicht löschbar. Wird die Prüfung rot oder übersprungen, läuft der
Job mit Schreibrecht nicht, und weder Tag noch Release entsteht. *Preis:* Das Release kommt um die Laufzeit der Prüfung später: auf `main` rund dreieinhalb Minuten (201 s
im Lauf 52086121865), weil dort kein Modell als geändert gilt; ein eigener Prüflauf davor entfällt. Die Bindung an einen Commit hält die fremde Action fest; `check_package_updates.py` meldet trotzdem jede neue Fassung und jeden Commit, der
nicht zur genannten Fassung gehört. Ein Tag, dessen Push den Lauf auslöst, zählt beim Release-Text nicht als voriges Release.
*Verworfen:* ein eigenes Hook-Skript gegen `--no-verify` (Claude Code zerlegt den Befehl selbst), eine zweite Freigabe vor dem Release (der Auftrag ist die Freigabe).

### Zählung der Runden unabhängiger Prüfer

*Zweck (A815, CLAUDE.md, „Prüfgrad“):* Ein Konzept, das über Leben und Tod eingreift, prüft vor der Auslieferung einmal
ein unabhängiger Prüfer. Eine weitere Runde gibt es nur, wenn sich seine Anforderungen ändern. `review_once.py` zählt
die Runden je Konzept und Fingerabdruck der Anforderungen in `review_rounds.json`.
*Befund (A1076, A1083, A1084):* Der Hook erkannte eine Runde an einem Prüfwort irgendwo im Auftrag und zählte jedes
Konzept, dessen Pfad im Auftrag stand. Aus dem Verlauf vom 10. bis 16.12.2026 hatten 15 Agent-Aufträge beides. Zwei
Fehlbilder folgten:
- *Falsch eingetragen:* Der Auftrag „D5 Konzept 21 umschreiben“ vom 16.12. nannte Konzept 20 als Maßstab. Er enthielt
  „Prüfrunde“ als eines der Wörter, die er aus dem Text entfernen sollte. Damit trug er für die Konzepte 20 und 21
  Runden ein, die nie stattfanden. Ein solcher Eintrag sperrt später die echte Runde, und das Konzept geht dann
  ungeprüft hinaus.
- *Falsch abgewiesen:* Drei gleichartige Umschreibaufträge vom selben Morgen wurden abgewiesen. Zwei scheiterten daran,
  dass Konzept 20 schon „seine Runde“ hatte. Einer scheiterte daran, dass Konzept 09 keine Anforderungen trägt. Am
  14.12. scheiterte zudem eine echte Prüfung von Konzept 21, weil sie Konzept 01 als Kontext nannte, und Konzept 01
  trägt keine Anforderungen.
*Anforderung:*
- Eine Runde zählt nur für das Konzept, das der Auftrag ausdrücklich als geprüft erklärt. Ein Konzept, das nur als
  Kontext genannt wird, zählt nicht und wird nicht geprüft.
- Ein Fehlgriff weist den Aufruf ab, statt still einen Eintrag zu schreiben.
- Jede zweite Runde für dieselben Anforderungen bleibt gesperrt, ebenso eine Runde ohne genanntes Konzept und eine gegen
  ein Konzept ohne schriftliche Anforderungen.

*Optionen:*
- (0) Nullvariante, Prüfwort und alle genannten Konzepte: beide Fehlbilder bleiben.
- (1) Prüfwort nur in der Kurzbeschreibung des Auftrags: Die Umschreibaufträge wären durchgegangen. Der Auftrag vom
  14.12. hätte Konzept 01 aber weiter mitgezählt und wäre abgewiesen worden. Ein Teilschutz.
- (2) Erklärung im Auftrag: Eine Zeile `Prüfrunde: docs/rotation-flow/<name>.md` zählt genau die dort genannten
  Konzepte. Eine Zeile `Keine Prüfrunde: <Grund>` lässt einen anderen Auftrag durch, ohne zu zählen. Ein Auftrag mit
  Prüfwort und ohne eine der beiden Zeilen wird abgewiesen und nennt die zwei Formen.
- (3) Eine Runde nur von Hand eintragen (`--record`): Dann schützt nichts mehr, das Vergessen ersetzt den Fehlgriff.

*Abwägung:*
- (2) beseitigt beide Fehlbilder.
  - Ein Fehlgriff kostet nur eine Abweisung mit Anleitung. Vorher kostete er einen falschen Eintrag, oder er sperrte
    einen Auftrag, der gar keine Prüfung war.
  - Der Zweck der Runde steht in einer Zeile, die im Verlauf nachlesbar ist.
- *Schwäche:* Eine echte Prüfung lässt sich als `Keine Prüfrunde` erklären, und der Hook erkennt das nicht. Dasselbe
  galt schon vorher: Ein Auftrag ohne Prüfwort ging immer ungezählt durch.
  - Die Erklärung macht die Umgehung ausdrücklich und im Verlauf sichtbar. Vorher reichte eine stille Wortwahl.
  - Ob eine Prüfung als solche erklärt ist, kann ein Skript nicht entscheiden, weil das am Inhalt hängt.
- (1) lässt das Fehlbild vom 14.12. bestehen. (3) gibt den Zweck auf.

*Falsifikation:*
- *Kein Defekt:* widerlegt. Die zwei falschen Einträge und die vier Abweisungen sind im Verlauf gemessen.
- *Option falsch:* (1) wäre einfacher, lässt aber das gemessene Fehlbild vom 14.12. offen.
- *Ausgeliefert, und nichts ändert sich – warum?* Das wäre der Fall, wenn ich jede Prüfung als `Keine Prüfrunde`
  erkläre. Das bleibt eine Textregel (CLAUDE.md, „Prüfgrad“). Die Erklärung steht aber im Verlauf und lässt sich
  nachprüfen.

*Gebaut:* `review_once.py` nach (2). Sein Selbsttest hält beide Fehlbilder als Fälle:
- Ein Kontextkonzept wird weder gezählt noch geprüft.
- Ein Auftrag mit Prüfwort ohne Erklärung wird abgewiesen.

Am alten Stand schlagen beide Fälle fehl.

*Erkennung des Abschnitts:* Die Anforderungen eines Konzepts sind jede Tabellenzeile unter einer Überschrift, die
„Anforderungen“ nennt (`## Anforderungen und tragende Annahmen`, `## PvP: Anforderungen …`), oder unter einer Zeile, die
hervorgehoben damit beginnt (`*Anforderungen:*`, `**Anforderungen …**`), je bis zur Leerzeile nach der Tabelle. Ein
Fließtext, der das Wort nur nennt, beginnt keinen Abschnitt. Grund: Erkennt der Hook eine der beiden Formen nicht, gilt
ein Konzept mit Anforderungen als eines ohne, und seine eine Runde wird abgewiesen (A1190). Der Selbsttest hält beide
Formen und den Fließtext als Fälle.

### Bewertung jeder Upstream-Änderung

*Regel:* Jede Upstream-Änderung wird danach beurteilt, ob sie besser ist als der Weg des Forks, was beide zusammen
ergeben und was sie am eigenen Konzept verbessert; dass sie nicht stört, ist keine Bewertung (seine Vorgabe, 28.10. und
17.11.2026, erneut 23.12.2026). Das gilt für Kampfregeln, Oberfläche und Übersetzungen gleich.
*Ursache der Verstöße:* Die Vorgabe stand als Text im Skill. Ein Abgleich, der nur Konflikte, Kompilierbarkeit und
Störungen prüft, endet mit denselben grünen Prüfungen wie einer, der den Gewinn sucht, und die Bewertung im Archiv nennt
nur, was auffiel. Beispiel: `de.json` war als ganz englisch erkannt; behoben wurde nur, dass sie Fork-Texte verdeckte,
nicht dass die Oberfläche ohne Übersetzung blieb.
*Umsetzung:* `upstream_reviews.json` führt je gemergtem Upstream-Commit die Bewertung, geteilt in Teile mit ihren Dateien.
Jeder Teil beantwortet: was Upstream erreichen will, was der Fork dazu hat, worin Upstreams Weg besser ist, welche
Synergie entsteht, das stärkste Argument für Upstreams Weg, die gelesenen Konzeptabschnitte und das Ergebnis mit Archiv-
oder TODO-Eintrag. `check_upstream_reviews.py` sperrt im Gate und in der CI einen Branch, der einen Commit ohne Eintrag,
eine geänderte Datei ohne Teil, ein bloßes „keine“, eine kopierte Antwort oder einen toten Verweis trägt.
*Optionen:* (0) Textregel: zweimal gebrochen. (1) Ein Hinweis beim Merge: wieder Text, der nichts anhält. (2) Ein
Pflichtabschnitt im Archiv: prüfbar nur je Sync, eine übersehene Änderung fällt nicht auf. (3) Ein unabhängiger Prüfer je
Sync: Sein Urteil ist eine Behauptung, und er sähe nicht, was fehlt. (4) Gewählt: das Register, weil es die
Vollständigkeit aus der Versionsgeschichte misst und die Gegenfrage je Änderung erzwingt.
*Falsifikation:* Kein Defekt? Widerlegt an den Übersetzungen und daran, dass viele Upstream-Commits im Archiv nie
vorkommen. Option falsch, weil eine Antwort falsch oder oberflächlich sein kann? Das bleibt: Ob sie stimmt, prüft kein
Skript; sichtbar wird, dass sie dasteht, woran sie gemessen ist und was dagegen spricht. Ausgeliefert, und nichts ändert
sich? Ein Eintrag „Fork bleibt“ für alles bestünde die Prüfung; dagegen stehen die Pflicht zum stärksten Gegenargument und
das Verbot gleicher Sätze.
*Sammeleintrag:* Ein Commit aus dem Rückstand darf auf die Bewertung eines anderen verweisen (`with`), wenn diese jede
seiner geänderten Dateien trägt – die Lieferungen desselben Übersetzungsdienstes, die Fassungen desselben Pakets.
Vierundzwanzigmal derselbe Satz mit anderer Sprache wäre keine Bewertung. Ein neuer Commit darf es nicht: Er bekäme
sonst das Urteil über einen Inhalt, den es zur Zeit des Urteils nicht gab.
*Rückstand:* Commits aus der Zeit vor dem Register bestehen nur, solange `TODO.md` ihre Neubewertung nennt; ein neuer
Commit kommt nie in den Rückstand.
*Preis:* Arbeit je Upstream-Commit vor dem Push des Arbeits-Branch. `main` ist ausgenommen, weil es Upstream erst
aufnimmt; die Bewertung entsteht im Arbeits-Branch.

### Kosten der CI

*Anlass (seine Vorgabe vom 19.11.2026):* „Die usagelimits von GitHub für November (2000 Minuten CI) sind mit 1850 fast
aufgebraucht. Evtl. die Scripte weniger aufblähen und effizienter gestalten. Im Loop prüfen", dazu sein Hinweis „Die
linux Aktionen sind 40% günstiger als die Windows Aktionen".

*Gemessen am 18.11.2026 (Lauf 44317596603):* `build.yaml` startete auf jedem Push in einen PR zwei Jobs. `DispatchChain`
lief auf Linux mit allen Prüfskripten 40 s; abgerechnet wird je Job auf volle Minuten aufgerundet, also 1 Minute.
`Build` lief auf Windows 99 s, also 2 Minuten. Eine Windows-Minute kostet $0.010, eine Linux-Minute $0.006, und das
Kontingent ist ein Geldbetrag; es gilt nur für private Repositories. Dieses ist öffentlich, und GitHub rechnet seine Läufe mit 0 ab (drei
Läufe abgefragt am 01.01.2027; Abrechnungsseite von GitHub Actions, gelesen am selben Tag). Die 1.850 Minuten stammen also nicht aus diesem Repository
[Schätzung: aus privaten]. Sparsam bleibt der Gebrauch trotzdem, das ist seine Vorgabe; ein Lauf kostet hier Wartezeit, kein Geld. Gerechnet ist unten, was
ein privates Repository zahlte (GitHub Docs, Seiten Actions runner pricing und GitHub Actions billing, gelesen
17.12.2026; dort auch das Aufrunden je Job). Zwei Windows-Minuten entsprechen damit 3,3 Linux-Minuten, zusammen rund 4,3
je Push, davon 77 % für den Windows-Build; sein Hinweis „40% günstiger“ stimmt damit überein. Die Prüfskripte selbst
brauchen unter 30 s; sie aufzublähen ist nicht die Ursache.

*Optionen:*
- (0) *Nullvariante:* rund 4,3 Linux-Minuten je Push; am 19.11.2026 (150 Minuten übrig) reichte das Kontingent damit für
  rund 35 Pushes.
- (1) *Build auf Linux:* Der Build läuft hier im Container seit dem 22.10.2026 auf Linux (A331). Gemessen am 19.11.2026
  auf Linux: Plugin, `latest.zip` (genau die 5 Dateien), die Commit-Kennung in der Baugruppe und der Datengenerator.
  Ersparnis: rund 2,3 von 4,3 Minuten (der Build-Teil braucht auf Linux 41 s, also 1 Minute statt 3,3; Messung unter
  (7)).
- (2) *Build nur, wenn der Lauf eine Build-Eingabe ändert:* Docs, Archiv, TODO, Prüfskripte, Regeln und Hooks übersetzt
  der Compiler nicht. Solange jeder Push einen Lauf startete, sparte das bei einem solchen Push den Build. Mit (7)
  bleiben ein PR und der Handstart; verworfen, siehe „Gewählt“.
- (3) *Neuere Läufe brechen ältere ab:* Zwei Pushes kurz nacheinander bezahlen den ersten nicht ganz.
- (4) *Ein Job statt zwei* (seine Vorgabe vom 19.11.2026:
  „ci minuten generell senken durch optimierungen und synergien"): ein Checkout statt zwei, einmal Aufrunden statt
  zweimal. Der Einwand, die Hälften verdeckten einander, entfällt: Jeder Schritt des Builds läuft auch nach einem
  fehlgeschlagenen Prüfschritt (`!cancelled()`). Die Prüfungen laufen zuerst, ihr Befund kommt also nicht später.
- (5) *Selbsttests der Compilerschalter nur bei Änderung:* Die vier Proben prüfen, ob der Compiler die Schalter befolgt;
  sie übergeben die Schalter selbst. Ändern kann sich das mit den Proben (`build.yaml`, `ci_switch_probe.sh`) und mit
  dem Compiler (`RoslynVersion`, Kanal des SDK); gemessen kosteten sie 16 s je Lauf. Verworfen, siehe „Gewählt“.
- (6) *Seltener pushen:* ein Push je abgeschlossenem Auftragspunkt statt je Commit. Das ist eine Arbeitsregel
  (CLAUDE.md, „Commits und Branches").
- (7) *Prüfen in dieser Umgebung statt auf GitHub* (seine Frage vom 19.11.2026: „kann eigentlich auch was in der claude
  code eigenen umgebung im netz laufen, oder ist alles auf github notwendig im ablauf?"):
  - Auf GitHub nötig ist nur das Release (`publish.yaml`): Es erzeugt die Veröffentlichung und `latest.zip`, und Tags
    kann diese Sitzung nicht pushen.
  - Prüfungen und Build liefen hier schon vor jedem Commit. Der GitHub-Lauf je Push wiederholte sie und brachte nur
    eines dazu: einen sauberen Checkout genau des gepushten Commits. Ohne ihn kann ein Stand, der nur lokal besteht,
    eine Prüfung grün machen (A891: eine ungetrackte Datei).
  - Das Pre-Push-Gate (`pre_push_gate.py`, aus `.githooks/pre-push`) bringt das hierher. Es lässt nur `HEAD` aus einem
    sauberen Arbeitsbaum durch, dann alle Prüfungen samt den Modellen nach Option 8 (`model_code_changed.py`, für Gate
    und CI ein Ort; Vergleichsbasis im Gate: Option 8), den Build mit den
    Schaltern der CI (`cloud_build.sh`, ebenso ein Ort), die Commit-Kennung in der Baugruppe (`check_build_commit.sh`,
    ebenso), die Ablage der Einstellungen (`settingscheck`), die gelernten Tabellen (`revision_harness`), `latest.zip`
    und den Generator, wenn der Push ihn ändert. Die Selbsttests der Compilerschalter (Option 5) laufen nur in der CI.
    Preis: Ändert ein Push die Proben oder die Compilerfassung, prüft erst der nächste GitHub-Lauf, ob die Schalter
    greifen; spätestens der Lauf vor dem Release, weil er ohne Vorstand alle Proben startet. Bis dahin kann eine
    Warnung, die ein Schalter fangen sollte, unbemerkt durch den Build gehen. Auf `main` lässt es `check_release_note`
    aus:
    Dort steht nach einem Release bis zum nächsten Merge der Text des vorigen. Was es vor Schreibzugriffen seiner
    Prüfungen schützt, steht unter „Pre-Push-Gate: keine Prüfung schreibt in das pushende Repository“.
    *Jedes Prüfskript des Workflows läuft auch hier* (A1594): `run_ci_checks.py` liest seine Liste aus `build.yaml`, einzeilige
    Schritte ebenso wie Blöcke (`run: |`), die nur aus Aufrufen von Prüfskripten bestehen. Nennt der Workflow ein Skript, das es so
    nicht findet und das nicht als Schritt des Gates oder als Modell bekannt ist, bricht es ab. Grund: Ein Schritt, den nur GitHub
    ausführt, bleibt bis zum nächsten Lauf dort ungeprüft; `check_upstream_reviews.py` und `check_attack_target.py` stehen in Blöcken.
  - `build.yaml` läuft danach beim Öffnen, Wiedereröffnen und Fertigmelden eines PR und auf Anforderung vor jedem
    Release. Ein Push kostet dann keine Minute.
  - *Gemessen am ersten Handstart (Lauf 44485713822, 19.11.2026):* 8:41 Minuten, davon 7:24 für alle Modelle, 30 s für
    die Prüfungen, 41 s für den Build-Teil (Build allein 10 s; unter Windows 16 s). Ohne Vorstand laufen nur die
    Modelle, deren Code von der Merge-Basis mit `main` abweicht (Option 8). So kostet ein Handstart rund 2 Minuten
    [Schätzung: ohne geänderte Modelle].
  - *Bedrohung:* Diese Umgebung ist ein Linux-Container, kein frischer Läufer. Ein Werkzeug, das hier liegt und dort
    fehlt, fiele erst beim nächsten GitHub-Lauf auf, spätestens vor dem Release.

- (8) *Modelle nur bei geändertem Code* (A1056; jedes Skript `*_model.py` muss in der Liste des Schritts stehen, sonst
  bricht `run_ci_checks.py` ab, weil ein nicht genanntes Modell nie läuft und sein Selbsttest still versagt, A1458): Der Schritt „Run the models whose script changed“ startete ein Modell,
  sobald sein Skript sich textlich änderte. Nach den Kommentar-Umschreibungen von A1051 liefen beim PR #31 alle 21
  geänderten Modelle, 6:49 min, ohne dass sich eine Rechnung geändert hatte (A1053). Umgekehrt lief ein Modell nicht,
  dessen Rechnung sich mit einem importierten Modell änderte: `bst_assign_model` importiert `bst_horn_model`,
  `tank_pull_defense_model` importiert `party_ttk_model`.
  - *Anforderung:* Ein Modell läuft genau dann, wenn sich sein Code oder der Code eines lokalen Moduls, das es
    importiert, gegenüber der Vergleichsbasis ändert. Die Vergleichsbasis ist bei jedem der vier Auslöser von
    `build.yaml` die Merge-Basis mit `main`, weil keiner einen Vorstand liefert (`github.event.before` trägt nur ein
    Push in einen offenen PR, `synchronize`; Nutzlastschemata von octokit/webhooks, gelesen 16.12.2026, Werkzeugquelle).
    *Im Gate* (A1878) ist die Vergleichsbasis der Stand, den der Remote-Branch vor dem Push hält; Git nennt ihn dem Hook. Bei
    einem neuen Branch ist es die Merge-Basis mit `main`, und ist auch die unbekannt, laufen alle. `HEAD` ist nie die Basis: Der
    Arbeitsbaum des Gates ist sauber, also gleich `HEAD`, und kein geändertes Modell liefe je. Das traf jeden Push aus einem
    losgelösten Arbeitsbaum und jeden ersten Push eines Branch.
    Code ist der Syntaxbaum von Python ohne Kommentare und ohne Docstrings; jede andere Zeichenkette zählt. Schützt sein
    CI-Kontingent; ohne die Auswahl kostet jede reine Kommentar- oder Docstring-Änderung an Modellen bis zu 7 Minuten je
    Lauf.
  - *Gebaut:* `model_code_changed.py` vergleicht die Syntaxbäume beider Stände, samt der lokal importierten Module,
    rekursiv. Ein Modell, das es an der Basis nicht gibt, läuft. Ist die Basis unbekannt, laufen weiter alle.
  - *Bedrohung:* Ein Modell, das seinen eigenen Text liest (`__doc__`, `inspect`), würde eine Docstring-Änderung nicht
    bemerken. Gemessen am 17.12.2026: keines der 30 Modelle tut das; `__file__` nutzen nur `tank_pull_defense_model` und
    `bst_assign_model`, für den Suchpfad ihres importierten Moduls. Die meisten Modelle bilden eine Regel des
    Plugins von Hand nach, statt C# zu lesen. Ändert sich nur die Regel im C#-Code, läuft keines; dagegen bindet
    `check_model_mirrors.py` jedes Modell an die Funktionen, die es nachbildet (Konzept 27, „Modelle, die eine Regel des
    Codes nachbilden“).
  - *Aufwand gegen Nutzen:* ein Skript mit Selbsttest, eine Zeile im Workflow, gegen bis zu 7 Minuten je Kommentarlauf
    und die Lücke bei importierten Modellen.

*Abwägung:*
- (1) verliert die Gleichheit mit dem Release, das `publish.yaml` weiter auf Windows baut. *Bedrohung:* ein Fehler, der
  nur unter Windows auftritt. Zwei Arten sind belegt. Erstens die Übersetzungsreihenfolge der Teildateien: Sie
  unterscheidet sich zwischen den Systemen und bestimmt die Reihenfolge der statischen Startwerte; ihre Lücke steht
  unter „Prüfungen der Struktur und Messung im Kampf“. Zweitens, was nur sein Visual Studio betrifft, etwa der nicht
  geladene Generator („Ein Source Generator, der nicht läuft“). Pfade sind keine: Linux unterscheidet Groß- und
  Kleinschreibung; was dort baut, findet seine Dateien auch unter Windows. Der Release-Lauf fängt nur, was unter Windows
  nicht übersetzt; er lädt das Plugin nicht, und gespielt hat er den Branch dann schon, weil er ihn vor dem Spielen
  selbst baut.
*Gewählt:* (1), (3), (4), (7) und (8); (6) ist Arbeitsregel und spart seit (7) keine Minute. Mit (7) startet ein Push
keinen Lauf auf GitHub; `build.yaml` läuft beim Öffnen, Wiedereröffnen und Fertigmelden eines PR und auf Anforderung. Je
Lauf ein Linux-Job, Prüfungen 30 s und Build-Teil 41 s (gemessen unter (7)), also 2 Minuten statt 4,3, dazu die Modelle
mit geändertem Code (8). Der Release-Lauf (`publish.yaml`, Windows) bleibt; er läuft nur bei einem Release.
*Verworfen, (2) und (5)* (A1517): Jeder Lauf baut und prüft die Compilerschalter. Ein Handstart geschieht vor einem
Release oder für eine Frage, die nur GitHub beantwortet; beides verlangt den Build, und auf `main` wäre der Vergleich mit
der Merge-Basis leer und ließe ihn aus. Ein PR trägt den Arbeits-Branch, der immer Code ändert. Die Auswahl spart damit
nichts, und ordnete sie eine Datei falsch ein, bliebe ein Lauf ohne Build grün. *Preis:* höchstens eine Minute für einen
PR, der nur Dokumente ändert; bisher gab es keinen, der den Aufwand trüge [Schätzung aus der Merge-Geschichte: Jeder
gemergte Branch heißt nach einem Release und trägt dessen Korrekturen].
*Falsifikation:*
- *Kein Defekt:* Er hat ihn gemessen (1.850 von 2.000).
- *Option falsch:* Ein Linux-Lauf kostet so viel wie ein Windows-Lauf. Widerlegt durch seinen Hinweis und die Preise je
  Minute unter „Gemessen am 18.11.2026“.
- *Ausgeliefert, und nichts ändert sich:* Die Ersparnis trägt (7): Ein Push kostet keine Minute. Die Dauer des Jobs
  zeigt, ob ein Lauf unter zwei Minuten bleibt.

### Pre-Push-Gate: keine Prüfung schreibt in das pushende Repository

*Anforderung* (A986): Keine Prüfung, die das Gate startet, schreibt in das Repository, das gerade pusht. *Befund:* Git
setzt in einem Hook `GIT_DIR`: aus dem Hauptverzeichnis relativ (`.git`), aus einem verlinkten Arbeitsbaum absolut. Die
Selbsttests, die eigene Repositories anlegen (`concept_first.py`, `check_source_updates.py`, `check_sync_state.py`),
riefen `git -C <Temp>` mit dieser Umgebung auf. Aus dem Hauptverzeichnis zeigte der relative Pfad ins Temp-Verzeichnis
und schadete nicht; aus dem Arbeitsbaum `wt-main` des Upstream-Syncs schrieben sie am 29.11.2026 drei Testcommits auf
das lokale main („base“ löschte 841 Dateien aus dem Index), und der Push scheiterte an ihrer Identität.

*Schaden ohne Schutz:* ein Branch, der beim nächsten Push nur noch Testdateien trägt, sobald die Identitätsprüfung die
Testidentität einmal zulässt; im harmlosen Fall wie hier ein verweigerter Push und ein zerstörter lokaler Stand.

*Gebaut:* `gitenv.py` entfernt die Variablen, die Git selbst als repository-gebunden nennt
(`git rev-parse --local-env-vars`), außer den Konfigurationsvariablen, die in dieser Sitzung den Proxy tragen; das Gate
startet jede Prüfung damit, und jeder Selbsttest, der ein Repository anlegt, ruft Git damit auf. `gitenv.py --self-test`
lässt jedes Prüfskript, das `git init` oder `git clone` aufruft, seinen Selbsttest mit `GIT_DIR` auf einem
Opferrepository laufen und verlangt, dass dessen Stand unberührt bleibt – auch für ein künftiges Skript, ohne Liste; ein
solches Skript ohne `--self-test` schlägt dort selbst an.

*Aufwand gegen Nutzen:* ein Modul, das das Gate und jeder Selbsttest mit eigenem Repository aufrufen, ein CI-Schritt von
wenigen Sekunden, gegen einen Schaden an seinen Branches.

### Prüfungen der Struktur und Messung im Kampf

- Die Arbeitsregeln daraus stehen in `.claude/rules/code.md`, „Struktur und Kosten", und greifen schon im Konzept: Die
  Definition of Ready verlangt für Code seinen Ort und, läuft er je Frame, seine Kosten (CLAUDE.md,
  „Definition of Ready: erst das vollständige Konzept, dann Code“, A742).
- `check_fork_placement.py` (CI) lehnt einen neuen Fork-Member in einer Datei von Upstream ab. Fork-Member erkennt es an
  ihrer Signatur: Weder die Merge-Basis noch `upstream/main` führen sie in dieser Datei, und Upstream kennt keinen
  Member dieses Namens (eine geänderte Signatur bleibt Upstreams Member; Preis: eine neue Überladung einer Methode von
  Upstream geht unbemerkt durch). `fork_placement.json` führt die Fork-Member, die noch in Dateien von Upstream stehen:
  563 in 75 Dateien am 13.11.2026, 305 (gezählt am 16.12.2026). Kürzer wird die Liste, wenn ein Member beim nächsten
  Eingriff in seine Teildatei zieht (Runden unter „Fork-Code in eigenen Teildateien“) oder eine Art von Member nicht
  umziehen muss (A891: Einstellungen und Startwerte); länger, wenn die Prüfung Dateien erfasst, die sie zuvor übersah
  (A878: 138 Member des Beastmasters und Blaumagiers in „Limited Jobs“, beim Merge von c170c9cd5). Ausgenommen: fremde
  Rotationen und die `Configs`-Dateien (`Configs.cs`, `.CombatAndTarget.cs`, `.DutiesAndPvP.cs` seit Upstreams
  Aufteilung c170c9cd5; alle Einstellungen in einer Klasse, das Muster von Upstream, das der Source Generator liest).
  Stehen bleiben dürfen nach „Fork-Code in eigenen Teildateien“, *Was in Upstreams Datei bleibt*, auch Einstellungen
  (`RotationConfig`, `UI`) und Felder und Eigenschaften mit Startwert; die Deklaration eines Members ist seine eigene
  Zeile hinter allen Attributen, auch hinter deren Fortsetzungszeilen, nicht der Tooltip einer mehrzeiligen Einstellung
  (A891).

- Der Plugin-Build der CI behandelt CS8600 bis CS8604 als Fehler (`build.yaml`, mit Gegenprobe; A878). Wogegen: einen
  Startwert, der ein noch nicht belegtes statisches Mitglied liest (Grenze unter „Fork-Code in eigenen Teildateien");
  für jeden Nutzer nach einem Sync oder einer Umverteilung; ohne die Sperre lädt RSR, und die erste Aktion wirft im
  Typinitialisierer. Der Compiler prüft die Startwerte in der Reihenfolge, in der er sie ausgibt, und meldet ein solches
  Lesen als CS8601 (Zuweisung), CS8602 (Zugriff) oder CS8604 (Argument) – so fielen beim Sync c170c9cd5
  `StatusHelper.NoNeedHealingStatusBesidesDeathTrigger` (las die Liste, die Upstreams Aufteilung hinter sie gestellt
  hatte) und die beiden Kanalfelder auf; beide hätten RSR beim Laden abgeworfen, und der Build lief mit Warnung durch.
  In der CI und nicht in den Projekten, wie die Sperren für veraltete Aufrufe: Eine Dalamud-Fassung mit geänderten
  Annotationen soll seinen eigenen Build nicht anhalten. Aufwand: eine Zeile und die Gegenprobe; eine künftige
  Nullable-Warnung dieser Codes, auch aus Upstream, ist vor dem Push zu beheben. Grenze: Zwei Fälle sieht der Compiler
  nicht. Ein Werttyp liest vor seiner Belegung 0 (gemessen an der Gegenprobe): kein Absturz, aber ein falscher Wert, und
  eine Schwelle oder Dauer, die daraus folgt, lässt eine Regel still immer oder nie greifen. Ein Lesen über einen
  Methodenaufruf liest denselben unbelegten Wert, ohne Meldung. Eine Syntaxmessung über alle 1.959 statischen
  Mitglieder, aufgerufenen Methoden und Ausdruckseigenschaften folgend, fand am 18.11.2026 keine weitere Stelle (A878);
  sie ist eine einmalige Zählung, keine laufende Prüfung. Die Sperre prüft zudem nur die Reihenfolge des Systems, auf
  dem sie läuft: Linux im Gate und in `build.yaml` (`ubuntu-latest`); der Release-Lauf (`publish.yaml`,
  `windows-latest`) baut ohne sie, und sein Build in Visual Studio trägt sie nicht (gemessen an den Workflows,
  17.12.2026). Die Reihenfolge der Teildateien unterscheidet sich zwischen den Systemen
  („Fork-Code in eigenen Teildateien“).
- Die Grenze der Startwerte („Fork-Code in eigenen Teildateien“) hält der Compiler selbst (RS010, A1342). *Wogegen:* Ein
  Startwert, der über eine Teildatei hinweg liest und nur in der Reihenfolge von Windows falsch steht, ist im Gate und in
  der CI grün; bei ihm fällt nach dem Laden die Klasse aus, bei `DataCenter` oder `StatusHelper` RSR als Ganzes, oder eine
  Schwelle steht still auf 0. *Regel:* Der Startwert eines statischen Mitglieds liest kein statisches Mitglied mit
  Startwert derselben Klasse, das in einer anderen Datei oder in derselben hinter ihm steht – unmittelbar oder über
  Methoden, Eigenschaften und Konstruktoren dieses Projekts, die er aufruft. Ein Lambda oder eine Methodengruppe zählt
  nicht, weil sie erst bei ihrem Aufruf liest, eine Konstante auch nicht. Die Regel kennt keine Reihenfolge der Dateien
  und gilt deshalb auf beiden Systemen; sie erfasst Werttypen und Methodenaufrufe, die CS8600 bis CS8604 nicht sehen.
  *Optionen:* (0) nur die Sperre CS8600 bis CS8604 – prüft allein die Reihenfolge von Linux; (1) sie zusätzlich in
  `publish.yaml` – findet den Fehler erst beim Release, nach seinen Builds vor dem Spielen; (2) ein Prüfskript über den
  Syntaxbaum im Gate – ohne Bindung der Namen an ihre Deklaration, also mit Fehlalarmen bei gleichen Namen; (3) ein
  Analyzer im vorhandenen Generatorprojekt – bindet Namen wie der Compiler, läuft bei jedem Build auch bei ihm, braucht
  kein neues Paket. Gewählt: (3), als Fehler, weil die Regel nur von diesem Projekt abhängt und nicht von einer
  Dalamud-Fassung. *Falsifikation:* kein Defekt – widerlegt durch den Sync c170c9cd5; Option falsch – ein erlaubter
  Startwert könnte anschlagen, den hebt ein Umzug in dieselbe Datei auf, die Regel verlangt ihn ohnehin; ausgeliefert ohne
  Wirkung – der Selbsttest baut je Fall einen Verstoß und verlangt die Meldung.
  *Stand:* kein Verstoß im heutigen Code; ein Probeverstoß im Plugin über zwei Dateien brach den Build ab (23.12.2026).
  *Preis:* 0,5 s der Analysezeit je Build (von 6,9 s aller Analyzer, gemessen am 23.12.2026). Ein Aufruf über eine Schnittstelle, eine
  überschriebene Methode, einen Delegaten oder Reflexion wird nicht verfolgt.
- Nach jedem Kampf die Kostenzeile mit Übersetzungszeit; nach dem Laden und jedem Rotationswechsel die Zeile „warm-up".
  Ein langsamster Durchlauf über einem Frame mit wenig Übersetzungszeit ist der nächste Befund.
- Analyzer und Klonsuche wie unter „Ausgangsstand der Codebasis“ (Befehle im Archiv, A739), bei jedem Audit neu.
