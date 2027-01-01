# 03 · Kommentierung der Regeln

Die Regeldateien (`CLAUDE.md`, `.claude/rules/`, `.claude/skills/`) enthalten nur Arbeitsanweisungen: Handlung,
Bedingung, Grund in einem Halbsatz und die Einordnung (seine Vorgabe, seine Präzisierung, meine Ableitung). Diese Datei
ist ihre Kommentierung: je Regel, unter ihrem Titel und in der Ordnung der Regeldatei, die Herkunft mit seinem Wortlaut
und Datum, die Fälle, aus denen sie entstand, und die Auslegung. Sie lädt nicht von selbst.

Gelesen wird sie, bevor ich eine Regel ändere (eine Vorgabe von ihm ändere ich nur mit ihm, und welche Stelle seine ist,
steht hier), und wenn ich in einer Lage ohne Wortlaut den Zweck einer Regel bestimme (REGEL, „Geltung“). Das Archiv
(`AUDIT_LOG.md`) bleibt das Protokoll der Vorgänge; die Kommentierung nennt je Regel die Einträge, die sie tragen. Grund
der Trennung: Eine Regel wird in jeder Sitzung geladen und soll beim Arbeiten nur zwischen Handlungen wählen; Herkunft,
Zitat und Fallgeschichte wählen nicht, kosten aber in jeder Sitzung Kontext (A1202, A1210).

## CLAUDE.md

### REGEL

- Herkunft: Fassung V5i aus Wishbringer71/LLM-Framework (Kernregel, Abschnitt „K-REGEL“); seine Einstellungen tragen V5i,
  bis er den Wortlaut hier übernimmt. Eingetragen auf seine Anweisung vom 16.11.2026; die Änderungen seither stehen im
  Archiv (A841, A842, A860, A861, A863, A1082, A1085). CLAUDE.md sagte bis A1885, in seinen Einstellungen stehe dieselbe
  Fassung; was dort steht, ist von hier aus nicht lesbar.
- Änderung bei Bedarf: seine Vorgabe vom 15.11.2026 im LLM-Framework (die Regel wird verbessert, wo nötig, die
  Arbeitsqualität darf dabei nicht sinken) und vom 17.11.2026: „DU WIRST SIE ÄNDERN WENN BEDARF BESTEHT“.
- Fehlerhafte Tests („Flawed tests“): seine Präzisierung vom 16.12.2026 (A1082); Wortlaut unter `pruefmittel.md`,
  „Keine Umgehung einer Prüfung“.

### Was wann gilt

- Jede Regel genau einmal im Repository, editierbar, keine Kopien: seine Vorgabe vom 27.10.2026.
- Regeldateien laden über Read, Edit und Write, nicht über die Shell: gemessen am 27.10.2026 (A423); erst mit dem
  Ergebnis des Aufrufs, wie jeder Hook-Text (A682).
- Prüfsumme der REGEL (`regel.sha256`): Issue #26 vom 16.11.2026.

### Prüfpunkte

**Sitzungsbeginn, Arbeit an einem anderen Repository.** Claude-Code-Dokumentation, „Settings in cloud sessions“ (gelesen
16.11.2026): Eine Cloud-Sitzung mit mehreren Repositories „starts above the clones“ und liest aus deren
`.claude/settings.json` keine Hooks. Der Startordner wird beim Start festgelegt; nach dem Anhängen weiterer Repositories
liefen die Hooks hier beim Fortsetzen und nach einem Neustart weiter (A841, A1085).

**Frage oder Aussage bekommt eine Antwort.** Zweimal gebrochen (A1016, A1082); kein Hook, weil die Unterscheidung am
Inhalt hängt.

**Mehrere Aufgaben getrennt.** Seine Vorgabe vom 16.12.2026: „vermische das nicht ungefragt“, „dein zusammenfügen von
aufgaben ist auch nicht autorisiert“. Fall A1086: Fehlerprüfung, Audit und Codevergleich der Konzepte sollten in einem
Durchgang je Abschnitt laufen; der Codevergleich gilt aber den korrigierten Konzepten. Freigabe der Reihenfolge: seine
Angabe vom 19.12.2026, „bei reihenfolge der aufgaben: das was am sinnvollsten ist“.

