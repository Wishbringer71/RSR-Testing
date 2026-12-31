# 27 · Dokumentation der Funktionen

**Leitfrage:** Was tut eine Funktion des Codes, wo steht sie, wer ruft sie – und wie oft ist ihre Beschreibung am
heutigen Code bestätigt, sodass eine Aussage sich auf sie stützen darf?

Sein Auftrag (31.12.2026): „der code für alle funktionen kann mitunter sehr unübersichtlich sein. daher ist eine gute
dokumentation der funktionen notwendig, auf die du dich irgendwann nach mehrfacher bestätigung berufen kannst. diese muss
aber auch bei codeänderungen regelmäßig aktualisiert werden. ebenso muss ein index bzw. inhaltsverzeichnis existieren zum
nachschlagen.“ Die Konzepte 01 bis 26 sagen, was RSR tun soll und warum; was die einzelne Funktion tut, trug bisher keines.
Konzept 24 regelt, wie ein Kommentar geschrieben ist, Konzept 20, dass ein Dokument mit dem Code Schritt hält; beides gilt
hier weiter.

## Die Regel

1. **Jede Funktion hat eine Beschreibung.** Funktion heißt jede Methode, jeder Konstruktor, jeder Operator und jede
   Eigenschaft mit eigenem Code in jedem Projekt unter `RotationSolver*/`, ebenso ein Feld, das eine Funktion hält; dazu jeder Typ,
   weil die Suche oft beim Typ beginnt. Vier Quellen:
   - *abgeleitet*, wo der Code selbst die kürzeste richtige Beschreibung ist und ganz dasteht: eine Funktion aus einem Ausdruck
     zeigt den Ausdruck, eine Aktionseinstellung die gesetzten Felder. Eine abgeleitete Beschreibung kann nicht veralten;
   - *der Auszug*, nur für die Methoden, mit denen eine Rotation oder ein Inhalt die Stufen des Ablaufs füllt (`GeneralGCD`,
     `AttackAbility` und die übrigen): Was die Stufe soll, sagt die Basisklasse; der Auszug nennt dazu die Aktionen in der
     Reihenfolge, in der sie gefragt werden, ohne ihre Bedingungen. Er veraltet nicht, ist aber nicht der ganze Code;
   - *der Kommentar über der Funktion*, wo einer steht. Eine Funktion des Forks trägt ihren Text immer dort;
   - *das Register*, wo Upstreams Funktion keinen Kommentar hat. Ein Kommentar in Upstreams Datei wäre bei jedem Sync eine
     Zeile, die gegen Upstream gemergt werden muss.
   Ein Text, den die Funktion von ihrer Basisklasse erbt, sagt, was sie soll, nicht was sie tut; er ersetzt keinen eigenen.
2. **Jede Beschreibung trägt ihren Stand.** Das Register hält je Funktion den Fingerabdruck des Codes und des Textes und die
   Bestätigungen dazu, für eine abgeleitete den Fingerabdruck und seit wann er gilt. Ändert sich Code oder Text, fallen alle
   Bestätigungen weg.

   | Stand | Bedeutung | Was ich daraus darf |
   |---|---|---|
   | abgeleitet | der ganze Code oder jede gesetzte Größe | wie den Code selbst verwenden |
   | Auszug | erzeugt; die Bedingungen fehlen | nur zum Finden der Stelle; für eine Aussage die Funktion lesen |
   | beschrieben | geschrieben, von niemandem sonst gegen den Code gelesen | nur zum Finden der Stelle; für eine Aussage die Funktion lesen |
   | 1× bestätigt | ein zweiter Leser hat Text und Code verglichen | ebenso |
   | verlässlich | zwei Leser haben ihn bestätigt, keiner davon der Verfasser | für eine Aussage über die Funktion genügt sie |
   | veraltet | der Code ist seit dem Text geändert | nichts; lesen und neu beschreiben |

