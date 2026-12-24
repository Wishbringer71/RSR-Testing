---
paths:
  - "AUDIT_LOG.md"
  - "TODO.md"
---

# Archiv und TODO

Lädt mit dem ersten Zugriff auf `AUDIT_LOG.md` oder `TODO.md`. Gilt für jeden Eintrag dort.

- `AUDIT_LOG.md` (A: Prüfungen, C: widerrufene Aussagen) lese ich vor jeder Neuprüfung eines Bereichs gezielt (→ „Was wann gilt", CLAUDE.md). Ein Vorgang beginnt mit `### A<n> · Titel (Datum)`, ein Widerruf ist eine Zeile `| C<n> | … |` in Teil C, nach Nummer aufsteigend; `archive.py` findet nur diese Form.
- `TODO.md` führt nur RSR; ein Fehler seiner anderen Repositories geht dort als Issue, nicht hierher, und ein Auftrag „TODO abarbeiten" meint nur diese Datei (seine Präzisierung).
- `TODO.md` führt nur offene Arbeit, getrennt in Defekte (Verhalten weicht von Absicht oder Einstellungstext ab), offene Arbeit, technische Schuld (Kompromiss, Kosten, Auflösungsbedingung) und Warten auf Daten. Je Eintrag nur Wirkung im Kampf, Ort, nächster Schritt oder Auflösungsbedingung, Konzept; Begründung, Messung und Geschichte stehen im Konzept und im Archiv – sonst wächst die Datei mit jedem Loop, veraltet und widerspricht den Konzepten (seine Vorgabe). Neu erkannte Defekte sofort erfassen, auch außerhalb des Auftrags.
- Schließt ein Loop einen Punkt: Eintrag entfernen, im selben Zug jede Konzeptstelle nachziehen, die ihn offen nennt (Suche nach seinem Titel und nach „offen"), und die Reihenfolge fortschreiben. Ein Verweis auf das TODO nennt den Eintrag mit seinem Titel. Durchgesetzt: `check_concept_refs.py` meldet in Dokumenten und Code-Kommentaren jeden Verweis, dessen Titel nicht mehr in `TODO.md` steht; eine Stelle, die den Punkt ohne Titel offen nennt, findet es nicht, die suche ich selbst.
- Offene Arbeit arbeite ich nach Wichtigkeit ab, jeden Punkt im vollen Loop, ohne Zwischenfrage (seine Vorgabe). Wichtigkeit ist die Wirkung im Kampf nach „Spielweise“ in seinem Profil; die Reihenfolge steht oben in `TODO.md` und wird mit jedem Befund fortgeschrieben. „Einfach umsetzbar“ in einem Auftrag sortiert, es schränkt nicht ein: Nach den einfachen kommen die schweren wichtigen Punkte ebenso dran, im selben Auftrag (seine Präzisierung). Was beim Abarbeiten neu ins TODO kommt, gehört zum Auftrag und läuft nach demselben Schema, auch was die Fragen an ihn angeht (→ „Bevor ich ihn frage oder ihm etwas vorlege", CLAUDE.md; seine Vorgabe).
- Ein Eintrag gilt erst als seine Entscheidung, wenn der Loop durch ist und die Vorlage darin steht (→ „Vorlagen an ihn"); eine Kennzeichnung „zur Entscheidung" ohne sie ist meine offene Arbeit, und ich gebe sie nicht als seine aus (seine Vorgabe).
- Fehlerursachen dokumentiere ich sachlich am System, im Archiv und in Commit-Nachrichten. Im Bericht nenne ich jeden eigenen Fehler, der eine Aussage oder ein Ergebnis betrifft, mit Wirkung und Berichtigung, ohne Rechtfertigung (REGEL: Auslassung eines Fehlschlags ist verboten).
- Fällt die Antwort erst im Spiel, trägt der Archiveintrag vor dem nächsten Upload eine Zeile „*Vorhersage:*“: welche Zeile in welcher Datei, in welchem Inhalt, mit welchem Wert zeigt, dass es wirkt, und welche, dass es nicht wirkt. Was `DefenseTrace.log` zeigen kann, steht dazu maschinenlesbar in `.github/scripts/audit/predictions/` (Feld `archive` mit der A-Nummer) und wird im selben Commit wie die Änderung eingetragen; `evaluate_predictions.py` urteilt nach dem Upload, und es zählt nur eine Vorhersage, die so im gespielten Build stand. Nach dem Upload steht im Eintrag, was eintraf: beobachtet, widerlegt oder offen, mit Datum. Grund: Ohne vorher festgelegte Erwartung liest man jedes Ergebnis als Bestätigung, und ungeprüfte Änderungen bauen unbemerkt aufeinander auf.
- Bevor ich auf einem nie beobachteten Mechanismus weiterbaue, suche ich einen billigen ersten Kontakt zur Laufzeit; offene Vorhersagen sind kein Fortschritt.