**Vollständig.** Seine Vorgabe vom 17.11.2026: „wenn ich vollständig und umfassend sage, dann hast du das zukünftig auch
zu beachten und nicht nur stichproben zu nehmen“. Fälle A856, A857: Die Puppensitzung wurde erst über 60 s, dann nur
über Aktionen ab 60 s Abklingzeit ausgewertet und als ausgewertet gemeldet. Der Hook prüft nicht, ob der Umfang stimmt
(A870).

**Weitergaben aus seinen anderen Repositories.** Seine Vorgabe vom 14.11.2026: „Gemeldete issues anderer eigener repos
sind zu beachten“; Präzisierungen vom 14.11.2026: „du hast nicht in anderen repos zu arbeiten“ und (in KSP-MyContracts)
„issues erst bei neuen aufgaben prüfen, keine regelmäßige prüfung“.

**Text eines anderen LLM.** Seine Rüge vom 16.11.2026: „nur weil ein anderes llm was geschrieben hat, glaubt ihr, dass
das stimmt und ungeprüft übernommen werden kann. das ist bullshit“ (A839 bis A841); vom 17.11.2026: „selber denken und
prüfen bildet, nicht das einfache nachplappern“ (A858).

**Erfolglose Suche.** Fall A750: Ein regulärer Ausdruck meldete für 63 Ids „kein Modul in BossModReborn“, die direkte
Suche fand 58.

**Neueste Fassung jeder Abhängigkeit.** Seine Vorgabe vom 15.12.2026: „updates kommen nicht ohne grund. entweder feature
erweiterungen oder fehlerbeseitigungen. das ist zu nutzen“. Durchgesetzt: `check_package_updates.py` (Konzept 24,
„Abhängigkeiten auf dem neuesten Stand“).

**Entscheidbar aus den Quellen.** Seine Rügen vom 02.10. und 18.10.2026; eine Frage nach der Voreinstellung einer neuen
Regel nannte er eine Beleidigung. Kein Skript, weil die Antwort einer Quelle am Inhalt hängt (A938).

**Optimum statt Entscheidung.** Seine Vorgabe vom 07.11.2026: „wenn ich ein optimum haben will, sollte das so gut sein,
dass keine entscheidung nötig ist“; Präzisierungen vom selben Tag: „also ist das optimum zu verbessern und nicht die
entscheidung zu kappen“, „die entscheidungen sind solange nachzuforschen, bis auch dort ein optimum gefunden wurde“.
Grund in seinen Worten: Entscheidungen müssen getroffen werden, wenn bei jeder Alternative eine Kröte zu schlucken ist.

**Frage im Loop an Spielszenen.** Seine Vorgabe vom 26.10.2026; „teilweise entkräftet“ als Freibrief: A246. Gebündelte
Fragen mit eigenem Loop: seine Vorgabe vom 05.11.2026.

**Gebautes entfernen.** Seine Vorgabe vom 03.12.2026: „wenn du code umbaust, läßt du schließlich alte codefragmente auch
nicht liegen. genauso sind obsolete tests, branches und andere überflüssig gewordene dinge zu behandeln. aber nie
ungeprüft. es muss absolut klar sein, dass nichts gelöscht wird, was noch benötigt werden kann. lieber vorsichtig sein“.
Prüfung auf Sinn: seine Vorgabe vom 14.11.2026: „Bevor du irgendwas gebautes entfernst, hast du zu prüfen, ob es sinnvoll
war. Einfach so löschen ist nicht!“ (A813).

**Zug beenden.** Zweimal gerügt; seine Rüge vom 07.11.2026: „du bist mit beastmaster noch nicht fertig“. Dritter Bruch
mit Rüge vom 21.11.2026 (A967) führte zu `stop_check.py`.

**Nach einer Abweisung den Commit prüfen.** Fall: e28c95e beschreibt eine Änderung an BurstWatch und ändert nur Konzept
03 (A841).

