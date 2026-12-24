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

### Beastmaster: das Warten auf das heilende Horn ruft ein anderes · N
Ist kein Begleiter da und das heilende oder schützende Horn binnen eines GCD zurück, ruft RSR trotzdem ein anderes und schickt
dessen Begleiter gleich wieder fort. Ort: `SituationalHorn`, `CallNextHorn`. Nächster Schritt: „warten“ von „keine Wahl“
trennen. Konzept 01.

### Beastmaster: Scheidender Schlag verwirft gesparte TP des Begleiters · N
Wartet der TP-Plan mit voller Dressur, kann im selben Durchgang der Begleiter gehen, und seine TP sind weg; Rallying Cheer kann
ohne Begleiter fallen. Ort: `BST_Reborn.AttackAbility`, `BST_Reborn.Chains.cs`. Nächster Schritt: Loop. Konzept 01.

### Gefahr eines Gegners: gelernte Schläge überleben Kampf und Gebiet · N
`EnemyDanger.Clear` läuft nicht nach jedem Kampf; ein Gegner gleichen Namens aus leichterem Inhalt senkt die erwartete Gefahr.
Betrifft Beastmaster und Blaumagier ohne Tank und Heiler. Nächster Schritt: Loop. Konzept 21.

### Ein landender Treffer löscht andere, die noch unterwegs sind · N
Sind mehrere Treffer gemeldet, schreibt `ReportedDamage` einen LP-Fall jedem gleich großen oder kleineren gut. Von 270 Lagen in
27 Mitschnitten, in denen die gemeldeten Treffer zusammen töteten, übersah die Regel 104; Unverwundbarkeit und Heilung kommen
dort nicht. Nächster Schritt: der LP-Fall zählt einmal. Konzept 09.

### Vorausrechnung der LP überspringt volle LP · N
`ComputeTTK` lässt Proben mit 100 % aus. Nach einer Zeit bei vollen LP rechnet sie den Fall ab einem alten Stand kurz unter voll und
sieht ihn um ein Vielfaches zu langsam. Nächster Schritt: Varianten im Heilmodell, dann Umbau. Konzept 08.

### Revolverklinge, Stufe 90 bis 99: No Mercy geht im Rudel nie · N
Ab drei Gegnern wartet No Mercy auf Double Down und Double Down auf No Mercy; der ganze Burst fehlt. Ort:
`GNB_Reborn.AttackAbility`. Nächster Schritt: Loop. Konzept 01.

### Mönch, Stufe 60 bis 67: Masterful Blitz geht nie · N, U
Die Voreinstellung wartet auf Riddle of Fire, das erst mit Stufe 68 kommt; danach sperrt auch Perfect Balance. Ort:
`MNK_Reborn`, `MasterfulBlitzUse.RiddleOfFireUse`. Nächster Schritt: Loop. Konzept 01.

### Warten auf eine abgewählte Aktion · N
Ist Swiftcast in der Aktionsliste abgewählt, belebt RSR niemanden wieder; ohne Provoke holt der Tank den Gegner nicht vom Heiler;
ohne Mondflöte hält der Blaumagier seinen Burst. Ort: `SwiftcastComingForRaise`, `HardCastBeatsWaitingForSwiftcast`,
`TankRangedPickUp`, `DecideMoonFlute`, `CollectWindowSpells`. Nächster Schritt: `IsEnabled` wie in `WaitsFor`. Konzept 14.

### Dynamische Rotation bricht gehaltene Kanäle · N
Der Rückfall nach einem GCD ohne Aktion fragt die bewussten Pausen in `GCD()` nicht: Phantom Flurry endet vor seinem Abschluss,
Passage of Arms vor dem Treffer. Ort: `DynamicFallback`. Nächster Schritt: Loop. Konzept 03.

