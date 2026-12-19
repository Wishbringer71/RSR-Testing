# 15 · Vergleich mit WrathCombo: Ideen für RSR

**Leitfrage:** Welche Ideen aus WrathCombo verbessern RSR, und welche nicht?

## Antwort

**Übernommen:** vier Ideen, gebaut und an ihrer Ebene beschrieben – die Pflege auf dem Tank im Pull (V1; Konzept 02,
„Pflege auf dem Tank im Pull“), die breitere Erkennung der Tankbuster-Marker mit Negativliste (V2; Konzept 09,
„Tankbuster-Marker: Erkennung und Negativliste“), der neue Tanzpartner nach Tod und Schwäche (V5; Konzept 01, DNC,
„Tanzpartner neu wählen“) und Hypercharge des Maschinisten gegen Trash (Konzept 01, MCH,
„Hypercharge über Heat gegen Trash ohne Wildfire-Ausrichtung“). **Geprüft, nicht übernommen:** die Begegnungsdaten (V3),
Meditate erst nach Stillstand (V4) und die Punkte unter „Nicht übernommen, mit Grund“. **Offen:** Kerachole über Sacred
Soil (V6), als Teil der offenen Streckung der Heiler. Wo WrathCombo eine Lage anders löst als eine Entscheidung von RSR,
bleibt RSR bei ihr, mit Grund (unter „Abgleich mit Entscheidungen aus den Konzepten 01 und 09“).

**Auftrag (seine Vorgabe, 27.09.2026):** „sind darin ideen zu rotationen und unseren bisherigen patches
vorhanden, die den eigenen plugin verbessern könnten? im loop nach erledigter arbeit prüfen".

**Quelle und ihr Status:** `PunishXIV/WrathCombo`, BSD-3-Lizenz, nur gelesen, ausgewertet bis 1e64c866c
(03.11.2026; A169, A296, A608). Ein anderes Rotations-Plugin, keine Spielquelle: Es zeigt, wie ein zweites Werkzeug
entscheidet. Spielmechanik ist am offiziellen Job-Guide belegt, wo sie trägt. Code wird nicht übernommen.

**Seine Frage zu den Änderungen von WrathCombo** (16.10.2026, A296): „bringen die änderungen inhaltlich
sinn für rsr und bringt eine adaptierung was?" Ergebnis über die Commits bis 1e64c866c (A296, A608):
- *Gewinn, indirekt:* WrathCombo zieht ECommons nach. ECommons ab 3.2.1.26 (Commit 26d30b9, 15.10.2026) liest die
  Aktionsart im Effektkopf als ein Byte und behebt damit einen Defekt, den RSR nur für sich umgangen hatte (Konzept 13,
  „Was gemessen wird, und was nicht“); RSR bindet eine Fassung ab 3.2.1.26 ein. Im Kampf: Ein eigener Trank oder ein
  anderer Gegenstand mit Ziel zählt nicht als Aktion derselben Nummer – weder als zuletzt gewirkte Aktion noch im
  Tankbuster-Plan noch mit seiner Heilmenge.
- *Nichts zu übernehmen* (A608): Ninja-Mudras innen umgebaut, eine Konfliktwarnung gegen BossMods Autorotation per
  Reflexion.
- *Schon vorhanden:* Ninjutsu unter Kassatsu nach synchronisierter Stufe (WrathCombo behebt, dass Goka Mekkyaku und
  Hyosho Ranryu unter Stufe 76 gewählt wurden; `NIN_Reborn` fragt `EnoughLevel` und fällt auf Katon, Raiton, Huton
  zurück). Divine Caress vor Ablauf von Divine Grace: WrathCombo wirkt es, sobald es bereit ist, ohne
  Gesundheitsprüfung; `WHM_Reborn` wirkt es auf einen angekündigten Treffer hin und spätestens zwei GCDs vor Ablauf. Das
  bleibt, weil die Barriere so den Schaden trifft.
- *PvP:* WrathCombo ist Quelle für Konzept 25 („PvP: Quellen“); eine Regel daraus ist nicht übernommen, ein Abgleich
  seiner PvP-Regeln je Job ist nicht dokumentiert (TODO, „WrathCombo: PvP-Regeln je Job nicht abgeglichen“).
