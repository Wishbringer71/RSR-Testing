# 15 · Vergleich mit WrathCombo: Ideen für RSR

**Leitfrage:** Welche Ideen aus WrathCombo verbessern RSR, und welche nicht?

Das Dokument gibt den geltenden Stand; die Prüfhistorie steht in `AUDIT_LOG.md` (A169, A184–A190).

## Antwort

**Auftrag (seine Vorgabe, 27.09.2026):** „sind darin ideen zu rotationen und unseren bisherigen patches
vorhanden, die den eigenen plugin verbessern könnten? im loop nach erledigter arbeit prüfen".

**Quelle und ihr Status:** `PunishXIV/WrathCombo`, BSD-3-Lizenz, nur gelesen, ausgewertet bis 1e64c866c
(03.11.2026; A169, A296, A608). Ein anderes Rotations-Plugin, keine Spielquelle: Es zeigt, wie ein zweites Werkzeug
entscheidet. Spielmechanik ist am offiziellen Job-Guide belegt, wo sie trägt. Code wird nicht übernommen.

**Seine Frage zu den Änderungen von WrathCombo** (16.10.2026, A296): „bringen die änderungen inhaltlich
sinn für rsr und bringt eine adaptierung was?" Ergebnis über die Commits bis 1e64c866c (A296, A608):
- *Gewinn, indirekt:* WrathCombo zieht ECommons nach. ECommons ab 3.2.1.26 (Commit 26d30b9, 15.10.2026) liest die
  Aktionsart im Effektkopf als ein Byte und behebt damit einen Defekt, den RSR nur für sich umgangen hatte
  (Konzept 13); RSR bindet eine Fassung ab 3.2.1.26 ein. Im Kampf: Ein eigener Trank oder ein anderer Gegenstand mit
  Ziel zählt nicht als Aktion derselben Nummer – weder als zuletzt gewirkte Aktion noch im Tankbuster-Plan noch mit
  seiner Heilmenge.
- *Nichts zu übernehmen* (A608): Ninja-Mudras innen umgebaut, eine Konfliktwarnung gegen BossMods Autorotation per
  Reflexion.
- *Schon vorhanden:* Ninjutsu unter Kassatsu nach synchronisierter Stufe (WrathCombo behebt, dass Goka Mekkyaku und Hyosho
  Ranryu unter Stufe 76 gewählt wurden; `NIN_Reborn` fragt `EnoughLevel` und fällt auf Katon, Raiton, Huton zurück).
  Divine Caress vor Ablauf von Divine Grace: WrathCombo wirkt es, sobald es bereit ist, ohne Gesundheitsprüfung;
  `WHM_Reborn` wirkt es auf einen angekündigten Treffer hin und spätestens zwei GCDs vor Ablauf. Das bleibt, weil die
  Barriere so den Schaden trifft.
- *Ohne Gegenstück, das davon gewinnen würde:* PvP-Aktionen (der Abgleich mit WrathCombos PvP steht in Konzept 25); feste Opener (Samurai FRU, eine
  7-s-Variante des Tänzers „only for coordinated use", der Trank im Opener); WrathCombos Hotbar-Ersetzung (Rückgabe der
  Basis-Id statt `OriginalHook`, Bereitschaftsprüfung beim Abfangen, Zielumlenkung der Gelehrten-DoTs); Bedienung
  (DTR-Klick, Chatausgabe, entfernte Zieleinstellung des Maschinisten); eine Mehrdeutigkeit mit ECommons' `HasStatus`,
  die RSR mit eigener Signatur nicht trifft.

**Übernommen, weil RSR dort auf etwas wartete, das nicht kommt (A169):**
- **Maschinist:** Mit „Only use Wildfire on Boss targets" fällt Hypercharge über Heat auf einem Nicht-Boss wie ohne
  Wildfire-Ausrichtung, sobald die Werkzeuge es zulassen, und nur, wenn die Kombo die Überhitzung überdauert (Dauer aus
  dem Wirktext). WrathCombo macht es ebenso (WrathCombo: `ShouldUseHyperchargeST`). Grund: Ohne diese Regel hielte RSR
  Heat dort für ein Wildfire zurück, das nie fällt; Hypercharge käme erst bei 100 Heat, gegen Trash gäbe es weniger
  Überhitzungen, und Heat liefe über. Hypercharged aus Barrel Stabilizer (eine Überhitzung ohne Heat) wartet dagegen
  auch gegen Trash auf Wildfire und fällt erst in der letzten Gelegenheit; offen mit Preis (Konzept 01, MCH,
  „Hypercharged fällt in der letzten Gelegenheit, wenn Wildfire ausbleibt“).

**Schon vorhanden in RSR (kein Handlungsbedarf):**
- Tankbuster- und Sammeltreffer-Erkennung über Zielmarkierungen (VFX): RSR hat sie, laut Kommentar
  nach WrathCombo gebaut; die Pfadlisten unterscheiden sich in einzelnen Einträgen (siehe Vorschläge).
- Wiederbelebungsreihenfolge und Heiler-Vorrang (Konzept 11), Oath-Überlauf des Paladins
  (`WhenToSheltron`), Überlauf-Schutz von Lilien, Polyglot, Beast Gauge, Munition.
- Samurai Meditate in der Pause (Konzept 01, SAM, „Meditate in der Pause“): WrathCombo verlangt zusätzlich einige
  Sekunden Stillstand.

**Bestätigt Entscheidungen aus den Konzepten 01, 09 und 14, umgesetzt** (WrathCombo, Stand 10.10.2026):
- *Addersgall (Weiser):* „Addersgall Protect" wirkt Druochole auf das Mitglied mit der niedrigsten Gesundheit (sonst auf
  sich), sobald die Stapel eine Schwelle erreichen (ab Werk 3). RSR wirkt Druochole vor der vierten Ladung (A203;
  Konzept 01, SGE, „Druochole vor der vierten Ladung Addersgall“).
