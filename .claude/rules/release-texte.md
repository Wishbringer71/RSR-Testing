---
paths:
  - "docs/fork-changes-*.md"
  - "CHANGELOG.md"
---

# Release-Texte

Lädt mit dem ersten Zugriff auf einen Release-Text oder `CHANGELOG.md`.

- Englisch; sie beschreiben, was der Fork seit dem letzten Release selbst geändert hat — nicht den Bestand und nicht die Änderungen von Upstream (seine Vorgabe, 23.10.2026: „hier sind nur die eigenen änderungen aufzuführen").
- `docs/fork-changes-since-last-release.md` mit dem Ausgangs-Release im Titel; nach Veröffentlichung übernimmt `docs/fork-changes-in-play.md` den Text (`check_release_note.py`).
- Keine Rechenschaft über eigene Fehler darin.
- Vor jedem Release bekommt `CHANGELOG.md` einen Abschnitt mit jeder Fork-Änderung an der Paketoberfläche seit dem
  letzten Release: öffentliche und geschützte Member öffentlicher Typen, neu, geändert oder entfernt, und Verhalten der
  Basisklassen, das eine abgeleitete Rotation erbt; ohne solche Änderung keinen. Gemessen am Diff der Deklarationen
  gegen den Commit des letzten Releases, je Fundstelle Herkunft (Fork oder Upstream) und Sichtbarkeit des Typs. Grund:
  7.5.8.16+wsh1 und 7.5.8.19+wsh1 gingen ohne ihre Einträge hinaus (A1063). Durchgesetzt: `check_changelog_surface.py`
  im Pre-Push-Gate verlangt den Namen jeder solchen Deklaration oberhalb des Abschnitts des letzten Releases (Konzept 20,
  D10, A1080); geerbtes Verhalten ohne geänderte Deklaration und ob der Eintrag stimmt, prüft es nicht.
- Die Längengrenze ist die des tatsächlichen Wegs (Release-API über `body_path`).
