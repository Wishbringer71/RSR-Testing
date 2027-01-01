---
name: upload-auswertung
description: Auswertung seiner Uploads - DefenseTrace.log, gelernte Tabellen (JSON), ACT-Mitschnitte (Network_*.log). Erst seine Frage, dann alle übrigen Kämpfe, Zeilenarten und Dateien.
---

# Upload-Auswertung

Anlass: Er lädt Dateien hoch, mit oder ohne Frage dazu.

## Regeln

- Er zeichnet seine Kämpfe mit ACT auf (seine Angabe); FFLogs-Reports sind also möglich. Zugang zur FFLogs-API (v2,
  Token über `https://www.fflogs.com/oauth/token`, Client-Credentials): die Umgebungsvariablen `FFLogsClientID` und
  `FFLogsClientSecret` seiner Umgebung. Werte und Token nie ausgeben, nie in eine Datei des
  Repositorys.
- Was er hochlädt – `DefenseTrace.log`, die gelernten Dateien, ACT-Mitschnitte –, werte ich jedes Mal auch allgemein aus,
  wenn er eine bestimmte Frage dazu stellt (seine Vorgabe): erst seine Frage, dann alle übrigen Kämpfe,
  Zeilenarten und Dateien. Grund: Eine Frage zu einem Boss lässt den Rest des Abends ungeprüft.
- Namen anderer Spielfiguren aus seinen Dateien schreibe ich in keine Datei des Repositorys, sondern ihre Rolle („der
  andere Tank“): Sie sagt im Kampf, was der Name nicht sagt (meine Ableitung). Es sind Namen von Spielfiguren,
  keine realen Namen; eine nachträgliche Prüfung oder ein Umschreiben der Versionsgeschichte ist dafür nicht nötig
  (sein Hinweis).
- Eine Frage oder Meldung, deren Log er nachreichen will, prüfe ich sofort im vollen Loop, nicht erst mit dem Log, und
  wenn das Log da ist, prüfe ich das Ergebnis daran erneut (seine Vorgabe). Grund: Ohne Log ruht sonst die Arbeit, und ohne zweite Prüfung bleibt
  ungesehen, was nur das Log zeigt.

## Ablauf

1. Ablage: `/root/.claude/uploads/<Sitzung>/`. Archive in einen eigenen leeren Ordner im Notizordner entpacken; Python, das sie liest, mit `-I`. Große Dateien gezielt lesen (`grep`, `awk`, Ausschnitte), nie ganz.
2. `DefenseTrace.log`: Sitzungen an „==== … trace started" trennen; die Kopfzeile nennt den Build-Commit, gegen den jede Aussage gilt. Zeilenarten je Sitzung zählen (Zeit abschneiden, Zahlen entfernen, `sort | uniq -c`). Kopf ohne Zeilen und ohne „trace ended": Schreibfehler oder Absturz, unterscheidbar an „trace reopened".
3. ACT-Mitschnitt (`Network_*.log`, Felder mit `|`, Zeit lokal mit Versatz; Werkzeugquelle: cactbot LogGuide): 01 Gebiet, 02 Spieler (Id, Name), 03 Kämpfer, 11 Gruppe, 12 Spielerwerte (Feld 3: Job-Id), 20 Wirkbeginn, 21/22 Aktion (22: mehrere Ziele; Feld 3/4 Quelle, 5/6 Aktion, 7/8 Ziel, 10 Wert, 25/26 HP des Ziels davor), 25 Tod (Ziel, dann Quelle), 26/30 Status an/ab (Feld 4 Name, 7 Quelle, 9 Ziel), 260 Kampfstatus, 273/274 ActorControl (Art hexadezimal; neuere Aufzeichnungen melden auch eine gelungene Unterbrechung als 5F2 mit der Aktion und einen Rückstoß der eigenen Figur als E1), 251/253 Prozess und Plugin. Die Aktionen des Spielers über seine Id aus Zeile 02.
   Messe ich über mehrere Mitschnitte, enthält die Liste jeden Inhalt einmal: vor der ersten Zählung `sha256sum` über alle Dateien, dazu erste und letzte Zeitmarke auf Überlappung (meine Ableitung: Derselbe Mitschnitt kommt in mehreren Archiven und zählt sonst mehrfach); die Zahl der Mitschnitte in einer Aussage ist die der verschiedenen Inhalte.
4. Gespeicherte Tabellen: jede hochgeladene JSON-Datei, deren Name in `OtherConfiguration.cs` als `LearnedFile` (gelernt) oder `LocalFile` (beobachtet) eingetragen ist – die Liste dort ist vollständig, eine Aufzählung hier veraltet mit jeder neuen Tabelle: neue und geänderte Einträge gegen die vorige Fassung, Plausibilität am Mitschnitt. Eine Tabelle mit `revision:` trägt ihre Schichten in `<Name>.rev.json`: Spielversion der laufenden Schicht gegen die Kopfzeile des `DefenseTrace.log`, Zählungen, Quarantäne.
5. Offene Vorhersagen gegen den Upload prüfen, ohne sie vorher umzuschreiben: zuerst `python3 .github/scripts/audit/evaluate_predictions.py <DefenseTrace.log>` (PASS, FAIL, OPEN, UNBOUND je Vorhersage), dann die übrigen (`archive.py find Vorhersage`) von Hand; je Eintrag beobachtet, widerlegt oder offen (Inhalt nicht gespielt), mit Datum im Eintrag.
6. Jeden Befund als Wirkung im Kampf am Mitschnitt belegen; Defekte im Loop beheben, offene Punkte ins TODO, Auswertung ins Archiv (Muster: Kommentierung, `docs/method/03-regel-kommentar.md`).
