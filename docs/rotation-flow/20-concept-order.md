# 20 · Ordnung der Konzepte

**Leitfrage:** Wo steht eine Regel, damit jeder, der sie für seinen Job, seine Rolle oder seinen Inhalt sucht, sie
findet – und sie nur einmal steht und mit dem Code übereinstimmt?

Sein Auftrag (05.11.2026): „generelle prüfung aller konzepte, ob eine neuorganisation nicht sinnvoll wäre: allgemein für
alle, dann nach gruppierungen heiler, tank, melee (drei sorten = monk+samurai, schnitter+dragoon, ninja+viper),
fernkämpfer, magier. dann weiter unterteilt auf jede einzelne klasse und auch die sonderklassen wie bluemage und
beastmaster. parallele konzepte für dungeons, endgegner, savage, occult crescent. immer da, wo bedarf besteht und mit
querverweisen zu den anderen betroffenen konzepten." Dazu zwei Vorgaben, die die Ordnung schon festlegen:
„Universell zuerst" (26.09.2026, für die Konzepte sein Hinweis vom 05.11.2026, CLAUDE.md) – eine Regel steht auf der
höchsten Stufe, auf der sie für alle Mitglieder gleich gilt, eine leere Stufe wird begründet – und die Regel, dass ein
Gegenstand in das bestehende Konzept gehört, das ihn trägt, ein neues Dokument nur entsteht, wenn keines ihn trägt,
und Länge kein Grund ist (seine Vorgabe, 01.10.2026, `.claude/rules/konzepte.md`, „Konzepte“).

## Die Ordnung

Zwei Achsen, und jede Regel steht an genau einer Stelle:

- **Ebene, für wen sie gilt** – die Stufen seiner Vorgabe:
  - *alle Jobs:* `03-universal.md`, dazu die Querschnittskonzepte der Kampfantwort (`07` Heilziel und Heilmittel, `08`
    Antwort auf einen Treffer, `09` Schutz des Tanks, `11` Wiederbelebung, `13` Größe, Reichweite und Anzeige einer
    Fläche, gelernte Tabellen über Spielversionen). Sie sind nach ihrer Frage gebaut, nicht nach der Rolle, weil eine
    Antwort auf einen Treffer Heiler, Tank und Damage Dealer in einer Kette verbindet; nach Rollen geteilt stünde
    dieselbe Kette in drei Dateien.
  - *Rolle:* `02-groups.md` – Heiler, Tanks, Damage Dealer als Gesamtheit, darunter Nahkämpfer, physische Fernkämpfer,
    Magier.
  - *Nahkampf-Paare* (Mönch und Samurai, Dragoon und Schnitter, Ninja und Viper): Die Stufe bleibt leer. Keine Regel
    gilt heute für genau eines dieser Paare; die Unterschiede in `02` laufen quer zu ihnen (den Sprung zum Ziel im
    Countdown haben Mönch, Dragoon und Viper, `EmergencyAbility` fehlt Schnitter und Samurai, ein eigenes
    Unterbrechungstor haben Schnitter und Viper; gemessen am Code, 16.11.2026). Entsteht eine solche Regel, bekommt `02`
    den Abschnitt des Paars.
  - *Job:* `01-jobs.md`, je Job ein Abschnitt, die begrenzten Jobs eingeschlossen; Sonderjobs mit eigenem Regelwerk
    (Beastmaster, Blaumagier) bleiben dort. Was ein einzelner Job mit einer allgemeinen Regel tut, steht beim Job und
    verweist auf sie.
