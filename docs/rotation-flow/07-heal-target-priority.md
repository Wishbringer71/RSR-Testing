# 07 · Heilziel und Heilmittel

**Leitfrage:** Wer wird zuerst geheilt, wenn nicht alle zugleich versorgt werden können, und mit welcher Heilung – im
Kampf, ohne Kampf, bei geschwächter Heilung und gegen eine Reinigung?

## Vorgabe des Auftraggebers

**Oberste Priorität hat das gesamtheitliche Überleben der Gruppe.** Es sollen alle überleben; wo das
nicht für alle zugleich geht, gilt Triage.

**Maßgeblich ist dann, wer wie stark gefährdet ist zu sterben.** Nicht der Prozentsatz, nicht die
Rolle für sich, nicht die Barriere für sich — die Gefährdung.

**Bei gleicher Gefährdung entscheidet die Rolle, und zwar Heiler vor Tank vor Schadensausteiler.**
Seine Begründung ist keine Rangordnung nach Wichtigkeit, sondern nach Ersetzbarkeit: Der Tank kann
einige Zeit ohne Heiler bestehen — er trägt Minderungen, einen großen Lebenspool und eigene
Selbstheilung. Heilen kann dagegen nur der Heiler. Fällt er, fällt die Gruppe mit ihm, und zwar
verzögert, aber unvermeidlich. Die Rolle ist hier also selbst eine Gefährdungsgröße: Der Tod des
Heilers gefährdet zusätzlich alle anderen.

Daraus folgen die weiteren Regeln, die er genannt hat:

- **Hält der Tank die Aggro, hat er die Heilpriorität.** Er bekommt den Schaden, also bekommt er die
  Heilung.
- **Hält der Heiler die Aggro, muss der Heiler überleben.** Fällt er, fällt die Gruppe mit ihm, und
  er trägt weder die Minderungen noch den Lebenspool eines Tanks.
- **Sind mehrere zugleich betroffen — Tank und Heiler, oder auch Schadensausteiler —, entscheidet
  die Schadensrate.** Dann reicht „wer wird angegriffen" nicht mehr; es zählt, wie schnell die
  Gesundheit fällt.
- **Ein Schadensausteiler ohne Aggro bei 10 % Leben kann an einer Flächenaktion sterben.** Aggro ist
  also keine Bedingung für Gefährdung, sondern eine ihrer Ursachen.

### Das Mittel richtet sich nach der Gefahr, nicht nach dem Gesundheitsstand

Aus seiner Meldung, dass unmittelbar nach einer Wiederbelebung Benediction auf den Wiederbelebten
fällt, und seiner Präzisierung dazu — im Wortlaut:

> „falls gefahr bevorsteht, z.b. goßer heftiger aoe ist diese notfallmaßnahme gerechtfertigt. wenn
> der spieler aber keine aggro hat, kein aoe ansteht, oder kein sonstiger schaden ansteht, würde
> doch hot oder kleinere heals bzw. beides reichen"

**Die Vorgabe trennt zwei Fragen, die eine einzelne Schwelle zu einer verschmilzt:** *Wer* braucht
Heilung — das entscheidet der Gesundheitsstand — und *welches Mittel* er bekommt — das entscheidet
die Gefahr. Ein Wiederbelebter steht bei rund einem Fünftel seiner Gesundheit und ist damit nach jeder Schwelle der
dringendste Fall, obwohl ihm gerade nichts geschieht: Er trägt keine Aggro, und sein
Gesundheitsverlauf steigt. Die einmalige Vollheilung dort auszugeben heißt, sie fehlt beim nächsten
Tankschaden.

**Die Vorgabe gilt nicht der Wiederbelebung, sondern der Gefahr.** Der Wiederbelebte ist nur der
auffälligste Fall; ein Schadensausteiler, der gerade aus einer Flächenaktion herausgelaufen ist,
steht genauso da. Eine Regel „nicht auf frisch Wiederbelebte" träfe deshalb den Wortlaut und nicht
die Sache — und sie würde mit dem nächsten vergleichbaren Fall erneut fällig.

## Anforderungen und tragende Annahmen

Jede Regel dieses Konzepts, die ins Spielgeschehen eingreift, mit ihrer Herkunft, dem prüfbaren Kriterium, dem Ort im
Konzept, dem Beleg und dem Weg, auf dem eine Sitzung sie bestätigt oder widerlegt. „Statisch“ heißt: am Quelltext
geprüft, nicht im Spiel beobachtet („Grenzen des Nachweises“).

*Rangfolge der Zielwahl* (Ort: „Gefährdungsklassen statt einer Kette von Kurzschlüssen“, wo nicht anders genannt):

| # | Vorgabe | prüfbares Kriterium | Ort | Beleg | Messweg |
|---|---|---|---|---|---|
| V1 | Gefährdung entscheidet, nicht Prozentsatz, Rolle oder Barriere für sich | ein ungeschütztes Mitglied, dessen vorausberechnete effektive Gesundheit auf oder unter `HealthForDyingTanks` steht, kommt vor jedem Rollen- und Selbst-Kurzschluss, nach absoluten Punkten geordnet | Klassentabelle; „Klasse 1 vor den Rollen-Kurzschlüssen“ | statisch | keiner: die Zielwahl schreibt keine Spurzeile |
| V2 | Bei gleicher Gefährdung Heiler vor Tank vor Schadensausteiler | Gleichstand in jeder Klasse nach dieser Reihenfolge | Gleichstandsregel | statisch | keiner |
| V3 | Hält der Tank die Aggro, hat er die Heilpriorität | ein beschossener Tank auf oder unter `HealthTankRatio` steht in Klasse 2, vor Klasse 3, außer ein angekündigter Flächenschaden gefährdet ein tieferes Mitglied mehr (V6) | Klassentabelle | statisch, Mitschnitte (A1648) | keiner |
| V4 | Hält der Heiler die Aggro, muss der Heiler überleben | ein beschossener Heiler auf oder unter `HealthHealerRatio` steht in Klasse 2 und kommt hinzu, wenn er gleich tief oder tiefer steht als der gewählte Tank; bei Gleichstand vor ihm | „Die Schwellen 45/40 und die Rangfolge in Klasse 2“ | statisch | keiner |
| V5 | Sind mehrere betroffen, entscheidet die Schadensrate | jede Klasse liest die vorausberechnete Gesundheit, in die die gemessene Rate je Mitglied eingeht | „Die Rate geht über die vorausberechnete Gesundheit ein“ | statisch; die Vorausschau steuert sich selbst nach | keiner |
| V6 | Ein Schadensausteiler ohne Aggro bei 10 % kann an einer Fläche sterben | Klasse 1 fragt keine Aggro; bei angekündigtem Flächenschaden ordnet Klasse 3 nach absoluten Punkten, und wer tiefer steht und weniger Punkte hat als der Beschossene der Klasse 2, geht vor ihn | Klassentabelle | statisch | keiner |

*Letzter Ausweg* (Ort: „Der letzte Ausweg“; die Spiegelpunkte unter *Was gilt* tragen die genannten Namen):

| # | Vorgabe | prüfbares Kriterium | Ort | Beleg | Messweg |
|---|---|---|---|---|---|
| L1 | Nur bei Gefahr (A180), nur als letzter Ausweg (10.12.); Gefahr ist Aggro, ein anstehender Flächenangriff oder sonstiger Schaden (A180: „wenn der spieler aber keine aggro hat, kein aoe ansteht, oder kein sonstiger schaden ansteht“) | frei nur, wenn der Schaden, den kein Heil-GCD mehr erreicht, das Mitglied auf oder unter die Linie der kritischen Klasse bringt; greift ein Gegner es an, kommt sein Schaden ungemessen in dieser Zeit (L7) | *Was gilt*, „Was ein Heil-GCD noch erreicht“, „Wie viel fehlt“ | Code, Compile | „last-resort heal held …“ |
| L2 | Wie viel Schaden voraussichtlich entsteht (10.12.) | gemessene Anteile aller Treffer in der Reichweite, zusammengezählt, gegen die vorausberechnete effektive Gesundheit; ungemessen frei, auch ein Wurf ohne Listeneintrag, dessen Fläche das Mitglied erreicht, von einem Gegner oder einem unanwählbaren Hilfsobjekt | *Was gilt*, „Wie viel fehlt“; „Ungelistete Flächenwürfe im letzten Ausweg“ | Code; Fall 13.12., Tod um 12:02:56 | „… measured survivable“, „last-resort heal freed …“ |
| L3 | Frisch Wiederbelebte nur bei Schaden danach, nicht für den eigenen frühen Angriff (10.12.) | im Fenster ab Status 418 bis zu seinem ursprünglichen Ende zählt nur Schaden danach, auch nach einer frühen Aktion | *Was gilt*, „Nach der Wiederbelebung“ | Code; Fall 09.12., 11:45 | keiner im Protokoll; Fall nachrechenbar am Mitschnitt |
| L4 | Nicht das Mittel erster Wahl (10.12.) | die günstigere Sofortheilung statt der teuersten, wo ihre gemessene Heilmenge mehr als das Fehlende deckt, und dann sofort: Tetragrammaton statt Benediktion, Revitalisierung statt Weise Voraussicht, Druochole statt Taurochole, Kongruenz statt der letzten Ladung Essenzielle Würde | *Was gilt*, „Nicht das Mittel erster Wahl“; „Die günstigere Sofortheilung je Heiler“ | Code | „last-resort heal covered …“ |
| L5 | Kein Supergau, im Spiel lernen (14.11.) | steht das Mitglied nach einem Halt tot da oder mit seiner Gesundheit jetzt an der Linie der kritischen Klasse, irgendwann vom Landen bis eine GCD-Länge danach, auch wenn der Kampf dazwischen endet und es tot ist, gilt jeder Treffer, auf dem der Halt ruhte, im Gebiet als ungemessen; eine Deckung, die so endete, gilt im Gebiet nicht mehr | *Was gilt*, „Lernen im Spiel“ | Code | „… hold underestimated …“, „… cover failed …“ |
| L6 | Sicherheit vor Schaden, gewichtet (Spielweise) | Linie der kritischen Klasse als Rest; im Zweifel (ungemessen, Marker, Tankbuster aus BossModReborn) frei | *Was gilt*, „Wie viel fehlt“ | Code | – |
| L7 | Aggro ist Gefahr (seine Vorgabe, A180, wie L1; sein Vorschlag vom 10.12. sagt dasselbe: „erst bei aggro oder schadensevent müsste stärker geheilt werden, damit es überstanden werden kann“) | greift ein Gegner das Mitglied an, gilt der Schaden in der Reichweite als ungemessen: Autoangriffe, Sofortaktionen ohne Zauberleiste, Folgetreffer und DoT-Ticks; gemessene Autoangriffe ersetzen das nicht | „Autoangriffe im letzten Ausweg“ | Code; Nachstellung am Mitschnitt 09.12. | – |

*HoT ohne Gefahr* (Ort: „Ohne Gefahr trägt der HoT“):

| # | Vorgabe | prüfbares Kriterium | Ort | Beleg | Messweg |
|---|---|---|---|---|---|
| T1 | Ohne Aggro und ohne anstehendes Schadensereignis tragen HoTs (sein Vorschlag, 10.12.) | ein Mitglied mit HoT, ohne Aggro, ohne Treffer und ohne Fall im letzten Servertick, ohne angekündigten Schaden, der es auf oder unter die Linie bringt, zählt für keine Heilflagge und ist kein Ziel einer Heilung mit Bedarfsfilter, außer der Füllheilung und dem Abbruch eines Heilzaubers, die ihre eigene Linie lesen | *Was gilt* | Code, Compile | „heal over time left alone: … at …“ |
| T2 | Bei Aggro oder Schadensereignis stärker heilen (sein Vorschlag, 10.12.) | Aggro, ein Gegnertreffer auf es, ein Fall seiner Gesundheit, ein Treffer, der es gefährdet, ein Marker oder ungemessener Schaden heben das Überlassen im selben Bild auf | *Was gilt* | Code | – |
| T3 | Sicherheit vor Schaden, gewichtet mit der Wahrscheinlichkeit (Spielweise) | nur über einer Untergrenze, die den größten in diesem Gebiet gemessenen Schaden auf ein unangegriffenes Mitglied binnen eines Serverticks über der kritischen Linie abfängt; ohne solche Messung nie; nur im Kampf, nicht in PvP, nie bei Verhängnis | *Was gilt* | Code | – |
| T4 | Kein Supergau, im Spiel lernen (14.11.) | stirbt ein überlassenes Mitglied oder fällt es in die kritische Klasse, bevor es die Schwelle wieder erreicht, an der es ohne die Regel geheilt worden wäre, gilt die Regel im Gebiet nicht mehr | *Lernen im Spiel* | Code | „… off in this area“ |
| T5 | Neue Regel als Option, ab Werk an (29.09.) | Option „Leave a member out of danger to his heal over time“, aus = Verhalten ohne die Regel | *Was gilt* | Code | – |

*Die übrigen Regeln:*

| # | Vorgabe | prüfbares Kriterium | Ort | Beleg | Messweg |
|---|---|---|---|---|---|
| E1 | Benediktion als absoluter Notfall (02.11.2026); das Mittel richtet sich nach der Gefahr | steht ein ungeschütztes Mitglied in Klasse 1, geht eine Heilfähigkeit, die es erreicht, vor dem anstehenden GCD, an der letzten halben Sekunde und an einer eingereihten Aktion vorbei, sobald sie eine Ladung hat; vor einem fälligen Treffer bricht sie einen laufenden Angriffszauber ab | „Die Notfallheilung zwischen zwei Zaubern“ | Mitschnitte vom 01.11. und 09.12.2026, nachgerechnet; statisch | „emergency heal“ vor „ahead of the queue: …“ |
| E2 | Gefährdung zuerst (Triage) | steht ein Mitglied in Klasse 1, fragt der Heilpfad zuerst nur Heil-GCDs, die es erreichen; findet sich keine, gilt der Heilpfad ohne Vorgabe | „Der Heil-GCD für ein Mitglied der kritischen Klasse“ | Mitschnitt vom 19.11.2026; statisch | „critical heal GCD -> …“ |
| E3 | Der Text einer Einstellung bindet; nicht großartig überheilen (Konzept 18, „Heilung“) | die Füllheilung heilt nur, wer nach Vorausschau unter ihrer Linie steht; die Flächenheilung erst bei mehr als zwei darunter | „Die Füllheilung: heilen, wenn nichts anderes zu tun ist“ | Modell `filler_heal_model.py`; statisch | Spurzeile je Füllheilung mit Aktion, Ziel, Gesundheit und Linie |
| E4 | Ohne Kampf genügen Regeneration und ein einfacher HoT (19.11.2026); wo keine Gefahr herrscht, keine Heilung (05.12.2026) | außerhalb des Kampfes in einer Ruhezone keine Heilung, sonst nur der einfache HoT, Schilde und Minderungen nur im Countdown oder als Pull-Pflege auf dem Tank | „Heilung außerhalb des Kampfes“ | Mitschnitte vom 19.11. und 05.12.2026; statisch | „out-of-combat heal held: …“ |
| E5 | Seine Hinweise vom 03.11. und 17.11.2026 zu den Reiryu | jede Figur, die nur Einzelheilung besiegt, ist Ziel einer Einzelheilung ohne HoT, nach Klasse 1 und vor allen anderen, nach Klasse 2 nur mit gemessenem Zeitvorrat; Benediktion und die letzte Ladung Essenzielle Würde nur bei Rückstand; Nichtheiler nur, wenn die Frist ohne sie nicht reicht | „Heilziele außerhalb der Gruppe: Figuren, die nur Einzelheilung besiegt“ | Erkennung im Spiel beobachtet (Upload vom 17.11.2026); Heilerpfad statisch | Zeilen je erkannter Figur, je Einsprung der Nichtheiler und je Wellenende |
| E6 | Das Mittel richtet sich nach der Gefahr; kein Mana für Heilung, die nicht ankommt | eine Flächenheilung zählt bei einem Träger einer Heilsenkung nur das Defizit, das Heilung bei ihm schließen kann | „Heilung, die nur geschwächt ankommt“ | Befund in Windurst, 03.11.2026; statisch | „heal reduction: …“ |
| E7 | Der Text der Einstellung bindet | ein Einzelheilzauber bricht nur ab, wenn seit Beginn Heilung eines anderen gelandet ist und das Ziel die Heilung nicht mehr braucht | „Einen Heilzauber abbrechen, den andere überflüssig gemacht haben“ | Mitschnitt vom 04.11.2026; statisch | „heal stopped“, „heal kept“ |
| E8 | Das Mittel richtet sich nach der Gefahr; sein Hinweis vom 05.11.2026 zur Blutung | eine Reinigung geht nur vor einer Heilung, wenn sie selbst ein Leben rettet, einen Umschlag verhindert oder dem angegriffenen Tank seine Aktionen zurückgibt, und weicht dann der kritischen Klasse | „Reinigung oder Heilung“ | Odin-Kampf, Upload vom 05.11.2026; statisch | keine Spurzeile: unbelegt, ob eine Rotation an der zentralen Reinigungswahl vorbei reinigt |
| E9 | Oberstes Ziel ist das Überleben der Gruppe | eine Flächenheilung um den Wirkenden misst ihren Bedarf an den Mitgliedern in ihrem Radius, nicht am Wirkenden | „Flächenheilungen um den Wirkenden messen den Bedarf an den Getroffenen“ | statisch | keiner |
| E10 | Sicherheit vor Schaden | eine freundliche Bodenfläche geht an die Stelle, die mehr Mitglieder deckt, nie an eine mit weniger | „Bodenflächen dort, wo die Gruppe steht“ | statisch | keiner |
| E11 | Heilungen nach Heilschwelle und Umfang beurteilen, manaeffizient, ohne die Fähigkeiten für spontane Heilungen sinnlos zu verbrauchen (seine Vorgabe, 16.12.2026) | ein Heilzauber auf ein Mitglied über der Schwelle seiner Aktion nur, wenn die Vorausschau es beim Eintreffen darunter sieht, und die zählt nur mit einem Grund (Konzept 08, R12); eine Heilfähigkeit nur unter ihrer Schwelle; eine Heilung, die unabhängig vom Bedarf fällt, nur, wo sie nichts kostet | „Heilungen über der Schwelle“ | Mitschnitt vom 16.12.2026, alle 258 Heilwürfe; Modell `heal_policy_model.py --sample-cap` | „heal on forecast -> …“; „critical heal GCD -> …“ mit Gesundheit und Faktor; für die großen Gruppenheilungen in eine Serie „hit series … called light“, „held to its end“ und „was held, the party fell to …“ (Konzept 08, R11) |

**Tragende Annahmen.** Jede trägt eine Regel; was geschieht, wenn sie nicht stimmt, und welcher Lauf es zeigt:
- *Letzter Ausweg, Anteil:* Der höchste gültige Anteil eines Treffers sagt den nächsten nicht zu klein voraus. Stimmt
  sie nicht, stirbt ein Mitglied einmal je Treffer und Gebiet; danach gilt der Treffer als ungemessen. Lauf:
  „… hold underestimated …“.
- *Letzter Ausweg, Reichweite:* `DefaultGCDRemain + DefaultGCDTotal` deckt die Zeit bis zur Landung einer
  jetzt begonnenen GCD-Heilung. Bei freiem GCD sind es 2,5 s; Vitra wirkt 2,0 s, und eine Heilung traf im gemessenen Fall
  0,54 s nach dem Druck ein (Tetragrammaton, 13.12.2026), zusammen 2,54 s. Der Schaden wird seinerseits verzögert abgezogen
  (im selben Fall 0,49 s nach der Trefferzeile). Stimmt die Annahme nicht, hält die Regel die Vollheilung in einem Spalt
  von Zehntelsekunden, in dem weder der Zauber noch sie rechtzeitig landet; das Lernen greift dort nicht.
- *Letzter Ausweg, Deckung:* Die kleinste gemessene Heilmenge der günstigeren Sofortheilung wird beim nächsten Mal
  erreicht. Stimmt sie nicht, zählt die Deckung im Gebiet nicht mehr. Lauf: „… cover failed …“.
- *HoT ohne Gefahr:* Der größte im Gebiet gemessene unangekündigte Schaden auf ein unangegriffenes Mitglied binnen eines
  Serverticks begrenzt den nächsten; ein zu schwacher HoT zeigt sich binnen eines Ticks am Fall; gerichteter Schaden
  kommt nur von einem Gegner, der das Mitglied im Ziel hat oder im letzten Tick traf. Stimmt eine nicht, gilt die Regel
  im Gebiet nicht mehr. Lauf: „… off in this area“.
- *Notfallheilung:* Die Warteschlange des Spiels bleibt stehen, wenn eine Fähigkeit über `UseActionLocation` sofort
  ausgeführt wird. Stimmt sie nicht, drückt RSR den GCD neu; Preis eine Anfrage. Lauf:
  „emergency heal“ vor „ahead of the queue: …“, mit dem Stand der Warteschlange davor und danach.
- *Klasse 1:* Die Vorausschau korrigiert sich selbst gegen den Verlauf (`ScoreTtkForecast`). Stimmt sie nicht, geht ein
  GCD an ein Mitglied, das ihn nicht braucht, oder einer zu spät an eines, das fällt. Nach einem einzelnen großen
  Treffer liegt sie bewusst zu tief und zählt nur, wenn ein weiterer solcher Treffer das Mitglied an die Heilschwelle brächte (Konzept 08,
  „Ein einzelner Treffer ist noch kein Fall“). Lauf: „critical heal GCD -> …“
  mit der Gesundheit des kritischen Mitglieds und dem Faktor; Vorhersage zu A1206.
- *Ohne Kampf:* Das Ruhebonus-Flag des Spiels deckt sich mit „kein Gegner greift an“. Stimmt sie nicht, wirkt RSR dort
  wie im offenen Gebiet, nur der einfache HoT. Lauf: „… in a sanctuary no enemy attacks …“ gegen den Mitschnitt.
- *Reiryu:* Eine Figur, die so aussieht und keine Heilung annimmt, meldet 0 LP auf eine eigene Heilung. Stimmt sie
  nicht, gehen Heilungen ins Leere, solange sie steht.
- *Geschwächte Heilung:* Das Kritflag, das das Spiel je Ziel mitliefert, trennt kritische von gewöhnlichen Heilungen.
  Stimmt sie nicht, wird der Durchlass um den Kritfaktor falsch gemessen, und die Flächenheilung kommt für den Träger
  später oder früher („Heilung, die nur geschwächt ankommt“, *Messung*). Lauf: „heal reduction: …“.
- *Reinigung:* Jede Rotation reinigt über die zentrale Reinigungswahl. Am Code bestätigt: Weißmagier, Astrologe, Gelehrter,
  Weiser, Barde, Blaumagier, Beastmaster und die Phantomjobs wählen ihr Ziel über `TargetType.Dispel`.

## Der letzte Ausweg

**Seine Präzisierungen vom 10.12.2026, im Wortlaut:**
„benediction gilt nur für frisch gerezzte, wenn danach ein gegnerisches schadensevent ansteht. nicht für den selbst
verschuldeten frühzeitigen angriff. da gilt ein normaler heal und ein hot, der dann zum maximum hp aufschließt.“ – „und
selbst beim gegnersischen schadensevent muss berücksichtigt werde, wieviel schaden voaussichtlich entstehen wird. der
spieler soll überleben. das geht meist auch ohne volle hp“ – „benediction ist der letzte ausweg, wenn andere heals und
hots in der verbleibenden zeit nicht zum überleben ausreichen“ – „es ist in solchen fällen nicht das mittel erster
wahl“. Sie grenzen seine Vorgabe „Das Mittel richtet sich nach der Gefahr, nicht nach dem Gesundheitsstand“ ein: Gefahr
heißt nicht, dass irgendetwas ansteht, sondern dass das Mitglied den nächsten Schaden mit den übrigen Heilungen nicht
überlebt.

*Was gilt* (A1040; Erkennung `DataCenter.LastResortDeficit` mit `LastResortHeal`, Entscheidung in den vier Heilern über
`ObjectHelper.LastResortShortfall`, die Deckung über `CustomRotation.ChooseLastResort`): Die teuerste Einzelheilung geht nur, wenn dem Mitglied für den nächsten Schaden, den
kein Heil-GCD mehr erreicht, Gesundheit fehlt.
- *Was ein Heil-GCD noch erreicht:* Ein Heil-GCD, der beim nächsten freien GCD beginnt, landet spätestens nach der
  Restzeit bis dahin und einer GCD-Länge (`DefaultGCDRemain + DefaultGCDTotal`). Schaden, der später kommt, bekommt erst die
  normalen Heilungen; die Regel fragt in jedem Bild neu, und wenn er näher rückt, ohne dass sie gereicht haben, wird die
  Vollheilung frei. Die GCD-Länge statt der Wirkzeit der Heilung überschätzt deren Dauer und gibt die Vollheilung im
  Zweifel früher frei.
- *Wie viel fehlt:* die vorausberechnete effektive Gesundheit (Schild eingerechnet) abzüglich der erwarteten Anteile
  aller Treffer, die in der Reichweite landen, zusammengezählt – zwei Zauber zu je 10 % lassen ein Mitglied bei 28 % mit
  8 % zurück, obwohl jeder allein 18 % übrig ließe –, gemessen an der Linie der kritischen Klasse
  (`HealthForDyingTanks`) – dieselbe Grundlage wie die Heilung vor dem Treffer (Konzept 08,
  „Heilung vor dem angekündigten Treffer“): Wer nach dem Treffer bei wenigen Prozent steht, fällt am nächsten Tick.
  Erwarteter Anteil: bei einem gelisteten Flächenzauber, der ihn erreicht, der Wert der Flächentabelle unter der
  Minderung, die dann steht (`AreaShareNow`); bei einem Zauber auf ihn der Wert der Tankbuster- oder Zieltreffertabelle, ebenso
  unter der Minderung, die beim Einschlag noch steht
  (`TankbusterTable.PredictedShare`, `PredictedAimedShare`); bei einem Flächenschaden aus BossModReborn der gemessene
  angekündigte Anteil (`AnnouncedAreaShare`; nicht ein zweites Mal, wenn derselbe Zauber schon auf dem Schirm gezählt
  ist). Ohne Treffer kein Fehlbetrag aus Treffern: Wer nur durch den eigenen frühen Angriff tief steht, bekommt Heilung
  und HoT (seine Worte). Fällt seine Gesundheit messbar, zählt der Stand nach der Reichweite des Heil-GCD
  (`GetHealthRatioIn`). Ohne Messwert – ungemessene Aktion, ein Flächenwurf ohne Listeneintrag, dessen Fläche ihn
  erreicht („Ungelistete Flächenwürfe im letzten Ausweg“), Stapel- oder Streumarker, Tankbuster-Marker auf ihm, ein
  Tankbuster aus BossModReborn auf einen Tank – fehlt ihm alles, und es gilt das Verhalten ohne die Regel: Die
  Vollheilung ist frei. Gefragt wird jeder Wurf auf dem Schirm (`CastingEnemies`), nicht nur die Würfe, die die
  Abwehrregeln lesen (`AreaCasters`): Diese führen ein unanwählbares Hilfsobjekt erst, wenn seine Aktion gelistet ist,
  weil die Liste dort der Beleg ist, dass eine Abwehr lohnt (Konzept 13, A277); hier ist ein unbekannter Treffer die
  Gefahr selbst.
- *Aggro:* Greift ein Gegner das Mitglied an (`TargetedPartyMembers`), landen seine Autoangriffe in der Reichweite des
  Heil-GCD, ohne Zauberleiste, und mit ihnen Sofortaktionen, Folgetreffer und DoT-Ticks, die keine Messung vorhersagt:
  Dem Mitglied fehlt alles, die Vollheilung ist frei, wie ohne die Regel („Autoangriffe im letzten Ausweg“). Seine Worte
  nennen Aggro neben dem Schadensereignis als den Fall, in dem stärker geheilt werden muss. Der Verlauf
  ersetzt das nicht: Wiegen Regen und Medica II die Autoangriffe auf, liefert er keine Restzeit, und der nächste Schlag
  trifft einen Tank bei 10 % (A1046).
- *Nach der Wiederbelebung:* Solange das Fenster der Temporären Unverwundbarkeit läuft – gemessen ab dem Status, und
  nach einem frühen Angriff bis zu seinem ursprünglichen Ende –, zählt nur Schaden, der nach dem Fenster landet. Was
  davor landet, deckt der Schutz; greift das Mitglied vorher an, ist der Verlust selbst verschuldet, und es bekommt die
  normalen Heilungen. Beendet es den Schutz mit einer anderen Aktion – einer Heilung, einer Wiederbelebung, einer Beschwörung, Sprint –, endet
  das Fenster mit dem Status, und jeder anstehende Treffer zählt wieder (A1653). Angriff ist, was laut Wirktext Schaden macht; erkannt am laufenden Wirken oder an der
  gelandeten Aktion. *Gemessen* (29 Mitschnitte): 248 Fenster endeten vorzeitig mit einem Angriff, 356 mit etwas anderem; danach starben im Fenster oder bis 3 s
  dahinter 5 und 13 Mitglieder. *Preis:* die Vollheilung geht öfter auf einen Wiederbelebten, aber nur, wenn ein Treffer
  ansteht, den er so nicht überlebt. Das ist die Lesart seines Wortlauts „nicht für den selbst verschuldeten
  frühzeitigen angriff“:
  Selbst verschuldet ist der frühe Angriff, und mit ihm der Treffer, den der Schutz ohne ihn gedeckt hätte. Die
  Gegenlesart – mit dem Ende des Schutzes sei der Treffer ein Gegnertreffer nach der Wiederbelebung, und
  „der spieler soll überleben“ gebe die Vollheilung frei – trägt sein Wortlaut nicht, weil der zweite Satz sonst nichts
  zum ersten hinzufügte. Ihr Preis: Ein Wiederbelebter, der früh angreift und im ursprünglichen Fenster einen tödlichen
  Treffer nimmt, stirbt, auch wenn bis zum Treffer genug Zeit für eine Benediktion bliebe. Marker zählen dann erst, wenn
  das Fenster endet, bevor ein Heil-GCD landet; der fallende Verlauf zählt im Fenster nicht. Das Fenster liest die rohe
  Restzeit des Status (`StatusHelper.TimedStatusLeft`), nicht `StatusTime`: Der Client zählt Status 418 vor der Meldung
  des Servers auf 0 herunter (Konzept 11, „Nach der eigenen Wiederbelebung“, „Mechanik, gemessen“), und `StatusTime`
  liest eine Restzeit von 0 als dauerhaften Status (`float.MaxValue`). Die Addition auf die Uhr warf dort in jedem Frame
  bis zum Ende des Status und brach den Zielupdater hinter dem letzten Ausweg ab: Fortgetragene HoTs, Tankbuster-Zauber,
  Provozieren- und Unterbrechungsziel blieben bis zu einer Sekunde nach jeder Wiederbelebung auf dem Stand davor
  (A1058). Eine Restzeit von 0 heißt hier: Das Fenster endet jetzt.
- *Verhängnis, das nur volle Gesundheit löst* (A1646; `StatusHelper.FullHealingDeadline`): Es tötet an seinem Ende, gleich wie viel
  das Mitglied dann hat, solange es nicht voll ist. Der Fehlbetrag ist deshalb alles, was bis zur vollen Gesundheit fehlt, sobald
  das Ende in die Reichweite des Heil-GCD rückt; bis dahin gehen die übrigen Heilungen, die das Mitglied unter Verhängnis
  ohnehin als tiefstes sehen. Dass sie es mit 1 % lesen, ist kein fallender Verlauf (A1773; „Reinigung oder Heilung“). Gelesen am Wirktext (endet erst mit voller Heilung, tötet), nicht an Ids. Gemessen (29 Mitschnitte): 63 Fälle von
  Status 1769, 15 oder 20 s lang; die Heilung löste ihn meist nach 5 bis 7 s, einmal erst nach 11,9 von 15 s, und zwei
  Träger ohne jede Heilung standen am Ende bei 5 %. Dort hielte RSR die Benediktion ohne diese
  Regel bis zum Tod, weil kein Treffer angekündigt ist. Früher freigeben kostete sie in fast allen Fällen ohne Nutzen.
- *Unangekündigter Schaden zählt nicht* (A1646): Der größte Schaden, der im Gebiet ein Mitglied ohne Aggro traf, gibt die Vollheilung
  nicht frei. Gemessen: 983-mal fiel ein Mitglied ohne Aggro auf 15 bis 30 %; zehnmal (1 %) starb es ein bis vier Sekunden später an einem Treffer ohne
  Wirkbalken, zwölfmal an einem mit – den die Regel liest. Mit der Freigabe ginge die Vollheilung 983-mal für diese zehn
  und fehlte beim nächsten Tankbuster. Das entspricht seiner Vorgabe: ein anstehendes Schadensereignis, nicht ein mögliches.
- *Nicht das Mittel erster Wahl:* Der Weißmagier nimmt Tetragrammaton, wenn es jetzt auf dasselbe Ziel gehen kann und
  seine gemessene Heilmenge (`GetObservedHealPerCast`, kleinster Wert im Gebiet) mehr als das Fehlende deckt – genau das
  Fehlende brächte das Mitglied nur auf die Linie, also in die kritische Klasse –, und zwar sofort, vor Asylum und
  Divine Benison, die sonst den Zug nehmen könnten, bis der Treffer gelandet ist. Benediktion nur darüber hinaus.
  Ungemessen deckt Tetragrammaton nichts, und Benediktion geht wie ohne die Regel. Die Deckung wird erst gefragt, wenn
  ein Fehlbetrag besteht. Die übrigen Heiler: „Die günstigere Sofortheilung je Heiler“.
- *Lernen im Spiel* (`code.md`, „Entscheidung zur Laufzeit“): Hält die Regel die Vollheilung zurück, weil ein gemessener
  Treffer überlebbar schien, merkt sie sich Mitglied, jeden Treffer, auf dem der Halt ruht, und seine Landezeit. Ist das
  Mitglied tot oder dem Tod nahe, irgendwann vom Landen eines Treffers bis eine GCD-Länge danach, gilt dieser
  Treffer im Gebiet als ungemessen – das Verhalten ohne die Regel. *Dem Tod nahe* heißt: ohne Unverwundbarkeit und mit
  seiner Gesundheit samt Schild, nach Abzug des gemeldeten Schadens, höchstens an `HealthForDyingTanks`
  (`StandsNearDeath`). Die Vorausschau der kritischen Klasse zählt hier nicht: Sie sagt, wie es bis zur nächsten Heilung
  weiterginge, und gehört in die Wahl der Heilung; ob der Halt gescheitert ist, sagt, was geschah. Mit ihr standen
  Mitglieder mit 65, 76 und 100 % ihrer Gesundheit als gescheitert da – drei von sechs Fehlschlägen aller Spuren bis zum
  24.12.2026 –, Tetragrammaton zählte im ganzen Gebiet nicht mehr, und Benediktion ging, wo es gereicht hätte. Alle Treffer, nicht nur der größte: Ruhte der Halt auf
  zweien, und der kleinere war unterschätzt, hielte er sonst beim nächsten Mal allein wieder. Jeder Stand, nicht nur der
  am Ende: Fiel das Mitglied auf 3 % und fing die dann freie Benediktion es auf, stünde es am Ende über der Linie, und
  der Halt wiederholte sich. Ebenso die Deckung: Hielt Tetragrammaton die Benediktion zurück, und steht das Mitglied von
  der Reichweite bis eine GCD-Länge danach tot oder dem Tod nahe da, zählt die Deckung im Gebiet nicht mehr. Jeder Schritt
  schreibt eine Zeile in `DefenseTrace.log` („last-resort heal held …“, „… covered …“, „… underestimated …“, „… cover
  failed …“). Endet der Kampf, gilt ein Halt, dessen Treffer gelandet ist, als gescheitert, wenn das Mitglied tot ist; die
  übrigen verfallen. Stirbt es am Halt und die Gruppe in den Sekunden danach, lernte die Regel sonst nichts, und der
  nächste Versuch im Gebiet wiederholte es. Nach einer Niederlage aus anderem Grund trifft das einen Treffer zu viel – die
  Seite ohne die Regel. Aus Schaden jenseits der Reichweite des Heil-GCD lernt sie nichts: Für ihn hält sie nur, bis er in
  die Reichweite rückt, und fragt dann neu.

*Im Kampf:* Fall vom 09.12., 11:45: Ohne diese Regel gab RSR um 09,247 Benediktion für das frisch Wiederbelebte bei 21 %
frei, weil „Augen auf“ gewirkt wurde; hinaus ging sie nicht („Hinter dem eingereihten GCD“). Das Fenster lief bis 13,83,
der Treffer lag um 10,344 darin – unter der Regel keine Benediktion, sondern Resega und die Heil-GCDs. Das Mitglied
griff um 10,076 an und starb am Treffer; nach seinem Wortlaut selbst verschuldet (Lesart unter
„Nach der Wiederbelebung“). Zwischen Angriff und Treffer lagen 0,27 s, zu wenig für eine Benediktion; in diesem Fall
ändert die Lesart nichts. Ein Schadensausteiler bei 29 % vor einem Raidwide, der gemessen 12 % nimmt (Rest 17 %, über 15
%), behält Benediktion für den Tank und bekommt Cure II; bei 25 % bliebe er mit 13 % unter der Linie, und es geht die
Antwort darunter. Derselbe bei 25 % vor einem Raidwide von 30 %, der in 1,5 s landet, bei 2,0 s Restzeit des GCD: Es
fehlen 0,15 + 0,05 = 20 %; Tetragrammaton sofort, wenn es gemessen 25 % heilt; bei gemessen 20 % Benediktion. Ein Tank
bei 10 % nach einem Tankbuster, den der Boss weiter schlägt: Benediktion, auch wenn der Verlauf gerade nicht fällt.

*Optionen.* (0) Nichts ändern: Jeder angekündigte Flächenzauber im Bereich und jeder fallende Verlauf geben Benediktion
für jeden unter 30 % frei, auch für den Wiederbelebten unter Schutz und vor einem kleinen Treffer; sie fehlt dann beim
nächsten Tankschaden. (a) Die Regel dieses Abschnitts. (b) Frisch Wiederbelebte ganz von Benediktion ausnehmen: verfehlt
seine Vorgabe, die sie bei einem Treffer nach dem Fenster zulässt, und den Rest seiner Präzisierungen. (c) Benediktion
in der Reihenfolge nach Tetragrammaton stellen, ohne zu rechnen: gibt Tetragrammaton auch dort aus, wo es nicht reicht,
und schiebt Benediktion um eine Ausführungssperre hinter einen Treffer, der gleich landet. (d) Rückbau: die Option
„Benediction only as the last resort“ aus. *Abwägung:* (a) Stärken: Die Vollheilung bleibt für den Fall, für den sie da
ist; der
Gefährdete bekommt die günstigeren Heilungen, die ihn nach seinen Worten meist tragen. Schwächen: Ein gemessener Anteil
kann den Treffer unterschätzen (ein Treffer streut nach oben, und die Tabelle kann einen gealterten Wert führen; sonst hält sie den höchsten); dagegen die Linie der
kritischen Klasse als Rest und das Lernen nach dem ersten Fehlschlag. Chancen: Mit jedem Messwert wird die Regel
genauer. Bedrohungen: Ein Patch, der einen Treffer verstärkt, kostet einmal, dann gilt die Aktion als ungemessen. Preis
der Aggro: Ein angegriffener Tank unter der Schwelle bekommt die Vollheilung wie vor der Regel, auch wo Cure II reichte
– die Seite der Sicherheit, weil unter Aggro auch Treffer ohne Zauberleiste landen („Autoangriffe im letzten Ausweg“).
(0) verschwendet die Vollheilung in jeder solchen Lage; (b) und (c) verfehlen den Wortlaut; (d) gibt die Vollheilung
jedem unter ihrer Schwelle, ohne nach Gefahr zu fragen. *Bilanz:* (a) überwiegt; ihr Preis ist ein einmaliger Fehlschlag
je unterschätzter Aktion und Gebiet, gemildert durch die Linie.

*Gegenthesen.* *Kein Defekt:* Benediktion am 09.12. war richtig, das Mitglied starb ja – widerlegt durch seine Vorgabe:
Der Treffer lag im Schutzfenster, der Tod folgte dem eigenen Angriff. *Option falsch:* Die Reichweite des Heil-GCD
könnte zu lang sein, sodass die Vollheilung zu spät käme – sie ist zu lang angesetzt, also gibt sie früher frei, nicht
später; eine Heilung, die zwischen Drücken und Landen auf einen Zauber trifft, der das Ziel verfehlt, ist der Fall der
kritischen Klasse, die den Heil-GCD selbst zuerst auf ihn lenkt. *Option falsch, zweite:* Aggro allein sei keine Gefahr,
der Verlauf zeige sie – widerlegt: Gegenheilung hält den Verlauf flach, der nächste Autoangriff trifft trotzdem.
*Ausgeliefert, und nichts ändert sich – warum?* Er hat die Option der Gefahrenbindung aus, dann entscheidet die Schwelle
allein; oder die Treffer sind ungemessen, dann ist die Vollheilung frei. Beides zeigt die Zeile „last-resort heal …“
nicht, weil die Regel nicht hält.

### Die günstigere Sofortheilung je Heiler

*Sachstand* (A1045; Anforderung L4): Fehlt einem Mitglied vor dem nächsten Schaden Gesundheit, geht je Heiler zuerst die
günstigere Sofortheilung auf dasselbe Ziel, wenn ihre gemessene Heilmenge (kleinster Wert im Gebiet) mehr als das
Fehlende deckt: Revitalisierung (`LustratePvE`) vor Weise Voraussicht (`ExcogitationPvE`), Druochole vor Taurochole,
Kongruenz (`CelestialIntersectionPvE`) vor der letzten Ladung Essenzielle Würde (`EssentialDignityPvE`), Tetragrammaton
vor Benediktion. *Anlass:* Ohne diese Deckung gingen die teuren auch dort, wo die günstigere reichte, und fehlten beim
nächsten Tankbuster. *Grundlagen* (Spielblätter, xivapi v2, `language=de`, 10.12.2026): Weise Voraussicht (7434) und
Taurochole (24303) haben 45 s Abklingzeit, Revitalisierung (189) und Druochole (24296) 1 s; je zwei kosten dieselbe
Leiste (Ätherfluss, Humor), eine Ladung. Essenzielle Würde (3614) lädt in 40 s nach, bis zu drei Ladungen („Maximum Charges: 3“), Kongruenz (16556) in 30 s, bis zu
zwei („Maximum Charges: 2“; xivapi, 17. und 26.12.2026; die Höchstzahl gilt auf Stufe 100); beide kosten nichts. Raffinesse (Recitation, 16542) wirkt nur
auf Adloquium, Concitation, Indomitability und Excogitation
(„Allows the execution of Adloquium, Concitation, Indomitability, or Excogitation without consuming resources“), nicht
auf Revitalisierung. Benediktion (140) 180 s, Tetragrammaton (3570) 60 s. Weise Voraussicht heilt erst, wenn die
Gesundheit auf die Hälfte oder darunter fällt oder die Wirkung endet; Taurochole mindert den Schaden zusätzlich; Kongruenz legt zur
Heilung eine Barriere (Wirktexte).
- *Optionen.* (0) Nichts ändern. (a) Je Heiler die günstigere Sofortheilung auf dasselbe Ziel, wenn ihre gemessene
  Heilmenge (`GetObservedHealPerCast`, kleinster Wert im Gebiet) mehr als das Fehlende deckt, und dann sofort an der Stelle
  der teuren – dieselbe Regel wie beim Weißmagier, an einer Stelle für alle vier (`ChooseLastResort` mit
  `CheaperHealCover`). (b) Die günstigere ohne Rechnung vor die teure stellen. (c) Rückbau: die Optionen „… only as the
  last resort“ aus.
- *Abwägung.* (a) Stärke: Die teure Heilung bleibt für den nächsten Tankbuster – 45 s bei Weise Voraussicht und
  Taurochole, 40 s bei der Ladung Essenzielle Würde. Schwäche: Die günstigere heilt weniger; sie geht nur, wo sie
  gemessen mehr als das Fehlende deckt. Taurochole mindert, Druochole nicht: Gedeckt heißt aber ohne diese Minderung
  über der Linie, das Mitglied überlebt den Treffer auch so. Die Barriere von Kongruenz zählt nicht mit (die Messung
  kennt nur die Heilung): Die Deckung wird unterschätzt, nie überschätzt. Kosten: Revitalisierung und Druochole kosten
  dieselbe Ladung wie die teure (außer unter laufender Raffinesse, *Wo*), Kongruenz ihre eigene Abklingzeit, und sie
  steht im Pfad ohnehin direkt danach. Bedrohung: ein Treffer, der stärker ausfällt als gemessen – dagegen das Lernen
  (die Deckung gilt im Gebiet nicht mehr, wenn das Mitglied danach tot oder kritisch dasteht). Ungemessen deckt die
  günstigere nichts, und es gilt das Verhalten ohne die Regel. (b) gibt die günstigere auch aus, wo sie nicht reicht,
  und schiebt die teure um eine Ausführungssperre hinter einen Treffer, der gleich landet (wie beim Weißmagier
  verworfen). (c) gibt die teure Heilung jedem unter ihrer Schwelle, ohne nach Gefahr zu fragen.
- *Wo:* Unter laufender Raffinesse ist Weise Voraussicht die günstigere (A1329): Sie kostet dann keinen Ätherfluss und
  heilt sicher kritisch, Revitalisierung kostet weiter einen und heilt wie sonst. Sie geht dann auch, wo Revitalisierung
  das Fehlende deckt, unter zwei Bedingungen. Das Ziel steht auf der Hälfte seiner Gesundheit oder darunter: Nur dort
  heilt sie sofort (Wirktext 7434: heilt, wenn die Gesundheit auf 50 % oder darunter fällt; dass sie auf ein Ziel, das schon darunter steht,
  sofort auslöst, folgt aus dem Text und ist nicht gemessen), darüber heilt Revitalisierung vor dem Treffer und Weise
  Voraussicht erst danach. Und Raffinesse ist nicht für Indomitability oder die Schildverteilung vor einem Raidwide
  gedrückt. Weise Voraussicht fehlt danach 45 s; ohne die Regel fehlte sie meist ebenso, weil sie in der letzten
  Gelegenheit vor dem Ende von Raffinesse auf den Tank geht (Konzept 01, „Recitation fällt in der letzten Gelegenheit
  auf den Tank“), und der Ätherfluss dazu. Welche
  Ladung und welcher Auslöser die Regel fragen: „Gilt für jeden Heiler, nicht nur den Weißmagier“. Beim Astrologen lässt
  der GCD-Pfad die Heil-GCDs aus, wenn Essenzielle Würde oder an ihrer Stelle Kongruenz geht.
- *Falsifikation.* Kein Defekt? Ohne Deckung ging Taurochole für einen Treffer, den Druochole abfing, und fehlte beim
  Tankbuster 30 s später – die 45 s laufen. Option falsch? Revitalisierung und Druochole kosten nichts, was die teure nicht
  auch kostete, außer unter laufender Raffinesse (*Wo*); Kongruenz fehlt danach nur, wenn es ihre letzte Ladung war,
  bis zu 30 s, die Ladung Essenzielle Würde fehlte 40 s. Ausgeliefert, und nichts ändert
  sich? Ohne Messwert im Gebiet deckt die günstigere nichts; Druochole und Revitalisierung gehen oft und sind nach dem
  ersten Wurf gemessen, Kongruenz nach dem ersten Wurf im Gebiet. Ohne die Optionen „… only as the last resort“ fragt kein
  Heiler die Regel.
- *Prüfmittel:* `check_emergency_heal_threat.py` verlangt die Deckung in allen vier Pfaden; Zeile „last-resort heal
  covered: …“ in `DefenseTrace.log`.

### Autoangriffe im letzten Ausweg

*Sachstand* (A1046; Anforderung L7): Greift ein Gegner ein Mitglied an, gilt der Schaden in der Reichweite des Heil-GCD
als ungemessen, und die Vollheilung ist frei, sobald das Mitglied unter ihrer Schwelle steht. Gemessene Autoangriffe
ersetzen das nicht: Wer angreift, landet auch Treffer ohne Zauberleiste, und den ersten davon sieht keine Rechnung
kommen. *Anlass:* Ein angegriffener Tank bei 28 % bekommt Benediktion, auch wo die nächsten Schläge ihn über der Linie
ließen und Cure II reichte; sie fehlt dann beim nächsten Tankbuster (180 s).
- *Grundlagen* (sein Mitschnitt vom 09.12.2026, `Network_30307_20261209`, alle Treffer von Gegnern auf Mitglieder mit
  Schaden; Umfang: der ganze Mitschnitt, 2400 Autoangriffe „Attacke“ in 423 Paaren aus Gegner und Mitglied, davon 260
  mit mindestens zwei und 139 mit mindestens sechs Schlägen; die übrigen Mitschnitte nicht, weil schon dieser die Bauart
  widerlegt; Zählung vom 10.12.2026). Autoangriffe: Takt 3,0 s (10. Perzentil 3,02 s, Median 3,03 s, über die 139 Paare,
  Abstände von 0,5 bis 10 s); der typische Schlag eines Paars (sein Median) nahm im Median 4,8 % der maximalen
  Gesundheit, im 90. Perzentil 10,1 %, höchstens 28,9 %; der größte einzelne Schlag 39,1 %. Ab dem zweiten Schlag
  übertraf im Median jeder neunte spätere Schlag den bis dahin größten, höchstens um das 2,14-Fache. Dieselbe Id teilen
  viele Gegnerarten (368 sechzehn Namen, 366 fünfzehn); ein Gegner schlug auch mit einer „Attacke“ der Kategorie Zauber
  (78E4, 55 Schläge; xivapi v2, 10.12.2026). Neben den Schlägen landeten dieselben Gegner Sofortaktionen ohne
  Zauberleiste auf Mitgliedern, bis 56 % der maximalen Gesundheit (Hydrophobie), 54 % (Bitteres Los), 53 %
  (Raketenstart, Große Kluft); dazu Folgetreffer mehrstufiger Zauber nach dem angekündigten ersten und DoT-Ticks.
- *Nachstellung* (am selben Mitschnitt, alle 0,5 s eines angegriffenen Mitglieds, Reichweite 2,5 bis 5 s, die Linie 15 %): Die Autoangriffe allein übertrafen die Vorhersage aus größtem Schlag
  und kürzestem Takt in 3 von 9528 gemessenen Zeitpunkten um die Linie oder mehr; mit Sofortaktionen und DoT-Ticks in 48,
  um bis 40 Punkte; mit Folgetreffern in 126. Gilt ein Gegner nach seinem ersten Treffer ohne Zauberleiste als ungemessen
  und ein Mitglied unter einem DoT ebenso, bleiben 12 von 7766, um bis 38 Punkte: der erste solche Treffer eines Gegners
  (Große Kluft auf einen Tank, vorhergesagt 17 %).
- *Optionen.* (0) Aggro macht den Schaden ungemessen. (a) Je angreifendem Gegner sein größter gemessener Schlag auf das
  Mitglied mal der Zahl der Schläge, die bei seinem kürzesten Takt in die Reichweite fallen, zu den übrigen Treffern
  gezählt. (a′) Wie (a), doch ein Gegner, der in diesem Kampf einen Treffer ohne Zauberleiste auf das Mitglied gelandet
  hat, ein DoT auf ihm und jeder Gegner, der ihn ohne Eintrag in der Gegnerliste schlägt, machen alles ungemessen. (a″)
  Wie (a′), doch je Gegnerart im Gebiet gelernt, ob sie nur Autoangriffe landet, und erst danach gemessen. (b) Der
  Mittelwert der Schläge statt des größten. (c) Der Schadensstrom des Mitglieds über die letzten Sekunden
  (`StreamAhead` gibt es nur für den Spieler).
- *Abwägung.* (a) Stärke: Benediktion bleibt bei kleinen Schlägen. Schwäche, und sie entscheidet: Sofortaktionen,
  Folgetreffer und DoT-Ticks zählen nicht, die unter (0) die Aggro mitdeckt; in 126 von 9528 Zeitpunkten hätte der
  Rest die Linie verfehlt, in 48 davon schon ohne Folgetreffer, um bis 40 Punkte. Ein Tank bei 29 % unter Schlägen von 6 % behält Benediktion nicht, sondern
  stirbt an Hydrophobie mit 30 % und einem Schlag; die Lernsperre träfe nur die Id des Schlags. (a′) Stärke wie (a);
  Schwäche: Der erste Treffer ohne Zauberleiste eines Gegners bleibt unvorhersehbar (12 Zeitpunkte, Große Kluft), und
  seine Folgen trägt das Mitglied, bevor die Regel lernt. (a″) Stärke: auch der erste Treffer, sobald die Gegnerart im
  Gebiet einmal gekämpft hat. Schwäche: Ein Boss kämpft im Gebiet einmal und bleibt ungemessen – gerade dort, wo der
  Tankbuster kommt, für den Benediktion aufgespart werden soll; der Nutzen bleibt im Trash, wo kein Tankbuster kommt, und
  eine Gegnerart, die ihre Sofortaktion seltener zeigt als die Lernspanne, kostet einmal. (b) unterschätzt in der
  Hälfte der Schläge. (c) kennt der Code nur für den Spieler; sein Strom ist nach einer Gegenheilung leer. (0) Stärke:
  Jeder Schaden, den die Regel nicht sieht, ist unter Aggro gedeckt; seine Worte nennen Aggro als den Fall, in dem
  „stärker geheilt werden“ muss, „damit es überstanden werden kann“. Schwäche: Benediktion auf einen angegriffenen Tank
  unter der Schwelle, auch wo Cure II reichte; dagegen geht die Deckung durch die günstigere Sofortheilung nicht, weil
  ohne Messung nichts zu decken ist.
- *Entscheidung:* (0). Ein Preis bleibt bei jeder Bauart mit Messung: der erste Treffer ohne Zauberleiste eines
  Gegners, der sich nicht vorhersagen lässt; die Bauart, die ihn beseitigt (a″), verliert den Nutzen dort, wo er gebraucht
  wird, beim Boss. Sicherheit vor Schaden, gewichtet: Unter (a) hätte der Rest in 126 von 9528 gemessenen Zeitpunkten eines
  angegriffenen Mitglieds (1,3 %) die Linie verfehlt, durch Treffer bis 56 % der maximalen Gesundheit ohne Ankündigung;
  unter (a′) in 12 von 7766 (0,15 %), und jeder dieser Zeitpunkte ist ein möglicher Tod. Der Preis von (0) ist eine
  Benediktion, die beim nächsten Tankbuster fehlen kann, dann aber Tetragrammaton und die Heil-GCDs vor sich hat.
  (0) folgt seiner Vorgabe aus A180 (L1).
- *Falsifikation.* Kein Defekt? Benediktion auf einen Tank bei 28 % unter Schlägen von 6 % ist verschenkt – sie ist es nur,
  wenn bis zum nächsten Heil-GCD nichts anderes landet, und das sagt keine Messung voraus (Nachstellung). Option falsch?
  (a′) wäre im Mitschnitt in 12 von 7766 Zeitpunkten tödlich nah gewesen, (0) in keinem, weil frei. Ausgeliefert, und
  nichts ändert sich? Unter (0) ändert sich gegenüber dem Verhalten ohne Messung der Schläge nichts, und das ist gewollt.
- *Prüfmittel:* `check_emergency_heal_threat.py` verlangt im Aggro-Zweig den ganzen Fehlbetrag und in der Lernsperre
  jeden Treffer des Halts, jeden Stand vom Landen bis eine GCD-Länge danach und die Wertung der Toten beim Kampfende.

### Ungelistete Flächenwürfe im letzten Ausweg

*Sachstand* (A1077; Anforderungen L2, L5): Jeder Wurf auf dem Schirm zählt, dessen Fläche das Mitglied erreicht und der
in der Reichweite landet, ob die Aktion gelistet ist oder nicht und ob ein Gegner oder ein unanwählbares Hilfsobjekt sie
wirkt. Ohne Messwert in der Flächentabelle fehlt dem Mitglied alles, und die Vollheilung ist frei, sobald es unter ihrer
Schwelle steht. Ein Wurf ohne Fläche (Wirkungsreichweite 0) erreicht nach `AreaShapeReaches` jeden, wie die gelisteten
Würfe dieser Form; ausgenommen ist nur eine Aktion, die das Spiel als Stärkung oder Heilung eines Gegners gelernt hat
und die kein Mitglied schädigt (`HarmfulCasts.Of`: `AidsEnemy` ohne `HarmsMember`, Konzept 08,
„Andere schädliche Wirkungen“). Hat ein Wurf auf dem Schirm die Vollheilung freigegeben, bleibt sie für dieses Mitglied
frei, bis eine GCD-Länge nach dem Ende seiner Zauberleiste vergangen ist – die Spanne, in der L5 eine Landung noch ihrem
Wurf zurechnet. Gibt ein ungelisteter Wurf die Vollheilung frei, schreibt die Spur je Mitglied und Aktion im Kampf
einmal „last-resort heal freed: … unlisted, reaches … in … s, size unmeasured“; die Zeile nennt die Antwort der Regel,
nicht den Einsatz – der Astrologe fragt sie auch ohne die Schwelle von Essential Dignity (seine Strategie für die
GCD-Heilungen, „Gilt für jeden Heiler, nicht nur den Weißmagier“), der Auslöser von Recitation vor Excogitation.
- *Fehler* (A1058): Die Erkennung übersprang einen Flächenwurf, der weder gelistet noch auf das Mitglied gezielt war,
  und las nur die Würfe der Abwehrregeln (`AreaCasters`), in denen ein Hilfsobjekt mit ungelisteter Aktion fehlt. Der
  Wurf zählte damit weder gemessen noch als ungemessen – gegen L2, nach der ungemessen frei ist. *Zweiter Fehler:* Die
  Freigabe durch einen Wurf endete mit seiner Zauberleiste. Der Treffer landet danach (am 13.12. 0,28 s später);
  dazwischen hielt die Regel ohne Grundlage, und ein Halt ohne gemessenen Treffer wird nicht notiert, also lernte
  „Lernen im Spiel“ aus einem Tod dort nichts – gegen L5.
- *Im Kampf* (sein Mitschnitt vom 13.12.2026, San d'Oria, zweiter Gang, und seine Spur, die 0,27 s vor dem Mitschnitt
  liegt; Zeiten in der Spur): Raketenschlag (B075, Zauberleiste 8,7 s) landete, danach wirkten vier Hilfsobjekte alle
  2,14 s Raketenschlag (B076, Zauberleiste 0,7 s, Landung 0,98 s nach Beginn) auf vier Orte. Die erste Welle nahm dem
  Tank 71 % der maximalen Gesundheit und ließ ihn bei 11 %. Um 51,845 deckte Tetragrammaton „29 % von 3 % fehlenden“ –
  der Fehlbetrag kam aus dem fallenden Verlauf, die zweite Welle war noch nicht angekündigt –, und Benediktion blieb
  zurück; Tetragrammaton hatte keine Ladung, die Deckung zählte es dennoch, und einen Druck um 12:02:51 lehnte der
  Server mit „Not yet ready.“ ab („Erst mit einer Ladung“). Von 52,99 bis 53,69 standen die Zauberleisten der zweiten
  Welle auf dem Schirm, eine davon auf seinem Ort, und der Tank stand unter 30 %; Tetragrammaton ging um 53,65 los,
  seine Gesundheit stieg um 54,19. Die Regel übersprang die Welle. Sie traf ihn um 53,97 mit 77 %; abgezogen
  wurde der Schaden 0,49 s später, nachdem Tetragrammaton ihn von 12 auf 42 % gehoben hatte (ACT-Mitschnitt, dessen Uhr
  0,27 s nachgeht: Treffer 12:02:54.235, Heilung 54.457, Abzug 54.724), und er starb. Unter dieser Regel ist die Vollheilung ab 52,99 frei, bis eine GCD-Länge nach 53,69. Rechtzeitig war sie
  bis zum Druck von Tetragrammaton: Es heilte 0,54 s nach dem Drücken (53,65 bis 54,19), 0,27 s vor dem Abzug des
  Schadens. Eine Benediktion an seiner Stelle hätte den Tank mit 23 % stehen lassen (der Treffer nahm 149.897 von 195.545
  LP); dass der Heiler in diesem Moment weben konnte, zeigt der Druck selbst.
- *Grundlagen* (seine fünf Mitschnitte vom 10. bis 13.12.2026, je ganz; gezählt: Treffer von Aktionen eines Gegners mit
  eigener Zauberleiste, die nicht gelistet und nicht gemessen sind, auf Mitglieder seiner Gruppe): 175 Aktionen, 973
  Treffer, 35 davon auf ein Mitglied unter 30 %. 18 dieser 35 waren mindestens so groß wie seine Gesundheit davor, 17
  kleiner, der kleinste 4 % (darunter alle sechs Treffer von Korrumpierende Spucke in Pharos Sirius, 4 bis 13 %;
  Zählung vom 16.12.2026). Nicht gezählt
  sind Mitglieder, die aus der Fläche gingen, bevor sie landete; für sie gibt die Regel die Vollheilung ebenso frei.
  *Würfe ohne Fläche* (seine neun Mitschnitte vom 06. bis 15.12.2026, je ganz; Zählung vom 16.12.2026): 1.630
  Zauberbeginne ungelisteter Würfe ohne Fläche, die nicht auf ein Ziel gehen (Form „auf sich selbst“), 20 davon gelernte
  Stärkungen eines Gegners. Ihre eigene Aktion traf danach nur zweimal ein Mitglied; der Schaden kommt über eine andere
  Aktion. Von 0,5 s vor dem Ende der Zauberleiste bis eine GCD-Länge danach nahm ein Mitglied in 106 Fällen 30 % seiner
  maximalen Gesundheit oder mehr aus Sofortaktionen eines Gegners (ohne eigene Zauberleiste, ohne Autoangriffe), in 148
  Fällen 10 bis 30 %, in 148 weniger und in 1.208 nichts [Schätzung: das Fenster zählt auch Sofortaktionen anderer
  Gegner mit, die zufällig hineinfallen]. Am häufigsten mit 30 % oder mehr: Blaue Schockwelle (17 von 22), Eissturm,
  Doppeltes Verderben, Letzte Umarmung. In 64 Fällen stand während des Wurfs ein Mitglied unter 30 %; in 18 davon traf
  ein Gegner dieses Mitglied bis eine GCD-Länge nach der Zauberleiste, Autoangriffe eingeschlossen.
- *Optionen.* (0) Ungelistete, nicht gezielte Würfe nicht zählen. (a) Jeder Wurf auf dem Schirm, dessen Fläche das
  Mitglied erreicht, zählt; ohne Messwert ungemessen; die Freigabe hält bis nach der Landung. (b) Wie (a), doch
  zusätzlich ungelistete Flächentreffer in eine eigene Tabelle messen, die nur der letzte Ausweg liest, sodass ein
  kleiner Wurf nach seinem ersten Treffer gemessen zählt. (c) Wie (a), dazu je Aktion lernen, dass sie in Wellen
  wiederkehrt, mit Abstand und Dauer, und die nächste Welle zählen, bevor ihre Zauberleiste erscheint. (d) Rückbau: die
  Optionen „… only as the last resort“ aus. Für Würfe ohne Fläche: (e1) nie zählen, (e2) immer zählen, (e3) zählen,
  außer die gelernte Wirkung zeigt eine Stärkung eines Gegners.
- *Abwägung.* (a) Stärke: Der Wurf, der den Tank am 13.12. tötete, gibt die Vollheilung frei, sobald seine Zauberleiste
  steht, und bis nach seiner Landung, sodass ein Heiler, der gerade einen GCD wirkt, sie danach noch weben kann; mit ihm
  jeder ungelistete Wurf auf einen Ort, um einen Gegner oder als Linie, der ein Mitglied unter der Schwelle trifft – in
  den fünf Mitschnitten 18 tödliche Treffer. Die Fläche wird an ihrer Form gemessen (`AreaCastReaches`): Ein Mitglied
  außerhalb behält die Regel. Schwäche: Sie gibt frei, wo ein kleiner Wurf trifft (17 von 35) oder das Mitglied
  ausweicht; das ist dort das Verhalten ohne Gefahrenbindung, nie schlechter. Restpreis: Landet der Treffer, bevor der
  Heiler eine Webe-Lücke hat, kommt die Vollheilung zu spät; die Regel hält dann nicht, sie gibt frei, und das ist kein
  Fall für „Lernen im Spiel“, weil ohne die Regel dasselbe geschähe. (b) Stärke: Der kleine Wurf behält die Vollheilung
  nach seinem ersten Treffer. Die Messung trüge wie die gelisteten Würfe (größter Anteil einer Landung)
  und ihre Lernsperre (L5); die Abwehrregeln läsen eine eigene Tabelle nicht. Schwäche, und sie entscheidet: Sie schützt
  vor keinem gemessenen Schaden: 18 Freigaben durch 17 ungelistete Würfe (Spuren und Mitschnitte vom 16. bis
  24.12.2026). Fünfmal traf der Wurf das Mitglied, mit 64 bis 111 % seiner maximalen Gesundheit. Elf der Würfe trafen in
  den Mitschnitten überhaupt jemanden; bei jedem war die mittlere Landung mindestens so groß wie die Gesundheit des
  Mitglieds bei der Freigabe (kleinste: Ruf der Erde, 21 %). Die übrigen sechs trafen niemanden, ihre Größe ist unbekannt.
  Kein bekannter Wurf war also zu klein für die Freigabe. Dagegen kostet aber eine weitere gelernte Tabelle samt Speicher, und ihr erster Fehlgriff (ein am
  Rand gemessener Wurf mit Abfall zur Mitte) ist ein Beinahe-Tod, bevor die Lernsperre greift. Ohne belegten Schaden
  ohne sie wird (b) nicht gebaut; gebaut wird sie, sobald ein Mitschnitt zeigt, dass Benediktion für einen tödlichen
  Treffer fehlte, weil ein kleiner ungelisteter Wurf sie verbrauchte. (c) Stärke: frei schon vor der Zauberleiste der nächsten Welle.
  Schwäche, und sie entscheidet: Bevor die Zauberleiste steht, weiß niemand, wohin die Welle fällt; die Regel gäbe die
  Vollheilung für jedes Mitglied frei, das eine frühere Welle traf. (a) nimmt den Preis des Ausweichens auch hin, aber
  nur für ein Mitglied, das jetzt in der angezeigten Fläche steht; (c) für eines, das irgendwo steht. Den Fall vom
  13.12. deckt (a) ab 52,99; der Heiler webte um 53,65, rechtzeitig für eine Vollheilung (*Im Kampf*). (0) ließ den Tank sterben.
  (d) gibt die Vollheilung bei jeder Schwelle frei. (e1) übersieht einen ungelisteten Raidwide ohne Fläche bei seinem
  ersten Auftreten, wenn ein Mitglied schon unter der Schwelle steht (neuer Inhalt, kein Modul von BossMod, keine Aggro,
  flacher Verlauf) – in den neun Mitschnitten 106 Würfe, nach denen ein Mitglied 30 % oder mehr nahm –, und ihre
  Begründung, so sähen Stärkungen aus, trennt nicht: Von den 171 Aktionen ohne Fläche in der ausgelieferten Liste sind
  154 von derselben Form wie die Stärkungen (Zauber auf sich selbst, Reichweite 0, xivapi v2, 16.12.2026), und in seiner
  gelernten Tabelle schädlicher Würfe (Upload 15.12.) stehen 21 Stärkungen eines Gegners mit Zauberleiste ohne Fläche
  neben 13 schädlichen Würfen derselben Form. (e2) gibt bei jeder Stärkung frei. (e3) gibt bei der ersten Sichtung einer
  Stärkung einmal frei, danach nicht mehr.
- *Entscheidung:* (a) mit (e3). Sie bringt die Sicherheit der Variante ohne die Regel genau dort, wo ein unbekannter
  Treffer das Mitglied erreicht, und lässt die Regel überall sonst stehen; (b) und (c) tauschen einen Teil dieser
  Sicherheit gegen eine gesparte Benediktion, ohne dass ein Schaden belegt ist, den sie verhindern. Der Preis von (e3):
  Eine Aktion, die einen Gegner stärkt und zugleich Schaden ohne Status macht, gilt als Stärkung und zählt nicht
  [Schätzung: selten; belegt ist kein Fall]. Ein harmloser Wurf dieser Form gibt die Vollheilung für ein Mitglied unter
  der Schwelle frei – in den neun Mitschnitten 64 Mal, in 46 davon ohne Treffer auf dieses Mitglied danach. Das ist das
  Verhalten ohne Gefahrenbindung; dagegen stehen die 106 Würfe, nach denen ein Mitglied 30 % oder mehr nahm. Ein Lernen
  je Aktion, ob ihr Schaden folgt, beseitigte den Preis nicht: Der Schaden kommt über eine andere Aktion und oft von
  einem anderen Wirkenden, und die Zuordnung im Fenster (die Schätzung unter *Grundlagen*, Würfe ohne Fläche) machte aus
  einem zufälligen Treffer eine gelernte Gefahr und aus einem verschobenen eine gelernte Harmlosigkeit – dieselbe
  Schwäche wie (b), ohne belegten Schaden ohne sie.
- *Falsifikation.* Kein Defekt? Die Deckung um 51,845 war nach dem Stand auf dem Schirm richtig – widerlegt erst ab
  52,99: Ab da stand die Zauberleiste der tödlichen Welle auf seinem Ort, und die Regel las sie nicht. Option falsch?
  (a) gäbe die Vollheilung bei jedem kleinen ungelisteten Wurf frei – ja, wo das Mitglied unter der Schwelle steht und
  die Fläche es erreicht, und das ist das Verhalten ohne Gefahrenbindung; die Mitschnitte zeigen 18 tödliche gegen 17
  kleine Treffer. Ausgeliefert, und nichts ändert sich – warum? Der Treffer landet, bevor der Heiler weben kann, oder
  der Heiler hat die Vollheilung nicht bereit; dann zeigt die Spur „last-resort heal freed …“ für ein Mitglied unter der
  Schwelle seiner Vollheilung ohne die Vollheilung danach. Oder die Fläche ist eine Form, die `AreaCastReaches` nicht
  kennt; dann fehlt die Zeile, und der Fall steht als „cover failed“ oder „hold underestimated“ in der Spur.
- *Kosten je Bild:* Neu ist `AreaCastReaches` für jeden ungelisteten Wurf je gefragtem Mitglied – über den Halt des
  HoT (`HotCarry`) für jedes Mitglied mit HoT, über den letzten Ausweg für das Ziel der Vollheilung –, dazu
  `HarmfulCasts.Of` für einen Wurf ohne Fläche und ein Nachschlagen je Mitglied in einer Tabelle der gehaltenen
  Freigaben. Kein LINQ, keine Anlage je Aufruf; die Spurzeile entsteht einmal je Mitglied, Aktion und Kampf.
- *Prüfmittel:* `check_emergency_heal_threat.py` verlangt, dass die Erkennung jeden Wurf auf dem Schirm liest
  (`CastingEnemies`, ohne Filter auf die Würfe der Abwehr), einen ungelisteten Flächenwurf, der das Mitglied erreicht,
  als ungemessen zählt, einen Wurf ohne Fläche nur bei gelernter Stärkung auslässt, die Freigabe bis nach der Landung
  hält und den Speicher des ungelisteten Wurfs je Frage leert.

### Gilt für jeden Heiler, nicht nur den Weißmagier

Sein Profil umfasst alle Kampfjobs (A180). Dieselbe Prüfung (`LastResortShortfall`, A1040; über
`CustomRotation.ChooseLastResort` mit der günstigeren Sofortheilung je Heiler, A1045) steht vor der teuersten
Einzelheilung jedes Heilers, jeweils hinter einer eigenen Einstellung, ab Werk an: Benediction (Weißmagier),
Excogitation als Heilung (Gelehrter, auch unter Recitation; der Auslöser von Recitation für Excogitation fragt dasselbe
– auch, ob Revitalisierung deckt –, sonst ginge Recitation für einen Tank ohne Gefahr raus und verfiele, A280),
Taurochole als Heilung (Weiser) und die **letzte** Ladung Essential Dignity (Astrologe). Bei Essential Dignity nur die
letzte: Die ersten Ladungen laden hintereinander nach, eine davon auszugeben lässt den Tank nicht ohne Antwort; die
letzte schon. Hält die Strategie „Prioritize Essential Dignity over single target GCD heals when available" die
GCD-Heilungen für Essential Dignity zurück, dann nur, solange es jetzt gehen kann: Wartet die letzte Ladung auf Gefahr,
bekommt das Ziel die kleineren Heilungen, die der Text der Gefahrenbindung verspricht (A403). Ebenso beim Weisen:
Druochole wartet auf Taurochole nur, solange Taurochole gehen kann, nicht, während es auf Gefahr wartet (A405). Die
Verteidigungspfade (Excogitation, Taurochole, Haima) bleiben unberührt — sie laufen nur, wenn eine Abwehr angefordert
ist, also bei Gefahr.

**Betroffene:** die vier Heiler des Forks (Option ab Werk an, ihr Text beschreibt die Regel); fremde Heilrotationen
rufen die Prüfung nicht. Der Halt des HoT („Ohne Gefahr trägt der HoT“) fragt dieselbe Erkennung und gibt einen
Überlassenen bei jedem Wurf frei, der ihn in seiner Reichweite erreicht, auch einem ungelisteten – die sichere Seite: ein
Heil-GCD mehr statt Schaden. Die Zielwahl der Heilung („Gefährdungsklassen statt einer Kette von Kurzschlüssen“) bleibt unberührt: Der Gefährdete wird nicht übergangen,
nur die teuerste Antwort auf ihn.

## Ein laufender HoT senkt die Heilschwellen

Ein laufender HoT senkt die Schwellen von `HealthSingleSpell` (65 %) zu `HealthSingleSpellHot` (55 %), linear nach
seiner Restzeit über pauschal 15 s (`StateUpdater.GetHealingOfTimeRatio`), aus jeder Quelle – ohne zu wissen, wie stark
er gegen den Strom ist. Die 15 s bleiben (A1402): Die Senkung von 65 auf 55 % setzt voraus, dass der HoT die zehn Punkte noch heilt.
Was er noch heilt, hängt an seiner Restzeit und der Größe seiner Ticks, nicht daran, wie lang er einmal war. Gemessen an
201.960 Ticks auf Spielern (27 Mitschnitte bis 22.12.2026) heilt einer im Median 5,9 % der maximalen LP, in den kleinsten
fünf Prozent höchstens 2,7 %; fünf Ticks, also 15 s, heilen auch dort rund 13 %. Ab 15 s Restzeit trägt damit fast jeder
HoT die volle Senkung, darunter fällt sie schneller, als seine Heilung abnimmt – der Fehler liegt auf der sicheren Seite,
eine Heilung zu früh. *Verworfen:* die Restzeit am eigenen Wirktext zu messen – ein Asylum (24 s) mit 15 s Rest senkte die
Schwelle weniger als ein frisches Medica II (15 s), obwohl beide gleich viele Ticks vor sich haben, und eine Regeneration
von 6 s senkte sie voll; die Restheilung aus gemessenen Ticks zu rechnen – die volle Senkung gälte im Median bis 6 s vor
dem Ende, also weniger Heilungen bei weniger Reserve, und im Modell der Heilregeln kosten niedrigere Schwellen Tote
(Konzept 18). Als HoT gilt
jeder Status, dessen eigener Wirktext „regenerating HP over time" sagt (`StatusHelper.IsAnyHealOverTime`, 84 Status im
Spielblatt vom 29.10.2026: Kerakeia aus Kerachole, Opposition aus Celestial Opposition, Aurora, Knight's Benediction,
Equilibrium, Wheel of Fortune und die Heiler-HoTs), die Listen `StatusHelper.AreaHots` und `SingleHots` bleiben
Rückfall; es zählt der am längsten laufende (A442). Die Einzelschwelle liest ihn auf dem Mitglied, die Flächenschwelle
das Mittel über die lebenden Mitglieder (`PartyHealingOfTimeRatio`): Eine Bodenregeneration, die der andere Heiler
abseits des Spielers legt, zählt, ein Regen auf dem Spieler allein nur für ihn (A442). Grund: Läse die Flächenschwelle
nur einen Listen-HoT auf dem Spieler, die Einzelschwelle nur einen Einzel-HoT der Liste, heilte RSR unter Kerachole,
Celestial Opposition oder Aurora, als liefe nichts. Der Spaltentext der Schwellen sagt „Targets with Heal-over-Time".

*Eine heilende Fläche am Boden erkennt RSR am Tick (A1521).* Asylum (Status 739 bis Stufe 77, dann 1911) und Sacred Soil
(1944, ab Stufe 78) legen den Status, dessen Text die Heilung nennt, nur auf den Wirkenden. Ein Mitglied in der Fläche
trägt einen anderen, der von Heilung nichts sagt (1912, 299), unter Asylum bis Stufe 77 gar keinen. Der Heil-Tick nennt
dagegen den Status der Fläche. Sie gilt auf einem Mitglied als HoT, solange ihr letzter Tick auf ihm höchstens
anderthalb Takte her ist und ein Mitglied ihren Status trägt; dessen Restzeit ist ihre. Der Wirkende zählt über seinen
Status, außer sie heilt zur selben Zeit andere und ihn nicht: Dann steht er außerhalb. Als heilende Fläche gilt jeder
Status, dessen Wirktext „is healing party members“ sagt (`StatusHelper.IsHealingArea`), keine Liste.
- *Gemessen* (27 Mitschnitte bis 22.12.2026): 48.115 Ticks solcher Flächen auf Spielern, im Median 4,2 bis 6,1 % der
  maximalen LP, also in der Größe der übrigen HoTs (5,9 %). Bei 23.096 davon, 48 %, trug das Mitglied keinen Status, den
  RSR sonst als HoT liest. Der erste Tick kommt im Median 1,3 bis 1,7 s nach dem Legen, jeder weitere nach 2,99 s (95 %
  bis 3,03 s), nach einem ausgelassenen Takt nach 6 s; anderthalb Takte liegen dazwischen. Den Wirkenden selbst trafen
  8 bis 13 % weniger Ticks, als die Dauer seines Status ergäbe.
- *Im Kampf:* Unter Asylum oder Sacred Soil fällt die nächste Heilung erst an der Schwelle für Mitglieder mit HoT, und ein
  Mitglied ohne Gefahr bleibt der Fläche überlassen, wie unter Kerachole. Der freie GCD geht in Schaden. *Preis:* Wer die
  Fläche verlässt, gilt noch bis zu anderthalb Takte als regenerierend; wer in ihr steht, zählt erst ab seinem ersten
  Tick, bis dahin kann eine Heilung zu früh fallen.
- *Verworfen:* 1912 und 299 in die Liste – 299 trägt ein Mitglied auch unter Stufe 78, wo Sacred Soil nicht heilt, unter
  Asylum bis Stufe 77 trägt es nichts, und beide bleiben nach dem Verlassen rund 5 s stehen. Jeden Heil-Tick mit eigenem
  Status zu zählen – so melden sich auch Kardia, Excogitation und Nascent Glint, die auf ein Ereignis heilen.
- *Falsifikation:* (1) Kein Defekt? Widerlegt an der Messung. (2) Option falsch? Sie wäre es, wenn die Fläche die zehn Punkte
  der Senkung in ihrer Restzeit nicht heilte; mit 4,2 bis 6,1 % je Tick heilt sie sie in zwei bis drei Ticks. (3) Ausgeliefert, und nichts ändert sich? Das träfe zu, wenn der Tick ohne
  Status käme; der Mitschnitt nennt ihn bei jedem, und RSR liest dasselbe Ereignis. Die Spur schreibt je Fläche, die zu
  heilen beginnt, eine Zeile „area heal“ mit Status und Restzeit – im ersten Durchlauf, in dem ein Mitglied den Status
  trägt, weil der erste Tick vor der Statusliste ankommt (39 von 44 Zeilen nannten sonst 0,0 s). Trägt ihn bis zum
  nächsten fälligen Tick keines, gehört die Fläche einer anderen Gruppe, und die Zeile sagt das.

## Ein Einzel-HoT wird nach seinem letzten Tick erneuert

**Sachstand** (A1583). Regen und Aspected Benefic auf einem Mitglied, das sie noch trägt, gehen auf dem letzten GCD, der
keinen Tick verliert: nach dem letzten Tick des laufenden und so, dass der neue vor
dem nächsten Tick steht (`DotPlanner.HealDue`). Mit gemessener Ankunft gibt es weder einen abgeschnittenen Tick noch
eine Lücke. Die Regel gilt für jede GCD-Heilung eines Ziels, deren Status ein HoT ist
(`DotPlanner.RenewsHealOnTicks`), auf jedem Pfad mit Statusprüfung: Heilflagge, Erhalt auf dem Tank im Pull (`TryPullUpkeepOnTank`), HoT gegen DoT.
- *Mechanik:* Alle Status-HoTs und -DoTs einer Figur ticken im selben festen Raster von 3 s; wann sie angelegt wurden,
  verschiebt es nicht. Gemessen an 31 Mitschnitten vom 02. bis 25.12.2026: 126.838 Abstände zwischen HoT-Ticks eines
  Spielers, 6.043 zwischen
  HoT und DoT, 41.647 zwischen DoT-Ticks eines Gegners, alle auf 0,2 s genau im Raster. Ein Tick einer Bodenfläche
  (Asylum, Salted Earth) folgt einer eigenen Uhr: 47 % liegen bei Spielern, 62 % bei Gegnern mehr als 0,5 s neben dem
  Raster. Die Tickuhr
  (`DotTickTracker`) liest deshalb nur die Ticks der Status (erster Parameter null), auch für die DoTs der Schadensrotation.
- *Warum immer ein GCD passt:* Zwischen dem letzten Tick des alten HoTs und dem ersten, der danach fehlte, liegen 3 s; ein GCD dauert höchstens 2,5 s.
- *Ankunft:* Der Status steht nicht mit der Aktion, sondern bei Regen 1,03 s danach (1.872 Einsätze, 5. bis 95.
  Perzentil 1,02 bis 1,03 s), bei Dia 1,29 s (5.412). RSR misst die Zeit je Aktion im Spiel (`DotPlanner.Arrival`); bis
  zur ersten Messung gilt der Vorgabewert von 0,6 s.
- *Status ohne Restzeit* (A1596): Zeigt der Client 0 s und hat RSR kein Ende gesehen, ist der Status endlos oder gerade
  erst da (Konzept 03, „Restzeit 0 eines Status: endlos oder gerade abgelaufen“). Ein HoT in diesem Zustand ist nicht
  fällig, wie ein DoT.
  Die Messung der Ankunft wartet, bis eine Restzeit dasteht: Ein endloser Status bekommt keine, seine Messung endet nach
  einem Tick ohne Ergebnis, und ein eben abgelaufener wird nicht für die Ankunft des neuen gehalten. In eine Zeitspanne
  umgerechnet, bricht der Wert für „endlos“ die Rechnung ab.
- *Bilanz* (Notizrechnung mit zufälliger Lage von GCD und Tick, je Erneuerung doppelte plus fehlende Ticks bei Regen):
  Vorlauf von zwei GCDs 0,83; Vorlauf null 0,77, weil der alte HoT vor der Ankunft des neuen endet; Tickplan mit fester
  Ankunft von 0,6 s 0,10;
  Tickplan mit gemessener Ankunft 0. Gemessen am Spiel mit dem Vorlauf von zwei GCDs: 361 von 588 Ablösungen einer laufenden Regen verloren einen Tick, 12 mehr als einen.
- *Im Kampf:* Der Tank im Pull trägt seinen HoT lückenlos, und jede Erneuerung fällt im Mittel rund zwei Sekunden
  später: über einen langen Pull entfällt etwa jeder neunte GCD für Regen und geht an den Schaden. Fällt das Mitglied
  vorher unter seine Schwelle, geht die Sofortheilung,
  wie bei jeder längeren Restzeit; ein neuer HoT brächte ihm bis zum nächsten Tick nichts, was der alte nicht auch tut.
- *Aspected Benefic* heilt neben dem HoT sofort (250, dazu 250 je Tick); die spätere Erneuerung kostet diese
  Sofortheilung nicht, sie verschiebt sie. Braucht das Mitglied sie jetzt, heilt Benefic II mit 800. In Bewegung geht
  Benefic II nicht (Wirkzeit); dort gilt der Tickplan nicht (A1652):
  Kann kein Zauber mit Wirkzeit beginnen, steht das Mitglied unter der Schwelle für Einzelheilzauber und ist es nicht
  seinem HoT überlassen, geht Aspected Benefic im nächsten GCD, auch über den laufenden HoT. Der Grund des Tickplans ist
  der GCD, den er dem Schaden spart; im Laufen hat der Astrologe
  keinen anderen Zauber für ihn, außer der fälligen Combust. *Ohne die Regel* wartet das Mitglied bis zum letzten Tick,
  im ungünstigen Fall rund 13 s, während jeder GCD leer bleibt. *Preis:* 400 MP je Einsatz und der Rest des alten HoTs,
  der in den neuen übergeht. Erkannt am Wirktext (sofortige
  Heilung neben dem HoT) und an fehlender Wirkzeit, nicht am Job: Regen heilt nicht sofort und bleibt beim Tickplan. Nur im Kampf; außerhalb füllt die Regeneration.
- *Ausgenommen: Flächen-HoTs* (Aspected Helios, Helios Conjunction, Medica II und III). Sie gehen nur auf die
  Flächenflagge, also bei Bedarf, und ihre Sofortheilung (250) samt HoT schlägt auch früh erneuert die Alternative: mit
  einem verlorenen Tick bringt Helios Conjunction
  950 Potenz je Mitglied für einen GCD, Helios und danach Helios Conjunction 1.525 für zwei. Beim Weißmagier hält zusätzlich die Zählung der Träger sie zurück (0 von 1.463 Einsätzen vor dem Ende).
- *Ausgenommen: die Vorbereitung im Countdown* (`UsePreRegen`): Dort soll die volle Laufzeit im Pull stehen, und der GCD kostet nichts.
- *Falsifikation.* Kein Defekt? Widerlegt: 588 Einsätze von Regen lösten einen laufenden HoT ab, 361 davon mit einem
  verlorenen Tick. Option falsch? Der Einwand, eine Sicherheitsreserve gehe verloren, trägt nicht, weil kein Tick fehlt;
  bricht eine Bewegung oder ein Zauber den vorgesehenen GCD, fehlt höchstens der eine Tick,
  den der Vorlauf von zwei GCDs in der Mehrzahl der Fälle verschenkt. Ausgeliefert, und nichts ändert sich? Dann liefe
  ein Pfad an der Prüfung vorbei; von den Aufrufern der beiden HoTs geht in den Rotationen des Forks nur der Countdown ohne Statusprüfung.
- *Fremde Rotationen* (Beiruta) übergehen die Statusprüfung (`BeirutaAccretion.TryUseOn`) und erneuern Regen und Aspected Benefic nach
  eigener Regel; diese hier gilt für sie nicht.
- *Der Regler* „GCDs left on the DoT or status when it is reapplied“ erscheint für diese Aktionen nicht, weil der Tick den Zeitpunkt bestimmt.
- *Messweg:* `DefenseTrace.log`, Zeile „heal over time renewed“ mit Restzeit des alten HoTs, den Ticks darin und der Ankunftszeit.

## Ohne Gefahr trägt der HoT

*Sein Vorschlag (Gedankenspiel, 10.12.2026, im Wortlaut):*
„normalerweise, wenn keine aggro auf spieler und kein anstehendes schadensevent, dann würden doch mehrere
aufeinanderfoldende hots (immer nach ablauf des vorhergehenden) ausreichen, um spieler zu heilen. sowie die
sebstheilung. erst bei aggro oder schadensevent müsste stärker geheilt werden, damit es überstanden werden kann.“
Eingeordnet als Vorschlag.

*Was gilt* (A1041; `HotCarry.CarriesOutOfDanger`, Option „Leave a member out of danger to his heal over time“, ab Werk
an): Im Kampf außerhalb von PvP ist ein Mitglied dem HoT überlassen, solange alles zutrifft:
- es trägt einen HoT, gleich aus welcher Quelle (`HealOverTimeLeft`, die Statusliste aus
  „Ein laufender HoT senkt die Heilschwellen“, A442);
- kein Gegner hat es im Ziel (`TargetedPartyMembers`), und kein Gegner hat es im letzten Servertick (3 s,
  `DotTickTracker.TickMs`) getroffen (Effekt-Handler) – seine Worte „erst bei aggro“; der Treffer erfasst auch einen
  Gegner, den die Zielliste auslässt (außer Sicht, unverwundbar, weiter als 48 Yalm);
- seine Gesundheit liegt nicht unter einem Stand des letzten Serverticks: Ein Treffer hebt das Überlassen im selben
  Bild auf, und ein DoT, den der HoT nicht ausgleicht, zeigt sich am ersten Tick;
- kein angekündigter Schaden bringt es nach gemessenem Anteil auf oder unter die Linie der kritischen Klasse – dieselbe
  Rechnung wie beim letzten Ausweg, bis zu dessen Reichweite (`DefaultGCDRemain` und eine GCD-Länge) plus eine weitere
  GCD-Länge: So landet nach der Freigabe zuerst eine kleinere Heilung, und der letzte Ausweg bleibt danach erreichbar.
  Mit nur seiner Reichweite bliebe bei der Freigabe allein die Vollheilung, gegen seine Vorgabe vom 10.12.2026
  („es ist in solchen fällen nicht das mittel erster wahl“); ungemessener Schaden und Marker gelten als Gefahr, im Schutzfenster nach
  einer Wiederbelebung zählt nur Schaden danach;
- es steht über der Untergrenze: kritische Linie plus der größte Schaden, den in diesem Gebiet ein Mitglied ohne Aggro
  binnen eines Serverticks nahm (Effekt-Handler, je Treffer als Anteil seiner maximalen LP, Treffer derselben drei
  Sekunden zusammengezählt). Was ein Mitglied ohne Aggro hier schon traf, kann es unangekündigt wieder treffen – ein
  Flächenzauber ohne Eintrag in der Liste, ein Treffer ohne Zauberleiste, BossModReborn ohne Modul. Ohne eine solche
  Messung im Gebiet gilt die Regel nicht. Die Untergrenze wächst über das ganze Gebiet und beginnt am Boss nicht neu (A1646): Vor dem ersten
  Treffer des Bosses auf ein Mitglied ohne Aggro steht keines seinetwegen tief, und danach zählt der größere der beiden Werte
  ohnehin. Was bleibt, ist ein Treffer größer als alles davor: In 29 Mitschnitten kam unter rund 22.300 Treffern ohne Wirkbalken auf Mitglieder ohne Aggro
  genau einer vor, der ein Mitglied, das er nicht auch von voller Gesundheit getötet hätte, von über der Untergrenze
  unter die kritische Linie brachte (Pharos Sirius, 57 auf 14 %); niemand starb daran;
- es trägt kein Verhängnis (`DoomNeedHealing`), das volle Gesundheit verlangt. Ein überlassenes Mitglied zählt für die
  Einzelflaggen nicht (`StateUpdater.ShouldHealSingle`), auch nicht in der Zählung der Einzelschwellen für die
  Flächenheilung (mehr als zwei Mitglieder); die Flächenschwelle verlangt mindestens ein Mitglied unter ihr, das nicht
  überlassen ist (`AnyBelowNotCarried`) – nach einem Raidwide mit Medica II auf allen geht kein zweites Medica, solange
  nichts ansteht. Die Heilzielwahl mit Bedarfsfilter (`FindHealTarget`, die Flächenheilung um den Wirkenden) überspringt
  es ebenso: Hebt der Tank mit Aggro die Flagge, geht die Heilung an ihn, nicht an das tiefere, überlassene Mitglied.
  Ausgenommen ist die Füllheilung („Die Füllheilung: heilen, wenn nichts anderes zu tun ist“): Ihr Text nennt eine
  Linie, sie kostet keinen Schadens-GCD, und ihre Überheilung fällt in eine Pause. Ausgenommen ist auch der Abbruch
  eines Heilzaubers („Einen Heilzauber abbrechen, den andere überflüssig gemacht haben“): Sein Text nennt die Schwelle,
  er liest sie ohne das Überlassen. Entschieden wird je Mitglied einmal im Bild. Die Heilschwellen der Jobs (Konzept 08,
  „Der Verbraucher: vorausberechnete Gesundheit statt zweiter Mechanismus“) und „Only heal yourself as a non-healer“
  fragen ihre eigenen Schwellen; das Überlassen erreicht sie über die Flaggen und die Zielwahl. Unter „Only heal
  yourself as a non-healer“ setzt die Selbstfrage die Einzelflaggen (`StateUpdater.ShouldHealSelf`); sie überlässt den
  Spieler seinem HoT wie jede andere Flagge ein Mitglied, sonst wirkte ein Rotmagier Vercure oder ein Tank seine
  Selbstheilung, während der HoT des Heilers ihn ohne Gefahr trägt. Betroffen sind alle
  Rotationen, die die Flaggen lesen, fremde und die der Nicht-Heiler eingeschlossen. Außerhalb des Kampfes gilt
  „Heilung außerhalb des Kampfes“. Fällt eine Bedingung, gelten die Schwellen (`HealthSingleSpell`, mit HoT
  `HealthSingleSpellHot`), und vor einem Treffer, der es gefährdet, die Heilung davor (Konzept 08,
  „Heilung vor dem angekündigten Treffer“). Der HoT selbst kommt, wenn es keinen trägt und unter der Schwelle steht –
  beim Weißmagier Regen ab `RegenHeal`, beim Astrologen Aspected Benefic –, danach trägt er, und nach seinem Ablauf
  kommt der nächste: die Kette seines Vorschlags. Gelehrter und Weiser haben keinen Einzel-HoT als GCD; bei ihnen gilt nur
  das Überlassen unter einem HoT aus anderer Quelle (ein Flächen-HoT, der zweite Heiler).
*Nicht in PvP:* Dort kommt der meiste Schaden ohne Zauberleiste (einzelne Aktionen wirken 1,5 bis 1,8 s), wen ein Spieler als Nächstes
angreift, kündigt nichts an, und „kein
anstehendes Schadensereignis“, die Voraussetzung seines Vorschlags, lässt sich nicht feststellen.

*Lernen im Spiel* (`code.md`, „Entscheidung zur Laufzeit“): Ein Mitglied bleibt nach dem Überlassen beobachtet, bis es
wieder über `HealthSingleSpell` steht, der Schwelle, unter der es ohne die Regel geheilt worden wäre. Stirbt es in dieser
Zeit oder fällt es in die kritische Klasse, nachdem seine Gesundheit gesunken ist, hat das Überlassen ihm den Puffer
genommen, den die Heilung gegeben hätte. Die Regel gilt dann im Gebiet nicht mehr; Zeile „heal over time left alone: …
fell …; off in this area“ in `DefenseTrace.log`. Am Kampfende verfallen offene Beobachtungen ungewertet; ein Fehlschlag
gilt bis zum Gebietswechsel, auch über einen Wipe hinaus – die sichere Richtung. Überlassen heißt dabei: Die Regel hielt
eine Heilung zurück – das Mitglied lag unter seiner Einzelschwelle oder unter der Einzelschwelle der Flächenzählung, oder
der Durchschnitt unterschritt die Flächenschwelle, und jedes Mitglied darunter war überlassen. Nur dann wird es
beobachtet und schreibt beim ersten Mal „heal over time left alone: …“ mit der Untergrenze und ob die Zeitleiste von
BossModReborn an ist. Die Zielwahl fragt die Regel ohne Zeile: Sie lenkt eine Heilung, die eine Flagge schon ausgelöst
hat, auf ein anderes Mitglied, zurückgehalten wird dort keine; schrieben auch Zielwahl
und Flächenzählung für Mitglieder über ihrer Schwelle die Zeile und begännen die Beobachtung, bestünde die Vorhersage
ohne eine zurückgehaltene Heilung.

*Im Kampf:* Ein Dungeon-Rudel; der größte Schaden auf ein Mitglied ohne Aggro war bis dahin ein Flächenangriff von 12 %,
die Untergrenze steht bei 27 %. Nach diesem Angriff stehen vier Mitglieder bei 48 %, Medica II läuft, kein Gegner
hat sie im Ziel, kein Zauber läuft. In den drei Sekunden nach dem Treffer gelten die Schwellen, und Cure II geht auf eines
oder zwei. Danach, ohne die Regel: Cure II auch auf die übrigen (unter `HealthSingleSpellHot`, 55 %). Mit ihr: Der
HoT füllt sie auf, und diese GCDs gehen in Schaden. Beginnt ein Gegner einen gemessenen Flächenzauber, der sie unter 15 %
brächte, heilt RSR vorher direkt; wendet sich ein Gegner einem zu oder trifft ihn, heilt RSR ihn an den Schwellen. Im
Raid, wo ein Raidwide von 45 % ein unangegriffenes Mitglied traf, steht die Untergrenze bei 60 %. Die Schwelle mit HoT
steigt mit sinkender HoT-Restzeit von 55 % (volle Restzeit über 15 s) gegen 65 %
(„Ein laufender HoT senkt die Heilschwellen“); die Regel ändert dort nur etwas für ein Mitglied zwischen 60 % und dieser
Schwelle, also bei auslaufendem HoT.

*Gegenthesen und SWOT.* Stärken: Heil-GCDs, die der HoT ohnehin erledigt, werden Schaden [Schätzung: je Heilfenster ohne
Gefahr bis zu zwei GCDs, wo der Schaden ohne Aggro klein ist und mehr Mitglieder unter der Schwelle stehen, als der
Heiler in den drei Sekunden nach dem Treffer erreicht – Dungeons, Trash, kleine Flächen]. Schwächen:
Unangekündigter Schaden trifft ein Mitglied, das ohne die Regel bei 55 bis 65 % aufgefüllt worden wäre, tiefer: Ein
Treffer bis zur Größe des größten im Gebiet gemessenen bringt es höchstens bis zur Linie der
kritischen Klasse, ein größerer darunter (Bedrohungen). Chancen: Mit jedem gemessenen Treffer
stimmt die Untergrenze genauer. Bedrohungen: Ein Schaden größer als alles im Gebiet Gemessene, etwa der erste
Raidwide einer neuen Phase ohne Zauberleiste; dagegen das Lernen nach dem ersten Fall je Gebiet. *Die Selbstheilung
anderer Spieler* trägt die Regel nicht: Das Verhalten anderer Spieler ist eine Annahme, nie ein tragender Grund; sie steht
im Verlauf, wenn sie kommt. Die eigene Figur heilt sich als Nicht-Heiler über ihre eigenen Wege.
*Kein Defekt:* Die Schwellen mit HoT (55 %) senken schon – aber nur um zehn Punkte, ohne nach Gefahr zu fragen; ein
Mitglied bei 48 % unter HoT ohne Gefahr bekäme Cure II. *Option falsch:* Ein HoT, der zu schwach ist, zeigt sich am Fall
binnen eines Ticks, und dann gilt die Regel nicht. *Ausgeliefert, und nichts ändert sich – warum?* Wo die Untergrenze über
der Schwelle mit HoT liegt (große Treffer ohne Aggro), wo jeder Heiler ohnehin nur HoTs legt, oder wo das Mitglied stets
angegriffen wird (Tank); die Zeile „heal over time left alone“ zeigt, wo sie greift. *Rückbau:* Option aus.

## Der sofort wirkende Heil-GCD, wenn keiner mit Wirkzeit geht

**Eine Schwelle, die einen sofort wirkenden Heil-GCD sperrt, weil ein stärkerer mit Wirkzeit dort mehr heilt, gilt nur,
solange der stärkere wirkbar ist** (A694, Ebene Heiler). Kann keiner der Heil-GCDs mit Wirkzeit gehen – praktisch in Bewegung; Reichweite (30 y) und die Kosten des schwächsten
(400 MP) teilt der sofort wirkende bei Weißmagier und Astrologe –, nimmt der sofort wirkende das Ziel auch unter seiner Schwelle: Ein
HoT heilt, der Schadens-GCD, der sonst kommt, nicht. Anlass: Ultima's Bane (Stufe 50, 10.11.2026, 20:24): Er selbst
stand im Lauf 7 s bei 5 bis 7 % HP, RSR wirkte dreimal Windra; Regena, die einzige Heilung ohne Wirkzeit auf dieser
Stufe (Afflatus Solace erst ab 52), sperrte `RegenHeal` (30 %), Vitra geht im Lauf nicht, Benediktion war seit 20:22:46
in der Abklingzeit. Je Job:
- *Weißmagier:* Regen unter `RegenHeal` nur, solange weder Cure II noch Cure wirkbar ist (gebaut), und unter Walking
  Dead: Dort heilt sich der Dunkelritter durch Angriffe selbst, und ein HoT ist die leichte Hilfe, die er braucht
  (Konzept 09). Der Optionstext nennt
  das.
- *Astrologe:* Aspected Benefic geht in Bewegung schon ohne Schwelle (`IsMoving ||` in `HealSingleGCD`).
- *Gelehrter, Weiser:* Eukrasian Diagnosis trägt keine solche Sperre. Der Gelehrte hat einen Heil-GCD ohne Wirkzeit nur
  unter Seraphism (Manifestation); sonst tragen in Bewegung seine Fähigkeiten, die Stufe bleibt für ihn leer.

Swiftcast für die Heilung mit Wirkzeit ist kein Ersatz; er bleibt für die Wiederbelebung (seine Vorgabe). *Preis:* Ist
Benediktion im selben GCD für dasselbe Ziel bereit, kommt Regen dazu und kostet einen Schadens-GCD; das Ziel steht unter
30 %, die Wahrscheinlichkeit, dass der GCD fehlt, ist hoch. *Gegenthesen:* (1) Regen heilt zu langsam. Es heilt mehr als
der Schadens-GCD, der sonst käme. (2) Er bleibt im nächsten Moment stehen, Cure II wäre gegangen. Die Entscheidung fällt
je GCD; im nächsten GCD ist Cure II wieder wirkbar und hat Vorrang. (3) Regen liegt schon auf dem Ziel. Dann lehnt
`RegenPvE.CanUse` ab. (4) *Ausgeliefert, und nichts ändert sich:* Hält die Bewegungssperre ihn auf einem sicheren Platz,
ist Cure II wirkbar und geht vor, wie gewollt; nur wer läuft oder außer Reichweite steht, bekommt Regen. Ab Stufe 52
geht Afflatus Solace vor beiden, solange eine Lilie da ist.
*Ausgeschlossen:* `RegenHeal` ab Werk senken – Regen nähme dann auch Ziele, für die Cure II geht und mehr heilt, und
unter der neuen Schwelle bliebe dieselbe Sperre im Lauf. Swiftcast für Cure II – gegen seine Vorgabe, Swiftcast für die
Wiederbelebung bereitzuhalten.

## Was Gefährdung heißt

**Aggro sagt nicht, ob jemand Schaden bekommt — nur, ob er *gerichteten* Schaden bekommt.** Eine
Flächenaktion trifft ohne Rücksicht darauf, und wer wenig Puffer hat, stirbt daran, ob er angegriffen
wurde oder nicht. Vier Größen also, und keine davon genügt allein:

| Größe | Beantwortet | Im Baum vorhanden |
|---|---|---|
| **Effektive Gesundheit, absolut** | Wie viele Punkte liegen zwischen ihm und dem Tod? | ja — `GetEffectiveHp` (Gesundheit plus Barriere); die Zielwahl liest sie vorausberechnet in Klasse 1 und, bei angekündigtem Flächenschaden, in Klasse 3 |
| **Aggro** | Bekommt er gerichteten Schaden — Auto-Angriffe, Tankbuster? | ja — `DataCenter.TargetedPartyMembers`, je Bild aus den Zielen der Gegner; die Zielwahl liest sie in Klasse 2 |
| **Angekündigter Flächenschaden** | Kommt Schaden, der ihn ohne Aggro trifft? | ja — die Zielwahl liest in Klasse 3 die unbewertete Erkennung `DataCenter.AreaHitAnnounced` (Konzept 13, „Die Heilzielwahl fragt deshalb die unbewertete Erkennung“). Die Vollheilung fragt je Mitglied den gemessenen Anteil (`DataCenter.LastResortDeficit`, „Der letzte Ausweg“) |
| **Eingehende Schadensrate** | Wie schnell schwindet der Puffer? | ja — Gesundheitsverlauf je Mitglied mit Selbstkorrektur (Konzept 08, „Antwort“); die Zielwahl liest sie über die vorausberechnete Gesundheit („Die Rate geht über die vorausberechnete Gesundheit ein“) |

Aus der ersten folgt der Puffer; Aggro, angekündigter Flächenschaden und Schadensrate sagen, wie schnell er schwindet;
aus allen vieren folgt die **Zeit bis zum Tod**.

**Der kleine Puffer ist damit für sich gefährlich.** Wer bei 10 % steht, braucht keine Aggro, um an
der nächsten Flächenaktion zu sterben; die Aggro entscheidet nur, ob er auch ohne Mechanik fällt. Ein
Maß, das erst bei Aggro anschlägt, verfehlt genau diesen Fall.

**Prozentsatz und absolute Punkte sind beide Surrogate, und jedes bricht in einer anderen Lage.** Der
Prozentsatz normiert stillschweigend auf die erwartete Schadensrate: Ein Tank hat den größeren
Lebenspool und nimmt auch den größeren Schaden, ein Schadensausteiler beides kleiner — deshalb
vergleicht der Prozentsatz bei **gerichtetem** Schaden ungefähr die richtige Größe. Bei
**ungerichtetem** Flächenschaden bricht er, denn der trifft alle mit derselben absoluten Zahl, und
dort zählen die Punkte. Die absoluten Punkte brechen genau umgekehrt: Sie halten den Tank bei 30 %
für sicherer als den Schadensausteiler bei 45 %, obwohl der Tank den Dauerschaden nimmt.

Das Maß ist also nicht zu **tauschen**, sondern von der Lage abhängig zu machen — und die Lage ist
lesbar, weil angekündigter Flächenschaden im Baum steht.

## Die Rangfolge der Zielwahl

**Die Zielwahl ordnet nach Gefährdung** (`ActionTargetInfo.GeneralHealTarget`, Stand 02.10.2026). Alle
Gesundheitswerte darin sind vorausberechnet (`GetForecast*`, hinter `HealAheadOfDamage`, ab Werk an):

| Rang | Bedingung | Ordnung |
|---|---|---|
| 1 | Gefährdungsklasse 1 (Klassentabelle in „Gefährdungsklassen statt einer Kette von Kurzschlüssen“): ungeschützt, effektive Gesundheit ≤ `HealthForDyingTanks` | absolute effektive Punkte; bei 0 Punkten die kürzere Restzeit (Konzept 08, „Der Verbraucher: vorausberechnete Gesundheit statt zweiter Mechanismus“); bei Gleichstand Heiler vor Tank vor Schadensausteiler |
| 2 | der Spieler selbst; mit `HealTargetByDanger` nicht vor einem beschossenen Mitglied der Klasse 2, das tiefer steht, solange kein Flächenschaden angekündigt ist (A1607) | ≤ `HealthSelfRatio` (0,40) |
| 3a | mit `HealTargetByDanger` (ab Werk an): Klassen 2 und 3 (`DangerClassTarget`) | siehe „Gefährdungsklassen statt einer Kette von Kurzschlüssen“ |
| 3b | ohne: Heiler ≤ `HealthHealerRatio` (0,40), dann Tank ≤ `HealthTankRatio` (0,45), dann niedrigster Prozentsatz | — |

Geschützte (Unverwundbare) stehen in jeder Stufe zuletzt; der Spieler selbst gewinnt Stufe 2 nur ungeschützt, sonst
steht er in der Rangfolge danach. Ein Gunbreaker unter Meteoritenfall (Superbolide) steht absichtlich tief (der Wirktext
nimmt ihm die Hälfte der maximalen LP) und nähme mit Aurora sonst sich selbst vor einem Mitglied, das am nächsten
Treffer stirbt. „Klasse 1 vor den Rollen-Kurzschlüssen“ und
„Die Schwellen 45/40 und die Rangfolge in Klasse 2“ begründen die Rangfolge an den Fällen, die sie entscheidet.

**Die Schwellen sind Zielwahlschwellen, keine Heilschwellen.** Ob überhaupt geheilt wird, entscheiden die
Heilschwellen `HealthSingleAbility` und `HealthSingleSpell` (`StateUpdater.ShouldHealSingle`); `FindHealTarget` bekommt bereits ein durch
`healRatio` gefiltertes Feld und beantwortet nur noch, **wen** die ohnehin fallende Heilung trifft.
Eine dieser Rollenschwellen zu heben erzeugt deshalb keine zusätzliche Heilung und keine
Überheilung — es verschiebt die Reihenfolge.

### Flächenheilungen um den Wirkenden messen den Bedarf an den Getroffenen

**Sachstand (A137):** Eine Flächenheilung, die um den Wirkenden herum wirkt — Reichweite 0, ein Wirkradius, kein
Bodenziel: Medica, Helios, Succor und die übrigen freundlichen Heilungen mit Reichweite 0 —, hat den Wirkenden als
Anker, und ihr Bedarf wird an den Mitgliedern **im Wirkradius** gemessen: mindestens `AoeCount` darin, die sie aufnehmen
können (verletzt, lebend, nicht heilungsunfähig, ohne ihren bereitgestellten Status), und bei eingeschalteter
Heilprüfung mindestens eines davon mit vorausberechneter Gesundheit unter der Heilschwelle der Aktion (`AutoHealRatio`).
Ein Mitglied, das für einen Todesauslöser zurückgehalten wird, wird mitgeheilt, wenn es im Radius steht, zählt aber nie
als Grund.

**Im Kampf:** Der Heiler steht voll und einige Yalm neben der Gruppe, ein Cleave hat die Nahkämpfer
getroffen, die Flächenheilflagge steht. Über den allgemeinen Pfad fiele die Heilung nicht, weil er ein
Heil**ziel** in Reichweite 0 sucht — also den Heiler selbst und wer ihn berührt — und dieses Ziel unter
der Heilschwelle verlangt. Über diesen Zweig fällt sie, sobald im Radius genug Verletzte stehen.

**Grenzen und Bedingungen:**
- Gilt nur, wenn das Spiel für die Aktion Reichweite 0 meldet (`ActionManager.GetActionRange`). Meldet es etwas anderes,
  greift der Zweig nicht, und es gilt der allgemeine Pfad. Lux Solaris ist eine Point-Blank-Fläche vom Wirkenden aus
  (Hinweis des Auftraggebers), läuft aber nicht durch diesen Zweig, sondern folgt ihrer eigenen Regel (Konzept 01,
  „Wann Lux Solaris zündet“).
- Gilt nur für die Zielart Heilung und nicht, wenn ein Aufrufer den Wirkenden ausdrücklich als Ziel
  nennt (`TargetType.Self`); dort gibt der allgemeine Pfad den Wirkenden ohne Bedarfsprüfung zurück.
  Andere freundliche Aktionen mit Reichweite 0 bleiben auf dem allgemeinen Pfad.
- Am Anker entfallen die Prüfungen, die der allgemeine Pfad am Heilziel stellte: `CanTarget`, `CanUseTo` (Abfrage beim
  Spiel), `MinHPFeature` der Aktion. Für keine freundliche Heilung mit Reichweite 0 ist ein `CanTarget` gesetzt (erhoben
  A137). `NoNewHostiles`, das im allgemeinen Pfad die Trefferzahl auch für freundliche Mitglieder ohne Ziel auf 0
  setzte, wirkt hier nicht. **Hinweis des Auftraggebers:** Heilungen erzeugen Feindschaft, wie Schaden auch — bestätigt
  im consolegameswiki, „Enmity" (02.10.2026: „healing effects used on allies generate enmity"); den Umfang nennt Akhmorning
  zur Feindschaft (Stand Shadowbringers, wörtlich gelesen am 26.12.2026): bei Heilzaubern die Hälfte der geheilten LP, bei
  Fähigkeiten drei Fünftel, geteilt durch die Zahl der kämpfenden Gegner; hat eine Aktion Schaden und Heilung, zählt nur
  der Schaden. Den Heilhass verteilt das Spiel auf die
  Gegner, die schon kämpfen; einen ruhenden Gegner zieht eine Heilung nicht (Akhmorning, Feindschaft, Shadowbringers;
  Konzept 03, „Flächen, die Gegner treffen, und Gegner, die noch nicht kämpfen“, A833). `NoNewHostiles` bleibt deshalb
  eine Regel für Angriffe, auch für den Schadensteil einer Heilung, die Gegner trifft (Assise, Makrokosmos, A826).
- Die AoE-Einstellung (Full/Cleave/Off) gilt nur Angriffen, seine Lesart (A147): Unter „Cleave" und „Off" gehen
  Gruppenheilungen und Gruppenminderungen wie unter „Full". Assise, Makrokosmos und
  Pneuma, die auch Gegner treffen, warten unter „Off“ nur, solange sie einen Gegner träfen, der noch nicht kämpft (Konzept 03,
  „Flächen, die Gegner treffen, und Gegner, die noch nicht kämpfen“, A1425).
- Ob überhaupt geheilt wird, entscheidet weiter die Flagge. Deren Streuungsbedingung hält die Flagge
  unten, wenn ein einzelner Spieler getroffen ist — für den teuren Flächenzauber eines Heilers richtig,
  kein Defekt (A117).

**Betroffene:** alle Heiler dieses Baums einschließlich der fremden Rotationen, die dieselben Aktionen über den Heilpfad
rufen; die Autoren abgeleiteter Rotationen, weil `CanUse` dieser Aktionen anders antwortet als im Original; die
Upstream-Pflege durch eine weitere Abweichung in `ActionTargetInfo.FindTarget`. Ein belegter Defekt, keine Verbesserung
auf Verdacht — deshalb ohne eigene Option. Die Nullvariante, der allgemeine Pfad, ließe die Heilung im Fall unter *Im
Kampf* ganz aus.

### Bodenflächen dort, wo die Gruppe steht

**Sachstand (A398):** Eine freundliche Fläche mit Bodenziel – Sacred Soil, Asylum, Earthly Star, Liturgy of the
Bell – geht nach den eigenen Wahlen des Spielers („Always place them on yourself", „Place them on the party tank when there is one")
an die übliche Stelle von Upstream: einen gespeicherten Punkt des Gebiets, in Prüfungen und Raids zu acht ohne
gespeicherten Punkt die Arenamitte (0/0 oder 100/100, der nähere), sonst den Boss, sonst einen Punkt beim
angegriffenen Mitglied, sonst den Spieler. Diese Stelle verlangte nur, dass irgendwer im Kreis steht. Mit „Place
them where they cover the most party members" (ab Werk an) wird sie mit der Stelle an jedem Mitglied in Reichweite
verglichen: Deckt eine davon mehr Mitglieder ab (bei Heilungen: mehr Verletzte), geht die Fläche dorthin; bei
Gleichstand bleibt die übliche Stelle, unter mehreren gleich guten die, um die die Getroffenen am dichtesten stehen.

**Jede Stelle hält vor dem Spiel (Upstream 7.5.8.11, 513ed3739, ausgewertet A971):** Die übliche Stelle und jede
Stelle an einem Mitglied werden auf die Reichweite weniger einen halben Yalm gekürzt, auf den Boden gelegt (ein Strahl
2,5 Yalm über bis 6 Yalm unter dem Punkt), und eine Stelle gilt nur, wenn dort Boden liegt (Konzept 03, *Fehlender Boden*), ihr Höhenunterschied zum Spieler die Reichweite
nicht übersteigt und der Spieler sie sieht (Strahl von Augenhöhe). „Place them on the party tank when there is one“ nimmt zuerst einen
Tank in Haltung, dann einen ohne, und nur, wenn die gekürzte Stelle ihn noch deckt. Lehnt der Server eine Bodenfläche
trotzdem ab (Konzept 03, „Was das Spiel hier ablehnt“), geht sie 5 s lang auf den Wirker. Im Kampf: Ohne diese Prüfung
könnte die Fläche auf einer Treppenstufe, hinter einer Säule oder genau an der Reichweitengrenze liegen; das Spiel lehnte
sie ab, und RSR versuchte dieselbe Stelle im nächsten Bild wieder, bis die Lage sich änderte. Mit ihr geht sie an eine
Stelle, die das Spiel annimmt, oder an den Wirker. Die Fork-Stelle an den Mitgliedern prüft dasselbe (A971); ein Mitglied,
dessen Stelle nicht hält, ist kein Kandidat. *Kosten:* zwei Strahlen je Kandidat, bei „Cover most“ mit acht Mitgliedern also bis zu 18 je
Prüfung einer Bodenfläche (die übliche Stelle und acht Mitgliederstellen), nur solange eine solche Aktion bereit ist und geprüft wird. *Preis:*
Die 5 s nach einer Ablehnung sind Upstreams feste Zahl; in dieser Zeit liegt die Fläche am Wirker, auch wenn die Gruppe
woanders steht. Danach steht die Aktion bei einer gewirkten Fläche ohnehin in ihrer Abklingzeit.

**In Bewegung** (A1564, A1655): Läufst du, legt RSR eine Bodenfläche nur, wo der Kampf bleibt: Ein Gegner mit Bossrang kämpft, oder die Gegner stehen seit einem GCD in der
Fläche (`DamageAreaSettled`, dieselbe Frage wie bei den Schadensflächen, Konzept 03). „Use them while moving“ steht ab Werk an; aus legt RSR im Laufen keine.
Nennt eine Option der Rotation die Bewegung selbst, geht ihr Aufruf in jedem Fall: Asylum für ein einzelnes Mitglied (ab Werk aus), Earthly Star als Angriff (ab Werk an),
Sacred Soil gegen einen Boss (ab Werk an). Die Option der Rotation nennt Aktion und Lage, der allgemeine Schalter nur die Gattung; der genauere Text gilt.
- *Im Kampf:* Im Bosskampf weicht der Heiler einer Fläche aus, während die Gruppe unter der Schwelle steht. Asylum, Glockenspiel oder Earthly Star gehen jetzt sofort dorthin,
  wo die Gruppe steht, statt erst, wenn er selbst steht. Läuft die Gruppe zum nächsten Rudel, bleiben sie liegen: Die Gegner halten keine Fläche, ein Boss ist nicht da.
- *Optionen:* (0) Schalter ab Werk aus: Jede Ausweichbewegung verschiebt die Fläche. (A) Schalter an ohne Prüfung: Asylum fiele beim Weiterlaufen und wäre für 90 s verloren.
  (B) Den Schalter streichen: Wer im Laufen nie eine Fläche will, verlöre die Wahl. (C) Gewählt: an, mit der Prüfung, ob der Kampf bleibt.
- *Preis:* Verlegt sich ein Bosskampf nach dem Wirken – ein Plattformwechsel –, liegt die Fläche hinter der Gruppe; das trifft ein stehender Heiler ebenso.
  Wer den Schalter schon gespeichert hat, behält seine Stellung.
- *Falsifikation:* (1) *Kein Defekt:* widerlegt am Code, `FindTargetArea` gab im Laufen ab Werk nichts zurück. (2) *Option falsch, weil die Fläche den Laufenden verfehlt:* Der Ort richtet sich
  nach der Gruppe („Place them where they cover the most party members“), nicht nach dem Wirkenden; der läuft nach dem Ausweichen zu ihr zurück. (3) *Ausgeliefert, und nichts ändert sich:* wo die
  Stellung aus gespeichert ist.

**Im Kampf:** Prüfung, Boss in der Mitte bei 100/100, die Gruppe sammelt sich am Südrand, 20 Yalm von der Mitte, für
einen Stack, dann kommt der Raidwide. Ohne die Option landet Sacred Soil (Wirkradius 15 Yalm laut Blatt) in der Mitte
und deckt Tank und Nahkämpfer, die Gruppe am Stack nimmt den Treffer ohne die 10 % Minderung. Mit ihr liegt sie am
Stack, wenn dort mehr stehen. Steht die Gruppe in der Mitte, ändert sich nichts.

**Warum hinter einer Option:** Gemessen wird, wo die Gruppe beim Wirken steht. Ob sie dort bleibt, misst keiner der
beiden Wege; die Arenamitte ist eine Annahme von Upstream über künftige Positionen, die Abdeckung eine Messung der
jetzigen. Dass die Fläche nie weniger Mitglieder deckt als die übliche Stelle, folgt aus dem Vergleich; ob das im Kampf
mehr nützt, wenn die Gruppe danach weiterläuft, ist nicht belegt. Ausgeschaltet gilt die übliche Stelle, die
Nullvariante.

**Grenzen:** Kandidaten sind die Standorte der Mitglieder (auf die Reichweite gekürzt), nicht jeder Punkt der Arena –
ein Punkt zwischen zwei Gruppen, der beide deckt, wird nicht gefunden. Earthly Star schadet beim Auslösen auch
Gegnern; an der Gruppe statt am Boss geht dieser Schaden verloren, wenn die Gruppe fern vom Boss steht – Sicherheit
vor Schaden.

**Betroffene:** alle Heiler mit Bodenflächen, fremde Rotationen eingeschlossen; Autoren abgeleiteter Rotationen,
weil die Zielwahl dieser Aktionen anders antwortet (CHANGELOG).

### Klasse 1 vor den Rollen-Kurzschlüssen

**Die Rollenabkürzungen kehren sofort zurück, sobald ihre Schwelle erfüllt ist, und sehen dabei
niemanden sonst an; deshalb steht Klasse 1 vor ihnen.** `healerTars[0]` unter `HealthHealerRatio` beendet die Suche, `tankTars[0]`
unter `HealthTankRatio` ebenso — der Prozentvergleich in Rang 3b wird gar nicht erreicht.

Ohne Klasse 1 davor würde **ein Schadensausteiler bei 10 % übergangen, sobald der Tank bei 44 % steht.** Das
ist genau der Fall, den die Vorgabe nennt — „auch ein Damagedealer ohne Aggro mit 10 % Leben kann bei einem AoE
sterben". Der Tank bei 44 % hinter
Minderungen und einem großen Lebenspool ist nicht gefährdeter als ein Schadensausteiler bei 10 %; er
ist nur früher in der Reihenfolge.

**Das ist der schwerere der beiden Fälle**, weil der Übergangene am nächsten Treffer stirbt: Wer
unter der Schwelle steht, an der der Baum selbst „dieser Spieler fällt gleich" sagt
(`HealthForDyingTanks`), gehört vor jeden Rollen-Kurzschluss. Die Rangfolge der Vorgabe — Heiler vor
Tank vor Schadensausteiler — gilt bei **gleicher** Gefährdung, und 10 % gegen 44 % ist keine gleiche
Gefährdung.

Dasselbe gilt für den Selbst-Kurzschluss: Ohne Klasse 1 davor würde ein Schadensausteiler bei 10 % übergangen, sobald
der Spieler selbst bei 39 % steht.

**Der Spieler selbst gegen Klasse 2** (A1607): Steht der Heiler unbeschossen bei 38 % und der Tank mit dem Boss bei 25 %,
geht die Heilung an den Tank. Er nimmt den nächsten Autoangriff, der Heiler nimmt keinen. Die Selbstheilung wartet
nur, wenn vier Bedingungen zusammenkommen: `HealTargetByDanger` ist an; der andere steht in Klasse 2, also unter seiner
Rollenschwelle und unter Beschuss; er steht strikt tiefer; und kein Flächenschaden ist angekündigt
(`AreaHitAnnounced`). Mit angekündigtem Flächenschaden trifft es auch den Heiler, und er hat weniger Punkte als ein Tank:
38 % von 110 000 LP sind 41 800, 25 % von 180 000 sind 45 000 (Zahlen als Rechenbeispiel). Bei gleichem Stand geht der
Spieler vor, denn stirbt der Heiler, heilt niemand. Greift ein Gegner den Heiler selbst an, steht er unter seiner Schwelle
wie jeder in Klasse 2, und der tiefere von beiden kommt zuerst. *Preis:* Der Heiler steht einen GCD länger unter 40 %, ohne
angekündigten Schaden. *Ausgeschlossen:* den Selbstvorrang nur unter Beschuss gelten zu lassen – dann ginge ein
unbeschossener Schadensausteiler bei 37 % vor den Heiler bei 38 %, und stirbt der Heiler, sterben beide.

### Die Schwellen 45/40 und die Rangfolge in Klasse 2

**Geltender Stand (A283):** Die Schwellen bleiben wirksam und unverändert – sie sagen, ab wann eine Rolle zuerst
kommt. Mit `HealTargetByDanger` kommt in Klasse 2 zum gewählten Kandidaten jedes beschossene Mitglied hinzu,
das gleich tief oder tiefer steht; dann entscheidet die niedrigste vorausberechnete Gesundheit, bei Gleichstand der
Heiler. Die Schwellen bleiben, was ihr Text sagt: hinreichende Bedingung, dass eine Rolle zuerst kommt, kein Verbot für
ein tieferes Mitglied der anderen Rolle. Ohne `HealTargetByDanger` entscheiden die Rollenschwellen allein, wie ihr Text
es sagt. Ausgeschlossen: eine gemeinsame Schwelle für beide Rollen (sie legte eine Einstellung des Nutzers still) und
eine neue Voreinstellung für den Heiler (globale Einstellungen bleiben in einer gespeicherten Konfiguration stehen, sie
erreichte ihn nicht).

Die Prüfreihenfolge stellt den Heiler vor den Tank, wie die Vorgabe es verlangt. Die Zahlen tun es
nicht: Der Tank löst bei ≤ 45 % aus, der Heiler erst bei ≤ 40 %. **Ohne `HealTargetByDanger` gewinnt deshalb im Band
zwischen 40 % und 45 % der Tank, obwohl der Heiler gleich tief oder tiefer steht.** Mit der Einstellung (ab Werk an)
gilt das nur noch für einen Heiler, den kein Gegner angreift – dort trägt die Vorgabe „Hält der Tank die Aggro, hat er
die Heilpriorität“; ein angegriffener Heiler im Band kommt in Klasse 2 hinzu und gewinnt bei Gleichstand.

Im Kampf, ohne `HealTargetByDanger`: Heiler und Tank stehen beide bei 44 %. Der Heiler-Zweig greift nicht
(44 > 40), der Tank-Zweig greift (44 ≤ 45) — die Heilung geht an den Tank. Der Heiler bekommt sie
erst, wenn er weitere vier Prozentpunkte verloren hat. Spielt der Auftraggeber selbst den Heiler,
trifft ihn derselbe Fall über `HealthSelfRatio`, das ebenfalls auf 0,40 steht: Er wird bei 44 %
zugunsten eines gleich stehenden Tanks übergangen.

**Die Verzerrung wirkt in dieselbe Richtung wie der Prozentvergleich.** Der Tank hat den größeren
Lebenspool, 45 % davon sind mehr Punkte als 40 % eines Heilerpools — die niedrigere Schwelle trifft
also ausgerechnet den, der pro Prozentpunkt weniger Puffer hat. Beide Effekte addieren sich statt
sich auszugleichen.

**Was für die Umkehr spricht, und wie weit es trägt:** Die höhere Tankschwelle bildet keine Priorität
ab, sondern die fehlende Schadensrate. Der Tank hält die Aggro, nimmt Auto-Angriffe und Tankbuster
und fällt deshalb schneller; ein Heiler bei 44 % steht im Regelfall still, ein Tank bei 44 % steht in
fünf Sekunden bei 20 %. Als Näherung der Rate ist die Differenz sinnvoll — und für den Regelfall, den
die Vorgabe mit „hält der Tank die Aggro, hat er die Heilpriorität" selbst nennt, ist sie richtig.

**Sie trägt nur nicht in dem Fall, für den die Vorgabe gemacht ist.** Das Surrogat ist rollenfest,
nicht lagefest: Es fragt, welche Rolle jemand hat, nicht, wer gerade Schaden bekommt. Hält der Heiler
die Aggro — der zweite Fall der Vorgabe —, dreht sich die Rate um, die Schwellen bleiben stehen. Ohne
`HealTargetByDanger` nimmt der Heiler dann den gerichteten Schaden, ohne Tankminderungen, ohne Tankpool, und wird
gleichwohl fünf Prozentpunkte später versorgt als der Tank, der in diesem Moment gar nichts abbekommt. Dasselbe
gilt für den Wall-to-Wall-Pull vor dem Einsammeln und für jeden ungerichteten Flächenschaden, der
beide gleich trifft.

**Warum der Zusatz in Klasse 2:** Mit `HealTargetByDanger` stünde die Umkehr nur noch, wenn Heiler und Tank beide
unter Beschuss stehen und beide im Band liegen — und genau dort trägt die Begründung der Differenz nicht, denn
Klasse 2 verlangt den Beschuss für beide.

**Damit ist das keine falsche Zahl, sondern eine fehlende Bedingung.** Die Schwellendifferenz vertritt eine Rate;
die Zielwahl liest die Rate je Mitglied über die vorausberechnete Gesundheit (A91, „Die Rate geht über die
vorausberechnete Gesundheit ein“). Als feste Zahl ist die Differenz in der einen Lage richtig und in der anderen
falsch.

**Kein Fork-Defekt:** `HealthTankRatio` 0,45, `HealthHealerRatio` 0,40 und `HealthSelfRatio` 0,40
stehen im Fork auf denselben Werten wie in `upstream/main`. Es sind die **Voreinstellungen im Code**;
welche Werte in der Konfiguration des Auftraggebers stehen, ist von hier aus nicht messbar.

## Gefährdungsklassen statt einer Kette von Kurzschlüssen

**Keines der Einzelmaße trägt allein, und der Grund ist derselbe bei allen: Jedes ist ein Surrogat,
und jedes bricht in einer anderen Lage.** Die Lösung ist deshalb nicht, eines davon zu wählen,
sondern jedes dort einzusetzen, wo es das Richtige misst.

| Maß | Sein Vorteil | Wo es bricht |
|---|---|---|
| Prozentsatz | normiert stillschweigend auf die erwartete Rate — wer mehr Pool hat, nimmt auch mehr Schaden | bei ungerichtetem Flächenschaden, der alle Nicht-Tanks ungefähr mit derselben absoluten Zahl trifft (Tanks um 20 % weniger, Tank Mastery); dazu zwei Verzerrungen, beide über Leben: Ein Tank bei 50 % hinter einer Barriere über 25 % seiner maximalen Gesundheit steht effektiv bei 75 %, und 60 % eines kleinen Lebenspools sind weniger Punkte als 50 % eines großen – derselbe Treffer tötet den mit den wenigeren Punkten |
| absolute effektive Punkte | genau dort richtig: sie sagen, wer den nächsten Einschlag nicht überlebt | hält den Tank bei 30 % für sicherer als den Schadensausteiler bei 45 %, obwohl der Tank den Dauerschaden nimmt |
| Rollenvorrang | bildet die Ersetzbarkeit ab, die die Vorgabe verlangt | überholt als Kurzschluss den, der tatsächlich stirbt |
| Rollenschwellen 45/40 | vertreten die fehlende Schadensrate | rollenfest statt lagefest: falsch, sobald der Heiler die Aggro hält |
| Aggro | misst, wer gerichteten Schaden bekommt, statt es aus der Rolle zu schließen | sagt nichts über Flächenschaden |

**Die Zielwahl ordnet die Kandidaten in drei Gefährdungsklassen. Innerhalb einer Klasse entscheidet
das Maß, das für diese Lage das richtige ist; bei Gleichstand die Rolle.**

| Klasse | Wer hineinfällt | Ordnung darin | Warum dieses Maß |
|---|---|---|---|
| **1 — kritisch** | effektive Gesundheit ≤ `HealthForDyingTanks` (Vorgabe 0,15) | niedrigste **absolute** effektive Punkte zuerst | Wer hier steht, stirbt am nächsten Treffer, und ein Treffer ist eine absolute Zahl. Der Eintritt misst dagegen den Anteil (die Linie ist eine Einstellung in Prozent): Ein Tank bei 15 % steht vor einem Magier knapp darüber, der weniger Punkte haben kann |
| **2 — Rollenvorrang, bedingt** | unter Beschuss: Tank ≤ `HealthTankRatio`, jede andere Rolle ≤ `HealthHealerRatio`; ist einer davon gewählt, dazu jeder Beschossene, der gleich tief oder tiefer steht (A283, „Die Schwellen 45/40 und die Rangfolge in Klasse 2“) | niedrigste vorausberechnete Gesundheit (Anteil) zuerst, bei Gleichstand Heiler vor Tank vor Schadensausteiler | Hier ist die Rate rollenproportional, und genau dafür ist der Prozentsatz das brauchbare Surrogat |
| **3 — übrige** | alle anderen | absolute Punkte, solange ein Flächenschaden angekündigt ist (`AreaHitAnnounced`, gleich wie groß); sonst Prozentsatz | Ein Raidwide trifft alle Nicht-Tanks ungefähr mit derselben Zahl, Tanks um 20 % weniger (Tank Mastery, xivapi Trait 317); nach Punkten zu ordnen stellt den Tank dort eher zurück, was er verträgt. Ohne ihn gilt wieder die Rollenproportionalität. Ohne Größenschwelle, weil gemessene Anteile nur nach unten irren: Ein unterschätzter Treffer ließe gerade im gefährlichen Fall nach Prozent ordnen; bei einem bekannt kleinen kostet die Punkte-Ordnung höchstens die Reihenfolge zweier Verletzter, die der Treffer beide nicht gefährdet |

**Über allen Klassen steht die Unterscheidung geschützt/ungeschützt:** Wer eine Unverwundbarkeit trägt, wird nach hinten
gestellt, nicht ausgeschlossen. Ohne diesen äußersten Schlüssel kehrt sich Klasse 1 gegen sich selbst — ein Krieger
unter Holmgang kann auf 1 LP stehen (Wirktext 43: „preventing most attacks from reducing your HP to less than 1“),
ebenso, mit der Einstellung `WithholdHealingForLivingDead` an, ein Dunkelritter unter Walking Dead; beide hätten die wenigsten absoluten Punkte von allen und stünden vor jedem
echten Notfall. Meteoritenfall (Superbolide) der Revolverklinge senkt die LP um die Hälfte der maximalen (englischer
Wirktext 16152; der deutsche sagt „auf 50 %“). Die Klassenordnung wirkt innerhalb der Ungeschützten. Living Dead zählt
dabei nicht als Unverwundbarkeit, solange die Einstellung `WithholdHealingForLivingDead` aus ist (ab Werk aus, weil RSR
Living Dead auch als Notrettung zündet; `ObjectHelper.IsUnprotectedForHealing`, Konzept 09,
„Die Living-Dead-Rückhaltung“): Unter Walking Dead stirbt der Dunkelritter, wenn ihm nicht sein volles LP-Maximum
zurückgeheilt wird (Wirktext 3638); sein Fall auf 0 ist kein verschonter Treffer. Ist die Einstellung an, gilt er als
geschützt und steht zuletzt.

**Die Gesundheitsschranke in Klasse 2 ist nicht schmückendes Beiwerk, sondern trägt die Klasse.**
Ohne sie stünde der Tank, der die Aggro hält, dauerhaft in Klasse 2, denn er ist fast immer unter Beschuss — und ein
Tank bei 65 % stünde vor einem Schadensausteiler bei 30 % in Klasse 3. Das Kandidatenfeld fängt das nicht
ab: `healRatio` filtert ab Werk bei 0,80 (`ActionConfig.AutoHealRatio`), beide sind darin. Die beiden Rollenschwellen behalten damit genau
ihre Bedeutung und bekommen zusätzlich die Bedingung, die ihnen fehlte.

**Gleichstandsregel in jeder Klasse: Heiler vor Tank vor Schadensausteiler** — die Triage der
Vorgabe, und nur dort, wo sie hingehört, nämlich bei gleicher Gefährdung.

**Was die Klassenordnung von jedem Maß nimmt und was sie ablegt:**

- Der Rollenvorrang bleibt erhalten, **überholt aber niemanden in Klasse 1**: Er wirkt hinter ihr
  („Klasse 1 vor den Rollen-Kurzschlüssen“). Klasse 2 steht vor Klasse 3, mit einer Ausnahme („Klasse 2 gegen ein tieferes
  Mitglied der Klasse 3“ unten).
- Der Prozentsatz behält die Lage, in der er richtig ist, und verliert die, in der er blind ist.
- Die absoluten Punkte bekommen genau die zwei Lagen, für die sie gebaut sind, und keine weitere.
- Die Aggro tritt **neben** die Rollenschwellen, statt sie zu ersetzen: Die Schwelle sagt weiterhin
  „tief genug", die Aggro „und er bekommt tatsächlich Schaden". Damit ist die Umkehr der Schwellen
  entschärft — hält der Heiler die Aggro und der Tank nicht, steht der Heiler in Klasse 2 und der
  Tank in Klasse 3, obwohl die Zahlen unverändert sind.
- Auch der Selbst-Kurzschluss rückt hinter Klasse 1 und hinter ein tieferes Mitglied der Klasse 2 („Klasse 1 vor den
  Rollen-Kurzschlüssen“).
- **Kein Maß wird gewichtet und keine Zahl erfunden.** Die Klassen sind Ja/Nein-Fragen an
  vorhandene Größen; innerhalb einer Klasse wird verglichen, nicht verrechnet. Das ist der
  Unterschied zu einer gemeinsamen Gefährdungszahl, die einen Nenner bräuchte, den es nur für gemessene Treffer gibt:
  BossModReborn nennt Art und Zeitpunkt des nächsten Einschlags (`BMRNextDamageType`,
  `BMRNextDamageIn`), **nicht seine Höhe**; die Höhe kennt RSR nur aus eigener Messung, die nach unten irrt. Für einen
  Treffer, der alle gleich trifft, ordnet „Punkte nach dem Treffer“ wie „Punkte“; eine gemeinsame Zahl brächte dort
  nichts und wäre ohne Messung erfunden.

**Die Schwellendifferenz 45/40 in Klasse 2:** siehe „Die Schwellen 45/40 und die Rangfolge in Klasse 2“ (A283).

**Klassen 2 und 3 stehen hinter `HealTargetByDanger`** („Choose the heal target by danger", A183), ab Werk an (seine
Vorgabe vom 29.09.2026: Voreinstellung ist der Wert, der im Spielgeschehen sinnvoller ist; hier verhindert die
Einordnung nach Gefahr, dass ein tieferes Mitglied hinter einem Rollen-Kurzschluss stirbt), in
`ActionTargetInfo.DangerClassTarget`. „Unter Beschuss" liest `DataCenter.TargetedPartyMembers` (je Bild aus den Zielen
der Gegner). Klasse 1 steht davor, ebenso der Selbst-Kurzschluss, außer gegen ein tieferes Mitglied der Klasse 2; die Geschützten bleiben zuletzt. Klasse 3 reiht nur
Verletzte: Nach Punkten gereiht gewann sonst ein Unverletzter mit kleinem Pool, und niemand wurde geheilt (A210).

**Die Aggro.** `DataCenter.TargetedPartyMembers` wird in `TargetUpdater.UpdateLists` einmal je Bild aus den
`TargetObjectId` der Gegner gefüllt, dazu aus dem Ziel ihres laufenden Wirkens (`CastTargetObjectId`). Es zählt jeder
lebende Gegner innerhalb von 48 y (`DataCenter.LivingEnemies`), auch einer, den RSR nicht angreift (A1826): ein unverwundbarer, einer mit Stacheln,
einer, den eine Tötungsregel zurückhält, und im PvE einer außer Sicht des Spielers. Ob RSR ihn angreifen darf,
sagt nichts darüber, ob er zuschlägt: In 43 ACT-Mitschnitten trafen Gegner unter einem Status der Unverwundbarkeit Spieler mit
12 Autoangriffen und 56 Aktionen (Ifrit, Schildritter, Irminsul, Sahagin-Ebenbild). Ohne sie galt ein Tank bei 10 %, den ein
unverwundbarer Boss schlägt, als unbeschossen, und Benediction wartete auf einen Treffer mit bekannter Größe. Es zählt nicht,
wer in einem Tiefen Gewölbe schläft, solange er nicht bekämpft wird, und in PvP nur, wer den Spieler sehen kann: Dort trifft
keiner durch eine Wand. „Greift ihn jemand an?“ beantworten `AnyEnemyAttacks` und `EnemiesOn`; die Kardia, die Abwehr des zweiten
Tanks und Living Dead lesen dieselbe Liste. Dasselbe gilt für jede Frage nach dem, was auf die Gruppe zukommt (A1846): die Abwehr ohne
Heiler und im Pull (Konzept 08, „Ohne Heiler: den eigenen Tod hinauszögern“), die Zählung der Angreifer eines Mitglieds (`EnemiesAttacking`), ob ein Boss im
Kampf ist (`BossInFight`), die Abwehr eines Wirkens, das ein Gegner auf sein eigenes Ziel richtet, und die Minderung auf den Gegnern
(`GetCurrentMitigationPercent`). Die Liste der angreifbaren Gegner (`AllHostileTargets`) lesen nur Zielwahl, Trefferzählung eigener
Angriffe und was vom eigenen Schaden abhängt. Gelesen wird die Aggro von `DangerClassTarget` (Klasse 2 der Zielwahl) und von der Wahl
des **Mittels**: Ein angegriffenes Mitglied hat für die Vollheilung ungemessene Autoangriffe vor sich
(„Der letzte Ausweg“), und es wird nicht dem HoT überlassen („Ohne Gefahr trägt der HoT“).
Ebenso liest der Schutz durch einen Begleiter im Crucible (Blenden, Elementschutz) die Angreifer aus dieser Liste (A1871).

**Klasse 2 gegen ein tieferes Mitglied der Klasse 3** (A1648). Der Tank steht unter Beschuss bei 44 %, ein Schadensausteiler unbeschossen bei 20 %.
- *Kein Flächenschaden angekündigt:* Der Tank kommt zuerst. Gemessen (29 Mitschnitte, Tod ein bis fünf Sekunden nach dem Treffer, der das Mitglied in das Band
  brachte): beschossener Tank bei 30 bis 45 % 2 von 173 (1,2 %), unbeschossener Schadensausteiler bei 15 bis 30 % an einem Treffer ohne Wirkbalken 8 von 677 (1,2 %). Die Gefahr ist gleich, und
  dann gilt die Vorgabe: Hält der Tank die Aggro, hat er die Heilpriorität.
- *Flächenschaden angekündigt:* Der Schadensausteiler kommt zuerst, wenn er tiefer steht und weniger effektive Punkte hat. An angekündigten Treffern starben von denselben
  677 weitere 17 (2,5 %), von den 173 Tanks keiner. Beide Bedingungen zusammen, weil der Tank zusätzlich die Autoangriffe nimmt: Steht er bei 44 % und der
  Schadensausteiler bei 45 %, bleibt der Tank vorn, obwohl er mehr Punkte hat. Dieselbe Abwägung wie beim Spieler selbst gegen Klasse 2 (A1607).
- *Beschossen ohne Tank- oder Heilerrolle:* Ein Schadensausteiler mit der Aggro steht in Klasse 2, mit der Schwelle des Heilers, weil er wie dieser keine Tankminderung hat. Gemessen starben
  beschossene Schadensausteiler bei 15 bis 30 % in 3 von 24 Fällen, beschossene Tanks in 4 von 43. Das zählt in Gruppen
  ohne Tank (Schatzkarten zu dritt, offenes Gebiet) und wenn der Tank gefallen ist.
- *Verworfen:* die Punkte-Ordnung immer über beide Klassen legen – ohne angekündigten Schaden bekäme ein
  Schadensausteiler bei 44 % jede Heilung vor dem Tank bei 40 %, der die Treffer nimmt. *Preis:* Unter angekündigtem
  Schaden
  wartet der Tank einen GCD länger auf seine Heilung; fällt er dabei in die kritische Klasse, geht er vor.

**Kosten der Erhebung, gemessen am Ort:** Die Aggro braucht keinen Vergleich je Mitglied. In
`TargetUpdater.UpdateLists`, wo die Gegnerlisten ohnehin einmal je Bild aufgebaut werden, sammelt
ein Durchlauf über die Gegner deren `TargetObjectId` in ein Set — danach ist „wird angegriffen" eine
Nachschlageoperation. Der Aufwand wächst mit der Zahl der Gegner, nicht mit ihrem Produkt.

**Falsifikation.** *Kein Defekt:* Ohne Klasse 1 überginge der Tank-Kurzschluss bei 44 % einen Schadensausteiler bei 10
%, und ohne Klasse 2 mit Beschuss nähme der Tank im Band 40–45 % die Heilung vor einem gleich tiefen Heiler, der die
Aggro hält („Die Schwellen 45/40 und die Rangfolge in Klasse 2“). *Option falsch:* Die absolute Ordnung in Klasse 1
stellt einen Tank mit viel Punkten hinter einen Magier mit wenigen, auch wenn der Tank schneller fällt – die Rate geht
aber über die vorausberechnete Gesundheit ein, und ein schnell fallender Tank steht dort mit weniger Punkten.
*Ausgeliefert, und nichts ändert sich – warum?* Die Zielwahl ordnet nur, was eine Heilflagge schon ausgelöst hat
(„Die Rangfolge der Zielwahl“, Zielwahl- und Heilschwellen); eine Zielüberschreibung umgeht sie ganz
(„Die Zielüberschreibung hebt die ganze Rangfolge auf“). *Tragende Annahme:* Die Vorausschau korrigiert sich selbst
(`ScoreTtkForecast`); die Zielwahl schreibt keine Spurzeile, ihr Prüfgrad ist statisch („Grenzen des Nachweises“).

### Geschützte zuletzt: das Vorzeichen der Schutzprüfung

`CanBeHealed()` (bis Upstream 7.5.7.1 `NoNeedHealingInvuln()`) liefert `true`, wenn *kein* schützender Status liegt, der
länger als zwei GCDs anhält. Der Rückgabewert heißt also: Heilung ist zuzulassen. Der frühere Name sagte das Gegenteil, und aus ihm
entstand eine Defektklasse.

**Trägt jemand zwei Schutzstatus, zählt der längste** (`StatusHelper.AnyOutlasts`, A1695). Jeder der Status schützt für sich; einer, der die ganze
Spanne hält, genügt. Die allgemeine Statusabfrage (`StatusTime`, `WillStatusEnd`) nennt dagegen die *kürzeste* Restzeit, weil sie für Stärkungen
gebaut ist, die alle erneuert werden müssen. *Im Kampf:* Der Paladin steht noch 9 s unter Heiliger Boden, ein Mitspieler hat ihm dazu einen
kurzen Schutz gegeben, der in 2 s endet. Mit der kürzesten Restzeit gälte er als ungeschützt, zöge die Heil-GCDs auf sich und bekäme
gegen den Tankbuster noch eine Abwehr, die an der Unverwundbarkeit verfällt. Dieselbe Frage stellen `InvulnerableThrough` und
`ImperviousThrough` (Limit Break des Tanks, Tankwechsel, Halt der Abwehr); `TankbusterForecast` liest ebenso den längsten.
Living Dead zählt dabei nicht mit, solange keine Heilung dafür zurückgehalten wird: Hat der Dunkelritter
daneben noch 3 s Schutz von einem Phantom-Orakel, zählen nur diese 3 s, sonst fehlte ihm die Heilung vor dem Treffer, der ihn umwandelt.
*Gegenthese:* Die kürzeste irre auf die sichere Seite. Sie irrt nur, indem sie eine Abwehr und Heil-GCDs an jemanden gibt, den nichts
trifft; sie fehlen dann dem Nächsten.

`GeneralHealTarget` ordnet die Kandidaten nach `IsUnprotectedForHealing()`: Ungeschützte vor Geschützten. Geschützte
sind **nachrangig, nicht ausgeschlossen**; `HallowedGround`, `HallowedGround_1302` und `UndeadRebirth` stehen in der
Schutzliste und ändern nur die *Reihenfolge*, nicht das *Ob*. Reihenfolge statt Ausschluss und das Vorzeichen gehören
zusammen:
- Mit der negierten Lesart sammelte die Zielwahl genau die Mitglieder mit aktivem Schutz, blieb im Regelfall leer und
  fiel auf den Träger der Tank-Haltung zurück: Sie wählte regelmäßig den Tank statt des am schwersten Verletzten
  (Defekt, behoben A27, `f1e8844a`).
- Mit dem richtigen Vorzeichen, aber als Ausschluss, fielen die Geschützten heraus; nur der geschützte Tank bräuchte
  Heilung, und niemand heilte ihn.
- Die Excogitation-Zielwahl von `SCH_Reborn` liest `CanBeHealed()` ebenso ohne Negation; negiert ginge Excogitation nur
  auf gerade Unverwundbare.

Living Dead zählt dabei nur mit `WithholdHealingForLivingDead` an als Schutz (Absatz
„Über allen Klassen steht die Unterscheidung geschützt/ungeschützt“ oben; Konzept 09, „Die Living-Dead-Rückhaltung“).

**Die Heilschwelle unter einem Schutz.** Im `StateUpdater` senkt ein Schutzstatus die Heilschwelle auf
`HealthProtectedRatio`; er unterdrückt das Heilflag nicht, weil der Dispatcher ohne Flag `HealSingleGCD` gar nicht
aufruft und die Herabstufung dann nie wirkte. `HpRecoveryDown` und `Mounted` stehen nicht in dieser Senkung: `Mounted`
nullifiziert Heilung und gehört in einen Ausschluss, nicht in eine Herabstufung; `HpRecoveryDown` mindert Heilung nur
und ist damit ein Grund, **härter** zu heilen.

**Kein Schalter:** Die Richtigstellung ist eine belegte Defektbehebung; ein Schalter konservierte den fehlerhaften
Zustand. **Prüfmittel:** `.github/scripts/audit/scan8.py` meldet Prädikate mit negierendem Namen, die im Baum mit beiden
Polaritäten gelesen werden, `check_invuln_polarity.py` jede negierte Lesart von `CanBeHealed` (und dem alten Namen) ohne
Grund.

**Folgen für Dritte:** `NoNeedHealingStatus` behält seine Signatur, ändert aber seinen Inhalt — eine Verhaltensänderung
ohne Compilerfehler für jede abgeleitete Rotation, die die Liste liest; im `CHANGELOG` vermerkt. Der Eingriff liegt in
`ActionTargetInfo`, `StatusHelper` und `StateUpdater`, alle mit regelmäßiger Upstream-Aktivität.

### Die Rate geht über die vorausberechnete Gesundheit ein

Die Rate ist kein **zusätzliches** Ordnungsmerkmal innerhalb von Klasse 2; die **gelesene Gesundheit selbst**
ist vorausberechnet (A93). Jede der vier Entscheidungen dieser Methode — die Kandidatenordnung, die Schwelle
der kritischen Klasse, ihre Ordnung nach absoluten Punkten und der Selbstkurzschluss — liest
`ObjectHelper.GetForecast*` statt der aktuellen Größe.

**Was sie im Kampf ändert:** Wer schnell fällt, steht in der Klassenordnung schon dort, wo er beim Landen der Heilung
stünde, auch in Klasse 1, und damit vor den Rollen-Kurzschlüssen. Warum die Größe ersetzt statt ergänzt wird, Vorlauf,
Voreinstellung (`HealAheadOfDamage`), Selbstkorrektur und die Rechnung mit Grenzfällen: Konzept 08,
„Der Verbraucher: vorausberechnete Gesundheit statt zweiter Mechanismus“.

Aufgezeichnet wird die Gruppe jede Sekunde, solange gekämpft wird oder Gegner in der Liste stehen – auch in einer Phase
ohne anvisierbaren Gegner, etwa wenn der Boss für einen Übergang verschwindet und Schaden weiterläuft. Hinge die
Aufzeichnung an Gegnern in der Liste, risse sie in solchen Phasen ab, nach 3 s gälte jede Vorhersage als veraltet, und
die vorausschauende Heilung sähe niemanden fallen, bis wieder ein Gegner anvisierbar ist (A727).

**Die schwächere Alternative ist verworfen:** `DataCenter.DPSTaken` misst die Gruppe als Ganzes und sagt nicht, wen der
Strom trifft (Konzept 08, „Der Verbraucher: vorausberechnete Gesundheit statt zweiter Mechanismus“).

**Die Heilschwellen der Jobs, die Flächenschwellen und der Vorlauf je Heilart** lesen dieselbe Vorausschau. Welche
Schwellen das sind, die der Inhaltsrotationen eingeschlossen, wie weit jede vorausblickt und welche Gruppenwerte die
Flächenschwellen lesen, trägt Konzept 08, „Der Verbraucher: vorausberechnete Gesundheit statt zweiter Mechanismus“.

### Der gemeldete Treffer

**Sachstand** (A1276). Das Spiel meldet einen Treffer im Median 0,62 s, bevor die LP fallen (33.551 Treffer auf Mitglieder,
26 Mitschnitte vom 01. bis 22.12.2026; 5. bis 95. Perzentil 0,26 bis 1,42 s). Die Heilung rechnet ihn ein, sobald er
gemeldet ist: Ihre Gesundheit eines Mitglieds ist die angezeigte, plus die eigene Heilung im Flug, minus der gemeldete,
noch nicht zugefügte Schaden (`GetPartyMemberHPRatio`, `ReportedDamage`). Das gehört zu „Heal ahead of incoming damage“;
mit der Option aus zählt die angezeigte. Den Eintrag selbst – wann er beginnt, endet und warum die Barriere schon
abgezogen ist – trägt Konzept 09, „Ein gemeldeter Treffer, der tötet“.
- *Gelesen wird er in jedem Bild, bevor eine Regel die LP liest* (A1555), gleich nach der Gruppenliste: In dem Bild, in dem die LP fallen, ist
  der Treffer damit schon keiner mehr. Läse man ihn erst nach den Regeln, zögen Debuffwahl, letzter Ausweg, Heilung über Zeit und Trefferserien
  ihn von den schon gefallenen LP noch einmal ab, und was sie daraus festhalten, bliebe.
- *Warum er zählt:* Ein gemeldeter Treffer ist keine Vorhersage. Von 34.089 Meldungen auf Mitglieder blieben 434 (1,3 %)
  ohne Bestätigung. Die Vorausschau über den Verlauf sieht ihn erst, wenn die LP gefallen sind.
- *Tötet er* – erreicht er die LP –, sind zwei Fälle zu trennen:
  - *Er erreicht die maximalen LP:* Keine Heilung hält das Mitglied; 177 von 179 starben. RSR behandelt es wie einen Toten:
    kein Heilziel, keine kritische Klasse, kein Anteil am Gruppenwert (`IsLostToReportedHit`).
  - *Er liegt darunter:* 48 von 178 überlebten. Eine Heilung ohne Wirkzeit landet nach 0,53 s (Afflatus Solace,
    Tetragrammaton) oder 0,62 s (Benediktion). Im Augenblick der Meldung gedrückt, kommt sie in 71 oder 64 % der tödlichen
    Treffer vor dem Schaden an, nach 0,1 s in 46 oder 31 %, nach 0,2 s in 34 oder 22 %. Das Mitglied steht deshalb für
    sofortige Heilungen an der Spitze; eine Heilung mit Wirkzeit nimmt es nicht als Ziel (`FallsToReportedHit`), weil sie
    nach dem Treffer landet und das Spiel sie mit dem Tod des Ziels abbricht.
  - Ein Mitglied unter einer Unverwundbarkeit ist weder das eine noch das andere, solange sie liegt (A1776): Holmgang,
    Superbolide, Hallowed Ground, Undead Rebirth, Walking Dead und Living Dead, das den Tod in Walking Dead wandelt. Gefragt
    ist, ob der Treffer jetzt tötet, nicht, ob der Schutz die nächste Heilung überdauert (`IsUnprotectedForHealing`). Mit
    jener Frage verlöre ein Tank bei 1 LP in den letzten zwei GCDs seiner Unverwundbarkeit bei jedem gemeldeten Autoangriff
    die Heilungen mit Wirkzeit, gerade in der Zeit, in der er vor ihrem Ende hochgeheilt werden muss, und ein Dunkelritter
    unter Walking Dead, der sein ganzes Maximum braucht, die ganze Dauer über.
- *Der letzte Ausweg* liest einen tödlichen gemeldeten Treffer als den nächsten Schaden: Was fehlt, ist sein Überschuss samt
  der Linie der kritischen Klasse. Deckt Tetragrammaton oder das Gegenstück des Jobs ihn, geht es zuerst; es ist billiger
  und landet 0,09 s früher als Benediktion. Stirbt das Mitglied trotzdem, zählt das nicht als Fehlschlag der günstigeren
  Heilung: Sie kam zu spät, nicht zu klein (`CoveredBy`).
- *Ausgeschlossen:*
  - Nichts tun: Jede Heilung nach einem Treffer beginnt um die 0,62 s später; beginnt in dieser Zeit ein GCD – bei 2,5 s in
    einem von vier Fällen –, kommt sie einen ganzen GCD später. In den Mitschnitten gingen 15 eigene Heilungen an ein
    Mitglied nach einem gemeldeten tödlichen Treffer, 10 davon umsonst, darunter Benediktionen.
  - Das Mitglied ab einem Alter der Meldung aufgeben: verlangt eine feste Zahl, und selbst nach 0,5 s kommt eine Heilung noch
    in 12 % rechtzeitig. Eine vergebliche Tetragrammaton kostet 60 s Abklingzeit, ein Toter eine Wiederbelebung und die
    Schwäche danach.
  - Die Frist je Aktion lernen: Innerhalb derselben Aktion streut sie um 0,27 s (Median der Spanne vom 10. zum 90.
    Perzentil), so viel wie der Unterschied, den sie entscheiden sollte.
- *Falsifikation:* Kein Defekt? Die 10 vergeblichen Heilungen widerlegen es. Option falsch, weil eine fremde Heilung dem
  Treffer zuvorkommt? Dann fällt eine Heilung zu viel; der Schaden kommt trotzdem. Nichts ändert sich? Bei einem Treffer, der
  niemanden unter eine Schwelle bringt, stimmt das; sonst beginnt die Heilung mit der Meldung.
- *Preis:* Ein nie bestätigter Eintrag senkt die Gesundheit bis zu einem GCD, höchstens bis zur längsten gemessenen
  Wartezeit, und kann eine Heilung zu viel auslösen.
- *Tragende Annahme:* Der Client führt die Meldungen für jedes Mitglied wie für den Spieler, samt der Bestätigung.
  BossModReborn liest sie so (`WorldStateGameSync`, e5bdd0b6d, Werkzeugquelle). Ohne die Bestätigung endet der Eintrag, wenn
  die LP um ihn gefallen sind. Lauf, der es prüft: „reported death“ in `DefenseTrace.log`.
- *Messmittel:* Je tödlich gemeldetem Treffer auf ein Mitglied eine Zeile mit Rolle, Schaden und LP und eine mit dem Ausgang
  und der Zeit bis dahin.

## Die Zielüberschreibung hebt die ganze Rangfolge auf

**Die ganze Rangfolge gilt nur, solange eine Aktion `FindHealTarget` überhaupt erreicht.** Ein
`targetOverride` auf eine einfache Sortierung (`LowHP`, `LowHPPercent`) ersetzt die Rangliste durch **diese eine
Sortierung** — und dabei fällt auch der Bedarfsfilter weg, den `FindHealTarget` an seinem Eingang führt (`GetForecastHealthRatio() <
healRatio`, `AutoHealRatio` 0,80 als Vorgabewert im Code). Eine überschriebene Zielwahl kann deshalb
auf einen Unverletzten zeigen; die Rangfolge kann das nicht. Eine Überschreibung auf `TargetType.Heal` fordert
dagegen die Rangfolge selbst an, samt Bedarfsfilter (nächster Absatz).

**Im Heilpfad gilt diese Rangfolge für jede Heilaktion, auch für eine mit eigener Zielart.** Vor den Heilungen setzt der
GCD-Pfad die Zielart auf `TargetType.Heal` und schaltet den Bedarfsfilter ein (`CustomRotation_GCD`,
`IBaseAction.TargetOverride`, `AutoHealCheck`); `ActionSetting.TargetType` liest die Überschreibung vor der eigenen
Zielart. Die eigene Zielart einer Heilaktion – Regen des Weißmagiers trägt `TargetType.LowHPPercent` – greift nur
außerhalb davon. Ein Heilbefehl des Spielers (Fläche oder Einzelziel, `DataCenter.CommandStatus`) läuft ohne
Bedarfsfilter und gibt zurückgehaltene Ladungen frei (`IBaseAction.AllEmpty`): Der Befehl ist selbst der Bedarf, die
Heilung fällt also auch, wenn niemand unter der Linie steht; die Rangfolge wählt dabei weiter das Ziel. Ein Mitglied,
das den HoT schon trägt, scheidet für ihn aus (`TargetStatusProvide`); die Heilung fällt dann auf das nächstgefährdete
Mitglied mit Bedarf. Am Prätorium (Stufe 50, sein Upload vom 01.11.2026, A476) gingen so fünf Regen an den
Schwarzmagier, jedes Mal bei 46 bis 70 %, unter dem Filter und nach Klasse 3: kein Gegner zielte auf ihn, nichts war
angekündigt, er stand nach jedem Gruppentreffer nach Anteil und nach Punkten am tiefsten, und der Tank trug Regen schon.
Das Mittel folgt der Gefahr („Das Mittel richtet sich nach der Gefahr, nicht nach dem Gesundheitsstand“): HoT. Vor dem
nächsten Gruppentreffer war er jedes Mal voll; Veni Vidi Vici, ohne Wirkbalken, ließ ihn mit 34 % statt rechnerisch etwa
8 % stehen. Wirksam waren 33 bis 63 % der Ticks – im Bereich von Resedra (48 % Überheilung, Konzept 18, „Heilung“),
keine Abweichung von seiner Vorgabe.

### Welche Sortierung richtig ist

**Sie hängt an der Aktion, und beide Antworten kommen vor:**

| Maß | Beantwortet | Richtig für |
|---|---|---|
| `TargetType.LowHP` — aktuelle Gesundheit in **Punkten** | Wer überlebt den nächsten Einschlag nicht? | eine Barriere gegen **einen** angekündigten Treffer; das ist dieselbe Frage wie in Gefährdungsklasse 1, die dazu Barriere und Vorausschau einrechnet, `LowHP` in PvE nicht; in PvP zählt es Gesundheit und Barriere, geteilt durch den Anteil, den seine Minderung durchlässt (`FallsFirstCompare`) |
| `TargetType.LowHPPercent` — **Anteil** der Maximalgesundheit | Wer ist am weitesten vom sicheren Stand entfernt? | Heilung, und jede Aktion, deren eigener Wirktext eine Prozentschwelle nennt |

**Vorgabe des Auftraggebers zu Rekindle** (Beschwörer, Phönix-Phase): „Auf wen geht der Single hot
bei Phoenix? Am besten auf den mit der geringsten prozentualen hp, ansonsten auf den Caster selbst.“

**Nach Punkten zu sortieren ist hier belegbar falsch** — nicht nur abweichend von der
Vorgabe. Die Lebenspools der Rollen unterscheiden sich so stark, dass ein Magier mit dem
höheren Anteil weniger Punkte tragen kann als ein Tank mit dem niedrigeren; eine Sortierung nach Punkten gäbe dann den
Vollen zurück, während der Tank weiter fällt, und die Ladung wäre ausgegeben. Der Beleg gegen das
Punktemaß steht im Wirktext der Aktion selbst: Rekindle löst seine Nachheilung (Heilung über Zeit,
200 Potenz, 15 s) aus „when HP falls below 75% or upon effect duration expiration“ (Wirktext 25830) — **das Spiel misst
diese Aktion in Anteilen.** Ein nach Punkten gewähltes volles Ziel fällt nicht unter 75 %; die Nachwirkung kommt dann
erst nach 30 s, als Überheilung, und die 400 Potenz der Sofortheilung gehen ins Leere.

**Der Rückfall auf den Wirkenden ist keine Förmlichkeit.** Rekindle besteht nur während der
Phönix-Phase; ein Aufruf ohne Ziel ist mit der Phase verloren, und 400 Potenz auf sich selbst sind
mehr als nichts.

**Der Rückfall fällt kurz vor Phasenende;** die Phase liest der Beschwörer an seiner Jobleiste (Konzept 01,
„Wann die Phönix-Phase für Rekindle endet“).

**Geprüft wird das maschinell:**
`.github/scripts/audit/check_heal_target_measure.py` erhebt aus `ActionId.resx` jede Aktion, deren
Wirktext eine eigene Prozentschwelle nennt, und meldet jede Stelle, die genau eine solche Aktion
nach Punkten sortiert. Es prüft das Maß, nicht die Zielwahl im Ganzen — eine Barriere nach Punkten
zu wählen bleibt zulässig und wird nicht gemeldet.

**Nascent Flash (Krieger) hat eine vierte Zielwahl „By danger", die keine Sortierung ersetzt, sondern diese Rangfolge
selbst anfordert** (`TargetType.Heal`, A226): Nascent Flash ist Heilung, Minderung und Barriere zugleich, und seine
Vorgabe dazu — Heiler vor Schadensausteiler, geprüft, was beim Ziel schon liegt — ist die Ordnung dieses Konzepts. Die
drei Upstream-Einstellungen (niedrigster Prozentsatz, Heiler zuerst, nur Heiler) bleiben, weil ihr Text bindet. Konzept
09, „Krieger: Urimpuls für sich oder Urflackern für andere“.

**Die übrigen Fundstellen derselben Bauform** (gemessen 16.12.2026): Ein Gruppenmitglied nach Punkten wählen der
Dunkelritter für seine Barriere und Oblation (`DRK_Reborn.CanUseOnLowestBelow`) und in PvP der Paladin für Guardian
(`ModifyGuardianPvP`); die übrigen Leser von `TargetType.LowHP` wählen einen Gegner, kein Heilziel. Beim Dunkelritter
ist das Punktemaß nach der Tabelle dieses Abschnitts das richtige — gegen einen Treffer zählt eine absolute Zahl; Guardian
(PvP) übernimmt 8 s lang allen Schaden, der für das Ziel bestimmt ist (Wirktext 29066: „Take all damage intended for the
targeted party member“); er wirkt gegen die nächsten Treffer, also ist auch dort das Punktemaß das richtige, in PvP samt Barriere und Minderung. Die Schwelle `BlackLanternRatio` filtert zuerst, die Wahl kommt danach (A283): Käme
die Wahl zuerst und stünde das Mitglied mit den wenigsten Punkten über der Schwelle, ginge die Barriere an niemanden,
obwohl ein anderes darunter steht. Die Revolverklinge (Heart of Corundum, Heart of Stone, Aurora) sortiert nirgends
nach Punkten.

### Verbündete ohne eigenen Zieltyp

Eine freundliche Aktion ohne eigenen Zieltyp und ohne den eines Pfades wählt nach dieser Rangfolge (A1636). Der Vorgabetyp der Aktionen
(`TargetType.Big`: größter Trefferkreis, dann die meisten LP) gilt Gegnern; bei Verbündeten, deren Trefferkreise gleich groß sind, hieße er „wer am gesündesten ist“.
- *Im Kampf:* Der Weißmagier wirft eine Lilie an der Kappe ab (Afflatus solatii im allgemeinen GCD): Sie heilte den vollen Tank, während ein Magier bei 70 % stand. Die
  Notfall-Intervention des Paladins sah den Gesündesten an, fand ihn über der Schwelle und rettete niemanden. Vercure außerhalb des Kampfes ebenso.
- *Wo es greift:* in `EmergencyAbility`, im allgemeinen GCD und in den allgemeinen Fähigkeiten; Heil- und Abwehrpfade setzen ihren Typ selbst. Ist niemand verletzt, wählt die
  Rangfolge trotzdem ein Mitglied, die Lilie wird also weiter abgeworfen und nährt Afflatus Misery.
- *Vor dem Pull nennt die Rotation ihr Ziel:* Die Barriere des Dunkelritters im Countdown geht auf ihn selbst, Göttlicher Segen des Weißmagiers auf den Tank wie das Regen davor.
- *Ausgeschlossen:* der niedrigste Prozentsatz als Vorgabe – er übergeht Barriere, Verlauf und die kritische Klasse; je Aktion ein eigener Typ – die nächste ohne wäre wieder falsch.
- *Falsifikation:* (1) *Kein Defekt:* Die Heilung an der Kappe ist nur Abwurf. Sie heilt 800 Potenz, und dieselbe Lilie füllt einen Verletzten. (2) *Option falsch:* Ein befohlenes
  Ziel oder ein eingestellter Zieltyp ginge verloren – beide stehen davor. (3) *Es ändert sich nichts:* wo alle voll sind.

## Wann die Rangfolge greift: Notfall, kritische Klasse, Pause

Die Rangfolge sagt, wen eine Heilung trifft, die ohnehin fällt. Drei Regeln bestimmen, ob und wann eine fällt, wo der
gewöhnliche Heilpfad sie zu spät, an das falsche Mitglied oder gar nicht brächte: die Notfallheilung vor dem anstehenden
GCD, der Heil-GCD für ein Mitglied der kritischen Klasse und die Füllheilung in einer Pause.

### Die Notfallheilung zwischen zwei Zaubern

**Was gilt** (A479; in PvE und PvP, A755: die PvP-Rotationen von Astrologe, Gelehrtem und Tänzer haben
Heilfähigkeiten). Steht ein ungeschütztes Mitglied der Gruppe in Klasse 1 – seine vorausberechnete effektive Gesundheit
bei oder unter `HealthForDyingTanks`, ab Werk 15 % –, fragt `Invoke` die automatischen Heilfähigkeiten des Jobs auch dann,
wenn das Webfenster schon zu ist, und meldet eine, die hinausgehen kann, vor dem GCD. Gedrückt wird sie, sobald ihre eigene
Ausführungssperre es zulässt – an den Sperren der letzten halben Sekunde vorbei und an einem GCD vorbei, den RSR schon in
die Warteschlange des Spiels gegeben hat (A1036, „Hinter dem eingereihten GCD“) –, und der nächste GCD folgt nach
ihrer Ausführungssperre. Was die Fähigkeit ist und auf wen sie geht, entscheiden die Heilpfade des Jobs mit ihren
eigenen Schwellen und Bedingungen – Benediktion etwa weiter erst unter „Minimum health threshold party member needs to be
to use Benediction" und als letzter Ausweg („Der letzte Ausweg“); die Rangfolge stellt das
Mitglied in Klasse 1 an die Spitze. Geändert wird allein der Zeitpunkt, und nur für eine Fähigkeit, die ein Mitglied in
Klasse 1 erreicht – als ihr Ziel oder unter den Getroffenen einer Flächenheilung. Wählt der Pfad etwas anderes, etwa
Second Wind für einen Schadensausteiler bei 40 %, während der Tank in Klasse 1 steht, wartet es wie ohne die Regel auf ein
Fenster; den GCD um eine Ausführungssperre zu schieben, lohnt nur für den, der sonst fällt. Die allgemeinen Sperren des
Fähigkeitenpfads gelten weiter: nichts während eines Zaubers, unter `NoCasting`, mit abgeschalteten Fähigkeiten, während
Mudra und solange die Rotation ihre Fähigkeiten hält (`HoldAutomaticAbilities`, beim Ninja vom gesendeten Mudra bis zum
Ninjutsu, Konzept 03, „Rotation wartet, Rotation hält“), unter Shackled Abilities (Status 4565, deutsch „Lichtkette der Warnung: Kampf“) oder solange eine Kanalisierung gehalten wird (Passage of Arms,
Collective Unconscious, Phantom Flurry nach seinen Einstellungen). Ein Befehl („next action“) und ein Gegenstand werden
nicht vorgezogen. Andere Fähigkeiten – Angriff, Unterbrechung, Abwehr – bleiben hinter den Sperren, außer der Minderung im
letzten Einschub vor einem angekündigten Treffer (Konzept 03, „Weben, Animationssperre und Latenz“, *Webregel*). Jede so vorgezogene
Heilung schreibt eine Zeile ins `DefenseTrace.log`; steht ein Mitglied in Klasse 1 und geht keine Heilfähigkeit für es,
einmal je Mitglied und GCD eine Zeile mit diesem Befund.

*Im Notfall zählt, was sofort wirkt* (A1687; Ebene alle, meine Ableitung). Eine Fähigkeit, die nur über Zeit heilt –
Asylum, Whispering Dawn, Physis, Aurora –, schiebt keinen GCD auf und bricht keinen Angriffszauber ab; `CanUse` lehnt sie
in diesem Durchgang ab (`IBaseAction.HealsAtOnceOnly`), und der Heilpfad des Jobs fragt seine nächste Fähigkeit. Dieselbe
Frage geht im gewöhnlichen Einschub voran: Steht ein Mitglied in Klasse 1, kommt zuerst, was es sofort heilt oder schützt,
und erst danach der Heilpfad ohne diese Vorgabe. Grund: Klasse 1 heißt, dass das Mitglied fällt, bevor eine jetzt begonnene
GCD-Heilung landet; Asylum heilt je Tick 100 Potenz alle 3 s, Tetragrammaton 700 sofort.
- *Gemessen* (16 Spuren vom 05. bis 31.12.2026): Asylum schob in 31 verschiedenen Notfällen einen GCD auf. In 11 davon ging
  Tetragrammaton erst danach, in 9 um 0,6 bis 0,8 s später; in 16 folgte keine andere Notfallfähigkeit, dort kam nur die
  GCD-Heilung um eine Ausführungssperre später.
- *Option verworfen:* Asylum im Notfall als letzte Wahl zulassen, wo nichts Sofortiges bereit ist. Es verzögerte dann genau
  die GCD-Heilung, die das Mitglied trägt: 0,6 s einer Cure II sind rund 190 Potenz, Asylum bringt sie erst nach 6 s wieder ein.
- *Preis:* In einer Kette aus Zaubern mit 2,0 s Wirkzeit bleibt kein Einschub, und Asylum wartet bis zu ihrem Ende. Unter 6 s
  Kette ist das ein Gewinn, darüber fehlen dem Mitglied rund 33 Potenz je Sekunde gegen 320 der Kette.

*Benediktion bleibt der absolute Notfall* (seine Worte, 02.11.2026:
„benediktion soll ja erst als absoluter notfall gelten“ – seine Vorgabe in
„Das Mittel richtet sich nach der Gefahr, nicht nach dem Gesundheitsstand“, nicht eine neue Linie). Die Regel macht sie
nicht früher, sie macht den Notfall erreichbar: Vorgezogen wird nur in Klasse 1, also wenn das Mitglied fiele, bevor
eine jetzt begonnene GCD-Heilung landet – die engste Fassung von „absolut“, die sich am Kampf messen lässt. Absolut ist
ein Notfall dabei am Augenblick der Entscheidung gemessen, nicht an der Anzeige: Für einen Heiler, der hart wirkt, ist
der freie GCD der letzte Augenblick vor 1,5 bis 2 s ohne jede Fähigkeit. Wer erst bei 10 % auf dem Bildschirm drücken
wollte, stünde dann mitten im Zauber. Außerhalb von Klasse 1 gelten für Benediktion unverändert ihre Schwelle und die
Gefahr („Der letzte Ausweg“); für den Tank, der angegriffen wird, ist die Gefahr durch die Aggro erfüllt, dort
entscheidet ihre Schwelle; für den anderen Tank gilt wie für jedes Mitglied die Gefahr.

*Woran die Wahrscheinlichkeit gemessen wird* (seine Vorgabe für jede Sicherheitsregel): an Klasse 1 – der gemessenen
Schadensrate, über die sich selbst korrigierende Restzeit (`GetCorrectedTTK`) bis zur Landung einer jetzt begonnenen
GCD-Heilung fortgeschrieben, gegen die Linie, die er für den sterbenden Tank setzt.

**Was geschah** (Große Gubal-Bibliothek, sein Upload vom 01.11.2026, A478). Ein ganzes Pack schlug auf den Tank ein, der
keine eigene Minderung nahm; er fiel in 3 s von 82 % auf 43 LP. Der Weißmagier wirkte viermal Cure II hintereinander
(17:27:19 bis 17:27:26) – den ersten auf sich selbst, der bei etwa 50 % selbst angegriffen wurde (Rang 2, ein Schluss
aus dem Verlauf; der Trace nennt die Wahl nicht), dann drei auf den Tank. Benediktion war im ganzen Dungeon unbenutzt,
also bereit, der Tank unter Bedrohung und unter ihrer Schwelle – sie ging nicht hinaus. Die erste Fähigkeit nach der
Kette war Assise, nach einem sofort wirkenden Zauber (17:27:27,7).

**Warum es keine Lücke gab.** Zwei Sperren halten Fähigkeiten aus dem Webfenster vor dem GCD heraus. Das Fenster ist die
zuletzt gemessene Animationssperre samt dem Rest, den die Aktionen des Spielers in diesem Gebiet danach behalten, vor
der ersten Messung Upstreams feste 0,5 s (`ActionHelper.AbilityClipWindow`, je Aktion `AbilityWindowFor`; Konzept 03,
„Weben, Animationssperre und Latenz“). Die Sperren sind die Wahl (`CustomRotation.Ability`: keine Fähigkeit, solange
`WeaponRemain` über null und im Fenster liegt, und `Invoke` meldet ab dem Vorlauf „Action ahead", ab Werk einem Viertel
des GCD, nur noch den GCD) und das Drücken (`RSCommands.DoAction`: keine Fähigkeit, solange `DefaultGCDRemain` über null
und im Fenster der Aktion liegt). Nach einem hart gewirkten Zauber bleibt bis zum nächsten GCD dessen Abklingzeit minus
Wirkzeit, beide im selben Maß verkürzt durch Zaubertempo und Geistesgegenwart. Cure II wirkt 2,0 s bei 2,5 s Abklingzeit
(Spielblatt, xivapi, 02.11.2026); es bleiben höchstens 0,5 s, an jenem Abend unter Geistesgegenwart 1,53 s Wirkzeit in
einem GCD von 1,87 bis 1,96 s, also 0,34 bis 0,43 s. Zwischen zwei Cure II geht damit keine Fähigkeit – nicht als
Zufall, sondern bei jedem Zaubertempo, solange das Fenster diese Lücke deckt: vor der ersten Messung immer, gemessen,
solange Sperre und Rest 0,5 s erreichen (ob sie es immer tun, ist unbelegt). Dasselbe gilt für jeden Heilzauber mit 2,0
s Wirkzeit: Medica II und Cure III
(Weißmagier), Adloquium und Succor (Gelehrter), Prognosis (Weiser). Nach 1,5 s Wirkzeit – Benefic II, Helios, Helios
Conjunction (Astrologe), Diagnosis (Weiser), Glare III und Holy III – bleibt rund eine Sekunde, abzüglich des festen
Fensters von 0,5 s ein Spielraum von 0,27 bis 0,5 s je nach Tempo (`emergency_weave_model.py`).

*Im Kampf, am Fall vom 01.11.:* Als der GCD um 17:27:21,3 frei wurde (der erste Cure II hatte um 20,9 geendet), stand der
Tank bei 24 % und verlor 2 300 bis 2 900 LP je Sekunde (über die letzte und die letzten zwei Sekunden gemessen); tot wäre
er in 1,2 bis 1,5 s gewesen, ein dann begonnener Cure II landet nach 1,87 s oder später – Klasse 1. Benediktions eigene Bedingungen
hielten ebenso: Sie liest die Gesundheit bis zum Ende der laufenden Sperre, beim freien GCD also die jetzige (24 % unter
ihrer Schwelle ab Werk von 30 %), und der Tank stand unter Angriff. Benediktion wäre gemeldet und gedrückt worden. Später
ging es nicht: Der zweite Cure II begann in diesem Augenblick; nach seiner Wirkzeit (22,8) stand der Tank bei 712 LP, und
bis zum GCD danach hielt die Sperre jede Fähigkeit zurück. Eine sofort wirkende Heilung ändert die LP 0,53 s nach ihrer
Zeile im Mitschnitt (26 Heilungen jenes Abends gemessen); mit 0 bis 0,3 s vom Drücken bis zu dieser Zeile (angenommen)
fällt der Tank bis zur Landung weiter, nach dem tatsächlichen Verlauf im Mitschnitt auf 10 bis 22 % (nach der
gemessenen Rate allein wären es 7 bis 16 %) – kein Mangel, sondern die Lage, für die sie da ist – und stünde um
17:27:22,84 (der Tank fiel zwischen 22,17 und 22,84 von 712 auf 43 LP), nach dem Schaden, der tatsächlich kam, bei 78 bis 90 % statt bei 43 LP (`emergency_weave_model.py`,
Nachrechnung aus dem Mitschnitt). Der zweite Cure II begänne um die Ausführungssperre der Fähigkeit später.

*Lagen:* Ein Heiler, der nur harte Zauber kettet, kommt in jeder Notlage an seine Notfallheilung, nicht erst nach dem
nächsten sofortigen Zauber. Mit Lilien oder Eukrasie ist die Lücke meist ohnehin da; dann ändert sich nichts. Unter
Stufe 50 hat der Weißmagier keine Benediktion, die übrigen Heilfähigkeiten folgen ihren Stufen. Gilt für jeden Job, dessen
Heilpfade Fähigkeiten liefern (universell), in PvE und PvP – in PvP haben Astrologe, Gelehrter und Tänzer
Heilfähigkeiten (A755); im PvE hat ein Paladin oder Krieger dazu Selbstheilungen, die ebenso nur greifen, wo ihre
Bedingungen es erlauben. BossModReborn liest die Regel nicht.

**Preis und Gegenwirkung.** Je vorgezogener Fähigkeit rückt der nächste GCD um ihre Ausführungssperre abzüglich der
GCD-Restzeit beim Drücken nach hinten, höchstens um die ganze Sperre (in keinem Spielblatt; der Server nennt sie im Effektpaket, `AnimationLockTime`; in Community-Angaben um 0,6 s). Mehrere
Fähigkeiten hintereinander, solange das Mitglied in Klasse 1 bleibt, verschieben ihn mehrfach – jede heilt sofort, also
endet Klasse 1 mit der ersten, die genug heilt. Eine zweite allein deshalb, weil die LP der ersten erst 0,53 s später
steigen, gibt es nicht: Vor dem Ende ihrer Ausführungssperre drückt `DoAction` nichts, und sobald ihr Effektpaket da ist,
rechnet `RefinedHP` ihre Heilung vorab an (`HealHP`, bis zur Sperre plus 1 s; `Watcher`, `DataCenter.GetPartyMemberHPRatio`).
Eine anstehende Wiederbelebung bleibt, wo sie ist: Spontaneität im Notfallzweig des Fähigkeitenpfads, der Zauber im GCD –
die Heilfähigkeit geht vor diesem GCD. Stehen Spontaneität für eine Wiederbelebung und die vorgezogene Heilfähigkeit im
selben Fenster an, geht die Heilfähigkeit zuerst: Das Mitglied in Klasse 1 lebt noch und fällt sonst, der Tote verliert
durch das Warten nichts außer Zeit. Preis: Die Wiederbelebung kommt bis zu einen GCD später.
Ein falscher Alarm der Vorhersage (ein Ratensprung, der abebbt) kostet dieselbe Verschiebung; ob die Fähigkeit selbst
geht, entscheiden weiter ihre eigenen Bedingungen, eine Benediktion geht also nicht auf jemanden ohne Gefahr. Einen GCD,
den `DoAction` schon in die Warteschlange des Spiels gegeben hat, überholt sie („Hinter dem eingereihten GCD“).

**Verworfen.**
- *Die Sperre senken* (das Fenster unter die gemessene Sperre): verschiebt den Fundort, nicht die Zuständigkeit (Konzept 11, „Entstehung"),
  und clippte jeden GCD ohne Not.
- *In der Not sofort wirkende GCD-Heilungen vorziehen*, damit eine Lücke entsteht: jobweise verschieden und nicht immer da –
  an jenem Abend waren die Lilien gerade ausgegeben (dreimal Afflatus solatii bis 17:27:13).
- *Den laufenden Zauber immer abbrechen*, um die Fähigkeit einzuschieben: Eine laufende Heilung trifft in der Not meist das gefährdete Mitglied,
  und die auf ein anderes wird dort gebraucht; beide laufen zu Ende, ebenso eine Wiederbelebung. Ein Angriffszauber weicht nur
  vor einem fälligen Treffer („Ein Angriffszauber weicht der Notfallheilung“).
- *Den Leser in `DoAction` öffnen:* hebelte die Sperre für jede Fähigkeit aus (Konzept 11, „Ausgeschlossen“). Geöffnet
  wird sie nur für die eine gemeldete Notfallfähigkeit (A1036).
- *Nichts ändern:* Ein Heiler, der in der Not Cure II kettet, kommt nie an Benediktion – genau die Lage, für die sie da ist.

**Ein Angriffszauber weicht der Notfallheilung** (A1649; `StopAttackSpellForEmergency`, ab Werk an). *Anforderung:* Fällt ein Mitglied in Klasse 1,
während der Heiler einen Angriffszauber wirkt, hält das Spiel jede Fähigkeit bis zum Zauberende; trifft vorher der nächste Schlag, stirbt es bei bereiter
Benediktion. RSR bricht den Zauber ab, wenn alles zusammenkommt: Der Zauber ist ein Angriff; vom Zauber ist noch mehr übrig als der Vorlauf der Aktion; eine Heilfähigkeit des
Jobs ist bereit und erreicht das Mitglied; und ein Treffer auf es ist fällig – ein Gegner hat es im Ziel, oder ein Wirkbalken, dessen Fläche es
erreicht oder der ihm gilt, endet vor dem Zauber samt Ausführungssperre der Fähigkeit.
- *Gemessen* (29 Mitschnitte, alle Heiler der Gruppe): 92 Mitglieder starben, nachdem sie auf höchstens 15 % gefallen waren. In 5 Fällen fiel der Tod in das Fenster,
  das nur ein Abbruch öffnet. Einer der fünf Treffer nahm 103 % der LP und war mit Heilung nicht zu überleben, einer 61 %; drei waren Autoangriffe von 3, 10 und
  25 %. In vier der fünf Fälle hatte ein Weißmagier Benediktion seit mehr als 180 s nicht benutzt.
- *Preis:* 35 Abbrüche mit fälligem Treffer in denselben Mitschnitten, zusammen etwa 18 s verlorene Wirkzeit aller
  Heiler, gegen höchstens drei Tode (vier der fünf Fälle, darunter der nicht überlebbare). Ohne die
  Bedingung des fälligen Treffers wären es 210 Abbrüche und etwa 118 s für einen Tod mehr. Ein Toter kostet eine Wiederbelebung und die Schwäche danach.
- *Tragende Annahme:* Das Spiel nimmt die Fähigkeit gleich nach dem Abbruch an. In den Mitschnitten folgte eine Heilfähigkeit auf einen abgebrochenen Zauber desselben Heilers in 81 Fällen
  binnen 1,5 s, im kürzesten nach 0,04 s. Stimmt es für diese Lage nicht, kostet es einmal Schaden: Ging die Fähigkeit nach dem Abbruch nicht hinaus, bricht RSR für
  sie keinen weiteren Zauber ab, bis sie einmal gewirkt wurde oder der Kampf endet.
- *Kein Defekt?* Bei der eigenen Figur des Auftraggebers gab es in den 29 Mitschnitten keinen rettbaren Fall; der Nutzen ist selten, der Preis aber kleiner. *Option falsch?* Den nächsten
  Angriffszauber gar nicht erst zu beginnen hilft nicht, das Mitglied fällt erst während des Zaubers. *Ausgeliefert, und
  nichts ändert sich?* Dann war keine Heilfähigkeit bereit oder kein Treffer fällig;
  die Protokollzeile „cast cancelled by RSR“ nennt jeden Abbruch mit seinem Grund.

**Gegenhypothesen.** *Kein Defekt:* Der Tank überlebte mit 43 LP, durch den dritten Cure II und eine Minderung, die er
bei 5 % selbst nahm; die Notfallheilung, die für diese Lage gebaut ist, war bereit und ging nicht. *Option falsch:* die
Verworfenen; Annahme „die Sperre in `DoAction` lässt bei 0 s Rest zu" – am Code belegt (`DefaultGCDRemain > 0f`);
stimmte sie nicht, ginge die Fähigkeit nach dem GCD statt davor, wie ohne die Regel. *Ausgeliefert, und nichts ändert sich –
warum?* Kommt die Vorhersage nicht rechtzeitig in Klasse 1 – der Sprung kommt schneller als ihre Rate –, oder gehen die
Heilpfade des Jobs ihrer eigenen Bedingungen wegen nicht – etwa weil seine Schwelle für Benediktion unter dem Stand liegt,
den der Tank beim freien GCD hat (im Fall vom 01.11. unter 24 %); dann kommen die übrigen Heilfähigkeiten des Pfads nach
ihren Bedingungen vor, und Benediktion wartet, wie er es eingestellt hat. Beides zeigt die Trace-Zeile.

**Hinter dem eingereihten GCD** (sein Upload vom 09.12.2026, A1036). *Was geschah:* Klyteum, Panzerauge, 11:45. Ein
Mitglied stand nach einer angenommenen Wiederbelebung bei 21 %. RSR hatte Resega um 08,859 gedrückt; das Spiel nahm es
in seine Warteschlange (Wirkbeginn 09,583, als der GCD frei wurde). Um 09,247 meldete `Invoke` Benediktion auf das
Mitglied in Klasse 1 (Vorhersage 13 %); die Ausführungssperre von Vollkommener Ablass (08,226) war vorbei. Benediktion
ging nicht hinaus: `ActionUpdater.IsPlayerOccupied` lässt nichts drücken, solange die Warteschlange des Spiels eine
andere Aktion hält (Upstream eb794a4e4, 21.04.2023: gegen das Überschreiben einer eingereihten Aktion), und
`CanDoAnAction` und `DoAction` halten Fähigkeiten in der letzten halben Sekunde vor dem GCD zurück. Das Mitglied
handelte um 10,076 (Ende des Schutzes nach dem Wiederaufstehen) und starb an „Augen auf“ (10,344; 102.055 Schaden gegen
37.827 LP). Zweiter Fall, Eald'narche, 15:41: Regena eingereiht um 11,933, Benediktion gemeldet um 11,958 auf ein
Mitglied bei 11 %, gedrückt erst um 13,101, nach Regena (12,432); das Mitglied überlebte. Von 14 Zeilen
„Benediktion refused by the game“ an jenem Tag folgte sie bei 13 binnen 0,3 s; die übrige (15:32:51) fiel in einen GCD,
dessen Anfrage schon beim Server lag („request without an answer“) – das Spiel nahm dort nichts an, keine Sperre von
RSR.

*Der Wiederbelebte gilt als ungeschützt.* Temporäre Unverwundbarkeit (Status 418) endet mit seiner ersten Aktion
(Wirktext; sein Hinweis vom 10.12.2026; wie oft Wiederbelebte vor dem Ende des Schutzes handeln: Konzept 11,
„Nach der eigenen Wiederbelebung“). Sie steht deshalb nicht unter den Zuständen, die eine Heilung entbehrlich machen
(`StatusHelper.NoNeedHealingStatus`), und ein Wiederbelebter unter der Linie steht in Klasse 1 – so im Fall vom 09.12.:
Er griff um 10,076 an und verlor den Schutz 0,27 s vor dem Treffer. Das Mittel wählt die Regel „Der letzte Ausweg“: Die
Vollheilung zählt für ihn nur Schaden nach dem Ende des Fensters; im Fall vom 09.12. lag der Treffer darin, Benediktion
geht dort nicht (A1040). Schild und Minderung des Dunkelritters auf das schwächste Mitglied nehmen ihn ebenso (Konzept
10, „Der Party-Zweig und der Wiederbelebte“, A1044).

*Wie oft:* In jeder Kette harter Zauber gibt RSR den GCD ab dem Vorlauf ins Spiel, das ihn bis zum freien GCD hält. Rückt
ein Mitglied erst danach in Klasse 1 – also im Fenster vor dem GCD (ohne Messung 0,5 s) –, träfe jede Notfallfähigkeit ohne diese Regel
auf diese Sperren. Bei Benediktion heißt das: einen ganzen GCD später, nach einem Zauber von 1,5 bis 2 s.

*Plattform* (FFXIVClientStructs 72cb1757, 09.12.2026, Werkzeugquelle): `ActionManager.UseAction` reiht eine Aktion ein,
wenn sie kurz vor ihrer Verfügbarkeit gedrückt wird; `UseActionLocation` „actually execute[s] the action right now, if
possible. This skips queueing“ und prüft Sichtlinie und Zustände selbst. Die Felder der Warteschlange (`ActionQueued`,
`QueuedActionId`) berührt sie nach dieser Beschreibung nicht; BossModReborn führt jede eigene Aktion so aus
(`ActionManagerEx.ExecuteAction`, e1da3f58, 06.12.2026). Was `UseAction` mit einer eingereihten Aktion tut, wenn eine
andere sofort gehen kann, ist unbelegt – deshalb nicht dieser Weg.

*Optionen.* (0) Nichts ändern: Jede Notfallfähigkeit, die nach dem Einreihen des GCD frei wird, kommt einen ganzen GCD
zu spät, so am Fall vom 01.11. mit eingereihtem GCD. (a) Die gemeldete Notfallfähigkeit geht an den
Sperren der letzten halben Sekunde und an der eingereihten Aktion vorbei und wird über `UseActionLocation` sofort
ausgeführt; die Warteschlange bleibt, wie sie ist, und das Spiel führt den GCD nach der Ausführungssperre aus. (b) Die
Warteschlange des Spiels leeren (Speicher schreiben) und dann beim freien GCD drücken. (c) Über `UseAction`
drücken und darauf setzen, dass das Spiel die eingereihte Aktion ersetzt. (d) Den GCD nicht mehr einreihen, solange ein
Mitglied nahe Klasse 1 steht. (e) Rückbau: die Notfallregel ganz abschalten.

*Abwägung im Kampf.* (a) Stärken: Die Heilung landet vor dem GCD, auch wenn er eingereiht ist. Am Fall vom 09.12. hätte die Warteschlange
Benediktion nicht mehr aufgehalten (gedrückt um 09,25, wirksam nach 0,53 s und 0 bis 0,3 s Latenz um 09,78 bis 10,08,
vor dem Treffer um 10,344; das Mitglied hätte bei vollen 180.133 LP 78.078 behalten); freigegeben wird sie dort nach
„Der letzte Ausweg“ nicht, weil der Treffer im Schutzfenster lag. Der GCD rückt nur um die Sperre abzüglich der Restzeit nach hinten
(Resega um etwa 0,27 s statt um eine ganze Sperre beim Drücken am freien GCD); Drücken ohne eingereihten GCD wird
damit ebenfalls früher und billiger. Schwächen: Jeder falsche Alarm der Klasse 1 kostet diese Verschiebung, wie auf jedem Weg.
Chancen: Eine Aktion, die der Spieler selbst eingereiht hat, bleibt stehen, weil die Warteschlange unberührt ist.
Bedrohungen: Ändert ein Patch `UseActionLocation`, scheitert der Druck – dann geschieht, was ohne diesen Weg geschieht. (b)
Schwäche: wartet weiter auf den freien GCD, also bis zum Ende des Fensters später als (a), und schreibt Speicher des Spiels; kein
Nutzen über (a). (c) Unbelegt, ob die Aktion ersetzt wird; ersetzt sie, ginge der GCD verloren, bis RSR ihn neu drückt.
(d) Kostet in jeder Kette harter Zauber die Latenz des Einreihens, auch ohne Not, und hilft dem Mitglied, das erst nach
dem Einreihen kippt, nicht. (e) verliert den Fall vom 01.11. *Bilanz:* (a) überwiegt; sein einziger Preis ist der, den
die Regel schon trug, kleiner.

*Was gilt (A1036).* Hat `Invoke` eine Fähigkeit als Notfallheilung vor dem GCD gemeldet
(`CustomRotation.EmergencyHealAhead`, gesetzt nur in diesem Zweig), lassen `IsPlayerOccupied` eine andere eingereihte
Aktion und `CanDoAnAction` und `DoAction` das Fenster vor dem GCD für sie gelten nicht; `DoAction` führt
sie mit `BaseAction.UseAheadOfQueue` über `UseActionLocation` aus. Alle übrigen Sperren bleiben: die allgemeinen aus dem
ersten *Was gilt* dieses Abschnitts (Zauber, `NoCasting`, abgeschaltete Fähigkeiten, Mudra, `HoldAutomaticAbilities`,
Shackled Abilities, gehaltene Kanalisierung) und dazu Ausführungssperre, Pyretic, Klickabstand, Schutz nach dem
Wiederaufstehen. Universell wie die Regel: jeder Job, dessen Heilpfade eine Fähigkeit für Klasse 1 liefern, PvE und PvP.
Jeder Druck schreibt eine Zeile
„emergency heal ahead of the queue: <Aktion> executed|refused, GCD left <s>, game queue <vorher> -> <nachher>“; sie
misst die eine unbelegte Annahme, dass die Warteschlange stehen bleibt, an jedem Fall. Bleibt sie nicht stehen, drückt
RSR den GCD im nächsten Bild neu (er ist wieder die gemeldete Aktion); der Preis ist dann eine Anfrage, kein verlorener
GCD. Scheitert der Druck, geschieht, was ohne diesen Weg geschieht. Gelingt er, kostet er höchstens die Sperre abzüglich
der Restzeit, und leert er die Warteschlange, eine Anfrage – nur Zeit, deshalb keine Abschaltung nach einem Fehlschlag
(`code.md`, „Entscheidung zur Laufzeit“: was nur Zeit kostet, darf bleiben).

*Erst mit einer Ladung* (sein Upload vom 13.12.2026, A1058). `CanUse` lässt eine Fähigkeit zu, deren Ladung erst
innerhalb des restlichen GCD zurückkommt – gedacht für den Weg über die Warteschlange, die sie bis dahin hält.
`UseActionLocation` führt sofort aus und hält nichts: Der Server wies 2 von 13 so gedrückten Notfallheilungen mit
„Not yet ready.“ ab (LogMessage 582; Refugium 11:36:24, Tetragrammaton 12:02:51 in San d'Oria: zwei Ladungen um 12:01:05
und 12:01:59 genommen, die nächste kam um 12:02:53, gedrückt um 12:02:51, also vor der Ladung). Die Heilung kam erst eine Antwort des
Servers und einen neuen Druck später. `UseAheadOfQueue` drückt deshalb nur, wenn die Fähigkeit jetzt eine Ladung hat
(`Cooldown.HasOneCharge`); sonst drückt es in diesem Bild nichts und fragt im nächsten wieder, sodass die Heilung mit
der Ladung geht und der eingereihte GCD unberührt bleibt. Universell: jede Notfallfähigkeit jedes Jobs. Preis: keiner,
denn der Druck vor der Ladung brachte nur die Abweisung. Die Zeile schreibt dann einmal „… waits for its charge, back
in <s>“.

*Gegenthesen.* *Kein Defekt:* Das Mitglied wäre auch mit Benediktion gestorben – widerlegt: 180.133 LP gegen 102.055
Schaden, und Benediktion wäre zwischen 09,78 und 10,08 wirksam gewesen, in jedem Fall vor dem Treffer um 10,344 (im
ungünstigsten Fall handelt das Mitglied gleichzeitig, der Treffer kommt erst 0,27 s danach). Die Regel
„Der letzte Ausweg“ gibt Benediktion an diesem Fall nicht frei (Treffer im Schutzfenster, A1040); die Warteschlange
bleibt ein Defekt für jede Notfallfähigkeit, die sie freigibt, so für den Tank vom 01.11. Im zweiten Fall (15:41) traf
das Mitglied nach dem Treffer um 11,407 (19.203 von 181.347 LP) bis 15:41:16 kein gegnerischer Schaden mehr; die
laufenden Zauber Gaea-Strom (Landung 12,80 und 14,85) trafen es nicht. Nötig war die Vollheilung dort nach dem Verlauf
nicht; ob die Regel sie freigegeben hätte, hängt an der Rate nach dem Treffer und daran, ob Gaea-Strom gelistet ist und
das Mitglied nach seiner Form erreicht – beides zeigt der Mitschnitt nicht. *Option falsch:* `UseActionLocation` könnte
bei eingereihter Aktion ablehnen – dann bleibt es beim Verhalten ohne diesen Weg, und die Zeile zeigt „refused“; oder
sie könnte die Warteschlange leeren – dann zeigt die Zeile „-> none“, und RSR reiht den GCD neu ein. Beides ist am
ersten Fall sichtbar und kostet höchstens eine Anfrage. *Ausgeliefert, und nichts ändert sich – warum?* Klasse 1 kommt
erst, wenn der GCD schon wirkt (Zauber läuft): Dann hält das Spiel jede Fähigkeit, und den Zauber abzubrechen ist
verworfen („Verworfen“). Oder die eigene Schwelle der Fähigkeit hält sie zurück (Benediktion unter 30 % ab Werk); das
zeigt die Zeile „emergency heal ahead of …“.

### Der Heil-GCD für ein Mitglied der kritischen Klasse

**Regel (Ebene alle, die einen Heil-GCD haben: Heiler, Rotmagier, Beschwörer, Paladin, Blaumagier, Inhaltsrotationen).**
Steht ein Mitglied in der kritischen Klasse, fragt der Heilpfad zuerst Flächen- und Einzel-Heil-GCD nur nach Heilungen,
die ein solches Mitglied erreichen (sein Ziel oder unter den Getroffenen einer Fläche); jede andere lehnt `CanUse` in
diesem Durchgang ab („MissesTheCriticalMember“). Findet sich keine – außer Reichweite, kein MP, Bewegung –, gilt der
Heilpfad ohne diese Vorgabe. Was gewählt wird, bleibt bei der Rotation und ihren Bedingungen; nur das Ziel ist
vorgegeben. Spur: „critical heal GCD -> <Aktion> on <Mitglied> …, critical … (now …, factor …) at …% forecast“, mit der
Gesundheit des kritischen Mitglieds und dem Korrekturfaktor der Vorausschau, einmal je Heilung, Ziel
und GCD.

**Was geschah** (Vierergruppe, sein Mitschnitt vom 19.11.2026, 19:25:56 bis 19:26:09, Build c93ec988b; A927, A929). Der
Tank fiel nach einer Tankbuster-Serie auf 39 %, der Weißmagier legte Regen, Tetragrammaton und Afflatus Solace auf ihn
(69 %). Danach stand der Tank in der Vorhersage für einen GCD bei 0 % und 6 % (tatsächlich 45 % um 19:26:05,9); RSR
wirkte zweimal Regen – auf zwei andere Mitglieder.

**Ursache am Code.** Regen sucht sein Ziel unter den Mitgliedern ohne Regen (`TargetStatusProvide`); der Tank trug Regen,
also nahm Regen das nächste Mitglied, und der Zweig für Regen steht in `HealSingleGCD` vor Cure II. Die Notfallheilung
der Fähigkeiten („Die Notfallheilung zwischen zwei Zaubern“) geht nur, wenn sie ein Mitglied der kritischen Klasse erreicht; der GCD-Pfad prüft das nicht.
Benediktion blieb richtig aus: Sie liest die kurze Vorausschau einer Sofortheilung (A213) – der Tank stand bei 69 %.

**Abwägung im Kampf.**
- *N, ohne Durchgang:* Ein Tank mit Regen in der kritischen Klasse bekommt den GCD erst, wenn kein anderes Mitglied ohne
  Regen unter der Schwelle steht. Stimmt die Vorhersage, fehlt ihm die Heilung, die ihn trägt.
- *Nur beim Weißmagier Regen hinter Cure II stellen:* behebt den Fall, lässt dieselbe Lage beim Astrologen (Aspected
  Benefic), Gelehrten und Weisen (Schilde) offen. Verworfen (Universell zuerst).
- *Der Durchgang vor dem Heilpfad (gewählt):* trifft jeden Heil-GCD jeder Rotation an einer Stelle.
- *Preis:* Ist die Vorhersage zu düster – hier 0 % gegen 45 % –, geht ein GCD an den Tank, den ein anderes Mitglied
  auch gebraucht hätte. Der andere wird im nächsten GCD geheilt; der Tank nach seiner Vorhersage nicht mehr. Zu düster
  ist sie vor allem nach einem einzelnen großen Treffer, der den Korrekturfaktor auf seine Grenze setzt; das ist
  gewollt, weil die Heilung dann vor einem zweiten unangekündigten Treffer liegt (Konzept 08,
  „Die Schätzung prüft sich selbst“). Am Mitschnitt vom 16.12.2026 gingen 3 von 89 Heilzaubern über diesen Durchgang an
  ein Mitglied, das bei ihrem Eintreffen über der Schwelle stand („Heilungen über der Schwelle“).

**Falsifikation.** (1) *Kein Defekt:* widerlegt für den Pfad am Mitschnitt (zweimal Regen auf andere bei 0 % und 6 %
Vorhersage); gefallen ist dort niemand, der Tank stand tatsächlich bei 45 %. Der Schaden folgt aus dem Schluss: Stimmt
die Vorhersage, fehlt ihm die Heilung.
(2) *Option falsch:* Der Durchgang nimmt eine schwächere Heilung, nur weil sie das Ziel trifft – dieselbe Rotation hätte
sie für dieses Ziel auch gewählt; ihre Reihenfolge bleibt. (3) *Ausgeliefert, nichts ändert sich:* Kein GCD erreicht das
Mitglied (Reichweite, Bewegung) – dann gilt der Heilpfad ohne Vorgabe, und die Spur schreibt keine „critical heal GCD“-Zeile.
*Vorhersage (A929):* Steht ein Mitglied in der kritischen Klasse, folgt eine Zeile „critical heal GCD -> … on <dieses
Mitglied>“ oder keine; nie zwei Regen hintereinander auf andere, solange eine Heilung dieses Mitglied erreichen kann
(nicht in Bewegung, in Reichweite, MP genug).

**Im Laufen, auf niedriger Stufe: kein GCD wird für die Heilung freigehalten** (A1687). Sein Hinweis (31.12.2026): In
Dungeons niedriger Stufe gibt es keine Spontanheilung, Heilung braucht Zeit; rennt der Tank weiter, ist er meist zu weit
weg, wenn der Heiler stehen bleibt, und manche Lage entsteht durch die Spielweise anderer. Der Fall dazu: Copperbell Mines,
Stufe 20, 28.12.2026 – der Tank zog weiter und fiel in 8 s von 65 % auf null; der Weißmagier lief hinterher, gab einen GCD
an Aero und begann Cure 2,5 s später.
- *Geprüft:* den GCD leer zu lassen, solange ein Mitglied in Klasse 1 steht, nur ein Heilzauber mit Wirkzeit es erreicht und
  der Heiler läuft, damit die Heilung mit dem Stehenbleiben beginnt.
- *Gemessen* (36 Mitschnitte vom Dezember 2026, sein Weißmagier): 373 Sofort-Angriffe im Laufen, während ein Mitglied unter 50 % stand. In 15
  folgte ein Heilzauber, dreimal fiel das Mitglied trotzdem. In den übrigen lief er weiter, heilte sofort wirkend, oder
  die Heilung war nicht mehr nötig.
- *Verworfen:* Das Halten kostete rund 25 GCDs je Heilung, die es um höchstens einen GCD vorzöge.

### Die Fläche statt der Einzelheilung, wo sie mehr heilt

**Regel (Ebene Heiler; A1481).** Verlangt nur die Einzelschwelle eine Heilung, geht der Heil-GCD trotzdem als Fläche,
wenn alles zutrifft:
- niemand steht in der kritischen Klasse („Der Heil-GCD für ein Mitglied der kritischen Klasse“);
- die Fläche schließt über alle Mitglieder in ihrem Radius zusammen mehr Fehlbetrag als die Einzelheilung an ihrem Ziel;
- sie erreicht dieses Ziel und hebt es über seine Einzelschwelle.

Welche Fläche und welche Einzelheilung zur Wahl stehen, sagt die Rotation (`HealAreaGCD`, `HealSingleGCD`); beim
Weißmagier stehen so Lilie gegen Lilie und Zauber gegen Zauber. Verglichen werden die im Gebiet gemessenen Heilmengen
(`GetObservedHealPerCast`, die kleinste volle Heilung). Ist erst eine der beiden gemessen, folgt die andere aus dem
Verhältnis der Potenzen in den Wirktexten, sofern beide Texte mit der sofortigen Heilung beginnen; ein HoT-Zauber wie
Regen zählt deshalb nicht als Sofortheilung. Ist keine gemessen, gilt die Einzelheilung. Nicht gezählt wird, wen eine
Heilung nicht braucht oder nicht erreicht: das seinem HoT überlassene Mitglied („Ohne Gefahr trägt der HoT“), das für
einen Todesauslöser zurückgehaltene, das an den gemeldeten Treffer verlorene; ein Status, der Heilung senkt, verkleinert
den Fehlbetrag. HoT und Barriere einer Fläche zählen nicht mit – die Regel unterschätzt sie und bleibt dann bei der
Einzelheilung. Spur: „area heal in place of a single one -> <Aktion> …“ mit beiden Beträgen, einmal je Aktion und GCD.

**Was ohne die Regel geschieht.** Die Flächenflagge verlangt den Gruppendurchschnitt unter der Flächenschwelle oder mehr
als zwei Mitglieder unter der Einzelschwelle. Fällt die Gruppe gleichmäßig, unterschreitet zuerst ein Mitglied die
Einzelschwelle, während die übrigen knapp darüber stehen: Vitra hebt dieses eine, im nächsten GCD fällt das nächste
darunter, und nach drei GCDs hat jeder eine eigene Heilung bekommen, wo eine Fläche alle gehoben hätte. Der nächste
unangekündigte Treffer findet die noch nicht Geheilten bei 65 bis 70 %.

**Gemessen** an 27 Mitschnitten bis 22.12.2026 (eigene Afflatus solatii und Vitra auf Gruppenmitglieder; die Fläche mit
halber Heilmenge auf alle in 20 Yalm gerechnet): In der Leichtgruppe hätte die Fläche bei Zielen ab 50 % Gesundheit in
142 von 298 Fällen mehr geheilt, unter 30 % in einem von 19. In der Vollgruppe waren es ab 50 % 95 von 196, unter 30 %
14 von 41.

**Im Modell** (`heal_policy_model.py --rules`, Regel YIELD; je Lage 6000 Kämpfe von 180 s auf denselben Zufallszahlen,
gerechnet 31.12.2026; Tote je 100 Kämpfe · Heilzauber je Kampf):

| Lage | ohne | mit | Unterschied der Toten (Standardfehler) |
|---|---|---|---|
| Dungeon | 0 · 1,9 | 0 · 2,1 | 0 |
| Boss, nur angekündigte Treffer | 0 · 13,5 | 0 · 13,1 | 0 |
| Leichtgruppe, Treffer ohne Vorwarnung | 5,1 · 22,4 | 1,3 · 21,5 | −3,7 (0,5) |
| Raid | 3,9 · 26,7 | 2,8 · 25,9 | −1,1 (0,2) |
| Vollgruppe, Treffer auf zwei bis sechs | 82 · 45,5 | 76 · 42,8 | −5,9 (0,9) |
| Leichtgruppe, Treffer ohne Vorwarnung wie gemessen | 2,6 · 15,9 | 1,3 · 15,3 | −1,3 (0,3) |
| Raid, Treffer ohne Vorwarnung wie gemessen | 21,3 · 23,4 | 19,2 · 22,8 | −2,2 (0,5) |

Wie oft und wie groß sie gemessen sind, steht in Konzept 18, „Heilung“. Die Richtung hält, wenn der andere Heiler der alten Regel folgt, ohne Lilien und mit einer um ein Viertel kleineren oder
größeren Flächenheilung (je 700 Kämpfe); mit der kleineren schrumpft der Gewinn bei Treffern auf zwei bis sechs in die Streuung
(−2,3; 2,3). Preis: Die Überheilung steigt um 2 bis 12 Punkte.

**Weiser und Gelehrter** (A1654; `heal_policy_model.py --barrier-healers`, 6000 Kämpfe je Lage, gerechnet 31.12.2026). Auch bei ihnen greift die Regel. Der Weise wählt ab Werk zwischen
Diagnosis (450) und Prognosis (300), beide ohne Eukrasia; der Gelehrte zwischen Adloquium (300) und Concitation (200),
deren Barriere bei beiden 180 % der Heilung beträgt – das Verhältnis bleibt mit und ohne
Barriere 2 zu 3, günstiger für die Fläche als die Hälfte bei Weißmagier und Astrologe. Tote je 100 Kämpfe · Heilzauber je Kampf, ohne → mit:

| Lage | Weiser | Gelehrter, nur Heilung | Gelehrter, Barriere als Heilung gezählt |
|---|---|---|---|
| Dungeon | 0 · 13,1 → 0 · 13,4 | 0 · 18,4 → 0 · 19,4 | 0 · 8,2 → 0 · 7,8 |
| Boss, nur angekündigte Treffer | 0,2 · 29,2 → 0,3 · 29,3 | 2,4 · 40,4 → 2,3 · 40,8 | 0 · 19,2 → 0 · 18,3 |
| Leichtgruppe, Treffer ohne Vorwarnung | 17,5 · 42,5 → 6,8 · 41,3 | 57,6 · 50,8 → 46,9 · 50,7 | 4,6 · 27,8 → 1,0 · 26,4 |
| Raid | 8,1 · 52,9 → 5,2 · 51,8 | 20,6 · 67,0 → 14,2 · 65,5 | 4,8 · 40,1 → 3,7 · 39,1 |
| Vollgruppe, Treffer auf zwei bis sechs | 124 · 72,4 → 116 · 70,6 | 198 · 83,7 → 178 · 83,5 | 97 · 54,8 → 92 · 51,0 |

Das Modell kennt nur ihre Zauber, nicht Kerachole, Lustrate oder die Fee; die Tabelle vergleicht die Regel, nicht die
Jobs. Mit „Use Eukrasia Action to heal“ (ab Werk aus) bleibt es beim Weisen bei der Einzelheilung:
Eukrasian Prognosis II heilt sofort nur 100 und hebt das Ziel kaum über seine Schwelle.

**Bilanz der Überheilung** gegen seine Vorgabe, wenig zu überheilen, ohne dass jemand in Gefahr kommt: Sie steigt, weil
die Fläche auch Mitglieder nahe voller Gesundheit trifft – am stärksten im Dungeon, um 24 Punkte bei Weisem und
Gelehrtem.
Verbraucht wird dafür nichts zusätzlich: Die Zahl der Heilzauber bleibt gleich oder sinkt, außer im Dungeon (0,4 bis 1,0
Zauber in 180 s mehr, wo nur die Heilung zählt). Der Gewinn, weniger Tote in jeder Lage mit
Treffern ohne Vorwarnung, überwiegt.

**Optionen und Bilanz.**
- *N, ohne Regel:* mehr Heil-GCDs, also weniger Schaden, und mehr Tote.
- *Flächenschwelle ab Werk von 65 auf 75 % heben:* im Modell ähnlich gut (gerechnet mit einer Vorausrechnung, die Sekunden bei voller Gesundheit auslässt), ändert aber seine Einstellung (Vorgabe, die
  Einstellungen zu belassen) und feuert auch, wo die Fläche weniger heilt als die Einzelheilung. Verworfen.
- *Jeder Tank behält die Einzelheilung:* Der Tank ist oft das tiefste Mitglied; der Gewinn schrumpft auf 28 bis
  46 % (gerechnet wie der Punkt davor). Seine Heilpriorität (Vorgabe V3) wahrt die dritte Bedingung: Die Fläche geht nur, wenn sie auch ihn über
  die Schwelle hebt.
- *Die Regel (gewählt).* Stärke: ein GCD für alle statt je eines. Schwäche: Das Ziel bekommt weniger auf einmal – die
  halbe Heilung, aber über seine Schwelle. Chance: Je mehr verletzt sind, desto größer der Gewinn; der gesparte GCD ist
  ein Schadenszauber. Bedrohung: Mitglieder laufen während der Wirkzeit aus dem Radius; dann verlangt die Schwelle im
  nächsten GCD die nächste Heilung, und niemand steht in der kritischen Klasse.

**Falsifikation.** (1) *Kein Defekt:* widerlegt an den Mitschnitten – in der Hälfte der Einzelheilungen der Leichtgruppe
ab 50 % hätte die Fläche mehr geheilt. (2) *Option falsch, weil das Ziel danach stirbt:* Das Modell rechnet Treffer ohne
Vorwarnung und zeigt weniger Tote, weil die übrigen höher stehen; einen Tankbuster fängt die Hilfe davor ab (Konzept 08),
die kritische Klasse behält die Einzelheilung. (3) *Ausgeliefert, nichts ändert sich:* möglich, solange im Gebiet noch keine der beiden Heilungen gemessen ist,
und beim Weisen mit eingeschaltetem „Use Eukrasia Action to heal“. Ob sie greift, zeigt bei jedem Heiler die Spurzeile. *Rückbau:* der Aufruf im Heilpfad.

### Die Füllheilung: heilen, wenn nichts anderes zu tun ist

**Was sie tut.** „Use GCD heals when there's nothing else to do" (ab Werk an) läuft am Ende des GCD-Pfads, nach Heilung,
Abwehr, Wiederbelebung und Schaden – also nur, wenn kein anderer GCD geht –, im Kampf, nie unter `NoCasting` (der
GCD-Pfad endet davor), nach einer zufälligen Verzögerung („Downtime healing delay range", ab Werk 0,5 bis 1 s).
Auslöser ist das vorausberechnete Minimum der Gruppe (`ForecastMinHp`) unter „When the lowest party HP is below" (ab
Werk 80 %). Dann setzt sie die Zielart auf die Rangfolge (`TargetType.Heal`) samt Bedarfsfilter an ihrer Linie und ruft
die Flächenheilung, wenn mehr als zwei Mitglieder unter der Linie stehen und die Streuung unter „AoE heal HP spread"
liegt, sonst die Einzelheilung – zuerst die der Spezialaktionen, dann die des Jobs (siehe „Was gilt“ in diesem Abschnitt).

Sie läuft in Pausen ohne angreifbares Ziel – ein Boss wird unanvisierbar, eine Welle ist tot und die nächste noch nicht
da, die Ziele stehen außer Reichweite – und bei einem Zaubernden in Bewegung ohne sofort wirkenden Angriff; ein DoT vor
seiner Zeit (Astrologe, Weiser; Konzept 03, „C6") tritt ihr dann zurück, solange sie heilen würde. Sie gilt für jeden
Job mit einer GCD-Heilung: die vier Heiler, den Paladin (Clemency, hinter seinen eigenen Schwellen), den Beschwörer
(Physick, mit „Healbot" oder bis Stufe 30), den Rotmagier (Vercure), den Blaumagier und die Spezialaktionen (Kreszentia,
Bozja, Variante, Hardboiled). Einen Schadens-GCD kostet sie in der Pause nicht, es gab keinen; beginnt sie kurz vor
deren Ende, schiebt sie den ersten Schadens-GCD danach um höchstens ihre Abklingzeit (2,5 s vor Tempo, bei Cure II wie bei den sofort wirkenden Regen und Afflatus solatii), und wer sie wirkt,
steht so lange. Sie kostet MP, beim Weißmagier auch Lilien (Afflatus solatii). Hat ein anderer ihr Ziel während des
Wirkens über ihre Linie und über die Heilschwelle gebracht, bricht sie unter der Option zum Heilabbruch ab wie jeder
Einzelheilzauber („Einen Heilzauber abbrechen, den andere überflüssig gemacht haben“). Was denselben GCD sonst nimmt, läuft vorher und
bleibt unberührt: die regulären Heilpfade mit Filter, die Wiederbelebung, HoT gegen DoT, die Pull-Pflege mit Regen auf
den Tank (im allgemeinen GCD-Zweig). Eine Vorhersage von BossModReborn liest sie nicht. Ein Mitglied, das seinem HoT
überlassen ist („Ohne Gefahr trägt der HoT“), heilt sie wie jedes unter ihrer Linie.

**Der Bedarfsfilter gilt auch hier (A477).** Ohne den Bedarfsfilter (`AutoHealCheck`) heilte sie Mitglieder über ihrer
eigenen Linie. Am Prätorium (Stufe 50, sein Upload vom 01.11.2026, A476): Gaius wurde unanvisierbar, der Tank stand bei
75 % und trug Regen, und die Füllheilung ging als Regen auf den Schwarzmagier bei 95 %. Das widerspricht der
„Die Rangfolge der Zielwahl“ („`FindHealTarget` bekommt bereits ein durch `healRatio` gefiltertes Feld") und seiner
Vorgabe für die Heilung („es soll ja nicht großartig überheilt werden", Konzept 18, „Heilung“). Ohne ihn öffnete auch ihre
Flächenheilung zu leicht, zweifach: Drei Mitglieder bei 95 % zählten als „nicht voll" und öffneten sie, und gewirkt
wurde sie, sobald jemand in Reichweite stand – auch wenn der eine unter der Linie außer Reichweite stand.

**Was gilt.** Die Füllheilung heilt, wer unter ihrer Linie steht:
- Der Bedarfsfilter gilt in ihr, mit der Linie aus „When the lowest party HP is below" statt der Heilquote der Aktion –
  für das Ziel der Einzelheilung und für die Frage, ob eine Flächenheilung um den Wirkenden jemanden mit Bedarf
  erreicht. Unter den Gefilterten ordnet die Rangfolge wie überall.
- Die Flächenheilung öffnet sie, wenn mehr als zwei Mitglieder unter der Linie stehen (vorausberechnet), nicht schon,
  wenn mehr als zwei nicht voll sind; die Streuung bleibt die zweite Bedingung.
- Das auslösende Mitglied besteht den Filter immer: Auslöser und Filter lesen denselben Anteil
  (`GetPartyMemberHPRatio`, samt der eigenen Heilung im Flug, beim Filter über `RefinedHP`) mit derselben Vorausschau
  für eine GCD-Heilung, dieselben Mitglieder (die Zielwahl einer freundlichen Aktion zieht aus `PartyMembers`,
  `TargetHelper.GetTargetsByRange`) und vergleichen beide mit „kleiner als". Einzige Abweichung: Ein Mitglied unter
  Verhängnis liest die Zielwahl mit 1 %, es besteht den Filter also immer. Ein Mitglied über der Linie besteht ihn nie;
  Tote zählen weder beim Auslöser noch bei der Flächenheilung.
- Jede Füllheilung schreibt eine Zeile ins `DefenseTrace.log`: Aktion, Ziel, dessen vorausberechnete Gesundheit, die
  Linie.

*Im Kampf, Lage für Lage:*
- Boss unanvisierbar, Tank unter der Linie ohne HoT: Regen oder Cure II auf ihn, wie ohne den Filter.
- Tank unter der Linie mit HoT, alle anderen darüber (der Fall vom Prätorium): keine Regen auf den Vollen. Regen findet
  kein Ziel, Cure II geht auf den Tank – ohne den Filter käme Cure II erst im nächsten Pausen-GCD, nach der Regen auf den Vollen.
  Preis: Cure II überheilt um das, was der HoT bis zur Landung bringt.
- Auslöser außer Reichweite: keine Füllheilung, wo ohne den Filter ein Mitglied in Reichweite geheilt würde, das sie nicht
  braucht. Für den Auslöser ändert sich nichts.
- Ein, zwei Mitglieder unter der Linie, der Rest knapp darüber: Einzelheilung statt einer Flächenheilung über alle.
- Seine Linie auf 100 %: Der Filter lässt jeden durch, der nicht voll ist. Die Rangfolge (`GeneralHealTarget`) nimmt
  auch ohne den Filter nie einen Vollen (ihr letzter Rückfall verlangt weniger als volle Gesundheit). Findet sie
  niemanden, fällt `FindHealTarget` auf den ersten Träger einer Tank-Haltung und danach auf das erste Mitglied zurück
  (Upstream): im Heilpfad nur unter den Mitgliedern, die den Filter passiert haben, ohne Filter – etwa Synastry des
  Astrologen, das seine Zielart `TargetType.Heal` außerhalb des Heilpfads liest – auch auf einen Vollen in Tank-Haltung;
  die Flächenheilung zählt, wer nach der Vorausschau
  nicht voll ist, nicht nach dem Stand – ein Mitglied, das gerade fällt, zählt mit.
- Paladin, Beschwörer, Rotmagier, Blaumagier, Spezialaktionen: dieselbe Grenze, vor ihren eigenen Schwellen.
- Stufensynchron, allein mit Chocobo („Treat your chocobo as a party member"), Achtergruppe, Kreszentia ohne Gruppe:
  nichts Eigenes; Auslöser und Ziele sind die Mitglieder, die `PartyMembers` führt.

**Verworfen.**
- *Der Filter mit der Heilquote der Aktion* (`AutoHealRatio`, ab Werk wie die Linie 80 %): Setzt er die Linie höher,
  etwa 90 %, fiele der Auslöser bei 85 % aus dem Filter, und die Einstellung täte nicht, was ihr Text sagt – der Text
  einer Einstellung bindet (seine Vorgabe).
- *Nur den Auslöser heilen:* überginge die Rangfolge nach Gefahr. Der Auslöser ist der niedrigste Anteil; die
  Rangfolge ordnet anders, wo eine Klasse entscheidet: Ein beschossener Heiler bei 38 % steht in Klasse 2 vor einem
  Schadensausteiler bei 35 % ohne Beschuss in Klasse 3; ein Tank bei 10 % und ein Schadensausteiler bei 13 % mit
  weniger LP stehen beide in Klasse 1, und dort gehen die wenigeren Punkte zuerst.
- *Die HoT-Spalte auf die Linie anwenden* (ein voller HoT senkt die Schwelle, Konzept 18, „Heilung“): Die Füllheilung hat keine
  HoT-Einstellung, ihr Text nennt eine Linie; die Senkung wäre eine Regel ohne Einstellung. Ihr Preis, die Überheilung
  des Tanks mit HoT, fällt in eine Pause ohne Schadensverlust und kostet MP.
- *Die Schwellen der regulären Einzelheilung statt der Linie:* Dann heilte sie nur, wo die reguläre ohnehin heilt, und
  die Linie, die er für Pausen eigens setzt, verlöre ihren Zweck.
- *Nichts ändern:* lässt die Heilung auf Mitglieder über der Linie, gegen seine Vorgabe und gegen den Filter, den dieses
  Konzept voraussetzt.

**Gegenhypothesen.** *Kein Defekt:* Eine Heilung auf ein Mitglied über der Linie nützt dem Auslöser nichts und ist
Überheilung; dass sie keinen Schadens-GCD kostet, macht sie nicht nützlich. *Option falsch:* geprüft an den
Verworfenen; dazu die Annahmen – sehen Auslöser und Filter dieselben Mitglieder und dieselbe Vorausschau? Ja, am Code
belegt („Was gilt“); wäre es nicht so, fiele höchstens eine Füllheilung aus, nie eine auf einen Vollen. Kostet eine Pause nie
Schaden? Sie läuft nur, wenn kein anderer GCD ging; beginnt sie kurz vor dem Ende der Pause, kostet sie bis zu einen GCD. *Ausgeliefert, und nichts ändert sich – warum?* Steht seine Linie
auf 100 % oder kommt in seinen Kämpfen keine Pause mit jemandem unter der Linie, wirkt die Änderung nicht; die
Trace-Zeile zeigt beides.

**Gerechnet** (`filler_heal_model.py`; zufällige Pausen, Gruppe von 4 oder 8, ein Drittel voll, ein Viertel mit HoT,
jedes achte Mitglied außer Reichweite, Weißmagier unter Stufe 52; Annahmen dort benannt; je Pause, die die Füllheilung
öffnet):

| Linie | ohne Filter: Heilung über der Linie | Heilquote der Aktion: über der Linie / Auslöser verfehlt | eigene Linie |
|---|---|---|---|
| 70 % | 8,2 % | 3,2 % / 0 % | 0 / 0 |
| 80 % | 5,2 % | 0 / 0 | 0 / 0 |
| 90 % | 2,5 % | 0 / 1,7 % | 0 / 0 |
| 100 % | 0 | 0 / 2,5 % | 0 / 0 |

Eine Flächenheilung, die niemanden unter der Linie erreicht, kam ohne Filter in bis zu 1,2 % der Pausen vor, mit der eigenen
Linie nie. Das Modell prüft die Entscheidung, nicht Heilmengen.

## Heilungen über der Schwelle

**Was gilt (E11).** Ein Heilzauber kostet Mana und einen Schadens-GCD; er fällt auf ein Mitglied über der Schwelle
seiner Aktion nur, wenn die Vorausschau es beim Eintreffen der Heilung darunter sieht (Konzept 08,
„Der Verbraucher: vorausberechnete Gesundheit statt zweiter Mechanismus“). Die Vorausschau zählt nur bei wiederholtem
Schaden oder wenn ein weiterer Treffer in der Größe der letzten 30 s das Mitglied an die Heilschwelle brächte
(Konzept 08, „Ein einzelner Treffer ist noch kein Fall“). Ein solcher Zauber schreibt die Spurzeile
„heal on forecast -> <Aktion> #<Id> on <Ziel> at <Gesundheit>, forecast <Vorausschau>, threshold <Schwelle>,
factor <Faktor>“, bei einer Flächenheilung „party at <Gesundheit>“ statt des Ziels und ohne Faktor. Eine Heilfähigkeit
fällt nur unter ihrer eigenen Schwelle; ihre Abklingzeit bleibt sonst für die spontane Heilung frei. Eine Heilung, die
unabhängig vom Bedarf fällt, fällt nur, wo sie nichts kostet: Afflatus laetitiae am Lilien-Überlauf, bezahlt von
Afflatus miseriae, und Assise als Schadensfähigkeit auf ihrer Abklingzeit (Konzept 18, „Heilung“). Glockenspiel, Makrokosmos,
Panhaima und Seraphenlehre wiegen den gelernten Gesamtschaden der kommenden Serie (Konzept 08, „Reaktive Gruppenheilung in eine Trefferserie: Glockenspiel, Makrokosmos,
Panhaima, Seraphenlehre“, *Die Menge der Serie*).

**Befund am Mitschnitt vom 16.12.2026** (Weißmagier, sechs Instanzen, gezählt 19.12.2026; „über der Schwelle“ heißt:
jedes getroffene Mitglied stand beim Eintreffen der Heilung bei oder über der Schwelle der Aktion, seine Einstellungen
65 % für Zauber, 70 % für Einzelfähigkeiten):
- *Heilfähigkeiten:* keine von 30 (Tetragrammaton 27, Benediktion 3) über ihrer Schwelle. Keine Fähigkeit wurde
  verschwendet.
- *Heilzauber:* 22 von 89 über der Schwelle. Davon 3 über die kritische Klasse; 3 auf ein volles Ziel ohne eigene
  Spurzeile (Ursache unbelegt; die Spur zeigt dazu weder „heal stopped“ noch „heal kept“ aus „Einen Heilzauber
  abbrechen, den andere überflüssig gemacht haben“); 16 auf Ziele zwischen 66 und 98 % ohne eigene Spurzeile, 9 davon
  vor Schaden auf die Getroffenen in den nächsten 5 s. Für diese 16 ist die Ursache [Schätzung: die Vorausschau über der Schwelle des Ziels; der reguläre Heilzweig
  schrieb keine Zeile, sodass sie einzeln nicht belegbar ist]. Die Spurzeile „heal on forecast“ schließt diese Lücke.
- *Unabhängig vom Bedarf:* Afflatus laetitiae 74 von 80 und Assise 52 von 54 über der Schwelle, beide ohne Preis an
  Mana oder Schadens-GCD.
- *Regena:* nicht nach Bedarf gezählt. Der HoT hat keine direkte Heilung je Wurf, und ob die Gesundheit in der
  Tickzeile des Mitschnitts vor oder nach dem Tick steht, ist unbelegt; ohne das lässt sich die Überheilung je Wurf
  nicht trennen.

**Befund am Mitschnitt vom 24.12.2026** (Weißmagier, Steinerne Wacht, Klyteum, San d'Oria: Die zweite Etappe zweimal, AAC
Cruiserweight M3; 76 Minuten Kampf; gezählt am Zeitpunkt der Entscheidung, Regena eingeschlossen): 141 von 305 Einzelheilungen als GCD
fielen auf ein Mitglied ab 65 %, weil die Vorausschau es darunter sah, also eine je 33 s. In 129 Fällen hatte in den 6 s davor ein
Treffer mehr als 5 % genommen, in 63 stand der Korrekturfaktor an seiner Grenze 4. Danach:

| Ziel | Heilungen | kein Schaden in 5 s | allein durch Schaden unter 65 % in 5 s | in 10 s | tödlich in 10 s |
|---|---|---|---|---|---|
| Tank | 50 | 12 | 23 | 30 | 5 |
| andere Mitglieder | 91 | 70 | 15 | 29 | 7 |

Auf dem Tank im Dauerbeschuss trägt die Vorausschau. Bei den anderen las sie einen einzelnen Gruppentreffer als anhaltenden Fall und
lag in 70 von 91 Fällen falsch: Die Gesundheit stand danach still, und keine Heilung war nötig.
Mit den Gründen der Vorausschau (Konzept 08, „Ein einzelner Treffer ist noch kein Fall“, A1574) blieben 122 der 141 Heilungen,
bei den anderen Mitgliedern 81 von 91: Es entfallen die nach leichten Treffern; die nach mittleren und großen sind die
Versicherung gegen den nächsten. Von den 70 Fällen ohne Schaden entfallen damit höchstens 10; wie viele der 81 ohne Schaden
blieben, ist nicht gezählt. Sie sind der Preis: Endete die Vorausschau mit dem Abfall, stürben im Heilmodell mehr Mitglieder
(Konzept 08, „Ein einzelner Treffer ist noch kein Fall“, A1669); der Text der Einstellung nennt sie. Weitere 26 Regena gingen ohne Bedarf auf den Tank, weil
„Keep Regen on the tank through a pull“ ihn im Pull damit trägt.

**Abwägung im Kampf.** Die Heilzauber auf die Vorausschau sind der Preis der Heilung vor dem nächsten
unangekündigten Treffer: Die Variante, die sie seltener macht, kostet im Heilmodell bei den Voreinstellungen 2,0 gegen 1,5 Tote je
100 Kämpfe in der Leichtgruppe und 80 gegen 78 bei Treffern auf zwei bis sechs und spart 0,2 bis 3,9 Heilzauber je Kampf von 180 s über
alle Heiler (Konzept 08, „Die Schätzung prüft sich selbst“). Sicherheit der Gruppe geht vor. Der Preis war gemessen ein Zauber je 33 s Kampf, wo jeder Abfall
zählte, und beträgt mit den Gründen der Vorausschau einen je 38 s; am Mitschnitt vom
16.12.2026 fehlte Regena in der Zählung, und sie stellt die Hälfte (71 von 141).

## Heilung außerhalb des Kampfes

**Seine Vorgabe (19.11.2026):**
„bei heilungen ausserhalb des kampfes prüfen, ob dort wirklich die gesamten sprüche verbraucht werden. das wäre
kontraproduktiv. wenn kein kampf, dann eigene regeneration und ein einfacher hot sollten reichen bis zum nächsten
gegner. im loop kritisch prüfen“. *Einordnung:* Vorgabe, Anwendung seiner Regel „Das Mittel richtet sich nach der
Gefahr“ auf den Fall ohne Kampf. **Seine Meldung (05.12.2026):** „nach einem jobwechsel heilen sich heiler unter
verbrauch von vielen heilzaubern voll, obwohl dafür überhaupt kein bedarf besteht, da nicht im kampf oder nicht in
instanz. absolut überflüssige aktion“; **seine Präzisierung vom selben Tag:** „es geht nicht nur um instanzen, openworld
wäre genauso betroffen, alles wo man von gegnern angegriffen wird. aber wenn keine gefahr herrscht, dann ist eine
heilung in der gegebenen form überflüssig“. *Einordnung:* ein Defekt der Regel für Gebiete mit Gegnern und eine
Präzisierung: Wo keine Gefahr herrscht, ist jede Heilung überflüssig.

**Was gilt** (A915, A1010; zentral in `BasicCheck` („BasicCheck:OutOfCombatHeal“), ohne eine Zeile in den Rotationen;
außerhalb des Kampfes heißt: die Bedingung des Spiels ist aus (`DataCenter.InCombat`), und kein Gegner zielt auf ein Gruppenmitglied
oder wirkt auf eines (`DataCenter.PartyFights`, A1651); nicht in PvP, Grund in
Konzept 25, „PvP: Einschränkungen“):
- *Erkennung:* Eine Heilung im Sinn der Sperre ist jede Aktion, deren Wirktext HP wiederherstellt, Heilung über Zeit,
  eine Barriere, Regen oder weniger erlittenen Schaden nennt, erkannt am Wirktext und am Status, den die Aktion gibt.
  Eine Aktion, die auch Schaden macht (Assise), fällt nicht darunter. Assise heilt die Gruppe in der Nähe (400 Potenz)
  bei 40 s Abklingzeit (Wirktext 3571). Ohne Gegner geht sie trotzdem nicht: Sie steht hinter der Abfrage auf den Kampf. Macrocosmos
  (180 s), dessen Wirktext wie der von Pneuma (120 s) mit dem Schaden beginnt, rufen nur Abwehr und Angriff, und Pneuma braucht ein Gegnerziel.
- *In einer Ruhezone* wartet jede davon, auch der HoT; die natürliche Regeneration füllt in höchstens 30 s. Ruhezone
  heißt: das Flag des Spiels, wo der Ruhebonus gilt (`TerritoryInfo.InSanctuary`, `MapRangeFlag1.RestBonusEffective`,
  FFXIVClientStructs 296b9cb, Werkzeugquelle). Das sind Städte, Gold Saucer, Gasthäuser und Wohngebiete; dort greift
  kein Gegner an.
- *Wo Gegner angreifen können*, in Instanzen und im offenen Gebiet, geht von allen Heilungen jedes Jobs nur ein HoT, der
  als GCD ohne eigene Abklingzeit wirkt und nur MP oder nichts kostet (Regen, Aspected Benefic, Medica II und III, Aspected Helios, Helios Conjunction).
  Aspected Benefic und Medica II heilen dazu direkt (250 Potenz, xivapi, Aktionen 3595 und 133, 26.12.2026); zugelassen, weil der direkte
  Teil weder Abklingzeit noch Leiste verbraucht und seine Vorgabe den Verbrauch der „gesamten sprüche“ meint. Preis: MP
  und bei Medica II 2 s Wirkzeit für eine direkte Heilung, die die Regeneration ohnehin erledigt. Fähigkeiten mit
  Abklingzeit oder Ladungen (Benediction, Tetragrammaton, Essential Dignity, Second Wind),
  Heilungen aus einer Leiste (Lilien, Lustrate, Druochole) und direkte GCD-Heilungen (Cure II,
  Physick, Diagnosis) warten auf den Kampf. Gelehrter und Weiser heilen deshalb außerhalb des Kampfes nicht, die Pull-Pflege des Weisen ausgenommen
  („Warum nur der HoT, wo Gegner angreifen können“, *Heiler ohne solchen HoT*).
- *Beginn des Kampfes:* Das Spiel setzt den Kampfzustand je Figur. Der Tank nimmt schon Treffer, während der Heiler hinter ihm noch
  „außerhalb“ steht: in 299 Pulls des eigenen Heilers (29 Mitschnitte) im Median 0,7 s, in 120 davon mindestens 1 s, in
  42 mindestens 2,5 s (zehn über 20 s, deren Ursache nicht geklärt ist); zweimal stand
  der Tank in dieser Zeit schon bei höchstens 30 %. Zielt ein Gegner auf ein Mitglied, gilt deshalb für jede Heilung der Kampf als begonnen, auch mit
  „Heal party members out of combat“ aus. *Preis:* keiner erkannt – ohne Gegner, der auf die Gruppe zielt, ändert sich nichts.
- *Schilde und Minderungen* gehen außerhalb des Kampfes nur während eines Countdowns, vor dem Pull; Pre-Regen im
  Countdown ist ein HoT und bleibt. *Ausnahme:* die Pull-Pflege auf dem Tank (Konzept 02, „Eine Regel für alle Heiler“), solange ihre eigenen
  Bedingungen gelten – genug Gegner um den Tank, MP über der Rücklage. Sie verbraucht weder Abklingzeit noch Leiste, nur MP, und die Barriere soll den ersten
  Treffer schon auffangen; damit steht die Eukrasian Diagnosis des Weisen gleich neben Regen und Aspected Benefic, die als HoT ohnehin gehen. *Verworfen:*
  jede Barriere ohne Abklingzeit freigeben – Adloquium und Diagnosis gingen dann nach jedem Kampf auf eine Gruppe, die keiner angreift.
  *Preis:* Ein Schild auf andere als den Tank kommt vor einem Pull ohne Countdown erst mit dem Kampfbeginn.
- *Haltungen* warten nicht (A1783, `ActionTooltip.LastsUntilReuse`): Was nach seinem Wirktext bis zum erneuten Einsatz anhält („Effect ends upon reuse“), ob es schützt (Mighty Guard des Blaumagiers, 40 % weniger
  Schaden) oder Heilung verstärkt (Wisdom of the Templar), wird außerhalb des Kampfes angelegt. Es verfällt bis zum Pull nicht und gilt den ganzen Kampf. Wartete der Blaumagier als Tank damit, fehlten die 40 % beim ersten
  Treffer, und das Anlegen kostete ihn den ersten GCD im Kampf.
- *Ausnahmen:* ein Gruppenmitglied, das Schaden über Zeit trägt (`DotOnParty.AnyDot`) oder unter Doom steht – dort sinkt
  die Gesundheit auch ohne Kampf –, und das Crucible, wo die Begleiter ihre Verluste bis zum Ende tragen (Konzept 21,
  K11). Unberührt: Wiederbelebung und Esuna.
- *Wo die Regeneration abgestellt ist* (A1647; `StatusHelper.StopsRegeneration`): Trägt ein Gruppenmitglied einen Status, dessen Wirktext die
  Regeneration beendet (Auto-heal Penalty, Status 1097, „LP-Regeneration unwirksam“), geht außerhalb des Kampfes auch jede Heilung,
  die als GCD ohne eigene Abklingzeit wirkt und MP kostet: Cure II, Physick, Diagnosis, Benefic II, Medica, Vercure, Clemency.
  Der Grund der Sperre, dass 10 % je Tick ohnehin auffüllen, gilt dort nicht. Der Status liegt in seinen Mitschnitten auf Ebenen von Pilgers Pfad (71 bis 80) und in den
  Kämpfen des Crucible. Fähigkeiten mit Abklingzeit oder Ladungen und Heilungen aus einer Leiste warten weiter: Sie fehlten im nächsten Pull. *Verworfen:* die Sperre
  dort ganz aufheben – Benediktion und Lilien gingen vor dem Pull auf einen Tank, den einige Cure II ebenso füllen. *Preis:* Ein Job ohne solche Heilung
  (Nahkämpfer allein in den Tiefen Gewölben) füllt sich auch dort erst im Kampf auf; sein Second Wind heilt dann dasselbe wie davor. *Gegenthese:* Die Wirkzeit hält den
  Heiler auf, während der Tank weiterläuft – im Lauf geht weiter nur der HoT, und steht der Heiler, kostet die Heilung keinen Schaden, weil kein Gegner da ist.
- *Die Option „Heal party members out of combat“* öffnet das alles und steht ab Werk an (A1647). Seine Vorgabe nennt „eigene regeneration und ein einfacher hot“; mit der Option aus kommt auch
  der HoT nicht, und ein Mitglied ohne Regeneration bleibt tief. Die Verschwendung, gegen die sie schützte, verhindert
  die Sperre. *Preis:* MP für Regena auf ein Mitglied, das die Regeneration in 21 s ebenso füllt.
- *Spur:* je Aktion und Ort zwischen zwei Kämpfen eine Zeile „out-of-combat heal held: …“, in einer Ruhezone
  „… in a sanctuary no enemy attacks …“ (Namen in der Sprache des Clients). Je Aktion allein verschwiege sie nach einer
  Sperre im offenen Gebiet die in der Stadt (A1034).
- *Verstärker der Heilung* warten mit der Heilung, die sie verstärken (A1405): Zoe, Krasis, the Arrow, Soteria, Synastry,
  Recitation, Emergency Tactics und Mantra. Erkannt werden sie am Wirktext („healing magic potency“, „HP recovery“,
  „cure potency of“, „also recover HP“, „critical HP is restored“; Wirktexte 24300, 24317, 37024, 24294, 3612, 16542, 3586
  und 65, xivapi, 23.12.2026). Ohne die Regel ginge Krasis (60 s) oder Zoe (120 s, ab Stufe 88 90 s) zwischen zwei Rudeln auf eine
  Heilung, die selbst wartet, und fehlte im nächsten Pull. Während eines Countdowns gehen sie wie ein Schild, weil
  Recitation dort das Adloquium vor dem Pull verstärkt. In der kritischen Klasse gilt ein Verstärker nicht als
  Aktion, die ein Leben rettet (`CustomRotation.SavesALife`), weil er allein nichts heilt. *Verworfen:* eine Liste der
  Aktionen – sie veraltet mit dem nächsten Patch. *Preis:* keiner im Kampf.

**Die natürliche Regeneration** (gemessen an seinen Mitschnitten): Außerhalb des Kampfes gibt sie 10 % der maximalen LP
je 3-s-Tick – in allen 19 Mitschnitten seiner Uploads bis zum 19.11.2026, in Städten, im Gebiet, im Dungeon (Tam-Tara),
im Raid (M2) und in Pilgers Pfad (Ebenen 71 bis 100), zuerst gemessen am Weißmagier vom 25. und 26.10.2026. Von 30 % auf
voll sind das 21 s, eine übliche Pause zwischen zwei Rudeln. Im Kampf gibt sie 1 % je Tick, abgerundet: Zeile 39 der
Mitschnitte vom 25. und 26.10.2026 (Paare ohne andere Wirkung dazwischen) und vom 04.11.2026 (Toto-Rak, zehnmal von
zehn: 912 → +9, 1013 → +10, 804 → +8). Eine Spielquelle dazu ist nicht gesucht; die Werte stehen auf der Messung.

**Warum nur der HoT, wo Gegner angreifen können** (A915).
- *Was seine Mitschnitte zeigen (Heilungen auf Verbündete ohne Gegneraktion 5 s davor und 3 s danach):* Regen 24-mal
  (19-mal auf volle Ziele), Divine Benison 5, Afflatus laetitiae 4, Asylum 2; Benediction, Tetragrammaton, Assise und
  Presence of Mind nie. Die übrigen Fälle ohne Kampf laut ACT lagen vor dem Pull (Pre-Regen im Countdown, Eröffnung) oder
  im letzten GCD vor dem Kampfende – RSR schrieb „combat started“ 0,1 s nach ihnen. *Ergebnis:* Die ganzen Sprüche
  verbrauchte RSR außerhalb des Kampfes nicht; möglich war es, sobald „Heal party members out of combat“ an ist, weil
  dann dieselben Schwellen wie im Kampf gelten, ohne Rücksicht auf Abklingzeit und Leiste.
- *Optionen:* (0) außerhalb des Kampfes dieselben Heilungen wie im Kampf. (A) außerhalb des Kampfes nur GCDs mit MP oder ohne Kosten, ohne eigene Abklingzeit
  (direkte Heilung und HoT). (B) wie A, aber nur der HoT – seine Vorgabe. (C) gar nichts, die Regeneration allein.
- *Abwägung im Kampf:* Eine Abklingzeit außerhalb des Kampfes fehlt im nächsten Pull, wo der Tank den Schaden der Rudel
  nimmt; Lilien füllen sich nur im Kampf nach. (A) spart beides, gibt aber MP für Heilung aus, die die Regeneration in
  Sekunden erledigt. (B) nimmt das Ende der Regeneration vorweg, wo jemand tief steht und der nächste Pull sofort
  kommt: Ein HoT läuft in den Pull hinein und heilt dort weiter. (C) lässt einen Tank, den der Pull bei 30 % trifft,
  ohne diese Hilfe. (B) überwiegt.
- *Verworfen: Heiler ohne solchen HoT* (seine Frage, 19.11.2026:
  „was ist mit heilern, die keine hots haben? gibt es die überhaupt?“): Gelehrter und Weiser. Ihre HoTs sind Fähigkeiten
  mit Abklingzeit oder Leiste (Whispering Dawn, Sacred Soil; Physis II, Kerachole), ihre GCD-Heilungen
  heilen direkt (Physick, Diagnosis, Prognosis) oder legen Schilde (Adloquium, Succor, die eukratischen). Außerhalb des
  Kampfes heilen sie deshalb nicht; die Regeneration macht in höchstens 30 s voll. Addersgall lädt nach dem Wirktext
  seiner Eigenschaft (xivapi Trait 370) auch außerhalb des Kampfes; an der Kappe von drei Stapeln steht die Uhr.
  Druochole und Kerachole warten dort trotzdem (A1650): Druochole gäbe 700 MP, die Regeneration ohne Kampf 600 je 3-s-Tick (gemessen in 29 Mitschnitten, 934 Ticks) und dazu 10 % LP; der
  Einsatz sparte rund 3,5 s, und kommt der nächste Pull binnen 20 s, fehlt der Stapel. Erwogen und verworfen: für sie die
  direkte GCD-Heilung mit MP freigeben. Sie kürzt nur ein bis zwei Ticks des Wartens, und anders als ein HoT heilt sie
  nicht in den nächsten Pull hinein; zieht der Tank sofort weiter, gilt ab dem Pull die volle Heilung, und die gesparten
  Abklingzeiten stehen bereit. *Preis:* die erste Heilung höchstens einen GCD später. Die Fee des Gelehrten heilt mit
  Embrace von sich aus; das ist keine Aktion des Spielers und bleibt unberührt.
- *Falsifikation:* (1) *Kein Defekt:* RSR verbrauchte in seinen Mitschnitten nichts Teures ohne Kampf. Gilt nur, weil
  die Gruppe meist voll aus dem Kampf kam; der Code erlaubte es (Option „Heal party members out of combat“). (2) *Option
  falsch – der Tank zieht sofort weiter:* Dann beginnt der nächste Kampf bei tiefer Gesundheit; im Kampf gelten wieder
  alle Heilungen, und die gesparten Abklingzeiten stehen bereit. *Preis:* Bei Wall-to-Wall beginnt der Pull tiefer als
  mit einer direkten Heilung davor. (3) *Ausgeliefert, und nichts ändert sich:* Ist „Heal party members out of combat“
  aus, kommt außerhalb des Kampfes ohnehin keine Heilflagge; dann ändert sich nur etwas für Heilungen, die eine
  Rotation selbst ohne Flagge wirkt. Messweg: die Spurzeile, Vorhersage `out-of-combat-heal-line-form`.

**Warum nichts in einer Ruhezone** (A1010).
- *Fehlerbild (sein Mitschnitt und seine Spur vom 05.12.2026, Build f773601bc), unter der Sperre für Gebiete mit
  Gegnern:*
  - Um 11:16:18 wechselte er im Gold Saucer auf Weißmagier. Seine LP standen danach bei 60.957 von 185.853, weil die
    Höchst-LP des neuen Jobs über den mitgebrachten LP liegen.
  - In 1,4 s wirkte RSR Regena, Refugium und Göttlicher Segen auf ihn. Benediktion, Tetragrammaton, Vita und Vitra
    warteten (Spur „out-of-combat heal held“).
  - In den Instanzen desselben Tages lag jede Aktion ohne Kampf 2 bis 3 s vor dem Kampfbeginn der Spur, also am Pull.
- *Ursache:* Die Sperre erkannte eine Heilung nur am Text „restores … HP“. 20 der 194 Aktionen der vier Heiler heilen,
  schützen oder mindern ohne diese Worte (`ActionTransient` englisch, xivapi v2, 05.12.2026):
  - Heilung über Zeit: Asylum, Sacred Soil, Kerachole, Collective Unconscious, the Ewer, Regen.
  - Schilde: Divine Benison, Divine Caress, the Spire, Haima, Panhaima.
  - Minderung: Aquaveil, Plenary Indulgence, Temperance, Sun Sign, the Bole, Expedient, Fey Illumination.
  - Verstärker der nächsten Heilung: Neutral Sect, Emergency Tactics.
- *Optionen:*
  - (0) die Sperre für Gebiete mit Gegnern überall (Erkennung nur an „restores … HP“).
  - (A) nur die Erkennung erweitern.
  - (B) wie A, dazu außerhalb einer Instanz gar nichts.
  - (B') wie A, dazu in einer Ruhezone gar nichts.
  - (C) wie B', hinter einer Einstellung.
- *Abwägung im Kampf:*
  - (A) nimmt Refugium und Göttlichen Segen weg, lässt aber Regena in der Stadt.
  - (B) ließe im offenen Gebiet nach einem Kampf auch den HoT weg, wo der nächste Gegner kommen kann. Das widerlegt seine
    Präzisierung.
  - (B') erfüllt Meldung und Präzisierung.
  - (C) trägt keinen eigenen Grund: In einer Ruhezone bringt keine dieser Aktionen etwas.
  - *Gewählt:* (B').
  
- *Falsifikation:*
  - *Kein Defekt:* Widerlegt durch seinen Mitschnitt (drei Aktionen ohne Gegner im Gold Saucer).
  - *Option falsch, ein HoT in der Stadt hilft doch:* Nur wenn danach sofort ein Kampf beginnt. In einer Ruhezone beginnt
    keiner.
  - *Tragende Annahme:* Das Flag des Spiels deckt sich mit „kein Gegner greift an“. Belegt ist seine Bedeutung
    Ruhebonus und sein Wert im Gold Saucer: Am 21.12.2026, 17:38:59, hielt die Sperre dort (Gebiet 144) sieben Heilungen
    mit der Zeile der Ruhezone (Spur). Gilt es an einem Ort nicht, wirkt RSR dort wie im offenen Gebiet:
    nur Regena. Messweg: die Spurzeile „… in a sanctuary no enemy attacks …“ nach einem Jobwechsel in der Stadt, von Hand
    gegen den Mitschnitt. Die Spur schreibt sie je Aktion und Ort einmal zwischen zwei Kämpfen; je Aktion allein
    verschwiege sie nach einer Sperre im offenen Gebiet die in der Stadt (A1034). Eine maschinelle Vorhersage trägt das
    nicht, weil die Spur nicht zeigt, ob in der Stadt eine Heilung anstand (A1034).
  - *Ausgeliefert, und nichts ändert sich – warum?* Wenn eine Rotation an `BasicCheck` vorbei wirkt. Die Sperre sitzt
    dort zentral.
  - *Messweg:* Die Spur nennt dann „out-of-combat heal held: Refugium …“ und „… Göttlicher Segen …“ (Namen in der Sprache des Clients). Im Mitschnitt steht
    nach einem Jobwechsel in einer Ruhezone keine Heilung ohne Gegner.

## Heilziele außerhalb der Gruppe: Figuren, die nur Einzelheilung besiegt

**Hinweis des Auftraggebers (03.11.2026):** „bei unreal shinryu erscheinen mehrmals in den phasen adds, welche mit
spielern getetherd sind. diese mobs kann man nicht bekämpfen, um sie zu vernichten muss man sie heilen. hier greifen
keine aoes, sondern nur direkte heilungen mit ihnen als target." Dazu sein zweiter Hinweis (03.11.2026): „die vier
mobs heißen Reiryu oder ähnlich, sind nicht rot als böse gefärbt, sondern namen sind grün und sie sind meist mit den
damagedealern getethered. einer pro spieler". Sein dritter (03.11.2026): „man muss sie voll heilen, sonst töten sie
irgendwann die getetherten spieler, sie starten mit low health, wahrscheinlich 1HP." Er nutzt BossModReborn, nicht
ffxiv_bossmod (seine Angabe, 03.11.2026).

**Die Mechanik, am Spiel geprüft.**
- *Inhalt und Figur:* Traumprüfung - Heldenlied von Shinryu (ContentFinderCondition 1118, Stufe 100, Patch 7.5). Die
  Figuren heißen Reiryu (BNpcName 6856, BNpcBase 19945 = 0x4DE9), vier je Welle.
- *Seite:* Das Spielblatt führt Reiryu im Battalion 0, dem der Spieler, und Battalion 0 ist sich selbst nicht feind
  (`IsEnemyTo[0]` falsch). Alle übrigen Figuren des Kampfes (BNpcBase 19940 bis 19947 außer 19945) stehen im
  Battalion 4, das Battalion 0 feind ist (xivapi v2, 03.11.2026). Das Spiel stellt Reiryu also auf die Seite der
  Gruppe: Angreifen lässt es sich nicht, heilen wie ein Verbündeter.
- *Ablauf:* Die vier Reiryu erscheinen, je einer leint sich an einen Spieler, meist an die Schadensausteiler (Tether 1,
  Reiryu → Spieler; das Wiki nennt alle vier Schadensausteiler, er sah „meist"), und sie wirken Drachenflug (30 s).
  Für die Erkennung trägt die Rolle des Angeleinten nichts. Sie erscheinen mit 1 LP und
  sterben, sobald sie direkt voll geheilt sind; Flächenheilung wirkt weder auf sie noch auf die Angeleinten. Läuft
  Drachenflug durch oder stirbt ein Angeleinter, fliegen sie auf: Schaden und 60 s Schaden-runter auf die ganze Gruppe
  (Wiki); ungeheilt töten sie mit der Zeit die Angeleinten (sein Hinweis). In Phase 1 einmal (Zeitleiste von
  BossModReborn: Erscheinen 214 s, Ende Drachenflug 251,5 s nach dem ersten Cast), in Phase 2 einmal je Rotation, bis
  zu zweimal. Quellen: BossModReborn, Modul `Un5Shinryu` (7a157cc vom 13.12.2026, „Reiryu spawn" bei 214,3 s; entstanden
  mit Commit 89387f4 vom 20.10.2026 aus zwei Mitschnitten des Autors), Werkzeugquelle; consolegameswiki, Seite „Shinryu's Domain (Unreal)",
  zuletzt bearbeitet am 01.07.2026, Gemeinschaftsquelle. Die Folgen des Scheiterns und Phase 2 stehen nur im Wiki.
- *Gemessen in seinem Mitschnitt* (ACT, 03.11.2026, zwei Läufe, vier Wellen, 16 Reiryu; er spielte Beschwörer, die
  beiden Heiler waren andere Spieler):
  - Jede Reiryu erscheint mit 1 von 105 448 LP (ACT-Zeile 03, BNpcBase 19945).
  - Leine und Drachenflug beginnen 7,8 bis 8,4 s nach dem Erscheinen; Drachenflug wirkt 29,7 s. Vom Erscheinen bis zum
    Ende des Zaubers bleiben also rund 38 s.
  - Die Heiler begannen 3 bis 5,5 s nach dem Erscheinen, vor der Leine. Die Reiryu, die vor der Leine voll war, leinte
    niemanden an: In jeder Welle gab es drei Leinen und drei Flüche, nicht vier. Je früher die Heilung, desto weniger
    Spieler tragen den Fluch.
  - Eine Benediction heilte eine Reiryu in einem Zug voll. Sonst brauchte jede drei Heilungen: Tetragrammaton, Afflatus
    Solace, Cure II, Druochole und Diagnosis brachten je 19 000 bis 50 000 LP.
  - Alle 16 starben 5,6 bis 27,3 s nach dem Erscheinen (ACT-Zeile 25 ohne Quelle). Kein Drachenflug lief durch, kein
    Angeleinter starb an ihnen.
  - Der Fluch endet mit dem Tod seiner Reiryu (ACT-Zeile 30).
- *Fluch des Drachen (Status 1419), den die Leine auf den Angeleinten legt:* „Fluch des Drachen verursacht schrittweise
  Schaden und LP-Regeneration ist angehalten. Regeneration wird kurzzeitig aktiv, wenn selbst eine Attacke ausgeführt
  wird." „LP-Regeneration" heißt in den deutschen Texten jede Erholung: Chaoserde (Status 1605) „Jede Form von
  LP-Regeneration ist wirkungslos", englisch „all HP recovery is nullified". Dass der Fluch auch Heilung aufhebt,
  belegt der Mitschnitt: Lux Solaris heilte die Verfluchten dreimal um 0 LP; das Wiki sagt „preventing healing“. Ob er
  auch die natürliche Regeneration im Kampf (1 % je Tick) anhält, ist für die Regel ohne Belang.

**Was RSR tut (A516).** Die Reiryu heilt jeder Heiler unter RSR, nach einem Notfall in der Gruppe und vor allem
anderen, solange kein Zeitvorrat gemessen ist; Nichtheiler springen ein, wenn die Frist ohne sie nicht reicht. Auf die Angeleinten heilt RSR nicht.
Angegriffen werden die Reiryu nicht: `ObjectHelper.IsEnemy` fragt das Spiel, ob Blizzard auf die Figur ginge
(`ActionManager.CanUseActionOnTarget`), und auf eine Figur des Battalion 0 geht er nicht.

- *Erkennung* (`HealToDefeat`, zentral für alle Jobs, je Frame nach den Zielen, nicht im PvP und nur im Kampf): eine
  Kampffigur (BattleNpc), die kein Gruppen- oder Allianzmitglied ist, kein Begleiter, kein Chocobo und kein
  NPC-Gruppenmitglied; die das Spiel nicht angreifen lässt; die lebt und unter voller Gesundheit steht; und die eines
  von zwei Zeichen trägt. Entweder stand sie beim ersten Sehen bei 1 LP, dem wenigsten, was ein Lebender hat; so erscheinen die
  Reiryu, und wer später auf 1 LP fällt, zählt nicht. Oder sie leint ein Gruppenmitglied an: Leine in ihrer eigenen Effektliste (`Vfx.Tethers`), Ziel ein
  Mitglied. Die Erkennung behält die Figur, bis sie verschwindet; ein Gebietswechsel leert sie. Liefert eine eigene
  Heilung auf sie 0 LP und hat sie seit ihrem Erscheinen keine LP gewonnen, fällt diese eine Figur heraus; tut es eine zweite derselben Art, fällt die Art
  für dieses Gebiet heraus. Diese Selbstkorrektur greift bei einer Figur, die so
  aussieht, aber keine Heilung annimmt; sie kostet höchstens zwei Heilungen. Sie hat einen Rückweg: Gewinnt eine herausgefallene Figur danach LP, nimmt sie Heilung an,
  und ihre Art kommt zurück, einmal je Gebiet – eine natürliche Regeneration könnte sonst jede Rückkehr mit einer weiteren leeren Heilung bezahlen.
- *Kandidaten:* Die Figuren stehen in einer eigenen Liste (`DataCenter.HealToDefeatTargets`), nicht in `PartyMembers`.
  Gruppenwerte, Flächenschwellen und Minderung lesen sie nicht. Nur die Zielwahl einer Einzelheilung nimmt sie auf: Die
  Aktion ist freundlich, hat ein Ziel ohne Wirkungsradius und ohne Bodenziel, gibt keinen HoT (`GrantsSingleHot`), und
  das Spiel erlaubt sie auf die Figur (`CanUseActionOnTarget` je Aktion). Damit fallen Flächenheilungen heraus (sie
  wirken nicht), Regen und die anderen HoTs, und die Schilde und Minderungen, die nur Gruppenmitglieder treffen.
- *Sein Hinweis (17.11.2026):* „auf adds keine schilde und keine area-heals. die wirken nicht, bei schilden mit
  gleichzeitiger heilung wirkt nur der heilanteil", dazu „und auch keine area-schilde". Am Spielblatt geprüft (Action,
  xivapi v2, 17.11.2026): Die folgenden Einzelschilde und Einzelminderungen der Heiler und Tanks, auch mit Heilanteil (Taurochole,
  Kongruenz), und Krasis erlauben nur Gruppenmitglieder (`CanTargetAlly` falsch): Göttlicher Segen 7432, Haima 24305, Weise Voraussicht 7434, Wasserschleier 25861,
  Exaltation 25873, Taurochole 24303, Krasis 24317, Kongruenz 16556, Protraktion 25867, Intervention 7382, Opfergabe
  25754 (deutsche Namen aus dem Spielblatt, `language=de`). Das Spiel weist sie auf eine Reiryu ab, und RSR fragt es je Aktion; keine steht unter den
  Sonderaktionen, die diese Frage überspringen. Flächenschilde und Flächenheilungen tragen einen Wirkungsradius
  (Panhaima 24311: 30, Ixochole 24299: 20, Numinosum 3613: 30) oder zielen nicht auf andere und fallen an der Bedingung „ohne
  Radius". Kandidat bleibt eine Einzelheilung, die einem Verbündeten gelten darf, auch mit Schild daneben: Adloquium
  185, Vitra 135, Benediktion 140, Tetragrammaton 3570, Afflatus solatii 16531, Essenzielle Würde 3614, Druochole 24296,
  Diagnose 24284, Revitalisierung 189, Physick 16230, Klemenz 3541, Erzvita 7514 (`CanTargetAlly` wahr). Bei Adloquium wirkt
  auf der Figur nur der Heilanteil (sein Hinweis); das genügt, denn nur er zählt für die volle Gesundheit. Aurora 16151
  darf Verbündete, gibt aber einen HoT und fällt an `GrantsSingleHot`.
- *Flaggen:* Steht eine Figur, setzt `StateUpdater` die Einzelheilflaggen (Fähigkeit und Zauber), für Heiler immer, für
  Nichtheiler nur unter „Help heal figures only healing defeats as a non-healer" (ab Werk an) und nur, wenn die Frist
  ohne sie nicht reicht: wenn das, was die Figuren der Welle seit ihrem Beginn an LP gewonnen haben – die schon
  vollgeheilten mit allem, was ihnen fehlte –, über die Zeit seit dem Beginn der Heilungen gerechnet den Rest nicht vor
  dem Ende des Casts deckt. Ohne die Vollgeheilten fiele die Rate in dem Augenblick, in dem ein Heiler die erste Figur fertig hat
  und die zweite beginnt, und jeder Nichtheiler ließe seinen Schaden für eine Heilung fallen, die im Plan liegt (A726).
- *Rangfolge* (`FindHealTarget`):
  1. ein Mitglied in Klasse 1, das gleich stirbt;
  2. ein Mitglied in Klasse 2, nur mit gemessenem Zeitvorrat (`HealToDefeat.InTime`): Der Zauber der Figur läuft, die Rate steht fest, und sie deckt den Rest auch
     dann, wenn ein GCD davon an das Mitglied geht;
  3. die Figuren;
  4. die übrigen Klassen.

  *Warum mit Zeitvorrat Klasse 2 zuerst:* Sind mehrere Heiler auf den Figuren, reicht die Rate früh, und ein beschossener Tank unter seiner Schwelle muss nicht bis zu 30 s warten. Heilt einer
  allein, etwa in einer Gruppe von vier, hat er für vier Figuren 28 bis 31 s Arbeit in 38 s, also rund drei GCDs übrig; genau die bekommt der Tank, danach stehen die Figuren wieder vorn. Die Regel
  nimmt nicht an, was der andere Heiler tut, sie misst es an der Rate, und braucht deshalb keine Gruppengröße. Vor dem
  Zauber gehen die Figuren in jedem Fall vor, weil eine, die vor ihrer Leine voll ist,
  niemanden verflucht.
  *Preis:* Eine Heilung auf den Tank verlängert den Fluch eines Angeleinten um einen GCD.

  Unter den Figuren geht zuerst die, die ein Mitglied anleint, das selbst nicht mehr heilbar ist und am tiefsten
  steht: Den Verfluchten rettet nur der Tod seiner Reiryu. Sonst geht die mit dem höchsten Anteil zuerst, damit eine
  nach der anderen fertig wird; jede fertige beendet einen Fluch oder verhindert ihn. Die Schranke `healRatio` gilt für
  Figuren nicht: Eine Reiryu bei 94 % braucht die letzte Heilung so dringend wie die erste, sonst läuft Drachenflug aus.
- *Benediktion und die letzte Ladung Essenzielle Würde* gehen auf eine Figur, sobald die Heilungen hinter der Frist liegen (`HealToDefeat.Behind`), und auf die, der am meisten fehlt. Das ist dieselbe
  Bindung an die Gefahr wie bei einem Mitglied („Das Mittel richtet sich nach der Gefahr, nicht nach dem
  Gesundheitsstand“): Läuft Drachenflug aus, trifft er alle acht. Eine Benediktion ersetzt drei bis
  vier Heilungen, rund 8 bis 10 s. Liegen die Heilungen in der Frist, bleibt sie für die Gruppe bereit. Die Figur mit dem höchsten Anteil wäre hier das falsche Ziel, weil ihr am wenigsten fehlt.
  Den letzten Ausweg der beiden anderen Heiler (Weise Voraussicht, Taurochole) erlaubt das Spiel nur auf Gruppenmitglieder.
  Gerechnet am Mitschnitt: Jede Reiryu braucht für sich 105 447 LP, bei 31 000 bis 45 000 LP je Heilung (Afflatus
  Solace, Tetragrammaton, Cure II) also 3 bis 4 Heilungen, für vier 12 bis 16. Mit großen Heilungen ist ein Weißmagier
  allein nach rund 28 bis 31 s fertig, mit kleinen nach 37 bis 41 s, an oder über der Frist von rund 38 s; allein reicht
  er nur knapp, die Frist für Nichtheiler und der Mitheiler decken den Rest. Mit Benediction schaffte es der Weißmagier
  seiner Gruppe in 17 bis 23 s. *Preis:* Nach einem Fehlalarm der Frist fehlt sie der Gruppe 180 s; ein Urteil fällt deshalb erst, wenn der erste Gewinn oder der Zauber einen GCD alt ist.
- *Frist für Nichtheiler* (`HealToDefeat.Behind`): Läuft auf einer Figur ein Zauber, ist seine Restzeit die Frist
  (Drachenflug 29,7 s). Der Bedarf ist die Summe der fehlenden LP. Die Rate ist die Summe der gewonnenen LP aller
  Figuren, geteilt durch die Zeit seit dem Beginn der Heilungen: einen GCD vor dem ersten LP-Gewinn, denn so lange lief
  die erste Heilung schon. Sie folgt den tatsächlichen Heilern; die Sekunden zwischen Erscheinen und erster Heilung
  (gemessen 3 bis 5,5 s) zählen nicht als Heilzeit, sonst stünde die Rate zu tief. Geurteilt wird frühestens einen GCD
  nach dem ersten Gewinn, damit nicht eine einzelne Heilung die Rate setzt; hat noch niemand geheilt, erst wenn der
  Zauber einen GCD läuft, denn vorher hatten die Heiler im Zauber keinen Zug (A1608). Reicht Rate mal
  Frist nicht für den Bedarf, springen Nichtheiler ein: Rotmagier mit Vercure, Paladin mit Clemency, Beschwörer mit
  Physick. Ihre Job-Schalter für Heilungen („Use GCDs to heal“, Healbot, Prevent heal) gelten dann nicht, ebenso wenig „Use GCDs to heal“ eines
  Heilers: Eine verpasste Frist trifft alle acht, und das ist dieselbe Lage, in der jede strategische Rückhaltung einer Heilung weicht – die Heiler
  kommen nicht nach (`HoldPartyHeal`, A1774). Vor dem ersten Zauber gibt es
  keine Frist, und die Nichtheiler warten; die Heiler heilen ab dem Erscheinen. Trägt der Helfer
  selbst einen Status, unter dem ihn keine Heilung erreicht (Fluch des Drachen), hilft er nur, solange seine
  vorausberechnete Gesundheit über der Einzelheilschwelle für Zauber liegt (`HealthSingleSpell`). Darunter greift er an:
  Nach dem Statustext (1419) stellen ihm nur eigene Angriffe LP wieder her. Steht er wieder darüber, hilft er weiter
  (A1608). Ihn ganz auszunehmen, ließe in der Welle meist drei von vier Schadensausteilern ausfallen, gerade die, deren
  Fluch nur mit der Reiryu endet.
- *Die Angeleinten:* Fluch des Drachen (1419) und Chaoserde (1605) stehen in `StatusHelper.HealingIneffectiveStatus`.
  Beleg im Mitschnitt: Lux Solaris heilte die Verfluchten dreimal um 0 LP. Wer einen davon trägt, ist kein Ziel einer
  Einzelheilung, zählt nicht für die Einzelheilflaggen (`TryHealSingleThreshold`) und nicht für eine Flächenheilung um
  den Wirkenden, und in den Gruppenmitteln der Flächenschwellen zählt er als voll („Heilung, die nur geschwächt ankommt“,
  A1609): Eine Flächenheilung seinetwegen verpufft. Praktisch ändert das hier wenig, weil die Verfluchten sich durch
  Lebensraub hoch hielten (sein Beschwörer 88 000 bis 112 650 von 112 650 LP).
- *Unabhängig von BossModReborn:* Erkennung, Frist und Rangfolge lesen nur das Spiel. BossModReborn zeigt „Heal Reiryu
  to full before the cast ends", färbt die Reiryu und sperrt sie für seine eigene KI als Angriffsziel
  (`AIHints.Enemy.PriorityForbidden`); heilen tut es nicht.
- *Messmittel* (`DefenseTrace.log`):
  - eine Zeile je erkannter Figur mit Name, Art, LP und Zeichen;
  - eine Zeile, wenn Nichtheiler einspringen, mit Frist, Bedarf und Rate;
  - eine Zeile, wenn die letzte einer Welle fort ist: Zahl, Dauer, wie oft RSR geheilt hat und welche ungeheilt
    verschwand.

**Bilanz im Kampf.** Besser: Spielt er Heiler, heilt RSR die Reiryu ab dem Erscheinen. Eine, die vor ihrer Leine voll
ist, verflucht niemanden. Ohne die Regel blieb das am menschlichen Mitheiler, und allein schafft der es knapp. Spielt
er Schadensausteiler, kostet die Regel nichts, solange die Heiler in der Frist liegen. Schlechter: Solange Reiryu
stehen, warten Mitglieder der Klasse 3 bis zu 38 s auf die
Heilungen dieses Heilers, ein beschossener Tank der Klasse 2 so lange, bis der Zeitvorrat gemessen ist, also mindestens
bis zum Zauber (rund 8 s) und bei Rückstand bis zum Ende; Klasse 1 kommt weiter zuerst. Bedrohung: Eine freundliche
Figur in einem anderen Inhalt, die mit 1 LP erscheint und nicht geheilt werden soll, bekäme Heilungen; nimmt sie sie
nicht an, korrigiert die 0-LP-Regel das. Eine, deren LP das Spiel festhält, ohne 0 zu melden, bekäme sie weiter. Das
ist nicht belegt, der Preis wären Heilungen im Leeren. Überwiegt: das Bessere. Ein Scheitern trifft alle acht, und die
Angeleinten sterben (sein Hinweis).

**Ausgeschlossen:**
- *Jede freundliche Figur unter voller Gesundheit:* Das ist der Bereich des Schalters für Solo-NPCs (Upstream:
  experimentell, ab Werk aus), mit FATE-NPCs und Verbündeten in Solo-Inhalten.
- *Nur die Leine als Zeichen:* Sie kommt 8 s zu spät, und genau die frühe Heilung verhindert den Fluch.
- *Nur 1 LP als Zeichen:* Eine Figur, die RSR erst nach der ersten Heilung sieht (RSR eingeschaltet mitten in der
  Welle), bliebe unerkannt; die Leine fängt sie.
- *Die Figuren in `PartyMembers`* (der Schalter für Solo-NPCs): Vier Figuren bei 0 % verfälschten jeden Gruppenwert.
- *Klasse 2 immer vor den Figuren:* Ein Tank, der unter Beschuss immer wieder unter seine Schwelle fällt, bände einen alleinigen Heiler, bis Drachenflug ausläuft.
- *Benediktion sofort beim Erscheinen:* Sie verkürzte die Welle, fehlte aber jeder Notlage der nächsten 180 s, auch wo die Heiler ohne sie fertig werden.
- *Die Art nach einer leeren Heilung sperren:* Eine einzige Fehlmessung nähme der Gruppe die Heilungen aller weiteren Wellen im Gebiet.
- *Nichts ändern:* RSR heilte die Reiryu nicht, keine Liste führte sie; ein Scheitern trifft alle acht, und die
  Angeleinten sterben (sein Hinweis).

**Falsifikation.** Kein Defekt: widerlegt. RSR heilte die Reiryu nicht, keine Liste führte sie. Option falsch: Ohne
Zeitvorrat wartet ein beschossener Tank. Er fällt aber in Klasse 1, sobald er gleich stirbt,
und die Welle dauert höchstens 38 s; dagegen steht ein sicheres Scheitern ohne die Heilung. Mit Zeitvorrat geht er vor,
und sinkt die Rate dadurch unter den Bedarf, endet der Vorrang von selbst; da die Rate dann
noch die abgegebenen GCDs enthält, reicht der volle Einsatz danach mit Abstand. Ausgeliefert, und nichts
ändert sich, warum?
- *Die Reiryu sind kein Ziel:* Sie sind anvisierbar, die Heiler seiner Gruppe zielten auf sie.
- *Das Spiel weist die Heilung ab:* Cure II, Tetragrammaton, Afflatus Solace, Druochole und Diagnosis gingen auf sie,
  dieselbe Prüfung, die der Client für die Taste nutzt (Schluss).
- *Eine Job-Schranke auf den Anteil des Ziels hält die letzte Heilung zurück:* Essential Dignity fragt den Anteil, die
  GCD-Heilungen dahinter nicht.
- *Die Erkennung sieht 1 LP nicht,* weil eine Heilung im selben Frame landet: Dann trägt die Leine.

*Prüfgrad:* Mechanik an Spielblättern, am Quelltext von RSR, BossModReborn und ECommons, am Wiki und an seinem
Mitschnitt vom 03.11.2026 (zwei Läufe: LP, Zeiten, Heilungen, Leinen, Flüche, 0-LP-Heilungen auf Verfluchte). Im Spiel
beobachtet (Upload vom 17.11.2026, Build 6a4af80c4, zwei Läufe als Beschwörer und Schnitter, A877): die Erkennung – in
allen vier Wellen alle vier Reiryu bei 1/105 448 LP als „appeared at 1 HP" –, das Ende jeder Welle nach 14,4 bis 24,9 s
ohne eine, die ihren Zauber überdauerte, und einmal die Frist (21:47, 421 788 LP offen, 29,7 s Rest, Nichtheiler
gerufen; als Schnitter ohne Einzelheilung). Der Ruf war ein Fehlalarm: 421 788 LP sind vier ungeheilte Figuren, die Rate
stand vor der ersten Heilung bei 0, und die Welle endete ohne Hilfe. Nach der Regel der Frist (A1608) fiele an dieser
Stelle noch kein Urteil. Nicht beobachtet: der Heilerpfad – Zielwahl auf eine Reiryu und die Heilung
durch RSR –, weil er Shinryu bis zum Upload vom 17.11.2026 nicht als Heiler gespielt hat. Außerhalb des Spiels ist er
nicht ausführbar: Zielwahl und Flaggen lesen die Objekttabelle und `ActionManager` des Clients.

## Heilung, die nur geschwächt ankommt

**Geltender Stand** (A544, A1609, `HealReduction.AreaHealRatio`): Ob die Gruppe eine Flächenheilung braucht, zählt ein
Mitglied, das einen Status trägt, der die LP-Erholung senkt, mit seinem ganzen Defizit – oder gar nicht. Gar nicht zählt
es, wenn nichts Nennenswertes ankommt: bei jedem Status, unter dem es kein Heilziel ist (*Kommt nichts an*), und wenn
selbst die stärkste eigene Flächenheilung, mal dem gemessenen Durchlass, weniger brächte als ein Tick der natürlichen
Regeneration (1 % der maximalen LP). Dazwischen schließt Heilung das ganze Defizit, nur mit mehr Würfen: Ein Raidwide
bringt eine Gruppe mit halbem Durchlass auf 40 %; sie braucht doppelt so viele Flächenheilungen wie sonst, und die erste
geht so früh wie sonst. Ein mit dem Durchlass gekürztes Defizit läse 70 %, und die Heilung käme erst nach dem nächsten
Treffer. Maßstab ist die stärkste Flächenheilung, nicht die stärkste Heilung überhaupt: Benediktion heilt das ganze
Maximum, und 2 % davon lägen über einem Tick, obwohl von einer Flächenheilung nichts ankommt. Ob überhaupt geheilt
wird (`DataCenter.HPNotFull`), fragt dagegen nach jedem Mitglied, das eine Heilung annimmt (`AnyMemberToHeal`, A1672): Ist der stark
Geschwächte als Einziger verletzt, bliebe sonst auch die Einzelheilung aus, die ihm noch etwas bringt. Das Gewicht im Mittel gilt für die Gruppenmittel der Flächenschwellen (`ComputePartyHpStats`,
`ComputeForecastAreaStats`, damit auch `PartyMembersAverHP` und die übrigen Gruppenwerte für Heilungen), für die
Zahl der Mitglieder unter der Einzelschwelle, ab der eine Flächenheilung kommt (mehr als zwei), und für den Bedarf im
Radius einer Flächenheilung um den Wirkenden. Eine gezielte Flächenheilung wie Vitaga folgt der Flächenflagge. Wo
RSR die Mengen einer Flächen- und einer Einzelheilung vergleicht („Die Fläche statt der Einzelheilung, wo sie mehr
heilt“), rechnet es bei jedem Mitglied mit dem, was ankommt: Menge mal Durchlass, höchstens die fehlenden LP. Einzelheilung,
Notfallheilung und Klasse 1 bleiben, wie sie sind, solange nennenswert ankommt: Ein Mitglied, bei dem weniger ankommt,
braucht mehr Heilung, nicht später.
- *Kommt nichts an, ist das Mitglied kein Heilziel* (A1317, `HealReduction.HealingDoesNothing`): Es bliebe sonst das
  tiefste und Ziel jeder Heilung, die verpufft, während ein anderes, das Heilung annimmt, ohne sie stirbt. Nichts kommt an
  bei den Status aus `HealingIneffectiveStatus`; bei jedem, dessen Wirktext die Erholung ganz aufhebt („HP recovery/HP
  restoration … nullified“, „reduced by 100%“: „Unheilbar“ 1488 und 2398, „Heilung -“ 2978); und bei jedem anderen, unter dem selbst die stärkste eigene Heilung weniger brächte als ein Tick der
  natürlichen Regeneration im Kampf (1 % der maximalen LP). Gemessen wird der Anteil: was eine Heilung dem Träger genau eines solchen Status
  brachte, geteilt durch das, was dieselbe Aktion einem Mitglied ohne ihn bringt; der beste Anteil mal die stärkste eigene Heilung
  dieser Stufe entscheidet (A1560). Eine Heilung, die das ganze Maximum des Ziels bringt, zählt nicht als stärkste (A1777): Sie misst das Ziel, nicht die
  Heilkraft. Benediktion meldete in 385 von 385 Fällen genau das Maximum (43 Mitschnitte); mit ihr läge ein Träger mit 2 % Durchlass über dem Tick und
  bliebe das tiefste Ziel jeder Vita, von der unter 1 % ankommt. Die Menge selbst taugt nicht: Eine schwache Flächenheilung bringt auch bei halbem Durchlass unter 1 %, und
  der Träger fiele aus der Wahl für die starke, die ihn rettet. Ist die Aktion noch auf niemanden ohne den Status gefallen, gibt es kein Urteil,
  und er bleibt Ziel. Auch die Einzelheilung misst – sonst bliebe ein Status ungemessen, der nur Einzelne trifft –, nicht aber
  Heilungen, die Beiwerk eines Angriffs sind (Blutbad, Assise), weil ihre Menge vom Schaden abhängt. Kommt später mehr an,
  gilt der Träger wieder als Ziel: Jede Flächenheilung für andere misst ihn weiter.
- *Wer zwei solche Status trägt, misst keinen von beiden* (A1782), weder für den Durchlass noch für den besten Anteil: Welcher die Heilung gesenkt hat, ist nicht zu trennen. Schriebe man den gemeinsamen Durchlass beiden
  zu, lernte RSR für einen Status, der 20 % nimmt, neben einem, der fast alles nimmt, 2 %. Der nächste Träger nur des schwachen zählte für die Gruppe als geheilt, und die Flächenheilung käme für ihn zu spät.
- *Dort hilft nur Schutz* (`TankbusterHelp.OnlyProtectionHelps`, A1641): Schilde und Minderung sind keine Erholung und wirken unter jedem dieser Status. Ein angekündigter Treffer auf das Mitglied und
  jeder Flächentreffer öffnen die Abwehr ohnehin, gleich ob Heilung wirkt. Schlägt nur ein Gegner ohne Ansage auf es ein, öffnet die Einzelabwehr des Heilers, sobald es in Klasse 1
  fällt, und nimmt es als Ziel; der Weißmagier gibt ihm Göttlichen Segen, der Astrologe Exaltation, der Weise Haima. Liegt der Schild, steht das Mitglied nach seinen wirksamen LP
  meist wieder über der Linie, und der nächste Schild wartet, bis es erneut fällt.
  *Wie oft:* In 29 Mitschnitten (01.–24.12.2026) trugen 182 Mitglieder den Fluch des Drachen oder „Heilung -“, zusammen
  1 873 s; fünfmal schlug ein Gegner einen von ihnen, keiner starb. Der Fall ist selten;
  die Regel kostet nur dort etwas, wo er eintritt, und nutzt die vorhandene Einzelabwehr.
  *Falsifikation:* (1) *Kein Defekt:* Der Tank drückt seine eigene Minderung – im Fall ohne sie fällt er, und keine
  Heilung hebt ihn. (2) *Option falsch:* Der Schild fehlt beim nächsten Tankbuster; ein Tank an der
  Linie, den nichts heilt, erlebt ihn ohne Schild nicht. (3) *Es ändert sich nichts:* wo der Heiler keine Einzelabwehr
  bereit hat, und beim Gelehrten, dessen Protraktion und Weise Voraussicht vor allem heilen.
- *Der Maßstab 1 %:* Die Lücke zwischen „nichts“ und „weniger“ ist weit: Bei 2 % Durchlass bringt eine Heilung mit 40 % der
  LP 0,8 %, bei 20 % Durchlass 8 %. Ein Tick natürlicher Regeneration ist, was das Mitglied ohne jede Heilung bekommt; was
  darunter liegt, ändert nicht, ob es überlebt.
- *Verworfen:* dieselbe Rechnung wie bei der Flächenheilung (Fehl-LP mal Durchlass gegen die Schwelle) – bei halbem
  Durchlass bekäme ein Mitglied auf 30 % keine Einzelheilung mehr und stürbe; die Zahl der Heilungen bis zum Ende des
  Status – kurz vor dem Ende fiele auch eine halbe Heilung weg, die rettet; nur die Wirktexte – „Heilung -“ 2852 nennt
  keine Stärke.
- *Windurst:* Die Einzelheilung lässt Träger von 2852 dort von Anfang an aus (Upstream); das erspart die eine messende
  Heilung und bleibt.
- *Bilanz:* besser: Die Heilung geht an ein Mitglied, das sie annimmt, oder der GCD in Schaden. Schlechter: je Sitzung und
  Status geht eine Heilung verloren, die misst, und eine weitere, wenn dieselbe Aktion vorher niemanden ohne den Status heilte. Irrt die
  Messung nach unten, fehlt dem Mitglied die Heilung, bis eine Flächenheilung mehr bringt.
- *Welche Status:* Jeder, dessen Wirktext im Statusblatt sagt, dass die erhaltene Heilung sinkt oder aufgehoben ist,
  beim ersten Gebrauch aus dem Blatt gelesen – aus dem englischen, gleich welche Sprache der Client spricht. Erkannt an
  der Aussage über die erhaltene Heilung selbst: „HP recovery“, „HP recovered“, „HP restoration“, „HP restored by“ oder
  „Healing effects received“, im selben Satz gefolgt von „is/are reduced“ oder „is/are nullified“, dazu „reducing HP
  recovery“ (A1315). Das trifft 51 von 5850 Status (alle englischen Wirktexte, xivapi v2, 23.12.2026), darunter „Heilung -“
  2852 („Healing effects received are reduced.“) und „Unheilbar“ 1488 und 2398 („All HP restoration is nullified.“).
  Nicht dazu gehört, was die gewirkte Heilung senkt („potency of all HP restoration actions“), und wo „reduced“ dem
  Schaden gilt: Heiliger Quell (726, Divine Veil) und Apotropaion (792, Emergency Tactics) schlössen ihre Träger sonst
  als Bezug der Messung aus. Ohne Angabe liefert Dalamud die Sprache des Clients; mit seinem
  deutschen Client fand eine Abfrage ohne Angabe keinen Status, und die Flächenheilung zählte jeden Träger ganz (A547;
  `check_sheet_language.py` hält das in der CI). Die meisten
  Texte nennen keine Stärke (Heilung -, Infirmity, Healing Magic Down, Biolysis …); die Stärke misst RSR selbst.
- *Messung* (Effekt-Handler, je eigener Heilung auf mehrere): Was beim Träger ankommt, geteilt durch die kleinste Menge,
  die dieselbe Heilung im selben Wurf einem Mitglied ohne solchen Status brachte; je Status gemittelt über die Würfe der
  Sitzung, höchstens 1. Kritische Heilungen vergleicht sie nur mit kritischen und gewöhnliche nur mit gewöhnlichen (A1316);
  fehlt der Bezug derselben Art, misst der Wurf diesen Träger nicht. Das Kritflag liefert das Spiel je Ziel mit (Byte
  `param1`, 0x20): Gegen die gewöhnlichen Heilungen desselben Wurfs liegen 98 % der gewöhnlichen zwischen dem 0,96- und
  1,04-Fachen, die kritischen beim 1,45- bis 1,67-Fachen (27 Mitschnitte, 63 590 und 17 715 Werte, 23.12.2026). Ohne die
  Trennung läse ein Wurf, dessen einziges Bezugsmitglied kritisch getroffen wird, 0,8 Durchlass als 0,51, und der Vergleich
  der Mengen von Flächen- und Einzelheilung rechnete bei ihm mit zu wenig. Die Menge ist die
  gewirkte, nicht die am fast vollen Mitglied gekappte – sonst lägen die gewöhnlichen Werte nicht so eng –, ein voller Träger
  verfälscht also nichts. Die kleinste Menge als Bezug lässt den Durchlass im Rest der Streuung (bis 4 %) eher größer
  erscheinen, die Seite, auf der die Flächenheilung wie ohne die Regel geht. Ungemessen gilt 1, also das Verhalten ohne die Regel. Die erste Flächenheilung auf einen Träger misst also, die
  folgenden lesen.
- *Spur:* eine Zeile je Status beim ersten Messwert und wenn er sich deutlich ändert: „heal reduction: <Status> … lets
  <Anteil> of own heals through".

**Befund** (Windurst, Die dritte Etappe, 03.11.2026): Himmlischer Pfad setzte drei Mitglieder auf 10 % und legte 20 s
„Heilung -" (2852). RSR wirkte zweimal Afflatus laetitiae (16534), Resega (37010), Vitaga (131) – vier GCDs – und die Fähigkeit Assise
(3571); bei
den Getroffenen kamen je 1 bis 2 % an, gemessen rund 98 % weniger. Die Einzelheilung schloss sie schon aus (`TryHealSingleThreshold`, Ausnahme für 2852
in Windurst); die Flächenheilung zählte sie mit, weil das Mittel der vier Schwächsten bei drei Mitgliedern auf 10 % unter
jeder Schwelle liegt.

**Bilanz im Kampf.** Besser: Nach der ersten Flächenheilung zählen Träger, bei denen 2 % ankommen, nicht mehr, und die
weiteren Flächenheilungen entfallen – im Befund bis zu drei GCDs nach der messenden ersten, die in Schaden gehen, und
Assise; MP bleibt. Bei einem Durchlass, der etwas bringt, kommt die Flächenheilung so früh wie ohne den Status. Schlechter: Bei
einem Durchlass knapp über der Grenze – 5 % einer Heilung von 40 % der LP, also 2 % – geht die Flächenheilung weiter, obwohl
sie wenig bringt; das kostet einen GCD, der andere Rand kostet ein Leben. Die erste Flächenheilung auf Träger geht wie ohne die Regel (sie misst). Ein Status, der nur
Heilmagie senkt („HP recovery via healing magic is reduced.", Infirmity 172, Healing Magic Down 422), wird schwächer
gelesen, als er für Zauber ist, solange auch Fähigkeiten gemessen werden: Das Mittel über die Sitzung nähert sich dem
Durchlass der Zauber nur an. Der Träger zählt dann mit seinem Defizit, obwohl Zauber wenig bringen; die Flächenheilung
kommt etwas zu oft, die sichere Seite.

**Verworfen:** die Windurst-Ausnahme auf Flächenheilungen ausdehnen (eine Inhaltsregel für eine Lage, die überall
vorkommt); die Stärke aus dem Wirktext lesen (die meisten nennen keine); jeden Träger aus den Mitteln streichen (ein
Durchlass von 80 % ist Heilung, die er braucht); das Defizit mit dem Durchlass kürzen (es liest den Bedarf kleiner, je
weniger ankommt, wo mehr Würfe nötig sind); nichts ändern (die Flächenheilung zählte die Träger ganz; im Befund
vier GCDs und Assise, bei denen 1 bis 2 % ankamen).

**Falsifikation:** Kein Defekt – widerlegt durch die vier GCDs und Assise in Windurst. Option falsch – die stärkste
Gegenposition ist das Kritrauschen einer Flächenheilung (ein kritischer Treffer je Ziel). Sie hält nicht: Die Messung
vergleicht nur Gleiches (*Messung*). Bei 98 % Senkung ist es bedeutungslos. Ausgeliefert, und
nichts ändert sich – liefern die Spieldaten nur die gewirkte Menge, sinkt bei vollen Mitgliedern ohne Status der Nenner,
und der Durchlass wird überschätzt (sichere Richtung, es heilt wie ohne die Regel); bei einem fast vollen Träger sinkt
der Zähler, und er wird unterschätzt (unsichere Richtung, *Messung*). Melden sie eine überheilte Menge als ganze
Heilung, misst ein volles Mitglied ohne Status gleich viel wie sonst.

## Eigene Flächenheilung neben Irdischem Stern oder Makrokosmos eines anderen

**Geltender Stand:** RSR wartet mit der eigenen Flächenheilung nicht auf den Stern oder Makrokosmos eines anderen
Astrologen (A1389). Fällt die Gruppe unter die Heilschwelle, heilt es sofort; der Stern überheilt danach zum Teil.

**Gemessen** (27 Mitschnitte, eigener Job Heiler): 208 Sterne eines anderen Astrologen heilten die Gruppe, und 88 % ihrer Heilung war
Überheilung – 90 % auch dort, wo er in den fünf Sekunden davor keine Flächenheilung gab. In 57 Fällen ging eine solche
Heilung voraus, zusammen 59 Aktionen: 35-mal Afflatus Rapture, 20-mal Assize, viermal ein Heilzauber mit Mana.

**Warum kein Warten:**
- *Ersparnis:* vier Schadens-GCDs in 27 Mitschnitten, gemessen am eigenen Weißmagier. Afflatus Rapture gibt seinen Schaden über Afflatus Misery zurück,
  Assize geht ohnehin als Schaden.
- *Preis:* Die Gruppe steht länger tief, solange der Stern nicht platzt; wann der andere ihn auslöst, ist eine Annahme
  über sein Verhalten. Trifft in dieser Zeit ein Raidwide, fehlt die Heilung.
- *Heiler ohne Lilien (A1645):* An allen Heilern in 29 Mitschnitten (01.–24.12.2026, 259 Sterne) ging höchstens 2,5 s vor dem Platzen 15-mal die Flächenheilung eines anderen auf dieselben
  Mitglieder voraus: Weiser zehnmal bei 66 gemeinsamen Sternen, Gelehrter dreimal bei 15, Weißmagier zweimal bei 32, ein zweiter Astrologe nie. Die dreizehn der Barriereheiler legen einen
  Schild, der dem nächsten Treffer gilt und den der Stern nicht ersetzt. Es bleiben zwei GCDs in 29 Mitschnitten.
- *Gegenposition:* Ein Stern, der binnen eines GCDs von selbst platzt, ist keine Annahme mehr. Dort brächte Warten je Fall einen GCD; die Zahlen darüber sind die Obergrenze, weil sie
  auch die von Hand ausgelösten Sterne enthalten. Dafür trüge jede Flächenheilung eine weitere Bedingung, die bei einem Raidwide in dieser Sekunde eine Heilung zurückhielte.

**Umfang:** Die elf ausgelösten Mikrokosmen melden ihre Heilung nicht im gelesenen Aktionseffekt; ihre Überheilung ist
unbelegt. Makrokosmos heilt nach dem erlittenen Schaden; die Bilanz oben ändert er nicht, weil das Warten dieselbe
Annahme über den anderen bräuchte.

## Einen Heilzauber abbrechen, den andere überflüssig gemacht haben

**Geltender Stand** („Stop GCD heals once the target is above the threshold (Experimental)", ab Werk
aus; `CancelCastUpdater.ShouldStopHealing`, A332, A545). Der Text der Option nennt Heilung eines anderen Heilers: „If another healer's healing puts
the target above the healing threshold while you're casting, the cast is interrupted so you don't waste MP." Für eine Flächenheilung fügt er an: „An
area heal stops once nobody it reaches is below the threshold." Gelesen
nach seinem Zweck – kein Mana für Heilung, die ein anderer überflüssig gemacht hat – zählt jede Heilung außer der des
Spielers, seiner Objekte und der Gegner. Ein
Einzelheilzauber (`GCDSingleHeal`) bricht im Kampf ab, wenn alle fünf Bedingungen gelten. Dazu zählen auch Vitakupo
(Action 18303) des Blaumagiers und Occult Cure II (49067, 49093) der Phantomjobs, beide 1,5 s Wirkzeit und mit Mana,
und Lost Cure (20726, 2 s Wirkzeit) aus Bozja (A1296): Der Text der Option nennt keinen Job, und wer sie einschaltet, erwartet sie bei jedem Einzelheilzauber.
- Das Ziel brauchte die Heilung, als der Zauber begann – dieselbe Entscheidung wie die Heilflagge
  (`StateUpdater.NeedsSingleHealSpell`).
- Seitdem ist Heilung eines anderen auf ihm gelandet (`HealFromOthers`). Das ist zum einen eine Aktion, deren
  LP-Anstieg während des Wirkens ankam; als Quelle zählt jeder außer dem Spieler, seinen Objekten und den Gegnern, also
  ein anderer Heiler, ein NPC oder das Ziel selbst (Sturmkeil, Blutbad). Ihre Wirkung darf schon vor dem Beginn gemeldet sein, es
  zählt die Landung. Zeigt sich der Anstieg nicht binnen eines GCD nach der Meldung (gemessen kommt er nach 1,0 bis 1,5 s), nahm ihn
  ein gleichzeitiger Treffer, und die Heilung zählt nicht mehr (A1548); sonst gälte ein späterer Anstieg aus eigener Heilung als
  ihrer, und RSR bräche einen Zauber ab, den niemand überflüssig gemacht hat. Zum anderen zählt ein Tick über Zeit, während das Ziel eine Heilung über Zeit eines anderen trägt;
  nennt der Tick einen Status, den das Ziel nicht trägt (Asylum, Sacred Soil, Kardia), zählt er als der eines anderen,
  wenn ein anderes Mitglied diesen Status trägt und der Spieler keinen eigenen (A1521).
  Nicht zählen die eigene Heilung, die des eigenen Begleiters (Eos, Selene, Mondstein-Karfunkel; Blatt `Pet`, Zeilen 6,
  7, 16) und die natürliche Regeneration.
- Seine Gesundheit liegt über dem Stand bei Beginn.
- Es braucht die Heilung jetzt nicht mehr.
- Ohne die fremde Heilung bräuchte es sie noch (A1318): Dieselbe Entscheidung fällt mit der Gesundheit abzüglich dessen,
  was seit Beginn von anderen gelandet ist, höchstens des gesamten Anstiegs. Erst damit hebt, wie der Text sagt, die
  Heilung des anderen das Ziel über die Schwelle.

*Flächenheilungen* folgen denselben Bedingungen, je Mitglied gefragt (A1730). Gemeint ist ein Zauber, dessen Wirktext mit der Heilung beginnt und der
im Umkreis wirkt (Medica, Cure III, Succor, Helios, Prognosis und ihre Nachfolger); Pneuma nicht, weil er zuerst ein Angriff ist.
- *Gebraucht* heißt für ein Mitglied: unter der Schwelle für Flächenheilzauber oder unter der für Einzelheilzauber. Beide rufen die Flächenheilung (der
  Durchschnitt der Gruppe unter der einen, drei Mitglieder unter der anderen).
- *Abgebrochen* wird, wenn zu Beginn mindestens ein erreichtes Mitglied sie brauchte, jetzt keines im Umkreis sie mehr braucht und bei jedem, das sie
  brauchte, die Heilung anderer den Ausschlag gab. Ein Mitglied, das während des Wirkens verletzt in den Umkreis kommt, hält den Zauber.
- *Nicht abgebrochen* wird, solange ein Flächentreffer auf die Gruppe angekündigt ist: Dann gilt der Zauber dem Polster oder der Barriere davor.

*Die Füllheilung* folgt denselben Bedingungen (A1406); gebraucht heißt bei ihr: unter ihrer eigenen Linie oder unter der
Heilschwelle. Eine Ausnahme für sie trägt nicht:
- *Wogegen sie schützte:* Liegt ihre Linie über der Heilschwelle (ab Werk 80 %), braucht ihr Ziel nach der Schwelle allein
  keine Heilung, und ein Abbruch danach träfe jeden Zauber gleich nach dem Beginn. Die eigene Linie in der Frage nach dem
  Bedarf beseitigt das.
- *Was sie kostete:* Sie galt nicht dem Füllzauber, sondern der Zeit – bis zu einem GCD, nachdem RSR einmal nichts zu tun
  hatte. Jeder gewöhnliche Heilzauber, der nach einer solchen Lücke begann, etwa aus der Bewegung, lief zu Ende, obwohl ein
  anderer das Ziel gefüllt hatte, gegen den Text der Option.
- *Preis:* In der Pause fehlt dem Ziel das Polster des abgebrochenen Zaubers; das ist der Preis der Option bei jedem Zauber.

Zwei Ausnahmen gelten. Ein Befehl des Spielers für genau diesen Zauber bricht nicht
ab. Und ein Zauber, dessen eigene Wirkung schon eingetroffen ist, wird nicht mehr beurteilt: Der Server hat ihn
aufgelöst, ein Abbruch ändert nichts mehr. Jeder Abbruch schreibt eine Zeile ins `DefenseTrace.log` mit Ziel, Anstieg
und der abgelaufenen Wirkzeit, also dem Preis des Abbruchs. Hebt nur eigene Heilung oder die Regeneration das Ziel über
die Schwelle, schreibt der Zauber einmal „heal kept". Diese Zeile misst, wie oft ein Zauber weiterläuft, den ein Abbruch
schon bei jedem Anstieg über die Schwelle beendet hätte.

**Mechanik** (gemessen an seinem Mitschnitt vom 04.11.2026, Toto-Rak, 46 Vita):
- Der Server löst einen Zauber vor dem Ende des Wirkbalkens auf. Die Wirkung der Vita kam 0,98 s nach Beginn eines
  1,49-s-Wirkens. Ein Abbruch danach bleibt ohne Folge: Es gab keine Abbruchzeile, und die Heilung landete voll.
- Den LP-Anstieg zeigt der Client erst mit dem Ergebnis der Wirkung: bei der Vita 1,0 s nach ihr, beim Sturmkeil 1,5 s.
  Bis dahin rechnet RSR die eigene Heilung im Flug auf (`RefinedHP`); das Ziel braucht in dieser Zeit nichts mehr.
- Im Kampf hebt die natürliche Regeneration das Ziel je Servertick (3 s) um 1 % der maximalen LP, ohne Wirkung und ohne
  Tick einer Heilung, in diesem Mitschnitt zehnmal von zehn („Heilung außerhalb des Kampfes“, *Die natürliche
  Regeneration*).
- Ein Abbruch gibt den GCD frei. Nach dem Abbruch um 09:22:30 begann 0,18 s später Steinra. Verloren ist die
  abgelaufene Wirkzeit, nicht der GCD.
- Heilungen über Zeit meldet das Spiel je Ziel als einen über alle Quellen gesammelten Tick ohne Status-Id; nur Bodeneffekte (Asylum,
  Sacred Soil) kommen gesondert, mit ihrer Wirkung (cactbot LogGuide, Zeile 24, gelesen 17. und 26.12.2026;
  Werkzeugquelle). Ein gesammelter Tick zählt deshalb als fremd, wenn das Ziel eine Heilung über Zeit eines anderen
  trägt. Trägt es dazu eine eigene, zählt er trotzdem ganz. Der Tick eines eigenen Bodeneffekts ist eigene Heilung und
  zählt nicht.
- Die Selbstheilung einer Angriffsaktion steht im Wirkungspaket beim getroffenen Gegner, gekennzeichnet als „an der
  Quelle": Bit 0x80 im Byte, das ECommons `flags` nennt. Belege: BossModReborn, `ActionEffect.AtSource`, Commit
  27be42256 vom 05.11.2026 (Werkzeugquelle), und im Mitschnitt der Sturmkeil, der den Tank um 104 LP heilte. Der
  Effekt-Handler ordnet solche Heilung der Quelle zu (`Watcher.AmountsByTarget`), für fremde wie für eigene Aktionen.
  Unter einem eigenen Blutbad rechnet die Vorhersage die eigene Heilung im Flug beim Spieler auf, nicht
  beim Gegner.

**Befund** (Toto-Rak, Weißmagier, Build ad1013fb8): Bei 46 Vita standen elf Zeilen „heal stopped" im Protokoll; einen
Abbruch führte das Spiel aber nur einmal aus.
- *Zehn Fälle:* Die Vita war schon aufgelöst, ihre Wirkung 0,8 s vor der Zeile eingetroffen. Der Tick der natürlichen
  Regeneration hob die Gesundheit über den Stand bei Beginn, und die eigene, schon gemeldete Heilung nahm den Bedarf. Die
  Zeile behauptete einen Abbruch, den es nicht gab; jede dieser Vita landete voll.
- *Der eine Abbruch (09:22:30):* Der Sturmkeil des Tanks hob ihn 0,13 s nach Beginn von 66 auf 77 %. 0,18 s danach begann
  Steinra, und 3 s später endete der Kampf.

**Bilanz im Kampf.**
- *Besser:* Die Regel bricht nur ab, wenn seit Beginn Heilung eines anderen gelandet ist. Hebt ohne sie die
  Regeneration oder ein eigener Regen-Tick ein Ziel knapp unter der Schwelle darüber, läuft der Zauber weiter und heilt
  noch voll. Bräche er ab, begänne er erst eine Wirkzeit später neu. Die Spur nennt nur
  Abbrüche, die das Spiel ausführt, mit ihrem Preis.
  Hebt die Regeneration ein Ziel über die Schwelle, während ein HoT eines anderen auf ihm tickt, entscheidet, ob es ohne
  dessen Tick noch darunter läge: Trägt die fremde Heilung den Übertritt, allein oder erst zusammen mit der Regeneration,
  bricht der Zauber ab; reichte die Regeneration allein, läuft er weiter, und das Ziel bekommt sein Polster.
- *Schlechter:* Hebt Eos oder Selene das Ziel über die Schwelle, läuft der Zauber weiter, mit Überheilung und MP
  wie ohne die Option. Ein gesammelter Tick aus eigenem und fremdem HoT zählt ganz als fremd; trägt der eigene Anteil
  den Übertritt, bricht der Zauber ab, und das Ziel steht knapp über der Schwelle ohne das Polster.
- *Was die Option selbst kostet, bleibt:* Ein abgebrochener Zauber fehlt dem Ziel als Polster. Kommt ein Treffer ohne
  Vorwarnung, steht es um die Heilmenge tiefer, als wenn der Zauber gelandet wäre. Deshalb bleibt sie ab Werk aus (Grund:
  Sicherheit vor Schaden, CLAUDE.md, „Spielweise“).

**Verworfen.**
- *Abbrechen erst, wenn die Heilung zum größten Teil überheilte:* Das widerspricht dem Schwellenbegriff des Textes
  („once the target is above the threshold"). Die Sorge dahinter, ein Tick knapp über die Schwelle, ist der Preis,
  den die Bilanz nennt; in den elf gemessenen Fällen kam er nicht vor.
- *Einen Anstieg über die Regeneration hinaus verlangen* (mehr als 1 %): eine feste Zahl, und ein eigener Regen-Tick
  zählte weiter.
- *Nur die eigene Heilung im Flug ausschließen:* Dann hebt die Regeneration weiter ein Ziel knapp unter der Schwelle
  darüber. Am 04.11. ist das nicht beobachtet, möglich ist es bei jedem Zauber, in dessen Wirkzeit ein Servertick fällt.
  Der Text nennt zudem ausdrücklich Heilung eines anderen.
- *Nichts ändern:* Zehn von elf Zeilen behaupteten einen Abbruch, den das Spiel nicht ausführte, und die Regel zählte
  Regeneration und eigene Heilung als Anlass, gegen den Text der Option.

**Falsifikation.**
- *Kein Defekt:* widerlegt. Zehn von elf Zeilen behaupten einen Abbruch, den das Spiel nicht ausführte, und die Regel
  zählte, was ihr Text ausschließt.
- *Option falsch:* Die stärkste Gegenposition ist, dass die Zuordnung fremde Heilung verfehlt und die Option dann nichts
  mehr abbricht. Die Wirkung einer Aktion kommt vor ihrem Anstieg (im Mitschnitt 1,0 und 1,5 s), die Landung wird also
  gesehen. Landet fremde Heilung vor dem Beginn, ist sie im Stand bei Beginn enthalten. Die Selbstheilung trägt ihre
  Kennung im Mitschnitt (Sturmkeil). Einen Tick über Zeit sieht RSR (`DotOnParty`).
- *Ausgeliefert, und nichts ändert sich:* An den elf Fällen ändert sich im Kampf fast nichts, denn zehn waren ohne
  Wirkung. Was sich ändert, ist die Spur, und es bleibt der seltene Fall der Regeneration über die Schwelle. Wie oft
  dieser Fall eintritt, zählt „heal kept".

## Reinigung oder Heilung



**Wer reinigt:** jeder Job mit einer Reinigung (`DataCenter.CanCleanse`, A1694): die Heiler, der Druide, der Barde, der Blaumagier, der
Beastmaster und in Kreszentia jeder Job als Phantom-Orakel. RSR sucht nur für sie ein Ziel; fehlt ein Job in der Aufzählung, geht seine
Reinigung nie.

**Wen es betrifft:** die Heiler (Weißmagier, Gelehrter, Astrologe, Weiser) und der Druide als Klasse vor dem Weißmagier:
Ihre Reinigung Esuna ist ein GCD und kostet 400 MP, sie steht also gegen eine Heilung und gegen deren Mana. Der Barde
reinigt mit Warden's Paean, einer Fähigkeit ohne Mana, die keinem GCD den Platz nimmt; für ihn gelten die Gründe dieses
Abschnitts nicht, nur die Dringlichkeit eines Zustands, der innerhalb von zwei GCDs abläuft (Konzept 18,
„Tarnung: Zufallsverzögerungen“). Der Blaumagier reinigt mit Exuviation, einem Zauber (GCD, 200 MP), der alle in der
Nähe heilt (50 Potenz, 300 unter Aetheric Mimicry: Healer) und bei jedem einen schädlichen Effekt entfernt (xivapi v2,
Action 18318, 17.12.2026). Ohne Aetheric Mimicry: Healer gelten für ihn die Gründe dieses Abschnitts wie für die Heiler,
weil 50 Potenz keine Heilung ersetzen; mit ihr ist Exuviation eine Gruppenheilung, die nebenbei reinigt, und steht unter
den Heilregeln. Exuviation wirkt um ihn, 6 Yalm weit: RSR wirkt sie als Reinigung nur, wenn das Mitglied, dem sie gilt, darin steht –
sonst liefe sie ins Leere und begänne danach von vorn.

*Beastmaster:* Scouring Ash (44903) ist eine Fähigkeit auf ein Mitglied in 30 Yalm, unter Ash Kinship; nimmt sie einen Zustand, heilt sie
10 % und bringt 100 TP (xivapi v2, 31.12.2026). Sie kostet keinen GCD und keine Heilung; für sie gilt dasselbe wie für den Barden.

*Phantom-Orakel:* Recuperation (41641) reinigt nicht sofort. Sie legt 20 s einen Status auf ein Mitglied, und erst sein Ende nimmt ihm und
den Umstehenden je einen Zustand; fehlt dann einer, wartet sie noch 3 s auf einen. Sie teilt ihre Abklingzeit von 30 s mit Phantom Doom
(xivapi v2, 31.12.2026). RSR gibt sie deshalb nur, wenn ein Zustand des Ziels länger läuft als ihre 20 s und der eigene Job nicht selbst
reinigt: Ein Heiler nähme denselben Zustand mit dem nächsten GCD, und die Recuperation liefe leer. Schon die Wahl des Mitglieds geht nur über
solche Zustände, sonst verdeckte ein Näherer mit einem kurzen den Entfernteren mit einem langen, und niemand bekäme sie. *Preis:* ein Phantom Doom später.

**Fremde Reinigung zählt (A1644).** Esuna hat keine Wirkzeit (xivapi v2, Action 7568, 31.12.2026: 0; in 29 Mitschnitten vom 01.–24.12.2026 kein
Wirkbeginn auf 284 Einsätze); ein Wirkbalken kündigt die fremde also nicht an. Zwischen ihrem Effekt und dem Verschwinden des Zustands vergeht aber
im Mittel 1 s, und zwölfmal warf in dieser Zeit ein zweiter Heiler auf dasselbe Mitglied – ein GCD und 400 MP für nichts, wenn es nur einen Zustand trug. RSR liest den
Effekt fremder Reinigungen – jeder Aktion, deren Wirktext eine nennt: Esuna, Warden's Paean, Exuviation, Scouring Ash (A1861) – und überlässt ihnen so viele Zustände, bis sie weg sind, höchstens einen GCD lang (`CleanseByOthers`); die eigene
Esuna nimmt, was danach übrig bleibt. *Nicht zu verhindern:* zwei Heiler, die im selben Augenblick drücken.

**BossModReborns Reinigungsliste bringt nichts dazu (A1702).** `Hints.GetCleanseTargets` nennt in acht Modulen (7.5.8.40, alle gelesen) Mitglieder mit
Doom (dreimal), Paralysis (zweimal), Heavy, Burns oder Poison und in einem Quest-Kampf eine Begleiterin. Doom geht hier ohnehin vor jede Heilung, die
übrigen führt die Tabelle unten. Sie wegen der Meldung vor eine Heilung zu ziehen kostete einen GCD Heilung für Zustände, die niemanden töten. RSR liest sie nicht.

**Was gilt (A565):** Eine Reinigung geht nur dann vor jeder Heilung, wenn sie selbst ein Leben rettet. Alles andere
reinigt RSR erst, wenn weder Heilung noch Abwehr ansteht; ein Zustand, der beim Ablauf in einen schlimmeren umschlägt,
wartet darauf nicht (A574). Die Rücklage der Wiederbelebung gilt für alles außer einem Zustand, der am Ende tötet. Fünf Arten reinigbarer Zustände, jede an den
eigenen Daten des Spiels erkannt:

| Art | Erkannt an | Beispiele (Standardliste) | Wann RSR reinigt |
|---|---|---|---|
| **tötet am Ende** | Wirktext mit „death" (Doom) oder „KO" (Necrosis 2965, Throttle 700; xivapi, 05.11.2026), für jede Rolle, die reinigt (A1677) | Doom (910, 3364, 4594), Necrosis (2965) | vor jeder Heilung – sie rettet ein Leben; nur der Heilung eines Mitglieds der kritischen Klasse weicht sie, solange danach noch Zeit für jede tödliche Reinigung bleibt (A1365) |
| **schlägt beim Ablauf um** (A574) | Wirktext nennt, was beim Ablauf oder ohne Reinigung folgt: „When this effect expires …", „… when effect expires", „If not cured …", „… before it detonates" (xivapi, 05.11.2026) | Freezing 2251 (dann Deep Freeze), Half-asleep 3022 (dann Sleep), Nymian Plague 785 (Verwandlung), Aetherochemical Bomb 723 (detoniert) | vor jeder Heilung, solange kein Mitglied in der kritischen Klasse steht – dessen Heilung rettet jetzt ein Leben, die Reinigung erst beim Ablauf; läuft er innerhalb von zwei GCDs ab, ohne die eingestellte Reinigungsverzögerung (Konzept 18, „Tarnung: Zufallsverzögerungen“), der kritischen Klasse weicht er weiter; die Rücklage der Wiederbelebung bleibt |
| **Schaden über Zeit** | Wirktext „damage over time" (derselbe Erkenner wie Konzept 08, „Schaden über Zeit: HoT gegen DoT“) | Bleeding (273), Poison (2104), Concussion (3521) | liegt er, solange ein Gegner in Reichweite ist, auf mehr als einem Mitglied und antwortet der Gruppen-HoT des Jobs rechtzeitig („Wann der Gruppen-HoT des Jobs die Reinigung ersetzt“), nie – dann antwortet die Heilung über Zeit für die Gruppe (Weißmagier, Astrologe: Konzept 08, „Schaden über Zeit: HoT gegen DoT“; Gelehrter, Weiser: ihre Fähigkeiten über die Heilschwellen); auf einem einzigen Mitglied, ohne Gegner in Reichweite oder ohne rechtzeitigen Gruppen-HoT wie die übrigen |
| **hält an Ort und Stelle** (A1642) | Wirktext sagt, dass der Träger nichts tun kann, ohne „sometimes“ und ohne Schlaf | Petrification 1511, Stun, Deep Freeze 3219, Terror 3942, Concussion 997 | im Kampf bei jeder Rolle wie die zweite Art, nach dieser: vor jeder Heilung, solange kein Mitglied in der kritischen Klasse steht und nach der Reinigung noch mindestens ein GCD des Zustands bliebe („Festgesetzt vor dem nächsten Angriff“) |
| **übrige** | alles andere auf der Liste „Dispellable debuffs" | Sleep, Silence, Paralysis, Bind, Slow (561 u. a.), Blind | am angegriffenen Tank nach „Kontrollverlust am Tank“, sonst nur ohne Heil- und Abwehranlass und nur mit Mana über der Rücklage der Wiederbelebung |

*Was keine Reinigung nimmt, nimmt volle Heilung (A573, A1396):* Sagt der englische Wirktext „Effect dissipates once fully
healed", endet der Zustand erst bei vollen LP und ist nicht reinigbar (`CanDispel` nein). Dasselbe gilt für True Walking
Dead 2303, das endet, sobald die Heilung insgesamt die maximalen LP erreicht („dissipates upon being healed by an amount
that totals your maximum HP“): Der Krieger des Lichts legt es auf alle, im Extrem mit 1 LP und 12 s (Suchtreffer
consolegameswiki, 23.12.2026, nur als Zusammenfassung gelesen). Fällt dazwischen Schaden, sind volle LP nicht das Maß,
sondern der Status: Geheilt wird, bis er weg ist, auch bei vollen LP. RSR heilt den Träger, als
stünde er bei 1 %, solange er den Zustand trägt (`DoomNeedHealing`: Gesundheitsanteil 0,01, Heilflaggen; ab zwei Trägern
die Flächenheilung). Bei Nahkämpfern und physischen Fernkämpfern, die ihn selbst tragen, geht Second Wind sofort. Das
gilt für Upstreams Liste Doom 1769 und 5473 und für jeden Zustand mit diesem Text: auch Gradual Petrification 1628 (wird zu Stein) und
Accretion 1604 (senkt jede Heilung; xivapi v2, 05.11.2026). Die 1 % sind ein Ersatzwert und beantworten nur, wer Heilung braucht. Was misst oder
fragt, wie nah jemand dem Tod durch Schaden ist, liest die wirklichen LP (`GetActualHealthRatio`, A1773): der Gesundheitsverlauf und jede Vorhersage daraus,
die Größe der letzten Einbrüche, der überlassene HoT, was eine Flächenheilung dem Mitglied noch bringt, und jeder Schutz nach LP – Heiliger Boden, Holmgang,
Meteoritenfall, Totenerweckung, Schwärzeste Nacht, Intervention, `Cover`. Sonst liest der Verlauf den Ersatzwert als Absturz von 90 % auf 1 %: Der Träger
gilt nach rund drei Sekunden als fallend, die Vollheilung geht sofort statt am Ende, und er steht in der kritischen Klasse vor einem Mitglied mit wirklichen 8 %;
ein Tank verbraucht seine Unverwundbarkeit gegen einen Zustand, den sie nicht löst. Daedalus 74659a6 führt dieselbe Regel als Liste („Doomed
(it clears only at 100%)"; ein Spieler starb zweimal bei 83 bis 85 % an seinem Verhängnis, während der Heiler Schaden
wirkte). Seine Liste nennt dazu Doom 910 und 2976: 910 ist reinigbar (erste Art der Tabelle), für 2976 sagt das Blatt nichts
dergleichen – unbelegt, darum ohne Regel.

*Keine Restzeit, unter der ein Verhängnis harmlos wird (A1677):* Barde und Blaumagier reinigen neben laufender Heilung oder Abwehr nur, was
`IsDangerous` nennt. Eine Grenze von 3 s dort ließe ein Mitglied mit Verhängnis fallen, das die Reinigung noch erreicht: Ob sie rechtzeitig ankommt, fragt
bereits `CanDispel` (1 s nach dem nächsten freien GCD). Darunter ist sie ohnehin zu spät, darüber rettet sie. Der Wirktext statt des Symbols erfasst
dort auch Necrosis und Throttle.

*Warum die zweite Art (A574):* Daedalus 74659a6 im Feld:
„Many dungeon/trial/raid 'cleanse or wipe' mechanics use a unique debuff the bot doesn't have hardcoded, so they could
be missed" – Daedalus hob unbekannte reinigbare Zustände deshalb an. Upstreams Liste führt keinen der vier, und
`IsDangerous` greift nur bei mehr als 20 s Restzeit, mehr als zwei Stapeln, einem Eintrag der Liste gefährlicher
Zustände oder einem Zustand, der am Ende tötet; ohne die zweite Art lägen sie also hinter jeder Heilung (A565), auch
kurz vor dem Umschlagen. Ein Spieler im Deep Freeze oder im Sleep kann nicht ausweichen und nichts drücken; was danach
trifft, trifft ihn voll. Die Reinigung kostet einen GCD Heilung für jemanden, der nicht in der kritischen Klasse steht –
sein Abstand zum Tod ist größer als ein GCD.

*Tödliches gegen die kritische Klasse:* Dieselbe Begründung gilt für einen Zustand, der am Ende tötet: Auch seine
Reinigung rettet erst beim Ablauf, die Heilung eines Mitglieds der kritischen Klasse jetzt. Verhängnis mit 12 s Restzeit
auf einem Mitglied, ein anderes nach einem Raidwide in der kritischen Klasse: RSR reinigt zuerst, und landet im selben
GCD der nächste Treffer, stirbt das zweite, obwohl die Reinigung einen GCD später noch rechtzeitig gekommen wäre.
**Was gilt (A1365):** Der Zustand, der am Ende tötet, weicht dieser Heilung, solange die Zeit für alle reicht. Tragen n Mitglieder einen, geht die
Reinigung vor, sobald der früheste vom nächsten GCD an gerechnet innerhalb von n + 1 GCDs abläuft: je Träger einer und
einer als Reserve, falls ein Wurf ausfällt. Ein Zustand ohne Restzeit gilt als gerade ablaufend und wird nie gereinigt; unter 523
reinigbaren Zuständen in 29 Mitschnitten (01.–24.12.2026) nannte jeder sein Ende.
- *Wen zuerst:* den Träger mit der kürzesten Restzeit, bei Gleichstand den nächsten. Zwei Verhängnisse mit 4 und 12 s,
  das zweite näher: Nach der Entfernung gewählt stirbt der erste.
- *Nur, wo eine Heilung oder Abwehr ansteht:* Sonst geht die Reinigung sofort; sie wiche für nichts.
- *Preis:* Eine aufgeschobene Reinigung hat nur noch einen GCD Reserve (Bewegung, Unterbrechung). Gegen einen Treffer,
  der im selben GCD tötet, überwiegt der Gewinn.
- *Falsifikation:* (1) *Kein Defekt:* Verhängnis und ein Mitglied der kritischen Klasse zugleich sind selten; tritt es
  ein, kostet die falsche Reihenfolge ein Leben, die richtige nichts. (2) *Option falsch:* Die Heilung zieht sich über
  mehrere GCDs; dann läuft die Frist ab, und die Reinigung geht vor. (3) *Ausgeliefert, und nichts ändert sich:* bei
  einem Verhängnis mit weniger als zwei GCDs Restzeit oder auf allen acht Mitgliedern, wo keine Zeit übrig ist.

Die ersten beiden Arten gelten nach Wirktext und Symbol, gleich ob der Zustand auf der Liste steht. Von den übrigen
Zuständen außerhalb der Liste reinigt der Heiler ohne „Dispel every dispellable debuff" nur die nach Upstreams Merkmal
reinigenswerten (mehr als 20 s Restzeit oder mehr als zwei Stapel), mit der Option alle; beide nach denen der Liste und
nur, wenn weder Heilung noch Abwehr ansteht, auch wenn kein Gegner in Reichweite steht. Die Option stellt keinen vor die
Heilung.

Die Rücklage ist die der Einstellung „Keep the MP a raise needs" (ab Werk an, A469); ihr Text nennt auch die Reinigung.
Die Dringlichkeit – ein Zustand, der innerhalb von zwei GCDs abläuft, geht ohne die eingestellte Verzögerung (Konzept 18,
„Tarnung: Zufallsverzögerungen“) – gilt für jeden Reiniger, auch den Barden, nur für die ersten beiden Arten: Was nicht
tötet und nicht umschlägt, endet nur.

**Wann der Gruppen-HoT des Jobs die Reinigung ersetzt (A1371).** Er muss antworten, bevor die Reinigungen fertig wären.
- *Wie viele Träger (A1643):* Beim GCD-HoT entscheidet, was weniger GCDs kostet: eine Reinigung je Träger oder ein HoT
  je begonnener HoT-Laufzeit, die der DoT noch dauert. Der HoT antwortet nur, wenn er
  mit weniger Würfen auskommt; bei Gleichstand reinigt RSR, weil zwei Esuna 800 MP kosten und den Schaden ganz nehmen, zwei Medica II 2.000 MP und nur einen Teil. Zwei Träger mit 30 s Gift: zwei
  HoTs gegen zwei Reinigungen, also Esuna. Zwei Träger mit 12 s, drei mit 30 s: HoT. 
  *Gemessen (29 Mitschnitte):* Von 29 reinigbaren DoTs auf zwei bis fünf Mitgliedern in Instanzen ticken 27 mit 4 bis 19
  % der maximalen LP, einer mit 2 %, einer mit 48 %. Ein HoT-Tick (150 Potenz) gleicht die meisten davon nicht aus; die
  Zahl der HoTs ist also die günstige Annahme für den HoT.
  Beim HoT aus einer Fähigkeit kostet die erste Antwort keinen GCD; dort bleibt die Regel unten ohne diese Rechnung.
- *Weißmagier und Astrologe* – Medica II oder III, Aspected Helios oder Helios Conjunction, auf der Stufe gelernt und
  nicht abgeschaltet: solange RSR ihn gegen den DoT wirkt. Dazu stehen „Heal over time against an enemy's damage over
  time“ (ab Werk an, Konzept 08, „Schaden über Zeit: HoT gegen DoT“) und die automatische Heilung an, und die Rotation
  erlaubt GCD-Heilungen auf die Gruppe.
- *Gelehrter und Weiser* – Whispering Dawn mit der Fee, Physis oder Physis II, Fähigkeiten mit 60 s Abklingzeit (xivapi
  v2, Action 16537, 24288): solange ihr HoT läuft, oder wenn sie bereit sind, bevor der DoT endet und bevor je Träger
  ein GCD vergangen ist. So lange bräuchten die Reinigungen.
- *Sonst* gilt der DoT wie die übrigen Zustände: Reinigung, wenn weder Heilung noch Abwehr ansteht und das Mana über
  der Rücklage der Wiederbelebung liegt.
- *Im Kampf:* Der Weiser setzt Physis II auf einen Raidwide, 25 s später liegt eine Blutung auf dreien. Physis II fehlt
  noch 35 s. Galt „gelernt“ als Antwort, tickte die Blutung auf allen dreien, bis die LP die Heilschwelle erreichten. Mit
  der Regel reinigt er sie in drei GCDs, solange niemand Heilung braucht.
- *Optionen:* „gelernt“ genügt (Nullvariante): lässt die Lage oben offen. Immer reinigen, wenn der HoT nicht sofort geht:
  kostet acht GCDs für acht Träger, obwohl der HoT nach zwei GCDs käme. „Bereit vor dem Ende des DoTs“ ohne die Frist je
  Träger: Bei 20 s DoT und 18 s Abklingzeit tickte er 18 s ohne Antwort.
- *Preis:* Eine Reinigung für einen DoT, den kurz darauf ein HoT getragen hätte, kostet einen Schadens-GCD je Träger.
- *Falsifikation:* (1) *Kein Defekt:* Die Heilschwellen fangen den DoT auf. Ja, aber erst nach dem Schaden, und mit
  Heilungen, die mehr kosten als die Reinigung zu Beginn. (2) *Option falsch:* Der DoT kommt gleich wieder, die Reinigung
  verpufft. Sie geht nur, wenn nichts anderes ansteht, und kostet dann höchstens Schaden. (3) *Ausgeliefert, und nichts
  ändert sich:* beim Weißmagier und Astrologen mit den Vorgaben ab Werk, gewollt.

**Kontrollverlust am Tank (A1366).** Hält ein Zustand einen Tank von seinen Aktionen ab, während ihn ein Gegner angreift, steht seine
Reinigung wie die zweite Art vor jeder Heilung außer der eines Mitglieds der kritischen Klasse.
- *Im Kampf:* Im großen Pull steht durchgehend ein Heilanlass. Hinter ihm wartete der Tank die ganze Betäubung oder
  Paralyse ab, ohne eine Minderung zu drücken; mit der Reinigung drückt er sie einen GCD später wieder.
- *Erkannt am Wirktext:* „unable to execute actions“, „unable to act“, „preventing the execution of actions“, „preventing
  the use of any actions“. Unter den reinigbaren Zuständen sind das Stun, Paralysis, Concussion 997 und 3513, Silence
  1347, Petrification 1511, Deep Freeze 3219, Terror 3942 und Miracle of Nature 3085 (xivapi v2, alle 5850 Zeilen des
  Statusblatts, 23.12.2026). Dazu „unable to use abilities“: Amnesia (Status 5) nimmt dem Tank die Fähigkeiten und damit
  jede Minderung (A1642). Pacification (nur Waffenfertigkeiten) und Bind (nur Bewegung) lassen ihm seine Minderungen und
  zählen nicht. Schlaf und Nightmare zählen nicht: Den Tank, den ein Gegner schlägt, weckt der nächste Treffer.
- *Gleich, ob der Zustand auf der Liste „Dispellable debuffs“ steht:* Gelesen wird der Wirktext jedes reinigbaren Zustands.
- *Nur, wenn sie ihm etwas bringt:* Nach der Reinigung bliebe vom Zustand noch mindestens ein GCD; einen kürzeren Rest
  sitzt er ab, und der GCD heilt. Eine Betäubung unter zwei GCDs bleibt deshalb ohne Reinigung.
- *Die Rücklage der Wiederbelebung bleibt,* wie bei der zweiten Art.
- *Preis:* ein GCD Heilung später für ein Mitglied unter der Heilschwelle, aber über der kritischen Linie, das einen GCD warten kann.
- *Falsifikation:* (1) *Kein Defekt:* Die Heilung trägt den Tank durch die Betäubung; im Pull kostet jede fehlende
  Minderung danach mehr Heilung als den einen GCD. (2) *Option falsch:* Paralyse und Amnesia für jedes Mitglied vorziehen – einem
  Damage Dealer fehlt nur Schaden, einem Heiler hilft der andere, und beide können laufen; diese bleiben unter den übrigen. (3) *Ausgeliefert, und
  nichts ändert sich:* bei Betäubungen unter zwei GCDs, bei nicht reinigbaren (Stun 2656) und ohne Mana über der Rücklage.

**Festgesetzt vor dem nächsten Angriff (A1642).** Wer weder handeln noch laufen kann, steht im nächsten Angriff, dem alle anderen ausweichen.
Seine Reinigung ist dann die Heilung, die er sonst einen Augenblick später braucht.
- *Gemessen:* 32 Versteinerungen (Status 1511, 8 s) auf Mitglieder in 29 Mitschnitten (01.–24.12.2026), im ersten Weg von Jeuno und im dritten von
  Windurst. Sechzehn standen bis kurz vor dem Ablauf versteinert: Fünfzehn traf 6 bis 8 s nach Beginn ein Angriff mit 5 bis 6 s Wirkzeit, dem man ausweichen
  kann (Schattenhieb, Dissoziationskette), für 32 bis 69 % der maximalen LP, im Mittel 53 %. Sechzehn kamen früher frei; keinen davon traf dieser Angriff.
- *Bilanz:* Eine Reinigung (400 MP, ein GCD) erspart im Mittel gut die Hälfte einer LP-Leiste; so viel bringt keine einzelne Heilung für denselben GCD. Sie zählt deshalb auch
  dann, wenn eine Heilung ansteht.
- *Warum nicht erst beim Wirkbalken:* Der Angriff begann rund 2 s nach der Versteinerung. Wer ihn abwartet, wirft bis zu einen GCD später, und der Zustand geht erst rund 1 s
  nach dem Wurf: Zum Hinauslaufen bleibt dann kaum Zeit.
- *Wie viele:* Die Frist begrenzt es selbst. Bei 8 s passen zwei bis drei Reinigungen hinein, danach heilt der Heiler wieder.
- *Nicht erfasst:* Schlaf – der nächste Treffer weckt zwar erst nach dem Schaden, aber 21 Fälle in denselben Mitschnitten blieben ohne Treffer. Paralyse sperrt nur
  zeitweise und lässt laufen (4 schwere Treffer in 31 Fällen). Bind hält nur die Füße: zwei Fälle, kein Treffer; trifft einen Gebundenen ein vermeidbarer Angriff, kostet das hier eine Heilung.
- *Preis:* ein GCD Heilung später für ein Mitglied unter der Heilschwelle, aber über der kritischen Linie; ohne folgenden Angriff bleibt dem Befreiten nur sein Schaden als Gewinn.
- *Falsifikation:* (1) *Kein Defekt:* Der Getroffene überlebt bei 53 % – mit voller Leiste; nach einem Raidwide nicht, und die Heilung kostet denselben GCD. (2) *Option falsch:* Den Versteinerten
  erst heilen: hebt ihn für den Treffer, den die Reinigung ganz erspart. (3) *Ausgeliefert, und nichts ändert sich:* wo kein Heilanlass ansteht (dort reinigte RSR schon), ohne Mana über
  der Rücklage und wo ein anderer Heiler schneller ist.

**Belegt am Odin-Kampf (sein Upload vom 05.11.2026, Weißmagier, stufensynchron 50, acht Mitglieder):**
Odin legt mit Einherjar (39 bis 41 % auf alle acht) Bleeding für 30 s auf jeden, mit anderen Angriffen Slow für 10 s.
Beide stehen auf Upstreams Standardliste gefährlicher Zustände (Slow seit 30.04.2023, Bleeding seit 07.01.2025; seit
24.10.2026 als eingebaute Liste), und alles auf der Liste ging vor jede Heilung (GCD-Slot 8 vor 13 und 14, Konzept 03, „B · Die Slot-Kette (identisch für jeden Job)“). RSR
warf 22-mal Esuna – 13-mal auf Bleeding, 9-mal auf Slow –, 400 MP je Wurf, zusammen 8.800 MP. Nach dem ersten
Einherjar gingen drei Reinigungen hinaus, während ein Mitglied bei 0 % Vorausschau stand; ein anderes fiel 7 s nach
Einherjar an Sanngetall bei 36 % – ob eine Heilung statt der Reinigung es gehalten hätte, zeigt der Mitschnitt nicht. Ab
39:00 lag das Mana unter 2.600, um 39:42 bei 268: zu wenig für Heilungen und, falls „Keep the MP a raise needs" (ab
Werk an) bei ihm an stand, für jeden Schadenszauber. Der Heiler stand 40:26 bis 40:48 ohne GCD; Steinra (200 MP) war mit
268 MP wirkbar, still stand er also unter der Rücklage [Schätzung: seine Stellung der Einstellung ist unbekannt].
Mit dieser Regel: keine der 13 Blutungsreinigungen (acht Mitglieder, der Gruppen-HoT antwortet), die Slow-Reinigungen
nur, solange keine Heilung ansteht und das Mana über 2.400 plus 400 liegt; mindestens 5.200 MP bleiben für
Heilungen.

**Begründung.** Seine Vorgabe („Das Mittel richtet sich nach der Gefahr, nicht nach dem Gesundheitsstand“): Oberste Priorität hat das Überleben der Gruppe, und das Mittel richtet sich nach der
Gefahr. Eine Reinigung, die kein Leben rettet, ist kein Mittel gegen die Gefahr, die gerade tötet. Sein Hinweis vom
05.11.2026: „Blutung ist eher etwas, was man mit einem HoT entgegenwirkt" – auf acht Mitgliedern kostet die Reinigung
acht GCD und 3.200 MP, ein Gruppen-HoT einen. Die Rücklage folgt A469 („die Lebenden gehen vor"): Eine Reinigung, die
kein Leben rettet, ist dort wie Schaden zu behandeln, nicht wie eine Heilung.

**Verworfen.** (a) Bleeding und Slow aus der eingebauten Liste nehmen: Die Liste bleibt seine (über „Removed" in den
Einstellungen); falsch war nicht, dass sie reinigenswert sind, sondern dass alles darauf vor jede Heilung ging. (b)
Jeden Schaden über Zeit nie reinigen: Auf einem einzigen Mitglied nimmt eine Reinigung den ganzen restlichen Schaden für
denselben GCD und dasselbe Mana wie ein HoT, der nur einen Teil heilt. (c) Die Restzeit- und Stapelregel von Upstream
(über 20 s, mehr als zwei Stapel) als Maß der Gefahr: Sie sagt nichts darüber, ob der Zustand tötet; sie bleibt nur als
Merkmal „reinigenswert" für Zustände außerhalb der Liste. (d) Nichts ändern: Alles auf der Liste geht vor jede Heilung;
am Odin-Kampf 22 Esuna für 8.800 MP, drei davon, während ein Mitglied bei 0 % Vorausschau stand.

**Gegenthesen.**
- *Ein Zustand, der nur Zeit kostet, darf hinter jeder Heilung warten.* Für den Tank, den ein Gegner angreift, gilt das
  nicht (Abschnitt „Kontrollverlust am Tank“): Seine fehlende Minderung nimmt der Gruppe mehr als ein GCD Heilung gibt.
- *Ein Schaden über Zeit auf zwei Mitgliedern, und kein Gruppen-HoT des Jobs antwortet (oder er bräuchte so viele GCDs wie die Reinigungen):* Zwei Reinigungen
  wären billiger als das Durchheilen. Widerlegt durch die Tabelle: Ohne Gruppen-HoT gilt der DoT wie die übrigen und
  wird gereinigt, sobald nichts ansteht. Ebenso ohne Gegner in Reichweite, wo kein GCD gegen Schaden steht.
- *Unter Mana-Not fällt die Reinigung einer Betäubung oder eines Schlafs bei einem anderen Mitglied weg.* Nicht
  widerlegt, Preis benannt: Die Rücklage hält das Mana, mit dem RSR dieses Mitglied wiederbelebt, falls es fällt; eine
  Betäubung endet von selbst, ein Schlaf mit dem nächsten Treffer. Wer sie dennoch gereinigt haben will, schaltet „Keep
  the MP a raise needs" aus.

## Abgrenzung zur Schildanrechnung

**Ein Schild verhindert Schaden, er stellt keine Gesundheit her.** Gesundheit und Barriere addieren sich, sie ersetzen
einander nicht: Ein vollgeheilter Tank mit Barriere ist besser geschützt als ein geschildeter mit wenig Gesundheit. Eine
laufende Barriere ist die Gelegenheit, das Polster zu vergrößern, nicht der Grund, es kleiner zu lassen. Läuft sie
ungenutzt ab, steht der Träger unverändert tief; fängt sie den Treffer, ist sie verbraucht, und er steht ebenso tief —
verändert hat sich nur die verbleibende Zeit.

Deshalb zählt eine Barriere in der **Heilschwelle** nicht, wie bei Upstream (seine Entscheidung, A85): Angerechnet
verzögerte sie die Einzelziel-Heilung um ihre Größe — bei The Blackest Night um 25 Prozentpunkte —, und beim Weißmagier
hob Divine Benison, der erste oGCD seiner Einzelziel-Heilkette, die eigene Quote über die Schwelle, sodass
Tetragrammaton liegen blieb. Für die **Reihenfolge zwischen Zielen** ist die Barriere dagegen eine zulässige Größe: Dort
wird nicht gefragt, ob geheilt wird, sondern wer zuerst; Klasse 1 ordnet nach effektiver Gesundheit, Barriere
eingerechnet.

### Schilde der Heiler: Divine Benison und Intersection

| Stelle | Stand | Wirkung ohne ihn |
|---|---|---|
| `ModifyDivineBenisonPvE` | setzt `TargetStatusProvide`, beide Ids auf der Zielseite (A37), wie die drei Geschwister `AdloquiumPvE`, `EukrasianDiagnosisPvE`, `CelestialIntersectionPvE` | Divine Benison geht auf **fremde** Ziele; mit `StatusProvide` prüfte die Doppelbelegungssperre den Spieler statt das Ziel und griff nie, und sie sperrte die Aktion ganz, sobald der Weißmagier den Schild selbst trägt |
| `StatusHelper.ShieldStatus` | führt `StatusID.Intersection` (1889) und `Intersection_4040` (A43); beide sind als „A magicked barrier is nullifying damage" ausgewiesen | der Schild eines Astrologen zählte nicht zur effektiven Gesundheit; sein Ziel erschiene verletzter, als es ist |

## Abgrenzung zur Wiederbelebung

Dieses Konzept ordnet die **Lebenden**. Wer bereits tot ist, fällt nicht unter die Gefährdung, sondern unter die
Wiederbelebung — deren Auslösung, Reihenfolge und der Spontaneitäts-Vorbehalt stehen in `11-raise-dispatch.md`. Die
beiden berühren sich beim frisch Wiederbelebten
(„Das Mittel richtet sich nach der Gefahr, nicht nach dem Gesundheitsstand“): Er wechselt in dem Moment aus dem einen
Konzept in das andere, steht nach jeder Schwelle als dringendster Fall da, und welches Mittel er bekommt, regelt
„Der letzte Ausweg“.

## Abgrenzung zur Wahl des Mittels

Dieses Konzept beantwortet, **wer** zuerst geheilt wird und **mit welcher Heilung**. Ob gegen einen angekündigten
Treffer geheilt oder stattdessen gedeckt wird — Barriere, Minderung — und in welcher Höhe, entscheidet Konzept 08,
„Die Antwort auf einen eingehenden Treffer“. Beide greifen nacheinander und nicht ineinander: erst die Antwort auf den
Treffer, dann Ziel und Heilung.

## Grenzen des Nachweises

Am Quelltext belegt (02.10.2026, für Klasse 2 am 14.10.2026): die Rangfolge samt Vorgabewerten, die
Klassenordnung, die Gleichheit der drei Werte mit `upstream/main`; mit `HealTargetByDanger` (ab Werk an) gibt es
unter Beschuss keine Umkehr im Band 40–45 % (A283); ohne die Option besteht sie, wie die Rollenschwellen es festlegen.
Der Prüfgrad der Rangfolge ist statische Selbstprüfung am Quelltext; im Spiel beobachtet ist die
Erkennung der Reiryu („Heilziele außerhalb der Gruppe: Figuren, die nur Einzelheilung besiegt“, A877).

Nicht gezählt: wie oft das Band 40–45 % mit einem gleich tief stehenden, beschossenen Heiler erreicht wird. Es entsteht
nur mit ausgeschalteter `HealTargetByDanger`, die ab Werk an ist; eine Zählung bräuchte eine Spurzeile in der Zielwahl
für eine Lage, die die Voreinstellung ausschließt. Ebenfalls nicht messbar: die tatsächliche Konfiguration des
Auftraggebers.

## Offene Punkte

Sie stehen in `TODO.md`, je Eintrag am Ende mit „Konzept 07“ und dem Titel des Abschnitts.
