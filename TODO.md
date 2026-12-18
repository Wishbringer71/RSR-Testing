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

Laufender Auftrag und seine Reihenfolge (16.12.2026, sein Wort: „halte dich an die reihenfolge der vorherigen befehle:
konzepte in sich selbst, dann code mit konzepten abgleichen und nicht immer alles miteinander vermischen! trial & error
ist untersagt“): (1) alle Konzepte einzeln auf Fehler prüfen, ohne Code; (2) Audit je Konzept; (3) Code gegen die
berichtigten Konzepte; danach, jeweils getrennt und in dieser Folge, die Punkte unter „Offene Arbeit“, die sein Datum
16.12.2026 tragen: die Frage zu den Herkunftsangaben in den Regeln, der Limit Break bei Shinryu, die überflüssigen
Heilungen, zuletzt die Plugins, die einen Limit Break verhindern können.

## Defekte

### Pictomancer: Farbgrenze unter Hyperphantasia · N

„Paint overcap protection limit … (Setting is ignored when you have Hyperphantasia)“: Der Code setzt die Grenze nur
unter Starry Muse aus. Hyperphantasia (30 s) kann Starry Muse (20 s) überdauern; mit gesenkter Grenze fällt Holy in
White dann entgegen dem Text. Ab Werk (5) kein Unterschied. Ort: `PCT_Reborn`, `SpendPaint`. Nächster Schritt: im Loop
klären, welches Verhalten im Kampf besser ist, dann Text oder Code angleichen. Konzept 19, Zeile „Damage Dealer“.

### Stacheln: Magier und Heiler als Fernangriff, Muster, magische Aktionen der Krieger · N

Magier und Heiler gelten als „aus der Ferne“ und greifen bei Leviathan (The Whorleater, Hard, Extreme, Unreal) weder
Kopf noch Schwanz an, obwohl der Rückwurf „ranged attacks“ nur physische Fernangriffe trifft – entgegen „Do not attack
enemies whose spikes damage their attackers“. Dazu laufen magische Aktionen von Paladin, Dunkelritter, Schnitter und
Ninja in einen magischen Rückwurf, und Ice Spikes 1307 und 1720 sowie Magitek Field 2166 trifft das Textmuster nicht.
Nächster Schritt: Loop zu den drei Konstruktionen, dann Abgleich mit dem Code (Schritt 3). Konzept 03, „Gegner mit
Stacheln“.

### Maschinist: Rücklage von Doppelschach und Schachmatt verfällt in der Überhitzung · N

`CooldownCheck` hält beide Aktionen außerhalb eines Fensters nahe an der dritten Ladung; in der folgenden
Überhitzung verfällt die Erstattung von Blazing Shot, im Mittel rund zwei Drittel eines Einsatzes je Überhitzung
[Schätzung]. Allein ohne Trank und in Gruppen ohne Raidbuffs kostet die Regel damit Schaden, die sie bringen sollte;
dazu Karte des Astrologen, Gruppe aus zwei und „Burst automatically“ aus unbeschrieben. Ort: `MCH_Reborn`,
`DamageWindowOpen`. Nächster Schritt: die 253 Einsätze vom 09.12.2026 ohne die Lieder nachzählen (Ausgangswert der Vorhersage), Lademodell mit Überhitzung, Loop zur Konstruktion, Code in Schritt 3. Konzept 01, „MCH“, „Ladungen für das Fenster der Gruppe und den Trank“.

### Gelehrter: Revitalisierung statt Weise Voraussicht unter laufender Raffinesse · N

Steht Raffinesse schon, wählt die Regel der günstigeren Sofortheilung Revitalisierung: Sie kostet einen Ätherfluss, den
die freie, sicher kritische Weise Voraussicht nicht gekostet hätte, und Raffinesse kann ungenutzt verfallen (90 s
Abklingzeit). Ort: `ChooseLastResort` mit `CheaperHealCover`, Gelehrter. Nächster Schritt: Loop zur Konstruktion
(Weise Voraussicht als die günstigere, wenn Raffinesse sonst verfiele), Code in Schritt 3. Konzept 07, „Die günstigere
Sofortheilung je Heiler“.

### Geschwächte Heilung: „Heilung -“ (2852) nicht erkannt · N