3. **Eine Bestätigung ist ein Vergleich, kein Haken.** Sie gilt nur, wenn der Leser die ganze Funktion gelesen und jede
   Aussage des Textes daran geprüft hat. Verfasser und beide Leser sind verschiedene Kontexte: ein Hilfsagent oder ein
   Abschnitt meiner Sitzung zwischen zwei Komprimierungen. Stimmt der Text nicht, berichtigt der Leser ihn und ist damit
   sein Verfasser. Auch ein Kommentar im Code hat einen: Wer ihn neu schreibt oder ändert, nennt sich beim Aufnehmen, bei einem
   Sync `upstream`; ohne Namen nimmt das Werkzeug ihn nicht auf.
4. **Auch „verlässlich“ ersetzt das Lesen nicht**, wo ich die Funktion ändere oder über Leben und Tod daran hängt: Dort lese
   ich den Code selbst.
5. **Der Text ändert sich mit dem Code, im selben Commit.** Wer eine Funktion ändert, schreibt ihren Text neu oder erklärt
   für genau diese Funktion, dass er noch stimmt. Der Push des Arbeits-Branch geht sonst nicht durch. `main` nimmt Upstream
   zuerst auf; dort steht die Funktion als veraltet da, bis der Arbeits-Branch sie nachzieht. Ändert Upstream einen Kommentar, den
   das Register berichtigt, bleibt die Berichtigung stehen und die Funktion offen, bis jemand entschieden hat, welcher Text gilt.
6. **Nachschlagen:** `docs/functions/README.md` ist das Inhaltsverzeichnis: Seiten je Ordner des Codes, eine eigene für jeden großen Typ, ein Verzeichnis aller
   Typen von A bis Z und eines von den Konzepten zu den Funktionen, die sie nennen. `function_docs.py find <Wort>` sucht in
   Namen und Texten, die treffendsten Namen zuerst; `function_docs.py show <Name>` gibt Text, Stand, Ort, Aufrufer und
   Aufgerufene.

**Der Text** ist englisch wie jeder Codekommentar, ein bis drei Sätze, und beginnt mit dem, was die Funktion tut oder
liefert. Er nennt, was der Aufrufer nicht am Namen sieht: was sie schreibt, wann sie nichts liefert, welche Einheit und
welche Grenze gilt. Er wiederholt weder Signatur noch Ablauf; warum es die Regel gibt, steht im Konzept.

## Modelle, die eine Regel des Codes nachbilden

Ein Rechenmodell unter `.github/scripts/audit/` spielt eine Regel des Plugins in Python nach und liefert die Zahlen, mit denen ein
Konzept sie begründet: wann die Automaton Queen des Maschinisten kommt, wie viel von Searing Light mehrere Beschwörer abdecken, wie viele
Mitglieder unter einer Heilregel sterben. Ändert sich die Regel im C#-Code und das Modell nicht, rechnet es ohne Fehlermeldung die
alte weiter, und die nächste Entscheidung stützt sich auf Zahlen zu einer Rotation, die es nicht mehr gibt.

**Regel:** Jedes Modell nennt in `model_mirrors.json` die Funktionen, deren Regel es nachbildet, mit dem Fingerabdruck aus dem
Register, dem Tag der letzten Gegenprobe und einem Satz, was sie ergab: worin Modell und Code übereinstimmen und was das Modell
bewusst auslässt. Bildet es keine nach, steht dort der Grund. Weicht ein Fingerabdruck ab, sperrt `check_model_mirrors.py` den
Push, bis das Modell am geänderten Code geprüft, wo nötig angepasst und die Gegenprobe mit ihrem Ergebnis eingetragen ist.

