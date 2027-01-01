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

- *Bodenaktionen und Notfallheilungen zu früh gesendet* · N: Ein Refugium des Weißmagiers fällt aus, und der nächste Versuch kommt 1 bis 3 s später, weil RSR
  es bis zu 0,5 s vor Ablauf seiner Abklingzeit sendet und der Server ablehnt. Ort: `BaseAction.Use` bei Bodenzielen, `UseAheadOfQueue`; dazu die Restzeit des
  Servers in die Spurzeile „the server rejected“. Konzept 03, „Was das Spiel hier ablehnt“.
- *Phantom-Seher: Sternenregen als letzte Karte* · N: Unter 90 % LP tötet er den Seher. Ort: `HandleOraclePrediction`. Regel: Konzept 03, „Sternenregen nur, wo er
  dich nicht umbringt“.

## Offene Arbeit

### Konzepte und Code nacheinander weiter optimieren · N, R, U
Sein Auftrag, 31.12.2026: „Code und Konzepte weiter optimieren. Gesamtheitlich, kausal, strukturiert, modular, objektorientiert, doppelungen auflösen,
synergieeffekte nutzen. […] Durchläuft alle hintereinander bis zum Plateau“. *Im Kampf:* Eine Regel, die an zwei Stellen steht oder eine andere nicht
kennt, wirkt in derselben Lage verschieden. *Nächster Schritt:* nach den übrigen Einträgen dieser Liste je Konzept zuerst das Konzept in sich, dann das
Audit, dann der Code dagegen. *Konzept:* alle (Index: `docs/rotation-flow/README.md`).

### Im Konzept entschieden, im Code zu bauen · N, R
Je Zeile zuerst am Code prüfen, ob es schon so ist. Reihenfolge: Tod und Schutz vor Schaden.
- *Tankbuster-Tabelle:* Eine gelistete Aktion gilt wieder als Tankbuster, sobald eine Landung nur den Tank traf, während ein anderes lebendes Mitglied in
  Reichweite stand. Ohne das schützt sich der Tank nicht (`TankbusterTable.IsPartyWide`). Konzept 13.
- *Flächenabwehr:* gezielte Treffer auf zwei oder mehr Mitglieder im selben GCD öffnen sie; die Flagge bleibt im letzten GCD offen, wenn kein Webplatz war. Konzept 13.
- *Rückstoß:* Surecast und Arm's Length ab zwei GCDs vor dem Treffer bis zum letzten möglichen Druck; Vorlauf mindestens die Restwirkzeit des laufenden Zaubers. Konzept 13, 18.
- *Provokation:* keine gewählte Verzögerung, sobald der Gegner das andere Mitglied schlagen kann. Konzept 18.
- *Form der Fläche:* Kreuz als zwei Rechtecke, Ansturm als Rechteck zum Ziel des Wirkens. Konzept 13.
- *Gelernte Werte:* Folgetreffer anderen Namens nach leerer Landung, „ungelistet und unausweichlich“ nach einem Fehltreffer, offene Welt über der Stufe des
  Wirkenden, Serie mit Tankwechsel oder Tod des Wirkenden, „sauber“ ohne Block und Parade, jüngste bestätigende Version statt Summe. Konzept 13.
- *Pyretisch, schädliches Wirken, Elementarschwächen, Markertreffer:* die Bedingungen des Konzepts. Konzept 13.
- *GCD-Heilungen überlassen:* nur, solange ein Heiler lebt. *Flächenheilung abbrechen:* dieselbe Einstellung wie für Einzelheilungen. Konzept 18.
- *Vom Spieler selbst gedrückter Burst:* Abhängige Aktionen warten wieder auf eine abgewählte, die er in diesem Kampf schon wirkte (`WaitsFor`). Konzept 14.
- *Maschinist:* Detonator vor dem Tod des Ziels, begonnene Kombination auf genau drei Gegnern zu Ende, Bioblaster hinter Chain Saw und Excavator, hinter Air Anchor
  bis drei Gegner. *Barde:* DoTs im Rudel nach Restleben. *Tanks:* Fläche auf zwei Gegnern nur, wo er den zweiten halten soll. *Schnitter:* Grim Swathe und Guillotine nach
  Potenzvergleich. *Schwarzmagier:* Flächenblitz über den Planer. Konzept 14.
