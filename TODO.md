# TODO — nur offene Arbeit

Je Eintrag: was im Kampf anders wäre, wo es sitzt, der nächste Schritt oder die Auflösungsbedingung, das Konzept.
Begründungen, Messungen und die Geschichte stehen im Konzept und im Archiv (`AUDIT_LOG.md`), nicht hier. Ein
abgeschlossener Punkt verschwindet aus dieser Datei; das Konzept nennt dann den geschlossenen Stand.
Betroffene: **N** Endnutzer · **R** Autoren abgeleiteter Rotationen (öffentliche Schnittstelle von `Engine`, `Configuration` und den Basisklassen der Rotationen) · **U** Upstream-Pflege.

## Reihenfolge

Nach der Wirkung im Kampf: Sicherheit der Gruppe vor Schaden, gewichtet mit der Wahrscheinlichkeit, in seinem Profil
(seine Vorgabe, 17.10.2026: „todo nach wichtigkeit abarbeiten. jeweils im loop bearbeiten").

Vorrang vor allem (sein Auftrag, 05.11.2026): „und jetzt mach endlich beastmaster bei den brettern spielbar. alle damit
zusammenhängende todos haben vorrang. auch die, welche im laufe des researchs hinzukommen. abarbeiten im jeweils
kritischen vollständigen loop." Alles, was den Beastmaster im Crucible betrifft – Defekte, Crucible-Strategien, der
Heiltrank allein, die Kaderwahl zum Leveln, was die Auswertung der Uploads findet –, kommt vor jedem anderen Punkt.
Dazu sein Auftrag vom selben Abend: „generell bei allen kämpfen prüfen ob die rota optimiert werden kann und die
auswahl und das timing der beschwörung" – je Kampf aller fünf Bretter (Gegner, Schwächen, Aktionen aus den Blättern,
BossMod-Module) die Rotation des Beastmasters, die Wahl der Begleiter und den Zeitpunkt ihres Aufrufs im Loop prüfen
(Beispiel seiner Beobachtung: der Raptor gegen Feuer, bevor feueranfällige Gegner da waren; A581).

Danach die technische Schuld, soweit ihre Auflösungsbedingung erfüllt ist; was auf Daten wartet, steht unter „Warten auf Daten oder Fremde“.

Ablauf danach (sein Auftrag, 05.11.2026): „nach abarbeitung der aktuellen todo, alle restlichen todos abarbeiten, dann
konzeptverbesserungen durchgehen, audit, codereview. dann wieder todo abarbeiten. alles in vollständigen loops" – also
der Beastmaster-Vorrang, dann jeder übrige Punkt dieser Liste, dann die Konzepte auf Verbesserungen, ein Audit und ein
Code-Review; was diese finden, kommt wieder hierher und in dieselbe Reihenfolge, jeder Schritt im vollständigen Loop.

## Defekte

### Gruppenminderung der Fernkämpfer vor einem Einzeltreffer · N
Troubadour, Tactician und Shield Samba gehen auch vor einem Einzeltreffer hinaus, der die Einzelabwehr öffnet, und
fehlen dann 90 bis 120 s lang beim nächsten Raidwide. Sein Kriterium für Mittel, die am Raidwide allen und am
Tankbuster nur dem Getroffenen helfen, greift nur bei den Gegner-Debuffs.
Ort: `DefenseSingleAbility` von Barde, Maschinist und Tänzer; `CustomRotation.KeepsEnemyDebuffForRaidwide`.
Nächster Schritt: am Code messen, wann die Einzelabwehr eines Fernkämpfers öffnet; dann die Regel „halten für den
Raidwide, wenn der Getroffene gedeckt ist“ im Loop auf jede Gruppenminderung heben oder die Ausnahme begründen.
Konzept 08, „Gegner-Debuffs am Tankbuster und am Raidwide“.

### Rotmagier: der Stopp verbraucht Dualcast, während ein Mitglied tot ist · N
Läuft Dualcast, liegt ein Mitglied tot und wirkt ein Gegner etwas Stoppenswertes, geht der Sofortzauber nach
Konzept 08 in den Schlaf; die Wiederbelebung wartet dann zwei GCDs. Konzept 11 hält Dualcast für die Wiederbelebung.
Ort: `CustomRotation.StopEnemyCast` (Zeitrechnung unter Dualcast), Wiederbelebung.
Nächster Schritt: am Code messen, was heute geschieht; dann im Loop entscheiden und beide Konzepte auf einen Stand
bringen.
Konzept 08, „Ein gegnerisches Wirken stoppen“; Konzept 11.

### Große Heilwerkzeuge: Serien- und Gefahrenregel hinter einer Beschränkung, die ab Werk aus ist · N
Glockenspiel, Makrokosmos, Panhaima und Seraphenlehre gehen nach Konzept 08 nur mit eingeschalteter Beschränkung auf
Mehrfach-Sammelmarker in eine gelernte Serie und vor einen gefährlichen Treffer; die Beschränkung steht ab Werk aus.
Ort: `MultiHitRestrict` und die Unteroptionen in den vier Heiler-Rotationen.
Nächster Schritt: am Code messen, was ab Werk in eine Serie ohne Zauberleiste geht; dann Voreinstellung oder Bindung an
den Elternschalter im Loop entscheiden.
Konzept 08, „Reaktive Gruppenheilung in eine Trefferserie: Glockenspiel, Makrokosmos, Panhaima, Seraphenlehre“.

### Heilziel: der Spieler selbst vor einem beschossenen Tank · N
Steht der Heiler unbeschossen bei 38 % und der Tank mit dem Boss bei 25 % über der kritischen Linie, heilt RSR zuerst
den Heiler; der Tank wartet einen GCD. Für fremde Heiler bindet Klasse 2 den Vorrang an Beschuss, für den Spieler nicht.
Ort: Rang 2 der Heilzielwahl (`HealthSelfRatio`), `DangerClassTarget`.
Nächster Schritt: am Code messen, ob der Rang so läuft; dann im Loop an Beschuss binden oder den Preis begründen.
Konzept 07, „Die Rangfolge der Zielwahl“.

### Reiryu: Nichtheiler-Hilfe eines Angeleinten und Frist vor der ersten Heilung · N
Ein Beschwörer oder Rotmagier, der selbst Fluch des Drachen trägt, wirkt auf den Ruf der Frist Physick oder Vercure
statt Angriffen und verliert die einzige Erholung, die der Fluch lässt; die Frist ruft schon, bevor die Heiler einen
GCD im Zauber hatten (gemessen einmal in vier Wellen, die Welle endete ohne Hilfe).
Ort: `HealToDefeat.Behind`, Einzelheilflaggen der Nichtheiler.
Nächster Schritt: am Code messen, ob der Träger des Fluchs ausgenommen ist und ab wann die Rate zählt; dann im Loop
Regel und Bilanz (Fluchschaden je Tick gegen Lebensraub, Heilmenge eines Nichtheilers).
Konzept 07, „Heilziele außerhalb der Gruppe: Figuren, die nur Einzelheilung besiegt“.

### Verminderte Heilwirkung: Defizit bei teilweisem Durchlass · N
Kommt bei einem Mitglied nur ein Teil der Heilung an, zählt die Flächenheilung sein Defizit kleiner statt größer; ein
Raidwide auf eine Gruppe mit halbem Durchlass löst die Flächenheilung später aus, obwohl sie mehr Würfe braucht.
Ort: `HealReduction`, `ComputePartyHpStats`, `ComputeForecastAreaStats`.
Nächster Schritt: im Loop die Schranke fassen (zählt nicht, wenn nichts ankommt; zählt ganz, sonst) und an
Kampfverläufen rechnen.
Konzept 07, „Heilung, die nur geschwächt ankommt“.

### Krieger als zweiter Tank: kein Urimpuls auf den eigenen Tankbuster · N
Trägt der Krieger als zweiter Tank einen Tankbuster-Marker oder trifft ein doppelter Tankbuster beide Tanks, fällt
Urimpuls nicht, weil sein Ziel ihn nicht anvisiert, und Urflackern geht an den anderen Tank: Er nimmt seinen eigenen
angekündigten Treffer ohne die kurze Minderung.
Ort: `PlayerIsTargetOnSelf` an Raw Intuition und Bloodwhetting, `BloodwhettingForDefense`.
Nächster Schritt: im Loop prüfen, ob ein bekannter Tankbuster auf ihn (Marker, Wirken, Vorhersage) Urimpuls unabhängig
vom Ziel des Gegners öffnet, und ob der Plan des gemessenen Tankbusters dieselbe Sperre erbt.
Konzept 09, „Krieger: Urimpuls für sich oder Urflackern für andere“.

### Tankwechsel: Zurückholen wartet hart auf die Unverwundbarkeit · N
Sein Wortlaut nennt die bereite Unverwundbarkeit als Vorzug, die Regel verlangt sie: Bei 240 bis 420 s Abklingzeit
bleibt der Gegner mehrere Tankbuster lang beim Co-Tank, und ohne Modul und ohne Geste nimmt der den nächsten mit
Verwundbarkeit. Dazu hält der Wechsel bei bereiter Unverwundbarkeit, obwohl der zweite Treffer unter Verwundbarkeit
nie gemessen ist und der Plan sie deshalb nicht sicher zieht.
Ort: Zurückholen und Bedingung 3 von Geteiltem Leid in der Tank-Basis (Bezeichner in Schritt 3 am Code bestimmen).
Nächster Schritt: im Loop eine Fassung prüfen, die zurückholt, sobald der Co-Tank nach seinem Tankbuster eine
Verwundbarkeit trägt und der Spieler sicher steht, und die Unverwundbarkeit bei getragener Verwundbarkeit zusagt.
Konzept 09, „Tankwechsel nach einem Tankbuster: Geteiltes Leid auf den anderen Tank“.

### Laufende Spontaneität: Sofort-Heilung eines Sterbenden wartet auf die Wiederbelebung · N
Läuft Spontaneität und fällt ein Mitglied in die kritische Klasse, geht die Wiederbelebung vor, auch vor einem
Heil-GCD ohne Wirkzeit, der den Status nicht verbraucht: Der Sterbende wartet einen GCD auf eine Heilung, die den Toten
nichts gekostet hätte.
Ort: `SwiftRaisePending` in `HealSingleGCD` und `HealAreaGCD` der vier Heiler.
Nächster Schritt: am Code lesen, ob Sofort-Heilungen gehalten werden; im Loop die Regel nach Wirkzeit trennen, mit dem
Preis für Heiler ohne Sofort-Heil-GCD.
Konzept 11, „Die Regel“.