**Nach einem Merge erneut prüfen.** A324.

**Pre-Push-Gate statt CI-Lauf je Push.** Seine Frage vom 19.11.2026, ob die Prüfung in dieser Umgebung laufen kann
(A895). Seine Vorgabe vom 22.12.2026: „ci von github kann genutzt werden. es soll bloß sparsam genutzt werden, da es
eine limitierung hat.“ Auslegung: Sparsam ist ein Lauf, dessen Antwort das Gate hier nicht geben kann.
Seit A1882 läuft `build.yaml` in jedem Release mit; der eigene Lauf davor entfiel. Die Kosten sind Wartezeit: Für dieses öffentliche
Repository rechnet GitHub 0 ab (gemessen 01.01.2027), die Grenze aus der Vorgabe trifft private. Roter Lauf ohne Neustart zum Probieren: 33778ad29 war rot, weil der Download von Dalamud an einer
GitHub-Störung scheiterte (17.11.2026).

### Loop

- Grundlagenforschung zuerst: seine Vorgabe vom 13.11.2026 in KSP-MyContracts: „Grundlagenforschung ist der Anfang in
  einem Konzept“.
- Defekt als Klasse: Fälle A838 (ein fehlender Optionswert in sieben Skripten) und A854 (fünf Statusschleifen im
  Code-Review und 25 weitere im Fork).
- Abbruch bei Plateau: übernommen aus KSP-MyContracts (A782).

### Universell zuerst

Seine Vorgabe vom 26.09.2026; für die Konzepte sein Hinweis vom 05.11.2026. Die Stufen und die Namen der Untergruppen der
Nahkämpfer sind seine Präzisierung.

### Maßstab: das Spielgeschehen

- Kausale Kette bis ins Spielgeschehen mit Bilanz: seine Vorgabe vom 25.10.2026.
- Verhalten der Besten belegt nichts: seine Rüge vom 14.11.2026 (A781): „wenn alle von der Brücke springen, springst du
  dann hinterher?“
- Begründung muss unterscheiden: seine Rüge vom 12.11.2026 in Retainer-Repricer; Beispiel A750.
- Spielerlebnis vor Aufwand: seine Vorgabe vom 05.11.2026.
- Mitschnitte als Einzelfälle: seine Vorgabe vom 27.10.2026.

### Der Auftraggeber

**Spielweise.** Sicherheit vor Schaden: Grund in seinen Worten, „Was nutzt eigener Schaden, wenn andere sterben und damit
keinen mehr verursachen?“. Abwägung als seine Entscheidung, andere Spieler als Option: seine Präzisierung vom
03.11.2026. Swiftcast für die Wiederbelebung: seine Vorgabe vom 03.11.2026; Grund in seinen Worten: „Schaden wird
häufiger generiert als ein Rezz“. Gapcloser im Kampf nur hinter einer Option: seine Vorgabe vom 20.11.2026: „wenn
überhaupt, dann solche nutzungen im kampf als option, aber eben nicht per default an“.

**Nutzungsprofil.** Seine Jobs: seine Angabe, Monk bislang nicht (25.10.2026). Genannt: Beastmaster am 31.10.2026,
Blaumagier am 03.11.2026 (bislang nicht gespielt, Angabe vom 11.11.2026), Tiefe Gewölbe am 06.11.2026, PvP am
13.11.2026. PvP mit demselben Optimum: seine Vorgabe vom 13.11.2026; Präzisierung: „die einschränkungen anderer repos
und des upstreams selbst interessieren mich nicht, wenn sie keine technische notwendigkeit sind“. Inhalt in seinem
Profil: seine Rügen vom 03.11.2026 (Bozja) und 06.11.2026 (Tiefe Gewölbe); Kreszentia: seine Angabe vom 08.09.2026
(A43), Süd- und Nordhorn in seinen Uploads (A478, C153); Ausschluss in einem Prüfskript: A519. Churin und Beiruta: seine
Präzisierung vom 19.11.2026: „churin und beiruta waren zu einigen im fork gemachten änderungen inkompatible. sollte sich
das geändert haben, können auch sie bearbeitet werden.“

