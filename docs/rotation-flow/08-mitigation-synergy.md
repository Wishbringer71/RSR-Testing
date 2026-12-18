# 08 · Synergie von Schadensvermeidung und Schadenserzeugung

**Leitfrage:** Womit wird auf einen eingehenden Treffer geantwortet — Heilung, Barriere oder Minderung?

Das Dokument gibt den geltenden Stand; die Prüfhistorie steht in `AUDIT_LOG.md` (A20 und folgende).

## Antwort

**Zweck der Aussetzregeln des Sanctus ist die Heilbarkeit des Tanks im Rudel, und der Engpass ist die Gegnerzahl**
(seine Angabe, A90): Bei drei Gegnern traegt ein HoT; bei neun laeuft der Strom jeder Faehigkeit davon. Gemessen wird
der Strom am Gesundheitsverlauf der Gruppe, nicht an der Zahl: Drei starke Gegner können den Tank töten, neun schwache
nicht (Abschnitt „Wozu die Aussetzbedingungen da sind“); seine Eckwerte sind Gegnerleistungen (300 mit einem HoT
tragbar, 900 aussichtslos). Der eingehende
Schaden **einschliesslich Schadensreduktion und Mitigation** soll deshalb zu jedem Zeitpunkt
bestimmte Grenzwerte nicht ueberschreiten — und entscheidend ist nicht, wie **stark** gedrosselt
wird, sondern wie **lange**: Die Drosselung kauft die Zeit, in der der eigene Schaden die Gegnerzahl
senkt.

**Fuenf Vorgaben des Auftraggebers ordnen alles Weitere, und sie gelten zusammen:**

1. **Strecken statt stapeln.** Faellt alles zugleich, ist die Drosselung nach Sekunden verbraucht und
   der volle Strom trifft eine unveraendert grosse Gruppe.
2. **Heilung vor Minderung.** Wo der Strom zu gross wird, ist zuerst zu heilen. Gemindert wird, wo
   die Heilung nicht reicht.
3. **Die Barriere zaehlt im Zaehler, nicht im Nenner.** Sie drosselt nichts, bewertet aber, ob der
   Traeger ueberlebt und ob genug Zeit zum Heilen bleibt.
4. **Ausgesetzt wird nur bei Stunbarkeit.** Ist die Betäubungskette abgearbeitet und alles im Wirkbereich
   immun, gibt es nichts zu strecken und nichts zu sparen; dann kostet das Aussetzen nur den Flaechenzauber
   (A90). Eine laufende Betäubung ist dagegen der Grund der Streckung: Ein Sanctus, der in sie fällt,
   überschreibt sie.
5. **Das Mittel wird nach der Groesse des Treffers gewaehlt, nicht nach seiner Verfuegbarkeit.**
   Gesucht ist Deckung: Der Anteil des Mittels soll den Anteil des Treffers erreichen, nicht
   uebertreffen. Reicht die Gesundheit des schwaechsten Mitglieds nicht, geht Heilung vor; reicht
   auch die volle Gesundheit nicht, kommen Barriere und Minderung zusaetzlich. Ausgeschrieben im
   Abschnitt darunter.

**Gewaehlt ist eine zentrale Bremse bei dezentraler Ausloesung:** Die vorhandenen Ausloeser bleiben,
hinzu kommt eine Pruefung, die *zurueckhaelt*. Faellt sie aus, verhaelt sich RSR wie ohne sie.

**Gemessen werden die Gegnerseite (Betäubung samt Abnahme und Immunität, Verlangsamung) und der Gesundheitsverlauf je
Gruppenmitglied.** Die persoenlichen Minderungen des Tanks gehen in die Vorausschau nicht als Tabelle ein, sondern
ueber diesen Verlauf: Er ist bereits netto und braucht keine Liste.
Die Schaetzung daraus ist **praeventiv** — bei 90 % Gesundheit und einem Verlust von rund 11 % je
Sekunde meldet sie den Tod acht Sekunden im Voraus — und sie **korrigiert sich selbst**, indem sie ihre eigene Vorhersage jede Sekunde gegen den
tatsaechlichen Verlauf haelt. Ein externer Beobachter ist dafuer nicht noetig; die Regeln, die darauf aufsetzen,
erben die Selbstkorrektur.