- *Ohne Gegenstück, das davon gewinnen würde:* feste Opener (Samurai FRU, eine 7-s-Variante des Tänzers
  „only for coordinated use", der Trank im Opener); WrathCombos Hotbar-Ersetzung (Rückgabe der Basis-Id statt
  `OriginalHook`, Bereitschaftsprüfung beim Abfangen, Zielumlenkung der Gelehrten-DoTs); Bedienung (DTR-Klick,
  Chatausgabe, entfernte Zieleinstellung des Maschinisten); eine Mehrdeutigkeit mit ECommons' `HasStatus`, die RSR mit
  eigener Signatur nicht trifft.

**Übernommen, weil RSR dort auf etwas wartete, das nicht kommt (A169):** Hypercharge des Maschinisten über Heat gegen
einen Nicht-Boss, wenn „Only use Wildfire on Boss targets“ Wildfire dort zurückhält; WrathCombo macht es ebenso
(`ShouldUseHyperchargeST`). Regel und Grund: Konzept 01, MCH,
„Hypercharge über Heat gegen Trash ohne Wildfire-Ausrichtung“.

**Schon vorhanden in RSR:**
- Tankbuster- und Sammeltreffer-Erkennung über Zielmarkierungen (VFX): RSR hatte sie, laut Kommentar nach WrathCombo
  gebaut; aus den Unterschieden der Pfadlisten wurde V2.
- Wiederbelebungsreihenfolge und Heiler-Vorrang (Konzept 11, „Zielauswahl und `RaiseType`“), Oath-Überlauf des Paladins
  (`WhenToSheltron`), Überlauf-Schutz von Lilien, Polyglot, Beast Gauge, Munition.
- Samurai Meditate in der Pause (Konzept 01, SAM, „Meditate in der Pause“): WrathCombo verlangt zusätzlich einige
  Sekunden Stillstand.

**Abgleich mit Entscheidungen aus den Konzepten 01 und 09** (WrathCombo, Stand 10.10.2026): Bei Addersgall deckt sich
WrathCombo mit RSR; bei Shake It Off, Passage of Arms und Improvisation löst es die Lage anders, und RSR bleibt bei
seiner Entscheidung, mit dem Grund je Punkt.
- *Addersgall (Weiser):* „Addersgall Protect" wirkt Druochole auf das Mitglied mit der niedrigsten Gesundheit (sonst auf
  sich), sobald die Stapel eine Schwelle erreichen (ab Werk 3). RSR wirkt Druochole vor der vierten Ladung (A203;
  Konzept 01, SGE, „Druochole vor der vierten Ladung Addersgall“).
