# 10 · The Blackest Night beim Dunkelritter

**Leitfrage:** Wann ist die Barriere des Dunkelritters das richtige Mittel, und was darf ihr nicht dazwischenkommen?

Das Dokument gibt den geltenden Stand; die Prüfhistorie steht in `AUDIT_LOG.md` (A44 bis A50).

## Vorgabe des Auftraggebers

**Steht The Blackest Night, wird keine Schadensminderung gewirkt — beim Dunkelritter weder Reflexion
(Reprisal) noch Abtausch (Arm's Length), beim Weißmagier keine Betäubung durch Sanctus. Das gilt
ausschließlich für Gruppenpulls, Wall-to-Wall; in Bosskämpfen gilt die Aussage nicht.**

Der Grund liegt im Spielgeschehen und nicht in der Symmetrie der Regeln: Die Barriere zahlt ihre 3000
MP nur als Dark Arts zurück, wenn sie **vollständig** aufgezehrt wird, und aufgezehrt wird sie allein
vom eingehenden Schaden. Jede Minderung, die währenddessen läuft, drosselt genau den Strom, der die
Barriere brechen soll — Reflexion nimmt 10 % von jedem Gegner, Abtausch verlangsamt jeden physischen
Angreifer um 20 % für 15 Sekunden, eine Betäubung hält den Strom ganz an. Im Bosskampf ist das
umgekehrt: Dort kommt der Schaden als angesagter Einzeltreffer, der die Barriere ohnehin bricht, und
die Minderung wäre echter Schutz, den aufzugeben nichts einbringt.

**Heilung vor Minderung, und das ist die allgemeine Rangregel.** Wo der eingehende Schaden zu gross
wird, ist zuerst zu heilen und erst dann zu mindern — nicht umgekehrt. Fuer die Barriere ist das die
Aufloesung des scheinbaren Zielkonflikts: Der Traeger soll den Strom **abbekommen**, damit der Schild
aufgezehrt wird, und er soll ihn **ueberleben**; beides zugleich geht allein ueber die Heilung, denn
jede Minderung nimmt genau den Strom weg, der den Schild brechen soll.

Gegengeprueft und bereits erfuellt: In beiden Dispatch-Pfaden steht die Heilung vor der Verteidigung —
im Faehigkeitenpfad `HealAreaAbility` und `HealSingleAbility` vor `DefenseAreaAbility` und
`DefenseSingleAbility`, im GCD-Pfad ebenso. Sind beide Zustaende zugleich gesetzt, gewinnt die
Heilung ohne weiteres Zutun.

**Heilung ist davon ausdrücklich nicht betroffen.** Eine Barriere absorbiert Schaden, bevor er die HP
erreicht; der Gesundheitsstand des Trägers ändert nichts an ihrem Verbrauch. Weder ein HoT noch eine
direkte Heilung steht dem Aufzehren im Weg — die einzige Kopplung läuft umgekehrt, denn ein Träger,
der vorher stirbt, bekommt gar kein Dark Arts.

Umgesetzt ist das als `DRK_Reborn.HoldMitigationForBarrier()` — Sperre der beiden Reflexion-Zweige in
`DefenseAreaAbility` und `DefenseSingleAbility` sowie des Abtausch-Zweigs auf dem Pull — und auf der
Heilerseite als `WHM_Reborn.ShouldHoldHolyForBarrier()`, Option `HoldHolyForBlackestNight`,
**voreingestellt an**. Den Gruppenpull erkennen beide Seiten an derselben Gegnerzahl, die ihre eigene
Regel ohnehin verlangt, statt an einer zweiten Zahl daneben. Unberührt bleiben die zentralen
Abtausch-Zweige gegen Rückstoß: Von einer Plattform geworfen zu werden ist keine Schadensfrage.
Deshalb fällt Abtausch auf dem Pull nicht, solange BossModReborn einen Rückstoß ankündigt, der nach dem
Ende seiner Wirkung (6 s, Wirktext) und vor dem Ende seiner Abklingzeit landet (`ArmsLengthSlowsPull`, alle
Tanks, A212, A219); einen Rückstoß innerhalb der Wirkung deckt der Einsatz mit ab. Die Regel greift auch bei einem Boss
mit Adds — der Boss zählt dabei nicht mit (A236) —, und für ihren Slow verbraucht fehlte Abtausch dem Rückstoß. Ohne Modul gibt es keine
Ankündigung; der Schutz gegen Rückstoß bleibt dann reaktiv wie bisher.

## Sachstand

The Blackest Night ist keine Verteidigung wie die anderen: Sie kostet 3000 MP und zahlt sie nur
zurück, wenn ihre Barriere **vollständig** aufgezehrt wird. Deshalb trägt sie in `DRK_Reborn.cs` eigene
Bedingungen statt eines Platzes in der Prioritätsliste wie Rampart oder Reprisal:

1. **Der Party-Zweig fragt seine Option ab.** `BlackLantern` steuert, ob die Fähigkeit auf das
   Party-Mitglied mit den niedrigsten HP geht; vorher wurde sie nie gelesen (Defektbehebung).
2. **Der Selbstschutz-Zweig hat eine Zeitpunktwahl** (`BlackestNightUsage`) mit drei
   Stufen. Voreinstellung ist die engste mit Notfall, `TankbusterHeavyPullOrLowHealth` (seine Regel für
   Voreinstellungen, 29.09.2026: der im Kampf sinnvollere Wert).
3. **Zwei Prüfgrößen liegen zentral** in `CustomRotation_OtherInfo`: `TankbusterOnMe` und
   `HasMajorMitigation`; `SurveyStuns` hat eine Überladung mit der Trefferzahl.
4. **Die Gegenrichtung steht beim Weißmagier** (`WHM_Reborn.ShouldHoldHolyForBarrier()`, Option
   `HoldHolyForBlackestNight`): Sanctus wartet, solange ein Tank die Barriere trägt. Ohne diese
   Seite behandelt die Betäubungsbedingung nur den Fall, dass der Heiler zuerst da war.

**Ihre Größe ist zugleich der Maßstab für alle anderen.** The Blackest Night ist die einzige Barriere
im Baum, die ihre Deckung im eigenen Wirktext als Anteil nennt — „absorbs damage totaling 25 % of
target's maximum HP" (`ActionId.resx`, Aktion 7393). Dieser Wert ist seit A108 die Obergrenze der
Flächenbewertung: Ein Treffer ab 25 % der Maximalgesundheit gilt als groß, unabhängig vom Zustand der
Gruppe. Und er ist der erste belegte Eintrag für die Wahl des Mittels nach Treffergröße
(`08-mitigation-synergy.md`, „Die Antwort auf einen eingehenden Treffer") — eine Barriere dieser
Größe ist die passende Antwort auf einen Treffer dieser Größe, nicht auf jeden.

| Stufe | Bedingung |
|---|---|
| `WheneverDefensesOpen` | keine zusätzliche Bedingung — Verhalten wie bisher |
| `TankbusterOrHeavyPull` | `TankbusterOnMe` **oder** der gestaffelte Pull |
| `TankbusterHeavyPullOrLowHealth` (Voreinstellung) | zusätzlich Gesundheit ≤ `BlackestNightHealthRatio` (Vorgabe 60 %) |

Der **gestaffelte Pull** verlangt sechs Dinge gleichzeitig:

| Bedingung | Grund |
|---|---|
| `NumberOfHostilesInRange >= BlackestNightMinHostiles` (Vorgabe 4) | erst ab genug Gegnern kann der Schadensstrom die Verbrauchsrate erreichen |
| `!HasMajorMitigation` | eine große Minderung senkt den Strom unter diese Rate |
| `!GroupStunRunning()` | eine Gruppenbetäubung hält den Strom ganz an |
| `!PackSlowed()` | eine verlangsamte Gruppe verdünnt ihn für die Dauer des Debuffs |
| Reprisal ist erledigt | die kostenlose Gruppenminderung gehört zuerst gewirkt |
| der Schaden der letzten 7 s erreicht 25 % der Maximalgesundheit (`StreamWouldBreakBarrier`, A340) | gemessen, was die Barriere hätte aufzehren müssen; Option „In a pull, use The Blackest Night only once the damage you take would break it", ab Werk an |

**Die letzte Bedingung misst, was die Gegnerzahl nur annimmt** (A340). Ob vier Gegner 25 % in 7 s erreichen, hängt an
ihrer Stärke, an Stufe und Synchronisation; niemand prüfte es. Gelesen wird die Schadensaufzeichnung des
Effekt-Handlers (`DataCenter.DamageTakenWithin`, über `AddDamageRec`, Upstream seit 2023): der Anteil der
Maximalgesundheit, den gegnerische Aktionen in der Wirkdauer der Barriere nahmen, nach der Minderung, die stand –
genau das, was die Barriere getroffen hätte. Beide Zahlen kommen aus dem Wirktext. Der Preis: Am Pullbeginn, solange
der Strom noch anläuft, wartet die Barriere einige Sekunden – sie wartet dort ohnehin auf Reflexion und Abtausch –, und
der Notfall bei niedriger Gesundheit wartet auf nichts. `DefenseTrace.log` schreibt je eigener Barriere, ob sie brach
(„broke (Dark Arts)") oder auslief, mit dem Strom davor und der Gegnerzahl.

Beim Tankbuster gilt **keine** davon, und der Notfallzweig bei niedriger Gesundheit wartet ebenfalls
auf nichts. Der zentrale Auslöser `AutoStatus.DefenseSingle` bleibt unangetastet; er bedient alle
Tanks und ihre gesamte Verteidigungskette, und ein Eingriff dort hat den Wirkungsbereich, den
`AUDIT_LOG` C9 bereits einmal als Fehlgriff belegt hat.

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

**Beim Tankbuster kommt der Schaden als ein Paket, und Stapeln ist richtig.** Bei einer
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

Ein Tankbuster liegt regelmäßig darüber — *als Inferenz gekennzeichnet*, eine belastbare Quelle für
Busterschaden in Prozent der Tankgesundheit liegt hier nicht vor. Belegt ist die Struktur: Ein
einzelnes Paket nimmt die angehobene Schwelle mit. Gleichzeitige Minderung kostet den Auslöser also
nicht, und sie zu meiden hieße, Überleben gegen 600 Potenz zu tauschen.

**Im Wall-to-Wall kommt der Schaden als Strom, und Staffeln ist richtig.** Zwei Minderungen
gleichzeitig decken dieselben Sekunden doppelt ab und lassen den Rest ungedeckt; nacheinander gelegt
decken sie die doppelte Zeit. Für die Barriere kommt hinzu, dass eine parallele große Minderung den
Strom unter die Verbrauchsrate drückt — aus 3,6 % pro Sekunde werden 5,1 % unter Shadow Wall und
6,0 % unter Shadowed Vigil.

Andere **Barrieren** sind in beiden Lagen kein Hindernis: Die Verbrauchsreihenfolge des Spiels führt
The Blackest Night auf Rang 3, Eukrasian Diagnosis auf 4 und Divine Benison auf 12 (A36,
Spielerdokumentation). Ein Heilerschild wird nach der eigenen Barriere aufgezehrt.

### Die sechs Bedingungen des Pull-Zweigs

**Genug Gegner.** Die Schwelle steht als eigene Rotationsoption, nicht als Ableitung der
Mitigations-Sustain-Zahl: Dort geht es um die Aufrechterhaltung eines Debuffs, hier um eine
Verbrauchsrate. Was die Zahl leisten kann, ist, die Fähigkeit aus Lagen herauszuhalten, in denen
sicher zu wenig Schaden kommt — zwei Gegner erreichen 3,6 % pro Sekunde nur, wenn jeder 1,8 %
beiträgt, was für gewöhnlichen Trash unplausibel ist. Was sie **nicht** leisten kann, ist eine
Garantie: Dafür müsste der Schaden je Gegner bekannt sein, und der hängt an Inhalt, Stufe und
Gegnertyp. Die Vorgabe 4 entspricht rund 0,9 % je Gegner und Sekunde und ist eine Annahme. Die Garantie
liefert seit A340 die Messung (sechste Bedingung, Sachstand); die Zahl bleibt als seine Untergrenze.

**Keine große Minderung.** In der harten Fassung — keine andere Verteidigung darf laufen — ist die
Forderung nicht erfüllbar. Die Dauern summieren sich, jede Fähigkeit nur einmal gewirkt:

| Fähigkeit | Dauer | Minderung |
|---|---|---|
| Reprisal | 10 s, ab Stufe 98 15 s | −10 % (auf den Gegnern), von der Stufe unabhängig |
| Oblation | 2 × 10 s | −10 % |
| Dark Mind | 10 s | −10 % / −20 % |
| Dark Missionary | 15 s | −5 % / −10 % |
| Rampart | 20 s | −20 % |
| Shadow Wall / Shadowed Vigil | 15 s | −30 % / −40 % |

Zusammen **95 Sekunden** — mehr, als ein Wall-to-Wall-Pull dauert. Sperrte jede davon die Barriere,
käme sie nie. Die Grenze verläuft deshalb bei der Wirkungsstärke: Die schwachen (10 bis 15 %) heben
die nötige Rate um ein Neuntel bis ein Sechstel, die starken (ab 20 %) um ein Viertel bis zwei
Drittel.
`StatusHelper.RampartStatus` führt genau die starken, und dieselbe Liste tragen Shadow Wall und
Shadowed Vigil bereits als `StatusProvide` (`ModifyShadowWallPvE`, `ModifyShadowedVigilPvE` in `DarkKnightRotation`) — die Staffelung
ist im Projekt etabliert, The Blackest Night stand nur außerhalb. Über `StatusProvide` kann sie
diese Staffelung nicht ausdrücken, weil ihr eigener Status eine Barriere ist und kein
Minderungsstatus; deshalb steht die Prüfung in der Rotation.

Oblation bleibt zusätzlich aus einem zweiten Grund außen vor: Sie steht im selben Pfad **vor** der
Barriere, die sonst hinter ihrer eigenen Vorgängerin hängen bliebe.

**Keine Gruppenbetäubung.** Eine Betäubung ist der Grenzfall der Minderung: Für ihre Dauer kommt
nicht weniger Schaden, sondern gar keiner. Sanctus (Holy), ab Stufe 82 Sanctga (Holy III), hält alles im
Umkreis von acht Yalm 4 Sekunden lang an (`ActionId.resx` 139, 25860). Der Weißmagier kann das im
Trash absichtlich aufrechterhalten: `WHM_Reborn.ShouldStretchHolyStun` streckt die Betäubung, solange sie
den nächsten Sanctus überdauert — **hinter einer Option, seit 29.09.2026 Standard an** (Konzept 08). Erst wenn
die Gegner immun sind, läuft der Strom wieder; das zeigt das Spiel nicht als Status, `StunWatch` liest es aus
dem Kampf (A272).

Wer betäuben kann, entscheidet über die Reichweite der Regel:

| Rolle | Aktion | Wirkung | Dauer |
|---|---|---|---|
| Heiler | Sanctus, Sanctga — **nur Weißmagier** | Fläche, 8 Yalm | 4 s |
| Tank | Schildhieb — nur Paladin | Einzelziel | 6 s |
| Tank | **Tiefschlag — alle Tanks, auch der Dunkelritter** | Einzelziel | 5 s |
| Nahkampf | Stolperfalle | Einzelziel | 3 s |
| Occult Crescent | Occult Falcon, Mineuchi, Variant Ultimatum | Fläche / Einzelziel | 4–6 s |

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

**Über die Lücke zwischen zwei Sanctus trägt der Halt, solange die nächste Betäubung sichtbar kommt**
(A215), und nur solange die Gegner noch betäubbar sind. Zwei Fälle, beide aus dem Spielzustand gelesen:

- **Ein Mitspieler wirkt gerade eine Flächenbetäubung um sich** (A560: eine Aktion mit Wirkzeit und Wirkradius, nicht
  auf einen Punkt gezielt, deren Wirktext „Stun Duration" nennt – heute Sanctus und Sanctga), und das Rudel steht in
  deren Radius um ihn (Radius aus den Aktionsdaten, dieselbe Anteilsregel wie bei der Betäubung selbst: mindestens zwei
  und mindestens die Hälfte der Gegner in Reichweite). Dann landet die nächste Betäubung mit dem Ende des Wirkens. Sanctus und ab
  Stufe 82 Sanctga (Holy III) wirken 1,5 s, Wiederaufnahme 2,5 s, Radius 8 y, Betäubung 4 s (deutscher und
  englischer Job-Guide, abgerufen 29.09.2026).
- **Höchstens einen globalen Cooldown nach dem Ende der Betäubung** — die Zeit, die der Weißmagier braucht,
  um mit seinem nächsten GCD das nächste Sanctus zu beginnen. Beginnt er es, trägt der erste Fall weiter.

Beginnt in dieser Frist kein Sanctus, ist die Kette zu Ende oder unterbrochen, und die Barriere ist frei.
Mit der Immunität endet der Halt von selbst — „zurückhalten, bis die Betäubungen nicht mehr wirken" braucht
keinen eigenen Zähler. Immun heißt, was der Kampf zeigt (`StunWatch`, A272): Das Spiel führt die Abnahme
nach jeder Anwendung nicht als Status.

**Durchgerechnet** (GCD 2,5 s; die abnehmende Betäubungsdauer 4 s, 2 s, 1 s, dann Immunität: Die Halbierung
bestätigt The Balance, die 45 s Immunität nennt es nicht, Konzept 08):

| Lage | Lücke zwischen zwei Betäubungen | Getragen durch |
|---|---|---|
| Weißmagier wirkt Sanctus in Folge | höchstens rund 1,5 s | die GCD-Frist |
| Weißmagier streckt die Betäubung (`StretchHolyStun`): Sanctus erst nach ihrem Ende | bis zu einem GCD Entscheidung, dann 1,5 s Wirken | GCD-Frist, dann das sichtbare Wirken |
| Weißmagier hört auf (Heilung, Wiederbelebung, Tod) | — | Freigabe nach höchstens einem GCD |

**Ausgeschlossen, mit Grund:**
- *Eine feste Frist* (bis 29.09.2026 drei Sekunden): zu lang, wo die Kette endet, zu kurz, wo der Weißmagier
  streckt; eine feste Zahl ohne Ableitung.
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

**Reprisal zuerst.** Der Pfad gibt je Gelegenheit **eine** Aktion zurück und arbeitet von oben nach
unten (Einzelpfad, Stand 02.10.2026): große Minderung und Rampart für einen vorhergesagten Tankbuster (A241, A243) ·
Oblation · Abtausch im Pull · The Blackest Night · Dark Mind · Shadowed Vigil/Shadow Wall · Rampart · Reprisal;
Reprisal steht auch im Flächenpfad. Bei 15 Sekunden
Abklingzeit gewinnt die Barriere fast jede Gelegenheit, und die Rollenaktion landet erst, wenn jene
zufällig nicht verfügbar ist. Für einen Pull ist das die verkehrte Rangfolge:

| | Reprisal | The Blackest Night |
|---|---|---|
| Kosten | nur Abklingzeit | 3000 MP |
| Wirkung | −10 % Schaden aller Gegner | Barriere über 25 % der maximalen Gesundheit |
| Reichweite | ganze Gruppe | ein Charakter |
| Dauer | 15 s | 7 s |

Gegen einen Tankbuster ist die Rangfolge gleichgültig, weil dort eine einzelne Gelegenheit
entscheidet — deshalb gilt auch diese Bedingung nur im Pull-Zweig.

**Keine verlangsamte Gruppe.** Verlangsamung ist nicht bloß ein Zauberer-Debuff: Ihr Wirktext nennt
neben Wirk- und Wiederholzeit ausdrücklich die **Verzögerung der Automatikangriffe**, und Trash-Gegner
liefern den Großteil ihres Schadens genau darüber. Eine verlangsamte Gruppe verdünnt den Strom
deshalb etwa um die Stärke des Debuffs — Abtausch (Arm’s Length) legt Verlangsamung +20 % auf jeden physischen
Angreifer für 15 s, dieselbe Größenordnung wie Rampart und damit jenseits der Linie, ab der die
Barriere in sieben Sekunden nicht mehr aufgezehrt wird.

Dieselbe Anteilsregel wie bei der Betäubung, aus demselben Grund: ein verlangsamter Gegner von acht
sagt über den Strom nichts. Der Unterschied liegt im Zeitverlauf — eine Betäubung hält den Strom an
und läuft in Sekunden aus, eine Verlangsamung verdünnt ihn fünfzehn Sekunden lang. Ein Nachlauffenster
hat diese Bedingung deshalb nicht; sie endet mit dem Debuff.

*Herkunft des Befunds:* Rückfrage des Auftraggebers, ob die Regel die anhaltende Verlangsamung
mitprüft. Sie tat es nicht — und die Erhebung dahinter (`scan16.py`) zeigt, dass die
Verlangsamungswirkung im gesamten Baum an keiner Stelle gelesen wurde, obwohl jeder Tank sie über
eine Rollenaktion mitbringt.

### Warum die Bedingungen zusammenpassen

Sie sind keine unabhängigen Filter, sondern beschreiben denselben Zeitpunkt. Während des
Einsammelns läuft der Dunkelritter, die Gegner folgen verstreut, und nur ein Teil steht in
Schlagreichweite: wenig Gegner, schwacher Strom — die Gegnerzahl hält die Barriere heraus. Am
**Ende** des Pulls steht alles beieinander, die Zahl ist am höchsten und der Strom am stärksten, und
genau dann hat der Dunkelritter seine großen Minderungen typischerweise noch nicht gezogen, weil
zuvor kaum etwas auf ihn einschlug. Die Betäubungsphase fällt oft mit diesem Moment zusammen, weil
der Heiler zu betäuben beginnt, sobald die Gruppe steht; sie ist deshalb — zusammen mit der
Verlangsamung — eine der beiden Bedingungen, die **aufschieben statt auszuschließen**.

### Die Gegenrichtung: der Weißmagier hält Sanctus zurück

Die Betäubungsbedingung behandelt die Kollision nur von einer Seite. Trifft der Dunkelritter zuerst,
läuft die Barriere, und der Heiler unterbricht den Schadensstrom, gegen den sie aufgezehrt werden
müsste. Deshalb steht in `WHM_Reborn` die Gegenbedingung: `ShouldHoldHolyForBarrier()` hält Sanctus
zurück, solange ein Gruppenmitglied in Tankrolle The Blackest Night trägt
(`StatusHelper.FullAbsorbRewardStatus`).

**Eine dritte Bedingung steht daneben und misst breiter.**
`ShouldHoldHolyWhilePackSlowed` hält Sanctus zurück, solange mehr als die Hälfte der Gegner im Wirkradius
verlangsamt ist und mindestens `HoldHolyMinSlowedHostiles` (Vorgabe 3) den Slow tragen — gleich durch wen, nicht nur
durch die Barriere (Konzept 08, „Die Aussetzbedingung ist ein Anteil, mit Schranke“). Sie ist der dritte Zeitpunkt der Regel aus Konzept 08 und der Grund, warum die
Verlangsamung hier in beide Richtungen wirkt: Sie hält die Barriere des Dunkelritters zurück
(`PackSlowed`) **und** den Sanctus des Weißmagiers. Wie die beiden Nachbarbedingungen (`StretchHolyStun`,
`HoldHolyForBlackestNight`) steht sie ab Werk an; bei ihr kommt hinzu, dass sie eine Anweisung des Auftraggebers mit
einer Beobachtung aus dem Spiel dahinter ist (Stand 16.11.2026).

**Das ist kein Warten aufeinander.** Jede Seite wartet nur, während der Zustand der anderen aktiv
ist, und beide Zustände laufen von selbst ab — die Betäubung nach vier Sekunden, die Barriere nach
sieben. Ein Zustand, in dem beide warten, ist nicht erreichbar; sind beide frei, handeln beide. Was
die zweite Regel herstellt, ist Nachrang für den, der später kommt.

**Und der Gruppenschutz spricht nicht dagegen.** Im Wall-to-Wall liegt die Aggro beim Tank, der
Schaden also auch, und derselbe Tank trägt die Barriere. Die Betäubung verhindert dort genau den
Schaden, den die Barriere aufgefangen hätte — statt doppelten Schutzes entsteht doppelte
Verschwendung: die Barriere samt Dark Arts verfällt, und das Betäubungsbudget von rund sieben
Sekunden bis zur Immunität ist verbraucht.

Zwei Grenzen halten die Kosten klein, und die Kosten sind real — Sanctus ist der einzige
Flächenzauber dieses Jobs, ein zurückgehaltener GCD fällt auf Einzelzielschaden zurück:

| Grenze | Wirkung |
|---|---|
| nur solange die Betäubung noch landen könnte (`headroom`) | mit der Betäubungsimmunität endet die Rückhaltung für den Rest des Pulls |
| nur solange die Barriere die Wirkzeit überdauert (`WillStatusEnd` gegen `Info.CastTime`) | eine auslaufende Barriere ist kein Wartegrund |

Die Regel steht hinter `HoldHolyForBlackestNight`, ab Werk an (seine Regel für Voreinstellungen, 29.09.2026). `StatusHelper.FullAbsorbRewardStatus`
führt nur The Blackest Night: Jede andere Barriere ist reiner Schutz, bei dem ein unverbrauchter Rest
ein gutes Ergebnis ist — nur hier ist der vollständige Verbrauch die Bedingung einer Belohnung.

### Warum Party-Zweig und Selbstschutz eigene Bedingungen brauchen

Drei Stellen wirken die Fähigkeit; zwei davon trugen ohne diese Regeln keine eigene Bedingung:

| Weg | Fundstelle | ohne eigene Bedingung |
|---|---|---|
| Opener | `CountDownAction` | `remainTime <= 3f` im Countdown — Dark Arts steht zum Kampfbeginn bereit; unverändert |
| Party-Schild | Einzelabwehr, Party-Zweig | Ziel unter `BlackLanternRatio`, **ohne** `BlackLantern` zu prüfen |
| Selbstschutz | Einzelabwehr | **keine** eigene Bedingung, zweite Priorität nach Oblation |

Beim Party-Zweig ist die Absicht dreifach belegt: Der Optionstext verspricht Schaltbarkeit, die
Oblation-Nachbarzeile prüft ihr Gegenstück `OblationLantern`. Verschärfend blendet die Oberfläche den Schwellwert aus, solange der
Schalter aus ist (`Parent = nameof(BlackLantern)`) — die einzige Stellschraube des laufenden
Zweigs war unsichtbar.

Der Selbstschutz-Zweig öffnet mit `AutoStatus.DefenseSingle`, und dessen Tank-Zweig
(`StateUpdater.ShouldAddDefenseSingle`) genügt schon eine dieser Lagen: zwei Gegner in Nahreichweite, die den
Spieler anvisieren — die begleitende Gesundheitsbedingung steht per Vorgabe auf 100 %
(`Configs._healthForAutoDefense`) und schränkt nichts ein —, oder ein einziges `IsHostileCastingToTank`, das über
den Rückfall „castet auf sein eigenes Ziel" (`DataCenter.IsHostileCastingArea`) jeden nicht unterbrechbaren
Trash-Cast trifft, oder `BMRTankbusterImminent`. Für Rampart und Reprisal ist dieser Auslöser
unbedenklich; The Blackest Night ist die einzige Aktion des Pfades mit Ressourcenkosten und
Verbrauchsbedingung.

`TankbusterOnMe` stützt sich deshalb auf `IsHostileCastingTankBusterAtMe` und
`BMRTankbusterImminent`, nicht auf `IsHostileCastingToTank` — dieselbe Unterscheidung, die C10 für
diese beiden Größen herausgearbeitet hat.

### Referenzen

Stand 02.10.2026.

- *The Balance, Dark Knight Basic Guide:* The Blackest Night „can be used liberally (at least once per mob pack)";
  „in a large dungeon pull or facing down a tankbuster … it's almost impossible for it not to break". Das stützt den
  Pull-Zweig im Grundsatz. Seine sechs Bedingungen verzögern die Barriere im Pull, verhindern sie aber nicht: Sie
  kommt, sobald Reflexion und Abtausch liegen, keine große Minderung läuft und der gemessene Strom sie aufgezehrt
  hätte. Die Gegnerzahl 4 (`BlackestNightMinHostiles`) bleibt Mindestbedingung, als seine Einstellung; The Balance
  nennt keine Zahl, nur „mob pack" und „large pull".
  Seine Vorgabe (keine Minderung, solange die Barriere steht) bleibt davon unberührt.
- *The Balance zu Living Dead:* „an inexperienced healer may heal too much during Living Dead, preventing Walking
  Dead from activating" — dieselbe Lage, die die Living-Dead-Rückhaltung der Heiler regelt (Konzept 09).
- *WrathCombo:* Die Fallarbeit für die Barriere steht in Konzept 15.
- *xivanalysis:* zählt die Nutzung der Abwehr, ohne Zeitpunktregel.

## Ausgeschlossen

**Am zentralen Auslöser ansetzen.** `ShouldAddDefenseSingle` verschärfen oder den Rückfall in
`IsHostileCastingTank` entfernen. Das öffnet und schließt die Verteidigungskette **aller** Tanks;
C9 belegt, wie weit eine an einer Stelle plausible Änderung an diesem Flag reicht.

**Die Rate aus der Gesundheitshistorie** (`GetCorrectedTTK`). Sie ist netto, nach jeder Heilung; die Barriere
trifft den Schaden vor der Heilung. Gelesen wird deshalb die Schadensaufzeichnung des Effekt-Handlers (Sachstand). Einen
eigenen Ringpuffer braucht das Messen nicht, und der Einwand, der Strom der letzten Sekunden sage nichts über die
nächsten sieben, trägt nicht (C123, A340): Den Puffer führt Upstream ohnehin, und die Gegnerzahl schließt ebenso aus der Gegenwart auf
die nächsten sieben Sekunden, nur gröber.

**Eine reine MP-Schwelle.** Begrenzt, wie oft die Fähigkeit ausfällt, nicht ob sie sich lohnt. Bei
vollem Vorrat bliebe das beanstandete Verhalten unverändert.

**Eine Sperre, solange Dark Arts anliegt.** Der Auslöser stapelt nicht, die Barriere bleibt aber
wertvoll — die Sperre griffe ausgerechnet dann, wenn der Tank Schutz braucht.

**Eine Sperre gegen andere Barrieren.** Nicht nötig: The Blackest Night wird vor den Heilerschilden
aufgezehrt (A36).

**Die Staffelungsbedingung auf alle Lagen ausdehnen.** Auf den Tankbuster übertragen, würde sie die
Fähigkeit unterdrücken, während Rampart (20 s) oder Shadow Wall (15 s) laufen, obwohl der Einschlag
die angehobene Schwelle mitnimmt — C18 in neuer Gestalt.

**Die Reihenfolge im Pfad selbst umstellen**, statt Reprisal über eine Bedingung vorzuziehen. Nicht nötig:
Die Bedingung steht seit A227 in der Voreinstellung (`TankbusterHeavyPullOrLowHealth`), im Pull geht Reprisal
also schon vor der Barriere. Gegen einen Tankbuster ist die Reihenfolge gleichgültig, unter niedriger
Gesundheit soll die Barriere sofort stehen; nur die Stufe „wie bisher" behält die alte Rangfolge, und die
wählt, wer sie einstellt (A283).

**Nullvariante.** Lässt eine im Spiel beobachtete Fehlausgabe stehen und die Option `BlackLantern`
wirkungslos.

## Betroffene

**Endnutzer (N).** Der Party-Zweig greift nur mit `BlackLantern`, ab Werk aus; wer die Fähigkeit auf
Gruppenmitglieder legen will, schaltet die Option ein. Gewählt wird das Mitglied mit den wenigsten Punkten unter
den Mitgliedern unter `BlackLanternRatio` (Oblation ebenso unter `OblationLanternRatio`), die Schwelle zuerst (A283:
Kam die Wahl zuerst und stand das gewählte Mitglied über der Schwelle, ging die Barriere an niemanden). Der Selbstschutz folgt `BlackestNightUsage`.

**Der Wiederbelebte** (A1044). *Fehler:* Seit Upstream 352f77f8f (11.01.2026, ohne Grund im Commit) überspringen
beide Zweige ein Mitglied unter Temporärer Unverwundbarkeit (Status 418, 5 s). Ein Wiederbelebter steht dabei fast
immer unter der Schwelle: In seinem Mitschnitt vom 09.12.2026 stand er beim Beginn des Schutzes im Median bei 21 %
(49 Fenster, kleinster Wert 21 %), unter Schwäche. *Im Kampf:* Ein Raidwide landet 5,5 s nach der Wiederbelebung.
Bisher geht die Barriere bis zum Ende des Schutzes an den Tank mit Aggro oder an niemanden; danach erst wird der
Wiederbelebte Ziel, und zwischen dem Ende und der nächsten freien Fähigkeitslücke trifft ihn der Raidwide ohne
Barriere bei 21 %. *Grundlagen:* Der Schutz endet mit seiner ersten Aktion (Wirktext; sein Hinweis vom 10.12.2026;
129 von 208 Wiederbelebten handelten vorher, Konzept 11), wann, entscheidet ein anderer Spieler – eine Annahme, kein
tragender Grund. Eine Barriere wirkt auf ihn: Im selben Mitschnitt nahmen Wiederbelebte im Fenster fremde Barrieren an
(Taurochole, Barriere aus Göttliche Umarmung, Seraphenbelehrt), die Status kamen an. The Blackest Night hält 7 s,
Oblation 10 s (Tabellen oben), beide also länger als der ganze Schutz von 5 s.
- *Optionen.* (0) Filter behalten. (a) Filter streichen: Der Wiederbelebte zählt wie jedes Mitglied, wie bei den
  Heilungen seit A1039 (Konzept 07, „Der Wiederbelebte gilt als ungeschützt“). (b) Ihn nur nehmen, wenn ein
  angekündigter Treffer nach dem Fenster und vor dem Ende der Barriere landet. (c) Ihn überspringen, solange der Rest
  des Fensters die Wirkdauer überdeckt – trifft nie zu (5 s gegen 7 s und 10 s), also gleich (a).
- *Abwägung.* (0) Stärke: Die Barriere geht an den Tank, der sie unter Autoangriffen bricht und Dark Arts bringt.
  Schwäche: Der Wiederbelebte bei 21 % unter Schwäche bleibt bis zum Ende des Schutzes und der nächsten Fähigkeitslücke
  ohne Barriere; Bedrohung: ein Raidwide gleich nach dem Fenster tötet ihn, und ohne ihn fehlt sein Schaden für den
  Rest des Kampfes. (a) Stärke: Die Barriere überdauert das Fenster stets um mindestens 2 s, Oblation um 5 s; handelt er
  früh, schützt sie ganz. Schwäche: Trifft ihn in 7 s nichts, bricht sie nicht – kein Dark Arts, 3000 MP und 15 s
  Abklingzeit ohne Wirkung, und der Tank unter der Schwelle bekommt sie in der Zeit nicht. Derselbe Preis gilt für jedes
  schwächste Mitglied, das nicht getroffen wird; die Option fragt für niemanden nach kommendem Schaden. (b) Fragt nur
  beim Wiederbelebten nach angekündigtem Schaden – eine Sonderregel ohne Grund, und unangekündigter Schaden (Treffer ohne
  Zauberleiste, BossModReborn ohne Modul) fiele heraus.
- *Entscheidung:* (a). Sicherheit vor Schaden, gewichtet mit der Wahrscheinlichkeit: Er steht unter der Schwelle mit
  Schwäche, und das Ende des Schutzes liegt in der Hand eines anderen Spielers. Der Optionstext („Use … on lowest HP
  party member“) nennt keine Ausnahme (A157). Universell: Kein anderer Tank und kein Heiler lässt einen Wiederbelebten
  beim Schild aus (Textsuche nach `Transcendent` über `RotationSolver/`, nur dieser Filter), nach der Änderung gilt für
  alle dasselbe.
- *Falsifikation.* Kein Defekt? Der Filter lässt genau den Wiederbelebten aus, und der steht nach der Messung immer
  unter der Schwelle 50 % (ab Werk) – er ist das Mitglied, das ihn trifft. Option falsch? Ist der Tank stärker gefährdet,
  entscheidet das Punktemaß der Option wie bei jedem Mitglied; der Tank mit Aggro hat seine eigene Minderung und die
  Heilung der Gruppe, der Wiederbelebte bei 21 % nichts. Ausgeliefert, und nichts ändert sich? Beide Optionen sind ab
  Werk aus: Wer sie nicht einschaltet, sieht keinen Unterschied. Mit ihnen geht die Barriere im Fenster an den
  Wiederbelebten; die Abklingzeit und das Ziel zeigt das Spiel.
- *Prüfmittel:* keins eigenes. Upstream führt den Filter in seinen Zeilen weiter (`DRK_Reborn.cs`, Stand
  10.12.2026, beide Zweige in einer Bedingung mit der Schwelle); der Fork hat sie durch `CanUseOnLowestBelow` ersetzt
  (A283, A971), jede Änderung Upstreams dort kommt im Merge als Konflikt an, dessen Auflösung dieses Konzept liest. Ein
  Prüfskript für eine Zeile ohne weiteren Leser wöge seinen Pflegeaufwand nicht auf.

**Autoren abgeleiteter Rotationen (R).** `TankbusterOnMe`, `HasMajorMitigation` und die
`SurveyStuns`-Überladung sind additiv; die vorhandene Signatur bleibt bestehen und delegiert.

**Upstream-Pflege (U).** Die Regeln liegen in Teildateien des Forks (`DRK_Reborn.BlackestNight.cs`,
`DRK_Reborn.TankProtection.cs`, `CustomRotation_OtherInfo.Channels.cs`, `DataCenter.TankProtection.cs`); in Upstreams
`DRK_Reborn.cs` stehen die Optionen und die Aufrufe (Stand 16.11.2026).
Nimmt Upstream die Verdrahtung von `BlackLantern` selbst vor, entfällt unsere Zeile im Merge
folgenlos.

**Randbedingungen.** Der Opener bleibt außen vor: Im Countdown gibt es weder Tankbuster noch Pull,
eine engere Stufe würde dort nur Dark Arts für die Eröffnung kosten. Rotationskonfigurationen
speichern Enums als **Namen**, nicht als Ordinalzahlen (`RotationConfigBase.cs:216`, `TryParseEnum`) — die
Reihenfolge der Stufen ist frei, ihre Bezeichner sind Vertrag. Ein gespeicherter Name, den das Enum nicht mehr kennt,
fällt auf die Voreinstellung der Eigenschaft zurück, seit Upstream 7.5.8.22 (6840fe963) nicht mehr auf das erste
Element; eine umbenannte Stufe verliert also die Wahl des Spielers, nicht mehr als das. Den MP-Haushalt führt
`CheckDarkSide`: Edge gibt MP oberhalb von 8500 frei; im Burst und gegen das Auslaufen von Darkside nur, solange danach
die Kosten von The Blackest Night übrig bleiben („Keep at least 3000 MP", beide Kosten aus dem Spiel, A406), mit Dark
Arts immer. Den Fall „Dark Arts liegt an, während die Barriere noch läuft" behandelt es selbst.

**Was die Messung trägt.** Ob der Strom die Verbrauchsrate erreicht, misst die Regel selbst (`StreamWouldBreakBarrier`,
oben, A340), statt es an der Gegnerzahl anzunehmen; ob die Barriere dann brach, schreibt `DefenseTrace.log` je
Barriere. Voreinstellung ist die engste Stufe mit Notfall, weil sie im Kampf die sinnvollere ist (seine Regel,
29.09.2026): Sie behält die 3000 MP für Treffer, die die Barriere füllen, und der Notfall unter der Gesundheitsschwelle
bleibt. Ob die engeren Stufen insgesamt besser abschneiden, zeigt erst der Vergleich der Spurzeilen über mehrere Pulls
(unbelegt).

## Offene Punkte

Sie stehen in `TODO.md` und sind dort unter der Überschrift des Eintrags mit **Konzept:** auf dieses
Dokument gekennzeichnet — an **einer** Stelle statt in zweien, damit keine Kopie altert.
`.github/scripts/audit/check_concept_links.py` listet sie je Konzept und nennt zugleich, wie viele
Einträge überhaupt keinem Konzept zugeordnet sind.
