# 11 · Wiederbelebung: Auswahl und Ausführung

**Leitfrage:** Wann und auf welchem Weg fällt die Wiederbelebung, und was tut RSR für den, der gerade aufgehoben wurde?

## Sachstand

Spontaneität für eine anstehende Wiederbelebung fällt im Einschiebefenster, dort, wo die Ausführungsschicht eine
Fähigkeit überhaupt durchlässt (`RaiseGoes` in `EmergencyAbility`). Der GCD-Pfad wählt Spontaneität nur als Rückfall,
wenn vor dem GCD keine Fähigkeit mehr passt (`RaiseSpell`, Zweig `RaisePlayerBySwift`); ausgeführt wird er am Punkt 0
(„Wechselwirkungen“ unter „Die verbleibenden Sekunden sind Bauart“).
**Im Spiel bestätigt ist der Einschub im Fähigkeitenpfad** (`AUDIT_LOG.md` A73, damals im ersten Webfenster nach dem
GCD): Die Wiederbelebung fiel teils sofort, teils nach wenigen Sekunden, und keine andere Fähigkeit blieb aus. Der
Zeitpunkt im späten Webfenster („Im späten Webfenster, nicht im ersten“) ist statisch und an den Mitschnitten der
Ursachen geprüft, im Spiel nicht beobachtet; die Zeile „raise: …“ zeigt jede weitere Spanne. Ohne diesen Zweig kam sie
im automatischen Betrieb nach „über 15 Sekunden oder länger" oder gar nicht, weil Auswahl und Ausführung dieselbe Uhr
mit einander ausschließenden Bedingungen lesen („Ursache").

**Die verbleibenden Sekunden sind Bauart.** Spontaneität fällt im späten Webfenster des laufenden GCD (`CanLateWeave`:
Rest höchstens 45 % des GCD, oberhalb des gemessenen Fensters w; „Im späten Webfenster, nicht im ersten“), die
Wiederbelebung geht als nächster GCD hinaus; dazwischen liegt höchstens dieser Rest. Sie fällt auch im Laufen („Im Laufen und
vor einer Fläche: gefragt wird die sofortige Wiederbelebung“). Mit `RaisePlayerFirst` aus (Vorgabe) geht ihr nur eine
Heilung vor, die ein Leben rettet. Läuft sie, halten die vier Heiler ihre Heil-, Abwehr- und Schadens-GCDs zurück
(`SwiftRaisePending`); bei Rotmagier und Beschwörer wartet die GCD-Heilung zentral („Zustand von Spontaneität“). Kommt
keine Spontaneität, steht die Wiederbelebung hinter jeder Heilung und Abwehr („Die zwei Einhängepunkte“).

**Wer wann wiederbelebt.** Hartwirken nur, wenn keine Spontaneität mehr kommt (in den beiden Abwägungsmodi auch, wenn
die Wirkzeit kürzer ist als das Warten auf sie; in einem Modus nie), und in den Nur-Heiler-Modi nur, wenn
außer dem Spieler kein Heiler lebt („Hartwirken wartet nur auf eine Spontaneität, die auch kommt“,
„Die Bezugsmenge: wer gilt als lebender Rezzer“). Swiftcast bleibt für die Wiederbelebung zurückgelegt; mit
„Raise with Swiftcast or Dualcast" aus geht ein laufender Status erst vor seinem Ablauf in sie
(„Swiftcast bleibt für die Wiederbelebung bereit“, „Zustand von Spontaneität“). Die Phönixfeder fliegt, wenn in der
Bezugsmenge kein Rezzer mehr lebt, und fragt die Zieleignung beim Client („Die Phönixfeder“). Ein Leichnam, den ein
anderer gerade wiederbelebt, wird nicht gewählt, und die eigene Wiederbelebung bricht ab, wenn die fremde früher landet
(„Zeitlicher Ablauf: Wirken, Landen, Annehmen“). Schadenszauber lassen das Mana der Wiederbelebung stehen
(„Das Mana für die Wiederbelebung“). Tote, die nur die Mittel des Inhalts aufheben, nehmen nur diese
(„Tote, die nur die Wiederbelebung des Inhalts aufhebt“). Nach der eigenen Wiederbelebung gibt RSR den Schutz der
Temporären Unverwundbarkeit nur für Heilung und Abwehr vor einem Treffer danach und für die Wiederbelebung eines anderen auf und schaltet sich wieder an, wenn
der Tod es ausgeschaltet hat („Nach der eigenen Wiederbelebung“).

## Anforderungen und tragende Annahmen

| Nr. | Vorgabe | prüfbares Kriterium | Konzeptstelle | Beleg | Messweg |
|---|---|---|---|---|---|
| W1 | Swiftcast bleibt für Wiederbelebungen bereit, außer der Spieler will ausdrücklich nicht mit ihm wiederbeleben (seine Vorgabe, 03.11.2026) | Ist die Wiederbelebung des Jobs gelernt und „Raise with Swiftcast or Dualcast" an, nimmt kein Schadenszauber Swiftcast, außer ein Schadensschalter, den der Spieler einschaltet | „Swiftcast bleibt für die Wiederbelebung bereit“ | A503 | ACT-Mitschnitt: Swiftcast (Zeile 21) vor jeder eigenen Wiederbelebung |
| W2 | Die Wiederbelebung kommt ohne vermeidbare Verzögerung (sein Bericht: „über 15 Sekunden oder länger" oder gar nicht) | Swiftcast fällt im späten Webfenster des GCD, in dem der Tote Kandidat wird, auch im Laufen; die Wiederbelebung geht als nächster GCD | „Im späten Webfenster, nicht im ersten“, „Im Laufen und vor einer Fläche: gefragt wird die sofortige Wiederbelebung“ | A73, A693, A1628 | Zeile „raise: …" je Toter in `DefenseTrace.log`; Abstand Tod (Zeile 25) bis Wiederbelebung (Zeile 21) im ACT-Mitschnitt |
| W3 | Sicherheit der Gruppe vor Schaden, gewichtet mit der Wahrscheinlichkeit (Spielweise) | Mit `RaisePlayerFirst` aus geht eine Heilung, die ein Leben rettet, vor Spontaneität; kommt keine Spontaneität, geht jede Heilung und Abwehr vor | „Die zwei Einhängepunkte“, „Die übrigen langen Spannen sind gewollt“ | A693 | Zeile „raise: …" mit Grund; Heilzeilen davor |
| W4 | Die Regeln der Einstellungstexte sind einzuhalten (seine Vorgabe) | Hartwirk-Modi, `H2`, „Raise with Swiftcast or Dualcast" aus und „Turn off when you die" tun, was ihr Text sagt; jede Abweichung steht als Defekt | „`HardCastRaiseType`“, „`H2` folgt seinem Optionstext“, „Mit der Einstellung aus geht ein laufender Swiftcast oder Dualcast erst dann in die Wiederbelebung, wenn er sonst ungenutzt abliefe“ | A145, A504 | statisch am Text |
| W5 | Die Nur-Heiler-Modi warten auf Heiler und auf sonst niemanden (seine Vorgabe) | `AnyLivingRaiser` zählt in diesen Modi nur Heiler ab der Stufe ihrer Wiederbelebung | „Der zweite Halbsatz der Optionstexte, der von toten Heilern spricht, zählt Heiler, nicht Rezzer — Vorgabe des Auftraggebers.“, „Die Bezugsmenge: wer gilt als lebender Rezzer“ | A84, A86 | statisch am Code: `DataCenter.HasLivingRaiser` mit `healersOnly` zählt nur Heiler ab `RaiseLevel` |
| W6 | Eine Phönixfeder fliegt, wenn niemand mehr wiederbeleben kann (seine Vorgabe) | Feder nur, wenn in der Bezugsmenge kein Rezzer ab seiner Stufe lebt; nicht in Bewegung, nicht vor einem Tankbuster auf ihn, nicht wenn er vor dem Ende der Wirkzeit fällt | „Die Phönixfeder“ | A372 | Wartezeilen der Feder in `DefenseTrace.log` |
| W7 | Ein Tank hält Aggro; der Nebenheiler wird vor dem Tank aufgehoben, solange einer den Gegner hält (seine Vorgabe, 25.09.2026, präzisiert) | Zuerst ein Tank, wenn in der eigenen Gruppe keiner steht, sonst der Heiler vor dem toten Tank | „Vorgabe des Auftraggebers (25.09.2026)“ | C36, A1278 | ACT: Reihenfolge der Wiederbelebungen |
| W8 | Bevor etwas verschwendet wird, ist es zu nutzen (seine Vorgabe, 03.11.2026) | Mit „Raise with Swiftcast or Dualcast" aus geht ein laufender Status nur dann in die Wiederbelebung, wenn der nächste GCD seine letzte Gelegenheit ist | „Mit der Einstellung aus geht ein laufender Swiftcast oder Dualcast erst dann in die Wiederbelebung, wenn er sonst ungenutzt abliefe“ | A504 | ACT: kein Swiftcast-Status, der ungenutzt abläuft (Zeile 30 ohne vorausgehenden Zauber) |
| W9 | Sicherheit vor Schaden (Spielweise), nach der eigenen Wiederbelebung | Der Schutz der Temporären Unverwundbarkeit geht nur für Heilung, Abwehr oder die Wiederbelebung eines anderen auf, und nur, wenn kein angekündigter Treffer in ihm landet | „Nach der eigenen Wiederbelebung“, Bedingungen 2 bis 4 | A539 | Zeilen „raise protection given up for …" und „raise protection kept for …" |
| W10 | Der Text von „Turn off when you die" bindet (seine Vorgabe) | Wieder an nur nach einem Aus durch den Tod, im selben Kampf und in derselben Zone | „Wieder an nach der Wiederbelebung“ | A539 | Zeilen „RSR off: you died in combat …" und „RSR on again (<Art>): raised in combat" |

„Keep the MP a raise needs“ und die Behandlung der Toten, die nur die Mittel des Inhalts aufheben, leiten sich aus W1
und W3 ab (meine Ableitung): Sie halten die Wiederbelebung bereit, wo sie wirken kann, und geben die Mittel frei, wo sie
nicht wirkt.

**Tragende Annahmen**, je mit dem, was geschieht, wenn sie nicht stimmt, und dem Lauf, der sie prüft:
- *`ICharacter.Level` meldet im stufensynchronisierten Inhalt die synchronisierte Stufe* (unbelegt; WrathCombo setzt es
  voraus, `InFATE`). Stimmt es nicht, zählt ein unterstufiger Rezzer als lebend, und Feder und Hartwirken warten wie
  ohne Stufenprüfung – schlechter als ohne sie wird es nicht. Lauf: ACT-Zeile 03 (Stufe des Mitglieds) in einem
  synchronisierten Inhalt gegen seine wahre Stufe.
- *Die gewonnenen bis zu 5 s nach der eigenen Wiederbelebung reichen für eine Rettung* (Falsifikation unter
  „Nach der eigenen Wiederbelebung“, Punkt 3). *Vorhersage:* Im nächsten Fenster mit einer Zeile
  „raise protection given up for …" folgt binnen 5 s eine Heilung oder Abwehr auf ihn (ACT-Zeile 21), und er stirbt
  nicht am angekündigten Treffer; stirbt er dort mit der Zeile, ist die Annahme für diesen Treffer widerlegt.
- *Der Zauber eines Gegners ist früh im Fenster sichtbar* (ebenda, Punkt 4). Lauf: Abstand von der Annahme der
  Wiederbelebung (Status 418, ACT-Zeile 26) bis zum Beginn des Zaubers (ACT-Zeile 20) in den Fenstern mit einer Zeile
  „raise protection given up for …"; liegt er meist über 4 s, bleibt wenig gewonnen.
- *Der fremde Cast samt Ziel kommt für Gruppenmitglieder beim Client an*; für NPC-Heiler unbelegt. Stimmt es nicht,
  wirken zwei auf denselben Leichnam, der langsamere verliert. Lauf: Zeile „raise left to …" gegen die Wiederbelebungen
  anderer im ACT-Mitschnitt.
- *Leichen liegen nach Bruchteilen einer Sekunde ruhig* (seine Bestätigung; Protokoll vom 14.11.2026: bis 0,7 s). Stimmt
  es nicht, wartet die Wiederbelebung, solange der Körper gleitet. Lauf: Zeile „raise: …" mit dem Grund „moving“ und
  ihre Dauer.
- *`GetActionStatus` liefert für einen verwendbaren Gegenstand genau 0* (WrathCombo nimmt es ebenso an, keine
  Spielquelle). Stimmt es nicht, fliegt die Feder nie. Lauf: Wartezeilen der Feder ohne Wurf, wo kein Rezzer lebt.
- *Den Status, der nur die Mittel des Inhalts zulässt, trägt jeder Spieler im Inhalt* (Schluss aus den Wirktexten und
  aus BossModReborns Lesart). Stimmt es nicht für den Lebenden, wählt die Job-Wiederbelebung einen Toten, den sie nicht
  aufhebt. Lauf: Zeile „raise: … only the duty's own raises" im Fork-Turm.

**Falsifikation je Regelgruppe**, wo sie nicht schon beim Abschnitt steht (der Einschub:
„Im späten Webfenster, nicht im ersten“; der Tote in Bewegung: „Ein Toter in Bewegung: eine Antwort je 75 ms“; nach der
eigenen Wiederbelebung: „Falsifikation“ dort):
- *Die Phönixfeder.* Nullvariante: keine Feder – fällt jeder Rezzer, liegen die Toten bis zum Wipe. Kein Defekt?
  Widerlegt: Ohne Verdrahtung warf RSR nie. Option falsch? Die 8 s Wirkzeit binden den Werfer; dafür die drei
  Wartebedingungen. Ausgeliefert, und nichts ändert sich? In Prüfungen und Raids für acht verbietet das Spiel die Feder
  im Kampf, der Client lehnt ab – dort wirkt sie gewollt nicht.
- *Die Bezugsmenge.* Nullvariante: der Größenvergleich zweier Mengen – beim Einzelheiler 0 gegen 0, er wirkte nie hart.
  Kein Defekt? Widerlegt an diesem Fall. Option falsch? Die weite Menge (jeder Rezzer) hielte das Hartwirken zurück,
  weil ein Beschwörer lebt – gegen seine Vorgabe. Ausgeliefert, und nichts ändert sich? Sie wirkt nur in den
  Nur-Heiler-Modi und für die Feder; in den übrigen Modi war nichts zu ändern.
- *Die Manarücklage.* Nullvariante: Schaden gibt jedes Mana aus – ein Heiler bei 2600 MP wirkt Glare und kann danach
  keinen Toten aufheben. Kein Defekt? Widerlegt durch die Rechnung unter „Im Kampf“: Ohne die Regel ist das Mana über
  der Rücklage in rund 6 s verbraucht. Option falsch? Der Preis ist Schaden in Phasen knappen Manas, benannt.
  Ausgeliefert, und nichts ändert sich? Mit Mana über der Rücklage greift sie nicht; sie wirkt nur in knappen Phasen.
  Eine eigene Spurzeile hat sie nicht; die Zeile zum Entfallen der Rücklage zeigt nur Inhalte mit eigener
  Wiederbelebung.

## Ursache

`WeaponRemain` ist derselbe Wert wie `DataCenter.DefaultGCDRemain`
(`WeaponRemain` in `CustomRotation_OtherInfo.cs`). Auswahl und Ausführung messen dieselbe Größe, und ihre
Bedingungen schließen einander aus:

| Stelle | Bedingung | Schicht |
|---|---|---|
| `CustomRotation_GCD.RaiseSpell`, Zweig `RaisePlayerBySwift` | wählt Spontaneität **nur** im Fenster vor dem GCD (`ActionHelper.AbilityClipWindow`; bei Einführung `WeaponRemain <= 0.5f`) | Auswahl |
| `RSCommands_Actions.DoAction` | verweigert **jede** Fähigkeit im Fenster der Aktion vor dem GCD (`ActionHelper.AbilityWindowFor`; bei Einführung `0 < DefaultGCDRemain <= 0.5f`) | Ausführung |
| `RSCommands_Actions.CanDoAnAction` | dieselbe Sperre im Klick-Gate (`DefaultGCDRemain` gegen `ActionHelper.AbilityClipWindow`) | Ausführung |
| `CustomRotation.Ability`, Einschiebesperre (`ActionHelper.AbilityClipWindow`; bei Einführung `WeaponRemain <= 0.5f`) | dieselbe Sperre im Fähigkeiten-Dispatcher | Auswahl |

Das Fenster ist das gemessene Fenster w vor dem GCD, ohne Messung 0,5 s (`ActionHelper.Timing`), für Auswahl und
Ausführung dasselbe. Beide Bedingungen lesen dieselbe Uhr.

Spontaneität ist eine Fähigkeit. Die beiden Fenster decken sich bis auf den einzigen Punkt `DefaultGCDRemain == 0`.
Daraus folgt das beobachtete Verhalten vollständig:

- `> w`: Spontaneität wird nicht einmal gewählt. `RaiseSpell` liefert `false`, der Dispatcher
  fällt durch, Heilung oder Schaden gewinnt den GCD.
- `0 – w`: Spontaneität wird gewählt und im Vorschaufenster angezeigt — und von `DoAction`
  verworfen. In diesem Frame geschieht nichts, denn der GCD-Pfad hat mit `return act` abgebrochen.
- genau `0`: der einzige Zustand, in dem Auswahl und Ausführung zusammenpassen.

Für diese Ursache spielt Bewegung keine Rolle: Spontaneität selbst hat keine Wirkzeit. Eine zweite, die nur im Laufen
wirkt, trägt „Im Laufen und vor einer Fläche: gefragt wird die sofortige Wiederbelebung“.

### Der Beleg aus dem Spiel

Der Auftraggeber hat berichtet, dass die Wiederbelebung sofort erfolgt, sobald er von automatisch auf manuell stellt und
den Toten anvisiert. Das ist ein natürliches Experiment und bestätigt die Ursachenanalyse: `ActionTargetInfo`
(`IsManual`) lässt im manuellen Modus ein **feindliches** Ziel nur zu, wenn es das angewählte Hauptziel ist. Wer einen
Toten anvisiert, hat kein feindliches Ziel, sämtliche Angriffsaktionen fallen aus, der GCD bleibt frei,
`DefaultGCDRemain` steht auf genau `0` — der eine Punkt, an dem beide Fenster zusammenpassen.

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

Der Fähigkeitenpfad zündet Spontaneität bereits für die Wiederbelebung, aber nur, wenn diese schon als nächster GCD
gemeldet ist. Das kann den Ablauf nie **starten**, weil die Meldung ihrerseits Spontaneität voraussetzt. Deshalb fällt
Spontaneität auch dann, wenn eine Wiederbelebung ansteht und mit ihr hinausginge (`RaiseGoes`).

Was dabei bewusst **nicht** geschieht, ist die Lehre aus einer Regression, die im Spiel des
Auftraggebers Schaden angerichtet hat und vollständig zurückgenommen wurde (`AUDIT_LOG.md` C37):

| | Verworfener Entwurf | Geltender Entwurf |
|---|---|---|
| GCD-Pfad | meldete die Wiederbelebung als nächsten GCD | unverändert |
| Dispatcher | endete im Wiederbelebungsblock vor Heilung und Schaden | läuft normal durch |
| `nextGCD` | wurde zur Wiederbelebung umgeschrieben — jeder Leser im Baum folgte ihm (C37), darunter Schimmerschild beim Beschwörer | unverändert |
| Dauer | griff dauerhaft, solange ein Toter dalag | höchstens ein Frame je Gelegenheit, danach durch `HasSwift` gesperrt |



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

Der Zweig feuert im späten Webfenster (`CanLateWeave`: Rest höchstens 45 % des GCD, Webzeit reicht, keine
Animationssperre). Der GCD-Pfad (`RaiseSpell`) nennt Swiftcast erst, wenn vor dem GCD keine Fähigkeit mehr passt
(`ActionHelper.AbilityClipWindow`, das gemessene Fenster w). Upstream nennt ihn dort seit 7.5.8.29 ab dem Tod, weil eine
feste Grenze von 0,5 s mit der Ausführungssperre zusammenfiel und Swiftcast nie hinausging („Ursache“). Dasselbe Ziel
erreicht hier das späte Webfenster. Ab dem Tod genannt, fiele Swiftcast in jedes Fenster, das keine andere Fähigkeit
braucht, meist ins erste: Die Wiederbelebung käme nicht früher, und die gemessenen Verluste an andere Heiler kehrten
zurück; außerdem hielte jede Fähigkeit, die auf den nächsten Zauber schaut, Swiftcast für ihn. Aus Upstreams Änderung
folgt aber, dass die feste Grenze keinen Grund hat; deshalb gilt das gemessene Fenster. Die Wiederbelebung kommt mit dem nächsten GCD so früh wie mit dem ersten Webfenster – wann im
laufenden GCD Swiftcast fällt, ändert ihren Zeitpunkt nicht –, das erste Fenster bleibt für Ex Machina, das die
Wiederbelebung dann mitnimmt, und die Spanne, in der ein anderer zuvorkommt, schrumpft von fast einem GCD auf höchstens
45 % davon. *Gegenthese 2 – Option falsch:* Ein anderes oGCD nimmt das späte Fenster. Widerlegt: `EmergencyAbility`
steht vor allen übrigen Fähigkeiten des Spielers, der Zweig steht in ihr nach den Notfällen und den Notfallfähigkeiten des Jobs. Steht eine davon im selben Fenster an (Thin Air, Divine Caress), fällt Swiftcast einen Webplatz später oder mit `SwiftcastBeforeGcd` unmittelbar vor dem nächsten GCD. *Preis:* Ein GCD
mit langer Wirkzeit lässt das späte Fenster erst nach dem Wirken offen; dort fällt Swiftcast sofort danach. Bleibt nach
dem Wirken nur die Einschiebesperre – 2 s Wirkzeit bei 2,5 s GCD (Cure II, Medica II) –, öffnet sich keines,
und der GCD-Pfad setzt Swiftcast am Ende des GCD statt des nächsten Zaubers („Zwischen verketteten Heilzaubern“).
- *Wechselwirkungen:* Ex Machina des Weißmagiers (`WHM_Reborn`, erstes Fenster bei anstehender Wiederbelebung) und jede
  andere Fähigkeit behalten das erste Fenster; die Wiederbelebung nimmt Ex Machina mit. Belegen zwei frühe Fähigkeiten
  das Fenster so, dass die Animationssperre der zweiten über das späte Fenster reicht, setzt der GCD-Pfad Swiftcast
  selbst, sobald keine Fähigkeit mehr vor den GCD passt (`RaiseSpell`); ausgeführt wird er am Punkt 0, und die
  Wiederbelebung folgt nach seiner Ausführungssperre, rund 0,6 s später als ein ungestörter GCD. Beim Rotmagier geht Dualcast vor Swiftcast und
  berührt den Zweig nicht.
- *Gegenthese 1 – kein Defekt:* widerlegt an den drei Fällen mit belegtem erstem Fenster und den fünf fremden
  Sofort-Wiederbelebungen in der Spanne bis zum nächsten GCD (Mitschnitte vom 10. und 11.11.2026,
  „Im späten Webfenster, nicht im ersten“). Zweimal (Babil, M4) begann RSR erst 2 bis 3 s nach der Todeszeile, ohne
  Zeile im Protokoll. Das passt zur alten Regel (Schluss, nicht gemessen): Ein Tod nach dem ersten Webfenster wartete
  auf das erste Fenster nach dem nächsten GCD, also bis zu einem GCD. Das späte Fenster liegt im selben GCD; die Zeile
  „raise: …" nennt die Zeit je Toten.
- *Gegenthese 3 – ausgeliefert, und nichts ändert sich:* Mit „Raise with Swiftcast or Dualcast" aus greift der Zweig
  nicht, wie vorher und gewollt. Kommt ein anderer Heiler im späten Fenster zuvor, verfällt Swiftcast weiter im nächsten
  Zauber; die Spanne dafür ist nur kürzer. Was bleibt, zeigt die Zeile „raise: …" je Toten.
- *Ausgeschlossen:* Swiftcast in jedem Webfenster – er fällt dann weiter früh, und ein anderer Heiler hat fast einen GCD,
  um zuvorzukommen. Ex Machina zurückstellen – das behebt nur den Fall mit belegtem erstem Fenster und kostet dem
  Weißmagier die Mana-Ersparnis der Wiederbelebung. Swiftcast bei laufendem Status zurückhalten, bis ein weiterer Toter
  kommt – der nächste Zauber mit Wirkzeit verbraucht ihn, und RSR müsste dafür GCDs auslassen; ein weiterer Tod in den
  10 s des Status ist selten, der Ausfall von bis zu vier GCDs sicher.

**Zwischen verketteten Heilzaubern: Spontaneität geht vor der nächsten Heilung (A1628).** Nach einem Heilzauber von 2 s
Wirkzeit passt keine Fähigkeit vor den GCD. Dort fragt der GCD-Pfad nach Spontaneität, bevor er die nächste Heilung wählt
(`SwiftcastBeforeGcd`), hinter der Heilung für ein Mitglied der kritischen Klasse (`CriticalHealGcd`). Der Befehl zur Wiederbelebung
fragt dasselbe, bevor er hart wirkt (A1791): Ist der GCD frei, kostet Spontaneität nur ihre Animationssperre, der Hartwirk 8 s. Der Befehl endet erst mit der Wiederbelebung, nicht mit Spontaneität.
- *Warum:* Der Wiederbelebungsblock steht mit der Vorgabe hinter Heilung und Abwehr. Stünde die Frage nur dort, käme sie nie,
  solange ein Lebender unter der Heilschwelle steht: Der Weißmagier wirkt Cure II nach Cure II, und der Nebenheiler liegt mit
  bereiter Spontaneität daneben. In jedem anderen GCD ginge Spontaneität im Webfenster vor derselben Heilung.
- *Gemessen* (29 ACT-Mitschnitte, 159 eigene Wiederbelebungen mit Spontaneität): In 146 lag kein Zauber mit rund 2 s Wirkzeit zwischen
  Tod und Druck, Median 3,0 s. In 13 lagen einer oder mehr davor; mit einem 10,5 s (10 Fälle), mit zweien 19,5 s, mit drei oder
  mehr 32,6 s (2 Fälle). Ein Teil davon sind Heilungen, die ein Leben retten; die gehen weiter vor.
- *Preis:* Die Heilung kommt einen GCD und die Ausführungssperre von Spontaneität später, rund 3,1 s. Wer so lange nicht
  warten kann, steht in der kritischen Klasse.
- *Falsifikation:* (1) *Kein Defekt, die Kette endet bald:* widerlegt an den 13 Fällen. (2) *Option falsch, ein Raidwide trifft
  zwei Verletzte:* Rechnet die Vorausschau sie unter die kritische Schwelle, geht ihre Heilung vor; sonst überleben sie ihn,
  und der Aufgehobene heilt danach mit. (3) *Ausgeliefert, und nichts ändert sich:* wo die Heilungen sofort wirken oder nur
  1,5 s dauern; dort bleibt ein Webfenster.

**Im Laufen und vor einer Fläche: gefragt wird die sofortige Wiederbelebung (A1628).** Bevor RSR Spontaneität drückt,
fragt es, ob die Wiederbelebung danach hinausginge (`RaiseGoes`). Danach hat sie keine Wirkzeit mehr. Gefragt wird sie
deshalb so, als liefe Spontaneität schon (`IBaseAction.AsWithSwiftcast`): ohne die Sperren, die nur einen Zauber mit
Wirkzeit betreffen – Laufen, Rückstoß, die Wirkzeitgrenze von BossMod, eine Fläche, die vor dem Ende der 8 s Wirkzeit
landet, die Vorhersage der eigenen Schritte –, und ein verlangter Sofortzauber-Status (Verraise) gilt als vorhanden.
Mana, Reichweite, Sicht, Stufe und das Zurückhalten durch die Rotation zählen wie sonst.
- *Warum:* Mit der Wirkzeit gefragt, scheitert die Frage in jedem Augenblick, in dem der Heiler läuft, und Spontaneität
  bleibt liegen, bis er steht – gerade in der Mechanik, in der jemand gefallen ist, und obwohl beide Aktionen im Laufen
  gehen.
- *Gemessen* (29 ACT-Mitschnitte, Spontaneität mit folgender Wiederbelebung, Geschwindigkeit aus den Positionen vor und
  nach dem Druck): RSR drückte sie in 2 von 189 messbaren Fällen im Laufen (über 2 Yalm je Sekunde davor und danach),
  andere Wiederbeleber in 63 von 352. In 33 seiner 189 Fälle lief er bis zum Druck. Lief er zwischen Tod und Druck
  höchstens 0,5 s, vergingen im Median 1,4 s (101 Fälle), lief er mindestens 1 s, 9,6 s (45 Fälle). Ein Teil davon ist
  Weg in die Reichweite von 30 Yalm, der bleibt.
- *Wo:* im Webfenster (`EmergencyAbility`) und, wenn der GCD im Laufen leer steht oder keine Fähigkeit mehr davor passt, im
  GCD-Pfad (`RaiseSpell`). Beide stellen dieselbe Frage. Sie geht über die Wiederbelebung der Rotation und die des Inhalts:
  Variant Raise und Lost Arise haben ebenfalls eine Wirkzeit.
- *Bilanz:* Der Tote steht bis zu mehreren Sekunden früher auf, in den gemessenen Fällen mit Laufen im Median rund 8 s,
  soweit er in Reichweite lag. Preis: Spontaneität kann im Laufen fallen, und das Ziel gerät danach außer Reichweite oder
  Sicht; dann geben die Heiler ihre GCDs sofort frei, weil der Tote kein Kandidat mehr ist, und der nächste Zauber mit
  Wirkzeit nimmt den Status; der Tote wartet dann auf die Abklingzeit oder einen voll gewirkten Zauber. Zwischen Druck und
  Wiederbelebung liegen höchstens 45 % eines GCD, rund 1,1 s, in denen der Laufende rund 7 Yalm weit kommt.
- *Optionen:* Nullvariante (warten, bis er steht); nur die Bewegungsprüfung überspringen (`skipCastingCheck`) – ließe
  Rückstoß, Wirkzeitgrenze und ankommende Fläche stehen, die eine sofortige Wiederbelebung ebenso wenig betreffen;
  gewählt: die Frage nach der Aktion, die wirklich folgt.
- *Falsifikation:* (1) *Kein Defekt, er lief nur außer Reichweite:* Dann drückten andere im Laufen ebenso selten; sie tun
  es siebzehnmal so oft. (2) *Option falsch, im Laufen ist er in Gefahr:* Spontaneität und die sofortige Wiederbelebung
  halten ihn nicht an. (3) *Ausgeliefert, und nichts ändert sich:* wo er steht, wo Spontaneität abklingt oder wo „Raise
  with Swiftcast or Dualcast“ aus ist.

**Spontaneität vor einer Heil- oder Abwehrfähigkeit im späten Webfenster: Preis.** `EmergencyAbility` steht vor den
übrigen Fähigkeiten; fällt Spontaneität, geht eine Heil- oder Abwehrfähigkeit frühestens eine Animationssperre später
(rund 0,6 s). Die Heilfähigkeit für ein Mitglied der kritischen Klasse geht dann noch vor dem GCD und schiebt ihn
(Konzept 07, „Die Notfallheilung zwischen zwei Zaubern“); jede andere folgt nach der Wiederbelebung, die als Sofortzauber
zwei Webplätze lässt. *Ausgeschlossen:* die Fähigkeit zuerst – vor dem GCD passt dann meist nur sie, und der Tote wartet
einen ganzen GCD statt einer Animationssperre des Lebenden.

**Abwehr-GCDs warten wie die Heilung, solange Spontaneität für den Toten läuft (A1628).** Das Prädikat ist eines für alle
vier Heiler (`RunningSwiftKeptForRaise`), ihre Option „Enable Swiftcast restriction: only allow Raise while Swiftcast is
active“ schaltet es. Es gilt beim Gelehrten und beim Astrologen auch für die Barriere-GCDs (Accession, Concitation; Helios
Conjunction und Aspected Benefic unter Neutral Sect, Macrocosmos). Weißmagier und Weiser haben keinen Abwehr-GCD.
- *Im Kampf:* Der Astrologe hat unter Neutral Sect Spontaneität für den toten Tank gedrückt, ein Raidwide ist angekündigt.
  Ohne die Regel nähme Helios Conjunction (1,5 s Wirkzeit) die Spontaneität, und der Tank läge, bis sie wieder bereit ist oder 8 s hart
  gewirkt sind. Mit ihr steht der Tank auf, und die Barriere folgt einen GCD später.
- *Auch die Abwehr ohne Wirkzeit wartet* (Macrocosmos, Aspected Benefic, Accession): Sie ließe Spontaneität stehen, aber der Text der
  Option sagt, dass unter ihr nur die Wiederbelebung geht, und der Tote stünde einen GCD später auf.
- *Preis:* Landet der Raidwide in diesem GCD, fehlt die Barriere. Wäre jemand dadurch in der kritischen Klasse, ginge die
  Heilung oder Barriere, die ihn erreicht, schon vor Spontaneität („Spontaneität wartet auf eine Heilung, die ein Leben
  rettet“).
- *Freigegeben* werden die GCDs, sobald die Wiederbelebung nicht hinausginge: der Tote außer Reichweite oder Sicht, zu wenig
  Mana, ein Inhalt, der nur eigene Mittel zulässt.

**Thin Air vor der Wiederbelebung, wo es ihr keine Zeit nimmt (A1617).** Folgt eine Wiederbelebung (Konzept 01, „Thin Air für die
Wiederbelebung nur, wo sie folgt“), geht Thin Air in jedem Webfenster davor, nicht nur im ersten nach einem GCD, wenn eines gilt:
- *Spontaneität läuft schon, klingt ab oder ist nicht im Spiel* (Hartwirken): Nichts anderes braucht den Platz.
- *Beide passen noch vor den GCD:* Der Rest ist größer als das gemessene Webfenster beider Aktionen zusammen (`AbilityWindowFor`).
- *Die MP reichen nicht für diese und eine weitere Wiederbelebung:* Dann ist die Ladung mehr wert als der Zeitverlust. Spontaneität
  geht am Punkt 0 des GCD, und die Wiederbelebung kommt um ihre Ausführungssperre später, rund 0,6 s.

Sonst geht Spontaneität, und Raise kostet 2400 MP. Geht vorher noch eine Heilung hinaus, die ein Leben rettet, wartet Thin Air wie
Spontaneität („Spontaneität wartet auf eine Heilung, die ein Leben rettet“): Der nächste Zauber verbrauchte es.
- *Gemessen* (Mitschnitt vom 24.12.2026, 26 Wiederbelebungen des Weißmagiers): 13 mit Thin Air. Von den 13 ohne lag bei 8 noch eine
  Ladung bereit: Dreimal belegte Assize oder Tetragrammaton das erste Fenster; viermal war es die letzte Ladung, die erst für ein schon
  feststehendes Raise freigegeben war (behoben, Konzept 01); einmal ging nur Spontaneität voraus.
- *Im Kampf:* Der Weißmagier drückt nach Dia Assize, dann stirbt der Nahkämpfer. Nach Dia bleibt meist nur noch Platz für
  Spontaneität; bei 7000 MP belebt er ihn einen GCD später für 2400. Bei 4000 MP geht Thin Air vor, und die zweite Wiederbelebung danach
  ist noch bezahlbar. Ist Spontaneität schon gedrückt oder klingt sie ab, geht Thin Air in beiden Lagen.
- *Optionen:* nur das erste Fenster (ließ die Ladung in den drei Fällen liegen; nach einem Zauber mit Wirkzeit nahm Thin Air Spontaneität den
  einen Platz); in jedem Fenster, wie Upstreams Fassung für `BeirutaWHM` (verzögert die Wiederbelebung auch bei vollen MP); der Platz und
  die MP entscheiden – gewählt.
- *Falsifikation:* (1) *Kein Defekt:* Eine Wiederbelebung bei vollen MP braucht die Ladung nicht. Richtig, deshalb verzögert sie dann nichts;
  wo der Platz frei ist, spart sie 2400 MP, sechs Schadenszauber. (2) *Option falsch:* Die Ladung fehlt beim nächsten Toten. Sie ist
  dafür zurückgehalten („Reserve the last charge for raise“) und lädt in 60 s nach. (3) *Ausgeliefert, und nichts ändert sich:* ohne
  Ladung, unter Stufe 58, oder wenn der Tod immer in den letzten Einschub fällt. Die Spur nennt jede Ladung vor einer Wiederbelebung.

**Warum der Swiftcast-Zweig nichts verdrängt.** Nach ihm steht in `EmergencyAbility` nur ein Zweig: Second Wind für
Nahkämpfer und physische Fernkämpfer bei Doom-Status. Für einen Rezzer ist dort nichts, was ausfallen könnte. Verbraucht
wird ein Einschiebefenster, einmal je Gelegenheit.

**Die übrigen langen Spannen sind gewollt (A693).** In zwei Fällen seiner Mitschnitte vergingen 12,6 und 17,8 s bis
Swiftcast. *World of Darkness 18:24:* Der Leichnam lag 31 bis 36 Yalm entfernt (Positionen der Aktionszeilen), also
außerhalb der 30 Yalm der Wiederbelebung, bis der Spieler 1 s vor Swiftcast auf 23 Yalm herankam. *Cuff of the Son
19:20:* Zwei lebende Mitglieder standen bei 0 % Vorhersage („critical class" im Protokoll), RSR heilte sie über fünf
GCDs, dann folgte Swiftcast. Die Heilung eines Lebenden, der sonst stirbt, geht vor der Wiederbelebung eines Toten
(Sicherheit der Gruppe) – mit `RaisePlayerFirst` aus (Vorgabe), solange Spontaneität für die Wiederbelebung noch nicht
läuft. Läuft sie, halten die vier Heiler jeden Heil- und Abwehr-GCD zurück, auch den sofortigen, außer der Sofortheilung für ein kritisches Mitglied (`SwiftRaisePending`, Konzept 02,
„Heiler (WHM · AST · SGE · SCH)“, „Identisch in allen vier“, Punkt 1), und die Wiederbelebung nimmt den nächsten GCD;
mit der Einstellung an geht sie vor jeder Heilung.

**Spontaneität wartet auf eine Heilung, die ein Leben rettet (A1368).** Ist der nächste GCD eine Heilung, die ein Mitglied der kritischen
Klasse erreicht, fällt Spontaneität nicht für eine Wiederbelebung. Fiele sie, hielten die Heiler genau diese Heilung
zurück, die Wiederbelebung nähme den GCD, und der Lebende stürbe am nächsten Treffer.
- *Gefragt wird die Heilung, nicht der Zustand:* Steht jemand in der kritischen Klasse, den keine Heilung erreicht (außer
  Reichweite, außer Sicht, kein Mana), hält nichts die Wiederbelebung auf.
- *Ausgenommen* sind `RaisePlayerFirst` an und dein eigener Wiederbelebungsbefehl.
- *Läuft Spontaneität schon,* wenn das Mitglied kritisch wird, entscheidet die Wirkzeit der Heilung (A1610). Eine Heilung
  mit Wirkzeit verbrauchte Spontaneität, und der Tote wartete auf ihre Abklingzeit; sie bleibt zurückgehalten, und die
  Wiederbelebung nimmt den GCD. Eine Heilung ohne Wirkzeit lässt den Status stehen: Im Mitschnitt vom 24.12.2026 lief er
  nach Afflatus Solace und nach Regena je über 2 s weiter (ein Fall je Aktion). Sie geht an das kritische Mitglied, und die
  Wiederbelebung folgt im nächsten GCD, solange Spontaneität diesen noch erreicht (Restzeit über `WeaponRemain +
  WeaponTotal`); sonst geht die Wiederbelebung. Fähigkeiten zur Heilung gehen in jedem Fall dazwischen.
  - *Welche Heilungen:* GCDs, deren Wirkzeit im Spielblatt null ist und die sofort heilen – beim Weißmagier Afflatus Solace und
    Afflatus Rapture, beim Astrologen Aspected Benefic, beim Weisen Eukrasia mit Eukrasian Diagnosis oder Eukrasian
    Prognosis, beim Gelehrten Manifestation und Accession unter Seraphism. Regen zählt nicht: Es heilt erst mit den Ticks
    und hält niemanden am Leben, der am nächsten Treffer stirbt. Der Weise braucht zwei GCDs, der erste davon ist kurz
    (Eukrasia: 1 s Abklingzeit).
  - *Preis:* Der Tote steht einen GCD später auf. Wer keine Sofort-Heilung bereit hat – der Weißmagier ohne Lilien, der
    Gelehrte ohne Seraphism –, belebt wieder wie bisher.
  - *Ort:* `CriticalHealGcd` fragt die Heil-GCDs der Rotation ein zweites Mal mit `IBaseAction.InstantHealOnly`; die Sperre
    `SwiftRaisePending` der vier Heiler gibt in diesem Durchgang frei, und `BaseAction.CanUse` weist jede andere Heilung ab.
- *Preis:* Der Tote steht einen GCD später auf, bei anhaltender Not mehrere.
- *Falsifikation:* (1) *Kein Defekt:* Die Heil-Fähigkeiten retten ihn; dann ist er vor dem GCD nicht mehr kritisch, und
  Spontaneität fällt. (2) *Option falsch:* Der Tote ist der einzige andere Heiler und fehlt der Heilung; wer lebt, fällt
  sonst sicher, und zwei Tote kosten mehr. (3) *Ausgeliefert, und nichts ändert sich:* wo der kritische Zustand erst nach
  Spontaneität eintritt; dort greift die Regel zur laufenden Spontaneität.

Welcher Weg Spontaneität im Fall Cuff of the Son fünf GCDs lang zurückhielt, ist unbelegt. Damit die Ursache einer Spanne, die ein Mitschnitt nicht erklärt,
sichtbar wird – außer Sicht, nicht anwählbar, in Bewegung, eine fremde Wiederbelebung –, schreibt `GetDeath` für jedes
tote Gruppenmitglied bei jedem Wechsel des Grundes eine Zeile in `DefenseTrace.log`: „raise: Name dead X s, Y y - …“,
mit der Zeit seit RSR es tot sah und dem Abstand; „a candidate" heißt, es ist Ziel der Wiederbelebung. Die Zeile gibt es
nur bei einem Wechsel, sie ist nicht an jedes Bild gebunden.

**Der Zielüberschreibungs-Fallstrick.** Wiederbelebungsaktionen führen keinen eigenen Zieltyp, sie
sind nur `IsFriendly`; ihr Ziel stammt aus `TargetType.Death`, das ausschließlich der GCD-Pfad setzt.
Eine Wirkbarkeitsprüfung im Fähigkeitenpfad ohne diese Überschreibung durchsucht die falsche Menge —
und `CanUse` weist als Nebenwirkung `Target` zu, ließe die Aktion also auf ein fremdes Ziel zeigen.
`RaiseGoes` setzt die Überschreibung selbst und stellt den vorherigen Wert wieder her,
statt ihn zu löschen, weil der Fähigkeiten-Dispatcher eigene Überschreibungen um seine Zweige legt.

Für **Gegenstände** gilt das Umgekehrte: `BaseItem` liest `DataCenter.DeathTarget` in `CanUse` wie in
`Use` unmittelbar und kennt das Überschreibungssystem nicht. Eine Überschreibung um den Federzweig
wirkte deshalb nichts und täuschte eine Zielwahl vor, die nicht stattfindet; sie ist entfernt.

## Anwendungsfälle

Die Fälle folgen den Größen, die den Pfad steuern: Einhängepunkt, Zustand von Spontaneität, Hartwirk-Modus, Bezugsmenge,
Feder, Zeitpunkt, Ziel.

### Die zwei Einhängepunkte

Der Wiederbelebungsblock existiert **zweimal**, und eine Einstellung entscheidet, welcher läuft:

| `RaisePlayerFirst` | Ort | Was davor gewinnt |
|---|---|---|
| an | `CustomRotation.GCD`, Zweig nach `ProvokeGCD` | Notfall, Unterbrechung, das Stoppen eines gegnerischen Wirkens (`StopEnemyCast`) und der Schlaf eines weiteren Angreifers in den Tiefen Gewölben (`SleepFurtherAttacker`), beide mit Ausnahme von Dualcast, das in die Wiederbelebung geht („Zustand von Spontaneität“), Reinigung, Provokation |
| **aus (Vorgabe)** | `CustomRotation.GCD`, Zweig nach `DefenseSingleGCD`, vor `GeneralGCD` | zusätzlich `MoveForwardGCD`, **die gesamte Heilung** und die Flächen- und Einzelziel-Verteidigung |

Die Tabelle gilt für die Wiederbelebung selbst. Ist Spontaneität bereit, fällt sie im Fähigkeitenpfad oder, wo nach einem langen
Zauber keine Fähigkeit passt, vor dem Heilblock des GCD-Pfads („Zwischen verketteten Heilzaubern“), und
geht mit der Vorgabe jeder Heilung vor außer der, die ein Leben rettet („Spontaneität wartet auf eine Heilung, die ein
Leben rettet“). Hinter jeder Heilung und Abwehr steht sie nur, wo keine Spontaneität kommt: Hartwirken bindet 8 s, und wer
sie einem Verletzten vorzieht, riskiert ihn. „Raise before healing or mitigating“ nimmt auch diese Fälle vor.

### Zustand von Spontaneität

| Zustand | Weg | Ergebnis |
|---|---|---|
| läuft (`HasSwift`), Einstellung an | Sofort-Stufe in `RaiseSpell` (Spontaneität läuft oder war die letzte Aktion) | Wiederbelebung sofort, ohne Wirkzeit |
| läuft, Einstellung aus | Sofort-Stufe über `RunningSwiftGoesToRaise` | erst die nächsten Zauber; die Wiederbelebung nur im letzten GCD, bevor der Status abliefe |
| bereit, Einstellung an | Einschiebefenster (`EmergencyAbility`) | zündet, danach wie „läuft, Einstellung an“ |
| in Erholung, Einstellung an | Hartwirk-Zweig | Hartwirk, **nur im Stehen** — die Hartwirk-Stufe von `RaiseSpell` verlangt `!IsMoving` |
| bereit, Einstellung aus | Hartwirk-Zweig über `!SwiftcastComingForRaise` | Hartwirk im Stehen |
| `NoHardCast` **und** Einstellung aus | keiner | keine Wiederbelebung — beide Wege bewusst abgeschaltet, kein Defekt |

Der Rotmagier fällt aus der Reihe: Dualcast steht in `StatusHelper.SwiftcastStatus`, also ist `HasSwift` nach jedem
hartgewirkten Zauber wahr und die Sofort-Stufe greift mit eingeschalteter Einstellung ohnehin; mit ausgeschalteter nimmt
der nächste Zauber das Dualcast, und Verraise kommt mit einem späteren („Mit der Einstellung aus geht ein laufender
Swiftcast oder Dualcast erst dann in die Wiederbelebung, wenn er sonst ungenutzt abliefe“). Hartgewirkt
wird Verraise (10 s) nur mit der Einstellung aus; mit ihr verlangt es einen Sofortzauber-Status.

**Rotmagier: Swiftcast und Dualcast tragen Verraise gleich (A1630).** Verraise verlangt einen der Status, die einen Zauber
sofort machen (`StatusHelper.SwiftcastStatus`), nicht Dualcast allein. Läuft beim Tod kein Dualcast, fällt Swiftcast im
späten Webfenster und Verraise geht als nächster GCD, auch im Laufen; läuft es, geht Verraise ohne Swiftcast.
- *Warum:* Verlangt es Dualcast allein, drückt RSR Swiftcast nie dafür, obwohl er für die Wiederbelebung zurückliegt: Der
  Rotmagier wirkt erst Jolt III und belebt einen GCD später, im Laufen gar nicht.
- *Gemessen* (29 ACT-Mitschnitte, andere Rotmagier): 68 Verraise unter Dualcast, Median 8,6 s nach dem Tod; 19 unter
  Swiftcast, Median 6,6 s; 2 unter beiden; 1 ohne, 34,9 s.
- *Swiftcast, obwohl Dualcast unterwegs ist?* Nach Jolt III bleiben von 2,5 s Abklingzeit 0,5 s. Darin passt keine Fähigkeit,
  und bis zum freien GCD ist Dualcast da.
- *Mit „Raise with Swiftcast or Dualcast“ aus* wirkt er Verraise hart, wo „Hard-cast raise“ es erlaubt, wie dessen Text sagt.
  Dualcast geht weiter an die nächsten Zauber.
- *Falsifikation:* (1) *Kein Defekt, Dualcast kommt sowieso:* nicht im Laufen, nicht ohne Gegner, und sonst einen GCD später.
  (2) *Option falsch, der Burst reißt ab:* „Prevent raising during burst combos“ hält Verraise und Swiftcast zusammen zurück.
  (3) *Ausgeliefert, und nichts ändert sich:* wo Dualcast beim Tod läuft.

**Hält die Rotation die Wiederbelebung für Schaden zurück, fällt auch Swiftcast nicht (A1630).** Zwei Schalter tun das:
„Prevent raising during burst combos“ (Rotmagier, ab Werk aus) unter Manafication, Embolden, in der Nahkampffolge und ihren
Abschlüssen; „Raise while in solar bahamut“ (Beschwörer, ab Werk an), ausgeschaltet unter Solar Bahamut. Ab Werk belebt
jeder sofort: Sicherheit vor Schaden. Wer umstellt, wählt den Schaden, und der Text nennt den Preis. `RaiseGoes` fragt die
Wiederbelebung der Rotation, nicht die Aktion; sonst liefe Swiftcast im Burst ab oder ginge an einen Schadenszauber, und
nach dem Burst fehlte er dem Toten.

**Ein laufender Swiftcast oder Dualcast bleibt auch bei Rotmagier und Beschwörer für die Wiederbelebung** (A1279,
`RunningSwiftHeldForRaise`). Gerade wenn sie wiederbeleben, ist der Heiler meist tot, und ihre GCD-Heilung ist
freigegeben, weil kein anderer Heiler lebt oder ein Mitglied in der kritischen Klasse steht (Konzept 02, „Heiler (WHM ·
AST · SGE · SCH)“, „Identisch in allen vier“, Punkt 3). Mit `RaisePlayerFirst` aus steht die Heilung vor der
Wiederbelebung. Ohne Sperre nähme Vercure oder Physick den Status, der Tote bliebe beim Rotmagier zwei GCDs
länger liegen (Vercure, dann ein hartgewirkter Zauber für neues Dualcast), beim Beschwörer 8 s Wirkzeit oder bis zum nächsten Swiftcast.
- *Regel:* Die selbst gewählte GCD-Heilung eines Wiederbelebers, der kein Heiler ist, wartet, wenn ein Status läuft oder
  gerade gedrückt ist, er in die Wiederbelebung geht (`RunningSwiftGoesToRaise`) und die Wiederbelebung jetzt auch
  ausgelöst würde. Hält die Rotation sie zurück – der Rotmagier im Burst mit `PreventRaising`, der Beschwörer unter Solar
  Bahamut mit `SBRaise` aus –, bleibt die Heilung frei. Die Heilung kommt einen GCD später.
- *Ausnahme Rotmagier und kritische Klasse:* Sein Dualcast kommt mit dem nächsten Zauber wieder. Steht ein Lebender in der
  kritischen Klasse, geht Vercure zuerst, denn ein zweiter Toter kostet mehr als zwei GCD Verzug beim ersten. Beim
  Beschwörer gilt sie nicht: Swiftcast kommt erst nach seiner Abklingzeit wieder.
- *Heilen als Aufgabe:* Verlangt ein Gegner oder eine Figur Heilung bis zu einer Frist und schaffen es die Heiler nicht
  (Konzept 07, A516), bleibt die Heilung frei; die versäumte Frist trifft die ganze Gruppe.
- *Schlaf:* Ein Schlaf, der ein gegnerisches Wirken stoppen oder in den Tiefen Gewölben einen weiteren Angreifer
  ausschalten soll, wartet nach derselben Regel; vor geht er nur, wenn das Wirken nach der gelernten Tabelle ein Mitglied
  in die kritische Klasse brächte (Konzept 08, „Ein gegnerisches Wirken stoppen“, „Dualcast und ein Toter“).
- *Heilbefehl:* Drückt der Spieler selbst eine Heilung, geht sie. Die vier Heiler führen ihre eigene Sperre mit eigener
  Option (`SwiftRaisePending`).
- *Verworfen:* die Sperre in jede Rotation schreiben; sie fehlte dann in den fremden Rotationen beider Jobs und in jeder
  neuen. Die Wiederbelebung immer vor jede Heilung stellen; das ist `RaisePlayerFirst`, eine eigene Option. Nichts tun;
  der Status geht dann an eine kleine Heilung statt an ein stehendes Mitglied.
- *Falsifikation:* Kein Defekt, weil Rotmagier und Beschwörer selten heilen? Die Freigabe fällt genau mit dem Tod des
  Heilers zusammen, also mit dem Fall, in dem sie wiederbeleben. Option falsch, weil ein Verletzter in dem GCD stirbt? Wer
  so nahe am Tod ist, steht in der kritischen Klasse und geht beim Rotmagier vor; beim Beschwörer bleibt dieser Preis.
  Nichts ändert sich? Mit `RaisePlayerFirst` an stimmt das, dort steht die Wiederbelebung schon davor.

**Mit der Einstellung aus geht ein laufender Swiftcast oder Dualcast erst dann in die Wiederbelebung, wenn er sonst
ungenutzt abliefe** (seine Vorgabe, 03.11.2026: „bevor was verschwendet wird, ist es zu nutzen. das haben wir auch bei
heilungen, wo diese innerhalb eines zeitfensters zu nutzen sind. siehe glockenspiel oder den smn gruppenheal"; A504).
- *Regel:* `CustomRotation.RunningSwiftGoesToRaise`. Mit der Einstellung an immer. Aus nur, wenn der Status vor dem
  übernächsten GCD endet (Restzeit unter `WeaponRemain + WeaponTotal`), der nächste GCD also seine letzte Gelegenheit
  ist. Vorher nehmen ihn die nächsten Zauber für Schaden oder Heilung. Der Text der Einstellung sagt beides.
- *Warum:* Ohne die Regel verbrauchte die Sofort-Stufe einen laufenden Status ohne Blick auf die Einstellung (A402).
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
  einschaltet – Rotmagier „Use Swiftcast for damage" (A503), beim Beschwörer „Swiftcast for movement uptime: only use it
  on Ruby Rite/Slipstream while moving" samt seiner Unteroption zur Rangfolge und die vier Schalter von Upstream für
  Swiftcast auf Ruby Ruin, Ruby Outburst, Garuda und Ruby Rite (`AddSwiftcastOnLowST`, `AddSwiftcastOnLowAOE`,
  `AddSwiftcastOnGaruda`, `AddSwiftcastOnRuby`). Alle sind ab Werk aus, und ihr Text nennt den Preis: Stirbt jemand, während Swiftcast abklingt, braucht die Wiederbelebung ihre volle Wirkzeit. Den
  eingeschalteten Schalter als ausdrückliche Wahl zu werten, ist meine Ableitung (CLAUDE.md, „Spielweise"). Grund: Die
  Einstellung allein trennt beim Rotmagier Swiftcast nicht von Dualcast; wer sie für Schaden ausschaltet, verlöre auch
  laut ihrem Text die Wiederbelebung mit Dualcast.
- *Auch ein eingeschalteter Schadensschalter wartet, solange eine Wiederbelebung hinausginge* (`SwiftcastWaitsForRaise`, A1695): Liegt jemand in
  Reichweite, reichen die MP und ist „Raise with Swiftcast or Dualcast“ an, nimmt der Zweig der Wiederbelebung Swiftcast im späten
  Webfenster, und kein Schadensschalter nimmt ihn vorher. Der Schalter des Spielers entscheidet, ob Swiftcast zwischen den Toden für Schaden geht,
  nicht, ob ein Toter wartet. *Im Kampf:* Der Beschwörer läuft, „Swiftcast for movement uptime“ ist an, der Heiler liegt. Ohne die Regel fiele
  Swiftcast im ersten Fenster für Ruby Rite, bevor die Wiederbelebung ihn nennt.
  *Preis:* ein GCD Schaden im Laufen je Tod.
- *Leser:*
  - der allgemeine Zweig der Magier: Swiftcast auf einen Zauber ab 5 s Wirkzeit, der nicht die Wiederbelebung ist,
    beim Rotmagier Verthunder III und Veraero III (Spielblatt: 5,0 s);
  - Occult Comet;
  - der Swiftcast im Burst des Rotmagiers;
  - die Prüfung des Rotmagiers vor Enchanted Reprise in Bewegung: Ein zurückgelegter Swiftcast zählt dort nicht als
    verfügbarer Sofortzauber, sonst bliebe der Rotmagier im Laufen ohne GCD.
- *Ohne Wiederbelebung* gibt es nichts zurückzulegen: Schwarzmagier, Piktomant, jeder Job unter der Stufe seiner
  Wiederbelebung, auch synchronisiert. Die Reborn-Heiler nehmen Swiftcast nur für die Wiederbelebung.
- *Allein ebenso* (`DataCenter.SomeoneToRaise`, A1629): Ohne weiteres Mitglied der Gruppe und ohne Allianz, die „Who to raise“
  einschließt, kann niemand fallen, den er aufhebt; Swiftcast und das Mana der Wiederbelebung gehen in den Schaden. Mit der
  Wahl, die auch Fremde außerhalb von Inhalten aufhebt, bleibt beides zurückgelegt. Kommt ein Mitglied dazu, gilt die
  Rücklage ab demselben Bild. Im Kampf: Der Rotmagier in einem Einzelinhalt macht einmal je Abklingzeit aus einem Jolt III ein
  Verthunder III.
- *Fremde Rotationen* (A936; seine Präzisierung vom 19.11.2026: bearbeitbar, wo mit dem Fork verträglich, ohne
  inhaltliche Entscheidung von ihm). Seine Regel gilt für jeden Job, der mit Swiftcast wiederbelebt; ein Schalter für
  anderes ist erlaubt, wenn er ihn selbst einschaltet, ab Werk aus. Gemessen:
  - `BeirutaAST`, `BeirutaSGE`, `BeirutaWHM`: „[Movement] Use Swiftcast“ kam eingeschaltet, im Laufen auch für
    Schadenszauber; ihre eigene Rücklage hält Swiftcast nur, solange schon jemand tot ist. Im Fork ab Werk aus; der Text
    bleibt.
  - `ChurinSMN`: Swiftcast auf Ruby Ruin und Ruby Outburst unterhalb von Ruby Rite kam eingeschaltet. Im Fork ab Werk
    aus.
  - `BeirutaRDM`: Swiftcast ohne Schalter im Burst, für die Fenster von Fleche und Contre Sixte, im Laufen und als
    Füller. Im Fork nur, wo die zentrale Rücklage ihn freigibt (`SwiftcastForDamage`: „Raise with Swiftcast or Dualcast“
    aus oder unter der Stufe von Verraise). Acceleration bleibt in allen diesen Wegen.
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
    Gegner nötig, auch bei voller LP), dann Verraise mit Dualcast (A615, BossMods Magier-KI ebenso), sobald sein Mana für Verraise reicht (A1790): Vercure (500 MP) und Verraise (2400 MP) kosten zusammen 2900; ein früheres Vercure holt den Toten nie eher, und käme der Gegner oder Spontaneität zuerst zurück, fehlten die 500 MP für 7,5 s. Vercure geht über den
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
einen Heiler greift auch kein allgemeiner Weg, der Swiftcast legt, denn diese Wege sind auf `JobRole.RangedMagical`
eingeschränkt, etwa der allgemeine Zweig der Magier auf Zauber ab 5 s Wirkzeit –, und die Erholung tritt nie ein.
Ausgenommen sind die fremden Heiler-Rotationen mit eigenem Swiftcast-Schalter (`BeirutaAST`, `BeirutaSGE`, `BeirutaWHM`
mit „[Movement] Use Swiftcast“ im Laufen, `BeirutaSCH` im Laufen für Schilde, unter „Fremde Rotationen“): Legen sie ihn,
läuft seine Abklingzeit; am Hartwirken ändert das nichts, weil mit der Einstellung aus keine Spontaneität für die
Wiederbelebung kommt. Hinge das
Hartwirken an `SwiftcastPvE.Cooldown.IsCoolingDown`, würde niemand wiederbelebt; der Text der Einstellung sagt zu,
Spontaneität nicht *dafür* zu verwenden, nicht, das Wiederbeleben einzustellen. Mit der Einstellung an – der Vorgabe –
ändert sich nichts.

Verworfen ist `!SwiftcastComingForRaise` in allen Modi: Es hätte in den beiden Abwägungsmodi sofort hartgewirkt, sobald
Spontaneität in Erholung ist, und damit genau die Abwägung entfernt, die dem Wahlwert seinen Namen gibt.

### `HardCastRaiseType`

| Wert | Optionstext | Code prüft | Bewertung |
|---|---|---|---|
| `NoHardCast` | nicht hart wirken | kein Zweig | stimmig |
| `HardCastNormal` | „Raise while Swiftcast is on cooldown" | „kommt Spontaneität noch" | stimmig mit der Beschreibung der Einstellung: hartgewirkt auch bei bereitem Swiftcast, wenn „Raise with Swiftcast or Dualcast" aus oder Swiftcast nicht gelernt ist |
| `HardCastSwiftCooldown` | „Raise while Swiftcast's cooldown is longer than the Raise cast time" | die Abwägung; ohne kommenden Swiftcast keine | wie `HardCastNormal` |
| `HardCastOnlyHealer` | „Raise while Swiftcast is on cooldown and the other healers are dead" | Vorbehalt „kommt Spontaneität noch“ und Heiler-Bedingung | wie `HardCastNormal` |
| `HardCastOnlyHealerSwiftCooldown` | „Raise while Swiftcast's cooldown is longer than the Raise cast time and the other healers are dead" | beides | wie `HardCastNormal` |

Das Verhalten ist im Kampf richtig („Zustand von Spontaneität“,
„Hartwirken wartet nur auf eine Spontaneität, die auch kommt“): Mit der Einstellung aus kommt Swiftcast für die
Wiederbelebung nie, und an seiner Abklingzeit zu hängen hieße, niemanden aufzuheben. Die vier Optionstexte sprechen nur
von der Abklingzeit; den Fall, in dem Swiftcast nicht kommt, nennt die Beschreibung der Einstellung „Hard-cast raise“ an
einer Stelle für alle vier (A1280). Verworfen: den Satz in jeden der vier Texte schreiben – sie werden dreizeilig, und ihre
Übersetzungen fielen aus.

**Keine Rotation entscheidet daneben selbst über das Hartwirken (A401).** Der Weißmagier gab mit Thin Air und gesetztem
Wiederbelebungs-Flag in `GeneralGCD` das Ergebnis seines `RaiseGCD` zurück: Er wirkte Raise acht Sekunden lang hart,
auch unter `NoHardCast` und unter den beiden Heiler-Modi mit lebendem zweitem Heiler, und konnte er es nicht wirken,
weil er lief, wählte er gar keinen GCD – kein Dia, keine Lilie in der Bewegung. Thin Air macht die Wiederbelebung frei
von MP, nicht frei von Wirkzeit; ob hart gewirkt wird, beantwortet allein dieser Pfad, und er läuft vor `GeneralGCD`.
Der Zweig ist entfernt. `BeirutaWHM` (fremde Rotation) trug denselben Zweig (am Code bestätigt 19.12.2026); er ist
ebenso entfernt (A1199). Das ist mit dem Fork verträglich (A936) und keine Richtungsentscheidung, weil der
Einstellungstext bindet; im Kampf wirkt der Weißmagier dieser Rotation Raise mit Thin Air nur noch hart, wo der
Hartwirk-Modus es erlaubt, und im Laufen wählt er seinen nächsten GCD.

**Der zweite Halbsatz der Optionstexte, der von toten Heilern spricht, zählt Heiler, nicht Rezzer — Vorgabe des
Auftraggebers.** Die weitere Menge hätte das Hartwirken zurückgehalten, weil ein Beschwörer lebt, also aufgrund einer
Annahme darüber, was ein fremder Spieler mit einer Leiche tun wird. Im Kampf ist das der Unterschied, ob der Tote in der
Achtergruppe jetzt aufsteht oder auf jemand anderen wartet. Seine Anweisung ist der Optionstext: Diese Modi warten auf
Heiler und auf sonst niemanden. Die Stufenprüfung bleibt in beiden Fällen — ein Heiler unterhalb der
Wiederbelebungsstufe hat nichts, worauf zu warten wäre.

**Die Feder behält die weite Menge**, weil seine Vorgabe dort die umgekehrte ist und ausdrücklich
vom Rezzer spricht: Eine Phönixfeder fliegt, wenn niemand mehr überhaupt wiederbeleben kann.

**Der Vorbehalt „kommt Spontaneität noch“ fragt zusätzlich, ob Spontaneität dem Spieler überhaupt zur Verfügung steht.**
`IsCoolingDown` liest den Recast-Zeitgeber, und eine Aktion, die der Spieler nicht wirken kann, hat keinen laufenden.
Ohne eine Stufenprüfung meldete der Ausdruck für jeden Rezzer unterhalb der Spontaneitätsstufe — auch für den gesynchten
in älterem Inhalt — dauerhaft „Spontaneität ist bereit", schloss damit jeden Hartwirk-Zweig, während der
Spontaneitätspfad an `CanUse` scheiterte: **niemand wurde wiederbelebt.** Die Wiederbelebung kommt im Stufenaufstieg
deutlich vor der Spontaneität, die Lücke ist also eine ganze Stufenspanne und kein Randfall. `SwiftcastComingForRaise`
und `HardCastBeatsWaitingForSwiftcast` prüfen deshalb `EnoughLevel` mit; auf voller Stufe ändert das nichts (A86). Dasselbe gilt für eine Spontaneität, die der Spieler in
der Aktionsliste abgewählt hat: Sie klingt nie ab, stünde also immer bereit; beide prüfen deshalb auch `IsEnabled` (A1540).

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

Die Bezugsmenge folgt `RaiseType`. Bei `PartyOnly` und `PartyHealersOnly` bleibt es die Gruppe. Unter den Allianzmodi,
`All` („Raise everyone in the duty.") und `AllOutOfDuty` („Raise everyone.") zählt die Allianz mit, weil die anderen
Allianzen echte Gruppen mit eigenen Rezzern sind: Solange dort einer lebt, ist die Wiederbelebung deren Sache; lebt
keiner mehr, ist Hartwirken oder die Feder der einzige Weg, dass dort jemand hochkommt. Fremde in der offenen Welt
zählen nie — sie sind keine Reserve, und sie mitzuzählen blockierte beides praktisch immer. Upstream führt sie seit
7.5.7.5 in einer eigenen Liste (`TargetUpdater._outOfDutyPlayers`, A332).

**Ob der Spieler wiederbelebt, sagt die Wiederbelebung seiner Rotation, keine Liste von Jobs** (A1825,
`DataCenter.PlayerRaisesByJob`): Jede Basisklasse nennt ihre Aktion (`Raise`), und er kann es, sobald er deren Stufe hat. Der
Blaumagier nennt Engelsflüstern nur, solange es in seinem Set liegt. Eine Liste aus Heilern, Beschwörer, Hermetiker und
Rotmagier ließ ihn aus: Ohne Heiler-Mimikry suchte RSR gar keinen Toten, auch nicht auf den Befehl, hielt aber MP und
Spontaneität für die Wiederbelebung zurück. Liegt Engelsflüstern nicht im Set, hält RSR dafür auch nichts zurück. Von anderen
Blaumagiern ist das Set nicht lesbar; sie zählen nicht als Rezzer.

**Die Stufe gehört zur Rezzereigenschaft.** `PlayerRaisesByJob` prüft sie für den Spieler an der Aktion, `AnyLivingRaiser` für jedes
Mitglied: 12 für Heiler, Beschwörer und Hermetiker (die Klasse vor dem Beschwörer, mit derselben Wiederbelebung, A1694), 64 für den
Rotmagier. Ohne sie zählte ein Rotmagier unter 64 — jeder
stufensynchronisierte Durchgang durch ältere Inhalte — als lebender Rezzer und hielte die Feder zurück, die dort der
einzige Weg ist. Die Stufen der Mitglieder stammen aus dem Aktionsblatt (`DataCenter.RaiseLevel`,
`VerraiseLevel` über `LevelOf`; 12 und 64), wie die der eigenen Aktion. Die Stufe eines
Gruppenmitglieds stammt aus `ICharacter.Level`. Dass der Wert in einem synchronisierten Inhalt die synchronisierte Stufe
meldet, setzt WrathCombo voraus: Es zählt den Spieler nur dann als Teilnehmer einer FATE, wenn `LocalPlayer.Level`
höchstens deren Höchststufe ist (`InFATE`) — ein anderes Werkzeug, keine Spielquelle. Meldete er die wahre Stufe, zählte
ein unterstufiger Rezzer weiter als lebender Rezzer; die Prüfung wirkte dann nicht, schlechter als ohne sie wäre es
nicht.

### Die Phönixfeder

Verdrahtet im Fähigkeitenpfad (`CustomRotation.Ability`, nach `UseHpPotion`), hinter der Heilung und vor den
Angriffsfähigkeiten: Jemanden am Leben zu halten geht vor. Im GCD-Pfad fragt `CustomRotation.TryRaise` die Feder als
Letztes, wenn weder Spontaneität noch Hartwirken die Wiederbelebung bringt (Upstream c79f584a5, 26.11.2026). Die
Ausführungssperre in `DoAction` lässt sie durch, weil diese auf `nextAction is BaseAction` prüft und ein Gegenstand
keiner ist. Die Sperre davor in `CanDoAnAction` hält dagegen, solange der GCD nicht frei ist, jede Aktion im Fenster vor
ihm zurück, auch die Feder: Sie geht oberhalb des Fensters oder bei freiem GCD.

**Die Feder wirkt 8 s und teilt ihre Wiederverwendung mit allen Arzneien** (Spieldaten, xivapi, 26.10.2026: Item 4570
`CastTimeSeconds` 8, `Cooldowns` 360, Aktion 43336 Abklinggruppe 59, Reichweite 15 Yalm, UI-Kategorie „Medicine"; die
Abklinggruppe teilt sie mit allen Arzneien, Konzept 03, „Eine Wiederverwendung für alle Arzneien“). Seit Patch 7.3 ist
sie im Kampf in der offenen Welt und in einer Liste von Inhaltsarten erlaubt (Instanced Dungeons, Guildhests, 4-player
Trials, Treasure Dungeons, Deep Dungeons, Field Operations, Variant Dungeons), reicht 15 statt 5 Yalm, belebt auch
Spieler außerhalb der Gruppe, wirkt 8 statt 5 s und hat 360 s Wiederverwendung (offizielle Patchnotes 7.3, wörtlich gelesen 26.12.2026); Prüfungen
und Raids für acht nennt die Liste nicht. Im Kampf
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
- *Vor dem Heiltrank.* Ein Heiltrank sperrt die Feder für seine Wiederverwendung (NQ 75 s, HQ 67 s), die Feder sperrt
  Tränke für 360 s. Steht eine Wiederbelebung mit der Feder an und überlebt er ihre Wirkzeit, wartet der Heiltrank;
  kommt ein Tankbuster auf ihn (Cast auf ihn oder Vorhersage von BossModReborn, die ihn trifft), geht der Trank weiter,
  wie ihn der Notfallzweig auch dann nähme.

Jede Wartezeit schreibt `DefenseTrace.log` mit ihrem Grund, einmal je Wechsel. *Ausgeschlossen:* Die Tinktur im Burst
bleibt ohne Regel. Sie sperrt die Feder für 300 s (HQ 270 s), aber ab Werk nur in High-End-Inhalten („Tincture usage"),
wo die Feder im Kampf ohnehin nicht geht; wer sie überall erlaubt, hat das gewählt. Die Stelle im Fähigkeitenpfad
bleibt: Die Wirkzeit verschiebt den nächsten GCD um ihre Länge, und eine Wiederbelebung, wenn niemand sonst sie kann,
ist das wert.

Die Bedingung steht in `PhoenixDownItem.CanUseThis` und entspricht der Vorgabe des Auftraggebers: Lebt in der Bezugsmenge kein Rezzer mehr, wirft, wer eine Feder hat.

**Die eigene Wiederbelebung des Inhalts geht der Feder vor** (A1789, `DataCenter.PlayerRaisesByDuty`). Ein Krieger als Phantom-Chemiker (Revive, Stufe 3) oder Phantom-Weißmagier (Occult Raise, Stufe 4) belebt
sofort und alle 5 s wieder (Blatt Action 41634 und 49070, 01.01.2027); im Gewölbe-Modus gilt dasselbe für Variant Raise, solange es nicht abklingt (8 s Wirkzeit, 30 s Wiederverwendung). Variant Raise II im Kriterium verbraucht einen begrenzten Vorrat, den RSR nicht liest, und hält die Feder deshalb nicht zurück.
Der Fähigkeitenpfad fragt die Feder zwischen zwei GCDs, also vor dem Zauber: Ohne diese Regel bände sie ihn 8 s lang und nähme ihm für 360 s die Tränke, obwohl sein nächster GCD den Toten geholt hätte.
Klingt Variant Raise ab, geht die Feder: Sie ist schneller da. Ebenso Engelsflüstern des Blaumagiers, das 300 s abklingt (Blatt Action 18317, 01.01.2027): Bereit hält es die Feder zurück, abklingend nicht (A1825). Phantomjobs anderer Spieler zählen nicht als Rezzer: Ob der Client ihre Phantomstufe zeigt, ist unbelegt; die Feder geht dort weiter.

**Ein lebender Rezzer ohne Mana hält die Feder trotzdem zurück (A1629).** Wer aufsteht, hat meist 2200 MP und braucht 2400. In
29 ACT-Mitschnitten vergingen nach 364 Aufständen von Wiederbelebern bis dahin im Median 3,0 s, meist höchstens 9 s; die Feder
wirkt 8 s, bindet den Werfer so lange und nimmt ihm für 360 s die Tränke. Ihn abzuwarten, bringt den Toten im Mittel früher
hoch. Der Text der Einstellung meint ihn mit: Er zählt jeden, der lebt und die Stufe hat.

Das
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

**Vor dem ersten Zeitpunkt wartet RSR nicht.** „Raise delay range" (`RaiseDelay2`) ist ab Werk 0 bis 0 s: Die Wartezeit
soll RSR weniger mechanisch aussehen lassen (so ihre Dokumentation), im Kampf liegt der Gefallene damit nur länger am
Boden. Wann er aufsteht, entscheidet er mit der Annahme selbst; den Wettlauf mit einem zweiten Wiederbeleber trägt der
Ausschluss fremder Wiederbelebungsziele (A293). Upstream hatte die Vorgabe 2025 mit dem neuen Namen auf 3 s gesetzt,
ohne Grund im Kampf; dieselbe Abwägung wie bei Unterbrechung und Provokation (Konzept 18,
„Tarnung: Zufallsverzögerungen“).

**Wirkt ein anderer Spieler gerade eine Wiederbelebung auf einen Leichnam, wählt RSR ihn nicht**
(`TargetUpdater.UpdateCastsByOthers`, `DataCenter.RaisedByOthers`, A293). Der `Raise`-Status erscheint erst, wenn die
Wiederbelebung landet; während eines acht Sekunden langen Hartwirkens blieb der Leichnam Kandidat, und RSR ohne
Spontaneität begann eine eigene Wiederbelebung auf ihn — zwei Casts für einen Leichnam, der langsamere verloren (seine
Meldung vom 15.10.2026). Den fremden Cast samt Ziel führt der Client für Gruppenmitglieder; BossModReborn liest ihn
ebenso, um ein Mitglied der Esuna eines anderen Heilers zu überlassen (`PartyHealth.Update`, ein anderes Werkzeug, keine
Spielquelle). Für NPC-Heiler (Trust, Duty Support) ist das ein Schluss, nicht belegt; fehlt der Cast, wählt RSR den
Leichnam wie jeden anderen. Erkannt wird die Wiederbelebung an den Spieldaten wie die eigene (`DeadTargetBehaviour` 1),
also für jeden Job und jede Sonderaktion. Bricht der andere ab, ist der Leichnam beim nächsten Durchlauf wieder
Kandidat; landet seine Wiederbelebung, schließt ihn der Status aus. Gilt auch mit eigener Spontaneität: Swiftcast bleibt
für einen Leichnam, den niemand versorgt. *Ausnahme (A693):* Läuft der eigene Swiftcast schon, landet RSRs
Wiederbelebung mit dem nächsten GCD; landet die fremde erst später als der nächste GCD und ein ganzer GCD danach, wählt
RSR den Leichnam trotzdem, aber erst nach jedem Toten, den niemand versorgt (`TargetUpdater.DropCaredFor`, A1630), außer er ist der
Tank, ohne den in der Gruppe keiner den Gegner hält („Vorgabe des Auftraggebers (25.09.2026)“): Liegen zwei
und hebt der andere Heiler einen von ihnen hart auf, geht die eigene sofortige Wiederbelebung an den zweiten; beide stehen, statt
dass zwei Zauber denselben aufheben. In Cuff of the Son (11.11.2026, 17:49) wich RSR mit laufendem Swiftcast einem voll gewirkten
Raise aus, der 9 s später landete; Swiftcast verfiel in Steinga. Jede Zurückstellung schreibt eine Zeile in
`DefenseTrace.log` („raise left to …", mit Ziel und Restzeit). Dieselbe Erhebung dient der Esuna (Konzept 07,
„Reinigung oder Heilung“).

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

- **Gleiche Landezeit:** Beide Casts laufen zu Ende, weil der Abbruch nur eine früher landende fremde Wiederbelebung
  kennt.
- **Die eigene Feder.** Sie wirkt 8 s; bis sie landet, trägt der Leichnam keinen `Raise`-Status. Für die eigene
  Zielwahl sperrt das Wirken jede weitere eigene Aktion; danach, bis die Statusrückmeldung eintrifft, liest der Leichnam
  auf unserer Seite weiter als tot. Dagegen steht die Zieleignung: Sie fragt nicht die eigene Buchführung, sondern den
  Client, der den eingereihten Vorgang kennt. Ein anderer Spieler erkennt die laufende Feder nur, wenn sein Werkzeug
  fremde Wirken mit Ziel liest; ob der Client das Wirken der Feder dafür als Aktion meldet, ist unbelegt.

### Zielauswahl und `RaiseType`

`PartyOnly` (Vorgabe) und `PartyHealersOnly` werden in `GetDeathTarget` getrennt behandelt; die Allianz-Varianten fügen
ohne Doppelzählung hinzu, weil die Allianzliste die eigene Gruppe nie enthält (`TargetUpdater.UpdateLists`: Allianz erst
im `else` nach `IsParty`, gelesen 16.11.2026); die eigene Menge `deathPartyIds` dafür hat Upstream mit 8eba51387
entfernt (Stand 16.11.2026). `GetPriorityDeathTarget` staffelt Tank, Heiler, Ersatzrezzer und Übrige, für jeden, der
wiederbelebt, auch für die Feder. Die Staffel folgt seiner Vorgabe vom 25.09.2026 („Vorgabe des Auftraggebers
(25.09.2026)“).

**Vorgabe des Auftraggebers (25.09.2026):** „der nebenheiler soll den hauptheiler vor dem tank rezzen", präzisiert: „ein
tank sollte aggro halten. heiler rezzen ist wichtig, aber wenn man in der zeit selbst totgeschlagen wird, bringt das
nichts." Die Staffel fragt deshalb, ob in seiner Gruppe noch ein Tank den Gegner hält (A1278,
`NoTankHoldsForTheParty`): Liegt ein Tank der Gruppe und steht keiner mehr, zuerst er, sonst der Heiler vor dem toten Tank.
Ein Tank, der schon wiederbelebt ist und nur noch annehmen muss, zählt als stehend.
- *Im Kampf:* Im 4er-Dungeon stirbt der einzige Tank und ein zweiter Wiederbeleber steht neben dem toten Heiler. Der Tank
  steht zuerst auf und nimmt den Gegner von dem, der wiederbelebt. In der Vollgruppe mit einem toten Tank und einem toten
  Heiler bleibt der Heiler zuerst.
- *Tote Tanks anderer Allianzgruppen* zählen nicht für die Frage: Den Gegner hält dort ein Tank irgendeiner Gruppe, und die
  Allianzliste nennt die Gruppe eines Toten nicht. Sie kommen nach den Heilern.
- *Ausgeschlossen:* nach der Zahl der toten Tanks fragen (`deathTanks.Count > 1`, Upstream, C36). In der Vollgruppe ist das
  dasselbe; in der leichten Gruppe ging der Heiler vor den einzigen Tank, und unter den Allianzmodi ging ein Tank vor den
  Heiler der eigenen Gruppe, sobald irgendwo zwei lagen.
- *Falsifikation:* Kein Defekt, weil im Dungeon nur ein Heiler wiederbelebt und nicht selbst tot sein kann? Beschwörer und
  Rotmagier beleben dort beide wieder, ebenso die Phönixfeder. Option falsch, weil der Tank nach dem Aufstehen schwach ist?
  Er hält trotzdem den Gegner, den sonst niemand hält. Nichts ändert sich? Bei einem Toten stimmt das.

**Abgleich (02.10.2026):** Das consolegameswiki, „Healer Guide" (Gemeinschaftsquelle), nennt dieselbe Ordnung:
„If both tanks are KO'd, raise a tank first. If both tanks are alive, raise your co-healer", danach Rotmagier und
Beschwörer, dann die übrigen Schadensausteiler — RSRs Staffel Tank/Heiler, Ersatzrezzer, Übrige. Es ordnet davor
„Heal yourself" und „Heal the tank(s)" ein: Lebende zu heilen ist billiger als Tote aufzuheben. Dem entspricht in RSR die Stellung
`RaisePlayerFirst = aus` (Abschnitt „Die zwei Einhängepunkte"); mit `an` steht die Wiederbelebung vor
jeder Heilung — für ihn als Tester sind beide Stellungen möglich. Abweichend vom Wiki: „Always use
Swiftcast to Raise" gilt bei ihm wörtlich — Swiftcast bleibt für Wiederbelebungen.

**Die Filter in `GetDeath`.** Ausgeschlossen ist eine Figur über 0 LP oder nicht anvisierbar; ein Toter, der sich noch
bewegt („Ein Toter in Bewegung: eine Antwort je 75 ms“), als Nichtmitglied Gegner ist („Ein totes Mitglied ist kein
Gegner“), nicht zur Menge gehört, die `RaiseType` zulässt (Gruppe, Allianz, außerhalb von Inhalten die übrigen Spieler),
über 30 Yalm entfernt ist, keine Sichtlinie hat, den Status `Raise` (148, 1140) oder Resurrection Denied (4263) trägt,
Brink of Death trägt, solange `RaiseBrinkOfDeath` aus ist, oder den das Spiel nicht wiederbeleben lässt (`CanBeRaised`).
Ebenso ein Toter, auf den ein anderer Spieler eine Wiederbelebung wirkt („Zeitlicher Ablauf: Wirken, Landen, Annehmen“),
außer die eigene Spontaneität läuft schon und die fremde landet erst nach dem nächsten GCD und einem ganzen weiteren
(A693). Ein Körper gleitet nach dem Tod
Bruchteile einer Sekunde (Protokoll vom 14.11.2026: bis 0,7 s); danach liegen Leichen ruhig und sind anvisierbar (seine
Bestätigung), sodass Bewegung und Anvisierbarkeit als Ursache langer Spannen ausscheiden.

**Ein totes Mitglied ist kein Gegner** (A765). Upstream (bd9c156b0) schließt einen Toten aus, den `IsEnemy` als Gegner
meldet: Das Spiel ließe Blizzard auf ihn zu (`CanUseActionOnTarget`). Ob jemand zur eigenen Gruppe oder Allianz gehört,
liefert das Spiel als Tatsache; ein solches Mitglied ist nie Gegner, und `GetDeath` fragt `IsEnemy` nur für
Nichtmitglieder. Die Regel trägt diese Tatsache, kein beobachteter Fall: Das Flackern vom 13.11.2026 kann ebenso die
Bewegung des Körpers gewesen sein („Ein Toter in Bewegung: eine Antwort je 75 ms“). *Preis:* keiner. Ein Gegner, der
zugleich Mitglied ist, kommt im PvE nicht vor.

**Ein Toter in Bewegung: eine Antwort je 75 ms** (A788). `GetDeath` schließt einen Toten aus, dessen Körper sich noch
bewegt (`IsTargetMoving`, Upstream c79f584a5, 26.11.2026): Die Prüfung antwortet je Raster von 75 ms einmal und
vergleicht mit der Position vom Beginn des Rasters. Jeder Aufruf im selben Bild bekommt dieselbe Antwort, und die
Schwelle von 0,01 Yalm gilt für eine feste Zeit, ab 0,13 Yalm/s Bewegung, unabhängig von der Bildrate. `GetDeath` wertet
jede Bedingung einmal aus und begründet mit demselben Wert.
- *Warum:* `GetDeath` läuft je Bild mehrmals: für die Gruppe, die Allianz, die Spieler außerhalb von Inhalten und die
  Zielwahl der Wiederbelebung (`TargetType.Death`). Eine Prüfung, die beim Aufruf vergleicht und speichert, sieht die
  Bewegung nur beim ersten Aufruf im Bild; jeder weitere vergleicht mit der gerade gespeicherten Position und sieht
  Stillstand, und die Zeile im Protokoll, die für ihre Begründung ein zweites Mal fragte, schrieb „an enemy“ statt
  „moving“. Am Protokoll vom 14.11.2026 (Stand 57f3f5455) stand „an enemy“ in Goldklamm und Fülle des Todes 15-mal bei
  Toten der eigenen Gruppe, den Spieler selbst eingeschlossen, für die `GetDeath` `IsEnemy` nicht fragt; bei einem Toten
  wechselte es binnen 0,7 s nach dem Tod viermal mit „a candidate“: der Körper glitt noch. Eine Antwort je Bild
  (`DataCenter.Frame`) hielt die Aufrufe gleich, las aber bei 144 Bildern je Sekunde erst ab 1,4 Yalm/s Bewegung;
  das Raster misst unabhängig von der Bildrate.
- *Im Kampf:* Ein Toter, dessen Körper noch gleitet, ist in allen Wegen des Bildes gleich ausgeschlossen; die
  Wiederbelebung beginnt, sobald er liegt. Ohne die gemeinsame Antwort konnte die Zielwahl ihn im selben Bild als Ziel
  nehmen, während die Gruppenliste ihn ausschloss. Die Zeile nennt den wahren Grund.
- *Gegenthese (ausgeliefert, und nichts ändert sich):* Gleitet ein Körper nur Bruchteile einer Sekunde, verschiebt das
  die Wiederbelebung höchstens um diese Zeit; die Zeile trägt den richtigen Grund, und eine längere Bewegung wird
  erkennbar.

**`H2` folgt seinem Optionstext (A145).** „Raise non-healers from the bottom of the party list up“, Beschreibung
„For the second healer in a light party.“: Bei `H2` werden die Listen der toten Tanks, der Nebenheiler und der
übrigen umgedreht, die der Heiler nicht (A145); der Sonderfall für `PartyAndAllianceHealers` folgt dem Text ebenso.
Vorgabe des
Auftraggebers: Die Regeln der Einstellungstexte sind einzuhalten.

*Die Reihenfolge ist die der angezeigten Gruppenliste (A1696),* für `H2` von unten, sonst von oben: `AgentHUD.PartyMembers`
nennt je Mitglied den Platz, den der Spieler sieht (`Index`; FFXIVClientStructs c98ed9a8, 15.12.2026, Werkzeugquelle). Die
Liste, aus der RSR die Toten nimmt, folgt dagegen der Objekttabelle des Clients, und die sagt nichts über die Gruppenliste.
Im Kampf: Liegen zwei Schadensausteiler, soll der zweite Heiler unten beginnen, damit nicht beide Heiler denselben
aufheben und eine Wirkzeit mit ihrem Mana verfällt. In der Objekttabelle rückwärts begann er bei einem beliebigen. Wer nicht in der
Gruppenliste steht (Allianz, Fremde außerhalb), folgt danach in der bisherigen Reihenfolge. *Tragende Annahme:* Der andere Heiler
beginnt oben; sein Verhalten kennt RSR nicht, und `H2` ist deshalb ab Werk aus. *Fällt der Platz aus* (Agent nicht da),
bleibt die bisherige Reihenfolge.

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
Trägt der Tote oder der Spieler selbst einen Status, dessen englischer Wirktext sagt, dass eine Wiederbelebung
„by certain means" unmöglich ist oder nur „by certain means" versucht werden kann
(`StatusHelper.RestrictsResurrection`), nehmen Raise, Resurrection, Ascend, Egeiro, Verraise, Angel Whisper und die
Feder ihn nicht als Ziel; die Wiederbelebungen des Inhalts (`IsDutyAction`, etwa Revive, Occult Raise, Lost Arise, Lost
Sacrifice, Raise L, Variant Raise und Variant Raise II) nehmen ihn weiter. Die Manarücklage für die Wiederbelebung
(„Das Mana für die Wiederbelebung“) entfällt, solange der Spieler einen solchen Status trägt. `DeathTarget` bleibt
gesetzt, damit die Wiederbelebung des Inhalts ihn findet; die Prüfung sitzt nach der Zielwahl jeder Aktion
(`ActionTargetInfo`: keine `IsDutyAction` auf einem Toten, `ObjectHelper.OnlyDutyRaisesReach`) und in
`PhoenixDownItem.TargetAcceptsTheFeather`. Damit fallen auch Swiftcast für den Rezz (`RaiseGoes`, der Weg
über `RaiseSpell`) und das Warten von Searing Light auf den Rezz weg, weil sie dieselbe Wiederbelebung fragen. Ein Befehlsziel
(`GetCommandTarget`) bleibt, wie er es setzt.
- *Die Status* (Status-Blatt, xivapi, 06.11.2026; alle „Resurrection Restricted", deutsch „Wiederbelebungsbegrenzung"
  nach Zeile 4262, dauerhaft, nicht reinigbar): 1755 „The influence of Eureka-forged weapons is making resurrection by
  certain means impossible." (Baldesion-Arsenal), 2449 und 3380 „Resurrection by certain means is impossible." (2449
  Delubrum Reginae; 3380 keinem Inhalt zugeordnet), 4262 „Resurrection can only be attempted by certain means. Each
  resurrection expends 1 stack, rendering all means of revival impossible after reaching 0." (Fork-Turm in Kreszentia,
  bis 5 Stapel). In den normalen Kriteriums-Gewölben sind die gewöhnlichen Wiederbelebungen ebenfalls gesperrt; das
  einzige Mittel ist Variant Raise II, das jedes Mitglied trägt (consolegameswiki, „Variant and Criterion Dungeons“,
  gelesen 23.12.2026; Wirktext Aktion 29734: von Wiederbelebungsbegrenzungen nicht betroffen, Wirkzeit 1,3 s). RSR lädt
  dafür die Inhaltsrotation der Varianten auch in 1075, 1155, 1179 und 1317, nimmt die Aktion, sobald sie auf der
  Inhaltsleiste liegt, und hält damit jeden Job für fähig (`DataCenter.CanRaise`); an „Variant Raise Set“ hängt sie nicht,
  weil dessen Text nur Variant Raise nennt. Ohne das blieb dort jeder Tote liegen, bis ein Spieler selbst drückte. In den
  epischen (Savage) Kriterien gibt es kein Mittel. Im Spiel nicht beobachtet. Weitere Treffer auf „certain means" hat das Blatt nicht. 4263 „Resurrection Denied" („impossible by any
  means") schließt `GetDeath` schon seit Upstream für jede Wiederbelebung aus.
- *Welche Mittel wirken* (Gemeinschaftsquellen, kein offizieller Text gesichtet): im Turm des Blutes (Fork-Turm) nur Revive des
  Chemikers und das Limit-Break der Heiler, im Turm der Magie dazu Occult Raise (consolegameswiki, „Revive",
  „Occult Raise"); im Baldesion-Arsenal „not by normal means", in Delubrum Reginae (Savage) „a very limited number of ways"
  (consolegameswiki). BossModReborn (Werkzeugquelle, 27be422, 05.11.2026) lässt seine Wiederbelebung der Heiler und
  Magier ganz aus, sobald der Spieler einen dieser Status trägt (`xan/AI/Healer.cs` `AutoRaise`, `Caster.cs`). Die
  Wiederbelebungen der Inhalte haben im Action-Blatt keinen Job (`ClassJob` -1), die der Jobs ihren (CNJ, ACN, AST, RDM,
  BLU, SGE); RSR führt dieselbe Trennung als `IsDutyAction` aus dem Generator.
- *Warum der Spieler mitzählt:* Der Status gilt für den Inhalt, jeder Spieler darin trägt ihn (Schluss aus den
  Wirktexten und aus BossModReborns Lesart). Ob ein Toter seine dauerhaften Status im Client noch zeigt, ist nicht
  belegt; der eigene Status des Lebenden zeigt den Inhalt sicher.
- *Im Kampf ohne die Regel:* Im Fork-Turm wählte `GetDeathTarget` jeden Toten (es filterte nur 4263), und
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
  Lesart Revive im ganzen Fork-Turm sperren. Swiftcast bleibt in diesen Inhalten zurückgehalten wie überall (seine
  Vorgabe, 03.11.2026); Revive und Occult Raise wirken sofort und brauchen es nicht, der Gewinn wäre ein Schadenszauber
  je Minute in einem Inhalt.

### Das Mana für die Wiederbelebung

**Ein Schadenszauber gibt nur das Mana aus, das über der Wiederbelebung liegt** (`ActionBasicInfo.LeavesMpForRaise`,
Option „Keep the MP a raise needs", ab Werk an, A469). Für jeden Job mit Wiederbelebung (`Raise`, ab ihrer Stufe), im
Kampf und solange es jemanden aufzuheben gibt (`DataCenter.SomeoneToRaise`): Eine feindliche Aktion mit Manakosten geht nur, solange nach ihr noch die Kosten der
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
- *Woran sie die Wahrscheinlichkeit misst:* am knappen Mana selbst. Es zeigt die Lagen, in denen Tote fallen, weil Heilung und
  Wiederbelebung es verbraucht haben. In 29 ACT-Mitschnitten (Heiler im Kampf, alle 3 s) starb binnen 6 s ein anderes
  Gruppenmitglied in 10,6 % der Proben unter 2400 MP (77 von 727), in 13,1 % zwischen 2400 und 2800 (35 von 267) und in 5,3 %
  über 7000 (2704 von 50769). Zwischen 2400 und 2800 MP, wo die Rücklage den Schadenszauber hält, ist eine Wiederbelebung also
  gut doppelt so wahrscheinlich wie bei vollem Mana. Ein eigenes Maß dafür wäre dieselbe Größe ein zweites Mal.
- *Preis gemessen:* Sie bindet in rund 0,4 % der Kampfzeit.

## Ausgeschlossen

- **Nullvariante.** Scheidet aus: Der Defekt trifft jede Wiederbelebung jedes Rezzers und hat keine
  Selbstheilung.
- **Auswahlfenster verschieben** (`0.5f` durch einen anderen Wert ersetzen). Behandelt den Fundort,
  nicht die Ursache, und lässt eine oGCD-Zündung im GCD-Pfad stehen, die `Invoke` bei freiem GCD als
  GCD ausführt und sonst durch eine beliebige andere Fähigkeit ersetzt.
- **Die Wiederbelebung als nächsten GCD melden.** Umgesetzt, im Spiel gescheitert, vollständig
  zurückgenommen (C37) — siehe die Vergleichstabelle in „Die Regel“.
- **`IgnoreClipping` in `DoAction` lesen.** Hebelte die Sperre des Fensters vor dem GCD für jede Fähigkeit aus, auch
  neben einem anstehenden GCD, weit über die Wiederbelebung hinaus; gelesen wird das Flag an der Sperre der Wahl
  („Die Ausführungssperre und `IgnoreClipping`“).
- **Ausführungssperre für Spontaneität ausnehmen.** Behandelte das Symptom in der falschen Schicht und
  öffnete das Einschiebefenster für eine Aktion, die dort nicht hingehört.
- **`SwiftcastBuffer` verdrahten.** Die Einstellung („How early before next GCD should RSR use swiftcast for raise", 0
  bis 1 s, Vorgabe 0,6) ist entfernt (A339). Upstream führte sie im Januar 2025 als „(Experimental)" ein (4919e1ad5):
  Spontaneität für die Wiederbelebung nur einschieben, solange vom GCD **mehr** als dieser Wert übrig ist – ein
  Mindestabstand, damit die Animationssperre von Spontaneität den folgenden GCD nicht hinauszögert. Ihre Dokumentation
  behauptete das Gegenteil (warten, bis nur noch so viel übrig ist; C121, A339). Den Leser entfernte Upstream im Juni
  2025 (22fca7d86); an den ausbleibenden Wiederbelebungen hatte sie keinen Anteil. Wieder verdrahtet, gewönne sie wenig
  und kostete viel. Bis zum Fenster w deckt die Ausführungssperre denselben Abstand; gemessen ist w die Sperre selbst
  samt Rest, ohne Messung 0,5 s. Darüber verhinderte sie ohne Messung ein Hinauszögern um höchstens den Teil der
  Animationssperre, der über 0,5 s hinausreicht – Zehntelsekunden; die Sperre einer Aktion steht in keinem Spielblatt.
  Dafür wartete die Wiederbelebung in jedem Fenster zwischen w und dem Wert einen ganzen GCD, weil
  `SwiftcastComingForRaise` das harte Wirken zurückhält, solange Spontaneität bereitsteht.
  Nach einem gewirkten Zauber ist das Fenster ohnehin klein: Glare III wirkt 1,5 s bei 2,5 s Abklingzeit (Spielblatt,
  ohne Zaubertempo), es bleibt etwa 1 s abzüglich der Sperre nach dem Wirken. Ab einem Wert in dieser Größe (geschätzt
  um 0,9 s) schöbe ein Heiler, der nur wirkt, Spontaneität nie ein, und die Wiederbelebung käme erst nach einem
  sofortigen GCD oder einer Bewegung. Ein Mindestabstand aus dem Spiel statt aus der Einstellung hätte dieselbe
  Kostenseite; gehört er irgendwohin, dann in die Ausführungssperre für alle Fähigkeiten. Die dokumentierte Bedeutung,
  auf den Mitheiler zu warten, hängt am Verhalten anderer Spieler und ist durch die Übergabe an einen schon wirkenden
  Heiler gedeckt (A293, A294).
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
  Heilung und Schutz, wenn ein angekündigter Treffer erst nach ihrem Ende landet, und wiederbelebt andere, solange kein
  angekündigter in ihr landet (A1369); sonst wartet es. Alle
  Bedingungen zusammen:
  1. `Heal and protect yourself while the raise protection lasts` ist an (ab Werk an), und er ist im Kampf.
  2. Die nächste Aktion ist ein Heiltrank, oder RSR hat sie in einem Heil- oder Abwehrpfad gewählt (Einzel- und
     Flächenheilung, Notfallheilung, Einzel- und Flächenabwehr), oder sie belebt ein anderes Mitglied wieder,
     mit Zauber oder Phönixfeder, Spontaneität dafür eingeschlossen. Schaden und Buffs warten.
  3. Kein angekündigter Treffer landet, solange sie läuft: kein Zauber eines Gegners auf ihn oder mit einer Form, die
     ihn erreicht (`CastReachesPlayer`, gelistet oder nicht), der vor ihrem Ende fertig ist; kein Tankbuster-, Sammel-
     oder Trefferserien-Marker auf ihm, weil dessen Zeitpunkt unbekannt ist; keine Vorhersage von BossModReborn für
     einen Raidwide oder einen Tankbuster auf ihn vor ihrem Ende.
  4. Es gibt etwas zu schützen: Die Aktion ist die Wiederbelebung eines anderen. Oder ein solcher Zauber endet erst nach ihr, oder BossModReborn sagt einen Raidwide oder
     Tankbuster auf ihn nach ihr voraus, innerhalb ihres Minderungsfensters (`BMRRaidwideMitWindow`,
     `BMRTankbusterMitWindow`); oder er selbst oder ein Mitglied steht in der kritischen Klasse (Konzept 07,
     „Gefährdungsklassen statt einer Kette von Kurzschlüssen“). Mit der Option aus handelt RSR unter dem Schutz sofort
     wie ohne ihn, auch mit Schaden und Buffs (ihr Text: „Off: you act as usual right away“). Das ist die Variante
     „Sperre ganz aufheben“ als Wahl des Spielers, der Schaden höher gewichtet: 2 GCDs mehr Schaden, dafür trifft ein
     angekündigter Treffer im Fenster ihn mit rund 20 % LP und Sterbenselend. Upstreams Warten über das ganze Fenster
     ist keine Stellung der Option; es kostet die Vorbereitung vor dem Treffer danach (Befund aus M4) und schützt nur,
     wo die Regel ohnehin wartet.

  `DefenseTrace.log` schreibt je Fenster einmal, ob und warum RSR den Schutz für eine solche Aktion aufgibt
  („raise protection given up for <Aktion>: <Treffer> lands … s after it" oder „… <Mitglied> is about to die") oder hält
  („raise protection kept for <Aktion>: <Treffer> can land within it"). Für Schaden schreibt es nichts; der wartet. Die
  Restzeit ist die rohe des Status (`StatusHelper.TimedStatusLeft`), weil der Client sie vor dem Ende auf 0 zählt
  („Mechanik, gemessen“) und `StatusTime` 0 als dauerhaft liest – dort hielte RSR den Schutz für jeden angekündigten
  Treffer, gleich wann er landet, und schriebe die Zeile ein zweites Mal (A1058).
- **Wieder an nach der Wiederbelebung:** Hat `Turn off when you die` RSR im Kampf ausgeschaltet, schaltet
  `Turn back on when you are raised in combat` (ab Werk an, unter `Turn off when you die`) es in derselben Art (Auto,
  Manuell, nur Ziel) wieder an, sobald er lebt und noch im Kampf ist. Nicht danach: Hat er RSR zwischendurch selbst
  geschaltet, die Zone gewechselt oder endete der Kampf (Wipe, Rückkehr zum Startpunkt), bleibt es aus. AutoDuty, der
  Henched-Modus und ein Zustand, den ein anderes Plugin mit eigenen Vorgaben über IPC gesetzt hat, bleiben unberührt.
  In PvP gilt die eigene Option „Turn back on when you respawn in PvP“ (Konzept 25, „PvP: Einschränkungen“). `DefenseTrace.log` schreibt das Aus beim Tod („RSR off: you died in combat
  …") und das Wiedereinschalten („RSR on again (<Art>): raised in combat").
- **Welches Heilmittel ein Wiederbelebter bekommt**, regelt Konzept 07, „Der letzte Ausweg“: die Vollheilung nur für
  Schaden nach dem Fenster (A1040).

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

**Mechanik, gemessen** (208 Fenster aus allen ACT-Mitschnitten vom 25.10. bis 03.11.2026, fünf Abende, jeder Spieler der
Gruppe; die letzten beiden Punkte mit eigenem Datum):
- Wirktext: „Recently resurrected and temporarily invulnerable to most damage. Status ends upon execution of an
  action." (deutsch „Wird nach dem Ausführen eines Kommandos automatisch entfernt.", xivapi Status 418).
- Die Unverwundbarkeit endete auf die Millisekunde mit dem *Beginn* eines Zaubers (Zeile 20, etwa Vitra, Kurieren,
  Karfunkel-Beschwörung), mit jeder sofortigen Aktion, mit einem Gegenstand und mit dem Reittier. Ein Zauber kostet sie
  also schon beim Beginn, nicht erst bei der Wirkung.
- In 79 Fenstern warteten die Wiederbelebten die vollen 5 s, in 129 handelten sie früher.
- In 31 Fenstern traf ein Gegner den Träger, solange sie lief; 24 dieser Treffer kündigte ein Zauber derselben Aktion an.
  Gegen diese Treffer wirkt sie, und Bedingung 3 hält sie dafür.
- In 32 Fenstern traf ihn ein Gegner binnen 5 s nach ihrem Ende, 12 Träger starben binnen 10 s danach. Ein Zauber auf
  den Träger, der in ihr begann und nach ihr endete, kam einmal vor: der Befund aus seinem Mitschnitt. Treffer über die
  Form eines Zaubers zählt die Messung nicht, weil der Mitschnitt keine Formen kennt.
- *Sein Hinweis (10.12.2026):* „Nach einem rezz ist man kurzfristig unverwundbar. Wenn man aber nicht auf einen Health
  wartet und sofort wieder angreift, verschwindet diese mit dem gestarteten Angriff.“ Er deckt sich mit dem Wirktext und
  den 208 Fenstern. Fall vom 09.12.2026, 11:45 (A1036): Das Mitglied griff 1,25 s nach der Annahme an; 0,27 s später
  traf es „Augen auf“ tödlich, das es unter dem Schutz nicht getroffen hätte.
- Der Client zählt die Restzeit von Status 418 auf 0 herunter, bevor die Meldung des Servers über sein Ende eintrifft:
  In seinen Mitschnitten vom 10. bis 13.12.2026 lag die Spur 0,66 bis 0,95 s vor dem Mitschnitt (A1058).

**Warum so.** Die Sperre (Upstream b90750d63, 12.11.2025, „prevent actions when Transcendent", ohne weitere
Begründung) schützt die Unverwundbarkeit vor der eigenen Aktion. Wert hat sie nur gegen Treffer, die landen, solange
sie läuft. Landet keiner angekündigt darin, kostet eine Aktion nur den Schutz gegen unangekündigte Treffer im Rest des
Fensters: In 624 früh beendeten Fenstern aus 29 ACT-Mitschnitten traf ihn im ungeschützten Rest (im Mittel 3,0 s) 21-mal ein
Treffer ohne vorausgehenden Zauber derselben Aktion (3,4 %), zweimal tödlich (0,3 %). Je Sekunde Schutz sind es in allen 896
Fenstern 35 solcher Treffer auf 2596 s, also gut 1 %, und das passt zu den 3,4 % für 3 s; kommt ein angekündigter Treffer nach ihr, kostet das
Warten jede Heilung und Minderung, die bis dahin noch hätte gehen können. Weil der Zauber sie schon bei seinem Beginn
beendet, gibt es kein „erst am Ende des Fensters beginnen", das sie bis zuletzt hielte.

**Wirkung in den Spuren** (`DefenseTrace.log`, 6. bis 16.12.2026): Elfmal gab RSR den Schutz auf, siebenmal für ein Mitglied in
der kritischen Klasse (viermal ihn selbst), viermal vor einem angekündigten Treffer danach. Einmal starb er kurz darauf (3 s nach
einem Heiltrank mit 2,9 s Rest), in den übrigen zehn Fällen folgte binnen 60 s kein Tod. Fünfmal hielt es den Schutz vor einem
angekündigten Treffer im Fenster. Einmal davon nannte die Zeile einen Raidwide in 3,4E38 s: BossMod sagte keinen voraus. Eine
fehlende Vorhersage (`float.MaxValue`) zählt nicht als Treffer im Fenster (`RaiseProtection.FirstWithin`, A1631).

**Optionen und Bilanz im Kampf:**
- *Nullvariante (warten):* schützt in den 31 Fenstern mit Treffer darin; kostet bis zu 5 s Vorbereitung vor jedem
  Treffer danach – in M4 sein Leben. Rückbau: keiner nötig.
- *Sperre ganz aufheben:* jede Aktion sofort, auch Schaden. Stärke: 2 GCDs mehr Schaden. Schwäche: In den 31 Fenstern
  träfe der Treffer einen Spieler mit rund 20 % LP und Schwäche oder, nach einem zweiten Tod, Sterbenselend. Verworfen: Sicherheit vor Schaden, und der
  Treffer darin ist meist angekündigt, also vermeidbar.
- *Heilung und Schutz ohne Dringlichkeit:* jede Heilung, die RSR wählt, auch eine Füllheilung auf ein anderes Mitglied
  bei 67 %. Schwäche: gibt den Schutz für eine Heilung auf, die 5 s warten könnte. Verworfen.
- *Erst am Ende des Fensters handeln:* hält den Schutz bis kurz vor Ablauf, gibt aber nur einen GCD Vorbereitung; ein
  Zauberbeginn beendet ihn trotzdem. Verworfen: gegenüber der gewählten Regel schützt es nur vor unangekündigten Treffern im vorderen Teil des Fensters, weil nach
  Bedingung 3 darin ohnehin nichts angekündigt landet, und kostet dafür die Vorbereitungszeit.
- *Gewählt:* Heilung und Schutz bei Gefahr nach dem Fenster, sonst warten. Stärke: In M4 hätte RSR ab 18:34:29,8 vier
  bis fünf Sekunden gehabt – Heilung auf sich, Heiltrank, bei offenem Abwehrpfad Minderung. Schwäche: Ein unangekündigter
  Treffer im Rest des Fensters trifft ihn; Preis selten (3,4 % der Fenster, tödlich in 0,3 %, „Warum so“).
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
  unbelegt (*Falsifikation*, Punkt 3). Die Gegenthese widerlegt den Nutzen nicht, sie begrenzt ihn.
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
- Die Wiederbelebung eines anderen beendet den eigenen Schutz mit ihrem Beginn (Status 418: „Status ends upon execution
  of an action“). Im Fast-Wipe steht der frisch aufgehobene Heiler auf, und jeder weitere Tote liegt sonst bis zu 5 s
  länger; deshalb geht sie, solange Bedingung 3 gilt. Preis: Ein unangekündigter Treffer im Rest des Fensters
  trifft ihn ungeschützt bei rund 20 % LP („Warum so“: 3,4 %, tödlich 0,3 %). Fällt er dabei, sind beide tot; das steht gegen
  bis zu 5 s bei jeder Wiederbelebung. Reicht sein Mana nicht – in M4 stand er mit
  2 255 MP auf, eine Wiederbelebung kostet 2 400 –, ändert die Regel nichts.
- Gewählt wird über die Pfade, nicht über die Aktion: Die Spielblätter trennen Heilung nicht von Buffs (Cure und
  Battle Litany haben beide keine feindliche Zielbarkeit, Medica und Assize beide Angriffsart Magie). Deshalb merkt sich
  RSR je Durchlauf, welche Aktionen ein Heil- oder Abwehrpfad brauchbar fand (`IBaseAction.ProtectiveChoices`).
- Ob RSR ihn im M4-Fall wieder eingeschaltet hätte, hängt von seiner Konfiguration ab, die nicht messbar ist; das Aus
  durch den Tod und das Wiedereinschalten zeigen die beiden Zeilen unter „Wieder an nach der Wiederbelebung“ in
  `DefenseTrace.log`.

## Die Ausführungssperre und `IgnoreClipping`

**`IBaseAction.IgnoreClipping` wird an der Sperre der Wahl gelesen** (`CustomRotation.Ability`, A388): Das Fenster vor
dem GCD (`ActionHelper.AbilityClipWindow`, ohne Messung 0,5 s) bleibt für Fähigkeiten gesperrt, außer wenn `Invoke`
keinen GCD gefunden hat – dann gibt es nichts
zu clippen, wie es das Flag seit Upstream `4ec1a3a1c` (2023) meinte – und außer der Heilfähigkeit für ein Mitglied in
Klasse 1 (Konzept 07, „Die Notfallheilung zwischen zwei Zaubern“): Sie geht an diesem Fenster in `CanDoAnAction` und
`DoAction` und an einer eingereihten Aktion vorbei. Ein Leser in `DoAction` für jede Fähigkeit ist
ausgeschlossen („Ausgeschlossen“).

## Grenzen des Nachweises

Statische Prüfung am Quelltext, Versionsgeschichte für die Entstehung, Fremddokumentation für `UseAction`, und seine
Laufzeitbeobachtung für das Fehlerbild vor der Behebung („Der Beleg aus dem Spiel“): Spontaneität erschien im
Vorschaufenster und wurde nicht gewirkt, unabhängig von Bewegung; im manuellen Betrieb mit anvisiertem Leichnam fiel die
Wiederbelebung sofort.

Der Einschub im Fähigkeitenpfad ist im Spiel bestätigt, sein Zeitpunkt im späten Webfenster statisch geprüft
(„Sachstand“).

**Die einstellungsabhängigen Eingriffe sind statisch belegt, nicht im Spiel beobachtet:** Federverdrahtung, Zieleignung
über den Gegenstandsstatus, Stufenprüfung der Rezzereigenschaft, Hartwirk-Korrektur, Bezugsmenge und Swiftcast-Vorbehalt
der Nur-Heiler-Modi. Ihre Wirkketten sind am Code nachvollzogen (Nachprüfung der Commits zur Wiederbelebung, 14.10.2026,
A286); dass `GetActionStatus` für einen verwendbaren Gegenstand genau `0` liefert, nimmt WrathCombo ebenso an
(`Items.cs`, Prüfung `== 0` vor dem Trank) — ein anderes Werkzeug, keine Spielquelle. Sie liegen hinter Einstellungen,
die ab Werk aus oder anders stehen; eine Spielbeobachtung ist keine offene Aufgabe.

**Schutz nach der eigenen Wiederbelebung und Wiedereinschalten:** Wirkkette am Code, Compile; im Spiel nicht beobachtet
(A539). Die Vorhersagen dazu stehen unter „Anforderungen und tragende Annahmen“.

## Offene Punkte

Keine.