### Zustandsfenster schaltet sich mit Escape dauerhaft ab · N
Hat das kleine Fenster mit Auto, Manual und Off den Fokus – nach einem Klick darauf oder weil es gerade erschienen ist –,
schließt es das nächste Escape, etwa zum Abwählen des Ziels. Das Fenster schreibt das als „Show State window“ aus in die
Einstellungen und bleibt nach dem nächsten Start weg. Dasselbe tut die Zurück-Taste des Gamepads.
Ort: `StateControlWindow`, Konstruktor (`RespectCloseHotkey`) und `PreOpenCheck`.
Nächster Schritt: im Loop trennen, was die Einstellung ändern darf – X, `/rotation Control`, Einstellungsfenster – und was
nicht; Escape und Zurück-Taste schließen es dann nicht mehr, und es nimmt beim Erscheinen keinen Fokus.
Konzept 03, „Hilfsfenster“.

## Offene Arbeit

### Positionsbewegung: Höchstweg als Winkel, vier von sechs Schritten ohne Treffer · N
Seine Ausnahme ist das Zittern an der Kante; die Regel erlaubt mit Modul eine Achteldrehung, deren Weg mit dem Abstand
wächst (3,5 y bei 5 y, 7,1 y bei 10 y). Gemessen kamen in sechs Fenstern zwei Schritte an; der Fehlschlag um 4° und der
um 27° in 1,8 s sind unerklärt, und ein Verfehlen im Gehen zählt nicht als Fehlschlag.
Ort: Fenster der Positionsbewegung (Konzept 02, P1 und P6), Selbstkontrolle.
Nächster Schritt: sein Wortlaut in der Kommentierung lesen, den Höchstweg als Strecke fassen, die Spur auf die vier
Fehlschläge auswerten; was über das Zittern hinausgeht, im Loop bis zur Vorlage führen.
Konzept 02, „Positionals: wo stehen, wer bewegt, wann True North“.

### Bewegung über BossMods KI-Einstellungen · N
Mit der nächsten Fassung von BossModReborn gibt es keine Voreinstellungen mehr. Die Bewegung in die Seite bleibt dann aus, und zur Heilung
eines tödlichen Zählers führt BossMod nur mit eingeschalteter KI.
Ort: `PositionalMove`, `DeathCounterMove`, `BossModMove`.
Nächster Schritt: Konzept für den Weg über `AI.SetEnabled` und die befristeten Überschreibungen der KI-Einstellungen
(Bewegungsart, Seite) samt Rückgabe bei Fensterende, Tod und Entladen, dann der Code. Die Schnittstelle liegt auf dem Hauptzweig
von BossModReborn und kann sich vor der Veröffentlichung ändern.
Konzept 03, „Bewegung über BossMods Voreinstellungen“.

### Thin Air vor der Wiederbelebung nach einem anderen oGCD · N
Stirbt jemand, nachdem im laufenden GCD schon ein anderes oGCD fiel (etwa Assize), bleibt Thin Air aus, und Raise kostet 2400 MP. Nach einem Zauber mit
Wirkzeit passt dagegen nur eine Fähigkeit: Geht dort Thin Air vor Swiftcast, kommt die Wiederbelebung später.
Ort: `WHM_Reborn.EmergencyAbility`; Upstream hat die erste Lage in `BeirutaWHM` gelöst (8745ec786).
Nächster Schritt: an den Mitschnitten messen, wie oft beide Lagen vorkommen, dann die Reihenfolge im Loop: Thin Air, wenn Swiftcast danach
noch passt, schon läuft oder auf Abklingzeit ist, oder wenn die MP sonst nicht reichen.
Konzept 11, „Die Regel“.

### BossMods neue Vorhersagen: geteilter Schaden, alle Treffer, Unterbrechungsziele · N
Die nächste Fassung meldet mehr: den nächsten geteilten Treffer, alle vorhergesagten Treffer mit Zeit und Getroffenen, die verbotenen
Blickrichtungen und welcher Gegner zu tanken, zu unterbrechen oder zu betäuben ist. RSR kennt die Getroffenen heute nur beim allerersten
Treffer; ein Tankbuster kurz nach einem Raidwide nennt nicht, wen er trifft.
Ort: `BossModUpdater`, Blickwache, Wahl des Unterbrechungsziels.
Nächster Schritt: je Meldung im Loop prüfen, welche Regel sie verbessert, sobald die Fassung veröffentlicht ist.
Konzept 08, „Die proaktive Schicht hängt fast vollständig an BossModReborn“.

### Pflege auf dem Tank im Pull: Lagen, Whispering Dawn, Addersting, Reserve · N
Die Pflege hängt an „dem Tank“: ohne Tank, mit zwei Tanks und mit NPC-Tank ist nichts gesagt. Whispering Dawn als
Vorab-HoT des Gelehrten ist nicht bewertet, obwohl sein Prüfauftrag die Feen-Fähigkeiten nennt. Die Kostenrechnung der
Erneuerung lässt Addersting und Toxikon II aus. Die Reserve schützt die Wiederbelebung vor der Pflege, nicht vor den
Schadens-GCDs danach; die MP-Schwelle des Gelehrten (2000) liegt unter den Kosten der Wiederbelebung (2400). Eine
Option ist mit einem Wortlaut verworfen, den dieselbe Stelle als eigene Lesart führt.
Ort: Pflege im Pull der Heiler-Rotationen, MP-Reserve.
Nächster Schritt: je Punkt im Loop rechnen und regeln; Herkunft der Schwelle 2000 messen.
Konzept 02, „Pflege auf dem Tank im Pull“ und „Ähnlich, aber abweichend“.

### Flächen-Combo der Tanks ab zwei: Stufen, Regel F4, allein und ohne Haltung · N
Der Preis gegen zwei Gegner ist für Stufe 100 gerechnet; unter Stufe 84 und 94 gelten andere Potenzen, ebenso in der
Lohn-Tabelle (Fell Cleave 580 erst ab 94; darunter lohnt Decimate ab drei). Die Abwägung der festen Zwei rechnet ohne
die Regel für einmal getroffene Gegner, die inzwischen gilt. Allein und ohne Haltung zahlt der Tank den Preis ohne den
Nutzen.
Ort: Flächen-Combo und Lohn-Schwelle der Tank-Rotationen.
Nächster Schritt: Tabellen je Stufenbereich rechnen, die Optionen gegen den Stand mit der Regel neu führen, die zwei
Lagen regeln; am Code lesen, ob der Wirktext der eigenen Stufe gilt.
Konzept 02, „Identisch in allen vier“ und „Ausgaben in der Fläche erst, wo sie mindestens so viel bringen“.

### Fernangriff des Tanks auf einen Gegner am Nicht-Tank: unter 3 y und ohne Aufgabe · N
Paladin, Krieger und Revolverklinge nehmen den Fernangriff nur ab 3 y; der Gegner am Nahkämpfer oder Heiler steht meist
näher, und kein Nahkampf-GCD nimmt ihn als Ziel. Der Fernangriff hat keine Aufgabe nach wirkungslosen Treffern, anders
als die Regel für einmal getroffene Gegner: Bis zu zwölf GCDs gehen auf einen Gegner, der aus einer Mechanik folgt.
Ort: `MeleeRangedAttack`, Regel während der Abklingzeit der Herausforderung.
Nächster Schritt: im Loop für alle vier Tanks gleich regeln, mit Rangfolge zur Regel für einmal getroffene Gegner.
Konzept 02, „Ein Gegner auf einem Nicht-Tank, während Herausforderung abklingt“.

### Searing Light: Platz vor der Beschwörung, Zahl der Demi-GCDs, Burst aus · N
Der Buff fällt im Einschiebeplatz vor der Burst-Beschwörung und läuft über deren GCD ohne Schaden; The Balance zündet
danach. Das Phasenmodell zählt fünf Demi-GCDs je Fenster, der Zyklus daraus füllt 116 statt 120 s, xivanalysis erwartet
sechs: Phasenwerte, Anteile und Restzeit-Tabellen hängen daran. Mit Burst aus zündet der Buff nach dem Text trotzdem
einen GCD später in der Solar-Phase.
Ort: `SMN_Reborn`, `smn_phase_potency.py`, `burstInSolar`.
Nächster Schritt: Demi-GCDs am Mitschnitt zählen, Modell und Tabellen neu rechnen, beide Plätze bilanzieren, die
Zündung für beide Stellungen des Burst-Schalters regeln.
Konzept 12, „Ein Beschwörer: Zündung vor der Burst-Beschwörung“ und „Was eine Phase wert ist“.

### Searing Light allein: 60 s Takt, schnellerer GCD, Schwelle aus Nennwerten · N
Beim einzigen Beschwörer mit 2,50 s GCD bleibt eine lose Ladung dauerhaft in Bahamut und Phoenix statt in Solar. Bei
seinem GCD von 2,35 s kommt der Buff im zweiten und dritten Zyklus 6 und 11 s nach der Beschwörung, also nach dem
ersten Burstschaden, gegen seine Vorgabe ohne Einschränkung. Die Bedingung für den schnelleren GCD vergleicht
Nennwerte, der Bereich knapp unter 60 s Takt ist nicht gerechnet.
Ort: `SolarOutrunsSearingLight`, Zündfenster in `SMN_Reborn`.
Nächster Schritt: die drei Lagen im Loop rechnen (kurzer und langer Kampf), Bedingung am beobachteten Abstand prüfen.
Konzept 12, „Ein Beschwörer: Zündung vor der Burst-Beschwörung“.

