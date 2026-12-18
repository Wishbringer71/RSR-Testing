# 18 · Einstellungen: Entscheidung des Spielers oder Automatik

**Leitfrage:** Welche Einstellung trifft eine Entscheidung, die nur der Spieler treffen kann, und welche beantwortet
eine Frage, die das Spiel selbst oder eine Auswertung zur Laufzeit besser beantwortet?

Sein Auftrag (25.10.2026): „bei allen einstellungen, wo entscheidungen zu treffen sind (an/aus, werte in ui
einzutragen), ob dies richtige entscheidungen für den spieler sind, oder ob einige davon eher automatismen im spiel
sind, die durch routinen und ingame auswertungen besser geregelt werden können."

## Sachstand

- **„Only use damaging gap closers within this distance" (ab Werk 3 Yalm) gilt für jeden Gapcloser mit Schaden.** Die
  Vorstöße (Onslaught, Corps-a-corps, Gyoten) und die Sprungangriffe Intervene, Primal Rend, Crimson Cyclone, Stardiver
  und Dragonfire Dive lesen die zentrale Grenze (`CustomRotation.GapCloserAllowed`), eine Grenze der Rotation gilt
  zusätzlich; Forked Raiju geht nur mit seinem eigenen „Dangerous"-Schalter. Ein Sprungangriff wählt sein Ziel innerhalb
  der Grenze, sobald dort eines steht („Abstand für Sprungangriffe", A961). Die Grenze gilt einschließlich, wie „within"
  sagt: Steht sie auf 0 Yalm, geht ein Sprung auf ein Ziel, das er schon berührt – dann ist er nur Schaden (seine Regel;
  A528). Die Anstürme der Tanks mit Ladungen (Intervene, Onslaught) fallen im Kampf als Schaden nur mit ihrer Option, ab
  Werk aus, und dann nur gegen einen Boss; ohne sie bleiben sie der Bewegung, weil die Ladung sonst für den Weg zum
  nächsten Rudel fehlt (seine Vorgabe, 20.11.2026; Konzept 02, „Ansturm der Tanks im Kampf“). Trajectory
  (Revolverklinge) und Shadowstride (Dunkelritter) greifen nicht an (Wirktexte: nur Ansturm und Feindseligkeit); sie
  sind keine Gapcloser mit Schaden. Ausnahme nach seiner Entscheidung vom 04.11.2026: Der Schildansturm des Beastmasters
  wählt nach eigener Grenze – unter den Gegnern bis zur Nahkampfreichweite den, dessen 6 y die meisten Gegner erreichen
  –, unabhängig von dieser Grenze und von der Einengung der Sprungziele, und nie weiter (Konzept 01, W5; A529).
- **Jede Heilschwelle der Heiler-Rotationen liest die Vorausschau** von „Heal ahead of incoming damage", auch die auf den
  Gruppendurchschnitt und die Füllheilung („Heilung").
- **„Use GCDs to heal" weicht der Gefahr.** Aus, überlässt die Einstellung GCD-Heilungen dem anderen Heiler (bei
  Paladin, Rotmagier und Beschwörer den Heilern), außer ein Mitglied steht in der kritischen Klasse
  („Rotationseinstellungen"; A360). Ab Werk aus hat sie unter den Heilern nur der Weise; beim Astrologen ist sie ab Werk
  an, weil „Heal over time against an enemy's damage over time" sie mitliest und sonst neben einem zweiten Heiler nie
  griffe (seine Präzisierung, 28.10.2026; A433). Der Weise hat keinen GCD-HoT; jene Regel liest den Schalter bei ihm
  nicht.
- **Die Heilschwellen bleiben Einstellungen – gegen Messregeln geprüft, keine ersetzt** (seine Frage vom 31.10.2026;
  „Heilung"; A470). Was das Spiel messen lässt, urteilt schon zur Laufzeit; was bleibt, ist sein Puffer gegen
  Schaden ohne Vorwarnung. Jede gemessene Ersatzregel kostet in einer Lage Leben oder erzwingt eine höhere Sicherheit,
  als seine Schwellen setzen; eine davon bringt diese höhere Sicherheit etwas billiger als höhere Schwellen und ist als
  wählbare Haltung offen („Heilung“).
- **Die Wiederbelebung wartet ab Werk nicht.** „Raise delay range" steht ab Werk auf 0 bis 0 s; die Wartezeit ist eine
  Tarnung ohne Nutzen im Kampf („Tarnung: Zufallsverzögerungen“; Konzept 11).
- **Alles Übrige ist eingeordnet.** Die übrigen Zahlen, die eine Spieltatsache tragen, haben entweder
  keinen messbaren Gewinn (Vorlaufzeiten der BossModReborn-Zeitleiste), oder ihre Ableitung gehört in den Abgleich mit
  The Balance (Leisten- und Statusgrenzen der Rotationen). Offen sind die festen Zahlen, die eine Größe zur Laufzeit
  tragen: Boss- und Sterbegrenzen, Lucid Dreaming, die zwei Entprellungen, der Countdown-Vorlauf.
- **Die Pull-Abwehr der Tanks liest den gemessenen Verlauf.** Die Gegnerzahl öffnet sie weiter, die große
  Minderung und Schutzwall warten aber, bis der Verlauf sie braucht (Konzept 09, „Die Abwehr im Pull").
- **„Engage settings" bleibt seine Entscheidung** (der Fall, an dem der Auftrag entstand, Konzept 04): Wen RSR angreift,
  entscheidet, welche Gruppe gezogen wird – im Dungeon die Frage, ob ein zweites Rudel mitkommt.

## Maßstab

Eine Einstellung ist **seine Entscheidung**, wenn das Spiel die Frage nicht beantworten kann: eine Vorliebe, eine
Haltung zum Risiko, ein Preis außerhalb des Kampfes (Tränke, Tinkturen), eine Steuerung (Auto, Manuell, Befehle), die
Darstellung, eine Absprache mit der Gruppe. Sie ist **eine Automatik**, wenn ihr Wert eine Tatsache des Spiels trägt –
Kosten, Dauer, Reichweite, Leistenhöchststand – oder eine Größe, die RSR misst – Schadensverlauf, Zeit bis zum Tod,
Latenz. Dann gilt seine Vorgabe „Keine festen Werte" (CLAUDE.md, „Entwurfsregeln für den Code").

Dazwischen liegen zwei Formen, die beide richtig sind:

| Form | Was der Spieler setzt | Was zur Laufzeit urteilt | Beispiel |
|---|---|---|---|
| Haltung mit Laufzeiturteil | die Grenze, ab der ihm etwas zu gefährlich ist | ob die Lage sie erreicht | Heilschwellen mit „Heal ahead of incoming damage" |
| Notausschalter | nur, ob eine Automatik läuft | alles andere | die Kampflogik je Inhalt, die Regeln des Forks |

Geprüft ist je Einstellung, was sie im Kampf bewirkt (der Leser im Code), nicht ihr Name.

**Die Frage ist der Nachteil** (seine Präzisierung nach A497). Ob eine Option einer Entscheidung im Spiel weicht, hängt
nicht daran, ob die Automatik einen Vorteil bringt, sondern ob sie oder die Option einen Nachteil hat: Hat die Automatik
im Spiel keinen, weicht die Option; hat die Option einen – doppelt, wirkungslos, schädlich eingeschaltet –, steht sie zur
Prüfung. Für die Heilschwellen ändert das das Ergebnis nicht: Im Modell hatte jede Messregel als Ersatz einen Nachteil in einer
Lage – mehr Tote in der Leichtgruppe oder eine höhere Sicherheit, als er mit den Schwellen wählt, und mit ihr mehr Zauber
und Überheilung (Abschnitt „Heilung").

## Bestand

Erhoben am 25.10.2026 am Zweig: 298 Einstellungen mit eigener Beschriftung in `Configs` und acht Heilschwellen je Job
ohne eigene Beschriftung (in der Tabelle unter „Automatic healing thresholds"); in den 22 Standardrotationen seiner
Jobs (PvE, die mitgelieferten `<JOB>_Reborn`) 243 Rotationseinstellungen, davon 151 Schalter, 74 Zahlen, 18 Auswahlen und Texte. Erfasst, nicht
bewertet: 19 PvP-Einstellungen, 13 der Maskerade, die Rotationen für PvP, Inhalte und begrenzte Jobs, die
Zusatzrotationen. Seit der Erhebung liegen davon in seinem Profil: der Beastmaster (31.10.2026), der Blaumagier mit der
Maskerade (03.11.2026), PvP (13.11.2026, mit demselben Optimum wie in PvE). *Offen* (TODO, „Einstellungen von PvP,
Maskerade, Blaumagier und Beastmaster einordnen“); außerhalb seines Profils bleiben die Zusatzrotationen und die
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
| Tarnung und Entprellung (Zufallsverzögerungen) | 9 | sieben Tarnung: seine Entscheidung, Voreinstellung nach dem Kampf; zwei Entprellungen: Laufzeitgröße |
| Sonderfunktionen (Bewegungssperren, Fallschaden, Sperrzeiten) | 7 | seine Entscheidung |
| Takt (Countdown-Vorlauf, Vorlauf des GCD, Aktualisierung) | 6 | Laufzeitgröße, „Takt" |

## Einordnung im Einzelnen

### Darstellung, Steuerung, Sonderfunktionen

Was ein Fenster zeigt, wann RSR an- und ausgeht, welche Tasten er selbst drückt, ob ein Haken ins Spiel eingreift (kein
Fallschaden): Das Spiel kennt seine Wünsche nicht. Keine Automatik denkbar, keine Änderung.

Die gelernten Tabellen des Forks im Listenfenster anzuzeigen, ist entschieden, bearbeiten nicht (Konzept 13, „Gelernte
Tabellen über Spielversionen", Regel 10; seine Vorgabe A173 bleibt); gebaut als Abschnitt „Learned tables" im
Listenfenster (Konzept 13, „Stufe 5", A496).

„Reset to Default Value." im Rechtsklickmenü einer Einstellung setzt jede Einstellung auf ihre Voreinstellung, auch die
schlichten und die je Job geführten Schalter (A407), etwa „Heal ahead of incoming damage" oder „Raise with Swiftcast
or Dualcast" auf an.

**`TargetColor` ist entfernt** (A339), zusammen mit `SwiftcastBuffer` (Konzept 11, „Ausgeschlossen“). Sie färbte einen
Kreis um das Ziel der nächsten Aktion und verlor ihren Leser mit der Zeichenbibliothek XIVPainter (Upstream 72f43cbcf,
2024, mit dem Verweis auf BossModReborn); RSR zeichnet seither nichts in die Welt. Eine Zeichnung neu zu bauen wäre eine
Funktion ohne Bedarf: Ein Angriffsziel setzt RSR als Spielziel, das das Spiel selbst markiert; BossModReborn zeichnet
die Mechaniken; wen RSR mit einer Abwehr bedient, schreibt `DefenseTrace.log`.

**Gespeicherte Werte bei einem Versionswechsel** (`Configs.Migrate`, A389): Bei einem Versionswechsel behält jede
Einstellung, die es noch gibt, ihren Wert, und die alte Datei bleibt als Kopie liegen. Gespeichert ist der Wert, nicht
die Vorgabe: Eine Korrektur, die einen Vorgabewert ändert, erreicht gespeicherte Konfigurationen nur über einen eigenen
Schritt der Fork-Zählung `ForkVersion` in `Configs.Migrate` (Beispiel: die Verzögerungen von Unterbrechung und
Provokation, „Tarnung: Zufallsverzögerungen“).

### Tarnung: Zufallsverzögerungen

Neun Einstellungen lassen RSR vor einer Aktion zufällig warten. Sieben davon, damit er weniger mechanisch aussieht; das
ist seine Entscheidung – wie sichtbar er RSR nutzt, weiß nur er –, aber ihr Preis fällt im Kampf an. Nach seiner Vorgabe zur
Voreinstellung (der Wert, der im Spielgeschehen sinnvoller ist) wartet RSR ab Werk dort nicht, wo Warten etwas kostet:

| Einstellung | ab Werk | Begründung |
|---|---|---|
| „Interrupt delay range", „Provoke delay range" | 0 bis 0 s; Upstreams alte Vorgabe 0,5 bis 1 s wird beim Laden auf 0 gekürzt (A500) | eine wartende Unterbrechung verpasst ihr Wirken; eine wartende Provokation lässt den Gegner länger beim Falschen. Beide warten nie über die Schwelle, an der sie zu spät kämen (Absatz „Unterbrechung und Provokation“ unter der Tabelle) |
| „Raise delay range" | 0 bis 0 s | der Gefallene liegt länger; er nimmt selbst an, wann er aufsteht (Konzept 11) |
| „Dispel delay range", „Auto-target delay range" | 0 bis 0 s | schon so. Die Reinigung wartet nie über die Schwelle, an der sie zu spät käme: Ein gefährlicher Zustand, der innerhalb eines GCD abläuft (Verhängnis und ähnliche), wird sofort gereinigt (A500, Klasse zu seiner Vorgabe für Unterbrechung und Provokation). Esuna ist ein GCD; der nächste freie GCD kann einen GCD entfernt sein, und eine Reinigung, die erst bei einem GCD Rest zu warten aufhört, landet dann bei 0 s Rest oder danach. *Offen, mit Preis* (TODO, „Reinigung: Verzögerung endet erst einen GCD vor Ablauf“): Konstruktion: Die Verzögerung endet, sobald der Zustand innerhalb von zwei GCDs abläuft; Preis: Mit einer gewählten Verzögerung wartet die Reinigung bei solchen Zuständen einen GCD kürzer, als er gewählt hat |
| „Downtime healing delay range" | 0,5 bis 1 s, bleibt | sie entprellt „nichts zu tun": Ein Augenblick ohne Ziel – ein Rudel stirbt, das nächste ist noch nicht gewählt – löste sonst eine Füllheilung statt des nächsten Angriffs aus (Upstream 5b16e58ed, „fix: add delay for heal when nothing to do") |
| „Out of combat delay range" | 2 bis 3 s, bleibt | sie entprellt das Kampfende für Sprint und Peloton; zwischen zwei Rudeln fällt der Kampfzustand kurz ab |
| „Stop casting delay range" | 0,5 bis 1 s, bleibt | nur mit „Stop casting when the target dies" (ab Werk aus); ob das Spiel einen Zauber auf ein totes Ziel ohnehin abbricht, ist nicht belegt – ohne Beleg kein Eingriff. Bricht es ab, ist die Einstellung ohne Wirkung; bricht es nicht ab, kostet die Verzögerung 0,5 bis 1 s je Fall. Messweg: seine Mitschnitte, ein Wirken, dessen Ziel vor dem Ende stirbt, und ob danach eine Effektzeile oder ein Abbruch folgt (TODO, „Zauber auf ein Ziel, das während des Wirkens stirbt“) |
| „Delay between clicks" | 0,1 bis 0,2 s, bleibt | kürzer als die Animationssperre jeder Aktion (das Spiel sperrt nach einer Aktion länger, als die Spanne höchstens erlaubt, 0,25 s): kein Preis im Kampf |
| Tastendrücke je Aktion | fest 2 bis 3 | simulierte Tastendrücke auf der Leiste, kein Einfluss auf die Aktion; die Einstellung „Presses per action" hat Upstream entfernt (f1ef35ea1) |

Die beiden Entprellungen („Downtime healing delay range“, „Out of combat delay range“) sind keine Tarnung: Sie
überbrücken eine Lücke im Kampf – kein Ziel gewählt zwischen zwei Rudeln, der Kampfzustand kurz abgefallen –, und
ihr Wert trägt deren Länge, eine Größe zur Laufzeit. Nach dem Maßstab gilt für sie „Keine festen Werte“. Im Kampf: Ist
die Lücke länger als die Spanne, kommt die Füllheilung doch statt des nächsten Angriffs; ist sie kürzer, aber das
nächste Rudel schon gezogen, wartet Peloton oder Sprint unnötig. *Offen* (TODO, „Einstellungen mit fester Zahl für eine
Größe zur Laufzeit“).

Seine eigenen Werte sind von hier aus nicht messbar; die Verzögerung der Wiederbelebung hatte er auf 0 gesetzt (Archiv,
C35).

**Unterbrechung und Provokation** (A338, A500). „Interrupt delay range" und „Provoke delay range" verzögern vom
Erscheinen des Ziels bis zur Wahl. Upstream hatte sie beim Umbau der Zielsuche vom Leser getrennt (527414d60, 2024) und
in 7.5.7.14 entfernt, weil sie dort keinen Leser hatten (0c44a19ac); der Fork liest sie, weil ihr Text bindet und ob RSR
weniger mechanisch aussehen soll, seine Entscheidung ist. Ab Werk ändert sich dadurch nichts. Wählbar bleibt die
Verzögerung nur unter der Schwelle, an der sie zu spät käme (seine Vorgabe, 03.11.2026):
- *Unterbrechung:* Bleibt dem Zauber nur noch ein GCD, geht sie sofort (`TargetUpdater`).
- *Provokation beim Gegner eines anderen Tanks* (in Gefahr oder vor einem Tankbuster, „Take the enemy from a co-tank in
  danger"): keine Verzögerung. Hier ist jeder Augenblick der, in dem der Tankbuster auf den Falschen fallen kann.
- *Provokation eines Gegners, der sich einem anderen Mitglied zuwandte:* Sie wartet höchstens bis zu dessen erstem
  Treffer auf dieses Mitglied (`DataCenter.LastStrikeByEnemy` aus dem Effekt-Handler, `TargetUpdater.ProvokeCannotWait`).
  Im Kampf: Ein Gegner läuft auf den Heiler zu; solange er ihn nicht getroffen hat, darf die Provokation warten; mit
  dem ersten Treffer geht sie. Ein zweiter Treffer durch die Verzögerung ist damit ausgeschlossen, ein erster nicht –
  er wäre auch ohne Verzögerung oft gefallen, weil eine Provokation als Fähigkeit auf ihr Webfenster wartet.
- *Alte Werte:* Gespeicherte Konfigurationen mit genau Upstreams alter Vorgabe (0,5 bis 1 s) werden beim Laden auf 0
  gesetzt (`Configs.Migrate`, eigene Zählung `ForkVersion`, damit ein Versionssprung von Upstream sie weder überspringt
  noch wiederholt). Andere Werte bleiben; die Schwellen begrenzen sie im Kampf.

### Ziele

Wen RSR angreift („Engage settings"), welche Markierungen gelten, FATE-, Jagd- und Questziele, Bildschirm und
Sichtkegel, Übungspuppen: Absichten, die das Spiel nicht kennt.

- **„Engage settings" bleibt seine Entscheidung.** Ein Angriff auf einen ungebundenen Gegner zieht ihn. Ab Werk greift
  RSR in der Gruppe nur gebundene Gegner an, also zählt auch die Flächenschwelle eines Tanks nur sie (Konzept 03,
  „Die Einstellung „Engage settings“ gilt auch für Flächen“). Ungebundene Gegner mitzuzählen hieße, mit der Fläche zu
  ziehen, was der Spieler nicht gezogen hat – ein zweites Rudel, eine Patrouille. Den Preis eines solchen Fehlgriffs
  trägt die Gruppe, der Gewinn wäre eine Fläche einen GCD früher; Sicherheit vor Schaden. *Gegenposition:* Upstream
  beschriftet „All targets that are in range for any abilities (Tanks/Autoduty)" als Wahl für Tanks, und ein Tank im
  Wall-to-Wall will jedes Rudel auf dem Weg. Nur weiß RSR nicht, welches Rudel er mitnehmen will – das Rudel vor der
  Bosstür, die Patrouille im Rücken –, also bleibt die Wahl je Job bei ihm, die Voreinstellung bei der vorsichtigen.
  „Don't pull new enemies with AoE" (ab Werk aus) ist dieselbe Entscheidung für die Flächen aller Jobs.
- **„Boss time to kill" (90 s), „Dying time to kill" (10 s), „Dying HP" (2 %)** sind Stellvertreter. Ob ein Gegner ein
  Boss ist, sagt das Spiel selbst (`IsBossFromIcon`, Rang im Blatt `BNpcBase`); der Beschwörer liest beide Wege. Was
  „stirbt bald" heißt, hängt am Verbraucher – ob sich ein DoT, ein Ressourcenabbau, eine Positionierung noch lohnt –
  und gehört in dessen Regel, nicht in eine gemeinsame Zahl. Nach dem Maßstab weichen sie, wenn die Automatik keinen
  Nachteil hat; einer ist nicht genannt, und der Aufwand eines Umbaus entscheidet nur zwischen Lösungen, die im Kampf
  gleich gut sind. Im Kampf: Eine feste Bossgrenze von 90 s stuft einen schnell gelegten Boss als Nicht-Boss ein und
  einen zähen Gegner als Boss; Regeln, die daran hängen, greifen am falschen Gegner. Wie oft, ist unbelegt. *Offen*
  (TODO, „Einstellungen mit fester Zahl für eine Größe zur Laufzeit“).
- **„Only use damaging gap closers within this distance"** ist seine Haltung zum Risiko, in seinem Profil gesetzt
  durch seine Spielweise (nichts, was ihn aus sicherer Position holt). Ihre Reichweite: „Abstand für Sprungangriffe".

### Abstand für Sprungangriffe

**Eine Grenze für alle, die Rotationen nur enger.** Die zentrale Grenze gilt für jeden Angriff, der den Spieler auf
sein Ziel trägt. Nicht begrenzt sind: ein Vorwärts-Befehl, diese Aktion, wenn er sie selbst in die Warteschlange
gelegt hat (abgefangener Druck oder `/rotation`-Befehl), der Countdown, und ein Schalter der Rotation, den er
ausdrücklich für Sprünge ohne Rücksicht auf den Abstand einschaltet. Der Zustand „Abfangen" selbst öffnet nichts: Er
gilt nach jedem Druck einige Sekunden lang, auch nach einer Heilung, und hätte in dieser Zeit jeden Sprung freigegeben.

| Aktion | Typ | Grenze |
|---|---|---|
| Onslaught, Corps-a-corps, Hissatsu: Gyoten | Vorstoß mit Schaden | zentral; Onslaught als Schaden nur mit seiner Option, ab Werk aus |
| Trajectory, Shadowstride | Vorstoß ohne Schaden (Wirktexte) | die Rotationen nutzen sie nur zur Bewegung (Konzept 02, „Ansturm der Tanks im Kampf“) |
| Intervene (Paladin) | Sprungangriff | zentral (`PaladinRotation`, gilt für jede Paladin-Rotation) |
| Stardiver, Dragonfire Dive (Dragoon) | Sprungangriff | zentral und die Rotation (ab Werk 20 Yalm) |
| Primal Rend (Krieger) | Sprungangriff | zentral und die Rotation (ab Werk 3,5 Yalm); „Dangerous"-Schalter |
| Crimson Cyclone (Beschwörer) | Sprungangriff | zentral und die Rotation (ab Werk 3 Yalm); „at any range"-Schalter |
| Forked Raiju (Ninja) | Sprungangriff | nur mit „Use Forked Raiju … outside of range (Dangerous)" oder auf Befehl |

*Wie es dazu kam.* Bis Mai 2026 war Intervene ein Vorstoß und las die Grenze über die Zielwahl der Vorstöße. Upstream
gab den Sprungangriffen einen eigenen Typ (33e6acb1f, 07.05.2026), damit sie die gewöhnliche Zielwahl nehmen – ein
Angriff braucht ein gültiges feindliches Ziel, die Zielwahl der Vorstöße nimmt das harte Ziel oder das fernste im
Kegel. Die Grenze stand in der Zielwahl der Vorstöße und blieb dort. Primal Rend und Crimson Cyclone hatten vor dem
Umbau keinen wirksamen Vorstoßtyp (die Zeile stand auskommentiert) und brachten eigene Grenzen mit; Stardiver,
Dragonfire Dive und Forked Raiju bekamen den Typ im Fork (A174), für die Bewegungsprüfung mit BossModReborn;
Upstream setzte ihn in 7.5.7.14 ebenso. Welche Aktion bewegt, sagen die Blätter, und die CI hält jede gegen einen
Bewegungstyp (Konzept 03, A498).

*Welches Ziel ein Sprung nimmt (A961).* Ein Sprungangriff wählt sein Ziel unter denen innerhalb der zentralen Grenze,
sobald dort eines steht; erst wenn keines dort steht, bleiben alle in Reichweite, und es entscheiden die
Grenze der Rotation, ihr „Dangerous"-Schalter oder die Bedingung nach `CanUse`. Die Einengung sitzt vor der Wahl nach
Trefferzahl (`ActionTargetInfo`, vor `GetMostCanTargetObjects`), für jeden Sprung mit dem Typ `HostileMovingAttack`,
in PvE und PvP, in jeder Rotation. Grund: Die gewöhnliche Zielwahl ordnet nach seiner Zielart und kennt die Grenze
nicht; die Bedingung danach lehnte den Sprung auf dieses Ziel ab, und RSR fragte kein anderes. So brach der Code den
Text der Einstellung („standing at the enemy (0 yalms), a gap closer is only damage and goes even with this set to
0"), und der Text bindet. *Im Kampf, 20.11.2026, Puppen:* Der Dragoon stand in allen elf Fenstern des Lebens des
Drachen in der Trefferfläche seiner Puppe (−1,09 y). Sternensturz wählte die Puppe mit den meisten HP, in neun Fenstern
eine andere, 6,66 oder 14,77 y entfernt; Hochsprung und Illusionssprung, die nicht bewegen, gingen in denselben
Fenstern auf genau diese Puppe. Seine Grenze lag darunter, Sternensturz blieb im Fenster aus und mit ihm
Sternenkreuz. In den zwei Fenstern, in denen seine eigene Puppe die meisten HP hatte, kam er. *Vorhersage* (A961): Mit der Einengung
springt er in jedem Fenster auf die Puppe, an der er steht; im Spiel noch nicht beobachtet.

*Warum kein harter Filter wie bei den Vorstößen.* Er hätte die „Dangerous"-Schalter des Kriegers, des Beschwörers und
des Ninja außer Kraft gesetzt, deren Text Sprünge auf jeden Abstand verspricht. Die Einengung mit Rückfall tut das
nicht: Sie greift nur, wenn ein Ziel innerhalb steht, und auf dieses springt auch der Schalter. Ein Vorwärts-Befehl,
der Countdown und sein eigener Druck heben sie auf wie die Grenze selbst (`GapCloserAllowed`). Intervene und die
Sprünge des Blaumagiers, des Beastmasters und der Phantomjobs tragen die Grenze zusätzlich als Zielfilter; für sie
ändert sich nichts. Der Schildansturm des Beastmasters fällt nicht unter die Einengung: Er wählt nach eigener Grenze
unter den Gegnern bis zur Nahkampfreichweite die Mitte der Gruppe (seine Entscheidung B, 04.11.2026; Konzept 01, W5).
Mit seiner Einstellung 0 y nähme ihm die Einengung diese Wahl und gäbe ihm das berührte Ziel, auch am Rand des Rudels –
weniger Treffer zu je 300 Potenz. *Offen* (TODO, „Schildansturm: die Einengung der Sprungziele übergeht Entscheidung
B“).

*Preis:* (1) Mit einem Schalter für Sprünge auf jeden Abstand geht der Sprung auf das nahe Ziel, solange eines innerhalb
steht, nicht auf ein fernes mit mehr HP; die Lücke zum nächsten Rudel schließt er dann erst, wenn das nahe Ziel fällt.
(2) Bei einem Sprung mit Fläche zählt die Trefferzahl erst unter den nahen Zielen; ein ferner Sprung mit mehr Treffern
geht nur, wenn keines innerhalb steht – das ist, was die Grenze verspricht. Eine künftige Sprungaktion ohne den Typ läse die Grenze weiter nicht; die CI hält jede
bewegende Aktion gegen einen Bewegungstyp (Konzept 03, A498).

*Ausgeschlossen:* die Grenzen der Rotationen entfernen – sie dürfen enger sein als die zentrale, und ihr Text („Max
distance") verspricht nur eine Obergrenze, die weiter gilt; die Rückwärtssprünge mit Angriff (Displacement, Yaten)
begrenzen – sie schließen keine Lücke, sie öffnen eine.

### Heilung

**Haltung mit Laufzeiturteil, so gebaut.** Die acht Heilschwellen je Job, die Rollenschwellen („Heal tanks first",
„… healers first", „… yourself first") und die Schwelle für Füllheilungen sind seine Grenzen. Wann eine Lage sie
erreicht, urteilt die Laufzeit: „Heal ahead of incoming damage" liest statt der Gesundheit jetzt die beim Eintreffen
einer jetzt begonnenen Heilung (Konzept 08), „Choose the heal target by danger" die Gefahr statt der Rolle (Konzept 07).
Jede Heilschwelle der Standardrotationen der Heiler liest diese Vorausschau: die auf ein Mitglied über
`GetForecastHealthRatio`, die auf den Gruppendurchschnitt über `PartyMembersForecastAverHP`, die Füllheilung („When
the lowest party HP is below") über das vorausberechnete Minimum.

**Durch Messung ersetzen: geprüft, keine Schwelle ersetzt.** Seine Frage (31.10.2026), ob Startschwellen, die
Streuung für Flächenheilungen und die Trennung von Fähigkeit und Zauber Erkenntnissen aus dem Spiel weichen können,
mit seinen Kriterien: „es soll ja nicht großartig überheilt werden, die spieler sollen nie richtig in gefahr geraten"
(Vorgabe für die Heilung), „optimal wäre es doch, dass in endeffekt alle spieler immer bei voller gesundheit sind bzw.
knapp darunter, damit auch die natürliche regeneration genutzt werden kann" (Vorschlag; die Regeneration ist ein
Hinweis), „hier lieber die einstellungen belassen, wenn das neue modell probleme bereiten könnte" (Vorgabe für diese
Prüfung).

- **Was RSR schon misst, urteilt schon.** Den Verlauf jedes Mitglieds netto aller Heilungen, Barrieren und HoT-Ticks
  (die Vorausschau, Konzept 08), den angekündigten Treffer und wen er gefährdet (die Heilung davor), die Gefahr für die
  Zielwahl (Konzept 07), die laufenden HoTs für die HoT-Spalte, die Heilmenge je Aktion (für Lux Solaris, Konzept 08).
  Was keine Messung vorhersagt, ist der Treffer ohne Vorwarnung – eine Fläche ohne Wirkbalken, eine verpatzte Mechanik,
  ein Ausreißer der Autoangriffe. Gegen ihn hilft nur Gesundheit, die schon da ist, und wie viel davon, ist seine
  Haltung zum Risiko. Das ist, was die Startschwellen setzen.
- **Die natürliche Regeneration** gibt je 3-s-Tick 1 % der maximalen HP im Kampf und 10 % außerhalb (Konzept 07,
  „Heilung außerhalb des Kampfes“, *Die natürliche Regeneration*). Sie wirkt bei jeder Gesundheit unter voll gleich –
  „knapp darunter" nutzt sie nicht besser als „deutlich darunter"; voll geheilt verfällt sie. Die Heilungen nach den
  Schwellen überheilen wenig: Afflatus solatii und Tetragrammaton je etwa 8 %, Vitra 18 %, Resega bis 35 %, Resedra 48 %
  (eine Fläche über alle acht; ihre Flagge liest bei mehr als vier Mitgliedern die vier niedrigsten). Die große
  Überheilung kommt von Aktionen, die unabhängig vom Bedarf fallen: Afflatus laetitiae am Lilien-Überlauf (62–67 %,
  bezahlt von Afflatus miseriae) und Assise, eine Schadensfähigkeit auf ihrer Abklingzeit (84–97 %).
- **Im Modell** (`heal_policy_model.py`; ein Heiler in der Leichtgruppe, zwei in der Vollgruppe; Treffer je Lage
  zufällig; die Heilung vor dem angekündigten Treffer und die Hilfe vor dem Tankbuster wie im Plugin; natürliche
  Regeneration wie gemessen; 300 Kämpfe je Lage für die engen Vergleiche, 80 für die übrigen, Stand 31.10.2026) ist keine Messregel in jeder Lage mindestens so gut
  wie die festen Schwellen bei gleichem Preis:
  - „Heilen, wo die Heilung ganz trifft" (sein Bild wörtlich) ist sicherer: in der Leichtgruppe mit Treffern ohne
    Vorwarnung 0 statt 2,7 Tote je 100 Kämpfe und ein Viertel der Zeit unter 30 %, im Raid 3,0 statt 5,7 Tote. Es kostet
    4 bis 5 Heilzauber mehr je Heiler und 180 s, 8 bis 18 Punkte mehr Überheilung und 16 bis 32 Punkte weniger genutzte
    Regeneration – und verhält sich damit fast genau wie um 20 Punkte höhere Schwellen: gleiche Tote, gleiche Zeit unter
    30 %, knapp einen Heilzauber weniger und 0 bis 7 Punkte weniger Überheilung als diese. Die Messgröße ist also keine
    neue Fähigkeit, sondern dieselbe Haltung mit etwas weniger Überheilung, und die wählt er mit den Schwellen selbst.
  - Eine aus den bisherigen Treffern je Mitglied gelernte Startschwelle ist im Raid sicherer (2,7 statt 5,7 Tote), in
    der Leichtgruppe gefährlicher (9,0 statt 2,7): Bis zum ersten großen Treffer setzt sie zu tief an. Nur bei Gefahr zu
    heilen kostet überall Tote (in der Leichtgruppe 94 je 100; gerechnet über 80 Kämpfe, weil der Abstand keinen engeren Vergleich braucht).
  - Aufstocken nur mit kostenlosen Mitteln – Fähigkeiten und Lilien, wo sie ganz treffen – liegt zwischen heute und 10
    Punkten höher und ist in der Leichtgruppe weniger sicher als diese für den ähnlichen Preis (1,7 statt 0 Tote je
    100). Fähigkeiten nur bei vollen Ladungen zu verbrauchen, ändert nichts (im Rauschen).
  Als Ersatz der Schwellen ist keine davon gebaut: Die gelernte Startschwelle und das Heilen nur bei Gefahr kosten in
  einer Lage Leben; „Heilen, wo die Heilung ganz trifft“ zwänge jedem Spieler die höhere Sicherheit auf, die er sonst mit
  den Schwellen selbst wählt (seine Vorgabe, die Einstellungen zu belassen). Neben den Schwellen bringt sie dem, der die
  Gruppe voller halten will, dieselbe Sicherheit wie um 20 Punkte höhere Schwellen mit knapp einem Heilzauber und 0 bis 7
  Punkten Überheilung weniger. *Offen, mit Preis* (TODO, „Heilung: „Heilen, wo die Heilung ganz trifft“ als wählbare
  Haltung“): Konstruktion: eine Haltung neben den Schwellen, ab Werk aus; Preis: eine weitere Einstellung, und ihr
  Vorteil gegen höhere Schwellen ist nur im Modell gemessen.
- **Je Einstellung:** Die vier Startschwellen bleiben (Haltung gegen Treffer ohne Vorwarnung). Die HoT-Spalte bleibt: Ab
  Werk senkt ein voller HoT die Schwelle um 10 Punkte, etwa ein Tick von Regena auf einem Damage Dealer (250 Potenz je
  Tick; eine Heilung von 800 Potenz gab an seinem Abend vom 25.10. im Median 31 % der maximalen HP des Ziels). Eine
  gemessene Anrechnung des Ticks gäbe für Regena dasselbe, für schwächere HoTs weniger, vor dem ersten Tick nichts; im
  Kampf verschiebt das die Schwelle um wenige Punkte, nicht modelliert. „AoE heal HP spread" bleibt (eigener Punkt in
  diesem Abschnitt). Fähigkeit vor Zauber bleibt: kostenlose Fähigkeiten schon über der Schwelle zu verbrauchen, ist
  nicht billiger als höhere Schwellen (*Im Modell*). Die Rollenschwellen ordnen nur das Ziel (Konzept 07).
  „When the lowest party HP is below" setzt dieselbe Haltung für die Füllheilung, wo kein Ziel angreifbar ist, und
  begrenzt sie auf die Mitglieder darunter (Konzept 07, „Die Füllheilung: heilen, wenn nichts anderes zu tun ist“).
- **Nicht gebaut, zu klein:** Die Lilie am Überlauf auf Afflatus solatii statt laetitiae, wo sie mehr heilt, hätte an
  seinen Abenden 0 und höchstens 4 % mehr wirksame Lilienheilung gebracht (nicht jede fiel am Überlauf). Eine
  Flächenheilung abzubrechen, wenn die Gruppe während des Wirkens anderweitig hochgeheilt wird, wie es „Stop
  single-target GCD heals once the target is above the threshold" für Einzelheilungen tut (Konzept 07), hätte 2 von 15
  Flächenheilungen betroffen.
- **Wenn er die Gruppe voller halten will:** Um 10 Punkte höhere Schwellen senken im Modell die Tote in der Leichtgruppe
  mit Treffern ohne Vorwarnung von 2,7 auf 0 je 100 Kämpfe und die Zeit unter 30 % auf ein Drittel, im Raid von 5,7 auf
  4,0 und auf die Hälfte – für 2 bis 3 Heilzauber mehr je Heiler und 180 s (rund 3 bis 4 % seiner GCDs), 3 bis 9 Punkte
  mehr Überheilung und 6 bis 12 Punkte weniger genutzte Regeneration. 20 Punkte höher ist sein Bild (*Im Modell*). Wie oft
  Treffer ohne Vorwarnung kommen, ist die Annahme des Modells; deshalb bleibt die Wahl seine.

- **Die Schwellen auf den Gruppendurchschnitt lesen die Vorausschau.** Horoscope und Lady of Crowns (Astrologe),
  Holos und Pneuma (Weiser), Fey Blessing und Indomitability unter der Notfallschwelle sowie Recitation mit
  Indomitability (Gelehrter) vergleichen `PartyMembersForecastAverHP`, die Füllheilung das vorausberechnete Minimum –
  die Gesundheit beim Eintreffen, nicht den Stand; der Text von „Heal ahead of incoming damage" nennt jede Heilschwelle
  (A182). Im Kampf: Pneuma als Gruppenheilung (ein GCD mit Wirkzeit) fällt um die Strecke früher, die die Gruppe bis
  zum Eintreffen verliert; bei den Fähigkeiten reicht die Vorausschau nur über die Animationssperre, dort ändert sich
  fast nichts. Mit der Vorausschau aus lesen die Schwellen den Stand.

- **Schutzschwellen der Tanks lesen die Gesundheit ohne Vorausschau** (Cover, Intervention, The Blackest Night,
  Tengentsu des Samurai). Keine Lücke: Die Vorausschau einer sofort wirkenden Fähigkeit reicht nur über die
  Animationssperre (`GetForecastHealthRatio(instant)`), und der Text von „Heal ahead of incoming damage" nennt
  Heilschwellen, nicht Schutz.
- **„AoE heal HP spread"** wählt zwischen Flächen- und Einzelheilung über die Streuung der Gesundheit. Die Rechnung über
  die wirksame Heilmenge – Fläche, wo sie mehr von dem heilt, was fehlt, als die Einzelheilung auf dem, dem am meisten
  fehlt – wählt im Modell in keiner Lage anders, auch nicht bei Treffern auf zwei bis sechs Mitglieder; sie bräuchte die
  gemessene Heilmenge beider Aktionen und vor der ersten Landung im Gebiet doch die Streuung. Nicht geändert.
- **„Stop healing when enemies will die within"** gilt nur für Heilungen von Tanks und Damage Dealern (`StateUpdater`);
  ein Heiler heilt unabhängig davon. Im Kampf hält sie bei niedriger Gesundheit eine Selbstheilung zurück, während die
  Gegner weiter treffen; ein Tank ohne lebenden Heiler kann so am Ende eines Rudels sterben. Wie oft, ist unbelegt.
  *Offen, mit Preis* (TODO, „Stop healing when enemies will die within: keine Gefahrenausnahme“): Konstruktion: dieselbe
  Gefahrenausnahme wie bei „Use GCDs to heal“ – steht der Spieler in der kritischen Klasse, heilt er trotzdem; Preis:
  am Ende eines Rudels eine Heilung, die der Tod der Gegner überflüssig gemacht hätte.
- **„Heal a target under an invulnerability only below this HP"** ist eine Haltung (wie tief ein Tank unter
  Unverwundbarkeit fallen darf); Living Dead folgt eigenen Regeln (Konzept 09).

### Abwehr

Die Regeln des Forks (Tankbuster-Plan, Übernahme vom Mit-Tank, Streckung der Gruppenwerkzeuge, „Spend only the
mitigation a measured tankbuster needs", „Place them where they cover the most party members" für Bodenflächen,
Konzept 07) urteilen selbst und sind ab Werk an; ihr Schalter ist Notausschalter.

- **Pull-Abwehr: Gegnerzahl als Vorbote, der Verlauf für die großen Abklingzeiten.**
  „Use tank mitigation when this many enemies target you", „Health the big mitigation waits for" und
  „Use tank mitigation below this HP" sind eine Haltung mit Laufzeiturteil wie die Heilschwellen: Die Einstellung sagt,
  wie nah am Rand er die großen Abklingzeiten zurückhält, der gemessene Verlauf urteilt, ob die Lage sie erreicht.
  Regel, Voreinstellungen und Modell: Konzept 09, „Die Abwehr im Pull“.
- **Ohne Heiler.** „Without a living healer, spend your defence to stay alive longer" (ab Werk an) ist eine Regel, die
  selbst urteilt: Lebt kein Heiler, öffnet die Einzelabwehr bei jedem Angriff auf ihn, und eine Minderung geht, sobald
  sie bis zum nächsten fälligen Tankbuster wieder bereit ist – fällig nach BossModReborn oder nach dem Abstand der
  Tankbuster in diesem Kampf (Konzept 08, „Ohne Heiler: den eigenen Tod hinauszögern“). Keine Zahl für ihn: Ob ein
  Heiler lebt, wann der nächste Tankbuster fällig ist und wie lange eine Abklingzeit läuft, liefert das Spiel. Der
  Schalter ist Notausschalter.
- **„Use invulnerability below this HP"** ist die letzte Stufe unter dem Tankbuster-Plan; die Stufe darüber urteilt
  am gemessenen Treffer (Konzept 09). Haltung, nicht geändert.
- **Vorlaufzeiten der BossModReborn-Zeitleiste** (Fläche 5 s, Tankbuster 3 s, Rückstoß 3 s; nur mit „Use BossModReborn's
  timeline for proactive mitigation", ab Werk aus). Der Wert trägt eine Spieltatsache: Eine Minderung als Fähigkeit
  braucht bis zum Treffer die verbleibende Ausführungssperre oder die Restwirkzeit eines laufenden Zaubers (Konzept 08,
  „Der Verbraucher: vorausberechnete Gesundheit statt zweiter Mechanismus“, Vorlaufzeit der oGCD-Heilung) und darf nicht
  vor ihm ablaufen (ihre Wirkdauer, die die Jobregeln über `BMRShouldRefreshBefore` schon lesen). Bei einem Tank mit
  sofort wirkenden GCDs ist das die Ausführungssperre, bei einem Heiler mitten in einem Zauber dessen Restwirkzeit; 3 s
  für Tankbuster und Rückstoß und 5 s für Flächen decken beides, solange die Restwirkzeit darunter liegt. Eine
  Wiederbelebung ohne Swiftcast mit längerer Wirkzeit deckt kein Vorlauf. Eine Untergrenze aus dem GCD änderte nur einen Wert, den er selbst unter einen GCD setzt – gegen den Text
  der Einstellung, die ihm die Wahl gibt. Die Ungenauigkeit der Vorhersage von BossModReborn ist nicht gemessen; sie
  wäre der eigentliche Grund für einen Spielraum. Nicht geändert.

### Wiederbelebung, Verbrauchsgüter, MP

- **Wen und womit wiederbelebt wird**, ob Swiftcast dafür bleibt: seine Entscheidung (Swiftcast bleibt für
  Wiederbelebungen, CLAUDE.md, „Spielweise"). Andere stellen Schaden vor die Wiederbelebung (seine Präzisierung,
  03.11.2026: „meine regel ist meine regel"). Swiftcast bleibt für die Wiederbelebung bereit, außer der Spieler wählt
  es ausdrücklich ab (seine Vorgabe, 03.11.2026, A503; „Swiftcast: Wiederbelebung oder Schaden“).
- **„Don't raise below this MP"** (2400) ist ab Werk genau der Preis der Wiederbelebung; das Spiel prüft den Preis
  ohnehin, die Einstellung wirkt erst darüber, als Rücklage für Heilungen. Seine Haltung. Der Weißmagier wirkt unter Thin
  Air auch darunter (`WhiteMageRotation`).
- **Tränke, Tinkturen, Phönixfeder:** Sie kosten außerhalb des Kampfes; seine Entscheidung.
- **„Use Lucid Dreaming below this MP"** (6000): Lucid Dreaming fällt unter einer MP-Schwelle, nicht auf
  Abklingzeit – seine Entscheidung (01.10.2026):
  „lucid dreaming ist absichtlich an mp gebunden, da ansonsten evtl. cast, wenn full mp und das fehlt später, wenn dann wirklicher bedarf an mp herrscht. auch das ist sicherheit!"
  Bei vollem MP verfiele die Wirkung, und die Abklingzeit fehlte, wenn MP wirklich gebraucht wird. Offen ist nur die
  Höhe der Schwelle. Sie trägt eine Spieltatsache: Lucid Dreaming gibt über 21 s MP (Potenz 55,
  Wirktext), und sie laufen nicht über, solange MP jetzt plus Lucid plus natürliche Regeneration minus Verbrauch in
  diesen 21 s unter dem Höchststand bleiben. Der Verbrauch ist aus dem eigenen MP-Verlauf messbar. Bei Heilern tragen MP
  Heilungen und Wiederbelebung, also die Sicherheit: Ein Heiler mit geringem Verbrauch verschenkt MP, einer mit hohem
  setzt Lucid spät und kann vor der nächsten Abklingzeit unter die Rücklage fallen. Die 6000 sind nicht hergeleitet.
  *Offen* (TODO, „Einstellungen mit fester Zahl für eine Größe zur Laufzeit“).

### Takt

„Countdown lead time" ist hier als seine Einstellung geführt, ohne Grund, während der Bestand den Takt als
Laufzeitgröße einordnet. *Offen* (TODO, „Einstellungen mit fester Zahl für eine Größe zur Laufzeit“). Ob eine Fähigkeit noch vor den GCD passt, beantwortet die Laufzeit,
nicht „Action ahead“ (A753): Seine Mitschnitte vom 11.11.2026 zeigen, dass ein spätes Weben unter der festen Grenze
den nächsten GCD bis 0,46 s verzögerte. „Action ahead“ bleibt der Vorlauf, ab dem RSR den GCD meldet. Die Verkürzung der
Sperre und der Ausgleich der Bildrate stehen nach seiner Vorgabe, die anderen Werkzeuge zu ersetzen, ab Werk an (Konzept
03, „Weben, Animationssperre und Latenz“).

### Kampflogik je Inhalt

36 Schalter, ab Werk an, je einer für die Sonderlogik eines Kampfes (Immunität ohne passenden Status, Zielreihenfolge).
Das Urteil liest den Zustand des Kampfes; der Schalter nimmt sie heraus, wenn sie einmal falsch greift. Richtig so.

### Rotationseinstellungen

| Art | Beispiele | Einordnung |
|---|---|---|
| Heil- und Schutzschwellen | „Health threshold for Cover", Essential Dignity je Ladung, Taurochole | Haltung; die Heilschwellen der Heiler lesen die Vorausschau |
| Gegnerzahlen | Aspected Benefic und Eukrasian Diagnosis vor dem Pull, Holy-Rückhaltung des Weißmagiers, The Blackest Night im Pull | Haltung, Vorbote vor dem gemessenen Verlauf; zur Pull-Abwehr der Tanks: „Abwehr“ |
| GCD-Heilungen anderen überlassen | „Use GCDs to heal" (Heiler: dem zweiten Heiler; Paladin, Rotmagier, Beschwörer: den Heilern) | Haltung (Schaden statt GCD-Heilung, solange andere heilen), mit der Gefahrenausnahme (A360): Steht ein Mitglied in der kritischen Klasse, heilt die Rotation trotzdem – sonst hinge das Überleben am Verhalten des anderen Spielers. Ab Werk an bei Weißmagier, Gelehrter und Astrologe (A433), aus beim Weisen und bei Paladin, Rotmagier, Beschwörer |
| ausdrückliche Gefahrenschalter | Primal Rend „Dangerous", Crimson Cyclone „at any range", Forked Raiju „Dangerous" | seine Entscheidung gegen die eigene Sicherheit; ab Werk aus |
| Abstände | Stardiver, Dragonfire Dive, Primal Rend, Crimson Cyclone | unter der zentralen Grenze |
| Werte aus Leiste, Status und Abklingzeit | Sheltron bei 100 Oath, Paint-Grenze 5, Restzeiten für Reawaken, Death's Design bei 10 s, Lieddauern des Barden | Spieltatsachen; abzuleiten im Abgleich je Job mit The Balance (Konzept 14, „Vergleich mit The Balance“, für jeden Kampfjob abgeschlossen, A375 bis A414), weil dort ohnehin jede Regel des Jobs gegen den Guide steht |
| Opener, Reihenfolgen | Opener des Weisen und Dunkelritters, Liedfolge, Beschwörungsreihenfolge | Strategie; der Abgleich mit The Balance setzt die Voreinstellung |

**Einzeln geprüft** (zweiter Durchgang, sein Auftrag vom 25.10.2026 abends): jede der 243 Einstellungen an ihren Lesern
im Code.
- *Leser:* jede wird gelesen.
- *Text gegen Code:* ein Widerspruch, „Use GCDs to heal" (behoben, A360; „Sachstand“). Was „Set to 0 to disable" verspricht, hält der
  Code (Sheltron prüft `> 0`, Intervention und Cover mit einer Schwelle, die bei 0 nie greift).
- *Swiftcast:* Ab Werk verbrauchen ihn für Schaden nur die beiden Schalter des Piktomanten (Rainbow Drip, Motiv; er hat
  keine Wiederbelebung). Der Rotmagier nimmt ihn nur mit „Use Swiftcast for damage", ab Werk aus (C150, A503). Die Rotations-Swiftcasts des Beschwörers sind ab Werk aus, die Heiler halten ihn mit „Swiftcast
  restriction" für die Wiederbelebung, der Weißmagier die letzte Ladung von Thin Air.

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
  Swiftcast ohne Rücklage für die Wiederbelebung (Konzept 11, A936).

**Swiftcast: Wiederbelebung oder Schaden** (sein Vorschlag, dann seine Vorgabe, 03.11.2026: „schaden wird häufiger
generiert als rezz, also muss verhindert werden, dass swiftcast für rezz nicht bereitsteht, außer spieler will explizit
nicht mit swiftcast rezzen"; A503). Wirkung und Rechnung in Konzept 11, „Swiftcast bleibt für die Wiederbelebung bereit".
- *Gebaut:* Swiftcast ist für die Wiederbelebung zurückgelegt, solange sie gelernt ist und „Raise with Swiftcast or
  Dualcast" (ab Werk an) an steht. Schaden nimmt ihn nur, wo der Spieler es ausdrücklich wählt: die Einstellung aus oder ein
  Schadensschalter der Rotation (ab Werk aus), beim Rotmagier „Use Swiftcast for damage". Mit der Einstellung aus nimmt
  die Wiederbelebung einen schon laufenden Swiftcast oder Dualcast nur, bevor er ungenutzt abliefe (seine Vorgabe, A504;
  Konzept 11).
- *Wählbare Lagen:* nur Wiederbelebung (Voreinstellung, seine Regel); Schaden mit Wiederbelebung, wenn Swiftcast gerade
  bereit ist (Schadensschalter an); nur Schaden (Einstellung aus, Schadensschalter an); Swiftcast von Hand (beides aus).
- *Antithese* „ein Schalter ist klarer als fünf": für den Beschwörer zutreffend, doch die fünf sind Upstreams und
  stufenabhängig; sie zu einem zusammenzulegen, hieße Upstreams meistgeänderte Datei umzubauen. Die Rücklage selbst ist
  zentral und gilt für jeden Job; nur die ausdrückliche Wahl sitzt bei der Rotation, die den Schaden kennt.
- *Bewegung:* Jeder ausdrückliche Gefahrenschalter (Primal Rend, Crimson Cyclone, Forked Raiju, Displacement nach
  Engagement, Corps-a-corps in Bewegung) ist ab Werk aus. Die Anstürme der Tanks mit Ladungen (Intervene, Onslaught)
  fallen als Schaden nur mit ihrer Option, ab Werk aus, und dann nur gegen einen Boss (seine Vorgabe, 20.11.2026;
  Konzept 02, „Ansturm der Tanks im Kampf“). Die Vorstöße, die die Rotationen ab Werk als Schaden nutzen
  (Corps-a-corps), stehen unter der zentralen Abstandsgrenze.
- *Für den Abgleich mit The Balance vorgemerkt* (Spieltatsache oder Strategie, keine Spielerentscheidung):
  - Restzeiten von Swift und Hunt vor Reawaken (je 10 s) und der Bündelzeitpunkt vor Serpent's Ire (75 s), Viper –
    abgeglichen (A387): The Balance nennt für beide keine Zahl; der Reawaken-Ablauf dauert laut Spielblatt 13,2 s,
    unter Swiftscaled 11,22 s, sein letzter Schlag fällt nach rund 8,7 s – die 10 s decken ihn mit kleinem Polster. Die
    75 s sind die Bündelstrategie, keine Spieltatsache
  - Paint-Grenze 5, Piktomant – abgeglichen (A385): fünf Ladungen sind die Obergrenze des Spiels (The Balance); die
    Einstellung erlaubt eine niedrigere Schwelle
  - Lieddauern 43/43/34 s, Barde – abgeglichen (A382): The Balance nennt dieselben Zeiten; die Liedlänge selbst kommt
    aus dem Spiel
  - Death's Design bei 10 s, Schnitter – abgeglichen (A383): The Balance nennt keine Zahl; die Einstellung gilt nur mit
    der eigenen Zeitwahl, ab Werk aus, sonst plant die zentrale DoT-Planung
  - Meikyo Shisui bei 14 s im Countdown, Samurai – abgeglichen (A381): der Opener von The Balance setzt ihn bei −14 s
  - Earthly Star bei 4 s im Countdown, Astrologe – abgeglichen (A387): The Balance setzt ihn bei −4 s („our bread and
    butter")
- *Aus dem Abgleich mit The Balance umgestellt:*
  - „Use Ley Lines automatically" (Schwarzmagier) ist ab Werk an (A386): Aus setzte RSR Ley Lines nie; The Balance
    setzt sie etwa auf Abklingzeit, und ein vertaner Kreis kostet Schaden, keine Sicherheit (Konzept 14, „Schwarzmagier:
    Feuer und Eis, Ley Lines").
  - Die Schätzung „8 % der eigenen Gesundheit als Gruppenschaden je Sekunde", mit der der Gelehrte Bio auf kurzlebige
    Ziele vermeidet, gilt nur, solange für das Ziel keine Zeit bis zum Tod gemessen ist
    (`CustomRotation.IsTimeToKillMeasured`); danach entscheidet die Messung gegen die Zeit bis zum Tod der Aktion (A387).
    So hält sie Bio nicht auf einem Ziel zurück, dessen gemessene Zeit lang genug ist.

**Beschwörer: Upstreams Optionen (444388102) nach dem Nachteil** (seine Frage nach A497; Wirkung im Einzelnen Konzept
01, SMN, „Eine offene Gunst verfällt mit der nächsten Beschwörung“, der Trank Konzept 14, „Beschwörer“):

| Option, ab Werk | Was sie im Fork tut | Nachteil der Option | Nachteil einer Entscheidung im Spiel | Stand |
|---|---|---|---|---|
| „Use potion", an | sperrt die Arznei | doppelt: „Tincture usage" je Job kann schon „Nowhere"; aus überstimmt sie dort „Anywhere" | keine (die zentrale Einstellung bleibt, Kosten außerhalb des Kampfes sind seine Wahl) | entfernt (A500): seine Vorgabe, Tinktur in jeder Burstphase, nur der Inhalt ist ein Schalter (Konzept 03) |
| „Potion timing", erstes Searing Light | „ab dem zweiten" wartet auf ein Searing Light nach 30 s | „ab dem zweiten" bringt nie mehr Tinkturen ins Fenster (300 s Wiederverwendung: 0, 6, 12 Minuten gegen 2, 8, 14), weniger bei Kämpfen von unter 2, 6 bis 8, 12 bis 14 Minuten | immer das erste: nur wo das erste Fenster in einem bestimmten Kampf nichts trifft – Wissen über den Kampf | entfernt (A500): seine Vorgabe „wenn nutzbar und vorhanden" |
| „Only use potion during a big summon", aus | Arznei erst mit der Demi | fast wirkungslos: Searing Light fällt im Fork unmittelbar vor der großen Beschwörung; sie schiebt die Arznei nur um einen GCD hinter die Beschwörung und trennt den Rest des Buffs nach der Demi ab | keine | entfernt (A500) |
| „Do not summon … while attuned or holding Favor", aus | hält die nächste Primal bis zur Folgeaktion | eingeschaltet schädlich: bis 1560 Potenz je Runde (Frage 3); die Folgeaktionen gehen ohnehin vor | keine (die GCD-Folge leistet es schon) | entfernt (A500, nach seinem Maßstab) |
| „Dynamic primal order", aus | Titan in Bewegung, Ifrit am Ziel, sonst Garuda | eigener Teil nur noch „sonst Garuda", 25 Potenz je zwei Minuten weniger | – | ersetzt durch die Fork-Regel „Ifrit vor, solange der Zyklon folgen darf" (A499, ab Werk an, Bilanz +686 Potenz je Runde, in der sie greift); entfernt (A500) |
| „Swiftcast for movement uptime", aus | Swiftcast auf Ruby Rite und Slipstream | eine Wahl für Spieler, die Schaden vor Wiederbelebung stellen (seine Präzisierung: seine Regel gilt für ihn) | – | belassen, aus: die ausdrückliche Wahl des Spielers („Swiftcast: Wiederbelebung oder Schaden") |

Entfernen kostet Pflege: `SMN_Reborn` ändert Upstream oft (33cd2a99b, 444388102, df7215872 in einer Woche), und jede
entfernte Zeile ist eine Stelle, an der ein Merge kollidieren kann. Im Kampf ändert das Entfernen ab Werk nichts.

## Bilanz im Kampf

**Abstand für Sprungangriffe.** *Stärke:* Ein Paladin, der für eine Mechanik abseits steht, springt nicht mit
Intervene zurück auf den Boss – in die Fläche, der er ausgewichen ist; ein Dragoon nicht mit Stardiver oder
Dragonfire Dive aus 20 Yalm. Am Ziel (bis 3 Yalm) ist jeder Sprung nur Schaden. *Schwäche:* Steht er
länger abseits, wartet der Sprung. Intervene geht als Schaden nur mit seiner Option (ab Werk aus); eingeschaltet hat es
zwei Ladungen bei 30 s Abklingzeit, und eine Ladung geht nur verloren, wenn er lange genug fernbleibt, dass beide voll
sind. Stardiver ist an Life of the Dragon gebunden (20 s); bleibt der
Dragoon die ganze Zeit fern, entfällt er und mit ihm Starcross. Dragonfire Dive (120 s) verschiebt sich nur. Werte aus
dem Job-Guide, abgerufen am 25.10.2026. *Chance:* Dieselbe Prüfung steht jeder Rotation offen (`GapCloserAllowed`,
öffentlich im Paket). *Bedrohung:* Ein Spieler, der die Sprünge
als Rückweg zum Boss nutzt, läuft selbst; sein Vorwärts-Befehl hebt die Grenze auf. *Überwiegt:* die Sicherheit.
Der Fall, in dem der Sprung schadet – er steht abseits, weil dort eine Mechanik liegt –, ist der wahrscheinliche
Grund, abseits zu stehen; der Verlust ist ein verschobener oder einzelner verlorener Angriff.

**Heilschwellen auf den Gruppendurchschnitt.** *Stärke:* Pneuma als Gruppenheilung geht los, wenn die Gruppe beim
Eintreffen unter der Schwelle stünde, nicht erst, wenn sie schon darunter steht – im Takt der übrigen Heilschwellen.
*Schwäche:* Wie jede Vorausschau schlägt sie nach einer kleinen Delle etwas früher an. Für das einzelne Mitglied kostete
das im Regelkreis keine zusätzliche Heilung (Konzept 08, A356); für den Durchschnitt ist das nicht eigens modelliert,
sondern daraus geschlossen, weil er aus denselben Einzelwerten gebildet wird. Bei den Fähigkeiten reicht die
Vorausschau nur über die Animationssperre. *Chance:*
`PartyMembersForecastAverHP` steht jeder Rotation offen. *Bedrohung:* keine neue – mit der Vorausschau aus lesen die
Schwellen den Stand. *Überwiegt:* der Nutzen, klein, und die Schwellen einer Rotation meinen denselben Zeitpunkt.

**Verzögerung der Wiederbelebung.** *Stärke:* Ein Gefallener steht bis zu 3 s früher auf. *Schwäche:* keine im Kampf;
zwei Wiederbeleber auf denselben Leichnam verhindert der Ausschluss, sobald einer wirkt (Konzept 11). *Bedrohung:*
RSR wirkt sichtbar schneller als ein Mensch – das ist die Abwägung, die der Spieler mit der Einstellung trifft.
*Überwiegt:* der Nutzen; seine eigene Einstellung stand ohnehin auf 0.

## Grenzen

- Die Grenze für Sprungangriffe sitzt bei den Aktionen (`GapCloserAllowed`) und, für jede Aktion vom Typ
  `HostileMovingAttack`, als Einengung in der Zielwahl (`ActionTargetInfo`, A961; „Abstand für Sprungangriffe“). Eine
  neue Sprungaktion von Upstream ohne eigene Prüfung bekommt nur die Einengung mit Rückfall: Steht kein Ziel innerhalb,
  springt sie auf ein fernes; beim Abgleich
  eines Syncs ist jede neue Aktion vom Typ `HostileMovingAttack` darauf zu prüfen.
- Die fremden Rotationen (in den Jobordnern ohne Jobkürzel vor dem Namen) sind nicht angepasst: Wer dort Intervene nutzt, bekommt die Grenze über
  `PaladinRotation`; Forked Raiju in `BeirutaNIN` bleibt, wie diese Rotation es baut.
- Seine Konfiguration ist nicht messbar. Eine Aussage über eine Voreinstellung sagt nichts über seinen Wert.
- *Prüfgrad:* statisch am Code (jeder Leser der genannten Einstellungen), Versionsgeschichte für die Herkunft,
  Compile; im Spiel beobachtet ist nur der Defekt vor der Einengung (20.11.2026), nicht ihre Wirkung. Die Wirkung ist ohne Laufzeitfrage: Der Sprung fällt oder nicht, je nach Abstand.
