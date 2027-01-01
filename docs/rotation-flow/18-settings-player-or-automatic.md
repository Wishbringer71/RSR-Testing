# 18 · Einstellungen: Entscheidung des Spielers oder Automatik

**Leitfrage:** Welche Einstellung trifft eine Entscheidung, die nur der Spieler treffen kann, und welche beantwortet
eine Frage, die das Spiel selbst oder eine Auswertung zur Laufzeit besser beantwortet?

Sein Auftrag (25.10.2026): „bei allen einstellungen, wo entscheidungen zu treffen sind (an/aus, werte in ui
einzutragen), ob dies richtige entscheidungen für den spieler sind, oder ob einige davon eher automatismen im spiel
sind, die durch routinen und ingame auswertungen besser geregelt werden können."

## Sachstand

- **„Only use damaging gap closers within this distance" (ab Werk 3 Yalm) ist seine Haltung zum Risiko** und bleibt
  eine Einstellung („Ziele“). Sie gilt für jeden Gapcloser mit Schaden; wo sie greift und welches Ziel ein Sprung
  innerhalb wählt: Konzept 03, „Abstand für Sprungangriffe“.
- **Jede Heilschwelle der Heiler-Rotationen liest die Vorausschau** von „Heal ahead of incoming damage", auch die auf den
  Gruppendurchschnitt und die Füllheilung („Heilung").
- **„Use GCDs to heal" weicht der Gefahr.** Aus, überlässt die Einstellung GCD-Heilungen dem anderen Heiler (bei
  Paladin, Rotmagier und Beschwörer den Heilern), solange einer lebt, außer ein Mitglied steht in der kritischen Klasse
  oder eine Figur, die nur Heilung besiegt, wird nicht rechtzeitig voll („Rotationseinstellungen"; A360, A1774). Lebt kein Heiler, heilt jeder der sieben Jobs nach den gewöhnlichen Schwellen: Dann ist niemand da, dem
  sie es überlässt. Bei Paladin, Rotmagier und Beschwörer ist sie ab Werk aus, weil der Preis ein anderer ist: Ihr Heilzauber
  heilt weniger als der eines Heilers und verdrängt einen ganzen GCD ihrer Rotation, und Heilen ist nicht ihre Aufgabe, solange ein Heiler steht. Unter den Heilern ist sie ab Werk überall an. Ihr
  einziger Grund, aus zu sein – der andere Heiler heilt schon –, ist das Verhalten eines anderen Spielers und trägt keine
  Voreinstellung. Aus wartet ein Mitglied unter den Heilschwellen neben einem zweiten Heiler, bis es in der kritischen Klasse steht;
  im Heilmodell sterben umso mehr, je später geheilt wird („Heilung“). An kostet je solchem GCD einen Schadenszauber und überheilt, wo der andere
  zugleich heilt. Beim Astrologen hängt außerdem „Heal over time against an enemy's damage over time" daran (seine Präzisierung,
  28.10.2026; A433). Upstream liefert den Weisen ohne genannten Grund mit „aus“ (A1361). Seine Fähigkeiten
  (Addersgall, Physis, Kerachole) gehen weiter vor den GCD-Heilungen, deren Schwellen tiefer liegen.
