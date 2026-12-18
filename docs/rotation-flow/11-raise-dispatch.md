# 11 · Wiederbelebung: Auswahl und Ausführung

**Leitfrage:** Wann und auf welchem Weg fällt die Wiederbelebung?

## Sachstand

Spontaneität für eine anstehende Wiederbelebung fällt im Einschiebefenster, dort, wo die Ausführungsschicht eine
Fähigkeit überhaupt durchlässt (`RaisePendingAndCastable` in `EmergencyAbility`); der GCD-Pfad bleibt unangetastet.
**Im Spiel bestätigt ist der Einschub im Fähigkeitenpfad** (`AUDIT_LOG.md` A73, damals im ersten Webfenster nach dem
GCD): Die Wiederbelebung fiel teils sofort, teils nach wenigen Sekunden, und keine andere Fähigkeit blieb aus. Der
heutige Zeitpunkt im späten Webfenster („Im späten Webfenster, nicht im ersten“) ist statisch und an den Mitschnitten
der Ursachen geprüft, im Spiel nicht beobachtet; die Zeile „raise: …“ zeigt jede weitere Spanne. Ohne diesen Zweig kam sie im automatischen Betrieb nach „über 15 Sekunden oder
länger" oder gar nicht, weil Auswahl und Ausführung dieselbe Uhr mit einander ausschließenden Bedingungen lesen
(„Ursache").

**Die verbleibenden Sekunden sind Bauart, kein Rest des Defekts.** Der Einschub greift nur bei
`WeaponRemain > 0,5 s`, danach geht die Wiederbelebung als nächster GCD hinaus — dazwischen liegt die
Restzeit des laufenden GCD. Mit der Vorgabe `RaisePlayerFirst = aus` kann zusätzlich eine Heilung
dazwischenkommen. Eine Verkürzung darüber hinaus ist eine Entscheidung über diese Einstellung, keine
Fehlerbehebung. Daneben stehen vier Korrekturen an den Bedingungen, unter denen überhaupt
entschieden wird, wer wiederbelebt: die Hartwirk-Zweige, die Bezugsmenge der Nur-Heiler-Modi, die
Verdrahtung der Phönixfeder und deren Zieleignung.

## Ursache

`WeaponRemain` ist derselbe Wert wie `DataCenter.DefaultGCDRemain`
(`WeaponRemain` in `CustomRotation_OtherInfo.cs`). Auswahl und Ausführung messen dieselbe Größe, und ihre
Bedingungen schließen einander aus:

| Stelle | Bedingung | Schicht |
|---|---|---|
| `CustomRotation_GCD.RaiseSpell`, Zweig `RaisePlayerBySwift` | wählt Spontaneität **nur** bei `WeaponRemain <= 0.5f` | Auswahl |
| `RSCommands_Actions.DoAction` | verweigert **jede** Fähigkeit bei `0 < DefaultGCDRemain <= 0.5f`; heute im Fenster der Aktion (`ActionHelper.AbilityWindowFor`) | Ausführung |
| `RSCommands_Actions.CanDoAnAction` | dieselbe Sperre im Klick-Gate (`DefaultGCDRemain`), heute `ActionHelper.AbilityClipWindow` | Ausführung |
| `CustomRotation.Ability`, Einschiebesperre (`WeaponRemain <= 0.5f`, heute `ActionHelper.AbilityClipWindow`) | dieselbe Sperre im Fähigkeiten-Dispatcher | Auswahl |

Das Fenster ist das gemessene Fenster w vor dem GCD, ohne Messung 0,5 s (`ActionHelper.Timing`); der Zweig im
GCD-Pfad fragt weiter fest `WeaponRemain <= 0.5f`. Beide Bedingungen lesen dieselbe Uhr.

Spontaneität ist eine Fähigkeit. Ist w mindestens 0,5 s – ohne Messung genau so –, decken sich die beiden Fenster bis
auf den einzigen Punkt `DefaultGCDRemain == 0`; ist das gemessene w kleiner, passt der Zweig im Band (w, 0,5 s]. Für
w ≥ 0,5 s folgt daraus das beobachtete Verhalten vollständig:

- `> 0,5 s`: Spontaneität wird nicht einmal gewählt. `RaiseSpell` liefert `false`, der Dispatcher
  fällt durch, Heilung oder Schaden gewinnt den GCD.
- `0 – 0,5 s`: Spontaneität wird gewählt und im Vorschaufenster angezeigt — und von `DoAction`
  verworfen. In diesem Frame geschieht nichts, denn der GCD-Pfad hat mit `return act` abgebrochen.
- genau `0`: der einzige Zustand, in dem Auswahl und Ausführung zusammenpassen.

Bewegung spielt keine Rolle: Spontaneität hat keine Wirkzeit, die Wirkzeitsperre in
`ActionBasicInfo.NeedsCasting` wird gar nicht erreicht.

### Der Beleg aus dem Spiel

Der Auftraggeber hat berichtet, dass die Wiederbelebung sofort erfolgt, sobald er von automatisch
auf manuell stellt und den Toten anvisiert. Das ist ein natürliches Experiment und bestätigt die
Ursachenanalyse: `ActionTargetInfo.cs:114` (`IsManual`) lässt im manuellen Modus ein **feindliches** Ziel nur zu,
wenn es das angewählte Hauptziel ist. Wer einen Toten anvisiert, hat kein feindliches Ziel, sämtliche
Angriffsaktionen fallen aus, der GCD bleibt frei, `DefaultGCDRemain` steht auf genau `0` — der eine
Punkt, an dem beide Fenster zusammenpassen.

Im automatischen Betrieb wird jeder frei werdende GCD sofort mit einem Angriff belegt; der Nullpunkt
ist praktisch immer von laufender Aktion, Animationssperre oder Klickverzögerung überdeckt. Daher
„dauert sehr lange" statt „geht nie".

### Entstehung

Die Konstruktion war bei ihrer Einführung richtig und wurde durch eine spätere Änderung an anderer
Stelle unrichtig, ohne dass etwas fehlschlug — Parnas' *Lack of Movement*.

- `f22be318`, 10.01.2025: der Spontaneitäts-Zweig im GCD-Pfad mit `WeaponRemain <= 0.5f`. Eine
  Ausführungssperre für Fähigkeiten in diesem Fenster gab es noch nicht.
- `92f109d3`, 02.03.2026, vierzehn Monate später: die Sperre in `DoAction` kommt hinzu. Sie ist für
  sich richtig — sie verhindert, dass ein eingeschobenes oGCD den nächsten GCD verzögert — und
  entwertet dabei den Zweig von 2025.

Daraus folgt, dass die Behebung nicht die Zahl `0.5f` verschieben darf. Das reproduzierte dieselbe
Kopplung an einem anderen Punkt. Zu ersetzen ist die Zuständigkeit für das Einschieben.

## Die Regel

Der Fähigkeitenpfad zündet Spontaneität bereits für die Wiederbelebung, aber nur, wenn diese schon
als nächster GCD gemeldet ist. Das kann den Ablauf nie **starten**, weil die Meldung ihrerseits
Spontaneität voraussetzt. Ergänzt ist genau diese Lücke: Spontaneität fällt auch dann, wenn eine
Wiederbelebung ansteht und wirkbar wäre (`RaisePendingAndCastable`).

Was dabei bewusst **nicht** geschieht, ist die Lehre aus einer Regression, die im Spiel des
Auftraggebers Schaden angerichtet hat und vollständig zurückgenommen wurde (`AUDIT_LOG.md` C37):

| | Verworfener Entwurf | Geltender Entwurf |
|---|---|---|
| GCD-Pfad | meldete die Wiederbelebung als nächsten GCD | unverändert |
| Dispatcher | endete im Wiederbelebungsblock vor Heilung und Schaden | läuft normal durch |
| `nextGCD` | wurde zur Wiederbelebung umgeschrieben — mehrere hundert Fundstellen im Baum lesen ihn, darunter Schimmerschild beim Beschwörer | unverändert |
| Dauer | griff dauerhaft, solange ein Toter dalag | höchstens ein Frame je Gelegenheit, danach durch `HasSwift` gesperrt |

Die daraus folgende Regel: Wer eine Meldebedingung lockert, misst ihre Wirkung an beiden Pfaden und
zählt vorher aus, wer `nextGCD` liest.

**Warum der Zweig im richtigen Fenster läuft.** `Ability()` kehrt im Fenster vor dem GCD
(`ActionHelper.AbilityClipWindow`, ohne Messung 0,5 s) sofort zurück, und bei freiem GCD ruft `Invoke` den Fähigkeitenpfad nur für die Notfallheilung auf, die
nach den allgemeinen Sperren zurückkehrt, bevor `EmergencyAbility` gefragt wird (Konzept 07, „Die
Notfallheilung zwischen zwei Zaubern", A479). Der Zweig kann also nur außerhalb dieses Fensters
greifen — im Einschiebefenster, in dem die Ausführungssperre nicht gilt.

**Im späten Webfenster, nicht im ersten (A693).** Das erste Webfenster nach einem GCD zu verlangen (`IsLastActionGCD`,
eingeführt mit 05e109580), kostete in seinen Mitschnitten vom 10. und 11.11.2026 zweimal Zeit:
- *Ein anderes oGCD belegte das erste Fenster:* Der Weißmagier legt bei anstehender Wiederbelebung Ex Machina dorthin
  (`WHM_Reborn.EmergencyAbility`), oder Assise ging dorthin. Swiftcast kam einen GCD später, und dieser GCD war Schaden,
  der Ex Machina verbrauchte (M4 18:55, Yuweyawata 16:51: 7,6 und 6,6 s vom Tod bis zur Wiederbelebung statt rund 2 s; Yuweyawata 16:46:
  Swiftcast erst nach 5,1 s).
- *Swiftcast früh im GCD:* Zwischen Swiftcast und der Wiederbelebung im nächsten GCD lag fast ein ganzer GCD. Fünfmal
  belebte in dieser Spanne ein anderer Heiler denselben Toten sofort wieder (0,1 bis 1,1 s nach RSRs Swiftcast).
  Swiftcast verfiel dann in einem Schadenszauber, und die nächste Wiederbelebung innerhalb seiner Abklingzeit wurde voll
  gewirkt (World of Darkness 18:19:41: 8,0 s statt rund 1 s).

Der Zweig feuert jetzt im späten Webfenster (`CanLateWeave`: Rest höchstens 45 % des GCD, Webzeit reicht, keine
Animationssperre). Die Wiederbelebung kommt mit dem nächsten GCD so früh wie vorher – wann im laufenden GCD Swiftcast
fällt, ändert ihren Zeitpunkt nicht –, das erste Fenster bleibt für Ex Machina, das die Wiederbelebung dann mitnimmt,
und die Spanne, in der ein anderer zuvorkommt, schrumpft von fast einem GCD auf höchstens 45 % davon. *Gegenthese:* Ein
anderes oGCD nimmt das späte Fenster. Widerlegt: `EmergencyAbility` steht vor allen übrigen Fähigkeiten des Spielers,
der Zweig gewinnt das erste Bild im späten Fenster. *Preis:* Ein GCD mit langer Wirkzeit lässt das späte Fenster erst
nach dem Wirken offen; dort fällt Swiftcast sofort danach. Bleibt nach dem Wirken nur die Einschiebesperre – 2 s
Wirkzeit bei 2,5 s GCD (Cure II, Medica II, Jolt III) –, öffnet sich keines, und Swiftcast wartet auf den nächsten
kürzeren GCD; das galt mit dem ersten Fenster ebenso.
- *Wechselwirkungen:* Ex Machina des Weißmagiers (`WHM_Reborn`, erstes Fenster bei anstehender Wiederbelebung) und jede
  andere Fähigkeit behalten das erste Fenster; die Wiederbelebung nimmt Ex Machina mit. Belegen zwei frühe Fähigkeiten
  das Fenster so, dass die Animationssperre der zweiten über das späte Fenster reicht, setzt der GCD-Pfad Swiftcast
  selbst, sobald höchstens 0,5 s des GCD übrig sind (`RaiseSpell`); ausgeführt wird er nur oberhalb des gemessenen
  Fensters w oder am Punkt 0 („Ursache“). Ist w kleiner als 0,5 s, folgt die Wiederbelebung mit einem kurzen Versatz;
  ist w 0,5 s oder mehr, greift der Rückfall nur am Punkt 0, und die Wiederbelebung kommt einen GCD später. Beim Rotmagier geht Dualcast vor Swiftcast und
  berührt den Zweig nicht.
- *Gegenthese 1 – kein Defekt:* widerlegt an den drei Fällen mit belegtem erstem Fenster und den fünf fremden
  Sofort-Wiederbelebungen in der Spanne bis zum nächsten GCD (Mitschnitte vom 10. und 11.11.2026, „Im späten Webfenster, nicht im ersten“). Zweimal (Babil,
  M4) begann RSR erst 2 bis 3 s nach der Todeszeile, ohne Zeile im Protokoll. Das passt zur alten Regel (Schluss, nicht
  gemessen): Ein Tod nach dem ersten Webfenster wartete auf das erste Fenster nach dem nächsten GCD, also bis zu einem
  GCD. Das späte Fenster liegt im selben GCD; seither nennt die Zeile „raise: …" die Zeit je Toten.
- *Gegenthese 3 – ausgeliefert, und nichts ändert sich:* Mit „Raise with Swiftcast or Dualcast" aus greift der Zweig
  nicht, wie vorher und gewollt. Kommt ein anderer Heiler im späten Fenster zuvor, verfällt Swiftcast weiter im nächsten
  Zauber; die Spanne dafür ist nur kürzer. Was bleibt, zeigt die Zeile „raise: …" je Toten.
- *Ausgeschlossen:* Swiftcast in jedem Webfenster – er fällt dann weiter früh, und ein anderer Heiler hat fast einen GCD,
  um zuvorzukommen. Ex Machina zurückstellen – das behebt nur den Fall mit belegtem erstem Fenster und kostet dem
  Weißmagier die Mana-Ersparnis der Wiederbelebung. Swiftcast bei laufendem Status zurückhalten, bis ein weiterer Toter
  kommt – der nächste Zauber mit Wirkzeit verbraucht ihn, und RSR müsste dafür GCDs auslassen; ein weiterer Tod in den
  10 s des Status ist selten, der Ausfall von bis zu vier GCDs sicher.

**Die übrigen langen Spannen sind gewollt (A693).** In zwei Fällen seiner Mitschnitte vergingen 12,6 und 17,8 s bis
Swiftcast. *World of Darkness 18:24:* Der Leichnam lag 31 bis 36 Yalm entfernt (Positionen der Aktionszeilen), also
außerhalb der 30 Yalm der Wiederbelebung, bis der Spieler 1 s vor Swiftcast auf 23 Yalm herankam. *Cuff of the Son
19:20:* Zwei lebende Mitglieder standen bei 0 % Vorhersage („critical class" im Protokoll), RSR heilte sie über
fünf GCDs, dann folgte Swiftcast. Die Heilung eines Lebenden, der sonst stirbt, geht vor der Wiederbelebung eines
Toten (Sicherheit der Gruppe) – mit `RaisePlayerFirst` aus (Vorgabe), solange Spontaneität für die Wiederbelebung
noch nicht läuft. Läuft sie, halten die vier Heiler ihre Heil-GCDs zurück (`SwiftRaisePending`, Konzept 02), und die
Wiederbelebung nimmt den nächsten GCD; mit der Einstellung an geht sie vor jeder Heilung. Welcher Weg Spontaneität im
Fall Cuff of the Son fünf GCDs lang zurückhielt, ist unbelegt (*Offen, mit Preis*, TODO, „Spontaneität für die
Wiederbelebung, während ein Mitglied kritisch ist“: Konstruktion: Spontaneität für die Wiederbelebung fällt nicht,
solange ein Mitglied in der kritischen Klasse steht und ein Heil-GCD es retten kann; Preis: der Tote steht einen oder
mehrere GCDs später). Damit die Ursache einer Spanne, die ein Mitschnitt nicht erklärt, sichtbar wird –
außer Sicht, nicht anwählbar, in Bewegung, eine fremde Wiederbelebung –, schreibt `GetDeath` für jedes tote
Gruppenmitglied bei jedem Wechsel des Grundes eine Zeile in `DefenseTrace.log`: „raise: … dead x s, y y – Grund",
mit der Zeit seit RSR es tot sah und dem Abstand; „a candidate" heißt, es ist Ziel der Wiederbelebung. Die Zeile
gibt es nur bei einem Wechsel, sie ist nicht an jedes Bild gebunden.

**Ein totes Mitglied ist kein Gegner** (A765). Upstream (bd9c156b0) schließt einen Toten aus, den `IsEnemy` als Gegner
meldet: Das Spiel ließe Blizzard auf ihn zu (`CanUseActionOnTarget`). Ob jemand zur eigenen Gruppe oder Allianz
gehört, liefert das Spiel als Tatsache. Ein solches Mitglied ist nie Gegner, und `GetDeath` fragt `IsEnemy` nur noch
für andere. *Preis:* keiner. Ein Gegner, der zugleich Mitglied ist, kommt im PvE nicht vor.

**Ein Toter in Bewegung, einmal je Bild** (A788). `GetDeath` schließt einen Toten aus, der sich noch bewegt
(`IsTargetMoving`, Upstream). Diese Prüfung vergleicht die Position mit der beim letzten Aufruf und speichert sie
dabei. `GetDeath` läuft je Bild mehrmals: für die Gruppe, die Allianz, die Spieler außerhalb von Inhalten und die
Zielwahl der Wiederbelebung (`TargetType.Death`). Nur der erste Aufruf im Bild sah die Bewegung; jeder weitere
verglich mit der Position, die der erste gerade gespeichert hatte, und sah Stillstand. Die Zeile im Protokoll fragte
die Prüfung für ihre Begründung ein zweites Mal und schrieb deshalb „an enemy“ statt „moving“.
- *Am Protokoll vom 14.11.2026 (Stand 57f3f5455, mit A765):* In Goldklamm und Fülle des Todes stand „an enemy“
  15-mal bei Toten der eigenen Gruppe, den Spieler selbst eingeschlossen, für die `GetDeath` `IsEnemy` gar nicht mehr fragt. Bei einem Toten wechselte
  es binnen 0,7 s nach dem Tod viermal mit „a candidate“: der Körper glitt noch.
- *Widerruf (C195):* Das Flackern vom 13.11.2026, das A765 als Antwort von `IsEnemy` las, ist so nicht belegt. Es kann
  ebenso diese Bewegung gewesen sein. Die Behebung aus A765 bleibt, weil sie ohne Preis ist; ihr Beleg entfällt.
- *Regel:* Die Prüfung antwortet für ein Raster von 75 ms einmal und vergleicht mit der Position vom Beginn des Rasters
  (Upstream c79f584a5, 26.11.2026; der Fork hielt die Antwort vorher je Bild, `DataCenter.FrameCacheMs`). Jeder Aufruf im
  selben Bild bekommt damit dieselbe Antwort, wie A788 verlangt, und die Schwelle von 0,01 Yalm gilt für eine feste
  Zeit statt für ein Bild: Bei 144 Bildern je Sekunde las die Fassung je Bild erst ab 1,4 Yalm/s Bewegung, das Raster ab
  0,13 Yalm/s, unabhängig von der Bildrate. Übernommen (A983). `GetDeath` wertet jede Bedingung einmal aus und begründet
  mit demselben Wert.
- *Im Kampf:* Ein Toter, dessen Körper noch gleitet, ist in allen Wegen des Bildes gleich ausgeschlossen; die
  Wiederbelebung beginnt, sobald er liegt. Bisher konnte die Zielwahl ihn im selben Bild als Ziel nehmen, während die
  Gruppenliste ihn ausschloss. Die Zeile nennt den wahren Grund.
- *Gegenthese (ausgeliefert, und nichts ändert sich):* Gleitet ein Körper nur Bruchteile einer Sekunde, verschiebt das
  die Wiederbelebung höchstens um diese Zeit. Dafür trägt die Zeile jetzt den richtigen Grund, und eine längere
  Bewegung wird erkennbar.

**Warum er nichts verdrängt.** Nach ihm steht in `EmergencyAbility` nur ein Zweig: Second Wind für Nahkämpfer und
physische Fernkämpfer bei Doom-Status. Für einen Rezzer ist dort
nichts, was ausfallen könnte. Verbraucht wird ein Einschiebefenster, einmal je Gelegenheit.

**Der Zielüberschreibungs-Fallstrick.** Wiederbelebungsaktionen führen keinen eigenen Zieltyp, sie
sind nur `IsFriendly`; ihr Ziel stammt aus `TargetType.Death`, das ausschließlich der GCD-Pfad setzt.
Eine Wirkbarkeitsprüfung im Fähigkeitenpfad ohne diese Überschreibung durchsucht die falsche Menge —
und `CanUse` weist als Nebenwirkung `Target` zu, ließe die Aktion also auf ein fremdes Ziel zeigen.
`RaisePendingAndCastable` setzt die Überschreibung selbst und stellt den vorherigen Wert wieder her,
statt ihn zu löschen, weil der Fähigkeiten-Dispatcher eigene Überschreibungen um seine Zweige legt.

Für **Gegenstände** gilt das Umgekehrte: `BaseItem` liest `DataCenter.DeathTarget` in `CanUse` wie in
`Use` unmittelbar und kennt das Überschreibungssystem nicht. Eine Überschreibung um den Federzweig
wirkte deshalb nichts und täuschte eine Zielwahl vor, die nicht stattfindet; sie ist entfernt.

## Anwendungsfälle

Die Erhebung folgt den Größen, die den Pfad tatsächlich steuern. Jede Zelle ist am Quelltext belegt;
wo eine Aussage nicht entscheidbar war, steht das ausdrücklich dabei.

### Die zwei Einhängepunkte

Der Wiederbelebungsblock existiert **zweimal**, und eine Einstellung entscheidet, welcher läuft:

| `RaisePlayerFirst` | Ort | Was davor gewinnt |
|---|---|---|
| an | `CustomRotation.GCD`, Zweig nach `ProvokeGCD` | Notfall, Unterbrechung, Reinigung, Provokation |
| **aus (Vorgabe)** | `CustomRotation.GCD`, Zweig nach `DefenseSingleGCD`, vor `GeneralGCD` | zusätzlich `MoveForwardGCD`, **die gesamte Heilung** und die Flächen- und Einzelziel-Verteidigung |

Mit der Vorgabe steht die Wiederbelebung hinter jeder Heilung, außer Spontaneität läuft schon für sie (Abschnitt
„Die Regel“, lange Spannen). Das ist die dokumentierte Bedeutung
der Einstellung und kein Defekt — es erklärt aber, warum ihre Wahl das beobachtete Verhalten stark
verändert.

### Zustand von Spontaneität

| Zustand | Weg | Ergebnis |
|---|---|---|
| läuft (`HasSwift`), Einstellung an | Stufe (A) in `RaiseSpell` | Wiederbelebung sofort, ohne Wirkzeit |
| läuft, Einstellung aus | Stufe (A) über `RunningSwiftGoesToRaise` | erst die nächsten Zauber; die Wiederbelebung nur im letzten GCD, bevor der Status abliefe |
| bereit, Einstellung an | Einschiebefenster (`EmergencyAbility`) | zündet, danach Fall 1 |
| in Erholung, Einstellung an | Hartwirk-Zweig | Hartwirk, **nur im Stehen** — Stufe (C) verlangt `!IsMoving` |
| bereit, Einstellung aus | Hartwirk-Zweig über `!SwiftcastComingForRaise` | Hartwirk im Stehen |
| `NoHardCast` **und** Einstellung aus | keiner | keine Wiederbelebung — beide Wege bewusst abgeschaltet, kein Defekt |

Der Rotmagier fällt aus der Reihe: Dualcast steht in `StatusHelper.SwiftcastStatus`, also ist
`HasSwift` nach jedem hartgewirkten Zauber wahr und Stufe (A) greift mit eingeschalteter Einstellung ohnehin; mit ausgeschalteter
nimmt der nächste Zauber das Dualcast, und Verraise kommt mit einem späteren (Regel unter dieser Tabelle). Hartgewirkt wird Verraise nie: Es
verlangt Dualcast (`ModifyVerraisePvE`, `StatusNeed`).

Rotmagier und Beschwörer halten ihre GCD-Heilung bei laufendem Swiftcast oder Dualcast für die Wiederbelebung nicht
zurück; die Sperre `SwiftRaisePending` haben nur die vier Heiler (Konzept 02). Gerade wenn sie wiederbeleben, ist der
Heiler meist tot, und ihre GCD-Heilung geht, „wenn kein anderer Heiler lebt oder ein Mitglied in der kritischen Klasse
steht“ (Konzept 02). Mit `RaisePlayerFirst` aus nimmt dann Vercure oder Physick den Status, und Verraise braucht
einen weiteren hartgewirkten Zauber, Resurrection wirkt 8 s oder wartet auf Swiftcast (*Offen, mit Preis*, TODO,
„Wiederbelebung: laufendes Swiftcast oder Dualcast geht bei Rotmagier und Beschwörer an die Heilung“: Konstruktion:
läuft Swiftcast oder Dualcast für eine Wiederbelebung, nimmt sie den nächsten GCD bei jedem Job, der wiederbelebt;
Preis: die Heilung kommt einen GCD später).

**Mit der Einstellung aus geht ein laufender Swiftcast oder Dualcast erst dann in die Wiederbelebung, wenn er sonst
ungenutzt abliefe** (seine Vorgabe, 03.11.2026: „bevor was verschwendet wird, ist es zu nutzen. das haben wir auch bei
heilungen, wo diese innerhalb eines zeitfensters zu nutzen sind. siehe glockenspiel oder den smn gruppenheal"; A504).
- *Regel:* `CustomRotation.RunningSwiftGoesToRaise`. Mit der Einstellung an immer. Aus nur, wenn der Status vor dem
  übernächsten GCD endet (Restzeit unter `WeaponRemain + WeaponTotal`), der nächste GCD also seine letzte Gelegenheit
  ist. Vorher nehmen ihn die nächsten Zauber für Schaden oder Heilung. Der Text der Einstellung sagt beides.
- *Warum:* Stufe (A) verbrauchte einen laufenden Status ohne Blick auf die Einstellung (A402).
  - Im Kampf: Ein Beschwörer mit „Swiftcast for movement uptime" drückt Swiftcast im Laufen für Slipstream, im selben
    Moment fällt ein Mitglied. Ohne die Regel ginge Resurrection sofort, und Slipstream fiele im Laufen aus. Mit ihr geht
    Slipstream, und Resurrection folgt im Stehen.
  - Den Status ganz von der Wiederbelebung fernzuhalten, verschwendete ihn, wo ihn kein Zauber mehr nimmt. Das ist
    etwa im Demi-Abschnitt des Beschwörers der Fall, dessen GCDs Sofortzauber sind.
- *Die Swiftcast-Sperre der Heiler* („Swiftcast restriction", ab Werk an, `SwiftRaisePending` in den vier
  Reborn-Heilern) hält die anderen GCDs nur zurück, solange die Wiederbelebung den laufenden Status auch nimmt. Drückt
  ein Heiler mit der Einstellung aus Swiftcast bei einem Toten von Hand, nimmt ihn sein nächster Zauber, oder im letzten
  GCD die Wiederbelebung, statt dass er bis zu 10 s ohne GCD steht und der Status verfällt.
- *Mit der Einstellung an* (Voreinstellung, seine Spielweise) ändert sich nichts.
- *Grenze:* Die letzte Gelegenheit ist an der GCD-Länge geschätzt. Wirkt der nächste Zauber länger als ein GCD, kann
  der Status trotzdem ablaufen. Und die Wiederbelebung kann ihn einen GCD früher nehmen, als ein Zauber es gekonnt
  hätte. Beides kostet höchstens einen Sofortzauber.

**Swiftcast auf die Wiederbelebung entscheidet nur „Raise with Swiftcast or Dualcast" (A402).** Ihr Text sagt (A504):
aus drückt RSR Swiftcast nie für eine Wiederbelebung, und ein laufender Status geht an die nächsten Zauber, in die
Wiederbelebung nur, bevor er ungenutzt abliefe („Zustand von Spontaneität“). Der allgemeine Zweig der Magier, der
Swiftcast auf jeden Zauber ab 5 s Wirkzeit legt (`CustomRotation.EmergencyAbility`; Resurrection und Verraise sind
solche Zauber), nimmt die eigene Wiederbelebung nur bei eingeschalteter Einstellung. Eine eigene Option des Beschwörers
dafür gibt es in `SMN_Reborn` nicht – die Einstellung gilt je Job; eine solche Option änderte ausgeschaltet nichts, weil
der zentrale Weg dann trotzdem Swiftcast nahm.
Upstream entfernte die Option in 7.5.7.14 ebenfalls (df7215872), liest die Einstellung aber in `SMN_Reborn` ein zweites
Mal: Swiftcast, sobald Resurrection der nächste GCD ist, ohne die Bedingung des zentralen Wegs, dass gerade ein GCD
fiel. Der Fork übernimmt diese Zeile nicht. Sie wählt dieselbe Aktion in derselben Lage; anders wäre sie nur im zweiten
Webfenster, wenn das erste schon belegt war – und im Notfalldurchlauf des Beschwörers steht vor dem zentralen Weg nur
noch Swiftcast für die Bewegung, also dieselbe Aktion. Eine Lücke im zentralen Weg wäre eine für jeden Wiederbeleber
und gehört dorthin, nicht in eine Rotation.

**Swiftcast bleibt für die Wiederbelebung bereit** (seine Vorgabe, 03.11.2026: „schaden wird häufiger generiert als
rezz, also muss verhindert werden, dass swiftcast für rezz nicht bereitsteht, außer spieler will explizit nicht mit
swiftcast rezzen"; A503).
- *Regel:* Ist die Wiederbelebung des Jobs gelernt, Swiftcast gelernt und „Raise with Swiftcast or Dualcast" an, ist
  Swiftcast für sie zurückgelegt (`CustomRotation.SwiftcastKeptForRaise`). Schaden nimmt ihn nur, wo
  `SwiftcastForDamage` es erlaubt: ohne Rücklage, oder wo der Spieler es ausdrücklich wählt.
- *Ausdrückliche Wahl:* die Einstellung aus (seine Ausnahme), oder ein Schadensschalter der Rotation, den der Spieler
  einschaltet – Rotmagier „Use Swiftcast for damage" (A503), Beschwörer „Swiftcast for movement uptime" und die
  Swiftcast-Schalter auf Garuda und Ruby (Upstreams). Alle sind ab Werk aus, und ihr Text nennt den Preis. Den
  eingeschalteten Schalter als ausdrückliche Wahl zu werten, ist meine Ableitung (CLAUDE.md, „Spielweise"). Grund: Die
  Einstellung allein trennt beim Rotmagier Swiftcast nicht von Dualcast; wer sie für Schaden ausschaltet, verlöre auch
  laut ihrem Text die Wiederbelebung mit Dualcast.
- *Leser:*
  - der allgemeine Zweig der Magier: Swiftcast auf einen Zauber ab 5 s Wirkzeit, der nicht die Wiederbelebung ist,
    beim Rotmagier Verthunder III und Veraero III (Spielblatt: 5,0 s);
  - Occult Comet;
  - der Swiftcast im Burst des Rotmagiers;
  - die Prüfung des Rotmagiers vor Enchanted Reprise in Bewegung: Ein zurückgelegter Swiftcast zählt dort nicht als
    verfügbarer Sofortzauber, sonst bliebe der Rotmagier im Laufen ohne GCD.
- *Ohne Wiederbelebung* gibt es nichts zurückzulegen: Schwarzmagier, Piktomant, jeder Job unter der Stufe seiner
  Wiederbelebung, auch synchronisiert. Die Reborn-Heiler nehmen Swiftcast nur für die Wiederbelebung.
- *Fremde Rotationen* (A936; seine Präzisierung vom 19.11.2026: bearbeitbar, wo mit dem Fork verträglich, ohne
  inhaltliche Entscheidung von ihm). Seine Regel gilt für jeden Job, der mit Swiftcast wiederbelebt; ein Schalter für
  anderes ist erlaubt, wenn er ihn selbst einschaltet, ab Werk aus. Gemessen:
  - `BeirutaAST`, `BeirutaSGE`, `BeirutaWHM`: „[Movement] Use Swiftcast“ kam eingeschaltet, im Laufen auch für
    Schadenszauber; ihre eigene Rücklage hält Swiftcast nur, solange schon jemand tot ist. Jetzt ab Werk aus; der Text
    bleibt.
  - `ChurinSMN`: Swiftcast auf Ruby Ruin und Ruby Outburst unterhalb von Ruby Rite kam eingeschaltet. Jetzt ab Werk aus.
  - `BeirutaRDM`: Swiftcast ohne Schalter im Burst, für die Fenster von Fleche und Contre Sixte, im Laufen und als
    Füller. Jetzt nur, wo die zentrale Rücklage ihn freigibt (`SwiftcastForDamage`: „Raise with Swiftcast or
    Dualcast“ aus oder unter der Stufe von Verraise). Acceleration bleibt in allen diesen Wegen.
  - `BeirutaSCH`: ab Werk Swiftcast nur für Wiederbelebung und im Laufen für Schilde (Deployment, Succor), Schaden nur
    mit eigenem Schalter, ab Werk aus – verträglich, unverändert. `BeirutaPCT` wiederbelebt nicht.
  Im Kampf: Stirbt jemand, hat der Heiler oder Rotmagier dieser Rotationen Swiftcast bereit, statt ihn für einen Glare
  oder ein Verthunder im Laufen verbraucht zu haben; der Preis ist der Schaden dieser Sofortzauber.
- *Verworfen:*
  - eine Sperre in der Swiftcast-Aktion selbst (`ActionCheck`): Sie fängt jeden Aufrufer, auch fremde Rotationen, sperrt
    aber auch die eingeschalteten Schadensschalter, deren Text dann etwas verspricht, das nie geschieht. Und sie müsste
    die Wiederbelebungswege erkennen, ohne ihren Aufrufer zu kennen – ein Fehler dort kostet die schnelle
    Wiederbelebung;
  - eine neue zentrale Einstellung neben „Raise with Swiftcast or Dualcast": Sie sagte dasselbe zweimal.

**Was Swiftcast dem Rotmagier an Schaden bringt, gegen die schnellere Wiederbelebung** (seine Frage, 03.11.2026, für
einen langen Savage-Kampf). Werte aus den Spielblättern (xivapi, 03.11.2026), Schätzungen gekennzeichnet:
- *Swiftcast:* 60 s, ab Stufe 94 40 s (Eigenschaft 644 „Enhanced Swiftcast", Magier und Heiler).
- *Was er im Fork tut:* `RDM_Reborn` setzt ihn auf Verthunder oder Veraero III, wenn sonst Jolt III hartgewirkt würde.
  Der Swiftcast-Zauber gibt kein Dualcast. Belegt ist das nur mittelbar (Werkzeugquelle): WrathCombo d9c63e468,
  27.10.2026, setzt im Opener nach dem Swiftcast-Zauber sofort Acceleration, was mit laufendem Dualcast verschenkt wäre.
  Der Wirktext von Dualcast („upon casting any spell with a cast time") lässt es offen. Im Ergebnis ersetzt ein Swiftcast
  einen Jolt III (360 Potenz, 2+2 Mana) durch Verthunder oder Veraero III (440 Potenz, 6 Mana, 50 % Chance auf
  Verfire oder Verstone).
- *Gewinn je Swiftcast (Schätzung):*
  - direkt +80 Potenz;
  - +2 Mana, rund +40 Potenz-Äquivalent. Die Nahkampffolge bringt rund 1500 Potenz mehr als Füllzauber in derselben
    Zeit und kostet netto rund 73 Mana: 100 Mana Kosten, 27 zurück durch Verflare, Scorch und Resolution. Das sind rund
    20 Potenz je Mana;
  - aus der Chance auf Verfire oder Verstone rund +20.
  - Zusammen rund 140 Potenz alle 40 s, etwa 1 bis 1,5 % des eigenen Schadens (Schätzung über rund 260 Potenz je
    Sekunde für den Rotmagier). In einem Savage-Kampf von zehn Minuten sind das rund 15 Einsätze, zusammen etwa 2100
    Potenz – rund acht Sekunden Rotmagier-Schaden, der Kampf endet etwa eine Sekunde früher (Schätzung: Der Rotmagier
    trägt rund ein Siebtel des Gruppenschadens).
  - The Balance nennt einen zweiten Zweck, die Ausrichtung von Fleche, Contre Sixte und Embolden ohne Drift. Den nutzt
    `RDM_Reborn` nicht; er zählt hier nicht.
- *Wiederbelebung mit zurückgelegtem Swiftcast:* Swiftcast im nächsten Webfenster, Verraise im nächsten GCD, auch im
  Laufen. Zwei Tote hintereinander gehen mit Dualcast und Swiftcast in zwei GCDs (The Balance: „raise multiple people
  back-to-back with Dualcast and Swiftcast").
- *Wiederbelebung ohne Swiftcast* (er klingt im Mittel noch 20 s ab):
  - im Stehen sofort, wenn Dualcast gerade läuft (nach jedem hartgewirkten Zauber), sonst einen GCD später, rund 2,5 s
    (Jolt III 2 s Wirkzeit, dann Verraise mit Dualcast);
  - ohne Gegner für Jolt – zwischen zwei Rudeln, der Boss nicht anvisierbar – über Vercure auf dich selbst (2 s, kein
    Gegner nötig, auch bei voller LP), dann Verraise mit Dualcast (A615, BossMods Magier-KI ebenso). Vercure geht über den
    Hartwirk-Zweig, also nur, wo „Hard-cast raise" einen Hartwirk erlaubt, und nur im Stehen;
  - jede weitere Wiederbelebung einen GCD später;
  - im Laufen nur mit schon laufendem Dualcast, sonst erst, wenn der Rotmagier 2 s stehen kann: Acceleration gilt nur für Verthunder III, Veraero III und
    Impact (Wirktext), nicht für Verraise, und Verraise selbst wirkt 10 s.
- *Bilanz:*
  - Der Schaden entscheidet nur einen Kampf, der den Enrage um weniger als etwa eine Sekunde verfehlt.
  - Die Wiederbelebung entscheidet bei jedem Fast-Wipe, ob der Heiler vor dem nächsten Raidwide wieder steht. Gerade in
    einem Fast-Wipe läuft meist eine Mechanik mit Bewegung, und dann ist der Unterschied nicht 2,5 s, sondern die ganze
    Laufzeit.
  - Ein Wipe kostet den ganzen Versuch. Auch bei einer kleinen Wahrscheinlichkeit, dass die Sekunden ihn entscheiden,
    wiegt das schwerer als eine Sekunde frühere Kampfzeit.
  - Ergebnis: Für seine Regel überwiegt die Bereitschaft klar. Der Schalter bleibt für Spieler, die Schaden vorziehen.

**Hartwirken wartet nur auf eine Spontaneität, die auch kommt** (A54, A84, A86). Die Modi stehen in
`CustomRotation.TryRaise` und fragen zwei verschiedene Dinge:

- `HardCastNormal` und `HardCastOnlyHealer` fragen über `SwiftcastComingForRaise`, ob die Rotation Spontaneität noch für
  diese Wiederbelebung ausgeben wird: Einstellung an, Swiftcast gelernt und bereit. Nur wenn nicht, wird hartgewirkt.
- `HardCastSwiftCooldown` und `HardCastOnlyHealerSwiftCooldown` wägen ab, ob die Wirkzeit kürzer ist als die Wartezeit
  auf Spontaneität (`HardCastBeatsWaitingForSwiftcast`); ist die Einstellung aus oder Swiftcast nicht gelernt, kommt
  nichts, worauf zu warten wäre, und es wird hartgewirkt.

Im Kampf: Mit „Raise with Swiftcast or Dualcast" aus zündet die Rotation Spontaneität für die Wiederbelebung nie – für
einen Heiler sind die beiden anderen Zünder auf `JobRole.RangedMagical` eingeschränkt –, die Erholung tritt nie ein.
Hinge das Hartwirken an `SwiftcastPvE.Cooldown.IsCoolingDown`, würde niemand wiederbelebt; der Text der Einstellung
sagt zu, Spontaneität nicht *dafür* zu verwenden, nicht, das Wiederbeleben einzustellen. Mit der Einstellung an – der
Vorgabe – ändert sich nichts.

Verworfen ist `!SwiftcastComingForRaise` in allen Modi: Es hätte in den beiden Abwägungsmodi sofort hartgewirkt, sobald
Spontaneität in Erholung ist, und damit genau die Abwägung entfernt, die dem Wahlwert seinen Namen gibt.

### `HardCastRaiseType`

| Wert | Optionstext | Code prüft | Bewertung |
|---|---|---|---|
| `NoHardCast` | nicht hart wirken | kein Zweig | stimmig |
| `HardCastNormal` | „while Swiftcast is on cooldown" | „kommt Spontaneität noch" | weicht ab: hartgewirkt auch bei bereitem Swiftcast, wenn „Raise with Swiftcast or Dualcast" aus oder Swiftcast nicht gelernt ist |
| `HardCastSwiftCooldown` | „… and cooldown is higher than raise cast time" | die Abwägung; ohne kommenden Swiftcast keine | weicht ab wie oben |
| `HardCastOnlyHealer` | „while Swiftcast is on cooldown and other **healers** are dead" | Reservierung und Heiler-Bedingung | weicht ab wie oben |
| `HardCastOnlyHealerSwiftCooldown` | beides, ebenfalls „healers" | beides | weicht ab wie oben |

Das Verhalten ist im Kampf richtig (Abschnitt „Die Regel“, „Hartwirken wartet nur auf eine Spontaneität, die auch
kommt“): Mit der Einstellung aus kommt Swiftcast für die Wiederbelebung nie, und an seiner Abklingzeit zu hängen hieße,
niemanden aufzuheben. Der Text sagt es nicht, und seine Vorgabe verlangt, die Regeln der Einstellungstexte einzuhalten
(*Offen, mit Preis*, TODO, „Hartwirk-Modi: Text sagt „while Swiftcast is on cooldown"“: Konstruktion: der Text der
vier Modi nennt den Fall „or always when ‘Raise with Swiftcast or Dualcast’ is off or Swiftcast is not learned“; Preis:
keiner im Kampf).

Die Reservierung ist in allen vier Hartwirk-Modi geprüft (A84).

**Keine Rotation entscheidet daneben selbst über das Hartwirken (A401).** Der Weißmagier gab mit Thin Air und
gesetztem Wiederbelebungs-Flag in `GeneralGCD` das Ergebnis seines `RaiseGCD` zurück: Er wirkte Raise acht Sekunden
lang hart, auch unter `NoHardCast` und unter den beiden Heiler-Modi mit lebendem zweitem Heiler, und konnte er es
nicht wirken, weil er lief, wählte er gar keinen GCD – kein Dia, keine Lilie in der Bewegung. Thin Air macht die
Wiederbelebung frei von MP, nicht frei von Wirkzeit; ob hart gewirkt wird, beantwortet allein dieser Pfad, und er
läuft vor `GeneralGCD`. Der Zweig ist entfernt. `BeirutaWHM` (fremde Rotation) trägt denselben Zweig; erfasst, nicht
geändert.

**Der zweite Halbsatz zählt Heiler, nicht Rezzer — Vorgabe des Auftraggebers.** Die weitere Menge
hätte das Hartwirken zurückgehalten, weil ein Beschwörer lebt, also aufgrund einer Annahme darüber,
was ein fremder Spieler mit einer Leiche tun wird. Im Kampf ist das der Unterschied, ob der Tote in
der Achtergruppe jetzt aufsteht oder auf jemand anderen wartet. Seine Anweisung ist der Optionstext:
Diese Modi warten auf Heiler und auf sonst niemanden. Die Stufenprüfung bleibt in beiden Fällen — ein
Heiler unterhalb der Wiederbelebungsstufe hat nichts, worauf zu warten wäre.

**Die Feder behält die weite Menge**, weil seine Vorgabe dort die umgekehrte ist und ausdrücklich
vom Rezzer spricht: Eine Phönixfeder fliegt, wenn niemand mehr überhaupt wiederbeleben kann.

**Die Reservierung fragt zusätzlich, ob Spontaneität dem Spieler überhaupt zur Verfügung steht.**
`IsCoolingDown` liest den Recast-Zeitgeber, und eine Aktion, die der Spieler nicht wirken kann, hat
keinen laufenden. Ohne eine Stufenprüfung meldete der Ausdruck für jeden Rezzer unterhalb der
Spontaneitätsstufe — auch für den gesynchten in älterem Inhalt — dauerhaft „Spontaneität ist bereit",
schloss damit jeden Hartwirk-Zweig, während der Spontaneitätspfad an `CanUse` scheiterte: **niemand
wurde wiederbelebt.** Die Wiederbelebung kommt im Stufenaufstieg deutlich vor der Spontaneität, die
Lücke ist also eine ganze Stufenspanne und kein Randfall. `SwiftcastComingForRaise` und
`HardCastBeatsWaitingForSwiftcast` prüfen deshalb `EnoughLevel` mit; auf voller Stufe ändert das
nichts (A86).

### Die Bezugsmenge: wer gilt als lebender Rezzer

`HardCastOnlyHealer` und `HardCastOnlyHealerSwiftCooldown` bauten zwei Mengen toter beziehungsweise
vorhandener **Heiler der eigenen Gruppe** und verglichen deren Größe. Die gemeinte Frage ist eine
andere: Hartwirken kostet acht Sekunden GCD und lohnt nur, wenn es sonst niemand übernehmen kann.

| | gilt |
|---|---|
| Wer zählt | **Hartwirken: nur Heiler** (seine Vorgabe; Begründung unter `HardCastRaiseType`) · **Feder: Rezzer** — Heiler, Beschwörer, Rotmagier |
| Stufe | geprüft: ein Rotmagier unter 64 hat Verraise nicht |
| Bezugsmenge | die Menge, aus der das Ziel stammen darf — also nach `RaiseType` |
| Einzelheiler, solo | niemand sonst da → Hartwirken ist genau richtig |
| Frage | „niemand außer mir", kein Größenvergleich zweier Mengen (der beim Einzelheiler 0 gegen 0 verglich und nie hartwirkte) |

Beide Fragen — die des Hartwirkens und die der Feder — laufen über
`DataCenter.AnyLivingRaiser(excludeSelf, healersOnly)`: dieselbe Bezugsmenge und dieselbe Stufenprüfung; die beiden
Parameter tragen die beiden echten Unterschiede. Die Feder fragt „kann das niemand richtig", zählt jeden Rezzer und den
Spieler mit, weil ein lebender Rezzer statt ihrer den Zauber wirkt. Die Nur-Heiler-Modi fragen „kann es außer mir ein
Heiler" (`excludeSelf` und `healersOnly`, `CustomRotation_GCD`), und dort ist der Spieler der Entscheidende.

Die Bezugsmenge folgt `RaiseType`. Bei `PartyOnly` und `PartyHealersOnly` bleibt es die Gruppe. Unter
den Allianzmodi, `All` und `AllOutOfDuty` („Raise All.") zählt die Allianz mit, weil die anderen Allianzen echte
Gruppen mit eigenen Rezzern sind: Solange dort einer lebt, ist die Wiederbelebung deren Sache; lebt keiner mehr, ist
Hartwirken oder die Feder der einzige Weg, dass dort jemand hochkommt. Fremde in der offenen Welt zählen nie — sie
sind keine Reserve, und sie mitzuzählen blockierte beides praktisch immer. Upstream führt sie seit 7.5.7.5 in einer
eigenen Liste (`TargetUpdater._outOfDutyPlayers`, A332).

**Die Stufe gehört zur Rezzereigenschaft.** `CanRaise()` prüft sie für den Spieler, `AnyLivingRaiser` für jedes
Mitglied: 12 für Heiler und Beschwörer, 64 für den Rotmagier. Ohne sie zählte ein Rotmagier unter 64 — jeder
stufensynchronisierte Durchgang durch ältere Inhalte — als lebender Rezzer und hielte die Feder zurück, die dort der
einzige Weg ist. Beide Stellen teilen sich
dieselben zwei Stufen aus dem Aktionsblatt (`DataCenter.RaiseLevel`, `VerraiseLevel` über `LevelOf`; heute 12 und 64); das ist die Konstruktion, die nicht wieder auseinanderläuft. Die Stufe
eines Gruppenmitglieds stammt aus `ICharacter.Level`. Dass der Wert in einem synchronisierten Inhalt
die synchronisierte Stufe meldet, setzt WrathCombo voraus: Es zählt den Spieler nur dann als Teilnehmer
einer FATE, wenn `LocalPlayer.Level` höchstens deren Höchststufe ist (`InFATE`) — ein anderes Werkzeug,
keine Spielquelle. Meldete er die wahre Stufe, zählte ein unterstufiger Rezzer weiter als lebender
Rezzer; die Prüfung wirkte dann nicht, schlechter als ohne sie wäre es nicht.

### Die Phönixfeder

Verdrahtet im Fähigkeitenpfad (`CustomRotation.Ability`, nach `UseHpPotion`), hinter der Heilung und vor den
Angriffsfähigkeiten: Jemanden am Leben zu halten geht vor. Im GCD-Pfad fragt `CustomRotation.TryRaise` die Feder als
Letztes, wenn weder Spontaneität noch Hartwirken die Wiederbelebung bringt (Upstream c79f584a5, 26.11.2026). Die Ausführungssperre schluckt sie nicht, weil diese auf
`nextAction is BaseAction` prüft und ein Gegenstand keiner ist.

**Die Feder wirkt 8 s und teilt ihre Wiederverwendung mit allen Arzneien** (Spieldaten, xivapi, 26.10.2026: Item 4570
`CastTimeSeconds` 8, `Cooldowns` 360, Aktion 43336 Abklinggruppe 59, Reichweite 15 Yalm, UI-Kategorie „Medicine"; die
Abklinggruppe teilt sie mit allen Arzneien, Konzept 03, „Eine Wiederverwendung für alle Arzneien“). Seit Patch 7.3 ist
sie im Kampf in Inhalten für vier Spieler und in der offenen Welt erlaubt, reicht 15 statt 5 Yalm und belebt auch
Spieler außerhalb der Gruppe (Fan-Wiki consolegameswiki, mein-mmo; kein offizieller Text gesichtet), nicht in Prüfungen
und Raids für acht. Dass 7.3 die Wirkzeit einführte, ist nicht belegt; eine der Quellen nennt sie unverändert. Im Kampf
zählt sie erst, seit die Feder dort erlaubt ist.

Daraus folgen vier Regeln (A372), alle in `PhoenixDownItem` und `UseHpPotion`, für jede Rolle gleich:
- *Nicht in Bewegung.* Bewegung bricht eine Wirkzeit ab, und RSR fragte die Feder in jedem Bild erneut an; die Feder wartet, bis er steht (`DataCenter.IsMoving`).
- *Nicht in einen Tankbuster auf ihn.* Während der 8 s geht keine seiner Aktionen hinaus, auch keine Minderung. Landet
  ein Tankbuster auf ihm innerhalb der Wirkzeit und der gemessenen Laufzeit einer Anfrage – ein Tankbuster-Cast auf ihn
  oder der nächste nach `TankbusterForecast.NextOnPlayerIn` (Vorhersage von BossModReborn, sonst der Abstand der
  Tankbuster in diesem Kampf) –, wartet sie bis nach dem Treffer. Flächentreffer bremsen sie nicht: Sie sind meist
  überlebbar, und gegen anhaltenden Schaden misst die nächste Regel.
- *Nicht, wenn er vorher fällt.* Sagt die sich selbst korrigierende Vorhersage (`GetCorrectedTTK`), dass er vor dem Ende
  der Wirkzeit fällt, wartet sie; seine Abwehr und sein Trank gehen dann zuerst.
- *Vor dem Heiltrank.* Ein Trank sperrt die Feder für seine 75 s, die Feder sperrt Tränke für 360 s. Steht eine
  Wiederbelebung mit der Feder an und überlebt er ihre Wirkzeit, wartet der Heiltrank; kommt ein Tankbuster auf ihn (Cast
  auf ihn oder Vorhersage von BossModReborn, die ihn trifft), geht der Trank weiter, wie ihn der Notfallzweig auch dann
  nähme.

Jede Wartezeit schreibt `DefenseTrace.log` mit ihrem Grund, einmal je Wechsel. *Ausgeschlossen:* Die Tinktur im Burst
bleibt ohne Regel. Sie sperrt die Feder für 300 s, aber ab Werk nur in High-End-Inhalten („Tincture usage"), wo die Feder
im Kampf ohnehin nicht geht; wer sie überall erlaubt, hat das gewählt. Die Stelle im Fähigkeitenpfad bleibt: Die
Wirkzeit verschiebt den nächsten GCD um ihre Länge, und eine Wiederbelebung, wenn niemand sonst sie kann, ist das wert.

Die Bedingung steht in `PhoenixDownItem.CanUseThis` und entspricht der Vorgabe des Auftraggebers: Lebt in der Bezugsmenge kein Rezzer mehr, wirft, wer eine Feder hat. Das
Inhaltsverbot braucht keine eigene Prüfung — `BaseItem.CanUse` fragt den Spielclient über
`GetActionStatus`, und ein Inhalt, der Gegenstände verbietet, lehnt dort ab.

**Zieleignung.** Die Frage „darf diese Feder auf diesen Leichnam" wird an den Spielclient gestellt:
`GetActionStatus(ActionType.Item, 4570, Ziel)` muss genau `0` liefern. Damit beantwortet das Spiel
Reichweite, Sichtlinie, Wiederbelebbarkeit des Ziels, Inhaltsverbot und einen bereits laufenden
Wiederbelebungsstatus in einer einzigen Frage. Sie ersetzt `ObjectHelper.CanBeRaised`, also
`CanUseActionOnTarget` gegen den **Zauber** Wiederbelebung — eine Aktionsfrage an der Stelle einer
Zielfrage, und ausgerechnet für die Jobs, die eine Feder tragen, eine Frage nach einem Zauber, den
sie nicht besitzen. Dass diese Prüfung nicht blockierte, ist aus der Beobachtung des Auftraggebers
belegt: Er erlebt Wiederbelebungen als Beschwörer, der `RaisePvE` nicht besitzt, also antwortet die
native Funktion nicht nach Erlernbarkeit. Der Austausch ist damit ein Gewinn an Genauigkeit, nicht
die Beseitigung einer Sperre. Die strengere Prüfung auf `== 0` statt gegen die Liste `BadStatus` ist
nötig, weil eine zielbezogene Ablehnung in dieser Liste nicht vorkommt und sonst als Erlaubnis
gelesen würde.

**Warum die Feder nicht selbst wirkt.** `UsePhoenixDown` meldet die Feder nur; gewirkt wird sie von
`RSCommands.DoAction`, wie bei jedem anderen Gegenstand. Riefe die Methode `Use()` selbst **und**
setzte `act`, löste eine Verdrahtung nach dem Hausmuster `UseAction` zweimal für denselben Leichnam
im selben Frame aus. Der zweite Aufruf ginge nicht verloren: Die Dokumentation von
`UseAction` hält fest, dass eine während einer Sperre eintreffende Aktion **eingereiht** wird. Und
selbst wo das Spiel ablehnt, verbucht `DoAction` das Ergebnis des zweiten Aufrufs als das Ergebnis —
`CurrentAction`, `_lastActionID` und `_lastUsedTime` folgen dann einem Aufruf, der nichts getan hat.
Der Punkt betrifft den Verbrauch und die Buchführung, nicht die Dauer eines Wiederbelebungsvorgangs.

### Zeitlicher Ablauf: Wirken, Landen, Annehmen

Drei Zeitpunkte sind zu unterscheiden, und nur der mittlere ist für die Auswahl maßgeblich.

| Zeitpunkt | Was RSR sieht | Folge für die Zielmenge |
|---|---|---|
| Wirken beginnt | den Cast des Wirkenden samt Ziel (`CastTargetObjectId`) | `GetDeath` schließt das Ziel aus, solange ein anderer Spieler den Cast führt (A293) |
| Wirkung landet | das Ziel trägt `Raise` (148 oder 1140, `StatusHelper.RaiseStatus`) | `GetDeath` schließt es aus (`TargetFilter.GetDeath`) |
| Der Tote nimmt an | keine eigene Meldung nötig | schon vorher ausgeschlossen |

Die Zeit bis zur Annahme durch den Gefallenen ist für die Entscheidung damit ohne Bedeutung: Der
Status trägt den Ausschluss, nicht die Annahme. Läuft der Status ungenutzt ab, wird der Leichnam
wieder Kandidat — richtig so.

**Vor dem ersten Zeitpunkt wartet RSR nicht.** „Raise delay range" (`RaiseDelay2`) ist ab Werk 0 bis 0 s: Die
Wartezeit soll RSR weniger mechanisch aussehen lassen (so ihre Dokumentation), im Kampf liegt der Gefallene damit
nur länger am Boden. Wann er aufsteht, entscheidet er mit der Annahme selbst; den Wettlauf mit einem zweiten
Wiederbeleber trägt der Ausschluss fremder Wiederbelebungsziele (A293). Upstream hatte die Vorgabe 2025 mit dem neuen Namen auf 3 s gesetzt, ohne
Grund im Kampf; dieselbe Abwägung wie bei Unterbrechung und Provokation (Konzept 18, „Tarnung").

**Wirkt ein anderer Spieler gerade eine Wiederbelebung auf einen Leichnam, wählt RSR ihn nicht**
(`TargetUpdater.UpdateCastsByOthers`, `DataCenter.RaisedByOthers`, A293). Der `Raise`-Status erscheint erst, wenn
die Wiederbelebung landet; während eines acht Sekunden langen Hartwirkens blieb der Leichnam Kandidat, und RSR ohne
Spontaneität begann eine eigene Wiederbelebung auf ihn — zwei Casts für einen Leichnam, der langsamere verloren (seine
Meldung vom 15.10.2026). Den fremden Cast samt Ziel führt der Client für Gruppenmitglieder; BossModReborn liest ihn
ebenso, um ein Mitglied der Esuna eines anderen Heilers zu überlassen (`PartyHealth.Update`, ein anderes Werkzeug,
keine Spielquelle). Für NPC-Heiler (Trust, Duty Support) ist das ein Schluss, nicht belegt; fehlt der Cast, wählt RSR
den Leichnam wie jeden anderen. Erkannt wird die Wiederbelebung an den Spieldaten wie die eigene
(`DeadTargetBehaviour` 1), also für jeden Job und jede Sonderaktion. Bricht der andere ab, ist der Leichnam beim nächsten
Durchlauf wieder Kandidat; landet seine Wiederbelebung, schließt ihn der Status aus. Gilt auch mit eigener Spontaneität:
Swiftcast bleibt für einen Leichnam, den niemand versorgt. *Ausnahme (A693):* Läuft der eigene Swiftcast schon, landet
RSRs Wiederbelebung mit dem nächsten GCD; landet die fremde erst später als der nächste GCD und ein ganzer GCD danach,
wählt RSR den Leichnam trotzdem. In Cuff of the Son (11.11.2026, 17:49) wich RSR mit laufendem Swiftcast einem
voll gewirkten Raise aus, der 9 s später landete; Swiftcast verfiel in Steinga. Jede Zurückstellung schreibt eine Zeile in
`DefenseTrace.log` („raise left to …", mit Ziel und Restzeit). Dieselbe Erhebung zählt fremde Esuna-Casts je Mitglied;
die eigene Esuna nimmt nur, was nach ihnen an entfernbaren Effekten übrig bleibt.

**Wirken beide schon, bricht RSR die eigene Wiederbelebung ab, sobald die fremde auf denselben Leichnam früher
landet** (`CancelCastUpdater.RaiseLandsFirstElsewhere`, A294). Das ist der Fall, den das Gruppenfenster mit einem
rötlich gefärbten Cast-Balken in der Zielanzeige zeigt (sein Hinweis, 15.10.2026). Die Färbung selbst beschreibt
keine Quelle — weder Patchnotes (6.0 führt nur die Zielanzeige der Casts im Gruppenfenster ein) noch Handbuch,
FFXIVClientStructs oder die Meldungsblätter des Spiels; ein eigenes Datenfeld dafür gibt es in den bekannten
Strukturen nicht. Der Client kann sie nur aus den beiden Casts mit gleichem Ziel ableiten (Schluss), und genau die
liest RSR. Ohne den Abbruch liefe die eigene Wiederbelebung bis zum Ende und verbrauchte ihr MP an einem Leichnam, der
schon steht; der `Raise`-Status wird erst sichtbar, wenn die fremde gelandet ist. Gleiche Landezeit lässt den eigenen
Cast laufen: Der fremde Cast erreicht diesen Client später, als er begann, liest sich also als später landend
(Schluss); zwei Clients, die beide warteten, ließen den Leichnam liegen. Bricht der andere nach unserem Abbruch ab,
ist der Leichnam beim nächsten Durchlauf wieder Kandidat. `DefenseTrace.log` schreibt „raise stopped: …" mit dem
anderen Wirker und dem Vorsprung.

**`Raise` steht unter zwei Ids** (148 und 1140, gleicher Name, gleicher Wirktext „Teetering on the brink of
consciousness."; xivapi v2). BossModReborn und DelvUI lesen beide; RSR liest in `GetDeath` und im Abbruch beide über
`StatusHelper.RaiseStatus` (A294).

Zwei Lücken bleiben:

- **Gleiche Landezeit.** Beginnen zwei Wirker im selben Augenblick, laufen beide Casts zu Ende.
- **Die eigene Feder.** Sie wirkt 8 s; bis sie landet, trägt der Leichnam keinen `Raise`-Status. Für die eigene
  Zielwahl sperrt das Wirken jede weitere eigene Aktion; danach, bis die Statusrückmeldung eintrifft, liest der Leichnam
  auf unserer Seite weiter als tot. Dagegen steht die Zieleignung: Sie fragt nicht die eigene Buchführung, sondern den
  Client, der den eingereihten Vorgang kennt. Ein anderer Spieler erkennt die laufende Feder nur, wenn sein Werkzeug
  fremde Wirken mit Ziel liest; ob der Client das Wirken der Feder dafür als Aktion meldet, ist unbelegt.

### Zielauswahl und `RaiseType`

Geprüft und ohne Befund: `PartyOnly` (Vorgabe) und `PartyHealersOnly` werden in `GetDeathTarget`
getrennt behandelt, die Allianz-Varianten fügen ohne Doppelzählung hinzu: Die Allianzliste enthält die eigene Gruppe
nie (`TargetUpdater.UpdateLists`: Allianz erst im `else` nach `IsParty`, gelesen 16.11.2026); die eigene Menge `deathPartyIds` dafür hat Upstream mit 8eba51387 entfernt (Stand 16.11.2026).
`GetPriorityDeathTarget` staffelt Tank, Heiler, Ersatzrezzer und Übrige; die Sonderregel für zwei
tote Tanks ist eine begründete Fallunterscheidung und kein Tippfehler (C36). Die Reihenfolge
gilt für jeden, der wiederbelebt, auch für die Feder, und folgt seiner Vorgabe vom 25.09.2026 (unten).

**Vorgabe des Auftraggebers (25.09.2026):** „der nebenheiler soll den hauptheiler vor dem tank
rezzen", präzisiert: „ein tank sollte aggro halten. heiler rezzen ist wichtig, aber wenn man in der
zeit selbst totgeschlagen wird, bringt das nichts." Die Staffel fragt, wie viele Tanks tot sind
(`deathTanks.Count > 1`, Upstream, C36): Ist mehr als einer tot, zuerst ein Tank, sonst der Heiler vor dem toten Tank.
In der Vollgruppe mit zwei Tanks ist das dasselbe wie „kein Tank lebt“. In der leichten Gruppe (4er-Dungeon,
4er-Prüfung) gibt es einen Tank; stirbt er, geht der Heiler vor ihn, obwohl niemand den Gegner hält – gegen seine
Präzisierung. Unbelegt ist, ob unter den Allianzmodi tote Tanks anderer Allianzgruppen mitzählen (*Offen, mit Preis*,
TODO, „Wiederbelebung: Tank zuerst nur bei zwei toten Tanks, auch in der leichten Gruppe“: Konstruktion: die Staffel
fragt, ob in der Gruppe des Toten noch ein Tank lebt – lebt einer, geht der Heiler vor den toten Tank, sonst zuerst ein
Tank; Preis: keiner im Kampf).

**Abgleich (02.10.2026):** Das consolegameswiki, „Healer Guide" (Gemeinschaftsquelle), nennt dieselbe Ordnung:
„If both tanks are KO'd, raise a tank first. If both tanks are alive, raise your co-healer", danach Rotmagier und
Beschwörer, dann die übrigen Schadensausteiler — RSRs Staffel Tank/Heiler, Ersatzrezzer, Übrige. Es ordnet davor
„Heal yourself" und „Heal the tank(s)" ein: Lebende zu heilen ist billiger als Tote aufzuheben. Dem entspricht in RSR die Stellung
`RaisePlayerFirst = aus` (Abschnitt „Die zwei Einhängepunkte"); mit `an` steht die Wiederbelebung vor
jeder Heilung — für ihn als Tester sind beide Stellungen möglich. Abweichend vom Wiki: „Always use
Swiftcast to Raise" gilt bei ihm wörtlich — Swiftcast bleibt für Wiederbelebungen.

Die Filter in `GetDeath` sind vollständig und schließen jeweils sinnvoll aus: kein Wiederbelebungs-
oder Verweigerungsstatus, Entfernung über 30 Yalm, fehlende Sichtlinie, Gruppen- oder
Allianzzugehörigkeit. Der Auftraggeber hat bestätigt, dass Leichen ruhig liegen und anvisierbar sind,
womit `IsTargetMoving` und `IsTargetable` als Ursache ausscheiden.

**`H2` folgt seinem Optionstext (A145).** „Raise non-Healers from bottom of party list to the top
(Light Party 2 Healer Behavior)": Bei `H2` werden die Listen der toten Tanks, der Nebenheiler und der
übrigen umgedreht, die der Heiler nicht (A145); der Sonderfall für `PartyAndAllianceHealers` folgt dem Text ebenso.
Vorgabe des
Auftraggebers: Die Regeln der Einstellungstexte sind einzuhalten.

**Der Einschiebezweig für Swiftcast erkennt die Wiederbelebung des Jobs an `Raise` (A141)**, nicht an einer Liste
von Ids: Eine solche Liste (vier Ids, ohne Verraise und Angel Whisper) war dieselbe Alterungsursache wie die
Hauptursache des Wiederbelebungsdefekts; ein künftiger Rezzer-Job fällt so nicht still heraus. Ist eine
Wiederbelebung des Inhalts der nächste GCD – Variant Raise (8 s Wirkzeit), Variant Raise II (1,3 s), Lost Arise (3 s),
Occult Raise (ohne Wirkzeit; Spielblatt Action, `Cast100ms`, xivapi, 16.12.2026) –, nimmt der Zweig Swiftcast ebenso
(Upstream c79f584a5, 26.11.2026), aber nur vor einer Wiederbelebung mit Wirkzeit (A1076). Grund im Kampf: Vor Occult
Raise verkürzt Swiftcast nichts; er verfiele im nächsten Schadenszauber und fehlte bis zum Ende seiner Abklingzeit für
den nächsten Toten, den nur eine Wiederbelebung mit Wirkzeit aufhebt – gegen seine Vorgabe, Swiftcast für
Wiederbelebungen bereitzuhalten (03.11.2026). Die Bedingung liest die Wirkzeit der Aktion (`CastTime`), keine Liste:
Eine Wiederbelebung, die ein Patch sofort wirken lässt, fällt von selbst heraus.

### Tote, die nur die Wiederbelebung des Inhalts aufhebt

**Die Job-Wiederbelebung und die Phönixfeder lassen einen Toten aus, den nur die Mittel des Inhalts aufheben** (A616):
Trägt der Tote oder der Spieler selbst einen Status, dessen englischer Wirktext sagt, dass eine Wiederbelebung „by
certain means" unmöglich ist oder nur „by certain means" versucht werden kann (`StatusHelper.RestrictsResurrection`),
nehmen Raise, Resurrection, Ascend, Egeiro, Verraise, Angel Whisper und die Feder ihn nicht als Ziel; die
Wiederbelebungen des Inhalts (`IsDutyAction`: Revive, Occult Raise, Lost Arise, Lost Sacrifice, Variant Raise) nehmen ihn
weiter. Die Manarücklage für die Wiederbelebung („Das Mana für die Wiederbelebung“) entfällt, solange der Spieler einen solchen Status trägt.
`DeathTarget` bleibt gesetzt, damit die Wiederbelebung des Inhalts ihn findet; die Prüfung sitzt nach der Zielwahl jeder
Aktion (`ActionTargetInfo`: keine `IsDutyAction` auf einem Toten, `ObjectHelper.OnlyDutyRaisesReach`) und in
`PhoenixDownItem.TargetAcceptsTheFeather`. Damit fallen auch Swiftcast für den Rezz (`RaisePendingAndCastable`, der Weg
über `RaiseSpell`) und das Warten von Searing Light auf den Rezz weg, weil sie `Raise.CanUse` fragen. Ein Befehlsziel
(`GetCommandTarget`) bleibt, wie er es setzt.
- *Die Status* (Status-Blatt, xivapi, 06.11.2026; alle „Resurrection Restricted", deutsch „Wiederbelebungsbegrenzung"
  nach Zeile 4262, dauerhaft, nicht reinigbar): 1755 „The influence of Eureka-forged weapons is making resurrection by
  certain means impossible." (Baldesion-Arsenal), 2449 und 3380 „Resurrection by certain means is impossible." (2449
  Delubrum Reginae; 3380 keinem Inhalt zugeordnet), 4262 „Resurrection can only be attempted by certain means. Each
  resurrection expends 1 stack, rendering all means of revival impossible after reaching 0." (Gabelturm in Kreszentia,
  bis 5 Stapel). Weitere Treffer auf „certain means" hat das Blatt nicht. 4263 „Resurrection Denied" („impossible by any
  means") schließt `GetDeath` schon seit Upstream für jede Wiederbelebung aus.
- *Welche Mittel wirken* (Gemeinschaftsquellen, kein offizieller Text gesichtet): im Gabelturm Blut nur Revive des
  Chemikers und das Limit-Break der Heiler, im Gabelturm Magie dazu Occult Raise (consolegameswiki, „Revive",
  „Occult Raise"); im Baldesion-Arsenal „not by normal means", in Delubrum Reginae (Savage) „a very limited number of ways"
  (consolegameswiki). BossModReborn (Werkzeugquelle, 27be422, 05.11.2026) lässt seine Wiederbelebung der Heiler und
  Magier ganz aus, sobald der Spieler einen dieser Status trägt (`xan/AI/Healer.cs` `AutoRaise`, `Caster.cs`). Die
  Wiederbelebungen der Inhalte haben im Action-Blatt keinen Job (`ClassJob` -1), die der Jobs ihren (CNJ, ACN, AST, RDM,
  BLU, SGE); RSR führt dieselbe Trennung als `IsDutyAction` aus dem Generator.
- *Warum der Spieler mitzählt:* Der Status gilt für den Inhalt, jeder Spieler darin trägt ihn (Schluss aus den
  Wirktexten und aus BossModReborns Lesart). Ob ein Toter seine dauerhaften Status im Client noch zeigt, ist nicht
  belegt; der eigene Status des Lebenden zeigt den Inhalt sicher.
- *Im Kampf ohne die Regel:* Im Gabelturm wählte `GetDeathTarget` jeden Toten (es filterte nur 4263), und
  `Raise.CanUse` fragt das Spiel ohne Ziel (`GetActionStatus(ActionType.Action, ID)`), `CanBeRaised` nur die Zielart
  (`CanUseActionOnTarget`). Ein Heiler wirkte Swiftcast und Raise auf einen Toten, den Raise nicht aufhebt. Lehnt das Spiel
  den Zauber beim Auslösen ab, wählt RSR ihn im nächsten Bild wieder: Der GCD bleibt leer, solange der Tote liegt – mit
  „Raise before healing or mitigating" auch für jede Heilung; lässt es ihn wirken, kostet jeder Versuch 8 s und 2400 MP. Welches von
  beiden das Spiel tut, ist von hier nicht messbar; beides ist Verlust, die Behebung gilt für beide.
- *Im Kampf mit ihr:* Der Heiler heilt und greift weiter an, während der Tote liegt; hat er Revive oder Occult Raise,
  hebt er ihn damit auf. Ein Beschwörer oder Rotmagier verliert kein Swiftcast an einen Rezz, der nicht wirkt. Die
  Manarücklage von 2400 MP (Raise) steht im ganzen Inhalt für Heilung und Schaden bereit; Revive und Occult Raise kosten
  kein Mana, Lost Arise und Raise L verbrauchen Einsätze, keines.
- *Messmittel:* `DefenseTrace.log` schreibt je Wechsel eine Zeile, wenn die Job-Wiederbelebung einen Toten auslässt
  („raise: … only the duty's own raises"), und wenn die Manarücklage im Inhalt entfällt.
- *Ausgeschlossen:* Ein Toter mit 4262 bei 0 Stapeln – der Text sagt, dann wirkt nichts mehr; ob der Status dann zu 4263
  wird (den RSR schon auslässt) oder mit 0 stehen bleibt, ist unbelegt, und eine Regel auf `Param` 0 würde bei falscher
  Lesart Revive im ganzen Gabelturm sperren. Swiftcast bleibt in diesen Inhalten zurückgehalten wie überall (seine
  Vorgabe, 03.11.2026); Revive und Occult Raise wirken sofort und brauchen es nicht, der Gewinn wäre ein Schadenszauber
  je Minute in einem Inhalt.

### Das Mana für die Wiederbelebung

**Ein Schadenszauber gibt nur das Mana aus, das über der Wiederbelebung liegt** (`ActionBasicInfo.LeavesMpForRaise`,
Option „Keep the MP a raise needs", ab Werk an, A469). Für jeden Job mit Wiederbelebung (`Raise`, ab ihrer Stufe), im
Kampf und in einer Gruppe: Eine feindliche Aktion mit Manakosten geht nur, solange nach ihr noch die Kosten der
Wiederbelebung bleiben, oder „Don't raise below this MP", wo das höher steht. Heilungen, die Wiederbelebung selbst,
Fähigkeiten ohne Mana und ein Zauber unter Thin Air (frei) sind nicht betroffen. Eine Reinigung gilt nur als Heilung, wo
sie ein Leben rettet (ihr Ziel trägt einen Zustand, der am Ende tötet); sonst hält sie die Rücklage wie Schaden
(A565, Konzept 07, „Reinigung oder Heilung": im Odin-Kampf vom 05.11.2026 nahmen 22 Reinigungen 8.800 MP).
- *Herkunft:* die Idee des Dunkelritters „Keep at least 3000 MP" (A406) – das Mana für die Schutzaktion bleibt, die
  Schadensfähigkeiten geben nur aus, was darüber liegt –, übertragen auf die Wiederbelebung.
- *Im Kampf:* Ein Heiler bei 2600 MP wirkt kein Glare mehr, das ihn unter 2400 brächte; er greift auf Angriffe ohne Mana
  (Afflatus Misery, Toxikon) oder wartet, bis das Mana nachläuft, und kann einen Toten sofort aufheben. Ohne
  die Regel kostet reiner Schaden einen Heiler netto rund 240 MP je GCD (400 je Zauber gegen die Erholung von 200 je
  3 s, Schluss aus den Wirktexten), also bei 3000 MP die 600 MP über der Rücklage in rund 6 s (zweieinhalb GCDs). Heilungen hält die Regel nicht:
  Die Lebenden gehen vor.
- *Preis:* Schaden in Phasen knappen Manas. Ob ein anderer Heiler die Wiederbelebung übernähme, ist eine Annahme über
  ihn und kein tragender Grund.

## Ausgeschlossen

- **Nullvariante.** Scheidet aus: Der Defekt trifft jede Wiederbelebung jedes Rezzers und hat keine
  Selbstheilung.
- **Auswahlfenster verschieben** (`0.5f` durch einen anderen Wert ersetzen). Behandelt den Fundort,
  nicht die Ursache, und lässt eine oGCD-Zündung im GCD-Pfad stehen, die `Invoke` bei freiem GCD als
  GCD ausführt und sonst durch eine beliebige andere Fähigkeit ersetzt.
- **Die Wiederbelebung als nächsten GCD melden.** Umgesetzt, im Spiel gescheitert, vollständig
  zurückgenommen (C37) — siehe die Vergleichstabelle in „Die Regel“.
- **`IgnoreClipping` in `DoAction` lesen.** Belebte tote Konfiguration, aber mit einem Wirkungsbereich
  weit über die Wiederbelebung hinaus. Bleibt als eigener Punkt erfasst.
- **Ausführungssperre für Spontaneität ausnehmen.** Behandelte das Symptom in der falschen Schicht und
  öffnete das Einschiebefenster für eine Aktion, die dort nicht hingehört.
- **`SwiftcastBuffer` verdrahten.** Die Einstellung („How early before next GCD should RSR use swiftcast
  for raise", 0 bis 1 s, Vorgabe 0,6) ist entfernt (A339). Upstream führte sie im Januar 2025 als
  „(Experimental)" ein (4919e1ad5): Spontaneität für die Wiederbelebung nur einschieben, solange vom GCD
  **mehr** als dieser Wert übrig ist – ein Mindestabstand, damit die Animationssperre von Spontaneität den
  folgenden GCD nicht hinauszögert. Ihre Dokumentation behauptete das Gegenteil (warten, bis nur noch so viel
  übrig ist; C121, A339). Den Leser
  entfernte Upstream im Juni 2025 (22fca7d86), fünfzehn Monate vor dem Umbau dieses Konzepts – an den
  ausbleibenden Wiederbelebungen hatte sie keinen Anteil.
  Wieder verdrahtet, gewönne sie wenig und kostete viel. Bis 0,5 s deckt die Ausführungssperre denselben
  Abstand. Darüber verhindert sie ein Hinauszögern um höchstens den Teil der Animationssperre, der über 0,5 s
  hinausreicht – Zehntelsekunden; die Sperre einer Aktion steht in keinem Spielblatt, die Größe ist unbelegt. Dafür
  wartet die Wiederbelebung in jedem Fenster zwischen 0,5 s und dem Wert einen ganzen GCD, weil
  `SwiftcastComingForRaise` das harte Wirken zurückhält, solange Spontaneität bereitsteht. Nach einem gewirkten
  Zauber ist das Fenster ohnehin klein: Glare III wirkt 1,5 s bei 2,5 s Abklingzeit (Spielblatt, ohne
  Zaubertempo), es bleibt etwa 1 s abzüglich der Sperre nach dem Wirken. Ab einem Wert in dieser Größe
  (geschätzt um 0,9 s) schöbe ein Heiler, der nur wirkt, Spontaneität nie ein, und die Wiederbelebung käme erst
  nach einem sofortigen GCD oder einer Bewegung. Ein Mindestabstand aus dem Spiel statt aus der Einstellung
  hätte dieselbe Kostenseite; gehört er irgendwohin, dann in die Ausführungssperre für alle Fähigkeiten.
  Die dokumentierte Bedeutung, auf den Mitheiler zu warten, hängt am Verhalten anderer Spieler und ist durch
  die Übergabe an einen schon wirkenden Heiler gedeckt (A293, A294).
- **Ein eigenes Gedächtnis gegen doppelte Federn.** Ein Vermerk „Ziel X wurde gerade bedient" wäre
  eine zweite Buchführung neben der des Spielclients und veraltet auf dieselbe Weise. Die Frage an
  `GetActionStatus` mit dem Ziel leistet dasselbe, ohne einen eigenen Zustand zu führen.

## Der Abbruch eines laufenden Zaubers trifft keine Wiederbelebung

Gemeint ist der Abbruch bei totem Zielobjekt. Den Abbruch der eigenen Wiederbelebung, wenn eine fremde auf denselben
Leichnam früher landet, trägt „Zeitlicher Ablauf: Wirken, Landen, Annehmen“.

**Der Abbruch bei totem Zielobjekt (`CancelCastUpdater`) gilt nur für feindliche Ziele** (Upstream 7.5.6.10, A119).
Allein `castTarget.CurrentHp == 0` trifft **jedes** Wiederbelebungsziel; wer `UseStopCasting` eingeschaltet hatte, brach
damit jede hart gewirkte Wiederbelebung selbst ab.

**Die beiden Behebungen greifen ineinander, und erst zusammen tragen sie:** Der Fork sorgt dafür,
dass Swiftcast für die Wiederbelebung fällt und die Ankündigung nicht auf sich selbst wartet;
solange Swiftcast bereitsteht, ist die Wiederbelebung spontan und war vom Abbruch ohnehin nicht
betroffen. Der Fall, den der Fork allein nicht lösen konnte, ist der **ohne** Swiftcast — genau der,
in dem hart gewirkt wird, und genau der, den der Abbruch traf.

**Der Vorgabewert von `UseStopCasting` ist aus**, die Einstellung des Auftraggebers ist von hier aus
nicht messbar. Ohne Upstreams Einschränkung auf feindliche Ziele holte, wer sie an hat, ohne Swiftcast niemanden hoch.

## Nach der eigenen Wiederbelebung

**Geltender Stand** (A539):
- **Unter Temporärer Unverwundbarkeit** (Transcendent, Status 418, 5 s nach der Annahme einer Wiederbelebung) drückt RSR
  Heilung und Schutz, wenn ein angekündigter Treffer erst nach ihrem Ende landet; sonst wartet es. Alle
  Bedingungen zusammen:
  1. `Heal and protect yourself while the raise protection lasts` ist an (ab Werk an), und er ist im Kampf.
  2. Die nächste Aktion ist ein Heiltrank, oder RSR hat sie in einem Heil- oder Abwehrpfad gewählt (Einzel- und
     Flächenheilung, Notfallheilung, Einzel- und Flächenabwehr). Schaden, Buffs und die Wiederbelebung anderer warten.
  3. Kein angekündigter Treffer landet, solange sie läuft: kein Zauber eines Gegners auf ihn oder mit einer Form, die
     ihn erreicht (`CastReachesPlayer`, gelistet oder nicht), der vor ihrem Ende fertig ist; kein Tankbuster-, Sammel-
     oder Trefferserien-Marker auf ihm, weil dessen Zeitpunkt unbekannt ist; keine Vorhersage von BossModReborn für
     einen Raidwide oder einen Tankbuster auf ihn vor ihrem Ende.
  4. Es gibt etwas zu schützen: Ein solcher Zauber endet erst nach ihr, oder BossModReborn sagt einen Raidwide oder
     Tankbuster auf ihn nach ihr voraus, innerhalb ihres Minderungsfensters (`BMRRaidwideMitWindow`, `BMRTankbusterMitWindow`); oder er selbst oder
     ein Mitglied steht in der kritischen Klasse (Konzept 07).

  `DefenseTrace.log` schreibt je Fenster einmal, ob und warum RSR den Schutz für eine solche Aktion aufgibt („raise
  protection given up for <Aktion>: <Treffer> lands … s after it" oder „… <Mitglied> is about to die") oder hält („raise
  protection kept for <Aktion>: <Treffer> can land within it"). Für Schaden schreibt es nichts; der wartet.
  Die Restzeit ist die rohe des Status (`StatusHelper.TimedStatusLeft`): In der letzten Sekunde zählt der Client sie
  auf 0, bevor das Ende vom Server eintrifft, und `StatusTime` liest 0 als dauerhaft – dort hielte RSR den Schutz für
  jeden angekündigten Treffer, gleich wann er landet, und schriebe die Zeile ein zweites Mal (A1058).
- **Wieder an nach der Wiederbelebung:** Hat `Turn off when you die` RSR im Kampf ausgeschaltet, schaltet
  `Turn back on when you are raised in combat` (ab Werk an, unter `Turn off when you die`) es in derselben Art (Auto,
  Manuell, nur Ziel) wieder an, sobald er lebt und noch im Kampf ist. Nicht danach: Hat er RSR zwischendurch selbst
  geschaltet, die Zone gewechselt oder endete der Kampf (Wipe, Rückkehr zum Startpunkt), bleibt es aus. AutoDuty, der
  Henched-Modus und ein Zustand, den ein anderes Plugin mit eigenen Vorgaben über IPC gesetzt hat, bleiben unberührt; PvP
  ebenso, dort gilt die eigene Einstellung. `DefenseTrace.log` schreibt das Aus beim Tod („RSR off: you died in combat
  …") und das Wiedereinschalten („RSR on again (<Art>): raised in combat").

**Befund aus seinem Mitschnitt** (ACT und `DefenseTrace.log` vom 03.11.2026, Weißmagier in AAC Heavyweight M4, Build
a885b43bf): Er nahm die Wiederbelebung um 18:34:29,26 an und stand bei 41 569 von 197 953 LP (21 %), mit Temporärer
Unverwundbarkeit (5 s), Sterbenselend und 2 255 MP. 0,49 s später begann Lindwurm Zellexplosion (#48371) auf ihn,
4,7 s. Die Unverwundbarkeit lief um 18:34:34,29 ab, der Treffer kam um 18:34:34,74 mit 118 379 LP (60 %), er starb.
Zwischen Annahme und Tod drückte RSR nichts, und im Fenster traf ihn nichts sonst: Die 5 s schützten gegen keinen
Treffer und kosteten die ganze Zeit, in der eine Heilung oder Minderung noch angekommen wäre. Die Größe kannte RSR nicht:
Zellexplosion stand in keiner gelernten Tabelle; dieselbe Aktion hatte ihn 34 s vorher mit 59 und 62 % getötet. Ob RSR
in den 5 s an war, zeigt der Mitschnitt nicht: Das Effekt-Protokoll schreibt auch bei ausgeschaltetem RSR („hit you"),
Entscheidungszeilen wären nur bei einem offenen Pfad gekommen, und bei 21 % lag er über der kritischen Linie (ab Werk
15 %).

**Mechanik, gemessen** (alle ACT-Mitschnitte vom 25.10. bis 03.11.2026, fünf Abende, jeder Spieler der Gruppe):
- Wirktext: „Recently resurrected and temporarily invulnerable to most damage. Status ends upon execution of an
  action." (deutsch „Wird nach dem Ausführen eines Kommandos automatisch entfernt.", xivapi Status 418).
- *Sein Hinweis (10.12.2026):* „Nach einem rezz ist man kurzfristig unverwundbar. Wenn man aber nicht auf einen Health
  wartet und sofort wieder angreift, verschwindet diese mit dem gestarteten Angriff.“ Deckt sich mit dem Wirktext und
  den 208 Fenstern; Fall vom 09.12.2026, 11:45 (A1036): Das Mitglied griff 1,25 s nach der Annahme an; 0,27 s später traf
  es „Augen auf“ tödlich, das es unter dem Schutz nicht getroffen hätte. Welches Heilmittel ein Wiederbelebter bekommt,
  regelt Konzept 07, „Der letzte Ausweg“ (A1040): die Vollheilung nur für Schaden nach dem Fenster.
- 208 Fenster. Die Unverwundbarkeit endete auf die Millisekunde mit dem *Beginn* eines Zaubers (Zeile 20, etwa
  Vitra, Kurieren, Karfunkel-Beschwörung), mit jeder sofortigen Aktion, mit einem Gegenstand und mit dem Reittier. Ein
  Zauber kostet sie also schon beim Beginn, nicht erst bei der Wirkung.
- 79 Spieler warteten die vollen 5 s, 129 handelten früher.
- In 31 Fenstern traf ein Gegner den Träger, solange sie lief; 24 dieser Treffer kündigte ein Zauber derselben Aktion an.
  Gegen diese Treffer wirkt sie, und Bedingung 3 hält sie dafür.
- In 32 Fenstern traf ihn ein Gegner binnen 5 s nach ihrem Ende, 12 Träger starben binnen 10 s danach. Ein Zauber auf
  den Träger, der in ihr begann und nach ihr endete, kam einmal vor: der Befund aus seinem Mitschnitt. Treffer über die Form eines Zaubers
  zählt die Messung nicht, weil der Mitschnitt keine Formen kennt.

**Warum so.** Die Sperre (Upstream b90750d63, 12.11.2025, „prevent actions when Transcendent", ohne weitere
Begründung) schützt die Unverwundbarkeit vor der eigenen Aktion. Wert hat sie nur gegen Treffer, die landen, solange
sie läuft. Landet keiner angekündigt darin, kostet eine Aktion nur den Schutz gegen unangekündigte Treffer im Rest des
Fensters (in seinen Mitschnitten 7 von 208 Fenstern mit einem Treffer ohne vorausgehenden Zauber derselben Aktion); kommt ein angekündigter Treffer nach ihr, kostet das
Warten jede Heilung und Minderung, die bis dahin noch hätte gehen können. Weil der Zauber sie schon bei seinem Beginn
beendet, gibt es kein „erst am Ende des Fensters beginnen", das sie bis zuletzt hielte.

**Optionen und Bilanz im Kampf:**
- *Nullvariante (warten):* schützt in den 31 Fenstern mit Treffer darin; kostet bis zu 5 s Vorbereitung vor jedem
  Treffer danach – in M4 sein Leben. Rückbau: keiner nötig.
- *Sperre ganz aufheben:* jede Aktion sofort, auch Schaden. Stärke: 2 GCDs mehr Schaden. Schwäche: In den 31 Fenstern
  träfe der Treffer einen Spieler mit rund 20 % LP und Sterbenselend. Verworfen: Sicherheit vor Schaden, und der
  Treffer darin ist meist angekündigt, also vermeidbar.
- *Heilung und Schutz ohne Dringlichkeit:* jede Heilung, die RSR wählt, auch eine Füllheilung auf ein anderes Mitglied
  bei 67 %. Schwäche: gibt den Schutz für eine Heilung auf, die 5 s warten könnte. Verworfen.
- *Erst am Ende des Fensters handeln:* hält den Schutz bis kurz vor Ablauf, gibt aber nur einen GCD Vorbereitung; ein
  Zauberbeginn beendet ihn trotzdem. Verworfen: gegenüber der gewählten Regel kein Gewinn an Schutz, weil nach
  Bedingung 3 darin ohnehin nichts angekündigt landet.
- *Gewählt:* Heilung und Schutz bei Gefahr nach dem Fenster, sonst warten. Stärke: In M4 hätte RSR ab 18:34:29,8 vier
  bis fünf Sekunden gehabt – Heilung auf sich, Heiltrank, bei offenem Abwehrpfad Minderung. Schwäche: Ein unangekündigter
  Treffer im Rest des Fensters trifft ihn; Preis selten (7 von 208 Fenstern, „Warum so“), Ausmaß im Mitschnitt nicht
  getrennt gemessen.
  Chance: Ein Mitglied in der kritischen Klasse bekommt die Notfallheilung 5 s früher. Bedrohung: Ein Marker oder eine
  BossModReborn-Vorhersage ohne Zeitpunkt würde als „danach" gelesen und den Schutz kosten – deshalb zählen Marker immer
  als „darin" (Bedingung 3), und BossModReborn nur mit seiner Zeit.
- *Ausschalten beim Tod:* Nullvariante (aus bleiben) lässt einen Wiederbelebten im Kampf ohne RSR, bis er es merkt; bei
  einem Heiler fehlt der Gruppe bis dahin die Heilung. `Turn off when you die` (ab Werk an) ab Werk abzuschalten
  verworfen: Sein Text bindet, und nach einem Wipe soll RSR aus sein. Beim Tod nur noch nach einem Wipe ausschalten verworfen: widerspricht
  dem Text. Gewählt: wieder an, nur wenn der Tod es ausgeschaltet hat und der Kampf weitergeht – genau die Lage, in der
  der Grund des Ausschaltens (tot, nichts zu tun) entfallen ist.

**Gegenthesen, geprüft:**
- *„Die Unverwundbarkeit ist dazu da, aus Bodenflächen zu laufen; jede Aktion vorher ist falsch."* Laufen beendet sie
  nach dem Wirktext nicht (er nennt nur das Ausführen einer Aktion), und eine Heilung im Stand verhindert das Laufen nicht. Ein Zauber
  bindet ihn allerdings: Steht er in einer Fläche, die vor ihrem Ende landet, hält Bedingung 3 – die Fläche ist ein
  angekündigter Zauber, der ihn erreicht. Eine Bodenfläche ohne Zauber (stehende Pfütze) kennt RSR nicht; Bedingung 3
  schützt dort nicht. Preis: ein Zauber im Stand in einer stehenden Fläche, solange RSR ohnehin eine Heilung gewählt hat;
  seine Bewegungsprüfungen für Zauber gelten wie sonst.
- *„Mit Sterbenselend (Willenskraft –50 %, xivapi Status 44) heilt er sich kaum; dann ist der Schutz mehr wert."* Die
  eigene Heilung ist schwächer; Heiltrank, Minderung und Schild eines Abwehrpfads hängen davon nicht oder anders ab, und
  ohne angekündigten Treffer darin kostet die Aktion keinen Schutz gegen einen solchen. Ob es in M4 gereicht hätte, ist
  offen (*Falsifikation*, Punkt 3). Die Gegenthese widerlegt den Nutzen nicht, sie begrenzt ihn.
- *„Die Größe des Treffers ist unbekannt; ein kleiner Treffer danach rechtfertigt nichts."* Heilung wählt RSR nur unter
  ihrer Schwelle; ein frisch Wiederbelebter steht fast immer darunter, und die Heilung braucht er nach dem Fenster
  ohnehin. Was der Schutz in dieser Zeit verliert, ist nach Bedingung 3 nur der unangekündigte Treffer.

**Falsifikation:**
- *Kein Defekt:* widerlegt – das Warten kostete in M4 die ganze Vorbereitungszeit vor einem angekündigten Treffer, und
  das Fenster schützte gegen nichts.
- *Option falsch:* Die stärkste Gegenposition ist die Bodenfläche ohne Zauber; sie bleibt als Preis benannt, sie hält
  nicht, weil RSR dort auch nach dem Fenster nichts anders täte.
- *Ausgeliefert, und nichts ändert sich – warum?* (1) RSR war nach dem Tod aus: dafür das Wiedereinschalten; hat er
  selbst eine Einschaltregel, greift die zuerst. (2) Kein Heil- oder Abwehrpfad wählt etwas: Ein Zauber auf einen
  Nicht-Tank öffnet die Einzelabwehr erst, wenn seine Größe gelernt ist (Konzept 13, „Auf einen Nicht-Tank gezielt",
  A540) – in M4 aus den sauberen Landungen auf vier Mitspieler um 18:34:00; bis dahin bleiben Heilung nach der Schwelle
  und der Heiltrank nach seiner Schwelle. (3) Die Heilung reicht nicht: In M4 fehlten rund 77 000 LP (Treffer 118 379 gegen 41 569 LP) in 4,9 s, Benediktion lag
  auf Abklingzeit (gewirkt 18:33:11), Sterbenselend halbiert die Willenskraft – ob er überlebt hätte, ist unbelegt.
  Die Regel gibt die Zeit zurück; ob sie reicht, entscheidet der Kampf. (4) Das Fenster lief schon: Wird der Zauber
  erst sichtbar, wenn es fast vorbei ist, bleibt wenig gewonnen.

**Grenzen:**
- Die Wiederbelebung eines anderen Mitglieds wartet unter dem eigenen Schutz; sie ist ein Zauber, der den
  eigenen Schutz mit seinem Beginn beendet (Status 418: „Status ends upon execution of an action“). Bedingung 4 gibt den
  Schutz für ein kritisches Mitglied auf, für ein totes nicht, obwohl im Fast-Wipe die Sekunden bis zur nächsten
  Wiederbelebung entscheiden (*Offen, mit Preis*, TODO, „Wiederbelebung anderer unter der eigenen Temporären
  Unverwundbarkeit“: Konstruktion: RSR wiederbelebt ein anderes Mitglied unter dem Schutz, wenn kein angekündigter
  Treffer in ihm landet (Bedingung 3); Preis: ein unangekündigter Treffer im Rest des Fensters trifft den Aufgehobenen
  ungeschützt).
- Gewählt wird über die Pfade, nicht über die Aktion: Die Spielblätter trennen Heilung nicht von Buffs (Cure und
  Battle Litany haben beide keine feindliche Zielbarkeit, Medica und Assize beide Angriffsart Magie). Deshalb merkt sich
  RSR je Durchlauf, welche Aktionen ein Heil- oder Abwehrpfad brauchbar fand (`IBaseAction.ProtectiveChoices`).
- Ob RSR ihn im M4-Fall wieder eingeschaltet hätte, hängt von seiner Konfiguration ab, die nicht messbar ist; die neue
  Spurzeile beim Aus und Wieder-an macht es im nächsten Mitschnitt sichtbar.

## Angrenzende Einstellungen und Sperren

- **`IBaseAction.IgnoreClipping` wird an der Ausführungssperre gelesen** (A388): Die letzte halbe Sekunde vor dem GCD
  bleibt für Fähigkeiten gesperrt, außer wenn `Invoke` keinen GCD gefunden hat – dann gibt es nichts zu clippen, wie es
  das Flag seit Upstream `4ec1a3a1c` (2023) meinte – und außer der Heilfähigkeit für ein Mitglied in Klasse 1 (Konzept
  07, „Die Notfallheilung zwischen zwei Zaubern“): Sie geht an der letzten halben Sekunde in `CanDoAnAction` und
  `DoAction` und an einer eingereihten Aktion vorbei. Ein allgemeiner Leser in `DoAction` bleibt ausgeschlossen: Er
  hebelte die Sperre für jede Fähigkeit aus, auch neben einem anstehenden GCD.
- **`Configs.Migrate` übernimmt die Werte nach Namen** (A389): Bei einem Versionswechsel behält jede Einstellung, die es
  noch gibt, ihren Wert, und die alte Datei bleibt als Kopie liegen. Gespeichert ist der Wert, nicht die Vorgabe: Eine
  Korrektur, die einen Vorgabewert ändert, erreicht gespeicherte Konfigurationen nur über einen eigenen Schritt der
  Fork-Zählung `ForkVersion` in `Configs.Migrate` (so die Verzögerungen von Unterbrechung und Provokation, A500).
- **`InterruptDelay` und `ProvokeDelay` werden gelesen** (A338, A500), ab Werk ohne Verzögerung, und warten nie über die
  Schwelle, an der sie zu spät kämen; Regel, Schwellen und die Kürzung alter Werte stehen in Konzept 18, „Tarnung:
  Zufallsverzögerungen“.
- **`TargetColor` ist entfernt** (A339), zusammen mit `SwiftcastBuffer` (unter „Ausgeschlossen"). Sie färbte einen
  Kreis um das Ziel der nächsten Aktion und verlor ihren Leser mit der Zeichenbibliothek XIVPainter (Upstream
  72f43cbcf, 2024, mit dem Verweis auf BossModReborn); RSR zeichnet seither nichts in die Welt. Eine Zeichnung neu zu
  bauen wäre eine Funktion ohne Bedarf: Ein Angriffsziel setzt RSR als Spielziel, das das Spiel selbst markiert;
  BossModReborn zeichnet die Mechaniken; wen RSR mit einer Abwehr bedient, schreibt `DefenseTrace.log`.

## Grenzen des Nachweises

Statische Prüfung am Quelltext, Versionsgeschichte für die Entstehung, Fremddokumentation für
`UseAction`, und die Laufzeitbeobachtung des Auftraggebers für die Wirkung: Spontaneität erscheint im
Vorschaufenster und wird nicht gewirkt, unabhängig von Bewegung; im manuellen Betrieb mit
anvisiertem Leichnam fällt die Wiederbelebung sofort.

Für den Einschub im Fähigkeitenpfad liegt die Laufzeitbestätigung vor (A73, damals im ersten
Webfenster): teils sofortige, teils um wenige Sekunden verzögerte Wiederbelebung, ohne Ausfall anderer Fähigkeiten.
Der Zeitpunkt im späten Webfenster ist statisch und an den Mitschnitten der Ursachen geprüft, im Spiel nicht
beobachtet. Kein Vier-Augen-Prinzip.

**Die einstellungsabhängigen Eingriffe sind statisch belegt, nicht im Spiel beobachtet:** Federverdrahtung,
Zieleignung über den Gegenstandsstatus, Stufenprüfung der Rezzereigenschaft, Hartwirk-Korrektur, Bezugsmenge und
Swiftcast-Vorbehalt der Nur-Heiler-Modi. Ihre Wirkketten sind am Code nachvollzogen (A286, K7); dass
`GetActionStatus` für einen verwendbaren Gegenstand genau `0` liefert, nimmt WrathCombo ebenso an
(`Items.cs`, Prüfung `== 0` vor dem Trank) — ein anderes Werkzeug, keine Spielquelle. Sie liegen hinter Einstellungen,
die ab Werk aus oder anders stehen; eine Spielbeobachtung ist keine offene Aufgabe.

## Offene Punkte

Sie stehen in `TODO.md` und sind dort unter der Überschrift des Eintrags mit **Konzept:** auf dieses
Dokument gekennzeichnet — an **einer** Stelle statt in zweien, damit keine Kopie altert.
`.github/scripts/audit/check_concept_links.py` listet sie je Konzept und nennt zugleich, wie viele
Einträge überhaupt keinem Konzept zugeordnet sind.