| Option | Stärke, Chance | Schwäche, Bedrohung | Urteil |
|---|---|---|---|
| 0 · Der Text verlangt die Anpassung im selben Commit | kein Aufwand | Niemand sieht, ob sie geprüft wurde. Zwischen dem 18. und 31.12.2026 änderten sich gespiegelte Funktionen von vier Rotationen mehrfach, ohne dass eine Gegenprobe festgehalten ist | verworfen |
| 1 · Das Modell liest den C#-Code | kann nicht veralten | Ein Übersetzer für Bedingungen, Abklingzeiten und Zielwahl wäre größer als jedes Modell und selbst eine Nachbildung | verworfen |
| 2 · Die Regel als reine Funktion im Plugin, das Modell ruft die gebaute Bibliothek | kann nicht veralten | Trägt für eine Rechnung ohne Spielzustand; eine GCD-Folge aus dreißig `CanUse` lebt vom Spielzustand | verworfen als allgemeiner Weg |
| **3 · Fingerabdruck der gespiegelten Funktionen aus dem Register** | jede Änderung fällt im selben Push auf; ein Abgleich zweier Dateien, ohne Bau | meldet auch eine Änderung, die das Ergebnis nicht berührt; die Gegenprobe kann gedankenlos sein | **gewählt** |

- *Zu viele Meldungen:* Der Preis ist ein Satz je Meldung. Gebunden ist nur, was das Modell nachbildet, nicht die ganze Rotation.
- *Gedankenlose Gegenprobe:* Eine Sammelform gibt es nicht; je Modell steht der Satz im Diff, und er nennt, was sich änderte.
- *Eine aufgerufene Funktion ändert sich, die gebundene nicht:* bleibt unbemerkt, wie beim Text einer Funktion („Tragende Annahmen“).
  Trägt die aufgerufene die Regel, wird sie mit gebunden.

**Stand der Gegenprobe** (31.12.2026, jedes Modell gegen den Code seit seiner letzten Rechenänderung gelesen): Keines rechnet eine
Regel, die der Code nicht mehr hat. Was ein Modell auslässt, obwohl der Code es kennt, steht in seinem Eintrag; das Gewicht davon: `bst_assign_model`, `bst_horn_model` und
`bst_control_model` rechnen ohne die Regeln für das Crucible und ohne den Begleiter, dessen Dressur Gegner einschläfert, `party_ttk_model`
ohne die Gründe, die eine Vorausschau braucht, damit sie zählt (die trägt `heal_policy_model`), `emergency_weave_model` mit dem Webfenster
vor der ersten Messung.

## Wirkung im Kampf

Mittelbar, über die nächste Änderung. Ein Defekt im Kampf entsteht, wo eine Regel eine Funktion aufruft, die etwas anderes
tut, als ihr Name sagt. Der Fall ist im Bestand vorgekommen: Ein Name mit eingebauter Verneinung beendete sieben
Zielschleifen vorzeitig (A27), eine Vergleichsfunktion ohne Argumente lieferte in der Ninja-Rotation eine Konstante (A174).
Der Text sagt dem, der die Funktion aufrufen will, was sie wirklich liefert, bevor die Regel gebaut ist.

Zweite Wirkung: die Aufrufer. Eine Änderung an einer allgemeinen Funktion trifft jeden Job, der sie nutzt; `show` nennt alle
Aufrufer aus der Übersetzung des Compilers in unter einer Minute. Wird eine Funktion über ihre Basisklasse aufgerufen, steht
das Mitglied der Basisklasse als ihr Aufrufer da, und dessen Aufrufer sind die eigentlichen. Aufrufe aus erzeugtem Code zählen mit. Nicht
erfasst sind Aufrufe, die der Compiler selbst einsetzt (`foreach`, `using`), Reflexion, und die Projekte neben dem Plugin
(Datenleser, Generatoren); für diese sagt `show`, dass es die Aufrufer nicht kennt, statt „keine“ zu melden.

Unmittelbar wirkt das Lesen selbst: Wer eine Funktion beschreibt oder ihren Text gegen den Code hält, findet, wo der Code
seiner eigenen Absicht widerspricht. Der erste Durchgang hat so Defekte gefunden, die im Kampf wirken; sie stehen im Archiv
(A1693).

## Grundlagen

**Was große Projekte tun** (alle Quellen am 31.12.2026 wörtlich gelesen, wo nicht anders vermerkt):