### Searing Light in der Gruppe: zweiter Beschwörer, Buff nicht am eigenen Körper, fünf Beschwörer · N
Mit einem zweiten Beschwörer folgt die lose Ladung den Raidbuffs der anderen nicht mehr. War der Beschwörer beim
Einsatz des anderen tot oder außer Reichweite, trägt er den Buff nicht und überschreibt ihn bei allen nahen
Mitgliedern. Bei fünf Beschwörern, voll versetzt, liegt die gebaute Regel 10,8 Punkte unter dem Modellbuch. Der
Gruppennutzen der offenen Regel ist mit gleichmäßigem Schaden der anderen gerechnet.
Ort: Sperre gegen Überschreiben, Phasenbuch, `searing_light_coverage.py`.
Nächster Schritt: je Lage im Loop Bilanz und Regel; die Sperre am Buff naher Gruppenmitglieder prüfen.
Konzept 12, „Mehrere Beschwörer: das Zündfenster“ und „Der Schutz gegen Überschreiben“.

### Searing Light: Tinktur außerhalb von Solar, Stufe 66 bis 69, Titan-Block vor Ifrit · N
Die Tinktur hängt am eigenen Buff mit der Begründung, er liege im Solar-Fenster; hält ein anderer Solar, liegt er in
Bahamut, Phoenix oder einem Primal-Block. Zwischen Stufe 66 und 69 gibt es Searing Light ohne Demi-Bahamut; welche
Beschwörung den Burst trägt, ist nicht geregelt. Der Titan-Block öffnet das Zündfenster immer, auch wo der Ifrit-Block
12,5 s später 780 Potenz mehr trüge.
Ort: Zündfenster und Tinkturregel in `SMN_Reborn`.
Nächster Schritt: je Lage im Loop rechnen und regeln.
Konzept 12, „Der fremde Buff als Buff-Fenster“ und „Mehrere Beschwörer: das Zündfenster“.

### Barriere neben dem Plan des gemessenen Tankbusters: zwei seiner Angaben · N
Seine Klarstellung zur Barriere sagt, beim Tankbuster soll sie kommen; seine Regel für den gemessenen Tankbuster sagt,
es gilt das geringste notwendige Mittel. Der Plan hält die Barriere zurück, wo der Tank ohne sie übersteht: Bei jedem
zweiten gemessenen Treffer gehen bis zu 25 % der Maximalgesundheit an den Heiler. Gemessen sind sechs Treffer aus
Dungeons und Prüfungen.
Ort: Plan des gemessenen Tankbusters, Barriere als Glied.
Nächster Schritt: im Loop an Kampfverläufen (Dungeon, Prüfung, Savage) prüfen, ob eine Fassung beide Angaben trägt;
bleibt ein Preis auf jeder Seite, die Vorlage an ihn fertigstellen.
Konzept 10, „Sachstand“.

### Barriere und Betäubung: die Messung stützt die Prämisse nicht · N
Mit Betäubung unter der Barriere brachen 16 von 25, ohne 23 von 46; die Rückhaltung von Sanctus ruht auf der Annahme,
dass die Betäubung den Bruch verhindert. Die Rückhaltung nennt keine Schranke für die Gefahr: Die Betäubung ist auch
vier Sekunden ohne Schaden für die Gruppe.
Ort: `ShouldHoldHolyForBarrier`, Zeile je Barriere in der Spur.
Nächster Schritt: beide Zählungen nach Größe des Pulls trennen, die Betäubung unter der Barriere in die Zeile schreiben,
die Schranke der Nachbarregel prüfen.
Konzept 10, „Die Gegenrichtung: der Weißmagier hält Sanctus zurück“.

### Barriere im Pull: allein, Preis der sechsten Bedingung, Wartezeiten · N
Seine Vorgabe heißt, die Barriere steht im Pull allein; die Regel lässt sie unter Reflexion, Oblation, Dark Mind und
Dark Missionary fallen. Die sechste Bedingung streicht auch Barrieren, die gebrochen wären, und ausgelaufene, die
Schaden aufgefangen haben; der Abschnitt nennt nur die Differenz zur Nullvariante. Die Wartezeiten des Pull-Zweigs
stehen mit zwei Werten da.
Ort: `StreamWouldBreakBarrier`, Bedingungen des Pull-Zweigs in `DRK_Reborn`.
Nächster Schritt: die harte Fassung mit der Pull-Rückhaltung aus Konzept 09 neu rechnen, den aufgefangenen Anteil der
ausgelaufenen Barrieren messen, eine Zeitangabe je Lage.
Konzept 10, „Die sechs Bedingungen des Pull-Zweigs“ und „Der Ablauf eines Pulls“.

### Sperre für die Barriere: ohne Heiler, Boss mit Begleitern, fremder Träger · N
Die Sperre der Minderungen unter der Barriere ruht darauf, dass die Heilung den Strom trägt; ohne lebenden Heiler fehlt
diese Prämisse. Ein Boss mit drei Begleitern zählt als Gruppenpull und sperrt Reflexion und Dark Missionary vor einem
Raidwide. Liegt die Barriere auf einem anderen Mitglied, sperrt sie Reflexion, obwohl deren Gegner den Träger nicht
schlagen.
Ort: `HoldMitigationForBarrier`.
Nächster Schritt: am Code lesen, was in den drei Lagen gilt; im Loop regeln.
Konzept 10, „Sachstand“.

### Barriere im Countdown: Sperre nach einem einzigen ungebrochenen Ablauf · N
Läuft die Barriere im Countdown einmal ungebrochen ab, kommt sie in dem Gebiet nicht mehr, auch wenn der Pull zu spät
kam oder ein anderer zuerst zog; einen Rückweg gibt es nicht.
Ort: Opener-Regel der Barriere in `DRK_Reborn`.
Nächster Schritt: Fehlversuch nur zählen, wenn der Boss in der Wirkdauer zuschlug; je Gegner merken; Rückweg prüfen.
Konzept 10, „Opener und gespeicherte Stufen“.

### Wiederbelebung hinter der Heilung: Umfang, Abwehr-GCD, spätes Webfenster · N
Der Sachstand sagt, die Wiederbelebung stehe hinter jeder Heilung; bei bereitem Swiftcast gilt das nur für eine Heilung
der kritischen Klasse. Ein Abwehr-GCD mit Wirkzeit vor einem angekündigten Raidwide ist bei anstehender Spontaneität
nicht geregelt. Spontaneität im späten Webfenster nimmt einer späten Heil- oder Abwehrfähigkeit den Platz; der Preis
steht nicht da.
Ort: Wiederbelebungsblock und `EmergencyAbility`.
Nächster Schritt: Umfang am Code lesen, die drei Lagen im Loop regeln, Abgleich mit dem Text von `RaisePlayerFirst`.
Konzept 11, „Die Regel“ und „Die zwei Einhängepunkte“.

### Phönixfeder und Rücklagen: Rezzer ohne Mana, Manarücklage ohne Maß, Swiftcast allein · N
Die Feder wartet, solange ein Rezzer lebt, auch wenn er mit 2 255 MP aufgestanden ist und nicht wiederbeleben kann.
Die Manarücklage hält Schadenszauber immer zurück, ohne Maß für die Wahrscheinlichkeit einer Wiederbelebung. Die
Swiftcast-Rücklage nennt keine Gruppenbedingung: Allein verzichtet ein Rotmagier oder Beschwörer auf Swiftcast für
niemanden.
Ort: `AnyLivingRaiser`, Manarücklage, `SwiftcastKeptForRaise`.
Nächster Schritt: je Rücklage im Loop das Maß bestimmen und die Lage allein regeln.
Konzept 11, „Die Phönixfeder“, „Das Mana für die Wiederbelebung“ und „Zustand von Spontaneität“.

### Wiederbelebung: fremder Wirker, Schalter für Schaden, Rotmagier ohne die Einstellung · N
Bei laufendem Swiftcast nimmt RSR einen Toten, den ein anderer schon hart wiederbelebt, auch wenn daneben ein
unversorgter liegt. `PreventRaising` und `SBRaise` halten die Wiederbelebung für Schaden zurück und stehen in keinem
Konzept. Mit „Raise with Swiftcast or Dualcast“ aus belebt der Rotmagier fast nie wieder; der Text verspricht es.
Ort: `GetDeathTarget`, `RDM_Reborn`, `SMN_Reborn`.
Nächster Schritt: Voreinstellungen und Verhalten am Code lesen, gegen seine Vorgabe zu Swiftcast halten, im Loop regeln.
Konzept 11, „Zeitlicher Ablauf: Wirken, Landen, Annehmen“ und „Zustand von Spontaneität“.

### Schutz nach der Wiederbelebung: Rate je Schutzzeit, neuere Spuren · N
Die Rate unangekündigter Treffer (7 von 208) zählt Fenster mit, in denen der Schutz vorzeitig endete; je vollem Fenster
sind es 7 von 79. Die Spuren seit dem späten Webfenster sind auf die Zeilen der Wiederbelebung und des Schutzes nicht
ausgewertet.
Ort: Auswertung der Mitschnitte und Spuren.
Nächster Schritt: Rate auf die beobachtete Schutzzeit beziehen, die Spuren auswerten, Bilanz der Regel danach prüfen.
Konzept 11, „Nach der eigenen Wiederbelebung“.

### Pull-Linie: 30 % gegen 20 % nicht geprüft · N
Die Tabelle der Linien nennt über vier Fälle 14,0 Tote je 100 Läufe bei 20 % und 18,6 bei 30 %; der Vergleich ist nicht
gepaart gerechnet, und zwei Vergleiche der ausgeschlossenen Optionen sowie die Boss-Tabelle stammen aus älteren
Modellständen. Im Kampf entscheidet die Linie, wie tief der Tank im Pull fällt, bevor die große Minderung geht.
Ort: `tank_pull_defense_model.py`, Option „Health your mitigation waits for“.
Nächster Schritt: gepaart mit denselben Zufallsfolgen rechnen, Voreinstellung nach dem Ergebnis, alle Tabellen des
Abschnitts aus einem Stand.
Konzept 09, „Die Abwehr im Pull“ und „Ohne Heiler: der Tank“.