- **Die Heilschwellen bleiben Einstellungen – gegen Messregeln geprüft, keine ersetzt** (seine Frage vom 31.10.2026;
  „Heilung"; A470). Was das Spiel messen lässt, urteilt schon zur Laufzeit; was bleibt, ist sein Puffer gegen
  Schaden ohne Vorwarnung. Jede gemessene Ersatzregel kostet in einer Lage Leben oder erzwingt eine höhere Sicherheit,
  als seine Schwellen setzen. Die Werte ab Werk bleiben: Höhere retten wenige Leben zum Preis von mehreren hundert Heilzaubern je Leben. Wer mehr Sicherheit will, hebt die vier Startschwellen um 10 Punkte; das ist so sicher wie
  die beste Messregel und billiger („Heilung“, A1481).
- **Die Wiederbelebung wartet ab Werk nicht.** „Raise delay range" steht ab Werk auf 0 bis 0 s; die Wartezeit ist eine
  Tarnung ohne Nutzen im Kampf („Tarnung: Zufallsverzögerungen“; Konzept 11, „Zeitlicher Ablauf: Wirken, Landen, Annehmen“).
- **Eingeordnet ist der Bestand vom 25.10.2026 im damaligen Profil.** Die übrigen Zahlen, die eine Spieltatsache tragen,
  haben entweder keinen messbaren Gewinn (Vorlaufzeiten der BossModReborn-Zeitleiste), oder ihre Ableitung gehört in den
  Abgleich mit The Balance (Leisten- und Statusgrenzen der Rotationen). PvP, Masked Carnivale, Blaumagier und
  Beastmaster stehen unter „PvP, Masked Carnivale, Blaumagier, Beastmaster“.
- **Die Pull-Abwehr der Tanks liest den gemessenen Verlauf.** Die Gegnerzahl öffnet sie weiter, jede Minderung außer
  der kurzen wartet aber, bis der Verlauf sie braucht (Konzept 09, „Die Abwehr im Pull").
- **„Engage settings" bleibt seine Entscheidung** (der erste belegte Fall des Auftrags: Konzept 03,
  „Schadensflächen erst, wo die Gegner bleiben“, A357): Wen RSR angreift, entscheidet, welche Gruppe gezogen wird – im
  Dungeon die Frage, ob ein zweites Rudel mitkommt.

## Maßstab

Eine Einstellung ist **seine Entscheidung**, wenn das Spiel die Frage nicht beantworten kann: eine Vorliebe, eine
Haltung zum Risiko, ein Preis außerhalb des Kampfes (Tränke, Tinkturen), eine Steuerung (Auto, Manuell, Befehle), die
Darstellung, eine Absprache mit der Gruppe. Sie ist **eine Automatik**, wenn ihr Wert eine Tatsache des Spiels trägt –
Kosten, Dauer, Reichweite, Leistenhöchststand – oder eine Größe, die RSR misst – Schadensverlauf, Zeit bis zum Tod,
Latenz. Dann gilt seine Vorgabe „Keine festen Werte" (`.claude/rules/code.md`, „Entwurfsregeln für den Code“).

Dazwischen liegen zwei Formen, die beide richtig sind:

| Form | Was der Spieler setzt | Was zur Laufzeit urteilt | Beispiel |
|---|---|---|---|
| Haltung mit Laufzeiturteil | die Grenze, ab der ihm etwas zu gefährlich ist | ob die Lage sie erreicht | Heilschwellen mit „Heal ahead of incoming damage" |
| Notausschalter | nur, ob eine Automatik läuft | alles andere | die Kampflogik je Inhalt, die Regeln des Forks |

Geprüft ist je Einstellung, was sie im Kampf bewirkt (der Leser im Code), nicht ihr Name.

**Die Frage ist der Nachteil** (seine Präzisierung, 03.11.2026, A499). Ob eine Option einer Entscheidung im Spiel
weicht, hängt nicht daran, ob die Automatik einen Vorteil bringt, sondern ob sie oder die Option einen Nachteil hat: Hat
die Automatik im Spiel keinen, weicht die Option; hat die Option einen – doppelt, wirkungslos, schädlich eingeschaltet
–, steht sie zur Prüfung. Die Heilschwellen bleiben auch danach: Im Modell hatte jede Messregel als Ersatz einen
Nachteil in einer Lage – mehr Tote in der Leichtgruppe oder eine höhere Sicherheit, als er mit den Schwellen wählt, und
mit ihr mehr Zauber und Überheilung (Abschnitt „Heilung").

## Anforderungen und tragende Annahmen

| Vorgabe | Kriterium | Konzeptstelle | Beleg | Messweg |
|---|---|---|---|---|
| Voreinstellung ist der Wert, der im Spielgeschehen sinnvoller ist (`.claude/rules/code.md`, „Option und Beobachtbarkeit“) | Eine Tarnung, deren Warten im Kampf etwas kostet, wartet ab Werk nicht | „Tarnung: Zufallsverzögerungen“ | A338, A358, A500 | unbelegt |
| Eine Verzögerung ist wählbar nur unter der Schwelle, an der sie zu spät käme (seine Vorgabe, 03.11.2026) | Unterbrechung bei einem GCD Rest sofort; Provokation beim Gegner eines Mit-Tanks in Gefahr ohne Verzögerung, sonst höchstens, bis der Gegner das andere Mitglied schlagen kann; Reinigung eines gefährlichen Zustands, der innerhalb von zwei GCDs abläuft, sofort | „Tarnung: Zufallsverzögerungen“, „Unterbrechung und Provokation“ | A500, A1323 | unbelegt |
| „es soll ja nicht großartig überheilt werden, die spieler sollen nie richtig in gefahr geraten“; Einstellungen belassen, wenn das neue Modell Probleme bereiten könnte (31.10.2026) | Keine Messregel ersetzt eine Heilschwelle, wenn sie in einer Lage Leben kostet oder eine höhere Sicherheit erzwingt, als er wählt | „Heilung“, *Im Modell* | A470 | `heal_policy_model.py` |
| Der Text einer Einstellung bindet (`.claude/rules/code.md`, „Kausalität“) | Mit „Heal ahead of incoming damage“ an liest jede Heilschwelle der Heiler-Rotationen die Vorausschau | „Heilung“ | A182, A358 | `check_heal_threshold_forecast.py` in der CI |
| Swiftcast bleibt für Wiederbelebungen bereit (CLAUDE.md, „Spielweise“; 03.11.2026) | Bei jedem Job, der mit Swiftcast wiederbelebt, nimmt Schaden ihn nur auf ausdrückliche Wahl; jede solche Wahl ist ab Werk aus | „Swiftcast: Wiederbelebung oder Schaden“; Konzept 11 | A503 | Konzept 11, „Swiftcast bleibt für die Wiederbelebung bereit“ |
| Sicherheit der Gruppe vor Schaden (CLAUDE.md, „Spielweise“) | „Engage settings“ bleibt seine Wahl, ab Werk die vorsichtige; keine Fläche zieht, was er nicht gezogen hat | „Ziele“ | A357, A358 | unbelegt |

**Tragende Annahmen**
- Treffer ohne Vorwarnung kommen so selten, wie gemessen („Heilung“, *Wie oft Treffer ohne Vorwarnung kommen*); davon hängt ab, ob die
  festen Schwellen oder höhere die bessere Voreinstellung sind. Prüft: jeder neue Mitschnitt aus schwerem Inhalt.

Optionen und Falsifikation stehen bei ihrem Gegenstand: „Tarnung: Zufallsverzögerungen“, *Optionen und Falsifikation*;
„Heilung“, *Im Modell*; „Ziele“, „Wiederbelebung, Verbrauchsgüter, MP“ und „Takt“ führen sie bei der Einstellung.

## Bestand

Erhoben am 25.10.2026 am Zweig: 298 Einstellungen mit eigener Beschriftung in `Configs` und acht Heilschwellen je Job
ohne eigene Beschriftung (in der Tabelle unter „Automatic healing thresholds"); in den 22 Standardrotationen seiner Jobs
(PvE, die mitgelieferten `<JOB>_Reborn`) 243 Rotationseinstellungen, davon 151 Schalter, 74 Zahlen, 18 Auswahlen und
Texte. Erfasst, nicht bewertet: 19 PvP-Einstellungen, 13 des Masked Carnivale, die Rotationen für PvP, Inhalte und
begrenzte Jobs, die Zusatzrotationen. Seit der Erhebung liegen davon in seinem Profil: der Beastmaster (31.10.2026), der
Blaumagier mit dem Masked Carnivale (03.11.2026), PvP (13.11.2026, mit demselben Optimum wie in PvE); eingeordnet
unter „PvP, Masked Carnivale, Blaumagier, Beastmaster“. Außerhalb seines Profils bleiben die Zusatzrotationen und die
Rotationen anderer Inhalte.

| Gruppe | Zahl | Einordnung |
|---|---|---|
| Darstellung (Fenster, Zeitleiste, Farben, Größen, Lehrmodus) | 49 | seine Entscheidung |
| Steuerung (Ein- und Ausschalten, Befehle, Abfangen, Bewegungssperre, Ablaufverfolgung) | 40 | seine Entscheidung |
| Kampflogik je Inhalt (Savage bis Schatzgewölbe) | 36 | Notausschalter: das Urteil liest den Zustand des Kampfes |
| Aktionen (Flächen, Verbrauchsgüter, Unterbrechen, Burst, Abwehr an und aus) | 34 | seine Entscheidung; Ausnahmen in „Einordnung im Einzelnen" |
| Heilung | 28 | Haltung mit Laufzeiturteil; Regeln des Forks als Notausschalter |
| Ziele | 28 | seine Entscheidung; Ausnahmen in „Einordnung im Einzelnen" |
| Abwehr | 20 | Regeln des Forks als Notausschalter; Zahlen in „Abwehr" |
| Wiederbelebung | 9 | seine Entscheidung; Verzögerung in „Tarnung: Zufallsverzögerungen" |
| Tarnung und Entprellung (Zufallsverzögerungen) | 9 | sieben Tarnung: seine Entscheidung, Voreinstellung nach der Wirkung im Kampf; zwei Entprellungen: Laufzeitgröße |
| Sonderfunktionen (Bewegungssperren, Fallschaden, Sperrzeiten) | 7 | seine Entscheidung |
| Takt (Countdown-Vorlauf, Vorlauf des GCD, Aktualisierung) | 6 | Laufzeitgröße, „Takt" |

## Einordnung im Einzelnen

### Darstellung, Steuerung, Sonderfunktionen

Was ein Fenster zeigt, wann RSR an- und ausgeht, welche Tasten er selbst drückt, ob ein Haken ins Spiel eingreift (kein
Fallschaden): Das Spiel kennt seine Wünsche nicht. Keine Automatik denkbar, keine Änderung.

Kann eine Option in der laufenden Spielfassung nicht wirken – „No fall damage" findet nach einem Patch die Funktion des
Spiels nicht –, steht sie so lange vorübergehend auf aus, und ihre Zeile sagt, dass RSR sie gerade setzt
(`ConfigStore.SetTemporary`). Die gespeicherte Wahl bleibt und gilt wieder, sobald eine Fassung die Funktion findet. Ein
dauerhaftes Umschalten überschriebe die Wahl des Spielers wegen eines Zustands, der mit dem nächsten Update endet.

Die gelernten Tabellen des Forks zeigt das Listenfenster im Abschnitt „Learned tables" (Konzept 13,
„Stufe 5: Anzeige (Regel 10)“, A496). Bearbeiten oder verwerfen lassen sie sich dort nicht: Eine veraltete Tabelle
löscht er als Datei, und eine Funktion ohne Bedarf ist eine Fehlerursache mehr (seine Vorgabe, 27.09.2026, A173).

„Reset to Default Value." im Rechtsklickmenü einer Einstellung setzt jede Einstellung auf ihre Voreinstellung, auch die
schlichten und die je Job geführten Schalter (A407), etwa „Heal ahead of incoming damage" oder „Raise with Swiftcast
or Dualcast" auf an.

**Ein Tastenkürzel im Einstellungsfenster gilt nur, solange das Fenster den Fokus hat.** Entf löscht, die Pfeiltasten
verschieben den Eintrag unter dem Mauszeiger (Zielregeln, Status-, Aktions- und Positionslisten). Steht der Zeiger nur
zufällig über dem offenen Fenster, während der Spieler mit den Pfeiltasten die Kamera dreht, änderte ein solcher Druck
sonst still, wen RSR im nächsten Kampf angreift. Nach einem Klick ins Spiel hat das Fenster keinen Fokus mehr.

**`TargetColor` ist entfernt** (A339), zusammen mit `SwiftcastBuffer` (Konzept 11, „Ausgeschlossen“). Sie färbte einen
Kreis um das Ziel der nächsten Aktion und verlor ihren Leser mit der Zeichenbibliothek XIVPainter (Upstream 72f43cbcf,
2024, mit dem Verweis auf BossModReborn); RSR zeichnet seither nichts in die Welt. Eine Zeichnung neu zu bauen wäre eine
Funktion ohne Bedarf: Ein Angriffsziel setzt RSR als Spielziel, das das Spiel selbst markiert; BossModReborn zeichnet
die Mechaniken; wen RSR mit einer Abwehr bedient, schreibt `DefenseTrace.log`.

**Gespeicherte Werte bei einem Versionswechsel:** Gespeichert wird nur, was von der Vorgabe abweicht oder einmal von Hand
gesetzt wurde (Upstreams Ablage seit 7.5.8.29); eine geänderte Vorgabe erreicht deshalb jeden, der die Einstellung nie
anfasste. Beim ersten Start mit dieser Ablage wird die alte Datei übernommen: Jede Einstellung, die es noch gibt, behält
ihren Wert, welche Version die Datei auch trägt, und die alte bleibt als Kopie liegen (`Configs.Migrate`, A389; Upstream
setzt eine Datei anderer Version ganz zurück). Die Schritte der Fork-Zählung `ForkVersion` gelten nur für eine solche
alte Datei (Beispiel: die Verzögerungen von Unterbrechung und Provokation, „Tarnung: Zufallsverzögerungen“). Danach
bekommt eine umbenannte Einstellung ihren alten Namen als Zusatz (`FormerKeys`), ein umgedeuteter Wert einen Schritt in
seinem Bereich.

### Tarnung: Zufallsverzögerungen

Neun Einstellungen (gezählt am 25.10.2026) lassen RSR vor einer Aktion zufällig warten. Sieben davon, damit er weniger
mechanisch aussieht; das ist seine Entscheidung – wie sichtbar er RSR nutzt, weiß nur er –, aber ihr Preis fällt im
Kampf an. Nach seiner Vorgabe zur Voreinstellung (der Wert, der im Spielgeschehen sinnvoller ist) wartet RSR ab Werk
dort nicht, wo Warten etwas kostet:

| Einstellung | ab Werk | Begründung |
|---|---|---|
| „Interrupt delay range", „Provoke delay range" | 0 bis 0 s; Upstreams alte Vorgabe 0,5 bis 1 s wird beim Laden auf 0 gekürzt (A500) | eine wartende Unterbrechung verpasst ihr Wirken; eine wartende Provokation lässt den Gegner länger beim Falschen. Beide warten nie über die Schwelle, an der sie zu spät kämen (Absatz „Unterbrechung und Provokation“ unter der Tabelle) |
| „Raise delay range" | 0 bis 0 s; Upstreams Vorgabe 3 bis 3 s wird ebenso auf 0 gesetzt (A1484) | der Gefallene liegt länger; er nimmt selbst an, wann er aufsteht (Konzept 11, „Zeitlicher Ablauf: Wirken, Landen, Annehmen“) |
| „Dispel delay range", „Auto-target delay range" | 0 bis 0 s | schon so. Die Reinigung wartet nie über die Schwelle, an der sie zu spät käme: Ein gefährlicher Zustand, der innerhalb von zwei GCDs abläuft (Verhängnis und ähnliche), wird beim nächsten freien GCD gereinigt (A500, A1323, Klasse zu seiner Vorgabe für Unterbrechung und Provokation). Zwei, weil Esuna ein GCD ist: Der nächste freie GCD kann einen ganzen GCD entfernt sein, und der Zustand geht erst rund 1 s nach dem Wurf (Konzept 07, „Reinigung oder Heilung“). Endete das Warten erst bei einem GCD Rest, käme die Reinigung nur noch, wenn der nächste GCD innerhalb von 1,5 s frei wird; sonst ließe RSR den Zustand als nicht mehr erreichbar laufen, und Verhängnis tötet. Preis: Von einer gewählten Verzögerung bleibt bei solchen Zuständen nur, was vor den letzten zwei GCDs liegt |
| „Downtime healing delay range" | 0,5 bis 1 s, bleibt | sie entprellt „nichts zu tun": Ein Augenblick ohne Ziel – ein Rudel stirbt, das nächste ist noch nicht gewählt – löste sonst eine Füllheilung statt des nächsten Angriffs aus (Upstream 5b16e58ed, „fix: add delay for heal when nothing to do"). Der Wert liegt auf einem flachen Stück (Absatz unter der Tabelle) |
| „Out of combat delay range" | 0 bis 0 s; Upstreams Vorgabe 2 bis 3 s wird beim Einlesen einer alten Datei auf 0 gesetzt (A1484) | Sprint und Peloton nach dem Kampf: Warten kostet Weg und erspart nichts (Absatz unter der Tabelle) |
| „Stop casting delay range" | 0,5 bis 1 s, bleibt | nur mit „Stop casting when the target dies" (ab Werk aus); beide ohne Wirkung: Stirbt das Ziel mitten im Wirken, bricht das Spiel den Zauber selbst ab, im Median 0,1 s nach dem Tod (134 von 134 Zaubern, deren Ziel mehr als 0,7 s vor dem Ende starb; 26 Mitschnitte, 22.12.2026). In den letzten 0,7 s geht der Zauber noch durch. Eine Verzögerung von mindestens 0,5 s läuft damit immer hinter dem Abbruch des Spiels her. Kürzer gestellt, bräche RSR höchstens in den letzten 0,7 s ab, in denen der Zauber sonst noch auf ein totes Ziel liefe, und gäbe den GCD um diese Spanne früher frei. Beide stammen von Upstream und bleiben: Anders als die entfernten Optionen des Beschwörers schaden sie in keiner Stellung, und jede entfernte Zeile ist eine Merge-Stelle |
| „Delay between clicks" | 0,1 bis 0,2 s, bleibt | kürzer als die Animationssperre jeder Aktion (das Spiel sperrt nach einer Aktion länger, als die Spanne höchstens erlaubt, 0,25 s): kein Preis im Kampf |
| Tastendrücke je Aktion | fest 2 bis 3 | simulierte Tastendrücke auf der Leiste, kein Einfluss auf die Aktion; die Einstellung „Presses per action" hat Upstream entfernt (f1ef35ea1) |

**Die beiden Entprellungen** („Downtime healing delay range“, „Out of combat delay range“; A1484) sind keine Tarnung: Sie
warten ab, ob der Kampf gleich weitergeht. Ihr Wert hätte eine Größe zur Laufzeit, wenn eine Lücke eine erkennbare Länge
hätte – wenn also das Weiterkämpfen nach einer bestimmten Zeit unwahrscheinlicher würde. *Gemessen* (27 Mitschnitte, 24.12.2026):
- *Kampfzustand* (858 Lücken innerhalb eines Gebiets): Je Sekunde Warten kehrt der Kampf in den ersten fünf Sekunden
  gleichbleibend in 2 bis 3 % der Fälle zurück (13, 27, 19, 19 und 22 Lücken je Sekunde); neun Lücken waren kürzer als
  0,5 s. 93 % dauerten über 3 s, mehr als die Hälfte über 20 s. Warten sagt also nichts darüber, ob der Weg beginnt. Bei 2 bis 3 s
  kommt der Heiler oder Tank auf Wegen, die kürzer sind als der Sprint (20 s außerhalb des Kampfes, danach Trab), um bis zu 0,6 s später an
  (2,5 s ohne die 30 % des Sprints, aufgeholt im Sprinttempo; die 30 % nennt kein Wirktext, unbelegt). Peloton hat
  keinen Preis: Es endet mit dem nächsten Kampf und steht nach 5 s wieder bereit. Ab Werk 0.
  *Preis:* In 7 % der Lücken beginnt der Kampf binnen 3 s wieder, und Sprint fehlt ihm für höchstens eine Minute.
- *Füllheilung* (leere GCDs der Heiler anderer Spieler im Kampf, 13.048 ab 0,5 s): Ob seit 0,3, 0,5, 1 oder 2 s nichts
  ging, der nächste Angriff folgt in 22, 19, 16 und 13 % der Fälle binnen einer halben Sekunde. Auch hier gibt es
  keine Länge, nach der die Lücke „echt“ ist. Kürzer warten heißt mehr Heilung, und je begonnener Heilung fällt der nächste Angriff bis zu einem
  GCD später (Cure wirkt 1,5 s, sperrt aber 2,5 s); länger warten umgekehrt. Bei 0,5 s kostet jede fünfte Füllheilung einen Teil dieses GCDs, vier von
  fünf fallen in eine Lücke, die ohnehin leer bliebe; das Messmaß sind leere GCDs anderer Heiler, die auch aus Bewegung entstehen, ein Ersatzmaß also. Der Wert
  bleibt und bleibt wählbar. Wer unter einer Heilschwelle steht, wartet nie: Die regulären Heilpfade laufen davor.

*Optionen und Falsifikation* für die Voreinstellungen der Tarnung (A338, A358, A500):
- (0) Nullvariante, Upstreams Vorgaben (Unterbrechung und Provokation 0,5 bis 1 s, Wiederbelebung 3 s): Eine
  Unterbrechung verpasst einen Zauber mit weniger Rest als die Verzögerung, ein Gefallener liegt bis zu 3 s länger.
  Verworfen.
- (a) Die Einstellungen entfernen: nähme ihm die Wahl, wie sichtbar er RSR nutzt. Verworfen.
- (b) Ab Werk 0, wählbar nur unter der Schwelle, an der sie zu spät käme (Absatz „Unterbrechung und Provokation“).
  Gewählt.
- Falsifikation: (1) kein Defekt – widerlegt, weil jede Verzögerung über dem Rest des Zaubers die Unterbrechung
  verpasst; (2) Option falsch – (b) nimmt ihm nur die Verzögerung über der Schwelle, an der sie zu spät käme;
  darunter wählt er die Tarnung selbst; (3) ausgeliefert, und nichts
  ändert sich – gespeicherte Konfigurationen behielten Upstreams alte Werte; deshalb setzt `Configs.Migrate` genau diese
  beim Laden auf 0, ebenso die der Wiederbelebung und des Wartens nach dem Kampf. Der Wert war die Vorgabe, die alte
  Datei schrieb ihn ungefragt mit; wer eine Wartezeit will, stellt sie danach neu ein.

**Unterbrechung und Provokation** (A338, A500). „Interrupt delay range" und „Provoke delay range" verzögern vom
Erscheinen des Ziels bis zur Wahl. Upstream hatte sie beim Umbau der Zielsuche vom Leser getrennt (527414d60, 2024) und
in 7.5.7.14 entfernt, weil sie dort keinen Leser hatten (0c44a19ac); der Fork liest sie, weil ihr Text bindet und ob RSR
weniger mechanisch aussehen soll, seine Entscheidung ist. Ab Werk ändert sich dadurch nichts. Wählbar bleibt die
Verzögerung nur unter der Schwelle, an der sie zu spät käme (seine Vorgabe, 03.11.2026):
- *Unterbrechung:* Bleibt dem Zauber nur noch ein GCD, geht sie sofort (`TargetUpdater`).
- *Provokation beim Gegner eines anderen Tanks* (in Gefahr oder vor einem Tankbuster, „Take the enemy from a co-tank in
  danger"): keine Verzögerung. Hier ist jeder Augenblick der, in dem der Tankbuster auf den Falschen fallen kann.
- *Provokation eines Gegners, der sich einem anderen Mitglied zuwandte:* Sie wartet höchstens, bis er dieses Mitglied schlagen kann, also bis er in
  seiner Angriffsreichweite steht, auf es wirkt oder es schon getroffen hat (`TargetUpdater.ProvokeCannotWait`). Seine Angriffsreichweite ist die des
  Autoangriffs, den er in diesem Kampf zeigte (meist 3 Yalm, bei Fernkämpfern 25); vor dem ersten die des gewöhnlichen Angriffs im Spielblatt. Im Kampf: Ein Gegner läuft auf den Heiler
  zu; unterwegs darf die Provokation warten, bei der Ankunft geht sie. Bis zum ersten Treffer zu warten, wäre zu spät: Nach dem Tod des Tanks
  wendet sich ein Boss dem Heiler zu, der oft schon in Reichweite steht, und in schwerem Inhalt kann sein erster Schlag töten.
- *Alte Werte:* Gespeicherte Konfigurationen mit genau Upstreams alter Vorgabe (0,5 bis 1 s) werden beim Laden auf 0
  gesetzt (`Configs.Migrate`, eigene Zählung `ForkVersion`, damit ein Versionssprung von Upstream sie weder überspringt
  noch wiederholt). Andere Werte bleiben; die Schwellen begrenzen sie im Kampf.

### Ziele

Wen RSR angreift („Engage settings"), welche Markierungen gelten, FATE-, Jagd- und Questziele, Bildschirm und
Sichtkegel, Übungspuppen: Absichten, die das Spiel nicht kennt.

- **„Engage settings" bleibt seine Entscheidung.** Ein Angriff auf einen ungebundenen Gegner zieht ihn. Ab Werk greift
  RSR in der Gruppe nur gebundene Gegner an, also zählt auch die Flächenschwelle eines Tanks nur sie (Konzept 03, „Die
  Einstellung „Engage settings“ gilt auch für Flächen“). Ungebundene Gegner mitzuzählen hieße, mit der Fläche zu ziehen,
  was der Spieler nicht gezogen hat – ein zweites Rudel, eine Patrouille. Den Preis eines solchen Fehlgriffs trägt die
  Gruppe, der Gewinn wäre eine Fläche einen GCD früher; Sicherheit vor Schaden. *Gegenposition:* Upstream beschriftet
  „All targets in range of any action (tanks, AutoDuty)“ als Wahl für Tanks, und ein Tank im Wall-to-Wall will jedes
  Rudel auf dem Weg. Nur weiß RSR nicht, welches Rudel er mitnehmen will – das Rudel vor der Bosstür, die Patrouille im
  Rücken –, also bleibt die Wahl je Job bei ihm, die Voreinstellung bei der vorsichtigen. Für Flächen gilt dieselbe
  Grenze: Einen Gegner, den RSR nach „Engage settings“ nicht angriffe, trifft auch keine Fläche; „Don't pull new enemies
  with AoE“ (ab Werk aus) entscheidet allein nur mit „All targets in range of any action (tanks, AutoDuty)“ (Konzept 03,
  „Flächen, die Gegner treffen, und Gegner, die noch nicht kämpfen“).
- **„Boss time to kill" (90 s)** entscheidet nur noch über Gegner, denen das Spiel keinen Bossrang gibt (A1483). Der Rang
  im Blatt `BNpcBase` (2 oder 6, `IsBossFromIcon`) sagt, ob ein Gegner ein Boss ist, und er geht der Schätzung vor.
  *Gemessen* (27 Mitschnitte, 24.12.2026, 435 gefallene Bosse, 2.506 gewöhnliche Gegner, Schätzung über 30 s wie im Code): Die 90 s
  erkannten einen Boss in 66 % seiner Kampfsekunden, 153 von 435 nie; einen gewöhnlichen Gegner hielten sie in 11 % der
  Sekunden für einen Boss, die Rudelgegner der Dungeons (Rang 3) in den ersten acht Sekunden in 22 %. Boss heißt hier: mit Bossrang im Blatt;
  dass der Rang trägt, was die Verbraucher brauchen, zeigt die Gegenprobe an Abtausch: 42 Gegner mit Bossrang schlugen in ihn, keiner nahm Gemach
  an, von 265 Rudelgegnern mit Rang 3 taten es 222 (A1483). *Schwäche:* Ein Boss, der stufensynchron in Sekunden fällt, zählt ebenfalls sofort als Boss; Regeln
  mit eigener Restzeit (DoT, Burst) fragen sie zusätzlich. *Folge:*
  `IsBossFromTTK` nennt jeden Gegner mit Bossrang einen Boss, sofort und in jeder Phase; ohne Rang gilt weiter die Zahl
  (langlebige Gegner der offenen Welt). Wo ein falscher Boss schadet, zählt der Rang allein: bei der Zahl der Gegner für
  Abtausch und beim Ansturm der Tanks als Schaden (Konzept 02).
- **„Dying time to kill" (10 s), „Dying HP" (2 %)** bleiben als gemeinsame Antwort auf „stirbt gleich“. *Gemessen* an
  denselben Mitschnitten: Unter 10 s geschätzter Restzeit lebt ein Boss im Median noch 6,3 s, ein gewöhnlicher Gegner
  4,2 s; über 20 s sind es bei 14 % und 1 %. Unter 2 % LP sind es 2,4 s und 1,3 s. Ihre Verbraucher brauchen genau
  diese Größenordnung: ob True North (10 s) noch lohnt, ob ein Schlaf noch lohnt, ob ein Schalter des Spielers für das
  Kampfende greift. Wo die Rechnung eine andere Frist verlangt, fragt die Regel selbst: Leisten und Ladungen am
  Kampfende nach den verbleibenden GCDs und dem nächsten Fenster (Konzept 03, „K2 – Kampfende: Grundlagen“), DoTs nach
  ihrer Laufzeit („Time to kill“ je Aktion).
- **„Only use damaging gap closers within this distance"** ist seine Haltung zum Risiko, in seinem Profil gesetzt
  durch seine Spielweise (nichts, was ihn aus sicherer Position holt): Wie weit ihn ein Sprung aus seiner Position holen
  darf, weiß das Spiel nicht. Wirkung, Zielwahl und Preis: Konzept 03, „Abstand für Sprungangriffe“.

### Heilung

**Haltung mit Laufzeiturteil, so gebaut.** Die acht Heilschwellen je Job, die Rollenschwellen („Heal tanks first",
„… healers first", „… yourself first") und die Schwelle für Füllheilungen sind seine Grenzen. Wann eine Lage sie
erreicht, urteilt die Laufzeit: „Heal ahead of incoming damage" liest statt der Gesundheit jetzt die beim Eintreffen
einer jetzt begonnenen Heilung (Konzept 08, „Die Vorausschau: Gesundheit beim Eintreffen der Heilung“), „Choose the heal
target by danger" die Gefahr statt der Rolle (Konzept 07, „Gefährdungsklassen statt einer Kette von Kurzschlüssen“).
Jede Heilschwelle der Standardrotationen der Heiler liest diese Vorausschau: die auf ein Mitglied über
`GetForecastHealthRatio`, die auf den Gruppendurchschnitt über `PartyMembersForecastAverHP`, die Füllheilung („When
the lowest party HP is below") über das vorausberechnete Minimum; welche Schwellen auf den Durchschnitt das sind und
was es im Kampf ändert: „Die Schwellen auf den Gruppendurchschnitt“.

**Durch Messung ersetzen: geprüft, keine Schwelle ersetzt.** Seine Frage (31.10.2026), ob Startschwellen, die
Streuung für Flächenheilungen und die Trennung von Fähigkeit und Zauber Erkenntnissen aus dem Spiel weichen können,
mit seinen Kriterien: „es soll ja nicht großartig überheilt werden, die spieler sollen nie richtig in gefahr geraten"
(Vorgabe für die Heilung), „optimal wäre es doch, dass in endeffekt alle spieler immer bei voller gesundheit sind bzw.
knapp darunter, damit auch die natürliche regeneration genutzt werden kann" (Vorschlag; die Regeneration ist ein
Hinweis), „hier lieber die einstellungen belassen, wenn das neue modell probleme bereiten könnte" (Vorgabe für diese
Prüfung).

- **Was RSR schon misst, urteilt schon.** Den Verlauf jedes Mitglieds netto aller Heilungen, Barrieren und HoT-Ticks
  (die Vorausschau, Konzept 08, „Die Vorausschau: Gesundheit beim Eintreffen der Heilung“), den angekündigten Treffer
  und wen er gefährdet (die Heilung davor), die Gefahr für die Zielwahl (Konzept 07, „Gefährdungsklassen statt einer
  Kette von Kurzschlüssen“), die laufenden HoTs für die HoT-Spalte, die Heilmenge je Aktion (für Lux Solaris, Konzept
  08, „Was ein Baustein mehrfach trägt“).
  Was keine Messung vorhersagt, ist der Treffer ohne Vorwarnung – eine Fläche ohne Wirkbalken, eine verpatzte Mechanik,
  ein Ausreißer der Autoangriffe. Gegen ihn hilft nur Gesundheit, die schon da ist, und wie viel davon, ist seine
  Haltung zum Risiko. Das ist, was die Startschwellen setzen.
- **Die natürliche Regeneration** gibt je 3-s-Tick 1 % der maximalen HP im Kampf und 10 % außerhalb (Konzept 07,
  „Heilung außerhalb des Kampfes“, *Die natürliche Regeneration*). Sie wirkt bei jeder Gesundheit unter voll gleich –
  „knapp darunter" nutzt sie nicht besser als „deutlich darunter"; voll geheilt verfällt sie. Die Heilungen nach den
  Schwellen überheilen am Einzelziel wenig, in der Fläche bis zur Hälfte (seine Mitschnitte vom 25. und 26.10.2026):
  Afflatus solatii und Tetragrammaton je etwa 8 %, Vitra 18 %, Resega bis 35 %, Resedra 48 %
  (eine Fläche über alle acht; ihre Flagge liest bei mehr als vier Mitgliedern die vier niedrigsten). Die große
  Überheilung kommt von Aktionen, die unabhängig vom Bedarf fallen: Afflatus laetitiae am Lilien-Überlauf (62–67 %,
  bezahlt von Afflatus miseriae) und Assise, eine Schadensfähigkeit auf ihrer Abklingzeit (84–97 %).
- **Im Modell** (`heal_policy_model.py --rules`; ein Heiler in der Leichtgruppe, zwei in der Vollgruppe; Treffer je Lage
  zufällig; die Heilung vor dem angekündigten Treffer und die Hilfe vor dem Tankbuster wie im Plugin; natürliche
  Regeneration wie gemessen; 6000 Kämpfe von 180 s je Lage auf denselben Zufallszahlen, gerechnet 31.12.2026) ist keine
  Messregel in jeder Lage mindestens so gut wie die festen Schwellen bei gleichem Preis. Tote je 100 Kämpfe, daneben die
  Heilzauber je Kampf über alle Heiler; der Standardfehler der Differenz zu den festen Schwellen liegt bei höchstens 0,6
  in der Leichtgruppe, 0,3 im Raid und 1,4 bei Treffern auf einen Teil (für „nur bei Gefahr“ 1,6, 2,1 und 2,1):

  | Regel | Leichtgruppe, Treffer ohne Vorwarnung | Raid | Vollgruppe, Treffer auf zwei bis sechs | Überheilung (dieselbe Folge) |
  |---|---|---|---|---|
  | feste Schwellen | 5,1 · 22,4 | 3,9 · 26,7 | 82 · 45,5 | 5 · 21 · 35 % |
  | um 10 Punkte höher | 0,5 · 25,2 | 2,6 · 29,8 | 77 · 47,9 | 10 · 24 · 40 % |
  | um 20 Punkte höher | 0,0 · 28,1 | 2,2 · 34,4 | 76 · 49,1 | 20 · 33 · 44 % |
  | heilen, wo die Heilung ganz trifft | 0,3 · 26,7 | 2,2 · 32,6 | 75 · 48,6 | 15 · 33 · 39 % |
  | dasselbe nur mit Fähigkeiten und Lilien | 1,8 · 24,6 | 2,8 · 29,3 | 82 · 46,3 | 10 · 27 · 36 % |
  | gelernte Startschwelle je Mitglied | 6,6 · 20,8 | 3,1 · 27,7 | 82 · 44,8 | 4 · 24 · 35 % |
  | feste Schwellen, Fläche statt Einzelheilung, wo sie mehr heilt | 1,3 · 21,5 | 2,8 · 25,9 | 76 · 42,8 | 11 · 27 · 39 % |
  | nur bei Gefahr | 85 · 17,1 | 52 · 25,4 | 130 · 40,0 | 3 · 22 · 31 % |

  Im Dungeon stirbt unter keiner Regel jemand; am Boss mit nur angekündigten Treffern unter keiner außer der gelernten
  Schwelle (0,2) und „nur bei Gefahr“ (8,4).
  - „Heilen, wo die Heilung ganz trifft" (sein Bild wörtlich) ist so sicher wie um 20 Punkte höhere Schwellen und braucht
    dafür 0,5 bis 2 Heilzauber weniger je Kampf bei bis zu 6 Punkten weniger Überheilung (im Raid gleich viel, im Dungeon 12 mehr). Gegen die
    festen Schwellen kostet es bis zu 6 Heilzauber und 4 bis 26 Punkte genutzte Regeneration. Die Messgröße ist also keine neue
    Fähigkeit, sondern dieselbe Haltung zum Risiko zu einem kleineren Preis; die Haltung wählt er mit den Schwellen.
  - Eine aus den bisherigen Treffern je Mitglied gelernte Startschwelle ist im Raid sicherer, in der Leichtgruppe
    gefährlicher: Bis zum ersten großen Treffer setzt sie zu tief an. Nur bei Gefahr zu heilen kostet überall Tote.
  - Aufstocken nur mit kostenlosen Mitteln – Fähigkeiten und Lilien, wo sie ganz treffen – ist in der Leichtgruppe und im Raid sicherer als die festen
    Schwellen, bei Treffern auf einen Teil nicht, und kostet außerhalb des Dungeons trotzdem 1 bis 3 Heilzauber: Was früh fällt, fehlt später und wird mit Zaubern ersetzt. In der Leichtgruppe und bei
    Treffern auf einen Teil ist es weniger sicher als um 10 Punkte höhere Schwellen, im Raid gleich innerhalb der Streuung. Fähigkeiten schon
    bei vollen Ladungen zu verbrauchen, bringt neben der Flächenregel fast nichts (Raid und Treffer auf einen Teil je 24.000 Kämpfe,
    die übrigen Lagen 6000): bei Treffern auf einen Teil 1,2 ± 0,5 Tote weniger von 74 bei gleich vielen Heilzaubern, im Raid 0,3
    Heilzauber weniger bei gleich vielen Toten, sonst kein Unterschied. Dafür fiele eine Heilung über der Schwelle, die der Spieler
    für sie eingestellt hat; deshalb nicht gebaut.
  - Die festen Schwellen mit der Regel „Die Fläche statt der Einzelheilung, wo sie mehr heilt“ (Konzept 07, A1481) sind in
    jeder Lage mindestens so sicher wie ohne sie und kosten außerhalb des Dungeons weniger Heilzauber (im Dungeon 0,2 mehr). *Preis:* 4 bis 7 Punkte
    mehr Überheilung, bezahlt mit Heilung, die niemand braucht, nicht mit Leben oder Zaubern. So gelten sie im
    Plugin; die erste Zeile der Tabelle ist der Vergleich ohne diese Regel.
  - *Wie oft Treffer ohne Vorwarnung kommen* (43 Mitschnitte vom 05. bis 30.12.2026, Treffer auf Mitglieder außer Tanks ab 15 % ihrer LP
    und unter ihren ganzen LP; angekündigt heißt: dieselbe Aktion, nach Id oder Name, wirkte ein Gegner binnen 10 s, oder ihre Quelle beendete binnen
    2,5 s ein Wirken): je 180 s Kampf in der Leichtgruppe 0,9 (646 Kampfminuten), in Vollgruppe und Allianz 5,5 (1.026); ab 40 % der LP
    sind es 15 und 19 % davon. Die Lagen oben sind Belastungsproben mit mehr Treffern dieser Art: in der Leichtgruppe rund 10 je 180 s, im Raid 8.
  - *Mit der gemessenen Häufigkeit, Breite und Größe* (zwei eigene Lagen des Modells, 6000 Kämpfe je Zelle, gerechnet 01.01.2027; mit der
    Regel „Die Fläche statt der Einzelheilung, wo sie mehr heilt“; in Klammern der Standardfehler der Differenz zu den Schwellen ab Werk):

    | Alle vier Startschwellen | Leichtgruppe: Tote je 100 Kämpfe | Sekunden unter 30 % · Heilzauber | Raid: Tote je 100 Kämpfe | Sekunden unter 30 % · Heilzauber |
    |---|---|---|---|---|
    | 10 Punkte tiefer | 2,5 (0,3) | 2,0 · 12,6 | 21,0 (0,7) | 6,0 · 15,1 |
    | 5 Punkte tiefer | 1,9 (0,2) | 1,1 · 13,8 | 19,2 (0,6) | 5,2 · 18,9 |
    | ab Werk | 1,3 | 0,6 · 15,3 | 19,2 | 4,7 · 22,8 |
    | 5 Punkte höher | 1,0 (0,2) | 0,4 · 17,0 | 18,4 (0,5) | 4,2 · 26,1 |
    | 10 Punkte höher | 1,1 (0,2) | 0,3 · 18,5 | 17,6 (0,5) | 3,8 · 27,7 |

    Im Raid retten auch um 10 Punkte höhere Schwellen nur jeden zwölften. Die Reihenfolge der Regeln bleibt wie oben: Ohne die
    Flächenregel sterben 2,6 und 21,3 statt 1,3 und 19,2, bei mehr Heilzaubern. „Heilen, wo die Heilung ganz trifft“ ist so sicher wie um
    10 Punkte höhere Schwellen (0,9 und 18,1) und kostet hier mehr, 20,0 und 29,2 Heilzauber. Die gelernte Startschwelle verliert in der
    Leichtgruppe doppelt so viele wie die Schwellen ab Werk (2,7); im Raid liegt sie nahe bei ihnen (18,5) und kostet 1,7 Heilzauber mehr.
  - *Schluss für die Voreinstellung:* Einen Knick, ab dem höhere Schwellen nichts mehr retten, gibt es nicht; jede Stellung tauscht Leben gegen Heilzauber.
    Von den Schwellen ab Werk aus kostet ein gerettetes Leben rund 500 Heilzauber in der Leichtgruppe (5 Punkte) und rund 320 im Raid
    (10 Punkte); nach unten spart ein verlorenes rund 270 in der Leichtgruppe (5 Punkte). Sie bleiben die Voreinstellung: Tiefer
    stirbt in der Leichtgruppe messbar jemand mehr. Höher gibt die Gruppe ein Mehrfaches des Schadens her, den ein Tod sie kostet
    *[Schätzung: ein Heilzauber ersetzt einen Angriff von rund 350 Potenz, 320 davon rund 112.000; ein Tod kostet mit Liegezeit,
    Schwäche und Wiederbelebung rund 12.000]*, und Sicherheit wiegt mit der Wahrscheinlichkeit (CLAUDE.md, „Spielweise“). *Gegenargument:* Ein Tod
    kann den Versuch kosten. Zöge etwa jeder zweite einen Abbruch nach sich, lohnten höhere Schwellen *[Schätzung aus derselben Rechnung]*; in
    blindem Fortschritt kann das so sein, und dafür hebt der Spieler sie.
  Als Ersatz der Schwellen ist keine Messregel gebaut: Die gelernte Startschwelle und das Heilen nur bei Gefahr kosten in
  einer Lage Leben; „Heilen, wo die Heilung ganz trifft“ zwänge jedem Spieler die höhere Sicherheit auf, die er sonst mit
  den Schwellen selbst wählt (seine Vorgabe, die Einstellungen zu belassen).
  *Auch nicht als wählbare Haltung* (A1481): Mit der Flächenregel erreichen die vorhandenen Regler dieselbe Sicherheit
  billiger. Alle vier Startschwellen um 10 Punkte höher (Einzelziel: Fähigkeit 80, Zauber 75; Fläche: Fähigkeit 85,
  Zauber 75) gegen „Heilen, wo die Heilung ganz trifft“, je 6000 Kämpfe, Tote · Heilzauber: Leichtgruppe 0,2 · 24,7
  gegen 0,3 · 26,7; Raid 2,3 · 30,8 gegen 2,2 · 32,6; Treffer auf einen Teil 76 · 47,4 gegen 75 · 48,6, alle Unterschiede der Toten in der
  Streuung. Im Dungeon kosten die höheren Schwellen 1,3 Heilzauber mehr (3,7 gegen 2,4), ohne dass dort jemand stirbt. Eine eigene
  Einstellung brächte dem Spieler nichts, was er nicht schon wählen kann.
- **Je Einstellung:** Die vier Startschwellen bleiben (Haltung gegen Treffer ohne Vorwarnung). Die HoT-Spalte bleibt: Ab
  Werk senkt ein voller HoT die Schwelle der Zauber um 10 Punkte (Einzelziel 65 auf 55, Fläche 65 auf 55), die der
  Fähigkeiten um 5 (Einzelziel 70 auf 65) und 20 (Fläche 75 auf 55); 10 Punkte sind etwa ein Tick von Regena auf einem
  Damage Dealer (250 Potenz je Tick; eine Heilung von 800 Potenz gab an seinem Abend vom 25.10. im Median 31 % der
  maximalen HP des Ziels). Doppelt gezählt wird der Tick nicht: Die Vorausschau rechnet die Ticks bis zum Landen der Heilung, die niedrigere Schwelle
  steht für die danach. Eine gemessene Anrechnung des Ticks gäbe für Regena dasselbe, für schwächere HoTs weniger,
  vor dem ersten Tick nichts; im Kampf verschiebt das die Schwelle um wenige Punkte, nicht modelliert. „AoE heal HP
  spread" bleibt (eigener Punkt in diesem Abschnitt). Fähigkeit vor Zauber bleibt: kostenlose Fähigkeiten schon über der
  Schwelle zu verbrauchen, ist nicht billiger als höhere Schwellen (*Im Modell*). Die Rollenschwellen ordnen nur das
  Ziel (Konzept 07, „Die Rangfolge der Zielwahl“). „When the lowest party HP is below" setzt dieselbe Haltung für die
  Füllheilung, wo kein Ziel angreifbar ist, und begrenzt sie auf die Mitglieder darunter (Konzept 07, „Die Füllheilung:
  heilen, wenn nichts anderes zu tun ist“).
- **Flächenheilung, die im Wirken überflüssig wird:** Von 430 eigenen Flächen-Heilzaubern, bei deren Beginn jemand unter 75 % stand, landeten 105 (24 %), als
  niemand mehr darunter stand (34 Mitschnitte vom 01. bis 30.12.2026; bei anderen Heilern 351 von 767). Jeder kostet MP und den Rest eines GCDs.
  *Regel:* Dieselbe Einstellung, die Einzelheilungen abbricht, gilt auch für sie, mit denselben fünf Bedingungen je Mitglied (Konzept 07, „Einen Heilzauber
  abbrechen, den andere überflüssig gemacht haben“): Abbruch erst, wenn kein getroffenes Mitglied sie noch braucht und die Heilung anderer es dorthin brachte. Sie
  bleibt ab Werk aus: Ein abgebrochener Zauber fehlt als Polster gegen den nächsten Treffer. Solange ein Flächentreffer auf die Gruppe angekündigt ist, läuft der
  Zauber immer zu Ende.
- **Nicht gebaut, zu klein:** Die Lilie am Überlauf auf Afflatus solatii statt laetitiae, wo sie mehr heilt, hätte an
  seinen Abenden bis zum 31.10.2026 (A470) 0 und höchstens 4 % mehr wirksame Lilienheilung gebracht (nicht jede fiel am
  Überlauf).
- **Wenn er die Gruppe voller halten will:** Um 10 Punkte höhere Schwellen senken bei gemessener Trefferhäufigkeit die Zeit unter 30 % in der Leichtgruppe
  von 0,6 auf 0,3 s je 180 s und die Toten im Raid von 19,2 auf 17,6 je 100 Kämpfe. Preis: 3 Heilzauber je Kampf in der Leichtgruppe, 5 im Raid über beide
  Heiler (3 bis 4 % ihrer GCDs) und 4 bis 5 Punkte Überheilung. Das lohnt in blindem Fortschritt, wo ein Tod den Versuch beendet und die Gruppe
  Mechaniken noch verpatzt: In der Belastungsprobe sinken die Toten der Leichtgruppe von 1,3 auf 0,2. 20 Punkte höher ist sein Bild (*Im Modell*).

- **Die Schwellen auf den Gruppendurchschnitt.** Horoscope und Lady of Crowns (Astrologe), Holos und Pneuma (Weiser),
  Fey Blessing und Indomitability unter der Notfallschwelle sowie Recitation mit Indomitability (Gelehrter) vergleichen
  die Gesundheit beim Eintreffen, nicht den Stand; der Text von „Heal ahead of incoming damage" nennt jede Heilschwelle
  (A182). Im Kampf: Pneuma als Gruppenheilung (ein GCD mit Wirkzeit) fällt um die Strecke früher, die die Gruppe bis
  zum Eintreffen verliert; bei den Fähigkeiten reicht die Vorausschau nur über die Animationssperre, dort ändert sich
  fast nichts. Mit der Vorausschau aus lesen die Schwellen den Stand.

- **Schutzschwellen der Rotationen lesen die Gesundheit ohne Vorausschau** (Cover, Intervention, The Blackest Night,
  Tengentsu des Samurai). Keine Lücke: Die Vorausschau einer sofort wirkenden Fähigkeit reicht nur über die
  Animationssperre (`GetForecastHealthRatio(instant)`), und der Text von „Heal ahead of incoming damage" nennt
  Heilschwellen, nicht Schutz.
- **„AoE heal HP spread"** wählt zwischen Flächen- und Einzelheilung über die Streuung der Gesundheit. Die Rechnung über
  die wirksame Heilmenge – Fläche, wo sie mehr von dem heilt, was fehlt, als die Einzelheilung auf dem, dem am meisten
  fehlt – gilt daneben als eigene Regel (Konzept 07, „Die Fläche statt der Einzelheilung, wo sie mehr heilt“; Gewinn im Modell oben). Die
  Streuung bleibt für die Flächenflagge: Vor der ersten Landung im Gebiet ist keine Heilmenge gemessen.
- **„Stop healing when enemies will die within"** gilt für jede Rolle, wie ihr Text sagt („In combat, automatic healing
  stops when the enemies' average time to kill is below this“): Sterben die Gegner im Mittel früher, heilt niemand mehr
  automatisch (`StateUpdater.CanUseHealAction`, `PackTimeToKill`). Sie weicht wie jede strategische Rückhaltung bei
  Gefahr: sobald ein lebendes Mitglied in Gefährdungsklasse 1 steht oder ein angekündigter Flächentreffer eines dorthin
  brächte (`AreaDefenseDanger`, Konzept 08, „Die Stufen“). Grund: Am Ende eines Rudels spart sie dem Heiler GCDs und MP
  für Heilungen, die der Tod der Gegner überflüssig macht; ohne die Ausnahme fiel sie früher in einen Ausfall, den er
  gemeldet hat – der Weißmagier wirkte Sanctus, während der Tank unter 20 % stand, weil die mittlere Zeit bis zum Tod
  des Rudels unter 8 s lag. Der Fork hatte die Heiler deshalb ausgenommen; das nahm dem Heiler die Ersparnis ganz und
  widersprach dem Text. Preis: Ein Mitglied, das am Ende eines Rudels knapp über Gefährdungsklasse 1 steht, bekommt
  keine Heilung, bis es hineinfällt oder die Gegner sterben. Folgt das nächste Rudel sofort, geht es so in den nächsten Kampf; dort öffnen die
  Heilschwellen mit dem ersten GCD wieder.
- **„Heal a target under an invulnerability only below this HP"** ist eine Haltung (wie tief ein Tank unter
  Unverwundbarkeit fallen darf); Living Dead folgt eigenen Regeln (Konzept 09, „Living Dead ist ein Zeitproblem, kein Zustandsproblem“).

### Abwehr

Die Regeln des Forks urteilen selbst und sind ab Werk an; ihr Schalter ist Notausschalter: Tankbuster-Plan und „Spend
only the mitigation a measured tankbuster needs" (Konzept 09, „Gemessener Tankbuster: das geringste Mittel“), Übernahme
vom Mit-Tank (Konzept 09, „Die andere Seite: den Gegner einem Co-Tank in Gefahr abnehmen“), Streckung der
Gruppenwerkzeuge (Konzept 08, „Warum die Streckung richtig ist“), „Place them where they cover the most party members"
für Bodenflächen (Konzept 07, „Bodenflächen dort, wo die Gruppe steht“).

- **Pull-Abwehr: Gegnerzahl als Vorbote, der Verlauf für die großen Abklingzeiten.**
  „Use tank mitigation when this many enemies target you", „Health your mitigation waits for" und
  „Use tank mitigation below this HP" sind eine Haltung mit Laufzeiturteil wie die Heilschwellen: Die Einstellung sagt,
  wie nah am Rand er die Abklingzeiten zurückhält, der gemessene Verlauf urteilt, ob die Lage sie erreicht.
  Regel, Voreinstellungen und Modell: Konzept 09, „Die Abwehr im Pull“.
- **Ohne Heiler.** „Without a living healer, spend your defence to stay alive longer" (ab Werk an) ist eine Regel, die
  selbst urteilt: Lebt kein Heiler, öffnet die Einzelabwehr bei jedem Angriff auf ihn, und eine Minderung geht, sobald
  sie bis zum nächsten fälligen Tankbuster wieder bereit ist – fällig nach BossModReborn oder nach dem Abstand der
  Tankbuster in diesem Kampf (Konzept 08, „Ohne Heiler: den eigenen Tod hinauszögern“). Keine Zahl für ihn: Ob ein
  Heiler lebt, wann der nächste Tankbuster fällig ist und wie lange eine Abklingzeit läuft, liefert das Spiel. Der
  Schalter ist Notausschalter.
- **„Use invulnerability below this HP"** ist die letzte Stufe unter dem Tankbuster-Plan; die Stufe darüber urteilt
  am gemessenen Treffer (Konzept 09, „Gemessener Tankbuster: das geringste Mittel“). Haltung, nicht geändert.
- **Vorlaufzeiten der BossModReborn-Zeitleiste** (Fläche 5 s, Tankbuster 3 s, Rückstoß 3 s; nur mit „Use BossModReborn's
  timeline for proactive mitigation", ab Werk aus). Der Wert trägt eine Spieltatsache: Eine Minderung als Fähigkeit
  braucht bis zum Treffer die verbleibende Ausführungssperre oder die Restwirkzeit eines laufenden Zaubers (Konzept 08,
  „Der Verbraucher: vorausberechnete Gesundheit statt zweiter Mechanismus“, Vorlaufzeit der oGCD-Heilung) und darf nicht
  vor ihm ablaufen (ihre Wirkdauer, die die Jobregeln über `BMRShouldRefreshBefore` schon lesen). Bei einem Tank mit
  sofort wirkenden GCDs ist das die Ausführungssperre, bei einem Heiler mitten in einem Zauber dessen Restwirkzeit; 3 s
  für Tankbuster und Rückstoß und 5 s für Flächen decken beides, solange die Restwirkzeit darunter liegt. Eine
  Wiederbelebung ohne Swiftcast mit längerer Wirkzeit deckt kein Vorlauf, ebenso wenig Rainbow Drip (4 s), Creature Motif und Slipstream (je 3 s) vor
  einem Rückstoß: Beginnt einer davon kurz vor dem Vorlauf, kommt Surecast zu spät, und der Magier wird gestoßen. *Regel:* Der Vorlauf für den
  Rückstoß reicht mindestens bis zum Ende des nächsten Zaubers: Endete dieser erst nach dem letzten möglichen Druck, geht Surecast vor ihm, frühestens so, dass
  seine Wirkdauer (6 s) den Rückstoß noch deckt. Ein solcher Zauber beginnt nicht, bevor Surecast liegt, solange Surecast bereit ist; fehlt es oder liegt es schon, hält
  nichts den Zauber. Das Warten ist durch den Rückstoß selbst begrenzt, und ein Sofortzauber geht weiter. Gleich für BossModReborns Zeitleiste und einen gelisteten Cast
  (`DataCenter.KnockbackOutruns`). Eine Untergrenze aus dem GCD änderte nur einen Wert, den er selbst unter einen GCD setzt – gegen den Text
  der Einstellung, die ihm die Wahl gibt. Die Ungenauigkeit der Vorhersage von BossModReborn ist nicht gemessen; sie
  wäre der eigentliche Grund für einen Spielraum. Nicht geändert.

### Wiederbelebung, Verbrauchsgüter, MP

- **Wen und womit wiederbelebt wird**, ob Swiftcast dafür bleibt: seine Entscheidung. Für ihn bleibt Swiftcast für
  die Wiederbelebung bereit; andere stellen Schaden davor und wählen das ausdrücklich ab (seine Vorgabe und seine
  Präzisierung, 03.11.2026: „meine regel ist meine regel"; A503). Einordnung: „Swiftcast: Wiederbelebung oder Schaden“;
  Regel: Konzept 11, „Swiftcast bleibt für die Wiederbelebung bereit“.
- **„Don't raise below this MP"** (2400) ist ab Werk genau der Preis der Wiederbelebung; das Spiel prüft den Preis
  ohnehin, die Einstellung wirkt erst darüber, als Rücklage für Heilungen. Seine Haltung. Der Weißmagier wirkt unter Thin
  Air auch darunter (`WhiteMageRotation`).
- **Tränke, Tinkturen, Phönixfeder:** Sie kosten außerhalb des Kampfes; seine Entscheidung.
- **„Use Lucid Dreaming below this MP"** (ab Werk 6400): Lucid Dreaming fällt unter einer MP-Schwelle, nicht auf
  Abklingzeit – seine Entscheidung (01.10.2026):
  „lucid dreaming ist absichtlich an mp gebunden, da ansonsten evtl. cast, wenn full mp und das fehlt später, wenn dann wirklicher bedarf an mp herrscht. auch das ist sicherheit!"
  Seine Präzisierung zur Höhe (24.12.2026): „klartraum bei 8000 ist verschwendung, man capt zu schnell nach oben und dann sind einige sekunden klartraum verschwendet“; „ich komme knapp bei 6400 raus“.
  Lucid Dreaming gibt je 3-s-Tick 550 MP (Potenz 55 im Wirktext, gemessen 750 je Tick mit den 200 der natürlichen
  Regeneration), über seine 21 s also 3850 und mit der Regeneration 5250. Bei 6400 MP läuft nichts über, sobald der Spieler in
  dieser Zeit 1650 MP ausgibt, knapp die Hälfte dessen, was durchgehendes Angreifen kostet (rund 3400).
  *Nachgespielt* an 28 Mitschnitten (MP-Verlauf je Kampfabschnitt ab 90 s ohne die tatsächlichen Lucid-Ticks, darauf die
  Regel). „Verfall“ ist, was je Einsatz von den 3850 MP über die volle Leiste läuft; „leer“ zählt die Abschnitte, in denen die MP
  unter 2400 fielen, den Preis einer Wiederbelebung:

  | Linie | sein Weißmagier (124): Verfall, leer | Heiler anderer Spieler (428): Verfall, leer | Beschwörer und Rotmagier anderer Spieler (230): Verfall, leer |
  |---|---|---|---|
  | 6000 | 27, 5 | 65, 58 | 40, 52 |
  | 6310 | 68, 4 | 103, 54 | 76, 49 |
  | 6400 | 89, 4 | 117, 53 | 84, 49 |
  | 7000 | 228, 3 | 239, 44 | 273, 44 |
  | 8000 | 733, 3 | 619, 37 | 796, 34 |
  | 9000 | 1120, 3 | 1040, 33 | 1534, 29 |

  *Im Kampf:* Bei 6400 verfällt rund eine halbe Sekunde je Einsatz, bei 8000 sind es drei bis vier. *Preis und Gegenthese:* Verfallene MP
  kosten für sich nichts, und die höhere Linie bringt trotz Verfall mehr MP je Stunde, weil Lucid Dreaming öfter fällt. Bei anderen Heilern reicht es mit 6400 in 53 statt 37
  von 428 Abschnitten nicht für eine Wiederbelebung, bei seinem Weißmagier in 4 statt 3 von 124. Wer oft aufhebt, stellt die Linie für den Job höher; The Balance nennt 70 bis 80 % MP (Konzept 14).
  *Verworfen, weil jede Regel auf derselben Linie zwischen Verfall und Leere liegt:* der gemessene Verbrauch der letzten 10, 20 oder 60 s oder des ganzen Kampfes
  (2,3 s Verfall und 42 leere Abschnitte bei 20 s, 1,3 s und 45 bei 60 s) und ein Zuschlag von 2400 MP, solange jemand am Boden liegt (446 MP Verfall, 42 leere Abschnitte). Eine feste Linie von
  7000 leistet dasselbe ohne Messung. Die Einstellung bleibt je Job die des Spielers.
  *Gespeicherte Werte:* Das heutige Dateiformat schreibt nur, was von der Vorgabe abweicht; eine neue Vorgabe gilt dort sofort.
  Die ältere Datei führt für jeden Job die alte Vorgabe. Beim Einlesen fällt deshalb genau die 6000 weg
  (`Configs.Migrate`); jeder andere Wert bleibt.
  *Andere Leser:* Zwei Regeln fragen nicht, wann Lucid fällt, sondern ob MP übrig sind: der frühe DoT in der Bewegung
  (Konzept 03, „Ein DoT vor seiner Zeit“) und der Schild des Weisen in der Pause (Konzept 03, „K6 – Aufbauende Abläufe je
  Job“). Sie lesen den Stand, von dem aus ein Lucid Dreaming die Leiste wieder füllt (`LucidRefillsFrom`: volle Leiste
  abzüglich der 3850, höchstens die Einstellung). Thin Air (Weißmagier) bleibt an der Linie der Einstellung: Fällt die MP
  unter sie, während Lucid abklingt, spart es früher; die letzte Ladung bleibt der Wiederbelebung.

### Takt

„Countdown lead time" (`CountDownAhead`, 0 bis 0,7 s, ab Werk 0,4 s) legt fest, wie lange vor dem Ende des Countdowns
der erste Angriff fällt: Ein Vorabzauber beginnt seine Wirkzeit plus diese Spanne vor dem Ende und endet um sie zu früh
(die vier Heiler, alle vier Magier, Schnitter Harpe, Paladin Holy Spirit); eine Sofortaktion fällt um sie vor dem
Ende (Ninja, die Provokation des Dunkelritters). Der Wert ist eine Haltung – wie früh vor der Null der Spieler zuschlagen will –, kein Ergebnis; geeicht
sind die 0,4 s so (A1484, 24.12.2026; der Wert seiner Konfiguration ist nicht bekannt): An 24 Countdowns aus 27
Mitschnitten lag der erste Treffer eines anderen Spielers im Median 0,85 s vor dem Ende des mitgeschriebenen Countdowns,
der erste eigene, wo
seine Figur den Kampf begann, 0,63 bis 0,86 s davor. Eine Automatik hätte nichts, woran sie sich hielte: Wann eine
Gruppe zuschlägt, ist ihre Gewohnheit, und schlägt jemand früher zu, beginnt der Kampf ohnehin, und die Rotation läuft
sofort. Ein kleinerer Wert ließe ihn nach der Gruppe beginnen, ein größerer träfe häufiger vor dem Tank. „Minimum update
interval“ (`MinUpdatingTime`, je Job, ab Werk 0) ist die Aktualisierung: RSR lässt die Durchläufe aus, bis seit dem
letzten diese Spanne vergangen ist (`MajorUpdater.OnUpdate`); bei 0 entscheidet es jeden Frame. Die Gruppe „Takt“ der
Tabelle zählt den Bestand vom 25.10.2026; am Code sind es heute (gezählt am 19.12.2026) diese drei – „Countdown lead
time“, „Action ahead“, „Minimum update interval“ –, dazu unter demselben Filter der Oberfläche „Delay between clicks“
und „Out of combat delay range“ (Tabelle oben). Ob eine Fähigkeit noch vor den GCD passt, urteilt die Laufzeit über die
Sperre und den gemessenen Rest, nicht „Action ahead“; die Regel, ihre Messung vom 11.11.2026 und die Voreinstellungen
von Sperrverkürzung und Bildratenausgleich stehen in Konzept 03, „Weben, Animationssperre und Latenz“.

### Kampflogik je Inhalt

36 Schalter (gezählt am 25.10.2026), ab Werk an, je einer für die Sonderlogik eines Kampfes (Immunität ohne passenden
Status, Zielreihenfolge). Das Urteil liest den Zustand des Kampfes; der Schalter nimmt sie heraus, wenn sie einmal
falsch greift. Richtig so.

### Rotationseinstellungen

| Art | Beispiele | Einordnung |
|---|---|---|
| Heil- und Schutzschwellen | „Health threshold for Cover", Essential Dignity je Ladung, Taurochole | Haltung; die Heilschwellen der Heiler lesen die Vorausschau |
| Gegnerzahlen | Aspected Benefic und Eukrasian Diagnosis vor dem Pull, Holy-Rückhaltung des Weißmagiers, The Blackest Night im Pull | Haltung, Vorbote vor dem gemessenen Verlauf; zur Pull-Abwehr der Tanks: „Abwehr“ |
| GCD-Heilungen anderen überlassen | „Use GCDs to heal" (Heiler: dem zweiten Heiler; Paladin, Rotmagier, Beschwörer: den Heilern) | Haltung (Schaden statt GCD-Heilung, solange andere heilen), mit der Gefahrenausnahme (A360): Steht ein Mitglied in der kritischen Klasse, heilt die Rotation trotzdem – sonst hinge das Überleben am Verhalten des anderen Spielers. Ab Werk an bei Weißmagier, Gelehrter, Astrologe (A433) und Weisem (A1361), aus bei Paladin, Rotmagier, Beschwörer |
| ausdrückliche Gefahrenschalter | Primal Rend „Dangerous", Crimson Cyclone „at any range", Forked Raiju „Dangerous" | seine Entscheidung gegen die eigene Sicherheit; ab Werk aus |
| Abstände | Stardiver, Dragonfire Dive, Primal Rend, Crimson Cyclone | unter der zentralen Grenze |
| Werte aus Leiste, Status und Abklingzeit | Sheltron bei 100 Oath, Paint-Grenze 5, Restzeiten für Reawaken, Death's Design bei 10 s, Lieddauern des Barden | Spieltatsachen; abzuleiten im Abgleich je Job mit The Balance (Konzept 14, „Vergleich mit The Balance“, für jeden Kampfjob abgeschlossen, A375 bis A414), weil dort ohnehin jede Regel des Jobs gegen den Guide steht |
| Opener, Reihenfolgen | Opener des Weisen und Dunkelritters, Liedfolge, Beschwörungsreihenfolge | Strategie; der Abgleich mit The Balance setzt die Voreinstellung |

**Anzeige wie bei jeder anderen Einstellung.** Eine Rotationsoption zeigt, dass sie vom Vorgabewert abweicht, und setzt mit
einem Klick zurück, mit „Undo“ im Hinweis danach; ihre Auswahltexte stehen in der Sprache des Fensters; ihr Hinweistext
erscheint in jeder Rotation, auch in der eines Inhalts (Phantomjobs, Bozja).
- *Herkunft:* Upstream gab dem Rücksetz-Symbol mit 7.5.8.29 jede allgemeine Einstellung, die Rotationsoptionen nicht; gerade
  sie weichen je Job voneinander ab, und ob ein Wert der eigene oder der Vorgabewert ist, war nur im Rechtsklickmenü durch
  Zurücksetzen herauszufinden. Die Auswahltexte sammelte Upstream für die Übersetzung ein, das Fenster zeigte aber immer
  den englischen Text, weil dieselbe Liste gespeicherte Werte erkennt.
- *Regel:* Gespeichert und in Befehlen erkannt wird weiter der Name der Auswahl oder ihr englischer Text; nur die Anzeige
  folgt der Sprache (`RotationConfigCombo.Shown`). Sonst verlöre ein Wechsel der Sprache die gespeicherte Wahl.
- *Preis:* Jede Zeile hat links Platz für das Symbol, auch ohne Abweichung, damit die Namen beim Ändern nicht springen.

**Einzeln geprüft** (sein Auftrag, 25.10.2026): jede der 243 Rotationseinstellungen an ihren Lesern im Code.
- *Leser:* jede wird gelesen.
- *Text gegen Code:* kein Widerspruch. Was „Set to 0 to disable" verspricht, hält der Code (Sheltron prüft `> 0`,
  Intervention und Cover mit einer Schwelle, die bei 0 nie greift).
- *Gegen seine Regel:* „Use GCDs to heal" aus ließ GCD-Heilungen neben einem lebenden zweiten Heiler auch für ein
  Mitglied weg, das gleich fällt – das Überleben hing am Verhalten eines anderen Spielers. Die Gefahrenausnahme heilt in
  der kritischen Klasse trotzdem (A360; „Sachstand“).
- *Swiftcast:* Ab Werk verbrauchen ihn für Schaden nur die Jobs ohne Wiederbelebung: der Piktomant mit zwei Schaltern
  (Rainbow Drip, Motiv), der Schwarzmagier mit zweien („Use Swiftcast + Transpose for instant Blizzard III“, „Use
  Swiftcast for movement“); für sie gilt die Rückhaltung für die Wiederbelebung nicht. Der Rotmagier nimmt ihn nur mit
  „Use Swiftcast for damage", ab Werk aus (C150, A503). Die Rotations-Swiftcasts des Beschwörers sind ab Werk aus, die
  Heiler halten ihn mit „Swiftcast restriction" für die Wiederbelebung, der Weißmagier die letzte Ladung von Thin Air.

**Churin- und Beiruta-Rotationen: Einstellungstexte gegen ihren Code.** Sein Auftrag vom 20.11.2026
(„die 104 restlichen texte auch prüfen“), Stand 20.11.2026 (A936). Je Einstellung der 13 fremden Rotationen ihr Text
gegen jede Stelle, die sie liest, auch über eine abgeleitete Eigenschaft.
- *Umfang:* 157 von 157 Einstellungen, gezählt am 20.11.2026 – 53 mit Zahl im Text, 104 ohne; ChurinMNK, ChurinBRD,
  ChurinDNC, ChurinMCH und ChurinDRK haben keine.
- *Deckungsgleich:* jede. Beispiele, die genau hinzusehen verlangten: Die Bewegungs-Prognosis des Weisen geht nur, wenn
  noch niemand einen Schild trägt (doppelte Verneinung in `CountMissing`); der Gelehrte wirft übrige Aetherflow-Stapel
  vor dem nächsten Aetherflow ab (`FreshAetherflowSoon`); der Weißmagier heilt im Burst nicht nur fürs Laufen
  (`CanUseMovementHeal`).
- *Befund ohne Vorlage (Richtung des Autors):* Die Kampfvorgabe „AAC Cruiserweight M4 (Savage)“ des ChurinSMN schreibt
  während des Kampfes die gespeicherten Einstellungen `AddCrimsonCyclone` und `SummonOrder` um und setzt sie danach
  nicht zurück; nach dem Kampf gelten die Werte der Vorgabe weiter. Ob das gewollt ist, entscheidet sein Autor.
- *Nach der Änderung des Forks:* „Uses Swiftcast or Acceleration“ (BeirutaRDM) gilt weiter – Acceleration immer,
  Swiftcast nur, wo die Rücklage für die Wiederbelebung ihn freigibt (Konzept 11, „Zustand von Spontaneität“, A936).

**Swiftcast: Wiederbelebung oder Schaden** (sein Vorschlag, dann seine Vorgabe, 03.11.2026:
„schaden wird häufiger generiert als rezz, also muss verhindert werden, dass swiftcast für rezz nicht bereitsteht, außer spieler will explizit nicht mit swiftcast rezzen";
A503). Einordnung: Die Rücklage ist zentral und gilt für jeden Job mit Wiederbelebung; ob Swiftcast doch Schaden macht,
ist die ausdrückliche Wahl des Spielers: Er schaltet „Raise with Swiftcast or Dualcast" (ab Werk an) ab oder einen
Schadensschalter der Rotation (ab Werk aus) ein. Regel, wählbare Lagen und Rechnung: Konzept 11,
„Swiftcast bleibt für die Wiederbelebung bereit“.
- *Antithese* „ein Schalter ist klarer als mehrere": für den Beschwörer zutreffend – er hat „Swiftcast for movement
  uptime" und die Swiftcast-Schalter auf Garuda und Ruby (Konzept 11, „Zustand von Spontaneität“) –, doch sie sind Upstreams und stufenabhängig; sie
  zu einem zusammenzulegen, hieße Upstreams meistgeänderte Datei umzubauen. Die Rücklage selbst ist zentral; nur die
  ausdrückliche Wahl sitzt bei der Rotation, die den Schaden kennt.

**Gefahrenschalter der Bewegung.** Jeder ausdrückliche Gefahrenschalter (Primal Rend, Crimson Cyclone, Forked Raiju,
Displacement nach Engagement, Corps-a-corps in Bewegung) ist ab Werk aus. Die Anstürme der Tanks mit Ladungen als
Schaden sind eine Option, ab Werk aus (Konzept 02, „Ansturm der Tanks im Kampf“). Die Vorstöße, die die Rotationen ab
Werk als Schaden nutzen (Corps-a-corps), stehen unter der zentralen Abstandsgrenze (Konzept 03, „Abstand für
Sprungangriffe“).

**Mit The Balance abgeglichen** (Spieltatsache oder Strategie, keine Spielerentscheidung):
- Restzeiten von Swift und Hunt vor Reawaken (je 10 s) und der Bündelzeitpunkt vor Serpent's Ire (75 s), Viper (A387):
  The Balance nennt für beide keine Zahl; der Reawaken-Ablauf dauert laut Spielblatt 13,2 s, unter Swiftscaled 11,22 s,
  sein letzter Schlag fällt nach rund 8,7 s – die 10 s decken ihn mit kleinem Polster. Die 75 s sind die
  Bündelstrategie, keine Spieltatsache
- Paint-Grenze 5, Piktomant (A385): fünf Ladungen sind die Obergrenze des Spiels (The Balance); die
  Einstellung erlaubt eine niedrigere Schwelle
- Lieddauern 43/43/34 s, Barde (A382): The Balance nennt dieselben Zeiten; die Liedlänge selbst kommt
  aus dem Spiel
- Death's Design bei 10 s, Schnitter (A383): The Balance nennt keine Zahl; die Einstellung gilt nur mit
  der eigenen Zeitwahl, ab Werk aus, sonst plant die zentrale DoT-Planung
- Meikyo Shisui bei 14 s im Countdown, Samurai (A381): der Opener von The Balance setzt ihn bei −14 s
- Earthly Star bei 4 s im Countdown, Astrologe (A387): The Balance setzt ihn bei −4 s („our bread and
  butter")

**Aus dem Abgleich mit The Balance umgestellt:**
- „Use Ley Lines automatically" (Schwarzmagier) ist ab Werk an (A386): Aus setzte RSR Ley Lines nie; The Balance
  setzt sie etwa auf Abklingzeit, und ein vertaner Kreis kostet Schaden, keine Sicherheit (Konzept 14, „Schwarzmagier:
  Feuer und Eis, Ley Lines").
- Die Schätzung „8 % der eigenen Gesundheit als Gruppenschaden je Sekunde", mit der der Gelehrte Bio auf kurzlebige
  Ziele vermeidet, gilt nur, solange für das Ziel keine Zeit bis zum Tod gemessen ist
  (`CustomRotation.IsTimeToKillMeasured`); danach entscheidet die Messung gegen die Zeit bis zum Tod der Aktion (A387).
  So hält sie Bio nicht auf einem Ziel zurück, dessen gemessene Zeit lang genug ist.

**Beschwörer: Upstreams Optionen (444388102) nach dem Nachteil** (seine Frage, 03.11.2026, A499; Wirkung im Einzelnen
Konzept 01, SMN, „Eine offene Gunst verfällt mit der nächsten Beschwörung“, der Trank Konzept 14, „Beschwörer“):

| Option, ab Werk | Was sie im Fork tut | Nachteil der Option | Nachteil einer Entscheidung im Spiel | Stand |
|---|---|---|---|---|
| „Use potion", an | sperrt die Arznei | doppelt: „Tincture usage" je Job kann schon „Nowhere"; aus überstimmt sie dort „Anywhere" | keine (die zentrale Einstellung bleibt, Kosten außerhalb des Kampfes sind seine Wahl) | entfernt (A500): seine Vorgabe, Tinktur in jeder Burstphase, nur der Inhalt ist ein Schalter (Konzept 03, „Arzneien: Tinktur, Heiltrank, Äther“) |
| „Potion timing", erstes Searing Light | „ab dem zweiten" wartet auf ein Searing Light nach 30 s | „ab dem zweiten" bringt nie mehr Tinkturen ins Fenster (300 s Wiederverwendung: 0, 6, 12 Minuten gegen 2, 8, 14), weniger bei Kämpfen von unter 2, 6 bis 8, 12 bis 14 Minuten | immer das erste: nur wo das erste Fenster in einem bestimmten Kampf nichts trifft – Wissen über den Kampf | entfernt (A500): seine Vorgabe „wenn nutzbar und vorhanden" |
| „Only use potion during a big summon", aus | Arznei erst mit der Demi | wirkungslos: Die Tinktur fällt im Fork ohnehin in der Burst-Demi (Konzept 12, „Aetherflow, Abschlüsse und Tinktur unter dem Buff“) | keine | entfernt (A500) |
| „Do not summon … while attuned or holding Ifrit's/Garuda's Favor“, aus | hält die nächste Primal bis zur Folgeaktion | eingeschaltet schädlich: bis 1640 Potenz je Runde (gerechnet in `smn_phase_potency.py`, Konzept 14, „Beschwörer“); die Folgeaktionen gehen ohnehin vor | keine (die GCD-Folge leistet es schon) | entfernt (A500, nach seinem Maßstab) |
| „Dynamic primal order", aus | Titan in Bewegung, Ifrit am Ziel, sonst Garuda | eigener Teil nur noch „sonst Garuda", 25 Potenz je zwei Minuten weniger | – | ersetzt durch die Fork-Regel „Ifrit vor, solange der Zyklon folgen darf" (A499, ab Werk an, Bilanz +686 Potenz je Runde, in der sie greift); entfernt (A500) |
| „Swiftcast for movement uptime", aus | Swiftcast auf Ruby Rite und Slipstream | eine Wahl für Spieler, die Schaden vor Wiederbelebung stellen (seine Präzisierung: seine Regel gilt für ihn) | – | belassen, aus: die ausdrückliche Wahl des Spielers („Swiftcast: Wiederbelebung oder Schaden") |

Entfernen kostet Pflege: `SMN_Reborn` ändert Upstream oft (33cd2a99b, 444388102 und df7215872 zwischen dem 29.10. und
dem 02.11.2026), und jede entfernte Zeile ist eine Stelle, an der ein Merge kollidieren kann. Im Kampf ändert das
Entfernen ab Werk nichts.

### PvP, Masked Carnivale, Blaumagier, Beastmaster

Umfang, gezählt am 24.12.2026: 32 von 32 PvP-Einstellungen der eigenen Rotationen, 20 von 20 der Seite PvP, 13 von 13
des Masked Carnivale, 13 von 13 des Blaumagiers, 23 von 23 des Beastmasters.

| Gruppe | Einordnung |
|---|---|
| PvP, Seite: Guard-Schwelle, Purify je Zustand, Ein- und Ausschalten, Ziele in Shatter, Unverwundbarkeit, Guard halten | seine Entscheidung; die Guard-Schwelle liest den gemessenen Verlauf (Konzept 25) |
| PvP, LP-Schwellen: Bloodbath, Smite, Guardian, Earth's Reply, Tempera Coat, Burst des Piktomanten | Haltung zum Risiko; Smite und Tempera Coat stehen ab Werk dort, wo Warten nichts bringt (Konzept 25) |
| PvP, Schalter mit Preis: Soten auf jedes Ziel, Mineuchi und Communio sofort, En Avant für Schaden, Paean und Aquaveil auf Mitglieder, High Jump im Nahkampf | seine Entscheidung |
| PvP, Xenoglossy (untere und obere LP-Schwelle) | Haltung mit Laufzeiturteil: Zwischen den Schwellen geht es, wenn beide Ladungen voll sind oder der Schlag tötet |
| PvP, Shadowbringer (LP-Schwelle) | Haltung mit Laufzeiturteil: Seine 12.000 LP Kosten fallen nicht an, solange dich der gemessene Verlauf in die kritische Klasse führt |
| Masked Carnivale: zehn Sperren je Kontrolle, Element, Schwäche | Notausschalter; Grund und Voreinstellung: Konzept 22, „Die Kontrollfelder bedeuten Immunität“ |
| Blaumagier: Kampfinstinkt, Totalabwehr, Gobhaut, Assimilation, Bestialischer Zorn, sichere Mondflöte, Set verbessern | seine Entscheidung |
| Blaumagier: Schlechter Atem als Minderung | seine Entscheidung, ab Werk an |
| Blaumagier: Zauber mit geringer Chance | Notausschalter, ab Werk an: Welcher Zauber lohnt, misst der Kampf |
| Blaumagier: LP-Schwelle der Rakete, LP-Schwelle für Verschlingen, MP-Schwelle, Nieser zum Unterbrechen | entfernt (A1513) |
| Beastmaster: Reihenfolge der Hörner, Ziel des Laufs, Empfehlungen, Gegenstände des Bretts, Einfangen | seine Entscheidung |
| Beastmaster: Auffüller für die Kombokette sparen, Äxte für den Abschluss auf Rudel halten | entfernt (A1533): Beides rechnet RSR aus den TP (Konzept 01, „Die Rotation als Ganzes: Wohin die TP gehen“) |
| Beastmaster: LP-Schwellen für Zähnefletschen und Provozieren | Haltung mit Laufzeiturteil: Sie weichen, sobald der gemessene Verlust dich oder den Begleiter vor dem nächsten Wechsel fällt (Konzept 21, „K9 – Feindseligkeit: wer die Treffer nimmt und wo gekämpft wird (Zähnefletschen, Provozieren)“) |

**Warum dem Blaumagier vier Einstellungen fehlen** (Regeln und Rechnung: Konzept 01, BLU, „Zauber mit geringer
Chance“ und „MP, Minderung und Unterbrechung“):
- *Verschlingen:* Die Schwelle hatte keine Wirkung. Sie überging nur die Prüfung, ob die erhöhten LP noch liegen; die
  halten 15 s, der Zauber lädt 60 s. Als Tank (70 s) galt die Ausnahme ohnehin.
- *Rakete:* Ein Treffer nimmt die Hälfte der aktuellen LP. Die Schwelle von 60 % ließ sie nach dem ersten Treffer
  liegen, obwohl der nächste bei einem Boss noch ein Vielfaches des Füllzaubers bringt.
- *MP:* Bis 5000 MP ging jeder Füllzauber an Blutsauger (50 Potenz statt 210), auch wenn Klartraum bereitstand und
  nichts die MP brauchte.
- *Nieser:* Sein Wirktext nennt nur einen Rückstoß von 20 Yalm und keine Unterbrechung; bei Schlechtem Atem und
  Spucksardine nennt das Spiel sie. Eingeschaltet warf er das Rudel aus den Flächen der Gruppe.

*Optionen:* (0) Alles belassen: Die Schwellen kosten Schaden oder tun nichts. (A) Voreinstellungen ändern, Zahlen
belassen: Der beste Wert wechselt mit LP, Stufe und Set. (B) Gebaut: Zahlen durch die Messung ersetzt, Haltungen
belassen. *Falsifikation:* (1) *Kein Defekt:* am Wirktext und an den Abklingzeiten widerlegt. (2) *Option falsch:* Gegen
eine immune Art kosten die Zauber mit geringer Chance einen GCD, ohne Rakete im Set mehrere, begrenzt durch den
halbierten Wert je Fehlversuch; ein Treffer auf eine anfällige nimmt die Hälfte bis alle ihrer LP, ein Vielfaches des verdrängten Füllzaubers. Widerlegt: Der Verlust ist begrenzt, der
Gewinn nicht (Rechnung: Konzept 01, BLU). (3) *Ausgeliefert, und nichts ändert sich?* Wo jeder
Gegner immun oder höherer Stufe ist, ändert sich nur die Minderung.

## Bilanz im Kampf

**Heilschwellen auf den Gruppendurchschnitt.** *Stärke:* Pneuma als Gruppenheilung geht los, wenn die Gruppe beim
Eintreffen unter der Schwelle stünde, nicht erst, wenn sie schon darunter steht – im Takt der übrigen Heilschwellen.
*Schwäche:* Wie jede Vorausschau schlägt sie nach einer kleinen Delle etwas früher an. Für das einzelne Mitglied kostete
das im Regelkreis keine zusätzliche Heilung (Konzept 08, „Der Grenzwert gilt für den gesamten Schadenseingang“, A356); für den Durchschnitt ist das nicht eigens modelliert,
sondern daraus geschlossen, weil er aus denselben Einzelwerten gebildet wird. Bei den Fähigkeiten reicht die
Vorausschau nur über die Animationssperre. *Chance:*
`PartyMembersForecastAverHP` steht jeder Rotation offen. *Bedrohung:* keine neue – mit der Vorausschau aus lesen die
Schwellen den Stand. *Überwiegt:* der Nutzen, klein, und die Schwellen einer Rotation meinen denselben Zeitpunkt.

**Verzögerung der Wiederbelebung.** *Stärke:* Ein Gefallener steht bis zu 3 s früher auf. *Schwäche:* Zwei Wiederbeleber
auf denselben Leichnam verhindert der Ausschluss erst, sobald einer wirkt (Konzept 11, „Zeitlicher Ablauf: Wirken,
Landen, Annehmen“); wer mit
Spontaneität wirkt, zeigt kein Wirken, und bis sein Status landet, kann ein zweiter seine Spontaneität auf denselben verbrauchen. Eine gewählte Spanne streut das, Upstreams feste
3 s nicht. *Bedrohung:*
RSR wirkt sichtbar schneller als ein Mensch – das ist die Abwägung, die der Spieler mit der Einstellung trifft.
*Überwiegt:* der Nutzen; seine eigene Einstellung stand ohnehin auf 0 (C35).

## Grenzen

- Seine Konfiguration ist nicht messbar; bekannt ist nur, dass er die Verzögerung der Wiederbelebung auf 0 gesetzt
  hatte (C35). Eine Aussage über eine Voreinstellung sagt nichts über seinen Wert.
- *Prüfgrad:* statisch am Code (jeder Leser der genannten Einstellungen, 25.10.2026), Versionsgeschichte für die
  Herkunft, Compile; die Heilschwellen dazu im Modell `heal_policy_model.py` (31.12.2026); Verzögerungen, Boss-Schätzung, Klartraum-Linien und
  Countdown an den ACT-Mitschnitten, die bei jeder Messung stehen (22. bis 31.12.2026). Im Spiel nicht eigens beobachtet.