Die Erkennungsmuster („HP recovery … reduced", „reducing HP recovery", „nullified") treffen den Wirktext von 2852
(„Healing effects received are reduced.") nicht; die Flächenheilung zählt die Träger in Windurst weiter mit ihrem
ganzen Defizit, die Behebung greift im Fall ihres eigenen Befunds nicht. Ort: Erkennung in `HealReduction`. Nächster
Schritt: Muster nach dem Konzept, Code in Schritt 3. Konzept 07, „Heilung, die nur geschwächt ankommt“.

### Heilabbruch: fremde Heilung, die den Übertritt nicht bewirkt · N

Mit einem fremden HoT auf dem Ziel bricht ein Einzelheilzauber auch ab, wenn die Regeneration das Ziel über die Schwelle
hebt; es steht dann knapp darüber ohne das Polster der Heilung, gegen den Text der Option. Ort:
`CancelCastUpdater.ShouldStopHealing`. Nächster Schritt: Bedingung „ohne die fremde Heilung noch Bedarf“, Code in
Schritt 3. Konzept 07, „Einen Heilzauber abbrechen, den andere überflüssig gemacht haben“.

### Burst-Rückhaltung der Tanks vor einem angekündigten Treffer · N

Dunkelritter und Revolverklinge halten Dunkler Bote, Wackeres Herz und Reflexion im Burstfenster auch vor einem
angekündigten Raidwide, der niemanden in Klasse 1 bringt; die Gruppe nimmt rund 10 % mehr magischen Schaden für einen
Gewinn im Promillebereich, gegen seine Spielweise. Ort: `HoldAreaDefense`, Burstfenster der beiden Tanks. Nächster
Schritt: Halten nur ohne angekündigten Treffer, Option für Schaden ab Werk aus, Code in Schritt 3. Konzept 08, „Was
die Sperren im Spiel bewirken“.

### Rückhaltung der Gegner-Debuffs: Deckung des anderen Tanks und der Schadensausteiler nicht gelesen · N

Trägt der andere Tank beim Tankbuster seine große Minderung, Schutzwall oder eine Unverwundbarkeit, oder ein
Schadensausteiler seine eigene Deckung (Riddle of Earth, persönliche Barriere), geht Reflexion, Zermürben oder Stumpfsinn
trotzdem an den Tankbuster, und der folgende Raidwide trifft jedes Mitglied ohne die 10 %.
Ort: Rückhaltung der Gegner-Debuffs (`HoldReprisalForRaidwide`), Bedingung „gedeckt“.
Nächster Schritt: Bedingung „gedeckt“ am Getroffenen lesen, auf der Ebene aller Rollen; Code in Schritt 3.
Konzept 08, „Gegner-Debuffs am Tankbuster und am Raidwide“.

### Spielraum der Betäubung: ein betäubter Gegner zählt als nicht mehr betäubbar · N

Steht ein verlangsamtes Rudel oder ein Rudel unter The Blackest Night ganz in einer Betäubung, endet die Rückhaltung
von Sanctus; der nächste Sanctus fällt in die laufende Betäubung, überschreibt sie und nimmt der Barriere den Strom.
Ort: `SurveyStuns` (`headroom`), `ShouldHoldHolyWhilePackSlowed`, `ShouldHoldHolyForBarrier`, Barrierenregel des
Dunkelritters.
Nächster Schritt: Spielraum als „mindestens ein Gegner im Wirkbereich nicht immun“ messen; Code in Schritt 3.
Konzept 08, „Wozu die Aussetzbedingungen da sind“; Konzept 10, „Die Gegenrichtung: der Weißmagier hält Sanctus zurück“.

### Heilzielwahl: Anteil 0 schneidet die Restzeit ab · N

Stehen zwei Mitglieder unter der Vorlaufzeit, entscheidet die Rolle statt der Restzeit: Ein Schadensausteiler mit
0,3 s verliert gegen einen Tank mit 3,7 s und stirbt, obwohl der Tank Zeit für eine zweite Heilung hätte.
Ort: Vorausschau in der Heilzielwahl (`GetForecastEffectiveHp`, `FindHealTarget`).
Nächster Schritt: unter der Vorlaufzeit nach korrigierter Restzeit ordnen, wer vor jeder Landung fällt, ausnehmen; Code
in Schritt 3.
Konzept 08, „Der Verbraucher: vorausberechnete Gesundheit statt zweiter Mechanismus“.

### Heilung vor Minderung: Minderung ohne Bedingung, dass die Heilung nicht reicht · N

Minderungen fallen auch, wo die Heilung den Fall aufgehalten hätte, und fehlen danach der Streckung; seine Vorgabe
„Heilung vor Minderung“ ist nur unter The Blackest Night gesichert.
Ort: Abwehrzweige (`DefenseSingleAbility`, `DefenseAreaAbility`) und die Minderungsregeln der Tanks.
Nächster Schritt: am Code messen, welche Minderung gegen den laufenden Strom ohne diese Bedingung fällt; Bedingung über
die Vorausschau; Code in Schritt 3.
Konzept 08, „Der Verbraucher: vorausberechnete Gesundheit statt zweiter Mechanismus“.

### Tankbuster eines Helfers: Debuffs auf dem Boss in der Rechnung · N

Wirkt ein unsichtbarer Helfer den Tankbuster, rechnet der Plan Reflexion, Zermürben und Stumpfsinn auf dem Boss ein und
plant Reflexion als Glied; erreicht der Debuff den Helfer nicht, kommt der Treffer 10 % stärker an als gerechnet, und ein
knappes Bündel reicht nicht.
Ort: `TankbusterTable.PredictedShare`, Kandidaten des Plans.
Nächster Schritt: am Code messen, auf welchem Gegner P die Debuffs liest; Debuffs nur am Wirkenden; Code in Schritt 3.
Konzept 09, „Die Rechnung“.

### Urflackern: kritischer Schadensausteiler verliert gegen einen ungemessenen Tankbuster · N

Der Krieger hält Urflackern für einen nur möglichen Tod am ungemessenen Tankbuster zurück, und ein Schadensausteiler,
der am nächsten Treffer sicher stirbt, bekommt es nicht; seine Ordnung stellt die Gefährdung vor die Rolle.
Ort: `WAR_Reborn.WinsTriageOverWarrior`.
Nächster Schritt: Code in Schritt 3 nach der Zeile „Schadensausteiler“ der Triage.
Konzept 09, „Die Triage: wer verzichtet, wenn beide es brauchen“.

### Doppelter Tankbuster: Hilfe nach der Zahl der Wirkungen statt nach dem Schutz · N

Bei einem Tankbuster auf beide Tanks geht die Hilfe an den Tank mit einer großen Minderung statt an den mit zwei
kleinen, die zusammen weniger schützen.
Ort: `LeastProtected`.
Nächster Schritt: Schutz rechnen wie im Plan; Code in Schritt 3.
Konzept 09, „Hilfe für das Ziel eines Tankbusters“.

### Urflackern: Unverwundbarkeit, die vor dem Zufügen endet, gilt als Deckung · N

Läuft Holmgang zwischen Wirkbeginn und Zufügen des Tankbusters ab, gibt der Krieger Urflackern ab und steht ohne
Urimpuls und ohne Untergrenze am Treffer.
Ort: Zurückhaltung von Urflackern (`NeedsBloodwhettingHimself`).
Nächster Schritt: Restzeit gegen Ende des Wirkens samt Wartezeit; Code in Schritt 3.
Konzept 09, „Krieger: Urimpuls für sich oder Urflackern für andere“.

### Wiederbelebung: Tank zuerst nur bei zwei toten Tanks, auch in der leichten Gruppe · N

Im 4er-Dungeon und in der 4er-Prüfung wird nach dem Tod des einzigen Tanks zuerst der Heiler aufgehoben, während niemand
den Gegner hält.
Ort: `GetPriorityDeathTarget` (`deathTanks.Count > 1`).
Nächster Schritt: Staffel nach lebendem Tank in der Gruppe des Toten; Code in Schritt 3.
Konzept 11, „Zielauswahl und `RaiseType`“.

### Wiederbelebung: laufendes Swiftcast oder Dualcast geht bei Rotmagier und Beschwörer an die Heilung · N

Ist der Heiler tot, nimmt Vercure oder Physick den Swiftcast oder das Dualcast, das für die Wiederbelebung lief, und
der Tote steht einen GCD bis eine Abklingzeit später.
Ort: GCD-Heilung von `RDM_Reborn` und `SMN_Reborn`, `SwiftRaisePending`.
Nächster Schritt: Sperre auf allen Wiederbelebern; Code in Schritt 3.
Konzept 11, „Zustand von Spontaneität“.

### Hartwirk-Modi: Text sagt „while Swiftcast is on cooldown" · N

Mit „Raise with Swiftcast or Dualcast" aus wird bei bereitem Swiftcast hart gewirkt; der Text der vier Hartwirk-Modi
sagt das nicht.
Ort: Text von `HardCastRaiseType`.
Nächster Schritt: Text ergänzen; Code in Schritt 3.
Konzept 11, „`HardCastRaiseType`“.

### BeirutaWHM: Thin Air wirkt Raise hart, gleich was der Hartwirk-Modus erlaubt · N

Am Stand vom 26.10.2026 gab `BeirutaWHM` mit Thin Air das Ergebnis seines Raise-Zweigs in `GeneralGCD` zurück: Raise
acht Sekunden hart, auch unter `NoHardCast` und in den Nur-Heiler-Modi mit lebendem zweitem Heiler; im Laufen gar kein
GCD. Ort: `BeirutaWHM`, `GeneralGCD`. Nächster Schritt: in Schritt 3 am Code bestätigen, dann den Zweig entfernen wie in
`WHM_Reborn`. Konzept 11, „`HardCastRaiseType`“.

### Searing Light mit zweitem Beschwörer: Solar läuft dem Buff davon · N

Bei GCD unter 2,50 s und einem zweiten Beschwörer, der nicht im eigenen Solar-Fenster zündet, wartet der Buff je
dritten Zyklus rund 95 s auf Solar; die Gruppe verliert ihn in dieser Zeit.
Ort: Zündausdruck in `SMN_Reborn.AttackAbility`, `SearingLightOnCooldownAlone`, `SearingLightInAnyDemiAlone`.
Nächster Schritt: Bedingung für jeden Beschwörer, Phasenbuch nur für die Wahl der Burstphase; Code in Schritt 3.
Konzept 12, „Ein Beschwörer: Zündung vor der Burst-Beschwörung“.

### Flächenabwehr: „Skip area defence for casts that missed you“ nimmt Casts aus der Gruppenfrage · N

Ein Cast, der ihn zuletzt verfehlte, öffnet seine Flächenabwehr nicht mehr, auch wenn er mindestens zwei andere
Mitglieder trifft; ein Heiler hinter einem Frontalkegel legt für Tank und Nahkämpfer keine Gruppenminderung.
Ort: `IsHostileCastingAOEForMyDefense`, `DataCenter.AreaCastReachedPlayer`.
Nächster Schritt: Option nur auf den Zweig „erreicht den Spieler“; Code in Schritt 3.
Konzept 13, „Wen ein gelisteter Flächencast erreicht“.

### Blickmarker ohne gemessene Verzögerung: jeder Wirkende gilt als Auge · N

Kommt ein Blickmarker, bevor im Gebiet eine Verzögerung vom Balkenende bis zum Paket gemessen ist, gilt jeder wirkende
Gegner als Auge, unter mehreren der mit dem größten Trefferkreis. Wirkt ein großer Gegner gerade etwas anderes, dreht RSR
bei „Look“ vom echten Auge weg, in Verhängnis oder Versteinerung.
Ort: Blickwache, Zuordnung des Auges eines Markers.
Nächster Schritt: ohne Messung nur ein Wirken zählen, dessen Blattdauer der Dauer aus dem Markerpfad gleicht, sonst kein
Blick; Code in Schritt 3.
Konzept 03, „Blickangriffe: nicht in einen Blick drehen“.

### Markertreffer: Plan endet mit dem kürzesten Verzug · N

Kommt der Treffer nach einem Marker ohne Wirken später als der kürzeste gelernte Verzug – innerhalb der Toleranz oder
nach einem Patch –, enden Plan und Erkennung vor ihm; eine geplante Unverwundbarkeit kommt nicht.
Ort: `TankbusterMarkerWatch.LearnedHitOn`, Eintrag der Markertreffer.
Nächster Schritt: zwei Zeiten je Eintrag, der kürzeste für die Abwehr, der längste für das Ende; Code in Schritt 3.
Konzept 13, „Stufe 6: Senken der nur schützend gelesenen Speicher“; Konzept 09, „Ein Marker ohne Wirken“.

### Anzeige der gelernten Tabellen: Wirkender und Gebiet fehlen · N

Die Reiter der Aktionsspeicher zeigen keinen Wirkenden und kein Gebiet, die Regel 10 und seine Prüffrage verlangen; er
sieht nicht, welcher Gegner eine Aktion wirkt.
Ort: Aktionsspeicher und Reiter der gelernten Tabellen.
Nächster Schritt: Name des Wirkenden und Gebiet je Eintrag ablegen und zeigen; Code in Schritt 3.
Konzept 13, „Stufe 5: Anzeige (Regel 10)“.

### Krieger: Einzelheilung mit Abschütteln hebt Urinstinkt auf · N

Stufensynchron auf Stufe 68 bis 81 kann die Einzelheilung Abschütteln drücken, während Urinstinkt liegt, und nimmt dem
Krieger dessen Minderung und Heilung für 2 % Barriere.
Ort: Einzelheilung des Kriegers, Abwägung der Aufhebung.
Nächster Schritt: auch bei Urinstinkt warten; Code in Schritt 3.
Konzept 09, „Abschütteln hebt Glieder auf (K1)“.

### Blutbad ohne Gegner in Reichweite · N

Fällt Blutbad ohne Gegner in Reichweite, heilt es nichts, fehlt danach 90 s und beendet beim Samurai Meditate.
Ort: Abwehr und Heilung der Nahkämpfer ohne Gegner in Reichweite.
Nächster Schritt: Blutbad nur, wo in seinen 20 s getroffen wird; Code in Schritt 3.
Konzept 02, „Bloodbath nur, wo getroffen wird“.

### Aktionsmatrix: gehaltene Kanäle ohne Sperre, Phantom Flurry fehlt · N

Die erzeugte Matrix führt Flamethrower, Apokalypsis und Chelonian Gate ohne die Sperre, die sie hält, und Phantom Flurry
nicht als Kanal; wer sie liest, erhält für vier Kanäle eine falsche Sperre.
Ort: Generator der Aktionsmatrix.
Nächster Schritt: allgemeine Kanalhaltung als Sperre führen, die Formel von Phantom Flurry erkennen; in Schritt 3.
Konzept 14, „Was die Matrix enthält“.

### Negativliste der Tankbuster-Marker: ein später Tankbuster bleibt gelistet · N

Ein Tankbuster, dessen Treffer stets später als fünf Sekunden plus ein GCD nach dem Marker kommt und dessen Zauber nicht
läuft, solange der Marker steht, wird widerlegt und bleibt es; der Markierte verliert bei jedem Auftreten im Gebiet die
Abwehr, die nur am Marker hängt.
Ort: `TankbusterMarkerWatch`.
Nächster Schritt: Loop zur Konstruktion im Konzept, Code in Schritt 3.
Konzept 09, „Tankbuster-Marker: Erkennung und Negativliste“.

### Schildansturm: die Einengung der Sprungziele übergeht Entscheidung B · N

Mit seiner Einstellung 0 y engt die Einengung der Sprungziele den Schildansturm auf das berührte Ziel ein, statt unter
den Gegnern bis 3 y die Mitte der Gruppe zu wählen; am Rand des Rudels trifft er weniger Gegner.
Ort: Einengung der Sprungziele (`ActionTargetInfo`), Schildansturm des Beastmasters.
Nächster Schritt: Code in Schritt 3.
Konzept 03, „Abstand für Sprungangriffe“; Konzept 01, W5.

### Reinigung: Verzögerung endet erst einen GCD vor Ablauf · N

Mit „Dispel delay range“ über 0 hört die Reinigung eines gefährlichen Zustands erst bei einem GCD Rest zu warten auf;
liegt der nächste freie GCD so weit weg, landet Esuna zu spät, und Verhängnis tötet.
Ort: Verzögerung der Reinigung.
Nächster Schritt: Loop zur Konstruktion im Konzept, Code in Schritt 3.
Konzept 18, „Tarnung: Zufallsverzögerungen“.

### Crucible: Sticky Tongue zieht das Ziel aus deiner Reichweite · N

Das Entfesseln der Karpfenkröte zieht sein Ziel zum Begleiter; steht der fern, verlierst du dein Ziel aus der
Reichweite, und das Heranholen kostet danach Provozieren und die Deckung.
Ort: Schutz nach Lage des Beastmaster im Crucible (K9, Regel 6) und die Wahl des Entfesselns.
Nächster Schritt: Konstruktion im Konzept prüfen, Code in Schritt 3.
Konzept 21, „K9 – Feindseligkeit: wer die Treffer nimmt und wo gekämpft wird“.

### Crucible: Ankunftsschätzung kürzt das Fenster des Heranholens · N

Die Ankunft des herangeholten Gegners wird mit deiner Laufgeschwindigkeit geschätzt, also zu früh; das Fenster, das
du danach hältst, wird zu kurz bemessen, und RSR holt heran, obwohl deine LP den Verlust mit weiteren Angreifern nicht
tragen.
Ort: Heranholen des Beastmaster im Crucible (K9, Regeln 0 und 4).
Nächster Schritt: Konstruktion im Konzept prüfen, Code in Schritt 3.
Konzept 21, „K9 – Feindseligkeit: wer die Treffer nimmt und wo gekämpft wird“.

### Crucible: ungelernter Endkampf zählt so schwer wie der schwerste gemessene · N

Im ersten Lauf eines Bretts rechnen Laden und Weg den Endkampf und die Elite so schwer wie deinen schwersten
gemessenen Kampf; auf Brett 1 kostete der Endkampf das Doppelte. Der Laden empfiehlt dann rund die Hälfte der nötigen
Heilung, und der Weg nennt einen Abzweig ohne Rast sicher, der es nicht ist.
Ort: Obergrenze der Heilgegenstände im Laden, Rauchbombenbedarf, Vorausrechnung des Wegs (K10).
Nächster Schritt: Konstruktion im Konzept prüfen, Code in Schritt 3.
Konzept 21, „K10 – Zwischen den Kämpfen (Campsite, Laden, Weg, Rauchbombe)“.

### Crucible: Nachsteuerung der Hornwahl rechnet den Schwächentreffer des Auto-Angriffs heraus · N

Ein Begleiter, der die Schwäche des Gegners mit seinem Auto-Angriff trifft, bekommt in der Nachsteuerung einen Faktor
unter 1, auch wo die Schätzung stimmt; die Hornwahl setzt ihn seltener, obwohl er die Schwäche trifft.
Ort: Nachsteuern der Hornwahl (K16) mit dem Zuschlag aus K1.
Nächster Schritt: Konstruktion im Konzept prüfen, Code in Schritt 3.
Konzept 21, „K16 – Hornwahl lernt aus dem Kampf“.

### Crucible: Heilung am Ende gegen einen erhaltenen Gegenstandsbonus nach der gelernten Steigung · N

Bei erhaltenem Gegenstandsbonus bleibt ein Heiltrank am Ende des Endkampfs liegen, obwohl seine LP-Punkte nach der
gemessenen Steigung den Bonus übersteigen (Brett 2: eine Heilung der halben LP rund 1.020 gegen 750); je Lauf
mehrere hundert Punkte verschenkt, die Sicherheit ist nicht berührt.
Ort: Heilung, die kein Kampf mehr braucht, und Auffüllen im Endkampf (K15, „Gegen einen erhaltenen Gegenstandsbonus“).
Nächster Schritt: Konstruktion im Konzept prüfen, Code in Schritt 3.
Konzept 21, „K15 – Punkte der Bewertung“.

### Crucible: Unversehrte Bestien setzt Sparsamkeit ohne Ankunftswahrscheinlichkeit ein · N

Bei stehender Sparsamkeit geht im letzten GCD ein Trank an den Begleiter; kommt er nach dem Kampfende an, sind 750
Punkte verloren und Unversehrte Bestien nicht erreicht. Im selben Fenster kam die Heilung des Spielers in zwei von
drei Läufen zu spät.
Ort: Heilung des Begleiters am Ende des Endkampfs (K15, „Unversehrte Bestien“).
Nächster Schritt: Konstruktion im Konzept prüfen, Code in Schritt 3.
Konzept 21, „K15 – Punkte der Bewertung“.

### Crucible: Augentropfen gegen Blind kosten Sparsamkeit ohne Sicherheitsgewinn · N

Ein Blind auf dem Spieler lässt die Augentropfen als unmittelbare Gefahr gehen und kostet Sparsamkeit (750), bei
zehn gehaltenen Gegenständen auch Sammelleidenschaft, obwohl Blind nur die Trefferquote senkt.
Ort: Gegenstandsschritt, unmittelbare Gefahr (K15, „Kein Gegenstand“).
Nächster Schritt: Konstruktion im Konzept prüfen, Code in Schritt 3.
Konzept 21, „K15 – Punkte der Bewertung“.

### Crucible: Horn der Rückkehr verwirkt Sparsamkeit ohne Abwägung · N

Fällt ein Schadensbegleiter, während Sparsamkeit steht und der Weg getragen ist, belebt RSR ihn mit dem Horn und
verliert 750 Punkte, ohne dass die Sicherheit steigt.
Ort: Nutzung des Horns außerhalb eines Kampfs (Horn der Rückkehr, Regel 1).
Nächster Schritt: Konstruktion im Konzept prüfen, Code in Schritt 3.
Konzept 21, „Horn der Rückkehr“.

### Crucible: Reserve des Unterbrechers mit Brett-Maximum und erst nach dem ersten Zauber · N

Im ersten Lauf eines Bretts hält RSR den einzigen Seelen-Begleiter nicht zurück; auf Brett 4 fehlt er im Kampf des
Administrators, und Confound verwirrt dich 12 s. Danach hält das Maß des ganzen Bretts ihn auch in leichten Kämpfen
vom Horn.
Ort: Reserve, Stufe 3 (K11).
Nächster Schritt: Konstruktion im Konzept prüfen, Code in Schritt 3.
Konzept 21, „K11 – Begleiter über das Brett planen“.

### Crucible: Flächen auf Abaddon ohne Grenze seiner LP · N

Sinken die LP des abaddon piece unter einen deiner Flächentreffer, tötet eine Fläche ihn vor dem letzten Morpho; der
Tod jedes weiteren Morpho verwirrt dich.
Ort: Zielwahl im Drachen-Kampf, Brett 5 (K12, Morpho und Abaddon).
Nächster Schritt: Konstruktion im Konzept prüfen, Code in Schritt 3.
Konzept 21, „K12 – Tötungsregeln der Bretter“.

### Crucible: Guerrilla Tactics des Feiglingsmessers nicht gewogen · N

Nach einer Flucht gibt das Feiglingsmesser +18 % Schaden und +4 % Ausweichen; die Skala wiegt beides mit 0 und kann
das Messer verkaufen oder tauschen.
Ort: Skala für Ausrüstung, Stufe 2.
Nächster Schritt: Konstruktion im Konzept prüfen, Code in Schritt 3.
Konzept 21, „Wirkungen außerhalb der Skala“.

### Crucible: getragener Blink unterschätzt sein eigenes Teil · N

Treffer, die ein getragener Blink aufhob, fehlen in der Trefferfolge; Verkauf und Tausch wiegen Trugweste und
Windschild zu niedrig, und nach einem Tausch landen die zuvor aufgehobenen Treffer.
Ort: Bewertung der Status bei Treffer und Block.
Nächster Schritt: Konstruktion im Konzept prüfen, Code in Schritt 3.
Konzept 21, „Wirkungen außerhalb der Skala“.

### Crucible: Wurf für den fallenden Begleiter unter Gegenstandsbonus anders gewogen als sein Trank · N

Unter einem Gegenstandsbonus geht ein Trank für einen Begleiter, der vor dem nächsten Webfenster fiele, ein
Schadensgegenstand, der ihn retten würde, nicht; der Begleiter fällt, und der Lauf verliert Keine Verluste und
Unversehrte Bestien. Ort: Der Begleiter vor dem Wert, Grenzen (K8, Regel 13). Nächster Schritt: Konstruktion im Konzept
prüfen, Code in Schritt 3. Konzept 21, „K8: Gegenstände des Bretts“.

### Crucible: Trankmarke des Begleiters ohne zusammenfallende Treffer mehrerer Angreifer · N

Halten ihn mehrere Gegner, deren Schlagabstand länger ist als der Vorlauf, und liegen seine LP zwischen Rate mal GCD und
der Summe ihrer Einzeltreffer, bekommt er keinen Trank und fällt, wenn die Treffer zusammenfallen. Ort: K8, Regel 7,
Warum der Verlust je Sekunde. Nächster Schritt: Konstruktion im Konzept prüfen, Code in Schritt 3. Konzept 21,
„K8: Gegenstände des Bretts“.

### Crucible: Endfenster für Heilung, Schaden und Stärkung zählt je Art getrennt · N

Hält er im Endkampf Heil-, Schadens- und Stärkungsgegenstände, beginnen ihre Fenster je nach eigener Zahl und teilen
dieselben GCDs; was in der Reihenfolge hinten steht, verfällt am Ende. Ort: Über das Brett, Heilung, die keiner mehr
braucht (K8, Regeln 1 und 13). Nächster Schritt: Konstruktion im Konzept prüfen, Code in Schritt 3. Konzept 21,
„K8: Gegenstände des Bretts“.

### Crucible: Score angeboten nach der Chance statt nur gemessen ungefährdet · N

Steht auf einem Brett kein Begleiter am Cap, bietet RSR Score schon an, wenn ein kleinerer Kader in mehr als der
Hälfte der gezählten Läufe getragen hätte; bis knapp die Hälfte der Läufe in dieser Größe endet mit Sturz oder
Niederlage, obwohl seine Vorgabe dafür „absolut sicher“ verlangt.
Ort: Angebot von Score.
Nächster Schritt: Code in Schritt 3.
Konzept 21, „Angebotene Ziele (A821)“.

### Crucible: Level nach dem Höchstrang übernimmt die Chance von Score · N

Stehen alle Begleiter auf 25 und bleibt das Ziel auf „Level“, spielt RSR einen Kader mit bis knapp 50 % Sturz- oder
Verlustrisiko; seine Vorgabe nach dem Höchstrang schließt große Gefahr durch gefallene Begleiter aus.
Ort: Größe unter Level ohne Begleiter unter Rang 25.
Nächster Schritt: Code in Schritt 3.
Konzept 21, „Leveln“.

### Masked Carnivale: Immunitätssperre sperrt Spucksardine gegen stichimmune Gegner · N

Mit der Immunitätssperre (ab Werk an) unterbricht RSR Golden Tongue der Schleime auf Stufe 2 und Guimauves auf Stufe 9
nicht, weil Spucksardine ein Stichangriff ist und diese Gegner gegen Stich immun sind; ihr Schaden steigt, obwohl der
Satz der Stufe Spucksardine ins Set schreibt.
Ort: Immunitätssperre im Masked Carnivale.
Nächster Schritt: Konstruktion im Konzept prüfen, Code in Schritt 3.
Konzept 22, „Schwäche und Immunität der Stufe“.

### Masked Carnivale: Ersatz für ein Beispiel nur nach Element und Abklinggruppe · N

Stufe 32: „Apply“ deckt den nötigen physischen Sofort-Füllzauber mit einem magischen oder einem mit Wirkzeit; beim
Kreisen um Goldor fällt kein Schaden. Stufe 12: Ein gelernter Stun, der nicht Faze ist, gilt als fehlend.
Ort: Deckung eines Punkts im Satz der Stufe.
Nächster Schritt: Konstruktion im Konzept prüfen, Code in Schritt 3.
Konzept 22, „Satz je Stufe aus den Stufenführern“.

### Masked Carnivale: „Apply“ kann das Grundset ersetzen · N

Bei vollem Set ersetzt „Apply“ von hinten jeden Zauber, den die Stufe nicht nennt, auch Heilung, Äther-Mimikry oder
Spucksardine; auf Stufe 30 fehlte dann gegen Siegfried die Heilung.
Ort: Schreiben des Satzes.
Nächster Schritt: Konstruktion im Konzept prüfen, Code in Schritt 3.
Konzept 22, „Satz je Stufe aus den Stufenführern“.

### Tiefe Gewölbe: Elder-Magicite fehlt in der Rettung · N

Allein in der Himmelssäule ab Stockwerk 31, nur Elder-Magicite im Bestand: Fällt der Spieler gegen Normalgegner in die
kritische Klasse, setzt RSR keinen Stein, und er stirbt, obwohl Elder ihn mit 10 s Unverwundbarkeit gerettet hätte.
Ort: Rettung mit den Steinen des Gewölbes.
Nächster Schritt: Konstruktion im Konzept prüfen, Code in Schritt 3.
Konzept 23, „Tiefe Gewölbe: Magicite, Demiklone und Weihrauch“.

### Startwerte über Teildateien: unter Windows ungeprüft · N

Liest ein statischer Startwert über eine Teildatei hinweg und ist nur die Reihenfolge unter Windows falsch, sind Gate
und CI grün, und bei ihm fällt nach dem Laden die Klasse aus, bei `DataCenter` oder `StatusHelper` RSR als Ganzes.
Ort: Sperre CS8600 bis CS8604 nur unter Linux; Syntaxmessung der Startwerte einmalig.
Nächster Schritt: Konstruktion im Konzept prüfen, Code in Schritt 3. Konzept 24,
„Prüfungen der Struktur und Messung im Kampf“.

### Dokumentprüfung: Verweis „Konzept NN, Kn“ ohne Titel ungeprüft · N

`check_concept_refs.py` prüft nur Verweise mit Titel in Anführungszeichen; „concept 01, K12“ liest es nicht. So standen
drei Codekommentare und neun Begründungen in `fixed_values.json` auf Konzept 01, obwohl K12 seit dem Umzug des Crucible
in Konzept 21 steht (berichtigt am 18.12.2026, A1161). Wer der Angabe folgt, sucht die Tötungsregeln der Bretter in der
falschen Datei. Ort: `check_concept_refs.py`. Nächster Schritt: ein Verweis „Konzept/concept NN, Kn“ zählt als
gefunden, wenn Datei NN einen Titel „Kn –“ führt; Selbsttest mit dem Fall „concept 01, K12“. Konzept 20, „Wie die
Ordnung gehalten wird“.

### Dokumentprüfung: Zitate über einen Zeilenumbruch ungeprüft · N

D3 liest jede Zeile für sich: Ein englisches Zitat, das über einen Zeilenumbruch läuft, prüft es nie. Ein umbenanntes
Optionslabel oder eine geänderte Spurzeile bleibt so im Konzept stehen, und wer danach sucht, findet sie im Fenster
nicht. Am 18.12.2026 liefen 111 Zitate über einen Umbruch, die keinem Text des Codes gleichen und nicht in der Liste
der fremden Zitate stehen. Ort: `check_doc_currency.py`, D3. Nächster Schritt, zu Beginn von Schritt 3: D3 liest jeden
Absatz verbunden (Zeilen eines Codezauns und zwei Listenpunkte getrennt, die Wörter eines solchen Zitats nicht als
Prosa) mit Selbsttestfällen, die am heutigen Stand anschlagen; dann jedes der 111 Zitate mit Quelle in die Liste oder
gegen den Code berichtigt. Konzept 20, „Aktualität der Dokumente“.

### refscan: läuft nur beim Upstream-Sync · N

Eine neue Fassung von ECommons, RebornMaterial oder Dalamud.NET.Sdk über das Prüfskript der Abhängigkeiten, oder eine
neue Dalamud-Verteilung, erreicht ihn ohne `refscan`; ein fehlender Member wirft erst im Spiel, auf dem Pfad, der ihn
ruft. Ort: `.github/tools/refscan`, Pre-Push-Gate, Skill `upstream-sync`.
Nächster Schritt: Konstruktion im Konzept prüfen, Code in Schritt 3. Konzept 24,
„Referenzen fertig gebauter Bibliotheken gegen Dalamud“.

### PvP: Guard unter Hardened Scales und Schutz-Limit-Break an der Guard-Schwelle · N

Eine Viper unter Hardened Scales nimmt an der Guard-Schwelle 50 % statt 1 % des Schadens, weil Guard dort ausgelassen
wird; ein Schutz-Limit-Break geht schon an der Guard-Schwelle, nicht erst bei drohendem Tod, und verbraucht die Leiste
für einen Treffer, den Guard abfinge.
Ort: `GuardWastedStatuses`, Limit-Break-Pfad in PvP.
Nächster Schritt: Konstruktion im Konzept prüfen, Code in Schritt 3.
Konzept 25, „PvP: Gemeinsame Aktionen“.

### PvP: Undead Redemption gilt als Unverwundbarkeit · N

RSR lässt einen gegnerischen Dunkelritter unter Undead Redemption 10 s lang aus, während er sich mit jeder
Waffenfertigkeit heilt; der sichere Kill nach Ablauf geht verloren.
Ort: Zielwahl in PvP, „Ignore invincibility in PvP“.
Nächster Schritt: Konstruktion im Konzept prüfen, Code in Schritt 3.
Konzept 25, „PvP: Wechselwirkungen und Synergien“.

### PvP: Purify löst Bind nicht, obwohl Bind jede Bewegungsaktion sperrt · N

Ein gebundener Spieler in einer gegnerischen Fläche kommt weder zu Fuß noch mit seiner Fluchtaktion heraus, und RSR
löst Bind nicht, obwohl das MP reicht.
Ort: Purify in `TryPvPEmergency`.
Nächster Schritt: Konstruktion im Konzept prüfen, Code in Schritt 3.
Konzept 25, „PvP: Gemeinsame Aktionen“.

### PvP: Full Swing stößt das Ziel 30 Yalm weg · N

Der Tank entfernt Guard und stößt das Ziel im selben Zug aus der Reichweite seiner Nahkämpfer; die 4 s ohne Guard nutzt
kaum jemand.
Ort: Tank-Rotationen in PvP, Full Swing.
Nächster Schritt: Konstruktion im Konzept prüfen, Code in Schritt 3.
Konzept 25, „PvP: Wechselwirkungen und Synergien“.

### Bewegungssperre: Gefahr, die weder BossMod noch RSR am eigenen Ort erkennt · N

Bei Sammeln, Verteilen oder einem Stellungswechsel ohne Fläche unter ihm hält die Sperre ihn bis zum Gleitfenster,
obwohl der bindende Optionstext sagt, sie halte nie in Gefahr. Nächster Schritt: Loop zur Erkennung solcher Mechaniken.
Konzept 03, „Bewegungssperre beim Wirken und die KI von BossMod“.

### Zauberbeginn vor dem eigenen Gehen: mit Bewegungssperre und Schwelle über dem Median · N

Mit eingeschalteter Bewegungssperre greifen Vorlauf und Pause nicht, und ein Zauber bricht in Gefahr wie ohne Regel;
der Median als Schwelle lässt rund die Hälfte der erreichbaren Brüche durch. Nächster Schritt: Loop zur Konstruktion im
Konzept. Konzept 03, „Zauberbeginn vor dem eigenen Gehen: gelernter Vorlauf und Pause“.

### Geteiltes Leid: Bedingung 5 nicht je Kandidat · N

Bei drei und mehr Tanks in der Gruppe kann ein Tank mit zu wenig LP Empfänger von Geteiltem Leid werden.
Ort: Zielwahl von Geteiltem Leid.
Nächster Schritt: Bedingung 5 als Filter; Code in Schritt 3.
Konzept 09, „Tankwechsel nach einem Tankbuster: Geteiltes Leid auf den anderen Tank“.

### Verweisprüfung: ein auf zwei Kommentarzeilen umbrochener Konzeptverweis bleibt ungeprüft · N

`check_concept_refs.py` liest „concept NN, "Titel"“ nur innerhalb einer Zeile. Gemessen am 18.12.2026: Derselbe
Verweis in `DRK_Reborn.HealTarget.cs`, nach „concept 10,“ umbrochen, fiel aus der Zählung (482 → 481), ohne Meldung;
ein Titel, der danach verrutscht, bliebe unentdeckt, und die Stelle zeigt den Leser auf einen Abschnitt, den es nicht
mehr gibt. Nächster Schritt: Verweise über Zeilengrenzen eines Kommentarblocks lesen, Selbsttest mit umbrochenem
Verweis (falscher Titel muss anschlagen), dann den Bestand nach solchen Stellen messen. Konzept 20, „Aktualität der
Dokumente“.

## Offene Arbeit

### Living Dead: Vorbedingung 1b (Heilkapazität für Walking Dead) ohne Messung · N

Mit `WithholdHealingForLivingDead` an hält RSR die Heilung des Dunkelritters unter Living Dead zurück; kann die Gruppe
die Heilmenge für Walking Dead nicht aufbringen, stirbt er am Ende von Walking Dead, statt in Living Dead geheilt zu
werden, sofern die Vorbedingung 1b nirgends gelesen wird.
Ort: Living-Dead-Rückhaltung (`StatusHelper.InDeathTriggerWindow`, `ObjectHelper.IsHeldForDeathTrigger`).
Nächster Schritt: In Schritt 3 am Code bestimmen, ob Fall 1b gelesen wird; fehlt er, Konstruktion und Preis im Konzept.
Konzept 09, „Die Living-Dead-Rückhaltung“.

### Sperrstatus ohne Ende: Plan und Rotation lesen ihn verschieden · N

Ein Status, der jede Aktion sperrt und keine Restzeit nennt, gilt im Tankbuster-Plan als jetzt endend, in der Sperre
der Rotation als endlos; trifft die erste Lesart zu, versucht der Plan unter einer dauerhaften Sperre in jedem Durchlauf
neu, trifft sie nicht zu, fällt er unter „Sperre über das Ende des Wirkens hinaus“ und hält nichts zurück.
Ort: `StatusHelper.PlayerAbilitiesLocked`, Tankbuster-Plan.
Nächster Schritt: am Code klären, welche Restzeit der Plan liest, und beide Konzepte auf den geltenden Stand bringen.
Konzept 09, „Spielerweite Sperre und Frist“; Konzept 03, „Status, die die eigenen Aktionen sperren“.

### Hilfe für das Ziel eines Tankbusters: Maske der Vorhersage nur für dich gelesen · N

Sagt nur BossModReborn einen Tankbuster auf den anderen Tank voraus, bekommt er keine Hilfe der Tanks und keine
Einzelabwehr der Heiler: Die Erkennung liest aus der Maske nur deinen Platz.
Ort: `DataCenter.IsTankbusterAimedAt`, Maske des ersten Eintrags.
Nächster Schritt: am Code und an BossModReborns `PartyState` klären, ob die Plätze 1 bis 7 den Mitgliedern zuzuordnen
sind; dann die Hilfe auf das genannte Mitglied.
Konzept 09, „Hilfe für das Ziel eines Tankbusters“.

### Herkunfts-, Fassungs- und Datumsangaben in den Regeln

Seine Frage vom 16.12.2026, gestellt mit „danach“ (nach der laufenden Prüfung aller Konzepte): „was sollen solche
hinweise in den regeln, die auf ursprünge verweisen und auf regelversionierungen oder datum? … Was hilft das bei der
regeleinhaltung?“, am Beispiel der Zeile „Ausgang: Fassung V5i …“ unter der REGEL in `CLAUDE.md`. Ohne Wirkung im
Kampf; jede solche Angabe kostet Kontext in jeder Sitzung. Nächster Schritt: ihm die Frage beantworten (welche Angabe
eine Entscheidung beim Arbeiten ändert, welche nicht); danach, was er dazu aufträgt. Maßstab: `regeldateien.md`
(„Jede Regel hier ändert eine Entscheidung beim Arbeiten“).

### Limit Break bei Shinryu (Unreal) wird nicht ausgeführt · N

Sein Auftrag vom 16.12.2026, mit „danach“: „herausfinden, warum der limitbreak bei unreal shinryu immer noch nicht
funktioniert. was ihn daran hindert, ausgeführt zu werden.“ Lage (seine Angabe): Beschwörer auf dem Rücken von
Shinryu, der Limit Break soll auf Shinryu in der Mitte gehen und ihn samt beiden Flügeln treffen. Im Kampf: Der
Limit Break fällt nicht, die Phase dauert länger oder scheitert. Material: seine Uploads vom 16.12.2026
(ACT-Mitschnitte, `DefenseTrace.log`, Plugin-Konfigurationen). Nächster Schritt: Ursache am Mitschnitt und an der Spur
belegen, erst dann Konzept 03 („Limit Break allein“), dann Code.

### Überflüssige Heilungen: Schwelle, Umfang, Mana und oGCD-Vorrat · N

Sein Auftrag vom 16.12.2026: „generell mal prüfen, wieviele heilungen überflüssig waren. ich habe heilungen gesehen,
obwohl alle gruppenmitglieder über den schwellenwerten lagen. ich habe glockenspiel gesehen, wo ein einfacher
gruppenhot ausgereicht hätte. heilungen nach heilschwelle und umfang beurteilen. es muss manaeffizient sein, darf aber
auch die ogcds nicht sinnlos verschwenden, da man diese für spontane heilungen benötigt“. Im Kampf: verschwendetes
Mana und verbrauchte Fähigkeiten, die bei einem plötzlichen Treffer fehlen. Material: die Uploads vom 16.12.2026.
Nächster Schritt: jede Heilung der Mitschnitte gegen die Heilschwellen und den Bedarf messen (Überheilung, Stand der
Gruppe davor, kleinstes ausreichendes Mittel), dann Konzept 07 und 08, dann Code.

### Plugins, die einen Limit Break verhindern können

Sein Auftrag vom 16.12.2026, „am ende“: Recherche, welches der bei ihm aktivierten Plugins (seine
`dalamudConfig.json`, Plugin-Konfigurationen) einen Limit Break verhindern kann, am Fall des Beschwörers bei Shinryu
(Unreal). Nächster Schritt: Liste der aktivierten Plugins aus dem Upload, je Plugin am Quelltext prüfen, ob es
Aktionen abfängt, sperrt oder Ziele ändert.

### Beschwörer: Searing Flash außerhalb der Demi erst nach Searing Light · N

Fällt Searing Light außerhalb einer Demi und kommt keine Demi vor dem Ende von Ruby's Glimmer, wirkt RSR Searing Flash
erst im letzten Fenster, rund 10 s nach dem Ende von Searing Light: je Auftreten 35 Potenz aus dem eigenen Buff
weniger, dazu der Teil fremder Buffs. Nur mit weiteren Beschwörern. Nächster Schritt: Optionen mit Nullvariante, Preis
der frühen Lage, dann Konzept 01, dann Code. Konzept 01, SMN, „Searing Flash vor dem Ende von Ruby's Glimmer“.

### Maschinist: Reassemble unter liegendem Buff und im eigenen Trankfenster · N

Zwei Fälle ohne fremdes Verhalten sind in Konzept 17 offen: unter einem liegenden Gruppenbuff Reassemble auch auf Drill
(O5) und eine Ladung für den eigenen Trank unter Wildfire. Im Kampf: höchstens ein Reassemble mehr im Buff je zehn
Minuten (O5, Modell), der Preis gegen mehrere Ziele nicht gerechnet; für den Trank nichts gerechnet. Nächster Schritt:
voller Loop am Modell (`reassemble_buff_model.py`, um das Trankfenster erweitert; mehrere Ziele, weil Chain Saw und
Excavator den garantierten Treffer auf mehrere legen), dann Konzept 17, dann Code.

### The Blackest Night im Pull: Sperre für jede Minderung, offene Lagen · N

Konzept 10 nennt als Umfang seiner Vorgabe („steht die Barriere, keine Schadensminderung“, Gruppenpull) jede eigene
Minderung ohne Überlebensgrund; gebaut sind nach dem Konzept nur Reflexion und Abtausch. Im Kampf: Fällt nach der
Barriere Dark Mind, Oblation oder Dark Missionary, braucht sie mehr Strom zum Bruch und läuft eher aus – 3000 MP ohne
Dark Arts. Nächste Schritte, in dieser Folge: (1) in Schritt 3 am Code messen, was bei stehender Barriere fällt, und die
Sperre auf Oblation auf sich, Dark Mind und Dark Missionary ausdehnen; (2) die Regel für die Minderungen anderer Jobs
auf dem Träger im Loop prüfen (Stufen „alle“ und „Rolle“); (3) die Spurzeilen „broke (Dark Arts)“ gegen ausgelaufene
Barrieren in seinen Uploads auswerten – sie beantworten die tragende Annahme der Messung (Pullende, Ende einer
Betäubung), die Dauer seiner Pulls und ob die Voreinstellung besser abschneidet als `WheneverDefensesOpen`; (4) offene
Lagen im Loop: die Barriere auf die Auto-Angriffe eines Bosses, die Barriere im Countdown als zweiter Tank oder gegen
schwache Auto-Angriffe, die Barriere bei einem gemessenen Tankbuster außerhalb des billigsten Bündels (sie kostet beim
Bruch keine MP), die Barriere unter einer großen Minderung, wenn der gemessene Strom sie trotzdem bräche (berührt seine
Vorgabe „allein“ – nur als Vorlage). Konzept 10.

### Bewegung in die Seite: Höchstweg, Kampf ohne BossMod-Modul, Fehlschläge ohne Bezug zum Schritt · N

Seine Vorgabe ist die minimale Bewegung an der Kante („zittern“). Nach Konzept 02 öffnet das Fenster aus jeder
Stellung, auch von vorn (bei 5 y Abstand bis 11,8 y Weg um das Ziel), verlangt kein BossMod-Modul des Kampfes, und die
Selbstkontrolle zählt auch Treffer und Verfehlen, die der Schritt nicht verursacht. Im Kampf: Er läuft für 60 Potenz
um den halben Gegner; ohne Modul kann der Schritt in eine Fläche führen, erst der Treffer stellt ab; ein Marker auf
ihm stellt die Bewegung für den ganzen Boss ab. Nächste Schritte: (1) in Schritt 3 am Code messen, was das Fenster
begrenzt und was als „dreht sich mit“ gilt; (2) im Loop: Höchstweg aus Kantenpuffer und Abstand, Voraussetzung „Modul
des Kampfes aktiv“ (am BossMod-Quelltext belegen, was die Karte ohne Modul führt), Fehlschlag nur bei Treffern, die
die alte Stellung nicht genommen hätte, Vorlaufzeit von einem Meldetakt, Spurzeile für die Stellung nach dem Fenster
(tragende Annahme T2); ein Messweg für P4 (seine Eingabe überstimmt BossMods Bewegung). Konzept 02, „Anforderungen“
P1, P4 und P6, „Tragende Annahmen“.

### Revolverklinge: Feindseligkeit unter Stufe 72 und am einzelnen Gegner · N

Unter Stufe 72 zählt die Rotation die Gegner nicht: Burst Strike, Sonic Break und die Gnashing-Fang-Kette stehen vor
der Flächen-Combo. Im Kampf: In stufensynchronen Dungeons bis Stufe 71 gehen unter No Mercy die meisten GCDs auf einen
Gegner, die übrigen laufen zu Heiler und Schadensausteilern – sein Hinweis vom 31.10.2026 besteht dort fort. Der Teil
„bei einzelnen Gegnern“ des Hinweises hat keine belegte Ursache. Nächste Schritte: (1) Loop für Stufe 30 bis 71:
Gegner zählen und ab drei die Kette nicht beginnen, gegen den Preis (Stufe 60–69: 1500 gegen 1170 Potenz bei drei
Gegnern; 70–71: 2280); (2) in Schritt 3 am Code prüfen, ob Royal Guard in jeder Lage gehalten wird (nach Tod, nach
Stufensynchronisation, neben einem zweiten Tank). Konzept 01, „GNB“, „Feindseligkeit im Pull: Patronen in der Fläche“.

### Tanks: Optionen, Falsifikation und Anforderungen der Flächenregeln · N

Die Lohn-Schwellen der Ausgaben in der Fläche (Krieger, Dunkelritter), die Flächen-Combo ab zwei Gegnern und die
Patronen der Revolverklinge im Pull greifen ins Spielgeschehen ein (welcher GCD welchen Gegner trifft, wer
Feindseligkeit hält), ohne Optionen mit Nullvariante, Falsifikation und Anforderungen mit Messweg. Im Kampf: Ob die
Feindseligkeit auf dem zweiten und dritten Gegner unter Inner Release hält, ist ungemessen. Nächster Schritt: je Regel
Optionen, SWOT und die drei Hypothesen nachtragen, Messweg festlegen (Anteil der GCDs auf Nebenzielen im Pull aus
seinen Mitschnitten). Konzept 02, „Ausgaben in der Fläche erst, wo sie mindestens so viel bringen“; Konzept 01, „GNB“.

### Tanks: Flächen-Combo ab zwei Gegnern · N

Alle vier Tanks wirken ihre Flächen-Combo ab zwei Gegnern, die Referenz ab drei. Im Kampf: Gegen genau zwei Gegner
kostet das je Füll-GCD 110 (Krieger), 107 (Dunkelritter) und 120 (Revolverklinge) Potenz, beim Paladin nichts, und
hält dafür den zweiten Gegner. Nächster Schritt: Herkunft der Zahl messen (Upstream oder Fork, Datum) und die Bilanz
im Loop ziehen – auch für den Krieger zwischen Stufe 72 und 79, wo Chaotic Cyclone als sicher kritischer Direkttreffer
gegen Fell Cleave nur nach Potenz verglichen wird. Konzept 02, „Identisch in allen vier“ (Tanks), Punkt 3, und
„Ausgaben in der Fläche erst, wo sie mindestens so viel bringen“.

### Nahkämpfer: Wahl nach Stellung gegen Verstärkung der anderen Aktion · N

Konzept 02 legt fest, dass eine Verstärkung der anderen Aktion der Stellung vorgeht, wo sie mindestens den
Positionsbonus bringt (Schnitter Enhanced Gibbet/Gallows, Viper-Gift). Ob die Rotationen das halten, ist nicht
dokumentiert. Im Kampf: Ein Schnitter, der an einer Seite stehen bleibt, wirkte sonst immer dieselbe unverstärkte
Aktion, 560 statt im Mittel 590 je Reaver-GCD; bei der Viper 400 statt 440. Nächster Schritt: in Schritt 3 am Code
prüfen, bei Abweichung beheben. Konzept 02, „Positionals: wo stehen, wer bewegt, wann True North“, Grundlagen.

### Weiser: „Use GCDs to heal“ ab Werk aus · N

Beim Weisen steht der Schalter ab Werk aus; neben einem lebenden zweiten Heiler heilt er per GCD dann nur ein Mitglied
in der kritischen Klasse. Beim Astrologen wurde dieselbe Voreinstellung umgestellt, weil ihr Grund das Verhalten eines
anderen Spielers war (A433); für den Weisen nennt kein Eintrag einen Grund. Nächster Schritt: Loop nach der Regel zu
Voreinstellungen (Konzept 18), Herkunft der Voreinstellung messen. Konzept 18, „Sachstand“.

### Weiser: Kardion bei Aggro auf einem Nicht-Tank · N

Kardion folgt der Aggro nur unter Tanks. Lebt ein Tank, und die Gegner zielen auf einen Heiler oder Schadensausteiler,
heilt Kardion nach der Liste den Tank, der nichts nimmt; das Mitglied mit der Aggro lebt von den Heilschwellen allein.
Nächster Schritt: Loop nach seiner Vorgabe zur Heilpriorität (Konzept 07), Rang zwischen Tank und Nicht-Tank, Preis
eines Wechsels; dann Code. Konzept 01, „SGE“, „Kardia folgt der Aggro“.

### Blaumagier: geteilte Abklingzeiten, Rückstoß und Schaden über Zeit im Fenster · N

Konzept 01 nennt für den Blaumagier offene Lagen: Matra-Magie nimmt unter Tank- und Heiler-Mimikry Drachenkraft und
Engelspeise die gemeinsame Abklingzeit; Zermalmender Geist stößt im Rudel 10 Yalm zurück; Perpetueller Strahl vor
Blankem Messer ist ungemessen; Ewige Flammen und Zauberatem kennen keinen zweiten Blaumagier und keine Verstärker beim
Legen; die Mondflöte nimmt das erste lohnende Fenster statt des besten; der Rang unter mehreren Zaubern, die die
Schallwelle schlagen, ist nicht festgelegt; ein kritischer Direkttreffer lehrt „untot“. Im Kampf: der Tank ohne
Drachenkraft vor dem Tankbuster, ein Gegner aus dem Rudel gestoßen, Schaden über Zeit ohne den Zuschlag des Fensters,
Heiligenstrahl mit 100 statt 210; Quasar (gleiche Abklingzeit wie Gewissenstritt, 300, ohne Bewegung) bleibt
ungenutzt; das Fenster der Mondflöte zählt Pitsche, patsche unter Regen mit 500 statt 1000. Nächster Schritt: je Lage Loop mit Rechnung aus den Wirktexten, in Schritt 3 gegen
den Code. Konzept 01, Blaumagier.

### Konzept 01: Optionen und Falsifikation für eingreifende Regeln · N

Für Kardia, Deployment Tactics, Mana-Brunnen, die Blaumagier-Regeln aus A940 bis A946 sowie W1 bis W4, C1 bis C3 und
R1 des Beastmasters fehlen Optionen mit Nullvariante oder die Falsifikation; unter den Schadensregeln für Life Surge
(DRG), das Ende des Wartens beim Beschwörer, Hypercharge gegen Trash (MCH) und den Tanzpartner (DNC) beides, für Ifrit
vor (SMN) und die Opener-Prioritäten (PCT) die Optionen; für den Ansturm der Tanks (Konzept 02) Optionen, Falsifikation
und Messweg, für die Pflege auf dem Tank im Pull (Konzept 02) die Optionen, für Searing Flash vor dem Ende von
Ruby's Glimmer (SMN) beides. Im Kampf: Eine Regel, deren
Alternativen nie gerechnet wurden, kann eine bessere übersehen, etwa wen Kardion heilt, wann ein Horn den GCD
verschiebt oder ob Life Surge im Burst einen größeren Treffer findet.
Nächster Schritt: je Regel Optionen, SWOT im Kampf und die drei Hypothesen nachtragen; Messwege der Anforderungen, die
unbelegt sind, festlegen. Konzept 01, „Anforderungen und tragende Annahmen“; Konzept 02, „Ansturm der Tanks im Kampf“
und „Pflege auf dem Tank im Pull“.

### Crucible: Serum gegen Zustände, die nur manchmal sperren, vor der Skala nicht gewogen · N

Der Laden kauft in Schritt 4 Seren gegen Zustände, die nur manchmal sperren (Paralyse), vor der Skala, und K8 setzt sie
ein (P2). Ob dieser Schutz einen Platz und seine Marken vor einem Heilgegenstand verdient, ist nicht gewogen. Im Kampf:
je Serum gegen Paralyse ein Platz und seine Marken, wo ein Heilgegenstand mehr gebracht hätte, oder ohne Serum eine
gesperrte Aktion in einem Kampf mit Paralyse. Nächster Schritt: den Anteil gesperrter Aktionen unter Paralyse an seinen
Mitschnitten messen und gegen den Wert eines Heilgegenstands auf der Skala wiegen. Konzept 21,
„Zwei Läufe auf Brett 3 am 05.12.2026 abends“, *Was gilt (Behebung)*, P2.

### Konzept 21: Anforderungen und tragende Annahmen; Loop-Ertrag für K1 bis K8, K10 bis K14, K16, K17, Horn und Wirkungen außerhalb der Skala · N

Konzept 21 führt keinen Abschnitt „Anforderungen und tragende Annahmen“ (seine Vorgaben → Kriterium → Stelle → Beleg →
Messweg); K9 hat seinen, K10, K11, K13, K14, K16 und das Horn der Rückkehr nicht, obwohl Rast, Kaufliste, Weg, Hornwahl,
Futter, die Reserve der Begleiter (sie hält Zähnefletschen von einem knappen Endkampf-Heiler zurück) und das Zurückholen
eines Begleiters in den Kampf eingreifen; die Bonusregeln von K15 führen ihre Kriterien nur im Text. Die Tabelle unter
„Ziel des Laufs“ führt seine Vorgaben zu „Wirkungen außerhalb der Skala“ (06.12.2026), zum Horn (06.12.2026) und zu K17
(07. und 18.11.2026) nicht, ebenso nicht seine Vorgaben vom 07.11.2026 zu „Über das Brett“ (nichts verfällt nach dem
Endkampf, Synergien der Gegenstände, Ausrichtung auf die Summe der anstehenden Kämpfe), seinen Hinweis zum Rückstoß und
die Erhebung der Wechselwirkungen zu Beginn; ihre Zeilen Z17 bis Z20, Z24 und Z30 zu „Plätze über das Brett“ nennen
unter „Stelle“ Code statt der Konzeptstelle; und K12 nennt die tragende Annahme der Sanduhr – Death trifft als Kegel
unter 180° nur deine Halbebene – nur im Text. Optionen mit Nullvariante fehlen für K1 bis K6, K8, die Reserve und den
Unterbrecher (K11), die Campsite, den Laden und den Weg (K10), K16 und „Über das Brett“ (Heilung, die keiner mehr
braucht; Schaden dorthin; Zeitpunkt im Kampf; Rückstoß), eine Falsifikation mit allen drei Hypothesen für K1, K4, K5, K6
und K8; die tragenden Annahmen von K10 stehen nur verstreut als unbelegt (Gesamtanteil der Rast auf den übrigen
Brettern, Teilen eines ganz gefüllten Begleiters, der Höchstwert der Last unterschätzt den nächsten Lauf nicht). K6 hat
keine Zeile in der Tabelle unter „Ziel des Laufs“ und keine tragenden Annahmen (der Rückruf `[1, Platz]` trägt; der
größte gemessene Verlust je Einsatz bildet das Risiko ab); die Behebung vom 05.12.2026 (P1 bis P7) führt Gegenthesen nur
zu P2, P5 und P6, keine Optionen mit Nullvariante und keine drei Hypothesen. Die Tabelle unter „Ziel des Laufs“ hat
keine Spalte „Beleg“ und keine Zeilen für seine Vorgaben vom 15.11.2026 zu den angebotenen Zielen
(„leveln nicht mehr anbieten“, „bonus nur anzeigen, wenn absolut sicher“, der Mindestrang des nächsten Bretts) und zum
Knopf „Start“; ihre Zeilen Z11 bis Z25 und Z30 betreffen K8, den Laden (K10) und das Tempo und gehören zu deren Trägern,
die sie heute nicht nennen. „Angebotene Ziele (A821)“ und „Kader stimmt: Start statt Apply (A821)“ haben keine Optionen
mit Nullvariante, der Start keine Hypothesen (1) und (2), obwohl ein Fehlgriff auf einen Knopf des Spiels den Lauf
kostet. Im Kampf: Eine Regel, deren Alternativen nie gerechnet wurden, kann eine bessere übersehen, etwa ob ein Horn für
spätere Gegner wartet oder ob ein Grimoire vor einem ungemeldeten Treffer geht. Nächster Schritt: nach dem Audit aller
Teile von Konzept 21 den Abschnitt schreiben und je Regel Optionen, SWOT im Kampf und die drei Hypothesen nachtragen.
Konzept 21.

### Konzept 22: Optionen mit Nullvariante für die eingreifenden Regeln · N

Konzept 22 führt je Abschnitt Gegenthesen, aber keine Optionen samt Nullvariante und SWOT im Kampf für den Satz je
Stufe, das Schreiben, den Faktor der Schwäche, die Deutung der Kontrollfelder, die Mechanikpunkte aus dem Fließtext und
die Abdeckung jedes Gegners. Im Kampf: Ohne die Abwägung bleibt offen, ob eine einfachere Bauart dieselben Stufen
gewinnt oder eine andere mehr.
Ort: Konzept 22.
Nächster Schritt: je eingreifender Regel Optionen samt Nullvariante und SWOT im Loop nachtragen.
Konzept 22, „Anforderungen und tragende Annahmen“.

### Konzept 23: Optionen mit Nullvariante für Verwandlung, Pomander und Steine · N

Konzept 23 führt für Verwandlung, Pomander und Magicite, Demiklone und Weihrauch Gegenthesen und Verworfenes, aber keine
Optionen samt Nullvariante und SWOT im Kampf; die Gegnerkontrolle hat sie. Im Kampf: Ohne die Abwägung bleibt offen, ob
eine andere Bauart – etwa Steel nur gegen einen gemessen schweren Boss oder Witching vor Raising – weniger Läufe
verliert.
Ort: Konzept 23.
Nächster Schritt: je Abschnitt Optionen samt Nullvariante und SWOT im Loop nachtragen.
Konzept 23, „Anforderungen und tragende Annahmen“.

### Tabellenprüfung: Text direkt nach einer Tabelle wird zur Tabellenzeile · N

Eine Zeile, die ohne Leerzeile auf eine Tabelle folgt, setzt GitHubs Renderer (cmark-gfm) als weitere Zeile in die
Tabelle (gemessen mit cmarkgfm 2025.10.22, 18.12.2026); `check_md_tables.py` prüft diese Klasse nicht, und eine neue
Stelle bliebe unbemerkt. Im Kampf: keine Wirkung; ein Leser findet die Regel in einer Tabellenspalte zerrissen.
Ort: `check_md_tables.py`.
Nächster Schritt: Anforderung in Konzept 20, „Aktualität der Dokumente“, dann Fall und Selbsttest im Skript.
Konzept 20, „Aktualität der Dokumente“.

### Konzept 21: Strategien als Abschnitte gliedern · N

Die Strategien K1 bis K17 stehen als Listenpunkte, K3 über rund 150 Zeilen; das Verhängnis des Taurus steht unter K3,
obwohl es die Bewegung und den Laden betrifft, nicht die Zielwahl. K16 steht vor K15, K17 zwischen
„Wirkungen außerhalb der Skala“ und K12; das Horn der Rückkehr steht zwischen K13 und „Wirkungen außerhalb der Skala“,
das Messmittel der Heilung gegen den Bonus unter einer Heilregel; und „Gelernte Werte und der Rang der Begleiter“, den
K7, K10, K15 und K16 lesen, steht ohne Nummer zwischen den Strategien. Der Fall vom 05.12.2026 unter K8
(„Zwei Läufe auf Brett 3 am 05.12.2026 abends“) trägt Regeln anderer Strategien: P6 (Laden, K10), P7 und die Steigungen
der LP-Punkte (K15), den Wegtest vor dem Endkampf (Campsite, K10) und die Auswertung aller Brettläufe (Kampfdauern,
Synergien, gefallene Begleiter; K16). Die Größe unter Score steht unter „Ziel des Laufs“ in zwei Unterabschnitten
nacheinander (*Score auf dem Weg zu Legendary, Safe win mit Nachzüglern* nach der Hüllkurve, *Score mit Risiko, Safe win
nur auf gemessene Größen* nach der Chance), jeder mit eigener Rechnung für Brett 3; K7 steht zweimal, als Überblick *K7
– Kader vor dem Brett* mit Größe nach Punkten und Team einer Gattung und als „K7: Kader auf Wunsch“. Im Kampf: keine
Wirkung; wer eine Regel sucht, findet sie unter einem fremden Punkt nicht. Nächster Schritt: nach dem Audit aller Teile
von Konzept 21 je Strategie eine Überschrift, „Plätze über das Brett“ (Kauf, Beute, Schatz, Verkauf und Einsatz, heute
unter K8, Stufe 3) als eigener Abschnitt neben K8 bis K17, auf den K8, K10, K13 und K17 verweisen, Verweise nachziehen
(`check_concept_refs.py`). Konzept 21.

### Beastmaster: Brechende Welle ohne Stärkung · N

Brechende Welle ohne Stärkung zum Entfernen ersetzt in Nahkampfreichweite einen Kombo-GCD und kostet dort rund 70
Potenz je Einsatz; sie gehört nur dorthin, wo kein Glied der Axtkombo das Ziel erreicht. Ob die zweite Zeile hinter der
Axtkombo (Upstream 2fe925f41) nur dort greift, ist unbelegt. Nächster Schritt: in Schritt 3 am Code klären; greift sie
auch in Reichweite, nur außerhalb der Kombo-Reichweite zulassen. Konzept 01, Beastmaster, „Bestienkönnen nach Borgen“,
*Brechende Welle*.
### Beastmaster: offene Lagen beim Anfreunden und bei der Hornbelegung · N

Konzept 01 nennt offene Lagen: Der Einbruch des Gebiets zählt Kills fremder Spieler und macht A2 dann zu „sofort
markieren“; sichere Markierung mit Nachmarkierung vor dem Fall ist nicht geprüft; ohne Pakt erneut markierte Arten
kosten je Kill einen GCD; B5 zählt jede Fläche wie ein gesammeltes Rudel; der Rückzug unter Stufe 18 fehlt, obwohl er
B5 das Horn freimacht; eine Gefahr auf Stufe 50 gilt im Gebiet für immer; Lingering Vantage (60 s) verfällt im langen
Einsatz; die Aufzeichnung des Bestienbuchs wächst ohne Grenze. Im Kampf: Markierung bei vollen LP, weniger Pakte,
Schadensbegleiter fehlen, 500 weniger je Scheidendem Schlag. Nächster Schritt: je Lage Loop mit Rechnung und Modell,
in Schritt 3 gegen den Code. Konzept 01, Beastmaster.

### Beastmaster: Heilung und Schutz hinter Schadens- und Rufregeln · N

Ohne Heiler hält RSR die heilende Dressur hinter dem Abschluss und Rallying Cheer außerhalb einer Kette zurück, auch in
der Gefahr; der Ruf ohne Begleiter geht vor Beastskin, Gezieferpanzer, Seelenschmerz und Läuternde Asche; Scaleskin
„ohne Heiler“ ist mehrdeutig; bei gleichem Wert entscheidet zwischen heilendem und schützendem Begleiter die
Reihenfolge; Albtraum aus der Dressur und ein einzelner starker Angreifer zählen nicht für das Aufhalten. Im Kampf:
Heilung bis rund 40 s später, ein Rückstoß oder eine Wirkzeit des Gegners ein Fenster zu spät, eine Barriere ohne
Treffer verbraucht. Nächster Schritt: je Lage Loop mit Rechnung, Albtraum an einer Quelle belegen; in Schritt 3 gegen
den Code. Konzept 01, Beastmaster.

### Beastmaster: Schaden in den Regeln der Hörner und des Abschlusses · N

Schlussstich geht im Endkampf sofort, nicht spät mit Reserve (bis rund 66 s ohne Begleiter); W1 ist ohne Messung des
Begleiterschadens entschieden; neun Dressuren (450 bis 1.500) verlieren beim Verteilen der TP; der Abschluss zählt die
Gegner von jetzt, nicht die, die nach dem Warten leben; die Mischform der Hörner ist mit der gemessenen Sturzrate nicht
neu bewertet. Im Kampf: bis rund 3.200 Potenz je Endkampf, Abschlüsse auf weniger Gegner als gerechnet. Nächster
Schritt: je Lage Loop mit Rechnung, W1 an den Mitschnitten vom 11. und 14.11.2026 messen. Konzept 01, Beastmaster.

### Beastmaster: Schildansturm mit Ladungen gegen die Vorgabe zu Anstürmen der Tanks · N

Der Schildansturm geht ab Werk mit jeder Ladung als Schaden; seine Vorgabe vom 20.11.2026 lässt Anstürme mit Ladungen
nur hinter einer Option zu, weil die Ladung für den Weg zum nächsten Rudel fehlt, seine Vorgabe vom 04.11.2026 verlangt
den Schildansturm auf das Rudel. Upstream (8f258dbc5) hält ohne Begleiter draußen auf einen Gegner Ladungen zurück; wie
viele und wofür, ist unbelegt und gehört in dieselbe Frage. Im Kampf: nach einem Rudel keine Ladung für den Weg.
Nächster Schritt: Upstreams Halten in Schritt 3 am Code erheben, dann Vorlage an ihn
nach dem Loop (Problem, Empfehlung, Begründung, Plateau), nach Abarbeitung des TODO. Konzept 01, Beastmaster, W5.

### No-casting debuffs: nur gelistete Status, Wirkung beim Ablauf, 3 s und Auto-Angriffe · N

Unter der nicht gelisteten Pyretic-Zeile (und unter Causality bei einer Liste von vor Upstream 42cb3a7dd) drückt RSR
weiter, und jede Aktion kostet Leben; unter Extreme Caution gibt die Sperre den Druck mit dem Ende des Status frei, ab
dem laut Wirktext gestraft wird; die 3 s und das Ruhen der Auto-Angriffe über die ganze Dauer sind nicht hergeleitet.
Nächster Schritt: Loop zur Erkennung der ersten Art an jedem getragenen Status, zur Sperre nach dem Ende und zu den
Upstream-Werten. Konzept 03, „Status, unter denen nicht gehandelt werden soll“.

### Heiler: Ein DoT vor seiner Zeit – MP statt Restzeit, Gelehrter · N

Die Grenze R ≤ D/2 trennt nicht nach dem MP-Bedarf: Ohne Knappheit bleibt im Laufen ein GCD leer (Astrologe bis 135
Potenz), bei Knappheit gehen 400 MP für höchstens einen Füller, die der Heilung fehlen; der Gelehrte wendet die Regel
nicht an (höchstens rund 70 Potenz je Lauf-GCD). Nächster Schritt: Loop zum MP-Stand gegen den Bedarf als Maß, gegen
Konzept 07 und 11. Konzept 03, C6, „Ein DoT vor seiner Zeit“.

### Monk: Flächen-GCDs unter Perfect Balance ab zwei Gegnern · N

Nach den Wirktexten gewinnt die Fläche erst ab drei Gegnern (ohne Fury) oder vier (mit Fury); ab zwei verliert der Monk
je GCD rund 200 Potenz, drei GCDs je Perfect Balance. Nächster Schritt: Loop zur Schwelle über den Potenzvergleich, die
Stellung in 3 Yalm getrennt. Konzept 01, „MNK“, „Perfect Balance in der Fläche“.

### Samurai: Fernangriff beim Herankommen und in den ersten 15 GCDs · N

Die Warteregel rechnet Enpi ohne seine 10 Kenki und wartet zwischen 0,31 und 0,58 GCD zu lang (bis rund 80 Potenz je
Anlauf); in den ersten 15 GCDs eines High-End-Kampfs bleibt der GCD außer Reichweite ohne erhobenen Grund leer.
Nächster Schritt: Herkunft der 15 GCDs erheben, Loop zur Ressource in der Formel. Konzept 01, „SAM“, „Fernangriff“.

### Eigene Objekte bei ausgeschaltetem RSR · N

Ob `StatusHelper.NoteOwnedObjects` bei ausgeschaltetem RSR erhebt, ist nicht erhoben. Erhebt es nicht, zählt RSR nach
einem Begleiterwechsel bei ausgeschaltetem RSR den Status des alten Begleiters als fremd; der Beschwörer legt dann eine
zweite Ladung Schimmerschild auf einen stehenden Schild. Nächster Schritt: am Code messen, ob die Erhebung ohne den
Rahmen läuft; sonst Loop zum Ort der Erhebung. Konzept 03, „„Vom Spieler" heißt auch: von einem Objekt, das ihm gehörte“.

### Zielart nach Gefahr: Wiederbeleber, Schwäche und Gleichstand der Flächen widersprüchlich beschrieben · N

Konzept 03 teilt die Gefahr eines Gegners durch seine LP, gibt einem Wiederbeleber keinen Zuschlag und lässt bei
Gleichstand der Flächen einmal die Zielart, einmal „wenigste LP“ ordnen; Konzept 21 (K3) teilt durch die Zeit bis zum
Fall mit dem Zuschlag der Schwäche und zählt die LP eines Zurückgeholten zum Wiederbeleber. Im Kampf: Im Crucible fällt
ein Gegner mit Schwäche je nach Fassung vor oder nach einem gleich gefährlichen ohne, und die Lamia vor oder nach ihrem
Raise. Nächster Schritt: am Code (`EnemyDanger`, `DataCenter.DangerFirstAlone`) feststellen, was gebaut ist, und beide
Konzepte auf eine Fassung bringen. Konzept 03, „Zielart ohne Tank und Heiler“; Konzept 21, K3.

### Flächen um dich: Tanzabschlüsse und Tenka Goken außerhalb der Einstufung als Angriff · N

Einfaches Finale, Komplexes Finale, Tillana und Finalschritt (Tänzer, 15 y) und Tenka Goken (Samurai, 8 y) treffen
Gegner um dich, ihr Wirktext beginnt mit „Delivers an attack“. Fallen sie unter die Einstufung als freundlich, sperren
„AoE usage: Off“, „Don't pull new enemies with AoE“, Stacheln, Stopp-Markierung und Tötungsregeln sie nicht. Im Kampf:
Ein Einfaches Finale in der Pull-Vorbereitung erreicht jeden ruhenden Gegner in 15 y. Nächster Schritt: am Code
klären, ob eine weitere Bedingung Waffenfertigkeiten ausnimmt; sonst das Muster der Einstufung um „Delivers an attack …
to all nearby enemies“ erweitern. Konzept 03, „Flächen, die Gegner treffen, und Gegner, die noch nicht kämpfen“.

### Irdischer Stern: Vorhersage ohne widerlegenden Fall, Spurzeile ohne Abstand und Bewegung · N

Die Vorhersage `earthly-star-no-pull-after-rule` gilt als erfüllt, solange jede Gegenzeile als nicht abgedeckter Fall
gelesen werden kann; die Zeile „earthly star went off with an enemy not fighting yet in reach“ trennt die nicht
abgedeckten Fälle vom Versagen der Regel nur, wenn sie Abstand und Bewegung des Gegners nennt. Im Kampf: Ein Stern, der
trotz der Regel ein Rudel auf den Heiler zieht, bliebe unbemerkt. Nächster Schritt: am Code prüfen, was die Zeile
nennt; die Vorhersage so fassen, dass ein Stern mit einem Gegner, der sich vorher mindestens einen GCD lang auf den Rand
zubewegt hat, sie widerlegt. Konzept 03, „Ein Gegner, der in den liegenden Stern läuft“.

### Konzept 03: Optionen und Falsifikation für eingreifende Regeln · N

Für die Warteregel beim Herankommen, die Regel „stärkster Sofort-GCD vor keinem“, „Vom Spieler“, die Burst-Arznei nur
im Kampf, die Trankschwelle nach der Vorhersage und die Uhr der Phantom-Angriffe fehlen Optionen mit Nullvariante und
die Falsifikation, für die Zielart ohne Tank und Heiler, die Gerichtete Parade und die Flächensperre Optionen mit Nullvariante und die Abwägung im Kampf, für die Bewegungssperre
die Abwägung der gewählten Bauart und eine Vorhersage; für die Landepunktprüfung, den Ort am Boden und die Sperre des Fernangriffs nach einem Sprung fehlt der ganze
Loop-Ertrag; mehrere Anforderungen haben keinen Messweg. Im Kampf: Eine Regel, deren Alternativen nie
gerechnet wurden, kann eine bessere übersehen, etwa ob der Nahkämpfer beim Anlauf wartet oder wirft. Nächster Schritt:
je Regel Optionen, SWOT im Kampf und die drei Hypothesen nachtragen. Konzept 03, „Anforderungen und tragende Annahmen
(A bis D)“, „Anforderungen und tragende Annahmen (Arzneien)“, „Anforderungen und tragende Annahmen (Zielwahl
und Flächen)“ und „Anforderungen und tragende Annahmen (Kampferöffnung, Tötungsregeln, Unterbrechen, Sichtlinie,
Gebiet)“ und „Anforderungen und tragende Annahmen (Limit Break, Weben, Kampf vor dem Laden)“ und „Anforderungen und tragende Annahmen (Bewegungsaktionen)“ und „Anforderungen und tragende Annahmen
(Bewegungssperre, Zauberbeginn)“.

### Tinktur: Ruf der Rotationen in jeder Burstphase unbelegt · N

Ruft eine Rotation `UseBurstMedicine` nur im Opener, kommt die zweite Tinktur eines High-End-Kampfs nie, und die
Burst-Uhr bekommt keinen Takt; Phantom Aim und die Phantom-Angriffe gehen dann, sobald sie bereit sind. Nächster
Schritt: je Rotation den Auslöser im Burst erheben. Konzept 03, „Arzneien: Tinktur, Heiltrank, Äther“, „Im Kampf
trinken“.

### Dienste mit Gegnerliste ohne automatischen Start · N

Mit RSR aus und automatischem Start aus baut niemand die Gegnerliste; der Beastmaster geht nach mehr als 30 s Weg mit der
Belegung des letzten Kampfes in den Bosskampf. Nächster Schritt: Loop, ob `UpdateServices` die Liste für einen Dienst,
der sie braucht, selbst bauen lässt. Konzept 03, „Vierte Invariante“.

### Kegel: Halbwinkel 60° für alle Kegel ungeprüft · N

Ist ein Kegel enger oder weiter als 120°, zählt RSR falsch und wählt Fläche oder Einzelziel zur falschen Zeit.
Nächster Schritt: Winkel je Aktion an Blättern und Werkzeugquellen (BossMod) erheben. Konzept 03, C3, „Die Gestalt der
Zählung im Zielsystem“.

### Tinktur: laufende Extreme-Prüfung ohne High-End-Kennzeichen · N

Mit „nur High-End“ (ab Werk) trinkt RSR in der laufenden Extreme-Prüfung keine Tinktur, obwohl sie angleicht und die
Mindeststufe der laufenden Savage-Stufe verlangt. Nächster Schritt: Loop zu einem Kriterium aus Angleichung und
Mindeststufe neben dem Kennzeichen. Konzept 03, „Arzneien“, *Wo*.

### Tinktur: erwartete Kampflänge nach einem Wipe und bei streuenden Siegen · N

Nach einem Wipe oder bei einem schnelleren Sieg trinken Schnitter, Viper, Barde, Dragoon und Tänzer einmal statt zweimal.
Nächster Schritt: Loop zu Siegen als Grundlage und zur Streuung als Sicherheitsabstand. Konzept 03, „Opener oder
später, alle Jobs“.

### Phantom: Wirkdauer beim Halten, Raten über 100 %, gemeinsames Urteil der Angriffe · N

Gehaltene Aims können auf den Fall des Ziels fallen und nichts wirken; über 100 % Rate kann das Warten weniger bringen
als der sofortige Einsatz; ein bereiter kurzer Phantom-Angriff lässt einen langen neben den Burst gehen. Nächster
Schritt: Loop zur Zählung mit Wirkdauer und zum Urteil je Angriff. Konzept 03, „Ein Verstärker, der ihm folgt: Phantom Aim“ und „Die Uhr für die
Phantom-Angriffe“.

### Tränke warten auf die Tinktur: Halten, wo der Trank sie nicht kostet, und vor dem absehbaren Tod · N

Mit der Option an hält RSR Heiltränke bis zu 120 s, wo sie die Tinktur nicht kosten, und vor einem absehbaren Tod ohne
Heiler. Nächster Schritt: Loop zur Bedingung über Wiederverwendung gegen erwarteten Burst und zur Ausnahme vor dem Tod.
Konzept 03, „Vorrang: Tränke warten auf die Tinktur“.

### Einstellungen der Ersatzrotation unter dem leeren Schlüssel · N

Wechselt die Ersatzrotation, liest eine andere Rotation die Werte unter dem leeren Schlüssel (etwa eine fremde
Benediktion-Schwelle), ohne Spurzeile. Nächster Schritt: Loop zum Schreiben unter dem vollen Typnamen. Konzept 03,
„Jede Rotation ihre eigenen Werte“.

### Gefahr im Rudel: angekündigter Treffer, den der Fall des Wirkers nicht verhindert · N

In den letzten Sekunden jedes gegnerischen Zaubers springen die Einzelzielangriffe des Beastmasters oder Blaumagiers
allein auf den Wirker, auch wenn er vor dem Zauberende nicht fallen kann. Nächster Schritt: Loop zur Bedingung „Fall vor
dem Zauberende möglich“. Konzept 03, „Gefahr je Sekunde eines Gegners“.

### Gerichtete Parade: Gegner, der dich im Visier hat, und anderer Gegner außer Reichweite · N

Hat der Gegner mit Gerichteter Parade dich im Visier und schützt vorn, wird jeder Schlag pariert, und RSR bleibt auf
ihm, auch neben einem anderen angreifbaren Gegner. Offen auch, was gilt, wenn der andere Gegner außer Reichweite steht.
Nächster Schritt: Loop, beim Tank mit der Frage, ob ein parierter Schlag die Feindseligkeit hält. Konzept 03, „Gegner,
die deine Seite pariert“.

### Tank im Rudel: Fläche um sich trotz eines Gegners, den keine Fläche treffen darf · N

Ein einziger Gegner mit Stacheln, Stopp-Markierung oder Tötungsregel im Radius sperrt jede Fläche um den Tank; der Rest
des Rudels geht auf die Gruppe. Nächster Schritt: Bilanz je Lage (Rückwurf auf den Tank gegen ein Rudel auf der
Gruppe), Loop. Konzept 03, „Gegner, die keine Fläche treffen darf“.

### Previously engaged: Feldoperationen als Instanz mit fremden Kämpfen · N

Zählt eine Feldoperation als Instanz, greift RSR in Kreszentia, Eureka und Bozja Gegner an, die Fremde bekämpfen, und
trifft sie mit Flächen. Nächster Schritt: am Code klären, ob `BoundByDuty` dort gilt, dann Loop zur
Konstruktion „Instanz ohne Feldoperation“. Konzept 03, „Wen RSR angreift: schon im Kampf, Trainingspuppen“.

### AoE usage: Off – Heilungen mit Schaden gegen Gruppenheilungen in Konzept 07 · N

Mit „AoE usage: Off“ entfallen Assise und Makrokosmos auch im Bosskampf ohne ruhenden Gegner; Konzept 07 lässt
Gruppenheilungen unter „Off“ zu, Konzept 03 sperrt diese. Nächster Schritt: Loop zur Konstruktion „geht weiter, wenn
das Wirkgebiet keinen geschützten Gegner einschließt“, beide Konzepte angleichen. Konzept 03, „Flächen, die Gegner
treffen, und Gegner, die noch nicht kämpfen“; Konzept 07, „Flächenheilungen um den Wirkenden messen den Bedarf an den Getroffenen“.

### Dragoon: Piercing Talon im Opener für ein Ziel, das vor dem Pull nicht erreichbar ist · N

Ein Ziel, das erst mit dem Pull anwählbar wird, trifft der Dragoon erst nach dem Weg zu Fuß; The Balance führt dafür
einen Opener mit Piercing Talon. Nächster Schritt: Loop gegen die Lagen, in denen der Sprung am Ende des Countdowns
das Ziel nicht erreicht. Konzept 03, „Countdown und Notfallslot“.

### Sprünge der Nahkämpfer: Landeseite am Pull, Wall-to-wall als Option · N

Der Sprung am Ende des Countdowns landet vor dem Boss, und ohne Modul sieht die Landeprüfung keinen Frontalangriff;
sein Vorschlag Wall-to-wall ist mit seiner Sicherheitsregel verworfen statt als Option ab Werk aus geprüft. Nächster
Schritt: Loop mit Optionen (0), (a), (b) und dem Preis am Pull. Konzept 02, „Der Sprung zum Ziel am Ende des
Countdowns“.

### Tötungsregel 2: Rücklage kleiner als ein Treffer · N

Ist ein einzelner Treffer größer als die Rücklage L, fällt ein Mitglied von über L direkt, während das andere noch voll
steht, und dessen Aktion beginnt. Nächster Schritt: Loop zur Rücklage „mindestens der größte gemessene Einzelverlust“,
mit Bilanz. Konzept 03, „Tötungsregeln: zuerst, gemeinsam, erst danach“.

### Provozieren in der eigenen FATE: ausgenommen oder für Fremde gesperrt · N

Das Konzept sperrt Gegner auf Fremden auch in der eigenen FATE; nimmt der Code die FATE aus, provoziert RSR dort gar
nicht (ein Gegner bleibt auf dem Heiler) oder zieht Gegner von Fremden auf die Gruppe. Nächster Schritt: am Code
prüfen, ob die eigene FATE ausgenommen ist. Konzept 03, „Unterbrechen, Betäuben, Provozieren: welcher Gegner“.

### Fernangriff des Tanks: ohne Haltung und mit zweitem Tank · N

Ohne Haltung hebt der Fernangriff die Feindschaft kaum und wiederholt sich bis zu 12 GCDs ohne Wirkung, während der
Heiler geschlagen wird; die Lage mit zwei Tanks ist nicht behandelt. Nächster Schritt: Loop zur Bedingung „eigene
Haltung“ und zur Option für zwei Tanks. Konzept 02, „Ein Gegner auf einem Nicht-Tank, während Herausforderung
abklingt“.

### Sichtlinie: Tote, die nur der Strahl verdeckt sieht · N

Ein Toter hinter einer Kante, den das Spiel beleben ließe, wird nicht belebt, solange RSRs Strahl ihn verdeckt sieht.
Nächster Schritt: Loop zur Totenliste ohne Strahl mit der Frage an das Spiel. Konzept 03, „Sichtlinie: das Urteil des
Spiels zuerst“.

### Limit Break allein: zweiter Balken am letzten Boss, NPC-Begleiter, Raidwide beim Damage Dealer · N

Stufe 1 kurz vor dem letzten Boss kostet den Vorsprung auf Stufe 2; NPC-Begleiter wie Alisaie setzen die Leiste selbst;
ein Raidwide sperrt das Limit Break des Damage Dealers ohne belegten Grund, sodass es in dichten Kämpfen stehen bleibt;
offen ist auch, ob eine bereite Flächenheilung dem Limit Break des Heilers vorgeht. Nächster Schritt: Loop mit Bilanz je
Lage. Konzept 03, „Limit Break allein“.

### Tooltips: drei Zeilen zu je 25 Wörtern gegen den Maßstab von 25 Wörtern · N

Die Regel lässt 75 Wörter je Tooltip zu, der Maßstab (Windows UX Guide) 25 für den ganzen Infotip; längere werden
seltener gelesen. Nächster Schritt: Abweichung begründen oder Grenze angleichen. Konzept 03, „Hilfsfenster“.

### Bildraten-Ausgleich: Obergrenze eine mittlere Frame-Zeit · N

Nach einem Ruckler schreibt RSR höchstens eine mittlere Frame-Zeit gut, BossModReborn bis 100 ms; der nächste GCD kommt
mit RSR später, ohne belegten Grund für die Grenze. Nächster Schritt: Verhalten des Servers belegen oder die Grenze am
Überhang führen, im Modell gegen 100 ms. Konzept 03, „Weben, Animationssperre und Latenz“.

### Webregel: festes Fenster von 0,5 s vor der ersten Messung · N

Vor der ersten gemessenen Sperre einer Fähigkeit rechnet die Webregel mit 0,5 s statt der üblichen 0,6 s und verschiebt
den GCD einmal je Fähigkeit und Sitzung um bis zu 0,1 s. Nächster Schritt: Loop zur zuletzt gemessenen Sperre einer
anderen Fähigkeit. Konzept 03, „Weben, Animationssperre und Latenz“.

### Waffengang in Gefahr: Arms Up nach dem Abbruch, Band der 15 %, Reflexion als Ersatz · N

Arms Up bleibt nach dem Ende des Kanals rund 5 s liegen; trotzdem hält die Sperre den Paladin in einer Fläche für einen
Gruppentreffer, der in dieser Zeit landet, und die 15 % retten das gedeckte Mitglied nur in einem schmalen Band.
Reflexion gilt als Ersatz, obwohl sie nur 10 % und nur bei Gegnern in 5 Yalm mindert. Nächster Schritt: Loop zur
Konstruktion im Konzept. Konzept 03, „Bewegungssperre beim Wirken und die KI von BossMod“.

### Tanzimprovisation in Gefahr: Improvised Finish vor dem Schritt · N

Gibt die Sperre den Tänzer in Gefahr frei, beendet der Schritt die Improvisation, und die Gruppe verliert die Barriere
von Improvised Finish (5 bis 10 % der maximalen LP). Nächster Schritt: Loop zur Konstruktion im Konzept. Konzept 03,
„Bewegungssperre beim Wirken und die KI von BossMod“.

### BossMod-Schnittstellen: fehlende Funktion als ‚BossMod sagt nichts‘ · N

Fehlt einem anderen oder künftigen BossMod eine gelesene Funktion, liefert sie „Grenze 0 s“ oder „kein Ort sicher“:
Dann beginnt RSR keinen Zauber, oder kein Kanal aus der Liste beginnt. Nächster Schritt: Loop zur Konstruktion im
Konzept. Konzept 03, „Bewegungssperre beim Wirken und die KI von BossMod“.

### Tödlicher Zähler: True Walking Dead, Blick nach dem ersten Fehlschlag, Zauber im Fenster, PvP · N

True Walking Dead endet durch Heilung, zählt aber zur Bewegung, und RSRs Heilung steuert es nicht an; nach dem ersten
Fehlschlag führt die Bewegung auch in einen anstehenden Blick; lange Zauber im Fenster halten BossMods Weg an; PvP ist
ohne technischen Grund ausgenommen. Nächster Schritt: Loop zu den Konstruktionen im Konzept. Konzept 03, „Tödlicher
Zähler: BossMod führt dich zur Heilung“.

### Dynamische Rotation: Ausweg in anhaltender Selbstsperre, Ausnahmen ohne Grund, abgeschaltete Aktionen · N

Hält eine Rotation sich selbst an, füllt der Ausweg nur etwa jeden zweiten GCD-Platz und wiederholt den Kombo-Beginn;
Beastmaster, Inhaltsrotationen und PvP sind ohne Grund ausgenommen, der Blaumagier ganz statt nur Final Sting und
Self-destruct; ob ein vom Spieler abgeschalteter GCD als Ausweg gewählt wird, ist offen. Im Kampf: leere GCDs in der
Sperre, beim Beastmaster 18 s ohne Horn. Nächster Schritt: Loop zu den Konstruktionen im Konzept. Konzept 03,
„Dynamische Rotation“.

### Dynamische Rotation: Auslösungen des Auswegs und Perfect Balance auswerten · N

Der Ausweg griff vom 21. bis 25.11.2026 16-mal, spätestens nach 5,4 s ohne GCD, über dem Kriterium von höchstens einem
leeren GCD, sofern keine zentrale Prüfung hielt; welcher Job, welche Prüfung und ob die gewählten GCDs richtig waren,
ist nicht ausgewertet. Ob Perfect Balance zu den Abläufen gehört, die ein fremder GCD verfälscht, ist ungeprüft. Im
Kampf: ein leerer GCD mehr je Auslösung oder ein Burst-GCD außerhalb des Fensters; unter Perfect Balance ein Chakra
nach der falschen Form. Nächster Schritt: jede Zeile „instead of none“ gegen Job, laufende Prüfung und Ablauf
auswerten, an den Spuren dieser Tage, soweit sie vorliegen, und an jeder neuen. Konzept 03, „Dynamische Rotation“.

### Bereit, aber nicht genutzt: ‚not asked‘ trennt Nichtfragen und Ablehnung nach CanUse nicht · N

Die Messzeile nennt „not asked“ auch, wenn `CanUse` zusagte und die Rotation die Aktion danach verwarf. Im Kampf: Ein
fehlender Burst hinter einer Prüfung nach `CanUse` bleibt unerklärt. Nächster Schritt: eigene Angabe „accepted, not
taken“ im Loop. Konzept 03, „Bereit, aber nicht genutzt“.

### Bewegungsaktionen: Landepunkt oder Weg, Spieler in der Fläche, Rand des Netzes, Sprung auf ein Ziel, Ort ohne Kandidaten · N

Das Kriterium der Sprungprüfung (Landepunkt oder Weg) ist widersprüchlich; steht der Spieler in einer Fläche, bleibt
der Sprung hinaus aus; im letzten halben Yalm vor einer Kante gilt jeder Landepunkt als sicher; ein Sprung auf ein Ziel
ist ungeprüft; der Ort am Boden ohne Kandidaten ist unbestimmt; Rücksprung und fester Sprung fragen zwei
verschiedene Endpunkte; ob vnavmesh das Netz einer Instanz vor dem ersten Sprung fertig hat, ist offen. Im Kampf: ein Treffer statt eines Sprungs, ein Rücksprung über die Kante. Nächster Schritt: Loop zu den
Konstruktionen im Konzept. Konzept 03, „Bewegungsaktionen: Landepunkt, Bewegungstyp, Zielwahl“.

### Fernangriff nach einem Sprung: Unmend, Sprung nach vorn ohne Nahkampf, Hell's Ingress · N

Unmend ist ohne Grund nicht gesperrt, ein Sprung nach vorn sperrt den Fernangriff auch außerhalb des Nahkampfs, und
nach Hell's Ingress bleibt der freigeschaltete Harpe aus. Im Kampf: Dunkelritter mit Unmend statt Nahkampf-GCD,
Schnitter ohne sofortigen Harpe (300). Nächster Schritt: Loop zur Konstruktion im Konzept. Konzept 03, „Bewegungsaktionen:
Landepunkt, Bewegungstyp, Zielwahl“.

### Kampf vor dem Laden: GCD-Fassung, Trankregel, fremde Rotationen mit direktem Vergleich · N

`CombatElapsedLessGCD`, die Trankregel der Lernphase und fremde Rotationen, die `CombatTime` direkt vergleichen,
behandeln einen Kampf mit unbekanntem Beginn wie einen frischen. Im Kampf: Opener oder Trank mitten im Kampf nach dem
Laden des Plugins. Nächster Schritt: Loop, dann Code in Schritt 3. Konzept 03, „Ein Kampf, der vor dem Laden begann“.

### Pausen: Abgrenzung allein, Schwelle nach Raidbuffs und Restkampf, Echtzeit, Burst-Aktionen mit dem Verstärker · N

Wer „allein“ ist, steht dreimal verschieden (gebaut: Trust und Duty Support als Gruppe); in der Gruppe gilt die feste
Grenze „ein GCD“ statt der Rechnung über Raidbuffs und Restkampf; `HoldCostsUse` zählt über eine Pause womöglich in Kampfzeit statt Echtzeit, und ob `GetCorrectedTTK` die Pause enthält, ist offen; allein warten die gebundenen Burst-Aktionen nicht mit. Im Kampf: ein Verstärker in der Pause,
wo Halten gewinnt, oder gehalten, wo es ein Fenster kostet. Nächster Schritt: Loop zu den Konstruktionen, Modell mit
zwei eigenen Verstärkern. Konzept 03, „K1, erster Schritt – Grundlagen“.

### Kampfende: Rücklage an das Fenster ihrer Rotation, Ladungen zwischen zwei Rudeln · N

K2 gibt eine Ladung nach der Uhr des eigenen Bursts frei (ob `TinctureClock` dieselbe ist wie `BurstClock`, ist offen), die Rotationen binden sie an ihren eigenen Verstärker; ob Ladungen auf dem
Weg zwischen zwei Rudeln überlaufen, ist ungemessen. Im Kampf: höchstens der Aufschlag eines Verstärkers auf einen
Einsatz vor dem Tod des Bosses. Nächster Schritt: Loop zur Konstruktion, Messung am Mitschnitt. Konzept 03, „K2 –
Kampfende: Grundlagen“.

### Schwarzmagier: Transpose in einer kurzen Pause im Kampf · N

Ohne Gegner im Kampf tauscht Transpose nach 2,5 s Astral Fire III und Astral Soul gegen ein einzelnes Umbral Ice, gegen
The Balance („resume your rotation … even in Astral Fire“). Im Kampf: eine Pause von wenigen Sekunden kostet die
laufende Feuerphase. Ort: `BLM_Reborn`, `TryDowntimeMaintenance`. Nächster Schritt: Schwelle aus den GCDs, Loop. Konzept 01, „BLM“, „Pause zwischen zwei Rudeln (Stufe 6)“.

### Holy: Schwelle nach Stufe und K5 unter Stufe 72 · N

Unter Stufe 72 bringt Holy auf zwei Gegner mehr als der Steinzauber der Stufe; die feste Schwelle 3 und K5 nehmen es
dort zurück. Im Kampf: in stufensynchronen Dungeons 20 bis 90 Potenz je Fall und die Betäubung. Nächster Schritt: Loop
zur Schwelle nach dem Potenzvergleich. Konzepte 03, K5, und 14, Holy.

### K4: Messmittel für einen verbrauchten Sofortzauber vor der Bewegung · N

Ob ein Zaubernder seinen begrenzten Sofortzauber kurz vor einer Bewegung im Stehen verbraucht und dann einen GCD
verliert, ist bei keinem Job gemessen; die Zählung vom 19.11.2026 belegte nichts. Nächster Schritt: Spurzeile als
Messmittel, dann je Job die Regel gegen den gemessenen Schaden. Konzept 03, „K4 – Bewegung: Sofortzauber für eine vorhergesagte Bewegung aufheben“.

### F: Leser von Pause und Kampfende neu zählen · N

Konzept 03 nennt für den 19.11.2026 zwei Zählungen: als Leser der vorhergesagten Pause die Kanäle, Blaumagier,
Maschinist und Schnitter, in der Tabelle nur den Maschinisten; als Leser des Kampfendes in K2 zehn Jobs, in der Tabelle
sechs. Im Kampf: Eine Rotation ohne Pausen- oder Kampfendregel bleibt unbemerkt, solange die Zählung sie als Leser
führt. Nächster Schritt: Zählung am Code in Schritt 3, dann eine Stelle. Konzept 03, „Gemessen, welche Rotation welches
Signal liest“.

### F: gemeinsame Haltefragen eines Frames im Modell prüfen · N

Die gebauten Haltefragen (Verstärker vor der Pause, Ladungen vor dem Tod, Ladungen für ein Fenster) entscheiden
einzeln. Im Kampf: Halten des Verstärkers und Sparen der Leiste für dasselbe Fenster, jede für sich richtig, zusammen zu
spät. Nächster Schritt: `burst_downtime_model.py` mit Verstärker und Leiste im selben Fenster, einzeln gegen gemeinsam.
Konzept 03, „Bauart: Plan, Vorrangliste oder beides“.

### K6: in der Pause auf die Rückkehr vorbereiten · N

Keine Rotation nutzt eine vorhergesagte Pause, um auf die Rückkehr vorzubereiten (Vorbild BossMod: der Mönch mit Form
und Perfect Balance). Im Kampf: Nach der Pause beginnt der Job mit dem Aufbau, statt mit dem Ergebnis. Nächster Schritt:
je Job die Vorbereitungen erheben, die über eine Pause tragen, Loop. Konzept 03, „K6 – Aufbauende Abläufe je Job“.

### K6: Ladungen im Fenster der Gruppe ohne eigenen Buff je Job · N

Die Rotationen außer dem Maschinisten binden ihre Ladungen an den eigenen Verstärker; ob sie zusätzlich ein Fenster der
Gruppe ohne eigenen Buff nutzen sollen, ist nicht geprüft. Im Kampf: eine Ladung, die neben einem Raidbuff der Gruppe
fällt oder auf ihn wartet. Nächster Schritt: je Job Ladungen und Abklingzeiten gegen `DamageWindowOpen`, Loop. Konzept 03,
„K3 – Fenster der Gruppe am Spiel messen“.

### K3: Warten auf die Gruppe nach Überlagerung nachmessen, Liste des Schnitters · N

Die Verwerfung des Wartens auf die vorhergesagte Gruppe misst ±5 s statt Überlagerung und ohne Gegenprobe; der
Schnitter liest eine Id-Liste statt `DamageWindowOpen`. Im Kampf: ein Verstärker neben dem Burst der anderen; nach einer
Statusänderung sieht der Schnitter den Burst der Gruppe nicht. Nächster Schritt: Nachmessung an der Spur vom 21. bis
25.11.2026, Loop zur Liste. Konzept 03, „K3 – Fenster der Gruppe am Spiel messen“.

### Heilsperre ohne Gegner: Verstärker der Heilung · N

Zoe, Krasis, the Arrow, Soteria und Synastry tragen keines der Erkennungsworte der Sperre; fragt eine Rotation einen
davon vor einer Heilung, die außerhalb des Kampfes wartet, geht seine Abklingzeit (Zoe 120 s) zwischen zwei Rudeln
verloren. Ort: Erkennung der Heilung in `BasicCheck` („BasicCheck:OutOfCombatHeal“). Nächster Schritt: Loop zur
Konstruktion (Erkennungsworte „healing magic potency“, „HP recovery“, „cure potency“), Code in Schritt 3. Konzept 07, „Heilung außerhalb des Kampfes“.

### Füllheilung: Abbruch, wenn das Ziel während des Wirkens hochgeheilt wird · N

Eine Füllheilung bricht nicht ab, wenn ein anderer ihr Ziel während des Wirkens füllt; sie überheilt und kostet MP,
einen Grund dafür nennt weder Konzept noch Archiv. Ort: `CancelCastUpdater`, `HealingWhileDoingNothing`. Nächster
Schritt: Loop (Abbruch wie jede Heilung gegen die abgelaufene Wirkzeit), Code in Schritt 3. Konzept 07, „Die
Füllheilung: heilen, wenn nichts anderes zu tun ist“.

### Geschwächte Heilung: Einzelheilung auf ein Mitglied, bei dem nichts ankommt · N

Unter „Unheilbar" (1488, 2398) oder „Heilung -" 2978 bleibt ein Mitglied das tiefste und Ziel jeder Einzel- und
Notfallheilung, die verpufft, während ein anderes ohne Heilung bleibt. Ort: Zielwahl der Einzelheilung,
`HealingIneffectiveStatus`, `TryHealSingleThreshold`. Nächster Schritt: Loop zur Konstruktion im Konzept, Code in
Schritt 3. Konzept 07, „Heilung, die nur geschwächt ankommt“.

### Geschwächte Heilung: Messung, die den Durchlass unterschätzt · N

Mit nur einem Bezugsmitglied, das kritisch trifft, oder einer gekappten Heilung beim Träger erscheint der Durchlass zu
klein; die Flächenheilung kommt für Träger einer schwachen Senkung später als ohne die Regel. Ort: Messung in
`HealReduction`. Nächster Schritt: Loop zur Konstruktion im Konzept, Code in Schritt 3. Konzept 07, „Heilung, die nur geschwächt ankommt“.

### Reinigung: Tödliches vor einem Mitglied der kritischen Klasse · N

Die Reinigung eines Zustands, der erst in mehreren GCDs tötet, geht vor die Heilung eines Mitglieds der kritischen
Klasse; trifft im selben GCD der nächste Schlag, stirbt dieses. Ort: `HealerDispelTarget`, Slot der Reinigung. Nächster
Schritt: Loop zur Konstruktion im Konzept, Code in Schritt 3. Konzept 07, „Reinigung oder Heilung“.

### Reinigung: Kontrollverlust am Tank hinter jeder Heilung · N

Eine Betäubung oder Paralyse am Tank bleibt ungereinigt, solange irgendwer unter der Heilschwelle steht, im großen Pull
oft bis zu ihrem Ende; dem Tank fehlen so lange Aktionen, auch Minderungen. Ort: `HealerDispelTarget`. Nächster
Schritt: Loop zur Konstruktion im Konzept, Code in Schritt 3. Konzept 07, „Reinigung oder Heilung“.

### Reinigung: Gruppen-HoT ausgeschaltet oder nicht bereit · N

Ist „Heal over time against an enemy's damage over time" aus oder Whispering Dawn bzw. Physis nicht bereit, bekommt ein
DoT auf der Gruppe weder Reinigung noch gezielten HoT. Ort: `CustomRotation.HasGroupHealOverTime`. Nächster Schritt:
Loop zur Konstruktion im Konzept, Code in Schritt 3. Konzept 07, „Reinigung oder Heilung“.

### Streckung: Gelehrter und Weiser · N

Gelehrter und Weiser strecken nicht; ihre Gruppenmittel fallen auf denselben Treffer, und der nächste Raidwide steht
ohne sie. Der Grund im Konzept trennt sie nicht von Weißmagier und Astrologe. Ort: Streckungsbaustein
(`AreaDefenseStretched`). Nächster Schritt: Loop zur Konstruktion im Konzept, Code in Schritt 3. Konzept 08, „Die
Stufen“.

### Einzelabwehr: Mittel für andere bei einem Damage Dealer in Klasse 1 · N

Herz des Korunds, Wasserschleier, Göttlicher Segen und The Blackest Night können auf einen Damage Dealer gehen; die
Schranke öffnet sie für ihn nicht, auch wenn er in Klasse 1 steht. Ort: `HoldSingleDefense`. Nächster Schritt: Loop zur
Konstruktion im Konzept, Code in Schritt 3. Konzept 08, „Warum die Schranke so misst“.

### Streckung: fremde Gruppenminderung anderer Familie · N

Mit zwei Heilern fallen beide Heilerminderungen auf den ersten Raidwide, der zweite steht ohne sie. Ort:
Streckungsbaustein. Nächster Schritt: Loop zur Konstruktion im Konzept, Code in Schritt 3. Konzept 08, „Was die
Sperren im Spiel bewirken“.

### Zurückhaltung bei kleinem Cast: Erfolgsmaß, Abbruch und Sonde · N

Die proaktive Zurückhaltung wertet einen großen Treffer, der noch während des Haltens landet, als Erfolg, misst bei
Tactician, Troubadour und Shield Samba an einer Barrierenhöhe und bricht nicht nach dem ersten Fehlschlag ab; die
Zurückhaltung der Flächenabwehr bewertet sich gar nicht. Eine falsche Zuordnung in einem Modul kostet die Minderung am
großen Treffer bei jeder Wiederholung. Ort: Selbstbewertung von `HoldProactiveMitigationForSmallCast`; Zurückhaltung der
Flächenabwehr bei kleinem Cast. Nächster Schritt: Erfolgsmaß und Abbruch nach dem ersten Fehlschlag für beide
Zurückhaltungen bauen; Code in Schritt 3. Konzept 08, „Die Zurückhaltung muss sich selbst bewerten“.

### Zurückhaltung bei kleinem Cast: proaktive Zuordnung über den Beginn · N

Läuft ein kleiner Cast, während BossModReborn einen davon unabhängigen großen Raidwide vorhersagt, halten Barde,
Maschinist, Tänzer und Beschwörer ihre Minderung bis zum Ende des kleinen Casts und kommen am großen zu spät. Ort:
`BMRShouldRefreshBefore` mit `HoldProactiveMitigationForSmallCast`. Nächster Schritt: dieselbe Zuordnung über den Beginn
wie die Flächenabwehr; Code in Schritt 3. Konzept 08, „Proaktive Minderung bei laufendem kleinem Cast“.

### Periodische Treffer ohne Wirkbalken: Erhebung über alle Inhalte · N

Die Entscheidung gegen eine Vorhersage periodischer Spitzen ruht nur auf seinen Mitschnitten; kommen solche Treffer ohne
Wirkbalken und ohne Modul in Savage, Extreme oder Ultimate vor, nimmt die Gruppe sie ohne Minderung.
Ort: proaktive Ebene der Abwehr.
Nächster Schritt: BossModReborn-Module und Guides auf periodische Treffer ohne Wirkbalken erheben, dann entscheiden.
Konzept 08, „Die proaktive Schicht hängt fast vollständig an BossModReborn“.

### HoT gegen DoT: angekündigter Treffer in Frage 1 nicht gerechnet · N

Ein Mitglied unter einem DoT, das ein angekündigter Treffer zusammen mit dem DoT unter die Einzelschwelle, aber nicht in
Gefährdungsklasse 1 drückt, bekommt vor dem Treffer weder einen HoT noch eine Vorausheilung. Ort: Pfad „HoT gegen DoT“
(Frage 1). Nächster Schritt: angekündigte Treffer mit gemessenem Anteil und Maske in Frage 1 rechnen; Code in Schritt 3.
Konzept 08, „Aufbau von H1 mit Lernen“.

### Laufender HoT: Schwellensenkung über pauschal 15 s · N

Die Einzel- und Flächenschwelle sinken mit einem laufenden HoT linear über feste 15 s, gleich ob er 15, 18, 21 oder 24 s
läuft; ein langer HoT zählt anders, als er wirkt. Ort: `StateUpdater.GetHealingOfTimeRatio`. Nächster Schritt: Laufzeit
aus dem Wirktext lesen; Code in Schritt 3. Konzept 07, „Ein laufender HoT senkt die Heilschwellen“.

### Stolperfalle und Tiefschlag: unterbrechbares Wirken außerhalb der Grenzen der Unterbrechung · N

Ein unterbrechbares Wirken unter 2 s, als Kegel, Ring oder kleine Fläche, oder jedes bei ausgeschalteter „Interrupt
enemy casts", stoppen Nahkämpfer und Tank nicht, obwohl Stolperfalle oder Tiefschlag bereit ist.
Ort: `StopEnemyCastByStun`, `ModifyLowBlowPvE`.
Nächster Schritt: jedes stoppenswerte Wirken nehmen, das die Unterbrechung nicht nimmt; Code in Schritt 3.
Konzept 08, „Entscheidung“.

### Stopp schädlicher Wirkungen: Wahrscheinlichkeit des Schadens nicht gemessen · N

Ein Gegner, der mit jedem Wirken eine kurze Verwundbarkeit legt, kostet ab dem zweiten Wirken jedes Mal einen GCD ohne
Schaden, auch wenn der Status folgenlos bleibt.
Ort: `HarmfulEnemyCasts`, `IsCastWorthStopping`.
Nächster Schritt: nur Status stoppen, die über den Treffer hinaus schaden; Code in Schritt 3.
Konzept 08, „Andere schädliche Wirkungen“.

### Schlaf: Abnutzung bei einer Art ohne eigenen Eintrag und nach dem Ende der Immunität · N

Für eine Art ohne eigenen Eintrag ist offen, nach wie vielen Schlafen sie ruht; nach dem Ende der Immunität bleibt ein
Gegner bis zum Kampfende gesperrt und verliert die Schlafe, die er wieder vertrüge.
Ort: `SleepDiminishing`.
Nächster Schritt: Regel für eine Art ohne Eintrag festlegen, das Ende der Immunität lernen; Code in Schritt 3.
Konzept 08, „Erkennung“.

### Sanctus-Streckung: Überschreibannahme der Betäubung am Mitschnitt prüfen · N

Trägt die ganze Streckung des Weißmagiers: Behielte der Server bei einer zweiten Betäubung die längere oder addierte er
die Dauern, kostete der Einschub je Kette einen Zauber ohne Deckung. Ort: Einschub nach dem Sanctus (`WHM_Reborn`,
Schadenszweig). Nächster Schritt: die vorliegenden ACT-Mitschnitte mit Sanctus auf Zeilen 26 und 30 der Betäubung
desselben Gegners auswerten, deren zweite Anwendung während der ersten landet. Konzept 08, „Grenzen der Begründung“.

### Weißmagier: Dia in der Fläche nach der Betäubungskette · N

Nach der Betäubungskette fällt Sanctus jeden GCD; Dia läuft auf dem Boss aus und wird nicht erneuert, je 30 s rund 935
Potenz gegen einen Sanctus mehr. Ort: Schadenszweig von `WHM_Reborn` (Sanctus-Block vor dem DoT-Block). Nächster
Schritt: fälligen DoT vor Sanctus, solange keine Betäubung mehr landen kann; Code in Schritt 3. Konzept 08,
„Aktionen mit doppelter Wirkung“.

### Vorausschau: Vorlauf der GCD-Heilung mit vollem GCD statt Wirkzeit · N

Sofortheilungen wie Afflatus Solace fallen bis zu einen GCD früher, als der Verlauf verlangt, und fehlen danach einem
echten Notfall.
Ort: Vorlaufzeit der Vorausschau (GCD-Heilung).
Nächster Schritt: Vorlauf aus GCD-Rest und angepasster Wirkzeit der gewählten Heilung; Code in Schritt 3.
Konzept 08, „Der Verbraucher: vorausberechnete Gesundheit statt zweiter Mechanismus“.

### Vorausschau: Konstanten der Schätzung ohne Herleitung, Obergrenze des Korrekturfaktors · N

Fällt ein Mitglied mehr als viermal so schnell wie vorhergesagt, bleibt die korrigierte Restzeit zu lang, und die
Heilung fällt zu spät; die übrigen Konstanten der Schätzung sind nicht hergeleitet.
Ort: `GetTTK`, `ScoreTtkForecast`, `GetCorrectedTTK`, `RecordedHP`.
Nächster Schritt: Herkunft und Herleitung je Konstante, Obergrenze aus dem steilsten beobachteten Einbruch; Code in
Schritt 3.
Konzept 08, „Der Grenzwert gilt für den gesamten Schadenseingang“.

### Einschub nach dem Sanctus: fremde Betäubung verlängert ihn · N

Überdauert eine fremde Betäubung auf einem Gegner die Landung des nächsten Sanctus, hält Sanctus einen GCD, obwohl die
eigene Betäubung des Rudels vorher endet; das Rudel steht bis zu einen GCD länger unbetäubt.
Ort: `WHM_Reborn.LongestStunInRadius`, `ShouldStretchHolyStun`.
Nächster Schritt: nur die Betäubung des zuletzt gelandeten Sanctus messen; Code in Schritt 3.
Konzept 08, „Warum die Bedingung so lautet, wie sie lautet“.

### Totenerweckung als Deckung: Bündel zurückgehalten, Walking Dead in Kauf genommen · N

Steht Totenerweckung, hält der Plan jedes Bündel zurück; der Tank fällt auf 0 und stirbt, wenn er in 10 s keine Heilung
in Höhe seiner vollen maximalen LP aufnimmt – ohne Heiler hängt das allein an der Selbstheilung, die unbelegt ist.
Ort: Zustand Z1 und Invariante 2 des Tankbuster-Plans, Abwehr ohne Heiler.
Nächster Schritt: Vorlage an ihn im Loop ausarbeiten (seine Präzisierung zu „alles“ gegen die Rangordnung); Code in
Schritt 3.
Konzept 09, „Die Zustände je Wirken“.

### Triage: Übernahme durch die Unverwundbarkeit auch für einen Schadensausteiler · N

Kann die eigene Unverwundbarkeit den Tankbuster übernehmen, behält der Tank trotzdem das Glied gegen einen kritischen
Schadensausteiler; der stirbt an einem Treffer, den der Tank mit der Unverwundbarkeit auch überstünde.
Ort: `HelpWinsTriage`, `WAR_Reborn.ShakeItOffTakesNeeded`.
Nächster Schritt: Übernahme für jedes kritische Mitglied, Totenerweckung ausgenommen; Code in Schritt 3.
Konzept 09, „Andere Pfade, die dem Plan ein Glied nehmen“.

### Pull-Rückhaltung: Linie ab Werk nicht beim Minimum der Toten · N

Die Linie steht ab Werk auf 30 %; im Modell sterben dort 5 Tanks, bei 15 % 3.
Ort: Einstellung der Linie der Pull-Rückhaltung.
Nächster Schritt: Modell mit Streuung und tieferen Linien rechnen, Voreinstellung auf das Minimum der Toten; Code in
Schritt 3.
Konzept 09, „Die Abwehr im Pull“.

### Tankbuster-Plan: Druck vor einem angesagten Stun · N

Sagt ein BossModReborn-Modul einen Stun vor einem Tankbuster an, wird kein Glied vor dem Stun gedrückt; ob das den Tank
ohne Abwehr lässt, ist nicht abgewogen.
Ort: Druckplätze und Frist des Plans.
Nächster Schritt: Abwägung Fenster gegen Zeitpunkt des Stuns; Code in Schritt 3.
Konzept 09, „Spielerweite Sperre und Frist“.

### Ohne Heiler: Grenze „zwei Abstände“ ohne Herleitung · N

Nach zwei ausgebliebenen Tankbuster-Abständen gilt der Kampf als weitergegangen; die Zahl ist nicht hergeleitet.
Ort: `TankbusterForecast.NextOnPlayerIn`.
Nächster Schritt: Grenze aus der Streuung der gemessenen Abstände ableiten; Code in Schritt 3.
Konzept 08, „Ohne Heiler: den eigenen Tod hinauszögern“.

### Gemeldeter Treffer: Unverwundbarkeit auch bei kleinem Überschuss · N

Übersteigt ein gemeldeter Treffer LP und Barriere nur knapp, verbraucht der Tank seine Unverwundbarkeit (240 bis
420 s), wo ein kürzeres eigenes Mittel ihn vielleicht getragen hätte.
Ort: `CustomRotation.InvulnerabilityAgainstReportedDeath`.
Nächster Schritt: am Mitschnitt messen, ob ein nach der Meldung gedrücktes Mittel vor dem Zufügen landet; Code in
Schritt 3.
Konzept 09, „Ein gemeldeter Treffer, der tötet“.

### Gemeldeter Treffer: Ende eines nie bestätigten Eintrags · N

Ob ein nie zugefügter gemeldeter Treffer nach dem Größeren aus GCD und gemessenem Maximum endet oder ab der ersten
Messung nach dem Maximum allein, entscheidet, ob ein früher Eintrag vor seinem Zufügen verfällt.
Ort: `ReportedDamage`.
Nächster Schritt: Code in Schritt 3 gegen das Größere aus beiden.
Konzept 09, „Ein gemeldeter Treffer, der tötet“.

### Urflackern im Pull: Urimpuls fehlt dem Krieger · N

Im Pull geht Urflackern an ein nicht kritisches Mitglied unter der Heilschwelle, und Urimpuls fehlt dem Krieger 25 s
am Pull.
Ort: `NeedsBloodwhettingHimself`, `TankPullOnPlayer`.
Nächster Schritt: Bedarf (c) bauen; Code in Schritt 3.
Konzept 09, „Die Triage: wer verzichtet, wenn beide es brauchen“.

### Urflackern: Ziele unter wirkungsloser Heilung ausgeschlossen · N

Unter Fluch des Drachen und Chaoserde bekommt ein Mitglied kein Urflackern, obwohl Minderung und Barriere dort wirken
könnten.
Ort: Zielfilter von Urflackern, `HealingIneffectiveStatus`.
Nächster Schritt: am Spiel belegen, ob die Barriere dort entsteht; Code in Schritt 3.
Konzept 09, „Krieger: Urimpuls für sich oder Urflackern für andere“.

### Krieger: unter Holmgang und unter 30 % keine Einzelabwehr · N

Endet Holmgang bei 1 LP, trifft das Rudel den Krieger ohne Verdammnis und Schutzwall, weil sie unter Holmgang nicht
fielen; die 30 % sind ohne Herleitung.
Ort: `WAR_Reborn.DefenseSingleAbility`.
Nächster Schritt: Minderung, deren Wirkdauer Holmgangs Ende überdauert, nach dem Verlauf zulassen; Code in Schritt 3.
Konzept 09, „Wie RSR sie nutzt, und was davon richtig ist“.

### Geteiltes Leid: Resistenzsenkung zählt nicht als Verwundbarkeit · N

Legt ein Tankbuster eine Resistenzsenkung statt einer Verwundbarkeit, bleibt Geteiltes Leid aus, und der zweite,
verstärkte Treffer trifft den Tank; ein Co-Tank mit Resistenzsenkung gilt als sicherer Empfänger.
Ort: Tankwechsel nach einem Tankbuster (`TankSwapWatch`).
Nächster Schritt: Status mit Schadenserhöhung je Art erheben; Code in Schritt 3.
Konzept 09, „Tankwechsel nach einem Tankbuster: Geteiltes Leid auf den anderen Tank“.

### Co-Tank in Gefahr: Rechnung gegen den zuletzt gesehenen Tankbuster · N

Vor dem ersten Tankbuster eines Gegners oder vor einem härteren als dem letzten nimmt RSR dem Co-Tank mit niedrigen
LP den Gegner nicht ab; er nimmt den Treffer.
Ort: `ObjectHelper.CanProvoke`, Fall B.
Nächster Schritt: Aktion des angekündigten Treffers oder höchster gemessener des Gegners; Code in Schritt 3.
Konzept 09, „Die andere Seite: den Gegner einem Co-Tank in Gefahr abnehmen“.

### Rettung des Co-Tanks unter Living Dead · N

Ein Dunkelritter, dessen Living Dead die Notrettung war, wird weiter geschlagen und muss Walking Dead überstehen, auch
wenn die Heilung Living Dead mit der Option aus nicht als Schutz wertet.
Ort: `ObjectHelper.CanProvoke`, `CanBeHealed`.
Nächster Schritt: Rettung an `WithholdHealingForLivingDead` binden; Code in Schritt 3.
Konzept 09, „Die Living-Dead-Rückhaltung“.

### Living Dead unter der Sterbe-Schwelle: Freigabe, wenn der Schadensstrom abreißt · N

Reißt der Schaden unter `HealthForDyingTanks` vor dem Ablauf von Living Dead ab, steht der Träger nach dem Ablauf bis
zu zwei GCDs sterblich und ungeheilt.
Ort: Living-Dead-Rückhaltung, Vorlauf.
Nächster Schritt: Freigabe ohne angreifenden Gegner; Code in Schritt 3.
Konzept 09, „Grenzen der Living-Dead-Regel“.

### Spontaneität für die Wiederbelebung, während ein Mitglied kritisch ist · N

Fällt Spontaneität für die Wiederbelebung, halten die Heiler ihre Heil-GCDs zurück, auch wenn ein Mitglied in der
kritischen Klasse steht; welcher Weg sie im Fall Cuff of the Son zurückhielt, ist unbelegt.
Ort: Einschub in `EmergencyAbility`, `SwiftRaisePending`.
Nächster Schritt: Bedingung „kein Mitglied kritisch“ festlegen und am Code prüfen; Code in Schritt 3.
Konzept 11, „Die Regel“.

### Wiederbelebung anderer unter der eigenen Temporären Unverwundbarkeit · N

Ein frisch aufgehobener Heiler wartet bis zu 5 s mit der nächsten Wiederbelebung, auch wenn kein angekündigter Treffer
in seinem Schutz landet.
Ort: Schutz nach der eigenen Wiederbelebung.
Nächster Schritt: Wiederbelebung ohne angekündigten Treffer zulassen; Code in Schritt 3.
Konzept 11, „Nach der eigenen Wiederbelebung“.

### Searing Light: Ausweichen in den Ifrit-Block ohne Anlauf · N

Sind alle Burstphasen von anderen belegt und steht der Beschwörer nicht am Ziel, wartet die Ladung auf den
Titan-Block, obwohl der Ifrit-Block auch ohne Anlauf über 20 s mehr in den Buff bringt (4840 gegen 4400 Potenz).
Ort: Ausweichglied im Zündausdruck von `SMN_Reborn.AttackAbility`.
Nächster Schritt: Ausweichen auch im Ifrit-Block ohne Anlauf, Reihenfolge der Primals danach rechnen; Code in Schritt 3.
Konzept 12, „Mehrere Beschwörer: das Zündfenster“.

### Garuda nach einer Demi: Emerald Rite vor Slipstream unter Searing Light · N

Mit Slipstream auf dem zweiten Platz fällt nach einer Demi nur Aerial Blast (800) in den Rest des Buffs; mit Emerald
Rite zuerst wären es 1360 Potenz.
Ort: Reihenfolge des Garuda-Blocks in `SMN_Reborn`.
Nächster Schritt: Reihenfolge am Code lesen, Preis der späteren Slipstream rechnen; Code in Schritt 3.
Konzept 12, „Was in die Restzeit von Searing Light noch hineingeht“.

### Modell der Beschwörerphasen: ein Mountain Buster je Titan-Block · N

Kein Kampfverhalten; die Zahlen, mit denen Konzept 12 die Primals und den Ausweichblock abwägt, liegen im Modell zu
tief (Titan-Block 2320 statt 2800 Potenz, Zyklus 28 990 statt 29 950).
Ort: `.github/scripts/audit/smn_phase_potency.py` (`PRIMAL_BLOCKS`, Webplätze ohne Titan's Favor, Zuschlag in Solar).
Nächster Schritt: Modell gegen das Konzept berichtigen, mit Selbsttest; Code in Schritt 3.
Konzept 12, „Was eine Phase wert ist“.

### Erste Stufe der Flächengröße: stehende Barriere nicht gerechnet · N

Vor einem großen Raidwide, den stehende Schilde schon auffangen, fällt jede weitere Gruppenminderung, und ihre
Abklingzeit fehlt beim nächsten Treffer.
Ort: `DataCenter.AreaShareNow`, `DataCenter.AreaCastIsWorthMitigating`.
Nächster Schritt: Barriere des am wenigsten geschützten Mitglieds abziehen, Bilanz rechnen; Code in Schritt 3.
Konzept 13, „Antwort“.

### Flächenabwehr: Einzeltreffer auf den Spieler öffnet Gruppenminderungen · N

Ein gelisteter Kreis, der nur ihn trifft, öffnet mit der Flagge auch Divine Veil, Sacred Soil oder Troubadour; die
Abklingzeit fehlt beim nächsten Raidwide.
Ort: Flächenabwehr-Flagge (`IsHostileCastingAOEForMyDefense`, Leser im Dispatch).
Nächster Schritt: Gruppenminderungen ab zwei erreichten Mitgliedern, Spreads über alle Instanzen zählen; Code in Schritt 3.
Konzept 13, „Wen ein gelisteter Flächencast erreicht“.

### Flächenform: Wind-up der Art 1 ohne Reichweite auf den Wirkenden · N

Ob ein Wind-up wie Head-splitting Roar beim ersten Wirken die Flächenabwehr öffnet, legt das Konzept nicht fest; davon
hängt ab, ob der Folgetreffer auf die Gruppe vorab gemindert wird.
Ort: `DataCenter.AreaCastReaches`.
Nächster Schritt: Verhalten am Code lesen, Form festlegen; Code in Schritt 3.
Konzept 13, „Wen ein gelisteter Flächencast erreicht“.

### Einzelabwehr der Schadensausteiler: Duty-Support-Tank als Tank erkannt? · N

Ob RSR einen Duty-Support-Tank über `ClassJob` als Tank erkennt, ist unbelegt. Wird er nicht erkannt und gehört die
Maske von BossModReborn zu einem anderen Ereignis, gilt die Gruppe als ohne Tank, und jeder angekündigte Tankbuster
öffnet die Einzelabwehr der Schadensausteiler, etwa Radiant Aegis, die beim nächsten Raidwide fehlt. Ort:
Rollenerkennung der Gruppenmitglieder; Näherung „kein lebender Tank“ in `SingleHitReachesPlayer`. Nächster Schritt: am
Code und an FFXIVClientStructs (`InfoProxyPartyMember`) prüfen. Konzept 13,
„Tankbuster und die Einzelabwehr der Schadensausteiler“.

### Einzelabwehr des Tanks: unbekannte Maske zählt als Treffer · N

Ein angekündigter Tankbuster auf den anderen Tank, dessen Maske BossModReborn nicht nennt, verbraucht beim Tank
Verdammnis und Schutzwall, die danach beim eigenen Buster fehlen.
Ort: `SingleHitReachesPlayer`, Tankzweig von `ShouldAddDefenseSingle`.
Nächster Schritt: Treffer nur als Ziel des Wirkenden oder mit höchster Feindschaft; Code in Schritt 3.
Konzept 13, „Wen ein gelisteter Flächencast erreicht“.

### Blickrichtung beim Ablauf: No-Casting-Fall (b) und Zwangsmarsch-Halten abgleichen · N

Unter Glossomorph, Flesh Forward und Back und Directed Grotesquerie geht die Wirkung beim Ablauf in die Blickrichtung
wie beim Marschbefehl. RSR sperrt dort in den letzten 3 s jeden Druck, auch Aktionen, die nicht drehen, und davor
keinen; beim Marschbefehl hält es nur Aktionen, die drehen oder springen, über ein gemessenes Fenster. Dieselbe Lage
kostet so entweder unnötig Schaden oder lässt eine Drehung vor den letzten 3 s zu.
Ort: `NoCastingStatusHelper.ResolveWindow`, `FacingHold`.
Nächster Schritt: am Code die beiden Wege vergleichen und eine Regel für Wirkungen in Blickrichtung beim Ablauf
ableiten; Code in Schritt 3.
Konzept 03, „Blickrichtung halten vor einem Zwangsmarsch“.

### Blickwache: Ort des Auges bei Thordan und Break IV · N

Für Thordans Blick (#5257 und Verwandte) und Break IV von Cloud of Darkness setzt RSR das Auge beim Wirkenden, weil keine dieser
Aktionen ein Bodenziel hat; ob dort das Auge steht, ist unbelegt. Steht es woanders, dreht RSR den Spieler vom falschen
Punkt weg, bis der Rückfall nach einem Treffer greift.
Ort: Blickwache, Klassen unter *Unsicher*, `gaze_actions.py`.
Nächster Schritt: je Klasse am Paketort belegen, dass der Wirkende am Auge steht, sonst die Ausnahme streichen; Code in
Schritt 3.
Konzept 03, „Blickangriffe: nicht in einen Blick drehen“.

### Blickwache: Rand von 1° statt der gemessenen Unschärfe · N

RSR hält 1° Abstand zur Grenze eines Blicks, gemessen ist eine Unschärfe von 0,4°. Jede sichere Lücke ist dadurch 1,2°
schmaler als nötig; ein fester Wert ohne Herleitung.
Ort: Blickwache, Wahl der Richtung.
Nächster Schritt: den Rand aus der gemessenen Unschärfe ableiten; Code in Schritt 3.
Konzept 03, „Blickangriffe: nicht in einen Blick drehen“.

### Vorfilter: Zeitfenster an kurzen gelisteten Casts nachzählen · N

Ein gelisteter Flächencast von höchstens einem GCD Gesamtzeit öffnet die Minderung nie. An den Protokollen vom Oktober
war das dreimal der Engpass; 33 von 181 Treffern ohne Abwehr blieben unzugeordnet.
Ort: `IsHostileCastingBase`, Zeitfenster.
Nächster Schritt: die Auszählung an seinen jüngsten Protokollen wiederholen, jeden Treffer zugeordnet, und das Fenster mit
dieser Bilanz entscheiden.
Konzept 13, „Der Vorfilter davor: der unterbrechbare Cast“.

### Kegelform: Winkel aus dem Omen am Modulcode gegenprüfen · N

Zeigt das Omen eines Kegels nicht den Winkel des Treffers, zählt RSR Mitglieder am Rand als nicht getroffen;
Selbstschutz, Flächenabwehr und die Sperre des Zauberbeginns fehlen dort.
Ort: Formprüfung der Kegel, Winkel aus dem Omen.
Nächster Schritt: je Kegelaktion mit „fan“ im Omen den Winkel im Modulcode von BossModReborn (`AOEShapeCone`) mit dem
Omen vergleichen, wie bei den Ringen (A922).
Konzept 13, „Wen ein gelisteter Flächencast erreicht“.

### Flächenanzeige: Abstimmung mit BossMods Anzeige in der Welt · N

In einem Kampf mit BossMod-Modul und dessen Anzeige in der Welt zeichnet RSR womöglich auch die Flächen nicht, die das
Modul nicht kennt; sind dazu Splatoons Projection an, zeigen BossMod und Splatoon dasselbe Wirken, bei abweichendem
Modul in zwei Formen.
Ort: Flächenanzeige, Wahl der Quelle.
Nächster Schritt: RSR weicht BossMod je Aktion, die das Modul zeichnet; Doppelung mit Splatoon nur für die Dauer des
Moduls sperren; Code in Schritt 3.
Konzept 13, „Flächenanzeige: eine richtige Anzeige je Wirken (Spiel, BossMod, Splatoon, RSR)“.

### Flächenanzeige: Splatoons Kegel über einem Omen · N

Für 181 Kegel mit Omen ohne Winkelziffern zeichnet Splatoon eine 180°-Hälfte über die Markierung des Spiels; er sieht
zwei Formen für eine Fläche.
Ort: Flächenanzeige, Sperrliste der Projection.
Nächster Schritt: diese Kegel wie die falschen Ringe in Splatoons Sperrliste eintragen; Code in Schritt 3.
Konzept 13, „Flächenanzeige: eine richtige Anzeige je Wirken (Spiel, BossMod, Splatoon, RSR)“.

### Flächenanzeige: Fluchtbedingung fester Kreise · N

Gilt die Bedingung „man kann dem Kreis entkommen“ in jedem Bild, verschwindet die Markierung kurz vor dem Treffer, während
er noch darin steht.
Ort: Flächenanzeige, Kreise mit festem Mittelpunkt.
Nächster Schritt: am Code prüfen, ob ein einmal gezeichneter Kreis bis zum Treffer bleibt; Code in Schritt 3.
Konzept 13, „Flächenanzeige: eine richtige Anzeige je Wirken (Spiel, BossMod, Splatoon, RSR)“.

### Sperren vor Limit Break und Kanal: ungelisteter Cast, der alle erreicht · N

Ein Raidwide, der nie in die Flächenliste kommt (Option aus, Gruppe unter vier, Kreszentia allein), gilt bei jedem Wirken
als ausweichbar; Limit Break, langer Kanal und Zauberbeginn warten jedes Mal bis nach dem Treffer.
Ort: `CastingEnemies`, `FirstDodgeableWithin`, `CertainDodgeableWithin`.
Nächster Schritt: die Formprüfung „erreicht jedes lebende Mitglied“ auch für ungelistete Casts.
Konzept 13, „Was nur ein Schritt vermeidet, liest jeden wirkenden Gegner, gelistet oder nicht“; Konzept 03, „Limit
Break allein“, „Ausweichen in der Sperre (Tank, Heiler)“.

### Tankbuster-Serie: Fenster am GCD des Beobachters · N

Spielt er einen Job mit einem GCD unter dem Trefferabstand (Mönch ab Stufe 76 mit 2,0 s), zerfällt eine Serie wie
Knallregen in Einzeltreffer; der Plan rechnet dann mit einem Treffer statt mit der Summe.
Ort: Zuordnung der Tankbuster-Serie, Serienfenster.
Nächster Schritt: Untergrenze 2,5 s unabhängig vom Job; Code in Schritt 3.
Konzept 13, „Die Tankbuster-Tabelle“.

### Gezielte Treffer auf Nicht-Tanks: LP-Vorrat des Jobs · N

Hat ein gezielter Zauber bisher nur einen Nahkämpfer getroffen, unterschätzt sein Anteil den Treffer für Fernkämpfer,
Magier und Heiler um bis zu rund 10 %; ein Treffer knapp über dem Anteil eines großen Schildes bleibt dort ungemindert.
Ort: Tabelle der gezielten Treffer auf Nicht-Tanks, Leser `AimedHitLeaves`.
Nächster Schritt: Anteil mit dem Verhältnis der LP-Modifikatoren der Jobs umrechnen; Code in Schritt 3.
Konzept 13, „Die Tankbuster-Tabelle“.

### Kein Raidwide: gelieferte Einträge und ein Tank-Kegel auf alle vier · N

Steht ein Tankbuster in der gelieferten Flächenliste oder traf ein Tank-Kegel einmal alle vier einer Vierergruppe,
übergeht jeder Tankbuster-Leser seinen Wert auf Dauer; ein tödlicher Tankbuster verliert Plan, Tankwechsel und
Unverwundbarkeit.
Ort: Einordnung als Raidwide in der Tankbuster-Tabelle.
Nächster Schritt: Ids der Tankbuster-Liste ausnehmen und die Einordnung bei einem späteren Treffer auf nur einen Tank
aufheben; Code in Schritt 3.
Konzept 13, „Die Tankbuster-Tabelle“.

### Tiefe Gewölbe: Messung mit starker Ausrüstung einsparend gelesen · N

Mit starker Gewölbe-Ausrüstung gemessen, gilt ein Flächen- oder Tankbuster-Wert im nächsten Speicherstand mit schwacher
Ausrüstung als zu klein; Größenregel und Tankbuster-Plan sparen Schutz, den der Treffer braucht.
Ort: Lesen der gelernten Werte in den Tiefen Gewölben.
Nächster Schritt: dort gemessene Werte nur schützend lesen; Code in Schritt 3.
Konzept 13, „Die Tankbuster-Tabelle“.

### Flächentabelle: Treffer unter einer anderen Id als der Cast · N

Serien, deren Treffer unter einer anderen Id als der gelistete Cast landen (Tosende Hyperkanone, Pechschwarzer Pfad,
Dimension Null), misst die Flächentabelle nicht; sie bleiben unbewertet und kosten bei jedem Cast Gruppenminderung.
Ort: Messung der Flächentabelle, Zuordnung der Treffer.
Nächster Schritt: Treffer über den Namen dem laufenden gelisteten Cast zuordnen, wie bei Tankbustern; Code in Schritt 3.
Konzept 13, „Grenzen der Messung“.

### Markertreffer: mehrere Bosse eines Gebiets mit demselben Marker · N

Zeigen zwei Bosse eines Gebiets denselben Marker-Pfad, plant der Tank den nächsten mit Aktion, Verzug und Schaden des
zuletzt gesehenen; der Plan endet zu früh oder die Unverwundbarkeit kommt zu spät.
Ort: Schlüssel der Markertreffer (Gebiet und Pfad).
Nächster Schritt: Schlüssel um den Wirkenden erweitern; Code in Schritt 3.
Konzept 13, „Stufe 6: Senken der nur schützend gelesenen Speicher“.

### Toleranz für Markerverzug und Crucible-Last ohne Herleitung · N

Markerverzug und Crucible-Last werden mit der Toleranz eines Schadenswurfs und der Zahl drei aus der Flächentabelle
widerlegt; Rauschen kann einen richtigen Wert ersetzen oder ein echter neuer Wert ihn nie.
Ort: Widerlegung der Markertreffer und der Crucible-Werte je Rangstufe.
Nächster Schritt: Toleranz und Mindestzahl je Größe aus der gemessenen Streuung herleiten; Code in Schritt 3.
Konzept 13, „Stufe 6: Senken der nur schützend gelesenen Speicher“.

### Flächentabelle: Serien aus der alten Datei sinken nie · N

Eine Flächenserie, deren Wert aus der alten Datei stammt, behält nach einem abschwächenden Patch für immer ihren alten
Anteil und kostet je Cast eine Gruppenminderung.
Ort: Messung der Flächentabelle, saubere und unsaubere Messungen.
Nächster Schritt: nur den Endstand einer Serie sauber führen, Teilsummen unsauber; Code in Schritt 3.
Konzept 13, „Stufe 3: Senken nach Regel 5, 5b und gleichbleibendem Abfall“.

### Flächentabelle: Güte des gelernten Anteils innerhalb einer Version ungeprüft · N

Ein Anteil, den eine Barriere zu niedrig hielt, lässt Minderung aus, bis ein härterer Treffer ihn hebt; einer, den ein
Fehlschlag zu hoch setzte, zieht Minderung, die der Treffer nicht braucht, bis die Revision ihn senkt.
Ort: Messung der Flächentabelle beim nächsten Einschlag derselben Aktion.
Nächster Schritt: gespeicherten Anteil gegen den beobachteten halten und den Fehler selbst herausrechnen, mit den
Schranken der Senkregeln; Code in Schritt 3.
Konzept 13, „Was der gemessene Anteil im Kampf trägt“.

### Schädliche Casts: Landung auf einem Mitglied, das den Status schon trägt · N

Zwei Casts kurz nacheinander können eine Aktion widerlegen, die ihren Status legt, wenn er beim zweiten schon liegt;
danach wird sie nicht mehr gestoppt.
Ort: Sichtungen der schädlichen Casts.
Nächster Schritt: ein Mitglied mit dem gelernten Status nicht als erreicht zählen; Code in Schritt 3.
Konzept 13, „Stufe 7: Gelernte Listen außerhalb der Schadenstabellen“.

### Maschinist: volle Ladungen von Doppelschach und Schachmatt verfallen im Flammenwerfer · N

Auf genau drei Gegnern mit vollen Ladungen kostet der Flammenwerfer rund 80 Potenz, statt zu gewinnen, weil in seinen
10 s je Aktion ein Drittel einer Ladung verfällt.
Ort: Einsatzregel des Flammenwerfers.
Nächster Schritt: eine volle Ladung im Weave vor dem Kanal ausgeben; Code in Schritt 3.
Konzept 01, MCH, „Flamethrower fällt anstelle des Füllers auf ein stehendes Rudel“.

### Samurai: Meikyo Shisui ohne Higanbana auf dem Ziel · N

Unter mehreren Zielen und auf einem neuen Ziel liegt kein Higanbana; wartet Meikyo dann darauf, stehen beide Ladungen
voll, und im Rudel fehlen die Meikyo-Folgen.
Ort: Meikyo-Regel des Samurai.
Nächster Schritt: Higanbana nur verlangen, wo es gehen darf, sonst gehen, bevor die Ladungen voll stünden; Code in
Schritt 3.
Konzept 01, SAM, „Meikyo Shisui und Higanbana“.

### Rotmagier: Manaleiter vor Embolden ohne Herleitung · N

Die Schwellen 60, 70, 90 und ihre Grenzen 80, 40, 15 s sind feste Werte; ändern sich GCD, Embolden oder Kosten, wartet
die Kombo zu lange oder zu kurz.
Ort: Manaschwellen des Rotmagiers vor Embolden.
Nächster Schritt: Schwellen aus Zeit bis Embolden, Manazuwachs und Kosten herleiten und am Modell prüfen; Code in
Schritt 3.
Konzept 01, RDM, „Mana vor Embolden“.

### Abgleich mit The Balance: ungeprüfte Punkte · N

Ob No Mercy (Revolverklinge) an der Einwebposition fällt, die The Balance je GCD-Geschwindigkeit nennt, und ob Barde
(Bloodletter nicht bei drei Ladungen) und Pictomancer (Musen nicht überlaufen) über die Ladungsregeln hinaus mit The
Balance übereinstimmen, ist ungeprüft; weicht eine ab, fehlt in jedem Fenster Schaden, ohne dass der Abgleich es zeigt.
Ort: Abgleich der Revolverklinge, des Barden und des Pictomancers mit The Balance.
Nächster Schritt: die Guides der drei Jobs lesen und gegen die Konzeptstellen halten; Code in Schritt 3.
Konzept 14, „Tanks“ und „Schadensausteiler: Ressourcen und Buffs“.

### Negativliste der Tankbuster-Marker: ein Fehlschlag listet einen bestätigten Marker · N

Ein Fehlschlag nach einem Phasenwechsel oder abgebrochenen Zauber listet einen Marker, den Treffer im Gebiet schon
bestätigt haben; beim nächsten Auftreten bekommt der Markierte keine markerbasierte Abwehr.
Ort: `TankbusterMarkerWatch`.
Nächster Schritt: Loop zur Konstruktion im Konzept, Code in Schritt 3.
Konzept 09, „Tankbuster-Marker: Erkennung und Negativliste“.

### Maschinist: Hypercharged wartet gegen Trash auf Wildfire · N

Mit Wildfire nur auf Bossen wartet die freie Überhitzung aus Barrel Stabilizer gegen Trash bis zur letzten Gelegenheit;
stirbt das Rudel vorher, gehen die fünf Schüsse an das nächste oder verfallen.
Ort: Rückfall vor Ablauf des Maschinisten.
Nächster Schritt: Loop zur Konstruktion im Konzept, Code in Schritt 3.
Konzept 01, MCH, „Hypercharged fällt in der letzten Gelegenheit, wenn Wildfire ausbleibt“.

### Tänzer: Partnerwechsel gegen Standard Finish und Devilment des alten Partners · N

Ob Ending dem alten Partner Standard Finish und Devilment nimmt, ist unbelegt; wenn ja, kostet ein Wechsel direkt nach
einem Finish oder in Devilment den Bonus bis zum nächsten Finish.
Ort: `DancerRotation.DancePartnerNeedsChange`.
Nächster Schritt: Statuszeilen des alten Partners beim Ending in einem Mitschnitt mit Tänzer messen, dann Loop zur
Konstruktion im Konzept, Code in Schritt 3.
Konzept 01, DNC, „Tanzpartner neu wählen“.

### Heilung: „Heilen, wo die Heilung ganz trifft“ als wählbare Haltung · N

Wer die Gruppe voller halten will, bekommt mit um 20 Punkte höheren Schwellen dieselbe Sicherheit wie mit der Messregel,
aber mit knapp einem Heilzauber und bis zu 7 Punkten Überheilung mehr.
Ort: Heilschwellen der Heiler.
Nächster Schritt: Loop zur Konstruktion im Konzept, Code in Schritt 3.
Konzept 18, „Heilung“.

### Einstellungen von PvP, Masked Carnivale, Blaumagier und Beastmaster einordnen · N

Die Erhebung vom 25.10.2026 hat PvP, den Masked Carnivale und die Rotationseinstellungen von Blaumagier und Beastmaster
nicht bewertet; eine feste Zahl, die das Spiel beantworten könnte, bleibt dort ungeprüft. Ort: Einstellungen von PvP,
Masked Carnivale, Blaumagier, Beastmaster. Nächster Schritt: Erhebung und Einordnung im Konzept. Konzept 18, „Bestand“.

### Einstellungen mit fester Zahl für eine Größe zur Laufzeit · N

„Boss time to kill“, „Dying time to kill“, „Dying HP“, „Use Lucid Dreaming below this MP“, „Downtime healing delay
range“, „Out of combat delay range“ und „Countdown lead time“ tragen eine Größe, die das Spiel oder RSR misst, als feste
Zahl; eine falsche Bossgrenze greift am falschen Gegner, eine falsche Lucid-Grenze verschenkt MP oder unterschreitet die
Rücklage.
Ort: die genannten Einstellungen und ihre Leser.
Nächster Schritt: je Einstellung den Nachteil der Automatik bestimmen, Loop zur Konstruktion im Konzept, Code in
Schritt 3.
Konzept 18, „Ziele“, „Tarnung: Zufallsverzögerungen“, „Wiederbelebung, Verbrauchsgüter, MP“, „Takt“.

### Zauber auf ein Ziel, das während des Wirkens stirbt · N

Ob das Spiel einen solchen Zauber abbricht, ist unbelegt; davon hängt ab, ob „Stop casting when the target dies“ wirkt
oder 0,5 bis 1 s je Fall kostet.
Ort: „Stop casting when the target dies“.
Nächster Schritt: in seinen Mitschnitten messen, dann Konzept.
Konzept 18, „Tarnung: Zufallsverzögerungen“.

### Stop healing when enemies will die within: keine Gefahrenausnahme · N

Ein Tank oder Damage Dealer bei niedriger Gesundheit hält seine Selbstheilung zurück, solange die Gegner bald sterben,
während sie weiter treffen; ohne lebenden Heiler kann er am Ende eines Rudels sterben.
Ort: `StateUpdater`.
Nächster Schritt: Loop zur Konstruktion im Konzept, Code in Schritt 3.
Konzept 18, „Heilung“.

### Crucible: Gerufene enden mit dem Hauptgegner · N

Fällt der Hauptgegner, verschwinden die Gegner, die er im Kampf gerufen hat; die Zielreihenfolge rechnet ihren Schaden
bis zu ihrem eigenen Fall und schlägt sie zuerst, auch wenn der Hauptgegner gleich fiele und sie mitnähme.
Ort: Zielreihenfolge des Beastmaster im Crucible (K3).
Nächster Schritt: Konstruktion im Konzept prüfen, Code in Schritt 3.
Konzept 21, „K3 – Wen RSR angreift: größter Nutzen für den Kampf und das Brett“.

### Crucible: Untergrenze und Ankunftsregel nur ohne bereites Horn · N

Ab Werk kommt Zähnefletschen nur, wenn kein anderes Horn bereit ist; steht eines bereit, deckt dich der Begleiter an
deiner Untergrenze und vor einer Irrlicht-Explosion nicht, und ein weiterer Treffer kann den Lauf beenden.
Ort: Zähnefletschen des Beastmaster im Crucible (K9, Regeln 1 und 3; K3, Ankunftsregel).
Nächster Schritt: Konstruktion im Konzept prüfen, Code in Schritt 3.
Konzept 21, „K9 – Feindseligkeit: wer die Treffer nimmt und wo gekämpft wird“.

### Crucible: Rückstoßrolle im Kader ohne belegten Schaden · N

Die Kaderwahl hält einen Unhold für jeden Rückstoß, den BossModReborn nennt, auch wo der Stoß folgenlos bleibt; unter
„Score“ kostet der Platz eine Bonusstufe der Teamgröße oder den Bonus des Teams einer Gattung.
Ort: Kaderempfehlung im Crucible (K7, Gattungen aus BossModReborn).
Nächster Schritt: Konstruktion im Konzept prüfen, Code in Schritt 3.
Konzept 21, „K7 – Kader vor dem Brett“.

### Beastmaster: gesenkte Treffsicherheit zählt gleichrangig als Schutz · N

Ultrasonics und Sticky Tongue zählen in der Hornwahl wie ein Schutzentfesseln, obwohl unbelegt ist, wie viel Schaden
10 % Treffsicherheit abhält; sie können einen Begleiter verdrängen, der jeden Treffer seiner Art mindert.
Ort: Hornwahl des Beastmaster (B2, B5) und Hornfenster im Crucible (K5, Stufe 2).
Nächster Schritt: Konstruktion im Konzept prüfen, Code in Schritt 3.
Konzept 01, „C4 – Gesenkte Treffsicherheit zählt als Schutz, wo sie beziffert ist“; Konzept 21, „K5 – Zustände“.

### Crucible: Elementarschutz nach den Aktionen des Blatts · N

Formic Pheromones und Strut zählen im Crucible nie als Schutz, obwohl das Blatt die Aktionen jedes Gegners nennt und
das Aktionsblatt ihr Element; gegen Wasser-, Erd- oder Eiszauber bleibt dieser Schutz ungezählt.
Ort: Hornwahl des Beastmaster im Crucible (C2, K5).
Nächster Schritt: Zuordnung von `Action.Aspect` belegen, Konstruktion im Konzept prüfen, Code in Schritt 3.
Konzept 21, „K5 – Zustände“.

### Crucible: gefütterter Begleiter ruht nur mit Lassi oder Lilie · N

Ein gefütterter Begleiter mit wenig LP ruht nicht mit, wenn er weder Lassi noch Lilie aß, auch wo ihn die Rast weit
über seine LP mit Futter hebt; er geht ungeheilt in den nächsten Kampf.
Ort: Vorauswahl der Campsite (K10, „Futter an der Rast“).
Nächster Schritt: Konstruktion im Konzept prüfen, Code in Schritt 3.
Konzept 21, „K10 – Zwischen den Kämpfen (Campsite, Laden, Weg, Rauchbombe)“.

### Crucible: Rast rechnet mit der rohen Last statt mit Nettoverlust und Senke · N

Die Vorauswahl der Campsite rechnet die Strecke mit dem Schaden ohne die Heilung der Begleiter; auf Brett 1 lag die
Last des Endkampfs so beim Fünffachen des gemessenen Verlusts. Begleiter ruhen seltener mit, und ein Endkampf-Heiler
geht mit weniger LP in den Endkampf.
Ort: Vorauswahl der Campsite (K10, „Last je Kampf“).
Nächster Schritt: Konstruktion im Konzept prüfen, Code in Schritt 3.
Konzept 21, „K10 – Zwischen den Kämpfen (Campsite, Laden, Weg, Rauchbombe)“.

### Crucible: Schutz nach Plan wiegt die Senke statt des Fangwerts · N

Ohne Gegenstandsbonus geht ein gehaltener Schutzgegenstand in den Kampf mit der tiefsten Senke; auf Brett 1 in
Kampf 3 (roh 22 %) statt im Endkampf (roh 60 %), wo er mehr als doppelt so viel abfinge. Die Sicherheit ist nicht
berührt.
Ort: Schutz nach Plan im Gegenstandsschritt (K15, „Regel 1 – Schutz nach Plan“).
Nächster Schritt: Konstruktion im Konzept prüfen, Code in Schritt 3.
Konzept 21, „K15 – Punkte der Bewertung“.

### Crucible: Horn im Schatz vor einem zweiten Leben · N

Bietet ein Schatz Horn und zweites Leben und ist ein Begleiter gefallen, nimmt RSR das Horn; ohne gehaltenes
zweites Leben fehlt dann der Schutz gegen den eigenen Tod.
Ort: Schatzwahl (Horn der Rückkehr, Regel 2; K13, „Wahl“).
Nächster Schritt: Konstruktion im Konzept prüfen, Code in Schritt 3.
Konzept 21, „Horn der Rückkehr“.

### Crucible: Kombo-Auslöser zählen für Excellence und TP-Erholung verschiedene Mengen · N

Heldenkrone und die Teile mit TP-Erholung haben denselben Auslöser, die Skala zählt ihn verschieden; eines der
beiden Teile wiegt falsch, und welche Kombos auslösen, ist unbelegt.
Ort: Skala für Ausrüstung, Stufen 2 und 4.
Nächster Schritt: Konstruktion im Konzept prüfen, Code in Schritt 3.
Konzept 21, „Wirkungen außerhalb der Skala“.

### Crucible: Bewertung zählt keine Stapel und keine Teilwirkung von Excellence · N

Wie viele Stapel des Schützenden Schilds zum Treffer stehen und ob Excellence jeden Angriff aufhebt, legt die
Bewertung nicht fest; der Schild wiegt je nach Lesart 5 oder bis 40 % auf die magischen Treffer.
Ort: Bewertung der Status bei Treffer und Block.
Nächster Schritt: Konstruktion im Konzept prüfen, Code in Schritt 3.
Konzept 21, „Wirkungen außerhalb der Skala“.

### Crucible: Bewegungstempo ohne Messung im Kampf gewogen · N

Die Mystischen Schuhe wiegen so viel wie −17,6 % erlittener Schaden, Genji-Rüstung und Streitaxt kosten 13 % Last,
beides auf einer Schätzung aus zwei Brettern, die keine Messung im Kampf korrigiert.
Ort: Skala für Ausrüstung, Stufe 4.
Nächster Schritt: Konstruktion im Konzept prüfen, Code in Schritt 3.
Konzept 21, „Wirkungen außerhalb der Skala“.

### Crucible: Skala nimmt Nennwert und alten Rückfall statt der eigenen Messung · N

Ausweichen zählt mit dem Nennwert, gemessen wirkte es zu rund 0,8; der Auto-Anteil vor der ersten Messung ist 57 %
statt der über 19 Mitschnitte gemessenen 47,1 %. Ausweich- und Angriffsteile wiegen um ein Fünftel bis ein Sechstel
zu hoch.
Ort: Skala für Ausrüstung, Ausweichen und Tempo.
Nächster Schritt: Konstruktion im Konzept prüfen, Code in Schritt 3.
Konzept 21, „Wirkungen außerhalb der Skala“.

### Crucible: K2 hält ein Horn nur, solange ein anderes bereit ist · N

Steht ein Begleiter draußen und ist kein anderes Horn bereit, kommt der für spätere Gegner gehaltene und ersetzt
ihn; gegen die erwarteten Gegner fehlt er dann.
Ort: Hornwahl nach Lage (K2, gebaut).
Nächster Schritt: Konstruktion im Konzept prüfen, Code in Schritt 3.
Konzept 21, „Crucible of the Unbroken: Bretter, Kämpfe, Strategien“.

### Crucible: Schwächezuschlag mit kritischen und gestärkten Treffern gemessen · N

Kritische Treffer und zeitweise Schadensstärkungen gehen in das Verhältnis ein; treffen sie schwache und andere Gegner
ungleich, verschiebt sich der Zuschlag und damit, welcher Begleiter den langen Einsatz bekommt. Ort: K1, Zuschlag
gemessen, Gegenthese 3. Nächster Schritt: Konstruktion im Konzept prüfen, Code in Schritt 3. Konzept 21,
„K1 bis K3 zur Laufzeit: Zuschlag und Reihenfolge“.

### Crucible: Verkaufsrückfrage im deutschen Client · N

„Sell and buy“ prüft die Rückfrage des Spiels an einem nur englisch belegten Wortlaut; im deutschen Client hält es
bei jedem Verkauf an oder erkennt ein falsches Stück nicht.
Ort: Verkauf im letzten Laden, Wahl (B) (A1027).
Nächster Schritt: Konstruktion im Konzept prüfen, Code in Schritt 3.
Konzept 21, „Plätze über das Brett (A1009)“.

### Crucible: Zufluss der Beute ohne Beuterate und ohne Mindestzahl an Fenstern · N

Ohne Diebesausrüstung erwartet der Laden mehr Beute, als kommt, und kauft früh zu wenig Heilung; mit ihr kommt
mehr, und das Inventar läuft voll. Schon ein gezähltes Fenster gilt als Mittel.
Ort: Was gilt (Verbund), 1.
Nächster Schritt: Konstruktion im Konzept prüfen, Code in Schritt 3.
Konzept 21, „Plätze über das Brett (A1009)“.

### Crucible: Verkaufsvorrat gierig statt über die Kombinationen gewählt · N

Der Laden wählt Verkäufe und Käufe Stück für Stück; ein Satz aus zwei Verkäufen und einem starken Teil samt Heilung,
der mehr Sicherheit bringt, kann ihm entgehen.
Ort: Verkaufbarer Vorrat, Optionen (A1014).
Nächster Schritt: Konstruktion im Konzept prüfen, Code in Schritt 3.
Konzept 21, „Plätze über das Brett (A1009)“.

### Crucible: Füllen ab der Levelgrenze, wo jeder Nachzügler an der Grenze von 255 steht · N

Unter Level bleiben Plätze leer, die Begleiter ab der Levelgrenze ohne Kosten für die Nachzügler füllen könnten, wo
jeder Nachzügler ohnehin die Grenze von 255 je Lauf erreicht; Reserve und Erfahrung der Gefüllten fallen weg.
Ort: Gegenposition (b) unter „Zusammengeführt“.
Nächster Schritt: Konstruktion im Konzept prüfen, Code in Schritt 3.
Konzept 21, „Leveln“.

### Masked Carnivale: Kontrollketten gegen die anfälligen Hauptgegner der Stufen 6 und 24 nicht gewogen · N

Auf Stufe 6 sind die Katoblepas für Bind und Slow anfällig und nicht mit dem Vibe Check zu lösen, auf Stufe 24 der
Viking für Bind und Slow, Viking und Magus für Tod und festen Schaden; kein Führer löst sie mit eigener Mechanik, und ob
eine Kette die Akte kürzt, ist nicht gerechnet.
Ort: Kontrollketten im Satz.
Nächster Schritt: Konstruktion im Konzept prüfen, Code in Schritt 3.
Konzept 22, „Kontrollketten im Satz“.

### Tiefe Gewölbe: Demiklon vor dem Pull · N

In Eureka Orthos kommt Unei erst im Bosskampf; ihr Schild und ihre Heilung fehlen beim ersten Treffer, und der Einsatz
kostet im Kampf einen Moment ohne Aktion. Ob ein Demiklon vor dem Pull den Boss selbst angreift, ist unbelegt.
Ort: Einsatz der Demiklone gegen einen Boss.
Nächster Schritt: Konstruktion im Konzept prüfen, Code in Schritt 3.
Konzept 23, „Tiefe Gewölbe: Magicite, Demiklone und Weihrauch“.

### Erster Aufbau der Rotationen: Frist von einem GCD nicht hergeleitet · N

Lädt das Plugin im Kampf oder wechselt er im Kampf erstmals auf einen Job, setzt die Rotation bis zu einen GCD lang
keine Aktion, auch keine Heilung, wo ein stehendes Bild 0,45 bis 1,1 s gekostet hätte.
Ort: Aufschub des Baus der Rotationen eines Jobs.
Nächster Schritt: Konstruktion im Konzept prüfen, Code in Schritt 3.
Konzept 24, „Der erste Aufbau der Rotationen eines Jobs“.

### Fehlertoleranz: Feldlesung über einen Nullzeiger außerhalb des try · N

Liest ein Detour außerhalb des try ein Feld über einen Zeiger der Spielstruktur, der in einer Lage `null` ist, endet das
Spiel mitten im Kampf; die Regel erlaubte das.
Ort: Detours, Prüfmittel der Hook-Fangstellen.
Nächster Schritt: Konstruktion im Konzept prüfen, Code in Schritt 3.
Konzept 24, „Fehlertoleranz: Code, den das Spiel aufruft“.

### ExceptionTrace: Kosten fremder Ausnahmen ungemessen · N

Wirft ein fremdes Plugin je Bild, erhebt RSRs Melder je Bild einen Stapel; diese Framezeit sieht keine Kostenzeile.
Ort: `ExceptionTrace`, Kostenzeile.
Nächster Schritt: Konstruktion im Konzept prüfen, Code in Schritt 3.
Konzept 24, „Fehlertoleranz: Code, den das Spiel aufruft“.

### Abhängigkeiten: keine begründete Ausnahme für eine nicht übernehmbare Fassung · N

Eine neue Fassung, die nicht baut oder ein Dalamud verlangt, das bei ihm noch nicht läuft, sperrt jeden Push, auch eine
dringende Korrektur einer Kampfregel; eingetragen lüde RSR bei ihm nicht.
Ort: `check_package_updates.py`. Nächster Schritt: Konstruktion im Konzept prüfen, Code in Schritt 3.
Konzept 24, „Abhängigkeiten auf dem neuesten Stand“.

### CI: Build und Schalterproben ohne Vergleichsbasis · N

Keine Wirkung im Kampf; ein PR nur mit Konzepten baut trotzdem, und eine neue Compilerfassung startet die
Schalterproben nicht, sobald sie nur bei Änderung laufen. Ort: `build.yaml`, Schritte zu Build-Eingaben und
Schalterproben. Nächster Schritt: Konstruktion im Konzept prüfen, Code in Schritt 3.
Konzept 24, „Kosten der CI“.

### Remote-Branches: Branch ohne eigenen Commit gilt als Löschfall · N

Keine Wirkung im Kampf; ein frisch angelegter Branch ohne eigenen Commit wird ihm als Löschfall gemeldet, obwohl an ihm
gearbeitet werden kann. Ort: `check_sync_state.py`, Löschfälle der Remote-Branches.
Nächster Schritt: Konstruktion im Konzept prüfen, Code in Schritt 3. Konzept 24, „Zustand der Remote-Branches“.

### PvP: Chain Stratagem nur auf Guard, halbierter Guard ausgelassen · N

Der Gelehrte hält Chain Stratagem zurück, bis ein Gegner Guard zieht; einen Gegner mit halbiertem Guard greift RSR
selbst nur mit Aktionen an, die Guard übergehen.
Ort: Gelehrten-Rotation in PvP, Zielwahl unter Guard.
Nächster Schritt: Konstruktion im Konzept prüfen, Code in Schritt 3.
Konzept 25, „PvP: Ziele unter Guard und Unverwundbarkeit“.

### PvP: Zielwahl ohne Verwundbarkeit und Minderung des Ziels · N

Bei gleichen LP schlägt RSR das Ziel unter Rampart (−50 %) statt das unter Rampage (+25 %), und eine Hinrichtung geht
auf ein Ziel, das sie überlebt.
Ort: Zielwahl in PvP, Hinrichtungen.
Nächster Schritt: Konstruktion im Konzept prüfen, Code in Schritt 3.
Konzept 25, „PvP: Wechselwirkungen und Synergien“.

### PvP: Nebula auch vor einem sicheren Kill gemieden · N

RSR verzichtet 8 s auf eine Revolverklinge unter Nebula, auch wenn eine Hinrichtung sie töten würde oder
kein anderes Ziel in Reichweite ist.
Ort: Gegner mit Stacheln in PvP.
Nächster Schritt: Konstruktion im Konzept prüfen, Code in Schritt 3.
Konzept 25, „PvP: Einschränkungen“.

### PvP: Meteodrive tötet mit 12.000 oder 24.000 · N

Mit 24.000 als Maß geht Meteodrive auf ein Ziel, das sich in den 3 s bis zum Nachschlag über die Grenze heilt und
überlebt; mit 12.000 bleibt ein Ziel verschont, das der Nachschlag sicher tötete.
Ort: Limit-Break-Pfad in PvP, Meteodrive.
Nächster Schritt: Konstruktion im Konzept prüfen, Code in Schritt 3.
Konzept 25, „PvP: Limit Break“.

### PvP: Bravery nur auf dich · N

Ein Mitglied in der kritischen Klasse, das Bravery 25 % weniger Schaden nehmen ließe, bekommt es nicht.
Ort: Bravery in den Rotationen des physischen Fernkampfs.
Nächster Schritt: Konstruktion im Konzept prüfen, Code in Schritt 3.
Konzept 25, „PvP: Wechselwirkungen und Synergien“.

### PvP: Zeitpunkte von Holy Sheltron, Smite, Swift und Elixir ohne Abwägung · N

Smite wartet auf 25 % LP, auch gegen ein Ziel unter Guard, das nur Smite träfe; Swift verbraucht sich bei Bereitschaft
und fehlt beim Stun; Holy Sheltron lässt Gegner bei 5 bis 6 y aus; das Elixir beginnt, während ein Gegner aus 25 y
trifft.
Ort: Rotationen der Nahkämpfer, des Paladins, Elixir in `TryPvPEmergency`.
Nächster Schritt: Konstruktion im Konzept prüfen, Code in Schritt 3.
Konzept 25, „PvP: Jobs“.

### PvP: Limit Breaks mit Schutz- oder Heilteil nur gegen Gegner · N

Southern Cross und Advent of Chocobastion gehen nur nach Gegnern, nie zur Rettung eines Mitglieds.
Ort: Limit-Break-Pfad in PvP.
Nächster Schritt: Konstruktion im Konzept prüfen, Code in Schritt 3.
Konzept 25, „PvP: Limit Break“.

### PvP: Bedingung von Sky High und Eventide zwischen Schaden und Schutz · N

Sky High und Eventide stehen unter einer Schadensart und unter Schutz; ob beide Bedingungen gelten oder eine vorgeht,
ist nicht festgelegt. Geht der Limit Break für Schaden, fehlt er als Schutz, wenn Guard fällig wird.
Ort: Limit-Break-Pfad in PvP.
Nächster Schritt: im Loop festlegen, welche Bedingung gilt; Code in Schritt 3.
Konzept 25, „PvP: Limit Break“.

### PvP: Trank, Heilung außerhalb des Kampfes und Wiedereinschalten nach dem Tod ohne belegten Grund · N

In PvP drückt RSR keinen Trank, sperrt Heilungen außerhalb des Kampfes nicht und schaltet sich nach der eigenen
Wiederbelebung nicht wieder ein; kein Konzept nennt den Grund. Ohne technischen Grund fehlt ein Trank, wo das Spiel ihn
zuließe, und Heilungen ohne Gefahr kosten MP und Abklingzeiten.
Ort: Arzneien, Sperre der Heilung außerhalb des Kampfes, Wiedereinschalten nach dem Tod.
Nächster Schritt: je Ausnahme den Grund an Spiel und Code belegen; ohne technischen Grund aufheben.
Konzept 25, „PvP: Einschränkungen“.

### PvP: Heilschwellen der PvP-Rotationen ungeprüft · N

`check_heal_threshold_forecast.py` nimmt die PvP-Rotationen aus. Liest eine ihrer Heilschwellen die aktuelle statt der
vorhergesagten Gesundheit, heilt RSR in PvP später als in PvE.
Ort: Heilschwellen in `<JOB>_Default.PVP.cs`, `check_heal_threshold_forecast.py`.
Nächster Schritt: in Schritt 3 die Schwellen am Code lesen; das Prüfskript auf die PvP-Rotationen ausdehnen.
Konzept 25, „PvP: Prüfmittel“.

### Konzept 25: Optionen und Falsifikation für eingreifende Regeln · N

Für die Grenze der Sprünge, die Zielregel unter Guard, die MP-Reserve von Recuperate, die Bedingung des Elixir und das
Abfangen fehlen Optionen mit Nullvariante und die Falsifikation, für die Bedingungen des Limit Breaks die
Falsifikation.
Im Kampf: Eine Regel, deren Alternativen nie gerechnet wurden, kann eine bessere übersehen, etwa eine Reserve, die zwei
Purify statt einem trägt.
Nächster Schritt: je Regel Optionen, SWOT im Kampf und die drei Hypothesen nachtragen.
Konzept 25, „PvP: Anforderungen und tragende Annahmen“.

### WrathCombo: PvP-Regeln je Job nicht abgeglichen · N

Konzept 25 führt WrathCombo als Quelle für PvP; ein Abgleich seiner PvP-Regeln mit den PvP-Rotationen je Job ist nicht
dokumentiert. Eine Regel, die dort ein Optimum trägt, fehlt RSR dann unbemerkt.
Ort: WrathCombo (Klon, PvP-Dateien je Job) gegen `<JOB>_Default.PVP.cs`.
Nächster Schritt: je Job abgleichen wie in Konzept 15 für PvE; Ergebnis in Konzept 25, „PvP: Quellen“.
Konzept 15, „Antwort“; Konzept 25, „PvP: Quellen“.

### Begegnungsspezifische Sonderfälle von Upstream ungeprüft · N, U

Die Sonderfälle für M10S, M11S, Orbonne, Lakshmi und Lich in `DataCenter` sind gelesen, nicht gegen ihre Kämpfe
geprüft (Konzept 19, Zeile „`DataCenter`, inhaltlich“). Nächster Schritt: je Sonderfall das BossMod-Modul und, wo
vorhanden, einen FFLogs-Report des Kampfes dagegenhalten; was nicht stimmt, als Defekt erfassen.

### A4a: die gelöschte Zeile je Datei gegen Bedingung 3 · N

Die Zerlegung von `GeneralGCD` in benannte Stufen löschte je Datei eine Zeile (BLU, PhantomDefault, PCT, SAM, SMN).
War sie eine Anweisung, wirken diese Rotationen anders als vor dem Umbau, obwohl das Konzept Verhaltensgleichheit sagt.
Ort: Commits 4889395f, 157a9ad3, e6428c19, e07ceb4b, 672e92ee. Nächster Schritt: in Schritt 3 die gelöschte Zeile je
Commit lesen und gegen die Abnahmebedingung 3 halten. Konzept 04, „A4a · Zweige oberster Ebene zu benannten Stufen“.

### Second Wind: Webe-Platz nur unter der Heilschwelle? · N

Belegt Second Wind der Fernkämpfer und Nahkämpfer einen Webe-Platz auch über der Heilschwelle, fehlt der Platz einer
Schadensfähigkeit, und Second Wind fehlt, wenn der Spieler danach Schaden nimmt. Ort: `HealSingleAbility` der Jobs
mit Second Wind. Nächster Schritt: Bedingung in Schritt 3 am Code. Konzept 04, „Prüfmittel und Prüfgrad“.

### Bewegungsaktionen in PvP nicht erhoben · N

Die Erhebung der Bewegungsaktionen gegen die Slots `MoveForwardAbility` und `MoveBackAbility` nennt nur PvE-Aktionen;
PvP hat eigene, etwa Epicycle des Astrologen. Ist eine nicht verdrahtet, bleibt der Spieler in PvP stehen, wo RSR ihn
bewegen soll. Nächster Schritt: alle PvP-Aktionen mit Ortsänderung aus den Blättern erheben, gegen den Code in
Schritt 3. Konzept 05, „Bewegungsfähigkeiten“.

### Occult Crescent: Aufnahme in die Flächenliste ungeprüft · N

Bis zum 17.10.2026 stand aus Occult Crescent kein Cast in der Flächenliste. Bleibt ein Raidwide dort ungelistet, öffnet
er keine Abwehr über die Liste, wird nicht gemessen und sperrt Limit Break und Kanal bei jedem Wirken.
Ort: Aufnahme in die Flächenliste, Gruppengröße.
Nächster Schritt: die vorhandenen Uploads aus Kreszentia auf die Zeile „party of …“ und auf Aufnahmen prüfen; fehlt ein
solcher Kampf darin, unter „Warten auf Daten“.
Konzept 13, „`Record enemy AoE actions` und die Gruppengröße gelten nur der Aufnahme in die Liste, nicht der Messung“.

## Technische Schuld

Ohne Wirkung im Kampf oder bewusst eingegangen; je Kosten und Auflösungsbedingung.

### Namensliste: Statusnamen ohne Prüfung gegen die deutschen Spielblätter · N
`check_action_names.py` kennt nur Aktionen, Gegenstände, Crucible-Gegenstände und Jobs; ein deutscher Statusname steht
nur im Konzept, mit Zeilen-Id oder ohne. *Kosten:* Ein selbst gebildeter Name bleibt unbemerkt und führt seine Suche
in die Irre: „Leben des Drachen“ stand für Drachengeist (Status 3177) in Konzept 03 und 18 (A1154). *Auflösung:* die
Art `status` gegen das Blatt `Status` mit Selbsttest, dann Drachengeist und Verhängnis eintragen. *Konzept:* CLAUDE.md,
„Namen“.

### Searing-Light-Abdeckungsmodell bildet die Phasenbuchung von Hand nach · R
*Kosten:* Ändert sich die Buchung in `UpdateSearingPhaseBook`, `AllSearingPhasesHeld` oder `BurstPhaseHeldByAnother`,
rechnet `searing_light_coverage.py` weiter die alte Regel, und Konzept 12 argumentiert mit ihren Zahlen. *Auflösung:*
jede solche Änderung trägt im selben Commit die Anpassung des Modus „plugin". *Konzept:* 12.

### `HasSurvivingShield` misst die kürzeste Schildrestzeit · N, R
Öffentlich, ohne Leser im Baum; der Tankbuster-Plan liest dieselbe Regel aus der Statusliste. Das Maximum tauschte den
Fehler in die gefährliche Richtung. *Auflösung:* eine Quelle für die Aufteilung des Schildwerts je Status. *Konzept:*
08, 09.

### Statuslisten ohne die Geschwister-Ids ihrer Wirkung · N, R
`scan14.py` erhebt die Klasse; offen u. a. `TankStanceStatus` und die Einzelprüfungen von Addle und Feint in
`GetCurrentMitigationPercent`. WrathCombo prüft dieselben Ids wie RSR. *Auflösung:* eine Quelle für die Id je Stufe.
*Konzept:* 03.

### Die Minderungsbilanz kennt zwei Schadensarten, die Datenquelle mehr · N, R
`GetCurrentMitigationPercent` rechnet „kein Cast", breath und sound als physisch; einziger Leser ist die Debug-Anzeige.
`IsPhysicalDamageIncoming` hat keinen Kampfleser. *Auflösung:* ein Verbraucher im Kampf; dann „unbekannt" eigens führen.
*Konzept:* 08.

### Die Aquapolis fehlt in der Zielpriorisierung der Schatzkarten-Dungeons · N, U
`IsInTheAquapolis` ohne Zweig in `TreasureDungeonPrio`. Außerhalb seines Profils. *Auflösung:* die Vorrang-Gegner aus
den Spieldaten des Gebiets. *Konzept:* 03, „Inhalt eines Gebiets".

### Doppelte Zustandswahl in den Zustandskommandos · N
`AdjustStateType` und die fünf `Cycle*`-Methoden lösen dieselbe Aufgabe; `DTRAllAuto` mit `ToggleAuto` kollabiert auf
zwei Zustände. *Auflösung:* erst mit Laufzeitbeobachtung des Zustandsautomaten; `DTRType` und `CycleType` sind
Ordinalvertrag. `AutodutyUpdateState` dupliziert `UpdateState` und löst sich mit. *Konzept:* 03.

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

### BurstWatch führt reine Hilfsaktionen des Jobs · N
„ready but unused over the fight" nennt „Analysieren" (Beastmaster, `Gauge`) mit „(not asked)": eine Aktion des Jobs
ohne Schaden, die keine Rotation fragt; die Ausnahmen gelten nur Aktionen aller Klassen, GCDs, Abwehr und Bewegung
(A855, A864). *Kosten:* eine Angabe ohne Wirkung im Kampf in jeder Zeile des Beastmasters. *Auflösung:* ein
Merkmal aus den Blättern, das Hilfsaktionen von Fähigkeiten mit Wirkung trennt, ohne echte Abklingzeiten wie Buffs
auszuschließen; im Aktionsblatt trennt kein Feld Gauge von Capture (A937). Die Vorhersage
`burstwatch-no-all-class-actions` (A1024) prüft nur Aktionen aller Klassen und lässt „Analysieren" deshalb aus.
*Konzept:* 03, „Bereit, aber nicht genutzt".

### Plugin-Identität ist die des Upstreams · N
`manifest.json` unverändert (`InternalName`, URLs). Ein eigener interner Name verlegt den Ordner mit Einstellungen und
gelernten Tabellen, ein eigener angezeigter Name nimmt BossModReborn die Verbindung (es erkennt RSR an „Rotation Solver
Reborn"); beides kostet im Spiel, solange nicht beide Installationen gebraucht werden (A533). *Auflösung:* wenn er beide
nebeneinander braucht: neuer interner Name mit Übernahme des Ordners, angezeigter Name bleibt. *Konzept:* 24.

### Level-Ketten: tote Zweige mit `||` und fremdem Gate ungeprüft · N
*Kosten:* Ein Zweig, der nie wahr werden kann, wirkt seine Aktion still nie, wie Impact beim Rotmagier; der Wächter A2′
erfasst nur dieselbe Aktion in einer Bedingung ohne `||`. *Auflösung:* ein Prüfmittel, das Bedingungen mit `||` und
Ketten mit fremdem Gate oder `Info.EnoughLevelAndQuest()` auf tote Zweige liest, mit Selbsttest. *Konzept:* 04, „A2′ ·
Wächter gegen widersprüchliche Level-Prädikate“.

### Tanks: Zeitregel der großen Minderungen mit 30 und 60 s ohne Herleitung · N

Ohne Vorhersage fällt Schutzwall 30 s nach der großen Minderung und die große 60 s nach Schutzwall; die Zahlen sind
feste Werte von Upstream ohne Herleitung. Das Modell zeigt keinen Unterschied der Reihenfolge im Kampf.
Ort: `StaggeredBigMitigation`.
Auflösung: Werte aus Wirkdauer und Abklingzeit ableiten oder als Ausnahme mit Loop und Beleg im Archiv führen
(`code.md`, „Keine festen Werte“).
Konzept 09, „Ohne Vorhersage: die Zeitregel“.

## Warten auf Daten oder Fremde

### PvP: Guard-Vorhersage an einer PvP-Partie prüfen · N

Ob die Vorhersage der Gesundheit Guard in PvP nicht später auslöst als die aktuelle Gesundheit, ist nicht gemessen;
löst sie später aus, kommt Guard gegen einen Einzelschlag zu spät.
Ort: Guard in `TryPvPEmergency`.
Auflösung: ein ACT-Mitschnitt einer PvP-Partie mit Guard; die Vorhersage steht im Konzept.
Konzept 25, „PvP: Anforderungen und tragende Annahmen“.

### Generator unter Visual Studio 2026: Build mit RoslynVersion 5.13 unbelegt · N

Ob sein Build in Visual Studio 2026 mit dem Compilerpaket den Generator lädt, ist nicht gemessen; lädt er ihn nicht,
baut RSR bei ihm nicht, und er spielt einen älteren Stand.
Ort: `Directory.Build.props` (`RoslynVersion`), `RotationSolver.csproj` (Compilerpaket).
Auflösung: ein Build bei ihm ohne CS9057 – etwa die Kopfzeile eines `DefenseTrace.log` mit einem Build-Commit ab
c17aa9fe4 –, oder ein Protokoll mit CS9057.
Konzept 24, „Ein Source Generator, der nicht läuft“.

### Crucible: kein im selben Laden gekauftes Stück verkauft – am nächsten Upload prüfen · N

Ob „Sell and buy“ ein im selben Laden gekauftes Stück nie wieder verkauft, prüft keine Vorhersage; die Zeilenform zeigt
es nicht. Trifft es nicht zu, zahlt er Marken für ein Stück und bekommt nur den Verkaufspreis zurück, mit zwei
Rückfragen mehr.
Ort: Verkaufswege des Ladens (Vorrat, Tausch, Verkauf für die Beute, letzter Laden).
Auflösung: die Spur des nächsten Uploads mit einem Laden; je „crucible shop: sold X“ kein „bought row“ desselben
Stücks im selben Laden davor.
Konzept 21, K8, „Nichts verkaufen, was eben gekauft wurde, und nichts ohne Ertrag“.

### Beschwörer: Miasma-Nova und Schmerzensflare am nächsten Mitschnitt · N

Ob das Ende des Wartens auf das Zwei-Minuten-Fenster seine Meldung behebt, der Beschwörer nutze Miasma-Nova und
Schmerzensflare nicht, ist ohne Mitschnitt unbelegt. Trifft es nicht zu, stehen die Leiste und Energieentzug weiter
still, und je Minute fehlen zwei Ausgaben.
Ort: Aetherflow-Ausgaben des Beschwörers.
Auflösung: der nächste Mitschnitt eines Beschwörers; zwischen zwei Energieentzug oder Energiesiphon liegen höchstens die
Abklingzeit und ein GCD, widerlegt, wenn ein Abstand weit darüber liegt, während die Leiste voll ist (A952).
Konzept 01, SMN, „Die Necrotize der ungeraden Minute warten auf das Zwei-Minuten-Fenster“.

### Flächengröße: Annahmen ohne Vorhersage · N

Zwei tragende Annahmen der Flächengröße haben keine Vorhersage: dass ein großer unterbrechbarer Cast nicht zuverlässig
unterbrochen wird, und dass die Treffer eines Rudels landen, bevor eine Heilung dazwischen landet. Stimmt die erste
nicht, geht je unterbrochenem großem Cast eine Minderung umsonst aus; stimmt die zweite nicht, mindert RSR vor einem
Rudel öfter als nötig.
Ort: Flächengröße, Weg für große unterbrechbare Casts und Serie.
Auflösung: je Annahme eine Vorhersage in `predictions/` (Schritt 3), ausgewertet am nächsten ACT-Mitschnitt mit großen
unterbrechbaren Casts und Rudeln.
Konzept 13, „Anforderungen und tragende Annahmen“.

### Rückstoßschutz in Windurst: Weg unbelegt · N

Am 10. oder 11.11.2026 ging in Windurst Surecast auf einen Rückstoß ohne gelisteten Zauber; ob die Winde oder BossMods
Zeitleiste ihn auslösten, sagt kein Protokoll. Löst ein Weg Rückstoßschutz aus, der ihn nicht erreicht, fehlt die
Abklingzeit beim nächsten Rückstoß, der ihn trifft.
Ort: Rückstoßerkennung.
Auflösung: die Messzeile des Rückstoßwegs in `DefenseTrace.log` am nächsten Upload aus Windurst.
Konzept 13, „Ein gelisteter Rückstoß zählt nur, wenn er den Spieler erreicht“.

### Blickwache: Annahmen T3, T5, T8 ohne Vorhersage · N

Drei tragende Annahmen der Blickwache haben keine Vorhersage: der Aktionskegel von 45° und von 75° beim Zauber (T3),
dass jede ausgeführte Aktion durch `UseActionLocation` läuft (T5), und dass das Auge eines Markers der Wirkende ist,
dessen Wirken mit dem Marker endet (T8). Stimmt eine nicht, dreht RSR in einen Blick oder vom echten Auge weg, bis der
Rückfall nach einem Treffer greift.
Ort: Blickwache.
Auflösung: je Annahme eine Vorhersage in `predictions/` (Schritt 3); T8 entscheidet erst ein Upload aus Windurst
(Shinryu, Hollow King).
Konzept 03, „Anforderungen und tragende Annahmen (Blickwache)“.

### Blickwache: Abstand aus Bewegung und Rückdrehung ohne Beobachtung · N

Zwei Mechaniken der Blickwache greifen nur in Bewegung oder neben einem zweiten Werkzeug, das dreht: der Zuschlag auf
jeden gesperrten Bogen aus der Bewegung von Spieler und Auge, und die Sperre nach einer zurückgenommenen Drehung. Ihr
Preis ist Sperre in genau diesen Lagen; ob sie im Spiel je greifen, ist unbelegt.
Ort: Blickwache, gesperrte Bögen und „gaze: turn undone …“.
Auflösung: Zeigt ein Upload mit Blicken weder eine Zeile „gaze: turn undone …“ noch einen Treffer in Bewegung, wird ihr
Rückbau mit Bilanz geprüft.
Konzept 03, „Anforderungen und tragende Annahmen (Blickwache)“.

### Radiant Aegis bei Tankbustern auf den Tank: Quelle der Abwehr · N

Radiant Aegis fiel bei Tankbustern auf den Tank, auch weit weg (seine Meldung, 28. und 29.09.2026); welche Quelle die
Abwehr öffnete – Form, Marker oder eine BossModReborn-Vorhersage –, ist offen. Im Kampf fehlt die Ladung dann beim
nächsten Raidwide. Ort: Abwehrpfade im Dispatch; `AreaHitReachesPlayer`, `SingleHitReachesPlayer`. Auflösung: seine
`DefenseTrace.log` seit dem 30.09.2026 und jede neue auf Radiant Aegis bei einem Tankbuster auf einen anderen
durchsehen; die Quellenzeile nennt den Pfad. Danach entfallen die Zeilen zur Quelle der Einzelabwehr. Konzept 13,
„Anlass, seine Beobachtung zu Radiant Aegis“.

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

### Status mit `LockActions`: Träger von Fey Union, Aktionen unter Unlimited, Earthen Accord, Resonant · N

Trüge der Gelehrte Fey Union (1222) selbst, stünde RSR, solange die Verbindung läuft, und der Heiler heilte nicht; unter
Unlimited, Earthen Accord und Resonant ist unbelegt, ob das Spiel Aktionen annimmt, die RSR dann zurückhält. Auflösung:
ein Mitschnitt mit Aetherpact (Zeile 26, Status 1222 und sein Ziel) und mit einem der drei Status. Konzept 03, „Status,
die die eigenen Aktionen sperren“.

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

- **Beastmaster: nach dem Fall des Begleiters kein Horn mehr** (A973, A975). *Im Kampf:* Am 21.11.2026 auf Brett 3 kam
  nach dem Fall des Geists zweimal kein Begleiter mehr (18 und 19 s bis zu seinem Tod), obwohl zwei Hörner bereit waren
  und er stillstand; kein Ruf begann zu wirken. Die Ursache zeigt die Spur nicht. *Gebaut (A975):* die Zeile „horn
  relief: … | a horn ready …, chosen …, of that with the gate closed …; calls begun …“ für jede Strecke ohne Begleiter
  über einen GCD, auch ohne Ankunft. *Auflösung:* sein nächster Lauf mit einer solchen Strecke: „chosen 0 s“ – die Wahl
  lehnt ab (Gründe in „ready but unused“); gewählt, Tor zu – das Drücken wartet; gewählt, Tor offen, kein Ruf – Spiel oder
  Server („the server rejected …“); dann Loop an der Stelle. *Konzept:* 01, B6 „Wo der Ruf ausbleibt“ und W1.

- **Beastmaster: Brettregeln, die noch kein Lauf brauchte** (Crucible-Strategien K1 bis K14,
  zuletzt A643, A644). Brett 2 lief am 08.11.2026 (A683): Die Tablitauren fielen gemeinsam, die Aetheric Charges zählten
  nach ihrer gemessenen Gefahr. Brett 3 lief am 21., 22. und 23.11.2026 (A973), ohne eine der Regeln unten zu
  brauchen; auf Brett 2 fielen die Taurus-Ebenbilder am 21.11. gemeinsam („kill rule … held/released“). Gebaut, aber an keinem seiner Läufe gesehen, sind diese Regeln (Quellen: Blätter,
  BossMod-Module, Daedalus' Feldnotizen, GluttonyCombos Aufzeichnungen):
  - Tötungsregeln für Lamien, Morpho und Abaddon, Myconid in der Pfütze und die Sanduhr des Todes beim
    Königs-Ahriman-Ebenbild (A675);
  - der Gegenangriff nach Angriffsart;
  - die Eier des Zu.

  Auflösung: `DefenseTrace.log` und ACT-Mitschnitt seines ersten Laufs auf einem dieser Bretter, mit den Zeilen
  „kill rule: … held/released" (auch „a break now could fire Death", „roulette needle"), „left alone", „crucible route"
  und den Toden; dann je Abweichung Loop. Dazu der Vergleich mit LazyCrucibles Gewicht nach Hornbedarf für Futter und
  Rast (A679). Konzept 21 („Crucible of the Unbroken: Bretter, Kämpfe, Strategien", K3, K12).

- **Teraflare bricht auf Shinryu Unreal ab: welcher Abbrecher** (seine Meldung, 06.11.2026; A629). Im Kampf: In der
  letzten Phase startet sein LB3 und bricht wieder ab, mehrfach. RSR reicht Limit Breaks unverändert ans Spiel und
  schreibt jeden eigenen Abbruch mit Grund. Offen ist, ob BossMods KI ausweicht (Spielraum kürzer als die Restwirkzeit von
  4,5 s) oder BossMod abbricht. Auflösung: `DefenseTrace.log` und Dalamud-Log eines solchen Versuchs („cast cancelled by
  RSR" gegen „[AI] Movement will interrupt cast" oder „[CancelCast]"); liegt es an BossMod, Meldung dort. Konzept 03,
  „Limit Break allein", Absatz „Von Hand gedrückt".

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