### Holmgang ohne Heiler und die zwei Maßstäbe der Totenerweckung · N
Holmgang hält den Tankbuster nicht ab, die Rückhaltung der Minderung unter ihm ist nur für Heiligen Boden und
Meteoritenfall begründet. Totenerweckung zählt an einer Stelle als Deckung bei gesicherter Heilmenge, an einer anderen
als sicherer Tod. Die Heilsumme von Walking Dead misst der Netto-Verlauf der LP, nicht die Summe der Heilungen; die
Reichweite prüft Hard Slash, nicht Unmend; ein handlungsunfähiger Träger löst in Phase 2 nichts aus.
Ort: Plan des gemessenen Tankbusters, `InDeathTriggerWindow`, Living-Dead-Rückhaltung.
Nächster Schritt: je Unverwundbarkeit im Loop festlegen, was unter ihr zurückgehalten wird, und die Heilsumme am
Ereignis prüfen.
Konzept 09, „Gemessener Tankbuster: das geringste Mittel“ und „Schutzmechaniken mit Auslöser und die Heilung“.

### Plan und Pull-Abwehr: Stellungen der Schalter, Stufensynchronisation, Bilanz · N
Nicht beschrieben ist, was mit „Hold mitigation in a pull until your health needs it“ aus gilt, was mit „Spend only“
aus und Unverwundbarkeit an geschieht (sie fiele, wo die Staffel genügt), und was ein Tank unter der Stufe seiner
kurzen Minderung im Pull drückt. Die Schwelle der Zeit bis zum Tod macht die Unverwundbarkeit nicht verfügbar und führt
in den Zustand ohne Rückhaltung. Dem gemessenen Tankbuster fehlt die Bilanz für einen zu niedrig gespeicherten Wert,
der Triage der Preis des Heiler-Vorrangs.
Ort: `BigMitigationHeldInPull`, `InvulnerabilityReadyBy`, Zustände Z1 bis Z4 des Plans.
Nächster Schritt: jede Stellung am Code lesen, im Konzept führen, Lücken im Loop schließen.
Konzept 09, „Gemessener Tankbuster: das geringste Mittel“ und „Die Abwehr im Pull“.

### Negativliste der Marker: Nutzen aus der Erhebung nicht ausgewertet · N
Von 460 Tankbustermarkern blieben 39 ohne Treffer; ob einer davon von einem Pfad stammt, dem bei diesem Boss nie ein
Treffer folgt, ist nicht ausgezählt. Nur dann spart die Liste eine Abwehr; sonst trägt sie allein das Risiko eines
gelisteten echten Tankbusters.
Ort: `DataCenter.TankbusterMarkerKey`, Auswertung der Mitschnitte.
Nächster Schritt: die 39 je Gebiet, Boss und Pfad auszählen und danach über die Liste im Loop urteilen.
Konzept 09, „Tankbuster-Marker: Erkennung und Negativliste“.

### Hilfe der Tanks für andere: Herz des Korunds ab Werk, Intervention, Oblation · N
Das Herz des Korunds für ein Mitglied der kritischen Klasse läuft nur unter einer Wahl, die ab Werk nicht steht; der
Paladin hilft nur einem anderen Tank, die drei anderen Tanks jedem Ziel eines Tankbusters; Oblation ist als Hilfe
ausgeschlossen, auch wo The Blackest Night nicht geht. Im Kampf bleibt ein Mitglied bei 12 % oder ein markierter
Schadensausteiler ohne die Hilfe, die bereitliegt.
Ort: `GNB_Reborn`, `PLD_Reborn`, `DRK_Reborn`, Hilfe für das Ziel eines Tankbusters.
Nächster Schritt: je Fall im Loop Voreinstellung, Text der Option und Regel prüfen.
Konzept 09, „Hilfe für das Ziel eines Tankbusters“.

### Große Minderung zuerst: nur mit Vorhersage, und die Zusatzwirkung der ersten vier Sekunden · N
Ohne BossModReborn-Vorhersage steht bei Marker oder gelistetem Wirken die kurze Minderung vor der großen; fällt sie
früher als vier Sekunden vor dem Treffer, liegt ihre Zusatzwirkung beim Treffer nicht mehr. Die Sperre der Minderung im
letzten GCD von Holmgang nennt die reaktiven Pfade und die drei anderen Tanks nicht; welche Zusatzwirkungen die Tabelle
der Abwehr zählt, steht nicht da.
Ort: Reihenfolge der Einzelabwehr in den vier Tank-Rotationen, Fenster der Wirk-Erkennung.
Nächster Schritt: im Loop die Reihenfolge für jeden bekannten Tankbuster ohne Messung fassen.
Konzept 09, „Einzelabwehr und Gruppenwerkzeug aller Tanks ohne Messung“ und „Krieger: die übrige Abwehr“.

### Gemeldeter tödlicher Treffer: Wirkung der Unverwundbarkeit unbelegt, Lage ohne sie · N
Dass Heiliger Boden und Meteoritenfall einen schon gemeldeten Treffer abfangen, steht als Tatsache da und ist nach
demselben Konzept unbelegt; Meteoritenfall halbiert dabei die LP. Ist die Unverwundbarkeit nicht bereit oder nicht
gelernt, nennt die Regel kein Mittel, obwohl eine sofortige eigene Heilung in der gemessenen Wartezeit landen kann.
Ort: Regel des gemeldeten Treffers in der Tank-Basis (Bezeichner in Schritt 3 am Code bestimmen).
Nächster Schritt: Annahme je Job mit Nachsteuerung und Vorhersage führen; die Lage ohne Unverwundbarkeit im Loop regeln.
Konzept 09, „Ein gemeldeter Treffer, der tötet“.

### Abschütteln im Pull und Waffengang in der Abwechslung · N
Läuft Verdammnis oder Urimpuls, weil der Verlauf eines Pulls sie brauchte, nimmt Abschütteln an einem Flächenzauber im
Rudel sie dem Krieger; nur der Tankbuster hält es. Waffengang zählt in der Abwechslung der Gruppenwerkzeuge mit der
Dauer aus dem Wirktext, obwohl seine Wirkung mit der nächsten Aktion endet: Reflexion wartet dann auf nichts.
Ort: `WAR_Reborn` (Abschütteln), `TankAreaDefenseStretched`.
Nächster Schritt: am Code lesen, was gilt, und beide Lagen im Loop regeln.
Konzept 09, „Krieger: die übrige Abwehr“ und „Reflexion und Gruppenwerkzeug wechseln sich über eine Folge von Raidwides ab“.

### Tankwechsel: Maß für die Gefahr des Co-Tanks, zwei Haltungen, Allianz, Helfer, Tod · N
Der Co-Tank wird Sekunden vor seiner Minderung gegen den ungeminderten Treffer gemessen (unnötige Übernahme); das
LP-Kriterium des eigenen Wechsels ist direkt nach jedem größeren Tankbuster erfüllt; nach dem Wechsel kann der Gegner
durch eigenen Schaden zurückspringen; im Allianzraid bleiben beide Seiten still; wirkt ein Helfer den Tankbuster, hält
Geteiltes Leid; Tod eines der beiden während eines offenen Wechsels ist nicht geregelt.
Ort: Regeln des Tankwechsels in der Tank-Basis, „Die andere Seite“.
Nächster Schritt: je Lage im Loop Preis und Regel bestimmen, die Begründung der Voreinstellung an den Lagen führen, in
denen die Regel wirkt.
Konzept 09, „Tankwechsel nach einem Tankbuster: Geteiltes Leid auf den anderen Tank“.

### Reiryu: Benediction, Leichtgruppe, Selbstkorrektur ohne Rückweg · N
Benediction bleibt zurück, obwohl ein Heiler allein die Frist nur knapp hält; der Rang der Figuren vor Klasse 2 ist nur
für acht Mitglieder mit zweitem Heiler bilanziert; eine einzige Heilung mit 0 LP nimmt die Art für das Gebiet heraus.
Ort: Heilziele außerhalb der Gruppe (`HealToDefeat`).
Nächster Schritt: je Punkt im Loop: stärkstes Einzelmittel unter „hinten“, Bilanz für die Leichtgruppe, Bedingung der
Selbstkorrektur.
Konzept 07, „Heilziele außerhalb der Gruppe: Figuren, die nur Einzelheilung besiegt“.

### Kein Heilziel: Schutz für ein Mitglied ohne Heilwirkung · N
Ein Mitglied, bei dem keine Heilung ankommt, fällt aus der Heilzielwahl; der Abschnitt sagt nicht, über welchen Weg es
vor dem nächsten Treffer Schild oder Minderung bekommt.
Ort: `HealReduction.HealingDoesNothing`, Schilde der Heilkette.
Nächster Schritt: am Code messen, ob Schilde über die Heilzielwahl laufen; Regel nach „Das Mittel richtet sich nach
der Gefahr“.
Konzept 07, „Heilung, die nur geschwächt ankommt“.

### Reinigung: Amnesia und Kontrollverlust außerhalb des Tanks · N
Ein Tank unter Amnesia drückt keine Minderung und wartet hinter jeder Heilung; ein Schadensausteiler im Deep Freeze
wartet ebenso, obwohl ihn der nächste Treffer voll trifft; für Zustände außerhalb der Liste ist die Tankregel offen.
Ort: Erkennung des Kontrollverlusts am Wirktext, Rangfolge der Reinigung.
Nächster Schritt: Regel nach dem Zweck fassen (Zustand nimmt Aktionen oder Bewegung, während etwas trifft), je Rolle
bilanzieren.
Konzept 07, „Reinigung oder Heilung“.

### Reinigung gegen Gruppen-HoT: Schwelle ab zwei Trägern · N
Bei zwei oder drei Trägern eines Schadens über Zeit wählt die Regel den Gruppen-HoT; zwei Esuna nehmen den Schaden für
weniger MP ganz.
Ort: „Wann der Gruppen-HoT des Jobs die Reinigung ersetzt“.
Nächster Schritt: Umschlagpunkt aus Trägerzahl, Restzeit und HoT-Dauer je Heiler rechnen.
Konzept 07, „Reinigung oder Heilung“.

### Fremder Stern kurz vor dem Platzen: Warten bei Heilern ohne Lilien · N
Platzt der Stern eines anderen Astrologen binnen eines GCD, kostet die eigene Flächenheilung Astrologe, Gelehrten und
Weisen einen Schadens-GCD ohne Nutzen; gemessen ist nur der Weißmagier.
Ort: Regel der eigenen Flächenheilung neben fremdem Stern.
Nächster Schritt: an Mitschnitten mit diesen Jobs messen; im Loop entscheiden.
Konzept 07, „Eigene Flächenheilung neben Irdischem Stern oder Makrokosmos eines anderen“.

