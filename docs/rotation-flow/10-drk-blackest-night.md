# 10 · The Blackest Night beim Dunkelritter

**Leitfrage:** Wann ist die Barriere des Dunkelritters das richtige Mittel, und was darf ihr nicht dazwischenkommen?



## Vorgabe des Auftraggebers

**Steht The Blackest Night, wird keine Schadensminderung gewirkt — beim Dunkelritter weder Reflexion
(Reprisal) noch Abtausch (Arm's Length), beim Weißmagier keine Betäubung durch Sanctus. Das gilt
ausschließlich für Gruppenpulls, Wall-to-Wall; in Bosskämpfen gilt die Aussage nicht.**

Der Grund liegt im Spielgeschehen und nicht in der Symmetrie der Regeln: Die Barriere zahlt ihre 3000 MP
nur als Dark Arts zurück, wenn sie **vollständig** aufgezehrt wird, und aufgezehrt wird sie allein
vom eingehenden Schaden. Jede Minderung, die währenddessen läuft, drosselt genau den Strom, der die
Barriere brechen soll — Reflexion nimmt 10 % von jedem Gegner, Abtausch verlängert bei jedem physischen
Angreifer den Abstand zwischen zwei Angriffen um 20 % für 15 Sekunden (es bleiben 83 % seiner Angriffe), eine
Betäubung hält den Strom ganz an. Im Bosskampf ist das
umgekehrt: Dort kommt der Schaden als angesagter Einzeltreffer, der die Barriere meist bricht (gemessen in Dungeons und
Prüfungen: drei von sechs Tankbustern, „Sachstand“; Savage nicht gemessen), und
die Minderung wäre echter Schutz, den aufzugeben nichts einbringt.

Seine Klarstellung dazu (10.09.2026, A47): Beim Tankbuster ist alles richtig – die Barriere soll kommen, und das
Stapeln mit anderen Verteidigungen ist korrekt. Im Wall-to-Wall interferiert sie mit anderen Verteidigungen; sie soll
dort allein stehen und erst ab mehr als drei Gegnern kommen.

**Die Sperre setzt unter der Barriere die Rangregel „Heilung vor Minderung“ durch** (seine Vorgabe für alle Jobs,
Konzept 08, „Fünf Vorgaben des Auftraggebers ordnen alles Weitere“, Vorgabe 2). Der Träger soll den Strom
**abbekommen**, damit der Schild aufgezehrt wird, und ihn **überleben**; beides zugleich geht allein über die Heilung,
weil jede Minderung genau den Strom wegnimmt, der den Schild brechen soll. Außerhalb der Barriere wartet im Pull jede
seiner Minderungen, bis der Verlauf nach aller Heilung sie braucht (Konzept 09, „Die Abwehr im Pull“).

**Heilung ist davon ausdrücklich nicht betroffen.** Eine Barriere absorbiert Schaden, bevor er die HP erreicht; weder
ein HoT noch eine direkte Heilung steht dem Aufzehren im Weg, und ein Träger, der vorher stirbt, bekommt gar kein Dark
Arts. Das ist ein Schluss aus dem Wirktext, nicht wörtlich belegt; Herleitung und Beleglage stehen in Konzept 09,
„Klasse A+ — The Blackest Night: eine Frage der Werkzeugwahl, nicht der Rückhaltung“.

**Umfang der Sperre.** „Keine Schadensminderung“ meint jede eigene Minderung, die den Strom auf den Träger drosselt und
nicht dem Überleben dient; Reflexion und Abtausch sind seine Beispiele. Träger ist jedes Gruppenmitglied mit der
Barriere, gleich von welchem Dunkelritter: Der Party-Zweig legt sie auch auf ein anderes Mitglied, und die Barriere
eines zweiten Dunkelritters bringt Dark Arts ebenso nur bei vollständigem Verbrauch. Welche Minderung die Sperre hält,
entscheidet, wessen Strom sie drosselt. Reflexion schwächt die Gegner um den Dunkelritter, gleich wen sie schlagen, und
Dark Missionary schützt die ganze Gruppe: Beide fallen nicht, solange die Barriere im Gruppenpull auf irgendeinem
Mitglied steht und nicht innerhalb eines GCD endet. Abtausch für seinen Slow, Oblation auf sich und Dark Mind drosseln
nur den Strom auf den Dunkelritter selbst: Sie fallen nur dann nicht, wenn er selbst die Barriere trägt. Trägt sie ein
anderes Mitglied, ändern sie an dessen Strom nichts; eine Sperre hielte sie dort ohne Gewinn zurück, und sein eigenes
Rudel schlüge bis zu 7 s ungebremst. Aus demselben Grund zählt ein anderer Träger auch für Reflexion und Dark Missionary
nur, wenn sein Strom aus dem Rudel um den Dunkelritter kommt: Mindestens `BlackestNightMinHostiles` Gegner in dessen
Reichweite zielen auf ihn. Liegt die Barriere auf einem Schadensausteiler, den keiner schlägt, oder auf einem Tank mit
eigenem Rudel weiter weg, hält sie nichts zurück. Dasselbe Maß gilt für ihn selbst: Hält der zweite Tank das Rudel, sperrt
seine eigene Barriere nichts. Die gesperrten Minderungen kommen nach dem Bruch oder Ablauf, höchstens 7 s später;
endet die Barriere innerhalb eines GCD, gibt die Sperre sie schon vorher frei, weil sie am Ausgang nichts mehr ändern.
Wie jede strategische Rückhaltung weicht die Sperre bei Gefahr (Konzept 08, „Die Stufen“, Schranke): für eine Minderung
der Gruppe oder der Gegner, sobald ein Mitglied in Gefährdungsklasse 1 steht oder ein angekündigter Flächentreffer eines
dorthin brächte; für eine Minderung, die nur den Dunkelritter schützt, sobald er selbst oder ein Tank darin steht. Die
Gefährdungsklasse rechnet Schilde mit. Unter der Barriere allein gelesen, meldete sie einen Träger mit 5 % Gesundheit als
sicher, und nach dem Bruch stünde er ohne jede Minderung da. Deshalb endet die Sperre auch, sobald die Gesundheit des
Trägers ohne Schilde an der Linie dieser Klasse liegt (`HealthForDyingTanks`, ab Werk 15 %). Die
große Minderung (Shadowed Vigil, Shadow Wall) und Schutzwall folgen der Regel des Überlebens: Sie fallen, wenn seine
Gesundheit beim gemessenen Verlauf sonst unter ihre Schwelle fiele (Konzept 09, „Die Abwehr im Pull“) – Überleben geht
vor Dark Arts. Diese Regel steckt in „Hold mitigation in a pull until your health needs it". Ist die Option aus, fragt
niemand den Verlauf, und dann gilt für sie die Sperre wie für die schwachen: Sie fallen nach der Barriere, höchstens 7 s später. Living Dead mindert nichts und ist nicht betroffen.

**Drei Lagen ohne Sperre.** *Ein Boss kämpft mit:* Ein Boss mit drei Begleitern erreicht die Gegnerzahl, ist aber ein
Bosskampf, und dort gilt die Vorgabe nicht. Mit der Sperre fehlten Reflexion und Dark Missionary bis zu 7 s, auch vor einem
Raidwide, der niemanden in Gefährdungsklasse 1 brächte. Boss ist, wer im Spielblatt den Bossrang trägt (`IsBossFromIcon`);
nach geschätzter Restlebenszeit gälte auch ein zäher Rudelgegner als Boss, und die Sperre fiele im Pull aus. Der Weißmagier
liest dasselbe Zeichen: Mit einem Boss im Kampf hält er Sanctus nicht für die Barriere zurück. *Ein Tankbuster zielt auf
ihn:* Auch im Rudel gilt dann seine Klarstellung zum Tankbuster, das Stapeln ist richtig (`TankbusterOnMe`). *Kein Heiler
lebt:* Die Sperre setzt voraus, dass die Heilung den Strom trägt. Ohne Heiler trägt ihn niemand, und jede Minderung
verlängert das Leben.

Gebaut ist die Sperre in `DRK_Reborn.HoldMitigationForBarrier()`: für Reflexion in Flächen- und Einzelabwehr und für
Dark Missionary bei einer Barriere auf jedem Mitglied, das dieses Rudel schlägt, für Abtausch auf dem Pull, Oblation auf sich (Flächen- und
Einzelabwehr) und Dark Mind nur bei einer Barriere auf dem Dunkelritter. Reflexion in der Einzelabwehr weicht wie die
eigenen Minderungen, weil dieser Pfad ihn selbst verteidigt. Auf der Heilerseite hält
`WHM_Reborn.ShouldHoldHolyForBarrier()` die Betäubung, Option `HoldHolyForBlackestNight`, **voreingestellt an**.

**Die Stufen „alle“ und „Rolle“ bleiben leer (A1430).** Für die Minderungen anderer Jobs auf dem Träger gibt es unter RSR keinen Fall, den eine
Sperre hielte: Heiler und Damage Dealer öffnen ihre Einzelabwehr für einen Tank nur auf einen Tankbuster, und dort gilt
die Sperre nicht (V3); auf das Rudel nur, wenn er angegriffen in der kritischen Klasse steht und keine Heilung ihn erreicht
(`TankbusterHelp.OnlyProtectionHelpsSomeone`, A1641), und dort wiche auch die Sperre; ein Raidwide trifft die ganze Gruppe; was zugleich heilt (Taurochole, Kerachole im Heilpfad), ist Heilung; ein zweiter
Tank mindert im Pull seinen eigenen Strom. Gemessen (27 Mitschnitte, 80 Barrieren auf dem Dunkelritter selbst bei mindestens vier Angreifern):
Eine fremde Schadensminderung begann unter der Barriere siebenmal, auf sechs Barrieren, und alle sechs liefen aus. Am Ende standen noch
Schilde von mindestens 6 % der Maximalgesundheit; ein zehn oder 15 % stärkerer Strom hätte höchstens 4 Punkte mehr aufgezehrt.

Den Gruppenpull erkennt jede Seite an der Gegnerzahl ihrer eigenen Regel, statt an einer zweiten Zahl daneben: der
Dunkelritter an `BlackestNightMinHostiles` (ab Werk 4) Gegnern in seiner Reichweite, der Weißmagier an der Gegnerzahl
seiner Sanctus-Regeln (Konzept 08, „Die Aussetzregeln des Sanctus (Weißmagier)“). Unberührt von der Sperre bleibt Abtausch gegen Rückstoß: Von einer Plattform
geworfen zu werden ist keine Schadensfrage. Abtausch für seinen Slow folgt der Regel aller Tanks (Konzept 02,
„Tanks (PLD · WAR · DRK · GNB)“, „Identisch in allen vier“, Punkt 6): Er unterbleibt, solange BossModReborn einen
Rückstoß ankündigt, den er abfangen soll; beim Dunkelritter ist der Pull dieser Regel seine Barrierenzahl
`BlackestNightMinHostiles`.

## Anforderungen und tragende Annahmen

Jede Regel dieses Konzepts, die ins Spielgeschehen eingreift, mit ihrer Herkunft, dem prüfbaren Kriterium, dem Ort im
Konzept, dem Beleg und dem Weg, auf dem eine Sitzung sie bestätigt oder widerlegt. Die Spurzeilen stehen in
`DefenseTrace.log`.

| # | Vorgabe | prüfbares Kriterium | Ort | Beleg | Messweg |
|---|---|---|---|---|---|
| V1 | Steht die Barriere im Gruppenpull, keine Schadensminderung (seine Vorgabe) | solange The Blackest Night im Gruppenpull auf einem Mitglied steht, das dieses Rudel schlägt, ein Heiler lebt, kein Boss mitkämpft und kein Tankbuster auf ihn zielt, fällt Reflexion nicht, Dark Missionary ebenso nicht; solange sie auf dem Dunkelritter selbst steht, fallen auch Abtausch für seinen Slow, Oblation auf sich und Dark Mind nicht; große Minderung und Schutzwall nach der Regel des Überlebens, ohne deren Option wie die übrigen; die Schranke bei Gefährdungsklasse 1 und eine Gesundheit ohne Schilde an deren Linie heben die Sperre auf | „Umfang der Sperre“ | Wirktext 7393: Dark Arts nur bei vollständigem Verbrauch | „broke (Dark Arts)“ gegen ausgelaufene Barrieren, je Zeile mit Strom und Gegnerzahl |
| V2 | Im Wall-to-Wall allein und erst ab mehr als drei Gegnern (seine Klarstellung, 10.09.2026) | der Pull-Zweig verlangt `BlackestNightMinHostiles` (ab Werk 4) Gegner und keine eigene Minderung, die läuft (eine schwache hält sie bei Gefahr nicht auf); die Barriere geht vor den schwachen Minderungen, und unter ihr kommt keine dazu | „Die Bedingungen des Pull-Zweigs“ | A47 | Gegnerzahl in der Zeile je Barriere |
| V3 | Beim Tankbuster ist alles richtig (dieselbe Klarstellung) | beim Tankbuster gilt keine Bedingung des Pull-Zweigs; einen gemessenen entscheidet der Plan des geringsten Mittels, und neben ihm geht die Barriere, sobald derselbe Tankbuster sie in diesem Kampf jedes Mal gebrochen hätte, kein anderes Mitglied sie gegen einen Tankbuster bekäme und keine zwei Tankbuster dieses Kampfs dichter lagen als ihre Abklingzeit | „Sachstand“ | Konzept 09, „Gemessener Tankbuster: das geringste Mittel“ | Plan-Zeilen nach Konzept 09, „Gemessener Tankbuster: das geringste Mittel“ |
| V4 | Beim Weißmagier keine Betäubung durch Sanctus, solange die Barriere steht (seine Vorgabe) | Sanctus wartet, solange ein Tank im Gruppenpull The Blackest Night trägt, die Barriere die Landung der Betäubung überdauert und ein Gegner im Wirkbereich noch einmal betäubt werden kann; fällt ein Mitglied, bevor eine Heilung ankommt, geht Sanctus | „Die Gegenrichtung: der Weißmagier hält Sanctus zurück“ | Wirktexte 139 und 25860; unter der vollen Betäubung brachen 3 von 9 Barrieren | Spurzeile des Weißmagiers, Zeile je Barriere |
| V5 | Heilung vor Minderung (seine Vorgabe für alle Jobs, Konzept 08, „Antwort“) | unter der Barriere fällt keine Minderung, die den Strom drosselt; die Heilung bleibt frei | „Vorgabe des Auftraggebers“ | Wirktext 7393 | keiner |
| V6 | Ein Einstellungstext bindet (A157) | der Party-Zweig greift nur mit `BlackLantern` | „Warum Party-Zweig und Selbstschutz eigene Bedingungen brauchen“ | Optionstext | keiner |
| V7 | Sicherheit vor Schaden, gewichtet mit der Wahrscheinlichkeit (Spielweise) | ein Mitglied unter Temporärer Unverwundbarkeit zählt im Party-Zweig wie jedes andere | „Der Party-Zweig und der Wiederbelebte“ | Mitschnitt vom 09.12.2026: 49 Fenster, Median 21 % | ACT, Zeile 26 (Vorhersage dort) |
| V8 | Der im Kampf sinnvollere Wert als Voreinstellung (seine Regel, 29.09.2026) | `BlackestNightUsage` ab Werk `TankbusterHeavyPullOrLowHealth`; `HoldHolyForBlackestNight` ab Werk an | „Sachstand“; „Die Gegenrichtung: der Weißmagier hält Sanctus zurück“ | 80 Barrieren im Pull („Wer in den nächsten sieben Sekunden noch zuschlägt“): gebrochen 38 von 67 nach der Messung über sieben Sekunden, 35 von 51 nach der geltenden | Zeilen je Barriere |

**Tragende Annahmen.** Jede trägt eine Regel; was geschieht, wenn sie nicht stimmt, und welcher Lauf es zeigt:
- *Der Strom der letzten zwei GCDs hält an, solange die Angreifer leben* (V2, letzte Bedingung). Ob der Strom die Verbrauchsrate erreicht, misst die
  Regel selbst, statt es an der Gegnerzahl anzunehmen; ob die Barriere dann brach, schreibt `DefenseTrace.log` je
  Barriere. Am Ende eines Pulls sterben die Gegner innerhalb der Wirkdauer; das rechnet die Regel ein („Wer in den nächsten
  sieben Sekunden noch zuschlägt“). Nach dem Ende einer
  Betäubung oder großen Minderung enthält die Messung gedrosselte Sekunden und liegt zu tief: Die Barriere kommt bis zu
  zwei GCDs später. Eine Betäubung, die erst unter der Barriere beginnt, sieht die Messung nicht; was sie kostet, steht unter
  „Die Gegenrichtung: der Weißmagier hält Sanctus zurück“. Lauf: der Anteil „broke (Dark Arts)" gegen
  ausgelaufene Barrieren, mit Strom und Gegnerzahl je Zeile.
- *Vier Gegner erreichen die Verbrauchsrate* (V2). Stimmt sie nicht, wartet die Barriere auf die Messung, die den Fall
  abfängt; nur mit „In a pull, use The Blackest Night only once the damage you take would break it" aus fällt sie dann
  ohne Bruch.
- *Heilung berührt den Auslöser nicht* (V5): Schluss aus dem Wirktext. Stimmt sie nicht, kostete Heilung unter der
  Barriere Dark Arts; die Sperre änderte das nicht, sie betrifft nur Minderung.
- *Ein Heilerschild wird nach der Barriere aufgezehrt* (Gemeinschaftsquelle, im Mitschnitt bestätigt: Stand ein Schild daneben, fiel die Summe
  der Schilde beim Ablauf der Barriere genau um 25 % abzüglich dessen, was bis dahin absorbiert war).
- *Ein Tankbuster bricht die Barriere* (V3): für Raids und Prüfungen hoher Stufe nach The Balance „almost impossible“
  nicht zu brechen, für jeden gemessenen nach der Tankbuster-Tabelle; für einen ungemessenen in anderem Inhalt eine
  Annahme. Stimmt sie nicht, kostet die Barriere 3000 MP ohne Dark Arts und schützt trotzdem.

**Falsifikation je Regelgruppe.** Je drei Hypothesen: *Kein Defekt* (ohne die Regel ginge nichts schief), *Option
falsch* (eine andere wäre besser), *ausgeliefert, und nichts ändert sich – warum?* Dazu die Nullvariante.
- *Sperre unter der Barriere (V1, V5).* Kein Defekt: widerlegt – ohne sie fällt Reflexion oder Abtausch unter der
  Barriere, der nötige Strom steigt um ein Neuntel oder ein Fünftel, und sie läuft eher aus. Option falsch: Minderung
  zuerst wäre sicherer – die Regel des Überlebens und die Schranke bei Gefährdungsklasse 1 nehmen diese Lagen aus, ein fehlender Heiler ebenso; der
  Preis ist Reflexion bis zu 7 s später. Nichts ändert sich: unter `BlackestNightMinHostiles` Gegnern und im Bosskampf. Nullvariante: Reflexion
  und Abtausch fallen unter der Barriere wie sonst.
- *Pull-Zweig (V2).* Kein Defekt: widerlegt – ohne die Bedingungen fällt die Barriere bei jedem Öffnen der Einzelabwehr,
  auch bei zwei Gegnern, die 3,6 % je Sekunde nur mit je 1,8 % erreichen. Option falsch: Die Messung lässt die Barriere
  am Pullbeginn warten, bis das Rudel 18 % genommen hat („Der Ablauf eines Pulls“); der Notfall unter der Gesundheitsschwelle wartet auf nichts. Nichts ändert sich: In Pulls,
  die kürzer sind als Verlangsamung und Betäubungskette („Der Ablauf eines Pulls“, rund 30 bis 40 s mit Weißmagier und
  Abtausch), kommt die Barriere über diesen Zweig nicht. Nullvariante: `WheneverDefensesOpen`, wählbar.
- *Gegenrichtung (V4).* Kein Defekt: widerlegt für die volle Betäubung – unter ihr brachen 3 von 9 Barrieren –, nicht für die kurzen Folgebetäubungen, unter denen 11
  von 14 brachen („Die Gegenrichtung: der Weißmagier hält Sanctus zurück“). Option falsch: Sanctus ist sein einziger Flächenzauber ohne Vorbedingung; der Preis ist
  Einzelzielschaden für höchstens die 7 s der Barriere, begrenzt durch die zwei Grenzen der Regel. Nichts ändert sich:
  ohne Weißmagier unter RSR, und wenn die Betäubungskette des Rudels schon aufgebraucht ist. Nullvariante:
  `HoldHolyForBlackestNight` aus.
- *Party-Zweig und Wiederbelebter (V6, V7):* „Der Party-Zweig und der Wiederbelebte“, Falsifikation dort.

## Sachstand

The Blackest Night ist keine Verteidigung wie die anderen: Sie kostet 3000 MP und zahlt sie nur
zurück, wenn ihre Barriere **vollständig** aufgezehrt wird. Deshalb trägt sie in `DRK_Reborn.cs` eigene
Bedingungen statt eines Platzes in der Prioritätsliste wie Rampart oder Reprisal:

1. **Der Party-Zweig fragt seine Option ab.** `BlackLantern` steuert, ob die Fähigkeit auf das
   Party-Mitglied mit den niedrigsten HP geht (A44 bis A50).
2. **Der Selbstschutz-Zweig hat eine Zeitpunktwahl** (`BlackestNightUsage`) mit drei Stufen. Voreinstellung ist die
   bedingte Stufe mit Notfall, `TankbusterHeavyPullOrLowHealth` (seine Regel für Voreinstellungen, 29.09.2026: der im
   Kampf sinnvollere Wert): Sie behält die 3000 MP für Treffer, die die Barriere füllen, und der Notfall unter der
   Gesundheitsschwelle bleibt.
3. **Zwei Prüfgrößen liegen zentral** in `CustomRotation_OtherInfo`: `TankbusterOnMe` und
   `HasMajorMitigation`; `SurveyStuns` hat eine Überladung mit der Trefferzahl.
4. **Die Gegenrichtung steht beim Weißmagier** (`WHM_Reborn.ShouldHoldHolyForBarrier()`, Option
   `HoldHolyForBlackestNight`): Sanctus wartet, solange ein Tank die Barriere trägt. Ohne diese
   Seite behandelt die Betäubungsbedingung nur den Fall, dass der Heiler zuerst da war.

**Ihre Größe ist zugleich der Maßstab für andere Regeln.** Ihre 25 % der Maximalgesundheit
(„absorbs damage totaling 25 % of target's maximum HP", `ActionId.resx`, Aktion 7393) sind die Obergrenze der
Flächenbewertung: Ein Treffer ab diesem Anteil gilt als groß, unabhängig vom Zustand der Gruppe (Konzept 13,
„Der Maßstab: der gemessene Anteil, mit belegter Obergrenze“, dort mit dem Vergleich der übrigen Schilde). Und sie sind
der erste belegte Eintrag für die Wahl des Mittels nach Treffergröße (Konzept 08,
„Die Antwort auf einen eingehenden Treffer“): Eine Barriere dieser Größe ist die passende Antwort auf einen Treffer
dieser Größe, nicht auf jeden.

| Stufe | Bedingung |
|---|---|
| `WheneverDefensesOpen` | keine zusätzliche Bedingung — die Barriere fällt, sobald der Pfad sie erreicht |
| `TankbusterOrHeavyPull` | `TankbusterOnMe` **oder** der gestaffelte Pull |
| `TankbusterHeavyPullOrLowHealth` (Voreinstellung) | wie `TankbusterOrHeavyPull`, **oder** Gesundheit ≤ `BlackestNightHealthRatio` (ab Werk 60 %; eine Zahl ohne Herleitung aus dem Spiel, als begründete Ausnahme der Prüfung fester Werte geführt, A340) |

*Im Fenster* steht die Gesundheitsschwelle unter der Wahl der Stufe und nur bei der letzten, weil keine andere sie liest. Die Gegnerzahl steht
immer da: Sie öffnet auch Abtausch (Arm's Length) für seinen Slow (`ShouldUseArmsLengthOnPull`) und lässt die übrige Minderung warten, solange eine
Barriere noch zu brechen ist (`BarrierWaitsToBeSpent`), bei jeder Stufe; ihr Text nennt beides.

Der **gestaffelte Pull** verlangt fünf Dinge gleichzeitig:

| Bedingung | Grund |
|---|---|
| `NumberOfHostilesInRange >= BlackestNightMinHostiles` (ab Werk 4: seine Vorgabe „erst ab mehr als drei Gegnern“) | erst ab genug Gegnern kann der Schadensstrom die Verbrauchsrate erreichen |
| `!HasMajorMitigation`, dazu keine eigene schwache Minderung, solange niemand in Gefahr ist und ein Heiler lebt (`WaitsForOwnMitigation`) | die Barriere steht allein (seine Vorgabe); eine große Minderung hebt den nötigen Strom um ein Viertel bis zwei Drittel, eine schwache um ein Neuntel |
| `!GroupStunRunning()` | eine Gruppenbetäubung hält den Strom ganz an |
| `!PackSlowed()` | eine verlangsamte Gruppe verdünnt ihn für die Dauer des Debuffs auf 83 % |
| der Schaden der letzten zwei GCDs, auf die 7 s der Barriere hochgerechnet und je Angreifer nur für die Zeit, die er noch lebt, erreicht 25 % der Maximalgesundheit (`StreamWouldBreakBarrier`, A340, A1430) | gemessen, was die Barriere hätte aufzehren müssen; Option „In a pull, use The Blackest Night only once the damage you take would break it", ab Werk an |

**Die letzte Bedingung misst, was die Gegnerzahl nur annimmt** (A340). Ob vier Gegner 25 % in 7 s erreichen, hängt an
ihrer Stärke, an Stufe und Synchronisation; niemand prüfte es. Gelesen wird die Schadensaufzeichnung des Effekt-Handlers
(`DataCenter.StreamAhead`): der Anteil der Maximalgesundheit, den jeder Gegner in den letzten zwei GCDs nahm, nach der Minderung, die stand, samt dem, was eine andere
Barriere davon schluckte (Konzept 13, „Der geschluckte Teil eines Treffers“) – genau das, was die Barriere getroffen
hätte. Anteil und Wirkdauer der Barriere kommen aus dem Wirktext. Der Preis: Am Pullbeginn wartet die Barriere, bis der
gemessene Strom reicht; fiel Abtausch für seinen Slow, wartet sie bis zum Ende der Verlangsamung („Der Ablauf eines
Pulls“). Der
Notfall bei niedriger Gesundheit wartet auf nichts. Die Messung liest die Vergangenheit und schließt auf die nächsten 7 s;
das ist eine tragende Annahme, keine Garantie („Anforderungen und tragende Annahmen“). `DefenseTrace.log` schreibt je
eigener Barriere, ob sie brach („broke (Dark Arts)") oder auslief, mit dem Strom davor und der Gegnerzahl.

**Wer in den nächsten sieben Sekunden noch zuschlägt (A1430).** Der Schaden der vergangenen sieben Sekunden allein trennt kaum: Von 67 Barrieren mit
mindestens 25 % davor brachen 38. Der Grund steht in den Angreifern. Schlugen in der Wirkdauer mindestens zwei weniger zu als davor, brachen 4 von 22,
sonst 41 von 58: Das Rudel starb unter der Barriere weg. Deshalb rechnet die Regel nach vorn. Je Angreifer zählt sein Schaden der letzten zwei GCDs als Rate und
diese Rate für die Zeit, die er nach seiner Restlebenszeit noch zuschlägt, höchstens die Wirkdauer. Ein toter zählt nicht, einer ohne Schätzung voll. Zwei GCDs,
weil darin jeder Angreifer mindestens einmal zugeschlagen hat; ein längeres Fenster zählt Schläge von Gegnern mit, die schon tot sind.

| Regel | gebrochen | ausgelaufen | richtig vorhergesagt |
|---|---|---|---|
| Schaden der letzten 7 s (Nullvariante) | 38 von 45 | 29 von 35 | 55 % |
| dieselbe mit Schwelle 35 % | 21 | 15 | 51 % |
| letzte 5 s ohne Restlebenszeit | 36 | 25 | 58 % |
| letzte 7 s mit Restlebenszeit | 33 | 20 | 60 % |
| letzte 5 s mit Restlebenszeit (gilt) | 35 | 16 | 68 % |

- *Im Kampf:* Am Ende eines Pulls fällt die Barriere nicht mehr auf ein Rudel, das gleich tot ist: 13 von 29 leeren Barrieren weniger. Je 3000 MP bleiben für eine
  Edge of Shadow (460 Potenz) oder den nächsten Pull.
- *Was eine leere Barriere auffing:* Kurz vor dem Ablauf stand auf den 35 ausgelaufenen im Median noch ein Schild von 13 % der Maximalgesundheit, fremde Schilde
  eingerechnet. Aufgefangen hatten sie also im Median mindestens 12 %. Das ist der Preis jeder leeren Barriere, die
  unterbleibt; sie kommt dafür in dem Moment, in dem der Strom sie bricht, oder im Notfall.
- *Preis:* Drei von 38 Barrieren, die gebrochen wären, unterbleiben: 25 % weniger Schutz in einem Moment, in dem der Strom abnimmt. Schaden kostet das nicht, weil Dark
  Arts nur die MP zurückgibt. Der Notfall unter der Gesundheitsschwelle wartet weiter auf nichts.
- *Grenze:* 80 Barrieren, davon 33 unter RSR; die Regel ist an denselben Barrieren gewählt, an denen sie gemessen ist. Der Vorteil steht in beiden Teilmengen, unter RSR aber nur
  in den leeren Barrieren (17 auf 10 bei gleichen 12 Brüchen). Künftige Sitzungen prüfen ihn über die Zeile je Barriere.
- *Falsifikation:* (1) *Kein Defekt:* widerlegt, unter RSR brachen 13 von 33. (2) *Option falsch:* Eine zu kurz geschätzte Restzeit hält die Barriere zurück; dann läuft der
  Strom weiter, und die nächste Rechnung gibt sie frei. (3) *Es ändert sich nichts:* wenn das Rudel gleichmäßig und langsam fällt.

Beim Tankbuster gilt **keine** dieser Bedingungen, und der Notfallzweig bei niedriger Gesundheit wartet ebenfalls
auf nichts. Für einen **gemessenen** Tankbuster entscheidet der Tankbuster-Plan (Konzept 09, „Gemessener Tankbuster:
das geringste Mittel“, beide Optionen ab Werk an): Die Barriere fällt, wenn sie Glied des billigsten Bündels ist, mit
dem der Tank den Treffer übersteht, und dann in ihrem Fenster vor dem Einschlag. Braucht der Plan sie nicht – der
Treffer tötet auch ohne Abwehr nicht, oder ein Bündel ohne sie reicht –, hält er sie zurück wie jede andere eigene
Abwehr, bis der Kampf zeigt, dass dieser Tankbuster sie bricht. Ohne gemessene Höhe gibt es keinen Plan: Die
Barriere fällt mit `TankbusterOnMe` ohne weitere Bedingung.

**Neben dem Plan geht die Barriere, sobald der Kampf zeigt, dass dieser Tankbuster sie bricht (A1627).** Zwei seiner Angaben gelten hier zugleich: Beim Tankbuster soll die Barriere
kommen, und gegen einen gemessenen gilt das geringste notwendige Mittel. Sie widersprechen sich nur, wo die Barriere
etwas kostet. Bricht sie, gibt Dark Arts den Gegenwert der 3000 MP zurück, und nach 15 s ist
sie wieder bereit. Ein Mittel, das nichts verbraucht, ist kein größeres. Umsonst ist sie nur, wenn niemand sie in diesen 15 s braucht; danach fragen die beiden Ausnahmen.
- *Woran RSR es erkennt:* am kleinsten Anteil, den derselbe Tankbuster in diesem Kampf auf ihn brachte, samt dem, was Schilde davon schluckten. Darin stecken die Minderungen und Schilde, die auf ihm
  üblicherweise liegen – also das, was die Barriere getroffen hätte. Liegt er bei mindestens 25 %, gibt der Plan sie in ihrem Fenster vor dem Einschlag frei (`HoldDefenceForTankbuster`).
- *Ausnahme: Ein Tankbuster zielt zugleich auf ein anderes Mitglied.* Dann bleibt die Barriere für die Hilfe („Use The
  Blackest Night on another party member a tankbuster is aimed at", ab Werk an). *Im Kampf:* Der Dunkelritter steht bei
  100 %, sein
  Treffer nimmt 40 %, der Plan braucht nichts. Der zweite Tank steht bei 35 %, sein Treffer nimmt ebenso 40 %. Auf ihm
  verhindert die Barriere den Tod, auf dem Dunkelritter spart sie Heilung. Ist die Hilfe abgewählt, bekäme er sie
  ohnehin
  nicht, und die Freigabe gilt. Braucht der Plan sie für den Dunkelritter selbst, bleibt es bei seinem Vorrang (Konzept 09, „Hilfe für das Ziel eines Tankbusters“).
- *Ausnahme: Die Tankbuster dieses Kampfs folgen dichter als ihre Abklingzeit.* Lagen zwei Einschläge auf ihm einmal
  weniger als 15 s auseinander, bleibt sie dem Plan. *Im Kampf:* Der erste nimmt 30 %, der Plan braucht nichts; 10 s
  später kommt
  einer, dessen Bündel sie enthält, und sie lüde noch. *Preis:* Folgen zwei Schläge desselben Tankbusters binnen
  Sekunden, geht sie dort ebenfalls nicht frei. Beim ersten Mal eines Kampfs kennt RSR den Abstand nicht; dann nimmt der
  Plan für den zweiten
  das nächste Bündel.
- *Beim ersten Einschlag des Kampfs* gilt allein der Plan. Die Vorhersage trägt dort nicht: In sechs Plänen (12. und 13.12.2026) sagte sie 28 bis 44 % an, jedes Mal genug für einen Bruch;
  angekommen sind 29, 19, 38, 19, mindestens 44 und 19 %. Sie rechnet mit dem höchsten je gemessenen Treffer, und bis zum Einschlag kommen fremde Minderungen dazu.
- *Nachsteuerung:* Bleibt ein Treffer unter 25 %, ist der kleinste Anteil des Kampfs darunter, und die Freigabe endet bis zu seinem Ende. Eine falsche Annahme kostet damit höchstens eine leere
  Barriere je Tankbuster und Kampf.
- *Im Kampf, als Beispiel:* Ein Boss schlägt fünfmal mit demselben Tankbuster zu, und jeder nimmt nach Minderung 40 %.
  Der erste zeigt es; vor den vier weiteren steht die Barriere, der Tank behält je 25 %
  seiner Maximalgesundheit, die sonst der Heiler ersetzt, und bekommt je ein kostenloses Edge of Shadow.
- *Preis:* Der erste Tankbuster jeder Art geht ohne sie, soweit der Plan sie nicht braucht. Mehrere Treffer eines Wirkens zählen einzeln, nicht als Summe: Drei Treffer zu je 15 % geben sie nicht frei.
- *Verworfen:* Freigabe ab 25 % angesagtem Rest – an den sechs Fällen zur Hälfte falsch. Nie neben dem Plan – verschenkt bei jedem Tankbuster, der sie bricht, bis zu 25 % der Maximalgesundheit.
- *Falsifikation:* (1) *Kein Defekt:* widerlegt, der Heiler ersetzt Schaden, den eine kostenlose Barriere aufgefangen
  hätte. (2) *Option falsch:* wenn derselbe Tankbuster je Einschlag verschieden viel bringt;
  dann endet die Freigabe nach dem ersten zu kleinen. (3) *Es ändert sich nichts:* in Kämpfen mit einem einzigen
  Tankbuster je Art, etwa den meisten Dungeonbossen, und solange er die 25 % nicht erreicht.

Der zentrale Auslöser `AutoStatus.DefenseSingle` bleibt unangetastet. Er öffnet die ganze Verteidigungskette aller
Tanks, nicht nur die eine Aktion, an der er auffällt: Ein Flag für Flächenminderung nach Gegnerzahl war nur daran
geprüft, welche Jobs es trifft, und löste im Spiel Radiant Aegis und Addle dauernd aus (C9).

## Warum

### Die Verbrauchsbedingung

Die Aktionsbeschreibung (`ActionId.resx`, 7393) ist eindeutig: „Creates a barrier around self or
target party member that absorbs damage totaling 25% of target's maximum HP. Duration: 7s **Grants
Dark Arts when barrier is completely absorbed.**" Der Gegenwert der 3000 MP ist nicht die Barriere,
sondern Dark Arts — ein kostenloses Edge oder Flood of Shadow. Eine zur Hälfte verbrauchte Barriere
gibt nichts zurück.

Daraus folgt eine von Ausrüstung und Inhalt unabhängige Schwelle, weil beide Seiten an derselben
Bezugsgröße hängen:

> Aufgezehrt wird die Barriere, wenn der eingehende Schaden **25 % der maximalen Gesundheit in
> 7 Sekunden** erreicht — im Mittel **rund 3,6 % pro Sekunde**, gemessen **nach** allen Minderungen.

Diese eine Zahl trägt alles Folgende: die Gegnerzahl, die Minderungsgrenze und die Betäubungsregel
sind nur die drei Wege, auf denen sie verfehlt wird.

### Zwei Lagen: Einschlag gegen Strom

Die Schwelle wird auf zwei verschiedenen Wegen erreicht, und was für die eine Lage richtig ist, ist
für die andere falsch.

**Beim Tankbuster kommt der Schaden als ein Paket, und Stapeln kostet den Auslöser nicht.** Bei einer
Gesamtminderung *m* wird die Barriere vollständig aufgezehrt, sobald der Einschlag *b* — in Prozent
der maximalen Gesundheit — die Bedingung `b · (1 − m) ≥ 25 %` erfüllt:

| laufende Minderung | *m* | nötiger Einschlag *b* |
|---|---|---|
| keine | 0 % | 25 % |
| Oblation | 10 % | 27,8 % |
| Rampart | 20 % | 31,3 % |
| Shadow Wall | 30 % | 35,7 % |
| Shadowed Vigil | 40 % | 41,7 % |
| Shadow Wall + Rampart | 44 % | 44,6 % |

Ob ein Tankbuster darüber liegt, sagt für jeden gemessenen die Tankbuster-Tabelle mit seinem Anteil an der
Maximalgesundheit (Konzept 13, „Die Tankbuster-Tabelle“); für Raids und Prüfungen hoher Stufe nennt The Balance den Bruch „almost impossible“
(„Referenzen“). Für einen ungemessenen Treffer in anderem Inhalt bleibt es eine Annahme. Belegt ist die Struktur: Ein
einzelnes Paket nimmt die angehobene Schwelle mit. Minderung zu meiden, um den Bruch zu sichern, hieße, Überleben gegen
ein Edge of Shadow zu tauschen (460 Potenz, Wirktext 16470, xivapi, 16.12.2026). Welche Minderung neben der Barriere
fällt, bestimmt beim gemessenen Tankbuster der Plan des geringsten Mittels („Sachstand“), nicht diese Rechnung.

**Im Wall-to-Wall kommt der Schaden als Strom, und Staffeln ist richtig.** Zwei Minderungen
gleichzeitig decken dieselben Sekunden doppelt ab und lassen den Rest ungedeckt; nacheinander gelegt
decken sie die doppelte Zeit. Für die Barriere kommt hinzu, dass eine parallele große Minderung den
Strom unter die Verbrauchsrate drückt — aus 3,6 % pro Sekunde werden 5,1 % unter Shadow Wall und
6,0 % unter Shadowed Vigil.

**Heilerschilde** sind in beiden Lagen kein Hindernis: Nach der Verbrauchsreihenfolge wird ein Heilerschild nach der
eigenen Barriere aufgezehrt (Gemeinschaftsquelle; Ränge und Beleglage in Konzept 09,
„Klasse A+ — The Blackest Night: eine Frage der Werkzeugwahl, nicht der Rückhaltung“). Vor ihr stehen in derselben
Tabelle nur Crest of Time Borrowed (Schnitter) und die Tempera-Schilde (Piktomant), Ränge 1 und 2: Auf diesen Trägern –
im Party-Zweig und bei der Hilfe für das Ziel eines Tankbusters – bricht sie erst nach deren Schild (Konzept 09,
„Klasse A+ — The Blackest Night: eine Frage der Werkzeugwahl, nicht der Rückhaltung“).

### Die Bedingungen des Pull-Zweigs

**Genug Gegner.** Die Schwelle steht als eigene Rotationsoption, nicht als Ableitung der Mitigations-Sustain-Zahl: Dort
geht es um die Aufrechterhaltung eines Debuffs, hier um eine Verbrauchsrate. Was die Zahl leisten kann, ist, die
Fähigkeit aus Lagen herauszuhalten, in denen sicher zu wenig Schaden kommt — zwei Gegner erreichen 3,6 % pro Sekunde
nur, wenn jeder 1,8 % beiträgt, was für gewöhnlichen Trash unplausibel ist. Was sie **nicht** leisten kann, ist eine
Garantie: Dafür müsste der Schaden je Gegner bekannt sein, und der hängt an Inhalt, Stufe und Gegnertyp. Die 4 ist seine
Vorgabe; dass vier Gegner die Verbrauchsrate erreichen (rund 0,9 % je Gegner und Sekunde), ist eine Annahme. Den Strom
selbst misst die letzte Bedingung („Sachstand“); die Zahl bleibt als seine Untergrenze.

**Keine eigene Minderung.** Seine Vorgabe verlangt, dass die Barriere im Pull allein steht, und der Text der Option sagt es
ebenso: „a big pull with no other mitigation running“. Wie lange sie warten kann, sagen die Dauern, jede Fähigkeit einmal
gewirkt:

| Fähigkeit | Dauer | Minderung |
|---|---|---|
| Reprisal | 10 s, ab Stufe 98 15 s | −10 % (auf den Gegnern), von der Stufe unabhängig |
| Oblation | 2 × 10 s | −10 % |
| Dark Mind | 10 s | −10 % / −20 % |
| Dark Missionary | 15 s | −5 % / −10 % |
| Rampart | 20 s | −20 % |
| Shadow Wall / Shadowed Vigil | 15 s | −30 % / −40 % |

Oblation wird wie The Blackest Night am Ziel geprüft, nicht am Dunkelritter (A1293): Trägt er sie selbst, geht die zweite
Ladung trotzdem an das Mitglied unter der Schwelle von „Use Oblation on lowest HP party member“; trägt das Mitglied sie,
bleibt die Ladung liegen.

Nacheinander gelegt sind das **95 Sekunden** (ab Stufe 98; darunter 90), überlappend weniger; die Dauer eines Pulls
ist nicht gemessen. Die Regel trennt deshalb nach Stärke:
- *Die großen* (Rampart, Shadow Wall, Shadowed Vigil, ab 20 %) halten die Barriere für ihre ganze Dauer zurück. Sie heben die nötige
  Rate um ein Viertel bis zwei Drittel, und der Tank ist unter ihnen am besten gedeckt.
- *Die schwachen eigenen* (Reprisal, Oblation, Dark Mind, Dark Missionary) halten sie zurück, solange niemand in Gefahr ist und ein Heiler lebt. Sonst
  geht sie sofort (dieselbe Schranke wie bei der Sperre, `SingleDefenseDanger`), und unter der Gesundheitsschwelle von „Health
  threshold for The Blackest Night“ (ab Werk 60 %) ohnehin. Eine Reflexion des zweiten Tanks hält sie nicht auf: Er entscheidet nicht über
  sie, und die Messung enthält ihre Wirkung.

Der Grund ist die Überschneidung: Eine Minderung neben der Barriere nimmt ihr den Strom. Gemessen an den 80 Barrieren (A1627):

| Beim Drücken stand | Bruch gesamt | davon mit Vorhersage ab 25 % |
|---|---|---|
| keine eigene Minderung | 32 von 49 | 23 von 32 |
| eine schwache (Reflexion, Oblation, Dark Mind, Verlangsamung) | 7 von 15 | 6 von 11 |
| eine große | 6 von 16 | 6 von 8 |

Allein bricht sie am häufigsten; wo die Vorhersage den Bruch schon ansagt, wird der Abstand klein, und 11 und 8 Fälle tragen keine genaue Quote.
- *Im Kampf:* Sechs Gegner, der Tank steht bei 85 % unter Oblation. Die Barriere wartet höchstens deren 10 s und deckt danach den ungeminderten Strom. Fällt er vorher unter
  60 % oder gerät er in Gefahr, geht sie sofort.
- *Preis:* über der Schwelle und ohne Gefahr bis zu 15 s Wartezeit unter Reprisal, und rund 20 s, wo mehrere schwache
  einander ablösen (zwei Ladungen Oblation zu je 10 s, dazu die Verlangsamung mit bis zu 21 s), in denen der Heiler bis
  zu 25 % der Maximalgesundheit mehr ersetzt. Selten, weil die Barriere im Pull zuerst geht („Die Barriere geht im Pull
  zuerst“) und die schwachen Minderungen ab Werk erst fallen, wenn die Gesundheit sie braucht (Konzept 09, „Die Abwehr im Pull“).
- *Unter einer großen Minderung* gilt die Sperre auch dann, wenn der Strom die Barriere bräche. Der Tank nimmt in dieser
  Zeit je ausgelassener Barriere bis zu 25 % seiner Maximalgesundheit mehr, gedeckt von der großen
  Minderung und dem Notfall.
- *Verworfen:* schwache Minderungen nicht zählen – widerspricht Vorgabe und Optionstext. Auch bei Gefahr warten – die Barriere fehlte genau dann, wenn sie das Leben hält.

`StatusHelper.RampartStatus` (gelesen über `HasMajorMitigation`) führt die starken und dazu die Unverwundbarkeiten
Superbolide, Hallowed Ground, Holmgang und Living Dead. Unter Superbolide und Hallowed Ground kommt kein Schaden an, das
Zurückhalten ist dort richtig; Holmgang und Living Dead senken den Strom nicht, die Barriere könnte unter ihnen brechen.
Preis: In einem Pull unter Holmgang oder Living Dead fällt sie nur über den Notfall unter der Gesundheitsschwelle
(`BlackestNightHealthRatio`). Dieselbe Liste tragen Shadow Wall und Shadowed Vigil bereits als `StatusProvide`
(`ModifyShadowWallPvE`, `ModifyShadowedVigilPvE` in `DarkKnightRotation`) — die Staffelung ist im Projekt etabliert, The
Blackest Night stand nur außerhalb. Über `StatusProvide` kann sie diese Staffelung nicht ausdrücken, weil ihr eigener
Status eine Barriere ist und kein Minderungsstatus; deshalb steht die Prüfung in der Rotation.

**Keine Gruppenbetäubung.** Eine Betäubung ist der Grenzfall der Minderung: Für ihre Dauer kommt
nicht weniger Schaden, sondern gar keiner. Sanctus (Holy), ab Stufe 82 Sanctga (Holy III), hält alles im
Umkreis von acht Yalm 4 Sekunden lang an (Dauer: `ActionId.resx` 139, 25860; Radius: Blatt `Action`, `EffectRange` 8). Der Weißmagier kann das im
Trash absichtlich aufrechterhalten: `WHM_Reborn.ShouldStretchHolyStun` streckt die Betäubung, solange sie
den nächsten Sanctus überdauert — **hinter einer Option, ab Werk an** (Konzept 08, „Die Aussetzregeln des Sanctus (Weißmagier)“). Erst wenn
die Gegner immun sind, läuft der Strom wieder; das zeigt das Spiel nicht als Status, `StunWatch` liest es aus
dem Kampf (A272).

Wer betäuben kann, entscheidet über die Reichweite der Regel:

| Rolle | Aktion | Wirkung | Dauer |
|---|---|---|---|
| Heiler | Sanctus, Sanctga — **nur Weißmagier** | Fläche, 8 Yalm | 4 s |
| Tank | Schildschlag — nur Paladin | Einzelziel | 6 s |
| Tank | **Tiefschlag — alle Tanks, auch der Dunkelritter** | Einzelziel | 5 s |
| Nahkampf | Stolperfalle | Einzelziel | 3 s |
| Occult Crescent | Occult Falcon (Fläche) · Mineuchi (Einzelziel) | Fläche / Einzelziel | 4 s · 6 s |
| Variant-Gewölbe | Variant Ultimatum — jeder Job, auch der Dunkelritter | Fläche um den Wirkenden, sofort | 4 s |

Gelehrter, Astrologe und Weiser haben keine. Eine Fallunterscheidung nach Gruppenzusammensetzung
braucht die Regel trotzdem nicht — sie misst den Status **auf den Gegnern**, ist ohne Betäubung
also von selbst wirkungslos.

Der Quantor folgt aus dieser Tabelle. Tiefschlag trägt der Dunkelritter selbst, und RSR wirkt es als
Unterbrechung: im Fähigkeitspfad gleich nach der Unterbrechung und vor den Angriffen (`CustomRotation.Ability`,
A996) auf jeden Nicht-Boss, der gerade wirkt und jemanden bedroht, wenn der Cast nicht unterbrechbar ist oder Interject
abklingt (`ModifyLowBlowPvE`, geprüft 29.09.2026): „**irgendein** Gegner betäubt" hätte
die eigene Unterbrechung die eigene Barriere sperren lassen, während sieben von acht Gegnern weiter
zuschlagen. „**Alle** Gegner betäubt" fällt um, sobald ein Nachzügler unbetäubt dazustößt, obwohl
der Strom erkennbar steht. Maßgeblich ist der **Anteil**: mindestens zwei betäubte Gegner und
mindestens die Hälfte der Gegner in Reichweite. Gemessen wird über die Jobreichweite
(`DataCenter.JobRange`, für Tanks drei Yalm) — dieselbe Menge, über die auch die Gegnerzahl zählt,
denn beide Bedingungen beantworten dieselbe Frage.

**Eine Betäubung zählt ab dem Treffer, nicht erst ab der Statusliste.** Zwischen beidem liegen 2,1 bis 2,9 s (Konzept
08, „Ein einziger Einschub genügt“). Eine Barriere, die in dieser Zeit fällt, hat 2,4 s Strom, dann 4 s keinen und
danach 0,6 s; in 28 Mitschnitten (22.12.2026) liefen von 6 solchen Barrieren 4 ab, von den 246 ohne Betäubung 98.
Gezählt wird deshalb `StunWatch.StunLeft`: die Restzeit in der Statusliste oder die Zeit bis zum Ende der anfliegenden
Betäubung. *Gegenthese:* „In diesen 2,4 s schlägt das Rudel zu, und die Barriere fehlt.“ Sie fehlt höchstens bis zum
Ende der Betäubung und fängt danach den vollen Strom; gegen einen Tankbuster und (je nach Strategie) bei niedriger
Gesundheit gilt der Halt nicht.

**Über die Lücke zwischen zwei Sanctus trägt der Halt, solange die nächste Betäubung sichtbar kommt** (A215), und nur
solange im Wirkbereich ein Gegner noch einmal betäubt werden kann (`headroom`). Zwei Fälle, beide aus dem Spielzustand
gelesen:

- **Ein Mitspieler wirkt gerade eine Flächenbetäubung um sich** (A560: eine Aktion mit Wirkzeit und Wirkradius, nicht
  auf einen Punkt gezielt, deren Wirktext „Stun Duration" nennt – heute Sanctus und Sanctga), und das Rudel steht in
  deren Radius um ihn (Radius aus den Aktionsdaten, dieselbe Anteilsregel wie bei der Betäubung selbst: mindestens zwei
  und mindestens die Hälfte der Gegner in Reichweite). Dann landet die nächste Betäubung gut 2 s nach dem Ende des
  Wirkens (Konzept 08, „Ein einziger Einschub genügt“).
- **Höchstens einen globalen Cooldown nach dem Ende der Betäubung** — die Zeit, die der Weißmagier braucht,
  um mit seinem nächsten GCD das nächste Sanctus zu beginnen. Beginnt er es, trägt der erste Fall weiter.

Beginnt in dieser Frist kein Sanctus, ist die Kette zu Ende oder unterbrochen, und die Barriere ist frei.
Mit der dritten Betäubung oder der Immunität endet der Halt von selbst — „zurückhalten, bis die Betäubungen nicht mehr wirken" braucht
keinen eigenen Zähler. Immun heißt, was der Kampf zeigt (`StunWatch`, A272): Das Spiel führt die Abnahme
nach jeder Anwendung nicht als Status.

**Durchgerechnet** (GCD 2,5 s; Betäubung 4 s, 2 s, 1 s, dann Immunität; Landung im Median 2,4 s nach dem Treffer;
Konzept 08, „Ein einziger Einschub genügt“; Zeiten ab dem Beginn des ersten Wirkens):

| Lage | Betäubt | Getragen durch |
|---|---|---|
| Vor der ersten Betäubung: Sanctus hat getroffen (1,5 s), die Betäubung landet bei 3,9 s | – | die anfliegende Betäubung |
| Weißmagier wirkt Sanctus, mit oder ohne Einschub | 3,9 bis 7,9 s · 8,9 bis 10,9 s · 13,9 bis 14,9 s | Lücke 1,0 s: die GCD-Frist. Lücke 3,0 s: die GCD-Frist bis 13,4 s und das sichtbare Wirken von 12,5 bis 14,0 s |
| Weißmagier hört auf (Heilung, Wiederbelebung, Tod) | – | Freigabe nach höchstens einem GCD |

Gegner, deren Betäubung später landet (bis 2,9 s), schließen die zweite Lücke um 2 s früher.

**Ausgeschlossen, mit Grund:**
- *Eine feste Frist* (etwa drei Sekunden): zu lang, wo die Kette endet; eine feste Zahl ohne Ableitung.
- *Die längste gemessene Lücke* (A195): Sie wuchs nur. Eine Pause für eine Wiederbelebung hielt die
  Barriere danach für den Rest des Pulls nach jeder endenden Kette so lange zurück.
- *Die zuletzt gemessene Lücke* (A212): Derselbe Fehler, bis die nächste Lücke gemessen ist. Beide schätzen aus
  der Vergangenheit, was das Wirken des Weißmagiers jetzt zeigt.

**Grenzen:** Ein Sanctus unter Swiftcast ist nicht sichtbar, bevor es landet; kommt es nach der GCD-Frist,
fällt die Barriere mit der Betäubung zusammen. Ein langsamerer GCD des Weißmagiers kann eine kurze Lücke
zwischen Frist und Wirken lassen. Beides kostet höchstens eine Barriere ohne Dark Arts, also MP, kein Leben.
Die Betäubung selbst misst die Regel am Status der Gegner, gleich wer sie setzt; nur ihr sichtbares Kommen liest sie
am Wirken. Die einzige Flächenbetäubung der Phantomjobs in Kreszentia ist Occult Falcon (41601: sofort, auf einen Punkt,
5 y, 4 s; Mineuchi 41603 betäubt ein Ziel; Aktionen 41570 bis 41720 und alle `Occult…`/`Phantom…` in `ActionId.resx` am
Wirktext geprüft, xivapi, 05.11.2026): Sie trägt der Status auf den Gegnern, ein Kommen gibt es bei einer Sofortaktion
nicht; nach ihrem Ende gilt die GCD-Frist. Ein Heiler der Gefährtenunterstützung wirkt Fassungen ohne Wirktext (17614:
1,5 s, 8 y; 38085: 1,0 s, 8 y; ihre `ActionTransient`-Zeilen sind leer); ihr Kommen erkennt die Prüfung deshalb nicht,
ihre Betäubung wie jede andere am Status. Ein NPC steht zudem nur mit „Heal and raise party NPCs" in der Gruppenliste.

**Die Barriere geht im Pull zuerst (A1627).** Der Einzelpfad gibt je Gelegenheit **eine** Aktion zurück und arbeitet von oben nach unten: große Minderung und Rampart für einen
vorhergesagten Tankbuster (A241, A243) · The Blackest Night im Pull, wenn alle Bedingungen dieses Abschnitts gelten, gegen einen Tankbuster und im Notfall · Oblation · Abtausch im Pull · Dark Mind ·
Shadowed Vigil/Shadow Wall · Rampart · Reprisal · The Blackest Night auf das Ziel eines Tankbusters („Use The Blackest Night on another party member a tankbuster is aimed at", ab Werk an;
Konzept 09, „Hilfe für das Ziel eines Tankbusters“, A373); Reprisal steht auch im Flächenpfad.

Der Grund für den ersten Platz: Bricht der Strom sie jetzt, kostet sie nichts und fängt in höchstens 7 s so viel auf wie
keine andere kurze Aktion. Danach kommen die schwachen Minderungen auf den ungedeckten Strom, statt
dieselben Sekunden doppelt zu decken. Im Notfall und gegen einen Tankbuster ohne Plan steht sie aus einem zweiten Grund
vorn: Sie fängt 25 % der Maximalgesundheit, Oblation 10 % eines Treffers. Steht eine von ihnen vor ihr, läuft die
Barriere unter ihr und bricht seltener – das Gegenteil von „allein“.
- *Reflexion zuerst* – kostenlos und für die ganze Gruppe – spart im Pull nichts: Der Schaden liegt auf dem Tank, und Reflexion kommt höchstens 7 s später. Verworfen.
- *Mit „Hold mitigation in a pull until your health needs it" an* (ab Werk) warten Oblation, Abtausch, Dark Mind und
  Reflexion ohnehin auf den gemessenen Verlauf; die Reihenfolge entscheidet dort nur, wenn er sie im selben
  Moment braucht. *Ist die Option aus,* fielen die beiden Oblationen vor ihr und hielten sie bis zu 20 s auf.
- *Abtausch* für seinen Slow (`ShouldUseArmsLengthOnPull`) braucht keine eigene Bedingung: Bricht der Strom die
  Barriere, geht sie zuerst, und die Sperre hält ihn bis zu ihrem Ende; trägt der Strom sie noch nicht, geht er
  vor ihr, und die Verlangsamung hält sie („Keine verlangsamte Gruppe“). Eine Bedingung „Abtausch erledigt“ hielte die
  Barriere, solange er bereit liegt und nicht fällt, etwa bei einem Rückstoß, für den er bleibt (A1196).
- *Die Stufe `WheneverDefensesOpen`* behält den Platz hinter Oblation und Abtausch: Wer sie wählt, will die Barriere bei jeder Öffnung, ohne Bedingung.
- *Gefahr:* Muss der Verlauf im selben Einschub eine große Minderung haben, kommt diese einen Einschub später. Die Barriere deckt die Zwischenzeit mit einem Viertel der Maximalgesundheit.

**Keine verlangsamte Gruppe.** Verlangsamung ist nicht bloß ein Zauberer-Debuff: Ihr Wirktext nennt
neben Wirk- und Wiederholzeit ausdrücklich die **Verzögerung der Automatikangriffe**, und Trash-Gegner
liefern den Großteil ihres Schadens genau darüber. Abtausch (Arm’s Length) legt Verlangsamung (Status 9, deutsch „Gemach“) +20 % auf jeden
physischen Angreifer, der sie annimmt (Konzept 02: 189 von 223 Rudelgegnern, keiner von 33 mit Bossrang), für 15 s: Der
Abstand zwischen zwei Angriffen wächst um ein Fünftel, es bleiben 83 % der Angriffe
(1/1,2; der einzelne Treffer bleibt gleich groß, C57). Die nötige Rate steigt damit um ein Fünftel – knapp unter
Schutzwall (ein Viertel) und fast doppelt so viel wie unter einer schwachen Minderung (ein Neuntel). Die Verlangsamung
zählt deshalb zu den starken und sperrt wie sie.

Dieselbe Anteilsregel wie bei der Betäubung, aus demselben Grund: ein verlangsamter Gegner von acht
sagt über den Strom nichts. Der Unterschied liegt im Zeitverlauf — eine Betäubung hält den Strom an
und läuft in Sekunden aus, eine Verlangsamung verdünnt ihn fünfzehn Sekunden lang. Ein Nachlauffenster
hat diese Bedingung deshalb nicht; sie endet mit dem Debuff (A51).

### Warum die Bedingungen zusammenpassen

Sie sind keine unabhängigen Filter, sondern beschreiben denselben Zeitpunkt. Während des
Einsammelns läuft der Dunkelritter, die Gegner folgen verstreut, und nur ein Teil steht in
Schlagreichweite: wenig Gegner, schwacher Strom — die Gegnerzahl hält die Barriere heraus. Am
**Ende** des Pulls steht alles beieinander, die Zahl ist am höchsten und der Strom am stärksten, und
genau dann hat der Dunkelritter seine großen Minderungen typischerweise noch nicht gezogen, weil
zuvor kaum etwas auf ihn einschlug. Die Betäubungsphase fällt oft mit diesem Moment zusammen, weil
der Heiler zu betäuben beginnt, sobald die Gruppe steht; sie ist deshalb — zusammen mit der
Verlangsamung — eine der beiden Bedingungen, die **aufschieben statt auszuschließen**.

### Der Ablauf eines Pulls

Mit den Regeln ab Werk und einem Weißmagier stehen die Werkzeuge nacheinander, nicht nebeneinander:

| Abschnitt | Was läuft | Barriere über den Pull-Zweig |
|---|---|---|
| Das Rudel steht, rund 10 s | Sanctus-Kette bis zur Immunität (Betäubung 4, 2, 1 s; Konzept 08, „Die Aussetzregeln des Sanctus (Weißmagier)“) | wartet |
| danach | der Strom läuft ungedrosselt; Reflexion, Abtausch, die mittleren und großen Minderungen warten auf den Verlauf (Konzept 09, „Die Abwehr im Pull“) | fällt, sobald der erwartete Strom der nächsten 7 s 25 % erreicht |
| der Verlauf führt unter die Linie | Abtausch für den Slow, dann je nach Bedarf die übrigen; der Weißmagier hält Sanctus zurück, solange das Rudel verlangsamt ist („Die Gegenrichtung: der Weißmagier hält Sanctus zurück“) | wartet, bis die Verlangsamung endet – 15 s je Gegner ab seinem Treffer in den 6 s von Abtausch, auf dem Rudel bis zu 21 s |

Ohne Weißmagier entfällt die erste Zeile; dann fällt die Barriere, sobald das Rudel innerhalb von zwei GCDs (5 s) 18 %
der Maximalgesundheit genommen hat – auf 7 s hochgerechnet 25 % –, also ohne feste Wartezeit und vor großen Rudeln nach
wenigen Schlägen. Mit ihm liegt sie rund 10 bis 15 s nach dem Stehen des Rudels [Schätzung: rund 10 s Kette, dazu bis zu
5 s, bis die Messung keine betäubten Sekunden mehr enthält]. Führt der Verlauf vorher unter die Linie, gehen Abtausch und die
Minderungen vor: Überleben geht vor Dark Arts. In einem kürzeren Pull kommt sie über diesen Zweig nicht; es bleibt der
Notfall unter der Gesundheitsschwelle. Die Dauer seiner Pulls ist nicht gemessen; `DefenseTrace.log` nennt je Barriere
den Zeitpunkt, den Strom davor und die Gegnerzahl.

### Die Gegenrichtung: der Weißmagier hält Sanctus zurück

Die Betäubungsbedingung behandelt die Kollision nur von einer Seite. Trifft der Dunkelritter zuerst, läuft die Barriere,
und der Heiler unterbricht den Schadensstrom, gegen den sie aufgezehrt werden müsste. Deshalb steht in `WHM_Reborn` die
Gegenbedingung: `ShouldHoldHolyForBarrier()` hält Sanctus zurück, solange ein Gruppenmitglied in Tankrolle The Blackest
Night trägt (`StatusHelper.FullAbsorbRewardStatus`). Wie seine Vorgabe gilt das nur im Gruppenpull: Es müssen mindestens
`StretchHolyMinHostiles` (ab Werk 3) Gegner im Wirkradius von Sanctus stehen, wie der Optionstext es sagt („Enemies in
Holy's radius before holding“). Gezählt wird im Radius, nicht in der Reichweite des Weißmagiers: Sanctus betäubt nur,
wen er trifft, und ein Boss mit Begleitern außerhalb seines Radius ist kein Rudel, dessen Strom die Betäubung unterbräche.
Ein einzelner Boss erreicht die Zahl nicht; eine Barriere, die für einen Tankbuster auf dem Tank liegt, hält Sanctus
deshalb nicht zurück – der Einzeltreffer bricht sie ohnehin. Ein Boss mit zwei Begleitern im Radius erreicht die Zahl; dort endet das Zurückhalten am Bossrang, wie die Sperre des Dunkelritters
(„Umfang der Sperre“).

**Eine dritte Bedingung steht daneben und misst breiter.** `ShouldHoldHolyWhilePackSlowed` hält Sanctus zurück, solange
mehr als die Hälfte der Gegner im Wirkradius verlangsamt ist und mindestens `HoldHolyMinSlowedHostiles` (ab Werk 3) den
Slow tragen — gleich durch wen, nicht nur durch die Barriere (Konzept 08,
„Die Aussetzbedingung ist ein Anteil, mit Schranke“). Sie ist der dritte Zeitpunkt der Regel aus Konzept 08, „Die Aussetzregeln des Sanctus (Weißmagier)“, und der
Grund, warum die Verlangsamung hier in beide Richtungen wirkt: Sie hält die Barriere des Dunkelritters zurück
(`PackSlowed`) **und** den Sanctus des Weißmagiers. Wie die beiden Nachbarbedingungen (`StretchHolyStun`,
`HoldHolyForBlackestNight`) steht sie ab Werk an; bei ihr kommt hinzu, dass Anteil und Mindestzahl seine Angabe sind und
seine Beobachtung vom 27.09.2026 dahintersteht (Konzept 08, „Die Aussetzbedingung ist ein Anteil, mit Schranke“).

**Das ist kein Warten aufeinander.** Bei Betäubung und Barriere wartet jede Seite nur, während der Zustand der
anderen aktiv ist, und beide Zustände laufen von selbst ab — die Betäubung nach vier Sekunden, die Barriere nach
sieben. Unter der Verlangsamung warten beide zugleich, aber nicht aufeinander: Beide warten auf ihr Ende, und sie
läuft von selbst ab. Danach wird der Weißmagier zuerst frei (er hält bei mehr als der Hälfte verlangsamter Gegner, der
Dunkelritter schon ab der Hälfte); die Barriere folgt nach der Betäubungskette („Der Ablauf eines Pulls“). Was die
zweite Regel herstellt, ist Nachrang für den, der später kommt.

**Und der Gruppenschutz spricht nicht dagegen.** Im Wall-to-Wall liegt die Aggro beim Tank, der
Schaden also auch, und derselbe Tank trägt die Barriere. Die Betäubung verhindert dort genau den
Schaden, den die Barriere aufgefangen hätte — statt doppelten Schutzes entsteht doppelte
Verschwendung: die Barriere samt Dark Arts verfällt, und das Betäubungsbudget von rund sieben
Sekunden bis zur Immunität ist verbraucht.

**Gemessen, wo die Betäubung den Bruch verhindert (A1627).** Gezählt sind die 23 Barrieren, die noch standen, als eine
Betäubung mindestens die Hälfte des Rudels traf; eine schon gebrochene sagt über die Betäubung nichts.

| Betäubung unter der stehenden Barriere | gebrochen |
|---|---|
| die erste, 4 s | 3 von 9 |
| die zweite und dritte, 2 s und 1 s | 11 von 14 |
| keine | 30 von 56 |

Die volle Betäubung nimmt der Barriere mehr als die Hälfte ihrer Zeit; seine Vorgabe trägt dort. Die kurzen
Folgebetäubungen verhindern den Bruch in diesen Zahlen nicht. Die Vorgabe nennt keine Ausnahme für sie, und 14
Fälle belegen keine; deshalb hält Sanctus unter jeder. Was die Regel in seinen Gruppen kostet, zeigt die Zeile je Barriere: Sie nennt, wie lange eine Betäubung unter ihr lief.

**Schranke: fällt ein Mitglied, geht Sanctus.** Für das Überleben ist die Betäubung vier Sekunden ohne jeden Schaden,
mehr als jede Minderung. Fällt ein Mitglied nach dem gemessenen Verlauf, bevor eine Heilung ankommt
(`AnyPartyMemberFallingWithinHealWindow`), endet das Zurückhalten, wie bei der Verlangsamung. *Im Kampf:* Der Tank fällt
in fünf Sekunden von 80 auf 20 %, und die Barriere kommt im Notfall. Sanctus hält das Rudel an, der Heiler holt ihn
zurück, und die Barriere verfällt. Dark Arts wiegt keinen Tod auf. *Preis:* Der Verlauf misst die Gesundheit, nicht die
Barriere. Kurz nach dem Drücken trägt er noch den alten Sturz, und Sanctus geht auch dort, wo
die Barriere gereicht hätte: Das kostet eine Edge of Shadow. Schluckt sie alles, flacht er ab, und Sanctus wartet bis zum Bruch; ab dem Bruch hält ihn nichts mehr, und er geht mit dem nächsten GCD.

Drei Grenzen halten die Kosten klein, und die Kosten sind real — Sanctus ist der einzige
Flächenzauber des Weißmagiers ohne Vorbedingung (Glare IV braucht Sacred Sight, Afflatus Misery die volle Blutlilie;
Wirktexte 37009 und 16535); ein zurückgehaltener GCD fällt sonst auf Einzelzielschaden zurück:

| Grenze | Wirkung |
|---|---|
| nur solange im Wirkbereich ein Gegner noch einmal betäubt werden kann (`headroom`, Konzept 08, „Was der Kampf über die Betäubbarkeit zeigt“) | nach der dritten Betäubung oder der gemeldeten Immunität endet die Rückhaltung für den Rest des Pulls; ein Rudel, das gerade steht und noch einmal betäubt werden kann, hält Sanctus zurück |
| nur solange kein Mitglied fällt, bevor eine Heilung ankommt | die Betäubung rettet dann, was Dark Arts nicht ersetzt |
| nur solange die Barriere die Landung der Betäubung überdauert (GCD-Rest, Wirkzeit und gemessene Verzögerung, Konzept 08, „Wozu die Aussetzbedingungen da sind“) | eine auslaufende Barriere ist kein Wartegrund: Sanctus geht gut 2 s vor ihrem Ende wieder hinaus und betäubt danach |

Die Regel steht hinter `HoldHolyForBlackestNight`, ab Werk an (der im Kampf sinnvollere Wert, seine Vorgabe vom 29.09.2026). `StatusHelper.FullAbsorbRewardStatus`
führt nur The Blackest Night: Jede andere Barriere ist reiner Schutz, bei dem ein unverbrauchter Rest
ein gutes Ergebnis ist — nur hier ist der vollständige Verbrauch die Bedingung einer Belohnung.

### Warum Party-Zweig und Selbstschutz eigene Bedingungen brauchen

Die Fähigkeit hat fünf Wege: Opener, Party-Schild und Selbstschutz (Tabelle), dazu die Hilfe für das Ziel eines
Tankbusters (Konzept 09, „Hilfe für das Ziel eines Tankbusters“) und den Tankbuster-Plan („Sachstand“). Party-Schild
und Selbstschutz trugen ohne die Regeln dieses Konzepts keine eigene Bedingung:

| Weg | Fundstelle | ohne eigene Bedingung |
|---|---|---|
| Opener | `CountDownAction` | `remainTime <= 3f` im Countdown, von Upstream übernommen; Dark Arts bringt sie nur, wenn sie bis 4 s nach Kampfbeginn bricht („Opener und gespeicherte Stufen“) |
| Party-Schild | Einzelabwehr, Party-Zweig | Ziel unter `BlackLanternRatio`, **ohne** `BlackLantern` zu prüfen |
| Selbstschutz | Einzelabwehr | **keine** eigene Bedingung, zweite Priorität nach Oblation |

Beim Party-Zweig ist die Absicht zweifach belegt: Der Optionstext verspricht Schaltbarkeit, die Oblation-Nachbarzeile
prüft ihr Gegenstück `OblationLantern`. Verschärfend blendet die Oberfläche den Schwellwert aus, solange der Schalter
aus ist (`Parent = nameof(BlackLantern)`) — die einzige Stellschraube des laufenden Zweigs war unsichtbar.

Der Selbstschutz-Zweig öffnet mit `AutoStatus.DefenseSingle`, und dessen Tank-Zweig
(`StateUpdater.ShouldAddDefenseSingle`) genügt schon eine dieser Lagen: zwei Gegner (`AutoDefenseNumber`, ab Werk 2) bis
3 y, die den Spieler anvisieren, einer davon von ihm angegriffen und er in diesem Kampf schon getroffen — die
begleitende Gesundheitsbedingung steht per Vorgabe auf 100 % (`Configs._healthForAutoDefense`) und schränkt nichts ein
—, oder ein einziges `IsHostileCastingToTank`, das über den Rückfall „castet auf sein eigenes Ziel“
(`DataCenter.IsHostileCastingTank`) jeden nicht unterbrechbaren Trash-Cast trifft, oder `BMRTankbusterImminent`. Für
Rampart und Reprisal ist dieser Auslöser unbedenklich; The Blackest Night ist die einzige Aktion des Pfades mit
Ressourcenkosten und Verbrauchsbedingung.

`TankbusterOnMe` stützt sich deshalb auf `IsHostileCastingTankBusterAtMe` und `BMRTankbusterReachesPlayer`
(BossModReborns Tankbuster steht bevor und trifft laut seiner Zielmaske den Spieler, ohne Maske, wenn er Tank ist oder
die Gruppe keinen hat), nicht auf `IsHostileCastingToTank` — die eine Größe fragt, ob ein Tankbuster kommt, die andere,
ob er auf mich kommt; der Rückfall „wirkt auf sein eigenes Ziel“ beantwortet nur die erste. Auf die zweite übertragen,
ließ er Schimmerschild und Stumpfsinn fallen, sobald ein Gegner eines großen Rudels angriff (C10).

### Der Party-Zweig und der Wiederbelebte

Beide Zweige auf ein Gruppenmitglied – The Blackest Night über `BlackLantern`, Oblation über `OblationLantern` – nehmen
ein Mitglied unter Temporärer Unverwundbarkeit (Status 418, 5 s) wie jedes andere (`DRK_Reborn.CanUseOnLowestBelow`).
*Upstream:* Seit 352f77f8f (11.01.2026, ohne Grund im Commit) überspringen dort beide Zweige dieses Mitglied. Ein
Wiederbelebter steht zu Beginn des Schutzes weit unter der Schwelle: in seinem Mitschnitt vom 09.12.2026 im Median bei
21 % (49 Fenster, kleinster Wert 21 %; der größte ist nicht festgehalten), unter Schwäche. *Im Kampf:* Ein Raidwide
landet 5,5 s nach der Wiederbelebung. Mit Upstreams Filter geht die Barriere bis zum Ende des Schutzes an den Tank mit
Aggro oder an niemanden; danach erst wird der Wiederbelebte Ziel, und zwischen dem Ende und der nächsten freien
Fähigkeitslücke trifft ihn der Raidwide ohne Barriere bei 21 %. *Grundlagen:* Der Schutz endet mit seiner ersten Aktion
(Wirktext; sein Hinweis vom 10.12.2026; 129 von 208 Wiederbelebten handelten innerhalb der 5 s, Konzept 11,
„Nach der eigenen Wiederbelebung“), wann, entscheidet ein anderer Spieler – eine Annahme, kein tragender Grund. Eine
Barriere wirkt auf ihn: Im selben Mitschnitt nahmen Wiederbelebte im Fenster fremde Status an (die Minderung aus Taurochole, die Barriere
aus Göttliche Umarmung, den HoT Seraphenbelehrt), darunter also eine Barriere. The Blackest Night hält 7 s, Oblation 10 s (Tabelle unter
„Keine eigene Minderung“), beide also länger als der ganze Schutz von 5 s.
- *Optionen.* (0) Filter behalten. (a) Filter streichen: Der Wiederbelebte zählt wie jedes Mitglied, wie bei den
  Heilungen (Konzept 07, „Der Wiederbelebte gilt als ungeschützt“). (b) Ihn nur nehmen, wenn ein angekündigter Treffer
  nach dem Fenster und vor dem Ende der Barriere landet. (c) Ihn überspringen, solange der Rest des Fensters die
  Wirkdauer überdeckt – trifft nie zu (5 s gegen 7 s und 10 s), also gleich (a). (d) Ihn erst nehmen, wenn sein Schutz
  endet oder weniger als eine Fähigkeitslücke von ihm übrig ist.
- *Abwägung.* (0) Stärke: Die Barriere geht an den Tank, der sie unter Autoangriffen bricht und Dark Arts bringt.
  Schwäche: Der Wiederbelebte bei 21 % unter Schwäche bleibt bis zum Ende des Schutzes und der nächsten Fähigkeitslücke
  ohne Barriere; Bedrohung: ein Raidwide gleich nach dem Fenster tötet ihn, und ohne ihn fehlt sein Schaden für den Rest
  des Kampfes. (a) Stärke: Die Barriere überdauert das Fenster stets um mindestens 2 s, Oblation um 5 s; handelt er
  früh, schützt sie ganz. Schwäche: Handelt er nicht (79 von 208), liegen 5 der 7 s auf einem Unverwundbaren; sie deckt
  dann nur 2 s nach dem Fenster, und bis zur neuen Bereitschaft (15 s Abklingzeit) steht er ohne sie. Trifft ihn in 7 s
  nichts, bricht sie nicht – kein Dark Arts, 3000 MP und 15 s Abklingzeit ohne Wirkung, und der Tank unter der Schwelle
  bekommt sie in der Zeit nicht. Derselbe Preis gilt für jedes schwächste Mitglied, das nicht getroffen wird; die Option
  fragt für niemanden nach kommendem Schaden. (b) Fragt nur beim Wiederbelebten nach angekündigtem Schaden – eine
  Sonderregel ohne Grund, und unangekündigter Schaden (Treffer ohne Zauberleiste, BossModReborn ohne Modul) fiele
  heraus. (d) Stärke: deckt immer volle 7 s verwundbare Zeit und verschwendet keine Sekunde auf den Schutz. Schwäche:
  Handelt er früh (129 von 208), bleibt wie bei (0) die Lücke bis zur nächsten Fähigkeitslücke – in dem Moment, in dem
  er bei niedriger Gesundheit verwundbar wird.
- *Entscheidung:* (a). Sicherheit vor Schaden, gewichtet mit der Wahrscheinlichkeit: Er steht unter der Schwelle mit
  Schwäche, und das Ende des Schutzes liegt in der Hand eines anderen Spielers. Maßgeblich ist die gefährliche Lage: Er
  handelt früh und ist ab dann bei niedriger Gesundheit verwundbar – dort liegt die Barriere unter (a) schon, unter (0)
  und (d) eine Fähigkeitslücke später. Handelt er nicht, erreicht ihn die Heilung im Fenster (Konzept 07,
  „Der Wiederbelebte gilt als ungeschützt“), und am Ende des Schutzes braucht er die Barriere seltener [Schätzung: nicht
  gemessen]; dort kostet (a) 3000 MP ohne Dark Arts und die Abklingzeit. Der Optionstext
  („Use … on lowest HP party member“) nennt keine Ausnahme, und ein Einstellungstext bindet (A157). Universell: Kein
  anderer Tank und kein Heiler lässt einen Wiederbelebten beim Schild aus (Textsuche nach `Transcendent` über
  `RotationSolver/`, 10.12.2026: nur dieser Filter), nach der Änderung gilt für alle dasselbe.
- *Falsifikation.* Kein Defekt? Der Filter lässt genau den Wiederbelebten aus, und der steht nach der Messung im Median
  bei 21 %, weit unter der Schwelle 50 % (ab Werk) – er ist das Mitglied, das ihn trifft. Option falsch? Ist der Tank
  stärker gefährdet, entscheidet das Punktemaß der Option wie bei jedem Mitglied; der Tank mit Aggro hat seine eigene
  Minderung und die Heilung der Gruppe, der Wiederbelebte bei 21 % nichts. Ausgeliefert, und nichts ändert sich? Beide
  Optionen sind ab Werk aus: Wer sie nicht einschaltet, sieht keinen Unterschied. *Vorhersage:* Mit einer der beiden
  Optionen an zeigt ein ACT-Mitschnitt den Status von The Blackest Night oder Oblation (Zeile 26) auf einem Mitglied
  innerhalb von 5 s nach dessen Temporärer Unverwundbarkeit (Zeile 26, Status 418), sobald es unter der Schwelle das
  schwächste ist; bleibt das in einem Kampf mit Wiederbelebten unter der Schwelle aus, ist die Änderung unwirksam.
- *Prüfmittel:* keins eigenes. Upstream führt den Filter in seinen Zeilen weiter (`DRK_Reborn.cs`, Stand 10.12.2026,
  beide Zweige in einer Bedingung mit der Schwelle); der Fork hat sie durch `CanUseOnLowestBelow` ersetzt (A283, A971),
  jede Änderung Upstreams dort kommt im Merge als Konflikt an, dessen Auflösung dieses Konzept liest. Ein Prüfskript für
  eine Zeile ohne weiteren Leser wöge seinen Pflegeaufwand nicht auf.

### Opener und gespeicherte Stufen

Der Opener liest die Stufe nicht: Im Countdown gibt es weder Tankbuster noch Pull. Die Barriere bei −3 s steht bis +4 s
und bringt Dark Arts nur, wenn den Dunkelritter bis dahin 25 % seiner Maximalgesundheit treffen – als ziehender Tank
gegen einen Boss mit starken Auto-Angriffen ja, als zweiter Tank oder gegen schwache Auto-Angriffe nein. Dann kostet sie
3000 MP, ein Edge of Shadow im Eröffnungsfenster, und ist 15 s nicht verfügbar (The Balance, „Referenzen“).

*Kriterium (A1430, A1627):* Die Barriere fällt im Countdown nur mit eingeschalteter Haltung – ohne sie schlägt der Boss
den anderen Tank – und nicht, wenn dieser Boss zuletzt zu schwach eröffnete. Vor dem ersten Versuch sagt
nichts, wie hart er in den ersten vier Sekunden schlägt. Danach misst es jeder Versuch neu, mit und ohne Barriere: Traf
der Boss den Dunkelritter in den ersten vier Sekunden und nahm dabei weniger als 25 % samt dem
Geschluckten, bleibt sie beim nächsten Countdown aus; erreichte er 25 %, kommt sie wieder. Schlug er ihn in dieser Zeit
gar nicht – der Pull kam zu spät, oder ein anderer zog zuerst –, sagt der Versuch nichts, und es
bleibt beim vorigen Stand. Schläge seiner Begleiter zählen mit, weil auch sie die Barriere brechen. Was ein Heilerschild
kurz vor der vierten Sekunde schluckte, verbucht das Spiel erst danach; ein knapper Anteil liest sich dann als zu
schwach,
und die Barriere fehlt im nächsten Countdown einmal. Gemerkt wird je Gegner, nicht je Gebiet: Ein schwacher erster
Dungeonboss nimmt dem zweiten nichts. *Preis:* ein Versuch je Boss und Sitzung kostet eine Edge; ein Raidwide in den
ersten vier
Sekunden trifft den zweiten Tank ohne Barriere, dort wie bei jedem anderen Mitglied. *Optionen:* (0) immer: in jedem
Versuch gegen einen schwachen Boss eine Edge weniger im Eröffnungsfenster. (A) nie: verschenkt den Schutz
gegen einen Boss, der sie bricht. (B) nach einem ungebrochenen Ablauf für das Gebiet gesperrt: Ein verspäteter Pull
sperrte sie für den Rest des Abends. (C) gebaut: messen, je Boss, in beide Richtungen.
*Falsifikation:* (1) *Kein Defekt:* widerlegt durch die Quelle und die Messung: Von 18 Barrieren, denen der erste
Treffer eins bis sechs Sekunden später folgte, brachen neun. (2) *Option falsch:* wenn der Boss je Versuch
verschieden eröffnet; dann folgt sie dem jeweils letzten Versuch. (3) *Es ändert sich nichts:* ohne Countdown fällt sie dort nie.

Rotationskonfigurationen speichern Enums als
**Namen**, nicht als Ordinalzahlen (`RotationConfigBase`, `TryParseEnum`) — die Reihenfolge der Stufen ist frei, ihre
Bezeichner sind Vertrag. Ein gespeicherter Name, den das Enum nicht mehr kennt, fällt auf die Voreinstellung der
Eigenschaft zurück (Upstream 6840fe963, 7.5.8.22); eine umbenannte Stufe verliert also die Wahl des Spielers, nicht mehr
als das.

### Der MP-Haushalt: Edge und Flood of Shadow

`CheckDarkSide` gibt Edge oder Flood of Shadow frei: im Burst und gegen das Auslaufen von Darkside, solange danach die Kosten
von The Blackest Night übrig bleiben („Keep at least 3000 MP", beide Kosten aus dem Spiel, A406; erst ab Stufe 70, wo sie gelernt ist – stufensynchron darunter hielte die Reserve 3.000 MP für nichts
und ließe Darkside unter 6.000 MP auslaufen, 10 % des Schadens; ist sie nur in RSR abgeschaltet, gilt der Text der Einstellung, und der Spieler drückt sie selbst, A1855), mit Dark Arts im Burst oder
solange die Barriere noch läuft, und außerhalb des Bursts ab 8500 MP.

**8500 ist die Grenze des Überlaufs.** Ein GCD bringt höchstens 1400 MP: 600 aus Syphon Strike oder Stalwart Soul, 600 aus einem Stapel
Blood Weapon, 200 aus der natürlichen Erholung (gemessen an 5.217 eigenen Aktionen als Dunkelritter, 12. und 13.12.2026; die
Wirktexte nennen keine Zahl). Von den vollen 10.000 MP bleiben 8.600: Darunter läuft bis zum nächsten Webeplatz nichts über. Höher
darf die Schwelle also nicht liegen. Tiefer kostet sie: Jede Edge außerhalb des Bursts fehlt unter den Gruppenbuffs. Für The Blackest
Night bleiben nach der Ausgabe 5500 MP, fast zwei Barrieren. Eine Schwelle je nächstem GCD (9.800 vor einem ohne Zuwachs) nähme
höchstens 1.300 MP mehr in den Burst, 0,43 Edge je Fenster – unter einem Promille des Schadens; sie bleibt aus.

**Am Kampfbeginn gilt dieselbe Rechnung (A1358).** Die ersten vier GCDs hält die Rotation ihre Webeplätze für den Opener frei, und
nur nach Hard Slash oder Unmend ging eine Edge. Ein Pull, der mit Unleash, einem laufenden Combo-Schritt oder Quietus beginnt, bekam bis
rund 10 s keine. Jetzt gehen Edge oder Flood auch in dieser Zeit, sobald Darkside fehlt oder binnen drei GCDs endet oder die MP überlaufen;
Dark Arts und der Burst-Grund warten wie bisher auf den fünften GCD.
- *Gemessen* (12. und 13.12.2026, 35 Pulls mit mindestens zwölf eigenen Aktionen): In 19 kam die erste Edge oder Flood später als 5 s nach der ersten
  eigenen Aktion; 15 standen in den ersten 10 s länger als 5 s auf vollen MP; fünf schlugen mehr als zwei Aktionen ohne Darkside.
- *Im Kampf:* Acht Gegner, Beginn mit Unleash bei vollen MP: Eine Flood trifft im ersten Webeplatz alle, die in ihrer Linie stehen (bis 8 × 160) und legt
  Darkside, das jeden folgenden Treffer um 10 % hebt. Bisher kam sie vier GCDs später, und in der Zeit verfielen bis 1.800 MP (zwei
  Combo-Schritte zu 600, dreimal 200), 0,6 Flood oder rund 800 Potenz auf acht Gegner.
- *Fläche im ersten Webeplatz:* Die Ausgabe nach Hard Slash oder Unmend nahm immer Edge, auch vor einem Rudel, wo Flood ab drei Gegnern mehr
  bringt (480 gegen 460, bei acht 1280), und unter Stufe 74 nichts, weil es dort Edge of Shadow nicht gibt. Sie wählt jetzt wie die
  übrige Rotation.
- *Boss-Opener:* unverändert. Nach dem ersten GCD geht Edge und legt Darkside für 30 s; danach stehen höchstens 7.000 MP, bis zum
  vierten GCD kommen 600 und die Erholung dazu (zusammen höchstens 8.200), und keiner der beiden Gründe trifft zu.
- *Optionen:* (0) Nullvariante. (A) Die Sperre der ersten vier GCDs streichen: Dann fielen auch Salted Earth, Shadowbringer und Carve and Spit vor die
  Gruppenbuffs des Openers. (B) Jeden Flächen-GCD in die Liste nach Hard Slash und Unmend aufnehmen: hängt weiter an der letzten Aktion, und
  eine Herausforderung nach Unmend nimmt ihr den Anlass. (C) Gebaut: nach dem Grund der Ausgabe.
- *Falsifikation:* (1) *Kein Defekt:* Lag Darkside noch aus dem vorigen Pull (in 27 der 35 über die ganzen ersten 10 s), fehlte nur der Überlauf. (2) *Option falsch:* Flood nimmt
  einen Webeplatz, den am Pull eine Abwehr braucht; die Abwehr wird vor den Angriffsfähigkeiten gefragt, nur die Ausgabe nach Hard Slash oder
  Unmend steht wie bisher davor. (3) *Ausgeliefert, und nichts ändert sich:* wenn schon der erste GCD Hard Slash oder Unmend war und nur ein
  Gegner steht. *Messweg:* ACT, Abstand der ersten Edge oder Flood zur ersten eigenen Aktion je Pull.

### Referenzen

The Balance: Dark Knight Basic Guide, „Last Updated: 14 Aug, 2026“, „Patch Applicable: 7.5“, wörtlich gelesen am
16.12.2026.

- *Was die Regel stützt:* The Blackest Night „can be used liberally (at least once per mob pack) once unlocked";
  „in a large dungeon pull or facing down a tankbuster in a high-end raid or trial, it’s almost impossible for it not to break".
  Das stützt den Pull-Zweig im Grundsatz. Die Gegnerzahl 4 (`BlackestNightMinHostiles`) bleibt Mindestbedingung, als
  seine Vorgabe; The Balance nennt keine Zahl, nur „mob pack" und „large dungeon pull".
- *Wo die Quelle weiter geht als die Regel:* „At least once per mob pack" erfüllt der Pull-Zweig nur in Pulls, die
  länger dauern als die Folge aus Verlangsamung und Betäubung („Der Ablauf eines Pulls“); seine Vorgabe, dass die
  Barriere allein steht, geht dem vor. Im Bosskampf nennt die Quelle auch den Strom: Dark Arts vor dem Burstfenster
  „can be on auto-attacks, tankbusters, a raidwide, or anything you can", und
  „On boss auto-attacks, it should be immediately obvious as to whether or not those auto-attacks break TBN during progression (they almost always will)".
  Für die Auto-Angriffe eines Bosses hat die Barriere hier keinen Zweig: Der Pull-Zweig verlangt die Gegnerzahl, der
  Tankbuster-Zweig einen Tankbuster, der Notfall die Gesundheitsschwelle. Zum Opener:
  „In some fights, the boss’ auto-attacks are too weak to break The Blackest Night (TBN) used at -3s in the opener. In many cases, you can leave TBN out of the opener with no loss"
  („Opener und gespeicherte Stufen“).
- *Kein Zweig für die Auto-Angriffe eines Bosses (A1430).* Gemessen (27 Mitschnitte): Traf während der Barriere nichts als Auto-Angriffe, brach sie in 3 von 13 Fällen; der
  Anteil der Auto-Angriffe davor sagte den Bruch nicht voraus. In diesen Inhalten – Dungeons, Allianz-Raids, Prüfungen – kostete der Zweig meist 3000 MP. Savage und Ultimate enthalten die
  Mitschnitte nicht; dort trägt der Tankbuster-Zweig. *Preis:* Wo die Auto-Angriffe reichen, fehlt eine Barriere, die sich selbst bezahlt.
- *„Allein“ trägt auch nach der Messung:* Unter einer großen Minderung brachen 6 von 16 Barrieren, ohne eigene Minderung 32 von 49 („Keine eigene Minderung“).
- *The Balance zu Living Dead:* „an inexperienced healer may heal too much during Living Dead, preventing Walking
  Dead from activating" — dieselbe Lage, die die Living-Dead-Rückhaltung der Heiler regelt (Konzept 09, „Die Living-Dead-Rückhaltung“).
- *WrathCombo* (Commit e34e8b8, 02.12.2026, gelesen 18.12.2026; Werkzeugquelle, `DRK_ActionLogic.cs`): Außerhalb eines
  Bosskampfs legt es The Blackest Night als erste Abwehr, sobald sie bereit ist, ohne Mindestzahl an Gegnern, nicht in
  den ersten 15 s des Kampfs in Bewegung und nicht, solange schon eine Barriere aus The Blackest Night auf dem
  Dunkelritter liegt, außer Living Shadow ist in 30 s bereit. Im Bosskampf legt es sie auf einen eingehenden Tankbuster
  und, wenn der Gegner den Dunkelritter anvisiert, unter einer Gesundheitsschwelle (im Einfachmodus 25 %). RSR verlangt
  im Pull die Gegnerzahl als seine Vorgabe und hat für die Auto-Angriffe eines Bosses keinen Zweig (Punkt
  „Wo die Quelle weiter geht als die Regel“).
- *xivanalysis:* zählt die Nutzung der Abwehr, ohne Zeitpunktregel.

## Ausgeschlossen

**Am zentralen Auslöser ansetzen.** `ShouldAddDefenseSingle` verschärfen oder den Rückfall in
`IsHostileCastingTank` entfernen. Das öffnet und schließt die Verteidigungskette **aller** Tanks;
wie weit eine an einer Stelle plausible Änderung an diesem Flag reicht, steht unter „Sachstand“ (C9).

**Die Rate aus der Gesundheitshistorie** (`GetCorrectedTTK`). Sie ist netto, nach jeder Heilung; die Barriere trifft den
Schaden vor der Heilung. Gelesen wird deshalb die Schadensaufzeichnung des Effekt-Handlers (Sachstand). Einen eigenen
Ringpuffer braucht das Messen nicht, und der Einwand, der Strom der letzten Sekunden sage nichts über die nächsten
sieben, verwirft die Messung nicht (C123, A340): Den Puffer führt Upstream ohnehin, und die Gegnerzahl schließt ebenso
aus der Gegenwart auf die nächsten sieben Sekunden, nur gröber. Wo der Schluss versagt, steht unter
„Anforderungen und tragende Annahmen“.

**Eine reine MP-Schwelle.** Begrenzt, wie oft die Fähigkeit ausfällt, nicht ob sie sich lohnt. Bei
vollem Vorrat bliebe das beanstandete Verhalten unverändert.

**Eine Sperre, solange Dark Arts anliegt.** Der Auslöser stapelt nicht, die Barriere bleibt aber
wertvoll — die Sperre griffe ausgerechnet dann, wenn der Tank Schutz braucht.

**Eine Sperre gegen andere Barrieren.** Nicht nötig: The Blackest Night wird vor den Heilerschilden aufgezehrt
(„Zwei Lagen: Einschlag gegen Strom“, Heilerschilde).

**Die Staffelungsbedingung auf alle Lagen ausdehnen.** Auf den Tankbuster übertragen, würde sie die
Fähigkeit unterdrücken, während Rampart (20 s) oder Shadow Wall (15 s) laufen, obwohl der Einschlag
die angehobene Schwelle mitnimmt — eine Regel, für die Lage Strom hergeleitet, ungeprüft auf die Lage Einschlag
übertragen. Eine Regel gilt nur für die Auslöserklasse, für die sie hergeleitet wurde (dieselbe Fehlerart wie C18).

**Nullvariante des Party-Zweigs** (die Fundstelle ohne `BlackLantern` lassen): Lässt eine im Spiel beobachtete
Fehlausgabe stehen und die Option `BlackLantern` wirkungslos. Die Nullvarianten der übrigen Regeln stehen unter
„Anforderungen und tragende Annahmen“.

## Betroffene

**Endnutzer (N).** Der Party-Zweig greift nur mit `BlackLantern`, ab Werk aus; wer die Fähigkeit auf
Gruppenmitglieder legen will, schaltet die Option ein. Gewählt wird das Mitglied mit den wenigsten Punkten unter
den Mitgliedern unter `BlackLanternRatio` (Oblation ebenso unter `OblationLanternRatio`), die Schwelle zuerst (A283).
Der Selbstschutz folgt `BlackestNightUsage`.

**Autoren abgeleiteter Rotationen (R).** `TankbusterOnMe`, `HasMajorMitigation` und die
`SurveyStuns`-Überladung sind additiv; die vorhandene Signatur bleibt bestehen und delegiert.

**Upstream-Pflege (U).** Die Regeln liegen in Teildateien des Forks: beim Dunkelritter `DRK_Reborn.BlackestNight.cs`
(Pull- und Selbstschutz-Zweig) und `DRK_Reborn.TankProtection.cs` (Sperre, Abtausch auf dem Pull), beim Weißmagier
`WHM_Reborn.HitResponse.cs` (Sanctus-Sperre), allgemein `CustomRotation_OtherInfo.Universal.cs` (Betäubungslage im
Radius, `SurveyStuns`), `CustomRotation_OtherInfo.Channels.cs`, `DataCenter.TankProtection.cs` und
`DataCenter.BlackestNight.cs` (der erwartete Strom, `StreamAhead`). In Upstreams `DRK_Reborn.cs` stehen die
Optionen, die Aufrufe und die Erkennung einer laufenden Gruppenbetäubung (`GroupStunRunning`, `AreaStunBeingCastOnPack`,
`StunsAroundCaster`), die `fork_placement.json` dort noch führt (Stand 19.12.2026). Nimmt Upstream die Verdrahtung von
`BlackLantern` selbst vor, entfällt unsere Zeile im Merge folgenlos.

## Offene Punkte

Keine.