- **Inhalt, wo sie gilt** – parallel zu den Ebenen: Eine Regel, die nur in einem Inhalt greift, steht im Konzept dieses
  Inhalts, wenn der Inhalt ein eigenes Regelwerk trägt; sonst an ihrer Ebene, und der Index führt sie unter dem Inhalt.
  - *Eigenes Konzept:* das Crucible (`21-crucible.md`, nur Beastmaster), das Masked Carnivale (`22-masked-carnivale.md`,
    nur Blaumagier), die Tiefen Gewölbe (`23-deep-dungeons.md`, alle Jobs), PvP (`25-pvp.md`, alle Jobs mit PvP: eigene
    Aktionen je Job, eigene Zustände, Spieler als Gegner). Jedes trägt, was es nur dort gibt: Bretter, Wege, Läden und
    Endkampf (`21`), Stufen und Sets (`22`), Böden, Pomander und Verwandlung (`23`), eigene Aktionen, Zustände und
    Spieler als Gegner (`25`).
  - *Nur im Index:* Dungeons, Savage und High-End, Unreal, Occult Crescent, Eureka und Bozja. Ihre Regeln
    sind Lagen einer allgemeinen Regel (etwa der Pull in `09`, die Tinktur in High-End-Inhalten in `03`); aus ihnen ein
    eigenes Konzept zu bauen, hieße die Regel zu teilen oder zu kopieren. Welche Abschnitte je Inhalt gelten, nennt
    allein der Index (`README.md`, „Inhalte").
- **Übrige Konzepte** nach ihrer Frage, ohne Ebene: `04` (Umbau), `05` und `14` (Aktionsabdeckung, Abhängigkeiten,
  Abgleich mit The Balance), `06` (Archiv), `10` (Barriere des Dunkelritters), `12` (Searing Light), `15` und `16`
  (fremde Werkzeuge), `17` (Maschinist), `18` (Einstellungen), `19` (Audit), `20` (diese Ordnung), `24` (Struktur,
  Kosten und Fehlertoleranz des Codes, Kommentare, Prüfmittel), `26` (Charakterwerte und Materia), `27`
  (Dokumentation der Funktionen). `10`, `12` und `17`
  sind Einzelfragen je eines Jobs; nach der Regel „steht beim Job“ gehörten sie in `01`. Sie bleiben für sich, weil `01`
  beim Job auf sie verweist und der Gegenstand so an einer Stelle steht; ein Umzug in `01` verschöbe nur die Verweise in
  Code, Konzepten und TODO, ohne dass ein Leser sie leichter fände. Ein neues Konzept dieser Art entsteht nicht
  (`.claude/rules/konzepte.md`, „Konzepte“). Der Index führt sie in der Zeile „Job, die begrenzten eingeschlossen“. Die
  Aussetzregeln des Sanctus stehen in `08` („Die Aussetzregeln des Sanctus (Weißmagier)“), weil sie seine Betäubung als
  Schutz der Gruppe gegen andere Minderungen abwägen (The Blackest Night, verlangsamtes Rudel) und damit zur Kette der
  Antwort auf einen Treffer gehören; `01` verweist beim Weißmagier darauf.

## Wirkung im Kampf

Mittelbar. Eine Regel, die im Abschnitt eines Jobs steht, sucht niemand für den nächsten Job; sie fehlt ihm, bis der
Fall dort auffällt. Beispiele, an denen die Regel zu spät oder doppelt stand: der Fernkampf-Rückfall beim Annähern
(A605, für fünf Nahkämpfer, steht in `03` C4), die Tinktur außerhalb des Kampfes (A433, bei Upstream in drei Rotationen,
zentral in `03`), die Zielart ohne Tank und Heiler (A541, für Beastmaster und Blaumagier, steht in `03`). Die Ordnung
hat dafür zwei Achsen, Ebenen und Inhalte, und einen Index, der beide zeigt (`README.md`).

## Warum diese Ordnung

**Erwogen:**

- **0 – nichts:** Die Konzepte bleiben, wie sie sind.
- **A – volle Hierarchie in Verzeichnissen:** je Ebene ein Verzeichnis (alle, Rollen, Paare, Jobs, Inhalte), jede Regel
  aus `07` bis `13` an ihre Ebene verschoben, jeder Job eine Datei.
- **B – Inhalte als eigene Konzepte, Index mit beiden Achsen:** Die Inhalte mit eigenem Regelwerk (bei der Entscheidung
  drei: Crucible, Carnivale, Gewölbe) ziehen aus `01` und `03` in eigene Konzepte; der Index zeigt Ebenen und Inhalte;
  die Paar-Stufe bleibt begründet leer; Code-Verweise auf die umgezogenen Abschnitte werden umgeschrieben, und eine
  Prüfung hält jeden Code-Verweis „concept NN, "Titel"" an einer Überschrift der Datei NN.
- **C – nur der Index:** wie B, ohne Umzug.

**Im Kampf und in der Pflege gegeneinander gehalten:**

- **0:** Stärke – kein Aufwand, kein Verweis veraltet. Schwäche – das Crucible bleibt als Drittel des Job-Konzepts unter
  dem Beastmaster; wer eine Regel eines Inhalts sucht (Dungeon, Occult Crescent), öffnet bis zu zwölf Dateien (gezählt
  am 07.11.2026, A648).
- **A:** Stärke – jede Ebene hat ihren Ort. Schwäche – die Ketten der Kampfantwort (`08` verbindet Heilung, Barriere,
  Minderung über alle Rollen) zerfielen in Rollendateien, dieselbe Kette an drei Stellen, gegen die Vorgabe vom
  01.10.2026; die Prüfskripte lesen keine Unterverzeichnisse; 511 Code-Verweise (gezählt am 07.11.2026) und alle
  Abschnittstitel müssten umziehen. Bedrohung – jeder Verweis, der beim Umzug übersehen wird, zeigt auf einen Abschnitt,
  den es dort nicht mehr gibt, und nichts schlägt an.
- **B:** Stärke – die drei Inhalte, die ein eigenes Regelwerk tragen, stehen für sich und werden unter ihrem Namen
  gefunden; der Beastmaster-Abschnitt trägt nur noch den Job; Inhalte ohne eigenes Regelwerk stehen im Index statt in
  einer Kopie. Schwäche – die Code-Verweise auf die umgezogenen Abschnitte ziehen um [Schätzung bei der Entscheidung am
  07.11.2026: rund 30]; zwei Dateien (Job und Inhalt) statt einer für den Beastmaster im Crucible. Chance – die Prüfung
  der Code-Verweise findet auch Titel, die ohne Umzug veralten. Bedrohung – ein Umzug, der einen Abschnitt halb
  mitnimmt, lässt eine Regel an zwei Stellen.
- **C:** Stärke – kein Umzug. Schwäche – das Crucible bleibt im Job-Konzept, gegen seinen Auftrag „parallele konzepte",
  und der Index allein trägt die Last.

*Ergebnis:* **B.**

## Gegenthesen

- *1 – Kein Bedarf (Länge ist kein Grund, 01.10.2026):* Hielte, wenn der Umzug nur die Länge kürzte. Das Crucible ist
  aber ein eigener Gegenstand – Bretter, Wege, Läden, Schätze, Lager, Gegenstände, Endkampf –, den es nur in diesem
  Inhalt gibt; ebenso die Stufen des Carnivale und die Böden der Gewölbe. Sein Auftrag vom 05.11.2026 nennt Inhalte als
  parallele Konzepte. Widerlegt für diese drei; für Inhalte ohne eigenes Regelwerk hält sie, deshalb dort nur der
  Index.
- *2 – Option falsch, A ist richtig:* Die volle Hierarchie folgt dem Wortlaut seines Auftrags. Sie bricht aber die
  Kampfantwort in Rollendateien und kopiert die Kette; sein Auftrag sagt „immer da, wo bedarf besteht". Widerlegt.
- *3 – Ausgeliefert, und nichts ändert sich:* Widerlegt für den Auftrag, Regeln auffindbar zu machen: Der Umzug
  ändert, wo die nächste Regel geschrieben und gesucht wird, messbar am Index und an der Prüfung der Verweise (ein
  falscher Verweis fällt in der CI auf). Im Kampf ändert er unmittelbar nichts; das trifft zu und ist die Wirkung, die
  „Wirkung im Kampf“ als mittelbar nennt. Der Preis ist ein Umzug.

## Wie die Ordnung gehalten wird

- Der Index (`README.md`) zeigt je Konzept seine Leitfrage, wörtlich wie im Konzept, und beide Achsen: Ebenen und
  Inhalte, je Inhalt die Abschnitte. Eine abweichende Leitfrage und ein Konzept ohne Zeile im Index brechen den Lauf
  (D13).
- `check_concept_refs.py` hält jeden Code-Kommentar „concept NN, "Titel"" (C#, Prüfskripte) und jeden Verweis
  „Konzept NN, „Titel““ in den Dokumenten unter `docs/` und `.claude/`, in `TODO.md` und `CLAUDE.md` an einem Titel der
  Datei NN: einer Überschrift, einem fetten oder kursiven Absatztitel; ein umbenannter oder umgezogener Abschnitt bricht
  den Lauf. Ein Verweis mit der Kennung eines Abschnitts („concept 21, K12“, „Konzept 09, D3“, auch in den JSON-Listen
  der Prüfskripte) gilt, wenn Datei NN die Kennung definiert: am Anfang einer Überschrift, eines Absatztitels, einer
  Tabellenzeile oder eines Listenpunkts oder in einer Zeile, die die Kennungen eines Abschnitts aufzählt; eine bloße
  Nennung („*K10: …*“ in einer Annahme) definiert nichts, eine Archivnummer ist kein Abschnitt. Ein Verweis mit dem
  Dateinamen („`NN-name.md`, „Titel““ oder „`NN-name.md` („Titel“)“) gilt der Datei
  dieses Namens unter `docs/`, auch einem Methodendokument mit derselben Nummer wie ein Konzept. Grund: Beim Umzug der
  Regeln aus Konzept 14 an ihre Ebene (A1149) zeigten Verweise in Konzepten, TODO, Code und Skripten auf Abschnitte,
  die dort nicht mehr standen; die Prüfung fand davon nur die zwei kleingeschriebenen im C#-Code. In Konzept 03 zeigten
  zwei Verweise mit Dateinamen auf einen Abschnitt von Konzept 25, den es nie gab (A1169). Drei Code-Kommentare und neun
  Begründungen in `fixed_values.json` nannten K12 als Abschnitt von Konzept 01, nachdem er mit dem Crucible in Konzept
  21 gezogen war (A1161).
- `check_concept_refs.py` hält ebenso jeden Verweis auf einen TODO-Eintrag („TODO, „<Titel>““, „`TODO.md`: „<Titel>“; „<Titel>““,
  in Code-Kommentaren mit geraden Anführungszeichen) an den Titeln in `TODO.md`. Ein Kommentar im C#-Code, der
  `TODO.md` ohne Titel nennt, bricht den Lauf ebenso: Ihn findet niemand wieder, wenn der Eintrag schließt. Grund: Schließt
  ein Loop einen Eintrag, nennt sonst eine Konzeptstelle offen, was gebaut ist; am 24.12.2026 standen so acht
  Verweise in fünf Konzepten, zwei davon neben Regeln, die dem gebauten Stand widersprachen (A1532). Die Übersicht der Prüfskripte (`.github/scripts/audit/README.md`) hält die Prüfung mit, samt Verweisen in geraden Anführungszeichen (A1884):
  Dort galt ein längst geschlossener Punkt noch als offen.
- Wohin eine neue Regel gehört, sagt `.claude/rules/konzepte.md` nach dieser Ordnung; ein neues Konzept steht im selben
  Zug im Index.

## Aktualität der Dokumente

Sein Auftrag (15.12.2026): „alle md-dateien auf github kritisch auf aktualität im vollen loop prüfen. auch auf struktur,
gesamtheilichkeit, kausalität und unnötige hinweise die nichts mit deren aufgabe zu tun haben“ und „ursache finden,
warum überhaupt altersdrift entstand und beseitigen“. Dieser Abschnitt trägt die Ursache und ihre Durchsetzung; der
Abgleich selbst steht im Archiv (A1070, A1076).

**Wirkung im Kampf:** mittelbar, über die nächste Entscheidung. Ein Konzept, das einen überholten Stand trägt, ist die
Grundlage des nächsten Loops: Konzept 04 nannte die Prüfung der Landepunkte „ab Werk aus“, obwohl sie an ist, und
leitete daraus ihre Abwägung ab; Konzept 03 trug an einer Stelle den widerrufenen Unterschied „unter 0,1 s“ für
Sacrificium (C227) neben dem berichtigten; `fork-changes-in-play.md`, das er liest, nannte acht Einstellungen unter
Namen, die die Oberfläche nicht mehr zeigt. Wer danach sucht, findet die Einstellung nicht oder entscheidet auf einem
Stand, den es nicht mehr gibt.

**Befund (gemessen am 15. und 16.12.2026, ausgehend von Stand 31edb33e4):** Von den 71 versionierten md-Dateien sind 46
Gegenstand des Abgleichs, das Archiv und die 24 erzeugten Matrixdateien nicht (gezählt am 16.12.2026). Gelesen haben
sie Hilfsagenten, je Datei ganz nach ihrer Angabe; ihre Berichtigungen sind an Stichproben gegen Code und Archiv
nachgeprüft (Umfang je Datei und Prüfgrad: A1076). Die Defekte fallen in diese Klassen:

| Klasse | Beispiel | Ursache |
|---|---|---|
| K1 Bezeichner umbenannt | FewestStrong statt `ScoreTeam`, EffectEndTime statt `_effectEndTick` (der alte Name ohne Code-Satz, weil es ihn nicht mehr gibt) | U1 |
| K2 Pfad, Datei oder Namensraum verlegt | der Ordner Basic unter RotationSolver, die Datei BLM_RP.cs, der Ordner ExtraRotations | U1, U3 |
| K3 zitierter Text der Oberfläche oder der Spur geändert | „Use BMR intergration …“, „not now – the target faces you“ | U1, U3 |
| K4 Voreinstellung ohne gelesenen Namen behauptet | „Sicherheitscheck über BossModReborn (ab Werk aus)“ | U1 |
| K5 aus dem Code gezählte Zahl gealtert | Optionen je Job (02.10.), Aufrufstellen, Bibliotheksversionen | U1, U4 |
| K6 Fassungsgeschichte im Text | „Bis A592 …“, „Prüfrunde …“, „Ergänzt (A1010)“; 200 Treffer der engen Muster in 20 Konzepten | U2 |
| K7 dieselbe Tatsache an mehreren Stellen, eine nachgezogen | Snarl und Challenge dreimal, Sanctus zweimal, Revision „nur nach oben“ neben „Senken gebaut“ | U2 |
| K8 Arbeitsstand bleibt nach dem Bau stehen | „(in Arbeit, A901)“, „entschieden, nicht gebaut“, „Künftig Stun“ | U2 |
| K9 Archivform | 28 Überschriften ohne Datum, A990 hinter A991 | U2 |
| K10 Regel lädt nicht an ihrem Anlass | „Gemessene Zahlen nur datiert“ stand in der Regeldatei der Prüfmittel, die für `docs/` und `TODO.md` nicht lädt | U4 |

**Ursachen:**

- *U1 – Abschrift ohne Bindung:* Ein Dokument schreibt eine Tatsache des Codes ab – Name, Pfad, Text, Voreinstellung,
  Zahl. Ändert sich der Code, schlägt nichts an: `check_concept_identifiers.py` meldete fehlende Bezeichner, ließ den
  Lauf aber grün (Begründung im ersten Docstring des Skripts: keine Wortliste trenne einen Vorschlagsnamen von einem
  Tippfehler, und ein Lauf, der an Prosa scheitert, werde binnen einer Woche abgeschaltet), `check_concept_defaults.py`
  liest eine Voreinstellung nur neben einem Bezeichner in Backticks, und Pfade und zitierte Texte prüfte keine Prüfung.
- *U2 – Anhängen statt Einarbeiten:* Eine neue Erkenntnis kam an die Stelle, an der gearbeitet wurde, als Nachtrag; die
  übrigen Stellen derselben Tatsache blieben (Fokus auf die zuletzt bearbeitete Stelle). „Keine Chronik, keine
  Nachträge“ steht in `konzepte.md` als Textregel, `check_concept_structure.py` prüft davon nur Überschriften.
- *U3 – Upstream baut um:* Ein Sync prüft Code und Konflikte, nicht die Dokumente, die verlegte Dateien und
  umbenannte Texte nennen (Upstream a1013370d und c170c9cd5 verlegten `RotationSolver.Basic`, die Lokalisierung
  02d0ee4b2 zog Texte in `UiString`).
- *U4 – Regel am falschen Ort:* Eine Regel, die für jedes Dokument gilt, stand in einer Regeldatei mit engerem Anlass.

**Anforderungen:**

| # | Kriterium | Durchsetzung | Was sie nicht erfasst |
|---|---|---|---|
| D1 | Jeder Bezeichner in Backticks in einem Dokument existiert im Baum, oder er steht mit Herkunft (fremdes Werkzeug, Spielblatt) in einer Liste; ein Listeneintrag, den kein Dokument mehr nennt, fällt | `check_concept_identifiers.py`, scheiternd | ein Bezeichner ohne Backticks |
| D2 | Jeder Pfad ins Repository existiert | `check_doc_currency.py` | ein Pfad in Prosa ohne Ordner |
| D3 | Gibt ein Dokument einen englischen Text des Plugins ab drei Wörtern wieder – Option, Tooltip, Fenster- oder Spurzeile –, lautet er wie im Code (Literal oder Ressource, ohne Kommentare). Geprüft wird das Dokument am Code: Weicht es ab, wird das Dokument berichtigt. Der Code trägt deshalb kein Zitat; ein Text aus anderer Quelle – Spiel, Webseite, Codekommentar – steht mit Herkunft in einer Liste. Ein Zitat wird mit seinem ganzen Absatz gelesen, auch über einen Zeilenumbruch; Literale, die der Code mit einem bloßen „+“ verbindet, gelten als ein Text, ebenso die Absätze eines Wirktexts; ein Literal in einer Interpolationslücke gilt als eigener Text. Einen Wert, den der Code einsetzt, schreibt das Zitat als Platzhalter (X, Y, N, Name oder eine Zahl) | `check_doc_currency.py` | ein Zitat, das als Teil eines anderen Texts noch vorkommt; ein Platzhalter steht für jeden Text bis 40 Zeichen, ein falsch eingesetzter Wert fällt so nicht auf; ein Zitat aus einem Kommentar (der Code zählt ohne Kommentare, das Zitat steht als fremd in der Liste); ob die Herkunft eines Listeneintrags stimmt |
| D4 | Jede Behauptung einer Voreinstellung nennt die Einstellung so, dass die Prüfung sie findet (Bezeichner oder Text der Oberfläche) | `check_concept_defaults.py` | eine Behauptung ohne die Wörter „ab Werk“, „Voreinstellung“, „default“ |
| D5 | Kein Konzept trägt die Wendungen der Fassungsgeschichte („bis A…“ für einen früheren Stand, „Prüfrunde“, „erste Fassung“, „Ergänzt (A…)“, „(in Arbeit, A…)“, „stand hier“) | `check_doc_currency.py` | Fassungsgeschichte in anderen Worten |
| D6 | Archiv: Vorgänge mit Datum in der Überschrift, Nummern lückenlos aufsteigend, Widerrufe ebenso; keine in einem Dokument genannte Nummer liegt über der letzten Überschrift, sonst fehlt einem Eintrag seine | `check_doc_currency.py` | der Inhalt eines Eintrags |
| D7 | Eine aus dem Code gezählte Zahl steht in keinem Dokument außer dem Archiv, außer eine Prüfung hält sie | Textregel in CLAUDE.md, „Bevor ich etwas als fertig melde“ | – nicht maschinell entscheidbar: eine Zahl des Spiels (Potenz, Dauer) ist von einer gezählten nicht zu trennen |
| D8 | Eine Tatsache steht einmal; jede andere Stelle verweist auf sie | Textregel (`konzepte.md`) | – nicht maschinell entscheidbar: dieselbe Tatsache in anderen Worten findet keine Textsuche |
| D9 | Ein Upstream-Sync lässt die Prüfungen D1 bis D6 laufen | Pre-Push-Gate, das sie samt der übrigen Prüfungen ausführt | – |
| D10 | Jede Änderung des Forks an einer öffentlichen oder geschützten Deklaration eines öffentlichen Typs unter `RotationSolver/` seit dem letzten Fork-Release nennt ihren Namen in `CHANGELOG.md` oberhalb des Abschnitts dieses Releases (A1063, A1080) | `check_changelog_surface.py`, im Pre-Push-Gate; ein Release geht nur von einem gepushten Commit aus | eine Änderung, deren Deklaration über mehrere Zeilen läuft und deren erste Zeile gleich bleibt; geerbtes Verhalten ohne geänderte Deklaration; ob der Eintrag stimmt |
| D11 | Schließt ein Loop einen Punkt, zieht derselbe Zug jede Konzeptstelle nach, die ihn offen oder in Arbeit nennt (K8) | `check_concept_refs.py` meldet jeden Verweis, der einen geschlossenen Eintrag mit Titel nennt; die Wendung „(in Arbeit, A…)“ hält D5; sonst Textregel (`archiv-todo.md`) | ein Arbeitsstand ohne Titel des Eintrags – nicht maschinell entscheidbar: andere Worte („entschieden, nicht gebaut“, „künftig“) ist von einer geltenden Aussage nicht zu trennen |
| D12 | Eine Regel, die in jeder Lage gilt, steht in `CLAUDE.md`, jede andere in der Regeldatei ihres Anlasses (K10, U4) | Textregel (`regeldateien.md`); `check_rule_files.py` hält, dass jede Regeldatei in der Lesetabelle steht und ihre Pfadregel Dateien trifft | ob eine Regel an ihrem Anlass steht: Das hängt an ihrem Inhalt |
| D13 | Jedes Konzept nennt vor seinem ersten Abschnitt seine Leitfrage („**Leitfrage:** …?“), und der Index (`README.md`) gibt sie wörtlich wieder | `check_concept_structure.py` (S4), scheiternd | ob die Leitfrage zum Inhalt passt; was im Index nach dem Fragezeichen steht |
| D14 | Auf eine Tabelle folgt eine Leerzeile oder der Beginn eines anderen Blocks (Überschrift, Liste, Zitat, Codeblock, Trennlinie); eine Textzeile direkt danach setzt GitHub als weitere Tabellenzeile | `check_md_tables.py`, scheiternd | eine Zeile, die mit HTML oder vier Leerzeichen beginnt, gilt als Textzeile, auch wo GitHub sie als eigenen Block setzt |

**Warum so:**

- *0 – nichts ändern:* Die Textregeln bestanden seit Oktober; allein die engen Muster der Fassungsgeschichte
  trafen am 16.12.2026 200 Stellen (K6). `regeldateien.md` verlangt nach dem zweiten Bruch eine Durchsetzung. Verworfen.
- *A – nur Textregeln schärfen:* ändert U1 und U3 nicht, weil der Code sich ändert, ohne dass jemand das Dokument
  öffnet. Verworfen.
- *B – Prüfungen mit Liste der fremden Namen und Texte:* Die Liste trennt, was die Prosa nicht trennen kann: Jeder
  Name, der im Baum fehlt, steht entweder dort mit seiner Herkunft oder bricht den Lauf. Der Preis ist ein Eintrag je
  fremdem Namen oder Text; dafür altert kein Eintrag still, weil ein Eintrag ohne Nennung selbst scheitert. Gewählt.
- *C – Tatsachen aus dem Code erzeugen:* trägt für Tabellen, die schon erzeugt werden (Aktionsmatrix); für Prosa
  nicht. Für gezählte Zahlen gilt deshalb D7: nicht abschreiben.

**Warum D10 so:** Ein Autor einer abgeleiteten Rotation erfährt eine Änderung an der Oberfläche nur aus `CHANGELOG.md`;
zwei Releases gingen ohne ihre Einträge hinaus (A1063), weil die Pflege an keiner Prüfung hing (U1). Gemessen wird am
Diff der Deklarationszeilen zwischen dem letzten Fork-Release-Tag und dem Stand: eine Zeile, die der Fork hinzufügte
oder entfernte (nicht in `upstream/main` gleich vorhanden oder gleich entfernt), mit `public` oder `protected` (nicht
`private protected`, nicht `override`), in einem Typ, dessen umschließende Typen alle öffentlich sind; eine Zeile, die
nur die Datei wechselte, zählt nicht. Verworfen: der Vergleich der gebauten Bibliotheken – er bräuchte einen Build des
Release-Commits je Lauf und trennt Fork und Upstream nicht; die Textregel allein – zweimal gebrochen.

**Warum D13 so:** Der Index ist Navigation, und seine Leitfragen sind eine Abschrift (U1): Am 18.12.2026 gaben sieben
von 26 Zeilen nur einen Teil der Frage ihres Konzepts oder eine ältere Fassung wieder, und die Konzepte 03 bis 06
nannten keine Leitfrage (A1172). Wer im Index „Wann und auf welchem Weg fällt die Wiederbelebung?“ liest, sucht die
Hilfe für den gerade Aufgehobenen nicht in Konzept 11, und wer bei Konzept 04 „was davon ist erledigt?“ liest, erwartet
einen Arbeitsstand statt geltender und verworfener Umbauten. Verworfen: der Index ohne Leitfragen – er verlöre, was ihn
zur Navigation macht; der Index aus den Konzepten erzeugt – ein weiterer Schritt, der vergessen werden kann, während die
Prüfung im Pre-Push-Gate ohnehin läuft.

**Warum D14 so:** Die GitHub-Spezifikation von Markdown (GFM 0.29, Abschnitt „Tables (extension)“, wörtlich gelesen am
18.12.2026) sagt: „The table is broken at the first empty line, or beginning of another block-level structure“; ihr
Beispiel 202 setzt die Textzeile „bar“ direkt nach der letzten Zeile als weitere Tabellenzeile. Eine Regel, ein Befund
oder ein *Preis*, der so auf eine Tabelle folgt, steht dann zerrissen in der ersten Spalte, und wer die Tabelle liest,
hält ihn für eine Zeile mit leeren Feldern. Gemessen wird ohne Renderer: Die Prüfung kennt die Anfänge der Blöcke, die
einen Absatz unterbrechen, und meldet jede andere nicht leere Zeile direkt nach einer Tabelle. Verworfen: der Renderer
selbst (cmark-gfm) als Abhängigkeit der CI – er brächte ein Paket in jeden Lauf für eine Frage, die die Spezifikation
in einem Satz beantwortet; die Textregel allein – eine neue Stelle bliebe unbemerkt (U1).

**Gegenthesen:**

- *1 – Kein Defekt, alte Stellen schaden nicht:* Widerlegt an den Beispielen der Wirkung im Kampf: Die Abwägung in
  Konzept 04 baute auf der falschen Voreinstellung, die Einstellungsnamen in `fork-changes-in-play.md` führen ihn ins
  Leere.
- *2 – Option falsch, die Listen wachsen, bis jemand sie abschaltet:* Das war der Grund für den bloßen Bericht. Die
  Liste ist aber endlich (fremde Werkzeuge, Spieltexte), jeder Eintrag nennt seine Herkunft, und ein Eintrag ohne
  Nennung scheitert; sie wächst nur mit neuen Zitaten fremder Quellen. Nicht widerlegt bleibt der Aufwand je neuem
  fremdem Zitat; er ist der Preis, und keine Konstruktion beseitigt ihn, weil die Herkunft eines fremden Texts aus dem
  Text nicht zu erraten ist.
- *3 – Ausgeliefert, und nichts ändert sich:* D1 bis D6 erfassen Form, nicht Inhalt. Ein Satz, der falsches Verhalten
  beschreibt (K7, K8 und die übrigen Befunde zum Verhalten), bleibt grün. Dagegen hilft nur das Lesen gegen den Code
  beim Bearbeiten einer Stelle; D8 verringert die Zahl der Stellen. Nicht widerlegt; benannt als Grenze, die keine
  Textprüfung aufhebt: Ob ein Satz das Verhalten des Codes trifft, entscheidet nur der Vergleich mit dem Code.