### Letzter Ausweg und HoT-Regel: Verhängnis, unangekündigter Schaden, Untergrenze je Gebiet · N
Ein Mitglied unter Verhängnis, das nur volle Gesundheit löst, zeigt keine der Gefahren, die die Vollheilung freigeben;
der Halt der Vollheilung liest den größten unangekündigten Schaden im Gebiet nicht, den die HoT-Regel liest; deren
Untergrenze gilt je Gebiet und trägt nicht vom Rudel zum Boss.
Ort: `LastResortDeficit`, `DoomNeedHealing`, Untergrenze der HoT-Regel.
Nächster Schritt: alle drei Lagen am Code messen, dann je Lage im Loop entscheiden.
Konzept 07, „Der letzte Ausweg“ und „Ohne Gefahr trägt der HoT“.

### Heilung außerhalb des Kampfes: Regeneration abgestellt · N
Unter einem Status, der die Regeneration abstellt (Auto-heal Penalty, Status 1097), bleibt ein Mitglied zwischen zwei
Kämpfen auf dem Stand des letzten; Gelehrter und Weiser heilen dort nach der Regel gar nicht.
Ort: `BasicCheck`, Sperre der Heilung außerhalb des Kampfes, ihre Ausnahmen.
Nächster Schritt: nachsehen, in welchen Inhalten der Status vorkommt und ob der Code ihn kennt; die Ausnahme allgemein
fassen (wo die Regeneration nicht läuft, gilt die Sperre nicht).
Konzept 07, „Heilung außerhalb des Kampfes“.

### Klasse 2 vor einem tieferen Mitglied der Klasse 3 · N
Ein beschossener Tank bei 44 % bekommt die Heilung vor einem Schadensausteiler bei 20 %, den die Vorausschau über der
kritischen Linie sieht; ein beschossener Schadensausteiler mit der Aggro steht nie in Klasse 2.
Ort: `DangerClassTarget`, Klassen 2 und 3.
Nächster Schritt: im Loop an Kampfverläufen prüfen (angekündigter Flächenschaden, Gruppe ohne Tank), ob Klasse 2 den
Beschossenen jeder Rolle aufnimmt oder die Punkte-Ordnung über beide Klassen reicht.
Konzept 07, „Gefährdungsklassen statt einer Kette von Kurzschlüssen“.

### Kritische Klasse während eines laufenden Zaubers · N
Fällt ein Mitglied in die kritische Klasse, während der Heiler einen Schadenszauber oder eine Heilung auf ein anderes
Mitglied wirkt, wartet die Notfallheilung bis zum Zauberende; der Abbruch ist nur pauschal verworfen.
Ort: Notfallheilung im Fähigkeitenpfad.
Nächster Schritt: den Abbruch je Art des laufenden Zaubers abwägen (Restwirkzeit gegen Restzeit des Mitglieds), als
tragende Annahme mit Vorhersage führen.
Konzept 07, „Die Notfallheilung zwischen zwei Zaubern“.

### Weiser: Addersgall an der Kappe außerhalb des Kampfes · N
Mit drei Stapeln verfällt außerhalb des Kampfes jede weitere Ladung, während Druochole oder Kerachole warten.
Ort: Sperre der Heilung außerhalb des Kampfes.
Nächster Schritt: im Loop abwägen (Preis: bis zu ein Stapel weniger, wenn der Pull in unter 20 s kommt).
Konzept 07, „Heilung außerhalb des Kampfes“.

### Pull-Pflege mit Barriere außerhalb des Kampfes: Konzept 02 gegen die Sperre · N
Läuft der Tank in das erste Rudel, trägt er nach Konzept 02 die Barriere des Weisen beim ersten Treffer, nach
Konzept 07 kommt sie einen GCD nach Kampfbeginn.
Ort: `TryPullUpkeepOnTank`, `BasicCheck`.
Nächster Schritt: am Code messen, welche Stelle läuft; dann eine Stelle als Ausnahme der anderen führen, für alle vier
Heiler gleich.
Konzept 07, „Heilung außerhalb des Kampfes“; Konzept 02, „Eine Regel für alle Heiler“.

### Fläche statt Einzelheilung: ohne Wirkung bei Gelehrtem und Weisem · N
Drei Mitglieder unter der Schwelle bekommen bei beiden Barriereheilern weiter drei Einzelheilungen in drei GCDs; die
Überheilung der Regel (2 bis 12 Punkte) ist nicht gegen seine Vorgabe zur Überheilung bilanziert.
Ort: `HealAreaGCD`, Regel der Fläche statt der Einzelheilung.
Nächster Schritt: Lage für Gelehrten und Weisen abwägen (Barriere als verhinderter Schaden), Überheilung bilanzieren.
Konzept 07, „Die Fläche statt der Einzelheilung, wo sie mehr heilt“.

### Astrologe in Bewegung: Aspected Benefic wartet auf den Tickplan · N
Läuft der Astrologe, und ein Mitglied mit laufendem Aspected Benefic fällt unter die Schwelle, kommt die Sofortheilung
(250) erst nach dessen letztem Tick, rund 2 s später; Benefic II geht im Lauf nicht.
Ort: `DotPlanner.HealDue`, `HealSingleGCD` des Astrologen.
Nächster Schritt: im Loop prüfen, ob die Sofortheilung im Lauf unter der Schwelle den Tickplan übergeht; Bilanz gegen
den verlorenen Tick.
Konzept 07, „Ein laufender HoT senkt die Heilschwellen“.

### Bodenflächen in Bewegung: ab Werk aus, ohne Trennung von Ausweichen und Weiterziehen · N
Asylum im Flächenpfad, Glockenspiel und Earthly Star warten ab Werk, bis der Heiler steht, auch wenn er im Bosskampf nur
ausweicht und die Gruppe im Raum bleibt.
Ort: „Use them while moving“ und die Aufrufe der Bodenflächen.
Nächster Schritt: im Loop prüfen, ob „die Gegner bleiben stehen“ (`DamageAreaSettled`) den Schalter für diese Aufrufe
ersetzt; Bilanz beider Stellungen.
Konzept 07, „Bodenflächen dort, wo die Gruppe steht“ (In Bewegung).

### Nach der Wiederbelebung: jede frühe Aktion zählt als selbst verschuldet · N
Ein Wiederbelebter, der den Schutz mit einer Heilung oder einer Wiederbelebung beendet und im ursprünglichen Fenster
getroffen wird, bekommt keine Vollheilung; sein Wortlaut nimmt nur den frühen Angriff aus.
Ort: Regel „Nach der Wiederbelebung“ im letzten Ausweg.
Nächster Schritt: am Code messen, was den Schutz als früh beendet zählt; im Loop auf Angriffe begrenzen oder den Preis
tragen. Dazu Konzept 11 (RSR heilt und belebt selbst unter dem Schutz).
Konzept 07, „Der letzte Ausweg“ (Nach der Wiederbelebung).

### Ein einzelner Treffer ist noch kein Fall: gilt nicht in PvP · N
In PvP gehen Heil-GCDs weiter auf einen einzelnen leichten Treffer; der Grund der Ausnahme ist „nicht gemessen“, kein
technischer.
Ort: Gründe der Vorausschau (R12).
Nächster Schritt: an PvP-Kämpfen messen oder mit benanntem Preis freigeben; Konzept 25 nachziehen.
Konzept 08, „Der Verbraucher: vorausberechnete Gesundheit statt zweiter Mechanismus“.

### Einschub nach dem Sanctus: Deckungstabelle folgt nicht aus den gemessenen Sätzen · N
Nach den vier gemessenen Sätzen zur Betäubung deckt die ungestreckte Folge in einer Nachrechnung nicht weniger als die
mit Einschub; dann kostete der Einschub je Kette einen Sanctus ohne Gewinn.
Ort: `stun_coverage.py`, Regel des Einschubs (Weißmagier).
Nächster Schritt: das Skript gegen die vier Sätze halten (Treffer vor der Landung, Ende der Kette), Tabelle neu rechnen,
dann die Regel im Loop beurteilen.
Konzept 08, „Ein einziger Einschub genügt“.

### Heilmodell: zwei Ausgangswerte für dieselbe Lage · N
Die Tabellen der Vorausschau führen für den heutigen Stand derselben Lage 1,3 und 5,1 Tote je 100 Kämpfe; mindestens eine
der Entscheidungen (Konstanten, volle Proben, Gründe, Vorlauf) ruht auf einem anderen Modellstand.
Ort: `heal_policy_model.py`.
Nächster Schritt: alle Tabellen am selben Stand neu rechnen, Stand je Tabelle nennen, die vier Entscheidungen daran
halten.
Konzept 08, „Der Verbraucher: vorausberechnete Gesundheit statt zweiter Mechanismus“.

### Vorausschau: Text der Einstellung gegen Regel, Linie und GCD-Vorlauf · N
„While HP holds steady, nothing changes“ gilt nach einem mittleren Treffer nicht; die Linie der Gründe hängt an der
Schwelle der Einzelzauber, auch für Fähigkeiten mit höherer Schwelle; der GCD-Vorlauf liest einen vollen GCD weiter, als
der Text sagt.
Ort: `HealAheadOfDamage`, Gründe der Vorausschau, Vorlauf.
Nächster Schritt: je Punkt im Loop Text oder Regel angleichen; die Linie für abweichende Schwellen durchspielen.
Konzept 08, „Der Verbraucher: vorausberechnete Gesundheit statt zweiter Mechanismus“.

### Sanctus wartet unter Verlangsamung: Bilanz und der Deckel in seiner Konfiguration · N
Die Rechnung, die das Warten für Reflexion verwirft, ist für die Verlangsamung nicht geführt; mit dem gespeicherten
Deckel von 300 greift das Warten bei ihm ab vier Gegnern praktisch nie.
Ort: `HoldHolyMaxHostileOutput`, Rückhaltung des Sanctus.
Nächster Schritt: Bilanz mit denselben Größen rechnen; danach Vorlage an ihn (seine Vorgabe gegen seinen gespeicherten
Wert), mit Kampfbeispiel.
Konzept 08, „Die Aussetzregeln des Sanctus (Weißmagier)“.