**Als was seine Angaben gelten.** Beispiel begrenzt nicht: seine Vorgabe vom 03.11.2026 in KerbalMissionDirector: „gilt
für alle Jobs, Piloten waren Beispiel“.

**Getroffene Entscheidungen.** Eigene Stelle selbst korrigieren: so in Retainer-Repricer am 12.11.2026; Fall A750: Die
gelistete Fläche als „unausweichlich“ in der Sperre war meine Ableitung (A630) und ist korrigiert.

### Prüfung und Abschluss

**Prüfgrad.** Eine Prüfrunde je Konzept: Die Fehler in A778, A779, A781 und A789 lagen in Prämissen, die weder
Prüfskripte noch die Eigenkontrolle fanden; Runden bis zum Plateau enden nie (seine Einschätzung vom 14.11.2026: „Die
prüfenden scheinen kein sinnvolles Mittel zu sein, wenn sie so ewig weiterlaufen können“, A814; neun Runden an der
Blickwache, A809, A812). Meine Entscheidung im Loop unter seiner Vorgabe vom 14.11.2026, „im loop entscheiden, was am
sinnvollsten wäre“ (A784); Register `review_once.py` (A815). Neuer Mechanismus nur gegen eine schriftliche Anforderung:
seine Rüge vom 14.11.2026 in KSP-MyContracts: „bei vernünftiger vorausplanender konzeptionierung würde es nicht 10
reviewrunden benötigen … es ist eher ein beleg für deinen fehlschlag“. Befunde hoher Schwere als Befund am Vorgehen:
übernommen aus KSP-MyContracts (A792); an der Blickwache drei Runden in Folge mit mittleren Befunden, seine Rüge vom
14.11.2026 (A812). Prämisse eines Prüfers an der laufenden Operation: C204. Erreichbarer Prüfgrad: A97; Daten zuerst
auswerten: Fall A855, A856 (die Messzeile wurde umgebaut, statt die vorliegende Puppensitzung auszuwerten).

**Definition of Ready.** Konzept vor Code: seine Vorgabe vom 29.10.2026.

### Vorlagen an ihn

- Entscheidung erst mit fertiger Vorlage: seine Vorgabe vom 21.11.2026: „meine entscheidung ist es erst, wenn du das
  problem umfassend beschrieben hast, und eine empfehlung inkl. umfassender begründung geliefert hast, und die erstellung
  der problembeschreibung und der empfehlung inkl. dessen begründung im loop bis zum plateau optimiert wurde“. Fall A957:
  Die Sprungdistanz des Dragoon ging als „deine Entscheidung“ hinaus, mit Preis, ohne Empfehlung und ohne Loop.
- Keine Wiedervorlagen: A421.

### Sprache und Namen

- Chat Deutsch: sein Befehl vom 26.10.2026, dreimal gerügt; Wortliste in Zwischenmeldungen verworfen (A938). Fachbegriffe
  des Jargons: seine Präzisierung vom 27.10.2026.
- Aktions-Ids nur aus `action_ids.py`: zweimal gebrochen (A940, A949).

### Versionskontrolle und Umgebung

- Name des Arbeits-Branches: seine Vorgabe. Push ohne CI-Lauf: A895.
- Gesperrte Operationen: 403 bei Releases („not permitted for this session type“, 22.10.2026); Tag-Push am 25.10.2026 von
  der Rechteprüfung abgewiesen. Release über `publish.yaml`: seine Vorgabe vom 26.10.2026: „ich habe dich angewiesen, zu
  compilieren und zu releasen“.
- Andere Repositories: seine Präzisierung vom 29.10.2026.
- LLM-Framework: seine Angabe vom 14.11.2026 (allgemeines Regelwerk); fertig laut seiner Angabe vom 16.11.2026: „die
  anweisung für das framework galt nur, solange es nicht mature war. was es jetzt ist“; die Sperre vom 14.11.2026 („die
  repo noch im aufbau ist, also hast du daraus nichts zu holen“) ist erledigt. Keine Quelle der Wahrheit: seine
  Präzisierung vom 17.11.2026: „der framework ist scheiße, er ist keine quelle der wahrheit. hat maximal ideen“.
