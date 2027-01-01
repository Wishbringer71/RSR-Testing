# 21 · Crucible of the Unbroken

**Leitfrage:** Wie spielt der Beastmaster die Bretter des Crucible – Kader, Hörner, Wege, Läden, Schätze, Lager,
Gegenstände und den Endkampf?

Nur der Beastmaster kämpft im Crucible. Die Regeln des Jobs, auf denen dieses Konzept aufbaut – die Hörner nach Lage (B0
bis B5), Final Sting und das Halten der Hörner (R1) –, stehen in `01-jobs.md`, Abschnitt „BST"; dort unter „Tanken“ auch
die Wirktexte von Snarl und Challenge, ihre Regeln im Crucible trägt K9; die Zielart ohne Tank und Heiler steht in
`03-universal.md`, „Zielart ohne Tank und Heiler“. Ordnung der Konzepte: `20-concept-order.md`.

## Crucible of the Unbroken: Bretter und Kämpfe

Sein Auftrag vom 05.11.2026 (A532): „alle bretter von crucible researchen, analysiere, strategien entwickeln. konzept bauen. im vollen kritischen loop";
dazu sein Beispiel als Vorschlag (K2) und seine Fragen, ob RSR im Brett Begleiter wählen und Gegenstände einsetzen kann.

### Quellen

Gelesen am 05.11.2026: Spielblätter über xivapi v2 mit dem Schema exdschema@2:rev:a1e24a0c (`XBMContent`,
`XBMContentBattle`, `XBMBattleDetail` mit einer Unterzeile je Gegner: Name, Schwäche, Werte, Zustandsresistenz über
`BNpcResist`, zwei Aktionen; `XBMPet`, `Pet.Abilities`, `XBMItem`, `XBMContentCamp`), en und de mit Zeilen-Id;
BossModReborn 577675d (31.10.2026), Module aller fünf Bretter; consolegameswiki „Crucible of the Unbroken" und
„First Board of the Unbroken"; BeastHelper be40a1e (26.10.2026, AGPL, nur gelesen) und FFXIVClientStructs b69073a
(02.11.2026), beide Werkzeugquellen; sein Mitschnitt vom 04.11.2026.

### Regeln des Spiels, die eine Strategie tragen

- Fünf Bretter (`XBMContent`): erstes Stufe 30, Rang 5, Kader 10; zweites 40, 10, 12; drittes 50, 15, 14; Erstes
  Meisterbrett 50, 20, 12; Zweites Meisterbrett 50, 25, 15. Ein Brett ist ein Weg aus Feldern mit Abzweigungen: Kampf,
  Elite, Endgegner, Campsite, Laden, Schatz, Zufall (Wiki).
- Den Kader wählst du vor dem Betreten; je Kampf gehen drei auf die Hörner, einer ist draußen. Die Belegung gilt je
  Kampf und wird vor ihm gesetzt (Wiki; seit 7.57 automatisch nur bei höchstens drei im Team).
- *Seit 7.58* (Patchnotes vom 10.11.2026, Lodestone):
  - Beim Verlassen des Crucible stellt das Spiel die Hornbelegung von davor wieder her. Draußen setzt B5 (Konzept 01)
    sie vor dem nächsten Kampf.
  - Die Empfehlung des Spiels im Teamfenster behält schon gewählte Begleiter und füllt nur freie Plätze.
  - Das Teamfenster zeigt den synchronisierten und den ursprünglichen Rang und sortiert nach dem ursprünglichen. RSR
    liest den synchronisierten (`GetSyncedRank`, `IsPetOverSyncedRank`, K7).
- Keine natürliche LP-Regeneration, für dich und die Begleiter (Wiki); deine LP bleiben von Kampf zu Kampf stehen
  (gemessen 04.11.2026). Normale Heiltränke sind gesperrt, nur Brett-Gegenstände und Essen.
- Campsite: Du ruhst mit so vielen Begleitern, wie das Lager nimmt, je Lager einem bis vier
  (`XBMContentCamp.FamiliarRecoverCount`); die Heilung teilt sich nach dem Wiki zum ersten Brett
  „allein 90 %, mit einem je 45 %, mit zweien je 30 %", die Hauptseite sagt, du heilst immer selbst. Gemessen einmal
  (04.11.2026, 19:44–19:47): +30 % deiner LP. Ein gefallener Begleiter wird dort nicht geheilt.
- Fällst du, ist der Lauf verloren, außer eine Bestien-Lebensfeder, ein Opferring oder Sand der Zeit greift. Fällt
  ein Begleiter, fehlt er bis zum Horn der Rückkehr.
- Vermeidbare Flächen legen dem Getroffenen meist Verwundbarkeit oder Schadensminderung auf. Hält dein Begleiter die
  Feindseligkeit und trifft dich eine, nehmen ihr Schaden und ihre Schwächung ihn statt deiner; steht er selbst in
  einer, nimmt er nichts, gleich wer die Feindseligkeit hält. Unvermeidbare Flächen (Streu- und Sammelmarker, Flächen
  als Autoangriff, Tankbuster mit Fläche) treffen euch beide; hält er durch Zähnefletschen die Feindseligkeit und stehst
  du mit in der Fläche, nimmt er den doppelten Schaden (consolegameswiki, Seite Crucible of the Unbroken,
  Abschnitt zu vermeidbaren und unvermeidbaren Flächen, wörtlich gelesen 17.12. und 31.12.2026; Gemeinschaftsquelle).
  Dass das Spiel die Schwächung so umlenkt und den Schaden verdoppelt, zeigen seine Mitschnitte nicht (K9, „Mechanik“,
  Punkt 4): unbelegt.
- Jeder Gegner trägt eine Schwäche aus neun Arten (Hieb, Stich, Schlag, Feuer, Eis, Wasser, Wind, Erde, Blitz) oder
  keine, dazu Anfälligkeiten für Zustände (`BNpcResist`). Wie viel mehr Schaden eine Schwäche bringt, nennt keine
  Quelle; gemessen sind rund +27 % (*K1, Zuschlag gemessen*).
- Punkte (Wiki, Spieldaten): Zuschläge für keine Gegenstände, keine Rast, keine Schwächung, kleine Teams, gefallene
  oder keine gefallenen Begleiter, volle LP am Ende. Sie stehen teils gegen deine Sicherheit. RSR wiegt jeden Bonus, den
  eine Handlung verwirkt, gegen ihren Sicherheitsgewinn (K15): Schutz, wo der Schaden wahrscheinlich ist, kein Schutz,
  der ohne Gefahr Punkte kostet.
  - *Sein Hinweis (11.11.2026):* „jedes brett hat nach dem endboss eine bewertung aufgrund von punkten, die man durch das
    verhalten dort sammelt. die ausbeute ist nicht optimal." Dazu: „bei den brettern gibt es punktebonis wenn man
    gewisse dinge macht oder sein lässt. nicht campt, nicht isst, weniger begleiter mitnimmt etc. recherchiere dazu".
    Gebaut in K15 (A689 bis A691, A695, A697) und K7 (Teamgröße A698); die Punkte je Rest-LP sind gemessen (K15, „Am Ende des Endkampfs“).
  - *Was die Wertung bringt* (consolegameswiki, eorzeantavern, abgerufen 11.11.2026): Reste (faded und bright Remnants
    of Resilience) und Begleiter-EP anteilig zur Punktzahl, dazu Beastmaster-EP; neun Ränge von Apprentice bis
    Legendary. Die Schwelle für Legendary ist je Brett verschieden; sicher reichen 17.875 Punkte auf den drei
    Unbroken-Brettern und 18.766 auf den Meisterbrettern, gesehen wurde Legendary auf Brett 1 ab 17.500, auf Brett 2 ab
    17.512, auf Brett 3 ab 17.875 (consolegameswiki und die dort verlinkte Tabelle, wörtlich gelesen 31.12.2026). Die
    Saisonwertung (seit 7.57) zählt nur Läufe im dritten Grad mit „Participate in rankings". Wie viele Reste je Punkt,
    nennt keine Quelle (unbelegt).
  - *Grundpunkte* (consolegameswiki): je Gegnerfeld 250, je Elitefeld 800 (seit 7.57, vorher 625), Endgegner 1.000,
    Abschluss bis 5.000 (voll außer bei einem verlorenen Lauf), dazu die verbleibenden HP des Spielers absolut, nicht
    als Anteil.
  - *Boni* (beide Quellen gleich, wo nicht anders vermerkt; die Spieldaten `XBMContent.BonusPoints` bestätigen jeden
    Wert und entscheiden die beiden Abweichungen: Völlerei 1.500, Universalgenie 150/300/450; Wettrüsten,
    Sammelleidenschaft, Völlerei, Talerregen und Universalgenie vergibt Brett 1 nicht, A695): kein Begleiter gefallen
    1.000 (sonst je nach Zahl der Gefallenen 750, 500, 250); Team aus 6–7 Begleitern 1.250, aus 4–5 2.500, aus 1–3
    4.250; Spieler am Ende bei voller HP 250; alle Begleiter am Ende bei voller HP 1.000; keine Verwundbarkeit oder
    Schadensminderung erlitten 1.250; keine Ausrüstung erworben 750, zehn Teile gehalten 500 (nicht Brett 1); kein
    Gegenstand benutzt 750, zehn gehalten 1.000 (nicht Brett 1); nicht gefüttert 750, mindestens 20-mal gefüttert 1.500
    (nur drittes Brett und zweites Meisterbrett); keine Marken ausgegeben 500, mindestens 2.000 gehalten 500 (nicht
    Brett 1); nicht gerastet 1.000 (seit 7.57, vorher 375); Team nur aus einer Gattung 750; erster, zweiter, dritter
    Grad 4.000, 6.250, 9.000; Universalgenie 5-, 10-, 15-mal 150, 300, 450 (nur zweites Meisterbrett). Die abweichenden
    Werte einer Quelle (Völlerei 750, Universalgenie 250/500/750) stehen im Blatt nur in der Vorlagezeile 0, die zu
    keinem Brett gehört (xivapi v2, `XBMContent.BonusPoints`, 18.12.2026).
  - *Was RSR davon bewegt:* Rast (K10), Futter (K10), Kauf und Schatz (K13), Gegenstände (K8), Weg (Gegner- und
    Elitefelder bringen Punkte, Schatz und Lager keine), Teamvorschlag und Hornwahl (K7, K14: Teamgröße, Gattung),
    das Überleben und die HP der Begleiter und des Spielers am Ende. Nicht: die Grade (seine Wahl beim Betreten).

### Die Bretter

Aus `XBMContentBattle` und `XBMBattleDetail`; Schwäche in Klammern, deutsche Namen aus den Blättern.
- *Erstes Brett:* Knochen-Ritter und -Bischof (Schlag; der Ritter wehrt mit Forward Guard Angriffe von vorn ab, nicht
  die der Begleiter, Ossify unterbrechbar); Erzdämonen-Ebenbild (Blitz); Pisco-Dämonen-Ebenbild (Hieb; anfällig für
  Gift und Gewicht); Terrormilben- und Schattenmilben-Ebenbild (Eis; Tankbuster mit Gift); Oger-Ebenbild (Wind) mit
  Irrlicht- und Riesen-Irrlicht-Ebenbild (Wasser; anfällig für Fessel und Gewicht). Endgegner Seelenlose (Pas de Seul,
  Stich): ruft nach 45 bis 50 s (sein Lauf vom 04.11.2026: 45 s nach Kampfbeginn, K2; sein Mitschnitt vom 07.11.2026: in
  drei Läufen 48 bis 50 s nach dem ersten Treffer; die beiden Bezugspunkte sind nicht abgeglichen) eine
  Sukkubus-Magierin und zwei -Ritterinnen (Feuer; die Magierin stärkt ihn mit
  Fanaticism, 9 s Wirkzeit, anfällig für Unterbrechen).
- *Zweites Brett:* Manticore (Wind; Tankbuster); Taurus (Stich), ruft Ahriman (Eis; Blick mit Verhängnis); Wyvern
  (Blitz); Leerenmagus (Erde) mit Zombie (Eis); Älterer und Jüngerer Taurus (Feuer; der Jüngere stärkt); Dämon (Hieb),
  Böse Waffe (Eis), Eufel (Erde). Endgegner Losfrox Tintenklecks (Schlag) mit Töffelchen (Wasser).
- *Drittes Brett:* Kavalier (Feuer) mit Knochen-Bischof (Schlag); Ymir (Eis) mit Sahagin (Schlag, Dreadwash
  unterbrechbar); Montisaurus (Erde) mit Hahn und Henne (Schlag); Catblepus (Wind; Blick mit Versteinerung); Lakhamu
  (Wasser) mit Golem (Wasser, stärkt); Sirene (Stich, ruft Gegner; greift seit 7.58 während Unmooring Melody nicht mehr
  an) mit schlurfendem und kriechendem Ebenbild (Feuer);
  Kämpfer, Kaktor, Blütenkaktor (heilt), Soldat (Blitz) und Wächter (Eis, deckt andere). Endgegner Guttler (keine) mit
  Thanatos (Blitz).
- *Erstes Meisterbrett:* Strix (Stich; Federn als Adds); Morbol, Keimling, Ochu (Hieb) mit Aasbrühe (Eis); Titanenwurz
  (Wind) mit Falkenkönigin (Schlag); Frostdrache und Eis-Exergon (Feuer); Gargoyle (keine; Tankbuster); Administrator,
  Käfer, Fußsoldat, Brummonaut, Drohne (Blitz; Confound unterbrechbar) mit Kobra (Stich); Golem (Wasser); Baumschrat,
  Schnecke, Schössling (Schlag) mit Schaudermilbe und Biloko (Eis; Biloko heilt mit Wasserheilung, Aktion 48782); Progenitrix, Granate, Bomber (Wind)
  mit Snoll (Feuer) und Pyrobolos (Wasser). Endgegner Borgny Giftschleuder (Erde) mit vergiftender Substanz (Wasser).
- *Zweites Meisterbrett:* Flauros und Blitz-Exergon (Erde); Gedankenschinder (Hieb) mit Fliegerpilz (Wasser);
  Butzemann (Eis) mit Glotzauge und Bomber (Wind; Blick mit Versteinerung) und Licht-Exergon (keine); Atomos (Schlag)
  mit Gremlins und Vodoriga (Stich), Pudding (Wind), Creme (Blitz), Fran (Erde), Bedrohlicher Dahak (Eis); Drakon
  (Wind) mit Dornmull (Feuer), Abaddon (Wasser), Morpho (Schlag); Durga (Feuer, ruft Gegner) mit Drehturm (Schlag);
  Medusa (Stich, ruft Gegner) mit Lamia (Stich, Raise unterbrechbar) und Zyklop (keine); Chimära (Wasser); Sphinx
  (Hieb; Rätsel); Gigantis und Zyklop (keine) mit erstarrtem Blitz (Erde) und Zunder (Wind); Moogle-Kampf (Blitz,
  Schlag, Wasser; Heiler und Stärker); Behemoth (Erde) mit Riese (Blitz) und Blitz-Exergon (Erde); Königs-Ahriman-Ebenbild (Eis)
  mit Hapalit (Wind) und Trübauge (Eis). Endgegner Lauda Spruchspalterin (keine) mit Thanatos (Blitz).
- Häufigste Schwächen: erstes Brett gleich verteilt; zweites Eis; drittes Blitz und Schlag; Erstes Meisterbrett Blitz,
  Wind, Schlag; Zweites Meisterbrett Schlag, Blitz, Erde, Wind.

### Schadensarten der Begleiter

Aus `Pet.Abilities`: Aspekt und Angriffsart der Dressur D und des Entfesselns E, Pet-Zeilen 47–97, deutsch.Hieb Cu Sith
(D, E), Puk (E), Mantis (D), Dullahan (D); Stich Schaudermilbe, Vespula (D, E), Kaktor, Kolibri (D, E), Treiberameise,
Morbol, Kobra, Hydra, Karlabos (D); Schlag Schaf, Opo-Opo, Mandragora, Büffel, Goobbue, Montisaurus (D), Spriggan,
Karpfenkröte (E); Feuer Baumhörnchen, Puk, Spriggan, Drakon, Chimäre (D), Raptor, Behemoth (E); Eis Ziz, Uragnit,
Karpfenkröte, Raptor, Eisgolem (D), Chimäre (E); Wasser Pugil, Megalokrabbe, Krabbe, Apkallu, Salamander (D),
Megalokrabbe, Apkallu, Karlabos (E); Wind Kapgeier, Fliegenfalle, Geist, Kleinlibelle, Rafflesia (D), Kapgeier,
Baumschrat, Montisaurus (E); Erde Dodo, Golem, Riesenwurm, Baumschrat, Verrottende Goobbue (D), Golem, Riesenwurm (E);
Blitz Kobalos, Gespenst, Adaman-Taimai, Coeurl, Behemoth (D), Coeurl (E). Unterbrechen setzen Kobalos, Dullahan, Golem,
Spriggan und Eisgolem (`XBMPet.InflictsInterrupt`).

## Anforderungen und tragende Annahmen

Die Regeln des Crucible greifen ins Spielgeschehen ein: Sie wählen Kader und Hörner, setzen Gegenstände ein, kaufen,
rasten und weisen den Weg. Hier stehen seine Vorgaben zu ihnen, je mit dem Kriterium, an dem sie erfüllt sind, der
Konzeptstelle, die sie trägt (dahinter der Bezeichner, der sie baut), dem Archiveintrag, der seine Angabe festhält, und
dem Weg, auf dem ein Upload sie prüft. Über allen steht seine Spielweise: Sicherheit vor Schaden, gewichtet mit der
Wahrscheinlichkeit des Schadens (CLAUDE.md, „Spielweise“); ein Bonus wiegt gegen sie nach K15, *Grundsatz*. Die
Feindseligkeit führt ihre Anforderungen und Annahmen in K9 (*Anforderungen*, *Tragende Annahmen*), weil ihre Stellen
die nummerierten Punkte dort sind. Die Nummern Z1 bis Z30 sind feste Namen, auf die Konzept und Code verweisen; neue
Zeilen bekommen die nächste freie.

### Anforderungen je Träger

*Kader, Ziel des Laufs und Start (K7):*

| # | Seine Angabe | Kriterium | Stelle | Beleg | Messweg |
|---|---|---|---|---|---|
| Z1 | „einen von drei buttons auswählen, und begleiterauswahl basiert darauf" (Vorschlag, 14.11.) | drei Ziele im Kaderfenster | K7, *Ziel des Laufs*; `CrucibleTeamWindow`, `CrucibleGoal` | A804 | Spur „crucible team: goal …": das gespielte Ziel; ist das gewählte hier nicht angeboten, nennt die Zeile es am Ende (A1031) |
| Z2 | „beim leveln werden alle plätze mit begleitern unter dem levelcap aufgefüllt" (14.11.) | unter Level jeder Platz an einen Begleiter mit echtem Rang unter der Levelgrenze (A822), solange es sie gibt | K7, *Leveln*; `LevelTeam` | A804 | Spur: Rang und „levels" je Begleiter |
| Z3 | „wenn nicht genug … unter levelcap …, wird geprüft, ob das erfolgreiche bestehen des brettes gefährdet ist, dann mit den niedrigsten begleitern über cap auffüllen, bis keine gefährdung mehr" (14.11.) | fehlen Begleiter unter der Levelgrenze, füllen die rangniedrigsten ab ihr nur, solange der Kader gefährdet ist | K7, *Tausch gegen Gefährdung*; `LevelTeam`, `TeamEndangered` | A804 | Fensterhinweis „… at or above it fill places … - against danger: …“ |
| Z4 | „die niedrigsten begleiter vorrang, ausser wichtige gründe … nur, wenn sonst das erfolgreiche bewältigen des brettes in frage gestellt ist"; „also die summe aller niedrigen begleiter" (14.11.) | einziger Grund gegen einen niedrigen ist die Gefährdung, gemessen am ganzen Kader | K7, *Tausch gegen Gefährdung*; `TeamEndangered` | A804 | wie Z3 |
| Z5 | „bei der auswahl sicheres bestehen, werden auch immer die niedrigsten begleiter ausgewählt, solange das bestehen sicher ist" (14.11.) | Safe win: die niedrigsten, die noch leveln, auf jedem Platz, den der Kader für Sicherheit und Punkte nicht braucht, solange er nachweislich sicher bleibt (eingegrenzt durch Z28) | K7, *Geltender Stand, Safe win*; `RecommendCrucibleTeam` (Safe win) | A804 | Fensterhinweis „{n} stronger in place of low ones" |
| Z6 | „beim ziel maximalen bonus werden die besten begleiter ausgewählt, so dass am wenigsten begleiter genommen werden müssen, um das brett zu bestehen" (14.11.) | Score: die Stärksten; kleiner als voll nur, wo die gemessenen Verluste es tragen und die kleinere Größe Punkte bringt (Z26) | K7, *Geltender Stand, Score*; `ScoreTeam`, `SizeReason` | A804 | Spur „crucible team: size - Score: … the {n} strongest …“ |
| Z8 | „du hast zu schauen, wie und ob safe win regeln in den anderen aufgehen können" (14.11.) | keine Regel nur für ein Ziel, wo eine gemeinsame trägt | K7, *Was aufging (Z8)* | A806 | – |
| Z9 | vorher: „reihum", „nie soweit reduzieren, dass große gefahr besteht … oder dass diese durch essen gebufft werden müssen" (14.11.) | unter gleichem Rang zuerst, wer im letzten Lauf fehlte; keine Größe, die gefährdet ist | K7, *Leveln*; `ChooseTeam`, `LastRunTeam` | A796 | Spur der angeforderten Kader |
| Z16 | „ziel ist es optimal den gesamten kader zu leveln" und „möglichst gleichmäßig auf die nächsten bretter vorzubereiten"; „alle unter obergrenze des aktuellen brettes. lieber 12 begleiter halbe erfahrung als 6 begleiter volle erfahrung" (19.11.) | unter Level jeder Begleiter unter der Levelgrenze, die niedrigsten zuerst, ohne Verkleinern; ohne solche hier das nächste Brett mit Nachzüglern genannt | K7, *Zusammengeführt*; `LevelTeam`, `LevelsElsewhere` | A899 | Spur „crucible team: …“ mit dem Grund „Level is not offered: no familiar of known rank stands below …“ |
| Z26 | „ziel ist es, legendär und besser zu erreichen. score soll darauf hinarbeiten“ (Vorgabe, 13.12.) | unter Score der Kader mit den meisten Punkten, den die gemessenen Verluste tragen: verkleinert nur auf eine Größe, die Punkte bringt, und dort die größte – die Rollen, dann die Stärksten nach LP auf dem Kampfrang (A807), jede nicht getroffene Schwäche mit ihrer Verlängerung gerechnet; in voller Größe nach Kampfrang und Schwäche, gegen gemessene Gefahr der Tausch nach LP | K7, *Geltender Stand, Score*; `ScoreTeam`, `BestTeams` (je Größe), `ChooseTeam` (volle Größe) | A1059, A1758 | Spur „crucible team: size - …“ mit dem Grund „Score: …“ |
| Z27 | „safewin soll im gegenzug zu leveling nur dann zu levelnde begleiter hinzufügen, wenn es dennoch safe ist“ (Präzisierung von Z5, 13.12.) | Safe win nimmt einen Begleiter, der levelt, nur, solange der Kader nicht gefährdet ist; gemessen gefährdet oder ungemessen tritt an seine Stelle ein stärkerer | K7, *Nachzügler (Z27)*; `RecommendCrucibleTeam` (Safe win), `Strengthen` | A1059 | Spur „crucible team: size - …“ mit dem Grund „Safe win: …“ |
| Z28 | „Safewin soll einen sicheren Sieg gewährleisten bei dabei bestmöglichen Score“ (Präzisierung von Z5 und Z27, 13.12.) | Safe win in dieser Ordnung: gemessen sicher (ungemessen zählt als gefährdet), dann die meisten Punkte, dann Nachzügler. Den Kader für die Punkte wählt Safe win wie Score (Größe nach Punkten), aber nur, wo er gemessen nicht gefährdet ist; Begleiter unter der Levelgrenze nehmen danach nur Plätze außerhalb des Kerns und der kleinsten tragenden Zahl ein, je einer nur, solange der Kader gemessen nicht gefährdet bleibt | K7, *Geltender Stand, Safe win*; `RecommendCrucibleTeam` (Safe win), `ScoreTeam`, `AddLaggers` | A1060 | Spur „crucible team: size - …“ mit dem Grund „Safe win: …“ |
| Z29 | „Score soll durchaus ein gewisses Risiko haben, aber eine Gewinnchance über 50%, Ziel: dabei höchstmöglichen Score, Ziel legendary“ (Präzisierung von Z26, 13.12.) | Score wählt unter den Größen, die mehr als die Hälfte der gezählten Läufe des Bretts gewonnen hätten (gemessen mit Ausgang, sonst Wiedergabe ohne Sturz und ohne Rast; nach einem verlorenen Lauf in dieser Größe nur gemessene), die mit den meisten Punkten bei gewonnenem Lauf; ohne zwei gezählte Läufe die Hüllkurve mit Reserve | K7, *Score mit Risiko (Z29)*; `RiskSize`, `RunChance`, `CrucibleBoard.FamiliarRunsOf` | A1062 | Spur „crucible team: size - …“ mit dem Grund „Score: … would have won … of … runs counted on this board“, „crucible board N: run recorded - …“ |
| Z31 | „wenn im brett alle begleiter über der maximalstufe des brettes sind, dann leveln nicht mehr anbieten" (Vorgabe, 15.11.) | Level steht nur zur Wahl, solange ein Begleiter mit bekanntem Rang unter der Levelgrenze steht; sonst spielt RSR Safe win und nennt das nächste Brett mit Nachzüglern | K7, *Angebotene Ziele (A821)*, „Level“ | A821 | Spur „crucible team: …“ mit dem Grund „Level is not offered: no familiar of known rank stands below …“ |
| Z32 | „umgekehrt, wenn im brett kein begleiter auf maximalstufe ist, dann bonus nur anzeigen, wenn absolut sicher, dass dieser auch sicher erreicht werden kann" (Vorgabe, 15.11.) | ohne Begleiter am Cap wählt Score nur unter gemessen ungefährdeten Größen und steht nur zur Wahl, wenn sein Kader gemessen ungefährdet ist; sonst spielt RSR Safe win | K7, *Angebotene Ziele (A821)*, „Score“; `TeamEndangered` | A821 | Fenster: das gespielte Ziel und warum seine Wahl fehlt; Spur „crucible team: goal …" |
| Z33 | „level auch noch, wenn begleiter unterhalb des mindestlevels des darauffolgenden brettes, ausser es gibt keine bretter mehr" (Nachtrag, 15.11.) | die Levelgrenze ist der Cap des Bretts, oder der Mindestrang des nächsten Bretts, wenn der höher liegt | K7, *Angebotene Ziele (A821)*, „Level“; `LevelLimit` | A822 | Spur „crucible team: goal … - requested … levels“ |
| Z34 | „wenn am anfang des brettes die auswahl der begleiter mit den vorgeschlagenen übereinstimmt, dann nicht apply anzeigen, sondern start/spielen und bei pressen des buttons dann das brett starten." (Vorgabe, 15.11.) | stimmt der Kader und steht die Brettwahl offen, heißt der Knopf „Start“ und löst nur den Knopf aus, an dem das Spiel das gemessene Ereignis hinterlegt hat; „Beginnen“ einmal und nur nach dem eigenen Start; nach einem Fehlschlag kein „Start“ mehr in dieser Sitzung | K7, *Kader stimmt: Start statt Apply (A821)* | A821, A897 | Spur „crucible start: …" |
| Z35 | seine Frage, ob RSR „auf wunsch begleiter auswählen" kann; das Spielerlebnis vor der Schwierigkeit der Umsetzung (Vorgabe, 05.11.) | RSR empfiehlt den Kader im Teamfenster und setzt ihn nur auf Knopfdruck; nie ungefragt | K7, *Ergebnis*; „K7: Kader auf Wunsch“ | A533 | Spur „crucible team: goal … - requested …“ |

*Im Brett unter jedem Ziel: Sicherheit, dann Punkte (K15):*

| # | Seine Angabe | Kriterium | Stelle | Beleg | Messweg |
|---|---|---|---|---|---|
| Z7 | „alle anderen regeln zum kauf, equipment, verbrauchsgegenständenutzung richten sich danach immer sicher zu sein und die hochmöglichste bonuszahl zu bekommen" (14.11.) | im Brett unter jedem Ziel: sicher, dann Bonus | K15, *Grundsatz*; K8, K10, K13 | A806 | Spur „crucible score: …" |
| Z11 | „viele verbrauchsgegenstände ungenutzt, obwohl du sie extra zum kauf vorgeschlagen hast“ (15.11.) | ohne Gegenstandsbonus geht ein Schutzgegenstand in einem geplanten Kampf, sobald ein Gegner ihn angreift | K15, *Haushalt bis zum Endkampf*; K8, Schritt 6; `ProtectionPlanned` | A829 | Spur „crucible item: fight … is a planned fight“ |
| Z12 | Z7, „die hochmöglichste bonuszahl“ (meine Ableitung: Talerregen fehlte) | der Laden hält die Marken für Talerregen, solange der Weg getragen ist | K15, *Haushalt bis zum Endkampf*; `TokensToKeep`, `RankOffers(keep)` | A829 | Spur „crucible score: shop keeps … for Talerregen“ |
| Z14 | „je besser die begleiter im brett werden, desto geringer ist doch die gefahr“ (Hinweis, 15.11.) | die Gefahr folgt den gemessenen Lasten je Kampf und Rang (A729); keine unbelegte Annahme in einer Rechnung, die Schutz zurückhält | K15, *Woran ein leichtes Brett feststeht*; `NetLoad`, `DipLoad`, `CarriesToFinal` | A830 | Spur „crucible fight …: net loss …“ je Rang |
| Z36 | „sobald feststeht, dass das aktuelle brett einfach zu lösen ist, können weniger begleiter mitgenommen werden, kann auf essen verzichtet werden, kann auf campen verzichtet werden" (Auftrag, 11.11.) | Rast und Futter entfallen für einen Bonus nur, wenn der Test des Wegs ihn ohne sie trägt und der schwächste Endkampfheiler einen Einsatz übersteht | K15, *Woran ein leichtes Brett feststeht*, *Der Test* | A706 | Spur „crucible score: …" |
| Z37 | seine Meldungen vom 11.11.2026: die Ausbeute an Punkten sei nicht optimal, die Punkteboni zu recherchieren | ein noch erhaltener Bonus wiegt gegen den Sicherheitsgewinn der Handlung, die ihn verwirkt; sie geht, wo der Lauf ohne sie nicht sicher ist | K15, *Grundsatz* | A687, A689 | Spur „crucible score: …"; Bonuszeile der Wertung |

*Hörner im Kampf und über das Brett (K2, K3, K6, K11, K16):*

| # | Seine Angabe | Kriterium | Stelle | Beleg | Messweg |
|---|---|---|---|---|---|
| Z38 | sein Beispiel (Vorschlag, 05.11.): beim Endgegner des ersten Bretts den Feuer-Begleiter für die feuerschwachen Adds rufen | ein bereiter Begleiter, der nur die Schwäche später erscheinender Gegner trifft, wartet auf sie, solange ein anderes, nicht gehaltenes Horn bereit ist | K2; „K1 bis K3 zur Laufzeit: Daten des Bretts und K2“ | A532, A581 | Mitschnitt: Ruf des gehaltenen Begleiters nach dem Erscheinen der Gegner (Fall 04.11.2026, 19:48) |
| Z39 | „entscheidung, wer angegriffen werden soll nach analyse des größten nutzens für das gesamte spielfeld und darüber hinaus für das gesammte brett" (Vorgabe, 05.11.) | zuerst der Gegner mit der größten Gefahr je Sekunde, geteilt durch die Zeit bis zu seinem Fall | K3, *Was gilt*; `EnemyDanger` | A536 | Spur: jeder Wechsel des Ziels mit Grund |
| Z40 | Einstellung „Set the battlehorns between fights for the next one" (Text nennt das Crucible); seine Meldung vom 05.11.2026, dass die Hörner liegen blieben | am offenen Hornfenster belegt RSR die Hörner für den anstehenden Kampf nach K1, K2 und B5, gleich ob RSR an ist; eine Handänderung hält | K6; „K6: Hörner im Hornfenster“ | A561, A576 | Spur „Crucible horn screen: horns set for battle …"; „Crucible horn screen: closed before the battle about to start and the team could be read …" |
| Z41 | „… strategische planung, falls begleiter mehrfach eingesetzt werden sollen, damit diese an den spielfeldern, wo sie unbedingt notwendig sind, auch bereitstehen" (Hinweis und Vorgabe, 05.11.) | geplant wird nur, wo ein Begleiter über das Überleben eines späteren Kampfs entscheidet: die heilenden oder schützenden des Endkampfs und der einzige Seelen-Begleiter für einen noch erreichbaren unterbrechbaren Kampf | K11, *Was gilt*; *Reserve für den Endkampf*; *Der einzige Unterbrecher für einen späteren Kampf* | A643, A710 | Spur: jedes verweigerte Zähnefletschen (K11) |
| Z42 | „analyse, welche begleiter am besten für mehrere kämpfe auf dem brett geeignet sind" (Auftrag, 11.11.) | das Maß ist der gemessene Verlust je Einsatz des anstehenden Kampfs gegen den des Endkampfs, je Kampf statt je Brett | K11, *Das Maß je Kampf statt je Brett* | A710 | Hornfenster und Kader-LP in der Spur |
| Z43 | „beastmaster begleiter werden nicht optimal für die einzelnen kämpfe auf den brettern ausgewählt" (Meldung, 11.11.) | die Hornwahl misst je Kampf und Begleiter den Schaden je Potenz und multipliziert die Schadenswertung eines gemessenen Begleiters mit seinem Verhältnis gemessen zu geschätzt über dem Mittel; Ungemessene behalten die Schätzung, Sicherheit geht vor | K16, *Messen*, *Nachsteuern* | A692, A711 | Spur „crucible fight …: familiar damage per potency" |

*Gegenstände über das Brett (K8, „Über das Brett“):*

| # | Seine Angabe | Kriterium | Stelle | Beleg | Messweg |
|---|---|---|---|---|---|
| Z44 | „nach dem letzten fight ist zuviel ungenutzt und verfällt. sollte besser über alle kämpfe eines bretts hinweg genutzt werden …" (Vorgabe, 07.11.) | Heilung über dem, was die anstehenden Kämpfe dich kosten können, geht vorher; im Endkampf im Fenster vor seinem Ende | „Über das Brett“, *Heilung, die keiner mehr braucht* | A664 | Spur „crucible items after fight … (final)“ |
| Z45 | „synergieeffekte der items prüfen und optimieren" (Vorgabe, 07.11.) | jeder Querverweis eines Wirktexts auf einen anderen Gegenstand, ein Stück oder einen Status ist erhoben, und RSR entscheidet an ihm | „Über das Brett“, *Wechselwirkungen* | A666 | Mitschnitt: Einsatz und Status je Paar; die Spur nennt den Vorrat zu Beginn und Ende jedes Kampfes |
| Z46 | „sich immer auf die summe der anstehenden kämpfe ausrichten" (Vorgabe, 07.11.) | jeder Einsatz, Kauf und Weg rechnet über alle anstehenden Kämpfe bis einschließlich des Endkampfs | „Über das Brett“; K10, *Vorausrechnung* | A663, A664 | Spurzeilen je Entscheidung |
| Z47 | „bei rückstoßeffekt wird einer der gegner ins aus geschleudert, die anderen sind vom effekt zu weit entfernt. somit war der effekt wahrscheinlich zu früh." (Hinweis, 07.11.) | ein Gegenstand mit Rückstoß geht nur, wenn er jeden Gegner trifft, der gerade kämpft; im Endkampf spätestens vor dessen Ende | „Über das Brett“, *Rückstoß*; *Zeitpunkt im Kampf* | A664, A665 | Mitschnitt: getroffene Gegner je Wurf |
| Z18 | „in die planung vorrat, nutzung über das gesamte brett ist auch das inventarlimit an verbrauchsgegenständen und an equipement zu berücksichtigen“ (Vorgabe, 05.12.) | K8 macht unter Platzdruck mit dem kleinsten Heilgegenstand ohne Überheilen Platz; ein freier Ausrüstungsplatz gilt nur, solange kein Fenster zehn listet | „Plätze über das Brett“, *Was gilt (Verbund)*; `SpareHeal`, `ReadHoldings` | A1009 | Spur „crucible item: … makes room …“ |
| Z22 | wie Z21 | überzählige Heilung geht im Endkampf erst im Fenster vor seinem Ende; unter der Trankschwelle heilt Regel 1 sofort | „Über das Brett“, *Heilung, die keiner mehr braucht*; `SpareHeal` | A1011 | Spur „crucible item: … the final fight ends in …“ |
| Z23 | „wofür waren die immunitätstränke am ende gedacht?“ (Frage, 05.12.) | K8 setzt jedes gehaltene Serum gegen einen Zustand des laufenden Kampfes ein; Laden, Tausch und Verkauf lesen die Kämpfe auf dem Weg | K8, *Wann, einer zur Zeit, in dieser Reihenfolge*, Regel 8; `AgainstAilments`, `BoardLoad` | A1011 | Spur „crucible item: … against … in this fight“ |
| Z25 | „ebenso jeden kampf … analysieren …, dabei auch die adds des gegners beachten“ (05.12.) | ein Schadensgegenstand geht sofort, wenn die Gegner in seiner Reichweite deinen Begleiter schneller töten, als sie fallen, und der Wurf so viele tötet, dass er die übrigen überlebt | „Über das Brett“, *Schaden dorthin, wo er am meisten bringt*; `DamageItem` | A1011 | Spur „crucible item: … saves …“ |

*Plätze, Laden und Verkauf („Plätze über das Brett“, K10):*

| # | Seine Angabe | Kriterium | Stelle | Beleg | Messweg |
|---|---|---|---|---|---|
| Z48 | „entweder sinnvoll nutzen, oder nicht zum kauf vorschlagen" (Vorgabe, 14.11.) | ein Gegenstand zählt im Laden höchstens den Teil des Bedarfs, den K8 oder der Weg mit ihm wirklich deckt, nach denselben Prüfungen | K10, *Laden, gebaut (A569)*, *Nur was K8 benutzt* | A796, A797 | Spur „crucible shop: row N left out - …" |
| Z17 | „in crucible zu viele dinge gekauft …, obwohl kein platz mehr vorhanden war“ (Rüge, 05.12.) | der Laden kauft Gegenstände der Skala nur in die Plätze, die der erwartete Zufluss der Beute bis zum Endkampf frei lässt, und Heilung nur für den Bedarf über gehaltener, gewählter und erwarteter Heilung | „Plätze über das Brett“, *Was gilt (Verbund)*; `RankOffers(itemReserve)`, `OfferScale`, `SpoilsInflow` | A1009 | Spur „crucible slots: …“ |
| Z19 | „ich weniger teure dinge entsorgen musste“; „auch dem weg hin zum vollen inventar zu untersuchen“ (05.12.) | bei vollem Inventar Tausch gegen das schwächste ungeschützte Stück derselben Art, im Laden mit Verkauf | „Plätze über das Brett“, *Was gilt (Verbund)*, 6; `SwapFor` | A1009 | Spur „… drop … when the game asks“, „… sell …“ |
| Z20 | „kann man in den läden auf den brettern equipment, welches voraussichtlich keinen nutzen bringt, abgeben?“ (Frage, 05.12.) | im Laden Verkauf der Stücke ohne Nutzen auf dem Weg, wo der Zufluss ihre Plätze verlangt | „Plätze über das Brett“, *Was gilt (Verbund)*, 6; `SellAdvice` | A1009 | Spur „crucible shop: sell …“ |
| Z21 | „die erreichte punktzahl war nicht akzeptabel“ (Rüge, 05.12.) | der letzte Laden vor dem Endkampf wählt Ausrüstung nach Punkten (Wettrüsten, LP am Ende je gelernter Steigung), nach zweitem Leben und Deckung gegen tödliche Zustände | K10, *Punktephase im letzten Laden*; `PointPicks`, `RankOffers(lifeAndCoverOnly)`, `HpPointsPerHp` | A1011 | Spur „crucible shop: … points before the final fight …“, „crucible result: … HP at the end brought …“ |
| Z24 | „ich habe den opferring verkauft, weil du es anscheinend nicht konntest“ (Hinweis, 05.12.) | „Buy“ hält vor einem Tausch an, solange kein Platz frei ist; jede Empfehlung mit Grund | „Plätze über das Brett“, *Erlös und mehrere Tausche*; `BuyNext`, `_shopSwaps` | A1011 | Spur „… waits for the sale of … - stopped“ |
| Z30 | „Und du hast im Laden Dinge gekauft, die du danach wieder verkauft hast. Das ist blödsinn“ (Rüge, 13.12.) | kein Kauf, den die Liste nach den vorigen Käufen nicht mehr empfiehlt; kein Verkauf eines im selben Laden gekauften Stücks; im letzten Laden ohne Kauf kein Verkauf eines im Endkampf wirksamen Stücks außer für Talerregen | „Plätze über das Brett“, *Nichts verkaufen, was eben gekauft wurde, und nichts ohne Ertrag*; `BuyNext`, `SalePool`, `LastShopSales`, `MaySellHere` | A1061 | Spur „crucible shop: row N left out - …“; Verkaufsgrund im letzten Laden |

*Weg und Rast (K10):*

| # | Seine Angabe | Kriterium | Stelle | Beleg | Messweg |
|---|---|---|---|---|---|
| Z49 | Spielerlebnis vor der Schwierigkeit der Umsetzung (Vorgabe, 05.11.) | RSR führt Campsite, Laden, Weg und Rauchbombe selbst, auch wo andere Werkzeuge es tun | K10 | CLAUDE.md, „Maßstab: das Spielgeschehen“; A564, A569 | Fenster „RSR - Crucible campsite", „RSR - Crucible shop", „RSR - Crucible route" |
| Z50 | „da wäre eine empfehlung hilfreich. eher links oder rechts gehen" und „solche empfehlungen gehören auch ingame rein" (Vorgaben, 07.11.) | an jeder Gabelung zeigt das Fenster je Abzweig seine Felder bis zum Zusammenlauf und empfiehlt einen, mit dem Grund gegen den anderen | K10, *Weg* | A632, A656 | Fenster „RSR - Crucible route" mit Grund |
| Z51 | „warum wird die empfehlung vor dem kampf gegeben. der kampf kann doch noch den zustand von mir und meinen begleitern beeinflussen …" (Vorgabe, 07.11.) | der Weg erscheint erst, wenn das Feld erledigt ist | K10, *Weg*, *Wann* | A656 | Fenster erscheint nach dem Kampf |
| Z52 | „route erst immer dann anzeigen, wenn bewegbar und nicht noch in schatzkiste oder bei händler …" und „… also warum fenster vor erfolgter lootauswahl?" (Vorgaben, 15.11.) | der Weg erscheint erst ohne offenes Fenster des Bretts und ohne festhaltenden Spielzustand | K10, *Weg*, *Wann* | A821 | Fenster erscheint nach Laden, Schatz und Beute |
| Z62 | „wenn auf dem brett ein weg eingeschlagen wurde, dann kann man nicht mehr zurückgehen und den anderen weg nutzen“ (Vorgabe, 22.12.) | nach dem Verlassen der Gabelung bietet kein Fenster den anderen Abzweig an, und keine Rechnung zählt ihn als bevorstehend | K10, *Weg*, *Nur der Weg, der noch offen ist* | A1231 | Spur: nach einem Feld, das auf beide Abzweige passt, keine Zeile „crucible route: at move“ für die Gabelung davor |
| Z63 | „auf dem brett bei den kämpfen sollten schadensbuffs und abwehrbuffs dann genommen werden, wenn man auch fähig ist, schaden auszuteilen oder man schaden einstecken muss“ (Vorgabe, 22.12.) | ein Mittel mit begrenzter Dauer, das deinen Schaden hebt, geht nur mit einem Gegner in Reichweite und ohne Ausweichen binnen eines GCD; eines, das Schaden senkt, nur gegen einen Angreifer oder angekündigten Treffer | K8, *Stärkung nur, wo sie wirkt*; Konzept 01, „Bestienkönnen nach Borgen“ | A1232 | Spur: jeder Einsatz im Endkampf nennt „an enemy within reach" oder „an enemy attacks you" |
| Z10 | „mehrere züge im vorraus planen, theoretisch schon am anfang bis zum bosskampf. dann die planung nur an das tatsächliche ergebnis der kämpfe, des loots und des geschäfts anpassen. optimum erreichen“ (Präzisierung, 15.11.) | jede Entscheidung rechnet über den ganzen Weg bis einschließlich des Endkampfs und neu nach jedem Ergebnis; festgelegt wird nur die nächste | K10, *Vorausrechnung*; K15, *Haushalt bis zum Endkampf* | A829 | Spurzeilen je Entscheidung |
| Z53 | „beim letzten rasten vor dem endgegnern im brett wäre eine empfehlung hilfreich, welche beiden begleiter man zum heilen auswählen sollte" (Vorschlag, 06.11.) | an der letzten Campsite empfiehlt das Fenster, wer für den Endkampf mitruht: zuerst die Heiler und Schützer aus dem Plan des Endkampfs, mit dem Anteil, mit dem du herauskommst; ruhen drückst du | K14, *Empfehlung an der Campsite* | A631 | Fenster „RSR - Crucible campsite" |

*Schatz, Beute und die Skala (K13, K17, „Wirkungen außerhalb der Skala“):*

| # | Seine Angabe | Kriterium | Stelle | Beleg | Messweg |
|---|---|---|---|---|---|
| Z54 | „bei den schätzen gibt es keine empfehlung, was zu wählen ist" (Meldung, 05.11.) | am Schatz eine Empfehlung mit Grund und ein Knopf „Take", der genau sie nimmt; ohne Klick nimmt RSR nichts | K13 | A578 | Empfehlung im Schatzfenster |
| Z55 | „warum ein verbrauchsgegenstand, warum kein permanentes item für alle noch anstehenden kämpfe? …" und „der grund der auswahl sollte im tooltip drin stehen" (Fragen und Vorgabe, 07.11.) | jedes Angebot auf einer Skala (LP-Anteile über den Rest des Bretts), nach zweitem Leben und Schutz gegen einen tödlichen Zustand; der Grund steht im Tooltip | K13, *Eine Skala für Ausrüstung und Gegenstände* | A656 | Tooltip der Empfehlung |
| Z13 | „ist ‚hast‘ … nicht eine beschleunigung der angriffe“, „gewisse fähigkeitsboni überhaupt nicht gewertet“ (Hinweis, 15.11.) | Schaden, physischer und magischer Schaden, Kritrate, Hast und Verlangsamung ergeben das Tempo; auf der Skala zählt es, soweit es deine Last nachweislich senkt (Auto-Angriffe), und das Fenster nennt es | K13, *Tempo: Angriffswerte auf derselben Skala*; `GearFold`, `UncountedEffects` | A830 | Spur „crucible pace: …“, Wert im Fenster |
| Z15 | „was nicht aufgrund externer recherche belegt werden kann, könnte doch durch einmaligen ingame kauf und nutzung belegt werden“ (Vorschlag, 15.11.) | Anteil am Teamschaden, physischer Anteil und Krit-Mehrschaden misst RSR im Kampf; bis dahin Werte aus seinem Mitschnitt | K13, *Was RSR selbst misst (Z15)*; `CrucibleBoard.PaceBasis` | A830 | Spur „crucible pace: … your share …“ |
| Z56 | „brett 3, kampf gegen vogel: es erscheint kein vorschlag, was als loot zu nehmen ist" (Meldung, 18.11.) | nach jedem Kampf mit Beute empfiehlt RSR, was zu nehmen ist | K17 | A892 | Spur „crucible spoils: …" |
| Z57 | „warum zählt die skala gewisse effekte nicht? bedeutet ausweichen als beispiel nicht auch schadensreduzierung? welche effekte werden nicht beachtet und warum nicht?“ (Fragen, 06.12.) | jede Wirkung, die die Skala nicht zählt, ist mit Grund genannt; Ausweichen zählt als Schadensminderung | „Wirkungen außerhalb der Skala“ | A1016 | Spur „crucible hits:", „crucible gear held: …" |
| Z58 | „entweder hat ein gegenstand einen nutzen, oder er hat keinen, wenn er nutzen hat, ist das zu belegen, zu messen und zu bewerten“; „und wenn er keinen nutzen hat, ist das ebenfalls zu belegen, zu messen und zu bewerten“ (Vorgabe, 06.12.) | jede Wirkung jedes Teils aus dem Wirktext belegt, zur Laufzeit gemessen und auf der Skala bewertet; steht ein Teil bei 0, nennt die Zeile die gemessene Größe, an der es 0 ist | „Wirkungen außerhalb der Skala“, *Seine Vorgabe (06.12.2026)* | A1017, A1026 | Ladenzeile mit der Grundlage je Teil |

*Endkampf (K14, Horn der Rückkehr):*

| # | Seine Angabe | Kriterium | Stelle | Beleg | Messweg |
|---|---|---|---|---|---|
| Z59 | „beim händler für essen im brett sollte nahrung für die begleiter gegen endgegner brett empfohlen werden, welche nahrung für welchen begleiter. also drei stück" (Vorschlag, 06.11.) | das Ladenfenster empfiehlt für die Begleiter aus dem Plan des Endkampfs (drei Hörner) Futter aus dem Angebot, das zu ihrer Art passt, nach ihren wirksamen LP im Endkampf; nie Futter, das sich selbst einen Zustand zufügt | K14, *Futter für den Endkampf* | A631 | Fenster „RSR - Crucible shop" |
| Z60 | „mehr verfüttern als felder da sind, ist nicht möglich" (Hinweis, 07.11.) | jeder Begleiter bekommt höchstens so viel Futter, wie er Plätze hat | K14, *Futterplätze* | A657 | Fenster „RSR - Crucible shop" |
| Z61 | „warum hatte ich beim endboss immer noch zwei verbrauchsgegenstände ‚horn der rückkehr‘ im inventar?“ und „Horn im vollen Loop umsetzen“ (Frage und Auftrag, 06.12.) | auf dem Brett, außerhalb eines Kampfs, setzt RSR ein gehaltenes Horn auf einen gefallenen Begleiter des Teams, zuerst einen aus dem Plan des Endkampfs; ist das Horn nach einer Sekunde noch im Platz, versucht RSR es für diesen Begleiter im Lauf nicht noch einmal | „Horn der Rückkehr“, *Bewertung und Regeln*, 1 | A1018, A1019 | Spur „crucible horn: used on …", „crucible horn: revived …", „crucible horn: refused …" |

### Tragende Annahmen

Jede Regel unten hängt an einer Annahme, die nicht gemessen ist. Je Annahme steht, was geschieht, wenn sie nicht stimmt,
und woran ein Upload es zeigt. Weitere stehen bei ihrer Regel: K7, *Tragende Annahmen* (a) bis (c) unter *Größe des
Kaders unter Score und Safe win* (der kleinere Kader verliert nicht mehr; der Spieler fällt nicht häufiger, solange
seine Begleiter stehen; ein Endkampf, an dessen Ende du lebst, ist gewonnen); K9, *Tragende Annahmen* (a) bis (d);
„Plätze über das Brett“, *Tragende Annahme* beim Verkauf durch RSR (Rückruf und Platz nach Daedalus); „Wirkungen
außerhalb der Skala“, *Tragende Annahme* (die Treffer des schwersten Kampfs mit der damals getragenen Ausrüstung).
- *K2: Das Blatt nennt je Kampf alle Gegner, und wer zu Beginn fehlt, kommt später.* Stimmt es nicht, wartet ein
  Begleiter auf Gegner, die nicht kommen. Der Preis bleibt Schaden, nie Sicherheit: Gehalten wird nur, solange ein
  anderes Horn bereit ist, und ist keines bereit, kommt der gehaltene. Messweg: Ein gehaltener Begleiter, dessen Gegner
  bis zum Kampfende nicht erscheinen (Spur des Hornfensters gegen die Gegnerliste im Mitschnitt).
- *K6: Der Rückruf `[1, Platz]` schaltet einen Platz des Hornfensters um* (Daedalus im Spielbetrieb seit 22.10.2026).
  Ändert ein Patch die Werte des Fensters, hält die Prüfung nach jedem Klick an, und die Hörner bleiben, wie das Spiel
  sie lässt. Messweg: „Crucible horn screen: gave up after N clicks - set the horns by hand".
- *K6: Der größte auf diesem Brett gemessene Verlust eines Einsatzes bildet das Risiko eines Einsatzes ab*
  (*Übersteht den Einsatz*). Kostet ein Kampf mehr, fällt ein Begleiter, der als überstehend galt, und seine Heilung
  mit ihm. Messweg: „crucible horn: … fell" bei einem Begleiter, dessen LP bei der Wahl über dem gemessenen Verlust
  lagen.
- *K10: Ein Brett ohne Lesung gibt an der Campsite mindestens 90 %* (der kleinste bekannte Gesamtanteil, Brett 1).
  Gibt eines weniger, rechnet RSR dort bis zur ersten Lesung mit zu viel Rast, und ein Begleiter ruht mit, den deine
  LP danach nicht tragen. Messweg: der gelesene Anteil in der Bestätigung (Reiter „Crucible campsites“).
- *K10: Ein Begleiter, den die Rast ganz füllt, teilt den Anteil der übrigen* (unbelegt). RSR rechnet deinen Anteil
  geteilt und das Angebot ungeteilt; beides gibt dir eher zu wenig Rast als zu viel. Messweg: die LP nach einer Rast mit
  einem Lassi-Begleiter gegen den gelesenen Anteil.
- *K10: Der höchste gemessene Verlust eines Kampfs unterschätzt den nächsten Lauf nicht* (gelesen je Rangstufe des
  Kaders; der Rückfall über alle Läufe steigt nur).
  Ist ein Lauf schwerer als jeder gemessene, rechnen Rast, Weg und Bonuswahl zu günstig; die Gefahr im Kampf deckt K8,
  Regel 1, die unter der Trankschwelle sofort heilt. Messweg: „crucible fight …: net loss …“ über dem gelernten Wert.
- *K10: Der Laden vor dem Endkampf führt keine Heilung.* Gezählt führten 74 % der Läden vor dem Endkampf Heilung; die
  Wahrscheinlichkeit, ohne sie zu fallen, ist unbelegt, und die Rast bleibt (K10, *Weg*, *Laden vor dem Endkampf*).
  Preis: 1.000 Punkte in etwa drei von vier solchen Läufen. Messweg: Läden vor dem Endkampf mit Heilung in den Spuren.
- *K12: Death trifft als Kegel unter 180° nur deine Halbebene* (K12, Sanduhr, *Nicht zur falschen Zeit*; die Breite
  nennt kein Blatt). Ist der Kegel breiter, trifft dich ein Takt, den RSR für sicher hält, und die Sanduhr tötet wie ein
  Bruch zur falschen Zeit. Messweg: ein Treffer von Death (49422) auf dich im Mitschnitt, während die Nadel aus deiner
  Halbebene zeigte.

## Strategien

Je Strategie: was gilt, Wirkung im Kampf, Abwägung, Gegenthesen; die gebauten Regeln zur Laufzeit stehen unter ihrer
Strategie. Gelaufen sind Brett 1 (ab 04.11.2026), Brett 2 (ab 08.11.2026, A683) und Brett 3 (ab 18.11.2026, A892, A973);
welche gebauten Regeln noch kein Lauf brauchte, führt das TODO
(„Beastmaster: Brettregeln, die noch kein Lauf brauchte“). Im Spiel gesehen sind Lager, Weg, Endkampfplan und die Gegenstandsregeln außer den dort genannten
(sechs Läufe vom 08.11.2026), auf Brett 2 dazu die gemeinsam fallenden Tablitauren und die nach ihrer gemessenen Gefahr gezählten Aetheric Charges.

### K1 – Schwäche treffen

Unter den bereiten Hörnern zählt ein Begleiter um den Zuschlag der Schwäche mehr, auf den Anteil seines Schadens, dessen
Quelle die Schwäche der Gegner trifft – Auto-Angriff, Dressur, Entfesseln (unten, „K1 über alle Schadensquellen“). Den
Zuschlag lernt RSR an den eigenen Treffern je Brett; bis zur ersten Messung gilt ein Rückfallwert aus seinen
Mitschnitten (beides unter „K1, Zuschlag gemessen“). *Stärke:* der passende Begleiter steht länger draußen. *Schwäche:*
ein Brett mit gleich verteilten Schwächen gewinnt wenig. *Gegenthese:* Der Zuschlag ist klein, und eine Fläche auf drei
Gegner zählt mehr. Nicht widerlegt, aber genau das rechnet das Produkt: Ein kleiner gemessener Zuschlag ändert die
Reihenfolge nicht.

*Optionen:* (0) Nullvariante: Die Hornwahl wertet Potenz, Reichweite und Natur des Horns ohne Schwäche; der Begleiter,
der die Schwäche trifft, steht nur draußen, wenn er ohnehin vorn liegt, und gegen Gegner mit Schwäche dauert jeder
Kampf um den entgangenen Zuschlag länger. (A) Ein fester Zuschlag für alle Bretter (der Rückfallwert aus seinen
Mitschnitten): trifft, solange die Bretter gleich abwehren, und verschiebt sonst still, wer den langen Einsatz bekommt.
(B) Der Zuschlag je Brett aus den eigenen Treffern, bis dahin (A) – gewählt: Er misst, was die Schwäche auf diesem
Brett bringt, und ein kleiner Wert ändert die Reihenfolge nicht. (C) Schwäche zuerst, Stärke danach – verworfen: Ein
schwacher Begleiter mit Schwächentreffer verdrängte einen weit stärkeren ohne; das Produkt wiegt beides. Unter jeder
Option geht vor dem Schaden, wer heilt, schützt oder unterbricht (K6, „K6: Hörner im Hornfenster“, *Wahl*).
*Abwägung im Kampf:* (B) stärkt den Begleiter, der die Schwäche trifft, soweit sein Schaden es trägt; Chance: Auf einem
Brett, das anders abwehrt, korrigiert sich der Wert mit den eigenen Treffern. Schwäche: Bis zur ersten Messung gilt (A).
Bedrohung: Nach wenigen Treffern streut der Wert, gemildert, weil ein kleiner Wert die Reihenfolge nicht ändert. (0)
verliert gegen jede Schwäche den Zuschlag, (A) verschiebt auf einem abweichenden Brett still die Wahl, (C) setzt einen
schwachen Begleiter vor einen starken. Es überwiegt (B).

### K2 – Horn für spätere Gegner aufheben

(sein Vorschlag, Beispiel Seelenlose). Das Blatt nennt je Kampf alle Gegner; wer zu Beginn fehlt, kommt später. Trifft
ein bereiter Begleiter deren Schwäche und keinen der Anwesenden, ruft RSR ihn nicht im Zyklus, sondern sobald sie
erscheinen. Gehalten wird nur, solange ein anderes, nicht gehaltenes Horn bereit ist; steht ein Begleiter draußen und
ist kein anderes Horn bereit, kommt der gehaltene als letzter der drei und bleibt, bis das erste Horn zurück ist –
meist über das Erscheinen der Gerufenen hinweg (*Abwägung im Kampf*). Wen RSR dann angreift, ordnet K3
(„Was gilt“). *Beleg:* Am 04.11.2026 um 19:48 kam der Raptor (Entfesseln Feuer) 8 s nach Kampfbeginn und ging 6 s
später; sein Feuer traf die Seelenlose (Stich). Die drei feuerschwachen Sukkubi erschienen 45 s nach Beginn, alle Hörner
klangen ab. *Stärke:* die Gegner, die den Boss stärken oder dich zusätzlich treffen, fallen früher. *Schwäche:* das
gehaltene Horn ruht bis zu ihrem Erscheinen, ein Einsatz weniger im Kampf. *Gegenthese:* Die Adds fallen auch so schnell
(1.700 bis 2.000 LP gegen 19.600 des Bosses). Teilweise: Der Gewinn hängt am Zuschlag (K1) und an der Dauer bis zum Ruf;
das Halten kostet nur, solange das Horn sonst einen Einsatz hätte. Der Ruf kommt laut Blatt, solange der Hauptgegner
lebt; fällt er vorher, kommt keiner mehr [Schätzung: ein gefallener Gegner ruft nicht], und das gehaltene Horn hat
umsonst gewartet. Gilt für alle Kämpfe mit Ruf: Seelenlose, Taurus, Sirene, Ymir, Kämpfer, Strix, Progenitrix, Drakon,
Durga, Medusa, Flauros.

*Optionen für K2:* (0) Nullvariante: Der Zyklus ruft jeden bereiten Begleiter; der Feuer-Begleiter geht gegen
Anwesende ohne Schwäche und ist abgeklungen, wenn die Sukkubi erscheinen (*Beleg*, 04.11.2026). (A) Halten, solange ein
anderes, nicht gehaltenes Horn bereit ist – gebaut. (B) Halten, solange ein anderer Begleiter draußen steht oder ein
anderes Horn bereit ist – verworfen. (C) Halten bis zum Erscheinen, gleich was sonst bereit ist – verworfen: Ohne
Begleiter draußen fehlen Dressur, Kombo und Heilung sofort, der Zuschlag gegen die Adds später nur vielleicht.
*Abwägung im Kampf:* (0) bringt jeden Einsatz sofort und schickt den Feuer-Begleiter womöglich zuerst: Er geht nach
rund 10 s, und die Gerufenen treffen auf keinen, der ihre Schwäche hat. (A) macht ihn zum letzten der drei. Gemessen in
der Spur vom 14. bis 22.12.2026 kam ein gehaltener Begleiter als einziges bereites Horn rund 18 s nach Kampfbeginn und
blieb im Median 70 s (15 Fälle; ein gewöhnlicher Einsatz 19 s). Die Gerufenen erscheinen nach 24 ACT-Mitschnitten (225
Kämpfe, 216 Gerufene) im Median nach 34 s, drei Viertel der Erschienenen bis 62 s: Er steht also draußen, wenn sie
kommen, und Dressur wie Autoangriffe treffen ihre Schwäche. (B) gewönne darüber hinaus nur, dass auch sein Entfesseln
erst auf sie fällt: +27 % eines Entfesselns, wo sie erscheinen (79 %), gegen das ganze Entfesseln, wo sie ausbleiben
(21 %) – ein Nullsummenspiel –, und verschöbe dazu die Rückkehr des Horns, dessen Begleiter solange draußen bliebe. (C)
kann dich ohne Begleiter lassen. Es überwiegt (A).

*Falsifikation von K1 und K2:* *Kein Defekt*, weil das erste Brett zweimal ohne Tod fiel? Widerlegt: Das gelang mit Gegenständen und
Zähnefletschen von seiner Hand; die Meisterbretter haben Rang 20 und 25 und Gegner ohne Schwäche. *Option falsch?* K1
rechnet bis zur ersten Messung mit +27 % aus seinen Mitschnitten; ein falscher Wert verschiebt nur, welcher Begleiter
den langen Einsatz bekommt („K1 bis K3 zur Laufzeit: Zuschlag und Reihenfolge“, *Gegenthese 2 (Rückfall)*). K2 kann ein
Horn umsonst halten, wenn ein gerufener Gegner nie erscheint oder der Kampf vorher endet. Gehalten wird deshalb nur,
solange ein anderes Horn bereit ist; ist das gehaltene das einzige, ruft RSR es: Länger zu halten bringt nichts
(*Abwägung im Kampf*, Option B). *Ausgeliefert, und nichts ändert sich?*
Liest Lumina die XBM-Spalten anders als das Schema (wie bei `XBMPet`, Spalte `Unknown4`), fehlen Schwäche und
Gegnerliste still; RSR schreibt deshalb beim Betreten, ob es die Daten des Bretts gelesen hat.

### K3 – Wen RSR angreift: größter Nutzen für den Kampf und das Brett

(seine Vorgabe vom 05.11.2026:
„entscheidung, wer angegriffen werden soll nach analyse des größten nutzens für das gesamte spielfeld und darüber hinaus für das gesammte brett";
im Crucible; außerhalb dieselbe Regel ohne den Bedarf des Bretts, Konzept 03, „Zielart ohne Tank und Heiler", A537).
*Was gilt:* Zuerst fällt der Gegner mit der größten Gefahr je Sekunde bis zu seinem Fall: seine Gefahr je Sekunde
geteilt durch die Zeit, bis er fällt. Diese Reihenfolge macht die Summe des Schadens über den Kampf am kleinsten (Regel
von Smith, Ablaufplanung); „wenigste LP zuerst" ist ihr Sonderfall bei gleicher Gefahr aller Gegner und gleichem Schaden
von dir auf jedem (keine Schwäche). *Gefahr:* sein Schaden an dir und an deinen Begleitern in LP je Sekunde, gleich wen
er trifft (`EnemyDanger`; die Gewichtung nach dem Bedarf über das Brett ist verworfen, A660); dazu, was er für andere
tut: geheilte LP (Blütenkaktor, Biloko, Kupoheiler), der Schaden, den ein zurückgeholter Gegner in seinem zweiten Leben macht (Raise der Lamia), der
Mehrschaden der Gestärkten (Sukkubus-Magierin, Jüngerer Taurus, Melomog), die Wirkung beim Erreichen des Verbündeten
(Irrlichter, die zum Oger laufen). *Zeit bis zum Fall:* seine LP durch deinen Schaden auf ihm, mit dem Zuschlag seiner
Schwäche (K1). *Start und Nachsteuern:* vor der ersten Messung die Werte des Blatts (Stärke, Intelligenz, Konstitution,
Aktionen), dann der gemessene Schaden je Gegner und Sekunde (`hit you` je Quelle, Treffer auf Begleiter) und die
korrigierte Restzeit. *Gebaut* (A541, A549, A582, `EnemyDanger`): Gefahr je Sekunde aus den Treffern auf die Gruppe und
auf deinen Begleiter, angekündigte Treffer, die sein Fall noch verhindert (A1391), Heilungen auf andere Gegner, geteilt durch die LP, Wechsel über der
Messunsicherheit; vor jeder Messung die Werte des Blatts; je Gegner über seine Zeit im Kampf, einen GCD lang gewichtet mit
dem, was seine Art oder die übrigen Gegner zeigten (A1531); der Zuschlag der Schwäche auf die Zeit bis zum Fall; für ein laufendes Raise der Schaden des zweiten Lebens (A1443, Konzept
03, „Zielart ohne Tank und Heiler“, *Wer einen anderen zurückholt*). Geprüft und verworfen (A660): Schaden an Begleitern nach ihrem Bedarf
über das Brett gewichten – die Gefahr eines Gegners ist, was er austeilt, gleich wen es trifft; wer es nimmt,
entscheidet K9 nach den LP und K11 nach dem Bedarf. Eine Umrechnung zwischen deinen LP und denen eines Begleiters gibt
keine Quelle her, und unter Zähnefletschen trifft jeder Gegner denselben, die Reihenfolge änderte sich nicht. Stärkung
anderer: Auf Brett 1 soll K4 die Fanaticism der Sukkubus-Magierin (Aktion 46928) unterbrechen, und A582 stellt sie nach
dem Blatt vorn; die Größe einer Stärkung nennt kein Blatt. Eine Unterbrechung ist in keinem seiner Läufe belegt: In
allen drei Fällen vom 07.11.2026 stoppte ihr Tod den Cast (16:13:12 nach 351 Schaden auf 37 LP; 18:11:50 und 18:46:09
ebenso, „Sonde" in K4, A665). *Gemessen (Endkampf von Brett 1, 05.11.2026):* Unter Zähnefletschen stand die Seelenlose
nach 55 s mit einem gemessenen Treffer unter 1 LP je Sekunde, solange die Treffer auf den Begleiter nicht zählten. Ohne
Schätzung für Ungemessene sprang das Ziel 3 s nach dem Erscheinen der Sukkubus-Magierin (2.020 LP; laut Blatt stärkt sie
die anderen) zurück auf die Seelenlose (10.409 LP); mit dem Blatt (Seelenlose 5, Magierin 2) steht die Magierin mit 40 %
der Gefahr der Seelenlose bei einem Fünftel ihrer LP vorn (Konzept 03, „Zielart ohne Tank und Heiler“, *Vorwissen und
Kampfzeit*). *Im Kampf:* Atomos-Kampf mit acht Gegnern: Pudding, Creme und Fran (Fire III, Water III, Thunder III) vor den
Gremlins, auch wenn ein Gremlin weniger LP hat; Medusa-Kampf: die Lamia, sobald sie Raise wirkt und davor noch fallen kann; Oger-Kampf: die
Irrlichter, bevor sie den Oger erreichen. *Gegenthese 1:* Zu Kampfbeginn fehlen Messungen. Widerlegt: Das Blatt gibt
Werte je Gegner, die Messung ersetzt sie nach den ersten Treffern. *Gegenthese 2:* Zielwechsel kosten Laufwege und
Rhythmus. Teilweise: Gewechselt wird nur, wenn die neue Reihenfolge den Unterschied über die Messunsicherheit hinaus
zeigt; die Ausweichbewegung bleibt bei BossModReborn. *Gegenthese 3:* Endet ein Kampf mit dem Fall des Hauptgegners,
wäre er zuerst richtig. Gemessen an seinen Mitschnitten vom 02., 06. und 14.12.2026: Wer von Beginn an kämpft, kämpft
nach dem Fall des Hauptgegners weiter, und der Kampf endet erst mit seinem eigenen Fall – das Ältere Taurus-Ebenbild
fiel 3,6 s nach dem Jüngeren, Töffelchen 33 und 38 s nach Losfrox Tintenklecks (02.12.), das Sahagin-Ebenbild 35 und 5 s
nach dem Ymir-Ebenbild (06. und 14.12.; am 14.12. wirkte es danach noch Aqua auf den Begleiter). Wen der Hauptgegner im
Kampf ruft oder erweckt, der verschwindet dagegen mit ihm, mit seinen LP: drei Knochen-Bischöfe mit 1.553 von 1.553 LP
0,4 s nach dem letzten Treffer auf das Kavaliers-Ebenbild (06.12.), ein erweckter Zombie mit 877 von 1.344 LP mit dem
Leerenmagus (02.12.), die Schattenmilben mit vollen LP am Kampfende (11.11.2026, A724). Für die von Beginn an Kämpfenden
trägt die Regel von Smith also; für die Gerufenen nicht ganz, denn ihr Schaden endet mit dem früheren aus ihrem eigenen
Fall und dem des Hauptgegners. *Was gilt (A1237):* Lebt von den Gegnern, die
seit Kampfbeginn da sind, nur noch einer, ist er der Hauptgegner, und alle übrigen sind gerufen. Er zählt dann mit seiner
Gefahr und der aller Gerufenen, die noch leben, weil sein Fall auch ihren Schaden beendet; die Gerufenen zählen
unverändert mit ihrer eigenen. Für einen Gerufenen ist das genau die Reihenfolge mit dem kleinsten Schaden bis zum
Kampfende: Er fällt zuerst, wenn seine Gefahr mal der Zeit bis zum Fall des Hauptgegners größer ist als die Summe
beider Gefahren mal seiner eigenen Zeit bis zum Fall; für mehrere eine Näherung, die höchstens den Schaden des einen in
der Zeit des anderen übersieht. Als gerufen gilt, wer erst mehr als einen GCD nach Kampfbeginn unter den angreifbaren
Gegnern steht. Das Erscheinen in der Welt taugt dafür nicht: Die Kaktor-Ebenbilder stehen vor dem Kampf da und werden erst
nach 6,9 s anvisierbar. *Gemessen* (18 Mitschnitte bis 16.12.2026, Bretter 2 und 3): Standen beim Fall des Hauptgegners
Gerufene noch, wirkte und schlug keiner von 97 danach noch zu, und der Kampf endete binnen 0,5 s; die Ausnahme sind acht
Ganzstark-Bömbchen im Kampf gegen Losfrox, die 7 s später noch schlugen, weil Töffelchen, seit Kampfbeginn da, weiterlebte –
deshalb gilt die Regel nur für den letzten von ihnen. Im Kampf: Steht das Kavaliers-Ebenbild
kurz vor dem Fall, geht es vor den Knochen-Bischöfen und nimmt sie mit; ruft es sie bei vollen LP, fallen sie zuerst wie
bisher. *Optionen:* (0) jeder bis zu seinem eigenen Fall – der Kampf dauert um die LP der Gerufenen länger. (A) der
Hauptgegner immer zuerst – bei vollen LP des Hauptgegners schlagen die Gerufenen den ganzen Kampf lang. (B) gewählt. *SWOT:*
Stärke: weniger Schaden bis zum Kampfende, ohne Schwelle. Schwäche: Lebt noch ein Montisaurus-Ei oder ein anderer
harmloser Gegner vom Kampfbeginn, bleibt es bei der alten Reihenfolge. Chance: kürzere Kämpfe. Bedrohung: ein Kampf, dessen
Gerufene den Hauptgegner überleben (Bretter 1, 4 und 5 sind nicht gemessen) – Selbstkontrolle: Steht einen GCD nach
dem Fall des letzten Gegners vom Kampfbeginn noch ein Gerufener, gilt die Regel für diesen Hauptgegner in diesem Gebiet
nicht mehr. *Falsifikation:* Kein Defekt? Widerlegt, die Gerufenen enden nachweislich mit ihm. Option falsch? Nur für mehrere
Gerufene ungenau, nie schlechter als (0) um mehr als den genannten Rest. Ausgeliefert, und nichts ändert sich? Wenn der
Hauptgegner beim Ruf viele LP hat, ist das richtig so; die Zeile „targeting by danger: …“ nennt sonst die mitgezählten
Gerufenen. *Gegenthese 4 (sein Grund zu A525, „weniger gegner machen weniger schaden"):* trägt die Regel – sie
rechnet genau diesen Schaden, statt ihn über die LP zu schätzen. *Gegner, die zu einem Verbündeten laufen* (A660; sein
Hinweis vom 07.11.2026:
„die irrlichter kommen von aussen aus vier richtungen und fliegen auf den mittigen oger zu. wenn sie ihn erreichen,
entsteht schaden beim spieler. also muss der spieler zu den irrlichtern rennen. oder es muss ein aoe (falls vorhanden)
gezündet werden, der alle irrlichter zusammen trifft, wenn sie gerade nah genug beieinander sind, aber noch weit genug
weg vom oger").
*Im Kampf:* Der Oger von Brett 1 wird nach 52 bis 55 s unangreifbar (Burning Ward, 46918, Status 4175; BossModReborn
27be422, Daedalus 2644cbe, Werkzeugquellen); je Welle kommen sechs Irrlicht-Ebenbilder (171 LP) und zwei Riesen-
Irrlicht-Ebenbilder (1575 LP) aus vier Richtungen zur Mitte und explodieren dort (Verbrannte Erde, 46919 und 49728, 60
y) – Schaden und Verwundbarkeit + bei dem, den sie treffen (Daedalus: in 17 Kämpfen bekam der Begleiter unter Deckung 14
von 15 Stapeln, ohne Deckung der Spieler 13 von 14; 14 Tode in 17 Kämpfen). Gemessen an seinen Läufen vom 05., 06. und
07.11.2026: Ankunft 9 bis 25 s nach dem Erscheinen; in fünf Oger-Kämpfen starb kein Irrlicht. Am 07.11. sprang RSRs Ziel
30 s lang zwischen ihnen (Spur 16:03:25 bis 16:03:55), jedes traf es einmal, und der Oger stand währenddessen
unangreifbar bei 4532 LP. *Was gilt:* Ein Gegner läuft zu einem anderen Gegner, wenn er mit euch im Kampf steht (er hat
ein Ziel seiner Feindseligkeit), keinen von euch ansieht und dem Hauptgegner näher kommt – um mehr als seine eigene
Größe, und länger als einen GCD so beobachtet. Das Blickziel trennt ihn vom gewöhnlichen Angreifer, der auf dich
zuläuft, während du am Hauptgegner stehst: Wer einen von euch angreift, sieht ihn an, sobald er losläuft; wer einem
Skript folgt, sieht keinen von euch an. Gemessen an seinem Mitschnitt vom 11.11.2026: alle 24 Irrlichter aus drei
Oger-Kämpfen ohne Blickziel, vom Erscheinen an mit dir oder dem deckenden Begleiter als Ziel der Feindseligkeit; alle 17
Gegnerarten, die an dem Tag im Crucible auf jemanden zuliefen und ihn angriffen, mit Blickziel spätestens eine Abfrage
(unter 1 s) nach dem ersten Schritt, die Schattenmilben 5 s davor (`Character.LookAt`, FFXIVClientStructs 80cb4a7; im
Mitschnitt das Feld PCTargetID, OverlayPlugin 43afdd5; Werkzeugquellen). Wer einmal einen von euch angesehen hat, gilt
für den Rest des Kampfs als Angreifer. Der Hauptgegner ist der mit den meisten LP, der in diesem Kampf angreifbar war;
er bleibt es, solange er lebt, auch unanvisierbar – der Oger steht unter Burning Ward unanvisierbar in der Mitte, und
nur die Irrlichter sind anvisierbar. Wechselt der Hauptgegner, beginnt die Messung neu. Die Ankunft: verbleibender Weg
geteilt durch die Annäherung der letzten ein bis zwei GCD – nicht seit dem Erscheinen, denn ein Irrlicht steht erst rund
2 s und läuft dann mit 1 y je Sekunde, und der Schnitt seit dem Erscheinen meldete die Ankunft rund 0,3 s zu spät. Wo
der Weg endet und was dort geschieht, zeigt die erste Aktion eines Laufenden: ihr Abstand zum Hauptgegner gilt für seine
Art (Irrlichter am 11.11.2026: viermal 3,83 bis 3,85 y von der Mitte, die Trefferkreise berührten sich erst bei 2,88 y),
und sie zeigt, ob die Ankunft einen von euch trifft – dich, ein Gruppenmitglied oder deinen Begleiter unter Deckung.
Gelernt je Gegnerart, solange du im Gebiet bleibst. Damit: (1) Unter gleich dringlichen Gegnern – gleiche Gefahr je LP,
wie sechs gleiche Irrlichter – kommt der dir nächste zuerst, denn Laufweg ist verlorener Schaden; bei laufenden Gegnern
holt so jeder Schlag einen, der dir entgegenkommt, statt dich zu einem zu schicken, der vorher ankommt. (2) Steht die
erste Ankunft binnen der Zeit bevor, die Zähnefletschen braucht, bis die Deckung steht (ein GCD), und deckt dich der
Begleiter nicht, kommt Zähnefletschen (K9, „Was gilt“, 3), sofern K9 es nicht sperrt: nicht, wenn den Begleiter sein
Verlust im Fenster fällen würde und du deins über der Untergrenze hältst (2); ab Werk nur, wenn kein anderes Horn bereit
ist (1); nicht auf einen knappen Endkampf-Heiler vor dem Endkampf („Vorrang der knappen Endkampf-Heiler“): Die Explosion
und ihre Verwundbarkeit treffen dann ihn, nicht dich. Ist der Ankunftsabstand der Art noch nicht gelernt, kommt
Zähnefletschen, sobald der Gegner als laufend erkannt ist: Wie nah er heran muss, weiß bis zur ersten Ankunft niemand,
und die Deckung hält 45 s, länger als der Marsch beider Wellen (Ankunft bis 25 s nach dem Erscheinen, die zweite Welle
16 s nach der ersten). Eine Art, deren Ankunft keinen von euch traf, löst kein Zähnefletschen mehr aus – das Pheromon
der Manticore etwa schwebt 14 s und zerplatzt dann für sich (Sphärensplitterung, 15:22:26); trifft eine spätere Ankunft
doch, gilt die Art wieder als treffend und bleibt es. (3) Flächen: Die vorhandenen Regeln zählen die laufenden Gegner
wie alle; aus vier Richtungen liegen sie erst nahe der Mitte beisammen, und dorthin führt (1). *Nicht gebaut, mit
Grund:* eine Fläche zurückhalten, bis mehr Irrlichter in Reichweite kommen – wie viele noch kommen und wann, sagt die
Annäherung je Gegner nur für die schon sichtbaren, und eine gehaltene Fläche, die keinen weiteren trifft, kostet ihren
Einsatz; die Flächenregeln feuern ab zwei in Reichweite. *Gegenthese 1:* Der Nächste ist bald angekommen, und der Schlag
ist verloren. Teilweise widerlegt: Er kommt dir entgegen und ist in Reichweite, ein Irrlicht fällt in einem Schlag (171
LP); ein Riesen-Irrlicht braucht mehrere, und kommt es vorher an, war jeder andere Weg länger. *Gegenthese 2:*
Zähnefletschen schickt den Begleiter in die Explosion. Gewollt: Seine LP sind ein Horn, deine der Lauf (K11), und K9
sperrt es, wenn ihn sein Verlust im Fenster fällen würde und du deins über der Untergrenze hältst. *Gegenthese 3:* Das
Blickziel fehlt auch einem Angreifer einen Augenblick lang. Deshalb zählt ein Gegner erst nach einem GCD ohne Blickziel
als laufend; die Irrlichter marschieren 19 s. *Gegenthese 4:* Ein laufender Gegner, dessen Ankunft nur dem Hauptgegner
nützt, löst beim ersten Mal Zähnefletschen aus – die Käfer des Administrators auf Brett 4 stärken und heilen ihn
(BossModReborn 2087153c2, `AdministratorPiece`: Aktion 48734 auf den Administrator, Damage Up und Rehabilitation).
Preis: einmal je Art und Besuch hält der Begleiter ein Fenster lang statt dir; danach nicht mehr. Ob die Käfer ein Ziel
der Feindseligkeit tragen, ist nicht gemessen (kein Mitschnitt von Brett 4); ohne eines erkennt RSR sie nicht als
laufend, und Zähnefletschen bleibt aus, was dort stimmt. *Ausgeliefert, und nichts ändert sich?* Wenn du selbst woanders
stehst (RSR bewegt dich nicht), kein Begleiter draußen ist, ab Werk ein anderes Horn bereit ist (K9, „Was gilt“, 1) oder
der Begleiter ein knapper Endkampf-Heiler vor dem Endkampf ist (K9, „Vorrang der knappen Endkampf-Heiler“). *Warum das
Blickziel nötig ist (11.11.2026):* In Kampf 4 (Schattenmilben), Kampf 8 (Ahrimane) und Kampf 10 (Zombie) kamen
gewöhnliche Angreifer dem Hauptgegner näher, weil du an ihm standst; ohne das Blickziel sähen sie aus wie Irrlichter,
und Zähnefletschen käme ohne Anlass (viermal an dem Tag). Ein Verschwinden ohne Tod ist keine Ankunft: Mit dem Fall des
Hauptgegners verschwinden die Gegner, die er gerufen hat, mit ihren LP (Gegenthese 3 zur Reihenfolge nach Smith). In den
drei Oger-Kämpfen des Tages stand die Deckung bei allen vier Explosionen schon durch K9 (A724; `approach_model.py`
spielt Irrlichter, Milben, Ahrimane und Zombie gegen die Erkennung). *Falsifikation:* Kein Unterschied zu „wenigste LP"?
Im Atomos-, Medusa- und Oger-Kampf doch. Option falsch? Eine verrauschte Messung ließe das Ziel springen – der Wechsel
verlangt einen Unterschied über ihrer Unsicherheit. Nichts ändert sich? Im Crucible tritt diese Reihenfolge an die
Stelle von „wenigste LP zuerst“ (Konzept 03, „Zielart ohne Tank und Heiler“; `EnemyDanger`); die Spur nennt jeden
Wechsel mit Grund. *Optionen:* (0) Nullvariante: „wenigste LP zuerst“ wie außerhalb des Crucible (Konzept 03,
„Zielart ohne Tank und Heiler“) – im Atomos-Kampf ein Gremlin vor Pudding, Creme und Fran, im Medusa-Kampf die Lamia
erst, wenn ihre LP die wenigsten sind, auch nach ihrem Raise. (A) Gefahr je Sekunde geteilt durch die Zeit bis zum
Fall (Smith) – gewählt: Sie macht die Summe des Schadens über den Kampf am kleinsten und enthält (0) als Sonderfall.
(B) Wie (A), die Gefahr nach dem Bedarf über das Brett gewichtet – verworfen (A660; Grund unter *Was gilt*).
*Abwägung im Kampf:* (A) stärkt: Wer viel schadet und schnell fällt, fällt zuerst, und die Summe des Schadens sinkt;
unter (0) käme der Gremlin vor Pudding, Creme und Fran und die Lamia erst mit den wenigsten LP. Schwäche: Liegen Gefahr
oder Zeit bis zum Fall daneben, greift RSR in anderer Reihenfolge an. Chance: Eine gemessene Gefahr ordnet jeden Kampf
nach seinem eigenen Verlauf. Bedrohung: Gegner, die erst später schaden, unterschätzt die Gefahr je Sekunde – dafür gilt
*Gegner, die erst später schaden*. (B) ist verworfen (A660). Es überwiegt (A), weil sie (0) als Sonderfall enthält.
*Gegner, die erst später schaden (A674; Quelle A667):* Auf Brett 2 setzt der Taurus mit Ray of
Ignorance eine Aetheric Charge auf dich, die in Ringen von 6, 12 und 18 Yalm platzt, hohen Magieschaden macht und Damage
Down legt (BMR 27be422 `TaurusPiece.AethericCharge`, CrucibleSux-Recherche 12; Tekz' Modul reiht sie hinter die
Ahrimane, deren Blick Verhängnis legt und die sich selbst sprengen). Die Charge wirkt ihre Platzer selbst (48146–48148,
je 1,5 s Wirkzeit; BMR 27be422), zwölf im Abstand von 3,07 s, je vier auf 6, 12 und 18 Yalm (Tekz
`AethericChargeBursts`); sie ist angreifbar (Tekz-Vorrang 3). Ihre Treffer zählen damit bei ihr selbst. Bis zum ersten
Platzen hat sie nicht getroffen. *Was gilt:* Ein Gegner zählt bei seinem Erscheinen mit der gemessenen Gefahr seiner Art
in diesem Gebiet (Konzept 03, „Vorwissen und Kampfzeit“, A674) – die zweite Charge eines Kampfs, und jede in einem späteren
Kampf desselben Bretts, erscheint damit mit der Gefahr der ersten, deren eigene Wartezeit darin steckt. Die erste erscheint
mit dem Mittel des Kampfs, nach dem Blatt gewichtet (A582); beide zählen mit ihrem Wirken, sobald sie es ankündigen, wenn
ihr Fall es noch verhindert. *Preis:* Bis zum ersten Platzen sinkt ihr Rang mit der Zeit ohne Treffer, nach einem GCD auf die
Hälfte. Den Artwert bis zum ersten Treffer festzuhalten ist gerechnet und verworfen: über 147 Kämpfe −3,5 statt −3,8 % Schaden
(A1531). *Die Sanduhr des Todes beim
Königs-Ahriman-Ebenbild* (Zweites Meisterbrett, Elite 4, Zug 13 rechts) schadet erst mit ihrem Fall; Regel und Quellen:
K12, „Königs-Ahriman-Ebenbild". *Gegenthesen zu „Art vor Mittel“ (A674)* – eine Art schade je Kampf anders, ein
gefallener Gegner verdünne seine Art, unsichtbare Helfer mit dem Namen des Bosses blähten sie auf – sind in Konzept 03,
„Vorwissen und Kampfzeit“, widerlegt oder beseitigt: Gemessen wird je Gegner bis zu seinem Fall, es zählen nur Gegner der
Gegnerliste, die eigene Messung überwiegt nach einem GCD die der Art, und das Gebiet grenzt die Art ein; ein anderes Brett ist ein anderes
Gebiet.

#### K1 bis K3 zur Laufzeit: Daten des Bretts und K2

(A548, gebaut; Zuschlag und Reihenfolge: „K1 bis K3 zur Laufzeit: Zuschlag und Reihenfolge“):
- *Kämpfe aus dem Blatt:* `XBMBattleDetail` hat eine Zeile je Kampf und eine Unterzeile je Gegner. Gelesen werden der
  Name (`BNpcName`) und die Schwäche (`XBMElement`). Die Reihenfolge der Spalten belegt EXDSchema, Zweig latest
  (abgerufen 05.11.2026, Werkzeugquelle): Name, Icon, Action1, Action2, Resist, Strength, Intelligence, PhysResistance,
  MagResistance, Constitution, Weakness. Die gebaute Lumina liest sie als `Unknown0` bis `Unknown10`; ihre benannte
  Fassung (`Experimental`) ist als vorläufig gesperrt (PendingExcelSchema), wie bei `XBMPet`. Probe: Der Knochen-Ritter
  (Zeile 1, Unterzeile 0) trägt 7 = Schlag, wie unter *Die Bretter*, *Erstes Brett*.
- *Der laufende Kampf:* Im Brett und im Kampf ist es die Zeile, die die meisten anwesenden Gegner nennt (nach `NameId`),
  bei Gleichstand die mit den wenigsten Gegnern. Nennt eine alle, ist es also sie; ein Anwesender, den kein Blatt
  führt (ein Helfer mit eigenem Namen), verdeckt den Kampf nicht. Wer beim Erkennen anwesend ist, gilt als „zu Beginn"; wer in der Zeile steht und
  in diesem Kampf noch nicht zu sehen war, als „kommt noch" – ein Gekommener, der fällt, kommt nicht wieder. Nach dem
  Kampf wird neu erkannt.
- *Was ein Begleiter trifft:* Dressur und Entfesseln (`FamiliarProfile`) je mit ihrem Element (`Action.Aspect` Feuer bis
  Wasser) oder, bei physischem Aspekt, ihrer Angriffsart (Hieb, Stich, Schlag). Zugeordnet wird über die englischen Namen
  von `XBMElement` und RSRs Aufzählungen `Aspect` und `AttackType`, ohne eigene Zahl. Ein Zauber ohne Element trifft
  keine Schwäche.
- *Selbstprüfung beim Betreten:* Eine Zeile „crucible: … fights … read" nennt, wie viele Kämpfe und Gegner gelesen sind,
  und als Probe die Schwäche des ersten Gegners. Fehlt sie oder steht dort 0, ruhen die Regeln dieser Stufe, und die
  Zeile sagt es. Erkennt RSR einen Kampf, nennt eine Zeile die Anwesenden und die Kommenden mit ihrer Schwäche.
- *K2, gebaut:* In der Hornwahl nach Lage (B3, unter „Choose the battlehorn by the situation") wird ein bereites Horn im
  Zyklus übersprungen, dessen Begleiter die Schwäche eines kommenden Gegners trifft und keine der Anwesenden. Das gilt
  nur, solange ein anderes, nicht gehaltenes Horn bereit ist; sonst kommt er und ersetzt einen Begleiter draußen.
  Warum nicht länger: „K2 – Horn für spätere Gegner aufheben“, *Abwägung im Kampf*. Erscheint ein Kommender, dessen
  Schwäche ein bereiter Begleiter trifft, wird dieser zuerst gerufen – nach Gefahr (Konzept 01, „B2 – Gefahr zuerst“)
  und dem Aufhalten eines Rudels (Konzept 01, „C1 – Aufhalten zählt als Schutz gegen ein Rudel“). Eine Zeile nennt das
  Halten einmal je Kampf und Horn und den Ruf.
- *Im Kampf:* Seelenlose (Stich), Raptor auf einem Horn (Entfesseln Feuer), Sukkubi (Feuer) nach 45 s. Der Raptor
  bleibt im Zyklus zurück, solange ein anderes Horn bereit ist, und kommt, sobald die Sukkubi erscheinen.
- *Beim Anziehen (A581; sein Hinweis vom 05.11.2026: „raptor für feuer, wo noch keine adds waren, die gegen feuer
  allergisch sind"):* Der erste Begleiter kommt mit dem Anziehen, Sekunden bevor das Spiel den Kampf meldet. Bis zur
  Meldung gilt der Kampf, den das Hornfenster zuletzt nannte (`CrucibleBoard.Upcoming`), mit den Gegnern, die gerade in
  der Gegnerliste stehen (`PresentNow`); wer aus seinem Blatt dort fehlt, kommt noch. Ohne Hornfenster (kein Kampf
  genannt) ist bis zur Meldung kein Kampf bekannt, und K2 hält nichts zurück – so kam am 05.11.2026 der Raptor um
  21:05:38, der Kampf begann 21:05:42, die Sukkubi 21:06:34.

#### K1 bis K3 zur Laufzeit: Zuschlag und Reihenfolge

(A549, gebaut; Daten in `CrucibleBoard`):
- *Elemente eines Begleiters* (A718): Welche Schwächen Trick, Release und Auto-Angriff eines Begleiters treffen, liest
  RSR aus dem Aktionsblatt und, sobald ein Treffer der Aktion gesehen wurde, aus dem Treffer (A582). K2 und die
  Teamempfehlung lesen das je Begleiter zusammengefasst und neu, sobald ein Treffer die Elemente einer Aktion anders
  gelehrt hat; ohne das blieb die erste Zusammenfassung der Sitzung stehen (Fall A718). Für die Begleiter nennt das
  Blatt Aspekt und Angriffsart (alle 50 Auto-Angriffe, ffxiv-datamining 52a72b3), der Fall ist also selten.
- *K1, Zuschlag gemessen* (A549, neu gefasst A582): Keine Quelle nennt ihn; consolegameswiki, Eorzean Tavern,
  fullboosts und mmogah sagen nur, dass Schwächen zählen (05.11.2026). RSR misst ihn an jedem Treffer von dir und deinen
  Begleitern auf einen Gegner des laufenden Kampfs, je Aktion und Brett.
  - *Was ein Treffer trifft, sagt der Treffer:* Das Spiel meldet je Treffer im Effekteintrag Element und Angriffsart
    (zweiter Parameter: oben das Element, Feuer 1 bis Wasser 6, Ohne 7; unten die Angriffsart, Hieb 1, Stich 2,
    Schlag 3, Magie 5; ECommons `EffectEntry.AttackType`, im ACT-Mitschnitt das dritte Byte der Flaggen). Das
    Aktionsblatt führt bei deinen Äxten und deinem Auto-Angriff keine Angriffsart; das Spiel trifft mit ihnen als Hieb
    (0x71 bei jedem Axthieb und jedem deiner Auto-Angriffe auf Brett 1, 05.11.2026). Bei Dressur und Entfesseln stimmen
    Blatt und Treffer überein (Frostiger Atem 0x25 Eis, Fauliger Atem 0x15 Feuer, Gnadenloser Prankenhieb 0x71 Hieb);
    die Auto-Angriffe der Begleiter sind eigene Aktionen mit eigenem Element (Cu Sith Stich, Raptor und Fliegenfalle
    Eis, Pugil Wasser, Riesenwurm Erde).
  - *Gezählt* werden Aktionen mit fester Potenz: einer einfachen im Wirktext (`ActionTooltip.TryPlainPotency`) oder
    Auto-Angriffe (Kategorie Auto-attack). Die Dressuren steigen mit dem TP des Begleiters und bleiben draußen.
  - *Verglichen* wird je Aktion der Schaden auf schwache Gegner mit dem auf andere derselben Abwehrstufe aus dem Blatt
    (`PhysResistance` bei Hieb, Stich, Schlag und Art 4, im Blatt `AttackType` 射, die K8 in Regel 6 wie diese als
    physisch führt; sonst `MagResistance`. Ob das Spiel Art 4 gegen die physische Abwehr rechnet und ob ein Treffer im
    Crucible sie trägt, ist unbelegt). So fallen Stärke und Rang des Begleiters und die Abwehr der Gegner heraus. Die
    Abwehr wiegt: Derselbe Auto-Angriff des Schleims traf die Terrormilbe (Abwehrstufe 2) mit 57, die Seelenlose
    (Abwehrstufe 5) mit 37.
  - Der Zuschlag ist das Mittel der Verhältnisse, gewichtet nach der kleineren Zahl der Treffer, gehalten gegen den
    Anfangswert +27 % mit dem Gewicht von 50 Paaren (A1250).
  - *Der Anfangswert* +27 %: gemessen in seinen Mitschnitten vom 04. und 05.11.2026 an 18
    Paaren gleicher Abwehrstufe, gewichtet 1,271 (Hiebe auf das Pisco-Dämonen-Ebenbild gegen die Knochen +26 bis +30 %,
    Schildansturm als Schlag auf die Knochen gegen das Pisco +28 bis +30 %, Eis der Fliegenfalle auf die Terrormilbe
    gegen den Oger +26 %; A582). Eine Messung, keine Spielangabe. Über zehn Sitzungen auf drei Brettern (26 Mitschnitte, Stand
    22.12.2026) lagen die Werte mit vielen Paaren dicht dabei: +26 % (805 Paare), +33 % (408), +24 % (99).
  - Eine Zeile nennt den ersten Messwert je Brett.
  - *Warum neu gefasst* (A582): Auf Brett 1 maß RSR am 05.11.2026 in fünf Kämpfen keinen Zuschlag. Die Äxte galten ohne
    Angriffsart, die Dressuren haben keine feste Potenz, die Auto-Angriffe keine im Text; übrig blieben einige
    Entfesseln, und keines traf beide Arten. Was den Zuschlag liest, lief ohne ihn: K1 in der Hornwahl, K6 auf dem
    Hornfenster, K3, die Reißzähne (K8) und die Flutwelle (A558). Im ersten Kampf belegte RSR die Hörner mit Raptor,
    Riesenwurm und Cu Sith gegen die schlagschwachen Knochen, obwohl der Büffel (Dressur Schlag, Entfesseln betäubt das
    Rudel) im Kader stand; in den Kämpfen 3 bis 5 rief es den Begleiter, der die Schwäche traf, zuerst (Cu Sith gegen
    das Pisco, Raptor gegen die Milben, Fliegenfalle gegen den Oger): Er bekam den kurzen Einsatz statt des langen.
- *K1 in der Hornwahl (B3):* Der Wert einer Dressur zählt jeden getroffenen Gegner mit dem Zuschlag auf den Anteil des
  Begleiterschadens, der seine Schwäche trifft („K1 über alle Schadensquellen"). Der passende Begleiter bleibt so
  länger draußen.
- *K3, Zeit bis zum Fall:* Seine LP geteilt durch deinen Schaden je Sekunde mal (1 + Zuschlag × Anteil). Der Schaden
  je Sekunde ist der ohne Schwächezuschlag und für alle Gegner derselbe; so zählt der Zuschlag einmal, und in der
  Reihenfolge entscheiden die LP geteilt durch (1 + Zuschlag × Anteil). Der Anteil ist der Teil deines Schadens
  in diesem Kampf, den Aktionen mit seiner Schwäche brachten. Gemessen, ohne Annahme, wer mehr Schaden macht.
- *K3 vor der ersten Messung:* Hat noch kein Gegner getroffen, reiht RSR im Crucible nach dem größeren Wert aus Stärke und
  Intelligenz des Blatts geteilt durch die LP. Bei Gleichstand und außerhalb des Crucible gilt: wenigste LP zuerst. Die
  Blattwerte sind Stufen von 1 bis 4, kein Schaden; sie ordnen nur, bis die Messung da ist.
- *Gegenthese 1 (Abwehr):* Die Abwehr schwacher und anderer Gegner unterscheidet sich und verzerrt den Zuschlag.
  Widerlegt (A582): Verglichen wird nur innerhalb derselben Abwehrstufe; die 18 Paare streuen von 1,21 bis 1,40,
  physisch wie magisch.
- *Gegenthese 2 (Anfangswert):* Der Wert von Brett 1 (Stufe 30) gilt auf anderen Brettern nicht. Widerlegt für Brett 2,
  Brett 3 und das Erste Meisterbrett durch die Messung oben. Weicht ein anderes Brett ab, wiegt seine Messung ab 50
  Paaren mehr als der Anfangswert.
- *Gegenthese 3 (Störgrößen):* Das Verhältnis gleicht Stärke, Rang und Abwehr aus, nicht was sich zwischen zwei Treffern
  ändert: kritische Treffer und zeitweise Schadensstärkungen (Bestien-Stärkungsmittel +30 %, High Wire +10 bis 15 % je
  Stapel, Guerrilla Tactics +18 %). Treffen sie schwache und andere Gegner ungleich oft, verschieben sie den Zuschlag.
  Zutreffend, aber klein: Ohne kritische und direkte Treffer verfehlte der Wert einer Sitzung den der anderen im Mittel
  um 6,9 Punkte, mit ihnen um 8,0. Der Fehler kommt aus der Zahl: Sitzungen mit höchstens 16 Paaren maßen +9 bis +27 %.
  Verworfen: nur Treffer ohne Krit und ohne Stärkung zu vergleichen (kostet rund 60 % der Paare). Gegen den Anfangswert
  mit 50 Paaren gehalten sinkt der Fehler auf 2,8 Punkte. Preis: Ein Brett mit wirklich anderem Zuschlag wird erst
  mit vielen Paaren erkannt.
- *Ausgeliefert, und nichts ändert sich?* Wählen die Hörner und das Ziel ohnehin den Schwächentreffer, ändert der Zuschlag
  nichts. Auf Brett 1 änderte er drei Rufe und eine Hornbelegung („Warum neu gefasst"). Fehlt auf einem Brett jedes gleich gepanzerte
  Paar, bleibt der Rückfall; die Zeile zum ersten Messwert fehlt dann.
- *K1 über alle Schadensquellen* (A586): Ein Begleiter schlägt mit vier Quellen zu – Auto-Angriff, Dressur,
  Entfesseln, Scheidender Schlag. Auf Brett 1 (04. und 05.11.2026, alle Begleiter zusammen, 74.200 Schaden) trugen die
  Auto-Angriffe 32 %, Scheidender Schlag 32 %, Entfesseln 19 %, die Dressur 18 % (je Begleiter: Auto-Angriffe 17 bis
  57 %, Dressur 7 bis 43 %). Grund (Fall A586): Zählte der Wert eines Begleiters (B3, K6) die Schwäche nur über Dressur
  und Entfesseln, zählte K6 sie für den ganzen Begleiter: Der Raptor (Dressur Eis) galt gegen die Milben voll als
  Schwächentreffer, die Fliegenfalle (Dressur Wind, Auto-Angriff Eis) gar nicht.
  - *Was gilt:* Der Zuschlag wirkt auf den Teil des Schadens, dessen Quelle die Schwäche trifft: Wert × (1 + Zuschlag ×
    Anteil). Anteil = Summe der Anteile der Quellen mit diesem Element, geteilt durch die Summe der Quellen, die der
    Begleiter auf diesem Horn hat (Entfesseln nur auf einem Horn, das One with Nature dafür verbraucht); Scheidender
    Schlag trifft nie (ohne Element). Die Anteile misst RSR an den Treffern aller Begleiter seit dem Laden; bis jede
    Quelle getroffen hat, gelten die Anteile von Brett 1.
  - *Auto-Angriff:* `XBMPet.Action` (Lumina `Unknown5`, neben `Pet`; EXDSchema latest: Description, TrickDescription,
    TemperedDescription, Icon, Pet, Action, …), erkannt als die Spalte, deren Zeilen alle auf einen Auto-Angriff
    zeigen. Sein Element zählt auch für K2 (wen der Begleiter trifft) und K7 (welche Schwächen der Kader deckt).
  - *Im Kampf (Brett 1):* Gegen die Milben (Eis) zählt der Raptor (Dressur Eis, Auto-Angriff Eis, Entfesseln Feuer) mit
    einem Anteil von 0,50 auf einem Entfessel-Horn, die Fliegenfalle (Auto-Angriff Eis) mit 0,32; gegen die Seelenlose
    (Stich) Cu Sith über seine Auto-Angriffe mit 0,32, ohne sie gar nicht.
  - *Gegenthese:* Die Anteile je Begleiter weichen stark ab (Schleim 57 % Auto-Angriff, Raptor 17 %). Nicht widerlegt;
    gemessen wird über alle Begleiter, weil je Begleiter die Treffer eines Bretts nicht reichen. Der Fehler verschiebt
    nur, wie stark eine Schwäche zählt, nicht ob.

### K4 – Unterbrechen

(A583). Unterbrochen wird über Borrow (Borgen): Bei einem Seelen-Begleiter wird Bestienkönnen (Beast Mode) zu Soul Crush
(Seelenschmerz), „Interrupts the use of a target's action", bei Erfolg 1.000 statt 300 Potenz und 100 TP (Wirktext
44902, xivapi v2). Seelen-Begleiter sind die fünf, die `XBMPet.InflictsInterrupt` markiert: Kobalos, Dullahan, Golem,
Spriggan, Eisgolem (ffxiv-datamining `XBMPet.csv`, 05.11.2026); eorzeantavern (Dullahan) und icy-veins (Spriggan, Golem,
Eisgolem) nennen Soul Crush als den Unterbrecher des Bretts (05.11.2026, Gemeinschaftsquellen). Ihre Dressuren und
Entfesseln unterbrechen nicht; ihre Texte schweigen dazu (A557).
- *Gebaut:* Soul Crush geht zuerst auf einen Gegner, dessen Zauber das Spiel als unterbrechbar meldet, sonst auf das
  Ziel nach W4 (Konzept 01, A486).
- *Welche Kämpfe, gebaut (A587):* Kein Blatt sagt es; das Spiel meldet es mit dem Zauber (`IsCastInterruptible`). RSR
  merkt sich im Brett jede Gegnerart (BNpcName), die unterbrechbar zaubert, über alle Sitzungen
  (`InterruptibleCasterKinds.json`, wie die schlafresistenten Arten: Zählung, nur steigend; eine Zeile beim ersten Mal
  je Kampf). Über Spielversionen ohne Widerlegung: Ob eine Art in einem Kampf unterbrechbar zaubert, ist nicht sicher
  – sie kann vorher fallen, und manche Zauber kommen nur in bestimmten Lagen [Schätzung: die Wiederbelebung der Lamia
  erst nach einem Tod]. Die Sichtungsregel der gelernten Listen (Konzept 13, „Stufe 4: Sperren nach Regel 6“, 4c)
  widerlegte eine einmal gesehene Art nach zwei ruhigen Kämpfen, und dann fehlte der Unterbrecher, wenn der Zauber
  doch kommt. Ein Fehlurteil kostet hier das Leben (Confound unten), das Behalten einen Platz im Kader; ein Patch, der
  eine Art nicht mehr unterbrechbar zaubern lässt, ist [Schätzung: selten]. Preis: ein Unterbrecher im Kader für eine
  Art, die ein Patch entschärfte.
- *Zweite Quelle, gebaut (A1215):* Ein Kampf gilt als unterbrechbar, wenn eine seiner Gegnerarten gelernt ist oder
  BossModReborn sie als Wirkenden eines unterbrechbaren Zaubers auf diesem Brett nennt. BossModReborn (e5bdd0b,
  18.12.2026, Werkzeugquelle) empfiehlt in neun Crucible-Modulen die Seelen-Kinship, je mit dem Zauber, den Soul Crush
  unterbrechen soll: Brett 1 Ossify des Bone Knight (Modul Bone Bishop) und Fanaticism der Succubus Mage (Pas de Seul);
  Brett 2 Rallying Cheer (Younger Tablitaur Piece) und Void Paralyze des Demon Piece (Aetheric Charge Piece); Brett 3
  Dreadwash des Sahagin Piece (Ymir Piece) und Caustic Vomit des Pullet Piece (Zu Piece); Brett 4 Confound
  (Administrator Piece: „you will get confused for 12 seconds and most likely die"); Brett 5 Raise des Lamia Piece
  (Medusa Piece) und Camaraderie des Cyclops Piece mit Rupture der Schleime (Gigantis Piece). Die IPC liefert je Modul
  den Brettinhalt (GroupID), den Hauptgegner als englischen Namen (BNpcName in Title Case) und den Grund als Text,
  keine Gegnerart-Id. Wirkende sind die im Grund mit „'s" genannten, ohne solche der Hauptgegner; eine Gegnerart eines
  Kampfs dieses Bretts, deren englischer Name ohne Rücksicht auf Groß- und Kleinschreibung einem Wirkenden gleicht,
  macht den Kampf unterbrechbar. Auf das Brett beschränkt, weil Namen über Bretter wiederkehren (Bone Bishop in den
  Kampfzeilen 1 und 14, XBMBattleDetail über xivapi v2, 19.12.2026). Über den Hauptgegner allein fände Aetheric Charge
  Piece keinen Kampf: Sein Name (BNpcName 14560, „aetheric charge") steht in keiner Kampfzeile, der Demon Piece in
  Zeile 12; die übrigen acht Hauptgegner stehen in ihren Zeilen (Administrator Piece in Zeile 27). Grenze: Ein
  Gegnername, der als Teil in einem längeren Wirkenden steht („mage" in „Succubus Mage's"), zählte mit, auf demselben
  Brett [Schätzung: kein solches Paar in den Kampfzeilen]. Die gelernte Liste bleibt die erste Quelle: Sie deckt jedes
  Brett, auch ohne Modul und nach einem Patch, den BossModReborn noch nicht kennt. Ändert sich die Menge der von
  BossModReborn benannten Kämpfe, schreibt RSR eine Zeile in die Spur („BossModReborn names an interruptible caster in
  battles …").
  *Falsifikation:* (1) *Kein Defekt:* widerlegt – im ersten Lauf auf Brett 4 fehlte der einzige Seelen-Begleiter bei
  Confound (K11, *Erster Lauf und Maß*). (2) *Option falsch – die Seelen-Kinship heißt nicht immer Unterbrechung:* In
  allen neun Modulen beginnt der Grund mit „Interrupt"; Soul Crush ist das Einzige, was die Seelen-Gattung über andere
  Gattungen hinaus bringt (*Gegenthese 1*). Nennt ein künftiges Modul sie aus anderem Grund, gilt sein Kampf als
  unterbrechbar; Preis wie Gegenthese 2. (3) *Ausgeliefert, und nichts ändert sich?* Ohne BossModReborn oder mit
  abgeschalteter IPC ist die Liste leer, und es bleibt beim Lernen; ebenso ohne Seelen-Begleiter oder ohne Horn, das One
  with Nature für Borrow verbraucht.
- *Hornfenster (K6):* Ist der anstehende Kampf unterbrechbar (gelernte oder von BossModReborn genannte Art), zählt ein Seelen-Begleiter auf einem
  Horn, das One with Nature für Borrow verbraucht, als Unterbrecher: in der Wahl nach den verlangten heilenden oder
  schützenden und dem passenden Typ, vor dem Schaden. Grund: Ein gestoppter Confound erspart die Verwirrung, ein
  gestopptes Raise eine zurückgeholte Lamia, ein gestopptes Verknöchern den Schadensbonus des Ritters.
- *Kader (K7):* Ist ein Kampf des Bretts unterbrechbar oder empfiehlt BossModReborn für einen Gegner des Bretts die
  Seelen-Kinship, nimmt die Empfehlung nach den Begleitern für den Boss
  einen Seelen-Begleiter auf, sofern er freigeschaltet ist.
- *Gegenthese 1:* Die Seelen-Art bringt sonst wenig (Borrow statt Entfesseln). Teilweise: Gewählt wird er nur für
  Kämpfe mit gelernten Arten, und nur einer; das Horn mit Borrow ist ohnehin eingestellt (ab Werk das dritte).
- *Gegenthese 2:* Ein Zauber, der nur manchmal unterbrechbar ist, macht die Art dauerhaft zum Grund. Nicht widerlegt;
  der Preis ist ein Seelen-Begleiter statt eines stärkeren Schadensbegleiters in diesen Kämpfen.
- *Optionen:* (0) Nullvariante: kein Unterbrecher in Kader und Hornfenster; Soul Crush nur, wenn ein Seelen-Begleiter
  zufällig auf dem Horn mit Borrow steht – ein Confound auf Brett 4 verwirrt dich dann 12 s. (A) Die Liste aus
  BossModReborn statt des Lernens – verworfen: Sie deckt nur Bretter mit Modul und altert mit jedem Patch, ohne dass
  RSR es merkt. (B) Die Arten im Brett lernen, nur steigend. (C) Lernen mit der Sichtungsregel der gelernten Listen
  (Konzept 13, „Stufe 4: Sperren nach Regel 6“, 4c) – verworfen: Ein Fehlurteil kostet hier das Leben, das Behalten
  einen Platz im Kader (*Welche Kämpfe, gebaut (A587)*). (D) Gebaut: (B) mit BossModReborn als zweiter Quelle
  (*Zweite Quelle, gebaut (A1215)*).
- *Abwägung im Kampf:* (B) stärkt: Sie deckt jedes Brett, auch ohne Modul, und altert nicht mit dem Patch, weil RSR jede
  Art bei ihrem Zauber lernt. Schwäche: Im ersten Lauf eines Bretts kennt sie die Art erst mit ihrem ersten Zauber; auf
  Brett 4 kam der einzige Seelen-Begleiter so in den Kämpfen vor dem Administrator auf ein Horn und fehlte bei
  Confound. Chance: Jede Art bleibt gelernt, nur steigend. Bedrohung: Ein Zauber, der nur manchmal unterbrechbar ist,
  hält einen Platz (Gegenthese 2). (D) nimmt (B) die Schwäche des ersten Laufs für jeden Kampf, den ein Modul nennt,
  und behält ihre Stärke; ihr zusätzlicher Preis ist eine Art, die BossModReborn falsch führt: Sie hält den
  Seelen-Begleiter in ihrem Kampf auf dem Horn mit Borrow und, wo er knapp ist, in den Kämpfen davor zurück – dieselbe
  Bedrohung wie Gegenthese 2, weil keine Quelle eine Art widerlegt. (0) kostet auf Brett 4 die Verwirrung durch
  Confound, (A) altert unbemerkt, (C) riskiert ein Fehlurteil mit dem Leben. Es überwiegt (D): Ihr Preis ist ein Platz
  im Kader und auf dem Horn, der von (0), (B) im ersten Lauf und (C) ein Leben.
- *Falsifikation:* (1) *Kein Defekt, weil der Tod des Wirkenden den Zauber ohnehin stoppt:* In allen ausgewerteten
  Abbrüchen war es so (*Sonde*), gemessen aber nur auf Brett 1 (05. und 07.11.2026); ob die Wirkenden von Confound und
  Raise auf Brett 4 und 5 vorher fallen, ist unbelegt, und dort kostet ein Fehlurteil das Leben. Nicht widerlegt; die
  Regel bleibt, ihr Preis ist ein Platz im Kader. (2) *Option falsch:* Ein Zauber, der nur manchmal unterbrechbar ist,
  macht die Art dauerhaft zum Grund (Gegenthese 2); dass Soul Crush im Spiel unterbricht, sagt der Wirktext (44902),
  keiner der ausgewerteten Mitschnitte zeigt es. (3) *Ausgeliefert, und nichts ändert sich?* Vor dem ersten Kampf gegen
  eine Art kennt RSR sie nur, wo BossModReborn läuft und ein Modul sie nennt; ohne Seelen-Begleiter im Bestiarium
  bleibt die Wahl, wie sie war. Sein Bestiarium führt
  spätestens seit 07.11.2026 einen Kobalos (A662).
- *Sonde (A557):* Meldet der Server im Brett den Abbruch eines gegnerischen Casts (ActorControl 15), schreibt RSR die
  letzte eigene Aktion auf diesen Gegner mit den Effektarten ihrer Einträge und dem Abstand in die Spur. Am 05.11.2026
  vier Abbrüche, keiner durch eine Unterbrechung: drei mit viertem Wert 0, einer (Pisco-Dämonen-Ebenbild, viertem Wert
  1) 0,05 s vor dem Ende des Kampfes, also sein Tod; die Effektarten 3, 62 und 27 seines Schildspalters (44885) sind
  Schaden, ein in ECommons unbenannter Typ und „StartActionCombo" (ECommons 74af164). Die Effektart „Interrupt" führt
  ECommons als 75, BossModReborn als 76; welche gilt, kann sein Spielprogramm (`ffxiv_dx11.exe`, Upload 05.11.2026)
  entscheiden, sobald eine Regel sie liest. Am 07.11.2026 (18:08) 17 Abbrüche: zehn mit viertem Wert 0, nach denen die
  Wirkung kam (Tödliche Durchbohrung traf 0,3 s danach; ACT „Cancelled"), und sieben mit 1 (ACT „Interrupted"), jeder
  mit dem Tod des Wirkenden – sein letzter Treffer überstieg seine LP, die Todeszeile folgte 2 s später (A665). Der
  vierte Wert 1 ist der Tod, keine Unterbrechung; eine Unterbrechung durch einen Begleiter zeigt keiner der
  ausgewerteten Mitschnitte (A557, A665).

### K5 – Zustände

(A589). *Daten:* Jeder Gegner eines Kampfes verweist auf eine Zeile von `BNpcResist` (`XBMBattleDetail.Resist`, Lumina
`Unknown4`); sie sagt je Zustand, ob er ihn abwehrt – in der Reihenfolge von EXDSchema Slow, Petrify, Paralysis,
Interrupt, Blind, Poison, Stun, Sleep, Bind, Heavy, Death (Lumina `Unknown0` bis `Unknown10`; ffxiv-datamining
`BNpcResist.csv`, 05.11.2026). Welche Zustände ein Begleiter setzt, sagt `XBMPet` (`InflictsSlow` bis `InflictsDeath`,
dieselbe Reihenfolge). Über alle 122 Gegner der Bretter: offen für Slow 54, Poison 53, Death 42, Heavy 41, Stun 40,
Blind 33, Bind 31, Petrify 23, Paralysis 22, Sleep 18, Interrupt 12; die Endgegner und die meisten Elitegegner wehren
alles ab außer Poison, Blind oder Heavy.
- *Gebaut, Stufe 1 – ein stoppendes Entfesseln zählt nur gegen Anfällige:* Ein Entfesseln, das stoppt (C1: Stun, oder
  Petrification und Deep Freeze, beide als Petrify geführt – das Blatt markiert die Chimäre, deren Entfesseln
  „deeply freezes", als `InflictsPetrify`), gilt im Crucible weder als Schutz vor einem Rudel noch als passend (K6),
  wenn ein Gegner des Kampfes den Zustand laut Blatt abwehrt, und wird beim Ansturm nicht vorgezogen (C1), wenn einer
  der Angreifer ihn abwehrt. *Im Kampf:* Auf Brett 1 sind nur Schattenmilben-Ebenbild und Sukkubus-Ritterin für Stun
  offen. Grund (Fall A589): Ohne diese Prüfung zählte K6 den Büffel vor jedem Rudel als schützend und passend, und C1
  zog ihn beim Ansturm vor, bis `StunWatch` die Immunität nach dem ersten Versuch gelernt hatte – gegen Knochen-Ritter
  und -Bischof, Irrlichter und Pisco-Dämon verpufft sein War Cry (aus Code und Blatt abgeleitet; in seinen
  Mitschnitten kam der Büffel auf Brett 1 nicht vor). Mit der Prüfung kommt an seiner Stelle ein Begleiter, der heilt
  oder schützt, oder der mit dem meisten Schaden. *Gegenthese 1:* Ein Gegner fehlt im Blatt (Zufallsfeld). Dann gilt
  die gelernte Immunität (`StunWatch`). *Gegenthese 2:* Das Blatt irrt. Die gelernte Immunität bleibt daneben; ein
  Gegner, den das Blatt offen nennt und der doch abwehrt, fällt nach dem ersten Versuch heraus.
- *Gebaut, Stufe 2 (A644) – gesenkte Treffsicherheit nur gegen Anfällige:* Sticky Tongue und Ultrasonics zählen in B2,
  B5 und im Hornfenster (K6) nach einem Entfesseln, das schützt, und vor einem ohne Schutz (A1239; Konzept 01,
  „C4 – Gesenkte Treffsicherheit zählt als Schutz, wo sie beziffert ist“; `XBMPet` führt beide Begleiter als
  `InflictsBlind`). Im Crucible zählt es nur, wenn kein Gegner des Kampfes (vor ihm) bzw. keiner der kämpfenden Gegner
  (in ihm) laut `BNpcResist` Blind abwehrt. *Im Kampf:* Vor einem Rudel aus Gegnern, die Blind nicht abwehren, und
  einer Gefahr im Gebiet setzt das Hornfenster einen Begleiter mit Ultrasonics als den verlangten schützenden, wenn
  keiner da ist, der heilt, schützt oder stoppt; gegen ein Rudel, das Blind abwehrt, zählt er nur mit seinem Schaden.
- *Gebaut, Stufe 3 (A1242) – Elementarschutz nach den Aktionen des Blatts:* Strut (Erdschaden −15 %, 60 s) und Formic
  Pheromones (Wasser-, Erd- und Eisschaden −15 %, 60 s; beide heben ihn „occasionally“ ganz auf; Wirktexte 44946 und
  45008, xivapi v2, 22.12.2026) zählen, wo eine im Blatt genannte Aktion eines Gegners des Kampfes (vor ihm) bzw. eines
  der kämpfenden Gegner (in ihm) eines ihrer Elemente trägt oder ein Treffer dieser Gegnerart auf dich es in dieser
  Sitzung trug. Rang wie die gesenkte Treffsicherheit (Stufe 2; Konzept 01,
  C4): nach jedem, der heilt, schützt oder stoppt, vor einem ohne Schutz.
  - *Beleg der Zuordnung:* Die Treffer in den ACT-Mitschnitten tragen das Element im selben Zahlenwert wie das Blatt:
    Feuer 1, Eis 2, Wind 3, Stein 4, Donnerkeil 5, Aqua 6 (Aktionen 48622, 48621, 48624, 50930, 48620, 48626;
    22.12.2026).
  - *Messung (421 Kämpfe, 312 mit mehr als 200 Schaden auf dich):* In 43 Kämpfen waren über 30 % des Schadens Erde, in
    66 Wasser, Erde oder Eis. Vom Golem- und vom Lakhamu-Ebenbild kam nur Erdschaden (25 und 19 Kämpfe), vom
    Sahagin-Ebenbild 70 % Wasser, vom Frostdrachen-Ebenbild 49 % Eis.
  - *Im Kampf:* Gegen das Golem-Ebenbild nimmt dir der Dodo mindestens 15 % jedes Treffers ab. Bisher zählte er dort
    wie ein Begleiter ohne Schutz.
  - *Optionen:* (0) nie zählen – lässt diesen Schutz liegen. (A) gleichrangig mit Water Wall – verdrängte gegen einen
    Gegner, der nur mit einer von zwei Aktionen Erde wirkt, einen Schutz, der jeden Zauber mindert. (B) gebaut.
    *Preis:* Gegen einen reinen Erdgegner steht der Dodo hinter Water Wall, obwohl er dort fast so viel abhält.
  - *Falsifikation:* (1) *Kein Defekt:* widerlegt an der Messung. (2) *Option falsch, weil das Blatt je Gegner nur zwei
    Aktionen nennt:* Trifft zu, wo die Elementaraktion fehlt – beim Sahagin-Ebenbild nennt das Blatt weder Aqua noch
    Sturzflut (`XBMBattleDetail`, xivapi v2, 22.12.2026) –, deshalb zählen die gesehenen Treffer mit; bis zum ersten
    zählt der Schutz dort nicht. Nennt das Blatt eine Aktion, die nicht fällt, kommt er nur, wo kein belegter da ist. (3) *Ausgeliefert, und nichts ändert sich?* Ohne Dodo und
    Treiberameise im Kader.
- *Gebaut, Stufe 4 (A1258) – der Albtraum der Eichelbombe gegen Anfällige:* Das Gegnerblatt hat keine Spalte für
  Albtraum; `XBMPet` führt den Baumschrat in derselben Zustandsspalte (Sleep) wie das Schaf. Seine Dressur zählt deshalb als stoppend,
  wo kein Gegner des Kampfes (vor ihm) bzw. kein Angreifer (in ihm) Schlaf abwehrt, und was die Sitzung selbst zeigt,
  schlägt das Blatt. Die Regel und ihre Belege: Konzept 01, C1, „Albtraum der Dressur zählt als Aufhalten“.
- *Nicht gebaut, mit Grund:* Slow (Regurgitate, Bad Breath, Formic Pheromones), Paralysis (Pins and Nails, Charged
  Whisker, Bad Breath) und Blind ohne Zahl beziffert kein Text („Afflicts targets with Slow"; die Statustexte 9, 15,
  17 nennen keine Größe). Als Schutz gezählt, könnten sie einen Begleiter vom Horn drängen, der nachweislich heilt
  oder schützt – im Kampf ein Verlust an Sicherheit, den kein Beleg aufwiegt; als Schaden zählen sie weiter. Formic
  Pheromones und Strut mindern Elementschaden und zählen außerhalb des Crucible nicht als Schutz (Konzept 01,
  „C2 – Elementarschutz zählt nicht als Schutz“). Im Crucible nennt das Blatt je Gegner seine zwei Aktionen
  (`XBMBattleDetail`), und das Aktionsblatt führt je Aktion ein Element (`Action.Aspect`, xivapi v2, 17.12.2026).
  Im Crucible zählen sie deshalb als halber Schutz (*Gebaut, Stufe 3*). Sleep endet am nächsten Schaden, den die Flächen des Beastmaster sofort
  setzen; Death (Curse und Blighted Bouquet: „Small chance to afflict targets with Doom"; Tail Screw:
  „Small chance to reduce enemy HP to a single digit"; Wirktexte 45014, 45032, 45030, xivapi v2, 18.12.2026; nicht
  gegen Gegner höherer Stufe) ist ein zufälliger Fall des Gegners, also Schaden. Poison, Heavy und Bind schützen nicht: Gift ist Schaden, Gewicht und Fessel halten nur die Bewegung.
- *Optionen:* (0) Nullvariante: Ein stoppendes Entfesseln zählt gegen jeden Gegner, die Immunität lernt erst
  `StunWatch` nach dem ersten Versuch – der Büffel stünde auf Brett 1 vor jedem Rudel auf dem Horn (Fall A589). (A)
  Das Blatt `BNpcResist` vor dem Kampf, die gelernte Immunität daneben – gebaut, Stufe 1 und 2. (B) Jeder Zustand mit
  Wirkung zählt als Schutz, auch Slow, Paralysis und Blind ohne Zahl – verworfen (*Nicht gebaut, mit Grund*).
- *Abwägung im Kampf:* (A) stärkt: Das Blatt kennt die Abwehr vor dem ersten Einsatz, und kein Horn verpufft auf einem
  immunen Gegner. Schwäche: Irrt das Blatt oder fehlt es, trägt erst die gelernte Immunität (Gegenthesen 1 und 2 zu
  Stufe 1). Chance: Gegen die Endgegner bleibt Poison, Blind oder Heavy als Schutz. Bedrohung: Ein Patch ändert
  `BNpcResist`; die gelernte Immunität fängt es nach dem ersten Versuch. (0) verbraucht je Art einen Einsatz, (B) zählt
  Zustände ohne gemessene Wirkung als Schutz. Es überwiegt (A).
- *Falsifikation:* (1) *Kein Defekt, weil `StunWatch` die Immunität ohnehin lernt:* Widerlegt am Blatt – bis dahin
  verpufft je Art ein Einsatz auf einem Horn, das ein heilender oder schützender Begleiter hätte nehmen können (Fall
  A589, aus Code und Blatt abgeleitet, im Spiel nicht beobachtet). (2) *Option falsch, weil das Blatt irrt oder fehlt:*
  Die gelernte Immunität bleibt daneben (Gegenthesen 1 und 2 zu Stufe 1). (3) *Ausgeliefert, und nichts ändert sich?*
  Ohne einen der Begleiter im Kader, auf einem Horn ohne Entfesseln oder gegen Gegner, die Blind abwehren – die
  Endgegner wehren fast alles ab außer Poison, Blind oder Heavy, dort zählt Blind also.

### K6 – Hörner vor dem Kampf belegen

Im Brett öffnet das Spiel vor jedem Kampf das Hornfenster (`XBMPetParty`, `AgentXBMPetParty.Mode` 2); es behält die
Hörner nicht zwischen den Kämpfen und füllt sie selbst nur bei höchstens drei im Team (Daedalus 74659a6, 03.11.2026,
`CrucibleHornSetter`, Werkzeugquelle aus dem Spielbetrieb; Wiki). Dort belegt RSR die Hörner für den anstehenden Kampf,
ohne den Kampf zu starten; außerhalb des Crucible setzt B5 (Konzept 01) sie per Serverbefehl. Eingaben, Wahl (nach K1,
K2 und B5), Klicks und Spur: „K6: Hörner im Hornfenster“; die Sonde (A556, A561) schreibt eine Zeile, sobald das
Hornfenster aufgeht.

#### K6: Hörner im Hornfenster

(A561, A562, gebaut):
- *Wann:* Das Hornfenster ist offen (`AgentXBMPetParty` aktiv, `Mode` 2), außerhalb des Kampfes, die Einstellung „Set
  the battlehorns between fights for the next one" (B5) ist an; ihr Text nennt das Crucible. Ob RSR an ist, zählt
  nicht; K7, die Rast und der Laden laufen ebenso als Dienst außerhalb des Kampfes (Konzept 03, „Vierte Invariante").
  Grund (Fall A576): Lief die Wahl nur bei eingeschaltetem RSR, blieben die Hörner, wie sie standen, denn RSR war vor
  dem Hornfenster stets schon aus (30 s nach dem Kampf, Gebietswechsel; seine Meldung, 05.11.2026); ebenso K7, die
  Rast und der Laden.
- *Spur:* Schließt das Hornfenster, bevor RSR den anstehenden Kampf und den Kader lesen konnte, schreibt es einmal
  „Crucible horn screen: closed before the battle about to start and the team could be read - horns left as they were";
  die Hörner bleiben dann, wie sie stehen.
- *Eingaben:* der Kader in Fensterreihenfolge mit LP (`SelectedPets`, `PetCurrentHealth`, `PetMaxHealth`), die gewählten
  Plätze in Hornreihenfolge (`SelectedPetIds`), der anstehende Kampf (erste Kampfzeile der Feldliste, Art 3) und aus
  `CrucibleBoard` dessen Gegner mit Schwäche, ihre Zahl und ob es der Endkampf ist.
- *Wahl:* B5s Optionen und Wertung, je Horn mit dessen Einstellung für One with Nature, über den lebenden Kader:
  Endkampf wie ein Boss (zwei, die heilen oder schützen), Rudel nach der Zahl der Gegner aus dem Blatt, Schaden mal eins
  plus Schwächezuschlag mal Anteil der Gegner, deren Schwäche der Begleiter trifft (K1; vor der ersten Messung auf dem Brett der Rückfall von +27 %),
  nach Gefahr im Brett einer mehr, der heilt oder schützt (B5); die schon gewählten zählen als „behalten". Bei
  Gleichstand zuerst die Summe der LP-Anteile (Daedalus, Feldnotiz 30.10.2026: drei angeschlagene Begleiter auf allen
  Hörnern, der Beastmaster tankte und fiel), danach die Summe der synchronisierten Ränge (A579: der stärkere bei sonst
  gleicher Wahl); außerhalb des Crucible sind beide stets gleich, B5 ändert sich dort nicht. Ein Begleiter unter dem
  empfohlenen Rang des Bretts kommt nur in Frage, wenn weniger andere leben als Hörner da sind (A579, K7 „Leveln").
  Futter zählt (A662): Schaden mal seinem Futterfaktor – „Damage Dealt", physischer und magischer Schaden, Kritrate und
  Hast wie im Tempo (K13, *Tempo: Angriffswerte auf derselben Skala*, *Futter im Tempo*, A830) –; ob er den Einsatz
  übersteht, entscheidet *Übersteht den Einsatz*. Der Plan des Endkampfs ist dieselbe Wahl (K14). Spurzeile
  „Crucible horn screen: horns set for battle …".
- *Klicks:* Rückruf des Fensters mit `[1, Platz]`, einer, dann neu lesen. Ist die Auswahl kein Anfang der gewünschten
  Reihenfolge, wird der zuletzt gewählte abgewählt, sonst der nächste gewünschte gewählt; höchstens viermal so viele
  Klicks wie Hörner, dann eine Spurzeile und Schluss: Der ungünstigste Fall braucht zweimal so viele (jedes Horn einmal
  abgewählt und einmal gewählt), das Doppelte deckt Klicks, die das Fenster verschluckt (meine Ableitung). Ändert er die Auswahl selbst, bleibt sie für dieses
  Fenster. Den Kampf startet er.
- *Bereit (A580):* RSR liest und klickt erst, wenn das Fenster bereit ist: der Feld-Agent hat seine Einträge gebaut
  (`AgentXBMStageDetailList.AddonInitState` 2), der anstehende Kampf ist lesbar, das Fenster sichtbar. Vorher zeigt das
  Spiel noch die Hornplätze des vorigen Kampfes und leert sie Augenblicke später: Am 05.11.2026 öffneten vier von fünf
  Hornfenstern so (Sonde: „built 1", keine Kampfzeile, „horn positions 2 9 0"; 55 ms später leer). RSR hielt das Leeren
  für seine Handänderung und setzte in diesen vier Kämpfen nichts. Eine Änderung zählt erst als seine, wenn RSR die
  Auswahl des bereiten Fensters gesehen hat, und ein Leeren vor RSRs erstem Klick ist das Spiel. Wird das Fenster nie
  bereit, schreibt RSR das beim Schließen einmal in die Spur. Die Handerkennung der Belegung im Dungeon (B5) schweigt im
  Brett: Dort leert das Spiel die Hörner nach jedem Kampf, und sie hielt das für seine Hand.
- *Gegenthese 1 (Absturz):* BeastHelper dokumentiert einen Absturz durch nachgebaute Fensterereignisse. Der Rückruf mit
  Werten ist ein anderer Weg; Daedalus nutzt ihn im Spielbetrieb seit 22.10.2026. Nicht widerlegt bleibt: Ein Patch
  kann die Werte des Fensters ändern; die Prüfung nach jedem Klick hält dann an.
- *Gegenthese 2 (seine Wahl):* Er setzt die Hörner vielleicht selbst. Eine Handänderung hält; die Einstellung schaltet es
  ab.
- *Gegenthese 3 (angeschlagene Begleiter):* Gleicher Wert ist selten; ob ein Begleiter den Kampf übersteht, beantwortet
  erst K11 mit dem gemessenen Verlust je Kampf (Sonde A556, A561). *Gemessen (06.11.2026, Brett 1, A634, A637):* Der
  Schaden entschied jeden Kampf: Gigantoad lag in drei von fünf Kämpfen auf einem Horn, Spriggan, Morbol, Lamb und
  Apkallu in je zwei; Dodo, Treant und Mantis standen bis zum Endkampf mit vollen LP, Dodo nie auf einem Horn. Gekostet
  hat das nichts: Der größte Verlust eines Einsatzes war 343 (Lamb in Kampf 5), jeder gewählte Begleiter stand bei der
  Wahl darüber, keiner fiel, und die vollen hätten weniger Schaden gebracht. Ungenutzte LP am Ende des Bretts kosten
  nichts, ein schwächerer Begleiter kostet Schaden in diesem Kampf. Auf Brett 1 am 06.11.2026 stimmte der Kader, und die
  Nutzung kostete nichts; falsch war die Messung des Verlusts (A637, K11, „Abtreten ist kein Fall"). Einen Begleiter,
  der einen Einsatz nicht mehr übersteht, regelt *Übersteht den Einsatz*.
- *Übersteht den Einsatz* (A637): Liegen die LP eines Begleiters nicht über dem größten auf diesem Brett gemessenen
  Verlust eines Einsatzes, mal (1 − „Damage Taken" seines Futters; jedes Futter multipliziert wie bei Ausrüstung, meine
  Ableitung), könnte er in diesem Kampf fallen. Er zählt dann nicht als einer, der heilt oder schützt – seine Heilung
  endet mit seinem Fall –, und unter sonst gleichen Plänen gewinnt der mit mehr Begleitern, die den Einsatz überstehen,
  vor dem Schaden. Vor der ersten Messung überstehen ihn alle; außerhalb des Crucible ändert sich nichts.
  - *Im Kampf vorher:* Am 04.11.2026 stand die Fledermaus bis zum vierten Kampf bei 25 von 550 LP und zählte weiter als
    Heilerin; ein Einsatz kostete auf Brett 1 bis zu 310 (A585). Sie wäre beim ersten Treffer gefallen, ihre Heilung mit ihr.
    *Nachher:* Ein anderer, der heilt oder schützt und den Einsatz übersteht, nimmt ihr Horn; gibt es keinen, steht sie
    als Letzte dort, denn die Hörner füllen sich weiter.
  - *Gegenthese (ausgeliefert, und nichts ändert sich):* Auf Brett 1 vom 06.11.2026 ändert sich nichts – jeder Gewählte
    überstand seinen Einsatz. Die Regel greift erst, wenn ein Begleiter so weit gefallen ist; dann fehlt ohne sie der
    Heiler, mit dem B2 rechnet. Den Bedarf späterer Kämpfe außer dem Endkampf (K11, Bedarfsliste) trägt sie nicht.
- *Optionen:* (0) Nullvariante: Die Hörner bleiben, wie das Spiel sie lässt – es leert sie nach jedem Kampf und füllt
  sie selbst nur bei höchstens drei im Team; du setzt sie vor jedem Kampf von Hand, sonst ziehst du ohne die Wahl nach
  K1, K2 und B5 in den Kampf. (A) Belegen per Rückruf des Fensters, nach jedem Klick neu gelesen – gebaut. (B)
  Nachgebaute Fensterereignisse wie BeastHelper – verworfen: Dort ist ein Absturz dokumentiert (Gegenthese 1). (C)
  Wählen und den Kampf gleich starten – verworfen: Den Kampf startest du; eine Fehlwahl kostete sonst einen Kampf ohne
  deinen Blick.
- *Abwägung im Kampf:* (A) stärkt: Jeder Kampf beginnt mit der Wahl nach K1, K2 und B5, ohne Klick von dir. Schwäche:
  Ein Fenster, das nie bereit wird, bleibt leer; die Spur nennt es. Chance: Nach jedem Klick neu gelesen, fängt die
  Prüfung eine Abweichung, bevor der Kampf beginnt. Bedrohung: ein Patch an den Werten des Fensters (Gegenthese 1). (0)
  lässt die Hörner leer, wenn du nicht setzt; (B) trägt das bei BeastHelper dokumentierte Absturzrisiko; (C) nimmt dir
  den Blick vor dem Start. Es überwiegt (A).
- *Falsifikation:* (1) *Kein Defekt, weil du die Hörner ohnehin setzt:* Widerlegt – das Spiel leert sie nach jedem
  Kampf (*Bereit (A580)*), und vor der Behebung blieben sie liegen, weil die Wahl am Zustand von RSR hing (*Wann*, Fall
  A576). (2) *Option falsch:* Ein Patch ändert die Werte des Fensters, dann hält die Prüfung nach jedem Klick an
  (Gegenthese 1); der größte gemessene Verlust je Einsatz unterschätzt einen Kampf, dann fällt ein Begleiter, der als
  überstehend galt („Anforderungen und tragende Annahmen“, *Tragende Annahmen*). (3) *Ausgeliefert, und nichts ändert
  sich?* Bei ausgeschalteter Einstellung, bei einer Handänderung im bereiten Fenster und wenn das Fenster nie bereit
  wird – das schreibt RSR beim Schließen in die Spur.

### K7 – Kader vor dem Brett

(Loop vom 05.11.2026; seine Frage, ob RSR „auf wunsch begleiter auswählen" kann; seine Vorgabe: das Spielerlebnis vor
der Schwierigkeit der Umsetzung). *Optionen:* A nichts; B die Empfehlung zeigen, sobald das Teamfenster offen ist; C
dazu ein Knopf „übernehmen", der sie auf deinen Wunsch setzt; D ungefragt setzen. *Im Kampf und davor:* Unter A und B
wählst du 10 bis 15 Begleiter selbst und weißt nicht ohne Nachschlagen, welche Schwäche das Brett verlangt; unter C ein
Klick; unter D überschreibt RSR einen Kader, den du anders geplant hast. *Gegenthese 1 (Absturz):* BeastHelper
dokumentiert einen Absturz durch nachgebaute Fensterereignisse mit leerem Ereigniszeiger. Teilweise widerlegt: C nutzt
die Spielfunktionen, die das Fenster selbst ruft (`AgentXBMPetParty.TogglePet`, `ConfirmSelection`), prüft nach jedem
Schritt die Auswahl (`SelectedPets`) und hört bei einer Abweichung auf; ob sie aus einem Plugin heraus tragen, belegt
Daedalus im Spielbetrieb (`CrucibleRosterLoader`, 74659a6): Sie tragen, ein Begleiter kann abgelehnt werden
(„TogglePet(14) refused", 25.10.2026), dann geht es ohne ihn weiter; die Spur nennt jeden Schritt. *Gegenthese 2:* Das
Brett hat Abzweigungen und Zufallsfelder. Widerlegt: Das Blatt nennt alle Kämpfe des Bretts, Zufallsfelder ziehen aus
ihnen. *Gegenthese 3:* Ein Begleiter unter dem Rang des Bretts ist schwächer. Eingearbeitet: In der Empfehlung
entscheidet der Rang bei Gleichstand (`IsPetOverSyncedRank`, `GetSyncedRank`), und die Hornwahl setzt einen Begleiter
unter dem empfohlenen Rang nur ein, wenn weniger andere leben als Hörner da sind (K6); unter dem Ziel „Level“ kommen die
Nachzügler dagegen zuerst, und die Gefährdungsprüfung fängt die Schwäche ab („K7: Kader auf Wunsch“, „Leveln“,
*Gegenthese 1 (schwächer im Kampf)*). *Gegenthese 4 (Aufwand):* nach seiner Vorgabe kein Grund. *Ergebnis:* C,
entschieden (seine Frage zeigt den Wunsch, „auf Wunsch" schließt D aus): Wahl nach Abdeckung der Schwächen aller Kämpfe
des Bretts, gewichtet nach Zahl der Gegner, dazu die Rollen: die Heiler und Schützer, die B5 vor einem Boss verlangt,
und je Gattung, die eine Mechanik des Bretts verlangt, ein Begleiter (*Gattungen, die eine Mechanik des Bretts verlangt
(A971)*); Reihenfolge und Zahl: „K7: Kader auf Wunsch“, *Empfehlung*.
- *Gattungen, die eine Mechanik des Bretts verlangt (A971):* BossModReborn (a4fd07db9, 25.11.2026, Werkzeugquelle)
  nennt je Gegner des Crucible, welche Gattung eine seiner Mechaniken löst (`PreferredKinship`, 47 Angaben an 31
  Modulen, über `Crucible.PreferredKinships`; Upstream 7.5.8.11, 98ca4da98, zeigt die Liste nur an): Seelen-Begleiter
  unterbrechen (Soul Crush: Fanaticism, Ossify, Rallying Cheer, Void Paralyze, Confound …), Wellen-Begleiter nehmen
  Buffs (Quelling Wave: Damage Up nach Fanaticism oder Clear Mind, Blaze und Ice Spikes, Popoto Skin),
  Aschen-Begleiter reinigen (Scouring Ash: Gift, Lähmung, Blindheit, Erfrierung, Windburn), Gezieferlinge ignorieren
  Rückstoß (Vileskin: Typhoon, Shockwave, Tsunami, Landslip …). Deutsch heißen die Gattungen Biestling,
  Gezieferling, Wölkling, Saatling, Wogling (Welle), Schuppling, Ätherling (Seele) und Todling (Asche) (Addon 17741
  bis 17748, `language=de`). Die Rotation setzt
  ein (`InterruptAbility`, `DispelAbility`, `AntiKnockbackAbility`, Quelling Wave gegen jeden bannbaren Vorteil). *Regel:*
  Eine Gattung, die BossModReborn für einen Gegner des Bretts nennt (Brett über `XBMContent` →
  `ContentFinderCondition`, wie BossModReborns Gruppe), ist eine Rolle wie der Unterbrecher: nach den Heilern ein
  Begleiter je verlangter Gattung außer den Gezieferlingen (*Rückstöße*), in der Reihenfolge, wie viele Gegner des Bretts sie nennen; der Seelen-Begleiter
  kommt auch ohne BossModReborn, sobald RSR ein unterbrechbares Wirken gesehen hat. Die Rollen bilden den Kern
  (*Teamgröße nach Punkten*), und eine Rolle wird nur mit derselben Gattung getauscht. Die Begründung im Teamfenster nennt
  erste Mechanik aus BossModReborn und wie viele Gegner die Gattung verlangen. *Vertrag:* Die Gattung kommt über die IPC
  als Zahl (`BMRPreferredKinship.Kinship`, BossModReborns `BST.Kinship`) und wird in `BeastmasterKinType` gecastet –
  hier und für die Unterbrecher je Kampf (K4, *Zweite Quelle*). Am 19.12.2026 stimmen die Ordinale (None 0 bis Ash 8,
  Soul 7; BossModReborn e5bdd0b, `BossMod/Automation/Actions/Definitions/Melee/BST.cs`). Fügt BossModReborn eine
  Gattung ein oder ordnet um, empfiehlt der Kader still die falsche Gattung, und der Seelen-Begleiter wird für einen
  Kampf ohne Unterbrechung zurückgehalten und für den Kampf mit Confound nicht; kein Compiler und keine Laufzeitprüfung
  bemerkt es. *Durchgesetzt (A1216):* `check_bmr_contract.py` hält `BST.Kinship` gegen `BeastmasterKinType` wie
  `SpecialMode` und `PredictedDamageType`, Name gegen Name mit der Endung „kin“ (`Soul` ↔ `Soulkin`, `None` gleich),
  in beiden Richtungen; eine eingeschobene Gattung meldet es mit jedem verschobenen Ordinal. Aufwand: eine Zuordnung und
  Selbsttestfälle im vorhandenen Skript; Nutzen: Der Bruch wird in der Prüfung sichtbar statt im Kampf. *Im Kampf:* Brett 1 nennt Seele, Welle
  und Asche (Pas de Seul, Bone Bishop, Banemite, Piscodemon); ohne die Rollen käme der Seelen-Begleiter erst nach
  einer Sichtung und Welle oder Asche nur, wenn sie eine Schwäche träfen. Mit ihnen reinigt im ersten Lauf ein
  Aschen-Begleiter das Gift von Venom Web, und ein Wellen-Begleiter nimmt Damage Up, wenn Fanaticism durchgeht. Brett 2
  und die Meisterbretter nennen alle vier Gattungen, Brett 3 Seele, Asche und Geziefer, keine Welle (BossModReborn
  c23f880, 31.12.2026). *Preis:* höchstens drei Plätze für Gattungen, auf Brett 3 zwei; ein Begleiter, der heilt oder
  schützt, füllt seinen Gattungsplatz mit, sodass der Kern bei zwei oder drei bleibt (*Teamgröße nach Punkten*). Unter
  „Level“ behält jede Rolle ihren Begleiter auch über der
  Obergrenze des Bretts, bis zu drei Plätze weniger für Nachzügler, die leveln. Sicherheit vor Punkten, nach seiner
  Regel gewichtet mit der Wahrscheinlichkeit: Die genannten Mechaniken stehen im Ablauf des Gegners, sie kommen in
  jedem Kampf; dass sie schaden, ist für die Unterbrechungen, die Buffs und das Gift belegt. *Rückstöße (A1245):* Die
  Gezieferlinge zählen nicht als Rolle, auch wo BossModReborn sie nennt. In 24 ACT-Mitschnitten von den Brettern (225 Kämpfe) trafen
  dich 113 Rückstöße von 13 Gegnern; in den 5 s danach verlorst du je Gegner im Mittel höchstens 2 % deiner LP, und kein
  Rückstoß endete in deinem Tod. Gezieferpanzer, der ihn aufhebt, fiel in keinem der Kämpfe: Er braucht einen gerufenen
  Gezieferling auf einem Horn mit Borgen und muss danach noch nicht verbraucht sein. *Optionen:* (0) die Rolle behalten – ein
  Platz im Kader, unter „Score“ bei drei Begleitern die Bonusstufe der Teamgröße, ohne gemessenen
  Nutzen; (A) die Rolle je Gegnerart lernen, deren Rückstoß geschadet hat – ohne einen Fall gibt es nichts zu lernen;
  (B) keine Rolle – gewählt. *Preis:* Auf dem zweiten Brett ist ein Rückstoß gemessen, auf dem zweiten Meisterbrett
  keiner; schadet dort einer, fehlt der Gezieferling. Einer, der aus anderem Grund im Team steht, setzt Gezieferpanzer
  weiter gegen einen angekündigten Rückstoß ein. *Gegenthese 2:* Ohne BossModReborn oder mit einer Fassung ohne die
  Schnittstelle wählt RSR ohne die Gattungsrollen. *Gegenthese 3 (ausgeliefert, und nichts ändert sich):* Fehlt ihm
  ein Begleiter der Gattung, gibt es die Rolle nicht; die Wahl übernimmt er selbst (Option C). *Ausgeschlossen:* die
  Liste nur anzeigen (Upstreams Weg): Sie bliebe neben einer Empfehlung stehen, die sie nicht kennt.
- *Teamgröße nach Punkten (A698):* Ein kleineres Team bringt In Unterzahl I bis III (`XBMScoreBonus` 4 bis 6; Größen
  und Punkte unter *Boni*). Die Größen liest RSR aus den Bedingungen des Blatts („a team of 6 or 7 familiars"), die
  Punkte aus `XBMContent` (K15); `TeamSize` (10 bis 15) ist die Obergrenze, keine Pflicht. *Im Kampf:* Weniger
  Begleiter heißt mehr Einsätze je Begleiter, und LP kehren ohne Rast nicht zurück (K11). Fehlt am Ende ein Begleiter
  mit LP, trägt der Spieler die Feindseligkeit (K9), und seine Last steigt über die gelernte; fehlt eine Schwäche,
  dauert ein Kampf länger. *Regel:* Der *Kern* sind die Rollen: zwei, die heilen oder schützen, und je verlangte Gattung
  einer (*Gattungen, die eine Mechanik des Bretts verlangt*); hält ein Begleiter zwei Rollen, zählt er für beide. Mit
  allen 50 Begleitern sind das auf Brett 3 zwei (Kobalos und Gespenst schützen und sind Seele und Asche), auf den
  übrigen drei. Kleiner als der Kern wird kein Team. Unter den Teams der Größe *n*, die jede Rolle halten, gilt das mit
  den meisten LP auf dem Kampfrang, nach Abzug dessen, was eine nicht getroffene Schwäche an Verlust mehr bringt
  (*Was eine fehlende Schwäche kostet*). RSR sucht es je Größe neu (`BestTeams`, A1758): Für jede verlangte Gattung mit
  und ohne einen, der auch heilt oder schützt, dann die fehlenden Heiler oder Schützer, dann Platz für Platz, wer am
  meisten bringt – seine LP und die Verluste, die eine von ihm neu getroffene Schwäche spart; bei Gleichstand, wer mehr
  noch nicht abgedeckte Gegner trifft, dann wer im letzten Lauf fehlte. Eine feste Reihenfolge, von der jede Größe die
  ersten *n* nähme, hielte die Rollen nicht so sparsam wie möglich: Sie nähme erst die zwei stärksten Heiler und danach
  je Gattung einen weiteren, auf Brett 3 also bis zu vier Plätze statt zwei. Gegen das Durchprobieren aller Teams
  gehalten (400 zufällige Kader aus 13 Begleitern, 1.879 Größen, 01.01.2027): immer ein Team, wo es eines gibt; im
  Mittel 0,06 %, höchstens 2,1 % unter dem besten. Ob eine Größe die Verluste des Bretts trägt, misst die
  *Hülle der Einsätze* (A703; Grund: Gegenthese 2): RSR lernt je Brett und Rangstufe
  („Gelernte Werte und der Rang der Begleiter“) die Verluste der Einsätze einzeln, absteigend geordnet, und hält je
  Rang den größten über alle Läufe (der größte Einsatz je gesehen, der zweitgrößte je gesehen …) – eine Hülle, die
  kein Lauf übersteigt. Für eine Größe n legt es diese Einsätze absteigend je auf den der n weniger einen Begleiter
  mit den meisten verbliebenen LP, der danach noch steht. Die LP sind im Teamfenster die der Begleiter, die die Wahl
  nimmt (Agent); außerhalb des Teamfensters rechnet RSR mit dem Mittel des Teams, gröber als je Begleiter. Passen
  alle, trägt n jeden gemessenen Lauf mit einem in Reserve; die Summe der LP bleibt als Anzeige. Die Rechnung kennt
  keine Heilung der Begleiter (Trick, Gegenstand, Rast) – sie liegt auf der sicheren Seite. Ohne gemessenen Lauf auf
  dem Brett bleibt die volle Größe. Welche Größe gilt, wählt das Ziel des Laufs: unter „Score" in der Bonusstufe mit
  den meisten Punkten, die nicht gefährdet ist, die größte Zahl der stärksten Begleiter – in einer Stufe bringt ein
  Begleiter weniger keinen Punkt, nur weniger LP („Anforderungen und tragende Annahmen“, Z26, A806) –, nach der Chance je Lauf
  („Score mit Risiko", A1062); unter „Level" füllen Nachzügler die Plätze über den Kämpfern, solange es sie gibt (K7,
  „Leveln", A796). Das Fenster nennt Größe, Bonus und den Vergleich; übernehmen bleibst du (C). *Gegenthese 1 – Der
  Verlust wächst mit weniger Begleitern:* Die Gegner teilen denselben Schaden aus, gleich wie viele Begleiter ihn
  tragen; mehr Einsätze je Begleiter verteilen ihn nur anders. Ein Begleiter, der fällt, fehlt danach; deshalb zählt
  der Vorrat einen weniger: Fällt einer, fassen die übrigen den schwersten gemessenen Verlust noch. *Preis:* Fällt
  einer, verliert der Lauf Keine Verluste (1.000) und erhält Minimale Verluste (250 bis 750); gegen 1.250 bis 4.250
  für die Größe. *Gegenthese 2 – Die Summe fasst nicht, was ein Einsatz kostet (hält; Prüfung vom 11.11.2026, A702):*
  Seine Läufe vom 11.11.2026 – Brett 1 dreimal: Begleiterverlust 1.375 bis 1.836 LP je Lauf bei rund 600 LP je
  Begleiter; Brett 2 zweimal: 3.046 bis 3.145 LP bei rund 920 – zeigen Einsätze bis 500 LP (Fliegenfalle 667 auf 167,
  Gigantoad 438, Morbol 400 im Endkampf). Ein Begleiter trägt oft nur einen schweren Einsatz; was nach ihm bleibt,
  reicht für den nächsten nicht, und K11 hält ihn dann zurück. Die Summe der LP überschätzt das Team; deshalb rechnet
  die Regel mit der Hülle der Einsätze. *Gegenthese 3 (ausgeliefert, und nichts ändert sich):* Er übernimmt die volle
  Empfehlung, weil noch kein Lauf gemessen ist. Der erste Lauf mit voller Größe misst den Verlust; ab dem zweiten
  empfiehlt RSR kleiner, wo die Hülle oder die Chance es trägt.
  - *Was eine fehlende Schwäche kostet (A1714):* Trifft kein Begleiter des Teams die Schwäche eines Gegners, fehlt der
    Zuschlag von rund 27 % (K1) nur auf den Teil des Schadens, der sie sonst träfe: Vom Schaden des Teams kommt etwa ein
    Drittel von den Begleitern (*Anteile im Tempo*), davon trägt je nach Begleiter 0,3 bis 0,5 die Schwäche (*K1 über alle
    Schadensquellen*). Der Kampf gegen diesen Gegner dauert damit 3 bis 5 % länger [Schätzung: 0,27 × 0,33 × 0,3 bis 0,5];
    über das Brett, auf dem eine Schwäche ein Achtel der Gegner betrifft, kostet sie rund 0,5 % mehr Verlust, auf Brett 3
    etwa 60 von 12.700 LP je Lauf. Das wiegt weniger als ein Begleiter mit 375 LP mehr und weit weniger als eine Stufe In
    Unterzahl (1.250 bis 1.750 Punkte).
    - *Regel:* Die Verlängerung geht in die Rechnung ein, statt die Größe zu sperren: Jeder gemessene Einsatz zählt mal
      (1 + Zuschlag × Anteil der Begleiter am Schaden × Trefferanteil × Anteil der Gegner, deren Schwäche keiner
      trifft), in der Hülle wie in der Wiedergabe. Es zählen die Begleiter, die die Hornwahl einsetzt. Den Anteil der
      Begleiter und die Trefferanteile misst RSR im Lauf, die Gegner liest es aus dem Blatt. Der Zuschlag ist der
      Startwert von 27 %, weil das Teamfenster außerhalb des Bretts steht und die Messung nur auf ihrem Brett gilt. Der
      Trefferanteil ist das Mittel der eigenen Begleiter, die die Schwäche treffen; trifft sie keiner, zählt sie nicht,
      weil keine Wahl daran etwas ändert. Die Zahl der nicht getroffenen Schwächen und die Verlängerung stehen in der
      Spur („crucible team: weaknesses - …“).
    - *Optionen:* (0) Jede Schwäche des Bretts gehört zum Kern, je Schwäche der stärkste, der sie trifft. Die Bretter
      tragen acht oder neun Schwächen; mit allen 50 Begleitern hat der Kern dann auf Brett 3 sieben, auf dem Ersten
      Meisterbrett acht Plätze, auf keinem Brett weniger als sieben. In Unterzahl II und III (4 bis 5 und 1 bis 3
      Begleiter) werden nie geprüft, und Z29 bleibt ohne Wirkung. (A) Den kleinsten Kern suchen, der alle Schwächen
      deckt: Fünf Begleiter genügen auf jedem Brett, aber auf Brett 3 gibt es dafür nur 38 von 2,1 Millionen
      Fünfergruppen, die stärkste mit 1.075 statt 1.211 Punkten Vitalität; 11 % weniger LP für 1 bis 2 % kürzere Kämpfe. (B)
      Gewählt: Kern nur aus Rollen, Schwächen mit ihrem gerechneten Preis.
    - *Nachgerechnet an seinen aufgezeichneten Läufen* (Ring aus dem Upload vom 22.12.2026, alle 50 Begleiter, LP je
      Rang aus den Blättern, 31.12.2026): Brett 3, drei Läufe, einer davon mit Sturz: Das beste Team aus
      fünf trägt beide sturzfreien, also 2 von 3; drei und vier tragen nur einen. Erstes Meisterbrett, fünf Läufe, zwei
      mit Sturz: Ab drei Begleitern sind alle drei sturzfreien getragen, also 3 von 5. Die Verlängerung durch nicht
      getroffene Schwächen ist eingerechnet; ohne sie trügen auf Brett 3 schon vier. Score wählt damit auf Brett 3
      fünf (2.500 Punkte), auf dem Ersten Meisterbrett drei (4.250). Mit (0) wären es sieben (1.250) und der volle Kader.
    - *SWOT von B:* Stärke: Jede Stufe In Unterzahl wird geprüft, und die Rollen, an denen das Überleben hängt, bleiben.
      Schwäche: Ein kleines Team trifft auf Brett 3 bei fünf Begleitern drei bis vier der acht Schwächen nicht, die
      Kämpfe dauern dort bis 5 % länger. Chance: Jeder Lauf in kleiner Größe misst sie selbst. Bedrohung: Annahme (a)
      unter *Tragende Annahmen*; Abfang ist die Sperre nach einem verlorenen Lauf (*Gewinnchance eines Kaders*).
- *Kein Team aus einer Gattung (A699, zurückgenommen A1714):* „Freund der Biestlinge“ bis „Freund der Todlinge“
  (`XBMScoreBonus` 22 bis 29, Bedingung „a team of only beastkin") bringen 750 Punkte. Kein Ziel wählt dafür einen Kader:
  Jedes Brett verlangt Rollen aus mindestens zwei Gattungen (Brett 3 Seele und Asche, die übrigen dazu Welle), und ein
  Team einer Gattung hält höchstens eine davon. Es verzichtete auf den Unterbrecher oder die Reinigung; Fanaticism und
  Confound gingen durch, und ein Lauf, der daran scheitert, kostet mehr als 750 Punkte. Auch ohne diese Rollen trifft
  keine Gattung alle Schwächen eines Bretts (höchstens 6 von 8 oder 9), und die größte hat neun Begleiter, weniger als
  das kleinste Brett Plätze. In den vorliegenden Spuren mit einer Kaderwahl kam keines vor. Der Code sucht deshalb kein
  solches Team. Eine Gattung, die BossModReborn auf einem künftigen Brett als
  einzige verlangt, änderte das; dann ist die Regel neu zu rechnen.

#### K7: Kader auf Wunsch

(A563, gebaut; Entscheidung C, A533):
- *Wann:* Das Teamfenster des Crucible ist offen – `AgentXBMPetParty` aktiv, nicht im Hornfenster (`Mode` 2), mit
  einem Brett in `ContentId` (Daedalus 74659a6, `CrucibleRosterLoader`, aus dem Spielbetrieb), und nicht auf einem
  Brett. Dann zeigt RSR ein Fenster „RSR - Crucible team" mit der Empfehlung und einem Knopf „Apply"; ohne Klick ändert
  es nichts. *Nicht auf dem Brett* (seine Meldung, 06.11.2026, A634): Der Kader steht für den Lauf fest, aber derselbe
  Agent ist dort an der Campsite (`Mode` 4), beim Füttern (3 bis 5) und zwischen den Kämpfen (6) aktiv; RSR bot den
  Wechsel um 17:35 und 17:38 an, das Spiel nahm ihn nicht („The game did not remove Treant"). Daedalus'
  `CrucibleRosterLoader` prüft das Brett ebenso wenig.
- *Empfehlung:* so viele Begleiter, wie das Brett fasst (`XBMContent.Unknown34`, EXDSchema TeamSize: 10, 12, 14, 12,
  15). Zuerst die Rollen: so viele, die heilen oder schützen (Trick heilt, Tempered Release heilt oder schützt, Borrow
  schützt), wie B5 vor einem Boss verlangt (zwei, `BossSafeFamiliars`; solange einer verfügbar ist, A805); dann je
  Gattung, die BossModReborn für einen Gegner des Bretts verlangt, ein Begleiter, den Seelen-Begleiter für Soul Crush
  auch ohne BossModReborn, sobald RSR ein unterbrechbares Wirken gesehen hat (K4, A587; *Gattungen, die eine Mechanik
  des Bretts verlangt (A971)*); dann der Reihe nach der, der die meisten noch schwach abgedeckten Gegner trifft: Gewicht
  je Schwäche ist die Zahl der Gegner aller Kämpfe des Bretts mit ihr (`XBMContentBattle` → `XBMBattleDetail`), und
  jeder schon gewählte Begleiter mit derselben Schwäche teilt es (Gewicht durch eins plus die Zahl der schon Gewählten,
  die sie treffen). Bei Gleichstand zuerst, wer über dem Rang des Bretts steht (`IsPetOverSyncedRank`), dann darunter
  der höhere Rang (der höhere aus Spiel und Abrechnung; über dem Synchronrang kämpfen beide gleich stark, A804), dann
  wer schon im Kader ist.
- *Leveln (Ziel „Level“, ab Werk; seine Vorgaben vom 05., 14., 18. und 19.11.2026, A579, A796, A806, A899):*
  - *Regel:* Der Levelcap ist der Synchronrang des Bretts; die Trennlinie ist die *Levelgrenze* (*Angebotene Ziele
    (A821)*, „Level“), auf Brett 1 bis 4 also einschließlich des Begleiters am Cap (Konflikt 1 unter *Zusammengeführt*).
    *Nachzügler* heißt ein Begleiter unter der Levelgrenze. Unter „Level" nimmt RSR jeden Nachzügler mit (A822; auf
    Brett 2 bis Rang 10, auf Brett 5 bis Rang 24), die rangniedrigsten zuerst, bis zur Größe des Bretts, und verkleinert
    diese Zahl nicht. Ab der Levelgrenze kommt einer nur als Rollenträger oder gegen Gefährdung (A806). Steht auf diesem
    Brett kein Nachzügler, nennt das Fenster das nächste Brett, auf dem welche bis zu dessen Cap stehen, und ihre Zahl
    (`LevelsElsewhere`); die Spur schreibt es beim Öffnen des Teamfensters. Ist Level nicht angeboten (kein Begleiter
    mit bekanntem Rang unter der Levelgrenze, *Angebotene Ziele (A821)*), sagt das Fenster es, mit Grund und gespieltem
    Ziel (A802, A899); die Spur nennt je Begleiter Rang, Quelle und Rolle („crucible team: goal … - requested …“; je
    Begleiter Name, Rang mit „+“, wenn er über dem Rang liegt, auf den das Brett synchronisiert (`IsPetOverSyncedRank`),
    die Quelle des Rangs – game, learned, new oder unknown –, dazu „levels“ für einen, der levelt, und „protects“ für
    einen Rollenträger).
    - *Unter der Levelgrenze zuerst:* Jeder Platz bis zur Größe des Bretts geht an einen Nachzügler mit echtem Rang –
      zuerst die Rollenträger (*Empfehlung*: die Heiler und Schützer nach B5, je verlangte Gattung einer, der
      Seelen-Begleiter), solange einer verfügbar ist; dann der rangniedrigste; bei gleichem Rang, wer eine Schwäche neu
      abdeckt, dann der höhere Schwächenwert, dann wer nicht im Kader des letzten Laufs stand (so kommen sie reihum).
      Eine Schwäche ist kein Grund gegen einen niedrigen Rang: Seine Vorgabe lässt nur die Gefährdung zu (Z4), und eine
      nicht getroffene Schwäche verlängert nur die Kämpfe gegen ihre Gegner um 3 bis 5 % (*Was eine fehlende Schwäche
      kostet*). Er schaffte Brett 2 mit Rang 6.
    - *Gefährdung, gemessen an der Summe:* Ob das Brett gefährdet ist, misst die Summe des Kaders: Trägt er die
      gemessenen Verluste der Begleiter auf diesem Brett und seiner Rangstufe mit einem in Reserve (`CarriesLosses`,
      A703, A729)? Es zählen nur die Begleiter, die die Hornwahl einsetzt – ab dem empfohlenen Rang; einer darunter
      kämpft nur, wenn weniger andere leben als Hörner da sind (K6). Ohne Messung ist die Gefährdung unbekannt: Beim
      Auffüllen zählt sie als gefährdet (volle Größe); einen vollen Kader aus Nachzüglern tauscht Level ungemessen nicht
      (Z2: jeder Platz an einen Nachzügler, solange es sie gibt).
    - *Ab der Levelgrenze nur gegen Gefährdung:* Gibt es weniger Nachzügler als Plätze, füllt RSR mit den
      rangniedrigsten ab der Levelgrenze auf, einen nach dem anderen, bis der Kader nicht mehr gefährdet ist; die
      übrigen Plätze bleiben leer (sie bringen In Unterzahl, wo die Größe eine Stufe trifft). Ist auch ein voller Kader
      aus Nachzüglern gemessen gefährdet, tauscht Level wie in der Tabelle unter *Bauart – eine Gefährdungsprüfung, je
      Ziel eine Reihenfolge und ein Auffüllen* (Zeile Level): an die Stelle des Platzes mit den wenigsten LP der
      rangniedrigste außerhalb, der mehr LP hat, zuerst ein Nachzügler, dann einer ab der Levelgrenze; einen
      Rollenträger nur einer derselben Rolle.
    - *Größe:* Gibt es keinen Begleiter unter 25 mehr, gilt die Größe nach *Nach dem Höchstrang*. In Unterzahl hebt die
      Wertungsstufe um eine bis drei, je nach Punkten (Erstes Meisterbrett, ab „Exzellent“ mit 10.000 Punkten: +1.250
      eine Stufe, +2.500 zwei, +4.250 drei), und damit die Erfahrung des Kaders um 24, 45 oder 69 % („Zusammengeführt“,
      *Wertungsstufe*). Das kleine Team häufte sie aber auf drei bis sieben Begleiter, und seine Entscheidung vom
      19.11.2026 gilt dem ganzen Kader („lieber 12 begleiter halbe erfahrung als 6 begleiter volle erfahrung“); die
      Größe folgt deshalb allein den Begleitern bis zum Cap. Preis: bis 69 % weniger Erfahrung über den Kader summiert,
      wo ein Team aus dreien das Brett trüge.
    - *Einstellung:* das Ziel des Laufs „Level" (*Ziel des Laufs*), ab Werk. Score nimmt keinen Nachzügler; Safe win
      nimmt Nachzügler nur auf Plätze hinter dem Kern und hinter der kleinsten tragenden Zahl, und nur solange der Kader
      gemessen ungefährdet bleibt (Z27, Z28; *Geltender Stand, Safe win*).
      - *Warum Level ab Werk:* Begleiter beginnen auf Rang 1, und jedes höhere Brett setzt höhere Ränge voraus; ohne
        Leveln kommt kein Spieler über Brett 1 hinaus, und Punkte zählen erst, wo der Kader das Brett trägt. Steht keiner
        mehr unter der Levelgrenze, spielt RSR von selbst Safe win. Preis: der schwächste Kader der drei Ziele, auf
        einem ungemessenen Brett ohne Tausch. Abgefangen durch die Rollen: Je Rolle nimmt Level einen, der kämpft, wo
        es einen gibt (*Eine Rolle muss kämpfen*), also zwei bis fünf Kämpfer für drei Hörner. Verworfen: Safe win ab
        Werk (es levelt nur auf Reserveplätzen und nur gemessen ungefährdet, ein neuer Spieler bliebe stehen) und eine
        Automatik nach Messstand (sie wechselte das Ziel, ohne dass er es wählt).
  - *Seine Vorgaben und Hinweise vom 05. und 14.11.2026 (A579, A796):*
    „zum leveln der begleiter sollten die begleiter bei der anfangsauswahl des brettes bevorzugt werden, die hinter den
    anderen hinterherleveln. ausnahme: sie sind kein adäquater ersatz für die kämpfe aufgrund falscher eigenschaften."
    Am 14.11.2026: „die begleiter werden nicht mehr gelevelt … es bleibt bei den höchsten";
    „es wurden keine begleiter auf level 6,7 oder 8 ausgewählt" (Brett 2);
    „viele begleiter mitnehmen lohnt für das leveln, da alle am anfang mitgenommenen begleiter, egal ob im kampf oder nicht erfahrung und level bekommen"
    (Hinweis, deckt sich mit Daedalus 2644cbe, `CrucibleLevelPlan`);
    „auf brett 2 kämpfen alle bis rang 10 … ein hochskalieren auf 10 gibt es nicht" (Hinweis); und die Frage, wo die
    Verkleinerung des Kaders blieb, wenn Begleiter ohnehin nicht eingesetzt werden. Am 14.11.2026 als Regel (A806; sie
    fasst A579, A796 und A805 zusammen):
    „beim leveln werden alle plätze mit begleitern unter dem levelcap aufgefüllt. wenn nicht genug begleiter unter
    levelcap existieren, wird geprüft, ob das erfolgreiche bestehen des brettes gefährdet ist, dann mit den niedrigsten
    begleitern über cap auffüllen, bis keine gefährdung mehr";
    dazu
    „bei leveln haben die niedrigsten begleiter vorrang, ausser wichtige gründe sprechen dagegen. wichtig sind sie nur, wenn sonst das erfolgreiche bewältigen des brettes in frage gestellt ist"
    und „also die summe aller niedrigen begleiter".
  - *Mechanik der Erfahrung:* Jeder Begleiter im Kader eines Laufs bekommt Erfahrung, mit oder ohne Horn (sein Hinweis);
    die Begleiter-EP hängen am Rang gegenüber dem Brett, an der Größe des Kaders und an der Wertungsstufe der
    Gesamtpunktzahl (gemessen, *Zusammengeführt*, *Messung*; consolegameswiki nennt die Punktzahl), höchstens 255 je Begleiter und Lauf
    (CrucibleSux, nach dem Wiki zu 7.56, Werkzeugquelle), 100 je Rang (Daedalus, Bestiarium „21/100"); der Rang reicht
    bis 25. Das Spiel gleicht nur nach unten an: Wer über dem Synchronrang des Bretts steht (`IsPetOverSyncedRank`),
    kämpft mit ihm, wer darunter steht, mit dem eigenen. Synchronrang (Cap) und empfohlener Rang je Brett: *Angebotene
    Ziele (A821)*, *Grundlage (belegt)*.
  - *Der echte Rang (A803, A799, A1018):*
    - *Aus dem Spiel (A803):* Den echten Rang liefert die Spielfunktion, die ClientStructs als `GetSyncedRank(petId)`
      führt (Disassemblierung seiner Spielbinärdatei vom 13.11.2026; Adresse 0x140AA52B0 wie in ClientStructs'
      `data.yml`). Sie nimmt vier Argumente – Agent, Begleiter, *angleichen* und *Daten des Inhalts* –, ClientStructs
      deklariert nur die ersten zwei. Das Spiel ruft sie an 15 Stellen mit beiden Schaltern, *angleichen* 1 für den Rang
      im Brett und 0 für den echten (zwei Stellen fragen nacheinander beide ab); *Daten des Inhalts* nimmt es je Stelle
      aus ihrem Zusammenhang – aus dem Agenten (+0x6C, `UsesContentPetData`) liest ihn `IsPetOverSyncedRank`, das intern
      genau den ungekappten Rang mit der Grenze des Bretts vergleicht (`XBMContent` der Agentenzeile, Byte 0x46). Ohne
      die beiden Argumente stehen Zufallswerte aus den Registern darin. RSR ruft die Funktion deshalb selbst mit allen
      vier (`CrucibleBoard.PetRank`), mit dem Schalter des Agenten wie `IsPetOverSyncedRank`: so liest es denselben
      Rang, den das „+" vergleicht; Hornwahl und Laststufe rechnen daraus den angeglichenen (`FightingRank`). Am
      14.11.2026 stand das „+" je Begleiter verschieden (elf mit, einer ohne), bei Rang 0 für alle: Der Schalter des
      Agenten stand dort auf 0, und `PetRank` liest das Feld der echten Ränge (Schluss aus der Spur, A804). *Folge:* Die
      Laststufe des Kaders (A729, „crucible team rank …") lernt je Rangstufe; an Rang 0 brach sie ab und lief nie (Fall
      A803). Auch das Bestiarium zeigt den echten Rang (sein Hinweis vom 14.11.2026, sein Bild: Cu Sith „RANG 11",
      Schaudermilbe „RANG 6"); die Feldnotiz von Daedalus vom 31.10.2026, es zeige ihn nicht, ist damit widerlegt. Das
      Teamfenster zeigt auf Brett 2 je Begleiter nur den angeglichenen Rang („ 10", Wert 6 + 77 je Begleiter in seiner
      Fensterspur vom 14.11.2026). RSR liest den echten Rang je Kandidat beim Öffnen des Teamfensters.
    - *Aus der Abrechnung (A799):* Zweite Quelle und Gegenprobe ist das Abrechnungsfenster am Ende eines Brett-Laufs
      (`XBMResult`): Es führt je Begleiter des Kaders seinen Rang vor und nach dem Lauf, ungesynct, und seine Erfahrung
      (gelesen in seiner Spur vom 14.11.2026, Brett 2: Wert 72 die Zahl der Begleiter, ab 73 ihre Symbole – 242000 plus
      Bestiariumsnummer –, ab 89 die Erfahrung davor, ab 105 danach, ab 121 der Rang davor, ab 137 danach, je 16 Plätze;
      zwölf Begleiter, danach auf Rang 10 bis 12, jeder 121 Erfahrung, ob auf einem Horn oder nicht). RSR
      hält ihn je Charakter in einer gelernten Datei, die nur steigt (`CrucibleFamiliarRank`); geprüft wird jeder Wert:
      Symbol im Bereich der Begleiter, Ränge 1 bis 25, danach nicht unter davor – sonst wird die Abrechnung verworfen
      und die Spur sagt es. Es gilt der höhere der beiden; ein Begleiter auf 25 ist kein Nachzügler.
    - *Gegenthese 3 (die Spielfunktion liefert 0):* Das tat sie am 14.11.2026, mit falschen Argumenten. Liefert sie mit
      den richtigen für einen freigeschalteten Begleiter 0 – etwa weil das Spiel seine Daten noch nicht geladen hat –,
      gilt der gelernte Rang. Ein Begleiter über dem Synchronrang ohne beide steht mindestens einen Rang über dem Cap, auf
      Brett 1 bis 4 also an der Levelgrenze: Er zählt nicht als Nachzügler, bekommt keinen Platz zum Leveln, und für ihn
      allein wird Level nicht angeboten (Z31 verlangt einen bekannten Rang).
      Einer darunter zählt als neu, auf Rang 1, sobald das Spiel in derselben Abfrage für einen anderen Begleiter einen
      Rang liefert; liefert es für keinen einen, bleibt er ohne Rang und ohne Platz (A1018). Grund: Am 06.12.2026 (Build
      46f6a67ea, Brett 1) las die Funktion den frisch gefangenen Behemoth und Dullahan zweimal als 0, während sie die
      übrigen las; beide blieben beim Ziel Leveln draußen, bis er im Teamfenster klickte. Das Ergebnisfenster des Laufs
      zeigt für beide Rang 1 davor und 3 danach (Werte 121 und 125). Ein Begleiter ohne Rang aus dem Spiel und ohne
      Abrechnung stand also noch nie in einem Lauf; er steht auf dem niedrigsten Rang. Die Bedingung
      „ein anderer gelesen“ trennt das vom 14.11.2026, als jede Abfrage 0 lieferte. Die Spur nennt die Quelle „new“.
      *Preis:* bis zur ersten Abrechnung ein voller Kader, wo alle schon auf 25 stehen.
    - *Verworfen:* den Rang aus dem Bestiarium zu lesen (sein Hinweis) – er braucht das geöffnete Buch und je Begleiter
      einen Klick; die Spielfunktion liest dieselbe Quelle ohne beides. Den Rang über das Umsetzen des Bretts im Agenten
      zu erfragen (`ContentId` umschreiben) – ein Schreiben in Spielspeicher, das der richtige Aufruf überflüssig macht.
  - *Zusammengeführt (seine Vorgaben vom 18. und 19.11.2026, A899):* Sein Ziel ordnet die übrigen: „ziel ist es optimal
    den gesamten kader zu leveln" und „ihn so möglichst gleichmäßig auf die nächsten bretter vorzubereiten" (19.11.2026,
    Vorgabe), dazu „alle unterschiedlichen ideen und vorgaben hierzu im optimum zusammen führen und konflikt lösen im
    loop" (Vorgabe).
    - *Seine Angaben dazu:*
      - 18.11.2026 (Vorgabe): „auswahl "leveln" fügt keine weiteren begleiter hinzu, nur die, die bis zur brettgrenze
        leveln sollen. das ist suboptimal. alle hinzugefügten begleiter bekommen erfahrung, also widerspricht eine
        begrenzung der anzahl dem zweck des levelns. ausserdem sollte gelevelt werden bis zur mindestgrenze des nächsten
        brettes. immer mit vorrang der begleiter mit geringstem level."
      - 19.11.2026 (Vorgabe): „prüfen, ob bei weniger begleitern die erfahrung stärker steigt als bei vielen begleitern.
        das ist das hauptkriterium bem leveln"; Hinweis: „pro rang gibt es auch einen aufzufüllenden erfahrungsbalken,
        also entweder werte oder prozent".
      - 19.11.2026, seine Entscheidung zur Vorlage (A898, Option C „so wenige wie sicher, die niedrigsten zuerst"):
        „C umsetzen, im vollen Loop, aber alle unter obergrenze des aktuellen brettes. lieber 12 begleiter halbe
        erfahrung als 6 begleiter volle erfahrung."
    - *Messung (alle 16 Abrechnungen vom 14. bis 18.11.2026, 182 Begleiter; der Balken steht auf einer Skala bis 100):*
      - *Je Begleiter, nicht aus einem Topf:* Im selben Lauf bekam jeder Begleiter desselben Rangs genau denselben
        Zuwachs, auf einem Horn oder nicht. Die Mischung der anderen ändert ihn nicht: Brett 2, 12 Begleiter, einmal elf
        auf Rang 10 und einer auf 11, einmal drei auf 10, acht auf 11 und einer auf 12 – Rang 10 bekam beide Male 121,
        Rang 11 beide Male 60.
      - *Rang gegenüber dem Brett:* Brett 2 (Cap 10), 12 Begleiter: Rang 8 bis 10 je 121, Rang 11 60, Rang 12 24. Brett 1
        (Cap 5), 10 Begleiter: Rang 11 und 12 je 22. Brett 3 (Cap 15), 14 Begleiter: Rang 11 142, Rang 12 118. Am Cap
        bekommt ein Begleiter so viel wie knapp darunter (Brett 2: Rang 8 bis 10 je 121), einen Rang darüber knapp die
        Hälfte (Brett 2 60 von 121; Brett 3 42 von 95), zwei darüber ein Fünftel, weit darüber kaum etwas. Dem
        widerspricht ein Lauf auf Brett 2 vom 14.11.2026, in dem laut Archiv (A799) auch ein Begleiter auf Rang 11 die 121
        bekam; die Abrechnung liegt nicht mehr vor, zwei Läufe vom 18.11. und die vom Dezember stützen die Hälfte. Mehr als zwei Ränge unter
        dem Cap bekommt er mehr: drei darunter das 1,25-fache, vier darunter das 1,5-fache (Meisterbrett 1, Cap 20:
        Rang 18 bis 20 je 80, Rang 17 100; Rang 16 102 neben Rang 17 85; Brett 3, Cap 15: 95 am Cap, Rang 12 118, Rang
        11 142). „Voller Teil“ heißt im Folgenden der Betrag am Cap.
      - *Größe:* Brett 2, Rang 12: 24 bei 12 Begleitern, 48 bei 6. Die Summe über den Kader blieb gleich (12 × 24 =
        6 × 48) [Schätzung: Teilung durch die Größe auch auf den anderen Rängen; belegt an diesem einen Paar].
      - *Wertungsstufe (A1254):* Der Betrag springt mit der Stufe, die das Ergebnisfenster für die Gesamtpunktzahl samt
        Boni nennt, und bleibt innerhalb einer Stufe gleich (37 Abrechnungen vom 05. bis 21.12.2026, keine Abweichung).
        Am Cap: Erstes Meisterbrett, zwölf Begleiter: „Exzellent“ 55 (9.050 bis 10.356 Punkte), „Brillant“ 68 (10.785
        bis 11.995), „Elitär“ 80 (12.012 bis 12.845), „Meisterlich“ 93 (14.132 bis 14.898). Brett 3, 14 Begleiter:
        „Elitär“ 95 (11.053 bis 12.485), „Meisterlich“ 110 (13.188); einen Rang über dem Cap „Brillant“ 36 (10.328),
        „Elitär“ 42. Eine Stufe bringt jedem Begleiter also rund 15 bis 25 % mehr. Die Grundpunkte allein sagen das
        nicht: Zwei Läufe mit 8.985 und 8.578 Grundpunkten lagen wegen der Boni in verschiedenen Stufen. Boni und Leveln
        ziehen damit in dieselbe Richtung; unter jedem Ziel hält RSR die Boni, die der Weg ohne Gefahr hergibt (K15).
      - *Obergrenze:* Dreimal genau 255: zweimal Rang 1 auf 3 (Balken 0 auf 55, zwei Aufstiege), einmal Rang 3 auf 6
        (55 auf 10, drei Aufstiege); bei 100 je Rang ergibt beides 255 [Schätzung: jeder Rang hat einen Balken von 100
        Einheiten, und 255 je Begleiter und Lauf ist eine
        Grenze in derselben Einheit, wie Daedalus' Bestiarium „21/100" und CrucibleSux sie nennen].
    - *Konflikte und ihre Auflösung:*
      1. *Grenze – „mindestgrenze des nächsten brettes" (18.11.) gegen „unter obergrenze des aktuellen brettes"
         (19.11.):* Auf jedem Brett mit Nachfolger liegt dessen empfohlener Rang genau einen über dem Cap (Cap 5, 10, 15,
         20; empfohlen 6, 11, 16, 21). Beide meinen dieselben Begleiter, wenn der Begleiter am Cap mitzählt. Er zählt
         mit: Rang 10 bekam auf Brett 2 121 wie Rang 8 und 9, und auf Brett 3 kämpft er unter Rang 11 nur, wenn zu
         wenige andere leben (K6). „Unter" streng gelesen (Rang 10 bleibt zu Hause) ist verworfen: Er bliebe auf 10
         stehen, bis er auf Brett 3 als Ersatz levelt. Die Grenze im Code (A822) bleibt.
      2. *Größe – „weniger begleiter, mehr erfahrung je begleiter" (Hauptkriterium) und Option C „so wenige wie sicher"
         gegen „lieber 12 begleiter halbe erfahrung als 6 begleiter volle erfahrung":* Gemessen verteilt die Größe nur,
         die Summe über den Kader bleibt in derselben Wertungsstufe gleich. Weniger Begleiter häufen sie auf wenige; mehr
         wird es nur, wo In Unterzahl den Lauf um eine bis drei Stufen hebt (*Größe* oben), mit halber Reserve und
         weniger.
         Für den ganzen Kader, gleichmäßig, nimmt RSR deshalb alle bis zum Cap mit, wie er entschieden hat; von Option C
         bleibt „die niedrigsten zuerst".
      3. *Füllen – „alle hinzugefügten begleiter bekommen erfahrung" (18.11.) gegen „alle unter obergrenze" (19.11.):*
         Ein Begleiter über dem Cap bekommt selbst die Hälfte bis ein Fünftel des vollen Teils und nimmt jedem
         Nachzügler einen Teil (bei 12 statt 11 je ein Zwölftel) [Schätzung: Teilung wie gemessen]. Auf dem nächsten
         Brett bekommt derselbe Begleiter mehr (Rang 11: 142 statt 60). Füllen kostet den Kader also Erfahrung, außer
         jeder Nachzügler steht an der Grenze von 255 (Gegenposition (b)), und der Gefüllte levelt besser dort, wo er
         bis
         zum Cap steht. Darum füllt über dem Cap nur die Gefährdung (A806). Seine
         Prämisse stimmt (jeder bekommt Erfahrung), der Schluss daraus nicht.
      4. *Vorrang der Niedrigsten, gleichmäßig:* gilt. Bei gleichem Rang entscheiden die Schwäche und dann, wer im
         letzten Lauf fehlte. Gleichmäßig wird es von selbst: Ein Nachzügler auf Brett 2 steigt je Lauf um mehr als einen
         Rang (121), wer einmal draußen blieb, ist im nächsten Lauf der niedrigste. Den Balken je Begleiter dafür zu
         lernen ist verworfen: Er trennt nur Gleichrangige, und die gleichen sich nach einem Lauf von selbst aus.
      5. *Den ganzen Kader auf die nächsten Bretter:* Über dem Cap levelt ein Begleiter auf diesem Brett kaum (Rang 11 auf
         Brett 1: 22). Steht hier keiner bis zum Cap, spielt RSR Safe win (A821) und nennt das nächste Brett, auf dem
         Begleiter bis zu dessen Cap stehen, mit ihrer Zahl („9 level on the board recommended for rank 11 (sync from
         15)"). Ob er es spielen kann, liest RSR nicht; der Hinweis wählt kein Brett.
    - *Gegenposition:* (a) *Ein voller Kader ist sicherer.* Die Sicherheit misst die Gefährdung an den Verlusten des
      Bretts, ungemessen gilt der Kader als gefährdet und füllt (A806); ein voller Kader ohne Gefährdung bringt keine
      Sicherheit, die fehlt. (b) *Die 255 je Lauf:* Gemessen erreichen niedrige Begleiter
      sie (dreimal, Rang 1 und 3 vor dem Lauf, *Obergrenze*); was darüber ginge, verfällt. Liegt jeder Nachzügler des
      Kaders an ihr, kostet ein Füller ab der Levelgrenze sie nichts und bringt selbst Erfahrung und Reserve, und seine
      Vorgabe vom 18.11. („alle hinzugefügten begleiter bekommen erfahrung“) trüge dort. Am Cap tritt das bei höchstens
      fünf Begleitern ein (Brett 2: 121 × 12 / 255 ≈ 5,7; Brett 3 fünf bis sechs, Erstes Meisterbrett drei bis vier),
      vier Ränge darunter bei sieben (142 × 14 / 255 ≈ 7,8), für Begleiter auf Rang 1 bis 3 schon bei größeren Kadern;
      in welcher Größe die drei gemessenen Fälle liefen, ist nicht festgehalten. *Verworfen
      (A1254):* Seine Entscheidung vom 19.11. („alle unter obergrenze des aktuellen
      brettes“) nimmt über dem Cap niemanden mit. Dazu verfiele, wo der Kader höchstens sieben Begleiter hat, In Unterzahl
      (1.250 bis 4.250), und der Gefüllte levelt auf dem Brett besser, zu dessen Cap er passt. Reserve, die fehlt, füllt
      die Gefährdung schon. *Preis:* In Läufen, in denen jeder Nachzügler an der Grenze steht, bekommen die Begleiter ab
      der Levelgrenze nichts (einen Rang über dem Cap die Hälfte des vollen Teils ihrer Kadergröße, auf Brett 2 bei
      zwölf Begleitern 60, bei sechs 120). (c) *Auf einem höheren Brett levelt der
      Kader schneller, als RSR es wählt:* Ja, darum der Hinweis (Punkt 5); das Brett wählt er.
    - *Falsifikation:* (1) *Kein Defekt:* Für den Kader stimmt das – die Regel nimmt jeden bis zum Cap mit (A806); der
      Hinweis auf das nächste Brett ergänzt sie. (2) *Option falsch – die Größe mehrt die Erfahrung doch:* Dann läge 6 ×
      48 über 12 × 24; es ist gleich, gemessen nur an Rang 12. Tragende Annahme mit Vorhersage (A899): die nächste
      Abrechnung mit gleichem Brett und Rang und anderer Größe. (3) *Ausgeliefert, und nichts ändert sich – warum?* Er
      spielt weiter ein Brett ohne Nachzügler, oder kein Rang ist bekannt; dann nennt der Hinweis nichts.
  - *Nach dem Höchstrang (seine Vorgabe, 14.11.2026):*
    „sobald das erreicht ist, reihum immer begleiter nehmen, aber weniger, so dass punktezahl erhöht werden kann. aber
    nie soweit reduzieren, dass große gefahr besteht, durch tode von begleitern geringere punktzahl zu bekommen, oder
    dass diese durch essen gebufft werden müssen."
    Ohne Begleiter unter Rang 25 wählt Level die Größe nach Punkten wie Score ohne die Chance von Z29: die Hüllkurve mit
    einem in Reserve (*Verkleinern* unter Score), ohne Rast, Gegenstand und Futter (die Rechnung kennt keine Heilung,
    A703). Grund: Z29 („Score soll durchaus ein gewisses Risiko haben“) hat er für Score gegeben; eine Mehrheit
    getragener Läufe lässt bis knapp die Hälfte mit Sturz oder Niederlage zu, und das ist die „große gefahr“, die diese
    Vorgabe ausschließt. Wer das Risiko will, wählt Score. Steht im Ring ein verlorener Lauf mit mindestens dieser Größe,
    verkleinert Level nicht auf sie (wie Safe win, *Verkleinern nur auf gemessen Getragenes (Z28)*). Preis: Wo Score nach
    der Chance verkleinert (Brett 3 nachgerechnet 5 statt 14), bringt Level weniger Punkte für In Unterzahl. Im Fenster steht das gespielte Ziel als
    Score, weil Level nicht angeboten ist; die Kaderzeile beginnt mit „Level after the top rank, as Score without its
    odds“ und nennt die Größe nach der Hüllkurve.
  - *Gegenthese 1 (schwächer im Kampf):* Ein Nachzügler hat weniger Werte als der Begleiter, den die gierige Wahl auf
    seinem Platz hätte. Hält teilweise: Level füllt mit den rangniedrigsten ohne Untergrenze, auf Brett 2 (empfohlen 6)
    also auch mit Rang 1 bis 5; die kämpfen nach K6 nur, wenn weniger andere leben als Hörner da sind, und eine Schwäche
    hat unter Level keinen Vorrang (*Unter der Levelgrenze zuerst*). Sein Lauf vom 14.11.2026 belegt nur Nachzügler um
    den empfohlenen Rang (er schaffte Brett 2 mit Rang 6). Abgefangen durch die Gefährdungsprüfung: Sie zählt nur
    Begleiter ab dem empfohlenen Rang und füllt oder tauscht, bis der Kader die gemessenen Verluste trägt; einen vollen
    Kader aus Nachzüglern tauscht sie ungemessen nicht (Z2). *Preis:* weniger einsetzbare Begleiter und weniger Treffer
    auf Schwächen, also längere Kämpfe; weniger LP in Reserve, sodass ein Begleiter früher fällt, solange die Messung
    den schwersten Lauf nicht kennt; und bis zur ersten Messung auf der neuen Rangstufe fallen die Lasten des Spielers
    je Kampf auf die schwersten aller Läufe zurück, gemessen mit stärkeren Kadern – Bonuswahl (K15) und Wegtest rechnen
    dann zu günstig; die Heilung unter der Trankschwelle (K8) bleibt.
  - *Gegenthese 2 (Erfahrung nur im Kampf):* Widerlegt: Jeder Begleiter im Kader bekommt Erfahrung, mit oder ohne Horn
    (sein Hinweis vom 14.11.2026; gemessen: *Zusammengeführt*, *Je Begleiter, nicht aus einem Topf*).
  - *Ausgeliefert, und nichts ändert sich:* Er übernimmt die Empfehlung nicht („Apply"), wählt ein anderes Ziel (*Ziel
    des Laufs*), oder er spielt einen Build vor A803.
  - *Fälle im Kampf:*
    - *Brett 2 am 11. und 14.11.2026, Builds vor A796 (Fall A796):* (1) Der *Kern* der gierigen Wahl sollte bis zum
      letzten Begleiter reichen, der eine Schwäche neu abdeckt (A698); der Code zählte jeden, der überhaupt eine
      Schwäche des Bretts trifft – bei abnehmendem Gewicht ist das fast jeder, der Kern war der ganze Kader. Darum blieb
      die Verkleinerung nach Punkten aus. (2) Der Tausch zum Leveln tauschte nur eins gegen eins und nur, wo der Ersatz
      jede Schwäche trifft, die im Kader nur der Ersetzte trifft; mit dem aufgeblähten Kern trug fast jeder Gewählte
      eine solche. Am 11. und 14.11.2026 stand viermal derselbe Kader ohne einen Tausch in der Spur, Begleiter auf Rang
      6 bis 8 blieben auf Brett 2 zu Hause.
    - *Sein Bild vom 14.11.2026 (Brett 2, Build vor A805):* zehn Begleiter ab Rang 10 im Kern, Salamander und Worm (Rang
      6) auf den zwei übrigen Plätzen, obwohl 42 zurücklagen; er wählte danach selbst zwölf niedrige und schaffte das
      Brett (die Abrechnung hob sie auf Rang 8).
    - *Seine Spur vom 14.11.2026 (Brett 2):* Im Teamfenster (sein Bild, Build vor A796) zwölf Begleiter, keiner mit
      „levels"; um 15:37 (Build 13e4a15d0, mit A796) las die Regel jeden Rang als 0
      („crucible team: requested Chimera 0, Treant 0+, …") und fand keinen Nachzügler.
- *Ziel des Laufs (A804, A806):* Das Kaderfenster trägt drei Knöpfe, „Level", „Safe win" und „Score"; der gewählte ist
  hervorgehoben und bleibt gespeichert (Einstellung
  „Goal of a Crucible run (also the three buttons of the team window)", ab Werk „Level", eine alte
  „Prefer familiars that lag behind" aus wird „Score"). Die Ziele unterscheiden sich **nur im Kader**; im Brett gilt
  unter jedem dieselbe Regel.
  *Anforderungen:* seine Vorgaben zum Kader, zu den Zielen und zum Start stehen unter „Anforderungen und tragende
  Annahmen“, *Kader, Ziel des Laufs und Start (K7)*; Z7 und die übrigen Zeilen bei ihren Trägern.

  *Grundlagen (belegt):* Der Levelcap ist der Synchronrang des Bretts (*Angebotene Ziele (A821)*, *Grundlage (belegt)*);
  wer darüber steht, kämpft mit ihm, wer darunter steht, mit dem eigenen. Jeder Begleiter im Kader bekommt Erfahrung,
  mit oder ohne Horn (sein Hinweis), höchstens 255 je Lauf, nach Rang gegenüber dem Brett und Größe des Kaders (K7,
  „Leveln", „Zusammengeführt"). Vor dem Boss verlangt B5 zwei, die heilen oder schützen; wo Gegner unterbrechbar
  zaubern, verlangt K4 einen Seelen-Begleiter. Der echte Rang kommt aus dem Spiel (A803) und der Abrechnung (A799). Die
  Verluste der Begleiter lernt der Endkampf je Brett und Rangstufe (A703, A729), die des Spielers jeder Kampf je Kampf
  und Rangstufe (A706, A729). Beide lernt RSR je Brett, auf dem der Spieler steht (A807; Fall: RSR las auf dem Brett das
  Brett 0, und keiner seiner Läufe bis 14.11.2026 lehrte einen Verlust je Brett). Auf Rang 1 bis 10 sind die LP eines
  Begleiters ⌊VIT × 6,7⌋ – 57 Paare aus sechs Uploads (11. bis 14.11.2026), keine Abweichung (A807). Auf Brett 3 (Rang
  15) ist das Verhältnis 13,38: VIT 248, 220, 209 und 194 des Blatts ergeben die gezeigten 3.318, 2.943, 2.796 und 2.595;
  auf dem Ersten Meisterbrett (Rang 20) 12,20 (294 ergibt 3.585). Warum es je Brett springt, nennt kein gelesenes Blatt
  (unbelegt). Deshalb liest RSR das Verhältnis aus dem Fenster, statt es zu setzen. Die VIT
  `XBMPet.ParamGrow` (Lumina `Unknown8`, Byte 0x19, das die Spielfunktion liest), Unterzeile Rang − 1, Spalte
  Constitution (`Unknown4`); das Teamfenster zeigt genau sie (Puk Rang 10: STR 164, P.RES 118, VIT 137, INT 164, M.RES
  101 – Blatt und Fenster gleich), auf dem Rang, mit dem der Begleiter auf dem Brett kämpft. Das Spiel liest sie mit der
  Funktion, die ClientStructs `GetPetHealth` nennt (0x140AA6DA0, Spalte 5 = VIT; sie gibt einen Wert, keine LP, und
  liest ungefüllten Speicher, solange das Blatt im Agenten nicht geladen ist) – RSR liest das Blatt.
  *Bauart – eine Gefährdungsprüfung, je Ziel eine Reihenfolge und ein Auffüllen:* *Gefährdet* ist ein Kader, wenn die
  Begleiter, die die Hornwahl einsetzt (über dem Cap oder mindestens auf dem empfohlenen Rang), die gemessenen Verluste
  dieses Bretts auf ihrer Rangstufe mit einem in Reserve nicht tragen (`CarriesLosses`, A703); ohne Messung ist die
  Gefährdung unbekannt (`TeamEndangered` null), auch wenn kein Begleiter des Kaders kämpft. Die Reihenfolge beginnt unter jedem Ziel mit den Rollen (zwei, die heilen
  oder schützen, solange einer verfügbar ist; der Unterbrecher, wo das Brett ihn verlangt) – sie tragen die Sicherheit
  vor dem Boss und sind deshalb kein „niedriger Begleiter, der weichen kann"; wer eine Rolle hält, wird nur
  gegen einen getauscht, der dieselbe Rolle trägt – ein dritter Heiler oder ein Seelen-Begleiter ohne
  unterbrechbare Gegner ist ein gewöhnlicher Platz. Wer eine Rolle hält, zählt eine Stelle für Reihenfolge, Leveln und
  Tausch (`RoleHolders`): die ersten zwei, die heilen oder schützen, und der erste Seelen-Begleiter, wo Gegner
  unterbrechbar zaubern; ein Seelen-Begleiter, der heilt, hält beide.
  *Tausch gegen Gefährdung (Z4, „die niedrigsten Vorrang"):* immer der rangniedrigste, der den Kader stärker macht,
  einer nach dem anderen, bis er nicht mehr gefährdet ist – nicht der stärkste. *Stärker* heißt mehr LP auf dem Rang,
  mit dem er kämpft (die Größe, an der die Gefährdung hängt); wer unter dem empfohlenen Rang steht, zählt 0. Der Rang
  allein taugt nicht: Auf Rang 10 reicht die VIT von 130 (Baumhörnchen, Mandragora, Uragnit) bis 197 (Eisgolem, Kobra),
  und ein Büffel auf Rang 7 hat mehr LP als ein Baumhörnchen auf Rang 8 (A807). Ohne gezeigtes Verhältnis LP/VIT zählt
  der Kampfrang. Er ersetzt den schwächsten Platz (die wenigsten LP; bei gleichen der spätere in der Reihenfolge, also
  der, den die Reihenfolge zuletzt wollte), für den einer außerhalb mehr LP hat und dieselbe Rolle trägt, wo der Platz
  eine hält – so auch der Text der Einstellung „Goal of a Crucible run …“ (A807: Wäre jeder Rollenträger ausgenommen,
  bliebe ein Heiler auf Rang 7 auch, wenn ein Heiler auf Rang 10 zu Hause steht). *Eine Rolle muss kämpfen:* Einen
  Begleiter unter dem empfohlenen Rang setzt die Hornwahl nur als Ersatz ein (K6); ein Heiler dort fehlte vor dem Boss
  (A806). Darum nimmt jede Rolle zuerst einen Begleiter ab dem empfohlenen Rang – unter Level und Safe win davon den
  rangniedrigsten, unter Score den stärksten –, einen darunter nur, wo keiner ab ihm die Rolle trägt. *LP eines
  Begleiters (A807):* die gezeigten, wo das Teamfenster ihn im Kader zeigt; sonst seine VIT auf dem Rang, mit dem er auf
  diesem Brett kämpft, mal dem Verhältnis von LP zu VIT der gezeigten Begleiter, abgerundet. Das Verhältnis kommt aus
  dem Spiel, nicht als Zahl in den Code: das kleinste, das das Fenster gerade zeigt (zu den gemessenen Paaren
  *Grundlagen (belegt)*; das kleinste, weil ein veralteter zu niedriger Rang das Verhältnis eines Paars hebt und dann
  jedem anderen zu viele LP gäbe); zeigt das Fenster keinen Begleiter mit bekanntem Rang, ist die Gefährdung unbekannt.
  Damit macht ein Tausch den Kader messbar stärker, wenn der neue mehr LP hat (*Tausch gegen Gefährdung*). Mit den
  kleinsten gezeigten LP für jeden nicht gezeigten brächte ein stärkerer keine LP, und Level und Safe win tauschten bei
  gemessener Gefährdung jeden Platz ohne Rolle (A806).
  | Ziel | Reihenfolge nach den Rollen | Auffüllen | Unbekannte Gefährdung |
  |---|---|---|---|
  | Level | unter der Levelgrenze zuerst, dann der niedrigste Rang; bei gleichem Rang wer eine Schwäche neu abdeckt, dann der Schwächenwert, dann wer im letzten Lauf fehlte | jeder Platz unter der Levelgrenze; fehlen welche, die niedrigsten ab ihr, bis nicht gefährdet; ist auch ein voller Kader unter der Levelgrenze gefährdet, tritt an die Stelle des schwächsten Platzes der rangniedrigste außerhalb, der mehr LP hat (eine Rolle nur gegen dieselbe) – zuerst unter der Levelgrenze, dann ab ihr –, bis nicht gefährdet | als gefährdet beim Auffüllen (volle Größe); kein Tausch eines Kaders unter der Levelgrenze (Z2) |
  | Safe win | wie Score nach der Hüllkurve (Z28, A1060), verkleinert für Punkte nur auf eine gemessen getragene Größe, gegen Gefahr nach *Verkleinern nur auf gemessen Getragenes (Z28)* (A1062); danach auf den Plätzen hinter dem Kern und der kleinsten tragenden Zahl, vom letzten an, je ein Begleiter unter der Levelgrenze, der niedrigste zuerst, nie der letzte Treffer einer Schwäche, solange der Kader gemessen nicht gefährdet bleibt | wie Score; ist der Kader danach nicht gemessen ungefährdet, tritt an die Stelle des schwächsten Platzes der erste Stärkere außerhalb (eine Rolle nur gegen dieselbe) | als gefährdet: getauscht, bis keiner stärker kämpft; kein Nachzügler |
  | Score | zum Verkleinern je Größe das Team, das jede Rolle hält und die meisten LP auf dem Rang hat, mit dem es kämpft (A807, „Stärker“; ohne gezeigtes Verhältnis LP/VIT der Kampfrang), eine neu getroffene Schwäche zählt mit den Verlusten, die sie spart; einer unter dem empfohlenen Rang zählt 0; in voller Größe der höchste Kampfrang, gegen gemessene Gefahr der Tausch nach LP wie bei Safe win (A1059); bei gleichem wer eine Schwäche neu abdeckt, dann der Schwächenwert, dann wer im letzten Lauf fehlte (Z9: reihum auch nach dem Höchstrang) | mit zwei gezählten Läufen je Rangstufe unter den Größen, deren Chance über der Hälfte liegt (ohne Begleiter am Cap nur unter den gemessen ungefährdeten, *Angebotene Ziele (A821)*), die mit den meisten Punkten bei gewonnenem Lauf (Z29, A1062); sonst ab der kleinsten Zahl ab dem Kern (die Rollen), die nicht gefährdet ist, die Größe mit den meisten Punkten für In Unterzahl und darin die größte; bringt keine kleinere Punkte, die volle Größe, außer sie ist nach dem Tausch gemessen gefährdet und eine kleinere trägt: dann die größte tragende kleinere (A1059) | volle Größe |

  Ohne Begleiter unter Rang 25 wählt Level die Größe wie Score nach der Hüllkurve, ohne die Chance von Z29 (*Nach dem
  Höchstrang*).
  *Größe des Kaders unter Score und Safe win (sein Auftrag vom 13.12.2026, Z26 bis Z29; A1059, A1060, A1062):*
  - *Geltender Stand, Score:*
    - *Score mit Risiko (Z29):* Prüft jede Größe von voller Zahl bis zum Kern in der Reihenfolge von Score. Zulässig ist
      eine Größe, deren gezählte Läufe mehrheitlich gewonnen sind; steht kein Begleiter am Cap, muss sie zudem gemessen
      ungefährdet sein (*Angebotene Ziele (A821)*, „Score“). Gewählt wird die zulässige mit den meisten Punkten
      bei gewonnenem Lauf: In Unterzahl (`XBMContent.BonusPoints`) und, gemittelt über ihre gewonnenen Läufe, die Punkte
      nach Stürzen (Keine Verluste bei keinem, Minimale Verluste III, II, I bei einem, zwei, drei; Zeilen 3 bis 0). Bei
      Gleichstand die größere. Ist das die volle Stufe (keine Punkte für In Unterzahl gegenüber der vollen Größe), wählt
      Score die volle Größe wie unter *Volle Größe* (Kampfrang, Schwäche, Tausch gegen gemessene Gefahr). Ohne Chance –
      zu wenige Läufe – die Hüllkurve mit einem in Reserve (A1059). Level ohne Begleiter unter Rang 25 wählt nicht nach
      der Chance (*Nach dem Höchstrang*).
      - *Messung je Lauf* (`CrucibleFamiliarRuns`, Konzept 13, „Stufe 7: Gelernte Listen außerhalb der Schadenstabellen“): Je Brett hält RSR die letzten fünf Läufe einzeln:
        Rangstufe des Kaders (wie `TeamRank`), Kadergröße, gefallene Begleiter, Ausgang und in der Reihenfolge des Laufs
        jeden Einsatz mit seinem Verlust. Der älteste Lauf weicht dem neuen. Ausgang:
        - *gewonnen:* Der Endkampf endet im Brett, der Spieler lebt. Einsätze danach werden nachgetragen.
        - *verloren:* Der Lauf endet anders – der Spieler fällt, oder er verlässt das Brett vor dem Ende des Endkampfs,
          auch mitten im Endkampf.
        - Dazu je Lauf, ob jeder Einsatz erfasst ist. Nicht erfasst sind sie, wenn RSR den Lauf erst mitten im Brett
          verfolgte (Plugin dort geladen – so Lauf 1 am 13.12.; ihm fehlen die ersten Einsätze) oder er mehr Einträge
          hatte als Platz. Sein Ausgang gilt trotzdem; nur wiedergegeben wird er nicht.
      - *Gewinnchance eines Kaders:* Gezählt werden die gewonnenen Läufe dieses Bretts mit derselben oder einer schwächeren
        Rangstufe (Rangstufe der Begleiter, die die Hornwahl einsetzt, wie `TeamEndangered`) und jeder verlorene, gleich
        auf welcher Rangstufe (A1758): Was ein stärkerer Kader verlor, gewinnt ein schwächerer nicht eher, und was ein
        schwächerer verlor, zählt auf der sicheren Seite mit. Ein Lauf zählt als gewonnen,
        - wenn er gewonnen wurde und sein Kader bekannt höchstens so groß war (gemessen, mit seinen Stürzen), oder
        - wenn er gewonnen wurde, keiner fiel und die Kämpfer des Kaders seine Einsätze tragen: alle Einsätze des Laufs,
          der größte zuerst, je auf den Begleiter mit den meisten verbleibenden LP, der mehr hat als der Einsatz; LP
          bleiben von Kampf zu Kampf, keine Rast (Wiedergabe). Ein gewonnener Lauf ohne Sturz, dessen Einsätze nicht
          alle erfasst sind und dessen Kader größer oder unbekannt war, zählt nicht: Er sagt über diesen Kader nichts.
          Jeder andere Lauf zählt als nicht gewonnen – verloren, oder gewonnen mit einem größeren oder unbekannten
          Kader, aus dem einer fiel (der Einsatz, in dem einer fällt, ist nur bis zum Sturz erfasst; mit weniger
          Begleitern wäre er nicht leichter). Steht im Ring ein verlorener Lauf mit verkleinertem Kader, hat er die Annahme
          widerlegt, auf der jede Wiedergabe ruht (*Tragende Annahmen*, (a)): Dann zählen für jede Größe nur gemessene
          Läufe, und er zählt gegen jede Größe bis zu seiner (wer mit fünf verlor, gewinnt mit vier nicht eher). Ein
          verlorener Lauf in voller Größe zählt nur als verlorener Lauf; über das Verkleinern sagt er nichts. Auch die
          Hüllkurve nimmt dann für Punkte keine Größe bis zu der des verlorenen kleinen Laufs (A1758): Nach ihm ist die
          Zahl der gemessenen Läufe je Größe zunächst kleiner als zwei, und ohne diese Sperre wählte die Hüllkurve
          dieselbe Größe sofort wieder. Beides hält, bis der Lauf aus dem Ring fällt. Preis: Danach kann sich der Verlust wiederholen, höchstens in einem von
          sechs Läufen auf dem Brett.
          Mit weniger als zwei gezählten Läufen (`SpreadRuns`) gibt es keine Chance.
    - *Ohne Chance, nach der Hüllkurve (A1059):* Score verkleinert den Kader nur auf eine Größe, die Punkte für In
      Unterzahl bringt (Stufen und Punkte unter *Boni*, Grundlagen), und nimmt in dieser Stufe die größte, die die
      gemessenen Verluste mit einem in Reserve trägt; die volle Zahl zählt mit, wo sie in derselben Stufe liegt. Für jede Größe
      ab dem Kern sucht Score das Team, das jede Rolle hält und die meisten LP auf dem Kampfrang hat (A807); jeder
      gemessene Einsatz zählt dabei um so viel mehr, wie die nicht getroffenen Schwächen die Kämpfe verlängern (*Was eine
      fehlende Schwäche kostet*). Die Suche läuft beim Öffnen des Fensters und bei einer Änderung – Ziel, Kader, gezeigte
      LP, Ränge, BossModReborns Gegnerliste –, nicht je Frame (`RecommendationKey`).
    - *Volle Größe:* Bringt keine tragende Größe Punkte, wählt Score die volle Größe nach Kampfrang und Schwäche (mehr
      Treffer auf Schwächen, kürzere Kämpfe), und nur solange dieser Kader gemessen gefährdet ist, tritt an den Platz
      mit den wenigsten LP der erste Stärkere von außen (`Strengthen`, wie bei Safe win). Sein Kader umfasst mehr als 14
      Begleiter (Score und Safe win wählten am 13.12. verschiedene 14); eine reine LP-Reihenfolge hätte bei voller Größe
      Begleiter ohne Schwäche des Bretts aufgenommen, ohne dass die Sicherheit es verlangt.
    - *Sicherheit vor Punkten:* Ist dieser volle Kader nach dem Tausch noch gemessen gefährdet und trägt eine kleinere
      Zahl, spielt Score die größte tragende kleinere. Der volle Kader liest seine Verluste auf seiner eigenen
      Rangstufe, und die Schwächeren, die er dazunimmt, senken sie auf Läufe mit schwereren Verlusten; gemessen sicherer
      ist dann der kleinere, und die größte tragende behält die meiste Reserve. Geprüft wird der Kader, der gespielt
      wird, nicht eine andere Reihenfolge derselben Größe.
    - *Stärke beim Ordnen und Tauschen:* die LP auf dem Kampfrang, gerechnet in Punkten Vitalität (LP geteilt durch das
      gezeigte Verhältnis LP/VIT, gerundet). Begleiter im Kader zeigen ihre LP genau, die übrigen sind daraus geschätzt
      und lagen auf Rang 1 bis 10 bis zu zwei LP darunter (A807). In LP gerechnet gewann bei gleicher Vitalität stets
      der, der schon im Kader steht, gegen das Reihum (Z9) und die Schwäche; in Vitalität sind beide gleich. Die
      Tragfähigkeit selbst rechnet weiter in LP.
    - *Angebot:* wie unter *Angebotene Ziele (A821)*, „Score“; die Chance über der Hälfte bietet Score nicht an.
  - *Geltender Stand, Safe win (Z27, Z28; A1060, A1062):*
    - *Kader:* Safe win wählt zuerst den Kader von Score nach der Hüllkurve (Größe nach Punkten,
      volle Größe nach Kampfrang und Schwäche), kleiner als die volle Größe für Punkte nur auf eine Größe, die auf
      diesem Brett gemessen getragen hat, gegen Gefahr nach der Ausnahme unter *Verkleinern nur auf gemessen Getragenes
      (Z28)*; nie nach der Chance von Z29. Ist er nicht gemessen ungefährdet – gefährdet oder ungemessen –, tritt an die
      Stelle des schwächsten Platzes der erste Stärkere außerhalb, bis keiner stärker kämpft (`Strengthen`, ungemessen
      zählt als gefährdet).
    - *Verkleinern nur auf gemessen Getragenes (Z28):* Verkleinert für Punkte nur auf eine Größe, die auf diesem Brett
      gemessen getragen hat: ein gewonnener Lauf ohne gefallenen Begleiter mit höchstens dieser Größe und derselben oder
      einer schwächeren Rangstufe. Steht im Ring ein verlorener Lauf mit mindestens dieser Größe, gleich auf welcher
      Rangstufe und auch in voller Größe, nimmt Safe win sie nicht: Ein Kader, der nicht größer ist als ein verlorener,
      ist kein sicherer Sieg. Die Hüllkurve mit einem in Reserve gilt zusätzlich. Ohne solchen Lauf bleibt die
      volle Größe; für Punkte extrapoliert Safe win nicht. Gegen Gefahr gilt eine Ausnahme: Ist der volle Kader nach der
      Hüllkurve gefährdet, nimmt Safe win die größte kleinere Größe, die gemessen getragen hat und die Hüllkurve trägt;
      gibt es keine, die größte, die die Hüllkurve trägt (A1062: Dasselbe Modell, das den vollen Kader gefährdet nennt,
      nennt die kleinere sicher; den gefährdeten zu spielen wäre nach ihm das größere Risiko). Die kleinste tragende
      Zahl für die festen Plätze (*Nachzügler (Z27)*) ist die der Hüllkurve, unabhängig davon, ob sie gemessen ist: Sie
      sagt, wie viele Kämpfer die Verluste brauchen, nicht ob verkleinert wird.
    - *Nachzügler (Z27):* Ist der Kader gemessen ungefährdet, nimmt ein Begleiter unter der Levelgrenze (`LevelLimit`,
      bekannter Rang) einen Platz hinter dem Kern (die Rollen) und hinter der kleinsten
      tragenden Zahl ein (`Fixed`; hinter dem Kern allein reicht nicht), vom letzten Platz an, der niedrigste zuerst.
      Jeder Tausch bleibt nur, wenn der Kader danach gemessen ungefährdet ist; sonst geht der Platz zurück. Die Größe
      ändert sich nie, also auch nicht die Punkte für In Unterzahl. Nie nimmt er den Platz des letzten Treffers einer
      Schwäche des Bretts; jeder Nachzügler steht im Fenster als „levels“.
    - *Warum nur dort:* Der Kern trägt die Rollen, an denen das Überleben hängt; die kleinste
      tragende Zahl trägt die gemessenen Verluste. Die übrigen Plätze sind Reserve. Ein Nachzügler dort kostet keine
      Punkte aus der Größe, und die Gefährdungsprüfung hält die Reserve. [Schätzung: Ein schwächerer Begleiter
      auf einem Reserveplatz senkt die Punkte für LP am Ende kaum, weil die Hornwahl (K6) je Kampf die Stärkeren
      einsetzt; unbelegt, kein Lauf mit Safe win und Nachzüglern ist gemessen.]
    - *Unterschied zu Score:* Score nimmt keinen Nachzügler und tauscht ungemessen nicht. *Unterschied zu Level:* Level füllt jeden Platz mit Begleitern unter der
      Levelgrenze (Z2, Z16) und verkleinert dann nicht für Punkte; nur ohne Begleiter unter Rang 25 wählt es die Größe
      nach *Nach dem Höchstrang*.
    - *Wenn Level gewählt und nicht angeboten ist* (*Angebotene Ziele (A821)*, „Level“), steht keiner unter der
      Levelgrenze; unter Safe win nimmt der Kader dann keinen Nachzügler. Preis: Auf einem Brett, auf dem keiner mehr
      levelt, bekommen dann weniger Begleiter die halbe oder geringere Erfahrung über dem Cap (A899). Das Fenster nennt
      das nächste Brett mit Nachzüglern (A899).
    - Rest: Hält ein Begleiter einen Rollenplatz und steht kein stärkerer derselben Rolle außen, bleibt er, obwohl der
      Kader gefährdet ist (Rollen gehen vor, K7). Die Zeile sagt dann, dass der Kader weiter als gefährdet gemessen ist.
  - *Spur:* Jede Kaderwahl schreibt ihre Begründung als Zeile „crucible team: size - …“ in die Spur, einmal je Fenster
    und bei jeder Änderung; die Score-Zeile nennt die gewogenen Verluste und bei einer
    Wahl nach Chance Größe, gewonnene von gezählten Läufen, ob nur gemessene zählen, und die Punkte. Die Zeile „crucible
    team: size - …“ unter Safe win nennt Größe, Tausche (die des Score-Kaders gegen gemessene Gefahr und die von Safe
    win gegen Gefahr oder fehlende Messung zusammen), Nachzügler und die gewogenen Verluste. Jeder geschriebene Lauf
    steht als Zeile „crucible board N: run recorded - …“ mit seinem Ausgang.
  - *Im Kampf, 13.12.2026* (Build 96b5e9701, Brett 3, Sync 15, drei Läufe, zwei mit Score, einer mit Safe win):
    - Jeder Kader hatte 14 Begleiter, alle auf Rang 16 oder 17.
    - Ergebnisse 12.485, 11.460 und 12.231 Punkte, jedes „Elitär“. Legendary beginnt bei 17.875 (consolegameswiki,
      11.11.2026); es fehlten 5.390, 6.415 und 5.644 Punkte.
    - Die Grundpunkte (Abschluss, Felder, Elite, Endgegner und LP am Ende) lagen bei 8.460 bis 8.985. Die Boni lagen bei
      3.000 bis 3.500; keiner kam aus der Kadergröße.
    - Level war nicht angeboten: Kein Begleiter stand unter der Levelgrenze 16. Damit wählte das Kaderfenster unter
      jedem Ziel 14 Begleiter, und die Wertung bekam unter jedem Ziel dieselben Boni.
  - *Ursache 1, Reihenfolge:* Score ordnete „die Stärksten“ nach dem Kampfrang. Über dem Sync kämpfen alle mit dem Sync,
    also waren alle gleich stark; es entschied die Schwäche, nicht die LP.
    - *Wirkung:* Der schwerste gemessene Einsatz auf Rang 15 kostete 2.943 LP, so viel, wie die meisten Begleiter auf
      diesem Rang haben. Er gilt nur getragen, wenn ein Begleiter mit mehr LP im Kader steht: Ein Einsatz mit genau
      seinen LP ist einer, in dem er fiel.
    - Im Kader vom 13.12. hat nur der Büffel mehr LP (3.318). Stand er nicht unter den ersten, trug keine kleinere
      Größe. Score blieb bei 14, mit der Fensterzeile „no smaller team is measured to carry this board“; die Spur nannte
      den Grund nicht.
  - *Ursache 2, Verkleinern ohne Punkte:* Score nahm die kleinste tragende Zahl, auch wo sie keinen Punkt brachte.
    - Bei 8 bis 13 Begleitern verliert der Kader Reserve und bringt keinen Punkt.
    - Bei 6, wo 7 ebenso 1.250 bringt, fehlt ein Begleiter Reserve ohne Gegenwert.
    - Das widerspricht seiner Vorgabe nach dem Höchstrang: „aber nie soweit reduzieren, dass große gefahr besteht“.
  - *Ursache 3, Safe win wie Level (A1060):* Volle Größe mit den Rangniedrigsten erfüllte Z27 (ein Nachzügler nur,
    solange sicher), aber nicht seine Frage, warum Safe win keinen besseren Rang bringt als Level: Ein Kader aus den
    Niedrigsten bekommt nie die Punkte für In Unterzahl und wählt nicht nach Schwächen, auch wo alle über dem Cap mit
    demselben Rang kämpfen (Brett 3: Rang 16 vor 17, beide kämpfen mit 15).
  - *Was Score auf Brett 3 erreichen kann* (gelernte Werte vom 13.12.2026, Rang 15):
    - Die gemessenen Einsätze summieren sich auf 17.964 LP über 16 Einsätze, je Stelle der schwerste aller Läufe. Der
      schwerste ganze Lauf brachte 15.994; die Läufe der laufenden Spielversion brachten 8.511 bis 11.218.
    - Die Begleiter erholen sich zwischen den Kämpfen nicht (Icy Veins, Suchtreffer 13.12.2026; in der Spur gleich: LP
      bleiben von Kampf zu Kampf, nur Rast und Gegenstände heben sie).
    - Modell über die Stärksten seines Kaders (3.318, achtmal 2.943, 2.796, dann 2.595): Erst 8 tragen die Einsätze mit
      einem in Reserve. Mit den Einsätzen des sauber gemessenen Laufs der laufenden Version (11.218 LP, 13 Einsätze)
      trügen es 5.
    - Nach der Hüllkurve bleibt Score auf Brett 3 also bei voller Größe, bis die Revision
      („Gelernte Werte und der Rang der Begleiter“, *Über Spielversionen*) die übernommenen Werte senkt; dann prüft
      dieselbe Regel die Stufe 4–5 (2.500). Mit zwei gezählten Läufen je Rangstufe wählt Score nach der Chance (*Nach
      der Chance*: nachgebildet 5; mit den Rollen und dem Preis fehlender Schwächen nachgerechnet ebenfalls 5, *Was
      eine fehlende Schwäche kostet*).
    - Legendary braucht auf Brett 3, Grad „Normal“, rund 8.900 bis 9.400 Bonuspunkte. Selbst die Größe 1–3 (4.250)
      reichte mit den übrigen Boni dieser Läufe nicht. Drei Begleiter (höchstens 9.204 LP)
      tragen keinen gemessenen Lauf mit einem in Reserve.
    - Über die Kaderwahl allein ist Legendary auf Brett 3 mit diesen Messungen nicht erreichbar, auch mit dem Risiko,
      das Z29 erlaubt [Schätzung: *Nach der Chance*]. Den Fehlbetrag schließt der Grad des Laufs, den der Spieler vor
      dem Lauf wählt: Mit denselben Läufen und 6.250 für den zweiten Grad kämen 18.735, 17.710 und 18.481 Punkte heraus,
      also Legendary in zwei von dreien, mit 9.000 für den dritten in allen. Unbelegt ist, wie viel schwerer der Grad
      die Kämpfe macht; Lasten auf einem höheren Grad sind nicht gemessen. Dazu kommen Boni, die nicht an der Größe
      hängen und in diesen Läufen fehlten (ohne Rast 1.000, alle Begleiter mit vollen LP 1.000, Fütterung, gehaltene
      Gegenstände; *Boni*, Grundlagen); welche davon der Weg ohne Gefahr hergibt, entscheidet K15 je Lauf.
    - Score arbeitet darauf hin: Es nimmt jede Punktstufe, sobald die Messung sie trägt, und der Laden und die
      Gegenstände halten unter jedem Ziel die Boni, die der Weg ohne Gefahr hergibt (K15).
    - *Nach der Chance* (die drei Läufe vom 13.12.2026 nachgebildet, A1062): Die Läufe sind nicht einzeln gespeichert.
      Nachgebildet aus den LP der Begleiter in den Zeilen „crucible agents“ der Spur: jeder Rückgang eines Begleiters
      zwischen zwei Zeilen als Einsatz. Lauf 1 (ab der Fortsetzung, also nicht jeder Einsatz erfasst): 8 Einsätze,
      6.188 LP; Lauf 2: 9, 7.022 LP; Lauf 3: 13, 11.098 LP. Lauf 3 deckt sich mit dem sauber gemessenen Lauf aus A1059
      (11.218 LP über 13 Einsätze). Wiedergabe über die Stärksten seines Kaders (3.318, dann 2.943 …), ohne Rast:
      - Gezählt Läufe 2 und 3. 3 Begleiter tragen 1 von 2 (keine Mehrheit), 4 und 5 je 2 von 2, 2 keinen.
      - Score wählte damit 5 (In Unterzahl 4–5, 2.500; bei Gleichstand mit 4 die größere). Ein Rückgang zwischen zwei
        Zeilen fasst mehrere Einsätze zusammen; die Packung wird dadurch strenger, nicht günstiger.
      - Mit den übrigen Boni dieser Läufe (Grundpunkte 8.460 bis 8.985, Boni 3.000 bis 3.500) ergäbe das rund 14.000 bis
        15.000 Punkte, mit 3 Begleitern (4.250) rund 15.700 bis 16.700. [Schätzung: Legendary (17.875) liegt auf Brett 3 über dem,
        was die Größe allein bringt; der Rest liegt am Grad des Laufs und an Boni, die nicht an der Größe hängen
        („Was Score auf Brett 3 erreichen kann“).]
  - *Grundlagen:*
    - Der Lauf ist verloren, wenn der Spieler fällt; ein gefallener Begleiter kostet Punkte, nicht den Lauf
      (`XBMScoreBonus` 0 bis 3: „Clear the board with 3 incapacitated familiars“ bis „no incapacitated familiars“,
      xivapi, gelesen 13.12.2026). Ein Brett mit gefallenen Begleitern wird also abgeschlossen.
    - Punkte nach *Boni* (Grundlagen): Ein gefallener Begleiter kostet 250 (Keine Verluste gegen Minimale Verluste
      III), ein Stufensprung der Größe 1.250 bis 1.750 (In Unterzahl).
  - *Gewinnchance, was sie misst:* Ein gemessener Lauf zählt mit seinem Ausgang. Eine Wiedergabe zählt nur, wo kein
    Begleiter fiele. Diese Bedingung ist strenger als der Sieg, die Wiedergabe selbst aber günstiger als der Kampf:
    Die Packung verteilt die Einsätze günstiger als die Hornwahl (K6), und dass ein kleinerer Kader nicht mehr
    verliert, ist unbelegt (*Tragende Annahmen*, (a)). Eine untere Schranke des Siegs ist sie nur, wenn beide Annahmen
    stimmen und der Spieler nicht fällt, während seine Begleiter stehen [Schätzung: Der Spieler ist geschützt, wie die
    Falsifikation (2) unter „Ziel des Laufs“ zeigt (*Falsifikation*, „Bauart falsch“)]. „Über 50 %“ ist für gemessene
    Läufe nachgewiesen, für Wiedergaben nur unter diesen Annahmen; Abfang: Ein mit verkleinertem Kader verlorener Lauf sperrt
    die Wiedergaben jeder Größe. Ein weiterer Preis ist eine Größe, die gewänne, aber nicht ohne Sturz, und
    deshalb nicht gewählt wird, bis ein Lauf in ihr gemessen ist.
  - *Was „höchstmöglicher Score“ heißt:* Sein Wortlaut setzt die Grenze („Gewinnchance über 50%“) und das Ziel
    („dabei höchstmöglichen Score“). Gewählt wird deshalb das Maximum der Punkte bei gewonnenem Lauf unter den
    zulässigen Größen, nicht der Erwartungswert über Sieg und Niederlage. Gegenposition: Der Erwartungswert wöge eine
    sicherere Größe gegen ihre Punkte; dafür bräuchte er die Punkte des ganzen Laufs, die vor dem Lauf niemand kennt
    (Grundpunkte 8.460 bis 8.985 in den Läufen vom 13.12., je nach Weg und LP am Ende), und er setzte die Grenze, die er
    gezogen hat, durch eine eigene. Seine Grenze gilt.
  - *Optionen:*
    - *Reihenfolge und Größe nach der Hüllkurve (A1059):*
      - (0) *Nullvariante.* Score bleibt auf Brett 3 bei 14, und die Spur sagt nicht warum.
      - (a) *LP-Reihenfolge und Größe nach Punkten* (gewählt). Stärken: Die Gefährdungsprüfung bekommt die Begleiter,
        die sie tragen; ohne Punkte wird nicht verkleinert, innerhalb einer Stufe die größte Zahl. Schwäche: Ein
        Begleiter mit vielen LP, der keine Schwäche trifft, verlängert Kämpfe. Beseitigt für die volle Größe: Dort wählt
        Score nach Schwäche und tauscht nur gegen gemessene Gefahr. Im verkleinerten Kader gehen die Rollen vor, danach
        zählen die LP, und jede nicht getroffene Schwäche geht mit ihrer Verlängerung in die Verluste ein; die Hornwahl (K6) wählt je Kampf nach Schaden. Chance: Sinken die
        übernommenen Werte, verkleinert dieselbe Regel ohne neuen Build. Bedrohung: keine neue; die Gefährdungsprüfung
        bleibt dieselbe.
      - (b) *Rast in die Tragfähigkeit einrechnen.* Auf Brett 3 liegt kein Rastplatz auf jedem Weg: Die Felder 7 und 14
        sind Rastplätze, ein Weg über Elite 4 und Schatz 6 und über das Zufallsfeld 13 umgeht beide
        (`XBMContentStageEvent`, `XBMContentStageEventMap`, xivapi 13.12.2026). Eine eingeplante Rast bindet also den
        Weg (K10). Gewinn auf Brett 3 höchstens 6–7 mit zwei Rasten: +1.250 Punkte, dafür −1.000 für „nicht gerastet“.
        Verworfen: Der Gewinn ist kleiner als der Preis eines Wegs, den K10 nicht nimmt; dann fiele ein Begleiter.
      - (c) *Nur die Werte der laufenden Version lesen.* Dann trügen es auf Brett 3 fünf. Verworfen: Die übernommenen
        Werte gelten schützend bis zu ihrer Widerlegung; das ist seine Entscheidung „asymmetrisch“ (Konzept 13, Stufe
        6).
      - (d) *Score nimmt mehr Gefahr für Legendary.* Gebaut mit der Schranke „Gewinnchance über 50 %“ (Z29, seine
        Präzisierung vom 13.12.2026; „Score mit Risiko“).
    - *Schranke „Gewinnchance über 50 %“ (A1062):*
      - (0) *Nullvariante: nur die Hüllkurve mit einem in Reserve.* Score verkleinert auf Brett 3 nicht; Z29 bleibt
        unerfüllt.
      - (A) *Hüllkurve ohne Reserve.* Die Hüllkurve ist der schwerste Einsatz je Stelle über alle Läufe, schwerer als
        jeder einzelne Lauf; ohne Reserve misst sie trotzdem den schlechtesten Fall, keine Chance. Erfüllt „über 50 %“
        nicht prüfbar.
      - (B) *Median der Hüllkurve je Stelle.* Braucht die Einsätze je Lauf ohnehin; ein Median je Stelle mischt Stellen
        verschiedener Läufe zu einem Lauf, den es nie gab.
      - (C) *Chance je Lauf, gemessene Läufe mit Ausgang, sonst Wiedergabe ohne Rast* (gewählt). Stärken: misst
        „über 50 %“ an ganzen Läufen; ein gemessener Lauf geht mit seinem Ausgang ein und schaltet nach einem Verlust
        die Wiedergaben seiner Größe ab; altert über den Ring. Schwächen: Die Packung ist günstiger als die Hornwahl
        (K6); fünf Läufe geben eine grobe Chance (0, 20, … 100 %). Chancen: Mit jedem Lauf in kleinerer Größe misst
        Score genau die Größe, die es spielt. Bedrohungen: ein Patch, der die Lasten ändert (der Ring braucht fünf
        Läufe, bis er nur noch die neue Version hält).
      - (C′) *Wie C, dazu Wiedergabe mit Rast an den Rastplätzen des Laufs* (verworfen, A1062): Die Rast
        wählt K10 nur, wo der Spieler die Rast trägt, und den Klick macht der Spieler; nichts sagt K10, dass Score auf
        sie gebaut hat. Eine Größe, die nur mit Rast die Mehrheit trägt, läge ohne sie bei höchstens der Hälfte – unter
        Z29.
      - (D) *Erwartungswert ohne Schwelle.* Wählt auch unter 50 %; widerspricht Z29.
  - *Gegenthesen:*
    - *Ein kleiner Kader verliert mehr, als die Wiedergabe annimmt* (die tragende Annahme aus A1059): Die Hornwahl
      setzt je Kampf bis zu drei ein; im kleinen Kader trägt derselbe Begleiter öfter, angeschlagen, und fehlt eine
      Schwäche, dauern Kämpfe länger. Nicht widerlegt. Abfang: Der Lauf in kleiner Größe wird selbst gemessen; ein
      Sturz kostet 250 und geht in die Punkte ein, ein verlorener Lauf schaltet die Wiedergaben jeder Größe
      ab, bis er aus dem Ring fällt. Preis: ein verlorener Lauf, bevor die Größe gesperrt ist.
    - *Die Wiedergabe ist zu günstig* (A1062): Die Einträge kennen keine Kampfgrenzen; zwei Einsätze desselben
      Kampfs können auf einen Begleiter fallen. Im Spiel teilen sich weniger Begleiter einen Kampf ebenso. Ein Einsatz,
      in dem ein Begleiter fiel, zählt nur seine LP bis zum Sturz; deshalb geht ein Lauf mit Sturz nie als Wiedergabe
      ein, nur als gemessener Lauf seiner eigenen oder einer größeren Größe.
    - *Fünf Läufe sind zu wenig für 50 %:* Bei drei von fünf liegt die wahre Chance mit erheblicher Unsicherheit um
      60 % [Schätzung: mit gleichverteiltem Vorwissen P(Chance > 50 %) ≈ 0,88 bei 2 von 2, 0,69 bei 2 von 3, 0,66 bei 3
      von 5]. Z29 verlangt eine Schwelle, keine Konfidenz; die Mehrheit der gezählten Läufe ist die strengste Lesart,
      die mit fünf Läufen prüfbar ist. Mehr Läufe hielten einen Patch länger fest (Bedrohung unter Option (C)).
    - *Safe win verkleinert für Punkte erst nach einem Lauf* (Preis von Z28): Ohne gewonnenen Lauf ohne Sturz in einer
      kleineren Größe bleibt Safe win in voller Größe, außer der volle Kader ist nach der Hüllkurve gefährdet. Das ist
      die Ordnung von Z28: sicher vor Punkten.
  - *Falsifikation:*
    - *Hüllkurve (A1059):*
      - (1) *Kein Defekt:* Widerlegt am 13.12.: Score kam mit 14, ohne Grund in der Spur. Die Ordnung nach Kampfrang
        widersprach A807.
      - (2) *Option falsch, die LP-Reihenfolge schwächt den Kader im Kampf:* Bei voller Größe widerlegt, dort gilt sie
        nicht (*Volle Größe*). Im verkleinerten Kader teilweise: Ein Begleiter mit vielen LP ohne Schwäche des Bretts
        verlängert die Kämpfe gegen die Gegner, deren Schwäche keiner trifft, um 3 bis 5 % [Schätzung: *Was eine
        fehlende Schwäche kostet*]. Die Rechnung trägt diese Verlängerung, bevor sie eine Größe zulässt.
      - (3) *Ausgeliefert, und nichts ändert sich, warum?* Auf Brett 3 bleibt Score nach der Hüllkurve bei 14, weil erst
        8 tragen; das gilt, bis zwei Läufe je Brett und Rangstufe gezählt sind (danach *Score mit Risiko*). Sichtbar
        wird das an der Zeile „crucible team: size - …“ unter Score mit der Zahl, die trägt. Eine Änderung zeigt sich,
        sobald die Revision die übernommenen Werte senkt, oder auf einem Brett mit kleineren Verlusten.
    - *Chance (A1062):*
      - (1) *Kein Defekt:* Widerlegt: Score blieb am 13.12. bei 14 (A1059), Z29 verlangt Risiko bis 50 %.
      - (2) *Option falsch:* Die Wiedergabe trägt, wo der Kampf es nicht tut (Gegenthese 1). Nicht widerlegbar ohne Lauf
        in kleiner Größe; deshalb die Selbstkorrektur über verlorene Läufe und die Vorhersagen unter *Tragende
        Annahmen*.
      - (3) *Ausgeliefert, und nichts ändert sich, warum?* Die Läufe vor diesem Build sind nicht einzeln gespeichert:
        Die ersten zwei Läufe je Brett und Rangstufe wählt Score nach der Hüllkurve (auf Brett 3 also 14). Erst danach
        greift die Chance. Sichtbar an „crucible board N: run recorded - …“ und an der Score-Zeile mit
        „of … runs counted“.
    - *Safe win (A1060):* (1) *Kein Defekt:* widerlegt – am 13.12. wählte Safe win 14 Begleiter auf Rang 16 und 17, ohne
      jeden Bonus aus dem Kader, wie Score. (2) *Option falsch, Nachzügler kosten Punkte:* auf Reserveplätzen nur über
      die Kampfdauer (Schätzung unter *Warum nur dort*); Größe und Kern bleiben. Wo die Prüfung einen
      Nachzügler zurückweist, bleibt der Stärkere. (3) *Ausgeliefert, und nichts ändert sich, warum?* Auf Brett 3 trägt
      nach der Hüllkurve erst eine Größe ohne Punkte (*Was Score auf Brett 3 erreichen kann*: erst 8), und keiner steht
      unter der Levelgrenze: Bis zwei Läufe je Brett und Rangstufe gezählt sind, wählt Safe win dann denselben Kader wie
      Score, nur ungemessen mit Tausch; danach wählt Score nach der Chance (auf Brett 3 nachgebildet 5), und Safe win
      bleibt bei 14, bis eine kleinere Größe gemessen getragen hat oder der volle Kader nach der Hüllkurve gefährdet
      ist. Sichtbar an der Zeile „crucible team: size - …“ unter Safe win.
  - *Tragende Annahmen:*
    - (a) Ein kleinerer Kader verliert im Lauf nicht mehr LP als der volle. Die Hornwahl setzt je Kampf bis zu drei ein,
      gleich welche Größe; die Zahl der Einsätze hängt an den Kämpfen, nicht an der Kadergröße. Unbelegt für kleine
      Kader: Die gemessenen Läufe trugen zehn bis fünfzehn Begleiter, je die volle Größe ihres Bretts; ein einziger auf
      Brett 2 trug sechs (A899), und seine Verluste sind nicht einzeln festgehalten. Zwei Abweichungen vom Modell: Die Hornwahl (K6) wählt nach Schaden mit
      eigener LP-Prüfung und verteilt die Einsätze nicht so günstig wie `CarriesLosses`; fehlt im kleinen Kader eine
      Schwäche, dauern Kämpfe länger. Puffer ist der eine Begleiter in Reserve. *Wenn sie nicht stimmt:* Fällt ein
      Begleiter, lernt `RecordFamiliarLoss` den Einsatz mit allen LP, die er hatte; dieser Einsatz ist danach nur
      getragen, wenn ein Begleiter mit mehr LP im Kader steht, und Score wählt im nächsten Lauf auf diesem Brett und
      dieser Rangstufe größer oder stärker. Preis: ein gefallener Begleiter je Brett und Rangstufe, im Lauf, in dem es
      geschieht (dort fallen „keine Verluste“ und „alle mit vollen LP“ weg). Messweg: die Zeile
      „crucible board N: the familiars lost …“ eines Laufs mit kleinerem Kader gegen die Zahl, mit der er gewählt wurde.
      Für die Chance (Z29) ebenso der Lauf in kleiner Größe mit seiner Zeile „run recorded“ (Stürze und Ausgang).
      Vorhersagen `predictions/2026-12-13.json`, „crucible-team-size-line-form“ und „crucible-team-safe-win-line-form“.
    - (b) Der Spieler fällt nicht häufiger, solange seine Begleiter stehen; Messweg: ein verlorener Lauf in kleiner
      Größe.
    - (c) Ein Endkampf, an dessen Ende der Spieler lebt und im Brett ist, ist gewonnen; Messweg: die Abrechnung
      (`XBMResult`) nach jedem Lauf, der als gewonnen geschrieben ist. Vorhersagen `predictions/2026-12-13.json`,
      „crucible-run-recorded-line-form“ und „crucible-team-score-chance-line-form“.
  *Was aufging (Z8):* Im Brett hatte A804 für Safe win eine eigene Regel
  („jede Entscheidung, als gäbe es keinen Bonus"); sie entfällt, denn Z7 verlangt unter jedem Ziel „sicher, dann Bonus",
  und K15 hält einen Bonus nur, solange der Weg ohne die Handlung sicher ist. Für alle Ziele gilt: Der Laden fragt die
  Prüfungen von K8 und Weg statt eines Modells (K10, „Nur was K8 benutzt"), und was der letzte GCD des Endkampfs kauft,
  wiegt nur Punkte gegen Punkte (A712, A695, K8 Schaden). Im Kader gingen die drei Ziele in eine Bauart auf: Level füllt
  unter der Levelgrenze ohne Nachweis und ab ihr nur gegen Gefährdung; Safe win nimmt den Kader von Score, verlangt den
  Nachweis der Sicherheit und setzt Nachzügler nur auf Reserveplätze (Z28, A1060). Ein eigenes Ziel bleibt es, weil es
  den Preis „weniger Erfahrung für mehr Reserve" anders wählt (Wahl des Spielers, seine Präzisierung vom 03.11.2026).
  *Wechselwirkungen:* Die Hornwahl (K6) wählt je Kampf unter dem Kader – ein schwacher Kader verlängert Kämpfe, und die
  Lasten des Spielers je Rangstufe fallen bis zur ersten Messung auf die schwersten aller Läufe zurück (A729): Bonuswahl
  (K15) und Wegtest rechnen dann zu günstig, die Heilung unter der Trankschwelle (K8) bleibt. Die Größe nach Punkten
  bringt In Unterzahl, wo Score, Safe win oder Level ohne Nachzügler auf eine Stufe verkleinert (Brett 3: höchstens
  sieben; die Stufen je Brett aus `XBMContent.BonusPoints`). Das Reihum vergleicht mit dem Kader beim
  Öffnen des Fensters (A806), nicht mit dem nach „Apply". Die Abrechnung hebt den gelernten Rang (A799). Die Punkte von
  In Unterzahl liest das Kaderfenster für das Brett des Agenten (A807): Das Brett, auf dem
  der Spieler steht, gibt es im Kaderfenster nicht; mit ihm brächte die kleinere Größe nie einen Punkt.
  *Falsifikation:* (1) *Kein Defekt:* widerlegt – am 14.11.2026 (Builds 13e4a15d0 und fcd5c89c3) blieben die Begleiter
  unter dem Cap bis auf zwei zu Hause, er wählte selbst. (2) *Bauart falsch – die Gefährdung misst nur die Verluste der
  Begleiter, nicht den Spieler:* Der Spieler ist im Brett durch K8, K15 und den Wegtest geschützt, die mit seinen
  eigenen Lasten rechnen; der Kader verschiebt diese Lasten nur über die Kampfdauer (Preis unter *Wechselwirkungen*).
  Eine Gefährdung des Spielers durch einen schwachen Kader misst keine Quelle getrennt – sie zeigt sich als höhere Last
  je Rangstufe (A729), und die lernt RSR. (3) *Ausgeliefert, und nichts ändert sich:* Er übernimmt nicht („Apply"); das
  Ziel steht nach der Übernahme der alten Einstellung auf Score (das Fenster zeigt es); die Ränge lesen 0 (Spur
  „0 unknown", A803); keine Verluste sind gemessen – dann füllt Level jeden Platz, Safe win tauscht bis zu den
  stärksten, Score bleibt in voller Größe. Genau das trat in jedem Lauf ein, solange RSR auf dem Brett das Brett 0 las
  und kein Endkampf den Verlust je Brett lehrte (Fall A807; seine Läufe vom 14.11.2026: Verluste je Kampf gelernt, je
  Brett keiner, Teamrang nie gelesen, alle Tabellen „by rank" leer). Der erste Endkampf je Brett lehrt ihn (A807); bis
  dahin gilt der Kader als ungemessen (Preis: je Brett und Rangstufe ein Lauf ohne Größe nach Punkten unter Score, unter
  Safe win der stärkste Kader, bis der erste Endkampf die Verluste lehrt; die Chance von Z29 erst nach zwei gezählten
  Läufen).
  *Vorhersage:* Die Wahl der niedrigsten unter der Grenze beurteilt die Auswertung eines Uploads von Hand (A1024), am
  06.12.2026 auf Brett 3 bestätigt: angefordert Rang 14 und 15, liegen blieben die auf Rang 16. „board-familiar-loss"
  (A807, A1036): Die Zeile „crucible board N: the familiars lost …" steht nur, wenn der Lauf einen neuen Höchstwert
  speichert; die Vorhersage prüft deshalb ihre Form, nicht ihr Erscheinen nach jeder Abrechnung; „team-rank-step-runs"
  (A803) prüft die Zeile „crucible team rank …" auf jedem Brett.
- *Angebotene Ziele (A821):* Das Kaderfenster bietet nur Ziele an, die auf diesem Brett tragen.
  - *Seine Vorgaben (15.11.2026):* „wenn im brett alle begleiter über der maximalstufe des brettes sind, dann leveln nicht
    mehr anbieten" und „umgekehrt, wenn im brett kein begleiter auf maximalstufe ist, dann bonus nur anzeigen, wenn
    absolut sicher, dass dieser auch sicher erreicht werden kann".
  - *Grundlage (belegt):* Die Maximalstufe des Bretts ist sein Levelcap, `XBMContent` Spalte 36 (5, 10, 15, 20, 25);
    Spalte 35 trägt 3, 8, 13, 18, 23; der empfohlene Rang, den das Spiel am Brett zeigt, ist dieser Wert minus 2 (1, 6,
    11, 16, 21). Eine eigene Grenze für Erfahrung führt das Blatt nicht (xivapi v2, 15.11.2026). Begleiter über dem Cap
    steigen weiter im echten Rang: Auf Brett 2 (Cap 10) stiegen am 14.11.2026 Begleiter von 11 auf 12 (A799).
  - *Level* wird angeboten, solange ein Begleiter mit bekanntem Rang unter der *Levelgrenze* steht. Die Levelgrenze ist
    der Cap des Bretts, und gibt es ein nächstes Brett, dessen Mindestrang, wenn der höher liegt.
    - *Sein Nachtrag (15.11.2026):* „level auch noch, wenn begleiter unterhalb des mindestlevels des darauffolgenden
      brettes, ausser es gibt keine bretter mehr".
    - *Mindestrang* ist der empfohlene Rang, den das Spiel am Brett zeigt: `XBMContent` Spalte 35 minus 2 (Brett 2 zeigt
      6, Brett 3 zeigt 11; `CrucibleBoard.RecommendedRank`, A579). Darunter setzt die Hornwahl einen Begleiter nur als
      Ersatz ein (K6). Wer unter dem Mindestrang des nächsten Bretts steht, sitzt dort also auf der Bank; hier gelevelt,
      kämpft er dort mit.
    - *Beispiel:* Brett 2 (Cap 10), Brett 3 zeigt Mindestrang 11. Ein Begleiter auf Rang 10 kämpft auf Brett 2 voll,
      wäre auf Brett 3 aber nur Ersatz. Level nimmt ihn mit, und die Levelgrenze auf Brett 2 ist 11. Auf Brett 5 gibt es
      kein nächstes Brett; die Grenze bleibt der Cap 25.
    - *Füllen (Z2):* Unter Level füllen zuerst Begleiter unter der Levelgrenze jeden Platz, die niedrigsten zuerst.
      Wer zwischen Cap und Grenze steht, kämpft mit dem Cap, also voll; der Kader wird dadurch nicht schwächer.
    - Steht keiner unter der Grenze, hat Level nach Z2 keinen Platz zu füllen: Es nähme nur die Rollen und füllte gegen
      Gefährdung auf, ohne dass einer levelt. Ist Level gewählt und nicht angeboten, spielt RSR auf diesem Brett Safe
      win (sicher, dann Punkte, Z28, A1060). Stehen alle auf Rang 25, gilt *Nach dem Höchstrang* (Größe nach der
      Hüllkurve mit einem in Reserve, nie nach der Chance von Z29).
  - *Score* wird angeboten, wenn ein Begleiter den Cap erreicht. Steht keiner darauf, wählt Score nur unter Größen,
    die gemessen ungefährdet sind (`TeamEndangered` false): Die Chance über der Hälfte (Z29) wählt
    dort unter den ungefährdeten Größen. Angeboten wird
    Score dann, wenn der Kader, den es so spielen würde, gemessen ungefährdet ist. „Ungemessen" oder „gefährdet" ist
    nicht „absolut sicher". Ist Score gewählt und nicht angeboten, spielt RSR Safe win. Grund der Wahl unter den
    ungefährdeten: Prüfte das Angebot nur den Kader nach der Chance, fiele Score ganz weg, sobald die Chance eine
    gefährdete kleinere Größe wählt, obwohl eine ungefährdete Größe Punkte trüge; so steht Score überall zur Wahl, wo ein
    ungefährdeter Score-Kader besteht, und dieser Kader ist der gespielte. Preis: Auf einem solchen Brett verkleinert
    Score nicht auf eine Größe, die nur nach der Chance trägt, und bringt dort weniger Punkte für In Unterzahl als mit
    Begleiter am Cap.
  - *Safe win* wird immer angeboten.
  - *Gespeichert bleibt seine Wahl:* Das nächste Brett bietet sie wieder an, wo sie trägt. Das Fenster hebt das
    gespielte Ziel hervor und sagt, warum seine Wahl hier fehlt.
  - *Optionen:* (0) Nullvariante: jedes Ziel immer angeboten – Level ohne einen Begleiter unter der Grenze nähme einen
    kleinen Kader, ohne dass einer levelt, und Score ohne Begleiter am Cap stünde zur Wahl, auch wo er nicht sicher ist;
    beides widerspricht seinen Vorgaben. (A) Eine nicht angebotene Wahl verwerfen statt speichern: Das nächste Brett,
    auf dem sie trüge, böte sie nicht mehr von selbst an (*Gespeichert bleibt seine Wahl*). (B) Gebaut: nur tragende
    Ziele, eine nicht angebotene Wahl spielt Safe win, das Fenster sagt warum. (C) Score nach der Chance (Z29) anbieten:
    verworfen, seine Vorgabe verlangt ohne Begleiter am Cap „absolut sicher“ (*Score*). (D) Gebaut, als Teil von (B):
    ohne Begleiter am Cap wählt Score nur unter gemessen ungefährdeten Größen; prüfte das Angebot dagegen den
    Kader nach der Chance, fiele Score weg, wo eine ungefährdete Größe Punkte trüge (*Score*).
  - *Abwägung im Kampf:* (B) stärkt: Nur Ziele, die auf diesem Brett tragen, stehen zur Wahl, und eine fehlende Wahl
    spielt sicher. Schwäche: Wo Score nach der Chance kleiner gespielt hätte, spielt RSR Safe win, mit weniger Punkten
    für In Unterzahl (*Score*). Chance: Die gespeicherte Wahl kehrt zurück, wo sie trägt. Bedrohung: Ohne bekannten Rang
    fehlt Level (Falsifikation (3)). (0) bietet Level an, wo keiner levelt, und Score ohne Sicherheit; (A) verliert die
    Wahl für das nächste Brett; (C) widerspricht seiner Vorgabe. Es überwiegt (B).
  - *Falsifikation:* (1) *Kein Defekt:* Level ohne Begleiter unter dem Cap nahm einen kleinen Kader (Code `LevelTeam`:
    Nachzügler zählten bis Rang 25, gefüllt wurde nur unter dem Cap). (2) *Option falsch – Leveln über dem Cap lohnt
    doch:* Wenig – über dem Cap bekommt ein Begleiter die Hälfte und weniger (A899, „Zusammengeführt"). RSR spielt dann
    Safe win (sicher, dann Punkte, A1060; Nachzügler gibt es hier keine) und nennt das nächste Brett, auf dem sie bis
    zum Cap stehen. (3) *Ausgeliefert, nichts ändert sich:* Wenn kein Rang bekannt ist. Dann zählt niemand als unter der
    Levelgrenze, Level fehlt, und Safe win spielt; Fenster und Spur sagen, dass Level nicht angeboten ist und Safe win
    gespielt wird, und nennen das nächste Brett mit Nachzüglern, wo eines bekannt ist.
- *Kader stimmt: Start statt Apply (A821):*
  - *Seine Vorgabe (15.11.2026):* „wenn am anfang des brettes die auswahl der begleiter mit den vorgeschlagenen
    übereinstimmt, dann nicht apply anzeigen, sondern start/spielen und bei pressen des buttons dann das brett starten."
  - *Geltender Stand:* Stimmt der Kader mit der Empfehlung überein (gleiche Begleiter), läuft keine Übernahme und steht
    die Brettwahl offen, heißt der Knopf in RSRs Teamfenster „Start“; steht die Brettwahl nicht offen, steht statt
    „Apply“ die Zeile „Team ready“ (A821, A846). Er sucht in der Brettwahl den Knopf, an dem das Spiel genau das
    gemessene Ereignis hinterlegt hat (ButtonClick, Parameter 9), und löst es aus wie ein Mausklick: dasselbe Ereignis
    an dasselbe Fenster (`ReceiveEvent`, wie ECommons' `ClickAddonButton`), nur wenn der Knopf sichtbar und aktiv ist.
    Erscheint danach die Inhaltsbestätigung, drückt RSR dort „Beginnen“ (`AddonMaster.ContentsFinderConfirm.Commence`,
    ECommons), sobald der Knopf aktiv ist – einmal, nur nach dem eigenen Start und solange es auf ihn wartet. Findet RSR
    den Knopf nicht, bleibt „Team ready“ mit dem Grund stehen; kein anderer Knopf, kein Aufruf einer Agentenfunktion.
    - *Selbstprüfung (A897):* Die Brettwahl schließt mit dem Druck, die Bestätigung kommt vom Server später. Gemessen in
      seiner Spur vom 18.11.2026: 1,7 s danach, zweimal. Ein Fehlschlag ist deshalb erst eines von beiden: Die Brettwahl
      steht wieder offen, ohne dass eine Bestätigung kam, oder der Gebietswechsel führt nicht ins Brett. Dann schreibt
      die Spur es, und RSR bietet „Start“ in dieser Sitzung nicht mehr an; den Klick macht er selbst. Dazwischen wartet
      RSR, ohne feste Frist, weil das Spiel jeden Ausgang selbst anzeigt. Grund (Fall A897): Gälte schon das Schließen
      der Brettwahl ohne Bestätigung als Fehlschlag, urteilte RSR 7 ms nach dem Druck – so in beiden Läufen vom
      18.11.2026: „Beginnen“ drückte er selbst, und „Start“ fehlte für den Rest der Sitzung. Schließt die Bestätigung,
      ohne dass er das Gebiet wechselt, und steht die Brettwahl noch – zurückgezogen –, gilt das nicht als Fehlschlag;
      „Start“ steht wieder bereit.
    - *Im Kampf:* ein Klick in RSRs Fenster statt dreier (Teamfenster prüfen, Herausfordern, Beginnen).
    - *Spur:* „crucible start: …“ beim Druck, bei „Beginnen“ und bei jedem Abbruch.
    - *Messmittel:* Die Fensterspur schreibt jedes Ereignis des Teamfensters (`XBMPetParty`, Dalamud `PreReceiveEvent`):
      Ereignisart, Parameter, Knoten. Ein Klick auf seinen Startknopf steht so in der nächsten Spur.
  - *Grund, gemessen (A846, sein Upload vom 16.11.2026, Brett 2, zweimal):* Kein Klick im Teamfenster. Teamfenster und
    Brettwahl (`XBMStageDetailList`) stehen zugleich offen; gestartet hat er in der Brettwahl (ButtonClick, Parameter
    9), angenommen in der Inhaltsbestätigung (`ContentsFinderConfirm`, ButtonClick, Parameter 8), zwei Sekunden später
    stand er im Brett. Das Ereignis, das der Knopf auslösen muss, gehört also der Brettwahl, nicht dem Teamfenster.
  - *Grundlagen (A821, Binärcode vom 13.11.2026):* `AgentXBMPetParty` verteilt die Ereignisse seines Fensters über eine
    Sprungtabelle. Zwei Fälle mit Meldung sind Speichern und Laden eines gespeicherten Kaders (LogMessage 11486
    „No saved team composition exists for this board.", 11490 „Unable to save. A team has not been formed.").
    `ConfirmSelection` (ClientStructs) behandelt das Ereignis mit Wert 1 und arbeitet an der Begleiterliste. Welches
    Ereignis das Brett startet, zeigt weder der gelesene Teil noch eine Quelle. Ein geratener Aufruf einer Spielfunktion
    kann das Spiel beenden (A793, A794) oder etwas anderes auslösen.
  - *Optionen:* (0) Nullvariante: „Apply“ bleibt, du startest in der Brettwahl und drückst „Beginnen“ selbst – drei
    Klicks (*Im Kampf*). (A) Den Knopf über seinen Text suchen: verworfen (*Gegenthese (gleich bauen, Knopf über seinen
    Text suchen)*). (B) Eine Agentenfunktion des Teamfensters aufrufen: verworfen, welches Ereignis das Brett startet,
    zeigt keine Quelle, und ein geratener Aufruf kann das Spiel beenden (*Grundlagen (A821, Binärcode vom
    13.11.2026)*). (C) Gebaut: das gemessene Ereignis der Brettwahl (*Grund, gemessen*).
  - *Abwägung im Kampf:* (C) stärkt: ein Klick statt dreier, und nur am Knopf mit dem gemessenen Ereignis. Schwäche:
    Nach einem Fehlschlag fehlt „Start“ für die Sitzung (*Selbstprüfung (A897)*). Chance: Die Fensterspur zeigt jeden
    weiteren Klick. Bedrohung: Ein Patch ändert das Ereignis – dann findet RSR keinen Knopf. (0) kostet drei Klicks, (A)
    riskiert den Knopf daneben und damit den Lauf, (B) einen Absturz. Es überwiegt (C).
  - *Falsifikation (1) und (2):* (1) *Kein Defekt:* widerlegt durch seine Vorgabe. (2) *Option falsch:* Gälte schon
    das Schließen der Brettwahl als Fehlschlag, fehlte „Start“ für die Sitzung (Fall A897); behoben unter
    *Selbstprüfung*. Trägt in einer späteren Spielfassung kein Knopf mehr genau das hinterlegte Ereignis, findet RSR
    keinen, und „Team ready“ bleibt mit dem Grund stehen; ein anderer Knopf wird nie ausgelöst.
  - *Gegenthese (gleich bauen, Knopf über seinen Text suchen):* Der Text des Startknopfs steht in keinem gelesenen
    Blatt, und der Knopf daneben kann das Brett verlassen. Ein Fehlgriff kostet den Lauf; das Warten kostet einen
    Klick im Spiel bis zur nächsten Sitzung.
  - *Falsifikation:* (3) *Ausgeliefert, nichts ändert sich:* Er startet das Brett über eine Taste statt mit der Maus.
    Dann zeigt das Ereignis die Taste, nicht den Knopf; auch das wird mitgeschrieben.
  - *Falsifikation (A824): Der Start liegt gar nicht im Teamfenster.* LazyCrucible (lalalazy cdd5085, 14.11.2026,
    `ActuationGuard`) zählt die Eingaben auf, die es nie sendet, darunter „board select, challenge = [8]" im Fenster
    `XBMStageDetailList` und „commence" in `ContentsFinderConfirm`. Bestätigt (A846, *Grund, gemessen*): Gestartet wird
    in der Brettwahl. Die Spur schreibt deshalb die Klicks und Eingaben des Teamfensters, der Brettwahl (`XBMStageList`,
    `XBMStageDetailList`, `XBMStageMap`) und von `ContentsFinderConfirm`, dieses nur, solange eines der Crucible-Fenster
    seit dem letzten Gebietswechsel ein Ereignis hatte – sonst stünde jede Inhaltsbestätigung im Spiel in der Spur.
    Kosten: Dalamud ruft die Spur nur für diese fünf Fenster; Mausbewegungen bleiben draußen.
- *Umsetzen:* erst die Abgänge, dann die Zugänge, je ein `TogglePet`; danach wartet RSR, bis der Kader sich ändert,
  höchstens einen GCD. Nimmt das Spiel einen Zugang nicht, fällt er für diese Sitzung aus der Empfehlung, und es geht
  weiter; geht ein Abgang nicht, hört RSR auf. Jede Stufe steht in der Spur („crucible team: …"); bestätigen und
  schließen tut er das Fenster selbst.
- *Gegenthese (die Wahl übersieht Stärke):* Unter Level entscheidet der Rang, unter Score und Safe win entscheiden
  die Rollen und dann die LP auf dem Kampfrang, mit dem Preis nicht getroffener Schwächen (*Bauart – eine Gefährdungsprüfung, je Ziel eine
  Reihenfolge und ein Auffüllen*); im Kampf wählen B3 und K6 je Kampf nach Schaden. Nicht widerlegt bleibt, dass unter
  Level ein schwacher Begleiter einen starken verdrängt; darum prüft Level die Gefährdung und ändert nur auf Klick.
- *Gegenthese (Absturz durch Spielfunktionen):* `TogglePet` ist die Funktion des Fensters selbst, Daedalus ruft sie im
  Spielbetrieb; RSR ruft sie nur auf Knopfdruck und nur bei offenem Teamfenster.

### K8 – Gegenstände

Sicherheit zuerst (seine Regel), Schaden dorthin, wo er am meisten bringt (A551 bis A555). Einstellungen,
Regeln und ihre Reihenfolge, Ziel des Wurfs und Gegenthesen: „K8: Gegenstände des Bretts“. So geht ein Reißzahn der
passenden Schwäche auf ein Rudel, wie er es am 04.11.2026 um 19:04 selbst getan hat. Kauf, Beute, Schatz, Verkauf und
Einsatz über das ganze Brett: „Plätze über das Brett“.

#### K8: Gegenstände des Bretts

(A551 bis A555, gebaut). Zwei Einstellungen, beide ab Werk an:
„Use the board's items that keep you and your familiar alive (Crucible only)" und
„Use the board's damage items and buffs: each in the fight where it does the most, all of them in the final fight (Crucible only)".
- *Welche* (`XBMItem`, xivapi Schema a1e24a0c, 05.11.2026; Name in Spalte 2, englischer Wirktext in Spalte 3, daraus Art
  und Größe; die deutschen Namen aus demselben Blatt mit `language=de`, Zeilen in `action_names_de.json`):
  - Heilung: Bestien-Heiltrank I bis IV („Restores 10/23/36/50% of HP to self or familiar") und Bestien-Pulver I bis III
    („… to self and nearby allies").
  - Bestien-Lebensfeder I und II („Grants Reraise to self … 70/95% chance of automatic revival upon KO", keine Dauer genannt).
  - Sand der Zeit („Grants Sandstill to self … Returns you to the moment combat commences upon incapacitation", nur
    außerhalb des Kampfes).
  - Bestien-Heiltranksammlung („Auto-potion: Restores 40% of HP automatically when HP falls below 50%", 150 s).
  - Bestien-Gegengift und Bestien-Augentropfen (`XBMItem` 83, 85) heilen Gift und Blindheit und 25 % LP, die LP aber nur,
    wenn sie den Zustand beseitigen – also nur, solange er steht.
  - Schutz: Bestien-Verhärtungsmittel („Grants Tough Skin to self or familiar … Reduces damage taken by 20%", 60 s),
    Grimoire der Unantastbarkeit („five stacks of Blink … Nullifies most physical attacks", 120 s), Grimoire der
    Reflexion („Grants Reflect … Reflects most magic attacks back at the caster", 30 s).
  - Gegen ein Element: die Bestien-Feuer-, -Wasser-, -Erd-, -Blitz-, -Wind- und -Eisresistenzmittel I und II („Grants
    Through Fire to self and nearby allies … 50/70% chance to absorb fire damage as HP", 15 s).
  - Für den Begleiter: Bestien-Goldnadel („Instantly cures most instances of petrification for familiar, restoring 50% of
    maximum HP … Additionally grants Stoneskin", 50 % seiner LP, 60 s).
  - Mehr LP: Bestien-Ausdauermittel („Grants Liquid Constitution while also restoring 10% of HP to self or familiar …
    Increases maximum HP by 20% Effect ends upon combat completion").
  - Stärkung: Bestien-Stärkungs-, -Zauber-, -Aufbraus-, -Wendigkeitsmittel
    („Grants Liquid Strength/Magic/Intensity/ Evasion to self or familiar": physischer oder magischer Schaden +30 %,
    kritische Trefferquote +30 %, Ausweichen +25 %, 15 bis 30 s), Bestien-Verkürzungsmittel (Hasty Spirit, Wirk- und
    Abklingzeiten −15 %, 60 s), Bestien-Flinkheitsmittel (Spirit of the Breathtaker bis Kampfende), Bestien-Feder (100
    TP), Bestien-Blutsaugerserum (Life Siphon, 10 % des Schadens als LP, 60 s). Die Ungezähmten Bestien-Stärkungs-,
    -Zauber-, -Aufbraus-, -Wendigkeits- und -Ausdauermittel (`XBMItem` 105, 107, 109, 111, 113) geben mehr und legen dir
    einen Zustand auf (*Ungezähmte Mittel*). Die Reißzähne und Sternensturm sagen:
    „Damage is affected by magic damage increase effects of other beast gear, items, or abilities".
  - Zustände: Bestien-Heilmittelsammlung („Grants Auto-remedy to self … Automatically cures the next status ailment
    suffered", 240 s) und die Seren I und II (Bestien-Antigift-, -Antiparalyse-, -Antiblind-, -Antiversteinerung-,
    -Antischlaf-Serum: „Increases poison/paralysis/blind/petrification/sleep resistance by 100%", 180 s; II auch für
    Verbündete in der Nähe, 300 s).
  - Schaden: die sechs Reißzähne (Feuer 2.500, die übrigen 2.000 Potenz auf das Ziel und alle Gegner in 12 Yalm; dazu je
    Element Deep Freeze, Paralysis, Heavy, ein entfernter Stärkungszustand oder 15 Yalm Rückstoß), der
    Blutsauger-Reißzahn (Stich, 1.500 bis 3.300 nach deinen maximalen LP, teils als LP aufgenommen) und Sternensturm
    (Feuer 3.000 in 18 Yalm). Art, Potenz, Radius und Rückstoß liest RSR aus dem Text, das Element ordnet es über die
    englischen Namen von `XBMElement` der Schwäche zu (wie K1).
- *Der Endkampf:* Unterzeile 0 jedes Bretts in `XBMContentBattle` (`Unknown0`) ist der Kampf gegen den Endgegner: Zeilen
  6, 13, 21, 31, 45 mit Seelenlose, Losfrox Tintenklecks, Guttler, Borgny Giftschleuder, Lauda Spruchspalterin (xivapi,
  05.11.2026); die übrigen Unterzeilen sind die Kämpfe davor. Brett-Gegenstände gehen nach dem Lauf verloren, höchstens
  zehn passen ins Inventar (consolegameswiki, „Crucible of the Unbroken", Abschnitt „Ephemeral Items", 05.11.2026). Im
  Endkampf zählt der Vorrat deshalb nur noch für die Gegenstandsboni: Sparsamkeit (kein Gegenstand benutzt, 750) und
  Sammelleidenschaft (zehn gehalten am Ende, 1.000, nicht Brett 1; K15, „Was am Ende zählt“). Ohne Bonus auf dem Spiel
  ist ein Gegenstand nach dem Endkampf wertlos.
- *Die Zustände eines Kampfes:* `XBMBattleDetail` führt je Gegner zwei Aktionen (`Unknown2`, `Unknown3` →
  `XBMBattleDetailAction`: Aktion, Status, Zielart, Wirkart als `Unknown0` bis `Unknown3`; Spaltenfolge EXDSchema latest,
  05.11.2026). Über alle Bretter verursachen sie unter anderem Paralysis, Poison, Doom, Petrification, Blind, Confused,
  Heavy, Hysteria, Nightmare, Stone Curse, Devoured und Down for the Count. Als gefährlich zählt ein schädlicher Status
  (`StatusCategory` 2), der dir die Kontrolle nimmt (`LockActions` oder `LockControl`: Petrification, Hysteria, Nightmare,
  Confused, Devoured, Down for the Count, Stone Curse) oder dessen englischer Wirktext den Tod nennt (Doom, Stone Curse).
  Ob die Bestien-Heilmittelsammlung einen davon heilt, sagt keine Quelle („status ailment", unbelegt).
- *Wann, einer zur Zeit, in dieser Reihenfolge* (erste Einstellung, außer 12 und 13). Solange ein Gegenstandsbonus auf
  dem Spiel steht und du den Weg bis einschließlich Endkampf trägst, gilt jede Regel nur, wo sie unmittelbare Gefahr
  abwendet (K15, „Kein Gegenstand“): Heilung unter der Trankschwelle, Mittel gegen Gift, Schutz und
  Elementschutz gegen einen angekündigten Treffer, der dich unter die Trankschwelle brächte, Heilung und Schutz des
  Begleiters, der vor dem nächsten Webfenster fiele, und der Wurf, der ihn dann rettet (13, *Der Begleiter vor dem
  Wert*, *Unter einem Gegenstandsbonus*). Schaden, Stärkung und Heilung, die keiner mehr braucht, gehen dann
  nicht, auch im Endkampf nicht; die Versicherungen ohne Gefahr (Sand der Zeit, Bestien-Lebensfeder,
  Bestien-Heiltranksammlung gegen einen Endgegner) nur nach K15. Grund: Ein Gegenstand, der keine Gefahr abwendet,
  bringt weniger als der Bonus; seine Vorgabe vom 14.11.2026 verlangt, immer sicher zu sein und die höchstmögliche
  Bonuszahl zu bekommen (A806).
  1. Im Kampf unter „Use HP potions below this HP": der Heilgegenstand, der dich mit dem kleinsten Wert wieder über die
     Trankschwelle hebt, sonst der größte; bei gleicher Heilung der Heiltrank vor dem Pulver. Dazu, auch über der
     Trankschwelle, die
     Heilung, die keiner mehr braucht (A664, „Über das Brett"); vor beidem gegen einen Boss das Bestien-Ausdauermittel,
     solange es nicht steht (Synergie, ebenda) – nur vor Heilung für dich, unter der Trankschwelle nur, wenn seine eigene Heilung dich über sie hebt (A1848: Je
     Webfenster geht ein Gegenstand, und wer vor dem nächsten fiele, braucht den größten Heiltrank, nicht 10 %; das Ausdauermittel folgt danach), und nicht mehr,
     wenn der Endkampf vor dem nächsten GCD endet (A717): Es zahlt sich über den Rest des Kampfs aus, und am Ende hebt es das Maximum, zu dem die
     Heilung gerade auffüllen soll. Grund (Fall A717): An der Stelle der Heilung für den Begleiter
     („Unversehrte Bestien", K15) ging es auf ihn – sein Maximum stieg, er war nicht voll, der Gegenstandsbonus trotzdem
     weg. Normale Heiltränke sperrt das Brett. Die LP liest RSR wie beim Heiltrank: jetzt und, da im Brett kein Heiler
     lebt, ob du vor dem nächsten Webfenster stürbest (Konzept 03,
     „Die Schwelle nach der Vorhersage, wo kein Heiler lebt", A641); dann geht das Mittel, das am meisten heilt. *Das Bestien-Ausdauermittel heilt mit* (A973): Sein
     Wirktext stellt einen Anteil der LP wieder her
     („Grants Liquid Constitution while also restoring 10% of HP to self or familiar"; das Ungezähmte
     Bestien-Ausdauermittel heilt ebenso, „… and restoring 10% of HP", legt dir aber Pollen auf und geht deshalb nie,
     *Ungezähmte Mittel*). Unter der Trankschwelle zählt es deshalb als Heilgegenstand mit diesem Anteil, auch gegen Gegner ohne
     Boss-Symbol. Hebt auch ein Gegenstand, der nur heilt, über die Trankschwelle, geht dieser vor, auch wenn er mehr heilt; das
     Ausdauermittel kommt erst, wo keiner das schafft, und unter mehreren, die es nicht schaffen, bei gleicher Heilung
     nach dem reinen. So bleibt es für den Boss (11), wo es zusätzlich das Maximum hebt (A980: Nähme K8 das kleinste
     Mittel, das hebt, käme das Ausdauermittel vor jedem größeren Heiltrank; der Preis der Regel ist ein Heiltrank, der
     mehr heilt als nötig). Nicht in den Wegen, die auf volle LP füllen (das letzte Auffüllen im Endkampf, A695; der
     Begleiter für „Unversehrte Bestien"; die Heilung, die keiner mehr braucht, A664): Es hebt das Maximum, das die
     Heilung füllen soll (A717). Laden und Weg zählen seinen Anteil wie den eines Heilgegenstands, weil Regel 1 ihn
     nimmt. *Im Kampf (21.11.2026, Brett 3):* Nach Kampf 15 stand er bei 34 %; der Laden auf Zug 3 nannte
     „no way is safe", ein Kampf kostete ihn im Mittel 51 %, und er empfahl für 1190 von 1500 Marken die
     Genji-Handschuhe (Schaden +12 %, Lähmungsresistenz +100 %, 10 % Chance auf TP nach einer Kombo; `XBMItem` 19).
     Heilung bot der Laden nur als Bestien-Ausdauermittel (105) und Bestien-Blutsaugerserum (840); RSR zählte keines als
     Heilung, weil das Ausdauermittel als „mehr maximale LP" mit dem Wert null geführt war und K8 es nur gegen einen
     Boss nahm. Im Elitekampf 16 fiel er von 34 % ohne Heilung auf null. Mit der Regel zählt jedes Ausdauermittel als
     Heilung von 10 % für 105 Marken, und der Laden wiegt es so gegen die Handschuhe. *Gegenthese 1 (Reserve für den
     Boss):* Ein Ausdauermittel unter der Trankschwelle fehlt dem Endkampf. Widerlegt, soweit es reicht: Unter der
     Trankschwelle entscheidet das Überleben dieses Kampfs, und hebt ein reiner Heiltrank über die Trankschwelle, geht
     er vor. *Gegenthese 2
     (es hätte ihn nicht gerettet):* 10 % sind 515 von 5.146 LP, bei 55 LP je Sekunde rund 9 s. Für Kampf 16 allein
     stimmt das; der Laden hätte aber mehrere gekauft (sechs freie Gegenstandsplätze), und jeder zählt im nächsten Kampf
     wieder. *Gegenthese 3 (ausgeliefert, und nichts ändert sich):* Es wirkt nur, wenn er Ausdauermittel hält. Laden und
     Schatz zählen sie (eine Skala, K13); die Beute nimmt sie, solange Plätze frei sind. *Preis:* Das Blutsaugerserum
     (10 % des eigenen Schadens als LP, 60 s) bleibt ohne Heilwert: Wie viel es heilt, hängt an deinem Schaden in den
     60 s, und K8 setzt es nicht gezielt gegen eine Gefahr ein (unbelegt, welcher Anteil dabei herauskäme).
  2. Im Kampf gegen Gift oder Blindheit auf dir das passende Mittel (A1234): Gift kostet LP, sein Mittel geht sofort. Blind
     senkt nur deine Trefferquote; die Augentropfen gehen sofort, solange kein Gegenstandsbonus auf dem Spiel steht, sonst
     wie Schaden und Stärkung. Unter der Trankschwelle heilt ein Mittel, dessen Zustand auf dir steht, seine 25 % und
     geht vor dem Heilgegenstand, wenn es über die Schwelle hebt oder keiner da ist: Es taugt nur jetzt, der
     Heilgegenstand auch später.
  3. Steht kein Reraise, die stärkere Bestien-Lebensfeder, im Kampf und außerhalb. Ihr Wirktext nennt keine Dauer, also
     gilt sie bis zu einem Fall. Geht Reraise, ohne dass du fielst, schreibt die Spur das, und von da an kommt eine
     Lebensfeder nur noch gegen einen Boss. Als gegangen zählt nur, was RSR im selben Lauf lückenlos gesehen hat (A714):
     RSR folgt dem Status in jedem Bild, an oder aus – „Turn off when you die" schaltet RSR mit dem Fall ab, und der
     Fall darf dabei nicht ungesehen bleiben –, und urteilt nicht über eine Unterbrechung hinweg: nicht beim Verlassen
     des Bretts (dort nimmt das Spiel jeden Status), nicht in einem neuen Lauf, nicht nach einer Pause der Beobachtung
     von mehr als einem GCD (Ladebild), nicht nach dem Endkampf. Grund (Fall A714): Am 11.11.2026 schrieb RSR
     „Reraise went without a fall", als er nach Lauf 1 das Brett neu betrat, und hielt danach jede Lebensfeder bis zu
     einem Boss – auf Brett 2 vom Aufheben bis zum Endkampf, durch beide Elitekämpfe.
  4. Außerhalb des Kampfes, solange kein Sandstill steht, der Sand der Zeit.
  5. Gegen einen Gegner mit Boss-Symbol, solange kein Auto-potion steht, die Bestien-Heiltranksammlung.
  6. Schutz für dich gegen einen angekündigten Treffer auf dich: ein bekannter Tankbuster (Liste, gelernte Tabelle,
     Markierung, BossModReborn mit dir in der Maske; `DataCenter.IsTankbusterAimedAt`) oder ein gemessener gezielter
     Treffer, der eine Abwehr verlangt (A540). Im Endkampf und in jedem nach Plan geschützten Kampf (K15, „Haushalt bis
     zum Endkampf", Regel 1; A829) auch, sobald ein Gegner dich angreift. Gegen einen
     physischen Treffer (`AttackType` 1 bis 4) das Grimoire der Unantastbarkeit, gegen einen magischen (5) das der
     Reflexion, wenn ihre gemessene Rate mindestens die Minderung des besten gehaltenen Verhärtungsmittels erreicht
     oder keines gehalten ist, sonst das Verhärtungsmittel (*Reflexion nach gemessener Rate*), gegen eine andere Art
     das Bestien-Verhärtungsmittel. Greift ein Gegner dich an, ohne dass eine Art
     angekündigt ist, gilt der Angriff im Endkampf als physisch (Auto-Angriffe sind physisch; Fall A908: das Grimoire
     lag in vier von acht Läufen bis zum Ende), also das Grimoire der Unantastbarkeit; in einem geplanten Kampf davor das
     Bestien-Verhärtungsmittel, und das Grimoire wartet dort auf den angekündigten Treffer, weil sonst Auto-Angriffe
     seine fünf Ladungen nehmen (K15, „Kein Gegenstand“). Fehlt das passende Mittel, das Bestien-Verhärtungsmittel.
     Nicht, solange Tough Skin oder Blink auf dir steht, oder Reflect unter der Bedingung, unter der Regel 6 das
     Grimoire der Reflexion nähme.
  7. Für deinen Begleiter zuerst Heilung (A577; seine Meldung vom 05.11.2026: im Kampf kein Gegenstand, der die
     Begleiter heilt – die Einstellung verspricht „keep you and your familiar alive"): Hält er nicht mehr LP als er bis
     zum nächsten Webfenster verlieren kann – das Maß von K9, *Messung*, über einen GCD Vorlauf: der größte Treffer,
     den er in diesem Kampf nahm, und, solange die Gegner ihn angreifen, sein gemessener Verlust je Sekunde beim Halten
     (A642) und die Summe der Angreifer (A1218), das Größte, und wo kein anderes Horn bereit ist, auch die
     Ticks des Schadens über Zeit, die ihn fällten, bevor er abtreten kann (A1263; mit bereitem Horn tritt er
     stattdessen ab: Konzept 01, B7) –,
     vor seinem ersten Treffer im Kampf der größte Einzeltreffer eines Begleiters auf
     diesem Brett (A658), vor jeder Messung unter „Use HP potions below this HP" als Anteil seiner LP, gelesen wie die
     Einstellung sie liest (vorhergesagte Gesundheit, Konzept 03, A641; A1219), der
     Bestien-Heiltrank („to self or familiar"), der ihn mit dem kleinsten Wert über diese Marke hebt, sonst der größte.
     Das Bestien-Pulver nicht: Es heilt dich und die Verbündeten in deiner Nähe, und der Begleiter steht am Gegner. Nie
     der letzte Heilgegenstand: Er bleibt dir, denn deine LP sind der Lauf, seine ein Horn. Danach derselbe Schutz wie
     in 6 gegen einen angekündigten Treffer auf ihn, wenn er nicht mehr LP hält als er bis zum nächsten Webfenster
     verlieren kann; im Endkampf gegen jeden angekündigten Treffer auf ihn. *Warum der Verlust je Sekunde* (A642):
     Halten ihn vier Gegner mit je 100 alle 3 s, verliert er rund 133 LP je Sekunde, über einen GCD von 2,5 s rund 333;
     sein größter Treffer bleibt 100, und bei 300 LP fiele er im nächsten GCD, ohne dass der größte Treffer es anzeigt.
     *Warum die Summe der Angreifer* (A1218): Bei 400 LP läge er über Rate und größtem Treffer; schlagen alle vier im
     selben Vorlauf zu, fiele er doch, denn jeder trifft darin einmal (Abstand 3 s gegen 2,5 s), zusammen 400. Die
     Summe der Angreifer nennt diese 400, bevor sie zusammenfallen; die Messung dazu steht in K9, *Messung*. Reicht
     sie an seine höchsten LP, deckt kein Trank den Fall: Dann gilt für den Trank das Größere aus Rate und größtem
     Treffer, und gegen den Fall wirkt Provozieren (K9, Regel 2), das dieselbe Summe liest. Preis: Wo sich die Treffer
     verteilen, kommt der Trank früher als nötig: Am 13.12. und 14.12.2026 hob die Summe die Marke in 392 und 64
     Augenblicken, im Mittel um 237 und 179 LP, und in 189 und 29 davon hätte die alte gereicht. *Optionen:* (0) Null:
     Rate und größter Treffer – der Begleiter fällt, wenn mehrere zusammenfallen, und mit ihm ein Horn. (A) die
     größten Einzeltreffer der Angreifer, deren Schlagabstand länger ist als der Vorlauf – setzt einen Abstand voraus,
     den kein Blatt nennt, und lässt den aus, der darin zweimal trifft. (B) je Angreifer das Meiste, das er oder seine
     Art in einem Vorlauf nahm, summiert (gewählt) – gemessen, ohne angenommenen Abstand, deckt beide Fälle von (A).
     (C) das Meiste, das der Begleiter selbst in einem Vorlauf verlor – kennt den Fall erst, nachdem er einmal eintrat,
     und nicht den Angreifer, der neu dazukommt. Bilanz: (B) überwiegt; sein Preis ist der frühere Trank, den Fall des
     Begleiters wiegt er auf (Sicherheit vor Schaden, die Summe ist das Maß der Wahrscheinlichkeit). *Falsifikation:*
     Kein Defekt? Widerlegt: Rate und größter Treffer lagen am 13.12. in 241 von 466 Augenblicken unter dem
     tatsächlichen Verlust. Option falsch, weil die Summe den Trank vergeudet? Er heilt früh dieselbe Menge, nur
     früher, und der Preis ist gemessen (oben). Ausgeliefert, und nichts ändert sich? Unter Deckung greifen die Gegner
     dich an, nicht den Begleiter, der die Treffer nimmt; deshalb zählen für den Trank auch die Angreifer, die dich
     angreifen, solange er dich deckt. Tragende Annahme bleibt, dass ein Angreifer in einem Vorlauf nicht mehr nimmt,
     als er oder seine Art je nahm; der Lauf, der sie prüft: Vorhersage `crucible-familiar-burst-line` (A1218). *Vor
     dem ersten Treffer im Kampf* (A658): die Marke ist der größte Einzeltreffer, den ein Begleiter
     auf diesem Brett nahm, solange er in diesem Kampf noch keinen nahm; erst ohne jede Messung auf dem Brett
     „Use HP potions below this HP" als Anteil seiner LP. Grund: Ein Begleiter, der mit wenig LP auf ein Horn kommt,
     fällt sonst am ersten Treffer, wenn seine LP über deiner Trankschwelle, aber unter dem Treffer liegen, den die
     Gegner dieses Bretts austeilen; nach dem ersten Treffer im Kampf gilt das Maß dieses Kampfs (größter Treffer in
     diesem Kampf, beim Halten der Verlust je Sekunde). *Früher heilen?* (seine Frage vom 07.11.2026 zu Ziz 264/487 und
     Golem 439/550 auf den Hörnern: „warum werden die nicht vorab geheilt im kampf?"; A658): Nein, außer vor dem ersten
     Treffer (*Vor dem ersten Treffer im Kampf*). Seine LP tragen sich über das Brett, und ein Trank heilt früh dieselbe
     Menge wie spät – früh kostet er nur den Trank früher, und dreierlei spricht für spät: Eine Campsite heilt ihn
     umsonst (in seinem Lauf ruhte Golem auf Zug 7), ein Begleiter, den kein späterer Kampf braucht, braucht die LP
     nicht (Ziz und Golem standen nicht im Endkampfplan), und spät überheilt der Trank nicht. Früh spricht nur dafür,
     dass er den Treffer nicht übersteht, bevor der Trank kommt – das deckt die Marke. In seinem Kampf 4 bekam Golem bei
     118 LP den Bestien-Heiltrank III (Spur 15:58:53); Ziz blieb darüber. *Verworfen:* (a) früh heilen unter einem
     festen Anteil (Daedalus: unter 35 % „worn") – eine Zahl ohne Herleitung, und vor einer Campsite verschenkt sie
     Tränke, die dir im Endkampf fehlen; (b) einen Heiler des Endkampfplans, dem die LP dafür fehlen, nach der letzten
     Campsite früh heilen – K11 hält ihn dann ohnehin von den Hörnern, und kommt er doch, heilt ihn die Marke in
     derselben Menge; (c) gesunde vor angeschlagenen auf die Hörner (A637, Variante b: kostet Schaden ohne Risiko,
     solange er den Einsatz übersteht); (d) außerhalb des Kampfs heilen – ob ein Trank einen nicht gerufenen Begleiter
     erreicht, ist unbelegt, und nötig ist es nach (b) nicht. *Gegenthese 1 (Vorrat):* Jeder Trank für ihn fehlt dir
     später. Widerlegt bis auf den Rest: Der letzte bleibt dir, und Schritt 1 kommt vor diesem; es bleibt, dass ein
     früher Trank für ihn einem späteren Kampf fehlt, in dem du ihn selbst bräuchtest – Preis: ein Trank je Fall,
     Wahrscheinlichkeit nach der Zahl der Kämpfe bis zum nächsten Laden. *Gegenthese 2 (Dauerfeuer):* Trifft ein Gegner
     ihn ohne Pause, ginge Trank um Trank in ihn. Teilweise widerlegt: Ein Trank hebt ihn über seinen größten Treffer,
     der nächste kommt erst, wenn er wieder darunter fällt; der letzte bleibt dir; Provozieren (K9) nimmt ihm die
     Treffer am selben Maß. *Gegenthese 3 (er fällt trotzdem):* Ein Treffer größer als jeder bisherige fällt ihn auch
     nach dem Trank. Nicht widerlegt; das Maß lernt mit jedem Treffer dazu, und der Schutz danach greift bei
     angekündigten Treffern.
  8. Gegen die Zustände des Kampfes, sobald er erkannt ist: das Serum, dessen Text den Status nennt, gegen jeden
     Zustand, den das Blatt einem seiner Gegner gibt und der sperrt, tötet, nur manchmal sperrt oder Schaden über Zeit
     macht (`HarmsOf`; je Status einmal im Kampf; A1011). Der Laden kauft nach einer engeren Liste (K10, *Laden*,
     Schritt 4); was er kauft oder was die Beute bringt, setzt diese Regel ein. Ein Serum, das mit deiner Ausrüstung als
     Heilung zählt (Rote Schleife), geht nur gegen einen gefährlichen Status, weil der Wegtest es als Heilung rechnet
     (A1012). Gegen einen gefährlichen Status ohne passendes Serum die Bestien-Heilmittelsammlung, solange kein
     Auto-remedy steht.
     *Optionen (P2):* (0) Der Einsatz kennt nur Zustände, die sperren oder töten – der Fall vom 05.12.2026: Das
     Antiparalyse-Serum lag gegen Guttler ungenutzt (K8, „Zwei Läufe auf Brett 3“, *Seren*). (A) Gebaut: Der Einsatz
     nimmt jedes gehaltene Serum gegen einen Zustand des Kampfes. Er kostet nichts, was der Laden noch werten würde: Ein
     Serum gegen Paralyse bringt auf der Skala nichts, eines gegen Gift seinen Anteil in genau diesem Kampf.
     *Falsifikation:* (1) *Kein Defekt:* widerlegt durch den Fall. (2) *Option falsch – das Serum fehlt einem späteren
     Kampf:* Es wirkt 180 oder 300 s, und die Marken eines verkauften Serums (110 im Laden) wiegen weniger als der
     Schutz jetzt. Zwei Kämpfe mit demselben Zustand gibt es auf Brett 1 (Gift: Kampf 4 und der Endkampf), auf Brett 4
     und auf Brett 5; dort deckt es den früheren, und beide zählen gleich viel. (3) *Ausgeliefert, und nichts ändert sich?* Ohne Serum im Fach oder ohne
     erkannten Kampf.
  9. Gegen einen Treffer mit Element: Ist ein Treffer auf dich angekündigt (wie 6) oder erreicht dich ein Flächentreffer
     (`DataCenter.AreaHitReachesPlayer`), und trägt ein laufender Cast dabei ein Element (`CrucibleBoard.ElementsOf`,
     wie K1), das Resistenzmittel dieses Elements mit der höheren Chance, solange sein Status nicht steht. Es wirkt
     15 s, der Cast landet innerhalb seiner Wirkzeit.
  10. Ist dein Begleiter versteinert (ein Status mit „Petrification" im englischen Namen), die Bestien-Goldnadel auf ihn.
  11. Gegen einen Gegner mit Boss-Symbol, solange kein Liquid Constitution steht, das Bestien-Ausdauermittel auf dich.
  12. Stärkung (zweite Einstellung), nur im Endkampf – außer dem Bestien-Flinkheitsmittel, das auch davor unmittelbar vor
      dem Grimoire der Unantastbarkeit oder der Bestien-Heiltranksammlung geht („Über das Brett“, *Wechselwirkungen*,
      (4)) –: jedes Mittel der Art Stärkung (*Welche*: Bestien-Stärkungs-,
      -Zauber-, -Aufbraus-, -Wendigkeits-, -Verkürzungs- und -Flinkheitsmittel, Bestien-Feder, Bestien-Blutsaugerserum,
      dazu die Ungezähmten Bestien-Stärkungs-, -Zauber-, -Aufbraus- und -Wendigkeitsmittel, soweit *Ungezähmte Mittel*
      sie zulässt), solange sein Status nicht steht, auf dich. Schutz-, Heil- und Resistenzmittel geben dir ebenfalls
      einen Status, folgen aber ihren eigenen Regeln (1, 5, 6, 8, 9). Wann im Endkampf es geht, hängt an seiner
      Wirkung (*Stärkung nur, wo sie wirkt*). Eines, das den magischen Schaden steigert
      („Increases magic damage dealt", Bestien-Zaubermittel, 15 s), geht, solange du einen Schadensgegenstand hältst,
      erst unmittelbar vor ihm: wenn einer jetzt ginge (13), kommt zuerst das Mittel, im nächsten Zug der Gegenstand
      („Synergien", A665). Außerhalb des Endkampfs bleiben sie liegen: Ihr Wert für einen späteren Kampf ist nicht
      bekannt, im Endkampf ist er null.
  13. Schaden (zweite Einstellung) auf dein Gegnerziel, sobald kein weiterer Gegner mehr in seine Reichweite kommen kann
     („Zeitpunkt im Kampf", A665): im Endkampf jeder Schadensgegenstand, der wertvollste zuerst, spätestens wenn der
     Kampf enden könnte, bevor alle gehaltenen Gegenstände genommen sind; sonst der, der hier mindestens so viel bringt
     wie im besten anstehenden Kampf, sobald er mehr Gegner trifft als dein Ziel; einer mit Rückstoß nur, wenn er jeden
     trifft, der kämpft, im Endkampf auch dann spätestens vor dessen Ende („Über das Brett", A664). Wert ist Potenz mal
     der Summe über die getroffenen Gegner aus eins plus dem gemessenen Schwächezuschlag, wo das Element ihre Schwäche
     ist (K1), und der Zusatzpotenz eines Status, den das Ziel trägt (Reißzahn des Feuers unter Deep Freeze), je Gegner
     höchstens seine LP (A672: seine LP durch den gemessenen Schaden je Potenz der Gegenstände); bei Gleichstand der ohne
     Rückstoß. *Überschuss (A672):* Der Treffer eines Gegenstands kommt von dir unter der Aktion seines englischen Namens
     (Reißzahn des Windes, Aktion 47011; Reißzahn des Wassers 47008); RSR misst daran den Schaden je Potenz, wie K1 den der
     Aktionen, ohne Schwächezuschlag, je Gebiet. Am 07.11.2026 auf Brett 1: 1.140 bis 1.192 Schaden je 2.000 Potenz auf
     die Terrormilbe (0,57 bis 0,6), 1.304 bis 1.600 auf die Schattenmilbe mit 522 LP – zwei Drittel des Treffers dort
     verfielen. Im besten anstehenden Kampf zählt jede Art höchstens die größten LP, die RSR an ihr gesehen hat; ohne
     Messung zählt der Treffer voll wie zuvor. Grund: Drei Milben zählten wie drei volle Treffer – zwei Drittel des
     Treffers waren kein Schaden. *Wert in verhinderter Last (A676):* Wo RSR die Last der Kämpfe kennt, wiegt es einen
     Schadensgegenstand nicht nach Potenz, sondern nach der Last, die er dir erspart: die Last, die der Kampf noch bringt,
     mal dem Anteil der Gegner-LP, den er nimmt. Jetzt ist das die gelernte Last dieses Kampfes (K10, „Last je Kampf")
     abzüglich dessen, was er dich schon kostete, und der Anteil seines Schadens (Potenz mal gemessenem Schaden je Potenz,
     je Gegner höchstens seine LP) an den LP der Gegner im Kampf samt der Arten, die noch kommen (die größten LP, die RSR an
     ihnen sah); in einem anstehenden Kampf seine gelernte Last mal dem Anteil an den LP seiner Arten. Der Gegenstand geht
     jetzt, wenn er hier mindestens so viel Last erspart wie im besten anstehenden Kampf; unter mehreren, die gehen, der
     mit der größten. Fehlt eine Last, der Schaden je Potenz oder die LP einer Art, gilt der Wert in Potenz dieser
     Regel; ebenso, wenn
     der Kampf dich schon mehr kostete als je zuvor – was er noch bringt, ist dann unbekannt.
     *Grund:* Sicherheit vor Schaden: Potenz auf einen harmlosen Gegner erspart keine LP, und deine LP tragen von Kampf zu
     Kampf bis zur Rast. Die Annahme dahinter: Ein Kampf kostet dich im Verhältnis zu den Gegner-LP, die du noch abtragen
     musst – nimmt der Gegenstand ein Drittel davon, endet der Kampf um ein Drittel früher. *Im Kampf (Rechenbeispiel; welche
     Last zum Milbenkampf gehört, ist nicht gemessen):* Kostet der Milbenkampf 18 % und nimmt ein
     Reißzahn dort drei Schattenmilben (je 522 LP) und einen Teil der Terrormilbe – angenommen zwei Fünftel der Gegner-LP –,
     erspart er 7,2 % deiner LP. Im Endkampf von Brett 1 (35 %; Seelenlose 19.600 LP, drei Sukkubi je 1.700 bis 2.000,
     zusammen rund 25.150) trifft er ohne Schwächezuschlag mit rund 1.200 (2.000 Potenz mal 0,57 bis 0,6): allein auf
     die Seelenlose rund ein Zwanzigstel der Gegner-LP, 1,7 %; auf sie und die drei Sukkubi bis rund ein Fünftel, 6,7 %.
     Er geht im Milbenkampf, im zweiten Fall knapp; nach Potenz wartete er auf den Endkampf. *Gegenthesen:* (1) Die gelernte Last ist die schwerste, nicht die übliche; ein
     anstehender Kampf wirkt so schwerer als jetzt. Gleich für alle Kämpfe; im eigenen Kampf zieht RSR das schon Erlittene
     ab. Preis: Ein Gegenstand wartet eher, als dass er zu früh geht – im Endkampf geht er ohnehin. (2) Die Last folgt nicht
     den Gegner-LP (ein harmloser Boss mit vielen LP, gefährliche kleine Zusatzgegner). Dann zählt ein Treffer auf die
     kleinen zu wenig; die Zielwahl (K3) bringt sie ohnehin zuerst. (3) Ausgeliefert, und nichts ändert sich: Ohne gelernte
     Last eines Kampfes (vor seinem ersten Ende mit RSR) bleibt die Potenz.

- *Stärkung nur, wo sie wirkt (zu 12; Z63; A1232):* Ein Mittel mit begrenzter Dauer geht im Endkampf erst, wenn seine
  Wirkung etwas trifft:
  - *Es hebt, was du austeilst* (Schaden, kritische Treffer, Wirk- und Abklingzeiten, Lebensentzug, die Zauberbücher):
    wenn du zuschlagen kannst (`CanStrikeNow`, Konzept 03, „Zuschlagen können“) – ein Gegner steht in der Reichweite
    deines Jobs, BossMod bewegt dich nicht und verbietet deinen Platz nicht, und kein Treffer, dem du ausweichst, landet
    binnen eines GCD auf dir.
  - *Es senkt, was du einsteckst* (Ausweichen: Bestien-Wendigkeitsmittel, auch das Ungezähmte): wenn du Schaden
    einstecken musst – ein Gegner greift dich an, oder ein Treffer auf dich ist angekündigt (wie Regel 6).
  - *Ohne Bedingung:* Mittel, deren Wirktext keine Dauer nennt. Die Bestien-Feder gibt 100 TP sofort, das
    Bestien-Flinkheitsmittel gilt bis Kampfende und macht den Weg zum Gegner kürzer; Warten bringt bei beiden nichts.
  - *Unmittelbar vor einem Schadensgegenstand:* Das Bestien-Zaubermittel folgt weiter allein dem Wurf, solange du einen
    hältst: Er geht auf Entfernung und braucht den Platz am Gegner nicht.
  - *Spur:* „waits: no enemy within reach, or you must leave your spot" oder „waits: no enemy attacks you", je Mittel
    einmal im Kampf; beim Einsatz nennt der Grund „an enemy within reach" oder „an enemy attacks you".
  - *Grund:* Ein Mittel von 15 s verliert mit jedem GCD, den du vor einer Fläche wegläufst, ein Sechstel seiner Wirkung;
    danach kommt es kein zweites Mal. Warten kostet nichts, solange der Kampf länger dauert als das Mittel.
  - *Gemessen (18 Mitschnitte, 22.12.2026):* Bestien-Stärkungs-, -Zauber- und -Verkürzungsmittel standen zehnmal; der
    erste Schlag kam jedes Mal binnen 3 s, und je Sekunde landeten 0,83 bis 1,00 Treffer, einmal nur 0,40. Schutz
    (Verhärtungsmittel, Unantastbarkeit) stand nie, ohne dass du Schaden nahmst; Reflexion einmal in vier Einsätzen. Den
    Fall seiner Beobachtung zeigen diese Mitschnitte nicht; die alte Regel las weder Abstand noch Mechanik, er war also
    möglich.
  - *Optionen:* (0) Nullvariante: sofort zu Beginn des Endkampfs – das Mittel läuft auch, während du zum Gegner läufst
    oder einer Fläche ausweichst. (A) Nur Reichweite – ein Mittel geht, während unter dir schon die Fläche liegt, vor der
    du gleich wegläufst. (B) Gebaut: Reichweite und kein Verlassen des Platzes binnen eines GCD; Ausweichen nach
    Gefahr. (C) Vorhersage, wie viel Schaden in der ganzen Laufzeit fällt – BossModReborns Module der Bretter
    (078172423, 12.12.2026) kennen die verbotenen Plätze des Augenblicks, aber keinen Ablauf des Kampfs: Sie laufen in
    einer einzigen Phase ohne Zeitleiste, sagen also keine Pause voraus. Eine solche Vorhersage hat damit keine Quelle.
    *Abwägung im Kampf:* (B) stärkt: Die Laufzeit beginnt am Gegner. Schwäche: Eine Mechanik, die später in die Laufzeit
    fällt, sieht sie nicht. Chance: Nach einer Ausweichbewegung beginnt das Mittel mit dem ersten Schlag. Bedrohung: Ein
    Endkampf, in dem du nie an den Gegner kommst, lässt es liegen – dann hätte es auch nichts bewirkt. Es überwiegt (B).
  - *Falsifikation:* (1) *Kein Defekt:* Die Mitschnitte zeigen keinen verlorenen Einsatz; seine Beobachtung und der Code,
    der weder Abstand noch Mechanik las, widerlegen das. (2) *Option falsch, weil das Warten den Einsatz kostet:* Endet
    der Kampf vor der ersten Gelegenheit, bleibt das Mittel liegen; ohne Schlag am Gegner war es wertlos. (3)
    *Ausgeliefert, und nichts ändert sich?* Wenn du bei jedem Einsatz ohnehin am Gegner stehst, wie in den zehn gemessenen
    Fällen.
  - *Schutz (6) und mehr LP (11) bleiben.* Regel 6 verlangt schon einen angekündigten Treffer oder einen Gegner, der dich
    angreift. Eine Grenze nach dem Abstand kommt nicht dazu: Mehrere Gegner der Bretter treffen aus 8 bis 26 Yalm
    (Knochen-Bischof, Sahagin-Ebenbild), und der Schutz fehlte gegen sie. Das Bestien-Ausdauermittel gilt bis Kampfende,
    früh ist dort besser als spät. Die Bestien-Heiltranksammlung (150 s) wirkt erst unter der Hälfte deiner LP und ist
    gegen einen Boss eine Versicherung gegen den Treffer, den RSR nicht kommen sieht; sie wartet deshalb nicht.

- *Wie:* `InstanceContentCrucibleOfTheUnbroken.UseItem` (FFXIVClientStructs, in Dalamuds Fassung vorhanden) wirkt auf
  das Soft- oder Hard-Ziel. RSR setzt das Soft-Ziel kurz auf dich, deinen Begleiter oder dein Gegnerziel und stellt es
  zurück, wie BeastHelper (be40a1e, Werkzeugquelle, nur gelesen). Die Status liest RSR nach ihrem englischen Namen. Die
  Reichweite eines Wurfs nennt kein Blatt; das Gegnerziel ist das, das RSR ohnehin angreift.
- *Nachweis zur Laufzeit:* Nach dem Einsatz wartet RSR, bis der Platz einen anderen Gegenstand zeigt, höchstens einen GCD.
  Bleibt er gleich, schreibt die Spur „not taken" und versucht diesen Platz in diesem Kampf nicht mehr. Ob ein Gegenstand
  gerade gesperrt ist, prüft das Spiel über eine Funktion, die FFXIVClientStructs nicht führt; RSR prüft stattdessen die
  Animationssperre und den Verbrauch. Zu Beginn und am Ende jedes Kampfes nennt die Spur, was du hältst („crucible items
  at the start of fight …", „… after it"); wartet ein Schadensgegenstand auf kommende Gegner, nennt sie es einmal je
  Kampf. Was nach dem Endkampf übrig ist, steht damit in der Spur (A665; seine Meldung, zu viel verfalle).
- *Selbstkorrektur der Sammlung:* Kommt ein gefährlicher Status des Kampfes unter Auto-remedy auf dich und steht länger als
  einen GCD, heilt die Sammlung ihn nicht. Einer, der schon stand, als Auto-remedy begann, belegt nichts, denn der
  Wirktext heilt den nächsten Zustand (A1535). Die Spur nennt ihn, und gegen einen Kampf, dessen gefährliche Status
  alle so erkannt sind, kommt keine Sammlung mehr.
- *Gegenthesen:*
  - Gegenstände sind ein Vorrat für das ganze Brett. Teilweise widerlegt: Heilung erst an deiner Trankschwelle und die
    kleinste passende zuerst; Reraise und Sandstill sind Versicherung, die nur vor dem Fall zählt; Schutz vor dem
    Endkampf nur gegen angekündigte Treffer und in geplanten Kämpfen (Regel 6); nach dem Endkampf ist der Vorrat wertlos, außer für die Gegenstandsboni (*Der Endkampf*).
  - Schutz in jedem Kampf gegen jeden Angriff statt nur dort, wo Regel 6 ihn vorsieht: Solange der Begleiter die Feindseligkeit hält (K9, ab Werk
    an), trifft dich ein Tankbuster selten, und jeder Gegenstand wirkt einmal. Nicht widerlegt bleibt der Preis: Ein
    unangekündigter großer Treffer findet keinen Schutz.
  - Der Schutz für den Begleiter fehlt dir später. Er geht nur, wenn sein Fall droht; dann ziehst du die Feindseligkeit
    ohnehin auf dich (K9), sein Fall wäre sicher, dein späterer Bedarf ist es nicht.
  - Blink kann von den Angriffen anderer Gegner verbraucht werden, bevor der angekündigte Treffer landet. Ein wirkender
    Gegner greift nicht automatisch an; mehrere Gegner auf dich können Stapel kosten. Preis benannt.
  - Die Sammlung heilt den nächsten Zustand, auch einen harmlosen (Heavy, Blind, Gift); ob Heavy und Blind in diesem
    Sinn als Zustand zählen, ist unbelegt. Nicht widerlegt; Preis: eine Sammlung je vorher geheiltem Zustand, die
    nächste geht erst, wenn der gefährliche Status fehlt. Das
    Serum ist für seinen Status sicher und geht deshalb vor.
  - Ausgeliefert, und nichts ändert sich: Hält er keine dieser Gegenstände, oder erkennt RSR den Kampf nicht (Zeile
    „crucible fight …" fehlt), ruhen die Regeln 8, 9, 12 und 13 unter *Wann, einer zur Zeit, in dieser Reihenfolge* und
    der Endkampf; die Spur zeigt beides.
  - Das Resistenzmittel hilft nur, wenn der Cast das Element trägt, das er anzeigt; ein Treffer, den nur BossModReborn
    ankündigt, nennt keines, dann wartet es. Preis benannt.
- *Optionen (seine Fragen vom 05.11.2026, ob RSR im Brett Gegenstände einsetzen kann, A532):*
  - (0) Nullvariante: RSR setzt keinen Gegenstand ein, du drückst selbst (beide Einstellungen aus). Jede Heilung hängt
    dann an deinem Blick auf die LP, und was du nicht nimmst, verfällt nach dem Lauf (*Der Endkampf*). Sie bleibt als
    Stellung der Einstellungen.
  - (A) Nur Heilung unter der Trankschwelle (erster Teil, A551): Mittel gegen Zustände, Wiederbeleber, Schutz und
    Schaden bleiben liegen und verfallen. Abgelöst durch (B).
  - (B) Gebaut (A551 bis A555): die Regeln 1 bis 13 unter *Wann, einer zur Zeit, in dieser Reihenfolge*, unter dem
    Vorbehalt von K15 – Sicherheit zuerst, Schaden in den Kampf, in dem er am meisten bringt.
  - (C) Schutz in jedem Kampf gegen jeden Angriff, nicht nur im Endkampf und in geplanten Kämpfen: verworfen (*Gegenthesen*, zweiter Punkt) – jeder
    Gegenstand wirkt einmal, und solange der Begleiter die Feindseligkeit hält, trifft dich ein Tankbuster selten.
- *Abwägung im Kampf:* (B) stärkt: Sicherheit zuerst – Heilung unter der Trankschwelle, Mittel gegen Gift und Blindheit, Schutz
  gegen angekündigte Treffer –, der Rest im Kampf, in dem er am meisten bringt. Schwäche: einer zur Zeit (Falsifikation
  (2)). Chance: Ohne Gegenstandsbonus auf dem Spiel verfällt im Endkampf nichts. Bedrohung: Ein unangekündigter großer
  Treffer findet keinen Schutz (*Gegenthesen*). (0) hängt jede Heilung an deinem Blick, (A) lässt Zustände ungeheilt und
  die übrigen Gegenstände verfallen, (C) verbraucht Schutz an Angriffen, die der Begleiter ohnehin hält. Es überwiegt
  (B).
- *Falsifikation:*
  - (1) Kein Defekt ohne die Regeln, weil du selbst drückst: widerlegt – seine Frage verlangt den Einsatz durch RSR
    (A532), und ohne sie geht ein Trank unter der Trankschwelle erst, wenn du die LP siehst und drückst.
  - (2) Option falsch, weil „einer zur Zeit“ einen zweiten Gegenstand aufhält: Nach jedem Einsatz wartet RSR bis zu
    einem GCD auf den Nachweis (*Nachweis zur Laufzeit*). Stehst du unter der Trankschwelle und ist ein Tankbuster auf dich
    angekündigt, geht die Heilung (Regel 1) vor dem Schutz (Regel 6), der Schutz bis zu einem GCD später. Nicht
    widerlegt; Preis: Landet der Treffer in diesem GCD, trifft er dich geheilt, aber ohne Schutz.
  - (3) Ausgeliefert, und nichts ändert sich: die Fälle unter *Gegenthesen*, „Ausgeliefert, und nichts ändert sich“ –
    keiner dieser Gegenstände im Fach, oder ohne erkannten Kampf die Regeln 8, 9, 12 und 13 und der Endkampf; dazu,
    solange ein Gegenstandsbonus auf dem Spiel steht, jede Regel, die keine unmittelbare Gefahr abwendet (K15, „Kein
    Gegenstand“).
- *Andernorts geregelt:* die Ungezähmten Mittel (K8, „Ungezähmte Mittel", A673), das Horn der Rückkehr
  („Horn der Rückkehr", A1019), Merchant's Eye und Thief's Eye (K15, „Merchant's Eye und Thief's Eye", A1230), die
  Grimoires der Zauberschmiede und des Stahlstachels (K8, „Zauberbücher", A678), die Bestien-Rauchbombe (K10, „Flucht",
  A671).

#### Über das Brett

(A664; seine Vorgaben vom 07.11.2026):
„nach dem letzten fight ist zuviel ungenutzt und verfällt. sollte besser über alle kämpfe eines bretts hinweg genutzt
werden, so dass möglichst das zum letzten kampf am besten passende dort genutzt wird, das andere vorher in den kämpfen,
wo es am ehesten passt";
„synergieeffekte der items prüfen und optimieren"; „sich immer auf die summe der anstehenden kämpfe ausrichten". Was
nach dem Endkampf übrig ist, ist wertlos, außer für die Gegenstandsboni (*Der Endkampf*). Es gilt:
- *Heilung, die keiner mehr braucht (zu 1):* Liegt die Heilung, die du hältst, über dem, was die anstehenden Kämpfe dich
  kosten können – die Summe auf dem schwersten Weg bis einschließlich Endkampf, jeder Kampf mit seiner Last je Kampf
  (K10 Campsite), ein ungelernter so schwer wie dein schwerster gemessener, eine ungelernte Elite oder ein ungelernter
  Endkampf mit einer vollen Leiste (A1214), dazu was dir jetzt fehlt –, ist der Rest
  übrig. Davon geht im Kampf der größte Heilgegenstand, der dich nicht überheilt (dir fehlt mindestens, was er heilt),
  auch über deiner Trankschwelle. Grund: Ein Trank heilt früh, was er spät heilt, solange er nicht überheilt; früh hält
  er dich höher gegen den nächsten großen Treffer. Im Endkampf ist alles übrig, geht aber erst im Fenster vor seinem
  Ende (*Vorlauf des Auffüllens*, K15: ein GCD je gehaltenem Heilgegenstand und einer für das Eintreffen, A908): Dort
  zählen die LP am Ende, und ein früh getrunkener Trank hebt die LP, die die Heilung der Begleiter danach überheilt
  (A1011; 05.12.2026, Lauf 2: 2 s nach Beginn getrunken, Ende bei 74 %). Das Warten gilt nur, solange deine LP minus der
  schwersten gemessenen Last dieses Kampfes (`LoadNow`, sonst der schwerste je gemessene Kampf) über deiner
  Trankschwelle liegen und kein Treffer auf dich angekündigt ist; sonst geht ohne Warten der größte Trank, der nicht
  überheilt (A1012: Regel 1 sieht nur die LP jetzt, keinen angekündigten Treffer, und der Wegtest rechnet die gehaltene
  Heilung als verfügbar). Unter der Trankschwelle heilt Regel 1 auch im Endkampf sofort. Gegenthese: Bleibt die
  Vorhersage der Restzeit aus, bleibt der Trank liegen; Preis: die Punkte seiner Heilung; Messung: Die Spurzeile
  „crucible items after fight 21 (final)“ (Brett 3) nennt ihn.
  *Gemeinsames Endfenster (A1224):* Heilung, Schaden, Stärkung und Grimoire teilen im Endkampf dieselben GCDs, ein
  Gegenstand je GCD. Das Fenster der Schadens-, Stärkungs- und Grimoire-Gegenstände (12, 13: was auf weitere Gegner
  wartet, geht dann) öffnet so viele GCDs vor dem Ende, wie Heil-, Schadens-, Stärkungs- und Grimoire-Gegenstände
  zusammen gehalten werden, plus einen für das Eintreffen; das der Heilung bleibt bei ihren eigenen GCDs plus einem.
  Damit gehen Schaden und Stärkung in den GCDs vor der Heilung, und die Heilung zuletzt, weil sie in den LP am Ende
  zählt. Beide messen das Ende an derselben Größe: der Zeit, bis der letzte Gegner im Kampf fällt, korrigiert um den
  gemessenen Fehler der Vorhersage je Gegner (`PackTimeToKillCorrected`, Konzept 03, *Die korrigierte Restzeit der Gruppe*);
  ist sie unbekannt, öffnet das Fenster für Schaden und Stärkung an der Zeit des Gegners mit den meisten LP, das der
  Heilung nicht. *Preis:* Ein Schadensgegenstand, der
  auf weitere Gegner wartet, geht um die Zahl der Heilgegenstände früher und trifft vielleicht weniger von ihnen;
  verfallen wäre er sonst ganz. *Optionen für das Fenster:* (0) Nullvariante: getrennte Fenster, jedes nur für seine
  eigenen Gegenstände – mit drei Heil- und drei Schadensgegenständen öffnen beide rund vier GCDs vor dem Ende, die
  Heilung kommt in der Reihenfolge zuerst, und wartende Schadensgegenstände verfallen mit dem Brett. (A) Ein Fenster
  für alle, die Heilung zuerst: Ein Treffer nach der Heilung senkt LP, die schon aufgefüllt waren. (B) Gewählt: die
  Heilung behält ihr Fenster am Ende, Schaden und Stärkung öffnen um die Heilgegenstände früher. *Falsifikation:* Kein
  Defekt? Widerlegt: Getrennte Fenster vergeben dieselben GCDs zweimal. Option falsch? Die Gegenthese: Der Schaden sollte
  zuletzt gehen, weil er auf Gegner wartet, die noch kommen. Im Endkampf zählt aber die Gesundheit am Ende für die
  Wertung, und ein Treffer nach der Heilung nimmt ihr einen Teil; ein Schadensgegenstand, der zuletzt geht, verfällt,
  sobald der Kampf vor seinem GCD endet. Widerlegt. Ausgeliefert, und nichts ändert sich? Hält er im
  Endkampf keine Heilung, ist das Fenster für Schaden und Stärkung nur um den GCD des Eintreffens größer als ein
  getrenntes; mit Heilung öffnet es um ihre Zahl früher. Tragende Annahme: Die Restzeit bis zum Fall des letzten Gegners ist im Endkampf
  bekannt, bevor das Fenster öffnet; sonst öffnet es an der Zeit des Gegners mit den meisten LP. Messweg: Die Spur eines
  Schadensgegenstands nennt die Größe des Fensters in GCDs und die Zahl der Gegenstände, die es teilen („items held
  share them“), das Fenster um eins größer; die Vorhersage
  `crucible-final-window-shared` prüft, dass das gemeinsame Fenster läuft, nicht die Reihenfolge der Gegenstände.
  *Optionen für die übrige Heilung:* (0) Nullvariante: Heilung nur unter der Trankschwelle (Regel 1); was übrig ist, verfällt nach dem
  Endkampf – seine Meldung vom 07.11.2026. (A) Jeder übrige Heilgegenstand sofort, ohne Grenze der Überheilung: Er
  heilt nur, was dir fehlt, der Rest verfällt. (B) Gebaut: der größte, der nicht überheilt, auch über der
  Trankschwelle; im Endkampf im Fenster vor seinem Ende. (C) Im Endkampf alles bei Beginn: Die Heilung der Begleiter
  überheilt danach, was der Trank hob (05.12.2026, Lauf 2, Ende bei 74 %).
  *Abwägung im Kampf:* (B) stärkt: Ein Trank heilt früh, was er spät heilt, und hält dich höher gegen den nächsten
  großen Treffer; im Endkampf zählt er für die LP am Ende. Schwäche: Bleibt die Vorhersage der Restzeit aus, bleibt der
  Trank liegen. Chance: Ohne Gegenstandsbonus füllt der Rest die LP am Ende. Bedrohung: Das Fenster der Heilung teilt
  die GCDs mit dem der Schadensgegenstände; das *Gemeinsame Endfenster* stellt die Heilung ans Ende. (0) lässt ihn
  verfallen, (A) überheilt, unter (C) überheilen die Begleiter danach. Es überwiegt (B).
  *Falsifikation:* (1) *Kein Defekt:*
  widerlegt durch seine Meldung. (2) *Option falsch:* die Gegenthese zur ausbleibenden Restzeit. (3) *Ausgeliefert, und nichts ändert sich?* Wenn die gehaltene Heilung die Summe
  auf dem schwersten Weg nicht übersteigt – dann ist nichts übrig.
- *Schaden dorthin, wo er am meisten bringt (zu 13):* Jeder Schadensgegenstand hat in jedem Kampf den Wert aus Schritt
  13: die Last, die er dir erspart, wo RSR die Last kennt, sonst Potenz mal der Summe über die getroffenen Gegner aus
  eins plus Schwächezuschlag; je Gegner zählt höchstens seine LP (13, *Wert in verhinderter Last*, *Überschuss*). Im
  laufenden Kampf zählt, wen er jetzt trifft; in einem anstehenden Kampf (`CrucibleRoute.BattlesAhead`, der Endkampf
  eingeschlossen) jede Gegnerart, die das Blatt für ihn führt, einmal – mehr Gegner einer Art kennt das Blatt nicht,
  die Schätzung liegt eher zu tief, und der Gegenstand geht eher jetzt als später. Er geht jetzt, wenn er hier
  mindestens so viel bringt wie im besten anstehenden Kampf; im Endkampf jeder (A664; die Kämpfe davor kennt K14). So
  bleibt für den Endkampf, was dort am meisten bringt (ein Element, das die Schwäche des Endgegners trifft), und ein
  Reißzahn für Rudel geht im Rudel.
  *Optionen:* (0) Nullvariante: kein Vergleich über die Kämpfe, jeder Schadensgegenstand im Kampf, in dem er gerade
  geht; ein Reißzahn für ein Rudel geht dann auf einen einzelnen Gegner. (A) Alles für den Endkampf aufheben: Die
  Kämpfe davor dauern länger, und was dort keinen GCD mehr findet, verfällt (*Zeitpunkt im Kampf*). (B) Gebaut: jetzt,
  wenn er hier mindestens so viel bringt wie im besten anstehenden Kampf.
  *Abwägung im Kampf:* (B) stärkt: Jeder Gegenstand trifft dort, wo er die meiste Last erspart, und für den Endkampf
  bleibt, was dort am meisten bringt. Schwäche: Die Schätzung eines anstehenden Kampfs kennt je Art einen Gegner.
  Chance: Mit gelernter Last wird der Wert genauer. Bedrohung: Der Endkampf endet, bevor jeder gehaltene Gegenstand
  einen GCD bekommen hat (*Zeitpunkt im Kampf*). (0) verbraucht einen Reißzahn für ein Rudel an einem Gegner, (A)
  verlängert die Kämpfe davor. Es überwiegt (B).
  *Falsifikation:* (1) *Kein Defekt:* widerlegt
  durch seine Vorgaben vom 07.11.2026 (Kopf dieses Abschnitts). (2) *Option falsch:* Das Blatt führt je Art einen
  Gegner; die Schätzung eines anstehenden Kampfs liegt eher zu tief, Preis: der Gegenstand geht eher jetzt als später.
  (3) *Ausgeliefert, und nichts ändert sich?* Unter einem Gegenstandsbonus, solange du den Weg trägst (K15, „Kein
  Gegenstand“), und ohne erkannten Kampf (K8, *Gegenthesen*) geht kein Schadensgegenstand.
- *Zeitpunkt im Kampf (zu 13; A665; sein Hinweis vom 07.11.2026):*
  „bei rückstoßeffekt wird einer der gegner ins aus geschleudert, die anderen sind vom effekt zu weit entfernt. somit war der effekt wahrscheinlich zu früh."
  Sein Mitschnitt vom 07.11.2026 (Build vor A664) bestätigt ihn in allen drei Läufen: Der Reißzahn ging 0,06, 0,7 und
  0,2 s nach dem Erscheinen der drei Schattenmilben, traf die Terrormilbe und die eine Milbe, die 5 bis 11 Yalm von
  ihr erschien; die beiden anderen erschienen 17 bis 25 Yalm entfernt (Reichweite 12 Yalm plus 1,8 Yalm Größe),
  standen 4 bis 6 s und liefen dann in 2 bis 3 s zum Begleiter. Die getroffene Milbe flog 7 statt 15 Yalm – bis an den
  Rand der Arena, 22,5 Yalm von ihrer Mitte [Schätzung: aus den Positionen] – und fiel an den 1.304 bis 1.600 Schaden
  (522 LP), nicht am Rand; der Schadensgegenstand ging, sobald er zwei Gegner traf (Fall A665). Es gilt: Ein
  Schadensgegenstand wartet, solange noch ein Gegner in seine Reichweite kommen kann – (a) ein Gegner außerhalb, der
  weder getroffen noch gewirkt hat (`EnemyDanger`, laufender Cast): Er ist unterwegs oder steht nach dem Erscheinen
  wie die Milben; wer von außerhalb trifft oder wirkt, kämpft von dort und kommt nicht; (b) solange er nur sein Ziel
  trifft, eine Gegnerart dieses Kampfes, die das Blatt führt und die noch nicht erschien (K2) – im Endkampf von Brett
  1 kommen die drei Sukkubi 48 bis 50 s nach dem ersten Treffer, in allen drei Läufen. Kann keiner mehr kommen,
  entscheidet *Schaden dorthin, wo er am meisten bringt*. Außerhalb des Endkampfs verliert Warten nichts: Endet der
  Kampf, bleibt der Gegenstand für die anstehenden. Im Endkampf geht er spätestens, wenn der Gegner mit den meisten LP
  nach seiner korrigierten Restzeit fällt – mit ihm verschwinden die Gegner, die er gerufen hat, und wer von Beginn an
  kämpft, fällt danach selbst (K3, Gegenthese 3 zur Reihenfolge nach Smith); sein Fall ist also die früheste Grenze
  des Kampfendes –, bevor die gehaltenen Schadens- und Stärkungsgegenstände je einen GCD bekommen haben. Grund: Ein
  Gegner, der in die Reichweite läuft, ist ein Treffer mehr ohne Preis; ein Gegenstand, der nach dem Endkampf übrig
  ist, ist verloren. Die unzielbaren Helfer des Endgegners (Brett 1: elf Kopien der Seelenlosen mit 44 LP) stehen in
  keiner Gegnerliste und halten nichts auf.
  *Optionen:* (0) Nullvariante: sobald der Gegenstand zwei Gegner trifft – der Stand des Falls A665: Der Reißzahn
  traf zwei der vier Milben. (A) Eine feste Zeit nach dem Erscheinen warten: Die Milben standen 4 bis 6 s und liefen
  dann in 2 bis 3 s heran; eine feste Zeit passt nur auf sie. (B) Gebaut: warten, solange ein Gegner noch kommen kann,
  (a) und (b).
  *Abwägung im Kampf:* (B) stärkt: Ein Gegner, der in die Reichweite läuft, ist ein Treffer mehr ohne Preis; außerhalb
  des Endkampfs verliert Warten nichts. Schwäche: Im Endkampf ist die Grenze der Fall des Gegners mit den meisten LP,
  nach seiner Restzeit geschätzt. Chance: Gerufene Gegner kommen in den Wurf (Brett 1: die drei Sukkubi). Bedrohung: Ein
  Begleiter fällt unter dem Warten – dafür *Der Begleiter vor dem Wert*. (0) traf zwei von vier Milben, (A) passt nur
  auf einen Kampf. Es überwiegt (B).
  *Falsifikation:* (1) *Kein Defekt:* widerlegt durch seinen Mitschnitt vom 07.11.2026 in allen drei
  Läufen. (2) *Option falsch:* Im Endkampf kann Warten den Gegenstand verfallen lassen – darum geht er spätestens vor
  dem Fall des Gegners mit den meisten LP; ein Begleiter, der unter dem Warten fällt: *Der Begleiter vor dem Wert*.
  (3) *Ausgeliefert, und nichts ändert sich?* Wenn alle Gegner von Beginn an in der Reichweite stehen oder von außerhalb
  wirken – dann geht er wie ohne die Regel.
- *Der Begleiter vor dem Wert (zu 13; A1012):* Ein Schadensgegenstand geht sofort – ohne auf einen Gegner zu warten,
  der noch kommen kann, und ohne den Vergleich mit dem besten anstehenden Kampf –, wenn die Gegner in seiner Reichweite,
  die deinen Begleiter angreifen, ihn schneller töten, als sie selbst fallen – seine LP geteilt durch ihren gemessenen
  Schadensstrom (`EnemyDanger.Rate`, je Gegner) liegt unter der längsten Restzeit dieser Gegner (unbekannt zählt als
  ein GCD, *Grenzen*) –, und wenn der Wurf so viele von ihnen tötet (gemessener Schaden je Potenz gegen ihre LP), dass der
  Begleiter die übrigen überlebt. Ein Gegenstand mit Rückstoß folgt weiter seiner eigenen Regel. Grund für die zweite
  Bedingung (A1012): Hält der Begleiter einen Boss, ist die erste fast immer wahr; ein Wurf auf den Boss
  allein rettet ihn nicht und kostet den Gegenstand.
  - *Anlass:* 05.12.2026, Brett 3, Kampf 19, Lauf 2. Die drei schlurfenden Ebenbilder griffen den Drakon an, 21 s lang
    (2.153 → 1.201 LP durch ihre Hiebe, dann zwei Eindreschen zu je rund 570 und Hiebe bis 0). Der Reißzahn des Feuers
    wartete auf das kriechende Ebenbild außerhalb seiner 12 y und blieb für den Endkampf. Im ersten Lauf traf
    Sternensturm alle vier Ebenbilder 3 s nach ihrem Erscheinen, und keiner fiel.
  - *Optionen:* (0) belassen; (A) nie auf ferne Gegner warten; (B) die Regel dieses Punkts; (C) Regel 7 gibt den letzten
    Heilgegenstand für den Begleiter frei; (D) der Begleiter zieht sich zurück, wenn er fiele.
  - *Grenzen (A1012):* Eine unbekannte Restzeit eines Angreifers zählt als ein GCD, nicht als unendlich: sonst ginge
    der Wurf beim ersten Treffer eines frisch erschienenen Adds, und das Warten auf Gegner, die noch in die Reichweite
    kommen (*Zeitpunkt im Kampf*), entfiele. Der Strom ist `EnemyDanger.Rate` (Schaden auf die Gruppe samt
    Heilgewinn); er überschätzt den Strom auf den Begleiter eher, Preis: ein Wurf zu früh.
  - *Unter einem Gegenstandsbonus (A1219):* Solange ein Gegenstandsbonus steht und der Weg getragen ist, wirft K8
    keinen Schadensgegenstand (`NonSafetyItemsGo`), außer diesem Wurf, wenn der Begleiter zudem vor dem nächsten
    Webfenster fiele: seine LP liegen bei höchstens dem, was er bis dahin verlieren kann (Regel 7, ohne den Deckel des
    Tranks). Grund: Unter derselben Gefahr geht sein Trank (Regel 7; K15, „Kein Gegenstand“), und der Wurf kostet
    denselben Bonus – jeder Gegenstand verwirkt Sparsamkeit, und Sammelleidenschaft zählt Gegenstände, nicht ihre Art.
    Ein Unterschied im Preis, der den Trank zuließe und den Wurf nicht, besteht also nicht. Der Wurf rettet ihn dort,
    wo kein Trank es kann: Ist der letzte Heilgegenstand dein, oder erreicht die Summe seiner Angreifer seine höchsten
    LP (Regel 7, *Warum die Summe der Angreifer*), tötet der Wurf die Angreifer, die ihn fällen. Ohne diese Nähe bleibt
    der Wurf unter dem Bonus aus wie jeder Schaden. Geht der Trank im selben Bild, geht er zuerst (Regel 7 vor 13), und
    der Bonus ist danach verwirkt.
    *Optionen:* (0) belassen – der Begleiter fällt unter dem Bonus, wo ihn ein Wurf retten würde, und mit ihm Keine
    Verluste und Unversehrte Bestien, obwohl der Trank für ihn denselben Bonus verwirkt hätte. (A) der Wurf unter dem
    Bonus mit der Bedingung von *Der Begleiter vor dem Wert* allein – er ginge, sobald der Begleiter schneller fällt
    als seine Angreifer, auch Sekunden vorher, wo noch ein Trank oder Provozieren hülfe, und verwirkte den Bonus früher
    als der Trank. (B) dazu die Nähe des Tranks – gewählt: dieselbe Schwelle wie sein Trank. (C) den Trank unter dem
    Bonus ebenfalls sperren – der Begleiter fiele unter dem Bonus überall, und die Vorgabe „keep you and your familiar
    alive" (Regel 7) bräche.
    *Bilanz:* (B) gewinnt jeden Begleiter, den sonst nichts rettet, zum Preis, den sein Trank ebenso hätte; ein Wurf,
    wo das Horn der Rückkehr ihn später mit voller LP zurückbrächte, kostet den Bonus – wie sein Trank.
    *Falsifikation:* Kein Defekt? Widerlegt am Code: `damage` war unter dem Bonus aus, `DamageItem` lief nicht, auch
    nicht für den Begleiter. Option falsch? Die Nähe ist dieselbe wie beim Trank; ohne sie verwirkte (A) den Bonus
    früher. Ausgeliefert, und nichts ändert sich? Wenn die Schadenseinstellung aus ist – der Wurf bleibt ihr Gegenstand,
    wie bisher; oder wenn kein Schadensgegenstand Angreifer tötet – dann rettet er nicht und geht nicht.
  - *SWOT:*
    - (A) stärkt jeden Wurf früher, schwächt ihn um jeden Gegner, der noch käme. Fast immer greift jemand an, A hebt
      das Warten also fast überall auf (Bedrohung: Der Gegenstand verfehlt das Rudel, das noch in seine Reichweite
      käme, *Zeitpunkt im Kampf*).
    - (B) wirkt nur, wo der Begleiter sonst fällt. Schwäche: ein Gegner weniger getroffen, und der Wert für einen
      späteren Kampf fehlt. Chance: Die Adds fallen früher, der Schaden auf dich sinkt mit. Bedrohung: ein falsch
      gemessener Strom, gemildert, weil er aus Treffern dieses Kampfes stammt.
    - (C) rettet den Begleiter, nimmt dir aber den letzten Trank; deine LP sind der Lauf. Verworfen.
    - (D) kam am 05.12. zu spät: Die LP-Sprünge vor dem Eindreschen lagen unter 400 [Schätzung aus den LP-Sprüngen im
      Mitschnitt], das Eindreschen bei rund 570; kein Sprung davor kündigte den Fall an. Verworfen.
  - *Bilanz:* Ein gefallener Begleiter kostet auf Brett 3 250 Punkte (Keine Verluste gegen Minimale Verluste III),
    dazu Unversehrte Bestien (1.000), solange er nicht mit voller LP zurückkehrt (ein gefallener zählt mit 0, K15),
    und fehlt für den Rest des Bretts; ein früher Wurf kostet höchstens den Unterschied zum besten späteren Ziel. B
    überwiegt.
  - *Gegenthese:* Der Begleiter hält die Gegner auch ohne den Wurf, bis du sie tötest. Widerlegt am Mitschnitt: Der
    Strom der drei Ebenbilder lag bei rund 150 LP/s (je 41 bis 59 LP/s laut Spur, „targeting by danger“) gegen 1.787
    LP um 19:50:46; die Ebenbilder lebten danach noch 14 s.
  - *Falsifikation, ausgeliefert und nichts ändert sich?* Wenn der Strom noch nicht gemessen ist (keine Treffer),
    greift B erst nach den ersten Treffern; wenn die Angreifer nicht in der Reichweite um dein Ziel stehen, hilft der
    Wurf nicht und B greift nicht; ebenso, solange der Schaden je Potenz der Gegenstände ungemessen ist oder der Wurf
    keinen Angreifer tötet. Am 05.12. tötete Sternensturm in Lauf 1 alle vier Ebenbilder (2.589 und 3.365 LP) mit
    einem Wurf; ob der Reißzahn des Feuers sie getötet hätte, ist unbelegt. Messweg: „crucible item: … saves …".
- *Rückstoß (zu 13; sein Hinweis; A664):* Ein Gegenstand mit Rückstoß geht nur, wenn er jeden Gegner trifft, der
  gerade kämpft – sonst wirft er die Überlebenden aus dem Kreis, in dem Begleiter und Flächen die übrigen treffen. Im
  Endkampf geht er spätestens vor dessen Ende (*Zeitpunkt im Kampf*), auch wenn ein Gegner fern bleibt; sonst verfiel
  er dort (Fall A665).
  *Optionen:* (0) Nullvariante: Rückstoß wie jeder Schadensgegenstand – die getroffene Milbe flog bis an den Rand, die
  beiden anderen standen außerhalb der Reichweite (Fall A665). (A) Gegenstände mit Rückstoß nie: Ihr Schaden verfiele.
  (B) Gebaut: nur, wenn er jeden kämpfenden Gegner trifft, im Endkampf spätestens vor dessen Ende.
  *Abwägung im Kampf:* (B) stärkt: Kein Gegner fliegt aus dem Kreis, in dem Begleiter und Flächen die übrigen treffen.
  Schwäche: Der Gegenstand wartet, solange ein Gegner fern steht. Chance: Trifft er alle, wirkt sein Schaden auf alle.
  Bedrohung: Im Endkampf geht er auch mit einem fernen Gegner (Falsifikation (2)). (0) wirft Gegner hinaus, unter (A)
  verfällt sein Schaden. Es überwiegt (B).
  *Falsifikation:*
  (1) *Kein Defekt:* widerlegt durch seinen Hinweis und den Mitschnitt (*Zeitpunkt im Kampf*). (2) *Option falsch:*
  Im Endkampf geht er auch, wenn ein Gegner fern bleibt, und wirft die Getroffenen hinaus; Preis: Treffer der Begleiter
  und Flächen auf sie fehlen kurz vor dem Ende, wo der Gegenstand sonst verfiele. (3) *Ausgeliefert, und nichts ändert
  sich?* Wenn du keinen Gegenstand mit Rückstoß hältst.
- *Wechselwirkungen (A666; alle 203 Wirktexte von `XBMItem` – Ausrüstung, Gegenstände, Futter –, xivapi 07.11.2026;
  consolegameswiki „Crucible Items" und „Crucible of the Unbroken", 07.11.2026, nennen dieselben Paare, keine weiteren;
  seine Vorgabe vom 07.11.2026, sie zu Beginn zu erheben):* Jeder Querverweis eines Textes auf einen anderen Gegenstand,
  ein Ausrüstungsstück oder einen Status, und wo RSR darüber entscheidet:
  - *Gebaut, beim Einsatz im Kampf:* (1) Stärkung des magischen Schadens trägt die Reißzähne, Sternensturm, die
    Gegenschläge der Rosenrüstung und die Zusatztreffer der Elementäxte (Flammende, Frostige Axt u. a.)
    („affected by magic damage increase effects"); das Bestien-Zaubermittel („Increases magic damage dealt by 30%",
    15 s) geht unmittelbar vor dem ersten Schadensgegenstand (12, A665) – 15 s ab Beginn des Endkampfs wären vorbei,
    bevor die Sukkubi kommen. (2) Reißzahn des Eises legt Deep Freeze (20 s), der des Feuers trifft darunter mit 1.000
    Potenz mehr; der des Eises geht zuerst (13, A665). Deep Freeze aus dem Entfesseln der Chimäre zählt ebenso, RSR
    liest den Status am Ziel. (3) Sternensturm senkt die Feuerresistenz des Ziels um 20 % (60 s): Ginge der Reißzahn
    des Feuers, geht Sternensturm zuerst (13, A666); er gibt 50 TP je getroffenem Gegner. (4) Spirit of the
    Breathtaker (Bestien-Flinkheitsmittel, bis Kampfende) gibt dem Grimoire der Unantastbarkeit drei Blink mehr (acht
    statt fünf) und senkt die Verfallschance des Auto-potion der Bestien-Heiltranksammlung von 50 auf 10 %: Geht eines
    der beiden, geht das Bestien-Flinkheitsmittel unmittelbar davor (A666), auch außerhalb des Endkampfs. RSR liest
    das aus dem Text: Nennt der Text eines Gegenstands einen Status, den ein gehaltenes Mittel dir gibt, geht das
    Mittel zuerst. (5) Die Seren heilen 50 % der LP ihres Ziels, solange du eine Rote Schleife trägst
    („When carrying a crimson ribbon, restores 50% of target's total HP"): RSR zählt sie dann als Heilgegenstand – in
    Schritt 1, im Überschuss über die anstehenden Kämpfe und in den Summen –, ihr Schutz kommt dazu (A666); im Laden
    und auf dem Schatzfeld zählen sie so, sobald die Schleife getragen oder gewählt ist, und die Schleife zählt die
    gehaltenen Seren mit (K13, A668). (6) Das Bestien-Ausdauermittel (+20 % maximale LP bis Kampfende) geht gegen
    einen Boss vor dem Heilgegenstand (11 vor 1, A664) und damit vor dem Blutsauger-Reißzahn, dessen Potenz mit den
    maximalen LP steigt (1.500 bis 3.300); außerhalb eines Bosskampfs nicht vorgezogen – es fehlte dem nächsten.
  - *Dauer durch Ausrüstung:* Bestien-Verhärtungsmittel mit Eisschild 90 statt 60 s, Bestien-Verkürzungsmittel mit
    Diebeshandschuhen 90 s, Bestien-Aufbrausmittel mit Silberrandbinokel 60 statt 30 s, Bestien-Blutsaugerserum mit
    Dämonischer Rüstung 90 s, Grimoire der Reflexion mit Verhextem Hut 60 s, Bestien-Heiltranksammlung mit
    Diebesgewand 240 statt 150 s, Bestien-Feder mit Ring der Euphorie 250 statt 100 TP. Beim Einsatz liest keine Regel
    die Dauer – Schutz geht gegen angekündigte Treffer, Stärkung im Endkampf, sobald sie wirkt –, die Wahl im Kampf ändert
    sich nicht. Im Laden und auf dem Schatzfeld zählt die Skala den Zuwachs bei den Schutzgegenständen –
    Bestien-Verhärtungsmittel mit Eisschild, Grimoire der Reflexion mit Verhextem Hut – und die drei Blink mehr, die
    das Bestien-Flinkheitsmittel dem Grimoire der Unantastbarkeit gibt (K13, A668); im Endkampf von Brett 1 lag im
    besten 60-s-Fenster 83 % des Schadens, im besten 30-s-Fenster 55 % (07.11.2026, über alle Angriffsarten; den
    magischen Anteil trennt der Mitschnitt nicht). Die Bestien-Heiltranksammlung mit Diebesgewand zählt sie ebenso
    (K13, A670); die übrigen Paare tragen nichts, was die Skala misst (Stärkung, TP, Lebensentzug).
  - *Auslöser an Ausrüstung und Futter:* bei kritischem Treffer (Bestienmesser, Donnerrüstung, Bananen-, Zitronen-,
    Tarantel-Simulakrum u. a.), beim Ausweichen (Ninja-Gewand, Kopfsalat-Simulakrum), beim Blocken (Windschild,
    Schützender Schild), bei erlittenem Schaden (Engelsrobe, Trugweste, Rosenrüstung u. a.), bei einer Tötung
    (Dämonische Rüstung und Stimulanztrunk-Simulakrum: High Wire bis vier Stapel, je +10 bis 15 % Schaden und −5 bis
    8 % erlittener Schaden, 60 bis 180 s; Weihwasser-Simulakrum: Rehabilitation, 3 % der maximalen LP in Abständen, 6 s,
    bis acht Stapel), bei einer Kombo mit Begleiterfertigkeit (Stimulanzöl-Simulakrum). Die Stärkungen der kritischen
    Trefferquote und des Ausweichens tragen die ersten beiden; sie gehen im Endkampf, sobald sie wirken – keine
    eigene Regel. Tötungsstapel machen schwache Gegner wertvoll: Ein Flächengegenstand, der drei
    Schattenmilben tötet, gibt mit Dämonischer Rüstung drei Stapel High Wire (je −5 % erlittener Schaden, +10 %
    Schaden, 180 s, bis vier; Stimulanztrunk-Simulakrum für den Begleiter je −8 %, 60 s), Weihwasser-Simulakrum dem
    Begleiter Rehabilitation. *Was gilt (A677):* Trägst du Ausrüstung, die bei einer Tötung einen Stapel gibt, der
    erlittenen Schaden senkt („Grants one stack of … upon defeating an enemy", Wirkung „reduces damage taken by …%",
    „Maximum Stacks"), zählt ein Schadensgegenstand, der Gegner tötet, in ersparter Last (Schritt 13) dazu, was die
    Stapel dir im Rest des Kampfes ersparen: je getöteter Gegner ein Stapel bis zum Höchstwert, mal der Senkung, mal
    der Last, die nach dem Gegenstand bleibt; in einem anstehenden Kampf ebenso, ab null Stapeln. Ob die Tötung durch
    einen Gegenstand den Stapel gibt, sagt kein Text; RSR misst es selbst: Fällt ein Gegner binnen eines GCD nach dem
    Treffer eines Gegenstands und steigen deine Stapel binnen eines GCD danach, zählen sie ab dann; bleiben sie unter
    dem Höchstwert stehen, zählen sie nicht. Verglichen wird mit den Stapeln im Bild, bevor der Gegner als gefallen
    gesehen wurde (A719): Kommt der Stapel im selben Bild wie der Fall – in welcher Reihenfolge das Spiel beides
    meldet, sagt keine Quelle –, stand er sonst schon im Vergleichswert, und die Messung schloss für die ganze Sitzung
    auf „zählt nicht". Bis zur ersten Messung der Sitzung zählen sie nicht. Futter für den Begleiter
    (Stimulanztrunk-Simulakrum) senkt seinen Schaden, nicht deine Last, und zählt hier nicht. *Größe:* Ein Stapel ist
    Schutz über die Zeit nach der Tötung. Auf Brett 1 brächten drei Milben auf einmal −15 % für den Rest eines
    Kampfes, der 4 bis 18 % deiner LP kostete: höchstens 2,7 % je Kampf (15 % von 18 %), weniger, weil die Stapel erst
    nach der Tötung wirken (A672). *Gegenthese A677-1:* Eine andere Tötung im selben GCD – dein Schlag, dein Begleiter
    – hebt die Stapel, und die Messung schließt zu Unrecht auf „zählt". Preis: die Stapel eines Gegenstands zu Unrecht
    gezählt, höchstens die Senkung mal der Restlast (*Größe*: auf Brett 1 höchstens 2,7 % je Kampf). *Ausgeliefert,
    und nichts ändert sich?* Ohne diese Ausrüstung, ohne gelernte Last (dann gilt die Potenz) und bis zur ersten
    Messung.
  - *Rast und Futter:* Ein ruhender Begleiter verliert sein Futter, mit Lilien-Simulakrum nicht; mit
    Lassi-Simulakrum füllt ihn die Rast ganz. Die Campsite wählt danach (K10, „Futter an der Rast", A669). Arzneibeutel:
    ein zufälliger Bestien-Trank je Rast, auf der Skala mit dem kleinsten je sicherer Campsite (K13, A669).
  - *Weg:* Feiglingsmesser (35 % Flucht von normalen Gegnerfeldern, danach Guerrilla Tactics), Bestien-Rauchbombe
    (Flucht) und Diebesmesser (zwei Gegenstände auf Schatzfeldern) zählen im Wegfenster und auf der Skala (Weg,
    „Flucht"; K13; A671).
  - *Zauberbücher (A678):* Grimoire der Zauberschmiede und des Stahlstachels machen 180 s jeden Angriff magisch oder
    physisch, auch den der Begleiter („Ensures all attacks deal magic damage", „… deliver physical damage"). Die
    Abwehrstufe wirkt (derselbe Auto-Angriff traf Stufe 2 mit 57, Stufe 5 mit 37), und unter Zauberschmiede trägt das
    Bestien-Zaubermittel jeden Angriff. Was ein Buch bringt, belegt kein Text: ob der umgewandelte Treffer seinen
    Aspekt und damit die Schwäche behält, und wie er gegen die andere Abwehr wirkt; keine Quelle nennt es (Suche
    07.11.2026: consolegameswiki, icy-veins, GluttonyCombo führt die Bücher nur als Angriffsgegenstand). *Was gilt:*
    Ein Buch geht wie eine Stärkung nur im Endkampf (12). Hat RSR auf diesem Brett gemessen, dass es den Schaden hebt,
    geht es zu Beginn, sobald du zuschlagen kannst (*Stärkung nur, wo sie wirkt*), vor den Stärkungen – das Bestien-Zaubermittel trägt dann jeden Angriff; ungemessen geht es,
    wenn der Endkampf endet (dieselbe Bedingung wie bei den Schadensgegenständen, 13): Danach verfiele es, und sein
    Einsatz misst; gemessen ohne Gewinn nie. *Messung:* Solange ein Buch wirkt, das RSR nahm, ist ein Treffer
    umgewandelt, wenn er in der Art des Buchs kommt und seine Aktion die andere hat. RSR teilt seinen Schaden je
    Potenz durch den derselben Aktion in ihrer eigenen Art auf derselben Gegnerart (K1, gleiche Abwehrstufe, gleiche
    Schwäche); das Mittel ist der Gewinn, je Brett. Ob ein umgewandelter Treffer ein Element trägt, nennt die Spur
    beim ersten. *Gegenthesen:* (1) Am Ende des Endkampfs wirkt es nur Sekunden: Die Messung braucht einen
    umgewandelten Treffer einer Aktion, deren eigene Art auf dieser Gegnerart gemessen ist; fehlt er, bleibt das Buch
    ungemessen, und der nächste Lauf misst wieder. (2) Der Gewinn hängt an den Gegnern: Er gilt je Brett, gemessen an
    dessen Endkampf, und geht im nächsten Lauf desselben Bretts zu Beginn. Preis: Wo ein Brett wiederholt läuft, zählt
    der Endkampf; ein Buch in früheren Kämpfen nimmt RSR nicht, wie keine Stärkung. (3) Ausgeliefert, und nichts
    ändert sich: Ohne Buch im Vorrat; ein Buch, das du selbst nimmst, misst RSR nicht.
  - *Ungezähmte Mittel (A673):* Sie geben mehr als ihr gezähmtes Gegenstück (Stärke +45 % physisch, Magie +50 %,
    Intensität +50 % kritisch, Ausweichen +25 % für 60 statt 30 s, Konstitution +30 % maximale LP) und legen dir einen
    Zustand auf: Betäubung 15 s, Nightmare 30 s („Troubled sleep is preventing the execution of actions", Status 5383),
    Versteinerung 15 s, Blind 30 s, Pollen 180 s (Schaden über Zeit, Status 1507). RSR liest sie wie das gezähmte Mittel
    – Stärkung, bei Konstitution maximale LP – und nimmt sie nur, solange getragene Ausrüstung dich gegen genau diesen
    Zustand feit („… Resistance +100%"): Schattenarmreif gegen Betäubung, Rote Schleife gegen Versteinerung und Blind,
    Silberrandbinokel gegen Blind. Gegen Nightmare und Pollen feit keine Ausrüstung (Dunkelkapuze schützt vor Schlaf;
    ob das Nightmare deckt, ist unbelegt – RSR nimmt es nicht an); diese beiden nimmt RSR nie. Ein Serum zählt nicht als
    Schutz: Welchen Status es dir gibt und ob er steht, liest RSR nicht. Grund: K8 nimmt nie einen Gegenstand, der dir
    einen Zustand zufügt; mit der Resistenz kommt der Zustand nicht an, und das Mittel ist das stärkere ohne Preis.
    Auf den Begleiter nimmt RSR sie nicht, auch wenn sein Futter ihn gegen den Zustand feit: Ob der Zustand das Ziel des
    Mittels trifft oder immer dich, sagt der Wirktext nicht (unbelegt). Preis: Ein stärkeres Mittel bleibt liegen, wo
    ein gefeiter Begleiter es ohne Zustand nähme. Messweg: ein Mittel auf einen gefeiten Begleiter und der Status
    danach auf dir.
    *Gegenthese A673-1 (+100 % nicht immun):* Hält die Resistenz den Zustand nicht immer ab, trifft er dich doch.
    Teilweise widerlegt: Der Laden zählt dieselbe Resistenz als Schutz gegen tödliche Zustände (Schritt 2), das Spiel
    nennt sie „+100%"; Preis: ein Zustand, falls doch nicht – eine Betäubung von 15 s im Endkampf.
  - *Punkte:* Sparsamkeit (750) und Sammelleidenschaft („Habitual Horder", zehn Gegenstände am Ende, 1.000, nicht
    Brett 1) gehen der Nutzung vor, solange du den Weg trägst; für Sammelleidenschaft gilt die Ausnahme für den Platz
    der Beute (K15, *Sammelleidenschaft*). Erst ohne Bonus gilt, dass nichts verfallen soll (seine Meldung vom
    07.11.2026, A664). Grund: seine Vorgabe vom 14.11.2026, immer sicher zu sein und die höchstmögliche Bonuszahl zu
    bekommen (A806); ein Gegenstand, der keine Gefahr abwendet, bringt weniger als der Bonus (K15, „Kein Gegenstand“).
  - *Gegenthese A666-1 (Bestien-Flinkheitsmittel früh):* Geht es mit dem Grimoire in einem frühen Kampf, fehlt es im
    Endkampf (Bewegung +20 %, Ausweichen +5 %, Giftresistenz). Nicht widerlegt; drei Blink oder ein Auto-potion, das
    bleibt, wiegen in dem Kampf, in dem sie gebraucht werden, mehr als Bewegung im Endkampf – Preis benannt.
    *Gegenthese A666-2 (Serum als Heilung):* Geht ein Serum als Heilung, fehlt es gegen den Zustand eines späteren
    Kampfes. Teilweise widerlegt: Sein Schutz wirkt 180 bis 300 s ab dem Einsatz mit; es bleibt der Preis für einen
    Zustand in einem späteren Kampf. *Ausgeliefert, und nichts ändert sich?* Ohne die Paare im Vorrat; ohne gelesene
    Ausrüstung (vor der ersten Anzeige im Lauf) zählen die Seren nicht als Heilung.
- *Gegenthese A664-1 (Heilung früh):* Ein früh genommener Trank fehlt, wenn ein Kampf schwerer wird als je zuvor. Nur
  der Überschuss über die schwerste Summe geht, und nur ohne Überheilen; Preis: der Überschuss, wenn ein Kampf alle
  früheren übertrifft. *Gegenthese A664-2 (Schätzung der Gegner):* Ein späterer Kampf mit vielen Gegnern einer Art wäre
  der bessere Ort. Nicht widerlegt; die Schätzung irrt zu früh statt zu spät, und zu spät heißt nach dem Endkampf
  verfallen – seine Meldung. *Gegenthese A664-3 (Stärkung früher):* Hält er mehr Mittel eines Status, als der Endkampf
  nacheinander nimmt, verfällt der Rest. Nicht widerlegt; die Spur nennt zu Beginn und Ende jedes Kampfes,
  was er hält („Nachweis zur Laufzeit", A665). *Ausgeliefert, und nichts
  ändert sich?* Ohne Weg aus den Blättern (dann zählt kein anstehender Kampf, und der Gegenstand geht wie im Endkampf)
  und wo Schutz, Seren und Resistenzmittel an Anlässen hängen, die nicht kommen – diese bleiben liegen.
- *Gegenthese A665-1 (Warten kostet den Endkampf):* Der Gegenstand wartet auf die Sukkubi, und der Endgegner fällt
  vorher. Widerlegt: Er geht spätestens zur Frist aus *Zeitpunkt im Kampf*; ist die Restzeit nicht bekannt
  (unverwundbar, eben erst getroffen), wartet er weiter – Preis: ein Endgegner, der ohne messbare Restzeit fällt,
  lässt ihn liegen, Wahrscheinlichkeit gering, weil die Restzeit nach 2 s Schaden steht. *Gegenthese A665-2 (Gegner,
  der nie kommt und nie handelt):* Ein Gegner außerhalb, der weder trifft noch wirkt (eingeschläfert, gelähmt, ein
  Objekt), hält den Gegenstand auf. Nicht widerlegt; außerhalb des Endkampfs bleibt er für die anstehenden, im
  Endkampf geht er vor dessen Ende – Preis: die Treffer auf Gegner, die in der Wartezeit fallen. *Gegenthese A665-3
  (Überschuss):* Ein Treffer auf einen Gegner mit weniger LP als der Treffer zählt voll – die Milben (522 LP) nahmen
  1.304 bis 1.600. Widerlegt, sobald ein Gegenstand gemessen ist (A672): je Gegner höchstens seine LP (13,
  „Überschuss"). *Ausgeliefert, und nichts ändert sich?* Wenn die kommenden Gegner beim Erscheinen schon getroffen
  oder gewirkt haben, oder das Blatt die späte Art nicht führt – dann geht der Gegenstand ohne diese Wartezeit.

### Plätze über das Brett

(A1009) Seine Vorgabe vom 05.12.2026:
„in die planung vorrat, nutzung über das gesamte brett ist auch das inventarlimit an verbrauchsgegenständen und an equipement zu berücksichtigen“;
sein Hinweis:
„auch dem weg hin zum vollen inventar zu untersuchen und nicht nur das ergebnis und die handlungen danach“.

Ein Platz im Inventar ist eine Ressource des Bretts wie eine Marke. Jede Entscheidung, die einen Platz füllt oder
hält, rechnet mit ihm. Das betrifft Kauf, Beute, Schatz und Einsatz.
- *Was gilt (Verbund):*
  1. *Zufluss gemessen:* Jedes Beutefenster zählt beim ersten Lesen mit Stücken seine Gegenstände, seine Ausrüstung und
     die Heilung seiner Heilgegenstände (Anteil deiner LP, ohne Mehrheilung). Gelernt wird über alle Läufe in
     `CrucibleSpoilsYield.json`: je `XBMItem`-Zeile, wie oft sie in der Beute lag, und die Zahl der gezählten Fenster.
     Gegenstände, Ausrüstung und Heilung leiten sich beim Lesen aus den Blättern ab (Reiter „Crucible spoils“). Gezählt
     wird, solange die Empfehlung für Schatz und Beute an ist.
     - Erwarteter Zufluss bis zum Endkampf: das Mittel je Fenster mal die Beutefenster bis dorthin. Das sind die Kämpfe
       auf dem kürzesten Weg ohne den Endkampf, `CrucibleRoute.FightsAhead`.
     - *Nur was einen Platz hält (A1011):* Der Zufluss der Beute zählt nur Gegenstände, die einen Platz halten; Augen,
       Sand der Zeit und Reraiser zählen nie als Platz. Wann K8 sie nimmt, regeln die Regeln 3 und 4 unter K8, *Wann,
       einer zur Zeit, in dieser Reihenfolge*, und K15, *Merchant's Eye und Thief's Eye (A908, A1230)* und *Versicherungen ohne
       Gefahr*. Hält K8 sie zurück, um einen Gegenstandsbonus zu wahren, belegen sie einen Platz, den der Laden nicht
       frei hält; Preis: ein Platz zu wenig.
     - *Anfangswert (A1252):* Das Mittel je Fenster gilt gegen 1,24 Gegenstände, 0,72 Ausrüstungsteile und 13 % Heilung
       gehalten, mit dem Gewicht von 20 Fenstern. Das ist das Mittel aus 178 Fenstern in zehn Sitzungen auf drei Brettern
       (05. bis 21.12.2026). Je Sitzung lagen die Gegenstände zwischen 0,8 und 1,4 und die Ausrüstung zwischen 0,6 und
       0,8; ein einzelnes Fenster streut mit 0,74 und 0,45. So hält der Laden auch vor dem ersten gezählten Fenster
       Plätze frei, und ein einzelnes Fenster kippt die Erwartung nicht. Preis: Die Heilung der Beute liegt auf Brett 3
       eher bei 0 bis 8 %, auf dem Ersten Meisterbrett bei 17 bis 20 %; der Anfangswert liegt dazwischen, bis eigene
       Fenster überwiegen.
     - Ohne gelesenen Weg gilt kein Zufluss: Der Laden kauft in alle freien Plätze und zieht vom Heilbedarf des
       schwersten Wegs nur die gehaltene und die gewählte Heilung ab.
     - *Beuterate ohne messbare Wirkung (A1252):* Diebesgewand (+80 %), Diebeshandschuhe (+70 %) und Diebesstiefel
       (+40 %; `XBMItem` 58 bis 60) erhöhen dem Text nach die Beuterate. In 23 Fenstern mit ihnen (im Mittel +58 %) lagen
       2,6 Stücke, in 140 ohne sie 2,5; bei voller Wirkung wären es 4,0. Meist liegen drei Stücke im Fenster (90 von
       140), vier nur in 5 von 163. Der Zufluss trennt deshalb nicht nach der getragenen Beuterate, und die Skala wiegt
       sie mit 0; die übrigen Werte dieser Teile (Schaden, LP, Hast, Ausweichen) zählen weiter. Verworfen: nach der
       Beuterate getrennt zu lernen (teilt die Fenster für einen Unterschied, den es nicht zeigt).
  2. *Laden:*
     - Heilung zählt nur den Bedarf, den die gehaltene, die gewählte und die erwartete Heilung nicht decken.
     - Gegenstände der Skala und der Schritte 3, 5 und 6 kauft er nur in die Plätze, die nach dem erwarteten Zufluss
       frei bleiben, abgerundet auf ganze Gegenstände.
     - Die Schritte 1, 2 und 4 nehmen jeden freien Platz.
     - Die Spur nennt je Laden „crucible slots: …“ mit freien Plätzen, erwartetem Zufluss, gemessenen Fenstern und den
       Plätzen für Käufe.
  3. *K8:* Sind weniger Plätze frei, als die nächste Beute im Mittel bringt, geht im Kampf der kleinste
     Heilgegenstand, der dich nicht überheilt, auch über der Trankschwelle.
     - *Ausnahmen:* der Endkampf, für den keine Beute mehr zählt, und „Sparsamkeit“, solange sie steht.
     - *Sammelleidenschaft* hält K8 dabei nicht: Sie kommt mit zehn gehaltenen Gegenständen zurück, und die nächste
       Beute füllt den Platz erwartbar wieder.
     - *Grund:* Am 30.11.2026 hielt K8 nach Kampf 10 alle zehn für diesen Bonus fest. Das Inventar blieb bis zum
       Endkampf voll, und er warf ab.
  4. *Tausch:* Ist kein Platz der Art frei, misst RSR ein Angebot (Beute, Schatz, Laden) am gehaltenen Stück derselben
     Art, das auf der Skala des Schatzes am wenigsten bringt. Beide werden gegen das übrige Gehaltene gewertet.
     - Nie zum Tausch steht ein zweites Leben, ein Gegenstand mit Reraise, Sand der Zeit oder ein Schutz gegen einen
       Zustand, der dir die Kontrolle nimmt oder dich tötet und den ein noch erreichbarer Kampf setzt (K11, *Noch
       erreichbar*). Das sind die Schritte 1, 2 und 4; Sand der Zeit ist wie ein zweites Leben eine Versicherung gegen
       den Fall. Ebenso nie das Horn der Rückkehr, solange ein Begleiter gefallen ist oder vor dem Endkampf noch ein
       Kampf liegt (*Horn der Rückkehr*, Regel 3), und kein Gegenstand, den die Tabelle der Crucible-Gegenstände nicht
       kennt: Sein Wert ist unbekannt, und ein Abwurf ließe sich nicht zurücknehmen. Ein Schutz gegen
       einen Zustand, den kein erreichbarer Kampf mehr setzt, wirkt nicht mehr und steht wie jedes Stück ohne Wert zum
       Tausch.
     - Bringt das Angebot mehr, nennt die Empfehlung den Grund der Wahl und danach „drop Name when the game asks - it
       brings X against Y“ (X und Y: der Wert des abgeworfenen Stücks und des Angebots auf der Skala). Im Laden steht
       der Kauf als
       letzter Posten der Liste.
     - Ein Angebot ohne Wert auf der Skala (Schaden, Stärkung) tauscht nicht.
     - RSR wirft nichts selbst weg. Die Wahl im Abwurffenster bleibt sein Klick.
  5. *Ausrüstungsplätze:* Ein freier Platz wird nur angenommen, solange kein Fenster des Laufs die Ausrüstung gelistet
     hat. Listet eines zehn von zehn, ist keiner frei, und Ausrüstung kommt nur noch über den Tausch. Das gilt auch für
     den Rückgriff des Schatzes („nothing here adds safety; it does not harm you“).
  6. *Verkauf im Laden:* Im Laden heißt das Stück, das ein Tausch freigibt, „sell Y (+N tokens) first“ statt „drop“.
     - *Nie verkauft*, in keinem Verkaufsweg (Tausch, Vorrat, Verkauf für die Beute, letzter Laden): ein geschütztes
       Stück (Regel 4, *Tausch*); ein Schadens- oder Stärkungsgegenstand (K8 setzt sie im Endkampf ein); im letzten
       Laden ein Teil mit mehr maximaler LP (K10, *Punktephase im letzten Laden*); ein Stück, das im offenen Laden
       gekauft wurde, je Stück gezählt (*Nichts verkaufen, was eben gekauft wurde, und nichts ohne Ertrag*). Nur für
       Marken, nicht für einen Platz, außerdem: keine Ausrüstung, solange Wettrüsten Punkte gibt; kein Gegenstand,
       solange Sammelleidenschaft auf dem Spiel steht oder Sparsamkeit steht. Ob ein Verkauf als Benutzung zählt, ist
       unbelegt; der Preis eines Irrtums wären 750 Punkte gegen wenige Marken. Für einen Platz gilt diese Sperre
       nicht: Ohne Verkauf ginge das Stück beim Abwurf, und ob das als Benutzung zählt, ist ebenso unbelegt.
     - *Erlös und mehrere Tausche (A1013, seine Frage vom 06.12.2026: „was ist mit verkauf von weniger geeigneten
       equipment und verbrauchsgegenständen gegen bessere angebote im shop? wurde das berücksichtigt?“):* Bezahlbar
       ist ein Tausch mit dem Erlös des verkauften Stücks (Preis minus Verkaufspreis); gewertet wird der Gewinn je
       netto ausgegebener Marke. Der Laden tauscht, solange ein Tausch auf der Skala gewinnt, nicht nur einmal je
       Besuch: Jeder Tausch wird gegen das dann Gehaltene neu gewogen. Der Klick verkauft das Stück jeder Tauschzeile, bevor er
       sie kauft (*Ausführung*); der Status nennt das Stück, das zuerst geht (A1011). Jede Empfehlung des Ladens steht mit ihrem Grund in der Spur.
     - *Verkaufbarer Vorrat, mehrere gegen mehrere (A1014; seine Frage vom 06.12.2026:
       „wird bei kauf/verkauf nur je ein gegenstand bewertet? oder werden auch mehrere gegenstände verkauft/gekauft?“):*
       Vor der Wahl bildet der Laden einen Vorrat aus gehaltenen Stücken ohne Nutzen auf dem restlichen Weg, Stück für
       Stück, das mit dem höchsten Verkaufspreis zuerst, jedes gewogen gegen das, was ohne die schon gewählten bleibt
       (zwei gleiche Schutzstücke haben gegeneinander je 0, das zweite bleibt deshalb). Nicht in den Vorrat kommen die
       Stücke unter *Nie verkauft*. Die Wahl der Käufe rechnet mit den Plätzen und dem Erlös des Vorrats. Verkauft
       wird danach nur, was die gewählten Käufe brauchen: je Art so viele Stücke, wie die Käufe Plätze über die freien
       hinaus belegen, dann für fehlende Marken, das teuerste zuerst. Was nur für Marken nicht gehen darf (*Nie
       verkauft*), zählt mit seinem Erlös auch nicht in die Marken der Wahl. Der Klick verkauft zuerst (*Ausführung*);
       danach wiegt der Laden neu.
       - *Kaufwahl auf der Skala (A1253):* Welche Angebote und welche Verkäufe von Stücken mit Wert zusammen am meisten
         bringen, bestimmt eine Suche mit Verzweigen und Begrenzen. Startpunkt ist die beste schrittweise Wahl (je Schritt
         das Angebot mit dem höchsten Wert je Marke, von jedem ersten Angebot aus), sie kann also nie schlechter werden.
         Jeder Zweig wiegt die übrigen Angebote gegen das neu, was er schon gewählt hat; er endet, wenn auch die restlichen
         Marken zum besten Kurs die beste Wahl nicht mehr übertreffen. Ein verkauftes Stück zählt mit seinem Wert als
         Verlust, mit seinem Preis als Marken und mit seinem Platz; verkaufbar ist, was der Tausch verkaufen darf (*Nie
         verkauft*), und was nur für einen Platz gehen darf, bringt der Suche keine Marken. Käufe und behaltene
         Gegenstände füllen nie mehr Plätze, als die Beute frei lässt oder vor dem Kauf belegt waren.
         - *Messung* (Simulation über die Angebote und Marken seiner 178 Ladenansichten vom 14. bis 22.12.2026, Werte und
           gehaltene Stücke zufällig gesetzt): Schrittweise Wahl mit anschließendem Tausch verfehlt die beste Kombination
           in 41 % der Fälle, im Mittel um 6 %, im 95. Hundertstel um 40 % des Gewinns; die Käufe allein in 13 %. Die
           Suche findet sie immer. Sie braucht im Median 78 Wägungen, in 95 % der Fälle höchstens 665. Eine
           Neuberechnung mit rund 80 Wägungen dauerte in der Spur 1 ms.
         - *Der Klick führt die Wahl ganz aus:* Verkauft sie ein Stück, sind ihre Käufe Tauschzeilen des Klicks („Nichts
           verkaufen, was eben gekauft wurde …“). Der Verkauf macht einen Platz frei, und die danach neu gerechnete Liste
           hält ihn für die Beute zurück oder nennt einen weiteren Verkauf dafür; ohne diese Bindung wäre das Stück fort
           und nichts gekauft.
         - *Was dieselbe Rechnung schon kauft, verkauft sie nicht:* Ein Teil der Punktephase steht für die Suche nicht zum
           Verkauf. Sonst nennt die Liste dasselbe Stück als Kauf und als Verkauf, und der Klick bleibt daran stehen.
         - *Grenze:* 2.000 Wägungen (99 % der Fälle, [Schätzung: rund 25 ms, einmal je Kauf]); danach gilt die beste bis
           dahin gefundene Wahl, und die Spur nennt es.
         - *Annahme:* Je mehr gehalten wird, desto weniger bringt ein weiteres Stück. Wo zwei Stücke einander brauchen
           (Seelenserum und purpurnes Band), kann die Begrenzung einen Zweig zu früh beenden; dann bleibt die
           schrittweise Wahl.
       - *Optionen:* (0) belassen; (A) nur der Vorrat und danach einzelne Tausche; (B) die Suche über Käufe und Verkäufe
         zusammen; (C) auch Stücke mit Wert mitwägen. Gewählt B mit dem Vorrat davor: Stücke ohne Nutzen kosten nichts
         und müssen nicht gesucht werden. C geht darin auf. Der „Tausch mehrere gegen eins“ (A1015) läuft danach weiter,
         für die Käufe außerhalb der Skala.
       - *SWOT:* Stärke: teure Angebote werden erreichbar (zwei Teile ohne Nutzen für einen Meisterschild),
         Plätze für mehrere Käufe frei. Schwäche: je Verkauf eine Rückfrage des Spiels, die du bestätigst. Chance: Der Erlös deckt die Heilung, die der
         Laden sonst nicht bezahlen konnte. Bedrohung: ein Stück, dessen Nutzen die Skala nicht zählt (Tempo jenseits
         der Auto-Angriffe), geht. Gemildert: Die Empfehlung nennt jedes Stück mit Grund.
       - *Falsifikation, ausgeliefert und nichts ändert sich?* Wenn nichts im Vorrat ist (alles hat Wert) oder die Käufe
         ohne ihn passen, verkauft er nichts – richtig so. Messweg: die Zeile „crucible shop: sell … (+… tokens) - …“
         mit dem Grund „pays for the purchases“.
     - *Tausch mehrere gegen eins (A1015; sein Auftrag vom 06.12.2026:
       „auch die bewusste grenze im vollen loop lösen. nur nicht ändern, wenn es weder bei sicherheit, bei geschwindigkeit oder punktestand keine weiteren verbesserungen mehr gibt“):*
       Angebot und gehaltenes Stück stehen auf derselben Skala (Anteil deiner LP über das restliche Brett, samt Tempo,
       soweit es deine Last senkt, A830); Marken sind auf dieser Skala kein Wert, nur die Bedingung; ausgegeben wird
       wie bei jedem Kauf nur der Überschuss über die Reserve für Talerregen (K15, „Haushalt bis zum Endkampf“, Regel
       2). Es gilt: Reichen die Marken für ein Angebot nicht, oder ist kein Platz seiner Art frei, verkauft der Tausch
       so viele gehaltene Stücke außer denen unter *Nie verkauft*, wie Platz und Preis verlangen – bei vollem Platz
       das Stück der Art mit dem kleinsten Wert, dann für Marken die mit dem kleinsten Wert je Marke –, jedes gewogen
       gegen den Rest ohne die schon gewählten. Er kauft nur, wenn das Angebot gegen das danach Gehaltene mehr bringt
       als die verkauften Stücke zusammen; von allen Tauschen der mit dem größten Gewinn je netto ausgegebener Marke,
       dann neu gewogen.
       - *Mit dem Vorrat (A1014):* Die Stücke des Vorrats stehen beim Tausch schon außerhalb des Gehaltenen; ein
         Tausch kann deshalb in einen Platz kaufen, den erst ein Stück des Vorrats freigibt, und die Plätze, die
         Tausche belegen oder freigeben, zählen beim Verkauf aus dem Vorrat mit, damit kein Kauf ohne Platz bleibt.
       - *Verbesserung:* Sicherheit – zwei schwache Schutzteile für ein starkes, das erst ihr gemeinsamer Erlös
         bezahlt; Tempo, soweit die Skala es zählt; Punkte bleiben geschützt (*Nie verkauft*).
       - *SWOT:* Stärke: Sicherheit steigt, wo sonst nur ein Stück wiche. Schwäche: je Verkauf eine Rückfrage. Chance:
         teure starke Teile werden erreichbar. Bedrohung: Der Wert eines Stücks, den die Skala nicht wiegt, geht
         verloren („Wirkungen außerhalb der Skala“).
       - *Gegenthese:* Einzeln gewogen, unterschätzt die Summe den gemeinsamen Wert zweier Stücke, die zusammen
         wirken. Widerlegt durch das Wiegen gegen den Rest ohne die schon gewählten: Das zweite trägt den Wert, den
         das erste nicht mehr deckt. Zweite Gegenthese: Die Last des Bretts hängt an der gehaltenen Ausrüstung und
         wäre nach dem Verkauf eine andere. Teilweise widerlegt: Die absolute Last ändert der Verkauf nicht, sie ist
         auf dich ohne Ausrüstung zurückgerechnet (`LoadOf`). Ihr Anteil an deinen LP steigt aber, wenn das verkaufte
         Teil maximale LP trägt (Fall A1061, Rundschild); der Tausch wiegt deshalb mit den LP nach dem Verkauf.
       - *Falsifikation, ausgeliefert und nichts ändert sich?* Wenn kein Angebot mehr bringt als die Summe, tauscht er
         nicht – richtig so. Messweg: die Zeile „crucible shop: … for … - …“, deren Grund den Verkauf nennt
         („… sell … (+… tokens) first - …“, dann „they bring“ oder „it brings“ mit den Anteilen).
     - *Punktephase bei vollen Ausrüstungsplätzen (A1013):* Die Punktephase (K10, *Punktephase im letzten Laden*)
       tauscht ein Teil ohne Nutzen auf dem restlichen Weg (Skala 0, kein geschütztes Stück) gegen eines mit mehr
       maximaler LP, wenn die Punkte der Differenz (gelernte Punkte je LP × deine maximalen LP × Unterschied der
       Anteile), solange Geizhals steht, über dessen Punkten liegen (500) und die Marken samt Erlös reichen.
       Wettrüsten bleibt dabei erhalten, die Zahl der Teile ändert sich nicht.
     - *Schutzgegenstände beim Verkauf (A1012):* Auf der Sicherheitsskala ist ein Schutz null wert, wenn deine LP und
       die gehaltene Heilung den schwersten Weg tragen; der Verkaufsrat nennt ihn nur, wenn sonst die Beute keinen Platz
       hat – die Alternative ist die Abwurffrage des Spiels, und die Marken zählen im letzten Laden für Punkte (K10,
       *Punktephase im letzten Laden*). Dass K8 einen solchen Schutz im Endkampf doch nimmt (das Grimoire der
       Unantastbarkeit in Lauf 2 vom 05.12.2026, „Zwei Läufe auf Brett 3“), folgt daraus, dass ohne Gegenstandsbonus auf
       dem Spiel dort jeder wirkende Gegenstand geht.
     - *Verkauf für die Beute:* Verkauft werden außerdem Stücke ohne Nutzen auf dem restlichen Weg, wenn der erwartete
       Zufluss bis zum Endkampf mehr Plätze verlangt, als frei sind (je Art, nach Regel 1, *Zufluss gemessen*):
       - *Ohne Nutzen* heißt: Die Skala gibt dem Stück gegen das übrige Gehaltene keinen Wert, und es steht nicht
         unter *Nie verkauft*.
       - *Höchstens so viele*, wie der Zufluss Plätze verlangt, zuerst das mit dem höchsten Verkaufspreis.
     - *Im letzten Laden und durch RSR selbst (A1027; seine Frage vom 06.12.2026:
       „ob du jetzt überflüssige hörner im laden vor dem endgegner endlich selbst verkaufst?, da danach nix mehr zum wiederbeleben ist. also wenn vor dem kampf alle begleiter leben“;
       Einordnung: Hinweis zur Mechanik und Vorschlag):*
       - *Regel:* Im letzten Laden (kein Kampf mehr vor dem Endkampf) verkauft die Liste jedes Stück ohne Nutzen aus
         dem Vorrat, das für Marken gehen darf, auch ohne Kauf – eines, das im Endkampf wirken kann, nur für
         Talerregen (*Nichts verkaufen, was eben gekauft wurde, und nichts ohne Ertrag*). Ausgenommen sind die Stücke
         unter *Nie verkauft*.
         - Gilt auch, während Geizhals steht: Ein Verkauf gibt keine Marke aus.
         - Im Endkampf wirken auch die Grimoires der Zauberschmiede und des Stahlstachels (A1697): RSR nimmt sie dort, wo sie
           deinen Schaden heben (K8, „Zauberbücher“). Ohne sie in der Reihe der wirkenden Stücke verkaufte der letzte Laden,
           was der Endkampf eine Minute später gebraucht hätte.
       - *Ausführung („Sell and buy“, sobald die Liste verkauft, sonst „Buy“):*
         - Zuerst die Verkäufe der Liste: der Vorrat, die Stücke eines Tauschs und die für die Beute.
         - Je Stück sucht RSR seinen Platz: beim Gegenstand im Inventar des Bretts, bei der Ausrüstung in der Liste
           des Ladens. Dann sendet RSR den Rückruf.
         - Nennt die Rückfrage des Spiels das Stück nicht oder ein anderes, hält RSR an und sagt es dir.
         - Nach deinem „Ja“ prüft RSR, dass das Stück fehlt. Fehlt es nach einem GCD nicht, hält RSR an.
         - Danach kauft RSR die Käufe der Liste.
       - *Befund:* Im letzten Laden schützt RSR das Horn nicht mehr, sobald kein Begleiter liegt. Zum Verkauf riet der
         Laden aber nur, wenn ein Kauf seinen Platz oder seine Marken brauchte. Ohne Kauf blieb es liegen, ebenso
         jedes andere Stück ohne Nutzen. Verkauft hat RSR nie selbst; „Buy“ hielt bei einem nötigen Verkauf an und bat
         dich darum.
       - *Grundlagen:*
         - Daedalus be2e210 (06.12.2026, Werkzeugquelle, Aufzeichnung vom 04.11.2026): Der Laden verkauft den
           Gegenstand in Platz k über den Rückruf [3, k] und die Ausrüstung in Platz k über [4, k]. Das Spiel fragt
           jedes Mal „Sell the … for N territory tokens?“.
         - Blatt `XBMScoreBonus` (xivapi v2, englisch und deutsch): Sparsamkeit verlangt,
           „ohne ein Bändigerutensil zu benutzen“; Sammelleidenschaft zehn gehaltene Gegenstände am Ende; Talerregen
           mindestens 2.000 Marken am Ende.
         - Nach dem letzten Laden wirkt ein Stück nur noch im Endkampf. Das Horn wirkt dort nicht: Es ist nur zwischen
           Kämpfen auf dem Brett einsetzbar, und nach dem Endkampf endet der Lauf.
       - *Optionen:*
         - (0) belassen.
         - (A) Im letzten Laden auch ohne Kauf zum Verkauf raten; verkaufen musst du weiter von Hand.
         - (B) A, und „Buy“ verkauft zuerst selbst, was die Liste verkaufen will, Stück für Stück, dann kauft es.
         - (C) B ohne Klick, sobald der Laden offen ist.
         - (D) nur das Horn.
       - *SWOT und Wahl:*
         - (A) trägt den Befund, kostet aber je Stück einen Handgriff: Am 05.12. musste er den Opferring selbst
           verkaufen, und das Horn blieb liegen.
         - (B) gewählt: Ein Klick verkauft und kauft. Die Rückfrage des Spiels bleibt bei dir. Schwäche: Der Platz k
           der Ausrüstung ist nur aus Daedalus belegt. Abgefangen: RSR liest die Rückfrage und hält an, wenn sie ein
           anderes Stück nennt (A1251). Verglichen wird der Name des Stücks aus `XBMItem` in der Sprache des Clients,
           nicht der Satz. Es zählt der längste Name aus dem Blatt, der in der Rückfrage steht: Im deutschen Client
           steckt Bestien-Heiltrank I in Bestien-Heiltrank II, Bestien-Ausdauermittel in Ungezähmte
           Bestien-Ausdauermittel, bei 28 Paaren insgesamt. Belegt im deutschen Client: 33 von 33 Verkäufen gingen durch,
           keiner hielt an der Rückfrage an (Spur vom 14.12. bis 22.12.2026).
         - (C) verkauft ohne deinen Wunsch und widerspricht dem Grundsatz des Ladens, nur auf Klick zu handeln (K10,
           *Laden, gebaut (A569)*, *Verworfen* (a) und (b)).
         - (D) verengt den Fall: Jedes Stück ohne Nutzen ist im letzten Laden gleich überflüssig (Universell zuerst).
       - *Gegenthese:* „Ein Verkauf ohne Kauf bringt keine Punkte.“ Er kostet keine, solange Sparsamkeit und
         Sammelleidenschaft ausgenommen sind und das Stück im Endkampf nicht wirken kann. Für ein Stück, das dort
         wirkt, hält die Gegenthese, solange die Marken Talerregen nicht erreichen (*Nichts verkaufen, was eben
         gekauft wurde, und nichts ohne Ertrag*).
       - *Falsifikation, ausgeliefert und nichts ändert sich?*
         - Steht Sparsamkeit noch, bleibt ein Gegenstand liegen; die Zeile nennt den Grund.
         - Drückst du „Sell and buy“ nicht, verkauft RSR nichts.
         - Kein Defekt? Widerlegt: Das Horn blieb liegen.
       - *Tragende Annahme:* Rückruf und Platz nach Daedalus. Messweg: die Spurzeilen „crucible shop: selling …“ und
         „sold …“ (Vorhersage `crucible-sale-confirmed`).
     - *Nichts verkaufen, was eben gekauft wurde, und nichts ohne Ertrag* (A1061; seine Rüge vom 13.12.2026: „Und du
       hast im Laden Dinge gekauft, die du danach wieder verkauft hast. Das ist blödsinn“; Einordnung: Rüge, Defekt):
       - *Regel:*
         - „Sell and buy“ sendet nach einem bestätigten Kauf die nächste Zeile erst im nächsten Frame, nach der neuen
           Rechnung. Empfiehlt die Liste die Zeile dann nicht mehr, lässt RSR sie aus, schreibt
           „crucible shop: row N left out - …“ und kauft die nächste. Ausgenommen ist eine Tauschzeile des Klicks: Ihr
           Stück ging vor den Käufen, und die Liste, mit dem freien Platz neu gerechnet, kann ihn anders füllen; ohne
           sie wäre es verkauft und nichts gekauft. Tauschzeilen kauft RSR zuerst, vor den übrigen, und sobald ein Platz
           ihrer Art frei ist auch dann, wenn die neue Liste weitere Verkäufe nennt; ohne freien Platz hält der Klick an,
           weil das Spiel sonst fragt, was dafür weichen soll.
         - Was im offenen Laden gekauft wurde, je Stück gezählt, steht in keinem Verkaufsweg (*Nie verkauft*). Ein
           älteres Stück desselben Gegenstands bleibt verkäuflich.
         - Im letzten Laden geht ohne Kauf weiter, was im Endkampf nicht wirken kann. Ein Stück, das dort wirken kann,
           geht nur, solange die Marken am Ende ohne es Talerregen verfehlen und mit den Verkäufen erreichen – das am
           besten bezahlte zuerst, bis es reicht; sonst keines.
       - *Befund (Spur 13.12.2026, alle sechs Verkäufe der drei Läufe auf Brett 3):*
         - Lauf 2, letzter Laden, 17:27: Die Liste nannte Bestien-Antiparalyse-Serum II, Rundschild (Punkte),
           Bestien-Heiltranksammlung („~2 % of the ~52 % your healing leaves“), Bestien-Heiltrank III und Verdrehtes
           Stirnband. Nach dem Rundschild maß RSR den schwersten Kampf mit 27 statt 28 % deiner LP, und die neu
           gerechnete Liste ließ die Sammlung fallen. „Sell and buy“ klickte sie trotzdem: Es arbeitete die beim Klick
           gemerkte Liste ab und sandte die nächste Zeile im selben Frame, in dem es den vorigen Kauf bestätigte, also
           vor der neuen Rechnung. Eine Millisekunde nach dem Kauf riet die Liste zum Verkauf
           („the last shop before the final fight: it does nothing after it“), und das Stirnband wartete darauf: 210
           Marken bezahlt, 189 zurück, zwei Rückfragen mehr.
         - Lauf 3: Bestien-Heiltrank III im ersten Laden für 250 Marken gekauft (heilt ~36 %, schwerster Kampf 62 %).
           Im letzten Laden senkte die Engelsrobe den Bedarf des schwersten Wegs von 100 auf 86 %; danach galt der
           Trank als ohne Nutzen und ging für 113 Marken. Talerregen stand nicht auf dem Spiel
           („1629 tokens and 0 to come“), gekauft wurde danach nichts: Die Marken brachten nichts, und der Endkampf
           verlor einen Trank, den K8 unter der Trankschwelle getrunken hätte, wäre er schwerer ausgefallen als
           gemessen.
         - Die übrigen vier Verkäufe waren Beute: Bestien-Antiblind-Serum II zweimal, Bestien-Blitzresistenzmittel I,
           Horn der Rückkehr. Sie konnten im Endkampf nicht wirken (kein Kampf des Bretts setzt ihren Zustand; das
           Horn wirkt nur zwischen Kämpfen). Lauf 1 verkaufte das Serum für den Platz der Beute; die drei im letzten
           Laden brachten Marken, die nichts mehr kauften. Gekauftes wurde also zweimal verkauft, einmal im selben
           Laden.
       - *Ursachen:*
         1. Die Kaufschleife prüfte eine Zeile nur am Verkauft-Merker, nicht daran, ob die Liste sie mit dem Bestand nach
            den vorigen Käufen noch empfiehlt.
         2. Ein Kauf mit Randwert fällt schon bei kleinen Verschiebungen der Messung auf null; hier rechnete die Liste die
            Lasten des Rundschilds noch als Anteil an den alten LP. Welche Verschiebung es ist, ist gleich: Ursache 1 lässt
            jede durch.
         3. Der Verkauf im letzten Laden (A1027) verkaufte jedes Stück ohne Nutzen, auch wenn die Marken weder einen Kauf
            noch Talerregen tragen. Für ein Stück, das im Endkampf wirken kann, bringt der Verkauf dann nichts und nimmt
            die Reserve gegen einen Endkampf, der schwerer ausfällt als der schwerste gemessene.
         4. Kein Verkaufsweg – Vorrat, Tausch, Platz für die Beute – kannte, was im selben Laden gekauft wurde.
       - *Optionen:*
         - (0) belassen.
         - (A) „Sell and buy“ kauft eine Zeile nur, solange die mit dem Bestand nach den vorigen Käufen neu gerechnete
           Liste sie empfiehlt; nach jedem bestätigten Kauf wartet es auf diese Rechnung.
         - (B) A, und ein im offenen Laden gekauftes Stück steht in keinem Verkaufsweg: weder im Vorrat noch als Tausch
           noch für die Beute.
         - (C) B, und im letzten Laden geht ohne Kauf ein Stück, das im Endkampf wirken kann (Heil-, Schutz- und
           Auto-Trank-Gegenstände, Ausrüstung), nur, solange seine Marken Talerregen am Ende erreichen.
         - (D) Die Skala rechnet den LP-Gewinn eines Stücks als Senkung der Lastanteile, damit die Liste in sich stimmt.
         - (E) Beim Klick alle Käufe gemeinsam gegen den Endbestand wägen und danach nicht mehr prüfen.
       - *SWOT:*
         - (0): Schwäche: Marken und Rückfragen für nichts. Bedrohung: Ein Trank fehlt im Endkampf.
         - (A): Stärke: Gekauft wird nur, was der Bestand nach den vorigen Käufen noch braucht, gleich welche Messung sich
           verschiebt. Schwäche: Die Liste im Fenster kann länger sein, als gekauft wird; die Spur nennt jede ausgelassene
           Zeile mit Grund. Bedrohung: Eine Zeile mit Randwert fällt aus, die bei anderer Reihenfolge gekauft worden wäre;
           Preis höchstens ihr Randwert.
         - (B): Stärke: Was der Laden eben kaufte, verkauft er im selben Besuch nicht, auch nicht für Platz oder Marken
           eines späteren Kaufs – sonst war der frühere Kauf der Fehler, und (A) verhindert den späteren. Schwäche: Wird
           ein gekauftes Stück durch einen späteren Kauf wertlos, bleibt es liegen; Preis höchstens sein Verkaufspreis.
         - (C): Stärke: Ein Verkauf, dessen Marken nichts tragen, unterbleibt; die Reserve bleibt. Was im Endkampf nicht
           wirken kann, geht weiter wie in A1027 – das war der Fall seiner Frage zum Horn. Schwäche: Ein Platz bleibt
           belegt, den nach dem letzten Laden nichts mehr braucht – ohne Preis.
         - (D): Stärke: Die Liste stimmt in sich. Schwäche: neue Rechnung für ein bis zwei Prozent, und ob die LP beim
           Anlegen mitsteigen, ist unbelegt; (A) fängt die Folge ohnehin ab. Verworfen: neue Mechanik ohne Anforderung,
           die (A) schon trägt.
         - (E): Jede Verschiebung nach dem Klick bliebe unbeachtet; das ist Ursache 1 in anderer Form. Verworfen.
       - *Wahl:* (C) mit (A) und (B).
       - *Gegenthesen:*
         - „Ein Stück ohne Nutzen für Marken zu verkaufen, ist nie falsch.“ Widerlegt für den Fall ohne Verwendung: Nach
           dem letzten Laden zählen Marken nur für Talerregen. Ohne ihn ist der Erlös null, der Trank aber im Endkampf
           einsetzbar.
         - „Ein Trank aus einem früheren Laden, der jetzt einen Kauf bezahlt, ist auch gekauft und verkauft.“ Bleibt
           erlaubt: Der Bedarf hat sich geändert, und der Erlös kauft, was die Skala höher wiegt; die Spur nennt beide
           Seiten. Preis: der Unterschied von Kauf- zu Verkaufspreis.
       - *Falsifikation:*
         - *Kein Defekt:* widerlegt, zwei Fälle in einer Sitzung.
         - *Option falsch:* (A) lässt eine Zeile aus, die nur kurz aus der Liste fällt, weil eine Messung im Laden
           schwankt. Die Liste wird nur bei geändertem Schlüssel neu gerechnet (Marken, gekaufte Zeilen, Bestand, Brett,
           Lasten); im Laden ändern sich die Lasten nicht. Preis: ein Kauf mit Randwert.
         - *Ausgeliefert, und nichts ändert sich – warum?* Wenn der Bestand im Frame der Bestätigung noch alt wäre,
           rechnete die Liste mit ihm. Die Spur vom 13.12. zeigt den neuen Bestand im selben Frame („5 item slot(s) free“
           nach dem Kauf, der Verkaufsrat zur gekauften Sammlung eine Millisekunde danach).
       - *Vorhersage:* `crucible-shop-left-out-line-form` (Form der Zeile) und `crucible-last-shop-sale-reason` (jeder
         Verkauf im letzten Laden ohne Kauf nennt seinen Grund: wirkt nicht im Endkampf oder erreicht Talerregen).
         Dass kein im selben Laden gekauftes Stück verkauft wird, prüft keine Zeilenform; gemessen wird es je
         „crucible shop: sold X“ daran, dass kein „bought row“ desselben Stücks im selben Laden davor steht. *Gemessen*
         an der Spur vom 14. bis 22.12.2026: 50 Läden mit Handel, 33 Verkäufe, davon 8 nach einem Kauf im selben
         Laden, keiner davon ein dort gekauftes Stück (A1256).
     - *Gegenthese zum Verkauf:* Ein Teil ohne Wert auf der Skala kann im Endkampf doch nützen (Block, Blink, Tempo).
       Teilweise widerlegt: Die Skala wiegt das Tempo, soweit es deine Last senkt (A830); Block, Aufsaugen und Status
       nach einem Ereignis wiegt sie ebenfalls (A1017, „Wirkungen außerhalb der Skala“); was sie nicht wiegt, nennt
       die Empfehlung („not weighed“). Preis: ein ungewogener Nutzen des verkauften Teils.
     - *SWOT des Verkaufs:* Stärke: mehr Schutz oder Punkte für dieselben Marken. Schwäche: Jeder Tausch kostet
       eine Rückfrage mehr. Chance: Teure Teile werden erreichbar. Bedrohung: Verkauft, aber nicht gekauft; dann fehlt
       das Stück. Gemildert: Der Klick führt Verkauf und Tauschkauf zusammen aus („Nichts verkaufen, was eben gekauft
       wurde …“), und die Empfehlung nennt beides in einer Zeile.
- *Mechanik (belegt):* Zehn Plätze für Gegenstände (`InstanceContentCrucibleOfTheUnbroken.Inventory`), zehn für
  Ausrüstung. Ist ein Platz der Art belegt, fragt das Spiel beim Nehmen, wovon du dich trennst, und nennt dabei alles
  Gehaltene. Ein Beispiel ist das Fenster `XBMContentsItemDispose` in seiner Spur vom 03.12.2026, 20:39:
  „Mehr Bestienausrüstung kannst du nicht tragen. Um den Lichtmantel an dich zu nehmen, musst du dich zuerst von einem anderen Stück Bestienausrüstung trennen.“
  Es listet ab Wert 6 je fünf Werte, `XBMItem`-Zeile an 9 + 5·k und Name an 10 + 5·k. Gegenstände warf er am
  30.11.2026 ebenso weg. Weggeworfenes ist verloren. Beute gibt es nach jedem Kampf, nach dem Endkampf ohne Wert.
  Sammelleidenschaft (zehn Gegenstände) und zehn Ausrüstungsteile zählen erst am Ende.
- *Ausrüstung ohne Vorbehalt:*
  - Ein gekauftes Stück schützt, solange du es hältst. Wird es später gegen ein besseres getauscht, hat es bis dahin
    gewirkt.
  - Ein Gegenstand dagegen bringt erst beim Einsatz etwas. Weggeworfen hat er nichts gebracht.
  - Vorbehaltene Ausrüstungsplätze kosteten deshalb Schutz in den Kämpfen bis zum Tausch, ohne etwas zu sichern; der
    Tausch hält die besten zehn.
  - Die Schatzausrüstung seiner Spur wog 0 bis 41 %, im Median 4 % (45 Entnahmen). Ein frühes Stück aus dem Laden
    wirkt dagegen über alle restlichen Kämpfe.
- *Fehlerbild (seine Rüge vom 05.12.2026):*
  „und du hast nicht bemerkt, dass in crucible zu viele dinge gekauft wurden, obwohl kein platz mehr vorhanden war und ich weniger teure dinge entsorgen musste?“
- *Weg zum vollen Inventar (seine Spur, Brett 2, 30.11.2026, Build c0f197cfa):*
  1. *Erster Laden nach Kampf 7:* Drei Gegenstände gehalten, 1.200 Marken. RSR empfahl, und er kaufte über „Buy“:
     Todesrüstung, Bestien-Heiltrank II, Bestien-Heiltrank I, Grimoire der Unantastbarkeit und Stahlrüstung. Danach
     hielt er sechs Gegenstände, 20 Marken blieben.
  2. *Beute nach Kampf 8 und Kampf 10:* je zwei Gegenstände ohne Kauf (Bestien-Heiltrank I und III, Bestien-Feder,
     Bestien-Heiltrank II). Danach hielt er zehn von zehn. K8 setzte in diesen Kämpfen nichts ein: Die
     Schutzgegenstände warteten auf schwerere Kämpfe, und die Heilung lag unter dem Bedarf des Wegs.
  3. *Beute nach Kampf 11:* RSR riet, die Bestien-Heiltranksammlung liegen zu lassen („no free item slot“). Er warf
     ein Grimoire der Unantastbarkeit weg (140 Marken) und nahm sie.
  4. *Laden vor dem Endkampf:* 1.074 Marken. Bestien-Heiltrank III (250) und die Bestien-Heiltranksammlung (210)
     standen im Angebot, aber kein Platz war frei. RSR empfahl nur den Genji-Schild.
  5. *Endkampf:* Vier Heilgegenstände gingen nur noch, um die LP für die Wertung von 94 bis 99 % auf voll zu bringen.

  Brett 2 am 02.12.2026 lief ebenso: Drei Gegenstände wurden im ersten Laden gekauft, nach Kampf 10 hielt er zehn.
  Dort machte K8 mit zwei Bestien-Pulvern I Platz, aus dem Überschuss über den Bedarf (A664).

  Am 03.12.2026 (Brett 3, 20:39 bis 20:40) hielt er zehn Ausrüstungsteile. Der Schatz empfahl in einem Lauf mit
  Diebesmesser viermal Ausrüstung, und „Take“ nahm sie. Jedes Mal fragte das Spiel nach einem Abwurf, und es fielen
  Opferring (das zweite Leben), Diebesstiefel, Diebeshandschuhe und ein weiteres Stück weg.
- *Messung, Umfang:* alle 63 Beutefenster, 66 Kampfübergänge und 50 Schatzentnahmen der Spur vom 29.11. bis 03.12.2026
  (fünf Sitzungen, Builds 9e353a3c7, c0f197cfa, 46f6a67ea); ein Lauf endet am Endkampf oder Brettwechsel.
  - Je Beutefenster kamen im Mittel 1,78 Gegenstände (0 bis 3) und 0,89 Ausrüstungsteile.
  - Je Kampfschritt kamen netto 1,44 Gegenstände ohne Kauf (Beute und Schatz, abzüglich der sofort verbrauchten Augen
    und Sanduhren). Den Nenner nennt die Messung nicht: 76 / 1,44 ergibt rund 53 Schritte, weniger als die 66
    Kampfübergänge; welche gezählt sind, ist unbelegt.
  - Von den 76 so zugeflossenen Gegenständen heilten 43: Bestien-Heiltrank I bis III, Bestien-Pulver I bis III und die
    Bestien-Heiltranksammlung.
  - Voll waren die Gegenstände in zwei Läufen (30.11. und 02.12.), die Ausrüstung in zwei (30.11. vor dem Endkampf,
    03.12.). Bei den Gegenständen warf er einmal ab, bei der Ausrüstung viermal.
  - Angebotslisten mit Heilgegenstand: 81 von 131 verschiedenen.
- *Ursachen (Fall A1009):*
  1. *Kauf ohne Zufluss:* Der Laden rechnete mit den freien Plätzen und mit dem Heilbedarf des Wegs abzüglich der
     gehaltenen Heilung. Den Zufluss aus der Beute der anstehenden Kämpfe kannte keine Rechnung. So kaufte er Plätze
     voll, die die Beute kostenlos füllte, und Heilung, die die Beute kostenlos brachte.
  2. *Kein Tausch:* Beute, Schatz und Laden kannten bei vollem Inventar nur „kein Platz“.
  3. *Ein angenommener freier Ausrüstungsplatz:* `ReadHoldings` setzte die Ausrüstungsplätze auf „gehalten plus eins“,
     sobald sie nicht über dem Gehaltenen lagen. Gedacht war das vor dem ersten Fenster, das die Ausrüstung listet (so
     sein Kommentar im Code). Es galt aber auch, wenn ein Fenster zehn von zehn listete. So empfahl der Schatz am
     03.12.2026 Ausrüstung bei vollen Plätzen.
  4. *Einsatz ohne Platzpreis:* K8 hielt Gegenstände für spätere Kämpfe, als koste ein Platz nichts.
- *Optionen:*
  - (0) *Nullvariante:* Er wirft von Hand ab. Das ist das Fehlerbild.
  - (1) *Tausch am vollen Inventar:* in Beute, Schatz und Laden.
  - (2) *Zufluss im Plan:* Der Laden hält die Plätze frei, die die Beute bis zum Endkampf erwartbar füllt, und zieht
    ihre erwartete Heilung vom Bedarf ab.
  - (3) *Kauf auf den nächsten Laden verschieben:* Bedarf nur bis dorthin.
  - (4) *K8 schafft Platz:* Droht die nächste Beute nicht zu passen, geht der kleinste Heilgegenstand, der nicht
    überheilt.
  - (5) *RSR wirft selbst ab.*
  - (6) *Verkauf im Laden* (seine Frage vom 05.12.2026:
    „kann man in den läden auf den brettern equipment, welches voraussichtlich keinen nutzen bringt, abgeben?“). Ja:
    Das Blatt `XBMItem` führt je Stück einen Verkaufspreis (`SellPrice`, xivapi v2 am 05.12.2026: Lichtmantel 190,
    Sand der Zeit 315 Marken). Daedalus b32005d verkauft im Laden mit den Rückrufen [3, k] (Gegenstand auf Platz k)
    und [4, k] (Ausrüstung auf Platz k). Das Spiel fragt dabei nach. Der Erlös steht je Stück im Blatt und ist kein
    fester Anteil des Kaufpreises: Bestien-Heiltrank III 113 von 250 Marken, Bestien-Heiltranksammlung 189 von 210
    (`XBMItem` 78 und 140, `SellPrice`, xivapi v2 am 17.12.2026).
  - (7) *Verbund:* (1), (2), (4) und (6) zusammen, dazu die Berichtigung der Ausrüstungsplätze.
  - *Rückbau:* Jeder Teil hängt an der Einstellung des Ladens oder des Schatzes, beide ab Werk an.
- *Abwägung im Kampf:*
  - *(1) Tausch:*
    - *Stärke:* Der bessere Gegenstand bleibt, und das Spiel fragt ohnehin, wovon du dich trennst.
    - *Schwäche:* Allein lässt er den Weg falsch: Marken stecken schon in dem, was wegfällt.
    - *Bedrohung:* Schaden und Heilung lassen sich auf einer Skala der Sicherheit nicht gegeneinander wiegen.
  - *(2) Zufluss im Plan:*
    - *Stärke:* Früh wird weniger gekauft. Marken und Plätze bleiben für den letzten Laden vor dem Endkampf. Dort ist
      kein Zufluss mehr zu erwarten, der Vorbehalt ist null, und der Bestand ist bekannt.
    - *Chance:* Der Zufluss ist gemessen und groß. Mehr als die Hälfte heilt [Schätzung: im Mittel etwa ein Viertel
      deiner LP je Kampf, aus den Werten der Tränke], und ein Kampf kostete dich in diesen Läufen 17 bis 43 %.
    - *Schwäche:* Der Zufluss ist eine Erwartung. Bringt die Beute weniger Heilung, fehlt sie bis zum nächsten Laden.
    - *Bedrohung:* Ein Brett ohne weiteren Laden. 38 % der verschiedenen Angebotslisten vom 29.11. bis 03.12.2026
      führten keinen Heilgegenstand; je Laden waren es 27 % (K10, *Weg*, *Laden vor dem Endkampf*). Eine Liste entsteht
      bei jedem
      Neuaufbau des Fensters, ein Laden einmal je Besuch; die Rast rechnet mit den Läden, weil je Besuch eine Wahl
      fällt.
  - *(3) Verschieben:* Ein Laden ohne Heilgegenstand lässt dich ohne. Das ist schlechter als (2), verworfen.
  - *(4) K8 schafft Platz:*
    - *Stärke:* Ein Trank, der nicht überheilt, heilt früh, was er spät heilt (A664). Der Platz wird ohne Verlust
      frei, und die LP tragen in den nächsten Kampf.
    - *Schwäche:* Der Trank fehlt als Reserve für eine Spitze im späteren Kampf. Die LP liegen dafür schon höher.
  - *(5) Selbst abwerfen:* Widerspricht Entscheidung C (ohne deinen Klick nimmt RSR nichts; A533), und Abwerfen nimmt
    keiner zurück. Verworfen.
  - *(6) Verkauf:*
    - *Stärke:* Wo ein Platz gebraucht wird, bringt ein Stück ohne Nutzen im Laden Marken statt nichts.
    - *Schwäche:* Ein verkauftes Stück fehlt den zehn Teilen am Ende (Sammelleidenschaft, zehn Ausrüstungsteile).
    - *Bedrohung:* Die Rückfrage nennt ein anderes Stück; RSR hält dann an (*Ausführung* oben).
    - *Konstruktion:* Vor dem letzten Laden verkauft die Liste nur, wo ein Platz oder die Marken gebraucht werden; der
      Zufluss füllt den Platz wieder. Im letzten Laden gilt *Im letzten Laden und durch RSR selbst*. Jeder Verkauf
      beginnt mit seinem Klick und endet mit seinem „Ja“ auf die Rückfrage.
  - *(7) Verbund:* Er vereint die Stärken. Die Schwäche von (2) beseitigen drei Konstruktionen:
    - Schutz gegen ein zweites Leben, gegen tödliche und übrige Zustände (Schritte 1, 2 und 4 des Ladens) zählt jeden
      freien Platz. Die Beute bringt ihn nicht verlässlich.
    - Die Erwartung rechnet mit dem kürzesten Weg (wenigste Kämpfe, wenigste Beute) und ohne Schätze, der Bedarf mit
      dem schwersten Weg.
    - Der letzte Laden vor dem Endkampf hat keinen Vorbehalt.
- *Im Kampf, nachgerechnet:*
  - *Brett 2, 30.11.2026:* Erster Laden, sieben Plätze frei. Bis zum Endkampf liegen drei Beutefenster (Kämpfe 8, 10
    und 11), mit dem Anfangswert 1,24 also 3,7 Gegenstände erwartet: Drei Plätze bleiben für Käufe der Skala, so viele,
    wie er füllte. Der Vorbehalt allein hätte diesen Lauf nicht geändert; ihn ändern die erwartete Heilung (dreimal 13 %
    weniger Bedarf, also eher das Grimoire als der zweite Trank) und Regel 3:
    - Nach Kampf 10 hält er zehn, und die Beute nach Kampf 11 brächte im Mittel 1,24. In Kampf 11 trinkt K8 deshalb den
      kleinsten Heiltrank, der nicht überheilt, sofern „Sparsamkeit“ nicht mehr steht; die Bestien-Heiltranksammlung
      passt ohne Abwurf.
    - Der Laden vor dem Endkampf erwartet keine Beute mehr. Er hat einen Platz für Bestien-Heiltrank III oder die
      Sammlung, die im Endkampf heilen, was dir dann fehlt.
  - *Brett 3, 03.12.2026, 20:39:* Zehn Ausrüstungsteile gehalten. Der Schatz misst den Lichtmantel (~9 %) am
    schwächsten Stück ohne Zustandsschutz und ohne zweites Leben, etwa dem Bestienmesser (~0 %, das die Spur vorher mit
    0 bis 1 % wog). Er empfiehlt den Lichtmantel und nennt das Bestienmesser als Abwurf („drop Name when the game asks“).
    Der Opferring steht nicht
    zur Wahl.
- *Falsifikation:*
  - *Kein Defekt:* Er hätte die Beute liegen lassen können. Widerlegt: Die Bestien-Heiltranksammlung heilt im
    Endkampf, das zweite Grimoire lag ungenutzt. Die vier Heiltränke aus der Beute kamen ohne Marken, die gekauften
    kosteten 230.
  - *Option falsch:* Der Zufluss schwankt (0 bis 3 je Fenster); ein Lauf mit wenig Beute steht ohne gekaufte Heilung
    da. Nicht ganz widerlegt:
    - Der Bedarf rechnet den schwersten Weg mit dem schwersten Kampf, der Zufluss den kürzesten ohne Schätze.
    - Der letzte Laden kauft ohne Vorbehalt, und K8 trinkt unter der Trankschwelle sofort (Schritt 1).
    - *Preis:* ein Lauf, dessen Beute bis zum nächsten Laden deutlich unter dem Mittel bleibt und dessen nächster Laden
      keinen Heilgegenstand führt.
    - *Messweg:* die Zeile „crucible slots: …“ gegen die Gegenstände zu Beginn der Kämpfe; Vorhersage
      `crucible-slots-line-form`.
  - *Ausgeliefert, und nichts ändert sich – warum?*
    - Das Beutefenster wird gelesen, bevor das Spiel es füllt; deshalb zählt nur das erste Lesen mit Stücken.
    - Der Weg ist nicht gelesen. Dann gilt kein Vorbehalt, und die Zeile sagt es.
    - Er kauft von Hand an der Liste vorbei.
- *Gegenthesen:*
  - *Sammelleidenschaft:* Weniger frühe Käufe enden mit weniger als zehn. Widerlegt: Der Zufluss füllt die Plätze, die
    der Vorbehalt frei hält, und der letzte Laden kauft ohne Vorbehalt. Die Regeln der Wertung (K15) bleiben, wie sie
    sind.
  - *Tausch wägt Schaden nicht:* Ein Reißzahn für den Endkampf kann mehr Punkte bringen als ein Heiltrank. Nicht
    widerlegt, Preis benannt: Sicherheit geht vor Schaden (seine Spielweise). Ein Angebot ohne Wert auf der Skala
    tauscht nicht, ein Gehaltenes ohne Wert steht zuerst zur Wahl.
  - *Platz schaffen nimmt die Reserve:* Ein Trank, der jetzt nicht überheilt, fehlt als schnelle Hilfe nach einem
    großen Treffer. Teilweise widerlegt: Die LP tragen in den Kampf und fangen denselben Treffer. Preis: ein Treffer,
    der dich zwischen zwei Heilungen fällt, die mit dem Trank in der Hand gekommen wären.
  - *Vorrat für spätere Läden* (*Was gilt (Verbund)*, 2): Mit dem Vorbehalt gehen die Marken öfter an den letzten
    Laden, der den Bestand kennt.
  - *Verkaufen statt Halten:* Ein Stück ohne Nutzen könnte ein Kampf später doch brauchen (ein schwererer Kampf als je
    gemessen). Nicht widerlegt, Preis benannt: Die Skala rechnet mit dem schwersten gemessenen Kampf, und verkauft wird
    nur, was der Zufluss ohnehin verdrängt; ohne Verkauf fiele es beim Abwurf weg, ohne Marken.

#### Zwei Läufe auf Brett 3

Am 05.12.2026 abends (A1011; Build b08d98914, mit A1009). *Anlass:* seine Fragen, warum die Kämpfe schlechter liefen und
der Score geringer war, warum welche Gegenstände gewählt, gekauft, nicht verkauft und bis zum Ende nicht benutzt wurden;
„wofür waren die immunitätstränke am ende gedacht?“;
„wurden die tränke für den endboss von brett 3 benötigt? falls nicht, warum hatte ich sie dann bei dem kampf noch im inventar?“;
sein Hinweis:
„ich habe den opferring verkauft, weil du es anscheinend nicht konntest und weil du ein anderes item kaufen wolltest“.
- *Was gilt (Behebung):* Jede Behebung steht an der Regel, die sie trägt:
  - P1, *Zustände der noch erreichbaren Kämpfe:* K11, *Noch erreichbar*; im Laden die Schritte 2 und 4 (K10, *Laden,
    gebaut (A569)*).
  - P2, *Jedes gehaltene Serum gegen einen Zustand des Kampfes:* K8, *Wann, einer zur Zeit, in dieser Reihenfolge*,
    Regel 8.
  - P3, *Zufluss nur mit Platz:* „Plätze über das Brett“, *Was gilt (Verbund)*, 1, *Nur was einen Platz hält*.
  - P4, *„Buy“ vor dem Tausch:* „Plätze über das Brett“, *Was gilt (Verbund)*, 6, *Erlös und mehrere Tausche*.
  - P5, *Endfüllung im Endkampf:* „Über das Brett“, *Heilung, die keiner mehr braucht*.
  - P6, *Punktephase im letzten Laden:* K10, *Punktephase im letzten Laden*.
  - P7, *Gelernte Steigung der LP-Punkte:* K15, *Gerade der LP-Punkte*.
- *Kämpfe:* schneller und mit höheren tiefsten LP; in Lauf 2 fiel aber in Kampf 19 der Drakon (−250, *Lauf 2,
  Boni*). Gleicher Weg (Kämpfe 14, 15, 16, 18, 19, Endkampf 21):
  - Gesamtdauer 531 s und 659 s am 05.12. gegen 655 s und 712 s am 03.12.
  - Tiefste eigene LP je Kampf (ACT) 43 bis 89 % am 05.12. gegen 39 bis 80 % am 03.12.
- *Score:* Die Abrechnung (`XBMResult`) gibt 8.350 Grundpunkte für Brett 3 (5.000 Abschluss, 3 × 250, 2 × 800, 1.000).
  Dazu kommen Punkte für die eigenen LP am Ende, absolut (Wert 11 sind die LP, Wert 12 die Punkte; je Brett eine
  Gerade, K15, *Gerade der LP-Punkte*), und die Boni (Wert 13). Gesamt (Wert 68): 11.295 und 12.287 am
  05.12. gegen 13.241 und 13.379 am 03.12.
  - *LP am Ende:* 6.073 gegen 8.996 (Lauf 1, rund −700 Punkte) und 6.039 gegen 8.525 (Lauf 2, rund −590).
    - Lauf 1 endete voll bei 6.073 Höchst-LP: Die Ausrüstung hob die LP nur um 9 % (gegen rund 5.570 ohne Ausrüstung;
      Schutzring +7 %, der Rest aus einem weiteren Teil, unbelegt welchem), am 03.12. um 67 und 48 %.
    - Lauf 2 endete bei 6.039 von 8.119 LP (74 %); die Höchst-LP fielen von 9.044 auf 8.119, als „Gut gesättigt“ im
      Endkampf ablief (ACT, 19:54:25). Kein Heilgegenstand war für die Endfüllung (A695) übrig; unbenutzt blieben zwei
      Seren.
  - *Lauf 1, Boni:*
    - Schlaflose Nächte (−1.000): RSRs Weg empfahl an Zug 9 die Campsite, weil links „nach dem Endkampf ~−44 %“
      drohte. Die Rechnung kannte den Laden vor dem Endkampf nicht (1.676 Marken; er kaufte dann Heilung bis 197 % gegen
      105 % Bedarf); warum die Rast bleibt: K10, *Weg*, *Laden vor dem Endkampf*.
    - Wettrüsten (−500): neun Ausrüstungsteile; 169 Marken blieben, das billigste Teil kostete 322, nachdem Bestien-Pulver
      III für 560 gekauft war, das unbenutzt blieb.
  - *Lauf 2, Boni:*
    - Keine Verluste → Minimale Verluste III (−250): Drakon fiel in Kampf 19 durch das schlurfende Ebenbild.
    - Unversehrter Bändiger (−250): LP am Ende nicht voll.
- *Seren:*
  - *Bestien-Antiparalyse-Serum II* (Lauf 2, letzter Laden): gedacht gegen Guttler der Ausweider. Seine Aktion
    Donnerkeil (Thunderbolt) gibt Paralyse (`XBMBattleDetailAction`), und um 19:55:10 lag Paralyse 3 s auf ihm. K8
    nahm das Serum nicht: Der Build setzte Seren nur gegen Zustände, die Aktionen oder Steuerung sperren oder töten
    (`CrucibleBoard.Ailments`), und Paralyse sperrt laut Blatt nichts fest („sometimes preventing“); der Laden kaufte
    Seren nach einer weiteren Liste (`HarmsOf`: auch Zustände, die die Sicherheit kosten). Kauf und Einsatz folgten
    verschiedenen Regeln (behoben: P2).
  - *Bestien-Antiversteinerung-Serum II* (beide Läufe, aus der Beute von Kampf 15): Versteinerung gibt nur das
    Catblepus-Ebenbild (Kampf 17, Dämonisches Kunstauge). Kampf 17 lag in keinem Lauf auf dem Weg. RSR schützte das
    Serum als „Schutz gegen einen Zustand des Bretts“ vor Verkauf und Tausch, weil Laden, Tausch und Verkauf die
    Zustände aller Kämpfe des Bretts lasen, nicht der noch erreichbaren (behoben: P1).
- *Opferring und Kraftschild (Lauf 2):*
  - Der letzte Laden empfahl den Kraftschild (411 Marken) als Tausch bei zehn Ausrüstungsteilen.
  - „Buy“ klickte die Zeile, das Spiel fragte nach einem Abwurf, und er verkaufte den Opferring (35 Marken). Welches
    Stück RSR zum Verkauf nannte, steht nicht in der Spur: Sie führte nur die Namen der Liste.
  - Der Kraftschild bringt Blockstärke +75 % und magische Verwundbarkeit −10 % wie der schon getragene Verhexte Hut
    (`XBMItem` 17 und 5), für einen Kampf. Ob zwei gleiche Verwundbarkeiten stapeln, ist unbelegt (Messweg: ein
    magischer Treffer desselben Gegners mit und ohne das zweite Teil); die Skala wertet ihn mit dem Block (A1017).
- *Bestien-Pulver III (Lauf 1, 560 Marken):* Der letzte Laden kaufte Heilung bis zum ganzen Bedarf des Endkampfs, ohne
  die LP davor abzuziehen (der Build trank im Endkampf jede Heilung, die nicht überheilte; was gilt: „Über das Brett“,
  *Heilung, die keiner mehr braucht*). Er endete voll, das Pulver blieb.
- *Grimoire der Unantastbarkeit (Lauf 2):* RSR riet zum Verkauf („bringt nichts auf dem Weg“). Im Endkampf setzte K8
  es gegen einen Angreifer ein. Kein Defekt der Skala: Ein Schutz ist null wert, solange deine LP und die gehaltene
  Heilung den schwersten Weg tragen; ohne Gegenstandsbonus auf dem Spiel geht im Endkampf jeder wirkende Gegenstand
  (*Wann, einer zur Zeit, in dieser Reihenfolge*; „Plätze über das Brett“, *Schutzgegenstände beim Verkauf*). Im letzten
  Laden ohne Kauf ginge es nur für Talerregen: nur, solange die Marken am Ende Talerregen ohne den Verkauf verfehlen
  und mit ihm erreichen, weil es im Endkampf wirken kann (*Nichts verkaufen, was eben gekauft wurde, und nichts ohne
  Ertrag*).
- *Zufluss der Beute (A1009):*
  - Erwartet 7,5 Gegenstände nach zwei gezählten Fenstern (Lauf 1) und 5,6 nach sieben (Lauf 2); gekommen sind 3 und 1.
  - Ursachen: Gegenstände, die RSR sofort verbraucht (Auge des Händlers, Auge des Diebs, Sand der Zeit, Reraiser),
    zählten als Platzbedarf (behoben: P3); dazu wenige Fenster.
  - Folge: Der erste Laden kaufte keine Verbrauchsgegenstände, der letzte gab danach alles auf einmal aus.

### K9 – Feindseligkeit: wer die Treffer nimmt und wo gekämpft wird (Zähnefletschen, Provozieren)

Gebaut (A550, A582, A610, A1021, A1066). Nur der Beastmaster im Crucible hat diese Aktionen; eine höhere Stufe (alle
Jobs, Rolle) bleibt deshalb leer (CLAUDE.md, „Universell zuerst“).
- *Mechanik* (Wirktexte: Konzept 01, „Tanken“; gemessen am Mitschnitt vom 14.12.2026, drittes Brett):
  1. Der Gegner läuft zu dem, der seine Feindseligkeit hält. Der Begleiter steht im Kampf fast still (Karlabos 7 y Weg
     in 83 s, Riesenwurm 0 y in 32 s) und folgt einem Gegner, der zu dir läuft (Behemoth 17:38:19 bis 17:38:21, rund
     3 y). Unter Zähnefletschen wird also dort gekämpft, wo der Begleiter steht, unter Provozieren dort, wo du stehst.
     Ein Zähnefletschen bei Begleiter am Gegner lässt ihn stehen (17:38:25,8, Begleiter 3,8 y vom Gegner, Mitte zu
     Mitte; der Mitschnitt kennt keine Trefferkreise). Sticky Tongue, das Entfesseln der Karpfenkröte („Spitze Zunge“,
     Aktion 44996), zieht sein Ziel laut Wirktext an den Begleiter („Draws target to familiar“), verschob aber in
     keinem der acht Einsätze vom 05. bis 20.12.2026 etwas: Das Baumschrat-Ebenbild blieb 13,4 y vom Begleiter stehen,
     das Montisaurus-Ebenbild 4,8 y, und die Aasbrühe, der einzige kleine Gegner, lief aus 9,5 y in gleichem Tempo auf
     ihrem Weg weiter. Eine Feindseligkeit nennt der Wirktext nicht. In vier Einsätzen griff das Ziel dich vorher an:
     dreimal danach weiter dich, einmal, bei 99 % seiner LP, den Begleiter – so früh im Kampf genügen dafür die 750
     Potenz.
  2. Zähnefletschen und Provozieren haben je eine eigene Abklingzeit von 15 s, obwohl das Aktionsblatt beiden die
     Gruppe 81 gibt (46750, 46751): Zähnefletschen kam 0,75 s und 1,8 s nach Provozieren (17:39:12,03 und 12,78;
     17:39:30,23 und 32,01), dieselbe Aktion nie unter 15,0 s (C252).
  3. Reichweite, Dauern und Statuswirkungen beider Aktionen: Konzept 01, „Tanken“. Nach Zähnefletschen hält der
     Begleiter die Feindseligkeit über die 15 s von Drohen hinaus (17:38:42 bis 17:39:12, bis zum nächsten
     Provozieren). Hält er sie ohne Zähnefletschen, weil er mehr Feindseligkeit aufgebaut hat, deckt er dich nicht
     (Fliegenfalle, 17:38:08).
  4. Unter Deckung traf dich am 14.12. einer von 56 Treffern der Gegner. Den Bonus Gewitzt (1.250 Punkte) verwirkte
     der Lauf um 17:36:44 durch „Schaden -“ (Status 130A, 30 s) aus der Furchtschwemme eines Sahagin-Ebenbilds,
     ungedeckt. Am 13.12. um 17:42:30 trug der Spieler unter Deckung 4 s „Schaden -“ mit Status 154B (Agonales
     Klammern), und der Lauf erhielt Gewitzt (12.231 Punkte): Nicht jede Schwächung dieses Namens zählt. Dass ein
     deckender Begleiter die Schwächung einer vermeidbaren Fläche statt deiner trägt (nach dem Wiki,
     „Regeln des Spiels, die eine Strategie tragen“), zeigt keiner der drei Mitschnitte mit Crucible-Läufen (07., 13.,
     14.12.2026): Kein Begleiter trug dort eine (unbelegt).
  5. Deine Reichweite ist die deiner Grundschläge (Schildspalter, 44885, Aktionsdaten zur Laufzeit), von Trefferkreis
     zu Trefferkreis.
- *Anforderungen* (Vorgabe → prüfbares Kriterium → Stelle in „Was gilt“ → Beleg → Messweg):

  | Vorgabe | Kriterium | Stelle | Beleg | Messweg |
  |---|---|---|---|---|
  | Sicherheit vor Schaden (CLAUDE.md, „Spielweise“); Optionstext „If one of you has to die, it will be the familiar“ | An deiner Untergrenze trägt der Begleiter alles, auch bis zu seinem Fall, auf jedem Horn | 1 | A550, A1236 | Spur „Snarl: … your HP at the floor“ |
  | Ein Begleiter fehlt für den Rest des Bretts (A1021) | Provozieren, bevor sein Verlust bis zur Bereitschaft von Provozieren ihn fällt, wenn du deinen hältst | 2 | 06.12.2026, drei gefallene Begleiter im Sirenen-Kampf | „Challenge: …“, kein „crucible horn: … fell“ |
  | „wenn ich vom gegner aufgrund flächenschaden weg muss, sollte er mir folgen“ (14.12.2026) | Hält der Begleiter dein Ziel und stehst du einen GCD außer Reichweite, ohne näherzukommen, holt Provozieren es zu dir – wenn du es bis zu der Ablöse hältst, die danach wirklich kommt | 0, 4 | Catblepus 17:39:05 bis 17:39:27 | „pull-in: … arrived after … s“ |
  | „danach kann gerne sofort wieder der begleiter die aggro haben, falls notwendig oder besser“ | Nach der Ankunft gilt wieder Schutz nach Lage; notwendig (1, 3) sofort, auch vorher | 5, 6 | – | „Snarl: …“ nach „arrived“ |
  | „was bringt es, wenn ich meilenweit vom gegner entfernt stehen muss?“ | Kein Zähnefletschen, das den Gegner aus deiner Reichweite zieht, außer es ist notwendig | 5, 6 | 17:39:12,78 und 17:39:32,01 | Mitschnitt: keine Lücke über einen GCD nach einem Zähnefletschen nach Lage bei stehendem Spieler (die Spur kennt deine Bewegung nicht) |
  | „rsr alles automatisch …, so dass ICH überhaupt gar nicht eingreifen müsste“ | 4 ohne dein Zutun; dein eigenes Provozieren gilt wie RSRs (5 liest den Zustand, nicht die Herkunft) | 4, 5 | 11 Provozieren von Hand am 14.12. | „pull-in: …“ ohne Eingabe |
  | Punkte (K15): Gewitzt, Keine Verluste | Kein Wechsel auf ein Fenster, das es nicht gibt; Heranholen nur, wenn Zähnefletschen bis zur Ankunft bereit ist | 0, 4 | Score-Lauf 14.12.2026: Gewitzt nach RSRs Provozieren verloren | Bonuszeile der Wertung |
  | Eingriff mit Selbstkontrolle (code.md, „Entscheidung zur Laufzeit“) | Kommt der Gegner nach Provozieren nicht näher, kein Heranholen mehr für seine Art | 4 | – | „pull-in: … did not come“ |
  | Eingriff mit Selbstkontrolle: Schutz zurückhalten (code.md, ebenda) | Bleibt ein Gegner nach Zähnefletschen bei dir, statt zum Begleiter zu laufen, hält 6 für seine Art nicht mehr zurück | 6 | – | „Snarl check: … stayed“ |
  | Sicherheit vor Schaden: wer zähnefletschen ließ, will die Deckung (A530) | Kein Scheidender Schlag und kein Entfesseln, nach dem der Begleiter geht, solange er draußen dich deckt | Zyklus und Deckung | 04.11.2026: 6 von 22 Deckungen nach 0,7 bis 3,4 s durch den Zyklus beendet | „… stays: it covers you after Snarl, Parting Blow waits“ |
  | Sicherheit vor Schaden: Deckung ohne Lücke über die Abklingzeit (A582) | Kein Zähnefletschen auf einen Begleiter, der seit seinem Ruf Scheidender Schlag oder ein Entfesseln bekam, nach dem er geht | Kein Zähnefletschen auf einen Begleiter, der geht | 05.11.2026, 20:43:14,21 bis 20:43:29,87 | Mitschnitt: kein Zähnefletschen zwischen Scheidendem Schlag und Rückzug |

- *Tragende Annahmen:* (a) Der Gegner läuft nach Provozieren zu dir – gemessen dreimal am 14.12. (17:38:19,
  17:39:12, 17:39:30), mit rund 4 bis 5 y je Sekunde [Schätzung: zwei Strecken]; wo sie nicht trägt (ein Gegner, der
  nicht läuft oder aus Abstand wirkt), fängt die Selbstkontrolle sie. (b) Der Begleiter folgt dem Gegner – einmal
  gemessen; die Regel hängt nicht an ihr: Folgt er nicht, kommt kein Zähnefletschen nach Lage (6), und du trägst, bis
  1 oder 3 greift. (c) Getrennte Abklingzeiten – zweimal gemessen; der Code liest sie ohnehin je Aktion aus dem Spiel.
  (d) Nach Zähnefletschen läuft der Gegner zum Begleiter (Mechanik 1); auf ihr hält 6 Zähnefletschen zurück. Wo sie
  nicht trägt, fängt sie die Selbstkontrolle von 6 nach dem ersten Zähnefletschen auf diese Art.
- *Was gilt* (eine Entscheidung je Bild, im Crucible mit Begleiter draußen, in dieser Reihenfolge). Ab Werk kommt
  Zähnefletschen nach Lage (6) und gegen Status 2552 nur, wenn kein anderes Horn bereit ist („Only use Snarl and
  Challenge on Last Horn“; was „letztes Horn“ heißt: Konzept 01, „R1 – Abtreten nur mit Ersatz“). Notwendiges
  Zähnefletschen – nach 1, 3 und der Ankunftsregel (K3, „Gegner, die zu einem Verbündeten laufen“, (2)) – und
  Provozieren nach 2 und 4 kommen auf jedem Horn, nach 4 mit dem Fenster aus 0:
  0. *Fenster:* Wer nach einem Wechsel hält, hält bis zu der Ablöse, die dann wirklich kommt. Der Begleiter hält, bis
     Provozieren wieder bereit ist, plus Vorlauf (`GetHealLeadTime`, ein GCD und die Zeit bis zum nächsten
     Webfenster); Provozieren nach 2 hängt nicht davon ab, wo jemand steht. Du hältst nach Provozieren nach 2 oder
     nach Lage, bis Zähnefletschen wieder bereit ist, plus Vorlauf – das Maß von 3, dessen Zähnefletschen kommt,
     gleich wo der Gegner steht. Nach einem Heranholen (4) kommt die Ablöse nach Lage nur, wenn 6 sie durchlässt:
     Steht der Begleiter in deiner Reichweite von dir, hältst du bis zur Ankunft plus Vorlauf (Zähnefletschen ist dann
     bereit, 4 verlangt es); sonst lässt 6 kein Zähnefletschen durch, und du hältst bis zum Tod des Ziels (korrigierte
     Zeit bis zum Tod, `GetCorrectedTTK`; unbekannt: kein Heranholen). Ebenso auf einem Horn, auf dem Zähnefletschen
     nach Lage nicht kommt („Only use Snarl and Challenge on Last Horn“). Der Verlust in einem Fenster ist das Größte
     aus gemessener Rate beim Halten mal Fenster, größtem Treffer dieses Kampfs und Summe der Angreifer („Messung“). *Warum
     nicht bis Zähnefletschen bereit ist, auch nach dem Heranholen:* Dann holt RSR heran, solange deine LP einen
     Vorlauf über der Untergrenze tragen; steht der Begleiter weit weg, hält 6 die Ablöse zurück, und 3 schickt den
     Gegner kurz nach der Ankunft zurück – beide Aktionen verbraucht, kaum ein Schlag gelandet, die Deckung während
     des Laufs verloren (A1066).
  1. *Untergrenze:* Stehen deine LP an der Untergrenze (`PlayerHpFloor`, Einstellung „Your HP floor: at or below this the familiar takes all
     damage, even if it dies“, ab Werk 30 % deiner LP; erreicht bei LP gleich oder darunter), trägt der Begleiter alles (Zähnefletschen), auch bis zu seinem Fall – dein Fall beendet den Lauf, seiner
     kostet ihn. Das gilt auf jedem Horn (A1236); ist ein
     schützender oder heilender Begleiter auf einem anderen Horn bereit, geht in der Gefahr der Wechsel zu ihm vor
     (Konzept 01, „B2 – Gefahr zuerst“).
     - *Optionen:* (0) 1, 3 und die Ankunftsregel nur auf dem letzten Horn – an der Untergrenze trügst du selbst weiter,
       obwohl der Begleiter volle LP hat, und der nächste Treffer kann den Lauf beenden. (A) die Einstellung ab Werk aus –
       auch Zähnefletschen nach Lage käme auf jedem Horn, der deckende Begleiter bliebe laufend draußen (*Zyklus und
       Deckung*), und jedes weitere Horn käme später, ohne dass du in Gefahr bist. (B) gewählt: Notwendiges auf jedem
       Horn, nur Schutz nach Lage folgt der Einstellung.
     - *SWOT:* Stärke: Deine LP fallen nicht unter die Untergrenze, solange ein Begleiter steht und Zähnefletschen bereit
       ist. Schwäche: Der Begleiter bleibt bis zum Ende der Deckung draußen, das nächste Horn kommt so viel später, mit
       ihm sein Entfesseln oder Borrow; nur in Fenstern, in denen du sonst fielest. Chance: 2 rechnet deinen Verlust bis
       zur Bereitschaft von Zähnefletschen statt über die volle Abklingzeit und rettet damit den Begleiter öfter.
       Bedrohung: Ein Begleiter fällt an deiner Stelle (250 Punkte, *Boni*) – dein Fall kostet den Lauf. Überwiegt.
     - *Falsifikation:* Kein Defekt, weil der Hornwechsel dich schützt? Widerlegt: Er schützt nur, wenn der nächste
       Begleiter heilt oder schützt, sonst nimmt dir niemand die Treffer. Option falsch, weil Zähnefletschen und
       Provozieren sich abwechseln und beide Vorräte leeren? Widerlegt: Provozieren nach 2 verlangt, dass du dein Fenster
       über der Untergrenze hältst, 1 und 3 das Gegenteil. Ausgeliefert, und nichts ändert sich? Nur, wenn deine LP
       auf früheren Hörnern nie knapp werden; in den Spuren bis 16.12.2026 steht kein Zähnefletschen nach 1 oder 3.
  2. *Fall des Begleiters:* Würde ihn sein Verlust im Fenster fällen und hältst du deins über der Untergrenze,
     Provozieren, auf jedem Horn (A1021); kein Zähnefletschen auf ihn. Hältst du deins nicht, gilt 3.
  3. *Du hältst dein Fenster nicht:* Zähnefletschen, gleich wo der Gegner dann steht – Sicherheit vor Schaden.
     Ebenso die Ankunftsregel (Zähnefletschen vor einer Explosion). Ein weiteres Zähnefletschen gilt Status 2552 im
     ersten Kampf des ersten Bretts: Der Knochenritter pariert dort gut 20 s jeden Angriff von vorn mit 0 Schaden
     (A734), Zähnefletschen dreht ihn zum Begleiter, und du triffst seinen Rücken. Es folgt den Einstellungen wie
     Zähnefletschen nach Lage („Off: Snarl is never used“; auf früheren Hörnern sperrt es die Einstellung zum letzten
     Horn; ihr Text bindet) und der Sperre für den Endkampf (K11). Preis ab Werk: Auf einem früheren Horn bleibt die
     Parade stehen. Hat der Ritter dich im Visier, stehst du vor ihm, und deine Angriffe treffen mit 0, bis sie endet;
     nur die des Begleiters schaden ihm. Hat er dich nicht im Visier, greift RSR solange einen anderen angreifbaren
     Gegner an (Konzept 03, „Gegner, die deine Seite pariert“). Die Sicherheit ändert sich nicht: Ohne Zähnefletschen
     hältst du ihn wie jeden Gegner nach K9.
  4. *Heranholen:* Hält der Begleiter dein Ziel, stehst du seit einem GCD außerhalb deiner Reichweite und bist ihm in
     dieser Zeit nicht nähergekommen, Provozieren. Nur wenn du das Fenster des Heranholens (0) hältst, Zähnefletschen
     bis zur Ankunft bereit ist oder auf diesem Horn ohnehin nicht kommt, und die Art des Gegners in diesem Gebiet
     nicht schon einmal nicht kam. Die Ankunft schätzt RSR für die beiden Fragen verschieden, je auf der sicheren
     Seite:
     - *Bereitschaft von Zähnefletschen:* mit deiner Laufgeschwindigkeit (`KillOrder.OwnSpeed`, A730): der von
       BossModReborn gemeldeten, solange es eine meldet, sonst der selbst gemessenen. Die gemessenen Gegner liefen
       langsamer (Tragende Annahme a), die Schätzung kommt also eher zu früh und verlangt Zähnefletschen eher früher;
       ohne gemessene Geschwindigkeit muss es schon bereit sein.
     - *Fenster des Heranholens (0):* mit der langsamsten gemessenen Annäherung dieser Gegnerart in diesem Gebiet;
       ungemessen mit der langsamsten einer anderen Art hier, ohne jede Messung mit deiner Laufgeschwindigkeit. Gemessen
       wird an zwei Stellen, die ohnehin laufen: nach einem Heranholen der Weg vom Provozieren bis in deine Reichweite
       über die Zeit bis zur Ankunft, Wirkzeiten des Gegners eingeschlossen (Selbstkontrolle von 4); nach einem
       Zähnefletschen der Weg, den der Gegner im ersten GCD nach seiner Wirkzeit auf den Begleiter zu macht, nur wenn er
       am Ende des GCD noch läuft (Selbstkontrolle von 6; wer früher ankam, stand einen Teil davon). Jede neue
       langsamste Messung steht in der Spur als „approach: … came … y per second …“. Grund: Eine zu frühe Ankunft kürzt das Fenster, und 4 prüfte deine LP gegen einen zu
       kleinen Verlust – klein, solange nur das laufende Ziel dich angriffe (es schlägt nicht, während es läuft), größer
       mit weiteren Gegnern, die dich angreifen. Die langsamste Messung macht das Fenster eher zu lang; RSR holt dann
       eher nicht heran, wenn deine LP knapp sind, und du trägst weiter bis zur Ablöse nach 1, 3 oder 6. Rest: Vor der
       ersten Messung im Gebiet gilt deine Laufgeschwindigkeit; Zähnefletschen kommt im Crucible meist vor dem ersten
       Heranholen und misst dann schon. Je Gebiet gelernt wie die Selbstkontrollen, weil Gegnerarten je Brett wechseln.
     - *Optionen:* (0) Nullvariante: beide Fragen mit deiner Laufgeschwindigkeit – das Fenster zu kurz. (A) beide mit
       der langsamsten Messung – Zähnefletschen wäre bei der wirklichen Ankunft nicht bereit, der Gegner käme ungedeckt
       an. (B) gebaut: je Frage die sichere Seite. (C) eine feste Annäherung aus den Messungen vom 14.12.2026 – eine Zahl
       ohne Herleitung für alle Arten (`code.md`, „Keine festen Werte“). Es überwiegt (B).
     - *Falsifikation:* (1) *Kein Defekt:* widerlegt, gemessen liefen die Gegner 4 bis 5 y je Sekunde (Tragende Annahme
       a), deine Laufgeschwindigkeit ist höher. (2) *Option falsch – die Messung nach Zähnefletschen unterschätzt das
       Laufen zu dir:* Sie misst denselben Gegner beim Laufen; ein Gegner, der zum Begleiter langsamer läuft, macht das
       Fenster nur länger (sichere Seite). (3) *Ausgeliefert, und nichts ändert sich:* wenn vor dem ersten Heranholen
       weder ein Heranholen noch ein Zähnefletschen gemessen wurde; dann gilt deine Laufgeschwindigkeit wie bisher.
     Provozieren trifft das Ziel, das RSR für Einzelziele wählt (allein: das gefährlichste je LP, A541);
     ist das nicht dein Ziel, holt es nichts heran.
  5. *Ankunft abwarten:* Trägst du „Erhöhte Feindseligkeit“ (von Provozieren) und läuft dein Ziel auf dich zu, kommt
     kein Zähnefletschen nach Lage, bis es in deiner Reichweite ist – gleich, wer provoziert hat. 1 und 3 gehen vor.
  6. *Schutz nach Lage* (Einstellung „Use Snarl and Challenge …“; „How to decide who takes damage“ wählt Schwellen oder
     Vergleich. Schwellen: Zähnefletschen bei LP des Begleiters ab „Snarl when familiar HP is at or above“, ab Werk
     70 %, Provozieren bis „Challenge when familiar HP is at or below“, ab Werk 30 %. Vergleich: Zähnefletschen,
     solange seine LP-Anteile mindestens deine sind, Provozieren, sobald deine um mehr als „Challenge when your HP is this
     much higher than the familiar's“ höher liegen, ab Werk 20 Punkte): Zähnefletschen nur, wenn es dein
     Ziel nicht aus deiner Reichweite zieht. Steht dein Ziel außerhalb deiner Reichweite, zieht Zähnefletschen es
     nicht weiter weg, nimmt aber die Abklingzeit, die 4 bis zur Ankunft braucht: Es wartet, solange das Heranholen
     offen ist (der Begleiter hält dein Ziel, du hältst das Fenster des Heranholens, seine Art ist nicht gescheitert),
     und kommt sonst. Steht dein Ziel in deiner Reichweite, geht es durch, wenn es einen anderen Gegner trifft als
     dein Ziel (der getroffene läuft zum Begleiter; dein Ziel bleibt, wo es ist, und die Deckung nimmt seine Treffer),
     wenn der Begleiter in deiner Reichweite von dir steht (der Gegner läuft neben dich) oder in deiner Reichweite von
     deinem Ziel (es muss kaum laufen). Sonst hält 6 zurück, und du trägst, bis 1 oder 3 greift. Für eine Art, die
     nach Zähnefletschen nicht zum Begleiter lief („Selbstkontrolle“, „Zurückhalten (6)“), hält 6 in diesem Gebiet
     nicht mehr zurück. *Sticky Tongue, nicht zurückgehalten (A1220):* 6 gilt nicht für das Entfesseln der
     Karpfenkröte. Grund: Der Zug des Wirktexts blieb in allen acht gemessenen Einsätzen aus (Mechanik 1). Zöge es
     einen Gegner doch, verschöbe es den Körper, nicht die Feindseligkeit: Hältst du sie, läuft das Ziel zu dir zurück
     und trifft dich auf dem Weg nicht; hält der Begleiter sie, lief es ohnehin zu ihm, und das Heranholen (4) wägt
     sein Fenster selbst. Zurückhalten kostete dagegen Schutz: Die gesenkte Treffsicherheit des Entfesselns zählt als Schutz („Gebaut,
     Stufe 2“, Konzept 01, C4), und das Horn wartete mit ihm auf einen Platz des Begleiters, den er im Kampf kaum
     ändert. *Optionen:* (0) belassen – gewählt. (A) wie Zähnefletschen zurückhalten, solange es dein Ziel aus deiner
     Reichweite zöge – kostet Schutz und 750 Potenz gegen einen Zug, der nicht kam. (B) zurückhalten, nur wo
     gemessen ist, dass eine Art nach dem Einsatz zum Begleiter läuft – kein solcher Fall gemessen, und auch dann wägt 4
     das Heranholen. *Falsifikation:* Option falsch, weil die 750 Potenz die Feindseligkeit an den Begleiter geben? Das
     kam einmal vor (Mechanik 1); er hält sie dann wie nach eigenem Schaden (Mechanik 3), und 4 wägt das Heranholen wie
     bei jedem Gegner, den er so hält; eine eigene Sperre bräuchte das nicht.
  - *Vorrang der knappen Endkampf-Heiler* (A590): Auf einen knappen Endkampf-Heiler kommt vor dem Endkampf kein
    Zähnefletschen außer dem nach 1 – auch nicht nach 3, nach der Ankunftsregel oder nach 6. Du trägst dann bis zur
    Untergrenze; dort deckt er dich wieder (Preis: K11, „Zähnefletschen und Campsite nach Bedarf“).
  - *Zyklus und Deckung* (A530): Solange der Begleiter draußen dich deckt, schickt ihn RSR nicht für den Zyklus weg –
    kein Scheidender Schlag, kein Entfesseln, nach dem er geht (Schlussstich der Vespula); die Deckung endet mit ihrer
    Dauer, mit Provozieren oder mit seinem Fall. Grund: Wer zähnefletschen ließ – du oder „Use Snarl and Challenge …“
    –, wollte, dass er deinen Schaden trägt, und im Crucible greift der Gegner nur dich an; ein Treffer ist also
    sicher. Im Upload vom 04.11.2026 abends endeten 6 von 22 Deckungen nach 0,7 bis 3,4 s durch den Scheidenden Schlag
    des Zyklus, und die 15 s Abklingzeit sperrten die nächste. Preis: Das nächste Horn kommt bis zu 45 s später, mit
    ihm sein Entfesseln oder Borrow, und die Abklingzeit des gehaltenen Horns beginnt erst mit seinem Rückzug.
    Dasselbe gilt in der Gefahr (Konzept 01, „BST“, „B2 – Gefahr zuerst“). *Verworfen:* Zähnefletschen verschieben,
    bis der Zyklus den Begleiter getauscht hat – ein Druck von Hand bliebe ungeschützt. *Falsifikation:* Kein Defekt –
    widerlegt, 6 von 22 Deckungen endeten nach 0,7 bis 3,4 s. Option falsch – das Verschieben erreicht einen Druck von
    Hand nicht. Ausgeliefert, und nichts ändert sich – ohne Zähnefletschen; das Entfesseln der Vespula, nach dem der
    Begleiter geht, ist mit gehalten.
  - *Kein Zähnefletschen auf einen Begleiter, der geht* (A582): Hat er seit seinem Ruf Scheidender Schlag oder ein
    Entfesseln, nach dem er geht, bekommen, deckt er nur noch bis zu seinem Rückzug, und die 15 s Abklingzeit sperren
    das Zähnefletschen für den nächsten. Am 05.11.2026 um 20:43:14,21 kam Scheidender Schlag, 0,6 s danach
    Zähnefletschen auf den Riesenwurm; er deckte 3,7 s bis zu seinem Rückzug, Cu Sith kam um 20:43:19,70 und deckte
    erst ab 20:43:29,87. Ohne das Zähnefletschen auf den gehenden deckt der nächste ab seinem Ruf. *Preis:* die 2 bis
    4 s zwischen Scheidendem Schlag und Rückzug trägst du selbst; dafür 10 s Deckung durch den nächsten.
    *Falsifikation:* Kein Defekt – widerlegt am 05.11.2026, der Gehende deckte 3,7 s, der nächste erst 10 s nach
    seinem Ruf. Option falsch – ihr Preis (2 bis 4 s ohne Deckung) ist kleiner als ihr Gewinn (rund 10 s mehr
    Deckung). Ausgeliefert, und nichts ändert sich – ohne Zähnefletschen (Einstellung aus).
- *Ab Werk an* (Einstellung „Use Snarl and Challenge …“, A550): Ohne Tank greift der Gegner nur dich an; dein Fall
  beendet den Lauf, der eines Begleiters kostet nur ihn („Regeln des Spiels, die eine Strategie tragen“). Seine LP
  sind ein zweiter Vorrat, und Sicherheit geht vor. *Preis:* Was er trägt, fehlt ihm, bis ein Gegenstand oder die
  Campsite ihn heilt; teilt die Campsite ihre Heilung mit rastenden Begleitern (ebenda: Wiki, Hauptseite und Messung
  widersprechen sich), kostet verteilter Schaden dort Heilung.
- *Selbstkontrolle* (code.md, „Entscheidung zur Laufzeit“). Zwei Eingriffe schaden, wenn ihre Annahme nicht trägt:
  das Provozieren (4; es kostet die Deckung) und das Zurückhalten von Zähnefletschen (6; es kostet Schutz). Jeder
  fällt nach seinem ersten Fehlschlag für die Art des Gegners bis zum Verlassen des Gebiets weg.
  - *Heranholen (4):* Nach Provozieren muss das Ziel in jedem GCD näherkommen, bis es in deiner Reichweite ist –
    gemessen an seiner eigenen Lage gegen den Ort, an dem du jetzt stehst, nicht am Abstand, weil du währenddessen
    weiter ausweichen kannst; eine Verschiebung ohne Annäherung (seitwärts, von dir weg) zählt nicht. Nur ein Wirken,
    das beim Provozieren schon lief, setzt die Messung aus (ein wirkender Gegner läuft nach dem Wirken). Steht es
    einen GCD lang, ohne näherzukommen, oder beginnt es ein neues Wirken, ohne näherzukommen – es wirkt aus Abstand –,
    oder wendet es sich nicht dir zu, ist das Heranholen für seine Art gescheitert: kein Heranholen mehr, das Abwarten
    (5) endet. Das Abwarten endet ebenso nach deinem eigenen Provozieren, sobald der Abstand einen GCD lang nicht
    sinkt. Holt ein Zähnefletschen nach 1 oder 3 das Ziel vorher zurück, ist das kein Fehlschlag.
  - *Zurückhalten (6):* Nach jedem Zähnefletschen, gleich nach welcher Regel, auf ein Ziel in deiner Reichweite, von
    dem der Begleiter außerhalb deiner Reichweite stand – die Lage, in der 6 zurückhält –, muss das Ziel binnen eines
    GCD dem Begleiter näherkommen (Wirken wie unter „Heranholen (4)“). Tut es das nicht, trägt Annahme (d) für seine
    Art nicht: 6 hält
    für sie nicht mehr zurück.
  - War RSR länger als einen GCD aus, gelten die Messungen davor nicht mehr: Beobachtung und Heranholen beginnen neu.
  Jeder Schritt steht in der Spur: „pull-in: …“, „arrived after … s“, „did not come“, „Snarl check: …“; jedes
  Zähnefletschen mit seinem Grund. Präfix „pull-in“, weil „pull:“ die Spur des Kampfbeginns führt (`PullGuard`).
- *Messung* (A550, A582, A610, A1066): Dein größter Treffer in diesem Kampf als größter Fall deiner LP von einem Bild
  zum nächsten – er zählt, weil das Fenster oft nur der Vorlauf ist und eine Rate darüber keinen einzelnen schweren
  Treffer deckt. Größter Treffer eines Begleiters in diesem Kampf als größter Fall seiner LP von einem Bild zum
  nächsten; ein Fall auf 0 LP ohne Treffer zählt nicht (der Rückzug zeigt ihn ein Bild lang mit 0 LP; am 05.11.2026
  machte das jeden Begleiter mit höchstens 608 LP zu einem, „der am nächsten Treffer fällt“, und Provozieren folgte
  jedem Zähnefletschen). Rate beim Halten je Kampf, für den Begleiter je Begleiter, gemessen, solange er mindestens
  einen GCD hält; davor der gemessene Schadensstrom der Gegner (`EnemyDanger`, A541). Der Verlust in einem Fenster ist
  das Größte aus Rate mal Fenster, größtem Treffer und der Summe der Angreifer (A1218): je Gegner, der dich oder den
  Begleiter angreift, das Meiste, das er oder ein Gegner seiner Art in diesem Gebiet dir beziehungsweise einem
  Begleiter in einem GCD nahm, dem kürzesten Vorlauf (`HitBurst`); beim Heranholen (Regel 4) dazu das Ziel, das zu
  dir kommt. Es gilt für jedes Fenster dieses Abschnitts und für die Trankmarke (K8, Regel 7). Grund: Rate und größter Treffer sind Maße eines Angreifers; mehrere,
  deren Treffer zusammenfallen, nehmen in einem Vorlauf die Summe ihrer Treffer, und die Rate verteilt sie über die
  Zeit. Die Angreifer beider zählen, weil ein Tausch sie mitnimmt. Ein Fenster ist nie kürzer als ein GCD, also
  nimmt der Halter darin diese Summe, wenn die Treffer zusammenfallen. Die Art zählt mit, weil ein Gegner sein Meistes
  oft erst spät zeigt und Gegner einer Art gleich zuschlagen; ihr Preis: Gemessen an einem schwächeren Begleiter,
  liegt sie für einen zäheren zu hoch. *Gemessen* (Mitschnitte vom 13.12. und 14.12.2026, je Treffer auf den
  Begleiter der Verlust in den folgenden 2,5 s gegen die Marke davor): Rate und größter Treffer lagen in 241 von 466
  und 49 von 100 Augenblicken darunter, mit der Summe der Angreifer in 80 und 19. Davon trug einen Angreifer ohne
  eigenen und ohne Treffer seiner Art 15 und 9, ein einzelner Treffer über der Marke 26 und 8 (schwere Casts bis
  919 LP, die der Schutz gegen angekündigte Treffer trägt, K8, Regel 6 und 7), und 39 und 2 ein Vorlauf, in dem ein
  Angreifer mehr nahm als jeder seiner Art zuvor. Ein Angreifer ohne Treffer und ohne gemessene Art zählt nicht, bis
  er trifft.
- *Im Kampf* (14.12.2026, drittes Brett):
  - Catblepus, 17:39:05 bis 17:39:32: Du gingst unter Deckung bis 27 y weg (seine Flächen um sich: Bestialisches
    Brüllen, Nahe Explosion), provoziertest um 17:39:12,03, der Catblepus lief 5 y auf dich zu, und RSRs
    Zähnefletschen 0,75 s später drehte ihn zum Begleiter zurück: 14,4 s ohne Treffer. Um 17:39:30,23 dasselbe aus
    10 y, 8,4 s ohne Treffer. Nach den Regeln 0 bis 6: Heranholen um 17:39:08 (ein GCD ohne Annäherung), kein
    Zähnefletschen, bis er dich erreicht; danach Zähnefletschen nur, wenn Karlabos bei ihm steht – er stand 10,6 y
    entfernt still, also hältst du. [Schätzung: Lücke rund 5 s statt 14,4 s, bei 4 bis 5 y je Sekunde über 20 y.] Weil
    Karlabos fern steht, hältst du bis zum Tod des Catblepus (0); trägt deine LP das nicht, holt RSR nicht heran, und
    die Lücke bleibt.
  - Sahagin-Kampf (Score), 17:36:13: RSR provozierte, weil der Raptor „3336 LP in 15 s“ verlöre – der Schadensstrom
    aller Gegner mal das gemeinsame Fenster, das es nicht gibt. Provozieren war bereit; das Fenster ist der Vorlauf,
    der Verlust darin der größte Treffer (553) oder wenig mehr [Schätzung: rund 560 bei einem Vorlauf von 2,5 s; die
    Summe der Angreifer ist für diesen Kampf nicht nachgerechnet], bei
    1.970 LP des Raptors: kein Provozieren, die Deckung bleibt. Ungedeckt traf dich 30 s später die Furchtschwemme,
    und Gewitzt war verloren; ob die Deckung sie abgefangen hätte, ist unbelegt (Mechanik 4).
  - Wie oft 4 greift: am 14.12. in 5 Abschnitten (42 s), am 13.12. in 11 (58,5 s), in denen der Begleiter dein Ziel
    hielt und du einen GCD außer Reichweite standest, ohne näherzukommen (Mitschnitt, Reichweite je Gegner aus deinen
    Grundschlägen); darin steckt auch dein eigener Rückweg.
- *Optionen* (je mit Stärke, Schwäche, Chance und Bedrohung im Kampf; gewählt O4, „SWOT von O4“):
  - (O0, Null) Zähnefletschen nach LP sofort, auch gegen dein Provozieren. Stärke: Deckung, sobald die LP es
    verlangen. Schwäche: Es hebt dein Provozieren auf und zieht den Gegner aus deiner Reichweite (14,4 s und 8,4 s
    ohne Treffer am 14.12.). Chance: keine über O4 hinaus. Bedrohung: Jedes Ausweichen verlängert den Kampf um die
    Lücke. Verworfen nach seinen Vorgaben vom 14.12.2026 (Anforderungen).
  - (O1, Rückbau) „Use Snarl and Challenge …“ ab Werk aus. Stärke: Der Gegner bleibt bei dir, kein Begleiter verliert
    LP. Schwäche: Du trägst jeden Treffer. Chance: der Bonus für keine gefallenen Begleiter. Bedrohung: Dein Fall
    beendet den Lauf. Verworfen nach Sicherheit vor Schaden.
  - (O2) nur das Fenster (0) berichtigen. Stärke: kein Provozieren auf ein Fenster, das es nicht gibt (Score-Lauf).
    Schwäche: Dein Provozieren wird weiter sofort überschrieben, die Lücken bleiben. Chance und Bedrohung wie O0.
    Verworfen nach seinen Vorgaben vom 14.12.2026.
  - (O3) 0 und 5 ohne Heranholen. Stärke: Dein Provozieren wirkt. Schwäche: Ohne dein Eingreifen bleibt die Lücke.
    Chance: wie O4, wo du eingreifst. Bedrohung: jede Lage, in der du nicht eingreifst. Verworfen gegen seine Vorgabe,
    nicht eingreifen zu müssen.
  - (O4) die Regeln 0 bis 6, gewählt.
  - (O5) der Gegner immer bei dir (Zähnefletschen nur nach 1 und 3). Stärke: volle Reichweite ohne Heranholen.
    Schwäche: Du trägst fast alles. Chance: kürzere Kämpfe. Bedrohung: Die Deckung fehlt, die laut Wiki Schaden und
    Schwächung einer vermeidbaren Fläche auf den Begleiter lenkt – mit ihr Gewitzt (ob das Spiel es so hält, ist
    unbelegt, Mechanik 4). Verworfen nach Sicherheit vor Schaden.
  - (O6) der Gegner immer beim Begleiter (kein Heranholen, du läufst). Stärke: volle Deckung. Schwäche: Die gemessenen
    Lücken bleiben. Chance: Kämpfe ohne Flächen um den Gegner. Bedrohung: Jedes Ausweichen verlängert den Kampf um die
    Lücke. Verworfen nach seinen Vorgaben vom 14.12.2026.
- *SWOT von O4:* Stärken: Der Gegner bleibt in deiner Reichweite, ohne dass du eingreifst; Deckung, wo sie ihn nicht
  wegzieht; Provozieren nur noch, wo der Begleiter wirklich fiele. Schwächen: Zwischen Provozieren und Ankunft bist du
  ungedeckt (ein laufender Gegner schlägt nicht; andere Gegner, die dich angreifen, treffen dich, bis Zähnefletschen
  kommt); mit einem Begleiter, der nicht folgt, trägst du nach der Ankunft bis zum Tod des Ziels, und deshalb holt RSR
  ein Ziel mit viel Leben nur heran, wenn deine LP das tragen – sonst bleibt die Lücke, und du gehst selbst hin
  (Annahme b trägt nicht, weil sie einmal gemessen ist). Chancen: kürzere Kämpfe, also weniger Schaden insgesamt und
  mehr Erfahrung je Stunde beim Leveln. Bedrohungen: ein Gegner, der nicht läuft oder aus Abstand wirkt (einmal je
  Art, dann gesperrt); Flächen um den Gegner, der nun bei dir steht – wie bei jedem Gegner, den du selbst hältst; ein
  Begleiter, der nach dem Ende von „Erhöhte Feindseligkeit“ (30 s) die Feindseligkeit zurückgewinnt, zieht den Gegner
  wieder weg, und nach einem GCD holt RSR ihn erneut (unbelegt, ob das vorkommt; die Spur zeigt es als zweites
  „pull-in:“ auf dasselbe Ziel). Bilanz: Die Lücken von 8 bis 14 s je Ausweichen schrumpfen auf die Laufzeit des
  Gegners [Schätzung: rund 5 s über 20 y], wo deine LP das Fenster tragen; der Preis ist diese Laufzeit ohne Deckung,
  und die greift nur, wenn Zähnefletschen bei Ankunft bereit ist. Überwiegt.
- *Falsifikation:* (H1, kein Defekt) Du kannst selbst zurückgehen. Widerlegt durch seine Vorgabe (er will nicht
  eingreifen) und den Mitschnitt: Beide langen Lücken folgten darauf, dass RSR dein eigenes Provozieren aufhob. (H2,
  Option falsch) Das Heranholen bringt den Gegner mitten in die Fläche, der du ausgewichen bist. Widerlegt: Ein
  wirkender Gegner läuft nicht; er läuft nach dem Wirken zu dir, also außerhalb der Fläche, die um ihn lag. Nicht
  widerlegt: Steht dort, wo du stehst, eine eigene Gefahr, bringst du den Gegner hinein; RSR bewegt dich nicht, du
  stehst dort ohnehin. (H3, ausgeliefert und nichts ändert sich) Wenn Provozieren nicht bereit ist (du hast es
  gerade selbst gesetzt: dann wirkt 5), wenn dein Ziel nicht der Gegner ist, den der Begleiter hält, wenn du binnen
  eines GCD selbst zurückgehst (dann soll nichts geschehen) und wenn der Begleiter nicht folgt (dann deckt er nach
  der Ankunft nicht, und der Gegner bleibt bei dir).
- *Gegenthese:* Upstream wollte Zähnefletschen und Provozieren nur beim letzten Horn (07f9f7daf). Teilweise
  widerlegt: Zähnefletschen nach Lage hält den Begleiter draußen und bleibt ab Werk dort; wo du sonst fielest, geht
  Sicherheit vor (A1236). Provozieren schützt ihn (2) oder
  holt den Gegner (4) und ist auf jedem Horn ohne Preis für die anderen Hörner.

### K10 – Zwischen den Kämpfen (Campsite, Laden, Weg, Rauchbombe)

RSR führt sie, auch wo andere Werkzeuge es tun (seine Vorgabe vom 05.11.2026: Spielerlebnis vor Umsetzung).
- *Campsite, gebaut (A564):* Das Campsite-Fenster ist der Begleiter-Agent im Modus 4 mit sichtbarem `XBMPetParty`
  (Daedalus 74659a6, `CrucibleAutoPilot.Rest`, im Spielbetrieb 25. und 27.10.2026; FFXIVClientStructs aad0de6 nennt
  Modus 4 „buy feed result" – darum prüft RSR nach jedem Klick die Auswahl). Die Liste zeigt den Kader in
  Bildschirmfolge, `SelectedPetIds` die gewählten Plätze, ein Rückruf `[1, Platz]` schaltet einen Platz um.
  *Mechanik:* Die Rast teilt einen Gesamtanteil auf dich und die mitruhenden Begleiter, je Teilnehmer ein Anteil der
  eigenen maximalen LP, höchstens 100 %. Der Gesamtanteil hängt am Brett: auf Brett 1 90 % (allein 90 %, mit einem
  Begleiter je 45 %, mit zweien je 30 %; Wiki; „Rest and recover 45%…" in Daedalus' Feldnotiz; 30 % mit zweien in
  seinen drei Läufen vom 07.11.2026 aus der Bestätigung gelesen), auf dem Ersten Meisterbrett an der Campsite von Zug
  6 150 % (allein 100 %, gekappt, mit einem je 75 %, zwei 50 %, drei 37 %, vier 30 %; consolegameswiki
  „First Master's Board" und die Recherche von CrucibleSux, 07.11.2026). Für die übrigen Bretter und Lager nennt keine
  Quelle Zahlen, und kein Blatt führt den Gesamtanteil (`XBMContentCamp` hat nur `FamiliarRecoverCount`, EXDSchema
  latest a1e24a0c). Wie viele mitruhen dürfen, legt das Lager fest (`XBMContentCamp`, Zeile als Brett gelesen,
  Unterzeile = Index des Lagers auf dem Brett, K14; 1 bis 4: erstes Brett 2, 2; zweites 2, 3; drittes 3, 3; Erstes
  Meisterbrett 2, 4; Zweites 1, 2, 3); nimmt das Fenster einen Klick nicht an oder wählt es dafür einen anderen ab,
  gilt für dieses Lager die kleinere Grenze. Ein ruhender Begleiter verliert sein Futter
  („Familiars that rest will lose current effects of feed", Addon 17657; „G2 Primafodder" gibt +30 % maximale LP,
  „Honey Simular" −25 % physische Verwundbarkeit, `XBMItem` Typ 3), ein gefallener wird nicht geheilt. *Was gilt:*
  Solange der Lauf nicht gerastet hat und die Rast nicht nötig ist, rät das Fenster, ohne Rast weiterzugehen, und
  wählt niemanden vor (K15, Bonus „Nicht gerastet“, *Lager*). Sonst wählt RSR vor, ruhen (`[3]`) oder gehen drückst
  du. Begleiter ruhen mit, solange deine LP nach der Rast die schwerste Strecke bis zur nächsten Rast tragen (A661;
  seine Meldung vom 07.11.2026, *Im Kampf*): Auf jedem Weg von hier zählt RSR die Kämpfe bis zur nächsten Campsite –
  auf einem Weg ohne sie bis einschließlich des Endkampfs – und nimmt den schwersten Weg. Was er verlangt, ist die
  kleinere von zwei Größen, die beide allein genügen (A1240): die *rohe Last*, jeder Kampf mit dem schwersten Schaden,
  den er dir je gemacht hat (*Last je Kampf*) – mit ihr stehst du die Strecke durch, auch wenn dich niemand heilt –,
  oder der *Bedarf* aus Nettoverlust und tiefster Senke je Kampf plus deine Trankschwelle (K15, „Woran ein leichtes
  Brett feststeht“, *Der Test*) – mit ihm bleibst du mit der Heilung der Begleiter über der Schwelle. Ein Zufallsfeld zählt mit seinem schwersten möglichen Kampf und
  nie als Campsite. Liegen deine LP nach der Rast darüber, darf deine Rast kürzer ausfallen als allein; kennt RSR
  einen Kampf auf diesen Wegen noch nicht oder kennt es die Wege nicht, musst du voll herauskommen. Unter dieser
  Bedingung die Zahl, die den Begleitern zusammen die meisten LP-Anteile bringt (Summe der Anteile ihrer maximalen LP,
  je Begleiter höchstens, was ihm fehlt), und dafür die stehenden, nicht vollen, die nach *Futter an der Rast* ruhen
  dürfen: zuerst ein knapper Endkampf-Heiler (K11, *Campsite*), dann, wem die Rast am meisten bringt, dann der kleinste
  LP-Anteil; bei gleicher Summe ruhen weniger. Sonst ruhst du allein. Das Fenster nennt die Strecke
  und ihre Last. *Futter an der Rast (A669):* Ruht ein Gefütterter, endet sein Futter – außer er aß ein
  Lilien-Simulakrum („Preserves the effects of feed when resting at a campsite"): Er ruht wie ein Ungefütterter und
  behält es. Aß er ein Lassi-Simulakrum („Completely restores HP at campsites"; consolegameswiki „Beast Feed",
  07.11.2026:
  „Satiety is reset and feed bonuses are lost if the familiar is restored at a campsite space, unless if they have been fed a Lily Simular"),
  füllt ihn die Rast ganz statt des Anteils. Ohne Lilie ruht er nur, wenn er danach mehr wirksame LP hat als jetzt –
  volle LP ohne sein Futter gegen seine LP jetzt durch den Schadensfaktor seines Futters (erlittener Schaden) –, denn
  sein Futter endet mit der Rast. Jeder andere Gefütterte ohne Lilie ruht nur, um nicht zu fallen (A1241): wenn seine
  LP den größten Verlust eines Einsatzes in den Kämpfen voraus nicht überstehen und nach der Rast ohne Futter
  überstehen. Was die Rast ihm bringt, zählt dann als LP danach weniger seine wirksamen LP jetzt; reicht der Anteil bei
  einer Zahl Ruhender nicht über die Grenze, ruht er dort nicht mit. Ob ein Begleiter, den die Rast ganz
  füllt, den Anteil der übrigen mitteilt, ist unbelegt: RSR rechnet deinen Anteil, als teile er mit (er zählt in n),
  und liest das Angebot des Spiels, als teile er nicht (der kleinere Gesamtanteil) – beides gibt dir eher zu wenig
  Rast als zu viel. Grund (Fall A669): Ohne diese Regel ruhte kein Gefütterter, auch keiner mit Lilie, deren einziger
  Zweck diese Rast ist, und ein Lassi-Begleiter bekam an der Rast nur den Anteil. *Gegenthese A669-1 (Lassi ohne
  Lilie):* Ruht er, verliert er für den Endkampf auch +30 % maximale LP und anderes Futter. Widerlegt in seinem Maß:
  Er ruht nur, wenn seine wirksamen LP danach höher sind; was das Futter an Schaden gibt, wiegt die Regel nicht –
  Preis: weniger Schaden, Sicherheit vor Schaden. *Gegenthese A669-2 (Teilen unbelegt):* Ob ein ganz gefüllter
  Begleiter den Anteil der übrigen teilt, ist unbelegt; RSR rechnet deinen Anteil geteilt und das Angebot ungeteilt,
  beides zur sicheren Seite. *Ausgeliefert, und nichts ändert sich?* Wenn vor einer Rast keiner gefüttert ist – K14
  empfiehlt Futter für den Endkampf, nach der letzten Rast –; dann trifft die Regel, was du selbst vorher fütterst.
  *Last je Kampf (A661):* Am Ende jedes Kampfs merkt sich RSR je Kampf (`XBMBattleDetail`-Zeile) den Schaden, den du
  genommen hast, als Anteil deiner maximalen LP ohne Ausrüstung – zurückgerechnet mit den Stücken, die du da trugst
  (maximale LP, erlittener Schaden, physische und magische Verwundbarkeit, Ausweichen, wie K10 Laden) –, auf ganze
  Prozent aufgerundet, über alle Sitzungen (gelernte Datei `CrucibleFightLoads.json`, Reiter
  „Crucible fights"). Gelesen wird der größte Wert je Rangstufe des Kaders, wo sie gemessen ist; der Höchstwert über
  alle Läufe, der nur steigt, ist der Rückfall („Gelernte Werte und der Rang der Begleiter“). Gelesen wird er mit der Ausrüstung von jetzt: mal (1 − erlittener Schaden), geteilt durch (1 +
  maximale LP). Die Verwundbarkeiten nach Art lässt die Lesung weg, weil die Datei die Art nicht trägt; sie
  überschätzt dann, nie unter. Deine eigene Heilung zieht sie nicht ab. Zum Schaden zählen die Treffer und die Ticks
  von Schaden über Zeit auf dir (A722). Das Spiel meldet die Ticks getrennt von den Treffern, und sie wiegen schwer: im
  Elitekampf von Brett 1 am 11.11.2026, Lauf 1, 147 LP aus Treffern und 138 aus Gift, Lauf 3 57 und 145. Was ein
  Schutz abfängt (K13) und was zu Kampfbeginn fällt, rechnet nur über die Treffer. Grund: Die Kämpfe liegen fest auf
  ihren Feldern (K14, „Der Weg aus den Blättern"), und der Endkampf ist schwerer als jeder davor – Brett 1 am
  07.11.2026 (ACT-Mitschnitt, Schaden auf dich je Kampf durch deine maximalen LP): 4, 18, 3 und 17 % (Elite), der
  Endkampf 35 %. Der schwerste bisherige Kampf hätte ihn halbiert, ein Mittel noch mehr. Je Treffer gleicht der
  Endkampf den Kämpfen davor – seine Zauber trafen dich mit 1 bis 9 % wie davor –, je Kampf nicht: Er dauerte doppelt
  so lange. *Anteil der Rast (A667):* Den Anteil liest RSR aus der Bestätigung, sobald sie offen ist: Gesamtanteil =
  gelesener Anteil × Teilnehmer, solange der Anteil unter 100 % liegt – darüber ist er gekappt und sagt nur
  „mindestens". Er gilt für dieses Lager sofort und wird je Brett gelernt, über alle Sitzungen der kleinste gelesene
  (gelernte Datei `CrucibleCampPools.json`, Reiter „Crucible campsites"): Zwei Lager eines Bretts können sich
  unterscheiden, und der kleinere überschätzt nie. Ohne Lesung gilt 90 %, der kleinste bekannte (Brett 1); ob ein
  anderes Brett weniger gibt, ist unbelegt – gibt eines weniger, rechnet RSR dort bis zur ersten Lesung mit zu viel
  Rast, und ein Begleiter ruht mit, den deine LP danach nicht tragen. Jeder Teilnehmer bekommt den Gesamtanteil
  geteilt durch die Teilnehmer, höchstens 100 %. Fall A667: Mit einer Lesung für jedes Brett und jedes Lager, ohne
  Kappung, hätte RSR nach dem Meisterbrett auf Brett 1 mit einem Begleiter 75 % statt 45 % erwartet – ein Begleiter
  mehr ruht, und du kommst mit 30 % deiner LP weniger heraus, als die Rechnung trägt. Grund der Regel: Eine zu kleine
  Rast lässt einen Begleiter weniger heilen, eine zu große lässt dich zu schwach in den nächsten Kampf. Futter liest
  RSR aus den Werten des Fensters (`ReaderXBMPetParty.FedCurrent`, ECommons, Werkzeugquelle; Daedalus liest dieselbe
  Stelle); stimmen deren LP nicht mit denen des Agenten überein, wählt RSR nichts. Beim Öffnen springt die Auswahl
  kurz auf den ganzen Kader (Daedalus, im Spielbetrieb); RSR handelt erst, wenn sie einen GCD lang steht. Ändert er
  sie danach von Hand, bleibt sie für dieses Lager. Einstellung
  „Pick who rests with you at a Crucible campsite (Crucible only)", ab Werk an. Das Fenster „RSR - Crucible campsite"
  zeigt diese Vorauswahl mit Grund; an der letzten Campsite vor dem Endkampf empfiehlt es dazu, wer für ihn mitruht
  (K14, A631, sein Vorschlag vom 06.11.2026). *Beispiel:* Du bei 75 %, Fledermaus 20 %, Fliegenfalle 40 %, Schleim
  90 %, Lager für zwei: Mit zweien bekommst du 30 % (voll) und die beiden ersten je 30 %, zusammen 60 % für die
  Begleiter; mit einer nur 45 %. RSR wählt Fledermaus und Fliegenfalle. Du bei 40 %, Strecke bis zur nächsten Rast
  55 %: Mit einem kommst du auf 85 %, mit zweien auf 70 % – beides über 55 %; RSR nimmt zwei. Kennt RSR einen Kampf der
  Strecke noch nicht, ruhst du allein und kommst voll heraus statt mit einem auf 85 %. *Im Kampf (seine Lage,
  07.11.2026, Brett 1):* Lager für zwei, du bei 876 LP (rund 68 %), Goobbue 55 %, Spriggan 116/491 (24 %). Mit einem
  kommst du voll heraus, mit zweien auf 98 %. Mit der Bedingung „voll herauskommen" ruhte nur der Goobbue, und er
  setzte den Spriggan von Hand dazu (Fall A661). Mit den Lasten seines Laufs vom 07.11.: Auf Zug 3 liegen rechts bis
  zur Campsite auf Zug 7 die Kämpfe auf Zug 4 und 6 (3 + 17 = 20 %), links über den Schatz bis einschließlich des
  Endkampfs 55 % – 98 % liegen darüber, Goobbue und Spriggan ruhen, der Spriggan steht danach bei 54 %. Auf Zug 7 (nur
  noch der Endkampf, 35 %) ebenso. *Verworfen:* (a) „Use HP potions below this HP" als Grenze: Bei 13 % brächte dich
  eine Rast zu zweit auf 58 %, über jede übliche Trankschwelle – genau Daedalus' Feldfall vom 25.10.2026 (Rast mit dem Goobbue
  bei 13 %, Tod im nächsten Kampf). (b) Trankschwelle plus größter bisheriger Verlust je Kampf: ein Kampf statt der Strecke,
  und der größte bisherige unterschätzt den Endkampf (*Last je Kampf*). (c) Daedalus' feste 50 %: eine Zahl ohne
  Herleitung, nur ein Begleiter, und zwischen 50 und 55 % kämst du nicht voll heraus. (d) Voll herauskommen, immer
  (A564): Du kommst nie schlechter heraus als allein, aber ein Begleiter auf 24 % bleibt draußen, wo dir 2 % fehlen,
  die keine Strecke braucht – seine Meldung. (e) Jeder Kampf so schwer wie der schwerste gemessene: unterschätzt den
  Endkampf (*Last je Kampf*). (f) Bis zum Endkampf statt bis zur nächsten Rast: Die nächste Rast heilt dich allein um
  ihren Anteil (Brett 1: 90 %), bis dorthin musst du tragen; der Weg über den Schatz zählt den Endkampf ohnehin mit.
  *Gegenthese 1:* Bei 54 % und einem Begleiter auf 5 % kämst du allein auf 100 %, mit ihm auf 99 %, und er gewönne
  45 %. Widerlegt (A661): Er ruht mit, sobald die Strecke weniger als 99 % kostet; nur auf einem Brett, dessen Kämpfe
  RSR noch nicht kennt, ruhst du allein (er geht mit 5 % in den nächsten Kampf; K8 und K9 bleiben, und mit einem Klick
  nimmt er ihn dazu).
  *Gegenthese A661-1:* Ein Kampf trifft dich schwerer als je zuvor. Dann kommst du tiefer an als in jedem früheren
  Lauf; die Heilgegenstände (K8) bleiben, und RSR merkt sich den neuen Höchstwert. Die Strecke zählt jeden Kampf mit
  seinem schwersten Lauf, zusammen also schwerer als jeder einzelne Lauf. *Gegenthese A661-2:* Du nimmst den
  leichteren Weg. Dann war die Bedingung strenger als nötig; ein Begleiter ruht dann nicht mit, wo es der leichtere
  Weg erlaubt hätte – Preis klein, Richtung sicher. *Gegenthese A661-3:* Die Begleiter heilen dich im Kampf; der
  gelernte Schaden ist ohne deren Heilung gerechnet und überschätzt also, was du verlierst. Widerlegt (A1240): Der Weg
  rechnet deshalb mit Nettoverlust und
  Senke, die die Heilung der Begleiter einschließen (Weg, *Felder*, A721), und die Rast nimmt diesen Bedarf plus Trankschwelle, wo er kleiner ist als die
  rohe Last. *Im Kampf:* Auf Brett 1 lag die rohe Last des Endkampfs bei 60 %, seine Senke bei 12 % (K15); mit einer
  Trankschwelle von 40 % verlangt die letzte Rast 52 statt 60 %. Kommst du mit einem Begleiter auf 55 %, ruht der
  Endkampf-Heiler mit und geht mit bis zu 45 % seiner LP mehr in den Endkampf. *Verworfen:* nur der Bedarf mit
  Trankschwelle – vor den Kämpfen 3 und 5 (Senke 23 %, roh 22 und 21 %) verlangte er 63 statt 43 %, und Begleiter
  ruhten dort seltener als mit der rohen Last, die dich schon ohne jede Heilung trägt; nur der Bedarf ohne
  Trankschwelle – ein Treffer über dem je gemessenen tötete dich. *Preis:* Fällt die Heilung der Begleiter aus, weil
  ein Heiler fällt, kommst du tiefer an als gerechnet; der Abstand ist dann die Trankschwelle, unter der der
  Heilgegenstand geht (K8). *Gegenthese A661-4:* Ein Kampf, in dem
  du fielst, steht mit dem Schaden bis zu deinem Fall in der Datei, also mit rund einer vollen Leiste; jede Strecke
  über ihn verlangt danach volle LP. Nicht widerlegt, Preis benannt: Ein Kampf, der dich einmal ganz geleert hat, kann
  es wieder; die Begleiter ruhen dort seltener mit. Der Reiter „Crucible fights" zeigt den Wert; die Datei löschst du
  von Hand, wenn du anders spielst. *Gegenthese 2:* Der am meisten verletzte ist nicht unbedingt der, den ein späterer
  Kampf braucht – das beantwortet erst K11 („Was die Sonde zeigt“). *Gegenthese 3:* Ein gefütterter Begleiter mit
  wenig LP bleibt draußen, obwohl die Rast ihn retten könnte. Widerlegt (A1241): Er ruht, wenn der
  nächste Einsatz ihn sonst fällen kann und die Rast ihn darüber hebt (*Futter an der Rast*). *Im Kampf:* Ein Begleiter
  mit G2 Primafodder (maximale LP +30 %) steht bei 5 % davon, also 6,5 % seiner LP ohne Futter; ein Lager für zwei auf
  Brett 1 gibt ihm 30 %, danach 36,5 % (meine Rechnung). Kostet ein Einsatz 25 %, bliebe er mit 6,5 % für den Rest des
  Bretts vom Horn oder fiele; mit 36,5 % kommt er wieder. *Verworfen:* ruhen, sobald die wirksamen LP steigen – ein
  Begleiter mit Schadensfutter bei 80 % gäbe es für 20 % LP her, die kein Einsatz verlangt. *Preis:* Schaden und
  Schutz aus dem Futter eines Begleiters, der sonst nicht kämpfte. *Ausgeliefert, und nichts ändert sich?* Solange kein
  Verlust eines Einsatzes gemessen ist: Dann ist die Gefahr unbelegt, und das Futter bleibt.
  *Nullvariante:* RSR wählt nichts vor (Einstellung aus), du wählst selbst; beim Öffnen steht dann der ganze Kader in
  der Auswahl (Daedalus, im Spielbetrieb). Sie war der Stand bis zu seiner Vorgabe vom 05.11.2026 (Spielerlebnis vor
  der Umsetzung, A564) und bleibt als Stellung der Einstellung.
  *Abwägung im Kampf:* Die gebaute Wahl stärkt die Begleiter, die die Rast am meisten heilt, solange deine LP danach die
  Strecke bis zur nächsten Rast tragen. Schwäche: Fällt ein Heiler, trägt nur noch die Trankschwelle (*Gegenthese A661-3*). Chance: Jede
  Lesung des Anteils und jeder gemessene Kampf schärft die Strecke. Bedrohung: Ein Brett, das weniger Rast gibt als 90
  %, bis zu seiner ersten Lesung (*Anteil der Rast*). (0) teilt die Rast auf den ganzen Kader, (a), (c) und (d) setzen
  eine Grenze ohne die Strecke, (b) und (e) unterschätzen den Endkampf, (f) verlangt LP über die nächste Rast hinaus. Es
  überwiegt die gebaute Wahl.
  *Falsifikation:* (1) *Kein Defekt ohne Vorauswahl:*
  widerlegt – ruhen alle mit, teilt die Rast ihren Anteil auf alle (*Mechanik*), und du gehst mit weniger LP in den
  nächsten Kampf, gleich ob die Strecke sie verlangt; eine Wahl ohne die Strecke führte in Daedalus' Feldfall vom
  25.10.2026 in den Tod (*Verworfen* (a)). (2) *Option falsch:* ein Heiler, der in der Strecke
  fällt, und ein Kampf, in dem du fielst – nicht widerlegt, mit Preis unter *Gegenthese A661-3* und *Gegenthese
  A661-4*. Mit einer Trankschwelle von 50 % (ab Werk) bleibt auf Brett 1 die rohe Last die kleinere Größe (60 gegen
  62 %); dort ändert der Bedarf nichts.
  (3) *Ausgeliefert, und nichts ändert sich?* Wenn die LP im Fenster nicht mit denen des Agenten übereinstimmen (RSR
  wählt nichts), wenn du die Auswahl danach von Hand änderst, oder auf einem Brett, dessen Kämpfe RSR noch nicht
  kennt – dann ruhst du allein und kommst voll heraus.
- *Laden, gebaut (A569):* Das Ladenfenster `XBMContentsItemShop` führt deine Marken, je Angebot gezeigt,
  `XBMItem`-Zeile, Preis, ermäßigt und verkauft, dann deine Gegenstände und deine Ausrüstung (ECommons
  `ReaderXBMContentsItemShop`, Werkzeugquelle; Daedalus 74659a6 liest dieselben Stellen, Aufnahme 22.10.2026, und
  kauft Zeile r mit dem Rückruf `[2, r]`). Gegenstände hältst du höchstens zehn
  (`InstanceContentCrucibleOfTheUnbroken`, zehn Plätze), Ausrüstung ebenso (zehn Plätze im Fenster; Daedalus: das
  Spiel lehnt ein elftes Stück ab). Ausrüstung wirkt ohne Zutun bis zum Ende des Laufs, Gegenstände verbraucht K8. Die
  Art steht im Blatt (`XBMItemType`: „Beast Gear", „Crucible Item", Futter). *Noch leeres Fenster:* Öffnet sich der
  Laden, bevor das Spiel seine Werte gefüllt hat, wirft ECommons' Leser `ArgumentOutOfRangeException`. RSR wartet dann
  einen Frame auf die gefüllten Werte, wie beim Futter. Grund (Fall A764): Ohne das Warten brach die Ausnahme die
  Dienste des Beastmasters für den Frame ab, Schatz und Route eingeschlossen (am 08.11.2026 fünfmal). *Marken und
  Preise* stehen als Text im Fenster, mit dem Tausendertrenner der Client-Sprache: „1.421" im deutschen, „1,421" im
  englischen Client. RSR liest die Ziffern der ersten Zahl, gleich welcher Trenner zwischen ihren Dreiergruppen steht
  (A657). Grund: ECommons' `FirstNumber` kennt nur das Komma und las „1.421" als 1; im deutschen Client sah RSR ab
  1000 Marken eine einzige und meldete „Nothing here adds safety within your tokens and slots" (sein Bild vom
  07.11.2026: 1421 Marken im Spiel, „1 tokens" im Fenster). Außer Marken, Preisen und dem Anteil der Rast in der
  Bestätigung (*Anteil der Rast*) stammen alle Zahlen, die RSR aus Text liest, aus den englischen Blättern. *Woher RSR
  weiß, was du trägst (A808):* Vier Fenster des Bretts führen deine Ausrüstung im selben Aufbau, zehn Plätze zu je
  fünf Werten (getragen, –, Symbol, Zeile in `XBMItem`, Name): der Haupt-HUD (`XBMContentsMainHUD`, ab Wert 60,
  „Bestienausrüstung"), das Schatzfenster (`XBMContentsTreasure`, ab 75), die Beute nach einem Kampf
  (`XBMContentsBooty`, ab 78) und der Laden (`XBMContentsItemShop`, ab 205) – gelesen in seinen Spuren vom 11. bis
  14.11.2026, je Fenster derselbe Opferring auf Platz 1. Mit jeder Auffrischung eines dieser Fenster gilt seine Liste;
  was RSR aus einem Schatz nimmt, zählt dazu, bis ein Fenster es listet (eine Auffrischung kann noch die Liste von
  vorher zeigen); danach gilt allein das Fenster (A1697), sonst belegte ein später verkauftes Stück für den Rest des Laufs einen
  Platz, und der Laden riete zu einem Tausch, wo einer frei ist. Jede Änderung geht in die Spur („crucible gear held: …"). *Warum:* Ohne diese Fenster kennt RSR nur,
  was der letzte Laden zeigte und was es selbst aus Schätzen nahm; Ausrüstung aus der Beute, aus einem von Hand
  genommenen Schatz oder von Hand gekauft nach dem letzten Lesen fehlt. Am 14.11.2026 um 14:43 (Lauf seiner Meldung
  „es wurde ein equipment gegenstand vorgeschlagen, der bereits vorhanden war") und um 17:33 empfahl der Schatz den
  Ring der Heilung, den das Schatzfenster schon als getragen führte, und Schatz, Lager, Weg und Gegenstände rechneten
  ohne Lichtring und Mithril-Sollerets. Das Fenster zur Entscheidung ist selbst eines der vier: Laden und Schatz
  entscheiden mit der Liste, die sie gerade zeigen. *Was du trägst, steht nicht zur Wahl:* Ein Laden listet auch
  Ausrüstung, die du schon trägst, und das Spiel lehnt ihren Kauf ab
  („Du besitzt die Mithril-Rüstung bereits und kannst den Gegenstand deshalb nicht erwerben", sein Bild vom
  07.11.2026). Ein Angebot, dessen `XBMItem`-Zeile unter deiner Ausrüstung steht, fällt deshalb aus Kaufliste und
  Schatz-Skala (A657). Grund (Fall A657): Ohne den Ausschluss rechnete die Liste es als zweites Stück auf das erste
  (erlittener Schaden −15 % zweimal) und empfahl die Mithril-Rüstung für 858 Marken, die du trugst; „Buy" endete an
  der abgelehnten Zeile. *Was gilt:* Solange der Laden offen ist, zeigt das Fenster „RSR - Crucible shop" eine
  Kaufliste mit Preis und Grund je Posten; „Buy" kauft sie Zeile für Zeile, geprüft am Verkauft-Merker, und jede erst,
  wenn die Liste sie mit dem Bestand nach den vorigen Käufen noch empfiehlt (A1061,
  „Nichts verkaufen, was eben gekauft wurde, und nichts ohne Ertrag“). Fragt das Spiel nach, wartet RSR auf deine
  Antwort: nach Ja die nächste Zeile, nach Nein endet der Kauf; ebenso, wenn das Spiel eine Zeile nicht annimmt (ob
  der Kauf nachfragt, ist unbelegt – BeastHelper be40a1e beantwortet eine Kaufrückfrage,
  „noch nicht im Spiel bestätigt"). Ohne den Klick kauft RSR nichts (wie K7, Entscheidung C in A533: ein Schritt, den
  keiner zurücknimmt, nur auf deinen Wunsch). Das Fenster steht, solange der Laden offen ist, auch wenn die Liste leer
  ist, mit dem Grund; jede neue Liste geht ins `DefenseTrace.log`. Solange in diesem Lauf nichts gekauft ist und du
  den Weg trägst, empfiehlt die Liste nur den Schutz gegen einen Zustand, der unabhängig von den LP tötet (K15, Boni
  „Keine Marken ausgegeben“ und „Keine Ausrüstung“, *Laden*); vergibt das Brett Talerregen, kauft sie nur aus den
  Marken über der Rücklage dafür (K15, „Haushalt bis zum Endkampf“, Regel 2). Sonst gilt die Liste, Sicherheit zuerst,
  solange Marken und Plätze reichen – 1, 2 und 4 zuerst, danach vor der ersten Messung 3, 5 und 6 in dieser
  Reihenfolge, ab ihr auf einer Skala (A659, *Eine Skala, sobald ein Kampf gemessen ist*):
  1. Ein zweites Leben, solange du keines hältst: Ring of Sacrifice oder ein Gegenstand mit Reraise.
  2. Gegen jeden Zustand der noch erreichbaren Kämpfe (K11, *Noch erreichbar*), der mit dem Tod endet (Wirktext nennt
     KO oder den Tod: Verhängnis, Steinfluch – Status 5421, 437), eine Resistenz oder ein Serum, sofern nichts
     Gehaltenes ihn deckt. Grund: Gegen ihn helfen weder LP noch Minderung.
  3. Schutzausrüstung vor der ersten Messung, nach deinen wirksamen LP: (1 + maximale LP) / ((1 − erlittener
     Schaden) × (P × (1 − physische Verwundbarkeit) × (1 − Ausweichen) + M × (1 − magische Verwundbarkeit) + S)),
     über alle Stücke multipliziert. P, M und S teilen eine volle Leiste je Kampf nach Stärke und Intelligenz der
     Gegner des Bretts im Blatt (meine Zuordnung: Stärke trifft physisch, Intelligenz magisch; ohne Brett alle Kämpfe
     des Crucible). Heilung am Kampfende (Ring of Curing) und Mehrheilung zählen hier nicht: Ohne gemessenen Kampf
     kennt RSR weder deine eigene Heilung noch die Kämpfe bis zum nächsten Lager und zählt nur den schwersten Kampf;
     Heilung am Kampfende wirkt erst danach, Schutz geht vor. Ab der ersten Messung wiegt die Skala (*Eine Skala,
     sobald ein Kampf gemessen ist*) Ausrüstung, Heil- und Schutzgegenstände zusammen, Heilung am Kampfende
     eingeschlossen.
     Ausweichen zählt als Chance, einem physischen Treffer zu entgehen; gestapelte Stücke multiplizieren (meine
     Ableitung). Gemessen an deinen Mitschnitten, wirkt es auf Auto-Angriffe etwa im Maß des Werts und nicht auf Magie
     (A1016). Was die Skala nicht zählt und warum, steht unter „Wirkungen außerhalb der Skala“.
     Gesucht wird über jede Startwahl: je Angebot einmal als erstes gesetzt, danach Stück für Stück das mit dem
     größten Gewinn je Marke; von allen so gefundenen Auswahlen gilt die beste, bei Gleichstand die billigere. Die
     Zeile nennt, was das Stück an Bewegung oder Aktionstempo kostet (Genji Armor: Bewegung −20 %; Ice Shield: Slow
     +10 %), gegengerechnet mit deiner übrigen Ausrüstung (Mystic Boots: Bewegung +50 %).
  4. Gegen jeden übrigen Zustand der noch erreichbaren Kämpfe (K11, *Noch erreichbar*), der dir die Kontrolle nimmt
     (Versteinerung, Albtraum, Verwirrung, Hysterie), eine Resistenz oder ein Serum, sofern nichts Gehaltenes ihn deckt.
     Blind (5381, 5389) nicht: Es senkt nur deine Trefferquote. Paralyse und Gift nicht hier, sondern nach ihrer
     gemessenen Wirkung (*Zustände, die nur manchmal sperren oder Schaden machen*).
  5. Heiltränke, der stärkste zuerst, bei Gleichstand der billigere.
  6. Schutzgegenstände: Minderung nach ihrem Anteil, Abwehr physischer, Reflexion magischer Angriffe, diese nur bei
     gemessener Abwehr (*Reflexion nach gemessener Rate*).
  *Eine Skala, sobald ein Kampf gemessen ist (A659, A656):* Nach 1, 2 und 4 wählt RSR Ausrüstung, Heilgegenstände und
  Schutzgegenstände zusammen auf der Skala des Schatzes (K13, „Eine Skala für Ausrüstung und Gegenstände"): der Anteil
  deiner LP, den jedes Angebot über die Kämpfe bis zum Endgegner bringt. Den physischen, magischen und sonstigen Teil
  deines Schadens misst RSR nach der Angriffsart der treffenden Aktion (`Action.AttackType`: Hieb bis Schuss physisch,
  Magie magisch, alles andere sonstig – dieselbe Zuordnung wie Tankbuster und K8), zurückgerechnet auf die Zeit ohne
  deine gehaltene Ausrüstung, in diesem Gebiet, sonst im Lauf. Gewählt wird Stück für Stück das mit dem größten Wert
  je Marke, neu gerechnet nach jedem Stück (Ausrüstung auf die gewählte, Tränke auf die gewählten), über jede
  Startwahl wie in 3; von allen Auswahlen gilt die mit dem größten Wert, bei Gleichstand die billigere. Das
  Bestien-Ausdauermittel zählt hier mit seinem Heilanteil, weil K8 es unter der Trankschwelle nimmt (A973, K8 Regel 1). Ein
  Heilgegenstand zählt höchstens, was du noch heilen kannst: die Kämpfe auf dem schwersten Weg bis einschließlich des
  Endkampfs, jeder mit seiner Last je Kampf (K10, „Campsite", A661), ein noch ungelernter so schwer wie dein
  schwerster gemessener, eine ungelernte Elite oder ein ungelernter Endkampf mit einer vollen Leiste (A1214), plus was dir jetzt fehlt, abzüglich der Heilung, die du schon hältst und die die Auswahl
  schon nahm. Grund (Fall A659): Mit jeder Ausrüstung mit messbarem Gewinn vor jedem Trank empfahl RSR im Laden auf
  Zug 8 von Brett 1 (nur noch der Endgegner, 07.11.2026) die Mithril-Rüstung für 858 Marken mit „+4 %"; der
  Bestien-Heiltrank I für 35 Marken bringt 10 %, sofern du sie noch heilen kannst. Die Obergrenze verhindert das
  Gegenteil, zehn Tränke für drei Kämpfe zu 18 %. *Nur was K8 benutzt (A796, seine Vorgabe vom 14.11.2026:
  „entweder sinnvoll nutzen, oder nicht zum kauf vorschlagen"):* Ein Gegenstand zählt höchstens den Teil dieses
  Bedarfs, den K8 oder der Weg mit ihm wirklich deckt, und der Laden fragt dafür dieselben Prüfungen, nicht ein Modell
  von ihnen (A804). Ein Mittel, das dir einen Zustand auflegt, zählt als Heilung nur, wo K8 es nimmt (*Ungezähmte
  Mittel*): das Ungezähmte Bestien-Ausdauermittel nie, weil gegen Pollen keine Ausrüstung feit. Heil- und
  Schutzgegenstände: solange K8 sie für einen Bonus zurückhält (`KeepsNoItemBonus` – ein
  Gegenstandsbonus steht auf dem Spiel, und der Weg ist ohne sie getragen), nur den Teil, der dich unter deine
  Trankschwelle („Use HP potions below this HP") brächte – über ihr nimmt K8 sie dann nicht. Sonst – Bonus verwirkt,
  Weg nicht getragen oder ungemessen – nimmt K8 Schutz gegen jeden angekündigten Treffer (er zählt voll) und trinkt im
  Endkampf jede Heilung, die nicht überheilt, im Fenster vor seinem Ende (A664, A1011; sie zählt bis zum ganzen Bedarf
  des Wegs).
  Rauchbomben setzt der Weg ein, nur wo der Kampfweg unsicher ist – sie zählen den Teil des Netto-Bedarfs des Wegs
  (`CarriesToFinal`, A709), der über deine LP, die gehaltene und schon gewählte Heilung und die Kämpfe hinausgeht, die
  gehaltene Bomben schon ersparen; ist ein Kampf ungemessen, nach dem rohen Bedarf mit der schwersten Last (der Weg
  setzt einen gewöhnlichen Kampf nur auf einem Brett ohne gemessenen Kampf mit dem Mittel an – die Bombe zählt dann
  höchstens etwas zu viel; A805). *Preis:* Die
  Rast am Lager und die Wahl des besseren Wegs an einer Gabelung rechnet der Wegtest des Ladens nicht ein (er nimmt
  den schwersten Weg ohne Rast), der Weg selbst schon – vor einem Lager oder einer Gabelung zählt eine Bombe höchstens
  zu viel. Das gilt unter jedem Ziel des Laufs – Level, Safe win, Score (K7, „Ziel des Laufs“). Was du über der
  Schwelle hast, zieht RSR vom Bedarf ab: max(0, Bedarf − (deine LP jetzt − Schwelle) − gehaltene Heilung). Ausrüstung
  wirkt ohne Zutun und bleibt auf der Skala; damit geht bleibende Ausrüstung vor Verbrauchsmitteln, wo der Weg dich
  nicht unter die Schwelle bringt. *Im Kampf (14.11.2026, Brett 2, erster Laden):* Ein Kampf kostete dich 4 %, sieben
  lagen vor dir; RSR empfahl Bestien-Heiltrank II, Bestien-Pulver II und ein Grimoire, am Ende lagen drei Grimoires,
  zwei Tränke III und ein Trank IV ungenutzt. Mit der Regel empfiehlt der Laden dort nur Ausrüstung. *Gegenthese:* Ein
  Kampf schwerer als jeder gemessene bringt dich doch unter die Schwelle. Teilweise widerlegt: Ein gemessener Kampf
  zählt mit seiner schwersten Last, ein ungemessener gewöhnlicher so schwer wie dein schwerster gemessener; ein Kampf
  über allen Messungen trifft dich ohne gekauften Trank, die gehaltenen Gegenstände und die Heilung unter der Schwelle
  bleiben.
  *Ungelernte Elite und Endkampf (A1214):* Ein Elite- oder Endkampf, den RSR noch nicht gemessen hat, zählt im Laden
  und in der Empfehlung des Wegs mit einer vollen Leiste deiner LP, wie Punkt 3 vor der ersten Messung und die
  Campsite („musst du voll herauskommen“). Elite heißt jedes Feld, das das Brettblatt als Elite führt, auch als
  Möglichkeit eines Zufallsfelds (`CrucibleRoute.IsHeavyBattle`). Grund: Im ersten Lauf eines Bretts ist der Endkampf
  ungelernt; auf Brett 1 am 07.11.2026 kostete er dich 35 %, der schwerste Kampf davor 18 % (K10, „Campsite“, *Last je
  Kampf*). Mit dem schwersten gemessenen gerechnet empfahl der Laden rund die Hälfte der Heilung, die er verlangt, und
  der Weg nannte einen Abzweig ohne Rast sicher, der es nicht war. Preis: im ersten Lauf eines Bretts mehr Marken in
  Heilung und öfter die Rast; ab dem ersten gemessenen Endkampf zählt seine eigene Last. *Optionen:* (0) Nullvariante,
  der schwerste gemessene – zu leicht, wie gezeigt. (A) ein gelerntes Verhältnis Endkampf zu schwerstem Kampf über die
  anderen Bretter – auf einem neuen Brett unbelegt, und ein zu kleines Verhältnis brächte denselben Fehler zurück; vor
  dem ersten gemessenen Endkampf gäbe es keins. (B) gebaut: die volle Leiste. Es überwiegt (B), weil der Fehler von (0)
  und (A) LP kostet, der von (B) nur Marken und eine Rast im ersten Lauf. *Falsifikation:* (1) *Kein Defekt:*
  widerlegt durch Brett 1 (35 % gegen 18 %). (2) *Option falsch – eine volle Leiste blockiert jeden Weg:* Nein; der Weg
  vergleicht Abzweige, und eine volle Leiste vor dem Endkampf verlangt die Rast davor, wie die Campsite es ohnehin
  tut; der Laden kauft Heilung bis zur Obergrenze der Marken. (3) *Ausgeliefert, und nichts ändert sich:* auf einem
  Brett, dessen Endkampf schon gemessen ist; dort gilt seine Last.
  *Warum Zustände mit Kontrollverlust vor der Skala (A659):* Schritt 4 deckt, was LP und Minderung nicht abfangen: Wer
  nicht handeln kann, heilt, schützt und weicht nicht. Die Skala wiegt nur LP.
  *Zustände, die nur manchmal sperren oder Schaden machen (A1255):* Paralyse („sometimes preventing the execution of
  actions“, 5382, 5388) und Gift (5140, 5141) nehmen dir die Kontrolle nicht; ihr Preis ist in LP messbar.
  - *Paralyse* bringt auf der Skala nichts. Gemessen in 26 ACT-Mitschnitten bis zum 22.12.2026: 8 Paralysen in 51
    Kämpfen, deren Gegner sie zufügen, zusammen 1 bis 3 s je Kampf (Zweites Meisterbrett: ein Kampf, 15 s). Unter
    Paralyse lagen zwischen zwei Waffenfertigkeiten im Mittel 2,77 s statt 2,50 s (27 gegen 358 Abstände), also rund
    10 % weniger Aktionen (Abstände über 4 s nicht gezählt: Laufen und Pausen). Das sind Zehntelsekunden je Kampf. Selbst
    wenn sie den ganzen Kampf stünde, dauerte er ein Zehntel länger und kostete ein Zehntel seiner Last mehr – bei einer
    Last von einer vollen Leiste so viel, wie der kleinste Trank heilt.
  - *Gift* zählt mit 4 % deiner LP je Kampf, dessen Gegner es zufügen: gemessen 5,2 % im Mittel gegen das
    Keimling-Ebenbild (24 Kämpfe, 43 Vergiftungen, höchstens 26 %) und 2,6 % gegen Borgny (30 Kämpfe). Eine Resistenz
    aus Ausrüstung zählt es über den schwersten Weg bis zum Endkampf, ein Serum einmal (180 oder 300 s, ein Kampf);
    trägst oder hältst du schon einen Schutz dagegen, nichts. Ein Gegengift zählt seine Heilung (25 %), solange ein
    solcher Kampf vor dir liegt: K8 nimmt es, sobald Gift auf dir steht.
  - *Tausch und Verkauf* folgen derselben Wertung: Unverkäuflich ist nur, was gegen Kontrollverlust oder Tod schützt.
  - *Optionen:* (0) Beide vor der Skala kaufen. Am 14. und 18.12.2026 nannte die Liste die Genji-Handschuhe für 1.190
    Marken als Schutz gegen Paralyse, am 20.12.2026 ein Serum für 110; die Handschuhe kosten so viel wie mehrere
    Heilgegenstände, gegen einen Verlust von Zehntelsekunden. (A) Beide streichen: Gift kostet auf dem Ersten Meisterbrett
    in bis zu drei Kämpfen je 4 %, das ist messbar. (B) Den Verlust je Kampf lernen: dieselbe Entscheidung mit einer
    weiteren gespeicherten Tabelle, verfälscht durch jeden getragenen Schutz. (C) Gebaut: Paralyse ohne Wert, Gift mit
    seinem gemessenen Anteil auf der Skala.
  - *Abwägung im Kampf:* (C) stärkt: Marken gehen an Heilung und Rüstung, die jeden Kampf wirken. Schwäche: Eine
    Paralyse kann genau die Aktion treffen, die dich schützt; sie kommt dann einen Moment später, bei rund 10 % und 1
    bis 3 s je Kampf in weniger als einem von hundert Fällen je Aktion. Chance: Die Handschuhe zählen weiter mit ihrem
    Schaden (+12 %). Bedrohung: ein Kampf des Zweiten Meisterbretts mit dauernder Paralyse; ihr Höchstpreis ist oben
    beziffert. Es überwiegt (C).
  - *Falsifikation:* (1) *Kein Defekt – Daedalus nennt Schutz gegen Paralyse auf dem Zweiten Meisterbrett zwingend und
    Giftschutz auf dem Ersten entscheidend* (74659a6, Brettführer, Werkzeugquelle): Für das Erste widerlegt die Messung
    die Größe (4 % je Kampf). Für das Zweite liegt nur ein Kampf vor; er stützt die Behauptung nicht, und der
    Höchstpreis begrenzt den Irrtum. (2) *Option falsch – die Messung enthält Kämpfe mit getragenem Schutz:* möglich,
    die Mitschnitte zeigen die Ausrüstung nicht. Der Höchstpreis der Paralyse hängt nicht davon ab. (3) *Ausgeliefert,
    und nichts ändert sich:* wo der Laden weder Resistenz noch Serum anbietet, oder wo ein solches Stück auch auf der
    Skala gewinnt.
  *Gegenthese (Vorrat für spätere Läden):* Marken, die jetzt in Tränke gehen, fehlen einem besseren Angebot später.
  Teilweise beantwortet (A1009): Der Laden kauft Gegenstände der Skala nur in die Plätze, die der erwartete Zufluss
  der Beute frei lässt, und zieht dessen Heilung vom Bedarf ab („Plätze über das Brett“). Die Marken gehen damit öfter
  an den letzten Laden vor dem Endkampf, der den Bestand kennt. Was ein späterer Laden anbietet, steht nirgends.
  Nie in dieser Liste: Futter (die Rast beendet es, K10, „Campsite") und Ausrüstung, die dir selbst einen Zustand
  zufügt (Thunder Axe: Betäubung, Demonic Helm: Verhängnis, Flame Knife: Chains of Condemnation, Wind Mask: Keen Edge,
  Schaden über Zeit auf dir), wie K8 nie einen Gegenstand nimmt, der dir einen Zustand zufügt. Futter für den Endkampf
  empfiehlt das Fenster getrennt darunter, für die freien Futterplätze der Begleiter des Endkampfplans (K14, A631,
  A657, sein Vorschlag vom 06.11.2026) – solange der Lauf nicht gefüttert hat und Futter nicht nötig ist, keines (K15,
  Bonus „Nicht gefüttert“, *Futter*). Ausrüstung ohne Gewinn auf der Skala fällt heraus; ein Stück mit Gewinn und
  Verlust zählt mit beidem (Empress Hairpin: Ausweichen +10 %, maximale LP −8 % – bei deinem gemessenen physischen
  Anteil von 55,5 % ein Verlust, Schaden je LP mal 1,03 ohne ihre Rehabilitation; meine Rechnung, Anteile unter
  „Wirkungen außerhalb der Skala“). Schaden um seiner selbst willen empfiehlt die Liste nicht: Angriffswerte zählen
  nur, soweit sie dich schützen (K13, *Tempo: Angriffswerte auf derselben Skala*); was du dazu kaufst, nutzt K8.
  Einstellung „Recommend what to buy in a Crucible shop (Crucible only)", ab Werk an; sie zeigt das Fenster, kaufen
  tut der Knopf.
  *Belege der Skala:* Daedalus 74659a6 im Feld:
  „Every Crucible death so far was HP attrition (no healing, HP carried between battles)";
  „Your HP does not refill between a board's battles and your death ends the board" (v0.1.104). Seine Messung vom
  04.11.2026 (K11) zeigt dasselbe an den Begleitern.
  *Beispiel:* Ein Brett, dessen Endkampf Verhängnis zufügt, und die Todesrüstung (Doom Resistance +100 %) im Laden:
  Sie kommt vor jeder Ausrüstung der Skala (Schritt 2).
  *Verworfen:* (a) ungefragt kaufen (Daedalus' Autopilot): Marken sind auch Punkte (Coin Clutcher, Rolling in Riches),
  und was du sparst, entscheidest du. (b) Nur anzeigen ohne Knopf: Jede Zeile wäre ein eigener Klick und eine
  Rückfrage mehr; der Knopf kostet nichts, solange er nur auf Wunsch kauft. (c) Schaden um seiner selbst willen
  mitempfehlen: Sicherheit zuerst. Angriffswerte zählen nur als Schutz, über das Tempo auf dem Teil deiner Last aus
  Auto-Angriffen (K13, *Tempo: Angriffswerte auf derselben Skala*).
  (d) Auch nach der Messung nur nach wirksamen LP (A569): Sie sehen den einzelnen Treffer, nicht die Heilung am
  Kampfende und die Heilgegenstände über die übrigen Kämpfe; die Skala zählt beides in LP-Anteilen. (e) Daedalus'
  feste Gewichte je Wert (Maximum HP 1,0, Damage Taken 1,5, Ring of Curing 1,2 je Prozent): Zahlen ohne Herleitung,
  blind für den gemessenen Schaden. (f) Paralyse und Gift wie Kontrollverlust vor der Skala kaufen: Ihr
  gemessener Preis liegt unter dem eines kleinen Tranks (*Zustände, die nur manchmal sperren oder Schaden machen*).
  *Gegenthese 1:* Genji Armor (+30 % LP, −20 % erlittener Schaden) verlangsamt dich um 20 %; eine Fläche, der du sonst
  entkämst, trifft dich. Widerlegt bis auf einen Fall: Der Weg aus der Fläche dauert ein Viertel länger; das ändert
  nur etwas, wenn du ihn mit weniger als einem Viertel deiner Wegzeit ohne die Rüstung Vorsprung geschafft hättest.
  Auch dann trifft dich der Treffer mit 80 % Schaden auf 130 % LP, also mit 62 % seines Anteils ohne die Rüstung,
  während sie jeden anderen Treffer ebenso mindert. Den Ausgang kehrt sie nur bei einer Fläche um, deren Schaden ohne
  die Rüstung mehr als das 1,6-Fache deiner LP beträgt (eine Fläche, die töten soll), und nur bei spätem Ausweichen
  (meine Rechnung; wie viele solche Flächen ein Brett führt, ist unbelegt). Die Zeile nennt die Verlangsamung, Mystic
  Boots heben sie auf. Ice Shield (Slow +10 %) ebenso: Deine Aktionen kommen um ein Zehntel langsamer (meine Lesart
  nach dem Gegenstück Haste im selben Blatt: Wirk- und Abklingzeit, Auto-Angriff), dein erlittener Schaden sinkt um
  drei Zehntel (Wirktext `XBMItem` 14, Eisschild: erlittener Schaden −30 %, Slow +10 %).
  *Gegenthese 2:* Der Gewinn je Marke bevorzugt billige Stücke vor einem teuren besseren. Widerlegt für ein teures
  Stück: Die Suche setzt jedes Angebot einmal an den Anfang. Es bleibt der Fall zweier teurer Stücke gegen mehrere
  billige mit höherem Gewinn je Marke; dort liegt die Auswahl wenig unter der besten (Beispiel in wirksamen LP: zwei
  Stücke zu 500 Marken mit je +30 % gegen eines davon und zwei zu 200 mit je +13 %: 1,66 statt 1,69; meine Rechnung).
  *Nullvariante:* RSR empfiehlt nichts, du kaufst nach dem Fenster des Spiels (Einstellung aus). Sie war der Stand bis
  zu seiner Vorgabe vom 05.11.2026 (Spielerlebnis vor der Umsetzung, A569) und bleibt als Stellung der Einstellung.
  *Abwägung im Kampf:* Die gebaute Empfehlung stärkt: Sie rechnet zweites Leben, Deckung gegen Zustände und die Skala
  gegen deinen gemessenen Schaden und den Weg. Schwäche: Ein ungelernter Elite- oder Endkampf zählt mit einer vollen
  Leiste und kostet im ersten Lauf eines Bretts Marken (*Ungelernte Elite und Endkampf (A1214)*).
  Chance: Mit jedem gemessenen Kampf wird der Bedarf genauer. Bedrohung: Was ein späterer Laden anbietet, steht nirgends
  (*Gegenthese (Vorrat für spätere Läden)*). (0) lässt dich ohne diese Rechnung wählen; (a) kauft ungefragt Marken weg,
  die auch Punkte sind; (b) kostet je Zeile einen Klick; (c) kauft Schaden um seiner selbst willen; (d), (e) und (f)
  wiegen schmaler. Es überwiegt die gebaute Empfehlung.
  *Falsifikation:* (1) *Kein Defekt ohne Empfehlung:* widerlegt durch seine Vorgabe (Z49) – die Wahl braucht den
  gemessenen Schaden und den Weg bis zum Endkampf, die das Fenster des Spiels nicht zeigt. (2) *Option falsch:*
  *Gegenthese 1* und *Gegenthese 2* und der ungelernte Endkampf (*Ungelernte Elite und Endkampf
  (A1214)*). (3) *Ausgeliefert, und nichts ändert sich?* Wenn du nicht
  über „Buy“ kaufst oder die Marken für keine Zeile reichen; „Buy“ kauft nur auf deinen Klick (*Verworfen* (a)).
- *Punktephase im letzten Laden (A1011, A1013):* Liegt zwischen Laden und Endkampf kein Kampf mehr, wählt der Laden nach
  den Schritten der Sicherheit Ausrüstung nach Punkten: Wettrüsten, wenn die gehaltenen und gekauften Teile alle Plätze
  füllen, und je Teil die Punkte seiner maximalen LP (gelernte Steigung, K15, *Gerade der LP-Punkte*, × deine maximalen
  LP × sein Anteil). Trägst du den Weg zum Endkampf schon ohne weitere Käufe (Wegtest, K15, *Woran ein leichtes Brett
  feststeht*), wählt der Laden diese Teile nach dem zweiten Leben, der Deckung gegen tödliche Zustände und der gegen
  Zustände, die Sicherheit kosten (Schritte 1, 2 und 4 der Liste unter *Laden, gebaut (A569)*; A1012), und vor der
  Skala, sonst mit dem, was danach übrig ist. Ausgeschlossen sind Teile, die dich langsamer machen (Bewegung,
  Verlangsamung). Solange Geizhals steht und noch keine Marke ausgegeben ist, kauft die Punktephase nur über dessen
  Punkten. „Letzter Laden“ heißt: Auf dem kürzesten Weg folgt kein Kampf mehr; führt eine Gabelung über einen
  Gegnerplatz, kostet das Plätze oder einen Bonus, keine Sicherheit, weil der Wegtest den schwersten Weg rechnet (Preis
  benannt). Erkennbar: Lauf 1 vom 05.12.2026 (K8, „Zwei Läufe auf Brett 3“) hätte den Rundschild (322) statt
  Bestien-Pulver III (560) genommen, zehn Teile, +500. Gegenthese: Ein Teil für Punkte fehlt als Heilung im Endkampf.
  Widerlegt, wo der Wegtest ohne ihn trägt; sonst kommen die Punkte erst nach der Sicherheit.
  *Optionen (P6):* (0) Nullvariante: der letzte Laden wie jeder andere, nur nach Sicherheit und Skala – Lauf 1 vom
  05.12.2026: Bestien-Pulver III statt eines zehnten Teils, Wettrüsten verfehlt (−500). (A) Punkte vor der Sicherheit:
  verworfen, Sicherheit geht vor (CLAUDE.md, „Spielweise“). (B) Gebaut: Punkte nach den Schritten der Sicherheit.
  *Abwägung im Kampf:* (B) stärkt: Punkte erst nach der Sicherheit, und ein zehntes Teil, wo der Weg ohne weitere
  Heilung trägt. Schwäche: Ein Teil für Punkte fehlt als Heilung, wo der Wegtest knapp trägt (Gegenthese). Chance: Mit
  gelernter Steigung zählt jedes Teil mit seinen LP-Punkten. Bedrohung: eine Gabelung über einen Gegnerplatz nach dem
  „letzten Laden“ (Preis benannt). (0) verfehlt Wettrüsten, (A) kauft Punkte vor Sicherheit. Es überwiegt (B).
  *Falsifikation:* (1) *Kein Defekt:* widerlegt durch Lauf 1. (2) *Option falsch:* die Gegenthese und der kürzeste Weg
  als Maß für „letzter Laden“, beide mit Preis. (3) *Ausgeliefert, und nichts ändert sich?* Wenn nach den Schritten der
  Sicherheit keine Marke übrig bleibt, oder ohne gelernte Steigung für die LP-Punkte (dann nur Wettrüsten).
- *Weg:* *Geltender Sachstand:* Gerechnet wird ab dem Feld, auf dem du stehst, mit dem, was der Lauf bis dahin
  gebracht hat, über den ganzen verbleibenden Weg bis einschließlich des Endkampfs; festgelegt und angezeigt wird nur
  die nächste Entscheidung (Gabelung, Kauf, Gegenstand, Rast), und nach jedem Ergebnis – Kampf, Beute, Laden, Schatz,
  Rast – wird neu gerechnet. Was nicht vorhersehbar ist (Zufallsfelder, Angebote, Beute), geht als schlechtester
  Ausgang oder gelernter Mittelwert ein und wird durch das Ergebnis ersetzt, sobald es da ist. Grund: Seine Vorgabe
  (06.11.2026):
  „und auf den brettern von crucible generell hinweise, welche wege man nehmen sollte, basierend auf gesundheit der begleiter, ausstattung, verbrauchsgegenständen, eigenen heilbedarf",
  „immer für den nächsten schritt", „die empfehlung soll sich am aktuellen stand des fortschritts ausrichten" und
  „den kann man halt nicht am anfang des brettes fürs ganze brett voraussehen, sondern für den oder die nächsten schritte. ähnlich der vorausplanung beim schach"
  (Präzisierungen); dazu seine Präzisierung vom 15.11.2026:
  „wie bei go oder schach... mehrere züge im vorraus planen, theoretisch schon am anfang bis zum bosskampf. dann die
  planung nur an das tatsächliche ergebnis der kämpfe, des loots und des geschäfts anpassen"
  –
  „wieso soll sich planung für den nächsten zug und planung für das gesamte brett mit korrektur durch ergebnisse widersprechen?"
  – „ein navi plant auch den gesamten weg, und wenn dann ein unvorhergesehener unfall voraus dazukommt, plant es um".
  Die beiden Präzisierungen widersprechen sich nicht: „nicht am anfang fürs ganze brett voraussehen" schließt einen
  festen Plan beim Betreten aus, nicht die Rechnung bis zum Endkampf – Schach und Navi rechnen weit voraus und legen
  nur den nächsten Zug fest. Eine Grenze der Rechentiefe folgt daraus nicht (C205); die Lasten sind je Kampf (A661)
  und je Rang (A729) gelernt. Wo der Lauf seine Mittel über den ganzen Weg einteilt, steht unter K15,
  „Haushalt bis zum Endkampf". Gebaut wird der Hinweis für die nächste Gabelung, nicht das Laufen: Das Brett wird
  gelaufen, nicht geklickt (Daedalus läuft es mit vnavmesh ab), und danach hat er nicht gefragt. Die Felder und Wege
  liest RSR aus den Blättern (A631; K14, „Der Weg aus den Blättern"). *Wo du stehst (A632, A715):* Am Hornfenster das
  Feld des Kampfs (K14) – ein Feld mit diesem Kampf oder ein Zufallsfeld, das er werden kann: Die Kämpfe der
  Zufallsfelder stehen in den Blättern nur als deren Möglichkeit (Bretter 2 bis 5, neun Felder; ffxiv-datamining
  52a72b3). Öffnet danach das Fenster einer Campsite, eines Ladens oder eines Schatzes, ist es auf den Wegen voraus
  das erste Feld, das diese Art ist oder als Zufallsfeld werden kann – über Felder hinweg, deren Fenster RSR nicht
  sah, aber nie über einen festen Kampf: den hätte das Hornfenster genannt. Steht der Lauf schon auf einem Feld dieser
  Art, bewegt ihn nur ein Fenster, das neu aufgeht, und nur auf das unmittelbar nächste Feld (Brett 3: Schatz, dann
  Zufallsfeld mit Schatz). Passen mehrere Felder – eine Gabelung, deren Abzweige beide mit dieser Art beginnen (Brett
  4 nach dem ersten Elitegegner: Schatz oder Zufallsfeld mit Schatz; Brett 5 nach dem ersten und dem letzten Laden) –,
  entscheidet dein Standort (*Standort auf dem Boden*). Ist er nicht lesbar, bleibt der Lauf auf der Gabelung stehen, bis der nächste
  Kampf ihn setzt; gerechnet wird solange über beide Abzweige, die schwerere Seite zählt. Gibt es kein solches Feld voraus, bleibt das letzte
  bekannte. Grund (Fall A715): Mit der Suche eines Kampfs nur
  unter den festen Kampffeldern und eines Fensters nur unter den unmittelbar nächsten Feldern, das erste passende,
  ließ ein Zufallskampf den Lauf auf dem Feld davor stehen – er zählte weiter als bevorstehend, eine Rast als noch
  möglich –, und an den drei Gabelungen mit Schatz auf beiden Seiten stand der Lauf je nach Abzweig auf dem falschen.
  Das Modell `crucible_route_model.py` geht jeden Weg jedes Bretts mit jedem Ausgang jedes Zufallsfelds: Die alte
  Regel stand auf den Brettern 2 bis 5 in 271 Fällen hinter einem schon geschlagenen Kampf und in 162 auf einem Feld,
  auf das der Lauf nie kam; die neue in keinem – sie steht auf den Brettern 4 und 5 an den mehrdeutigen Gabelungen
  zurück (207 Fälle), nie hinter einem Kampf (gerechnet 12.11.2026); mit dem Standort bleibt sie in keinem Fall zurück
  (gerechnet 22.12.2026). *Was gilt (A632, A656; seine Vorgaben vom
  07.11.2026 zu seinem Screenshot von Brett 1: „da wäre eine empfehlung hilfreich. eher links oder rechts gehen" und
  „solche empfehlungen gehören auch ingame rein"; seine Frage dazu:
  „aktuell bei fast vollen hp und keinen toten begleiter also eher die truhe als das camp. oder ist das camp besser?"):*
  Hat das aktuelle Feld mehr als einen Nachfolger, zeigt das Fenster „RSR - Crucible route" außerhalb des Kampfs je
  Abzweig seine Richtung und seine Felder bis dorthin, wo die Wege wieder zusammenlaufen
  („Left: fight, then campsite"), wo er dich an der nächsten Rast lässt, und empfiehlt einen – mit dem Grund gegen den
  anderen im Fenster.
  - *Wann* (A632, A821): erst, wenn das Feld, auf dem du stehst, erledigt ist – nach seinem Kampf oder auf einer
    Campsite, einem Laden, einem Schatz –, kein Fenster des Bretts offen ist und du dich bewegen kannst. Fenster des
    Bretts sind Laden (`XBMContentsItemShop`), Schatz (`XBMContentsTreasure`), Lootauswahl nach dem Kampf
    (`XBMContentsBooty`), Campsite (`XBMPetParty` im Rastmodus) und Abrechnung (`XBMResult`). „Bewegen kann" heißt:
    keine Bedingung des Spiels, die dich festhält – Ereignis, Zwischensequenz, Gebietswechsel (ECommons
    `GenericHelpers.IsOccupied`). Grund für das erledigte Feld: seine Vorgabe, 07.11.2026, zu einem Screenshot am
    Hornfenster vor dem Elitegegner:
    „warum wird die empfehlung vor dem kampf gegeben. der kampf kann doch noch den zustand von mir und meinen begleitern beeinflussen, so dass ein anderer weg sinnvoller wäre").
    Am Hornfenster steht das Feld des Kampfs schon fest (K14), der Kampf aber aus; gewählt wird der Weg erst danach,
    mit den LP danach. RSR merkt sich je Feld, ob seit dem Hornfenster ein Kampf lief und endete. Grund für die
    offenen Fenster: seine Vorgaben vom 15.11.2026,
    „route erst immer dann anzeigen, wenn bewegbar und nicht noch in schatzkiste oder bei händler. da ja der kauf evtl. die route verändern kann"
    und
    „erst nach einem kampf und dessen erfolgter lootauswahl des spielers [ist] klar, welche weitere route genommen wird. also warum fenster vor erfolgter lootauswahl?"
    – Kauf, Schatz, Beute und Rast ändern, womit der Weg rechnet: LP, Heilgegenstände, Rauchbomben, Ausrüstung mit
    Wirkung auf dem Weg. Ginge das Fenster vorher auf, zeigte es die Rechnung mit dem Stand davor, und der Kauf würfe
    die Empfehlung wieder um; so siehst du den Weg einmal, mit dem Stand, mit dem du losgehst. Der Lauf folgt den
    Feldern dabei in jedem Frame (das Fenster, das aufgeht, setzt ihn); nur die Anzeige wartet, und Laden und Schatz
    rechnen unabhängig davon mit dem Weg voraus. *Falsifikation:* (1) *Kein Defekt:* widerlegt, die Anzeige zeigte
    während Laden und Beute den Stand vor dem Kauf, weil die Bedingung nur Kampf und erledigtes Feld prüfte (A821).
    (2) *Option falsch – du brauchst den Weg schon für die Kaufentscheidung:* Der Laden empfiehlt selbst mit dem Weg
    voraus (K8, K10 Laden), die Wegzeile ist dafür nicht nötig. (3) *Ausgeliefert, nichts ändert sich:* Ein Fenster
    außerhalb der Liste bleibt offen (etwa ein Detailfenster), und das Spiel lässt dich dabei laufen – dann erscheint
    die Wegzeile daneben. Widerlegt, soweit es um die Rechnung geht: Die Liste nennt die Fenster, die ändern, womit
    der Weg rechnet (Kauf, Schatz, Beute, Rast); dass kein anderes Fenster des Bretts das tut, ist unbelegt.
  - *Nur der Weg, der noch offen ist (A1231; Z62):* Das Fenster steht nur, solange du an der Gabelung stehst. Verlässt du
    sie, verschwindet es, und auf dem gewählten Weg nennt es nur noch dessen eigene Gabelungen; der andere Abzweig zählt
    ab dem nächsten Feld auch in Laden, Rast und Gegenständen nicht mehr als bevorstehend. Grund: Am Brett führt kein Weg
    zurück. An den Gabelungen mit gleicher Feldart blieb RSR bis zum nächsten Kampf auf der Gabelung stehen und bot nach
    dem Schatz oder Laden weiter beide Abzweige an.
  - *Standort auf dem Boden (A1231):* Das Brett ist begehbar, und jedes Feld hat einen Punkt in den Geländedaten der
    Karte (`planmap.lgb`, Ebenen `LVD_ROUTE…`; Werkzeugquelle: Daedalus ee0fb359, 12.12.2026, läuft danach alle fünf
    Bretter). Die Spalten des gezeichneten Bretts sind die Ostwerte dieser Punkte, seine Zeilen ihre Südwerte. Du stehst
    auf dem nächsten Feld, wenn du ihm näher bist als dem halben kleinsten Abstand zweier Felder; dann liegt kein
    anderes näher. In der Arena stehst du auf keinem; das Wegfenster erscheint deshalb erst, wenn du nach dem Kampf
    zurück auf dem Brett bist, nicht schon vor der Lootauswahl. Geprüft an seinen Mitschnitten vom 13. und 14.12.2026 (Brett 3):
    Felder bei 700 West, die Abzweige 5 Yalm daneben, je Zug gut 8 Yalm nach Norden; an jeder der drei Gabelungen liegt
    der begangene Abzweig auf der Seite, die der Plan zeichnet, und die Fenster gehen 1,5 bis 2 Yalm vor dem Feld auf.
    - *Selbstprüfung:* Öffnet ein Fenster, und du stehst nach dem Boden auf einem Feld, das diese Art nicht sein kann,
      widerspricht der Boden dem Spiel. RSR verwirft ihn dann für dieses Brett bis zum Neustart, schreibt es in die Spur
      und folgt wieder nur den Fenstern; ebenso, wenn die Punkte nicht zu den Feldern passen.
    - *Optionen:* (0) Nullvariante: beide Abzweige bis zum nächsten Kampf. (1) Bei mehreren passenden Feldern gar kein
      Fenster: nichts Falsches, aber auch keine Empfehlung an der nächsten Gabelung (Brett 5). (2) Laufrichtung gegen
      die Zeichnung des Plans: braucht keine Geländedaten, trennt aber auf Brett 5 den geraden vom schrägen Abzweig
      nicht sicher, weil du bis 2 Yalm neben dem Feld losläufst. (3) Gewählt: Standort auf dem Boden, mit (0) als
      Rückfall.
    - *Falsifikation:* (1) *Kein Defekt, das Fenster schließt mit dem nächsten Feld:* gilt für Felder verschiedener Art,
      nicht für gleiche. (2) *Option falsch, du willst nach ein paar Schritten doch umdrehen:* Kehrst du zur Gabelung
      zurück, steht das Fenster wieder da. (3) *Ausgeliefert, und nichts ändert sich:* wenn die Geländedaten nicht
      lesbar sind; dann sagt es die Spur („crucible route: … spaces on the ground“).
  - *Richtung:* aus dem gezeichneten Brett (`XBMContentStageEventMap`, Spalte 0 die Gitterspalte nach Osten, Spalte 1
    die Gitterzeile nach Süden, Zeilen der Art 1 das Feld selbst; Daedalus 2644cbe, 06.11.2026, liest sie so).
    Links, geradeaus oder rechts, gesehen vom Start zum Endgegner: das Vorzeichen des Kreuzprodukts der Brettrichtung
    (Feld des Starts zum Feld des Endgegners) mit dem Schritt vom aktuellen Feld zum Abzweig. Geprüft an seinem
    Screenshot vom 07.11.2026: Brett 1, nach Zug 1 links Gegner und Campsite, rechts Gegner und Schatz; nach dem
    Elitegegner links Schatz, rechts Campsite – so steht es im Plan. Auf allen fünf Brettern liegen die Abzweige
    jeder Gabelung in verschiedenen Spalten (Daedalus' Brettdaten aus dem Client, 31.10.2026; Werkzeugquelle). Die
    „vertauschten Seiten" (A632) betreffen die Reihenfolge der Zeilen in
    `XBMContentStageEvent` und die Weltkoordinaten von Daedalus' Laufweg (`KnownFlippedForks`, 27.10.2026), nicht den
    gezeichneten Plan. Das Feld steht dabei, falls die Kamera anders blickt.
  - *Vorausrechnung (seine Präzisierung: wie beim Schach; seine Vorgabe vom 07.11.2026: „sich immer auf die summe
    der anstehenden kämpfe ausrichten"; A663):* je Abzweig alle Felder bis einschließlich des Endkampfs. An einer
    Gabelung dazwischen die bessere Fortsetzung (die wählst du dann selbst), an einem Zufallsfeld die schlechtere seiner
    Möglichkeiten nach der Rangfolge der Empfehlung (Sicherheit vor Glück: ein unsicherer Ausgang zählt vor jedem
    sicheren; sind beide sicher, der mit weniger Punkten); ein Zufallsfeld zählt nicht als Rast. Danach rechnet RSR am
    nächsten
    Feld neu. Grund (Fall A663): Endete die Rechnung vor der nächsten Campsite nach dem Zusammenlauf, sah sie nicht, was
    danach kam – auf Brett 1 den Endkampf mit 35 %.
  - *Zustand:* dein LP-Anteil jetzt; dein Vorrat an Heilgegenständen als Anteil deiner LP (K8, nur die für dich); der
    niedrigste LP-Anteil der Heiler und Schützer aus dem Endkampfplan (K11, K14) und deren größter Verlust je Einsatz
    (`FinalLossPerUse`). Die LP der Heiler sind die gemessenen (K11, „Die LP des Kaders hängen einen Kampf nach"): Die
    Empfehlung fällt gleich nach einem Kampf, und das Teamfenster des Spiels zeigt dann noch die LP von davor (Fall
    A716, als sie diese las: am 11.11.2026 zeigte das Teamfenster um 15:11:03, gleich nach Kampf 1, Morbol mit 667 und
    Raptor mit 589 LP, mit der Meldung des nächsten Kampfs um 15:11:34 dann mit 480 und 555). Dasselbe gilt für die
    Futterempfehlung im Laden und die Bonusregel „Nicht gerastet“ (K15).
  - *Felder:* Campsite wie K10 – Begleiter ruhen mit, solange deine LP danach die Strecke bis zur nächsten Rast tragen
    (A661), so viele, wie das Lager nimmt (`XBMContentCamp`); einen gefallenen Begleiter heilt sie nicht (Wiki; K10,
    „Campsite“, *Mechanik*), ein toter Begleiter spricht also nicht für die Campsite. Die Wegrechnung nimmt dabei die
    größte Zahl Ruhender, die deine LP noch trägt, bis zur Größe des Kaders, und rechnet den Endkampf-Heiler als
    mitgeruht, sobald einer ruht – das Lager wählt einen knappen Endkampf-Heiler als ersten (K10, „Campsite“). Zählt die
    Rechnung mehr Ruhende, als stehen, liegt sie auf der sicheren Seite: Je mehr ruhen, desto weniger bekommst du.
    Laden, Schatz: keine LP, aber
    Gegenstände (vermerkt, Marken genannt). Ein Kampf mit dem, was er dich kostet (A721): sein gelernter Nettoverlust
    und seine tiefste Senke ohne deine eigene Heilung, mit der Heilung der Begleiter (K15,
    „Woran ein leichtes Brett feststeht") – die Senke für den tiefsten Stand im Kampf, der Nettoverlust für den Stand
    danach; wo beides noch nicht gemessen ist, seine rohe Last je Kampf (K10 Campsite, A661). Ein ungemessener Kampf vor
    dem Endkampf zählt so schwer wie der schwerste gemessene des Bretts (`NeedNow`, A799), wie im Laden (K10, „Laden“)
    und im Bonustest (K15, *Der Test*); ein ungemessener Elite- oder Endkampf mit einer vollen Leiste (K10, „Laden“,
    *Ungelernte Elite und Endkampf (A1214)*). Solange auf dem Brett noch kein Kampf gemessen ist: ein noch ungelernter
    gewöhnlicher Gegner mit der mittleren gemessenen Last eines Kampfs abzüglich deiner Heilung
    (`CrucibleBoard.Loads`). Grund (Fall A721): Mit der rohen Last je
    Kampf, ohne die Heilung der Begleiter, zählte der Endkampf von Brett 1 gelernte 60 % der LP ohne Ausrüstung gegen
    einen gemessenen Verlust von höchstens 12 % (11.11.2026, drei Läufe). Die Vorhersage stand entsprechend tief (Lauf
    1, 14:58:07: „after the final fight: you ~-5 %"; ohne seinen Heiltrank stand er nach dem Endkampf bei 43 %), und
    ein Abzweig mit mehr Kämpfen galt eher als unsicher: am 11.11.2026 um 15:56:00 der Elitekampf (800 Punkte) mit
    „~-40 %" gegen den Weg mit der Rast. Der Endkampf-Heiler verliert in einem Kampf vor dem Endkampf seinen größten
    Verlust je Einsatz nur, solange er danach noch einen übrig hätte – sonst hält K11 ihn zurück, und er verliert
    nichts (A663).
  - *Flucht (A671):* Ein Gegnerfeld lässt die Flucht zu, Elite und Endgegner nicht (CrucibleSux-Recherche 01,
    be66eda); die Bestien-Rauchbombe ermöglicht sie („Use by selecting 'Flee' upon an enemy space"), das
    Feiglingsmesser bietet sie mit 35 % an und gibt danach Guerrilla Tactics. Fliehen kostet die Beute des Felds,
    keine LP. Hältst du Rauchbomben, rechnet die Vorausrechnung an jedem Gegnerfeld beide Fortsetzungen – kämpfen oder
    mit einer Bombe fliehen – und nimmt die Flucht nur, wo der Weg mit Kampf nicht sicher ist (A804): Ist er sicher,
    wird gekämpft, die Bombe bleibt für einen Kampf, der sie braucht, und die Beute bleibt. Das Fenster nennt das
    Feld, vor dem du fliehst, mit seinem Zug und der Rauchbombe, denn die Flucht wählst du im Spiel selbst. Das
    Feiglingsmesser zählt in der Vorausrechnung nicht: Ob es die Flucht anbietet, ist Zufall, und *sicher*
    rechnet ohne Glück; bietet es sie an, nimm sie (das Fenster sagt es, solange du es trägst) – sie spart den Schaden
    des Kampfs. Mit dem Diebesmesser bringt ein Schatzfeld zwei Gegenstände und zählt doppelt. *Gegenthese A671-1
    (Beute):* Fliehen kostet Marken, die ein späterer Laden in Heilung tauschen könnte. Nicht widerlegt; geflohen wird
    nur, wo der Weg mit Kampf nicht sicher ist, und dort ist der gesparte Schaden sicher, während nirgends steht, was
    ein Laden anbietet – Sicherheit vor Beute. *Gegenthese A671-2 (Flucht nicht genommen):* Fliehst du nicht, stimmt
    die Rechnung nicht mehr. Widerlegt: Nach dem Feld rechnet RSR mit deinen LP neu (Vorausrechnung).
  - *Sicher* ist ein Abzweig, wenn du in jedem Kampf bis einschließlich des Endkampfs mit Vorrat lebst – dein tiefster
    Stand auf dem Weg, jeder Kampf mit seiner Senke auf dem Stand davor, die Rasten dazwischen (A721: Zählte nur der
    Stand nach dem Endkampf, glich eine Rast spät am Weg einen Stand unter null davor rechnerisch aus) –, und wenn der
    schwächste Endkampf-Heiler vor dem Endkampf einen Einsatz übersteht (seine LP über seinem größten Verlust je
    Einsatz, wie „übersteht den Einsatz" am Hornfenster, K6) oder voll ist: Mehr als volle LP bringt ihm kein Weg, an
    ihm liegt es dann nicht (A716). Kostet ein Einsatz mehr, als der kleinste Heiler LP hat, war sonst jeder Weg
    unsicher – am 11.11.2026 in Lauf 3: ein Einsatz bis 522 LP, Puk hat 521, „no way is safe" bei 26 % eigenen LP nach
    dem Endkampf, empfohlen die Rast statt des Schatzes; derselbe Ausfall wie im Fall A663, dort mit zwei Verlusten.
    Empfohlen wird unter den sicheren der mit den meisten Punkten, dann – solange ein Gegenstandsbonus steht – der, der
    ohne Gegenstände sicher ist, dann der mit den meisten Feldern, die Gegenstände bringen (Schatz, Laden; ein
    Zufallsfeld nur, wenn schon seine schlechteste Möglichkeit einer ist), sonst der mit den meisten LP danach (K15,
    *Weg*); ist
    keiner sicher, der, nach dem du mit Vorrat am höchsten stehst, bei Gleichstand der mit den gesünderen Heilern.
    *Warum nicht zwei Verluste (A663):* Auf Brett 1 kostete ein Einsatz bis zu 343 von 550 LP (62 %, A637): Zwei sind
    mehr als ein voller Begleiter. Verlangte „sicher" am Ende zwei größte Verluste für den Heiler und zog ihm in jedem
    Kampf einen ab, war jeder Weg unsicher, und unter unsicheren gewann der mit der Rast, weil sie deine LP hebt (Fall
    A663) – seine Beobachtung „es wird immer nur camp vorgeschlagen". Zwei Verluste sind das Maß der Reserve vor einem
    *anderen* Kampf (K11: dann bleibt einer für den Endkampf); im Endkampf braucht er einen.
  - *Laden vor dem Endkampf (A1012):* Der Weg rechnet einen Laden vor dem Endkampf ohne Heilung. Gezählt am 06.12.2026
    über alle Spuren bis zum 05.12.2026 führten 44 von 60 Läden Heilung (73 %), der Laden vor dem Endkampf 28 von 38
    (74 %); welcher, zeigt erst der Laden. Ohne Rast ginge Lauf 1 in einem von vier Fällen mit der Wegrechnung „−44 %“
    in den Endkampf. Die Rast kostet 1.000 Punkte sicher, ein verlorener Lauf rund 9.000; sie lohnt, sobald die
    Wahrscheinlichkeit zu fallen ohne Heilung über 43 % liegt. Diese Wahrscheinlichkeit ist unbelegt, die Wegrechnung
    sagt den Fall voraus: Die Rast bleibt (Sicherheit nach Wahrscheinlichkeit, seine Spielweise). Preis: 1.000 Punkte in
    etwa drei von vier solchen Läufen. *Fall:* Lauf 1 vom 05.12.2026 (K8, „Zwei Läufe auf Brett 3“): Der Weg empfahl an
    Zug 9 die Campsite, weil links „nach dem Endkampf ~−44 %“ drohte; im Laden vor dem Endkampf kaufte er dann Heilung
    bis 197 % gegen 105 % Bedarf.
  - *Grund im Fenster:* Die Empfehlung nennt, was der andere Abzweig gebracht hätte – bei Campsite gegen Gegenstände
    die LP, die die Rast dir und den Endkampf-Heilern bis nach dem Endkampf mehr ließe, und ob beide Wege sicher sind.
  - *Seine Frage (07.11.2026):* „es wird immer nur camp vorgeschlagen. ist die auswahl so korrekt?" Nein (A663), aus
    drei Gründen, je an ihrer Stelle: zwei Verluste je Einsatz für den Heiler (*Warum nicht zwei Verluste*), ein Laden
    auf jedem Weg (*Gegenstände je Feld*) und die Rechnung, die vor der nächsten Rast endete (*Vorausrechnung*).
  - *Vor der ersten Last:* Hat ein Kampf auf einem Weg keine gelernte Last je Kampf, und hat RSR in dieser Sitzung
    noch keinen Kampf gemessen, aus dem sein Ersatzwert käme (*Felder*), keine Rechnung: die Campsite, solange du oder
    ein Endkampf-Heiler nicht voll steht, sonst der Abzweig mit Gegenständen. Sobald ein Kampf gemessen ist, rechnet
    der Weg einen ungelernten mit seinem Ersatzwert. Das Fenster sagt es.
  - *Im Kampf (seine Lage, 07.11.2026, gerechnet mit den Lasten seines Laufs):* Brett 1 nach Zug 1, du bei rund 93 %,
    Vorrat 36 %, Endkampf-Heiler voll. Links Gegner und Campsite, rechts Gegner und Schatz; zusammen laufen die Wege
    in Zug 4; danach Zug 4 (3 %), Schatz auf Zug 5, Elite (17 %), auf Zug 7 Schatz oder Campsite, Laden, Endkampf
    (35 %). Den Gegner auf Zug 2 rechnet RSR auf beiden Seiten mit 18 % (angenommen, beide sind mit dieser Last gelernt). Links: 75 %, Rast auf 100 %, nach Zug 4 und 6
    80 %; auf Zug 7 ist der Schatz die bessere Fortsetzung (beide sicher, ein Gegenstand mehr), nach dem Endkampf 45 %,
    drei Felder mit Gegenständen. Rechts: 75 %, Schatz, nach Zug 4 und 6 55 %, Schatz auf Zug 7, nach dem Endkampf 20 %
    und 36 % Vorrat, vier Felder. Beide sicher; empfohlen: rechts, ein Gegenstand mehr – wie seine Einschätzung.
    *Gegenstände je Feld (A663):* Es zählen die Felder mit Gegenständen; was jeder Weg hat, hebt sich auf. Grund (Fall
    A663): Zählte nur, ob ein Weg überhaupt Gegenstände bringt, brachte jeder Weg welche, denn der Laden auf Zug 8 liegt
    auf jedem; es entschieden deine LP danach, und die Rast gewann – die zweite Hälfte von „es wird immer nur camp
    vorgeschlagen".
  - *Im Kampf (Gegenbeispiel):* Nach Kampf 3 bei 55 %, Vorrat 30 %, noch ein Kampf zu 35 %, dann der Endkampf zu 50 %;
    die Fledermaus als Endkampf-Heilerin bei 40 %, ihr größter Verlust je Einsatz 45 %. Rechts über den Schatz:
    55 − 35 − 50 = −30, mit Vorrat 0 – du überlebst nicht sicher, und die Fledermaus übersteht keinen Einsatz (40 unter
    45). Links ruht sie nach dem Kampf mit dir (20 % plus 45 % sind 65 %, über den 50 % des Endkampfs), sie steht danach
    bei 85 %, du gehst mit 15 % aus dem Endkampf. Empfohlen: links, die Campsite.
  - *Verworfen:* (a) ein Plan fürs ganze Brett beim Betreten – seine Präzisierung; (b) Punkte und Marken als Ziel vor der Sicherheit –
    er nannte Gesundheit, Ausrüstung, Vorrat und Heilbedarf; unter sicheren Abzweigen zählen Punkte (K15); (c) die Rechnung bis zum ersten Kampf des Abzweigs (A632) –
    sie sah nicht, was die Abzweige unterscheidet: Auf Brett 1 liegen Campsite und Schatz hinter je einem Gegner, das
    Fenster verglich zwei gleiche Gegner und nannte die Seite nicht.
  - *Gegenthese 1:* Die mittlere Last stammt aus anderen Kämpfen; der nächste ist schwerer. Jeder Kampf, den RSR
    einmal sah, trägt seine eigene schwerste Last (A661), ein ungesehener die des schwersten gemessenen des Bretts
    (*Felder*); die Mittelung bleibt nur, solange auf dem Brett noch kein Kampf gemessen ist; ungelernte Elite und Endgegner zählen mit einer vollen Leiste, weil ein ungelernter Endkampf oft über dem
    schwersten gemessenen liegt (K10, „Laden“, *Ungelernte Elite und Endkampf (A1214)*). *Gegenthese A663-1 (Heiler im
    Kampf):* Verlangt eine Gefahr im Gebiet einen Heiler mehr (B5), kommt ein knapper Endkampf-Heiler doch auf ein
    Horn und verliert mehr, als die Rechnung annimmt. Preis benannt: selten, und das Hornfenster zeigt es. *Gegenthese
    A663-2 (Summe statt Strecke):* Bis zum Endkampf zu rechnen lässt eine spätere Rast mitzählen, die du vielleicht
    nicht nimmst. Nicht so gebaut: An einer Gabelung zählt die bessere Fortsetzung, die du dort selbst wählst und die
    RSR dir dann wieder empfiehlt. *Gegenthese 2:* RSR verliert die Spur (ein Fenster, das es nicht liest). Dann
    rechnet es vom letzten bekannten Feld und zeigt Abzweige, die schon hinter dir liegen, bis das nächste Fenster
    oder Hornfenster es wieder auf das nächste passende Feld voraus setzt („Wo du stehst"); das Fenster nennt das
    Feld, von dem es rechnet. *Gegenthese 3:* Gegenstände aus Schatz und Laden sind nicht bezifferbar, bevor man sie
    sieht. Nicht widerlegt: Sie zählen nur als Vorzug unter sicheren Abzweigen. *Gegenthese 4 (Kamera):* Blickt er vom
    Endgegner zurück, sind links und rechts vertauscht. Teilweise widerlegt: Das Feld steht neben der Richtung.
    *Ausgeliefert, und nichts ändert sich?* Ohne Hornfenster im Lauf, ohne Brettplan im Blatt, auf Gabelungen ohne
    Unterschied bis zum Endkampf, oder wenn dir die Summe der Kämpfe auf dem Weg ohne Rast den Tod brächte – dann
    bleibt es bei der Campsite, und das ist richtig.
  - *Nullvariante:* RSR empfiehlt keinen Abzweig, du wählst nach dem, was das Brett zeigt. Verworfen durch seine
    Vorgaben vom 07.11.2026 (Z50): An jeder Gabelung gehört eine Empfehlung ins Spiel.
    *Abwägung im Kampf:* Die gebaute Empfehlung stärkt: Sie rechnet ab dem Feld, auf dem du stehst, über den ganzen Weg
    bis einschließlich Endkampf und nennt den Grund gegen den anderen Abzweig. Schwäche: Ein ungelernter Elite- oder
    Endkampf zählt mit einer vollen Leiste und verlangt im ersten Lauf eines Bretts öfter die Rast (*Gegenthese 1*). Chance: Jedes Ergebnis ersetzt die Schätzung. Bedrohung: RSR verliert die Spur
    (*Gegenthese 2*). (0) gibt keine Empfehlung, (a) plant beim Betreten, (b) stellt Punkte vor Gesundheit, (c)
    sieht nur bis zum ersten Kampf. Es überwiegt die gebaute Empfehlung.
    *Falsifikation (1), kein Defekt
    ohne Empfehlung:* widerlegt durch dieselben Vorgaben und seine Frage
    „es wird immer nur camp vorgeschlagen. ist die auswahl so korrekt?“ (A663):
    Die Rechnung bis zum ersten Kampf (*Verworfen* (c)) nannte die Seite nicht. Hypothese (2) tragen *Gegenthese 1* bis
    *Gegenthese 4*, Hypothese (3) *Ausgeliefert, und nichts ändert sich?*.
  Vorbild (Werkzeugquelle): BeastMasterHelper (t3knical, Fork von anmili2022/Beastmaster) bevorzugt an einer
  Abzweigung die Campsite, wenn der Spieler verletzt ist, und prüft die LP des Kaders (Anleitung, 06.11.2026, A623).

#### Verhängnis des Taurus

Aus seinem Lauf vom 08.11.2026 (A683): Tödlicher Strahl (Mortal Ray, 48143) trifft alle und legt Verhängnis (5421) für
25 s; das Blatt führt es (`XBMBattleDetailAction` Zeile 38 am Taurus-Ebenbild, Kampfzeile 8). Belegt geheilt wird es nur
durch Stehen auf einer der vier Kacheln um die Mitte, die in vier Schritten zu je 2 s auflädt (BMR 27be422
`TaurusPiece.Doom`: „Cleanse Doom!", Zielzonen für die KI; Werkzeugquelle). Am 08.11.2026 kam es dreimal: zweimal
geheilt oder mit dem Kampf beendet, einmal abgelaufen – um 19:01:12 standest du 0,5 s vor Ablauf auf der Kachel, um
19:01:14 der Tod. Am 28.11.2026 lief es zweimal ab, beide Male der Tod (A989). Zur Kachel führt dich BossMods
Bewegungsmodul, solange das Verhängnis läuft (A990); wann das greift und wann nicht, steht in Konzept 03,
„Tödlicher Zähler: BossMod führt dich zur Heilung“. Seine Deckung ist die Todesrüstung („Doom Resistance +100%",
XBMItem 29) aus Laden oder Schatz (K10, Regel 2); der Laden davor empfahl keine. Ob er sie anbot, zeigte die Spur an dem
Tag nicht; die Ladenzeile nennt jedes Angebot (A683). Ob Beast Remedy Kit
(„Automatically cures the next status ailment") Verhängnis heilt und ob Ultrasonics
(„Removes a single detrimental effect from all nearby party members“, 44972) es entfernt, ist unbelegt; beide zählen
dafür nicht.

### K11 – Begleiter über das Brett planen

(sein Hinweis und seine Vorgabe vom 05.11.2026:
„da begleiter über die spielfelder des brettes hinweg schaden ansammeln und hp sinkt, auch strategische planung, falls
begleiter mehrfach eingesetzt werden sollen, damit diese an den spielfeldern, wo sie unbedingt notwendig sind, auch
bereitstehen").
*Was gilt:* RSR plant die Begleiter über das Brett nur dort, wo einer über das Überleben eines späteren Kampfs
entscheidet: die heilenden oder schützenden Begleiter des Endkampfs (*Reserve für den Endkampf*; *Zähnefletschen und
Campsite nach Bedarf*) und den einzigen Seelen-Begleiter, wenn ein noch erreichbarer Kampf eine unterbrechbar zaubernde
Gegnerart führt (*Der einzige Unterbrecher für einen späteren Kampf*). Maß ist, was einem Begleiter nach dem gemessenen
Verlust je Einsatz des anstehenden Kampfs bleibt, gegen den Verlust je Einsatz des Endkampfs (*Das Maß je Kampf statt je
Brett*). Die Reserve lesen das Hornfenster (K6), Zähnefletschen (K9) und die Campsite (K10); gerechnet wird sie mit dem
Plan des Endkampfs (K14, „Der Plan des Endkampfs“). Fällt ein Begleiter, setzt RSR außerhalb des Kampfs ein gehaltenes
Horn der Rückkehr auf ihn, zuerst auf einen aus dem Plan des Endkampfs (*Horn der Rückkehr*, Regel 1). Nicht geplant
werden der einzige Schwächentreffer eines späteren Kampfs und ein Heiler für einen späteren gefährlichen Kampf (Gründe
unter *Der einzige Unterbrecher für einen späteren Kampf*, *Nicht so*) und ein Bestien-Heiltrank auf einen Begleiter,
bevor sein Kampf kommt (K8, Regel 7, *Früher heilen?*, Verworfen (b)). *Grund (gemessen 04.11.2026):* Im zweiten Lauf
fiel die Fledermaus – einer der beiden Heiler – bis zum vierten Kampf auf 25 von 550 LP, die Fliegenfalle bis zum
Endgegner auf 236 von 608, der Schleim auf 265 von 462; im ersten Lauf Opo-Opo, Megalokrabbe und Pugil auf etwa 55 bis
60 %. Ohne Regeneration trägt jeder Einsatz seine LP in den nächsten Kampf. *Gegenthese 1:* Der Weg verzweigt, Felder
sind zufällig – welcher Kampf kommt, steht nicht fest. Widerlegt: Der Endkampf kommt sicher; den Unterbrecher hält RSR
für die Kämpfe, die auf den Wegen ab dem anstehenden Feld noch erreichbar sind, Zufallsfelder eingeschlossen (*Noch
erreichbar*). *Gegenthese 2:* Wer zurückgehalten wird, fehlt in den frühen Kämpfen, wo er ebenfalls passt. Nicht
widerlegt: Gegen die Gefahr, ihn im wichtigen Kampf nicht zu haben, steht die Gefahr im frühen; RSR wägt mit dem
gemessenen Verlust je Einsatz und hält ihn nur zurück, solange die Hörner sich füllen und der frühe Kampf genug heilende
oder schützende Begleiter behält. *Gegenthese 3:* RSR kennt das aktuelle Feld nicht. Widerlegt (A632, A656): Das
Hornfenster nennt den Kampf, der auf genau einem Feld liegt, und RSR merkt sich, ob dessen Kampf vorbei ist.
*Datenquellen (A550, A556, A561):* Die Kämpfe je Brett liefert das Blatt (`XBMContentBattle`: Zeile je Brett 1 bis 5 mit
6, 7, 8, 10 und 14 Kämpfen, Unterzeile je Kampf mit Verweis auf `XBMBattleDetail`, Unterzeile 0 der Endkampf). Kader und
Feld führt FFXIVClientStructs seit 17.09.2026 (d44bc123, 3120c745; Stand aad0de66 vom 05.11.2026, Werkzeugquelle), in
Dalamuds Fassung vorhanden: `AgentXBMPetParty` mit `SelectedPets` (Kader in Fensterreihenfolge), `SelectedPetIds` (die
gewählten Plätze, nicht Begleiter), `PetCurrentHealth` und `PetMaxHealth` (15 Plätze) und `Mode` (1 Vorschau des Kaders,
2 Vorschau aus dem Inhalt); `AgentXBMStageDetailList` mit `Mode` (1 laufendes Brett), Einträgen je Feld und Kampf
(`EntryType` 3 mit `BattleDetailId`, gebaut aus dem Director) und `EntrySelection`. Kader und LP sind im Hornfenster, im
Kampf und an der Campsite gefüllt; der Feldagent nennt nur den anstehenden Kampf (eine Zeile), den weiteren Weg nicht –
den liest RSR aus dem Brett (`CrucibleRoute`, A631). Belegt hat das die Sonde am 05.11.2026 auf Brett 1: Sie schreibt
die Felder beim Betreten des Bretts, beim Öffnen des Hornfensters, beim Erkennen eines Kampfes und an seinem Ende
(„crucible agents …"), ohne Spielfunktion; Daedalus liest Kader, LP und den anstehenden Kampf ebenso im Hornfenster. Die
Reserve setzt deshalb am Hornfenster an (K6). *Die LP des Kaders hängen einen Kampf nach* (A585): Der Agent übernimmt
die Verluste eines Kampfes erst mit der Meldung des nächsten, nach einer Campsite sofort. Die Fledermaus stand im
Hornfenster vor Kampf 4 (20:52:14) mit 608 LP, erschien in Kampf 4 aber mit 458 (ACT, 20:54:08); der Raptor ebenso (535
angezeigt, 395 beim Ruf). Im Kampf sieht RSR die wahren LP am Begleiter selbst: Er erscheint mit dem Stand, mit dem er
zuletzt ging. Die LP, mit denen RSR wählt (K6, K11), sind deshalb je Begleiter die zuletzt im Kampf gesehenen, solange
der Agent seither nicht nachgezogen hat; zieht er nach (nächster Kampf, Campsite), gilt wieder er. Ein Begleiter, der
fiel, zählt mit 0. *Abtreten ist kein Fall* (A637): Ein Fall zählt nur, solange der Begleiter nicht fortgeschickt ist
(`FamiliarLeaving`); seine LP gehen mit dem letzten gelesenen Wert über 0 in die Messung. Ein Begleiter, der nach dem
Fortschicken noch fällt, bevor er verschwindet, zählt mit diesem Wert – selten, und dann um höchstens einen Treffer zu
niedrig. Grund (Fall A637): Nach dem Scheidenden Schlag oder einem Entfesseln, nach dem er abtritt, meldet das Objekt
des Begleiters bis zum Verschwinden „tot". RSR zählte das als Fall, der Einsatz ging mit 0 LP in die Messung, und der
größte Verlust je Einsatz stand nach dem ersten Abtreten bei den vollen LP des Begleiters. Am 06.11.2026 waren das 550
nach Kampf 1, obwohl kein Begleiter fiel: Gigantoad trat um 17:25:24 mit 550 von 550 ab, der Mitschnitt führt auf dem
ganzen Brett keinen Tod eines Begleiters. Auf diesem Wert ruhten die Reserve für den Endkampf, die Rast (K10, K14) und
der Weg (K10 „Weg": ein Heiler des Endkampfs galt erst ab dem Doppelten als versorgt, also nie). Verluste je Einsatz auf
Brett 1 am 05.11.2026 (Ruf bis Rückzug): Raptor 140, Cu Sith 277 (unter Zähnefletschen), Fledermaus 150, Schleim 283,
Fliegenfalle 310, Pugil 209; vor dem Endkampf gewannen Raptor und Schleim an der Campsite je 153. *Reserve für den
Endkampf (A585):*
- *Reserve:* Vor jedem anderen Kampf bestimmt RSR im Hornfenster, wen es für den Endkampf des Bretts belegen würde –
  dieselbe Wahl wie dort (Boss, so viele, die heilen oder schützen, wie `BossSafeFamiliars` verlangt, nach einer Gefahr
  im Gebiet einer mehr), aus dem lebenden Kader mit seinen LP. Die heilenden oder schützenden davon sind die Reserve.
- *Verlust je Einsatz:* gemessen im Kampf, je Ruf: LP beim Erscheinen minus LP beim Gehen (beim Fall alle). Maß ist
  der Verlust je Einsatz des Kampfs: der größte eines Einsatzes in diesem Kampf, über die Sitzungen gelernt; ohne
  Messung der größte eines Einsatzes auf dem Brett in dieser Sitzung (*Das Maß je Kampf statt je Brett*, A710).
- *Regel:* Ein Reserve-Begleiter geht in einem früheren Kampf auf kein Horn, wenn ihm nach dem Verlust des
  anstehenden Kampfs weniger als der Verlust des Endkampfs bliebe – solange ohne ihn so viele heilende oder schützende
  Begleiter bleiben, wie dieser Kampf verlangt, und jedes Horn belegt wird. Sonst wird der mit den meisten LP zuerst
  wieder zugelassen. Vor der ersten Messung keine Sperre. Die Spurzeile „Crucible horn screen: horns set for battle …"
  nennt die gesperrten Begleiter alle am Ende, mit dem Verlust je Einsatz hier und im Endkampf („; held for the final
  fight, a use costing up to N HP here and N there: Name …"; ist darunter die Reserve des Unterbrechers, dazu „(for a
  later battle's interrupt: Name)").
- *Im Kampf (Rechenbeispiel, Brett 1):* Vor Kampf 5 standen am 05.11.2026 Fledermaus (458 LP) und Schleim (228; der
  Agent zeigte noch 511), die Heiler des Endkampfs, im Kader; ein Einsatz in Kampf 5 kostete in den fünf Läufen vom
  11.11.2026 bis 522 LP (*Das Maß je Kampf statt je Brett*, *Gemessen*). Beiden bliebe danach nichts für den Endkampf:
  Sie kommen in Kampf 5 nicht auf ein Horn, solange andere die Hörner füllen und dieser Kampf keinen Heiler verlangt.
  Er setzte die Fledermaus dort am 05.11.2026 von Hand, sie verlor nichts. Der Fall vom 04.11.2026 (Fledermaus bis zum
  vierten Kampf auf 25 von 550) kam aus einer Gefahr im Gebiet, nach der jeder Kampf einen Heiler verlangt: Dann nimmt
  RSR zuerst einen heilenden oder schützenden Begleiter außerhalb der Reserve.
- *Gegenthese 1 (Campsite):* Eine Campsite zwischen jetzt und dem Endkampf heilt einen Anteil, den ihr Lager und die
  Zahl der Mitruhenden festlegen (K10, „Campsite, gebaut“, *Mechanik*); die Regel rechnet sie nicht ein und hält die
  Reserve öfter zurück als nötig. Preis: ein Begleiter, dessen Dressur heilt, fehlt in einem frühen Kampf ohne Gefahr
  – dort fragt B2 ihn nicht; mit Gefahr verlangt der Kampf ihn, und er kommt.
- *Gegenthese 2 (Maß):* Der größte Fall stammt oft aus einem Begleiter, der unter Zähnefletschen alles trug; ein
  Heiler auf einem anderen Horn verliert weniger. Nicht widerlegt; das Maß hält eher zu oft als zu selten zurück.
- *Gegenthese 3 (früher Tod):* Wer die Reserve schont, kann im frühen Kampf fallen. Widerlegt, soweit RSR es sieht:
  Verlangt der Kampf heilende oder schützende Begleiter, bleiben sie; nur Schaden geht verloren.
- *Ausgeliefert, und nichts ändert sich?* Wenn der Reserve nach dem Verlust des anstehenden Kampfs noch der des
  Endkampfs bleibt, oder vor der ersten Messung,
  oder wenn er die Hörner von Hand setzt.
- *Optionen:* (0) Nullvariante: keine Reserve, K6 belegt jedes Horn nur nach dem anstehenden Kampf. Im Rechenbeispiel
  kämen Fledermaus und Schleim in Kampf 5 auf ein Horn und hätten für den Endkampf nichts mehr. (A) Die Heiler des
  Endkampfs nie vor ihm: Ihr Schaden fehlt in jedem frühen Kampf, auch wo ihnen danach genug bliebe. (B) Gebaut: nur
  zurückhalten, wenn der Verlust des anstehenden Kampfs ihnen weniger ließe als der des Endkampfs (*Regel*).
  *Abwägung im Kampf:* (B) stärkt: Die Heiler des Endkampfs kommen mit LP in ihn, und in frühen Kämpfen fehlt ihr
  Schaden nur, wo sie knapp sind. Schwäche: Die Campsite rechnet die Regel nicht ein (*Gegenthese 1 (Campsite)*).
  Chance: Mit gelerntem Verlust je Kampf hält sie seltener zurück (*Das Maß je Kampf statt je Brett*). Bedrohung: ein
  Maß aus einem Einsatz unter Zähnefletschen (*Gegenthese 2 (Maß)*). (0) verbraucht sie vor dem Endkampf, (A) nimmt
  ihren Schaden in jedem frühen Kampf. Es überwiegt (B).
  *Falsifikation:* (1) *Kein Defekt ohne Reserve:* widerlegt durch *Im Kampf (Rechenbeispiel, Brett 1)*. (2) und (3):
  *Gegenthese 1* bis *Gegenthese 3* und *Ausgeliefert, und nichts ändert sich?*.
*Das Maß je Kampf statt je Brett (A710; sein Auftrag vom 11.11.2026: „analyse, welche begleiter am besten für mehrere
Kämpfe auf dem brett geeignet sind").*
- *Gemessen (fünf Läufe vom 11.11.2026, Hornfenster und Kader-LP im Protokoll; der Agent hängt einen Kampf nach, der
  Endkampf fehlt deshalb):* Was ein Einsatz kostet, hängt am Kampf und an der Rolle im Kampf, kaum am Begleiter. In
  jedem Kampf stehen drei Begleiter auf den Hörnern, und meist verliert einer fast alles: der, der zuletzt gerufen
  bleibt und unter Zähnefletschen trägt. Brett 1: Kampf 1 kostete je Einsatz höchstens 187 LP, Kampf 3 273, Kampf 4
  500, Kampf 5 522; Raptor stand zwölfmal auf einem Horn und verlor zusammen 882 LP, die Fliegenfalle viermal und
  verlor 1.209. Brett 2: bis 728 LP je Einsatz bei rund 1.000 LP je Begleiter. Für mehrere Kämpfe taugt also, wer in
  vielen Kämpfen eine Schwäche trifft (K7 zählt das) und dort nicht der ist, der bleibt; wer bleibt, taugt für einen
  schweren Kampf oder zwei leichte.
- *Grund (Fall A710):* Die Reserve (*Reserve für den Endkampf*, *Zähnefletschen und Campsite nach Bedarf*) maß mit dem
  größten Verlust irgendeines Einsatzes auf dem Brett. Nach dem ersten Lauf hieß es vor Kampf 1:
  „held for the final fight, a use costing up to 500 HP: Puk, Pugil" – Pugil mit 667 LP galt als knapp (667 unter
  zweimal 500), obwohl Kampf 1 höchstens 187 LP je Einsatz kostete; in 17 von 25 Hornfenstern hielt RSR Begleiter
  zurück. Die Heiler fehlten in frühen Kämpfen, die sie kaum etwas gekostet hätten.
- *Optionen:* (a) Nullvariante. (b) Verlust je Begleiter lernen – er folgt der Rolle, nicht dem Begleiter
  (*Gemessen*). (c) Verlust je Kampf: der größte eines Einsatzes in diesem Kampf, über die Sitzungen gelernt; für den
  anstehenden Kampf sein Wert, für den Endkampf seiner, ohne Messung der größte eines Einsatzes auf dem Brett in
  dieser Sitzung. (d) Dazu je Rolle (wer bleibt, wer kurz kommt) – die Rolle fällt erst im Kampf (B3), das Hornfenster
  kennt sie nicht.
- *Abwägung im Kampf:* (c) *Stärken:* Ein Heiler des Endkampfs kommt in einem leichten Kampf auf ein Horn, wenn ihm
  danach noch ein Einsatz im Endkampf bleibt: Pugil mit 667 LP vor Kampf 1 (187) und einem Endkampf, dessen Einsatz
  gemessen ist. Die frühen Kämpfe haben einen heilenden Begleiter mehr zur Wahl. *Schwächen:* Der Wert eines Kampfs
  ist der des Begleiters, der dort blieb; ein kurz gerufener verliert weniger – das Maß hält weiter eher zu oft
  zurück. *Bedrohungen:* Ein Kampf wird schwerer als gemessen (anderer Begleiter bleibt); dann lernt er den höheren
  Wert, und *Zähnefletschen und Campsite nach Bedarf* nimmt dem knappen Heiler das Zähnefletschen. *Chancen:* Dieselbe
  Größe sagt der Teamgröße (K7), was ein Einsatz je Kampf kostet.
- *Gewählt:* (c). Knapp ist ein Endkampf-Heiler, dem nach einem Einsatz im anstehenden Kampf weniger als ein Einsatz
  im Endkampf bliebe. Am Lager, wo kein Kampf ansteht, gilt der Endkampf-Wert für beides.
- *Falsifikation:* *Kein Defekt:* widerlegt an Pugil vor Kampf 1. *Option falsch:* Der Verlust im Endkampf wäre nie
  gemessen, weil der Begleiter erst nach dem Kampf abtritt. Widerlegt: Der Einsatz schließt beim Rückzug nach dem
  Kampf und zählt für den zuletzt geführten Kampf. *Ausgeliefert, und nichts ändert sich:* Vor der ersten Messung
  eines Kampfs gilt der größte Verlust eines Einsatzes auf dem Brett in dieser Sitzung.
*Zähnefletschen und Campsite nach Bedarf (A590):* Endkampf-Heiler heißen die Begleiter, die in der
Wahl für den Endkampf heilen oder schützen (*Reserve für den Endkampf*; neu gerechnet, sobald sich LP, Futter oder
Hörner ändern,
mit der Rechnung des Hornfensters, K14 „Der Plan des Endkampfs", A662); knapp ist einer, dem nach einem Einsatz im
anstehenden Kampf – an der Campsite einem wie im Endkampf – weniger als ein Einsatz im Endkampf bliebe (A710) –
dasselbe Maß wie die Reserve.
- *Zähnefletschen:* In einem Kampf vor dem Endkampf geht es nicht auf einen knappen Endkampf-Heiler, außer deine LP
  stehen an der Untergrenze (`PlayerHpFloor`). Unter Zähnefletschen nimmt er alles, was dir galt (Brett 1: Cu Sith
  verlor so 277 LP), und seine LP kommen nur über Gegenstände und die Campsite zurück; deine heilen er und die anderen
  Heiler im Endkampf mit jeder Dressur wieder auf. *Im Kampf:* Vor Kampf 5 auf Brett 1 stand die Fledermaus mit 458
  LP, ein Einsatz dort kostete bis 522 (Rechenbeispiel wie unter *Reserve für den Endkampf*) – knapp; deckte sie dich
  dort, fehlte sie im Endkampf. *Preis:* Du trägst die Treffer dieses Kampfes selbst, bis zur Untergrenze; dort deckt
  sie dich wieder.
- *Campsite:* Unter den Verwundeten ruhen zuerst die knappen Endkampf-Heiler, dann, wem die Rast am meisten
  bringt, dann der kleinste LP-Anteil (K10, „Campsite, gebaut“). *Im Kampf:* Ein Heiler bei 60 % ruht vor einem Schadensbegleiter bei 40 %, wenn die Campsite nur
  einen mitnimmt und der Heiler knapp ist; der Schadensbegleiter verliert die Heilung, nicht den Endkampf.
- *Verworfen:* Unersetzliche Schwächentreffer für den Endkampf zurückhalten wie die Heiler. Sie bringen dort Schaden,
  kein Überleben; früh geschont, verlängern sie die frühen Kämpfe um denselben Schaden. Die Bilanz ist offen, solange
  kein Endkampf am Schaden scheitert; der Endkampf wählt sie ohnehin (K6, Schwäche im Wert).
- *Gegenthese 1:* Die Endkampf-Wahl stammt aus dem letzten Hornfenster; seither können LP und Kader sich geändert
  haben. Widerlegt: Die Wahl wird neu gerechnet, sobald sich LP, Futter oder Hörner ändern (K14,
  „Der Plan des Endkampfs“, A662); die LP liest die Regel jetzt (Begleiter draußen, Campsite-Fenster). *Gegenthese 2:*
  Ohne Zähnefletschen fällst du schneller. Widerlegt bis zur Untergrenze, ab der es wieder gilt. *Ausgeliefert, und
  nichts ändert sich?* Vor der ersten Verlustmessung, im Endkampf und wenn die Endkampf-Heiler genug LP haben; die
  Spur nennt jedes verweigerte Zähnefletschen.
- *Campsite und Agent:* Die Campsite-Wahl (K10) liest Fenster und Agent und überlässt dir die Wahl, wenn ihre LP sich
  unterscheiden („the window's HP … is not the team's"). In seinem Lauf vom 07.11.2026 stimmten beide: RSR ließ Drakon
  und Golem ruhen und erwartete 30 % je Begleiter, das Spiel bot 30 % (Spur 16:04:49 bis 16:05:04).
*Der einzige Unterbrecher für einen späteren Kampf (A643):* Steht im lebenden Kader genau ein
Seelen-Begleiter (Soul Crush über Borrow, K4) und verbraucht ein Horn One with Nature für Borrow, dann gehört er zur
Reserve, wenn ein noch erreichbarer Kampf des Bretts unterbrechbar ist – eine Gegnerart, die RSR unterbrechbar zaubern
sah (`InterruptibleCasterKinds.json`) oder die BossModReborn als Wirkenden nennt (K4, *Zweite Quelle, gebaut
(A1215)*) –, der anstehende aber nicht – mit denselben Grenzen wie die Endkampf-Heiler: knapp, wenn ihm nach einem
Einsatz im anstehenden Kampf weniger bliebe als ein Einsatz im teuersten dieser unterbrechbaren Kämpfe kostet;
zurückgehalten nur, solange die Hörner sich füllen und dieser Kampf genug heilende oder schützende behält.
*Maß (A1215):* Der Verlust je Einsatz eines unterbrechbaren Kampfs ist der dort gelernte (*Das Maß je Kampf statt je
Brett*); ohne Messung dort der größte eines Einsatzes auf dem Brett in dieser Sitzung, mindestens der des anstehenden.
Grund: Das Brett-Maximum hielt ihn auch vor einem leichten Kampf mit Unterbrecher zurück, dessen Einsatz ihn weit
weniger kostet; die Kämpfe sind bekannt (*Noch erreichbar*), ihre Verluste gelernt.
*Noch erreichbar:* die Kämpfe auf den Wegen ab dem anstehenden Feld (`CrucibleRoute.BattlesAhead`, auch was ein
Zufallsfeld werden kann, der Endkampf eingeschlossen); sind die Wege nicht gelesen, alle Kämpfe des Bretts.
*Optionen (P1):* (0) Alle Kämpfe des Bretts – der Fall vom 05.12.2026: RSR schützte das Antiversteinerung-Serum vor
Verkauf und Tausch, obwohl Kampf 17 auf keinem Weg lag (K8, „Zwei Läufe auf Brett 3“, *Seren*). (A) Nur der nächste
Kampf: Ein Zustand des Endkampfs fände im Laden kein Serum. (B) Gebaut: alle Kämpfe auf den Wegen ab dem anstehenden
Feld.
*Abwägung im Kampf:* (B) stärkt: Verkauf, Tausch und Laden halten Seren nur für Kämpfe, die noch kommen können.
Schwäche: Ein Zufallsfeld zählt mit jedem möglichen Kampf. Chance: Mit gelesenen Wegen sinkt die Menge. Bedrohung:
ungelesene Wege, dann wie (0). (0) hält Platz und Marken für Kämpfe, die nicht kommen; (A) verliert den Endkampf aus dem
Blick. Es überwiegt (B).
*Falsifikation:* (1) *Kein Defekt:* widerlegt durch den Fall. (2) *Option falsch:* Ein Zufallsfeld zählt mit
jedem Kampf, der es werden kann; Preis: ein Serum oder ein Unterbrecher bleibt für einen Kampf, der nicht kommt.
(3) *Ausgeliefert, und nichts ändert sich?* Sind die Wege nicht gelesen, gelten alle Kämpfe wie unter (0).
- *Im Kampf:* Auf Brett 4 zaubert der Administrator Confound
  („you will get confused for 12 seconds and most likely die", BossModReborn, Werkzeugquelle); unterbrechen kann nur
  Soul Crush. Kam der einzige Seelen-Begleiter in den Kämpfen davor auf ein Horn, nahm er dort Schaden und stand im
  Kampf des Administrators mit zu wenig LP – oder fiel. *Nachher:* Er bleibt in den Kämpfen davor vom Horn, sobald ein
  weiterer Einsatz ihn unter das Maß brächte. In seiner Datei vom 06.11.2026 standen zwei gelernte Arten, beide von
  Brett 1 (BNpcName 14531, 14542); jede weitere lernt RSR beim ersten Zauber, und BossModReborn nennt die übrigen
  vorher (K4, *Zweite Quelle*).
- *Erster Lauf und Maß, gebaut (A1215):* BossModReborn nennt den Kampf des Administrators vor dem ersten Confound (K4,
  *Zweite Quelle*), und das Maß ist das des teuersten erreichbaren unterbrechbaren Kampfs (*Maß (A1215)*). Grund: Mit
  der gelernten Liste allein greift die Regel im ersten Lauf eines Bretts nicht, weil RSR eine Art erst mit ihrem
  ersten Zauber lernt – auf Brett 4 käme der einzige Seelen-Begleiter in den Kämpfen davor auf ein Horn und fehlte im
  Kampf des Administrators –, und das Maß des ganzen Bretts hielte ihn auch vor einem leichten Kampf mit Unterbrecher
  zurück. Preis: Eine
  Art, die BossModReborn falsch führt, hält einen knappen Seelen-Begleiter zurück, und keine Quelle widerlegt sie
  (K4, Gegenthese 2).
- *Nicht so – der einzige Schwächentreffer eines späteren Kampfes:* aus demselben Grund wie für den Endkampf
  (*Zähnefletschen und Campsite nach Bedarf*, *Verworfen*): Er bringt dort Schaden, kein Überleben, und früh geschont
  verlängert er die frühen Kämpfe um denselben Schaden. Ein Heiler für einen späteren gefährlichen Kampf: Die Gefahr
  eines Kampfes kennt RSR vorher nicht; nach einer Gefahr im Gebiet verlangt jeder Kampf einen (B5), und die Reserve
  hält die des Endkampfs.
- *Gegenthese 1 (kein Gewinn):* Soul Crush geht nur, wenn sein Horn Borrow verbraucht und die Kinship läuft; ohne
  solches Horn hält die Regel nichts zurück. *Gegenthese 2 (Preis):* In den Kämpfen davor fehlt er – ein Schadens-
  oder Schutzbegleiter mehr auf dem Horn; mit Unterbrechern im anstehenden Kampf bleibt er. *Ausgeliefert, und nichts
  ändert sich?* Vor der ersten Verlustmessung, ohne gelernte oder von BossModReborn genannte Art auf dem weiteren
  Weg, mit zwei Seelen-Begleitern im Kader oder wenn ihm nach einem Einsatz hier noch einer im
  unterbrechbaren Kampf bleibt.
- *Optionen:* (0) Nullvariante: kein Unterbrecher in der Reserve. Auf Brett 4 steht der einzige Seelen-Begleiter dann
  im Kampf des Administrators mit zu wenig LP oder ist gefallen, und Confound bleibt ununterbrochen (*Im Kampf*).
  (A) Den einzigen Seelen-Begleiter bis zum Kampf mit einer Unterbrecher-Art nie auf ein Horn: Er fehlt auch, wo ihm
  danach genug bliebe. (B) Zurückhalten, wenn er knapp ist, mit denselben Grenzen wie die Endkampf-Heiler, aber nur nach
  der gelernten Liste und dem Brett-Maximum: greift im ersten Lauf nicht und hält ihn auch vor leichten Kämpfen zurück.
  (C) Dazu die Arten, die BossModReborns Module als Wirkende nennen, und das Maß je erreichbarem unterbrechbarem Kampf:
  gebaut (*Erster Lauf und Maß, gebaut (A1215)*).
  *Abwägung im Kampf:* (C) stärkt: Der einzige Seelen-Begleiter kommt mit LP in den Kampf, dessen Zauber nur er
  unterbricht, auch im ersten Lauf eines Bretts. Schwäche: Ohne BossModReborn und ohne gelernte Art greift sie im
  ersten Lauf nicht. Chance: Jede gelernte Art gilt für alle späteren Läufe. Bedrohung: Ein Zauber, der nur manchmal unterbrechbar ist, hält ihn zurück (K4,
  Gegenthese 2). (0) lässt ihn in den Kämpfen davor fallen, (A) nimmt seinen Schaden auch, wo er genug LP hat, (C) trägt
  den ersten Lauf und hält ihn nur, wo der unterbrechbare Kampf es kostet, mit dem Preis einer falsch geführten Art.
  Es überwiegt (C).
  *Falsifikation:* (1) *Kein Defekt ohne die Regel:* widerlegt durch Brett 4 (*Im Kampf*). (2) und (3):
  *Gegenthese 1*, *Gegenthese 2* und *Ausgeliefert, und nichts ändert sich?*.

### K12 – Tötungsregeln der Bretter

(A572, A588; die Regeln selbst: Konzept 03, „Tötungsregeln: zuerst, gemeinsam, erst danach“; Einstellungen
„Crucible of the Unbroken - Zu logic" und „Kill rules of known fights", ab Werk an). Quelle der Kämpfe: BossModReborn
27be42256 (05.11.2026, Werkzeugquelle, Module „Contributed" oder „WIP"), Daedalus 74659a6 (Feldnotizen), GluttonyCombo
1.0.4.305 (15.10.2026, Mitschnitte), die Blätter (xivapi v2, 05.11.2026). Im Spiel gesehen sind die Regeln der
Tablitauren und der Eier des Zu; die übrigen stehen auf Blättern, Modulen und fremden Feldnotizen (TODO,
„Beastmaster: Brettregeln, die noch kein Lauf brauchte“).
- *Die Eier des Zu, Brett 3 – erst danach* (A572, aus Daedalus 74659a6, v0.1.112:
  „Every egg broken before it hatches makes the Zu stronger, and a run died there after three were broken: a weaponskill
  went straight into an egg, Shield Charge (it hits everything within 6 yalms of its target) broke the two beside a
  hatched Cockerel, and Tempered Release went out at a Pullet").
  Der zu piece (Namensblatt 14572) ist ein Elitegegner des dritten Bretts; seine Eier sind „zu egg" (14575, 14576).
  *Was gilt:* Solange ein zu piece lebt, ist ein zu egg kein Ziel und trifft keine Fläche (Konzept 03,
  „Gegner, die keine Fläche treffen darf") – Schildansturm, jede andere eigene Fläche und die Flächen, die dein
  Begleiter auf Parting Blow, Trick und Tempered Release wirkt, suchen einen Mittelpunkt ohne Ei oder warten. Die Einstellung steht neben Upstreams Ymir- und Siren-Regel. *Verworfen:* Daedalus'
  Freigabe der Flächen, sobald der Zu unter 15 % fällt: eine Zahl ohne Herleitung; ob ein Ei dann noch schadet, belegt
  nichts. *Gegenthese:* Ohne Flächen dauert der Kampf länger. Widerlegt im Sinne seiner Spielweise: Ein stärkerer Zu
  kostet LP, die längere Dauer Schaden.
  *Gesehen (acht Kämpfe vom 05. bis 07.12.2026, alle gewonnen; A1708):* 16 Eier stehen im Ring, die meisten 9 bis 16 Yalm vom Zu. In zwei
  Wellen schlüpfen je zwei (9,7 s) zu Hahn und Henne. Der Zu bekommt je zerschlagenem Ei einen Stapel Brutrage (Status 5433, höchstens 16,
  bis zum Kampfende). Sein ungeblockter Autoangriff traf im Mittel mit 101 ohne Stapel (20 Treffer), 130 bei einem oder zwei, 152 bei drei,
  176 bei vier (11 Treffer), 203 bei fünf (4 Treffer): etwa ein Fünftel mehr je Stapel. Eigene Aktionen trafen kein Ei; Aktionen des Begleiters
  zerschlugen je Kampf eines bis fünf, zusammen 30: Ätherschub auf Hahn oder Henne zwischen den Eiern, Entfesseln mit 12 bis 20 Yalm um den Zu
  und Dressur auf die Henne. *Gegenthese:* Ein Ei, das beim Schlüpfen zerbricht, erspart einen Gegner (zweimal). Sie trägt
  nicht: Hahn und Henne fallen, die Brutrage bleibt. *Preis:* Ein Entfesseln mit 12 Yalm und mehr um den Zu ist kaum je frei; das Horn nimmt dann
  Borrow oder wechselt ohne es (Konzept 01, B0).
- *Tablitauren, Brett 2 – gemeinsam:* younger und elder tablitaur piece (14556, 14555). Fällt einer, beginnt der
  andere Endless Slashes (48214, 9 s Wirkzeit laut Blatt), danach trifft eine Linie von 80 × 70 Yalm die Arena (48216;
  BossModReborn: „Enrage – if one dies before the other too early"). Daedalus im Feld (25.10.2026): ein Stier fiel,
  der andere stand auf 72 %, der Überlebende tobte. Fenster 9 s, Rücklage 4,5 s des Stroms. *Gesehen (sein Lauf vom
  08.11.2026, Kampf 11; A683):* Der Ältere wurde bei 414 LP gehalten (Rücklage 576 LP). Danach war er für seinen
  Endlos-Schwung (48206; 5,7 s Wirkzeit im Mitschnitt, 6,0 s im Blatt, danach Treffer im Sekundentakt) 26 s nicht
  anwählbar. Der Jüngere wurde von 2393 auf 176 LP geschlagen und dort gehalten, bis der Ältere zurück war. Beide
  fielen 2 s nacheinander, ohne Endless Slashes. Weil RSR den Älteren in diesen 26 s nicht mitzählte, war der Jüngere
  frei und kam dem Fall auf etwa 3 s nahe; deshalb zählt jedes lebende Mitglied (Konzept 03,
  „Tötungsregeln: zuerst, gemeinsam, erst danach“, Gegenthese 1).
- *Lamien, Medusa-Kampf, Brett 5 – gemeinsam:* lamia piece (14661). Eine lebende Lamia wirkt Raise (49287, 10 s) auf
  eine tote; unterbrechbar (K4). Fenster 10 s. Daedalus (02.11.2026): „should just balance anyway".
- *Morpho und Abaddon, Drachen-Kampf, Brett 5 – erst danach:* Ein morpho piece (14656) fällt nicht, solange ein
  abaddon piece (14655) lebt – kein Ziel, keine Fläche: Sein Tod verwirrt dich (BossModReborn:
  „Killing MorphoPiece will cause confuse debuff as well, must be eaten by AbaddonPiece"; sein Zauber Delusion Dust
  trifft jeden mit „Confused", eorzeantavern). Ein abaddon piece ist kein Ziel, solange ein morpho piece lebt: Er
  frisst sie (BossModReborn: „Don't kill until all MorphoPiece are dead"; GluttonyCombo: nie vor ihnen töten). Ihn
  treffende Flächen bleiben erlaubt, solange seine LP über deinem größten Treffer in diesem Gebiet liegen; darunter
  trifft ihn keine Fläche mehr, bis kein Morpho mehr lebt (A1217; `KillOrder`, Regel „erst danach" mit Flächengrenze,
  Spurzeile „kill rule: … - no area: … HP, under your largest hit here …"). *Grund:* Er hat viele LP, und erst sein Fall vor dem letzten Morpho schadet: Dann frisst ihn keiner
  mehr, und der Tod jedes weiteren Morpho verwirrt dich (Delusion Dust). Eine Fläche, die ihn bei wenigen LP trifft,
  tötet ihn so. *Maß:* der größte Schaden eines einzelnen deiner Treffer auf einem Gegner in diesem Gebiet
  (`CrucibleBoard.LargestOwnHit`, aus jedem Treffer des Spielers im Brett, kritisch und direkt eingeschlossen) – ein
  Gebiet ist ein Brett, und jedes Brett hat seinen Rang. Ein Einzelziel-Treffer zählt mit, obwohl nur Flächen ihn
  erreichen: Das Maß liegt so eher zu hoch, und zu hoch kostet Zeit, zu niedrig Verwirrung.
  *Optionen:* (0) Nullvariante: Flächen immer erlaubt – eine Fläche tötet ihn bei wenigen LP vor dem letzten Morpho.
  (A) Nie eine Fläche auf ihn, solange ein Morpho lebt: Sie wartet auch, wo er voll ist und keine Gefahr besteht, und
  das Rudel bei ihm fällt langsamer. (B) Gebaut: Flächen bis zu seinen LP unter deinem größten Treffer. (C)
  GluttonyCombos „bis 35 % anschlagen und halten" – verworfen: eine Zahl ohne Herleitung; die Zeit bis zum Fressen
  kürzt es nicht, und seine Regeneration (Rehabilitation, eine Minute, mit jedem Morpho erneuert; ob Brechende Welle sie
  entfernt, ist unbelegt) hebt den Halt wieder.
  *Abwägung im Kampf:* (B) stärkt: Er fällt nicht vor dem letzten Morpho durch eine deiner Flächen, und solange er
  viele LP hat, treffen deine Flächen das Rudel um ihn wie bisher. Schwäche: Darunter warten deine Flächen auf die
  Gegner bei ihm, und der Kampf dauert länger. Chance: Seine Regeneration hebt seine LP wieder über das Maß, dann sind
  Flächen wieder erlaubt. Bedrohung: ein Treffer größer als jeder gemessene in diesem Gebiet; die automatischen Angriffe
  deines Begleiters lenkt RSR nicht; seine Flächen auf Befehl gehen über dieselbe Sperre (Konzept 03). (0) kostet Verwirrung je weiteren Morpho,
  (A) Schaden im ganzen Kampf. Es überwiegt (B).
  *Falsifikation:* (1) *Kein Defekt:* Er hat so viele LP, dass eine Fläche ihn nie tötet – widerlegt, wo er durch
  Treffer, die ihm gelten (Flächen um das Rudel, dein Begleiter), unter einen Treffer sinkt; seine Regeneration hebt ihn
  nur zeitweise. (2) *Option falsch:* Vor dem ersten Treffer im Gebiet ist das Maß 0, und jede Fläche bleibt erlaubt;
  zu Beginn des Kampfs hat er volle LP, und deine Treffer der Kämpfe davor auf dem Brett zählen mit. (3) *Ausgeliefert,
  und nichts ändert sich?* Wenn sein Fall aus dem Schaden deines Begleiters kommt, oder wenn er fällt, bevor seine LP
  einmal unter dem Maß gesehen wurden (ein Treffer größer als jeder gemessene); dann fehlt vor seinem Fall die Zeile
  „no area".
  Lebt kein Abaddon mehr, fallen Morphos wie jeder Gegner (Wit's End verwirrt nach 16 Stufen ohnehin).
- *Myconiden, Gedankenschinder-Kampf, Brett 5 – nur am Ort:* Ein myconid piece (14634) fällt nur in einer Pfütze von
  Void Water III, solange der mindflayer piece (14633) lebt – außerhalb kein Ziel, keine Fläche. Außerhalb legt sein
  Tod Spore Spill (49196, 6 Yalm, 1 s, Gift) und eine Pilzzone; in der Pfütze nicht (Spieltext im Kampf:
  „Moisture dampens the proliferation of spores!", consolegameswiki; eorzeantavern; Forum). Die Pfütze ist das
  Bodenobjekt 2005400 (BossModReborn 0x1E9998), ihr Radius der Wirkradius von Void Water III (49200: 8 Yalm laut
  Blatt); verbraucht ist sie im Ereigniszustand 7 (BossModReborn, `EventState`). BossModReborn prüft mit 6 Yalm – das
  ist der Radius von Spore Spill, nicht der Pfütze. Hinein gehst du oder BossModReborn: Dessen Modul will dich in den
  Pfützen (`PersistentInvertibleVoidzone`, ab Kampfbeginn umgekehrt), die Myconiden folgen dir.
- *Königs-Ahriman-Ebenbild (14688), Zweites Meisterbrett – nur zu einer Zeit, sonst zuerst (A675):* Roulette (49418)
  bindet dich neben eine Sanduhr des Todes (final hourglass, 14689; deutsche Namen: xivapi v2, `language=de`) und
  setzt eine namenlose Nadel in die Mitte (BNpcBase 19738). Dass die Sanduhr schwer anzuvisieren war, behebt 7.58
  (Patchnotes); RSR liest sie aus der Liste anwählbarer Gegner. Die Nadel zeigt nur entlang der vier Achsen und rückt
  in festem Takt eine Vierteldrehung weiter; bricht die Sanduhr, feuert der nächste Takt Death (49422, Kegel, 23 Yalm
  laut Blatt) entlang der Nadel, und Death legt Verhängnis (5421, „Certain death when counter reaches zero", nicht
  entfernbar; xivapi v2, 07.11.2026). Ungebrochen trifft Death ebenso, wenn ihr Wirken nach rund 25 s endet. Quellen:
  GluttonyCombo cb5bf32 (07.11.2026, BSD-3; `BST_CrucibleLogic`, `BST_CrucibleData`: Aufzeichnungen ihrer Läufe –
  Death tötete sechsmal von sechs, Takt 1,5605 s aus 16 Death, Drehung 0,49 s nach dem Takt, Treffer bis Bruch 0,4 und
  0,67 s, größter Treffer 67 % ihrer LP; ihre Halteregel laut Versionshinweis im Spiel unbestätigt), Icy Veins
  („The hourglass cleaves in the cursor's direction when it dies"), Tekz' Modul (Sanduhr Vorrang 6, Nadel −1). *Was
  gilt:*
  - *Zuerst:* Die Sanduhr geht jedem Gegner vor (Konzept 03, „Tötungsregeln: zuerst, gemeinsam, erst danach“, Regel 3): Ihr Wirkende tötet wie ein Bruch zur falschen
    Zeit. GluttonyCombo verlor einen Lauf, weil sie neben dem Hapalit- und dem Trübaugen-Ebenbild (Namensblatt 14691,
    14692) nie angegriffen wurde.
  - *Nicht zur falschen Zeit:* Hat sie LP verloren, ist sie kein Ziel und trifft keine Fläche, solange ein Bruch durch
    einen Schlag jetzt Death auf dich lenken kann. Der Bruch landet frühestens nach der gemessenen Laufzeit eines
    Tastendrucks bis zur Antwort des Servers (`RoundTrip`) und spätestens einen Takt danach (die gemessenen 0,4 und
    0,67 s liegen darunter); Death feuert am ersten Takt danach – je Druck einer von zwei aufeinanderfolgenden Takten.
    Ein Takt trifft dich, wenn die Nadel dann in deine Halbebene zeigt und du in Reichweite von Death stehst (samt
    deines Trefferkreises): Die Breite des Kegels nennt kein Blatt, aber kein Kegel unter 180° erreicht dich von der
    Seite oder von hinten.
  - *Takt aus der Nadel:* Den Takt misst RSR am Abstand zweier Drehungen, den Drehsinn an der Drehung, den Versatz des
    Takts vor der Drehung an einem beobachteten Death mit der Drehung danach; bis dahin gelten GluttonyCombos
    Messungen (1,5605 s, 0,49 s).
  - *Nicht halten:* bei vollen LP – der erste Schlag bricht sie nicht (größter gemessener Treffer 67 %); wenn
    getragene Ausrüstung gegen Verhängnis feit („Doom Resistance +100%") – dann fällt sie, sobald es geht; solange die
    Nadel nicht gelesen ist (keine Drehung gesehen); und wenn der nächste sichere Druck erst nach dem Ende ihres
    Wirkens bräche – dann trifft Death ohnehin, und warten gewinnt nichts.
  - *Wie lange:* In deine Halbebene zeigen zwei der vier Richtungen, sobald du nicht genau auf einer Achse stehst –
    ein Viertel der Zeit ist frei, das Halten endet spätestens nach drei Takten (rund 4,7 s); ihr Wirken lässt rund
    25 s. Der Preis ist Zeit, nicht LP: Eine schmalere Annahme (GluttonyCombos 60°) gäbe die Hälfte frei, träfe dich
    aber, wenn der Kegel breiter ist und du schräg stehst. Modell `roulette_needle_model.py` (07.11.2026): Bei Kegeln
    von 45°, 60° und 89° halber Breite und einem Verzug von 0 bis einem Takt bricht kein freigegebener Druck die
    Sanduhr auf dich; ohne Regel trifft Death in einem Viertel bis der Hälfte der Brüche, mit der Richtung zum
    Zeitpunkt des Drucks oder ohne Laufzeit ebenfalls.
  *Im Kampf:* Roulette bindet dich östlich der Mitte, etwas nördlich der Achse; die Nadel rückt jeden Takt weiter
  (Norden, Westen, Süden, Osten). In deine Hälfte zeigen Osten und Norden. Dein erster Schlag nimmt der Sanduhr 60 %.
  Als dein nächster GCD bereit ist, wären die möglichen Takte des Bruchs „Süden, Osten": RSR schlägt sie nicht, sondern
  das Hapalit-Ebenbild, bis die möglichen Takte „Westen, Süden" sind – höchstens drei Takte –; dann bricht der Schlag sie, und
  Death geht ins Leere. Ohne die Regel bräche der Schlag sie sofort, und Death träfe dich beim Takt nach Osten:
  Verhängnis, nach 6 s tot, Lauf beendet.
  *Gegenthesen:* (1) Dein Begleiter bricht sie zur falschen Zeit. Er folgt deinem Ziel (meist binnen 1,7 s, Konzept
  03, „Gegner mit Stacheln") und trifft sie also auch, nachdem RSR sie freigab, und noch bis zu 1,7 s in einen
  unsicheren Abschnitt hinein. Preis: Liegen ihre LP unter einem Schlag des Begleiters, bricht er sie mit der
  Wahrscheinlichkeit des unsicheren Anteils (die Hälfte, schräg drei Viertel) – nicht abwendbar ohne Befehl an den
  Begleiter, den der Beastmaster nicht hat; RSRs eigener Schlag, der größte, fällt nur noch in sichere Abschnitte.
  (2) Ein erster Schlag bricht sie doch (eine Stärkung über 50 % auf 67 %). Dann gilt der Zufall des Takts wie ohne
  Regel. (3) Ausgeliefert, und nichts ändert sich: Die Nadel ist kein Ziel und steht in keiner Gegnerliste. RSR sucht
  sie in der ganzen Objekttabelle nach ihrer Basis; findet es sie nicht, hält es nichts, und die Spur nennt es.
  *Verworfen:* GluttonyCombos Schwelle „75 % LP" und Kegelbreite 60°: Zahlen, wo das Spiel einen Zustand (LP verloren)
  und die Geometrie (Halbebene) liefert. Aus dem Kegel gehen: Roulette bindet dich.
- *Versteinerter Zyklop, Medusa-Kampf:* allgemein, Konzept 03, „1 · Ein Treffer tötet ihn“.
- *Barbmole, Drachen-Kampf:* allgemein, Konzept 03, „Gegner mit Stacheln" (Needles Out).
- *Nicht gebaut, mit Grund:* Loosefrox und Chewchum (Brett 2): BossModReborn schont Chewchum, solange Loosefrox lebt,
  Daedalus nennt sie in einem Kommentar ein Paar, das zusammen fallen muss; kein Blatt und kein Feldbeleg sagt, was
  geschieht – die Gefahrenreihenfolge (K3) ordnet. Gigantis-Schleime (Brett 5): Welcher fallen soll, hängt daran, ob
  der Spieler die Keule auf den anderen lenkt; RSR lenkt nicht, und ein geschonter Schleim wirkt Rupture auf die ganze
  Arena (unterbrechbar, K4). Eisbomben des Progenitrix (Brett 4): Ihr Fall bei Feuerpfützen räumt diese; Stellung ist
  Sache des Spielers, Ice Spikes meidet die Stachelregel. Reihenfolgen ohne Mechanik (Bavarois, Boogyman, Zu-Küken,
  Fronten aus Zusatzgegnern vor dem Boss): K3 ordnet nach Gefahr; BossModReborn ordnet dort „Zusatzgegner vor Boss"
  fest, K3 rechnet es. Golem-Herz (Brett 4, 20 s nach dem zweiten Golem): keine Wahl, nur Schaden. Atomic Ray der
  Durga (49272, „pet cover will not take it", Daedalus nach icy-veins): RSR löst Zähnefletschen nach LP aus, nicht
  nach angekündigten Flächen (K9), und rechnet nirgends mit der Deckung gegen sie.

#### K12a – Das Crawling Piece der Sirene

(A913; Brett 3, Namensblatt 14586, deutsch „kriechendes Ebenbild“). *Was gilt:* Upstreams Einstellung
„Crucible of the Unbroken - Siren logic“ (ab Werk an) setzt es an die Spitze der Ziele, solange es dich gebunden hat
(Status Fessel 5710 auf dir); sonst wählt die allgemeine Zielwahl nach Gefahr (Konzept 03, „Zielart ohne Tank und Heiler“), wie bei jedem Gegner. Die
Spur schreibt je Fessel einmal „crucible siren: bound - …“.
- *Mechanik (sein Lauf vom 18.11.2026, zwei Stücke; Spielblätter, xivapi v2, 19.11.2026):* Es erscheint bei der
  Beschwörung der Sirene, hat dich als Ziel (BossModReborn: Haltestrick 17 vom Stück zu dir) und kriecht auf dich zu.
  Bei Berührung – 1,3 Yalm und rund 3 Yalm Abstand in den beiden Fällen – wirkt es Agonales Klammern (Death Throes,
  48568, ohne Wirkzeit) und legt Fessel (5710, „Bewegungsunfähig“, Dauer 9.999 s). Die Fessel endet mit seinem Tod: in
  beiden Fällen in derselben Zeile, in der seine LP auf 0 fielen (19:15:45.319 und 19:17:12.170); die Todeszeile des
  Mitschnitts folgt 2 s später. Gebunden weichst du weder Feral Lunge (Rechteck 50 × 16) noch Dead Man's Dirge (Kreis
  12, Ring 3–43) aus. Gebunden war er 5,7 s und 7,4 s.
- *Optionen:* (0) wie Upstream: immer an der Spitze. (A) an der Spitze nur, solange du gebunden bist (BossMod
  02a16b442, das ihm sonst mit seiner KI ausweicht). (B) wie A, ungebunden zusätzlich nie Ziel. (C) wie A, ungebunden
  an der Spitze nur, wenn es ohne Schritt in deiner Reichweite steht.
- *Abwägung im Kampf:* Gebunden ist sein Tod der einzige Weg aus der Fessel – alle Optionen außer keiner Regel
  nehmen es dann zuerst. Ungebunden zieht (0) den Schaden von den shambling pieces ab, die dich mit Wallop treffen
  (5 und 6 % deiner LP je Treffer in diesem Lauf, Gefahr 15,8 LP/s gegen 7,2 bis 7,5 LP/s des Crawling Piece in RSRs
  Schätzung): Um 19:15:38.124 wählte die Zielwahl nach Gefahr das shambling piece, die Regel setzte 0,5 s später das
  Crawling Piece. Folgt deine Bewegung dem Ziel – du oder eine KI –, führt (0) dich zu ihm: Im zweiten Fall wechselte
  das Ziel um 19:17:03.123, und 1,0 s später band es dich. Der Gewinn von (0), Schaden vor der Berührung, war ein
  Treffer (341 von 3.365 LP) in zwei Fällen. (B) verschenkt den Schaden eines Gegners, der dich ohnehin erreicht. (C)
  trifft fast nur den Augenblick der Berührung selbst. (A) überwiegt.
- *Falsifikation:* (1) *Kein Defekt:* Die Regel kostet nichts. Widerlegt: Sie übersteuerte die Gefahrenwahl
  (19:15:38.124 → 38.641). (2) *Option falsch:* Ohne Vorrang erreicht es dich später mit voller LP, und die Fessel
  dauert länger. Die Fessel dauert ab Berührung bis zu seinem Tod; der Vorrang davor brachte einen Treffer.
  *Preis:* rund 10 % längere Fessel, wo der Schaden davor ein Treffer gewesen wäre. (3) *Ausgeliefert, und nichts ändert
  sich:* RSR erkennt die Fessel nicht – dann fehlt der Vorrang, wenn er zählt, und es ist schlechter als vorher. RSR
  prüft den Status 5710 auf dir, von wem auch immer (`PlayerHasStatus`); die Spurzeile zeigt je Fessel, dass er griff,
  Vorhersage `crucible-siren-bound`.

### K13 – Schatz

(A578; seine Meldung vom 05.11.2026: „bei den schätzen gibt es keine empfehlung, was zu wählen ist"). *Mechanik:* Ein
Schatzfeld bietet einen Gegenstand aus einem halbzufälligen Vorrat zur Wahl, keinen doppelt; mit einem Diebesmesser zwei
(consolegameswiki, „Crucible of the Unbroken", 05.11.2026). Das Fenster `XBMContentsTreasure` führt bis zu vier Angebote
als `XBMItem`-Zeile an den Feldwerten 6 + 5·i, gewählt wird mit dem Rückruf `[2, i]`, geschlossen mit `[0]`; nach einer
Wahl mit Diebesmesser bleibt es offen (Daedalus 74659a6, `CrucibleAutoPilot.TakeTreasure` und `CrucibleAutoPilotRules`,
Feldnotiz 25.10.2026; Werkzeugquelle aus dem Spielbetrieb). *Wahl:* dieselbe Rangfolge wie im Laden (K10,
„Laden, gebaut“), mit Preis null und einer Wahl je Klick. Also: ein zweites Leben, solange keins gehalten wird; ist ein
Begleiter des Teams gefallen und hält der Lauf kein Horn, das Horn der Rückkehr (*Horn der Rückkehr*, Regel 2); Schutz
gegen einen Zustand des Bretts, der im Tod endet; Schutz gegen die übrigen Zustände des Bretts, die dir die Kontrolle
nehmen. Danach vor der ersten Messung das Ausrüstungsstück, das nach der Skala des Ladens am meisten LP nach der Strecke
lässt, bei Gleichstand die meisten effektiven LP, dann Heilgegenstände, dann schützende Gegenstände; ab der ersten
Messung alle Angebote auf einer Skala, den LP, die jedes über die Kämpfe bis zum Endkampf bringt (A656). Bringt kein
Angebot Sicherheit, ein Gegenstand für Schaden oder Stärkung (K8
setzt sie im Endkampf ein), sonst Ausrüstung, die dir nicht schadet. Ausrüstung, die dir einen Zustand zufügt, nie. *Was
gehalten wird:* die Gegenstände aus dem Inventar des Bretts; die Ausrüstung, wie sie das zuletzt aufgefrischte Fenster
des Bretts zeigt, das sie führt (A808; K10, „Laden, gebaut“, *Woher RSR weiß, was du trägst*). Ein freier
Ausrüstungsplatz wird nur angenommen, solange im Lauf kein solches Fenster gelesen ist; listet es zehn von zehn, kommt
Ausrüstung nur über den Tausch (A1009, „Plätze über das Brett“). *Fenster:* „RSR - Crucible treasure" mit der
Empfehlung, dem Grund und einem Knopf „Take", der genau sie nimmt; ohne Klick nimmt RSR nichts (wie Laden und Kader,
Entscheidung C, A533). Einstellung „Recommend what to take from a Crucible treasure or spoils" (auch für die Beute, K17,
A892), ab Werk an. *Eine Skala für Ausrüstung und Gegenstände (A656; seine Fragen vom 07.11.2026 zu einem Schatz mit
Ninja-Augenklappe, Mystischen Schuhen, Bestien-Pulver III und Flammenschild, empfohlen war das Pulver:
„warum ein verbrauchsgegenstand, warum kein permanentes item für alle noch anstehenden kämpfe? ist die auswahl korrekt? und warum wurde die auswahl getroffen";
seine Vorgabe: „der grund der auswahl sollte im tooltip drin stehen"):* Nach zweitem Leben, dem Horn der Rückkehr und dem Schutz gegen
einen tödlichen oder die Kontrolle nehmenden Zustand (*Wahl*) zählt jedes Angebot in derselben Einheit: LP-Anteile, die es dir über den Rest des Bretts
bringt. Ausrüstung: der Schaden, den sie in den übrigen Kämpfen verhindert (je gewöhnlichem Kampf die mittlere
gemessene Last mit und ohne das Stück, je Elite- und Endkampf die schwerste; Ausweichen nur gegen den physischen Teil),
dazu ihre Mehrheilung auf die gehaltenen Heilgegenstände („Increases HP recovery …" mal Vorrat), höchstens was du noch
heilen kannst, denn Heilung über den Bedarf hinaus rettet nichts. Ein Stück deckt den Bedarf der Reihe nach, damit
derselbe LP-Anteil nicht doppelt zählt (A1759): erst der Schaden, den es verhindert, dann die Heilung am Kampfende, dann
seine Mehrheilung, dann Heilung, die es gehaltenen Gegenständen erst gibt, dann der Gegenstand je Lager. Was du noch heilen kannst: die gelernte Last jedes
Kampfs auf dem schwersten Weg (ungemessen wie der schwerste des Bretts, ein ungemessener Elite- oder Endkampf eine volle
Leiste) und was dir jetzt fehlt, weniger die gehaltene Heilung und den Zufluss aus der Beute. Die übrigen Kämpfe sind die auf dem kürzesten Weg zum Endgegner, der Endgegner
eingeschlossen. Heilgegenstand: seine Heilung, mit der Mehrheilung deiner Ausrüstung, höchstens was du noch heilen
kannst (K10, A659). Schützender Gegenstand (A668): was er im schwersten gemessenen Kampf abfängt, solange er steht – die
Minderung ihren Anteil am Schaden im besten Fenster ihrer Dauer, die Reflexion den magischen Schaden darin mal ihrer
gemessenen Rate (*Reflexion nach gemessener Rate*), Blink die
physischen Treffer in Folge, so viele wie Stapel, innerhalb seiner Dauer. Die Treffer misst RSR wie die Last (Zeit,
Schaden, Angriffsart, in diesem Gebiet, sonst über alle Bretter seit dem Laden); ohne gemessene Treffer zählt der ganze
Kampf. Dauer und Stapel liest RSR aus dem Wirktext („Duration: 60s", „Grants five stacks of Blink"). *Paare:*
Ausrüstung, die die Dauer eines Gegenstands verlängert („When carrying an ice shield, duration increases to 90s"), zählt
den Zuwachs auf die gehaltenen; ein angebotener Gegenstand zählt mit der Dauer, die deine Ausrüstung ihm gibt. Ein
Mittel, dessen Status einem gehaltenen Gegenstand mehr gibt (Spirit of the Breathtaker: drei Blink mehr), zählt diesen
Zuwachs. Trägst du eine Rote Schleife oder wählt die Skala sie, heilt jedes Serum 50 % seines Ziels
(„When carrying a crimson ribbon, restores 50% …"): Es zählt als Heilgegenstand, und die Schleife zählt die Heilung der
gehaltenen Seren, beides höchstens was du noch heilen kannst. Der Arzneibeutel
(„Procures one random beast potion upon resting at campsites", A669) zählt je Campsite, die auf jedem Weg zum Endgegner
liegt, den kleinsten Bestien-Trank (G1 bis G4: 10, 23, 36, 50 %, also 10 %), mit der Mehrheilung deiner Ausrüstung,
höchstens was du noch heilen kannst: Welcher kommt, ist Zufall, und eine Campsite auf nur einem Weg ist nicht sicher –
die Skala unterschätzt ihn eher. Eine Rauchbombe (A671) zählt wie im Laden (K10, „Nur was K8 benutzt“) nur den Teil des
Netto-Bedarfs des schwersten Wegs (`CarriesToFinal`), der über deine LP, die gehaltene Heilung und die Kämpfe
hinausgeht, die gehaltene Bomben schon ersparen; das Feiglingsmesser seine Fluchtchance mal diesen Teil. Grund: Das
Wegfenster empfiehlt die Flucht nur, wo der Weg mit Kampf nicht sicher ist (K10, „Flucht“); ein Wert darüber hinaus
zählte eine Wirkung, die nie eintritt. *Grund (A668):* Zählte ein Schutzgegenstand den ganzen schwersten Kampf: Auf
Brett 1 dauerte ein Kampf 61 bis 148 s (15 Kämpfe am 07.11.2026, ACT-Mitschnitt); das beste 30-s-Fenster hielt 51 bis
100 % seines Schadens, im Endkampf 55 %, das beste 60-s-Fenster im Endkampf 83 %, das 90-s-Fenster 92 %; die fünf
stärksten Treffer in Folge 48 bis 100 %, im Endkampf 48 % (27 Treffer, 23 davon Auto-Angriffe; alle Werte über alle
Angriffsarten, den magischen Anteil trennt der Mitschnitt nicht). Ein Gegenstand von 30 s zählte im Endkampf fast
doppelt und konnte einen Heilgegenstand verdrängen, der mehr bringt. Eine gleichmäßige Verteilung (Dauer durch
Kampflänge, dort 20 bis 49 %) unterschätzt: Der Schaden ballt sich. *Gegenthese A668-1 (bestes Fenster):* K8 setzt
Schutz gegen einen angekündigten Treffer oder im Endkampf, solange ein Gegner dich angreift – nicht genau am Anfang des
besten Fensters. Nicht widerlegt; das beste Fenster ist eine obere Grenze, die Skala überschätzt Schutz weniger als über
den ganzen Kampf, nicht gar nicht – Preis benannt. *Gegenthese A668-2 (Schleife ohne Seren):* Seren, die erst ein
späterer Laden bringt, zählen beim Kauf der Schleife nicht. Nicht widerlegt; was ein Laden anbietet, steht nirgends.
*Gegenthese A668-3 (Messung der Sitzung):* Die Treffer gelten seit dem Laden von RSR; nach einem Neustart zählt bis zum
ersten Kampf der ganze Kampf. Widerlegt für die Skala: Ohne gemessenen Kampf gilt sie ohnehin nicht (Rangfolge unter
*Wahl*). *Heiltranksammlung (A670):* Auto-potion stellt 40 % her, sobald deine LP unter 50 % fallen, und verfällt beim
Auslösen mit 50 % (unter Spirit of the Breathtaker 10 %); K8 setzt sie zu Beginn eines Bosskampfs, sie steht 150 s (mit
Diebesgewand 240 s). Die Skala zählt, was davon unter die Auslöseschwelle von 50 % fällt: von dem, was du noch heilen kannst, der Teil, der
dich unter 50 % brächte, davon der Anteil des schwersten Kampfes in den ersten 150 s ab seinem ersten Treffer, und davon
der Erwartungswert der Auslösungen – die erste sicher, jede weitere mit der Chance, dass die vorige nicht verfiel, jede
höchstens, was dann noch fehlt. Alle Werte liest RSR aus dem Text. Das Diebesgewand zählt den Zuwachs der Dauer, das
Flinkheitsmittel den der Chance. *Beispiel (ohne Mehrheilung, der schwerste Kampf ganz in 150 s):* Fehlen dir bis
einschließlich des Endkampfs nach deinen Tränken noch 90 %, brächte dich das 40 % unter die Auslöseschwelle: Die erste Auslösung
zählt 40 %. Fehlen 120 %: 40 % und mit 50 % weitere 30 %, zusammen 55 %; mit dem Flinkheitsmittel 67 %. Fehlen nur 40 %,
zählt sie nichts – deine Tränke tragen dich, und K8 setzt die Sammlung ohnehin erst gegen einen Boss. *Gegenthese A670-1
(gehaltene Sammlung):* Eine gehaltene Sammlung zählt nicht in der Heilung, die du schon hältst; die Skala kann für
dieselbe Not einen Trank dazu wählen. Nicht widerlegt; ihr Wert hängt an derselben Not, die er deckt – Preis: ein Trank
zu viel, nie einer zu wenig. *Gegenthese A670-2 (Bosskampf kürzer):* Dauert der Bosskampf kürzer als 150 s, bringt das
Diebesgewand nichts; das zählt die Skala so, weil der Anteil nach 150 s dann 0 ist.  Wie die Skala Block, Aufsaugen und
Status nach Ereignissen wiegt und was sie noch nicht wiegt, steht unter „Wirkungen außerhalb der Skala“. Vor der ersten
gemessenen Last zählt die Rangfolge unter *Wahl*.
- *Grund im Fenster:* Jedes Angebot steht im Fenster mit seinem Namen in der Sprache des Clients, seinem Wert auf der
  Skala und dem, was sie nicht misst; das empfohlene zuerst, mit dem Abstand zum nächstbesten.
- *Beispiel (sein Schatz vom 07.11.2026, Zahlen aus seinem Routenfenster kurz davor):* Ein Kampf kostete rund 4 %,
  Vorrat 36 %, danach noch drei Kämpfe (Gegner, Elitegegner, Endgegner), zusammen 12 % Last, davon 55,5 % physisch.
  Die Mystischen Schuhe: Ausweichen 8 % auf den physischen Teil, rund 0,5 %; +15 % Mehrheilung auf 36 % Vorrat, rund
  5,4 %; Bewegungstempo +50 % wie „Damage Taken −17,6 %“ (*TP, Abklingzeit, Krit-Stärke und Bewegung* unter
  „Wirkungen außerhalb der Skala“), auf 12 % Last rund 2,1 % – zusammen rund 8 % (meine Rechnung). Der Flammenschild:
  Blockstärke +50 % rund 0,35 % (0,28 × 0,21 × 0,5 × 12 %), dazu sein Aufsaugen nach dem Feueranteil der Last; die
  Ninja-Augenklappe: Hast über das Tempo auf dem Auto-Anteil (*Tempo: Angriffswerte auf derselben Skala*). Das
  Bestien-Pulver III: 40 % für dich und die Verbündeten in der Nähe, einmal. Was davon zählt, hängt am Bedarf: Sind
  Elite- und Endkampf gemessen und so leicht wie hier gerechnet, deckt der Vorrat von 36 % die 12 % Last; das Pulver
  und die Mehrheilung der Schuhe bringen dann nichts mehr, und die Schuhe gehen mit rund 2,6 % (Ausweichen und
  Bewegung) vor. Sind sie ungemessen, zählt jeder mit einer vollen Leiste, der Vorrat reicht nicht, das Pulver zählt
  seine 40 % und geht vor. Das Fenster nennt den Wert jedes Angebots.
- *Der Laden:* Er wählt mehrere Stücke mit Marken auf derselben Skala, Stück für Stück nach dem Wert je Marke (K10,
  „Eine Skala, sobald ein Kampf gemessen ist", A659).
- *Gegenthese 1 (Ausrüstung unbekannt):* Ohne gelesenes Fenster kennt RSR deine Ausrüstung nicht und zöge ein Stück
  vor, dessen Wirkung du schon trägst. Widerlegt: Das Schatzfenster führt die getragene Ausrüstung selbst (A808, *Was
  gehalten wird*), also auch, was ein Zufallsfeld gab. Einen freien Ausrüstungsplatz nimmt RSR nur an, solange im Lauf
  kein solches Fenster gelesen ist.
- *Gegenthese 2 (Daedalus' feste Gewichte):* Daedalus wertet mit festen Gewichten je Wert (LP +1,0, Schaden genommen
  −1,5 …). RSR rechnet wie im Laden am gemessenen Schaden der Kämpfe (A570) – dieselbe Skala an beiden Stellen, keine
  zweite.
- *Gegenthese 3 (Wahl von Hand mit Diebesmesser):* Nimmt er die erste Wahl selbst, weiß RSR nicht, welche Zeile
  genommen ist, und kann sie erneut empfehlen. Nicht widerlegt; das Spiel gibt sie nicht zweimal, und die zweite Wahl
  trifft er.
- *Tempo: Angriffswerte auf derselben Skala (A830; seine Hinweise vom 15.11.2026:
  „ist ‚hast' bei den buffs nicht eine beschleunigung der Angriffe und somit der angriffsstärke? … ich habe das gefühl, dass gewisse fähigkeitsboni überhaupt nicht gewertet werden",
  „je besser die begleiter im brett werden, desto geringer ist doch die gefahr. das müsste mit eingerechnet werden"
  und
  „das was nicht aufgrund externer recherche belegt werden kann, könnte doch durch einmaligen ingame kauf und nutzung belegt werden"):*
  - *Regel:* Das *Tempo* der Ausrüstung ist der Faktor, um den das Team schneller Schaden macht: dein Anteil am
    Teamschaden mal deinem Faktor plus der Anteil der Begleiter mal ihrem. Dein Faktor je Stück: (1 + Schaden
    ausgeteilt) · (1 + physischer · dein physischer Anteil) · (1 + magischer · dein magischer Anteil) · (1 + Kritrate
    · Krit-Mehrschaden) / (1 − Hast) / (1 + Verlangsamung); Stücke multiplizieren wie die Abwehr (meine Ableitung).
    Der Begleiterfaktor zählt nur Stücke, die auch auf ihn wirken, mit seinem eigenen physischen Anteil. Auf der Skala
    von Laden und Schatz senkt das Tempo nur den Teil deiner gemessenen Last, der aus Auto-Angriffen kommt (gemessen
    und mit einem Anfangswert gemittelt, „Wirkungen außerhalb der Skala“, *Anteile im Tempo: Anfangswert und
    eigene Messung*): Last mal (1 − Anteil + Anteil / Tempo). Beispiel: Tempo 1,1 bei 55 % senkt die Last um 5 %,
    so viel wie „Damage Taken −5 %". Das Fenster nennt bei jedem Angriffsstück sein Tempo.
  - *Futter im Tempo:* Futter mit „Damage Dealt", physischem oder magischem Schaden, Kritrate oder Hast macht den
    Begleiter, der es frisst, schneller – mit demselben Faktor wie ein Ausrüstungsstück, auf den physischen Anteil der
    Begleiter. Der Begleiterfaktor im Tempo ist das Mittel über den Kader, je Begleiter sein Futter (gefressen zählt,
    was das Begleiterfenster führt). Es gilt für jede Ausrüstung gleich, auch für keine: Das Tempo eines Stücks ist
    das Verhältnis mit und ohne es, und das Futter darf nicht als Wirkung des ersten Stücks erscheinen (A832). Die
    Hornwahl (K6, K7) zählt den Schaden eines Begleiters mit diesem Futterfaktor statt nur mit „Damage Dealt"; die
    Futterempfehlung bricht einen Gleichstand der wirksamen LP mit ihm. Grund (Fall A830): RSR las
    „Physical Damage Dealt +25 %" (Eier-Simulakrum) als „Damage Dealt" und zählte Hast und Kritrate im Futter gar
    nicht.
  - *Grund (Fall A830):* Die Skala zählte nur Werte, die Schaden abhalten (LP, Schaden, Verwundbarkeit, Ausweichen,
    Heilung). Schaden ausgeteilt, physischer und magischer Schaden ausgeteilt, Kritrate, Hast und Verlangsamung nannte
    das Fenster nur. Das betrifft in `XBMItem` 21 Stücke mit „Damage Dealt", 14 mit „Physical Damage Dealt", 13 mit
    „Critical Hit Rate", 13 mit Hast, 5 mit „Magic Damage Dealt" (Ausrüstung und Futter, gezählt 15.11.2026). Hast ist
    im Blatt selbst erklärt:
    „Reduces weaponskill cast time and recast time, spell cast time and recast time, and auto-attack delay"
    (Ninja-Gewand, Rahmkäse-Simulakrum) – deine Waffenkünste und Auto-Angriffe kommen um den Anteil schneller.
  - *Wen es trifft:* Bestienausrüstung wirkt auf dich; nur ein Stück mit „※Effects also apply to summoned familiar"
    (Krone der Wildheit, Stab der Weisheit) auch auf den Begleiter. Futter wirkt auf den Begleiter, der es frisst.
  - *Wie viel Schaden du selbst machst (gemessen, ACT 15.11.2026, Crucible, zwei Mitschnitte):* Auf die Gegner kamen
    von dir 369.979, von deinen Begleitern 177.261 Schaden, von anderen 12.952 – du machst rund zwei Drittel (68 %)
    des Teamschadens, mit Schildspalter, Klingenbiss, Schmetteraxt, Schildansturm und 39.333 aus Auto-Angriffen.
    Kritische Treffer machen das 1,42-Fache (Attacke 71 gegen 50, Klingenbiss 529 gegen 380, Schildspalter 650 gegen
    455, Schmetteraxt 173 gegen 120, je Median), direkte Treffer das 1,24-Fache; Krit-Rate rund 10 %.
  - *Was davon dich schützt (gemessen, ACT 15.11.2026, Brett 2, zwei Mitschnitte):* Auf dich kamen aus Gegnertreffern
    5.631 Schaden, davon 3.239 (57 %) aus Auto-Angriffen; auf deine Begleiter 12.899, davon 8.215 (64 %). Die
    Auto-Angriffe der Gegner tragen im Crucible eigene Aktionen (`Action` 50784, 49680, 50216: Kategorie
    „Auto-attack", ohne Namen), nicht 7 und 8 – RSR liest die Kategorie aus dem Blatt. Belegt ist: Ein Gegner greift
    automatisch in festem Takt an („auto-attack delay", das Hast verkürzt), ein Kampf, den das Team schneller beendet,
    hat also im selben Verhältnis weniger Auto-Angriffe. Ob er auch weniger Fähigkeiten auf dich bringt, belegt keine
    Quelle und kein Mitschnitt (Bosse wechseln an LP-Schwellen, und jede Mechanik kommt trotzdem).
  - *Was RSR selbst misst (Z15):* deinen Anteil am Teamschaden, deinen und den physischen Anteil der Begleiter
    (Angriffsart jedes Treffers), den Krit-Mehrschaden (je Aktion kritische gegen gewöhnliche Treffer, Kennzeichen im
    Treffer) und den Anteil der Auto-Angriffe an deiner Last – laufend, über die Sitzung. Dein Anteil
    und der Auto-Anteil starten beim Mittel der Mitschnitte und gehen mit jedem Kampf in die eigene Messung über
    („Wirkungen außerhalb der Skala“, *Anteile im Tempo: Anfangswert und eigene Messung*). Bis zur ersten Messung
    gelten sonst: Krit-Mehrschaden 42 %, alle Waffenkünste physisch.
  - *Nicht im Test des Wegs, an der Campsite und in den gelernten Lasten:* Diese Rechnungen halten Schutz, Rast,
    Futter und Käufe zurück (K15). Sie rechnen mit den gemessenen Lasten je Kampf und Rang (A729) – stärkere Begleiter
    senken die Gefahr dort über die Messung, nicht über eine Annahme.
  - *Verworfen (A830):* Das Tempo als Teiler jeder Last, auch im Test des Wegs und beim Lernen. Die Annahme
    „Last wächst mit der Dauer" ist für die Senke nicht belegt, und die Tafeln halten den schwersten Wert: Ein
    schneller Lauf hätte die Last dauerhaft verzerrt, ein noch schnellerer sie unterschätzt. Der Weg galt dann als
    getragen, und Sparsamkeit, Geizhals, Rast und Futter hielten Schutz zurück, den er brauchen konnte (C206).
  - *Nicht in den Verlusten der Begleiter (K11):* Sie halten einen Begleiter für den Endkampf zurück und lernen den
    größten Verlust je Einsatz (Tafeln mit dem schwersten Wert) – dieselbe Lage wie der Test des Wegs; ein Einsatz
    dauerte am 15.11.2026 14 bis 61 s (Quartile, 62 Einsätze), ein schnelleres Team kürzt ihn nur, wo die Gegner
    vorher fallen. Stärkere Begleiter zählen dort über die Verluste je Rangstufe (A703, A729). *Preis:* Die Reserve
    hält eher zu oft zurück als zu selten.
  - *Bleibende Schwächen, mit Preis:* Der Anteil am Teamschaden ist mit der getragenen Ausrüstung gemessen (wenig zu
    hoch, Wirkung nur auf der Skala). Der Krit-Mehrschaden ist früh in der Sitzung verrauscht (Mittel der
    Verhältnisse, direkte Treffer und Schwächen darin). Hast wirkt laut Blatt nicht auf oGCDs; die Formel nimmt sie
    für deinen ganzen Schaden (höchstens Hast mal Anteil der oGCDs). Kritrate als Prozentpunkte ist meine Lesart
    (unbelegt).
  - *Gegenthesen:* (1) *Angriffswerte schützen dich auch über die Fähigkeiten der Gegner:* unbelegt (*Was davon dich
    schützt*); gezählt wird nur der Anteil der Auto-Angriffe. (2) *Ausgeliefert, und nichts ändert sich:* Ohne
    Angriffsstück im Angebot bleibt die Wahl gleich; sonst steht es mit einem Wert und seinem Tempo im Fenster, und
    die Spur „crucible pace: …" zeigt Anteil, Krit-Mehrschaden und Auto-Anteil.

### K14 – Endkampf vorbereiten: Lager und Futter

(A631; seine Vorschläge vom 06.11.2026:
„beim letzten rasten vor dem endgegnern im brett wäre eine empfehlung hilfreich, welche beiden begleiter man zum heilen auswählen sollte"
und
„beim händler für essen im brett sollte nahrung für die begleiter gegen endgegner brett empfohlen werden, welche nahrung für welchen begleiter. also drei stück").
*Im Kampf:* Wer an der letzten Campsite mitruht, kommt mit mehr LP in den Endkampf, auf Brett 1 zu zweit mit einem Anteil von 30 %
(je Lager verschieden, K10, „Campsite, gebaut“, *Mechanik*);
Futter gibt einem Begleiter bis zu +50 % maximale LP, −5 bis −35 % erlittenen Schaden (`XBMItem` 177 Onion Simular −5 %,
169 Black Scorpion Simular −35 %) oder weniger Verwundbarkeit. Ohne beides trägst du die Treffer des Endgegners, wenn
seine Heiler fallen.
- *Der Weg aus den Blättern* (Daedalus c4a788f, `CrucibleRoute.cs`, am Client gelesen 31.10.2026 und an zwei
  Brettplänen des Wikis Feld für Feld geprüft; Werkzeugquelle): `XBMContentStageEvent` hat je Brett eine Unterzeile je
  Feld, roh gelesen Spalte 0 der Zug, 1 die Art (1 Start, 2 Gegner, 3 Elite, 4 Endgegner, 5 Laden, 6 Campsite, 7
  Schatz, 8 Zufall), 2 ein Index – bei einem Kampf die Unterzeile von `XBMContentBattle` (0 der Endgegner), bei einem
  Zufallsfeld die von `XBMContentRandomStageEvent`, deren Zeile in `XBMRandomStageEvent` nennt, was es werden kann
  (Art, Index). `XBMContentStageEventMap` zeichnet das Brett: Zeilen mit Art größer 1 sind Wege von Feld zu Feld. Die
  Blätter tragen keine sprechenden Spaltennamen: EXDSchema führt für `XBMContentStageEvent`, `XBMContentStageEventMap`
  und `XBMRandomStageEvent` nur Platzhalter (`Unknown0` …) und für `XBMContentRandomStageEvent` nur den Verweis auf
  `XBMRandomStageEvent` (Fassungen a1e24a0c und e773c41a, gelesen 18.12.2026); RSR liest sie roh wie Daedalus. Brett
  1: Zug 1 Gegner, 2 Gegner|Gegner, 3 Campsite|Schatz, 4 Gegner, 5 Schatz, 6 Elite, 7 Schatz|Campsite, 8 Laden, 9
  Endgegner.
- *Wo du stehst:* Das Spiel führt das Feld nirgends (ClientStructs 0adb2e5: weder Agent noch Direktor; Daedalus
  bestimmt es aus der Position auf dem Brettplan). RSR kennt den letzten Kampf: Das Hornfenster nennt ihn
  (`XBMBattleDetail`-Zeile), und die ist auf genau einem Feld. Nach einem Feld ohne Kampf sagt es der Standort auf dem
  Boden (A1231; K10, „Weg“).
- *Letzte Campsite:* Eine Campsite ist die letzte, wenn vom letzten Kampf aus keine weitere – auch kein Zufallsfeld,
  das eine werden kann – erst nach einem weiteren Kampf erreichbar ist. Ohne lesbaren Plan (keine Wegzeilen) gilt
  keine als die letzte. Brett 1: die auf Zug 7; die auf Zug 3 nicht, weil nach dem Kampf auf Zug 4 noch eine kommen
  kann. *Gegenthese:* Ein Zufallsfeld wird keine Campsite, und die als „nicht letzte" gezeigte war doch die letzte.
  Preis: Die Empfehlung fürs Ende fehlt dort, die Vorauswahl bleibt.
- *Empfehlung an der Campsite:* Das Fenster „RSR - Crucible campsite" zeigt, wen RSR vorwählt und warum (K10: so
  viele, wie deine LP danach die Strecke bis zur nächsten Rast tragen, A661). An der letzten Campsite empfiehlt es
  dazu, wer für den Endkampf mitruhen soll:
  unter den stehenden, nicht vollen Begleitern, deren Futter die Rast nicht kostet (K10, „Futter an der Rast"), zuerst
  die Heiler und Schützer aus dem Plan des Endkampfs
  (K11, `FinalHealers`), dann die übrigen Begleiter dieses Plans, dann die übrigen nach ihrem LP-Anteil; so viele, wie
  das Lager nimmt (aus `XBMContentCamp` die kleinste Zahl der Lager, die von der Strecke aus erreichbar sind; lehnt das
  Fenster einen weiteren Begleiter ab, gilt die Zahl davor; ohne gelesenes Brett alle, die zählen). Es nennt, mit
  welchem Anteil du herauskommst. „Apply" wählt die
  Empfehlung im Fenster; ruhen drückst du. Die Vorauswahl ohne Klick bleibt bei K10: Deine LP sind der Lauf, und ob
  dein Rest gegen die Heilung deiner Heiler im Endkampf trägt, entscheidest du mit dem Klick.
- *Futter für den Endkampf:* Das Ladenfenster empfiehlt für die Begleiter aus dem Plan des Endkampfs (drei Hörner)
  Futter aus dem Angebot, das zu ihrer Art passt („Suitable for …kin", `XBMItem`, Art „Feed"; Art je Begleiter aus
  `XBMPet`). Maß ist, was ihn im Endkampf hält: seine wirksamen LP – Anteil jetzt plus Heilung beim Fressen, höchstens
  die neuen maximalen LP, geteilt durch den erlittenen Schaden nach Abzug von Schaden, physischer und magischer
  Verwundbarkeit und Ausweichen, gewichtet mit Stärke gegen Intelligenz der Gegner des Endkampfs (Blatt) –, gerechnet
  auf das Futter, das er schon trägt (Wirkungen multipliziert wie bei Ausrüstung, meine Ableitung, unbelegt). Bei
  Gleichstand mehr Schaden („Damage Dealt", auch physisch oder magisch), dann das billigere. Ein Futter, das weder
  wirksame LP noch gezählten Schaden bringt, empfiehlt RSR nicht (Bananen-Simulakrum: Ätherausbruch und Schaden nach
  kritischem Treffer, beides ungezählt); eines, das nur Schaden bringt, nach allen, die LP bringen, und mit diesem
  Grund. Nie Futter, das sich selbst einen Zustand zufügt (Blood, Mucus, Black Scorpion Simular), wie bei Ausrüstung.
  *Futterplätze (sein Hinweis vom 07.11.2026: „mehr verfüttern als felder da sind, ist nicht möglich"):* Jeder
  Begleiter frisst höchstens so viel Futter, wie er Plätze hat – in seinem Fenster Adaman-Taimai, Drakon und Kaktor je
  zwei, Geist fünf. Das Begleiterfenster (`XBMPetParty`) führt je Begleiter, wie viele er trägt und tragen kann, und
  welche (ECommons `FedCurrent`, `FedMax`, `FedItems`, Werte 72, 73 und ab 7 einer Zeile, Werkzeugquelle; Daedalus
  2644cbe liest 72 an derselben Stelle). RSR merkt sich das je Begleiter, sooft das Fenster steht – am Hornfenster vor
  jedem Kampf, an der Campsite, beim Füttern –, für diesen Lauf (A662: Ein neuer Lauf auf demselben Brett ist dasselbe
  Gebiet; je Gebiet gemerkt, erbte er die Plätze und die Ausrüstung des vorigen, bis das Fenster wieder stand). Ein
  Begleiter frisst dasselbe Futter nicht zweimal: Das Spiel lehnt eine Wiederholung ab (LazyCrucible, dajoey/lalalazy
  cb5bf32, `DESIGN.md` §2: in ihren aufgezeichneten Futterfenstern war jede Ablehnung eine Wiederholung;
  Werkzeugquelle) – RSR empfiehlt keinem Begleiter ein Futter, das er schon trägt oder das ihm die Liste schon zuteilt
  (A679). Empfohlen wird nur für einen freien Platz, Stück für Stück (A662): das Paar aus Futter und Begleiter, das
  einem Heiler oder Schützer des Plans am meisten bringt, dann das, das einem der übrigen am meisten bringt, so weit
  die Marken nach der Kaufliste reichen; darüber hinaus mit Vermerk. Die Liste nennt die Reihenfolge, und beim Füttern
  nennt RSR für das Futter in der Hand nach derselben Regel den Empfänger – wer der Liste folgt, bekommt dort
  dieselben Namen. Den Begleiter nennt das Fenster mit seinen LP, wie das Begleiterfenster sie zeigt
  („Kolibri 374/487"), nicht nur mit einem Anteil. Hat RSR das Fenster in diesem Lauf noch nicht gesehen, oder liest
  es keinen Höchstwert, gilt je Begleiter ein Platz, und das Fenster sagt es. *Warum Stück für Stück (A662):*
  Verteilte die Liste reihum (je Begleiter einer, Heiler zuerst, dann die zweiten Plätze) und nannte das Füttern den
  mit dem größten Gewinn, waren es zwei Regeln (Fall A662). In seinem Laden auf Zug 8 (07.11.2026) stand in der Liste
  Meerengel für den Goobbue und Champignon für den Kolibri; nach dem Meerengel nannte das Füttern für den Champignon
  den Goobbue. Reihum hing zudem an der Kaufreihenfolge: Wer erst den Meerengel fütterte, bekam für den Champignon
  wieder den ersten in der Runde. Stück für Stück, Heiler zuerst, folgt dem Zweck des Futters (die Heiler des
  Endkampfs halten dich und die anderen) und gibt in jeder Reihenfolge, die der Liste folgt, dieselben Empfänger.
  *Gegenthese:* Ein Schadensbegleiter auf wenig LP bekommt nichts, solange einem Heiler ein Futter noch etwas bringt.
  Nicht widerlegt, Preis benannt: Schaden vor Sicherheit tauscht seine Vorgabe nicht; sein Futter kommt, sobald die
  Heiler nichts mehr gewinnen oder keinen Platz haben. Grund der Plätze: Ohne sie empfiehlt RSR jedem Begleiter eins,
  ohne seine Plätze zu kennen, und nimmt das erste passende Angebot auch ohne Gewinn – so kam ein Bananen-Simulakrum
  für Drakon, der beide Plätze belegt hatte, mit „effective HP rises 0 %"; dort stand „heals or protects" vor dem
  Grund – die Rolle des Begleiters, die sich als Wirkung des Futters las. *Seine Lage (07.11.2026, Laden auf Zug 8 von
  Brett 1, danach der Endgegner):* Plan Adaman-Taimai, Drakon, Kaktor. Toast für Adaman-Taimai, Porcinipilz für Drakon
  (dazu ein Eier-Simulakrum von vorher), Frischkäse für Kaktor (dazu Beeren) – danach waren Drakon und Kaktor voll,
  Honig füllte Adaman-Taimais zweiten Platz. Richtig wäre danach: kein Futter mehr, weil kein Platz frei ist. Ob eine
  Campsite danach noch kommen kann, steht dabei: Ruht ein Gefütterter dort, verliert er das Futter
  („Familiars that rest will lose current effects of feed"); Lily Simular hält es. Gekauft und gefüttert wird von
  Hand. Namen von Futter und Begleitern zeigt das Fenster in der Sprache des Clients (Blatt `XBMItem`; der Begleiter,
  wie ihn das Begleiterfenster nennt), sonst englisch. *Gegenthese (Futterplätze nach der Rast):* Ruht ein Gefütterter
  an der Campsite und kommt der Laden ohne Kampf danach (Brett 1: Zug 7 Campsite, Zug 8 Laden), sieht RSR seine Plätze
  noch belegt, bis das Fenster wieder steht. Nicht widerlegt, Preis benannt: Die Ladenliste empfiehlt ihm dann zu
  wenig; beim Füttern liest RSR die Plätze neu und nennt ihn. RSR lässt einen Gefütterten nur mit Lilien- oder
  Lassi-Simulakrum ruhen oder um nicht zu fallen (K10, „Campsite“, *Futter an der Rast*); mit Lassi nur, wenn er danach mehr wirksame LP hat,
  und dann endet sein Futter, und die Plätze sind frei. *Gegenthese (maximale LP):* „Maximum HP +X %" hebt die
  aktuellen LP nicht mit; gerechnet wird ohne. Beleg: sein Mitschnitt vom 07.11.2026: Kaktor stand vor dem
  Frischkäse-Simulakrum (+50 % maximale LP, 26 % beim Fressen) auf 550/550 und danach auf 763/823 – die LP bleiben,
  die Heilung beim Fressen zählt auf das neue Maximum (550 + 26 % von 823 = 764).
- *Beim Füttern:* Öffnet das Begleiterfenster zum Füttern (`AgentXBMPetParty` Modus 3 „buy feed", 4 „buy feed result",
  5 „feed detail", ClientStructs 0adb2e5; das Futter in `ReaderXBMPetParty.FeedItem`, ECommons 65be12d), nennt das
  Fenster, wem es zugedacht ist, nach den Plätzen, die das Fenster jetzt zeigt, mit der Regel der Liste: unter den
  Heilern und Schützern des Endkampfplans mit freiem Platz der, dem es am meisten bringt, sonst unter den übrigen; hat
  keiner einen freien Platz oder bringt es keinem etwas, sagt es das. RSR klickt dort nichts.
- *Sperre:* Die Campsite-Wahl (K10) erkennt das Lager an Modus 4. Den nennt ClientStructs „buy feed result"; Daedalus
  sah ihn im Spiel an der Campsite. Läuft ein Futterkauf (Modus 3 oder 5 gesehen, seit das Fenster offen ist, oder ein
  Futter im Fenster), klickt RSR dort nicht: Ein Klick wählte sonst, wer frisst.
- *Verworfen:* (a) Am letzten Lager ohne Klick für die Begleiter rasten, auch wenn du nicht voll herauskommst – die
  Bilanz hängt an Endkampf-Lasten, die nur für dich gemessen sind; (b) Futter schon an jedem Laden – vor einer Campsite
  geht es verloren oder hält den Begleiter vom Rasten ab; (c) Futter nach Schaden zuerst – Sicherheit vor Schaden.
- *Der Plan des Endkampfs (A662; seine Meldung vom 07.11.2026:
  „ich sollte gobue füttern und dann wird sie nicht für den kampf genommen. also war das futter verschwendet"):*
  Futter, Rast für den Endkampf und Reserve (K11) lesen einen Plan; das Hornfenster des Endkampfs wählt die Hörner.
  Beides ist dieselbe Rechnung mit denselben Eingaben: LP jetzt (K11, wie das Hornfenster sie liest),
  „übersteht den Einsatz", synchronisierter Rang, Futter. RSR rechnet den Plan neu, sobald sich davon etwas ändert,
  außerhalb des Kampfes auf dem Brett, nicht nur am Hornfenster vor einem anderen Kampf (nur mit
  „Set the battlehorns between fights", denn ohne sie wählt RSR die Hörner nicht). „Übersteht den Einsatz" zählt im
  Plan mit den LP von jetzt erst, wenn keine Campsite mehr kommen kann: Davor zählen alle als überstehend, weil eine
  Rast ihre LP noch hebt und der Plan sagt, wen sie heben soll (K11: ein knapper Endkampf-Heiler ruht zuerst); danach
  sind die LP von jetzt die im Endkampf. Futter zählt in jeder Hornwahl auf dem Brett (K6): Ein Begleiter mit
  „Damage Dealt +x %", Hast oder Kritrate bringt entsprechend mehr Schaden (Futterfaktor, „K6: Hörner im Hornfenster“;
  Tempo unter K13, *Tempo: Angriffswerte auf derselben Skala*, *Futter im Tempo*), ob einer mit „Damage Taken −x %"
  einen Einsatz übersteht, entscheidet „K6: Hörner im Hornfenster“, *Übersteht den Einsatz*. Damit hebt Futter nur den
  Wert dessen, der es frisst: Ein Plan, der ihn enthielt, bleibt der beste oder wird von einem anderen mit ihm
  geschlagen – das Futter geht nicht an einen, den die Hornwahl danach liegen lässt. *Grund (Fall A662):* Stammt der
  Plan vom Hornfenster vor dem Elitekampf – mit den LP von damals, ohne „übersteht den Einsatz" und ohne Futter – und
  wählt RSR am Endkampf mit den LP danach, mit dieser Prüfung und wieder ohne Futter neu, laufen zwei Rechnungen. In
  seinem Lauf stand im Laden „Meerengel → Goobbue, heals or protects in the final" und „Champignon → Kolibri";
  gefüttert wurden der Goobbue, am Endkampf lagen Karpfenkröte, Morbol und Kobalos auf den Hörnern. Welche der
  Abweichungen dort den Ausschlag gab, zeigt keine Spur (keine Datei zu diesem Lauf); dass zwei Rechnungen mit
  verschiedenen Eingaben liefen, ist am Code belegt. *Gegenthese (gleichauf):* Unter gleichem Schaden entscheidet am
  Hornfenster noch, wer schon auf einem Horn steht („behalten", B5). Das ändert den Plan nur bei exakt gleichem
  Schaden, nach Heilern und „übersteht den Einsatz". *Gegenthese (LP fallen nach dem Futter):* Auf Brett 1 liegt
  zwischen dem letzten Laden und dem Endkampf kein Kampf (Zug 8 Laden, Zug 9 Endgegner); liegt auf einem Brett einer
  dazwischen, rechnet RSR den Plan danach neu, und das Futter kann an einen gegangen sein, der dort fiel – derselbe
  Preis wie jede Vorbereitung vor einem Kampf.    *Ausgeliefert, und nichts ändert sich?* Ohne Hornfenster in diesem
  Lauf (kein letzter Kampf bekannt) oder ohne Futter im Angebot.

### Horn der Rückkehr

(A1019; seine Frage vom 06.12.2026,
„warum hatte ich beim endboss immer noch zwei verbrauchsgegenstände ‚horn der rückkehr‘ im inventar?“, und sein Auftrag
„Horn im vollen Loop umsetzen“):
- *Beleg:*
  - `XBMItem` 96 „Blessed Horn“: „Revives an incapacitated familiar. ※Can only be used while traversing a Crucible
    board.“ Verkaufswert 135, im Laden 300 Marken.
  - Der Direktor nimmt es mit der Nummer des Begleiters (`InstanceContentCrucibleOfTheUnbroken.UseItem(slot, beastId)`,
    FFXIVClientStructs 296b9cb, 05.12.2026: „Only applicable for the ‚Blessed Horn‘ item, which must be used on an
    incapacitated pet“).
  - Ein gefallener Begleiter fehlt für den Rest des Bretts, auch im Endkampf; das Lager heilt ihn nicht (K10,
    „Campsite“, *Mechanik*).
  - Ob die Wiederbelebung den Bonus „Keine Verluste“ zurückgibt, ist unbelegt; Punkte zählt RSR dafür nicht.
- *Messung:* Stürze je Kampf, gezählt beim Ende jedes Einsatzes, in dem der Begleiter fiel (`CloseFamiliarUse`).
  Bis zu zehn eigenen Kämpfen gilt der Rückfall aus seinen Mitschnitten: 8 Stürze in 223 Kämpfen (11.11.–05.12.2026,
  A1011).
- *Optionen (A1019):* (0) Nullvariante: Das Horn bleibt ungenutzt im Inventar, und ein gefallener Begleiter fehlt bis
  zum Endkampf – sein Fall: zwei Hörner beim Endgegner. (A) Das Horn einlesen, auf dem Brett nutzen, im Laden und im
  Schatz bei gefallenem Begleiter nehmen und nach Bedarf halten – gewählt. (B) Wie A, dazu Punkte für „Keine Verluste“
  zählen – verworfen: Ob die Wiederbelebung den Bonus zurückgibt, ist unbelegt.
- *Bewertung und Regeln:*
  1. *Nutzung:* Auf dem Brett, außerhalb eines Kampfs, setzt RSR ein gehaltenes Horn auf einen gefallenen Begleiter
     des Teams. Gefallen heißt: Er fiel in seinem letzten Einsatz dieses Laufs, oder der Teamagent zeigt ihn mit 0 LP.
     Zuerst einer aus dem Plan des Endkampfs, dann der nächste in der Reihenfolge des Teams. Laden, Schatz und Nutzung
     fragen dabei jeden Gefallenen, nicht nur den ersten: Liegt vor dem gefallenen Heiler ein Schadensbegleiter, den der
     Gegenstandsbonus zurückhält, gilt das Horn dem Heiler.
     - Selbstprüfung: Ist das Horn nach einer Sekunde noch im Platz, gilt der Versuch als abgewiesen. RSR versucht es
       für diesen Begleiter im Lauf nicht noch einmal und schreibt es in die Spur.
     - *Unter einem Gegenstandsbonus* (A1235): Das Horn ist ein Bändigerutensil (`XBMItem` 96, Typ „Crucible Item“); seine
       Nutzung verwirkt Sparsamkeit (750) und nimmt einen der zehn Gegenstände für Sammelleidenschaft (1.000). Solange ein
       Gegenstandsbonus steht und er den Weg bis einschließlich Endkampf trägt, geht das Horn deshalb nur, wo der Fall die
       Grundlage dieses Tests nimmt: Der Gefallene war im Plan des Endkampfs Heiler – die gelernten Verluste enthalten
       seine Heilung –, oder es leben weniger Begleiter, als es Hörner gibt – ein Horn bliebe leer, solange die anderen
       abklingen. Sonst bleibt es liegen, und das Team ruft den nächsten statt des Gefallenen. Trägt er den Weg nicht
       mehr oder ist der Bonus gefallen, geht es beim nächsten Halt auf dem Brett; geprüft wird je Bild.
       *Optionen:* (0) immer beleben – 750 bis 1.750 Punkte für einen Schadensbegleiter, den das Team ersetzt. (A) unter
       dem Bonus nie – ein gefallener Heiler fehlte im Endkampf, dem schwersten Kampf des Bretts, während der Test ihn
       noch mitrechnet. (B) nur, wenn kein anderer Endkampfheiler mehr einen Einsatz hätte – verworfen: Was der Ersatz
       heilt, ist an diesem Brett nicht gemessen. (C) gewählt.
       *Bilanz:* Besser: Der Bonus bleibt, wo die Sicherheit nicht am Gefallenen hängt. Schlechter: Der Ersatz macht
       weniger Schaden, die Kämpfe dauern länger. Wird der Weg dadurch zu schwer, hebt der Test die Sperre auf.
       *Falsifikation:* Kein Defekt? Widerlegt am Code – die Nutzung fragte nur nach dem Gefallenen. Option falsch? „Keine
       Verluste“ sinkt mit dem Fall von 1.000 auf 750, ob mit Horn oder ohne; ob die Belebung das zurücknimmt, ist
       unbelegt. Ausgeliefert, und nichts ändert sich? Bis zum 16.12.2026 fiel in seinen Spuren ein Begleiter; der Fall
       ist selten, und nur ein Lauf mit Horn und stehendem Bonus zeigt die Zeile „crucible horn: kept …“.
  2. *Kauf und Schatz:* Ist ein Begleiter des Teams gefallen und hält der Lauf kein Horn, nimmt der Laden das Horn als
     erstes nach einem zweiten Leben, nicht, solange Geizhals steht und du den Weg trägst (K15), und nicht, solange
     Regel 1 es wegen eines Gegenstandsbonus nicht nutzte – 300 Marken lägen dann ungenutzt im Inventar; der Schatz und
     die Beute ebenso als erstes nach einem zweiten Leben, ohne den Vorbehalt zu Geizhals, weil sie keine Marken kosten
     (dieselbe Rangfolge, `RankOffers`); hält Regel 1 das Horn zurück, geht dort der nächste Gegenstand vor. Grund für
     das zweite Leben zuerst: Deine LP sind der Lauf, ein gefallener Begleiter ist ein Horn. Preis: Bietet ein Schatz
     beides und hält der Lauf kein zweites Leben, kommt der Begleiter erst mit dem nächsten Angebot eines Horns zurück
     und fehlt bis dahin in jedem Kampf.
  3. *Halten und Verkaufen:* Gehalten wird das Horn, solange ein Begleiter gefallen ist oder vor dem Endkampf noch ein
     Kampf liegt, in dem einer fallen kann. Im letzten Laden ohne gefallenen Begleiter kann es nichts mehr bewirken:
     Es hat dann den Wert 0 und geht mit dem verkaufbaren Vorrat – den Stücken ohne Nutzen auf dem restlichen Weg
     („Plätze über das Brett“, A1014) –, wenn ein Kauf seine 135 Marken oder seinen Platz braucht, und sonst auch ohne
     Kauf, weil es im Endkampf nicht wirken kann (A1027, „Im letzten Laden und durch RSR selbst“). Es bleibt, solange
     Sammelleidenschaft auf dem Spiel steht oder Sparsamkeit steht.
  4. Die Zeile nennt die gemessene Sturzrate und die Kämpfe bis zum Endkampf, also die erwarteten Stürze, oder dass
     keiner mehr möglich ist.
- *SWOT:* Stärke: Ein gefallener Begleiter kämpft wieder, auch im Endkampf. Schwäche: Ein Horn hält einen Platz, bis
  der letzte Laden es verkauft. Chance: Ein Horn aus der Beute kostet nichts. Bedrohung: Der Teamagent übernimmt die
  LP eines Kampfs erst mit dem nächsten; gemildert durch den eigenen Nachweis des Sturzes und der Belebung: Zeigt er für einen belebten Begleiter noch
  0 LP, zählt der nicht als gefallen, bis der Agent LP für ihn zeigt oder er erneut fällt (A1842). Sonst kaufte RSR ein zweites Horn für ihn.
- *Gegenthese:* Das Spiel weist die Nutzung zwischen zwei Fenstern ab. Nicht widerlegt; deshalb die Selbstprüfung mit
  Abbruch für diesen Begleiter, und die Spur nennt jeden Versuch.
- *Falsifikation, ausgeliefert und nichts ändert sich?* Fällt kein Begleiter, nutzt RSR kein Horn; richtig so. Messweg:
  „crucible horn: … fell“, „crucible horn: used on …“, „crucible horn: revived …“, „crucible horn: refused …“, und die
  Ladenzeile des Horns mit der gemessenen Sturzrate.
- *Feste Werte (Ausnahmen, A1019):* der Rückfall 8 in 223 Kämpfen bis zu zehn eigenen; eine Sekunde für die Antwort des
  Spiels auf die Nutzung.

### K15 – Punkte der Bewertung

(seine Hinweise vom 11.11.2026; Grundlagen unter „Regeln des Spiels, die eine Strategie tragen“, Punkt „Punkte“; A689).
*Im Kampf und auf dem Weg:* Jeder Lauf vom 11.11.2026 verschenkte „kein Gegenstand" (750) schon vor dem ersten Kampf mit
Sand der Zeit als Versicherung, „keine Marken ausgegeben" (500) mit dem ersten Kauf und „keine Ausrüstung" (750) mit
einem Schatz; Lauf 3 rastete (1.000). Gestorben ist er dabei nie; die schwerste Last war der Endkampf mit 60 % seiner LP
ohne Ausrüstung.
- *Grundsatz (für jeden Bonus, den eine Handlung RSRs oder eine Empfehlung verwirkt):* Ein noch erhaltener Bonus wiegt
  gegen den Sicherheitsgewinn der Handlung. Sie geht, wo der Lauf ohne sie nicht sicher ist, sonst nicht. Ist der
  Bonus verwirkt, kostet jede weitere gleiche Handlung nichts mehr, und sie geht wie ohne Bonus. Gemessen wird die
  Sicherheit mit dem Test des Wegs (*Woran ein leichtes Brett feststeht*, *Der Test*); Rast und Futter verlangen dazu,
  dass der schwächste Endkampfheiler einen Einsatz übersteht (Boni „Nicht gerastet“ und „Nicht gefüttert“). Ist der
  Test unbekannt, geht die Handlung wie ohne Bonus (sichere Seite: Der Endkampf ist der schwerste, auf Brett 1 am
  11.11.2026 roh 60 % gegen höchstens 22 %). Preis: Ein Zwischenkampf, schwerer als jeder gemessene, trifft dich ohne
  Versicherung; die unmittelbare Gefahr im Kampf bleibt gedeckt. Das ist seine Spielweise auf die Punkte übertragen:
  Schutz, wo der Schaden wahrscheinlich ist, kein Schutz, der ohne Gefahr Punkte kostet. Das gilt unter jedem Ziel des
  Laufs (seine Vorgabe vom 14.11.2026, A806:
  „alle anderen regeln zum kauf, equipment, verbrauchsgegenständenutzung richten sich danach immer sicher zu sein und die hochmöglichste bonuszahl zu bekommen");
  was im letzten GCD des Endkampfs keine Sicherheit mehr bringen kann, wiegt nur Punkte gegen Punkte.
- *Haushalt bis zum Endkampf (A829; seine Fragen vom 15.11.2026: „im crucible sind am ende nach dem bosskampf immer
  noch viele verbrauchsgegenstände ungenutzt … also unnützer kauf? oder kauf auf sicherheit?", „oder ist die nutzung
  nicht ausgeprägt genug … oder reduziert das den score?", und die Präzisierung zum Weg, K10):* Gegenstände, Marken und
  Boni sind ein Budget des Laufs, eingeteilt über den ganzen verbleibenden Weg und nach jedem Ergebnis neu.
  - *Was am Ende zählt:* Ein Gegenstand ist nach dem Endkampf nichts mehr wert, außer als einer von zehn für
    Sammelleidenschaft (nicht Brett 1). Marken zählen nur für Geizhals (keine ausgegeben, 500) und Talerregen
    (mindestens 2.000 am Ende, 500, nicht Brett 1; `XBMScoreBonus` 20 „Rolling in Riches", deutsch „Talerregen").
    Verbleibende LP zählen nach der gemessenen Steigung des Bretts (*Gerade der LP-Punkte*), volle LP 250 dazu.
  - *Was der Upload vom 15.11.2026 zeigt (Brett 2, vier Abrechnungen):* Sparsamkeit fiel in jedem Lauf nach dem ersten
    Kampf mit dem Sand der Zeit, weil die gelernten Lasten den Weg auf 115 % deiner LP schätzten (*Grundsatz*: Schutz,
    solange der Weg nicht getragen ist); danach kostete kein Gegenstand mehr Punkte, solange keine zehn gehalten
    wurden. Nach dem Endkampf lagen in allen drei Läufen mit Kauf Grimoires der Unantastbarkeit, in einem dazu zwei
    Heiltränke, Bestien-Pulver und ein Serum. Talerregen bekam nur der Lauf ohne Kauf (2.262 Marken vor dem Endkampf);
    im Lauf davor kaufte RSR am ersten Laden für rund 800 Marken (Grimoire, Bestien-Heiltrank II, Händlerschuhe) und
    stand vor dem Endkampf bei 1.680 – ohne den Kauf rund 2.480 (meine Rechnung aus den Ladenzeilen), also 500 Punkte.
    Dafür brachte einer der Tränke am Ende volle LP (250) und LP-Punkte.
  - *Ursachen:* (1) Der Laden wertet einen Schutzgegenstand für das beste Fenster des schwersten Kampfs (K13,
    `ProtectionValue`), K8 setzt ihn außerhalb des Endkampfs aber nur gegen einen angekündigten Treffer auf dich ein,
    im Endkampf auch, sobald ein Gegner dich angreift. Dein Begleiter hält die Gegner; beides trat selten ein. Der
    Kauf war für einen Einsatz bewertet, den die Einsatzregel nicht vorsah – unnütz, nicht zu vorsichtig. (2)
    Talerregen wog der Laden nicht: Der *Grundsatz* verlangt jeden Bonus, den eine Empfehlung verwirkt; dieser fehlte
    (Defekt). (3) Die Heiltränke am Ende waren Versicherung nach deiner Spielweise: Gekauft, weil der Weg ohne sie
    nicht getragen war; dass er es im Nachhinein war, zeigt erst der Lauf. Ihr Preis sind Marken, also Talerregen, den
    der Laden nach Regel 2 wiegt.
  - *Häufiger nutzen senkt die Punkte nicht, wo kein Gegenstandsbonus mehr steht:* Dann kostet ein Einsatz nichts, und ein
    Rest am Ende ist nichts wert. Mehr Einsatz ohne Wirkung bringt aber auch nichts: Ein Grimoire, solange dich nichts
    trifft, fängt nichts.
  - *Regel 1 – Schutz nach Plan (K8 Schritt 6):* Steht kein Gegenstandsbonus auf dem Spiel (oder trägt er den Weg
    nicht), gehört ein gehaltener Schutzgegenstand zuerst in die Kämpfe, in denen du unter die Trankschwelle fällst,
    danach in die, in denen er am meisten abfängt (A1243). *Schwerer* ist ein Kampf danach so: Ein gefährlicher – seine
    gelernte tiefste Senke (A709) plus die Trankschwelle übersteigt deine LP, im laufenden Kampf die von jetzt, voraus
    volle – vor jedem ungefährlichen; unter gefährlichen der mit der tieferen Senke; unter ungefährlichen der mit der
    höheren rohen Last (K10, *Last je Kampf*). Ein Kampf ist geplant, wenn
    auf dem Weg voraus mit den meisten schwereren Kämpfen (ungemessen gilt schwerer; ein
    Zufallsfeld zählt einmal, wenn einer seiner Kämpfe schwerer ist) weniger solche Kämpfe liegen, als
    Schutzgegenstände gehalten werden – gezählt je Weg, nicht über alle Abzweige zusammen (A830). In einem geplanten
    Kampf geht der Schutz gegen einen angekündigten Treffer auf dich und, sobald ein Gegner dich angreift, das
    mindernde Mittel; welches Mittel gegen welche Angriffsart geht, auch ohne angekündigte Art, regelt K8 Schritt 6
    („K8: Gegenstände des Bretts“). Ein ungemessener laufender Kampf ist nicht geplant. Neu gerechnet wird mit jedem
    Kampf; sind die Wege noch nicht gelesen, höchstens einmal je GCD (A832: sonst legte jedes Bild im Kampf eine Suche
    an). *Warum zwei Maße:* Die Senke misst, wo du ohne den Schutz am tiefsten fällst, mit der Heilung der
    Begleiter; sie zeigt Gefahr. Die rohe Last misst, was dich trifft, also was der Schutz abfangen kann. *Im Kampf:* Auf
    Brett 1 (*Woran ein leichtes Brett feststeht*, Modell) liegt die Senke in Kampf 3 und 5 bei 23 %, im Endkampf bei
    12 %, roh 22, 21 und 60 %. Keiner ist gefährlich; ein einzelnes Grimoire geht deshalb im Endkampf und fängt dort mehr
    als doppelt so viel ab wie in Kampf 3, wohin es nach der Senke allein gegangen wäre. Gehst du mit 55 % LP in Kampf 3,
    liegt seine Senke mit einer Trankschwelle von 40 % darüber: Dann ist er gefährlich und bekommt den Schutz.
    *Optionen:* (0) nur die Senke – verschenkt den Schutz in einem Kampf, den die Begleiter ohnehin heilen. (A) nur die
    rohe Last – ließe dich in einem gefährlichen Kampf ohne ihn. (B) gebaut. *Preis:* Die rohe Last wächst mit der Dauer
    des Kampfs, der Schutz wirkt nur ein Fenster lang; zwei Kämpfe mit gleicher Last und verschiedener Dauer trennt sie
    nicht. *Falsifikation:* (1) *Kein Defekt:* widerlegt an Brett 1. (2) *Option falsch:* Fällst du vor dem Endkampf,
    fängt der aufgehobene Schutz nichts – dagegen steht der Vorrang der gefährlichen Kämpfe. (3) *Ausgeliefert, und
    nichts ändert sich?* Solange ein Gegenstandsbonus auf dem Spiel steht oder die Kämpfe ungemessen sind.
  - *Regel 2 – Talerregen im Laden:* Vergibt das Brett Talerregen, hält der Laden so viele Marken, dass du ohne
    weiteren Kauf mit 2.000 endest – deine Marken jetzt plus, was die Kämpfe bis zum Endkampf auf dem kürzesten Weg
    bringen (je Kampf der kleinste Ertrag, der zwischen zwei Läden desselben Laufs gemessen wurde – Schatz und
    Zufallsfelder machen ihn sonst zu groß; ein Kampf mit Merchant's Eye zählt als zwei; der Endkampf zählt nicht) –, solange du den Weg mit LP und gehaltener
    Heilung trägst wie bei Geizhals. Kauft der Laden, dann nur aus dem Überschuss darüber; der Schutz gegen einen
    Zustand, der unabhängig von den LP tötet, geht wie bei Geizhals aus allen Marken. Ein zweites Leben (Opferring,
    Bestien-Lebensfeder) kauft er unter dem Rest nur aus dem Überschuss: Es ist eine Versicherung ohne Gefahr, solange
    du den Weg trägst – der *Grundsatz*, wie bei Geizhals (A832: Der Rest gilt nur, wenn der Weg nach den gemessenen
    Lasten getragen ist). Reichen die Marken mit dem Ertrag nicht bis 2.000 oder ist der Ertrag ungemessen und die
    Marken jetzt unter 2.000, steht der Bonus nicht auf dem Spiel, und der Laden kauft ohne diesen Vorbehalt. Gemessen
    wird in jeder Sitzung neu. *Spur (A1031):* Die Zeile „crucible score: …Talerregen…“ steht im ersten Laden jedes
    Laufs und danach bei jeder Änderung; bei ungetragenem Weg und auf einem Brett ohne den Bonus nennt sie den Grund.
    Grund (Fall A1030): Schrieb sie nur bei geändertem Wert über alle Läufe hinweg und bei ungetragenem Weg gar nicht,
    stand am 07.12.2026 an keinem Laden eine, und ob die Regel lief, war nicht prüfbar.
  - *Optionen:* (0) Nullvariante: nichts ändern – Grimoires bleiben liegen, Talerregen fällt bei jedem Kauf. (1) Laden kauft
    keine Schutzgegenstände mehr – verwirft ihren Nutzen in Kämpfen, in denen dich Gegner angreifen (Entscheidung
    kappen). (2) Schutz bei jedem Treffer auf dich, sobald kein Bonus steht – verbraucht ihn im ersten leichten Kampf und
    fehlt im schwersten. (3) Schutz nach Plan (Regel 1) und Marken nach Plan (Regel 2) – gewählt. Rückbau: die Bedingung
    in Schritt 6 und der Markenrest im Laden; beide hängen an keinem gespeicherten Vertrag.
  - *Abwägung im Kampf:* (3) stärkt: Der Schutz steht im schwersten Kampf, wenn dich dort etwas angreift; der Endkampf
    behält ihn, solange er der schwerste ist. Talerregen (500) bleibt, wo der Weg getragen ist. Schwäche: Ein geplanter
    Kampf, in dem dich nur ein leichter Treffer trifft, verbraucht ihn – Preis: der Schutz fehlt in einem späteren
    Kampf, der leichter gelernt war. Bedrohung: Die Lasten je Kampf sind die schwersten je gesehenen; überschätzt einer
    seine Schwere, wartet der Schutz auf ihn. Ein Ertrag, der schwankt (Schatz, Beute), lässt Talerregen knapp verfehlen –
    dann fehlen Kauf und Bonus; der kleinste gemessene Ertrag je Kampf rechnet eher zu wenig, also eher Halten als Kauf,
    solange der Weg getragen ist. Im ersten Lauf einer Sitzung ist der Ertrag ungemessen: Dann hält der Laden nur, wenn
    die Marken schon 2.000 erreichen (Preis: Talerregen im ersten Lauf, wenn der Ertrag ihn erst bringen würde).
  - *Falsifikation:* (1) *Kein Defekt:* widerlegt – drei Läufe mit ungenutztem Grimoire, Talerregen nur ohne Kauf.
    (2) *Option falsch – ein Grimoire gehört an den Begleiter:* Schritt 7 schützt ihn gegen angekündigte Treffer, wenn er
    fiele; die Regel ändert dort nichts. (3) *Ausgeliefert, und nichts ändert sich:* Greift dich in keinem Kampf ein
    Gegner an und ist kein Treffer auf dich angekündigt, bleibt das Grimoire liegen; dann bewertet der Laden
    es weiter für das Fenster des schwersten Kampfs (Preis: Marken, gegen Talerregen gewogen). Nach dem nächsten
    Upload zeigt die Spur „crucible item: … planned fight", ob ein Schutz in einem geplanten Kampf ging, und „crucible
    score: shop keeps … for Talerregen", ob der Laden Marken hielt.
- *Woran ein leichtes Brett feststeht (A705, A706, A709; sein Auftrag vom 11.11.2026: „sobald feststeht, dass das
  aktuelle brett einfach zu lösen ist, können weniger begleiter mitgenommen werden, kann auf essen verzichtet werden,
  kann auf campen verzichtet werden"):* An dem, was er auf dem Weg wirklich verliert, Kampf für Kampf, ohne die Mittel,
  um die es geht.
  - *Was gemessen wird:* je Kampf zwei Größen, als Anteil seiner LP ohne Ausrüstung, gelesen je Rangstufe des Kaders
    („Gelernte Werte und der Rang der Begleiter“):
    der *Nettoverlust* (LP zu Beginn weniger LP am Ende) und die *tiefste Senke* (LP zu Beginn weniger die niedrigsten LP
    im Kampf) – beide **ohne seine eigene Heilung** (Gegenstände, eigene Aktionen), mit der Heilung der Begleiter.
    Die eigene Heilung zieht RSR in dem Augenblick ab, in dem seine LP um sie steigen, längstens einen GCD nach
    ihrer Meldung (A720): Was bis dahin nicht als Anstieg ankam – ein Treffer im selben Augenblick nahm es –, verfällt,
    statt später die Heilung eines Begleiters als eigene abzuziehen und den Kampf schwerer zu schreiben, als er war.
    Ohne den Abzug mäße RSR, was mit den Gegenständen übrig blieb, und sparte dann genau diese Gegenstände ein (Fall
    A706).
  - *Der Test:* Der Weg verlangt so viele LP, dass er in jedem Kampf über der Trankschwelle bleibt
    („Use HP potions below this HP") – unter ihr ginge ohnehin ein Heilgegenstand, und Sparsamkeit wäre verloren. Der
    Bedarf eines Wegs ist, von hinten gerechnet: die Senke des Kampfs, oder sein Nettoverlust plus der Bedarf des Wegs
    danach, je nachdem was größer ist; über Abzweigungen der schwerste Weg, an einem Zufallsfeld der schwerste Kampf.
    Er trägt den Weg, wenn seine LP (mit gehaltener Heilung, wo die Regel sie zählt) über Bedarf plus Trankschwelle
    liegen. Die gelernten Größen sind je die größte gemessene dieser Rangstufe: Ein Weg, den sie tragen, ist sicher, solange kein
    Kampf schwerer trifft als je gesehen (wie oft das geschieht, ist unbelegt). Ein ungemessener gewöhnlicher Kampf vor
    dem Endkampf zählt so schwer wie der schwerste gemessene des Bretts, wie im Laden und in der Empfehlung des Wegs
    (A799; K10, „Weg“, *Felder*); ein ungemessener Elite- oder Endkampf oder ein Brett ohne gemessenen Kampf macht
    den Test unbekannt (sichere Seite, *Grundsatz*). `CarriesToFinal` rechnet so; Sparsamkeit, Sammelleidenschaft,
    Geizhals, Mit leeren Händen, Schlaflose Nächte und Heilfasten lesen es. Die Teamgröße liest die Einsätze der
    Begleiter (K7). Die Wegempfehlung rechnet mit denselben beiden Größen (A721; K10, „Weg", Felder). Die rohe Last
    (A661) bleibt für die Rast nach K10, wo sie kleiner ist, für den Laden und die Heilung, die kein Kampf mehr braucht, wo sie Mittel
    dosiert: Sie rechnet ohne die Heilung der Begleiter und hält deshalb eher zu viel Heilung vor als zu wenig – der
    Preis sind Marken und ungenutzte Heilgegenstände am Ende, nicht LP.
  - *Ausgeschlossen – die rohe Last als Test (A706):* Sie summiert je Kampf den rohen Schaden am Spieler (`LearnLoad`);
    die Heilung eines Begleiters fehlt darin. Gelernt waren am 11.11.2026 für Brett 1 7, 22, 22, 21 und 60 % seiner LP
    ohne Ausrüstung, zusammen 132 %, für Brett 2 zusammen 151 % (`CrucibleFightLoads.json` aus seinem Upload): Am
    Anfang eines Bretts trüge er den Weg nach dieser Rechnung nie.
  - *Modell an seinen fünf Läufen vom 11.11.2026* (ACT, gerechnet wie der Code misst: die eigene Heilung abgezogen,
    sobald die LP um sie steigen; Anteile der LP mit der Ausrüstung des jeweiligen Laufs; Nettoverlust/Senke, je der
    größte über die Läufe): Brett 1 – Kampf 1 7/7, Kampf 3 23/23, Kampf 4 4/4, Kampf 5 23/23, Endkampf 12/12 %. Bedarf
    ab Brettbeginn 68 %, mit 40 % Trankschwelle 108 %: zu Beginn trägt er Brett 1 nicht. Vor dem Endkampf verlangt der
    Weg 12 + 40 = 52 %; er stand dort bei 48 % (Lauf 1), 82 % (Lauf 2) und 83 % (Lauf 3) – in den Läufen 2 und 3 trug
    er ihn: Die Rast in Lauf 3 und Futter und Käufe vor dem Endkampf waren dafür nicht nötig. Brett 2 – 12/12, 30/30,
    11/11, 8/8, Endkampf 48/48 %: ab Brettbeginn 109 %, vor dem Endkampf 48 + 40 = 88 %; er stand dort in beiden
    Läufen bei 96 % und trug ihn. Zieht das Modell die eigene Heilung schon mit ihrer Meldung ab, bevor die LP
    steigen, rechnet es die Senken der Kämpfe mit Heiltrank zu tief (Fall A709: Kampf 5 43, Endkampf Brett 1 36,
    Kampf 10 33, Endkampf Brett 2 76 %); der Code misst beim Anstieg (A709, C186).
    *Ergebnis:* Leicht ist ein Brett nicht als Ganzes, sondern ab der Stelle, von der an der Rest leicht ist; RSR
    stellt das an jeder Entscheidung neu fest. Mit stärkeren Begleitern sinken die Verluste, und die gelernten Werte
    folgen ihnen je Rangstufe („Gelernte Werte und der Rang der Begleiter", A729).
  - *Gegenthesen:* (1) *Kein Defekt:* widerlegt – im Fall A706 lernte RSR für den Endkampf von Brett 1 einen Nettoverlust von 0 %,
    weil ein Bestien-Heiltrank 505 LP heilte. (2) *Option falsch – ohne die Gegenstände wären auch die Begleiter anders
    eingesetzt worden:* Der Test misst, was mit dem Kader und der Hornwahl des gemessenen Laufs geschah; hält die
    Vorhersage nicht, greift die Heilung unter der Trankschwelle, und der Kampf lernt seinen höheren Wert.
    Preis: ein Bonus, der in diesem Lauf verloren geht. (3) *Ausgeliefert, und nichts ändert sich:* Bei seinen Werten
    trägt er beide Bretter erst vor dem Endkampf – dort entfallen Rast, Futter und Käufe; mehr ändert sich, sobald
    seine Begleiter den Rang des Bretts erreichen.
- *Kein Gegenstand (750; „Sparsamkeit", `XBMScoreBonus` 15, gebaut A689):*
  - *Unmittelbare Gefahr* geht vor und bleibt ungeschmälert: Heilung unter der Trankschwelle, Mittel gegen Gift,
    Schutz gegen einen angekündigten Treffer, der ihn unter die Trankschwelle brächte, Heilung und Schutz
    des Begleiters, der vor dem nächsten Webfenster fiele. Blind (Status 5381, 5389:
    „Encroaching darkness is lowering accuracy.“) senkt nur deine Trefferquote und gefährdet niemanden; der Laden
    führt es deshalb nicht als Sicherheitszustand (K10, „Laden, gebaut“). Augentropfen
    gehen deshalb bei erhaltenem Bonus nur wie Schaden und Stärkung, wenn belegt ist, dass er den Weg nicht trägt, oder
    unter der Trankschwelle als Heilung (A1234; K8, Regel 2).
    *Optionen:* (0) sofort gegen Blind – kostet 750, bei zehn gehaltenen Gegenständen 1.750 Punkte für höchstens 15 s
    bessere Trefferquote. (A) unter dem Bonus nie – unter der Trankschwelle verschenkt es eine Heilung von 25 %, und ein
    Heiltrank, der später noch taugte, ginge an ihrer Stelle. (B) gewählt.
    *Im Kampf:* In den 18 Mitschnitten bis 16.12.2026 stand Blind (5381, 5389) zwölfmal, immer 15 s lang, vom Lakhamu-Ebenbild
    und nie auf dem Spieler; der Fall ist selten. Preis: Unter Blind verfehlen
    deine Angriffe öfter, und der Kampf dauert länger; wie viel, nennt keine Quelle.
    *Falsifikation:* Kein Defekt? Widerlegt – der Schritt fragte nicht nach dem Bonus. Option falsch? Trägt er den Weg
    nicht, gehen die Tropfen wie bisher; trägt er ihn, deckt die Trankschwelle den längeren Kampf. Ausgeliefert, und
    nichts ändert sich? Solange nur Begleiter geblendet werden, ja.
  - *Wann ein angekündigter Treffer Gefahr ist (A704):* Solange ein Gegenstandsbonus auf dem Spiel steht und er den
    Weg trägt, gehen Schutz (Schritt 6) und Elementschutz (Schritt 9) nur, wenn der Treffer nach seiner gemessenen
    Größe – gezielt: die Tabelle gezielter Treffer (`AimedHitLeaves`, A540), Fläche: der angekündigte Anteil
    (`AnnouncedAreaShare`) – ihn unter die Trankschwelle brächte, oder wenn seine Größe nicht gemessen ist (sichere
    Seite). Der Schutz im Endkampf, „während ein Gegner ihn angreift", ist dann Versicherung und bleibt liegen. Ohne
    Gegenstandsbonus regelt K8 Schritt 6 („K8: Gegenstände des Bretts“), welches Mittel gegen welche Angriffsart geht.
    *Im Kampf (seine Läufe vom 11.11.2026):* Das Grimoire der Unantastbarkeit ging bei 78 % LP gegen den Tankbuster
    der Terrormilbe, ein Bestien-Feuerresistenzmittel bei 63 % gegen einen Feuertreffer des Ogers; kein Treffer nahm
    in diesen Läufen mehr als 17 % seiner LP. Sparsamkeit war in diesen Läufen schon vor dem ersten Kampf mit dem Sand
    der Zeit verloren (*K15 – Punkte der Bewertung*); ohne diesen Verlust hätte jeder der beiden Einsätze 750
    gekostet, ohne dass ein Treffer ihn unter 40 % gebracht hätte (78 − 17 = 61 %, 63 − 17 = 46 %). *Gegenthese 1 –
    Gift nach dem Treffer:* Der Tankbuster der Milben legt Gift; die Last des Gifts trägt das Gegenmittel gegen Gift,
    nicht der Schutz. *Gegenthese 2 – Die gemessene Größe unterschätzt:* Die Tabelle hält je Treffer den größten
    gemessenen Anteil; ein größerer bringt ihn unter die Trankschwelle, dort greift die Heilung, und die Tabelle lernt
    den größeren Anteil. *Preis:* einmal Heilung unter der Schwelle statt Schutz davor. *Gegenthese 3 (ausgeliefert,
    und nichts ändert sich):* Die Größe ist auf einem Brett nie gemessen – dann geht der Schutz ohne diese Prüfung,
    und die Tabelle lernt aus dem Treffer.
  - *Versicherungen ohne Gefahr* – Sand der Zeit, Bestien-Lebensfeder, Bestien-Heiltranksammlung gegen einen Endgegner
    – gehen bei erhaltenem Bonus nur, wenn der Test des Wegs (*Woran ein leichtes Brett feststeht*, *Der Test*; ohne
    Rast auf dem Weg, mit der getragenen Ausrüstung) nicht trägt oder unbekannt ist. *Fall vor der Behebung
    (14.11.2026, Brett 2, A799):* Vor Kampf 8 nahm RSR den Sand der Zeit, weil ein Kampf auf dem Weg zum Endkampf nie
    gemessen war, bei 4 % Last je Kampf; das kostete Sparsamkeit (750). Mit der Regel zählt dieser Kampf als
    schwerster gemessener, und der Sand bleibt liegen. Die Spur nennt den Kampf, der ungemessen ist.
  - *Schaden, TP und Stärkung aus Gegenständen* gehen bei erhaltenem Bonus nur, wenn belegt ist, dass er den Weg nicht
    trägt – eine unbekannte Last gibt sie nicht frei (A796): Sie schützen nicht, und die unmittelbare Gefahr deckt die
    Heilung unter der Trankschwelle. Seine Vorgabe dazu steht unter K10, „Laden, gebaut“, *Nur was K8 benutzt*. *Fall
    vor der Behebung (14.11.2026, Brett 2, A797, A799):* Zu Beginn des Endkampfs hielt er zehn Gegenstände
    (Sammelleidenschaft, 1.000); RSR nahm die Bestien-Feder (100 TP), weil ein Kampf auf dem Weg nie gemessen war und
    eine unbekannte Last sie damals freigab, danach einen Reißzahn und Bestien-Pulver I – der Endkampf kostete ihn
    32 %, kein Gegenstand war nötig.
  - *Heilung, die kein Kampf mehr braucht,* geht im Endkampf bei erhaltenem Bonus nur im Endfenster und nur, wo ihr
    Wert den Bonus aufwiegt; sonst bleibt sie liegen (*Am Ende des Endkampfs*, „Gegen einen erhaltenen
    Gegenstandsbonus“).
- *Keine Marken ausgegeben (500; „Geizhals", 19), keine Ausrüstung (750; „Mit leeren Händen", 13; gebaut A690):*
  - *Laden:* Solange in diesem Lauf nichts gekauft wurde und der Spieler mit seinen LP und der gehaltenen Heilung die
    schwerste Last bis einschließlich Endkampf trägt, empfiehlt der Laden nur den Schutz gegen einen Zustand der
    kommenden Kämpfe, der unabhängig von den LP tötet (K10, „Laden, gebaut“, Punkt 2; etwa Verhängnis auf Brett 2):
    Gegen ihn hilft keine LP-Rechnung. Kein zweites Leben, keine Ausrüstung, keine Heilung. Gekauft gilt, sobald der
    Laden eine Zeile als gekauft zeigt, von RSR oder von Hand.
  - *Schatz:* Solange in diesem Lauf keine Ausrüstung erworben ist und der Spieler den Weg trägt, empfiehlt der Schatz
    das beste Angebot ohne Ausrüstung, wenn es eines gibt; sonst wählt er wie ohne den Bonus.
  - *Im Kampf:* Auf Brett 1 verliert er so weder 500 noch 750 für Käufe, die die gelernten Lasten nicht verlangen;
    auf Brett 2 kauft er weiter den Schutz gegen Verhängnis, wenn der Laden ihn führt.
  - *Gegenthese:* Ein zweites Leben schützt gegen alles. Teilweise widerlegt: Der Lasttest deckt die Kämpfe, die
    gemessen sind; die unmittelbare Gefahr im Kampf bleibt gedeckt. Preis: ein Tod, den ein gekauftes zweites Leben
    aufgefangen hätte, wenn ein Kampf alle LP über der Trankschwelle in einem Zug nimmt; in seinen fünf Läufen vom
    11.11.2026 nahm kein Treffer mehr als 17 % seiner LP.
  - *Futter im Laden:* folgt der Futterregel (Bonus „Nicht gefüttert“, *Futter*, A691).
  - *Spur:* „crucible score: shop kept …", „a purchase in this run …", „treasure without gear …".
- *Nicht gerastet (1.000; „Schlaflose Nächte", 21), nicht gefüttert (750; „Heilfasten", 17; gebaut A691):* Rast und
  Futter dienen den Begleitern und dem Spieler. Nicht nötig sind sie, wenn der Spieler mit LP und gehaltener Heilung
  die schwerste Last bis einschließlich Endkampf trägt und der schwächste Endkampfheiler jetzt mehr als einen Einsatz
  hat – K11 hält ihn zurück, bevor er unter einen Einsatz fiele, er kommt also mit einem an. Für die Rast genügt
  auch ein voller Heiler: Eine Rast hebt ihn nicht über volle LP (A716). Für das Futter nicht: Futter hebt sein
  Maximum und senkt, was er nimmt, und kann ihm den Einsatz erst tragen. Dann:
  - *Lager:* Solange im Lauf nicht gerastet wurde, rät das Fenster, ohne Rast weiterzugehen, nennt den Punktpreis und
    wählt niemanden aus; die Rast bestätigt er selbst. Als gerastet gilt ein Lauf, sobald das Spiel den Anteil der
    Rast anbietet (die Abfrage vor der Rast); bricht er dort ab, gibt RSR den Bonus trotzdem auf – die sichere Seite. Die Frage beim
    Weiterziehen ohne Rast nennt keinen Anteil und zählt nicht (A1535).
  - *Futter:* Solange im Lauf kein Begleiter gefüttert wurde, empfiehlt der Laden kein Futter für den Endkampf.
    Gefüttert gilt, sobald RSR an einem Begleiter belegte Futterplätze liest.
  - *Im Kampf:* In Lauf 3 vom 11.11.2026 stand er vor der Rast bei 83 % (Anteil mit Ausrüstung); der Endkampf verlangte
    nach der Senke 12 % plus 40 % Trankschwelle, also 52 % (*Woran ein leichtes Brett feststeht*, Modell). Er trug ihn
    ohne Rast; die Rast von Raptor und Fliegenfalle kostete 1.000 Punkte ohne Gegenwert.
  - *Gegenthese:* Begleiter, die nicht Endkampfheiler sind, kämpfen mit weniger LP und fallen eher. Teilweise
    widerlegt: Fällt einer, kostet das nicht den Sieg, aber 250 Punkte (Keine Verluste 1.000, mit einer gefallenen
    Bestie 750; *Boni*, Grundlagen), und der Gefallene fehlt bis zum Horn der Rückkehr (*Horn
    der Rückkehr*). Die Endkampfheiler deckt die Bedingung (mehr als ein Einsatz).
- *Weg (gebaut A689):* Unter sicheren Wegen der mit mehr Punkten (*Grundpunkte* unter
  „Regeln des Spiels, die eine Strategie tragen“), dann der, der bei erhaltenem Bonus ohne Gegenstände sicher ist,
  dann mehr Felder mit Gegenständen, mehr LP – unter jedem Ziel (A806). Ein Lager auf dem Weg kostet nur, wenn
  gerastet wird.
- *Woher RSR weiß, was erhalten ist:* je Lauf (`CrucibleBoard.Run`) aus dem, was es sieht – Gegenstände im
  Crucible-Inventar weniger geworden (benutzt, von RSR oder von Hand; auch weggeworfen, dann gibt RSR den Bonus auf,
  die sichere Seite), Marken weniger, Ausrüstung im Lauf getragen, gerastet, gefüttert. `XBMScoreBonus` führt Namen
  und Bedingungen, die Punkte je Bonus und Brett führt `XBMContent.BonusPoints`: 33 Einträge, einer je Zeile von
  `XBMScoreBonus` (Werte geprüft an ffxiv-datamining 52a72b3 vom 10.11.2026). RSR liest sie für das laufende Brett,
  das `XBMContent` über die ContentFinderCondition nennt (1088 bis 1092; A695), im Kaderfenster für das Brett des
  Agenten (`ContentId`). Das Gebietsblatt nennt für die Bretter keine ContentFinderCondition (Gebiete 1339 bis 1343:
  0); es gilt die, die das Gebiet nennt (Konzept 03, „Inhalt eines Gebiets", A807). Ohne sie läse RSR auf dem Brett
  kein Brett: jeder Bonus 0, kein Teamrang, kein Verlust je Brett (Fall A807). Die Punkte je Feld führt kein Blatt;
  sie stehen fest im Code, mit der Quelle consolegameswiki (*Grundpunkte*, A689). Spur: „crucible score: …", wenn die
  Gegenstände für den Bonus liegen bleiben oder wieder gehen und wenn der Bonus fällt.
- *Sammelleidenschaft (1.000, außer Brett 1; `XBMScoreBonus` 16; gebaut A695):* Zehn Gegenstände am Ende – alle zehn
  Plätze des Inventars belegt. Hält der Spieler zehn auf einem Brett, das den Bonus vergibt, kostet jeder Gegenstand
  ohne Gefahr den Bonus wie bei Sparsamkeit, und es gilt dieselbe Regel: Er bleibt liegen, solange der Spieler den Weg
  bis einschließlich Endkampf trägt. Unmittelbare Gefahr geht vor. Außerhalb des Endkampfs geht trotzdem der kleinste
  Heilgegenstand, der nicht überheilt, sobald weniger Plätze frei sind, als die nächste Beute im Mittel bringt (K8,
  *Plätze über das Brett*, *Was gilt (Verbund)*, 3): Die Beute füllt den Platz erwartbar wieder. Anders als
  Sparsamkeit kehrt der Bonus zurück, sobald wieder zehn Plätze belegt sind.
- *Am Ende des Endkampfs (A695):* Die Rest-LP des Spielers zählen absolut, nicht als Anteil (consolegameswiki,
  FullBoosts, MMOGah); die Punkte je LP nennt keine Quelle, gemessen steigen sie linear mit den LP, je Brett mit eigener
  Steigung, unter einer Schwelle 0 (*Gerade der LP-Punkte*). Dazu Unversehrter Bändiger (7:
  Spieler bei 100 % LP) 250 und Unversehrte Bestien (8: alle Begleiter bei 100 % LP) 1.000 auf jedem Brett.
  - *Gerade der LP-Punkte (A1011):* Gemessen über alle Brettläufe in seinen Mitschnitten (K16,
    „Alle Brettläufe in seinen Mitschnitten“): Die Punkte steigen linear mit den absoluten LP des Spielers, mit eigener
    Steigung je Brett (Brett 1: 1,04 je LP, Brett 2: 0,60, Brett 3: 0,238; je zwei Abrechnungen eines Bretts mit
    verschiedenen LP, auf Brett 3 alle acht auf einer Geraden), unter einer Schwelle auf 0 gekappt (15.11.2026, Brett 1:
    252 LP, 0 Punkte). Die Gerade geht nicht durch null; für zusätzliche LP zählt die Steigung, nicht der Quotient einer
    Abrechnung. Auf Brett 3 bringt jeder Prozentpunkt maximaler LP aus Ausrüstung am Ende bei vollen LP rund 13 Punkte
    (0,238 × rund 5.570 LP ohne Ausrüstung am 05.12.): Genji-Rüstung (+30 %) rund 400, Meisterschild (+35 %) rund 465;
    am 05.12. trug Lauf 1 +9 %, die Läufe vom 03.12. +67 % und +48 %. Die Steigung nennt kein Blatt (`XBMContent` führt
    nur die Bonuspunkte). *Gelernt:* RSR liest aus jeder Abrechnung (`XBMResult`, Wert 11 die LP, Wert 12 ihre Punkte;
    *Fenster des Crucible in der Spur*) je Brett die LP und ihre Punkte; die Steigung gilt erst ab zwei verschiedenen
    LP. Ohne sie bewertet die Punktephase im letzten Laden (K10) nur Wettrüsten. Eine Abrechnung mit 0 Punkten zählt
    nicht: Sie liegt unter der Schwelle und nicht auf der Geraden.
    *Optionen (P7):* (0) Nullvariante: keine LP-Punkte im Laden, nur Wettrüsten. Ein Teil mit +35 % maximaler LP brächte
    auf Brett 3 rund 465 Punkte und zählte nichts. (A) Der Quotient einer Abrechnung (0,36 je LP am 14.11.2026, A800):
    verworfen, er enthält die Kappung unter der Schwelle (C270). (B) Feste Steigungen aus seinen Mitschnitten: Kein
    Blatt nennt sie, und für die Bretter 4 und 5 fehlen sie. (C) Gebaut: je Brett gelernt, ab zwei verschiedenen LP.
    *Abwägung im Kampf:* (C) stärkt: Jedes Teil mit maximalen LP zählt mit seinen Punkten, auf jedem Brett aus dessen
    Abrechnungen. Schwäche: Bis zur zweiten Abrechnung mit anderen LP gilt nur Wettrüsten. Chance: Die Bretter 4 und 5
    lernen ihre Steigung selbst. Bedrohung: Die Punkte sind dort keine Gerade (Falsifikation (2)). (0) wertet LP nicht,
    (A) rechnet mit dem Durchschnitt samt Kappung, (B) fehlt für zwei Bretter. Es überwiegt (C).
    *Falsifikation:* (1) *Kein Defekt:* widerlegt durch (0). (2) *Option falsch – die Punkte sind keine Gerade:* Auf
    Brett 3 liegen alle acht Abrechnungen auf einer; auf Brett 1 und 2 je zwei, durch die jede Gerade geht, dort und
    auf Brett 4 und 5 ist die Form unbelegt. (3) *Ausgeliefert, und nichts ändert sich?* Bis ein Brett zwei Abrechnungen mit verschiedenen LP über der Schwelle hat.
  - *Auffüllen (gebaut):* Steht kein Gegenstandsbonus mehr (Sparsamkeit verwirkt, Sammelleidenschaft nicht zu halten;
    unter jedem Ziel, A804), beginnt das Auffüllen mit dem Vorlauf (*Vorlauf des Auffüllens*): Im Vorlauf (ein GCD je
    gehaltenem Heilgegenstand und einer für das Eintreffen, `FinalFightEndsWithin`) nimmt die übrige Heilung den
    kleinsten Gegenstand, der den Spieler auf 100 % bringt; bringt ihn keiner dahin, den größten ohne Überheilung, und
    im nächsten GCD wieder so. Grund: Im letzten GCD kommt der Trank zu spät, und je Lauf fehlen 250 Punkte und die
    LP-Punkte. Preis: Ein Treffer nach dem Auffüllen senkt die LP wieder; solange ein Heilgegenstand bleibt, füllt der
    nächste GCD nach, und Überheilung kostet im Vorlauf nur einen Gegenstand, den nach dem Kampf ohnehin nichts mehr
    braucht. Steht noch ein Gegenstandsbonus auf dem Spiel, beginnt das Auffüllen
    nur, wo die Heilung ihn aufwiegt („Gegen einen erhaltenen Gegenstandsbonus“); sonst geht im letzten GCD keine übrige
    Heilung, auch wenn der Weg vorher als nicht getragen galt (A712): Eine Heilung dort kommt oft zu spät (*Vorlauf des
    Auffüllens*) und kostete dann den Bonus ohne Gegenwert.
  - *Vorlauf des Auffüllens (A908, seine Läufe vom 18.11.2026):* Drei Läufe auf Brett 1 endeten ohne
    „Unversehrter Bändiger", obwohl Heilgegenstände übrig waren. In zweien nahm RSR den Trank 0,4 s und 0,9 s vor dem
    vorhergesagten Ende; der Kampf endete 0,14 s nach der Entscheidung (19:47:36), die Heilung kam zu spät. Im dritten
    fiel der letzte Gegner, bevor die Vorhersage unter einen GCD kam. Ohne Gegenstandsbonus ist ein Heilgegenstand
    nach dem Kampf wertlos, und ein zu frühes Auffüllen kostet nur einen Gegenstand, wenn danach ein Treffer kommt –
    der nächste füllt wieder auf. Darum beginnt das Auffüllen so viele GCDs vor dem Ende, wie Heilgegenstände da sind,
    plus einen für das Eintreffen (`FinalFightEndsWithin`): mit einem Gegenstand zwei GCDs, mit drei vier. Steht ein
    Gegenstandsbonus, geht die Heilung nur, wo ihr Wert mal der Ankunftsquote ihn aufwiegt (*Gegen einen erhaltenen
    Gegenstandsbonus*, A1226); sonst nichts (*Auffüllen*, A712). Das Ende misst die korrigierte Restzeit der
    Gruppe (Konzept 03, *Die korrigierte Restzeit der Gruppe*, A1228). Sie kennt nur die angreifbaren Gegner: Steht einer der Gegner dieses
    Kampfs, den RSR gerade nicht angreift – unverwundbar oder von einer Tötungsregel zurückgehalten –, endet der Kampf nicht mit ihnen, und das
    Fenster bleibt zu (`FinalFightGoesOn`, A1847); ein Gegner, den das Blatt des Kampfs nicht nennt, hält es nicht auf. Mit der unkorrigierten öffnete das Fenster in
    fünf von elf Endkämpfen von Brett 3 erst unter 1 s vor dem Ende, weil ihre Rate über 30 s die langsameren
    Abschnitte des Bosses mitträgt; am 13.12.2026 ging der Trank zweimal bei vorhergesagten 3,6 s, und der Kampf endete
    0,02 und 0,09 s danach. Mit der korrigierten öffnete es im Modell in einem der elf zu spät und in drei mehr als einen
    GCD zu früh. *Gegenthese:* Ein Treffer nach dem frühen
    Auffüllen senkt die LP wieder. Dann füllt der nächste Gegenstand auf; ist keiner mehr da, fehlen die 250 wie ohne
    Vorlauf, die LP-Punkte bleiben höher. *Vorhersage:* nach seinem nächsten Lauf mit übrigem Heilgegenstand und ohne
    Bonus „Unversehrter Bändiger" in der Abrechnung. *Vorrang des Begleiters im Vorlauf (A910):* Der Vorlauf beginnt
    vor dem Fenster von „Unversehrte Bestien" (*Unversehrte Bestien*, ein GCD). Solange der Begleiter im Feld lebt,
    alle übrigen bei voller LP stehen und dessen Bonus die Gegenstandsboni übersteigt, hält das Auffüllen des Spielers
    den größten Heilgegenstand „to self or familiar" zurück; im letzten GCD ist er frei, und der Begleiter hat dort
    Vorrang. Ohne diesen Halt nähme der frühe Vorlauf den einzigen Trank, den der Begleiter erreicht, und 250 kosteten
    1.000.
  - *Gegen einen erhaltenen Gegenstandsbonus:* Ein Heilgegenstand am Ende bringt die LP-Punkte seiner Heilung – die
    Steigung des Bretts mal die LP, die er bis zum Ende wirklich heilt – und 250, wenn er dich auf 100 % bringt, gegen
    750 (Sparsamkeit) oder 1.000 (Sammelleidenschaft). Mit den gemessenen Steigungen übersteigt eine Heilung der halben
    LP den Bonus: auf Brett 2 bei 2.577 LP 0,60 × 1.289 = 773 Punkte, mit den 250 rund 1.020; auf Brett 3 bei rund 5.570
    LP ohne Ausrüstung 0,238 × 2.785 = 663, mit den 250 rund 913, mehr als Sparsamkeit, weniger als Sammelleidenschaft
    (meine Rechnung). Nicht die Rate 0,36 je LP aus seiner Abrechnung vom 14.11.2026 (Brett 2, 2.099 Rest-LP, 764
    Punkte, A800) zählt: Sie ist der Durchschnitt samt der Kappung unter der Schwelle; für zusätzliche LP zählt die
    Steigung (C270).
    *Regel (A1226):* Steht ein Gegenstandsbonus, öffnet das Endfenster der Heilung wie ohne ihn – ein GCD je gehaltenem
    Heilgegenstand und einer für das Eintreffen (*Vorlauf des Auffüllens*) –, auch wenn der Bonus sonst die Gegenstände
    hält (*Kein Gegenstand*). Dort geht die Heilung, wenn ihr Wert die Gegenstandsboni übersteigt, die ihr Gebrauch
    kostet. Wert: Ankunftsquote × (Steigung des Bretts × die LP, die die gehaltene Heilung bis 100 % heilt, + die Punkte
    von „Unversehrter Bändiger“, wenn sie dich auf 100 % bringt). Ist der Bonus mit dem ersten Gegenstand verwirkt, füllt
    der Vorlauf wie ohne Bonus weiter. Ohne gelernte Steigung oder ohne gemessene Quote bleibt sie liegen, wie bisher;
    im letzten GCD geht unter einem Bonus, den sie nicht aufwiegt, nichts (A712).
    *Ankunftsquote:* Jeder Heilgegenstand, der im Endfenster des Endkampfs geht, zählt; angekommen ist er, wenn sein
    Platz einen anderen Gegenstand zeigt, bevor der Kampf endet. Die Quote ist die Zahl der angekommenen über die Zahl
    der gegangenen plus eins, seit RSR geladen ist. Das Plus eins zählt eine ungesehene Verspätung: Nach einer einzigen
    Ankunft stünde die Quote sonst bei 1, und ein Bonus von 750 hinge an einer Beobachtung; so braucht ein Wert von rund
    1.000 gegen 750 vier Ankünfte ohne Verspätung (4 / 5 = 0,8). *Tragende Annahme:* Ein Gegenstand, dessen Platz sich
    vor dem Kampfende leert, heilt vor dem Ende. Beleg: in allen fünf Endkämpfen mit Heilung im Vorlauf in seinen
    Spuren (05., 06. und 13.12.2026, Brett 3) stimmte der Platz mit den LP der Abrechnung überein – in drei war der
    Platz leer und die Heilung gezählt (am 13.12.2026, 17:47, mit „Unversehrter Bändiger“), in zweien lag der Trank
    beim Kampfende noch im Fach und die Abrechnung nannte die LP vor ihm (3.718 bei 56 %, 4.873 bei 81 %).
    *Nullvariante gerechnet:* Bliebe die Heilung unter jedem Bonus liegen, gingen auf Brett 3 mit 6.640 LP und der
    Steigung 0,238 bei einer Heilung um 44 % auf 100 % rund 2.920 LP × 0,238 = 695 Punkte und 250 verloren, zusammen
    945 gegen 750.
    *Preis:* Die Quote gilt nur seit dem Laden; in jeder Sitzung bleibt die Heilung unter einem Bonus liegen, bis
    Läufe ohne Bonus sie gemessen haben. Kommt sie trotz Quote zu spät, kostet sie den Bonus ohne Gegenwert; ob ein zu
    spät genommener Gegenstand verbraucht ist und den Bonus kostet, ist unbelegt (die sichere Seite rechnet ihn als
    verbraucht). *Optionen:* (0) Nullvariante: Heilung unter jedem Bonus liegen lassen; Folge unter *Nullvariante gerechnet*. (A) Ohne
    Quote nach dem Wert allein: Bei 2 von 5 verspäteten Heilungen verlöre sie den Bonus in zwei von fünf Läufen ohne
    Gegenwert. (B) Gewählt: Wert mal gemessener Quote. (C) Die Quote über Sitzungen speichern: Sie wirkte ab dem ersten
    Lauf, braucht aber eine weitere gelernte Datei samt Anzeige; die Quote hängt am Fehler der Restzeit-Vorhersage, den
    die korrigierte Restzeit der Gruppe senkt (Konzept 03, *Die korrigierte Restzeit der Gruppe*, A1228), und eine
    gespeicherte Quote trüge den alten Fehler weiter. *Falsifikation:* Kein Defekt? Widerlegt an der Rechnung unter *Nullvariante gerechnet*. Option falsch?
    Die Gegenthese: Ein Treffer nach der Heilung senkt die LP am Ende wieder, der Wert ist zu hoch. Im Vorlauf füllt der
    nächste Gegenstand nach, solange einer bleibt; ohne ihn zählt die Heilung nur bis zum Treffer. Teilweise widerlegt;
    Preis: der Teil der LP, den ein Treffer nach dem letzten Gegenstand nimmt. Ausgeliefert, und nichts ändert sich?
    Wenn in einer Sitzung kein Lauf ohne Bonus eine Heilung im Endfenster zeigt, bleibt die Quote ungemessen; die Spur
    „crucible item: the healing in the final fight's end window …“ zeigt jede Messung, die Vorhersage
    `crucible-end-heal-arrival` prüft ihre Form.
  - *Fenster des Crucible in der Spur (gebaut):* RSR schreibt jedes Fenster des Crucible (Name beginnt mit „XBM") beim
    ersten Öffnen je Lauf mit seinen Werten in `DefenseTrace.log` („crucible window …"), also auch die Abrechnung am
    Ende samt LP-Punkten; aus ihr lernt RSR die Steigung je Brett (Werte 11 und 12, *Gerade der LP-Punkte*). Die Werte
    liest RSR über Dalamuds `SafeMemory`: jeden Wert des
    Fensters einzeln, einen Text darunter Seite für Seite bis zum Nullbyte. Ein unlesbarer Wert oder Text steht als
    „unreadable“ in der Zeile. Bei einem unlesbaren Wert oder einem Typ, den das Spiel nicht kennt (`AtkValueType`),
    endet die Zeile dort; so erzeugt eine falsche Anzahl keine endlose Zeile. Werte ohne Typ (`Undefined`) schreibt die
    Zeile nicht; jeder übrige trägt seine Nummer, und am Ende steht, wie viele ohne Typ waren (A989). Grund: Die
    Brettwahl (`XBMStageDetailList`) hält 40.059 Werte, davon drei mit Typ; ihre Zeilen machten 19,5 der 21,4 MB seiner
    Spur vom 28. und 29.11.2026 aus. Grund der Prüfung: Ungeprüft gelesen brachten ein Text und das Feld der Werte das
    Spiel zum Absturz, denn .NET kann eine `AccessViolationException` nicht abfangen (am 13.11.2026 an einem Text, A764;
    am 14.11.2026 beim Aufbau eines Crucible-Fensters, A787).
  - *Unversehrte Bestien (gebaut):* Fällt der letzte Gegner des Endkampfs vor dem nächsten GCD, stehen alle übrigen
    Begleiter des Kaders bei voller LP und fehlt dem Begleiter im Feld LP, geht der kleinste Heilgegenstand
    „to self or familiar", der ihn auf 100 % bringt, an ihn – vor dem Auffüllen des Spielers, 1.000 vor 250. Die LP
    der übrigen liest RSR wie für die Wahl zwischen den Kämpfen (K11, A585): was ein Begleiter zuletzt mit aus dem
    Kampf nahm, solange der Agent den Kampf nicht übernommen hat, sonst den Agenten; ein gefallener zählt mit 0. Er
    geht, wo die Punkte des Bonus (`XBMContent`) die Gegenstandsboni übersteigen, die der Gebrauch kostet:
    Sparsamkeit, solange sie steht, und Sammelleidenschaft, solange zehn gehalten werden. Er geht also, solange nur
    Sparsamkeit auf dem Spiel steht (1.000 gegen 750), nicht, wenn dazu Sammelleidenschaft steht (1.000 gegen 1.750;
    nicht auf Brett 1, das sie nicht vergibt). Crucible Ash heilt „self and nearby allies" und erreicht den Begleiter
    beim Gegner nicht (A577); es zählt hier nicht. *Wahrscheinlichkeit:* Ohne Rast trägt jeder Begleiter, der kämpfte,
    seine Verluste bis ans Ende (K11, gemessen 04.11.2026: 25 bis 60 % bei mehreren); der Fall tritt ein, wenn außer
    dem Begleiter im Feld keiner LP verlor oder alle wieder voll sind. Wo er nicht eintritt, kostet die Regel nichts.
    Steht Sparsamkeit, kostet sie dagegen 750, wenn die Heilung nach dem Ende ankommt; sie lohnt nur, wenn sie mit
    mehr als 75 % Wahrscheinlichkeit ankommt (1.000 × p > 750); in seinen Spuren kamen zwei von fünf Heilungen im
    Endfenster zu spät (*Vorlauf des Auffüllens*, „Gegen einen erhaltenen Gegenstandsbonus“).
    *Regel (A1227):* Steht ein Gegenstandsbonus, geht der Gegenstand an den Begleiter nur, wenn die Punkte von
    „Unversehrte Bestien“ mal der Ankunftsquote der Heilungen im Endfenster („Gegen einen erhaltenen
    Gegenstandsbonus“) die Gegenstandsboni übersteigen; ungemessen bleibt er liegen. Ohne Bonus geht er wie bisher.
    Dieselbe Bedingung gilt für das Zurückhalten des größten Heilgegenstands für den Begleiter im Vorlauf (*Vorrang des
    Begleiters im Vorlauf*): Wo der Begleiter ihn nicht bekäme, hält ihn das Auffüllen nicht zurück. Der Gegenstand
    geht weiter erst im letzten GCD, weil der Begleiter im Feld bis dahin Treffer nimmt und nur volle LP am Ende zählen;
    eine Quote aus dem ganzen Endfenster überschätzt diesen späteren Zeitpunkt eher, als dass sie ihn unterschätzt.
    *Nullvariante:* bei stehender Sparsamkeit ohne Quote (1.000 gegen 750); die Rechnung steht unter *Falsifikation*. *Preis:* Bis die Quote in einer Sitzung
    gemessen ist, fehlt „Unversehrte Bestien“ in jedem Lauf mit stehender Sparsamkeit; mit seinen Spuren (3 von 5 angekommen,
    gezählt 3 / 6 = 0,5) brächte er 500 gegen 750 und bliebe liegen. *Falsifikation:* Kein Defekt? Widerlegt: Bei der
    gemessenen Rate von 3 / 5 brachte der Gegenstand im Mittel 600 Punkte und kostete 750, also 150 weniger je Lauf, in
    dem er ging. Option falsch? Die
    Gegenthese: Die Quote mischt Heilungen des Vorlaufs mit dieser späteren; Preis oben. Die korrigierte Restzeit der
    Gruppe (Konzept 03, A1228) lässt beide früher gehen und hebt die Quote. Ausgeliefert, und nichts ändert sich? Ohne Lauf ohne Bonus
    in der Sitzung bleibt die Quote ungemessen und der Gegenstand liegen; die Spurzeile des Gegenstands („the score's
    bonus for all familiars at full HP“) nennt unter einem Bonus den Wert, wenn er geht (Vorhersage
    `crucible-selfless-worth`).
  - *Gegenthesen:* (1) Ein Treffer nach dem Auffüllen senkt die LP wieder. Innerhalb des Vorlaufs ist das möglich;
    dann fehlen die 250, die LP-Punkte bleiben höher als ohne die Heilung. (2) Die Restzeit-Vorhersage irrt: Der
    Gegenstand geht zu früh (wie (1)) oder gar nicht – ohne Bonus auf dem Spiel ist er nach dem Ende wertlos, ein
    Verlust entsteht nicht, nur kein Gewinn; mit stehender Sparsamkeit kostet eine verspätete Heilung an den Begleiter
    750 (*Unversehrte Bestien*). (3) Ausgeliefert, und nichts ändert sich: Kein Heilgegenstand ist am Ende übrig, weil
    die übrige Heilung ihn vorher ohne Überheilung nahm. Die LP-Punkte sind dieselben (*Auffüllen*: Anfangs-LP plus
    jede Heilung minus jeder Schaden); nur die 250 fehlen, wenn kein Gegenstand bis 100 % übrig bleibt.
- *Merchant's Eye und Thief's Eye (A908, A1230):* Auge des Händlers und Auge des Diebs verdoppeln die Bestientaler und
  verdreifachen die Beuterate des nächsten gewonnenen Kampfs (XBMItem 101 und 100; ihre Status heißen Talerregen, 4856,
  und Fette Beute, 4855; xivapi v2, 22.12.2026). Sie lassen sich nur in der Arena einsetzen („Can only be used on
  Crucible battlegrounds“).
  - *Regel:* Ein Auge geht im laufenden Kampf, sobald RSR ihn erkannt hat und kein Schutz und keine Heilung den Platz
    braucht: Merchant's Eye in jedem Kampf, im Endkampf nur, wo das Brett den Bonus Talerregen vergibt (mindestens 2.000
    Marken am Ende, 500 Punkte; nicht Brett 1); Thief's Eye in jedem Kampf außer dem Endkampf, weil dessen Beute mit dem
    Lauf endet. Je Kampf eines von jedem. Nicht, solange ein Gegenstandsbonus gehalten wird (Sparsamkeit,
    Sammelleidenschaft; `KeepsNoItemBonus`), und wie Schaden und Stärkung nur, wo ein Gegenstandsbonus nicht auf dem
    Spiel steht oder der Weg als nicht getragen gilt (`NonSafetyItemsGo`, A910): Die Augen schützen nichts. Ob der
    Endkampf Marken gibt, ist unbelegt; Regel 2 rechnet ihn deshalb nicht zum Ertrag, und Merchant's Eye geht in ihm
    trotzdem, weil es nach dem Lauf wertlos ist und ohne Gegenstandsbonus nichts kostet.
  - *Grund:* Der Rückweg aus der Arena auf das Brett löscht beide Status. In allen 15 Einsätzen seiner Mitschnitte vom
    02. bis 14.12.2026 fiel der Status 3,2 bis 3,4 s nach seinem Beginn, 1,5 bis 2,0 s nach dem Wechsel auf das Brett,
    und stand im nächsten Kampf in keiner Statusliste mehr – gleich, ob ein Kampf, ein Lager oder ein Laden folgte.
    RSR hatte sie jeweils nach dem Sieg eingesetzt, noch in der Arena, für den nächsten Kampf. Das Auge des Händlers vom
    13.12.2026 brachte nichts: 1.194 Marken aus den drei Kämpfen danach gegen 1.177 aus den drei davor.
  - *Marken je Kampf:* Ein Kampf mit Merchant's Eye zählt für den gemessenen Ertrag doppelt (Regel 2), sonst hielte der
    Laden Marken für einen Ertrag, den ein Kampf ohne Auge nicht bringt.
  - *Optionen:* (0) Nullvariante: Jedes Auge verfällt. (1) Einsatz auf dem Brett vor dem Kampf: Das Spiel lässt ihn dort
    nicht zu. (2) Einsatz in der Arena vor dem ersten Angriff: gleiche Wirkung, aber RSR müsste die Arena vor dem Kampf
    von der nach dem Sieg trennen; genau diese Verwechslung war der Fehler. (3) Gewählt: im Kampf. (4) Einsatz erst am
    Ende des Kampfs, wenn der Sieg feststeht: spart das Auge bei einer Niederlage, mit der der Lauf ohnehin endet, und
    verfehlt den Sieg, wenn die Restzeit zu lang geschätzt ist.
  - *Falsifikation:* (1) *Kein Defekt, die Wirkung gilt ohne Status weiter:* widerlegt an den Marken vom 13.12.2026.
    (2) *Option falsch, ein im Kampf eingesetztes Auge gilt erst für den nächsten Kampf:* Die Statustexte nennen den
    nächsten siegreichen Kampf („The next victorious battle“), also den nächsten Sieg, nicht den nächsten Beginn; gälte
    es anders, könnte das Auge nie wirken, weil der Status den Rückweg nicht übersteht. Gemessen ist es nicht: tragende
    Annahme. (3) *Ausgeliefert, und nichts ändert sich:* wenn ein Gegenstandsbonus gehalten wird; dann bleiben die Augen
    mit Absicht liegen.
  - *Messung:* Die Spur nennt den Einsatz „for this fight“ und die Marken seit dem letzten Laden samt der Zahl der Kämpfe
    mit Merchant's Eye. Welche Gegenstände RSR als Augen erkannt hat, nennt sie einmal je Sitzung („crucible items
    read: …“).
  - *Gegenthese – Ein späterer Kampf bringt mehr:* Wie viele Marken oder wie viel Beute ein Kampf gibt, liest RSR nicht
    vorab. Früher genutzt, wirkt das Auge, bevor ein Laden oder Schatz kommt; liegen bleiben kostet sicher.
- *Nicht hier:* Die Teamgröße (bis 4.250) gehört zum Kader (K7, „Teamgröße nach Punkten"); für die Gattung (750)
  wählt kein Ziel einen Kader (K7, „Kein Team aus einer Gattung").
- *Gegenthese 1 – Die schwerste gelernte Last unterschätzt den nächsten Lauf:* Ein Kampf kann schwerer werden als je
  gesehen (anderer Begleiter, Pech bei Zuständen). RSR liest die Lasten der Läufe mit einem gleich starken oder
  schwächeren Kader, mindestens zwei Läufe, nicht den Höchstwert über alle (A729); die gelesene Last liegt
  dadurch näher am Lauf („Gelernte Werte und der Rang der Begleiter"). Teilweise widerlegt: Die unmittelbare Gefahr im Kampf bleibt
  abgedeckt – Heilung unter der Trankschwelle, Schutz vor angekündigten Treffern –, nur die Versicherung im Voraus
  entfällt. Preis: Ein Tod, den Sand der Zeit aufgefangen hätte, wenn ein Kampf alle LP über der Trankschwelle in
  einem Zug nimmt; in seinen fünf Läufen vom 11.11.2026 (Brett 1 und 2) nahm kein Treffer mehr als 17 % seiner LP
  (Magischer Schlag des Pisco-Dämonen-Ebenbilds, `DefenseTrace.log`).
- *Gegenthese 2 – Er will die Punkte nicht:* Er nannte die Ausbeute selbst als Ziel; Sicherheit bleibt durch den Test
  gewahrt.
- *Gegenthese 3 (ausgeliefert, und nichts ändert sich):* Ist der Test unbekannt – der Endkampf auf dem Brett nie
  gemessen, ein Elitekampf auf dem Weg ungemessen oder noch kein Kampf gemessen, so im ersten Lauf auf einem Brett –, geht jeder Gegenstand wie ohne den
  Bonus.

### Gelernte Werte und der Rang der Begleiter

(A729, A728). *Was gilt:* Jeder im Crucible gelernte Wert – deine rohe Last je Kampf (`CrucibleFightLoads`),
Nettoverlust und Senke (`CrucibleFightNet`), der Verlust der Begleiter je Lauf, je Einsatz und je Kampf
(`CrucibleFamiliarLoss`), der Schaden je Potenz der Begleiter (`CrucibleFamiliarHits`) – wird zusätzlich je
**Rangstufe** gelernt (Dateien `…ByRank.json`) und aus der Stufe gelesen, die zum Kader des Laufs passt.
- *Rangstufe des Laufs:* das abgerundete Mittel der Kampfränge der Begleiter, die die Hornwahl einsetzt – über dem
  Synchronrang oder ab dem empfohlenen Rang (K6); ohne solche aller. Je Begleiter der echte Rang (`GetSyncedRank`,
  A803), höchstens der Synchronrang des Bretts (`XBMContent.SyncRank`) und genau dieser, wenn der Begleiter über ihm
  steht (`IsPetOverSyncedRank`). Lernen und Lesen zählen dieselben (A807): Zählte das
  Lernen alle, lernte ein Lauf mit zwei Kämpfern auf Rang 15 und fünf Nachzüglern auf Rang 3 die Stufe 6, und ein Kader
  mit Kämpfern auf Rang 7 las die Verluste, die Rang-15-Begleiter getragen hatten. Gelesen, wenn das Teamfenster das Brett zeigt (`AgentXBMPetParty.ContentId`):
  beim Betreten und mit jedem Hornfenster vor einem Kampf; die Spur nennt sie („crucible team rank …"). Vor dem Brett
  (Teamgröße, K7) gilt die Stufe der gewählten Begleiter. Für den Schaden je Potenz zählt der Rang des Begleiters
  selbst: Seine Werte stehen je Rang im Blatt.
- *Lesen:* RSR nimmt die gemessenen Stufen auf oder unter der des Kaders, die nächste zuerst, und hält den größten
  Wert über sie, bis sie zusammen mindestens zwei Läufe zählen (die wenigsten, die eine Streuung zeigen; dieselbe
  Schwelle wie für das Senken einer Schicht, Konzept 13, Regel 5). Zählen sie weniger, gilt der Höchstwert über alle
  Läufe. Der Schaden je Potenz liest die Summen der nächsten gemessenen Stufe auf oder unter dem Rang des Begleiters,
  sonst die über alle Ränge. Ist die Stufe nicht lesbar, gilt der Höchstwert über alle Läufe.
- *Über Spielversionen* (A1050): Die Werte je Stufe (außer dem Schaden je Potenz, einer Summe) folgen der Revision der
  gelernten Tabellen (Konzept 13, „Die Regeln“, Regeln 4, 5 und 5b, und Absatz
  „Für die Einträge aus der alten Datei gilt nur der gleichbleibende Abfall“): Nach einem Patch gilt der alte Wert,
  bis die Läufe der neuen Version auf derselben Stufe ihn bestätigen oder widerlegen; ein schwererer Lauf hebt sofort
  (eine Messung, Regel 4). Der Höchstwert über alle Läufe bleibt nur steigend.
  - *Warum nur je Rangstufe:* Eine Messung widerlegt einen Wert nur unter gleichen Bedingungen. Die Last hängt am
    Kader, und den wählt RSR selbst (Teamgröße, Hornwahl): Läufe mit starken Begleitern messen weniger. Der Höchstwert
    über alle Läufe ist der Rückfall für einen Kader ohne gemessene Stufe – er hält den schwächsten Kader, mit dem das
    Brett je lief. Senkten ihn die Läufe eines starken Kaders, läse ein schwacher (Nachzügler zum Leveln, K7) die Last
    des starken, und Rast oder Begleiter fehlten. Je Rangstufe ist der Kader gleich stark; dort trennt eine neue
    Spielversion die Messungen, nicht der Kader.
  - *Was eine Messung ist:* je Kampf, den du auf dem Brett lebend beendest, eine saubere – Last, Nettoverlust und Senke.
    Ein Kampf, in dem du fällst oder den du verlässt, misst nur eine Untergrenze: höchstens die LP, mit denen du
    hineingingst, dazu deine Heilung. Er hebt einen bekannten Wert, zählt keinen Lauf und widerlegt nichts. Einen
    ungemessenen Kampf setzt er nur ab einer vollen Leiste; darunter bleibt er ungemessen und zählt weiter wie unter
    *Ungelernte Elite und Endkampf (A1214)*, denn wer mit 40 % LP in einem Endkampf fällt, weiß nur, dass er mehr als 40 %
    kostet. Als Messung gelesen hieße das, 45 % LP reichten beim nächsten Mal (A1535). Die Werte je Lauf – Verlust der
    Begleiter im Lauf, die Einsätze der Größe nach, der schwerste Einsatz je Kampf – stehen erst fest, wenn der letzte
    Begleiter das Brett verließ, und das kann nach dem Endkampf sein. Sie gehen beim Einsatz als unsaubere ein (heben
    sofort, zählen für keine Widerlegung) und als saubere, sobald der nächste Lauf seinen ersten Verlust meldet. Der
    schwerste Einsatz je Kampf ist dabei *eine* Messung je Lauf und Kampf, nicht jeder Einsatz: Ein kurzer Einsatz –
    ein Begleiter, der nur einen Teil des Kampfs draußen war – kostet wenig, und drei kurze widerlegten sonst den
    schweren Einsatz, den K11 einplanen muss. Jede Messung geht in die Revision, auch die niedrigere, denn nur sie
    kann widerlegen (A1050).
  - *Die Zahl der Läufe* je Stufe steht im selben Wörterbuch wie der Wert; die Revision liest nur die Schlüssel der
    Werte, die Zählung geht unverändert durch und zählt über Spielversionen weiter: Ob genug Läufe auf einer Stufe
    stehen, sagt, ob ihr Wert eine Streuung zeigt, nicht ob er aus dieser Version stammt.
  - *Optionen:* (0) Nullvariante, nur steigend: Nach einem Patch, der das Brett leichter macht, rastet und kauft RSR
    weiter für die alte Last, und die Teamgröße bleibt groß – Punkte (Sparsamkeit, In Unterzahl; *Im Kampf*) und Zeit,
    kein Schutz weniger. (1) Revision für alle sechs Speicher, die Zahl der Läufe in eigene Dateien: senkt auch den
    Rückfall über alle Läufe – die Gefahr aus *Warum nur je Rangstufe*. (2) Gewählt: Revision je Rangstufe, der
    Rückfall nur steigend. (3) Alle Werte bei neuer Version verwerfen: Jeder Lauf nach einem Patch begänne ohne
    Messung, auf der sicheren Seite mit voller Größe und jeder Rast – das schließt *Ausgeschlossen* (1) aus.
  - *SWOT von (2):* Stärke: Ein Patch, der ein Brett entschärft, gibt nach Läufen je Stufe Punkte zurück; ein Patch,
    der es verschärft, hebt sofort (eine Messung, Regel 4). Schwäche: Der Rückfall über alle Läufe bleibt hoch; er
    gilt nur, wo die Stufen auf und unter der des Kaders zusammen weniger als zwei Läufe zählen. Chance: Die Stufen
    tragen die Werte ohnehin, sobald gemessen. Bedrohung: Die Werte aus der Datei vor den Revisionen haben keine
    Spielversion und gelten als Schichten aus der alten Datei (Konzept 13, Absatz
    „Für die Einträge aus der alten Datei gilt nur der gleichbleibende Abfall“) – drei gleichbleibend niedrigere Läufe
    derselben Stufe (Spanne höchstens ein Schadenswurf: Konzept 13,
    „Stufe 6: Senken der nur schützend gelesenen Speicher“, *Toleranz der Crucible-Last*) senken einen davon schon in
    dieser Version. Das ist die Absicht der Rangstufen (ein schwerer Lauf eines schwächeren Kaders derselben Stufe,
    *Gegenthese 2*) und der Preis: Ein seltener schwerer Lauf, der in drei ruhigen nicht vorkommt, fehlt dann der
    Planung bis zum nächsten seiner Art, der sofort hebt. So gleichmäßig war in seinem Stand vom 22.12.2026 keiner von 184
    Werten mit mindestens drei Läufen.
  - *Falsifikation:* *Option falsch:* Ein stärkerer Kader auf derselben Stufe (Mittel abgerundet) misst weniger, ohne
    dass ein Patch kam; er senkt nach Regel 5 nur, wenn die laufende Version mindestens so viele Läufe mit ähnlicher
    Streuung zählt wie die alte, und nach dem gleichbleibenden Abfall nur nach drei Läufen in der Toleranz – wie in
    Konzept 13, „Stufe 3: Senken nach Regel 5, 5b und gleichbleibendem Abfall“, mit deren Preis. *Ausgeliefert, und
    nichts ändert sich:* Unbekannte Stufe, oder weniger als zwei Läufe auf und unter ihr: Es gilt der Rückfall über
    alle Läufe, unverändert nur steigend. Der letzte Lauf einer Sitzung schließt seine Werte je Lauf nicht sauber
    (kein nächster Lauf); er hebt, zählt aber für keine Widerlegung.
  - *Prüfmittel:* `check_learned_writes.py` (in der CI) hält: jede Revision mit dem Schlüsselfilter, der die
    Laufzähler durchreicht, und über sie geladen; jede Messung in die Revision, auch die niedrigere; Last,
    Nettoverlust und Senke sauber am Kampfende, ein Einsatz unsauber, die Werte je Lauf sauber erst beim nächsten
    Lauf. Das Testprogramm der Revisionen (`revision_harness/run.sh`) prüft das Durchreichen (Fall „passthrough“, mit
    eingesetzten Defekten im Selbsttest).
- *Warum:* Stärke kommt im Crucible aus dem Rang. `XBMPetParamGrow` führt die Werte je Begleiter und Rang (Zeile 2:
  Stärke 50 auf Rang 1, 130 auf Rang 5; xivapi/ffxiv-datamining 52a72b3), und das Spiel gleicht nur nach unten an:
  Wer über dem Synchronrang steht, kämpft mit dessen Werten, wer darunter steht, mit seinen eigenen. Stärkere Begleiter
  beenden einen Kampf früher und verlieren weniger LP. Wie stark der Rang den Schaden hebt, rechnet kein Blatt vor
  (Schluss, unbelegt), aber die Richtung steht fest: Die Werte steigen mit jedem Rang. Ein Höchstwert über alle Läufe
  bleibt deshalb bei dem schwächsten Kader stehen, mit dem ein Brett je lief.
- *Im Kampf:* Sobald zwei Läufe mit dem stärkeren Kader gemessen sind, rechnen Rast (K10), Laden, Weg, „leichtes Brett"
  (K15) und Teamgröße (K7) mit den Lasten dieses Kaders. Eine Rast, ein Kauf oder ein Begleiter, den nur die Läufe mit
  den schwachen Begleitern verlangten, entfällt. Damit bleiben Sparsamkeit (750) und In Unterzahl (1.250 bis 4.250)
  öfter erreichbar. Die Hornwahl (K16) misst jeden Begleiter an seinem jetzigen Rang statt an seinen schwächeren
  Treffern von früher.
- *Gegenthese 1 – Kein Defekt, der Rang ändert die Last kaum:* widerlegt durch das Blatt. Die Werte steigen je Rang
  deutlich (oben). Ob ein Lauf leichter war, entscheidet ohnehin die Messung: Ist die stärkere Stufe nicht leichter,
  liest RSR dieselben Werte wie ohne Rangstufe.
- *Gegenthese 2 – Option falsch, das Mittel des Kaders misst nicht, wer kämpft:* Auf die Hörner kommen drei aus dem
  Kader, und K6 wählt sie je Kampf. Zwei Kader mit gleichem Mittel können verschieden kämpfen, etwa einer mit zwei
  schwachen Begleitern zum Leveln (A579). Teilweise widerlegt: Gelernt und gelesen wird mit demselben Maß, und jede
  Stufe hält den Höchstwert ihrer Läufe. Erst zwei Läufe senken einen Wert, und jeder Lauf hebt den Wert seiner Stufe,
  wenn er schwerer war. Die bessere Messung, nach den Begleitern auf den Hörnern, scheitert am Lesen: Vor dem Kampf,
  für den Weg und die Rast, steht nicht fest, wer auf die Hörner kommt. *Preis:* Ein Lauf, der schwerer wird als seine
  Stufe, kostet höchstens die Rast oder den Kauf, die der alte Höchstwert verlangt hätte. Die Heilung im Kampf und die
  Trankschwelle lesen keinen dieser Werte und bleiben unberührt. Was ein Kampf über seinen Wert hinaus kostet, zeigt
  `LoadLeft` als unbekannt, und RSR rechnet für den Rest auf der sicheren Seite.
- *Gegenthese 3 – Ausgeliefert, und nichts ändert sich:* (a) Ist der Rang im Teamfenster nicht lesbar, ist die Stufe
  unbekannt, und es gilt der Höchstwert über alle Läufe. Die Spur zeigt das an der Zeile „crucible team rank".
  (b) Stehen alle Begleiter schon über dem Synchronrang, lernen die neuen Läufe auf der obersten Stufe. Die alten Läufe
  mit schwächeren Begleitern stehen nur im Höchstwert über alle Läufe, und nach zwei neuen Läufen gilt die oberste
  Stufe. (c) Ein Kader, der schwächer ist als jeder gemessene, findet keine Stufe unter sich. Dann gilt der Höchstwert
  über alle Läufe, also dasselbe wie ohne Rangstufe.
- *Ausgeschlossen:* (1) Den Höchstwert verfallen lassen oder nach jedem Rangaufstieg löschen. Das verwirft auch die
  schweren Läufe, die noch gelten, und jeder Aufstieg begänne mit einem Brett ohne Messung. (2) Die Last nach dem
  Verhältnis der Werte im Blatt umrechnen. Das braucht eine Schadensformel der Begleiter, und die nennt keine Quelle.

### K16 – Hornwahl lernt aus dem Kampf

(seine Meldung vom 11.11.2026:
„beastmaster begleiter werden nicht optimal für die einzelnen kämpfe auf den brettern ausgewählt"; A692). *Im Kampf:*
Derselbe Kampf auf Brett 1 lief in drei Läufen mit drei Hornsätzen 64 bis 81 s; gegen die schlaganfälligen Knochen
(Kampf 1) setzte Lauf 1 Spriggan (Entfesseln: Schlag), die Läufe 2 und 3 keinen Begleiter mit Schlag, obwohl Spriggan
und Karpfenkröte frei waren. Die Wertung je Begleiter (`Option`) ist eine Schätzung aus Blättern – Potenz, Reichweite,
Schwäche, Natur des Horns (das Entfesseln zählt nur auf einem Horn mit „Tempered") –; ob sie den Kampf trifft, zeigte ohne
Messung kein Ausgang, und gleiche Werte entschiede der Zufall der Reihenfolge.
- *Messen (A711, C185):* Je Kampf (Zeile von `XBMBattleDetail`) und Begleiter der
  Schaden je Potenz seiner Treffer mit Dressur und Entfesseln: Summe des Schadens über Summe der Potenzen der Blätter,
  über alle Sitzungen aufaddiert (`CrucibleFamiliarHits.json`). Je Treffer gemessen, hängt der Wert nicht daran, wie
  lange der Begleiter draußen war und welche Rolle er im Kampf hatte. *Ausgeschlossen (A692, C185):* den Schaden durch
  die Zeit zwischen erstem und letztem Treffer teilen und den besten Wert halten. Ein Begleiter, der nur für Entfesseln
  und Scheidenden Schlag kommt, läge weit über dem, der bleibt, und zwei Treffer kurz nacheinander ergäben beliebig
  hohe Werte – das Maß belohnte die Rolle, die B3 dem Begleiter mit der schwächeren Dressur gibt.
- *Nachsteuern:* Die Schätzung rechnet je Begleiter Potenz mal einem Zuschlag für die Schwäche über alle Quellen (K1).
  Gemessen sind nur Dressur und Entfesseln. Für jeden im Kampf gemessenen Begleiter bildet RSR deshalb das Verhältnis
  gemessen zu geschätzt mit dem Zuschlag dieser beiden Quellen allein (Schaden je Potenz über 1 + Bonus × Anteil von
  Dressur und Entfesseln, der die Schwäche trifft) und setzt es über das Mittel der Verhältnisse aller dort gemessenen.
  Dieser Faktor wirkt nur auf den Teil der Schadenswertung, den Dressur und Entfesseln tragen – ihr Anteil am Schaden
  des Begleiters (K1), je mit dem Zuschlag ihrer Schwächentreffer, über dem ganzen –; Auto-Angriff und Scheidender
  Schlag behalten die Schätzung aus K1. Trifft die Schätzung, ist der Faktor 1; trifft ein Begleiter eine Schwäche, die
  sie ihm nicht anrechnet, oder steht er unter dem Rang des Bretts, weicht er ab. Je Begleiter zählen die Treffer
  seines jetzigen Rangs, sonst die des nächsten darunter („Gelernte Werte und der Rang der Begleiter"). Ungemessene
  behalten die Schätzung, ebenso ein Kampf mit nur einem gemessenen Begleiter. Sicherheit (übersteht einen Einsatz,
  heilt, schützt, unterbricht) bleibt unberührt und geht vor.
- *Gegenthese 1 – Streuung:* Kritische Treffer streuen. Die Summe über alle Treffer und Läufe mittelt sie; nach wenigen
  Treffern schwankt der Faktor noch. Preis: In den ersten Läufen kann ein Begleiter mit Glück vorn liegen; jeder
  weitere Treffer zieht den Wert zum Mittel.
- *Gegenthese 2 – Der Auto-Angriff fehlt:* Er hat keine Potenz im Blatt und wird nicht je Potenz gemessen; im Zuschlag
  der Schätzung zählt er mit (*K1 über alle Schadensquellen*). Teilte das Verhältnis den Messwert ohne Auto-Angriff
  durch den Zuschlag mit ihm, bekäme ein Begleiter, dessen Schwächentreffer aus dem Auto-Angriff kommt (Fliegenfalle
  gegen die Milben, Cu Sith gegen die Seelenlose), einen Faktor unter 1, auch wo die Schätzung stimmt, und die
  Hornwahl setzte ihn seltener. Ein Beispiel mit dem Rückfall der Anteile (*K1*): trifft nur der Auto-Angriff die
  Schwäche, wäre der Zuschlag über alle Quellen 1 + Bonus × Anteil des Auto-Angriffs, der Messwert aber ohne ihn; sein
  Verhältnis läge um diesen Zuschlag unter dem der anderen. Umgekehrt läge ein Begleiter, dessen Dressur die Schwäche
  trifft, über dem der anderen: Der Zuschlag über alle Quellen verdünnt ihren Schwächentreffer mit den Anteilen von
  Auto-Angriff und Scheidendem Schlag, der Messwert trägt ihn ganz. Widerlegt durch die Konstruktion unter *Nachsteuern*:
  Zähler und Nenner zählen dieselben Quellen, und der gemessene Faktor trifft nur deren Teil der Wertung.
  *Verbleibender Preis:* Der Nenner wiegt Dressur und Entfesseln nach ihren Anteilen über alle Begleiter (K1), auch
  in einem Kampf, in dem ein Begleiter nur Dressur zeigte (ein Horn ohne Entfesseln). Haben beide dasselbe Element,
  ist das ohne Folge; sonst verschiebt es den Nenner höchstens um den Bonus mal dem Anteil des Entfesselns.
- *Gegenthese 3 (ausgeliefert, und nichts ändert sich):* Ein Begleiter, den RSR nie setzt, wird nie gemessen. Er
  behält die Schätzung, und wo sie gleichauf liegt, entscheidet die Reihenfolge.
- *Optionen:* (0) Nullvariante: die Schätzung allein, ohne Messung – das Fehlerbild seiner Meldung: Die Läufe 2 und 3
  setzten gegen die Knochen keinen Begleiter mit Schlag. (A) Schaden je Zeit, bester Wert: ausgeschlossen unter
  *Messen*. (B) Gebaut: Schaden je Potenz je Treffer, als Verhältnis zur Schätzung (*Nachsteuern*). (C) Die Messung
  statt der Schätzung: Gemessene und ungemessene Begleiter stünden auf zwei Skalen; das Verhältnis über dem Mittel
  hält beide auf der Skala der Schätzung.
  *Abwägung im Kampf:* (B) stärkt: Ein Begleiter, der eine Schwäche trifft, die die Schätzung nicht kennt, steigt mit
  jedem Treffer. Schwäche: Der Auto-Angriff fehlt in der Messung; er behält die
  Schätzung (*Gegenthese 2*). Chance: Ein Begleiter unter dem Rang
  des Bretts zeigt sich im Verhältnis. Bedrohung: Streuung nach wenigen Treffern (*Gegenthese 1*). (0) lässt bei
  gleichen Werten die Reihenfolge entscheiden, (A) belohnt die Rolle statt des Schadens, (C) mischt zwei Skalen. Es
  überwiegt (B).
  *Falsifikation:* (1) *Kein Defekt:* widerlegt durch die drei Läufe auf Brett 1
  (*Im Kampf*). (2) *Option falsch:* *Gegenthese 1* (Preis in den ersten Läufen) und *Gegenthese 2* (widerlegt durch
  die Konstruktion, Preis dort). (3) *Gegenthese 3*.
- *Anzeige und Spur:* Reiter „Crucible familiars" unter den gelernten Werten (Kampf, Begleiter, Schaden je Potenz,
  gemessene Potenz); je Kampfende eine Zeile „crucible fight …: familiar damage per potency".
- *Alle Brettläufe in seinen Mitschnitten (11.11. bis 05.12.2026, A1011):*
  - Umfang: 19 ACT-Mitschnitte, 46 Läufe (Brett 1: 15, Brett 2: 21, Brett 3: 10), 223 Kämpfe; Abrechnungen in den
    Spuren: 39 (darunter zwei verlorene Läufe: 21.11. 13:43 auf Brett 3, 28.11. 02:01 auf Brett 2).
  - *Boni:* Werte unter *Boni* (Grundlagen); die zehn Ausrüstungsplätze (`XBMContentsMainHUD`) sind genau die zehn
    Teile von Wettrüsten.
  - *Kämpfe:* Am schnellsten waren auf Brett 3 die Läufe vom 05.12. (Kavaliers-Ebenbild 75 s, Lakhamu-Ebenbild 76 s,
    Sirenen-Ebenbild 76 s, Guttler der Ausweider 123 s; Mediane 121, 113, 140 und 173 s). Synergien der schnellsten
    Kämpfe:
    - Zwei Begleiter mit hohem Anteil am Schaden: Riesenwurm 22 % und Behemoth 21 % gegen das Kavaliers-Ebenbild
      (75 s); Kolibri 26 % gegen das Pisco-Dämonen-Ebenbild (61 s); Kapgeier 26 % gegen das Manticore-Ebenbild (61 s).
    - Adds beim Erscheinen auf einen Schlag: Gegen das Sirenen-Ebenbild tötete Sternensturm alle vier Ebenbilder 3 s
      nach ihrem Erscheinen (05.12., Lauf 1); im zweiten Lauf wartete der Reißzahn des Feuers auf das kriechende
      Ebenbild außerhalb seiner 12 y und blieb für den Endkampf, die drei schlurfenden Ebenbilder lebten 21 s und
      töteten den Drakon.
    - Am langsamsten waren die Läufe vom 11.11. (vor der Wahl nach Gattung und Kampf) und die Kämpfe, in denen der
      Begleiterschaden unter 10 % lag.
  - *Begleiter gefallen:* 8 in 223 Kämpfen, alle auf Brett 2 und 3; fünf davon in Kämpfen mit Adds
    (Montisaurus-Ebenbild mit Eiern, Hahn- und Hennen-Ebenbild: drei; Sirenen-Ebenbild mit den schlurfenden
    Ebenbildern: zwei).

### K17 – Beute nach dem Kampf

(A892; seine Meldung vom 18.11.2026:
„brett 3, kampf gegen vogel: es erscheint kein vorschlag, was als loot zu nehmen ist"). Nach jedem Kampf mit Beute
empfiehlt RSR, was zu nehmen ist (Option 1, *Wahl*). *Grund (Fall A892):* Ohne Empfehlung blieb RSR nach jedem Kampf mit
Beute stumm; er nannte den Vogelkampf des dritten Bretts (Montisaurus mit Hahn und Henne). Das Beutefenster lasen nur
der Weg, der wartet, bis es zu ist (A821), und die Ausrüstung (A808). *Mechanik:* Das Fenster `XBMContentsBooty`
(„Du hast Beute gefunden. Nimm sie gesammelt entgegen oder wähle einzelne Beutestücke aus.") bietet die Marken des
Kampfs (Wert 4, genommen 5) und bis zu vier Stücke. Je Stück k steht an 6 + 5·k, ob es da ist, an 9 + 5·k seine
`XBMItem`-Zeile und an 129 + k, ob es genommen ist. Belegt durch:
- seine Spur vom 15.11.2026, fünf Fenster mit je drei Stücken und 1.200 Marken: ein Reißzahn (Reißzahn des Wassers,
  des Blitzes oder der Erde, `XBMItem` 130 bis 132, 2.000 Potenz auf 12 Yalm), Grimoire der Unantastbarkeit (137),
  Sand der Zeit (138);
- LazyCrucible cfc5ac5 (18.11.2026), `Screens.ReadBooty`;
- ECommons 7d50941, `ReaderXBMContentsBooty`.

„Alle nehmen" ist der Knoten 46 (LazyCrucible, `ActuationGuard`, Werkzeugquelle). Den Rückruf für ein einzelnes Stück
belegt keine Quelle. *Was das Nehmen im Kampf und in der Wertung ändert (Punkte unter *Boni*):*
- Ein Gegenstand kostet nur einen der Plätze im Inventar des Bretts. Er bringt Sicherheit, Schaden oder nichts, und
  gehalten zählt er für „Sammelleidenschaft" (zehn gehalten). „Sparsamkeit" verwirkt erst das Benutzen, nicht das
  Nehmen.
- Marken zählen für „Talerregen" (2.000 gehalten).
- Ausrüstung kostet „Mit leeren Händen", solange in diesem Lauf noch keine erworben ist. Sie zählt für
  „zehn Teile gehalten", und manches Stück schadet dir (`SelfHarm`).
- Nehmen kostet also nie Sicherheit, außer bei schadender Ausrüstung. Einen Preis hat es nur über die Plätze und den
  einen Bonus.
*Optionen:*
- (0) *Nullvariante:* keine Empfehlung. Das ist sein Fehlerbild.
- (1) *Empfehlung im Fenster:* nach der Rangfolge von Schatz und Laden, mit Grund je Stück; nehmen bleibt sein Klick
  im Spiel.
- (2) *Wie (1), dazu ein Knopf „Take all":* klickt Knoten 46 und verlangt die Bestätigung des Spiels.
- (3) *Selbst nehmen ohne Klick:* wie LazyCrucible.
*Abwägung:* (3) widerspricht Entscheidung C (A533: ohne Klick nimmt RSR nichts). (2) spart einen Klick gegenüber
dem Knopf im Spielfenster. Es braucht aber eine Bestätigung, deren Text RSR nur englisch prüfen könnte; beim deutschen
Client sperrt LazyCrucible sie aus diesem Grund. Der Klick im Spiel ist gleich teuer. (1) bringt die Entscheidung
ohne neue Eingabe ins Spiel. *Gewählt:* (1). Ein Knopf lohnt erst mit einem belegten Rückruf für ein einzelnes Stück,
weil er dann auch eine Teilmenge nehmen könnte; diesen Rückruf belegt keine Quelle.
*Wahl:*
1. Ausrüstung, die du schon trägst, scheidet aus („you already wear it“); ein Gegenstand, von dem du schon einen hältst, bleibt wählbar, weil zwei davon zweimal wirken.
2. Steht „Mit leeren Händen" noch (keine Ausrüstung in diesem Lauf) und trägt der Spieler den schwersten Weg bis zum
   Endkampf ohne sie (`CarriesToFinal`, wie beim Schatz, A690), bleibt jede Ausrüstung liegen. Grund: der Bonus; der
   Lasttest deckt die gemessenen Kämpfe. Preis: ein Tod, den ein zweites Leben aus der Beute aufgefangen hätte, wenn
   ein Kampf alle LP über der Trankschwelle in einem Zug nimmt (wie im Laden, K15, „Keine Marken ausgegeben“).
3. Dann die Rangfolge des Schatzes (`RankOffers`, Preis null): zweites Leben, Horn der Rückkehr bei gefallenem
   Begleiter, Schutz gegen einen tödlichen Zustand des Bretts, Schutz gegen die übrigen Zustände; danach vor der ersten
   Messung Ausrüstung nach LP nach der Strecke, Heilung, Schutz, ab ihr alles auf einer Skala.
4. Danach jeder übrige Gegenstand, solange ein Platz frei ist. Danach jede übrige Ausrüstung, die dir nicht schadet,
   solange ein Ausrüstungsplatz frei ist. Ist keiner frei, gilt der Tausch („Plätze über das Brett", A1009).
5. Schadende Ausrüstung kommt nur über die Rangfolge mit, als zweites Leben.
6. Passt alles, was übrig bleibt, heißt die Empfehlung „Take all". Sonst nennt sie, was zu nehmen und was liegen zu
   lassen ist, mit Grund: kein Platz frei, schon getragen, schadet dir, oder der Bonus.
7. Die Marken nimmt jede Wahl mit: Das Fenster gibt sie mit jedem Stück.
*Fenster und Einstellung:* „RSR - Crucible spoils" zeigt jedes Stück mit „take" oder „leave" und dem Grund. Die
Einstellung des Schatzes gilt für beide: „Recommend what to take from a Crucible treasure or spoils", ab Werk an. Es
ist dieselbe Entscheidung auf derselben Skala, und eine zweite Einstellung trüge keinen eigenen Grund.
*Im Kampf:* Nach dem Vogelkampf des dritten Bretts sieht er „Take all" mit Reißzahn, Grimoire der Unantastbarkeit und
Sand der Zeit. Ist nur ein Platz frei, sieht er den Reißzahn (Schaden) hinter dem Grimoire (Schutz gegen
physische Treffer) und dass er liegen bleibt; bei vollem Inventar gilt der Tausch (*Gegenthese (Tausch gegen
Gehaltenes)*). Bei einer Ausrüstung in der Beute, ohne dass er im Lauf schon eine trägt und
während er den Weg ohne sie trägt, sieht er sie mit „leave“ und dem Grund „keeps the bonus Mit leeren Händen: you carry the heaviest way to the final fight without it (X against Y)".
*Falsifikation:*
- *Kein Defekt:* Er sieht die Beute ja im Spiel. Widerlegt: Gemeldet ist die fehlende Empfehlung, und für Schatz und
  Laden gilt seine Vorgabe vom 07.11.2026 („solche empfehlungen gehören auch ingame rein").
- *Option falsch, „alles nehmen" ist immer richtig:* Das hält, solange Plätze frei sind und keine Ausrüstung liegt
  (seine fünf Fenster vom 15.11.2026). Es fällt bei vollem Inventar (welcher Gegenstand bleibt) und bei Ausrüstung
  (Bonus, schadende Stücke).
- *Ausgeliefert, und nichts ändert sich:* Erscheint das Fenster nicht, liest RSR die Werte falsch, oder das
  Beutefenster öffnet erst nach dem Lauf der Regel. Messweg: die Spurzeile „crucible spoils: …" je geöffnetem Fenster,
  Vorhersage `crucible-spoils-line-form`.
*Gegenthese (Tausch gegen Gehaltenes):* Bei vollem Inventar kann ein Stück der Beute mehr wert sein als ein
gehaltenes, und das Spiel fragt beim Nehmen, wovon du dich trennst. Zutreffend; deshalb gilt der Tausch
(„Plätze über das Brett“, A1009). Grund: Ein volles Inventar kommt vor – seine Spur vom 30.11. bis 03.12.2026 zeigt
zweimal zehn Gegenstände, zweimal zehn Ausrüstungsteile und fünf Abwürfe –, und eine Empfehlung, die dann nur den
fehlenden freien Platz nennt, ließe das bessere Stück liegen.

### Wirkungen außerhalb der Skala

(A1016; seine Fragen vom 06.12.2026:
„warum zählt die skala gewisse effekte nicht? bedeutet ausweichen als beispiel nicht auch schadensreduzierung? welche effekte werden nicht beachtet und warum nicht?“):
- *Was die Skala zählt:* maximale LP, erlittenen Schaden, physische und magische Verwundbarkeit, Ausweichen (auf den
  physischen Teil deiner Last), Mehrheilung, LP am Kampfende, einen Gegenstand je Lager, die Flucht vor Feindfeldern
  und das Tempo (Schaden, physischer und magischer Schaden, Kritrate, Hast, Verlangsamung) auf dem Teil deiner Last
  aus Auto-Angriffen; dazu Block, Aufsaugen und Status nach einem Ereignis über die *Bewertung* dieses Abschnitts
  (A1017, A1022). Zweites Leben und Resistenzen wiegt sie nicht, weil die Schritte 1, 2 und 4 des Ladens (K10,
  „Laden, gebaut“) sie vorher setzen.
- *Ausweichen ist Schadensminderung und zählt.* Ein ausgewichener Treffer richtet nichts an; die Skala nimmt den Wert
  als Anteil der physischen Treffer, denen du entgehst, zum Nennwert. Gemessen an 26 ACT-Mitschnitten des Crucible
  (Stand 22.12.2026), Treffer von Gegnern auf dich, die Ausrüstung je Zeitpunkt aus „crucible gear held“ der Spuren:
  Physische Auto-Angriffe mit getragenem Ausweichen gingen 57 von 845 Mal fehl, der Nennwert ließ 64 erwarten; ohne
  getragenes Ausweichen 3 von 471. Magische Auto-Angriffe (Angriffsart 5, etwa `Action` 50395) gingen mit getragenem
  Ausweichen 0 von 160 Mal fehl, erwartet waren beim Nennwert 14: Auf Magie wirkt es nicht. Ein gemeinsamer Faktor von
  rund 0,8 über alle Auto-Angriffe wäre deshalb falsch: Er mischte beide Arten, und die Skala rechnet magische
  Auto-Angriffe schon zur Magie. Benannte physische Aktionen gingen mit Ausweichen 5 von 49 Mal fehl, ohne 3 von 43;
  ob es dort wirkt, ist unbelegt.
- *Anteile im Tempo: Anfangswert und eigene Messung (A1248).* Dein Schaden im Crucible kam über die 26 Mitschnitte zu
  40 % aus Auto-Angriffen, zu 48 % aus Magie und zu 12 % aus benannten physischen Aktionen. Der Auto-Anteil schwankt
  je Sitzung zwischen 17 und 87 %, je Kampf noch stärker; dein Anteil am Schaden des Teams liegt je Sitzung zwischen 56
  und 73 % (gesamt 67 %). Beide Anteile gelten deshalb als Mittel aus dem Anfangswert (Auto 40 %, dein Anteil 67 %) mit
  dem Gewicht von acht Kämpfen und den eigenen Kämpfen seit dem Laden. Gemessen an 12 Sitzungen, Vorhersage auf den Rest
  der Sitzung, der Anfangswert aus den jeweils anderen Sitzungen: Allein die eigenen Kämpfe verfehlten den Auto-Anteil im
  Mittel um 17,0 Punkte (nach höchstens drei Kämpfen 29,5), mit acht Kämpfen Gewicht um 14,8 (16,1); deinen Anteil um 6,7
  (11,8) gegen 5,3 (5,6). Verworfen: nur der Anfangswert (beim Auto-Anteil 16,5, er lernt deine Bretter nie) und nur die
  eigene Messung (nach einem Kampf ohne Auto-Angriffe wögen Hast und Schaden als Schutz fast nichts).
- *Außerhalb der Faktoren* (gewogen über *Messung* und *Bewertung* dieses Abschnitts), über alle 75 Teile der Ausrüstung in `XBMItem` (xivapi v2, englisch und deutsch, gelesen
  06.12.2026); Umfang: 75 von 75 Wirktexten, je Text jede Zeile gegen die Leseregeln des Codes gehalten:
  - Schutz: Blockstärke (Wasserschild, Kraftschild, Genji-Schild, Meisterschild, Flammenschild, Rundschild);
    Aufsaugen eines Elements zu 30 % (Eisschild, Erdschild, Wasserschild, Windschild, Donnerrüstung, Flammenschild);
    Steinhaut beim Block (Erdschild); Reflexion beim Block (Wasserschild); Blink beim Block (Windschild) oder bei
    einem Treffer (Trugweste); Rehabilitation bei einem Treffer (Engelsrobe) oder Krit (Kaiserinnenspange);
    Excellence nach einer Kombo („Nullifies most attacks“, Heldenkrone); High Wire, −5 % erlittener Schaden je
    Stapel, bei Krit (Donnerrüstung) oder Tötung (Dämonische Rüstung); magische Verwundbarkeit −5 % je Block, bis
    acht Stapel (Schützender Schild); Schaden +18 % und Ausweichen +4 % nach einer Flucht (Guerrilla Tactics,
    Feiglingsmesser).
  - Tempo: Gegenschaden bei physischem Treffer (Rosenrüstung); Zusatzschaden nach jedem Auto-Angriff (sechs
    Äxte); Krit-Stärke (Grünes Barett); TP-Erholung (Genji-Handschuhe, Schattenmantel, Schattenring, Goldspange);
    Schnelle Wiederkehr (Lichtmantel, Lichtring, Lichtarmreif, Goldspange); TP-Aufbau (Ring der Euphorie,
    Dämonischer Helm, Dämonische Rüstung); Stapel nach Bedingung (Ninja-Gewand, Bestienmesser).
  - Ertrag und Weg: Beuterate (Diebesgewand, -handschuhe, -stiefel), Marken (Händlerkappe, -gewand, -schuhe),
    Gegenstände auf Schatzfeldern (Diebesmesser, liest der Weg), Bewegungstempo (Mystische Schuhe, Genji-Rüstung,
    Streitaxt; gewogen unter *TP, Abklingzeit, Krit-Stärke und Bewegung*).
- *Warum eine eigene Messung:* Die Skala rechnet Faktoren auf deine gemessene Last je Kampf (A570, A659). Eine Wirkung
  nach einem Ereignis – beim Block, bei einem Treffer, bei Krit, bei einer Tötung, nach einer Kombo – braucht eine
  Rate je Kampf, und das Aufsaugen den Anteil eines Elements an deiner Last; beides liefert die *Messung* dieses
  Abschnitts. Wie oft du blockst, ist messbar: Von 2549 Treffern auf dich in seinen 19 Mitschnitten
  (11.11.–05.12.2026) wurden 28,2 % geblockt, Magie eingeschlossen, 3,5 % pariert. Ein geblockter Treffer brachte ohne
  Blockstärke im Median 0,79 des ungeblockten derselben Aktion (41 Aktionen); mit Blockstärke weniger: +30 % 0,75 (10
  Aktionen), +75 % 0,65 (2), +100 % 0,68 (3), +205 % 0,46 (1) [Schätzung: Blockminderung etwa 21 % × (1 +
  Blockstärke); zu wenige Fälle für die Form]. Damit bringt Blockstärke +125 % (Meisterschild) [Schätzung: etwa 0,28 ×
  0,21 × 1,25 ≈ 7 % deines Schadens], so viel wie „Damage Taken −7 %“, das die Skala zählt.
- *Warum gewogen statt nur genannt:* Die Skala verkauft Teile mit Skalenwert 0 als „ohne Nutzen“ (A1009 Verkauf für die
  Beute, A1013 und A1015 Tausch, A1014 Vorrat). Trugweste, Erdschild, Wasserschild, Windschild, Donnerrüstung und
  Schützender Schild tragen nur Schutzwirkungen nach einem Ereignis; ungewogen gingen sie für Marken weg, ein
  Windschild, der bei jedem zweiten Block einen Blink gibt, samt diesem Schutz.
- *Was die Ladenzeile nennt (A1017):* je Teil die gemessene Grundlage seiner Wirkungen (`EffectBasis`): Blockanteil
  und Blockminderung, den Anteil des Elements beim Aufsaugen, die Rate jedes Auslösers; was davon nicht gewogen ist,
  mit Grund (Krit-Stärke, bis zehn Krits mit ihr gemessen sind). Danach steht als „not weighed: …“ jeder Wert der Form „Name +N %“, den keine Leseregel kennt
  (`UncountedEffects`); Resistenzen nennt sie nicht, weil die Schritte 2 und 4 des Ladens und der Anteil des Gifts sie wiegen.
- *Optionen (A1016):* (0) Nullvariante: Teile, deren Wirkungen die Skala nicht kennt, stehen bei 0 und gehen als
  „ohne Nutzen“ für Marken oder im Tausch weg (*Warum gewogen statt nur genannt*). (A) Solche Teile vor Verkauf und
  Tausch schützen, ohne sie zu wiegen. (B) Jede Wirkung aus dem Wirktext belegen, zur Laufzeit messen und auf der
  Skala bewerten. (C) Feste Raten aus seinen Mitschnitten.
- *Seine Vorgabe (06.12.2026):*
  „entweder hat ein gegenstand einen nutzen, oder er hat keinen, wenn er nutzen hat, ist das zu belegen, zu messen und zu bewerten“;
  „und wenn er keinen nutzen hat, ist das ebenfalls zu belegen, zu messen und zu bewerten“. (0) verkauft ungewogene
  Teile, ohne ihren Nutzen zu belegen, und erfüllt sie nicht; ein Schutz, der Ungezähltes nur behält (A), auch nicht,
  er hat ihn verworfen. Es gilt B: Jede Wirkung jedes Teils wird aus dem Wirktext belegt, zur Laufzeit gemessen und
  auf der Skala bewertet; steht ein Teil danach bei 0, nennt die Zeile die gemessene Größe, an der es 0 ist, statt
  „not weighed“. Feste Raten (C) nur als Rückfall bis zur ersten eigenen Messung, belegt an seinen Mitschnitten.
- *Messung (Effekt-Handler, jeder Treffer eines Gegners auf dich im Crucible):* sein Ausgang (Treffer, Block, Parade,
  ausgewichen), Angriffsart, Element (die obere Hälfte des zweiten Parameters, wie K1 sie liest), Betrag und Zeit im
  Kampf. Daraus, im Gebiet und über alle Bretter: der Blockanteil *b* unter den landenden Treffern; die Blockminderung
  *k* je Punkt Blockstärke, aus geblocktem gegen ungeblockten Betrag derselben Aktion im selben Kampf, geteilt durch
  1 + getragene Blockstärke (A1020: über Kämpfe verglichen, zählte eine neue Rüstung wie ein stärkerer Block – am
  06.12.2026 stieg *k* nach dem Kauf der Mithril-Rüstung in einem Kampf von 20 % auf 39 %, ohne Blockstärke) [Schätzung:
  Form linear; die Messung je getragener Blockstärke prüft sie]; die Anteile der Elemente an
  deiner Last; und die Treffer des schwersten Kampfs in Folge, mit Ausgang und Element. Bis zehn eigene Blöcke gemessen
  sind, gilt *b* = 0,28 und *k* = 0,21 aus seinen 19 Mitschnitten (A1016; *Feste Werte*).
- *Bewertung:* über die Trefferfolge des schwersten Kampfs, als Erwartung je Treffer; der Anteil am verhinderten
  Schaden gilt für den mittleren Kampf ebenso.
  - Blockstärke *X*: Ein Block nimmt zusätzlich *k* × *X* des ungeblockten Betrags. Das verhindert *b* × *k* × *X*
    des ungeblockten Schadens, auf jede Angriffsart.
  - Aufsaugen (Chance *c*, Element *e*): *c* × Anteil von *e* an der Last ist verhindert. Dieselbe Menge kommt als
    Heilung hinzu, höchstens was du noch heilen kannst.
  - Status beim Block (Chance *p*) lösen je landendem Treffer mit *b* × *p* aus, Status bei einem Treffer mit *p*:
    - Blink hebt den nächsten physischen Treffer auf (120 s).
    - Steinhaut saugt 15 % deiner maximalen LP über die folgenden Treffer auf (60 s).
    - Reflexion hebt die magischen Treffer in ihrer Dauer zu ihrer gemessenen Rate auf (60 s; *Reflexion nach
      gemessener Rate*).
    - Magische Verwundbarkeit −5 % je Stapel, bis acht, senkt die magischen Treffer danach (60 s).
    - Rehabilitation heilt 3 % deiner maximalen LP je Takt (12 s), höchstens was du noch heilen kannst
      [unbelegt: Takt von 3 s, der Takt der Wirkungen über Zeit].
    Die Wahrscheinlichkeit, dass eine Wirkung zum Treffer *i* steht, ist 1 − (1 − Auslöserate)^(Treffer in ihrer
    Dauer davor); bei Blink und Steinhaut zieht der Verbrauch ab. *Stapel (A1247):* Eine stapelnde Wirkung
    (Schützender Schild, bis acht) zählt mit den erwarteten Stapeln zum Treffer *i*: den Auslösungen davor, höchstens
    so viele, wie der Text nennt. Jeder neue Stapel erneuert die Dauer aller: In den Mitschnitten vom 20.12.2026 standen
    vier Stapel „Schaden +“ (30 s) noch 30 s nach dem letzten, der erste kam 49 s vorher. Die Stapel fallen deshalb erst
    zusammen, wenn eine ganze Dauer lang keiner dazukommt. Steinhaut stapelt nicht: Eine zweite ersetzt die erste (zwei
    Auslösungen im Abstand von 3 s, ein Ablauf). Mit rund 20 Blocks im schwersten Kampf stehen beim Schützenden Schild
    nach dem ersten Drittel alle acht, also bis 40 % auf die magischen Treffer. Excellence („Nullifies most attacks“) hebt
    einen Treffer in seinem Fenster ganz auf: Alle 4 Treffer unter Exzellenz in seinen Mitschnitten kamen mit Betrag 0
    an, physische wie magische (*Aufgehobene Treffer*); die Bewertung zählt jeden Treffer im Fenster als aufgehoben.
    Welche Angriffe „most“ ausnimmt, ist unbelegt; Preis: Excellence wiegt um diese Ausnahmen zu viel.
  - *Auslöser außerhalb der Treffer (A1022):*
    - *Gemessen:* deine Krits je Sekunde im Kampf; deine Kombos je Sekunde (die Kombo-Aktionen 44910 bis 44916, eine
      Nutzung je Aktion, auch wenn sie mehrere Gegner trifft); die Kampfdauer vom Ansagen des Kampfs bis zu seinem Ende.
      Die Tötungen je Kampf liest RSR aus dem Blatt: die Gegner, die jeder Kampf des Bretts listet. Die von Beginn an
      Kämpfenden müssen fallen, damit der Kampf endet; gerufene Gegner kommen dazu, wenn sie vor dem Hauptgegner
      fallen – mit ihm verschwinden sie (K3, Gegenthese 3 zur Reihenfolge nach Smith) –, das Blatt zählt sie nicht.
    - *Bewertet je Treffer der Folge.* Stapel aus einer Rate (A1247): Die mittlere Zahl der Stapel über einen Kampf
      ist die Summe über *k* bis zur Höchstzahl, dass zum Zeitpunkt *t* mindestens *k* stehen, gemittelt über die gemessene
      Kampfdauer: das Kleinere aus „bis *t* gab es *k* Auslösungen“ (Poisson mit Rate × *t*) und „*k*-mal hintereinander
      kam die nächste vor Ablauf“ ((1 − e^(−Rate × Dauer))^*k*). Gegen eine Simulation in neun Fällen (Rate 0,01 bis
      0,2 je s, Dauer 30 bis 180 s) weicht das höchstens um 0,11 Stapel ab. Rate × Dauer allein zählte weder den Anlauf ab
      Kampfbeginn noch die Erneuerung: Bei Donnerrüstung (Rate 0,0125) kämen 2,25 statt 0,6 Stapel heraus, beim
      Bestienmesser (0,0625) 1,9 statt 2,5.
      - High Wire (−5 % erlittener Schaden je Stapel, bis vier, 180 s): Bei Tötungen (Dämonische Rüstung) stehen
        [Schätzung: so viele Stapel wie Gegner je Kampf, höchstens vier] – 180 s reichen über den Kampf und den Weg zum
        nächsten. Bei Krits (Donnerrüstung, 5 %) gilt die Rate deine Krits je Sekunde × 5 %. Preis: Aus dem Kampf davor mitgebrachte Stapel zählen nicht.
      - Excellence nach jeder Kombo (Heldenkrone, „Nullifies most attacks“, 9 s): Ein Treffer fällt mit dem
        Zeitanteil in ein solches Fenster, den die Rate Kombos je Sekunde und 9 s Dauer ergeben (eine Stapelstufe). Heldenkrone und die Teile mit
        TP-Erholung tragen denselben Auslöser („upon completing a combo with a beastmaster instinctual skill“) und
        zählen dieselbe Menge, alle sieben Kombo-Aktionen (44910 bis 44916; A1246): Der Text nimmt keine aus, und die
        Wirktexte der Äxte nennen jede Folge zweier Instinktfähigkeiten eine Kombo. Gemessen ist Exzellenz nach jeder
        der 8 Intendierten Kombos mit getragener Krone (drei Läufe, ACT); eine andere Kombo kam mit Krone nicht vor.
        Preis: Lösen die Instinktiven und die Umfassende nicht aus, wiegen beide Teile um deren Anteil zu viel, 26 von
        rund 420 Kombos in 24 Mitschnitten, etwa 6 %.
      - Rehabilitation bei Krit (Kaiserinnenspange, 2 %): Krits je Sekunde × 2 % × Kampfdauer Auslösungen, je 3 % deiner
        maximalen LP je Takt.
    - *Guerrilla Tactics nach einer Flucht* (Feiglingsmesser, `XBMItem` 31; A1222): Das Messer bietet auf einem
      Gegnerfeld mit 35 % die Flucht an, nicht auf Elite- und Bossfeldern, und gibt nach der Flucht einen Stapel
      Guerrilla Tactics, der deinen Schaden um 18 % und dein Ausweichen um 4 % erhöht; eine Dauer nennt der Text nicht. Das Statusblatt beantwortet sie: Status
      4893 (deutsch Nadelstichtaktik, xivapi v2 gelesen 19.12.2026) ist als dauerhaft geführt, höchstens fünf Stapel.
      Ob die Wirkung je Stapel gilt, ist unbelegt; in seinen 18 ACT-Mitschnitten (02.12. bis 16.12.2026) kommt der Status nicht vor.
      - *Regel:* Ein Teil, das nach einer Flucht einen Status gibt, wiegt dessen Schaden im Tempo und dessen Ausweichen
        im Schutz (auf den physischen Teil der Last, wie Ausweichen aus Werten), mit dem Anteil der Kämpfe, in denen
        der Status steht. Steht er schon auf dir, ist der Anteil 1. Sonst ist er der Mittelwert über die Kämpfe einer
        Strecke zwischen zwei Lagern (*n*, gemessen; vor der ersten Messung 0), dass bis dahin eine Flucht kam:
        1 − (1 − (1 − *q*)^*n*) / (*n* × *q*). Dabei ist *q* = *p* × *f* die Chance je Kampf: *p* die Fluchtchance
        desselben Teils, *f* der gemessene Anteil deiner Kämpfe auf normalen Gegnerfeldern, weil Elite- und Bossfelder
        keine Flucht bieten und ein Zufallsfeld, das zum Kampf wird, nicht als fliehbar belegt ist (es zählt nicht).
        Gezählt wird ein Stapel. Ort: `FleeShare` und `ProcEvasion` in der Teildatei der Wirkungen, *f* aus
        `CrucibleBoard.EnemySpaceShare`; die Zwischenspeicher von Laden, Schatz und Beute rechnen neu, sobald der Status
        steht (`FleeStatusStands`).
      - *Untere Grenze, mit Grund:* Der Status hält über die Strecke hinaus bis zum Ende des Laufs, und weitere Stapel
        wirken vielleicht stärker; beides zählt nicht, weil es unbelegt ist. Über ihr liegt nur die Annahme, dass du
        fliehst, wenn das Messer die Flucht anbietet; das Wegfenster sagt es dir (K10, „Flucht“) [Schätzung: du nimmst
        sie]. Preis: Fliehst du nicht, wiegt das Messer um seine Wirkung zu viel und kann ein anderes Teil verdrängen;
        es nimmt dir dabei keinen Schutz, den du ohne es hättest, nur das andere Teil.
      - *Optionen:* (0) Nullvariante: Skala 0, das Messer geht für Marken (*Warum gewogen statt nur genannt*). (A) Nur
        den Kampf direkt nach der Flucht zählen (als hielte der Status nur dort): Das Blatt widerlegt ihre Prämisse, der Status
        hält länger. (B) Gewählt: Anteil der Kämpfe aus Fluchtchance und Streckenlänge, 1 bei stehendem Status. (C) Ab
        Erhalt bis Laufende rechnen, alle Stapel: unbelegt, überschätzt eher.
      - *SWOT von B:* Stärke: Das Messer wiegt seine Hauptwirkung, ein Teil mit stehendem Status wird nicht verkauft.
        Schwäche: Annahme, dass du fliehst. Chance: Sobald der Status steht, gilt der Anteil 1 ohne Annahme. Bedrohung:
        Ein Teil mit stehendem Status wird gegen ein besseres nicht getauscht, falls der Status ohne das Teil bliebe
        (unbelegt, ob er bleibt); dann gilt nur das Tempo eines bereits erhaltenen Vorteils doppelt.
      - *Falsifikation:* Kein Defekt? Widerlegt: Ohne die Regel nennt die Ladenzeile die Wirkung nur, und die Skala
        wiegt das Messer mit +1 % Schaden. Option falsch? *p* allein auf alle Kämpfe der Strecke überschätzt um die Elite- und
        Bosskämpfe; deshalb *f*. Ausgeliefert, und nichts ändert sich? Ohne gemessene Strecke (*n* = 0) bleibt der
        Anteil 0, bis der Status steht; nach dem ersten Lager gelten *n* und *f*. Messweg: Die Ladenzeile nennt den Anteil
        nach dem Namen des Status („after fleeing: stands in“), Vorhersage `crucible-flee-status-weighed`.
      Hast-Stapel beim Ausweichen und Schaden-hoch-Stapel bei Krit wiegt *Tempo und Ertrag der Ausrüstung*.
  - *Tempo und Ertrag der Ausrüstung (A1023):*
    - *Tempo, auf deinen Anteil am Schaden des Teams (K13, „Tempo: Angriffswerte auf derselben Skala“):*
      - Zusatzschaden nach jedem Auto-Angriff (Äxte, 240 Potenz; nur ein solches Teil wirkt): deine Auto-Angriffe je
        Sekunde × 240 × gemessener Schaden je Potenz, geteilt durch deinen Schaden je Sekunde.
      - Gegenschaden (Rosenrüstung, 360 Potenz je physischem Treffer auf dich): physische Treffer je Sekunde aus der
        Trefferfolge des schwersten Kampfs, ebenso gerechnet.
      - Schaden-hoch-Stapel bei Krit (Bestienmesser): Rate Krits je Sekunde × Chance, höchstens acht Stapel, je +3 %.
      - Hast-Stapel beim Ausweichen (Ninja-Gewand): Rate deine ausgewichenen Treffer je Sekunde, höchstens fünf Stapel, je
        2 % Hast. Gemessen wird das Ausweichen am Effekt „Miss“ eines Treffers auf dich.
      - Excellence (+10 %) und High Wire (+10 % je Stapel): derselbe Anteil und dieselben Stapel wie beim Schutz.
    - *Ertrag:* Beuterate: 0 („Plätze über das Brett“, *Beuterate ohne messbare Wirkung*). Marken +X %:
      X × deine gemessenen Marken je Kampf × die Kämpfe bis zum letzten Laden, bewertet mit dem Wert je Marke der
      letzten Ladenwahl.
    - Krit-Stärke, TP-Erholung, TP-Aufbau, Schnelle Wiederkehr und Bewegungstempo stehen unter *TP, Abklingzeit,
      Krit-Stärke und Bewegung*.
  - *TP, Abklingzeit, Krit-Stärke und Bewegung (A1026):*
    - *Belegt an seinen 20 Crucible-Mitschnitten (ACT, 11.11.–06.12.2026; Ausrüstung je Zeitpunkt aus „crucible gear
      held“; die Leiste aus Zeile 31, Byte 2 deine TP, Byte 3 die TP des Begleiters):*
      - Die Aktionen zeigen, welches Byte wessen TP ist: Die Äxte kosten deine TP (Kostenart 111), Dressur die des
        Begleiters (112). Klingenbiss gibt dir 13 TP, Schildspalter 15, Anspornen 40, 110 oder 180; der Begleiter
        bekommt 12 TP alle rund 3 s.
      - TP-Aufbau +X % vervielfacht jeden TP-Gewinn von dir, abgerundet: mit +25 % (Ring der Euphorie) 16 und 18 statt
        13 und 15, Anspornen 50 und 137 statt 40 und 110. Mit +5 % (Dämonische Rüstung) bleiben 13 und 15, aus 40
        werden 42. Die TP des Begleiters bleiben gleich.
      - TP-Erholung gibt nach einer Intendierten Kombo (Sonnenhatz, Mondpirsch) 100 TP, mit +25 % TP-Aufbau 125. Ohne
        ein solches Teil: nie. Mit: zehnmal in 141 Paketen Intendierter Kombos. Das Spiel sendet je Kombo zwei Pakete,
        das erste ohne Wirkung und das mit dem Schaden rund 2,1 s später (A1246: 24 Mitschnitte, so bei jeder Kombo mit
        Treffer), es waren also rund 70 Kombos. Nach der Chance im Wirktext wären das 11,4 Erholungen; 10 passen dazu.
        RSR zählt eine Kombo an ihrem Schaden und damit einmal.
      - Schnelle Wiederkehr verkürzt die Abklingzeit von Fähigkeiten. Zu sehen ist das am kürzesten Abstand zweier
        Nutzungen einer Fähigkeit, die wenigstens einmal sofort bei Bereitschaft ging: Scheidender Schlag mit +25 %
        7,5 s statt 10 s; Zähnefletschen mit +15 % 12,8 s statt 15 s (Blatt 15 s), obwohl RSR es nach LP setzt (K9) –
        sein kürzester Abstand ist eine obere Grenze der Abklingzeit. Mit +40 % aus zwei Teilen lag der kürzeste Abstand
        bei 11,1 s statt 9 s [Schätzung: nach den 15 s im Blatt Zähnefletschen]; weil es nach LP geht, belegt das
        nicht, ob sich die Teile voll addieren (unbelegt). Die Abstände der GCDs bleiben gleich.
        Das deckt sich mit consolegameswiki („Beast Gear“, gelesen 06.12.2026, wörtlich: „will reduce all Ability
        cooldowns by the percentage indicated … It does not affect GCD actions“; Gemeinschaftsquelle).
      - Bewegungstempo +50 % (Mystische Schuhe): Benannte Gegneraktionen trafen dich auf Brett 1 0,53-mal statt
        2,81-mal je Minute, auf Brett 3 1,5-mal statt 3,54-mal; ihr Schaden je Minute fiel auf 0,59 und 0,61. Das
        passt zu 1/(1 + 0,5) = 0,67 [Schätzung: Lernen über die Zeit und andere Teile mischen mit]. −20 % (Genji-Rüstung,
        Streitaxt) trug er nur 6 Minuten, zu wenig für ein Urteil.
      - Krit-Stärke: Den Grünen Barett trug er in einem Lauf; eine Aktion hatte genug Krits. Die beiden Werte dazu
        (1,82 mit, 2,02 ohne) nennen weder ihre Größe noch die Aktion; als Verhältnis von Krit zu gewöhnlichem Treffer
        lägen sie über dem gemessenen 1,42-Fachen (K13, *Tempo: Angriffswerte auf derselben Skala*) und mit dem Barett
        unter dem Wert ohne. Eine Wirkung belegen sie nicht (unbelegt).
    - *Bewertung:*
      - TP: Was ein TP bringt, ist die Potenz der Hieblawine je TP ihrer Kosten, wie in Konzept 01,
        „Die Rotation als Ganzes: Wohin die TP gehen“. RSR zählt im Kampf jeden
        TP-Gewinn, auf den Wert ohne getragenen TP-Aufbau zurückgerechnet. Die TP je Sekunde eines Satzes sind die
        Gewinne mit seinem TP-Aufbau, abgerundet wie im Spiel, und die Erholungen: Kombos je Sekunde ×
        Chance × gemessene Rate × 100 TP mit TP-Aufbau. Bis zu fünf erwarteten Erholungen gilt die Chance des Wirktexts
        (Rate 1). Was der Satz mehr bringt als keine TP-Ausrüstung, geht mit dem Schaden je Potenz und
        deinem Schaden je Sekunde ins Tempo.
      - Schnelle Wiederkehr: Für jede eigene Fähigkeit mit Schaden und Abklingzeit zählt RSR die Nutzungen je Sekunde
        und rechnet, wie weit sie an ihrer Abklingzeit hängt (Nutzungen je Sekunde × Abklingzeit mit getragener
        Wiederkehr, höchstens 1). Um diesen Anteil kommt sie mit mehr Wiederkehr öfter, mal ihrer gemessenen Potenz.
        Eine Fähigkeit, die RSR nur bei Bedarf setzt (Zähnefletschen, Provozieren), trägt nichts bei.
      - Krit-Stärke: RSR misst den Krit-Mehrschaden getrennt mit und ohne getragene Krit-Stärke. Ab zehn Krits mit ihr
        gilt der Unterschied je Punkt; damit wiegt sie im Tempo. Bis dahin nennt die Zeile, wie viele Krits mit ihr
        gemessen sind.
      - Bewegung: Der Teil deiner Last aus benannten Aktionen (nicht aus Auto-Angriffen) zählt mit 1/(1 +
        Bewegungstempo). Ein langsamerer Satz trägt damit mehr Last, ein schnellerer weniger.
    - *SWOT:* Stärke: Jede Wirkung steht auf einer Messung aus seinen Läufen und im Kampf. Schwäche: Bewegung und
      Erholungsrate stehen auf wenigen Läufen. Chance: Die Messung im Kampf korrigiert die Erholungsrate (ab fünf
      erwarteten Erholungen). Die Bewegung zählt fest mit 1/(1 + Bewegungstempo), bei +50 % also 0,67 (A1249). In den 26
      Mitschnitten mit Spur (22.12.2026), je Kampfminute mit gegen ohne die Schuhe: benannte Treffer auf Brett 3 0,35
      (20 gegen 58 Kämpfe; 90-%-Bereich 0,21 bis 0,53), auf dem Ersten Meisterbrett 0,56 (6 gegen 141; 0,36 bis 0,87);
      Schaden daraus 0,54 (0,37 bis 0,74) und 0,90 (0,54 bis 1,42). Die 0,67 liegen beim Schaden in beiden Bereichen;
      der Schaden zählt, weil die Treffer, die bleiben, die schweren sind. −20 % ist weiter kaum gemessen (zwei Kämpfe).
      Bei 40 % Auto-Anteil wiegen die Mystischen Schuhe so viel wie „Damage Taken −20 %“, Genji-Rüstung und Streitaxt
      kosten 15 % Last. Verworfen: eine Messung im Lauf, die den Wert korrigiert. Zehn Kämpfe derselben Bretter ohne
      jeden Unterschied in der Ausrüstung streuen gegen dreißig andere schon zwischen 0,69 und 1,39; eine
      Korrektur folgte dem Zufall und kaufte oder verkaufte die Schuhe nach ihm. Bedrohung: Mit mehr Erfahrung weichst
      du auch ohne Schuhe aus; das Modell wiegt sie dann zu hoch, aber nur auf der Last, die dann noch gemessen wird.
    - *Gegenthese:* „Der Schaden je TP aus der Hieblawine unterschätzt die Instinktaktionen bei 250 TP.“ Zutreffend
      für einen Abschluss auf mehrere Gegner. Der Wert ist eine Untergrenze; er überschätzt keinen Kauf.
    - *Falsifikation, ausgeliefert und nichts ändert sich?* Ohne Kampf seit dem Laden fehlen TP und Nutzungen; dann
      stehen TP-Wirkungen und Wiederkehr bei 0, und die Zeile nennt das.
- *Ort im Code (A1017):* Messung je Treffer (`CrucibleBoard.RecordTaken`: Block, Parade, Aspekt, Aktion; Spurzeile
  „crucible hits:“ am Kampfende) und die Bewertung von Blockstärke, Aufsaugen und den Status bei Block und Treffer
  (`BeastmasterCrucibleEffects.cs`: `BlockFactor` und `EventCover` im Faktor der Ausrüstung, `Fold` und
  `WornFactors`; ein Status nach einer Flucht in `ProcStacks`, sein Ausweichen in `ProcEvasion`). Die Ladenzeile
  nennt je Teil, worauf die Bewertung steht (`EffectBasis`); nicht gewogen und so genannt ist nur die Krit-Stärke, bis
  zehn Krits mit ihr gemessen sind.
  - *Aufgehobene Treffer (A1221):* Ein Treffer, den ein Status auf dir aufhebt, kommt im Effekt-Handler als Schaden
    (Treffer, Block oder Parade) mit Betrag 0 an. Aufhebend sind Blink („Impervious to most physical attacks“, vom
    Grimoire der Unantastbarkeit, von Trugweste und Windschild) für physische Treffer und Excellence („Impervious to
    most attacks“, Heldenkrone) für jeden. Belegt an seinen 18 ACT-Mitschnitten (02.12.–16.12.2026, jeder Treffer
    eines Gegners auf dich): 26 Treffer mit Betrag 0 unter Blinzeln, alle physisch, davon 13 Auto-Angriffe einer
    Aktion; unter Blinzeln landeten nur magische Treffer (7, etwa Donnerkeil mit 812 und 819 LP). Unter Exzellenz
    kamen 4 Treffer, alle mit Betrag 0: zwei Auto-Angriffe (einer geblockt), Donnerkeil und Wilde Aura (magisch,
    Wilde Aura geblockt). Betrag 0 ohne einen dieser Status kommt auch im Crucible vor (Einsturz, Stein, Wilde Aura):
    Mechaniken ohne Schaden. Als aufgehoben zählt deshalb nur ein Treffer mit Betrag 0, während ein Status auf dir
    steht, dessen Wirktext ihn aufhebt (physisch: „Impervious to most physical attacks“; jede Art: „Impervious to most
    attacks“); den Wirktext liest RSR aus dem Statusblatt, nicht aus einer Liste von Status-Ids.
    - *Nullvariante im Kampf:* Verwirft die Messung jeden Treffer mit Betrag 0, fehlt er in der Trefferfolge des
      schwersten Kampfs und in der Last. Die Bewertung rechnet dann die Wirkung eines getragenen Blink-Teils auf eine
      Folge, aus der es seine Treffer schon entfernt hat; Verkauf und Tausch wiegen Trugweste und Windschild zu
      niedrig, ein Windschild geht gegen ein schwächeres Teil, und danach landen die zuvor aufgehobenen
      Treffer. Die gelernte Last ohne Ausrüstung liegt um die Treffer zu niedrig, die das Grimoire der Unantastbarkeit
      aufhebt, und mit ihr die Vorhersage, was der Kampf beim nächsten Mal kostet, wenn das Grimoire nicht wieder
      geht; für die Grimoire-Treffer des 13.12. abends (fünf Auto-Angriffe von je rund 125 LP) sind das rund 600 LP.
    - *Regel:* Ein aufgehobener Treffer geht mit geschätztem Betrag in die Trefferfolge und in die Last des Kampfs
      ein, mit seiner Art, seinem Element und seinem Ausgang. Der Betrag ist der Mittelwert der landenden Treffer
      derselben Aktion mit demselben Ausgang (Treffer, Block, Parade) im selben Kampf; ohne solchen der derselben
      Aktion mit jedem Ausgang; ohne solchen der aller landenden Treffer derselben Art im Kampf; ohne jeden Vergleich
      bleibt er ungezählt. Während des Kampfs gilt der Wert aus den Treffern bis dahin, am Kampfende der aus dem ganzen
      Kampf; die Last wird um den Unterschied nachgezogen, bevor RSR sie lernt. Blockanteil und Blockminderung zählen
      ihn nicht: Ohne Betrag gibt es keinen Blockschnitt, und ob ein aufgehobener Block eine Wirkung beim Block
      auslöst, ist unbelegt. Die Bewertung behandelt ihn wie jeden Treffer der Folge: Für eine Ausrüstung ohne
      aufhebende Wirkung landet er, mit ihr fängt sie ihn nach ihrer Rate.
    - *Herausrechnen der Ausrüstung:* Die Last enthält damit, was auf dich zielte, das Aufgehobene eingeschlossen. Wo
      RSR die Last auf „ohne Ausrüstung“ zurückrechnet – die gelernte Last je Kampf (`BareShare`) und die Last im Laden
      über die gehaltenen Teile (`LoadOf`) –, zählt die Ausrüstung ohne ihre aufhebenden Wirkungen (Blink, Excellence);
      sonst zöge sie den aufgehobenen Teil ein zweites Mal ab. Wo RSR vorhersagt, was mit einer Ausrüstung landet
      (Vergleich im Laden, Last mit der getragenen Ausrüstung, Rast, Score), zählen sie.
    - *Messung an den Mitschnitten:* Von den 30 aufgehobenen Treffern hatten 28 einen landenden Treffer derselben
      Aktion im selben Kampf, 23 davon schon vor sich; 2 (Donnerkeil und Wilde Aura unter Exzellenz) hatten nur
      Treffer derselben Art.
    - *Optionen:* (0) Nullvariante: verwerfen; Folgen unter *Nullvariante im Kampf*. (A) Der Betrag des letzten landenden
      Treffers derselben Aktion davor: 23 von 30 gezählt, und ein einzelner Ausreißer setzt den Wert. (B) Gewählt:
      Mittelwert im Kampf mit Rückfall auf Aktion und Art, in Folge und Last, und Herausrechnen ohne die aufhebenden
      Wirkungen. (C) Nur die Folge, nicht die Last: behebt die Bewertung der Teile; die gelernte Last fehlte dann
      weiter um die Grimoire-Treffer, weil das Grimoire kein Teil ist und sein Abzug von niemandem zurückgerechnet
      wird. (D) Das Bit 0x01 im ersten Parameter des Schadenseffekts statt des Status: in allen 30 Fällen gesetzt,
      aber auch bei einem landenden Treffer (Schockwelle, 18 216 LP) und bei vier Treffern mit Betrag 0 ohne einen der
      Status in einem Raid; seine Bedeutung ist unbelegt (BossMod deutet die unteren Bits nur vage als Anzeigeeffekt), der
      Wirktext des Status dagegen sagt, was er aufhebt.
    - *SWOT von B:* Stärke: Trugweste, Windschild, Heldenkrone und das Grimoire werden auf die Treffer gerechnet, die
      sie aufheben; die gelernte Last sagt, was der Kampf ohne sie kostet. Schwäche: ein geschätzter Betrag; der
      Rückfall auf die Art kann einen Auto-Angriff zu hoch schätzen, wenn im Kampf nur schwerere Aktionen derselben Art
      landeten. Chance: Excellence ist an seinen Treffern gemessen statt nur angenommen. Bedrohung: Eine physische
      Mechanik ohne Schaden unter Blink zählt mit dem Mittel ihrer Aktion, ohne landenden Vergleich mit dem der Art;
      die Last wird damit eher zu hoch als zu niedrig, die Vorsicht also eher größer. Bilanz: Überschätzt wird nur
      im seltenen Rückfall auf die Art, ohne die Regel unterschätzt wird jeder aufgehobene Treffer; B überwiegt.
    - *Gegenthese:* „Die Last misst, was dich traf; Aufgehobenes gehört nicht hinein.“ Widerlegt für ihren Zweck: Die
      gelernte Last ist die Vorhersage ohne Ausrüstung und ohne Gegenstände; was ein Teil aufhob, zieht das Herausrechnen
      nicht ab, und was das Grimoire aufhob, kommt ohne Grimoire beim nächsten Mal an.
    - *Falsifikation:* Kein Defekt? Widerlegt: Ohne die Regel zählt kein Treffer mit Betrag 0 (`RecordTaken`), und 30
      solche Treffer stehen in den Mitschnitten. Option falsch? Die Bewertung könnte einen aufgehobenen Treffer als
      Auslöser bei erlittenem Schaden (Trugweste) zählen; sie zählt Auslöser nach dem Anteil, der für die gewogene Ausrüstung
      landet, für die getragene also nach ihrem eigenen Fang – richtig für beide. Ausgeliefert, und nichts ändert
      sich? Steht der letzte Stapel Blink nicht mehr, wenn der Effekt-Handler den Treffer liest, bleibt dieser Treffer
      ungezählt. In den Mitschnitten stand der Status bei allen 30 Treffern noch (das Entfernen folgt dem Treffer);
      ob RSR die Statusliste im Effekt-Handler ebenso liest, ist unbelegt. *Tragende Annahme* mit Messweg: Die Spur
      „crucible hits:“ nennt je Kampf die aufgehobenen Treffer und ihren geschätzten Betrag; Vorhersage
      `crucible-nullified-hits-counted`.
  - *Reflexion nach gemessener Rate (A1223):* Reflexion (Status 2337, vom Grimoire der Reflexion und beim Block vom
    Wasserschild) wiegt mit dem Anteil *r* der magischen Treffer auf dich, die sie in diesem Spiel tatsächlich
    abwehrte; vor dem ersten gemessenen Treffer ist *r* = 0. Sie ist kein angenommener Schutz mehr.
    - *Befund an seinen 18 ACT-Mitschnitten (02.12.–16.12.2026, Umfang 18 von 18):* Fünf Fenster unter Reflexion (vier
      zu 30 s, eines zu 60 s) mit 19 magischen Treffern auf dich; alle 19 landeten mit Schaden: 15 magische
      Auto-Angriffe einer Aktion (50395), die ganz unter stehender Reflexion kamen, dreimal Gesang der Gemarterten
      (Einzelziel, 4,7 s Wirkzeit) und einmal Donnerkeil (1035 LP). Ein fünfter Gesang traf statt deiner deinen
      Begleiter, nicht den Zaubernden. Kein Treffer kam mit Betrag 0, keiner auf den Zaubernden zurück. In allen vier
      Fällen eines Zaubers setzte RSR die Reflexion erst 0,7 bis 1,9 s nach dessen Wirkbeginn, nach Regel 6 (K8)
      gegen den angekündigten Treffer.
    - *Nullvariante im Kampf:* Zählt jeder magische Treffer im Fenster der Reflexion als aufgehoben (Wasserschild
      beim Block), kauft der Laden das Grimoire in Schritt 6 nach seinem Anteil am magischen Schaden, und Regel 6 nimmt
      es gegen einen angekündigten magischen Treffer vor dem Bestien-Verhärtungsmittel; solange Reflexion steht, geht
      kein anderer Schutz. Der angekündigte Zauber landet dann voll, wo Tough Skin 20 % nähme,
      und Wasserschild und Grimoire verdrängen im Laden Teile und Gegenstände, die wirklich schützen.
    - *Regel:* *r* = abgewehrte / (abgewehrte + landende) magische Treffer auf dich, während ein Status steht, dessen
      Wirktext Magie zurückwirft („Reflecting magic back on its caster“); abgewehrt heißt Betrag 0 bei einer Aktion,
      die im selben Kampf schon mit Schaden landete (so wie *Aufgehobene Treffer*; ohne solchen Vergleich zählt der
      Treffer nicht). Die Bewertung zählt einen magischen Treffer im Fenster der Reflexion zu *r* als aufgehoben; der
      Laden wiegt das Grimoire mit *r* × seinem Anteil am magischen Schaden und kauft es nur bei *r* > 0. Regel 6 nimmt
      gegen einen magischen Treffer das Grimoire nur, wenn *r* mindestens die Minderung des besten gehaltenen
      Bestien-Verhärtungsmittels erreicht oder keines gehalten ist; sonst das Verhärtungsmittel. Stehende Reflexion
      sperrt einen anderen Schutz nur unter derselben Bedingung. Ein abgewehrter Treffer geht wie ein aufgehobener in
      Folge und Last; das Herausrechnen der Ausrüstung lässt Reflexion dann aus.
    - *Optionen:* (0) Nullvariante: Folgen unter *Nullvariante im Kampf*. (A) Reflexion fest mit 0: Ein fester Wert ohne Messung, und
      wirkt sie doch gegen eine Angriffsart, die seine Mitschnitte nicht zeigen, bliebe das ungenutzt. (B) Gewählt:
      gemessene Rate, Start 0. (C) Getrennte Raten für Auto-Angriffe und Zauber, für Zauber nur die vor Wirkbeginn
      stehende Reflexion: trennt, was die Mitschnitte offenlassen; sie baut aber auf einem nie beobachteten Abwehrfall
      auf, und für die Entscheidung von Regel 6 – Reflexion erst nach Wirkbeginn – zählt genau der gemessene Fall.
    - *SWOT von B:* Stärke: Kein Schutz zählt, der im Kampf nicht wirkt; der angekündigte Zauber trifft auf Tough
      Skin. Schwäche: Eine Rate über alle magischen Treffer. Wirkt Reflexion nur gegen Zauber, die nach ihr beginnen,
      liegt *r* durch die Auto-Angriffe zu niedrig; Preis: Wasserschild und das vorab gesetzte Grimoire wiegen dann zu
      wenig, also eher mehr Schutz durch andere Mittel, nicht weniger. Chance: Wirkt Reflexion irgendwo, steigt *r*
      von selbst, und Regel 6 nimmt das Grimoire wieder. Bedrohung: Erscheint ein abgewehrter Treffer anders als mit
      Betrag 0 (etwa gar nicht beim Spieler), bleibt *r* bei 0; das ist das Verhalten von A, also der sichere Fall.
    - *Gegenthese:* „Reflexion muss vor dem Wirkbeginn stehen; Regel 6 kommt nur zu spät.“ Nicht widerlegt für Zauber:
      Alle vier gemessenen Zauber begannen vor der Reflexion. Für Regel 6 ändert sie nichts, weil Regel 6 erst auf den
      angekündigten Treffer reagiert, also immer nach Wirkbeginn; dort ist der Fall gemessen und *r* zählt ihn. Für die
      15 Auto-Angriffe ist sie widerlegt: Sie kamen ganz unter stehender Reflexion. Wird ein Zauber unter vorab
      stehender Reflexion abgewehrt, steigt *r* (Chance).
    - *Falsifikation:* Kein Defekt? Widerlegt: 0 von 19 magischen Treffern abgewehrt; ohne gemessene Rate zählt die Bewertung alle. Option
      falsch? Wird ein Treffer nach Wirkbeginn doch abgewehrt, zählt er zu *r*; B passt sich an. Ausgeliefert, und
      nichts ändert sich? Bleibt *r* bei 0, nimmt Regel 6 das Verhärtungsmittel, und der Laden kauft kein Grimoire;
      genau das verlangt der Befund. Messweg: Die Spur „crucible hits:“ nennt am Kampfende „reflect turned … of … magic
      hits“, sobald ein magischer Treffer unter Reflexion gemessen ist; Vorhersage `crucible-reflect-rate-measured`.
  - *Feste Werte (Ausnahmen, A1016):* die Rückfälle 0,28 und 0,21 aus seinen Mitschnitten, bis zehn eigene Blöcke
    gemessen sind; drei ungeblockte Treffer einer Aktion als Vergleich für einen Block; der Takt von 3 s der
    Rehabilitation; der Faktor 2 beim Aufsaugen (der Treffer fällt weg und kommt als LP zurück).
- *SWOT von B:* Stärke: Kauf, Verkauf und Tausch wiegen jede Wirkung; ein Teil ohne Nutzen ist als solches belegt.
  Schwäche: ein Modell je Wirkung. Chance: Der Effekt-Handler sieht jeden Treffer mit Ausgang und Element. Bedrohung:
  Eine schlecht gemessene Rate überschätzt ein Teil; gemildert, weil jede Rate gemessen und nachgesteuert wird und der
  Rückfall belegt ist.
- *Gegenthese:* Eine Zufallswirkung schützt nicht verlässlich vor dem einen tödlichen Treffer. Widerlegt für den
  Vergleich: Ausweichen zählt die Skala ebenso als Erwartung, und der schwerste Kampf trägt die Streuung.
- *Falsifikation, ausgeliefert und nichts ändert sich?* Hält ein Brett kein Wasser, bringt der Wasserschild für sein
  Aufsaugen 0; richtig so, und die Zeile sagt warum. Messweg: Die Ladenzeile nennt je Wirkung ihren Anteil („blocks: …“,
  „absorbs Water at …: … of your damage taken was of it“); die Spur „crucible hits:“ nennt Blockanteil, Blockminderung
  und Elementanteile.

## Vergleich mit Daedalus

Daedalus v0.1.124 (3189316, 17.11.2026, „Crucible Third Degree“: Pläne für den dritten Grad, vor allem auf dem ersten
Brett; Werkzeugquelle, je Punkt an RSRs Code und am Spiel geprüft, 18.11.2026, A885)
- *Begleiter, die ein späterer Kampf braucht, tanken nicht; ein entbehrlicher nimmt die Tankbuster.* RSR führt das als
  Reserve (K11) für die Fälle, in denen ein Begleiter über das Überleben eines späteren Kampfs entscheidet –
  Endkampf-Heiler und den einzigen Unterbrecher – und hat das Zurückhalten der Schwächentreffer mit Grund verworfen
  (*Zähnefletschen und Campsite nach Bedarf*, *Verworfen*). Daedalus' Liste je Kampf ist ein fester Plan für einen Grad
  und ein Brett. *Keine Änderung.*
- *Ein Trank bleibt, wenn eine Campsite folgt; dort nur unter 20 % LP*, mit der Begründung „the camp heals 90%“. Das
  gilt, wenn du allein ruhst (K10, „Campsite, gebaut“, *Mechanik*: auf Brett 1 allein 90 %, mit einem Begleiter je 45 %,
  mit zweien je 30 %); RSRs Rast (K10) rechnet damit. RSR heilt unter seiner Trankschwelle
  („Use HP potions below this HP“), unabhängig von einer folgenden Campsite; die Reserve der Begleiter rechnet die
  Campsite nicht ein (K11, *Reserve für den Endkampf*, „Gegenthese 1 (Campsite)“). Eine feste Schwelle von 20 % stünde
  gegen seine Regel, dass Sicherheit vor dem Vorrat geht. *Keine Änderung.*
- *Grimoire der Unantastbarkeit gegen einen physischen Tankbuster, ein Schutzmittel gegen magischen:* RSR wählt den
  Schutz schon nach der Angriffsart (K8, Regel 6, `CrucibleItemKind.NullifyPhysical` und `ReflectMagic`). *Keine
  Änderung.*
- *Gift der Terrormilbe:* RSR nimmt das Bestien-Gegengift bei Gift sofort (unmittelbare Gefahr, K8), Daedalus erst unter
  60 % LP. Das Antigift-Serum trinkt Daedalus auch vergiftet; sein Wirktext erhöht nur die Resistenz
  („Increases poison resistance by 100%“) und heilt bestehendes Gift nicht. *Keine Änderung.*
- *Der Kampf beginnt erst, wenn der erste Begleiter draußen ist und Borrow gegangen ist.* Daedalus läuft selbst zum
  Gegner; RSR bewegt dich nicht, du eröffnest. *Nicht übertragbar.*
- *Essen vor jedem Lauf, Futter, Weg durch die Gabelungen nach einem Video:* Essen nimmst du selbst; Futter (K14) und
  Weg (K10) rechnet RSR aus den Blättern und den eigenen Messungen, nicht aus einem festen Plan. *Keine Änderung.*
- *Ketten der Instinktfertigkeiten* („a chain is no longer dropped while one half waits for the other“;
  „two intentional combos can't come back to back“): Die zweite Aussage steht nicht im Job-Guide (na,
  „Intentional Combos“, abgerufen 18.11.2026) – unbelegt. Messung und Regel sind eine Frage der Rotation: Konzept 01,
  „Ketten: Rally und Rallying Cheer tragen die Kette weiter“ (A886).