### Heiler: welche Flächenbarriere vor welchem Treffer · N
Weiser, Gelehrter und Weißmagier halten Flächenbarrieren verschiedener Größe; vor einem Treffer geht eine oder gehen alle,
nie die nach seiner Größe passende.
Ort: Flächenabwehr der Heiler-Rotationen, `AreaDefenseStretched`.
Nächster Schritt: an den gemessenen Raidwides rechnen, ob eine Auswahl nach Treffergröße mehr verhindert; dazu Steadfast
Stance in Kreszentia.
Konzept 08, „Die Antwort auf einen eingehenden Treffer“.

### Schranke der Einzelabwehr liest den gemessenen Tankbuster nicht · N
Nach einem Göttlichen Segen bleibt Wasserschleier gehalten, bis der Tank in der kritischen Klasse steht, auch wenn ein
gemessener Tankbuster ihn dorthin brächte; die Flächenabwehr weicht in derselben Lage.
Ort: Schranke der Rückhaltungen in der Einzelabwehr.
Nächster Schritt: am Code messen, ob die vorausgerechnete Gesundheit den gemessenen Tankbuster schon trägt; sonst im
Loop erweitern oder den Preis rechnen.
Konzept 08, „Warum die Schranke so misst“.

### Ohne Heiler: Begleitgruppe, zurückgekehrter Heiler, Rückhaltung für Schaden · N
Mit „Heal and raise party NPCs“ aus gibt der Tank neben lebendem NPC-Heiler seine Staffel auf; ein Heiler, der im
Kampf am Startpunkt steht, zählt als lebend, ohne zu heilen; ob eine Rückhaltung für Schaden ohne Heiler weiter hält,
steht nicht fest.
Ort: `DataCenter.AnyLivingHealer`, `HoldSingleDefenseForDamage`.
Nächster Schritt: alle drei Lagen am Code messen, dann im Loop entscheiden.
Konzept 08, „Ohne Heiler: den eigenen Tod hinauszögern“.

### Vorausheilung ohne Wirkung auf die Gefahr · N
Vor einem Treffer ab 85 % heilt RSR ein Mitglied, das auch voll in der kritischen Klasse landet, und nimmt damit den
ersten Einschub vor der Minderung; ein Mitglied bei 99 % löst aus.
Ort: `DataCenter.AnnouncedHitCallsForHealFirst`.
Nächster Schritt: Bedingung „volle Gesundheit übersteht den Treffer über der Linie“ und ein Mindestmaß im Loop prüfen.
Konzept 08, „Heilung vor dem angekündigten Treffer“.

### Glockenspiel: zweiter Druck, während Treffer der Serie ausstehen · N
Steht die Gruppe nach der ersten Auslösung unter der Flächenschwelle, tauscht der zweite Druck die übrigen Stapel zu je
400 gegen je 200, obwohl die Serie weiterläuft.
Ort: zweiter Druck auf dem Weg der Flächenheilung (Weißmagier).
Nächster Schritt: an den Spuren zählen, wie oft der Druck in eine laufende Serie fiel; Bedingung „keine Auslösung steht
aus“ im Loop prüfen.
Konzept 08, „Reaktive Gruppenheilung in eine Trefferserie: Glockenspiel, Makrokosmos, Panhaima, Seraphenlehre“.

### HP-Trank vor jedem Tankbuster · N
Mit „Use HP potions“ an trinkt der Notfallzweig vor jedem Tankbuster, der den Spieler erreicht, sobald die Heilmenge
fehlt, gleich wie groß der Treffer ist; der Trank sperrt Tinktur und Phönixfeder für seine Abklingzeit.
Ort: `CustomRotation.UseHpPotion`, Notfallzweig.
Nächster Schritt: Bedingung an den gemessenen Tankbuster im Loop prüfen, Bilanz mit der Sperre rechnen.
Konzept 08, „HP-Trank im Notfall“.

### Trefferserie zählt nur mit Treffer auf den Heiler · N
Eine Serie, die die Gruppe trifft und den Heiler nicht, lernt RSR nicht; Makrokosmos, Panhaima und Seraphenlehre bleiben
dort liegen, obwohl sie den Treffer auf den Heiler nicht brauchen.
Ort: `HitSeries`, `CustomRotation.HitSeriesHitsLeft`.
Nächster Schritt: am Code messen, wie die Serie für die drei Heiler zählt; Zählung an der Gruppe im Loop prüfen.
Konzept 08, „Reaktive Gruppenheilung in eine Trefferserie: Glockenspiel, Makrokosmos, Panhaima, Seraphenlehre“.

### Stopp eines gegnerischen Wirkens: Bilanz ohne Erfolgsquote · N
Die Regel stellt den Schlaf vor eine fällige Heilung und zählt eine verlassbare Fläche wie einen sicheren Treffer; wie
oft ein Schlaf ein Wirken nach dem strengen Maß gestoppt hat, steht nicht im Konzept. Scheitert er, kam die Heilung einen
GCD später.
Ort: `CustomRotation.StopEnemyCast`, `SleepInterruptWatch`.
Nächster Schritt: aus allen Mitschnitten und Spuren Versuche, Abbrüche, Widerstände und zu späte Schlafe zählen; daran
im Loop den Vorrang vor der Heilung und die verlassbare Fläche entscheiden.
Konzept 08, „Ein gegnerisches Wirken stoppen“.

### Unterbrechung außerhalb ihrer Grenzen: Fernkämpfer und Zwischenruf · N
Ein unterbrechbarer Kegel auf die Gruppe wird vom Barden mit bereitem Haarscharfem Schuss nicht unterbrochen, vom Tank
mit Tiefschlag statt Zwischenruf beantwortet (wirkungslos gegen betäubungsimmune Gegner); Heiler, Magier und Nahkämpfer
stoppen dasselbe Wirken.
Ort: `ObjectHelper.CanInterrupt` (mindestens 2 s, kein Kegel, kein Ring, keine Fläche unter 8 y).
Nächster Schritt: Herkunft und Grund der Grenzen erheben; im Loop entscheiden, ob sie für echte Unterbrecher fallen, wo
das Wirken stoppenswert ist.
Konzept 08, „Ein gegnerisches Wirken stoppen“; Konzept 03, „Unterbrechen, Betäuben, Provozieren: welcher Gegner“.

### Gruppenminderung in eine gelernte Trefferreihe ohne Wirkbalken · N
Neun Reihen ohne Wirkbalken nahmen nach dem ersten Treffer zusammen 28 bis 36 %; die Gruppenminderung bleibt dort
aus. Eine Serie derselben Größe mit Wirkbalken bekäme sie nach der Größenregel.
Ort: `HitSeries`, Flächenabwehr.
Nächster Schritt: je Reihe Abstand der Treffer und nächsten Raidwide in der Abklingzeit erheben; dann im Loop
entscheiden, ob der Rest einer laufenden gelernten Reihe die Flächenabwehr nach derselben Größenregel öffnet.
Konzept 08, „Die eigene Messung ersetzt BossModReborn dort, wo sie es kann“.

## Technische Schuld

Ohne Wirkung im Kampf oder bewusst eingegangen; je Kosten und Auflösungsbedingung.

### Fristen im Kampf laufen nach der Ortszeit des Rechners · N, U
Beide, Upstream und Fork, messen Dauern mit `DateTime.Now`. Stellt Windows im Herbst um 3 Uhr zurück, während du kämpfst,
gelten Sperren und „gerade benutzt“ bis zu einer Stunde zu lange. *Kosten der Behebung:* jede Stelle zugleich umstellen
und die alte Form im Build sperren – eine übersehene Mischung wäre ganzjährig um ein bis zwei Stunden falsch –, dazu jede
Stelle in Upstreams Dateien, die jeder Merge wieder berührt. *Auflösung:* wenn Upstream seine Stellen umstellt (begonnen
mit 5c0ae7580), im selben Zug alle des Forks. *Konzept:* 24.

### Searing-Light-Abdeckungsmodell bildet die Phasenbuchung von Hand nach · R
*Kosten:* Ändert sich die Buchung in `UpdateSearingPhaseBook`, `AllSearingPhasesHeld` oder `BurstPhaseHeldByAnother`,
rechnet `searing_light_coverage.py` weiter die alte Regel, und Konzept 12 argumentiert mit ihren Zahlen. *Auflösung:*
jede solche Änderung trägt im selben Commit die Anpassung der Modi in `PLUGIN_MODES`, vor allem `plugin_narrow`, den die
Spalte „plugin" rechnet. *Konzept:* 12.

### Die Minderungsbilanz kennt zwei Schadensarten, die Datenquelle mehr · N, R
`GetCurrentMitigationPercent` rechnet „kein Cast", breath und sound als physisch; einziger Leser ist die Debug-Anzeige.
`IsPhysicalDamageIncoming` hat keinen Kampfleser. *Auflösung:* ein Verbraucher im Kampf; dann „unbekannt" eigens führen.
*Konzept:* 08.

### Die Aquapolis fehlt in der Zielpriorisierung der Schatzkarten-Dungeons · N, U
Upstreams Liste der Gegner, die nach einer Weile verschwinden (`TimedTreasureMobs`), nennt keinen aus der Aquapolis; die nummerierten Gegner gehen dort wie überall zuerst. Außerhalb seines Profils. *Auflösung:* die Vorrang-Gegner aus
den Spieldaten des Gebiets; im selben Zug die Flächenprüfung von `KillOrder` für die nummerierten Gegner nutzen, damit
keine Fläche einen späteren vor dem früheren fällt. *Konzept:* 03, „Inhalt eines Gebiets".

### Doppelte Zustandswahl in den Zustandskommandos · N
`AdjustStateType` und die fünf `Cycle*`-Methoden lösen dieselbe Aufgabe; `DTRAllAuto` mit `ToggleAuto` kollabiert auf
zwei Zustände. *Auflösung:* erst mit Laufzeitbeobachtung des Zustandsautomaten; `DTRType` und `CycleType` sind
Ordinalvertrag. *Konzept:* 03.

### Zwei Werte des Dunkelritters hängen nicht an ihrer Strategie · N
`BlackestNightMinHostiles` und `BlackestNightHealthRatio` erscheinen ohne `Parent`; `ParentValue` kennt nur einen Wert.
*Auflösung:* beim Tooltip belassen, solange kein zweiter Fall auftritt. *Konzept:* 10.