| Quelle | Was sie zeigt | Was daraus wird |
|---|---|---|
| Google, „Software Engineering at Google“, Kapitel 10 | Jede freie Funktion und jede öffentliche Methode braucht einen Kommentar, der mit einem Verb beginnt. Dokumentation liegt beim Code, wird mit ihm geändert und geprüft. Dokumente tragen ein Datum der letzten Durchsicht, das nach etwa drei Monaten erinnert | Text beim Code; Stand je Beschreibung |
| Google, Leitfaden zur Dokumentation | Dokumentation ändert sich in derselben Änderung wie der Code. Wenige frische und richtige Texte sind besser als viele in unterschiedlichem Zustand | Regel 5; ein Text ohne Bestätigung ist als solcher sichtbar |
| Linux, kernel-doc | Der Kommentar steht direkt vor der Funktion, damit ihn ändert, wer den Code ändert; Pflicht für exportierte Funktionen, empfohlen für alle; der Bau prüft die Form | Text des Forks im Code; Prüfung im Bau |
| Doorstop (Werkzeug für Anforderungen, Stand 4d435cb) | Ein Element speichert den Fingerabdruck seiner letzten Durchsicht; weicht er ab, gilt es als nicht durchgesehen. Eine Verknüpfung speichert den Fingerabdruck des Elternteils und wird verdächtig, wenn es sich ändert | Bestätigung am Fingerabdruck; verdächtig über die Aufgerufenen |
| Google Kythe | Ein Verzeichnis der Querverweise aus der Übersetzung, nicht aus der Textsuche | Aufrufer und Aufgerufene aus dem Compiler |
| RepoAgent (arXiv 2402.16667) | Ein LLM schreibt Funktionstexte, erkennt Änderungen über Git und zieht nur die betroffenen Texte nach; Aufrufer und Aufgerufene gehen in den Text ein | Nachziehen je geänderter Funktion; das Werkzeug kennt keine Prüfung der Texte, die Stufen hier ergänzen sie |
| Radmanesh und andere (arXiv 2409.10781) | Änderungen, die Kommentar und Code auseinanderlaufen lassen, führen in der Woche danach etwa 1,5-mal so oft zu einem Fehler wie andere (Einstufung durch ein LLM) | der Preis eines veralteten Textes; deshalb die Sperre |
| Diátaxis, Referenz | Referenz beschreibt nur, neutral, und folgt dem Aufbau der Sache; was erzeugt werden kann, bleibt richtig | abgeleitete Texte; Seiten nach den Ordnern des Codes |
| „ARCHITECTURE.md“ (matklad, 2021) | Neue im Projekt brauchen am längsten, um die Stelle zu finden, nicht um sie zu ändern; eine Karte des Codes, kurz und ohne Einzelheiten | Inhaltsverzeichnis mit einem Satz je Ordner |
| Microsoft, C#-Dokumentationskommentare | Der Compiler prüft Form, Parameternamen und Verweise und meldet fehlende Kommentare an öffentlichen Membern; ob der Text stimmt, prüft er nicht | die Verweisprüfung läuft schon im Bau (CS1570 bis CS1574); das Fehlende prüft das Register auch für private Member |

