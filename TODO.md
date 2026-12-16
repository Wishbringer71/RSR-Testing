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

### Der letzte Ausweg übersieht Folgewellen einer Flächenserie · N
*Im Kampf:* Am 13.12.2026 (San d'Oria, zweiter Gang, 12:02:56) hielt der Weißmagier Benediktion zurück, weil
Tetragrammaton „29 % von 3 % fehlenden“ deckte. Die zweite Welle der Raketenschlag-Serie (B075, danach B076 alle etwa
2,1 s) traf den Tank mit 77 % seiner HP, und er starb; Benediktion hätte ihn gehalten. Die Deckung rechnet nur mit dem
gelernten Treffer auf das Mitglied selbst. Die Serie stand in keiner Serien- oder Flächentabelle, weil sie den Spieler nie getroffen hatte. B076 war nur als
schädlicher Wirkbeginn gelernt (`HarmfulCastSightings`, 5 Treffer).
*Ort:* `DataCenter.LastResortDeficit`, `CheaperHealCover`; Wissen über Serien in `AreaSeriesSpan` und
`HitSeriesOnPlayer` (nur auf den Spieler gelernt).
*Nächster Schritt:* Konzept 07, „Der letzte Ausweg“: Serienwissen aus Treffern auf jedes Gruppenmitglied lernen und in
die Deckung einrechnen. Voller Loop. Weil es über Leben und Tod entscheidet, prüft ein unabhängiger Prüfer.
Archiv A1058.

## Offene Arbeit

### Changelog-Prüfung der Paketoberfläche · R
*Wirkung:* Autoren abgeleiteter Rotationen erfahren eine Änderung an öffentlichen oder geschützten Membern nur, wenn
`CHANGELOG.md` sie nennt; 7.5.8.16+wsh1 und 7.5.8.19+wsh1 gingen ohne ihre Einträge hinaus (A1063).
*Ort:* neues Prüfskript unter `.github/scripts/audit/`, gerufen vor `publish.yaml` und im Pre-Push-Gate.
*Nächster Schritt:* die Oberfläche der gebauten Bibliothek (öffentliche und geschützte Member öffentlicher Typen) gegen
die des letzten Release-Commits vergleichen, Fork-Commits von Upstream trennen und einen Abschnitt für das kommende
Release verlangen, sobald eine Fork-Änderung da ist; Selbsttest mit Fund und ohne. Regel: `.claude/rules/release-texte.md`.

### Ladungen für das eigene Fenster: `IsBurst` ist die Freigabe, nicht das Fenster · N
*Im Kampf:* Mit „Auto Burst“ (ab Werk an) ist `IsBurst` immer wahr (`StateUpdater.StatusFromCmdOrCondition`). Der
Maschinist verbraucht Doppelschach und Schachmatt deshalb ganz, sobald sie bereit sind (`MCH_Reborn`,
`usedUp: IsBurst || IsOverheated`), und bringt keine Ladung in Wildfeuer, die Verstärker der Gruppe oder das
Trankfenster. The Balance verlangt dagegen, sie dafür zu sammeln, ohne sie überlaufen zu lassen (Basic Guide, Stand
Patch 7.3, gelesen 16.12.2026). Dieselbe Lesart trägt der Astrologe bei Astral Draw.
*Ort:* jeder Leser von `IsBurst` in der Bedeutung „im Fenster verbrauchen“; die Rücklage selbst kann
`ActionCooldownInfo.CooldownCheck` („Cooldown:ChargesKept“) schon.
*Nächster Schritt:* Konzept 03, K6: ein Signal „eigenes Fenster offen“ (eigener Verstärker oder Burst-Uhr) für alle
Jobs, je Leser von `IsBurst` die Bedeutung bestimmen, voller Loop; die Aussage zur Rücklage beim Maschinisten
(Abschnitt zur Puppensitzung, A968) dort berichtigen. *Konzept:* 03.

### Kommentare schreiben Regeln einer Person zu, die Prüfung erkennt die Form nicht · R, U
*Im Kampf:* nichts; wer den Code liest, findet statt des Grundes im Spiel eine Herkunft („The user states it as the
condition on every hold“, dazu Zahlen, die er genannt habe, und eine eigene erfundene Zahl in `WHM_Reborn.cs`) und kann
die Regel nicht ohne das Gespräch prüfen.
*Ort:* unter anderem `WHM_Reborn.cs`, `WHM_Reborn.HitResponse.cs`, `WHM_Reborn.Universal.cs`,
`ObjectHelper.HitResponse.cs`, `ObjectHelper.Universal.cs`, `ActionTargetInfo.Filtering.cs`,
`CustomRotation_OtherInfo.HitResponse.cs`; `check_code_comments.py` kennt die Form „the user …“ nicht (Textsuche
16.12.2026; „the user's own setting“ als Einstellung des Spielers ist keine Zuschreibung).
*Nächster Schritt:* jede Fundstelle der Klasse (auch „he“, „his“, „I“) als Grund im Spiel umschreiben, Herkunft per
A-Nummer; das Prüfskript um die Form erweitern, Selbsttest beider Seiten (Zuschreibung, Einstellung des Spielers).
*Konzept:* `.claude/rules/code.md`, „Kommentare“.

## Technische Schuld

Ohne Wirkung im Kampf oder bewusst eingegangen; je Kosten und Auflösungsbedingung.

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

### Die Modelle von Maschinist, Samurai und Monk bilden ihre Rotation von Hand nach · R
*Kosten:* Ändert sich der Ruf der Königin oder die GCD-Folge in `MCH_Reborn`, die GCD-Folge oder der Meikyo-Zweig in
`SAM_Reborn`, Perfect Balance, die Buffs oder die GCD-Folge in `MNK_Reborn`, rechnen `machinist_balance_model.py`,
`samurai_balance_model.py` und `monk_balance_model.py` weiter die alte Regel, und Konzept 14 nennt ihre Ergebnisse. *Auflösung:* jede solche Änderung trägt im selben Commit die Anpassung des Modells. *Konzept:* 14.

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

## Warten auf Daten oder Fremde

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
  *Konzept:* 03 („Welche Puppe dein Kampf ist“).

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

- **Todeswand ohne BossMod-Modul lernen** (A934, A935; O3 in Konzept 05, „Arenagrenzen ohne BossMod-Modul“). *Im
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