### VPR: doppelter Vorspann in der Wahl von Swiftskin's Bite · U
`VPR_Reborn`: Vor `!IsSwift` prüft `!IsHunter && !IsSwift` dieselbe Aktion; ohne Wirkung im Kampf. An der Stelle von
Swiftskin's Sting fehlt der Vorspann. *Auflösung:* Adressat Upstream; bewusst nicht gelöscht, weil offen ist, welche
der beiden Stellen die beabsichtigte ist (A11). *Konzept:* 19.

### Die Modelle von Maschinist, Samurai, Monk und Beschwörer bilden ihre Rotation von Hand nach · R
*Kosten:* Ändert sich der Ruf der Königin oder die GCD-Folge in `MCH_Reborn`, die GCD-Folge oder der Meikyo-Zweig in
`SAM_Reborn`, Perfect Balance, die Buffs oder die GCD-Folge in `MNK_Reborn`, die Folge der Beschwörungen in `GeneralGCD`
und `AttackAbility` von `SMN_Reborn`, rechnen `machinist_balance_model.py`, `samurai_balance_model.py`,
`monk_balance_model.py` und `smn_phase_potency.py` weiter die alte Regel, und die Konzepte 01 (MCH, SAM, MNK, SMN), 12
und 14 („Maschinist“) nennen ihre Ergebnisse. *Auflösung:* jede solche Änderung trägt im selben Commit die Anpassung des
Modells. *Konzept:* 01, 12, 14, 24.