- *Slot-Kette:* True North hinter Heilung, Abwehr und Schutz; Provozieren vor die gewöhnliche Heilung. Konzept 03.
- *Heiltrank ohne lebenden Heiler:* über der Schwelle nur, wenn der Spieler vor dem nächsten Webfenster stürbe, statt wenn er unter sie fiele. Konzept 03.
- *Stillhalten:* beschleunigte Frist als fester Endpunkt; nach einer Strafe nach dem Ablauf einen GCD länger halten; Purify in PvP vor der Aktionssperre. Konzept 03.
- *Schwierige Kämpfe für die Tinktur:* V&C-Dungeons mit fester Rollenverteilung und der Fork-Turm der Magie (extrem) (`IsHardForNow`). Konzept 03.
- *Im Laufen:* letzte Ladung Lightspeed für den Burst (samt Einstellungstext); frühe Dia nach der MP-Waage. Konzept 03.
- *Heiler je Job:* Dissipation unter Chain Stratagem nur ohne Bedarf an der Fee; Baneful Impaction vor dem Ende des ersten laufenden Buffs; keine kritische Schildkette unter
  Seraphism; Kerachole statt Druochole bei drei Stapeln, wo die Gruppe Schaden nimmt; Lilie im Laufen unter Stufe 74 nur bei Bedarf. Konzept 01.
- *Revolverklinge:* Sonic Break ab drei Gegnern hinter Fated Circle, sein Rückfall nur nach der Gegnerzahl; No Mercy im Rudel unter Stufe 100 ohne Gnashing Fang. Konzept 01.
- *Nahkämpfer:* Perfect Balance mit Boss im Umkreis nur im Fenster (Monk), Leaping Opo mit Kritfaktor in der Solar-Folge; Ninjutsu mit eigener Gegnerzahl, Suiton unter Kassatsu nur ohne
  freie Ladung (Ninja); Harvest Moon ab zwei Gegnern (Schnitter); Fuga nach Kegel statt Kreis (Samurai). Konzept 01.
- *Fernkämpfer:* Empyreal Arrow wartet nur auf ein nahes Lied, Halt vor Battle Voice nur mit Burst (Barde); Flamethrower ab drei (Maschinist); zweiter Tänzer und dessen Partner als
  Tanzpartner wählbar (Tänzer). Konzept 01.
- *Magier:* letztes freies Webfenster statt drei GCDs für Lux Solaris (Beschwörer); Manafication zählt nur ganze Einsätze (Rotmagier); Musen 20 s vor Starry Muse, Holy in White am einzelnen
  Ziel nur im Laufen, samt Einstellungstext (Piktomant); Feuerphase außerhalb des Kampfs halten, Retrace nach einem GCD (Schwarzmagier). Konzept 01.
- *Masked Carnivale:* Stimme des Widders mit Ultravibration auch nach dem Feld Petrifikation vorschlagen, wo der Führer schweigt (Stufe 24); prüfen, ob „immun gegen Tod“ Ultravibration
  sperrt, obwohl Kreios und die Mantikore daran fallen (`BlueMageCarnivaleSet.AddChains`). Konzept 22.
- *Blaumagier, Sicherheit:* Weißer Wind nur vorn, wo er reicht, sonst Engelspeise; Raketenwerfer und Todesstufe 5 lassen die MP für die Wiederbelebung; Bestialischer Zorn nur mit
  LP über der kritischen Klasse danach. Mondflöte: Raidwide sperrt nur nach dem größten Flächentreffer dieses Kampfs, Mimikry nur in einer Gruppe (samt Einstellungstext). Konzept 01.
- *Blaumagier, Schaden:* Pfeife und Kribbeln vor jeder Schwinge; Gesang und Ätherfunken nur bis zur Monddämmerung gerechnet, im Fenster nur der stärkste; Eisiger Nebel vor einem Treffer auf
  ihn; Rubin-Dynamo ab zwei Gegnern vor Zermalmendem Geist; Kette aus Widder und Ultravibration vor Todesstufe 5; Verhängnis vor Rakete in langen Kämpfen; Ewige Flammen und Zauberatem
  nicht unter Totalabwehr neben einem anderen Blaumagier. Konzept 01.
- *Phantom-Jobs:* Phantom-Zielen und jede andere gehaltene Abklingzeit rechnen mit dem Gegner, der am längsten lebt (`HoldCostsFullUse`); Drain Touch vor den nächsten
  Zauber des Nekromanten, Lance sofort. Konzept 03.
