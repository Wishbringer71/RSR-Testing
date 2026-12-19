---
name: upstream-sync
description: Upstream-Sync des Forks - upstream/main messen, in main und den Arbeits-Branch mergen, Fork-Version nachziehen, inhaltlich auswerten. Vor jeder Codeänderung und am Ende jedes Auftrags.
---

# Upstream-Sync

Anlass: vor jeder Codeänderung, am Ende jedes Auftrags, und wenn `check_sync_state.py` ausstehende Commits meldet.

## Regeln

- Upstream-Sync ist Vorbedingung jeder Codeänderung: null ausstehende Commits gegen `upstream/main`. Prüfen, ob Upstream den Defekt schon behoben hat.
- `main` halte ich selbst synchron: `upstream/main` in `main` mergen und pushen, ohne Freigabe und ohne auf einen PR-Merge zu warten (seine Vorgabe). Weist die Sitzung einen Push auf `main` ab oder hält ihn das Pre-Push-Gate an, sage ich es ihm im selben Zug; das hebt die Vorgabe nicht auf.
- `upstream` ist read-only.
- Einen Sync werte ich aus, statt ihn nur einzupflegen: je fremder Änderung an einem Fork-Abschnitt — was ändert sie im Kampf, wie greift sie in die eigenen Änderungen, was wird daraus (trägt sie eine Regel, schärft sie einen Vertrag, beantwortet sie eine offene Frage)? Inhaltlich, nicht formal (seine Vorgabe): Upstream-Code und eigene Patches gemeinsam auf Doppelungen, Widersprüche, ungenutzte Synergien und kompaktere Lösungen prüfen, nicht nur auf Konflikte und Kompilierbarkeit. Jede einzelne Änderung – jede Option, jede neue Bedingung, jede verschobene Stelle – bekommt ihren Loop, ab Werk und eingeschaltet, nicht nur die auffälligste. Eine Zeile an einem anderen Durchlauf oder an anderer Stelle der Reihenfolge ändert das Verhalten, auch bei gleicher Bedingung.
- Jede Upstream-Lösung vergleiche ich mit der des Forks und mit dem Konzept dazu, auch ohne Konflikt, und prüfe im Loop, ob sie das eigene Konzept verbessert (seine Vorgabe). Je Änderung lese ich zuerst die zugehörigen Konzepte, bestimme, was Upstream damit erreichen will, und prüfe im kritischen vollen Loop, welche Synergien sich mit den Regeln des Forks ergeben – auch bei einem Konflikt, den ich nur auflöse (seine Präzisierung). Löst Upstream eine Lage besser, übernehme ich das und schreibe das Konzept fort; behebt Upstream einen Einzelfall, behebe ich die Klasse an der zentralen Stelle.
- Das gilt auch für eine Änderung, die nur eine fremde Rotation trifft: Ich vergleiche sie mit der Rotation desselben Jobs, die der Fork pflegt, mit The Balance zum Job und, wo seine Mitschnitte den Job enthalten, mit dem Spielgeschehen darin (seine Vorgabe). Grund: Eine fremde Rotation ändert der Fork nicht, aber ihr Fund gilt oft für seine.
- Hat der Fork dasselbe schon gelöst, entscheidet nicht die Herkunft, sondern (seine Vorgabe): welche Umsetzung logischer, strukturierter und objektorientierter ist; welche bei gleicher Qualität weniger Logistik braucht – dazu zählt jede Zeile, die künftig gegen Upstream gemergt werden muss – und besser ins Gesamtkonzept passt; welche für den weiteren Ausbau zukunftssicherer ist. Hat jede Vor- und Nachteile, suche ich eine bessere, die die Nachteile beseitigt und nur die Vorteile nutzt; eine Mischform ist die letzte Möglichkeit. Geprüft im vollständigen Loop, dann umgesetzt. Dazu gehören die Wechselwirkungen (seine Vorgabe): je Stelle alle Leser, Aufrufer und Regeln, die auf denselben Daten, Zeitpunkten oder Zwischenspeichern aufsetzen, und was der Wechsel der Umsetzung bei ihnen ändert.
- Nach dem Abarbeiten eines Auftrags synchronisiere ich erneut und prüfe die neuen Upstream-Änderungen im kritischen Loop auf Probleme mit eigenem Code und Konzepten (seine Vorgabe). Grund: Während der Arbeit kommt Upstream weiter, und erst der Sync danach zeigt, ob das Gebaute noch trägt.

## Ablauf

1. Messen: `python3 .github/scripts/audit/check_sync_state.py`; die neuen Commits mit `git log HEAD..upstream/main` und `git diff --stat HEAD...upstream/main`, den Inhalt am Diff.
2. Eigene Änderungen an denselben Dateien: `git log upstream/main..HEAD -- <Dateien>`; Konflikte vorab mit `git merge-tree --write-tree <Branch> upstream/main`.
3. `main`: `upstream/main` mergen, Nachricht „Merge upstream <Version> (<sha>): <Inhalt>" mit den Zuschreibungszeilen; kompilieren (`.github/scripts/cloud_build.sh` holt .NET und Dalamud, wo sie fehlen; fehlt es in `main`, weil es erst im Arbeits-Branch liegt, mit `git show <Branch>:<Pfad>` an seinen Platz holen und danach entfernen), `run_ci_checks.py`. Meldet `check_fork_version.py --require-tags` eine neue Upstream-Version, die drei Versionsangaben in `Directory.Build.props` nachziehen, eigener Commit „Fork version on upstream <Version>"; dann `main` pushen.
4. Arbeits-Branch: `origin/main` hineinmergen, kompilieren, alle Prüfungen erneut vor dem Push – die Merge-Basis wechselt; pushen.
5. Ändert der Sync ECommons, RebornMaterial oder die Dalamud-Version: Referenzen prüfen. ECommons und RebornMaterial kommen fertig gebaut gegen ein älteres Dalamud; fehlt einer ihrer Member im aktuellen Dalamud, fällt RSR erst im Spiel aus (`MissingMethodException`), sobald der Pfad läuft. Werkzeug: `.github/tools/refscan/run.sh` nach `cloud_build.sh` (das die aktuelle Dalamud-Verteilung holt): erst sein Selbsttest, dann ECommons, RebornMaterial und RotationSolver aus `bin/Release` gegen die Dalamud-Bibliotheken; jede Zeile „MISSING“ ist ein Befund (Konzept 24, „Referenzen fertig gebauter Bibliotheken gegen Dalamud“).
6. Auswerten nach den Regeln oben, im Archiv festhalten (Muster: Kommentierung, `docs/method/03-regel-kommentar.md`); den PR-Text an der betroffenen Stelle ergänzen.
7. Release-Text und Branch-Name folgen dem letzten Fork-Release, nicht der Upstream-Version.
