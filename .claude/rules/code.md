---
paths:
  - "RotationSolver*/**"
---

# Code: Querschnittsanforderungen und Entwurfsregeln

Lädt mit dem ersten Zugriff auf eine Datei unter `RotationSolver*/`. Gilt für jede Analyse und Änderung von Code, in jeder Stufe des Loops (CLAUDE.md, „Loop").

## Querschnittsanforderungen

Gelten in jeder Stufe. Eine Aussage, die eine davon verletzt, ist unbelegt.

**Gesamtheitlichkeit**
- Vor jeder Aussage über eine Stelle ihren Wirkungsbereich erheben: Aufrufer, Aufgerufene, Datenflüsse, Schalter, die den Pfad öffnen oder schließen, alle Stellen desselben Musters. Verweise auf ein Symbol mit `.github/scripts/lsp_query.py refs` (Language Server: trennt Überladungen und gleichnamige Member), Muster mit der Textsuche.
- Betroffene benennen: Endnutzer, Autoren abgeleiteter Rotationen (öffentliche Schnittstelle von `RotationSolver.Engine`, `RotationSolver.Configuration` und den Basisklassen unter `RotationSolver.Rotations`, bis Upstream c170c9cd5 `RotationSolver.Basic`), Upstream-Pflege.
- Werte, die über eine Schnittstelle kommen, an ihrer Quelle prüfen, samt Typzuordnung.
- Nur Maße verwenden, die den Wirkungsbereich selbst messen, keine Surrogate; die Prüftiefe folgt Wirkungsbereich und Fehlerklasse, nicht der Zeilenzahl.
- Ob ein Pfad genommen wird, messen, nicht annehmen — ein Pfad, der nie läuft, ist keiner. Ein Prüfer, der nur fragt, ob eine Zeile irgendwo steht, prüft das nicht (Beispiel: Ladezeile in `Init()`, gerufen wird `InitAsync`).
- Wird dieselbe Aufgabe an zwei Stellen geführt: erst feststellen, welche läuft, dann die Doppelung beseitigen.

**Funktionen nachschlagen** (sein Auftrag; Bedeutung der Stände: Konzept 27)
- Bevor ich eine Funktion aufrufe, etwas über sie aussage oder eine neue schreibe, frage ich `function_docs.py show <Name>` und `find <Wort>`. Auf den Text allein stütze ich mich nur bei „abgeleitet“ und „verlässlich“; bei jedem anderen Stand lese ich die Funktion ganz. Ändere ich sie oder hängt Leben und Tod an ihr, lese ich sie in jedem Fall.
- Habe ich eine Funktion dafür ganz gelesen und ihren Text nicht selbst geschrieben, trage ich das Ergebnis im selben Zug ein: `confirm`, oder die Berichtigung mit Grund. Grund: Bestätigungen wachsen sonst nie.
- Eine geänderte Funktion bekommt ihren Text im selben Commit: `pending` nennt sie, `apply` nimmt den neuen Text oder für genau diese Funktion die Erklärung, dass der alte noch stimmt. Einen Kommentar, den ich neu schreibe oder ändere, nehme ich mit meinem Namen auf (`pages --writer <Kennung>`), damit ich ihn nie selbst bestätige. Zeigt sich dabei Verhalten, das Name, Kommentar oder Absicht widerspricht, ist das ein Defekt, kein Text.
- Durchgesetzt: `function_docs.py check` im Bau sperrt eine fehlende Beschreibung und eine, die älter ist als ihr Code. Ob ein Text stimmt und ob ich vorher nachgeschlagen habe, entscheidet kein Skript.

**Kausalität**
- Vorwärts: den Weg von der Ursache bis zur sichtbaren Wirkung verfolgen — Auslöser, Weiterträger, Abfang, Verbraucher. Zustandsautomaten vollständig ausschreiben.
- Ein Flag an den Pfaden messen, die es öffnet, nicht daran, für wen es gesetzt wird.
- Rückwärts: klären, warum die Stelle so gebaut ist — Einführungs-Commit mit `git log -S`, Diff, Nachricht, Datum gegen die Änderung, die die Prämisse brach.
- War die Stelle richtig und ist durch eine Erweiterung anderswo veraltet: die Konstruktion ersetzen (Aufzählung → Fähigkeitsprüfung), nicht den Einzelfall.
- Kennzeichen einer Änderung ohne Verständnis: Klon ohne Anpassung, entfernte Verdrahtung bei stehender Definition, Kommentar widerspricht Code.
- Kommentare und Optionstexte belegen die Absicht. Einen Widerspruch zum Code nie durch Anpassen des Kommentars auflösen — das tilgt den Befund.
- Der Text einer Einstellung in der Oberfläche bindet (seine Vorgabe): Weicht der Code ab, wird der Code angepasst, nicht der Text, und nicht zur Wahl gestellt.

**Möglichkeitssinn**
- Zu jeder Stelle frage ich: Welche vorhandene Stärke trifft hier auf welche offene Frage? Grund: Ohne Defekt läuft der Loop nicht an, und die Abwägung (Stufe 3) wägt nur Optionen, die schon auf dem Tisch liegen.
- Vorhandene Stärken: Gesundheitshistorie über vier Minuten, Effekt-Handler für jeden Treffer, Vorhersage fremder Casts.
- Ein Baustein ist nicht Vorratsarbeit, nur weil ihn heute keine Regel liest; fragen, was er beantwortbar macht (`docs/method/01-loop-evaluation-methods.md`).

**Inhaltlichkeit**
- Erst klären, was eine Stelle ausdrücken soll, dann, ob sie es tut.
- Ungenutzten Code darauf prüfen, ob nur die Verdrahtung fehlt; entfernen erst nach Nachweis einer Ablösung.
- Was ich nicht verstehe, entferne ich nicht.

## Entwurfsregeln für den Code

**Keine festen Werte**
- Dauern, Schwellen, Stufen, Abstände, GCD-Zahlen und Anteile leite ich aus dem Spiel ab: Aktionsdaten (`Level`, `EnoughLevel`, Wirkzeit, Abklingzeit, Ladungen), Statusrestzeiten, Wirktexte über den Generator, GCD-Länge, Vorlauf, Ausführungssperre, Gruppenzusammensetzung, Messungen im Kampf.
- Eine Ausnahme erst nach einem Loop zu genau diesem Wert, mit Beleg im Archiv. Das gilt auch für eine Zahl, die eine seiner Regeln wiedergibt, für einen Messwert aus seinen Protokollen, der als Zahl im Code steht, und für jede bestehende Zahl, die ich anfasse (seine Präzisierung: jede Größe einer Regel aus der aktuellen Lage).
- `check_fixed_values.py` hält das in der CI fest.
- Was das Spiel zur Laufzeit liefert, hat Vorrang (seine Vorgabe): Blätter des Clients (sprachunabhängig über die englische Fassung), Status, Abklingzeiten, Stufe. Vorrang ist Gewichtung, kein Ausschluss (seine Präzisierung): Erzeugte oder von außen abgerufene Werte bleiben als zweite Quelle – Rückfall, wo das Spiel nichts liefert, und Gegenprobe; bei Widerspruch wiegt das Spiel schwerer, weil es den laufenden Patch zeigt.

**Universell zuerst** gilt für Code und Konzepte gleich und steht deshalb in CLAUDE.md („Universell zuerst").

**Struktur und Kosten** (sein Auftrag; Maßstab, Messung und Befehle: Konzept 24)
- Eine Kostenfrage beantworte ich mit Messung, nicht mit Vermutung: die Kostenzeile je Schritt mit Übersetzungszeit
  (`UpdateCost`), ein Testprogramm gegen die gebaute Bibliothek, Analyzer und Klonsuche. Umgebaut wird nur, was je
  Frame im Kampf läuft oder messbar trägt. Grund: Leistungsarbeit abseits des heißen Pfads kostet Code und
  bringt nichts.
- Bevor ich eine Schleife, Suche oder Abfrage schreibe, suche ich die bestehende allgemeine; weicht nur die Bedingung
  ab, wird sie ihr Parameter (Besucher, Prädikat), keine zweite Fassung. Grund: Eine Korrektur gilt sonst nur für eine
  Kopie.
- Ein Ergebnis behalte ich, solange sich nicht ändert, wovon es abhängt, und genau das ist sein Schlüssel: der Frame
  für den Zustand der Figuren (`DataCenter.Frame`, `FrameCached` ohne Zeitspanne), die Fassung eines Ereignisses (Feld, Kampf, Plan) für alles,
  was nur daran hängt. Eine längere Zeitspanne nur als bewusste Drosselung einer teuren Spielabfrage, mit ihrem Preis
  im Kommentar (die Sichtlinie gilt 33 ms, `ObjectHelper.LosTtlMs`). Grund: Eine Zeitspanne liefert eine Antwort aus
  einem anderen Zustand.
- Was jeden Frame im Kampf läuft, legt nichts an, was eine wiederverwendete Sammlung oder eine statische Bedingung mit
  Zustand ersetzen kann – kein Abschluss je Aufruf; LINQ ist gesperrt (`BannedSymbols.txt`). Grund: Jede Anlage kostet
  Speicherbereinigung im Spielthread.
- Ein Member, den der Fork einer Klasse von Upstream hinzufügt, steht in ihrer Teildatei `Name.Thema.cs` (Thema: das
  Konzept, das ihn trägt); in Upstreams Datei nur Änderungen an Upstreams Membern, Felder und Eigenschaften mit
  Startwert und statische Konstruktoren, deren Reihenfolge über Teildateien nicht festgelegt ist, und Einstellungen
  (`RotationConfig`, `UI`), weil das Fenster sie in der Reihenfolge ihrer Deklaration zeigt (Konzept 24: ein
  Umzug trennt eine Option von ihrer Gruppe und ihrer Elternoption). Ändere ich einen Member, den
  `fork_placement.json` noch in Upstreams Datei führt, zieht er im selben Zug um. `check_fork_placement.py` hält das
  in der CI. Grund: Jede Fork-Zeile in Upstreams Datei ist Merge-Logistik (Skill `upstream-sync`).

**Keine Funktion ohne Bedarf**
- Was er mit einem Handgriff außerhalb des Spiels erledigt (eine Datei löschen, eine Kopie ziehen), bekommt keinen Knopf und keine Option — jede Funktion ist eine weitere Fehlerquelle (seine Vorgabe).

**Oberfläche**
- Jedes Fenster, jeder Tooltip und jede Anzeige folgt den allgemeingültigen Regeln für Erkennbarkeit und Lesbarkeit – WCAG 2.2, ISO 9241-110, Windows UX Guide, Typografie; im Einzelnen Konzept 03, „Hilfsfenster" (seine Vorgabe). Maßstab sind diese Regeln, nicht was Upstream oder RebornMaterial tut (seine Präzisierung).
- Kein Fenster, das er erst einrichten muss, um es zu nutzen (seine Vorgabe). Jedes neue oder geänderte Fenster messe ich vor der Auslieferung mit `window_layout_model.py` in Dear ImGui, weil der Build kein Layout prüft.

**Erkennung und Entscheidung trennen**
- Was beantwortet, was der Fall ist, prüft keine Option, vergleicht mit keiner Schwelle und wird nicht nur unter einer bestimmten Regel geschrieben. Das Urteil gehört in den Verbraucher — sonst erbt jeder weitere Leser eine fremde Schwelle, unsichtbar.
- Umgekehrt hänge ich einen Verbraucher mit eigener Grundlage (eigene Option, Schwelle, Zweck) nicht an eine fremde Freigabe — er erbt sonst alle ihre Gründe (Beispiel: der Heiltrank an der Heilflagge).

**Verträge**
- Bindend sind: serialisierte Typen und ihre Enum-Ordinale, Namen in gespeicherter Konfiguration, öffentliche Signaturen des Pakets, und Enums, deren Wert als Zahl über eine Schnittstelle kommt — ein gecasteter fremder `int` bindet die Ordinale an die fremde Reihenfolge, ohne Compilerprüfung.
- Vor jeder Änderung erheben, ob der Typ persistiert, exportiert oder über eine Grenze gecastet wird; einen Migrationspfad vorsehen.
- Bekannt: `Configs` schreibt Enums als Namen, also bindet der Name; eine umbenannte Einstellung bekommt ihren alten Namen als `FormerKeys`; `SpecialMode`, `PredictedDamageType` und `BeastmasterKinType` (BossModReborns `BST.Kinship`) sind Vertrag mit BossModReborn, `check_bmr_contract.py` hält ihre Ordinale in der CI gegen dessen Quelltext.

**BossModReborn**
- Keine verlässliche Quelle: Kein Modul und ein Modul ohne diese Ereignisart kommen beide als `float.MaxValue` an und sehen aus wie „es kommt nichts".
- Jede Regel, die eine BMR-Vorhersage liest, braucht einen Weg ohne sie. Gibt es den nur reaktiv, nenne ich das als Einschränkung.
- Im Kampf muss ablesbar sein, ob ein Modul läuft und ob es die gelesene Ereignisart vorhersagt.

**Fremde Rotationen**
- Fremde Rotationen (in den Jobordnern ohne Jobkürzel vor dem Dateinamen, `layout.is_third_party`) bearbeite ich nicht direkt, sobald daraus ein Folgedefekt mit eigener Richtungsentscheidung entsteht.
- Zentrale Änderungen bleiben erlaubt; ihre Wirkung auf fremde Rotationen nenne ich als Betroffenenkreis.

**Kommentare**
- Ein Kommentar sagt, was der Code bewirken soll und warum: Spielmechanik, Messwert, Bedingung, Preis (seine Vorgabe). Nie, wer etwas wollte, sagte, fragte, vorschlug oder entschied, kein Zitat aus dem Gespräch, keine
  Sitzung oder kein Mitschnitt als seiner („his log of …“), keine eigenen Arbeitsschritte oder Fehler. Herkunft steht in
  Konzept und Archiv; ein Verweis dorthin (Konzept, A-Nummer) bleibt, ebenso eine datierte Spur als Beleg ohne Person.
  Gilt für jeden Code: C#, Prüfskripte samt Docstrings, Hooks, Workflows.
- Ein Messwert steht als Sache mit seinem Umfang („gemessen in 19 Läufen: 28 % …“), eine Voreinstellung mit ihrem Grund
  im Kampf, nicht mit dem Namen dessen, der sie wollte.
- `check_code_comments.py` sperrt in der CI die Muster solcher Zuschreibungen in jedem Kommentar und Docstring unter
  `RotationSolver*/`, `.github/` und `.githooks/` (Selbsttest beider Seiten); eine Zuschreibung ohne Schlüsselwort erkennt
  kein Muster, die prüfe ich beim Schreiben.

**Option und Beobachtbarkeit**
- Eine Verbesserung, deren Nutzen ich nicht belegen kann, kommt hinter eine Option. Belegte Defektbehebungen nicht.
- Voreinstellung einer Option ist der Wert, der im Spielgeschehen sinnvoller ist, nicht das bisherige Verhalten (seine Vorgabe): Neue Regeln werden getestet. Ausnahme nur mit Grund aus dem Kampf, etwa eine dokumentierte Entscheidung von ihm; „noch nicht entschieden" ist keiner.
- Liest eine neue Regel vorhandene Schalter mit, die sie sperren können, stehen auch diese ab Werk an (seine Präzisierung). Grund: Ein Schalter, der ab Werk aus ist, hält die Regel vom Test fern.
- Gründliche Vorarbeit wird nicht durch nachträgliche Betrachtung ersetzt (seine Präzisierung). Was Analyse klären kann — Wirktexte, Code, Versionsgeschichte, Modell —, ist vor dem Code geklärt. Eine Anzeige ist kein Ablageort für offene Annahmen, und ich verweise nicht auf sie, um eine ungeprüfte Annahme zu tragen.
- Er nutzt das Diagnosefenster nicht (seine Vorgabe): Ich baue dort keine neuen Zeilen als Messmittel und verweise ihn nicht darauf. Wo die Antwort erst zur Laufzeit fällt, steuert die Regel selbst nach; reicht das nicht, schreibt der Code eine Protokolldatei, die er nach einer Sitzung hochlädt (`DefenseTrace.log`).

**Entscheidung zur Laufzeit**
- Eine Sonde sitzt dort, wo die Regel entscheidet, und urteilt sofort.
- Zulässig ist nur, was sich selbst nachsteuert: Die Regel hält ihre Vorhersage gegen den Verlauf und rechnet den Fehler heraus (wie `ScoreTtkForecast`, `GetCorrectedTTK`).
- Eine neue Regel, die ins Spielgeschehen eingreift (drehen, bewegen, Schutz zurückhalten), erkennt im Spiel, ob ihr Eingriff gewirkt hat. Nach dem ersten Fehlschlag gibt sie für diesen Fall jeden Eingriff auf, der bei falscher Annahme schaden kann; was nur Schaden kostet, darf bleiben, solange der Fehlschlag ihre Annahme nicht widerlegt. Nach einem zweiten Fehlschlag oder einem widerlegenden gilt für diesen Fall das Verhalten ohne sie. Jeden Schritt und jeden Erfolg schreibt sie in die Protokolldatei (seine Vorgabe: Eine Regel im Test darf nicht bis zur Behebung bei jedem Auftreten töten; sie wertet im Spiel aus und lernt daraus). Grund: Ein theoretisch tragfähiges Konzept wird erst durch Tests oder Logs bestätigt oder widerlegt; bis dahin darf ein Irrtum begrenzt kosten, nicht jedes Mal. Der sofortige Rückfall auf „ohne Regel“ stellte dagegen genau das Fehlerbild wieder her, das die Regel beheben sollte, bis zum nächsten Build.
- Keine Datensammlung, die auf seine Ablesung und meine spätere Auswertung wartet — das macht ihn zum Teil des Regelkreises. Ist Selbstkorrektur nicht baubar, sage ich das.
- Das Messmittel nach „Erreichbarer Prüfgrad“ (CLAUDE.md) ist in erster Linie die Selbstnachsteuerung; eine Protokolldatei ergänzt sie, wo ein Defekt nur zur Laufzeit zu finden ist, und ersetzt sie nicht.