### Status mit Laufzeit, der 0 s zeigt, gilt als endlos · N
Kurz vor dem Ende zeigt der Client 0 s; drei Leser nehmen das als „ohne Ende“ (`TankbusterVulnerabilityRemaining`, `StatusesOf`,
die Heilung über Zeit). Folge: Provoke ohne Grund, Tankbuster bis zu eine Sekunde zu klein geschätzt. Nächster Schritt: Loop.
Konzept 09.

### Tiefe Gewölbe: zweiter gleicher Stein gilt als abgelehnt · N
Liegen zwei gleiche Steine nebeneinander, liest RSR den nachgerückten als „nicht genommen“ und sperrt ihn bis Kampfende. Ort:
`DeepDungeonStones`. Nächster Schritt: Loop. Konzept 23.

### Tankbuster in zwei Schlägen verkürzt den gelernten Abstand · N
Der kleinste Abstand gewinnt für den ganzen Kampf; ohne Heiler und ohne BossMod geht die Minderung danach auf gewöhnliche
Schläge. Ort: `TankbusterForecast.NextOnPlayerIn`. Nächster Schritt: Loop. Konzept 09.

### Tränke warten auf eine Tinktur, die nicht kommt · N
Mit „Hold HP and MP potions for the tincture“ (ab Werk aus) gilt die Tinktur als sofort fällig, solange in diesem Kampf keine
ging, auch wenn der Burst den ganzen Kampf aus ist. Ort: `TinctureDueIn`. Nächster Schritt: Loop. Konzept 03.

### Betäubung: nach drei Betäubungen nie wieder versucht · N
`StunWatch` hält einen Gegner nach drei Betäubungen oder einem Widerstand bis zur nächsten gelandeten Betäubung für immun, fragt sie
aber nicht mehr an. Nächster Schritt: Loop. Konzept 03.

### Kleine Zustände, die einen Kampf überdauern · N
Blaumagier: Peripheral Synthesis gilt nach einem Treffer ohne Status bis Kampfende als wirkungslos (`OwnHitWatch.LastLanded`).
`Watcher._emptyLandingByName` überlebt den Kampf. `HitSeries._open` nimmt eine durch Tod abgebrochene Serie als ganze.
`HealFromOthers._held` schreibt eine ausgebliebene fremde Heilung später gut. Die eigene Zielmarke
(`DataCenter.MechanicSigns.cs`) und `_tpBlockedAt` des Beastmasters gelten bis in den nächsten Kampf. Nächster Schritt: je Stelle
Loop. Konzepte 03, 08, 13.

### Astrologe, Stufe 80 bis 95: Neutral Sect ohne Flächenbarriere · N, U
Unter Neutral Sect fragt die Rotation nur Helios Conjunction (Stufe 96), nicht Aspected Helios. Nächster Schritt: Loop. Konzept 01.

### Unverwundbare Gegner fehlen in den Listen gegen Flächenangriffe · N
Ein Rest des Merges 2540b0feb macht die Prüfung in `TargetUpdater` unerreichbar; Vorkommen im Kampf unbelegt. Nächster Schritt:
Reihenfolge wiederherstellen. Konzept 03.

## Offene Arbeit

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
Auflösung: je Annahme eine Vorhersage in `predictions/`, ausgewertet am nächsten ACT-Mitschnitt mit großen
unterbrechbaren Casts und Rudeln.
Konzept 13, „Anforderungen und tragende Annahmen“.

### Blickwache: Annahmen T3 und T5 ohne Vorhersage · N

Zwei tragende Annahmen der Blickwache haben keine Vorhersage: der Aktionskegel von 45° und von 75° beim Zauber (T3), und
dass jede ausgeführte Aktion durch `UseActionLocation` läuft (T5). Stimmt eine nicht, dreht RSR in einen Blick, bis der
Rückfall nach einem Treffer greift.
Ort: Blickwache.
Auflösung: je Annahme eine Vorhersage in `predictions/`.
Konzept 03, „Anforderungen und tragende Annahmen (Blickwache)“.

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