- Lokale Branches selbst löschen: seine Präzisierung vom 02.12.2026: „und warum soll ich was lokales, was du erstellt
  hast, freigeben?“ (A999).

## .claude/rules/code.md

- Möglichkeitssinn: Die ersten vier Fälle brachte er ein, nicht der Loop (A97).
- Funktionen nachschlagen: sein Auftrag vom 31.12.2026: „der code für alle funktionen kann mitunter sehr unübersichtlich
  sein. daher ist eine gute dokumentation der funktionen notwendig, auf die du dich irgendwann nach mehrfacher bestätigung
  berufen kannst. diese muss aber auch bei codeänderungen regelmäßig aktualisiert werden. ebenso muss ein index bzw.
  inhaltsverzeichnis existieren zum nachschlagen.“ Wer bestätigen darf, die Zahl der Bestätigungen und die Pflicht, sie
  bei der Arbeit nachzutragen, sind meine Ableitung (A1691, Konzept 27).
- Keine festen Werte, jede Größe aus der aktuellen Lage: seine Präzisierung vom 12.11.2026 in Retainer-Repricer. Vorrang
  des Spiels: seine Vorgabe vom 12.10.2026; Vorrang als Gewichtung: seine Präzisierung.
- Struktur und Kosten: sein Auftrag vom 13.11.2026; Umbau nur auf dem heißen Pfad: A310. Einstellungen bleiben in
  Upstreams Datei: A891.
- Keine Funktion ohne Bedarf: seine Vorgabe (A173).
- Oberfläche: seine Vorgabe und Präzisierung vom 07.11.2026; Messung des Layouts: A654.
- Heiltrank an der Heilflagge als Fall einer fremden Freigabe: A124, A133.
- Kommentare: seine Vorgabe vom 11.12.2026: „die codekommentare sind zum verständnis des codes da, was er bewirken soll,
  nicht für persönliche anmerkungen“ (A1051).
- Voreinstellung nach Sinn im Kampf: seine Vorgabe vom 29.09.2026; gesperrte Schalter ab Werk an: seine Präzisierung vom
  28.10.2026 zu H1: „zum testen müssten somit alle diese schalter per default auf on sein“.
- Lernende Regeln: seine Vorgabe vom 14.11.2026: „bei testumsetzung darf bloß nicht der supergau entstehen, dass durch
  die neue regel sofort und immer bis zum fix gestorben wird. daher kommt von mir auch immer die vorgabe: ingame
  auswertung und ingame daraus lernen.“ Der sofortige Rückfall auf „ohne Regel“ stellte das Fehlerbild bis zum nächsten
  Build wieder her (A791).

## .claude/rules/konzepte.md

- Nach der Wirkung suchen, nicht nach einem vermuteten Namen: Verfahren aus KerbalMissionDirector.
- Fremden Schutzmechanismus ganz lesen: Fall A778 (BossModReborns Blickschutz ersetzt beim Auslösen „Auto face target“).
- Wechselwirkungen zu Beginn erheben: seine Rüge vom 07.11.2026 (A665).
- Netzzugang unbegrenzt seit 27.09.2026 (seine Einstellung). Zitierform von Webseiten: Fall A938 (die Größengrenze für
  Anweisungsdateien stand im Regelgerüst ohne Geltungsbereich, den der Abruf nur in der Zusammenfassung lieferte).
- Klon vor einer Aussage aktualisieren: seine Frage vom 27.10.2026. Quellen auf neue Stände messen: seine Vorgabe vom
  07.11.2026: „Und immer auch ob Aktualisierungen da sind, welche Nutzen bringen“.
- Upstream-Verhalten prüfen wie eigenes: seine Frage vom 05.11.2026; Fall A565 (Reinigungsliste vor jeder Heilung).
- Gegenstand in das bestehende Konzept: seine Vorgabe vom 01.10.2026; Ebene: seine Vorgabe vom 05.11.2026.
- Anforderungen und Annahmen in einem Abschnitt: übernommen aus KSP-MyContracts, Konzept 08 (A792). Ertrag der
  Loop-Stufen im Konzept: so in Retainer-Repricer und KerbalMissionDirector.