- *Gegner, die Angriffe von Seite und Rücken zurückwerfen* (Hänsel und Gretel): kein Angriff aus dieser Richtung. *Zielart „High HP in packs“:* neben einem Boss zuerst
  dessen Begleiter. *Rückwurf:* Engagement zählt nicht als Fernangriff. Konzept 03.
- *Beastmaster, Sicherheit:* Seelenschmerz bereithalten, solange ein bekannter unterbrechbarer Wirker lebt; schützendes oder aufhaltendes Entfesseln in Gefahr und am Pull vor allen
  TP-Aktionen; Baumschrat nur mit 100 Begleiter-TP als Schutz und hinter belegtem Schutz; Hypodermic Hustle nicht, solange ein Mitglied im Umkreis in Gefahr ist; Rückstoß nur gegen
  einen einzelnen Gegner. Konzept 01.
- *Beastmaster, Schaden:* Steht beim Ruf eine Dressur bereit, zuerst der Begleiter mit der stärksten; Schildansturm hinter den TP-Aktionen; Dressur der Chimäre vor den Äxten, solange
  Gegner tiefgekühlt sind. Konzept 01.
- *Beastmaster:* mit lebendem Heiler ein sicherer Begleiter vor einem Boss statt zwei; zweites Anfreunden auch nach dem Einbruch seit der Markierung; Scheidender Schlag im Endkampf wie
  Schlussstich. Konzept 01.
- *Weben:* Minderung im letzten Einschub vor einem angekündigten Treffer schiebt den GCD einmal (`AbilityWindowFor`, `IsEmergencyHealAhead`); große Schritte des Reglers bis zur
  ersten Ablehnung im Gebiet (`AnimationLockTweak.Timing.cs`, samt `action_timing_model.py`). Konzept 03, „Weben, Animationssperre und Latenz“.
- *Kampfbeginn:* der des Gegners zählt, nicht erst der eigene Kampfstatus; unbekannt, wenn er beim ersten Anblick schon kämpfte (`ActionUpdater.UpdateCombatTime`). Konzept 03.
- *Ausweg aus dem Leerlauf:* Potenz je Wiederholzeit; unter Perfect Balance nur Waffenfertigkeiten mit Form; prüfen, ob sich der Schnitter und der Weißmagier selbst sperrten. Konzept 03.
- *Sprünge:* Regress und Between the Lines mit Bodenprüfung; ohne BossModReborn hält eine wirkende Fläche am Landepunkt den Sprung; Loom nach der eigenen Laufgeschwindigkeit, Forked Raiju
  ohne Mindestweite; nach Hell's Ingress am Ziel Slice vor Harpe. Konzept 03.
- *Crucible, Kader:* Kern nur aus den Rollen, fehlende Schwächen als Verlängerung in die Verluste gerechnet, je Größe das Team mit den meisten LP (`ChooseTeam`, `RiskSize`, `ScoreTeam`); ein mit kleinem
  Kader verlorener Lauf sperrt jede Wiedergabe (`RunChance`), Safe win und Level nach dem Höchstrang keine Größe bis zu einem verlorenen Lauf (`MeasuredSize`); das Team einer Gattung zurückbauen; unbekannter
  Rang über dem Sync ist kein Nachzügler. Konzept 21.
- *Crucible, Schatz und Laden:* Mehrheilung eines Stücks höchstens bis zum Bedarf (`OfferScale`). Konzept 21.
- *Bewegungssperre:* Freigabe bei jedem erkannten ausweichbaren Treffer auf dem Ort, auch nach dem Zauberende; Zustand bis einen GCD danach; ein Treffer auf alle beendet die Freigabe
  eines Markers nicht, der eines anderen Mitglieds gilt bis zu dessen Treffer; außerhalb der Arena freigeben. Kanal: BossMods Spielraum (`AI.NaviLeeway`), Blick im Zweck, Waffengang im
  Gehen nur für einen Treffer binnen 5 s, bei ungemessenem Treffer geht der Paladin, ein Ersatz zählt nur, wenn er rettet. Einstellungstext auf erkannte Gefahr samt Löse-Taste (sechs Sprachen).
  Konzept 03.
- *Tödlicher Zähler:* die befristeten Werte auch setzen, wenn deine eigene KI läuft. Konzept 03.
- *Verstärker vor einer Pause:* beide Wahlen über die Hälfte bis zum Anderthalbfachen der geschätzten Restzeit mitteln, ohne Schätzung über 1 bis 10 Minuten (`DowntimeHold.HoldWins`, samt
  `burst_downtime_model.py` mit dem gemessenen Schätzfehler). Der eine Wert verliert heute mehr als gar kein Halten. Konzept 03, „K1, erster Schritt – Grundlagen“.