- *Shake It Off (Krieger):* im Selbstheilungspfad nur, wenn weder Thrill of Battle noch Damnation, Vengeance oder
  Bloodwhetting liegt (`safeToShakeItOff`); im Pfad für angekündigten Gruppenschaden ohne diese Prüfung. Bestätigt die
  Aufhebung auch von Vengeance auf niedriger Stufe. RSR wartet ebenso nur ohne Damnation, Vengeance oder Bloodwhetting
  (A245); Thrill of Battle hält ihn anders als bei WrathCombo nicht auf, weil die Barriere an der erhöhten
  Maximalgesundheit bemessen wird und The Balance (Basic Guide, 01.10.2026) die Aufhebung als Gewinn wertet (Konzept 09,
  „Krieger: die übrige Abwehr").
- *Passage of Arms (Paladin):* Die Option „Block Combos for Passage of Arms" (`PLD_BlockForWings`) hält alle Kombos,
  solange der Kanal liegt, ohne Frage nach dem Treffer; beenden muss der Spieler. RSR hält bis zum Treffer, ab Werk an
  (A164, A250; Konzept 01, PLD, „Passage of Arms hält bis zum angekündigten Treffer“).
- *Improvisation (Tänzer):* als Füller außerhalb von Technical Finish, wenn mehr als zwei Verbündete in 8 Yalm stehen;
  Improvised Finish nutzt WrathCombo nirgends. Es behandelt Improvisation also als kurzes Regen. RSR schließt den Tanz
  sofort ab (Konzept 01, DNC, „Improvisation schließt sofort ab“).

## Vorschläge und ihr Stand

| # | Idee (WrathCombo) | Was sich im Kampf ändert | Woran die Wahrscheinlichkeit gemessen wird | Einordnung |
|---|---|---|---|---|
| V1 | Vorbeugendes Regen oder Schild auf den Tank **ohne Countdown**, sobald er außerhalb des Kampfs nahe an Gegner kommt (WrathCombo: `PreEmptiveHot`, `PreEmptiveShield`; Weißmagier Regen, Astrologe Aspected Benefic, Weiser Eukrasian Diagnosis, Gelehrter Adloquium) | Dungeon-Pulls: Der Tank hat Regen oder Schild, bevor der erste Treffer fällt; ohne die Regel geschähe das nur im Countdown | genug Gegner in 20 y um den Tank, vor und während des Pulls (dieselbe Zählvorgabe wie beim Weißmagier-Regen) — der Pull ist nah oder läuft | **Gebaut (A184)** auf Stufe „Heiler", je Heiler eine Option; Weiser ab Werk an (A251) |
| V2 | Zielmarkierungen: allgemeiner Präfix `vfx/lockon/eff/tank` statt einzelner Tank-Marker, dazu die bei RSR fehlenden Einträge (`sharelaser2tank`, `share_1`, zwei Dungeon-Sammelmarker) | Mehr Tankbuster und Sammeltreffer werden erkannt, bevor sie fallen; Einzel- und Flächenabwehr öffnen öfter rechtzeitig | Marker über dem Ziel — der Treffer ist angekündigt | **Gebaut (A189)** mit der Negativliste aus seiner Vorgabe, siehe „V2: Tankbuster-Marker breiter erkennen" |
| V3 | Kuratierte Raidwide-, Tankbuster- und Ignorier-Listen je Begegnung (WrathCombo: `BattleData`, etwa Blicke, die wie Raidwides aussehen) | Weniger Fehlalarme bei Blickmechaniken, Raidwides ohne Flächen-Wurftyp werden erkannt | angekündigter Cast mit bekannter Wirkung | **Geprüft (A190):** keine Übernahme, siehe „V3: Begegnungsdaten" |
| V4 | Samurai Meditate erst nach kurzem Stillstand | Weniger abgebrochenes Meditate beim kurzen Anhalten zwischen zwei Bewegungen | — | **Geprüft (A188):** nicht gebaut, siehe „V4: Meditate erst nach Stillstand" |
| V5 | Tanzpartner neu wählen, wenn der Partner tot ist | Standard Finish und Devilment gehen nicht auf einen Toten | — | **Gebaut (A186)**, siehe „V5: Tanzpartner neu wählen" |
| V6 | Kerachole nicht über eine liegende Sacred Soil legen (`SGE_OverProtect`) | Gruppenminderung zweier Heiler verteilt sich auf zwei Treffer statt einen | gemessene fremde Gruppenminderung auf den Mitgliedern | **Offen:** nicht gebaut; Teil der offenen Streckung der Heiler (Konzept 08), siehe „V6: Kerachole über Sacred Soil" |

## Seine Angaben zu den Vorschlägen

Vom 27.09.2026, wo nicht anders angegeben.

| # | Wortlaut | Einordnung |
|---|---|---|
| V1 | „hatten wir doch schon mit dem hot des whm als standard vorhanden. schild bei schildheilern ist ebenso sinnvoll mit regelmäßiger erneuerung bei ablauf/verfall solange walltowall läuft. gleiche bedingungen wie bei whm hot. gibt es denn geringere instaschilde, die ohne aufwand erneuerbar sind, und die nicht overschilden?" | Hinweis (Weißmagier-Regen, am Code zu prüfen) und Vorgabe (Schildheiler: Schild mit Erneuerung bei Ablauf oder Verbrauch während Wall-to-Wall, Bedingungen wie beim Weißmagier-Regen), dazu eine Frage, beantwortet unter „Sofortaktionen der Heiler im Laufen“ |
| V2 | „negativliste ingame aufbauen, wenn ein vfx nachträglich als tankbuster falsifiziert wurde. (sicher speichern, nicht das gleiche debakel wie mit schadenstabelle bei aoe)" | Vorgabe |
| V3 | „schauen, ob die infos aus wrath auch ingame verfügbar wären (ohne wrath, nur aus den normal vorhandenen daten)" | Prüfauftrag |
| V4 | „im vollen loop antithese aufstellen und versuchen zu widerlegen. ebenso den zeitraum bewerten (ab wann es sich überhaupt lohnt). dabei notwendige bewegungen für positionals mit berücksichtigen. aber auch true north, um eben die positionswechsel zu reduzieren. oder ist das ein anderes problem (meditate nur ausserhalb kampf?)" | Prüfauftrag mit Frage |
| V5 | „tanzpartner wärend todes aufheben und während des rezzdebuffs neu bewerten, wer am meisten schaden verurschachen würde. wenn rezzdebuff dann nach ablauf weg ist, erneut neu bewerten." | Vorgabe |
| V6 | „im konzept klären: im vollen loop antithese aufstellen und versuchen zu widerlegen." | Prüfauftrag |
| V1 | „beim konzept zum preschild und prehot: der whm kann während des laufens den hot erneuern. das laufen ist also wichtig, ebenso die zeitverlustfreie erneuerung. weiterhin kann der whm während des laufens auch einen dot wirken. wenn man also das auf schildheiler und astro ausweiten will: ist der hot des astros instawirkbar? hat der astro einen insta-schadensspell? haben die schildheiler instaschilde? da während des laufens MP regenerieren, können es sogar vorzugsweise MP-verbrauchende schilde sein, solange sie insta sind. haben die schildheiler insta-schadensspells? stehenbleiben ist erst am ende des wall-to-walls, da wo der whm dann holy casted. wenn die anderen heiler ebenfalls stuns haben, diese so wie beim whm nutzen. das alles ebenfalls im vollständigen kritischen loop bearbeiten." | Hinweis (der Weißmagier erneuert Regen und wirkt einen DoT im Laufen, am Code zu prüfen); Präzisierung seiner V1-Vorgabe: Kriterium ist das Wirken **im Laufen** ohne Zeitverlust, also nur Sofortaktionen; MP-verbrauchende Sofortschilde ausdrücklich zulässig; Stehenbleiben erst am Ende des Wall-to-Wall (wo der Weißmagier Holy wirkt); Betäubungen der anderen Heiler wie beim Weißmagier nutzen; dazu vier Fragen nach Sofort-HoT und Sofort-Schadenszauber (Astrologe) sowie Sofortschild und Sofort-Schadenszauber (Schildheiler); voller kritischer Loop |
| V1 | „beim gelehrten könnte evtl. die fee helfen? deren fähigkeiten mit prüfen im konzept" | Prüfauftrag: die Feen- und Seraph-Fähigkeiten des Gelehrten in das V1-Konzept aufnehmen |
| V1 | „also hat der gelehrte doch über die fee auch einen hot. der wie beim astro oder whm genutzt werden kann. da heiler dem tank folgen, sollten die 30y nicht so schlimm sein. was ist mit dots beim schildheiler? instacastbar? überhaupt vorhanden?" | Vorschlag: Aetherpact/Fey Union als Pre-HoT des Gelehrten wie Regen und Aspected Benefic; seine Einschätzung der 30-y-Grenze ist im Loop zu prüfen (die Fee folgt dem Gelehrten, der Tank läuft im Wall-to-Wall voraus); dazu eine Frage nach DoTs der Schildheiler — Antwort in der Tabelle „V1: Sofortaktionen" |
| V1 | „punkt 2 ist uninteressant, da der heiler dem tank folgt" (28.09.2026, zur 30-y-Grenze von Fey Union) | Hinweis zur Spielweise: Der Heiler folgt dem Tank, die 30-y-Grenze der Fee trägt kein Argument gegen Aetherpact im Pull |
| V1 | „ein schild kann auf zwei arten verschwinden: zeitablauf und durch aufbrauchen durch eingehenden schaden. also ist verfall das zweite, da ablauf parallel genannt wurde" (03.10.2026) | Präzisierung seiner V1-Vorgabe: Erneuert wird bei Ablauf **und** beim Aufbrauchen durch Schaden. Umgesetzt (A251) |

## V1: Vorbeugender HoT oder Schild auf den Tank im Pull

### Sofortaktionen der Heiler im Laufen

Job-Guide, abgerufen 27.09.2026 und 17.12.2026. Kriterium seiner Präzisierung ist das Wirken im Laufen, also „Instant".

| Heiler | HoT oder Schild sofort | Schaden sofort | Betäubung |
|---|---|---|---|
| Weißmagier | Regen: sofort, 400 MP, 18 s; Göttlicher Segen (oGCD, Barriere 500 Potenz, 15 s, zwei Ladungen, 30 s) | Dia (DoT), Afflatus Misery, Glare IV | Holy, Holy III: 1,5 s Wirkzeit, Betäubung 4 s |
| Astrologe | Aspected Benefic: sofort, 400 MP, Regen 15 s; Schild nur unter Neutral Sect; Celestial Intersection (oGCD, Heilung 200, als Wirkung der Lehre Barriere 200 % davon, 30 s, zwei Ladungen, 30 s) | Combust III (DoT, 400 MP); Macrocosmos (180 s); Gravity II hat 1,5 s Wirkzeit | keine |
| Weiser | Eukrasia (sofort, Wiederaufnahme 1 s), dann Eukrasian Diagnosis: sofort, 800 MP, Schild 180 % der Heilung, nicht stapelbar mit Eukrasian Prognosis und Galvanize; Haima (oGCD, 120 s) | DoT Eukrasian Dosis I–III und Eukrasian Dyskrasia (Fläche), sofort über Eukrasia, 400 MP; Toxikon II (Addersting), Phlegma III (Ladungen), Dyskrasia II (Fläche) | keine |
| Gelehrter | kein Sofortschild ohne Seraphism: Adloquium hat 2 s Wirkzeit; Manifestation (sofort, 900 MP, Heilung 360, Barriere 180 % davon) nur unter Seraphism, das nur im Kampf geht und 20 s wirkt (180 s Abklingzeit), vor dem ersten Treffer also nicht; Excogitation (oGCD, 45 s, greift bei 50 % HP) | Ruin II; DoT Bio, Bio II, Biolysis (alle sofort, 300–400 MP); Art of War II (Fläche) | keine |
| Fee/Seraph (Gelehrter) | Whispering Dawn (oGCD, Gruppen-HoT 21 s, 60 s); Aetherpact/Fey Union (oGCD, HoT auf ein Ziel gegen Feenanzeige, endet, wenn das Ziel mehr als 30 y von der Fee entfernt ist); Embrace automatisch, nur Heilung; Seraph: Seraphic Veil automatisch mit Schild; Consolation (Seraph, oGCD, Gruppenheilung 250 und Barriere in gleicher Höhe, 30 s, zwei Ladungen, 30 s) | — | — |

Die Rollenaktionen der Heiler (Repose, Esuna, Lucid Dreaming, Swiftcast, Surecast, Rescue) enthalten keine Betäubung; Repose ist Schlaf mit 2,5 s Wirkzeit. Swiftcast bleibt nach seiner Vorgabe für Wiederbelebungen.

**Seine Frage nach geringeren Sofortschilden** („gibt es denn geringere instaschilde, die ohne aufwand erneuerbar sind,
und die nicht overschilden?“): Ja. Göttlicher Segen (Weißmagier) und Celestial Intersection (Astrologe) sind oGCDs ohne
MP mit zwei Ladungen und 30 s Wiederaufladung; sie kosten keinen GCD und erneuern sich über ihre Ladungen. Consolation
ist eine Gruppenbarriere mit zwei Ladungen, nur solange Seraph steht; Haima steht in der Tabelle. In die Pull-Pflege
kommen sie nicht als eigene Aktion: Eine Ladung an der Grenze geht ohnehin auf das Mitglied, das ein Gegner angreift
und keine ihrer Barrieren trägt – im Pull der Tank (Konzept 08, „Die Stufen“, „Keine Ladung an der Grenze“). Die übrige
Ladung gehört der Abwehr: Legte die Pflege auch sie, stünde der nächste Tankbuster ohne sie.

### Die Regel

**Eine Regel für alle Heiler** („Universell zuerst", Stufe „Heiler"; A184): `TryPullUpkeepOnTank` in
`CustomRotation_OtherInfo.Channels.cs`. Sie hält eine Sofort-Regen- oder Sofort-Barriereaktion auf dem Tank, solange
er sich einer Gruppe nähert oder sie bindet (`TankApproachingMobGroup`: genug Gegner in 20 y um den Tank – dieselbe Zählvorgabe wie beim Weißmagier-Regen,
seine Vorgabe „gleiche bedingungen wie bei whm hot“ –, nicht in Prüfungen und Raids), und erneuert sie,
sobald der Status fehlt oder innerhalb der Auffrischfrist endet. Eine verbrauchte Barriere nimmt das Spiel
vom Ziel; dieselbe Prüfung erneuert deshalb bei Ablauf wie bei Verbrauch. Nur die Aktion ist je Job
verschieden. Die Regel gibt nie das MP aus, das die eigene Wiederbelebung braucht (Wirkkosten beider Aktionen
aus den Aktionsdaten) — meine Ableitung aus seiner Vorgabe, Swiftcast für Wiederbelebungen zu halten: Die
Pflege ist vorbeugend; fällt sie aus, heilen die übrigen Pfade den Treffer, wenn er kommt. Ein Toter, den der Heiler
mangels MP nicht aufheben kann, fehlt dagegen sicher für den Rest des Kampfes, mit seinem Schaden und seiner Heilung.

| Heiler | Aktion | Stand |
|---|---|---|
| Weißmagier | Regen, auch im Countdown | „Keep Regen on the tank through a pull", über die gemeinsame Regel |
| Astrologe | Aspected Benefic | „Keep Aspected Benefic on the tank through a pull", über die gemeinsame Regel |
| Weiser | Eukrasia + Eukrasian Diagnosis, beide sofort | „Keep Eukrasian Diagnosis on the tank through a pull", ab Werk **an** (A251: Er hat die Erneuerung bei Ablauf und Verfall ausdrücklich verlangt, Wortlaut unter „Seine Angaben zu den Vorschlägen"). Rang in der Eukrasia-Wahl: nach Flächen- und Einzelabwehr, vor den DoTs. Nicht gelegt, solange der Tank Galvanize oder Eukrasian Prognosis trägt (laut Wirktext nicht stapelbar): Der Tank trägt dann schon eine Barriere, und die Pflege hält eine, nicht die größte. Die Einzelabwehr dagegen sperrt nur Eukrasian Diagnosis und Galvanize (Upstream) und legt über eine Eukrasian Prognosis hinweg — richtig, weil die neuere Barriere des Weisen die ältere ganz ersetzt (Wiki „Eukrasian Diagnosis", Community-Quelle, nicht offiziell) und die der Diagnose größer ist (Heilung 300 × 180 % gegen 100 × 320–360 %, Job-Guide); vor einem Tankbuster ist das Zugewinn, kein verschenkter GCD. Keine Gesundheitsuntergrenze: Anders als Regen ist Eukrasian Diagnosis selbst der beste Sofort-GCD im Notfall. Außerhalb des Kampfs erst, wenn ein Gegner in Reichweite des Weisen ist — sonst nimmt die bestehende Eukrasia-Bereinigung den Status wieder ab. |
| Gelehrter | kein Sofortschild (Adloquium 2 s Wirkzeit; Manifestation erst unter Seraphism, also erst im Kampf) | nicht gebaut: Stehenbleiben erst am Ende des Wall-to-Wall (seine Präzisierung). Sein Vorschlag Aetherpact/Fey Union als Vorab-HoT ist geprüft und nicht gebaut (A283): Aetherpact ist ein sofortiger oGCD, beim ersten Schaden kostet er im Pull keinen GCD, anders als Regen und Aspected Benefic, deren Vorab-Wirkung genau den GCD spart; vorab gewirkt verbraucht Fey Union je Takt 10 Feenanzeige an einem vollen Tank (Job-Guide: „Faerie Gauge is depleted by 10 periodically while HP is restored.“), während die Fee ohnehin mit Embrace auf Schaden antwortet. Weitere Gegenargumente: Jede andere Feenaktion (Whispering Dawn, Fey Illumination, Fey Blessing) beendet die Verbindung; Nachschub an Feenanzeige gibt es nur über Aetherflow-Aktionen, je +10. Die 30-y-Grenze zählt nicht, der Heiler folgt dem Tank (sein Hinweis). Ob die Fee während Fey Union Embrace aussetzt, ist nicht belegt. Er kollidiert zudem mit zwei bestehenden Einstellungstexten („Remove Aetherpact if … above 90 %", „Do not start Aetherpact if … above 80 %"), deren Zweck genau dieser Verbrauch an einem gesunden Ziel ist. |

### Was die Erneuerung im Kampf kostet

*Schlussfolgerung, am Spiel nicht gemessen.* Regen wird kurz vor dem Ende seiner 18 s erneuert, innerhalb der
Auffrischfrist. Eine Barriere bricht in einem großen Pull, sobald der Tank ihren Wert an Schaden nimmt. Bricht sie jeden
GCD, gehen die GCDs des Weisen an sie: je Erneuerung Eukrasia (1 s) und Eukrasian Diagnosis (1,5 s), zusammen 2,5 s,
so lange wie ein GCD, und 800 MP, nie unter die Wiederbelebungsreserve. **Das ist sein Wortlaut, nicht ein
Nebeneffekt:** „erneuerung bei ablauf/verfall solange walltowall läuft" (27.09.2026) nennt beides, und „da während des
laufens MP regenerieren, können es sogar vorzugsweise MP-verbrauchende schilde sein, solange sie insta sind" nimmt den
MP-Preis an.
- **Im Laufen** hat der Weise ohnehin nur Sofortaktionen; Dosis III mit Wirkzeit fällt dort nicht, die Erneuerung
  verdrängt eine Sofortaktion.
- **Beim Binden am Ende** läuft die Regel weiter. Meine Lesart seines Wortlauts: Das Stehenbleiben liegt am Ende des
  Wall-to-Wall („stehenbleiben ist erst am ende des wall-to-walls"), gehört also noch zu ihm. Dort schlagen alle Gegner,
  die Barriere bricht am häufigsten, und jede Erneuerung verdrängt einen Schadens-GCD: Dyskrasia II (Fläche um den
  Weisen, 170 Potenz je Gegner, dazu 170 Heilung auf das Kardion-Ziel, Wirktext) oder Dosis III. Der Tank bekommt eine
  Barriere von 540 (300 × 180 %) und 300 Heilung statt 170 Heilung; die Gruppe verliert je Erneuerung einen
  Flächenschaden, und der Pull dauert länger. Die Barriere bricht nur, wenn der Tank ihren Wert an Schaden genommen
  hat: Die Erneuerung folgt gemessenem Schaden, nicht einer Annahme. Wie lange das geht, begrenzt die MP-Reserve für
  die Wiederbelebung.

Die Entfernung vom 05.09.2026 (Konzept 06, „2.1 SGE-Sustain stand vor jedem Schaden und ohne MP-Reserve“) traf eine
Barriere ohne Auftrag; seine Vorgabe ist dieser Auftrag. Deshalb ab Werk an (A251).

## V5: Tanzpartner neu wählen

Seine Vorgabe: Partnerschaft während des Todes aufheben, während der Schwäche nach einer Wiederbelebung neu
wählen, nach ihrem Ende erneut. Gebaut als `DancerRotation.DancePartnerNeedsChange` (Stufe „Tänzer": nur er hat
einen Partner; A186), gelesen von `DNC_Reborn` vor Closed Position: trifft sie zu, fällt Ending, und Closed
Position wählt über die bestehende Partnerwahl neu.

- **Tod:** Ist der Partner tot oder trägt niemand mehr den Partnerstatus des Tänzers, endet die Partnerschaft
  sofort — außer während eines Tanzes, dann mit seinem Ende. Ob das Spiel den Partnerstatus beim Tod entfernt, sagt der Job-Guide nicht; die Regel greift in beiden
  Fällen.
- **Schwäche:** Trägt der Partner Weakness, Brink of Death oder Damage Down — dieselbe Menge, die die
  Partnerwahl ausschließt —, wird gewechselt, sobald ein anderes Gruppenmitglied ohne sie verfügbar ist. Ohne
  Alternative bleibt er Partner: geschwächt teilt er die Buffs noch.
- **Nach der Schwäche:** Steht ein Mitglied mit höherem Rang in der Partnerpriorität verfügbar, wird gewechselt.
  „Wer am meisten Schaden verursacht" ist diese Priorität, dieselbe Ordnung wie bei der ersten Wahl. Ein in den
  Einstellungen namentlich gewählter Partner wird nur für Tod oder Schwäche ersetzt.
- **Verfügbar** ist, wen auch die erste Wahl nähme: nicht ein zweiter Tänzer und nicht dessen Partner. Mit zwei
  Tänzern in der Gruppe endete sonst die Partnerschaft alle 30 s zugunsten des Partners des anderen, und Closed
  Position wählte denselben Partner wieder (A211).
  Und nur, wer in Reichweite von Closed Position steht (30 y, Spieldaten; `TargetInfo.Range`). Dieselbe Grenze
  gilt für die Partnerwahl selbst (A223), weil nach ihr nichts mehr die Entfernung prüft: Ein unerreichbarer Partner
  ginge ans Spiel, würde abgelehnt und im nächsten Frame erneut gewählt, an der Spitze der oGCD-Reihenfolge des Tänzers
  (Schluss aus dem Code, nicht beobachtet). Ohne
  Mitglied in Reichweite bleibt der Tänzer ohne Partner, bis eines hineinkommt.
- **Zeitpunkt:** Für einen Wechsel erst, wenn Closed Position bereit ist (30 s Abklingzeit, Job-Guide) — sonst
  hätte der Tänzer bis dahin keinen Partner. Nie während eines Tanzes, damit das Finish den Partner noch
  erreicht. Ending hat 1 s Abklingzeit.
- **Was Ending dem alten Partner nimmt:** Ob Ending Standard Finish und Devilment auf dem alten Partner beendet, sagen
  die Wirktexte nicht (Ending: „Ends dance with your partner.“; Closed Position: „Effect ends upon reuse.“; Job-Guide,
  17.12.2026); unbelegt. Beendet es sie, kostet ein Wechsel direkt nach einem Standard Finish oder in Devilment den
  alten Partner seinen Bonus, und der neue hat ihn bis zum nächsten Finish nicht; ein Wechsel kurz vor dem nächsten
  Standard Step verlöre nichts. Für den Tod gilt das nicht, ein Toter trägt nichts. *Offen, mit Preis* (TODO, „Tänzer:
  Partnerwechsel gegen Standard Finish und Devilment des alten Partners“): Konstruktion: Ein Wechsel ohne Tod fällt
  kurz vor dem nächsten Standard Finish und nicht während Devilment; Preis: Bis dahin trägt ein geschwächter Partner die
  Buffs weiter, und ein stärkeres Mitglied bekommt sie später.

**Folge im Kampf:** Nach der Wiederbelebung des Partners gehen Standard Finish und Devilment an ein anderes
Gruppenmitglied, bis die Schwäche endet; danach zurück an den ersten. Ein neuer Partner erhält Standard Finish
erst mit dem nächsten Standard Finish.

## V2: Tankbuster-Marker breiter erkennen

**Erkennung breiter (A189):** Die Tankbuster-Pfade sind Präfixe: `vfx/lockon/eff/tank` (jeder Tank-Marker) und
`vfx/lockon/eff/sharelaser2tank` (jeder geteilte Tank-Laser) statt der vier Einzelpfade; dazu stehen
begegnungsspezifische Pfade aus Upstream in der Liste (`DataCenter.TankbusterPaths`). Bei den Sammeltreffern
kommen `share_1` und der Sammelmarker aus San d'Oria: The Second Walk dazu. `target_ae_s5f` aus WrathCombos
Liste bleibt draußen: Dort gilt es nur für ein Gebiet und trifft laut deren Kommentar auch Verteilmarker. Die
Pfade sind Spieldaten (Asset-Namen), kein übernommener Code.

**Negativliste (seine Vorgabe: im Spiel aufbauen, sicher speichern):** `TankbusterMarkerWatch`.
- **Beobachtung:** Jeder erkannte Marker auf einem Gruppenmitglied öffnet eine Beobachtung. Erreicht eine
  gegnerische Aktion das markierte Mitglied — Schaden jeder Höhe, auch geblockt, pariert oder von einer Barriere
  geschluckt, oder ein Treffer, den Unverwundbarkeit oder Ausweichen abwies; Auto-Attacken ausgenommen, Quelle
  anvisierbar oder unsichtbarer Helfer —, ist der Marker bestätigt. Endet die Beobachtung ohne solchen Treffer,
  ist der Pfad widerlegt und kommt auf die Liste. Die Erkennung (`UpdateTankbusterTargets`, `IsTankbusterVfxOn`)
  überspringt Pfade auf der Liste; was sie liest – `IsCastingTankVfx`, `IsTankbusterAimedAt` –, sieht sie nicht. Dieselbe Bestätigung sagt dem Tankwechsel, ob ein Treffer ein Tankbuster war
  (`RecordHit` meldet einen Marker, der nicht auf der Liste steht; Konzept 09), und sie lernt, welcher Treffer dem
  Marker folgte (`TankbusterMarkerHits`, Konzept 09, „Ein Marker ohne Wirken"). Es zählt nicht nur die Effektart
  „Damage": Sonst widerlegte ein unter Sheltron geblockter oder unter Hallowed Ground abgewiesener Tankbuster seinen
  Marker (A211).
- **Je Gebiet, nicht je Pfad:** Ein Eintrag ist Gebiet und Pfad (`DataCenter.TankbusterMarkerKey`). Derselbe Pfad
  dient in vielen Kämpfen (`tank_lockon02k1` am 23.10.2026 vor Blitzbogen, Goldene Klauen, Deftige Dachtel, Magieschock
  β und Energetische Ballung); ein Kampf, in dem
  er keinen Treffer auf dem Markierten ankündigt, nähme ihn sonst allen anderen (*Schluss, kein solcher Kampf belegt*).
  Die sechs Wechsel zwischen bestätigt und verworfen in diesen Protokollen, die A338 dafür anführte, hatten zwei
  andere Ursachen: Treffer unsichtbarer Helfer, die ungelesen blieben (A334), und die zweite Beobachtung desselben
  Markers nach seinem Treffer (nächster Punkt, A340). Einträge nur mit Pfad aus der Zeit davor treffen kein Gebiet und
  bleiben unbeachtet in der Datei; der Marker gilt dort wieder als Tankbuster, bis ein Kampf im Gebiet anderes zeigt.
- **Eine bestätigte Beobachtung bleibt, bis ihr Marker die Warteschlange verlassen hat** (A340). Die meisten Treffer
  kommen vor dem Ende der fünf Sekunden, die die Warteschlange einen Marker hält (in seinem Protokoll vom 23.10.2026
  3,1 bis 4,95 s nach der ersten Protokollzeile des Markers). Fall A340: Endete die Beobachtung mit dem Treffer, öffnete
  der noch stehende Marker im nächsten Durchlauf eine zweite, die kein weiterer Treffer bestätigte, und der Pfad kam auf die Liste. Beim nächsten
  Auftreten galt der Marker als verworfen, sein Treffer nahm ihn wieder herunter: Jeder zweite Marker eines echten
  Tankbusters bekam keine Abwehr, die nur an ihm hing (Hitzesublimierung um 17:56:58 und 17:58:46 desselben Kampfes,
  dazwischen verworfen). Wo ein anderer Treffer den Markierten im Fenster der zweiten Beobachtung erreichte oder der
  Marker die Warteschlange vor dem Treffer verließ, blieb es aus. Spätere Treffer nach dem Ende der Beobachtung zählen nicht als die des Markers (A340).
- **Selbstkorrektur statt Zählschwelle:** Die Beobachtung läuft für gelistete Pfade weiter; bestätigt sie bei einem
  späteren Auftreten desselben Markers im selben Gebiet einen Treffer, nimmt sie den Eintrag wieder heraus. Ein Eintrag
  aus einem einmaligen Fehlschlag – Phasenwechsel, abgebrochener Zauber – kostet so eine ausgelassene Abwehr beim
  nächsten Auftreten und korrigiert sich dann; deshalb genügt eine Beobachtung, und es gibt keine feste Zahl. Das gilt
  nur, wo der nächste Treffer wieder ins Fenster fällt; einen Tankbuster, dessen Treffer stets danach kommt, behandelt
  der Absatz „Grenze“ dieses Abschnitts. Ein einzelner Fehlschlag listet auch einen Marker, den Treffer im selben Gebiet
  und derselben Spielversion schon bestätigt haben; beim nächsten Auftreten bekommt der Markierte keine Abwehr, die nur
  am Marker hängt, in Savage oder Extreme ein ungeminderter Tankbuster. *Offen, mit Preis* (TODO, „Negativliste der
  Tankbuster-Marker: ein Fehlschlag listet einen bestätigten Marker“): Konstruktion: Gelistet wird ein Pfad nur,
  solange er in diesem Gebiet und dieser Spielversion nie bestätigt wurde; Preis: Hat fremder Schaden im Fenster einen
  Marker einmal bestätigt, der keinen Tankbuster ankündigt, bleibt er dort Tankbuster, und jedes Auftreten kostet eine
  überflüssige Abwehr. Ein Eintrag sperrt nur in der Spielversion, in der der Marker ohne
  Treffer blieb; aus einer früheren Version übernommen, gilt der Marker wieder als Tankbuster (`DataCenter.MarkerLockHolds`;
  Konzept 13, „Stufe 4").
- **Wann eine Beobachtung endet:** wenn der Marker die VFX-Warteschlange verlassen hat — dieselbe Warteschlange,
  aus der die Entscheidung liest — und jeder gegnerische Zauber, der lief, solange der Marker stand, geendet
  hat, plus ein GCD für das Eintreffen. Gezählt werden die anvisierbaren Gegner und die unsichtbaren Helfer, was
  diese auch wirken (`DataCenter.LongestHelperCastRemaining`), nicht nur die Gegnerliste: Sonst fiel ein Treffer, den ein
  Helfer nach dem Marker wirkte, nach einem GCD hinter das Fenster (A334). Ein zu langes Fenster lässt anderen Schaden den Marker bestätigen, er
  bleibt Tankbuster — der Fehler liegt auf der sicheren Seite. Es zählen nicht nur Zauber, die schon beim Erscheinen
  liefen: Sonst lag ein Zauber, der erst nach dem Marker begann, außerhalb des Fensters (A211). Belegter Fall
  (BossModReborn, Kam'lanaut, Princely Blow): Marker, 0,3 s später beginnt der sichtbare Cast des Bosses (8,0 s),
  der Treffer des unsichtbaren Helfers kommt 8,3 s nach dem Marker. Ein Fenster aus fünf Sekunden Warteschlange
  plus ein GCD schlösse die Beobachtung vorher, und ein echter Tankbuster würde widerlegt.
- **Ohne Urteil verworfen:** Das markierte Mitglied ist beim Ende tot oder nicht mehr in der Gruppe; der Kampf
  endet vorher.
- **Speicherung:** `TankbusterMarkerWithoutHit.json` im Konfigurationsordner, kein Download. Die frühere Datei `TankbusterMarkerFalsified.json` wird nicht gelesen: Ihre Einträge entstanden unter dem fehlerhaften Kriterium (geblockt, pariert oder abgewiesen galt als kein Treffer, A211). Ein zu Unrecht gelisteter echter Tankbuster hätte einmal keine Abwehr bekommen. Ein zu Unrecht gestrichener Eintrag kostet dagegen nur eine überflüssige Abwehr, bis er neu gelernt ist. Es gelten die Schutzwege
  aller Listen: nie geschrieben, wenn nicht geladen; atomar über eine Temporärdatei; eine unlesbare Datei wird
  beiseitegelegt statt überschrieben. Geändert wird die Liste nur im Spielthread, geschrieben wird eine dort
  gezogene Kopie, auch im Gesamtspeichern (A224). Zurücksetzen: Datei löschen („Keine Funktion ohne Bedarf").

**Grenze:** Die Warteschlange hält einen Marker auf einem Gruppenmitglied fünf Sekunden (bestehender Wert in
`MajorUpdater` für eine unbekannte Dauer). Als Dauer übernimmt sie die Restwirkzeit der Figur, auf der der Effekt
liegt, nur bei einer gegnerischen Figur, die den Angriff selbst wirkt (`Service.ActorVfxCreateDetour`), nicht beim
markierten Mitglied, dessen Zauber sein eigener ist (A334): Sonst zählte ein Marker auf einem Heiler mit 1,5 s
Restwirkzeit 1,5 s statt fünf, für die Abwehr und für diese Beobachtung. Ein Tankbuster, der später als fünf
Sekunden plus ein GCD nach dem Marker fällt und dessen Zauber weder von einem Gegner noch von einem Helfer läuft,
solange der Marker steht, würde fälschlich widerlegt und bliebe es: Sein Treffer fällt bei jedem Auftreten wieder nach
dem Fenster, und ein Treffer nach dem Fenster nimmt den Eintrag nicht heraus. Er verliert in diesem Gebiet und dieser
Spielversion bei jedem Auftreten die Abwehr, die nur am Marker hängt. Ob es solche Tankbuster gibt, ist nicht belegt.
*Offen, mit Preis* (TODO, „Negativliste der Tankbuster-Marker: ein später Tankbuster bleibt gelistet“): Konstruktion:
Für einen gelisteten Pfad hält die Beobachtung, bis ein Zauber eines Gegners oder Helfers den Markierten als einziges
Ziel trifft, längstens bis zum Kampfende, und dieser Treffer nimmt den Eintrag heraus; Preis: Ein Einzelzielzauber
anderer Herkunft auf den Markierten streicht einen zu Recht gelisteten Pfad, und das nächste Auftreten kostet eine
überflüssige Abwehr, bis die Beobachtung ihn wieder listet.

## V3: Begegnungsdaten

Keine Übernahme (A190). **Sein Auftrag:** „schauen, ob die infos aus wrath auch ingame verfügbar wären (ohne wrath, nur aus den normal
vorhandenen daten)". WrathCombos `BattleData` (WrathCombo) führt je Gebiet (Stand 25.09.2026, sechs Erweiterungen) fünf
Arten von Daten. Ergebnis je Art:

| Art | Ableitbar im Spiel? | RSR | Folge |
|---|---|---|---|
| Raidwide-Ids | **ja**, aus dem Treffer: trifft eine Aktion jedes Gruppenmitglied, ist sie eine Gruppenaktion | die Flächenliste lernt so (unter „Record enemy AoE actions"), die Schadenstabelle misst die Größe (A177, A185); dazu liefert RSR die Casts mit, die cactbot als Raidwide ansagt (`CactbotCasts.HostileCastingArea`, A620) | keine Übernahme nötig. Beleg: zwei Ids aus WrathCombos Liste für The Clyteum (48896, 48920) stehen in RSRs Liste und in seiner Schadenstabelle |
| Tankbuster-Ids | **teilweise**: ein Zauber mit Wirkzeit auf ein Gruppenmitglied, der nur dieses trifft | kuratierte Liste (`ActionLists.HostileCastingTank`), die Tankbuster-Ansagen von cactbot (`CactbotCasts.HostileCastingTank`, A620), dazu für Tanks die Regel „Zauber auf das aktuelle Ziel"; Marker (V2) | Mit Marker gelernt: Der Treffer nach einem Tankbustermarker wird je Gebiet gelernt (`TankbusterMarkerHits`, Konzept 09, „Ein Marker ohne Wirken“), der Marker sagt, dass es ein Tankbuster ist. Ohne Marker bräuchte das Lernen eine Größenschwelle für „Tankbuster"; nicht gebaut |
| zu ignorierende Raidwides (Blicke) | **teilweise**: eine gelistete Flächenaktion, die landet und niemandem Schaden zufügt | bleibt unbewertet und gilt damit als „lohnt Minderung" | Ableitbar über „landet ohne Schadenseintrag". Gegenrisiko: Eine ausweichbare Fläche, der alle ausgewichen sind, sähe genauso aus. Ein Blick steht in keinem Feld der Aktion (Konzept 13, „Raidwide oder ausweichbare Fläche", A750); nicht gebaut |
| Pausen (Blicke, Scanner) | **nein**: begegnungsspezifische Skripte (Blickrichtung, Position eines Helfers) | keine; BossModReborn deckt das im eigenen Modul | nicht übertragbar |
| Unverwundbarkeit je Begegnung | **nein** allgemein: Plattform- oder Farbzuordnung je Kampf | Statusliste `InvincibleStatus` | nicht übertragbar |

**Folge:** Keine Datenübernahme — damit entfällt auch der Lizenzhinweis. Was ableitbar ist, leitet RSR schon ab.
Raidwide und ausweichbare Fläche trennt die Form im Moment des Drückens, nicht die Aufnahme (Konzept 13, A750).

## V4: Meditate erst nach Stillstand

**Nicht gebaut (A188);** das Pausenverhalten aus Konzept 01, SAM, „Meditate in der Pause“, bleibt. **These
(WrathCombo):** Meditate erst nach einigen Sekunden Stillstand, damit es beim kurzen Anhalten zwischen zwei Bewegungen
nicht abbricht.

Wirktext (Job-Guide, 28.09.2026): Meditate, 60 s Abklingzeit, „Gradually increases your Kenki Gauge", 15 s, im
Kampf dazu bis zu 3 Stapel Meditation; außerhalb des Kampfs füllt es kein Kenki („Kenki Gauge not affected when used
outside battle“, Wirktext, xivapi Action 7497, 17.12.2026); endet bei jeder anderen Aktion und bei Bewegung, auch beim Drehen; löst
die Abklingzeit der Waffenfertigkeiten aus und ist während ihr nicht nutzbar. Wie viel Kenki je Takt und wie oft,
nennen Wirktext und Spieldaten (Status 1231 „Storing Kenki.") nicht; das consolegameswiki, „Meditate"
(Gemeinschaftsquelle, 02.10.2026): „10 Kenki is generated every tick (3 seconds), for a total of 50 Kenki if
Meditate lasts its entire duration".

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

## V6: Kerachole über Sacred Soil

**Offen, nicht gebaut:** Kerachole fällt, wenn die Abwehr- oder Heilregel es verlangt, auch über einer
liegenden Sacred Soil. **These (WrathCombo):** Der Weise legt Kerachole nicht, solange Sacred Soil eines
Gelehrten liegt; die Gruppenminderung zweier Heiler verteilt sich so auf zwei Treffer.

Wirktexte (Job-Guide, 28.09.2026): Kerachole 30 s Abklingzeit, −10 % für den Weisen und alle in 30 y, 15 s, dazu
Regen 100 Potenz und 7 % MP, kostet 1 Addersgall; nicht stapelbar nur mit Taurochole. Sacred Soil 30 s, eine
Fläche mit 15 y Radius, in der Gruppenmitglieder 90 % des Schadens erleiden, 15 s, dazu Regen. Addersgall: ein
Stapel alle 20 s, höchstens 3. Beide sind verschiedene Status und stapeln: zusammen −19 %.

**Die These ist ein Fall der Heilerregel, keine Sonderregel des Weisen** („Universell zuerst“, Stufe „Heiler“). Ob
eine gemessene fremde Gruppenminderung anderer Familie – Sacred Soil des Gelehrten, Kerachole des Weisen, in beide
Richtungen und für jeden Heiler – die eigene Streckung auslöst wie eine eigene, ist offen (Konzept 08, „Was die Sperren
im Spiel bewirken“, Zusammenspiel mit anderen Klassen; TODO „Streckung: fremde Gruppenminderung anderer Familie“),
ebenso, ob Gelehrter und Weiser überhaupt strecken (Konzept 08, „Die Stufen“; TODO „Streckung: Gelehrter und Weiser“).
Ohne beides fallen in einer Gruppe mit zwei Heilern beide Minderungen auf den ersten Raidwide, gegen seine Vorgabe
„Strecken statt stapeln“ (Konzept 08). Beispiel: zwei Raidwides mehr als 15 s und weniger als 30 s auseinander; der
erste bekommt −19 %, der zweite von beiden Heilern nichts; gestreckt bekäme jeder −10 %. Ist der zweite der größere,
steht er ungemindert.

Was eine Lösung beachten muss:
- **Die Fläche deckt nicht dieselben Mitglieder.** Sacred Soil wirkt nur auf den, der darin steht; Kerachole auf
  alle in 30 y um den Weisen. Gemessen wird deshalb die Minderung auf den Mitgliedern, nicht die liegende Fläche.
- **Das Zurückhalten kostet wenig.** Es verschiebt Regen und MP-Rückgabe von Kerachole um bis zu 15 s. Addersgall läuft
  dabei nicht über: Bei drei Stapeln fällt Druochole vor dem nächsten (Konzept 01, SGE,
  „Druochole vor der vierten Ladung Addersgall“).
- **Es hängt nicht am Verhalten des Gelehrten.** Zurückgehaltenes Kerachole liegt sicher auf dem nächsten Treffer, gleich
  was der Gelehrte tut; von ihm hängt nur ab, ob dieser Treffer zusätzlich Sacred Soil bekommt. Die Entscheidung liest
  einen gemessenen Zustand.
- **Der Preis der Streckung** (Konzept 08): Liegt die fremde Minderung nur kurz, kommt die eigene einen Treffer zu spät,
  den die Schranke nicht fängt.

Die Schranke der Minderung (Konzept 13) beantwortet nur einen Teil: Ein als klein gemessener Treffer löst die Abwehr
nicht aus (die Größe misst die Schadenstabelle, A185); zwei große Treffer kurz hintereinander trennt sie nicht.

## Nicht übernommen, mit Grund

- **Heilziel-Wahl nach Rangfolge von Zielarten** (Mouseover, Fokus, niedrigste Gesundheit): RSRs Wahl
  nach Gefährdungsklasse und vorausberechneter Gesundheit (Konzept 07) misst mehr.
- **Staffelung der Raidwide-Antworten nach mittlerer Gruppengesundheit** (1/2/3 Antworten ab 60/30 %):
  feste Schwellen; RSR entscheidet über Gefährdungsklasse und Streckung (Konzept 08).
- **Burst-Erkennung über Zahl der Gruppenbuffs mit Ausnahme bei Schwäche** (WrathCombo: `InGoodBurstPhase`):
  Wartet der eigene Burst auf die Buffs der anderen, setzt er voraus, dass sie kommen; driften sie, fällt er
  außerhalb seines Zwei-Minuten-Takts, und die eigenen Abklingzeiten laufen in der Wartezeit leer. RSR setzt den Burst
  über die Burstfenster der Jobs selbst; das Verhalten anderer Spieler ist eine Annahme, kein tragender Grund
  (CLAUDE.md, „Maßstab: das Spielgeschehen“).
- **„Protection"-Einstellungen** (Doppeldruck-Schutz für Meikyo, Enshroud usw.): betreffen Knopfdruck
  von Hand; RSR verhindert das über `StatusProvide`.