- *Shake It Off (Krieger):* im Selbstheilungspfad nur, wenn weder Thrill of Battle noch Damnation, Vengeance oder
  Bloodwhetting liegt (`safeToShakeItOff`); im Pfad für angekündigten Gruppenschaden ohne diese Prüfung. Bestätigt die
  Aufhebung auch von Vengeance auf niedriger Stufe. RSR hält ihn im Heilpfad zurück, solange Damnation, Vengeance oder
  Bloodwhetting liegt oder ein angekündigter Raidwide nach dem Ende seiner Barriere und vor seiner Rückkehr kommt
  (A245); in jedem Pfad, solange der Plan eines gemessenen Tankbusters eine der Minderungen braucht, die er aufhöbe, Raw
  Intuition und Thrill of Battle eingeschlossen, außer der angekündigte Raidwide kostet die Gruppe mehr als diesen Tank
  (Konzept 09, „Andere Pfade, die dem Plan ein Glied nehmen“). Ein liegendes Thrill of Battle hält ihn anders als bei
  WrathCombo sonst nicht auf, weil die Barriere an der erhöhten Maximalgesundheit bemessen wird und The Balance (Basic
  Guide, 01.10.2026) die Aufhebung als Gewinn wertet (Konzept 09, „Krieger: die übrige Abwehr").
- *Passage of Arms (Paladin):* Die Option „Block Combos for Passage of Arms" (`PLD_BlockForWings`) hält alle Kombos,
  solange der Kanal liegt, ohne Frage nach dem Treffer; beenden muss der Spieler. RSR hält bis zum Treffer, ab Werk an
  (A164, A250; Konzept 01, PLD, „Passage of Arms hält bis zum angekündigten Treffer“). Grund: Eine Sperre ohne Frage
  nach dem Treffer, wie WrathCombos, ist dort ausgeschlossen: Beendet der Spieler den Kanal nicht, steht der GCD bis zu
  18 s still.
- *Improvisation (Tänzer):* als Füller außerhalb von Technical Finish, wenn mehr als zwei Verbündete in 8 Yalm stehen;
  Improvised Finish nutzt WrathCombo nirgends. Es behandelt Improvisation also als kurzes Regen. RSR schließt den Tanz
  sofort ab (Konzept 01, DNC, „Improvisation schließt sofort ab“). Grund: Die Barriere geht sofort an die Gruppe;
  verloren ist höchstens der Rest eines GCDs Regen.

## Vorschläge und ihr Stand

| # | Idee (WrathCombo) | Was sich im Kampf ändert | Woran die Wahrscheinlichkeit gemessen wird | Einordnung |
|---|---|---|---|---|
| V1 | Vorbeugendes Regen oder Schild auf den Tank **ohne Countdown**, sobald er außerhalb des Kampfs nahe an Gegner kommt (WrathCombo: `PreEmptiveHot`, `PreEmptiveShield`; Weißmagier Regen, Astrologe Aspected Benefic, Weiser Eukrasian Diagnosis, Gelehrter Adloquium) | Dungeon-Pulls: Der Tank hat Regen oder Schild, bevor der erste Treffer fällt; ohne die Regel geschähe das nur im Countdown | genug Gegner in 20 y um den Tank, vor und während des Pulls (dieselbe Zählvorgabe wie beim Weißmagier-Regen) — der Pull ist nah oder läuft | **Gebaut (A184)** auf Stufe „Heiler", je Heiler eine Option; Weiser ab Werk an (A251); Konzept 02, „Pflege auf dem Tank im Pull“ |
| V2 | Zielmarkierungen: allgemeiner Präfix `vfx/lockon/eff/tank` statt einzelner Tank-Marker, dazu die bei RSR fehlenden Einträge (`sharelaser2tank`, `share_1`, zwei Dungeon-Sammelmarker) | Mehr Tankbuster und Sammeltreffer werden erkannt, bevor sie fallen; Einzel- und Flächenabwehr öffnen öfter rechtzeitig | Marker über dem Ziel — der Treffer ist angekündigt | **Gebaut (A189)** mit der Negativliste aus seiner Vorgabe; Konzept 09, „Tankbuster-Marker: Erkennung und Negativliste“ |
| V3 | Kuratierte Raidwide-, Tankbuster- und Ignorier-Listen je Begegnung (WrathCombo: `BattleData`, etwa Blicke, die wie Raidwides aussehen) | Weniger Fehlalarme bei Blickmechaniken, Raidwides ohne Flächen-Wurftyp werden erkannt | angekündigter Cast mit bekannter Wirkung | **Geprüft (A190):** keine Übernahme, siehe „V3: Begegnungsdaten" |
| V4 | Samurai Meditate erst nach kurzem Stillstand | Weniger abgebrochenes Meditate beim kurzen Anhalten zwischen zwei Bewegungen | — | **Geprüft (A188):** nicht gebaut, siehe „V4: Meditate erst nach Stillstand" |
| V5 | Tanzpartner neu wählen, wenn der Partner tot ist | Standard Finish und Devilment gehen nicht auf einen Toten | — | **Gebaut (A186)** und nach seiner Vorgabe erweitert; Konzept 01, DNC, „Tanzpartner neu wählen“ |
| V6 | Kerachole nicht über eine liegende Sacred Soil legen (`SGE_OverProtect`) | Gruppenminderung zweier Heiler verteilt sich auf zwei Treffer statt einen | gemessene fremde Gruppenminderung auf den Mitgliedern | **Offen:** nicht gebaut; Teil der offenen Streckung der Heiler (Konzept 08, „Was die Sperren im Spiel bewirken“), siehe „V6: Kerachole über Sacred Soil“ |

## Seine Angaben zu den Vorschlägen

Seine Angaben zu V1, V2 und V5 stehen bei der Regel, die aus ihnen gebaut ist: Konzept 02, „Seine Angaben zur Pflege“;
Konzept 09, „Tankbuster-Marker: Erkennung und Negativliste“; Konzept 01, DNC, „Tanzpartner neu wählen“. Zu V3, V4 und V6
(27.09.2026):

| # | Wortlaut | Einordnung |
|---|---|---|
| V3 | „schauen, ob die infos aus wrath auch ingame verfügbar wären (ohne wrath, nur aus den normal vorhandenen daten)" | Prüfauftrag |
| V4 | „im vollen loop antithese aufstellen und versuchen zu widerlegen. ebenso den zeitraum bewerten (ab wann es sich überhaupt lohnt). dabei notwendige bewegungen für positionals mit berücksichtigen. aber auch true north, um eben die positionswechsel zu reduzieren. oder ist das ein anderes problem (meditate nur ausserhalb kampf?)" | Prüfauftrag mit Frage |
| V6 | „im konzept klären: im vollen loop antithese aufstellen und versuchen zu widerlegen." | Prüfauftrag |

## V1: Vorbeugender HoT oder Schild auf den Tank im Pull

**Übernommen (A184, A251)** als eine Regel für alle Heiler: Konzept 02, „Pflege auf dem Tank im Pull“, mit seinen
Angaben, den Sofortaktionen je Heiler, der Regel und ihrem Preis. **These (WrathCombo):** `PreEmptiveHot` und
`PreEmptiveShield` legen ohne Countdown Regen (Weißmagier), Aspected Benefic (Astrologe), Eukrasian Diagnosis (Weiser)
oder Adloquium (Gelehrter) auf den Tank, sobald er außerhalb des Kampfs nahe an Gegner kommt. **Abweichung:** RSR pflegt
über den ganzen Pull und erneuert bei Ablauf und Verbrauch (seine Vorgabe); den Gelehrten lässt es aus, weil Adloquium
Wirkzeit hat und seine Präzisierung nur Sofortaktionen im Laufen zulässt.

## V2: Tankbuster-Marker breiter erkennen

**Übernommen (A189)** mit der Negativliste aus seiner Vorgabe: Konzept 09,
„Tankbuster-Marker: Erkennung und Negativliste“. **These (WrathCombo):** ein allgemeiner Präfix `vfx/lockon/eff/tank`
statt einzelner Tank-Marker, dazu die bei RSR fehlenden Einträge (`sharelaser2tank`, `share_1`, zwei
Dungeon-Sammelmarker). **Nicht übernommen:** `target_ae_s5f` aus WrathCombos Liste; dort gilt es nur für ein Gebiet und
trifft laut deren Kommentar auch Verteilmarker.

## V3: Begegnungsdaten

Keine Übernahme (A190). **Sein Auftrag:**
„schauen, ob die infos aus wrath auch ingame verfügbar wären (ohne wrath, nur aus den normal vorhandenen daten)".
WrathCombos `BattleData` führt je Gebiet (Stand 25.09.2026, sechs Erweiterungen) fünf Arten von Daten. Ergebnis je Art:

| Art | Ableitbar im Spiel? | RSR | Folge |
|---|---|---|---|
| Raidwide-Ids | **ja**, aus dem Treffer: trifft eine Aktion jedes Gruppenmitglied, ist sie eine Gruppenaktion | die Flächenliste lernt so (unter „Record enemy AoE actions"), die Schadenstabelle misst die Größe (A177, A185); dazu liefert RSR die Casts mit, die cactbot als Raidwide ansagt (`CactbotCasts.HostileCastingArea`, A620) | keine Übernahme nötig. Beleg: zwei Ids aus WrathCombos Liste für den Dungeon Das Klyteum (englisch the Clyteum; 48896, 48920) stehen in RSRs Liste und in seiner Schadenstabelle |
| Tankbuster-Ids | **teilweise**: ein Zauber mit Wirkzeit auf ein Gruppenmitglied, der nur dieses trifft | kuratierte Liste (`ActionLists.HostileCastingTank`), die Tankbuster-Ansagen von cactbot (`CactbotCasts.HostileCastingTank`, A620), dazu für Tanks die Regel „Zauber auf das aktuelle Ziel"; Marker (V2) | Mit Marker gelernt: Der Treffer nach einem Tankbustermarker wird je Gebiet gelernt (`TankbusterMarkerHits`, Konzept 09, „Ein Marker ohne Wirken“), der Marker sagt, dass es ein Tankbuster ist. Ohne Marker bräuchte das Lernen eine Größenschwelle für „Tankbuster"; nicht gebaut |
| zu ignorierende Raidwides (Blicke) | **teilweise**: eine gelistete Flächenaktion, die landet und niemandem Schaden zufügt | bleibt unbewertet und gilt damit als „lohnt Minderung" | Ableitbar über „landet ohne Schadenseintrag". Gegenrisiko: Eine ausweichbare Fläche, der alle ausgewichen sind, sähe genauso aus. Ein Blick steht in keinem Feld der Aktion (Konzept 13, „Raidwide oder ausweichbare Fläche: Die Aufnahme trennt nicht, die Anwendung trennt (A750)“); nicht gebaut |
| Pausen (Blicke, Scanner) | **teilweise**: ein Blick ist am Spiel erkennbar (Blickmarke des Zaubers im Blatt, Status, Marker), die Position eines Helfers je Begegnung nicht | Blicke: die Blickwache (`GazeWatch`) erkennt sie aus dem Blatt, aus Status und Markern auf dir und aus Statusträgern in der Gruppe, auch ohne laufendes BossModReborn, und hält jede Aktion zurück, die dich in einen Blick dreht (Konzept 03, „Blickangriffe: nicht in einen Blick drehen“); Scanner und andere Begegnungsskripte: keine | Blicke: keine Übernahme nötig; Begegnungsskripte nicht übertragbar |
| Unverwundbarkeit je Begegnung | **nein** allgemein: Plattform- oder Farbzuordnung je Kampf | Statusliste `InvincibleStatus` | nicht übertragbar |

**Folge:** Keine Datenübernahme — damit entfällt auch der Lizenzhinweis. Was ableitbar ist, leitet RSR schon ab.
Raidwide und ausweichbare Fläche trennt die Form im Moment des Drückens, nicht die Aufnahme (Konzept 13,
„Raidwide oder ausweichbare Fläche: Die Aufnahme trennt nicht, die Anwendung trennt (A750)“).

## V4: Meditate erst nach Stillstand

**Nicht gebaut (A188);** das Pausenverhalten aus Konzept 01, SAM, „Meditate in der Pause“, bleibt. **These
(WrathCombo):** Meditate erst nach einigen Sekunden Stillstand, damit es beim kurzen Anhalten zwischen zwei Bewegungen
nicht abbricht.

Wirktext (Job-Guide, 28.09.2026): Meditate, 60 s Abklingzeit, „Gradually increases your Kenki Gauge", 15 s, im Kampf
dazu bis zu 3 Stapel Meditation; außerhalb des Kampfs füllt es kein Kenki
(„Kenki Gauge not affected when used outside battle“, Wirktext, xivapi Action 7497, 17.12.2026); endet bei jeder anderen
Aktion und bei Bewegung, auch beim Drehen; löst die Abklingzeit der Waffenfertigkeiten aus und ist während ihr nicht
nutzbar. Wie viel Kenki je Takt und wie oft, nennen Wirktext und Spieldaten (Status 1231 „Storing Kenki.") nicht; das
consolegameswiki, „Meditate" (Gemeinschaftsquelle, 02.10.2026):
„10 Kenki is generated every tick (3 seconds), for a total of 50 Kenki if Meditate lasts its entire duration".

- **Wo RSR Meditate wirkt:** nur in der Pause (`InCombatPause`: im Kampf, kein Gegner in 25 y) und nicht in
  Bewegung. Seine Frage „oder ist das ein anderes Problem (Meditate nur außerhalb Kampf?)" beantwortet das:
  Außerhalb des Kampfs brächte Meditate kein Kenki; RSR wirkt es deshalb in der Pause im Kampf, und es fällt nie,
  solange ein Gegner in Reichweite steht. **Positionals und True North berühren es deshalb nicht** —
  Stellungswechsel für Positionals gibt es nur mit einem Gegner in Nahkampfreichweite, und dann ist keine Pause.
- **Ab wann es sich lohnt:** ab dem ersten Takt. In der Pause gibt es nichts zu schlagen; die GCD-Sperre, die
  Meditate auslöst, kostet dort nichts. Jeder Takt Kenki und jeder Stapel Meditation (für Shoha) ist Gewinn
  gegenüber null. Eine Wartezeit schöbe diesen Gewinn in jeder Pause um ihre Länge nach hinten und ließe kurze
  Pausen ganz aus — und wäre eine neue feste Zahl ohne Grundlage.
- **Was ein Abbruch kostet:** die 60 s Abklingzeit, also Meditate in einer weiteren Pause innerhalb dieser Zeit;
  endet die Pause genau beim Einsatz, verschiebt die GCD-Sperre die erste Waffenfertigkeit um höchstens einen GCD.
  [Schätzung, mit den Taktwerten der Gemeinschaftsquelle:] Jeder gestandene Takt bringt 10 Kenki, ein ganz gestandenes
  Meditate 50; ein Abbruch kostet höchstens die 50 Kenki einer weiteren Pause innerhalb der 60 s Abklingzeit. Eine
  Wartezeit kostet dagegen in jeder Pause, die kürzer ist als Wartezeit plus 15 s, je 3 s Wartezeit einen Takt, und
  Pausen unter der Wartezeit ganz.
- **Läuft er im Kampf aus 25 y heraus,** ohne dass eine Pause ist, fällt Meditate beim ersten Stillstand und bricht beim
  Zurücklaufen (Konzept 01, SAM, „Meditate in der Pause“, *Preis*).

## V5: Tanzpartner neu wählen

**Übernommen und erweitert (A186):** Konzept 01, DNC, „Tanzpartner neu wählen“. **These (WrathCombo):** einen neuen
Tanzpartner wählen, wenn der Partner tot ist. **Erweitert** nach seiner Vorgabe auf die Schwäche nach einer
Wiederbelebung und die Rückkehr nach ihrem Ende.

## V6: Kerachole über Sacred Soil

**Offen, nicht gebaut:** Kerachole fällt, wenn die Abwehr- oder Heilregel es verlangt, auch über einer
liegenden Sacred Soil. **These (WrathCombo):** Der Weise legt Kerachole nicht, solange Sacred Soil eines
Gelehrten liegt; die Gruppenminderung zweier Heiler verteilt sich so auf zwei Treffer.

Wirktexte (Job-Guide, 28.09.2026): Kerachole 30 s Abklingzeit, −10 % für den Weisen und alle in 30 y, 15 s, dazu
Regen 100 Potenz und 7 % MP, kostet 1 Addersgall; nicht stapelbar nur mit Taurochole. Sacred Soil 30 s, eine
Fläche mit 15 y Radius, in der Gruppenmitglieder 90 % des Schadens erleiden, 15 s, dazu Regen. Addersgall: ein
Stapel alle 20 s, höchstens 3. Beide sind verschiedene Status und stapeln: zusammen −19 %.

**Die These ist ein Fall der Heilerregel, keine Sonderregel des Weisen** („Universell zuerst“, Stufe „Heiler“). Ob eine
gemessene fremde Gruppenminderung anderer Familie die eigene Streckung auslöst wie eine eigene, ist für alle Heiler und
in beide Richtungen offen; Fall, Konstruktion und Preis stehen in Konzept 08, „Was die Sperren im Spiel bewirken“, Punkt
„Zusammenspiel mit anderen Klassen“ (TODO, „Streckung: fremde Gruppenminderung anderer Familie“), und ob Gelehrter und
Weiser überhaupt strecken, in Konzept 08, „Die Stufen“ (TODO, „Streckung: Gelehrter und Weiser“). Für dieses Paar heißt
das: Liegen zwei Raidwides mehr als 15 s und weniger als 30 s auseinander, bekommt der erste −19 % und der zweite von
beiden Heilern nichts; gestreckt bekäme jeder −10 %. Ist der zweite der größere, steht er ungemindert.

**Gegenthesen, geprüft** (seine Vorgabe: im vollen Loop Antithese aufstellen und versuchen zu widerlegen):
- *Die Fläche deckt nicht dieselben Mitglieder.* Hält: Sacred Soil wirkt nur auf den, der darin steht, Kerachole auf
  alle in 30 y um den Weisen. Eine Lösung misst deshalb die Minderung auf den Mitgliedern, nicht die liegende Fläche.
- *Das Zurückhalten kostet zu viel.* Widerlegt: Es verschiebt Regen und MP-Rückgabe von Kerachole um bis zu 15 s.
  Addersgall läuft dabei nicht über: Bei drei Stapeln fällt Druochole vor dem nächsten (Konzept 01, SGE,
  „Druochole vor der vierten Ladung Addersgall“).
- *Die Regel hängt am Verhalten des Gelehrten.* Widerlegt: Zurückgehaltenes Kerachole liegt sicher auf dem nächsten
  Treffer, gleich was der Gelehrte tut; von ihm hängt nur ab, ob dieser Treffer zusätzlich Sacred Soil bekommt. Die
  Entscheidung liest einen gemessenen Zustand.
- *Zwei Heiler mit RSR sperren sich gegenseitig, und keiner legt.* Widerlegt [Schluss aus der Konstruktion, nicht
  gebaut]: Zurückgehalten wird nur hinter einer gemessenen, schon liegenden fremden Minderung; wer zuerst legt, legt,
  und nur der zweite wartet.
- *Zwei große Treffer kurz hintereinander.* Hält: Die Bewertung der Größe (Konzept 13,
  „Was die Bewertung im Kampf ändert“) lässt nur einen als klein gemessenen Treffer ohne Abwehr (die Größe misst die
  Schadenstabelle, A185); zwei große Treffer kurz hintereinander trennt sie nicht. Liegt die fremde Minderung nur kurz,
  kommt die eigene einen Treffer zu spät, den die Schranke nicht fängt – der Preis der Streckung in Konzept 08,
  „Was die Sperren im Spiel bewirken“.

## Nicht übernommen, mit Grund

- **Heilziel-Wahl nach Rangfolge von Zielarten** (Mouseover, Fokus, niedrigste Gesundheit): RSRs Wahl
  nach Gefährdungsklasse und vorausberechneter Gesundheit (Konzept 07, „Gefährdungsklassen statt einer Kette von
  Kurzschlüssen“) misst mehr.
- **Staffelung der Raidwide-Antworten nach mittlerer Gruppengesundheit** (1/2/3 Antworten ab 60/30 %):
  feste Schwellen; RSR entscheidet über Gefährdungsklasse und Streckung (Konzept 07,
  „Gefährdungsklassen statt einer Kette von Kurzschlüssen“; Konzept 08, „Die Stufen“).
- **Burst-Erkennung über Zahl der Gruppenbuffs mit Ausnahme bei Schwäche** (WrathCombo: `InGoodBurstPhase`):
  Wartet der eigene Burst auf die Buffs der anderen, setzt er voraus, dass sie kommen; driften sie, fällt er
  außerhalb seines Zwei-Minuten-Takts, und die eigenen Abklingzeiten laufen in der Wartezeit leer. RSR setzt den Burst
  über die Burstfenster der Jobs selbst; das Verhalten anderer Spieler ist eine Annahme, kein tragender Grund
  (CLAUDE.md, „Maßstab: das Spielgeschehen“).
- **„Protection"-Einstellungen** (Doppeldruck-Schutz für Meikyo, Enshroud usw.): betreffen Knopfdruck
  von Hand; RSR verhindert das über `StatusProvide`.
