# 08 · Synergie von Schadensvermeidung und Schadenserzeugung

**Leitfrage:** Womit wird auf einen eingehenden Treffer geantwortet — Heilung, Barriere oder Minderung?



## Antwort

**Zweck der Aussetzregeln des Sanctus ist die Heilbarkeit des Tanks im Rudel, und der Engpass ist die Gegnerzahl**
(seine Angabe, A90): Bei drei Gegnern trägt ein HoT; bei neun läuft der Strom jeder Fähigkeit davon. Gemessen wird der
Strom am Gesundheitsverlauf der Gruppe, nicht an der Zahl: Drei starke Gegner können den Tank töten, neun schwache nicht
(Abschnitt „Wozu die Aussetzbedingungen da sind“); seine Eckwerte sind Gegnerleistungen (300 mit einem HoT tragbar, 900
aussichtslos). Der eingehende Schaden **einschließlich Schadensreduktion und Mitigation** soll deshalb zu jedem
Zeitpunkt bestimmte Grenzwerte nicht überschreiten — und entscheidend ist nicht, wie **stark** gedrosselt wird, sondern
wie **lange**: Die Drosselung kauft die Zeit, in der der eigene Schaden die Gegnerzahl senkt.

**Fünf Vorgaben des Auftraggebers ordnen alles Weitere, und sie gelten zusammen:**

1. **Strecken statt stapeln.** Fällt alles zugleich, ist die Drosselung nach Sekunden verbraucht, und der volle Strom
   trifft eine unverändert große Gruppe („Warum die Streckung richtig ist“).
2. **Heilung vor Minderung.** Wo der Strom zu groß wird, ist zuerst zu heilen; gemindert wird, wo die Heilung nicht
   reicht. Gesichert ist beides: die Reihenfolge im selben Platz, und gegen den laufenden Strom eines Pulls wartet jede
   Minderung außer der kurzen, bis der Verlauf nach aller Heilung sie braucht
   („Der Verbraucher: vorausberechnete Gesundheit statt zweiter Mechanismus“, Absatz
   „Heilung vor Minderung gilt im selben Platz“).
3. **Die Barriere zählt im Zähler, nicht im Nenner:** Sie drosselt nichts, bewertet aber, ob der Träger überlebt und ob
   genug Zeit zum Heilen bleibt (Absatz „Eine Barriere gehört in den Zähler, nicht in den Nenner“).
4. **Ausgesetzt wird nur bei Stunbarkeit:** Ist alles im Wirkbereich immun, kostet das Aussetzen nur den Flächenzauber
   (A90; „Wozu die Aussetzbedingungen da sind“).
5. **Das Mittel wird nach der Größe des Treffers gewählt, nicht nach seiner Verfügbarkeit.** Gesucht ist Deckung: Der
   Anteil des Mittels soll den Anteil des Treffers erreichen, nicht übertreffen. Reicht die Gesundheit des schwächsten
   Mitglieds nicht, geht Heilung vor; reicht auch die volle Gesundheit nicht, kommen Barriere und Minderung zusätzlich.
   Ausgeschrieben in „Die Antwort auf einen eingehenden Treffer“.

**Gewählt ist eine zentrale Bremse bei dezentraler Auslösung:** Die vorhandenen Auslöser bleiben, hinzu kommt eine
Prüfung, die *zurückhält*. Fällt sie aus, verhält sich RSR wie ohne sie.

**Gemessen werden die Gegnerseite (Betäubung samt Abnahme und Immunität, Verlangsamung) und der Gesundheitsverlauf je
Gruppenmitglied.** Die persönlichen Minderungen des Tanks gehen in die Vorausschau nicht als Tabelle ein, sondern über
diesen Verlauf: Er ist bereits netto und braucht keine Liste. Die Schätzung daraus ist **präventiv** — bei 90 %
Gesundheit und einem Verlust von rund 11 % je Sekunde meldet sie den Tod acht Sekunden im Voraus — und sie **korrigiert
sich selbst**, indem sie ihre eigene Vorhersage jede Sekunde gegen den tatsächlichen Verlauf hält. Ein externer
Beobachter ist dafür nicht nötig; die Regeln, die darauf aufsetzen, erben die Selbstkorrektur.

| Baustein | Stand |
|---|---|
| Messung: `SurveyStuns`, `SurveyHostileStatus`, `StatusHelper.StunStatus` und `SlowStatus` | umgesetzt in `CustomRotation_OtherInfo` und `StatusHelper` |
| Aussetzbedingung aus dem **Betäubungsgrund**, hinter `StretchHolyStun` (Standard an) | umgesetzt (`WHM_Reborn.ShouldStretchHolyStun`) |
| Aussetzbedingung aus dem **Mitigationsgrund** — eine fremde Minderung trägt bereits | umgesetzt (`WHM_Reborn.ShouldHoldHolyWhilePackSlowed`, Standard an) |
| **Stunbarkeit** als Bedingung über allen drei Aussetzregeln | umgesetzt (`headroom` aus `SurveyStuns`: mindestens ein Gegner im Wirkbereich kann nach allem, was der Kampf gezeigt hat, noch einmal betäubt werden, auch einer, der gerade steht; bei der Streckung laufende oder frische Betäubung aus `WHM_Reborn.LongestStunInRadius`; „Wozu die Aussetzbedingungen da sind“) |
| **Heilung vor Minderung** (Vorgabe 2) | umgesetzt: die Reihenfolge im Einschiebeplatz (Heilung vor Abwehr), dazu die Bedingung „gemindert nur, wo die Heilung nicht reicht“ für jede Minderung der Tanks im Pull außer der kurzen (`BigMitigationHeldInPull`; „Der Verbraucher: vorausberechnete Gesundheit statt zweiter Mechanismus“) |
| Aussetzbedingung als **Anteil** der verlangsamten Gegner, mit Mindestzahl | umgesetzt (`HoldHolyMinSlowedHostiles`, Standard 3) |
| **Schranke** der Aussetzregel: der Rest muss bewältigbar sein | umgesetzt und **gemessen statt gesetzt**: `AnyPartyMemberFallingWithinHealWindow`; `HoldHolyMaxHostileOutput` bleibt als optionaler Deckel, Standard 0 = aus |
| **Schadensrate je Gruppenmitglied**, netto nach allem | umgesetzt: die Gruppe steht in `RecordedHP`, `GetTTK` antwortet für sie |
| **Selbstkorrektur** der Schätzung gegen ihren eigenen Fehler | umgesetzt (`ScoreTtkForecast`, `GetCorrectedTTK`) |
| **Vorausschau** als Ersatzgröße an allen Heilentscheidungen | umgesetzt (`GetForecastSurvivingShare` und die drei davon abgeleiteten Getter), hinter `HealAheadOfDamage`, Standard an |
| Vorausschau auch in der **Flächenheilung** | umgesetzt (A182): die Flächenschwellen lesen eigene vorausberechnete Gruppenwerte (`DataCenter.ComputeForecastAreaStats`); `PartyMembersAverHP` und Geschwister bleiben unverändert, weil sie viele Leser außerhalb der Heilkette haben („Der Verbraucher: vorausberechnete Gesundheit statt zweiter Mechanismus“). Die Heilschwellen der Standardrotationen auf den Gruppendurchschnitt (Horoscope, Lady of Crowns, Holos, Pneuma, Fey Blessing und Indomitability des Gelehrten, Recitation mit Indomitability) lesen `PartyMembersForecastAverHP`, die Füllheilung („When the lowest party HP is below") das vorausberechnete Minimum und die vorausberechnete Streuung (A358) |
| Minderungen des Tanks **rechnerisch** erfassen (Vorausschau vor dem ersten Treffer) | nicht nötig (A340): Vor dem ersten Treffer gibt es keine Rate, die eine Minderung skalieren könnte; einen angekündigten, gemessenen Treffer sagt der gemessene Anteil voraus (Abschnitt „Was ein Baustein mehrfach trägt“) |
| **Derselbe Satz je Aktion trägt zwei Zwecke**: die Vorausschau (Zeile „Vorausschau als Ersatzgröße an allen Heilentscheidungen“) **und** die Wahl des Mittels nach Treffergröße (Vorgabe 5) | Sätze erzeugt (`generate_defensive_values.py`); für Flächen entscheidet die Treffergröße zwischen einem Mittel und allen (A1409, „Gestreckt wird vor kleinen Treffern, gestapelt vor großen“); die Auswahl einer Barriere nach Größe ist zurückgebaut, weil kein Job zwei Barrieren mit ausgeschriebenem Anteil zur Wahl hält (A118; „Die Antwort auf einen eingehenden Treffer“); für Tankbuster trägt sie der Tankbuster-Plan (Konzept 09, „Gemessener Tankbuster: das geringste Mittel“) |
| Restzeit der Barriere: Bei mehreren zählt sie nur, wenn auch die kürzeste bis zum Treffer hält | umgesetzt im Tankbuster-Plan (`TankbusterForecast.BarrierAt`); die Aufteilung je Status ist nicht nötig (A1522, „Der Verbraucher: vorausberechnete Gesundheit statt zweiter Mechanismus“) |
| Erhebung der übrigen Doppelnutzen-Aktionen | umgesetzt als `scan16.py`; im Tank- und Heilerprofil ein Fund, Abtausch (Lauf vom 10.09.2026 über 1457 PvE-Aktionen, A51) |
| Abtausch auch **als** Minderungswerkzeug wirken | umgesetzt (A194, A236): Abtausch im Pull für seine Verlangsamung (Konzept 02, „Identisch in allen vier“, Punkt 6) |
| Wirksamkeitsmessung im Spiel | ersetzt durch die Selbstkorrektur der Vorausschau (`ScoreTtkForecast`) |
| **Sonde der Flächenbewertung**: `DataCenter.AreaMitigationSkipped` nennt je Aktions-Id, wo die Bewertung eine Minderung verworfen hat (Listenverwaltung) | in Betrieb |
| **Ein gegnerisches Wirken stoppen** (seine Vorgaben 18.10.2026, 23.10.2026 und 27.10.2026): Heiler und Magier stoppen das Wirken eines Gegners, der kein Boss ist – beim Weißmagier mit Sanctus oder Sanctga, beim Blaumagier mit eigenen Zaubern, sonst mit Schlaf –, und speichern, was sie dabei lernen | umgesetzt (A329, A334, A427), experimentell, ab Werk an; Abschnitt „Ein gegnerisches Wirken stoppen" |
| **Schaden über Zeit: HoT gegen DoT** (sein Vorschlag vom 27.10.2026): ein GCD-HoT, sobald der gemessene DoT das Mitglied bis zu seinem Ende unter die Schwelle drückt; Gruppen-HoT ab zwei solchen Mitgliedern | gebaut als H1 mit Lernen, Option ab Werk an, im Spiel nicht beobachtet (A428–A432); Abschnitt „Schaden über Zeit: HoT gegen DoT" |

## Anforderungen und tragende Annahmen

Jede Regel dieses Konzepts, die ins Spielgeschehen eingreift, mit ihrer Herkunft, dem prüfbaren Kriterium, dem Ort im
Konzept, dem Beleg und dem Weg, auf dem eine Sitzung sie bestätigt oder widerlegt. „Umgesetzt“ heißt: Das Konzept führt
die Regel als gebaut, ohne Beobachtung im Spiel; „Modell“: an einem Rechenmodell belegt, nicht im Spiel.

*Die fünf Vorgaben der „Antwort“:*

| # | Vorgabe | prüfbares Kriterium | Ort | Beleg | Messweg |
|---|---|---|---|---|---|
| V1 | Strecken statt stapeln (A90) | nach einer Auslöseraktion ruht die übrige eigene Abwehr, bis deren Wirkung ausläuft – in der Flächenabwehr nur vor einem Treffer unter dem Anteil der größten Barriere, vor einem größeren gehen alle bereiten Mittel („Gestreckt wird vor kleinen Treffern, gestapelt vor großen“); der Weißmagier schiebt nach einem Sanctus einen anderen Zauber ein, solange dessen Betäubung noch liefe | „Die Stufen“, Zeile „Streckungsbaustein“; „Der Einschub nach dem Sanctus“ | umgesetzt; Größenordnung als Modell („Warum die Streckung richtig ist“) | `DefenseTrace.log`: „holding:“ nennt die Streckung, die hält; Einschub siehe S1 |
| V2 | Heilung vor Minderung | im selben Einschiebeplatz geht die Heilfähigkeit vor der Abwehr; unter The Blackest Night keine Minderung; im Pull geht eine Minderung außer der kurzen erst, wenn die Gesundheit nach aller Heilung innerhalb ihrer Wirkdauer unter die eingestellte Linie fiele | „Der Verbraucher: vorausberechnete Gesundheit statt zweiter Mechanismus“, Absatz „Heilung vor Minderung gilt im selben Platz“; Konzept 09, „Die Abwehr im Pull“ | umgesetzt (A1331); Modell `tank_pull_defense_model.py` | keiner; die Selbstkorrektur der Zeit bis zum Tod steuert nach |
| V3 | Die Barriere zählt im Zähler, nicht im Nenner | die Überlebensfrage rechnet die Barriere ein, die Heilschwelle nicht | Absatz „Eine Barriere gehört in den Zähler, nicht in den Nenner“ | umgesetzt | keiner |
| V4 | Ausgesetzt wird nur bei Stunbarkeit (A90) | jede Aussetzregel des Sanctus gilt nur, solange ein Gegner im Wirkbereich noch betäubt werden kann | „Die Aussetzregeln des Sanctus (Weißmagier)“ | umgesetzt; ein gerade betäubter Gegner zählt als betäubbar, solange seine Kette nicht aufgebraucht ist | keiner außer der Zeile zum Einschub (S1) |
| V5 | Das Mittel nach der Größe des Treffers, nicht nach seiner Verfügbarkeit | der Anteil des Mittels erreicht den Anteil des Treffers, ohne ihn zu übertreffen; für Flächen entscheidet die Größe zwischen einem Mittel und allen – gestreckt vor kleinen Treffern, alle bereiten Mittel vor großen (A1409); die Auswahl einer Barriere nach Größe ist zurückgebaut, weil kein Job zwei Barrieren mit ausgeschriebenem Anteil zur Wahl hält (A118); für Tankbuster trägt es der Plan des Tanks | „Die Antwort auf einen eingehenden Treffer“; Konzept 09, „Gemessener Tankbuster: das geringste Mittel“ | umgesetzt für Tankbuster | Konzept 09 |

*Die übrigen Regeln:*

| # | Vorgabe | prüfbares Kriterium | Ort | Beleg | Messweg |
|---|---|---|---|---|---|
| R1 | Universell zuerst; Sicherheit der Gruppe vor Schaden, gewichtet mit der Wahrscheinlichkeit (Spielweise) | jede strategische Rückhaltung einer Abwehr weicht bei Gefährdungsklasse 1 oder wenn ein angekündigter, gemessener Treffer ein ungeschütztes Mitglied dorthin brächte | „Die Stufen“, Zeile „Schranke“; „Woran jede Sicherheitsregel die Wahrscheinlichkeit misst“ | umgesetzt (A159) | `DefenseTrace.log`: „holding:“ nennt die Rückhaltung, die hält |
| R2 | Stufe 2 seiner Vorgabe zum Treffer: „die aktuelle hp liegt unter dem schadenswert. dann waere aber eine heilung sinnvoll bis max maxhp." | vor einem angekündigten, gemessenen Flächentreffer wird geheilt, wenn er ein ungeschütztes Mitglied mit fehlender Gesundheit in Gefährdungsklasse 1 brächte; Option `Heal ahead of an announced area cast`, ab Werk an | „Heilung vor dem angekündigten Treffer“ | umgesetzt (A292); der Fall des Afflatus laetitiae nach Confession ist ein Schluss aus den Zeiten, im Spiel nicht beobachtet | `DefenseTrace.log`: jede ausgelöste Vorausheilung einmal je Ankündigung, mit Aktion, Mitglied und Trefferanteil |
| R3 | sein Vorschlag vom 23.10.2026 (zweiter Druck nur, solange der Gruppe so viel fehlt) | Glockenspiel wird ein zweites Mal gedrückt, sobald die Glocke mindestens einmal geheilt hat und die Gruppe unter seinen Flächenschwellen steht; Option „Press Liturgy of the Bell a second time when the party needs an area heal", ab Werk an | „Reaktive Gruppenheilung in eine Trefferserie: Glockenspiel, Makrokosmos, Panhaima, Seraphenlehre“ | sein Ablauf vom 24.10.2026 | keiner |
| R4 | Sicherheit vor Schaden (Spielweise); kein Trank für einen Tankbuster, der einen anderen trifft (A284) | der Notfallzweig lässt die eigene HP-Schwelle des Tranks fallen, nur für einen Tankbuster, der den Spieler erreicht, und behält die Prüfung, dass genug HP fehlen | „HP-Trank im Notfall“ | umgesetzt (A220, A284) | `DefenseTrace.log`: jeder gewählte Trank mit dem Zweig, der ihn freigab, und den HP |
| R5 | Die Minderung gehört auf den großen Treffer, nicht auf den kleinen davor (Fall der Ewigen Königin) | kam die Vorhersage mit einem bewertet kleinen Flächencast, der noch läuft, wartet die proaktive Auffrischung auf das nächste Ereignis; nach dem ersten Fehlschlag hält RSR bei dieser Aktion nicht mehr zurück; Option `Hold a predicted mitigation while a small cast is running`, ab Werk an | „Proaktive Minderung bei laufendem kleinem Cast“; „Die Zurückhaltung muss sich selbst bewerten“ | umgesetzt; 21 Zurückhaltungen der Flächenabwehr in zwölf Spuren ohne Fehlgriff | `DefenseTrace.log`: „predicted mitigation“ mit „held“, „small-cast hold confirmed“, „small-cast hold refuted“ |
| R6 | dieselbe wie R5, für die Flächenabwehr auf eine Vorhersage von BossModReborn | gehalten nur, wenn jeder Cast, der mit der Vorhersage kam, gelistet und gemessen ist, sie zusammen die Gruppenminderung nicht verlangen, alle noch gewirkt werden und keiner eine Zurückhaltung widerlegt hat; jeder unbekannte Fall öffnet | „Wann eine BossModReborn-Vorhersage ihn betrifft“ | umgesetzt, Selbstbewertung wie R5 | `DefenseTrace.log`: „held: BossModReborn's raidwide in … s came with …, rated …“ und das Urteil wie bei R5 |
| R7 | seine Angaben vom 01.10.2026: „kommt der tank ohne den skill beim tankbuster in ernste bedrängnis, oder eher die anderen bei raidwides" | ein Tank hält Reflexion in seiner Einzelabwehr nur zurück, wenn ein Tankbuster ihn trifft, seine große Minderung, Schutzwall oder eine Unverwundbarkeit schon läuft, ein Raidwide nach dem Ende der Reflexion und vor ihrer neuen Bereitschaft angesagt ist und weder er noch ein Tank in Gefährdungsklasse 1 steht | „Gegner-Debuffs am Tankbuster und am Raidwide“ | umgesetzt (A244), alle vier Tanks | keiner |
| R8 | sein Vorschlag vom 27.10.2026 (HoT gegen DoT) | ein GCD-HoT, sobald der gemessene DoT ein Mitglied bis zu seinem Ende unter die Schwelle drückt; Gruppen-HoT ab zwei solchen Mitgliedern; Option „Heal over time against an enemy's damage over time“, ab Werk an | „Entscheidung über die Wege“; „Aufbau von H1 mit Lernen“ | Modell `dot_hot_model.py`; im Spiel nicht beobachtet (A428–A432) | `DefenseTrace.log`: eine Zeile je Entscheidung; `act_heal_need.py` auf seine Mitschnitte |
| R9 | seine Vorgaben vom 18.10., 23.10. und 27.10.2026, sein Hinweis vom 30.11.2026 | Heiler und Magier stoppen das Wirken eines Gegners, der kein Boss ist, unter den Bedingungen der „Erkennung“, mit dem Stopper des Jobs, sonst mit Schlaf, wenn die Zeit reicht; Option „Stop an enemy's cast with the job's stun or a sleep (experimental)“, ab Werk an | „Ein gegnerisches Wirken stoppen“ | Laufzeitbeobachtung („Grenzen und Lagen“, Absatz „Prüfgrad“) | `DefenseTrace.log`: die Zeilen der Tabelle „Protokoll“ |
| R10 | Der Schadenseingang soll einschließlich Minderung Grenzwerte nicht überschreiten (seine Angabe, A90) | alle Heilentscheidungen lesen die vorausberechnete Gesundheit, korrigiert gegen den eigenen Fehler; `HealAheadOfDamage`, ab Werk an | „Die Vorausschau: Gesundheit beim Eintreffen der Heilung“ | Modelle `party_ttk_model.py`, `heal_policy_model.py`; Nachbildung am Mitschnitt vom 16.12.2026 (A1206) | `DefenseTrace.log`: „heal on forecast“ und die Zeile der kritischen Klasse, je mit Gesundheit, Vorausschau und Faktor; die Selbstkorrektur `ScoreTtkForecast` prüft zur Laufzeit |
| R11 | Heilungen nach Heilschwelle und Umfang beurteilen, ohne die Fähigkeiten für spontane Heilungen sinnlos zu verbrauchen (seine Vorgabe, 16.12.2026) | Glockenspiel, Makrokosmos, Panhaima und Seraphenlehre gehen in eine gelernte Serie nur, wenn deren bestätigter Rest die Gruppe unter die Schwelle der Flächenheilfähigkeit brächte; eine Serie ohne bestätigten Gesamtschaden gilt als schwer; nach dem ersten Fall, in dem die Gruppe während einer Rückhaltung unter die Schwelle fällt, hält RSR für diese Aktion nichts mehr zurück; Option „Keep the party heal tools out of a light hit series“, ab Werk an | „Reaktive Gruppenheilung in eine Trefferserie: Glockenspiel, Makrokosmos, Panhaima, Seraphenlehre“, *Die Menge der Serie* | Spur vom 16.12.2026: fünf Glocken in eine Serie, davon drei in Serien, die nach der Glocke nichts mehr brachten | `DefenseTrace.log`: „hit series … called light“, „hit series … held to its end“, „hit series … was held, the party fell to …“; „bell into a hit series“ mit Rest und Gruppe |
| R12 | „While HP holds steady, nothing changes, unless another hit like the largest of the last 30 s would bring the member to your heal threshold.“ (Text der Einstellung, bindet); Heilungen nach Heilschwelle und Umfang (seine Vorgabe, 16.12.2026); seine Beobachtung vom 24.12.2026, GCD-Heilungen ohne jemanden unter der Schwelle | die Vorausschau senkt die gelesene Gesundheit eines Mitglieds nur bei wiederholtem Schaden oder wenn ein weiterer Treffer in der Größe der letzten 30 s es an die Heilschwelle der Heilart brächte, die fragt; nach einem Fehlschlag im Gebiet nicht mehr | „Ein einzelner Treffer ist noch kein Fall“ | 29 Mitschnitte und Modell `heal_policy_model.py --grounds` (A1574) | `DefenseTrace.log`: „forecast held -> …“ und „forecast held: … off in this area“ |
| S1 | seine Vorgabe zum Einschub (A90) | unmittelbar nach einem Sanctus geht der nächste GCD an einen anderen Zauber, wenn die Betäubung dieses Sanctus noch liefe, sobald ein jetzt begonnener zweiter Sanctus landet; `StretchHolyStun`, ab Werk an | „Der Einschub nach dem Sanctus“ | Modell `stun_coverage.py` | `DefenseTrace.log`: je Entscheidung nach einem Sanctus der Grund mit Restzeit und Landezeit |
| S2 | seine Angabe zum Anteil und zur Mindestzahl | Sanctus wird aufgeschoben, solange mehr als die Hälfte der Gegner im Wirkbereich verlangsamt ist und mindestens `HoldHolyMinSlowedHostiles` (Voreinstellung 3) den Slow tragen | „Die Aussetzbedingung ist ein Anteil, mit Schranke“ | umgesetzt | keiner |

**Tragende Annahmen.** Jede trägt eine Regel; was geschieht, wenn sie nicht stimmt, und welcher Lauf es zeigt:
- *Zurückhaltung bei kleinem Cast (R5, R6):* Eine Vorhersage, die mit dem Beginn eines Casts auftaucht, meint diesen
  Cast. Stimmt sie nicht, nimmt die Gruppe den großen Treffer einmal je Aktion ungemindert, dann hält RSR dort nicht mehr
  („Die Zurückhaltung muss sich selbst bewerten“). Lauf: „small-cast hold refuted“ in `DefenseTrace.log`.
- *HoT gegen DoT (R8):* Kategorie 0x605 auf einem Spieler ist ein DoT-Tick mit dem Betrag im zweiten Parameter
  (Werkzeugquelle DeathRecap; der Betrag nach dem Schild ist an seinem Mitschnitt vom 25.10.2026 gemessen). Stimmt sie
  nicht, lernt H1 eine falsche Stärke und legt den HoT zu früh, zu spät oder nie. Lauf: die Zeile je Entscheidung in
  `DefenseTrace.log` mit Tick und vorausgesagtem Tiefpunkt, gegen den Mitschnitt.
- *Schlaf (R9):* Schlaf bricht das Wirken eines nicht immunen Gegners ab wie eine Betäubung (Gemeinschaftsquelle und
  Schluss). Stimmt sie nicht, kostet jeder Schlaf einen GCD ohne Wirkung, bis die Aktion als nicht stoppbar gilt. Lauf:
  „sleep stopped …“ gegen „sleep did not stop …“.
- *Gelernte schädliche Wirkung (R9):* Die Landung eines Einzelziel-Wirkens kommt mit dem Status im selben Satz (A995).
  Stimmt sie nicht, lernt die Regel das Wirken nie und stoppt es nicht. Lauf: „learned: …“ nach dem ersten solchen
  Wirken.
- *Menge der Serie (R11):* Der Gesamtschaden einer Serie an ihm, ungemindert gelernt und unter der jetzt stehenden
  Minderung gelesen, steht für das, was die Serie der Gruppe nimmt (*Die Menge der Serie*, Gegenthesen 1 und 3).
  Stimmt sie nicht, bleibt das große Werkzeug aus einer Serie, die es gebraucht hätte; die Flächenheilungen nach den
  Schwellen laufen weiter. Lauf: die Selbstprüfung in jedem Frame bis zum Ende der Serie mit den Zeilen
  „held to its end“ und „was held, the party fell to …“; nach dem ersten Fehlschlag hält RSR für die Aktion nichts mehr
  zurück. Vorhersage zu A1206.
- *Einschub (S1, V1):* Ein sofort folgender Sanctus trifft einen Teil des Rudels, bevor dessen erste Betäubung gelandet
  ist, und verbraucht dort eine Anwendung („Ein einziger Einschub genügt“); gemessen am 22.12.2026. Ändert ein Patch die
  Regel des Spiels, kostet der Einschub je Kette einen Sanctus ohne Gewinn. Lauf: die Meldungen und Dauern der Betäubung
  in einem ACT-Mitschnitt gegen `stun_coverage.py`.
- *Vorausschau (R10):* Der Faktor aus tatsächlichem und vorhergesagtem Abfall, geglättet und auf 0,25 bis 4 begrenzt,
  korrigiert die Schätzung („Der Verbraucher: vorausberechnete Gesundheit statt zweiter Mechanismus“, Absatz
  „Die Schätzung prüft sich selbst“). Stimmt sie nicht, heilen alle Regeln, die die Vorausschau lesen, zu früh oder zu
  spät. Lauf: `DefenseTrace.log`, Zeile „heal on forecast“ je Heilzauber, Einzel- oder Flächenheilung, den nur die
  Vorausschau unter die Schwelle bringt, mit Gesundheit, Vorausschau und Faktor, und die Zeile der kritischen Klasse mit denselben Größen;
  Vorhersage zu A1206.
- *Gründe der Vorausschau (R12):* Was die Art eines Mitglieds in den letzten 30 s traf, steht für den nächsten Treffer.
  Stimmt sie nicht, trifft ein größerer ein Mitglied, das die ungefilterte Vorausschau aufgefüllt hätte; der erste
  solche Fall schaltet die Regel im Gebiet ab. Lauf: „forecast held: … off in this area“; Vorhersage zu A1574.

## Die Antwort auf einen eingehenden Treffer

**Dieser Abschnitt ist der Knoten zwischen vier Konzepten, und die Zuständigkeiten sind getrennt:**

| Frage | Konzept |
|---|---|
| Wie groß ist der eingehende Treffer? | `13-aoe-damage-classification.md` — Messung je Aktion, Anteil am schwächsten Mitglied |
| Welches Mittel antwortet darauf, und in welcher Reihenfolge? | **hier**: Vorgabe 5 und die Tabelle „Lage des schwächsten Mitglieds“ in diesem Abschnitt |
| Wer wird geheilt, wenn geheilt wird? | `07-heal-target-priority.md` — Gefährdung vor Rolle, Rolle vor Prozentsatz |
| Wann darf der Tank ein eigenes Mittel zurücknehmen? | `09-tank-selfprotection.md` — lexikographische Rangordnung, Überleben zuerst |
| Wann ist die große Barriere das richtige Mittel? | `10-drk-blackest-night.md` — sie ist zugleich der Maßstab für „groß" |

**Heilung, Barriere und Minderung sind drei Antworten auf dieselbe Frage, und die Größe des Treffers entscheidet, welche
davon richtig ist.** Bezugsgröße ist das schwächste Gruppenmitglied — bei gleichem absolutem Schaden trägt der Spieler
mit der geringsten Maximalgesundheit den höchsten Anteil, und genau diesen Anteil legt `13-aoe-damage-classification.md`
je Aktion ab.

**Vorgabe des Auftraggebers, wörtlich:**
„wenn schaden nur 10% auf spieler mit geringster maxhp verursacht, dann reicht ein schild, was 10% blockiert. oder sogar
weniger bis kein schild. wenn ein schaden 70% verursacht von maxhp des geringsten spielers, dann sollte das schild
moeglichst hoch sein, optimal 70%." Und die Ausnahme: „die aktuelle hp liegt unter dem schadenswert. dann waere aber
eine heilung sinnvoll bis max maxhp. wenn dann die hp unter dem schadenswert liegt, sollte zusaetzlich geschildet
werden. bzw. der schadensoutput reduziert."

| Lage des schwächsten Mitglieds | Antwort |
|---|---|
| Treffer kleiner als die **aktuelle** Gesundheit | Deckung in Höhe des Treffers; bei kleinen Werten auch gar keine |
| Treffer erreicht die aktuelle, bleibt unter der maximalen | **zuerst heilen**, Ziel ist die Maximalgesundheit — danach wieder Deckung |
| Treffer übersteigt auch die maximale Gesundheit | Heilung allein rettet nicht: Barriere **und** Minderung zusätzlich, bis der Rest darunter liegt |

**Zeile drei steht im Code über die allgemeine Schranke (A159):** Jede Rückhaltung weicht, sobald der
gemessene angekündigte Treffer ein ungeschütztes Mitglied in Gefährdungsklasse 1 brächte, und ein Treffer über
der Maximalgesundheit tut das immer. Die offene Abwehrkette gibt dann in jedem Einschiebeplatz das nächste
bereite Mittel aus, Barriere und Minderung nebeneinander; die Stapelsperren (Streckung des Weißmagiers,
Burst von Dunkelritter und Revolverklinge) sind genau die Rückhaltungen, die dort weichen. Die Schranke greift
früher als Zeile drei (schon an `HealthForDyingTanks`, nicht erst an null), also in der sicheren Richtung (A283).

**Das ist Vorgabe 2 dieses Konzepts, zu Ende gedacht.** „Heilung vor Minderung" allein sagt nur die Reihenfolge; die
Tabelle sagt, **woran** sich entscheidet, ob der Fall überhaupt eintritt. Und sie löst die dritte Vorgabe ein: Die
Barriere steht im Zähler, also addiert sie sich in Zeile drei zur Minderung, statt mit ihr zu konkurrieren.

**Der Wert je Abwehraktion liegt vor.** `generate_defensive_values.py` liest ihn aus den Wirktexten
in `ActionId.resx` und `DutyAction.resx` und erzeugt `RotationSolver/Engine/Data/DefensiveValues.g.cs`;
die CI stellt die erzeugte Datei gegen die Wirktexte. Drei Formen, bewusst getrennt gehalten, weil
sie **nicht** dasselbe bedeuten:

| Form | Wirktext | Was sie im Kampf tut |
|---|---|---|
| Minderung am Träger | „Reduces damage taken by 20%" (Rampart) | nimmt einen Anteil **des Treffers**, skaliert also mit ihm |
| Minderung am Gegner | „physical damage dealt by 5% and magic damage dealt by 10%" (Addle) | dasselbe über den Angreifer, und **je Schadensart verschieden** |
| Barriere | „absorbs damage totaling 20% of your maximum HP" (Schimmerschild) | absorbiert feste Punkte; gegen einen kleinen Treffer bleibt der Rest für weitere Treffer in der Wirkdauer stehen und verfällt erst mit ihr, gegen einen großen ist sie aufgebraucht |

**Stufe 1 der Vorgabe — die Deckung nach Treffergröße wählen — ist für Tankbuster gebaut, für Flächen nicht.** Für einen
gewirkten, gemessenen Tankbuster wählt der Tankbuster-Plan das billigste Bündel eigener Minderungen, das den Treffer
übersteht, und hält den Rest zurück (Konzept 09, „Gemessener Tankbuster: das geringste Mittel“): Ein starkes Mittel auf
einem kleinen Treffer fehlt mit seiner Abklingzeit dem großen. Für Flächen gibt es keine Auswahl einer Barriere nach Größe, und der
Grund ist ein Messergebnis, keine Kostenfrage: Sie setzt voraus, dass ein Job mehrere Barrieren zur Wahl hat, deren Größe
als Anteil der Gesundheit feststeht. Gemessen an den Wirktexten trifft das auf keinen Job zu:

- **Minderungen kennen je Treffer kein „zu groß".** Sie nehmen einen Anteil des Treffers, es bleibt nichts übrig, und 30
  % eines kleinen Treffers sind klein. Zu groß sein kann nur ihre Abklingzeit; bei Flächen schützen sie die Streckung
  und „Skip mitigation for small area casts". Die Vorgabe „ein Schild, das 10 % blockiert" ist eine Aussage über
  **Barrieren**.
- **Barrieren mit ausgeschriebenem Anteil der Maximalgesundheit** hält jeder Job höchstens eine zur Wahl: Paladin
  (Heiliger Quell, 10 %), Krieger (Abschütteln, 15 % plus 2 % je aufgelöstem Status), Dunkelritter (The Blackest Night,
  25 %), Ninja (Shade Shift, 20 %), Schnitter (Arcane Crest, 10 %), Schwarzmagier (Manaward, 30 %), Beschwörer
  (Schimmerschild, 20 %), Tänzer (Improvised Finish, 5 bis 10 % nach Stapeln; xivapi v2, 17.12.2026). Der Pictomancer
  hält zwei, aber Tempera Grassa **entfernt** Tempera Coat („Removes Tempera Coat to create a barrier…") — eine
  Umwandlung, keine Alternative. Dazu kommen Bozja-Aktionen außerhalb des Nutzungsprofils und in Kreszentia
  Steadfast Stance (10 % der Maximalgesundheit, für jeden Job außer den begrenzten), eine zweite Barriere mit Anteil
  neben der des Jobs; eine Auswahl zwischen beiden gibt es nicht.
- **Barrieren nach Potenz** halten die Heiler mehrere, verschieden groß: der Weise Panhaima (200, nach jedem Bruch neu)
  und Holos (300), der Gelehrte Consolation (250) neben dem Schild seiner Zauber, der Weißmagier Göttliche Umarmung
  (400). Ihre Größe hängt an der Heilkraft, nicht an der Gesundheit des Ziels. Zwischen ihnen wählt keine Regel nach
  der Größe des Treffers; für sie entscheidet die Treffergröße, ob ein Mittel geht oder alle („Gestreckt wird vor kleinen
  Treffern, gestapelt vor großen“). Eine Auswahl unter ihnen nach Größe brächte im Kampf nichts (A1660):
  - 100 Potenz sind im Median 4 % der LP eines Mitglieds (rund 22.000 Heilungen aus 29 Mitschnitten, 31.12.2026).
    Panhaima hält damit rund 8 % je Barriere, Consolation 10 %, Holos 12 %, Göttliche Umarmung 16 %.
  - Eine Barriere, die kleiner ist als der Treffer, geht ganz auf; welche von beiden zuerst liegt, ändert die Summe
    nicht. Falsch gewählt sein kann nur eine, die größer ist als der Treffer. Von 583 gemessenen Flächentreffern
    (Stand 25.12.2026) liegen 4 % unter 8 % und 7 % unter 12 %.
  - Auch dort verfällt der Rest nicht mit dem Treffer: Er steht seine 15 bis 30 s weiter. Und die meisten dieser Treffer öffnen die Flächenabwehr nicht („Skip mitigation for small area casts“).
  - Ab 25 % (78 % der Treffer) gehen ohnehin alle bereiten Mittel. Wo die Art zählt statt der Größe – Panhaima für eine
    Folge von Treffern –, entscheidet die Serie, nicht der einzelne Treffer („Reaktive Gruppenheilung in eine
    Trefferserie: Glockenspiel, Makrokosmos, Panhaima, Seraphenlehre“).
  - Steadfast Stance (10 % der LP, Kreszentia) folgt derselben Rechnung und geht mit der geöffneten Flächenabwehr neben der Barriere des Jobs.

**Eine Auswahlregel für Flächen gibt es deshalb nicht** (gebaut und zurückgebaut, A118): Sie hätte im ganzen Baum nie
gegriffen.

**Was stattdessen wirkt, ist Stufe 2 — und sie schließt eine Lücke, die dieses Konzept ohnehin führt.** Siehe
„Heilung vor dem angekündigten Treffer".

## Die Abwehrsperren: allgemeine Schranke, Sonderregeln je Job

**Sachstand (A159), nach seiner Vorgabe „universell zuerst": Jede strategische Rückhaltung einer
Abwehraktion weicht, sobald die Gruppe in Gefahr ist. Das ist eine Regel für alle Jobs; welche
Rückhaltung ein Job überhaupt kennt, bleibt seine Sonderregel.** Gebaut in
`CustomRotation_DefenseHold` (`HoldAreaDefense`, `HoldSingleDefense`, `AreaDefenseStretched`,
`SingleDefenseStretched`).

### Die Stufen

| Stufe | Regel | Warum hier |
|---|---|---|
| alle | **Schranke:** Eine Rückhaltung weicht bei Gefährdungsklasse 1 (`ObjectHelper.IsInCriticalClass`: ungeschützt, vorausgerechnete effektive Gesundheit auf oder unter `HealthForDyingTanks`, Konzept 07, „Gefährdungsklassen statt einer Kette von Kurzschlüssen“). Flächenabwehr: irgendein lebendes Mitglied dort, oder der angekündigte, gemessene Flächentreffer brächte ein ungeschütztes dorthin. Einzelabwehr: der Spieler selbst oder ein Tank dort | Konzept 09 verlangt es für den Tank („Rangordnung“: „Jede Rückhaltung wird erst geprüft, wenn Stufe 1 gesichert ist.“); der Grund gilt für jede Rolle |
| alle | **Eine Rückhaltung für Schaden verschiebt die Abwehr, sie streicht sie nicht** (`HoldAreaDefenseForDamage`, `HoldSingleDefenseForDamage`, A1309): Sie hält nur, solange vor dem angekündigten Treffer noch ein späterer Einschub frei ist; im letzten Einschub geht die Abwehr vor. Der Handbefehl des Spielers wartet nie. Einzelheiten: „Rückhaltung für Schaden: der letzte Einschub gehört der Abwehr“ | die Abwehrpfade öffnen fast nur für einen angekündigten Treffer; eine Rückhaltung ohne diese Grenze verwirft genau ihn. Gilt für Tanks und Schadensausteiler gleich |
| alle | **Kein Heiler lebt** (`DataCenter.AnyLivingHealer`, A361): Die Einzelabwehr öffnet, sobald ein Gegner den Spieler angreift; eine Minderung auf ihn geht, sobald sie bis zum nächsten fälligen Tankbuster wieder bereit ist; Pull-Rückhaltung, Staffel und die Reserve des Tankbuster-Plans entfallen (Abschnitt „Ohne Heiler: den eigenen Tod hinauszögern“; für den Tank Konzept 09, „Ohne Heiler: der Tank“). Option „Without a living healer, spend your defence to stay alive longer“, ab Werk an | ohne Heilung bleibt jeder Treffer; was eine Rückhaltung spart, setzt eine Heilung voraus, die nicht kommt – das gilt für jeden, der angegriffen wird |
| alle | **Streckungsbaustein:** Nach einer Auslöseraktion ruht die übrige eigene Abwehr, bis die Wirkung laut Wirktext ausläuft (die Dauer, die zur Minderung gehört), gezählt ab dem Einsatz laut Aktionsprotokoll. In der Flächenabwehr endet sie früher, sobald die Wirkung beim Spieler fehlt: ein positiver Status vom Namen der Aktion, einen GCD nach dem Druck (eine verbrauchte Barriere, Glockenspiel nach dem zweiten Druck; A340); Reflexion liegt auf dem Gegner und behält ihre Dauer. In der Einzelabwehr gilt sie je Ziel (A440): Gefragt wird, nachdem die Abwehr ihr Ziel gewählt hat, und sie hält nur, solange dieses Ziel die Wirkung trägt, ebenso am Status vom Namen der Aktion gelesen; einen GCD nach dem Druck, bevor der Status sichtbar sein kann, und für einen Auslöser ohne solchen Status hält sie für jedes Ziel, weil das Aktionsprotokoll kein Ziel führt. Hält der Auslöser noch eine Ladung (gelesen an seiner Wiederaufladegruppe, nicht am Knopf), streckt er nicht. In der Flächenabwehr weicht die Streckung außer der Schranke auch jedem großen Treffer („Gestreckt wird vor kleinen Treffern, gestapelt vor großen“) | ein Mechanismus für alle Heiler und Tanks statt je Job mit festen Zahlen. Je Ziel, weil ohne Ziel gefragt nach Göttlichem Segen auf den einen Tank Wasserschleier auch für den anderen Tank desselben Tankbusters wartet („Bittere Ernte“, Zoraal Ja, A419): Die Zielwahl gibt bei zwei Zielen dem weniger geschützten den Vorrang (`LeastProtected`, der Segen zählt als Barriere), die Streckung hielte ihn zurück |
| Heiler | **Keine Ladung an der Grenze** (`TryChargedBarrierAtCap`, A376): Eine Einzelbarriere mit Ladungen, die an ihrer letzten Ladung steht, geht auf das Mitglied, das ein Gegner angreift, wo keine ihrer Barrieren liegt – Göttlicher Segen (Weißmagier), Celestial Intersection (Astrologe). An der Grenze ruht die Wiederaufladung; die Treffer auf den Angegriffenen verbrauchen die Barriere. Die übrige Ladung gehört der Abwehr: Die Einzelabwehr fragt beide mit `usedUp`, die Einzelheilung des Weißmagiers nicht (A419) – sonst stünde der Segen nach jeder Ausgabe an der Grenze für einen Tankbuster gesperrt, bis er wieder voll ist. *Im Kampf:* eine Barriere mehr je 30 s, solange der Tank angegriffen wird (Göttlicher Segen 500 Potenz; Celestial Intersection heilt mit 200 und legt eine Barriere vom Doppelten der Heilung); die zweite Ladung bleibt für die Gefahr, und weil ein Auslöser mit einer Ladung zurück nicht streckt, hält die Barriere den Wasserschleier für einen Tankbuster danach nicht zurück. Ohne die Regel ruhten beide Ladungen, solange niemand in Gefahr steht, und die Wiederaufladung stünde still. The Balance (White Mage Basic Guide): „Try to not let this overcap on charges - you're almost always guaranteed to get value out of this just slapping it on the tank for autos." | Die Ladungsregel gilt für jeden Heiler mit einer solchen Barriere, und Gelehrter und Weiser haben keine. Sie verträgt sich mit der Streckung, weil ein Auslöser mit einer Ladung zurück nicht streckt. |
| Tanks | **Reflexion und Gruppenwerkzeug im Wechsel** (`TankAreaDefenseStretched`, A340): die Streckung zwischen Reflexion und Heiliger Quell/Waffengang, Abschütteln, Dunkler Bote, Wackeres Herz; Option „Spread Reprisal and the party mitigation over a run of area attacks“, ab Werk an (Konzept 09, „Reflexion und Gruppenwerkzeug wechseln sich über eine Folge von Raidwides ab“). Abtausch im Pull ist keine Rückhaltung, sondern eine Einsatzregel der Tanks (Konzept 02, „Identisch in allen vier“, Punkt 6). Eine Burst-Rückhaltung haben nur Dunkelritter und Revolverklinge, beide an ein eigenes Burstfenster gebunden | jeder der vier Tanks hält Reflexion und ein Gruppenwerkzeug für dieselben Raidwides |
| Rotmagier | „Prevent healing during burst combos“ und „Prevent raising during burst combos“ halten laut Text auch die Nahkampf-Combo; dazu zählen die Schritte mit Mana (Enchanted Riposte, Enchanted Zwerchhau), die im Kampf fast immer fallen (A1593). Ohne sie bräche ein Vercure die Combo nach dem ersten oder zweiten Schritt. |
| Damage Dealer | **Heilung für die Gruppe** (`HoldPartyHeal`, A283): eine strategische Rückhaltung einer Heilung für andere weicht, wenn kein Heiler lebt, ein Mitglied in Gefährdungsklasse 1 steht oder die Heiler hinter der Frist einer Figur liegen, die nur Heilung besiegt (Konzept 07, A1774); erster Leser der Rotmagier | seine Vorgabe vom 14.10.2026 gilt für jeden Schadensausteiler, der andere heilt. Abwehr: Barde, Pictomancer und Tänzer über ihre Burst-Einstellung (Absatz „Barde, Pictomancer, Tänzer“), Maschinist, Dragoon, Viper, Schnitter und Samurai feste Rückhaltungen (Tabelle „Die Sonderregeln je Job“) |
| Job | die Auslöser und Rückhaltungen selbst | Tabelle „Die Sonderregeln je Job“ |

### Die Sonderregeln je Job

| Job | Rückhaltung | Umfang |
|---|---|---|
| Weißmagier | Streckung nach Temperance oder Liturgy of the Bell (je 20 s laut Wirktext); Einzelabwehr nach Divine Benison (15 s) oder Aquaveil (8 s), für ein Ziel, das die Wirkung trägt | Flächen- und Einzelabwehr |
| Astrologe | Streckung nach Macrocosmos (15 s) oder Collective Unconscious (10 s, die Dauer der Minderung; der Ring steht 18 s); dieselben Auslöser halten die Einzelbarriere für ein Ziel, das ihre Wirkung trägt | Flächenfähigkeit, Flächen-GCD, Einzel-GCD |
| Gelehrter | Streckung nach Sacred Soil (15 s, endet mit dem Verlassen der Fläche), Expedient oder Fey Illumination (je 20 s); nicht gehalten: Consolation, dessen Ladungen mit Seraph verfallen, und Deployment Tactics, das einen liegenden Schild braucht | Flächenfähigkeit |
| Weiser | Streckung nach Kerachole (15 s), Panhaima (15 s, endet mit der letzten Barriere) oder Holos (20 s) | Flächenfähigkeit |
| Dunkelritter | Burstfenster (`InTwoMIsBurst`): Dark Missionary, Reflexion, Oblation auf sich; Barriere wartet auf Bruch (`HoldMitigationForBarrier`) | Fläche; die Barrierenrückhaltung auch in der Einzelabwehr |
| Revolverklinge | Einschub vor dem No-Mercy-Auftakt; No-Mercy-Fenster: Heart of Light, Reflexion | Fläche; Auftakt auch Einzel und Heilung auf sich oder einen Tank (Heart of Corundum, Aurora) |
| Maschinist | Überhitzung, Wildfire, Full Metal Field; umkämpfter Burst-Einschub | Fläche und Einzel |
| Dragoon | unmittelbar nach Stardiver | Fläche und Einzel; die eigene Heilung (Second Wind, Bloodbath) weicht, wenn er selbst in Klasse 1 steht (`HoldSelfHeal`) |
| Viper | Einschub für Serpent's Ire im Burst; eine Folgefähigkeit liegt bereit (`NoAbilityReady`) | Fläche und Einzel; die Folgefähigkeit hält auch die eigene Heilung (`HoldSelfHeal`) |
| Schnitter | Soul Reaver, Enshroud oder Executioner laufen (`NotInActiveCombo`); Gluttony oder Enshroud bereit (nur das zeitgesteuerte Feint) | Fläche und Einzel (Feint, Arcane Crest); die laufende Folge hält auch die eigene Heilung (`HoldSelfHeal`) |
| Samurai | Zanshin bereit | Fläche und Einzel (Feint, Tengentsu, Third Eye), auch unter seiner eigenen Gesundheitsschwelle |

**Heilungen sind eingeschlossen,** wo die Rückhaltung strategisch ist. Erhoben sind die frühen Rücksprünge der Heil- und
Notfallmethoden der Standardrotationen (A161) und die Bedingungen in ihren einzelnen Zweigen (A409): Schnitter und Viper
halten Abwehr und eigene Heilung für ihre eigenen Einschübe zurück, der Samurai Feint, Tengentsu und Third Eye (A409);
sie stehen in der Tabelle und weichen der Schranke.

**Rückstoß und Unterbrechung sind zeitgebundene Bedrohungen.** Ihr Pfad öffnet nur für einen angekündigten Rückstoß
oder einen unterbrechbaren Cast; das ist ihr Wahrscheinlichkeitsmaß. Eine Job-Sperre für eigene Einschübe ließe sie bis
zum Ende der Folge warten, und der Rückstoß träfe oder der Cast liefe durch. Sie warten deshalb nur auf einen Einschub,
der nicht verzögert (`EnoughWeaveTime`), wie das zeitgesteuerte Feint (A409).

**Nicht über die Schranke:**
- *Eigene Sicherheitsvorgaben:* Swiftcast für eine anstehende Wiederbelebung (jeder Job, der damit wiederbelebt); das
  Living-Dead-Fenster, Walking Dead und die Heilverbote — seine Entscheidungen (Konzepte 08 und 09).
- *Technik:* Aussperrungen durch das Spiel (Phantom-Job), Mudra in Ausführung (Ninja), Tanzschritte
  (Tänzer), die Doppeldrucksperren von Radiant Aegis und Benediction, die Reihenfolge Recitation →
  Excogitation.
- *Einstellungen, deren Text die Rückhaltung ohne Ausnahme anordnet:*
  „Prioritize Microcosmos over all other healing when available" und die Strategie für Essential Dignity (Astrologe),
  dazu die Burst-Einstellung von Barde, Pictomancer und Tänzer (Absatz „Barde, Pictomancer, Tänzer“). Der Text bindet –
  auch in seiner Reichweite: Microcosmos hält nur Heilungen, Oracle und der Trank vor Divination laufen weiter (A404);
  die Strategie hält die GCD-Heilungen nur, solange Essential Dignity jetzt gehen kann (A403; Konzept 07,
  „Gilt für jeden Heiler, nicht nur den Weißmagier“).

**Barde, Pictomancer, Tänzer:** Deren Einstellung „Prevent the use of defense abilties during burst" sagt
ohne Ausnahme „verhindern"; ihr Text bindet, die Schranke greift dort deshalb nicht. Sie steht ab Werk
**aus** (A283), als der im Kampf sinnvollere Wert (seine Vorgabe, 29.09.2026) und nach seiner Spielweise: Die Abwehrpfade laufen nur für einen
angekündigten oder gemessenen Treffer, die Flagge ist also das Wahrscheinlichkeitsmaß. Die Einstellung verwirft
genau diese Treffer im Burst, allein für Schaden. Der Preis von Troubadour, Shield Samba, Tempera und Addle im
Burst ist ein Einschub, der Gewinn des Haltens Schaden im Promillebereich. Ausgeschlossen: die Einstellung an
lassen und an der Schranke weichen lassen — das widerspräche ihrem Text; wer sie einschaltet, will sie ohne
Ausnahme.

**Rotmagier, Heilung und Wiederbelebung im Burst (seine Vorgabe, 14.10.2026):** „rezz während burst ist erlaubt"
wie beim Beschwörer; „heilung wenn notwendig und heiler tot sind oder mit heilen nicht nachkommen (z.b. kein mana
haben)". Sein Grund: „was nutzt eigener ausgeteilter schaden, wenn andere sterben und damit keinen schaden mehr
verursachen?" Umgesetzt (A283): „Prevent raising during burst combos" ab Werk aus; „Prevent healing during burst
combos" bleibt an und weicht über `HoldPartyHeal`, wenn kein Heiler lebt, ein Mitglied in Gefährdungsklasse 1
steht oder eine Figur, die nur Heilung besiegt, sonst nicht rechtzeitig voll wird. Fehlendes Mana der Heiler misst die Regel an seiner Wirkung (ein Mitglied fällt in Klasse 1), nicht am
Mana selbst: Welche Heilung ein Heiler mit seinem Rest noch wirken kann, hängt an Job und Stufe; die Wirkung
antwortet für alle gleich. Außerhalb des Bursts entscheiden weiter die Heilschwellen und die globalen
Nicht-Heiler-Einstellungen.

### Was die Sperren im Spiel bewirken

- **Weißmagier:** Plenary Indulgence und Temperance fallen auf denselben Treffer (je −10 %,
  nacheinander −19 %), weil erst Temperance die Streckung auslöst; Plenary Indulgence fehlt danach 60 s,
  Temperance 120 s. Danach warten Divine Caress und Liturgy auf den nächsten Treffer, wenn der laufende unter dem Anteil
  der größten Barriere bleibt; vor einem größeren gehen sie mit („Gestreckt wird vor kleinen Treffern, gestapelt vor
  großen“).
  - **Kein Stapelschutz im Sinn der Spielmechanik:** Verschiedene Status wirken zusammen. Nur
    derselbe Status aus zwei Quellen (Reflexion zweier Tanks, Addle, Feint) wirkt nicht doppelt, ebenso
    eine Familie, deren Wirktext es sagt („cannot be stacked with": Troubadour, Tactician, Shield Samba;
    Galvanize und Eukrasian Diagnosis; Kerachole und Taurochole). Das regelt RSR getrennt davon
    (`StatusFromSelf = false`, die Familie als `StatusProvide`), für die proaktive Ebene in „Eine fremde
    Minderung derselben Familie zählt wie die eigene".
  - **Vorteil:** Zwei Raidwides im Abstand von 20 bis 60 s bekommen beide etwas. Ohne Streckung gingen
    Göttliche Umarmung und Glockenspiel auf denselben Treffer wie Linderung und Vollkommener Ablass; mit
    ihr bekommt ein zweiter Treffer bis 30 s nach Linderung Göttliche Umarmung und Glockenspiel, bis 60 s
    nur Glockenspiel. Das ist sein Prinzip aus „Wozu die
    Aussetzbedingungen da sind": strecken statt verdoppeln, solange die Gruppe hält.
  - **Preis:** Divine Caress endet mit Divine Grace (30 s ab Temperance) und bleibt in den letzten
    10 s nutzbar. Kommt dort kein Treffer, legt RSR es in den letzten zwei GCDs trotzdem; verloren ist die Barriere nur,
    wenn auch danach nichts trifft. Ohne Streckung fiele es auf denselben
    Treffer wie Temperance; welches von beiden mehr wert ist, hängt am Abstand der Treffer. Die
    Schranke deckt den Fall, in dem es auf den ersten Treffer ankommt.
  - Wann Glockenspiel fällt und wie die Serie gezählt wird, steht in
    „Reaktive Gruppenheilung in eine Trefferserie: Glockenspiel, Makrokosmos, Panhaima, Seraphenlehre“.
- **Dunkelritter:** Herkunft ist die Balance-Rotation 6.38 (c97be9ec5).
  - Burst heißt, gezählt an den eigenen Abklingzeiten: Delirium kühlt ab
    (Blood Weapon ist durch Blood Weapon Mastery Delirium, gelesen über die angepasste Id), und Living
    Shadow liegt unter 15 s zurück.
  - Der Zweck ist Schaden in den 20 s der Gruppenbuffs. Größenordnung (Überschlag, nicht gemessen):
    rund 0,3 % des Dunkelritter-Schadens je zwei Minuten, falls ein Edge of Shadow dadurch aus den
    Buffs fällt.
  - Die Rückhaltung verschiebt Dunkler Bote, Wackeres Herz und Reflexion innerhalb des Fensters, das der angekündigte
    Raidwide lässt, und gibt den letzten Einschub davor frei (Abschnitt „Rückhaltung für Schaden: der letzte Einschub
    gehört der Abwehr“).
- **Zusammenspiel mit anderen Klassen:**
  - Keine Sonderregel liest eine andere Klasse.
  - Mit Dunkelritter und Revolverklinge, beide mit RSR, geben im gemeinsamen Burst beide ihre Gruppenminderung im
    letzten Einschub vor dem Treffer.
  - Zwei Heiler mit RSR antworten auf dasselbe Signal im selben Moment. Die Streckung verteilt nur die eigenen Mittel
    über die Zeit; eine fremde Gruppenminderung anderer Familie (Sacred Soil, Kerachole neben Linderung) löst sie nicht
    aus, gleich ob ein Mensch oder RSR sie legte. Gerechnet mit den 1.076 Raidwides aus
    „Gestreckt wird vor kleinen Treffern, gestapelt vor großen“ und vier Paaren von Heilern, beide mit der Streckung nach
    Treffergröße: Zählte die fremde Minderung wie eine eigene, stünden 6 bis 9 Treffer weniger ohne jedes Mittel
    der beiden (79 bis 82 statt 88 bis 90), und zusammen verhinderten sie 0 bis 1,5 % weniger Schaden; die Summe der Quadrate
    bleibt gleich oder sinkt um höchstens 1,1 %. Der Unterschied hebt sich auf. Deshalb nicht gebaut. Preis: diese 6 bis 9 Treffer.

### Gestreckt wird vor kleinen Treffern, gestapelt vor großen

**Eine Streckung der Flächenabwehr hält nur vor einem Treffer, der weniger nimmt, als ein großer Schild schluckt; vor
einem größeren gehen alle bereiten Mittel** (`AreaDefenseStretched`, A1409). Groß heißt: der angekündigte Treffer nimmt,
wie gemessen und unter der Minderung, die dann noch steht, mindestens den Anteil der stärksten Barriere, die auf andere
geht (The Blackest Night, 25 % der maximalen LP; `LargeShieldShare`, aus den Wirktexten gelesen). Ein ungemessener Treffer
bekommt ein Mittel. Das setzt Vorgabe 1 und Vorgabe 5 zugleich um: strecken, solange die Gruppe hält, und das Mittel nach
der Größe des Treffers.

*Warum:* Gab die Streckung nur bei Lebensgefahr nach, bekam ein Treffer von 60 % ein Mittel, und das zweite wartete auf
einen Treffer, der oft erst kam, als auch das erste wieder bereit war. Gerechnet an 1.076 gemessenen Raidwides aus
27 Mitschnitten (260 Folgen; Median des Abstands 33 s, 254 von 816 Abständen höchstens 20 s; je Job die Mittel mit
Abklingzeit, Dauer und Wert ihrer Wirktexte, Barrieren mit 8 % angenommen, jeder Druck 3 s vor dem Treffer, LP dazwischen
nicht geführt). „Verhindert“ ist die Summe der verhinderten Anteile in ganzen LP-Balken, „ohne“ die Zahl der Treffer
ohne jedes Mittel des Jobs:

| Job | alles zugleich: ohne · verhindert | nur Lebensgefahr gibt nach: ohne · verhindert | großer Treffer gibt nach: ohne · verhindert |
|---|---|---|---|
| Gelehrter | 157 · 58,5 | 15 · 45,4 | 119 · 59,3 |
| Weiser | 157 · 62,4 | 15 · 46,7 | 119 · 63,5 |
| Weißmagier | 291 · 52,8 | 72 · 42,3 | 251 · 53,2 |
| Astrologe | 293 · 52,2 | 80 · 41,6 | 250 · 53,2 |
| Tank, 10 % und 10 % | 217 · 49,5 | 102 · 39,9 | 184 · 49,5 |
| Krieger, 10 % und 15 % | 217 · 60,8 | 102 · 46,7 | 184 · 60,9 |

Die mittlere Fassung verhindert rund ein Fünftel weniger Schaden, und die großen Treffer bleiben größer: Die Summe der
Quadrate, die große Treffer stärker wiegt, liegt bei jedem Job über der des Stapelns. Die rechte ist in jeder Zahl
mindestens so gut wie das Stapeln. Die genaue Grenze trägt das Ergebnis nicht: Bei 20 oder 30 % weicht „verhindert“
um höchstens 1,2 % davon ab.

*Optionen:* (0) Nullvariante: Gelehrter und Weiser stapeln, die übrigen strecken bis zur Lebensgefahr – Zeilen oben. (A) Die 30-s-Mittel
(Sacred Soil, Kerachole) nie halten: gleich gut wie halten (Unterschied in „verhindert“ höchstens 1 %), kostet aber je
Einsatz eine Ladung Ätherfluss oder Addersgall, die eine Heilung wäre; verworfen. (B) Nur halten, wenn ein anderes Mittel bis zum
nächsten Treffer bereit ist: Bei einem angenommenen Abstand ab 30 s hält sie fast nie (156 statt 157 Treffer ohne Mittel),
und der wirkliche Abstand ist im Voraus unbekannt; verworfen. (C) Gebaut.
*Bilanz:* besser: Der zweite von zwei kleinen Treffern bekommt ein Mittel, große bekommen alles. Schlechter: Folgt auf einen
großen Treffer binnen der Abklingzeit ein zweiter, steht er ohne die gestapelten Mittel, wie beim Stapeln heute.
*Falsifikation:* (1) kein Defekt? Widerlegt:
In zwölf Spuren hielt die Streckung des Weißmagiers ein Mittel in 200 Lagen vor einem gelisteten Flächenwirken zurück, 182 davon vor einem mit mindestens
28 % (je Aktion und zehn Sekunden einmal gezählt). (2) Option
falsch? Sie wäre es, wenn die Größe der Treffer nichts über ihre Gefahr sagte; die Schranke der Lebensgefahr bleibt
daneben. (3) Ausgeliefert, und nichts ändert sich? So im ersten Kampf mit einem Boss: Ungemessen gilt weiter „ein Mittel“.
*Tragende Annahme:* Die Raidwides der 27 Mitschnitte stehen für die Inhalte mit Vierer- und Achtergruppen; ein epischer Raid
ist nicht darunter. Stimmt sie nicht – in einem Inhalt, dessen Raidwides fast alle über der Grenze liegen –, stapelt die Regel
vor jedem Treffer wie die linke Spalte, und die Streckung hält dort nie; schlechter als das Stapeln wird sie nach der
Rechnung nicht. Schon in den Mitschnitten nehmen 685 der 1.076 Raidwides mindestens 30 %.

### Rückhaltung für Schaden: der letzte Einschub gehört der Abwehr

**Eine Rückhaltung, die einen Einschub für Schaden freihält, verschiebt die Abwehr bis zum letzten Einschub vor dem
angekündigten Treffer und gibt sie dort frei.** Sie gilt für Dunkelritter, Revolverklinge, Maschinist, Dragoon, Viper,
Schnitter und Samurai (Tabelle „Die Sonderregeln je Job“).

*Der Fehler davor:* Die Flächenabwehr öffnet nur für einen angekündigten Treffer (`AutoStatus.DefenseArea`), die
Einzelabwehr für einen Tankbuster, einen Pull oder ohne lebenden Heiler. Eine Rückhaltung, die in diesem Pfad ohne Blick
auf den Treffer hält, verwirft damit fast nur angekündigte Treffer. In zwölf Spuren aus dem Dezember 2026 stand die
Flächenabwehr in 79 Lagen offen, während eine solche Rückhaltung hielt: Maschinist 30, Schnitter 30, Dunkelritter 19.
In 20 davon stand noch in der letzten Sekunde vor dem Treffer „nichts gewählt“ in der Spur, darunter Diamantenstaub von
Shinryu, der ungemindert 89 % der maximalen LP nimmt, während der Maschinist Taktiker für Wildfire zurückhielt. Seine Rückhaltung
stand auch dann, wenn Wildfire nur bereit war, also außerhalb jedes Schadensfensters.

*Die Regel:*
- **Wie lange der Pfad noch offen steht,** sagt der früheste angekündigte Treffer: bei einem Zauber der Rest seiner
  Wirkzeit abzüglich eines GCD, weil die Erkennung dort schließt (`IsHostileCastingBase`); bei einer Vorhersage von
  BossModReborn und bei einem großen unterbrechbaren Zauber bis zum Zeitpunkt des Treffers abzüglich der gemessenen
  Laufzeit eines Drucks zum Server. Ein Marker nennt keinen Zeitpunkt: Der Pfad gilt als gleich zu Ende.
- **Wann der nächste Einschub kommt:** nach dem nächsten GCD, dazu dessen Wirkzeit, wo er eine hat, und zweimal der
  gemessene Abstand zweier Drucke (`TankbusterForecast.PressSpacing`) – einmal für den GCD selbst, einmal für eine
  Fähigkeit, die der Abwehr dort zuvorkommt. Vor der ersten Messung wartet die Abwehr nicht.
- Reicht die offene Zeit nicht bis dahin, ist der jetzige Einschub der letzte, und die Abwehr geht vor. Sonst geht der
  Schaden zuerst.
- Ein Pull ohne Tankbuster hat keinen letzten Einschub; dort hält die Rückhaltung wie zuvor und weicht der Schranke.
- Der Handbefehl für Flächen- oder Einzelabwehr wartet nie auf Schaden.
- Die Schranke (Gefährdungsklasse 1) gilt daneben weiter und öffnet früher.

*Im Kampf:* Bei fünf Sekunden Vorwarnung (Voreinstellung „Area mitigation lead time“) gehen zuerst die Schadensfähigkeiten, und
Reflexion, Dunkler Bote, Wackeres Herz, Taktiker, Zerlegen oder Zermürben fallen ein bis zwei GCDs später, vor dem
Treffer – eine Minderung auf dem Gegner nur, wenn er dann noch in Reichweite steht (Reflexion 5 y um den Tank, Zermürben
10 y; Zerlegen braucht ihn als Ziel). Bei einem Zauber öffnet der Pfad einen GCD lang; steht er zu Beginn eines GCD offen, geht die Abwehr sofort,
in dessen zweiter Hälfte wartet sie auf den nächsten.

*Abwägung:*

| Option | Stärke | Schwäche |
|---|---|---|
| Nullvariante: halten, bis jemand in Gefährdungsklasse 1 käme | Schaden im Promillebereich (Überschlag beim Dunkelritter) | jeder überlebbare Raidwide im Burst trifft ungemindert; was danach folgt, trifft eine geschwächte Gruppe |
| Rückhaltungen streichen | die Abwehr geht im ersten Einschub | Schaden verliert den Einschub auch dort, wo danach noch einer frei war |
| Option für Schaden, ab Werk aus | überlässt die Wahl dem Spieler | eine Wahl mit einem Preis auf jeder Seite, die es nicht braucht |
| **letzter Einschub gehört der Abwehr** (gewählt) | Schutz wie ohne Rückhaltung; der Schaden behält jeden Einschub, neben dem ein zweiter frei ist; die Minderung beginnt näher am Treffer und deckt mehr von dem, was danach kommt | verschiebt BossModReborn die Vorhersage nach vorn, während die Abwehr wartet, fehlt sie bei diesem Treffer – vorher fehlte sie bei jedem; springt der Gegner vor dem letzten Einschub aus der Reichweite oder wird er unanvisierbar, fehlt eine Minderung, die auf ihm liegt (Reflexion, Zermürben, Zerlegen), ebenso, während sie im ersten Einschub gelandet wäre |

*Falsifikation:*
- *Kein Defekt, weil die Schranke greift:* widerlegt, sie fragt nach Gefährdungsklasse 1, und in 20 Lagen fiel bis in
  die letzte Sekunde nichts.
- *Der spätere Einschub kommt nicht:* Ohne Ziel in Reichweite läuft kein GCD, jeder Moment ist ein Einschub, und die
  Rechnung endet bei zwei Druckabständen vor Schluss. Wer nach dem Einschub betäubt wird, verliert die Abwehr; das trifft
  auch die Fassung ohne Rückhaltung, wenn sie den Druck nicht mehr absetzt.
- *Ausgeliefert, und nichts ändert sich:* Die Spur nennt die Rückhaltungen in „holding:“; nach der Änderung steht dort
  keine von ihnen mehr in der letzten Sekunde vor einem angekündigten Treffer (Vorhersage zu A1309).

*Ausgenommen:* Rückhaltungen, die keinen Einschub für Schaden freihalten – die Streckungen, die wartende Barriere des
Dunkelritters (Konzept 10), Abschütteln (Konzept 09), die große Abwehr im Pull –, und die Burst-Einstellung von Barde,
Pictomancer und Tänzer, deren Text ohne Ausnahme gilt.

### Warum die Schranke so misst

- **Der gemessene Anteil wird unter der Minderung gelesen, die beim Einschlag noch steht.** Gespeichert ist
  der höchste je gelandete Anteil, zurückgerechnet um jede bezifferte Minderung und Erhöhung der
  Maximalgesundheit, die damals lag, und nur angehoben (Konzept 13, „Erwarteter Anteil“, A441). Eine Minderung,
  die kein Wirktext beziffert, wird beim Lernen nicht herausgerechnet; der gespeicherte Wert fällt dann zu klein
  aus. Zur sicheren Richtung trägt der Höchstwert über alle Treffer.
- **Klasse 1 schon jetzt zählt mit,** auch ohne gemessenen Treffer: Wer dort steht, stirbt am nächsten Treffer (Konzept
  07, „Gefährdungsklassen statt einer Kette von Kurzschlüssen“). Damit weicht die Rückhaltung auch vor ungemessenen
  Zaubern und im Dauerstrom eines Gruppenpulls.
- **Einzelabwehr nur für Spieler und Tanks:** Sie wird für einen Tankbuster oder die eigene Gefahr
  geöffnet, und vieles, was sie zurückhält, wirkt nur auf den Wirkenden (Camouflage, Rampart); für einen Damage
  Dealer in Gefahr antwortet die Heilkette, auch mit den Einzelmitteln, die auf andere gehen (A1372):
  - *Heiler:* Ein Mitglied der kritischen Klasse öffnet die Einzelheilung, und darin stehen Göttlicher Segen und
    Tetragrammaton (Weißmagier), Celestial Intersection (Astrologe), Taurochole und Haima (Weiser), Excogitation
    (Gelehrter). Die Heilzielwahl stellt ihn nach vorn (Konzept 07). Wasserschleier bleibt der Einzelabwehr: Er mindert
    15 % und heilt nicht, und bei wenigen LP rettet die Heilung mehr.
  - *Tanks:* Die Hilfe folgt der Einstellung des Spielers, deren Text bindet. Urflackern geht im Heilpfad nach Gefahr,
    Intervention nach ihrer Schwelle, The Blackest Night nur mit „Use The Blackest Night on lowest HP party member during
    AOE scenarios“ (ab Werk aus). Herz des Korunds geht mit „Full target usage“ auch im Heilpfad auf ein Mitglied der
    kritischen Klasse (Konzept 09, „Hilfe für das Ziel eines Tankbusters“).
  - *Wen erst der angekündigte Flächentreffer in die kritische Klasse brächte:* Fehlen ihm LP, heilt RSR ihn vor dem
    Treffer (`AnnouncedHitCallsForHealFirst`), und zwar mit Flächenheilungen: Die Vorausheilung setzt nur deren Flaggen. Einzelheilungen
    bekommt er vor dem Treffer erst, wenn seine eigene Schwelle greift. Steht er voll, nimmt der Treffer über
    85 % und droht allen; dann antwortet die Gruppenminderung. Eine Einzelbarriere deckte einen von acht.
  - *Ausgeschlossen:* die Schranke der Einzelabwehr für Damage Dealer zu öffnen. Sie gibt den Weg für alles frei, was sie
    zurückhält, also auch Camouflage und Schutzwall, die ihm nichts nützen und dem Tank fehlen.
- **Ein angekündigter Tankbuster allein ist kein Grund.** Er ist genau das Signal, das die Einzelabwehr öffnet; wiche
  die Rückhaltung ihm, wäre sie in dem Moment aufgelöst, in dem sie gefragt ist — zwei Tankbuster in Folge verlören
  beide die Streckung.
- **Ein gemessener Tankbuster, der den Tank in die kritische Klasse brächte, ist einer** (A1659), wie beim
  Flächentreffer. Gerechnet wird mit `AimedTankbusterLeaves`: LP jetzt, dazu die Barriere, die beim Treffer noch steht,
  weniger der gemessene Anteil unter der dann noch liegenden Minderung (Konzept 13, „Die Tankbuster-Tabelle“); bleibt höchstens `HealthForDyingTanks`, weicht die Rückhaltung.
  - *Im Kampf:* Der Tank steht bei 55 %, ein gemessener Tankbuster nimmt 50 %. Der Weißmagier hat Göttlichen Segen
    gelegt; mit ihm bleiben rund 10 %. Wasserschleier geht jetzt vor dem Treffer dazu, statt erst danach, wenn der Tank
    in der kritischen Klasse steht. Steht er bei 95 %, bleibt Wasserschleier für den nächsten Treffer.
  - *Wie oft:* Von 188 gemessenen Tankbustern (Stand 25.12.2026) nimmt der mittlere ohne Minderung 33 %, jeder zehnte 68
    % und mehr, vier 85 % und mehr. Ein voller Tank löst die Freigabe also fast nie aus, ein angeschlagener oft.
  - *Preis:* Das zweite Mittel fehlt für einen weiteren Tankbuster in seiner Abklingzeit. Er ist kleiner als ein toter Tank jetzt.
  - *Beim Tank selbst* ändert sich wenig: Ein bekannter Tankbuster löst seine Rückhaltungen im Pull schon, und was er
    wofür nimmt, entscheidet der Plan (Konzept 09, „Gemessener Tankbuster: das geringste Mittel“).
  - *Ohne Antwort* bleibt die Rechnung bei einem nie gemessenen Treffer, bei mehreren zugleich auf denselben Tank und bei einer Vorhersage ohne Aktion; dort gilt Klasse 1.
- **Unverwundbare zählen nicht:** Ein Tank unter Hallowed Ground oder Superbolide steht absichtlich
  niedrig und ist durch den Treffer nicht gefährdet.
- **Einsatzzeit aus dem Aktionsprotokoll, Ladung aus der Wiederaufladegruppe, nie vom Knopf:** Manche
  Knöpfe werden während der Wirkung zu einer anderen Aktion (Liturgy of the Bell zur zweiten
  Auslösung, Macrocosmos zu Microcosmos), deren Abklingzeit nicht die des Auslösers ist. Bei geladenen
  Aktionen (Divine Benison) misst
  die Wiederaufladung nicht die Zeit seit dem Einsatz; deshalb das Protokoll.
  Ob eine Ladung bereit ist, misst die Aufladezeit einer Ladung, wie das Spiel sie nennt (A1593). Die Gesamtzeit durch die
  Ladungen zu teilen gälte nur auf Höchststufe: Das Spiel zählt in ihr auch stufensynchron alle Ladungen, und die übrige Abwehr ruhte weiter,
  obwohl der Auslöser schon wieder bereit ist.
- **Die Dauer ist die, die zur Minderung gehört:** der erste Wert, den der Wirktext nach der Minderung
  nennt. Collective Unconscious gibt dem Ring 18 s und der Minderung 10 s; es zählt die Minderung.
- **Keine neue Zahl:** `HealthForDyingTanks` ist seine Einstellung der Gefährdungsklasse, die Dauern
  stehen in den Wirktexten.
- **Ausgeschlossen: „frei bei großem Treffer"** (A146). Das legte im Fall zweier großer, einzeln tragbarer
  Raidwides im Abstand von 25 s alles auf den ersten und ließ für den zweiten nichts. Ausgeschlossen ist es für die
  Schranke, also für jede Rückhaltung außer der Streckung der Flächenabwehr: Diese gibt vor einem großen Treffer nach
  (A1409, „Gestreckt wird vor kleinen Treffern, gestapelt vor großen“), weil der Preis dort an 1.076 Raidwides gerechnet
  und kleiner als der Gewinn ist; für die übrigen Rückhaltungen gibt es keine solche Rechnung.

### Folgen, bewusst hingenommen


- **Ein Treffer ohne Zauberleiste** wird nur über Klasse 1 erkannt. Die Schranke kann ihn sonst
  nicht vorhersehen.
- **Ein Tankbuster, den der Tank über der Linie übersteht oder dessen Größe nicht gemessen ist,** löst keine Rückhaltung; erst Klasse 1.

### Warum die Schranke für jede Rückhaltung gilt

- *Nullvariante:* Jede Rückhaltung hält auch in Gefahr. Ein tödlicher Treffer während einer Sperre bekam so keine
  weitere Abwehr (A159); verworfen.
- *Schranke nur für Weißmagier und Dunkelritter:* verworfen, weil ein tödlicher Treffer während einer Rückhaltung bei
  jedem Job gleich tötet.
- *Schranke für jede strategische Rückhaltung:* gewählt.
- *Freigabe bei großem Treffer:* für die Schranke verworfen, für die Streckung der Flächenabwehr gebaut („Warum die Schranke so misst“, Punkt „Ausgeschlossen“).
- *Kein Defekt?* Widerlegt durch den tödlichen Treffer während einer Sperre.
- *Option falsch?* Die Schranke liest den höchsten je gemessenen Anteil und weicht eher zu oft als zu selten; der Preis
  ist die Streckung auf diesem Treffer, kein Leben.
- *Ausgeliefert, und nichts ändert sich?* Wenn kein Treffer gemessen ist und niemand in Klasse 1 steht: Ein Treffer ohne
  Zauberleiste wird nur über Klasse 1 erkannt („Folgen, bewusst hingenommen“), und Barde, Pictomancer und Tänzer weichen
  ihr mit eingeschalteter Burst-Einstellung nie (Absatz „Barde, Pictomancer, Tänzer“).


### Woran jede Sicherheitsregel die Wahrscheinlichkeit misst

Seine Präzisierung: Eine Schutzmaßnahme, die Schaden kostet, lohnt, wo ein Treffer angekündigt oder
wahrscheinlich ist. Die Regeln dieses Konzepts messen das so:

| Regel | Maß der Wahrscheinlichkeit |
|---|---|
| Flächenabwehr (`AutoStatus.DefenseArea`) | ein laufender Flächenzauber; mit `MitigateBigAreaCastsEvenIfInterruptible` auch ein unterbrechbarer, dessen gemessener Anteil die größte Barriere übersteigt; ein BossMod-Raidwide im Fenster, dessen Maske ihn oder die Gruppe einschließt oder fehlt („Wann eine BossModReborn-Vorhersage ihn betrifft"); der Befehl „Defense Area" von Hand |
| Einzelabwehr (`AutoStatus.DefenseSingle`) | ein Zauber auf einen Tank (Tankbuster), ein Tankbuster-Marker auf einem Mitglied der Gruppe – beim Tank auch auf dem anderen Tank, dem seine Hilfe gilt (Konzept 09, „Hilfe für das Ziel eines Tankbusters", A328) – oder ein BossMod-Tankbuster im Fenster; beim Heiler für einen unbekannten Zauber nur, wenn der Wirkende der einzige Angreifer seines Ziels oder ein Boss ist (Konzept 09, „Wann die Einzelabwehr der Heiler öffnet“) |
| Heilung vor dem angekündigten Treffer | ein angekündigter, gemessener Treffer brächte ein ungeschütztes Mitglied mit fehlender Gesundheit in Gefährdungsklasse 1 — dieselbe Linie wie die Schranke |
| Schranke der Rückhaltungen | Gefährdungsklasse 1 jetzt, oder ein angekündigter, gemessener Treffer brächte ein ungeschütztes Mitglied dorthin |
| Rückhaltungen für Schaden („Die Sonderregeln je Job“) | der angekündigte Treffer selbst: Sie halten, solange vor ihm noch ein späterer Einschub frei ist, und weichen im letzten; ohne bekannten Zeitpunkt (Marker) sofort |
| Streckung | nach einer Minderung, die sie auslöst (Linderung, Collective Unconscious): sie liegt noch – in der Einzelabwehr auf dem gewählten Ziel – und trägt den nächsten Treffer, bis sie ausläuft oder verbraucht ist. Nach einer reaktiven Heilung (Glockenspiel, Macrocosmos): der nächste Treffer trifft voll, die Heilung folgt (Glockenspiel mit dem Treffer, Macrocosmos beim Ablauf oder mit Microcosmos); zulässig nach Vorgabe 2, solange die Heilung reicht, gemessen an der Schranke. Preis: ein Treffer zwischen Schaden und Rückheilung ohne Minderung |
| Kanalsperre (Paladin, Astrologe) | der angekündigte Treffer steht noch aus (`DataCenter.AreaHitPending`); danach löst sie (Konzept 01, PLD, „Passage of Arms hält bis zum angekündigten Treffer“, und AST, „Collective Unconscious ohne Sperre ab Werk“) |

Die Regeln entscheiden selbst; welche Rückhaltung hält, schreibt `DefenseTrace.log` in „holding:“; ob eine zuletzt hielt oder warum sie wich, führt daneben das Diagnosefenster unter
„Defense hold", und keine Regel liest es.

## Ohne Heiler: den eigenen Tod hinauszögern

**Sachstand.** Lebt in der Gruppe kein Heiler (`DataCenter.AnyLivingHealer`; der Spieler zählt, wenn er selbst Heiler
ist), gilt mit der Option „Without a living healer, spend your defence to stay alive longer" (ab Werk an), für Tanks und
Schadensausteiler:

1. *Die Einzelabwehr öffnet*, sobald ein Gegner den Spieler als Ziel hat und ihn in diesem Kampf ein Gegner getroffen
   hat (`StateUpdater.ShouldAddDefenseSingle`, `DataCenter.UnhealedUnderAttack`, `DataCenter.EnemyHitPlayerThisFight`,
   A818) – nicht erst bei einem Tankbuster oder ab der Pull-Zahl. Als Angreifer zählt jeder lebende Gegner, auch einer, den RSR
   nicht angreift (Konzept 07, „Die Aggro“, A1846): Legt der einzige Gegner Stacheln an oder wird er unverwundbar, schlägt er weiter,
   und die Abwehr bleibt offen; ebenso zählt er in der Pull-Zahl mit. Die übrigen Quellen bleiben, wie sie sind. Das Ziel
   allein genügt nicht (A818): Eine Trainingspuppe hält den Spieler als Ziel und trifft nie; allein daran öffnete die
   Abwehr für jede Rolle, und RSR drückte Schimmerschild, Taktiker (Tactician) und jede andere Selbstabwehr ins Leere.
   Getroffen heißt: ein Effekt-Paket eines Gegners mit Schaden auf ihm, Auto-Angriffe eingeschlossen
   (`Watcher.ActionFromEnemy`); es gilt bis zum Kampfende. *Preis:* Der erste Treffer eines Kampfs ohne Heiler kommt
   ohne Minderung – meist ein Auto-Angriff; ein Tankbuster öffnet die Abwehr unabhängig davon.
2. *Eine Minderung auf ihn geht, sobald sie bis zum nächsten fälligen Tankbuster wieder bereit ist*: eine Ladung bleibt
   übrig, oder die Abklingzeit einer Ladung ist vorbei, bevor ihr Fenster vor dem Treffer beginnt (Wirkdauer weniger ein
   GCD weniger der Dauer der Serie, Konzept 09, „Die Rechnung“). Sonst wartet sie (`BaseAction`, Ablehnung
   „KeptForTheNextTankbuster"). Fällig ist der nächste Tankbuster nach der Vorhersage von BossModReborn, sonst nach dem
   Abstand in diesem Kampf: letzter Treffer plus kürzester Abstand, der vom Kampfbeginn bis zum ersten eingerechnet
   (`TankbusterForecast.NextOnPlayerIn`, gefüttert aus `Watcher`). Ohne Tankbuster in diesem Kampf ist keiner fällig,
   und nichts wartet; blieb er zwei Abstände lang aus, gilt der Kampf als weitergegangen. Mit zwei Abständen lebt er im
   Modell am längsten; Grenzen aus der Streuung der Abstände sind schlechter (Konzept 09, „Ohne Heiler: der Tank“,
   *Die Grenze von zwei Abständen*). Öffnet ein Tankbuster selbst die Abwehr – ein
   bekannter auf ihn (Marker, Liste, gemessene Tabelle), eine Vorhersage, die ihm gilt, sein Befehl
   (`DataCenter.TankbusterOnPlayerOpensDefence`) –, gilt diese Prüfung nicht: Was dann geht, ist für diesen Treffer.

Für den Tank kommen die große Minderung, Schutzwall und die Reserve des Tankbuster-Plans dazu (Konzept 09,
„Ohne Heiler: der Tank“).

Ein lebender Wiederbeleber ändert daran nichts. Die Prüfung gilt je Kampf: Nach seiner Angabe kehrt ein toter
Heiler zwischen zwei Kämpfen zum Startpunkt zurück – nach jedem Trash-Pull ebenso wie nach einem Boss, auch im Allianz-Raid.
Im laufenden Kampf geschieht das nicht (A1661): Von 1.043 Toden im Kampf aus 29 Mitschnitten (Dezember 2026) stand kein
Heiler ohne Wiederbelebung wieder auf und ein einziger Damage Dealer möglicherweise (35 s nach dem Tod, ohne
Schwäche). Ein lebender Heiler, der die Gruppe vom Startpunkt aus nicht erreicht, braucht deshalb keine Regel. In
Prüfungen und Normal-Raids ist der Bosskampf ein durchgehender Kampf, Trash ist dort selten.

**Seine Angaben** (25.10.2026). *Hinweis:*
„ist berücksichtigt, dass der tank mehr minderungen nehmen muss, wenn heiler tot ist und kein rezzer für heiler
bereitsteht?" – ohne Heilung bleibt jeder Schaden. *Hinweis:* „vielleicht hat ja ein anderer spieler eine phoenixfeder
oder man selbst. dann muss man das eigene sterben lange genug hinauszögern, bis sich die möglichkeit bietet, zu rezzen."
– das Maß ist die Zeit, die er nach dem Heiler noch lebt. *Hinweis:* „es geht um EINEN kampf. zwischen den kämpfen kann
der heiler zurück zum ausgang bei instanzen gehen. auch bei ally-raids. also muss nicht zwischen trashmob-pulls und boss
unterschieden werden. nur bei prüfungen und normal-raids ist es ein durchgehender kampf, da sind dann aber seltener
trashmobs."

**Mechanik** (Status je Quelle). *Return:* in PvE nicht nutzbar, solange man selbst oder ein Gruppenmitglied im Kampf
ist; in einer Instanz zum Startpunkt (Fan-Wiki consolegameswiki, „Return"; deckt sich mit seiner Angabe). *Phönixfeder*
seit Patch 7.3 (05.08.2025): im Kampf nutzbar in 4er-Dungeons, 4er-Prüfungen, Feldoperationen und weiteren Inhalten,
nicht in 8er-Prüfungen und Raids; 8 s Wirkzeit, 15 Yalm, 360 s Wiederverwendung, geteilt mit den Arzneien (Fan-Wiki
consolegameswiki, „Phoenix Down", Patch-Historie dort; kein offizieller Text gesichtet). Ob ein anderer Spieler eine
Feder trägt, sieht der Client nicht.

**Warum.** Mit Heiler füllt sich, was er verliert, wieder auf; eine Minderung lohnt dort, wo der Heiler nicht
hinterherkommt – das messen beim Tank Pull-Rückhaltung und Plan. Ohne Heiler ist jeder Treffer endgültig, und wie lange
er lebt, hängt an der Summe dessen, was seine Minderungen über den Kampf abfangen. Eine Minderung, die bereit liegt,
ohne dass sie gebraucht wird, verschenkt Laufzeit – außer, ein Tankbuster kommt in ihrer Abklingzeit: Er nimmt mehr als
die Autoattacken im selben Fenster, und was ihn abdeckt, deckt die Autoattacken danach mit. Daher die Prüfung auf den
nächsten fälligen Tankbuster statt einer Rückhaltung nach Gesundheit.

**Bilanz im Kampf.** Gerechnet ist der Tank (Konzept 09, „Ohne Heiler: der Tank“, Modell und Bilanz): Er lebt nach dem
Tod des Heilers länger, gegen einen Boss mit Tankbustern gut ein Viertel, gegen einen ohne gut ein Drittel. Für
Schadensausteiler ist die Regel nicht gerechnet (ein Heiler als Spieler zählt selbst als lebender Heiler, für ihn gilt
sie nie); es trägt die Herleitung unter *Warum*. Der Heiler einer Begleitgruppe zählt auch mit
„Heal and raise party NPCs" aus als lebender Heiler (`DataCenter.AnyLiving`, A1661): Der Schalter sagt, ob der Spieler
die Begleiter heilt, nicht, ob ihr Heiler ihn heilt. Ohne diese Zählung gäbe der Tank neben einem heilenden
Begleiter Pull-Rückhaltung, Staffel und Plan-Reserve auf, und die früh gegebene Abwehr fehlte später im Pull oder beim
Tankbuster. Dasselbe gilt für den Tank der Begleitgruppe (`NoTankBeside`). Allein unterwegs gilt die Regel, weil dort
niemand heilt.

**Eine Rückhaltung für Schaden hält auch ohne Heiler** (`HoldSingleDefenseForDamage`), bis der Spieler in der kritischen
Klasse steht oder der letzte Einschub vor einem angekündigten Treffer kommt. Sie dauert einen Einschub bis rund 8 s
(Überhitzung, die laufende Folge des Schnitters), die gehaltenen Mittel kehren nach 90 bis 120 s zurück: Die Abwehr
verschiebt sich um weniger als ein Zehntel ihrer Abklingzeit und fällt nicht aus. Sie dafür mitten in den Burst zu
setzen, kostete Schaden in jedem Fenster und verlängerte den Kampf ohne Heiler. *Gegenthese:* Ohne Heiler ist jeder
Treffer endgültig. Er ist es auch einige Sekunden später; gezählt wird, wie viel die Abwehr über den Kampf abfängt, und
das bleibt gleich.

**Ausgeschlossen.** *Nur ohne lebenden Wiederbeleber:* ob und wann er wiederbelebt, ist das Verhalten eines anderen
Spielers, nach seiner Regel nie ein tragender Grund; eine Feder in fremder Tasche ist unsichtbar; und bis ein
Wiederbelebter heilt, vergehen Wirken, Annehmen und Schwäche. *Trash und Boss getrennt behandeln:* seine Angabe, eine
Regel je Kampf; im Pull ist kein Tankbuster fällig, also greift dort nichts zurück. *Die Abwehr öffnen ohne Prüfung auf
den nächsten Tankbuster:* beim Tank mit regelmäßigen Tankbustern lebt er 70 statt 81 s, mit gemessenen Abständen zwischen 0,4 s kürzer und 4,3 s länger
(Modell, Konzept 09, „Ohne Heiler: der Tank“). *Die Pulls eines Dungeons als eine Kette mit dauerhaft totem Heiler
rechnen* und die Pull-Rückhaltung deshalb unverändert lassen: Auf seinen Hinweis ist jeder Pull für sich zu rechnen
(A361). *Flächenabwehr:* unverändert – das Strecken verteilt Abdeckung auf mehrere Treffer, was ohne Heiler ebenso gilt,
und „Skip mitigation for small area casts" misst den Treffer an der Gesundheit der Mitglieder (`HitDropsBelow`), mindert
also wieder, sobald die Gruppe ohne Heilung tiefer steht.

**Grenzen.** *Prüfgrad:* für den Tank Modell mit Selbsttest, für jede Rolle statisch und Compile; im Spiel nicht
beobachtet. Die Abwehr schreibt in `DefenseTrace.log`, warum sie offen steht und wann der nächste Tankbuster fällig ist.

## Heilung vor dem angekündigten Treffer

**Vor einem angekündigten, gemessenen Flächentreffer wird geheilt, wenn er ein ungeschütztes Mitglied in
Gefährdungsklasse 1 brächte und die Heilung daran etwas ändert** (`DataCenter.AnnouncedHitCallsForHealFirst`,
A292, A1662): Mit voller Gesundheit bliebe es über der Linie der Klasse, oder es überlebte einen Treffer, der es jetzt
tötet. Sonst heilt der Baum erst nach dem Einschlag, an seinen gewohnten Schwellen. Das ist Stufe 2 seiner
Vorgabe, wörtlich: „die aktuelle hp liegt unter dem schadenswert. dann waere aber eine heilung sinnvoll bis max
maxhp." In der Tabelle unter „Die Antwort auf einen eingehenden Treffer" ist das die zweite Zeile; einen Treffer
unter der aktuellen Gesundheit beantwortet die erste mit Deckung, nicht mit Heilung.

**Nötig ist die Regel, weil jede Heilschwelle die Gesundheit liest, die ein Mitglied hat**, keine die, die es
nach dem laufenden Cast haben wird. Ein Mitglied bei 55 % vor einem 45-%-Raidwide steht danach bei 10 %, bevor
eine Schwelle den Treffer sieht.

**Die Linie ist die der Gefährdungsklasse 1, nicht null.** Seine Bedingung ist der tödliche Treffer; gefragt
wird wie bei der Schranke der Rückhaltungen (A159, A283) schon an `HealthForDyingTanks`, in der sicheren
Richtung: Wer nach dem Treffer bei wenigen Prozent steht, fällt am nächsten Tick. Eine Heilung landet dann auf
fehlender Gesundheit — dem Mitglied fehlen mindestens eins minus Trefferanteil minus Linie, vor einem
45-%-Treffer bei der Voreinstellung 15 % also 40 %. Nur ein Treffer nahe seiner ganzen Gesundheit lässt wenig
aufzufüllen. Ein Mitglied bei voller Gesundheit löst nichts aus; für es sind Barriere und Minderung die
Antwort, und die Schranke öffnet sie für denselben Treffer.

**Ändert die Heilung nichts, geht die Minderung zuerst** (A1662). Ein Treffer von 90 % lässt einem Mitglied bei 95 %
noch 5 %, einem vollen 10 %: beide in der kritischen Klasse, beide am Leben. Die Heilung nähme dort nur den ersten
Einschub vor der Minderung, die jedem Mitglied 9 % und mehr spart. Liegt die Minderung, rechnet die Regel mit dem
kleineren Treffer neu; bringt volle Gesundheit das Mitglied dann über die Linie, wird geheilt. Steht es bei 85 %, geht
die
Heilung zuerst: Ohne sie ist es tot, mit ihr steht es bei 10 %.
- *Wie oft:* 7 % der 583 gemessenen Flächentreffer nehmen 85 % und mehr (Stand 25.12.2026); nur bei ihnen unterscheidet sich die Reihenfolge.
- *Ein Mindestmaß fehlender Gesundheit braucht es nicht:* Ein Mitglied bei 99 % löst nur noch aus, wenn sein letztes
  Prozent die Linie oder das Überleben entscheidet, also bei Treffern in einem Prozent Breite.
- *Preis:* Vor einem Treffer über der vollen Gesundheit, für den keine Minderung bereit ist, wird nicht mehr geheilt.
  Heilung rettet dort nach der Messung niemanden; fiele er kleiner aus als je gemessen, fehlte sie.

**Ausgeschlossen: die Heilschwellen der Flaggen als Linie** (`HealthAreaAbility`, `HealthAreaSpell`; A292). Die
Begründung, sie heile nur, wo der Baum ohnehin heilen würde, einen Cast früher, trägt nicht: Ein 45-%-Raidwide drückt eine Gruppe bei 95 % unter 65 %, also ginge vor jedem
solchen Treffer eine Flächenheilung auf 5 % fehlende Gesundheit — eine direkte fast ganz verschwendet, ein HoT
um seinen Sofortanteil. Sein Hinweis (15.10.2026): „bei aoe-hots noch evtl. vertretbar, bei direkt aoe-heals jedoch
verschwendung". Dieselbe Heilung nach dem Einschlag landet auf fehlender Gesundheit.

**Ausgeschlossen: HoTs vor einem ungefährlichen Treffer gesondert zulassen.** Vor dem Treffer gewirkt, verliert
ein HoT seinen Sofortanteil an volle Gesundheit; nach dem Treffer gewirkt, wirkt er ganz, und seine Ticks setzen
etwa einen GCD später ein. Für einen Treffer, der niemanden gefährdet, gibt es keinen Grund, den Sofortanteil
herzugeben. Barrieren vor dem Treffer kommen über die Abwehrkette, nicht über diese Regel. Anders mit einem laufenden
DoT: Dort arbeiten die Ticks des HoT schon vor dem Treffer gegen die des DoT („Aufbau von H1 mit Lernen“, Punkt
„Angekündigte Treffer“).

| Schalter | Frage | Stand |
|---|---|---|
| `Skip mitigation for small area casts` | Öffnet der Treffer die Abwehrkette? | **an** als Vorgabewert |
| `Heal ahead of an announced area cast` | Wird vor dem Treffer geheilt? | **an** als Vorgabewert (der im Kampf sinnvollere Wert, seine Vorgabe vom 29.09.2026) |

**Beide Fragen lesen dieselbe gemessene Größe (A99–A102; Konzept 13,
„Der Maßstab: der gemessene Anteil, mit belegter Obergrenze“), an verschiedenen Linien.** Die Minderung fragt, ob der
Treffer jemanden unter die Flächenheilschwelle drückt (`DataCenter.AreaShareCallsForMitigation`, gelesen von
`AreaCastIsWorthMitigating` und `BmrRaidwideIsSmallListedCast`): Sie kostet eine Abklingzeit und lohnt, wo sonst eine Heilung
nötig würde. Die Vorausheilung kostet Heilung, die auf voller Gesundheit verfällt, und lohnt nur, wo der Treffer
gefährdet.

**Die Barriere zählt hier mit.** In der Heilschwelle zählt sie nicht, weil sie keine Gesundheit herstellt — ein Tank bei
40 % hinter einem Schild steht bei 40 %, sobald der Schild ungenutzt abläuft (Konzept 07,
„Abgrenzung zur Schildanrechnung“). Hier ist die Frage eine andere: übersteht er **diesen** Treffer. Gegen ihn wird die
Barriere verbraucht und fängt ihn ab; sie herauszurechnen hieße, eine Heilung zu fordern, die der Schild bereits bezahlt
hat. Ungeschützt heißt ohne Unverwundbarkeit über zwei GCDs, wie die Heilkette es liest (`IsUnprotectedForHealing`:
Living Dead mit abgeschalteter Rückhaltung zählt nicht, Konzept 09, „Die Living-Dead-Rückhaltung“): Ein Tank unter
Hallowed Ground steht absichtlich tief.

**Die Regel stellt die Frage selbst** (`StateUpdater.AnnouncedAreaCastIsUpForHealing`), statt einen anderswo
abgelegten Wert zu lesen: Sonst hinge sie daran, ob der Verteidigungszweig im selben Bild vorher lief — und der
steht hinter `UseAoeDefense`. Und sie fragt die **unbewerteten** Erkennungen (`IsHostileCastingAreaUnrated ||
IsHostileCastingLargeArea`), nicht `IsHostileCastingAOE`: Die trägt das Minderungsurteil samt seinem Schalter,
und die Regel urteilt selbst über den Treffer (Konzept 13, „Wen die Unterdrückung erreicht").

**Eine Heilung, die nur gegen Ressourcenüberlauf fällt, wartet bis nach dem angekündigten Treffer**
(`CustomRotation.HealForResourceWaitsForAreaHit`, A292): solange Flächenschaden angekündigt und nicht gelandet
ist (`DataCenter.AreaHitAnnounced`, die Erkennung ohne Minderungsurteil). Im Profil haben zwei Heiler eine solche Heilung: der Weißmagier Afflatus Rapture und Afflatus Solace bei vollen
Lilien (`Use Lily at max stacks/about to overcap`) und im Laufen, der Weise Druochole bei drei Stapeln Addersgall. Kurz vor einem Raidwide gewirkt, landete sie auf voller
Gesundheit; nach ihm heilt derselbe GCD, was der Raidwide nahm, und die Blutlilie füllt sich gleich. *Preis:* Bei voller
Leiste steht die Uhr (gemessen, Konzept 01, „Druochole bei drei Stapeln Addersgall“); das Warten kostet die Sekunden bis zum Treffer, bei 5 s ein Viertel einer Lilie oder eines Stapels.
Die Lilie ohne Ziel (`Use Lily if about to overcap and no valid target nearby.`) wartet nicht: Dort geht kein Angriff, der GCD davor ist frei, und die Blutlilie kommt ohne verlorenen Schaden. Für die Heilung nach dem
Treffer bleiben zwei Lilien oder eine, zu der die zweite gleich kommt, und die Uhr läuft wieder; gewartet kostete derselbe Treffer eine Blutlilie. Der Astrologe
braucht die Regel nicht: Die dritte Ladung Essential Dignity des Astrologen fragt die Gesundheit. Afflatus Rapture zum Ablauf von Confession
fällt nach einer Plenary Indulgence aus der Abwehrkette hinter den Treffer, weil diese höchstens so weit
vor ihm liegt wie die Ankündigung: das BossModReborn-Fenster (Voreinstellung 5 s) oder die Restwirkzeit des Casts
(Confession 10 s). Erst eine Ankündigung über 10 s – ein langer Cast, ein Fenster über 10 s, der Befehl „Defense
Area" von Hand – ließe Confession vor dem Treffer enden; dann fiele Afflatus laetitiae vor den Treffer, auf volle
Gesundheit [Schätzung: selten, Flächenzauber über 10 s Wirkzeit sind selten]. Schluss aus den Zeiten, im Spiel nicht beobachtet.

**`DefenseTrace.log` schreibt jede ausgelöste Vorausheilung einmal je Ankündigung**: Aktion, das gefährdete
Mitglied, Trefferanteil (A292); Treffer und Abwehr allein zeigen die Heilungen davor nicht.

**Beim Beschwörer gilt für Lux Solaris die eigene Regel** (Konzept 01, „Wann Lux Solaris zündet“), auch auf dem
Heilpfad.

**Die Heil-oGCD nimmt den ersten Einschiebeplatz, die Minderung den nächsten (A140).** Die Regel setzt auch
`HealAreaAbility`, und der Dispatch fragt Heil-Fähigkeiten vor `DefenseArea`. Das ist Vorgabe 2 in der Reihenfolge, die
sie verlangt: Die Vorausheilung fällt nur, wenn der Treffer jemanden gefährden würde und volle Gesundheit das ändert — genau der Fall, in dem zuerst zu
heilen ist. Gesichert ist damit die Reihenfolge im Platz; die Bedingung „gemindert nur, wo die Heilung nicht reicht“
gilt dem laufenden Strom, nicht dem angekündigten Treffer, vor dem gemindert werden muss
(„Der Verbraucher: vorausberechnete Gesundheit statt zweiter Mechanismus“). Die Minderung eines großen Treffers
verliert dabei keinen Weg, nur einen Platz: Ein angekündigter Cast läuft in der Regel über mehrere GCDs, also über
mehrere Einschiebeplätze. **Verdrängt** wird sie nur, wenn die Ankündigung kürzer ist als ein GCD; für diese Lage steht
die BossModReborn-Vorhersage bereit, die vor dem Cast mindert. Schluss aus Zweigreihenfolge und Castdauer.

**Eine reine Heilung über Zeit nimmt der Abwehr den Platz nicht** (A1687; Ebene alle, meine Ableitung). Wählt der
automatische Heilpfad eine Fähigkeit, die nur über Zeit heilt, und ist die Abwehr offen, geht zuerst die Abwehr und die
Heilung im nächsten Einschub. Hat die Abwehr nichts bereit, geht die Heilung sofort. Grund: Die Minderung hat eine Frist,
die Heilung über Zeit nicht. Vor dem Treffer bringt sie höchstens die Ticks bis dahin, nach ihm alle übrigen; ein
Einschub später gewirkt verliert sie höchstens einen Tick. Reine Heilung über Zeit ist, was nach dem englischen Wirktext
heilt, aber weder sofort noch mit Minderung oder Barriere (`ActionTooltip.HealsOnlyOverTime`): Asylum, Aurora, Whispering
Dawn, Physis und Physis II, Aetherpact, Improvisation. Seraphism zählt nicht dazu, weil es dem nächsten Heilzauber die
Wirkzeit nimmt; Kerachole, Sacred Soil und Collective Unconscious zählen nicht dazu, weil sie selbst mindern.
- *Der Fall (Sigmascape V3.0, 29.12.2026, 14:40:16 bis 14:40:19):* Hauptkanone mit 2,7 s Wirkzeit, ein Mitglied mit einem
  laufenden DoT bei 57 %. Der erste Einschub ging an Asylum, der zweite an Tetragrammaton, Plenary Indulgence kam 0,05 s
  vor dem Treffer und zählte nicht mehr. Der Treffer ließ dem Mitglied 1.782 LP, der nächste DoT-Tick nahm 2.561. Asylum
  hatte bis dahin einen Tick von 1.056 gebracht; Plenary Indulgence hätte 10 % von 16.859 abgezogen, das Mitglied stünde
  bei rund 900 LP.
- *Wie oft* (36 Mitschnitte vom Dezember 2026, sein Weißmagier): Asylum ging 70-mal in einen laufenden Cast, der
  danach mindestens drei Spieler traf; in 14 davon folgte die Minderung erst danach, in 13 noch rechtzeitig, einmal nicht.
- *Optionen:* (0) Reihenfolge lassen: Der erste Platz geht an die Heilung, die am wenigsten eilt. (A) Heilung über Zeit
  hinter jede offene Abwehr (gebaut). (B) Jede Heilfähigkeit hinter die Abwehr: Tetragrammaton käme zu spät, wo volle
  Gesundheit über das Überleben entscheidet. (C) Asylum vor einem Treffer ganz halten: Seine Ticks danach fehlten.
- *Bilanz:* (A) verliert höchstens einen Tick von 80 bis 130 Potenz je Mitglied und gewinnt die Minderung, wo nur ein Platz
  bleibt. Wo zwei Plätze bleiben, tauscht sie nur die Reihenfolge. Es überwiegt (A).
- *Falsifikation:* (1) *Kein Defekt:* widerlegt am Fall. (2) *Option falsch,* weil die Abwehr offen ist, ohne dass ein
  Treffer eine Frist setzt, etwa in einem Pull mit vielen Gegnern: Dort mindert sie ab sofort, und die Heilung folgt
  einen Einschub später; der Tausch kostet denselben einen Tick. (3) *Ausgeliefert, und nichts ändert sich:* Ist die
  Abwehr gestreckt oder in Abklingzeit, wählt sie nichts, und die Heilung geht wie ohne die Regel.
- *Befehl:* Eine von dir befohlene Flächenheilung geht sofort; die Regel gilt nur der automatischen.
- *Spur:* „heal over time waits a weave: <Fähigkeit> behind <Abwehr>“.

*Grenze:* Eine sofort wirkende Heilfähigkeit nimmt den ersten Platz weiter vor der Minderung. Bleibt nur ein Platz bis zum
Treffer, fehlt dann die Minderung; das ist gewollt, weil diese Heilung dort über das Überleben entscheidet.

## Reaktive Gruppenheilung in eine Trefferserie: Glockenspiel, Makrokosmos, Panhaima, Seraphenlehre

**Glockenspiel (Liturgy of the Bell) ist reaktive Heilung, keine Minderung** (Wirktext, The Balance, Basic Guide,
23.10.2026): fünf Stapel für 20 s; jeder Schaden am Weißmagier, höchstens einmal je Sekunde, heilt alle im Umkreis von
20 y um die Glocke mit 400 Potenz; was übrig ist, heilt mit 200 je Stapel beim Ablauf oder beim zweiten Druck.
Abklingzeit 180 s.

- *Der zweite Druck* (A340, Option „Press Liturgy of the Bell a second time when the party needs an area heal", ab Werk
  an): Auf dem Weg der Flächenheilung, vor Refugium, sobald die Glocke mindestens einmal geheilt hat (weniger als die
  fünf Stapel des Statusblatts) und die Gruppe unter seinen Flächenschwellen steht. Damit kommen auf einen einzelnen
  großen Treffer 400 Potenz mit dem Treffer und die übrigen 800 gleich danach, statt nach 20 s auf eine meist schon
  geheilte Gruppe. Vor der ersten Auslösung drückt RSR nicht: Das tauschte 400 je Stapel gegen 200, vor dem Treffer, für
  den die Glocke liegt. Glockenspiel selbst wählt RSR nicht, solange die Glocke steht: Sein Knopf zeigt dann den zweiten
  Druck, und eine erneute Wahl löst ihn aus (Konzept 03, „Folgeaktion auf demselben Knopf“). So kamen alle 39 zweiten
  Drücke in den Spuren vom 05. bis 16.12.2026 zustande, 1 bis 10 s nach dem Setzen, aus der Serienregel (25) oder der
  Flächenabwehr, deren Streckung in Gefahr nachgibt (14); in 34 traf danach noch Schaden innerhalb der Glockendauer –
  etwa Ersticken des Fleisches am 16.12.2026, vier Türme zu 15, 10, 14 und 14 %, alle nach dem zweiten Druck, der 1,5 s
  vor dem ersten fiel. Mit dem zweiten Druck endet auch die Streckung, die Glockenspiel ausgelöst hat (sein Status ist
  fort); die Streckung nach Linderung läuft bis zu deren Ende. Beides folgt seinem Ablauf vom 24.10.2026 und seinem
  Vorschlag vom 23.10.2026 (lohnt nur, solange der Gruppe so viel fehlt – gemessen an seinen Flächenschwellen statt an
  einer neuen Zahl).
- *Der zweite Druck wartet, solange die Glocke noch Auslösungen einer gelernten Serie bekommt*
  (`HitSeries.TriggersLeft`, A1663), außer ein Mitglied steht in der kritischen Klasse oder fällt nach dem Verlauf
  seiner Gesundheit, bevor eine
  Heilung es erreicht. Jeder ausstehende Treffer heilt mit seinem Stapel 400 statt 200, und der nächste kommt spätestens
  nach dem gelernten Abstand der Serie. Bleibt er aus, gilt die Serie nach diesem Abstand als vorbei, und der Druck
  geht. Die Gruppe steht so lange unter seiner Flächenschwelle; die übrigen Flächenheilungen laufen weiter, als nächste Refugium.
  - *Gemessen* (29 Mitschnitte vom 01. bis 24.12.2026, alle Weißmagier darin): Nach 17 von 93 zweiten Drücken traf
    dieselbe Gegneraktion den Weißmagier innerhalb der Glockendauer weiter, zusammen 54-mal; zwei fielen in Serien mit
    16 und 17 weiteren Treffern. Bis zum 16.12. stammen die Drücke in den Spuren aus der erneuten Wahl der Glocke
    (Konzept 03, „Folgeaktion auf demselben Knopf“); ab dem 19.12. sind es 4 von 23 mit 7 weiteren Treffern. Die übrigen
    Drücke
    fielen nach dem letzten Treffer oder ohne Serie; an ihnen ändert die Regel nichts.
  - *Gegenthese – die Gruppe braucht die 800 Potenz jetzt:* Unter der Flächenschwelle (Voreinstellung 75 %) ist niemand
    in Gefahr; wer es ist, hebt das Warten auf. Eine Auslösung bringt nach höchstens einem Serienabstand die Hälfte
    dessen, was der Druck sofort brächte, und die Stapel danach bringen das Doppelte.
- *Mit „Limit Liturgy Of The Bell to multihit party stacks"* (ab Werk aus; bei ihm an, belegt durch die Reihenfolge der Ablehnungen
  am 22.10.2026, A335) geht Glockenspiel auf einen Mehrfach-Sammelmarker, dann vor allen anderen; erkannt werden die
  Markerpfade in `MultiHitSharedPaths`. Dazu kommen zwei Fälle, je eine Option, ab Werk an (seine Entscheidung vom
  25.10.2026 nach der Vorlage in A348, umgesetzt A349):
  - „Also before a hit that would put a party member in danger", Unteroption der Beschränkung: vor einem angekündigten Flächentreffer, den die
    Schranke als gefährlich misst (`AreaDefenseDanger`) und der den Weißmagier erreicht (`AreaHitOnMe`) – als letzte
    nach Vollkommener Ablass, Linderung und Göttliche Umarmung, die den Treffer selbst mindern.
  - „Liturgy of the Bell into an enemy attack that hits in a series", unabhängig von der Beschränkung (A1606): beim ersten Treffer eines Angriffs, der ihn und ein weiteres
    Mitglied gemessen mehr als einmal hintereinander getroffen hat (`HitSeries`, `LiturgyTriggersLeft`), im
    Schutzplatz vor den Angriffsfähigkeiten (Konzept 03, „Schutz und Eigenheilung nach eigener Schwelle gehen vor den
    Schaden“), solange noch Auslösungen ausstehen. Kündigt ein gegnerischer Cast dieser Aktion den ersten Treffer an –
    er erreicht ihn und landet innerhalb des nächsten GCD –, schon davor (A365): Dann löst auch der erste Treffer aus.
    Innerhalb eines GCD kommt ein Einschubfenster, und je später die Glocke fällt, desto mehr ihrer 20 s bleiben für den
    Rest der Serie.
- *Ohne die Beschränkung* kommt es auf dem Weg der Flächenabwehr zuletzt, wenn Plenary, Temperance und Divine Caress
  nicht bereit sind, und hält danach die übrige Abwehr 20 s zurück (Streckung). Vor einen gefährlichen Treffer geht es
  damit von selbst; in eine gelernte Serie ginge es nicht, denn die meisten Serien sind Sofortangriffe, zu denen keine
  Flächenabwehr aufgerufen wird. Die Serienregel ist deshalb eine eigene Option und keine Ausnahme von der Beschränkung:
  Sie beantwortet, wo das Werkzeug am meisten heilt, und das hängt nicht davon ab, ob es sonst auf Marker beschränkt ist.
  Im Kampf: Ein Weißmagier mit den Voreinstellungen legt die Glocke beim ersten der vier Türme von Ersticken des Fleisches,
  und jeder weitere Turm heilt die Gruppe. *Preis:* Ein Raidwide in den folgenden drei Minuten kommt ohne sie. Das wiegt
  weniger: Dort bringt sie eine Auslösung, in der Serie so viele, wie Treffer ausstehen, und in eine leichte Serie geht
  sie nicht (*Die Menge der Serie*). Ausgeschlossen: die Beschränkung ab Werk einzuschalten – sie nähme dem Werkzeug
  jeden gewöhnlichen Raidwide, den die Schranke nicht als gefährlich misst.
- *Dieselben zwei Optionen bei den anderen Heilern* (A468): Astrologe, Gelehrter und Weiser haben dieselbe
  Beschränkung auf Mehrfach-Sammelmarker – „Limit Macrocosmos to multihit party stacks“, „Limit Seraphism …“ und
  „Limit Panhaima …“, ab Werk aus. Ohne eigene Regel blieben ihre großen Werkzeuge in den Serien ohne Marker ungenutzt, die
  die Glocke kennt (A349). Macrocosmos und Panhaima gewinnen wie die Glocke mit jedem weiteren Treffer, Seraphism mit der Dauer der Serie, alle drei vor einem schweren
  (Job-Guide, 31.10.2026): Macrocosmos sammelt 15 s lang die Hälfte des erlittenen Schadens und heilt ihn danach zurück,
  dazu 200 Potenz; Panhaima legt eine Barriere von 200 Potenz, die nach jedem Bruch neu entsteht, bis zu fünfmal in
  15 s, und heilt 100 je übrigem Stapel; Seraphism heilt 20 s lang alle im Umkreis und macht Adloquium und Concitation
  zu Sofortheilungen. Wie beim Weißmagier je Job zwei Optionen, ab Werk an: unter der Beschränkung vor
  einem angekündigten Flächentreffer, den die Schranke als gefährlich misst und der den Heiler erreicht
  (`AreaDefenseDanger`, `AreaHitOnMe`), und unabhängig von ihr in eine gelernte Serie („Macrocosmos into an enemy attack
  that hits in a series“, ebenso Seraphism und Panhaima; `HitSeries`, `CustomRotation.HitSeriesHitsLeft`) –
  auch außerhalb der Abwehrflagge (Macrocosmos ist ein GCD und geht im allgemeinen Platz, die beiden anderen im Schutzplatz). Die Serie
  ist so gezählt, wie die Glocke zählt (20 s, ein Treffer je Sekunde, ihn und ein weiteres Mitglied); für die 15 s von
  Macrocosmos und Panhaima reicht die Frage, ob noch Treffer ausstehen. *Im Kampf:* Panhaima fällt etwa
  vor den vier Türmen von Ersticken des Fleisches statt gar nicht. Haima (die
  Einzelfassung) bleibt, wie sie ist: Die Serien auf einem Tank misst die Tankbuster-Tabelle (Konzept 13,
  „Die Tankbuster-Tabelle“), und der Weise setzt Haima bei jeder Einzelabwehr als Erstes (*Die Einzelabwehr des Weisen*).
  *Eine Serie, die die Gruppe trifft und den Heiler nicht, zählt auch für diese drei nicht* (A1665), obwohl Makrokosmos,
  Panhaima und Seraphenlehre den Treffer auf ihn nicht brauchen. In den Mitschnitten vom 01. bis 24.12.2026 stehen
  282 Serien auf die Gruppe eines Heilers (mindestens zwei Treffer auf mindestens zwei Mitglieder binnen 20 s). 85 davon
  nahmen der Gruppe nach dem ersten Treffer im Mittel noch 25 % und mehr; 76 dieser schweren Serien trafen den Heiler
  mehrfach, fünf einmal, vier gar nicht. Eine der vier traf sechs bis sieben von acht Mitgliedern (Retter des Arkadions,
  12 s Abstand), die anderen zwei bis fünf. Gelernt werden solche Folgen auch, wo andere stehen bleiben, statt
  auszuweichen; beim nächsten Mal läge das Werkzeug
  mit 120 bis 180 s Abklingzeit vor einer Folge, der alle ausweichen. *Preis:* In vier Serien in 24 Tagen antworten nur die Heilungen nach den Schwellen.
- *Die Menge der Serie* (seine Vorgabe vom 16.12.2026, Heilungen nach Schwelle und Umfang, Konzept 07,
  „Heilungen über der Schwelle“; Option „Keep the party heal tools out of a light hit series“, ab Werk an): In eine
  Serie geht das Werkzeug – Glockenspiel, Makrokosmos, Panhaima, Seraphenlehre, bei jedem Heiler dieselbe Prüfung – nur,
  wenn der Schaden, den die Serie noch bringt, die Gruppe ohne es unter die Schwelle brächte, ab der eine
  Flächenheilfähigkeit fiele: `HealthAreaAbility` (bei ihm 75 %), unter Heilung über Zeit anteilig zu
  `HealthAreaAbilityHot` gesenkt, wie bei der Flächenheilung selbst. Trägt ein Gruppen-HoT die Gruppe durch die Serie,
  bleibt das große Werkzeug deshalb liegen. Gemessen wird die Gruppe wie bei der Flächenheilung: die vorausberechnete
  Gesundheit, in der Leichtgruppe ihr Mittel, in der Vollgruppe das Mittel der vier niedrigsten. Die Prüfung gilt auch zu
  zweit, wo keine Flächenheilung fällt: Bleiben beide über der Schwelle, braucht es das große Werkzeug ebenso wenig.
  - *Was die Serie noch bringt:* Je Gegneraktion lernt RSR den Gesamtschaden einer Serie an ihm: die Summe aller ihrer
    Treffer im Fenster der Serie, die ihn und ein weiteres Mitglied mit Schaden trafen, auch derer, die weniger als 1 s
    nach dem vorigen kamen und die Glocke nicht auslösen – sie schaden der Gruppe ebenso. Gespeichert als Anteil seiner
    maximalen Gesundheit und ungemindert wie die Flächentabelle: jeder Treffer geteilt durch das, was die Minderung auf
    ihm und auf dem Angreifer beim Eintreffen nach den Wirktexten durchließ, und auf seine maximale Gesundheit ohne
    Erhöhung umgerechnet (Konzept 13, „Antwort“, *Erwarteter Anteil*). Was eine Barriere
    schluckte, zählt mit (Konzept 13, „Der geschluckte Teil eines Treffers“). Eine Minderung ohne Wert im Wirktext wird
    nicht herausgerechnet; der Wert liegt dann zu niedrig, bis eine Serie unter weniger Schutz ihn hebt.
    Gelernt wird der Höchstwert über alle Sitzungen, innerhalb einer Spielversion nur steigend
    (`HitSeriesShareOnPlayer.json`, mit Schichten je Spielversion wie Anzahl und Abstand; senken kann ihn die Revision,
    Konzept 13, „Stufe 6: Senken der nur schützend gelesenen Speicher“); übertrifft eine laufende Serie ihn, steigt er sofort, noch in der Serie. Der
    Rest einer laufenden Serie ist der gelernte Gesamtschaden weniger dem, was sie schon gebracht hat; der Rest einer
    angekündigten ihr ganzer gelernter Gesamtschaden. Gelesen wird er unter der Minderung, die jetzt steht und bis zum
    Ende der Glockendauer anhält, beim Mitglied, das sie am wenigsten schützt. Die Minderung auf dem Angreifer zählt
    für eine laufende Serie nicht, weil deren Angreifer nicht festgehalten ist; der Rest liegt dann zu hoch, in der
    sicheren Richtung. Laufen oder kommen mehrere Serien zugleich, zählt die Summe ihrer Reste. Das Zurückhalten liest
    den Gesamtschaden einsparend; er zählt deshalb nur, wenn die laufende Spielversion ihn mit einer ganzen Serie
    bestätigt hat (Konzept 13, „Maßstab: wofür ein gelernter Wert gelesen wird“). Hat eine der Serien keinen so
    bestätigten Gesamtschaden, gilt sie als schwer: Das Werkzeug geht wie ohne die Prüfung, und die Serie lehrt ihren
    Gesamtschaden.
  - *Im Kampf* (Spur vom 16.12.2026, Zeilen „hit you … of max HP“: gemindert, auf ganze Prozent gerundet; die fünf
    Glocken, die in eine Serie fielen):
    - *Chort im Klyteum,* vier Türme (Ersticken des Fleisches) mit 15, 10, 14 und 14 %, zusammen 53 %: Die volle Gruppe
      käme auf rund 47 %, weit unter 75 %. Die Glocke geht vor dem ersten Turm, wie ohne die Prüfung.
    - *Erdbeben* (Treno-Catblepus), 35 % mit dem ersten Treffer: Die Glocke geht.
    - *Kriegstanz,* 0, 10 und 14 % in 6 s, danach kein Treffer mehr; die Glocke fiel nach dem dritten, mit einer
      gelernten ausstehenden Auslösung. Gelernt sind mindestens die 24 % dieser Serie, gebracht hat sie 24 %: Der Rest
      ist null, solange keine frühere Serie dieser Aktion mehr brachte, und die Glocke bleibt liegen.
    - *Vortex,* fünf Treffer in 4 s mit 0, 0, 0, 1 und 7 %, danach keiner mehr dieser Aktion; die Glocke fiel nach dem
      fünften, mit drei gelernten ausstehenden Auslösungen, und heilte niemanden, der es brauchte – die Lage, die er
      beobachtet hat. Mit dem Gesamtschaden bleibt sie liegen.
    - *Elementarklinge,* sechs Treffer in 2,2 s mit 0 bis 5 %, vier davon weniger als 1 s nach dem vorigen; die Glocke
      fiel 0,4 s nach dem letzten. Mit der Prüfung bleibt sie liegen. 2,9 s danach traf Transzendente Einheit mit 67 %,
      angekündigt nur von BossModReborn; die Flächenabwehr hielt ihr Mittel dafür zurück, weil die Glocke stand
      („holding: … Liturgy still in effect“). Ohne die Glocke wählt die Flächenabwehr ihr Mittel für diesen Treffer
      nach ihren eigenen Regeln („Die Antwort auf einen eingehenden Treffer“).
    [Schätzung: Von den fünf Glocken blieben mit der Prüfung drei liegen, sobald der gelernte Gesamtschaden dem dieser
    Serien entspricht; brachte eine frühere Serie derselben Aktion mehr, ist der Rest größer.]
  - *Selbstprüfung:* Hält die Prüfung ein Werkzeug aus einer Serie zurück, prüft RSR in jedem Frame bis zum Ende dieser
    Serie – der Glockendauer ab ihrem ersten Treffer, bei einer angekündigten ab dem erwarteten –, ob die Gruppe,
    gemessen wie oben, aber an der Gesundheit jetzt, unter die Schwelle fällt. Die Prüfung läuft unabhängig davon, ob
    das Werkzeug bereit ist, und über den letzten Treffer hinaus. Fällt die Gruppe darunter, gilt das als Fehlschlag,
    aus welcher Ursache auch immer: Für diese Gegneraktion hält RSR für den Rest der Sitzung kein Werkzeug mehr zurück,
    und die Spur nennt es („hit series … was held, the party fell to …“). Bleibt sie darüber, nennt die Spur den Erfolg
    („hit series … held to its end: the party lowest at …“); jedes Zurückhalten nennt sie einmal je Serie („hit series …
    called light“). Innerhalb der Serie steuert die Regel ohnehin nach: Fällt die Gruppe, sinkt ihr Maß, und das Werkzeug
    geht, solange noch Auslösungen ausstehen; bringt die Serie mehr als gelernt, steigt der gelernte Gesamtschaden und
    mit ihm der Rest. *Preis eines Irrtums:* Die Flächenheilungen nach den Schwellen laufen weiter; nur das große
    Werkzeug kommt später und sammelt weniger Auslösungen. Eine Ursache außerhalb der Serie als Fehlschlag zu werten,
    kostet für diese Aktion die Rückhaltung, nie Gesundheit.
  - *Gegenthese 1 – Sein Anteil gilt nicht für die Gruppe:* Ein Tank nimmt weniger, ein Schadensausteiler mehr. Die Serie
    zählt nur Treffer auf ihn und ein weiteres Mitglied, also gemeinsame Treffer; die Gruppe ist über das Mittel
    gemessen, und ein einzelnes Mitglied, das tiefer fällt, fängt die Einzelheilung. Wo das nicht reicht, fällt die
    Gruppe unter die Schwelle, und die Selbstprüfung beendet die Rückhaltung für diese Aktion. Hält nicht.
    *Gegenthese 2 – Der gelernte Gesamtschaden ist ein Höchstwert:* Er überschätzt eine Serie, von der ein Teil
    ausgewichen wird; das Werkzeug geht dann eher, in der sicheren Richtung. *Gegenthese 3 – Die Rückrechnung kennt
    nicht jede Minderung:* Der Wert liegt dann zu niedrig, und die Rückhaltung kann falsch sein, bis eine Serie unter
    weniger Schutz ihn hebt; die Selbstprüfung erkennt den Fall im ersten Kampf, in dem er die Gruppe unter die
    Schwelle bringt. Hält nicht. *Gegenthese 4 (ausgeliefert, und nichts ändert sich):* Gehen die Werkzeuge nur in
    schwere Serien, ändert sich nichts. Die Zeilen „called light“, „held to its end“ und „was held, the party fell“
    zeigen jede Serie, aus der sie blieben, und die Zeile „bell into a hit series“ den Rest und die Gruppe; die Spur vom
    16.12.2026 trennt leichte von schweren Serien (oben).
- *Die Gesundheit der Gruppe beim Setzen* zählt für die Platzierung nur über die Menge der Serie, für den zweiten Druck
  unmittelbar. Die 2000 Potenz sind kein einzelner Heilstoß, sondern fünf Auslösungen zu 400, jede erst nach einem
  Schaden am Weißmagier; die Glocke muss also vor den Treffern stehen, wenn die Gruppe meist noch voll ist, und jede
  Auslösung heilt frischen Schaden.
  Überheilt wird, wenn nur der Weißmagier getroffen wurde (etwa ein Schaden über Zeit auf ihm allein) – das hängt an der
  Art des Schadens, nicht an der Gesundheit beim Setzen. Die übrigen Stapel (200 je Stapel) lohnen nur, solange der
  Gruppe so viel fehlt; deshalb folgt der zweite Druck den Flächenschwellen. Eingeordnet als sein Vorschlag vom
  23.10.2026:
  „es würde sich also nur lohnen, wenn die gesundheit der gruppe weit unten ist, so dass 2000 potenz heilung voll heilt, aber nicht überheilt, oder nur minimal".
- *Vor einem bekannten Treffer, der die Gruppe fast leert,* bringt Glockenspiel 400 Potenz durch den Treffer selbst und
  gleich danach 800 durch den zweiten Druck (`LiturgyOfTheBellPvE_28509`, Folgeaktion, 1 s Abklingzeit) – 1200 sofort
  auf eine Gruppe, der fast alles fehlt, statt 800 nach 20 s auf eine meist geheilte. Bedingungen: Der Weißmagier wird
  getroffen (nur Schaden an ihm löst aus), die Gruppe steht im Umkreis der Glocke, und der Treffer ist vorher bekannt
  (gelernte Flächentabelle, BossModReborn-Vorhersage). Solche Treffer gibt es: Seine gelernte Flächentabelle vom
  24.10.2026 führt fünf Gruppentreffer ab 80 % der maximalen Gesundheit (Uneven Footing 95 %, Thirty Souls 89 %, Divine
  Judgment 87 %, Panzer Vor 84 %, Hollow Omen 83 %) und 23 weitere ab 60 %; ob einer davon die Gesundheit auf eins setzt
  statt Schaden zu machen, zeigt die Tabelle nicht. Eingeordnet als sein Vorschlag und Hinweis vom 24.10.2026:
  „es gibt neben den mehrfachhits doch hits, die die gesundheit stark senken (z.b. auf eins). wenn die bekannt sind, und
  glockenspiel vorher gewirkt wird, kommt der schaden, danach der automatische heal und danach dann der zweite teil
  aktiviert, der weiter hochheilt."
- *Die Serie, wie die Glocke sie zählt:* ein Treffer derselben Gegneraktion, der ihn mit Schaden trifft und dazu ein
  weiteres Mitglied, höchstens einer je Sekunde („can only be triggered once per second", Wirktext), innerhalb der Dauer
  der Glocke ab dem ersten (`DefensiveValues`, 20 s). Gelernt je Gegneraktion über alle Sitzungen (`HitSeriesOnPlayer`),
  innerhalb einer Spielversion nur steigend; das erste Treffen lehrt. Eine Serie auf ihm allein zählt nicht – die Glocke heilt die Gruppe. Ein
  Treffer, den eine Barriere ganz schluckt, löst die Glocke nicht aus
  („The healing blossom will not heal if damage is entirely absorbed by barriers", Fan-Wiki consolegameswiki, gelesen
  25.10.2026). In die Zahl der Serie geht er trotzdem ein, sobald das Spiel ihn meldet (ein Schadenseintrag
  mit null), in ihren Gesamtschaden, sobald der Verlust der Barriere feststeht: Die Länge der Serie gehört dem Gegner, nicht dem Schild,
  und „noch ausstehend“ ist die gelernte Länge weniger das, was gelandet ist. Zählte er nicht, stünde die Serie nach drei
  geschluckten Treffern noch bei null: Am 24.12.2026 fiel die Glocke 3,8 s nach dem letzten von drei Einschlägen von
  „Knallender Impakt“ („6 trigger(s) to come“) und beim letzten der fünf von „Vortex“ („4 trigger(s) to come“); beide
  lösten nur beim Ablauf aus. Dazu verdoppelte ein geschluckter Treffer in der Mitte den gelernten Abstand („Chemiebombe“
  3,1 auf 5,9 s), und jede spätere Serie galt so viel länger als laufend. Eine Folge, die niemandem etwas nahm, auch
  keiner Barriere, lehrt nichts (2 von 263 Serien in 29 Mitschnitten; 93 enthielten einen Treffer mit null).
  *Preis:* Steht der Schild auch für die übrigen
  Treffer, erwartet RSR mehr Auslösungen, als kommen; ohne die Zählung erwartete es noch mehr. Die meisten Serien in seinen Kämpfen sind Sofortaktionen ohne Wirkzeit, die die
  Flächentabelle gar nicht misst (Konzept 13, „Treffer unter einer anderen Id als der Cast"); für sie bleibt der erste Treffer der
  früheste Zeitpunkt. Unter Stufe 90 gibt es die Glocke nicht (Job-Guide); dort ändert keine Regel zu ihr etwas.
- *Erkennen und speichern* (seine Frage vom 25.10.2026, wie solche Mechaniken als anwendbar abgelegt werden): Das tut
  `HitSeries` im Kampf selbst. Jeder Treffer einer Gegneraktion, der ihn mit Schaden trifft und dazu ein weiteres
  Mitglied, zählt in die laufende Serie dieser Aktion; zählt sie mehr als einen, schreibt RSR die Zahl in
  `HitSeriesOnPlayer.json`, je Aktion den Höchstwert über alle Sitzungen. Ab dem nächsten Treffen weiß die Regel, dass
  diese Aktion in Folge trifft, und wie oft. *Ausgeschlossen:* eine Serie schon beim ersten Sehen aus mehreren Casts
  derselben Aktion abzuleiten. Ob solche Casts zusammen genommen werden (Türme) oder einzeln auszuweichen sind
  (nacheinander fallende Flächen), zeigt der Cast nicht, und eine Glocke vor einer ausgewichenen Folge heilt niemanden,
  bei 180 s Abklingzeit. Gelernt wird nur, was ihn und die Gruppe tatsächlich getroffen hat.
- *Wann eine Serie vorbei ist (A732):* sobald seit ihrem letzten gezählten Treffer – geschluckte eingeschlossen – mehr Zeit vergangen ist als der
  größte Abstand zwischen zwei gezählten Treffern, den RSR bei dieser Aktion je gemessen hat
  (`HitSeriesGapOnPlayer.json`, innerhalb einer Spielversion nur steigend). Bis dahin gilt sie bis zum Ende der Glockendauer. Grund: Die gelernte
  Zahl ist der Höchstwert über alle Treffen. Fällt eine Serie kürzer aus – ein Teil wurde ausgewichen, zwei Gegner
  wirkten sie beim Lernen zugleich, eine andere Phase –, gälten bis zum Ende der 20 s noch Auslösungen als ausstehend,
  und Glockenspiel, Panhaima, Makrokosmos oder Seraphenlehre könnten nach dem letzten Treffer gehen, 120 bis 180 s
  Abklingzeit ohne Wirkung. Seine Mitschnitte vom 11.11.2026 zeigen echte Serien im festen Takt (1,1 s, 3,0 s, 3,1 s
  zwischen den Treffern) und gelernte Zweierserien mit 7 bis 10 s Abstand, wiederkehrende Einzelzauber in der
  Glockendauer; für beide endet die Serie nach ihrem eigenen Takt. *Abgebrochen (A1548):* Stirbt der Spieler oder endet der Kampf,
  bevor eine Serie nach diesem Takt vorbei ist, bestätigt sie keinen Wert und widerlegt keinen; sie hebt ihn nur. Sonst zählte ein
  Wipe nach dem zweiten von fünf Treffern als ganze Zweierserie, und nach wenigen sänke die gelernte Zahl. *Gegenthese 1 – Ein Treffer kommt etwas später als je
  gesehen (Verzögerung des Servers):* Dann gilt die Serie kurz als vorbei, und eine Heilung, die auf sie wartet, geht in
  diesem Augenblick nicht; der nächste Treffer zählt in dieselbe Serie, sie gilt wieder als laufend, und der größere
  Abstand ist gelernt. *Gegenthese 2 – Die Zahl selbst sinkt nicht:* Für eine angekündigte Serie (Wirken vor dem ersten
  Treffer) zählt weiter der Höchstwert; die Glocke schätzt ihren Wert dort zu hoch, nicht ihren Zeitpunkt. *Gegenthese 3
  (ausgeliefert, und nichts ändert sich):* Für Serien, die ohne Abstand gespeichert sind, fehlt er bis zum nächsten
  Treffen; bis dahin gilt die Glockendauer.
- *Was die Ergänzungen in seinen Kämpfen ändern* (Protokolle 18.–23.10.2026, A348; darin fiel die Glocke zweimal, beide
  Male auf einen Mehrfach-Sammelmarker, einmal im Moment des Bosstods):
  - *Allianzraid Stufe 100, 22.10.2026, Alexander der Wiedererweckte:* Mehrfach-Sammelmarker auf ihm, die Glocke sofort;
    Super-Sanctus traf dreimal in drei Sekunden (2 %, 29 %, 31 %) – drei Heilungen zu 400 zwischen den Treffern, der
    Rest zwei mal 200. 63 s später Göttliches Urteil, gemessen 87 %: Vollkommener Ablass, Linderung, Göttliche Umarmung,
    gelandet mit 36 %; die Glocke lag in der Abklingzeit. Unverändert, weil der Marker zuerst kam. Käme das Urteil
    zuerst, bekäme es die Glocke – 400 mit dem Treffer und 800 gleich danach –, und der Marker eine Minute später stünde
    ohne sie.
  - *Dungeon Stufe 100, 19.10.2026, Panzerauge:* Augen auf, alle 30–60 s, zuletzt angekündigt mit
    „würde ein Mitglied in Gefahr bringen" (58 %). Kein Mehrfach-Sammelmarker im Kampf: Die Glocke blieb liegen; mit der
    ersten Option fällt sie vor diesen Treffer.
  - *Prüfung ab Stufe 90, 22.10.2026, Tosender Donner:* Tosende Hyperkanone traf zehnmal im Sekundentakt mit bis zu 6 %
    – kein Marker, je Treffer klein. Gelernt, fällt die Glocke beim ersten Treffer, und die fünf folgenden mit Schaden
    lösen aus: 2000 Potenz über die Serie statt keiner.
  - *Dungeon Stufe 100, 25.10.2026, Chort im Klyteum* (sein Protokoll und sein ACT-Mitschnitt, A365): vier Türme,
    Ersticken des Fleisches (#48882), jeder aus einem eigenen Cast eines unsichtbaren Helfers (5,7 s im Mitschnitt, 6,0 s im Blatt), 3 s versetzt; alle
    vier Mitglieder standen darin. Je Turm 17–19 % der Maximalgesundheit bei ihm und den Angreifern, beim Tank 2–7 %;
    den zweiten schluckte bei ihm und beim Tank Göttliche Umarmung ganz. Die Glocke blieb den ganzen Kampf liegen (Chort
    fiel 70 s nach den Türmen). Grund: Die Aktion war ungelernt – das erste Treffen lehrte (gelernt: 3, ohne den
    geschluckten Turm) –, und auf dem Weg der Flächenabwehr hielt die Streckung nach Linderung sie bei jedem Turm
    zurück; gemessen am Turm (18 %) war keiner gefährlich. Beim nächsten Treffen fällt sie vor dem ersten Turm, sobald
    dessen Cast ihn erreicht und im nächsten GCD landet, sonst mit dem ersten Turm. Gemessen in diesem Kampf: Seine
    Heilung mit 400 Potenz auf die Gruppe (Afflatus laetitiae) brachte je Mitglied 32 000–36 000 LP, unter Linderung 38
    000–40 000; ein Turm nahm einem Angreifer rund 33 000. Jede Auslösung heilt also etwa einen Turm, und die Türme
    lagen höchstens 9 y vom ersten entfernt, alle im Umkreis einer dort gesetzten Glocke. Göttliche Umarmung zwischen
    den Türmen kostet eine Auslösung (der Stapel heilt dann am Ende mit 200 statt mit 400), ihre Barriere verhindert
    aber 31 000–34 000 je Mitglied; sie bringt mehr, als sie nimmt, und bleibt ohne eigene Regel.
- *Warum so:* Die Glocke ist reine Heilung; liegt sie, schützt sie niemanden. Nachgespielt über seine Weißmagier-Kämpfe
  hätte keine der Ergänzungen einem späteren Mehrfach-Sammelmarker die Glocke genommen (A348). Gegenpositionen: *The
  Balance* will möglichst viele Auslösungen je Einsatz – ein Einzeltreffer bringt eine; das trägt in Inhalten mit
  häufigen Mehrfach-Sammelmarkern, dort schaltet er die erste Option ab, und die Serie erfüllt den Grundsatz besser
  als der Marker allein. *Die Schranke misst pessimistisch* – den höchsten je gemessenen Anteil, zurückgerechnet auf
  ungemindert und gelesen unter der Minderung, die beim Einschlag schon steht, aber vor der, die sie selbst auslöst
  (Urteil: 87 % gemessen, 36 % gelandet; „Warum die Schranke so misst“); der zweite Druck folgt seinen Flächenschwellen,
  auf einen mild gelandeten Treffer bleiben die Stapel für den nächsten Schaden. *Ohne Wirkung* bliebe die Glocke, wenn
  der Treffer den Weißmagier nicht erreicht oder ein Schild ihn ganz schluckt – deshalb nur mit Treffer auf ihn, und in
  der Serie zählt nur ein Treffer mit Schaden.

## HP-Trank im Notfall

Ein HP-Trank geht unter seiner eigenen HP-Schwelle aus (`CustomRotation.UseHpPotion`). Der Notfallzweig lässt die
Schwelle fallen und behält nur die Prüfung, dass genug HP fehlen, damit der Trank nicht verpufft. Er gilt für einen
Tankbuster, der den Spieler erreicht: ein Tankbuster-Cast auf ihn, oder ein von BossModReborn vorhergesagter, dessen
Maske ihn nennt; ohne Maske für einen Tank oder ohne lebenden Tank in der Gruppe
(`DataCenter.BMRTankbusterReachesPlayer`, dieselbe Regel wie die Einzelabwehr, A220).

**Ist der Tankbuster gemessen, gilt der Notfallzweig nur, wenn er den Tank in die kritische Klasse brächte**
(`CustomRotation.TankbusterCallsForPotion`, A1664): Es zählt, was der höchste gemessene Treffer unter der Minderung und
Barriere lässt, die beim Einschlag stehen (`DataCenter.AimedTankbusterLeaves`), gegen „Use invulnerability below this
HP“. Sonst wartet der Trank auf seine eigene Schwelle. Ein ungemessener Treffer, ein von BossModReborn
vorhergesagter und einer auf jemanden, der kein Tank ist, öffnen den Zweig weiter ohne diese Frage.
- *Im Kampf:* Der mittlere von 188 gemessenen Tankbustern nimmt 33 %. Ein Tank bei 70 % steht danach bei 37 %, und sein
  Heiler füllt ihn; ein Trank davor heilte höchstens 25 % und sperrte jeden weiteren Trank, die Tinktur und Phönixfeder
  für
  75 s. Dieselbe Lage vor einem Treffer von 68 % (jeder zehnte nimmt so viel) endet bei 2 %: Dort geht der Trank.
- *Gegenthese – der Heiler ist beschäftigt oder tot:* Dann fällt der Tank nach dem Treffer unter die Schwelle des Tranks
  (Voreinstellung 50 %), und der Trank ist noch bereit. Ohne lebenden Heiler geht der Trank auch über der Schwelle, wenn
  der Tank vor dem nächsten Einschub stürbe (Konzept 03, „Die Schwelle nach der Vorhersage, wo kein Heiler lebt“).
- *Gegenthese – der Messwert ist zu klein:* Er ist der höchste je gesehene; ein größerer Treffer hebt ihn sofort. Die Linie liegt bei 15 % statt bei null.

Der Treffer muss den Spieler erreichen (A284): Fragte der
BossModReborn-Teil nur, ob ein Tankbuster kommt, tränke ein Weißmagier bei 60 % für einen Tankbuster auf den Tank — 40 %
fehlen, der Ultratrank heilt in hoher Qualität 25 %, höchstens 39 500 LP, die Prüfung auf fehlende HP ist erfüllt. `DefenseTrace.log` schreibt jeden gewählten
Trank mit dem Zweig, der ihn freigab, und den HP.

## Die proaktive Schicht hängt fast vollständig an BossModReborn

**Vorgabe des Auftraggebers:** „bossmod liefert nicht für jeden boss werte, sondern nur für
unterstützte module. und da ist der abdeckungsgrad in bossmod auch unterschiedlich. sich auf bossmod
zu 100% zu verlassen ist fahrlässig."

**Erhoben am Code (12.10.2026):** Der Baum kennt zwei Ebenen der Abwehr, und die Trennung verläuft genau entlang der
Frage, woher die Vorhersage kommt.

| Ebene | Auslöser | Quelle | Fällt aus, wenn |
|---|---|---|---|
| **proaktiv** — mindern, **bevor** etwas ankommt | `BMRShouldRefreshBefore(BMRTankbusterIn \| BMRRaidwideIn \| BMRDamageIn, …)` bei allen vier Tanks, bei Barde, Maschinist, Tänzer, beim Beschwörer (Schimmerschild) und zentral für Addle, Feint und Reflexion (`ShouldSustainMitigationDebuff`) | BMR | kein Modul, oder ein Modul ohne diese Ereignisart |
| **reaktiv** — antworten, wenn der Cast **läuft** | `IsHostileCastingAOE`, `IsHostileCastingToTank`, `IsHostileCastingTankBusterAtMe`, `IsHostileCastingLargeArea` (großer gemessener Cast), Gegnerzahl in `ShouldSustainMitigationDebuff` | eigene Beobachtung, beim großen Cast die eigene Messung | der Cast ist unterbrechbar und nicht groß gemessen, ungelistet und kürzer als ein GCD, oder außerhalb des Ein-GCD-Fensters |

**Kein Alleinstand, aber eine vollständige Ebene.** Jede proaktive Stelle hat einen reaktiven Nachbarn: Fällt die
Vorhersage aus, kommt die Abwehr **später**, nämlich erst, wenn der Cast läuft und den Vorfilter passiert hat. Das ist
der Unterschied zwischen „vor dem Einschlag gedeckt" und „während des Einschlags gedeckt". Ganz aus fällt sie, wo auch
die reaktive Ebene nichts sieht: ohne Wirkbalken, bei einem unterbrechbaren Cast, der nicht groß gemessen ist, bei einem
ungelisteten Cast unter einem GCD und außerhalb des Ein-GCD-Fensters (Grenze in „Die eigene Messung ersetzt BossModReborn dort, wo sie es kann“).

**Gruppenminderungen nur über diese Ebenen.** Feint, Addle und Reprisal fallen bei jedem Job allein in den
Abwehrpfaden: für einen angekündigten oder gemessenen Treffer und, wo der Pull den Pfad öffnet, über die Gegnerzahl. Das gilt nur beim Tank: Im Rudel ohne
angesagten Treffer hält er Reprisal aufrecht, Nahkämpfer und Magier halten Feint und Addle dort nicht („Der Ausfall ist
still, und das ist der eigentliche Mangel“). Auch der Zweig des Samurai unter seiner
eigenen Gesundheitsschwelle („Health threshold needed to use Tengentsu/ThirdEye outside of AOE mit scenarios.", deren
Text nur Tengentsu und Third Eye nennt) wirkt nur diese beiden, kein Feint; sonst fehlte Feint für den nächsten
Raidwide (A408).

**Eine fremde Minderung derselben Familie zählt wie die eigene (A592).** Troubadour, Tactician und Shield Samba mindern
gleich (15 % ab Stufe 98, je 15 s) und tragen im Wirktext „Effect cannot be stacked with …" für die beiden anderen. Was
das Spiel dann tut, zeigen seine Mitschnitte (25.10. bis 05.11.2026; 36 Würfe von 16 anderen Spielern über eine stehende
fremde Minderung der Familie): **Die neue ersetzt die stehende.** Bei 63 Zielen verschwand die alte im selben
Augenblick, in dem die neue kam, auch mit voller Restzeit, in fünf der sechs Paarungen (Troubadour über Tactician kam
nicht vor); fünfmal lief die alte mit unter
1 s Rest vorher ab; nie standen beide zugleich. Daraus folgt die Regel für die proaktive Ebene: Barde, Maschinist und
Tänzer frischen vor einem angekündigten Raidwide oder Tankbuster nur auf, wenn **keine** Minderung der Familie – gleich
von wem – den Treffer noch abdeckt. Endet eine fremde vor dem Treffer, geht die eigene hinaus und ersetzt sie; das
kostet nichts, weil die neue alles abdeckt, was die alte noch abgedeckt hätte. Die Familie fragt die Regel bei der Aktion
selbst ab (`StatusProvide` mit `StatusFromSelf = false`, dieselbe Liste wie die reaktive Ebene,
`BMRShouldRefreshBefore(vorhergesagt, Aktion)`), sie steht also nur an einer Stelle.
- *Im Kampf:* Mit einem zweiten dieser Jobs in der Gruppe bleibt die eigene für den nächsten Raidwide. Ohne die
  Familienprüfung ginge sie über die fremde, sobald die eigene fehlt – der Treffer wäre ohnehin gedeckt, die Abklingzeit
  (120 s, ab Stufe 88 je ein Merkmal: 90 s) verbrannt, und der nächste Raidwide in dieser Zeit käme ohne. Die reaktive
  Ebene prüft die Familie ebenso.
- *Grenze:* Gelesen wird der Status am Spieler. Hat die fremde Minderung ein Gruppenmitglied verfehlt, das die eigene
  erreichen würde, bleibt es für diesen Treffer ungemindert; die eigene dafür auszugeben hieße, eine Minderung für
  alle beim nächsten Raidwide gegen eine für einen Einzelnen jetzt zu tauschen.
- *Zerlegen des Maschinisten* zählt „Restrict mitigations to not overlap" ebenso gegen die ganze Familie: Ihr Text
  nennt Minderungen, nicht eigene, und eine fremde Troubadour überlappt wie das eigene Tactician.

**Der Ausfall ist still, und das ist der eigentliche Mangel.** Beide Ausfallarten — kein Modul, oder ein Modul, das
Raidwides nicht führt — erreichen den Baum als `float.MaxValue`, und jede Prüfung gegen ein Zeitfenster liest das als
„es kommt nichts". Eine ausbleibende Minderung sieht damit aus wie ein ruhiger Kampf. Die Diagnoseseite „BMR Data" nennt
das aktive Modul und, je Ereignisart, ob es dafür überhaupt eine Vorhersage liefert. Innerhalb der Abwehrpfade hält
`ShouldSustainMitigationDebuff` die Gegner-Debuffs auch über die Gegnerzahl (`MitigationSustainHostileCount`) aufrecht, mit Modul wie ohne, weil
Trash meist keins hat; einen Abwehrpfad öffnet die Gegnerzahl selbst nicht. Aufgefrischt wird, sobald der Debuff auf dem Ziel fehlt oder in so vielen GCDs endet, wie die Einstellung der
Aktion nennt („GCDs left on the DoT or status when it is reapplied"; keine feste Zahl an der Einstellung vorbei,
A340).

**Seine Begründung, wörtlich:** „daher die eigene liste mit dem aoe-schadensausmaß.“ Die Messung je Aktion ist als
**Ersatz** für die fehlende Verlässlichkeit gedacht, nicht als Zusatz — und sie beantwortet zudem eine Frage, die BMR
gar nicht stellt: wie hart der Treffer ist.

**Die eigene Messung ersetzt BossModReborn dort, wo sie es kann: im Cast (A311).** Eine gemessene Größe sagt, wie hart
ein Treffer ist, nicht wann er kommt. Den frühesten Zeitpunkt ohne BossModReborn liefert der Beginn des Casts; ab dort
antwortet die reaktive Ebene, und sie liest die Messung bereits: das Zurückhalten kleiner gemessener Flächen
(„Skip mitigation for small area casts"), große unterbrechbare Casts (`IsHostileCastingLargeArea`, Konzept 13,
„Der Vorfilter davor: der unterbrechbare Cast“), die Vorausheilung und die Plan-Rechnung der Tanks (Konzept 09,
„Gemessener Tankbuster: das geringste Mittel“). Erhoben am 17.10.2026 (A311): Jede der acht Rotationen mit einem
`BMRShouldRefreshBefore`-Zweig (vier Tanks, Barde, Maschinist, Tänzer, Beschwörer) hat dahinter einen Zweig, der beim
laufenden Cast drückt; keine Regel hängt allein an der Vorhersage. Die proaktive Ebene vor dem Cast lässt sich aus der
Messung nicht bauen, weil ihr der Zeitpunkt fehlt. **Grenze:** Ein Treffer ohne Wirkbalken und ohne Modul ist vorher
nicht zu sehen; dort bleibt nur die Heilung danach. Einen Kampfverlauf zu lernen (Zeit vom Beginn oder von einem Cast
bis zum Treffer) wäre ein eigenes Vorhaben, nicht beauftragt. Die einfachere Form, die Daedalus baut – je Mitglied aus
den Abständen früherer Spitzen die nächste vorhersagen (`DamageTrendService.PredictNextSpike`, ab drei Spitzen) –, fände
in seinen Mitschnitten nichts, was RSR nicht schon sieht (A596): Von 4.212 Treffern ab 20 % der maximalen LP auf
Mitglieder (25.10. bis 05.11.2026) kehren nur 9 Reihen ohne Wirkbalken derselben Quelle in festem Abstand wieder; 5
davon sind Auto-Angriffe im Takt von 3 bis 4 s, die der gemessene Schadenseingang in der vorausberechneten Gesundheit
schon trägt, eine ist unregelmäßig, und die übrigen (Eissturm, 29,6 s) haben doch einen Wirkbalken, den eine andere
Figur oder eine andere Aktions-Id zaubert. Die 9 sind eine Obergrenze, weil die Zählung Helfer nicht ihrer Quelle
zuordnet. **Nicht gebaut, auch nach der Erhebung über
alle Inhalte (A1433):** Aus 312 Zeitleisten von cactbot (eac80142d, 07.12.2026; alle Raids, Prüfungen, Allianzen,
Sonderinhalte und die Dungeons mit Zeitleiste) treffen 122 Aktionen ohne eigenen Wirkbalken mindestens viermal in
gleichem Abstand von 4 bis 90 s, ohne dass eine andere Aktion mit Wirkbalken sie in festem Abstand ankündigt. Die ganze
Gruppe treffen davon rund zehn: J Wave (A8S), Gobsway Rumblerocks (A10S), Frenzied Fist und Frenzied Sphere (O4S), Ion
Efflux (O12S), Dispersivity (Tsukuyomi), Exalted Wing (Innocence), Radiate Heat (The Copied Factory), Blazing Rain (P3S) und Levin Drop
(R6S). Der Rest sind Schläge auf einen, Köder und Kegel, denen man ausweicht, und Schaubilder. Aus den aktuellen Stufen
von Savage, Extreme und Ultimate ist keiner ohne Modul dabei.
- *Was RSR dort schon tut:* Eine solche Reihe zählt `HitSeries` von selbst mit; ab der zweiten Begegnung öffnet der erste
  Treffer die großen Gruppenheilungen für die übrigen („Die Menge der Serie“). Es fehlt nur die Gruppenminderung.
- *Was sie brächte (A1668):* In seinen 29 Mitschnitten vom 01. bis 24.12.2026 stehen 75 Reihen ab drei Treffern auf
  mindestens die halbe Gruppe, die nach dem ersten Treffer noch mindestens 10 % der Maximalgesundheit nahmen, im Mittel
  über die Gruppe. Bei 38 ging in den 6 s davor kein Wirkbalken zu Ende. In den 15 s nach dem ersten Treffer, der Dauer
  einer Gruppenminderung, nahm die Gruppe dort im Mittel 33 %; eine Minderung von 10 bis 15 % hätte davon 3 bis 5 % verhindert.
  - *Preis:* Dieselbe Minderung fehlt danach für ihre Abklingzeit (Reflexion 60 s, die übrigen 90 bis 120 s). Das
    schwerste Fenster von 15 s in dieser Zeit brachte im Mittel 28 % (60 s) bis 31 % (90 und 120 s). Bei 14 bis 15 der 38 kam
    danach mehr als in der Reihe, bei acht bis neun gar nichts. Über alle hebt sich der verhinderte Schaden fast auf.
  - *Überleben:* In 54 dieser Reihen ohne eigenen Wirkbalken starb an einem Folgetreffer ein Mitglied (Knallender Impakt,
    ein Treffer über 26 %, 5 % zu viel); 15 % Minderung hätten es nicht gerettet. Kein anderes fiel unter 18 %.
- *Entschieden:* Nullvariante. Der verhinderte Schaden ist gleich, aber die Reihe kommt in kleinen Treffern, zwischen
  denen die Heilung greift, und was danach kommt, ist in gut einem Drittel der Fälle schwerer und fällt in einem Schlag. Dort
  entscheidet die Minderung eher über Leben und Tod. Mit Wirkbalken öffnet dieselbe Größe die Abwehr, weil sie dann auch
  den ersten Treffer mindert.
- *Verworfen:* die Gruppenminderung für jede laufende gelernte Reihe öffnen – sie verschiebt den Schutz ohne Gewinn vom
  schwereren Schlag auf die Reihe; sie nur öffnen, wenn der Rest ein Mitglied in die kritische Klasse brächte – sie hätte in keiner der
  Reihen jemanden gerettet, und die Heilung geht dort schon vor; die nächste Spitze aus gleichen Abständen vorhersagen – sie käme ab dem vierten von vier bis acht Treffern.
- *Grenze:* cactbot führt keine Zeitleisten für Tiefe Gewölbe unterhalb der Bosse, Jagdziele und FATEs; eine Reihe, die
  an Lebenspunkten statt an der Zeit hängt, hat keinen gleichen Abstand.

### Proaktive Minderung bei laufendem kleinem Cast

**Kam eine Vorhersage mit einem bewertet kleinen Flächencast, wartet die proaktive Auffrischung auf das nächste Ereignis**
(`Hold a predicted mitigation while a small cast is running`, ab Werk an, Sonde `ProactiveMitigationHeld`). Ohne diese
Zurückhaltung fiel die Minderung auf den kleinen Treffer und fehlte beim großen: Bei der Ewigen Königin kamen in der
Anfangsphase zwei Flächenangriffe nacheinander, erst ein kleiner, dann ein großer; die Vorhersage feuerte auf den
ersten, Schimmerschild oder Tactician ging dafür hinaus, und beim zweiten war die Barriere aufgebraucht oder die
Minderung abgelaufen (seine Spielbeobachtung).

**Die Ursache steht in der Bedingung selbst.** `BMRShouldRefreshBefore` prüft die **Zeit** bis zum nächsten Ereignis, ob
der Status der Aktion bis dahin abgelaufen wäre – bei Troubadour, Tactician und Shield Samba der ganzen Familie, gleich
von wem („Eine fremde Minderung derselben Familie zählt wie die eigene“) –, und für eine übergebene Aktion, ob das
Ausgeben die Reserve nimmt („Zwei Ladungen: Schimmerschild wartet trotzdem“). Eine Größe kommt darin nicht vor, und BMR
liefert auch keine: Die Schnittstelle nennt den Zeitpunkt, nicht die Wucht. **Das ist das Loch, das die Größenbewertung
offen lässt:** Der reaktive Weg fragt „ist dieser Treffer eine Abklingzeit wert" (A108); der proaktive fragt es nur über
die Zurückhaltung.

**Eine Barriere ist dabei der klarere Fall als eine Minderung**, und das folgt aus dem Unterschied, den dieses Konzept
ohnehin führt: Sie gibt **feste Punkte** aus: Ein kleiner Treffer verbraucht davon so viel, wie er austeilt, und dem
großen bleibt nur der Rest. Eine Minderung skaliert mit dem Treffer und geht nicht verloren — sie läuft nur ab, bevor
der große kommt. Der Unterschied zählt, wenn die Barriere vor dem großen Treffer abläuft (Schimmerschild hält 30 s)
oder der kleine Schaden dazwischen geheilt wird; folgt der große innerhalb ihrer Dauer ohne Heilung dazwischen, steht
der Spieler nach beiden gleich da, ob sie vor dem kleinen oder vor dem großen fiel.

**Gehalten wird nur für den kleinen Cast, mit dem die Vorhersage kam.** Die Größe eines laufenden Casts ist bekannt, sie
wird je Aktion gemessen; offen ist nur, ob die Vorhersage ihn meint. Das beantwortet der Beginn des Casts, wie bei der
Flächenabwehr („Eine Vorhersage, die mit einem kleinen Cast kam, öffnet die Flächenabwehr nicht“, *Zuordnung über den
Beginn*), und beide Ebenen fragen dieselbe Stelle (`DataCenter.BmrRaidwideIsSmallListedCast`). Danach gilt:
- Kam die Vorhersage mit einem anderen Cast oder mit keinem, wird sie befolgt, auch wenn daneben ein kleiner Cast läuft,
  etwa der eines Adds. Wartete sie auch dann, käme die Minderung am großen Raidwide zu spät.
- Eine Tankbuster-Vorhersage wartet nie auf einen Flächencast: Sie sagt selbst, dass der schwere Treffer jetzt kommt.
  Schutzwall und die große Minderung der Tanks werden vor ihr erneuert, was immer daneben läuft; ebenso bei einem
  Raidwide, der mit dem Tankbuster zusammenfällt.
- Endet der kleine Cast, wird die nächste Vorhersage befolgt.
- Gehalten wird nur, was jetzt fällig wäre: Steht der Status noch über den vorhergesagten Zeitpunkt, hält die Regel
  nichts zurück und bewertet sich nicht.

*Verworfen:* jede Vorhersage als die des laufenden kleinen Casts zu nehmen. Das hält auch die Mittel vor einem
Tankbuster und vor einem davon unabhängigen Raidwide zurück. *Nullvariante* (keine Zurückhaltung): Der Fall der Ewigen
Königin kehrt zurück. *Preis:* Ein Modul, das die Vorhersage nicht am Beginn des Casts anlegt, bleibt ohne Zuordnung, und
die Minderung fällt dort auf den kleinen Treffer.

#### Zwei Ladungen: Schimmerschild wartet trotzdem

**Schimmerschild wartet auf den großen Treffer, auch mit zwei Ladungen.** Die Option „Hold a predicted mitigation while
a small cast is running“ sagt: Eine Minderung aus einer Vorhersage von BossModReborn wartet, solange der kleine
gemessene Flächencast läuft, mit dem sie kam, damit sie den schwereren dahinter deckt („a mitigation from a BossMod
prediction waits while the small area cast it came with“). Der Text nimmt keine Aktion aus und bindet. Frei gibt die Rückhaltung eine Aktion
nur, wenn ihre Reserve das Ausgeben übersteht, und das rechnet sie nur für Aktionen, die der Aufrufer übergibt.
Schimmerschild wird nicht übergeben und wartet deshalb auch mit zwei Ladungen: Nach dem großen Treffer bleibt so eine
Ladung für die nächste Gefahr, statt dass beide auf zwei Treffer kurz hintereinander gehen und bei echter Gefahr keine
mehr steht. Zwei Ladungen hat er ab Stufe 88 („Enhanced Radiant Aegis [480]: Maximum Charges: 2", Angabe des
Auftraggebers, am Merkmal bestätigt); Troubadour, Tactician und Shield Samba haben eine.

**Die Rechnung, ob das Ausgeben die Reserve nimmt, gibt es (C77), sie entscheidet aber nur für Aktionen, die der Aufrufer
übergibt.** Ausgeben ist danach unbedenklich, wenn noch eine Ladung steht **oder** die nächste vor dem vorhergesagten
Ereignis zurück ist. Übergeben werden Troubadour, Tactician und Shield Samba (über
`BMRShouldRefreshBefore(vorhergesagt, Aktion)`, A592), Schimmerschild nicht. Für eine bereite Aktion mit einer Ladung
beginnt mit dem Ausgeben die volle Abklingzeit, und die Rechnung zählt diese, nicht die Restzeit einer Ladung, die noch
gar nicht lädt. Die Reserve ist bei den dreien also immer echt, und ihre Zurückhaltung gilt.

**Warum die Reserve zählt** (A9): Gibt `usedUp: true` auch die zweite Ladung frei, ist bei echter Gefahr keine mehr da –
die Doppelzündung von Schimmerschild. Der Fall in A9 hatte keine Vorhersage; der Grund gilt für diesen Zweig ebenso.
Eine zweite Ursache der Doppelzündung liegt im Blick auf den eigenen Schild: Jede Beschwörung ersetzt Karfunkel, das
den Schild gelegt hat, und der Schild gilt trotzdem als eigener (Konzept 03, „Vom Spieler heißt auch: von einem Objekt,
das ihm gehörte", A514).

### Die Zurückhaltung muss sich selbst bewerten

**Beide Zurückhaltungen bei kleinem Cast – die der Flächenabwehr und die der proaktiven Auffrischung – tragen eine
Vorhersage, die der Einschlag beantwortet: Der angekündigte Raidwide ist der kleine Cast, mit dem seine Ankündigung kam.**
Der Effekt-Handler sieht jeden Treffer; RSR urteilt daran sofort (`.claude/rules/code.md`, „Entscheidung zur Laufzeit“).

1. *Bestätigt*, wenn der kleine Cast landet und bis einen GCD nach dem Halten kein anderer großer Treffer kam.
2. *Widerlegt*, wenn während des Haltens oder binnen eines GCDs danach ein gegnerischer Treffer mindestens zwei
   Mitglieder trifft (allein: den Spieler), so wie er landete die Gruppenminderung verlangt hätte (dieselbe Größenregel wie
   beim Halten) und weder zum gehaltenen Cast gehört noch auf der Flächenliste steht. Der GCD ist die Zeit, in der
   mindestens ein Druckplatz liegt: Was früher landet, konnte die wieder offene Abwehr nicht mehr sicher decken. Ein
   gelisteter Cast zählt nicht, weil der Cast-Weg ihn selbst sieht und die Abwehr neben dem Halten öffnet. Automatische
   Angriffe zählen nicht.
3. *Abbruch:* Nach der ersten Widerlegung hält RSR für keine Vorhersage mehr, die mit dieser Aktion kommt, bis RSR neu
   geladen wird – auch nicht im nächsten Versuch am selben Boss. Der Fehlgriff kostet die Gruppe einen ungeminderten
   Treffer einmal je Laden von RSR, nicht bei jeder Wiederholung; das Urteil wird nicht gespeichert.
4. *Protokoll:* Jedes Urteil steht in `DefenseTrace.log`.

*Was das Urteil nicht misst:* die Größe des gehaltenen Casts. Landet er größer als bewertet, hebt die Höchstwertregel
seinen Wert in der Tabelle (Konzept 13, „Was gemessen wird, und was nicht“), und beim nächsten Wirken gilt er nicht mehr
als klein; das Urteil hier gilt der Zuordnung der Vorhersage zum Cast.

*Warum je Aktion und nicht je Kampf:* Ob ein Modul seine Vorhersage am Cast anlegt, entscheidet sein Autor je Aktion; ein
Irrtum bei einer sagt nichts über die anderen. Je Kampf gezählt, begänne jeder neue Versuch wieder mit demselben
Fehlgriff.

*Warum „es kam kein großer Treffer danach“ kein Fehlschlag ist:* Die Zurückhaltung behauptet nicht, dass ein großer folgt,
sondern dass dieser klein ist. Kommt danach nichts, blieb ein Treffer ungemindert, der alle über der Flächenheilschwelle
lässt, und die Minderung steht für die nächste Ankündigung bereit – dieselbe Entscheidung wie auf dem Cast-Weg. Ein Maß,
das darauf eine Stilllegung baut, gäbe die Minderung wieder für kleine Treffer aus.

*Gemessen* (zwölf Spuren, 21 verschiedene Zurückhaltungen der Flächenabwehr, Oktober bis Dezember 2026): In 20 landete der
gehaltene Cast, einmal endete der Kampf vorher; in keinem Fall kam ein anderer großer Flächentreffer hinein. Die
Zuordnung über den Beginn hat dort keinen Fehlgriff. Savage und Ultimate enthalten die Spuren nicht. Die Größe fehlte
einmal: Am 22.12.2026 hielt der Zweig über BossModReborn für Brodelnder Kampfgeist, bewertet mit 25 %; er landete zugleich
mit dem gleichnamigen Cast des zweiten Gegners, zusammen 41 % seiner Maximalgesundheit auf allen acht. Seither beurteilt
die Zurückhaltung zugleich landende Casts zusammen („Eine Vorhersage, die mit einem kleinen Cast kam, öffnet die
Flächenabwehr nicht“, *Mehrere Casts zusammen*).

*Falsifikation:* (1) „Es genügt, große Treffer nach dem Halten als Erfolg zu zählen.“ Widerlegt: Ein großer Treffer,
der landet, während noch gehalten wird, ist genau der Schaden, den die Regel vermeiden soll. (2) „Die
Stilllegung schadet mehr, als sie nützt: Ein fremder Treffer im selben Augenblick legt eine richtige Regel still.“ Der
Preis ist das Verhalten ohne die Regel für diese eine Aktion, also eine Minderung auf einen kleinen Treffer; der Gewinn ist
ein großer Treffer, der nicht ein zweites Mal ungedeckt landet. (3) „Ausgeliefert, und nichts ändert sich.“ Für Barde,
Maschinist und Tänzer ändert die Zuordnung ab Werk wenig, weil dieselbe Frage schon die Flächenabwehr schließt; sie wirkt
beim Schimmerschild und bei Reflexion, Stumpfsinn und Zermürben vor vorhergesagtem Schaden; Schutzwall und großer
Minderung der Tanks nimmt sie die Zurückhaltung vor einem Tankbuster. Das Urteil selbst änderte in seinen Spuren nichts
(kein Urteil „widerlegt“ in 21 Fällen); es greift, wo eine Vorhersage nur zufällig mit dem Beginn eines kleinen Casts
zusammenfällt und ihr Treffer ohne gelisteten Cast kommt.

#### Die genaue Frage lässt sich nicht stellen, und das ist gemessen

**Naheliegender wäre:** erheben, auf **welches Ereignis** die Vorhersage anspielt, dessen Bewertung in der eigenen Liste
nachschlagen und nur bei „gering" aussetzen. Der Auftraggeber hat genau das vorgeschlagen. **Die Information existiert
auf der Gegenseite nicht** — geprüft an BossmodReborns Quelltext am 20.09.2026, nicht angenommen:

| Endpunkt | Was er zurückgibt | Aktionsbezug |
|---|---|---|
| `Timeline.NextRaidwideIn` | `module.StateMachine.NextTransitionWithFlag(StateHint.Raidwide)` — ein **Zustandsübergang**, den der Modulautor als Raidwide markiert hat | keiner; es gibt keinen Cast dahinter |
| `Hints.NextRaidwideDamageIn` | Aktivierungszeit des ersten `PredictedDamage`-Eintrags dieses Typs | keiner; `DamagePrediction` (BossModReborn) trägt genau `Players`, `Activation`, `Type` |

**Auch die ganze Trefferliste löst den gemeldeten Fall nicht:** BossModReborn gibt ab 7.5.8.40 jeden vorhergesagten Treffer mit Art,
Zeitpunkt und Getroffenen heraus („Wann eine BossModReborn-Vorhersage ihn betrifft“, *Die ganze Trefferliste*). Dass zwei kommen, ist damit
lesbar; dass der zweite der große ist, nicht, denn eine Größe nennt kein Eintrag.

**Daraus folgt die Bauform, nicht aus Bequemlichkeit:** Was gerade läuft, ist die einzige Größeninformation, die in
diesem Moment vorliegt. Die Regel ist deshalb so gut, wie diese Zuordnung trifft — und nicht besser.

### Wann eine BossModReborn-Vorhersage ihn betrifft

**Eine Raidwide-Vorhersage öffnet die Abwehr, wenn sie ihn oder seine Gruppe trifft oder nicht sagt, wen, und nicht mit
einem klein bewerteten gelisteten Cast kam** (Flächenabwehr:
„Eine Vorhersage, die mit einem kleinen Cast kam, öffnet die Flächenabwehr nicht“; Auffrischung davor:
„Proaktive Minderung bei laufendem kleinem Cast“). Eine weitere Zurückhaltung gibt es nicht. Eine Ankündigung ist nach
seiner Spielweise der Grund für Schutz, und BossModReborn sagt zu einer Vorhersage nur, wann und wen, nicht welche
Aktion (Tabelle in „Die genaue Frage lässt sich nicht stellen, und das ist gemessen“). Was darüber hinaus zu prüfen
wäre, lässt sich an dieser Schnittstelle nicht prüfen, ohne die Abwehr vor echten Raidwides mitzunehmen
(„Ausgeschlossen“ in diesem Abschnitt).

**Wen sie trifft** (`BossModUpdater`, A273): Eine Raidwide-Vorhersage, die nennt, wen sie trifft, und weder ihn noch
mehr als ein Gruppenmitglied einschließt, ist kein Flächentreffer auf diese Gruppe. BossModReborns eigener Typ sagt
„expected to hit everyone and deal minor damage; also used for spread components". Er ist zugleich der Typ jeder
Vorhersage, die ein Baustein ohne eigenen Typ anlegt: Türme für ihre Abnehmer, Köder für die Geköderten, ein
Sturmangriff für die, die in seiner Linie stehen (`AIHints.AddPredictedDamage` und seine Aufrufer, BossModReborn
be8ff77, gelesen 13.10.2026). Jeder Eintrag führt die Getroffenen, je Baustein über alle Türme, Köder oder
Spreads zusammen, und RSR liest sie für jeden Eintrag („Die ganze Trefferliste“ in diesem Abschnitt).
Dieselbe Lesart wie beim Cast (Konzept 13, „Wen ein gelisteter Flächencast erreicht", A218) und beim Tankbuster (A220).

Im Kampf: Ein Turm, ein Köder oder ein Sturmangriff auf einen anderen öffnet weder die Flächenabwehr noch die
Auffrischungen davor. Trifft er zwei aus der Gruppe, bleibt die Gruppenminderung. Die eigene Abwehr (Schimmerschild,
die Abwehr, die nur ihn schützt) fällt nur, wenn er selbst darunter ist (`BMRRaidwideHitsPlayer`, gelesen in
`AreaHitReachesPlayer` und `SMN_Reborn.RadiantAegisAheadOfRaidwide`). Unbekannt bleibt, wen sie trifft, wenn die
Vorhersage aus der Zeitleiste kommt; die Zeitleiste ist eine Zustandsmarkierung des
Modulautors („someone better press some save") ohne Getroffene. Dann gilt die Vorhersage als Treffer auf jeden. Jede
Abwehrzeile im Protokoll nennt Modul, Endpunkt und „hits you".

**Die ganze Trefferliste** (`DataCenter.BMRHits`, A1701): BossModReborn gibt ab 7.5.8.40 jeden vorhergesagten Treffer mit Art, Zeitpunkt
und den Kennungen der Getroffenen heraus (`Hints.GetPredictedDamage`, gelesen am 31.12.2026 bei 4be471545). RSR entscheidet daran:
- *Raidwide:* Es gilt der erste, der ihn oder mehr als ein Gruppenmitglied trifft. Ein Turm auf einen anderen davor verdeckt ihn nicht.
- *Stack:* Ein geteilter Treffer (`Shared`) zählt wie ein Raidwide, wenn er ihn oder mehr als ein Gruppenmitglied trifft. RSR behandelt einen
  Stack-Marker schon als Flächentreffer (Konzept 13, „Wen ein gelisteter Flächencast erreicht“); die Ansage kommt auch, wo kein Marker steht.
- *Tankbuster:* Getroffen ist, wen der Eintrag nennt, auch wenn vorher ein Raidwide landet, und jedes Mitglied zur Zeit seines eigenen
  Treffers (Konzept 09, „Wen eine Vorhersage außer dir nennt“). Sagt die Zeitleiste einen Tankbuster mehr als einen GCD vor dem ersten der Liste an, ist es ein
  anderer, den das Modul noch nicht nennt: Dann bleibt offen, wen er trifft, und es gilt die Näherung. Innerhalb eines GCD beantwortet dieselbe Abwehr beide.

*Im Kampf:* Der Boss sagt einen Raidwide in 2,6 s und den Tankbuster auf den anderen Tank in 2,9 s an: Verdammnis und Schutzwall bleiben, der andere
Tank bekommt Intervention oder Urflackern sofort. Ein Stack auf die Gruppe bekommt Reflexion, Abschütteln und Vollkommenen Ablass vor dem Einschlag.
- *Optionen:* (0) Nullvariante: nur der erste Eintrag nennt seine Getroffenen; der Tankbuster hinter einem Raidwide wird geraten. (A) Die Liste nur für
  Tankbuster lesen: ein Raidwide hinter einem Turm und jeder Stack ohne Marker blieben verdeckt. (B) Gebaut: eine Liste für jede Frage. Ältere Fassungen
  liefern dieselbe Liste mit dem, was sie nennen: Getroffene nur für den ersten Eintrag, sonst unbekannt.
- *Abwägung:* Stärke: Die Abwehr folgt dem Getroffenen statt einer Näherung, ab dem ersten Kampf und ohne Messung. Schwäche: Ein Stack, den ein Modul ansagt und der
  kaum schadet, öffnet die Gruppenminderung; kam er mit einem klein gemessenen Cast, hält die Regel für kleine Casts ihn wie jeden Raidwide. Bedrohung: ein Modul, das den
  Falschen nennt; das wog beim ersten Eintrag schon gleich. Marker und Wirken zählen unabhängig davon.
- *Falsifikation:* (1) *Kein Defekt:* widerlegt an zwölf Spuren, in denen der Getroffene in 70 von 569 Zeilen der Einzelabwehr unbekannt war (Konzept 13, Punkt „Unbekannte
  Maske beim Tank“). (2) *Option falsch:* Zählt ein Stack doppelt, wenn Marker und Ansage beide stehen? Nein, beide öffnen dieselbe Flagge. (3) *Ausgeliefert, und nichts
  ändert sich:* ohne Modul, mit der Zeitleiste als einziger Quelle, mit „Use BossModReborn's timeline for proactive mitigation“ aus oder mit einer Fassung vor 7.5.8.40; dann
  gilt der Weg über Marker, Wirken und Näherung.
- *Messweg:* `DefenseTrace.log`: „hits you True“ oder „False“ beim Tankbuster auch dort, wo dieselbe Zeile einen früheren Raidwide nennt, und „names every other tank“ oder „names … other“.

**Grenze des Protokollmaßes:** „Kein Treffer im Protokoll“ ist kein sicheres Maß für eine Fehlvorhersage. In seinem
Protokoll vom 04.–10.10.2026 öffnete allein BossModReborn die Abwehr bei 174 Vorhersagen (gebündelt nach dem
vorhergesagten Zeitpunkt), bei den meisten ohne Treffer auf ihn (A272, A275). Belegte Ursachen:
- Türme, Köder und Spreads auf andere; dafür liest die Abwehr die Maske der Getroffenen („Wen sie trifft“ oben in diesem
  Abschnitt).
- Ein FATE-Modul, das nach seinem Weggang weiterlief: Es maß die Entfernung zu einer Arenamitte, die mit dem Spieler wanderte. In
  BossModReborn 7.5.8.40 misst es zum Gegner und endet ab 40 Yalm (`OpenWorldFate`, Quelltext 4be471545, 31.12.2026).
- Treffer aus Figuren, die RSR nicht als Gegner las: Alle 47 Treffer des Dungeonbosses Hammerschädel (Protokoll vom
  18.10.2026) kamen aus Figuren in der Objekttabelle, die nur Kämpfer als Gegner zählte; ebenso fielen Teile eines
  Gegners, Figuren ohne Unterart und die Helfer von Prüfungen, Raids und Dungeons mit Unterart 11 heraus (Protokolle vom
  19.–22.10.2026: 127 Aktionen, bis 88 % auf acht Mitglieder). Der Effekt-Handler liest jede Figur der Gegnerseite
  (`ObjectHelper.IsEnemySideFigure`, A327, A334). Einen Satz ohne auflösbare Quelle – ECommons löst sie über die
  Objekttabelle auf – verwirft er für Schadensaufnahme und Messung (`Watcher.ActionFromEnemy`), schreibt ihn aber ins
  Protokoll (`TraceHitFromUnreadSource`, A299); jede verbliebene Zeile nennt Unterart und Anvisierbarkeit.

Unbestimmt sind zwei Kämpfe: Necrophobia (Forked Tower: Magic, 10.10.2026) – von 12:32 bis 12:44 kein Treffer auf ihn
bei sieben vorhergesagten Raidwides und zwei gemessenen Tankbustern; BossModReborn führt dort den Raidwide Hail of
Hellflares, dessen Schaden von Hilfsfiguren kommt – und Düsterflare (Dark Flare; Critical Engagement Dark Artistry,
Occult Crescent, 17.10.2026) – vier Vorhersagen, Abwehr, Abschütteln und Reflexion gingen hinaus, im ganzen Kampf kein
Treffer auf ihn; im Modul ein Raidwide auf einen Cast des Bosses an sich selbst, den Schaden bringt eine Hilfsfigur ohne
Cast. Ob er dort nicht getroffen wurde oder die Quelle nicht gelesen war, entscheidet erst ein Protokoll aus diesen
Kämpfen mit dem heutigen Effekt-Handler.

**Eine Vorhersage, die mit einem kleinen Cast kam, öffnet die Flächenabwehr nicht** (A301,
`DataCenter.BMRRaidwideCasts`, `BmrRaidwideIsSmallListedCast`, gelesen in `StateUpdater.ShouldAddDefenseArea`). Der Text
von `Skip mitigation for small area casts` sagt zu, dass ein gelernter Flächencast, nach dem alle über der
Flächenheilschwelle bleiben, die Gruppenminderung nicht mehr auslöst; das gilt für den Cast-Weg und den Zweig über
BossModReborn gleich. Öffnete der Zweig für jede Vorhersage, fielen Abwehraktionen auf kleine Casts: In seinen
Protokollen vom 06. bis 16.10.2026 waren es 22 (Vollkommener Ablass, Linderung, Schimmerschild, Stumpfsinn) auf
gelistete Casts mit 1 bis 23 %.
- *Zuordnung über den Beginn:* BossModReborn nennt zu einer Vorhersage keine Aktion, und ihr Zeitpunkt bindet sie
  nicht an einen Cast – gegen einen laufenden gelisteten Cast lag er in seinen Protokollen 0,4 bis 2,9 s nach dessen
  Ende, je nach Modul. Ein Raidwide-Baustein eines Moduls legt die Vorhersage aber an, wenn der Cast beginnt, und
  nimmt sie mit seinem Ende weg (`Components.RaidwideCast`, Eintritt `CastFinishAt`). Taucht ein Eintrittszeitpunkt
  in demselben Durchlauf auf, in dem ein Cast beginnt, kam er mit diesem Cast. Gezählt werden alle gegnerischen Casts,
  die dann begannen, auch unsichtbare Helfer mit ungelisteten Aktionen.
- *Gehalten wird nur*, wenn jeder dieser Casts gelistet und gemessen ist, sie zusammen die Gruppenminderung nicht
  verlangen (dieselbe Größenregel wie der Cast-Weg, `AreaShareCallsForMitigation`), alle noch gewirkt werden und keiner
  eine Zurückhaltung schon widerlegt hat. Nach ihrem Ende
  kann hinter der Vorhersage ein späterer Treffer stehen; dann antwortet der Zweig auf sie. Jeder unbekannte Fall –
  kein Cast kam mit der Vorhersage, einer ist ungelistet oder ungemessen – öffnet.
- *Mehrere Casts zusammen:* Beurteilt wird, was der Cast mit den zugleich landenden dem Mitglied nimmt, das am meisten
  abbekommt (`DataCenter.AnnouncedShareOf`, Konzept 13, „Verschiedene Aktionen, die zusammen landen, zählen zusammen“).
  Einzeln beurteilt, galten Scharlachflamme und Indigowelle mit Brodelnder Kampfgeist je als klein; beide landeten im selben
  Augenblick mit 20 % und 21 % seiner Maximalgesundheit auf allen acht (Spur vom 22.12.2026, 14:36:56), zusammen 41 %
  unter dem Vollkommenen Ablass, den der Cast-Weg 4,2 s vorher ausgegeben hatte; der Zweig über die Vorhersage hatte für
  denselben Treffer gehalten (bewertet mit 25 %).
- `DefenseTrace.log` schreibt je Vorhersage „held: BossModReborn's raidwide in … s came with …, rated …“ und das Urteil darüber („Die
  Zurückhaltung muss sich selbst bewerten“).
- *Grenzen:* Verdeckt die Vorhersage des kleinen Casts eine spätere große, die BossModReborn erst danach nennt,
  öffnet die Abwehr für die große erst, wenn der kleine Cast endet; liegen beide weniger als einen Druckplatz
  auseinander, kann die Minderung zu spät kommen, die ohne Zuordnung beim kleinen gefallen wäre und den großen mitgedeckt
  hätte. Ein Modul, das die Vorhersage nicht am Beginn anlegt, bleibt ohne Zuordnung, die Abwehr öffnet.
- *Abgrenzung:* Die vorausschauende Auffrischung (`BMRShouldRefreshBefore`) hat für dieselbe Frage ihre eigene
  Einstellung (`HoldProactiveMitigationForSmallCast`, C75) und bleibt bei ihr.

**Ausgeschlossen:**
- *Die Vorhersagen eines Moduls nach ihrer Trefferquote beiseitelegen* — gebaut und zurückgenommen (A272, A275).
  BossModReborn nennt zu keiner Vorhersage eine Aktion. Eine Quote je Modul zählt deshalb Türme auf andere und echte
  Raidwides desselben Moduls zusammen, und ihr Maß „eingetroffen" ist das Protokollmaß, das bei Necrophobia nichts
  sah. Über sein Protokoll nachgerechnet, nahm sie die Abwehr vor elf Raidwides von 15 % bis 66 %, die nur
  BossModReborn angekündigt hatte.
- *Die Größe der Vorhersage aus dem Treffer lernen* — BossModReborn nennt keine Aktion zur Vorhersage, und die
  eingetroffenen streuen von 0 % bis über 40 %; der Höchstwert eines Moduls bewertete jede Vorhersage als groß.
  Eingetroffene Vorhersagen von 0–1 % bekommen deshalb dieselbe Abwehr wie große, wenn kein klein bewerteter Cast mit
  ihnen kam („Eine Vorhersage, die mit einem kleinen Cast kam, öffnet die Flächenabwehr nicht“).
- *Vorhersagen eines Moduls verwerfen, in dessen Arena er nicht steht* — ändert in seinem Inhalt nichts. In Occult
  Crescent werden die Module der Critical Engagements (30 von 30) und des Forked Tower: Magic (4 von 4) nur aktiv, wenn
  er beim Pull in der Arena steht (`CheckPull`), und die Arena eines FATE-Moduls (24 von 24, `OpenWorldFate`) wandert
  mit dem Spieler (gezählt am 13.10.2026 in BossModReborn be8ff77, A275). Den Fall, den sie fangen sollte — ein Kampf,
  den er verlassen hat —, sieht die Arena deshalb gerade beim FATE nicht; BossModReborn 7.5.8.40 beendet dort das Modul selbst, sobald der
  Spieler mehr als 40 Yalm vom Gegner entfernt ist.

**Grenzen:**
- Mit einer Fassung vor 7.5.8.40 ist ein Raidwide hinter einem Einzelmechanismus auf einen anderen bis zu dessen Auflösung
  unsichtbar; der Cast-Weg bleibt.
- Ohne Modul fehlt die Vorhersage ganz, und es bleibt der reaktive Weg.

### Frist vor dem Snapshot

**Jeder Pfad, der auf eine Ansage von BossModReborn hin drückt, gilt nur, solange ein Druck noch vor dem angesagten
Zeitpunkt beim Server ankommt** (A319, Stufe „alle", `DataCenter.PressReachesBeforeSnapshot`): die Fenster für
Tankbuster, Flächentreffer und Rückstoß, die Auffrischung vor einer Ansage (`BMRShouldRefreshBefore`), über sie die
Einzelabwehr der Heiler und die Tränke. Die Restzeit bis zur Ansage muss die Zeit übersteigen, bis ein Druck hinausgehen
kann (Animationssperre, eigener Zauber, Sperre jeder Fähigkeit), plus die gemessene Laufzeit (Konzept 09,
„Spielerweite Sperre und Frist“, Punkt 3). Der Zeitpunkt von BossModReborn ist der Snapshot: das Ende des Wirkens
(`CastFinishAt`: die gemeldete Restzeit plus 0,3 s, um die das Spiel sie nach BossModReborn zu kurz meldet) oder die
Auslösung der Aktion in seinen Bausteinen (bei einem Baustein mit Verzögerung die Zeit, die der Modulautor vom Ende
des sichtbaren Wirkens bis zur schadenden Aktion ansetzt; dazu passt, dass der Zeitpunkt in seinen Protokollen 0,4 bis
2,9 s nach dem Ende eines laufenden Casts lag), der Übergang des markierten Zustands in seinem
Zeitplan (Code `be8ff77`, 17.10.2026; bei Markern ohne Wirken eine Schätzung des Modulautors), keine feste Grenze von
0,6 s ohne Herleitung.
*Im Kampf:* Ein Druck, der nach dem Snapshot ankäme, unterbleibt und die Abklingzeit bleibt für den nächsten Treffer;
einer, der noch rechtzeitig ankommt, geht auch unter 0,6 s. *Grenze:* Für Barrieren, Heilungen und den Schutz vor
Rückstoß zählt vermutlich das Zufügen, das nach dem Snapshot liegt (unbelegt); dort ist die Frist um diesen Abstand zu
früh – dieselbe Richtung wie eine feste Grenze von 0,6 s, nur kürzer.

### Gegner-Debuffs am Tankbuster und am Raidwide

**Geltender Stand (A244, A1319, A1604):** Ein Mittel, das am Raidwide jedem Mitglied hilft und am Tankbuster nur dem
Getroffenen, bleibt in der Einzelabwehr zurück, wenn alle drei Bedingungen gelten. Das sind die Debuffs, die den Schaden des
Gegners mindern – Reflexion, Zermürben, Stumpfsinn, Zerlegen –, und jede Gruppenminderung um den Spieler, die eine
Einzelabwehr benutzt: Troubadour, Tactician, Shield Samba, Kerachole, Holos, Panhaima.
- BossModReborn sagt einen Raidwide an, der nach dem Ende der Wirkung und vor der neuen Bereitschaft landet;
- jedes Mitglied, auf das ein Tankbuster zielt, ist ohne das Mittel gedeckt, und mindestens eines ist es;
- weder der Spieler noch ein Tank steht in Gefährdungsklasse 1.

*Gedeckt* heißt nach seinem Kriterium: ohne das Mittel nicht in ernster Bedrängnis.
- *Gemessener Treffer* (Tankbuster-Tabelle, beim Nicht-Tank die Zieltreffer-Tabelle; in dieser Spielversion bestätigt):
  Mit LP, stehender Barriere und Minderung bleibt er nach dem Treffer über der Linie der kritischen Klasse. Das gilt für
  jede Rolle und wägt die Barriere eines Schadensausteilers gegen die Größe des Treffers. Fällt er auf die Linie oder
  darunter, ist er nicht gedeckt, auch mit Schutzwall und auch, wenn der Wert nicht bestätigt ist.
- *Ungemessener oder unbestätigter Treffer:* Ein Tank ist gedeckt, wenn seine große Minderung, Schutzwall oder eine
  Unverwundbarkeit (`StatusHelper.RampartStatus`) bis zum Zufügen steht – der Rest des letzten auf ihn gezielten
  Zaubers, ein GCD und die Dauer seiner Trefferserie –, gleich ob er selbst oder der andere. Ist der Zeitpunkt unbekannt,
  weil auf ihm nur ein Marker ohne gelernten Treffer liegt, gilt er als nicht gedeckt. Ein Schadensausteiler oder Heiler
  ist es ohne Messung nie: Seine Deckung ist kleiner, und seine LP sind es auch.

In jeder anderen Lage fällt das Mittel wie ohne diese Regel. Sie sitzt an einer Stelle für alle Rollen und Rotationen
(`CustomRotation.KeepsPartyHelpForRaidwide`, gefragt in `BaseAction.CanUse`). Frei bleibt, was der Spieler befiehlt,
was der Tankbuster-Plan ausgibt, und die Flächenabwehr.

**Seine Angaben (01.10.2026):**
- *Kriterium, Vorgabe:* „gewisse skills helfen bei raidwides allen, während sie bei tankbuster nur dem tank helfen. da
  ist immer die frage, wie stark der tankbuster und wie stark die raidwides sind, kommt der tank ohne den skill beim
  tankbuster in ernste bedrängnis, oder eher die anderen bei raidwides".
- *Hinweis, Mechanik:* „die benannte debuffs wirken auf den schadensgeber und damit sind dann einzelperson wie auch
  gruppe geschützt". Bestätigt am Wirktext (Job-Guide): Reflexion „Reduces damage dealt by nearby enemies by 10 %";
  Zermürben und Stumpfsinn mindern den Schaden des Ziels (Zermürben körperlichen um 10 %, magischen um 5 %, Stumpfsinn
  umgekehrt). Alle drei wirken ab Stufe 98 15 s (Merkmale Enhanced Reprisal, Enhanced Feint, Enhanced Addle),
  darunter 10 s.

**Was daraus folgt, und was nicht:**
- Der Debuff wird nicht „an" einen Treffer gegeben. Er liegt auf dem Gegner und mindert jeden Treffer, den der
  während seiner Wirkdauer austeilt.
- Liegen Tankbuster und Raidwide innerhalb der Wirkdauer bei der aktuellen Stufe (15 s, stufensynchron unter Stufe 98
  10 s; Zerlegen 10 s auf jeder Stufe), deckt ein rechtzeitig gelegter Debuff beide, gleich in welcher
  Reihenfolge. Hier gibt es nichts zu entscheiden; der Code tut es bereits, weil der Debuff beim ersten der beiden
  fällt.
- Eine Wahl gibt es nur, wenn der zweite Treffer nach dem Ende des Debuffs und vor seiner neuen Bereitschaft landet
  (Reflexion 60 s, Zermürben und Stumpfsinn 90 s, Zerlegen 120 s).

**Quellen zum Fall mit Wahl:**
- The Balance, „Becoming a better tank": Gruppenwerkzeuge der Tanks, Reflexion eingeschlossen, gehören „most of the time"
  auf raidweiten Schaden, „since reducing damage on everyone at once is more valuable than reducing damage only on
  yourself".
- Für den Tankbuster hat der Tank eigene Werkzeuge: eine große Minderung oder Schutzwall, dazu die kurzen.
- Akhmorning, „Raiding Fundamentals" (Gemeinschaftsquelle):
  - Ein Debuff muss liegen, bevor der Treffer festgelegt wird, also während des Zauberbalkens. Zwischen dem Ende des
    Balkens und dem Schaden gelegt, wirkt er nicht.
  - Schaden, den unsichtbare Hilfsfiguren austeilen, mindere ein Debuff auf dem sichtbaren Boss „usually" nicht. Das
    ist für die gemessenen Kämpfe widerlegt („Ein Debuff auf dem Boss mindert auch die Treffer seiner unsichtbaren
    Hilfsfiguren“). Als Fall ohne Wirkung nennt die Quelle die unsichtbaren Ramuh-Figuren in E5S (Volt Strike), als
    Ausnahme mit Wirkung E7S, wo der Debuff auf die unsichtbaren Figuren kopiert wird (wörtlich gelesen am 26.12.2026;
    beide Kämpfe sind hier nicht gemessen).

**Ein Debuff auf dem Boss mindert auch die Treffer seiner unsichtbaren Hilfsfiguren** (A1310). Gemessen an 9.293 Treffern
nie anvisierter Figuren, die den Namen genau eines anvisierbaren Gegners tragen, aus 27 Mitschnitten; Reflexion, Stumpfsinn
und Zermürben lagen dabei nur auf dem Boss:

| Debuff | Treffer der Hilfsfigur, alle (n) | gleiche Aktion, gleiches Ziel, gleiche Status auf ihm: Median (Paare) | Treffer des Bosses selbst |
|---|---|---|---|
| Reflexion | 12,4 % ± 0,7 (2.018) | 11,7 % (29) | 11,2 % ± 0,5 |
| Stumpfsinn | 10,3 % ± 0,9 (1.549) | 10,2 % (16) | 11,6 % ± 0,8 |
| Zermürben | 7,4 % ± 1,1 (1.370) | 7,0 % (6) | 6,3 % ± 0,8 |

Die Paare der Reflexion stammen aus zwölf Aktionen von elf Bossen; bei elf Aktionen liegt der Median zwischen 6,7 und
14,3 %, die zwölfte ist ein einzelnes Paar mit mehr statt weniger Schaden. Damit wirkt der Debuff in den gemessenen
Kämpfen auf Hilfsfigur und Boss gleich. Die gemessene Minderung der Reflexion liegt in allen drei Spalten 1 bis 2 Punkte
über den 10 % des Wirktexts; die Ursache ist nicht geklärt, die Aussage ruht auf dem Vergleich der Spalten, nicht auf dem
absoluten Wert. *Grenzen:* Eine Hilfsfigur mit eigenem Namen, der keinem anvisierbaren
Gegner gehört, oder mit dem Namen mehrerer ist nicht gemessen; für sie rechnet RSR nur mit den Status auf ihr selbst.
Für einen Kampf außerhalb der Mitschnitte ist die Übertragung unbelegt: Überträgt das Spiel den Debuff dort nicht auf
eine namensgleiche Hilfsfigur, rechnet RSR ihren Treffer um den Debuff zu klein, hält einen Getroffenen eher für gedeckt
und hält Reflexion für einen Raidwide, an dem sie nichts mindert.
RSR liest deshalb zu einem nicht anvisierbaren Wirkenden den einen Gegner desselben Namens, der im Gebiet schon anvisierbar
war, und zählt dessen Debuffs einmal mit (`TankbusterTable.DebuffCarrierOf`).

**Die Fälle mit Wahl und ihre Entscheidung nach seinem Kriterium:**

| Lage | Tank ohne Debuff am Tankbuster | Gruppe ohne Debuff am Raidwide | Entscheidung |
|---|---|---|---|
| der Getroffene ist gedeckt, er selbst oder ein anderer | gedeckt; die Minderung des Debuffs fehlt ihm (10 %; bei Zermürben und Stumpfsinn je nach Schadensart 5 %), die Deckung trägt | jedes Mitglied verliert dieselbe Minderung, kein persönliches Werkzeug dieser Größe | **halten** für den Raidwide |
| ein Getroffener ist nicht gedeckt | ernste Bedrängnis möglich (ohne Messung gilt ein angesagter Tankbuster als möglicherweise tödlich, Konzept 09, „Antwort“, Punkt „Tankbuster ohne Messung“) | jedes Mitglied verliert dieselbe Minderung | **an den Tankbuster** |
| Spieler oder ein Tank in Gefährdungsklasse 1 | — | — | an den Tankbuster (die Rückhaltung weicht) |
| Pull | — | — | ohne Rückhaltung (kein Tankbuster, Reflexion trifft das ganze Rudel) |
| kein Modul oder keine Raidwide-Ansage | — | Raidwide nicht bekannt | an den Tankbuster |

*Restrisiko:* Ein ungemessener Tankbuster kann auch einen Tank unter Schutzwall töten. Es besteht beim ersten Auftreten
eines Tankbusters je Spielversion; danach entscheidet der gemessene Wert.

**Grenzen:**
- *Hilfsfiguren:* Kommt der angesagte Raidwide von einer Hilfsfigur des Bosses, wirkt Reflexion in den gemessenen
  Kämpfen dort wie am Boss („Quellen zum Fall mit Wahl“). Bei einer Figur mit fremdem Namen und in einem Kampf, der den
  Debuff nicht überträgt, ist das ungemessen; dann hält die Regel
  schlimmstenfalls umsonst, und am gedeckten Tank fehlen 10 %. Das Protokoll nennt je Landung die getroffenen Gruppenmitglieder (A242); im 48-Spieler-Inhalt
  landeten die gelisteten Casts nur auf ihrem Wirkenden, der Treffer kam als gleichnamige Folgeaktion oder gar nicht
  (A272; Konzept 13, „Wen ein gelisteter Flächencast erreicht“).
- *Andere Spieler:* Ein zweiter Tank kann den Raidwide mit seiner Reflexion decken. Das ist Verhalten eines anderen
  Spielers, kein tragender Grund.
- *Mittel der Schadensausteiler:* Ihre Einzelabwehr öffnet für einen Treffer auf sie selbst: gezielt gewirkt, von BossModReborn
  ihnen zugeschrieben oder angesagt, während kein Tank lebt; dazu für jeden Angriff ohne lebenden Heiler. Gehalten wird nur nach
  gemessenem Treffer. Ungemessen geht das Mittel an den Treffer, ohne Heiler und ohne Tankbuster immer.
- *Gruppenminderung der Fernkämpfer (A1604):* Ein Barde steht bei 100 % und nimmt einen gemessenen Treffer von 40 %; 60 s später
  ist ein Raidwide angesagt. Troubadour am Treffer spart ihm 6 % (15 % von 40) und fehlt am Raidwide jedem der acht Mitglieder mit
  15 %. Gehalten steht er danach bei 60 statt 66 %. *Gegenthese:* Der Raidwide bleibt aus, weil der Boss vorher fällt oder die
  Phase wechselt: Dann fehlten 6 % an einem Treffer, den er überlebt. *Schwäche:* Ohne Modul ist kein Raidwide angesagt, und das
  Mittel geht an den Treffer – es ist dort das einzige, das er hat.
- *Die Einzelabwehr des Weisen (A1828):* Haima geht zuerst, mit jedem Stand der Addersgall: Sie kostet keine und hat nichts, wofür sie
  warten könnte. Taurochole folgt, wenn sein Ziel auch Heilung braucht („Health threshold party member needs to be to use Taurochole“), sonst
  Kerachole. Beide mindern um 10 % und addieren sich nicht; Kerachole wartet deshalb nur, solange ein Taurochole wirkt, nicht auf eines, das gar nicht
  kommt. Panhaima wartet ebenso, solange Haima wirkt, und geht bei höchstens einem Stapel zuerst, sonst nach Kerachole und Holos: Kerachole kehrt nach
  30 s zurück, Panhaima nach 120 s, und Holos hält von einem einzelnen Treffer mehr ab (12 % und 10 % Minderung gegen rund 8 % je Barriere). Dieselbe Folge
  gilt in der Flächenabwehr (A1851). Eine Sperre bei zwei oder drei Stapeln gibt es nicht: Panhaima kostet keinen, und liegen Kerachole und Holos auf der
  Abklingzeit, ist es das letzte Mittel gegen den dritten Raidwide. *Im Kampf:* Der Tank steht bei 95 %, ein Tankbuster ist angesagt, drei Stapel stehen. Er bekommt Haima und
  Kerachole. Hinge Haima an höchstens einem Stapel und Kerachole an einem gedrückten Taurochole, träfe der Treffer ihn mit Holos allein.
- *Kerachole, Holos, Panhaima (A1604):* Der Weise gibt sie in der Einzelabwehr auch für den Tank aus. Trägt der Tank seine große
  Minderung, warten sie nach derselben Regel. Kerachole liegt 15 s und ist nach 30 s zurück; gehalten wird es also nur für einen
  Raidwide in 15 bis 30 s.

**Belege aus seinen Protokollen vom 01.10.2026:** Krieger, Restaurierter Löwe. Tankbuster kamen etwa alle 61 s und
trafen ihn mit 30–47 % unter einer großen Minderung, mit 85 % ohne (85 % unter 40 % Minderung wären 51 %; es wirkten
also weitere Minderungen, oder die Treffer waren verschieden groß – nicht erhoben). Seine Raidwides wurden mit bis zu
37 % gemessen (Klosterdämon). In diesem Kampf ist der Tank unter seiner eigenen Deckung also nicht in ernster Bedrängnis; die Gruppe verliert am
Raidwide 10 % jedes Mitglieds.

**Verworfen:**
- „An den Tankbuster, weil er sicher und sofort kommt" (C105). Ein angesagter Raidwide ist
  ebenso angekündigt, und die Reihenfolge der beiden ist nicht fest.
- „Zurückhalten, sobald ein Raidwide angesagt ist", ohne Blick auf die eigene Deckung. Das ließe einen ungedeckten Tank
  am Tankbuster ohne Reflexion.
- Die gemessene Tankbuster-Höhe als Voraussetzung. Sie entscheidet, wo sie vorliegt; ohne sie beantwortet die Deckung eines
  Tanks die Frage seines Kriteriums.
- Eine persönliche Barriere eines Schadensausteilers ohne Messung als Deckung: Sie trägt Punkte, keine Quote.

**Im Tankbuster-Plan gilt dieselbe Regel:** Dort ist Reflexion ein vorbehaltenes Glied (Konzept 09,
„Reflexion für den Raidwide“).

## Was ein Baustein mehrfach trägt

**Mehrere Regeln dieser Konzeptfamilie lesen dieselben Bausteine.** Wer einen ändert, prüft jede Regel, die ihn liest.

**Der Wirkungswert je Aktion, aus dem eigenen Wirktext** (`DefensiveValues.g.cs`, erzeugt). Die Fragen, die er
beantwortet, und ihr Stand:

| Punkt | Konzept | Was der Wert dort beantwortet |
|---|---|---|
| Vorausschau vor dem **ersten** Treffer | hier; für angekündigte, gemessene Treffer gedeckt durch den gemessenen Anteil (A340) | Wieviel Schaden der angekündigte Einschlag trägt, bevor eine Beobachtung vorliegt |
| Wahl des Mittels nach Treffergröße (Vorgabe 5) | hier; zurückgebaut, kein Job hält zwei Barrieren zur Wahl (A118) | Welche Barriere, welche Minderung den Treffer deckt |
| Die Minderungsbilanz kennt Betäubung und Verlangsamung nicht | hier, „Aktionen mit doppelter Wirkung“ | Um wieviel eine Drosselung den Strom senkt — am Code: `GetCurrentMitigationPercent` rechnet auf Gegnerseite Addle, Feint, Dismantle und Reprisal, dazu die Gruppenminderungen auf den Mitgliedern; Betäubung und Verlangsamung nicht |
| Rückstoß auch **als** Minderungswerkzeug | umgesetzt (A194, A236) | Dass seine Verlangsamung in derselben Größenordnung wirkt wie Rampart |

Der Wert ist erzeugt, nicht von Hand gepflegt: Die Wirktexte in `ActionId.resx` nennen die Formel „reduces damage
taken by X %“ mit ausgeschriebenem Prozentsatz (im Lauf vom 19.09.2026 **69** Texte), und die Barrieren nennen ihren
Anteil ebenso. Wo der Satz mit der Stufe wechselt, lässt der Wirktext ihn aus – bei Troubadour, Tactician und Shield
Samba –; die erzeugte Tabelle führt ihn dort mit der Stufe (15 % ab Stufe 98, `DefensiveValues.g.cs`). `RotationSolver.GameData` liest dieselben Blätter ohnehin aus;
eine von Hand gepflegte Tabelle der Statuswerte ist damit nicht nötig, und ihr Preis – die Pflege bei jedem Patch –
entfällt.

**Die Schadensart aus BossModReborn ist benutzbar.** `PredictedDamageType` kommt als `int` über die IPC-Grenze und wird
direkt in das eigene Enum gecastet — ein Vertrag ohne Compilerprüfung (`.claude/rules/code.md`, „Verträge“). Gemessen am
20.09.2026 gegen `BossMod/BossModule/AIHints.cs`: **beide Enums stimmen** (`None, Tankbuster, Raidwide, Shared` und
`Normal, Pyretic, NoMovement, Freezing, Misdirection`). Damit ist `BMRDamageType` eine belastbare Größe — sie trennt
Tankbuster von Raidwide und beantwortet damit **Einzel- gegen Flächenabwehr**, nicht physisch gegen magisch. Letzteres
liefert sie nicht; die Minderungsbilanz (`GetCurrentMitigationPercent`) liest die Art deshalb aus dem Spielblatt des laufenden Wirkens, und nur
wo sie eindeutig ist, zählt eine Aktion mit ihrem höheren Satz: Addle, Dark Missionary und Heart of Light magisch, Feint physisch.
Wirkt niemand, wirken beide Arten zugleich oder ist die Art keine von beiden (Atem, Schall), zählt jede mit dem niedrigeren
und eine rein magische gar nicht. Sonst stünde für einen unbekannten Treffer mehr Schutz da, als ihn erwartet; ein Leser, der darauf
eine Abwehr spart, sparte sie zu Unrecht.

**Der gemessene Wert einer eigenen Heilung — dieselbe Bauform, die andere Hälfte der Frage.** Das Schadenspotential je
Gegneraktion sagt, wie groß der Treffer ist; `GetObservedHealPerCast` sagt, wie weit die eigene Antwort reicht. Erst
beide zusammen beantworten Vorgabe 5 in Punkten statt in Kategorien: Ob eine Heilung den Fehlbetrag schließt, ob sie
überheilt, und ob Heilung allein reicht oder Barriere und Minderung hinzu müssen. Gebaut wurde er für die Zündregel von
Lux Solaris (Konzept 01, „Wann Lux Solaris zündet“), er steht aber für **jede** Heilaktion zur Verfügung, weil der
Effekt-Handler nicht nach Job unterscheidet. Was er nicht beantwortet: den Wert einer Aktion, die noch nie gewirkt wurde
— dafür bleibt der Wirktext die Quelle.

**Die Heilmenge ist gemessen, nicht aus der Potenz gerechnet, und es zählt die kleinste.** Eine Potenz ist von hier
nicht in Lebenspunkte umzurechnen; der Effekt-Handler sieht jede eigene Heilung mit ihrem Wert
(`Watcher.ActionFromSelf`, `DataCenter.RecordHealEffect`). **Vorgabe des Auftraggebers:** Eine Heilung kann kritisch und
damit besonders groß ausfallen, ein Schild ebenso; für die Prognose der Notwendigkeit zählt immer das **minimale**
Heilpotential, nie das maximale. Gespeichert wird deshalb die kleinste Heilung, die das ganze Potential zeigt — eine,
die weniger heilte, als dem Ziel fehlte, oder jede, sobald das Spiel nachweislich Überheilung mitmeldet. Der Wert gilt
bis zum nächsten Gebietswechsel (die Gegenstandsstufensynchronisation wird je Inhalt gesetzt), nicht nur bis zum
Kampfende. Vorher ist er unbekannt; Lux Solaris greift dann nur bei Gefahr und vor dem Verfall (Konzept 01,
„Wann Lux Solaris zündet“). Ziele außerhalb der Gruppenliste (Chocobo, NPC ohne die NPC-Einstellung) werden nicht
gemessen. **Grenze, bewusst behalten:** Ein Ziel mit gesenkter Heilwirkung drückt das Minimum für den Rest des Gebiets
(Schluss, A155). Die Folge im Kampf, am Beispiel Lux Solaris: Lux hält die Heilung für kleiner, als sie ist, und fällt
eher — mit mehr Überheilung, nie später. Das ist die Richtung seiner Vorgabe (minimales Potential); ein Ausreißerfilter
würde sie umkehren und bräuchte eine neue Zahl (A156).

**Selbstprüfung der Messung: gemessen wird nur, was der Gesundheitsanstieg bestätigt.** Seine Frage dazu:
„nicht bei denen messen, die damit vollgeheilt sind, weil sonst eine ueberheilung nicht festgestellt werden kann — oder
kann sie festgestellt werden?" Sie kann, wenn die Gesundheit beim Effekt bekannt ist: Meldet das Spiel einem Ziel mehr,
als ihm fehlte, meldet es die Bruttoheilung, und dann zeigt jeder Betrag das ganze Potential. Ob die Gesundheit beim
Effekt noch die vor der Heilung ist, ist nicht belegt — der vorhandene Code (`GetPartyMemberHPRatio`) rechnet mit beiden
Reihenfolgen. Deshalb hält `DataCenter.RecordHealEffect` jeden Wurf mit Betrag und Gesundheit je Ziel zurück, und
`GetPartyMemberHPRatio` bestätigt ein Ziel erst, wenn seine Gesundheit um das steigt, was die Heilung von dort aus
hinzufügen kann (Betrag, höchstens bis voll). Gemessen werden nur bestätigte Ziele; was bis zum Ende des Effektfensters
(`_effectEndTick`, dasselbe, das die Heilprojektion abwartet) nicht bestätigt ist, fällt heraus. Kam die Aktualisierung
vor dem Effekt, steigt nichts mehr, und das Ziel wird nicht gemessen; ein Treffer dazwischen verhindert die Bestätigung
ebenso — beides die sichere Richtung. **Grenzen:** Eine fremde Heilung im selben Fenster kann ein solches Ziel
fälschlich bestätigen; dann ist der Fehlbetrag zu klein angesetzt, und der Wurf gilt womöglich als Bruttomeldung, was
das Minimum senkt (Lux fällt dann eher). Ein zweiter eigener Heilwurf im selben Fenster schließt den ersten vorzeitig
ab.

**Das gemessene Schadenspotential je Gegneraktion — wo es gelesen wird und wo nicht.** Es liegt vor
(`13-aoe-damage-classification.md`, A99 bis A102). Gelesen wird es vom Minderungsurteil (`AreaCastIsWorthMitigating`),
von der Vorausheilung (`AnnouncedHitCallsForHealFirst`), vom zweiten Weg für große unterbrechbare Casts
(`IsHostileCastingLargeArea`), von beiden Zurückhaltungen bei kleinem Cast (`BmrRaidwideIsSmallListedCast`) und vom
Tankbuster-Plan, wenn er gegen einen Raidwide abwägt (`AnnouncedHitKills`, Konzept 09,
„Gemessener Tankbuster: das geringste Mittel“). Zwei Fragen dazu:

| Frage | Konzept | Stand |
|---|---|---|
| Wie steht es vor dem ersten Treffer eines Pulls? | hier | angekündigt und gemessen: vorhergesagt (Vorausheilung `AnnouncedHitCallsForHealFirst`, Minderung, Schranke, Tankbuster-Plan); unangekündigt (Trash-Auftakt): blind für den Verlauf, 2,5 s Anlauf, ohne Annahme nicht vorhersagbar (A340) |
| Wie hart schlägt ein Rückstoß, ein Stopp-Cast? | `13-…`, Abschnitt „Rückstoß- und Stoppliste: kein Anteil nötig“ | keine Entscheidung liest es: beide Listen öffnen nur Rückstoßschutz und Innehalten (A340) |

## Schaden über Zeit: HoT gegen DoT

**Was gilt:** H1 mit Lernen hinter der Option „Heal over time against an enemy's damage over time“, ab Werk an (A432;
„Aufbau von H1 mit Lernen“). Ein Heiler mit GCD-HoT – Weißmagier, Astrologe – legt ihn, wo der gemessene DoT ein
Mitglied innerhalb der Laufzeit des HoT unter die Einzelschwelle drückt, allein oder zusammen mit einem gemessenen
angekündigten Treffer, ab zwei solchen Mitgliedern den Gruppen-HoT; was schon
fehlt, heilen Lilien und direkte Heilungen nach der Regel ohne H1. Im Spiel nicht beobachtet. Verworfen sind Weg B in
seiner ersten Form, C, die Schätzung aus der bisherigen Laufzeit, seine Schwelle über vier Spieler und der HoT ohne
Schwelle („Entscheidung über die Wege“).

**Seine Angaben, im Wortlaut** (27.10.2026):
- Frage mit Gedankengang (der Idealfall darin beschreibt, keine Vorgabe): „theoretischer gedankengang, erst im loop und konzept weiterüberlegen, bevor lösungsvorschlag unterbreitet wird: es
  gibt dots durch gegner auf spieler. manche dots sind sehr gering, da lohnt erst eine heilung nach minuten. manche dots
  sind relativ stark, wo man fast mit den heilen nicht hinterherkommt. und andere haben fast ähnliche schadenswerte wie
  die heals over time. hinzu kommt, dass die dots andere laufzeiten haben als die heal over time. optimal wäre es, einen
  dot, der die gleiche laufzeit hat wie ein heal over time und auch das gleiche schadenspotential wie das heilpotential
  des heal over time hat, durch einen daraufgelegten heal over time zu neutralisieren. bei dots, die extremen schaden
  verursachen kann der heal over time schon unterstütztend gegenwirken, so dass die anderen heals nicht mehr so stark
  sein müssen. wo liegt hier das beste mittelmaß und wie kann man das umsetzen ohne wieder massig zuviel zu heilen?"
- Ergänzung, Frage: „und es gibt gruppendots wo man das mit gruppen heals over time gegenwirken könnte. auch hier die frage:
  ab wieviel personen und welchen potential?"
- Hinweis: „es gibt stärkere dots, meist bei savage raids."
- Sein Vorschlag zur Schwelle: „wenn man die gruppendot schwelle auf mehr als 4 spieler legt. ist der cast seltener."
  Dazu seine Frage: „weiterhin kann man beim ersten tick den schadensverlust des dots feststellen bei den
  gruppenmitgliedern?"
- Seine Frage zur Schwelle: „was wäre, wenn der hot in dem fall nicht an eine mindestschwelle vorhandener hp gebunden
  wäre? besser oder schlechter?"
- Seine Frage: „gibt es bessere hybride wege?"
- Hinweis: „savage zeromus, da entstehen grüne kugeln, die explodieren wenn man sie berührt und belegen einen mit einem
  extrem starken dot. das nur als ein beispiel, wo ein sofortiger hot zur zusätzlichen heilung nützlich ist. da hier das
  gegenheilen schon schwer wird." Geprüft: Zeromus ist eine Extreme-Prüfung (The Abyssal Fracture, BossMod `Ex7Zeromus`),
  kein Savage-Raid. Die Kugeln heißen Toxic Bubble, entstehen durch Void Bio; die Berührung (Void Bio Burst) bringt
  Schaden, Verwundbarkeit und den Status Giftpollen (englisch Pollen, Id 1507), nicht entfernbar; „massive damage-over-time, which will likely
  kill them" (consolegameswiki). Stärke und Dauer nennt keine Quelle.
- Hinweis: „dots sind selten durch esuna entfernbar, ausser evtl. gift". Geprüft am Spielblatt (Abschnitt „Mechanik",
  „Entfernbar").

### Mechanik

- *Ticks:* Jeder DoT und jeder HoT tickt alle 3 s auf dem eigenen Takt des Ziels (`DotTickTracker`, Werkzeugquelle).
  Das Spiel meldet je Ziel einen zusammengefassten Tick aller DoTs und einen aller HoTs, „an aggregated tick for every
  DoT/HoT source on that target from all sources"; Bodeneffekte gesondert (cactbot LogGuide, Zeile 24), mit ihrem Status: Eine heilende Fläche zählt
  damit als HoT des Mitglieds (Konzept 07, „Ein laufender HoT senkt die Heilschwellen“). Den Betrag
  sieht also, wer das Ereignis liest, nicht aber, welcher Anteil von welchem Status stammt.
- *Gegnerische DoTs erkennen:* 386 Status des Blatts `Status` nennen „damage over time" in ihrem Wirktext, 340 davon an
  keinen Job gebunden (xivapi v2, 27.10.2026), in wechselnder Fügung: „Taking damage over time",
  „Sustaining fire damage over time", bei Tiefkühlung „dealing damage over time", bei Halbverschlungen
  „causing damage over time" (xivapi v2, 27.10.2026; die drei letzten aus seinem Mitschnitt vom 25.10.2026). Erkennbar
  wie Pyretic am eigenen Wirktext (A338; Konzept 03,
  „Status, unter denen nicht gehandelt werden soll („No-casting debuffs")“), also an der Teilzeichenkette; Restzeit aus
  dem Status. Der gemessene Tick erkennt jeden DoT ohne Wirktext.
- *Entfernbar* (sein Hinweis, geprüft): 90 der 340 nicht jobgebundenen DoT-Status tragen `CanDispel`, gut jeder vierte
  (xivapi v2, 27.10.2026). Gift am häufigsten (8 von 15 Zeilen), aber nicht allein: Blutung 8 von 23, Beißender Wind
  (Windburn) 5 von 16, Stromschlag 4 von 17, Brandwunde 4 von 23; Tiefkühlung und Umschlungen nie. In seinen
  Mitschnitten waren Gift und Stromschlag entfernbar, Blutung, Brandwunde, Giftpollen und Verdauung nicht; Pollen bei
  Zeromus ebenso nicht. Wann RSR einen entfernbaren DoT reinigt und wann die Heilung über Zeit antwortet, steht in
  Konzept 07, „Reinigung oder Heilung“ (sein Hinweis vom 05.11.2026:
  „Blutung ist eher etwas, was man mit einem HoT entgegenwirkt").
- *HoT-Potenzen* (Job-Guide, 27.10.2026): Regen 250 je Tick für 18 s, 400 MP; Resega (Medica III) 250 sofort und 175
  je Tick für 15 s, 1000 MP, 2 s Wirkzeit; Medica II 250 und 150 je Tick für 15 s; Refugium (Asylum) 100 je Tick für
  24 s, oGCD alle 90 s; Göttliche Umarmung ein Schild, nach dessen Bruch oder Ablauf 200 je Tick für 15 s; Glockenspiel
  heilt bei jedem Schaden am Weißmagier, auch durch einen DoT (The Balance). Die übrigen Heiler: Helios Conjunction 250
  und 175 je Tick für 15 s, Aspected Benefic 250 und 250 je Tick für 15 s (beide GCD, Astrologe); Celestial
  Opposition 200 und 100 je Tick für 15 s, Whispering Dawn 80 je Tick für 21 s, Sacred Soil 100 je Tick für 15 s,
  Physis II 130 je Tick für 15 s, Kerachole 100 je Tick für 15 s (alle oGCD). Zum Vergleich Cure II 800 (1000 MP),
  Cure III 600 je Getroffenem, Medica 400, Afflatus laetitiae 400. The Balance nennt für Resega 150 je Tick; es gilt
  der Job-Guide.
- *Lilien:* Afflatus solatii und Afflatus laetitiae kosten weder MP noch – mit Afflatus miseriae – Schaden; The Balance
  nennt sie potenzneutral und rät, sie vor dem Überlauf auch ohne Bedarf zu nutzen, nur nicht als reine Überheilung.
- *Tickbetrag je Mitglied – seine Frage nach dem ersten Tick:* Ja. Das Plugin DeathRecap hängt sich mit derselben
  Signatur wie RSRs `Watcher` in die Verarbeitung von ActorControl und liest auf Spielern Kategorie 0x605 als DoT-Tick,
  Betrag im zweiten Parameter, und 0x604 als HoT-Tick, Betrag im zweiten, Status-Id im ersten, wo sie nicht 0 ist,
  kritisch im vierten (Werkzeugquelle, Stand 02.05.2026). RSR empfängt 0x605 und liest daraus den Zeitpunkt
  (`DotTickTracker`) und den Betrag (`Watcher`, `DotOnParty.RecordDotTick`, A432); das Ereignis kommt für jedes Ziel mit DoT, auch für Gruppenmitglieder – seine Mitschnitte zeigen
  DoT-Ticks auf drei Spielern. Der erste Tick fällt 0–3 s nach dem Auflegen, auf dem Takt des Mitglieds, und nennt
  seinen Verlust in Lebenspunkten, also auch als Anteil seiner maximalen HP. Wer einen DoT trägt und wie lange, zeigt
  der Status schon beim Auflegen. *Grenzen:* Der Betrag ist die Summe aller DoTs auf dem Mitglied, nicht je Status –
  für die Heilung zählt ohnehin die Summe; jeder weitere Tick misst neu, ein wachsender DoT wird also nachgeführt.
  *Schild:* Ein Schild schluckt den Tick, und der gemeldete Betrag steht danach – gemessen an seinem Mitschnitt vom
  25.10.2026: sechs Ticks unter Galvanize meldeten 0, einer im Augenblick des Bruchs 678 statt rund 1000, danach
  wieder rund 1000 (ACT liest dieselben Netzwerkdaten). Ob prozentuale Minderung den Tick senkt, ist unbelegt. BossMod
  führt mit 23 eine Kategorienummer des alten Dissectors; 0x605 lesen RSRs Upstream (für den Takt, seit 24.10.2026)
  und DeathRecap übereinstimmend. *Vor dem ersten Tick* ist die Stärke unbekannt: Ein
  Status trägt keine Potenz (Blatt `Status`), die Stärke setzt der Inhalt. Eine je Status gelernte Stärke brächte
  höchstens einen Tick früher und läge falsch, wo derselbe allgemeine Status anderswo anders stark ist (Schluss) –
  nicht vorgesehen.
- *Eigener HoT in Lebenspunkten:* hängt an den Werten des Heilers. Die HoT-Ticks (0x604) fassen alle Heiler auf dem
  Mitglied zusammen; den eigenen Anteil gibt die gemessene Heilung je Potenz der eigenen direkten Heilungen
  (`FullAmount` im Effekt-Handler).

### DoTs über alle Inhalte

Seine Mitschnitte sind eine Stichprobe aus wenigen Instanzen; die Breite geben die Spielblätter und die Kampfmodule
(seine Vorgabe vom 27.10.2026, `CLAUDE.md`, „Maßstab: das Spielgeschehen").

- *Kämpfe:* In mindestens 128 Kämpfen, die BossMod und BossmodReborn beschreiben (Stand 27.10. und 20.10.2026, beide der
  jeweils neueste Commit), fällt ein gegnerischer DoT-Status auf Spieler: 28 Allianz-Raids, 16 Dungeons, 12 Savage, 11
  Trials, 10 Extreme, 4 Criterion, 3 Ultimate, dazu Foray, Varianten, Deep Dungeons und weitere. Untergrenze: Nicht jeder
  Kampf hat ein Modul, nicht jedes Modul führt seine Status.
- *Ganze Gruppe:* In sechs Modulen nennt der Kommentar einer Aktion einen Raidwide mit DoT, darunter Zeromus (Big Bang,
  Big Crunch), Rubicante und Valigarmanda (Extreme) und Shadow Lord (Allianz-Raid, BossMod `A14ShadowLord`).
- *Entfernbar:* In 39 dieser Kämpfe ist mindestens einer der DoT-Status entfernbar.
- *Stärke und Dauer* stehen in keinem Blatt und keinem Modul; Stärke setzt der Inhalt, Dauer die Aktion. Messbar sind
  beide nur im Kampf (Tick, Restzeit). In seinem Mitschnitt vom 25.10.2026 hatte die Hälfte der DoT-Status kein festes
  Ende (Restzeit 9999: Brandwunde, Giftpollen, Halbverschlungen, Umschlungen; mit Ende: Blutung 20 s, Tiefkühlung 20 s,
  Stromschlag 30 s, Verdauung 120 s).

### Was seine Mitschnitte zeigen

Seine ACT-Mitschnitte vom 25. und 26.10.2026 (A428, A430), ausgewertet mit `act_heal_need.py`: Pilgers Pfad als
Beschwörer; als Weißmagier Alexandria, Der Außenposten, Das Klyteum, die Allianz-Raid-Instanz Die Welt der
Dunkelheit (stufensynchron), Zoraal Ja (Zel Tajaal) und Alexander, zusammen rund 100 Minuten Kampf.

- *Gegnerische DoTs auf Spielern:* Pilgers Pfad 71–90 225 Ticks, im Median 0,59 % der maximalen HP je Tick, 90 % unter
  2,1 % – schwach gegen jeden HoT (Regen-Tick im Median 3,4 %), seine „heilung nach minuten". Welt der Dunkelheit 35
  Ticks, im Median 7,4 %, höchstens 15 % (Blutung auf dem Tank 10–11 % je Tick über 20 s; Halbverschlungen 7–8 % auf
  drei Mitgliedern). Savage hatte keiner seiner Mitschnitte; die stärkeren DoTs dort sind sein Hinweis, ihre Größe
  unbelegt.
- *Tode:* 24 Tode von Gruppenmitgliedern, 23 davon in der Welt der Dunkelheit, keiner mit nennenswertem DoT-Anteil in
  den zehn Sekunden davor (höchstens 2 % der maximalen HP); getötet haben große Einzeltreffer.
- *GCD-HoTs ohne Bedarf* (das Ziel – bei einem Gruppen-HoT zwei Mitglieder – wäre ohne jede Heilung innerhalb der
  Laufzeit nicht unter 65 % gefallen, nach dem Schaden, der tatsächlich folgte): Regen 22 von 110 (Alexandria 4/24,
  Außenposten 2/26, Klyteum 9/16, Welt der Dunkelheit 7/44), Resega 2 von 4, Medica II 2 von 7. Rund 26 GCDs in 100
  Minuten, gut 1 % aller GCDs; ein Teil davon ist Regen auf dem Tank vor dem Pull, der den Schaden absichtlich
  vorwegnimmt (A184).
- *Wo die HoT-Ticks landen,* nach den eigenen HoTs auf dem Mitglied: unter einem GCD-HoT (Regen, Resega, Medica II) in
  den Dungeons Alexandria und Der Außenposten 38–45 % Überheilung, im Klyteum, in der Welt der Dunkelheit und in Zel
  Tajaal 62–77 %; unter
  einem freien HoT (Refugium, Göttliche Umarmung) 71–88 %. xivanalysis bewertet GCD-Heilungen, GCD-HoTs und Tetragrammaton, mit dem
  Ziel höchstens 35 % Überheilung; Lilien, Refugium, Göttliche Umarmung, Glockenspiel und Assise lässt es außen vor
  (`jobs/whm/modules/Overheal.tsx`, Community-Quelle).
- *Zoraal Ja* (73 % der eigenen HoT-Ticks auf voller Gesundheit): Refugium viermal, jedes Mal
  gebraucht; Resega zweimal. Auf volle Gesundheit fielen die Ticks, weil danach Afflatus laetitiae (19-mal, darunter
  das Leeren vor dem Lilienüberlauf) und der zweite Heiler auffüllten. Dieses Überheilen kostete keinen GCD und keinen
  Schaden.

Das Überheilen, das er beschreibt, ist also messbar, kostet aber fast nur dort etwas, wo ein GCD-HoT ohne Bedarf
fällt – und das ist selten.

### Was RSR ohne H1 tut (die Untergrenze, die H1 behält)

- *Ob geheilt wird:* Einzel- und Flächenschwellen auf die vorausberechnete Gesundheit (`HealAheadOfDamage`, A182, A191).
  Die Vorausschau liest den Gesundheitsverlauf des Mitglieds (`RecordedHP`, `GetCorrectedTTK`), also den Nettostrom aus
  DoT, anderem Schaden und laufenden HoTs, und blickt nur bis zu dem Augenblick, in dem die Heilung landet
  (`GetForecastHealthRatio`); wann der DoT endet, liest sie nicht. Die Gruppenheilung öffnet ab drei Mitgliedern unter
  der Einzelschwelle oder nach dem Schnitt der vier niedrigsten (`StateUpdater.ShouldHealArea`). Ein Mitglied, das
  seinem HoT überlassen ist (Konzept 07, „Ohne Gefahr trägt der HoT“), zählt für keine der beiden Fragen. Ein DoT, den
  der HoT nicht ausgleicht, beendet das mit seinem ersten Tick.
- *Laufender HoT:* senkt die Heilschwellen (Konzept 07, „Ein laufender HoT senkt die Heilschwellen“); wie stark er gegen
  den Strom ist, weiß die Senkung nicht.
- *Womit:* je Job; beim Weißmagier Afflatus solatii zuerst, dann Regen, solange das Ziel über `RegenHeal` (30 %) steht
  und keins trägt, sonst Cure II; für die Gruppe Afflatus laetitiae zuerst, Resega, wenn weniger als die Hälfte der
  Gruppe es trägt; Regen auf dem Tank im Pull (`TryPullUpkeepOnTank`, A184). Lilien leert RSR vor dem Überlauf auch
  ohne Bedarf, nach einem angekündigten Raidwide statt davor (`UseLilyWhenFull`, A292).

### Die Rechnung

Je Mitglied: der gemessene DoT-Tick *d* und die Restzeit des DoT, der Tick des eigenen HoT *h* auf ihm und seine Ticks
*N*, die fehlende Gesundheit *m*, der übrige vorausgesagte Schaden im Fenster (Verlauf, angekündigte Treffer) und die
HoT-Ticks anderer auf ihm. Was ein HoT auf fehlender Gesundheit landet, ist Tick für Tick das Kleinere aus *h* und dem
dann fehlenden Leben:
- *d ≥ h* (starker DoT): Jeder Tick landet ganz; der HoT trägt *h* von jedem Tick, den Rest *(d − h)* tragen andere
  Heilungen – kleiner und später, weil die Vorausschau den flacheren Verlauf liest.
- *d ≈ h, gleiche Laufzeit* (sein Idealfall): Der HoT neutralisiert, die Gesundheit bleibt stehen, nichts fließt über.
- *d < h* (schwacher DoT): Landen kann nur *m + d·N* – was fehlt plus was der DoT im Fenster nimmt; der Rest fließt über.
- *Laufzeiten:* Endet der DoT vor dem HoT, landen die späteren Ticks nur noch auf dem, was bis dahin fehlt.

**Das Mittelmaß sind zwei Fragen, nicht eine Zahl** – so wie Konzept 07 „wer" und „womit" trennt
(„Das Mittel richtet sich nach der Gefahr, nicht nach dem Gesundheitsstand“):
1. *Ob:* Die Regel ohne H1 bleibt die Untergrenze – wer nach ihr Heilung braucht, bekommt sie. Darüber hinaus: Fiele das
   Mitglied innerhalb der Laufzeit des HoT unter die Einzelschwelle, durch den gemessenen DoT bis zu seinem Ende,
   abzüglich der laufenden HoT-Ticks? Dann der HoT jetzt, auch bei voller Gesundheit. Gemessene angekündigte Treffer rechnet
   sie mit („Aufbau von H1 mit Lernen“, Punkt „Angekündigte Treffer“). Anderen Schaden schreibt diese Frage nicht über die
   HoT-Laufzeit fort: Kein Client kennt ihn, und der Gesundheitstrend überschätzt ihn nach jedem Treffer (Abschnitt
   „Die Wege und was sie im Kampf ändern", B mit Trend). Was ein schwacher DoT nimmt, füllt die nächste Heilung auf, die
   ohnehin kommt – seine „heilung nach minuten", hergeleitet statt gesetzt.
2. *Womit:* gegen den Verlust, den der DoT bis zu seinem Ende bringt, ein HoT: Er landet Tick für Tick auf dem, was der
   DoT nimmt, eine direkte Heilung bei voller Gesundheit dagegen auf nichts. Was jetzt schon fehlt, heilt die Regel ohne
   H1 mit dem Mittel, das am meisten auf fehlende Gesundheit legt, je Schaden, den es kostet: Lilien zuerst (mit
   Afflatus miseriae schadensneutral), dann je GCD, bei Gleichstand je MP. Ein HoT schlägt die direkte Heilung, sobald
   er mehr landet als sie: Regen (1500) gegen Cure II (800) also, wenn mindestens 800/1500 ≈ 53 % seiner Ticks landen –
   aus den beiden Potenzen, nicht gesetzt; mit gemessenen Beträgen dasselbe in Lebenspunkten.

### Gruppen-DoTs: ab wie vielen und bei welchem Potenzial

Dieselbe Rechnung über alle Mitglieder im Wirkbereich: Ein Gruppen-HoT landet die Summe dessen, was er bei jedem
Einzelnen landet; sein Sofortanteil landet nur auf dem, was schon fehlt. Das Modell `dot_hot_model.py` (ohne
Rückstand, sechs Ticks DoT, Regen-Tick als Maß):

| DoT-Tick | je GCD vorn | je MP vorn |
|---|---|---|
| ¼ Regen-Tick | Resega ab 2 Betroffenen | Resega ab 3 |
| 1 Regen-Tick | Resega ab 2 | Regen bis 4, Resega ab 5 |
| 2 Regen-Ticks | Resega ab 2 | Regen bis 4, Resega ab 5 |

Ab dem Resega-Tick (175, also 0,7 Regen-Tick) landet jeder Gruppen-Tick ganz. Die Antwort auf „ab wieviel personen":
ab zwei Betroffenen, die Heilung brauchen, je GCD; je MP später, weil Regen nur 400 MP kostet. Der GCD ist das knappe
Gut (er kostet Schaden), MP füllt Klartraum nach – deshalb je GCD, MP bei Gleichstand. Gezählt werden nur Mitglieder,
die nach Frage 1 Heilung brauchen; wer voll ist, zählt nichts.

**Sein Vorschlag, die Schwelle über vier Spieler zu legen** (27.10.2026, geprüft, nicht übernommen): Seltener wird der
Gruppen-HoT damit, ja. Was an seine Stelle tritt, rechnet das Modell für eine ganze Gruppe mit einem Heiler allein
(Resega ab *k* Mitgliedern, die nach Frage 1 Heilung brauchen und noch kein Resega tragen, sonst Regen auf das
niedrigste, Cure II, wenn alle eins tragen oder eins bei 30 % steht); „ab 3" liegt nahe am Verhalten ohne H1, das die
Gruppenheilung ab drei Mitgliedern unter der Einzelschwelle nimmt (`StateUpdater`, `areaSpellCount > 2`):

| Lage | ab 2 | ab 3 | ab 5 (sein Vorschlag) |
|---|---|---|---|
| Achtergruppe, DoT in Stärke eines Regen-Ticks 18 s auf 4, 25 % Rückstand | 1 GCD, Tiefpunkt 70 % | 1 GCD, 70 % | 6 GCDs, 3600 MP, 61 % |
| Achtergruppe, Raidwide und derselbe DoT auf allen | 1 GCD, 70 % | 1 GCD, 70 % | 1 GCD, 70 % |
| Vierergruppe, Raidwide und derselbe DoT auf allen | 1 GCD, 70 % | 1 GCD, 70 % | 6 GCDs, 3600 MP, 61 % |
| Vierergruppe, derselbe DoT auf 3 | 1 GCD, 70 % | 1 GCD, 70 % | 4 GCDs, 2200 MP, 65 % |
| Achtergruppe, starker DoT 6 % je Tick 30 s auf 2, 20 % Rückstand | 5 GCDs, 67 % | 8 GCDs, 65 % | 8 GCDs, 65 % |
| Achtergruppe, schwacher DoT 0,6 % je Tick 5 min auf 4 | 2 GCDs, 68 % | 2 GCDs, 68 % | 8 GCDs, 66 % |
| Achtergruppe, starker DoT auf allen | 12 GCDs, 48 % | 12 GCDs, 48 % | 12 GCDs, 48 % |

- *Was die Schwelle über vier spart:* Überheilung. Die fällt bei einem Gruppen-HoT auf die Mitglieder ohne DoT (50 %,
  wenn vier von acht ihn tragen) – und kostet nichts, weil derselbe eine GCD sie mitbringt.
- *Was sie kostet:* Wo zwei bis vier Mitglieder Heilung brauchen, treten Einzelheilungen an die Stelle des einen
  Gruppen-HoT – bis sechs GCDs mehr, also sechs Schadenszauber weniger, mehr MP und ein Tiefpunkt bis 9 Punkte tiefer. In
  der Vierergruppe (Dungeons, Pilgers Pfad) fiele der Gruppen-HoT gegen DoTs ganz weg.
- *Wo sie nichts ändert:* Nach einem Raidwide brauchen alle Heilung, jede Schwelle ist erreicht. Dort entsteht das
  gemessene Überheilen (Zoraal Ja): Refugium, gebraucht, dessen Ticks nach Afflatus laetitiae und den Heilungen des
  zweiten Heilers auf volle Gesundheit fallen. Keine Zahl verhindert das, und es kostet keinen GCD.
- *Mit zweitem Heiler* (Achtergruppe): Die Vorausschau liest die HoT-Ticks aller Heiler auf jedem Mitglied (0x604);
  wen der andere schon abdeckt, der zählt nicht. Legt der andere seinen HoT im selben Augenblick, ist er noch nicht zu
  sehen – ein doppelter Gruppen-HoT bleibt möglich, Preis ein GCD.

Überheilung ist also nicht das Maß: Sie kostet nur, wo sie einen GCD oder knappes MP kostet. Das Maß sind die GCDs, die
der Heilung statt dem Schaden gehören, und der Tiefpunkt der Gruppe.

**Seine Frage, den HoT an keine HP-Schwelle zu binden** (27.10.2026): Das Modell legt dazu den HoT auf jeden DoT-Träger,
der noch keinen trägt, auch wo Frage 1 „nicht heilen" sagt; sonst wie mit Schwelle. In diesen Lagen folgt außer dem
DoT kein Schaden, „mit Schwelle" ist also H1 (Abschnitt „Die Wege und was sie im Kampf ändern").

| Lage | mit Schwelle | ohne Schwelle |
|---|---|---|
| Ein Mitglied, schwacher DoT 0,6 % je Tick 5 min (sein Lauf in Pilgers Pfad) | 2 GCDs, Tiefpunkt 68 % | 17 GCDs, 82 % Überheilung, Tiefpunkt 99 % |
| Ein Mitglied voll, DoT in Stärke eines Regen-Ticks 18 s (sein Idealfall) | kein GCD, endet bei 80 % | 1 GCD, endet bei 100 % |
| Dasselbe mit 20 % Rückstand | 1 GCD, 77 % | gleich |
| Ein Mitglied, starker DoT 6 % je Tick 30 s | 2 GCDs, Tiefpunkt 71 % | 3 GCDs, Tiefpunkt 82 % |
| Gruppe nach einem Raidwide mit DoT auf allen (acht oder vier) | 1 GCD | gleich |
| Achtergruppe, starker DoT auf 2 | 5 GCDs, 67 % | 7 GCDs, 70 % |
| Achtergruppe, schwacher DoT auf 4 über 5 min | 2 GCDs | 20 GCDs, 90 % Überheilung |

- *Schlechter* überall, wo der DoT schwach oder mittel ist und nichts folgt: In seinem Lauf in Pilgers Pfad wären es 15
  GCDs mehr in fünf Minuten, also 15 Schadenszauber weniger, für Lebenspunkte, die niemand braucht.
- *Besser* nur als Puffer gegen Schaden, der folgt: Wer bei einem starken DoT dauerhaft unter einem HoT steht, liegt
  rund zehn Punkte höher, wenn der nächste Treffer kommt; Preis ein GCD je HoT-Laufzeit.
- *Gleich* nach einem Raidwide, weil dort der HoT mit Schwelle ohnehin fällt.
- *Wo der Puffer hingehört:* vor einem angekündigten Treffer (aus BossMod, ohne Modul erst am Wirkbalken des Gegners);
  ist keiner angekündigt, bleibt der GCD für Schaden. Dort legen ihn die Vorausheilung und Frage 1, die gemessene
  angekündigte Treffer mitrechnet („Aufbau von H1 mit Lernen“, Punkt „Angekündigte Treffer“). Ohne Schwelle zahlt der Heiler den Puffer auch dann,
  wenn nichts kommt.
- *Lesart der unteren Schwelle* (Regen nur über `RegenHeal`, 30 %): Ohne sie bekäme ein Mitglied bei 25 % unter einem
  DoT von 6 % je Tick Regen (3,4 % je Tick) statt Cure II (10,9 % sofort) und fiele weiter. Diese Schwelle bleibt.

Ergebnis: mit Schwelle besser. Ohne Schwelle lohnt der HoT nur dort, wo ein weiterer Treffer wahrscheinlich ist; das
zeigt ein angekündigter Treffer, den Frage 1 deshalb mitrechnet („Aufbau von H1 mit Lernen“,
Punkt „Angekündigte Treffer“).

### Die Wege und was sie im Kampf ändern

| Option | Im Kampf besser | Im Kampf schlechter |
|---|---|---|
| **0 – wie ohne H1** | nichts zu bauen; GCD-HoTs ohne Bedarf nur gut 1 % der GCDs (Mitschnitte) | der HoT kommt erst, wenn die Schwelle fast erreicht ist; starker DoT: Tiefpunkt 60 % statt 71 % (Modell); kennt das Ende des DoT nicht |
| **A – Neutralisieren nach Verhältnis** (HoT, wenn *d* mindestens ein fester Anteil von *h*) | einfach | feste Zahl; heilt einen schwachen DoT nie und einen gleich starken auch dann, wenn nichts fehlt und nichts droht |
| **B – nach wirksamer Heilung über die HoT-Laufzeit** (erste Form) | wer allen künftigen Schaden kennt, hält den Tiefpunkt höher | kein Client kennt ihn; mit dem Gesundheitstrend fortgeschrieben heilt B einen einzelnen Raidwide von 30 % mit drei GCDs auf volle Gesundheit, wo ohne H1 keiner fällt – **verworfen** |
| **C – B und die Schwellensenkung aus der Stärke des laufenden HoT** | Folgeheilungen auch neben fremden HoTs passend | die Vorausschau liest den flacheren Verlauf schon, Doppelzählung – **verworfen** |
| **H1 – schmale Mischform:** Regel ohne H1 als Untergrenze; dazu ein GCD-HoT, wo der gemessene DoT innerhalb der Laufzeit des HoT unter die Schwelle drückt, allein oder mit einem gemessenen angekündigten Treffer; Gruppen-HoT ab zwei solchen Mitgliedern; Lilien und freie HoTs wie ohne H1 | im Modell mit einem Heiler und ohne angekündigten Treffer in keiner Lage mehr GCDs als ohne H1, Tiefpunkt überall mindestens so hoch (das Modell kennt weder Lilien noch oGCD-Heilungen: Wo eine Lilie bereitsteht, heilt die Regel ohne H1 an der Schwelle ohne Schadensverlust, und H1 gibt für den höheren Tiefpunkt einen Schadens-GCD her; mit zweitem Heiler kann H1 einen GCD kosten, den dessen spätere Heilung erspart hätte; darauf baut die Regel nicht, weil das Verhalten anderer Spieler kein Grund ist); starker DoT 71 % statt 60 % mit 800 statt 1400 MP (Modell) | greift bei mittleren und starken DoTs, bei einem schwachen nur, wenn das Mitglied schon nahe der Schwelle steht; in seinem Hauptinhalt selten; braucht die Tickmessung |
| **H2 – Kosten nach Verdrängtem:** dazu oGCD-HoTs nach Bedarf, mit Vorbehalt ihrer Abklingzeit für den nächsten Raidwide | gilt für alle vier Heiler gleich | oGCD-HoTs kosten keinen Schaden, zu sparen ist nichts; braucht die Zeit bis zum nächsten Raidwide (BossMod oder gelernt) – **nicht gebaut**; neu zu prüfen erst, wenn eine Messung zeigt, dass ein oGCD-HoT gegen einen DoT dem nächsten Raidwide fehlt |
| **H3 – nur messen** | Tickbeträge für spätere Regeln | ändert im Kampf nichts |
| **H1 mit Lernen:** H1, dazu Stärke (Betrag je Tick in Lebenspunkten, je Mitglied in seinen Anteil umgerechnet) und Lebensdauer je Status und Gebiet aus früheren Treffern, gespeichert wie die übrigen gelernten Tabellen; ab dem zweiten Treffer fällt der HoT beim Auflegen, vor dem ersten Tick, und ein DoT ohne festes Ende wird mit seiner gelernten Lebensdauer fortgeschrieben | sein „sofortiger HoT": HoT und DoT ticken vom ersten Tick an zusammen; Zeromus-artiger DoT (angenommen 15 % je Tick, vier Ticks) Tiefpunkt 64,5 % statt 57,7 % ohne H1, kein GCD mehr (Modell); bei einem tödlichen DoT von 25 % je Tick nur 35,4 statt 32 %, den Tod verhindern dort die direkten Heilungen an den Schwellen | wirkt erst ab dem zweiten Treffer desselben Status im selben Gebiet; eine weitere gelernte Tabelle |
| **H1 mit Schätzung:** Ende unbekannt, so viele Ticks erwartet, wie schon gelaufen sind | ohne frühere Treffer | beim Zeromus-artigen DoT ein GCD mehr ohne höheren Tiefpunkt, beim kurzen DoT (7,5 %, drei Ticks) ein HoT, den niemand braucht – **verworfen** |

Das Modell (`dot_hot_model.py`), einzelnes Mitglied mit Weißmagier-Voreinstellungen; „B mit Trend" ist B, wie ein Client
es rechnen könnte (anderer Schaden aus dem Schnitt der letzten vier Ticks über die HoT-Laufzeit fortgeschrieben):

| Lage | ohne H1 | B mit Trend | H1 | H1 mit Lernen |
|---|---|---|---|---|
| Schwacher DoT 0,6 % je Tick über 5 min | 2 GCDs, Tiefpunkt 65 % | 2 GCDs, 68 % | 2 GCDs, 68 % | 2 GCDs, 68 % |
| DoT in Stärke eines Regen-Ticks, 20 % Rückstand | 1 GCD, 66 % | 1 GCD, 77 % | 1 GCD, 77 % | 1 GCD, 80 % |
| Starker DoT 6 % je Tick über 30 s | 2 GCDs, 1400 MP, 60 % | 2 GCDs, 1400 MP, 71 % | 2 GCDs, 800 MP, 71 % | 2 GCDs, 800 MP, 74 % |
| Tank, DoT 3 % und Auto-Angriffe 2 % je Tick | 2 GCDs, 60 % | 3 GCDs, 75 % | 2 GCDs, 66 % | 2 GCDs, 66 % |
| Ein Raidwide von 30 %, dann nichts | kein GCD, 70 % | 3 GCDs, 2400 MP, 70 % | kein GCD, 70 % | kein GCD, 70 % |
| Raidwide von 30 % und DoT in Stärke eines Regen-Ticks | 1 GCD, 67 % | 4 GCDs, 3400 MP, 67 % | 1 GCD, 67 % | 1 GCD, 70 % |
| Zeromus-artig (Annahme; Stärke und Dauer nennt keine Quelle): 15 % je Tick, vier Ticks, Ende im Status unbekannt | 2 GCDs, 58 % | 3 GCDs, 72 % | 2 GCDs, 61 % (Ende als bekannt gerechnet) | 2 GCDs, 64,5 % |
| Wie Halbverschlungen: 7,5 % je Tick, drei Ticks, Ende unbekannt | kein GCD, 78 % | kein GCD, 78 % | kein GCD, 78 % | kein GCD, 78 % |
| Tödlicher DoT (Annahme): 25 % je Tick, vier Ticks | 6 GCDs, 32 % | 6 GCDs, 32 % | 6 GCDs, 32 % | 6 GCDs, 35,4 % |

Das angenommene Zeromus-Beispiel ist nicht tödlich (vier Ticks zu 15 % lassen auch ohne Heilung 40 %); bei einem
tödlichen DoT trägt der HoT je Tick einen Regen-Tick (3,4 %), und den Tod verhindern die direkten Heilungen an den
Schwellen.

„H1" rechnet hier mit bekanntem Ende; ohne gelernte Lebensdauer lässt H1 einen DoT ohne festes Ende der Regel ohne H1.
Die Stärke des Zeromus-DoT ist unbelegt; 15 % je Tick ist eine Annahme für „extrem stark".

Für Gruppen-DoTs rechnet das Gruppenmodell („Gruppen-DoTs: ab wie vielen und bei welchem Potenzial“) schon so wie H1: Es kennt nur den DoT und den Rückstand, keinen
weiteren Schaden.

**Seine Frage nach hybriden Wegen:** H1 ist einer, und er beantwortet zugleich seine Frage nach der Schwelle: Der HoT
hängt dort nicht an der vorhandenen Gesundheit, sondern an der, auf die der DoT das Mitglied bis zu seinem Ende
drückt – bei voller Gesundheit ebenso wie bei halber.

### Was dagegen spricht

Gegen B in seiner ersten Form hält die zweite Hypothese (Option falsch): Die Frage „fiele das Mitglied innerhalb der
HoT-Laufzeit unter die Schwelle" braucht allen Schaden der nächsten 15–18 s. Den kennt kein Client; der
Gesundheitstrend, den RSR hat, überschätzt ihn nach jedem Treffer (Modelltabelle in „Die Wege und was sie im Kampf ändern“, B mit Trend). B ist verworfen. Gegen H1:

- *Kein Defekt?* Teilweise. GCD-HoTs ohne Bedarf kosten ohne H1 gut 1 % der GCDs, und H1 spart sie nicht – die Regel
  ohne H1 bleibt Untergrenze, und Regen vor dem Pull ist gewollt (A184). Ein Tod durch einen DoT ist in seinen
  Mitschnitten nicht belegt, im Spiel aber angelegt: Pollen bei Zeromus tötet laut consolegameswiki „likely". H1 ist
  deshalb keine Sparmaßnahme, sondern der rechtzeitige HoT bei einem DoT, der
  sicher kommt und dessen Ende feststeht: Blutung auf dem Krieger (25.10.2026, 10–11 % je Tick über 20 s) bekam Regen
  nach dem dritten Tick, Cure II bei 62 %; H1 legt Regen beim ersten. Was das im Kampf bringt, zeigt nur das Modell –
  darum hinter einer Option.
- *Option falsch?* Widerlegt, soweit prüfbar: Der Tickbetrag steht nach dem Schild (gemessen), ein geschluckter Tick
  meldet 0, und H1 wartet zu Recht, bis Schaden ankommt. Entfernbare DoTs reinigt RSR nach Konzept 07,
  „Reinigung oder Heilung“; wo es nicht reinigt, antwortet H1, wo der DoT bis zur Schwelle drückt. Die HoT-Ticks des
  zweiten Heilers stecken in der Messung (0x604); nur ein HoT, den er im selben Augenblick legt, ist nicht zu sehen –
  Preis ein GCD. Ob prozentuale Minderung den Tick senkt, ist unbelegt; die Messung je Tick führt sie ohnehin mit. Ein
  DoT ohne festes Ende (im Client Restzeit 0, im Mitschnitt 9999; etwa Halbverschlungen und Giftpollen, die mit der
  Mechanik enden) lässt sich nicht aus dem Status fortschreiben – Halbverschlungen endete nach drei Ticks. Die Restdauer
  aus der bisherigen Laufzeit zu schätzen, ist widerlegt (Modell: ein GCD mehr ohne Gewinn, ein HoT ohne Bedarf). H1
  lässt solche DoTs der Regel ohne H1, bis es ihre Lebensdauer in diesem Gebiet gelernt hat. Eine gelernte Stärke kann
  falsch sein, wenn derselbe Status im selben Gebiet verschieden stark trifft; der erste Tick misst nach, Preis
  höchstens ein HoT.
- *Ausgeliefert, nichts ändert sich – warum?* Widerlegt für das Spiel, nicht für seinen Hauptinhalt. In Pilgers Pfad
  (0,59 % je Tick) greift H1 nur bei einem Mitglied nahe der Schwelle: Sechs Ticks nehmen 3,5 %, also ab rund 68,5 %;
  dort kommt der HoT etwas früher als die Heilung an der Schwelle, ohne zusätzlichen GCD (Modell: Tiefpunkt 68 statt 65
  %). Aber gegnerische DoTs auf Spielern gibt es in vielen Kämpfen, auch in Savage, Extreme, Ultimate und Criterion und
  mit DoT auf der ganzen Gruppe (Abschnitt „DoTs über alle Inhalte“). Sichtbar wird H1 dort und bei mittleren DoTs:
  Tiefkühlung (20 s, rund 10 % je Tick auf zwei Mitgliedern, 25.10.2026) drückt beide ohne Heilung binnen vier Ticks
  unter 65 %, H1 legt beim ersten Tick den Gruppen-HoT; Pollen bei Zeromus mit Lernen ab dem zweiten Treffer beim
  Auflegen. Gemessen ist das in keinem Mitschnitt aus diesen Inhalten.
- *Gegenposition aus der Community:* The Balance empfiehlt, GCD-Heilungen zu meiden, wo oGCDs reichen, und nennt Regen
  die stärkste Einzel-GCD-Heilung, „if you do not need the full healing immediately", häufig bei anhaltendem
  Einzelschaden – dafür ist H1 gebaut. xivanalysis misst Überheilung von GCD-HoTs gegen höchstens 35 %; H1 legt einen
  HoT nur dort, wo der DoT ihn füllt (Modell 0 %).
- *Universell?* Nur Weißmagier und Astrologe haben GCD-HoTs. Die oGCD-HoTs von Gelehrtem und Weisem kosten keinen
  Schaden, H1 lässt sie wie ohne H1; die Regel sitzt auf der Stufe „Heiler", die Mittel stehen je Job.

### Entscheidung über die Wege

Gewählt ist H1 mit Lernen hinter der Option „Heal over time against an enemy's damage over time“, ab Werk an; der Nutzen
ist am Modell belegt, im Spiel nicht gemessen. Verworfen sind B in seiner ersten Form, C, die Schätzung aus der
bisherigen Laufzeit, seine Schwelle über vier Spieler und der HoT ohne Schwelle; H2 ist nicht gebaut
(„Die Wege und was sie im Kampf ändern“). Messung, Lernen, Ob, Wer, Womit, Selbstnachsteuerung und Messmittel stehen in
„Aufbau von H1 mit Lernen“; welche laufenden HoTs die Heilschwellen lesen, steht in Konzept 07,
„Ein laufender HoT senkt die Heilschwellen“.

### Aufbau von H1 mit Lernen

Aufgebaut nach dem Loop in A432:

- *Womit:* Bei einem drohenden Verlust durch einen DoT ist das Mittel ein HoT, nicht eine Lilie: Der Verlust liegt in
  der Zukunft, eine direkte Heilung bei voller Gesundheit fiele ganz auf volle Gesundheit. Lilien bleiben bei der
  Regel ohne H1, für das, was jetzt fehlt.
- *Stärke in Lebenspunkten:* gelernt wird der Betrag je Tick, nicht der Anteil an der maximalen HP – der Anteil hängt an
  der maximalen HP des Trägers und ist auf ein anderes Mitglied nicht übertragbar; umgerechnet wird je Mitglied. Ein
  Tank nimmt weniger, sofern seine Minderung den Tick senkt (Tank Mastery: 20 % weniger Schaden, dazu höhere
  Verteidigung; ob prozentuale Minderung den Tick senkt, ist unbelegt); der Höchstwert eines Nicht-Tanks überschätzt ihn
  dann, auf der sicheren Seite. Ein Tick von 0 (ganz vom Schild geschluckt) lehrt nichts und ersetzt beim
  Messen nicht die gelernte Stärke. Gelernt wird der Höchstwert je Spielversion (Punkt *Spielversion*): Ein teilweise
  geschluckter Tick, die Minderung eines Tanks oder ein von der Mechanik verkürzter Status drückten ein Mittel unter
  das, was der DoT kann – und der gelernte Wert entscheidet gerade vor dem ersten Tick (seine Regel: Sicherheit vor
  Schaden). Ein Tick über der Stufe, auf die der Inhalt synchronisiert, lehrt nichts: Er fiele kleiner aus als im
  synchronisierten Lauf, in dem der Wert dann zu niedrig gelesen würde (A452, Konzept 13, „Ohne Stufensynchronisation").
- *Zuordnung:* verfolgt wird jede Instanz (Status und Quelle) – derselbe Status von zwei Gegnern sind zwei Instanzen in
  einem Tick; gelernt wird nur, wenn genau eine auf dem Mitglied liegt, sonst gilt die gemessene Summe. Kommt zwischen
  zwei Ticks eine hinzu, zählt ihre gelernte Stärke zum letzten Tick; ohne gelernte Stärke zählt sie ab ihrem ersten
  Tick. Endet eine im Fenster früher, fällt ihr Anteil ab dann weg – im gemessenen Tick nach dem Verhältnis der
  gelernten Stärken, weil die gelernten Werte Höchstwerte sind; fehlt einer, wird nichts abgezogen (sichere Seite).
- *Bodenflächen:* Ein DoT-Tick einer Bodenfläche kommt getrennt, mit ihrem Status; er zählt nicht, weil er so lange
  dauert, wie das Mitglied darin steht, nicht so lange wie ein Status.
- *Ende:* feste Restzeit aus dem Status; ohne festes Ende (Restzeit 0 im Client) die gelernte Lebensdauer dieses Status
  in diesem Gebiet; ohne sie kein HoT aus diesem Pfad. Gelernt wird sie, wenn der Status geht – vom ersten bis zum
  letzten Update, das ihn sah –, nicht aber, wenn er erst spät gesehen wurde (Mitglied neu, Aufzeichnung mitten im
  Kampf zurückgesetzt, eine Zeit ohne Ziele), sein Träger starb, das Gebiet wechselte oder der Kampf endete.
- *Laufzeit des HoT* aus seinem Wirktext zur Laufzeit (`DefensiveValues.DurationOf`), die Ticks im Fenster auf dem Takt
  des Mitglieds (`DotTicksBetween`) – keine feste Zahl.
- *Abdeckung:* was im letzten Tick an HoTs auf dem Mitglied ankam (der zusammengefasste Tick aller Heiler und die
  getrennt gemeldeten Bodeneffekte), solange alle laufenden HoTs noch laufen – endet der erste, gilt diese Größe nicht
  mehr; wer so gedeckt ist, braucht keinen. Ein HoT, der noch nicht getickt hat, hält das Mitglied bis zu seinem
  ersten Tick zurück, statt einen zweiten darauf zu legen.
- *Esuna:* Steht Esuna an (`AutoStatus.Dispel`) und ist das Mitglied ihr Ziel, lässt dieser Pfad es aus – nur wenn
  alle seine DoTs entfernbar sind und keiner davon auch auf einem anderen Mitglied liegt; den lässt die Reinigung des
  Heilers diesem Pfad (Konzept 07, „Reinigung oder Heilung", A565).
- *Von oben:* nur ein Mitglied, das jetzt über seiner Schwelle steht. Wer schon darunter ist, ist der Fall der
  Heilschwellen; dort ist nicht mehr der DoT die Ursache.
- *Schutzbedingungen der Einzelheilung:* dieselben Ausnahmen (Heilung wirkungslos, Halten für Living Dead) und die
  niedrigere Schwelle unter einer Unverwundbarkeit wie bei der Einzelheilung, aus einem gemeinsamen Helfer
  (`ObjectHelper.TryHealSingleThreshold`); der Hauptschalter der automatischen Heilung und die Heilsperre von M11S
  gelten ebenso. Die Rotationseinstellung „Use GCDs to heal" gilt für Einzel- und Gruppen-HoT dieses Pfads; aus, ließe
  sie den Pfad neben einem zweiten Heiler nur für ein Mitglied in der kritischen Klasse zu. Sie ist deshalb bei
  Weißmagier und Astrologe ab Werk an (seine Präzisierung, 28.10.2026: Schalter, die eine neue Regel sperren, stehen zum
  Testen ab Werk an; A433). Ein Wert, den er selbst gesetzt hat, bleibt: Gespeichert wird nur, was er in der Oberfläche
  ändert (`RotationConfigBase.Value`).
- *Angekündigte Treffer* rechnet dieser Pfad mit (A1407), wo sie gemessen sind und das Mitglied treffen: einen Zauber auf
  ihn (`TankbusterTable.PredictedShare`, `PredictedAimedShare`) und einen gelisteten Flächenzauber, der ihn erreicht und den
  niemand mehr verlassen kann (`DataCenter.CastCannotBeLeft`). Je Treffer zählt der Anteil unter der Minderung, die dann
  steht, abzüglich der Barriere, die dann noch steht; er fällt zwischen den Ticks, zwischen denen er landet.
  - *Im Kampf:* Ein Mitglied bei 100 % mit einem DoT von 4 % je Tick fällt in sechs Ticks auf 76 %, über die Einzelschwelle; ein
    angekündigter Raidwide von 30 % allein brächte es auf 70 %, nicht in Gefährdungsklasse 1. Beides zusammen drückt es
    darunter, und nach dem Treffer braucht es Heilung.
  - *Gerechnet* (DoT 4 oder 8 % je Tick, Treffer 20 oder 30 % nach 6 s, HoT 5 oder 9 % je Tick): Vor dem Treffer gelegt liegt der Tiefpunkt 12 bis
    24 Punkte höher als einen GCD nach dem Treffer gelegt, bei gleich vielen GCDs, einem.
  - *Verworfen: nichts ändern.* Der HoT kommt dann nach dem Treffer, kostet denselben GCD und lässt das Mitglied tiefer
    stehen, wenn der nächste Treffer kommt.
  - *Verworfen: Vorhersagen von BossModReborn mitrechnen.* Sie nennen keine Größe.
  - *Preis:* Bricht der Gegner ab oder fällt der Treffer kleiner aus als gemessen, kostet der HoT einen GCD, den die
    Heilung danach erspart hätte. Einen Tankbuster, den der Tankbuster-Plan erst nach dem HoT mindert, rechnet der Pfad zu
    groß. Eine Fläche, die das Mitglied verlassen kann, zählt nicht; bleibt es stehen, kommt der HoT danach. Der
    Sofortanteil von Aspected Benefic und der Gruppen-HoTs (je 250) fällt bei voller Gesundheit ins Leere; Regen hat keinen.
    Vom Ausschluss in „Heilung vor dem angekündigten Treffer“ trennt den Fall der laufende DoT: Seine Ticks landen schon vor
    dem Treffer, und die des HoT stehen gegen sie.
  - *Neben der Vorausheilung* („Heilung vor dem angekündigten Treffer“) heilt er nicht doppelt: Sie geht vor, wo der
    Treffer ein ungeschütztes Mitglied, dem Gesundheit fehlt, in Klasse 1 brächte.
- *Gruppe:* der Gruppen-HoT, wenn mehr als ein Bedürftiger in seinem Wirkbereich steht – ein Einzel-HoT deckt genau
  einen, der Gruppen-HoT spart also ab dem zweiten einen GCD; gezählt, nicht gesetzt.
- *Platz in der GCD-Folge:* nach Notheilung, Abwehr und Wiederbelebung, vor den Schadens-GCDs, nicht unter
  „Stop acting"; eigene Zielart (`TargetType.HotAgainstDot`, am Ende der Aufzählung, damit abgeleitete Rotationen ihre
  Werte behalten).
- *Stufe:* Entscheidung zentral für alle Heiler, Mittel je Job – Weißmagier Regen, Resega oder Medica II; Astrologe
  Aspected Benefic, Helios Conjunction oder Aspected Helios. Gelehrter und Weiser haben keinen GCD-HoT; ihre oGCD-HoTs
  kosten keinen Schaden und bleiben bei der Regel ohne H1.
- *Erkennung und Entscheidung getrennt:* `DotOnParty` sagt, wie tief der DoT jedes Mitglied im Fenster drückt; Schwelle,
  Ausnahmen, Esuna und Reichweite entscheidet die Rotation (`CustomRotation.TryHotAgainstDot`).
- *Selbstnachsteuerung:* Jeder Tick misst neu und hebt die Tabelle, wo er höher liegt; der gelernte Wert gilt nur, bis
  der erste Tick gemessen ist.
- *Spielversion* (A1043): Stärke und Lebensdauer sind Höchstwerte innerhalb einer Spielversion
  (`OtherConfiguration.GameVersion`: Version des Clients mit den Erweiterungen; Konzept 13, „Die Regeln“, Regel 1). Jede
  der beiden Größen – Stärke und Lebensdauer – hat zwei Schichten, je mit ihrer Version: die laufende und die der
  Version davor. Die erste Messung einer Größe in einer neuen Version – ein Tick für die Stärke, ein Ende für die
  Lebensdauer – schiebt ihre laufende Schicht, wenn sie Messungen hat, auf den Platz davor und beginnt eine neue;
  gelesen wird die laufende, solange sie leer ist die davor. Ist die Version nicht lesbar, geht die Messung als
  Höchstwert in die laufende Schicht. Eine Schicht ohne Versionskennung (gelernt von einer RSR-Fassung ohne Versionen)
  gilt als die älteste. Gelöscht wird nichts, was die Version davor weiß: Ihre Schicht bleibt stehen, bis eine weitere
  Version Messungen hat (zwei Schichten wie Konzept 13, „Die Regeln“, Regel 2). Beim Speichern mit der Datei
  zusammengeführt gilt je Größe als laufend die Schicht der neuesten Version und als davor die neueste ältere mit
  Messungen, Schichten derselben Version zum Höchstwert vereint; so kommt keine Messung von vor zwei Versionen auf den
  Platz davor zurück. Die Speicherfelder ohne Versionsangabe nehmen die laufenden Schichten auf: Eine ältere RSR-Fassung
  liest und schreibt sie ohne Versionen; die nächste neuere Fassung hält sie dann für die ältesten Schichten.
  - *Wirkung im Kampf:* Schwächte ein Patch einen DoT oder beendet ihn seine Mechanik seither früher, legt der Pfad vom
    ersten Tick oder Ende der neuen Version an nur noch HoTs, die der DoT füllt; ohne Versionen legte er bei jedem
    Auflegen in diesem Gebiet einen HoT vor dem ersten Tick, einen GCD statt Schaden, ohne Ende – gegen seine
    Anforderung an die gelernten Tabellen, „alte daten [nicht] dauerhaft unwidersprochen“ (28.10.2026; Konzept 13,
    „Die Regeln“, Regel 5).
  - *Preis:* In jeder neuen Version, auch nach einem Hotfix, kann die erste Messung unter dem liegen, was der DoT kann
    (teilweise geschluckt, gemindert, ein Tank). Bis ein höherer Tick die laufende Stärke hebt, legt der Pfad den HoT
    beim nächsten Auflegen erst nach dem ersten Tick, einen Servertick später. Ein frühes erstes Ende (etwa nach einer
    Reinigung) verkürzt die Lebensdauer eines Status ohne eigenes Ende, bis ein längeres sie hebt; bis dahin rechnet der
    Pfad mit einem kürzeren Fenster. Beides lässt den Fall den Heilschwellen, dem Verhalten ohne diesen Pfad; keiner
    liegt darunter. Umgekehrt bei einem Status, der mit der Mechanik endet: Löst die Gruppe sie schneller als im Lauf des
    Höchstwerts, legt der Pfad einen HoT, den diesmal niemand braucht – ein GCD je solchem Auflegen, in der sicheren
    Richtung; nichts senkt die gelernte Lebensdauer innerhalb der Version.
  - *Optionen:* (0) Nullvariante, Höchstwert über alle Versionen – kostet im geänderten Gebiet den GCD je Auflegen für
    immer; (1) die Schichten der Flächentabelle mit den Regeln 5 und 5b aus Konzept 13, „Die Regeln“ – senkt hier kaum
    je: Ein DoT-Tick streut nicht nur um den Schadenswurf, sondern mit Verteidigung des Trägers, Minderung und
    Teilschild, und die geforderte gleich große Streuung der neuen Version kommt selten zustande, der alte Wert bliebe;
    (2) die erste Messung der neuen Version beginnt die laufenden Werte (gewählt); (3) Abklingen des Höchstwerts mit der
    Zeit – Zeit sagt nichts über das Spiel und senkt ohne Beobachtung, auch einen unveränderten DoT; (4) nur die
    laufende Sitzung – verliert den Vorlauf vor dem ersten Tick in jeder Sitzung statt einmal je Version.
  - *Abwägung:* (2) trägt den Nutzen von (1) – keine veralteten Werte – ohne dessen Preis, dass sie bleiben; ihr eigener
    Preis ist einmal je Version ein Servertick Vorlauf, begrenzt auf das Verhalten ohne den Pfad. Regel 5 (Konzept 13,
    „Die Regeln“) schützt einsparende Leser, bei denen ein zu niedriger Wert eine Minderung auslässt; hier liest kein
    Leser einsparend.
  - *Prüfmittel:* `revision_harness/run.sh` spielt `DotReading` außerhalb des Spiels gegen ein Orakel, das nur die
    Messungen kennt (`Dot.cs`: Ticks und Enden in fortschreitenden und unlesbaren Versionen, Speichern mit der Datei,
    Laden, JSON), dazu den Fall „zweimal geschwächt, dann gespeichert“; der Selbsttest baut Defekte ein und muss sie
    finden. Nicht in der CI (kein .NET auf dem Prüfrechner), wie der übrige Prüfrahmen.
- *Messmittel:* eine Zeile in `DefenseTrace.log` je Entscheidung (Job statt Name, Tick, Herkunft, Restticks,
  vorausgesagter Tiefpunkt), die Größe der Tabelle in der Kopfzeile; `act_heal_need.py` auf seine Mitschnitte,
  verglichen mit denen vom 25. und 26.10.2026 („Was seine Mitschnitte zeigen“: GCD-HoTs ohne Bedarf gut 1 % der GCDs,
  Überheilung unter GCD-HoTs 38–45 % in Dungeons, 62–77 % sonst).
- *Option* „Heal over time against an enemy's damage over time", ab Werk an; die gelernte Tabelle in einer eigenen
  Datei, gespeichert wie die übrigen, ohne Knopf zum Löschen.

## Ein gegnerisches Wirken stoppen

**Seine Angaben, im Wortlaut:**
- Vorgabe (18.10.2026): „kann sleep der magiewirkenden klassen unterbrechen? falls dazu eine chance besteht, einbauen.
  bzw. als experimentelle option einbauen mit logging, ob damit gegner aoes gestoppt werden können, und welche".
- Präzisierung (23.10.2026): „schlaf sollte doch als meleependant für unterbrechungen genutzt werden, also auch auf
  unterbrechbare casts, solange das zeitfenster reicht."
- Präzisierung (23.10.2026): „ausserdem steht sleep nicht in konkurenz zu holy beim whm. wenn holy stunnen kann, ist
  das vorzuziehen. speziell bei gruppen."
- Vorgabe (23.10.2026): „und die speicherung des gewonnenen wissens ingame wird ingame nicht ausgewertet und persistent
  genutzt" – „nimm dir ein beispiel an der aoe schadenspotentialspeicherung" – „wichtig ist zu wissen, wo sleep nicht
  wirkt, damit es nicht immer wieder neu versucht wird".
- Vorgabe (27.10.2026): „sleep auf alle als unterbrechbare aktionen ausweiten, nicht nur auf aoes. wenn die zeit
  reicht und die aktion bekannt unterbrechbar ist, sleep versuchen, bei aoes weiter die unterbrechbarkeit testen und
  auswerten. gerade beim debuff des mimiks wäre sie sinnvoll, falls sie durchgeht."
- Hinweis (27.10.2026): „ich habe schlaf auf mimik selbst gecasted. wahrscheinlich zu spät oder slbst unterbrochen".
- Hinweis mit Vorschlag (30.11.2026):
  „mir ist da aufgefallen, dass nur aoes versucht werden mit schlaf zu unterbinden. es gibt aber auch andere negative
  effekte, die man vermeiden möchte, falls das möglich ist". Die Prämisse trifft nur teilweise zu („Andere schädliche
  Wirkungen"); die Lücke, die bleibt, schließt die vierte Bedingung der „Erkennung“: ein Wirken, dessen schädliche
  Wirkung RSR gesehen hat.

**Sachstand (A329, A334, A427, A612, A995):** Heiler und Magier stoppen das Wirken eines Gegners, der kein Boss ist,
wenn es eine Fläche auf die Gruppe ist, oder – solange der Gegner kämpft – ein Wirken, das das Spiel als unterbrechbar
führt (jedes, nicht nur, was ein Nahkämpfer mit Stolperfalle stoppt), ein Wirken auf ein einzelnes Ziel, das ein Schlaf
schon einmal abgebrochen hat, oder ein Wirken, von dem RSR gesehen hat, dass es einem Mitglied einen schädlichen Status
legt oder einen Gegner stärkt oder heilt; jeweils solange es lang genug läuft. Nahkämpfer stoppen mit Stolperfalle, was
davon ihre Unterbrechung nicht nimmt (A996): ein nicht unterbrechbares Wirken oder jedes bei ausgeschalteter
„Interrupt enemy casts“. Tanks stoppen mit Tiefschlag jedes Wirken eines
Nicht-Bosses, das jemanden bedroht und das Zwischenruf nicht nimmt. Zuerst mit dem eigenen Stopper des Jobs: beim
Weißmagier Sanctus bzw. Sanctga, der jeden nicht immunen Gegner im Umkreis betäubt; beim Blaumagier Spucksardine oder
eine Betäubung aus seinem Set („Der Blaumagier stoppt mit eigenen Zaubern“). Wo der nicht reicht, mit Schlummer
bzw. Schlaf. Was die Versuche zeigen, speichert RSR über die Sitzung hinaus und richtet jede weitere Entscheidung
danach. Option „Stop an enemy's cast with the job's stun or a sleep (experimental)", ab Werk an. Jeder Versuch steht in
`DefenseTrace.log`.

**Im Kampf:** Ein Angriff eines Gegners, der kein Boss ist, bricht ab, bevor er landet. Der Weißmagier wirkt dafür
Sanctga statt eines Schlafs, betäubt damit jeden Gegner im Umkreis und macht dabei Schaden; Heiler und Magier ohne
eigenen Stopper kostet der Schlaf einen GCD ohne Schaden, Nahkämpfer und Tank stoppen mit einer Fähigkeit ohne GCD.
Gegen Gegnerarten, die widerstanden haben, und Aktionen, die trotz rechtzeitigem Schlaf losgingen,
versucht RSR keinen Schlaf mehr, auch nicht nach einem Neustart; Sanctga betäubt sie weiter. Der eingeschläferte Gegner
wird nicht sein Ziel („Das Ziel des Schlafs“): Sein Auto-Angriff bleibt beim wachen Ziel und weckt den Schläfer nicht.

### Der Blaumagier stoppt mit eigenen Zaubern

Der Blaumagier ist Magier und trägt neben Schlaf eine echte Unterbrechung, die sofort wirkt, und bis zu fünf Betäubungen (A1356).
Jedes Wirken, das zu stoppen lohnt, stoppt RSR in dieser Reihenfolge:

1. *Spucksardine*, wo das Spiel das Wirken als unterbrechbar meldet: sofort, 25 y, ohne Abklingzeit. „Interrupt enemy casts“ aus sperrt sie.
2. *Schlechter Atem* (2 s, Kegel), ebenfalls nur auf unterbrechbares Wirken und nur, wenn er davor landet: „Additional Effect: Interrupts target“ (Wirktext
   11388). Er steht vor den Betäubungen, weil er auch betäubungsimmune Gegner stoppt und den Schaden der Getroffenen 15 s um 10 % senkt (A1513).
3. *Eine Betäubung aus dem Set*, wo sie landen kann: Der Gegner ist nach dem Blatt der Maskerade nicht immun, seine Betäubungen sind
   nicht verbraucht (`StunWatch.CanStillBeStunned`), und das Wirken läuft noch, wenn die Betäubung greift („Wann eine
   Kontrolle greift“). Zuerst die mit Schaden: Tatami-gaeshi, Perpetueller Strahl (3 s Wirkzeit, betäubt 1 s),
   Bombenwurf, dann Verwirrung;
   zuletzt Spitze Zunge, weil sie den Gegner heranzieht.
4. *Schlaf*, wie bei jedem Magier.

- *Im Kampf:* Im Masked Carnivale sind 17 der 27 unterbrechbaren Gegner gegen Betäubung immun. Mit Bombenwurf im Set begann RSR
  dort 2 s Wirkzeit gegen einen immunen Gegner, während Spucksardine das Wirken sofort beendet hätte; es geht durch (am Code gelesen). Außerhalb
  der Maskerade stoppt der Blaumagier jetzt auch nicht unterbrechbare Flächen mit einer Betäubung, die dabei Schaden macht,
  statt mit einem Schlaf ohne Schaden.
- *Beide Wege, eine Rechnung:* Die Unterbrechung der Rotation (`MyInterruptGCD`) und der Stopp dieses Konzepts
  (`StopEnemyCastByJob`) nehmen dieselbe Betäubungswahl (`StunStopsCast`).
- *„Don't use Stun actions on immune enemies“* (ab Werk aus) gilt weiter für Betäubungen als Schaden oder Kontrolle. Als Stopp gegen
  einen immunen Gegner bewirkt keine etwas; dort sperrt RSR sie immer.
- *Optionen:* (0) Nullvariante: Bombenwurf und Verwirrung vor Spucksardine, ohne Prüfung. (A) Nur die Reihenfolge drehen: Ohne Spucksardine
  im Set wirkte RSR weiter gegen Immune und gegen ein Wirken, das vor dem Einschlag endet. (B) Betäubungen als Stopp streichen: Ohne
  Spucksardine bliebe nur Schlaf, der keinen Schaden macht und Immune eigener Art hat. (C) Gebaut.
- *Abwägung im Kampf:* (C) stärkt: Der Zauber wird sicher und ohne Wirkzeit gestoppt. Schwäche: Spucksardine macht mit Potenz 10
  kaum Schaden, ein Bombenwurf 200; ein Wirken, das zu stoppen lohnt, wiegt mehr als ein GCD. Chance: Betäubte Gegner nehmen
  Blankes Messer mit 450 (Konzept 01, BLU). Bedrohung: Eine Betäubung nutzt den Widerstand ab, den ein späteres Wirken bräuchte; bei einem
  unterbrechbaren entfällt das jetzt.
- *Falsifikation:* (1) *Kein Defekt:* Ohne Bombenwurf und Verwirrung im Set war Spucksardine schon die erste; mit einem von beiden nicht.
  (2) *Option falsch, Spucksardine trifft einen gegen Stich Immunen nicht:* Bleibt die Meldung der Unterbrechung aus, sperrt RSR sie für
  diese Gegnerart (Konzept 22), und die Betäubung folgt. (3) *Ausgeliefert, und nichts ändert sich:* wenn weder Spucksardine noch eine
  Betäubung im Set steht; dann bleibt Schlaf.
- *Nicht genutzt:* Perpetueller Strahl ignoriert den Widerstand gegen Betäubung (Wirktext). Ob das auch eine Immunität umfasst, ist unbelegt;
  RSR behandelt sie wie jede andere.

### Was seine Protokolle zeigen

Seine Protokolle vom 19.–22.10.2026 (Weißmagier, A334):

- *Schlaf wirkt auf nicht unterbrechbares Wirken.* Alle Versuche bis auf einen galten Wirken, das das Spiel als nicht
  unterbrechbar führt. Drei endeten deutlich vor ihrer Zeit (0,8, 1,3 und 2,1 s früher), vier knapp (0,1 bis 0,3 s).
- *Der Zeitpunkt entscheidet.* Jedes deutlich abgebrochene Wirken endete 0,7 bis 1,2 s, nachdem der Schlaf gelandet
  war. Beide, die trotzdem losgingen, hatten beim Eintreffen 0,5 s Rest. Sechs liefen mit 0,6 bis 0,9 s Rest ohne
  Wirkung zu Ende – abgebrochen oder ins Leere gegangen, das Protokoll zeigt es nicht. Der
  Status greift 0,76 s nach dem Eintreffen („Wann eine Kontrolle greift“).
- *Widerstand:* 13 Gegnerarten, darunter nicht als Boss markierte Gegner von Allianzraids und Prüfungen.
- *Knappe Enden sind keine Abbrüche* (Protokolle vom 22.–25.10.2026, A364): Ein Wirken ging 0,5 s vor seiner Zeit los,
  also kann der Zauberbalken im Client von selbst so früh enden. Drei als Abbruch gezählte Wirken endeten 0,1 bis 0,3 s
  früher, 0,5 bis 1,2 s nach der Landung – so viel Rest hatten sie beim Eintreffen; sie liefen zu Ende. Gezählt wird
  ein Abbruch deshalb nur, wenn auf das frühe Ende keine Wirkung folgt („Protokoll").
- *Unterbrechbares Wirken:* ein Versuch, ohne Ausgang.
- *Was fehlte:* Ein Weißmagier schlief Gegner ein, die ein Sanctga mit betäubt hätte; das Gelernte begann jede Sitzung
  leer, sodass jede immune Art und jede nicht stoppbare Aktion wieder einen GCD kostete.

Sein Mitschnitt vom 26.10.2026 abends (Beschwörer in Pilgers Pfad, Ebenen 71–90, A427):

- *Der Mimik widersteht dem Schlaf.* Sein eigener Schlaf auf einen Mimik (Arten 18895, 18896) kam als „Status voll
  widerstanden" zurück (Effektart 55). 23 Minuten später begann er einen zweiten Schlaf auf einen Mimik und brach ihn
  ab. Lernte die Regel nur aus den Schlafen, die sie selbst wählt, bliebe ein solcher Widerstand ungespeichert; sie
  lernt deshalb aus jedem eigenen Schlaf (A427, „Gespeichertes Wissen“).
- *Sein Debuff ist für einen Schlaf zu kurz.* Boshaftigkeit (#44852) wirkt 2,7 s auf einen Spieler und legt
  Verwünschung (#1087) für 600 s. Der Schlaf brauchte dort 2,36 s Wirkzeit, dazu die Laufzeit bis zur Wirkung und den
  gelernten Rest beim Eintreffen (am 27.10.2026: 0,47 s) – rund 3,0 s. Sein Schlaf landete 1,3 s nach dem Ende.
- `DefenseTrace.log` blieb in beiden Sitzungen dieses Abends nach der Kopfzeile leer (Build `e08c209a0`, A418);
  welche Wirken die Regel erwog, zeigt das Protokoll deshalb nicht.


### Wann eine Kontrolle greift

Ein Wirken bricht in dem Augenblick ab, in dem der Status auf dem Gegner steht, nicht schon beim Treffer (A1686). Zwischen beidem
liegt je Aktion eine feste Zeit; sie gehört zur Aktion, nicht zur Verbindung. Gemessen an 29 Mitschnitten vom Dezember 2026, bestätigt an den Werten von XIV in the
Shell (Werkzeugquelle: Sanctga 2,13 s, Tiefschlag 0,62 s, Stolperfalle 0,625 s):

| Aktion | vom Treffer bis zum Status |
|---|---|
| Sanctus, Sanctga | 2,13 s beim ersten getroffenen Gegner, je weiterem 0,134 s mehr (beim sechsten 2,81 s) |
| Schlaf | 1,16 s beim ersten, 1,29 s beim zweiten |
| Schlummer | 0,76 s |
| Tiefschlag, Stolperfalle | 0,62 s |
| Zwischenruf, Haarscharfer Schuss | kein Status, auf den zu warten wäre; 108 von 119 getroffenen Wirken gingen nicht los, den Augenblick des Abbruchs zeigt der Mitschnitt nicht |

- *Nachlauf:* Ein gegnerisches Wirken geht 0,3 s nach dem Ende seines Balkens los (36.705 Wirken, 99,5 % genau 0,3 s, der Rest 0,4 s) und
  bricht bis dahin noch ab.
- *Bedarf beim Treffer:* Verzögerung minus Nachlauf. Sanctus braucht 1,83 s Restzeit, Schlummer 0,46 s, Tiefschlag und Stolperfalle 0,32 s.
- *Gegenprobe:* alle Treffer, die dem Wirkenden den Status legten (227 Wirken mit genau einem Treffer). Mit genug Rest brachen 154 von 158 ab,
  mit zu wenig 10 von 69.
- *Unterbrechbar oder nicht:* Jeder Schlaf, der während eines Wirkens griff, brach es im selben Augenblick ab; die Spur führt das belegte davon (Megaschlag,
  #45209) als nicht unterbrechbar. Der Status sperrt Aktionen, die Kennzeichnung „unterbrechbar“ gilt nur den Unterbrechern. Ein unterbrechbares Wirken bricht ein
  Schlaf deshalb ebenso ab [Schätzung: aus der Sperre gefolgert, an einem als unterbrechbar geführten Wirken nicht gesehen].

*Was gilt:* Jede Kontrolle, die ein Wirken stoppen soll, rechnet bis zum Status (`SleepInterruptWatch.ControlTakesHoldIn`): Rest des GCD, Wirkzeit, gemessener
Weg bis zum Treffer, Verzögerung der Aktion, minus Nachlauf. Bei Sanctus zählt der letzte der Gegner im Umkreis, weil RSR nicht weiß, an welcher Stelle der Wirkende
getroffen wird. Die Verzögerung einer Betäubung misst RSR in der Sitzung (`StunWatch.LandingDelay`); bis zur ersten
Messung und für die Schlafe gelten die Werte der Tabelle. Für eine Aktion ohne beides (die
Betäubungen des Blaumagiers) gilt der gelernte nötige Rest der Schlafe.

*Im Kampf:* Ein einzelner Gegner beginnt eine Fläche mit 3,3 s Balken. Sanctga braucht 1,5 s Wirkzeit und trifft bei 1,8 s Rest: gerade zu spät, die Fläche landet, und statt
Blendga (350) gingen 150 Potenz hinaus. RSR lässt sie jetzt; Schlummer braucht 2,5 s und 0,46 s Rest, reicht also und
stoppt sie. Ab 3,4 s Balken stoppt Sanctga und geht vor. In den Spuren vom Dezember fielen 14 der 21
Sanctus-Stopps zu spät, darunter Donnerkeil (Treffer 1,69 s vor dem Ende) und Kiesschauer (1,56 s): Beide Flächen gingen los.

- *Optionen:* (0) Nullvariante: der aus Schlafen gelernte Rest (0,47 s) für jede Kontrolle; er stimmt für Schlummer und ist für Sanctus um 1,4 s zu kurz. (1) Den Rest je Aktion aus
  Fehlschlägen lernen: kostet je Aktion Fehlschläge für eine Größe, die feststeht. (2) Messung der Sitzung mit den Tabellenwerten als Anfang (gebaut). (3) Bei Sanctus den ersten Getroffenen
  annehmen: Der Wirkende ist es bei sechs Gegnern einmal von sechs, sonst landet die Fläche.
- *Abwägung (SWOT):* Stärke: Kein GCD geht mehr für einen Stopp, der nicht mehr greift; wo nur Schlummer reicht, geht
  Schlummer. Schwäche: Bei fünf weiteren Gegnern verlangt die Regel 0,67 s mehr, als der
  Wirkende womöglich braucht. Dort geht Sanctus aber ohnehin als Flächenschaden (ab drei Gegnern) und stoppt dann mit. Chance: Dasselbe Maß trägt Tiefschlag, Stolperfalle und das Verlängern
  eines Schlafs. Bedrohung: Ein Patch ändert eine Animation; die Messung der Sitzung ersetzt dann den Wert bei der ersten Betäubung, beim Schlaf hebt der gelernte Rest ihn an.
- *Falsifikation:* (1) *Kein Defekt, Sanctus stoppt schon beim Treffer:* Dann bräche auch ein Wirken mit 1 s Rest ab; unter 1,83 s Rest traf Sanctus 65 Wirkende, die
  danach betäubt waren, und 10 brachen ab, 0 bis 0,7 s nach dem Treffer – da griff die Betäubung eines früheren Wurfs.
  (2) *Option falsch, der Weißmagier verliert Stopps:* Verloren gehen nur Versuche, die an der Grenze scheitern. (3)
  *Ausgeliefert, und nichts ändert
  sich:* Die Zeile „stop a cast -> Sanctga …, needs … s“ nennt den neuen Bedarf, mindestens 1,8 s mehr als Wirkzeit und GCD-Rest.

### Mechanik

Belege abgerufen 18.10.2026 (xivapi v2, Blätter `Action` und `Status`, englisch und deutsch).

| | Schlaf (Sleep, #25880) | Schlummer (Repose, #16560) |
|---|---|---|
| Rolle, Stufe | Magier, 10 | Heiler, 8 |
| Wirkzeit, Wiederholzeit | 2,5 s, GCD | 2,5 s, GCD |
| Reichweite, Wirkbereich | 30 y; das Ziel und Gegner bis 5 y um es | 30 y; nur das Ziel |
| Wirktext | „Puts target and all nearby enemies to sleep. Duration: 30s" | „Afflicts target with Sleep. Duration: 30s" |

- *Status Schlaf (#3):* „Overwhelming drowsiness is preventing the execution of actions"; sperrt Aktionen und
  Bewegung (`LockActions`, `LockMovement`) wie Betäubung (#2). Immun macht „Sleep Resistance" (#1354, „Immune to sleep
  effects").
- *Unterbrechung:* Kein Wirktext und kein Job-Guide sagt, dass Schlaf ein Wirken abbricht. Gemeinschaftsquellen sagen
  es: Final Fantasy Wiki (fandom), „Sleep can potentially be used to interrupt casting if the target is vulnerable to
  the status … interrupting non-boss mobs during dungeons"; Spielerbeiträge (Steam und Square-Enix-Forum, 2022) nennen
  es für aufladende Flächenangriffe, auch unter laufendem Schaden. Schluss: Dieselbe Sperre bricht als Betäubung das
  Wirken eines nicht immunen Gegners ab, darauf baut die Tiefschlag-Regel des Baums. Status: Gemeinschaftsquelle und
  Schluss, nicht offiziell; deshalb experimentell und gemessen.
- *Aufwachen:* Schaden weckt den Gegner (Gemeinschaftsquelle, fandom). Ob die Unterbrechung dennoch gilt, misst die
  Regel.
- *Feindseligkeit durch Schlaf:* unbelegt; die gefundene Quelle stammt aus Version 1.0.

- *Sanctus und Sanctga* (Wirktexte, `ActionId.resx`): „Deals unaspected damage … to all nearby enemies. Additional
  Effect: Stun Duration: 4s", Potenz 140 bzw. 150, Umkreis 8 y um den Weißmagier, Wirkzeit 1,5 s (Schlummer 2,5 s). Eine
  Betäubung bricht das Wirken eines nicht immunen Gegners ab (Grundlage der Tiefschlag-Regel). Jede weitere
  Betäubung halbiert sich, bis der Gegner vorübergehend immun ist (`StunWatch`, A272).
- *Abnutzung:* Wiederholter Schlaf auf denselben Gegner hält kürzer, bis er eine Weile widersteht, getrennt von der
  Betäubung gezählt. Gemeinschaftsquellen (Square-Enix-Forum, Threads 104440 vom 10.10.2013 und 290466 vom
  22.04.2016): 30 s, 15 s, etwa 8 s, danach widerstanden; das Ende der Immunität nennen sie mit 30 bis 60 s, uneinig.
  Keine offizielle Quelle und kein Status zeigt es; deshalb lernt die Regel die Anzahl, statt sie einzutragen. Fandom
  („Sleep (Final Fantasy XIV)"): Oberhalb Stufe 50 sind Gegner in Inhalten über die Inhaltssuche „typically immune".
- *Ziehen:* Schlaf trifft bis 5 y um das Ziel, Sanctga 8 y um den Weißmagier – auch Gegner, die noch nicht kämpfen.
  „Don't pull new enemies with AoE" (ab Werk aus) verbietet das für jede Flächenaktion, in den Tiefen Gewölben deren
  eigene Option (`DataCenter.GuardsAgainstPull`; Konzept 23,
  „Tiefe Gewölbe: Gegnerkontrolle – kein unnötiger Pull, Zusatzgegner schlafen“); die Regel hält sich daran.

### Mitwirkende Regeln (derselbe GCD, dasselbe Ziel)

| Regel | Berührung | Wie sie zusammenwirken |
|---|---|---|
| Sanctus-Einsatz des Weißmagiers (ab drei Gegnern, `AoeCount`) | derselbe Zauber | Der Stopp wirkt Sanctga auch gegen einen einzelnen Gegner; die Anzahl gilt dort nicht, weil der Abbruch der Grund ist, nicht der Schaden. |
| Sanctus-Streckung (A50, A272) | dieselbe Betäubung | Ein wirkender Gegner ist nicht betäubt; liegt die Betäubung des letzten Sanctga schon auf ihm, ist sein Wirken ohnehin gestoppt. Kein Konflikt. |
| Sanctus-Zurückhaltung für die Barriere des Dunkelritters und bei verlangsamter Gruppe | hält Sanctus zurück | Der Stopp geht vor: Ein laufender Angriff ist sicher, die Gründe der Zurückhaltung sind spätere oder Ressourcen-Gründe (seine Spielweise). |
| Heilung, Notfall | der GCD des Heilers | Steht ein Mitglied in der kritischen Klasse, gehört der GCD der Heilung. |
| Fällige Heilung ohne Notfall | derselbe GCD | Betäubung und erwiesener Schlaf gehen vor, ein ungeprüfter Schlaf wartet auf die eigene Heilung („Entscheidung“, A1666, A1672). |
| Wiederbelebung, Swiftcast | der GCD, Spontanzauber | Swiftcast wird nie für den Stopp verbraucht (seine Vorgabe). |
| Wiederbelebung ohne Swiftcast | derselbe GCD | Der Stopp geht vor: Er verhindert einen Treffer jetzt; die Wiederbelebung verschiebt sich um einen GCD, ihr Ergebnis nicht. |
| Unterbrechung und Betäubung anderer Spieler | dasselbe Wirken | Annahme über fremde Spieler, kein Grund zu warten; bei unterbrechbarem Wirken sagt die Protokollzeile, dass ein anderer es gewesen sein kann. |
| BossModReborn | dasselbe Wirken | Nennt sein Modul das Wirken zu betäuben, gilt es als stoppenswert, auch bei einem Boss („Erkennung“, A1702). Seine eigene Automatik drückt nur, wenn sie läuft; dann hält RSR nicht dagegen, denn ein gestopptes Wirken ist weg. |

### Erkennung

`SleepInterruptWatch`, ohne Option und ohne Schwelle:
- ein Gegner der Feindesliste, kein Boss (Rang 2 und 6 im Blatt BNpcBase), dessen Wirken
  - eine Fläche ist, die dich oder zwei lebende Mitglieder erreicht (`DataCenter.AreaCastReachesParty`) – hier testet
    jeder Schlaf weiter, ob er sie stoppt;
  - **oder**, solange der Gegner kämpft (`ObjectHelper.IsEngaged`: im Kampf, mit Ziel oder mit einem Wirken auf
    jemanden; wie für die Unterbrechung der Nahkämpfer, Konzept 03, „Unterbrechen, Betäuben, Provozieren: welcher
    Gegner", A612 – ein untätiger Gegner zielt auf niemanden, und der Stopp zöge ihn nur), eines, das das Spiel als
    unterbrechbar führt (`IsCastInterruptible`), jedes, wie bei der Unterbrechung (Konzept 03, „Unterbrechen,
    Betäuben, Provozieren: welcher Gegner“), aber ohne deren Einstellung „Interrupt enemy casts" (seine Vorgabe vom 27.10.2026, „auf alle als unterbrechbare
    aktionen"). Die Wirkzeit prüft die Entscheidung, die Form ändert nichts daran, dass ein Abbruch hilft;
  - **oder**, ebenso nur von einem kämpfenden Gegner, ein Wirken auf ein einzelnes Ziel ist, das ein Schlaf schon
    einmal abgebrochen hat (`SleepOutcomes`,
    mindestens ein Abbruch): bekannt unterbrechbar, etwa ein Debuff auf ein Mitglied. Eine Fläche zählt dagegen nur,
    wenn sie die Gruppe erreicht – sonst kostet der Abbruch einen GCD für nichts;
  - **oder**, ebenso nur von einem kämpfenden Gegner, ein Wirken, das bei einer früheren Landung einem Mitglied einen
    schädlichen Status legte (dann nur auf ein einzelnes Ziel, aus demselben Grund) oder einen Gegner stärkte oder
    heilte (in jeder Form) – gelernt in `HarmfulEnemyCasts` („Andere schädliche Wirkungen");
  - **oder**, ebenso nur von einem kämpfenden Gegner, ein Wirken, das BossModReborns Modul zu betäuben nennt (`ShouldBeStunned` in `Hints.GetTargets`,
    ab 7.5.8.40; A1702): bekannt, bevor es zum ersten Mal landet. In dieser Fassung sind das unter anderem Mortal Ray (Teratotaur, Qarn: legt Doom), Tail
    Screw (Karlabos, schwere Sastasha), Dreadwash (Leviathan, Extrem) und Winds of Winter (Albus Griffin, Lapis Manalis);
- für den Schlaf: ohne Sleep Resistance, nicht von einer gespeicherten widerstehenden Art, in diesem Kampf seltener
  eingeschläfert, als seine Art vor einem Widerstand vertrug, und nicht gerade von einem Schlaf
  getroffen (sein Status zeigt sich erst später; am 21.10.2026 gingen zwei Schlafe auf dasselbe Wirken). Gezählt wird
  jeder Schlaf auf den Gegner, wer ihn auch wirkte; und seine Aktion ist nicht als vom Schlaf nicht stoppbar
  gespeichert („Gespeichertes Wissen“). Eine Art ohne eigenen Eintrag nimmt die niedrigste Grenze, die eine andere Art
  gezeigt hat, soweit sie über dem liegt, was sie selbst schon vertrug: Die Abnutzung gehört dem Spiel, nicht der Art. Hat
  noch keine Art widerstanden, sperrt nichts; der erste Widerstand kostet einen GCD und lehrt die Grenze. Für die Betäubung gilt diese Sperre nicht: Eine Betäubung bricht auch ein Wirken ab, das unter
  Schlaf weiterläuft (`IsCastWorthStopping` ohne, `IsCastToStop` mit der Sperre).

### Entscheidung

`CustomRotation.StopEnemyCast`, für Heiler und Magier zusammen, im GCD-Pfad nach Notfall und Unterbrechung, vor
Reinigung, Herausforderung, Wiederbelebung und Heilung. Unter mehreren das Wirken, das zuerst endet:

1. *Der eigene Stopper des Jobs* (`CustomRotation.StopEnemyCastByJob`; Stufe „Job", weil unter Heilern und Magiern nur
   Weißmagier und Blaumagier eine Betäubung haben). Blaumagier: „Der Blaumagier stoppt mit eigenen Zaubern“. Weißmagier: Sanctga, wenn der Gegner im Umkreis steht, sich noch betäuben lässt
   (`StunWatch.TakesStun`) und die Zeit reicht.
2. *Sonst der Schlaf*, wenn die Zeit reicht. Vor eine fällige Heilung geht er nur, wo der Abbruch erwiesen ist: Ein
   Schlaf hat diese Aktion schon einmal gestoppt (`SleepInterruptWatch.IsProvenStoppable`, A1666).
   Dass das Spiel ein Wirken als unterbrechbar führt, belegt das nicht: Es sagt nichts über die Immunität der Art gegen Schlaf. Jedes andere Wirken testet er auf einem GCD, den keine Heilung braucht.
   Braucht heißt beim Heiler: Eine Heilung ist fällig, oder jemand steht in der kritischen Klasse. Bei jedem anderen
   Job: Seine Rotation wirkte in diesem GCD tatsächlich eine Heilung (`OwnHealGcdGoes`, A1672) – Vercure, Physick, eine
   Phantomheilung.
   Schwarzmagier und Piktomant haben keine; ein Verletzter hält ihren Versuch nicht auf, denn ihr GCD heilte ihn nicht, und die gestoppte Fläche schützt ihn.

**Warum die Betäubung vor der Heilung bleibt und der ungeprüfte Schlaf nicht (A1666).** Ausgang aller Stoppversuche des Weißmagiers in den Spuren vom 06. bis 22.12.2026, an den Mitschnitten bestimmt:

| Stopper | gewählt für | traf den Wirkenden vor dem Ende | davon gestoppt | ging trotzdem los |
|---|---|---|---|---|
| Sanctus, Sanctga | 21 Wirken | 12 | 8 | 3 (eines unklar: der Gegner fiel) |
| Schlummer | 13 Wirken | 5 | 1 | 3 (ein weiteres stoppte erst die Betäubung danach) |

Vier der fünf Arten, die Schlummer traf, waren immun; drei davon standen aus einer älteren Spielversion gesperrt und
bekamen ihren einen neuen Versuch. Über alle Sitzungen (gelernte Tabellen, Stand 25.12.2026) stehen 31 widerstehende
Arten
13 Aktionen gegenüber, die ein Schlaf gestoppt hat, zusammen 17-mal. Der Schlaf gegen eine unbekannte Art misslingt also
öfter, als er gelingt; gegen eine Aktion, die er schon gestoppt hat, gelangen vier weitere Schlafe bei höchstens einem
Fehlschlag.
- *Im Kampf:* Ein Mitglied steht bei 45 %, niemand in der kritischen Klasse, ein neuer Gegner beginnt eine Fläche von 4
  s. Die Heilung geht zuerst; reicht die Zeit danach noch, testet der nächste GCD den Schlaf. Hat ein Schlaf diese
  Fläche
  schon gestoppt, geht er zuerst, und die Heilung folgt einen GCD später auf ein Mitglied, das nichts abbekam.
- *Verlassbare Fläche:* Sie zählt weiter wie ein sicherer Treffer. Ein erwiesener Stopp kostet höchstens den Schaden
  eines GCD und erspart allen das Ausweichen; ein unerwiesener nimmt keiner Heilung mehr den GCD.
- *Gegenthese – so lernt die Regel seltener, was ein Schlaf stoppt:* Nur während einer fälligen Heilung. Seine Vorgabe, bei Flächen weiter zu testen, bleibt erfüllt, weil jeder freie GCD testet.

Die drei Wirken, die trotz Sanctus losgingen, traf er zu spät („Wann eine Kontrolle greift“); solche Stopps wählt die Regel nicht mehr.

„Die Zeit reicht" heißt für beide: Vom Wirken ist mehr übrig als die eigene Wirkzeit (null unter Dualcast oder
Triplecast), der laufende GCD, die gemessene Zeit vom Ende des eigenen Wirkens bis zum Treffer (vor der ersten Messung
die Laufzeit einer Anfrage) und der Bedarf beim Treffer aus „Wann eine Kontrolle greift“; beim Schlaf mindestens der gelernte Rest. Nicht unter Swiftcast. Nicht unter Dualcast, wenn es
jetzt in eine Wiederbelebung geht („Dualcast und ein Toter“). Beim Heiler nicht, solange ein
Mitglied in der kritischen Klasse steht. Nicht, wenn die Flächenaktion einen Gegner träfe, der noch nicht kämpft,
solange die Zugsperre gilt („Mechanik“, Punkt „Ziehen“).

**Dualcast und ein Toter (A1605):** Läuft beim Rotmagier Dualcast und ginge es jetzt in Verraise (Konzept 11, „Zustand von
Spontaneität“), wartet der Schlaf, und die Wiederbelebung geht zuerst; dasselbe gilt für den Schlaf eines weiteren Angreifers
in den Tiefen Gewölben. *Ausnahme:* Das Wirken brächte nach der gelernten Tabelle ein lebendes Mitglied unter die Linie der
kritischen Klasse (`DataCenter.CastLeavesMemberNearDeath`); dann geht der Schlaf vor, denn ein zweiter Toter kostet mehr als
zwei GCDs Verzug beim ersten.
- *Im Kampf:* Ein Schadensausteiler liegt, Dualcast läuft, ein Begleiter des Bosses beginnt eine Fläche von 5 s, gemessen mit
  25 %. Mit dem Schlaf zuerst stünde der Tote zwei GCDs später auf (Schlaf, dann ein Zauber mit Wirkzeit für neues Dualcast).
  Mit Verraise zuerst bleiben 2,5 s vom Wirken; der Schlaf mit Wirkzeit kommt zu spät, und die Gruppe nimmt 25 %, die der
  Heiler ausgleicht. Wirkt der Gegner länger, geht der Schlaf im GCD danach.
- *Optionen:* den Stopp immer vorziehen (ein kleiner Treffer weniger gegen fünf Sekunden ohne Mitglied); die Wiederbelebung
  immer vorziehen (verworfen: ein gemessener Treffer, der tötet, legt den zweiten dazu); nach der Gefahr trennen (gebaut).
- *Schwäche:* Ein nicht gemessenes Wirken gilt nicht als Gefahr; ein erstes tödliches Wirken eines Nicht-Bosses trifft dann.
  Der Tote ist gewiss, der tödliche Treffer eines Begleiters selten; nach der ersten Landung entscheidet der Wert.
- *Falsifikation:* Kein Defekt, weil Verraise ohnehin vorginge? Der Stopp steht im GCD-Pfad vor jeder Wiederbelebung.
  Falsch, weil Verraise dann doch nicht kommt? Gefragt wird die Rotation selbst: Hält sie im Burst die Wiederbelebung
  zurück, bleibt der Stopp frei. Nichts ändert sich? Nur, wenn kein Rotmagier lebt oder niemand liegt.

**Nahkämpfer und Tank (A996):** Stolperfalle (Abklingzeit 40 s, Nahkampfreichweite) im Fähigkeitenpfad gleich nach der
Unterbrechung und vor jedem Angriff (`CustomRotation.Ability`, `StopEnemyCastByStun`), unter derselben Option. An
derselben Stelle steht der Tiefschlag des Tanks; unter den letzten Fähigkeiten, nach den Angriffen, kämen beide nur in
einem Webfenster, das kein Angriff nimmt. Ziel ist das Wirken eines Nicht-Bosses, das stoppenswert ist
(`IsCastWorthStopping`, „Erkennung") und das die Unterbrechung nicht nimmt (`ObjectHelper.CanInterrupt`): Es ist nicht
unterbrechbar, oder „Interrupt enemy casts" ist aus. Dazu: Der Gegner lässt sich noch betäuben (`StunWatch.CanStillBeStunned`), vom
Wirken ist mehr übrig, als die Betäubung bis zum Greifen braucht („Wann eine Kontrolle greift“), der Gegner steht in
Reichweite der Stolperfalle (unter mehreren das Wirken, das zuerst endet, unter denen, die sie erreicht, damit ein
ferner Wirker den nahen nicht verdeckt, A1001), und es ist Zeit zum Weben (`EnoughWeaveTime`, die Torbedingung, mit der
Schnitter und Viper Stolperfalle auch in der Unterbrechung wirken); nie unter Mudra. Jedes unterbrechbare Wirken nimmt
die Unterbrechung der Nahkämpfer selbst mit Stolperfalle. Auf jedem Weg geht Stolperfalle nur auf einen Gegner, den
eine Betäubung noch trifft (`ModifyLegSweepPvE`, A1667), auf einen Boss nur nach „Ausgeschlossen“, *Ausnahme*: Einen anderen stoppt sie nicht, und
ihre 40 s fehlten dem nächsten Gegner.

Der Tank betäubt mit Tiefschlag (`ModifyLowBlowPvE`) jedes Wirken eines Nicht-Bosses oder eines Bosses nach „Ausgeschlossen“, *Ausnahme*, das jemanden bedroht
(`ObjectHelper.CastThreatensParty`: er kämpft, oder seine Fläche erreicht die Gruppe) und das
Zwischenruf nicht nimmt: Es ist nicht unterbrechbar, „Interrupt enemy casts“ ist aus, oder Zwischenruf
klingt ab, ist auf dieser Stufe noch nicht gelernt oder abgewählt – sonst stoppte ein unterbrechbares Wirken niemand (`InterjectTakes`, A1859). Die Stoppenswert-Prüfung der
Nahkämpfer verlangt er im Stand nicht: Tiefschlag hat 25 s Abklingzeit und keinen anderen Nutzen (nur die Betäubung, 5 s, keine
Potenz); der Stopp eines bedrohlichen Wirkens ist sein Zweck. Preis: Ein Wirken, das in den 25 s danach beginnt, findet
ihn abklingend.

*Im Lauf* betäubt er nur ein stoppenswertes Wirken (A1788). Die Betäubung hält den Gegner 5 s am Ort: Sammelt der Tank ein Rudel, kommt er
Sekunden nach den anderen an, und die Flächenangriffe treffen einen weniger. Einen gewöhnlichen Zauber auf den Tank wiegt das nicht auf; eine Fläche auf die
Gruppe, einen schädlichen Status oder eine Stärkung des Gegners schon. Bewegung allein hindert die Fähigkeit nicht, und gerade vor einer Fläche läuft der Tank: Er
verlässt sie, die anderen nicht immer. In 43 Mitschnitten fiel Tiefschlag auf ein Wirken 210-mal, davon 29-mal mit über 3 Yalm/s Bewegung in den drei Sekunden davor oder danach. *Verworfen:* in Bewegung nie
(die Fläche landet, obwohl der Stopp bereit ist); in Bewegung wie im Stand (jeder Zauber eines Rudels zerreißt das Sammeln).

Wie Stolperfalle geht Tiefschlag nur auf einen Gegner, den eine Betäubung noch trifft, und nur, solange vom Wirken mehr
übrig ist als die Laufzeit des Drucks und der Bedarf der Betäubung („Wann eine Kontrolle greift“, A1667, A1686).

*Shield Bash des Paladins* (100 Potenz, Betäubung 6 s, kostet einen GCD) ist der letzte Stopp für ein unterbrechbares Wirken: Zwischenruf und Tiefschlag klingen ab, sind
noch nicht gelernt oder abgewählt. Er trifft dieselben Gegner wie Tiefschlag – keinen Boss, keinen, der für Betäubungen schon immun ist, keinen, dessen Wirken vorher fertig wird (A1838). Auf einem
solchen Gegner kostete er einen GCD der Kombo, ohne etwas zu stoppen. Auf ein nicht unterbrechbares Wirken geht er nicht: Das nimmt Tiefschlag, und für ein
gewöhnliches Wirken ist der GCD zu teuer.

Grund für beide: Die Art des Wirkens ändert nichts daran, dass ein Abbruch hilft. Ohne diese Regel wirkt ein Nicht-Boss
eine nicht unterbrechbare Fläche auf die Gruppe, der Weißmagier stoppt sie mit Sanctga, der Mönch mit bereiter
Stolperfalle nicht. Preis: 40 s Abklingzeit der Stolperfalle für ein Wirken,
das sonst landete, die einem späteren fehlen; ein Spieler, der „Interrupt enemy casts" ausschaltet, bekommt den Stopp
über die Betäubung trotzdem, wie beim Heiler und Magier. Die Schalter dafür sind „Stop an enemy's cast with the job's
stun or a sleep (experimental)" beim Nahkämpfer und das Abschalten des Tiefschlags beim Tank.

### Das Ziel des Schlafs

Ein Schlaf macht seinen Gegner nicht zum Ziel des Spielers (A992, A1008). RSR visiert sonst vor jedem Druck das Ziel der
nächsten Aktion an (`SwitchTargetForAction`); für einen Schlaf (`SleepInterruptWatch.IsSleepAction`) lässt es das Ziel,
wo es ist: Der Schlaf geht mit seiner eigenen Ziel-Id ans Spiel, Auto-Angriff und nächste Aktion bleiben beim wachen
Ziel. Das gilt für jeden Schlaf, den RSR wirkt, den Stopp dieses Abschnitts wie den Schlaf der Zusatzgegner in den
Tiefen Gewölben (Konzept 23, „Tiefe Gewölbe: Gegnerkontrolle – kein unnötiger Pull, Zusatzgegner schlafen“).

*Grund am Mitschnitt:* Am 30.11.2026 (Pilgers Pfad, Build c0f197cfa, Weißmagier) landeten 4 Schlummer; zwei weckte sein
eigener Auto-Angriff 0,27 s nach der Landung (20:43:58 Geläuterte Zwietracht, 20:44:07 Wallfahrt-Amemet), weil der
Schläfer durch das Anvisieren sein Ziel geworden war. Keiner der vier hielt länger als 1,7 s; 10 begonnene Schlummer
kosteten 10 GCDs ohne Wirkung. Der Auto-Angriff geht auf das Ziel des Spielers, nicht auf das der nächsten Aktion; der
Schutz der Wahl gegen das Anvisieren (`_ruleAim`, A992) schützt den Schläfer nicht gegen den Auto-Angriff.

*Preis:* Das Ziel des Spielers zeigt nicht, wen RSR gerade einschläfert; die Spur nennt es („sleep chosen for …“). Der
Schutz aus A992 bleibt: Visiert er den Gewählten von Hand an, zählt der dafür nicht als bekämpft.

### Gespeichertes Wissen

Nach dem Vorbild der gelernten Flächentabelle (`HostileCastingAreaPotential`): gelernte Tabellen in
`OtherConfiguration.Files`, beim Start geladen, bei jedem Ausgang gespeichert, beim Speichern mit der Datei
zusammengeführt (Zählungen und Zeiten nur höher, die Anzahl bis zur Abnutzung nur niedriger), nie geschrieben, wenn das
Laden nicht fertig wurde, unlesbar als `.corrupt` beiseitegelegt. Einen Knopf zum Verwerfen gibt es nicht; verworfen
wird, indem die Datei gelöscht wird. Der Ladezustand steht in der Kopfzeile des Protokolls.

| Tabelle | Schlüssel | Inhalt | Wofür |
|---|---|---|---|
| `SleepResistantKinds.json` | Gegnerart (BaseId) | wie oft sie einen ersten Schlaf als Status oder Aktion abwehrte | Die Art wird nicht mehr eingeschläfert. |
| `SleepDiminishing.json` | Gegnerart (BaseId) | die wenigsten Schlafe in einem Kampf, nach denen sie widerstand (beim Zusammenführen die kleinere Zahl) | Ein Gegner wird in einem Kampf höchstens so oft eingeschläfert. |
| `SleepOutcomes.json` | Aktion des Gegners | Abbrüche und die längste Zeit von der Landung bis zum Abbruch; Fehlschläge und der größte Rest, mit dem der Schlaf trotzdem zu spät kam | Die Regel liest daraus bei jeder Entscheidung die Haltezeit, den nötigen Rest und die nicht stoppbaren Aktionen. |
| `HarmfulEnemyCasts.json` | Aktion des Gegners | Bit 1: legte einem Mitglied einen schädlichen Status; Bit 2: stärkte oder heilte einen Gegner; Bit 4: gelernt nach A1001, nur aus sichtbaren Status (beim Zusammenführen vereinigt). Ein Eintrag ohne Bit 4 stammt aus der Zeit, in der auch unsichtbare Status zählten: Er fällt beim Laden weg, kommt beim Speichern nicht aus der Datei zurück und wird bei der nächsten Landung neu gelernt | Das Wirken gilt als stoppenswert („Erkennung"), solange die Sichtungen es nicht widerlegen (`HarmfulCastSightings.json`, Konzept 13, „Stufe 7"): Erreicht die Aktion in einer neuen Spielversion mindestens zweimal jeden Ort, an dem sich ihr gelerntes Merkmal zeigt (für einen schädlichen Status ein Mitglied mit Schaden, für Stärken oder Heilen eines Gegners irgendein Ziel), ohne es zu zeigen, nie mit, und öfter ohne als früher mit, gilt sie nicht mehr als stoppenswert; eine Landung mit hebt das auf. Sonst kehrte ein Stopp, der gelingt, bei jedem Cast wieder – `SleepOutcomes` sperrt nur, was ein Schlaf nicht stoppt. |
| `SleepLocks.json` (Konzept 13, „Stufe 4") | je Sperre: Art, Grenze, Aktion | Spielversion und Ergebnis der letzten entscheidenden Beobachtung, Spielversion des Versuchs; überschrieben, nicht zusammengeführt, mit Sicherung | Die Sperren aus `SleepResistantKinds`, `SleepDiminishing` und `SleepOutcomes` halten nur in der Version, die sie sah; eine übernommene bekommt einen Versuch, wenn kein Heilzauber fällig ist und niemand in Gefährdungsklasse 1 steht. Ein gelandeter Schlaf widerlegt Art und Grenze. |

Ausgewertet wird bei jeder Entscheidung:
- *Haltezeit:* die längste Zeit von der Landung bis zum Abbruch über alle Aktionen.
- *Nicht stoppbar:* eine Aktion ohne Abbruch, die losging, obwohl der Schlaf mindestens die Haltezeit vor ihrem Ende lag.
- *Nötiger Rest:* der größte Rest eines Fehlschlags, der unter der Haltezeit lag, plus ein Bild. Ein solcher Schlaf kam
  zu spät; die Aktion bleibt erlaubt. Vor dem ersten Abbruch gibt es keine Haltezeit: Dann zählt jeder Fehlschlag zum
  nötigen Rest, und erst ein Abbruch sortiert die Fehlschläge mit großem Rest zu den nicht stoppbaren Aktionen.

Ein Widerstand wird gespeichert, wenn das Spiel den Status oder die ganze Aktion als widerstanden meldet – seine
Vorgabe: Wo Schlaf nicht wirkt, soll er nicht immer wieder versucht werden. Das gilt für jeden eigenen Schlaf und jedes
seiner Ziele, ob die Regel ihn wählte oder er ihn selbst drückte (A427). Lag in diesem Kampf schon ein Schlaf auf
dem Gegner, ist es die Abnutzung (sein Hinweis vom 23.10.2026), nicht die Immunität der Art: Gespeichert wird dann
die Anzahl, und der Gegner ruht für diesen Kampf. „Unverwundbar" (etwa in einer Übergangsphase) sperrt die Art nur
für die Sitzung, weil es keine Immunität gegen Schlaf beweist. Die Laufzeit vom
Wirken zur Wirkung hängt an der Verbindung und wird in jeder Sitzung neu gemessen.

### Protokoll

| Ausgang | Zeile in `DefenseTrace.log` |
|---|---|
| Stopper des Jobs gewählt | „stop a cast -> Sanctga …"; beim Nahkämpfer „stop a cast -> Stolperfalle …" |
| Schlaf gewählt | „sleep to stop a cast -> …" (Gegner, Art, Aktion, Restzeit, Unterbrechbarkeit, benötigte Zeit) |
| gewählt, aber nicht gewirkt | „sleep not cast on …", mit dem ersten Grund, aus dem die Regel den Schlaf nach der Wahl nicht mehr wählte, und dem letzten, wenn er abweicht: in Bewegung oder sonst nicht wirkbar, ein Mitglied in der kritischen Klasse, zu wenig Zeit (Rest gegen Bedarf), der Stopper des Jobs, Swiftcast, das Wirken beendet; ohne Grund kam ein GCD davor im Pfad. Der erste entscheidet: Er fiel, als der GCD anders ging; „das Wirken beendet" folgt jedem verfallenen Schlaf und überschreibt ihn nicht (A738). Endet der Kampf nach der Wahl, heißt der Grund „the fight ended“, weil die Regel danach nicht mehr gefragt wird (A969). |
| widerstanden | „sleep resisted by …: immune, its kind is stored" bzw. „… after N sleep(s) in this fight: worn down" |
| unverwundbar | „sleep did not reach …" (nur für die Sitzung) |
| Wirken bricht ab: der Zauberbalken endet früher als Laufzeit einer Anfrage und ein Bild, und binnen eines GCD folgt keine Wirkung | „sleep stopped …" mit der Zeit seit der Landung |
| Zauberbalken endet früh, die Wirkung folgt | „sleep did not stop …", mit dem frühen Ende des Balkens |
| zu spät | „sleep did not stop …; too late" mit dem neuen nötigen Rest |
| nicht stoppbar | „sleep did not stop …; … not tried on it again" |
| nach dem Ende gelandet, Gegner gefallen, zugleich betäubt | „sleep landed on … after … had ended - gone off, interrupted by someone else or the enemy fell“ bzw. „sleep on …: it fell before … could resolve - no answer“ |
| Wirken als schädlich gelernt | „learned: … lays a harmful status on a member" bzw. „… strengthens or heals an enemy … - its casts are worth stopping from now on“; bei einem schädlichen Status aus einer Fläche „… - an area cast: stopped only where it reaches the party, as any area attack" (A1012) |

### Andere schädliche Wirkungen

**Anforderung (sein Hinweis vom 30.11.2026):** Nicht nur Flächen, auch andere schädliche Wirkungen eines Wirkens soll
der Stopp verhindern, wo das möglich ist. Kriterium: Ein Wirken eines kämpfenden Gegners, das kein Boss ist und das
einem Mitglied einen schädlichen Status legt oder einen Gegner stärkt oder heilt, wird gestoppt, sobald RSR diese
Wirkung einmal gesehen hat und die Zeit reicht. Messweg: die Zeile „learned: …" und danach „sleep to stop a cast" bzw.
„stop a cast -> Sanctga" mit dieser Aktion.

**Grundlagen (A995).**
- *Seine Prämisse:* Nur zum Teil richtig. Gestoppt wurde schon jedes unterbrechbare Wirken eines kämpfenden Gegners und
  jedes Einzelziel-Wirken, das ein Schlaf einmal abbrach. In seinem Lauf durch Pilgers Pfad am 29.11.2026 wählte die
  Regel beide Debuff-Wirken von Nicht-Bossen, die dort vorkamen: Heißes Herz (#43322, Pyretisch, laut Blatt ein Kreis
  von 10 y um das Ziel, also eine Fläche) dreimal, Boshaftigkeit des Mimik (#44852, Verwünschung, im Spiel
  unterbrechbar) dreimal; mit welchem Stopper, halten Spur und Archiv nicht fest – nach der Zeitrechnung („Grenzen und
  Lagen“, „Kurzes Wirken“) ein Schlaf nur unter Dualcast oder Triplecast. Ungestoppt bleibt ein nicht unterbrechbares Wirken auf ein einzelnes Ziel und eines, das
  Gegner stärkt: Es wird nie versucht, also lernt `SleepOutcomes` nie, dass ein Schlaf es abbricht.
- *Umfang seiner Daten:* alle 30 verschiedenen ACT-Mitschnitte (Uploads bis 29.11.2026). Gegnerische
  Wirken auf einen Spieler, deren Landung ihm binnen 1 s einen Status von diesem Gegner legte: 25 Aktionen. Davon
  Einzelziel-Wirken (`CastType` 1, `EffectRange` 0): Boshaftigkeit (39 Wirken, 7 gelandet), Stachelschweif (#50276,
  Gift, Ginryu und Hakkinryu in Shinryus Domäne, 17 Wirken), Kaustischer Auswurf (#48489, Crucible), Ketten des
  Schicksals, Höchststrafe (Verhängnis; die Henkersmänner) und Konzentrierte Dosis (Erinnerung eines Feldchirurgen) im
  Meso-Terminal, Manusya-Bio (Rug, Turm von Zot), Stellarer Knall (Eald'narche, Allianzraid), Verdauungssaft und
  Ätzsprüher (Spinnen in der Weinenden Stadt, je ein Wirken). Welche Wirker das Spiel als Boss führt, zeigt der
  Mitschnitt nicht; die Regel liest es zur Laufzeit. Gegner, die Gegner stärken, fanden sich
  außerhalb des Crucible und der Chocobo-Begleiter fast nur bei Bossen (Aufladen in Ridorana, Eisige Träume) und in der
  offenen Welt (Beinarbeit: Hast, Barbarenzorn). Bewertung: Die Lücke ist klein, aber in jedem Inhalt möglich, und ein
  solcher Status hält über den Treffer hinaus (Pyretisch, Verwünschung 600 s, Verhängnis), was keine Heilung beseitigt.
- *Spieldaten:* Das Blatt `Action` nennt für gegnerische Aktionen keinen Status, den sie dem Ziel legen
  (`StatusGainSelf` ist bei Boshaftigkeit 0, ebenso bei Schlummer, der den Schlaf legt; xivapi v2, 30.11.2026). Die
  Wirkung zeigt erst die Landung: Der Effekt-Handler sieht jeden Satz eines Gegners (`ActionFromEnemy`), mit dem Status
  je Ziel (`ApplyStatusEffectTarget`, Kategorie im Blatt `Status`: 1 nützlich, 2 schädlich), dem Status auf dem Wirker
  selbst (`ApplyStatusEffectSource`) und der Heilung (`Heal`). Gezählt wird nur ein Status, den das Spiel zeigt (mit
  Symbol): Die Mechanik führt unsichtbare Status ohne Symbol, auch mit Kategorie 1 – in Pilgers Pfad legte der
  Dornenschweif eines Gegners #3913 (Kategorie 1, kein Symbol, xivapi 03.12.2026) auf einen Gegner, was ihn sonst als
  „stärkt einen Gegner“ gelernt und jedes weitere Wirken gestoppt hätte (A1001).
- *Rollen:* Für den Tank ändert sich nichts: Sein Tiefschlag nimmt schon jedes bedrohliche Wirken, das Zwischenruf nicht
  nimmt („Entscheidung“, Nahkämpfer und Tank). Der Nahkämpfer stoppt mit Stolperfalle über die Unterbrechung
  unterbrechbares Wirken (`ObjectHelper.CanInterrupt`) und dazu, was stoppenswert ist und die
  Unterbrechung nicht nimmt („Entscheidung", Nahkämpfer und Tank, A996); ohne das bliebe ihm dieselbe Lücke, breiter
  (auch Flächen). Preis: Die 40 s Abklingzeit fehlen einem unterbrechbaren Wirken, das in dieser Zeit beginnt;
  Stolperfalle ist sein einziger Stopper. Der Schaden, der sicher landet, wiegt schwerer als einer, der vielleicht kommt
  (seine Spielweise), wie beim Tiefschlag des Tanks. Fernkämpfer haben keinen Stopper außer Haarscharfer Schuss (nur
  unterbrechbar): Stufe leer.

**Optionen.**
- (0) Nullvariante: belassen. Jedes solche Wirken landet, in jedem Kampf.
- (1) Jedes unbekannte Einzelziel-Wirken einmal versuchen und den Ausgang lernen. Kostet einen GCD je unbekannter
  Aktion, meist für einen bloßen Treffer auf den Tank – in einem Tiefen Gewölbe mit Dutzenden Gegnerarten viele.
- (2) Aus der Landung lernen, ob das Wirken schadet, und es danach stoppen. Kostet die erste Landung je Aktion.
- (3) Wie (2), dazu Einzelziel-Schaden über einer gelernten Schwelle. Schaden beantworten Heilung und Schutz zu
  geringerem Preis als ein GCD je Wirken; eine Schwelle wäre ein fester Wert ohne Grund im Kampf.
- (4) Eine feste Liste schädlicher Aktionen. Veraltet mit jedem Patch, deckt nur, was jemand eingetragen hat.
- Rückbau: der Commit und die gelernte Datei `HarmfulEnemyCasts.json`.

**Abwägung (SWOT).** (2) gewählt.
- Stärken: Gestoppt wird nur, was nachweislich schadet; der Versuch fällt beim zweiten Wirken derselben Aktion, in
  jedem Inhalt und über Sitzungen. Die vorhandenen Sperren gelten weiter: Ein Schlaf, der das Wirken nicht abbricht,
  sperrt die Aktion für den Schlaf (`IsUnstoppable`), Sanctga betäubt weiter.
- Schwächen: Die erste Landung je Aktion trifft. Ein schädlicher Status von kurzer Dauer kostet einen GCD ohne Schaden
  für wenig. Dass der Status sicher landet, wenn niemand stoppt, sagt nicht, dass er sicher schadet: Seine Spielweise
  wiegt die Wahrscheinlichkeit des Schadens, und diese Regel misst nur, dass ein Status der Kategorie „schädlich“ landete
  Gemessen ist, was solche Wirken legen (27 Mitschnitte, Aktionsblatt, 23.12.2026): 51 Landungen eines Wirkens auf ein
  einzelnes Mitglied von Gegnern, die das Blatt BNpcBase nicht als Boss führt, legten einen schädlichen Status, aus acht
  Aktionen: Gift 23-mal, Fessel 15-mal, Gemach siebenmal, Kummer dreimal, Verwünschung, Paralyse und Erhöhte
  Verwundbarkeit mit Gewicht je einmal. Nur Kummer hebt allein den erlittenen Schaden. Er kommt vom Gremlin nach 0,7 s
  Wirkzeit, zu kurz für jeden Schlaf und für einen Stopp nach einem laufenden GCD. Die übrigen 48 schaden über den
  Treffer hinaus. Eine Prüfung auf solche Status sparte in keinem der 51 Fälle einen GCD und ist deshalb nicht gebaut.
  Preis: Legt ein Gegner anderswo mit jedem Wirken nur eine folgenlose Verwundbarkeit, kostet jedes einen GCD.
- Chancen: Tiefe Gewölbe und Dungeons mit wiederkehrenden Gegnerarten; Gegner, die sich gegenseitig heilen.
- Bedrohungen: Ein Gegner, dessen Wirken nur nebenbei einen schädlichen Status legt (etwa Verwundbarkeit nach einem
  Treffer), wird ebenso gestoppt; das kostet den GCD, schützt aber vor dem Status. Begleiter (Chocobo) und die Bestien
  des Crucible sind keine Gegner und lehren nichts. Bosse stoppt die Regel ohnehin nicht.
- (1) verliert, weil es den GCD auch dort kostet, wo nichts zu verhindern ist; (3) aus dem genannten Grund; (4) altert.

**Falsifikation.**
- *Kein Defekt:* teilweise zutreffend – seine Debuff-Fälle im Pilgers Pfad waren gedeckt. Widerlegt für das nicht
  unterbrechbare Einzelziel-Wirken und das stärkende Wirken: Ohne die gelernte Wirkung würden beide nie versucht
  (`IsCastWorthStopping`, A995).
- *Option falsch:* Ein Status, den das Spiel als schädlich führt, ist für den Spieler schädlich; ein nützlicher auf
  einem Gegner nützt dem Gegner. Gegenprobe an den Fällen: Pyretisch und Verwünschung tragen beide Kategorie 2,
  schädlich (xivapi, 30.11.2026). Ein Mitglied, das sich selbst einen schädlichen Status legt, ist kein Gegner und lehrt
  nichts.
- *Ausgeliefert, nichts ändert sich – warum?* Weil das Wirken zu kurz ist (Boshaftigkeit für einen Schlaf,
  „Was seine Protokolle zeigen“), der Gegner widersteht, ein Boss wirkt oder die Aktion in seinen Inhalten nicht
  vorkommt. Tragende Annahme: Die Landung eines Einzelziel-Wirkens kommt mit dem Status im selben Satz. Lauf: die Zeile
  „learned: …" nach dem ersten solchen Wirken; Vorhersage im Archiv (A995).

### Die Wege zum Stopp und ihre Bilanz

- (0) Nullvariante: nichts. Jedes Wirken eines Nicht-Bosses landet, das kein Nahkämpfer oder Tank stoppt.
- (1) Nur ein Protokoll ohne Regel: beantwortet nichts, weil im Kampf niemand einen Schlaf gegen ein Wirken drückt.
- (2) Die Regel hinter einer experimentellen Option, mit Selbstnachsteuerung, gespeichertem Wissen und Protokoll –
  gewählt, nach seiner Vorgabe vom 18.10.2026 („als experimentelle option einbauen mit logging").
- (3) Dieselbe Regel ohne Option: Wer den GCD lieber für Schaden nimmt, könnte sie nicht abschalten; seine Vorgabe
  verlangt die Option.
- (4) Beim Weißmagier Sanctga vor dem Schlaf (seine Präzisierung vom 23.10.2026) – gewählt, als Stufe „Job“ in (2).
- Rückbau: der Commit und die gelernten Dateien („Gespeichertes Wissen“).

**Abwägung (SWOT) von (2) mit (4):**
- Stärken: Ein Angriff eines Nicht-Bosses bricht ab, bevor er landet; Sanctga betäubt dabei jeden Gegner im Umkreis und
  macht Schaden. Was die Versuche zeigen, gilt über die Sitzung hinaus.
- Schwächen: Ein Schlaf kostet einen GCD ohne Schaden (350 Potenz gegenüber Blendga; Falsifikation in
  „Grenzen und Lagen“), beim Rotmagier und Schwarzmagier den Sofortzauber; ein geweckter Gegner, der erneut wirkt,
  kostet erneut einen GCD.
- Chancen: Dungeons, Tiefe Gewölbe und offene Welt mit wiederkehrenden Gegnerarten, die wirken.
- Bedrohungen: Arten, die widerstehen (13 in seinen Protokollen vom 19.–22.10.2026, „Was seine Protokolle zeigen“); sie
  kosten je einen Versuch, dann sperrt das gespeicherte Wissen sie. Wirken, die zu kurz sind, versucht die Regel nicht.
- Bilanz: Der verhinderte Treffer wiegt nach seiner Spielweise schwerer als ein GCD Schaden; (2) mit (4) überwiegt.

### Warum so

- Seine Spielweise: Sicherheit der Gruppe vor Schaden, gewichtet mit der Wahrscheinlichkeit. Ein laufendes Wirken
  landet, wenn niemand es abbricht.
- Sanctga vor dem Schlaf (seine Präzisierung): Er betäubt jeden Gegner im Umkreis, macht Schaden und kostet weniger MP;
  der Schlaf kostet einen GCD ohne Schaden und wird vom nächsten Treffer geweckt.
- Universell zuerst: Die Regel gilt für jede Rolle mit einem Schlaf; der Stopper des Jobs ist ein Einhängepunkt, den
  unter Heilern und Magiern nur Weißmagier und Blaumagier füllen.
- Ein Fehlschlag mit wenig Rest beweist den falschen Zeitpunkt, nicht eine nicht stoppbare Aktion.
- Ob ein Wirken losging, zeigt seine Wirkung im Effekt-Handler, nicht das Ende des Zauberbalkens: Der Balken endet im
  Client unterschiedlich früh, die Wirkung kommt nur, wenn das Wirken ausgeführt wurde.
- Voreinstellung an: Eine neue Regel steht als Option ab Werk an, damit sie im Spiel getestet wird; ausgeschaltet gilt
  das Verhalten ohne sie (seine Regel, 29.09.2026).

### Ausgeschlossen

- Swiftcast für den Stopp (seine Vorgabe).
- Bosse: Betäubung wirkt auf sie fast nie (consolegameswiki, „Stun“, über die API wörtlich gelesen 18.12.2026:
  „Some bosses up until The Sunken Temple of Qarn can be stunned“), Schlaf auf Gegner in Inhalten der Inhaltssuche
  oberhalb Stufe 50 ebenso wenig („Mechanik“, Punkt „Abnutzung“). Ein Versuch kostete den GCD ohne Wirkung; der Rang im
  Blatt BNpcBase erkennt einen Boss ohne Versuch. *Ausnahme (A1702):* ein Boss, dessen Wirken BossModReborns Modul zu betäuben nennt
  (`StunWatch.TakesStun`). Das Modul zu Karlabos sagt dazu „Cast is vulnerable to stun, but not interrupt“. Widersteht er trotzdem, gilt er ab dem
  ersten Versuch als immun wie jeder Gegner, und RSR lässt ihn in diesem Kampf. Schlaf bleibt für Bosse ausgeschlossen, weil die Meldung nur Betäubung nennt.

### Grenzen und Lagen

- *Kurzes Wirken:* Bei bereitem GCD braucht Sanctus 3,3 s Restzeit und Schlummer 3,0 s, dazu die Laufzeit; ein kurzes Wirken lässt
  keinen Platz – Boshaftigkeit des Mimiks etwa nie für einen Schlaf („Was seine Protokolle zeigen“). Rotmagier mit
  Dualcast und Schwarzmagier mit Triplecast schlafen sofort und verbrauchen den Sofortzauber.
- *Betäubung erschöpft:* Nach drei Betäubungen ist ein Gegner für rund 60 s immun (`StunWatch`); so lange bleibt der
  Schlaf.
- *Lange Kämpfe:* Die Abnutzung endet nach einer Weile wieder; die Regel sperrt den Gegner trotzdem bis zum Kampfende,
  weil ihre Dauer für den Schlaf unbelegt ist. *Gemessen* (27 Mitschnitte): Schlaf landete auf 16 Gegnern, auf einem davon
  dreimal (30, 15 und 7 s), auf keinem öfter. Einen Widerstand nach Abnutzung hatte bis 16.12.2026 keine Art gelehrt. Die Sperre traf
  also noch nie. An der Betäubung, die getrennt zählt, endet die Abnutzung nach 60 s. Ein Gegner müsste nach diesem Maß
  alle Schlafe bekommen haben und danach noch mindestens 60 s leben, ohne Boss zu sein. *Preis:* In diesem Fall fehlen die Schlafe, die er wieder vertrüge. Eine Frist für neue Versuche ist
  deshalb nicht gebaut; ihr erster Irrtum kostete denselben GCD, den sie sparen soll.
- *Wiederholtes Wirken:* Wirkt der geweckte Gegner erneut, kostet jeder Abbruch wieder einen GCD.
- *Gewählt, aber nicht gewirkt:* Die Wahl gilt nur für den Augenblick; bewegt er sich danach oder fällt ein Mitglied in
  die kritische Klasse, geht der GCD anders – beides gewollt. Ein oGCD schließt das Fenster nicht: Fähigkeiten ruhen vor einem bereiten GCD, sobald die gemessene
  Aktionssperre nicht mehr davor passt (`ActionHelper.AbilityStillFits`). Ausgenommen sind die Notfallheilung eines kritischen Mitglieds und die
  Minderung in der letzten Lücke vor einem angesagten Treffer; dann fällt der Schlaf eine Aktionssperre später. Siebenmal an den
  Abenden des 28. und 29.10.2026 ging ein gewählter Schlaf nicht hinaus (A453, A457); in einem Fall webte RSR 0,9 s nach
  der Wahl eine Fähigkeit, obwohl der GCD nach höchstens 0,3 s bereit war – der Schlaf war da schon nicht mehr der
  gewählte GCD. Am 11.11.2026 (A738) war es Bewegung: Schlummer gewählt bei 6,7 s Rest und 5,7 s Bedarf; als der GCD
  1,4 s später frei wurde, lief er (8 y in 3 s laut ACT-Positionen), und das sofort wirkende Windra ging.
- *Vierer-Instanz:* die Hauptlage. *Allianzraid:* gezählt wird die eigene Gruppe.
- *Stufensynchron:* Schlaf ab Stufe 10, Schlummer ab 8, Sanctus ab 45, Sanctga ab 82 (`EnoughLevel`).
- *Zwei Rechner:* `SleepResistantKinds`, `SleepDiminishing`, `SleepOutcomes` und `HarmfulEnemyCasts` werden beim
  Speichern mit der Datei zusammengeführt („Gespeichertes Wissen“); gleichzeitig laufende Spiele verlieren dort keine
  Messung. `SleepLocks.json` wird überschrieben: Der Speicher ist eine einfache Datei mit Sicherung (`LocalFile`), jedes
  Speichern schreibt den ganzen Stand im Speicher, ohne die Datei zu lesen. Von zwei gleichzeitig laufenden Spielen gilt
  dort der Stand dessen, das zuletzt speichert; eine Sperre, die nur das andere lernte, fehlt danach.

**Falsifikation.**
- *Kein Defekt:* widerlegt – ein Schlaf, wo Sanctga betäubt hätte, kostet einen GCD und den Schaden; ohne Speicher
  begänne jede Sitzung leer.
- *Option falsch:*
  - Sanctga gegen einen einzelnen Gegner kostet gegenüber Blendga 200 Potenz (350 gegen 150); der Schlaf kostet den
    ganzen GCD, also 350.
  - Eine verbrauchte Betäubung fehlt der Streckung später; ein laufender Angriff wiegt schwerer (seine Spielweise).
  - Eine falsch gespeicherte nicht stoppbare Aktion bliebe für den Schlaf gesperrt; Sanctga versucht sie weiter. Sie
    wird nur gespeichert, wenn der Schlaf mindestens die gemessene Haltezeit vor dem Ende lag und kein Abbruch der
    Aktion bekannt ist.
- *Ausgeliefert, nichts ändert sich:* Steht ein Wirkender außerhalb von 8 y, bleibt es beim Schlaf; ohne Fehlschlag
  bleibt der nötige Rest null. Beides zeigt das Protokoll.

**Prüfgrad:** Laufzeitbeobachtung an seinen Protokollen: Schlaf und Sanctga gewählt und gewirkt, Abbrüche, Widerstände
und knappe Enden gemessen (19.–25.10.2026, „Was seine Protokolle zeigen“); gewählte Schlafe, die nicht hinausgingen (28.
und 29.10., 11.11.2026, „Grenzen und Lagen“); die Wahl beider Debuff-Wirken in Pilgers Pfad (29.11.2026,
„Andere schädliche Wirkungen“); zwei gelernte schädliche Wirken beim Weißmagier, ohne dass die Aktion danach wiederkam
und gestoppt wurde (05.12.2026, A1011); der Zeitpunkt, zu dem jede Kontrolle greift (29 Mitschnitte, „Wann eine Kontrolle greift“); die
Stolperfalle des Nahkämpfers, dreimal gewählt gegen Zusatzgegner in Shinryus Domäne, ohne Wirkung, weil diese die
Betäubung nicht annahmen. Nicht beobachtet: ein Stopp nach einer gelernten schädlichen Wirkung. In den 29
Mitschnitten gab es keine Gelegenheit: Der Mimik widersteht dem Schlaf, das Wirken der Gremlins dauert 0,7 s, die
übrigen Wirker waren Bosse oder standen dem Beastmaster im Crucible gegenüber. Dazu statisch, Prüfskripte, Compile. Die
Regel lernt selbst,
das Protokoll zeigt es.

## Die Vorausschau: Gesundheit beim Eintreffen der Heilung

### Der Grenzwert gilt für den gesamten Schadenseingang

**Der Schadenseingang soll einschließlich eingerechneter Schadensreduktion und Mitigation zu jedem Zeitpunkt bestimmte
Grenzwerte nicht überschreiten** (seine Angabe, „Antwort“). Es geht um die Kontrolle des eingehenden Schadens, nicht um
eine einzelne Drosselung: Verlangsamung und Betäubung des Weißmagiers („Die Aussetzregeln des Sanctus (Weißmagier)“)
dienen ihr ebenso wie Reflexion, The Blackest Night und die übrigen Minderungen des Tanks.

**Was der Baum davon misst**, vollständig, weil die Frage größer ist als die Sanctus-Regel, an der sie auffiel:

| Was zu messen wäre | Stand im Baum |
|---|---|
| Drosselung **auf der Gegnerseite** — Slow, Reflexion, Feint, Stumpfsinn, Dismantle | `HostileOutputPercent`, je Satz aus dem Wirktext belegt |
| Minderung **auf der eigenen Seite**, gruppenweit — Sacred Soil, Temperance, Troubadour | `GetCurrentMitigationPercent`, aber für einen **einzelnen bevorstehenden Treffer** gebaut, mit der Schadensart aus dem laufenden Wirken, nicht für den Dauerstrom |
| Minderung **des Tanks persönlich** — Rampart, Bollwerk, Sentinel, Schattenwand, Vengeance | **nicht als Satz gemessen.** `StatusHelper.RampartStatus` führt die Ids und dient als Doppelbelegungssperre (`StatusProvide`) und als Ja/Nein-Prüfung „gedeckt“ (`HasMajorMitigation`, `KeepsPartyHelpForRaidwide`) — nie zur Messung |
| Die Sätze dieser Minderungen | **liegen vor**, aus den Wirktexten erzeugt (`DefensiveValues.g.cs`); die Ratenrechnung braucht sie nicht, weil der beobachtete Verlauf netto ist („Was ein beobachteter Verlauf leistet“) |

**Der Anspruch ist aus Laufzeitbeobachtung erfüllt, ohne einen gesetzten Grenzwert – außer im Auftakt eines Pulls ohne
Ankündigung und bei der Frage, welches Mittel die Ursache trifft (Punkte „Blind für den ersten Treffer“ und
„Keine Zuordnung“ in diesem Abschnitt).** Das ist der Weg mit dem kleinsten Eingriff und der größten Deckung, weil die
Maschinerie dafür bereits im Baum stand; sie war nur nicht auf die Gruppe angewandt.

`DataCenter.RecordedHP` ist eine Zeitreihe von Gesundheitsanteilen der Gruppe **je Objekt-Id**: einmal je Sekunde ein
Eintrag, 240 tief, also vier Minuten Historie. `ObjectHelper.GetTTK` liest daraus für ein Mitglied den Abfall seit dem
letzten Mal, da es mindestens so hoch stand, bis zum gleitenden Mittelwert der letzten fünf Proben und schätzt die Zeit
bis auf null. `TargetUpdater.UpdateTimeToKill` füllt die Reihe für die Gruppe (A91). Gegner führt seit Upstream
3c6ce9ee2 `TimeToKillTracker`: eine Ausgleichsgerade über die letzten 30 s, die bei jedem Anstieg der Gesundheit neu
beginnt. Für ein Mitglied, das geheilt wird, hielte sie nichts, und mit ihr fielen Vorausschau und Selbstkorrektur aus;
die Gruppe bleibt deshalb in der eigenen Reihe (A341). Der Bezugspunkt des Abfalls rückt zu jeder späteren Probe vor,
die mindestens so hoch steht (A356): Bliebe er bei der ersten beschädigten Probe der vier Minuten, läge nach einem
harten ersten Treffer eines Pulls jede spätere Gesundheit darüber – die Vorausschau sähe für dieses Mitglied bis zu vier
Minuten nichts. Volle Gesundheit zählt dabei wie jede andere, und der Mittelwert nimmt nur Proben ab dem Bezugspunkt
(A1543). Fielen die vollen Proben heraus, bliebe der Bezugspunkt bei einem alten Stand knapp unter voll: Wer 60 s voll
steht und dann in 3 s auf 60 % fällt, läse sich als einer, der seit über einer Minute langsam sinkt, und die Heilung
begänne zu spät.
*Der Stand des Heilmodells* (A1671). Diese Tabelle und die der Konstanten, der begrenzten Probe, der Gründe und des Vorlaufs
rechnen dieselbe Regel: die festen Schwellen mit der Fläche statt der Einzelheilung (Konzept 07, A1481), die Vorausschau nur mit
Grund und mit eigener Linie je Heilart, 6000 Kämpfe je Lage, gerechnet 31.12.2026. Der heutige Stand hat deshalb in jeder dieselben
Werte; allein die begrenzte Probe zieht andere Zufallszahlen.

*Bilanz der vollen Proben* (`heal_policy_model.py --full-samples`; Tote je
100 Kämpfe · Heilzauber je Kampf, in Klammern der Standardfehler der Differenz):

| Lage | volle Proben zählen | übersprungen | übersprungen, Schwellen 4 Punkte höher |
|---|---|---|---|
| Dungeon | 0 · 2,1 | 0 · 1,9 | 0 · 2,8 |
| Boss, nur angekündigte Treffer | 0 · 13,1 | 0 · 12,3 | 0 · 13,9 |
| Leichtgruppe, Treffer ohne Vorwarnung | 1,3 · 21,5 | 1,9 · 20,3 (0,3) | 1,1 · 21,7 (0,3) |
| Raid | 2,8 · 25,9 | 3,1 · 22,9 (0,2) | 3,0 · 27,1 (0,2) |
| Vollgruppe, Treffer auf zwei bis sechs | 76 · 42,8 | 88 · 37,9 (1,4) | 82 · 42,7 (1,3) |

Bei gleicher Zahl Heilzauber sterben gleich viele oder weniger als mit höheren Schwellen; die Rechnung ist also besser
und nicht nur vorsichtiger. Preis: 0,2 bis 5 Heilzauber je Kampf von 180 s über alle Heiler. Mit Treffern ohne Vorwarnung, wie sie gemessen
sind (Konzept 18, „Heilung“), kostet das Überspringen 0,4 (0,15) Tote in der Leichtgruppe und 1,6 (0,65) im Raid mehr und spart 0,8 und 2,2 Heilzauber. An Gegnern in 27 Mitschnitten
gerechnet, wo keine Heilung den Verlauf stört, gibt sie öfter eine Antwort (92 statt 87 % der Zeitpunkte in den letzten
15 s vor dem Tod) bei gleichem Fehler.
An den Gesundheitsverläufen der Gruppe in denselben 27 Mitschnitten (nachgebildet, 1,28 Mio. Mitgliedssekunden, gezählt 24.12.2026) sagt
sie beim Tank 24 statt 14 % der Sekunden voraus, in denen er binnen 4 s auf 15 % oder tiefer fällt, bei den übrigen Mitgliedern 15 statt
6 %; auf 65 % oder tiefer 40 statt 22 % und 10 statt 6 %. Sie warnt auch öfter ohne solchen Fall: Bei mindestens 60 % Gesundheit
liest sie ein Mitglied in 15 statt 5 s je Stunde als kritisch. Ein Teil davon ist die Heilung, die die Warnung auslöste und
die den Fall verhinderte; der Verlauf kann beides nicht trennen, das Heilmodell kann es.
*Verworfen: erst nach zwei getrennten Abfällen seit dem Bezugspunkt vorausrechnen.* An den Mitschnitten halbiert das die Warnungen ohne
Fall, im Heilmodell (1500 Kämpfe je Lage, gerechnet 24.12.2026 mit der Vorausschau auf jeden Abfall) sterben bei Treffern auf zwei bis sechs Mitglieder 101 statt 73 je 100 Kämpfe: Der erste
große Treffer ist dort die einzige Warnung. *Verworfen: den Korrekturfaktor zugleich auf 2 begrenzen* – weniger Warnungen ohne Fall bei
hoher Gesundheit, aber mehr Tote: 2,1 statt 1,3 je 100 Kämpfe in der Leichtgruppe, 3,2 statt 2,8 im Raid (Tabelle der Konstanten).
*Bilanz im Kampf* (`party_ttk_model.py`, Regelkreis mit einem Heiler, der nach der Vorausschau heilt, 300 zufällige
Tank-Kämpfe bei den Voreinstellungen, je 200 bei den Schwellenpaaren 50/55 % und 80/85 %, 24.12.2026): Der wandernde Bezugspunkt ist nie schlechter als der feste, bei
höchstens 0,5 Heilungen je Kampf mehr; nach hartem erstem Treffer mit hohen Schwellen (80/85 %) 0,24 statt 0,30 s je Kampf unter 30 %. Der
Unterschied ist klein, weil der blinde Fleck meist in Sekunden fiel, in denen der Heiler ohnehin heilte. Was
überwiegt, ist die Vorausschau selbst: Gegen abgeschaltete Vorausschau halbiert sie bei Schwellen von 50/55 % die
Tode (in 200 Kämpfen 13 und 16 statt 27 und 38, je nach Härte des ersten Treffers) und senkt bei den
Voreinstellungen die Zeit unter 30 % um 34 bis 40 %.
*Verworfen:* Upstreams Gerade für die Gruppe (verliert die Reihe bei voller Gesundheit, sieht im Wechsel aus Schaden
und Heilung kaum ein Gefälle – im Regelkreis die schwächste Schätzung, mit Toten) und das stärkere Gefälle beider
(etwas weniger Zeit unter 30 %, aber mehr Heilungen und vereinzelt ein Toter); im offenen Vergleich schlug der
wandernde Bezugspunkt öfter falschen Alarm, im Regelkreis kostete das keine Heilung.

**Was ein beobachteter Verlauf leistet, das eine Hochrechnung nicht leistet:** Er ist bereits netto. Jede Minderung,
jede Mitigation, jede Barriere und jede fremde Heilung stecken darin, ohne dass irgendeine Liste gepflegt werden müsste
— auch die, die es im Baum gar nicht gibt. Damit entfällt der ganze Bedarf an Minderungssätzen je Status, und mit ihm
die Alterung, der eine solche Liste unterliegt.

**Und der Grenzwert wird damit relativ statt absolut.** Die Frage lautet nicht „liegt der Schaden unter X", sondern
**„ist die Restzeit kürzer als die Zeit, die die eigene Heilung braucht"** — und beide Seiten sind zur Laufzeit bekannt:
die Restzeit aus dem Verlauf, die Heilzeit aus der Restzeit des GCD und einem vollen GCD
(„Der Verbraucher: vorausberechnete Gesundheit statt zweiter Mechanismus“). Ein gesetzter Grenzwert ist damit nicht
nötig, auch nicht die Grenze zwischen „bewältigbar" und „aussichtslos". Die Schätzung selbst trägt Konstanten: 240
Proben Tiefe, eine Probe je Sekunde, 2,5 s Mindestbeobachtung (`CheckSpan`), Mittel über fünf Proben, Begrenzung des
Korrekturfaktors auf 0,25 bis 4 und dessen Glättung. Sie bleiben, wie sie sind (A1311): Im Heilmodell
(`heal_policy_model.py --constants`, 6000 Kämpfe je Lage) rettet kein anderer Wert mehr Leben, als höhere Heilschwellen
mit derselben Zahl Heilzauber retten. Das gilt auch mit Treffern, wie sie gemessen sind (Konzept 18, „Heilung“): Obergrenze 2 kostet im Raid 1,5 (0,5) Tote
mehr, Obergrenze 8 spart 0,7 (0,4) bei 25,6 Heilzaubern, so viel wie 4 Punkte höhere Zauberschwellen bei 26,1 (0,4); kein Wert hilft in beiden Lagen über die
Streuung hinaus.

*Der Maßstab.* Jede Konstante, die früher warnt, senkt die Toten – und kostet Heilzauber. Dasselbe tun höhere Schwellen,
und die stellt der Spieler selbst ein. Eine andere Konstante lohnt deshalb nur, wenn sie bei gleicher Zauberzahl weniger
Tote bringt. Tote je 100 Kämpfe und Heilzauber je Kampf über alle Heiler:

| Variante | Leichtgruppe, Treffer ohne Vorwarnung | Raid | Treffer auf Teile der Gruppe |
|---|---|---|---|
| heute (Grenze 4, Glättung 3 : 1, 2,5 s, fünf Proben) | 1,3 · 21,5 | 2,8 · 25,9 | 76 · 42,8 |
| Obergrenze 8 | 0,8 · 23,3 | 2,7 · 29,6 | 78 · 46,2 |
| Obergrenze 16 | 0,6 · 25,3 | 2,6 · 33,2 | 79 · 49,4 |
| Obergrenze 2 | 2,1 · 20,1 | 3,2 · 22,4 | 78 · 38,1 |
| Obergrenze 1 | 2,9 · 19,5 | 3,6 · 20,4 | 85 · 33,3 |
| Obergrenze 2, Heilzauber-Schwellen 4 Punkte höher | 1,1 · 21,6 | 2,8 · 26,2 | 75 · 41,8 |
| Heilzauber-Schwellen 2 Punkte höher | 0,7 · 22,2 | 2,9 · 27,8 | 76 · 44,2 |
| Heilzauber-Schwellen 4 Punkte höher | 0,5 · 23,2 | 2,8 · 29,8 | 75 · 45,5 |
| Heilzauber-Schwellen 6 Punkte höher | 0,3 · 24,1 | 2,4 · 31,2 | 73 · 46,4 |

- *Obergrenze 4:* Eine höhere rettet nur in der Leichtgruppe Leben, und dort retten höhere Schwellen mehr mit weniger
  Heilzaubern. Eine niedrigere kostet Leben. An seinem Mitschnitt vom 16.12.2026 steht der Faktor in 42 % der Sekunden mit
  Schätzung an der Grenze (Absatz „Die Schätzung prüft sich selbst“); fällt ein Mitglied sechsmal so schnell wie
  vorhergesagt, bleibt die Restzeit anderthalbfach zu lang. Wer dagegen mehr Sicherheit will, hebt die Schwellen.
- *Obergrenze 2 mit 4 Punkte höheren Schwellen – verworfen:* Im Modell ist das in den drei Lagen der Tabelle gleich gut, und bei großen Treffern
  ohne Vorwarnung sterben 4,4 (1,1) weniger je 100 Kämpfe bei 0,9 Heilzaubern weniger. Es kostet aber im Dungeon 2,6 statt 2,1
  Heilzauber und am Boss mit angekündigten Treffern 13,9 statt 13,1. An 29 Mitschnitten nachgebildet sieht es bei gleich vielen
  Warnsekunden nicht mehr als heute: Mit Grenze 2 und 67 % sind es bei Nicht-Tanks 78.478 Sekunden, und 4 s vorher erkannt sind 157 von
  460 Toden und 446 von 1.601 Abfällen unter 30 %; mit Grenze 4 und 65 % sind es 79.227 Sekunden, 155 und 444. Wer eigene Schwellen
  gespeichert hat, bekäme zudem nur die niedrigere Grenze und mit ihr mehr Tote.
- *Untergrenze 0,25:* Zwischen 0,1 und 1 ändert sie in keiner Lage etwas über die Streuung hinaus.
- *Glättung 3 : 1:* Schneller (1 : 1) kostet in der Leichtgruppe 0,9 (0,3) Tote mehr und liegt sonst in der Streuung; langsamer (7 : 1)
  liegt überall in der Streuung.
- *2,5 s Mindestbeobachtung:* Bei 1 s kostet die Schätzung Tote in der Leichtgruppe (2,0) und bei Treffern auf Teile der Gruppe (83)
  und mehr Heilzauber, bei 5 s kommt sie dort zu spät (1,8 und 79 Tote). Im Raid ändern beide nichts.
- *Mittel über fünf Proben:* Eine Probe kostet im Raid und bei Treffern auf Teile der Gruppe Tote (3,2 und 82), drei bei den letzten
  (78, Standardfehler 0,8), zehn in der Leichtgruppe (1,9).
- *240 Proben Tiefe:* nicht gerechnet, weil die Kämpfe des Modells kürzer sind. Sie wirkt nur bei einem Mitglied, das über
  vier Minuten nie wieder so hoch steht wie zu Beginn; die Schätzung misst dann ab einem jüngeren Stand.

*Grenze:* Das Modell setzt Treffergrößen und Heilwerte an; für den Dungeon mit vier Mitgliedern entscheidet es nichts,
weil dort in keiner Variante jemand stirbt.

**Heilung verfälscht die Messung nicht, sie beantwortet die Frage mit.** Steigt der Gesundheitsanteil, liefert `GetTTK`
`NaN` — kein Todeszeitpunkt absehbar. Der beobachtete Verlauf ist also der **Nettotrend** und damit unmittelbar die
Antwort auf „komme ich mit dem Heilen nach": Fällt er trotz laufender Heilung, reicht sie nicht.

**Die Größe ist präventiv, nicht rückwärtsgewandt.** Fällt ein Mitglied von 90 % mit rund 11 % je Sekunde, meldet
`GetTTK` „in acht Sekunden tot" — das ist die Vorhersage, und sie liegt acht Sekunden vor dem Ereignis, um das es geht.
Genau darauf zielt die Vorgabe des Auftraggebers, dass **vorab** einzugreifen ist und der Tank gar nicht erst fallen
soll. Was die Größe nicht kann:

- **Blind für den ersten Treffer.** Vor 2,5 Sekunden Beobachtung (`CheckSpan`) liefert `GetTTK` `NaN`, und abgetastet
  wird einmal je Sekunde. Der Eröffnungsschlag eines Pulls ist daraus nicht vorhersehbar — dafür bleibt die Vorhersage
  von BossModReborn zuständig. Erst wenn die Reihe 2,5 s Beobachtung trägt, hat sie eine Rate, und die Vorausschau
  steht; die Treffer dieser ersten Sekunden fallen ungesehen. **Für angekündigte Treffer ist die Grenze geschlossen, aus
  Beobachtung:** Ein angekündigter Cast, dessen Schadenspotential aus früheren Einschlägen bekannt ist, sagt den ersten
  Treffer voraus, bevor er fällt (Konzept 13, „Antwort“), und die Vorausheilung, das Minderungsurteil, die Schranke und
  der Tankbuster-Plan lesen ihn, ohne auf den Verlauf zu warten (A340). *Ausgeschlossen:* eine gelernte Rate je Gegner
  für den Auftakt eines Pulls ohne Ankündigung, wo jede Größe außer der Gegnerzahl fehlt. Die 2,5 s bis zur ersten Rate
  tragen die Schwellen der Heilkette, die auf die aktuelle Gesundheit antworten, und die schnellen Pull-Mittel der
  Tanks, die nach der Gegnerzahl fallen; die großen Abklingzeiten warten auf den Verlauf (Konzept 09,
  „Die Abwehr im Pull“). Die eigenen Minderungen einzurechnen hülfe nicht: Vor dem ersten Treffer gibt es keine Rate,
  die sie skalieren könnten. Preis: Ein harter Eröffnungsschlag ohne Ankündigung und ohne Modul trifft ungesehen.
- **Trägheit, und sie ist gemessen.** `GetTTK` misst den Abfall seit dem Bezugspunkt geteilt durch die Zeit seitdem —
  der letzten Probe, die mindestens so hoch stand wie die jetzige (A356) — eine Durchschnittsrate über diese Spanne,
  keine Momentanrate. Ein plötzlicher Einbruch wird darin verwässert, und der Fehler geht in die gefährliche Richtung:
  Die gemeldete Restzeit ist **zu lang**, eine Regel darauf griffe zu spät. Behoben ist das nicht durch eine gesetzte
  Zahl, sondern durch Selbstkorrektur (Absatz „Die Schätzung prüft sich selbst“).
- **Keine Zuordnung.** Der Verlauf sagt, **dass** die Gesundheit fällt, nicht **warum**. Eine Regel, die entscheiden
  soll, ob gerade Reflexion oder Rückstoß das richtige Mittel ist, findet die Antwort darin nicht.

**Die Schätzung prüft sich selbst, und dafür braucht es keinen externen Beobachter.** Vor einer Sekunde hat `GetTTK`
gesagt, dieses Mitglied erreiche in N Sekunden null; die soeben abgelegte Abtastung sagt, was die Gesundheit tatsächlich
getan hat. Der Vergleich beider ist Arithmetik auf zwei Zahlen, die das Plugin ohnehin hält — jede Sekunde, für jedes
Mitglied, ohne je wegzusehen.

- **Gemessen wird ein Faktor**, kein Satz: tatsächlicher Abfall geteilt durch vorhergesagten Abfall
  (`ObjectHelper.ScoreTtkForecast`). 1,0 heißt, der Trend hielt; 2,0 heißt, die Gesundheit fiel doppelt so schnell wie
  vorhergesagt, die Rohzahl war also doppelt zu lang.
- **Nur Abfälle zählen.** Ein steigender Anteil heißt, dass eine Heilung angekommen ist; darüber, wie gut der Fall
  vorhergesagt war, sagt er nichts, also wird die Abtastung übersprungen statt als negativer Beitrag verrechnet.
- **Geglättet, nur das Ergebnis begrenzt.** Der neue Faktor ist drei Viertel des alten und ein Viertel der Probe,
  danach auf 0,25 bis 4 begrenzt; die Probe selbst ist nicht begrenzt. Ein einzelner großer Treffer – ein Abfall, der
  dreizehnmal so groß ist wie vorhergesagt – setzt den Faktor deshalb in einem Schritt auf 4, und weil nur Abfälle
  zählen, bleibt er dort, bis Abfälle im vorhergesagten Maß ihn je Sekunde um ein Viertel des Abstands senken. Die
  Vorausschau rechnet danach mit einem Viertel der gemessenen Restzeit, und die Heilung kommt vor dem nächsten Treffer.
  An seinem Mitschnitt vom 16.12.2026 (sechs Instanzen des Weißmagiers, 78.370 Mitgliedssekunden nachgebildet, gezählt
  24.12.2026) steht der Faktor in 42 % der 12.454 Sekunden mit Schätzung an der Grenze 4.
  *Preis:* Folgt dem großen Treffer keiner, warnt die Vorausschau weiter, wo sie einen Grund dafür hat
  („Ein einzelner Treffer ist noch kein Fall“). In der Nachbildung sagen 661 Sekunden eine
  Gesundheit von höchstens 15 % beim Eintreffen der Heilung voraus, während das Mitglied bei mindestens 60 % steht und
  in dieser Zeit nicht unter 15 % fällt; die Heilung, die darauf fällt, ist eine Heilung über der Schwelle (Konzept 07,
  „Anforderungen und tragende Annahmen“, E11). Am selben Abend fielen 11 von 46 Vitra auf Ziele über
  `HealthSingleSpell`, 2 davon über die kritische Klasse; die übrigen 9 schreiben keine Spurzeile, ihr Grund ist
  [Schätzung: die Vorausschau über der Schwelle des Ziels, aus keinem anderen Pfad des regulären Heilzweigs erklärbar].
  *Verworfen: die Probe vor der Glättung auf 4 begrenzen.* Ein großer Treffer hebt den Faktor dann nur um ein Viertel des
  Wegs; in der Nachbildung steht er dann nie an der Grenze, und die Zahl der Fehlwarnungen sinkt von 661 auf 378, bei 711
  statt 717 eingetroffenen Warnungen. Die Fehlwarnung ist aber die Heilung vor dem nächsten unangekündigten Treffer:
  Im Heilmodell (`heal_policy_model.py --sample-cap`, Voreinstellungen, 6000 Kämpfe je Lage auf denselben Zufallszahlen,
  gerechnet 31.12.2026; in Klammern der Standardfehler der Differenz) kostet die Begrenzung Mitglieder – Leichtgruppe mit
  Treffern ohne Vorwarnung 2,0 statt 1,5 Tote je 100 Kämpfe (0,2), Treffer auf zwei bis sechs
  Mitglieder 80 statt 78 (0,9), im Raid 3,0 statt 2,7 (0,2, in der Streuung) – und spart 0,2 bis 3,9 Heilzauber je Kampf von 180 s über alle Heiler. Mit Treffern, wie
  sie gemessen sind (Konzept 18, „Heilung“), sind es im Raid 19,7 statt 18,6 (0,5), in der Leichtgruppe kein messbarer Unterschied. Die Nachbildung am
  Mitschnitt kann das nicht zeigen: Ihr Verlauf enthält die Heilungen, die die ungebremste Warnung auslöste, und ein
  Tief, das eine solche Heilung verhinderte, zählt dort als Fehlwarnung.
- **Gelesen wird die korrigierte Zeit** (`GetCorrectedTTK` = `GetTTK` geteilt durch den Faktor). Die Korrektur setzt
  keinen Grenzwert; sie fällt aus der Beobachtung, mit den Konstanten aus dem Absatz
  „Und der Grenzwert wird damit relativ statt absolut“.
- **Von jetzt an gerechnet.** Abgelegt wird die Vorhersage einmal je Abtastung (1 Hz); gelesen wird sie abzüglich der
  Zeit seit der Ablage, nie unter 0 (A523). Käme sie so zurück, wie sie abgelegt war, wäre sie bis zu 1 s zu lang. Das
  träfe jede Regel mit einem Fenster unter einer Sekunde: Anfreunden des Beastmasters (Konzept 01,
  „Anfreunden und Analysieren“, A2) käme dadurch bei rund der Hälfte der Kills nach dem Fall (gerechnet,
  `bst_capture_model.py`); Six-sided Star als letzter Schlag (Konzept 01, MNK,
  „Six-sided Star als letzte Waffenfertigkeit“, A413) könnte so den letzten GCD verpassen (Schluss aus dem Code).
- **Eine abgelaufene Vorhersage heißt „er fällt jetzt“, nicht „er fällt nicht“** (A1695). Ist die korrigierte Zeit seit der Ablage
  auf 0 gelaufen und lebt das Mitglied, liegt sein Fall im nächsten Augenblick; die nächste Abtastung misst neu. Jeder Leser rechnet
  bis dahin mit 0 Punkten zum gefragten Zeitpunkt (Anteil, der überlebt: 0); 1 gilt nur ohne Vorhersage. *Im Kampf:* Der Magier stand vor
  0,8 s bei einer Restzeit von 0,7 s; fiele die Antwort jetzt auf „kein Fall“ zurück, zählte er mit seinen 40 % auf dem Schirm, stünde
  hinter dem Tank bei 35 % und außerhalb der kritischen Klasse, genau in dem Augenblick, in dem die Notfallheilung zu wählen ist.
  *Gegenthese:* Er lebt noch, die Vorhersage ist also widerlegt. Sie irrt dann um höchstens die Zeit bis zur nächsten Abtastung, und
  die Korrektur zieht den Fehler ab; der Preis ist eine Heilung für den, der am schnellsten fiel. *Verworfen:* eine Mindestzeit
  statt 0 (dieselbe Antwort mit einer erfundenen Zahl).
- **Geführt für jedes Gruppenmitglied und jeden Gegner** (`TargetUpdater.UpdateTimeToKill`, A463). Für einen Gegner
  liest `GetTTK` Upstreams Tracker, eine Gerade über 30 s, die zu Beginn eines Bursts hinterherläuft; der Faktor misst
  genau das. Nur für die Gruppe geführt, wäre `GetCorrectedTTK` für jeden Gegner unbekannt, und Six-sided Star als
  letzter Schlag (Konzept 01, MNK, „Six-sided Star als letzte Waffenfertigkeit“, A413) und die Messung, die beim
  Gelehrten über Bio entscheidet (Konzept 18, „Rotationseinstellungen“, A387), liefen nie in ihrem Zeitpfad.

Warum keine Ablesung nötig ist: „Prüfmittel“, „Selbstprüfung zur Laufzeit statt Ablesung“.

### Ein einzelner Treffer ist noch kein Fall

**Was gilt (R12, A1574).** Die Vorausschau senkt die gelesene Gesundheit eines Gruppenmitglieds nur, wenn etwas dafür
spricht, dass es weiter fällt und dann geheilt werden müsste. Eines von beiden genügt:
1. *Der Schaden wiederholt sich:* Die letzten zwei Abfälle liegen höchstens zwei GCDs auseinander, und der letzte ist
   höchstens zwei GCDs alt. Zwei GCDs sind die weiteste Strecke, die eine Heilung vorausblickt: Rest des laufenden GCD
   und ein voller. Das trifft den Tank im Autoangriff, einen DoT und eine laufende Trefferserie.
2. *Ein weiterer solcher Treffer brächte es an die Heilschwelle:* Der größte Abfall, den ein Mitglied derselben Art in den
   letzten 30 s nahm, ließe dieses hier an oder unter der Heilschwelle der Heilart, die fragt: bei Zaubern die höhere der
   beiden Zauberschwellen (`HealthSingleSpell`, `HealthAreaSpell`), bei Fähigkeiten die höhere der beiden
   Fähigkeitsschwellen (`HealthSingleAbility`, `HealthAreaAbility`). Ein Treffer, der
   tötet, zählt mit der Gesundheit, die er nahm. Arten sind Tanks und Nicht-Tanks, weil ein Tankbuster nichts darüber sagt,
   was die übrigen trifft.

Sonst liest jede Heilschwelle die Gesundheit, die gerade steht. Im Kampf: Trifft ein Raidwide alle für 12 % und danach
nichts mehr, bleibt die Gruppe bei 88 % und der Heiler greift weiter an, weil auch ein zweites sie bei 76 % ließe. Trifft es
für 20 %, geht die Heilung schon bei 80 % hinaus, weil ein zweites alle auf 60 % brächte.

**Warum.** Der Korrekturfaktor steht nach einem großen Treffer an seiner Grenze 4 („Die Schätzung prüft sich selbst“) und
liest einen einmaligen Abfall als Strom, der weiterläuft. Der Text der Einstellung lässt sie bei stehender Gesundheit nur
aus dem zweiten Grund gelten. An 29 Mitschnitten sekundenweise nachgebildet (Achtergruppe um den Spieler, 470.985
Mitgliedssekunden der Nicht-Tanks, 121.244 der Tanks, gerechnet 24.12.2026):

| | Sekunden, in denen ein Mitglied ab 65 % als darunter gelesen wird | davon fällt es in 4 s wirklich darunter | rettbare Tode mit Warnung |
|---|---|---|---|
| Nicht-Tanks, jeder Abfall zählt | 19.964 | 8,2 % | 2 von 7 |
| Nicht-Tanks, nur mit Grund | 19.460 | 8,3 % | 2 von 7 |
| Tanks, jeder Abfall zählt | 8.864 | 14,5 % | 1 von 2 |
| Tanks, nur mit Grund | 8.159 | 15,4 % | 1 von 2 |

„Rettbar“ heißt: Eine Heilung von 31 % hätte gereicht, und das Mitglied stand vorher nie unter 65 %. Drei gewarnte Tode sind
zu wenige für eine Aussage über die Sicherheit; die trägt das Heilmodell unten. Von den 141
Heilungen über der Schwelle vom 24.12.2026 (Konzept 07, „Heilungen über der Schwelle“) blieben 122: auf Nicht-Tanks 81 statt
91, auf Tanks 41 statt 50. Alle 5 Fälle, in denen auf den Tank binnen 10 s tödlicher Schaden folgte, bleiben, bei den
Nicht-Tanks 5 von 7. In den beiden übrigen war in den 30 s davor niemand seiner Art getroffen worden; der eine nahm danach
mehr als das Doppelte seiner vollen Gesundheit, das keine Heilung auffängt, der andere stand nach 5 s bei 20 % und bekäme
die Heilung über die Schwelle.

**Im Heilmodell** (`heal_policy_model.py --grounds`, 6000 Kämpfe je Lage auf denselben Zufallszahlen; in Klammern der
Standardfehler der Differenz zur ersten Spalte):

| Lage | Tote je 100 Kämpfe: jeder Abfall zählt | Zauberschwelle 1 Punkt tiefer | 2 Punkte tiefer | nur wiederholter Schaden | Linie 40 % | mit Grund (gewählt) | Heilzauber je Kampf in derselben Folge |
|---|---|---|---|---|---|---|---|
| Dungeon | 0 | 0 | 0 | 0 | 0 | 0 | 2,6 · 2,4 · 2,3 · 1,7 · 1,7 · 2,1 |
| Boss mit angekündigten Treffern | 0 | 0 | 0 | 0 | 0 | 0 | 13,1 · 12,8 · 12,5 · 12,0 · 12,6 · 13,1 |
| Leichtgruppe, Treffer von 40 bis 90 % ohne Vorwarnung | 63,30 | 66,8 (0,6) | 68,9 (0,8) | 100,5 (1,4) | 72,7 (0,8) | 63,53 (0,11) | 10,7 · 10,3 · 10,1 · 6,6 · 9,9 · 10,6 |
| Leichtgruppe, kleinere Treffer ohne Vorwarnung | 1,32 | 1,7 (0,2) | 1,8 (0,2) | 2,1 (0,3) | 1,7 (0,2) | 1,32 (0,02) | 21,5 · 21,1 · 20,8 · 20,7 · 21,1 · 21,5 |
| Raid, zwei Heiler | 2,78 | 2,9 (0,1) | 3,0 (0,2) | 3,0 (0,1) | 2,8 (0,1) | 2,77 (0,04) | 26,0 · 25,0 · 24,0 · 24,1 · 25,3 · 25,9 |
| Vollgruppe, Treffer auf zwei bis sechs | 76,35 | 78,0 (0,7) | 78,6 (0,8) | 110,8 (1,7) | 77,1 (0,7) | 76,30 (0,08) | 42,8 · 42,1 · 41,4 · 33,0 · 40,4 · 42,8 |

Die Regel spart im Dungeon ein Fünftel der Heilzauber und in den übrigen Lagen höchstens ein Zehntel Zauber je Kampf; in keiner
Lage unterscheiden sich die Toten messbar, auch nicht mit Treffern, wie sie gemessen sind (Konzept 18, „Heilung“; dort kostet „nur
wiederholter Schaden“ 0,3 (0,1) und 1,4 (0,5) Tote mehr). Eine niedrigere Heilschwelle ist der Maßstab, denn sie spart ebenfalls Zauber: Ein Punkt weniger
kostet bei großen Treffern ohne Vorwarnung 3,5 und bei Treffern auf zwei bis sechs 1,6 Tote je 100 Kämpfe und spart im Dungeon ein Viertel dessen, was die Regel spart. In der
Leichtgruppe mit kleineren Treffern und im Raid liegt sein Preis im Rauschen (+0,4 und +0,1), dafür spart er dort einen halben bis einen Zauber.

**Bilanz.**
- *Stärke:* weniger Heil-GCDs, wo leichte Treffer einzeln fallen, vor allem im Dungeon – jeder ist ein Schadens-GCD oder eine
  Lilie. Ein leichter Treffer drückt ein fast volles Mitglied auch nicht mehr in die kritische Klasse: Kurz nach ihm liest
  die ungefilterte Vorausschau es für einige Sekunden nahe 0 %, und die letzten Mittel sähen einen Notfall.
- *Schwäche:* Sie erfasst nur die leichten Treffer; nach einem mittleren heilt RSR weiter auf Verdacht. Das ist der Preis der
  Sicherheit: Jede tiefere Linie spart mehr und kostet Mitglieder (*Verworfen*).
- *Chance:* Die Linie folgt der Schwelle, die der Spieler ohnehin wählt. Wer früher heilt, heilt auch früher voraus.
- *Bedrohung:* Inhalte mit großen Treffern ohne Zauberleiste auf einzelne Mitglieder. Die eigene Lage dafür steht in der
  Tabelle; der erste solche Treffer eines Kampfes öffnet die Vorausschau für die ganze Art.

**Die Regel prüft sich selbst.** Hält sie eine Heilung zurück – das Mitglied steht ab der Schwelle für Einzelzauber, die
ungefilterte Vorausschau liest es darunter –, bleibt es zwei GCDs lang beobachtet. Stirbt es darin oder steht dem Tod nahe,
gilt für den Rest des Gebiets die Vorausschau auf jeden Abfall, also das Verhalten ohne die Regel. Das begrenzt die
Wiederholung, nicht den ersten Fall. An den 29 Mitschnitten geschähe es in 2 von 1.085
Gebietsbesuchen, beide Male überlebte das Mitglied. Spurzeilen: „forecast held -> …“ je Zurückhaltung mit Gesundheit, ungefilterter Vorausschau und größtem
Treffer, „forecast held: … off in this area“ beim Fehlschlag. Geführt nur, wo die Heilung am Spieler liegt: für ihn selbst
und als Heiler für die Gruppe.

**In PvP gilt sie ebenso** (A1656). Dort liest die Vorausschau auch die Schwellen von Guard und Recuperate (Konzept 25).
Ein einzelner leichter Treffer senkte die gelesene Gesundheit für Sekunden gegen 0:
Guard ging bei fast voller Gesundheit hinaus, und seine 30 s Abklingzeit fehlte dem Burst danach. Ein Burst mehrerer
Gegner öffnet die Vorausschau mit dem zweiten Treffer binnen zwei GCDs, und ein großer
Treffer auf irgendein Mitglied öffnet sie für 30 s allen seiner Art. *Preis:* Beginnt ein Burst mit einem leichten
Treffer, liest die Vorausschau ihn einen Treffer später; hält das ein Mitglied zurück,
das dann dem Tod nahe steht, schaltet die Regel sich für das Gebiet ab. Gemessen ist sie in PvP nicht: Kein Mitschnitt enthält einen PvP-Kampf.

**Der zweite Grund gilt auch, wenn die Gesundheit seit Sekunden steht (A1669).** Der Abfall liegt dann bis zu 30 s zurück, und eine
Heilung geht hinaus, obwohl gerade nichts fällt. Geprüft ist, ihn mit dem letzten Abfall des Mitglieds enden zu lassen (Heilmodell,
6000 Kämpfe je Lage, gerechnet 31.12.2026; in Klammern der Standardfehler der Differenz):
- *Zwei GCDs (5 s) danach:* Bei Treffern auf zwei bis sechs Mitglieder sterben 3,8 (0,6) mehr je 100 Kämpfe, bei großen Treffern ohne
  Vorwarnung 2,2 (0,5).
- *Drei (7,5 s):* 1,0 (0,3) und 0,2 (0,2) mehr, bei höchstens 0,2 Heilzaubern weniger je Kampf.
- *Vier (10 s):* In keiner Lage unterscheiden sich Tote oder Heilzauber messbar, weil die Heilung bis dahin gefallen ist.
- *An 29 Mitschnitten:* Von den Sekunden der Nicht-Tanks, in denen allein der zweite Grund ein Mitglied unter 65 % liest, folgt in 5,5 %
  binnen 4 s ein Fall darunter, solange der letzte Abfall höchstens 5 s alt ist, und in 9,2 %, wenn er älter als 10 s ist (2.496 Sekunden).
  Die alte Warnung trifft also nicht seltener zu als die frische.

Ein Ende mit dem Abfall kostet Mitglieder oder ändert nichts; die Regel bleibt, und der Text der Einstellung nennt sie.

**Jede Heilart hat ihre eigene Linie (A1669).** Eine Fähigkeit heilt ab Werk ab 75 %, ein Zauber ab 65 %. Hinge beides an der
Zauberschwelle, läse eine Fähigkeit nach einem Treffer, dessen Wiederholung das Mitglied an ihre eigene Schwelle brächte, nur die
stehende Gesundheit. Im Modell unterscheiden sich beide Linien ab Werk nicht messbar (6000 Kämpfe je Lage) und bei 90/65 % für
Fähigkeiten und Zauber auch nicht (4000 Kämpfe). Bei 75/50 % rettet die eigene Linie in der Lage mit großen Treffern ohne Vorwarnung 4,8 (0,8)
Mitglieder je 100 Kämpfe für 0,2 Heilzauber mehr; in den übrigen Lagen mit Toten (Leichtgruppe mit kleineren Treffern ohne
Vorwarnung, Raid, Treffer auf zwei bis sechs) liegt der Unterschied im Rauschen (−0,1, 0,0 und +0,2 bei Standardfehlern von 0,1, 0,04 und 0,4). Schlechter ist sie nirgends messbar.

**Wo sie nicht gilt.** Für Gegner und Figuren außerhalb der Gruppe; ohne Messung, etwa gleich nach dem Betreten. Alle
Leser der vorausberechneten Gesundheit folgen ihr, auch die kritische Klasse, der letzte
Ausweg und die Heilung vor dem angekündigten Treffer. Das ist gewollt: Gehalten wird nur, wer nach einem weiteren solchen Treffer
noch über der Heilschwelle stünde, und einen größeren angekündigten rechnen diese Leser selbst ab. Wer
`GetCorrectedTTK` unmittelbar liest – der Halt des Sanctus, die Reihenfolge unter 0 Punkten –, sieht weiter jeden Abfall.

**Verworfen.**
- *Die Linie der bevorzugten Heilung* („Heal tanks first below this HP“, „Heal healers first below this HP“, 45 und 40 %):
  spart im Mitschnitt mehr, 42 statt 19 der 141 Heilungen, und kostet in der Lage mit großen Treffern ohne Vorwarnung neun Tote mehr je 100 Kämpfe.
  Ein Mitglied, das nach einem Treffer von 30 % bei 80 % steht, stirbt dann an einem Treffer von 85 %, den es geheilt
  überlebt hätte; die gewählte Linie heilt es, weil ein zweiter solcher Treffer es unter die Heilschwelle brächte. Sie hinge zudem
  an einer Einstellung für die Reihenfolge: Wer die senkt, nähme allen Nicht-Tanks unbemerkt den Schutz.
- *Nur wiederholter Schaden (1 ohne 2):* spart am meisten und kostet Mitglieder, bei großen Treffern ohne Vorwarnung und bei Treffern
  auf einen Teil der Gruppe je rund 35 je 100 Kämpfe.
- *Der größte Treffer des Mitglieds selbst statt seiner Art:* Wer noch nicht getroffen wurde, kennt die Größe nicht.
- *Ein anderes Gedächtnis als 30 s:* 15 s kosten 4,0 (0,5) Tote je 100 Kämpfe in der Lage mit großen Treffern ohne Vorwarnung,
  weil der nächste oft später kommt. 60 und 240 s retten dort 0,2 (0,1) Mitglieder für 0,04 Heilzauber mehr; eine um einen
  Punkt höhere Schwelle rettet je Zauber mehr, also lohnt die Änderung nicht. In den übrigen Lagen ändern beide die Toten nicht (6000 Kämpfe,
  gerechnet 31.12.2026).
- *Eine niedrigere Heilschwelle statt der Regel:* Zwei Punkte weniger kosten außer im Raid in jeder Lage mit Toten Mitglieder, und sie heilt auch den Tank unter Dauerbeschuss
  später. Die Schwelle wählt der Spieler; die Regel nimmt ihm diese Wahl nicht.
- *Nichts ändern:* Dann bleibt jede Heilung auf einen einzelnen leichten Treffer, gegen den Text der Einstellung und ohne
  Nutzen im Modell.
- *Den Korrekturfaktor zähmen* (Probe begrenzen, andere Grenzen): „Die Schätzung prüft sich selbst“ und „Und der Grenzwert
  wird damit relativ statt absolut“; er unterscheidet nicht zwischen dem Tank im Dauerbeschuss und einem einzelnen
  Treffer.

**Falsifikation.** *Kein Defekt:* Jede unnötige Heilung ist eine Versicherung gegen den nächsten Treffer. Das stimmt nach einem
mittleren oder großen Treffer, und dort bleibt sie; nach einem leichten bringt sie im Modell in keiner Lage ein messbares
Mitglied. *Option falsch:* Große Treffer ohne Zauberleiste könnten häufiger sein als in den Mitschnitten. Die Lage dafür ist gerechnet und kostet
nichts Messbares (Tabelle). *Ausgeliefert, und nichts ändert
sich:* Im Raid und in der Vollgruppe trifft das fast zu, weil dort die Treffer groß sind. Im Dungeon fällt ein Fünftel der Heilzauber weg, am Abend des 24.12.2026 19 von
141; die Spur zeigt jede zurückgehaltene.

### Der Verbraucher: vorausberechnete Gesundheit statt zweiter Mechanismus

**Eine Schwelle, die einen Stand vergleicht, verwechselt Pegel und Rate.** `HealthSingleAbility`, `HealthTankRatio`,
`HealthForDyingTanks` sind Stände; die Gefahr ist aber ein **Zufluss**: Wer schnell fällt, unterschreitet seine Schwelle
mit weniger Restzeit, als die dadurch ausgelöste Heilung zum Ankommen braucht — GCD-Rest, dann Cast. Der Zauber geht
nach dem Tod heraus. Bei schwachem Zufluss ist dieselbe Schwelle früh genug; die Korrektur muss deshalb mit der Rate
skalieren und darf kein fester Abschlag sein.

**Gewählt ist, die gelesene Größe zu ersetzen, nicht einen Mechanismus danebenzustellen.** Die Frage einer Regel lautet
nicht „wie steht dieses Mitglied", sondern „wie steht es, wenn meine Heilung ankommt". Damit erben Schwellen, Rangstufen
und Kurzschlüsse die Vorausschau, ohne dass einer von ihnen umgebaut wird.

**Das Tor entscheidet vor allen anderen.** `FindHealTarget` verwirft jeden Kandidaten, dessen Gesundheit nicht unter
`AutoHealRatio` liegt (Vorgabewert 0,8), **bevor** Rangstufe und Kurzschlüsse ihn je sehen. Auf der schlichten Größe
gelesen fällt damit genau der Fall heraus, für den die Vorausschau gebaut ist: ein Tank bei 90 %, der in sechs Sekunden
bei null ist. Die übrigen Lesestellen hätten weiterhin richtig ausgesehen, während die Wirkung vollständig ausgeblieben
wäre. Der Filter liest deshalb ebenfalls die Vorausschau — das ist keine Überheilung, denn die Grenze soll einen Zauber
davor bewahren, an jemanden zu gehen, der ihn nicht braucht, und wer beim Landen bei 34 % steht, braucht ihn. Ein
Mitglied, das seinem HoT überlassen ist, fällt ebenfalls heraus (Konzept 07, „Ohne Gefahr trägt der HoT“, A1041), außer
in der Füllheilung.

```
Anteil = max(0, 1 − Vorlaufzeit / korrigierte Restzeit)
Vorlaufzeit (GCD-Heilung)  = GCD-Rest + ein voller GCD
Vorlaufzeit (oGCD-Heilung) = max(verbleibende Ausführungssperre, Restwirkzeit eines laufenden Zaubers)
```

Beides aus dem Spielzustand, keine gesetzte Zahl. Ein Heiler unter Presence of Mind blickt kürzer voraus — richtig, er
kann früher handeln. Eine oGCD-Heilung landet, sobald Ausführungssperre und ein laufender Zauber sie freigeben — über
einen Zauber hinweg lässt sich nichts einweben. Mit dem GCD-Vorlauf fielen Benediction, Essential Dignity oder Druochole
bis zu einen GCD zu früh und fehlten danach einem echten Notfall. Durchgerechnet: korrigierte Restzeit des Tanks 10 s,
GCD 2,5 s zur Hälfte abgelaufen. GCD-Vorlauf 3,75 s, Anteil 0,625: Ein Tank bei 48 % liest sich als 30 %, und eine
Benediction-Schwelle von 30 % fiele jetzt statt in knapp vier Sekunden. Vorlauf 0,5 s (Sperre): liest sich als 46 %, sie
fällt, wenn er wirklich dort ankommt. Der Text der Einstellung nennt beide Vorläufe und
bindet (A213, A1669): „spell thresholds read the HP a member will have after the coming GCD, ability thresholds the HP at the next weave“. Unterschieden wird an allen Lesern:
Heilflaggen (Fähigkeit gegen Zauber), Heilzielwahl (`IsRealGCD` der Aktion) und die Schwellen der Jobrotationen. Die
kritische Klasse behält den GCD-Vorlauf, weil sie für Heilung, Abwehr-Halt und Lux Solaris dieselbe Definition ist.

**Der GCD-Vorlauf ist ein voller GCD, nicht die Wirkzeit der Heilung, die fällt.** Ein Heiler entscheidet einmal je GCD:
Heilt er jetzt nicht, beginnt die nächste Heilung einen GCD später. Der Vorlauf fragt deshalb nach der Gesundheit zu
diesem nächsten Zeitpunkt, und der liegt für eine Sofortheilung (Afflatus Solace, Regen) genauso weit weg wie für einen
Zauber. Eine Fähigkeit hat diese Lücke nicht; sie geht im nächsten Webeplatz, deshalb blickt sie nur bis dahin.

*Geprüft: Vorlauf nach der Wirkzeit der Heilung, 0 bei Sofortheilungen* (`heal_policy_model.py --lead`, Voreinstellungen,
6000 Kämpfe je Lage auf denselben Zufallszahlen, 31.12.2026; in Klammern der Standardfehler der Differenz):

| Lage | Tote je 100 Kämpfe: voller GCD | Wirkzeit | Wirkzeit, Lilie 0 | Wirkzeit, Schwellen +2 | Schwellen +4 | Heilzauber je Kampf in derselben Folge |
|---|---|---|---|---|---|---|
| Dungeon; Boss mit angekündigten Treffern | 0 | 0 | 0 | 0 | 0 | 2,1 · 1,9 · 1,8 · 2,1 · 2,5; 13,1 · 12,5 · 12,3 · 13,1 · 13,8 |
| Leichtgruppe, Treffer ohne Vorwarnung | 1,3 | 2,1 (0,3) | 2,6 (0,3) | 1,4 (0,2) | 0,9 (0,2) | 21,5 · 20,5 · 20,1 · 21,2 · 22,0 |
| Raid, zwei Heiler | 2,8 | 3,2 (0,1) | 3,5 (0,2) | 3,2 (0,1) | 2,9 (0,1) | 25,9 · 23,3 · 21,5 · 25,2 · 27,1 |
| Vollgruppe, Treffer auf zwei bis sechs | 76 | 80 (0,9) | 82 (1,3) | 78 (0,9) | 77 (0,9) | 42,8 · 40,1 · 36,5 · 41,7 · 43,1 |

- Der kürzere Vorlauf spart Heilzauber und kostet Tote in jeder Lage, in der überhaupt jemand stirbt. Die Annahme, die
  früher gefallene Lilie fehle danach einem Notfall, trifft im Modell nicht zu: Es führt die Lilien mit drei Plätzen und
  20 s je Lilie, und mit dem Vorlauf 0 für sie sterben mehr, nicht weniger. Mit Treffern, wie sie gemessen sind (Konzept 18, „Heilung“),
  sterben im Raid mit der Wirkzeit 1,3 (0,5) und mit Vorlauf 0 für die Lilie 3,1 (0,6) mehr, in der Leichtgruppe 0,2 (0,1) und 0,4 (0,2).
- Mit höheren Zauberschwellen auf gleich viele Zauber gebracht, ist der kürzere Vorlauf nirgends
  besser: gleich in der Leichtgruppe und bei Treffern auf einen Teil der Gruppe, etwas unsicherer im Raid. Der
  Unterschied ist also keine bessere Vorhersage, sondern im Wesentlichen dieselbe Haltung wie eine um etwa zwei bis drei
  Punkte höhere Schwelle, und die wählt der Spieler mit den Schwellen.
- *Verworfen* damit: der Vorlauf nach der gewählten Heilung. Er brächte eine Abhängigkeit – Schwelle und Zielwahl läsen
  eine Heilung, die dort noch nicht feststeht – ohne Gewinn. *Preis des vollen GCD:* bis gut sechs Heilzauber je
  Kampf von 180 s über alle Heiler der Gruppe.

**Heilart heißt, wann die Heilung landet — nicht, ob die Aktion ein oGCD ist** (A221). Die oGCDs der Tabelle heilen erst
mit dem nächsten GCD und blicken deshalb wie eine GCD-Heilung voraus, bei der Schwelle wie bei der Zielwahl
(`ActionSetting.HealsWithNextGcd`, gesetzt in den Basisrotationen):

| Aktion | Wirktext (Job-Guide) | Womit die Heilung landet |
|---|---|---|
| Synastry | „the bond will also recover HP equaling 40% of the original spell" | mit der nächsten Einzelheilung (Benefic, Benefic II, Aspected Benefic) |
| Krasis | „Increases HP recovery via healing actions … by 20%" | mit der Heilung danach; der Weise wirkt es vor einer Heil-GCD und am Tank vor Taurochole und Druochole (Konzept 01, „Krasis vor der Sofortheilung am Tank“) |
| Soteria | „increasing the cure potency of Kardion effects … by 70%" | mit Kardion, das beim nächsten Schadenszauber heilt |
| Emergency Tactics | wandelt den Schild der nächsten Succor/Adloquium in Heilung | mit dieser GCD |

Mit dem kurzen Vorlauf läsen ihre Schwellen den Stand bei Ende der Ausführungssperre, ihre Heilung landet aber einen GCD
später: Bei steilem Verlauf fielen sie zu spät. In der Zielwahl wirkt das Merkmal nur, wo sie über das Heilziel wählt:
Krasis im Heilpfad (Override `Heal`) wählt dann wie die Heil-GCD, die es verstärkt. Synastry wählt mit eigenem
`TargetType.Heal` wie die Einzelheilung, die sie wiederholt, und liest dabei den Vorlauf (A305); nach `Big` gewählt,
träfe sie das Heilziel nur über die Zielüberschreibung, die eine Heil-GCD stehen lässt. Beim kurzen Vorlauf bleiben die
oGCDs, die sofort wirken: Benediction, Essential Dignity, Taurochole, Druochole, Haima, Excogitation (liegt bereit und
löst selbst aus), Aetherpact, Second Wind, Equilibrium, Thrill of Battle; ebenso Raw Intuition/Bloodwhetting und Nascent
Flash, deren Minderung (bei Bloodwhetting dazu die Barriere) sofort wirkt und deren Heilung mit jedem Waffenskill folgt. Bloodbath
(„Converts a portion of physical damage dealt into HP") heilt mit dem nächsten physischen Treffer; zählen Autoangriffe
dazu (Schluss; das consolegameswiki, „Bloodbath“, 02.10.2026, nennt nur physischen gegen magischen Schaden, Autoangriffe
nicht), liegt der kurze Vorlauf näher als ein voller GCD, sonst um höchstens den GCD-Rest daneben.

**Die Heilschwellen der Jobs lesen die Vorausschau** (A191): Regen, Essential Dignity, Synastry, Aspected Benefic,
Taurochole, Krasis, Soteria, Pneuma, Kardia, Benediction, Excogitation, Emergency Tactics, Aetherpact, Clemency,
Bloodwhetting, Thrill of Battle, Equilibrium, Nascent Flash, Second Wind, Bloodbath und die Untergrenze der Pull-Pflege;
ebenso die Heilungen der Inhaltsrotationen (A519): in Kreszentia Occult Potion, Occult Elixir, Occult Chakra, Occult
Resuscitation, Blessing und Phantom Judgment, im Monster-Hunter-Kampf Mega Potion. Abwehrschwellen (sterbender Tank,
Intervention, Cover, The Blackest Night) sind keine Heilschwellen und bleiben am Stand.
`check_heal_threshold_forecast.py` hält das in der CI fest, die Inhaltsrotationen eingeschlossen (A519).

**Die Flächenschwellen lesen die Vorausschau** (A182). Der Text von „Heal ahead of incoming damage" nennt
jede Zauber- und jede Fähigkeitsschwelle, die der Fläche eingeschlossen. Die Flächenschwellen
(`HealthAreaAbility`, `HealthAreaSpell`) lesen eigene, vorausberechnete Gruppenwerte
(`DataCenter.ComputeForecastAreaStats`: Mittel und Streuung, bei mehr als vier Mitgliedern über die vier niedrigsten).
Die Gruppenwerte ohne Vorausschau (`PartyMembersAverHP` und Geschwister) bleiben unverändert, weil sie viele Leser
außerhalb der Heilkette haben, fremde Rotationen darunter. Mit ausgeschalteter Einstellung ist die Vorausschau 1 und die
Werte gleich diesen. Gezählt werden dieselben Mitglieder wie bei diesen Werten (gültig, mit Id, lebend; A210). Im Kampf:
Fällt die Gruppe schnell, kommt eine Flächenheilung per GCD etwa einen GCD früher. Die oGCD-Schwelle blickt nur bis zum
Ende der Ausführungssperre voraus (A213).

**Verworfen: ein zweiter Auslöser samt eigener Rangstufe.** Er wäre der naheliegende Weg gewesen und ist der
schlechtere: Zwei Mechanismen, die dieselbe Frage entscheiden, laufen auseinander, sobald einer von beiden angefasst
wird. Außerdem hätte er zwei Hälften gebraucht, die einzeln wirkungslos sind — ein Auslöser ohne Zielwahl heilt den
Falschen, eine Zielwahl ohne Auslöser greift erst, wenn ohnehin geheilt wird.

**Selbstbegrenzend im teuren Fall.** Ohne Nettoabfall liefert `GetTTK` `NaN`, und der Anteil ist 1 — kein Unterschied
zum Stand ohne Vorausschau. Eine im Mittel stabile Gruppe verläuft aber als Sägezahn: Nach jedem Hochpunkt fällt die
Gesundheit bis zur nächsten Heilung, und nach 2,5 s Beobachtung erscheint in dieser Delle eine Vorausschau. Im
Regelkreismodell kostete das keine zusätzliche Heilung; im offenen Vergleich stand nach einer kleinen Delle hinter einem
Hochpunkt 34 statt 10 s falscher Alarm im Raidwide-Verlauf (A356). Im Spiel kostet ein Fehlalarm einen Schadens-GCD des
Heilers; wie oft er fällt, ist unbelegt. Die Vorausschau wächst mit der Steilheit des Falls.

**Was im Kampf anders wird, durchgerechnet.** GCD 2,5 s, halb abgelaufen, Vorlaufzeit 3,75 s.

| Lage | ohne Vorausschau | mit Vorausschau |
|---|---|---|
| Tank 90 %, korrigierte Restzeit 6 s (Anteil 0,375 → 34 %) | Heilung fällt erst an der Schwelle für Einzelzauber (ab Werk 65 % real), rund 1,7 s später | Heilung fällt sofort — bis zu ein GCD Vorsprung |
| Tank 44 %, Restzeit 20 s (→ 36 %) · Schwarzmagier 48 %, Restzeit 4 s (→ 3 %) | Tank-Kurzschluss greift bei 44 ≤ 45, der Magier stirbt | Der Magier fällt mit 3 % in die kritische Rangstufe und wird davor abgefangen |
| Gruppe stabil bei 80 %, kein Nettoabfall | — | — (identisch) |
| Zwei Mitglieder, beide Restzeit unter der Vorlaufzeit (Anteil 0) | — | Beide auf 0 Punkten; es entscheidet die kürzere Restzeit, erst bei gleicher die Rolle: Heiler vor Tank vor Schadensausteiler |

**Unter 0 Punkten entscheidet die Zeit** (A1277). Seine Rangfolge der Rollen gilt **bei gleicher Gefährdung**. Der Anteil 0
sagt nur, dass beide vor der Landung fallen, nicht wer zuerst: Ein Schadensausteiler mit 1,6 s und ein Tank mit 3,5 s
stehen bei 1,2 s Rest des laufenden GCD (Vorlauf 3,7 s) beide auf 0 Punkten. Nach der Rolle ginge die Heilung an den Tank, der Zeit für eine zweite hätte, und der
Schadensausteiler stürbe. Die Reihenfolge bei 0 Punkten (`CriticalMember`):
1. Wer durch einen gemeldeten Treffer fällt (Konzept 07, „Der gemeldete Treffer“), weil seine Zeit am kürzesten ist.
2. Die übrigen nach korrigierter Restzeit, die kürzeste zuerst, bei gleicher nach der Rolle.
3. Wer fällt, bevor die Heilung überhaupt beginnen kann: vor dem Ende des laufenden GCD, bei einer Sofortheilung vor dem
   Ende der Ausführungssperre und eines laufenden Zaubers.
- *Ausgeschlossen:* Gruppe 3 ganz ausnehmen. Die Restzeit ist eine Schätzung; steht niemand sonst in der kritischen Klasse,
  ist die Heilung bei ihm richtig. Hinter den anderen kostet sie niemanden.
- *Falsifikation:* Kein Defekt, weil zwei zugleich unter der Vorlaufzeit selten sind? Selten, aber es ist der Augenblick, in
  dem die Wahl über ein Leben entscheidet. Option falsch, weil die Schätzung bei kurzen Zeiten streut? Dann gleicht die
  Wahl zwischen zwei nahen Werten einem Los, wie vorher die Rolle; bei weit auseinander liegenden trägt sie. Nichts ändert
  sich? Bei einem kritischen Mitglied stimmt das.

**Zwei benannte Ungenauigkeiten.**

- *Die Barriere wird mitskaliert.* `GetForecastEffectiveHp` multipliziert effektive Punkte einschließlich Schild mit
  einem Anteil, der aus dem **Gesundheits**verlauf ohne Schild stammt. Solange der Schild trägt, fällt die Gesundheit
  nicht, der Anteil ist 1 und nichts geschieht; der Fall „Schild vorhanden **und** Gesundheit fällt" tritt nur auf, wenn
  eine frische Barriere auf einen noch fallenden Trend trifft. Dann unterschätzt die Rechnung den Puffer, also in die
  sichere Richtung.
- *Kein Flatterschutz.* Greift die Heilung, steigt die Gesundheit, die Restzeit wird `NaN` und die Vorausschau fällt
  weg. Ein begonnener Cast wird davon nicht abgebrochen, und „heilen, bis es reicht" ist das gewollte Verhalten — eine
  Hysterese ist deshalb nicht gebaut, aber auch nicht gemessen. Abbrechen kann ihn nur
  „Stop GCD heals once the target is above the threshold" (ab Werk aus), unter den Bedingungen in Konzept
  07, „Einen Heilzauber abbrechen, den andere überflüssig gemacht haben“. Diese Einstellung wirkt seit Upstream 7.5.7.5.
  Sie fragt nicht, ob noch irgendwer eine Heilung braucht: Das bräche eine Heilung für vorhergesagte Gefahr ab, sobald
  der Trend abflacht (A332).

**`HealAheadOfDamage`, Standard an** (seine Regel vom 29.09.2026: Voreinstellung ist der im Kampf sinnvollere Wert).
Im Spiel beobachtet ist die Wirkung nicht; belegt ist sie am Heilmodell im Regelkreis und an der Nachbildung auf seinen
Mitschnitten (Anforderung R10) — statische Prüfung und Kompilierung sagen nichts darüber, ob der Tank steht. Bei ausgeschalteter Einstellung liefern die Getter der Vorausschau die Werte ohne sie; die
Nullvariante ist also eingebaut.

**Eine Größe, die angekommenen Schaden schon misst, gibt es — sie trägt den Anspruch aber nicht.** `DataCenter.DPSTaken`
misst den **tatsächlich angekommenen** Schaden, also bereits nach allen Minderungen und Mitigationen, über die letzten
fünf Sekunden (seit upstream 7.5.7.5; vorher fünf Millisekunden und damit fast immer nichts, A331). Sie misst aber die
Gruppe als Ganzes — `DamageRec` trägt kein Ziel — und sagt deshalb nicht, wem der Strom gilt; die Vorausschau braucht
die Rate je Mitglied. Sie ist Upstream-Code, und ihr einziger Leser im Baum ist die Diagnoseanzeige (gemessen
16.12.2026).

**Eine Barriere gehört in den Zähler, nicht in den Nenner.** The Blackest Night senkt die Rate nicht, es absorbiert eine
Menge: Der Strom läuft unverändert weiter, er trifft nur zuerst den Schild. Als **Faktor** der Ratenrechnung wäre sie
deshalb falsch — sie drosselt nichts.

**Sie bewertet aber sehr wohl, ob der Tank überlebt und ob genug Zeit zum Heilen bleibt**, und das ist der Punkt, an dem
sie zählt. Die Größe, um die es geht, ist die Zeit bis zum kritischen Zustand: **Puffer geteilt durch Rate**. Die
Barriere vergrößert den Puffer, sie verkleinert die Rate nicht — also Zähler, nicht Nenner. Genau daran hängt die Frage,
die eine Grenzwertregel eigentlich stellt: Nicht „ist der Zufluss hoch", sondern
„reicht die Zeit, die er mir lässt, für die Heilung, die ich brauche".

Dieselbe Trennung trägt bereits zwei bestehende Entscheidungen, und sie ist dieselbe in beide Richtungen: In der
**Heilschwelle** zählt die Barriere nicht, weil sie den Heilbedarf nicht senkt (Konzept 07,
„Abgrenzung zur Schildanrechnung“) — in der **Überlebensfrage** zählt sie, weil sie Schaden abfängt. `GetEffectiveHp`
führt sie deshalb, und die kritische Rangstufe der Heilzielwahl liest genau diese Größe (Konzept 07,
„Was Gefährdung heißt“, Zeile „Effektive Gesundheit, absolut“).

**Zähler und Nenner sind beide vorhanden.** Der Puffer einschließlich Barriere wird gelesen (`GetEffectiveHp`), die Rate
je Mitglied steht (`RecordedHP`, `GetCorrectedTTK`, A91), und die Vorausschau
(„Der Verbraucher: vorausberechnete Gesundheit statt zweiter Mechanismus“) rechnet aus beiden. Die Barriere hebt den
Puffer, aus dem die Überlebensbewertung ihre Antwort zieht.

**Die Restzeit der Barriere** ist die zweite Hälfte dieser Frage: Eine Barriere, die vor dem Treffer ausläuft, fängt
nichts ab. Vorausgerechnet wird an einer Stelle (`TankbusterForecast.BarrierAt`), und jede Frage nach einem kommenden
Treffer liest sie: der Tankbuster-Plan, die Hilfe für den Zieltank, die Vorausheilung und die Gruppenminderung. Das Spiel nennt
nur die Summe aller Barrieren, nicht den Anteil je Status; deshalb zählt sie nur, wenn auch die kürzeste bis zum Treffer
hält, sonst gar nicht.
- *Fehler und Preis* (A1522, 27 Mitschnitte): Bei 34 von 1.634 Zauberleisten auf einen Tank, 2 %, stand eine kurze
  Barriere neben einer längeren, meist Divine Caress neben Divine Benison oder Divine Benison neben Brutal Shell. Der Plan
  zählt dann die lange nicht mit und setzt bis zu eine Minderung mehr ein; gestorben wird daran nicht.
- *Verworfen:* die längste Restzeit – sie zählt eine Barriere mit, die vor dem Treffer ausläuft, und der Tank fällt; den
  Anteil je Status aus dem Anstieg beim Legen mitzuschreiben – für 14 der 34 Fälle war er messbar, und eine Minderung mehr
  in 2 % der Zauberleisten trägt keinen eigenen Speicher.

**Unter The Blackest Night ist der Zielkonflikt mit der Barrierenregel aufgelöst, durch eine Rangregel des
Auftraggebers: Heilung vor Minderung.** Seine Vorgabe zu The Blackest Night bleibt unverändert — bei einem Gruppenpull
wird während der Barriere keine Minderung gewirkt, damit der Schild möglichst immer vollständig aufgezehrt wird. Der
Träger soll den Strom also **abbekommen** und ihn zugleich **überleben**, und das geht allein über die Heilung: Jede
Minderung nimmt genau den Strom weg, der den Schild brechen soll, eine Heilung nimmt ihm nichts.

**Heilung vor Minderung gilt im selben Platz und, im Pull, als Bedingung.** Seine Vorgabe verlangt bei überschrittenem Grenzwert zuerst die Heilung und die Minderung erst, wo die
Heilung nicht reicht. In beiden Dispatch-Pfaden steht die Heilung vor der Verteidigung
(`HealAreaAbility`/`HealSingleAbility` vor `DefenseAreaAbility`/`DefenseSingleAbility`, im GCD-Pfad ebenso): Sind beide
Zustände gesetzt, gewinnt im selben Platz die Heilung. Im nächsten Platz fiele die Minderung trotzdem; dort trägt die
Bedingung. Wo sie gilt, folgt daraus, was die Abwehr öffnet:
- *Angekündigter Treffer* (Raidwide, Tankbuster): keine Bedingung an die Heilung, weil vor dem Treffer gemindert werden
  muss; ob er eine Minderung lohnt, entscheidet seine Größe („Die Antwort auf einen eingehenden Treffer“).
- *Laufender Strom*: Ihn beantwortet nur die Pull-Regel der Tanks. Große Minderung, Schutzwall, Abtausch, Reflexion und
  die mittleren Abklingzeiten warten, bis die Gesundheit beim gemessenen Verlauf innerhalb ihrer Wirkdauer unter die
  Linie fiele. Der Verlauf ist netto nach jeder Heilung; er fällt erst dann so weit, wenn die Heilung nicht reicht.
  Konstruktion, Modell und Bilanz: Konzept 09, „Die Abwehr im Pull“.
- *Kurze Minderung* (Urimpuls, Herz des Korunds, Heiliges Schiltron, The Blackest Night): ohne Bedingung. Sie ist nach 5
  bis 25 s wieder bereit (Heiliges Schiltron 5 s, The Blackest Night 15 s, Urimpuls und Herz des Korunds 25 s), soweit
  ihre Ressource reicht (50 Eidleiste, 3000 MP), und fehlt deshalb selten einem späteren Moment; gehalten kostet sie den Heiler im Modell 5 bis 6 % mehr
  GCD-Heilungen und spart keinen Toten.
- *Kein Heiler lebt*: keine Bedingung, weil keine Heilung kommt („Ohne Heiler: den eigenen Tod hinauszögern“).
Unter The Blackest Night gilt die Vorgabe strenger: keine Minderung während der Barriere (Konzept 10, „Vorgabe des
Auftraggebers“).

## Die Aussetzregeln des Sanctus (Weißmagier)

### Wozu die Aussetzbedingungen da sind

Zweck und Engpass stehen in „Antwort“: Die Heilbarkeit des Tanks hängt an der Gegnerzahl, und die Drosselung –
Verlangsamung, Betäubung durch Sanctus und was sonst zur Verfügung steht – kauft gestreckt die Zeit, in der die Gegner
sterben (Vorgabe 1 „Strecken statt stapeln“, „Antwort“). Daraus folgen die Aussetzregeln des Weißmagiers:

- **Der Einschub nach dem Sanctus**, ausgeschrieben in „Der Einschub nach dem Sanctus“.
- **Das Aussetzen bei fremder Drosselung.** Trägt bereits eine Verlangsamung (Reflexion zählt nicht, „Reflexion hält Sanctus nicht zurück“), ist die Betäubung jetzt weniger wert
  als später; sie wird aufgehoben, damit sie den Zeitraum verlängert, statt ihn zu verdoppeln.
- **Das Aussetzen, solange ein Tank The Blackest Night trägt**, ausgeschrieben in Konzept 10,
  „Die Gegenrichtung: der Weißmagier hält Sanctus zurück“: Eine Betäubung in der Barriere nimmt ihr den Strom, gegen den
  sie aufgezehrt werden soll.

**Bedingung über allem, und sie gilt für jede dieser Regeln: ausgesetzt wird nur, solange die Gegner überhaupt noch
betäubt werden können.** Ist die Betäubungskette abgearbeitet und alles im Wirkbereich immun, gibt es nichts mehr zu
strecken und nichts mehr zu sparen - dann ist das Aussetzen sinnfrei und kostet nur den Flächenzauber. Gemessen wird die
Bedingung je Regel verschieden. Beim Einschub hält Sanctus nur, wenn der eben gelandete Sanctus einen Gegner im
Wirkradius betäubt hat („Warum die Bedingung so lautet, wie sie lautet“). Beim Aussetzen bei fremder Drosselung, beim
Aussetzen für The Blackest Night und in der Barrierenregel des Dunkelritters gilt `headroom` aus `SurveyStuns`:
Mindestens ein Gegner im Wirkbereich kann noch einmal betäubt werden. Ob er gerade steht, ist dafür ohne Belang – ein
betäubter Gegner mit Rest in seiner Kette ist betäubbar, und ein Sanctus, der ihn kurz vor dem Ende seiner Betäubung
trifft, nähme genau die Anwendung weg, die gespart werden soll. Der Einschub braucht das andere Maß, weil er fragt, wie
lange die laufende Betäubung noch trägt, nicht ob es eine weitere gibt. Woran die Betäubbarkeit gemessen wird: „Was der
Kampf über die Betäubbarkeit zeigt“.

**Zweite Bedingung beim Aussetzen bei fremder Drosselung: der verbleibende Strom muss bewältigbar sein.** Der Anteil
sagt, dass gedrosselt wird - er sagt nicht, dass der Rest durchzuheilen ist. Drei Gegner bei voller Leistung trägt ein
HoT, neun laufen jeder Fähigkeit davon; dort ist die Betäubung **jetzt** mehr wert als später, gleich wie groß der
verlangsamte Anteil ist. Eine Drosselung zu strecken, die der Tank nicht lange genug überlebt, um von ihr zu haben, ist
kein Gewinn. Das ist die **Schranke** der Aussetzregel und nicht ihr Auslöser — und sie zählt nur, wo überhaupt betäubt
werden kann.

**Bewältigbar wird gemessen, nicht gesetzt.** Die Frage lautet nicht „wie viele Gegner stehen da", sondern „hält die
Gruppe“. `AnyPartyMemberFallingWithinHealWindow` beantwortet sie am Gesundheitsverlauf: Fällt ein Mitglied innerhalb der
Zeit, die ein aufgeschobener Sanctus kostet — GCD-Rest plus ein GCD —, wird nicht ausgesetzt. Fällt niemand, wird
ausgesetzt, gleich wie groß das Paket ist. Beim Einschub nach dem Sanctus fehlt die Schranke: Dort läuft die Betäubung
bis zur Landung des nächsten Sanctus ohnehin, und ein sofortiger Sanctus drosselt in dieser Zeit nichts zusätzlich.

**Warum das die Gegnerzahl schlägt, am Spielgeschehen:** Neun Gegner, die ein Heiler im Griff hat, sind genau die Lage,
in der das Strecken der Drosselung am meisten bringt — eine Schwelle auf die Gegnerleistung sperrte dort. Drei Gegner,
die den Tank umbringen, sind die Lage, in der es nichts bringt — eine solche Schwelle gäbe dort frei. Das Maß wiese in
beiden Fällen in die falsche Richtung, weil es die Gegnerseite misst statt der eigenen.

**Gefragt wird, wann die Betäubung landet, nicht wann der Zauber beginnt.** Zwischen dem Ende des Zaubers und der
Betäubung liegen gemessen 2,41 s im Median (5. bis 95. Perzentil 2,14 bis 2,93 s; 26 Mitschnitte, alle Weißmagier). Ein
Sanctus, der begonnen wird, solange Verlangsamung oder Barriere noch laufen, betäubt also erst GCD-Rest, Wirkzeit und
diese Verzögerung später. Beide Rückhaltungen vergleichen deshalb die Restzeit dessen, worauf sie warten, mit diesem
Zeitpunkt: Ein Gegner zählt als verlangsamt, wenn seine Verlangsamung die Landung überdauert, und eine Barriere hält
Sanctus nur, wenn sie die Landung überdauert. *Wirkung:* Der Flächenzauber kommt gut zwei Sekunden früher zurück, meist
einen GCD, und die Betäubung schließt an das Ende der Verlangsamung an, statt eine Lücke mit vollem Schadensstrom zu
lassen. Die Verzögerung misst `StunWatch.LandingDelay` in der laufenden Sitzung je Aktion (kürzeste Landung unter den
Zielen des letzten Zaubers); vor der ersten Messung gilt der Wert aus „Wann eine Kontrolle greift“ (2,13 s). *Preis:*
Landet eine Betäubung früher als zuletzt gemessen, fallen bis zu 0,8 s von ihr in den Rest der
Verlangsamung. In der anderen Richtung: Gemessen ist die kürzeste Landung; die übrigen Gegner des Rudels landen später (im
Median 0,53 s zwischen dem ersten und dem letzten eines Wurfs) und treffen so lange mit vollem Schadensstrom.

**Dritte Bedingung: Die Gegner müssen die Verlangsamung überleben** (A1658). Wer vorher stirbt, kann danach nicht mehr
betäubt werden; für ihn gilt die Bedingung über allem. Als verlangsamt zählt ein Gegner für
die Rückhaltung nur, wenn seine berechnete Restlebenszeit (`GetCorrectedTTK`) länger ist als der Rest der Verlangsamung,
die Betäubungssekunden, die er noch annimmt (7 s bei einem frischen, dann 3 und 1 s), und
ein GCD zusammen. Ist sie noch nicht berechenbar (die ersten drei Sekunden Schaden), zählt er nicht, und Sanctus geht hinaus.
- *Gemessen* (29 Mitschnitte, 50 Rudel ab drei Gegnern unter Abtausch, 240 Gegner, 31.12.2026): Ab Beginn der
  Verlangsamung lebt ein Gegner im Median noch 19,9 s; ein Drittel stirbt, bevor sie abläuft, nur 35 %
  leben länger als 25 s. Eine frische Kette nach 15 s Warten braucht bis etwa 24,5 s, um mehr zu verhindern als sofort begonnen.
- *Gerechnet an diesen Lebensverläufen,* betäubte Sekunden je Gegner in Sekunden vollen Schadensstroms (Betäubung in der
  Verlangsamung zählt 1/1,2; dazu der längere Pull, weil der Weißmagier beim Halten rund ein Fünftel seines
  Schadens verliert): Sanctus sofort 5,4 · immer halten 2,9 · halten mit dieser Bedingung 5,3. Lebt ein Gegner länger als 26 s, bringt das Halten 0,9 s je Gegner.
- *Im Kampf:* Ein Rudel, das unter dem Burst in 15 bis 20 s fällt, wird sofort betäubt und schlägt den Tank rund 2,5 s je Gegner weniger lang. Ein zähes Rudel wird weiter gestreckt.
- *Gegenthesen.* (1) „Es ist seine Regel.“ Ihr Zweck ist, die Betäubung für danach aufzuheben; stirbt das Rudel vorher,
  gibt es kein Danach. (2) „Die Restlebenszeit ist am Anfang eines Pulls zu lang geschätzt.“ Eingerechnet:
  Die Rechnung benutzt die nachgebildete Schätzung aus den Lebensverläufen, nicht den wahren Tod; Zuschläge von 3 bis 20
  s ändern das Ergebnis um höchstens 0,15 s. (3) „Dann halte nie.“ Im Mittel gleich gut, bei zähen Rudeln
  schlechter, und es striche seine Regel.
- *Preis:* Über alle 50 Rudel ist das Halten mit dieser Bedingung nicht besser als sofortiger Sanctus; der Gewinn bei
  zähen Rudeln gleicht die Fehlschätzungen bei den übrigen gerade aus. Die Zahlen je Restleben rechnet
  `stun_coverage.py --slow`.

*Der Deckel:* Die beiden Eckwerte stammen vom Auftraggeber (300 tragbar, 900 aussichtslos); ein Wert dazwischen ist kein
Messergebnis. Deckel und Grund, warum er bleibt: „Die Aussetzbedingung ist ein Anteil, mit Schranke“.

### Was der Kampf über die Betäubbarkeit zeigt

Die Abnahme nach jeder Anwendung zeigt das Spiel nicht als Status; „Stun Resistance" (39, 1349) ist die Dauerimmunität
bestimmter Gegner (xivapi). Sichtbar ist sie an der Meldung jedes Treffers und an der Länge der Betäubung in der
Statusliste. Gemessen an jedem Sanctus und Sanctga aller Weißmagier in 26 Mitschnitten (12.417 Treffer auf Gegner,
22.12.2026), jede Meldung trägt genau einen Eintrag zur Betäubung:

| Meldung des Spiels | Treffer | Bedeutung | Folge in `StunWatch` |
|---|---|---|---|
| Status angelegt (Effektart 14) | 3.739 | die Betäubung kommt | eine Anwendung mehr |
| Status widerstanden (55) | 8.051 | immun | immun, bis wieder eine anschlägt |
| Status ohne Wirkung (20) | 613 | eine laufende Betäubung ist länger als die neue; bei jedem dieser Treffer lief eine | nichts: Die Anwendung zählt nicht, der Gegner ist nicht immun |
| Ziel unverwundbar (7) | 14 | keine Aussage | nichts |

- **„Ohne Wirkung“ ist keine Immunität.** Nach einem solchen Treffer legte der nächste Sanctus wieder an, und zwar mit
  der Dauer, die vor ihm gegolten hätte (4 s, wirkungslos, 2 s). Läse die Regel diese Meldung als „traf, ohne zu
  betäuben“, gälte ein ganzes Rudel als immun, sobald ein zweiter Sanctus in die erste Betäubung fällt, und Sanctga wäre
  für den Rest der Verlangsamung und der Barriere frei.
- **Nach der dritten Betäubung ist Schluss.** Auf eine gelandete Betäubung von 1 s folgte in 1.579 von 1.581 Treffern
  „widerstanden“; der späteste lag 34,6 s danach. Die Kette ist damit nach drei Anwendungen aufgebraucht (4 + 2 + 1 s;
  dieselbe Summe nennt The Balance, „Die Größenordnung“), und `StunWatch.CanStillBeStunned` verneint ab der dritten,
  ohne erst einen Sanctus daran zu verlieren. Ohne diese Zählung hielte die Regel ein verlangsamtes Rudel weiter
  zurück, das nichts mehr zu sparen hat: Solange kein Sanctus fällt, meldet auch niemand die Immunität.
- **Nach 60 s zählt es von vorn** (A1547). Gezählt ab der letzten gelandeten Betäubung, gelten Zahl und Immunität danach als
  abgelaufen, sofern an diesem Gegner schon eine gelandet ist; wer noch nie eine annahm, bleibt immun. *Gemessen* (27
  Mitschnitte, 3.908 Landungen, 8.803 Widerstände): An betäubten Gegnern lag der späteste Widerstand rund 58 s nach der letzten
  Landung, danach keiner mehr; einmal landete eine nach 104,5 s wieder mit voller Länge, 46,4 s nach dem letzten Widerstand – ein
  Widerstand verlängert die Frist also nicht. Eine Gemeinschaftsquelle nennt 60 s (Square-Enix-Forum, Beitrag 1787274, nur als
  Zusammenfassung der Suche gelesen). *Im Kampf:* Ohne die Frist bliebe ein dreimal betäubter Gegner bis Kampfende gesperrt; Tiefschlag,
  Sanctga als Stopp und die Betäubungen von Blaumagier und Begleiter fielen in langen Kämpfen gegen ihn weg. *Preis:* Hält die
  Immunität doch länger, kostet das je 60 s einen vergeblichen Versuch; ein Widerstand nach Ablauf beginnt die Frist neu.
- **Zwei Anwendungen im Flug.** Kommt der zweite Treffer, bevor die erste Betäubung gelandet ist, bekommt er noch die
  volle Dauer (4 s, 4 s, dann 1 s). Die Länge richtet sich nach dem, was beim Treffer schon gelandet war; gezählt werden
  beide. Schlägt eine vierte an, solange welche der ersten drei noch im Flug sind (mehrere Weißmagier im Allianzraid),
  heißt das nicht, dass eine Immunität geendet hat: Neu gezählt wird erst, wenn drei gelandet sind oder eine Meldung die
  Immunität gezeigt hat.
- **Die Verzögerung misst nur die eigene Betäubung.** Trifft eine andere Aktion denselben Gegner, bevor die erste
  Betäubung gelandet ist – Tiefschlag des Tanks in das frisch getroffene Rudel –, sagt die Statusliste nicht, wessen
  Betäubung sie zuerst zeigt. Dieser Gegner misst dann weder die Verzögerung noch die Nummer der Anwendung; die übrigen des
  Rudels messen sie. Sonst gälte eine zu kurze Verzögerung für das ganze Rudel, und der nächste Sanctus wartete einen GCD
  zu lang.
- **Die Zählung berichtigt sich an der Länge.** Erscheint die Betäubung in der Statusliste, nennt ihre volle Länge die
  Nummer der Anwendung (Grunddauer durch Länge). Gelesen wird sie im Augenblick der Landung; die Zeit seit dem Treffer
  gehört nicht dazu, sonst käme eine Betäubung von 2 s auf 4,4 s und gälte als erste.

*Gegenprobe über dieselben Mitschnitte:* Vor jedem Treffer gefragt, ob er noch betäubt, irrt die Zählung in 998 von
12.403 Fällen; die Lesart „alles außer angelegt ist immun“ irrt in 1.926. Die falsche Immunität, die eine Rückhaltung zu
früh beendet, sinkt von 535 auf 250 Fälle – übrig bleiben Gegner, deren Immunität geendet hatte.

*Falsifikation.* (1) *Kein Defekt:* Widerlegt – von 58 eigenen Sanctga in ein mehrheitlich verlangsamtes Rudel legten 40
eine Betäubung an, von 23 unter einer Barriere 7. (2) *Die Zählung sperrt zu früh, weil die Immunität endet:* Dann hält
sie Sanctga nur nicht mehr zurück; er fällt, und schlägt er an, beginnt die Zählung neu. (3) *Ausgeliefert, und nichts
ändert sich:* Ja, solange der Deckel „Extra cap on total enemy output“ auf einem Wert steht, den jedes Rudel
überschreitet: 35 der 40 Fälle lagen über 300 („Die Aussetzbedingung ist ein Anteil, mit Schranke“). Die Spur nennt je
Rückhaltung Beginn, Ende und Grund, auch die Freigabe durch den Deckel.

### Reflexion hält Sanctus nicht zurück

Eine Regel wie bei der Verlangsamung – Sanctus wartet, solange das Rudel Reprisal trägt – gibt es nicht, weil sie im
Kampf nichts brächte:

- *Nutzen, im besten Fall:* Reprisal nimmt 10 % des Schadens. Die ganze Kette von 7 s darin kostet 0,7 s vollen
  Gegnerstrom; mehr ist durch Warten nicht zu gewinnen.
- *Preis:* Der Weißmagier trägt gemessen 18 % des Gruppenschadens im Pull (Median aus 598 Fenstern von 10 s ab einem
  Sanctga auf mindestens drei Ziele, 20 % bei fünf Zielen). Fünf Gegner, 15 s gehalten, Dia auf jeden, dann Glare, bei
  25 s Restdauer des Rudels: rund 20 % seines Schadens weniger, der Pull dauert rund 0,6 s länger [Schätzung:
  Blattpotenzen 150 je Ziel, 85 je Dia-Schlag, 350; gleichmäßiger Verlauf]. Das hebt den Gewinn auf.
- *Dazu verliert das Warten Wirkung:* Die Betäubung ist so viel wert, wie Gegner noch stehen. Fällt in den 15 s einer
  von fünf, trägt die spätere Kette 20 % weniger – doppelt so viel, wie Reprisal nimmt. Stirbt das Rudel vor dem Ende
  der Kette, verfällt der Rest ganz.
- *Gegenthese:* Dieselbe Rechnung trifft die Verlangsamung. Sie nimmt mit rund 17 % der Angriffsrate mehr als die Hälfte
  mehr als Reprisal; deshalb lohnt das Warten dort, aber nur bei Gegnern, die sie lange genug überleben („Wozu die
  Aussetzbedingungen da sind“, dritte Bedingung). Unter Reprisal reicht der Gewinn auch dann nicht.

Von 1.480 eigenen Sanctga auf mindestens drei Gegner fielen 237 in ein Rudel, das mehrheitlich Reprisal trug; 132 davon
legten eine Betäubung an. Das ist gewollt.

### Die Aussetzbedingung ist ein Anteil, mit Schranke

**Sanctus wird aufgeschoben, solange mehr als die Hälfte der Gegner im Wirkbereich verlangsamt ist
und mindestens drei von ihnen den Slow tragen.** Beide Teile sind seine Angabe, und beide haben eine
eigene Aufgabe: Der **Anteil** sagt, dass der Strom als Ganzes gedrosselt ist und nicht ein
Nachzügler; die **Mindestzahl** verhindert, dass ein Rest von zwei Gegnern den Anteil rechnerisch
erfüllt. Aufgeschoben heißt aufgeschoben, nicht aufgegeben — sobald die Bedingung nicht mehr
zutrifft, fällt Sanctus wieder.

Gezählt werden nur verlangsamte Gegner, die lange genug leben, um danach noch betäubt zu werden („Wozu die Aussetzbedingungen da sind“, dritte Bedingung).

**Gehalten wird, solange die Bedingung gilt, ohne Ersatzvorbehalt** (A178). Der gehaltene GCD fällt auf
die DoTs, solange einer fehlt, danach auf Glare. **Preis, im Kampf:** Ab drei Gegnern trifft Sanctus in Summe
mehr als Glare; jeder gehaltene GCD nach dem letzten DoT kostet diese Differenz an Schaden, und der Pull
dauert entsprechend länger. Dafür steht die Betäubung zur Verfügung, wenn die Verlangsamung abläuft — das ist
der Zweck seiner Regel. Die Schranke (ein Gruppenmitglied fällt) und der abschaltbare Deckel bleiben.
**Warum ohne Vorbehalt:** Ein Ersatzvorbehalt — ausgesetzt nur, solange Dia oder Aero noch ein Ziel ohne DoT
hat — ist beim Aussetzen nach einem DoT je Gegner verbraucht, und Sanctus fällt in die noch laufende
Verlangsamung; so seine Beobachtung vom 27.09.2026: „nach abtausch wird holy wie gewünscht ausgesetzt, bis alle
gegner gemach haben. dann setzt holy aber wieder ein" (Gemach ist der deutsche Name des Slow-Status 9). Der
Vorbehalt stammt nicht aus seiner Regel; die Streckung trägt ihn ebenfalls nicht (A231).

Umgesetzt als `WHM_Reborn.ShouldHoldHolyWhilePackSlowed` über `SurveyHostileStatus` im Wirkbereich
von Sanctus; die Mindestzahl steht als `HoldHolyMinSlowedHostiles` (Vorgabewert 3) hinter derselben
Einstellung. Streng mehr als die Hälfte: 3 von 5 hält, 3 von 6 hält nicht, 4 von 6 hält.

**Ein Anteil, keine Leistungssumme.** Die Restleistung aller Gegner im Radius gegen `AoeCount * 100` beantwortet
„lohnt sich für diesen Pull noch ein Flächenzauber", und die Antwort lautet fast immer ja: Ein Gegner mehr als
`AoeCount` trägt für sich 100, verlangsamt rund 83 (Angriffsrate durch 1,2), und hebt die Summe über die Schwelle,
gleich wie viele verlangsamt sind (fünf Gegner mit vier verlangsamten: 432 gegen 300). Als Auslöser griff sie im
Wall-to-Wall nie (C52, C59). Die Regel hat zu fragen: „wird der Strom bereits gebändigt" — ein Anteil. Die
Leistungsrechnung bleibt als **abschaltbarer Deckel** (`HoldHolyMaxHostileOutput`, Standard 0 = aus) hinter der
gemessenen Schranke (`AnyPartyMemberFallingWithinHealWindow`). `HostileOutputPercent` und `SurveyHostileOutput` messen
unverändert, was sie immer gemessen haben; ihre Faktoren stammen aus den Wirktexten, die Verlangsamung als einzige
Nicht-Minderung über die Angriffsrate umgerechnet (C57).

*Warum sie nicht ganz entfällt:* Sie ist eine gespeicherte Nutzereinstellung. Sie zu entfernen
verwürfe einen gesetzten Wert – in seiner Konfiguration vom 16.12.2026 steht 300, womit die Rückhaltung ab vier
Gegnern praktisch nie greift („Was der Kampf über die Betäubbarkeit zeigt“); das kostet nur bei zähen Rudeln, rund 0,9 s Betäubung je Gegner –, und die Rechnung selbst ist
richtig — falsch war nur, sie über die Gegnerseite entscheiden zu lassen, wo die eigene Seite die
Frage beantwortet.

**Die Betäubung bleibt aus der Bedingung heraus.** Sie wäre die stärkste Drosselung überhaupt — ein betäubter Gegner
trägt null —, aber ihre Frage ist eine zeitliche: Die Betäubung dauert länger als der Recast; ein zweiter Sanctus trifft
in sie hinein und bleibt dort wirkungslos oder verbraucht seine Anwendung vorzeitig. Eine Momentaufnahme kann das nicht
ausdrücken; sie sagt „betäubt, also nicht wirken", während die Streckung gerade **später wieder** betäuben will. Beide
Regeln stehen deshalb nebeneinander und nicht ineinander.

**Grenze der Zählung, benannt statt verschwiegen:** `SlowStatus` führt mehrere Ids, Slow+ eingeschlossen, und die
Erhebung unterscheidet sie nicht. Für eine Anteilsregel ist das ohne Belang — gezählt wird, ob ein Gegner verlangsamt
ist, nicht wie stark. Welche der Ids Abtausch setzt, nennen weder Wirktext noch Aktionsdaten; gezählt wird deshalb die
ganze Gruppe.

## Warum die Streckung richtig ist

### Die Größenordnung

Die Betäubungsressource ist je Gegner **begrenzt**, nicht laufend nachwachsend: Erste Anwendung 4 s, zweite 2 s, dritte
1 s, danach Immunität. The Balance bestätigt die Halbierung und die Summe von 7 s (White Mage Basic Guide, 02.10.2026:
„halving its duration with each application until they become temporarily immune to stun … the cumulative 7s of stun
helps mitigate a significant amount of tank damage in trash pulls"); wie lange die Immunität hält, nennt es nicht, und
die Regeln brauchen die Zahl nicht: `StunWatch` liest Anwendungen und Immunität aus dem Kampf (A272). Über 7 s kommt ein
Gegner nur, wo ein Treffer noch die Dauer der vorigen Stufe bekommt, weil deren Betäubung beim Treffer nicht gelandet
war („Zwei Anwendungen im Flug“). Die Frage lautet nicht, wie viele Zyklen man unterbringt, sondern wie man die
Anwendungen legt.

**Posten 1 — Ausnutzung der Dauern.** Ununterbrochenes Nachcasten bringt je Gegner **7,0 s**, mit dem Einschub nach dem
ersten Sanctus **7,8 s** (Herleitung: „Ein einziger Einschub genügt“).

**Posten 2 — Entzerrung gegen fremde Mitigation.** Reprisal senkt den Gegnerschaden um 10 % für 15 s (unterhalb von
Stufe 98 für 10 s), wert 1,5 betäubungsgleiche Sekunden je Gegner (unter Stufe 98: 1,0). Liegt die Betäubung darin, ist
für ihre Dauer der Reprisal-Anteil verloren: bei 7,0 s Betäubung 0,7, bei 7,8 s 0,78.

| Stufe 100 | überlappend | entzerrt |
|---|---|---|
| Betäubungsdauer genutzt | 7,0 s | 7,8 s |
| Reprisal-Anteil erhalten | 0,8 | 1,5 |
| **Summe je Gegner** | **7,8** | **9,3** |

Unter Stufe 98: 7,0 + 0,3 = 7,3 gegen 7,8 + 1,0 = 8,8.

Beide Posten sind etwa gleich schwer (0,8 und 0,7 s auf Stufe 100); den zweiten holt eine Regel nur, wenn das Warten
nichts kostet, was mehr wert ist („Reflexion hält Sanctus nicht zurück“). Modell, keine Messung; Annahmen: gleichmäßiger
Schaden, stehender Kampf, alle Werkzeuge verfügbar, Nachcasten im GCD-Takt.

### Die Gegnerzahl gibt den Ausschlag nicht

Naheliegend ist, der Einschub lohne mit steigender Gegnerzahl zunehmend. Das trifft für den absoluten Betrag zu, für die
Entscheidung nicht: **Der Preis skaliert mit derselben Zahl.** Der Betäubungsgewinn wächst linear mit der Gegnerzahl n.
Der Preis ist der Unterschied zwischen Sanctus und dem eingeschobenen Zauber, n × 150 − 350 Potenz mit Glare III (Blatt
`Action` #25860 und #25859); er wächst ebenfalls mit n, ist bei wenigen Zielen aber klein (drei Ziele: 100). Mit einem
fälligen DoT ist der Preis n × 150 abzüglich seines Werts über die Laufzeit; vorgezogen ist er nicht, denn in der Fläche
fiele er ohne den Einschub nie („Aktionen mit doppelter Wirkung“). Das Verhältnis von Gewinn zu Preis sinkt mit n gegen
einen festen Wert und kippt nirgends; die Entscheidung hängt deshalb nicht an der Gegnerzahl. Nicht mitskaliert nur der
DoT-Anteil: Ein Einzelziel-DoT bringt unabhängig von der Gegnerzahl denselben Betrag, während sein Preis mit ihr steigt.

| Posten | Nutzen skaliert mit n | Preis skaliert mit n | Folge |
|---|---|---|---|
| Betäubungsstreckung | ja | ja | gegnerzahl-neutral |
| DoT-Einschub | nein | ja | lohnt bei **wenigen** Zielen |

Die Gegnerzahl bleibt deshalb als **Untergrenze** sinnvoll — unterhalb von drei Zielen
fällt Sanctus wegen `AoeCount` ohnehin nicht, und Einzelziele sind meist
betäubungsimmun. Sie ist ein Filter, kein Gewicht.

### Vermiedener und erzeugter Schaden sind nicht verrechenbar

Die Aufgabe eines Heilers ist, Tank und Gruppe am Leben zu halten; Schaden ist
wichtig, steht aber im Rang darunter. Die beiden Größen bilden eine **Rangordnung,
keine Verrechnung**: erst Überleben sichern, dann Schaden maximieren.

Daraus folgt eine Umkehrung der Beweislast. Die gestreckte Betäubung liefert mehr Deckung als das Nachcasten im GCD-Takt
– 7,8 s gegen 7,0 s je Gegner – und ist damit in einer Rangordnung mit Schadensvermeidung an erster Stelle die richtige
Wahl, sobald sie anwendbar ist und ein Gegner länger als rund 13 s nach Beginn des ersten Sanctus lebt; bis dahin deckt
die ungestreckte Folge bis zu 0,4 s mehr. 80 % der Gegner leben länger, und über ihre gemessenen Lebensdauern gemittelt
bleiben 0,6 s Gewinn („Ein einziger Einschub genügt“). Nicht die Streckung braucht eine Rechtfertigung, sondern ihr
Unterlassen.

Zwei Einschränkungen stehen dagegen und dürfen nicht aufgelöst werden:

- **Mitigation hat keinen linearen Wert.** Sie ist folgenlos, solange niemand stirbt,
  und entscheidend, wenn sie einen Tod verhindert. Im gut gehaltenen Trash-Pull
  vermeidet die Streckung Schaden, den niemand gespürt hätte — die Rangordnung greift
  dort ins Leere, schadet aber auch nicht.
- **Schaden ist selbst eine Form der Schadensvermeidung.** Ein schneller Kill verkürzt
  den Kampf. Der Anteil des Heilers am Gruppenschaden ist allerdings klein, weshalb
  dieser Rückkopplungseffekt den Vorrang nicht umkehrt.

**Warum die Architektur das nicht von selbst löst.** Der Dispatch prüft Heilung und
Verteidigung vor dem Schadenszweig und setzt die Rangordnung damit um. Vorausschauend sind beide: Ein Heilflag
entsteht aus der vorausberechneten Gesundheit („Der Verbraucher: vorausberechnete Gesundheit statt zweiter
Mechanismus“), und die Abwehr mindert vor angekündigten Treffern. Eine Betäubung als Drosselung des Gegnerstroms hat
dagegen keinen eigenen Zweig: Sie liegt im Schadenszweig — nicht weil sie nachrangig wäre, sondern weil sie dort
mangels Alternative gelandet ist — und wird dort über die Aussetzbedingungen gesteuert.

### Grenzen der Begründung

- **Eine Bindung an eine Gegnerzahl gibt es nicht** („Die Gegnerzahl gibt den Ausschlag nicht“): Die Streckung ist
  Schutz, und Sicherheit geht vor Schaden (A231).
- **Die Übertragung auf weitere Aktionen:** im Tank- und Heilerprofil nur Abtausch, dessen Verlangsamung im Pull gelesen
  wird („Aktionen mit doppelter Wirkung“).
- **Nicht belegt ist, dass der Nutzen im Spiel eintritt.** Die Rechnung ist ein Modell.
- **Die Regel des Spiels, auf der sie steht, ist gemessen** (22.12.2026; „Was der Kampf über die Betäubbarkeit zeigt“,
  „Ein einziger Einschub genügt“): Eine kürzere neue Betäubung ersetzt eine länger laufende nicht. Der Grund in seiner
  Vorgabe, der zweite Sanctus überschriebe die laufende Betäubung, trifft so nicht zu; die Vorgabe trägt trotzdem, weil
  der zweite Sanctus einen Teil des Rudels vor der Landung der ersten Betäubung trifft und dort eine Anwendung
  verbraucht.

## Aktionen mit doppelter Wirkung


**Aktionen mit doppelter Wirkung sind nur nach einer ihrer Wirkungen eingeordnet.**
Sanctus steht im Schadenszweig; dass es betäubt, ist im Entscheidungsmodell nicht
vorhanden. Assize steht im Angriffs-oGCD (`WHM_Reborn.AttackAbility`); dass es heilt,
ebenfalls nicht. Umgekehrt kennt `GetCurrentMitigationPercent` die Wirkung von
Reprisal, aber weder Betäubung noch Verlangsamung, obwohl beide wie
Schadensreduktion wirken. Gelesen werden sie dort, wo sie eine Entscheidung ändern – in den Sanctus-Regeln des
Weißmagiers (`SurveyHostileStatus`, `StunWatch`), in der Barrierenregel des Dunkelritters und für Abtausch im Pull –,
in der Minderungsbilanz selbst nicht.

`scan16.py` nimmt jede PvE-Aktion, deren Wirktext eine Kontroll- oder Minderungswirkung auf Gegner nennt, und fragt, ob
der Baum den zugehörigen Status irgendwo liest. Im Tank- und Heilerprofil fand es im Lauf vom 10.09.2026 (A51) **eine**
Aktion, deren zweite Wirkung der Baum nicht las: **Abtausch (Arm’s Length)**, eingeordnet als Rückstoßschutz
(`CustomRotation_Ability.AntiKnockbackAbility`). Sie legt zugleich Verlangsamung +20 % auf jeden physischen Angreifer
für 15 Sekunden. Der Wirktext der Verlangsamung nennt ausdrücklich die Verzögerung der **Automatikangriffe**, aus denen
Trash-Gegner den Großteil ihres Schadens liefern — die Wirkung liegt damit in derselben Größenordnung wie Rampart.
Gelesen wird sie für den Abtausch im Pull (A194, A236). Die übrigen Treffer der Erhebung sind Aktionen aus Bozja (Lost
Paralyze III) und Eureka (die Logos-Aktionen Paralyze L und Paralyze L III, Blatt `EurekaMagiaAction`, xivapi
06.11.2026) – Inhalte, die er nicht genannt hat; sie sind erfasst statt bearbeitet (CLAUDE.md, „Nutzungsprofil").

Zweite, unabhängig belegte Fundstelle: Im Schadenszweig steht der Sanctus-Block **vor** dem DoT-Block. Ohne Einschub
griffe Sanctus, sobald `AoeCount = 3` erfüllt ist, und der DoT würde nie gesetzt — bei einem Boss mit zwei Adds liefe
nie Dia. Dass das nicht gewollt ist, zeigt der DoT selbst: `ModifyDiaPvE` (`WhiteMageRotation.cs`) setzt
`TargetStatusProvide` gegen Nachlegen und `IsRestrictedDOT` gegen ungeeignete Ziele, seit Upstream 3c6ce9ee2 dazu die
Potenzen für den DoT-Planer — alle Vorkehrungen liefen bei AoE ins Leere, weil der Zweig nicht erreicht würde. Der GCD
nach einem Sanctus fällt deshalb auf den fälligen DoT (A231, „Der Einschub nach dem Sanctus“). Das löst den Fall nur
einmal je Betäubungskette: Nach der Kette ist das Rudel immun, ein Boss meist von Beginn an, und Sanctus fällt jeden
GCD; Dia läuft auf dem Boss nach 30 s aus und wird nicht erneuert. Dafür geht der fällige DoT vor Sanctus, sobald im
Wirkradius keine Betäubung mehr landen kann und er mehr bringt als der Sanctus auf alle Getroffenen (Konzept 03,
„Fälliger DoT vor dem Flächenzauber“). Solange noch eine landen kann, geht Sanctus vor: Schutz vor Schaden.

## Der Einschub nach dem Sanctus

**Seine Vorgabe für den Einschub, ohne Ermessensspielraum:** Die Betäubung durch Sanctus hält vier Sekunden, seine
Erholzeit beträgt zweieinhalb; ein sofort folgender zweiter Sanctus fiele mitten in die laufende Betäubung und
überschriebe sie. Ein anderer Zauber dazwischen legt die zweite Betäubung ans Ende der ersten. (Was der zweite Sanctus
im Spiel bewirkt, ist gemessen: „Ein einziger Einschub genügt“.) Darüber steht seine Bedingung für jede Aussetzregel:
ausgesetzt wird nur, solange die Gegner überhaupt noch betäubt werden können (A90).

> Unmittelbar nach einem Sanctus geht der nächste GCD an einen anderen Zauber, wenn die Betäubung
> dieses Sanctus noch liefe, sobald ein jetzt begonnener zweiter Sanctus landet.

Der eingeschobene GCD fällt an den DoT, wo einer fällig ist, sonst an Glare. Weitere Bedingungen trägt die Regel nicht:
keine Gegnerzahl außer der Flächenprüfung von Sanctus selbst, keine Abwägung gegen den Schaden, keine Ausnahme für einen
nachrückenden Gegner. Sie steht hinter `StretchHolyStun`, ab Werk an: Voreinstellung ist der im Kampf sinnvollere Wert
(seine Regel vom 29.09.2026).

Die beiden anderen Aussetzregeln — Aussetzen bei fremder Drosselung (Verlangsamung) und bei der Barriere des
Dunkelritters — stehen in „Die Aussetzregeln des Sanctus (Weißmagier)“ und in Konzept 10,
„Die Gegenrichtung: der Weißmagier hält Sanctus zurück“.

### Ein einziger Einschub genügt

Sanctus und Sanctga wirken 1,5 s bei 2,5 s Erholzeit (Blatt `Action`, #139 und #25860, `Cast100ms` 15, `Recast100ms` 25;
xivapi, 16.11.2026), und die Betäubung landet erst danach. Was ein Treffer bewirkt, entscheidet das Spiel im Augenblick
des Treffers (gemessen an 961 Ketten eines einzelnen Wirkers in 28 Mitschnitten, 22.12.2026):

- *Länge:* 4 s, halbiert je Betäubung, die bis dahin gelandet ist; nach drei gelandeten ist der Gegner immun.
- *Läuft noch eine längere Betäubung,* bleibt der Treffer ohne Wirkung und verbraucht nichts. Der nächste legt wieder
  an, mit der Dauer, die vor ihm gegolten hätte.
- *Ist die vorige noch nicht gelandet,* wird die neue mit der Länge der vorigen angelegt und verbraucht eine Anwendung.
  Beide liegen fast übereinander.
- *Verzug vom Treffer bis zur Landung:* 2,14 bis 2,93 s (5. bis 95. Perzentil), Median 2,41 s. Die Streuung ist die Reihenfolge der Getroffenen, kein Zufall
  („Wann eine Kontrolle greift“): Innerhalb eines Wurfs liegen im Median 0,53 s zwischen dem ersten und dem letzten.

Diese vier Sätze sagen die Meldung von 3.238 der 3.409 Treffer dieser Ketten richtig voraus; die übrigen liegen dort, wo
Treffer und Landung fast zusammenfallen oder der Verzug in der Kette wechselte.

Nach ihnen verbraucht der sofort folgende zweite Sanctus nur bei den Gegnern etwas, deren erste Betäubung bei seinem
Treffer noch nicht gelandet ist (Verzug über 2,5 s): Ihre Kette deckt 7,0 s am Stück
und ist dann zu Ende, mit Einschub 9,0 s in vier Stücken. Bei kürzerem Verzug decken beide Folgen 7,0 s, zu denselben
Zeiten. *Gegenprobe an den Statuszeilen selbst* (29 Mitschnitte, 31.12.2026, 651 Ketten mit Einschub):
betäubt bis 8, 10, 12 und 14 s ab Beginn des ersten Wirkens 3,9, 5,1, 6,0 und 6,5 s gegen 3,9, 5,1, 6,1 und 6,9 s der
Tabelle unten; bis 20 s 7,2 statt 7,8 s, weil nicht jede Kette bis zur Immunität weitergewirkt wurde.
Sofort gefolgt wurde nur 36-mal, zu selten für einen Vergleich.

Der zweite Sanctus im GCD-Takt trifft 2,5 s nach dem ersten und damit mitten in diese Streuung: 43 % der Gegner sind
noch nicht betäubt und verlieren eine Anwendung, unter Presence of Mind (2,0 s) alle. Bei den übrigen bleibt er ohne
Wirkung; dort ist die Deckung mit und ohne Einschub in jedem Zeitfenster gleich. Je Gegner im Mittel über den gemessenen
Verzug, Zeit ab Beginn des ersten Wirkens:

| Betäubte Sekunden bis | 8 s | 10 s | 12 s | 14 s | 16 s und länger |
|---|---|---|---|---|---|
| Sanctus auf Sanctus (GCD 2,5 s) | 3,9 | 5,5 | 6,4 | 6,5 | **7,0** |
| ein Zauber dazwischen | 3,9 | 5,1 | 6,1 | 6,9 | **7,8** |

Bei GCD 2,4 s sind es 7,1 gegen 8,0 s, unter Presence of Mind (GCD 2,0 s, Wirkzeit 1,2 s) 8,0 gegen 9,0 s. Die Zahlen
stammen aus `.github/scripts/audit/stun_coverage.py` (Aufruf mit GCD und Wirkzeit), das die Regel GCD für GCD simuliert
und einen Selbsttest an Folgen aus den Mitschnitten trägt.

Ob der spätere Gewinn ankommt, hängt an der Lebensdauer. Gemessen an 1.396 gefallenen Gegnern aus Rudeln ab drei Zielen:
Ab dem Beginn des ersten Sanctus leben sie im Median 23 s, 80 % länger als 13 s. Bis zum Fall jedes einzelnen gerechnet,
bringt der Einschub 6,9 statt 6,3 s (GCD 2,5 s), 7,15 statt 6,45 s (2,4 s) und 7,4 statt 7,2 s (Presence of Mind).

Nach der zweiten Anwendung (2 s) landet der nächste Sanctus ohnehin erst nach deren Ende; ein Einschub dort kostet einen
GCD und bringt nichts. *Preis des einen Einschubs:* ein Sanctus gegen einen Glare oder den fälligen DoT, bei drei Zielen
100 Potenz, bei sechs 550, einmal je Kette.

*Gegenthesen.* (1) „Der Grund der Vorgabe ist widerlegt, also entfällt sie.“ Der Grund ja, der Nutzen nicht: Er kommt
bei 43 % der Gegner und unter Presence of Mind bei allen, über die gemessenen Lebensdauern gemittelt. (2) „Dann halte
Sanctus nur, wo er vor der Landung träfe.“ Das liefe auf dieselbe Regel hinaus: In einem Rudel ist fast immer ein Gegner
dabei, dessen Betäubung noch nicht gelandet ist, und ob einer dabei ist, zeigt erst die Landung, die nach der
Entscheidung kommt. (3) „Frühe Betäubung ist mehr wert, weil dann noch alle leben.“ Eingerechnet: Die Lebensdauern
zählen jeden Gegner nur bis zu seinem Fall.

### Warum die Bedingung so lautet, wie sie lautet

**Nach dem Sanctus, nicht nach irgendeiner Betäubung.** Seine Vorgabe spricht von zwei Sanctus und einem Zauber
dazwischen; die Regel fragt deshalb `IsLastGCD` nach Sanctus. Nach dem eingeschobenen Zauber geht der nächste Sanctus
hinaus, gleich was läuft. Eine Betäubung durch den Tank (Low Blow auf einem Gegner) startet den Einschub damit nicht.
Sie verlängert ihn auch nicht: Gemessen werden nur Gegner, auf denen die Betäubung des zuletzt gelandeten Sanctus noch
aussteht oder läuft (`StunWatch.StunLeftBy`), und nur diese Betäubung. Eine fremde, die länger dauert (Tiefschlag 5 s),
hielte Sanctus sonst einen GCD, obwohl die eigene Betäubung des Rudels vorher endet, und das Rudel stünde bis zu einen
GCD länger unbetäubt. Trifft der nächste Sanctus in die fremde, bleibt er bei diesem einen Gegner ohne Wirkung und
verbraucht nichts („Ein einziger Einschub genügt“). Die Betäubung eines zweiten Weißmagiers zählt mit, weil sie dasselbe
Rudel hält.

**Gegen die Landung, nicht gegen null.** Die Restzeit der Betäubung wird mit der Zeit verglichen, bis die Betäubung
eines jetzt begonnenen Sanctus landet: Rest des GCD plus Wirkzeit (`GetCastTime`, angepasst, also mit Presence of Mind)
plus die gemessene Verzögerung (`StunWatch.LandingDelay`). Gemessen wird die längste, die ein Sanctus im Wirkradius
gelegt hat.

**Die Betäubung, die noch nicht in der Statusliste steht.** Zwischen der Landung eines Sanctus und dem nächsten freien
GCD liegt nur eine Sekunde (Erholzeit 2,5 s weniger Wirkzeit 1,5 s), unter Presence of Mind 0,8 s; kommt die Statusliste
der Gegner verzögert, steht seine Betäubung dann womöglich noch nicht darin. Die Effektmeldung des Sanctus sagt aber
schon, wen er betäubt hat: `StunWatch` zählt je Gegner die Anwendungen und rechnet die gerade gelandete mit der Dauer
aus dem Wirktext (`DefensiveValues.DurationOf`, Sanctus 4 s), halbiert je gelandeter Anwendung („Die Größenordnung“),
und mit der gemessenen Zeit bis zur Landung. Sobald die Betäubung in der Statusliste steht, gilt deren Restzeit
(„Was der Kampf über die Betäubbarkeit zeigt“). Die Verzögerung steht auf beiden Seiten des Vergleichs: Auch der
nächste Sanctus betäubt erst so viel später.

**Seine Bedingung über allem.** Hat der eben gelandete Sanctus im Radius niemanden betäubt, gibt es nichts zu strecken;
Sanctus geht hinaus (A272). Grund: Gälte ein Gegner ohne Betäubung und ohne Resistenzstatus als frisch und bekäme eine
volle Anwendung zugerechnet, hielte die Regel auch Rudel fest, die nicht mehr betäubt werden können, weil das Spiel die
Abnahme nicht als Status zeigt – in seinem Protokoll vom 04.–10.10.2026 waren das 134 von 180 Wahlen nach einem Sanctus.

**Über den Wirkradius, nicht über die Jobreichweite.** Gemessen wird im Wirkradius der Aktion
(`HolyIiiPvE.Info.EffectRange`), nicht in `DataCenter.JobRange` — für einen Heiler sind das 25 Yalms
Angriffsreichweite. Über die Jobreichweite gemessen hätten ferne, nie betäubte Gegner als frisch
gegolten.

**Über eine Statusgruppe, nicht über eine einzelne Id.** Die Spieldaten führen `Stun` und weitere Varianten mit
Zahlensuffix; welche davon Sanctus anlegt, ist offline nicht bestimmbar. `StatusHelper.StunStatus` fasst sie nach dem im
Projekt etablierten Muster zusammen.

**Ausgeschlossen, weil sie seine Vorgabe einschränken** (A231):
- *Ersatzgarantie* — Sanctus nur ausgesetzt, wenn ein DoT den GCD übernimmt (A19: „Glare wäre ein
  reiner Verlust"). Seine Vorgabe sagt „ein anderer Zauber"; Glare ist einer.
- *Ausnahme für einen unbetäubten, noch betäubbaren Gegner im Radius* — die Annahme, dass ein
  Neuzugang die volle Dauer sofort bekommen soll. Sie höbe die Streckung im gestaffelten Pull fast
  immer auf.
- *Mindestzahl `StretchHolyMinHostiles`* für die Streckung — Sanctus prüft seine Zielzahl selbst. Die Einstellung gilt
  nur für das Aussetzen bei der Barriere des Dunkelritters.

**Gegen die Landung statt gegen einen GCD.** Die Bedingung „Restzeit der Betäubung > ein GCD“ liefert mit Wirkzeit 1,5 s
und Erholzeit 2,5 s ebenfalls einen Einschub an derselben Stelle. Gefragt wird gegen die Landung, weil das die Frage
seiner Vorgabe ist und unter jeder Wirkzeit stimmt, auch unter Presence of Mind.


Anlass war seine Beobachtung vom 29.09.2026: Der zweite Sanctus fiel sofort, statt die Betäubung auslaufen zu lassen.


## Vorhandene Bausteine

Die Regeln dieses Konzepts nutzen diese Bausteine:

| Baustein | Fundstelle | Zustand |
|---|---|---|
| Mitigationsmessung: Gegner-Debuffs und Party-Buffs, verrechnet zu einem Schadensfaktor | `CustomRotation.GetCurrentMitigationPercent` | Gelesen nur zur Anzeige (`MainWindow_Debug`, gemessen 16.12.2026) |
| Betäubung und Verlangsamung als Statuseffekte | `StatusHelper.StunStatus`, `.SlowStatus`, `StatusID.ArmsLength` | In Betrieb; Immunität und Abnahme der Betäubung: „Wozu die Aussetzbedingungen da sind“. Ob es eine Abnahme der Verlangsamung gibt und ob sie sichtbar ist, ist unbelegt |
| Statusabfragen mit Restzeit und Stapelzahl | `StatusHelper.HasStatus`, `.StatusTime`, `.StatusStack` | In Betrieb |
| Vorhersagefenster aus der BossModReborn-Timeline | `Configs.BMRRaidwideMitWindow` und Geschwister, ausgewertet in `StateUpdater` | In Betrieb |
| Zentralisierte Nachzieh-Regel für Gegner-Debuffs | `CustomRotation.ShouldSustainMitigationDebuff` | In Betrieb, aufgerufen aus den Standardrotationen der Tanks und Nahkämpfer, aus `NinjaRotation` und zentral für Addle (`CustomRotation_OtherInfo.HitResponse.cs`; gemessen 16.12.2026) — Beleg, dass eine gemeinsame Regel über viele Jobs trägt |
| Gegnerzahl-Schwelle als etabliertes Muster | `Configs.MitigationSustainHostileCount` gegen `NumberOfHostilesInRange` | In Betrieb |
| Trennung von Mitigation und Schaden im Dispatch | `CustomRotation_GCD.cs`, Reihenfolge in Konzept 03, „B · Die Slot-Kette (identisch für jeden Job)“: Heilung, dann Abwehr, `GeneralGCD` zuletzt | In Betrieb |

## Ausgeschlossen

**Nullvariante.** Ausgeschlossen: Ein Teil des Rudels verlöre weiter eine Anwendung (7,0 statt 7,8 s je Gegner), und der
DoT bliebe in der Fläche unerreichbar.

**Je Rotation einzeln umsetzen.** Ausgeschlossen: Verstößt gegen die
Defektklassen-Regel; dasselbe Muster altert je Datei getrennt.

**Zentrale Auslösung — ein gemeinsamer Trigger, der Mitigation anfordert.**
Ausgeschlossen am belegten Rückbau in diesem Fork: `HasHostileCountAoeMitigation`
setzte `AutoStatus.DefenseArea` und öffnete damit die gesamte Defensivkette statt der
einen gemeinten Zeile. Ausschlaggebend ist das Ausfallverhalten — eine Bremse, die
nicht greift, führt zum heutigen Verhalten zurück; ein Öffner, der fälschlich feuert,
löst die ganze Kette aus.

**Den DoT-Block vor den Sanctus-Block ziehen.** Ausgeschlossen, weil dann der **erste** Stun einen GCD später fiele —
eine Verzögerung der Schadensvermeidung zugunsten von Schaden, also die Umkehrung des Vorrangs, der dieses Konzept
trägt. Zusätzlich wäre die Verschiebung der teuerste Teil im Upstream-Merge. Der Sanctus-Block bleibt, wo er ist, und
bekommt eine Aussetzbedingung; der vorhandene DoT-Block darunter fängt den freigewordenen GCD auf. Ausgeschlossen ist
nur das unbedingte Vorziehen; ein DoT vor Sanctus, solange keine Betäubung mehr landen kann, verzögert keine („Aktionen
mit doppelter Wirkung“). Der Merge-Aufwand bleibt damit bei den Optionen und der Aussetzbedingung in `WHM_Reborn.cs`
(„Betroffene“, Upstream-Pflege).

**Sanctus in den Verteidigungszweig verschieben.** Ausgeschlossen aus demselben
Grund: durch die Aussetzbedingung überflüssig.

**Ein Vorbehalt an der Aussetzbedingung für einen kritischen Gesundheitsstand oder einen Raidwide aus
BossModReborn.** Ausgeschlossen, weil beide vor nichts schützen: Der Dispatcher ruft sämtliche Heil- und
Verteidigungszweige **vor** `GeneralGCD` auf, ein kritischer Gruppenzustand erreicht diesen Code also gar nicht; und
ein vorhergesagter Raidwide kommt vom Boss, nicht von den betäubbaren Trash-Gegnern. Gebaut ist dagegen die Schranke am
Gesundheitsverlauf (`AnyPartyMemberFallingWithinHealWindow`, „Wozu die Aussetzbedingungen da sind“): Ein Mitglied,
dessen Verlauf fällt, ohne dass eine Heilung fällt – Vorausschau abgeschaltet, keine Heilung bereit –, erreicht
`GeneralGCD`, und die Schranke gibt Sanctus beim verlangsamten Rudel dann frei.

## Prüfmittel

### Selbstprüfung zur Laufzeit statt Ablesung

**Verworfen ist eine Ablesung durch ihn** (seine Vorgabe:
„entscheidung immer im spiel, nicht retroperspektive auswertung“): Kennzahlen je Pull (erlittener Schadensanteil,
genutzte Betäubungsdauer, Überlappungsanteil, DoT-Laufzeit) und eine Versuchsanordnung mit der Option abwechselnd an und
aus warten auf seine Ablesung und machen ihn zum Teil des Regelkreises. Was die Regeln dieses Konzepts zur Laufzeit
selbst prüft: die Vorausschau gegen ihren eigenen Fehler (`ScoreTtkForecast`), beide Zurückhaltungen bei kleinem Cast an
dem, was landet („Die Zurückhaltung muss sich selbst bewerten“). `AreaMitigationSkipped` zeigt nur, was die Flächenabwehr
verworfen hat, und korrigiert sich nicht; `DefenseTrace.log` nennt je Entscheidung nach einem Sanctus den Grund mit Restzeit und Landezeit, für den Fall, dass ein
Defekt nur zur Laufzeit zu finden ist.

### Statische Prüfung

| Ebene | Möglich |
|---|---|
| Statisch | `stun_coverage.py` simuliert die Regel GCD für GCD und trägt seinen Selbsttest; für die Übertragung findet `scan16.py` Aktionen, deren Kontroll- oder Minderungswirkung auf Gegner der Baum nicht liest |
| Kompilierung | Pre-Push-Gate |

**Modell der Drosselungen:** `searing_light_coverage.py` (Konzept 12, „Abdeckung in Sekunden, ein bis fünf Beschwörer“)
trägt hier nicht: Es kennt genau eine Aktion (Dauer und Wiederholzeit sind Konstanten) und überschreibt statt zu
stapeln; die Drosselungen dieses Konzepts sind ungleich lang und stapeln multiplikativ, und „Strecken statt stapeln“ ist
die Vorgabe, deren Vergleich mit dem Stapeln ein Modell ohne Stapeln nicht führen kann. Übertragbar ist die
Zeitschritt-Simulation mit Quellen, Dauer, Wiederholzeit und Zündregel, wenn Quellenliste und Stapelverhalten Parameter
werden.





## Betroffene

**Endnutzer.** Beim Weißmagier fällt Sanctus seltener hintereinander: Die Betäubung deckt
nach dem Modell 7,8 statt 7,0 Sekunden je Pull („Ein einziger Einschub genügt“), und während einer fremden Verlangsamung hält er den
Flächenzauber zurück; die frei werdenden GCDs gehen an DoTs oder Glare. Spürbar im großen
Flächenpull; im Einzelzielkampf fällt Sanctus nicht (eigene Zielzahl der Aktion).

**Autoren abgeleiteter Rotationen.** Die Regeln dieses Konzepts ergänzen die öffentliche Oberfläche von
`RotationSolver.Engine`, `RotationSolver.Configuration` und den Basisklassen unter `RotationSolver.Rotations` additiv;
keine Signatur bricht. Wer die zusätzlichen Prüfungen nicht aufruft, merkt nichts.

**Upstream-Pflege.** In Upstreams Dateien stehen nur die Optionen und die Aussetzbedingung vor dem Sanctus-Block
(`WHM_Reborn.cs`); die Regeln selbst liegen in Teildateien des Forks (`WHM_Reborn.Universal.cs` mit der Streckung der
Betäubung, `WHM_Reborn.HitResponse.cs` mit der Rückhaltung unter Verlangsamung und für die Barriere,
`WhiteMageRotation.HitResponse.cs`, `CustomRotation_OtherInfo.Universal.cs`) und in `StunWatch` (gemessen 19.12.2026).
Kein Block wandert.

## Offene Punkte

Sie stehen in `TODO.md`, je Eintrag am Ende mit „Konzept 08“.