## .claude/rules/archiv-todo.md

- TODO nur RSR: seine Präzisierung vom 29.10.2026. Nur offene Arbeit: seine Rüge vom 18.10.2026. Abarbeiten nach
  Wichtigkeit: seine Vorgabe vom 17.10.2026; „einfach umsetzbar“ sortiert nur: seine Präzisierung vom 24.10.2026; neu
  Erkanntes im selben Schema: seine Vorgabe vom 05.11.2026. „Zur Entscheidung“ ohne Vorlage: seine Rüge vom 14.10.2026.
- Lücken eines laufenden Auftrags abarbeiten: seine Vorgabe vom 28.12.2026, „du sollst es abarbeiten und nicht in todo
  eintragen, da todo gerade gestoppt ist. ausser du unterscheidest in todo, was weiterlaufen kann“. Fall: Der Loop zum
  Schriftspeicher (A1598) war unvollständig, und die fehlende Option stand als neuer Eintrag im angehaltenen TODO
  (A1600). Die Alternative seines Satzes, im TODO zu kennzeichnen, was weiterlaufen kann, ist nicht gebaut: Was zum
  laufenden Auftrag gehört, steht nicht darin.
- Konzeptstellen eines geschlossenen Punkts nachziehen: durchgesetzt seit dem 24.12.2026, nachdem acht Verweise in fünf
  Konzepten und drei Code-Kommentare geschlossene Einträge noch offen nannten (A1532).
- Vorhersagen: A792 (Verfahren aus seinen anderen Repositories), Ergebnis im Eintrag nach KSP-MyContracts, Konzept 07
  (A782). Erster Kontakt zur Laufzeit: Fall A855, A856.

## .claude/rules/pruefmittel.md

**Keine Umgehung, Sperre beim Push.** A938 verwarf eine Sperre für `--no-verify`: kein Fall, Textregel und Pre-Push-Prüfung genügten.
Die Option übergeht aber genau diese Prüfung, und auf einen Push folgt kein Lauf auf GitHub mehr. Die Deny-Regel gilt seit A1881, gemessen mit Claude Code
2.1.358 (Konzept 24, „Schutz von Identität, Zugangsdaten und Release“, S3).

- Selbsttest beider Seiten: Fall `check_status_list.py` (A854, A864). Modelle nur bei geändertem Code: A323, A1056.
  Teildateien lesen: Fall A746 (der Matrix-Generator hätte Addle beim Beschwörer als ungenutzt geführt).
- Fehlerhafte Tests berichtigen: seine Präzisierung vom 16.12.2026: „wenn ein test aber fehlerhaft ist, oder nicht das
  richtige misst und somit nicht zu gebrauchen ist, dann muss er doch wohl änderbar sein“; Fall A1082 (der Selbsttest
  von `lsp_query.py`). Zu Unrecht sperrende Prüfung: Fall A853. Ausgangsstand zuerst: Fall A854.

## .claude/rules/regeldateien.md

- Regeln im Repository, keine Kopien: seine Vorgabe vom 27.10.2026. Hart formulieren: seine Vorgabe vom 16.11.2026:
  „hart formulieren. kein weichgespültes geblubber. wenn du es falscherweise dann nicht beachtest, kannst du nicht
  behaupten, dass es zu ungenau war“. Umfang nach Inhalt: seine Vorgabe vom 27.10.2026; Maß Tokens: seine Vorgabe vom
  20.11.2026: „zeichen und zeilen bei regeln ist ein symptom, keine grundlage für entscheidungen. grundlage sind die
  genutzten tokens“; Messweg A939.