- *Ladungen am Boss:* mitten im Dungeon behält eine Aktion auf mehrere Ziele ihre Ladung (`FightEndsBeforeKeptChargesGo`). Konzept 03, „K2 – Kampfende: Grundlagen“.
- *Zwangsmarsch und Blicke:* Schutz am Gegner, Bodenheilung, Herausforderung und Unterbrechung nur im kürzeren Fenster halten, vorher setzen; beim Kopfmarker mindestens 76° Abstand; „widerlegt“
  über den Neustart. Konzept 03.
- *Himmlischer Schild und Vril:* eigene Minderung vor dem Schild, wenn nur ein Ritter vorn steht; Vril unter Chanchala für die Hand der Schönheit (Heiler) und den Speer der Gnade. Konzept 03.
- *Spurzeile „pull: RSR opened“:* nennt den Modus (Henched) und einen Namensvorrang über IPC. Konzept 03.
- *Heilmodell:* die Lagen auf die gemessene Häufigkeit unangekündigter Treffer stellen (`heal_policy_model.py`). Konzept 18.

## Technische Schuld

Ohne Wirkung im Kampf oder bewusst eingegangen; je Kosten und Auflösungsbedingung.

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

- **Astrologe und Blaumagier am ersten Mitschnitt gegen The Balance** (A967). *Im Kampf:* Spielt der
  Code anders als seine Regel, fehlt Schaden, ohne dass der Regelabgleich es zeigt (viermal am 20.11.2026 bei anderen
  Jobs). *Auflösung:* sein nächster Mitschnitt mit einem dieser Jobs, an der Puppe oder im Inhalt: GCD-Lücken, Abklinggruppen und Burstfenster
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
  Burstfolgen der Churin- und Beiruta-Rotationen am nächsten Mitschnitt, in dem sie laufen. *Konzept:* 14 (je Job), 03 „F · Über den Augenblick hinaus“.

- **Todeswand ohne BossMod-Modul lernen** (A934, A935; O3 in Konzept 03, „Arenagrenzen ohne BossMod-Modul“). *Im
  Kampf:* Ein Sprung von RSR kann in eine Todeswand landen, die kein Modul kennt: Sie ist keine Kollision (Abgrund und
  Löcher prüft vnavmesh), und ihr Blatt nennt den inneren Radius nicht; Effekt und Textur sagen nicht, wo die Grenze
  liegt (A935, zu seinem Vorschlag vom 20.11.2026, Effekt, Textur und Form der Arena zu lesen). *Auflösung:* die
  Spurzeile „arena edge: …“ oder der erste beobachtete Treffer einer namenlosen Ringaktion ohne Wirkzeit auf ihn oder
  ein Mitglied ohne Modul in einem Upload; dann die Lernregel je Gebiet nach Winkelsektoren im Loop.

- **Nebenprojekt: Charakterwerte, Stufen und Materia-Empfehlung** (A874, A875). Konzept 26 steht; seine Angabe
  (17.11.2026): „nebenthema zuende. wird irgendwann von mir neu angesprochen“. Auflösung: sein neuer Auftrag.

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
  - Tötungsregeln für Lamien, Morpho und Abaddon, Myconid in der Pfütze (deutsch: Fliegerpilz-Ebenbild) und die Sanduhr des
    Todes beim Königs-Ahriman-Ebenbild (A675): in keinem der Mitschnitte vom 01. bis 30.12.2026 (A1708).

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

- **Treffer aus einer Quelle, die die Objekttabelle nicht hält** (Verdacht). Offen ist der Treffer ohne Objekt; der
  Fall „in der Tabelle, aber keine Figur der Gegnerseite" wird gelesen.
  Auflösung: Protokollzeilen „hit you from a source the object table does not hold". Konzept 08.
- **Ein gegnerisches Wirken stoppen: was die gespeicherten Tabellen lernen** (experimentell, seine Vorgaben 18.10.,
  23.10. und 27.10.2026). Offen: welche Anzahl bis zur Immunität die Regel
  lernt; ob ein als schädlich gelerntes Wirken („learned: … worth stopping", A995) danach
  gestoppt wird. Auflösung: Protokolle mit Heiler oder Magier in Instanzen, danach die Bewertung,
  ob die Regel experimentell bleibt. Konzept 08, „Ein gegnerisches Wirken stoppen".
