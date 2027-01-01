# 09 · Tank-Selbstschutz

**Leitfrage:** Womit schützt sich ein Tank gegen einen Treffer, und was dürfen Heilung, Hilfe für andere und die
übrigen Pfade der Rotation diesem Schutz nicht nehmen?

## Antwort

- **Gemessener Tankbuster:** das billigste Bündel eigener Abwehr, mit dem der Tank ihn übersteht; die
  Unverwundbarkeit nur, wenn keines reicht; „alles" nur, wenn auch sie nicht verfügbar ist. Was der Plan nicht
  braucht, hält RSR auf allen Pfaden zurück. Zwei Optionen, ab Werk an.
- **Pull:** Die Gegnerzahl öffnet die Einzelabwehr; die kurze Minderung fällt sofort, jede andere – große Minderung,
  Schutzwall, Reflexion, Abtausch, mittlere Abklingzeiten – erst, wenn seine Gesundheit beim gemessenen Verlauf
  innerhalb ihrer Wirkdauer unter die eingestellte Linie fiele (ab Werk 25 %). Option, ab Werk an (Abschnitt „Die Abwehr im Pull").
- **Kein Heiler lebt:** In diesem Kampf stellt niemand mehr her, was er verliert; jede Sekunde, die er länger lebt, ist
  Zeit für eine Phönixfeder oder eine Wiederbelebung. Für jede Rolle öffnet die Einzelabwehr, und eine Minderung wartet
  nur auf den nächsten fälligen Tankbuster (Konzept 08, „Ohne Heiler: den eigenen Tod hinauszögern“); beim Tank
  entfallen dazu Pull-Rückhaltung und die Reserve des Tankbuster-Plans (Abschnitt
  „Ohne Heiler: der Tank“).
- **Tankbuster ohne Messung** (Vorhersage ohne Wirken, nie gemessene Aktion, erstes Auftreten eines Markers im
  Gebiet): die Einzelabwehr der Tank-Rotationen, je vorhergesagtem Tankbuster eine große Minderung oder Schutzwall und
  die kurzen dazu; die Unverwundbarkeit reaktiv unter `HealthForDyingTanks`. Ein Marker auf dir neben dem Wirken einer
  gemessenen Aktion, die auf niemanden gerichtet ist, gilt als gemessener Tankbuster auf dich. Ein Marker ganz ohne
  Wirken wird mit dem Treffer geplant, der ihm im selben Gebiet schon einmal folgte (A340, „Ein Marker ohne Wirken").
- **Krieger:** Urflackern geht an ein anderes Mitglied, wenn er Urimpuls nicht selbst braucht oder das Mitglied die
  Triage gewinnt; Abschütteln wartet, solange es ihm laufende oder vom Plan gebrauchte eigene Minderungen nähme.
- **Hilfe für das Ziel eines Tankbusters:** Trägt ein anderes Mitglied – meist der andere Tank – einen
  Tankbuster-Marker oder wirkt ein Gegner einen bekannten Tankbuster auf ihn, setzt jeder Tank seine Hilfe für andere
  auf ihn, und die Heiler setzen ihre Einzelabwehr auf ihn. Je Tank eine Option, ab Werk an.
- **Tankwechsel:** Geteiltes Leid auf den anderen Tank nach einem Tankbuster, der dich in Gefahr lässt; zurück
  provoziert, wenn er den nächsten Tankbuster genommen hat und du wieder sicher bist. Option, ab Werk an.
- **Schutzmechaniken mit Auslöser und die Heilung:** Geschützte Tanks sind nachrangige, nicht ausgeschlossene
  Heilziele. Unter Living Dead hält RSR Heilung zurück, solange der Tod noch rechtzeitig kommt (Option, ab Werk aus);
  mit der Option aus wird der Träger geheilt wie ein Ungeschützter, weil sein Fall auf 0 Walking Dead ist und kein
  verschonter Treffer. Für The Blackest Night gibt es keine Rückhaltung.

## Anforderungen und tragende Annahmen

Jede Regel dieses Konzepts, die ins Spielgeschehen eingreift, mit ihrer Herkunft, dem prüfbaren Kriterium, dem Ort im
Konzept, dem Beleg und dem Weg, auf dem eine Sitzung sie bestätigt oder widerlegt. „Statisch“ heißt: am Quelltext
geprüft, nicht im Spiel beobachtet; „Modell“: gegen ein Modell der Regel, nicht gegen den Code. Die Zeilen stehen in
`DefenseTrace.log`. Die Zielwahl, die Geschützte nachrangig stellt, trägt Konzept 07
(„Geschützte zuletzt: das Vorzeichen der Schutzprüfung“).

*Gemessener Tankbuster* (Ort: „Gemessener Tankbuster: das geringste Mittel“ und seine Unterabschnitte):

| # | Vorgabe | prüfbares Kriterium | Ort | Beleg | Messweg |
|---|---|---|---|---|---|
| P1 | Das geringste notwendige Mittel; die Unverwundbarkeit ist „mit kanonen auf spatzen schießen“, wenn es anders auch geht (seine Vorgabe, „Seine Angaben“) | solange ein Bündel reicht – den Tank über `HealthForDyingTanks` lässt –, dessen Glieder bis zum letzten GCD noch gedrückt werden können, wird die Unverwundbarkeit nicht geplant; unter den Bündeln das billigste nach der Abklingzeit des Verbrauchten | „Die Zustände je Wirken“, Invariante 1; „Die Rechnung“, Punkt 4 | Modell `tankbuster_model.py` | „tankbuster plan for … : …, leaving …% against …%“ |
| P2 | Reicht „alles“ nicht, nur die Unverwundbarkeit (Entscheidung D1, 12.10.2026) | steht eine Unverwundbarkeit über H_I oder ist sie für das Wirken gedrückt, geht für es aus keinem Pfad eine Minderung hinaus | Invariante 2 | Modell | „the invulnerability already covers it, nothing else“ |
| P3 | „Alles“ nur, wenn die Unverwundbarkeit nicht verfügbar ist (seine Präzisierung) | Z4 nur ohne überlebendes Bündel und ohne verfügbare Unverwundbarkeit; eine Ablehnung beim Druck macht nie Z4 | „Die Zustände je Wirken“ | Modell | „nothing survives it and no invulnerability, everything goes (…)“ |
| P4 | Externe Effekte mitbewerten (sein Hinweis); ohne Risiko (seine Vorgabe) | P rechnet jede Minderung, die bis H_S steht, B jede Barriere, die bis H_S steht; erhoffte Heilung zählt nicht; die Summe der Serie, nicht ihr größter Treffer | „Die Rechnung“, Punkte 1 und 2, „Ohne Risiko“ | Modell (O12) | „tankbuster coming at you: … takes …% … you have …%“ |
| P5 | Sicherheit vor Sparsamkeit (Rangordnung) | das Zurückhalten trifft nie Heilung, Hilfe für andere, nach außen wirkende Flächenabwehr und das Befohlene; kein Glied geht vor seinem Fenster; fehlt im letzten GCD eines, endet das Zurückhalten | Invarianten 3 und 4; „Das Zurückhalten“ | Modell (Selbsttest) | Ablehnung „HeldForTheInvulnerability“ |
| P6 | Unverwundbarkeit nach dem Tod und „alles“ nach dem Schadenseingang bringen nichts (seine Hinweise, 12.10.2026) | kein Druck einer Minderung des Plans kommt nach dem Snapshot an; ein Bündel nur, wenn seine ungedrückten Glieder in die Druckplätze bis zur Frist passen | „Spielerweite Sperre und Frist“ | Modell (O10, O11) | „round trip … s“; Plan-Zeile mit den Druckplätzen |
| P7 | Hilfe für andere gegen den eigenen Bedarf: Triage (D2, D3) | eine Hilfe, die ein gebrauchtes Glied verbraucht, wartet, außer das Mitglied gewinnt die Triage | „Andere Pfade, die dem Plan ein Glied nehmen“ | Modell (Selbsttest) | Ablehnung „TakesWhatTheTankbusterPlanNeeds“ |
| P8 | Ein Patch nimmt dem ersten Cast nicht die Abwehr (seine Entscheidung A451) | ist der Wert in der laufenden Spielversion nicht bestätigt, hält der Plan nichts neben sich zurück | „Das Zurückhalten“, Punkt „Wert nicht bestätigt“ | statisch | keiner |
| P9 | Sicherheit vor Schaden, gewichtet mit der Wahrscheinlichkeit (Spielweise) | ein Marker ohne Wirken wird mit dem dort zuletzt gemessenen Treffer geplant; zurückgehalten nur unter der geplanten Unverwundbarkeit | „Ein Marker ohne Wirken“ | Protokoll vom 23.10.2026 | „tankbuster coming at you (learned from the marker on you)“ |

*Abwehr ohne Messung, im Pull und ohne Heiler:*

| # | Vorgabe | prüfbares Kriterium | Ort | Beleg | Messweg |
|---|---|---|---|---|---|
| U1 | Sicherheit vor Schaden, gewichtet; die Linie ist seine Haltung (Einstellung) | hat allein der Pull die Einzelabwehr geöffnet, gehen große Minderung, Schutzwall, Reflexion, Abtausch und die mittleren Abklingzeiten erst, wenn die Gesundheit beim gemessenen Verlauf innerhalb ihrer Wirkdauer unter die eingestellte Linie fiele; ein bekannter Tankbuster, eine Tankbuster-Vorhersage von BossModReborn, sein Befehl und die kritische Klasse heben die Rückhaltung auf | „Die Abwehr im Pull“ | Modell `tank_pull_defense_model.py` | keiner; die Selbstkorrektur der Zeit bis zum Tod (`ScoreTtkForecast`) steuert nach |
| E1 | Sicherheit vor Schaden; sein Protokoll vom 01.10.2026 (große Minderung zu spät, beide auf einen Tankbuster) | vor einem vorhergesagten, markierten oder gewirkten Tankbuster ohne Messung fällt die große Minderung oder Schutzwall vor den kurzen, nicht beide | „Die große Minderung zuerst“; „Je vorhergesagtem Tankbuster eine große Minderung oder Schutzwall“ | Protokoll vom 01.10.2026; The Balance | keiner |
| E2 | Strecken statt verdoppeln, solange die Gruppe hält (sein Grundsatz, Konzept 08, „Wozu die Aussetzbedingungen da sind“) | nach Reflexion oder dem Gruppenwerkzeug wartet das andere, solange das erste wirkt, außer der angekündigte Treffer nimmt mindestens, was ein großer Schild schluckt, oder ein Mitglied steht in Gefährdungsklasse 1 oder käme dorthin | „Reflexion und Gruppenwerkzeug wechseln sich über eine Folge von Raidwides ab“ | Protokoll vom 01.10.2026 | keiner |
| O1 | Ohne Heiler den eigenen Tod hinauszögern (Konzept 08, „Ohne Heiler: den eigenen Tod hinauszögern“) | ohne lebenden Heiler entfallen Pull-Rückhaltung und die Reserve des Plans; unter einer Unverwundbarkeit bleibt zurückgehalten | „Ohne Heiler: der Tank“ | Modell `tank_pull_defense_model.py` | keiner |
| M1 | Sicherheit vor Schaden | erreicht gemeldeter, noch nicht zugefügter Schaden die LP, gehen Holmgang oder Totenerweckung vor jeder anderen Notfähigkeit; Heiliger Boden und Meteoritenfall nicht | „Ein gemeldeter Treffer, der tötet“ | 690 Treffer, Mitschnitte 25.10.–05.11.2026; Treffer nach dem Druck, Dezember 2026 | Entscheidungszeile mit gemeldetem Schaden und LP; je Sitzung die wachsende längste Wartezeit |

*Hilfe für andere* (Krieger und alle Tanks):

| # | Vorgabe | prüfbares Kriterium | Ort | Beleg | Messweg |
|---|---|---|---|---|---|
| W1 | Urflackern nach seinen Kriterien (seine Vorgabe, 29.09.2026) | Urflackern geht an ein anderes Mitglied nur, wenn der Krieger keinen Bedarf (a), (b) oder (c) hat oder das Mitglied die Triage gewinnt | „Krieger: Urimpuls für sich oder Urflackern für andere“, „Die Triage: wer verzichtet, wenn beide es brauchen“ | statisch | keiner |
| W2 | Auf wen: nach Gefährdung, bei gleicher Heiler vor Tank vor Schadensausteiler (dieselbe Vorgabe) | „Most in danger of dying first …“ (`ByDanger`) wählt wie die Heilzielwahl | „Bewertung nach seinen Kriterien“, „Auf wen?“ | statisch | keiner |
| W3 | Sicherheit vor Sparsamkeit (Rangordnung; D2) | Abschütteln wartet, solange es ein gedrücktes oder gebrauchtes Glied aufhöbe, außer der gemessene Raidwide tötet einen Heiler oder mehr als ein Mitglied | „Andere Pfade, die dem Plan ein Glied nehmen“, K1 | Modell (Selbsttest) | keiner |
| F1 | Sicherheit vor Schaden, gewichtet mit der Wahrscheinlichkeit | ein Marker oder ein bekannter Tankbuster auf einem anderen Mitglied lenkt die Hilfe jedes Tanks und die Einzelabwehr der Heiler auf es | „Hilfe für das Ziel eines Tankbusters“ | Protokoll vom 25.10.2026 | „single defence -> Intervention … on <Mitglied>“, je Aktion |
| F2 | Unter einer Unverwundbarkeit keine Hilfe (sein Vorschlag, 04.10.2026); das geringste Mittel | unter „Spend only …“ keine Hilfe für ein Mitglied, das jeden gewirkten Tankbuster über den Einschlag hinaus unverwundbar nimmt, und keine für einen gemessenen Tankbuster, der weniger nimmt als ein großer Schild und die Schwelle der Einzelheilung lässt | „Hilfe für das Ziel eines Tankbusters“, „Zielwahl“ | statisch | „tankbuster help held: … takes …% of max HP and leaves …%“; Ablehnung „NoTankbusterHereNeedsIt“ |

*Tankbuster-Marker* (Ort: „Tankbuster-Marker: Erkennung und Negativliste“):

| # | Vorgabe | prüfbares Kriterium | Ort | Beleg | Messweg |
|---|---|---|---|---|---|
| N1 | Negativliste im Spiel aufbauen, wenn ein Marker nachträglich als Tankbuster widerlegt ist (seine Vorgabe, 27.09.2026) | ein Marker, auf dessen Markierten bis zum Ende der Beobachtung keine gegnerische Aktion trifft, steht danach für Gebiet, Boss und Spielversion auf der Liste – hat RSR einen Treffer nach ihm gelernt, erst beim zweiten Mal in Folge (A1322) –, und die Erkennung überspringt ihn; ein späterer Treffer im Fenster nimmt ihn heraus | „Negativliste“, Punkte „Beobachtung“ bis „Wann eine Beobachtung endet“ | A189, A211, A334, A340; Protokoll vom 23.10.2026 | teilweise: eine Pfadzeile nennt einen gelisteten Marker in ihren Quellen als „tankbuster marker (falsified)“ (`DescribeDefenseSources`); das Listen selbst und das Herausnehmen schreiben keine Zeile |
| N2 | Sicher speichern, „nicht das gleiche debakel wie mit schadenstabelle bei aoe“ (dieselbe Vorgabe) | nie geschrieben, wenn nicht geladen; atomar über eine Temporärdatei; eine unlesbare Datei beiseitegelegt; geschrieben nur eine im Spielthread gezogene Kopie | „Negativliste“, Punkt „Speicherung“ | A224 (statisch) | keiner |

*Tankwechsel* (Ort: „Tankwechsel nach einem Tankbuster: Geteiltes Leid auf den anderen Tank“ und
„Die andere Seite: den Gegner einem Co-Tank in Gefahr abnehmen“):

| # | Vorgabe | prüfbares Kriterium | Ort | Beleg | Messweg |
|---|---|---|---|---|---|
| T1 | Geteiltes Leid nach einem Tankbuster, der dich in Gefahr lässt (sein Vorschlag, 04.10.2026, als Option geprüft) | Geteiltes Leid auf den anderen Tank nur, wenn die Bedingungen 1 bis 5 zutreffen | Bedingungen 1 bis 5 | statisch | „tank swap (…) -> Shirk“; „tank swap held: …“; Ausgang „moved the enemy“ oder „did not move“ |
| T2 | Ist die Unverwundbarkeit bereit, kein Wechsel (seine Präzisierung) | Bedingung 3 | Bedingung 3 | statisch | „tank swap held: …“ mit Grund |
| T3 | Zurück erst nach Debuff und kritischem Zustand, wenn die Unverwundbarkeit bereitsteht und der andere Tank einen Tankbuster genommen hat (seine Vorgabe und Präzisierungen) | Zurückholen nur nach einem eigenen Geteilten Leid und erst, wenn der andere Tank einen Tankbuster genommen hat und du nicht mehr in Gefahr bist; auf die Unverwundbarkeit („am besten“) wartet es, solange der andere Tank den nächsten Tankbuster nicht mit Verwundbarkeit nähme | „Zurückholen“ | statisch | „tank swap back waits: …“; „tank swap back (…) on … -> Provoke“ |
| T4 | Kein Zurückgeben an einen Tank in Gefahr (sein Hinweis, 04.10.2026) | Bedingung 5; die automatische Herausforderung ruht, solange du in Gefahr bist | Bedingung 5; „Kein Zurückholen, solange du in Gefahr bist“ | statisch | „tank swap held: …“ |
| T5 | Den Gegner einem Co-Tank in Gefahr abnehmen, B, C und D (seine Entscheidung, 17.10.2026; Option ab Werk an nach seiner Vorgabe vom 29.09.2026) | Übernahme nach Rettung, B oder D, nicht in den Fällen unter „Nicht“ | „Die andere Seite: den Gegner einem Co-Tank in Gefahr abnehmen“ | statisch | „take over … (…)“, „took … over from …“, „take-over held“, „take-over did not move …“, „take-over undone“ |

*Schutzmechaniken mit Auslöser* (Ort: „Schutzmechaniken mit Auslöser und die Heilung“):

| # | Vorgabe | prüfbares Kriterium | Ort | Beleg | Messweg |
|---|---|---|---|---|---|
| L1 | Stufe 1 vor Stufe 2 (Rangordnung) | mit `WithholdHealingForLivingDead` an keine Heilung des Trägers im Todesfenster; es endet zwei GCDs vor Ablauf, außer der Träger steht auf oder unter `HealthForDyingTanks` und ihn greift noch jemand an oder eine Fläche kommt (A1325) | „Living Dead ist ein Zeitproblem, kein Zustandsproblem“; „Die Living-Dead-Rückhaltung“ | Fallmatrix, statisch | keiner |
| L2 | Wer die Heilmenge für Phase 2 nicht aufbringen kann, darf den Weg über den Tod nicht einschlagen (Rangordnung) | Fall 1b: ohne gesicherte Heilkapazität keine Rückhaltung | „Lagen und richtige Handlung“, Fall 1b; „Die Living-Dead-Rückhaltung“, *Fall 1b* | Messung an drei Walking Dead, statisch (A1324) | Zeile „living dead: healing goes on“ mit Grund |
| L3 | Walking Dead: am Anfang nur leicht mit einem HoT unterstützen, voll erst, wenn der Timer ausläuft oder er es nicht schafft (seine Vorgabe, 25.09.2026) | solange `WalkingDeadCarriedBySelfHeal` gilt, nimmt ihn keine Heilaktion ohne HoT als Ziel; volle Unterstützung bei einem der Auslöser der Tabelle | „Phase 2: Walking Dead“ | Wirktext 3638; statisch | keiner |
| L4 | Mit der Option aus wird der Träger geheilt wie ein Ungeschützter (A306) | `IsUnprotectedForHealing` zählt Living Dead mit der Option aus nicht als Schutz | „Die Living-Dead-Rückhaltung“, „Der Hebel ist die Option, nicht der Grenzwert“ | statisch | keiner |

**Tragende Annahmen.** Jede trägt eine Regel; was geschieht, wenn sie nicht stimmt, und welcher Lauf es zeigt:
- *Höchstwert der Tabelle (P1–P4):* Der höchste gemessene Treffer einer Aktion sagt den nächsten nicht zu klein voraus.
  Stimmt sie nicht, reicht ein knappes Bündel nicht, und der Tank fällt unter die Linie; die Notschwelle zieht dann die
  Unverwundbarkeit, die ein Treffer von über der Linie überspringen kann. Die Tabelle hebt ihren Wert mit dem Treffer.
  Lauf: Plan-Zeile „leaving …% against …%“ gegen den Treffer im Mitschnitt.
- *Snapshot und Zufügen (P6, M1):* Eine Minderung zählt, wenn sie vor dem Snapshot beim Server ist; Holmgangs
  Untergrenze zählt beim Zufügen, Heiliger Boden und Meteoritenfall zählen es nicht; für Totenerweckung folgt es aus dem Wirktext („Mechanik (Belege)“). Stimmt sie
  nicht, geht ein Druck an der Frist ins Leere oder Totenerweckung über die Meldung kommt zu spät. Lauf:
  „round trip … s“ und die Entscheidungszeile der Meldung gegen das Zufügen im Mitschnitt.
- *Gemeldeter Treffer (M1):* Die Unverwundbarkeit, nach der Meldung gedrückt, ist vor dem Zufügen beim Server (Median
  0,58 s, kürzest 0,18 s); ihr Status steht mit der Aktion, nicht erst nach deren Verzug. Stimmt sie nicht, kostet die Regel nichts außer dem Druck; der Tank fällt wie ohne sie.
- *Ein Debuff auf dem Boss mindert auch den Treffer seines Helfers (P4):* belegt an 27 Mitschnitten für Helfer mit dem
  Namen genau eines anvisierbaren Gegners (Konzept 08, „Gegner-Debuffs am Tankbuster und am Raidwide“); für jeden anderen
  Helfer zählt kein Debuff.
- *Ziel eines Wirkens (F1, T5):* Ein gezieltes Wirken trifft das Ziel, das es beim Wirkbeginn hatte (BossModReborn,
  Gemeinschaftsquelle). Stimmt sie nicht, geht die Hilfe an den Falschen, und eine Übernahme nach B lenkt den Treffer
  nicht um; „take-over did not move …“ zeigt es, und für diesen Gegner gibt es dann keine Übernahme mehr.
- *Wen sein Ziel anvisiert, der bekommt den Tankbuster (W1):* Schluss, nicht belegt. Stimmt sie nicht, hält der Krieger
  Urflackern für einen Treffer, der den anderen Tank trifft („Grenzen“ unter
  „Krieger: Urimpuls für sich oder Urflackern für andere“); kein Lauf zählt das.
- *Feindseligkeit (T1):* `UIState.Hate` nennt die Feindseligkeit je Mitglied relativ zur Spitze (FFXIVClientStructs,
  Gemeinschaftsquelle). Stimmt sie nicht, bewegt Geteiltes Leid den Gegner nicht; „did not move“ hebt das nötige
  Verhältnis für den Rest des Kampfs.
- *Geste des Co-Tanks (T5, D):* Sein Geteiltes Leid auf dich kommt als eigener Effektsatz an. Belegt an
  fremden Spielern: In den 29 Mitschnitten vom 01. bis 24.12.2026 steht jedes der 39 Geteilten Leid als eigene Zeile mit
  Wirkendem, einem Ziel und einem Effekt, und RSR liest dieselbe Meldung des Servers (`Watcher`). Eines auf dich selbst kam
  darin nicht vor; dann schreibt die Spur „… shirked to you“.
- *Linie der Rückhaltung (L1):* Unter `HealthForDyingTanks` ist der Fall auf 0 die wahrscheinliche Fortsetzung, darüber
  nicht. Stimmt sie nicht, steht der Träger nach dem Ablauf bis zu zwei GCDs ungeheilt („Grenzen der Living-Dead-Regel“,
  Absatz zum Vorlauf unter der Linie); kein Lauf zählt das.
- *Kurs in Phase 2 (L3):* Der Gesundheitsanstieg seit Beginn des Fensters unterschätzt die aufgenommene Heilung. Stimmt
  sie, kommt die volle Unterstützung eher zu früh; stimmt sie nicht, zu spät, und er kann bei Ablauf von Walking Dead
  sterben.
- *Modelle (U1, O1):* Schaden je Gegner, Heiler nach Vorausschau, Pullmischung und Bosswerte sind ohne Quelle; die
  Richtung hielt in allen gerechneten Fällen („Grenzen“ der beiden Abschnitte).
- *Marker ohne Treffer im Fenster (N1):* Ein Tankbustermarker, auf dessen Markierten bis zum Ende der Beobachtung keine
  gegnerische Aktion trifft, kündigt in diesem Gebiet keinen Tankbuster an. Stimmt sie nicht – der Treffer kommt nach
  dem Fenster („Wie lange ein Marker gilt“ unter „Tankbuster-Marker: Erkennung und Negativliste“, *Restrisiko*) oder zwei
  einmalige Fehlschläge folgten aufeinander –, fehlt dem Markierten bei den nächsten Auftreten die Abwehr, die nur am
  Marker hängt. Lauf: keiner zählt es.
- *Je Gebiet (N1):* Derselbe Markerpfad kann in einem Kampf einen Tankbuster ankündigen und in einem anderen keinen
  Treffer auf dem Markierten; ein solcher Kampf ist nicht belegt. Die sechs Wechsel zwischen bestätigt und verworfen in
  seinen Protokollen vom 23.10.2026, mit denen die Teilung eingeführt wurde (A338), hatten andere Ursachen: Treffer
  unsichtbarer Helfer, die ungelesen blieben (A334), und die zweite Beobachtung desselben Markers nach seinem Treffer
  (A340). Stimmt die Annahme nicht, kostet die Teilung nur, dass ein falscher Marker bei jedem Boss einmal gelernt
  wird: je Boss eine überflüssige Abwehr beim ersten Auftreten. Lauf: keiner zählt es.

**Falsifikation je Regelgruppe.** Je drei Hypothesen: *Kein Defekt* (ohne die Regel ginge nichts schief), *Option
falsch* (eine andere wäre besser), *ausgeliefert, und nichts ändert sich – warum?*
- *Gemessener Tankbuster.* Kein Defekt: widerlegt – ohne Plan ginge gegen einen tödlichen gemessenen Treffer nur die
  Staffel, und die Unverwundbarkeit käme erst unter der Linie, die er von voller Gesundheit überspringt; eine
  Unverwundbarkeit bei jedem Tankbuster wäre schädlich (sein Hinweis, 04.10.2026). Option falsch: billig nach der
  Abklingzeit des Verbrauchten ist meine Lesart von „geringstes notwendiges Mittel“, nicht seine Regel („Die Rechnung“,
  Punkt 4); sie berührt nur Stufe 3, weil jedes Bündel über die Linie führen muss – hält als Annahme. Nichts ändert
  sich: beim ersten Wirken einer Aktion, ohne Messung, mit beiden Optionen aus, neben einem zweiten Wirken oder einer
  BossModReborn-Vorhersage vor ihm hält der Plan nichts zurück; die Plan-Zeilen zeigen, wo er greift.
- *Pull.* Kein Defekt: widerlegt – im Modell ohne Rückhaltung 10,5 statt 2,2 Tote je 100 Läufe im Grundfall (Tabelle unter „Die Abwehr im Pull“). Option falsch: eine
  höhere Linie kostet Tote (30 % gegen 25 %: 3,9 ± 0,8 je 100 Läufe über die vier Fälle), eine tiefere spart keine und kostet den Heiler GCDs („Die Linie“ unter
  „Die Abwehr im Pull“). Nichts ändert sich: an einem Boss mit bekanntem Tankbuster fällt, was bereit ist, eine zur Zeit; die Rückhaltung wirkt nur in Pulls.
- *Ohne Messung.* Kein Defekt: widerlegt – sein Protokoll vom 01.10.2026 zeigt Treffer von 85 % ohne Abwehr nach
  Tankbustern mit beiden großen. Option falsch: ein Treffer nahe der Maximalgesundheit braucht beide; ohne Messung kennt
  RSR die Höhe nicht, der Rückfall ist die Unverwundbarkeit über die Meldung. Nichts ändert sich: ohne Vorhersage
  greifen die Zweige nicht, dann fällt eine zur Zeit („Ohne Vorhersage: eine zur Zeit“).
- *Ohne Heiler.* Kein Defekt: widerlegt – im Modell lebt der Tank am Boss nach dem Heiler gut ein Viertel länger, ohne
  Tankbuster gut ein Drittel; im großen Pull ändert sie fast nichts (100 statt 101 Tote in 400 Pulls).
  Option falsch: stirbt der Heiler vor dem ersten Tankbuster und sagt kein Modul ihn voraus, findet der erste weniger
  bereit (66,7 statt 80,5 s), noch über dem Wert ohne die Regel. Nichts ändert sich: solange ein Heiler lebt.
- *Gemeldeter Treffer.* Kein Defekt: widerlegt – ein Treffer, der die Notschwelle in einem Schritt überspringt, tötet
  ohne die Regel („Im Kampf“ unter „Ein gemeldeter Treffer, der tötet“). Option falsch: ein kürzeres eigenes Mittel trüge
  einen kleinen Überschuss – widerlegt, es landet im Median erst mit dem Treffer („Warum kein kürzeres Mittel“). Nichts ändert sich: unter einer Animations- oder
  Fertigkeitensperre, oder wenn der Druck nach dem Zufügen ankommt – tragende Annahme.
- *Urflackern.* Kein Defekt: widerlegt – ohne Zurückhaltung ginge Urflackern an ein Mitglied, während der Krieger
  Urimpuls für einen angekündigten Tankbuster braucht (seine Vorgabe). Option falsch: ein kritischer Schadensausteiler
  sollte gegen (a) gewinnen; er gewinnt, solange der Krieger nicht selbst kritisch ist. Nichts ändert sich: fällt
  Urimpuls nicht vor dem Tankbuster („single enemies“ aus), greift nur (b).
- *Hilfe für das Ziel eines Tankbusters.* Kein Defekt: widerlegt – ohne die Regel erreichte keine Hilfe gezielt das Ziel
  („Im Kampf“ unter „Hilfe für das Ziel eines Tankbusters“). Option falsch: Hilfe für einen kleinen Tankbuster kostet
  Ressourcen; die Größenregel hält sie zurück, sobald er gemessen ist. Nichts ändert sich: ein Tankbuster ohne Marker,
  auf den Wirkenden selbst gewirkt oder nie gemessen, wird nicht erkannt.
- *Tankwechsel.* Kein Defekt: offen – die zwei Treffer von 85 % am 01.10.2026 kamen ohne bereite Minderung, das ist
  geschlossen, nicht gemessen; wie oft der Fall vorkommt, zählen die Zeilen „tank swap (…) -> Shirk“. Option falsch: die
  Herausforderung des Co-Tanks wirkt sicherer, aber die drückt der andere Spieler; seine Seite trägt
  „Die andere Seite: den Gegner einem Co-Tank in Gefahr abnehmen“. Nichts ändert sich: spielt der Co-Tank ohne Haltung
  oder liegt er unter der Hälfte deiner Feindseligkeit, wirkt die Regel nicht; in Allianzraids ist der andere Tank nie
  erreichbar.
- *Living-Dead-Rückhaltung.* Kein Defekt: widerlegt – ohne sie heilt die Heilung den Träger aus dem Auslöser (Zeile 1
  der Lagen). Option falsch: für die Lagen ohne gesicherte Heilmenge widerlegt – dort hält die
  Regel nicht zurück (Fall 1b, A1324); ein Rest bleibt, wo er nach dem Tod nicht mehr zuschlagen kann, deshalb ab Werk
  aus. Nichts ändert sich: mit der Option aus, bei Flächenheilung
  und bei fremden Rotationen mit eigener Zielwahl.
- *Phase 2: Walking Dead.* Kein Defekt: widerlegt – ohne Sperre gingen große Heilungen auf den Träger, während er sich
  selbst trägt (seine Vorgabe). Option falsch: der Kurs unterschätzt die Heilung; die Freigabe kommt eher zu früh, die
  sichere Richtung. Nichts ändert sich: Rotationen, die ihr Heilziel selbst wählen, sehen die Sperre nicht („Grenzen“
  unter „Phase 2: Walking Dead“).
- *Negativliste der Marker.* Kein Defekt: hält für die Mitschnitte – in 29 Mitschnitten gibt es keinen Marker ohne
  Tankbuster, für den die Liste eine Abwehr spart („Was die Mitschnitte zeigen“); sie bleibt für Kämpfe, die dort fehlen
  (seine Vorgabe). Option falsch: widerlegt – ein echter Tankbuster käme nur auf die Liste, wenn sein Treffer bei lebenden
  Gegnern ausbleibt, und bei einem Marker, dem im Gebiet schon einer folgte, erst nach zweimal in Folge (A1322, A1632). Nichts ändert sich: Wo jeder
  Marker einen Treffer ins Fenster bringt, bleibt die Liste leer; einen Tankbuster ohne Marker berührt sie nicht.

## Rangordnung

Alles Folgende ist an dieser Ordnung zu messen. Sie ist **lexikographisch**: Eine
nachrangige Stufe darf eine vorrangige nie aufwiegen, gleich wie groß ihr Betrag
wäre.

1. **Das Überleben des Tanks.**
2. **Die Mitnahme positiver Effekte** — Dark Arts, Catharsis, die Selbstheilung von
   Walking Dead.
3. **Die Vermeidung unnötiger Aktionen** — verbrauchte oGCDs, MP, Cooldowns.

**Das Maß für „unnötig" auf Stufe 3 ist die Größe des Treffers, nicht das Gefühl.** Vorgabe des Auftraggebers,
ausgeschrieben in `08-mitigation-synergy.md` („Die Antwort auf einen eingehenden Treffer"): Gesucht ist Deckung in Höhe
des Treffers, gemessen an dem, den er trifft: bei einem Flächentreffer am schwächsten Mitglied, bei einem Tankbuster am
Tank. Ein Zehn-Prozent-Tick rechtfertigt keine große Barriere, ein Treffer oberhalb der vollen Gesundheit dagegen
Barriere **und** Minderung zusammen. Stufe 1 bleibt davon unberührt: Wo das Überleben in Frage steht, entscheidet nicht
die Sparsamkeit.

Daraus folgt die tragende Vorbedingung: **Jede Rückhaltung wird erst geprüft, wenn
Stufe 1 gesichert ist.** Eine Rückhaltung, die einen Effekt der Stufe 2 sichern
will, ohne vorher Stufe 1 zu prüfen, ist die verbotene Aufwiegung. Am schwersten
bei Living Dead: Der Verzicht auf Heilung führt planmäßig in Walking Dead, wo das
Überleben an kumulierter Heilung in Höhe der **vollen maximalen HP** hängt. Kann
der Heiler die nicht aufbringen, tauscht der Verzicht sicheres gegen unsicheres
Überleben.

Eine Lesart bleibt ausgeklammert: „Überleben des Tanks" gilt hier als Vorrang *innerhalb* der Frage, ob eine
Tank-Schutzmechanik respektiert wird — nicht als genereller Vorrang des Tanks vor der Gruppe. Wen die Heilung zuerst
trifft, ordnet die Zielwahl nach Gefährdung (Konzept 07, „Die Rangfolge der Zielwahl“).

## Gemessener Tankbuster: das geringste Mittel

**Sachstand:** Für einen gewirkten Tankbuster, dessen Höhe die Tankbuster-Tabelle kennt (Konzept 13, „Die Tankbuster-Tabelle“), plant RSR je
Durchlauf das billigste Bündel eigener Minderungen, mit dem der Tank den Treffer übersteht. Die Unverwundbarkeit
kommt nur, wenn kein Bündel reicht. „Alles" geht nur hinaus, wenn auch sie nicht verfügbar ist. Was der Plan nicht
braucht, hält RSR auf allen Pfaden zurück. Ein Marker ohne Wirken wird mit dem dort zuletzt gemessenen Treffer
geplant, ohne Zurückhalten außer unter der Unverwundbarkeit (Abschnitt „Ein Marker ohne Wirken"); beide
Einstellungstexte nennen das. Zwei Optionen, ab Werk an:
- „Spend only the mitigation a measured tankbuster needs": Minderungsdrücke und Zurückhalten; Tanks und Heiler.
- „Use the invulnerability before a tankbuster nothing less survives": die Unverwundbarkeit vor dem Treffer; nur Tanks.

Die Regel sitzt auf der Stufe Tanks: Die Rechnung ist für alle vier gleich, die Aktionen liest sie aus den Wirktexten.
Die Hilfe für andere – Einzelabwehr der Heiler, Hilfe der Tanks – sitzt in der zentralen Zielwahl, für alle, die
helfen (Abschnitt „Hilfe für das Ziel eines Tankbusters", A373); Damage Dealer betrifft sie nicht.
- Erkennung in `TankbusterForecast`: Sie liest keine Option und wählt keine Aktion. Sie liest die Casts aller Gegner,
  auch unsichtbarer Helfer, die einen gelisteten oder gemessenen Tankbuster auf ihn wirken (`DataCenter.AreaCasters`,
  A303), nicht nur anvisierbare Gegner.
  - Dazu ein Cast, den die Tabelle nur als Wirken eines Gegners auf sein eigenes Ziel kennt (A452), wenn ein
    anvisierbarer Gegner, der ihn angreift, ihn auf ihn wirkt. Für ihn plant RSR wie für jeden gemessenen, hält aber
    nichts weiter zurück, außer unter einer geplanten Unverwundbarkeit (`Cast.Announced`): Im Pull ist er jeder
    Trash-Zauber auf den Tank, und der Rest der Abwehr ist für die Schläge der anderen. Das Protokoll schreibt „(known
    only as a cast at you, nothing else held)". Der Text von „Spend only the mitigation a measured tankbuster needs"
    nennt es.
  - Dazu ein Cast eines gelisteten oder gemessenen Tankbusters, der auf kein anderes Gruppenmitglied gerichtet ist – auf den Wirkenden selbst, auf den
    Boden –, während ein Tankbuster-Marker auf ihm steht, der nicht als falsifiziert gelernt ist (A308). Viele Kämpfe
    markieren den Tank und lassen Boss oder Helfer ohne Ziel wirken. Einmal ihm zugerechnet, bleibt der Cast seiner,
    solange er läuft, auch wenn der Marker die Warteschlange verlassen hat; ein neuer Cast derselben Aktion (Wirkzeit
    springt zurück) braucht den Marker wieder. Ein Cast auf ein anderes Mitglied ist dessen Tankbuster.
  - Das Protokoll schreibt solche Casts als „tankbuster coming at you (by the marker on you)".
- Entscheidung in `CustomRotation_Tankbuster.cs`: `UpdateTankbusterPlan` (je Durchlauf), `TankbusterPlanAbility`
  (Ausführung, Fähigkeiten-Slot 11, Konzept 03, „B · Die Slot-Kette (identisch für jeden Job)“), `HoldDefenceForTankbuster` (Zurückhalten über `IBaseAction.HoldDefenceOnSelf`,
  Gatter in `BaseAction.CanUse`, Ablehnung „HeldForTheInvulnerability").
- Für Heiler: `StateUpdater.ShouldAddDefenseSingle` (Unverwundbarkeit); die Hilfe für andere nach der Größe des
  gemessenen Treffers in `TankbusterHelp`, gelesen von `ActionTargetInfo` und `BaseAction.CanUse`.

### Seine Angaben

- *Hinweis (04.10.2026):* Ob ein Tankbuster tödlich ist, lässt sich ohne den erwarteten Schaden nicht sagen – erst nach
  dem Einschlag oder aus Erfahrungswerten. Eine Unverwundbarkeit bei jedem Tankbuster wäre schädlich. Die
  Erfahrungswerte liefert die Tankbuster-Tabelle.
- *Vorschlag (04.10.2026), geprüft und übernommen:* „rein ökonomisch … für einen tankbuster, welcher 100% tödlich ist,
  nur noch invul nimmt und alle anderen schilde, debuffs und mitigations wegläßt" – „das war der sinn der idee."
- *Präzisierung:* „ich habe nie gesagt, dass bei tankbustern nur eine große minderung erlaubt ist."
- *Vorgabe:* „wenn klar ist, dass man den tankbuster nur mit zwei aktuell verfügbaren (also nicht auf cooldown)
  minderungen überleben kann, dann sollte man diese auch bei verfügbarkeit nutzen. gerade dann, wenn invul
  aufgebraucht ist. und selbst wenn invul verfügbar ist, gilt immer das geringste notwendige mittel und invul ist
  ‚mit kanonen auf spatzen schießen'. manchmal absolut notwendig, manchmal das mittel zweiter wahl, wenn es anders
  auch geht (aber dann ohne risiko)."
- *Hinweis:* Externe Effekte sind mitzubewerten – ein Debuff eines anderen auf dem Boss, der beim Einschlag noch
  wirkt; ein großer Heilerschild auf dem Tank, der beim Einschlag noch steht.
- *Präzisierung zu „alles":* „nicht invul und dann noch zusätzlich buffs, sondern alles raushauen, wenn invul nicht
  verfügbar ist, alle buffs zusammen aber eigentlich nicht reichen, aber man hofft, dass irgendjemand anderes noch
  einen debuff oder ein schild raushaut."
- *Entscheidung D1 (12.10.2026):* „unverwundbarkeit ist die ultimative lösung … wenn tankbuster durch "alles" nicht
  überlebt werden kann, dann ist auf alles zu verzichten und nur unverwundbarkeit zu nehmen."
- *Hinweis (12.10.2026):* „wenn andere Dinge rausgehen können, dann kann es auch die unverwundbarkeit."
- *Entscheidung D2 (12.10.2026):* „es geht um das beste ergebnis für die gruppe."
- *Entscheidung D3 (12.10.2026):* „sichere option gegen unsicher tauschen ist für gruppe nicht unbedingt gut."
- *Hinweise (12.10.2026):* „unverwundbarkeit nach tod bringt nichts, "alles" nach schadenseingang bringt auch nix."

### Die Zustände je Wirken

Für das früheste gemessene Wirken c auf dich rechnet RSR in jedem Durchlauf neu, nur für Tanks und nur, wenn eine der
beiden Optionen an ist:

| Zustand | Wann | Was gedrückt wird | Was zurückgehalten wird |
|---|---|---|---|
| Z0 kein Plan | kein gemessenes Wirken auf dich, oder jede Fähigkeit ist über das Ende des Wirkens hinaus gesperrt | nichts | nichts; unter Heiligem Boden oder Meteoritenfall über den nächsten GCD: alles Bewertete auf dich |
| Z1 gedeckt | eine Unverwundbarkeit steht über H_I (Status oder eigener Druck; „Die Rechnung"); Totenerweckung ohne gesicherte Heilmenge und Holmgang ohne lebenden Heiler nur, wenn kein Bündel c übersteht („Totenerweckung und Holmgang als Deckung“) | nichts | alles Bewertete auf dich |
| Z2 Bündel S | das billigste Bündel S übersteht c, und seine ungedrückten Glieder passen in die Druckplätze bis zur Frist; S darf leer sein | jedes Glied von S in seinem Fenster, bis zur Frist | alles Bewertete auf dich außer S; ein Glied von S erst ab seinem Fenster; im letzten GCD nichts mehr, wenn ein Glied fehlt; nach der Frist nichts mehr |
| Z3 Unverwundbarkeit | kein Bündel übersteht c, unter einer nicht gemessenen Verwundbarkeit gerechnet mit der härtesten bekannten Verstärkung (Abschnitt „Tankwechsel nach einem Tankbuster: Geteiltes Leid auf den anderen Tank“, „Der zweite Treffer unter Verwundbarkeit“); sie ist einen GCD vor dem Einschlag verfügbar | sie, in ihrem Fenster; nach einer Ablehnung im nächsten Durchlauf neu | alles Bewertete auf dich, solange R > GCD |
| Z4 alles | kein Bündel, keine verfügbare Unverwundbarkeit | jedes verfügbare Glied in seinem Fenster bis zur Frist, das wertvollste zuerst | nichts |

- **Verfügbar** heißt für die Unverwundbarkeit: Option an, erlernt und freigeschaltet, aktiviert, auf der Leiste, über
  der TTK-Schwelle der Aktion und vor dem letzten GCD abgeklungen (`InvulnerabilityReadyBy`). Klingt sie erst im letzten GCD ab, läuft der
  Plan bis dahin als Z4 und drückt sie dann noch; sie rettet, und die schon gefallenen Minderungen sind der Preis. Das ist alles, was
  RSRs eigene Prüfung ablehnen würde und vorher feststeht.
- **Eine Ablehnung der Unverwundbarkeit beim Druck macht nie Z4.** Was sie im Spiel ablehnt – Stun, Amnesie –,
  lehnt jede andere Fähigkeit ebenso ab (Abschnitt „Mechanik (Belege)"). „Alles" könnte also auch nicht hinausgehen. Gälte das
  einmal nicht, endet das Zurückhalten im letzten GCD, und die anderen Pfade sind frei.
- **Ablehnung einer Minderung:** Lehnt `CanUse` ab, ohne dass Animationssperre, eigener Zauber oder eine Sperre jeder
  Fähigkeit (Stun, Amnesie) das erklärt, wird sie einen GCD lang nicht gedrückt. Für die Frage, ob ein Bündel reicht, zählt sie weiter, solange ihre Sperre vor dem
  letzten GCD endet; Bündel ohne abgelehnte Glieder gehen vor. Eine einmalige Ablehnung führt so nicht zur
  Unverwundbarkeit, eine, die bis zuletzt anhält, schon. Ablehnungen gelten je Wirken (eigene Nummer, auch bei zwei
  gleichen Wirken ohne Pause, erkannt am Zurückspringen der Wirkzeit).
- **Übergänge** ergeben sich aus den Tatsachen: Heilung hebt B (Z3 → Z2, solange die Unverwundbarkeit nicht gedrückt
  ist), Auto-Angriffe senken B (größeres S oder Z3), eine fremde Reflexion senkt P, ein gedrücktes Glied steht und
  fällt aus den Kandidaten. Fallen nach einem Bündel die LP, sodass keines mehr reicht, zieht der Plan die
  Unverwundbarkeit noch.

**Die Optionen im Einzelnen:** Ohne „Spend only …" drückt der Plan keine Minderung und hält nichts zurück; weil dann
niemand ein Bündel sicher drückt, zählt für Z2 nur das leere Bündel, also was schon steht oder gedrückt ist. Ein
Bündel, auf dessen Druck die Rotation nur hoffen kann, ist nicht „ohne Risiko". Ohne „Use the invulnerability …"
wird aus Z3 Z4.
- *„Spend only …“ aus, „Use the invulnerability …“ an* (A1635): Überstünde ein Bündel der bereiten Abwehr den Treffer, wartet die
  Unverwundbarkeit bis zum letzten GCD vor dem Einschlag. Bis dahin drückt die gewöhnliche Abwehr, was sie für einen angekündigten Tankbuster
  immer drückt; was dann steht, zählt, und reicht es, bleibt die Unverwundbarkeit. Der Einstellungstext verlangt das („nothing else ready survives“).
  Reicht kein Bündel, geht sie in ihrem gewöhnlichen Fenster.
  - *Im Kampf:* Ein Boss wirkt 5 s lang einen Tankbuster von 90 % auf einen Paladin mit 80 % LP; Schutzwall und die große Minderung sind bereit. Ohne das Warten
    öffnete das Fenster von Heiligem Boden mit dem Wirken selbst (7,5 s), und er ginge vor beiden, für 420 s. Mit ihm drückt die Abwehr die große
    Minderung, der Treffer nimmt 54 %, und Heiliger Boden bleibt.
  - *Preis:* Eine Betäubung in genau diesem letzten GCD lässt sie nicht mehr hinaus; der Plan mit „Spend only …“ an trägt dasselbe Risiko für sein
    letztes Glied.
  - *Verworfen:* so zu lassen – die Einstellung wäre nur mit der anderen zusammen richtig; das Bündel zählen zu lassen und gar nicht zu ziehen – drückt die Abwehr es
    nicht, stirbt er mit bereiter Unverwundbarkeit.
- *Die Schwelle der Zeit bis zum Tod* in den Einstellungen der Aktion steht für alle vier Unverwundbarkeiten ab Werk auf 0 und sperrt dann nichts. Wer sie setzt,
  sagt, dass er die Unverwundbarkeit für einen sterbenden Gegner nicht will: Stirbt das Rudel vorher, gilt Z4, die übrige Abwehr geht ganz auf den Treffer,
  und reicht sie nicht, stirbt er.

**Wann zurückgehalten wird:** nur mit „Spend only …" und nur, wenn c das einzige bekannte Wirken auf dich ist – kein
zweites Wirken auf dich, gemessen oder nicht, und keine BossModReborn-Vorhersage vor c (bei „Use BossModReborn's timeline for proactive mitigation", gleich
wie weit voraus). Ein Tankbuster-Marker auf dir, während c läuft, gilt als der von c. Z1 hält auch neben einem zweiten
Wirken zurück, wenn die Deckung über jedes Wirken reicht.

**Invarianten**, solange zurückgehalten wird (aus keinem Pfad):
1. Die Unverwundbarkeit wird nie geplant, solange ein Bündel reicht, dessen Glieder bis zum letzten GCD noch gedrückt
   werden können – auch eines mit einem eben abgelehnten Glied.
2. Steht eine Unverwundbarkeit über H_I oder ist sie für c gedrückt, geht für c keine Minderung mehr hinaus (Z1), auch
   nicht vom Plan selbst und auch ohne „Spend only …" (seine Präzisierung zu „alles"). Holmgang
   eingeschlossen, solange ein Heiler lebt; wie viele LP nach ihrem Ende bleiben, rechnet der Plan nicht. Totenerweckung deckt nur mit
   gesicherter Heilmenge („Totenerweckung und Holmgang als Deckung“).
3. Das Zurückhalten trifft nie Heilung, Hilfe für andere, nach außen wirkende Flächenabwehr oder das Befohlene; ein
   Befehl gibt nur sich selbst frei.
4. Ein Glied von S geht aus keinem Pfad vor seinem Fenster hinaus; fehlt im letzten GCD eines, endet das Zurückhalten.
5. Ein Kandidat braucht eine bekannte Wirkdauer von mehr als zwei GCD plus der Dauer der Serie: Sein Fenster – der
   Druck, ab dem er bis H_S steht – muss sich vor dem letzten GCD öffnen.
6. Nach einem Druck gibt es keinen Durchlauf, in dem die Aktion weder Kandidat noch stehend ist.

**Totenerweckung und Holmgang als Deckung.** Heiliger Boden und Meteoritenfall halten den Treffer ab; diese beiden lassen ihn
zu und halten nur die LP über 0. Ob sie decken, hängt daran, wer ihn danach wieder füllt.

*Totenerweckung:* Der Dunkelritter fällt auf 0 und stirbt nach 10 s
Walking Dead, wenn er bis dahin nicht seine maximalen LP an Heilung aufnimmt (Wirktext 3638). Steht sie, während ein
Tankbuster kommt, gilt deshalb:
- Ist die Heilmenge gesichert – dieselben Bedingungen wie für die Rückhaltung der Heilung („Die
  Living-Dead-Rückhaltung“, *Fall 1b*: er kann handeln, ein Gegner steht in Reichweite, keine Auszeit ist angesagt, ein
  Heiler steht bereit) –, deckt sie wie jede andere, und nichts geht hinaus.
- Ist sie es nicht, drückt der Plan das billigste Bündel, das den Treffer übersteht (Z2); mit ihm fällt er nicht auf 0.
- Übersteht ihn kein Bündel, bleibt alles zurückgehalten (Z1): Die Minderung bewahrte ihn nicht vor dem Fall.
- *Grund:* Wer die Heilmenge nicht aufbringen kann, darf den Weg über den Tod nicht einschlagen (Anforderung L2). Seine
  Entscheidung D1 („alles“ geht nicht neben der Unverwundbarkeit) gilt dem Treffer, den kein Bündel übersteht, und
  bleibt.
- *Im Kampf:* Der Dunkelritter drückt Totenerweckung im Pull, der Heiler stirbt, dann wirkt ein Gegner einen
  Tankbuster, den Schwärzeste Nacht und Schutzwall überstehen ließen. Ohne die Regel fiele er auf 0 und müsste sich in 10 s allein
  ganz heilen; gegen einen einzelnen Gegner reichen vier Waffenfertigkeiten zu je 28 bis 30 % dafür knapp, eine verpasste ist der Tod
  (der Wert gilt je getroffenem Gegner; im Rudel füllen ein bis zwei Flächentreffer). Mit ihr nimmt
  er den Treffer und lebt.
- *Optionen:* (0) immer als Deckung: der beschriebene Tod. (A) nie als Deckung: Mit Heiler und Gegner in Reichweite
  kostete jeder Tankbuster unter ihr Abklingzeiten, obwohl er sich selbst wieder heilt. (B) gebaut.
- *Preis:* ohne gesicherte Heilmenge die Abklingzeiten des Bündels.

*Holmgang:* Der Krieger steht nach dem Treffer bei 1 LP und nach dem Ende von Holmgang ungeschützt vor der nächsten Autoattacke.
- Lebt ein Heiler, deckt Holmgang: Er füllt ihn in der Restzeit, und kein zweites Mittel geht auf denselben Treffer (Invariante 2).
- Lebt keiner, drückt der Plan das billigste Bündel, das den Treffer übersteht (Z2); übersteht ihn keines, bleibt es bei Z1.
- *Im Kampf:* Der Heiler ist tot, der Krieger hat bei 14 % Holmgang gezogen und sich mit Urimpuls und Äquilibrium auf 70 % geheilt; der
  Boss wirkt einen Tankbuster von 65 %. Ohne die Regel steht er mit 5 % da, mit Schutzwall mit 18 %, und die Autoattacken danach
  töten ihn einen Schlag später.
- *Preis:* Schutzwall oder ein kleineres Mittel fehlt dem nächsten Tankbuster; ohne Heiler ist diese Reserve ohnehin aufgehoben („Ohne Heiler: der
  Tank“).
- *Verworfen:* die Regel auch mit lebendem Heiler – sie kostete an jedem Tankbuster unter Holmgang eine Abklingzeit für Heilung, die in seiner
  Restzeit ohnehin fällt.

*Falsifikation beider:* (1) *Kein Defekt:* Der Dunkelritter heilt sich mit vier Treffern selbst – nur mit einem Gegner in Reichweite und
  ohne Betäubung; ohne Heiler fängt ihn beim ersten verpassten GCD niemand auf. Der Krieger heilt sich mit Urimpuls und Äquilibrium, beide
klingen nach dem Zug oft noch ab. (2) *Option falsch:* Der Plan drückte das
Bündel, und er fiele dennoch, weil der Treffer höher ist als gemessen; dann stehen Totenerweckung und Holmgang weiter und fangen ihn
wie ohne die Regel. (3) *Ausgeliefert, und nichts ändert sich?* Ohne gemessenen Tankbuster gibt es keinen Plan, und mit
„Spend only …“ aus drückt er kein Bündel; dann hält er auch nichts zurück.

### Die Rechnung

1. **Was der Treffer nimmt (P):** die höchste je gemessene ungeminderte Summe dessen, was ein Tank aus einem Cast der
   Aktion nimmt – bei einem Tankbuster aus mehreren Treffern alle zusammen (Konzept 13,
   „Ein Tankbuster ist der Cast samt seiner Treffer", A454) –, als Anteil an deinen maximalen LP, mal jede Minderung,
   die über H_S steht – deine (gegen seine Schadensart, Dark Mind je Art), die Reflexion des Co-Tanks, Zermürben oder
   Stumpfsinn auf dem Gegner, der den Tankbuster wirkt, eine Minderung eines Heilers auf dir – und geteilt durch eine
   Erhöhung der maximalen LP, die dann steht (`TankbusterTable.PredictedShare`). Wirkt ein Helfer, zählen
   die Debuffs auf dem Gegner seines Namens mit, und Reflexion ist ein Glied des Plans wie beim Boss selbst (A1310); gibt
   es keinen solchen Gegner oder mehrere, zählen weder sie noch Reflexion.
2. **Was du hast (B):** LP jetzt plus die Barrieren, die über H_S stehen; läuft eine vorher ab, zählt keine (die früheste
   entscheidet). Ein großer Heilerschild, der hält, zählt voll – sein Hinweis.
3. **Was du noch tun kannst:** jede eigene Abwehr, die erlernt, aktiviert und nach ihren eigenen Prüfungen nutzbar ist
   (Ressourcen eingeschlossen), bis einen GCD vor dem Einschlag abgeklungen ist, eine bekannte Wirkdauer von mehr als
   zwei GCD plus der Dauer der Serie hat, sich rechnen lässt – Minderung gegen diese Schadensart, Barriere oder
   Erhöhung der maximalen LP – und über H_S nicht schon steht. Ein Knopf zählt einmal (Rachsucht/Verdammnis, Urinstinkt/Urimpuls).
4. **Das geringste Mittel:** unter allen Bündeln dieser Abwehr das billigste, mit dem P unter B bleibt, abzüglich der
   Linie, an der die eigene Unverwundbarkeit gezogen wird (A304, siehe „Überlebt heißt: über der Linie"). Billig nach der
   Abklingzeit des Verbrauchten, bei Gleichstand das kleinere Bündel – was am wenigsten Abklingzeit kostet, lässt am
   meisten für den nächsten Tankbuster (meine Lesart von „geringstes notwendiges Mittel", nicht seine Regel). Reicht
   der Treffer schon ohne alles nicht zum Tod, ist das Bündel leer.

**H, der Horizont des ersten Treffers:** Restzeit des Wirkens R plus ein GCD für sein Eintreffen (A315). Nach dem
Snapshot-Beleg (Mechanik) genügte für einen einzelnen Treffer das Ende des Wirkens; in seinen Protokollen als Krieger
kam er 0,26 bis 0,39 s nach dem Ende des Wirkbalkens (drei Treffer, 13.10.2026). Der GCD darüber ist eine
Sicherheitsmarge, kein Ersatz für eine unbekannte Zeit: Er deckt die Ankunft des ersten Treffers und Holmgang, dessen
Untergrenze beim Zufügen zählt. Sein Preis liegt auf Stufe 3 der Rangordnung – Fenster öffnen bis zu einen GCD später,
kurze Glieder brauchen eine Wirkdauer über zwei GCD –, ein kürzerer Horizont riskierte Stufe 1. Dasselbe gilt für die
übrigen GCD-Größen des Plans: das Ende des Zurückhaltens im letzten GCD (Sicherheitsnetz neben den Druckplätzen, A307),
die Bestätigung, die nach einem GCD verfällt (ein Ablauf an der gemessenen Laufzeit zählte einen verspätet bestätigten
Druck als verloren und drückte bei Ladungen doppelt), und die Ablehnung für MP oder Reichweite, deren Ende das Spiel
nicht nennt.

**H_S, der Horizont der Serie** (A454): H plus die gemessene Dauer der Serie vom ersten bis zum letzten Treffer
(`TankbusterReading.Span`, Konzept 13, „Was gemessen wird“); für einen Tankbuster aus einem Treffer ist H_S = H. Was den Treffer mindert oder
auffängt – die Minderungen in P, die Barrieren in B, jedes Glied und sein Fenster –, muss bis H_S stehen: Die Summe P
gilt nur, wenn die Minderung bei jedem ihrer Treffer steht.
- *Warum:* Der GCD deckt mehrfache und nachlaufende Treffer nicht: Crush Helm trifft groß 6,1 s, Void Meteor 4,1 s nach
  dem Balken, Valfodr in seinem Mitschnitt bis 7 s danach (Konzept 13,
  „Ein Tankbuster ist der Cast samt seiner Treffer"). Mit H allein dürfte der Plan eine Minderung von 8 s bei einem GCD
  von 2,5 s ab 5,5 s vor dem Ende des Balkens drücken; so gedrückt, endete sie 3,6 s vor dem großen Treffer von Crush
  Helm, und der Plan zählte sie trotzdem.
- *Preis* (Stufe 3): Glieder, die nicht bis H_S reichen, zählen nicht – bei Crush Helm, dessen großer Treffer 6,1 s
  nach dem Balken kommt, keines mit 8 s Wirkdauer –; der Plan wählt dann längere oder die Unverwundbarkeit. Das gilt
  auch für eine Barriere (Schwärzeste Nacht, Herz des Korunds), die der erste Treffer schon aufbrauchen könnte: Wie viel
  sie vor ihrem Ende auffängt, hängt von der Verteilung der Treffer ab, und die Tabelle kennt nur Summe und Dauer. Die
  GCD-Marge liegt auch auf H_S, weil die Dauer vom ersten Treffer an gemessen ist und der Marker ohne Wirken keinen
  Balken hat.
- *Erst ab dem zweiten Cast:* Beim ersten kennt die Tabelle die Serie nicht und hält nichts oder einen einzelnen
  Treffer; dann gilt H_S = H.
- *Die Unverwundbarkeit, H_I:* Sie deckt c, wenn sie bis H_S steht; wo keine bis dahin reicht, so weit, wie eine am
  letzten GCD gedrückte reichte: H_I = min(H_S, R + Wirkdauer − GCD). Gedrückt wird sie so spät, dass sie bis H_S steht:
  Ihr Fenster öffnet bei R ≤ Wirkdauer − GCD − Dauer der Serie, spätestens bei R = GCD, wo das Zurückhalten von Z3 endet.
  Ein Fenster schon ab R ≤ Wirkdauer − GCD öffnete für 10 s 7,5 s vor dem Ende des Balkens; so früh gedrückt,
  endete sie 2,5 s nach ihm – vor dem zweiten Treffer von Bitter Whirlwind (3,3 s danach), den BossModReborn mit
  Unverwundbarkeit oder Tankwechsel lösen lässt, und vor dem großen von Crush Helm (6,1 s danach). Alle vier
  Unverwundbarkeiten dauern 10 s (Spielblätter, Wirktexte); bei R = GCD gedrückt, decken sie bei einem GCD von 2,5 s bis
  7,5 s nach dem Balken. Der späteste Druckpunkt liegt am letzten GCD und nicht eine Druckspanne davor, weil der Schaden
  eines Treffers erst nach seinem Snapshot zugefügt wird – Holmgang zählt erst dann –: Der letzte Treffer von Bitter
  Whirlwind kommt 6,4 s nach dem ersten, sein Schaden also 6,7 s oder später nach dem Balken (Modell, „Prüfmittel").
  - *Warum H_I und nicht H:* Gemessen am ersten Treffer, hielte eine Unverwundbarkeit, die vor der Serie von Hand oder
    für ein früheres Wirken gedrückt wurde und vor ihrem letzten Treffer endet, alles Bewertete zurück, und der Rest der
    Serie träfe ohne Minderung. Gemessen an H_S allein, deckte sie eine Serie, die länger dauert, als sie reicht, nie,
    und der Plan drückte über der selbst gedrückten ein Bündel für Treffer, die sie schon abhält.
  - *Preis* (Stufe 3): Im letzten GCD sind die anderen Pfade frei und können vor ihr eine Minderung drücken, die dann
    unter ihr verfällt. Eine Unverwundbarkeit, die vor dem letzten GCD gedrückt wurde, deckt eine Serie, die länger
    dauert, als sie reicht, nicht: Der Plan legt dann ein Bündel dazu. *Grenze:* Was über ihr Ende hinausläuft, ist ungedeckt, und nach Invariante 2 geht für c nichts
    mehr hinaus; wie viele LP nach ihrem Ende bleiben, rechnet der Plan nicht. In den erhobenen Serien liegt der letzte
    große Treffer höchstens 6,4 s nach dem ersten (Bitter Whirlwind), die kleinen von Valfodr und Knallregen bis 7 und
    11 s nach dem Balken.

**Überlebt heißt: über der Linie** (A304). Ein Bündel reicht nur, wenn es den Tank über „Use invulnerability below this
HP" (`HealthForDyingTanks`, ab Werk 15 %) zurücklässt. An oder unter dieser Linie zieht jeder der vier Tanks
seine Unverwundbarkeit selbst (`EmergencyAbility`), sobald der Treffer gelandet ist – Bündel und Unverwundbarkeit wären
dann beide weg, und bis dahin steht der Tank mit fast nichts vor dem nächsten Auto-Angriff. Reicht kein Bündel bis über
die Linie, plant RSR gleich die Unverwundbarkeit, sonst „alles". Die Linie ist seine Einstellung, keine gewählte Zahl;
auf 0 gestellt gilt die Rechnung bis zum Tod. Das Modell (`tankbuster_model.py`, Prüfung O9 und eigene
Szenarien) hält fest, dass ein geplantes Bündel den Tank über der Linie lässt.

**Ohne Risiko,** wie er es für jedes Mittel unterhalb der Unverwundbarkeit verlangt: die höchste gemessene Summe eines
Casts, die LP jetzt und nur, was bei jedem seiner Treffer steht. Eine Heilung, die bis dahin oder zwischen den Treffern
einer Serie kommen könnte, zählt nicht – sie ist eine Annahme über das, was jemand tun wird. Was schon steht, ist keine Annahme: Das unterscheidet die Fremdeffekte seines
Hinweises von einer erhofften Hilfe.

**Wann eine eigene Abwehr als stehend zählt, bevor ihr Status liegt:** Jeder eigene Druck einer bewerteten Abwehr mit
bekannter Wirkdauer und jeder Unverwundbarkeit ist ein Datensatz vom Druck an (`BaseAction.Use`), mit Ziel,
Zeitpunkt, der Restzeit einer eigenen Kopie ihres Status beim Druck und ob der neue Status seither erschienen ist
(`TankbusterForecast.OwnPending`, Urteil `PendingStands`).
- Er lebt, bis der neue Status erscheint – eine eigene Kopie dort, wo die Aktion landet, die länger läuft als eine beim
  Druck lief –, längstens einen GCD ohne Bestätigung des Servers (Effekt-Handler), mit Bestätigung längstens ihre
  Wirkdauer.
- Solange er lebt, zählt die Aktion als stehend, wenn sie in ihrem Fenster hinausging (beim Druck festgehalten), sonst,
  wenn ihre Wirkdauer ab dem Druck über H_S reicht, die Unverwundbarkeit über H_I.
- Eine Erneuerung zählt nicht zusätzlich, solange die alte Kopie schon über H_S reicht; sie steckt bereits in P.
- Status liest RSR nur aus der Statusliste selbst, nie den, den ein Bestätigungspaket vorhersagt
  (`DataCenter.ApplyStatus` meldet ihn mit unendlicher Restzeit).
- Bei den großen Minderungen ist die Statusangabe der Aktion die gemeinsame Sperrliste; deshalb gilt der Status, an den
  ihr Wirktext gebunden ist, und die Statusangabe nur, wo der Wirktext keinen nennt (Unverwundbarkeiten).

**Die Uhr:** Die Erkennung erhebt einmal je Bild, nach der Rotation. Der Plan rückt R und H um die Zeit seit der
Erhebung vor (hochauflösende Uhr), sodass er alles mit derselben Uhr vergleicht; ein Datensatz, dessen Status die
Erhebung noch nicht gesehen hat, zählt als stehend, auch wenn der Status im laufenden Bild schon liegt.

### Die Ausführung

- **Zeitpunkt:** jede geplante Minderung ab ihrem Fenster – sobald der letzte Treffer der Serie (H_S) nicht weiter
  entfernt ist als ihre Wirkdauer (`DefensiveValues.DurationOf`), also bei R ≤ Wirkdauer − GCD − Dauer der Serie; für
  einen Einzeltreffer ist die Dauer der Serie 0 –, bis zur Frist vor dem Snapshot (Abschnitt „Spielerweite Sperre und
  Frist"). Früher liefe sie vor dem letzten Treffer ab. Die Unverwundbarkeit ebenso, aber bis zum Ende des Wirkens
  (H_I, Abschnitt „Die Rechnung").
- **RSRs Staffelung der großen Minderungen** (eine zur Zeit, über die gemeinsame Statusliste `RampartStatus`) wird für
  einen geplanten Druck übergangen; das Spiel erlaubt beide zugleich (Rampart in Abklinggruppe 47, Rachsucht,
  Verdammnis, Nebula in 22, Schattenwand in 21; Blatt `Action`): Ob die Minderung beim Einschlag schon steht, hat der
  Plan selbst gefragt, und die Staffelung ist genau das, was er für einen gemessenen Treffer ersetzt (seine
  Präzisierung).
- **Ziel:** jeder geplante Druck geht auf dich (`TargetType.Self`). Steht dieselbe Aktion mit einem Objektziel als
  Befehl in der Warteschlange (Upstream 7.5.6.22: DoActions oder abgefangenes Makro, etwa The Blackest Night auf
  `<2>`), geht auch der Druck des Plans dorthin; der Plan zählt sie dann nicht für dich und rechnet ohne sie weiter –
  sein Befehl entscheidet (K5).

### Das Zurückhalten

Abgelehnt wird jede eigene Aktion mit Wirktextwert (`DefensiveValues.For` ungleich leer), die auf dich zielt und nicht
freigegeben ist – Minderung, auch je Schadensart (Dark Mind), Barriere, Erhöhung der maximalen LP (Kampfrausch),
Block (Bulwark), Reflexion um dich –, aus jedem Pfad der Rotation: Einzelabwehr, Notfall, allgemeine Fähigkeiten.
Freigegeben ist in Z2 ein Glied von S ab seinem Fenster.
- **Eine Barriere, die sich selbst bezahlt,** geht in ihrem Fenster neben dem Plan: The Blackest Night, sobald derselbe Tankbuster in diesem Kampf jedes
  Mal mindestens ihren Anteil brachte. Sie bricht, gibt ihre MP zurück und verbraucht nichts, was der nächste bräuchte (Konzept 10, „Sachstand“).
- **Frei bleiben** Hilfe für ein anderes Mitglied, die Heilpfade (Herz des Korunds heilt einen Tank, dessen LP Meteoritenfall
  gesenkt hat; erkannt an einem eigenen Schalter), in der Flächenabwehr, was über dich hinaus wirkt (Reflexion,
  Abschütteln für einen Raidwide), und was du befiehlst.
- **Kein Heiler lebt:** Die Reserve entfällt; neben dem Plan geht der Rest mit auf den Tankbuster (Abschnitt
  „Ohne Heiler: der Tank“). Die Rückhaltung unter einer Unverwundbarkeit bleibt – unter Heiligem Boden und
  Meteoritenfall trifft der Tankbuster nicht. Holmgang und Totenerweckung halten ihn nicht ab; ohne Heiler geht unter
  ihnen das Bündel, das ihn übersteht („Totenerweckung und Holmgang als Deckung“).
- **Wert nicht bestätigt:** Hat die laufende Spielversion den Tankbuster noch nicht sauber gemessen – sein Wert ist aus
  einer früheren Version oder der alten Datei übernommen –, hält der Plan nichts neben sich zurück; was er braucht,
  drückt er weiter, die Unverwundbarkeit eingeschlossen. Ein Patch, der den Treffer verstärkt hat, nimmt dem ersten Cast
  so nicht die Abwehr eines ungemessenen (Konzept 13, „Stufe 2: Regel 4 für Fläche und Tankbuster“, seine Entscheidung
  A451).
- **Verwundbarkeit ohne Messwert:** Trägst du beim Einschlag eine Verwundbarkeit und kennt die Tabelle die Aktion nur ohne
  sie, hält der Plan nichts neben sich zurück („Der zweite Treffer unter Verwundbarkeit“ im Abschnitt „Tankwechsel nach
  einem Tankbuster: Geteiltes Leid auf den anderen Tank“).
- **Heiler:** Ihre Rückhaltung unter einer Unverwundbarkeit steht unter „Hilfe für das Ziel eines Tankbusters“,
  „Zielwahl“. Den Plan des Tanks kennt der Heiler nicht.

### Andere Pfade, die dem Plan ein Glied nehmen

Die Kennungen dieses Abschnitts: K1 Abschütteln; K2 dieselbe Aktion, K3 dieselbe Abklinggruppe, K4 dieselbe Ressource
(Hilfe für andere); K5 befohlenes Objektziel; K6 Reflexion für den Raidwide.

**Hilfe für andere (K2–K4), universell für alle vier Tanks:** Eine Hilfe, die ein Glied des Plans verbraucht – dieselbe
Aktion (The Blackest Night, Herz des Korunds, Oblation bei nur noch einer Ladung), dieselbe Abklinggruppe (Urflackern ↔
Urinstinkt/Urimpuls) oder dieselbe Ressource (Intervention, Cover ↔ Holy Sheltron über Oath) –, wartet, bis das Glied
gedrückt ist oder der Plan es nicht mehr braucht (`HelpTakesNeededMember`, Gatter in `BaseAction.CanUse`, Ablehnung
„TakesWhatTheTankbusterPlanNeeds").
- *Gebraucht* ist ein Glied nur, wenn kein überlebendes Bündel ohne es bleibt. Bleibt eines, geht die Hilfe, und der
  Plan rechnet ohne das Glied weiter, meist teurer. Die Unverwundbarkeit zählt dabei nicht als Ersatz, sonst erzwänge
  jede Hilfe die Kanone auf Spatzen.
- *Triage* (`HelpWinsTriage`), wenn beide es brauchen: Ein kritischer Heiler gewinnt („fällt der Heiler, fällt die
  Gruppe"). Jedes andere kritische Mitglied gewinnt, solange deine Unverwundbarkeit vor dem letzten GCD übernehmen kann und
  du selbst nicht kritisch bist; dann geht die Hilfe, der Plan zieht für dich die Unverwundbarkeit, und beide überleben.
  Kann sie es nicht, behältst du das Glied (D3), auch gegen einen Schadensausteiler („am ehesten entbehrlich"): Dein
  Glied wirkt gegen einen gemessenen Treffer zu bekanntem Zeitpunkt; den kritischen Stand des anderen
  können die Heiler bis zu seinem nächsten Treffer noch ändern.
  - *Übernehmen* kann nur, was dich danach stehen lässt: Totenerweckung nur mit gesicherter Heilmenge, Holmgang nur mit
    lebendem Heiler („Totenerweckung und Holmgang als Deckung“). Sonst tauschte die Hilfe deinen sicheren Tod gegen einen
    wahrscheinlichen des anderen.
  - *Totenerweckung* übernimmt auch dann nur für einen anderen Tank, nicht für einen Schadensausteiler. Gesichert heißt: vier Treffer in 10 s,
    der vierte am Ablauf, ein Heiler als Rückhalt („Die Living-Dead-Rückhaltung“, *Fall 1b*). Steht sie schon, ist dieser Weg gewählt, und die Frage
    ist nur, ob ein zweites Mittel dazukommt; hier wählte ihn erst die Hilfe, und du tauschtest ein sicheres Bündel gegen einen Weg ohne Reserve.
    Das lohnt nur bei gleicher Rolle (D3).
  - *Preis:* Die Unverwundbarkeit (240 bis 420 s Abklingzeit) fehlt einem späteren Tankbuster. Er wiegt leichter als der Tod: Der spätere Treffer hat
    wieder ein Bündel, und der Tote liefert bis zur Wiederbelebung nichts und danach unter Schwäche weniger.
  - *Im Kampf:* Revolverklinge, gemessener Tankbuster in 4 s, Herz des Korunds ist das Glied, ohne das kein Bündel trägt; ein Magier steht nach einem
    Raidwide in der kritischen Klasse, und der nächste Treffer kommt mit dem Tankbuster. Herz des Korunds geht auf ihn, Meteoritenfall
    auf dich; beide stehen danach.
- Für einen ungemessenen Tankbuster gilt die Triage des Kriegers (Abschnitt „Krieger: Urimpuls für sich oder Urflackern für andere").

**Abschütteln hebt Glieder auf (K1):** Es hebt Rachsucht, Verdammnis, Urinstinkt, Urimpuls und Kampfrausch auf und kommt
aus Einzelheilung und Flächenabwehr, die beide vom Zurückhalten frei sind (`WAR_Reborn.ShakeItOffTakesNeeded`).
- Ein gedrücktes Glied, dessen Status noch nicht liegt, zählt wie ein liegendes.
- *Urinstinkt (Stufe 68 bis 81):* Der Wirktext auf Höchststufe nennt Kampfrausch, Verdammnis und Urimpuls; dass
  Abschütteln unter Stufe 82 Urinstinkt statt Urimpuls aufhebt, folgt aus der Ausbaukette (Merkmal „Raw Intuition
  Mastery“ auf Stufe 82) und ist nicht wörtlich belegt. Die Einzelheilung wartet deshalb auch, solange Urinstinkt liegt:
  Sonst verlöre der Krieger −10 % und die Heilung je Waffenfertigkeit für 2 % mehr Barriere. Preis: Die Heilung für ein
  Mitglied unter der Heilschwelle kommt bis zur Wirkdauer von Urinstinkt später; steht jemand in der kritischen Klasse,
  weicht das Warten wie bei Urimpuls. Hebt das Spiel Urinstinkt doch nicht auf, bleibt nur dieser Preis (A1326).
- Ist ein solches Glied gebraucht, hält Abschütteln auch bei Gefahr für die Gruppe zurück, **außer** der gemessene
  Raidwide tötet nach den Zahlen einen Heiler oder mehr als ein Mitglied (D2): Dann kostet er die Gruppe mehr als ein
  toter Tank. Tötet er genau einen Schadensausteiler oder Tank, bleibt das Glied – ein toter Tank kostet meist den Kampf (Abschnitt „Die Triage: wer verzichtet, wenn beide es
  brauchen“) –, außer Holmgang kann vor dem letzten GCD übernehmen und der Krieger ist nicht kritisch: Dann überleben
  beide. Gezählt wird mit dem gemessenen Anteil des Raidwides an den vorhergesagten effektiven LP jedes Mitglieds;
  Unverwundbare und Tote zählen nicht (`DataCenter.AnnouncedHitKills`).

**Befohlenes Objektziel (K5):** Steht eine Aktion mit Objektziel als Befehl in der Warteschlange, zählt der Plan sie
nicht für dich (Abschnitt „Die Ausführung“, Punkt „Ziel“).

**Reflexion für den Raidwide (K6, A302):** Die Einzelabwehr hält Reflexion am Tankbuster zurück, wenn der Tank
gedeckt ist und ein Raidwide nach ihrem Ende und vor ihrer neuen Bereitschaft angesagt ist (Konzept 08, „Gegner-Debuffs
am Tankbuster und am Raidwide"). Der Plan folgt derselben Regel in seiner eigenen Form: Reflexion ist dann ein
vorbehaltenes Glied (`PlanCandidate.Reserved`, Bedingung `RaidwideAfterEffectBeforeRecast` wie in
`KeepsPartyHelpForRaidwide`). Gewählt wird zuerst das billigste Bündel ohne vorbehaltenes Glied, dann mit ihm, zuletzt
mit einem eben abgelehnten. „Gedeckt" heißt hier: ein Bündel ohne Reflexion überlebt. Reicht keines ohne sie, geht sie –
nach seinem Kriterium kommt dann der Tank ohne sie in ernste Bedrängnis. Ohne den Vorbehalt wählte der Plan Reflexion ab
Stufe 98 (Dauer aus dem Merkmal, A266) als billigeres Glied als Schutzwall und die große Minderung (60 s Wiederholzeit) auch dann, und am folgenden Raidwide
fehlten jedem 10 %. Das Protokoll nennt es: „(Reprisal kept for the announced raidwide)".

### Spielerweite Sperre und Frist

**Sachstand (A307):** Eine Sperre jeder Fähigkeit macht aus einer Ablehnung keine Antwort über die Aktion; ein Druck für c
geht nur, solange er vor dem Snapshot beim Server ankommt; ein Bündel ist nur wählbar, wenn seine noch zu drückenden
Glieder bis dahin hineinpassen.

1. *Erkennung (Stufe „alle", zentral, `StatusHelper.PlayerAbilitiesLocked`):* ein Status, der jede Aktion sperrt –
   dieselbe Prüfung wie Upstreams Sperre der Rotation (`LocksActions`: `LockActions` im Blatt oder
   „unable to execute actions“ im englischen Wirktext, Konzept 03, „Status, die die eigenen Aktionen sperren“, A971) –,
   oder Amnesie (Zeilen 5, 1092, 4210, über die Namen des Generators aus der englischen Fassung). Die Restzeit ist die
   längste dieser Status. Nennt keiner ein Ende, setzt der Plan sie auf jetzt; die Sperre der Rotation zählt denselben Status als
   endlos (Konzept 03, „Status, die die eigenen Aktionen sperren“). Beides gehört zusammen: Den Druck hält die
   Sperre der Rotation (`ActionUpdater.CanDoAction`), solange der Status liegt, auch den des Plans. Der Plan rechnet nur,
   was danach geht, und dafür ist „jetzt“ die richtige Annahme: Fällt der Status, liegt das Bündel bereit und geht im selben
   Durchlauf hinaus. Läse er „endlos“, hätte er unter Amnesie ohne Ende, die nur Fähigkeiten sperrt, und unter einem falsch
   erkannten Status keinen Plan, und nichts würde für den Tankbuster zurückgehalten. Preis: Hält der Status über das Ende des Wirkens,
   blieb umsonst zurückgehalten, was ohnehin nicht ging. Die Erkennung urteilt nicht.
2. *Ablehnung unter Sperre:* wie unter der Animationssperre keine Antwort; Neuversuch im nächsten Durchlauf, für jedes
   Glied und für die Unverwundbarkeit.
3. *Frist für eine Minderung* (`MitigationDeadline`): Ende des Wirkens weniger der gemessenen Laufzeit von Anfrage bis
   Wirkung (`TankbusterForecast.RoundTrip`). Der Client sieht das Ende einen halben Umlauf nach dem Server, ein
   Druck braucht einen halben Umlauf hin; also muss er einen ganzen Umlauf vor dem gezeigten Ende hinaus. Vor der
   ersten Messung liegt die Frist am Ende des Wirkens.
   - Gemessen an jeder eigenen Anfrage ohne Wirkzeit in dem Moment, in dem sie zum Server hinausgeht – gedrückt von
     RSR, vom Spieler oder aus der Warteschlange des Spiels: Ihre Sequenz ändert sich (`ActionManagerEx`), und die
     Wirkung, die dieselbe Sequenz zurückträgt (`SourceSequence`), beendet die Messung. Eine eingereihte oder
     abgewiesene Anfrage ändert keine Sequenz und zählt nicht. Es gilt die letzte Messung.
   - *Nicht* ab dem eigenen Druck gemessen, wenn keine Animationssperre läuft, und nach Aktions-Id gepaart (A340): Das
     prüft die Wiederholzeit des GCDs nicht: RSR drückt den nächsten GCD bis `CalculatedActionAhead` vor ihrem Ende
     (ab Werk ein Viertel GCD), das Spiel reiht ihn dann ein (ClientStructs: „action is queued"). Meldet `UseAction`
     dabei Erfolg – unbelegt, keine Quelle nennt den Rückgabewert –, zählt die Wartezeit zum Umlauf, und der Abstand
     (Punkt 5) wird gelesen, bevor die Sperre gesetzt ist: ein Bild statt der Sperre, also beliebig viele
     Druckplätze. Die Messung an der Anfrage ist in beiden Fällen richtig.
   - *Für die Unverwundbarkeit keine Frist vor dem Ende des Wirkens:* Holmgangs Untergrenze zählt beim Zufügen, nach dem
     Snapshot, Totenerweckungs nach dem Wirktext ebenso; Heiliger Boden und Meteoritenfall wirken nach der Meldung nicht
     mehr, ob zwischen Snapshot und Meldung noch, ist unbelegt (Abschnitt „Mechanik (Belege)“, *Snapshot*). Bis zum Ende
     des Wirkens
     gedrückt, kann sie noch halten; ein Tod, den sie nicht verhindert, kostet nichts weiter. Nach dem Ende des Wirkens
     gibt es keinen Plan mehr – seine Hinweise („unverwundbarkeit nach tod bringt nichts") betreffen die Zeit danach.
4. *Nach der Frist* drückt der Plan für c keine Minderung mehr, auch nicht in „alles", und das Zurückhalten für c
   endet (Z2). Was die anderen Pfade danach drücken, drücken sie mit eigenen Gründen für die Treffer danach.
5. *Druckplätze* (`PressSlots`): Von dem Moment an, in dem Animationssperre, eigener Zauber oder Sperre enden
   (`ObjectHelper.GetInstantHealLeadTime`, Restzeit der Sperre), passt bis zur Frist je gemessenem Abstand ein Druck
   (`TankbusterForecast.PressSpacing`: Zeit von der gemessenen Anfrage, bis ihre Animationssperre abgelaufen ist).
   - Ein Bündel ist nur wählbar, wenn seine ungedrückten Glieder hineinpassen; sonst die Unverwundbarkeit (ein
     Druck, bis zum Ende des Wirkens), ohne sie „alles", das Glied zuerst, das allein am meisten vom Treffer nimmt.
   - Ein Ersatz für ein Glied, das eine Hilfe für andere nähme (K2–K4), zählt nur, wenn er hineinpasst.
   - Vor der ersten Messung zählt der Plan keine Plätze (Grenze).
6. *Sperre über das Ende des Wirkens hinaus:* Für c gibt es nichts zu tun; kein Plan, nichts zurückgehalten, eine
   Zeile im Protokoll.

**Im Kampf:** Nach einem kurzen Stun gehen die Glieder im ersten Durchlauf danach; bleiben zu wenige Plätze, geht die
Unverwundbarkeit allein. Sperrte eine Ablehnung unter Stun das Glied einen GCD, fiele es aus dem Plan, sobald diese
Sperre in den letzten GCD reicht, und der Plan zöge die Unverwundbarkeit, wo nach dem Stun noch Zeit für das Bündel ist.
Ein Druck, der nach dem Snapshot ankäme, unterbleibt; er kostete eine Abklingzeit, ohne den Treffer zu ändern. Endet der Stun nach dem Ende des Wirkens, geht für diesen Treffer nichts hinaus.

**Warum so, und was ausgeschlossen ist:**
- Vorbeugend vor einem Stun zu drücken scheidet aus: Kein Signal kündigt ihn an. BossModReborn reicht Schaden, Rückstoß,
  Pausen und die Sondermodi Pyretic, Stillstand, Frost und Irreführung weiter, aber keinen Stun; der steht nur in
  einzelnen Modulen als Hinweistext (`IPCProvider`, e5bdd0b6d, 18.12.2026). Gebraucht wurde es bisher nicht: In 27
  Mitschnitten lag bei keinem der 178 Tankbuster, die ein Gegner auf einen Spieler wirkte, während des Wirkens ein Status
  auf dem Ziel, der seine Aktionen sperrt; die Mitschnitte reichen bis Extreme und Unreal, ein epischer Raid fehlt. Kommt
  ein Stun dort vor, gelten die Punkte 2, 5 und 6: Nach ihm gehen die Glieder, die noch hineinpassen, sonst die
  Unverwundbarkeit. *Preis:* Reicht der Stun bis zum Ende des Wirkens, trifft der Tankbuster ohne Abwehr.
- Die Sperre an `GetActionStatus` zu erkennen scheidet aus: Welche Rückgabe einen Stun meint, ist unbelegt; der Status
  ist belegt und nennt die Restzeit.
- Ein falsch erkannter Status mit `LockActions`, unter dem Fähigkeiten doch gehen, kostet nichts: keine Ablehnung
  notiert, Neuversuch in jedem Durchlauf. Eine übersehene Sperre lässt das Verhalten ohne Erkennung stehen – sichere Richtung.
- Die Frist kommt aus der gemessenen Laufzeit, nicht aus einer festen Marge; läge der Snapshot später als belegt,
  unterbliebe sonst ein Druck, der noch gewirkt hätte.
- Die Frist ändert weder RSRs Staffelung der großen Minderungen außerhalb des Plans noch die Frist der Unverwundbarkeit.
- Nur Druckplätze ohne die Frist, oder nur die Sperre ohne die Plätze, scheidet aus: Ohne Plätze bliebe nach einem
  späten Stun ein Bündel geplant, das nicht mehr ganz hinausgeht, und der Tank stürbe. Eine Sperre des Glieds für einen
  GCD verdeckte diesen Fall nur zufällig, weil sie die Glieder aus dem Plan nahm.

**Dieselbe Frist für die Ansagen von BossModReborn:** Jeder Pfad, der auf eine Ansage hin drückt, gilt nur, solange ein
Druck vor dem angesagten Snapshot beim Server ankommt (Konzept 08, „Frist vor dem Snapshot“).

**Grenzen:** Vor der ersten gemessenen Laufzeit und dem ersten gemessenen Abstand – praktisch nur bis zur ersten Anfrage
ohne Wirkzeit nach dem Laden des Plugins – liegt die Frist am Ende des Wirkens, und der Plan zählt keine Plätze. Die letzte Messung schwankt mit dem Netz; eine zu lange macht die
Frist zu früh, eine zu kurze zu spät. Die Plätze rechnen nicht mit Fenstern, die sich erst nach dem ersten Platz öffnen;
nach Invariante 5 öffnet sich jedes Fenster mehr als einen GCD vor dem Einschlag.

**Messmittel:** `DefenseTrace.log` nennt je Druck des Plans die gemessene Laufzeit („round trip … s") neben der
Restzeit des Wirkens; die Plan-Zeile nennt die Druckplätze, wenn ein überlebendes Bündel nicht mehr hineinpasst; eine
Zeile, wenn eine Sperre über das Ende des Wirkens reicht.

### Die Abwehr der vier Tanks

„Kandidat": kann Glied eines Bündels sein. „Gehalten": das Zurückhalten erfasst sie. Werte und Dauern aus den
Wirktexten über den Generator (`DefensiveValues.g.cs`); wo der Wirktext die Dauer offen lässt, aus dem Merkmal, das
sie setzt – zur Laufzeit aus dem Spiel (`TraitDurations`), sonst aus `trait_durations.json`. Unterhalb der Stufe des
Merkmals gilt die Dauer, die der Tooltip der Aktion auf dieser Stufe nennt: der Wirktext des Clients, von Dalamud
ausgewertet wie im Spiel (`TraitDurations.TryBelowTrait`, A316). Übernommen wird sie nur, wenn sie kürzer ist als die
des Merkmals – eine Auswertung, die die Synchronisation überginge, zeigte dessen Wert, und eine zu lang angenommene
Dauer ließe die Minderung vor dem Treffer ablaufen. Reichweite, Radius,
Abklingzeit und Gruppe aus den Spieldaten (xivapi, Blatt `Action`, 12.10.2026).

| Job | Aktion | Wirkung laut Wirktext | Dauer | Reichweite/Radius | Abklingzeit, Gruppe | Rolle | Gehalten |
|---|---|---|---|---|---|---|---|
| alle | Schutzwall | −20 % | 20 | 0/0 | 90, 47 | Kandidat | ja |
| alle | Reflexion | Gegner −10 % | 15 ab Stufe 98, darunter laut Tooltip | 0/5 | 60, 45 | Kandidat | ja |
| alle | Abtausch | Rückstoßschutz, Slow | – | 0/0 | 120, 49 | unbewertet | nein |
| PLD | Sentinel / Guardian | −30 % / −40 % | 15 | 0/0 | 120, 20 | Kandidat | ja |
| PLD | Bulwark | Block | 10 | 0/0 | 90, 16 | kein Kandidat (Block lässt sich nicht rechnen) | ja |
| PLD | Sheltron / Holy Sheltron | −15 % (Zusatzwirkung nicht gezählt) | 6 ab Stufe 74, darunter laut Tooltip / 8 | 0/0 | 5, 3; Oath 50 | Kandidat | ja |
| PLD | Intervention, Cover | Intervention −10 % auf ein anderes Mitglied (weitere −10 % mit Schutzwall oder Guardian, nicht gezählt); Cover übernimmt Treffer | 8 ab 82, darunter laut Tooltip / 12 | 30 bzw. 20/0 | 10 bzw. 120; Oath 50 | Hilfe für andere | nein |
| PLD | Divine Veil, Passage of Arms | Gruppe | – | 0/30 bzw. 8 | 90 / 120 | Gruppenwerkzeug | nein |
| PLD | Heiliger Boden | unverwundbar | 10 | 0/0 | 420, 25 | Unverwundbarkeit | – |
| WAR | Rachsucht / Verdammnis | −30 % / −40 % | 15 | 0/0 | 120, 22 | Kandidat | ja |
| WAR | Urinstinkt / Urimpuls | −10 % | 6 / 8 | 0/0 | 25, 7 | Kandidat | ja |
| WAR | Urflackern | −10 % auf ein anderes Mitglied | 8 ab 82, darunter laut Tooltip | 30/0 | 25, 7 | Hilfe für andere | nein |
| WAR | Kampfrausch | maximale LP +20 % | 10 | 0/0 | 90, 16 | Kandidat | ja |
| WAR | Abschütteln | Gruppenbarriere; hebt Kampfrausch, Rachsucht/Verdammnis, Urinstinkt/Urimpuls auf | – | 0/30 | 90, 15 | Gruppenwerkzeug | nein |
| WAR | Holmgang | LP nicht unter 1 | 10 | 6/0 | 240, 25 | Unverwundbarkeit | – |
| DRK | Shadow Wall / Shadowed Vigil | −30 % / −40 % | 15 | 0/0 | 120, 21 | Kandidat | ja |
| DRK | Dark Mind | physisch −10 %, magisch −20 % | 10 | 0/0 | 60, 9 | Kandidat je Schadensart | ja |
| DRK | The Blackest Night | Barriere 25 % der maximalen LP | 7 | 30/0 | 15, 3 | Kandidat; auf andere Hilfe | ja |
| DRK | Oblation | −10 % | 10 | 30/0 | 60, 19, 2 Ladungen | Kandidat; auf andere Hilfe | ja |
| DRK | Dark Missionary | Gruppe | – | 0/30 | 90, 15 | Gruppenwerkzeug | nein |
| DRK | Totenerweckung | Tod → Walking Dead | 10 | 0/0 | 300, 25 | Unverwundbarkeit | – |
| GNB | Camouflage | −10 % | 20 | 0/0 | 90, 16 | Kandidat | ja |
| GNB | Nebula / Great Nebula | −30 % / −40 % und maximale LP +20 % | 15 | 0/0 | 120, 22 | Kandidat | ja |
| GNB | Heart of Stone / Herz des Korunds | −15 % | 7 / 8 | 30/0 | 25, 6 | Kandidat; auf andere Hilfe | ja |
| GNB | Heart of Light | Gruppe | – | 0/30 | 90, 15 | Gruppenwerkzeug | nein |
| GNB | Aurora | Regeneration | – | 30/0 | 60, 20 | Heilpfad | nein |
| GNB | Meteoritenfall | unverwundbar; LP sinken um 50 % der maximalen (englischer Wirktext „Reduces HP by 50% of maximum“; der deutsche sagt „auf 50 % deiner Maximal-LP“, xivapi v2, ActionTransient 16152, 18.12.2026; was unter 50 % LP geschieht, sagt keiner der beiden, unbelegt), seit 7.2, bis 7.1 auf 1 | 10 | 0/0 | 360, 25 | Unverwundbarkeit | – |

**Das Wertemodell** (`DefensiveValue`, öffentlich im Paket): eigene Minderung, Minderung des Gegners physisch und
magisch, Barriere als Positionswerte; dazu als nicht-positionale Eigenschaften eigene Minderung je Schadensart
(`SelfPhysical`, `SelfMagical`, gelesen über `SelfAgainst`), Erhöhung der maximalen LP (`MaxHp`) und Block
(`Guards`); `ProtectsBearer` sagt, ob eine Aktion ihren Nutzer schützt. Der Konstruktor mit vier Werten bleibt
(Vertrag für abgeleitete Rotationen). Was zurückgehalten wird, erzeugt der Generator aus dem Wirktext
(Fähigkeitsprüfung statt Liste).

**Die Pfade**, die eine Abwehr auf dich drücken können:

| Pfad | Zurückgehalten | Was dort fällt |
|---|---|---|
| Befehl (`CommandNextAction`, `ForceEnable`) | nein (sein Befehl) | jede |
| Countdown | – (vor dem Kampf kein Wirken, kein Plan) | The Blackest Night, Divine Veil |
| `EmergencyAbility` (unter `HealthForDyingTanks`) | ja, außer der Unverwundbarkeit | Unverwundbarkeit; PLD Heiliger Boden, Cover, Intervention |
| Tankbuster-Plan | – | Bündel oder Unverwundbarkeit |
| Heilpfade | nein (`HealPathRunning`) | WAR Abschütteln, Urflackern; GNB Aurora |
| Flächenabwehr | nur was nur dich trifft | Reflexion, Gruppenwerkzeuge, DRK Oblation/TBN |
| Einzelabwehr (eigener Befehl: nur ihr Pfad frei) | ja | alle Kandidaten, Reflexion, Bulwark, Dark Mind, Kampfrausch, Abtausch |
| `ProtectiveAbility` | ja, außer Äquilibrium (eine Heilung, kein Glied des Plans) | WAR Urinstinkt/Urimpuls, Kampfrausch, Äquilibrium unter ihrer Schwelle |
| `GeneralAbility` | ja | WAR Urinstinkt/Urimpuls ohne lebenden Heiler; PLD Oath (Holy Sheltron, Intervention) |
| Hilfe für andere (Ziel ≠ du) | nein, außer K2–K4 | Intervention, Cover, Urflackern, TBN, Herz des Korunds, Oblation |

**Die Tatsachen**, mit Quelle, Zeitpunkt und Ausfall:

| Tatsache | Quelle | erhoben | Ausfall |
|---|---|---|---|
| R, H, H_S | Wirkzeit des Gegners; für H_S dazu die Dauer der Serie aus der Tabelle | `TankbusterForecast.Update`, einmal je Bild nach der Rotation; im Plan auf „jetzt" vorgerückt | Wirken abgebrochen: verschwindet; neu begonnen: neue Nummer |
| P | Tabellen-Höchstwert (Summe der Serie) × Status, die über H_S stehen | dieselbe Erhebung | ungemessen: kein Plan; unter Damage Up gemessen: nicht gespeichert |
| B | LP + Barrieren über H_S (früheste) | dieselbe Erhebung | Barriere ohne gelisteten Status zählt nicht |
| Datensatz | Druck (`BaseAction.Use`), Bestätigung (Effekt-Handler), Status gesehen (Erhebung) | Spielthread bzw. Erhebung | Bestätigung fehlt: Datensatz verfällt nach einem GCD |
| Ablehnung | `CanUse` falsch außerhalb Animationssperre, eigenem Zauber und Sperre jeder Fähigkeit | Plan | – |
| Laufzeit, Abstand | letzter eigener Druck ohne Wirkzeit und ohne laufende Sperre: bis zur Bestätigung, bis zum Ende seiner Animationssperre | Spielthread bzw. Erhebung | vor der ersten Messung: Frist am Ende des Wirkens, Plätze ungezählt |
| Sperre | Status mit `LockActions` oder Amnesie, Restzeit aus dem Status | Plan | kein Ende genannt: für den Plan jetzt endend („Spielerweite Sperre und Frist“, Punkt 1) |
| BossModReborn | Zeitleiste, Ziele jedes vorhergesagten Treffers | Plugin-Abfrage | kein Modul: keine Vorhersage |

### Mechanik (Belege)

- *Unverwundbarkeiten* (xivapi, Blatt `Status`): Heiliger Boden 82 und 1302, Meteoritenfall 1836
  „Impervious to most attacks"; Holmgang 409, Undead Rebirth 3255, Invulnerability 4275
  „Most attacks cannot reduce your HP to less than 1". Im Code `StatusHelper.ImperviousStatus`,
  `StatusHelper.InvulnerabilityStatus`. Dauer und Abklingzeit: Tabelle „Die Abwehr der vier Tanks“.
- *Totenerweckung* (Job-Guide): Fällt die Gesundheit unter Living Dead auf 0, folgt Walking Dead; wird bis zu dessen
  Ablauf Heilung in Höhe der maximalen LP aufgenommen, folgt Undead Rebirth, sonst der Tod. Die geplante
  Totenerweckung verlagert den Tod auf eine Heilaufgabe (Abschnitt „Living Dead ist ein Zeitproblem, kein Zustandsproblem").
- *Wirkdauern und Werte* aus den Wirktexten; Urimpuls und Schiltron nur mit der Grundminderung, nicht der kurzen
  Zusatzwirkung der ersten Sekunden – das unterschätzt sie, die sichere Richtung.
- *Kategorie:* Alle vier Unverwundbarkeiten und alle Glieder des Plans sind Fähigkeiten (`ActionCategory` Ability,
  xivapi 12.10.2026).
- *Sperre:* Das Blatt `Status` trägt `LockActions` bei Stun („Unable to execute actions"), Schlaf, Versteinerung und
  rund 260 weiteren Status, etwa Deep Freeze, Down for the Count, Bubble Gaol. Amnesie (Zeilen 5, 1092, 4210: „Unable
  to use abilities") sperrt alle Fähigkeiten ohne dieses Feld. Silence und Pacification treffen nur Zauber und
  Waffenfertigkeiten (xivapi 12.10.2026).
- *Snapshot:* Der Schaden eines gewirkten Angriffs wird festgelegt, wenn der Wirkbalken endet, und später zugefügt;
  eine Minderung danach wirkt nicht mehr. Die LP-Untergrenze von Holmgang zählt, wenn sie beim Zufügen steht.
  Community-Quellen (consolegameswiki „Snapshot", akhmorning „Raiding Fundamentals", 12.10.2026), keine offizielle.
  Holmgang ist auch an zwei Treffern gemessen, Heiliger Boden und Meteoritenfall halten einen schon gemeldeten Treffer nicht auf („Ein gemeldeter Treffer, der tötet“). Ob sie zwischen dem Ende
  des Wirkbalkens und der Meldung noch zählen, ist unbelegt; der Plan drückt sie deshalb bis zum Ende des Wirkens (Abschnitt „Spielerweite Sperre und Frist").

### Grenzen

**Die Rechnung irrt zu viel Mittel,** wo der Höchstwert über dem typischen Treffer liegt, eine Heilung vor dem
Einschlag nicht zählt, Zusatzwirkungen fehlen, H die Sicherheitsmarge eines GCD trägt und ein Wert unter Verwundbarkeit mit mehr
Stapeln gemessen wurde als jetzt liegen (nur in der Wechsellage). Das kostet Abklingzeit, nicht Leben – im
schlimmsten Fall eine Unverwundbarkeit (240 bis 420 s) für einen Treffer, den Minderung getragen hätte; sie fehlt dann
beim nächsten wirklich tödlichen. Umgekehrt irrt die Messung fast nur nach unten (Konzept 13, „Was gemessen wird“): Ein Urteil „tödlich
auch mit allem" aus einem zu kleinen Wert ist erst recht richtig.

**Zu wenig Mittel** (der Tank fällt mit Plan):
- Ein Treffer über dem bisher gemessenen Höchstwert, etwa unter einer Stärkung des Bosses. Ein Treffer unter Damage Up
  wird nicht gespeichert, aber auch nicht hochgerechnet: Die Wirktexte nennen keine Stärke. Stärkungen unter anderem
  Namen bleiben unerkannt.
- Ein Wert unter Verwundbarkeit aus weniger Stapeln als jetzt.
- Ein zu niedrig gespeicherter Höchstwert (Konzept 13, „Grenzen der Messung“: eine unbezifferte Minderung beim Treffer). Mit „Spend only …"
  ist das schlimmer als ohne Tabelle: Der Plan wählt zu wenig und hält den Rest zurück. *Bilanz:* Es geschieht je Aktion höchstens bis zum ersten
  höheren Treffer, der den Wert hebt, und nur, wo der Unterschied den ganzen Abstand zur Linie der Unverwundbarkeit frisst (ab Werk 15 Prozentpunkte);
  bleibt danach etwas unter der Linie übrig, zieht er sie. Dem steht an jedem gemessenen Tankbuster die gesparte Abwehr für den nächsten gegenüber. Es überwiegt
  der Nutzen; ein Aufschlag auf jeden Wert kostete an jedem Tankbuster Mittel für einen Fall je Aktion.
- Über der Linie der Unverwundbarkeit, aber knapp: Nach dem Einschlag zählt die Rechnung nicht weiter, die Abwehr ist
  wieder frei, und die Linie ist seine Einstellung, nicht der gemessene Schadenseingang bis zur nächsten Heilung.

**Die Unverwundbarkeit kommt eher zu oft:** nur, wenn kein Bündel reicht – bei LP jetzt. Ein Tank, der tief in den
Tankbuster geht, bekommt sie eher, auch wenn ein Heiler ihn noch hochgeheilt hätte. Das ist der Preis von „ohne
Risiko"; die Neurechnung gibt sie zurück, wenn die Heilung vor dem Ziehen kommt.

**Lagen:**
- *Allein, Vierer-Instanz:* wirkt; die Regel braucht keinen Co-Tank.
- *Zwei RSR-Tanks:* Jeder plant für die Tankbuster auf ihn; die Reflexion des anderen zählt, sobald sie steht; Hilfe
  zwischen ihnen regelt die Triage.
- *BossModReborn ohne Modul:* unverändert; die Regel liest keine Vorhersage.
- *Stufensynchron:* Abwehr zählt nur, wenn erlernt; unterhalb der Stufe eines Merkmals gilt die Dauer aus dem
  Tooltip (A316), sonst ist die Aktion kein Kandidat. Der Tooltip folgt der synchronisierten Stufe (Konzept 03, „Die
  AoE-Zahl folgt den Wirktexten der Stufe“). Dass gemessene Anteile auf
  der Stufe ihres Inhalts vergleichbar bleiben, ist ein Schluss, nicht gemessen.
- *Mehrere Wirken auf dich:* geplant wird für das früheste gemessene; zurückgehalten wird dann nichts, außer eine Unverwundbarkeit deckt jedes Wirken (Z1). Liegen zwei in
  einem GCD, deckt ein Minderungsplan nur das erste.
- *Ein ungemessenes Wirken oder eine frühere BossModReborn-Vorhersage* neben einem gemessenen: Der Plan drückt, hält
  aber nichts zurück.
- *Ein Tankbuster nur als BossModReborn-Vorhersage, eine noch nie gemessene Aktion, ein Marker beim ersten Auftreten im
  Gebiet oder ohne Ziel des Spielers:* kein Plan; dann gilt die Abwehr ohne Messung (Abschnitt
  „Je vorhergesagtem Tankbuster eine große Minderung oder Schutzwall“) und die reaktive Unverwundbarkeit unter
  `HealthForDyingTanks`. Die Vorhersage nennt keine Aktion, und beim ersten Auftreten ist nichts gemessen – mehr als die
  reaktive Unverwundbarkeit gibt es dort ohne Annahme nicht. Ein Marker neben dem zielosen Wirken einer gemessenen
  Aktion ist geplant (Erkennung, A308), ein Marker ganz ohne Wirken mit dem gelernten Treffer (Abschnitt
  „Ein Marker ohne Wirken“). Wie lange der Marker gilt, steht unter „Tankbuster-Marker: Erkennung und Negativliste“; ein Cast, der erst danach beginnt, wird ihm nicht
  zugerechnet.
- *Tankwechsel:* hält bei bereiter Unverwundbarkeit, die RSR für jeden nächsten Treffer nutzen würde
  (`CustomRotation.InvulnerabilityUsable`).
- *Der Boss trägt den ganzen Kampf ein Damage Up:* kein Treffer wird gespeichert, kein Plan.

**Warum nicht die Staffelung allein:** Sie gibt je Tankbuster eine große Minderung. Ein gemessener Treffer, der zwei braucht,
tötet damit – seine Präzisierung nennt genau das –, und die reaktive Unverwundbarkeit zündet unter der
Sterbe-Schwelle, die ein Treffer von voller Gesundheit in einem Schritt überspringt. Die Staffelung aus seinem
Protokoll vom 01.10.2026 (zwei große auf einen Tankbuster, nichts auf den nächsten) entsteht im Plan nur, wenn jeder
Tankbuster zwei braucht, und dann ist der nächste mit der Unverwundbarkeit oder mit allem geplant.

### Tankbuster-Marker: Erkennung und Negativliste

**Ein Tankbustermarker auf einem Gruppenmitglied gilt als Tankbuster, außer er steht für dieses Gebiet und diese
Spielversion auf der Liste der Marker ohne Treffer.** Die Erkennung ist breit; was sie zu Unrecht fängt, lernt die
Negativliste im Spiel weg. Die breite Erkennung stammt aus WrathCombo (Konzept 15,
„V2: Tankbuster-Marker breiter erkennen“); die Negativliste ist seine Vorgabe vom 27.09.2026:
„negativliste ingame aufbauen, wenn ein vfx nachträglich als tankbuster falsifiziert wurde. (sicher speichern, nicht das gleiche debakel wie mit schadenstabelle bei aoe)"

**Erkennung (A189):** Die Tankbuster-Pfade sind Präfixe: `vfx/lockon/eff/tank` (jeder Tank-Marker) und
`vfx/lockon/eff/sharelaser2tank` (jeder geteilte Tank-Laser) statt der vier Einzelpfade; dazu stehen
begegnungsspezifische Pfade aus Upstream in der Liste (`DataCenter.TankbusterPaths`). Bei den Sammeltreffern
kommen `share_1` und der Sammelmarker aus San d'Oria: The Second Walk dazu. Die Pfade sind Spieldaten
(Asset-Namen), kein übernommener Code.

**Negativliste:** `TankbusterMarkerWatch`, nach seiner Vorgabe im Spiel aufgebaut und sicher gespeichert.
- **Beobachtung:** Jeder erkannte Marker auf einem Gruppenmitglied öffnet eine Beobachtung. Erreicht eine gegnerische
  Aktion das markierte Mitglied — Schaden jeder Höhe, auch geblockt, pariert oder von einer Barriere geschluckt, oder
  ein Treffer, den Unverwundbarkeit oder Ausweichen abwies; Auto-Attacken ausgenommen, Quelle anvisierbar oder
  unsichtbarer Helfer —, ist der Marker bestätigt. Endet die Beobachtung ohne solchen Treffer, ist der Pfad widerlegt
  und kommt auf die Liste. Die Erkennung (`UpdateTankbusterTargets`, `IsTankbusterVfxOn`) überspringt Pfade auf der
  Liste; was sie liest – `IsCastingTankVfx`, `IsTankbusterAimedAt` –, sieht sie nicht. Dieselbe Bestätigung sagt dem
  Tankwechsel, ob ein Treffer ein Tankbuster war (`RecordHit` meldet einen Marker, der nicht auf der Liste steht;
  „Tankwechsel nach einem Tankbuster: Geteiltes Leid auf den anderen Tank“), und sie lernt, welcher Treffer dem Marker
  folgte (`TankbusterMarkerHits`, „Ein Marker ohne Wirken“). Es zählt nicht nur die Effektart „Damage": Sonst widerlegte
  ein unter Sheltron geblockter oder unter Hallowed Ground abgewiesener Tankbuster seinen Marker (A211).
- **Je Gebiet und Boss, nicht je Pfad:** Ein Eintrag ist Gebiet, Pfad und Boss (`DataCenter.TankbusterMarkerKey`; „Ein
  Marker ohne Wirken“, *Der Boss gehört zum Schlüssel*). Derselbe Pfad dient
  in vielen Kämpfen (`tank_lockon02k1` am 23.10.2026 vor Blitzbogen, Goldene Klauen, Deftige Dachtel, Magieschock β und
  Energetische Ballung); kündigt er in einem Kampf keinen Treffer auf dem Markierten an, nimmt der Eintrag ihn nur
  diesem Gebiet und Boss. Dass es solche Kämpfe gibt, ist eine tragende Annahme ohne belegten Fall
  („Anforderungen und tragende Annahmen“, *Je Gebiet*). Einträge nur mit Pfad aus der Zeit vor dieser Teilung treffen
  kein Gebiet und bleiben unbeachtet in der Datei; der Marker gilt dort wieder als Tankbuster, bis ein Kampf im Gebiet
  anderes zeigt.
- **Eine bestätigte Beobachtung bleibt, bis ihr Marker die Warteschlange verlassen hat** (A340). Gut die Hälfte der Treffer
  kommt binnen fünf Sekunden (219 von 421; in seinem Protokoll vom 23.10.2026 3,1 bis 4,95 s nach der ersten Protokollzeile
  des Markers), die übrigen später („Wie lange ein Marker gilt“). Fall A340: Endete die Beobachtung mit dem Treffer, öffnete der
  noch stehende Marker im nächsten Durchlauf eine zweite, die kein weiterer Treffer bestätigte, und der Pfad kam auf die
  Liste. Beim nächsten Auftreten galt der Marker als verworfen, sein Treffer nahm ihn wieder herunter: Jeder zweite
  Marker eines echten Tankbusters bekam keine Abwehr, die nur an ihm hing (Hitzesublimierung um 17:56:58 und 17:58:46
  desselben Kampfes, dazwischen verworfen). Wo ein anderer Treffer den Markierten im Fenster der zweiten Beobachtung
  erreichte oder der Marker die Warteschlange vor dem Treffer verließ, blieb es aus. Spätere Treffer nach dem Ende der
  Beobachtung zählen nicht als die des Markers (A340).
- **Selbstkorrektur statt Zählschwelle:** Die Beobachtung läuft für gelistete Pfade weiter; bestätigt sie bei einem
  späteren Auftreten desselben Markers im selben Gebiet einen Treffer, nimmt sie den Eintrag wieder heraus. Ein Eintrag
  aus einem einmaligen Fehlschlag – Phasenwechsel, abgebrochener Zauber – kostet so eine ausgelassene Abwehr beim
  nächsten Auftreten und korrigiert sich dann; deshalb genügt eine Beobachtung, wo dem Marker im Gebiet noch nie ein
  Treffer folgte. Das gilt nur, wo der nächste Treffer wieder ins Fenster fällt („Wie lange ein Marker gilt“ in diesem
  Abschnitt, *Restrisiko*). Hat RSR dagegen schon gelernt, welcher Treffer dem Marker im Gebiet folgt, listet ihn erst
  ein zweiter Fehlschlag in Folge (A1322): Der erste wird am gelernten Treffer vermerkt, und jeder Treffer löscht den
  Vermerk, auch einer, der als Angriff auf alle nicht als Treffer des Markers gelernt wird. Grund: In 29 Mitschnitten blieb fünfmal
  der Treffer aus, obwohl der Gegner lebte, jedes Mal nach einem Marker, dem sonst einer folgt; listete schon einer, bekäme der Markierte
  beim nächsten Auftreten keine Abwehr, die nur am Marker hängt, in Savage oder Extreme ein ungeminderter Tankbuster.
  *Verworfen:* einen einmal bestätigten Pfad nie zu listen – fremder Schaden im Fenster hielte einen Marker ohne
  Tankbuster dann für immer in der Erkennung; mit dem zweiten Fehlschlag kostet er eine überflüssige Abwehr, dann ist er
  gelistet. *Preis:* Fallen zwei Fehlschläge in Folge, gilt das Verhalten eines Fehlschlags. Ein Eintrag sperrt nur in
  der Spielversion, in der der Marker ohne Treffer blieb; aus einer früheren Version übernommen, gilt der Marker wieder
  als Tankbuster (`DataCenter.MarkerLockHolds`; Konzept 13, „Stufe 4: Sperren nach Regel 6“).
- **Wann eine Beobachtung endet:** wenn der Marker die VFX-Warteschlange verlassen hat — dieselbe Warteschlange, aus der
  die Entscheidung liest — und jeder gegnerische Zauber, der lief, solange der Marker stand, geendet hat, plus ein GCD
  für das Eintreffen. Gezählt wird jede wirkende Figur der Gegnerseite (`DataCenter.CastingEnemies`): die angreifbaren Gegner, die
  unsichtbaren Helfer, was diese auch wirken, und ein Boss, den RSR gerade nicht angreift (A1846), nicht nur die Gegnerliste. Sonst
  fiel ein Treffer, den einer davon nach dem Marker wirkte, nach einem GCD hinter das Fenster (A334). Ein zu langes Fenster lässt anderen Schaden den Marker
  bestätigen, er bleibt Tankbuster — der Fehler liegt auf der sicheren Seite. Es zählen nicht nur Zauber, die schon beim
  Erscheinen liefen: Sonst lag ein Zauber, der erst nach dem Marker begann, außerhalb des Fensters (A211). Belegter Fall
  (BossModReborn, Kam'lanaut, Princely Blow): Marker, 0,3 s später beginnt der sichtbare Cast des Bosses (8,0 s), der
  Treffer des unsichtbaren Helfers kommt 8,3 s nach dem Marker. Ein Fenster aus fünf Sekunden plus einem GCD
  schlösse die Beobachtung vorher, und ein echter Tankbuster würde widerlegt; sein Pfad nennt „8sec“.
- **Ohne Urteil verworfen:** Das markierte Mitglied ist beim Ende tot oder nicht mehr in der Gruppe; der Kampf
  endet vorher; ein Gegner, der beim Erscheinen des Markers angreifbar war, ist beim Ende tot oder nicht mehr angreifbar
  (A1632). Sein Treffer kam nicht, weil er fiel oder die Phase wechselte, und das sagt über den Marker nichts. Es zählt
  jeder Gegner, nicht nur der mit den meisten LP: Welcher den Marker setzt, sagt der Effekt nicht. *Preis:* Fällt bei jedem
  Auftreten ein Gegner, wird ein Marker ohne Tankbuster nie gelistet und kostet jedes Mal eine Abwehr.
- **Was die Mitschnitte zeigen** (29 ACT-Mitschnitte, 497 Tankbustermarker, Fenster 20 s): 458 mit Treffer, 39 ohne. In 32 war
  der Gegner vorher gefallen, 2 endeten mit dem Gebiet, in 5 lebte er. Von 104 Schlüsseln aus Gebiet, Boss und Pfad blieben vier
  ganz ohne Treffer, mit elf Markern, jedes Mal nach dem Tod des Gegners. Acht davon in Necron (Extrem, Gebiet 1296):
  Der Marker kündigt dort einen echten Tankbuster an (BossModReborn führt den Griff der Hand als solchen, 5 s Wirkzeit; Werkzeugquelle), und die Gruppe tötet
  die Eiskalte Hand vor dem Treffer. Zählte das als Fehlschlag, stünde er auf der Liste, und der Tank, dessen Hand einmal nicht rechtzeitig
  fällt, bekäme den Treffer ohne die Abwehr, die nur am Marker hängt.
- **Speicherung:** `TankbusterMarkerWithoutHit.json` im Konfigurationsordner, kein Download. Die frühere Datei
  `TankbusterMarkerFalsified.json` wird nicht gelesen: Ihre Einträge entstanden unter dem fehlerhaften Kriterium
  (geblockt, pariert oder abgewiesen galt als kein Treffer, A211). Ein zu Unrecht gelisteter echter Tankbuster hätte
  einmal keine Abwehr bekommen. Ein zu Unrecht gestrichener Eintrag kostet dagegen nur eine überflüssige Abwehr, bis er
  neu gelernt ist. Es gelten die Schutzwege aller Listen: nie geschrieben, wenn nicht geladen; atomar über eine
  Temporärdatei; eine unlesbare Datei wird beiseitegelegt statt überschrieben. Geändert wird die Liste nur im
  Spielthread, geschrieben wird eine dort gezogene Kopie, auch im Gesamtspeichern (A224). Zurücksetzen: Datei löschen
  (`.claude/rules/code.md`, „Keine Funktion ohne Bedarf“).

**Wie lange ein Marker gilt** (A1321): bis sein Treffer kommt, längstens die größte von drei Zeiten plus ein GCD –
fünf Sekunden (Upstreams Wert für eine unbekannte Dauer, `MajorUpdater`), die Sekunden, die sein Pfad nennt
(`tank_lockonae_6m_8s_01x`, `tank_laser_7sec_lockon01p`, `tank_lockon04_7sk1`), und der längste im Gebiet nach ihm
gemessene Verzug. Bis dahin steht er in der Warteschlange, aus der Erkennung, Plan, Hilfe und Beobachtung lesen
(`TankbusterMarkerWatch.StillDue`). Nach seinem Treffer bleibt er nur noch bis zu den fünf Sekunden.
- *Gemessen* an 27 Mitschnitten (460 Tankbustermarker auf Spielern, 421 mit einem gegnerischen Treffer binnen 20 s): 202
  Treffer kamen später als fünf Sekunden, 13 später als 7,5 s. Die Dauer im Pfad trifft zu: „5s“ 4,7 bis 6,2 s, „6s“
  5,5 s, „7s“ 7,0 bis 8,0 s, „8s“ 8,3 bis 8,5 s [Schätzung: der erste Treffer einer Aktion ohne Auto-Attacke ist der des
  Markers; eine Aktion mit 11 bis 17 s nach einem „8s“-Marker ist eine andere].
- *Warum:* Galt der Marker nur fünf Sekunden, endeten Abwehr, Hilfe und Plan bei fast der Hälfte vor dem Treffer, bei
  einem „8s“-Marker mehr als drei Sekunden vorher; eine Unverwundbarkeit, die erst kurz vor dem Treffer fällt, kam dann
  nicht. Und ein Marker, dessen Treffer nach fünf Sekunden plus einem GCD kam, ohne dass ein Zauber lief, wurde
  widerlegt und blieb es.
- *Preis:* Ein Marker, dem kein Treffer folgt, hält die Abwehr bis zu einem GCD länger offen als ohne diese Regel (bei
  „8s“ bis zu drei Sekunden dazu). Wiederholt sich das, steht er auf der Negativliste.
- *Verworfen:* die Beobachtung eines gelisteten Markers bis zum nächsten Einzelzielzauber auf den Markierten offen zu
  halten. Ein Zauber anderer Herkunft striche einen zu Recht gelisteten Pfad; die Dauer aus Pfad und Messung braucht das
  nicht.
- *Restrisiko:* Ein Marker ohne Sekunden im Pfad, dessen Treffer stets später als fünf Sekunden und zwei GCDs kommt und
  dessen Zauber nicht läuft, solange er steht, würde widerlegt und bliebe es. In der Erhebung (460 Marker) ist keiner belegt.
- Die Restwirkzeit der Figur, auf der der Effekt liegt, gilt als Dauer nur bei einer gegnerischen Figur, die den Angriff
  selbst wirkt (`Service.ActorVfxCreateDetour`), nicht beim markierten Mitglied, dessen Zauber sein eigener ist (A334):
  Sonst zählte ein Marker auf einem Heiler mit 1,5 s Restwirkzeit 1,5 s statt fünf.

### Ein Marker ohne Wirken

**Ein Tankbustermarker auf dir, zu dem kein Wirken kommt, wird mit dem Treffer geplant, der demselben Marker im selben
Gebiet zuletzt folgte** (A340). Die Tabelle misst den Treffer nach einem Marker als Tankbuster. Ohne diese Regel stünde
gegen einen Marker allein nur die Staffelung und die Unverwundbarkeit unter der Linie, die ein Treffer von voller
Gesundheit in einem Schritt überspringt. In seinem Protokoll vom 23.10.2026 (Heiler) kamen 8 von 14 Markern auf Tanks
ohne Wirken in der Entscheidungszeile, darunter vor Blitzga und Blitzbogen, die danach gemessen wurden.

- **Gelernt** (`TankbusterMarkerWatch`, `TankbusterMarkerHits.json`, kein Download): Bestätigt ein Treffer einen Marker
  auf einem Gruppenmitglied, gleich welchem, merkt RSR für Gebiet, Pfad und Boss die Aktion des ersten Treffers und die Zeit
  vom Erscheinen des Markers bis zu ihm – als Aktion die Id, unter der die Tabelle seine Serie ablegt, die des Casts,
  wenn einer ihn erklärt (Konzept 13, „Was gemessen wird“, A454). Eine Aktion, die schon die ganze Gruppe traf, bestätigt den Marker, wird
  aber nicht gelernt (Raidwide-Regel, A337). Folgt beim nächsten Mal eine andere Aktion, ersetzt sie den Eintrag;
  dieselbe Aktion behält die kürzeste Zeit, damit eine danach getaktete Abwehr eher früh als spät kommt, und die längste
  für das Ende des Plans. Über
  Spielversionen widerlegt nach Konzept 13, „Stufe 6: Senken der nur schützend gelesenen Speicher“ (Markertreffer), sobald drei Messungen in Folge um
  mehr als 0,2 s später kommen und zusammenpassen.
- **Genutzt** (`TankbusterForecast`, `Learned`): Steht ein nicht verworfener Marker auf dir, kommt kein Wirken auf dich
  zu und hat die Tabelle die gelernte Aktion gemessen, gilt sie als Tankbuster auf dich, fällig nach der gelernten Zeit
  ab dem Erscheinen des Markers. Gerechnet wird ohne Debuffs am Gegner – wer trifft, ist vor dem Treffer nicht bekannt, und
  dein Ziel muss es nicht sein –; Reprisal und Ähnliches zählen nicht und werden nicht geplant. Der Plan wählt
  Bündel oder Unverwundbarkeit wie sonst, mit Summe und Dauer der Serie, die unter der gelernten Aktion liegt (Konzept
  13, A454). Ohne Ziel des Spielers oder ohne Treffer nach dem längsten gemessenen Verzug kein Plan. Fällig ist
  der Treffer nach dem kürzesten gemessenen Verzug derselben Aktion, und offen bleibt der Plan bis zum längsten; dazwischen
  gilt der Treffer als jeden Augenblick fällig (A1321). Eine Unverwundbarkeit, die bis dahin nicht fiel, geht dann sofort.
  Streut der Verzug (Konzept 13, „Stufe 6: Senken der nur schützend gelesenen Speicher“, Markertreffer), liegt der
  Horizont des Plans um den Rest bis zum längsten Verzug später, wie bei einer Serie bis zu ihrem letzten Treffer: Ein
  Mittel von 8 s, auf den frühen Treffer gedrückt, wäre vor einem 11 s späteren zu Ende.
  Wer nur den kürzesten Verzug kennt, beendet den Plan vor jedem Treffer, der später kommt. 
- **Der Boss gehört zum Schlüssel** (A1388): Ein Eintrag gilt für Gebiet, Pfad und den Gegner mit den meisten maximalen
  LP unter den Angreifbaren, während der Marker erscheint (Namenszeile, sprachunabhängig).
  - *Im Kampf:* In 27 Mitschnitten kündigte derselbe Marker in 24 von 64 Paaren aus Gebiet und Pfad verschiedene Aktionen
    an, meist die von verschiedenen Bossen: in Mistwake Goldene Klauen und Blitzbogen, 20- und 10-mal; in the Tower at
    Paradigm's Breach vier. Vor 83 von 412 Treffern stand der Eintrag einer anderen Aktion, und der Tank plante mit deren
    Schaden und Verzug: in Windurst mit 5,1 statt 6,2 s.
  - *Warum die meisten LP und nicht der Gegner, der den Markierten angreift:* Den Treffer bringt oft ein Helfer, und ein
    Marker kann auf dem liegen, den gerade niemand angreift. Zwei Bosse zugleich (Hänsel und Gretel) teilen einen
    Eintrag; ihre Treffer kamen gleich spät.
  - *Dieselbe Trennung gilt für die Negativliste:* Ein Marker, dem bei einem Boss nichts folgt, bleibt beim nächsten ein
    Tankbuster.
  - *Preis:* Jeder Boss lernt für sich: Sein erster Marker hat noch keinen gelernten Treffer, und ein Marker ohne Treffer
    kostet je Boss einmal eine Abwehr. Ein Eintrag ohne Gegner aus einer älteren Datei gilt weiter für jeden Boss, bis
    dieser seinen eigenen hat; auf der Negativliste zählt er nicht mehr. Kündigt ein Boss mit einem Marker zwei Aktionen
    an (Promathia: Komet und Meteor, beide nach 5,1 s), gilt weiter die zuletzt gesehene.
- **Zurückgehalten wird nur unter der geplanten Unverwundbarkeit,** die jeden Treffer abhält. Ein Bündel hält die
  Staffelung nicht zurück: Kündigt der Marker diesmal einen anderen Treffer an, ließe ein Bündel für den gelernten den
  Tank mit weniger als der Abwehr des Markers. Damit gibt RSR hier mehr aus, als „Spend only the mitigation a measured
  tankbuster needs" verspricht – der Text gilt dem gemessenen Tankbuster, und welcher kommt, ist hier eine Vorhersage,
  kein Wirken (Stufe 3 der Rangordnung gegen Stufe 1).
- **Was geschieht, wenn die Annahme nicht stimmt:** Folgt diesmal ein kleinerer Treffer, war die Unverwundbarkeit
  vielleicht vergeudet, und der Eintrag ersetzt sich. Folgt ein größerer, steht wenigstens die Staffelung, wie ohne
  Plan. Kommt der Treffer früher als je zuvor, kann die Unverwundbarkeit noch ausstehen, während die Staffelung
  zurückgehalten wird – nur beim frühesten Auftreten, weil die kürzeste Zeit gilt. Die Zeit ist auf Seite des Clients
  gemessen (Erscheinen des Effekts bis zum Effekt-Handler).
- **Im Protokoll:** „tankbuster coming at you (learned from the marker on you)". Ein Treffer nach einem Marker, für den
  weder Wirken noch gelernter Treffer vorlag, schreibt weiter „no cast taken for it".

### Prüfmittel

- `tankbuster_model.py` (CI, sobald sich das Skript ändert; A323) setzt die Regeln dieses Abschnitts um – nicht den Code – und lässt sie gegen eine
  simulierte Welt laufen: Bilder unterschiedlicher Länge mit Rucklern, Erhebung nach der Rotation, Laufzeit zum
  Server, Status vor oder nach der Bestätigung, Ablehnungen, ein Stun beim Druck der Unverwundbarkeit, Abschütteln und
  Urflackern als freie Pfade, andere Pfade, die jederzeit drücken wollen, alle vier Schalterstellungen, knappe
  Treffer, bei denen jedes Glied gebraucht wird; ein Stun, der alle Pfade sperrt (A307) (im Fenster, kurz vor dem
  Ende, vom Anfang bis kurz vor das Ende), und der Einschlag nach dem Snapshot: Eine Minderung zählt, wenn der Server
  sie bis zum Ende des Wirkens angewandt hat, Holmgang bis zum Zufügen.
  - Geprüft: überlebt, was der Plan überlebbar nannte (an der wahren Welt); nach der Unverwundbarkeit nichts
    Bewertetes mehr; die Unverwundbarkeit nie, solange ein Bündel reicht; jedes gedrückte Glied steht am Einschlag und
    wird bis dahin genau einmal gezählt; ein freier Pfad macht aus einem überlebten Treffer keinen Tod und erzwingt
    keine Unverwundbarkeit; „alles" nur, solange die Unverwundbarkeit nicht verfügbar ist; keine Minderung des Plans
    kommt nach dem Snapshot an (O10); bleibt nach einem Stun ein Druck und ist die Unverwundbarkeit verfügbar, überlebt
    der Tank (O11); ein Tankbuster aus mehreren Treffern (A454): Was der Plan überlebbar nannte, übersteht jeden
    Treffer der Serie unter dem, was bei ihm wirklich steht (O12).
  - Der Selbsttest schaltet je einzeln bekannte Defekte ein, und jeder muss gefunden werden: Aufzeichnungen gegen den
    Horizont auf einer anderen, groben Uhr; die Statusliste vor der Aufzeichnung gefragt; die Erneuerung an einer
    geteilten Statusliste beurteilt; ein abgelehntes Glied zählt nur, solange mehr als zwei GCDs bleiben; Abschütteln
    übergeht gedrückte und gebrauchte Glieder; Urflackern auf ein Mitglied übergeht den Plan; das Zurückhalten übergeht
    die anderen Pfade der Rotation; eine Ablehnung der Unverwundbarkeit ohne Neuversuch macht „alles" (A267); ein Bündel
    überlebt bis null statt bis zur Linie der Unverwundbarkeit; eine Ablehnung unter Stun nimmt das Glied einen GCD aus
    dem Plan (A307); eine Minderung wird bis zum Ende des Wirkens gedrückt statt bis zur gemessenen Laufzeit davor
    (A307); ein Bündel wird gewählt, ob seine Glieder vor der Frist noch hineinpassen oder nicht (A307); die Tabelle
    bewertet eine Serie nach ihrem größten Treffer, und die Summe der Serie zählt ohne ihre Dauer (A454); die
    Unverwundbarkeit geht, sobald sie den ersten Treffer deckt; sie gilt als deckend, sobald sie bis zum ersten Treffer
    reicht, oder erst, wenn sie bis zum letzten der Serie reicht, auch wo keine so weit reicht.
  - Ausgelassen: ein langer Stun, bevor der Abstand der Drücke gemessen ist („Grenzen“ unter „Spielerweite Sperre und
    Frist“).
  - Nicht abgedeckt, dort trägt nur die Herleitung: ein zweites Wirken und BossModReborn-Vorhersagen, Befehle, die
    Unverwundbarkeit nach einem Bündel bei fallenden LP, Minderung je Schadensart, die Kopplung über Oath, die anderen
    drei Tanks (gleiche Rechnung, andere Zahlen). Das Modell übernimmt H = R + GCD und H_S = H + Dauer der Serie
    (Abschnitt „Die Rechnung", A315, A454) und die gemessene Serie als gegeben; wie sie gemessen wird (Konzept 13, „Was gemessen wird“),
    bildet es nicht ab.
- `DefenseTrace.log` schreibt je Wirken auf dich „tankbuster coming at you: … takes …% … you have …%", je Änderung des
  Plans „tankbuster plan for … : Rampart + Damnation, leaving …% against …%" (oder „survivable as it stands, nothing
  spent", „the invulnerability already covers it, nothing else", „nothing less survives it: the invulnerability",
  „nothing survives it and no invulnerability, everything goes (…)"), je Ablehnung einer Minderung eine Zeile und je
  Druck die „used"-Zeile. Nachgesteuert wird über die Tabelle: Jeder höhere Treffer hebt ihren Wert, und der Plan
  rechnet je Durchlauf neu.
- Prüfgrad: Modell, Prüfskripte, Compile über die CI; im Spiel nicht beobachtet.

## Die Abwehr im Pull

**Sachstand.** Die Einzelabwehr öffnet im Pull nach der Gegnerzahl: mindestens
„Use tank mitigation when this many enemies target you" (ab Werk 2) Gegner in 3 Yalm, die ihn anvisieren, mindestens
einen davon hat er selbst angegriffen, ein Gegner hat ihn in diesem Kampf getroffen (A818; „getroffen“ wie in Konzept
08, „Ohne Heiler: den eigenen Tod hinauszögern“, Punkt 1: zwei Trainingspuppen halten ihn als Ziel und treffen nie), und
seine Gesundheit liegt höchstens bei „Use tank mitigation below this HP" (ab Werk 100 %, also immer); nur diese
Pull-Regel liest den Pegel, eine Minderung vor einem Tankbuster geht bei jeder Gesundheit, weil sie vor dem Treffer
liegen muss. Wie viele Gegner sonst in der Nähe stehen, zählt nicht (A393). Nur die kurze Minderung (Sheltron und
Holy Sheltron, Raw Intuition und Bloodwhetting, Heart of Stone und Heart of Corundum) fällt sofort; The Blackest Night
folgt Konzept 10. Die große Minderung – Guardian oder Sentinel, Damnation oder Vengeance, Shadowed Vigil oder Shadow Wall,
Great Nebula oder Nebula –, Schutzwall, Reflexion, Abtausch für seinen Slow und die mittleren Abklingzeiten (Camouflage,
Bulwark, Dark Mind, Oblation auf sich) warten, bis seine Gesundheit beim gemessenen Netto-Verlauf innerhalb ihrer
eigenen Wirkdauer unter „Health your mitigation waits for" (ab Werk 25 %) fiele
(`CustomRotation.BigMitigationHeldInPull`, `GetHealthRatioIn` mit der selbstkorrigierten Zeit bis zum Tod; Wirkdauer aus
den Wirktexten, bei Abtausch die 15 s der Verlangsamung, nicht die 6 s des Rückstoßschutzes). Kampfrausch hat seine eigene
Verlaufsregel. Reflexion hält eine zentrale Stelle (`BaseAction.CanUse`) für jede Rotation zurück, auch für fremde. Vor
dem ersten Verlauf – bis 2,5 s nach dem letzten Hochstand seiner LP – warten sie auch. Ein nachgezogenes Rudel beginnt die Frist nicht neu, solange er
weiter fällt; füllt ihn eine Heilung wieder auf, beginnt sie neu, dann bei hoher Gesundheit. Danach geht jede, sobald sie
gebraucht wird; feste Abstände gibt es dann nicht, sie schließen einander nur über ihren Status aus. Option
„Hold mitigation in a pull until your health needs it", ab Werk an.

*Aus:* Alles geht zu Beginn jedes Pulls, eines je Einwebeplatz; die große Minderung und Schutzwall schließen einander nur über ihren Status aus, die
zweite folgt also, wenn die erste endet. Im Modell steht das als „ohne“ – mehr Tote in jedem Fall.

Die Rückhaltung gilt nur, wenn allein der Pull die Abwehr geöffnet hat. Ein bekannter Tankbuster auf ihn
– Marker, Wirken aus der Tankbuster-Liste oder der gemessenen Tabelle –, eine Tankbuster-Vorhersage von
BossModReborn, die ihm gilt, oder sein Befehl heben sie auf (`TankbusterOnPlayerOpensDefence`).

*Ein Tankbuster auf den anderen Tank* (A1780) hebt sie nur für Reflexion auf, denn nur sie mindert dessen Treffer. Alles übrige schützt allein ihn.
- *Im Kampf:* Ein Nebentank hält zwei Adds, der Boss wirkt den Tankbuster auf den Haupttank. Schattenwacht, Schutzwall und Abtausch bleiben liegen, bis sein eigener Verlauf sie braucht oder sein eigener Tankbuster kommt.
  Ohne die Trennung gingen sie in diesem Fenster hinaus und fehlten ihm 90 bis 120 s.
- *Wem eine Vorhersage gilt,* beantwortet für alle Leser eine Stelle (`BMRTankbusterTakenOnPlayerIn`): wen sie nennt; nennt sie niemanden, dem Tank, außer die Lage zeigt auf den anderen Tank, und
  einem Nicht-Tank nur ohne Tank in der Gruppe.
- *Gegenposition:* Der Haupttank könnte sterben, und dann trägt der Nebentank alles – dann steigt sein gemessener Verlauf, und die Minderung geht. *Preis:* Nennt die Vorhersage niemanden und trifft sie ihn gegen die Lage,
  trifft ihn dieser eine ohne große Minderung; danach gilt die Näherung in diesem Gebiet nicht mehr.

Das ungelistete Wirken eines
Gegners auf sein Ziel öffnet die Abwehr, hebt die Rückhaltung aber nicht auf: Es trifft jeden nicht unterbrechbaren
Trash-Zauber im Pull, und mit dem ersten fiel die Rückhaltung weg (A395). Sein Preis: Wirkt ein Boss mit Adds an ihm (oder
allein, wenn die Gegnerzahl auf 1 steht) einen Tankbuster, den weder Liste noch Tabelle noch Marker noch BossModReborn
kennen, trifft der erste ohne große Minderung – die kurze liegt, und die kritische Klasse hebt die Rückhaltung auf. Die
Tabelle lernt ihn aus diesem ersten Treffer (A452), gekennzeichnet als nur als Wirken auf das Ziel bekannt. Ab dem
zweiten plant RSR für ihn (Abschnitt „Gemessener Tankbuster: das geringste Mittel"), die Unverwundbarkeit eingeschlossen.
Ein bekannter Tankbuster ist er damit nicht: Er öffnet die Abwehr nicht ohne Rückhaltung, und der Plan hält für ihn
nichts weiter zurück – sonst höbe jeder gelernte Trash-Zauber im Pull die Rückhaltung auf.
Als strategische Rückhaltung läuft sie über die universelle Schicht (`HoldSingleDefense`): Steht er oder ein Tank in
der kritischen Klasse oder brächte ein gemessener Tankbuster einen Tank dorthin, fällt sie weg. Lebt kein Heiler, entfällt die Rückhaltung ganz (Abschnitt „Ohne
Heiler: den eigenen Tod hinauszögern").

Eine Methode für alle vier Tanks: `StaggeredBigMitigation(big, upgraded)`; Paladin, Krieger, Dunkelritter und
Revolverklinge rufen sie mit ihren Aktionen auf.

**Warum.** Die Gegnerzahl sagt, dass ein Pull da ist, nicht, ob er die großen Abklingzeiten braucht – zwei schwache
Gegner kosteten eine große Minderung, die beim nächsten großen Pull fehlte. Ob ein Pull bewältigbar ist, misst der
Verlauf, netto nach jeder Heilung und Minderung (Konzept 08, „Wozu die Aussetzbedingungen da sind“, Absatz
„Bewältigbar wird gemessen, nicht gesetzt“). Die Gegnerzahl bleibt der Vorbote für das, was nach 15 bis 25 s wieder da
ist: die kurze Minderung. Reflexion (60 s), die mittleren (60 bis 90 s) und Abtausch (120 s) sind das nicht: Sofort
gewirkt laufen sie nebeneinander in den ersten 15 s eines Pulls ab, den sein Heiler oft trägt, und fehlen, wenn der
Verlauf kippt – entgegen „Strecken statt stapeln“ und „Heilung vor Minderung“ (Konzept 08, „Antwort“). Die Linie ist seine Haltung – wie nah am Rand er die
großen Abklingzeiten zurückhält –, also eine Einstellung; die Laufzeit urteilt, ob die Lage sie erreicht (Konzept 18,
„Haltung mit Laufzeiturteil").

**Modell** (`tank_pull_defense_model.py --paired 1500`, Regelkreis: ein Heiler heilt nach der Vorausschau, der Tank antwortet nach der
Regel; je Fall 1500 zufällige Dungeon-Läufe zu 20 Pulls – kleine Rudel, Wall-to-Wall-Pulls von 6 bis 12 Gegnern,
einzelne starke Gegner; je 100 Läufe, jede Regel auf denselben Zufallsfolgen, Linie 25 %, gerechnet am 31.12.2026; die mittlere Abklingzeit
als eine zu 15 % für 15 s alle 90 s). „Ohne“ ist die ausgeschaltete Option, „große“ die Rückhaltung nur für große Minderung und Schutzwall, „alle“
die gebaute für alles außer der kurzen Minderung, „auch kurze“ hält auch diese:

| Fall | ohne: Tote / s unter 30 % / GCD-Heilungen | große | alle (gebaut) | auch kurze |
|---|---|---|---|---|
| Grundfall | 10,5 / 431 / 5772 | 1,9 / 161 / 6017 | 2,2 / 113 / 6214 | 2,1 / 123 / 6602 |
| 25 % mehr Schaden | 132,3 / 1883 / 7647 | 70,6 / 1302 / 7864 | 48,7 / 1009 / 7972 | 52,5 / 1215 / 8379 |
| schwächerer Heiler | 66,3 / 1421 / 7035 | 26,1 / 883 / 7300 | 19,4 / 581 / 7372 | 18,9 / 712 / 7820 |
| großer Pull, die ersten 4 s doppelt hart | 51,6 / 1267 / 6841 | 19,8 / 780 / 6995 | 18,8 / 730 / 7144 | 22,5 / 1287 / 7519 |

Gegen „große“ sterben unter „alle“ in denselben Läufen weniger (je 100 Läufe, ± Standardfehler): 21,9 ± 2,2 bei mehr
Schaden, 6,7 ± 1,4 beim schwächeren Heiler; beim harten Auftakt (1,0 ± 1,3) und im Grundfall (−0,3 ± 0,5) ist kein Unterschied belegt. Der
Preis: 1 bis 3 % mehr GCD-Heilungen als „große“, 4 bis 8 % mehr als „ohne“, und beim harten Auftakt steht er in den ersten 5 s der großen Pulls 118 statt 75 s
(„große“) oder 66 s („ohne“) je 100 Läufe unter 30 % (300 Läufe).

**Die Linie.** Sie wird mit dem Netz gerechnet, das RSR im Kampf hat: In der kritischen Klasse (15 % einen GCD voraus)
fällt die Rückhaltung weg, und die Unverwundbarkeit wird gezogen (Modell: 10 s, alle 300 s). Tote / gezogene
Unverwundbarkeiten / GCD-Heilungen / Sekunden unter 30 % je 100 Läufe, alle Linien auf denselben Zufallsfolgen, 15 bis 30 % mit 4000 Läufen je Zelle, 10 und 40 %
mit 1500, gerechnet am 31.12.2026:

| Linie | Grundfall | 25 % mehr Schaden | schwächerer Heiler | harter Auftakt |
|---|---|---|---|---|
| 10 % | 0,0 / 17 / 6546 / 348 | 11,1 / 103 / 7957 / 1228 | 2,9 / 71 / 7509 / 1043 | 2,3 / 76 / 7314 / 685 |
| 15 % | 0,0 / 13 / 6406 / 173 | 9,7 / 82 / 7885 / 925 | 2,2 / 52 / 7413 / 738 | 2,7 / 70 / 7179 / 496 |
| 20 % | 0,1 / 14 / 6271 / 65 | 9,0 / 76 / 7795 / 658 | 1,6 / 48 / 7301 / 449 | 2,4 / 67 / 7057 / 410 |
| 25 % (ab Werk) | 0,1 / 16 / 6138 / 45 | 9,2 / 80 / 7673 / 506 | 1,9 / 50 / 7172 / 299 | 2,5 / 62 / 6934 / 369 |
| 30 % | 0,1 / 19 / 5983 / 47 | 11,7 / 82 / 7554 / 480 | 2,5 / 54 / 7045 / 266 | 3,4 / 62 / 6802 / 368 |
| 40 % | 0,3 / 27 / 5670 / 76 | 20,1 / 100 / 7344 / 583 | 4,1 / 67 / 6792 / 333 | 3,5 / 68 / 6558 / 376 |

*Ab Werk 25 %.* Über die vier Fälle zusammen kostet 30 % gegen 25 % in denselben Läufen 3,9 ± 0,8 Tote mehr, gegen 20 % 4,6 ± 0,8 und gegen 15 %
3,0 ± 0,9. Zwischen 15, 20 und 25 % ist kein Unterschied der Tode belegt; dort entscheidet der Heiler: Jede tiefere Linie kostet ihn GCDs (20 % gegen 25 %: 1,6 bis 2,2 % mehr)
und lässt den Tank länger tief stehen. 25 % ist die höchste Linie ohne belegten Preis an Toden. *Preis gegen 30 %:* 1,6 bis 2,6 % mehr GCD-Heilungen. Ohne das Netz sieht eine tiefere
Linie sicherer aus, als sie ist, weil dann erst der Fall auf null zählt und nicht, dass der Tank schon vorher seine Unverwundbarkeit braucht. Mit dem Netz hält der
Vorsprung der Regel „alle“ vor „große“: 8,8 statt 20,7 Tote bei mehr Schaden (11,9 ± 1,3), 1,9 statt 4,9 beim
schwächeren Heiler (3,0 ± 0,6), beide mit 26 Unverwundbarkeiten je 100 Läufe weniger; beim harten Auftakt (3,1 gegen
3,9)
und im Grundfall ist kein Unterschied der Tode belegt.

**Unter der Stufe der kurzen Minderung** (Stufensynchronisation: Paladin unter 35, Krieger unter 56, Revolverklinge unter 68, Dunkelritter unter
70) drückt der Tank in den ersten Sekunden eines Pulls nichts; jede Minderung wartet auf den Verlauf. Das ist auch dort die bessere Regel. Tote je
100 Läufe gegen „alles sofort“, 200 gepaarte Läufe mit dem Netz, gerechnet am 31.12.2026:

| Fall | ohne die kurze: alles sofort / warten | nur Schutzwall und Reflexion: alles sofort / warten |
|---|---|---|
| Grundfall | 6,5 / 0,5 | 22,0 / 8,0 |
| 25 % mehr Schaden | 67,5 / 17,5 | 191,5 / 144,0 |
| schwächerer Heiler | 30,5 / 3,5 | 98,5 / 59,0 |
| harter Auftakt | 25,5 / 8,5 | 81,0 / 58,0 |

*Preis:* Der Heiler wirkt 2 bis 12 % mehr GCD-Heilungen. Zeichen dafür, dass der Verlauf die Abwehr ruft, bevor es zu spät ist: Die Zeit unter 30 % LP ist mit
der Rückhaltung kürzer oder im Rahmen der Streuung gleich.

**Bilanz im Kampf.** *Stärke:* Ein Rudel, durch das ihn sein Heiler trägt, kostet keine große Abklingzeit; der
Wall-to-Wall-Pull danach hat sie. Fällt er schnell, kommt sie, sobald der Verlauf es zeigt, und die zweite ohne Wartezeit
nach der ersten; Reflexion, Abtausch und die mittlere liegen dann über dem Fall statt über dem Auftakt. *Schwäche:* Die
ersten 2,5 s eines Pulls nur mit der kurzen Minderung; bei hartem Auftakt steht er dort länger tief (Modell). Mehr
GCD-Heilungen des Heilers, 4 bis 8 % gegenüber der ausgeschalteten Option, also so viele Angriffe
weniger. In einem Pull, den der Heiler ganz trägt, bleiben die Mittel ungenutzt; sie hätten dort nichts entschieden.
*Chance:* Ein menschlicher Heiler, der
spät heilt, löst sie über den Verlauf früher aus – die Regel misst das Ergebnis, nicht seine Absicht. *Bedrohung:* Ein
Rudel, das in den ersten Sekunden sehr hart zuschlägt (Zauber aller Gegner zugleich); gerechnet als doppelter Auftakt,
dort nicht schlechter als ohne Rückhaltung, mit der Gefahrenklasse als Netz. *Überwiegt:* der Nutzen, deutlich – weniger Tote und
weniger Zeit tief in jedem gerechneten Fall.

**Ausgeschlossen.** *Ein Mindestanteil der Gegner in 25 Yalm, die bei ihm stehen* (Upstream, mehr als 30 %, ohne
Begründung im Code; A393): Er zählte ungezogene Rudel, Zauberer auf Distanz und die Gegner am anderen Tank
gegen ihn. Hält er drei Gegner und stehen zwei ungezogene Rudel zu je vier 20 Yalm entfernt, waren es 3 von 11 – die
Abwehr blieb zu, obwohl die Einstellung erfüllt war; ebenso bei zwei Nahkämpfern und fünf Zauberern, die auf ihn
wirken, und im Allianzraid, wenn der andere Tank mehr Adds in der Nähe hält. Das Modell rechnete ohne ihn; was ein
Pull über die Zahl hinaus braucht, misst der Verlauf. *Ein zusätzlicher Auslöser bei weniger Gegnern* (die Abwehr öffnet auch bei einem Gegner, wenn der
Verlauf fällt): im Modell in jedem Fall schlechter, weil er Abklingzeiten an einzelnen starken Gegnern verbraucht, die
der Heiler trägt. *Die große sofort ab sechs Gegnern:* gegen die gebaute Regel 44,8 ± 4,2 Tote mehr
über die vier Fälle (Grundfall 4,3 statt 2,2, harter Auftakt 22,9 statt 18,8); die Sechs leitet sich aus nichts ab. *Die feste Staffel unter der Rückhaltung
behalten:* 47,5 ± 4,0 Tote mehr (Grundfall 3,9 statt 2,2), und auch gegen „große“ ohne Staffel mehr in jedem Fall. *Auch die kurze Minderung halten:* über die vier Fälle 6,7 ± 2,6
Tote mehr, und der Heiler heilt 5 bis 6 % mehr (Tabelle). *Reflexion an ihren Aufrufstellen halten:* Jede
Rotation müsste die Rückhaltung selbst tragen, auch fremde – der Grund für die zentrale Stelle.
*Abtausch sofort lassen, weil er den Weißmagier Sanctus aufsparen lässt* (Konzept 08, „Die Aussetzregeln des Sanctus
(Weißmagier)“): Ohne ihn beginnt die Betäubungskette sofort und trägt den Auftakt, den der gehaltene Abtausch sonst
deckte; er folgt, wenn der Verlauf nach der Kette kippt. Die Drosselungen bleiben nacheinander, in anderer Reihenfolge
(Schluss aus beiden Regeln, im Modell nicht enthalten).

**Grenzen.** Das Modell trägt Annahmen ohne Quelle (Schaden je Gegner, Heiler nach Vorausschau, Pullmischung); keine
Selbstheilung des Tanks, keine Barrieren, keine Betäubung durch den Heiler. Die Richtung hielt in allen vier Fällen. *Prüfgrad:* Modell mit Selbsttest,
statisch, Compile; im Spiel nicht beobachtet. Messmittel ist die Selbstkorrektur der Zeit bis zum Tod
(`ScoreTtkForecast`), auf der die Rückhaltung urteilt.

## Einzelabwehr und Gruppenwerkzeug aller Tanks ohne Messung

Diese Regeln gelten für Paladin, Krieger, Dunkelritter und Revolverklinge gleich; die Job-Abschnitte nennen nur ihre
Aktionen. Für einen gemessenen Tankbuster ersetzt der Plan die beiden ersten (Abschnitt
„Gemessener Tankbuster: das geringste Mittel“).

### Die große Minderung zuerst

**Sachstand (A241, A1637).** Ein Tankbuster auf ihn, den BossModReborn vorhersagt oder den eine Markierung oder ein gelistetes Wirken ankündigt,
bekommt bei allen vier Tanks zuerst die große Minderung, sonst Schutzwall, an einer Stelle (`BigMitigationForTankbuster`), vor jeder kurzen.
Das Fenster öffnet wenige Sekunden vorher; stehen die kleinen Minderungen vorn, kommt
die große zu spät – sein Protokoll als Krieger vom 01.10.2026, 21:11:58: Marker auf ihm, Vorhersage in 3,9 s; Urimpuls,
Kampfrausch, dann Verdammnis erst 0,7 s vor dem Treffer, Schutzwall bereit und nicht gewirkt; Treffer 14 %. Zusammen mit
„Je vorhergesagtem Tankbuster eine große Minderung oder Schutzwall“ fällt je Tankbuster eine große Minderung oder
Schutzwall, dann die kurzen.
- *Ohne Vorhersage dieselbe Lage:* Der Boss beginnt einen gelisteten Tankbuster von 4 s, BossModReborn hat kein Modul. Ginge Urimpuls zuerst, folgte Verdammnis einen
  Einschub später; mit Kampfrausch dazwischen und einem GCD mit Wirkzeit oder einer Sperre fällt sie nach dem Einschlag.
- *Die Zusatzwirkung der ersten 4 s:* Urimpuls, Herz des Korunds und Heiliges Schiltron mindern in den ersten 4 s um weitere 10 bis 15 %. Hinter der großen Minderung
  fallen sie einen Einschub später und damit näher am Einschlag. Eigens auf die letzten 4 s warten sie nicht: Das träfe nur das erste Wirken einer Aktion, danach misst sie die
  Tabelle, und der Plan rechnet ohne die Zusatzwirkung, die sichere Richtung. Dem Gewinn stünde das Risiko gegenüber, dass eine Sperre den letzten Einschub nimmt und die ganze
  Minderung ausfällt.
- *Preis:* Ein kleiner, noch ungemessener Tankbuster kostet die große Abklingzeit. Das tat er schon, einen Einschub später.
- *Falsifikation:* (1) *Kein Defekt:* mit zwei freien Einschüben vor dem Einschlag gehen beide; mit einem nur die erste, und das ist dann die stärkere. (2) *Option falsch:* In
  einem Pull mit einem gelisteten Wirken löst sie die große Minderung aus der Rückhaltung – die Rückhaltung endet dort ohnehin an jedem Tankbuster. (3) *Es ändert sich
  nichts:* ab dem zweiten Wirken entscheidet der Plan.

### Solange er nicht sterben kann, wartet die Minderung

**Sachstand (A1374, A1637).** Unter Heiligem Boden und Meteoritenfall nimmt er keinen Schaden; unter Holmgang, Totenerweckung nach dem Fall und deren Nachstufe fällt er nicht unter
1 LP. Eine Minderung verschont dort nichts. Sie wartet bei allen vier Tanks, bis der Schutz binnen eines GCDs endet, und liegt dann über der Zeit danach
(`MitigationSparesNothing`); unter den drei letzten nur an der Linie „Use invulnerability below this HP“, denn darüber verliert er noch LP.
- *Im Kampf:* Ein Paladin nimmt einen Pull unter Heiligem Boden. In den letzten 2,5 s geht Heilige Wacht; bliebe die Abwehr bis zum Ablauf zu, träfe der erste Schlag aller zwölf Gegner ihn ohne.
  Ein Dunkelritter nach dem Fall steht bei 1 LP, geht Schattenwacht sofort, sind 10 ihrer 15 s ohne Wirkung vorbei.
- *Selbstheilung ausgenommen:* Urimpuls und Kampfrausch gehen aus dem Heilpfad weiter sofort. Urimpuls heilt je getroffenem Gegner und hebt ihn von der Linie, solange er nicht sterben kann.
- *Äquilibrium wartet mit, und nur so lange (A1779):* Es heilt einmal, im Median ein Viertel der LP (230 Einsätze in Mitschnitten, gemessen 01.01.2027). An der Linie nimmt der nächste Treffer diese Heilung wieder
  weg, und er steht erneut bei 1 LP. Im letzten GCD gelegt, steht er am Ende von Holmgang mit rund einem Viertel da. Liegt er unter Holmgang über der Linie, geht es sofort.
  *Gegenposition:* sofort heilen, damit er früher von der Linie kommt – das leistet Urimpuls, und darüber ist auch Äquilibrium frei. *Verworfen:* warten, bis Holmgang abgelaufen ist; der erste Schlag danach
  trifft ihn mit 1 LP.
- *Hilfe für ein anderes Mitglied geht weiter:* Urflackern (nach der Triage), The Blackest Night, Oblation, Herz des Korunds und Intervention.
- *Ausgenommen Living Dead vor dem Fall:* Dort soll er fallen, „Die Living-Dead-Rückhaltung“.
- *Falsifikation:* (1) *Kein Defekt:* Der Heiler füllt ihn bis dahin. Dann liegt er über der Linie, und es gelten die gewöhnlichen Regeln. (2) *Option falsch:* Läuft Walking Dead ab, ohne
  dass genug geheilt ist, stirbt er; die Minderung im letzten GCD ist dann verloren, er hätte sie sonst auch nicht mehr genutzt. (3) *Es ändert sich nichts:* ohne offene Einzelabwehr.

### Je vorhergesagtem Tankbuster eine große Minderung oder Schutzwall

**Sachstand (A243).** Je vorhergesagtem Tankbuster ohne Messung fällt eine große Minderung oder Schutzwall, nicht beide;
für einen gemessenen ersetzt der Plan diese Staffelung. Prüfte jeder der beiden Zweige für einen vorhergesagten
Tankbuster nur, ob sein eigener Status bis zum Treffer abläuft, fielen beide auf denselben Tankbuster, sobald beide
bereit liegen – so im Protokoll vom 01.10.2026 des Kriegers (*Beleg*).

*Beleg, sein Protokoll vom 01.10.2026, Restaurierter Löwe:* Tankbuster im Abstand von 62 bis 77 s.
- 20:13:43: Verdammnis und Schutzwall, Treffer 30 %.
- 20:14:45: keine von beiden bereit, Treffer 85 %.
- 20:16:02: beide, Treffer 31 %.
- 20:17:05: keine, Treffer 85 %.

Bei Neo Garula dasselbe: 27 % unter beiden, 49 s später 65 % ohne. Abwechselnd eingesetzt (Verdammnis 120 s, Schutzwall
90 s, Job-Guide) wären alle vier Tankbuster beim Löwen gedeckt gewesen, je mit einer der beiden.

*Referenz:* The Balance ordnet die Stapel des Kriegers nach der nötigen Minderung (Warrior Basic Guide,
„Stacking Cooldowns“, wörtlich gelesen 17.12.2026): Verdammnis allein unter „The 40s“, Verdammnis mit Schutzwall erst
unter „The 60s“, neben Verdammnis mit Urimpuls. Eine große Minderung plus kurze und beide großen
zusammen stehen dort in derselben Stufe; beide großen mit Kampfrausch erst unter „The 80s“ (erneut wörtlich gelesen 26.12.2026).

*Regel* (A1830): Wer den Treffer schon deckt – er fiel eben oder läuft über den Treffer hinaus –, schließt den anderen aus, in beide
Richtungen (`BigMitigationForTankbuster`). Schutzwall fällt außerdem nur, wenn die große Minderung nicht bereit ist
(`RampartTakesPredictedTankbuster`): Er hält 20 s, sie 15 s, also öffnet sein Fenster 5 s früher. Steht der Tankbuster 18 s vorher in
der Vorhersage und ist im Pull die Abwehr offen, ginge sonst Schutzwall, und 3 s später die große auf denselben Treffer; der nächste träfe ihn
ohne beides. Kommt die große erst zurück, nachdem Schutzwall gefallen ist, wartet sie auf den nächsten. Endet sie vor dem Treffer und lädt noch,
geht Schutzwall. Die kurzen Minderungen (Urimpuls,
Kampfrausch, Heart of Corundum, Oblation, Sheltron, The Blackest Night) kommen dazu. Das Fenster für Schutzwall ist
seine Dauer aus dem Wirktext, keine feste Zahl.

*Gegenpositionen:*
- *Ein Tankbuster braucht beide:* bei einem Treffer nahe oder über der Maximalgesundheit; The Balance stapelt dann
  beide. Ohne Messung kennt RSR die Höhe nicht. Rückfall ist beim Krieger und Dunkelritter die Unverwundbarkeit über die Meldung des Treffers
  (Abschnitt „Ein gemeldeter Treffer, der tötet“), beim Paladin und der Revolverklinge nur die Heilung, mit deren Grenze: Unter einer Animations- oder Fertigkeitensperre
  geht nichts. Die Notschwelle „Use invulnerability below this HP" greift bei einem solchen Treffer nicht, weil er sie
  überspringt. Ab seinem zweiten Wirken misst die Tabelle ihn, und der Plan entscheidet. Ein Tankbuster gleich nach dem
  ersten bekäme mit beiden auf dem ersten gar nichts mehr, wie im Protokoll.
- *Ausgeliefert, nichts ändert sich:* Ohne Vorhersage, aber mit Markierung oder Wirken, fällt eine zur Zeit,
  die beide schon nicht zugleich zulässt.

### Ohne Vorhersage: eine zur Zeit

**Sachstand** (A1519). Ohne Vorhersage und außerhalb der Pull-Rückhaltung fällt, was bereit ist, die große Minderung vor
Schutzwall. Beide schließen einander über den Status aus (`RampartStatus`), sonst hält nichts sie zurück: kein fester
Abstand. Die gemeinsame Methode ist `StaggeredBigMitigation` (Abschnitt „Die Abwehr im Pull“).

**Warum kein fester Abstand.** Upstreams Regel (abe6132d3) hielt Schutzwall bis 30 s nach der großen Minderung und die
große bis 60 s nach Schutzwall. Verglichen mit dem Ausschluss über den Status (24.12.2026):

| Lage | mit festem Abstand | ohne |
|---|---|---|
| Boss, Tankbuster alle 12–25 s, gedeckt | 36,6 % | 41,9 % |
| alle 15–45 s | 50,0 % | 52,5 % |
| alle 20–60 s | 60,8 % | 63,0 % |
| alle 30–90 s | 79,3 % | 82,9 % |
| alle 45–120 s | 93,2 % | 97,1 % |
| Pull, Tode in 600 Läufen (Grundfall · 25 % mehr Schaden · schwächerer Heiler · harte erste 4 s) | 61 · 773 · 375 · 298 | 61 · 774 · 390 · 299 |

Am Boss kommt der nächste Tankbuster selten in festem Takt; fällt er, während die feste Frist noch läuft, traf er den
Tank ohne beide, obwohl eine bereit war. In einem festen Takt von 20 bis 90 s sind beide Regeln gleich. Im Pull ohne
Rückhaltung unterscheiden sie sich nicht (Differenz höchstens 0,025 ± 0,028 Tode je Lauf). Ein einzelner Pull von
20–90 s kostet ohne die Frist 2–7 % weniger; in einer Wall-to-Wall-Folge verschiebt sich nur, welcher Pull ohne beide
bleibt (im Mittel höchstens 3 Prozentpunkte, mal so, mal so). Modelle: `tank_mitigation_stagger_model.py` (Boss, Folge),
`tank_pull_defense_model.py` (`COUNT` gegen `COUNTNS`, Tode).
*Verworfen:* die Zahlen aus Abklingzeiten herzuleiten (30 = 120 − 90 s, 60 = die Hälfte von 120 s) – die Herleitung
änderte nichts daran, dass die Frist Treffer ungedeckt lässt. Beide zugleich (ohne Ausschluss) deckt weniger Treffer
(47,4 % statt 52,5 % bei 15–45 s).
*Falsifikation:* „Kein Defekt“ – widerlegt durch die Tabelle. „Ohne Frist fehlt Schutzwall beim übernächsten Treffer“ –
kommt vor (in 5 bis 8 % der Kämpfe mit Abständen unter 45 s deckte die Frist mehr), überwiegt aber nie. „Ausgeliefert,
nichts ändert sich“ – die Regel greift nur, wo die Einzelabwehr für einen angekündigten Treffer ohne gemessene Höhe
öffnet oder die Pull-Rückhaltung aus ist; im Pull ab Werk und unter dem Plan entscheiden diese.

### Reflexion und Gruppenwerkzeug wechseln sich über eine Folge von Raidwides ab

**Sachstand** (`TankAreaDefenseStretched`, A340). Nach Reflexion oder dem Gruppenwerkzeug des Jobs – Heiliger Quell und
Waffengang, Abschütteln, Dunkler Bote, Wackeres Herz – wartet das andere, solange das erste wirkt: eine Minderung für
die Dauer aus dem Wirktext, eine Barriere, bis sie verbraucht ist, Waffengang, bis er endet (fehlt der Status beim Tank einen GCD nach dem Druck; die 18 s
des Wirktexts von Waffengang gelten also nur, solange er steht).
Beide gehen zusammen, wenn der angekündigte Treffer, wie gemessen, mindestens nimmt, was ein großer Schild schluckt
(Konzept 08, „Gestreckt wird vor kleinen Treffern, gestapelt vor großen“), ein Mitglied in Gefährdungsklasse 1 steht oder
der Treffer ein ungeschütztes dorthin brächte – die Schranke der allgemeinen Streckung (Konzept 08,
„Die Abwehrsperren: allgemeine Schranke, Sonderregeln je Job“, „Die Stufen“). Option
„Spread Reprisal and the party mitigation over a run of area attacks", ab Werk an.
- *Ohne die Regel* wirkt jede der vier Rotationen das Gruppenwerkzeug und im nächsten Einwebeplatz Reflexion, beide auf
  denselben Raidwide (sein Protokoll vom 01.10.2026, A340).
- *Referenz:* unbelegt. Der Warrior Basic Guide von The Balance sagt zu Reflexion nur, dass sie nach einem Tankbuster dem
  nächsten Raidwide fehlen kann, und zu Abschütteln nur Barriere und Heilung (wörtlich gelesen 26.12.2026); dass beide für
  einen großen Treffer gestapelt und über mehrere verteilt werden, ist eigener Schluss. Die Größe misst die
  Flächentabelle, gelesen unter der Minderung, die beim Einschlag noch steht (Konzept 08,
  „Warum die Schranke so misst“); ob ein großer Treffer nach dem ersten Werkzeug noch das zweite bekommt, entscheidet
  damit, ob ihr Rest noch groß ist oder ein ungeschütztes Mitglied in Gefährdungsklasse 1 brächte. Sein Grundsatz (Konzept 08,
  „Wozu die Aussetzbedingungen da sind"): die Dauer der Drosselung zählt, strecken statt verdoppeln, solange die Gruppe
  hält.
- *Im Kampf:* Zwei Raidwides kurz nacheinander bekommen je ein Werkzeug statt der erste beide und der zweite keines. Ein
  ungemessener Raidwide bekommt eines – beim ersten Auftreten weiß RSR nicht, dass er groß ist; danach misst ihn die
  Tabelle.
- *Grenzen:* Reflexion auf dem Boss mindert auch den Treffer seines unsichtbaren Helfers (Konzept 08, „Gegner-Debuffs am
  Tankbuster und am Raidwide“); trifft eine Figur, die nicht zu ihm gehört, fehlt dem Raidwide eine Minderung. Eine
  Reflexion aus der Einzelabwehr (Tankbuster) hält das Gruppenwerkzeug ebenso, solange sie wirkt. Die Reflexion eines
  anderen Tanks zählt nicht: Die Streckung liest nur die eigenen Aktionen.

## Ohne Heiler: der Tank

**Sachstand.** Für jede Rolle öffnet ohne lebenden Heiler die Einzelabwehr, sobald ein Gegner den Spieler getroffen hat
und ihn als Ziel hält, und eine Minderung wartet nur auf den nächsten fälligen Tankbuster (Konzept 08,
„Ohne Heiler: den eigenen Tod hinauszögern“). Für den Tank gilt dazu:

1. Die große Minderung und Schutzwall warten nicht auf den Verlauf (Pull-Rückhaltung); sie
   schließen einander nur über ihren Status aus (`DefenceSpentWithoutHealer` in `StaggeredBigMitigation`).
2. *Gemessener Tankbuster:* Der Plan drückt sein billigstes Bündel wie sonst; den Rest hält er nicht mehr für den
   nächsten zurück (`HoldDefenceForTankbuster`), er geht über die Einzelabwehr mit auf diesen. Unter einer
   Unverwundbarkeit über den Treffer bleibt alles zurückgehalten; Totenerweckung zählt ohne Heiler nur dann dazu, wenn
   kein Bündel den Treffer übersteht, Holmgang ebenso („Totenerweckung und Holmgang als Deckung“).

**Modell** (`tank_pull_defense_model.py`, Abschnitt ohne Heiler; der Heiler stirbt zu einem zufälligen Zeitpunkt des
Kampfs; Selbstheilung des Tanks pauschal 15 % alle 25 s unter 75 %, Unverwundbarkeit bei 15 %; gerechnet am 31.12.2026).
*Großer Pull*, Heiler stirbt in den ersten 60 %, 400 Pulls: Der Tank stirbt ohne die Regel in 101, mit ihr in 100, mit
Staffel statt ohne in 134; die Regel rettet ihn in einem Pull, in dem er ohne sie stirbt, und verliert ihn in keinem, den
er ohne sie übersteht. Im Pull trägt also schon die Rückhaltung mit der Linie von 25 %; der Gewinn der Regel liegt am Boss.
*Boss*, Sekunden, die er nach dem Heiler lebt, je 400 Kämpfe:

| Fall | ohne die Regel | Plan ohne Reserve | dazu Öffnen ohne Prüfung, mit Staffel | die Regel | mit bekanntem nächstem Tankbuster |
|---|---|---|---|---|---|
| Heiler stirbt nach 40–120 s | 63,3 | 80,9 | 71,7 | 80,9 (+28 %) | 81,3 |
| dasselbe, 25 % mehr Schaden | 49,7 | 63,1 | 57,6 | 63,1 | 63,6 |
| Heiler stirbt vor dem ersten Tankbuster | 61,9 | 80,5 | 62,5 | 66,7 | 80,5 |
| Boss ohne Tankbuster | 136,0 | 136,0 | 183,9 | 186,6 (+37 %) | 186,6 |

*Die Grenze von zwei Abständen* (A1381). Bleibt der nächste Tankbuster aus, hält RSR die Minderungen noch bis zum
Doppelten des kürzesten Abstands dieses Kampfs. Gemessen an 27 Mitschnitten (90 Kämpfe mit 164 Tankbustern auf ihn):
Die Abstände sind unregelmäßig; der nächste kam in 47 % der Fälle später als nach dem Doppelten des bis dahin kürzesten.
Gerechnet mit gleicher Staffel für alle Regeln, je 1500 Kämpfe, gezogen aus den 84 über 60 s; Sekunden, die er nach dem Heiler lebt („regelmäßig“: alle 30–45 s;
„gemessen“: die Abstände der Mitschnitte; Treffer 35–60 % oder 20–40 % seiner LP; Heiler stirbt nach 40–120 s oder zu
Beginn; 24.12.2026):

| Abstände, Treffer, Heiler stirbt | nie halten | 1,5 | 1,75 | **2** | 2,5 | längster Abstand | längster + Spanne |
|---|---|---|---|---|---|---|---|
| regelmäßig, groß, im Kampf | 70,3 | 77,9 | 80,0 | 81,0 | 81,0 | 80,1 | 80,5 |
| regelmäßig, groß, zu Beginn | 65,8 | 65,0 | 65,8 | 66,2 | 66,2 | 63,7 | 63,7 |
| regelmäßig, klein, im Kampf | 89,6 | 95,8 | 97,3 | 98,2 | 98,2 | 97,5 | 97,7 |
| regelmäßig, klein, zu Beginn | 87,5 | 85,2 | 86,7 | 87,2 | 87,2 | 83,2 | 83,2 |
| gemessen, groß, im Kampf | 126,2 | 127,1 | 126,9 | 126,6 | 126,3 | 125,0 | 124,1 |
| gemessen, groß, zu Beginn | 112,7 | 110,3 | 110,2 | 110,4 | 109,9 | 110,5 | 110,4 |
| gemessen, klein, im Kampf | 141,0 | 139,4 | 139,3 | 138,7 | 137,7 | 137,4 | 136,0 |
| gemessen, klein, zu Beginn | 133,1 | 129,1 | 128,9 | 128,8 | 127,8 | 129,2 | 128,7 |

In der Summe steht 2 vorn, 1,75 und 2,5 dicht dahinter. *Nie halten* gewinnt bei unregelmäßigen Tankbustern höchstens
4,3 s und verliert bei regelmäßigen bis 11 s. Grenzen aus der Streuung des laufenden Kampfs verlieren, weil er nach ein
oder zwei Tankbustern keine Streuung kennt (`tank_pull_defense_model.py --limits`). *Preis der 2:* Kommt nach einer Phase keiner mehr, treffen ihn die
Autoattacken noch einen Abstand lang ohne die lange Minderung.

*Ein Tankbuster in mehreren Schlägen* (A1545). Trifft der zweite Schlag, solange ein Schutzwall gegen den ersten noch läge (20 s, aus
dem Wirktext), gehört er zum selben Tankbuster und zählt nicht als Abstand. Als eigener Abstand gezählt, gälte der Kampf nach dem ersten
Doppelschlag als einer mit einem Tankbuster alle paar Sekunden: Nach dem Doppelten davon wartete nichts mehr auf den nächsten, und die
Minderungen gingen auf Autoattacken. Gerechnet (`tank_pull_defense_model.py --limits`, zweiter Schlag 3 bis 8 s nach dem ersten, alle 30–45 s, je
1500 Kämpfe): Stirbt der Heiler im Kampf, lebt er im Mittel 58,6 statt 52,5 s (große Treffer) und 73,8 statt 67,6 s
(kleine), so lange wie mit bekanntem nächstem Tankbuster; stirbt der Heiler zu Beginn, ändert es nichts über die
Streuung hinaus. In den 27
Mitschnitten liegen zwei Tankbuster auf ihn nie näher als 22 s beieinander, dort ändert sich nichts. Preis: Sagt weder BossModReborn noch
ein Wirken den zweiten Schlag an, kennt RSR ihn nicht; die Abwehr gegen den ersten deckt ihn, soweit sie noch liegt
(Schutzwall 20 s, die kurzen Minderungen höchstens 8 s), die Phönixfeder kann zwischen beiden beginnen.

Gerechnet vor der Bedingung „getroffen“ (A818): Im Modell öffnet die Abwehr, sobald ein Gegner ihn als Ziel hat; im
Kampf erst nach dem ersten Treffer eines Gegners. [Schätzung: Die Werte ändern sich wenig, weil die Bedingung nur den
ersten Treffer eines Kampfs aus der Minderung nimmt.]

**Bilanz im Kampf.** *Stärke:* Er lebt nach dem Tod des Heilers länger – gegen einen
Boss mit Tankbustern gut ein Viertel länger, gegen einen ohne gut ein Drittel –, Zeit für eine Feder oder eine
Wiederbelebung. *Schwäche:* Stirbt der Heiler vor dem ersten Tankbuster eines Bosses und sagt kein BossModReborn-Modul
ihn voraus, findet der erste weniger bereit (66,7 statt 80,5 s, noch über dem Wert ohne die Regel). *Chance:* Mit
laufendem Modul kennt die Regel den nächsten Tankbuster; die Spalte „bekannt" zeigt, dass dann nichts verloren geht.
*Bedrohung:* Gilt die Regel trotz lebendem Heiler (Konzept 08, „Ohne Heiler: den eigenen Tod hinauszögern“,
*Bedrohung*), kostet sie beim Tank bereitliegende Abklingzeiten, keinen Schaden außer dem MP des Dunkelritters für The
Blackest Night, die auch dann nur fällt, wenn der Schaden sie brechen würde (A338).
*Überwiegt:* der Nutzen, in jedem gerechneten Fall gleich oder besser als ohne die Regel.

**Ausgeschlossen.** *Die Staffel behalten:* im Pull 134 statt 100 Tote in 400 Pulls (Modell unter „Großer Pull“). *Living Dead, Holmgang, Superbolide:*
unverändert; Walking Dead trägt der Dunkelritter ohne Heiler
nur, wenn er in den 10 s vier Angriffe trifft (gemessen 28 bis 30 % seiner maximalen LP je Angriff und Gegner, „Die
Living-Dead-Rückhaltung“, *Fall 1b*); deshalb geht vor ihm das Bündel, das den Treffer übersteht
(„Totenerweckung und Holmgang als Deckung“).

**Grenzen.** Das Modell trägt Annahmen ohne Quelle (Selbstheilung pauschal, Bosswerte, Zeitpunkt des Heilertods); ein
Tankbuster in mehreren Teilen zählt als einer, solange ein Schutzwall gegen den ersten Schlag noch läge (20 s,
„Ein Tankbuster in mehreren Schlägen“). *Prüfgrad:* Modell mit
Selbsttest, statisch, Compile; im Spiel nicht beobachtet. Der Plan vermerkt in `DefenseTrace.log`, wenn er ohne Heiler
nichts zurückhält.

## Ein gemeldeter Treffer, der tötet

**Sachstand** (A617, A1275, A1638). Erreicht der Schaden, den das Spiel auf dem Tank schon gemeldet, aber noch nicht zugefügt hat,
seine LP, drückt RSR beim Krieger Holmgang und beim Dunkelritter Totenerweckung
sofort, vor jeder anderen Notfähigkeit (`CustomRotation.InvulnerabilityAgainstReportedDeath`, Option „Use the
invulnerability when damage already reported would kill you", ab Werk an). Heiliger Boden und Meteoritenfall fallen dafür nicht: Sie halten einen
schon gemeldeten Treffer nicht auf. Der Plan für gemessene Tankbuster und die
Notschwelle „Use invulnerability below this HP" bleiben, wie sie sind.
- *Die Meldung kommt vor dem Schaden:* Das Spiel meldet einen Treffer (Aktionseffekt) und zieht die LP erst ab, wenn
  das Ergebnis eintrifft. An 690 Treffern auf ihn (Mitschnitte 25.10.–05.11.2026, Zeile 21/22 gegen Zeile 37 derselben
  Sequenz) lagen dazwischen im Median 0,58 s, bei 95 % höchstens 1,34 s, kürzest 0,18 s, längstens 3,6 s. Der Client
  führt die gemeldeten Treffer je Charakter (`BattleChara.ActionEffectHandler.IncomingEffects`, 32 Plätze;
  `TargetConfirmed`, sobald das Ergebnis eintrifft; ClientStructs 0adb2e5, 06.11.2026, Werkzeugquelle). RSR liest dort
  die Einträge auf dem Spieler und auf jedem Gruppenmitglied (`ReportedDamage`): Schaden, geblockter und parierter Schaden, nicht der auf die Quelle
  zurückfallende Teil; große Werte wie ECommons (`Damage`, mit dem Multiplikator).
- *Mehrere Treffer einer Aktion auf dasselbe Mitglied zählen einzeln:* Sie tragen dieselbe Sequenz und unterscheiden sich nur in ihrem Platz in der Aktion (`TargetIndex`);
  jeder wird für sich bestätigt und zugefügt. Ein Eintrag ist deshalb Sequenz und Platz. Nach der Sequenz allein zählte nur der erste Treffer, und im Augenblick seines Zufügens
  brach die Erfassung des Frames ab. Gemessen: 196 von 67.800 Meldungen gegnerischer Aktionen auf Spieler (Mitschnitte vom Dezember 2026), 59 Aktionen, meist zwei, bis zu vier
  Treffer; Beispiel: drei Treffer mit 1.239, 1.180 und 1.202 LP, zugefügt nach 0,80, 0,94 und 1,07 s. Was die Barriere
  von so einer Aktion auffing, liest `AbsorbedDamage` erst, wenn alle ihre Treffer bestätigt sind.
- *Die Meldung nennt den Schaden nach Abzug der Barriere:* An 4.765 Treffern auf Mitglieder mit laufender Barriere
  (26 Mitschnitte, 01.–22.12.2026) fielen beim Zufügen in 4.580 die LP allein um den gemeldeten Wert, in 34 LP und Barriere
  zusammen; ein Treffer, den die Barriere ganz fängt, ist mit null gemeldet (6.541 von 7.031
  mit null gemeldeten Treffern lagen auf einer Barriere). Deshalb zählen nur die LP, gegen die gemeldete
  Summe und als Zeichen, dass ein Eintrag zugefügt ist. Mit der Barriere dazugerechnet fiele ein Tank unter The Blackest
  Night an jedem Treffer, dessen Rest zwischen LP und LP samt Barriere liegt, ohne dass die Regel griffe.
- *Welche Unverwundbarkeit noch wirkt:* Holmgang und Totenerweckung halten die LP beim Zufügen über null; Heiliger Boden und Meteoritenfall verhindern den Schaden, und der
  steht mit der Meldung fest. Gemessen an den 29 Mitschnitten (01.–24.12.2026) an jedem Treffer, der vor dem Druck gemeldet und danach zugefügt wurde:
  - *Holmgang:* zwei tödliche Treffer, 271.062 Schaden bei 65.325 LP und 192.300 bei 144.418 LP, 0,62 und 0,48 s nach dem Druck zugefügt; beide Male blieb 1 LP.
  - *Heiliger Boden:* 165.954 Schaden, 0,49 s nach dem Druck zugefügt, ging ganz durch (274.608 auf 108.654 LP); ein zweiter mit 20.659 ebenso.
  - *Meteoritenfall:* vier Treffer von 3.612 bis 13.277, 0,09 bis 0,53 s nach dem Druck zugefügt, gingen ganz durch.
  - *Totenerweckung:* nur ein Treffer, der nicht tötete; dass sie den Tod beim Zufügen abfängt, folgt aus ihrem Wirktext („when HP is reduced to 0“) und bleibt ohne
    eigene Beobachtung. BossModReborns Tank-KI teilt gleich ein: Holmgang und Totenerweckung ja, die beiden anderen nein (`xan/AI/Tank.cs` `AutoMit`, 27be422, Werkzeugquelle).
  - Der Status steht bei allen vieren im selben Augenblick wie die Aktion (22, 19, 9 und 8 Einsätze, jedes Mal 0,0 s); beim Schaden der Meldung hilft das nur den ersten beiden.
- *Paladin und Revolverklinge:* Heiliger Boden (420 s) oder Meteoritenfall (360 s) wären für einen Tank verbraucht, der trotzdem fällt, und fehlten nach der Wiederbelebung;
  Meteoritenfall senkte dazu die LP, falls eine Heilung den Treffer noch auffinge. Hebt ihn eine, greift danach die Notschwelle. Vor einem gemessenen Tankbuster zieht der Plan sie
  weiter im Wirkbalken, also vor der Meldung.
- *Ohne bereite oder gelernte Unverwundbarkeit:* Die Gesundheit, die jede Heilschwelle liest, hat den gemeldeten Schaden schon abgezogen (Konzept 07, „Der gemeldete Treffer“). Damit gehen
  beim Krieger Kampfrausch und Äquilibrium und bei jedem Heiler die sofortigen Heilungen im selben Augenblick. Sie landen nach 0,62 s: Von 71 tödlich gemeldeten Treffern auf Tanks kam der
  Abzug in 49 später als 0,62 s, in 26 später als 0,72 s; bei 22 der 49 fehlten höchstens 25 % der maximalen LP, was Äquilibrium oder eine große Einzelheilung deckt. Die anderen drei Tanks haben
  keine sofortige große Eigenheilung (Wirktexte: Aurora heilt über Zeit, Clemency hat eine Wirkzeit, Heiliger Quell heilt 400 Potenz); dort bleibt der Heiler.
- *Warum beim Krieger und Dunkelritter kein kürzeres Mittel,* auch wenn der Überschuss klein ist: The Blackest Night (219 Einsätze), Äquilibrium (130)
  und die LP aus Kampfrausch (140) kommen 0,62 s nach der Aktion an (5. bis 95. Perzentil 0,62 bis 0,67 s); bei Kampfrausch steht nur die
  höhere Maximalgesundheit sofort. Der Treffer kommt im Median nach 0,62 s, bei tödlichen Treffern auf die Gruppe ebenso.
  Im Augenblick der Meldung gedrückt, käme das Mittel in 64 % der tödlichen Treffer rechtzeitig, nach 0,1 s in 31 %, nach
  0,2 s in 22 %; und wer es drückt, dem fehlt für die Unverwundbarkeit die Ausführungssperre von rund 0,6 s. Gegen einen
  toten Tank, der meist den Kampf kostet, wiegen 240 bis 300 s Abklingzeit weniger. Fängt
  die Unverwundbarkeit ihn ab, lebt der Tank, unter Living Dead nur, wenn die Heilung in Walking Dead seine maximalen LP
  erreicht (Abschnitt „Living Dead ist ein Zeitproblem, kein Zustandsproblem“); tut sie es nicht, kostet sie nur ihre
  Abklingzeit für die Zeit nach der Wiederbelebung.
- *Wie lange ein Eintrag zählt:* von seinem ersten Sehen, bis das Spiel ihn bestätigt oder die LP seitdem um
  ihn gefallen sind – die zweite Prüfung trägt die Regel auch, wenn die Markierung des Clients (nur durch ClientStructs
  belegt) ausbliebe; ohne sie zählte jeder Treffer ein ganzes Fenster und addierte sich zum nächsten. Jeder LP-Fall gehört
  genau einem Treffer: erst dem bestätigten, sonst dem ältesten offenen, dessen Schaden er deckt; für die übrigen sinkt der
  Bezugswert um denselben Betrag. Ohne diese Zuordnung löschte ein großer Treffer jeden gleich großen oder kleineren, der noch
  unterwegs war. Gemessen an 59.624 zugefügten Treffern (27 Mitschnitte, 01.–22.12.2026): 4.902 galten zu früh als zugefügt, mit
  der Zuordnung 42; von 270 Augenblicken, in denen die offenen Treffer zusammen die LP erreichten, übersah die Regel 104, mit
  der Zuordnung keinen (A1537). Wird er nie
  zugefügt – Schaden über den Tod hinaus, unter einer Unverwundbarkeit, ganz in einer Barriere (BossModReborn:
  „we won't get confirmation") –, endet er nach dem Größeren aus einem GCD und der längsten Wartezeit von Meldung bis
  Zufügen, die RSR in dieser Sitzung gemessen hat. Der GCD liegt über dem 99. Perzentil von 2,1 s der Mitschnitte; die
  Messung verlängert nur darüber hinaus, weil ein kleines frühes Maximum – nach wenigen Treffern um 0,6 s – einen
  Eintrag vor seinem Zufügen beendete und zwei Treffer, die sich erst zusammen zum Tod addieren, nicht mehr zusammen
  zählten. Das Größere aus beiden gilt auch nach der ersten Messung. *Preis:* Ein nie zugefügter Treffer zählt bis zu
  einem GCD und addiert sich zu einem folgenden; die Regel löst dann früher aus. 434 von 34.089
  Treffern auf Mitglieder blieben ohne Bestätigung (1,3 %, mehr als die Hälfte automatische Angriffe). Ein
  Eintrag, der zugefügt ist, misst seine Wartezeit einmal und zählt danach nicht mehr, solange das Spiel ihn noch führt
  (A634): Neu gemessen in jedem Durchlauf, wüchse die längste Wartezeit um einen Durchlauf je Durchlauf, und ein nie
  zugefügter Treffer zählte so lange als ausstehend. Was beim Laden, nach einem Tod oder einem Gebietswechsel schon im
  Speicher steht, zählt nicht: Die Sequenz des Servers steigt, ein neuer Treffer liegt über allen, die vorher im
  Speicher standen.
- *Was nicht gegengerechnet wird:* gemeldete Heilungen. Ob sie vor oder nach dem Treffer zugefügt werden, sagt die
  Meldung nicht, und eine Heilung danach rettet nicht. Eine
  Barriere, die nach der Meldung hinzukommt, zählt ebenso wenig (0,62 s, siehe oben).
- *Im Kampf:* Ein Krieger bei 25 % LP nimmt einen ungemessenen Treffer über 30 %; die Meldung kommt 0,6 s vor dem
  Abzug. *Ohne die Regel* ginge Holmgang erst unter 15 % angezeigter LP, die dieser eine Treffer überspringt – er
  fällt. Eine Welle von Einzelangriffen dagegen wird nacheinander zugefügt; dazwischen zeigt das Spiel LP unter 15 %,
  und die Notschwelle greift auch ohne die Regel. *Mit ihr* geht Holmgang in diesen 0,6 s, er steht mit 1 LP, und die Heiler haben 10 s.
- *Preis:* Ein Fehlauslöser – eine Heilung oder Barriere, die nach der Meldung gewirkt wird und vor dem Zufügen landet –
  verbraucht die Unverwundbarkeit, die der Plan für den nächsten gemessenen tödlichen Tankbuster gewählt hätte. Er wählt
  dann Minderungen, und reichen sie nicht, kommt dieser Treffer ohne. Der Tankwechsel nach einem Tankbuster (Abschnitt
  „Tankwechsel") rechnet mit der Unverwundbarkeit nur, wenn sie bereit ist, und bleibt davon unberührt.
- *Grenzen:* Unter einer Animations- oder Fertigkeitensperre geht nichts; der Druck muss beim Server sein, bevor der
  Schaden zugefügt wird (Median 0,58 s, kürzest 0,18 s), und ob er es ist, sagt erst der nächste Mitschnitt. Nur der
  Spieler: Die Unverwundbarkeit eines Tanks wirkt auf ihn selbst.
- *Messmittel:* `DefenseTrace.log` schreibt die Entscheidung mit gemeldetem Schaden und LP, und je Sitzung,
  wenn die gemessene längste Wartezeit wächst.
- *Falsifikation der Teilung:* (1) *Kein Defekt:* Fünf der sechs Treffer unter Heiligem Boden und Meteoritenfall trafen genau um den gemeldeten Wert; beim sechsten kam eine Heilung dazwischen.
  (2) *Option falsch:* Weitere, noch nicht gemeldete Treffer hielten beide auf – der Tank ist dann schon tot. (3) *Es ändert sich nichts:* beim Krieger und Dunkelritter; für die beiden anderen
  bleibt die Abklingzeit erhalten.
- *Universell:* Die Regel steht für die Rolle Tank an einer Stelle; jede Unverwundbarkeit ist die des Jobs
  (`Invulnerability`), und welche beim Zufügen hält, steht dort neben ihr. Andere Rollen haben keine Unverwundbarkeit; ihre sofortige Selbstheilung (Second Wind)
  oder ein eigener Schild kommt so spät an wie bei den Tanks. Was die Heilung der Gruppe aus der Meldung liest, steht in
  Konzept 07, „Der gemeldete Treffer“.

## Krieger: Urimpuls für sich oder Urflackern für andere

**Seine Vorgabe (29.09.2026), im Wortlaut:**
„nascent flash dahingehend im vollständigen loop bewerten: ist der tankbuster tödlich? braucht der tank nach dem
tankbuster viel heilung? ist der tankbuster mit bestehenden schilden, minderung und bestehenden hot oder sonstiger
verfügbarer heilung so gut wegsteckbar, dass nascent flash auf andere gecasted werden kann. auf wen soll nascent flash
denn gecasted werden? auf heiler? heiler haben eine höhere priorität als normale damagedealer. auch da dann prüfen: was
ist beim ziel vorhanden? schilde, bestehender hot, bestehende minderung. haben die ziele debuffs, hat der tank debuffs?
bewertungstriage = muss auf jemanden durch tod verzichtet werden und wer ist am ehestens entbehrlich?" Einordnung:
Vorgabe mit Kriterien für die vorgelegte Entscheidung (A191). Der Satz „Heiler haben eine höhere Priorität als normale
Damagedealer" bestätigt die Rollenordnung aus Konzept 07, „Vorgabe des Auftraggebers“; dort gilt sie bei gleicher
Gefährdung.

### Mechanik

Wirktexte, Job-Guide und Spieldaten, abgerufen 29.09.2026.

| | Bloodwhetting (82, auf sich) | Nascent Flash (76, auf ein Mitglied, nicht auf sich) |
|---|---|---|
| Minderung | −10 % für 8 s, dazu Stem the Flow −10 % für 4 s | dieselbe auf dem **Ziel** (Nascent Glint, Stem the Flow) |
| Barriere | Stem the Tide, 400 Potenz, 20 s | dieselbe auf dem **Ziel** |
| Heilung | 400 Potenz je Waffenfertigkeit, 8 s, auf den Krieger | 400 Potenz je Waffenfertigkeit auf den **Krieger** (Nascent Flash) **und** 100 % davon auf das Ziel |
| Abklingzeit | 25 s, gemeinsam (Abklingzeitgruppe 7, auch Raw Intuition) | |

**Daraus folgt die tragende Feststellung: Nascent Flash auf einen anderen kostet den Krieger keine Heilung.** Er
heilt sich damit genauso wie mit Bloodwhetting. Er verliert Minderung und Barriere: in den ersten 4 s rund 19 %
weniger Schaden (0,9 × 0,9: Minderungen multiplizieren sich, The Balance rechnet Bloodwhetting genauso, „100 x 0.9 x 0.9 = 81“), danach
bis 8 s 10 %, und 400 Potenz Barriere. Die zweite seiner Fragen, ob der Tank nach dem Tankbuster viel Heilung
braucht, trägt deshalb keinen Grund, Nascent Flash zurückzuhalten.

### Sachstand im Code

- **Nascent Flash geht an jedes Mitglied, das nicht unverwundbar ist** (A226). Der Zielfilter liest
  `IsUnprotectedForHealing()`: `CanBeHealed()`, wahr, solange **keine** Unverwundbarkeit liegt, die länger als zwei GCDs
  anhält (Konzept 07, „Geschützte zuletzt: das Vorzeichen der Schutzprüfung“), mit Living Dead nicht gezählt, solange
  seine Rückhaltung aus ist (A306). Negiert ließe er nur Geschützte durch – einen Tank unter Holmgang, Superbolide,
  Hallowed Ground oder Living Dead –, und der Krieger heilte praktisch nie ein anderes Mitglied (so in Upstream seit
  c3fac720b). `check_invuln_polarity.py` hält die Polarität in der CI, auch an Heilzielwahl und Excogitation.
- Nascent Flash liegt im Heilpfad der Fähigkeiten (`HealSingleAbility`, Upstream c3fac720b). Dieser läuft im
  Dispatch vor der Einzelabwehr und vor dem allgemeinen Pfad. Ziel ist ein Mitglied unter
  `Nascent Flash Heal Threshold` (0,6, Vorausschau), nicht unverwundbar, gewählt nach „Nascent Flash target
  priority": ab Werk „Most in danger of dying first …" (`ByDanger`), die Heilzielwahl (`TargetType.Heal`, Abschnitt „Auf wen?"); die drei übrigen
  Einstellungen nach dem niedrigsten **Prozentsatz der aktuellen Gesundheit** (ohne Vorausschau, ohne Barriere),
  Heiler zuerst oder nur Heiler (Stand 16.11.2026).
- Bloodwhetting fällt für sich
  - in der Einzelabwehr (Tankbuster, Beschuss) mit „Use Bloodwhetting/Raw intuition on single enemies" (ab Werk **an**,
    Grund unter „Die Regeln je Fähigkeit, mit Grund“, Regel 3; aus fällt Bloodwhetting vor einem Boss-Tankbuster nicht,
    erst danach reaktiv) oder bei mehr als zwei Gegnern in Reichweite, wenn der Treffer ihn selbst erreicht (Abschnitt
    „Auch als zweiter Tank“);
  - im Schutzpfad vor den Angriffsfähigkeiten (`ProtectiveAbility`) reaktiv unter „Bloodwhetting/Raw intuition heal threshold" (0,7);
  - im allgemeinen Pfad bei jeder Abklingzeit, solange kein Heiler lebt und ein Gegner ihn angreift
    (`DataCenter.UnhealedUnderAttack`, mit „Without a living healer, spend your defence to stay alive longer", Konzept
    08, „Ohne Heiler: den eigenen Tod hinauszögern“; A817, A818). Upstream (5afb824d4, 25.04.2026) fragt dort
    „allein in der Gruppe und ein Gegner in Reichweite“; der Zweck – allein heilt ihn niemand – ist der Fall
    „ohne Heiler“, deshalb ersetzt, nicht gestrichen: Allein gegen Gegner, die ihn angreifen, geht Urimpuls weiter bei
    jeder Abklingzeit, auch mit „single enemies“ aus. „Angreifen“ wie in Konzept 08,
    „Ohne Heiler: den eigenen Tod hinauszögern“, Punkt 1. Andere Tanks haben keine solche Abkürzung (Suche über alle
    Rotationen, 15.11.2026).

### Auch als zweiter Tank

Ob eine Abwehr, die nur den Tank selbst schützt, bei einem Einzeltreffer fällt, entscheidet eine Frage an einer Stelle für alle Jobs: Erreicht
der Treffer ihn (`SingleHitReachesPlayer`, Konzept 13)? Wen das Ziel des Tanks gerade anvisiert, ist dafür kein Maß: Einen
Marker, einen doppelten Tankbuster oder einen Zusatzgegner nimmt auch, wen der Boss nicht ansieht (A1611).
- *Im Kampf:* Beide Tanks tragen einen Marker, der Boss sieht den anderen an. Der Krieger als zweiter Tank wirkt Urimpuls und
  unter Stufe 92 Vengeance für seinen Treffer, der Dunkelritter unter Stufe 92 Shadow Wall. Dark Missionary geht auch von einem
  Dunkelritter, den der Boss nicht ansieht: Die Fläche trifft die ganze Gruppe. Equilibrium heilt den Krieger unter seiner
  Schwelle, gleich wen der Boss ansieht.
- *Grenze:* Ein doppelter Tankbuster ohne Marker, ohne gezieltes Wirken und ohne Vorhersage ist für den zweiten Tank nicht
  zu erkennen; seine Einzelabwehr bleibt aus, bis ein Treffer ihn erreicht hat.
- *Ausgeschlossen:* die Prüfung „mein Ziel sieht mich an“ in den Grundregeln von Vengeance, Raw Intuition, Equilibrium, Shadow
  Wall und Dark Missionary (Upstream 292826fad, 27.07.2024). Damnation, Shadowed Vigil, Bloodwhetting und die Abwehr von
  Paladin und Revolverklinge tragen sie nicht; derselbe Tank verlöre sie also durch eine niedrigere Stufe. Dem Plan des
  gemessenen Tankbusters nähme sie ein Glied, das er eingerechnet hat.
- *Preis:* Eine fremde Rotation, die eine dieser Aktionen ohne eigene Bedingung ruft, wirkt sie als zweiter Tank ebenfalls;
  die Einzel- und die Flächenabwehr lassen sie nur bei einem Treffer auf ihn durch, die Heilung nur unter der Schwelle der
  Rotation.
- *Gegenthesen:* (1) *Kein Defekt, der zweite Tank wird nicht getroffen:* Dann lässt die Trefferfrage die Abwehr ohnehin nicht
  durch. (2) *Option falsch, eine Ausnahme nur für Marker genügt:* Sie ließe Equilibrium, Dark Missionary und
  Zusatzgegner aus. (3) *Ausgeliefert, und nichts ändert sich:* wo der Tank allein ist oder den Boss hält.

### Bewertung nach seinen Kriterien

**Ist der Tankbuster tödlich?** Für einen gewirkten Tankbuster, den die Tankbuster-Tabelle kennt (Konzept 13, „Die Tankbuster-Tabelle“), rechnet
es der Plan (Abschnitt „Gemessener Tankbuster: das geringste Mittel"): Der Krieger braucht Urimpuls genau dann, wenn der
Plan ihn als gebrauchtes Glied führt (`NeedsBloodwhettingHimself` liest dann `TankbusterPlanNeeds`). Ohne Messung – ein
Marker, eine BossModReborn-Vorhersage, eine noch nie gemessene Aktion – kennt RSR keine Höhe: BossModReborn meldet Art,
Zeitpunkt und Getroffene, nicht die Höhe (Konzept 07, „Gefährdungsklassen statt einer Kette von Kurzschlüssen“). **Dann
gilt ein angekündigter Tankbuster auf den Krieger als möglicherweise tödlich**: Er ist angekündigt, also wahrscheinlich,
und seine Höhe ist unbekannt — nach seiner Spielweise geht dann die Sicherheit vor.

**Ist er mit Bestehendem wegsteckbar?** Mit Messung beantwortet es der Plan. Ohne Höhe nur in einem Fall entscheidbar,
und der ist vollständig: Liegt eine Unverwundbarkeit (Holmgang, oder jede andere aus `NoNeedHealingStatus`) auf dem
Krieger und steht sie bis zum Zufügen des Tankbusters, kann er ihn nicht töten. Holmgangs Untergrenze zählt beim
Zufügen; endet er zwischen Wirkbeginn und Zufügen, tötet der Treffer. Die Unverwundbarkeit zählt deshalb nur, wenn sie
jeden Tankbuster überdauert, der gerade auf ihn gewirkt wird: Rest des Wirkens, ein GCD bis zum Zufügen und die Dauer der
Serie – derselbe Horizont wie im Plan („Die Rechnung“, H_S; `TankbusterForecast.PlayerInvulnerableThroughEveryCast`,
A1313). Für eine BossModReborn-Vorhersage gilt ihr Zeitpunkt samt demselben GCD. Steht nur ein Marker ohne bekannten
Zeitpunkt da, zählt sie nicht: Der Treffer kann nach ihrem Ende kommen, und Urflackern wartet dann höchstens, bis der
Marker weg ist. Schilde, laufende Minderungen, HoTs und die Heiler senken
den Treffer oder füllen nach; ob das genügt, hängt an der Höhe, die fehlt.

**Wird Bloodwhetting für den Tankbuster überhaupt gewirkt?** Das ist die Frage, die der Code beantworten kann, und
sie entscheidet, ob eine Zurückhaltung etwas bewirkt. Fällt Bloodwhetting nicht vor dem Tankbuster (mit „single enemies“ aus bei
einem einzelnen Boss), hält eine Zurückhaltung Nascent Flash vom Mitglied fern, ohne dass der Krieger am Treffer
etwas davon hat; seine reaktive Nutzung danach ersetzt Nascent Flash bis auf Minderung und Barriere, und die Heilung
bekommt er ohnehin. Die Zurückhaltung für den Tankbuster gilt deshalb nur, wenn die Einzelabwehr Bloodwhetting
wirken würde — dieselbe Bedingung an derselben Stelle (`BloodwhettingForDefense`), nicht kopiert.

**Wann ein Tankbuster „auf ihn und vor der Abklingzeit" kommt:**
- ein gelisteter Tankbuster-Zauber auf ihn oder ein Tankbuster-Marker auf ihm (`IsHostileCastingTankBusterAtMe`,
  wenige Sekunden voraus);
- BossModReborn sagt einen Tankbuster innerhalb der Abklingzeit von Nascent Flash voraus (25 s, aus den
  Spieldaten). Wen er trifft, sagt der Eintrag selbst, auch weit voraus (`DataCenter.BMRTankbusterOnPlayerIn`). Kommt die
  Ansage nur aus der Zeitleiste, nennt sie niemanden; dann gilt als Näherung: auf ihn, solange sein
  Ziel ihn anvisiert (Schluss, nicht belegt — Tankbuster auf den zweiten in der Feindseligkeit gibt es).
- Der erste Fall gilt auch für den zweiten Tank: Sein Marker ist sein Treffer, die Einzelabwehr wirkt Urimpuls dafür
  (Abschnitt „Auch als zweiter Tank“), und Urflackern bleibt so lange bei ihm.
Ohne BossModReborn-Modul bleibt nur der sichtbare Zauber oder Marker; die Zurückhaltung greift dann nur Sekunden
vorher. Das ist eine Grenze, kein stiller Ausfall: Die Regel hält dann seltener, nie falsch.

**Auf wen?** Nascent Flash ist eine Heilung samt Minderung und Barriere. Für die Zielwahl der Heilung gilt seine Vorgabe
aus Konzept 07, „Vorgabe des Auftraggebers“: **wer am stärksten gefährdet ist zu sterben; bei gleicher Gefährdung Heiler
vor Tank vor Schadensausteiler.** Genau das tut die Heilzielwahl des Baums (`FindHealTarget`): die kritische Klasse
zuerst, nach absoluten effektiven Punkten; mit „Choose the heal target by danger" die Klassen 2 und 3; Gleichstand nach
Rolle. Die drei vorhandenen Einstellungen tun es nicht: „Lowest HP party member" sortiert nach aktuellem Prozentsatz und
übergeht Barriere und Verlauf; „Healers first" zieht jeden Heiler unter der Schwelle einem sterbenden Schadensausteiler
vor, was die Rollenordnung über die Gefährdung stellt; „Healers only" lässt alle anderen aus. **Deshalb eine vierte
Einstellung: „Most in danger of dying first …" (`ByDanger`) — die Heilzielwahl.** Die drei bestehenden behalten ihre Bedeutung, weil ihr Text bindet.

**Was beim Ziel vorhanden ist:**
- *Schilde* zählen in der kritischen Klasse (effektive Gesundheit). Wer hinter einer Barriere steht, fällt nicht in
  sie. Für die Heilschwelle zählen sie nicht, nach seiner Entscheidung A85: Gesundheit und Schild ersetzen einander
  nicht.
- *HoTs und Minderungen* wirken über den gemessenen Verlauf: Er ist netto aller Heilung und Minderung, die
  Vorausschau liest ihn (mit „Heal ahead of incoming damage" an).
- *Ein Nascent Glint eines anderen Kriegers* sperrt das Ziel nicht: Beide stehen nebeneinander (sechs von sechs Fällen in
  43 Mitschnitten); gesperrt ist es nur unter dem eigenen.
- *Unverwundbare* sind ausgeschlossen (Filter), *Heilung wirkungslos* (`HealingIneffectiveStatus`: Mounted, Fluch des
  Drachen, Chaoserde; Konzept 07, „Heilziele außerhalb der Gruppe: Figuren, die nur Einzelheilung besiegt“, A516) ebenfalls — in allen vier Zielwahlen.
  - *Minderung und Barriere wirken unter Fluch des Drachen trotzdem:* In einem Mitschnitt vom 09.12.2026 hob Stem the Tide
    die Barriere eines Verfluchten von 0 auf 7 %; Divine Veil und Radiant Aegis wirkten in anderen Kämpfen ebenso.
  - *Warum er kein Ziel wird:* Von 72 Trägern in 27 Mitschnitten starb keiner, und nur zwei fielen unter die Schwelle von
    60 % (9 % und 42 %). Der Heilanteil verfiele an ihm, und Urflackern nähme dem Krieger Urimpuls.
  - *Wo der Schutz zählt, bekommt er ihn:* Gilt ihm ein Tankbuster, geht die Hilfe an ihn (Abschnitt „Hilfe für das Ziel
    eines Tankbusters“); dieser Weg fragt nicht nach der Heilung.
  - *Chaoserde* lässt den Träger mit 1 LP stehen, wenn ein Treffer ihn töten würde (Wirktext 1605); *Mounted* hebt auch
    andere günstige Wirkungen auf (Wirktext 1420). Dort hilft Urflackern nicht.

**Debuffs:**
- *Beim Ziel:* Doom zählt als 1 % Gesundheit und steht damit vorn — gegen Verhängnis hilft nur der Heilanteil von
  Nascent Flash, weil es erst bei voller Gesundheit endet und beim Ablauf tötet, gleich welcher Schaden fiel (Konzept
  07, „Reinigung oder Heilung“); Minderung und Barriere helfen dort nicht. Die volle Heilung kommt aus dem Heilpfad der
  Heiler. `HpRecoveryDown` mindert nur die
  Heilung; Minderung und Barriere wirken voll, das Ziel bleibt Kandidat. Eine Verwundbarkeit erhöht den Eingang;
  der Verlauf zeigt ihn.
- *Beim Krieger:* Eine Verwundbarkeit macht den nächsten Tankbuster härter. Mit Messung führt die Tankbuster-Tabelle
  den Wert unter Verwundbarkeit eigens (Konzept 13, „Was gemessen wird“); ohne Höhe ändert sie an der Regel nichts, die bereits vorsichtig
  ist. Heilstrafen (Scalebound, Shackled Healing) sperren den ganzen Heilpfad
  schon (`PlayerHealingPunished`).

### Die Triage: wer verzichtet, wenn beide es brauchen

Sein Bedarf an Bloodwhetting besteht, wenn **(a)** ein Tankbuster auf ihn vor der Abklingzeit kommt und Bloodwhetting
dafür gewirkt würde, **(b)** er selbst in der kritischen Klasse steht, oder **(c)** ein Pull auf ihm steht, für den die
Einzelabwehr Urimpuls wirken würde (`TankPullOnPlayer`, A1384), außer eine Unverwundbarkeit steht
  länger, als Urimpuls wirkt: Dann minderte er nichts.
- *Im Kampf:* Zehn Gegner schlagen auf den Krieger, der Dragoon steht nach einer Fläche bei 55 %. Der Heilpfad läuft vor
  der Abwehr; ohne (c) ginge Urflackern an ihn, und dem Krieger fehlten 25 s lang 19 % in 4 s, 10 % bis 8 s und die
  Barriere gegen alle zehn. Mit (c) geht Urimpuls an ihn selbst; den Dragoon füllt der Heiler.
- *Preis:* Ein nicht kritisches Mitglied unter der Schwelle hängt bis nach dem Pull an den Heilern. Sobald es kritisch
  wird, gewinnt es wie gegen (a).
- *Gegenthese – Urflackern heilt den Krieger ebenso, er verliert also nichts:* Das gilt für die Heilung, nicht für
  Minderung und Barriere; im Pull trifft jeder Gegner in diesem Fenster.

Besteht ein Bedarf, geht Nascent Flash nur an ein Mitglied, das die
Triage gegen ihn gewinnt; die Tabelle stuft nach Rolle und beim Tank nach dem Grundsatz „sicher vor möglich":

| Mitglied | gewinnt gegen seinen Bedarf? | Grund |
|---|---|---|
| nicht kritisch, gleich welche Rolle | nein | es stirbt nicht am nächsten Treffer; die Heiler decken es |
| **Heiler**, kritisch | **ja** | fällt der Heiler, fällt die Gruppe mit ihm (seine Begründung) |
| **Tank**, kritisch | ja, solange der Krieger selbst nicht kritisch ist; vor einem gemessenen Tankbuster nur, solange die Unverwundbarkeit des Kriegers übernehmen kann (D3) | gleiche Rolle; sein Tod ist sicher, der ungemessene Tankbuster möglich; der gemessene ist es nicht mehr |
| **Schadensausteiler**, kritisch | gegen (a) vor einem ungemessenen Tankbuster und gegen (c) **ja**, solange der Krieger selbst nicht kritisch ist; gegen (b) **nein** | gegen (a): sein Tod ist sicher, der ungemessene Tankbuster nur möglich – „sicher vor möglich“ wie beim Tank; gegen (b) ist die Gefährdung gleich, und die Rolle entscheidet: am ehesten entbehrlich, wiederbelebbar, während ein toter Tank meist den Kampf kostet |

**Warum der Schadensausteiler gegen (a) gewinnt:** Bloodwhetting ist am Tankbuster ein kleiner Anteil – rund 19 % in 4 s
und eine Barriere – und oft nicht der Unterschied zwischen Leben und Tod; Nascent Flash auf einen kritischen
Schadensausteiler ist es. Seine Ordnung stellt die Gefährdung vor die Rolle; die Rolle entscheidet nur bei gleicher
(Konzept 07, „Die Rangfolge der Zielwahl“). Gegen einen gemessenen Bedarf entscheidet der Plan (Abschnitt
„Andere Pfade, die dem Plan ein Glied nehmen“). *Preis:* Der Krieger nimmt den ungemessenen Tankbuster ohne −19 % in
4 s, −10 % bis 8 s und 400 Potenz Barriere; tötet der Treffer genau um diesen Teil, fängt ihn nur die Unverwundbarkeit
über die Meldung (Abschnitt „Ein gemeldeter Treffer, der tötet“), und ein toter Tank kostet meist den Kampf.

**Was der Vorrang des Heilers kostet:** Vor einem gemessenen Tankbuster, den der Krieger ohne Urimpuls nicht übersteht und für den seine
Unverwundbarkeit nicht bereit ist, stirbt er, wenn der Heiler ihn nicht mehr rechtzeitig füllt. *Es überwiegt trotzdem:* Lebt der Heiler, belebt er den Tank
wieder, mit Spontaneität binnen eines GCD; stirbt der Heiler, heilt niemand mehr, und in einer Vierergruppe ohne Beschwörer oder Rotmagier belebt
auch niemand. Mit bereiter Unverwundbarkeit überleben beide.

Dieselbe Tabelle gilt für jede Hilfe eines Tanks, die ihm ein eigenes Glied nimmt (Nascent Flash, Herz des Korunds), an einer Stelle (`HelpWinsTriage`).

### Grenzen

- Mit „single enemies" aus fällt Bloodwhetting vor dem Tankbuster eines einzelnen Bosses nicht; dann gibt es den
  Konflikt am Tankbuster nicht, und die Regel hält dort auch nicht (Bedingung (a)). Bedingung (b) besteht immer.
- Die Näherung „wen sein Ziel anvisiert, der bekommt den Tankbuster" kann irren; dann hält der Krieger Nascent Flash für
  einen Treffer, der den anderen Tank trifft — und gerade der könnte es brauchen. Der Fehler schützt den Krieger und
  kostet den Getroffenen: Urflackern fehlt dem anderen Tank an genau diesem Treffer. Er gilt nur, solange allein die Zeitleiste den
  Tankbuster ansagt, und endet, sobald BossModReborn den Getroffenen nennt; der andere Tank bekommt die
  Hilfe dann auch bei einem nur von BossModReborn angekündigten Tankbuster (Abschnitt „Wen eine Vorhersage außer dir
  nennt“). Preis: ein Tankbuster auf den zweiten in der
  Feindseligkeit ohne Urflackern; Häufigkeit unbelegt. Gegen (b) verliert ein kritischer Schadensausteiler (Zeile
  „Schadensausteiler“ unter „Die Triage: wer verzichtet, wenn beide es brauchen“).
- Ohne Tankbuster-Signal greifen nur (b) und (c). Ohne Bloodwhetting in der
  Einzelabwehr greift nur (b) — richtig so („Wird Bloodwhetting für den Tankbuster überhaupt gewirkt?“). Mit „Most in danger of dying first …" (`ByDanger`) ändert sich die Wahl nur, wo kritische
  Klasse, Barriere oder Verlauf vom Prozentsatz abweichen; sonst wählt sie denselben.

### Einstellungen und Bausteine


- `WAR_Reborn.BloodwhettingForDefense`: die Bedingung der Einzelabwehr, gelesen von ihr und von der Zurückhaltung.
- Einstellung **„Keep Bloodwhetting for yourself when you need it"**, ab Werk **an** (der im Kampf sinnvollere Wert, seine Vorgabe vom
  29.09.2026): hält Nascent Flash nach (a), (b), (c) und der Triage zurück.
- Vierte Zielwahl **„Most in danger of dying first …" (`ByDanger`)**, ab Werk gewählt (angehängt; Rotationseinstellungen speichern den Namen).
- Heilung-wirkungslos-Ausschluss in allen vier Zielwahlen.
- Der Zielfilter liest die Polarität richtig (Abschnitt „Sachstand im Code“; belegter Defekt, ohne Schalter).
- Option „Use Nascent Flash on another party member a tankbuster is aimed at", ab Werk an (Abschnitt
  „Hilfe für das Ziel eines Tankbusters“).

## Krieger: die übrige Abwehr

**Seine Fragen und Aufträge (01.10.2026):** „abtausch auf tankbuster durch boss bringt nichts, wird aber gecasted"
(Boss allein in der Arena, Krieger); „ist kampfrausch vor tankbuster nicht sinnvoll? warum nicht genutzt?"; „evtl.
auch bei gruppenpulls wall to wall sinnvoll. alle defskills warrior im vollen loop prüfen, bewerten, schauen, wie
bislang genutzt"; „in die bestehenden konzepte einarbeiten im vollen loop, kritisch alles bewerten". Einordnung:
Beobachtung mit Hinweis auf die Lage, Frage, Prüfauftrag.

**Maßstab:** seine Spielweise — Sicherheit vor Schaden, gewichtet mit der Wahrscheinlichkeit des Treffers. Ein
gemessener Tankbuster gehört dem Plan (Abschnitt „Gemessener Tankbuster: das geringste Mittel"): Sein Zurückhalten
lässt aus den Pfaden unter „Wie RSR sie nutzt, und was davon richtig ist" nur seine Glieder durch. Ohne Messung gilt ein angekündigter Tankbuster auf ihn als
wahrscheinlich und möglicherweise tödlich (Abschnitt „Krieger: Urimpuls für sich oder Urflackern für andere"). Für einen Pull misst die Wahrscheinlichkeit der gemessene Gesundheitsverlauf. Keine
der Abwehrfähigkeiten kostet Schaden; ihr Preis ist allein die Abklingzeit, also ob sie beim nächsten Bedarf fehlt.
Referenz für Rotationen: The Balance, Warrior Basic Guide, „Staying Alive" (abgerufen 01.10.2026).

### Die Fähigkeiten

Job-Guide deutsch und englisch, abgerufen 01.10.2026.

| Fähigkeit | Stufe | Abklingzeit | Wirkung |
|---|---|---|---|
| Schutzwall (Rampart) | 8 | 90 s | −20 % für 20 s; ab Stufe 94 (Merkmal Verbesserter Schutzwall) Heilung auf ihn +15 % |
| Tiefschlag (Low Blow), Zwischenruf (Interject) | 12, 18 | 25 s, 30 s | Betäubung, Unterbrechung |
| Reflexion (Reprisal) | 22 | 60 s | Gegner im Umkreis von 5 Yalm −10 % Schaden für 15 s |
| Kampfrausch (Thrill of Battle) | 30 | 90 s | maximale Gesundheit +20 % und aufgefüllt, Heilung auf ihn +20 %, 10 s |
| Abtausch (Arm's Length) | 32 | 120 s | Rückstoßschutz 6 s; wer ihn physisch trifft, bekommt Gemach +20 % für 15 s |
| Rachsucht (Vengeance) → Verdammnis (Damnation) | 38 → 92 | 120 s | −30 % → −40 % für 15 s; Verdammnis danach Regeneration (Status Primeval Impulse) |
| Holmgang | 42 | 240 s | Gesundheit fällt 10 s lang nicht unter 1 |
| Urinstinkt (Raw Intuition) → Urimpuls (Bloodwhetting) | 56 → 82 | 25 s, geteilt mit Urflackern | −10 % (6 s → 8 s), Heilung je Waffenfertigkeit; Urimpuls dazu −10 % für 4 s und eine Barriere |
| Äquilibrium (Equilibrium) | 58 | 60 s | Heilung 1200 Potenz und Regeneration |
| Abschütteln (Shake It Off) | 68 | 90 s | Gruppenbarriere 15 % der Maximalgesundheit; hebt Kampfrausch, Rachsucht/Verdammnis und Urinstinkt/Urimpuls auf, +2 % je aufgehobenem Effekt |
| Urflackern (Nascent Flash) | 76 | 25 s, geteilt | Urimpuls-Wirkung auf ein Mitglied, Heilung auf ihn |

The Balance führt sie als Stapel für Tankbuster, von „Reprisal | Thrill | Rampart | Bloodwhetting" bis zum „Kitchen
Sink" aus allen fünf, mit Holmgang als letzter Stufe. Urimpuls heilt je Treffer, „very powerful in dungeons";
Äquilibrium ist „great when used with Thrill of Battle, Rampart or both". Abschütteln bemisst seine Barriere an der
durch Kampfrausch erhöhten Maximalgesundheit („Big Value"). Reflexion auf einen Tankbuster ist „very situational",
weil sie für den nächsten Raidwide fehlen kann.

### Wie RSR sie nutzt, und was davon richtig ist

Die Einzelabwehr des Kriegers (`WAR_Reborn.DefenseSingleAbility`) öffnet zweimal: für einen Tankbuster oder Zauber
auf ihn (Marker, gelisteter Zauber, Vorhersage innerhalb von „Tankbuster mitigation lead time",
ab Werk 3 s) und für einen Pull (`TankPullOnPlayer`: mindestens „Use tank mitigation when this many enemies target you" Gegner auf ihm in 3 Yalm, er wird
getroffen). Je Einwebeplatz fällt die erste passende Fähigkeit in dieser Reihenfolge:

0. Unter **Holmgang** und an der Linie „Use invulnerability below this HP“ (ab Werk 15 %) wartet jede Minderung der Einzelabwehr, bis
   Holmgang binnen eines GCDs endet; dann geht sie nach der Reihenfolge darunter („Solange er nicht sterben kann, wartet die Minderung“). Holmgang hält die LP über 0:
   Solange sie am Boden liegen, verschont eine Minderung nichts. Danach steht der Krieger nahe 1 LP im laufenden Schaden,
   und dort braucht er sie.
   - *Im Kampf:* Im Pull fällt er auf 1 LP, Holmgang läuft 10 s. In den letzten 2,5 s gehen Verdammnis und Urimpuls, und
     ihre 15 und 8 s liegen fast ganz hinter Holmgangs Ende.
   - *Optionen:* (0) bis zum Ende sperren: Die erste Minderung käme nach dem ersten Treffer, den er mit 1 LP nicht
     überlebt. (A) sofort: bis zu 10 von 15 s ohne Wirkung. (B) im letzten GCD: gewählt; derselbe Vorlauf, mit dem der
     Plan ein fehlendes Glied freigibt.
   - *Preis:* Hat der Heiler ihn bis dahin aufgefüllt, liegt er über der Linie, und es gelten die gewöhnlichen Regeln.
     Sonst fehlt Verdammnis dem nächsten Tankbuster, bis zu 120 s; ohne sie stirbt er vorher.
   - *Falsifikation:* *Kein Defekt?* Nur, wenn der Heiler ihn sicher füllt; das ist eine Annahme über andere. *Option
     falsch?* Mit 1 LP tötet ihn auch ein geminderter Treffer, wenn keine Heilung kommt; mit ihr überlebt er eher.
     *Ausgeliefert, und nichts ändert sich?* Ohne offene Einzelabwehr, etwa ohne Pull und ohne Tankbuster.
1. **Verdammnis/Rachsucht**, dann **Schutzwall** für einen vorhergesagten, markierten oder gewirkten Tankbuster, vor allen
   kurzen („Die große Minderung zuerst“). Schutzwall nur, wenn die große Minderung nicht läuft und nicht eben fiel (A243): je Tankbuster eine
   der beiden.
2. **Abtausch** auf einem Rudel gewöhnlicher Gegner für den Slow, Bosse nicht mitgezählt, mit „Use Arm's Length on a
   pull for its Slow" (ab Werk an; nicht, wenn BossModReborn einen Rückstoß ankündigt, für den er bleiben muss; A236),
   im Pull erst, wenn der gemessene Verlauf ihn braucht („Die Abwehr im Pull“).
   *Richtig:* Er mindert den Treffer nicht, der ihn auslöst; auf einen Tankbuster fällt er nicht.
3. **Urimpuls/Urinstinkt** mit „single enemies" (ab Werk an, A237) oder mehr als zwei Gegnern. *Richtig:* Er ist der
   Kern jedes Stapels und heilt im Pull je Treffer.
4. **Kampfrausch** vor einem Tankbuster auf ihn innerhalb seiner Wirkdauer (A237).
5. **Verdammnis/Rachsucht** und **Schutzwall** ohne Vorhersage, über die gemeinsame Methode aller Tanks
   (`StaggeredBigMitigation`, Abschnitte „Die Abwehr im Pull“ und „Ohne Vorhersage: eine zur Zeit“): im Pull erst, wenn
   der gemessene Verlauf sie braucht; sonst, sobald sie bereit sind, Verdammnis zuerst. Beide
   schließen einander über `StatusHelper.RampartStatus` aus.
6. **Reflexion**, nachgeführt oder sobald sie fehlt; am Tankbuster zurückgehalten, wenn er gedeckt ist und ein
   Raidwide nach ihrem Ende ansteht (`KeepsPartyHelpForRaidwide`, A244).

Außerhalb der Einzelabwehr:
- **Kampfrausch** und **Äquilibrium** reaktiv unter „Thrill Of Battle Heal Threshold" und „Equilibrium Heal Threshold"
  (ab Werk je 0,6; Vorausschau bis zur Landung); Kampfrausch steht
  davor, also wirkt Äquilibrium unter ihm wie von The Balance empfohlen.
- **Kampfrausch** zusätzlich, wenn die Gesundheit beim gemessenen Verlauf **innerhalb seiner Wirkdauer** unter diese
  Schwelle fiele („Use Thrill of Battle when your health will fall below its threshold within its duration", ab Werk
  an; A239).
- **Urimpuls** reaktiv unter „Bloodwhetting/Raw intuition heal threshold" (ab Werk 0,7), solange ein Gegner in Reichweite
  ist; ohne lebenden Heiler bei jeder Abklingzeit, solange ihn ein Gegner angreift (`DataCenter.UnhealedUnderAttack`,
  A817; Abschnitt „Sachstand im Code“ unter „Krieger: Urimpuls für sich oder Urflackern für andere“).
- **Holmgang** als Notfall bei „Use invulnerability below this HP" (ab Werk 15 %).
- **Abschütteln** als Gruppenheilung und Flächenabwehr.
- **Urflackern**: Abschnitt „Krieger: Urimpuls für sich oder Urflackern für andere".
- **Tiefschlag** und **Zwischenruf**: zentral, nicht auf Bosse, nur auf Gegner, deren Wirken jemanden bedroht (Konzept 03,
  „Unterbrechen, Betäuben, Provozieren: welcher Gegner", A612).

### Die Regeln je Fähigkeit, mit Grund

**1. Urimpuls hält Verdammnis, Schutzwall und Reflexion nicht zurück (A238).** Die Einzelabwehr bricht nicht ab,
solange Urimpuls oder Urinstinkt läuft (Upstream bricht seit 141f9b27a ab), und Urimpuls steht nicht in
`RampartStatus`, der Liste der *großen* Minderungen, die Schutzwall und Verdammnis als Doppelbelegungssperre tragen.
Mit einer der beiden Sperren hieße das im Kampf:
- Am **Pullbeginn**, wenn das Rudel vollzählig ist, kämen Verdammnis und Reflexion erst nach den acht Sekunden von
  Urimpuls.
- Bei **jedem Tankbuster**, für den Urimpuls fällt, kämen Verdammnis und Schutzwall gar nicht – mit „single enemies" ab
  Werk an (A237) bei jedem Tankbuster eines einzelnen Bosses.

Die Liste beschreibt sich selbst als „the big personal mitigations"; Urimpuls ist die kurze Abklingzeit des Kriegers wie
Heart of Corundum, Holy Sheltron und The Blackest Night bei den anderen, und von denen steht keine darin. Ein Eintrag
für Urimpuls widerspräche dem erklärten Zweck der Liste; der Code folgt dem Kommentar. Schutzwall und Verdammnis
staffeln weiter gegeneinander. Andere Leser der Liste: `HasMajorMitigation` (nur Dunkelritter, der nie Urimpuls trägt)
und `KeepsPartyHelpForRaidwide` (jeder von einem ungemessenen Tankbuster getroffene Tank, A1319).

*Gegenposition:* Ohne Sperre überlappen Urimpuls und Verdammnis. Das ist der Stapel „Damnation + Bloodwhetting" der
Referenz und kostet nichts, weil Urimpuls nach 25 s wieder bereit ist.

**2. Kampfrausch vor dem Treffer (A237, A239).**
- *Tankbuster:* Er fällt vor einem Tankbuster auf ihn, innerhalb seiner Wirkdauer (`TankbusterOnMeWithin`, zentral für
  jeden Tank; Dauer aus den Wirktexten). „Auf ihn" heißt: Marker oder gelisteter Tankbuster-Zauber auf ihm, oder eine
  Vorhersage, die ihn nennt oder, wo sie niemanden nennt, wen sein Ziel anvisiert (Schluss). Nicht unter
  Unverwundbarkeit. Option „Use Thrill of Battle before a tankbuster on you", ab Werk an. Er fällt auch auf einen
  Tankbuster, den Verdammnis schon nimmt. *Verworfen (A248):* ihn dort zurückzuhalten, damit er auf den schwächer
  gedeckten Tankbuster unter Schutzwall fällt, wie WrathCombo es tut („align with Rampart", Stand 25.09.2026,
  keine Spielquelle). Das hilft nur, wenn der nächste Tankbuster binnen seiner 90 s Abklingzeit kommt. Kommen sie
  im Abstand von zwei Minuten, nimmt Verdammnis jeden, und Kampfrausch fiele auf keinen. Den Abstand zum übernächsten
  Tankbuster liefert keine Quelle; BossModReborn sagt nur den nächsten an. The Balance führt „Damnation + Thrill"
  und „Rampart + Thrill + Bloodwhetting" als gleich starke Stapel („The 60s"); eine Zuordnung zu Schutzwall
  nennt sie nicht.
- *Pull (sein Hinweis):* Er fällt, sobald die Gesundheit beim gemessenen Verlauf innerhalb der zehn Sekunden seiner
  Wirkung unter „Thrill Of Battle Heal Threshold" fiele (`GetHealthRatioIn`, die selbstkorrigierte Zeit bis zum Tod).
  Damit liegen die 20 % Gesundheit und die verstärkte Heilung an, solange das Rudel vollzählig zuschlägt, und sie
  tragen die Heilung von Urimpuls und Äquilibrium. Halten die Heiler ihn stabil, ist der Verlauf nicht fallend, und er
  fällt nicht. Keine neue Zahl: Schwelle seine, Dauer aus den Wirktexten. Option „Use Thrill of Battle when your health
  will fall below its threshold within its duration", ab Werk an.
- *Gegenposition, geprüft:* Früher eingesetzt, fehlt er 90 s als Notheilung. Für den Notfall bleiben Äquilibrium (60 s),
  Urimpuls (25 s) und Holmgang. Und reaktiv füllt er dieselben 20 % erst auf, wenn der Treffer gelandet ist; im Pull
  verliert er nichts, wenn er früher kommt, weil der Verlauf den Bedarf schon belegt.
- *Grenze:* Der Verlauf ist linear fortgeschrieben. Ein Rudel, das stirbt, fällt langsamer als vorhergesagt; dann fiel
  Kampfrausch etwas zu früh, in die vorsichtige Richtung.

**3. Urimpuls vor dem Tankbuster eines einzelnen Bosses (A237).** „single enemies" steht ab Werk an, weil das der im
Kampf sinnvollere Wert ist (seine Vorgabe, 29.09.2026): aus fiele Urimpuls gegen einen einzelnen Boss erst nach dem Treffer.
*Restrisiko:* Die Einzelabwehr öffnet auch für einen ungelisteten Zauber eines Gegners auf ihn. Dann kann Urimpuls beim
eigentlichen Tankbuster noch abklingen (25 s).

**4. Kein Abtausch auf einen Boss-Tankbuster (A236).** Er mindert den Treffer nicht, der ihn auslöst; sein Wert ist der
Slow auf die folgenden Angriffe eines Rudels. Bosse zählen deshalb in der Pull-Zahl nicht mit (Punkt 2 unter
„Wie RSR sie nutzt, und was davon richtig ist“).

**5. Je vorhergesagtem Tankbuster ohne Messung Verdammnis/Rachsucht oder Schutzwall.** Regel aller Tanks (Abschnitt
„Je vorhergesagtem Tankbuster eine große Minderung oder Schutzwall“); die kurzen – Urimpuls, Kampfrausch – kommen dazu.

**6. Abschütteln gegen die eigenen Status und gegen den Raidwide (A245).** Abschütteln hat zwei Wege; beide prüfen
die eigenen Status und den angesagten Raidwide (Tabelle), statt es als Erstes zu wirken:
- *Einzelheilung* (`HealSingleAbility`): Sie öffnet, sobald irgendein Mitglied in der Vorausschau unter
  „HealthSingleAbility" fällt (ab Werk 0,7).
- *Flächenabwehr:* Sie öffnet bei einem erkannten Flächenzauber oder einem angesagten Raidwide.

Wirkung (Job-Guide): Barriere 15 % der Maximalgesundheit je Mitglied, 30 s; Heilung 300 Potenz und Regeneration;
Abklingzeit 90 s. Es hebt Kampfrausch, Rachsucht/Verdammnis und Urinstinkt/Urimpuls auf, je +2 % Barriere (Abschnitt
„Andere Pfade, die dem Plan ein Glied nehmen“, K1). Die Barriere des Kriegers bemisst sich an seiner Maximalgesundheit
vor der Aufhebung (The Balance). Dass Abschütteln auf raidweiten Schaden gehört, ist eigener Schluss aus seiner Wirkung
(Gruppenbarriere); der Basic Guide führt es unter „Healing“.

| Fall | Gewinn | Kosten | RSR |
|---|---|---|---|
| Einzelheilung, Verdammnis/Rachsucht oder Urimpuls läuft | +2 % Barriere, Heilung für ein Mitglied unter 70 % | bis 15 s −40 % (−30 %) auf ihn, oder Urimpuls' Minderung und Heilung | **wartet**, bis sie enden, auch unter Urinstinkt (K1) |
| Einzelheilung, Raidwide nach Ende der Barriere und vor neuer Bereitschaft angesagt | Barriere für eine Einzellage | fehlt der Gruppe am Raidwide | **wartet** |
| Einzelheilung, Kampfrausch läuft | Barriere an der erhöhten Gesundheit, +2 % | Rest von Kampfrausch | frei |
| Raidwide eines Bosses, Verdammnis läuft, kein Tankbuster vor ihrem Ende | Barriere für alle | Rest von Verdammnis | frei |
| Flächenzauber eines Rudels, Verdammnis/Rachsucht oder Urinstinkt/Urimpuls läuft noch länger als einen GCD | Barriere von 15 % für alle | bis 15 s −40 % (−30 %) gegen jeden Gegner, der auf ihn schlägt | **wartet**; Reflexion geht |
| Raidwide, Verdammnis läuft **für einen Tankbuster, der vor ihrem Ende landet** | Barriere für alle | 40 % am Tankbuster | **wartet** bis nach dem Tankbuster |
| ein Mitglied in Gefährdungsklasse 1, oder der gemessene Raidwide brächte eines dorthin | — | — | jede Rückhaltung weicht (`HoldAreaDefense`), außer der nächsten Zeile |
| gemessener Tankbuster, der Plan braucht Rachsucht/Verdammnis, Urinstinkt/Urimpuls oder Kampfrausch | Barriere für alle | der Tank stirbt nach den Zahlen am Tankbuster | **wartet** auch bei Gefahr für die Gruppe, außer der Raidwide tötet nach den Zahlen einen Heiler oder mehr als ein Mitglied (D2; Abschnitt „Andere Pfade, die dem Plan ein Glied nehmen“, K1) |

Das folgt seinem Kriterium: Wen bringt der Verzicht in ernste Bedrängnis? Am Raidwide verliert die Gruppe die Barriere,
er den Rest seiner Minderung, also bekommt die Gruppe sie. Steht ihm ein Tankbuster unter Verdammnis bevor, verlöre er
40 % an einem möglicherweise tödlichen Treffer; die Gruppe verliert eine Barriere, und gerät sie dadurch in Gefahr,
weicht die Rückhaltung.

*Im Pull* (`TankPullOnPlayer`, kein Boss im Kampf) geht Verdammnis nur, weil der Verlauf sie braucht („Die Abwehr im
Pull“). Nähme Abschütteln sie nach 3 s weg, verlöre er für 12 s 40 % Minderung gegen alle
Gegner zugleich: Beispiel, sie schlagen ohne Minderung 8 % seiner maximalen LP je Sekunde – dann sind das 38 % gegen eine eigene Barriere von 17 %. Die Gruppe bekommt den Zauber mit
Reflexion statt mit der Barriere; brächte er ein Mitglied in Gefährdungsklasse 1, weicht die Rückhaltung. Endet der Status binnen eines GCD, geht Abschütteln: Zu verlieren ist dann weniger, als
die Barriere bringt.
- *Falsifikation:* (1) *Kein Defekt:* ohne Flächenzauber im Rudel; Rudel in Dungeons wirken aber regelmäßig welche. (2) *Option falsch:* Trifft der Zauber drei Mitglieder hart, zählt die
  Barriere mehr als seine Minderung – gemessen harte Zauber heben die Rückhaltung über die Gefahr auf, ein ungemessener
  trifft einmal ohne sie. (3) *Es ändert sich nichts:* unter Stufe 38 (keine Rachsucht) nur
  mit Urinstinkt, und wo der Verlauf keine große Minderung ruft.

*Gegenpositionen:*
- In der Einzelheilung wartet die Heilung für ein Mitglied unter 70 % bis zu 15 s. Ein Mitglied in
  Gefahr bekommt sie trotzdem (die Rückhaltung weicht); darüber heilen die Heiler.
- Ohne Modul gibt es keine Raidwide-Ansage, dann entfällt dieser Teil. Ohne sichtbaren Tankbuster entfällt die Zeile
  „Raidwide, Verdammnis läuft für einen Tankbuster“. Die Statusprüfung wirkt immer.

**7. Reflexion am Tankbuster oder am Raidwide (A244).** Reflexion liegt auf dem Gegner und schützt jeden, den er
während ihrer 15 s trifft (sein Hinweis). Eine Wahl gibt es nur, wenn der Raidwide nach ihrem Ende und vor ihrer neuen
Bereitschaft landet. Dann wartet sie, wenn der Tank seinen Tankbuster schon mit eigener großer Minderung oder Schutzwall
nimmt. Fälle, Quellen und Grenzen in Konzept 08, „Gegner-Debuffs am Tankbuster und am Raidwide", weil die Regel dort für
alle Rollen sitzt.

**8. Verdammnis/Rachsucht und Schutzwall vor Urimpuls und Kampfrausch.** Regel aller Tanks (Abschnitt
„Die große Minderung zuerst“).

**9. Reflexion und Abschütteln wechseln sich über eine Folge von Raidwides ab.** Regel aller Tanks (Abschnitt
„Reflexion und Gruppenwerkzeug wechseln sich über eine Folge von Raidwides ab“).

**Ohne eigene Regel:**
- *Äquilibrium* (reaktiv, unter Kampfrausch), *Holmgang* (Notfall bei „Use invulnerability below this HP", ab Werk 15 %; vorbeugend
  vor einem gemessenen Tankbuster, den nichts Geringeres trägt, über den Plan).
- *Tiefschlag/Zwischenruf* (zentral) und *Urflackern* (A226).

### Referenzen

Stand je Quelle: The Balance 17.12.2026 („Stacking Cooldowns“, „The 60s“), WrathCombo 25.09.2026, xivanalysis
02.10.2026.


| Frage | The Balance | WrathCombo (Stand 25.09.2026, keine Spielquelle) | xivanalysis | RSR |
|---|---|---|---|---|
| Große Minderung und Schutzwall auf einen Tankbuster | eine von beiden plus kurze oder beide zusammen in „The 60s“, beide mit Kampfrausch in „The 80s“ | Vengeance nicht innerhalb 20 s nach Rampart und umgekehrt („Prevent double big mits") | — | eine je Tankbuster (A243) |
| Urimpuls vor dem Tankbuster | Teil jedes Stapels | auf angekündigten Tankbuster | zählt nur die Nutzung | ja, „single enemies" an (A237) |
| Kampfrausch vor dem Tankbuster | in den Stapeln, mit Verdammnis wie mit Rampart („The 60s“) | nur ohne andere große oder mit Rampart, sonst Notfall | zählt nur die Nutzung | auf jeden Tankbuster, für den er bereit ist (A237); WrathCombos Ausrichtung verworfen (A248) |
| Reflexion am Tankbuster | nur mit Vorsicht: sie kann dem nächsten Raidwide fehlen | im Bosskampf nur bei angesagtem Gruppenschaden | — | wartet, wenn der Tank gedeckt ist (A244) |
| Abschütteln | Barriere an erhöhter Gesundheit | im Bosskampf bei Gruppenschaden, nicht innerhalb 10 s nach Reflexion; außerhalb nur ohne Kampfrausch, Verdammnis, Vengeance, Urimpuls | zählt nur die Nutzung | wartet bei Rachsucht/Verdammnis, Urimpuls (A245) und Urinstinkt (K1) und für gebrauchte Glieder des Plans |
| Reflexion und Abschütteln auf demselben Raidwide | keine Aussage im Basic Guide | verteilt (je 10 s Sperre gegeneinander) | — | verteilt, solange das erste wirkt; beide bei Gefahr nach der gemessenen Größe (A340) |

*xivanalysis* bewertet Abwehr nur danach, ob sie genutzt wurde („find helpful times"), ohne Zeitpunktregel. *FFLogs*
liefert Kampfdaten, keine Regeln, und ist für diese Fragen nicht ausgewertet.

### Grenzen

- Die Näherung „wen sein Ziel anvisiert" kann bei Tankbustern auf den zweiten in der Feindseligkeit irren. Dann geht
  Kampfrausch umsonst, in die vorsichtige Richtung.
- Mehr Überlappung am Pullbeginn kann bei einem langen Pull hinten Deckung kosten. Gemindert durch die Staffelung von
  Schutzwall und Verdammnis, die bleibt, und durch Urimpuls alle 25 s.
- Ohne Modul, Marker oder gelisteten Zauber gibt es kein Tankbuster-Signal; Kampfrausch fällt dann nach dem Verlauf
  oder reaktiv.
- Liegt im Fenster der Einzelabwehr (ab Werk 3 s) kein Einwebeplatz mehr, fällt die Minderung eine Lücke früher, bei allen Tanks
  (`DefenceAheadOfGcd`, A1754; Konzept 03, „Weben, Animationssperre und Latenz“).
- Hat er „single enemies" selbst auf aus gestellt, bleibt Urimpuls gegen den Boss reaktiv.
- Mit „Heal ahead of incoming damage" aus bleibt die Pull-Regel von Kampfrausch wirksam; sie liest den Verlauf
  unabhängig davon.

## Hilfe für das Ziel eines Tankbusters

**Sachstand (A328):** Vor einem Tankbuster auf ein anderes Mitglied – meist den anderen Tank – setzt jeder Tank seine
Hilfe für andere auf dieses Mitglied: Paladin Intervention, Krieger Urflackern, Dunkelritter The Blackest Night,
Revolverklinge Herz des Korunds. Die Heiler setzen ihre Einzelabwehr auf dasselbe Mitglied. Beides unterbleibt, wo
der gemessene Tankbuster keine Hilfe braucht (A373, Zielwahl).

**Im Kampf:** Trägt der andere Tank einen Tankbuster-Marker oder wirkt ein Gegner einen bekannten Tankbuster auf ihn,
bekommt er vor dem Einschlag deine Hilfe, und von den Heilern ihre Einzelabwehr statt dessen, den der Boss gerade
angreift (A328). Ohne diese Regel erreichte ihn keine dieser Hilfen gezielt: Herz des Korunds ginge mit
„Only use on tankbuster targets prioritizing self" nie an ihn und an dich selbst nur mit Marker; Intervention
ginge an den, den sein eigenes Ziel angreift, auch bei einem Pull, und nur an einen Tank mit Haltung; Urflackern und
The Blackest Night gingen nur nach Gesundheitsschwellen; Aquaveil, Exaltation und die übrige Einzelabwehr der Heiler
gingen an den Angegriffenen, auch wenn der Marker den anderen Tank nennt.

**Herz des Korunds mit „Full target usage", ab Werk gewählt** (`GNB_Reborn.DefenseSingleAbility`, A467, A1636): erst das Ziel eines
Tankbusters, er selbst vor anderen (`TargetType.Tankbuster`); dann ein Mitglied der kritischen Klasse, das die Triage gewinnt; dann er
selbst, wenn die Einzelabwehr für einen Treffer auf ihn offen steht – im Pull, allein ohne Heiler, unter einem gegnerischen Wirken auf ihn –;
sonst das Mitglied, das die Heilzielwahl vorn sieht (`TargetType.Heal`) – nicht das mit den wenigsten
Lebenspunkten (`TargetType.LowHP`), aus dem Grund in Konzept 07, „Welche Sortierung richtig ist“. Kommt ein Tankbuster
auf ihn, bevor Herz des Korunds wieder bereit ist, geht es an einen anderen nur, wenn der die Triage gewinnt
(`HelpWinsTriage`, wie Urflackern): Das Herz kostet ihn die eigene Minderung und Catharsis of Corundum (900 Potenz);
Urflackern kostet den Krieger Minderung und Barriere, nicht die Heilung.

*Warum ab Werk (A1636):* „Only use on tankbuster targets prioritizing self“, Upstreams Vorgabe seit dem 21.05.2026, hält wörtlich, was es
sagt: Ein Pull hat keinen Tankbuster, also ginge das Herz dort nie, und der Tank stünde ohne seine 25-s-Minderung im Rudel.
- *Im Kampf:* Zehn Gegner schlagen auf die Revolverklinge. Mit „Full target usage“ geht das Herz zu Beginn auf sie selbst und bei jeder Bereitschaft wieder: rund
  28 % weniger Schaden in 4 s, 15 % bis 8 s, danach 900 Potenz Heilung. Im Pull-Modell (Heilung nach dem Netz, je 100 Läufe) sterben Tanks ohne ihre kurze
  Minderung öfter: 0,5 gegen 0,1 im Grundfall, 17,5 gegen 9,2 bei 25 % mehr Schaden, 8,5 gegen 2,5 beim harten Auftakt (200 und 4000 Läufe, 31.12.2026).
- *Aurora ebenso:* „Only use on tankbuster targets …“ ließe die Regeneration (1200 Potenz, zwei Ladungen) im Heilpfad außer an einem Tankbuster-Ziel liegen; ab Werk
  „Full target usage“, also nach der Heilzielwahl.
- *Auroras letzte Ladung* (ab Stufe 84, A1854) bleibt für ein Mitglied in der kritischen Klasse (Konzept 07) und geht dann sofort (`AuroraHeal`), in allen drei Einstellungen. Die Reserve
  kostet keine Anwendung auf Dauer: Die Abklingzeit läuft ab der ersten Ladung, also kommt mit und ohne Reserve eine je 60 s. Gälte sie ausnahmslos, ginge die letzte Ladung nie: Der Tank stürbe bei 15 % mit einer bereiten Aurora.
  *Ausgeschlossen:* sie immer freizugeben – beide gehen dann auf leicht Verletzte am Kampfbeginn, und im Notfall ist keine da.
  „Nur auf sich selbst“ (A1865): Die Bedingung gilt auch, wenn das Ziel der Spieler selbst ist, denn die Zielwahl weist ein genanntes Selbstziel ab, das den Zielfilter der Rotation nicht erfüllt, bevor die Wahl nach Zieltyp den Spieler ungefragt nimmt (A1872). Die Heilflagge öffnet sich
  ebenso für ein verletztes Mitglied; steht der Tank dabei auf vollen LP, geht keine Aurora auf ihn.
- *Preis:* Kommt ein Tankbuster auf den anderen Tank, während das Herz abklingt, fehlt es dort; im Pull trifft jeder Gegner, der Tankbuster ist nur möglich. Vor dem
  eigenen gemessenen Tankbuster hält der Plan es zurück wie jedes Glied.
- *Optionen:* (0) die Vorgabe lassen; (A) „Only use on self“ – nie für einen Sterbenden oder den Co-Tank; (B) den Pull in „Only use on tankbuster targets …“ einbauen – gegen dessen
  Text; (C) gewählt.
- *Falsifikation:* (1) *Kein Defekt:* Der Heiler trägt den Pull auch so. Meist, mit mehr GCD-Heilungen; das Herz kostet nur einen Einschub. (2) *Option falsch:* Im Pull geht es an
  ein Mitglied bei 70 % statt an den Tank – ausgeschlossen, die eigene Stufe steht davor. (3) *Es ändert sich nichts:* wer die Einstellung gespeichert hat, behält seine Wahl.

*Im Heilpfad (A1372):* Steht ein Mitglied in der kritischen Klasse, er selbst eingeschlossen, geht das Herz mit „Full target usage“ auch ohne
offene Einzelabwehr auf es, bei einem anderen mit derselben Triage. Unter 50 % LP löst Catharsis of Corundum sofort aus: 900 Potenz und
15 % Minderung in einem Einschub (27 Mitschnitte, Status 2685: in zehn von zehn Fällen unter 50 % endete er im selben
Augenblick, in 233 ab 50 % im Median nach 20 s).
- *Im Kampf:* Ein Magier steht nach einem Raidwide bei 12 %, kein Tankbuster ist angesagt, der Boss schlägt normal auf den
  Tank. Allein aus der Einzelabwehr heraus bliebe das Herz liegen, bis der nächste Tankbuster kommt.
- *Heart of Stone* (bis Stufe 81) mindert nur 15 % und bleibt der Einzelabwehr.
- *Preis:* 25 s ohne Herz für den Tank. Kommt in der Zeit ein Tankbuster auf ihn, entscheidet die Triage.
- *Falsifikation:* (1) *Kein Defekt:* Der Heiler rettet ihn. Meist, aber das Herz ist ein Einschub ohne GCD-Kosten, und
  ein Toter kostet mehr. (2) *Option falsch:* „nur auf Tankbuster-Ziele“ schließt es aus; deshalb gilt es nur mit „Full
  target usage“. (3) *Ausgeliefert, und nichts ändert sich:* mit abgeschalteter Heilung durch Nicht-Heiler.

**Erkennung** (Stufe „alle", ohne Option, `DataCenter.IsTankbusterAimedAt`): ein bekannter Tankbuster zielt auf das
Mitglied –
- ein Tankbuster-Marker auf ihm, der nicht auf der Liste der Marker ohne Treffer steht (`TankbusterTargetIds`, je Bild
  neu im `TargetUpdater`, für jede Rolle, nur Mitglieder der Gruppe, als Ids, damit kein verschwundenes Objekt weiterlebt);
- ein Gegner, auch eine Hilfsfigur, wirkt auf ihn eine Aktion der Tankbuster-Liste oder eine, die die
  Tankbuster-Tabelle gemessen hat, im Fenster der Wirk-Erkennung (der vorletzte GCD vor dem Ende des Wirkens, unter zwei GCDs Wirkzeit der erste; Konzept 13, „Der Vorfilter davor: der unterbrechbare Cast“). Das Ziel
  eines gezielten Wirkens steht ab Wirkbeginn fest (Abschnitt „Mechanik" des Tankwechsels);
- eine BossModReborn-Vorhersage, die seine Kennung unter den Getroffenen führt (A1357, A1701, „Wen eine
  Vorhersage außer dir nennt“).

Nicht gezählt wird die Lesart „ein Gegner wirkt auf den, den er angreift", die die Einzelabwehr eines Tanks öffnet: Sie
trifft jeden ununterbrechbaren Trash-Zauber auf den Tank eines Pulls und ist für eine Hilfe, die MP oder Oath kostet,
falsch (C10, wie `TankbusterOnMe`). Eine gemessene Aktion ist ab ihrem zweiten Wirken bekannt.

**Wen eine Vorhersage außer dir nennt** (`DataCenter.BMRTankbusterNames`, A1357, A1701): BossModReborn nennt zu jedem vorhergesagten Treffer die Kennungen
der Getroffenen (Konzept 08, „Wann eine BossModReborn-Vorhersage ihn betrifft“, Absatz „Die ganze Trefferliste“). Ein angekündigter Tankbuster zielt damit auf genau die
Mitglieder, die er nennt, jedes zur Zeit seines eigenen Treffers.
- *Im Kampf:* Du bist Tank, BossModReborn sagt für den anderen Tank einen Tankbuster an, den RSR weder von der Liste noch
  aus der Messung kennt, oder einen, dessen Wirken der Boss auf sich selbst richtet: Er bekommt Intervention, Urflackern, The
  Blackest Night oder Herz des Korunds im selben Fenster, in dem deine eigene Abwehr öffnet, auch wenn vorher ein Raidwide landet. Trifft der
  Tankbuster beide, zuerst deine Abwehr, dann die Hilfe.
- *Heiler mit zwei Tanks:* Die Einzelabwehr geht an den genannten Tank, auch wenn der Boss gerade den anderen angreift. Nennt die Vorhersage beide,
  geht sie an den, dem der Treffer am nächsten ans Leben geht.
- *Köder auf einen Damage Dealer*, den das Modul als Tankbuster führt: Die Hilfe geht an ihn, nicht an den Tank.
- *Belege* (BossModReborn e5bdd0b6d, 18.12.2026): Ein Wirken auf ein Ziel nennt dessen Platz (`SingleTargetCast`), ein geteilter Tankbuster
  jeden Tank (`SharedTankbuster`), ein Köder die Geköderten (`BaitAway`). Die Kennung ist die `EntityId` der Figur in der Objekttabelle (4be471545, 31.12.2026).
- *Optionen:* (0) Nullvariante: nur du selbst; der andere Tank bekommt von dir nichts. (A) Über die Zahl der Tanks schließen, wer gemeint ist: geht an den Tank,
  wenn der Köder einem Damage Dealer gilt, und lässt bei zwei Tanks offen, welcher. (B) Gebaut: die Kennung lesen. Eine Fassung vor 7.5.8.40 nennt nur dich selbst
  (Platz 0); dort gilt für andere allein Marker und Wirken.
- *Abwägung:* Stärke: kein Raten, ab dem ersten Tankbuster. Bedrohung: eine falsche Vorhersage; sie öffnet deine eigene Abwehr genauso.
- *Zeitpunkt:* Steht das Mitglied bis zu seinem Treffer und einen GCD darüber hinaus unter Heiligem Boden oder
  Meteoritenfall, fällt es unter „Spend only the mitigation a measured tankbuster needs“ heraus wie bei einem Wirken.
- *Falsifikation:* (1) *Kein Defekt:* Ein gelisteter oder gemessener Tankbuster auf ihn zählte schon; nicht der erste eines
  ungelisteten und keiner, den eine Hilfsfigur ohne Ziel bringt. (2) *Option falsch:* Ein Köder folgt dem Nächsten, die Nennung wechselt also mit der Lage; die Hilfe
  fällt erst im Fenster vor dem Treffer. (3) *Ausgeliefert, und nichts ändert sich:* ohne Modul oder
  mit „Use BossModReborn's timeline for proactive mitigation“ aus; dort gilt weiter Marker und Wirken. *Messweg:* `DefenseTrace.log`, „names every other tank“ oder „names … other“ in
  der Zeile der Einzelabwehr.

**Wann die Einzelabwehr der Heiler öffnet** (`StateUpdater.HealersTankHelpIsDue`): Ein bekannter Tankbuster zielt auf ein
Mitglied, das Hilfe braucht (`TankbusterHelp.IsTargetToProtect`) – gleich, wie viele Gegner es angreifen. Ein
unbekannter Zauber eines Gegners auf den, den er angreift, zählt nur, wenn dieser zur Gruppe gehört und der Wirkende sein
einziger Angreifer oder ein Boss ist; im Rudel ist so ein Zauber gewöhnlicher Trash, und eine Abwehr dafür fehlt dem
nächsten großen Treffer.
- *Im Kampf:* Boss und ein Add schlagen auf denselben Tank, der Boss wirkt seinen gelisteten Tankbuster. Upstreams
  Bedingung (seit Januar 2024) verlangt irgendein Mitglied mit genau einem Angreifer; hat keines einen, bleiben Göttlicher
  Segen, Wasserschleier und Exaltation aus. Umgekehrt öffnete sie im Rudel bei jedem Trash-Zauber, sobald ein einzelner
  Gegner einen Schadensausteiler angriff, und bei einem Tankbuster auf den Tank eines anderen Allianztrupps.
- *Optionen:* (0) Upstreams Zählung. (A) gebaut: je Zauber und seinem Ziel. (B) jeder Zauber auf den Angegriffenen
  öffnet: verbraucht die Abwehr im Rudel (C10).
- *Falsifikation:* (1) *Kein Defekt:* widerlegt am Code, Boss und Add am selben Tank sind häufig. (2) *Option falsch:* Ein
  noch unbekannter Tankbuster eines Nicht-Bosses im Rudel öffnet nicht; ab dem zweiten Wirken ist er gemessen und zählt.
  (3) *Ausgeliefert, und nichts ändert sich?* Wo BossModReborn den Tankbuster ansagt, war die Abwehr schon offen.
  *Messweg:* ACT, Abwehr des Heilers im letzten GCD vor einem Tankbuster bei mehreren Gegnern am Tank.

**Flagge:** Ein Tankbuster-Marker auf einem Mitglied der Gruppe öffnet die Einzelabwehr (`IsCastingTankVfx`), beim Tank
auch auf dem anderen Tank, nicht nur auf ihm selbst (A328; Upstream `a89f402d0` zählt nur diesen, eine Bedingung aus
der Zeit, als seine Einzelabwehr nur seine eigene Minderung war). Was nur ihn schützt, fragt, ob der Treffer ihn
erreicht (`SingleHitReachesPlayer`, A233), und die Flagge trägt die Hilfe für andere und Reflexion. Ein Marker außerhalb
der Gruppe – auf einem anderen Allianztrupp – öffnet nichts, wie bei den Flächenmarkern (A220). Die Liste entsteht je
Bild im `TargetUpdater`, nicht als Nebenwirkung dieser Antwort (A328): Entstünde sie nur, wenn der Zustand sie abfragt
(so Upstream `e34a801fe`), ließen ein Schadensausteiler, ausgeschaltete Einzelabwehr oder eine vorher greifende
Pull-Regel sie veralten.

**Zielwahl** (zentral, `ActionTargetInfo`):
- Zieltyp `Tankbuster`: unter den Mitgliedern, die die Aktion nehmen kann (Reichweite, eigene Filter, Prüfung des
  Spiels), eines, auf das ein Tankbuster zielt; du zuerst, wie „prioritizing self" sagt.
- Zieltyp „angegriffen", den die Einzel- und die Flächenabwehr für jede freundliche Aktion ohne eigene Zielangabe
  setzen: Steht unter den Kandidaten eines, auf das ein Tankbuster zielt, nur diese; sonst, wen sein eigenes Ziel
  angreift.
- Unter „Spend only the mitigation a measured tankbuster needs" fällt ein Mitglied heraus, das jeden auf es
  gerichteten Tankbuster unter Heiligem Boden oder Meteoritenfall nimmt (sein Vorschlag vom 04.10.2026). Bei einem
  Marker gilt das nicht, er nennt keine Einschlagszeit; eine Vorhersage nennt sie.
- Ebenso hält der Heiler unter „Spend only the mitigation a measured tankbuster needs"
  (`HoldMitigationUnderInvulnerability`) seine Minderung nur zurück, wenn jedes Mitglied, auf das ein Tankbuster gewirkt
  wird, über den Einschlag hinaus darunter steht (`StateUpdater.TankbusterTargetsAllImpervious`). Eine
  BossModReborn-Vorhersage oder ein Tankbuster-Marker hält seine Einzelabwehr offen: Beide nennen keine Einschlagszeit.
  Gezählt werden dieselben Wirkenden wie in der Tankbuster-Flagge, Helfer mit gelistetem Tankbuster eingeschlossen
  (`AreaCasters`, A750). *Im Kampf:* Wirkt der Boss auf den Tank unter Heiligem Boden und zugleich ein Helfer auf den
  zweiten Tank, hielte der Heiler mit der Gegnerliste allein zurück, und der zweite Tank bekäme keine Minderung; wirkt
  nur ein Helfer auf den Geschützten, gäbe er sie umsonst.
- Unter derselben Option fällt ein anderes Mitglied heraus, dessen gemessener Tankbuster keine Hilfe braucht (A373):
  Er nimmt weniger, als ein großer Schild auffängt (The Blackest Night, 25 % laut Wirktext, `LargestStatedBarrierShare`),
  und lässt ihm mit dem, was beim Einschlag steht, mindestens die Schwelle, ab der deine Rotation ihn mit einem
  Einzelheil-GCD heilt („HealthSingleSpell", ab Werk 65 %). Das ist die Größenregel der Flächenabwehr
  (`AreaShareCallsForMitigation`): Minderung, wo sonst Heilung nötig wäre; ein großer Treffer gilt immer als groß.
  - Erkennung (`DataCenter.AimedTankbusterLeaves`, ohne Option und Schwelle): genau ein Tankbuster auf ihm – ein Wirken
    auf ihn, ein Tankbuster-Wirken auf kein anderes Mitglied neben einem Marker auf ihm, sonst neben dem Marker der dort
    gelernte Treffer (Abschnitt „Ein Marker ohne Wirken"). Gerechnet wie im Plan des Tanks: die höchste gemessene
    Summe des Casts unter der Minderung, die bis H_S steht, gegen LP jetzt plus die Barrieren, die bis dahin stehen
    („Die Rechnung", A454).
  - Nichts gesagt, also Hilfe: zwei Tankbuster auf ihm, ein ungemessener, ein Wert, den die laufende Spielversion nicht
    bestätigt hat (Konzept 13, „Stufe 2: Regel 4 für Fläche und Tankbuster“), ein Marker ohne Wirken und ohne gelernten
    Treffer, eine BossModReborn-Vorhersage ohne gemessenes Wirken auf ihn, ein Mitglied, das kein Tank ist (die Tabelle bemisst Treffer auf
    Tanks, A312).
  - Nicht für dich selbst – dein Plan entscheidet für dich –, nicht in der Einzelabwehr, die du befiehlst, und nicht
    in Heilpfad und Flächenabwehr (Aurora und Herz des Korunds heilen dort).
  - Gilt für jede Hilfe dieser Zieltypen: die Einzelabwehr der Heiler und die Hilfe der Tanks für andere.
- Was in der Einzelabwehr auf kein Mitglied zielt und über dich hinaus wirkt – Reflexion, die Gruppenminderung der
  Weisen, Samba, Troubadour, Taktiker –, unterbleibt, wenn der Treffer dich nicht erreicht, mindestens ein Tankbuster
  auf ein Mitglied zielt, jedes solche Mitglied nichts braucht (Unverwundbarkeit oder kleiner gemessener Treffer) und
  BossModReborn im Minderungsfenster keinen Tankbuster ansagt, dessen Ziel offen bleibt (`DataCenter.BMRTankbusterLeavesTargetOpen`).
  Nennt die Ansage ihre Ziele, zählt jedes genannte Mitglied wie ein vom Wirken getroffenes: Braucht keines etwas,
  bleibt Reflexion für den nächsten Treffer liegen (`TankbusterHelp.OnlyForMembersNeedingNothing`, Ablehnung
  „NoTankbusterHereNeedsIt", A374, A1796). Dieselbe Entscheidung wie für die Hilfe auf ein Ziel, an einer Stelle
  (`TankbusterHelp`), damit Zielwahl und Aktionsprüfung nicht auseinanderlaufen.
- Ein so herausgefallenes Mitglied kommt in der Einzelabwehr nicht über den Ersatz „wen sein Ziel angreift" zurück
  (A373). Eine BossModReborn-Vorhersage, die offen lässt, wen sie trifft, hält die Einzelabwehr des Heilers neben einem gedeckten Tankbuster offen,
  und über diesen Ersatz ginge die Hilfe dann doch an den Tank, den der Boss angreift –
  Wasserschleier auf einen Tank unter Heiligem Boden. In seinen Protokollen trugen 96 von 118 Entscheidungen der
  Einzelabwehr mit Tankbuster-Quelle auch eine solche Vorhersage (gemessen 26.10.2026). Heilpfad, Flächenabwehr und die
  befohlene Einzelabwehr behalten den Ersatz.
- Zielt ein Tankbuster auf mehrere (ein doppelter Tankbuster auf beide Tanks), geht die Hilfe an den, dem der Treffer am
  nächsten ans Leben geht (`LeastProtected`, A1314): das kleinste Verhältnis aus dem, was er hat – LP und Barriere, die bis
  zum Einschlag steht –, zu dem, was ihn erreicht – die gemessene ungeminderte Höhe mal seine Minderungen und die auf dem
  Gegner, wie in der Rechnung des Plans („Die Rechnung“; `DataCenter.TankbusterReserve`). Eine ungemessene Höhe zählt für
  alle gleich als ein Treffer über die ganzen maximalen LP, weil ein angekündigter Tankbuster ohne Messung als möglicherweise
  tödlich gilt. *Beispiel:* Beide Tanks stehen voll, der eine unter Verdammnis (−40 %), der andere unter Schutzwall und
  Intervention (zusammen −28 %): Der erste hält das 1,67-Fache seiner LP aus, der zweite das 1,39-Fache; die Hilfe geht an
  den zweiten. Nach der Zahl der Wirkungen ginge sie an den ersten. Steht der erste nur noch bei 70 % LP (1,17), geht sie
  an ihn. Nach der Gesundheit allein ginge alle Hilfe an denselben: Im Protokoll vom 25.10.2026 setzte ein
  Weißmagier Göttlichen Segen und Wasserschleier auf einen Tank, dessen Treffer die Barriere ganz nahm, während der
  andere 74 % seiner LP nahm. Du selbst bleibst zuerst. Die Streckung des Heilers fragt das gewählte Ziel (Konzept 08,
  „Die Abwehrsperren: allgemeine Schranke, Sonderregeln je Job“, A440): Nach dem Segen auf den einen geht Wasserschleier
  auf den anderen, statt bis zum Ende des Segens zu warten.

**Entscheidung** (Stufe „Tanks", `CustomRotation.HelpTankbusterTarget`): in der Einzelabwehr, nie auf dich – deine
eigene Abwehr und ihre Optionen decken dich –, je Tank unter seiner Option:

| Tank | Hilfe | Option | ab Werk | Reihenfolge und Triage |
|---|---|---|---|---|
| PLD | Intervention, ohne die Haltungsbedingung der Aktion | „Use Intervention on another party member a tankbuster is aimed at" | an | nach der eigenen Abwehr |
| WAR | Urflackern | „Use Nascent Flash on another party member a tankbuster is aimed at" | an | nach der eigenen Abwehr und Urimpuls; „Keep Bloodwhetting for yourself when you need it" mit Triage; „Only use Nascent Flash if Tank Stance is off" gilt |
| DRK | The Blackest Night | „Use The Blackest Night on another party member a tankbuster is aimed at" | an | nach der eigenen Abwehr und der Barriere für sich („When to use The Blackest Night on yourself") |
| DRK | Oblation, nur mit beiden Ladungen | „Use Oblation on another party member a tankbuster is aimed at" | an | nach The Blackest Night |
| GNB | Herz des Korunds, darunter Heart of Stone; Aurora im Heilpfad | „How to use Heart Of Stone/Heart Of Corundum", „How to use Aurora": „Full target usage" | gewählt | Herz: du zuerst; Aurora nach der Heilzielwahl |

„Nach der eigenen Abwehr" kostet keine Zeit, wenn der Tankbuster nur den anderen trifft: Was nur dich schützt, lehnt
die Einzelabwehr dann ab (A233), und die Hilfe fällt im selben Durchlauf; vor ihr kann nur Reflexion gehen. Trifft er
beide, kommt deine eigene Abwehr zuerst – Rangstufe 1, das Überleben des Tanks. Gegen den eigenen gemessenen Bedarf
entscheidet die Triage K2–K4 (Abschnitt „Andere Pfade, die dem Plan ein Glied nehmen").

**Wem der Paladin hilft (A1636):** jedem Ziel eines Tankbusters, wie die drei anderen Tanks. Trägt ein Schadensausteiler den Marker oder wirkt der Boss nach dem Tod eines
Tanks auf ihn, nimmt Intervention ihm 19 % in 4 s, mit Schutzwall oder Guardian am Paladin rund 27 %; die Beschränkung auf den Co-Tank ließe ihn ohne. Tragen beide
einen, geht sie an den, dem der Treffer am nächsten ans Leben geht. *Preis:* 50 Oath, nach der eigenen Abwehr.

**Oblation dahinter (A1636):** The Blackest Night geht zuerst, sie ist größer und kommt beim Bruch zurück. Fehlen ihr die MP oder klingt sie ab, stünde das Ziel ohne
Hilfe da; Oblation nimmt ihm 10 % für 10 s. Steht die Barriere schon und braucht der gemessene Treffer nichts mehr, fällt das Ziel heraus, und Oblation bleibt; ohne Messung
kommen beide. *Preis:* ein Einschub; nur mit beiden Ladungen, die zweite bleibt dem Dunkelritter, und eine volle Ladung klingt sonst nicht ab.

**Intervention nach ihren Schwellen (A1636):** „Health threshold for Intervention …“ und „… to attempt to save someone“ wählen, wer am stärksten gefährdet ist
(Konzept 07, „Verbündete ohne eigenen Zieltyp“), und dieselbe Triage gilt: Braucht der Paladin Oath selbst – er ist kritisch, ein Pull steht auf ihm, ein
Tankbuster auf ihn kommt vor der nächsten Bereitschaft – und reicht sie nicht für beides, geht Intervention nur an ein Mitglied, das ihn in der Triage schlägt.
- *Im Kampf:* Zwölf Gegner auf dem Paladin, 50 Oath, der Co-Tank mit Haltung bei 58 %. Ohne die Triage ginge Oath an ihn, und Heiliges Schiltron fehlte gegen zwölf Gegner.
- *Grenze:* Wie lange 50 Oath zum Nachwachsen brauchen, liest die Regel nicht; vorausgesehen wird ein Tankbuster nur bis zur Abklingzeit von Intervention (10 s).

Der eigene Bedarf steht für alle vier an einer Stelle (`CustomRotation.NeedsHelpHimself`).

**Warum so:**
- Seine Spielweise: Sicherheit der Gruppe vor Schaden, gewichtet mit der Wahrscheinlichkeit. Ein Marker oder ein
  bekannter Tankbuster ist angekündigt. Der Preis ist eine kurze Abklingzeit (Urflackern, Herz des Korunds), 50 Oath
  oder 3000 MP, die The Blackest Night beim Bruch als Dark Arts zurückgibt.
- Referenz, The Balance (abgerufen 18.10.2026; Krieger 02.10.2026): Krieger „Nascent Flash goes on a friend. Most often
  on the co-tank"; Dunkelritter Makros für The Blackest Night auf den Co-Tank (`<2>`) und „facing down a tankbuster in
  a high-end raid or trial, it's almost impossible for it not to break"; Paladin Co-Tank-Makros für Intervention. Der
  Basic Guide der Revolverklinge nennt keinen Einsatz am Co-Tank; Herz des Korunds auf Tankbuster-Ziele ist die
  Upstream-Einstellung.
- Universell zuerst: Erkennung und Zielwahl gelten für jede Rolle; Heiler und Tanks lesen dieselbe. Die Optionen
  stehen je Tank, weil jede Hilfe einen anderen Preis hat; Paladin und Revolverklinge hatten ihre schon.
- Ein Wirken von zwei GCDs oder mehr zählt im Fenster der Wirk-Erkennung, nicht ab Wirkbeginn: Die Hilfen wirken 7 bis 8 s (Wirktexte,
  Tabelle „Die Abwehr der vier Tanks"), ein längeres Wirken überdauerte sie, wenn sie bei seinem Beginn fielen. Im
  Fenster liegt der Druck vor dem Snapshot, und es ist dasselbe, in dem das Wirken die Einzelabwehr öffnet.
- Voreinstellung an, auch die Paladin-Option (A328): der im Kampf sinnvollere Wert (seine Vorgabe, 29.09.2026),
  weil ohne die Regel keine dieser Hilfen gezielt das Ziel des Tankbusters erreicht.

**Ausgeschlossen:**
- Die Lesart „Wirken auf sein Ziel" als Erkennung (C10; „Erkennung" in diesem Abschnitt).
- Die Plätze 1 bis 7 der BossModReborn-Maske einzelnen Mitgliedern zuzuordnen: Ein Mitglied behält seinen Platz, bis es geht, die Folge hängt also davon ab, was vor
  dem Start von RSR geschah. Die Trefferliste nennt die Kennung („Wen eine Vorhersage außer dir nennt“).
- Cover: übernimmt den Treffer, der Paladin nähme den Tankbuster selbst; bleibt Notfall unter seiner Schwelle.
- Oblation *statt* The Blackest Night oder mit der letzten Ladung für das Ziel eines Tankbusters: Die Barriere ist die größere Hilfe und
  refinanziert sich, die letzte Ladung ist seine eigene. In der Flächenabwehr geht Oblation auf andere nach `OblationLanternRatio` (Konzept 10, „Betroffene“).
- Die Linie der Unverwundbarkeit („Use invulnerability below this HP") als Maß, ob ein gemessener Tankbuster
  Hilfe braucht: Sie ließe fast jeden ohne – ein Treffer von 40 % lässt einen vollen Tank bei 60 %. Dieselbe Linie ist
  für die Flächenabwehr aus diesem Grund verworfen („a rule that cannot fire in its own domain", `DataCenter`). Für die
  eigene Abwehr des Tanks gilt sie weiter: Dort geht es um das geringste Mittel, mit dem er überlebt, und hinter der
  Linie steht seine Unverwundbarkeit; Hilfe von anderen ersetzt Heilung.
- Reflexion zurückzuhalten, solange die Ansage von BossModReborn ihr Ziel offen lässt (nur die Zeitleiste, oder eine Fassung
  vor 7.5.8.40, die außer dem Spieler niemanden nennt): Die Ansage kann einen zweiten Treffer auf den anderen Tank meinen
  (Grund der Entscheidung aus A261), und anders als die Hilfe auf ein Ziel mindert Reflexion auch diesen. Dann geht sie
  weiter, auch wenn der sichtbare Tankbuster nur ein Mitglied trifft, das nichts braucht.

**Lagen:**
- *Zwei RSR-Tanks:* Der Getroffene schützt sich, der andere hilft ihm.
- *Zwei Spieler desselben Jobs (zwei Revolverklingen, zwei Weißmagier):* Trägt das Ziel den Status der Hilfe schon,
  gleich von wem, bleibt die zweite für den nächsten Treffer liegen, denn das Spiel ersetzt den stehenden Status durch
  den neuen: Der zweite Spieler gewinnt nur die schon abgelaufenen Sekunden und gibt dafür seine Abklingzeit aus. Gemessen in
  43 Mitschnitten: Divine Benison ersetzte 20-mal den eines anderen Weißmagiers mit bis zu 15 s Rest,
  Taurochole einmal; nebeneinander standen sie nie. Die Prüfung (`TargetStatusProvide` mit `StatusFromSelf = false`)
  gilt für Intervention, The Blackest Night, Herz des Steins und des Korunds, Divine Benison, Aquaveil, Exaltation, Haima und Krasis.
  Für alle außer Divine Benison ist das Ersetzen nicht gemessen, sondern [Schätzung: wie bei Divine Benison, Taurochole und
  Reflexion]; stapelten sie, fehlte eine zweite Minderung auf einem schon geschützten Ziel.
  Ausgenommen: Nascent Flash – zwei Nascent Glint standen in sechs von sechs Fällen nebeneinander, die zweite Hilfe
  ist also ein Gewinn –, und Taurochole, Celestial Intersection und Protraction, weil sie zugleich heilen und die
  Heilung auch unter stehendem Status ankommt (A1797).
- *Tankbuster auf beide:* Jeder Tank zuerst auf sich: die Revolverklinge über „prioritizing self", der Krieger behält
  Urimpuls nach der Triage, der Dunkelritter folgt erst seiner Einstellung für sich, der Paladin gibt Intervention erst
  nach Holy Sheltron und seinen großen Minderungen.
- *Allein, Vierer-Instanz, Allianzraid:* kein anderer Tank in der Gruppe. Hilfe nur, wenn ein Tankbuster ein anderes
  Mitglied trifft (Tank tot, Marker auf einem anderen).
- *Stufensynchron:* jede Hilfe erst ab ihrer Stufe (`EnoughLevel`), Herz des Korunds darunter als Heart of Stone.
- *BossModReborn ohne Modul:* unverändert, Marker und Wirken tragen.
- *Tankbuster ohne Marker, auf den Wirker selbst gewirkt oder nie gemessen:* nicht erkannt, keine Hilfe; eine
  gemessene Aktion, die auf das Mitglied gewirkt wird, ab ihrem zweiten Wirken.
- *Kleiner Tankbuster beim ersten Auftreten:* Hilfe; die Messung entsteht erst mit dem Treffer. So lag der
  Fall aus seinem Protokoll vom 25.10.2026: Doppeleinschlag war vor der Entscheidung nie gemessen und wurde mit dem
  Treffer gespeichert (20 % ungemindert), samt dem Treffer nach dem Marker. Beim nächsten Mal trägt beides.
- *Ein Tankbuster aus mehreren Treffern:* Die Tabelle legt die Summe ab, die ein Tank aus einem Cast nimmt, samt
  Folgetreffern unter anderen Ids und von Helfern (Konzept 13, „Ein Tankbuster ist der Cast samt seiner Treffer“);
  die Rückhaltung rechnet diese Summe wie der Plan des Tanks. Solche Tankbuster gibt es in Criterion (Lead Hook) und
  P12S (Crush Helm). Grenze: Zerfällt die Serie in Einzeltreffer, weil ein Folgetreffer außerhalb ihres Fensters
  landet, rechnet die Rückhaltung zu klein, und die Hilfe bleibt aus, wo sie gebraucht wäre.

**Messmittel:** `DefenseTrace.log` schreibt „single defence -> Intervention … on <Mitglied>" (Urflackern, The Blackest
Night, Herz des Korunds; das Ziel, wenn es nicht der Spieler ist, A335) mit den Quellen der Abwehr – Marker auf wem,
Wirken auf wen – und danach die „used"-Zeile; eine Hilfe, die für einen gemessenen kleinen Tankbuster ausbleibt, einmal
je Treffer „tankbuster help held: … takes …% of max HP and leaves …%", eine zurückgehaltene Reflexion als Ablehnung
„NoTankbusterHereNeedsIt" in der nächsten Zeile der Einzelabwehr. Die Entscheidung fällt aus Marker und Wirken;
wo sie die Tabelle liest, steuert die Tabelle nach – jeder höhere Treffer hebt ihren Wert, und die nächste Hilfe geht
wieder.

**Prüfgrad:** statisch, Prüfskripte, Compile über die CI; im Spiel nicht beobachtet.

## Tankwechsel nach einem Tankbuster: Geteiltes Leid auf den anderen Tank

**Sachstand (A255–A257):** Option „Shirk the co-tank after a tankbuster that leaves you in danger", ab Werk an.
Erkennung in `TankSwapWatch`, Entscheidung in `CustomRotation.TankSwapAbility`, für alle Tanks an einer Stelle (Stufe
Tanks; Geteiltes Leid ist eine Rollenaktion, für keinen Tank-Job gilt etwas anderes). Geteiltes Leid geht auf den
anderen Tank, wenn alles zutrifft:

1. **Ein Tankbuster hat dich getroffen.** Tankbuster heißt: die Aktion steht in der Tankbuster-Liste, oder ein
   Tankbuster-Marker stand auf dir, der nicht auf der gelernten Liste der Marker ohne Treffer steht. Gemessen werden
   der Schadensanteil an deinen maximalen LP und die Status, die genau dieser Treffer auf dich legt (Effektsatz).
2. **Ein zweiter Treffer wäre tödlich.** Entweder trägst du noch eine Verwundbarkeit, die der Tankbuster gelegt hat
   (`VulnerabilityUp`, `PhysicalVulnerabilityUp`, `MagicVulnerabilityUp` – erkannt an den Bezeichnern, die der
   Generator aus dem englischen Statusblatt bildet, also unabhängig von der Client-Sprache). Eine Resistenzsenkung
   („Fire Resistance Down II“, „Blunt Resistance Down“ und ihresgleichen im Statusblatt) macht denselben zweiten Treffer
   ebenso härter und zählt, sobald ein Tankbuster sie in diesem Gebiet auf einen Tank gelegt hat (A1379; „Die
   Resistenzsenkung als Wechselzeichen“). Oder LP und Schild zusammen liegen nicht über dem
   härtesten Anteil, der für diese Aktion in diesem Kampf auf dir gemessen wurde, oder der Vorhersage der
   Tankbuster-Tabelle für dich unter der jetzt stehenden Minderung, je nachdem, was höher ist (Konzept 13, „Die
   Tankbuster-Tabelle"; „eine Wiederholung bringt dich um").
   Das zweite Kriterium erlischt von selbst, sobald du über diese Linie geheilt bist („Eine Linie, die Heilung erreicht“).
3. **Deine Unverwundbarkeit ist nicht verfügbar.** Verfügbar heißt hier: aktiviert, erlernt, abgeklungen, mit
   einer Schwelle über 0 (`HealthForDyingTanks`) und vor einem tödlichen Tankbuster erlaubt
   („Use the invulnerability before a tankbuster nothing less survives“); ohne diese Erlaubnis zöge RSR sie erst unter der
   Schwelle, also nach dem Treffer, der tötet, und der Wechsel geht. Unter einer laufenden Unverwundbarkeit, Living Dead oder Walking
   Dead geschieht nichts.
4. **Der andere Tank behält den Gegner danach.** Das ist gemessen, nicht angenommen; siehe Mechanik.
5. **Der andere Tank ist nicht selbst in Gefahr** (sein Hinweis). Er trägt keine Verwundbarkeit, und seine LP mit
   Schild liegen über dem, was dieser Tankbuster ihn erwartbar kostet: dem härtesten gemessenen Anteil oder der
   Vorhersage der Tankbuster-Tabelle unter seiner jetzt stehenden Minderung, gerechnet auf seine maximalen LP. Ob
   *seine* Unverwundbarkeit bereit ist, kann RSR nicht lesen: Die Abklingzeiten anderer Spieler liegen nicht vor.
   Gemessen wird deshalb, ob ein Treffer ihn umbrächte, nicht, ob er sich retten könnte. Hat er dir den Gegner mit
   Geteiltem Leid gegeben, weil er in Gefahr ist, zeigt genau diese Messung das, und du gibst ihn nicht zurück.
   Seine Geste selbst schreibt das Protokoll nur mit („… shirked to you").

**Erst abgeben, wenn die Heilung es nicht mehr richtet (A1616).** Nach jedem größeren Tankbuster liegt der Tank kurz unter der
Linie; der nächste kommt meist erst, wenn die Heiler ihn wieder gefüllt haben. Kündigt BossModReborn den nächsten
Tankbuster an, gilt deshalb auf deiner Seite dieselbe Zeit wie auf der anderen („Womit B rechnet“):
- *Wegen der LP* geht Geteiltes Leid zwei GCDs vor dem Wirkbeginn, wenn du dann noch unter der Linie stehst.
- *Wegen einer Verwundbarkeit* geht es sofort, aber nur, wenn sie beim angekündigten Tankbuster noch steht.
- *Ohne Ankündigung* geht es gleich nach dem Treffer: Wann die Wiederholung kommt, weiß RSR dann nicht, und
  „danach kritische Gesundheit“ ist das Kriterium seines Vorschlags.
- *Im Kampf:* Ein Boss trifft dich auf 40 %, der nächste Tankbuster kommt in 25 s. Nach zwei Heilungen stehst du voll; der Boss
  bleibt, wo er ist, und Geteiltes Leid bleibt bereit. Heilt niemand, geht er rechtzeitig weg.
- *Preis:* Kommt der Tankbuster vor der Ansage, bliebst du dafür stehen. Ohne Ansage wechselt der Boss einmal zu oft.
- *Falsifikation:* *Kein Defekt?* Die Linie ist direkt nach dem Treffer fast immer erfüllt; ein Co-Tank mit Haltung bekäme
  den Boss nach jedem großen Tankbuster. *Option falsch?* Zwei GCDs reichen: Geteiltes Leid ist sofort wirksam, und das Ziel
  steht erst ab dem Wirkbeginn fest. *Ausgeliefert, und nichts ändert sich?* ohne Modul von BossModReborn.

**Die Resistenzsenkung als Wechselzeichen** (A1379): Manche Bosse legen mit dem Tankbuster statt einer Verwundbarkeit eine
Resistenzsenkung. Belegt ist das an den Modulen von BossModReborn (e12406745, 16.12.2026, Werkzeugquelle): In den Modulen
zu Susano (Extreme) und zu Twintania (UCOB) legt der Boss selbst „Slashing Resistance Down II“ auf den Spieler, und im
Modul DMU steht zu „Lightning Resistance Down II“, dass der Status auch am Tankbuster hängt.
- *Im Kampf:* Der zweite Tankbuster trifft denselben Tank mit gesenkter Resistenz. Ohne diese Regel bliebe Geteiltes Leid
  aus, und der Co-Tank mit derselben Senkung gälte als sicherer Empfänger.
- *Regel:* Legt ein Treffer, der als Tankbuster gilt, eine Resistenzsenkung auf einen Tank, zählt dieser Status bis zum
  Gebietswechsel wie eine Verwundbarkeit: für deine Gefahr, für das Zurückholen, für die Eignung des Empfängers und für
  das Abnehmen vom Co-Tank.
- *Tankbuster-Tabelle:* Ein Treffer unter einem solchen Status wird wie einer unter Verwundbarkeit getrennt abgelegt und
  gelesen; sonst stünde der verstärkte Anteil als gewöhnlicher in der Tabelle, und der Plan gäbe zu viel aus.
- *Warum nicht jede Resistenzsenkung:* In 27 Mitschnitten legten Flächen gewöhnlicher Gegner sie auf Tanks und andere
  (Räuberklauen, Drachenfall, Jagdmond, Schweifknall). Für den nächsten Tankbuster sagt sie dort nichts, und ein Wechsel
  wäre grundlos.
- *Preis:* Senkt der Status eine andere Art, als der nächste Tankbuster hat, wechselt RSR einmal zu oft. Beim ersten
  Tankbuster eines Gebiets gilt der Status ab seiner Landung, also rechtzeitig vor dem zweiten.
- *Falsifikation:* *Kein Defekt?* Widerlegt durch die genannten Module. *Option falsch?* Die Bindung an den Tankbuster hält
  die Senkungen durch gewöhnliche Gegner heraus. *Ausgeliefert, und nichts ändert sich?* In Inhalten mit einem Tank; und
  wo der Treffer weder in der Liste steht noch einen Marker trug.

**Eine Linie, die Heilung erreicht (A1615).** Nimmt ein Tankbuster ohne stehende Minderung mehr als die vollen LP, ist
seine Vorhersage als Linie unerreichbar: Du bliebst bis zum Kampfende „in Gefahr“, holtest den Gegner nie zurück und
nähmst ihn keinem sterbenden Co-Tank ab, und ein voller Co-Tank gälte als ungeeignet. Gerade für diese Treffer ist der
Wechsel da.
- *Regel:* Als Linie zählt nur ein Anteil unter den vollen LP. Liegt die Vorhersage darüber, zählt der Anteil, mit dem der
  Treffer in diesem Kampf ankam, also unter der Abwehr, mit der er genommen wurde. Liegt auch der darüber oder kam nichts an
  (eine Unverwundbarkeit nahm ihn), zählt die Sterbe-Schwelle `HealthForDyingTanks`; sie ist zugleich die Untergrenze.
- *Für das Abgeben zählt mehr:* Überstand dich der Treffer nur durch eine Unverwundbarkeit oder einen Schild, ist seine
  Wiederholung bei jeden LP tödlich. Dann geht Geteiltes Leid auch bei vollen LP, solange die Unverwundbarkeit nicht
  bereit ist (Bedingung 3). Das Zurückholen und die Rettung des Co-Tanks hält diese Lage nicht auf: Auf die Unverwundbarkeit
  wartet das Zurückholen ohnehin.
- *Im Kampf:* Ein Tankbuster nähme 120 %, mit großer Minderung kamen 65 % an. Du stehst bei 35 % und gibst ab. Bei 70 %
  bist du außer Gefahr; hat der Co-Tank seinen Treffer genommen, kommt der Gegner zurück.
- *Preis:* Knapp unter den vollen LP liegt die Linie knapp unter voll, knapp darüber beim angekommenen Anteil. Der Sprung
  trennt genau das Erreichbare vom Unerreichbaren. Hat der Co-Tank keine Abwehr mehr, tötet ihn ein solcher Treffer auch
  bei vollen LP; seine Abklingzeiten liest RSR nicht.
- *Verworfen:* nur der angekommene Anteil (vor der ersten schwachen Abwehr zu niedrig); volle LP als Linie (Auto-Angriffe
  halten einen Tank unter 100 %).

**Eine Verwundbarkeit bleibt bekannt, solange sie steht.** Trifft dich danach ein Tankbuster ohne Status, trägst du die
erste weiter. RSR führt deshalb jede, die ein Tankbuster in diesem Kampf auf dich legte, nicht nur die des letzten.
Preis: Legt eine verfehlte Mechanik später denselben Status, zählt er mit.

**Zurückholen (seine Vorgabe und Präzisierungen):** Hat dein Geteiltes Leid den Gegner bewegt, provoziert RSR ihn
zurück, sobald
- der Tank, der ihn jetzt hält, den nächsten Tankbuster dieses Gegners genommen hat,
- die Verwundbarkeit abgelaufen ist und LP mit Schild über dem liegen, was eine Wiederholung erwartbar kostet
  (wie in Bedingung 2), und
- deine Unverwundbarkeit wieder bereit ist – sein „am besten“ ist ein Vorzug, keine Bedingung: Darauf wartet RSR nur,
  solange der Co-Tank den nächsten Tankbuster nicht mit Verwundbarkeit nähme. Trägt er eine und du keine, geht der Gegner
  sofort zurück (A1612); kündigt BossModReborn den nächsten Tankbuster an, zählt sie nur, wenn sie dann noch steht.
  Wo RSR sie gar nicht einsetzen würde (auf dieser Stufe nicht erlernt, abgeschaltet, Schwelle 0), wartet es nie darauf.

Zwei Lagen halten es an (A1615):
- *Der Co-Tank ist unverwundbar:* Seine Unverwundbarkeit nimmt den nächsten Treffer; zurückgeholt verfiele sie.
- *Die Serie läuft noch:* Schlägt der Tankbuster mehrmals ein, trifft jeder weitere Einschlag, wen der Gegner dann
  anvisiert („Mechanik“). RSR wartet die gemessene Dauer der Serie ab (`TankbusterTable.SeriesSpan`), sonst nähmst du den
  Rest seines Tankbusters.

Ist deine Haltung aus, geht sie vor der Herausforderung an, wie bei jeder automatischen Herausforderung.

*Nur eine Herausforderung an den abgegebenen Gegner selbst beendet den Wechsel vorzeitig* (A1672): Holst du ihn vor dem Tankbuster des
Co-Tanks zurück, ist das deine Wahl. Geht sie an einen anderen – ein neuer Gegner schlägt einen Heiler, und RSR provoziert ihn –, läuft
der Wechsel weiter; sonst käme der Boss nie von selbst zurück, und der Co-Tank nähme jeden weiteren Tankbuster.

Warum erst nach seinem Tankbuster: Ein Wechsel folgt dem Takt der Tankbuster. Früher zurückgeholt, nähmst du den
nächsten selbst, und die Abklingzeiten, die der Co-Tank dafür bereithält, blieben ungenutzt; der Gegner drehte
einmal mehr als nötig. Legt der Tankbuster eine Verwundbarkeit, wechseln sich die Treffer damit im Takt ab: Du nimmst den
ersten, der Co-Tank den zweiten, und mit seiner Verwundbarkeit kommt der Gegner zu dir zurück, sobald deine abgelaufen
ist.
- *Warum nicht auf die Unverwundbarkeit warten:* Bei 240 bis 420 s Abklingzeit nähme der Co-Tank inzwischen mehrere
  Tankbuster, ohne Modul und ohne seine Geste jeden mit der Verwundbarkeit des vorigen. Du stehst sicher; der sichere Tank
  nimmt den nächsten.
- *Warum doch warten, wenn er keine trägt:* Dann ist keiner von beiden in Gefahr, und mit bereiter Unverwundbarkeit ist
  der Gegner bei dir am sichersten.
- *Niedrige LP des Co-Tanks* nach seinem Treffer lösen das Zurückholen nicht aus: Die Heiler füllen sie, und für den Rest
  gelten B und die Rettung (Abschnitt „Die andere Seite: den Gegner einem Co-Tank in Gefahr abnehmen“).

Kommt lange kein Tankbuster,
behält er den Gegner. Das ist ungefährlich, denn er ist ein Tank, und fällt er unter die Sterbe-Schwelle, nimmt die
automatische Herausforderung ihm den Gegner ab (Option „Take the enemy from a co-tank in danger", ab Werk an), sofern
du nicht selbst in Gefahr bist; mit der Option aus behält er ihn bis nach dem nächsten Tankbuster. Trifft sein Tankbuster, solange dein Debuff noch läuft, wartet das
Zurückholen auf deine übrigen Bedingungen.

**Springt der Gegner vorher zurück** – dein Schaden und deine Haltung bringen dich wieder über den Co-Tank –, war der Abstand
zu klein. Der nächste Wechsel in diesem Kampf verlangt deshalb mehr als das Verhältnis, das nicht hielt, wie nach einem
Geteilten Leid, das den Gegner gar nicht bewegte. Das zählt nicht, wenn der Co-Tank ihn dir mit seinem Geteilten Leid gibt,
wenn du ihn selbst mit Herausforderung holst oder solange er wirkt: Dann zeigt sein Ziel das des Wirkens, nicht seine Feindseligkeit.

**Stirbt einer von beiden,** ist der Wechsel vorbei. Nach deiner Wiederbelebung holt RSR den Gegner nicht zurück: Du trägst die
Schwäche nach dem Tod, der Co-Tank steht. Stirbt der Co-Tank, sucht sich der Gegner ein Ziel, und die Regel für Gegner an
einem Nicht-Tank nimmt ihn („Automatische Herausforderung“ unter „Wechselwirkungen und Lagen“).

Greift der Gegner dich schon wieder an, ist nichts zurückzuholen. Zurückgeholt wird nach jedem Wechsel, bei dem
dein Geteiltes Leid ausgeführt wurde und der Gegner danach den Empfänger angreift – auch wenn der Co-Tank vorher
provoziert hatte. Hat er ihn ohne dein Geteiltes Leid übernommen, holt RSR ihn nicht zurück: Das war ein geplanter
Wechsel.

**Kein Zurückholen, solange du in Gefahr bist:** Die automatische Herausforderung nimmt einem Co-Tank den Gegner ab, der
unter `HealthForDyingTanks` fällt (`ObjectHelper.CanProvoke`, Option „Take the enemy from a co-tank in danger"). Solange
du selbst nach einem Tankbuster in Gefahr bist, tut sie das nicht. Ohne diese Sperre holte sie dir den Gegner zurück,
während dein Debuff noch läuft – genau das, was seine Vorgabe ausschließt. Die Sperre gilt auch mit
„Shirk the co-tank after a tankbuster that leaves you in danger" aus, weil sie eine bestehende Regel an seine Vorgabe
bindet.

**Die Zielwahl:** unter den anderen Tanks der Gruppe die, die lebend, anvisierbar, in Reichweite sind, selbst keine
Verwundbarkeit tragen und den Gegner nach der Übertragung behalten würden. Davon der, den die wenigsten Gegner
angreifen, bei Gleichstand der mit den meisten LP. „Am wenigsten Aggro" lese ich als „am wenigsten belastet" (meine
Ableitung, nicht seine Regel): Wörtlich – die geringste Feindseligkeit auf diesem Gegner – wäre es genau der Tank, bei
dem Geteiltes Leid am wenigsten bewirkt. Bedingung 5 gilt je Kandidat: Ein Tank, dessen LP samt Schild eine Wiederholung
des Treffers nicht überstünden, scheidet aus (Spur „… would not survive a repeat either“). Das zählt bei drei und mehr
Tanks in einer Gruppe; in Achter-Inhalten gibt es genau einen anderen.

**Woher die Regel kommt: sein Vorschlag (04.10.2026), als Option geprüft:**
„bei inhalten mit mehr als einem tank (also keine instanzen mit wall to wall), wenn gerade ein tankbuster auf dich
erfolgt ist und du danach kritische gesundheit hat, bzw. einen debuff, der einen zweiten tankbuster auf dich tödlich
enden läßt (also auch solche spezialeffekte wie holmgang, totenerweckung etc. auf cooldown sind), dann geteiltes leid
auf den tank casten, welcher am wenigsten aggro hat bzw. die höchste gesundheit."

**Seine Angaben dazu (04.10.2026):**
- *Präzisierung:* „wenn unverwundbarkeit bereit ist, dann braucht aggro nicht gewechselt werden."
- *Hinweis:* „es kann ja umgekehrt sein, dass der andere tank sterben könnte, weil seine unverwundbarkeit nicht bereit ist, und er ebenfalls geteiltes leid auf mich gewirkt hat."
- *Vorgabe:* „weiterhin sollte erst dann mit provozieren wieder aggro aufgebaut werden, wenn debuff und kritischer zustand abgelaufen sind."
- *Präzisierung dazu:* „am besten, wenn auch unverwundbarkeit wieder bereitsteht."
- *Präzisierung (als Frage gestellt, geprüft und übernommen):*
  „müsste das zurückprovozieren nicht erst dann erfolgen, wenn auch der andere tank einen tankbuster bekommen hat?"
- *Hinweis (17.10.2026):* „der andere tank kann ebenfalls aggro abgeben und auf mich übertragen." Mechanik belegt
  (Abschnitt „Mechanik", Geteiltes Leid): Sein Geteiltes Leid gibt dir 25 % seiner Feindseligkeit und bewegt den Gegner
  nur, wenn du schon über der Hälfte seiner liegst. Auf deiner Seite gilt: kein Zurückgeben an einen Tank in Gefahr,
  seine Geste steht nur im Protokoll; auf der anderen Seite ist sie Auslöser D (Abschnitt
  „Die andere Seite: den Gegner einem Co-Tank in Gefahr abnehmen“).
- *Hinweis (17.10.2026):*
  „aktives agieren des anderen tanks wäre eigentlich ein hinweis darauf, dass er den tankbuster nicht nehmen will, weil
  z.b. sein invul noch nicht wieder da ist." Seine Geste ist damit das Zeichen für einen gewollten Wechsel; sie ist
  Auslöser D der anderen Seite.
- *Frage (17.10.2026), geprüft:*
  „ist es bei beginnendem wirken eines tankbusters nicht bereits zu spät, das ziel zu wechseln?" Ja, für das gezielte
  Wirken und den Marker (Abschnitt „Mechanik", „Wann eine Herausforderung den Treffer noch umlenkt"). Seine Angabe vom
  15.08.2026 (Archiv, B2b) stützt das für das gezielte Wirken und den Marker.
- *Frage (17.10.2026):* „wer sagt, dass meine haltung aus ist?" Niemand. Die Regel liest die Haltung (`HasTankStance`),
  statt sie anzunehmen.

### Die andere Seite: den Gegner einem Co-Tank in Gefahr abnehmen

**Sachstand:** Option **„Take the enemy from a co-tank in danger"**, ab Werk an als der im Kampf sinnvollere Wert (seine
Vorgabe, 29.09.2026): die Auslöser B, C und D unten (seine Entscheidung vom 17.10.2026,
„die kombination im loop genau prüfen und umsetzen", A321); Variante A ist verworfen („Warum so“). Erkennung in
`TankSwapWatch` (Stufe „alle", ohne Option), Entscheidung in `ObjectHelper.CanProvoke` (Stufe „Tanks"), gedrückt über
die Herausforderung des Baums.

RSR nimmt einem anderen Tank der Gruppe den Gegner, der ihn angreift, wenn
1. **seine LP mit Schild auf oder unter `HealthForDyingTanks`** liegen (die Rettung);
2. **(B) BossModReborn den nächsten Tankbuster ankündigt** und er ihn noch mit Verwundbarkeit nähme (Restzeit der
   längsten Verwundbarkeit über der angekündigten Zeit) oder ihn nach seinem LP-Verlauf nicht überlebte: LP zur
   angekündigten Zeit (`GetHealthRatioIn`, der korrigierte Verlauf) mit Schild nicht über dem, was die
   Tankbuster-Tabelle für den härtesten gemessenen Tankbuster dieses Gegners erwartet („Womit B rechnet“). Bei
   Verwundbarkeit sofort, bei zu wenig LP zwei GCDs vor dem Wirkbeginn – nicht
   erst zum Wirken (Mechanik, „Wann eine Herausforderung den Treffer noch umlenkt");
3. **(D) er Geteiltes Leid auf dich gewirkt hat** und der Gegner ihn weiter angreift – sein Hinweis: Wer abgibt, will
   den nächsten Treffer nicht nehmen. Die Bitte gilt, bis der nächste Tankbuster jemanden trifft oder ihn kein Gegner
   mehr angreift.

**Womit B rechnet (A1367).** BossModReborn nennt die Zeit des nächsten Tankbusters, nicht seine Aktion. B rechnet deshalb mit dem
härtesten, der von diesem Gegner in diesem Gebiet gemessen ist: über Name und Gebiet, die RSR zu jeder gelernten Aktion
führt (Konzept 13, „Stufe 5: Anzeige“), dazu dem Tankbuster, mit dem er in diesem Kampf zuletzt traf.
- *Im Kampf:* Der Co-Tank steht vor dem ersten Tankbuster des Bosses bei 40 %. RSR kennt den Treffer aus dem letzten
  Kampf mit 80 % und nimmt ihm den Boss vor dem Wirken ab. Ein Rechnen allein mit dem letzten Treffer dieses Kampfs
  bliebe vor dem ersten und vor einem härteren still. Der Name trägt auch, wo eine unsichtbare Kopie des Bosses den Treffer austeilt.
- *Was er davon nimmt:* Hat ihn diese Aktion in diesem Kampf schon getroffen, zählt der Anteil, mit dem sie bei ihm ankam
  (A1616). Darin steckt seine Abwehr, die er meist erst während des Wirkens drückt und die Sekunden vorher nicht steht.
  Vor seinem ersten Treffer rechnet B mit dem ungeminderten Wert. Liegt der bei vollen LP oder darüber, trennt er nichts
  mehr; dann gilt die Sterbe-Schwelle („Eine Linie, die Heilung erreicht“). Auch für dich und für Bedingung 5 gilt dieses Maß.
- *Wann:* Zwei GCDs vor dem Wirkbeginn dieser Aktion (angekündigte Zeit minus Wirkzeit aus dem Aktionsblatt). Vorher
  kann ihn die Heilung noch über die Linie bringen; ab dem Wirkbeginn steht das Ziel fest. Hat die Aktion keine
  Wirkzeit, ist ihr Beginn unbekannt, und B handelt sofort.
- *Du selbst* wirst mit derselben Aktion gerechnet: Überlebst du sie nicht, bleibt der Gegner bei ihm.
- *Preis:* Kommt statt des härtesten ein weicherer, den er überlebt hätte, ist eine Herausforderung verbraucht und der Gegner bei dir.
- *Falsifikation:* (1) *Kein Defekt:* Der Heiler hält ihn oben; dann schlägt B nicht an. (2) *Option falsch:* Mit
  jedem gelernten Treffer wächst der härteste, und B nähme den Gegner ständig; die Linie gilt gegen seine LP zwei GCDs
  vor dem Wirken, und wer dann unter dem härtesten steht, ist in Gefahr. (3) *Ausgeliefert, und nichts ändert sich:*
  ohne Modul von BossModReborn, vor dem ersten Kampf mit dem Gegner und bei Einträgen ohne Namen des Gegners.

**(C) Die Haltung zuerst:** Der Pfad der Herausforderung schaltet sie vorher ein, wenn sie aus ist
(`CustomRotation_Ability`, Herausforderung), wie für jede automatische Herausforderung. Ob sie an ist,
liest RSR (`HasTankStance`).

**Nicht** – für B und D: solange du selbst nach einem Tankbuster in Gefahr bist oder eine Verwundbarkeit trägst (bei B:
noch zur angekündigten Zeit), solange er unverwundbar ist (bei B: über die angekündigte Zeit, `ImperviousThrough`; bei
D: wie die Rettung, `CanBeHealed`), und wenn mehrere Gegner ihn angreifen, ohne dass dein Ziel darunter ist
(BossModReborn nennt keinen Wirker). Zusätzlich nur für B: ohne Ankündigung; wenn du den angekündigten Treffer selbst
nicht überlebtest; wenn eine Ansage bis zu einem GCD nach seinem Treffer dich als Ziel nennt; wenn der Gegner schon irgendein Wirken auf ihn
richtet – ab Wirkbeginn, nicht erst im letzten GCD wie die Tankbuster-Erkennung – oder ein Tankbuster-Marker auf ihm
steht (Ziel fest); und für einen Gegner, dessen Tankbuster ihn nach einer
Übernahme trotzdem traf. D hält bei Wirken, Marker und dieser Lernliste nicht – es ist seine Bitte, keine Lesart.

**Wessen Ansage zählt** (A1785, `DataCenter.BMRTankbusterExpectedOnIn`): Gerechnet wird mit dem ersten angekündigten Tankbuster, der *ihn* nennt. Nennt die Ansage niemanden, gilt sie einem Tank: dem, den der Gegner angreift. Ein Tankbuster auf
einen Damage Dealer (ein Köder) oder auf einen dritten Tank macht ihn nicht zum Gefährdeten, und RSR lässt den Boss bei ihm. Dieselbe Frage beantwortet die Funktion, wo RSR dich abgeben lässt („Erst abgeben, wenn die Heilung es nicht mehr
richtet“), wo es den Gegner zurücknimmt und wo der letzte Ausweg des Heilers fragt, ob ein Tankbuster auf das Mitglied kommt. *Preis:* keiner erkannt, weil ohne Zielangabe der Halter gerechnet wird.

**Warum so:** Der gefährliche Treffer ist der nächste; wann er sich umlenken lässt, steht unter „Mechanik“, Punkt
„Wann eine Herausforderung den Treffer noch umlenkt“. Die Wahrscheinlichkeit misst B an der Ankündigung, D an seiner
Entscheidung (seine Regel „Sicherheit … gewichtet mit der Wahrscheinlichkeit"). Die Verwundbarkeit allein (Variante A)
sagt nicht, ob ein Treffer kommt, und ist verworfen.

**Selbst nachgesteuert:** Greift der Gegner nach der Herausforderung dich an, ist die Übernahme offen; der nächste
Tankbuster dieses Gegners entscheidet. Trifft er dich: gehalten. Trifft er weiter ihn, war sein Ziel anders festgelegt
(Marker, feste Zuweisung) – für diesen Gegner gibt es in diesem Kampf keine Übernahme mehr auf eine Ankündigung. Springt
der Gegner vorher zu ihm zurück (seine Haltung wog schwerer), zählt das nicht gegen den Gegner; eine weiter bestehende
Gefahr öffnet eine neue Übernahme.

### Mechanik

Belege abgerufen 04.10.2026.

- **Geteiltes Leid** (Shirk, #7537): „Du überträgst 25 % deiner Feindseligkeit auf das ausgewählte Gruppenmitglied",
  St. 48, 120 s, 25 y (Job-Guide deutsch und englisch). Nicht auf dich selbst, nicht auf Allianzmitglieder (xivapi:
  `CanTargetSelf`, `CanTargetAlliance` falsch). In Allianzraids ist der andere Tank also nie erreichbar.
- **Herausforderung** (Provoke, #7533) setzt den Wirker an die Spitze der Feindseligkeitsliste – das Werkzeug der
  *anderen* Seite eines Tankwechsels.
- **Wann eine Herausforderung den Treffer noch umlenkt** (BossModReborn `be8ff77`, 17.10.2026, Gemeinschaftsquelle; dazu
  seine Angabe B2b): Ein gezieltes Wirken trifft das Ziel, das es beim Wirkbeginn hatte – `SingleTargetCast` sagt den
  Treffer auf `CastInfo.TargetID` voraus; nur ein Wirken auf den Wirker selbst rechnet es dem aktuellen Ziel des Gegners
  zu („assume self-targeted casts actually hit main target", Annahme des Autors). Ein Marker legt das Ziel fest
  (Bausteine mit Marker sagen den Treffer auf dem markierten Mitglied voraus). Bei mehreren Einschlägen nimmt den ersten
  das beim Beginn festgelegte Ziel, jeden weiteren, wen der Gegner dann anvisiert (`TankSwap`:
  „target of the first hit is locked when mechanic starts, then subsequent targets are selected based on who the boss
  targets"; Hinweis „Provoke!" zwischen den Einschlägen). Eine Herausforderung wirkt also auf den nächsten Treffer, wenn
  sie vor dessen Wirkbeginn oder Marker liegt, während eines Wirkens auf den Wirker selbst oder zwischen den Einschlägen
  eines mehrfachen.
- **Wann Geteiltes Leid allein den Gegner bewegt:** Danach hältst du (1 − s) deiner Feindseligkeit, der Empfänger
  gewinnt s davon. Er wird zum Ziel, wenn er danach vor dir und vor allen anderen liegt; von dir aus gerechnet
  braucht er vorher mehr als 1 − 2s, bei s = 25 % also mehr als die Hälfte deiner Feindseligkeit. s kommt aus dem
  Wirktext über den Generator (`DefensiveValues.EnmityTransferOf`), nicht aus dem Code.
- **Die Feindseligkeit der Gruppe** auf dein aktuelles Ziel liest das Spiel selbst (`UIState.Hate`, je Mitglied 0 bis
  100 relativ zur Spitze – so in FFXIVClientStructs dokumentiert, Gemeinschaftsquelle, und so liest sie WrathCombo).
  Ist dein Ziel nicht die Quelle des Tankbusters, ist die Zahl nicht lesbar, und die Regel hält.
- **The Balance** führt den Tankwechsel als letzte Stufe nach der Unverwundbarkeit („It Still Kills Me: Holmgang
  (invulnerability), Tank Swap (mechanical requirement)", Krieger-Leitfaden) und ein Makro für Geteiltes Leid auf
  den Co-Tank. WrathCombo kennt Geteiltes Leid nur als Zielumlenkung beim manuellen Drücken, keine eigene Auslösung.

### Wo die Umsetzung von seinem Wortlaut abweicht

**Verengung, mit Grund:** Liegt der andere Tank bei höchstens der Hälfte deiner Feindseligkeit, wirkt die Regel
nicht, obwohl seine Bedingungen erfüllt sind. Geteiltes Leid würde dort nichts daran ändern, wer den nächsten Treffer
nimmt. Es kostete aber die Aktion für 120 s und fehlte beim geplanten Wechsel, wenn der Co-Tank provoziert und du
mit Geteiltem Leid nachlegen sollst. Hat der Co-Tank schon provoziert, liegt er an der Spitze; dann geht Geteiltes
Leid sofort und festigt den Wechsel, wie es die Referenz vorsieht.

### Wechselwirkungen und Lagen

- **Zwei RSR-Tanks:** Nur der Getroffene wirkt. Der Empfänger gibt dir den Gegner nicht zurück, solange du eine
  Verwundbarkeit trägst oder eine Wiederholung nicht überlebst – ein Tank in Gefahr ist kein Empfänger. Sind beide
  in Gefahr, wirkt keiner, und keiner provoziert.
- **Haltung:** RSR schaltet die Haltung nur ein, wenn kein anderer lebender Tank der eigenen Gruppe sie trägt
  (`StateUpdater.AnyOtherPartyTankWithStance`). Ein RSR-Co-Tank liegt daher meist weit unter der Hälfte, und die Regel
  hält. Das ist richtig: Ohne Haltung behielte er den Gegner nicht. Vor einer Herausforderung schaltet RSR deine Haltung
  ein, wenn sie aus ist; zwei Haltungen stehen dann, bis der Co-Tank seine ablegt. Behält er sie und holt den Gegner mit
  seinem Schaden zurück, steht „take-over undone" im Protokoll. Stirbt der Haupttank, legt RSR die Haltung an. Fehlt dir
  die Haltung – nach deinem Tod, nach einer Stufensynchronisation –, nimmt RSR sie am nächsten Webe-Platz wieder,
  solange „Use tank stance“ an ist (ab Werk an) und kein anderer lebender Tank der Gruppe eine trägt; ab Stufe 10, der
  Stufe der Haltungsaktionen. Ablegen lässt RSR sie nie (am Code bestimmt 19.12.2026:
  `StateUpdater.ShouldAddTankStance`, gelesen in `CustomRotation_Ability`). Gezählt wird die eigene Gruppe, nicht die
  Allianzliste (A332): Die Allianzliste enthält die eigene Gruppe nie; mit ihr legten in einer Gruppe mit zwei Tanks
  beide die Haltung an, und im Allianzraid hielte die Haltung eines Tanks aus einer anderen Gruppe deine zurück, sobald
  `RaiseType` die Allianz einschließt.
- **Automatische Herausforderung** (`ObjectHelper.CanProvoke`), nur für die eigene Gruppe (Konzept 03,
  „Unterbrechen, Betäuben, Provozieren: welcher Gegner“, A1055): Gegner auf Nicht-Tanks nach
  „Provoke when there is another tank in the party" (bei zwei Tanks in der eigenen Gruppe nur mit ihr, ab Werk an), und
  – unter eigener Option „Take the enemy from a co-tank in danger", ab Werk an (A318, A321) – der Gegner eines Co-Tanks
  in Gefahr („Die andere Seite: den Gegner einem Co-Tank in Gefahr abnehmen"). Mit der ersten Option aus nimmt RSR in
  einer Gruppe mit zwei Tanks keinem Nicht-Tank den Gegner ab; das überlässt du dann dem anderen Tank, so sagt es ihr
  Text. Gezählt wird auch hier die eigene Gruppe (Punkt „Haltung“). Eine Rettung des Nicht-Tanks gegen die
  ausgeschaltete Option ist nicht gebaut: Sie fiele genau in den Fall, den ihr Text ausschließt. Mit
  „Provoke any enemy not on the Don't provoke list" gilt die Übernahme ebenso. Sie ruht, solange du selbst in Gefahr
  bist („Kein Zurückholen, solange du in Gefahr bist").
- **Zwei RSR-Tanks, die andere Seite:** Er wirkt Geteiltes Leid auf dich (seine Regel), du provozierst (B oder D) –
  beide schieben den Gegner zu dir. Zurück holt er ihn nach seiner eigenen Regel, weil sein Geteiltes Leid ihn bewegt
  hat; nach deiner Herausforderung allein holst du ihn nicht zurück, du gibst ihn nach deinem nächsten gefährlichen
  Treffer mit Geteiltem Leid ab.
- **Allein, Vierer-Instanz, Allianzraid:** Es gibt keinen anderen Tank in der Gruppe, die Regel ist still. Im Allianzraid
  erreicht Geteiltes Leid die Tanks der anderen Gruppen nicht („Mechanik“), und provoziert wird nur für die eigene Gruppe.
- **Ein Helfer teilt den Tankbuster aus:** Eine unsichtbare Figur des Gegners hat keine Feindseligkeitsliste. RSR rechnet den
  Treffer dem einen anvisierbaren Gegner ihres Namens zu (`TankbusterTable.DebuffCarrierOf`); erst damit wirken Geteiltes Leid,
  Zurückholen und Übernahme bei solchen Bossen. Gibt es keinen oder mehrere dieses Namens, hält die Regel.
- **BossMod ohne Modul:** Dein Geteiltes Leid liest keine Vorhersage; Erkennung über Liste, Marker und Effektsatz. Die
  Übernahme nach B braucht die Ankündigung und ruht ohne Modul; die Rettung und D gelten weiter.
- **Stufensynchron:** Geteiltes Leid erst ab St. 48 (`EnoughLevel`), darunter still.

### Begründung und Grenzen

- **Voreinstellung:** Beide Optionen stehen ab Werk an, gemessen an den Lagen, in denen sie wirken. Das sind Achter-Inhalte mit
  zwei Tanks, von denen der zweite mehr als die Hälfte deiner Feindseligkeit hält (Geteiltes Leid) oder den Gegner hat
  (Übernahme). Dort steht gegen den Tod eines Tanks – einen Rezz, die Schwäche und die Zeit ohne Haupttank – ein Dreh des
  Bosses und eine Aktion mit 30 oder 120 s Abklingzeit. In allen anderen Lagen tun sie nichts und kosten nichts.
- Bei geplanten Wechseln festigt die Regel nur, was ohnehin geschieht. Den Ausschlag gibt der ungeplante Fall: ein
  Tankbuster, für den die Abklingzeiten fehlen. Seine Kämpfe vom 01.10.2026 zeigen „Schramme" zweimal mit 85 %, beide
  Male ohne vorher gewählte Abwehr; die 30 bis 39 % davor und danach kamen nach Verdammnis und Schutzwall. Dass beim
  85-%-Treffer keine Minderung bereit war, ist geschlossen, nicht gemessen; ob dort ein zweiter Tank in der Gruppe war,
  zeigt das Protokoll nicht. Wie oft der Fall vorkommt, ist unbelegt; die Zeilen „tank swap (…) -> Shirk“ in
  `DefenseTrace.log` zählen ihn.
- Die Herausforderung des Co-Tanks wirkt sicherer, aber die drückt der andere Spieler. Die Gegenseite trägt der Abschnitt „Die andere Seite: den Gegner einem Co-Tank in Gefahr
  abnehmen" (A321). Ohne BossModReborn-Modul und ohne seine Geste nimmt RSR ihm den Gegner erst unter
  `HealthForDyingTanks`. Unmittelbar nach einem Treffer kann sein LP-Verlauf steiler sein als nach der Heilung; B nimmt
  dann früher als nötig – die sichere Richtung. Ein Tankbuster auf die ersten beiden der Feindseligkeit trifft ihn auch
  nach einem Wechsel; dann kostet B eine Herausforderung.
- Spielt der Co-Tank ohne Haltung, wirkt die Regel nie, weil sie dort nichts bewirken könnte. Das Protokoll schreibt je
  Tankbuster den Grund; eine falsche Prognose zieht die Regel selbst nach („Messmittel und Nachsteuerung").
- Das Zurückholen folgt dem Takt der Tankbuster („Zurückholen"). Dass der Wechsel bei bereiter Unverwundbarkeit hält, trägt auch
  gegen einen tödlichen Treffer: Vor einem gemessenen Tankbuster, den nichts Geringeres trägt, zieht der Plan sie
  (Abschnitt „Gemessener Tankbuster: das geringste Mittel"), auch vor einem Marker ohne Wirken, sobald der Treffer nach
  ihm gelernt und gemessen ist (Abschnitt „Ein Marker ohne Wirken“). Nur vor einem ungelernten Marker, einer bloßen
  Vorhersage und einer ungemessenen Aktion zündet sie erst unter der Sterbe-Schwelle. Dort hält Bedingung 3 den
  Wechsel, obwohl ein Treffer von über der Linie den Tank in einem Schritt töten kann; Preis: sein Tod in diesem Fall.
  Bedingung 2 schränkt ihn ein, weil sie einen gemessenen ersten Treffer derselben Aktion voraussetzt.
- **Der zweite Treffer unter Verwundbarkeit (A1612).** Der erste Treffer ist ohne Verwundbarkeit gemessen, der zweite träfe
  härter, und wie viel, sagt weder der Status noch die Tabelle. Sein „dann braucht aggro nicht gewechselt werden“ trägt
  nur, wenn der Plan den zweiten mit seiner wirklichen Größe rechnet. Trägst du beim Einschlag eines gemessenen Wirkens
  noch eine Verwundbarkeit und liegt zu dieser Aktion kein Wert unter ihr vor, gilt deshalb (A1615):
  - *Gerechnet wird mit der härtesten Verstärkung, die die Tankbuster-Tabelle kennt:* dem größten Verhältnis eines Werts unter
    Verwundbarkeit zum Wert derselben Aktion ohne sie (`TankbusterTable.HardestVulnerabilityRatio`). Eine Aktion, die inzwischen als
    Flächenschaden gelistet ist, zählt nicht mit: Ihre Werte sind Treffer auf die Gruppe, nicht auf den Tank (A1694). Reicht ein Bündel auch
    dagegen, geht das Bündel; sonst die Unverwundbarkeit; ist sie nicht bereit, alles. Kennt die Tabelle kein Verhältnis,
    gilt kein Bündel als sicher.
  - *Neben einem solchen Plan hält RSR keine Abwehr zurück,* wie bei einem nicht bestätigten Wert; nur unter der
    geplanten Unverwundbarkeit bleibt es beim Zurückhalten.
  - *Eine Verwundbarkeit aus einer verfehlten Mechanik* verstärkt ebenso, zieht aber die Unverwundbarkeit nicht: Der Plan
    rechnet mit dem Wert ohne sie und hält nichts zurück. Sonst kostete jeder Fehltritt vor einem schwachen Tankbuster die
    Unverwundbarkeit.
  - *Totenerweckung* geht für einen nur geschätzten Wert nicht, wenn die Heilmenge danach nicht gesichert ist und ein
    Bündel den Wert ohne Verwundbarkeit übersteht: Der Sturz auf 0 tötete dann sicher, der Treffer nur bei der härtesten
    Verstärkung. Dann geht alles.
  - *Im Kampf:* Ein Tankbuster von 25 % kostet kein Mittel mit 240 bis 420 s Abklingzeit: Beim Krieger tragen alle
    Minderungen zusammen auch das Siebenfache. Einer von 60 % zieht die bereite Unverwundbarkeit; ist sie weg, gehen alle Minderungen statt des
    billigsten Bündels.
  - *Beleg:* In seinen gelernten Tabellen (15 Fassungen, ausgewertet 30.12.2026) tragen 61 von 198 Aktionen einen Wert unter
    Verwundbarkeit. Das Verhältnis liegt meist unter 2, in einzelnen Fällen bis 7,7. Es vergleicht Höchstwerte aus
    verschiedenen Kämpfen und überschätzt deshalb eher; das ist die sichere Richtung.
  - *Preis:* Für einen Treffer ab etwa einem Drittel der LP geht die bereite Unverwundbarkeit auch dort, wo ein Bündel
    gereicht hätte, und ein abgewehrter Treffer wird nicht gelernt: Das wiederholt sich je Kampf, bis einer ankommt.
  - *Gegenthesen:* (1) *Kein Defekt, der Heiler hält ihn oben:* Volle LP helfen gegen einen Treffer nicht, der über ihnen
    liegt. (2) *Option falsch, der mittlere statt des härtesten Werts:* Er spart Unverwundbarkeiten und ließe den Tank bei
    jeder stärkeren Verwundbarkeit mit zu wenig Abwehr sterben. Oder *besser gleich wechseln:* Der Wechsel hängt an der Feindseligkeit des Co-Tanks, und seine
    Präzisierung stellt die Unverwundbarkeit davor. (3) *Ausgeliefert, und nichts ändert sich:* ohne Verwundbarkeit am
    Tankbuster, sobald ein Wert unter ihr gemessen ist, und bei einer Aktion ohne Messung.

### Messmittel und Nachsteuerung

`DefenseTrace.log` schreibt je erkanntem Tankbuster „tankbuster on you: … vulnerability …". Hält die Regel, schreibt sie
einmal je Tankbuster „tank swap held: …" mit dem Grund (Unverwundbarkeit bereit, kein anderer Tank, Ziel nicht die
Quelle, Feindseligkeit zu gering, Geteiltes Leid im Abklingen). Wählt sie, schreibt sie „tank swap (…) -> Shirk" mit den
Feindseligkeitswerten; ist die Aktion ausgeführt, folgt die „used"-Zeile. Den Ausgang misst der erste Auto-Angriff der
Quelle danach: „moved the enemy" oder „did not move". Im zweiten Fall verlangt jeder weitere Wechsel in diesem Kampf
mehr als das Verhältnis, das versagt hat. Gezählt wird erst ab der Ausführung, eine Wahl ohne Ausführung verschiebt
nichts. Den Erfolg zeigt schon das Ziel des Gegners: Wechselt es auf den Empfänger, gilt der Wechsel sofort als
gelungen. Wartet das Zurückholen, steht einmal je Wechsel „tank swap back waits: …" (der Co-Tank hat noch keinen
Tankbuster genommen, Unverwundbarkeit noch nicht bereit, Herausforderung im Abklingen oder außer Reichweite); trifft der
Tankbuster den Co-Tank, steht „tankbuster on …: … - the enemy may come back once you are safe"; holt RSR zurück, steht
„tank swap back (…) on … -> Provoke", mit „the co-tank carries a vulnerability“, wo es nicht auf die Unverwundbarkeit
wartet. Die Geste des Co-Tanks (Geteiltes Leid
auf dich) kommt als eigener Effektsatz an („Tragende Annahmen“, *Geste des Co-Tanks*).

Die andere Seite schreibt: „take-over from … held: …; …" einmal je Co-Tank und Grund (kein Angekündigtes, Ziel fest,
du selbst in Gefahr …), „take over … (…)" mit der Herausforderung, „took … over from …" sobald der Gegner dich angreift,
dann je nach nächstem Tankbuster „take-over held" oder „take-over did not move …", und „take-over undone", wenn er vorher
zurückspringt.

**Prüfgrad:** statisch, Prüfskripte, Compile über die CI; im Spiel nicht beobachtet.

## Schutzmechaniken mit Auslöser und die Heilung

Mehrere Schutzfähigkeiten – die der Tanks und eine des Gelehrten – warten auf ein **Ereignis**, das fremde Heilung
abfangen kann. Tragend ist dabei nicht die Rückhaltung, sondern die richtige Heilzielwahl: Geschützte stehen nachrangig,
nicht ausgeschlossen (Konzept 07, „Geschützte zuletzt: das Vorzeichen der Schutzprüfung“). Die Rückhaltung selbst ist
ein eng umgrenzter Sonderfall: Von den Lagen (Abschnitt „Lagen und richtige Handlung“) bleibt ein echter Rückhaltefall,
Living Dead, umgesetzt als Todesfenster hinter einer Option (ab Werk aus, Grund unter „Die Living-Dead-Rückhaltung“).
Für The Blackest Night gibt es keine Rückhaltung (Abschnitt
„Klasse A+ — The Blackest Night: eine Frage der Werkzeugwahl, nicht der Rückhaltung“); die Barriere senkt die
Heilschwelle nicht (Konzept 07, „Abgrenzung zur Schildanrechnung“) und zählt in der Zielwahl über die effektive
Gesundheit (Konzept 07, „Gefährdungsklassen statt einer Kette von Kurzschlüssen“).

*Abgrenzung:* Das gilt für Heilung und Schild. Für den **Schadensstrom** gilt das Gegenteil – der Weißmagier hält
Sanctus zurück, solange ein Tank die Barriere trägt, weil die Betäubung den Schaden anhält, an dem sie aufgezehrt werden
müsste (Konzept 10, „Die Gegenrichtung: der Weißmagier hält Sanctus zurück“).

### Klassen nach Auslöser

Entscheidend ist nicht, ob eine Fähigkeit schützt, sondern **ob sie auf ein Ereignis
wartet**, das der Heiler abfangen kann.

#### Klasse A — auslöserbehaftet

| Job | Fähigkeit | Auslöser | Auslöser ist… | Was fremde Heilung bewirkt |
|---|---|---|---|---|
| DRK | Living Dead | HP fallen auf 0 | **der Tod selbst** | verhindert den Tod, also den Übergang in Walking Dead samt dessen Selbstheilung |
| DRK | The Blackest Night | Barriere wird **vollständig** absorbiert | ein Schadensereignis unterhalb des Todes | **nichts.** Eine Barriere absorbiert vor den HP; ihr Verbrauch hängt am eingehenden Schaden, nicht am Gesundheitsstand. Heilung wirkt hier sogar *für* den Auslöser, weil sie den Tod verhindert, der ihn vereiteln würde |
| SCH | Excogitation | HP-Schwelle auf dem Ziel, sonst der Ablauf nach 45 s | ein Schadensereignis unterhalb des Todes | wenig: Eine vorzeitige Heilung verschiebt ihre Heilung ans Ende, sie entfällt nicht |

**Die vierte Spalte trennt die Klasse in zwei, und diese Trennung entscheidet über
alles Weitere.**

**A-tödlich — der Auslöser *ist* der Tod.** Living Dead ist der einzige Fall. Das
Ereignis, das der Heiler sonst um jeden Preis verhindert, ist hier das erwünschte.
Jede sonst geltende Regel — „bei niedriger Gesundheit heilen", „bei drohendem
Tankbuster heilen" — ist hier nicht bloß unnötig, sondern **kontraproduktiv**: Sie
zielt auf die Verhinderung dessen, worauf die Fähigkeit wartet.

**A-nichttödlich — der Auslöser liegt unterhalb des Todes.** The Blackest Night und
Excogitation. Der Tod bleibt die Katastrophe; die üblichen Aufhebungsregeln gelten
unverändert.

#### Klasse A+ — The Blackest Night: eine Frage der Werkzeugwahl, nicht der Rückhaltung

Die Fähigkeit kostet **3000 MP** und legt eine Barriere über 25 % der maximalen HP
für 7 Sekunden. Dark Arts — und damit ein kostenloser Edge oder Flood of Shadow —
wird nur gewährt, wenn die Barriere **vollständig** absorbiert wird. Wird sie es
nicht, sind die 3000 MP ersatzlos ausgegeben: Edge of Shadow kostet seinerseits
3000 MP und verlängert Darkside um 30 Sekunden, deren Abriss zehn Prozent Schaden
kostet.

**Heilung und HoT berühren diesen Auslöser nicht.** Eine Barriere absorbiert
eingehenden Schaden, bevor er die HP erreicht; wie schnell sie aufgezehrt wird, hängt
allein am eingehenden Schaden. Der Gesundheitsstand des Trägers ändert daran nichts.
Die einzige Kopplung läuft in die **andere** Richtung: Stirbt der Träger, bevor die
Barriere aufgebraucht ist, entfällt Dark Arts — Heilung wirkt also für den Auslöser,
nicht gegen ihn. *Schluss aus der Wirkbeschreibung („nullifying damage") und der
Auslösebedingung („completely absorbed"), nicht wörtlich belegt.*

**Ein zweiter Schild schadet ebenfalls nicht.** Mehrere Barrieren auf demselben
Charakter werden in einer festen **Verbrauchsreihenfolge** aufgezehrt, nicht anteilig,
und The Blackest Night steht in dieser Reihenfolge **vor** den Schilden, die ein Heiler
auf einen Tank legen kann:

| Barriere | Verbrauchsrang |
|---|---|
| The Blackest Night | 3 |
| Eukrasian Diagnosis (SGE) | 4 |
| Divine Benison (WHM) | 12 |

Der niedrigere Rang wird zuerst aufgezehrt. Ein Heilerschild verzögert die Absorption
von TBN also nicht — Dark Arts wird davon nicht berührt. Er geht dabei auch nicht
verloren: Er bleibt liegen und absorbiert, sobald TBN aufgebraucht ist. Zurückstellen
spart deshalb nichts, es verschiebt nur.

*Quellenstatus:* Gemeinschaftsquelle — die Tabelle „Barrier Consumption Priority" im consolegameswiki
(abgerufen 02.10.2026), die sich auf einen Lodestone-Blog und einen Beitrag auf X stützt; keine offizielle
Beschreibung. Sie führt The Blackest Night auf Rang 3 und Eukrasian Diagnosis auf Rang 4 und, mit
Differential Diagnosis, auf Rang 24 — beide hinter TBN: Kein Heilerschild verzögert seine Absorption. Weitere Ränge derselben Tabelle, die andere Regeln berühren: Stem the Tide aus
Bloodwhetting und Nascent Flash Rang 8, Divine Benison 12, Radiant Aegis 18, Shake It Off 19, Divine
Veil 20.

**Der Träger ist nicht zwingend der Dunkelritter.** `ActionId.resx` (Aktion 7393)
beschreibt TBN als „Creates a barrier around **self or target party member**" — die
Barriere kann auf jedem Gruppenmitglied liegen, und der Party-Zweig in `DRK_Reborn` nutzt das mit
`targetOverride: TargetType.LowHP`. Ein Beschwörer kann also Radiant Aegis tragen und zusätzlich TBN
bekommen. Radiant Aegis steht auf Rang 18, also hinter TBN (Rang 3): Sie verzögert die Absorption von TBN
nicht. Was vor TBN steht, sind nur Crest of Time Borrowed und die Tempera-Schilde (Ränge 1 und 2) — eigene
Schilde von Schnitter (Arcane Crest, ab Stufe 40) und Piktomant, die ein Heiler ebenso wenig steuert.

**Damit bleibt kein Grund, den Schild zurückzustellen.** Was bleibt, ist die gewöhnliche Dringlichkeitsfrage: Ein Träger
mit TBN ist bereits geschützt und deshalb weniger dringend zu versorgen als ein ungeschütztes Gruppenmitglied. Das
beantwortet die Zielwahl: `StatusID.BlackestNight` steht in `StatusHelper.ShieldStatus`, die effektive Gesundheit
(`GetEffectiveHp`) zählt die Barriere mit, und die Gefährdungsklasse 1 ordnet nach ihr (Konzept 07,
„Gefährdungsklassen statt einer Kette von Kurzschlüssen“). Die Heilschwelle liest die Barriere nicht (Konzept 07,
„Abgrenzung zur Schildanrechnung“).

#### Klasse B — Unverwundbarkeit

Heilung während der Phase wirkt nicht auf den Schutz, wohl aber auf das, was danach
kommt.

| Job | Fähigkeit | Wirkung auf die HP | Lage nach Ablauf |
|---|---|---|---|
| PLD | Hallowed Ground | unverändert | so niedrig wie beim Zünden |
| WAR | Holmgang | fallen nicht unter 1 | möglicherweise 1 HP |
| GNB | Superbolide | **sinken sofort um 50 % der maximalen** (Tabelle „Die Abwehr der vier Tanks“) | so tief wie danach, sofern nicht geheilt wurde |
| DRK | Undead Rebirth | fallen nicht unter 1 | Erfolgszustand |

**Living Dead hat drei Phasen.** Die Aktionsbeschreibung im Repository
(`ActionId.resx`, Aktion 3638) ist die Primärquelle:

1. **Living Dead**, 10 s. Fällt die Gesundheit auf 0, tritt kein Tod ein, sondern
   der Wechsel nach Walking Dead. Eine Selbstheilung trägt diese Phase nicht (Status 810 nennt keine).
2. **Walking Dead**, 10 s. Angriffe drücken die Gesundheit nicht unter 1. Wird bis
   zum Ablauf kumuliert Heilung in Höhe der **maximalen** Gesundheit aufgenommen,
   folgt Phase 3; sonst tritt der Tod ein. Die Quelle sagt „an amount of HP totaling
   your maximum HP is restored" ohne Einschränkung auf die Quelle — fremde Heilung
   zählt mit. Gemessen gibt jeder Angriff rund 28 bis 30 % der maximalen LP je getroffenem
   Gegner („Die Living-Dead-Rückhaltung“, *Fall 1b*); der Kurs (Abschnitt
   „Phase 2: Walking Dead") misst es je Fall.
3. **Undead Rebirth**, Restlaufzeit von Walking Dead. Die meisten Angriffe senken
   die LP nicht unter 1 („most attacks cannot reduce your HP to less than 1“, Status
   3255), und der Auslöser ist eingelöst. Neben Hallowed Ground mit hohen LP (Zeile 9
   unter „Lagen und richtige Handlung“) der zweite Zustand, in dem Zurückhaltung rein
   Stufe 3 bedient; ein Angriff, der die Regel durchbricht, tötet auch hier.

#### Klasse C — reine Schadensreduktion

Rampart, Sentinel, Shadow Wall, Nebula, Sheltron und Holy Sheltron, Bulwark,
Camouflage, Oblation, Heart of Corundum und Clarity of Corundum (die
Reduktionsanteile), Reprisal. Keine Wechselwirkung.

#### Klasse D — Selbstheilung ohne Auslöser

Bloodwhetting und Raw Intuition, Aurora, Clemency, Nascent Flash. Fremde Heilung
addiert sich, verhindert aber nichts.

### Living Dead ist ein Zeitproblem, kein Zustandsproblem

Die Frage lautet nicht *liegt der Status?*, sondern in beiden Phasen eine über
**Rate und Restzeit**.

**Phase 1 — reicht der eingehende Schaden, um vor Ablauf auf 0 zu kommen?** Living
Dead nützt nur, wenn der Tod **innerhalb** der zehn Sekunden eintritt. Zeichnet sich
ab, dass der Tod erst nach Ablauf käme, war die Rückhaltung nicht nur nutzlos — sie
hat den Tank zehn Sekunden ungeheilt gelassen, der nun mit niedriger Gesundheit ohne
Schutz dasteht. Dann ist **im letzten Augenblick** zu handeln, ausreichend und nicht
symbolisch.

Zurückgehalten wird also nicht, *weil* der Status liegt, sondern solange der Tod
noch rechtzeitig kommt.

**Das Todesfenster (`StatusHelper.InDeathTriggerWindow`) besteht aus zwei Bedingungen, nicht aus einer Uhr.** Die
Zurückhaltung endet einen Vorlauf von zwei GCDs vor Ablauf, damit die Heilung noch landen kann — **aber nur, solange der
Träger über `HealthForDyingTanks` steht.** Darunter läuft sie bis zum Ablauf durch, solange ihn noch etwas töten kann („Grenzen der Living-Dead-Regel“): Ein Träger, der tief genug für den
Fall auf 0 steht, würde im Vorlauf über die Linie zurückgeheilt, Living Dead liefe ungenutzt ab, und der Tank hätte
seine Unverwundbarkeit für nichts ausgegeben. `HealthForDyingTanks` ist der Wert, bei dem die Tank-Rotationen die
Unverwundbarkeit selbst zünden, die Aussage des Baums über „dieser Tank fällt gleich“: Darunter ist der Fall auf 0 die
wahrscheinliche Fortsetzung, darüber nicht, und die Heilung soll laufen, bevor der Träger wieder sterblich ist. Die Uhr
allein unterschiede die Fälle 1c und 1e (Tabelle „Lagen und richtige Handlung“) nicht: Sie beantwortet
„wie viel Zeit bleibt", nicht „kommt der Tod noch".

**Phase 2 — heilt er sich schnell genug selbst?** Walking Dead verlangt kumuliert Heilung in Höhe der maximalen
Gesundheit (Klasse B, Punkt 2). Die Selbstheilung liefert 1500 Potenz je Waffenskill oder Zauber, bei rund 2,4 s GCD
also etwa vier Auslösungen. Daraus folgt ein gestaffeltes Verhalten statt eines Schalters:

| Zeitpunkt in Phase 2 | Verhalten | Begründung |
|---|---|---|
| Anfang | **leicht unterstützen** — Regeneration, ein günstiges HoT | Der Beitrag zählt voll gegen die geforderte Summe, kostet aber wenig |
| Mitte | Kurs prüfen, weiter leicht unterstützen | Solange der Kurs trägt, ist ein großer Zauber vergeudet |
| Kurs reicht nicht | **eingreifen, in voller Höhe** | Die Alternative ist der Tod am Phasenende |
| Kurs trägt bis zum Ende | nichts weiter | Der Rest ist Überheilung |

#### Phase 2: Walking Dead

**Vorgabe des Auftraggebers (25.09.2026, A147):** „walking dead läßt solange es läuft den darkknight sich
selbst durch angriffe heilen. […] also vertraut man am anfang (bei eben den 1hp) darauf, dass der tank
sich selbst heilt, indem er bei gegnern schaden verursacht. das soll nur leicht mit einem hot
unterstützt werden. erst wenn der timer des effektes ausläuft bzw. klar ist, dass der darkknight sich
in der verbleibenden zeit nicht selbst durch angriff (vollständig) heilen kann, soll unterstützt werden.
das kann z.b. durch fehlende gegnerzahlen oder durch ein anstehendes event passieren, wo der darkknight
nicht mehr angreifen kann." Der Wirktext bestätigt die Mechanik (Living Dead, `ActionId.resx` 3638).

**Sachstand:** `StatusHelper.WalkingDeadCarriedBySelfHeal` sagt, ob der Träger noch von seinen eigenen
Angriffen getragen wird. Solange das gilt, nimmt ihn keine Heilaktion als Ziel, die ihm keinen HoT verleiht (am
Wirktext des Status, `StatusHelper.IsAnyHealOverTime`, A442; `ActionTargetInfo.FindTarget`), und er zählt nicht als Grund für eine
Flächenheilung um den Wirkenden. Regen des Weißmagiers ist unter Walking Dead von der
`RegenHeal`-Sperre ausgenommen. Die volle Unterstützung setzt ein, sobald einer dieser Fälle eintritt:

| Auslöser | Maß, aus dem Spiel |
|---|---|
| Timer läuft aus | derselbe Vorlauf wie bei der Living-Dead-Sperre (zwei GCDs bis zur Entscheidung) |
| er kann nicht handeln | ein Status, der jede Aktion sperrt (Betäubung, Schlaf, Versteinerung) |
| kein Gegner in Reichweite | Spielreichweite von Hard Slash, Trefferfläche zu Trefferfläche |
| angekündigtes Ereignis | BossModReborn-Auszeit vor Ablauf; ohne Modul erst reaktiv über die Reichweite |
| Tank-Limit-Break auf der Gruppe | Status Last Bastion, Land Waker, Dark Force oder Gunmetal Soul |
| er schafft es nicht | Gesundheit seit Beginn des Fensters, auf die Restzeit hochgerechnet, bleibt unter 100 % |

Der Kurs ist netto: Schaden zieht ab, er unterschätzt also die kumulierte Heilung, und die Freigabe
kommt eher zu früh als zu spät. Im ersten GCD gibt es noch nichts zu messen; dann wird ihm vertraut.

**Warum netto und nicht die Summe der Heilungen:** Die Summe wäre der genaue Maßstab des Spiels, und der Effekt-Handler sieht jede Heilung.
Sie änderte nur den Fall, in dem er unter Beschuss mehr aufnimmt, als seine LP zeigen: Dann hilft RSR heute bis zu einige GCDs zu früh, und ein oder
zwei Heilungen sind Überheilung. Zu spät kommt sie nach dem Netto-Verlauf nie, weil Schaden ihn nur senkt. Drei Walking Dead in 27
Mitschnitten, alle erfüllt: Ein zweiter Zähler neben dem Verlauf spart fast nichts und wäre eine weitere Fehlerquelle an einer Stelle, an der ein
Fehler den Tod bedeutet.

**Warum Hard Slash und nicht Unmend:** Auch Unmend heilt ihn (jeder Zauber, Wirktext 3638) und reicht 20 Yalm. Steht kein Gegner in
Nahkampfreichweite, weicht er meist einer Mechanik aus oder der Gegner ist fern; ob er dann Unmend wirkt, ist eine Annahme über ihn. Der eine
Zauber je GCD bleibt seine Reserve, gezählt wird er nicht. *Preis:* Heilungen, die er mit Unmend nicht gebraucht hätte.

**Hinweis des Auftraggebers zu „most attacks":** Es gibt Raidwides, die alle nur mit dem Limit Break eines Tanks
überleben; das ist wahrscheinlich die Ausnahme, die der Wirktext meint (seine Deutung). Es sind sehr wenige, seine
Beispiele: die Alexander-Raids, die Prüfung gegen den Krieger des Lichts. Deshalb gibt nicht jeder Raidwide die volle
Unterstützung frei — das höbe das Vertrauen am Anfang bei jedem Raidwide auf —, sondern erst der Tank-Limit-Break auf
der Gruppe: Er wird für genau diesen Treffer gezogen, und bei 1 HP stünde der Träger schutzlos davor.

**Grenzen:** Rotationen, die ihr Heilziel selbst wählen statt über `FindTarget` (fremde Rotationen, direkte Aufrufe von
`FindTargetByType`), sehen die Sperre nicht. Die Flächenheilflagge rechnet den Träger bei 1 HP weiter in ihre
Mittelwerte ein. Ein solcher Treffer ohne Tank-Limit-Break wird nicht erkannt. Der Limit Break selbst wird im selben
Bild erkannt, in dem sein Status erscheint; die Heilung kommt aber nur vor dem Einschlag an, wenn dazwischen noch ein
Einschiebeplatz (Benediction) oder ein GCD mit Wirkzeit (Cure II) liegt. Wie viel Zeit zwischen Limit Break und
Einschlag liegt, entscheidet der Tank, der ihn zieht. Zwei Genauigkeitsgrenzen des Kurses gelten: Die 1-Hz-Abtastung der
Gesundheit (`TargetUpdater.TimeToKillUpdateIntervalMs`) ist für ein Zehn-Sekunden-Fenster grob, und ein Gesundheitsdelta
ist ein Surrogat für kumulierte Heilung — fallen Heilung und Schaden in dasselbe Intervall, heben sie sich auf, obwohl
die Heilung gegen die geforderte Summe zählt. Seine Frage, ob der Dunkelritter sich in der Restzeit selbst vollständig
heilt, beantwortet der Auslöser „er schafft es nicht“ deshalb nur näherungsweise, über den Gesundheitsanstieg seit
Beginn des Fensters.

#### Die Aufhebungen kehren sich für Living Dead um

| Aufhebung | Bei A-nichttödlich | Bei Living Dead Phase 1 |
|---|---|---|
| Niedrige Gesundheit | hebt auf — der Tank droht zu sterben | **hebt nicht auf** — niedrige Gesundheit ist der erwünschte Zustand, sie bringt den Auslöser näher |
| Tankbuster-Fenster | hebt auf — die Sequenz ist nicht beurteilbar | **hebt nicht auf** — der Buster liefert den Auslöser |

Eine Vollheilung bei zehn Prozent Gesundheit in Phase 1 geht auf zwei Weisen daneben,
und beide treffen zu: **Sie rettet nicht**, wenn der Buster auch vollgeheilt tötet;
und **sie schadet**, wenn sie rettet, weil sie dann den Übergang in Phase 2 verhindert
und die Fähigkeit entwertet, die der Tank für genau diesen Moment gezündet hat. Einen
dritten Ausgang gibt es nicht: Eine Heilung, die den Tod in Phase 1 verhindert,
verhindert per Konstruktion den Auslöser. Das ist keine Abwägung, sondern eine
Identität.

**Ist die Heilkapazität für Phase 2 gesichert (sonst Fall 1b, geprüft in „Die Living-Dead-Rückhaltung“), bleibt in Phase 1 damit genau eine Aufhebung** — und sie
hat nichts mit Gefahr zu tun, sondern mit der Uhr:

> Die Rückhaltung wird aufgehoben, **wenn der Tod nicht mehr vor dem Ende der ersten
> Phase eintreten würde.**

Dazu die Vorbedingung aus Fall 1b (Tabelle „Lagen und richtige Handlung“), die vor der Phase liegt: Wer die Heilmenge für
Phase 2 gar nicht aufbringen kann, darf den Weg über den Tod nicht einschlagen.

#### Warum eine Überlebensprüfung diese Zusage nicht tragen kann

Eine Prüfung der Form „erst feststellen, ob der Tank ohne mich überlebt, dann
zurückhalten" ist aus den vorhandenen Größen **nicht herstellbar**:

- **Tankbuster wechseln das Ziel mitten in der Sequenz.** `DataCenter.BMRNextTankbusterIn`
  nennt nur den Zeitpunkt; wen er trifft, sagt die Trefferliste (`DataCenter.BMRTankbusterHitsPlayer`), nicht aber eine Ansage, die nur aus
  der Zeitleiste kommt. `IsHostileCastingTankBusterAtMe` ist
  spielerzentriert (`DataCenter.IsHostileCastingTankBusterAtMe`).
- **Ein Tankbuster ist nicht ein Einschlag.** Mehrfach einschlagende Buster sind eine Folge von Treffern; die Vorhersage
  von BossModReborn nennt den Beginn, nicht die Anzahl und nicht die Gesamtsumme. Für einen gemessenen Tankbuster kennt
  die Tabelle Summe und Dauer seiner Serie (Konzept 13, „Die Tankbuster-Tabelle“); die Living-Dead-Regel liest sie nicht
  (A306, Begründung im folgenden Absatz).
- **Manche Buster töten auch einen vollgeheilten und geschildeten Tank.** Die
  stillschweigende Annahme „wenn ich rechtzeitig heile, überlebt er" trifft dort nicht
  zu.

Für einen **gewirkten, gemessenen** Tankbuster gibt es einen Höchstwert (Konzept 13, „Die Tankbuster-Tabelle“), den der
Plan des Tanks rechnet (Abschnitt „Gemessener Tankbuster: das geringste Mittel"). **Die Living-Dead-Regel liest ihn
nicht, und das ist entschieden (A306).** In keiner Richtung trägt er eine Entscheidung der Rückhaltung:

- *Verlängern* — im Vorlauf über `HealthForDyingTanks` weiter zurückhalten, weil der Tankbuster ihn vor Ablauf auf 0
  brächte (Fall 1d): Die Tabelle führt nur den **höchsten** gesehenen Wert. Sie sagt „kann töten", nicht „tötet". Für
  den Plan ist das die sichere Richtung, er nimmt eher zu viel Abwehr; für die Rückhaltung die gefährliche. Liegt der
  wirkliche Treffer unter der Gesundheit, steht der Träger nach ihm mit einem Rest, ungeheilt, und Living Dead läuft
  im selben oder nächsten GCD ab – ohne die Verlängerung käme die Heilung vor dem Treffer. Der Gewinn steht dem nur in einem
  gleich schmalen Band gegenüber: Wo die Heilung ihn ohnehin nicht über den Treffer hebt, spart er einen Heil-GCD;
  wo sie es täte, bleibt der Auslöser erhalten. Beides ohne Untergrenze des Treffers nicht zu trennen.
- *Früher freigeben* — weil der Tankbuster ihn nicht auf 0 bringt: Der übrige Schadensstrom kann es weiter, und in
  Phase 1 kostet das Zurückhalten kein Überleben, solange der Vorlauf rechtzeitig freigibt.
- *Mit der Option aus* — die Absenkung aufheben, weil ein gemessener Treffer ihn in Walking Dead brächte: in der
  allgemeinen Lösung enthalten. Mit der Option aus gilt Living Dead für die Heilung gar nicht mehr als Schutz
  (Abschnitt „Die Living-Dead-Rückhaltung"), gemessen oder nicht.

Für Marker, Vorhersagen und nie gemessene Aktionen bleibt die Prüfung ohnehin unmöglich.

Daraus folgt **nicht**, die Rückhaltung unter Living Dead freizugeben. Dass Heilung manchmal nichts nützt, macht
Zurückhaltung nicht besser, nur nicht schlechter — und welcher Fall vorliegt, ist vorab nicht erkennbar. Für
**A-nichttödliche** Auslöser gibt es keine Rückhaltung: Heilung nimmt ihnen den Auslöser nicht (Abschnitt
„Ausgeschlossen“).

### Lagen und richtige Handlung

Vollständig über die Dimensionen Fähigkeitsklasse × Gesundheitsstand × Heileraktion.
„Richtig" meint die Handlung, die dem Vorrang der Überlebenssicherung folgt.

| # | Lage | Heilung richtig? | Schild richtig? | Begründung |
|---|---|---|---|---|
| 1 | DRK, Living Dead aktiv, **Tod tritt vor Ablauf ein**, Heilkapazität für Phase 2 gesichert | **nein** | **nein** | Stufe 1 ist gesichert, also darf Stufe 2 entscheiden |
| 1b | dieselbe Lage, **Heilkapazität nicht gesichert** | **ja** | ja | Stufe 1 schlägt Stufe 2: sicheres gegen unsicheres Überleben zu tauschen ist verboten |
| 1c | DRK, Living Dead aktiv, **Tod würde nicht mehr vor Phasenende eintreten** | **ja, rechtzeitig vor Ablauf** | ja | Die einzige Aufhebung in Phase 1 neben der Vorbedingung 1b |
| 1d | DRK, Living Dead aktiv, **Tankbuster-Fenster erkannt** | **nein**, bis zum Vorlauf; im Vorlauf über `HealthForDyingTanks` **ja** | dito | Der Buster kann den Auslöser liefern; ob er es tut, sagt der Höchstwert der Tabelle nicht. Vor dem Vorlauf hebt er die Rückhaltung nicht auf, im Vorlauf verlängert er sie nicht („Warum eine Überlebensprüfung diese Zusage nicht tragen kann“) |
| 1e | DRK, Living Dead aktiv, **HP sehr niedrig**, Tod noch vor Ablauf zu erwarten | **nein** | **nein** | Niedrige Gesundheit ist hier erwünschter Zustand, keine Gefahrenmeldung |
| 2 | DRK, Living Dead aktiv, HP niedrig, Ablauf fern | wie 1 / 1b / 1e | dito | Der Gesundheitsstand entscheidet in dieser Phase nicht |
| 3 | DRK, Living Dead läuft ab, Tod nicht eingetreten | **ja, dringend** | ja | Ausführungsform von 1c: mit Vorlauf, damit die Heilung vor dem Ablauf wirkt |
| 4 | DRK, Walking Dead aktiv, **Kurs trägt** | leicht unterstützen | nein, wirkungslos bei 1 HP | Billige Beiträge zählen voll gegen die Summe |
| 4a | DRK, Walking Dead aktiv, **Kurs reicht nicht** | **ja, in voller Höhe** | nein | Die Alternative ist der Tod am Phasenende |
| 4b | DRK, **Undead Rebirth** aktiv | nein, nachrangig | nein | Bedingung erfüllt, reine Stufe 3 |
| 5 | DRK, TBN aktiv | **nach normaler Regel** | **nach normaler Regel** | **Kein Sonderfall** (Abschnitt „Klasse A+ — The Blackest Night: eine Frage der Werkzeugwahl, nicht der Rückhaltung“). Die Barriere zählt in der effektiven Gesundheit der Zielwahl, nicht in der Heilschwelle (Konzept 07, „Abgrenzung zur Schildanrechnung“) |
| 6 | GNB, Superbolide aktiv | **ja** | ja | Die LP sind beim Zünden gesunken (Klasse B); das Fenster ist die einzige gefahrlose Gelegenheit |
| 7 | WAR, Holmgang aktiv, HP heruntergedrückt | **ja** | ja | wie 6 |
| 8 | PLD, Hallowed Ground aktiv, beim Zünden wenig HP | **ja** | ja | Die HP bleiben unverändert; nach Ablauf steht er, wo er stand |
| 9 | PLD, Hallowed Ground aktiv, beim Zünden viel HP | nein, nachrangig | nein | Einer von zwei Fällen echter Entbehrlichkeit in Klasse B (mit 4b) |
| 10 | GNB, Heart of Corundum liegt | **nach normaler Regel** | nach normaler Regel | **Kein Rückhaltefall** — der Catharsis-Stoß löst auch bei Ablauf aus |
| 11 | GNB, Catharsis ausgelöst | **ja** | ja | Der Auslöser ist verbraucht |
| 12 | Klasse C aktiv | nach normaler Regel | nach normaler Regel | keine Wechselwirkung |
| 13 | Klasse D aktiv | nachrangig | nach normaler Regel | Die Selbstheilung trägt einen Teil, ersetzt sie nicht |
| 14 | Mehrere brauchen Heilung, Tank geschützt | Tank **nachrangig**, andere zuerst | dito | Der Schutz verschiebt die Dringlichkeit, hebt den Bedarf nicht auf |
| 15 | Nur der geschützte Tank braucht Heilung | **ja** | ja | Das Fenster ist die sicherste Gelegenheit |

Zeile 14 und 15 sind der Kern: **Der Schutz verschiebt die Reihenfolge, er hebt den Bedarf nicht auf.** Handeln schadet
nur unter Living Dead in Phase 1 (Zeilen 1, 1d, 1e und 2) — und dort nur, solange Stufe 1 gesichert ist. Von allen Lagen
der Tabelle bleibt damit **ein** echter Rückhaltefall (Living Dead, Phase 1), dem in Phase 1 die Vorbedingung 1b und die
Aufhebung 1c (ausgeführt als 3) gegenüberstehen, in Phase 2 die volle Unterstützung 4a; zwei Lagen sind reine
Ressourcenschonung ohne Risiko (4b, 9). Eine Bedingung, die häufiger nicht gilt als gilt, ist kein Leitmotiv: Der
belastbare Kern bleibt die Richtigstellung der Zielwahl, und der einzige verbliebene Sonderfall ist Living Dead.

Die Zeilen 1 bis 3 gelten mit `WithholdHealingForLivingDead` an. Mit der Option aus ist der Tod nicht gewollt, und
Living Dead ist für die Heilung kein Schutz: geheilt wird nach normaler Regel, wie in Zeile 12 (A306). Die Zeilen 4
bis 4b gelten in beiden Stellungen.

### Die Living-Dead-Rückhaltung

Sie liegt hinter `WithholdHealingForLivingDead` (Standard **aus**) und benutzt
`StatusHelper.InDeathTriggerWindow` auf einer eigenen Liste `DeathTriggeredStatus`,
die genau den einen Status führt, dessen Auslöser der eigene Tod ist. Die Paarung aus
Einstellung und Fenster steht als `ObjectHelper.IsHeldForDeathTrigger` an **einem**
Ort; die Bedingung selbst kommt im Baum kein zweites Mal vor.

**Ein Halt muss auf jedem Weg halten, auf dem eine Heilung den Träger erreicht.** Eine
einzelne Lücke schwächt ihn nicht, sie hebt ihn auf — der Träger wird aus dem Auslöser
herausgeheilt und die Fähigkeit ist umsonst gezündet. Erfasst sind deshalb:

| Weg | Ort |
|---|---|
| Heilflag für ein Gruppenmitglied | `StateUpdater.ShouldHealSingle` |
| Heilflag für den Spieler selbst | `StateUpdater.ShouldHealSelf` |
| Kandidatenliste, Rollenpässe, Auswahl des am schwersten Verletzten, Tank-Haltungs-Fallback und `partyMembers[0]`-Fallback | Eingangsfilter von `ActionTargetInfo.FindHealTarget` |
| Selbstabkürzung, die die Kandidatenliste umgeht | eigene Prüfung in `GeneralHealTarget` |
| Aetherpact des Gelehrten, dessen Heilstrom nach dem Start ohne Zielwahl weiterläuft | `SCH_Reborn.HealSingleAbility` löst die Verbindung, solange `IsHeldForDeathTrigger` gilt, nicht bei jedem Living Dead, nicht mit der Option aus und nicht nach der Freigabe vor Ablauf (A306) |

Der Eingangsfilter ist der tragende Teil: Das Heilflag kann von einem **anderen**
Gruppenmitglied gesetzt worden sein, und liegt dieses außerhalb der Reichweite der
gewählten Heilaktion, bleibt der Träger als einziger Kandidat übrig. Ohne den Filter
holt ihn spätestens der Tank-Haltungs-Fallback zurück — ein Dunkelritter trägt Grit.

Zwei Wege bleiben bewusst offen. **Flächenheilung** trifft den Träger als
Nebenwirkung; sie deswegen zu unterlassen hieße, die Gruppe für den Auslöser zu
opfern, und verstieße gegen die Rangordnung. **Fremde Rotationen, die ihr Heilziel
selbst setzen** (`targetOverride: TargetType.Tank`, in den Beiruta-Heilern) umgehen
die zentrale Zielwahl; sie halten allerdings über ihre eigene Sperrliste ohnehin
zurück, dort sogar unabhängig von der Einstellung. *Preis:* Ist die Option aus (ab Werk), bekommt ein Träger bei ihnen trotzdem
keine Heilung auf ihre eigene Zielwahl und schuldet nach dem Fall die Heilmenge von Walking Dead; der Fork ändert diese Rotationen nicht.

Das Todesfenster liest die Restzeit über `WillStatusEndGCD`, das einen Status vor seinem Ablauf als endend meldet, auf
der **eigenen** Liste: `StatusTime` liefert das Minimum über die ganze übergebene Liste, eine fremde kurze
Unverwundbarkeit meldete das Fenster sonst als endend.

Die Option ist nötig, weil RSR Living Dead selbst als Notrettung bei `HealthForDyingTanks` zündet. Dort ist der Tod die
Katastrophe, und Walking Dead verlangt danach die volle Maximalgesundheit an Heilung (Klasse B).

**Der Hebel ist die Option, nicht der Grenzwert.** Je nach Stellung von `WithholdHealingForLivingDead`:
- **Option an:** Der Träger wird gar nicht geheilt, solange das Todesfenster läuft (`IsHeldForDeathTrigger`; sein Ende
  unter „Living Dead ist ein Zeitproblem, kein Zustandsproblem“, `DeathStillLikely`, A88).
- **Option aus:** Der Träger wird geheilt wie ein Ungeschützter: Schwelle, Zielordnung, kritische Klasse und die
  Vorausheilung vor einem angekündigten Treffer lesen `ObjectHelper.IsUnprotectedForHealing`, das Living Dead dann nicht
  als Schutz zählt (A306). Der Einstellungstext sagt für Aus, dass der Träger normal geheilt wird, so wie nach der
  Notrettung, mit der RSR Living Dead bei `HealthForDyingTanks` selbst zündet; dass der Tod dann ausbleibt, sagt er
  nicht, er folgt aus der normalen Heilung. Läse die Heilkette Living Dead auch dann als Unverwundbarkeit und senkte die
  Schwelle auf `HealthProtectedRatio` (ab Werk 0,15), zöge die Heilung bei gleicher Voreinstellung beider Werte den
  Notgeretteten knapp über 15 % und ließe ihn dort; der Strom, der ihn auf 15 % gebracht hat, brächte ihn auf 0 und in
  Walking Dead mit dessen Forderung (Klasse B; A306). Ein Fall auf 0 unter Living Dead ist kein verschonter Treffer wie
  unter Holmgang, sondern der Übergang in diese Frist.

`HealthProtectedRatio` gilt damit für Living Dead in keiner Stellung, nur für die übrigen Invulnerabilitäten der Liste
(Holmgang, Superbolide, Hallowed Ground); seine Beschreibung sagt das. Die Leser, die fragen, ob ein Treffer ihn jetzt
töten kann, lesen weiter `CanBeHealed`: die eigenen Tankbuster-Cooldowns (`TankbusterOnMeWithin`, Tankbuster-Plan).

**Die Rettung des Co-Tanks liest Living Dead wie die Heilung (A1364).** Zählt es für die Heilung nicht als Schutz – die Option ist aus, oder mit ihr
an ist die Heilmenge für Walking Dead nicht gesichert –, nimmst du ihm den Gegner unter `HealthForDyingTanks` ab wie jedem anderen Tank.
- *Im Kampf:* Der Dunkelritter steht nach einem Treffer bei 10 % und hat Living Dead als Notrettung gezündet. Bleibt der Boss auf ihm, fällt er mit dem
  nächsten Schlag auf 0 und schuldet in 10 s Heilung in Höhe seiner maximalen LP, sonst stirbt er; in den drei gemessenen
  Fällen trugen seine eigenen Angriffe den größten Teil, fremde Heilung 10 bis 23 %. Mit der Übernahme heilt ihn die
  Gruppe von 10 % aus.
- *Nicht unter einem Tankbuster auf ihn:* Ist einer angesagt (`IsTankbusterAimedAt`), bleibt der Gegner bei ihm. Dafür kann er Living Dead gewählt haben; den
  Treffer lenkt die Übernahme meist nicht mehr um, und dich träfe der nächste einer Serie ohne Vorbereitung. Für Walking Dead gilt dasselbe (A1786): Dort tötet ihn der Treffer nicht, und die Heilmenge, die er
  schuldet, wächst durch ihn nicht. Ohne angesagten Treffer nimmst du ihm den Gegner ab, weil er nach Walking Dead mit wenig LP dasteht.
- *Preis:* Hat er den Weg über Walking Dead ohne angesagten Treffer gewählt, nimmst du ihm den Auslöser; Living Dead läuft ab, er lebt.
- *Falsifikation:* (1) *Kein Defekt:* Der Status hält ihn 10 s am Leben; danach hängt sein Leben an vier eigenen
  Treffern in 10 s ohne Reserve (Betäubung, Auszeit, kein Gegner in Reichweite), die Rettung an einer Herausforderung.
  (2) *Option
  falsch:* Zwei Tanks zerren am Boss; die Übernahme gilt nur unter der Sterbe-Schwelle und ruht, solange du selbst in Gefahr bist. (3) *Ausgeliefert, und
  nichts ändert sich:* ohne zweiten Tank, mit „Take the enemy from a co-tank in danger“ aus oder wenn er sofort von über der Schwelle auf 0 fällt.

**Fall 1b: zurückgehalten wird nur, wo die Heilmenge für Walking Dead gesichert ist** (A1324,
`StatusHelper.WalkingDeadIsSecured`). Gesichert ist sie, wenn alles zutrifft:
1. Der Träger trägt sich selbst: Er kann handeln (kein Status, der Aktionen sperrt), ein Gegner steht in der
   Spielreichweite von Hard Slash, und BossModReborn sagt keine Auszeit vor dem spätesten Ende von Walking Dead an
   (Restzeit von Living Dead plus zehn Sekunden Walking Dead, Wirktext 3638). Ohne Modul gilt keine Auszeit als angesagt; eine
   begonnene zeigt sich an der Reichweite.
2. Ein Heiler steht als Rückhalt bereit: Er lebt, steht in Reichweite einer Einzelheilung (Spielreichweite von Vita) und
   kann handeln; bist du es selbst, straft dich dazu kein Zustand für das Heilen (`PlayerHealingPunished`).

Fehlt eines, wird der Träger geheilt wie mit der Option aus, auch in Schwelle und Zielordnung
(`IsUnprotectedForHealing`).
- *Beleg:* Drei Walking Dead in 27 Mitschnitten, alle drei erfüllt, nach 2,8, 5,9 und 7,3 s. Jede Waffenfertigkeit und
  jeder Zauber gab ihm rund 28 bis 30 % seiner maximalen LP je getroffenem Gegner (53.678, 53.552, 52.516 und 53.377 von
  187.189; 92.163 und 89.413 von 309.266), kritisch 42 bis 49 %; ein Flächentreffer auf sechs Gegner füllte die Summe
  allein. Vier Treffer gegen einen Gegner genügen knapp (4 × 28 % = 112 %), und in zehn Sekunden fallen vier GCDs, der vierte am
  Ablauf: ohne Reserve, und für stufensynchrone Inhalte ist der Anteil nicht gemessen. Fremde Heilung trug 41.365
  und 18.803 von 187.189 und 70.775 von 309.266 bei.
- *Verworfen:* die Heilmenge der Gruppe messen (größte Summe auf ein Mitglied binnen zehn Sekunden gegen seine maximalen
  LP). Vor neun Living Dead in den Mitschnitten erreichte sie in sechs die maximalen LP, einmal gab es noch keine
  Heilung; sie enthält aber Fähigkeiten, die beim nächsten Mal noch abklingen (Benediktion 180 s), sagt also gesicherte
  Heilung zu, wo keine ist, und übergeht die Quelle, die in allen drei Fällen den größten Teil trug. Ebenso verworfen:
  nur den lebenden Heiler zu verlangen – steht kein Gegner da, müsste er die ganze Summe allein aufbringen.
- *Preis:* Verlässt der letzte Gegner für einen Augenblick die Reichweite, heilt RSR, und der Auslöser kann ausbleiben; der
  Dunkelritter verliert dann den Nutzen seiner Unverwundbarkeit, überlebt aber. Ein Heiler ohne MP zählt als Rückhalt.
- *Falsifikation:* (1) kein Defekt – widerlegt: ohne lebenden Heiler und ohne Gegner in Reichweite hielt RSR zurück, und
  nach zehn Sekunden folgte der Tod; (2) Option falsch – ein betäubter oder weggestoßener Dunkelritter nach dem Tod in
  Walking Dead bleibt möglich; dann setzt die volle Unterstützung aus „Phase 2: Walking Dead“ ein, für die der Heiler
  verlangt ist; (3) ausgeliefert, und nichts ändert sich – ab Werk ist die Option aus; mit ihr an schreibt
  `DefenseTrace.log` den Grund, sobald die Rückhaltung ausbleibt.

**Welche Abwehr des Dunkelritters die Heilentscheidung berührt** (erhoben A141):

| Fähigkeit | Pfad | Wirkung auf die Heilschwelle |
|---|---|---|
| Living Dead | Option an: `IsHeldForDeathTrigger`; Option aus: keine (`IsUnprotectedForHealing`) | an: keine Heilung im Todesfenster; aus: die normale Schwelle („Der Hebel ist die Option, nicht der Grenzwert") |
| Walking Dead | in `NoNeedHealingStatus` auskommentiert | keine — richtig, dort ist Heilung überlebensnotwendig |
| The Blackest Night | Schildanteil des Spiels (`ShieldPercentage`) im effektiven Puffer | keine auf die Schwelle (Konzept 07, „Abgrenzung zur Schildanrechnung“); der Schild zählt im Puffer der Vorausschau und der Sterbegefährdung (`GetEffectiveHp`) |
| Shadow Wall, Rampart | `RampartStatus` | keine: gelesen als `StatusProvide` und von `HasMajorMitigation` für den eigenen Charakter, von `KeepsPartyHelpForRaidwide` für jeden getroffenen Tank |
| Dark Mind, Oblation, Dark Missionary, Reprisal | in keiner heilrelevanten Liste bzw. am Gegner | keine |

Schadensreduktion und Barriere wirken auf keine Heilschwelle; nur die Invulnerabilität tut es. Die Rate, die aus
Minderung folgt, geht über die Vorausschau ein (`GetForecastSurvivingShare`), nicht über Listen.
#### Prüfmittel und Prüfgrad

Prüfgrad der Rückhaltung: Fallmatrix, Compile über die CI; im Spiel nicht beobachtet. Dass sie besser spielt, ist nicht
belegt und steht deshalb hinter einer Option. Prüfmittel der Zielwahl: Konzept 07,
„Geschützte zuletzt: das Vorzeichen der Schutzprüfung“.

### Ausgeschlossen

**Nullvariante** — nichts ändern. Ausgeschlossen: Zwei belegte Defekte der Rangstufe 1 blieben stehen – die negierte
Lesart von `CanBeHealed` in der zentralen Heilzielwahl, die regelmäßig den Tank statt des am schwersten Verletzten
wählte, und dieselbe Negation in der Zielwahl von Excogitation, die es nur auf gerade Unverwundbare gelegt hätte
(Konzept 07, „Geschützte zuletzt: das Vorzeichen der Schutzprüfung“).

**Nur Living Dead behandeln, Zielwahl unangetastet.** Ausgeschlossen: Es ließe den
größeren, belegten Fehler stehen, um einen Sonderfall zu bedienen.

**Eine Rückhaltung von Heilung für The Blackest Night oder Excogitation.**
Ausgeschlossen für **Excogitation**, weil es auch beim Ablauf heilt („or upon effect duration expiration“, Wirktext
7434): Eine frühere Heilung kostet nur den Zeitpunkt, nicht die Heilung. Ausgeschlossen für
**The Blackest Night**, weil Heilung dessen Auslöser gar nicht berührt — eine Barriere
absorbiert vor den HP. Was dort bleibt, ist keine Rückhaltung, sondern die
Nachrangigkeit eines **zweiten Schildes**; siehe Klasse A+.

**Gunbreaker Catharsis of Corundum als Rückhaltefall.** Ausgeschlossen am Artefakt:
`Status.resx` beschreibt Status 2685 mit „HP will be restored automatically upon
falling below a certain level **or expiration of effect duration**". Der Heilstoß
kommt in jedem Fall; es gibt nichts zurückzuhalten. Der auslösertragende Bezeichner
heißt `CatharsisOfCorundum` (2685, in Dawntrail zusätzlich 4296); `ClarityOfCorundum`
(2684) ist reine Schadensreduktion und gehört nach Klasse C.

**Eine Gesundheitsschwelle statt der Prioritätsstufe.** Ausgeschlossen, weil sie
Fall 14 nicht trifft: Sie kennt den Vergleich mit anderen Gruppenmitgliedern nicht.
Die Prioritätsstufe leistet beides, und `GeneralHealTarget` besitzt die Rangfolge
ohnehin; sie bekommt nur eine Ebene dazu.

**Ein eigener Messbaustein für Heilraten auf Gruppenmitglieder.** Ausgeschlossen und überflüssig: Das Todesfenster
ersetzt seinen einzigen vorgesehenen Verbraucher, und die Größe gibt es ohne neuen Baustein: `DataCenter.RecordedHP`
nimmt die Gruppenmitglieder mit auf (A91), und `GetTTK` wertet sie für jede Gruppen-Id aus – eine Schleife neben der
bestehenden, kein Ringpuffer und kein dritter Effekt-Handler.

| Größe | Vorhanden? | Beleg |
|---|---|---|
| Restzeit des Status | **ja** | `StatusHelper.StatusTime(…)` |
| Historie der Gesundheit über die Zeit | **für Gegner und Gruppe** | `DataCenter.RecordedHP` für die Gruppe, gefüllt in `TargetUpdater.UpdateTimeToKill` aus `PartyMembers`; Gegner in Upstreams `TimeToKillTracker` (30 s, seit 3c6ce9ee2, A341) |
| Zeit bis zum Tod eines Gruppenmitglieds | **ja** | `ObjectHelper.GetCorrectedTTK`, gegen den eigenen Vorhersagefehler kalibriert |
| Abtastrate der Historie | **1 Hz** | `TargetUpdater.TimeToKillUpdateIntervalMs` |
| Eingehende Heilung auf ein Party-Mitglied | **nicht gesondert ausgewertet, und nicht nötig** | Der Gesundheitsverlauf ist bereits netto: Eine fremde Heilung zeigt sich als steigender Anteil, `GetTTK` antwortet dann `NaN` |
| Schadensbetrag eines Gegnertreffers | **verfügbar und gelesen** | `Watcher.FullAmount`, voller Betrag auch über 65.535 Punkte (A140, A144) |

Für den Weg **zur Null** sind die Genauigkeitsgrenzen der Abtastung unerheblich, für den Weg **zur aufgenommenen
Heilmenge** nicht (Abschnitt „Phase 2: Walking Dead“, Grenzen).

### Grenzen der Living-Dead-Regel

**Der Vorlauf des Todesfensters misst bis zur Entscheidung, nicht bis zum Landen der Heilung.** Im ungünstigsten Fall
muss der laufende GCD auslaufen und ein Zauber mit Wirkzeit darauf fertig werden — zusammen zwei GCDs. Der Vorlauf muss
daher mindestens zwei GCDs betragen. Wie viele Sekunden das sind, steht nicht fest: Gemessen wird die **tatsächliche**
Erholzeit des Spielers, die das Spiel meldet (`DataCenter.DefaultGCDTotal`; läuft kein GCD, die Länge, die das Spiel für
einen gewöhnlichen GCD der eigenen Art rechnet, `ActionManagerHelper.GetDefaultAdjustedRecastTime`, A240, A865), also
verkürzen Schnelligkeit und Zaubertempo den Vorlauf mit. Gegen die zehn Sekunden von Living Dead (`ActionId.resx`,
Aktion 3638) ist es rund die halbe Phase.

**Der Vorlauf greift unter `HealthForDyingTanks` nicht, solange der Tod noch kommen kann** (Fall 1e; Regel und Grund unter
„Living Dead ist ein Zeitproblem, kein Zustandsproblem“).

**Unter der Linie gibt der Vorlauf frei, sobald ihn nichts mehr töten kann** (A1325): Greift ihn kein Gegner mehr an und
kommt keine Fläche, ist der Tod nicht zu erwarten, und die Heilung beginnt im Vorlauf wie über der Linie; sonst begänne
sie erst mit dem Ablauf, landete bis zu zwei GCDs später, und so lange stünde er auf höchstens `HealthForDyingTanks`,
sterblich und ungeheilt. Eine Fläche zählt, wenn ein Gegner sie wirkt oder BossModReborn sie vor dem Ablauf ansagt. Steht
kein Gegner mehr in seiner Reichweite, endet die Rückhaltung schon vorher (Fall 1b). *Preis:* Greift ihn im Vorlauf wieder
jemand an, ist der Auslöser weggeheilt; er hat dann volle LP statt Walking Dead. *Verworfen:* ohne Bedingung im Vorlauf
freizugeben – das heilte den Auslöser weg, während er kommt (Fall 1e); an der Schadensrate der letzten Sekunden zu messen
– ein Angriff alle drei Sekunden liest sich zwischen zwei Treffern als Ende.

Ein kürzerer Vorlauf senkt den Preis weiter, lässt die Heilung aber nach Ablauf landen,
wenn der Tank bereits ungeschützt ist. Eine Fähigkeit ohne Wirkzeit würde beides lösen
— welche Heilung gleich fällt, ist jedoch eine Rotationsentscheidung, die die zentrale
Schicht weder kennt noch erzwingen kann.

**Die gestaffelte Phase-2-Unterstützung** (Fälle 4 und 4a) und ihre Grenzen, auch die der Kursprognose, stehen im
Abschnitt „Phase 2: Walking Dead“.

## Offene Punkte

Sie stehen in `TODO.md`, je Eintrag mit dem Verweis auf dieses Dokument.