- Prüfen nach jeder Änderung: A134. Durchsetzung nach zweitem Bruch: Fälle in A938 (die Rückfrageregel, zweimal
  gerügt, ohne Hook und ohne Grund; die Sprachregel, deren Hook nur die Schlussmeldung prüft, ohne dass sie es sagte).
  Hervorhebung führt zu Überanwendung: Anthropic, „Prompting best practices“, wörtlich gelesen 16.11.2026: „these models
  might now overtrigger. The fix is to soften any aggressive language“. Fall einer trotz Hervorhebung übersehenen Regel:
  „erst Konzept, dann Code“ stand nur in CLAUDE.md und wurde gebrochen; seit d3cca8881 sperrt `concept_first.py`. Als Konzept zählt dabei nur, was
  unter `docs/rotation-flow/` offen ist (A1880): Ein offener Release-Text öffnete zuvor jede Codeänderung.
- Regeln ohne Zitate und Ereignisse, Konkretisierung in der Kommentierung: sein Auftrag vom 19.12.2026: „regeln sind wie
  gesetzestexte und verordnungen: darin stehen ebenfalls keine zitate oder alte ereignisse. es sind arbeitsanweisungen.
  konkretisierungen erfolgen in kommentierungen zu gesetzen und verordnungen.“ (A1210); seine Frage vom 16.12.2026 zu
  Herkunfts- und Datumsangaben (A1202).

## .claude/rules/release-texte.md

- Nur eigene Änderungen: seine Vorgabe vom 23.10.2026: „hier sind nur die eigenen änderungen aufzuführen“.
- `CHANGELOG.md` je Release: 7.5.8.16+wsh1 und 7.5.8.19+wsh1 gingen ohne ihre Einträge hinaus (A1063); Prüfung D10
  (A1080).

## .claude/skills

- `upstream-sync`: `main` selbst synchron halten: seine Vorgabe vom 19.09.2026 (C62); Abweisung eines Pushs auf `main`
  melden: A982, A1064. Inhaltliche Auswertung: seine Rüge vom 25.10.2026; jede Änderung ihr Loop: seine Frage vom 02.11.2026
  (A497); Vergleich mit dem Fork: seine Vorgabe vom 28.10.2026; Konzepte und Synergien: seine Präzisierung vom
  17.11.2026; fremde Rotationen: seine Rüge vom 30.10.2026 (Beispiel A462); Sync nach dem Auftrag: seine Vorgabe vom
  24.10.2026. „Stört nicht“ ist keine Bewertung, Übersetzungen eingeschlossen, und Durchsetzung über das Register: seine
  Rüge und sein Auftrag vom 23.12.2026: „Bei Änderungen im upstream geht es nicht darum, ob sie nicht stören
  (Spontanität), sondern ob sie besser sind, ob synergien genutzt werden können, ob sich durch deren Analyse das eigene
  Konzept verbessern könnte. Also reicht ein mechanischer Abgleich hier nie aus. Ähnlich auch bei den neuen Übersetzungen
  im upstream. […] Das wäre synergie!“ – „Das war aber früher schon Vorgabe! Wenn du die nicht beachtet hast, hast du alle
  vergangenen Änderungen im upstream neu zu bewerten. Im vollen Loop“ – „Und sorge dafür, dass es zukünftig eingehalten
  wird. Im vollen Loop prüfen, wie du das sicherstellen kannst“ (A1290). Muster der Auswertung: A371, A420; Klassenbehebung zentral: A433; Merge-Basis: A324; Referenzprüfung: A972.
- `upload-auswertung`: allgemeine Auswertung: seine Vorgabe vom 25.10.2026; Rolle statt Name: meine Ableitung (A364),
  sein Hinweis vom 17.11.2026; Prüfung vor und nach dem Log: seine Vorgabe vom 07.11.2026; FFLogs-Zugang eingetragen am
  07.11.2026. Muster: A418, A419, A456, A782, A792. Mitschnitte vor der Zählung nach Inhalt vereinzeln: meine Ableitung
  (A1485, 24.12.2026); die Liste führte zwei Mitschnitte mehrfach, und rund ein Dutzend Zählungen war zu hoch.
- `spielpatch`: Anlass seine Vorgabe vom 31.10.2026, Cast- und Wirkzeiten seine Präzisierung vom selben Tag; Muster
  A685 mit Widerruf C180.