| Baustein | Stand |
|---|---|
| Messung: `SurveyStuns`, `SurveyHostileStatus`, `StatusHelper.StunStatus` und `SlowStatus` | umgesetzt in `CustomRotation_OtherInfo` und `StatusHelper` |
| Aussetzbedingung aus dem **Betaeubungsgrund**, hinter `StretchHolyStun` (Standard an) | umgesetzt (`WHM_Reborn.ShouldStretchHolyStun`) |
| Aussetzbedingung aus dem **Mitigationsgrund** — eine fremde Minderung traegt bereits | umgesetzt (`WHM_Reborn.ShouldHoldHolyWhilePackSlowed`, Standard an) |
| **Stunbarkeit** als Bedingung ueber allen drei Aussetzregeln | umgesetzt (`headroom` aus `SurveyStuns`; bei der Streckung laufende oder frische Betaeubung aus `WHM_Reborn.LongestStunInRadius`) |
| Aussetzbedingung als **Anteil** der verlangsamten Gegner, mit Mindestzahl | umgesetzt (`HoldHolyMinSlowedHostiles`, Standard 3) |
| **Schranke** der Aussetzregel: der Rest muss bewaeltigbar sein | umgesetzt und **gemessen statt gesetzt**: `AnyPartyMemberFallingWithinHealWindow`; `HoldHolyMaxHostileOutput` bleibt als optionaler Deckel, Standard 0 = aus |
| **Schadensrate je Gruppenmitglied**, netto nach allem | umgesetzt: die Gruppe steht in `RecordedHP`, `GetTTK` antwortet fuer sie |
| **Selbstkorrektur** der Schaetzung gegen ihren eigenen Fehler | umgesetzt (`ScoreTtkForecast`, `GetCorrectedTTK`) |
| **Vorausschau** als Ersatzgroesse an allen Heilentscheidungen | umgesetzt (`GetForecastSurvivingShare` und die drei davon abgeleiteten Getter), hinter `HealAheadOfDamage`, Standard an |
| Vorausschau auch in der **Flaechenheilung** | umgesetzt (A182): die Flaechenschwellen lesen eigene vorausberechnete Gruppenwerte (`DataCenter.ComputeForecastAreaStats`); `PartyMembersAverHP` und Geschwister bleiben unveraendert, weil sie viele Leser ausserhalb der Heilkette haben („Der Verbraucher: vorausberechnete Gesundheit statt zweiter Mechanismus“). Die Heilschwellen der Standardrotationen auf den Gruppendurchschnitt (Horoscope, Lady of Crowns, Holos, Pneuma, Fey Blessing und Indomitability des Gelehrten, Recitation mit Indomitability) lesen `PartyMembersForecastAverHP`, die Füllheilung („When the lowest party HP is below") das vorausberechnete Minimum und die vorausberechnete Streuung (A358) |
| Minderungen des Tanks **rechnerisch** erfassen (Vorausschau vor dem ersten Treffer) | nicht nötig (A340): Vor dem ersten Treffer gibt es keine Rate, die eine Minderung skalieren könnte; einen angekündigten, gemessenen Treffer sagt der gemessene Anteil voraus (Abschnitt „Was ein Baustein mehrfach trägt“) |
| **Derselbe Satz je Aktion traegt zwei Zwecke**: die Vorausschau in der Zeile darueber **und** die Wahl des Mittels nach Treffergroesse (Vorgabe 5) | Saetze erzeugt (`generate_defensive_values.py`); die Wahl nach Treffergroesse ist fuer Flaechen zurueckgebaut, weil kein Job zwei Barrieren zur Wahl haelt (A118, „Eine Auswahlregel für Flächen gibt es deshalb nicht“); fuer Tankbuster traegt sie der Tankbuster-Plan (Konzept 09) |
| Restzeit der Barriere (`HasSurvivingShield` misst die kuerzeste statt der laengsten) | offen, `TODO.md`, „`HasSurvivingShield` misst die kürzeste Schildrestzeit“ |
| Erhebung der uebrigen Doppelnutzen-Aktionen | umgesetzt als `scan16.py`; ein Fund im Tank-/Heilerprofil (Abtausch) |
| Abtausch auch **als** Minderungswerkzeug wirken | umgesetzt (A194, A236): Abtausch im Pull fuer seine Verlangsamung, nicht vor einem angekuendigten Rueckstoss (A212, A219), nicht auf einen Boss |
| Wirksamkeitsmessung im Spiel | ersetzt durch die Selbstkorrektur der Vorausschau (`ScoreTtkForecast`); keine Ablesung als Aufgabe an ihn |
| **Sonde der Flächenbewertung**: `DataCenter.AreaMitigationSkipped` nennt je Aktions-Id, wo die Bewertung eine Minderung verworfen hat (Listenverwaltung) | in Betrieb |
| **Ein gegnerisches Wirken stoppen** (seine Vorgaben 18.10.2026, 23.10.2026 und 27.10.2026): Heiler und Magier stoppen das Wirken eines Gegners, der kein Boss ist – beim Weißmagier mit Sanctga, sonst mit Schlaf –, und speichern, was sie dabei lernen | umgesetzt (A329, A334, A427), experimentell, ab Werk an; Abschnitt „Ein gegnerisches Wirken stoppen" |
| **Schaden über Zeit: HoT gegen DoT** (sein Vorschlag vom 27.10.2026): ein GCD-HoT, sobald der gemessene DoT das Mitglied bis zu seinem Ende unter die Schwelle drückt; Gruppen-HoT ab zwei solchen Mitgliedern | gebaut als H1 mit Lernen, Option ab Werk an, im Spiel nicht beobachtet (A428–A432); Abschnitt „Schaden über Zeit: HoT gegen DoT" |

## Die Antwort auf einen eingehenden Treffer

**Dieser Abschnitt ist der Knoten zwischen vier Konzepten, und die Zustaendigkeiten sind getrennt:**

| Frage | Konzept |
|---|---|
| Wie gross ist der eingehende Treffer? | `13-aoe-damage-classification.md` — Messung je Aktion, Anteil am schwaechsten Mitglied |
| Welches Mittel antwortet darauf, und in welcher Reihenfolge? | **hier**, Vorgabe 5 und die Tabelle unten |
| Wer wird geheilt, wenn geheilt wird? | `07-heal-target-priority.md` — Gefaehrdung vor Rolle, Rolle vor Prozentsatz |
| Wann darf der Tank ein eigenes Mittel zuruecknehmen? | `09-tank-selfprotection.md` — lexikographische Rangordnung, Ueberleben zuerst |
| Wann ist die grosse Barriere das richtige Mittel? | `10-drk-blackest-night.md` — sie ist zugleich der Maszstab fuer „gross" |

**Heilung, Barriere und Minderung sind drei Antworten auf dieselbe Frage, und die Groesse des
Treffers entscheidet, welche davon richtig ist.** Bezugsgroesse ist das schwaechste Gruppenmitglied —
bei gleichem absolutem Schaden traegt der Spieler mit der geringsten Maximalgesundheit den hoechsten
Anteil, und genau diesen Anteil legt `13-aoe-damage-classification.md` je Aktion ab.

**Vorgabe des Auftraggebers, woertlich:** „wenn schaden nur 10% auf spieler mit geringster maxhp
verursacht, dann reicht ein schild, was 10% blockiert. oder sogar weniger bis kein schild. wenn ein
schaden 70% verursacht von maxhp des geringsten spielers, dann sollte das schild moeglichst hoch
sein, optimal 70%." Und die Ausnahme: „die aktuelle hp liegt unter dem schadenswert. dann waere aber
eine heilung sinnvoll bis max maxhp. wenn dann die hp unter dem schadenswert liegt, sollte
zusaetzlich geschildet werden. bzw. der schadensoutput reduziert."

| Lage des schwaechsten Mitglieds | Antwort |
|---|---|
| Treffer kleiner als die **aktuelle** Gesundheit | Deckung in Hoehe des Treffers; bei kleinen Werten auch gar keine |
| Treffer erreicht die aktuelle, bleibt unter der maximalen | **zuerst heilen**, Ziel ist die Maximalgesundheit — danach wieder Deckung |
| Treffer uebersteigt auch die maximale Gesundheit | Heilung allein rettet nicht: Barriere **und** Minderung zusaetzlich, bis der Rest darunter liegt |

**Zeile drei steht im Code über die allgemeine Schranke (A159):** Jede Rückhaltung weicht, sobald der
gemessene angekündigte Treffer ein ungeschütztes Mitglied in Gefährdungsklasse 1 brächte, und ein Treffer über
der Maximalgesundheit tut das immer. Die offene Abwehrkette gibt dann in jedem Einschiebeplatz das nächste
bereite Mittel aus, Barriere und Minderung nebeneinander; die Stapelsperren (Streckung des Weißmagiers,
Burst von Dunkelritter und Revolverklinge) sind genau die Rückhaltungen, die dort weichen. Die Schranke greift
früher als Zeile drei (schon an `HealthForDyingTanks`, nicht erst an null), also in der sicheren Richtung (A283).

**Das ist Vorgabe 2 dieses Konzepts, zu Ende gedacht.** „Heilung vor Minderung" allein sagt nur die
Reihenfolge; die Tabelle sagt, **woran** sich entscheidet, ob der Fall ueberhaupt eintritt. Und sie
loest die dritte Vorgabe ein: Die Barriere steht im Zaehler, also addiert sie sich in Zeile drei zur
Minderung, statt mit ihr zu konkurrieren.

**Der Wert je Abwehraktion liegt vor.** `generate_defensive_values.py` liest ihn aus den Wirktexten
in `ActionId.resx` und `DutyAction.resx` und erzeugt `RotationSolver/Engine/Data/DefensiveValues.g.cs`;
die CI stellt die erzeugte Datei gegen die Wirktexte. Drei Formen, bewusst getrennt gehalten, weil
sie **nicht** dasselbe bedeuten:

| Form | Wirktext | Was sie im Kampf tut |
|---|---|---|
| Minderung am Traeger | „Reduces damage taken by 20%" (Rampart) | nimmt einen Anteil **des Treffers**, skaliert also mit ihm |
| Minderung am Gegner | „physical damage dealt by 5% and magic damage dealt by 10%" (Addle) | dasselbe ueber den Angreifer, und **je Schadensart verschieden** |
| Barriere | „absorbs damage totaling 20% of your maximum HP" (Schimmerschild) | absorbiert feste Punkte; gegen einen kleinen Treffer bleibt der Rest für weitere Treffer in der Wirkdauer stehen und verfaellt erst mit ihr, gegen einen grossen ist sie aufgebraucht |

**Stufe 1 der Vorgabe — die Deckung nach Treffergroesse waehlen — ist fuer Tankbuster gebaut, fuer
Flaechen nicht.** Fuer einen gewirkten, gemessenen Tankbuster waehlt der Tankbuster-Plan das billigste
Buendel eigener Minderungen, das den Treffer uebersteht, und haelt den Rest zurueck (Konzept 09, „Gemessener
Tankbuster: das geringste Mittel“): Ein starkes Mittel auf einem kleinen Treffer fehlt mit seiner Abklingzeit
dem grossen. Fuer Flaechen ist eine Auswahl ohne Gegenstand, und der Grund ist ein Messergebnis, keine
Kostenfrage: Sie setzt voraus, dass ein Job mehrere Mittel derselben Art zur Wahl hat. Gemessen an den
Wirktexten trifft das nirgends zu:

- **Minderungen kennen je Treffer kein „zu gross".** Sie nehmen einen Anteil des Treffers, es bleibt nichts
  uebrig, und 30 % eines kleinen Treffers sind klein. Zu gross sein kann nur ihre Abklingzeit; bei Flaechen
  schuetzen sie die Streckung und „Skip mitigation for small area casts". Die Vorgabe „ein Schild, das 10 %
  blockiert" ist eine Aussage ueber **Barrieren**.
- **Barrieren mit ausgeschriebenem Anteil der Maximalgesundheit** haelt jeder Job hoechstens eine zur Wahl:
  Paladin (Heiliger Quell, 10 %), Krieger (Abschütteln, 15 % plus 2 % je aufgeloestem Status), Dunkelritter
  (The Blackest Night, 25 %), Ninja (Shade Shift, 20 %), Schnitter (Arcane Crest, 10 %), Schwarzmagier
  (Manaward, 30 %), Beschwoerer (Schimmerschild, 20 %), Taenzer (Improvised Finish, 5 bis 10 % nach Stapeln;
  xivapi v2, 17.12.2026). Der Pictomancer haelt zwei, aber Tempera Grassa **entfernt** Tempera Coat („Removes
  Tempera Coat to create a barrier…") — eine Umwandlung, keine Alternative. Dazu kommen Bozja-Aktionen
  ausserhalb des Nutzungsprofils.

**Eine Auswahlregel für Flächen gibt es deshalb nicht** (gebaut und zurueckgebaut, A118): Sie haette im ganzen
Baum nie gegriffen.

**Was stattdessen wirkt, ist Stufe 2 — und sie schliesst eine Luecke, die dieses Konzept ohnehin
fuehrt.** Siehe „Heilung vor dem angekündigten Treffer".

## Die Abwehrsperren (E1): allgemeine Schranke, Sonderregeln je Job

**Sachstand (A159), nach seiner Vorgabe „universell zuerst": Jede strategische Rückhaltung einer
Abwehraktion weicht, sobald die Gruppe in Gefahr ist. Das ist eine Regel für alle Jobs; welche
Rückhaltung ein Job überhaupt kennt, bleibt seine Sonderregel.** Gebaut in
`CustomRotation_DefenseHold` (`HoldAreaDefense`, `HoldSingleDefense`, `AreaDefenseStretched`,
`SingleDefenseStretched`).

### Die Stufen

| Stufe | Regel | Warum hier |
|---|---|---|
| alle | **Schranke:** Eine Rückhaltung weicht bei Gefährdungsklasse 1 (`ObjectHelper.IsInCriticalClass`: ungeschützt, vorausgerechnete effektive Gesundheit auf oder unter `HealthForDyingTanks`, Konzept 07). Flächenabwehr: irgendein lebendes Mitglied dort, oder der angekündigte, gemessene Flächentreffer brächte ein ungeschütztes dorthin. Einzelabwehr: der Spieler selbst oder ein Tank dort | Konzept 09 verlangt es für den Tank („jede Rückhaltung erst, wenn Stufe 1 gesichert ist"); der Grund gilt für jede Rolle |
| alle | **Kein Heiler lebt** (`DataCenter.AnyLivingHealer`, A361): Die Einzelabwehr öffnet, sobald ein Gegner den Spieler angreift; eine Minderung auf ihn geht, sobald sie bis zum nächsten fälligen Tankbuster wieder bereit ist; Pull-Rückhaltung, Staffel und die Reserve des Tankbuster-Plans entfallen (Konzept 09, „Ohne Heiler: den eigenen Tod hinauszögern"). Option, ab Werk an | ohne Heilung bleibt jeder Treffer; was eine Rückhaltung spart, setzt eine Heilung voraus, die nicht kommt – das gilt für jeden, der angegriffen wird |
| alle | **Streckungsbaustein:** Nach einer Auslöseraktion ruht die übrige eigene Abwehr, bis die Wirkung laut Wirktext ausläuft (die Dauer, die zur Minderung gehört), gezählt ab dem Einsatz laut Aktionsprotokoll. In der Flächenabwehr endet sie früher, sobald die Wirkung beim Spieler fehlt: ein positiver Status vom Namen der Aktion, einen GCD nach dem Druck (eine verbrauchte Barriere, Glockenspiel nach dem zweiten Druck; A340); Reflexion liegt auf dem Gegner und behält ihre Dauer. In der Einzelabwehr gilt sie je Ziel (A440): Gefragt wird, nachdem die Abwehr ihr Ziel gewählt hat, und sie hält nur, solange dieses Ziel die Wirkung trägt, ebenso am Status vom Namen der Aktion gelesen; einen GCD nach dem Druck, bevor der Status sichtbar sein kann, und für einen Auslöser ohne solchen Status hält sie für jedes Ziel, weil das Aktionsprotokoll kein Ziel führt. Hält der Auslöser noch eine Ladung (gelesen an seiner Wiederaufladegruppe, nicht am Knopf), streckt er nicht | ein Mechanismus für Weißmagier und Astrologe statt je Job mit festen Zahlen. Je Ziel, weil ohne Ziel gefragt nach Göttlichem Segen auf den einen Tank Wasserschleier auch für den anderen Tank desselben Tankbusters wartet („Bittere Ernte“, Zoraal Ja, A419): Die Zielwahl gibt bei zwei Zielen dem weniger geschützten den Vorrang (`LeastProtected`, der Segen zählt als Barriere), die Streckung hielte ihn zurück |
| Heiler | **Keine Ladung an der Grenze** (`TryChargedBarrierAtCap`, A376): Eine Einzelbarriere mit Ladungen, die an ihrer letzten Ladung steht, geht auf das Mitglied, das ein Gegner angreift, wo keine ihrer Barrieren liegt – Göttlicher Segen (Weißmagier), Celestial Intersection (Astrologe). An der Grenze ruht die Wiederaufladung; die Treffer auf den Angegriffenen verbrauchen die Barriere. Die übrige Ladung gehört der Abwehr: Die Einzelabwehr fragt beide mit `usedUp`, die Einzelheilung des Weißmagiers nicht (A419) – sonst stünde der Segen nach jeder Ausgabe an der Grenze für einen Tankbuster gesperrt, bis er wieder voll ist. Keine Streckung auf dieser Stufe: nur Weißmagier und Astrologe strecken, Gelehrter und Weiser nicht | Die Ladungsregel gilt für jeden Heiler mit einer solchen Barriere, und Gelehrter und Weiser haben keine. Sie verträgt sich mit der Streckung, weil ein Auslöser mit einer Ladung zurück nicht streckt. Ob Gelehrter und Weiser strecken, ist nicht entschieden: „ohne belegten Nutzen“ gilt für die Streckung des Weißmagiers ebenso und trennt nicht. *Offen, mit Preis* (TODO, „Streckung: Gelehrter und Weiser“): Konstruktion: dieselbe Streckung mit ihren Auslösern und Wirkdauern; Preis: Ein Werkzeug mit 30 s Abklingzeit (Sacred Soil, Kerachole), das hinter einer Streckung wartet, verliert Einsätze, wenn die Treffer dichter kommen als die Streckung |
| Tanks | **Reflexion und Gruppenwerkzeug im Wechsel** (`TankAreaDefenseStretched`, A340): die Streckung zwischen Reflexion und Heiliger Quell/Waffengang, Abschütteln, Dunkler Bote, Wackeres Herz; Option „Spread Reprisal and the party mitigation over a run of area attacks“, ab Werk an (Konzept 09, Regel 9). **Abtausch (Arm’s Length) im Pull für seine Verlangsamung** (`ArmsLengthSlowsPull`, A194): jeder Tank mit eigener Option „Use Arm's Length on a pull for its Slow", ab Werk an; ein Pull sind so viele Gegner in Reichweite wie die globale Zahl „Use tank mitigation when this many enemies target you" der Abwehr (Dunkelritter: seine Barrierenzahl, dazu die Barrierenrückhaltung), **Bosse nicht mitgezählt** (`SlowableHostilesInRange`, A236): Abtausch mindert den Treffer nicht, der ihn auslöst, also bringt er an einem Boss-Tankbuster nichts — sein Hinweis vom 01.10.2026, Boss allein in der Arena; die zentrale Rückfallstufe der Einzelabwehr wirkt Abtausch nur für Rotationen ohne eigene Pull-Regel (`HasOwnArmsLengthPullRule`) und nur unter derselben Bedingung; nicht, solange die Gruppe schon verlangsamt ist, und nicht, solange BossModReborn einen Rückstoß nach Wirkende und vor Ende der Abklingzeit ankündigt (A212, A219). Eine Rückhaltung gibt es auf dieser Stufe nicht: Burst-Rückhaltung nur bei Dunkelritter und Revolverklinge, bei beiden an ein eigenes Burstfenster gebunden | kostet nur die eigene Abklingzeit und wirkt bei jedem Tank gleich; eine Beobachtung im Spiel als Voraussetzung wäre eine Spielbestätigung als Aufgabe an ihn |
| Damage Dealer | **Heilung für die Gruppe** (`HoldPartyHeal`, A283): eine strategische Rückhaltung einer Heilung für andere weicht, wenn kein Heiler lebt oder ein Mitglied in Gefährdungsklasse 1 steht; erster Leser der Rotmagier | seine Vorgabe vom 14.10.2026 gilt für jeden Schadensausteiler, der andere heilt. Abwehr: Barde, Pictomancer und Tänzer führen dieselbe Einstellung „Prevent the use of defense abilties during burst" (ab Werk aus, A283), Maschinist, Dragoon und Viper feste Rückhaltungen; siehe unten |
| Job | die Auslöser und Rückhaltungen selbst | siehe nächste Tabelle |

### Die Sonderregeln je Job

| Job | Rückhaltung | Umfang |
|---|---|---|
| Weißmagier | Streckung nach Temperance oder Liturgy of the Bell (je 20 s laut Wirktext); Einzelabwehr nach Divine Benison (15 s) oder Aquaveil (8 s), für ein Ziel, das die Wirkung trägt | Flächen- und Einzelabwehr |
| Astrologe | Streckung nach Macrocosmos (15 s) oder Collective Unconscious (10 s, die Dauer der Minderung; der Ring steht 18 s); dieselben Auslöser halten die Einzelbarriere für ein Ziel, das ihre Wirkung trägt | Flächenfähigkeit, Flächen-GCD, Einzel-GCD |
| Dunkelritter | Burstfenster (`InTwoMIsBurst`): Dark Missionary, Reflexion, Oblation auf sich; Barriere wartet auf Bruch (`HoldMitigationForBarrier`) | Fläche; die Barrierenrückhaltung auch in der Einzelabwehr |
| Revolverklinge | Einschub vor dem No-Mercy-Auftakt; No-Mercy-Fenster: Heart of Light, Reflexion | Fläche; Auftakt auch Einzel und Heilung auf sich oder einen Tank (Heart of Corundum, Aurora) |
| Maschinist | Überhitzung, Wildfire, Full Metal Field; umkämpfter Burst-Einschub | Fläche und Einzel |
| Dragoon | unmittelbar nach Stardiver | Fläche und Einzel; die eigene Heilung (Second Wind, Bloodbath) weicht, wenn er selbst in Klasse 1 steht (`HoldSelfHeal`) |
| Viper | Einschub für Serpent's Ire im Burst; eine Folgefähigkeit liegt bereit (`NoAbilityReady`) | Fläche und Einzel; die Folgefähigkeit hält auch die eigene Heilung (`HoldSelfHeal`) |
| Schnitter | Soul Reaver, Enshroud oder Executioner laufen (`NotInActiveCombo`); Gluttony oder Enshroud bereit (nur das zeitgesteuerte Feint) | Fläche und Einzel (Feint, Arcane Crest); die laufende Folge hält auch die eigene Heilung (`HoldSelfHeal`) |
| Samurai | Zanshin bereit | Fläche und Einzel (Feint, Tengentsu, Third Eye), auch unter seiner eigenen Gesundheitsschwelle |

**Heilungen sind eingeschlossen,** wo die Rückhaltung strategisch ist. Erhoben sind die frühen
Rücksprünge der Heil- und Notfallmethoden der Standardrotationen (A161) und die Bedingungen in ihren
einzelnen Zweigen (A409): Schnitter, Viper und Samurai halten Abwehr und eigene Heilung für ihre eigenen
Einschübe zurück; sie stehen in der Tabelle und weichen der Schranke.

**Rückstoß und Unterbrechung sind zeitgebundene Bedrohungen.** Ihr Pfad öffnet nur für einen angekündigten Rückstoß
oder einen unterbrechbaren Cast; das ist ihr Wahrscheinlichkeitsmaß. Eine Job-Sperre für eigene Einschübe ließe sie bis
zum Ende der Folge warten, und der Rückstoß träfe oder der Cast liefe durch. Sie warten deshalb nur auf einen Einschub,
der nicht verzögert (`EnoughWeaveTime`), wie das zeitgesteuerte Feint (A409).

**Nicht über die Schranke:**
- *Eigene Sicherheitsvorgaben:* Swiftcast für eine anstehende Wiederbelebung (vier Heiler); das
  Living-Dead-Fenster, Walking Dead und die Heilverbote — seine Entscheidungen (Konzepte 08 und 09).
- *Technik:* Aussperrungen durch das Spiel (Phantom-Job), Mudra in Ausführung (Ninja), Tanzschritte
  (Tänzer), die Doppeldrucksperren von Radiant Aegis und Benediction, die Reihenfolge Recitation →
  Excogitation.
- *Einstellungen, deren Text die Rückhaltung ohne Ausnahme anordnet:* „Prioritize Microcosmos over all
  other healing when available" und die Strategie für Essential Dignity (Astrologe), dazu die
  Burst-Einstellung von Barde, Pictomancer und Tänzer („Barde, Pictomancer, Tänzer“). Der Text bindet – auch in seiner Reichweite:
  Microcosmos hält nur Heilungen, Oracle und der Trank vor Divination laufen weiter (A404); die Strategie hält
  die GCD-Heilungen nur, solange Essential Dignity jetzt gehen kann (A403, Konzept 07).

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
combos" bleibt an und weicht über `HoldPartyHeal`, wenn kein Heiler lebt oder ein Mitglied in Gefährdungsklasse 1
steht. Fehlendes Mana der Heiler misst die Regel an seiner Wirkung (ein Mitglied fällt in Klasse 1), nicht am
Mana selbst: Welche Heilung ein Heiler mit seinem Rest noch wirken kann, hängt an Job und Stufe; die Wirkung
antwortet für alle gleich. Außerhalb des Bursts entscheiden weiter die Heilschwellen und die globalen
Nicht-Heiler-Einstellungen.

### HP-Trank im Notfall

Ein HP-Trank geht unter seiner eigenen HP-Schwelle aus (`CustomRotation.UseHpPotion`). Der Notfallzweig lässt
die Schwelle fallen und behält nur die Prüfung, dass genug HP fehlen, damit der Trank nicht verpufft. Er gilt
für einen Tankbuster, der den Spieler erreicht: ein Tankbuster-Cast auf ihn, oder ein von BossModReborn
vorhergesagter, dessen Maske ihn nennt; ohne Maske für einen Tank oder ohne lebenden Tank in der Gruppe
(`DataCenter.BMRTankbusterReachesPlayer`, dieselbe Regel wie die Einzelabwehr, A220). Grund (A284): Fragte der
BossModReborn-Teil nur, ob ein Tankbuster kommt, tränke ein Weißmagier bei 60 % für einen Tankbuster auf den
Tank — 40 % fehlen, der Ultratrank heilt 25 %, die Prüfung auf fehlende HP ist erfüllt. `DefenseTrace.log` schreibt jeden
gewählten Trank mit dem Zweig, der ihn freigab, und den HP.

### Was die Sperren im Spiel bewirken

- **Weißmagier:** Plenary Indulgence und Temperance fallen auf denselben Treffer (je −10 %,
  nacheinander −19 %), weil erst Temperance die Streckung auslöst. Danach warten Divine Caress und
  Liturgy auf den nächsten Treffer.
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
  - **Preis:** Divine Caress verfällt mit Divine Grace (30 s ab Temperance) und bleibt in den letzten
    10 s nutzbar. Kommt dort kein Treffer, ist es verloren. Ohne Streckung fiele es auf denselben
    Treffer wie Temperance; welches von beiden mehr wert ist, hängt am Abstand der Treffer. Die
    Schranke deckt den Fall, in dem es auf den ersten Treffer ankommt.
- **Glockenspiel (Liturgy of the Bell) ist reaktive Heilung, keine Minderung** (Wirktext, The Balance, Basic Guide,
  23.10.2026): fünf Stapel für 20 s; jeder Schaden am Weißmagier, höchstens einmal je Sekunde, heilt alle im
  Umkreis von 20 y um die Glocke mit 400 Potenz; was übrig ist, heilt mit 200 je Stapel beim Ablauf oder beim zweiten
  Druck. Abklingzeit 180 s.
  - *Der zweite Druck* (A340, Option „Press Liturgy of the Bell a second time when the party needs an area heal", ab
    Werk an): Auf dem Weg der Flächenheilung, vor Refugium, sobald die Glocke mindestens einmal geheilt hat (weniger als
    die fünf Stapel des Statusblatts) und die Gruppe unter seinen Flächenschwellen steht. Damit kommen auf einen
    einzelnen großen Treffer 400 Potenz mit dem Treffer und die übrigen 800 gleich danach, statt nach 20 s auf eine meist
    schon geheilte Gruppe. Vor der ersten Auslösung drückt RSR nicht: Das tauschte 400 je Stapel gegen 200, vor dem
    Treffer, für den die Glocke liegt. Mit dem zweiten Druck endet auch die Streckung, die Glockenspiel ausgelöst hat
    (sein Status ist fort); die Streckung nach Linderung läuft bis zu deren Ende. Beides folgt seinem Ablauf vom 24.10.2026 und seinem Vorschlag vom 23.10.2026 (lohnt nur, solange der Gruppe
    so viel fehlt – gemessen an seinen Flächenschwellen statt an einer neuen Zahl).
  - *Mit „Limit Liturgy Of The Bell to multihit party stacks"* (bei ihm an, belegt durch die Reihenfolge der
    Ablehnungen am 22.10.2026, A335) geht Glockenspiel auf einen Mehrfach-Sammelmarker, dann vor allen anderen; erkannt
    werden sieben Markerpfade (`MultiHitSharedPaths`). Dazu, je als Unteroption, ab Werk an (seine Entscheidung vom
    25.10.2026 nach der Vorlage in A348, umgesetzt A349):
    - „Also before a hit that would put a party member in danger": vor einem angekündigten Flächentreffer, den die
      Schranke als gefährlich misst (`AreaDefenseDanger`) und der den Weißmagier erreicht (`AreaHitOnMe`) – als letzte
      nach Vollkommener Ablass, Linderung und Göttliche Umarmung, die den Treffer selbst mindern.
    - „Also into an enemy attack that hits in a series": beim ersten Treffer eines Angriffs, der ihn und ein weiteres
      Mitglied gemessen mehr als einmal hintereinander getroffen hat (`HitSeries`, `LiturgyTriggersLeft`), im
      allgemeinen oGCD-Platz, solange noch Auslösungen ausstehen. Kündigt ein gegnerischer Cast dieser Aktion den
      ersten Treffer an – er erreicht ihn und landet innerhalb des nächsten GCD –, schon davor (A365): Dann löst auch der
      erste Treffer aus. Innerhalb eines GCD kommt ein Einschubfenster, und je später die Glocke fällt, desto mehr ihrer
      20 s bleiben für den Rest der Serie.
  - *Ohne die Einstellung* kommt es zuletzt, wenn Plenary, Temperance und Divine Caress nicht bereit sind, und
    hält danach die übrige Abwehr 20 s zurück (Streckung).
  - *Dieselben zwei Unteroptionen bei den anderen Heilern* (A468): Astrologe, Gelehrter und Weiser haben dieselbe
    Beschränkung auf Mehrfach-Sammelmarker – „Limit Macrocosmos to multihit party stacks“, „Limit Seraphism …“ und „Limit Panhaima …“,
    ab Werk aus. Eingeschaltet blieben ihre großen Werkzeuge in den Serien ohne Marker ungenutzt, die die Glocke kennt
    (A349). Alle drei gewinnen wie die Glocke mit jedem weiteren Treffer und vor einem schweren (Job-Guide,
    31.10.2026): Macrocosmos sammelt 15 s lang die Hälfte des erlittenen Schadens und heilt ihn danach zurück, dazu
    200 Potenz; Panhaima legt eine Barriere von 200 Potenz, die nach jedem Bruch neu entsteht, bis zu fünfmal in 15 s,
    und heilt 100 je übrigem Stapel; Seraphism heilt 20 s lang alle im Umkreis und macht Adloquium und Concitation zu
    Sofortheilungen. Gebaut wie beim Weißmagier, je Job zwei Unteroptionen unter der Beschränkung, ab Werk an: vor
    einem angekündigten Flächentreffer, den die Schranke als gefährlich misst und der den Heiler erreicht
    (`AreaDefenseDanger`, `AreaHitOnMe`), und in eine gelernte Serie (`HitSeries`, `CustomRotation.HitSeriesHitsLeft`)
    – auch außerhalb der Abwehrflagge, im allgemeinen Platz (Macrocosmos ist ein GCD, die beiden anderen oGCDs).
    Die Serie ist so gezählt, wie die Glocke zählt (20 s, ein Treffer je Sekunde, ihn und ein weiteres Mitglied); für
    die 15 s von Macrocosmos und Panhaima reicht die Frage, ob noch Treffer ausstehen. *Im Kampf:* Mit der
    Beschränkung an fällt etwa Panhaima vor den vier Türmen von Ersticken des Fleisches statt gar nicht; ohne sie
    ändert sich nichts. Haima (die Einzelfassung) bleibt, wie sie ist: Die Serien auf einem Tank misst die
    Tankbuster-Tabelle (Konzept 13), und der Weise setzt Haima schon auf jede Einzelabwehr.
  - *Sein Vorschlag (23.10.2026):* „es würde sich also nur lohnen, wenn die gesundheit der gruppe weit unten ist, so
    dass 2000 potenz heilung voll heilt, aber nicht überheilt, oder nur minimal". Geprüft: Für die Platzierung trägt
    die Bedingung nicht. Die 2000 sind kein einzelner Heilstoß, sondern fünf Auslösungen zu 400, jede erst nach einem
    Schaden am Weißmagier; die Glocke muss also vor den Treffern stehen, wenn die Gruppe meist noch voll ist, und
    jede Auslösung heilt frischen Schaden. Überheilt wird, wenn nur der Weißmagier getroffen wurde (etwa ein Schaden
    über Zeit auf ihm allein) – das hängt an der Art des Schadens, nicht an der Gesundheit beim Setzen. Für den
    zweiten Druck trägt sie: Die übrigen Stapel (200 je Stapel) lohnen nur, solange der Gruppe so viel fehlt.
  - *Sein Vorschlag und Hinweis (24.10.2026):* „es gibt neben den mehrfachhits doch hits, die die gesundheit stark
    senken (z.b. auf eins). wenn die bekannt sind, und glockenspiel vorher gewirkt wird, kommt der schaden, danach der
    automatische heal und danach dann der zweite teil aktiviert, der weiter hochheilt." Der Hinweis ist belegt: Seine
    gelernte Flächentabelle vom 24.10.2026 führt fünf Gruppentreffer ab 80 % der maximalen Gesundheit (Uneven Footing
    95 %, Thirty Souls 89 %, Divine Judgment 87 %, Panzer Vor 84 %, Hollow Omen 83 %) und 23 weitere ab 60 %. Ob einer
    davon die Gesundheit auf eins setzt statt Schaden zu machen, zeigt die Tabelle nicht. Der Vorschlag trägt: Auf einen
    solchen Treffer kommen 400 Potenz durch den Treffer selbst und gleich danach 800 durch den zweiten Druck
    (`LiturgyOfTheBellPvE_28509`, Folgeaktion, 1 s Abklingzeit) – 1200 sofort auf eine Gruppe, der fast alles fehlt,
    statt 800 nach 20 s auf eine meist geheilte. Bedingungen: Der Weißmagier wird getroffen (nur Schaden an ihm löst
    aus), die Gruppe steht im Umkreis der Glocke, und der Treffer ist vorher bekannt (gelernte Flächentabelle,
    BossModReborn-Vorhersage).
  - *Die Serie, wie die Glocke sie zählt:* ein Treffer derselben Gegneraktion, der ihn mit Schaden trifft und dazu ein
    weiteres Mitglied, höchstens einer je Sekunde („can only be triggered once per second", Wirktext), innerhalb der
    Dauer der Glocke ab dem ersten (`DefensiveValues`, 20 s). Gelernt je Gegneraktion über alle Sitzungen
    (`HitSeriesOnPlayer`), nur steigend; das erste Treffen lehrt. Eine Serie auf ihm allein zählt nicht – die Glocke
    heilt die Gruppe. Ein Treffer, den eine Barriere ganz schluckt, löst die Glocke nicht aus („The healing blossom will
    not heal if damage is entirely absorbed by barriers", Fan-Wiki consolegameswiki, gelesen 25.10.2026) und zählt
    deshalb nicht. Die meisten Serien in seinen Kämpfen sind Sofortaktionen ohne Wirkzeit, die die Flächentabelle gar
    nicht misst (Konzept 13, „Serien kleiner Einschläge"); für sie bleibt der erste Treffer der früheste Zeitpunkt. Unter
    Stufe 90 gibt es die Glocke nicht (Job-Guide); dort ändert keine Regel zu ihr etwas.
  - *Erkennen und speichern* (seine Frage vom 25.10.2026, wie solche Mechaniken als anwendbar abgelegt werden): Das tut
    `HitSeries` im Kampf selbst. Jeder Treffer einer Gegneraktion, der ihn mit Schaden trifft und dazu ein weiteres
    Mitglied, zählt in die laufende Serie dieser Aktion; zählt sie mehr als einen, schreibt RSR die Zahl in
    `HitSeriesOnPlayer.json`, je Aktion den Höchstwert über alle Sitzungen. Ab dem nächsten Treffen weiß die Regel, dass
    diese Aktion in Folge trifft, und wie oft. *Ausgeschlossen:* eine Serie schon beim ersten Sehen aus mehreren Casts
    derselben Aktion abzuleiten. Ob solche Casts zusammen genommen werden (Türme) oder einzeln auszuweichen sind
    (nacheinander fallende Flächen), zeigt der Cast nicht, und eine Glocke vor einer ausgewichenen Folge heilt niemanden,
    bei 180 s Abklingzeit. Gelernt wird nur, was ihn und die Gruppe tatsächlich getroffen hat.
  - *Wann eine Serie vorbei ist (A732):* sobald seit ihrem letzten gezählten Treffer mehr Zeit vergangen ist als der
    größte Abstand zwischen zwei gezählten Treffern, den RSR bei dieser Aktion je gemessen hat
    (`HitSeriesGapOnPlayer.json`, nur steigend). Bis dahin gilt sie bis zum Ende der Glockendauer. Grund: Die gelernte
    Zahl ist der Höchstwert über alle Treffen. Fällt eine Serie kürzer aus – ein Teil wurde ausgewichen, zwei Gegner
    wirkten sie beim Lernen zugleich, eine andere Phase –, gälten bis zum Ende der 20 s noch Auslösungen als ausstehend,
    und Glockenspiel, Panhaima, Makrokosmos oder Seraphismus könnten nach dem letzten Treffer gehen, 120 bis 180 s
    Abklingzeit ohne Wirkung. Seine Mitschnitte vom 11.11.2026 zeigen echte Serien im festen Takt (1,1 s, 3,0 s, 3,1 s
    zwischen den Treffern) und gelernte Zweierserien mit 7 bis 10 s Abstand, wiederkehrende Einzelzauber in der
    Glockendauer; für beide endet die Serie nach ihrem eigenen Takt. *Gegenthese 1 – Ein Treffer kommt etwas später
    als je gesehen (Verzögerung des Servers):* Dann gilt die Serie kurz als vorbei, und eine Heilung, die auf sie wartet,
    geht in diesem Augenblick nicht; der nächste Treffer zählt in dieselbe Serie, sie gilt wieder als laufend, und der
    größere Abstand ist gelernt. *Gegenthese 2 – Die Zahl selbst sinkt nicht:* Für eine angekündigte Serie (Wirken vor
    dem ersten Treffer) zählt weiter der Höchstwert; die Glocke schätzt ihren Wert dort zu hoch, nicht ihren Zeitpunkt.
    *Gegenthese 3 (ausgeliefert, und nichts ändert sich):* Für Serien, die ohne Abstand gespeichert sind, fehlt er bis
    zum nächsten Treffen; bis dahin gilt die Glockendauer.
  - *Was die Ergänzungen in seinen Kämpfen ändern* (Protokolle 18.–23.10.2026, A348; darin fiel die Glocke zweimal,
    beide Male auf einen Mehrfach-Sammelmarker, einmal im Moment des Bosstods):
    - *Allianzraid Stufe 100, 22.10.2026, Alexander der Wiedererweckte:* Mehrfach-Sammelmarker auf ihm, die Glocke
      sofort; Super-Sanctus traf dreimal in drei Sekunden (2 %, 29 %, 31 %) – drei Heilungen zu 400 zwischen den
      Treffern, der Rest zwei mal 200. 63 s später Göttliches Urteil, gemessen 87 %: Vollkommener Ablass, Linderung,
      Göttliche Umarmung, gelandet mit 36 %; die Glocke lag in der Abklingzeit. Unverändert, weil der Marker zuerst kam.
      Käme das Urteil zuerst, bekäme es die Glocke – 400 mit dem Treffer und 800 gleich danach –, und der Marker eine
      Minute später stünde ohne sie.
    - *Dungeon Stufe 100, 19.10.2026, Panzerauge:* Augen auf, alle 30–60 s, zuletzt angekündigt mit „würde ein Mitglied
      in Gefahr bringen" (58 %). Kein Mehrfach-Sammelmarker im Kampf: Die Glocke blieb liegen; mit der ersten Unteroption fällt sie
      vor diesen Treffer.
    - *Prüfung ab Stufe 90, 22.10.2026, Tosender Donner:* Tosende Hyperkanone traf zehnmal im Sekundentakt mit bis zu
      6 % – kein Marker, je Treffer klein. Gelernt, fällt die Glocke beim ersten Treffer, und die fünf folgenden mit
      Schaden lösen aus: 2000 Potenz über die Serie statt keiner.
    - *Dungeon Stufe 100, 25.10.2026, Chort im Klyteum* (sein Protokoll und sein ACT-Mitschnitt, A365): vier Türme,
      Ersticken des Fleisches (#48882), jeder aus einem eigenen 5,7-s-Cast eines unsichtbaren Helfers, 3 s versetzt; alle
      vier Mitglieder standen darin. Je Turm 17–19 % der Maximalgesundheit bei ihm und den Angreifern, beim Tank 2–7 %;
      den zweiten schluckte bei ihm und beim Tank Göttliche Umarmung ganz. Die Glocke blieb den ganzen Kampf liegen
      (Chort fiel 70 s nach den Türmen). Grund: Die Aktion war ungelernt – das erste Treffen lehrte (gelernt: 3, ohne
      den geschluckten Turm) –, und auf dem Weg der Flächenabwehr hielt die Streckung nach Linderung sie bei jedem Turm
      zurück; gemessen am Turm (18 %) war keiner gefährlich. Beim nächsten Treffen fällt sie vor dem ersten Turm, sobald
      dessen Cast ihn erreicht und im nächsten GCD landet, sonst mit dem ersten Turm. Gemessen in diesem Kampf: Seine
      Heilung mit 400 Potenz auf die Gruppe (Afflatus laetitiae) brachte je Mitglied 32 000–36 000 LP, unter Linderung
      38 000–40 000; ein Turm nahm einem Angreifer rund 33 000. Jede Auslösung heilt also etwa einen Turm, und die
      Türme lagen höchstens 9 y vom ersten entfernt, alle im Umkreis einer dort gesetzten Glocke. Göttliche Umarmung
      zwischen den Türmen kostet eine Auslösung (der Stapel heilt dann am Ende mit 200 statt mit 400), ihre Barriere
      verhindert aber 31 000–34 000 je Mitglied; sie bringt mehr, als sie nimmt, und bleibt ohne eigene Regel.
  - *Warum so:* Die Glocke ist reine Heilung; liegt sie, schützt sie niemanden. Nachgespielt über seine
    Weißmagier-Kämpfe hätte keine der Ergänzungen einem späteren Mehrfach-Sammelmarker die Glocke genommen (A348).
    Gegenpositionen: *The Balance* will möglichst viele Auslösungen je Einsatz – ein Einzeltreffer bringt eine; das
    trägt in Inhalten mit häufigen Mehrfach-Sammelmarkern, dort schaltet er die erste Unteroption ab, und die Serie
    erfüllt den Grundsatz besser als der Marker allein. *Die Schranke misst pessimistisch* – den größten je gelandeten
    Anteil, vor der Minderung, die sie selbst auslöst (Urteil: 87 % gemessen, 36 % gelandet); der zweite Druck folgt
    seinen Flächenschwellen, auf einen mild gelandeten Treffer bleiben die Stapel für den nächsten Schaden. *Ohne
    Wirkung* bliebe die Glocke, wenn der Treffer den Weißmagier nicht erreicht oder ein Schild ihn ganz schluckt –
    deshalb nur mit Treffer auf ihn, und in der Serie zählt nur ein Treffer mit Schaden.
- **Dunkelritter:** Herkunft ist die Balance-Rotation 6.38 (c97be9ec5).
  - Burst heißt, gezählt an den eigenen Abklingzeiten: Delirium kühlt ab
    (Blood Weapon ist durch Blood Weapon Mastery Delirium, gelesen über die angepasste Id), und Living
    Shadow liegt unter 15 s zurück.
  - Der Zweck ist Schaden in den 20 s der Gruppenbuffs. Größenordnung (Überschlag, nicht gemessen):
    rund 0,3 % des Dunkelritter-Schadens je zwei Minuten, falls ein Edge of Shadow dadurch aus den
    Buffs fällt.
  - Gegen seine Spielweise gewogen: Diese Rückhaltung hält Dunkler Bote (5 % physisch, 10 % magisch, 15 s,
    Abklingzeit 90 s), Wackeres Herz und Reflexion auch vor einem angekündigten Raidwide, solange er niemanden in
    Klasse 1 brächte – die Gruppe nimmt dann rund 10 % mehr magischen Schaden für einen Gewinn im Promillebereich.
    Aus demselben Grund steht die Burst-Einstellung von Barde, Pictomancer und Tänzer ab Werk aus („Barde,
    Pictomancer, Tänzer“); die Begründung trennt die Fälle nicht. *Offen, mit Preis* (TODO, „Burst-Rückhaltung der
    Tanks vor einem angekündigten Treffer“): Konstruktion: Dunkelritter und Revolverklinge halten ihre
    Gruppenminderungen im Burstfenster nur ohne angekündigten oder gemessenen Flächentreffer, eine Option für Schaden
    ab Werk aus; Preis: rund 0,3 % Schaden des Dunkelritters je zwei Minuten, wenn ein Raidwide ins Fenster fällt
    [Schätzung: Überschlag oben, für die Revolverklinge ungerechnet].
- **Zusammenspiel mit anderen Klassen:**
  - Keine Sonderregel liest eine andere Klasse.
  - Mit Dunkelritter und Revolverklinge, beide mit RSR, gibt im gemeinsamen Burst keiner der beiden
    Tanks Gruppenminderung, außer die Schranke greift.
  - Zwei Heiler mit RSR antworten auf dasselbe Signal im selben Moment. Die Streckung verteilt nur die
    eigenen Mittel über die Zeit; eine fremde Gruppenminderung anderer Familie (Sacred Soil, Kerachole neben
    Linderung) löst sie nicht aus, gleich ob ein Mensch oder RSR sie legte. Preis: In einer Gruppe mit zwei
    Heilern fallen beide Heilerminderungen auf den ersten Raidwide, und der zweite steht ohne sie, gegen Vorgabe
    1. *Offen, mit Preis* (TODO, „Streckung: fremde Gruppenminderung anderer Familie“): Konstruktion: Eine
    gemessene fremde Gruppenminderung auf dem Spieler gilt für die eigene Streckung wie eine eigene; Preis: Liegt
    die fremde nur kurz, kommt die eigene einen Treffer zu spät, den die Schranke nicht fängt.

### Warum die Schranke so misst

- **Der gemessene Anteil wird unter der Minderung gelesen, die beim Einschlag noch steht.** Gespeichert ist
  der höchste je gelandete Anteil, zurückgerechnet um jede bezifferte Minderung und Erhöhung der
  Maximalgesundheit, die damals lag, und nur angehoben (Konzept 13, „Erwarteter Anteil“, A441). Eine Minderung,
  die kein Wirktext beziffert, wird beim Lernen nicht herausgerechnet; der gespeicherte Wert fällt dann zu klein
  aus. Zur sicheren Richtung trägt der Höchstwert über alle Treffer.
- **Klasse 1 schon jetzt zählt mit,** auch ohne gemessenen Treffer: Wer dort steht, stirbt am nächsten
  Treffer (Konzept 07). Damit weicht die Rückhaltung auch vor ungemessenen Zaubern und im
  Dauerstrom eines Gruppenpulls.
- **Einzelabwehr nur für Spieler und Tanks:** Sie wird für einen Tankbuster oder die eigene Gefahr
  geöffnet, und vieles, was sie zurückhält, wirkt nur auf den Wirkenden (Camouflage, Rampart); für einen Damage
  Dealer in Gefahr antwortet die Heilkette. Was auch auf andere geht (Herz des Korunds, Wasserschleier,
  Göttlicher Segen, The Blackest Night), öffnet die Schranke für ihn nicht. *Offen, mit Preis* (TODO,
  „Einzelabwehr: Mittel für andere bei einem Damage Dealer in Klasse 1“): Konstruktion: Die Schranke der
  Einzelabwehr öffnet solche Mittel auch für einen Damage Dealer in Klasse 1 in Reichweite; Preis: das Mittel fehlt
  dem Tank für den nächsten Tankbuster.
- **Ein angekündigter Tankbuster allein ist kein Grund.** Er ist genau das Signal, das die Einzelabwehr
  öffnet; wiche die Rückhaltung ihm, wäre sie in dem Moment aufgelöst, in dem sie gefragt ist — zwei
  Tankbuster in Folge verlören beide die Streckung. Für einen gewirkten, gemessenen Tankbuster gibt es
  einen Anteil (Tankbuster-Tabelle, Konzept 13); mit ihm rechnet der Plan des Tanks (Konzept 09), die Schranke liest
  ihn nicht – für sie bleibt Klasse 1.
- **Unverwundbare zählen nicht:** Ein Tank unter Hallowed Ground oder Superbolide steht absichtlich
  niedrig und ist durch den Treffer nicht gefährdet.
- **Einsatzzeit aus dem Aktionsprotokoll, Ladung aus der Wiederaufladegruppe, nie vom Knopf:** Manche
  Knöpfe werden während der Wirkung zu einer anderen Aktion (Liturgy of the Bell zur zweiten
  Auslösung, Macrocosmos zu Microcosmos), deren Abklingzeit nicht die des Auslösers ist. Bei geladenen
  Aktionen (Divine Benison) misst
  die Wiederaufladung nicht die Zeit seit dem Einsatz; deshalb das Protokoll.
- **Die Dauer ist die, die zur Minderung gehört:** der erste Wert, den der Wirktext nach der Minderung
  nennt. Collective Unconscious gibt dem Ring 18 s und der Minderung 10 s; es zählt die Minderung.
- **Keine neue Zahl:** `HealthForDyingTanks` ist seine Einstellung der Gefährdungsklasse, die Dauern
  stehen in den Wirktexten.
- **Ausgeschlossen: „frei bei großem Treffer"** (A146). Das legte im Fall zweier großer, einzeln tragbarer
  Raidwides im Abstand von 25 s alles auf den ersten und ließ für den zweiten nichts.

### Folgen, bewusst hingenommen

- **Astrologe:** Die Streckung dauert so lange wie die Wirkung laut Wirktext: 15 s nach
  Macrocosmos und 10 s nach Collective Unconscious.
- **Ein Treffer ohne Zauberleiste** wird nur über Klasse 1 erkannt. Die Schranke kann ihn sonst
  nicht vorhersehen.
- **Ein Tankbuster auf einen gesunden Tank** löst keine Rückhaltung; erst Klasse 1.

### Woran jede Sicherheitsregel die Wahrscheinlichkeit misst

Seine Präzisierung: Eine Schutzmaßnahme, die Schaden kostet, lohnt, wo ein Treffer angekündigt oder
wahrscheinlich ist. Die Regeln dieses Konzepts messen das so:

| Regel | Maß der Wahrscheinlichkeit |
|---|---|
| Flächenabwehr (`AutoStatus.DefenseArea`) | ein laufender Flächenzauber; mit `MitigateBigAreaCastsEvenIfInterruptible` auch ein unterbrechbarer, dessen gemessener Anteil die größte Barriere übersteigt; ein BossMod-Raidwide im Fenster, dessen Maske ihn oder die Gruppe einschließt oder fehlt („Wann eine BossModReborn-Vorhersage ihn betrifft"); der Befehl „Defense Area" von Hand |
| Einzelabwehr (`AutoStatus.DefenseSingle`) | ein Zauber auf einen Tank (Tankbuster), ein Tankbuster-Marker auf einem Mitglied der Gruppe – beim Tank auch auf dem anderen Tank, dem seine Hilfe gilt (Konzept 09, „Hilfe für das Ziel eines Tankbusters", A328) – oder ein BossMod-Tankbuster im Fenster; beim Heiler zusätzlich, wie viele Gegner den Tank angreifen |
| Heilung vor dem angekündigten Treffer | ein angekündigter, gemessener Treffer brächte ein ungeschütztes Mitglied mit fehlender Gesundheit in Gefährdungsklasse 1 — dieselbe Linie wie die Schranke |
| Schranke der Rückhaltungen | Gefährdungsklasse 1 jetzt, oder ein angekündigter, gemessener Treffer brächte ein ungeschütztes Mitglied dorthin |
| Burst-Rückhaltungen („Die Sonderregeln je Job“) | keine eigene: Sie halten ohne Blick auf die Wahrscheinlichkeit und weichen nur der Schranke |
| Streckung | nach einer Minderung (Linderung, Vollkommener Ablass, Collective Unconscious): sie liegt noch – in der Einzelabwehr auf dem gewählten Ziel – und trägt den nächsten Treffer, bis sie ausläuft oder verbraucht ist. Nach einer reaktiven Heilung (Glockenspiel, Macrocosmos): der nächste Treffer trifft voll, die Heilung folgt (Glockenspiel mit dem Treffer, Macrocosmos beim Ablauf oder mit Microcosmos); zulässig nach Vorgabe 2, solange die Heilung reicht, gemessen an der Schranke. Preis: ein Treffer zwischen Schaden und Rückheilung ohne Minderung |
| Kanalsperre (Paladin, Astrologe) | der angekündigte Treffer steht noch aus (`DataCenter.AreaHitPending`); danach löst sie (Konzept 14, „Wechselwirkungen und Zeit") |

Die Regeln entscheiden selbst; ob eine zuletzt hielt oder warum sie wich, führt das Diagnosefenster unter
„Defense hold", und keine Regel liest es.

## Heilung vor dem angekündigten Treffer

**Vor einem angekündigten, gemessenen Flächentreffer wird geheilt, wenn er ein ungeschütztes Mitglied in
Gefährdungsklasse 1 brächte und diesem Mitglied Gesundheit fehlt** (`DataCenter.AnnouncedHitCallsForHealFirst`,
A292). Sonst heilt der Baum erst nach dem Einschlag, an seinen gewohnten Schwellen. Das ist Stufe 2 seiner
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

**Ausgeschlossen: die Heilschwellen der Flaggen als Linie** (`HealthAreaAbility`, `HealthAreaSpell`; A292). Die
Begründung, sie heile nur, wo der Baum ohnehin heilen würde, einen Cast früher, trägt nicht: Ein 45-%-Raidwide drückt eine Gruppe bei 95 % unter 65 %, also ginge vor jedem
solchen Treffer eine Flächenheilung auf 5 % fehlende Gesundheit — eine direkte fast ganz verschwendet, ein HoT
um seinen Sofortanteil. Sein Hinweis (15.10.2026): „bei aoe-hots noch evtl. vertretbar, bei direkt aoe-heals jedoch
verschwendung". Dieselbe Heilung nach dem Einschlag landet auf fehlender Gesundheit.

**Ausgeschlossen: HoTs vor einem ungefährlichen Treffer gesondert zulassen.** Vor dem Treffer gewirkt, verliert
ein HoT seinen Sofortanteil an volle Gesundheit; nach dem Treffer gewirkt, wirkt er ganz, und seine Ticks setzen
etwa einen GCD später ein. Für einen Treffer, der niemanden gefährdet, gibt es keinen Grund, den Sofortanteil
herzugeben. Barrieren vor dem Treffer kommen über die Abwehrkette, nicht über diese Regel.

| Schalter | Frage | Stand |
|---|---|---|
| `Skip mitigation for small area casts` | Öffnet der Treffer die Abwehrkette? | **an** als Vorgabewert |
| `Heal ahead of an announced area cast` | Wird vor dem Treffer geheilt? | **an** als Vorgabewert (der im Kampf sinnvollere Wert, seine Vorgabe vom 29.09.2026) |

**Beide Fragen lesen dieselbe gemessene Größe (A99–A102, Konzept 13), an verschiedenen Linien.** Die Minderung
fragt, ob der Treffer jemanden unter die Flächenheilschwelle drückt (`DataCenter.AnnouncedHitDropsAnyoneBelow`,
gelesen von `AreaCastIsWorthMitigating` und `AnnouncedHitIsSmall`): Sie kostet eine Abklingzeit und lohnt, wo
sonst eine Heilung nötig würde. Die Vorausheilung kostet Heilung, die auf voller Gesundheit verfällt, und lohnt
nur, wo der Treffer gefährdet.

**Die Barriere zählt hier mit, und das widerspricht A85 nicht.** A85 hat die Barriere aus der allgemeinen
Heilschwelle entfernt, weil sie keine Gesundheit herstellt — ein Tank bei 40 % hinter einem Schild steht bei
40 %, sobald der Schild ungenutzt abläuft. Hier ist die Frage eine andere: übersteht er **diesen** Treffer.
Gegen ihn wird die Barriere verbraucht und fängt ihn ab; sie herauszurechnen hieße, eine Heilung zu fordern,
die der Schild bereits bezahlt hat. Ungeschützt heißt ohne Unverwundbarkeit über zwei GCDs, wie die Heilkette es liest
(`IsUnprotectedForHealing`: Living Dead mit abgeschalteter Rückhaltung zählt nicht, Konzept 09): Ein Tank unter
Hallowed Ground steht absichtlich tief.

**Die Regel stellt die Frage selbst** (`StateUpdater.AnnouncedAreaCastIsUpForHealing`), statt einen anderswo
abgelegten Wert zu lesen: Sonst hinge sie daran, ob der Verteidigungszweig im selben Bild vorher lief — und der
steht hinter `UseAoeDefense`. Und sie fragt die **unbewerteten** Erkennungen (`IsHostileCastingAreaUnrated ||
IsHostileCastingLargeArea`), nicht `IsHostileCastingAOE`: Die trägt das Minderungsurteil samt seinem Schalter,
und die Regel urteilt selbst über den Treffer (Konzept 13, „Wen die Unterdrückung erreicht").

**Eine Heilung, die nur gegen Ressourcenüberlauf fällt, wartet bis nach dem angekündigten Treffer**
(`CustomRotation.HealForResourceWaitsForAreaHit`, A292): solange Flächenschaden angekündigt und nicht gelandet
ist (`DataCenter.AreaHitAnnounced`, die Erkennung ohne Minderungsurteil) und die Ressource nicht im nächsten
GCD verloren geht. Im Profil hat nur der Weißmagier eine solche Heilung auf die Fläche: Afflatus Rapture bei vollen
Lilien (`Use Lily at max stacks/about to overcap`). Kurz vor einem Raidwide gewirkt, landete sie auf voller
Gesundheit; nach ihm heilt derselbe GCD, was der Raidwide nahm, und die Blutlilie füllt sich gleich. Verloren geht
eine Lilie erst, wenn bei drei Lilien die nächste fällig ist; dann wird sofort verbraucht. Die übrigen Heiler
brauchen die Regel nicht: Druochole des Weisen verbraucht erst im letzten GCD vor dem Verlust und auf ein Ziel, die
dritte Ladung Essential Dignity des Astrologen fragt die Gesundheit. Afflatus Rapture zum Ablauf von Confession
fällt nach einer Plenary Indulgence aus der Abwehrkette hinter den Treffer, weil diese höchstens so weit
vor ihm liegt wie die Ankündigung: das BossModReborn-Fenster (Voreinstellung 5 s) oder die Restwirkzeit des Casts
(Confession 10 s). Erst eine Ankündigung über 10 s – ein langer Cast, ein Fenster über 10 s, der Befehl „Defense
Area" von Hand – ließe Confession vor dem Treffer enden; dann fiele Afflatus laetitiae vor den Treffer, auf volle
Gesundheit [Schätzung: selten, Flächenzauber über 10 s Wirkzeit sind selten]. Schluss aus den Zeiten, im Spiel nicht beobachtet.

**`DefenseTrace.log` schreibt jede ausgelöste Vorausheilung einmal je Ankündigung**: Aktion, das gefährdete
Mitglied, Trefferanteil (A292); Treffer und Abwehr allein zeigen die Heilungen davor nicht.

**Beim Beschwoerer gilt fuer Lux Solaris die eigene Regel** („Wann Lux Solaris zündet"), auch auf dem
Heilpfad. Sie ist reaktiv; vor einem angekuendigten Treffer faellt sie nur, wenn ein Mitglied im Radius
schon in Gefaehrdungsklasse 1 steht, dem Wirkenden oder jedem anderen im Radius eine volle Heilung fehlt
oder das Fenster verfaellt.

**Die Heil-oGCD nimmt den ersten Einschiebeplatz, die Minderung den naechsten (A140).** Die Regel setzt
auch `HealAreaAbility`, und der Dispatch fragt Heil-Faehigkeiten vor `DefenseArea`. Das ist Vorgabe 2
in der Reihenfolge, die sie verlangt: Die Vorausheilung faellt nur, wenn der Treffer jemanden
gefaehrden wuerde — genau der Fall, in dem zuerst zu heilen ist. Die Minderung eines
grossen Treffers verliert dabei keinen Weg, nur einen Platz: Ein angekuendigter Cast laeuft in der
Regel ueber mehrere GCDs, also ueber mehrere Einschiebeplaetze. **Verdraengt** wird sie nur, wenn die
Ankuendigung kuerzer ist als ein GCD; fuer diese Lage steht die BossModReborn-Vorhersage bereit, die
vor dem Cast mindert. Schluss aus Zweigreihenfolge und Castdauer, im Spiel nicht beobachtet. Ob ein
Treffer je ohne Minderung einschlug, weil der letzte Platz an eine Heilung ging, zeigt keine Anzeige;
das ist eine benannte Grenze dieses Abschnitts, kein geaendertes Verhalten.

## Die proaktive Schicht hängt fast vollständig an BossModReborn

**Vorgabe des Auftraggebers:** „bossmod liefert nicht für jeden boss werte, sondern nur für
unterstützte module. und da ist der abdeckungsgrad in bossmod auch unterschiedlich. sich auf bossmod
zu 100% zu verlassen ist fahrlässig."

**Erhoben am Code (12.10.2026):** Der Baum kennt zwei Ebenen der Abwehr, und die Trennung verlaeuft
genau entlang der Frage, woher die Vorhersage kommt.

| Ebene | Ausloeser | Quelle | Faellt aus, wenn |
|---|---|---|---|
| **proaktiv** — mindern, **bevor** etwas ankommt | `BMRShouldRefreshBefore(BMRTankbusterIn \| BMRRaidwideIn \| BMRDamageIn, …)` bei allen vier Tanks, bei Barde, Maschinist, Taenzer, beim Beschwoerer (Schimmerschild) und zentral für Addle, Feint und Reflexion (`ShouldSustainMitigationDebuff`) | BMR | kein Modul, oder ein Modul ohne diese Ereignisart |
| **reaktiv** — antworten, wenn der Cast **laeuft** | `IsHostileCastingAOE`, `IsHostileCastingToTank`, `IsHostileCastingTankBusterAtMe`, `IsHostileCastingLargeArea` (großer gemessener Cast), Gegnerzahl in `ShouldSustainMitigationDebuff` | eigene Beobachtung, beim großen Cast die eigene Messung | der Cast ist unterbrechbar, zu kurz, oder ausserhalb des Ein-GCD-Fensters |

**Kein Alleinstand, aber eine vollstaendige Ebene.** Jede proaktive Stelle hat einen reaktiven
Nachbarn: Fällt die Vorhersage aus, kommt die Abwehr **spaeter**, naemlich erst, wenn der Cast
laeuft und den Vorfilter passiert hat. Das ist der Unterschied zwischen „vor dem Einschlag
gedeckt" und „waehrend des Einschlags gedeckt". Ganz aus fällt sie, wo auch die reaktive Ebene nichts sieht: ohne
Wirkbalken, bei einem unterbrechbaren oder zu kurzen Cast und außerhalb des Ein-GCD-Fensters (Grenze in „Die eigene
Messung ersetzt BossModReborn dort, wo sie es kann“).

**Gruppenminderungen nur über diese Ebenen.** Feint, Addle und Reprisal fallen bei jedem Job allein in den
Abwehrpfaden: für einen angekündigten oder gemessenen Treffer und, ohne Modul, über die Gegnerzahl („Der Ausfall ist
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
  alle beim nächsten Raidwide gegen eine für einen Einzelnen jetzt zu tauschen, und vor einem Raidwide steht die Gruppe
  meist beisammen.
- *Demontage des Maschinisten* zählt „Restrict mitigations to not overlap" ebenso gegen die ganze Familie: Ihr Text
  nennt Minderungen, nicht eigene, und eine fremde Troubadour überlappt wie das eigene Tactician.

**Der Ausfall ist still, und das ist der eigentliche Mangel.** Beide Ausfallarten — kein Modul, oder
ein Modul, das Raidwides nicht fuehrt — erreichen den Baum als `float.MaxValue`, und jede Pruefung
gegen ein Zeitfenster liest das als „es kommt nichts". Eine ausbleibende Minderung sieht damit aus
wie ein ruhiger Kampf. Die Diagnoseseite „BMR Data" nennt das aktive Modul und, je
Ereignisart, ob es dafuer ueberhaupt eine Vorhersage liefert. Ohne Modul hält `ShouldSustainMitigationDebuff`
die Gegner-Debuffs über die Gegnerzahl (`MitigationSustainHostileCount`) aufrecht, weil Trash meist kein Modul hat:
sobald der Debuff auf dem Ziel fehlt oder in so vielen GCDs endet, wie die Einstellung der Aktion nennt („Number of
GCDs before the DOT/Status effect is reapplied"; keine feste Zahl an der Einstellung vorbei, A340).

**Seine Begruendung, woertlich:** „daher die eigene liste mit dem aoe-schadensausmaß.“ Die Messung je
Aktion ist als **Ersatz** fuer die fehlende Verlaesslichkeit gedacht, nicht als Zusatz — und sie
beantwortet zudem eine Frage, die BMR gar nicht stellt: wie hart der Treffer ist.

**Die eigene Messung ersetzt BossModReborn dort, wo sie es kann: im Cast (A311).** Eine gemessene Größe sagt, wie hart
ein Treffer ist, nicht wann er kommt. Den frühesten Zeitpunkt ohne BossModReborn liefert der Beginn des Casts; ab dort
antwortet die reaktive Ebene, und sie liest die Messung bereits: das Zurückhalten kleiner gemessener Flächen („Skip
mitigation for small area casts"), große unterbrechbare Casts (`IsHostileCastingLargeArea`, Konzept 13), die Vorausheilung
und die Plan-Rechnung der Tanks (Konzept 09). Erhoben: Jede der acht Rotationen mit einem `BMRShouldRefreshBefore`-Zweig
(vier Tanks, Barde, Maschinist, Tänzer, Beschwörer) hat dahinter einen Zweig, der beim laufenden Cast drückt; keine Regel
hängt allein an der Vorhersage. Die proaktive Ebene vor dem Cast lässt sich aus der Messung nicht bauen, weil ihr der
Zeitpunkt fehlt. **Grenze:** Ein Treffer ohne Wirkbalken und ohne Modul ist vorher nicht zu sehen; dort bleibt nur die
Heilung danach. Einen Kampfverlauf zu lernen (Zeit vom Beginn oder von einem Cast bis zum Treffer) wäre ein eigenes
Vorhaben, nicht beauftragt. Die einfachere Form, die Daedalus baut – je Mitglied aus den Abständen früherer Spitzen die
nächste vorhersagen (`DamageTrendService.PredictNextSpike`, ab drei Spitzen) –, fände in seinen Mitschnitten nichts, was
RSR nicht schon sieht (A596): Von 4.212 Treffern ab 20 % der maximalen LP auf Mitglieder (25.10. bis 05.11.2026) kehren
nur 9 Reihen ohne Wirkbalken derselben Quelle in festem Abstand wieder; 5 davon sind Auto-Angriffe im Takt von 3 bis 4 s,
die der gemessene Schadenseingang in der vorausberechneten Gesundheit schon trägt, eine ist unregelmäßig, und die
übrigen (Eissturm, 29,6 s) haben doch einen Wirkbalken, den eine andere Figur oder eine andere Aktions-Id zaubert. Die 9
sind eine Obergrenze, weil die Zählung Helfer nicht ihrer Quelle zuordnet. **Nicht gebaut, vorläufig:** Die Entscheidung
ruht nur auf seinen Mitschnitten; ob periodische Treffer ohne Wirkbalken und ohne Modul in anderen Inhalten (Savage,
Extreme, Ultimate, Inhalte außerhalb seiner Uploads) vorkommen, ist nicht erhoben (*Offen*, TODO, „Periodische Treffer
ohne Wirkbalken: Erhebung über alle Inhalte“).

### BMR sagt wann, nicht wie hart — und daran wird die Abklingzeit verschenkt

**Spielbeobachtung des Auftraggebers, Ewige Koenigin, Anfangsphase:** zwei Flaechenangriffe
nacheinander, erst ein kleiner, dann ein grosser. Die Vorhersage feuert auf den ersten, Schimmerschild
oder Tactician geht dafuer hinaus, und beim zweiten ist die Barriere aufgebraucht oder die Minderung
abgelaufen.

**Die Ursache steht in der Bedingung selbst.** `BMRShouldRefreshBefore` prueft die **Zeit** bis zum
naechsten Ereignis, ob der Status der Aktion bis dahin abgelaufen waere – bei Troubadour, Tactician und Shield Samba
der ganzen Familie, gleich von wem („Eine fremde Minderung derselben Familie zählt wie die eigene“) –, und für eine
übergebene Aktion, ob das Ausgeben die Reserve nimmt („Zwei Ladungen: Schimmerschild wartet trotzdem“). Eine Groesse
kommt darin nicht vor, und BMR liefert auch keine: Die Schnittstelle nennt den Zeitpunkt, nicht die
Wucht. **Das ist das Loch, das die Groessenbewertung offen laesst:** Der reaktive Weg fragt „ist
dieser Treffer eine Abklingzeit wert" (A108); der proaktive fragt es nur über die Zurückhaltung („Die Groesse eines
laufenden Casts ist bekannt“).

**Eine Barriere ist dabei der klarere Fall als eine Minderung**, und das folgt aus dem Unterschied,
den dieses Konzept ohnehin fuehrt: Sie gibt **feste Punkte** aus: Ein kleiner Treffer verbraucht davon so viel, wie er
austeilt, und dem grossen bleibt nur der Rest. Eine Minderung skaliert mit dem Treffer und geht nicht verloren — sie laeuft nur ab, bevor
der grosse kommt.

**Die Groesse eines laufenden Casts ist bekannt.** Sie wird je Aktion gemessen. Laeuft also gerade
ein bewertet **kleiner** Flaechencast, ist er der wahrscheinlichste Gegenstand einer Vorhersage, die
auf die unmittelbare Zukunft zeigt — und die proaktive Auffrischung kann auf das naechste Ereignis
warten. Gebaut hinter `Hold a predicted mitigation while a small cast is running`, **Vorgabewert
an**, mit `ProactiveMitigationHeld` als Sonde.

**Als Heuristik gekennzeichnet, nicht als Beweis:** Nichts hier belegt, dass die Vorhersage den Cast
meint, der gerade laeuft. Laeuft nichts, oder ist der laufende Cast nie gemessen worden, wird keine
Aussage getroffen und die Vorhersage befolgt.

*Offen, mit Preis* (TODO, „Zurückhaltung bei kleinem Cast: proaktive Zuordnung über den Beginn“): Die Flächenabwehr
ordnet dieselbe Frage genauer zu, über den Beginn des Casts („Eine Vorhersage, die mit einem kleinen Cast kam, öffnet die
Flächenabwehr nicht“); die proaktive Ebene nimmt jede Vorhersage als die des kleinen Casts, solange er läuft. Läuft ein
kleiner Cast, auch der eines Adds, während BossModReborn einen davon unabhängigen großen Raidwide vorhersagt, halten
Barde, Maschinist, Tänzer und Beschwörer ihre Minderung bis zum Ende des kleinen Casts; landet der große kurz danach,
kommt sie zu spät. Konstruktion: dieselbe Zuordnung über den Beginn für beide Ebenen, jeder unbekannte Fall befolgt die
Vorhersage, und dieselbe Grenze (weniger als ein Druckplatz zwischen kleinem und großem Treffer). Preis: Ein Modul, das
die Vorhersage nicht am Beginn des Casts anlegt, verliert die Zurückhaltung, und die Minderung fällt dort wieder auf den
kleinen Treffer.

#### Zwei Ladungen: Schimmerschild wartet trotzdem

**Schimmerschild wartet auf den großen Treffer, auch mit zwei Ladungen.** So sagt es der Text der Option, und er bindet:
„Stops a mitigation that fires from a BossMod prediction from being spent on a small area cast when a bigger one is
coming right behind it … Radiant Aegis, Tactician, Troubadour or Shield Samba wait for the second instead of being
eaten by the first." Zwei Ladungen hat er ab Stufe 88 („Enhanced Radiant Aegis [480]: Maximum Charges: 2", Angabe des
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

### Die Regel bewertet sich selbst, statt eine Ablesung zu verlangen

**Vorgabe des Auftraggebers, und sie gilt hier zum zweiten Mal:** „entscheidung immer im spiel, nicht
retroperspektive auswertung.“ Ein Zähler, den jemand lesen und berichten muss, kostet je Zahl einen
Kampf, ein Ablesen, einen Bericht und eine Runde.

**Die Zurückhaltung trifft eine prüfbare Vorhersage:** „Das Ereignis, auf das die Vorhersage zeigt,
ist nicht der kleine Cast, der gerade läuft — es kommt noch ein größerer.“ Die nächsten Sekunden
beantworten das. Der Effekt-Handler sieht jeden eingehenden Treffer; kommt innerhalb der Statusdauer
einer auf Höhe der großen Barriere, war die Zurückhaltung richtig, sonst hat sie eine Minderung
verschenkt.

**Und die Regel handelt nach ihrem eigenen Ergebnis:** Unterhalb des Break-even des Tauschs, den sie macht, hält sie
nicht mehr zurück. Er ist keine gesetzte Zahl: Richtig gehalten deckt die Minderung den großen Treffer (Gewinn G),
falsch gehalten fehlt sie am kleinen (Verlust V); das Halten lohnt, solange die Quote richtiger Zurückhaltungen über
V/(G+V) liegt. Das sind 50 % nur, wenn beide Treffer gleich groß sind; weil die Minderung mit dem Treffer skaliert und
der große größer ist, liegt der Break-even darunter, und „öfter falsch als richtig“ ist nicht das Maß.

*Offen, mit Preis* (TODO, „Zurückhaltung bei kleinem Cast: Erfolgsmaß, Break-even und Sonde“): Das Erfolgsmaß „auf Höhe
der großen Barriere“ trägt nur beim Schimmerschild; Tactician, Troubadour und Shield Samba sind keine Barriere. Und ein
großer Treffer, der landet, solange noch gehalten wird, zählt nach dem Wortlaut als Erfolg, obwohl die Zurückhaltung ihn
ungedeckt ließ. Je Kampf tritt die Lage nur wenige Male ein; ohne Mindestzahl entscheidet der erste Fall für den Rest.
Konstruktion: (1) richtig, wenn nach dem Ende des kleinen Casts und dem Druck der gehaltenen Minderung innerhalb ihrer
Wirkdauer ein Treffer landet, den die Größenregel des Cast-Wegs als minderungswürdig wertet; falsch, wenn ein solcher
landet, solange noch gehalten wird, oder keiner kommt; (2) Break-even V/(G+V) aus den gemessenen Größen beider Treffer;
(3) eine Mindestzahl von Fällen, bevor die Wertung entscheidet, hergeleitet aus der Zahl der Fälle je Kampf. Preis: Bis
zur Mindestzahl hält die Regel ohne eigenes Urteil, also nach ihrer Voreinstellung; ist die Zuordnung in einem Modul
falsch, fehlt die Minderung an den ersten großen Treffern. Die Bilanz gilt je Kampf und wird mit
`DataCenter.ResetAllRecords` verworfen; sie von einem Boss in den nächsten zu tragen hieße, den einen
nach dem Muster des anderen zu beurteilen.

**Die Anzeige ist damit Zweitverwertung, nicht Zweck** — sie meldet das Urteil, das die Regel bereits
gefällt hat, und nennt ausdrücklich, wenn die Regel sich selbst stillgelegt hat.

#### Die genaue Frage lässt sich nicht stellen, und das ist gemessen

**Naheliegender waere:** erheben, auf **welches Ereignis** die Vorhersage anspielt, dessen Bewertung
in der eigenen Liste nachschlagen und nur bei „gering" aussetzen. Der Auftraggeber hat genau das
vorgeschlagen. **Die Information existiert auf der Gegenseite nicht** — geprueft an
BossmodReborns Quelltext am 20.09.2026, nicht angenommen:

| Endpunkt | Was er zurueckgibt | Aktionsbezug |
|---|---|---|
| `Timeline.NextRaidwideIn` | `module.StateMachine.NextTransitionWithFlag(StateHint.Raidwide)` — ein **Zustandsuebergang**, den der Modulautor als Raidwide markiert hat | keiner; es gibt keinen Cast dahinter |
| `Hints.NextRaidwideDamageIn` | Aktivierungszeit des ersten `PredictedDamage`-Eintrags dieses Typs | keiner; `DamagePrediction` (BossModReborn) traegt genau `Players`, `Activation`, `Type` |

**Und selbst mit Groessen waere der gemeldete Fall nicht zu loesen:** Die Vorhersageliste wird nicht
herausgegeben. Jeder Endpunkt liefert den **ersten** passenden Eintrag. „Es kommen zwei, der zweite
ist der grosse" ist ueber die Schnittstelle nicht lesbar.

**Daraus folgt die Bauform, nicht aus Bequemlichkeit:** Was gerade laeuft, ist die einzige
Groesseninformation, die in diesem Moment vorliegt. Die Regel ist deshalb so gut, wie diese Zuordnung
trifft — und nicht besser.

### Wann eine BossModReborn-Vorhersage ihn betrifft

**Eine Raidwide-Vorhersage öffnet die Abwehr, wenn sie ihn oder seine Gruppe trifft oder nicht sagt, wen, und nicht
mit einem klein bewerteten gelisteten Cast kam** (Flächenabwehr: „Eine Vorhersage, die mit einem kleinen Cast kam, öffnet
die Flächenabwehr nicht“; Auffrischung davor: „BMR sagt wann, nicht wie hart — und daran wird die Abklingzeit
verschenkt“). Eine weitere Zurückhaltung gibt es nicht. Eine Ankündigung ist nach seiner Spielweise der Grund für Schutz, und
BossModReborn sagt zu einer Vorhersage nur, wann und wen, nicht welche Aktion (Tabelle in „Die genaue Frage lässt sich nicht stellen, und das ist gemessen“). Was darüber hinaus zu
prüfen wäre, lässt sich an dieser Schnittstelle nicht prüfen, ohne die Abwehr vor echten Raidwides mitzunehmen
(„Ausgeschlossen").

**Wen sie trifft** (`BossModUpdater`, A273): Eine Raidwide-Vorhersage, die nennt, wen sie trifft, und weder ihn noch
mehr als ein Gruppenmitglied einschließt, ist kein Flächentreffer auf diese Gruppe. BossModReborns eigener Typ sagt
„expected to hit everyone and deal minor damage; also used for spread components". Er ist zugleich der Typ jeder
Vorhersage, die ein Baustein ohne eigenen Typ anlegt: Türme für ihre Abnehmer, Köder für die Geköderten, ein
Sturmangriff für die, die in seiner Linie stehen (`AIHints.AddPredictedDamage` und seine Aufrufer, BossModReborn
be8ff77, gelesen 13.10.2026). Jeder Eintrag führt die Maske der Getroffenen, je Baustein über alle Türme, Köder oder
Spreads zusammen. Lesbar ist sie nur für den ersten Eintrag der Liste; ist der ein Raidwide, ist er auch der erste
Raidwide, weil die Liste nach Zeitpunkt sortiert ist. Plätze 0 bis 7 sind die Gruppe, Platz 0 er (`PartyState`).
Dieselbe Lesart wie beim Cast (Konzept 13, „Wen ein gelisteter Flächencast erreicht", A218) und beim Tankbuster (A220).

Im Kampf: Ein Turm, ein Köder oder ein Sturmangriff auf einen anderen öffnet weder die Flächenabwehr noch die
Auffrischungen davor. Trifft er zwei aus der Gruppe, bleibt die Gruppenminderung. Die eigene Abwehr (Schimmerschild,
die Abwehr, die nur ihn schützt) fällt nur, wenn er selbst darunter ist (`BMRRaidwideHitsPlayer`, gelesen in
`AreaHitReachesPlayer` und `SMN_Reborn.RadiantAegisAheadOfRaidwide`). Unbekannt bleibt die Maske, wenn ein anderer
Eintrag vorn steht oder die Vorhersage aus der Zeitleiste kommt; die Zeitleiste ist eine Zustandsmarkierung des
Modulautors („someone better press some save") ohne Getroffene. Dann gilt die Vorhersage als Treffer auf jeden. Jede
Abwehrzeile im Protokoll nennt Modul, Endpunkt und „hits you".

**Anlass, sein Protokoll vom 04.–10.10.2026** (A272, A275): Allein über BossModReborn geöffnet wurde die Abwehr bei
174 Vorhersagen, gebündelt nach dem vorhergesagten Zeitpunkt; bei den meisten steht im Protokoll kein Treffer auf
ihn. Was sie waren, ist aus dem Protokoll nicht bestimmbar, weil es weder Modul noch Endpunkt noch Maske nennt. Zwei
Erklärungen sind am Quelltext belegt: Türme, Köder und Spreads auf andere (die Maske der Getroffenen), und ein FATE-Modul in
Occult Crescent, das nach seinem Weggang weiterläuft (am Quelltext gefolgert, `TODO.md`, Adressat BossModReborn).
Eine dritte ist offen: Im Kampf gegen Necrophobia (Forked Tower: Magic, 10.10.2026) steht von 12:32 bis 12:44 kein
Treffer auf ihn, während sieben Raidwides vorhergesagt wurden und Necrophobias Tankbuster zweimal gemessen wurde.
BossModReborn führt für diesen Kampf den Raidwide Hail of Hellflares, dessen Schaden von Hilfsfiguren kommt. Dasselbe
Bild im Critical Engagement Dark Artistry (Occult Crescent, 17.10.2026): vier Vorhersagen für Düsterflare (Dark Flare;
im Modul ein Raidwide auf einen Cast des Bosses an sich selbst, den Schaden bringt eine Hilfsfigur ohne Cast),
Abwehr, Abschütteln und Reflexion gingen hinaus, und im ganzen Kampf steht kein Treffer auf ihn. Ob er nicht
getroffen wurde oder das Protokoll die Quelle nicht sieht, ist nicht bestimmt. Am Quelltext belegt ist ein Weg für
das Zweite: ECommons löst die Quelle über die Objekttabelle auf, und einen Satz ohne auflösbare Quelle verwirft der
Effekt-Handler für Schadensaufnahme und Messung (`Watcher.ActionFromEnemy` endet ohne Quelle), nicht ohne Zeile: Das
Protokoll schreibt jeden Treffer aus einer Quelle, die RSR nicht als Gegner liest, auch aus einer, die die
Objekttabelle nicht hält (`TraceHitFromUnreadSource`, A299). Sein Protokoll vom 18.10.2026 belegt einen zweiten Weg: Alle
47 Treffer des Dungeonbosses Hammerschädel kamen aus Figuren in der Objekttabelle, die nur Kämpfer als Gegner zählte;
Teile eines Gegners oder Figuren ohne Unterart fielen heraus, ebenso die Helfer von Prüfungen, Raids und Dungeons mit
Unterart 11 (in seinen Protokollen vom 19.–22.10.2026 127 Aktionen, bis 88 % auf acht Mitglieder). Der Handler liest
jede Figur der Gegnerseite (`ObjectHelper.IsEnemySideFigure`, A327, A334), und die Protokollzeile nennt bei einem
verbliebenen Fall Unterart und Anvisierbarkeit. Ob Necrophobia und Düsterflare derselbe Fall waren, ist nicht
bestimmt (Schluss naheliegend, nicht belegt); „kein Treffer im Protokoll" ist für diese Kämpfe kein sicheres Maß für
„Fehlvorhersage". Seine Frage vom 13.10.2026, ob es Raidwides waren oder Flächen, außerhalb derer er stand, führte zur
Maske.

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
- *Gehalten wird nur*, wenn jeder dieser Casts gelistet und gemessen ist, keiner die Gruppenminderung verlangt
  (dieselbe Größenregel wie der Cast-Weg, `AreaShareCallsForMitigation`) und alle noch gewirkt werden. Nach ihrem Ende
  kann hinter der Vorhersage ein späterer Treffer stehen; dann antwortet der Zweig auf sie. Jeder unbekannte Fall –
  kein Cast kam mit der Vorhersage, einer ist ungelistet oder ungemessen – öffnet.
- `DefenseTrace.log` schreibt je Vorhersage „area defence held: … came with …, rated …". Eine Selbstbewertung wie die
  der proaktiven Zurückhaltung hat diese Zurückhaltung nicht, obwohl der Abschnitt „Was ein Baustein mehrfach trägt“
  für jede Regel dieser Familie eine Sonde verlangt, die zur Laufzeit erhebt und bewertet. Trifft die Zuordnung in einem
  Modul falsch, hält die Flächenabwehr bei jeder Wiederholung erneut, und die Gruppe nimmt den großen Treffer ungemindert
  (*Offen, mit Preis*, TODO, „Zurückhaltung bei kleinem Cast: Erfolgsmaß, Break-even und Sonde“; Konstruktion und Preis
  wie in „Die Regel bewertet sich selbst, statt eine Ablesung zu verlangen“).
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
  Eingetroffene Vorhersagen von 0–1 % bekommen deshalb dieselbe Abwehr wie große, wenn kein klein bewerteter Cast
  mit ihnen kam (siehe „Eine Vorhersage, die mit einem kleinen Cast kam").
- *Vorhersagen eines Moduls verwerfen, in dessen Arena er nicht steht* — ändert in seinem Inhalt nichts. In
  Occult Crescent werden die Module der Critical Engagements (30 von 30) und des Forked Tower: Magic (4 von 4) nur
  aktiv, wenn er beim Pull in der Arena steht (`CheckPull`), und die Arena eines FATE-Moduls (24 von 24,
  `OpenWorldFate`) wandert mit dem Spieler. Den Fall, den sie fangen sollte — ein Kampf, den er verlassen hat —,
  sieht die Arena deshalb gerade beim FATE nicht.

**Grenzen:**
- Ein Raidwide hinter einem Einzelmechanismus auf einen anderen, der zur selben Zeit oder kurz davor fällt, ist bis
  zu dessen Auflösung unsichtbar. Löst der Einzelmechanismus so kurz vor dem Raidwide auf, dass ein Druck den
  Snapshot nicht mehr erreicht (der Mindestvorlauf der Leser, `DataCenter.PressReachesBeforeSnapshot`, A319), kommt
  der Raidwide über BossModReborn gar nicht mehr; der Cast-Weg bleibt.
- Ohne Modul fehlt die Vorhersage ganz, und es bleibt der reaktive Weg.

### Gegner-Debuffs am Tankbuster und am Raidwide

**Geltender Stand (A244):** Ein Tank hält Reflexion in seiner Einzelabwehr zurück, wenn alle vier Bedingungen gelten:
- ein Tankbuster trifft ihn;
- seine eigene große Minderung, Schutzwall oder eine Unverwundbarkeit läuft schon (`StatusHelper.RampartStatus`);
- BossModReborn sagt einen Raidwide an, der nach dem Ende der Reflexion und vor ihrer neuen Bereitschaft landet;
- weder er noch ein Tank steht in Gefährdungsklasse 1.

In jeder anderen Lage fällt Reflexion wie ohne diese Regel. Das gilt für alle vier Tanks (`HoldReprisalForRaidwide`, zentral).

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
  10 s), deckt ein rechtzeitig gelegter Debuff beide, gleich in welcher
  Reihenfolge. Hier gibt es nichts zu entscheiden; der Code tut es bereits, weil der Debuff beim ersten der beiden
  fällt.
- Eine Wahl gibt es nur, wenn der zweite Treffer nach dem Ende des Debuffs und vor seiner neuen Bereitschaft landet
  (Reflexion 60 s, Zermürben und Stumpfsinn 90 s).

**Quellen zum Fall mit Wahl:**
- The Balance, „Becoming a better tank": Gruppenwerkzeuge der Tanks, Reflexion eingeschlossen, gehören „most of the time"
  auf raidweiten Schaden, „since reducing damage on everyone at once is more valuable than reducing damage only on
  yourself".
- Für den Tankbuster hat der Tank eigene Werkzeuge: eine große Minderung oder Schutzwall, dazu die kurzen.
- Akhmorning, „Raiding Fundamentals" (Gemeinschaftsquelle):
  - Ein Debuff muss liegen, bevor der Treffer festgelegt wird, also während des Zauberbalkens. Zwischen dem Ende des
    Balkens und dem Schaden gelegt, wirkt er nicht.
  - Schaden, den unsichtbare Hilfsfiguren austeilen, mindert ein Debuff auf dem sichtbaren Boss „usually" nicht; es
    gibt Ausnahmen (E7S).

**Die Fälle mit Wahl und ihre Entscheidung nach seinem Kriterium:**

| Lage | Tank ohne Debuff am Tankbuster | Gruppe ohne Debuff am Raidwide | Entscheidung |
|---|---|---|---|
| eigene große Minderung oder Schutzwall läuft | gedeckt; die 10 % fehlen ihm, die Deckung trägt | jedes Mitglied verliert 10 %, kein persönliches Werkzeug dieser Größe | **halten** für den Raidwide |
| keine eigene Deckung (alles verbraucht) | ernste Bedrängnis möglich (ohne Messung gilt ein angesagter Tankbuster als möglicherweise tödlich, Konzept 09) | wie oben | **an den Tankbuster** |
| Spieler oder ein Tank in Gefährdungsklasse 1 | — | — | an den Tankbuster (die Rückhaltung weicht) |
| Tankbuster auf einem anderen Tank | seine Deckung ist am Mitglied lesbar (Status mit Restzeit), wird aber nicht gelesen | wie oben | an den Tankbuster (*Offen, mit Preis*, unten) |
| Pull | — | — | ohne Rückhaltung (kein Tankbuster, Reflexion trifft das ganze Rudel) |
| kein Modul oder keine Raidwide-Ansage | — | Raidwide nicht bekannt | an den Tankbuster |

*Offen, mit Preis* (TODO, „Rückhaltung der Gegner-Debuffs: Deckung des anderen Tanks und der Schadensausteiler nicht
gelesen“): Nach seinem Kriterium entscheidet, ob der Getroffene ohne den Debuff in ernste Bedrängnis kommt; das gilt für
den anderen Tank wie für ihn selbst. Trägt der andere Tank seine große Minderung, Schutzwall oder eine Unverwundbarkeit
über den Treffer hinaus, geht Reflexion heute trotzdem an den Tankbuster, und der Raidwide danach trifft jedes Mitglied
ohne die 10 %. Konstruktion: dieselbe Bedingung 2 für den Getroffenen, am Mitglied gelesen, mit einer Restzeit über den
vorhergesagten Treffer hinaus. Preis: Ohne Messung der Tankbuster-Größe gilt der andere Tank unter Rampart als gedeckt
wie der Spieler selbst; dasselbe Restrisiko, das die Regel für ihn schon trägt.
**Grenzen:**
- *Hilfsfiguren:* Kommt der angesagte Raidwide von einer Hilfsfigur, wirkt Reflexion dort vermutlich nicht. Dann hält
  die Regel umsonst; der Tank war am Tankbuster gedeckt, verloren sind 10 % an ihm. Ob ein Raidwide von einer Hilfsfigur
  kommt, misst RSR nicht. Das Protokoll nennt je Landung die getroffenen Gruppenmitglieder (A242); im 48-Spieler-Inhalt
  landeten die gelisteten Casts nur auf ihrem Wirkenden, der Treffer kam als gleichnamige Folgeaktion oder gar nicht
  (A272, Konzept 13).
- *Andere Spieler:* Ein zweiter Tank kann den Raidwide mit seiner Reflexion decken. Das ist Verhalten eines anderen
  Spielers, kein tragender Grund.
- *Zermürben und Stumpfsinn:* Die Einzelabwehr eines Schadensausteilers öffnet für einen Tankbuster auf ihn selbst; ihre
  Debuffs fallen dabei ohne diese Rückhaltung. Gedeckt im Sinne der Regel kann aber auch er sein: der Mönch unter Riddle
  of Earth (20 %, 10 s, 120 s Abklingzeit), Schwarzmagier, Ninja, Piktomant und Beschwörer unter ihrer persönlichen
  Barriere (Manaward 30 %, Shade Shift, Tempera Coat und Schimmerschild 20 % der maximalen LP); Third Eye, Tengentsu und
  Arcane Crest decken mit 10 % weniger als die große Minderung eines Tanks. Nach „Universell zuerst“ gehört die
  Rückhaltung deshalb auf die Ebene aller Rollen, „gedeckt“ je Rolle aus ihrer eigenen Deckung (*Offen, mit Preis*, TODO,
  „Rückhaltung der Gegner-Debuffs: Deckung des anderen Tanks und der Schadensausteiler nicht gelesen“). Preis: Eine
  Barriere deckt Punkte, keine Quote; ob sie den Tankbuster trägt, hängt an dessen Größe, und ein gehaltener Debuff fehlt
  dann einem Spieler, der weniger aushält als ein Tank. Die Lage ist selten, weil Tankbuster in Gruppeninhalten Tanks
  treffen.

**Belege aus seinen Protokollen vom 01.10.2026:** Krieger, Restaurierter Löwe. Tankbuster kamen etwa alle 61 s und
trafen ihn mit 30–47 % unter einer großen Minderung, mit 85 % ohne. Seine Raidwides wurden mit bis zu 37 % gemessen
(Klosterdämon). Unter seiner eigenen Deckung ist der Tank also nicht in ernster Bedrängnis; die Gruppe verliert am
Raidwide 10 % jedes Mitglieds.

**Verworfen:**
- „An den Tankbuster, weil er sicher und sofort kommt" (C105). Ein angesagter Raidwide ist
  ebenso angekündigt, und die Reihenfolge der beiden ist nicht fest.
- „Zurückhalten, sobald ein Raidwide angesagt ist", ohne Blick auf die eigene Deckung. Das ließe einen ungedeckten Tank
  am Tankbuster ohne Reflexion.
- Die gemessene Tankbuster-Höhe als Voraussetzung. Die eigene Deckung beantwortet die Frage seines Kriteriums ohne
  sie, auch für ungemessene Tankbuster.

**Im Tankbuster-Plan dieselbe Regel (A302):** Für einen gemessenen Tankbuster ist Reflexion dann ein vorbehaltenes Glied;
gewählt wird zuerst das billigste Bündel ohne sie, und nur wenn keines ohne sie überlebt, geht sie (Konzept 09,
„Reflexion für den Raidwide"). Nähme der Plan sie als billigstes Glied, fehlten am Raidwide jedem 10 %.

## Wann Lux Solaris zündet

**Sachstand der Regel, aus seinen Vorgaben vom 26.09.2026 (A151 bis A153), umgesetzt in A154 bis A156**
(`SMN_Reborn.LuxSolarisDecision`, gefragt von allen drei Wegen).

**Was Lux Solaris ist.** **Hinweis des Auftraggebers:** Lux Solaris ist eine Point-Blank-Flaeche vom
Wirkenden aus, wie Holy beim Weissmagier. Die Wirktexte stuetzen das gleich: Holy trifft „all nearby
enemies", Lux Solaris heilt „own HP and the HP of all nearby party members". Im Baum gehoeren beide
damit in die Zweige fuer Flaechen mit Reichweite 0 — Holy in den feindlichen, Lux Solaris in das
freundliche Gegenstueck (`ActionTargetInfo.FindTarget`). Eine reaktive Flaechenheilung um den Beschwoerer (Wirktext 36997: „Restores
own HP and the HP of all nearby party members", Heilpotenz 500), wirkbar nur unter Refulgent Lux, das
Summon Solar Bahamut fuer 30 s gewaehrt (36992). Kein Schild, keine Minderung: Was sie vor einem Treffer
tut, zaehlt nach dem Treffer nicht mehr. Sie kostet kein MP und keinen GCD, nur einen
Einschiebeplatz, und sie ist eine Beigabe — ungenutzt verfaellt sie mit Refulgent Lux.

**Die Regel, in der Reihenfolge der Pruefung:**

1. **Verbote zuerst** (Vorgabe 2: „negativvorgaben wie nicht casten, weil sonst schaden eingeht,
   muessen beachtet werden"). Lux Solaris faellt auf keinem Weg:
   - unter **Shackled Healing** (Status 4564: „Use of HP-restoring actions will inflict Shackles of
     Penitence on those nearby"), solange ein anderes Gruppenmitglied in der Naehe steht — die Strafe
     traefe die Umstehenden;
   - unter **Scalebound** (1495: „unable to heal wounds via any method save mega potions") — die
     Heilung wirkt nicht;
   - solange ein Dunkelritter im **Living-Dead-Fenster** gehalten wird und im Radius steht (Vorgabe 5:
     „bei living death ist es aber im wahrsten sinne toedlich") — die Heilung naehme ihm den Ausloeser.
     **Auch dann, wenn ein anderes Mitglied in Gefaehrdungsklasse 1 steht, und auch vor dem Verfall**
     (seine Entscheidung vom 26.09.2026): In Savage und Extreme ist Living Dead die Antwort auf einen
     Tankbuster, ein toter Tank ist meist der Wipe, und die Mechanik hat Vorrang vor der Heilung eines
     anderen Mitglieds — zumal ein Tankbuster selten mit einem Flaechenangriff zusammenfaellt und die
     Aggro beim Tank liegt. Lux Solaris wird aufgehoben, bis Walking Dead eintritt, und heilt dann mehrere
     einschliesslich des Tanks (Punkt 2). Verfaellt Refulgent Lux waehrend der Sperre, ist das der
     hingenommene Preis. Fuer die Heilaktionen der Heiler bleibt Konzept 09: Dort trifft eine
     Flaechenheilung den Traeger als Nebenwirkung, weil die Gruppe vorgeht; Lux ist eine Beigabe.
     **Beide Stellungen des Schalters:** Die Sperre folgt `IsHeldForDeathTrigger`, also
     `WithholdHealingForLivingDead`. Ist der Schalter aus, will der Spieler den Tod als Ausloeser nicht —
     RSR zuendet Living Dead dann auch als letzte Rettung (Konzept 09) —, und Lux sperrt nicht.
2. **Nur im Radius** (Vorgabe 4: „eine umkreispruefung ist immer sinnvoll"). Jeder Bedarf wird an den
   lebenden, heilbaren Mitgliedern **im Wirkradius um den Beschwoerer** gemessen, nie an der ganzen Gruppe.
   Den Radius liefert das Spiel (`EffectRange`). Ist im Radius niemand verletzt, faellt nichts.
   **Die eigene AoE-Anzahl der Aktion gilt fuer jeden Wurf**, den Heilbefehl eingeschlossen: Ihr
   Einstellungstext „Targets needed to use this action" bindet, und ein Ziel einer Heilung ist
   ein Verletzter — so zaehlt der allgemeine Flaechenheil-Zweig (`GetCanAffects` laesst bei einer Heilung
   die Vollen weg) und wendet die Zahl auf jede Verwendung an. Ab Werk 1: „jemand im Radius ist verletzt".
   Ein Dunkelritter unter **Walking Dead** zaehlt dabei als Verletzter (Vorgabe 5: „lieber casten, bevor
   lux solaris ungenutzt verfaellt, vor allem, wenn auch noch andere gruppenmitglieder davon geheilt
   werden") — anders als bei den Heilaktionen der Heiler (Konzept 09), weil Lux sonst verfaellt.
3. **Normalfall: ohne Ueberheilung** (Vorgabe 6). Lux Solaris faellt,
   - wenn **dem Beschwoerer selbst** mindestens eine volle Heilung fehlt („wenn ich schaden erleide und lux
     solaris mich damit nicht ueberheilt, ist lux solaris korrekt angewendet"), oder
   - wenn **jedem anderen** Mitglied im Radius mindestens eine volle Heilung fehlt („erst lux solaris
     anwenden, wenn es auch bei allen anderen gruppenmitgliedern im radius nicht ueberheilt"); steht
     niemand anderes im Radius, gilt dieser Fall nicht.
   Die Heilmenge ist die gemessene („Die Heilmenge ist gemessen, nicht aus der Potenz gerechnet“), nicht die Potenz.
4. **Ausnahme: bedrohlich geringe Gesundheit** (Vorgabe 6). Steht ein Mitglied im Radius in
   Gefaehrdungsklasse 1 (Konzept 07: effektive Gesundheit auf oder unter `HealthForDyingTanks`), faellt
   Lux sofort, ohne Ruecksicht auf Ueberheilung. Das Mass ist das vorhandene der Heilkette, keine neue
   Zahl.
5. **Ausnahme: kurz vor dem Verfall** (Vorgaben 1 und 6). Vor Ablauf von Refulgent Lux zaehlt nur, ob die
   Heilung ueberhaupt etwas bewirkt: Ist im Radius irgendjemand verletzt, **auch wenig**, faellt sie.
   Dabei wird gewichtet (Vorgabe 1: „minor heilung oder andere aktion"): Eine solche Kleinheilung nimmt
   keinen Platz, den eine Aktion braucht, die durch Aufschub an Wert verliert. Faellt Lux dadurch
   ungenutzt weg, ist das der geringere Verlust.
   **Erhoben (A152):** Das Verfallsfenster liegt 15 bis 30 s nach der Beschwoerung, also hinter der
   Demi-Phase; die Zweige der Demi (Energy Siphon, Enkindle, Sunflare, Deathflare) greifen dort nicht.
   Schutzaktionen, Heiltrank und Heilflaggen stehen im Dispatch vor `AttackAbility`, sie verdraengt Lux
   nie. Es konkurrieren die Schadens-Faehigkeiten der Primalphase:
   - **Fester / Necrotize** (Aetherflow): verlieren durch einen Platz Aufschub nichts; ein Ueberlauf
     droht erst, wenn Energy Drain wieder bereitsteht, und dessen Abklingzeit laeuft seit der
     Solar-Phase.
   - **Mountain Buster** (nur unter Titan's Favor): haengt an einem Status. Der naechste Topaz Rite
     ueberschreibt eine unverbrauchte Gunst: The Balance, Summoner Basic Guide (02.10.2026): „weave each proc
     immediately when you gain one, otherwise you will lose a use/'overwrite' it on the next cast of Topaz
     Rite"; der Job-Guide: „Effect of Titan's Favor ends upon execution of certain summoner actions". Zur
     Laufzeit ist es lesbar: Endet der Status vor dem naechsten Einschiebefenster, ist ein Gegner in
     Reichweite und ist Mountain Buster eingeschaltet und erlernt, verliert die Aktion durch Aufschub
     ihren Wert und geht vor. Ohne die letzte Bedingung nahme niemand den Platz, und Lux verfiele.
   - **Searing Flash** (unter Ruby's Glimmer) konkurriert kaum: Ausserhalb einer Demi wirkt die Rotation
     es auf einen sterbenden Boss und im letzten Einschiebefenster vor dem Ende von Ruby's Glimmer (A234);
     ihm sonst vorzugehen hielte Lux fuer eine Aktion, die nicht kommt (A155).
   Die Gewichtung lautet damit, ohne neue Zahl: Die Kleinheilung am Verfall geht vor jede
   Schadens-Faehigkeit, deren Wert durch einen Platz Aufschub nicht verfaellt, und hinter jede, deren
   ermoeglichender Status bis zum naechsten Fenster endet. In drei GCDs liegen rund sechs Plaetze; dass
   Lux dabei leer ausgeht, ist die Ausnahme (Schluss aus der Platzzahl, nicht gemessen).

**Eine Entscheidung fuer alle Wege.** Heilflagge (`HealAreaAbility`), `AttackAbility` und
`GeneralAbility` fragen dieselbe Entscheidung (`LuxSolarisDecision`); folgte jeder Weg einer eigenen Bedingung,
entschieden sie gegeneinander (A150). Ausgenommen ist nur der **manuelle Heilbefehl**: Er ist sein
ausdruecklicher Wunsch und prueft allein die Verbote aus Punkt 1 und die AoE-Anzahl aus Punkt 2 —
diese, weil ihr Einstellungstext jede Verwendung bindet.

**Folgen der Regel, bewusst hingenommen:**
- Vor der ersten bestaetigten Landung seit dem Gebietswechsel ist die Heilmenge unbekannt; dann greifen
  nur die Punkte 4 und 5.
- Die Vorausheilung vor einem angekuendigten Treffer („Heal ahead of an announced area cast") bedient
  Lux nicht, ausser ueber Punkt 4 oder wenn dem Beschwoerer oder jedem anderen im Radius eine volle
  Heilung fehlt — Lux ist
  reaktiv, die Vorausheilung bleibt Sache der Heiler.
- Ein Dunkelritter unter Walking Dead steht bei 1 HP in Gefaehrdungsklasse 1, solange `WithholdHealingForLivingDead`
  aus ist (ab Werk): Er gilt dann als ungeschützt (Konzept 07, „Gefährdungsklassen statt einer Kette von
  Kurzschlüssen“), und Lux faellt sofort. Ist der Schalter an, gilt er als geschützt und steht nicht in Klasse 1; Lux
  faellt dann über Punkt 3 oder 5, und er zaehlt dabei als Verletzter (Punkt 2). In beiden Stellungen ist das gewollt
  (Punkt 1, seine Entscheidung): die aufgehobene Heilung fuer mehrere, einschliesslich des Tanks.
- **Der Rand des Radius bleibt großzügig gezählt** (A340). Die Zielwahl rechnet Trefferfläche zu Trefferfläche
  (`GetCanAffects` über `TargetHelper.GetTargetsByRange`, Leser: die Flächenheilungen um den Wirkenden samt Lux Solaris
  und der Zielwahl daraus) und zählt ein Mitglied bis etwa einen Yalm jenseits des Radius mit. Für gegnerische Flächen
  auf Spielern entscheidet der Mittelpunkt des Modells (Akhmorning, „Raiding fundamentals"); ob dasselbe für eine
  eigene Heilung auf Mitglieder gilt oder ob deren Trefferfläche zählt, belegt keine Quelle (gesucht 24.10.2026). Ohne
  Beleg ändert RSR die Zählung nicht – sie könnte sonst einen Erreichten auslassen. Selbst nachmessen lässt es sich
  nicht verlässlich: Zwischen dem Moment, in dem der Server den Wirkbereich festlegt, und dem Effekt beim Client bewegen
  sich Mitglieder um mehr als dieses eine Yalm (Laufgeschwindigkeit rund 6 y/s, unbelegt). Im Kampf: Ein Mitglied am
  äußersten Rand kann mitgezählt werden, ohne geheilt zu werden.

**Die Heilmenge ist gemessen, nicht aus der Potenz gerechnet, und es zaehlt die kleinste.** 500 Potenz
sind von hier nicht in Lebenspunkte umzurechnen; der Effekt-Handler sieht jede eigene Heilung mit ihrem
Wert (`Watcher.ActionFromSelf`, `DataCenter.RecordHealEffect`). **Vorgabe des Auftraggebers:** Eine
Heilung kann kritisch und damit besonders gross ausfallen, ein Schild ebenso; fuer die Prognose der
Notwendigkeit zaehlt immer das **minimale** Heilpotential, nie das maximale. Gespeichert wird deshalb die
kleinste Heilung, die das ganze Potential zeigt — eine, die weniger heilte, als dem Ziel fehlte, oder jede,
sobald das Spiel nachweislich Ueberheilung mitmeldet. Der Wert gilt bis zum naechsten Gebietswechsel (die
Gegenstandsstufensynchronisation wird je Inhalt gesetzt), nicht nur bis zum Kampfende. Vorher ist er
unbekannt, und nur die Punkte 4 und 5 greifen. Ziele ausserhalb der Gruppenliste (Chocobo, NPC ohne
die NPC-Einstellung) werden nicht gemessen. **Grenze, bewusst behalten:** Ein Ziel mit gesenkter Heilwirkung drueckt das
Minimum fuer den Rest des Gebiets (Schluss, A155). Die Folge im Kampf: Lux haelt die Heilung fuer
kleiner, als sie ist, und faellt eher — mit mehr Ueberheilung, nie spaeter. Das ist die Richtung seiner
Vorgabe (minimales Potential); ein Ausreisserfilter wuerde sie umkehren und braeuchte eine neue Zahl
(A156).

**Selbstpruefung der Messung: gemessen wird nur, was der Gesundheitsanstieg bestaetigt.** Seine Frage
dazu: „nicht bei denen messen, die damit vollgeheilt sind, weil sonst eine ueberheilung nicht
festgestellt werden kann — oder kann sie festgestellt werden?" Sie kann, wenn die Gesundheit beim Effekt
bekannt ist: Meldet das Spiel einem Ziel mehr, als ihm fehlte, meldet es die Bruttoheilung, und dann
zeigt jeder Betrag das ganze Potential. Ob die Gesundheit beim Effekt noch die vor der Heilung ist, ist
nicht belegt — der vorhandene Code (`GetPartyMemberHPRatio`) rechnet mit beiden Reihenfolgen. Deshalb
haelt `DataCenter.RecordHealEffect` jeden Wurf mit Betrag und Gesundheit je Ziel zurueck, und
`GetPartyMemberHPRatio` bestaetigt ein Ziel erst, wenn seine Gesundheit um das steigt, was die Heilung
von dort aus hinzufuegen kann (Betrag, hoechstens bis voll). Gemessen werden nur bestaetigte Ziele;
was bis zum Ende des Effektfensters (`_effectEndTick`, dasselbe, das die Heilprojektion abwartet) nicht
bestaetigt ist, faellt heraus. Kam die Aktualisierung vor dem Effekt, steigt nichts mehr, und das Ziel
wird nicht gemessen; ein Treffer dazwischen verhindert die Bestaetigung ebenso — beides die sichere
Richtung. **Grenzen:** Eine fremde Heilung im selben Fenster kann ein solches Ziel faelschlich
bestaetigen; dann ist der Fehlbetrag zu klein angesetzt, und der Wurf gilt womoeglich als Bruttomeldung,
was das Minimum senkt (Lux faellt dann eher). Ein zweiter eigener Heilwurf im selben Fenster schliesst
den ersten vorzeitig ab.

Lux Solaris wird nicht über die Einstellung „Area heal around you" ausgelöst, sondern über `LuxSolarisDecision`
(Punkte 1 bis 5). Ihr Ziel ist der Wirkende; wen sie erreicht, zählt die Zielwahl der Flächenheilungen um den Wirkenden
(`GetCanAffects`, Punkt 2).

**Verworfen, mit Grund:** der groesste Einzelfehlbetrag der ganzen Gruppe als Ausloeser (A150: misst
ausserhalb des Radius, zuendet bei einem Mitglied, uebergeht den Living-Dead-Traeger); die Vorhersage des
Treffers (A149: fuer eine reaktive Heilung unnoetig); der geglaettete Mittelwert der Heilmenge (ein
kritischer Treffer verschob ihn).

**Verfallsfenster:** die letzten drei GCDs von Refulgent Lux, Upstreams Vorlauf, in `fixed_values.json` als Ausnahme
geführt (A340). Der Loop dazu (A154): Lux braucht einen Platz, hoechstens zwei Aktionen gehen nach Punkt 5 vor, also
drei Plaetze; bei zwei Plaetzen je Fenster sind das zwei Fenster, dazu das laufende, dessen Plaetze schon verbraucht
sein koennen — drei GCDs. Geht nur Mountain Buster vor (A155), reichten zwei GCDs. Die Praemisse „zwei Plaetze je
Fenster" ist nicht aus dem Spiel abgeleitet.

## Was ein Baustein mehrfach trägt

**Die Punkte dieser Konzeptfamilie haengen an weniger Bausteinen, als ihre Zahl vermuten
laesst.** Wer einen davon baut, schliesst mehrere Punkte zugleich — das ist der Grund, die Konzepte
gemeinsam zu lesen und nicht einzeln.

**Ein Wirkungswert je Aktion, aus dem eigenen Wirktext — er trug vier Punkte; erzeugt ist er (`DefensiveValues.g.cs`).**

| Punkt | Konzept | Was der Wert dort beantwortet |
|---|---|---|
| Vorausschau vor dem **ersten** Treffer | hier; für angekündigte, gemessene Treffer gedeckt durch den gemessenen Anteil (A340) | Wieviel Schaden der angekuendigte Einschlag traegt, bevor eine Beobachtung vorliegt |
| Wahl des Mittels nach Treffergroesse (Vorgabe 5) | hier; zurueckgebaut, kein Job haelt zwei Barrieren zur Wahl (A118) | Welche Barriere, welche Minderung den Treffer deckt |
| Die Minderungsbilanz kennt Betaeubung und Verlangsamung nicht | hier, „Die Luecke" | Um wieviel eine Drosselung den Strom senkt — am Code: `GetCurrentMitigationPercent` rechnet auf Gegnerseite Addle, Feint, Dismantle und Reprisal, dazu die Gruppenminderungen auf den Mitgliedern; Betaeubung und Verlangsamung nicht |
| Rueckstoss auch **als** Minderungswerkzeug | umgesetzt (A194, A236) | Dass seine Verlangsamung in derselben Groessenordnung wirkt wie Rampart |

Der Wert ist **erzeugbar**, nicht handzufuehren, und das ist gemessen statt vermutet: Im Lauf vom
19.09.2026 nennen **69** Wirktexte in `ActionId.resx` die Formel „reduces damage taken by X %“, mit
ausgeschriebenem Prozentsatz — 10, 15, 20, 25, 30, 40, 50 und 99 %; die Barrieren nennen ihren
Anteil ebenso (25 %, 15 %, 10 %). `RotationSolver.GameData` liest dieselben Blätter ohnehin aus. Das unterscheidet ihn von der hier verworfenen
Statussatz-Tabelle, deren Einwand die Pflege war.

**Die Schadensart aus BossModReborn ist benutzbar.** `PredictedDamageType` kommt als `int` ueber die
IPC-Grenze und wird direkt in das eigene Enum gecastet — ein Vertrag ohne Compilerpruefung (`.claude/rules/code.md`,
„Verträge“). Gemessen am 20.09.2026 gegen
`BossMod/BossModule/AIHints.cs`: **beide Enums stimmen** (`None, Tankbuster, Raidwide, Shared` und
`Normal, Pyretic, NoMovement, Freezing, Misdirection`). Damit ist `BMRDamageType` eine belastbare
Groesse und keine Wette mehr — sie trennt Tankbuster von Raidwide und beantwortet damit
**Einzel- gegen Flaechenabwehr**, nicht physisch gegen magisch. Letzteres liefert sie nicht; deshalb
gewichtet die Minderungsbilanz Addle und Feint binaer.

**Der gemessene Wert einer eigenen Heilung — dieselbe Bauform, die andere Haelfte der Frage.** Das
Schadenspotential je Gegneraktion sagt, wie gross der Treffer ist; `GetObservedHealPerCast` sagt, wie
weit die eigene Antwort reicht. Erst beide zusammen beantworten Vorgabe 5 in Punkten statt in
Kategorien: Ob eine Heilung den Fehlbetrag schliesst, ob sie ueberheilt, und ob Heilung allein
reicht oder Barriere und Minderung hinzu muessen. Gebaut wurde er fuer die Zuendregel („Wann Lux Solaris zündet“), er
steht aber fuer **jede** Heilaktion zur Verfuegung, weil der Effekt-Handler nicht nach Job unterscheidet.
Was er nicht beantwortet: den Wert einer Aktion, die noch nie gewirkt wurde — dafuer bleibt der
Wirktext die Quelle.

**Das gemessene Schadenspotential je Gegneraktion — wo es gelesen wird und wo nicht.** Es liegt seit
A99 bis A102 vor (`13-aoe-damage-classification.md`). Gelesen wird es vom Minderungsurteil
(`AreaCastIsWorthMitigating`), von der Vorausheilung (`AnnouncedHitCallsForHealFirst`), vom zweiten Weg für
große unterbrechbare Casts (`IsHostileCastingLargeArea`), von der Zurückhaltung der proaktiven Minderung
(`AnnouncedHitIsSmall`) und vom Tankbuster-Plan, wenn er gegen einen Raidwide abwägt (`AnnouncedHitKills`,
Konzept 09). Zwei Fragen dazu:

| Frage | Konzept | Stand |
|---|---|---|
| Wie steht es vor dem ersten Treffer eines Pulls? | hier | angekündigt und gemessen: vorhergesagt (Vorausheilung `AnnouncedHitCallsForHealFirst`, Minderung, Schranke, Tankbuster-Plan); unangekündigt (Trash-Auftakt): blind für den Verlauf, 2,5 s Anlauf, ohne Annahme nicht vorhersagbar (A340) |
| Wie hart schlaegt ein Rueckstoss, ein Stopp-Cast? | `13-…`, Abschnitt „Was der Baustein eroeffnet" | keine Entscheidung liest es: beide Listen öffnen nur Rückstoßschutz und Innehalten (A340) |

**Die Sonden sind der gemeinsame Nachweisweg, und sie haben selbst zu entscheiden.** Keine Regel
dieser Familie ist am Code zu belegen — ob sie im Kampf greift, zeigt erst die Laufzeit. Daraus folgt
aber **nicht**, Daten zur spaeteren Durchsicht zu sammeln: Vorgabe des Auftraggebers ist, dass eine
Sonde zur Laufzeit **erhebt und bewertet**, weil jede Auswertung ueber das Modell einen Kampf, ein
Ablesen, einen Bericht und eine Runde kostet — je Messwert. Das Vorbild steht in diesem Konzept:
`ScoreTtkForecast` haelt die eigene Vorhersage gegen den Verlauf, `GetCorrectedTTK` rechnet den
Fehler heraus, und niemand muss etwas ablesen. `AreaMitigationSkipped` ist die schwaechere Form —
sie zeigt, was die Regel verworfen hat, korrigiert sich aber nicht selbst. Wer eine Regel dieser
Familie aendert, liefert die selbstkorrigierende Sonde mit oder sagt ausdruecklich, warum hier keine
zu bauen ist.

**Nachgerechnet, mit geteiltem Ergebnis:** `searing_light_coverage.py` aus
`12-searing-light-stacking.md` beantwortet dieselbe Frage — wie viele Sekunden deckt ein Effekt ab,
wenn mehrere Quellen ihn nach Regeln zuenden. Zwei seiner Annahmen passen hier aber nicht: Es
kennt genau **eine** Aktion (Dauer und Wiederholzeit sind Konstanten), und es rechnet mit
**Ueberschreiben statt Stapeln**. Die Drosselungen dieses Konzepts sind ungleich lang und stapeln
multiplikativ — „Strecken statt stapeln“ ist hier die **Vorgabe**, nicht die Mechanik, und genau
den Vergleich beider Strategien kann ein Modell ohne Stapeln nicht fuehren. Uebertragbar ist der
Kern: Zeitschritt-Simulation mit Quellen, Dauer, Wiederholzeit und Zuendregel. Eine
Zweitverwendung verlangt also, Quellenliste und Stapelverhalten zu Parametern zu machen.

## Schaden über Zeit: HoT gegen DoT

**Seine Angaben, im Wortlaut** (27.10.2026; sein Vorschlag zur Prüfung, ausdrücklich erst Loop und Konzept, dann ein
Lösungsvorschlag):
- „theoretischer gedankengang, erst im loop und konzept weiterüberlegen, bevor lösungsvorschlag unterbreitet wird: es
  gibt dots durch gegner auf spieler. manche dots sind sehr gering, da lohnt erst eine heilung nach minuten. manche dots
  sind relativ stark, wo man fast mit den heilen nicht hinterherkommt. und andere haben fast ähnliche schadenswerte wie
  die heals over time. hinzu kommt, dass die dots andere laufzeiten haben als die heal over time. optimal wäre es, einen
  dot, der die gleiche laufzeit hat wie ein heal over time und auch das gleiche schadenspotential wie das heilpotential
  des heal over time hat, durch einen daraufgelegten heal over time zu neutralisieren. bei dots, die extremen schaden
  verursachen kann der heal over time schon unterstütztend gegenwirken, so dass die anderen heals nicht mehr so stark
  sein müssen. wo liegt hier das beste mittelmaß und wie kann man das umsetzen ohne wieder massig zuviel zu heilen?"
- Ergänzung: „und es gibt gruppendots wo man das mit gruppen heals over time gegenwirken könnte. auch hier die frage:
  ab wieviel personen und welchen potential?"
- Hinweis: „es gibt stärkere dots, meist bei savage raids."
- Sein Vorschlag zur Schwelle: „wenn man die gruppendot schwelle auf mehr als 4 spieler legt. ist der cast seltener."
  Dazu seine Frage: „weiterhin kann man beim ersten tick den schadensverlust des dots feststellen bei den
  gruppenmitgliedern?"
- Seine Frage zur Schwelle: „was wäre, wenn der hot in dem fall nicht an eine mindestschwelle vorhandener hp gebunden
  wäre? besser oder schlechter?"
- Sein Auftrag: „prüfe weg b erneut im vollständigen loop mit antithese und versuch der widerlegung. recherchiere
  weiter", dazu seine Frage: „gibt es bessere hybride wege?"
- Hinweis: „savage zeromus, da entstehen grüne kugeln, die explodieren wenn man sie berührt und belegen einen mit einem
  extrem starken dot. das nur als ein beispiel, wo ein sofortiger hot zur zusätzlichen heilung nützlich ist. da hier das
  gegenheilen schon schwer wird." Geprüft: Zeromus ist eine Extreme-Prüfung (The Abyssal Fracture, BossMod `Ex7Zeromus`),
  kein Savage-Raid. Die Kugeln heißen Toxic Bubble, entstehen durch Void Bio; die Berührung (Void Bio Burst) bringt
  Schaden, Verwundbarkeit und den Status Pollen (Id 1507), nicht entfernbar; „massive damage-over-time, which will likely
  kill them" (consolegameswiki). Stärke und Dauer nennt keine Quelle.
- Hinweis: „dots sind selten durch esuna entfernbar, ausser evtl. gift". Geprüft am Spielblatt (Abschnitt „Mechanik",
  „Entfernbar").

**Stand:** gebaut als H1 mit Lernen, auf seinen Auftrag vom 27.10.2026 (A432; Abschnitt „Bauplan nach dem Loop über H1
mit Lernen"), hinter der Option „Heal over time against an enemy's damage over time", ab Werk an. Kompiliert, im Spiel
nicht beobachtet. Weg B in seiner ersten Form ist verworfen (A430).

### Mechanik

- *Ticks:* Jeder DoT und jeder HoT tickt alle 3 s auf dem eigenen Takt des Ziels (`DotTickTracker`, Werkzeugquelle).
  Das Spiel meldet je Ziel einen zusammengefassten Tick aller DoTs und einen aller HoTs, „an aggregated tick for every
  DoT/HoT source on that target from all sources"; Bodeneffekte gesondert (cactbot LogGuide, Zeile 24). Den Betrag
  sieht also, wer das Ereignis liest, nicht aber, welcher Anteil von welchem Status stammt.
- *Gegnerische DoTs erkennen:* 386 Status des Blatts `Status` nennen „damage over time" in ihrem Wirktext, 340 davon an
  keinen Job gebunden (xivapi v2, 27.10.2026), in wechselnder Fügung: „Taking damage over time", „Sustaining fire damage over time", bei Tiefkühlung
  „dealing damage over time", bei Halbverschlungen „causing damage over time" (xivapi v2, 27.10.2026; die drei letzten
  aus seinem Mitschnitt vom 25.10.2026). Erkennbar wie Pyretic am eigenen Wirktext (A338, Konzept 03), also an der
  Teilzeichenkette; Restzeit aus dem Status. Der gemessene Tick erkennt jeden DoT ohne Wirktext.
- *Entfernbar* (sein Hinweis, geprüft): 90 der 340 nicht jobgebundenen DoT-Status tragen `CanDispel`, gut jeder vierte.
  Gift am häufigsten (8 von 15 Zeilen), aber nicht allein: Blutung 8 von 23, Windburn 5 von 16, Stromschlag 4 von 17,
  Brandwunde 4 von 23; Tiefkühlung und Umschlungen nie. In seinen Mitschnitten waren Gift und Stromschlag entfernbar, Blutung,
  Brandwunde, Giftpollen und Verdauung nicht; Pollen bei Zeromus ebenso nicht. Ein entfernbarer DoT auf mehr als einem
  Mitglied wird beim Heiler nicht gereinigt, solange ein Gegner in Reichweite ist und der Job einen Gruppen-HoT hat –
  ihm antworten beim Weißmagier und Astrologen dieser Pfad, wo der DoT bis zur Schwelle drückt, sonst die Heilschwellen,
  beim Gelehrten und Weisen ihre Fähigkeiten über die Heilschwellen (sein Hinweis vom 05.11.2026, „Blutung ist eher etwas, was man mit einem HoT
  entgegenwirkt"); auf einem einzigen reinigt ihn RSR, sobald keine Heilung ansteht (Konzept 07, „Reinigung oder
  Heilung", A565).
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
Beschwörer; als Weißmagier Alexandria, Vanguard, the Clyteum, die Allianz-Raid-Instanz World of Darkness
(stufensynchron), Zoraal Ja (Everkeep) und Alexander, zusammen rund 100 Minuten Kampf.

- *Gegnerische DoTs auf Spielern:* Pilgers Pfad 71–90 225 Ticks, im Median 0,59 % der maximalen HP je Tick, 90 % unter
  2,1 % – schwach gegen jeden HoT (Regen-Tick im Median 3,4 %), seine „heilung nach minuten". World of Darkness 35
  Ticks, im Median 7,4 %, höchstens 15 % (Blutung auf dem Tank 10–11 % je Tick über 20 s; Halbverschlungen 7–8 % auf
  drei Mitgliedern). Savage hatte keiner seiner Mitschnitte; die stärkeren DoTs dort sind sein Hinweis, ihre Größe
  unbelegt.
- *Tode:* 24 Tode von Gruppenmitgliedern, 23 davon in World of Darkness, keiner mit nennenswertem DoT-Anteil in den
  zehn Sekunden davor (höchstens 2 % der maximalen HP); getötet haben große Einzeltreffer.
- *GCD-HoTs ohne Bedarf* (das Ziel – bei einem Gruppen-HoT zwei Mitglieder – wäre ohne jede Heilung innerhalb der
  Laufzeit nicht unter 65 % gefallen, nach dem Schaden, der tatsächlich folgte): Regen 22 von 110 (Alexandria 4/24,
  Vanguard 2/26, the Clyteum 9/16, World of Darkness 7/44), Resega 2 von 4, Medica II 2 von 7. Rund 26 GCDs in 100
  Minuten, gut 1 % aller GCDs; ein Teil davon ist Regen auf dem Tank vor dem Pull, der den Schaden absichtlich
  vorwegnimmt (A184).
- *Wo die HoT-Ticks landen,* nach den eigenen HoTs auf dem Mitglied: unter einem GCD-HoT (Regen, Resega, Medica II) in
  den Dungeons Alexandria und Vanguard 38–45 % Überheilung, in the Clyteum, World of Darkness und Everkeep 62–77 %; unter
  einem freien HoT (Refugium, Göttliche Umarmung) 71–88 %. xivanalysis bewertet nur GCD-Heilungen und GCD-HoTs, mit dem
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
- *Laufender HoT:* senkt die Schwellen von `HealthSingleSpell` (65 %) zu `HealthSingleSpellHot` (55 %), linear nach
  seiner Restzeit über pauschal 15 s (`StateUpdater.GetHealingOfTimeRatio`), aus jeder Quelle – ohne zu wissen, wie
  stark er gegen den Strom ist. Die 15 s sind eine feste Zahl ohne Herleitung; HoTs laufen 15 s (Medica II, Aspected
  Helios), 18 s (Regen), 21 s (Whispering Dawn) oder 24 s (Asylum) (*Offen*, TODO, „Laufender HoT: Schwellensenkung
  über pauschal 15 s“; Konstruktion: die Laufzeit des HoT aus seinem Wirktext, `DefensiveValues.DurationOf`, wie im
  Bauplan). Als HoT gilt jeder Status, dessen eigener Wirktext „regenerating HP over time" sagt
  (`StatusHelper.IsAnyHealOverTime`, 84 Status im Spielblatt vom 29.10.2026: Kerakeia aus Kerachole, Opposition aus
  Celestial Opposition, Aurora, Knight's Benediction, Equilibrium, Wheel of Fortune und die Heiler-HoTs), die Listen
  `StatusHelper.AreaHots` und `SingleHots` bleiben Rückfall; es zählt der am längsten laufende (A442). Die Einzelschwelle
  liest ihn auf dem Mitglied, die Flächenschwelle das Mittel über die lebenden Mitglieder (`PartyHealingOfTimeRatio`):
  Eine Bodenregeneration, die der andere Heiler abseits des Spielers legt, zählt, ein Regen auf dem Spieler allein nur
  für ihn (A442). Grund: Läse die Flächenschwelle nur einen Listen-HoT auf dem Spieler, die Einzelschwelle nur einen
  Einzel-HoT der Liste, heilte RSR unter Kerachole, Celestial Opposition oder Aurora, als liefe nichts. Der Spaltentext
  der Schwellen sagt „Targets with Heal-over-Time".
- *Womit:* je Job; beim Weißmagier Afflatus solatii zuerst, dann Regen, solange das Ziel über `RegenHeal` (30 %) steht
  und keins trägt, sonst Cure II; für die Gruppe Afflatus laetitiae zuerst, Resega, wenn höchstens die Hälfte der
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
1. *Ob:* Die heutige Regel bleibt die Untergrenze – wer nach ihr Heilung braucht, bekommt sie. Darüber hinaus: Fiele
   das Mitglied innerhalb der Laufzeit des HoT unter die Einzelschwelle, durch den gemessenen DoT bis zu seinem Ende,
   abzüglich der laufenden HoT-Ticks? Dann der HoT jetzt, auch bei voller Gesundheit. Angekündigte Treffer rechnet sie
   nicht (Bauplan, „Angekündigte Treffer“). Anderen
   Schaden schreibt diese Frage nicht über die HoT-Laufzeit fort: Kein Client kennt ihn, und der Gesundheitstrend
   überschätzt ihn nach jedem Treffer (Abschnitt „Die Wege und was sie im Kampf ändern", B mit Trend). Was ein
   schwacher DoT nimmt, füllt die nächste Heilung auf, die ohnehin kommt – seine „heilung nach minuten", hergeleitet
   statt gesetzt.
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
Gruppenheilung ab drei Mitgliedern unter der Einzelschwelle nimmt (`StateUpdater`, `singleSpellCount > 2`):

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
  Gruppen-HoT – bis fünf GCDs mehr, also fünf Schadenszauber weniger, mehr MP und ein Tiefpunkt bis 9 Punkte tiefer. In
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
  ist keiner angekündigt, bleibt der GCD für Schaden. Heute legt ihn dort nur die Vorausheilung, und nur, wo der Treffer
  ein ungeschütztes Mitglied, dem Gesundheit fehlt, in Gefährdungsklasse 1 brächte; Frage 1 rechnet angekündigte
  Treffer nicht (Bauplan, „Angekündigte Treffer“). Ohne Schwelle zahlt der Heiler den Puffer auch dann, wenn nichts
  kommt.
- *Lesart der unteren Schwelle* (Regen nur über `RegenHeal`, 30 %): Ohne sie bekäme ein Mitglied bei 25 % unter einem
  DoT von 6 % je Tick Regen (3,4 % je Tick) statt Cure II (10,9 % sofort) und fiele weiter. Diese Schwelle bleibt.

Ergebnis: mit Schwelle besser. Ohne Schwelle lohnt der HoT nur dort, wo ein weiterer Treffer wahrscheinlich ist; das
zeigt ein angekündigter Treffer, den Frage 1 dafür mitrechnen muss (*Offen, mit Preis*, Bauplan, „Angekündigte
Treffer“).

### Die Wege und was sie im Kampf ändern

| Option | Im Kampf besser | Im Kampf schlechter |
|---|---|---|
| **0 – wie ohne H1** | nichts zu bauen; GCD-HoTs ohne Bedarf nur gut 1 % der GCDs (Mitschnitte) | der HoT kommt erst, wenn die Schwelle fast erreicht ist; starker DoT: Tiefpunkt 60 % statt 71 % (Modell); kennt das Ende des DoT nicht |
| **A – Neutralisieren nach Verhältnis** (HoT, wenn *d* mindestens ein fester Anteil von *h*) | einfach | feste Zahl; heilt einen schwachen DoT nie und einen gleich starken auch dann, wenn nichts fehlt und nichts droht |
| **B – nach wirksamer Heilung über die HoT-Laufzeit** (erste Form) | wer allen künftigen Schaden kennt, hält den Tiefpunkt höher | kein Client kennt ihn; mit dem Gesundheitstrend fortgeschrieben heilt B einen einzelnen Raidwide von 30 % mit drei GCDs auf volle Gesundheit, wo ohne H1 keiner fällt – **verworfen** |
| **C – B und die Schwellensenkung aus der Stärke des laufenden HoT** | Folgeheilungen auch neben fremden HoTs passend | die Vorausschau liest den flacheren Verlauf schon, Doppelzählung – **verworfen** |
| **H1 – schmale Mischform:** Regel ohne H1 als Untergrenze; dazu ein GCD-HoT, wo der gemessene DoT allein bis zu seinem Ende unter die Schwelle drückt; Gruppen-HoT ab zwei solchen Mitgliedern; Lilien und freie HoTs wie ohne H1 | im Modell mit einem Heiler in keiner Lage mehr GCDs als ohne H1, Tiefpunkt überall mindestens so hoch (mit zweitem Heiler kann H1 einen GCD kosten, den dessen spätere Heilung erspart hätte; darauf baut die Regel nicht, weil das Verhalten anderer Spieler kein Grund ist); starker DoT 71 % statt 60 % mit 800 statt 1400 MP (Modell) | greift bei mittleren und starken DoTs, bei einem schwachen nur, wenn das Mitglied schon nahe der Schwelle steht; in seinem Hauptinhalt selten; braucht die Tickmessung |
| **H2 – Kosten nach Verdrängtem:** dazu oGCD-HoTs nach Bedarf, mit Vorbehalt ihrer Abklingzeit für den nächsten Raidwide | gilt für alle vier Heiler gleich | oGCD-HoTs kosten keinen Schaden, zu sparen ist nichts; braucht die Zeit bis zum nächsten Raidwide (BossMod oder gelernt) – **zurückgestellt**, bis ein Bedarf gemessen ist |
| **H3 – nur messen** | Tickbeträge für spätere Regeln | ändert im Kampf nichts |
| **H1 mit Lernen:** H1, dazu Stärke (Betrag je Tick in Lebenspunkten, je Mitglied in seinen Anteil umgerechnet) und Lebensdauer je Status und Gebiet aus früheren Treffern, gespeichert wie die übrigen gelernten Tabellen; ab dem zweiten Treffer fällt der HoT beim Auflegen, vor dem ersten Tick, und ein DoT ohne festes Ende wird mit seiner gelernten Lebensdauer fortgeschrieben | sein „sofortiger HoT": HoT und DoT ticken vom ersten Tick an zusammen; Zeromus-artiger DoT (angenommen 15 % je Tick, vier Ticks) Tiefpunkt 64,5 % statt 57,7 % ohne H1, kein GCD mehr (Modell); bei einem tödlichen DoT von 25 % je Tick nur 35,4 statt 32 %, den Tod verhindern dort die direkten Heilungen an den Schwellen | wirkt erst ab dem zweiten Treffer desselben Status im selben Gebiet; eine weitere gelernte Tabelle |
| **H1 mit Schätzung:** Ende unbekannt, so viele Ticks erwartet, wie schon gelaufen sind | ohne frühere Treffer | beim Zeromus-artigen DoT ein GCD mehr ohne höheren Tiefpunkt, beim kurzen DoT (7,5 %, drei Ticks) ein HoT, den niemand braucht – **verworfen** |

Das Modell, einzelnes Mitglied mit Weißmagier-Voreinstellungen; „B mit Trend" ist B, wie ein Client es rechnen könnte
(anderer Schaden aus dem Schnitt der letzten vier Ticks über die HoT-Laufzeit fortgeschrieben):

| Lage | ohne H1 | B mit Trend | H1 | H1 mit Lernen |
|---|---|---|---|---|
| Schwacher DoT 0,6 % je Tick über 5 min | 2 GCDs, Tiefpunkt 65 % | 2 GCDs, 68 % | 2 GCDs, 68 % | 2 GCDs, 68 % |
| DoT in Stärke eines Regen-Ticks, 20 % Rückstand | 1 GCD, 66 % | 1 GCD, 77 % | 1 GCD, 77 % | 1 GCD, 80 % |
| Starker DoT 6 % je Tick über 30 s | 2 GCDs, 1400 MP, 60 % | 2 GCDs, 1400 MP, 71 % | 2 GCDs, 800 MP, 71 % | 2 GCDs, 800 MP, 74 % |
| Tank, DoT 3 % und Auto-Angriffe 2 % je Tick | 2 GCDs, 60 % | 3 GCDs, 75 % | 2 GCDs, 66 % | 2 GCDs, 66 % |
| Ein Raidwide von 30 %, dann nichts | kein GCD, 70 % | 3 GCDs, 2400 MP | kein GCD, 70 % | kein GCD, 70 % |
| Raidwide von 30 % und DoT in Stärke eines Regen-Ticks | 1 GCD, 67 % | 4 GCDs, 3400 MP | 1 GCD, 67 % | 1 GCD, 67 % |
| Zeromus-artig (Annahme; Stärke und Dauer nennt keine Quelle): 15 % je Tick, vier Ticks, Ende im Status unbekannt | 2 GCDs, 58 % | 3 GCDs, 72 % | 2 GCDs, 61 % (Ende als bekannt gerechnet) | 2 GCDs, 64,5 % |
| Wie Halbverschlungen: 7,5 % je Tick, drei Ticks, Ende unbekannt | kein GCD, 78 % | kein GCD | kein GCD | kein GCD |
| Tödlicher DoT (Annahme): 25 % je Tick, vier Ticks | 6 GCDs, 32 % | 6 GCDs, 32 % | 6 GCDs, 32 % | 6 GCDs, 35,4 % |

Die Zeile „Tödlicher DoT“ ist am 17.12.2026 mit demselben Modell gerechnet. Das angenommene Zeromus-Beispiel ist nicht
tödlich (vier Ticks zu 15 % lassen auch ohne Heilung 40 %); bei einem tödlichen DoT trägt der HoT je Tick einen Regen-Tick
(3,4 %), und den Tod verhindern die direkten Heilungen an den Schwellen.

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
  meldet 0, und H1 wartet zu Recht, bis Schaden ankommt. Entfernbare DoTs auf einem einzigen Mitglied entfernt Esuna, sobald nichts ansteht; auf mehreren reinigt der Heiler nicht, und es antworten beim Weißmagier und Astrologen H1, wo der DoT bis zur Schwelle drückt, sonst die Heilschwellen (Konzept 07, „Reinigung oder Heilung", A565).
  Die HoT-Ticks des zweiten Heilers stecken in der Messung (0x604); nur ein HoT, den er im selben Augenblick legt, ist
  nicht zu sehen – Preis ein GCD. Ob prozentuale Minderung den Tick senkt, ist unbelegt; die Messung je Tick führt sie
  ohnehin mit. Ein DoT ohne festes Ende (Restzeit 9999, etwa Halbverschlungen und Giftpollen, die mit der Mechanik
  enden) lässt sich nicht aus dem Status fortschreiben – Halbverschlungen endete nach drei Ticks. Die Restdauer aus der
  bisherigen Laufzeit zu schätzen, ist widerlegt (Modell: ein GCD mehr ohne Gewinn, ein HoT ohne Bedarf). H1 lässt
  solche DoTs der Regel ohne H1, bis es ihre Lebensdauer in diesem Gebiet gelernt hat. Eine gelernte Stärke kann
  falsch sein, wenn derselbe Status im selben Gebiet verschieden stark trifft; der erste Tick misst nach, Preis
  höchstens ein HoT.
- *Ausgeliefert, nichts ändert sich – warum?* Widerlegt für das Spiel, nicht für seinen Hauptinhalt. In Pilgers Pfad
  (0,59 % je Tick) greift H1 nur bei einem Mitglied nahe der Schwelle: Sechs Ticks nehmen 3,5 %, also ab rund 68,5 %;
  dort kommt der HoT etwas früher als die Heilung an der Schwelle, ohne zusätzlichen GCD (Modell: Tiefpunkt 68 statt 65
  %). Aber gegnerische DoTs auf Spielern gibt es in mindestens 128 Kämpfen, 29 davon Savage, Extreme, Ultimate oder
  Criterion, sechs mit einem DoT auf der ganzen Gruppe (Abschnitt „DoTs über alle Inhalte"). Sichtbar wird H1 dort und
  bei mittleren DoTs: Tiefkühlung (20 s, rund 10 % je Tick auf zwei Mitgliedern, 25.10.2026) drückt beide ohne Heilung
  binnen vier Ticks unter 65 %, H1 legt beim ersten Tick den Gruppen-HoT; Pollen bei Zeromus mit Lernen ab dem zweiten
  Treffer beim Auflegen. Gemessen ist das in keinem Mitschnitt aus diesen Inhalten.
- *Gegenposition aus der Community:* The Balance empfiehlt, GCD-Heilungen zu meiden, wo oGCDs reichen, und nennt Regen
  die stärkste Einzel-GCD-Heilung, „if you do not need the full healing immediately", häufig bei anhaltendem
  Einzelschaden – dafür ist H1 gebaut. xivanalysis misst Überheilung von GCD-HoTs gegen höchstens 35 %; H1 legt einen
  HoT nur dort, wo der DoT ihn füllt (Modell 0 %).
- *Universell?* Nur Weißmagier und Astrologe haben GCD-HoTs. Die oGCD-HoTs von Gelehrtem und Weisem kosten keinen
  Schaden, H1 lässt sie wie ohne H1; die Regel sitzt auf der Stufe „Heiler", die Mittel stehen je Job.

### Empfehlung

H1 mit Lernen hinter einer Option, ab Werk an (Nutzen am Modell belegt, im Spiel nicht gemessen); nicht B in seiner
ersten Form, nicht C, nicht H2, nicht die Schätzung aus der bisherigen Laufzeit, nicht seine Schwelle über vier
Spieler, nicht der HoT ohne jede Schwelle. Bestandteile:

1. *Messung* am vorhandenen Hook: Betrag des DoT-Ticks (0x605) und des HoT-Ticks (0x604) je Mitglied, als Anteil seiner
   maximalen HP; Ende des DoT aus dem Status mit „damage over time" im Wirktext; DoTs, die RSR entfernt, ausgenommen.
2. *Lernen* je Status und Gebiet: Stärke je Tick in Lebenspunkten, je Mitglied umgerechnet, und die Lebensdauer, gespeichert wie die
   übrigen gelernten Tabellen. Ein DoT ohne festes Ende zählt mit seiner gelernten Lebensdauer, vorher nach der
   Regel ohne H1.
3. *Ob:* die Regel ohne H1 als Untergrenze; dazu ein GCD-HoT, wenn der DoT bis zu seinem Ende, abzüglich der laufenden
   HoT-Ticks, das Mitglied innerhalb der HoT-Laufzeit unter die Einzelschwelle drückt – beim ersten Treffer ab dem
   ersten Tick, danach beim Auflegen des Status. Angekündigte Treffer rechnet dieser Pfad nicht (Bauplan, „Angekündigte Treffer“).
4. *Wer:* ab zwei solchen Mitgliedern im Wirkbereich der Gruppen-HoT (Resega, Medica II, Helios Conjunction, Aspected
   Helios), sonst der Einzel-HoT (Regen, Aspected Benefic).
5. *Womit:* gegen den drohenden Verlust ein HoT; Lilien und Cure II bleiben bei der Regel ohne H1, für das, was
   jetzt fehlt.
6. *Selbstnachsteuerung:* vorausgesagte Landung gegen die gemessenen Ticks; die Abweichung korrigiert die
   DoT-Vorhersage wie `GetCorrectedTTK`.
7. *Messmittel für ihn:* `act_heal_need.py` auf seinen nächsten Mitschnitt – GCD-HoTs ohne Bedarf und ihre Überheilung
   gegen den Stand von A430.

Welche laufenden HoTs die Heilschwellen lesen, steht in „Was RSR ohne H1 tut (die Untergrenze, die H1 behält)“
(`IsAnyHealOverTime`, A442). Die Einzelheiten der Punkte stehen im Bauplan.

### Bauplan nach dem Loop über H1 mit Lernen

Sein Auftrag (27.10.2026): „"h1 mit lernen" erneut im kritischen loop überprüfen, ob diese variante noch weiter
optimiert werden kann. danach umsetzung, audit, codereview, fehlerbeseitigung". Ergebnis des Loops (A432):

- *Womit:* Bei einem drohenden Verlust durch einen DoT ist das Mittel ein HoT, nicht eine Lilie: Der Verlust liegt in
  der Zukunft, eine direkte Heilung bei voller Gesundheit fiele ganz auf volle Gesundheit. Lilien bleiben bei der
  Regel ohne H1, für das, was jetzt fehlt.
- *Stärke in Lebenspunkten:* gelernt wird der Betrag je Tick, nicht der Anteil an der maximalen HP – der Anteil hängt an der
  maximalen HP des Trägers und ist auf ein anderes Mitglied nicht übertragbar; umgerechnet wird je Mitglied. Ein Tank
  nimmt weniger (Tank Mastery: 20 % weniger Schaden, dazu höhere Verteidigung); der Höchstwert eines Nicht-Tanks
  überschätzt ihn, auf der sicheren Seite. Ein Tick von 0 (ganz vom Schild
  geschluckt) lehrt nichts und ersetzt beim Messen nicht die gelernte Stärke. Gelernt wird der Höchstwert je
  Spielversion (Punkt *Spielversion* im Bauplan): Ein teilweise geschluckter Tick, die Minderung eines Tanks oder ein von der Mechanik
  verkürzter Status drückten ein Mittel unter das, was der DoT kann – und der gelernte Wert entscheidet gerade vor dem
  ersten Tick (seine Regel: Sicherheit vor Schaden). Ein Tick über der Stufe, auf die der Inhalt synchronisiert, lehrt
  nichts: Er fiele kleiner aus als im synchronisierten Lauf, in dem der Wert dann zu niedrig gelesen würde (A452,
  Konzept 13, „Ohne Stufensynchronisation").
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
  Heilschwellen; dorthin bringt ihn nicht mehr „der DoT allein", wie der Optionstext sagt.
- *Schutzbedingungen der Einzelheilung:* dieselben Ausnahmen (Heilung wirkungslos, Halten für Living Dead) und die
  niedrigere Schwelle unter einer Unverwundbarkeit wie bei der Einzelheilung, aus einem gemeinsamen Helfer
  (`ObjectHelper.TryHealSingleThreshold`); der Hauptschalter der automatischen Heilung und die Heilsperre von M11S
  gelten ebenso. Die Rotationseinstellung „Use GCDs to heal" gilt für beide Mittel; aus, ließe sie den Pfad neben einem
  zweiten Heiler nur für ein Mitglied in der kritischen Klasse zu. Sie ist deshalb bei Weißmagier und Astrologe ab Werk
  an (seine Präzisierung, 28.10.2026: Schalter, die eine neue Regel sperren, stehen zum Testen ab Werk an; A433). Ein
  Wert, den er selbst gesetzt hat, bleibt: Gespeichert wird nur, was er in der Oberfläche ändert
  (`RotationConfigBase.Value`).
- *Angekündigte Treffer* rechnet dieser Pfad nicht. Die Vorausheilung („Heilung vor dem angekündigten Treffer“) trägt
  sie nur, wo der Treffer ein ungeschütztes Mitglied, dem Gesundheit fehlt, in Gefährdungsklasse 1 brächte; ein Mitglied
  bei voller Gesundheit löst dort nichts aus. Die Linien sind verschieden (Einzelschwelle gegen die Linie der Klasse 1),
  doppelt geheilt würde also nicht. *Offen, mit Preis* (TODO, „HoT gegen DoT: angekündigter Treffer in Frage 1 nicht gerechnet“): Ein Mitglied bei 100 % mit einem DoT von 4 % je
  Tick fällt in sechs Ticks auf 76 %, über die Einzelschwelle, und bekommt keinen HoT; ein angekündigter Raidwide von
  30 % brächte es allein auf 70 %, nicht in Klasse 1, und die Vorausheilung schweigt; beides zusammen drückt es auf
  46 %, und vor dem Treffer heilt niemand. Konstruktion: Frage 1 rechnet angekündigte Treffer mit gemessenem Anteil, die
  das Mitglied nach der Maske treffen. Preis: Landet der Treffer kleiner als gemessen oder nicht auf ihm, kostet der HoT
  einen GCD, den die Heilung danach erspart hätte.
- *Gruppe:* der Gruppen-HoT, wenn mehr als ein Bedürftiger in seinem Wirkbereich steht – ein Einzel-HoT deckt genau
  einen, der Gruppen-HoT spart also ab dem zweiten einen GCD; gezählt, nicht gesetzt.
- *Platz in der GCD-Folge:* nach Notheilung, Abwehr und Wiederbelebung, vor den Schadens-GCDs, nicht unter
  „Stop acting"; eigene Zielart (`TargetType.HotAgainstDot`, am Ende der Aufzählung, damit abgeleitete Rotationen ihre
  Werte behalten).
- *Stufe:* Entscheidung zentral für alle Heiler, Mittel je Job – Weißmagier Regen, Resega oder Medica II; Astrologe
  Aspected Benefic, Helios Conjunction oder Aspected Helios. Gelehrter und Weiser haben keinen GCD-HoT; ihre
  oGCD-HoTs kosten keinen Schaden und bleiben bei der heutigen Regel.
- *Erkennung und Entscheidung getrennt:* `DotOnParty` sagt, wie tief der DoT jedes Mitglied im Fenster drückt; Schwelle,
  Ausnahmen, Esuna und Reichweite entscheidet die Rotation (`CustomRotation.TryHotAgainstDot`).
- *Selbstnachsteuerung:* Jeder Tick misst neu und hebt die Tabelle, wo er höher liegt; der gelernte Wert gilt nur, bis
  der erste Tick gemessen ist.
- *Spielversion* (A1043): Stärke und Lebensdauer sind Höchstwerte innerhalb einer Spielversion
  (`OtherConfiguration.GameVersion`: Version des Clients mit den Erweiterungen, Konzept 13, Regel 1). Jede der beiden
  Größen – Stärke und Lebensdauer – hat zwei Schichten, je mit ihrer Version: die laufende und die der Version davor.
  Die erste Messung einer Größe in einer neuen Version – ein Tick für die Stärke, ein Ende für die Lebensdauer – schiebt
  ihre laufende Schicht, wenn sie Messungen hat, auf den Platz davor und beginnt eine neue; gelesen wird die laufende,
  solange sie leer ist die davor. Ist die Version nicht lesbar, geht die Messung als Höchstwert in die
  laufende Schicht. Eine Schicht ohne Version (gelernt von einer Fassung ohne Versionen) gilt als die älteste. Gelöscht wird nichts, was die
  Version davor weiß: Ihre Schicht bleibt stehen, bis eine weitere Version Messungen hat (zwei Schichten wie Konzept 13,
  Regel 2). Beim Speichern mit der Datei zusammengeführt gilt je Größe als laufend die Schicht der neuesten Version und
  als davor die neueste ältere mit Messungen, Schichten derselben Version zum Höchstwert vereint; so kommt keine Messung
  von vor zwei Versionen auf den Platz davor zurück. Die Felder ohne Version sind die laufenden Schichten: Eine ältere
  RSR-Fassung liest und schreibt sie ohne Versionen; die nächste neuere Fassung hält sie dann für die
  ältesten.
  - *Wirkung im Kampf:* Schwächte ein Patch einen DoT oder beendet ihn seine Mechanik seither früher, legt der Pfad vom
    ersten Tick oder Ende der neuen Version an nur noch HoTs, die der DoT füllt; ohne Versionen legte er bei jedem Auflegen in
    diesem Gebiet einen HoT vor dem ersten Tick, einen GCD statt Schaden, ohne Ende – gegen seine Anforderung an die
    gelernten Tabellen, „alte daten [nicht] dauerhaft unwidersprochen“ (28.10.2026, Konzept 13, Regel 5).
  - *Preis:* In jeder neuen Version, auch nach einem Hotfix, kann die erste Messung unter dem liegen, was der DoT kann
    (teilweise geschluckt, gemindert, ein Tank). Bis ein höherer Tick die laufende Stärke hebt, legt der Pfad den HoT
    beim nächsten Auflegen erst nach dem ersten Tick, einen Servertick später. Ein frühes erstes Ende (etwa nach einer
    Reinigung) verkürzt die Lebensdauer eines Status ohne eigenes Ende, bis ein längeres sie hebt; bis dahin rechnet der
    Pfad mit einem kürzeren Fenster. Beides lässt den Fall den Heilschwellen, dem Verhalten ohne diesen Pfad; keiner
    liegt darunter.
  - *Optionen:* (0) Nullvariante, Höchstwert über alle Versionen – kostet im geänderten Gebiet den GCD je Auflegen für
    immer; (1) die Schichten der Flächentabelle mit den Regeln 5 und 5b aus Konzept 13 – senkt hier kaum je: Ein DoT-Tick
    streut nicht nur um den Schadenswurf, sondern mit Verteidigung des Trägers, Minderung und Teilschild, und die
    geforderte gleich große Streuung der neuen Version kommt selten zustande, der alte Wert bliebe; (2) die erste Messung
    der neuen Version beginnt die laufenden Werte (gewählt); (3) Abklingen des Höchstwerts mit der Zeit – Zeit sagt
    nichts über das Spiel und senkt ohne Beobachtung, auch einen unveränderten DoT; (4) nur die laufende Sitzung –
    verliert den Vorlauf vor dem ersten Tick in jeder Sitzung statt einmal je Version.
  - *Abwägung:* (2) trägt den Nutzen von (1) – keine veralteten Werte – ohne dessen Preis, dass sie bleiben; ihr eigener
    Preis ist einmal je Version ein Servertick Vorlauf, begrenzt auf das Verhalten ohne den Pfad. Regel 5 schützt in
    Konzept 13 einsparende Leser, bei denen ein zu niedriger Wert eine Minderung auslässt; hier liest kein Leser
    einsparend.
  - *Prüfmittel:* `revision_harness/run.sh` spielt `DotReading` außerhalb des Spiels gegen ein Orakel, das nur die
    Messungen kennt (`Dot.cs`: Ticks und Enden in fortschreitenden und unlesbaren Versionen, Speichern mit der Datei,
    Laden, JSON), dazu den Fall „zweimal geschwächt, dann gespeichert“; vier eingebaute Defekte im Selbsttest. Nicht in
    der CI (kein .NET auf dem Prüfrechner), wie der übrige Prüfrahmen.
- *Messmittel:* eine Zeile in `DefenseTrace.log` je Entscheidung (Job statt Name, Tick, Herkunft, Restticks,
  vorausgesagter Tiefpunkt), die Größe der Tabelle in der Kopfzeile; `act_heal_need.py` auf seine Mitschnitte.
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
- Hinweis mit Vorschlag (30.11.2026): „mir ist da aufgefallen, dass nur aoes versucht werden mit schlaf zu unterbinden.
  es gibt aber auch andere negative effekte, die man vermeiden möchte, falls das möglich ist". Die Prämisse trifft nur
  teilweise zu („Andere schädliche Wirkungen"); die Lücke, die bleibt, schließt die vierte Art.

**Sachstand (A329, A334, A427, A612, A995):** Heiler und Magier stoppen das Wirken eines Gegners, der kein Boss ist, wenn es
eine Fläche auf die Gruppe ist, oder – solange der Gegner kämpft – ein Wirken, das das Spiel als unterbrechbar führt
(jedes, nicht nur, was ein Nahkämpfer mit Stolperfalle stoppt), ein Wirken auf ein einzelnes Ziel, das ein Schlaf
schon einmal abgebrochen hat, oder ein Wirken, von dem RSR gesehen hat, dass es einem Mitglied einen schädlichen Status
legt oder einen Gegner stärkt oder heilt; jeweils solange es lang genug läuft. Nahkämpfer stoppen mit Stolperfalle, was
davon nicht unterbrechbar ist (A996); das unterbrechbare bleibt ihrer Unterbrechung. Zuerst mit dem eigenen Stopper des Jobs: beim Weißmagier Sanctus bzw.
Sanctga, der jeden nicht immunen Gegner im Umkreis betäubt. Wo der nicht reicht, mit Schlummer bzw. Schlaf. Was die
Versuche zeigen, speichert RSR über die Sitzung hinaus und richtet jede weitere Entscheidung danach. Option „Stop an
enemy's cast with the job's stun or a sleep (experimental)", ab Werk an. Jeder Versuch steht in `DefenseTrace.log`.

**Im Kampf:** Ein Angriff eines Gegners, der kein Boss ist, bricht ab, bevor er landet. Der Weißmagier wirkt dafür
Sanctga statt eines Schlafs, betäubt damit jeden Gegner im Umkreis und macht dabei Schaden; die anderen kostet es
einen GCD ohne Schaden. Gegen Gegnerarten, die widerstanden haben, und Aktionen, die trotz rechtzeitigem Schlaf
losgingen, versucht RSR keinen Schlaf mehr, auch nicht nach einem Neustart; Sanctga betäubt sie weiter. Der
eingeschläferte Gegner wird nicht sein Ziel (A1008, Konzept 23, „Das Ziel des Schlafs“): Sein Auto-Angriff bleibt beim
wachen Ziel und weckt den Schläfer nicht.

### Was seine Protokolle zeigen

Seine Protokolle vom 19.–22.10.2026 (Weißmagier, A334):

- *Schlaf wirkt auf nicht unterbrechbares Wirken.* Alle Versuche bis auf einen galten Wirken, das das Spiel als nicht
  unterbrechbar führt. Drei endeten deutlich vor ihrer Zeit (0,8, 1,3 und 2,1 s früher), vier knapp (0,1 bis 0,3 s).
- *Der Zeitpunkt entscheidet.* Jedes deutlich abgebrochene Wirken endete 0,7 bis 1,2 s, nachdem der Schlaf gelandet
  war. Beide, die trotzdem losgingen, hatten beim Eintreffen 0,5 s Rest. Sechs liefen mit 0,6 bis 0,9 s Rest ohne
  Wirkung zu Ende – abgebrochen oder ins Leere gegangen, das Protokoll zeigt es nicht. *Schluss, nicht belegt:* Der
  Status greift einen Augenblick nach dem Eintreffen der Wirkung.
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
  eigene Option (`DataCenter.GuardsAgainstPull`, Konzept 23); die Regel hält sich daran.

### Mitwirkende Regeln (derselbe GCD, dasselbe Ziel)

| Regel | Berührung | Wie sie zusammenwirken |
|---|---|---|
| Sanctus-Einsatz des Weißmagiers (ab drei Gegnern, `AoeCount`) | derselbe Zauber | Der Stopp wirkt Sanctga auch gegen einen einzelnen Gegner; die Anzahl gilt dort nicht, weil der Abbruch der Grund ist, nicht der Schaden. |
| Sanctus-Streckung (A50, A272) | dieselbe Betäubung | Ein wirkender Gegner ist nicht betäubt; liegt die Betäubung des letzten Sanctga schon auf ihm, ist sein Wirken ohnehin gestoppt. Kein Konflikt. |
| Sanctus-Zurückhaltung für die Barriere des Dunkelritters und bei verlangsamter Gruppe | hält Sanctus zurück | Der Stopp geht vor: Ein laufender Angriff ist sicher, die Gründe der Zurückhaltung sind spätere oder Ressourcen-Gründe (seine Spielweise). |
| Heilung, Notfall | der GCD des Heilers | Steht ein Mitglied in der kritischen Klasse, gehört der GCD der Heilung. |
| Wiederbelebung, Swiftcast | der GCD, Spontanzauber | Swiftcast wird nie für den Stopp verbraucht (seine Vorgabe). |
| Wiederbelebung ohne Swiftcast | derselbe GCD | Der Stopp geht vor: Er verhindert einen Treffer jetzt; die Wiederbelebung verschiebt sich um einen GCD, ihr Ergebnis nicht. |
| Unterbrechung und Betäubung anderer Spieler | dasselbe Wirken | Annahme über fremde Spieler, kein Grund zu warten; bei unterbrechbarem Wirken sagt die Protokollzeile, dass ein anderer es gewesen sein kann. |
| BossModReborn | – | Seine Module markieren Wirken zum Unterbrechen oder Betäuben, geben das aber nicht über IPC heraus (Stand 20.10.2026). |

### Erkennung

`SleepInterruptWatch`, ohne Option und ohne Schwelle:
- ein Gegner der Feindesliste, kein Boss (Rang 2 und 6 im Blatt BNpcBase), dessen Wirken
  - eine Fläche ist, die dich oder zwei lebende Mitglieder erreicht (`DataCenter.AreaCastReachesParty`) – hier testet
    jeder Schlaf weiter, ob er sie stoppt;
  - **oder**, solange der Gegner kämpft (`ObjectHelper.IsEngaged`: im Kampf, mit Ziel oder mit einem Wirken auf
    jemanden; wie für die Unterbrechung der Nahkämpfer, Konzept 03, „Unterbrechen, Betäuben, Provozieren: welcher
    Gegner", A612 – ein untätiger Gegner zielt auf niemanden, und der Stopp zöge ihn nur), eines, das das Spiel als
    unterbrechbar führt (`IsCastInterruptible`), jedes: ohne die Grenzen der Stolperfalle
    der Nahkämpfer (`ObjectHelper.CanInterrupt`: mindestens 2 s, kein Kegel, kein Ring, keine Fläche unter 8 y) und
    ohne deren Einstellung „Interrupt enemy casts" (seine Vorgabe vom 27.10.2026, „auf alle als unterbrechbare
    aktionen"). Die Wirkzeit prüft die Entscheidung, die Form ändert nichts daran, dass ein Abbruch hilft;
  - **oder**, ebenso nur von einem kämpfenden Gegner, ein Wirken auf ein einzelnes Ziel ist, das ein Schlaf schon
    einmal abgebrochen hat (`SleepOutcomes`,
    mindestens ein Abbruch): bekannt unterbrechbar, etwa ein Debuff auf ein Mitglied. Eine Fläche zählt dagegen nur,
    wenn sie die Gruppe erreicht – sonst kostet der Abbruch einen GCD für nichts;
  - **oder**, ebenso nur von einem kämpfenden Gegner, ein Wirken, das bei einer früheren Landung einem Mitglied einen
    schädlichen Status legte (dann nur auf ein einzelnes Ziel, aus demselben Grund) oder einen Gegner stärkte oder
    heilte (in jeder Form) – gelernt in `HarmfulEnemyCasts` („Andere schädliche Wirkungen");
- für den Schlaf: ohne Sleep Resistance, nicht von einer gespeicherten widerstehenden Art, in diesem Kampf seltener
  eingeschläfert, als seine Art vor einem Widerstand vertrug (für eine Art ohne eigenen Eintrag legt dieses Konzept
  nicht fest, welcher Eintrag gilt: *Offen*, TODO, „Schlaf: Abnutzung bei einer Art ohne eigenen Eintrag und nach dem
  Ende der Immunität“), und nicht gerade von einem Schlaf
  getroffen (sein Status zeigt sich erst später; am 21.10.2026 gingen zwei Schlafe auf dasselbe Wirken). Gezählt wird
  jeder Schlaf auf den Gegner, wer ihn auch wirkte; und seine Aktion ist nicht als vom Schlaf nicht stoppbar
  gespeichert („Gespeichertes Wissen“). Für die Betäubung gilt diese Sperre nicht: Eine Betäubung bricht auch ein Wirken ab, das unter
  Schlaf weiterläuft (`IsCastWorthStopping` ohne, `IsCastToStop` mit der Sperre).

### Entscheidung

`CustomRotation.StopEnemyCast`, für Heiler und Magier zusammen, im GCD-Pfad nach Notfall und Unterbrechung, vor
Reinigung, Herausforderung, Wiederbelebung und Heilung. Unter mehreren das Wirken, das zuerst endet:

1. *Der eigene Stopper des Jobs* (`CustomRotation.StopEnemyCastByJob`; Stufe „Job", weil nur der Weißmagier unter
   Heilern und Magiern eine Betäubung hat): Sanctga, wenn der Gegner im Umkreis steht, sich noch betäuben lässt
   (`StunWatch.CanStillBeStunned`, kein Boss) und die Zeit reicht.
2. *Sonst der Schlaf*, wenn die Zeit reicht.

„Die Zeit reicht" heißt für beide: Vom Wirken ist mehr übrig als die eigene Wirkzeit (null unter Dualcast oder
Triplecast), der laufende GCD, die gemessene Zeit vom Ende des eigenen Wirkens bis zur Wirkung (vor der ersten Messung
die Laufzeit einer Anfrage) und der gelernte Rest beim Eintreffen. Nicht unter Swiftcast. Beim Heiler nicht, solange ein
Mitglied in der kritischen Klasse steht. Nicht, wenn die Flächenaktion einen Gegner träfe, der noch nicht kämpft,
solange die Zugsperre gilt (`DataCenter.GuardsAgainstPull`: „Don't pull new enemies with AoE", in den Tiefen Gewölben
deren Option, Konzept 23).

**Nahkämpfer und Tank (A996):** Stolperfalle (Abklingzeit 40 s, Nahkampfreichweite) im Fähigkeitenpfad gleich nach der
Unterbrechung und vor jedem Angriff (`CustomRotation.Ability`, `StopEnemyCastByStun`), unter derselben Option. An
derselben Stelle steht der Tiefschlag des Tanks; unter den letzten Fähigkeiten, nach den Angriffen, kämen beide nur in
einem Webfenster, das kein Angriff nimmt. Ziel ist das Wirken eines Nicht-Bosses, das stoppenswert
ist (`IsCastWorthStopping`, „Erkennung") und das das Spiel nicht als unterbrechbar führt – das unterbrechbare bleibt
der Unterbrechung und ihrer Einstellung „Interrupt enemy casts". Dazu: Der Gegner lässt sich noch betäuben
(`StunWatch.CanStillBeStunned`), vom Wirken ist mehr übrig als die Laufzeit bis zur Wirkung und der gelernte Rest beim
Eintreffen, der Gegner steht in Reichweite der Stolperfalle (unter mehreren das Wirken, das zuerst endet, unter denen,
die sie erreicht, damit ein ferner Wirker den nahen nicht verdeckt, A1001), und es ist Zeit zum Weben (`EnoughWeaveTime`, die Torbedingung, mit der Schnitter und Viper Stolperfalle auch
in der Unterbrechung wirken); nie unter Mudra. Die Zeile ist dieselbe wie
beim Weißmagier („stop a cast -> Stolperfalle …"). Der Tank bleibt beim Tiefschlag, der jedes nicht unterbrechbare Wirken
eines kämpfenden Nicht-Bosses betäubt (`ModifyLowBlowPvE`).

*Offen, mit Preis* (TODO, „Stolperfalle und Tiefschlag: unterbrechbares Wirken außerhalb der Grenzen der
Unterbrechung“): Die Unterbrechung nimmt nur Wirken ab 2 s, keinen Kegel, keinen Ring und keine Fläche unter 8 y
(`CanInterrupt`), und mit ausgeschalteter „Interrupt enemy casts" keines. Das unterbrechbare Wirken außerhalb dieser
Grenzen stoppt beim Nahkämpfer und Tank keiner der beiden Wege, während Heiler und Magier es stoppen („Erkennung“): Ein
Nicht-Boss wirkt einen unterbrechbaren Kegel auf die Gruppe, der Weißmagier stoppt ihn mit Sanctga, der Mönch mit
bereiter Stolperfalle nicht. Konstruktion: Stolperfalle und Tiefschlag nehmen jedes stoppenswerte Wirken, das die
Unterbrechung nicht nimmt; Grund wie bei Heilern und Magiern: Die Form ändert nichts daran, dass ein Abbruch hilft.
Preis: 40 s Abklingzeit der Stolperfalle für ein Wirken, das sonst landete; ein Spieler, der „Interrupt enemy casts"
ausschaltet, bekommt den Stopp über die Betäubung trotzdem, wie beim Heiler und Magier.

### Gespeichertes Wissen

Nach dem Vorbild der gelernten Flächentabelle (`HostileCastingAreaPotential`): gelernte Tabellen in
`OtherConfiguration.Files`, beim Start geladen, bei jedem Ausgang gespeichert, beim Speichern mit der Datei
zusammengeführt (Zählungen und Zeiten nur höher, die Anzahl bis zur Abnutzung nur niedriger), nie geschrieben, wenn
das Laden nicht fertig wurde, unlesbar als `.corrupt` beiseitegelegt. Ohne Knopf zum Verwerfen: Die Datei löscht er bei geschlossenem Spiel. Der Ladezustand steht in der
Kopfzeile des Protokolls.

| Tabelle | Schlüssel | Inhalt | Wofür |
|---|---|---|---|
| `SleepResistantKinds.json` | Gegnerart (BaseId) | wie oft sie einen ersten Schlaf als Status oder Aktion abwehrte | Die Art wird nicht mehr eingeschläfert. |
| `SleepDiminishing.json` | Gegnerart (BaseId) | die wenigsten Schlafe in einem Kampf, nach denen sie widerstand (beim Zusammenführen die kleinere Zahl) | Ein Gegner wird in einem Kampf höchstens so oft eingeschläfert. |
| `SleepOutcomes.json` | Aktion des Gegners | Abbrüche und die längste Zeit von der Landung bis zum Abbruch; Fehlschläge und der größte Rest, mit dem der Schlaf trotzdem zu spät kam | Die Regel liest daraus bei jeder Entscheidung die Haltezeit, den nötigen Rest und die nicht stoppbaren Aktionen. |
| `HarmfulEnemyCasts.json` | Aktion des Gegners | Bit 1: legte einem Mitglied einen schädlichen Status; Bit 2: stärkte oder heilte einen Gegner; Bit 4: gelernt nach A1001, nur aus sichtbaren Status (beim Zusammenführen vereinigt). Ein Eintrag ohne Bit 4 stammt aus der Zeit, in der auch unsichtbare Status zählten: Er fällt beim Laden weg, kommt beim Speichern nicht aus der Datei zurück und wird bei der nächsten Landung neu gelernt | Das Wirken gilt als stoppenswert („Erkennung"), solange die Sichtungen es nicht widerlegen (`HarmfulCastSightings.json`, Konzept 13, „Stufe 7"): Erreicht die Aktion in einer neuen Spielversion mindestens zweimal jeden Ort, an dem sich ihr gelerntes Merkmal zeigt (für einen schädlichen Status ein Mitglied mit Schaden, für Stärken oder Heilen eines Gegners irgendein Ziel), ohne es zu zeigen, nie mit, und öfter ohne als früher mit, gilt sie nicht mehr als stoppenswert; eine Landung mit hebt das auf. Sonst kehrte ein Stopp, der gelingt, bei jedem Cast wieder – `SleepOutcomes` sperrt nur, was ein Schlaf nicht stoppt. |
| `SleepLocks.json` (Konzept 13, „Stufe 4") | je Sperre: Art, Grenze, Aktion | Spielversion und Ergebnis der letzten entscheidenden Beobachtung, Spielversion des Versuchs; überschrieben, nicht zusammengeführt, mit Sicherung | Die drei Sperren der vorigen Zeilen halten nur in der Version, die sie sah; eine übernommene bekommt einen Versuch, wenn kein Heilzauber fällig ist und niemand in Gefährdungsklasse 1 steht. Ein gelandeter Schlaf widerlegt Art und Grenze. |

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
| Stopper des Jobs gewählt | „stop a cast -> Sanctga …" |
| Schlaf gewählt | „sleep to stop a cast -> …" (Gegner, Art, Aktion, Restzeit, Unterbrechbarkeit, benötigte Zeit) |
| gewählt, aber nicht gewirkt | „sleep not cast on …", mit dem ersten Grund, aus dem die Regel den Schlaf nach der Wahl nicht mehr wählte, und dem letzten, wenn er abweicht: in Bewegung oder sonst nicht wirkbar, ein Mitglied in der kritischen Klasse, zu wenig Zeit (Rest gegen Bedarf), der Stopper des Jobs, Swiftcast, das Wirken beendet; ohne Grund kam ein GCD davor im Pfad. Der erste entscheidet: Er fiel, als der GCD anders ging; „das Wirken beendet" folgt jedem verfallenen Schlaf und überschreibt ihn nicht (A738). Endet der Kampf nach der Wahl, heißt der Grund „the fight ended“, weil die Regel danach nicht mehr gefragt wird (A969). |
| widerstanden | „sleep resisted by …: immune, its kind is stored" bzw. „… after N sleep(s) in this fight: worn down" |
| unverwundbar | „sleep did not reach …" (nur für die Sitzung) |
| Wirken bricht ab: der Zauberbalken endet früher als Laufzeit einer Anfrage und ein Bild, und binnen eines GCD folgt keine Wirkung | „sleep stopped …" mit der Zeit seit der Landung |
| Zauberbalken endet früh, die Wirkung folgt | „sleep did not stop …", mit dem frühen Ende des Balkens |
| zu spät | „sleep did not stop …; too late" mit dem neuen nötigen Rest |
| nicht stoppbar | „sleep did not stop …; … not tried on it again" |
| nach dem Ende gelandet, Gegner gefallen, zugleich betäubt | „sleep landed on … after … had ended - gone off, interrupted by someone else or the enemy fell“ bzw. „sleep on …: it fell before … could resolve - no answer“ |
| Wirken als schädlich gelernt | „learned: … lays a harmful status on a member" bzw. „… strengthens or heals an enemy - its casts are worth stopping from now on"; bei einem schädlichen Status aus einer Fläche „… - an area cast: stopped only where it reaches the party, as any area attack" (A1012) |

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
- *Rollen:* Der Tank stoppt mit Tiefschlag schon jedes Wirken eines kämpfenden Nicht-Bosses, das nicht unterbrechbar
  ist (`ModifyLowBlowPvE`); für ihn ändert sich nichts. Der Nahkämpfer stoppt mit Stolperfalle über die Unterbrechung
  unterbrechbares Wirken (`ObjectHelper.CanInterrupt`) und dazu, was stoppenswert und nicht unterbrechbar ist
  („Entscheidung", Nahkämpfer und Tank, A996); ohne das bliebe ihm dieselbe Lücke, breiter (auch Flächen). Preis: Die 40 s
  Abklingzeit fehlen einem unterbrechbaren Wirken, das in dieser Zeit beginnt; Stolperfalle ist sein einziger Stopper. Der
  Schaden, der sicher landet, wiegt schwerer als einer, der vielleicht kommt (seine Spielweise), wie beim Tiefschlag
  des Tanks. Fernkämpfer haben keinen Stopper außer Kopfstreifschuss (nur unterbrechbar): Stufe leer.

**Optionen.**
- (0) Nullvariante: belassen. Jedes solche Wirken landet, in jedem Kampf.
- (1) Jedes unbekannte Einzelziel-Wirken einmal versuchen und den Ausgang lernen. Kostet einen GCD je unbekannter
  Aktion, meist für einen bloßen Treffer auf den Tank – in einem Tiefen Gewölbe mit Dutzenden Gegnerarten viele.
- (2) Aus der Landung lernen, ob das Wirken schadet, und es danach stoppen. Kostet die erste Landung je Aktion.
- (3) Wie (2), dazu Einzelziel-Schaden über einer gelernten Schwelle. Schaden beantworten Heilung und Schutz zu
  geringerem Preis als ein GCD je Wirken; eine Schwelle wäre ein fester Wert ohne Grund im Kampf.
- (4) Eine feste Liste schädlicher Aktionen. Veraltet mit jedem Patch, deckt nur, was jemand eingetragen hat.
- Rückbau: der Commit; die Datei löscht er bei geschlossenem Spiel.

**Abwägung (SWOT).** (2) gewählt.
- Stärken: Gestoppt wird nur, was nachweislich schadet; der Versuch fällt beim zweiten Wirken derselben Aktion, in
  jedem Inhalt und über Sitzungen. Die vorhandenen Sperren gelten weiter: Ein Schlaf, der das Wirken nicht abbricht,
  sperrt die Aktion für den Schlaf (`IsUnstoppable`), Sanctga betäubt weiter.
- Schwächen: Die erste Landung je Aktion trifft. Ein schädlicher Status von kurzer Dauer kostet einen GCD ohne Schaden
  für wenig. Dass der Status sicher landet, wenn niemand stoppt, sagt nicht, dass er sicher schadet: Seine Spielweise
  wiegt die Wahrscheinlichkeit des Schadens, und diese Regel misst nur, dass ein Status der Kategorie „schädlich“ landete
  (*Offen, mit Preis*, TODO, „Stopp schädlicher Wirkungen: Wahrscheinlichkeit des Schadens nicht gemessen“).
  Konstruktion: gestoppt wird ein Wirken, dessen gelernter Status über den Treffer hinaus schadet – Schaden über Zeit,
  Aktionssperre, Verhängnis, Heilsenkung oder eine Dauer über der Zeit bis zum nächsten Wirken desselben Gegners; ein
  Status, der nur den Schaden des nächsten Treffers hebt, zählt wie Schaden, den Heilung und Schutz billiger tragen als
  ein GCD je Wirken (Grund wie Option 3). Preis: Eine Verwundbarkeit, die einem großen Treffer vorausgeht, geht durch,
  und der Treffer fällt größer aus.
- Chancen: Tiefe Gewölbe und Dungeons mit wiederkehrenden Gegnerarten; Gegner, die sich gegenseitig heilen.
- Bedrohungen: Ein Gegner, dessen Wirken nur nebenbei einen schädlichen Status legt (etwa Verwundbarkeit nach einem
  Treffer), wird ebenso gestoppt; das kostet den GCD, schützt aber vor dem Status. Begleiter (Chocobo) und die Bestien
  des Crucible sind keine Gegner und lehren nichts. Bosse stoppt die Regel ohnehin nicht.
- (1) verliert, weil es den GCD auch dort kostet, wo nichts zu verhindern ist; (3) aus dem genannten Grund; (4) altert.

**Falsifikation.**
- *Kein Defekt:* teilweise zutreffend – seine Debuff-Fälle im Pilgers Pfad waren gedeckt. Widerlegt für das nicht
  unterbrechbare Einzelziel-Wirken und das stärkende Wirken: Ohne die gelernte Wirkung würden beide nie versucht
  (`IsCastWorthStopping`, A995).
- *Option falsch:* Ein Status, den das Spiel als schädlich führt, ist für den Spieler schädlich; ein nützlicher auf einem
  Gegner nützt dem Gegner. Gegenprobe der Kategorien an den Fällen: Pyretisch und Verwünschung 2 (xivapi, 30.11.2026).
  Ein Mitglied, das sich selbst einen schädlichen Status legt, ist kein Gegner und lehrt nichts.
- *Ausgeliefert, nichts ändert sich – warum?* Weil das Wirken zu kurz ist (Boshaftigkeit 2,7 s gegen rund 3 s für einen
  Schlaf), der Gegner widersteht, ein Boss wirkt oder die Aktion in seinen Inhalten nicht vorkommt. Tragende Annahme:
  Die Landung eines Einzelziel-Wirkens kommt mit dem Status im selben Satz. Lauf: die Zeile „learned: …" nach dem ersten
  solchen Wirken; Vorhersage im Archiv (A995).

### Warum so

- Seine Spielweise: Sicherheit der Gruppe vor Schaden, gewichtet mit der Wahrscheinlichkeit. Ein laufendes Wirken
  landet, wenn niemand es abbricht.
- Sanctga vor dem Schlaf (seine Präzisierung): Er betäubt jeden Gegner im Umkreis, macht Schaden und kostet weniger MP;
  der Schlaf kostet einen GCD ohne Schaden und wird vom nächsten Treffer geweckt.
- Universell zuerst: Die Regel gilt für jede Rolle mit einem Schlaf; der Stopper des Jobs ist ein Einhängepunkt, den
  unter Heilern und Magiern nur der Weißmagier füllt.
- Ein Fehlschlag mit wenig Rest beweist den falschen Zeitpunkt, nicht eine nicht stoppbare Aktion.
- Ob ein Wirken losging, zeigt seine Wirkung im Effekt-Handler, nicht das Ende des Zauberbalkens: Der Balken endet im
  Client unterschiedlich früh, die Wirkung kommt nur, wenn das Wirken ausgeführt wurde.
- Voreinstellung an: Eine neue Regel steht als Option ab Werk an, damit sie im Spiel getestet wird; ausgeschaltet gilt
  das Verhalten ohne sie (seine Regel, 29.09.2026).

### Ausgeschlossen

- Swiftcast für den Stopp (seine Vorgabe).
- Bosse.

### Grenzen und Lagen

- *Kurzes Wirken:* Beide brauchen ihre Wirkzeit, den laufenden GCD, die Laufzeit und den Rest; ein kurzes Wirken lässt
  keinen Platz – Boshaftigkeit des Mimiks mit 2,7 s etwa nie für einen Schlaf. Rotmagier mit Dualcast und Schwarzmagier mit Triplecast schlafen sofort und verbrauchen den Sofortzauber.
- *Betäubung erschöpft:* Nach wiederholter Betäubung ist ein Gegner vorübergehend immun (`StunWatch`); dann bleibt der
  Schlaf.
- *Lange Kämpfe:* Die Abnutzung endet nach einer Weile wieder; die Regel sperrt den Gegner trotzdem bis zum Kampfende,
  weil die Dauer unbelegt ist. Das kostet je Ende der Immunität (Gemeinschaftsquellen: 30 bis 60 s) die Schlafe, die
  der Gegner danach wieder vertrüge – nur auf einem Nicht-Boss, der so lange lebt (*Offen*, TODO, „Schlaf: Abnutzung bei
  einer Art ohne eigenen Eintrag und nach dem Ende der Immunität“).
- *Wiederholtes Wirken:* Wirkt der geweckte Gegner erneut, kostet jeder Abbruch wieder einen GCD.
- *Gewählt, aber nicht gewirkt:* Die Wahl gilt nur für den Augenblick; bewegt er sich danach oder fällt ein Mitglied
  in die kritische Klasse, geht der GCD anders – beides gewollt. Ein oGCD schließt das Fenster nicht: Ein bereiter GCD
  geht im Dispatch immer vor, und Fähigkeiten ruhen in den letzten 0,5 s vor ihm (`CustomRotation.Ability`). Siebenmal
  an zwei Abenden ging ein gewählter Schlaf nicht hinaus (A453, A457); in einem Fall webte RSR 0,9 s nach der Wahl eine
  Fähigkeit, obwohl der GCD nach höchstens 0,3 s bereit war – der Schlaf war da schon nicht mehr der gewählte GCD.
  Am 11.11.2026 (A738) war es Bewegung: Schlummer gewählt bei 6,7 s Rest und 5,7 s Bedarf; als der GCD 1,4 s später
  frei wurde, lief er (8 y in 3 s laut ACT-Positionen), und das sofort wirkende Windra ging. Die Zeile nennt den ersten
  Grund nach der Wahl, hier die Bewegung, nicht „the cast ended" (A738).
- *Vierer-Instanz:* die Hauptlage. *Allianzraid:* gezählt wird die eigene Gruppe.
- *Stufensynchron:* Schlaf ab Stufe 10, Schlummer ab 8, Sanctus ab 45, Sanctga ab 82 (`EnoughLevel`).
- *Zwei Rechner:* Beide Tabellen werden beim Speichern mit der Datei zusammengeführt; gleichzeitig laufende Spiele
  verlieren keine Messung.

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

**Prüfgrad:** Protokolle gelesen; statisch, Prüfskripte, Compile lokal; im Spiel nicht beobachtet. Die Regel lernt
selbst, das Protokoll zeigt es.

## Die Vorgaben des Auftraggebers

### Wozu die Aussetzbedingungen da sind

Zweck und Engpass stehen in „Antwort“: Die Heilbarkeit des Tanks haengt an der Gegnerzahl, und die
Drosselung – Verlangsamung, Betaeubung durch Sanctus und was sonst zur Verfuegung steht – kauft gestreckt
die Zeit, in der die Gegner sterben (Vorgabe 1). Daraus folgen die Aussetzregeln des Weißmagiers:

- **Der Einschub nach dem Sanctus**, ausgeschrieben in „Der Einschub nach dem Sanctus“.
- **Das Aussetzen bei fremder Drosselung.** Traegt bereits eine andere Minderung, ist die Betaeubung
  jetzt weniger wert als spaeter; sie wird aufgehoben, damit sie den Zeitraum verlaengert, statt ihn
  zu verdoppeln.
- **Das Aussetzen, solange ein Tank The Blackest Night traegt**, ausgeschrieben in Konzept 10, „Die Gegenrichtung:
  der Weißmagier hält Sanctus zurück“: Eine Betaeubung in der Barriere nimmt ihr den Strom, gegen den sie aufgezehrt
  werden soll.

**Bedingung ueber allem, und sie gilt fuer jede dieser Regeln: ausgesetzt wird nur, solange die
Gegner ueberhaupt noch betaeubt werden koennen.** Ist die Betaeubungskette abgearbeitet und alles im
Wirkbereich immun, gibt es nichts mehr zu strecken und nichts mehr zu sparen - dann ist das Aussetzen
sinnfrei und kostet nur den Flaechenzauber. Gemessen wird die Bedingung je Regel verschieden. Beim Einschub haelt
Sanctus nur, solange im Wirkradius eine Betaeubung laeuft oder der eben gelandete Sanctus einen Gegner betaeubt hat
(„Warum die Bedingung so lautet, wie sie lautet“). Beim Aussetzen bei fremder Drosselung, beim Aussetzen fuer The
Blackest Night und in der Barrierenregel des Dunkelritters gilt `headroom` aus `SurveyStuns`: Mindestens ein Gegner im
Wirkbereich ist weder betaeubt noch immun. Der Einschub braucht das andere Maß, weil er eine laufende Betaeubung
streckt: Unmittelbar nach einem Sanctus, der alle betaeubt hat, ist `headroom` falsch, und der Einschub griffe in der
Lage, fuer die er gebaut ist, nie. Bei den anderen Regeln weicht `headroom` von seiner Bedingung ab: Ein betaeubter,
noch nicht immuner Gegner kann weiter betaeubt werden, zaehlt aber nicht. Steht ein verlangsamtes Rudel oder ein Rudel
unter der Barriere ganz in einer Betaeubung, endet die Rueckhaltung, und der naechste Sanctus faellt in die laufende
Betaeubung, die er ueberschreibt (*Offen, mit Preis*, TODO, „Spielraum der Betäubung: ein betäubter Gegner zählt als
nicht mehr betäubbar“: Konstruktion: Spielraum heißt, mindestens ein Gegner im Wirkbereich ist nicht immun; Preis: der
Flächenzauber wartet, bis die laufende Betäubung endet – das ist der Zweck der Rückhaltung).
Immun heißt, was der Kampf gezeigt hat (`StunWatch`, A272): eine Betäubung, die das Spiel als widerstanden
meldet, oder eine betäubende Aktion, die traf, ohne zu betäuben. Die Abnahme nach jeder Anwendung zeigt das
Spiel nicht als Status; „Stun Resistance" (39, 1349) ist die Dauerimmunität bestimmter Gegner (xivapi).

**Zweite Bedingung beim Aussetzen bei fremder Drosselung: der verbleibende Strom muss bewaeltigbar sein.** Der Anteil sagt, dass
gedrosselt wird - er sagt nicht, dass der Rest durchzuheilen ist. Drei Gegner bei voller Leistung
traegt ein HoT, neun laufen jeder Faehigkeit davon; dort ist die Betaeubung **jetzt** mehr wert als
spaeter, gleich wie gross der verlangsamte Anteil ist. Eine Drosselung zu strecken, die der Tank
nicht lange genug ueberlebt, um von ihr zu haben, ist kein Gewinn. Das ist die **Schranke** der
Aussetzregel und nicht ihr Ausloeser — und sie zaehlt nur, wo ueberhaupt betaeubt werden kann.

**Bewaeltigbar wird gemessen, nicht gesetzt.** Die Frage lautet nicht „wie viele Gegner stehen da",
sondern „haelt die Gruppe“. `AnyPartyMemberFallingWithinHealWindow` beantwortet sie am
Gesundheitsverlauf: Faellt ein Mitglied innerhalb der Zeit, die ein aufgeschobener Sanctus kostet — GCD-Rest plus
ein GCD —, wird nicht ausgesetzt. Faellt niemand, wird ausgesetzt, gleich wie gross das Paket ist. Beim Einschub nach
dem Sanctus fehlt die Schranke: Dort laeuft die Betaeubung bis zur Landung des naechsten Sanctus ohnehin, und ein
sofortiger Sanctus drosselt nichts, er ueberschriebe sie.

**Warum das die Gegnerzahl schlaegt, am Spielgeschehen:** Neun Gegner, die ein Heiler im Griff hat,
sind genau die Lage, in der das Strecken der Drosselung am meisten bringt — eine Schwelle auf die
Gegnerleistung sperrte dort. Drei Gegner, die den Tank umbringen, sind die Lage, in der es nichts
bringt — eine solche Schwelle gaebe dort frei. Das Maß wiese in beiden Faellen in die falsche Richtung,
weil es die Gegnerseite misst statt der eigenen.

*Der Deckel:* Die beiden Eckwerte stammen vom Auftraggeber (300 tragbar, 900 aussichtslos); ein Wert
dazwischen ist kein Messergebnis. Als optionaler Deckel bleibt `HoldHolyMaxHostileOutput` erhalten,
Standard 0 = aus — eine Einstellung zu entfernen verwirft einen bereits gespeicherten Nutzerwert.

### Der Grenzwert gilt für den gesamten Schadenseingang

**Es geht nicht um die Verlangsamung, sondern um die Kontrolle des eingehenden Schadens.** Dazu
dienen Reflexion, The Blackest Night und die uebrigen Minderungen des Tanks ebenso. Der
Schadenseingang **einschliesslich eingerechneter Schadensreduktion und Mitigation** soll zu jedem
Zeitpunkt bestimmte Grenzwerte nicht ueberschreiten.

**Was der Baum davon misst**, vollstaendig, weil die Frage groesser ist als die Sanctus-Regel, an der sie
auffiel:

| Was zu messen waere | Stand im Baum |
|---|---|
| Drosselung **auf der Gegnerseite** — Slow, Reflexion, Feint, Stumpfsinn, Dismantle | `HostileOutputPercent`, je Satz aus dem Wirktext belegt |
| Minderung **auf der eigenen Seite**, gruppenweit — Sacred Soil, Temperance, Troubadour | `GetCurrentMitigationPercent`, aber fuer einen **einzelnen bevorstehenden Treffer** gebaut, mit Magisch/Physisch-Heuristik, nicht fuer den Dauerstrom |
| Minderung **des Tanks persoenlich** — Rampart, Bollwerk, Sentinel, Schattenwall, Vengeance | **nicht als Satz gemessen.** `StatusHelper.RampartStatus` fuehrt die Ids und dient als Doppelbelegungssperre (`StatusProvide`) und als Ja/Nein-Pruefung „gedeckt“ (`HasMajorMitigation`, `HoldReprisalForRaidwide`) — nie zur Messung |
| Die Saetze dieser Minderungen | **liegen vor**, aus den Wirktexten erzeugt (`DefensiveValues.g.cs`); die Ratenrechnung braucht sie nicht, weil der beobachtete Verlauf netto ist („Was ein beobachteter Verlauf leistet“) |

**Der Anspruch ist aus Laufzeitbeobachtung erfuellt, ohne einen gesetzten Grenzwert – ausser im Auftakt eines Pulls ohne Ankuendigung und bei der Frage, welches Mittel die Ursache trifft (Punkte „Blind fuer den ersten Treffer“ und „Keine Zuordnung“ in diesem Abschnitt).** Das
ist der Weg mit dem kleinsten Eingriff und der groessten Deckung, weil die Maschinerie dafuer bereits im
Baum stand; sie war nur nicht auf die Gruppe angewandt.

`DataCenter.RecordedHP` ist eine Zeitreihe von Gesundheitsanteilen der Gruppe **je Objekt-Id**: einmal je
Sekunde ein Eintrag, 240 tief, also vier Minuten Historie. `ObjectHelper.GetTTK` liest daraus fuer
ein Mitglied den Abfall seit dem letzten Mal, da es mindestens so hoch stand, bis zum gleitenden Mittelwert der
letzten fuenf Proben und schaetzt die Zeit bis auf null.
`TargetUpdater.UpdateTimeToKill` fuellt die Reihe fuer die Gruppe (A91). Gegner fuehrt seit Upstream 3c6ce9ee2 `TimeToKillTracker`: eine Ausgleichsgerade ueber
die letzten 30 s, die bei jedem Anstieg der Gesundheit neu beginnt. Fuer ein Mitglied, das geheilt wird,
hielte sie nichts, und mit ihr fielen Vorausschau und Selbstkorrektur aus; die Gruppe bleibt deshalb in der
eigenen Reihe (A341). Der Bezugspunkt des Abfalls rückt zu jeder späteren Probe vor, die mindestens so hoch steht
(A356): Bliebe er bei der ersten beschädigten Probe der vier Minuten, läge nach einem harten ersten Treffer eines
Pulls jede spätere Gesundheit darüber – die Vorausschau sähe für dieses Mitglied bis zu vier Minuten nichts.
*Bilanz im Kampf* (`party_ttk_model.py`, Regelkreis mit einem Heiler, der nach der Vorausschau heilt, 300 zufällige
Tank-Kämpfe bei den Voreinstellungen, je 200 bei den Schwellenpaaren 50/55 % und 80/85 %): Der wandernde Bezugspunkt ist nie schlechter als der feste und braucht nicht mehr
Heilungen; nach hartem erstem Treffer mit hohen Schwellen (80/85 %) 0,26 statt 0,30 s je Kampf unter 30 %. Der
Unterschied ist klein, weil der blinde Fleck meist in Sekunden fiel, in denen der Heiler ohnehin heilte. Was
überwiegt, ist die Vorausschau selbst: Gegen abgeschaltete Vorausschau halbiert sie bei Schwellen von 50/55 % die
Tode (in 200 Kämpfen 13 und 16 statt 27 und 38, je nach Härte des ersten Treffers) und senkt bei den
Voreinstellungen die Zeit unter 30 % um ein Drittel.
*Verworfen:* Upstreams Gerade für die Gruppe (verliert die Reihe bei voller Gesundheit, sieht im Wechsel aus Schaden
und Heilung kaum ein Gefälle – im Regelkreis die schwächste Schätzung, mit Toten) und das stärkere Gefälle beider
(etwas weniger Zeit unter 30 %, aber mehr Heilungen und vereinzelt ein Toter); im offenen Vergleich schlug der
wandernde Bezugspunkt öfter falschen Alarm, im Regelkreis kostete das keine Heilung.

**Was ein beobachteter Verlauf leistet, das eine Hochrechnung nicht leistet:** Er ist bereits netto.
Jede Minderung, jede Mitigation, jede Barriere und jede fremde Heilung stecken darin, ohne dass
irgendeine Liste gepflegt werden muesste — auch die, die es im Baum gar nicht gibt. Damit entfaellt
der ganze Bedarf an Minderungssaetzen je Status, und mit ihm die Alterung, der eine solche Liste
unterliegt.

**Und der Grenzwert wird damit relativ statt absolut.** Die Frage lautet nicht „liegt der
Schaden unter X", sondern **„ist die Restzeit kuerzer als die Zeit, die die eigene Heilung braucht"** —
und beide Seiten sind zur Laufzeit bekannt: die Restzeit aus dem Verlauf, die Heilzeit aus der
Restzeit des GCD und einem vollen GCD („Der Verbraucher: vorausberechnete Gesundheit statt zweiter Mechanismus“). Ein
gesetzter Grenzwert ist damit nicht noetig, auch nicht die Grenze zwischen „bewaeltigbar" und „aussichtslos". Die
Schaetzung selbst traegt Konstanten: 240 Proben Tiefe, eine Probe je Sekunde, 2,5 s Mindestbeobachtung (`CheckSpan`),
Mittel ueber fuenf Proben, Begrenzung des Korrekturfaktors auf 0,25 bis 4 und dessen Glaettung. Keine davon ist hier
hergeleitet. Die obere Grenze wirkt in der gefaehrlichen Richtung: Faellt ein Mitglied sechsmal so schnell wie
vorhergesagt, bleibt die korrigierte Restzeit anderthalbfach zu lang, und die Heilung faellt zu spaet (*Offen, mit
Preis*, TODO, „Vorausschau: Konstanten der Schätzung ohne Herleitung, Obergrenze des Korrekturfaktors“: Konstruktion:
je Konstante Herleitung oder Messweg, die Obergrenze aus dem steilsten beobachteten Einbruch; Preis: ohne Begrenzung
übernähme eine einzelne Spitze den Faktor).

**Heilung verfaelscht die Messung nicht, sie beantwortet die Frage mit.** Steigt der
Gesundheitsanteil, liefert `GetTTK` `NaN` — kein Todeszeitpunkt absehbar. Der beobachtete Verlauf ist
also der **Nettotrend** und damit unmittelbar die Antwort auf „komme ich mit dem Heilen nach": Faellt
er trotz laufender Heilung, reicht sie nicht.

**Die Groesse ist praeventiv, nicht rueckwaertsgewandt.** Faellt ein Mitglied von 90 % mit rund 11 % je Sekunde, meldet `GetTTK`
„in acht Sekunden tot" — das ist die Vorhersage, und sie liegt acht Sekunden vor dem Ereignis, um
das es geht. Genau darauf zielt die Vorgabe des Auftraggebers, dass **vorab** einzugreifen ist und
der Tank gar nicht erst fallen soll. Was die Groesse nicht kann:

- **Blind fuer den ersten Treffer.** Vor 2,5 Sekunden Beobachtung (`CheckSpan`) liefert `GetTTK`
  `NaN`, und abgetastet wird einmal je Sekunde. Der Eroeffnungsschlag eines Pulls ist daraus nicht
  vorhersehbar — dafuer bleibt die Vorhersage von BossModReborn zustaendig. Erst wenn die Reihe
  2,5 s Beobachtung traegt, hat sie eine Rate, und die Vorausschau steht; die Treffer dieser ersten Sekunden fallen
  ungesehen.
  **Für angekündigte Treffer ist die Grenze geschlossen, aus Beobachtung:** Ein angekuendigter Cast, dessen
  Schadenspotential aus frueheren Einschlaegen bekannt ist, sagt den ersten Treffer voraus, bevor er
  faellt (Konzept 13), und die Vorausheilung, das Minderungsurteil, die Schranke und der Tankbuster-Plan lesen ihn,
  ohne auf den Verlauf zu warten (A340). Offen bleibt der Auftakt eines Pulls ohne Ankündigung: Dort fehlt jede
  Größe außer der Gegnerzahl. Eine gelernte Rate je Gegner wäre eine neue Vorhersage für 2,5 s, in denen die
  Schwellen der Heilkette schon auf die aktuelle Gesundheit antworten und die Tanks ihre schnellen Pull-Mittel nach der
  Gegnerzahl setzen – nicht gebaut. Die großen Abklingzeiten der Tanks warten im Pull auf den Verlauf (Konzept 09, „Die
  Abwehr im Pull"). Die eigenen Minderungen einzurechnen hülfe hier nicht: Vor dem ersten Treffer
  gibt es keine Rate, die sie skalieren könnten.
- **Traegheit, und sie ist gemessen.** `GetTTK` misst den Abfall seit dem Bezugspunkt geteilt durch die
  Zeit seitdem — der letzten Probe, die mindestens so hoch stand wie die jetzige (A356) — eine Durchschnittsrate ueber diese Spanne, keine Momentanrate. Ein ploetzlicher Einbruch wird darin verwaessert, und der Fehler geht in die
  gefaehrliche Richtung: Die gemeldete Restzeit ist **zu lang**, eine Regel darauf griffe zu spaet.
  Behoben ist das nicht durch eine gesetzte Zahl, sondern durch Selbstkorrektur (der folgende Absatz).
- **Keine Zuordnung.** Der Verlauf sagt, **dass** die Gesundheit faellt, nicht **warum**. Eine Regel,
  die entscheiden soll, ob gerade Reflexion oder Rueckstoss das richtige Mittel ist, findet die
  Antwort darin nicht.

**Die Schaetzung prueft sich selbst, und dafuer braucht es keinen externen Beobachter.** Vor einer
Sekunde hat `GetTTK` gesagt, dieses Mitglied erreiche in N Sekunden null; die soeben abgelegte
Abtastung sagt, was die Gesundheit tatsaechlich getan hat. Der Vergleich beider ist Arithmetik auf
zwei Zahlen, die das Plugin ohnehin haelt — jede Sekunde, fuer jedes Mitglied, ohne je wegzusehen.
Er leistet damit mehr, als eine berichtete Spielsitzung leisten koennte.

- **Gemessen wird ein Faktor**, kein Satz: tatsaechlicher Abfall geteilt durch vorhergesagten Abfall
  (`ObjectHelper.ScoreTtkForecast`). 1,0 heisst, der Trend hielt; 2,0 heisst, die Gesundheit fiel
  doppelt so schnell wie vorhergesagt, die Rohzahl war also doppelt zu lang.
- **Nur Abfaelle zaehlen.** Ein steigender Anteil heisst, dass eine Heilung angekommen ist; darueber,
  wie gut der Fall vorhergesagt war, sagt er nichts, also wird die Abtastung uebersprungen statt als
  negativer Beitrag verrechnet.
- **Geglaettet und begrenzt** auf 0,25 bis 4, damit eine einzelne Spitze den Faktor nicht uebernimmt.
- **Gelesen wird die korrigierte Zeit** (`GetCorrectedTTK` = `GetTTK` geteilt durch den Faktor). Die
  Korrektur setzt keinen Grenzwert; sie faellt aus der Beobachtung, mit den Konstanten aus „Der Grenzwert gilt für den
  gesamten Schadenseingang“.
- **Von jetzt an gerechnet.** Abgelegt wird die Vorhersage einmal je Abtastung (1 Hz); gelesen wird sie
  abzueglich der Zeit seit der Ablage, nie unter 0 (A523). Kaeme sie so zurueck, wie sie abgelegt war, waere sie bis zu
  1 s zu lang. Das traefe jede Regel mit einem Fenster unter einer Sekunde: Anfreunden des Beastmasters (Konzept 01,
  A2) kaeme dadurch bei rund der Haelfte der Kills nach dem Fall (gerechnet, `bst_capture_model.py`); Six-sided Star
  als letzter Schlag (Konzept 14, A413) koennte so den letzten GCD verpassen (Schluss aus dem Code).
- **Gefuehrt fuer jedes Gruppenmitglied und jeden Gegner** (`TargetUpdater.UpdateTimeToKill`, A463). Fuer
  einen Gegner liest `GetTTK` Upstreams Tracker, eine Gerade ueber 30 s, die zu Beginn eines Bursts
  hinterherlaeuft; der Faktor misst genau das. Nur fuer die Gruppe gefuehrt, waere
  `GetCorrectedTTK` fuer jeden Gegner unbekannt, und Six-sided Star als letzter Schlag (Konzept 14,
  A413) und die Messung, die beim Gelehrten ueber Bio entscheidet (Konzept 18, A387), liefen nie in
  ihrem Zeitpfad.

**Einer Ablesung bedarf die Korrektur nicht.** Bleibt der Faktor ueber einen Pull hinweg nahe 1, wirkt
sie nicht; laeuft er hoch, sobald eine Gruppe anbindet, ist die Rohzahl die zu spaete, und die Regeln
lesen ohnehin die korrigierte.

### Der Verbraucher: vorausberechnete Gesundheit statt zweiter Mechanismus

**Eine Schwelle, die einen Stand vergleicht, verwechselt Pegel und Rate.** `HealthSingleAbility`,
`HealthTankRatio`, `HealthForDyingTanks` sind Staende; die Gefahr ist aber ein **Zufluss**: Wer schnell faellt, unterschreitet seine Schwelle mit weniger
Restzeit, als die dadurch ausgeloeste Heilung zum Ankommen braucht — GCD-Rest, dann Cast. Der Zauber
geht nach dem Tod heraus. Bei schwachem Zufluss ist dieselbe Schwelle frueh genug; die Korrektur
muss deshalb mit der Rate skalieren und darf kein fester Abschlag sein.

**Gewaehlt ist, die gelesene Groesse zu ersetzen, nicht einen Mechanismus danebenzustellen.** Die
Frage einer Regel lautet nicht „wie steht dieses Mitglied", sondern „wie steht es, wenn meine
Heilung ankommt". Damit erben Schwellen, Rangstufen und Kurzschluesse die Vorausschau, ohne dass
einer von ihnen umgebaut wird.

**Das Tor entscheidet vor allen anderen.**
`FindHealTarget` verwirft jeden Kandidaten, dessen Gesundheit nicht unter `AutoHealRatio` liegt
(Vorgabewert 0,8), **bevor** Rangstufe und Kurzschluesse ihn je sehen. Auf der schlichten Groesse
gelesen faellt damit genau der Fall heraus, fuer den die Vorausschau gebaut ist: ein Tank bei 90 %,
der in sechs Sekunden bei null ist. Die uebrigen vier Lesestellen haetten weiterhin richtig
ausgesehen, waehrend die Wirkung vollstaendig ausgeblieben waere. Der Filter liest deshalb ebenfalls
die Vorausschau — das ist keine Ueberheilung, denn die Grenze soll einen Zauber davor bewahren, an
jemanden zu gehen, der ihn nicht braucht, und wer beim Landen bei 34 % steht, braucht ihn. Ein Mitglied, das seinem HoT
ueberlassen ist, faellt ebenfalls heraus (Konzept 07, „Ohne Gefahr trägt der HoT“, A1041), ausser in der Fuellheilung.

```
Anteil = max(0, 1 − Vorlaufzeit / korrigierte Restzeit)
Vorlaufzeit (GCD-Heilung)  = GCD-Rest + ein voller GCD
Vorlaufzeit (oGCD-Heilung) = max(verbleibende Ausfuehrungssperre, Restwirkzeit eines laufenden Zaubers)
```

Beides aus dem Spielzustand, keine gesetzte Zahl. Ein Heiler unter Presence of Mind blickt kuerzer
voraus — richtig, er kann frueher handeln. Eine oGCD-Heilung landet, sobald Ausfuehrungssperre und
ein laufender Zauber sie freigeben — ueber einen Zauber hinweg laesst sich nichts einweben. Mit dem
GCD-Vorlauf fielen Benediction, Essential Dignity oder Druochole bis zu einen GCD zu frueh und fehlten
danach einem echten Notfall. Durchgerechnet: korrigierte Restzeit des Tanks 10 s, GCD 2,5 s zur Haelfte
abgelaufen. GCD-Vorlauf 3,75 s, Anteil 0,625: Ein Tank bei 48 % liest sich als 30 %, und eine
Benediction-Schwelle von 30 % fiele jetzt statt in knapp vier Sekunden. Vorlauf 0,5 s (Sperre): liest
sich als 46 %, sie faellt, wenn er wirklich dort ankommt. Der Text der Einstellung
verspricht „the health … by the time a heal started now would land" und bindet (A213). Unterschieden
wird an allen Lesern: Heilflaggen (Faehigkeit gegen Zauber), Heilzielwahl (`IsRealGCD` der Aktion) und
die Schwellen der Jobrotationen. Die kritische Klasse behaelt den GCD-Vorlauf, weil sie fuer
Heilung, Abwehr-Halt und Lux Solaris dieselbe Definition ist.

**Der GCD-Vorlauf rechnet einen vollen GCD, nicht die Wirkzeit der Heilung, die faellt.** Fuer Cure II (Wirkzeit
2,0 s bei 2,5 s Erholzeit, Blatt `Action` #135) blickt er 0,5 s zu weit voraus, fuer eine Sofortheilung – Afflatus
Solace (#16531, Wirkzeit 0, eine Lilie), Regen – einen ganzen GCD. Die Heilung mit begrenzter Ressource faellt dann bis
zu 2,5 s frueher, als der Verlauf verlangt, und fehlt danach einem echten Notfall; das ist derselbe Fehler, den der
oGCD-Vorlauf vermeidet. Einen Grund fuer den vollen GCD nennt das Konzept nicht (*Offen, mit Preis*, TODO,
„Vorausschau: Vorlauf der GCD-Heilung mit vollem GCD statt Wirkzeit“: Konstruktion: GCD-Rest plus angepasste Wirkzeit
der Heilung, die die Regel waehlt, 0 bei Sofortheilungen; Preis: Schwelle und Zielwahl haengen dann an der gewaehlten
Heilung, die bei der Zielwahl noch offen sein kann).

**Heilart heisst, wann die Heilung landet — nicht, ob die Aktion ein oGCD ist** (A221). Vier oGCDs
heilen erst mit dem naechsten GCD und blicken deshalb wie eine GCD-Heilung voraus, bei der Schwelle wie
bei der Zielwahl (`ActionSetting.HealsWithNextGcd`, gesetzt in den Basisrotationen):

| Aktion | Wirktext (Job-Guide) | Womit die Heilung landet |
|---|---|---|
| Synastry | „the bond will also recover HP equaling 40% of the original spell" | mit der naechsten Einzelheilung (Benefic, Benefic II, Aspected Benefic) |
| Krasis | „Increases HP recovery via healing actions … by 20%" | mit der Heilung danach; der Weise wirkt es nur vor einer Heil-GCD |
| Soteria | „increasing the cure potency of Kardion effects … by 70%" | mit Kardion, das beim naechsten Schadenszauber heilt |
| Emergency Tactics | wandelt den Schild der naechsten Succor/Adloquium in Heilung | mit dieser GCD |

Mit dem kurzen Vorlauf laesen ihre Schwellen den Stand bei Ende der Ausfuehrungssperre, ihre Heilung
landet aber einen GCD spaeter: Bei steilem Verlauf fielen sie zu spaet. In der Zielwahl wirkt das Merkmal
nur, wo sie ueber das Heilziel waehlt: Krasis im Heilpfad (Override `Heal`) waehlt dann wie die Heil-GCD,
die es verstaerkt. Synastry waehlt mit eigenem `TargetType.Heal` wie die Einzelheilung, die sie
wiederholt, und liest dabei den Vorlauf (A305); nach `Big` gewaehlt, traefe sie das Heilziel nur ueber die
Zielueberschreibung, die eine Heil-GCD stehen laesst. Beim
kurzen Vorlauf bleiben die oGCDs, die sofort wirken: Benediction, Essential Dignity, Taurochole,
Druochole, Haima, Excogitation (liegt bereit und loest selbst aus), Aetherpact, Second Wind, Equilibrium,
Thrill of Battle; ebenso Raw Intuition/Bloodwhetting und Nascent Flash, deren Minderung und Barriere
sofort wirken und deren Heilung mit jedem Waffenskill folgt. Bloodbath („Converts a portion of physical
damage dealt into HP") heilt mit dem naechsten physischen Treffer; zaehlen Autoangriffe dazu
(Schluss; das consolegameswiki, „Bloodbath“, 02.10.2026, nennt nur physischen gegen magischen Schaden, Autoangriffe nicht), liegt der kurze Vorlauf naeher als ein voller GCD, sonst um hoechstens den GCD-Rest
daneben.

**Die Heilschwellen der Jobs lesen die Vorausschau** (A191): Regen, Essential Dignity, Synastry, Aspected Benefic,
Taurochole, Krasis, Soteria, Pneuma, Kardia, Benediction, Excogitation, Emergency Tactics, Aetherpact, Clemency,
Bloodwhetting, Thrill of Battle, Equilibrium, Nascent Flash, Second Wind, Bloodbath und die Untergrenze der Pull-Pflege;
ebenso die Heilungen der Inhaltsrotationen (A519): in Kreszentia Occult Potion, Occult Elixir, Occult Chakra, Occult
Resuscitation, Blessing und Phantom Judgment, im Monster-Hunter-Kampf Mega Potion. Abwehrschwellen (sterbender Tank,
Intervention, Cover, The Blackest Night) sind keine Heilschwellen und bleiben am Stand.
`check_heal_threshold_forecast.py` hält das in der CI fest, die Inhaltsrotationen eingeschlossen (A519).

**Die Flächenschwellen lesen die Vorausschau** (A182). Der Text von „Heal ahead of incoming damage" sagt:
„heal thresholds read the HP a member will have when a heal started now lands“. Die Flächenschwellen
(`HealthAreaAbility`, `HealthAreaSpell`) lesen eigene, vorausberechnete Gruppenwerte
(`DataCenter.ComputeForecastAreaStats`: Mittel und Streuung, bei mehr als vier Mitgliedern über die vier niedrigsten).
Die Gruppenwerte ohne Vorausschau (`PartyMembersAverHP` und Geschwister) bleiben unverändert, weil sie viele Leser
außerhalb der Heilkette haben, fremde Rotationen darunter. Mit ausgeschalteter Einstellung ist die Vorausschau 1 und die
Werte gleich diesen. Gezählt werden dieselben Mitglieder wie bei diesen Werten (gültig, mit Id, lebend; A210). Im Kampf:
Fällt die Gruppe schnell, kommt eine Flächenheilung per GCD etwa einen GCD früher. Die oGCD-Schwelle blickt nur bis zum
Ende der Ausführungssperre voraus (A213).

**Verworfen: ein zweiter Ausloeser samt eigener Rangstufe.** Er waere der naheliegende Weg gewesen
und ist der schlechtere: Zwei Mechanismen, die dieselbe Frage entscheiden, laufen auseinander, sobald
einer von beiden angefasst wird. Ausserdem haette er zwei Haelften gebraucht, die einzeln wirkungslos
sind — ein Ausloeser ohne Zielwahl heilt den Falschen, eine Zielwahl ohne Ausloeser greift erst,
wenn ohnehin geheilt wird.

**Selbstbegrenzend im teuren Fall.** Ohne Nettoabfall liefert `GetTTK` `NaN`, und der Anteil ist 1 — kein
Unterschied zum Stand ohne Vorausschau. Eine im Mittel stabile Gruppe verlaeuft aber als Saegezahn: Nach jedem
Hochpunkt faellt die Gesundheit bis zur naechsten Heilung, und nach 2,5 s Beobachtung erscheint in dieser Delle eine
Vorausschau. Im Regelkreismodell kostete das keine zusaetzliche Heilung; im offenen Vergleich stand nach einer kleinen
Delle hinter einem Hochpunkt 34 statt 10 s falscher Alarm im Raidwide-Verlauf (A356). Im Spiel kostet ein Fehlalarm
einen Schadens-GCD des Heilers; wie oft er faellt, ist unbelegt. Die Vorausschau waechst mit der Steilheit des Falls.

**Was im Kampf anders wird, durchgerechnet.** GCD 2,5 s, halb abgelaufen, Vorlaufzeit 3,75 s.

| Lage | ohne Vorausschau | mit Vorausschau |
|---|---|---|
| Tank 90 %, korrigierte Restzeit 6 s (Anteil 0,375 → 34 %) | Heilung faellt erst bei 45 % real, rund 3 s spaeter | Heilung faellt sofort — ein GCD Vorsprung |
| Tank 44 %, Restzeit 20 s (→ 36 %) · Schwarzmagier 48 %, Restzeit 4 s (→ 3 %) | Tank-Kurzschluss greift bei 44 ≤ 45, der Magier stirbt | Der Magier faellt mit 3 % in die kritische Rangstufe und wird davor abgefangen |
| Gruppe stabil bei 80 %, kein Nettoabfall | — | — (identisch) |
| Zwei Mitglieder, beide Restzeit unter der Vorlaufzeit (Anteil 0) | — | Beide auf 0 Punkten; es entscheidet die Rolle: Heiler vor Tank vor Schadensausteiler |

Die letzte Zeile wendet die Rangfolge des Auftraggebers an, die er **bei gleicher Gefaehrdung** haben will. Der Anteil 0
schneidet die Restzeit aber ab: Ein Schadensausteiler mit 0,3 s und ein Tank mit 3,7 s stehen beide auf 0 Punkten, und
die Rolle waehlt den Tank, obwohl der Schadensausteiler zuerst stirbt und der Tank Zeit fuer eine zweite Heilung haette
(*Offen, mit Preis*, TODO, „Heilzielwahl: Anteil 0 schneidet die Restzeit ab“: Konstruktion: unter der Vorlaufzeit
entscheidet zuerst die kürzere korrigierte Restzeit, erst bei gleicher die Rolle; wer vor der Landung jeder Heilung
fällt, scheidet aus; Preis: keiner im Kampf).

**Zwei benannte Ungenauigkeiten.**

- *Die Barriere wird mitskaliert.* `GetForecastEffectiveHp` multipliziert effektive Punkte
  einschliesslich Schild mit einem Anteil, der aus dem **Gesundheits**verlauf ohne Schild stammt.
  Solange der Schild traegt, faellt die Gesundheit nicht, der Anteil ist 1 und nichts geschieht; der
  Fall „Schild vorhanden **und** Gesundheit faellt" tritt nur auf, wenn eine frische Barriere auf
  einen noch fallenden Trend trifft. Dann unterschaetzt die Rechnung den Puffer, also in die sichere
  Richtung.
- *Kein Flatterschutz.* Greift die Heilung, steigt die Gesundheit, die Restzeit wird `NaN` und die Vorausschau faellt
  weg. Ein begonnener Cast wird davon nicht abgebrochen, und „heilen, bis es reicht" ist das gewollte Verhalten — eine
  Hysterese ist deshalb nicht gebaut, aber auch nicht gemessen. Abbrechen kann ihn nur
  „Stop single-target GCD heals once the target is above the threshold" (ab Werk aus), unter den Bedingungen in Konzept
  07, „Einen Heilzauber abbrechen, den andere überflüssig gemacht haben“. Diese Einstellung wirkt seit Upstream 7.5.7.5.
  Sie fragt nicht, ob noch irgendwer eine Heilung braucht: Das braeche eine Heilung fuer vorhergesagte Gefahr ab, sobald
  der Trend abflacht (A332).

**Standard an** (seit 29.09.2026, seine Regel: Voreinstellung ist der im Kampf sinnvollere Wert). Belegt ist die
Wirkung mit den hier verfuegbaren Mitteln nicht — statische Pruefung und Kompilierung sagen nichts darueber, ob
der Tank steht. Bei ausgeschalteter Einstellung liefern alle vier Getter die Werte ohne Vorausschau, die
Nullvariante ist also eingebaut.

**Eine Groesse, die angekommenen Schaden schon misst, gibt es — sie traegt den Anspruch aber nicht.**
`DataCenter.DPSTaken` misst den **tatsaechlich angekommenen** Schaden, also bereits nach allen Minderungen und
Mitigationen, ueber die letzten fuenf Sekunden (seit upstream 7.5.7.5; vorher fuenf Millisekunden und damit fast
immer nichts, A331). Sie misst aber die Gruppe als Ganzes — `DamageRec` traegt kein Ziel — und sagt deshalb nicht,
wem der Strom gilt; die Vorausschau braucht die Rate je Mitglied. Sie ist Upstream-Code, und ihr einziger Leser im
Baum ist die Diagnoseanzeige (gemessen 16.12.2026).

**Eine Barriere gehoert in den Zaehler, nicht in den Nenner.** The Blackest Night senkt die Rate
nicht, es absorbiert eine Menge: Der Strom laeuft unveraendert weiter, er trifft nur zuerst den
Schild. Als **Faktor** der Ratenrechnung waere sie deshalb falsch — sie drosselt nichts.

**Sie bewertet aber sehr wohl, ob der Tank ueberlebt und ob genug Zeit zum Heilen bleibt**, und das
ist der Punkt, an dem sie zaehlt. Die Groesse, um die es geht, ist die Zeit bis zum kritischen
Zustand: **Puffer geteilt durch Rate**. Die Barriere vergroessert den Puffer, sie verkleinert die
Rate nicht — also Zaehler, nicht Nenner. Genau daran haengt die Frage, die eine Grenzwertregel
eigentlich stellt: Nicht „ist der Zufluss hoch", sondern „reicht die Zeit, die er mir laesst, fuer die
Heilung, die ich brauche".

Dieselbe Trennung traegt bereits zwei bestehende Entscheidungen, und sie ist dieselbe in beide Richtungen: In der
**Heilschwelle** zaehlt die Barriere nicht, weil sie den Heilbedarf nicht senkt (Konzept 07,
„Abgrenzung zur Schildanrechnung“) — in der **Ueberlebensfrage** zaehlt sie, weil sie Schaden abfaengt. `GetEffectiveHp`
fuehrt sie deshalb, und die kritische Rangstufe der Heilzielwahl liest genau diese Groesse (Konzept 07).

**Zaehler und Nenner sind beide vorhanden.** Der Puffer einschliesslich Barriere wird gelesen
(`GetEffectiveHp`), die Rate je Mitglied steht (`RecordedHP`, `GetCorrectedTTK`, A91), und die Vorausschau
(„Der Verbraucher: vorausberechnete Gesundheit statt zweiter Mechanismus“) rechnet aus beiden. Die Barriere hebt den Puffer, aus dem die Ueberlebensbewertung ihre Antwort zieht.

**Die Restzeit der Barriere selbst waere die zweite Haelfte dieser Frage.** `StatusHelper.HasSurvivingShield` wurde
dafuer gebaut und hat keinen Leser (gemessen 16.12.2026; der Tankbuster-Plan liest die Schildrestzeit selbst); ihr bekannter Defekt — sie misst die **kuerzeste**
Schildrestzeit statt der laengsten — steht in `TODO.md`, „`HasSurvivingShield` misst die kürzeste Schildrestzeit“. Wer die Zeitrechnung baut, loest ihn mit,
denn eine Barriere, die vor der Heilung ausläuft, kauft keine Zeit.

**Der scheinbare Zielkonflikt mit der Barrierenregel ist aufgeloest, und zwar durch eine Rangregel
des Auftraggebers: Heilung vor Minderung.** Seine Vorgabe zu The Blackest Night bleibt unveraendert —
bei einem Gruppenpull wird waehrend der Barriere keine Minderung gewirkt, damit der Schild moeglichst
immer vollstaendig aufgezehrt wird. Der Traeger soll den Strom also **abbekommen** und ihn zugleich
**ueberleben**, und das geht allein ueber die Heilung: Jede Minderung nimmt genau den Strom weg, der
den Schild brechen soll, eine Heilung nimmt ihm nichts.

**Damit ist auch die Richtung der Grenzwertregel festgelegt.** Wird ein Grenzwert ueberschritten, ist
die erste Antwort die Heilung und nicht die Minderung; gemindert wird, wo die Heilung nicht reicht.
In beiden Dispatch-Pfaden steht die Heilung vor der Verteidigung (`HealAreaAbility`/`HealSingleAbility` vor
`DefenseAreaAbility`/`DefenseSingleAbility`, im GCD-Pfad ebenso): Sind beide Zustaende gesetzt, gewinnt im selben Platz
die Heilung. Dass gemindert wird, nur wo die Heilung nicht reicht, folgt daraus nicht: Im naechsten Platz faellt die
Minderung trotzdem, und eine Bedingung, die vor einer Minderung fragt, ob die Heilung den Fall aufhaelt, beschreiben die
Konzepte nicht. Gesichert ist die Vorgabe nur unter The Blackest Night (keine Minderung waehrend der Barriere,
Konzept 10). Wird gemindert, wo die Heilung gereicht haette, steht die Minderung danach nicht zur Streckung bereit
(Vorgabe 1) (*Offen, mit Preis*, TODO, „Heilung vor Minderung: Minderung ohne Bedingung, dass die Heilung nicht
reicht“: Konstruktion: eine Minderung gegen den laufenden Strom faellt erst, wenn die Vorausschau zeigt, dass die
Heilung den Fall nicht aufhaelt; angekuendigte Treffer und Tankbuster bleiben ausgenommen, weil dort vor dem Treffer
gemindert wird; Preis: kippt der Verlauf erst nach der Heilung, faellt die Minderung einen Platz spaeter).

### Die Aussetzbedingung ist ein Anteil, mit Schranke

**Sanctus wird aufgeschoben, solange mehr als die Hälfte der Gegner im Wirkbereich verlangsamt ist
und mindestens drei von ihnen den Slow tragen.** Beide Teile sind seine Angabe, und beide haben eine
eigene Aufgabe: Der **Anteil** sagt, dass der Strom als Ganzes gedrosselt ist und nicht ein
Nachzügler; die **Mindestzahl** verhindert, dass ein Rest von zwei Gegnern den Anteil rechnerisch
erfüllt. Aufgeschoben heißt aufgeschoben, nicht aufgegeben — sobald die Bedingung nicht mehr
zutrifft, fällt Sanctus wieder.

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

**Ein Anteil, keine Leistungssumme.** Die Restleistung aller Gegner im Radius gegen `AoeCount * 100`
beantwortet „lohnt sich für diesen Pull noch ein Flächenzauber", und die Antwort lautet fast immer ja: Ein
Gegner mehr als `AoeCount` trägt für sich 100, verlangsamt rund 83 (Angriffsrate durch 1,2), und hebt die Summe über die Schwelle, gleich wie
viele verlangsamt sind (fünf Gegner mit vier verlangsamten: 432 gegen 300). Als Auslöser griff sie im
Wall-to-Wall nie (C52, C59). Die Regel hat zu fragen: „wird der Strom bereits gebändigt" — ein Anteil.
Die Leistungsrechnung bleibt als **abschaltbarer Deckel** hinter der gemessenen Schranke
(`AnyPartyMemberFallingWithinHealWindow`), Standard aus. `HostileOutputPercent` und `SurveyHostileOutput`
messen unverändert, was sie immer gemessen haben; ihre Faktoren stammen aus den Wirktexten, die
Verlangsamung als einzige Nicht-Minderung über die Angriffsrate umgerechnet (C57).

*Warum sie nicht ganz entfällt:* Sie ist eine gespeicherte Nutzereinstellung. Sie zu entfernen
verwürfe einen Wert, den der Auftraggeber möglicherweise gesetzt hat, und die Rechnung selbst ist
richtig — falsch war nur, sie über die Gegnerseite entscheiden zu lassen, wo die eigene Seite die
Frage beantwortet.

**Die Betäubung bleibt aus der Bedingung heraus.** Sie wäre die stärkste Drosselung überhaupt — ein
betäubter Gegner trägt null —, aber ihre Frage ist eine zeitliche: Die Betäubung dauert länger als
der Recast, ein zweiter Sanctus überschriebe sie, statt sie zu verlängern. Eine Momentaufnahme kann
das nicht ausdrücken; sie sagt „betäubt, also nicht wirken", während die Streckung gerade **später
wieder** betäuben will. Beide Regeln stehen deshalb nebeneinander und nicht ineinander.

**Grenze der Zählung, benannt statt verschwiegen:** `SlowStatus` führt zwölf Ids einschließlich
Slow+, und die Erhebung unterscheidet sie nicht. Für eine Anteilsregel ist das ohne Belang — gezählt
wird, ob ein Gegner verlangsamt ist, nicht wie stark. Welche der Ids Abtausch setzt, nennen weder Wirktext
noch Aktionsdaten; gezählt wird deshalb die ganze Gruppe.

## Warum die Streckung richtig ist

### Die Größenordnung

Die Betäubungsressource ist je Gegner **begrenzt**, nicht laufend nachwachsend: Erste
Anwendung 4 s, zweite 2 s, dritte 1 s, danach Immunität. The Balance bestätigt die Halbierung und die Summe (White
Mage Basic Guide, 02.10.2026: „halving its duration with each application until they become temporarily immune to
stun … the cumulative 7s of stun helps mitigate a significant amount of tank damage in trash pulls"); wie lange
die Immunität hält, nennt es nicht (45 s steht ohne Quelle). Die Regeln brauchen die Zahl nicht: `StunWatch` liest
Anwendungen und Immunität aus dem Kampf (A272). Zu verteilen sind damit je Gegner **7 Sekunden
Betäubung** bis zur Immunität, in einem Pull, der kürzer ist als ihre unbekannte Dauer, genau einmal, und die Frage lautet nicht, wie viele Zyklen man unterbringt, sondern
wie man diese sieben Sekunden legt.

**Posten 1 — Ausnutzung der Dauern.** Bei einem GCD von rund 2,5 s deckt
ununterbrochenes Nachcasten 0–4,5 s und 5,0–6,0 s ab, zusammen etwa **5,5 s**: Die
zweite Anwendung fällt, während die erste noch läuft, und ihre kürzere Dauer verfällt
teilweise. Wird jeweils erst nach Ablauf nachgecastet, stehen die vollen **7 s** zur
Verfügung.

**Posten 2 — Entzerrung gegen fremde Mitigation.** Reprisal senkt den Gegnerschaden
um 10 % für 15 s (unterhalb von Stufe 98 für 10 s), wert 1,5 betäubungsgleiche Sekunden je Gegner (unter Stufe 98:
1,0). Liegt die Betäubung darin, ist für ihre Dauer der Reprisal-Anteil verloren: bei 5,5 s Betäubung 0,55, bei 7 s
0,7.

| Stufe 100 | überlappend | entzerrt |
|---|---|---|
| Betäubungsdauer genutzt | 5,5 s | 7,0 s |
| Reprisal-Anteil erhalten | 0,95 | 1,5 |
| **Summe je Gegner** | **6,45** | **8,5** |

Unter Stufe 98: 5,5 + 0,45 = 5,95 gegen 7,0 + 1,0 = 8,0.

Posten 1 (1,5 s) ist damit mehr als doppelt so schwer wie Posten 2 (0,55 auf Stufe 100): Die Streckung trägt den
Nutzen, die Abstimmung mit fremder Mitigation ist ein Zusatz. Modell, keine Messung —
Annahmen: gleichmäßiger Schaden, stehender Kampf, alle Werkzeuge verfügbar,
Nachcasten im GCD-Takt.

### Die Gegnerzahl gibt den Ausschlag nicht

Naheliegend ist, der Einschub lohne mit steigender Gegnerzahl zunehmend. Das trifft
für den absoluten Betrag zu, für die Entscheidung nicht: **Der Preis skaliert mit
derselben Zahl.** Der Betäubungsgewinn wächst linear mit der Gegnerzahl n. Der Preis ist der Unterschied zwischen
Sanctus und dem eingeschobenen Zauber, n × 150 − 350 Potenz mit Glare III (Blatt `Action` #25860 und #25859); er wächst
ebenfalls mit n, ist bei wenigen Zielen aber klein (drei Ziele: 100). Ein fälliger DoT wird nur vorgezogen, sein GCD
fiele ohnehin. Das Verhältnis von Gewinn zu Preis sinkt mit n gegen einen festen Wert und kippt nirgends; die
Entscheidung hängt deshalb nicht an der Gegnerzahl. Nicht mitskaliert nur der DoT-Anteil: Ein
Einzelziel-DoT bringt unabhängig von der Gegnerzahl denselben Betrag, während sein
Preis mit ihr steigt.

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

Daraus folgt eine Umkehrung der Beweislast. Die gestreckte Betäubung liefert mehr
Deckung als das Nachcasten im GCD-Takt — 7 s gegen 5,5 s — und ist damit in einer
Rangordnung mit Schadensvermeidung an erster Stelle die richtige Wahl, sobald sie anwendbar ist und das Rudel länger
als rund 8 s nach Beginn des ersten Sanctus lebt. Bis dahin deckt die ungestreckte Folge bis zu 0,5 s mehr (Intervalle
aus „Ein einziger Einschub genügt“: bis 6,0 s 4,5 gegen 4,0 s, bis 7,5 s 5,5 gegen 5,0 s, ab 8,0 s gleich, danach
liegt die gestreckte vorn). Nicht die Streckung braucht eine Rechtfertigung, sondern
ihr Unterlassen.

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

- **Der Einschub im mittleren Gegnerzahlbereich** kostet je Betäubungskette den Unterschied zwischen Sanctus und dem
  eingeschobenen Zauber („Die Gegnerzahl gibt den Ausschlag nicht“). Die Streckung ist Schutz, und
  Sicherheit geht vor Schaden (seine Vorgabe und Spielweise); eine Bindung an eine Gegnerzahl gibt es deshalb nicht
  (A231).
- **Die Übertragung auf weitere Aktionen** hat die Erhebung (`scan16.py`) auf Abtausch eingegrenzt; gebaut (A194).
- **Nicht belegt ist, dass der Nutzen im Spiel eintritt.** Die Rechnung ist ein Modell.
- **Tragende Annahme, sein Hinweis, am Spiel unbelegt:** Eine neue Betäubung ersetzt die laufende ab ihrer Landung mit
  ihrer kürzeren Dauer (Vorgabe 4, „Der Einschub nach dem Sanctus“). Behielte der Server die längere oder addierte er die
  Dauern, brächte die Streckung keine Deckung und kostete den eingeschobenen Sanctus je Kette. Messweg: die Restzeit der
  Betäubung eines Gegners nach einer zweiten Anwendung während der ersten, in der Statusliste beobachtet.

## Die Lücke

**Aktionen mit doppelter Wirkung sind nur nach einer ihrer Wirkungen eingeordnet.**
Sanctus steht im Schadenszweig; dass es betäubt, ist im Entscheidungsmodell nicht
vorhanden. Assize steht im Angriffs-oGCD (`WHM_Reborn.AttackAbility`); dass es heilt,
ebenfalls nicht. Umgekehrt kennt `GetCurrentMitigationPercent` die Wirkung von
Reprisal, aber weder Betäubung noch Verlangsamung, obwohl beide wie
Schadensreduktion wirken. Gelesen werden sie dort, wo sie eine Entscheidung ändern – in den Sanctus-Regeln des
Weißmagiers (`SurveyHostileStatus`, `StunWatch`), in der Barrierenregel des Dunkelritters und für Abtausch im Pull –,
in der Minderungsbilanz selbst nicht.

Die Erhebung dazu ist geführt und liegt als `scan16.py` im Repository: Sie nimmt
jede PvE-Aktion, deren Wirktext eine Kontroll- oder Minderungswirkung auf Gegner
nennt, und fragt, ob der Baum den zugehörigen Status irgendwo liest. Im
Tank- und Heilerprofil fand sie **eine** Aktion, deren zweite Wirkung der
Baum nicht las: **Abtausch (Arm’s Length)**, eingeordnet als Rückstoßschutz
(`CustomRotation_Ability.AntiKnockbackAbility`). Sie legt zugleich
Verlangsamung +20 % auf jeden physischen Angreifer für 15 Sekunden. Der Wirktext
der Verlangsamung nennt ausdrücklich die Verzögerung der **Automatikangriffe**,
aus denen Trash-Gegner den Großteil ihres Schadens liefern — die Wirkung liegt
damit in derselben Größenordnung wie Rampart. Gelesen wird sie für den Abtausch im Pull (A194,
A236). Die übrigen Treffer der Erhebung
sind Aktionen aus Bozja (Lost Paralyze III) und Eureka (die Logos-Aktionen Paralyze L
und Paralyze L III, Blatt `EurekaMagiaAction`, xivapi 06.11.2026) – Inhalte, die er
nicht genannt hat; sie sind erfasst statt bearbeitet (CLAUDE.md, „Nutzungsprofil").

Zweite, unabhängig belegte Fundstelle: Im Schadenszweig steht der Sanctus-Block
**vor** dem DoT-Block. Ohne Einschub griffe Sanctus, sobald `AoeCount = 3` erfüllt ist,
und der DoT würde nie gesetzt — bei einem Boss mit zwei Adds liefe nie Dia. Dass das nicht
gewollt ist, zeigt der DoT selbst: `ModifyDiaPvE` (`WhiteMageRotation.cs`)
setzt `TargetStatusProvide` gegen Nachlegen und `IsRestrictedDOT` gegen ungeeignete
Ziele, seit Upstream 3c6ce9ee2 dazu die Potenzen für den DoT-Planer — alle Vorkehrungen
liefen bei AoE ins Leere, weil der Zweig nicht erreicht würde. Der GCD nach einem Sanctus fällt deshalb auf den
fälligen DoT (A231, „Der Einschub nach dem Sanctus“). Das löst den Fall nur einmal je Betäubungskette: Nach der Kette
ist das Rudel immun, ein Boss meist von Beginn an, und Sanctus fällt jeden GCD; Dia läuft auf dem Boss nach 30 s aus und
wird nicht erneuert. Je 30 s fehlen dann 935 Potenz Dia (85 plus zehn Ticks zu 85, Blatt `Action` #16532) gegen einen
Sanctus mehr (450 bei drei Zielen); The Balance verlangt Dia auf dem Boss, solange er länger als 15 s lebt (White Mage
Basic Guide, 17.12.2026) (*Offen, mit Preis*, TODO, „Weißmagier: Dia in der Fläche nach der Betäubungskette“:
Konstruktion: der fällige DoT geht vor Sanctus, solange im Wirkradius keine Betäubung mehr landen kann; Preis: ab
sieben Zielen bringt der Sanctus mehr als der DoT, 7 × 150 = 1050 gegen 935).

## Der Einschub nach dem Sanctus

**Seine Vorgabe für den Einschub, ohne Ermessensspielraum:** Die Betäubung durch Sanctus hält vier
Sekunden, seine Erholzeit beträgt zweieinhalb; ein sofort folgender zweiter Sanctus fiele mitten in
die laufende Betäubung und überschriebe sie. Ein anderer Zauber dazwischen legt die zweite Betäubung
ans Ende der ersten. Darüber steht seine Bedingung für jede Aussetzregel: ausgesetzt wird nur,
solange die Gegner überhaupt noch betäubt werden können (A90).

> Unmittelbar nach einem Sanctus geht der nächste GCD an einen anderen Zauber, wenn die Betäubung
> dieses Sanctus noch liefe, sobald ein jetzt begonnener zweiter Sanctus landet.

Der eingeschobene GCD fällt an den DoT, wo einer fällig ist, sonst an Glare. Weitere Bedingungen
trägt die Regel nicht: keine Gegnerzahl außer der Flächenprüfung von Sanctus selbst, keine
Abwägung gegen den Schaden, keine Ausnahme für einen nachrückenden Gegner.

Die beiden anderen Aussetzregeln — Aussetzen bei fremder Drosselung (Verlangsamung) und bei der
Barriere des Dunkelritters — stehen unter „Die Vorgaben des Auftraggebers" und in Konzept 10.

### Ein einziger Einschub genügt

Sanctus hat eine Wirkzeit, und die Betäubung beginnt, wo der Zauber landet. Sanctus und Sanctga wirken
1,5 s bei 2,5 s Erholzeit (Blatt `Action`, #139 und #25860, `Cast100ms` 15, `Recast100ms` 25; xivapi,
16.11.2026). Mit Betäubungsdauern von 4 / 2 / 1 s:

| Verlauf | Betäubungsdeckung | Eingeschobene GCDs |
|---|---|---|
| ohne Einschub | **5,5 s** (1,5–6,0 · 6,5–7,5) | 0 |
| Einschub, solange die Betäubung den nächsten Sanctus überdauert | **7,0 s** (1,5–5,5 · 6,5–8,5 · 9,0–10,0) | 1 |
| Einschub, solange irgendeine Betäubung läuft | **7,0 s** (1,5–5,5 · 9,0–11,0 · 14,0–15,0) | 3 |

Nach der zweiten Anwendung (2 s) landet der nächste Sanctus ohnehin erst nach deren Ende; ein
Einschub dort kostet einen GCD und bringt nichts. Unter Presence of Mind (GCD 2,0 s, Wirkzeit 1,2 s)
liefert die Regel lückenlose Deckung von 1,2 bis 8,2 s, ebenfalls mit einem Einschub. Die Zahlen stammen
aus `.github/scripts/audit/stun_coverage.py` (Aufruf mit GCD und Wirkzeit), das die Regel GCD für
GCD simuliert und einen Selbsttest trägt.

### Warum die Bedingung so lautet, wie sie lautet

**Nach dem Sanctus, nicht nach irgendeiner Betäubung.** Seine Vorgabe spricht von zwei Sanctus und
einem Zauber dazwischen; die Regel fragt deshalb `IsLastGCD` nach Sanctus. Nach dem eingeschobenen
Zauber geht der nächste Sanctus hinaus, gleich was läuft. Eine Betäubung durch den Tank (Low Blow
auf einem Gegner) startet den Einschub damit nicht. Verlängern kann sie ihn: Direkt nach einem Sanctus misst die Regel
die längste Betäubung im Wirkradius, gleich von wem; überdauert eine fremde die Landung, hält Sanctus einen GCD, obwohl
die eigene Betäubung des Rudels vorher endet, und das Rudel steht bis zu einen GCD länger unbetäubt (*Offen, mit
Preis*, TODO, „Einschub nach dem Sanctus: fremde Betäubung verlängert ihn“: Konstruktion: gemessen wird die längste
Betäubung, die das zuletzt gelandete Sanctus gelegt hat; Preis: der nächste Sanctus fiele in die fremde Betäubung des
einen Gegners und überschriebe sie, falls eine Betäubung jede andere überschreibt – unbelegt).

**Gegen die Landung, nicht gegen null.** Die Restzeit der Betäubung wird mit der Zeit verglichen,
bis ein jetzt begonnener Sanctus landet: Rest des GCD plus Wirkzeit (`GetCastTime`, angepasst, also
mit Presence of Mind). Gemessen wird die längste laufende Betäubung im Wirkradius — überschrieben
würde jede, die die Landung überdauert.

**Die Betäubung, die noch nicht in der Statusliste steht.** Zwischen der Landung eines Sanctus und
dem nächsten freien GCD liegt nur eine Sekunde (Erholzeit 2,5 s weniger Wirkzeit 1,5 s), unter Presence of
Mind 0,8 s; kommt die Statusliste der Gegner verzögert, steht seine Betäubung dann womöglich noch nicht darin. Die Effektmeldung des Sanctus sagt aber schon,
wen er betäubt hat: `StunWatch` zählt je Gegner die Anwendungen und rechnet die gerade gelandete mit
der Dauer aus dem Wirktext (`DefensiveValues.DurationOf`, Sanctus 4 s), halbiert je vorheriger
Anwendung (The Balance: „halving its duration with each application"). Sobald die Betäubung in der
Statusliste steht, gilt deren Restzeit, und ihre volle Länge korrigiert die Zählung.

**Seine Bedingung über allem.** Läuft im Radius keine Betäubung und hat der eben gelandete Sanctus
niemanden betäubt, gibt es nichts zu strecken; Sanctus geht hinaus (A272). Grund: Gälte ein Gegner ohne
Betäubung und ohne Resistenzstatus als frisch und bekäme eine volle Anwendung zugerechnet, hielte die Regel
auch Rudel fest, die nicht mehr betäubt werden können, weil das Spiel die Abnahme nicht als Status zeigt –
in seinem Protokoll vom 04.–10.10.2026 waren das 134 von 180 Wahlen nach einem Sanctus.

**Über den Wirkradius, nicht über die Jobreichweite.** Gemessen wird im Wirkradius der Aktion
(`HolyIiiPvE.Info.EffectRange`), nicht in `DataCenter.JobRange` — für einen Heiler sind das 25 Yalms
Angriffsreichweite. Über die Jobreichweite gemessen hätten ferne, nie betäubte Gegner als frisch
gegolten.

**Über eine Statusgruppe, nicht über eine einzelne Id.** Die Spieldaten führen `Stun` und rund ein
Dutzend Varianten mit Zahlensuffix; welche davon Sanctus anlegt, ist offline nicht bestimmbar.
`StatusHelper.StunStatus` fasst sie nach dem im Projekt etablierten Muster zusammen.

**Ausgeschlossen, weil sie seine Vorgabe einschränken** (A231):
- *Ersatzgarantie* — Sanctus nur ausgesetzt, wenn ein DoT den GCD übernimmt (A19: „Glare wäre ein
  reiner Verlust"). Seine Vorgabe sagt „ein anderer Zauber"; Glare ist einer.
- *Ausnahme für einen unbetäubten, noch betäubbaren Gegner im Radius* — die Annahme, dass ein
  Neuzugang die volle Dauer sofort bekommen soll. Sie höbe die Streckung im gestaffelten Pull fast
  immer auf.
- *Mindestzahl `StretchHolyMinHostiles`* für die Streckung — Sanctus prüft seine Zielzahl selbst.
  Die Einstellung gilt weiter für das Aussetzen bei der Barriere des Dunkelritters.
- *H2 aus A19*, die Ablehnung von `Restzeit > ein GCD`, rechnete ohne Wirkzeit. Mit den Werten des Blatts
  liefert sie im Modell dieselbe Deckung (7,0 s, ein Einschub); gefragt wird trotzdem gegen die Landung, weil
  das die Frage seiner Vorgabe ist und unter jeder Wirkzeit stimmt.

Anlass war seine Beobachtung vom 29.09.2026: Das zweite Sanctus fiel sofort, statt die Betäubung auslaufen
zu lassen.
`DefenseTrace.log` nennt je Entscheidung nach einem Sanctus den Grund mit Restzeit und Landezeit.

## Vorhandene Bausteine

Der Entwurf erfindet wenig; das meiste lag im Baum und war nur nicht verbunden.

| Baustein | Fundstelle | Zustand |
|---|---|---|
| Mitigationsmessung: Gegner-Debuffs und Party-Buffs, verrechnet zu einem Schadensfaktor | `CustomRotation.GetCurrentMitigationPercent` | Gelesen nur zur Anzeige (`MainWindow_Debug`, gemessen 16.12.2026) |
| Betäubung und Verlangsamung als Statuseffekte | `StatusHelper.StunStatus`, `.SlowStatus`, `StatusID.ArmsLength` | In Betrieb. „Stun Resistance" (39, 1349) ist die Dauerimmunität bestimmter Gegner, nicht die Abnahme nach jeder Anwendung; die zeigt das Spiel nicht als Status, `StunWatch` liest sie aus dem Ereignisstrom (A272). Ob es eine Abnahme der Verlangsamung gibt und ob sie sichtbar ist, ist unbelegt |
| Statusabfragen mit Restzeit und Stapelzahl | `StatusHelper.HasStatus`, `.StatusTime`, `.StatusStack` | In Betrieb |
| Vorhersagefenster aus der BossModReborn-Timeline | `Configs.BMRRaidwideMitWindow` und Geschwister, ausgewertet in `StateUpdater` | In Betrieb |
| Zentralisierte Nachzieh-Regel für Gegner-Debuffs | `CustomRotation.ShouldSustainMitigationDebuff` | In Betrieb, aufgerufen aus den Standardrotationen der Tanks und Nahkämpfer, aus `NinjaRotation` und zentral für Addle (`CustomRotation_OtherInfo.HitResponse.cs`; gemessen 16.12.2026) — Beleg, dass eine gemeinsame Regel über viele Jobs trägt |
| Gegnerzahl-Schwelle als etabliertes Muster | `Configs.MitigationSustainHostileCount` gegen `NumberOfHostilesInRange` | In Betrieb |
| Trennung von Mitigation und Schaden im Dispatch | `CustomRotation_GCD.cs`, Reihenfolge in Konzept 03 („Die Slot-Kette“): Heilung, dann Abwehr, `GeneralGCD` zuletzt | In Betrieb |

## Ausgeschlossen

**Nullvariante.** Ausgeschlossen: Die bezifferte Überlappung bliebe, der DoT bliebe
bei AoE unerreichbar, `GetCurrentMitigationPercent` bliebe Anzeige.

**Je Rotation einzeln umsetzen.** Ausgeschlossen: Verstößt gegen die
Defektklassen-Regel; dasselbe Muster altert je Datei getrennt.

**Zentrale Auslösung — ein gemeinsamer Trigger, der Mitigation anfordert.**
Ausgeschlossen am belegten Rückbau in diesem Fork: `HasHostileCountAoeMitigation`
setzte `AutoStatus.DefenseArea` und öffnete damit die gesamte Defensivkette statt der
einen gemeinten Zeile. Ausschlaggebend ist das Ausfallverhalten — eine Bremse, die
nicht greift, führt zum heutigen Verhalten zurück; ein Öffner, der fälschlich feuert,
löst die ganze Kette aus.

**Den DoT-Block vor den Sanctus-Block ziehen.** Ausgeschlossen, weil dann der
**erste** Stun einen GCD später fiele — eine Verzögerung der Schadensvermeidung
zugunsten von Schaden, also die Umkehrung des Vorrangs, der dieses Konzept trägt.
Zusätzlich wäre die Verschiebung der teuerste Teil im Upstream-Merge. Der
Sanctus-Block bleibt, wo er ist, und bekommt eine Aussetzbedingung; der vorhandene
DoT-Block darunter fängt den freigewordenen GCD auf. Ausgeschlossen ist nur das unbedingte Vorziehen; ein DoT vor
Sanctus, solange keine Betäubung mehr landen kann, verzögert keine (TODO, „Weißmagier: Dia in der Fläche nach der
Betäubungskette“). Damit begrenzt sich der
Merge-Aufwand auf eine Zeile.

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

**Eine Wirksamkeitsmessung im Spiel ist verworfen, nach seiner Vorgabe** („entscheidung immer im spiel, nicht retroperspektive auswertung“): Kennzahlen je
Pull (erlittener Schadensanteil, genutzte Betäubungsdauer, Überlappungsanteil, DoT-Laufzeit) und eine
Versuchsanordnung mit der Option abwechselnd an und aus. Beides wartete auf seine Ablesung und machte ihn zum Teil
des Regelkreises. Was die Regeln dieses Konzepts zur Laufzeit selbst prüft: die Vorausschau gegen ihren eigenen
Fehler (`ScoreTtkForecast`), die proaktive Zurückhaltung gegen ihre Trefferbilanz („Die Regel bewertet sich selbst, statt eine Ablesung zu verlangen“); `DefenseTrace.log` nennt
je Entscheidung nach einem Sanctus den Grund, für den Fall, dass ein Defekt nur zur Laufzeit zu finden ist.

### Statische Prüfung

| Ebene | Möglich |
|---|---|
| Statisch | `stun_coverage.py` simuliert die Regel GCD für GCD und trägt seinen Selbsttest; für die Übertragung findet `scan16.py` Aktionen, deren Kontroll- oder Minderungswirkung auf Gegner der Baum nicht liest |
| Kompilierung | CI |

Jeder Schritt steht hinter einer eigenen Option; voreingestellt ist der im Kampf sinnvollere Wert (seine Regel,
29.09.2026).

## Betroffene

**Endnutzer.** Beim Weißmagier fällt Sanctus seltener hintereinander: Die Betäubung deckt
nach dem Modell 7 statt 5,5 Sekunden je Pull, und während einer fremden Verlangsamung hält er den
Flächenzauber zurück; die frei werdenden GCDs gehen an DoTs oder Glare. Spürbar im großen
Flächenpull; im Einzelzielkampf fällt Sanctus nicht (eigene Zielzahl der Aktion).

**Autoren abgeleiteter Rotationen.** Die Messung ergänzt die öffentliche Oberfläche
von `RotationSolver.Engine`, `RotationSolver.Configuration` und den Basisklassen unter `RotationSolver.Rotations` additiv; keine Signatur bricht. Wer die neuen Prüfungen
nicht aufruft, merkt nichts.

**Upstream-Pflege.** In Upstreams Dateien stehen nur die Optionen und die Aussetzbedingung vor dem
Sanctus-Block (`WHM_Reborn.cs`); die Regeln selbst liegen in Teildateien des Forks (`WHM_Reborn.HitResponse.cs`,
`WhiteMageRotation.HitResponse.cs`, `CustomRotation_OtherInfo.Universal.cs`) und in `StunWatch` (gemessen 16.12.2026).
Kein Block wandert.

## Offene Punkte

Sie stehen in `TODO.md` und sind dort unter der Überschrift des Eintrags mit **Konzept:** auf dieses
Dokument gekennzeichnet — an **einer** Stelle statt in zweien, damit keine Kopie altert.
`.github/scripts/audit/check_concept_links.py` listet sie je Konzept und nennt zugleich, wie viele
Einträge überhaupt keinem Konzept zugeordnet sind.