### Fork-Member in Dateien von Upstream · U
Die Member in `fork_placement.json`, vor allem statische Felder mit Startwert und Einstellungen, die stehen bleiben müssen, dazu Structs, Interfaces und kleinere Dateien. *Kosten:* Ein Sync, der neben ihnen ändert, kann einen
Konflikt bringen. *Auflösung:* Ein Member zieht beim nächsten Eingriff in ihn in die Teildatei seiner Klasse
(`code.md`, „Struktur und Kosten"); neue lässt `check_fork_placement.py` nicht zu. *Konzept:* 24.

### Plugin-Identität ist die des Upstreams · N
`manifest.json` unverändert (`InternalName`, URLs). Ein eigener interner Name verlegt den Ordner mit Einstellungen und
gelernten Tabellen, ein eigener angezeigter Name nimmt BossModReborn die Verbindung (es erkennt RSR an „Rotation Solver
Reborn"); beides kostet im Spiel, solange nicht beide Installationen gebraucht werden (A533). *Auflösung:* wenn er beide
nebeneinander braucht: neuer interner Name mit Übernahme des Ordners, angezeigter Name bleibt. *Konzept:* 24.

## Warten auf Daten oder Fremde

### PvP: Guard-Vorhersage an einer PvP-Partie prüfen · N

Ob die Vorhersage der Gesundheit Guard in PvP nicht später auslöst als die aktuelle Gesundheit, ist nicht gemessen;
löst sie später aus, kommt Guard gegen einen Einzelschlag zu spät.
Ort: Guard in `TryPvPEmergency`.
Auflösung: ein ACT-Mitschnitt einer PvP-Partie mit Guard; die Vorhersage steht im Konzept.
Konzept 25, „PvP: Anforderungen und tragende Annahmen“.

### Occult Crescent: welche Status Occult Dispel entfernt · N

RSR wirkt Occult Dispel nur auf Gegner mit einem der sechs Status in `StatusHelper.PhantomDispellable`. Trägt ein Gegner
Damage Up unter einer anderen Id, behält er den Schadensbonus. Der Wirktext nennt „some exceptions“, das Statusblatt
trennt sie nicht (`CanDispel` ist auch bei Damage Up aus).
Auflösung: ein ACT-Mitschnitt aus Kreszentia mit Occult Dispel oder einem Gegner mit einem solchen Status.
Konzept 03.

### Beastmaster und Blaumagier: welche Status Quelling Wave und Eerie Soundwave entfernen · N

Beide Aktionen gehen als Bannen nur auf Gegner mit einem Status aus einer von Hand geführten Liste (`ModifyQuellingWavePvE`,
`ModifyEerieSoundwavePvE`). Trägt ein Gegner einen anderen entfernbaren Vorteil, behält er ihn, und dem Beastmaster fehlen
50 TP. In 27 Mitschnitten trafen 26 Einsätze von Quelling Wave nie einen Gegner mit einem Vorteil.
Auflösung: ein ACT-Mitschnitt, in dem eine der beiden einen Gegner mit einem Vorteil trifft.
Konzept 01, „Brechende Welle“.

### Energy Field: sperrt der Status auch Zauber · N

RSR hält ab 20 y jede Aktion auf einen Gegner unter Energy Field zurück (`CheckResistance`), auch Zauber; der Statustext
nennt „ranged attacks“. Träfen Zauber, stünde ein Magier oder Heiler vor ihm still, statt anzugreifen.
Auflösung: ein ACT-Mitschnitt mit einem Zauber auf einen Gegner unter dem Status 584; in 27 Mitschnitten kommt er nicht vor.
Konzept 03.

### Occult Crescent: Aufnahme in die Flächenliste ungeprüft · N

Bis zum 17.10.2026 stand aus Occult Crescent kein Cast in der Flächenliste. Bleibt ein Raidwide dort ungelistet, öffnet
er keine Abwehr über die Liste, wird nicht gemessen und sperrt Limit Break und Kanal bei jedem Wirken.
Ort: Aufnahme in die Flächenliste, Gruppengröße.
Auflösung: ein Upload aus Kreszentia – Zeile „party of …“ und Aufnahmen in die Liste; in den Uploads vom 01. bis
22.12.2026 kommt der Inhalt nicht vor.
Konzept 13, „`Record enemy AoE actions` und die Gruppengröße gelten nur der Aufnahme in die Liste, nicht der Messung“.

### Blickwache: Abstand aus Bewegung ohne Beobachtung · N

Eine Mechanik der Blickwache greift nur in Bewegung: der Zuschlag auf jeden gesperrten Bogen aus der Bewegung von Spieler
und Auge. Ihr Preis ist Sperre in genau dieser Lage; ob sie im Spiel je greift, ist unbelegt.
Ort: Blickwache, gesperrte Bögen.
Auflösung: Zeigt ein Upload mit Blicken keinen Treffer in Bewegung, wird ihr Rückbau mit Bilanz geprüft.
Konzept 03, „Anforderungen und tragende Annahmen (Blickwache)“.

### Tankwechsel: Geste des Co-Tanks als Effektsatz · N

Ob Geteiltes Leid des Co-Tanks auf dich als eigener Effektsatz bei dir ankommt, ist nicht beobachtet; kommt er nicht
an, nimmt RSR dem Co-Tank den Gegner nach seiner Geste nicht ab (Auslöser D), nur nach B oder der Rettung.
Ort: `TankSwapWatch`.
Auflösung: erster Mitschnitt mit Geteiltem Leid eines Co-Tanks auf ihn; Zeile „… shirked to you“ in `DefenseTrace.log`.
Konzept 09, „Tankwechsel nach einem Tankbuster: Geteiltes Leid auf den anderen Tank“.

### Letzter Ausweg: kleine ungelistete Würfe messen · N

Ein kleiner ungelisteter Flächenwurf gibt die Vollheilung frei, wo das Mitglied unter ihrer Schwelle steht; ob das je die Benediktion (oder die teuerste Heilung eines anderen Heilers) für einen tödlichen Treffer kostete, ist unbelegt. Auflösung: ein Mitschnitt, in dem sie für einen tödlichen Treffer fehlte, weil ein kleiner ungelisteter Wurf sie verbrauchte; dann Option (b), eine eigene Tabelle. Konzept 07, „Ungelistete Flächenwürfe im letzten Ausweg“.


### Bereit, aber nicht genutzt: Schachmatt vor dem Ende der Gruppe des Vorjobs · N

Am 15.11.2026 kam Schachmatt an der Puppe nach dem Wechsel vom Dunkelritter 3,5 s, bevor seine Abklinggruppe 16
(Salzige Erde) endete; die Ursache des späten ersten Bursts, die Gruppe des Vorjobs, erklärt das nicht. Im Kampf:
keiner, solange es nur die Erklärung betrifft; stimmt sie für Schachmatt nicht, ist eine andere Sperre des Bursts
unentdeckt. Auflösung: eine Puppensitzung mit Wechsel auf den Maschinisten nach einem Job, der Gruppe 16 nutzt, mit
Messzeile. Konzept 03, „Bereit, aber nicht genutzt“.

### Status mit `LockActions`: Aktionen unter Unlimited, Earthen Accord, Resonant · N

Unter Unlimited, Earthen Accord und Resonant ist unbelegt, ob das Spiel Aktionen annimmt, die RSR dann zurückhält.
Auflösung: ein Mitschnitt mit einem der drei Status. Konzept 03, „Status, die die eigenen Aktionen sperren“.

- **Lumina: `ExtractText` veraltet** (A971). *Im Kampf:* nichts; der Build bricht an jeder Stelle, die `ExtractText` ruft, sobald Dalamud die
  Lumina-Fassung ab 88c106d (24.11.2026) liefert, und ohne Build kein Plugin. *Auflösung:* mit dieser Dalamud-Fassung
  auf `ToString()` umstellen, im selben Build gegen eine Stichprobe von Texten mit Makros geprüft. *Konzept:* 24.

- **Weißmagier, Astrologe und Blaumagier am ersten Puppenmitschnitt gegen The Balance** (A967). *Im Kampf:* Spielt der
  Code anders als seine Regel, fehlt Schaden, ohne dass der Regelabgleich es zeigt (viermal am 20.11.2026 bei anderen
  Jobs). *Auflösung:* sein nächster Puppenmitschnitt mit einem dieser Jobs: GCD-Lücken, Abklinggruppen und Burstfenster
  wie in A957 gegen den Guide. *Konzept:* 14, „Seine These vom 20.11.2026“.

- **Ninja: Stillstand, wenn die Puppe ihn fallen lässt** (seine Meldung, 20.11.2026; Ursache A956). *Im Kampf:* Die Puppe
  setzt ihr Ziel auf keines, der Kampf endet, RSR greift nicht wieder an, bis er selbst anschlägt. *Ort:* Zielwahl an
  Puppen (`ObjectHelper.IsAttackable`), nach seinem Ziel. *Auflösung:* sein nächster Puppen-Upload mit einem
  Build ab a45c8cc8e: Nach einem Fallenlassen kommt die nächste Aktion des Spielers auf die Puppe binnen eines GCD.
  *Konzept:* 03 („Wen RSR angreift: schon im Kampf, Trainingspuppen“, „Die Puppe lässt dich fallen“).

- **Rotation jedes Jobs: Synergien und Kaskaden innerhalb des Jobs** (sein Auftrag vom 19.11.2026: „danach die
  rotationen jedes jobs auf verbesserungspotential prüfen. innerhalb des jobs durch auswertung der eigenschaften der
  funktionen, angriffe, skills, talente und allen drumrum, auf synergieeffekte und kaskaden. im vollen kritischen loop
  mit antithese, audit und codereview mit fehlerbehebung“); seine Präzisierung desselben Tages: „ziel ist die
  aufrechterhaltung der schadensgeneriereung, aufrechterhaltung der gruppengesundheit und erhöhung des schadensoutputs bei
  bosskämpfen, raids und prüfungen. danach bei allen anderen inhalten und kämpfen“ – Maßstab je Befund: Schaden ohne
  Lücke, Gesundheit der Gruppe, mehr Schaden; Reihenfolge Boss, Raid, Prüfung vor allem anderen. Umfang (seine Präzisierung, 19.11.2026: „ich habe nicht
  gesagt, dass du nur die jobs bearbeiten sollst, die ich spiele. ich habe alle gesagt“): alle Jobs – die 21 Kampfjobs,
  Blaumagier und Beastmaster –, je Job jede Rotation; Churin und Beiruta, soweit mit den Änderungen des Forks verträglich (CLAUDE.md, seine Präzisierung). Ziel (seine Vorgabe, 19.11.2026): „ziel für alle rotationen ist es, besser als
  die von the balance zu werden.“ – gemessen an Potenz über den Kampf; wo eine Sicherheitsregel bewusst Schaden kostet,
  zählt das nicht als schlechter (CLAUDE.md, „Spielweise“). *Wirkung im Kampf:* Wo ein Merkmal, ein Status oder eine
  Aktion eine andere verstärkt oder freischaltet und die Rotation das nicht nutzt, fehlt Schaden in jedem Kampf.
  *Stand:* A931 bis A945 und A979 (Archiv); die Churin- und Beiruta-Rotationen sind verträglich (A936).
  *Nächster Schritt:* Blaumagier und die
  Burstfolgen der 13 am nächsten Mitschnitt, in dem sie laufen. *Konzept:* 14 (je Job), 03 „F · Über den Augenblick hinaus“.

- **Blaumagier: Apokalypsis** (A944). *Im Kampf:* Liegt Apokalypsis ohne Sterblichkeit im Set, wirkt RSR ihn nie.
  Ob der Kanal (140 über Zeit, 10 s, 120 s Abklingzeit) vier GCDs schlägt, hängt am Tickabstand, den weder Wirktext
  noch Blatt noch die gelesenen Quellen nennen. Werkzeugquelle, unbelegt am Spiel: XIV in the Shell 573e6ac rechnet
  140 je Tick im Sekundentakt, ohne Tempowert (A1005); stimmt das, sind es rund 1.400 Potenz in 10 s. Auflösung: ein
  Mitschnitt, in dem er gewirkt wird (ACT Zeile 24 je Tick oder FFLogs-Ticks); dann Wert gegen den Füller im Loop.
  *Konzept:* 01, „Angriffs- und Kontrollzauber“.

- **Todeswand ohne BossMod-Modul lernen** (A934, A935; O3 in Konzept 03, „Arenagrenzen ohne BossMod-Modul“). *Im
  Kampf:* Ein Sprung von RSR kann in eine Todeswand landen, die kein Modul kennt: Sie ist keine Kollision (Abgrund und
  Löcher prüft vnavmesh), und ihr Blatt nennt den inneren Radius nicht; Effekt und Textur sagen nicht, wo die Grenze
  liegt (A935, zu seinem Vorschlag vom 20.11.2026, Effekt, Textur und Form der Arena zu lesen). *Auflösung:* die
  Spurzeile „arena edge: …“ oder der erste beobachtete Treffer einer namenlosen Ringaktion ohne Wirkzeit auf ihn oder
  ein Mitglied ohne Modul in einem Upload; dann die Lernregel je Gebiet nach Winkelsektoren im Loop.

- **Nebenprojekt: Charakterwerte, Stufen und Materia-Empfehlung** (A874, A875). Konzept 26 steht; seine Angabe
  (17.11.2026): „nebenthema zuende. wird irgendwann von mir neu angesprochen“. Auflösung: sein neuer Auftrag.

- **Absturz einer zweiten Installation am 11.11.2026, 21:18** (A736). Das Spiel endete als Dunkelritter in der
  Azim-Steppe 0,5 s nach Kampfbeginn, ohne die Plugins zu entladen; Build b184ee7fc (08.11.2026). Das `DefenseTrace.log`
  nennt keinen Fehler. Auflösung: das Dalamud-Protokoll dieser Minuten (und ein Bericht des Absturzbehandlers, falls
  vorhanden) – zeigt es eine Ausnahme aus RSR, Loop an der Stelle; sonst Punkt schließen. *Konzept:* 19.

- **Crucible: Flucht, Tötungsstapel und Zauberbücher an seinem Log nachprüfen** (A671, A677, A678; seine Vorgabe vom
  07.11.2026: „vorab im vollen kritischen loop prüfen, und auch nach einspielung der logs"). Lager, Weg, Endkampfplan
  und die übrigen Gegenstandsregeln liefen in seinen sechs Läufen vom 08.11.2026 (A683). Im Kampf ungesehen blieben drei
  Regeln:
  - die Flucht mit der Rauchbombe über das Brett;
  - ein Tötungsstapel, den ein Gegenstand gewährt;
  - ein Treffer, den ein Zauberbuch wandelt.

  Auflösung: Zeilen „a kill by an item granted", „a hit the … tome converted" und die Flucht in einem Lauf, der diese
  Gegenstände hält; dann je Abweichung Loop. Konzept 21, K8 („Über das Brett", „Zauberbücher"), Weg.

- **Beastmaster: Brettregeln, die noch kein Lauf brauchte** (Crucible-Strategien K1 bis K14,
  zuletzt A643, A644). Brett 2 lief am 08.11.2026 (A683): Die Tablitauren fielen gemeinsam, die Aetheric Charges zählten
  nach ihrer gemessenen Gefahr. Brett 3 lief am 21., 22. und 23.11.2026 (A973), ohne eine der Regeln unten zu
  brauchen; auf Brett 2 fielen die Taurus-Ebenbilder am 21.11. gemeinsam („kill rule … held/released“). Gebaut, aber an keinem seiner Läufe gesehen, sind diese Regeln (Quellen: Blätter,
  BossMod-Module, Daedalus' Feldnotizen, GluttonyCombos Aufzeichnungen):
  - Tötungsregeln für Lamien, Morpho und Abaddon, Myconid in der Pfütze und die Sanduhr des Todes beim
    Königs-Ahriman-Ebenbild (A675);
  - die Eier des Zu.

  Auflösung: `DefenseTrace.log` und ACT-Mitschnitt seines ersten Laufs auf einem dieser Bretter, mit den Zeilen
  „kill rule: … held/released" (auch „a break now could fire Death", „roulette needle"), „left alone", „crucible route"
  und den Toden; dann je Abweichung Loop. Dazu der Vergleich mit LazyCrucibles Gewicht nach Hornbedarf für Futter und
  Rast (A679). Konzept 21 („Crucible of the Unbroken: Bretter und Kämpfe“, K3, K12).

- **Zielkreis von Hand: fällt das Limit Break des Magiers** (A1203, A1204). Im Kampf: Sein Teraflare auf Shinryu
  (Unreal) fiel nie, weil jede Aktion von RSR den Zielkreis schloss; RSR drückt jetzt nicht, solange der Kreis steht, und
  nimmt seinen eingereihten GCD heraus. Auflösung: ein Upload mit einem Limit Break eines Magiers von Hand (Vorhersage in
  A1204: „… closed after … s: cast of it“); bricht ein begonnener Wurf ab, ist der
  Abbrecher zu klären („cast cancelled by RSR" gegen „[AI] Movement will interrupt cast" oder „[CancelCast]"); zeigt die
  Spur „other request“, drückte ein anderes Plugin (geprüft im Konzept unter „Andere Plugins, geprüft“; seine
  Einstellungen von BossModReborn, ReAction, MOAction, Orbwalker und installierte Splatoon-Skripte sind nicht
  hochgeladen). Konzept 03, „Zielkreis von Hand: RSR drückt nicht dazwischen“.

- **Samurai nutzt Feint und Tengentsu nicht** (fremde Meldung, PR #11, unbestätigt; statisch geprüft A265). Auflösung:
  ein Protokoll eines Samurai-Kampfs („area defence open, nothing chosen" gegen „hit you"). Konzept 13.
- **Treffer aus einer Quelle, die die Objekttabelle nicht hält** (Verdacht). Offen ist der Treffer ohne Objekt; der
  Fall „in der Tabelle, aber keine Figur der Gegnerseite" wird gelesen.
  Auflösung: Protokollzeilen „hit you from a source the object table does not hold". Konzept 08.
- **BossModReborn: FATE-Modul in Occult Crescent läuft nach dem Weggang weiter** (am Quelltext `be8ff77` gefolgert).
  Adressat BossModReborn. Konzept 08, „Wann eine BossModReborn-Vorhersage ihn betrifft".
- **Ein gegnerisches Wirken stoppen: was die gespeicherten Tabellen lernen** (experimentell, seine Vorgaben 18.10.,
  23.10. und 27.10.2026). Offen: ob Schlaf unterbrechbares Wirken stoppt, welche Anzahl bis zur Immunität die Regel
  lernt, welchen Rest beim Eintreffen; ob ein als schädlich gelerntes Wirken („learned: … worth stopping", A995) danach
  gestoppt wird. Auflösung: Protokolle mit Heiler oder Magier in Instanzen, danach die Bewertung,
  ob die Regel experimentell bleibt. Konzept 08, „Ein gegnerisches Wirken stoppen".