**Bestand** (gemessen am 31.12.2026 mit dem C#-Parser, vor dem ersten Durchgang): 11 105 Funktionen, Eigenschaften mit
eigenem Code und Typen in rund 152 000 Zeilen. 4 140 hatten eine Beschreibung oder einen losen Kommentar direkt darüber. Von den
übrigen zeigt die Ableitung 3 627 ganz und 370 als Auszug; 2 968 hatten nichts. Von den Beschreibungen war keine je gegen den Code bestätigt.

**Änderungen** (gemessen an acht Ständen von Upstream vom 27.11. bis 30.12.2026): je Sync 5 bis 142 geänderte und 2 bis 245
neue Funktionen, in sechs von sieben Schritten zusammen unter 90. Ein verlegter Ordner ändert keinen Fingerabdruck.

**Aufrufbeziehungen** (gemessen am selben Tag): Der Compiler löst mit den erzeugten Quellen 256 561 von 257 087 Namen auf,
424 der übrigen sind `nameof`; Dauer 25 Sekunden.

## Die sieben Wege und warum dieser

| Option | Stärke, Chance | Schwäche, Bedrohung | Urteil |
|---|---|---|---|
| 0 · Nichts ändern | kein Aufwand | Zu 2 968 Funktionen und Typen steht nirgends, was sie tun („Bestand“); ein vorhandener Kommentar sagt nicht, ob er noch stimmt | verworfen |
| A · Kommentar über jede Funktion, der Compiler meldet fehlende | steht beim Code, jede Entwicklungsumgebung zeigt ihn | tausende Zeilen in Upstreams Dateien, jede künftig ein möglicher Konflikt; ein veralteter Text fällt nicht auf | verworfen für Upstreams Funktionen, gewählt für die des Forks |
| B · Erzeugte Webseite (DocFX, Doxygen) | fertiges Werkzeug, Suche | zeigt dieselben fehlenden und veralteten Texte schöner; braucht einen Ort zum Veröffentlichen | verworfen |
| C · Ein geschriebenes Übersichtsdokument | kurz, schnell gelesen | beantwortet nichts über die einzelne Funktion | als Kopf des Inhaltsverzeichnisses übernommen |
| D · Ein LLM schreibt alle Texte bei jeder Änderung neu | vollständig, wenig Handarbeit | Der Text ist eine Behauptung ohne Beleg, und niemand sieht, welcher stimmt | verworfen; die Bestätigungen sind die Antwort darauf |
| E · Erinnerung nach Zeit | einfach | meldet unveränderten Code und schweigt bei einer Änderung am nächsten Tag | verworfen |
| **F · Ableitung, Kommentar, Register mit Fingerabdruck und Bestätigungen, erzeugter Index** | jede Funktion erfasst, jeder Text mit sichtbarem Stand, keine Zeile in Upstreams Dateien | eigenes Werkzeug; jede Codeänderung kostet einen Satz | **gewählt** |

**Schwächen und Bedrohungen von F und was sie beseitigt:**

- *Der Text sagt dasselbe wie der Code, nur ungenauer.* Wo das zutrifft, wird abgeleitet statt geschrieben.
- *Der Verfasser erklärt nach einer Änderung gedankenlos, der Text stimme noch.* Die Erklärung nennt jede Funktion einzeln,
  eine Sammelform gibt es nicht, und sie löscht die Bestätigungen: Der Text steht danach als unbestätigt da. Ein falsches
  „stimmt noch“ kann deshalb nie als verlässlich gelten, bis zwei andere ihn gelesen haben.
- *Ein Sync ändert hunderte Funktionen auf einmal.* Der größte der sieben gemessenen brachte 387; das ist eine Leseaufgabe,
  die die Auswertung des Syncs ohnehin verlangt (Skill `upstream-sync`).
- *Der Index wird bei jedem Commit neu erzeugt und bläht die Versionsgeschichte.* Die Seiten nennen keine Zeilennummern;
  eine Seite ändert sich nur, wenn sich eine ihrer Funktionen oder ihr Stand ändert. `show` nennt die Zeile.
- *Eine Funktion ist unverändert, aber eine aufgerufene tut etwas anderes.* `show` hält das Datum der letzten Bestätigung
  gegen das Datum, seit dem der Text oder der abgeleitete Code jeder aufgerufenen Funktion gilt, und nennt jede jüngere als Verdacht.
- *Ein Auszug sieht aus wie eine Beschreibung.* Er heißt überall „Auszug“, sagt selbst, dass Bedingungen fehlen, und steht nur dort,
  wo der feste Name der Stufe schon sagt, wozu die Methode da ist. *Optionen:* ihn wie Abgeleitetes gelten zu lassen – dann stützt
  sich eine Aussage über eine Methode von 500 Zeilen auf eine Liste ohne Bedingungen; für jede dieser Methoden einen Text zu
  schreiben – zwei Sätze über 300 Zeilen Rotation lassen mehr weg als die Liste und veralten mit jeder Änderung der Rotation.

## Anforderungen

| Nr. | Vorgabe | prüfbares Kriterium | Durchsetzung | Was sie nicht erfasst |
|---|---|---|---|---|
| F1 | Dokumentation der Funktionen | Jede Funktion und jeder Typ hat einen Text oder eine Ableitung | `function_docs.py check` | ob der Text gut ist |
| F2 | bei Codeänderungen aktualisiert | Kein Eintrag weicht vom Fingerabdruck seines Codes ab | `function_docs.py check` | eine Änderung nur an einer aufgerufenen Funktion; die nennt `show` als Verdacht. Ein mit dem Code geänderter Kommentar gilt als neuer Text, auch wenn nur ein Zeichen anders ist |
| F3 | nach mehrfacher Bestätigung berufbar | Zwei Bestätigungen am selben Code und Text, von verschiedenen Lesern, keiner der Verfasser | `function_docs.py confirm` weist den Verfasser und einen zweiten Eintrag desselben Lesers ab; ein neuer Kommentar ohne Verfasser wird nicht aufgenommen | ob der Leser gelesen hat, ob der genannte Name stimmt; wer einen Kommentar schrieb, der älter ist als das Register |
| F4 | Index zum Nachschlagen | Die Seiten unter `docs/functions/` sind gleich dem, was Code und Register ergeben | `function_docs.py check` | – |
| F5 | Eine Tatsache steht einmal (Konzept 20, D8) | Hat eine Funktion einen Kommentar, steht im Register kein zweiter Text, außer mit dem Grund, warum Upstreams Kommentar falsch ist | `function_docs.py check` | – |
| F6 | Merge-Logistik (Konzept 24, K5) | In einer Datei, die es bei Upstream nicht gibt, steht der Text im Code | `function_docs.py check` | eine Fork-Funktion in Upstreams Datei |
| F7 | Ein Modell rechnet die Regel, die gilt („Modelle, die eine Regel des Codes nachbilden“) | Jedes Modell hat einen Eintrag; jeder Fingerabdruck darin ist der des Registers | `check_model_mirrors.py` | ob die Gegenprobe stimmt; eine Änderung nur an einer nicht gebundenen aufgerufenen Funktion |

Die Prüfung läuft im Bau (`cloud_build.sh`), also im Pre-Push-Gate und in der CI, nach ihrem Selbsttest; für `main` meldet sie
nur.

**Tragende Annahmen:**

- *Zwei unabhängige Leser übersehen selten denselben Fehler.* Beide sind LLMs derselben Bauart, ihre Fehler hängen also
  zusammen. Gemessen wird an einer Stichprobe, wie viele Texte der zweite Leser berichtigt („Stand der Bestätigung“). Stimmt
  die Annahme nicht, bleibt ein falscher Text als verlässlich stehen; der Schaden ist begrenzt durch Regel 4.
- *Der Fingerabdruck ändert sich bei jeder Änderung des Verhaltens.* Er deckt jedes Zeichen der Funktion außer Kommentar und
  Zwischenraum, samt Attributen. Er deckt nicht: Felder, aufgerufene Funktionen, erzeugten Code, Spieldaten. Bei einem Typ deckt er den
  Kopf ohne Attribute – Name, Basisklassen, Parameter eines Records –, bei einem Enum Namen und Werte, und bei einem Typ ohne eigene
  Funktionen alles, weil ihn dann nur seine Felder beschreiben. Ein neues Feld in einem Typ mit Funktionen ändert ihn nicht; dessen
  Text darf sich deshalb nicht auf einzelne Felder stützen.

## Stand der Bestätigung

Gemessen am 31.12.2026. Den laufenden Stand nennt der Kopf des Inhaltsverzeichnisses.

| Herkunft des Textes | gelesen | berichtigt |
|---|---|---|
| geschrieben im ersten Durchgang, mit dem Code vor Augen | Stichprobe 60 | 1 |
| danach geschrieben, 350 Funktionen, die Aktionen auswählen, und Overrides ohne eigenen Text | Stichprobe 20 | 0 |
| loser Kommentar über der Funktion, als Text übernommen | Stichprobe 60 | 7 |
| Dokumentationskommentar des Forks | Stichprobe 60 | 9 |
| Dokumentationskommentar von Upstream | Stichprobe 60 | 16 |
| alle Texte aus der Zeit vor dem Durchgang, die nicht in der Stichprobe lagen | 3 941 von 3 941 | 617 |

**Was das trägt:** Ein vorhandener Kommentar war in etwa jedem sechsten Fall falsch oder sagte das Entscheidende nicht; ein mit
dem Code vor Augen geschriebener in einem von 80. Deshalb sind die alten Texte alle gelesen, die neuen nur in der Stichprobe.
Den Stand „beschrieben“, auf den sich niemand allein stützt, tragen 3 579 Texte: die neuen außerhalb der Stichproben, die
beim Lesen berichtigten, die seitdem kein anderer gelesen hat, und die zu Funktionen, die danach geändert wurden.
„Abgeleitet“ sind 3 618 Funktionen, deren ganzer Code in der Beschreibung steht; „Auszug“ 412 Stufen der Rotationen, deren
Zweck die Basisklasse nennt und deren Bedingungen nur der Code zeigt.

**Was ein Leser übersieht:** Die Stichprobe lasen zwei Leser unabhängig. Der erste berichtigte 27 Texte, der zweite 30, beide
dieselben 24. Einer allein findet demnach 80 bis 89 % der Fehler, und rund einer der 240 Texte ist
[Schätzung: nach Lincoln-Petersen] trotz beider Leser falsch. Hängen die Fehler der Leser zusammen, sind es mehr. Unter den
3 319 einmal bestätigten Texten stehen danach rund hundert falsche [Schätzung: gleiche Trefferquote]; deshalb heißt ein
einmal bestätigter Text nicht verlässlich.

**Wie der Stand wächst:** Wer eine Funktion ohnehin ganz liest, trägt das Ergebnis ein (`code.md`, „Funktionen nachschlagen“).
Eine zweite Lesung aller Texte auf Vorrat unterbleibt: Sie fände rund hundert Fehler unter mehr als dreitausend Texten, und
jeder davon fällt spätestens auf, wenn die Funktion gebraucht wird, weil der Stand das Lesen verlangt.

## Gegenthesen

- *1 – Kein Bedarf: Code ist die Dokumentation, und ein LLM liest ihn schnell.* Für die Frage nach einer Funktion trifft das
  zu, für die Suche nach ihr nicht: Wer nicht weiß, dass es eine Funktion gibt, schreibt eine zweite (Konzept 24, K4). Und
  jede Sitzung liest dieselben Funktionen neu, weil nach einer Komprimierung nichts vom Gelesenen bleibt. Widerlegt für das
  Verzeichnis; wo der Code selbst die Beschreibung ist, folgt das Konzept der Gegenthese und leitet ab.
- *2 – Option falsch: Ein Register neben dem Code ist ein zweiter Ort, der altert.* Das träfe auf eine Datei ohne Bindung zu
  (Konzept 20, U1). Hier hält der Fingerabdruck die Bindung, und die Prüfung sperrt den Push. Der Kommentar im Code hat
  diese Bindung nicht: Er bleibt stehen, wenn sich die Zeile darunter ändert. Widerlegt.
- *3 – Ausgeliefert, und nichts ändert sich:* Trifft zu, wenn niemand nachschlägt oder die Bestätigungen nie wachsen.
  Deshalb hängt beides an der Arbeit, die ohnehin anfällt: Vor einer Aussage über eine Funktion steht `show`, und wer sie
  dafür ganz gelesen hat, bestätigt oder berichtigt sie im selben Zug (`.claude/rules/code.md`, „Funktionen nachschlagen“). Ob
  das geschieht, entscheidet kein Skript; messbar ist es an der Zahl der verlässlichen Texte im Inhaltsverzeichnis.
