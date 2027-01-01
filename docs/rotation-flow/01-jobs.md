# 01 · Ablauf und Regeln je Job

**Leitfrage:** Was gilt für jeden einzelnen Job – welche Dispatch-Slots er belegt, wie sein Ablauf gebaut ist und jede
Regel, die nur für ihn gilt oder die er an einer allgemeinen Regel abweichend anwendet? Blaumagier und Beastmaster
stehen hier mit ihrem ganzen Regelwerk; was nur in einem Inhalt mit eigenem Regelwerk greift, steht in dessen Konzept
(Masked Carnivale: Konzept 22; Crucible: Konzept 21). Allgemeine Regeln stehen in Konzept 03 und den
Querschnittskonzepten, was innerhalb einer Rollengruppe gleich oder verschieden ist, in Konzept 02, welche Aktionen ein
Job besitzt und welche davon der Baum benutzt, in Konzept 05; ein Job-Abschnitt verweist auf sie mit dem Titel des
Abschnitts (Konzept 20, „Die Ordnung“).

Hook-Profile und Leitern sind maschinell aus dem Quellcode erhoben, nicht aus dem Gedächtnis rekonstruiert. Die
Hook-Profile sind am 16.12.2026 gegen die Overrides der Reborn-Rotationen geprüft. Die Leitern geben die oberste Ebene
von `GeneralGCD` am 02.10.2026 wieder, außer wo der Abschnitt eines Jobs ein späteres Datum nennt (Schwarzmagier
27.11.2026; Weiser mit Phlegma nach Upstream 6840fe963, 13.12.2026); für die fünf Dateien, deren `GeneralGCD` nach
`04-concept.md` A4a in benannte Stufen zerlegt wurde — BLU, PhantomDefault, PCT, SAM, SMN —, ist die dortige Zweigzahl
die vor dem Umbau, die Aufrufreihenfolge ist unverändert.

## Lesehilfe

Die Heiler stehen in beiden Sichten; Tanks, Maschinist und Tänzer nur mit dem Hook-Profil, die übrigen Kampfjobs nur mit
der Leiter. Blaumagier und Beastmaster stehen ohne beide; ihren Ablauf beschreiben ihre Regeln.

**Hook-Profil** — welche der Dispatch-Slots der Job überhaupt belegt. Nicht
belegte Slots fallen auf `CustomRotation`/`base` zurück. Das Profil sagt, *wo*
ein Job in die zentrale Kette eingreift.

**Leiter** — die Reihenfolge der Entscheidungen innerhalb `GeneralGCD`, auf
Ebene-1-Zweige reduziert. Die Zahl links ist die Prioritätsstufe; gleiche Zahl
heißt „gehört fachlich zusammen".

Notation:

```
├ n  Rolle          konkrete Aktion / Bedingung
└ n  Rolle          letzter Zweig vor base.GeneralGCD
```

Wiederkehrende Rollen (in allen Jobs dieselbe Bedeutung):

| Rolle | Bedeutung |
|---|---|
| **Kurzschluss** | verlässt die Methode sofort, bevor irgendeine Rotationslogik läuft |
| `Sustain` | proaktives Aufrechterhalten eines eigenen Effekts, kein Reagieren |
| **Ressource** | Verbrauch/Overcap-Schutz einer Job-Ressource (Lily, Chakra, Aether …) |
| `Burst` | nur innerhalb eines Burst-Fensters relevant |
| `DoT` | Aufrechterhalten eines Ziel-Debuffs |
| `AoE` | Zweig, der an Gegneranzahl gekoppelt ist |
| `Combo` | positions-/reihenfolgengebundene Kette |
| `Filler` | Standardaktion, wenn nichts anderes greift |
| `Level-Kette` | dieselbe Aktion in mehreren Aufstiegsstufen, absteigend geprüft |

---

## Anforderungen und tragende Annahmen

Die Regeln dieses Konzepts, die ins Spielgeschehen eingreifen, mit ihrer Herkunft, ihrem prüfbaren Kriterium und dem
Weg, auf dem ein Lauf sie bestätigt oder widerlegt. „Kein Messweg ohne Spurzeile“ heißt: Der Mitschnitt zeigt die Regel
nicht, und RSR schreibt keine Zeile dazu.

**Heiler und Magier**

| Vorgabe | Kriterium | Konzeptstelle | Beleg | Messweg |
|---|---|---|---|---|
| „Hält der Tank die Aggro, hat er die Heilpriorität“ (Konzept 07, „Vorgabe des Auftraggebers“) | Kardion liegt auf dem lebenden Mitglied, auf das die Gegner mit den meisten maximalen LP zielen; zielt dieses Gewicht einen GCD lang auf ein anderes, wechselt es | SGE, „Kardia folgt der Aggro“ | A567, A1534 | Mitschnitt mit Weisem und zwei Tanks: Zeile 26 von Kardion auf dem Tank, den die Auto-Angriffe des Bosses (Zeile 21) seit einem GCD treffen |
| keine eigene; Upstream 6840fe963 | Im Rudel läuft keine Phlegma-Ladung über, und kein gesetztes Eukrasia verfällt | SGE, „Phlegma vor dem Flächenschaden, nach Pneuma, nicht unter Eukrasia“ | A1054; Wirktexte 24313, 24315 | Mitschnitt mit Weisem im Rudel: Zeilen 21 von Phlegma gegen die Ladungen, die in der Kampfdauer anfallen (zwei zu Beginn, eine je Abklingzeit aus dem Blatt); zwischen Zeile 26 und Zeile 30 von Eukrasia eine Zeile 21 einer eukratischen Aktion |
| Sicherheit der Gruppe vor Schaden (CLAUDE.md, „Spielweise“) | Deployment Tactics bringt den lebenden Mitgliedern im Wirkradius mehr neue Barriere, als dort schon liegt | SCH, „Deployment Tactics nur mit jemandem, der den Schild bekommt“ | A597, A1512; 41 Einsätze in den Mitschnitten | Mitschnitt mit Gelehrtem: nach jeder Zeile 21 von Deployment Tactics mindestens eine Zeile 26 von Galvanize auf einem anderen Mitglied |
| Seine Vorgaben vom 26.09.2026: Verbote, Umkreis, Living Dead, Überheilung, Verfall (A151) | Lux Solaris fällt nie unter einem Verbot und nie auf einen gehaltenen Living-Dead-Träger im Radius, nur mit einem Verletzten im Radius, sonst ohne Überheilung, sofort bei Gefährdungsklasse 1 und vor dem Verfall bei jedem Verletzten | SMN, „Wann Lux Solaris zündet“ | A151 bis A156, A234 | Mitschnitt mit Beschwörer: jede Zeile 22 von Lux Solaris trifft ein Mitglied unter vollen LP (LP des Ziels davor) und keinen Träger von Living Dead ohne dessen Zeile 30; keine Zeile 30 des Status, der Lux Solaris freigibt, ohne Zeile 21 von Lux Solaris davor, solange ein Mitglied verletzt war; die Verbote zeigt der Mitschnitt nicht |
| keine eigene; Defekt einer Upstream-Bedingung | Mana-Brunnen kommt in jeder Feuerphase, in der er bereit ist | BLM, „Mana-Brunnen (Manafont) kommt mit Thunderhead“ | A820 | Vorhersage `manafont-every-cycle` (`predictions/2026-11-15.json`) |

**Blaumagier**

| Vorgabe | Kriterium | Konzeptstelle | Beleg | Messweg |
|---|---|---|---|---|
| „nutze alle gelernten spells optimal aus, suche synergieeffekte“ (03.11.2026) | Jeder gelernte Zauber mit Wert in der Lage steht im Set und wird nach seinem Wert gewählt, nicht nach einer Reihenfolge | BLU, „Alle gelernten Zauber nutzen: das Set“, „Wert statt Reihenfolge“ | A506, A509 | ACT zeigt weder das Set noch die gelernten Zauber, nur die gewirkten (Zeilen 21 und 22 gegen die Zahl der Gegner). `DefenseTrace.log`: das ganze Set, sobald es sich ändert, jeder Platz, den RSR neu belegt, und welche gelernten Zauber mit Wert keinen Platz fanden (A506, A509, A1512) |
| Sicherheit vor Schaden, seine Regel als Voreinstellung der Option „Moon Flute only when it is safe" | Die Mondflöte geht nur, wenn jede Bedingung unter *Sicherheit* zutrifft | BLU, „Mondflöte“, *Sicherheit* | A507 | Mitschnitt mit Blaumagier: zwischen Zeile 21 der Mondflöte und dem Ende von Waning keine Zeile 21 oder 22 einer Raidwide oder eines Tankbusters auf ihn, deren Zeile 20 vor der Mondflöte lag, und kein Tod eines Mitglieds (Zeile 25); Haltgrund im `DefenseTrace.log` je Wechsel |
| Swiftcast bleibt für Wiederbelebungen bereit (CLAUDE.md, „Spielweise“) | Im Fenster der Mondflöte bleibt Swiftcast für Engelsflüstern frei | BLU, „Ziel-Rotation nach Rolle“, Swiftcast im Fenster | – | Mitschnitt mit Blaumagier: keine Zeile 21 von Swiftcast zwischen Zeile 21 der Mondflöte und dem Ende von Waning, außer unmittelbar vor Engelsflüstern |

**Beastmaster**

| Vorgabe | Kriterium | Konzeptstelle | Beleg | Messweg |
|---|---|---|---|---|
| Anfreunden so sicher, „dass immer genug zeit bleibt“ (04.11.2026) | Die Markierung landet vor dem Fall des Gegners | „Was gilt beim Anfreunden“, A2 | A525, A527; `bst_capture_model.py` (in Stößen 99 % ab dem zweiten Kill im Gebiet) | Spurzeilen der Wahl und der Landezeit, „unmarked, without Capture“ |
| Hörner „situationsbezogen“ (02.11.2026), Belegung vor dem nächsten Kampf (sein Vorschlag, 04.11.2026) | Vor einem Boss zwei Begleiter, die heilen oder schützen, mit lebendem Heiler einer; nach einer Gefahr im Gebiet einer mehr | „Belegung der Hörner in der Rotation“, B5 | A487, A522, A638; `bst_assign_model.py` | Zeile „NOT TAKEN“, wenn der Server eine Zuweisung nicht annimmt; die Wahl selbst: die Begleiter, die nach der Belegung gerufen werden (Zeile 03), vor einem Boss und nach einer Gefahr |
| wie B5 | Am Pull steht ein Begleiter mit One with Nature | „Rückzug vor dem nächsten Kampf“ | A681, A683 (30 Rückzüge, 08.11.2026) | Zeile „beastmaster: Away did not retreat …“ |
| Sicherheit vor Schaden (CLAUDE.md, „Spielweise“) | In der Gefahr ruft RSR zuerst einen Begleiter, der heilt oder schützt, und hält ihn, solange du ohne ihn vor der Entlastung fällst | „Was gilt“, B2; A636, A639, A642 | A624, A636; `bst_horn_model.py` | Mitschnitt mit Beastmaster: nach einem LP-Verlauf in der Gefahr (LP des Ziels in den Zeilen 21 und 22 auf ihn) ist der nächste Ruf eines Horns der eines Begleiters, der heilt oder schützt (Name des Begleiters in Zeile 03) |
| Text der Einstellung „Only use damaging gap closers within this distance" bindet | Kein Ansturm über die Einstellung hinaus, außer von Hand, Vorwärts-Befehl, Countdown | W2 | A486; Konzept 03, „Abstand für Sprungangriffe“ | Abstand zwischen Spieler und Ziel aus den Positionsfeldern jeder Zeile 21 eines Ansturms gegen die Einstellung; von Hand gedrückt trennt der Mitschnitt nicht |
| „ansturm unter 3y nutzen, auf den gegner in der mitte der gruppe“ (04.11.2026, Entscheidung B) | Schildansturm bis 3 y auf das Ziel, dessen 6 y die meisten Gegner erreichen; eine Ladung bleibt für den Weg zum nächsten Rudel | W5 | A524, A529, A1529 | Haltezeile |
| keine eigene; sein Auftrag vom 02.11.2026 | Die Axt vor der Dressur schließt nie weniger absichtliche Glieder als die feste Reihenfolge | „Kompass: Dressur und Axt im Uhrzeigersinn“ | A487; `bst_compass_model.py` | Mitschnitt mit Beastmaster: die Folge der Zeilen 21 von Dressur und Axt mit den Herzen (Zeilen 26 und 30) je Kompass; Zahl der absichtlichen Glieder gegen die feste Reihenfolge in `bst_compass_model.py` |
| keine eigene (A885) | Rally und Rallying Cheer tragen eine Kette über mehr als eine Kombo | „Ketten: Rally und Rallying Cheer tragen die Kette weiter“ | A886, A1533 | Spurzeile „bst tp: …“, Vorhersage `bst-tp-second-combo` |
| „aufbau einer richtigen umfassenden schadensrotation so wie bei anderen jobs“ (18.11.2026) | Von zwei Fertigkeiten einer Kombo schließt die stärkere; die TP bringen auf jeder Stufe mehr Potenz als „Äxte ab 100 TP“ | „Die Rotation als Ganzes: Wohin die TP gehen“ | A1533; `.github/tools/tpplan` | Mitschnitt mit Beastmaster: Kombos (Aktionen 44910 bis 44916) nach der Fertigkeit, die sie schließt; Vorhersage `bst-tp-familiar-closes` |
| keine eigene | Eine bereite Aktion wartet nur aus den zugeordneten Teilgründen | „Bereit, aber nicht genutzt im Crucible“ | A869, A1024 | Vorhersagen `bst-horn-refused-by-condition`, `bst-axe-refused-by-condition` (`predictions/2026-12-06.json`) |

**Schadensregeln**, aus dem Abgleich mit The Balance (Konzept 14) und WrathCombo (Konzept 15)

| Vorgabe | Kriterium | Konzeptstelle | Beleg | Messweg |
|---|---|---|---|---|
| keine eigene; Abgleich mit The Balance | Auto Crossbow fällt erst, wo es mehr bringt als Blazing Shot samt Double Check und Checkmate | MCH, „Auto Crossbow nur, wo es mehr bringt als Blazing Shot“ | A342; `machinist_balance_model.py` | Mitschnitt mit Maschinist: je Zeile 22 von Auto Crossbow die Zahl der Ziele; bei dieser Zahl mit `machinist_balance_model.py` der Wert gegen Blazing Shot samt Double Check und Checkmate; die Spurzeile zeigt nur die gelesenen Zahlen |
| keine eigene; Abgleich mit The Balance | Flamethrower fällt anstelle des Füllers auf ein stehendes Rudel, das ihn überlebt | MCH, „Flamethrower fällt anstelle des Füllers auf ein stehendes Rudel“ | A380 | `DefenseTrace.log`, Laufzeit jedes Kanals |
| keine eigene | Queen Overdrive fällt vor einer vorhergesagten Pause und vor dem Fall der Gruppe, wenn die Automaton Queen sonst danach endet | MCH, „Queen Overdrive vor einer Pause und vor dem Fall der Gruppe“ | A162, A591 | Mitschnitt mit Maschinist: Fällt der letzte Gegner (Zeile 25), während die Automaton Queen steht, steht davor eine Zeile 21 von Queen Overdrive, außer die Batterie reichte bis zum nächsten Kampf |
| keine eigene | Die Automaton Queen geht auf eine fallende Gruppe nur, solange die Batterie nicht bis zum nächsten Kampf bleibt | MCH, „Die Automaton Queen auf einer fallenden Gruppe“ | A591 | Spurzeile beim ersten Befund zur Batterie |
| keine eigene; Abgleich mit The Balance | Die Necrotize der ungeraden Minute fallen unter Searing Light; Energy Drain kommt höchstens einen GCD nach seiner Abklingzeit | SMN, „Die Necrotize der ungeraden Minute warten auf das Zwei-Minuten-Fenster“ | A375, A952, A1576 | nächster Beschwörer-Mitschnitt: Abstand zweier Energy Drain oder Energy Siphon (A952, keine Spurzeile) |
| keine eigene; sein Mitschnitt vom 26.10.2026 | Ifrit kommt vor der eingestellten Folge, wenn er still steht, das Ziel in Zyklon-Reichweite liegt und kein Searing Light läuft | SMN, „Eine offene Gunst verfällt mit der nächsten Beschwörung“, *Ifrit vor* | A499; `smn_phase_potency.py` | Beschwörer-Mitschnitt: in jeder Runde, in der Ifrit vor Garuda kommt, eine Zeile 21 von Crimson Cyclone vor der nächsten Beschwörung (Zeile 21 einer Primal- oder Demi-Beschwörung) |
| keine eigene; sein Mitschnitt vom 15.11.2026 | Life Surge trägt unter Battle Litany Heavens' Thrust oder Drakesbane, einen Nebenfinisher nur im letzten GCD von Battle Litany unter Life of the Dragon | DRG, „Life Surge nur auf die großen Finisher“ | A933 | Dragoon-Mitschnitt: unter Battle Litany folgt auf jede Zeile 21 von Life Surge eine Zeile 21 von Heavens' Thrust oder Drakesbane, ein Nebenfinisher nur, wenn Battle Litany binnen eines GCD endet (Zeile 30) |
| keine eigene; Abgleich mit The Balance | Das gerade Fenster bekommt beide Perfect Balance, keine Ladung läuft über | MNK, „Perfect Balance und das Burstfenster“ | A412; `monk_balance_model.py` | Mitschnitt mit Monk: zwei Zeilen 21 von Perfect Balance unter jedem geraden Brotherhood (Zeilen 26 und 30); Abstand zweier Perfect Balance nie über der Ladezeit beider Ladungen |
| sein Ziel vom 19.11.2026: nicht hinter The Balance | Eine Solar-Folge geht von der schwächsten zur stärksten Fertigkeit | MNK, „Perfect Balance und das Burstfenster“, *Die Solar-Folge* | A963; `monk_balance_model.py` | nächster Monk-Mitschnitt: Fertigkeiten mit Fury hinter denen ohne (A963, keine Spurzeile) |
| sein Ziel vom 19.11.2026 | Higanbana geht auch unter Meikyo Shisui; Meikyo wartet nicht, bis Higanbana in sein Erneuerungsfenster fällt | SAM, „Meikyo Shisui und Higanbana“ | A962; `samurai_balance_model.py` | nächster Samurai-Mitschnitt an einem Ziel: Higanbana unter Meikyo (A962, keine Spurzeile) |
| keine eigene; sein Mitschnitt vom 19.11.2026 | Bei voller Kenki-Leiste und bereitem, unbrauchbarem Zanshin bleibt kein GCD aus | SAM, „Kenki-Verklemmung, wenn Zanshin bereit ist und nicht gehen kann“ | A925 | Mitschnitt mit Samurai: bei voller Leiste (Zeile 31) kein Abstand zwischen zwei GCD-Zeilen 21 über der GCD-Länge, solange Zanshin bereit ist |
| keine eigene; Abgleich mit The Balance | Manafication wartet auf Embolden, außer das Warten kostet vor dem Tod des Ziels einen Einsatz | RDM, „Manafication wartet auf Embolden nur, wo das keinen Einsatz kostet“ | A464 | Mitschnitt mit Rotmagier: jede Zeile 21 von Manafication unter Embolden (Zeilen 26 und 30) oder höchstens 5 s davor, außer das Ziel fällt (Zeile 25), bevor Embolden bereit wäre |
| sein Ziel vom 19.11.2026; seine Frage vom 20.11.2026 | Die Kombo beginnt unter Embolden an ihren Kosten, davor erst, wenn das Mana bis Embolden überliefe, am Kampfende ohne Halten | RDM, „Mana vor Embolden“ | A957, A966, A1478; `redmage_balance_model.py` | nächster Rotmagier-Mitschnitt an einer Puppe oder einem Boss (A966, keine Spurzeile) |
| keine eigene; Abgleich mit WrathCombo | Gegen einen Nicht-Boss mit „Only use Wildfire on Boss targets“ geht Hypercharge über Heat, sobald die Werkzeuge es zulassen und die Kombo die Überhitzung überdauert | MCH, „Hypercharge über Heat gegen Trash ohne Wildfire-Ausrichtung“ | A169 | Maschinist-Mitschnitt in einem Dungeon mit der Einstellung an: Zeilen 21 von Hypercharge in Rudelkämpfen ohne Zeile 21 von Wildfire |
| seine Vorgabe vom 27.09.2026 | Ist der Tanzpartner tot, oder ist er geschwächt und ein verfügbares Mitglied ohne Schwäche in 30 y, fällt Ending vor Closed Position, nie während eines Tanzes; nach der Schwäche wechselt die Partnerschaft zum Mitglied mit höherem Rang | DNC, „Tanzpartner neu wählen“ | A186, A211, A223 | Mitschnitt mit Tänzer: Zeile 26 des Partnerstatus auf einem anderen Mitglied nach Zeile 25 (Tod) des Partners |
| keine eigene; Upstream 33cd2a99b | Unter Stufe 92 malt der Opener kein Motiv unter Starry Muse | PCT, „Die Opener-Prioritäten enden mit Starry Muse“ | A462 | Pictomancer-Mitschnitt unter Stufe 92: keine Zeile 21 eines Motivs in den ersten 5 s des Kampfes nach einer Zeile 21 von Starry Muse |

**Tragende Annahmen**, je mit dem Lauf, der sie prüft:
- Ein Einschiebefenster trägt zwei Plätze; darauf ruht das Verfallsfenster von Lux Solaris (SMN,
  „Wann Lux Solaris zündet“). Prüft: Mitschnitt mit Beschwörer, zwei Zeilen 21 von Fähigkeiten zwischen zwei
  GCD-Zeilen ohne längeren Abstand der GCD-Zeilen als die GCD-Länge.

- Die Chance auf einen Pakt fällt mit den LP beim Markieren (Wirktext „umgekehrt proportional"; Verlauf unbelegt).
  Prüft: die Zahl der Pakte je LP beim Markieren über viele Versuche, aus den Spurzeilen der Landezeit.
- Der Sieg der Gruppe zählt für jeden Beastmaster, der selbst markiert hat (consolegameswiki, Gemeinschaftsquelle).
  Prüft: Pakte nach Kills in der Gruppe, aus denselben Spurzeilen.
- Der Wert 5 in Spalte 10 von `BNpcBase` heißt anfreundbar (WrathCombo, Bedeutung unbelegt). Prüft: gehäuftes „no pact“
  derselben Art.
- Der Begleiterbefehl „Lauf" schickt den Begleiter fort (Werkzeugquellen). Prüft: die Selbstmessung
  „Away did not retreat“.
- Die Kettenfaktoren ab der dritten Kombo, 2,0 bis 3,0 (Community-Wiki). Gemessen sind die Kombofaktoren 1,2, 1,5 und
  2,0 und die Kettenfaktoren 1,0 und 1,5, jeder auf drei Stellen („Ketten: Rally und Rallying Cheer tragen die Kette
  weiter“, *Gemessen*). Prüft: dieselbe Auswertung an einer Kette mit drei Kombos; bis zum 22.12.2026 gab es keine.
- Die Potenz der Äxte und Dressuren steigt zwischen 100 und 250 TP linear *[Annahme]*. Prüft: Schaden bei anderen TP aus
  seinen ACT-Mitschnitten; gemessen ist nur der Wert bei rund 100 TP.
- Die Kombo eines Abschlusses trifft nur das Ziel. Gemessen an einem Abschluss, der drei Gegner traf (Mitschnitte bis
  22.12.2026): Die Kombo traf einen. An einem Fall belegt, an den übrigen 14 stand nur ein Gegner im Kreis.
- C1: Ein Treffer beendet Versteinerung nicht (unbelegt). Prüft: nach Zeile 26 des Status keine Zeile 30 vor seiner
  Dauer, obwohl Zeilen 21 auf den Gegner fallen; in 27 Mitschnitten lag keine auf einem Gegner. Für Betäubung und
  Tiefkühlung ist es gemessen (BST, *C1 – Aufhalten zählt als
  Schutz gegen ein Rudel*).
- Kardia: Die maximalen LP der Gegner sagen, wen in den nächsten 10 s der meiste Schaden trifft (gemessen: 84 % des
  erreichbaren; SGE, „Kardia folgt der Aggro“).

## Heiler

### WHM

```
Hook-Profil
  GCD     CountDown · GeneralGCD · HealAreaGCD · HealSingleGCD · RaiseGCD
  oGCD    Emergency · General · Attack · DefenseArea · DefenseSingle · HealArea · HealSingle · MoveForward
  Flags   CanHealSingleSpell · CanHealAreaSpell · DisplayRotationStatus

GeneralGCD
  ├ 0  Kurzschluss    Swift + Raise    → base
  ├ 1  Sustain        TrySustainRegenOnTank
  ├ 2  Ressource      Afflatus Misery / Rapture (Lily-Overcap)
  ├ 3  Burst          Glare IV
  ├ 4  Ressource      Confession-Ablauf
  ├ 5  AoE            Holy-Zweig; ohne mögliche Betäubung fälliger DoT zuerst, wo er mehr bringt
                      (Konzept 03, „Fälliger DoT vor dem Flächenzauber“)
  ├ 6  DoT            Aero-Kette
  ├ 7  Level-Kette    Glare III → Glare → Stone IV → Stone III → Stone II → Stone
  ├ 8  Ressource      Lily-Downtime-Verbrauch
  ├ 9  Ressource      Lilie im Laufen (Konzept 03, „C6 · Zaubernde, wenn kein Zauber startbar ist“)
  └ 10 DoT            Aero-Kette, zweiter Durchgang
```

Einen zweiten Kurzschluss über Thin Air + Raise → `RaiseGCD` gibt es nicht: Er umginge die Einstellung „Hard-cast raise"
(A401, Konzept 11, „`HardCastRaiseType`“).

**Sanctus wird ausgesetzt, um seine Betäubung zu strecken:** nach einem Sanctus, bei verlangsamtem Rudel und unter The
Blackest Night (Konzept 08, „Die Aussetzregeln des Sanctus (Weißmagier)“). Gegen ein gegnerisches Wirken wirkt der
Weißmagier Sanctga vor dem Schlaf (Konzept 08, „Ein gegnerisches Wirken stoppen“).

**Thin Air für die Wiederbelebung nur, wo sie folgt** (A1603). Liegt jemand tot, setzt der Weißmagier Thin Air, wenn der nächste GCD
Raise ist oder Raise danach kommt: Swiftcast ist bereit oder läuft schon, oder „Hard-cast raise“ lässt das Hartwirken zu und er steht.
Nur dann gibt er auch die letzte Ladung her („Reserve the last charge for raise“). In welchem Webfenster sie geht: Konzept 11, „Thin Air vor der
Wiederbelebung, wo es ihr keine Zeit nimmt“. *Ohne diese Bedingung* ging bei jedem Toten eine Ladung hinaus,
auch während Swiftcast noch bis zu 40 s abklang und das Hartwirken gesperrt war: Der nächste Angriff verbrauchte Thin Air, und die
Wiederbelebung danach kostete 2400 MP. Die letzte Ladung fiel dagegen erst, wenn Raise schon als nächster GCD feststand, also nie im
Einschub vor Swiftcast. *Verworfen:* Upstreams Fassung (7.5.8.36), die Thin Air an Swiftcast als nächsten GCD bindet: Swiftcast steht
hier erst im letzten Einschub vor dem GCD fest (Konzept 11, „Im späten Webfenster, nicht im ersten“); Thin Air nähme ihm dann den Platz,
und die Wiederbelebung käme einen GCD später. Übernommen ist ihr Gedanke, die Folge zu fragen statt nur den Toten. *Preis:* Wird das Mitglied
im letzten Augenblick von einem anderen Heiler wiederbelebt, ist die Ladung wie bisher für den nächsten Zauber verbraucht.

**Eine Lilie statt einer frühen Dia im Laufen** (A933; allgemeine Regel: Konzept 03,
„C6 · Zaubernde, wenn kein Zauber startbar ist“). Was gilt: Kann im Laufen kein Zauber starten, nimmt der Weißmagier
eine Lilie (Rapture vor Solace) statt einer Dia vor ihrer Zeit, solange mindestens zwei Lilien bereitliegen
(eine bleibt), weniger als drei Blutlilien stehen (sonst brächte die Lilie keine; „Eine Lilie bei voller Blutlilie“) und kein angekündigter Raidwide die Lilie für
die Heilung danach hält (`HealForResourceWaitsForAreaHit`, A292). Option
„Use a lily instead of an early Dia while moving", ab Werk an. Grund: Die Lilien wachsen unterhalb ihrer Grenze stetig
nach; was im Laufen gezogen wird, fehlt nicht der Heilung, sondern wird später nicht an der Grenze abgeworfen. Im Kampf:
Eine Lilie im Laufen ersetzt eine Dia-Erneuerung mit 25 s Rest. Diese bringt 85 Potenz direkt und spart 5/30 einer
Erneuerung im Stand, die dann ein Glare III statt einer Dia wird (5/30 × (350 − 85) = 44), zusammen rund 130; die Ticks
laufen mit und ohne frühe Erneuerung durchgehend (Konzept 03, „Ein DoT vor seiner Zeit“). Der Abwurf an der Grenze, der
sonst im Stand einen Glare III (350) ersetzt hätte, entfällt; drei Lilien und Misery wiegen vier Glare III auf (1400
gegen 4 × 350, The Balance, Skills Overview 7.4, gelesen 19.11.2026; Dia 85 direkt und 85 je Tick über 30 s, Glare III
350, Job-Guide White Mage, 16.12.2026). Netto rund 220 Potenz je Bewegungs-GCD, und Afflatus Rapture heilt dabei die
Gruppe. The Balance: Lilien „can cover the majority of movement requirements in any fight", die frühe Dia-Erneuerung ist
„for when you are truly out of options" (Basic Guide 7.3). Preis: Nach dem Laufen liegt eine Lilie weniger bereit;
braucht die Gruppe binnen 20 s mehr als die verbliebenen, heilt Cure II statt einer Lilie (1000 MP, im Stand).
*Unter Stufe 74* gibt keine Lilie eine Blutlilie, und Misery fehlt: Die Lilie bringt dort keinen Schaden und verdrängt rund 85 Potenz der frühen
Erneuerung (Aero II 50 direkt, 5/30 eines ersparten Füllers). Sie geht deshalb im Laufen nur, wenn jemand Heilung braucht (über die Heilflaggen und die Füllheilung, der
der frühe DoT weicht); sonst geht der frühe DoT.
*Bleibt nur die frühe Dia*, gilt für sie die MP-Waage aller Heiler (Konzept 03, „C6 · Zaubernde, wenn kein Zauber startbar ist“).

**Eine Lilie bei voller Blutlilie (A1852).** Stehen drei Blutlilien, lässt das Spiel Afflatus Solace und Afflatus Rapture weiter zu; es kommt nur
keine Blutlilie dazu (43 Mitschnitte: in 24 von 1.802 Folgen zwischen zwei Afflatus Misery fielen vier oder fünf Lilien; der Wirktext nennt als Bedingung allein die Lilie). Was gilt:
Braucht jemand Heilung, geht Misery zuerst und die Lilie einen GCD später, denn beide sind Sofortzauber: Sie landet rund 0,5 s nach einem jetzt
begonnenen Cure II, kostet kein MP, und ihre Blutlilie bleibt erhalten. Sofort geht die Lilie, wenn ein Mitglied in der kritischen Klasse
steht (Konzept 07), wenn ein angekündigter Treffer eines der geheilten Mitglieder dorthin brächte, bevor die Heilung nach Misery sicher noch kommt (A1863), wenn der Spieler die Heilung befiehlt oder wenn Misery kein Ziel hat. *Im Kampf:* High-End, drei Blutlilien warten auf das Schadensfenster, der Tank fällt
auf 20 %, der Weißmagier läuft: Er bekommt Afflatus Solace. Wäre die Lilie bei voller Blutlilie gesperrt, bliebe nur Regena, im Stand Cure II nach 2 s Wirkzeit. Die Entscheidung trifft `MiseryBeforeLily`.
*Der angekündigte Treffer (A1863):* Ein Schadensausteiler steht auf 40 %, ein gemessener Raidwide über 45 % schlägt in 2,4 s ein: Ginge erst Misery, käme die
Lilie nach dem Treffer, und er stürbe. Gefragt wird dieselbe Erkennung wie beim letzten Ausweg (Konzept 07, „Der letzte Ausweg“): jeder Wurf und jede
Vorhersage bis zwei GCDs voraus, zusammengerechnet gegen die Gesundheit des Mitglieds, ein Treffer unbekannter Größe zählt als Gefahr. Wer unverwundbar ist,
zählt bei einem Treffer nicht, bis der Schutz ausläuft (A1873): Unter Heiligem Boden fällt ein Tankbuster auf den Tank ohne Wirkung, und die Blutlilie verfiele umsonst.
Ein Verhängnis, das nur volle LP lösen, zählt trotz Unverwundbarkeit (A1876): Es tötet mit seinem Ablauf, nicht durch einen Treffer, und die Lilie nach Misery käme erst dann. Zwei GCDs, nicht einer: Die Heilung vor
einem kleineren Flächentreffer schließt einen GCD vor dem Einschlag, und die Lilie nach Misery käme dann nicht mehr. Autoangriffe zählen hier nicht gesondert, weil die
kritische Klasse den gemessenen Verlauf schon bis zur nächsten Heilung vorausrechnet; sonst ginge am Tank, den immer jemand angreift, nie Misery zuerst.
Ein Mitglied mit vollen LP zählt nicht, denn ihm bringt die Heilung vor dem Treffer nichts.
*Ohne Heilbedarf keine Lilie (A1864):* Drei Zweige setzen eine Lilie, ohne dass jemand Heilung verlangt: das Auslaufen von Confession, die Pause ohne Ziel und der
Lauf ohne startbaren Zauber. Sie verlangen weniger als drei Blutlilien, denn ihre Lilie soll eine bringen. Im Auslaufen von Confession hielte Misery sonst nicht bis zum
Schadensfenster, und Afflatus Rapture folgte ihr nicht mehr, weil der Status dann schon weg ist. In der Pause bringt die Lilie bei drei Blutlilien nichts: Wächst sie bis zur Rückkehr des
Bosses nach, ist der Stand derselbe, sonst fehlt ein Drittel der nächsten Misery. *Preis:* Im Notfall
entfällt ein Drittel einer Misery (rund 470 Potenz); ohne Notfall geht Misery in High-End vor ihrem Schadensfenster (einige Prozent davon), spart
aber den GCD, den Cure II kostete. *Verworfen:* die Lilie immer sofort – sie kostet jedes Mal die Blutlilie; die Sperre auch ohne Not behalten – sie kostet je Heilung einen Schadens-GCD.

**Afflatus Misery am Ende eines Kampfs (A1298).** In High-End-Inhalten hält die Opener-Option Misery für Buffs oder
Presence of Mind. Fällt das Ziel, bevor Presence of Mind wieder bereit ist, kommt kein solches Fenster mehr, und Misery
geht sofort; sonst starb der Boss mit einer vollen Blutlilie, und ihre 1400 Potenz entfielen. Grundlage ist die
gemessene Restzeit des Ziels gegen die Restabklingzeit; ohne Messung wartet Misery wie zuvor. Preis einer zu kurz
geschätzten Restzeit: ein Misery außerhalb der Buffs, also einige Prozent seines Schadens. Ausgeschlossen: eine feste
Schwelle („stirbt bald“), weil sie den Zeitpunkt nicht kennt, zu dem das letzte Fenster vorbei ist, und das Halten ganz
abzuschaffen, weil es im laufenden Kampf den Buff bringt.

**Welche Buffs Misery und Polyglot meinen (A1457).** Ein Raidbuff eines anderen auf dem Spieler oder am Ziel genügt, ebenso
die eigene Tinktur (`DamageWindowOpen`; Konzept 03, „K3 – Fenster der Gruppe am Spiel messen“). Alle Raidbuffs der Gruppe
zugleich zu verlangen, verfehlt das Fenster in 63 % der Burstphasen; Misery ging dann erst mit Presence of Mind oder an der
vollen Lilienleiste, die Polyglot-Stapel ohne Ley Lines erst am Überlauf, beide oft ohne jeden Buff. Dasselbe Fenster gilt
beim Schwarzmagier für die Stapel im Burst („Bewegung“ und Überlauf unverändert). Preis: Misery ist ein einziger GCD und geht
unter dem ersten Buff; liegen Sekunden später drei übereinander, fehlen ihm deren je rund 5 %. Bringt niemand einen Raidbuff
mit, ändert sich außer unter der eigenen Tinktur nichts. Ausgeschlossen: auf den nächsten Buff zu warten, weil er in Zufallsgruppen keinem Takt folgt.

### AST

```
Hook-Profil
  GCD     CountDown · GeneralGCD · HealAreaGCD · HealSingleGCD · RaiseGCD
                    · DefenseAreaGCD · DefenseSingleGCD
  oGCD    Emergency · General · Attack · DefenseArea · DefenseSingle · HealArea · HealSingle
  Flags   CanHealSingleSpell · CanHealAreaSpell · DisplayRotationStatus

GeneralGCD
  ├ 0  Kurzschluss    Swift + Raise → base
  ├ 1  Abwehr         Macrocosmos in eine gelernte Trefferserie, auch ohne Flag der Flächenabwehr
                      (Konzept 08, A468, A1606; Einstellung MacrocosmosOnSeries)
  ├ 2  Sustain        TrySustainAspectedBeneficOnTank
  ├ 3  AoE            Gravity II → Gravity          (Level-Kette);
                      fälliger DoT zuerst, wo er mehr bringt (Konzept 03, „Fälliger DoT vor dem Flächenzauber“)
  ├ 4  DoT            Combust III → II → Combust    (Level-Kette)
  ├ 5  Filler         Fall Malefic → IV → III → II → Malefic  (Level-Kette)
  └ 6  Bewegung       Combust vor seiner Zeit, wenn kein Zauber startbar ist (Konzept 03,
  „C6 · Zaubernde, wenn kein Zauber startbar ist“, A603)
```

Die flachste Heiler-Leiter: nach Macrocosmos und dem Tank-Sustain drei reine Level-Ketten hintereinander, keine
Ressourcenlogik in `GeneralGCD` (Karten laufen komplett über oGCD-Slots).

**Neutral Sect und Horoscope vor Stufe 96** (A1549). Neutral Sect (Stufe 80) legt auf Aspected Benefic und auf den Flächenzauber eine
Barriere, auf diesen 125 % der Heilung für 30 s. Der Wirktext der Endstufe nennt Helios Conjunction; bis Stufe 95 steht an seiner Stelle
Aspected Helios (consolegameswiki „Neutral Sect“, wörtlich gelesen am 24.12.2026). RSR wirkt deshalb in der Flächenabwehr unter Neutral Sect
bis Stufe 95 Aspected Helios, sonst träfe der angekündigte Flächentreffer die Gruppe ohne Barriere, und die 120 s Abklingzeit brächten nur den
Heilbonus. Ebenso geht Horoscope (Stufe 76) vor Aspected Helios: Dessen Wirkung hebt es von 200 auf 400 Potenz, wie die von Helios und Helios Conjunction.
Preis: ein Heilzauber statt eines Angriffs je angekündigtem Treffer unter Neutral Sect, wie ab Stufe 96. Aspected Helios fragt dabei wie
Helios Conjunction nicht nach zwei Mitgliedern in Reichweite: Die Barriere trägt auch der Astrologe allein.

*Wann ein Zauber unter Neutral Sect als Abwehr zählt* (A1829). Die Barriere auf Aspected Benefic hält 250 % der Heilung, 625 Potenz; ohne
Neutral Sect ist der Zauber ein HoT und hält nichts auf.
- *Ein Tankbuster:* Aspected Benefic geht als Abwehr, solange Neutral Sect wirkt oder eben gedrückt ist, auf ein Ziel ohne diese Barriere
  (Status 1921), auch wenn der HoT dort schon läuft. Gedrückt wird Neutral Sect für einen Tankbuster nicht: Die 120 s gehören dem
  Flächentreffer, an dem die Barriere jeden deckt, und dem Sun Sign danach; den Tank decken Exaltation und Celestial Intersection.
- *Ein Flächentreffer:* Der Flächenzauber geht einmal und wieder, wenn die Barriere auf dem Astrologen weg ist. Eine zweite auf die
  unverbrauchte ersetzt sie nur.
- *Im Kampf:* Neutral Sect ist bereit, ein Tankbuster ist angesagt. RSR greift weiter an und legt Exaltation; ein Aspected Benefic kostete
  einen Angriff (270 Potenz) und ließe den Treffer unvermindert durch.

**Divination auch im Laufen** (A1603). Divination ist eine Fähigkeit ohne Wirkzeit und legt 6 % auf jeden im Umkreis von 30 y. Sie geht mit
eingeschaltetem Burst, sobald sie bereit ist, auch in Bewegung. Eine Sperre im Laufen schob sie hinter das Ende des Wegs und damit
aus dem Fenster der Gruppe, und mit ihr Oracle, Lord of Crowns und die Karten. *Preis:* Ein Mitglied, das beim Verteilen weiter als 30 y vom
Astrologen steht, verpasst die 6 %; in der häufigsten Arena (40 y im Quadrat) geht das nur aus gegenüberliegenden Ecken, beim Warten auf den Stillstand ebenso.

**Collective Unconscious ohne Sperre ab Werk** (`AstlockCasting`, ab Werk aus). Die Minderung (−10 %, 10 s) vergibt das
Spiel beim Wirken; sie bleibt nach dem Abbruch, der Kanal verlängert nur das Regen. Eine Sperre bis zum Treffer hielte
dafür auch die GCD-Heilungen des Astrologen zurück. Ohne Sperre verliert er nur Regen; deshalb steht sie ab Werk aus.
Eingeschaltet hält sie wie beim Paladin (PLD, „Passage of Arms hält bis zum angekündigten Treffer“). Belege zur
Minderung: Konzept 14, „Wo Angriff die Abwehr beendet: die Kanäle“.

### SGE

```
Hook-Profil
  GCD     CountDown · GeneralGCD · HealAreaGCD · HealSingleGCD · RaiseGCD
  oGCD    Emergency · General · Attack · DefenseArea · DefenseSingle · HealArea · HealSingle
  Flags   CanHealSingleSpell · CanHealAreaSpell · DisplayRotationStatus

GeneralGCD
  ├ 0  Kurzschluss    Swift + Raise → base
  ├ 1  Reaktiv        DoEukrasianPrognosis II / Prognosis / Diagnosis
  ├ 2  Zustand        Party-/Tank-Scan (Pneuma)
  ├ 3  Ressource      Phlegma (Ladungs-Overcap, in Bewegung und im Rudel auch die letzte), nicht unter Eukrasia
  ├ 4  Bewegung       Toxikon bei IsMoving; Eukrasian Dosis vor ihrer Zeit als Eukrasia-Ziel, wenn kein Zauber startbar ist (A603)
  ├ 5  AoE            Eukrasian Dyskrasia → Toxikon, wo es mehr bringt → Dyskrasia;
                      fälliger DoT zuerst, wo er mehr bringt (Konzept 03, „Fälliger DoT vor dem Flächenzauber“)
  ├ 6  DoT            Eukrasian Dosis III → II → Dosis  (Level-Kette)
  ├ 7  Filler         Toxikon, wo es mehr bringt → Dosis
  └ 8  Leerlauf       Eukrasia außerhalb Kampf / ohne Ziel, Anti-Brick
```

Einziger Heiler mit einem zweistufigen Cast-Modell (Eukrasia + Folgeaktion). Das erzwingt eine eigene Vorstufe
(`_EukrasiaActionAim`), die kein anderer Job kennt — die acht Stufen sind größtenteils diesem Modell geschuldet. Einen
eigenen Sustain-Zweig für Eukrasian Diagnosis auf dem Tank gibt es nicht. Die Barriere im Pull läuft über die gemeinsame
Heilerregel `TryPullUpkeepOnTank` als Eukrasia-Ziel in Stufe 1 (`PullBarrierDue`, Option `UsePreEukrasianDiagnosis`, ab
Werk an). Regel, seine Vorgabe und ihr Preis: Konzept 02, „Pflege auf dem Tank im Pull“ und „Was die Erneuerung im
Kampf kostet“.

**Krasis vor der Sofortheilung am Tank (A1298).** Krasis erhöht Heilungen am Ziel um 20 %, 10 s lang, alle 60 s. Es
ging nur vor einem Heilzauber der GCD; solange die Sofortheilungen reichen, wirkt der Weise keinen, und Krasis blieb den
Kampf über liegen. Jetzt geht es auch vor Taurochole und Druochole, wenn der Tank unter „Health threshold tank party
member needs to use Krasis“ steht und die Heilung ihm gilt.
- *Im Kampf:* Taurochole (700 Potenz) gewinnt 140, dazu jede Kardia-Heilung im Fenster ein Fünftel. Preis: ein Einschub,
  und die Heilung kommt einen Einschub später, höchstens einen GCD.
- *Nicht in Gefahr:* Steht der Tank in der kritischen Klasse (Konzept 07), geht die Heilung zuerst; ein Einschub Verzug
  wiegt dort schwerer als ein Fünftel mehr.
- *Ausgeschlossen:* für jedes Mitglied – die Schwelle dafür liegt bei 30 %, dort zählt der Zeitpunkt; ohne Schwelle –
  dann läge Krasis auf Abklingzeit, wenn der Tank es braucht.
- *Falsifikation:* (1) *Kein Defekt:* Der alte Zweig verlangt Pneuma, Diagnosis oder Prognosis als nächste GCD; belegt am
  Code. (2) *Option falsch*, weil Krasis dann vor Pneuma fehlt? Pneuma heilt mit 600 Potenz und steht alle 120 s bereit;
  jeder zweite Einsatz von Krasis bleibt dafür frei. (3) *Ausgeliefert, und nichts ändert sich?* Unter Stufe 86, über
  der Schwelle oder ohne Addersgall.

**Toxikon, wo es mehr bringt als der Füllzauber (A1302).** Jede ganz aufgezehrte Eukrasian Diagnosis, auf wem auch immer, gibt einen
Addersting, die Barriere der Eukrasian Prognosis nur auf dem Weisen selbst; höchstens drei, und drei stehen zu Beginn
des Inhalts bereit (Job-Guide, 31.12.2026; The Balance, Sage Basic Guide); Toxikon ist sofort und kostet kein MP. Die
Rotation gab es nur im Laufen aus. Im Rudel fällt
dort aber Dyskrasia, das selbst sofort ist: Die Stiche blieben voll liegen, und mit der Barriere, die RSR im Pull auf dem
Tank hält, verfiel jeder weitere.
- *Zahlen* (Wirktexte, xivapi 24304, 24316, 24297, 24315, 24312, 23.12.2026): Toxikon II 380 am ersten Ziel, 190 an jedem
  weiteren; Dyskrasia II 170 je Ziel; Dosis III 380. Zwei Ziele 570 gegen 340, drei 760 gegen 510, fünf 1140 gegen 850,
  acht 1710 gegen 1360. Auf Stufe 72 bis 81 (300/150 gegen 160) führt Toxikon bis vierzehn Ziele, auf 66 bis 71 (240/120 gegen 160) nur bei zwei; bei drei steht es gleich.
- *Was gilt* (`SGE_Reborn.ToxikonOver`): Anstelle von Dyskrasia oder Dosis geht Toxikon, sobald es auf die Ziele, die es
  trifft, mehr Potenz bringt. Bei Gleichstand – ein Ziel, ab Stufe 82 – nur mit drei Stichen, solange eine eigene
  Barriere steht, deren Verzehr einen Stich gibt (Eukrasian Diagnosis auf einem Mitglied, Eukrasian Prognosis auf dem
  Weisen): Er gäbe sonst keinen Stich mehr. Die DoTs gehen vor. Ein Einzelziel-Zauber führt in RSR
  keine Liste der Getroffenen (`TargetResult.AffectedTargets` ist leer); Dosis zählt deshalb als ein Ziel.
- *Rücklage für das Laufen:* keine im Rudel. Ein im Laufen gesparter Stich bringt am Boss 380 statt nichts oder 210 mehr
  als Dyskrasia II, im Rudel 230 bis 350 mehr und sofort; und das Rudel füllt nach. Am einzelnen Ziel bleiben zwei Stiche
  für das Laufen liegen.
- *Optionen:* (0) nur im Laufen – verliert im Rudel je Stich 230 bis 350 Potenz. (1) Upstreams `BeirutaSGE`: ab zwei
  Zielen, sonst mit drei Stichen unter eigener Barriere. Derselbe Gedanke mit fester Zielzahl. (2) Gewählt: der Vergleich
  der Potenzen, der auf jeder Stufe stimmt.
- *Falsifikation:* (1) *Kein Defekt?* Nur, wo der Weise ständig läuft. (2) *Falsch,* weil Kardia weniger heilt? Beide
  lösen dieselbe Heilung (170) aus. (3) *Ändert nichts?* Nach den drei vom Beginn gibt es ohne aufgezehrte Barriere keinen Stich; im Pull hält RSR
  sie ab Werk auf dem Tank.

**Phlegma vor dem Flächenschaden, nach Pneuma, nicht unter Eukrasia (Upstream 6840fe963, A1054).** Upstream hat Phlegma
hinter Eukrasian Dosis und Dyskrasia geschoben, damit der erste GCD nach dem Countdown die Eukrasian Dosis ist, auf die
der Countdown Eukrasia setzt. Im Rudel hätte das Phlegma ganz verdrängt: Dyskrasia II geht, sobald genug Gegner in 5 y
stehen, und Phlegma kam nie an die Reihe, seine Ladungen liefen über. Phlegma III trifft mit 690 Potenz das Ziel und mit
345 jeden Nachbarn, Dyskrasia II mit 170 jeden Gegner (Wirktexte, xivapi `ActionTransient` 24313 und 24315, 13.12.2026);
bei drei Gegnern sind das 1380 gegen 510 je GCD, verloren alle 40 s eine Ladung. Phlegma steht deshalb vor Toxikon und
Dyskrasia und wartet nur, solange Eukrasia schon aktiv ist: Dann geht zuerst die eukratische Aktion, für die Eukrasia
gesetzt war, und kein Eukrasia verfällt. Die Pneuma-Abfrage der Gruppe und des Tanks steht vor Phlegma, wie Upstream sie
gestellt hat: Heilung vor Schaden. Ausgeschlossen: Upstreams Reihenfolge unverändert (kostet im Rudel jede Ladung),
Phlegma vor der eukratischen Aktion (legt den DoT des Countdowns einen GCD später und zöge Phlegma vor Pneuma). Mit
Countdown wartet auch die Barriere des Pulls (`PullBarrierDue`) diesen einen GCD, weil Upstreams Countdown das
Eukrasia-Ziel bis zur Eukrasian Dosis festhält; sie gilt einem Rudel am Tank, und ein Countdown geht meist einem Boss
voraus.

*Im Rudel geht auch die letzte Ladung (A1603):* Sobald Dyskrasia genug Gegner trifft, bleibt keine Ladung für die Bewegung zurück. Dyskrasia
ist selbst sofort; im Rudel läuft der Weise ohne leeren GCD, und die Rücklage hat dort keinen Zweck. Bei drei Gegnern bringt die Ladung
1380 statt 510 Potenz, bei fünf 2070 statt 850. *Preis:* Beginnt der Boss, bevor die Ladung zurück ist (40 s), fehlt ihm eine: höchstens ein
Phlegma statt eines Dosis III, 310 Potenz, gegen 870 im Rudel. *Verworfen:* Upstreams Weg (7.5.8.36), Phlegma und Toxikon ein zweites Mal vor
Dyskrasia abzufragen: Phlegma steht hier schon davor, und Toxikon entscheidet der Vergleich der Potenzen („Toxikon, wo es mehr
bringt als der Füllzauber“). Ebenso die letzte Ladung unter allen Raidbuffs der Gruppe (Konzept 03, „Eine zurückgehaltene Ladung im Fenster
der Gruppe, wenn der eigene Verstärker fehlt“).

Unter Eukrasia geht keiner der Grundzauber, die Eukrasia umwandelt (Dosis I–III, Diagnosis, Prognosis, Dyskrasia I–II;
`ActionCheck`, Upstream 7.5.8.11, 38afb1730; A971): Das Spiel macht aus dem gedrückten Grundzauber die eukrasische
Fassung, ein Dosis III unter einem Eukrasia, das für eine Barriere gesetzt war, legte also Eukrasian Dosis statt der
Barriere. Die Rotation drückt unter Eukrasia die eukratische Aktion selbst (Stufe 1 und Anti-Brick); sie verliert
dadurch nichts.

**Eine Heilung wartet nicht auf einen fälligen DoT (A1781).** Ist Eukrasian Dosis oder Eukrasian Dyskrasia fällig, steht das Eukrasia-Ziel, bevor Eukrasia selbst gewirkt ist. Die Heilungen mit
Wirkzeit gehen dann trotzdem:
- *Ziel ist ein DoT:* Diagnosis und Prognosis gehen vor ihm, wie bei jedem anderen Heiler die Heilung vor dem DoT. Warteten sie, käme die Heilung alle 30 s einen GCD später.
- *Ziel ist eine Barriere:* Sie geht vor. Eukrasia (1,0 s) und die Barriere (1,5 s) brauchen zusammen so lange wie eine Diagnosis und geben 300 Heilung und 540 Barriere statt 450 Heilung
  (Wirktext und Spielblatt, xivapi, gelesen 01.01.2027). Für ein Mitglied der kritischen Klasse gilt das nicht: Die Barriere geht an den Tank, die Diagnosis an ihn.
- *Eukrasia steht schon, und ein Mitglied ist in der kritischen Klasse:* Eukrasian Diagnosis geht sofort auf dieses Mitglied, statt den DoT zu legen. Ohne Wirkzeit ist sie die schnellste Heilung des Weisen ohne
  Addersgall; der DoT folgt einen GCD später.
- *Im Kampf:* Addersgall ist leer, ein Magier steht nach zwei Treffern bei 12 %, und Eukrasian Dosis ist fällig. Ohne die Regel gehen Eukrasia und der DoT hinaus, und die Diagnosis landet 4 s später; mit ihr nach 1,5 s.
- *Preis:* Der DoT setzt je Heilung bis zu einen GCD später wieder ein, bei Eukrasian Dosis III eine Spitze von 90 Potenz.
- *Falsifikation:* (1) *Kein Defekt*, weil Fähigkeiten ihn retten – gilt, solange eine bereit ist. (2) *Option falsch*, weil ein gesetztes Eukrasia verfällt – es geht in die Heilung, und Eukrasia kostet kein Mana.
  (3) *Nichts ändert sich* – solange die Heilungen ohne GCD reichen.

**Kardia folgt der Aggro (A567).** Kardion heilt seinen Träger, wenn der Weise bestimmte Schadenszauber landet (170
Potenz je Treffer; Kardia ist eine Fähigkeit ohne Mana mit 5 s Wiederverwendung, Job-Guide und xivapi, 05.11.2026).
Nach der Liste „Kardia Tank Priority" allein (Upstream: Paladin, Krieger, Revolverklinge, Dunkelritter) ginge Kardion
auf den ersten Tank in Haltung und bliebe dort, solange irgendein Mitglied das eigene Kardion trägt – auch nach einem
Tankwechsel, auf dem Tank, der keinen Schaden mehr nimmt. Seine Vorgabe (Konzept 07, „Vorgabe des Auftraggebers"):
Hält der Tank die Aggro, hat er die Heilpriorität; hält sie der Heiler, muss der Heiler überleben; sind mehrere betroffen, entscheidet die
Schadensrate.
- *Was gilt:* Kardion geht auf das lebende Mitglied, auf das die Gegner mit den meisten maximalen LP zielen: je Mitglied
  deren Summe; bei gleicher Summe entscheidet ihre gemessene Gefahr je Sekunde (`EnemyDanger.Rate`). Zielt dieses Gewicht einen GCD lang auf
  ein anderes Mitglied als den Träger, setzt RSR Kardia neu. Zielt kein Gegner auf ein Mitglied, und bei Gleichstand, gilt
  die Liste. Allein bleibt Kardion beim Spieler, ohne Tank bei Nahkämpfern und anderen (Upstream).
- *Nicht-Tanks mit Aggro (A1362):* Ein Heiler oder Schadensausteiler, auf den mehr Gefahr zielt als auf jeden Tank, bekommt Kardion ebenso: Der Tank
  ist gerade wiederbelebt oder ohne Haltung, oder ein Mitglied ist im Wall-to-Wall vorausgelaufen. Für ihn zählt ein Gegner nicht, der gerade
  wirkt: Für einen gezielten Zauber wendet sich ein Boss einem beliebigen Mitglied zu und danach wieder dem Tank; Kardion
  liefe sonst jedem solchen Zauber nach. Zählt niemand, bleibt es liegen. Gemessen (27 Mitschnitte bis 22.12.2026): 24-mal
  kehrte ein Gegner nach dem Zauber zum vorigen Ziel zurück, fast nur Bosse; kleine Gegner blieben 79-mal beim neuen Ziel –
  dort ist die Zuwendung ein echter Wechsel der Aggro. *Preis:* Ein kleiner Gegner, der wirkend zu einem Nicht-Tank
  wechselt, zählt für ihn erst nach dem Ende des Wirkens.
- *Warum die maximalen LP und nicht der gemessene Schaden:* Gefragt ist, wer in den nächsten Sekunden den meisten Schaden
  nimmt (seine Vorgabe: die Schadensrate entscheidet). An 1.268 Zeitpunkten mit Gegnern auf mehreren Mitgliedern (18 von
  27 Mitschnitten bis 22.12.2026, ohne Crucible) fielen in den nächsten 10 s auf das gewählte Mitglied, gemessen am
  meistgetroffenen: nach maximalen LP 84 %, nach gemessener Gefahr 80 % (Unterschied 90 %: 1,6 bis 5,4 Punkte; 15
  Mitschnitte besser, 3 schlechter). Ein Gegner trifft in wenigen Sekunden zu selten, als dass seine bisherigen Treffer
  ihn besser beschreiben als seine Größe. *Verworfen:* maximale LP als Vorwissen, vom gemessenen Schaden über 5 bis 160 s
  berichtigt (81 bis 83 %); der größte Gegner allein (81 %, er übergeht das Rudel); die Wurzel der LP (84 %, kein
  Unterschied). *Preis:* Ein kleiner Gegner, der weit über seine Größe trifft, zieht Kardion nicht zu seinem Ziel; das
  tragen die Heilschwellen, die den Verlauf jedes Mitglieds lesen.
- *Nur ein erreichbares Mitglied:* Steht das Mitglied mit der Aggro außer Reichweite (30 Yalm) oder Sicht, bleibt ein liegendes
  Kardion, wo es ist, und RSR setzt um, sobald er erreichbar wird. Liegt noch keines, geht es nach der Liste an einen
  erreichbaren. Ohne diese Prüfung wählte RSR Kardia auf den Unerreichbaren, das Spiel lehnte ab, und das Webfenster
  fehlte Rhizomata, Soteria oder einer Heilung.
- *Im Kampf:* Der Tank steht nach der Wiederbelebung ohne Haltung auf, acht Gegner schlagen den Weisen. Einen GCD später heilt jede Dosis und
  jede Dyskrasia, die Kardion auslöst, den Weisen um 170 Potenz statt den Tank, den niemand schlägt. Holt der Tank die Gegner zurück, folgt Kardion ihm nach
  einem GCD. Preis: zwei Webeplätze.
- *Im Kampf:* Zwei Tanks, der Paladin hält den Boss, der Krieger übernimmt nach dem ersten Tankbuster: Kardion wechselt
  einen GCD nach der Übernahme auf den Krieger. Nach der Liste allein heilte es weiter den Paladin, der nun nichts mehr
  nimmt, und der Krieger lebte von den Heilschwellen allein.
- *Gegenthese 1:* Ein Tankbuster auf den Nebentank zieht Kardion nicht mit – der Boss zielt dabei weiter auf den, der
  die Aggro hält. Nicht widerlegt, Preis benannt: Kardions Heilung fehlt dem Nebentank für diesen einen Treffer; die
  Abwehr des Tankbusters (Konzept 09, „Gemessener Tankbuster: das geringste Mittel“) und die Heilschwellen tragen ihn.
- *Gegenthese 2:* Ein Wechsel hin und her bei jedem kurzen Zielwechsel des Bosses. Widerlegt: Der neue Tank muss die
  Aggro einen GCD lang halten, und Kardia hat 5 s Wiederverwendung; ein Wechsel kostet nur einen Weave-Platz.
- *Gegenthese 3:* Ein Mitspieler-Weiser legt sein Kardion auf denselben Tank. Unverändert: Ein Tank mit fremdem
  Kardion wird nur genommen, wenn der andere die Aggro nicht hält; mit ihr hat die Aggro Vorrang – zwei Kardion auf dem
  Tank, der Schaden nimmt, heilen beide.
  - *Optionen:* (0) Nullvariante: die Liste allein (Upstream) – Kardion bleibt nach dem Tankwechsel auf dem Tank, der
  nichts mehr nimmt. (A) Gebaut: das lebende Mitglied, auf das die Gegner mit den meisten maximalen LP zielen, mit einem GCD Bestätigung.
  (B) Das Mitglied, das gerade den meisten Schaden nimmt, gleich welcher Rolle: Kardion folgte jedem Raidwide-Ausreißer
  und jedem Tankbuster auf den Nebentank, und Kardia (5 s) wechselte öfter, als die Heilung je Treffer (170) einbringt.
  (C) Nur das Ziel des Bosses: Im Rudel ohne Boss gälte die Liste, auch wo der andere Tank die meisten Gegner hält.
  *Abwägung im Kampf:* (A) stärkt: Kardion heilt den Tank, der den Schaden nimmt, einen GCD nach der Übernahme.
  Schwäche: Beim gezielten Zauber eines Bosses auf ein Mitglied zieht Kardion nicht mit. Chance: Die LP der Gegner
  stehen ab dem ersten Bild fest. Bedrohung: der Tankbuster auf den Nebentank (*Gegenthese 1*). (0) heilt nach dem Wechsel den
  Falschen, (B) zerstreut Kardion über Ausreißer, (C) verfehlt das Rudel. Es überwiegt (A). *Falsifikation:* (1) *Kein
  Defekt mit der Liste:* widerlegt im *Im Kampf*-Beispiel. (2) *Option falsch:* *Gegenthese 1*, Preis benannt. (3)
  *Ausgeliefert, und nichts ändert sich?* Allein, und solange die Gegner beim Träger bleiben.

**Druochole bei drei Stapeln Addersgall, Kerachole, wo die Gruppe Schaden nimmt** (A1650). Bei drei Stapeln steht die Uhr des nächsten: Jede Sekunde dort verschiebt alle
weiteren Stapel, je 20 s einen, also 7 % MP und eine Heilung mit 600 Potenz (Wirktext 24296). Im Kampf fällt Druochole deshalb, sobald drei Stapel stehen, auf das
Heilziel, sonst auf den Weisen – das zweite nur, solange ihm MP fehlen. Ist niemand verletzt und das MP voll, bleiben die drei stehen: Dann brächte der Einsatz
nichts. Vor einem angekündigten Flächentreffer wartet er bis nach dem Treffer (Konzept 08, „Eine Heilung, die nur gegen Ressourcenüberlauf fällt“).
*Kerachole statt Druochole:* Jede der vier Addersgall-Aktionen löst die Uhr und gibt 7 % MP. Kerachole gibt jedem in 30 y 500 Potenz über 15 s und 10 % weniger
Schaden, Druochole einem 600. Es geht deshalb vor (`KeracholeForFullGauge`), wenn mindestens zwei Mitglieder in seinem Umkreis verletzt sind (ab Stufe 78, vorher heilt es nicht, und nur
mit „Use Kerachole as a heal when applicable“) oder mindestens so viele Gegner den Tank angreifen, wie Dyskrasia verlangt – es sei denn, ein Flächentreffer ist in seiner
Abklingzeit (30 s) angekündigt oder vorhergesagt, oder eine gelernte Serie läuft: Dann bleibt es für ihn, und der Stapel geht in Druochole. *Preis:* Ein unangekündigter
Treffer in diesen 30 s trifft ohne Kerachole; Holos, Panhaima und die Barrieren bleiben. The Balance (Sage, Skills Overview): „this should be your go-to ability for incoming AoE damage“.
*Gemessen* (29 Mitschnitte): Der Leistenwert des Weißmagiers, dessen Lilien gleich gebaut sind, zeigt nach dem Einsatz der dritten Lilie in 183 von 183 Fällen eine Uhr bei 0, auch
nach 236 s Wartezeit; beim Weisen kam in 3083 Einsatzfolgen nach voller Leiste keine früher, als es mit stehender Uhr geht. *Preis:* Im Notfall stehen für höchstens 20 s
zwei Stapel statt drei; Rhizomata gibt bei höchstens einem Stapel einen dazu. The Balance (Sage Basic Guide, 29.09.2026)
rät zu freizügigem Einsatz ohne zwingenden Bedarf. *Verworfen:* erst ausgeben, wenn der nächste innerhalb eines
GCD kommt – die Bedingung tritt bei stehender Uhr nie ein, und der Weise ließ seine Stapel liegen; schon bei zwei Stapeln kurz vor dem dritten – gleicher Ertrag, aber für einen
Moment nur ein Stapel. Die Lilien des Weißmagiers haben ihren eigenen Überlaufschutz (`LilyAfterGCD`); die übrigen
Heiler haben keine selbst nachwachsenden Stapel.

### SCH

```
Hook-Profil
  GCD     CountDown · GeneralGCD · HealAreaGCD · HealSingleGCD · RaiseGCD · DefenseAreaGCD
  oGCD    Emergency · General · Attack · DefenseArea · DefenseSingle · HealArea · HealSingle · Speed
  Flags   CanHealSingleSpell · CanHealAreaSpell · DisplayRotationStatus

GeneralGCD
  ├ 0  Kurzschluss    Swift + Raise → base
  ├ 1  Setup          Summon Eos (Pet-Existenz)
  ├ 2  Ressource      MP-Notschwelle
  ├ 3  Schild         Recitation läuft ab, Excogitation klingt ab: kritisches Adloquium auf den Tank (A314)
  ├ 4  Zustand        Party-Scan
  ├ 5  Prognose       Ballpark-TTK
  ├ 6  DoT            Bio-Kette, je Stufe mit Art of War und Broil (Level-Kette)
  └ 7  Bewegung       Ruin II bei Bewegungszeit
```

Vor Stufe 3 steht die Schildkette vor einem vorhergesagten Raidwide („Kritisches Adloquium vor einem vorhergesagten
Raidwide verbreiten“).

**Energy Drain vor Aetherflow und Dissipation (A1298).** Beide verlangen eine leere Leiste; was dann noch liegt, schiebt
sie auf. Energy Drain beginnt deshalb so viele GCDs vorher, wie Ladungen übrig sind – je GCD ein Einschub. Zwei feste GCDs
für jede Zahl ließen bei drei Ladungen keinen Platz für eine andere Fähigkeit und gaben die letzte Ladung einen GCD zu
früh her, in dem sie noch heilen kann.
Vor Dissipation leert er die Leiste nur, wenn Dissipation dann auch geht (`DissipationDue`, A1603): Burst an, Aetherflow abgeklungen,
und die Feenfähigkeiten sind alle verbraucht, der Boss stirbt, oder Chain Stratagem liegt auf dem Ziel („Use Dissipation during burst phases“, ab Werk an) und die
Gruppe braucht die Fee nicht. *Was es kostet:* Dissipation schickt die Fee 30 s fort: kein Embrace, kein Whispering Dawn, Fey Blessing, Fey Illumination, kein Seraph und
kein Seraphism (Job-Guide). Dafür gibt es drei Ladungen, als Energy Drain 300 Potenz, und 20 % mehr Heilung der eigenen Zauber. *Die Gruppe braucht die Fee,* wenn in
diesen 30 s ein Flächentreffer angekündigt oder vorhergesagt ist, eine gelernte Serie läuft (`AreaHitExpectedWithin`) oder jemand unter einer Heilschwelle steht; dann
wartet Dissipation, bis die Feenfähigkeiten abklingen. The Balance (Scholar, Skills Overview): „Avoid using if it forces you or your cohealer to GCD heal.“ *Ohne diese Bedingung* genügte
es, dass Dissipation bereit war: Wartete es auf Chain Stratagem, ging bis dahin jede Ladung sofort in Energy Drain (100 Potenz), und Lustrate,
Indomitability und Excogitation hatten keine. Beide Zweige lesen dieselbe Bedingung. *Preis:* Dissipation wartet unter Chain Stratagem, bis die
restlichen Ladungen verbraucht sind, höchstens drei GCDs seiner 20 s. *Verworfen:* Upstreams Fassung (7.5.8.36), die nur Chain Stratagem
gelten lässt: Dissipation nach verbrauchten Feenfähigkeiten und am sterbenden Boss fände die Leiste dann voll und ginge nicht.

Einziger Heiler mit `SpeedAbility`. `ProtectiveAbility` setzt Seraphism (180 s Abklingzeit) in eine gelernte Serie von
Flächentreffern, auch wenn die Flagge der Flächenabwehr nicht steht – dieselbe Regel wie für Macrocosmos des Astrologen,
Panhaima des Weisen und die Glocke des Weißmagiers, mit derselben Beschränkung und denselben zwei Optionen (Konzept
08, „Reaktive Gruppenheilung in eine Trefferserie: Glockenspiel, Makrokosmos, Panhaima, Seraphenlehre“, Punkt
„Dieselben zwei Optionen bei den anderen Heilern“). Als einziger Heiler ohne Pflege auf dem Tank im Pull: Er hat
keinen Sofortschild (Adloquium hat Wirkzeit), und Stehenbleiben ist erst am Ende des Wall-to-Wall vorgesehen (Konzept
02, „Eine Regel für alle Heiler“).

**Gelehrter: heilen unter der eigenen Barriere (A1853).** Accession, Concitation und Succor heilen die Gruppe (200 Potenz, Accession 240) und legen eine Barriere. Im
Heilpfad zählt die Heilung: Sie gehen auch, wenn der Gelehrte schon eine Barriere trägt, die eigene oder die eines Weisen. In der Abwehr gehen sie nur, wo ihm eine
fehlt. Beide Wege fragen dieselbe Folge (`AreaBarrierSpell`). *Im Kampf:* Ein Raidwide bringt die Gruppe auf 45 bis 55 %. Das erste Concitation hebt sie nicht über die
Heilschwelle und hinterlässt 30 s Barriere; das nächste folgt, bis sie darüber liegt, unter Seraphism ein Accession ohne Wirkzeit je GCD. Hielte die Barriere den Zauber zurück, bliebe
bis zu ihrem Bruch oder Ablauf nur Physick auf einzelne. Emergency Tactics kann so auch vor das zweite treten: Es wird nur gedrückt, wenn der nächste GCD einer der drei ist. *Preis:* je
Zauber 1.000 MP und ein Schadens-GCD, wie bei jedem anderen Flächenheilzauber; die Heilschwelle entscheidet. *Einzelne:* Adloquium und Manifestation gehen weiter nur auf ein
Mitglied ohne Barriere, weil Physick dort mehr heilt (450 gegen 300 und 360 Potenz).

**Deployment Tactics nur mit jemandem, der den Schild bekommt (A597).** Die Aktion verbreitet das Galvanize ihres
Ziels auf die Gruppenmitglieder im Umkreis (Wirktext PvE: „Extends Galvanize effect cast on self or target party member
to other nearby party members"; Aktionsblatt: Wirkradius 30 y, Abklingzeit 120 s, ab Stufe 88 laut Merkmal 90 s; Catalyze verbreitet nur die PvP-
Fassung). Die Zielwahl (`FindDeploymentTacticsTarget`) nimmt das Mitglied mit dem größten Catalyze- bzw.
Galvanize-Schild, wenn sich das Verteilen von ihm aus lohnt (`DeploymentPays`, A1512): Die lebenden Mitglieder im
Wirkradius gewinnen zusammen mehr Barriere, als sie dort schon haben, und seine Barriere überdauert den angekündigten
Flächentreffer.
- *Im Kampf:* Steht der Tank mit dem kritischen Adloquium allein am Boss, die Gruppe weiter als 30 y entfernt, wartet
  Deployment Tactics, statt für niemanden hinauszugehen und beim nächsten Raidwide zu fehlen. Ebenso, wenn die Gruppe
  nach Concitation schon gleich große Barrieren trägt oder die des Tanks vor dem Einschlag endet.
- *Was das Spiel tut* (41 Einsätze aller Gelehrten in 27 Mitschnitten mit gelesener Barriere; Schildanteil und Restzeit
  aus den Zeilen 37 und 38): Eine kleinere Barriere desselben Gelehrten wird durch die größere ersetzt (33 von 33). Eine
  gleich große oder größere bleibt liegen, mit ihrer alten Restzeit (sieben Mitglieder in Reichweite, bei keinem landete
  eine neue). Auf Mitglieder mit der Barriere eines anderen Gelehrten landete nichts (vier in 7 y, aus zwei Einsätzen). Weitergegeben wird die
  Restdauer, nicht 30 s: bei 24,0 s Rest kamen 23 s an, bei 26,1 s 26 s. Für zwei Mitglieder mit kleinerer Barriere in 4 y
  landete nichts, Grund unbekannt.
- *Rechnung:* Ein Mitglied ohne Galvanize gewinnt die ganze Barriere des Ziels, eines mit kleinerer eigener den
  Unterschied, eines mit fremder nichts. Catalyze ist so groß wie Galvanize und wird nicht verteilt, deshalb zählt dort
  der halbe Schild. Concitation (360 Potenz) unter kritischem Adloquium (810 und mehr) lohnt, unter gewöhnlichem (540)
  nicht: Dann kämen 180 je Mitglied an, und die Fähigkeit fehlte 90 bis 120 s.
- *Gegenprobe:* Von 93 Einsätzen mit gelesener Barriere, alle von anderen Spielern, ließe die Regel 88 zu; bei den fünf
  übrigen lag der Zugewinn nach dieser Rechnung unter dem, was die Gruppe schon trug.
*Optionen:* (0) Nullvariante: Upstreams Fassung ohne Zählung – Deployment Tactics geht für niemanden hinaus und fehlt 90
bis 120 s. (A) Mindestens ein anderes lebendes Mitglied im Wirkradius: geht auch auf eine Gruppe unter gleich
großen Barrieren, und nichts kommt an. (B) Nur Mitglieder ohne Galvanize zählen
(Daedalus): Steht jeder unter einem kleineren Schild, wartete Deployment Tactics, obwohl es ihn vergrößert. (C) Nur vor
einem angekündigten Raidwide: ohne BossMod-Modul nie. (D) Gebaut: neue gegen vorhandene Barriere. *Abwägung im Kampf:*
(D) nimmt den Nutzen von (A) und (B) ohne ihren Leerlauf. Schwäche: Trägt ein Mitglied eine fremde Barriere anderer Art
(die eines Weisen, Schwärzeste Nacht), zählt sie als vorhanden, weil das Spiel nur die Summe nennt; dann wartet die
Fähigkeit eher zu lang. Bedrohung: In höchster Not hülfen auch 180 Potenz; dort stehen Sacred Soil, Expedient und
Seraph in derselben Reihe, und deren Wirkung hängt nicht an der Barriere. *Falsifikation:* (1) *Kein Defekt:* widerlegt
am Tank allein am Boss und an den liegengebliebenen gleich großen Barrieren. (2) *Option falsch,* wenn die größere die
kleinere nicht ersetzte: widerlegt, 33 von 33. (3) *Ausgeliefert, und nichts ändert sich?* Ab Werk geht Deployment
Tactics nur mit Catalyze; nach einem kritischen Adloquium auf eine Gruppe ohne oder mit kleinerer Barriere verhält es
sich wie zuvor.

**Baneful Impaction unter den Gruppenbuffs (A1301).** Ein DoT behält die Buffs, die beim Auftragen liegen *[Schätzung:
bekannte Regel des Spiels, der Wirktext nennt sie nicht]*; Baneful Impaction (140 Potenz je 3 s, 15 s, also 700) wirkte
am Boss sofort nach Chain Stratagem, meist bevor die Buffs der Gruppe stehen. The Balance und Icy Veins raten zum Einsatz
unter den Gruppenbuffs (23.12.2026, nur als Suchzusammenfassung gelesen).
- *Was gilt* (`SCH_Reborn.BanefulImpactionDue`, `PartyBuffEndsWithinGcd`): Am Boss geht es, sobald alle Buffs und Debuffs liegen, die diese Gruppe
  hat (`HasBuffs`); spätestens, bevor der erste laufende von ihnen endet – ein Raidbuff eines anderen oder das eigene Chain Stratagem; sofort,
  wenn das Ziel stirbt, bevor ein später Einsatz ausliefe. Allein oder in einer Gruppe ohne eigene Buffs zählt nur Chain
  Stratagem, und nichts wartet. Das Rudel (mehr als drei Ziele) wartet nicht.
- *Optionen:* (0) sofort: verschenkt die Buffs, die ein bis drei GCDs später kommen. (1) Fester Aufschub von 5 s wie
  `BeirutaSCH`: trifft eine Gruppe, die im Takt drückt, sonst weder Buffs noch den frühesten Zeitpunkt. (2) Gewählt: der
  Zustand selbst. (3) Das erste Fenster eines anderen genügt, wie bei Misery: verschenkt, was in den nächsten GCDs noch kommt; Misery zählt einmal, ein DoT hält fest, was beim
  Auftragen liegt. (4) Nur auf alle Buffs warten, sonst auf das Ende von Chain Stratagem: Alle zugleich liegen nur in 37 % der Burstphasen (Konzept 03, „K3 – Fenster der Gruppe am
  Spiel messen“); in den übrigen fiele der DoT, wenn die Buffs, die schon liefen, vorbei sind.
- *Bilanz:* der Gewinn ist der Anteil der Gruppenbuffs an 700 Potenz alle zwei Minuten, klein. Kein laufender Buff geht
  verloren, und der DoT läuft in jedem Fall ganz durch: Impact Imminent (30 s) überdauert Chain Stratagem (20 s).
- *Falsifikation:* (1) *Kein Defekt?* Nur, wenn DoTs sich laufend anpassten. (2) *Falsch,* weil ein Mitglied seinen Buff
  nie drückt? Dann entscheidet das Ende des ersten laufenden. (3) *Ändert nichts?* Allein ja, und das ist gewollt.

**Kritisches Adloquium vor einem vorhergesagten Raidwide verbreiten (A1298).** Sagt BossModReborn einen Raidwide voraus,
liegen Recitation und Deployment Tactics bereit und ist die Zeit ausreichend, geht statt Concitation ein kritisches
Adloquium auf den Gelehrten selbst, und Deployment Tactics verbreitet dessen Galvanize.
- *Im Kampf:* Concitation gibt jedem 180 % einer Heilung von 200 Potenz, also eine Barriere von 360 Potenz. Adloquium
  heilt mit 300 Potenz; unter Recitation ist die Heilung kritisch, und Galvanize beträgt 180 % davon (Job-Guide,
  23.12.2026) – bei einem kritischen Faktor von 1,5 bis 1,6 sind das 810 bis 864 Potenz *[Schätzung: der Faktor hängt an
  der Ausrüstung]*, gut das Doppelte, für dieselbe GCD. Preis: ein Platz für Deployment Tactics, die 200 Potenz
  Heilung von Concitation, die vor dem Treffer auf voller Gruppe überheilt, und Recitation (60 s, unter Stufe 98 90 s): Sie höbe sonst Indomitability nach dem Treffer von 400 auf
  rund 620 Potenz je Mitglied und sparte eine Ladung. Rund 450 Potenz Barriere mehr stehen gegen 220 Potenz Heilung mehr, und nur die Barriere rettet vor dem Treffer.
- *Nicht unter Seraphism:* Dort wird Adloquium zu Manifestation und Concitation zu Accession, und auf beide wirkt Recitation nicht (consolegameswiki, Recitation, 31.12.2026:
  „Recitation will not apply to Manifestation and Accession.“). Die Kette trüge ohne kritische Heilung 648 statt 432 Potenz, brächte dafür einen GCD lang keine Barriere auf die Gruppe;
  dort geht Accession. *Gemessen* (36 Mitschnitte): Adloquium und Concitation verbrauchten Recitation in 113 von 113 Fällen und heilten kritisch; die eine
  Manifestation darunter heilte nicht kritisch und ließ Recitation stehen. RSR drückt Recitation unter Seraphism deshalb auch nicht vor diesen beiden Zaubern, und in
  ihrer letzten Gelegenheit geht dort keine Manifestation auf den Tank: Recitation verfiele ohne Wirkung und fehlte 60 s lang Excogitation und Indomitability, für die sie weiter geht.
- *Zeit:* Die Kette braucht zwei GCDs. In dem GCD, der auf Adloquium folgt, liegt der erste sichere Einschub, weil nach
  2 s Wirkzeit im selben GCD keiner bleibt. In den Mitschnitten folgte Deployment Tactics 0,62 bis 2,18 s auf die Wirkung
  von Adloquium (Median 1,07 s, 990 Fälle, alle Gelehrten). Sie beginnt daher, wenn der Raidwide frühestens nach dem Rest
  des laufenden GCD und zwei weiteren und spätestens einen GCD danach kommt; reicht die Zeit nicht, bleibt es bei
  Concitation. Die Barriere hält 30 s.
- *Woher der Zeitpunkt kommt:* nur aus der Vorhersage von BossModReborn. Ein Wirkbalken von rund 5 s lässt die zwei GCDs
  nicht zu; ohne Modul ändert sich nichts.
- *Zwischen Adloquium und Deployment Tactics* geht kein Concitation: Die kleinere Barriere würde beim
  Verteilen ersetzt; der GCD wäre verschenkt.
- *Option:* „Spread a critical Adloquium before a predicted raidwide“, ab Werk an. Wer Recitation oder Deployment
  Tactics für einen Zeitpunkt im Kampf plant, schaltet sie aus.
- *Optionen im Loop:* (0) Nullvariante: Deployment Tactics ginge nur, wenn zufällig ein Mitglied Catalyze trägt, während die Flächenabwehr offen ist, und läge sonst bereit; die Kette gäbe es nur im Countdown. (A) Die Kette wie beschrieben; gewählt. (B) Auch im Wirkbalken eines Raidwides:
  Kommt Deployment Tactics zu spät, trägt nur der Gelehrte eine Barriere, und die Gruppe steht schlechter da als mit
  Concitation. (C) Ohne Recitation: 540 gegen 360 Potenz, aber dann fehlt Deployment Tactics, wenn Recitation 60 s später
  bereit ist. (D) Auf den Tank statt auf den Gelehrten: gäbe ihm zusätzlich Catalyze, aber wer weiter als 30 y vom Tank
  steht, bekäme nichts, und ein Tank mit fremder Barriere sperrt den Zauber.
- *Falsifikation:* (1) *Kein Defekt:* widerlegt an den Potenzen und daran, dass keine Regel im Kampf Adloquium für
  Deployment Tactics wirkte. (2) *Option falsch*, weil Recitation dann dem Tank fehlt? Excogitation geht auch ohne
  Recitation, sie kostet dann Aetherflow und heilt nicht sicher kritisch; Heilungen stehen im Ablauf vor dieser Regel,
  ein Mitglied in Gefahr kommt also zuerst. (3) *Ausgeliefert, und nichts ändert sich?* Ohne Modul, bei einer Vorhersage unter
  zwei GCDs, in Bewegung, oder wenn der Gelehrte schon eine Barriere eines Heilers trägt.

---

**Recitation fällt in der letzten Gelegenheit auf den Tank** (Baustein: Konzept 03, „Rückfälle vor Ablauf“). Recitation
wird für einen Verbraucher gedrückt (Excogitation, Indomitability, Adloquium, Succor/Concitation). Fällt der Anlass weg,
bevor er greift – ein anderer heilt den Tank, die Flagge fällt –, oder findet Excogitation ihr Heilziel woanders, nimmt
kein Verbraucher Recitation, und sie verfiele nach 15 s (A314). In der letzten Gelegenheit geht dann Excogitation auf
den Tank: Sie wartet dort 45 s auf den Einbruch unter die Hälfte, und beim Auslaufen ist ihre Abklingzeit (45 s) schon um. Liegt sie auf
Abklingzeit, ein kritisches Adloquium auf ihn, dessen Barriere die nächsten Treffer aufbrauchen. Indomitability nicht:
Sie heilt nur im Augenblick, auf voller Gruppe verfiele das, und die Fähigkeit fehlte dann 30 s lang.

## Tanks

Was alle vier gemeinsam belegen und worin sie sich unterscheiden: Konzept 02, „Tanks (PLD · WAR · DRK · GNB)“,
„Identisch in allen vier“ und „Wo die Gruppe auseinanderläuft“.

### PLD

```
Hook-Profil
  GCD     CountDown · GeneralGCD · HealSingleGCD · MyInterruptGCD
  oGCD    Emergency · General · Attack · DefenseArea · DefenseSingle · MoveForward
  Flags   CanHealSingleSpell · DisplayRotationStatus · HasOwnArmsLengthPullRule
```

Nutzt als einziger Tank eine Magie-/Physik-Phasenteilung (Requiescat-Fenster).

**Requiescat geht ab Stufe 68 in jedem Fight or Flight, auch im Rudel** (A1836). Es trifft selbst mit 320 Potenz und kostet keinen GCD; seine
vier Ladungen heben Holy Spirit von 400 auf 700, und Fight or Flight hebt beides um 25 %. Beide haben 60 s Abklingzeit und fallen deshalb jedes
Mal zusammen; ist Fight or Flight abgewählt oder der Burst aus, geht Requiescat auf Abklingzeit. Zwischen Stufe 68 und 71 fehlt Holy Circle: Bei zwei Gegnern
verbraucht Holy Spirit die Ladungen, ab drei geht die Flächen-Combo vor, und es bleiben die 320.

**Holy Sheltron bei voller Oath-Leiste** (`WhenToSheltron`, ab Werk 100) fällt auch ohne Angriff: Die Leiste füllt sich
mit jedem Auto-Angriff, auch an der Puppe, und über 100 verfällt jeder weitere Punkt. Der Druck kostet 50 Punkte, die
ohne Verbrauch über die nächsten zehn Auto-Angriffe ohnehin verfielen (Oath Mastery: 5 je Auto-Angriff); 50 bleiben für
einen Tankbuster. Preis: Zwei Oath-Aktionen zu je 50 – Intervention, Cover, Holy Sheltron – sind in dieser Zeit nicht
mehr beide möglich. Gegen eine Trainingspuppe drückt der Paladin Holy Sheltron deshalb auch ohne Treffer (A817).

**Passage of Arms hält bis zum angekündigten Treffer** („Don't break Passage of Arms", `PldlockCasting`, ab Werk an;
A164, A250). RSR wirkt Passage of Arms nur, wenn ein Flächentreffer angekündigt ist (Zauberleiste oder BossMod-Raidwide
im Fenster). Danach hält die Sperre GCD und Fähigkeiten, solange der Treffer aussteht (`DataCenter.AreaHitPending`: das
Flächensignal oder ein BossMod-Raidwide im Fenster, auch in den letzten 0,6 s, in denen das Signal schon losgelassen
hat); dann beendet die nächste Aktion den Kanal. So verlangt es der Einstellungstext („is up for AoE mitigation").
- *Grund:* Der Treffer ist angekündigt, die Wahrscheinlichkeit also hoch; die Sperre kostet GCDs bis zum Treffer. Das
  trägt seine Präzisierung zur Sicherheit der Gruppe, und ab Werk an steht sie als der im Kampf sinnvollere Wert (seine
  Vorgabe, 29.09.2026). Ohne Sperre schützt die Aktion nur einen Treffer, der in den rund 5 s Arms Up nach RSRs nächster
  Aktion landet – die kommt spätestens nach einem GCD –, und ihre Abklingzeit ist verbraucht.
- *Ausgeschlossen:* eine Sperre ohne die Frage nach dem Treffer. Der GCD-Pfad hielte dann, bis eine Fähigkeit den Kanal
  beendet: bis zu 18 s ohne GCD.
- Was der Kanal trägt und was nach dem Abbruch bleibt: Konzept 14, „Wo Angriff die Abwehr beendet: die Kanäle“.

### WAR

```
Hook-Profil
  GCD     CountDown · GeneralGCD
  oGCD    General · Attack · DefenseArea · DefenseSingle · HealSingle
  Flags   HasOwnArmsLengthPullRule
```

Kein `EmergencyAbility`-Override in der Reborn-Datei; Holmgang liegt in der Basisschicht
(`WarriorRotation.EmergencyAbility`, Konzept 05, „Zwei Ebenen der Dispatch-Overrides“). Die Selbstheilungen
(Bloodwhetting, Thrill of Battle, Equilibrium) laufen nach ihrer Schwelle über `ProtectiveAbility`, vor den Angriffsfähigkeiten
(Konzept 03, „Schutz und Eigenheilung nach eigener Schwelle gehen vor den Schaden“); die Abwehr steht in Konzept 09.

**Orogeny im Pull ab Surging Tempest** (A1359). Die ersten vier GCDs hält die Rotation die Webeplätze für den Opener frei; Upheaval
und Onslaught warten bis dahin. Orogeny wartet nicht, wo es mehr bringt als Upheaval (ab drei Gegnern): In dieser Zeit
geht es, sobald Surging Tempest liegt (10 % mehr Schaden); danach wie bisher ohne diese Bedingung.
- *Im Kampf:* Im Rudel liegt Surging Tempest mit dem zweiten GCD (Overpower, Mythril Tempest) oder noch aus dem vorigen Pull. Orogeny
  fällt dann zwei bis drei GCDs früher, und seine 30 s Abklingzeit beginnt früher: Bei acht Gegnern sind das 1200 Potenz, in jedem Pull, der
  dadurch eine Nutzung mehr fasst [Schätzung: bei gleichverteilter Pulldauer jeder vierte bis sechste].
- *Warum es für einen Gegner bleibt:* Der Opener von The Balance setzt Upheaval nach Inner Release; dort gilt die Sperre weiter.
- *Optionen:* (0) Nullvariante; (A) die Sperre ganz streichen: Onslaught und Upheaval fielen im Opener vor die Gruppenbuffs; (B) gebaut.
- *Falsifikation:* (1) *Kein Defekt:* Die Sperre fragt die Zeit, nicht das Rudel. (2) *Option falsch:* Eine Abwehr wird vor den
  Angriffsfähigkeiten gefragt und verliert keinen Platz; Inner Release steht im selben Durchlauf davor. (3) *Ausgeliefert, und nichts ändert
  sich:* wenn Orogeny beim Pull noch abklingt. Kein Mitschnitt als Krieger liegt vor. Die gleiche Lage beim Dunkelritter: Konzept 10,
  „Der MP-Haushalt: Edge und Flood of Shadow“.

**Thrill of Battle zur Heilung nur im Kampf** (A1603). Unter der eingestellten Gesundheit geht Thrill of Battle nur, solange gekämpft wird.
Außerhalb heilt der Krieger von selbst, und die 90 s Abklingzeit fehlten dem nächsten Pull.

### DRK

```
Hook-Profil
  GCD     CountDown · GeneralGCD
  oGCD    Emergency · Attack · DefenseArea · DefenseSingle · HealSingle · MoveForward
  Flags   CanHealSingleAbility · HasOwnArmsLengthPullRule
```

Einziger Job im Repo mit `CanHealSingleAbility`-Override (TBN-Logik). Wann The Blackest Night das richtige Mittel ist:
Konzept 10.

**Abyssal Drain statt Carve and Spit** (A342; allgemeine Regel: Konzept 03, „C3 · AoE-vs-ST-Verzweigung“). Der
Dunkelritter nimmt Abyssal Drain, sobald es drei Gegner um sein Ziel trifft (3 × 240 gegen Carve and Spit 540; zwei
genügen nicht, 2 × 240 = 480; Job-Guide Dark Knight, 16.12.2026; `ActionTooltip.AreaOutdamagesSingle`, ab Werk ab 3);
eine zweite Zählung um ihn selbst gibt es nicht. Auf Stufe 56 bis 59 gibt es Carve and Spit noch nicht, das die Abklingzeit teilt: Dort geht
Abyssal Drain auch auf einen Gegner, 240 Potenz und Heilung statt nichts (A1603). Ebenso Flood of Darkness auf Stufe 30 bis 39, bevor Edge of
Darkness gelernt ist: Sonst läge am einzelnen Gegner nie Darkside (10 % Schaden), und die MP liefen über.

**Das Fenster unter Stufe 80** (A1603). Ohne Living Shadow gilt als Burst, was in den 15 s nach Delirium liegt. Zählte die ganze
Abklingzeit von Delirium, gingen Blut und MP ohne Sammeln hinaus. Die Ausgabe der MP im Burst fragt nach Living Shadow und nach den Ladungen von
Shadowbringer nur, wo sie gelernt sind (Stufe 80 und 90). Fragte sie immer danach, ginge Edge darunter nur vor dem Überlaufen und vor dem Ende
von Darkside.

**Blut für den Burst** (A197). Bloodspiller und Quietus fallen unter Delirium, im Zwei-Minuten-Fenster (`InTwoMIsBurst`)
oder über 70 Blut; sonst wird Blut aufgespart (`UseBlood`). Unterhalb der Stufe von Delirium und mit Delirium-Stapeln
fallen sie frei. Grund: The Balance (7.5, Leitfaden, keine Spielquelle): Bloodspiller unter Gruppenbuffs oder gegen
Überlauf, mit möglichst viel Blut bis 70 in Delirium — Delirium gibt drei Stapel Blood Weapon zu je +10 (Job-Guide). Im
Kampf: Mehr Bloodspiller fallen in die Gruppenbuffs statt davor.

### GNB

```
Hook-Profil
  GCD     CountDown · GeneralGCD
  oGCD    Emergency · Attack · DefenseArea · DefenseSingle · HealSingle · MoveForward
  Flags   HasOwnArmsLengthPullRule
```

Die wenigsten Optionen aller Jobs (3, gezählt am 16.12.2026). Höchste Kartuschen-/Combo-Dichte in
`GeneralGCD`, aber fast keine Nutzer-Stellschrauben.

**Feindseligkeit im Pull: Patronen in der Fläche** (A471).

*Was gilt:* Im Pull wirkt die Revolverklinge ihre Einzelzielaktionen nur, wo die Fläche weniger bringt: Eine Patrone
geht auf Fated Circle statt Burst Strike, sobald dessen Gegnerzahl erreicht ist (ab Werk 2); Gnashing Fang beginnt
nicht, wenn Fated Circle drei oder mehr Gegner erreicht; Sonic Break fällt nicht bei sechs und mehr, bei vier und fünf
nur, wenn das Ziel nach seiner gemessenen Restzeit die ganze Wirkdauer des DoT lebt, bei drei die halbe. Die Referenz
(The Balance, Gunbreaker Basic Guide, Stand 17.12.2025 für Patch 7.4, wörtlich gelesen 17.12.2026) nennt: Fated Circle
ab zwei Zielen, „Stop using Gnashing Fang on 3 or more targets", „Use Sonic Break on up to 5 targets", bei vier Zielen
nur mit voller, bei drei mit mindestens halber Wirkdauer. Die volle Wirkdauer auch bei fünf Zielen zu verlangen ist eine
eigene Ableitung: Was bei vier die volle Dauer braucht, braucht sie bei fünf erst recht. *Nachrechnung an den Wirktexten
von 7.5:* Die Gnashing-Fang-Kette bringt mit Continuation 2280 Potenz auf einem Gegner (440, 500, 560 und 220, 260, 300)
in drei GCDs und einer Patrone; dieselben drei GCDs und die Patrone bringen in der Fläche 680 je Gegner (Fated Circle
300, Fated Brand 120, Demon Slice 100, Demon Slaughter 160) und eine neue Patrone aus Demon Slaughter. Ohne die neue
Patrone liegt der Gleichstand zwischen drei und vier Gegnern (2040 und 2720 gegen 2280; auf Stufe 72 bis 93, ohne Fated Brand und mit den kleineren Potenzen der Kette, 1680 und
2240 gegen 1890; auf 94 und 95 1680 und 2240 gegen 2280, dort kostet die Fläche auf drei Gegnern auch mit dem Wert der Patrone rund 4 %), mit ihr [Schätzung: Wert der
Patrone ein Fated Circle mit Fated Brand abzüglich des ersetzten Füll-GCD] bei drei, der Zahl der Referenz. Die Zahlen
zu Sonic Break sind aus den Wirktexten nicht hergeleitet; sie stehen als Zahlen der Referenz.

**Der Hinweis.** Ein Bekannter, von ihm weitergegeben (31.10.2026): Unter RSR (Upstream) erzeuge die Revolverklinge bei
Flächen und bei einzelnen Gegnern weniger Feindseligkeit als die anderen Tanks. Sein Zusatz, ebenfalls ein Hinweis
(31.10.2026):
„gerade bei wall to wall pulls, wenn die gunblade in die gegnergruppe rennt, dauert es gefühlt länger, dass sie bei
allen gegnern aggro hat, als bei den anderen tankklassen. und beim weiterziehen zur nächsten gegnergruppe scheint sie
schneller wieder die aggro zu verlieren, wenn die damagedealer beim laufen schaden auf die gegner machen." Der Teil „bei
einzelnen Gegnern“ des Bekannten ist weder erklärt noch behoben: Am einzelnen Gegner folgt die Feindseligkeit dem
Schaden und der Haltung, und Royal Guard trägt denselben Wirktext wie die Haltungen der drei anderen Tanks
(„Significantly increases enmity generation“, Job-Guide). RSR hält Royal Guard wie die Haltungen der anderen Tanks, auch
nach dem eigenen Tod und nach einer Stufensynchronisation; aus bleibt sie nur, solange ein anderer lebender Tank der
Gruppe eine Haltung trägt, was es in einem Dungeon mit einem Tank nicht gibt (Konzept 09, „Tankwechsel nach einem
Tankbuster: Geteiltes Leid auf den anderen Tank“, „Wechselwirkungen und Lagen“; am Code bestimmt 19.12.2026). Die
Haltung erklärt den Teil also nicht. Gemessen ist er auch nicht: Von 53 Gegnern, die sich in 27 Mitschnitten vom Tank
abwandten, kämpfte keiner allein (Konzept 02, „Ein Gegner, den der Tank erst einmal getroffen hat, geht vor den
Einzelzielketten“). Der Teil bleibt ein unbestätigter Hinweis, aus dem keine Regel folgt.

**Ursache am Code.** `GNB_Reborn.GeneralGCD` prüfte Burst Strike, die Gnashing-Fang-Kette (Gnashing Fang, Savage Claw,
Wicked Talon) und Sonic Break vor Fated Circle und der Flächen-Combo, ohne die Gegner zu zählen. Unter No Mercy – im
Pull fast immer gleich zu Beginn – gingen so [Schätzung: aus der Reihenfolge, nicht gemessen: fünf bis sechs von acht]
GCDs auf einen einzigen Gegner; die übrigen bekamen Feindseligkeit nur aus Double Down, Bow Shock und den Rand-Treffern
von Reign of Beasts. Eine Aktion auf ein Ziel erzeugt nur bei diesem Ziel Feindseligkeit. Die anderen Tanks prüfen ihre
Flächenversion zuerst und wirken sie ab ihrer Lohn-Schwelle (Konzept 02,
„Ausgaben in der Fläche erst, wo sie mindestens so viel bringen“); darunter hält ihre Flächen-Combo, die zwischen den
Ausgaben weiterläuft, die Gegner: Krieger Chaotic Cyclone und Decimate vor Inner Chaos und Fell Cleave, Mythril Tempest
vor Storm's Path; Paladin Holy Circle vor Holy Spirit, Prominence vor Royal Authority (seine Atonement-Kette entsteht
nur aus Royal Authority, die er im Pull nicht wirkt); Dunkelritter Quietus vor Bloodspiller, Impalement vor Scarlet
Delirium, Stalwart Soul vor Souleater. Die Revolverklinge war der Einzelfall der Gruppe, deshalb sitzt die Korrektur in
ihrer Rotation, nicht in der Tankschicht.

**Im Kampf.** Im Wall-to-wall-Pull trifft jede Patrone alle Gegner im Umkreis (Fated Circle und sein Folgeangriff Fated
Brand), und ohne Gnashing-Fang-Kette bleiben die GCDs auf der Flächen-Combo: Die Gegner, an denen die Damage Dealer
ziehen, bekommen von der Revolverklinge laufend Feindseligkeit, beim Hineinlaufen wie beim Weiterziehen. Gegen zwei
Gegner bleibt Gnashing Fang; gegen einen ändert sich nichts. Schaden: nach der Referenz die bessere Wahl; auf Stufe 94
und 95 kostet sie bei drei Gegnern rund 4 %. *Schwäche:* Die Gegner werden über Fated Circles Reichweite um die
Revolverklinge gezählt; ein Rudel, das noch
heranläuft, zählt erst, wenn es dort steht – dann beginnt Gnashing Fang womöglich auf dem ersten Gegner und läuft zu
Ende. Gezählt wird bei jeder Wahl des nächsten GCD über die Zielsuche von Demon Slice (`EnemiesAroundMe`); ist es in der
Aktionsliste abgeschaltet oder steht „AoE usage“ auf Off, zählt die Rotation keinen Gegner: Burst Strike, Sonic Break
und die Gnashing-Fang-Kette stehen dann vor der Flächen-Combo. Ist die Restzeit des Ziels unbekannt oder die Wirkdauer
aus dem Wirktext nicht lesbar, fällt Sonic Break bei drei bis fünf Gegnern wie ohne Zählung (`SonicBreakWorthIn`).
*Bedrohung:* Wer die Gegnerzahl von Fated Circle hochsetzt, bekommt Burst Strike länger, wie er es einstellt.

*Unter Stufe 72 (ohne Fated Circle, A1426):* Zuerst trifft die Flächen-Combo jeden Gegner in Reichweite zweimal (Konzept 02, „Ein
Gegner, den der Tank erst einmal getroffen hat, geht vor den Einzelzielketten“). Danach entscheidet der Schaden nach den Wirktexten
des laufenden Patches, bei Gleichstand die Fläche; bei 7.5:
- Die Gnashing-Fang-Kette bringt ohne Continuation (Stufe 60–69) 1230 Potenz in drei GCDs (330, 410, 490), die Flächen-Combo 130 je Gegner und GCD,
  also 1170 bei drei und 1560 bei vier Gegnern: Die Kette beginnt bis drei Gegner.
- Mit Continuation (Stufe 70–71, dazu 180, 220, 260) stehen 1890 gegen 1560 bei vier und 1950 bei fünf: bis vier Gegner.
- Burst Strike (340 unter Stufe 94) steht gegen 260 bei zwei und 390 bei drei Gegnern: bis zwei. Bei mehr bleibt die Patrone für das Ende des Rudels.
- Sonic Break (ab 54) fällt wie ab Stufe 72 (`SonicBreakWorthIn`). Nach dem Schaden allein ginge er bis sieben Gegner (940 gegen 130 je Gegner); die Grenze bleibt enger, weil
  er nur auf einem Gegner Feindseligkeit erzeugt.

*Volle Leiste (A1603):* Ist sie voll und folgt Demon Slaughter, geht zuvor Burst Strike, solange es mehr trifft als die Flächen-Combo (unter Stufe 72 bis zwei
Gegner); sonst verfiele die Patrone aus Demon Slaughter. *Preis:* Darüber verfällt sie weiter; dort bringt jeder GCD der Flächen-Combo
mehr als Burst Strike.

*No Mercy im Rudel unter Stufe 100 (A1538):* Beginnt Gnashing Fang im Rudel nicht, geht No Mercy ohne sie: ab Stufe 72 vor Fated Circle, darunter vor
Demon Slaughter. Auf eine bereite Gnashing Fang, die im Rudel nicht beginnt, geht es nicht: Sonst liefe es unter Stufe 72 mit einer Patrone aus dem vorigen Rudel schon beim Hineinlaufen ab. Double Down (ab 90) verlangt No Mercy und kann es nicht auslösen; Stufe 100 hängt an Bloodfest und ist nicht betroffen.
*Im Kampf ohne diese Regel:* Ab drei Gegnern (unter Stufe 72 ab vier, mit Continuation ab fünf) fehlten No Mercy (20 % Schaden), Bow Shock (ab 62) und Double Down das ganze Rudel
über, auf Stufe 90 bis 99 bei drei Gegnern überschlägig 40 % der Potenz je Minute. *Verworfen:* Double Down ohne No Mercy freigeben – es ginge dann auch am Boss vor dem Fenster.
*Preis:* No Mercy wartet höchstens zwei GCDs auf die nächste Patrone.

*Optionen:* (0) Nullvariante: Upstreams Reihenfolge ohne Zählung (*Ursache am Code*) – im Pull gehen die meisten GCDs
unter No Mercy auf einen Gegner. (A) Gebaut: die Zahlen der Referenz (Fated Circle ab zwei, Gnashing Fang nicht ab drei,
Sonic Break bis fünf mit Restzeit). (B) Gnashing Fang erst ab vier anhalten, wo die Kette ohne den Wert der neuen
Patrone gleichzieht: Gegen drei Gegner gingen drei GCDs mit 2280 Potenz auf einen statt 2040 auf drei, und zwei Gegner
blieben ohne Feindseligkeit aus diesen GCDs. (C) Die Zählung in der Tankschicht für alle vier Tanks: Die anderen drei
prüfen ihre Flächenversion schon zuerst; eine gemeinsame Stelle hätte nur einen Nutzer.
*Abwägung im Kampf:* (A) stärkt: Im Wall-to-wall-Pull trägt jede Patrone Feindseligkeit auf alle Gegner im Umkreis, beim
Hineinlaufen wie beim Weiterziehen, ohne Schaden gegen die Referenz zu verlieren. Schwäche: Ein heranlaufendes Rudel
zählt erst, wenn es in Fated Circles Reichweite steht (*Schwäche*). Chance: Die Gegnerzahl von Fated Circle ist
einstellbar. Bedrohung: Die Zahlen zu Sonic Break sind nicht aus den Wirktexten hergeleitet; ändert ein Patch sie, folgt
die Regel nicht. (0) verliert die Feindseligkeit auf allen außer dem Ziel, (B) tauscht gegen drei Gegner die
Feindseligkeit auf zweien gegen 240 Potenz, (C) baut eine allgemeine Stelle für einen Job. Es überwiegt (A).
*Anforderung und Messweg:* Konzept 02, „Ausgaben in der Fläche erst, wo sie mindestens so viel bringen“, F3.
*Falsifikation:* (1) *Kein Defekt:* widerlegt durch die Ursache am Code – Burst Strike, die Gnashing-Fang-Kette und
Sonic Break standen ohne Zählung vor der Fläche, und eine Aktion auf ein Ziel erzeugt nur dort Feindseligkeit. (2)
*Option falsch:* Der Gleichstand bei drei Gegnern hängt am Wert der neuen Patrone, der eine *Schätzung* ist; ohne ihn
läge er zwischen drei und vier. (3) *Ausgeliefert, und nichts ändert sich?* Gegen
einen Gegner, mit Demon Slice abgeschaltet oder „AoE usage“ auf Off, und gegen ein Rudel, das noch heranläuft.


---

**Sonic Break und Reign of Beasts fallen vor dem Ende ihrer Bereitschaft** (Baustein: Konzept 03,
„Rückfälle vor Ablauf“). Sonic Break und Reign of Beasts fallen unter No Mercy. Vergeht No Mercy ohne Platz dafür
(Pause), fallen sie in der letzten Gelegenheit vor dem Ende von Ready to Break und Ready to Reign – Sonic Break nur, wo die Gegnerzahl ihn zulässt („Feindseligkeit im Pull: Patronen in
der Fläche“): Im großen Rudel nähme der Rückfall sonst einen Flächen-GCD für einen einzigen Gegner. *Ab drei Gegnern* geht Sonic Break, solange unter No Mercy eine Patrone für Fated Circle
liegt, erst danach (Ready to Break hält 30 s, No Mercy 20 s): Die 20 % heben Fated Circle mit Fated Brand auf drei Gegnern um 252 Potenz, Sonic Break um 188; The Balance
(Gunbreaker Basic Guide) rät dasselbe. Bow Shock wartet dort nicht auf Sonic Break, auch nicht in der vollen Gruppe: Sonic Break kommt im Rudel spät oder gar nicht, und Bow Shock
trifft alle; wartete es, ginge es ab sechs Gegnern unter No Mercy nie. Der Rückfall steht
vor allen anderen GCDs, weil jeder andere einen GCD später noch kommen kann — Reign of Beasts aber nicht mitten in einer
Gnashing-Fang- oder Reign-Kombo: Es übernähme den Kombo-Schritt und kostete Savage Claw und Wicked Talon samt
Fortsetzungen.

## Nahkämpfer

### DRG

```
├ 1  AoE       Coerthan Torment / Sonic Thrust
├ 2  Combo     Trait-gestaffelte Kette (Lance Mastery I/II/IV, je ±Trait)
└ 3  Ranged    Piercing Talon
```

Die Combo ist nach Trait-Stufen dupliziert statt datengetrieben (Trait-Duplikate: Konzept 02,
„Nahkämpfer (DRG · MNK · NIN · RPR · SAM · VPR)“, „Wo die Gruppe auseinanderläuft“). `CountDownAction` springt mit
Winged Glide zum Ziel, nur von außerhalb der Nahkampfreichweite (`PullGapCloser`; Konzept 02,
„Der Sprung zum Ziel am Ende des Countdowns", A347).

**Im Rudel ohne Power Surge, Life Surge auf die Fläche** (A1538). Power Surge kommt aus Disembowel oder Sonic Thrust (Stufe 62). Auf
Stufe 40 bis 61 besteht das Rudel aus Doom Spike, der es nicht gibt; dort warten die Fähigkeiten nicht darauf. Sonst blieben Lance Charge,
Battle Litany, Dragonfire Dive, Jump, Geirskogul und Life Surge das ganze Rudel über liegen. Ab Stufe 62 ist Power Surge nach zwei GCDs da,
und die Fähigkeiten warten weiter darauf.
Life Surge geht im Rudel auf den letzten gelernten Schritt der Flächenkombo: Coerthan Torment, darunter Sonic Thrust, darunter Doom Spike.
Der kritische Treffer gilt für jeden getroffenen Gegner (The Balance, Dragoon Basic Guide: Coerthan Torment ab drei Gegnern); drei mal 150
gegen 460 für Drakesbane am einzelnen. *Verworfen:* (a) Power Surge im Rudel über Disembowel holen: zwei GCDs auf einen Gegner für 10 %,
bei drei Gegnern überschlägig ein kleiner Gewinn, ab fünf ein Verlust. (b) Life Surge im Rudel bis Lance Charge oder Life of the Dragon
halten: Lance Charge geht in derselben Prüfung davor, und ein Rudel lebt selten lange genug, um eine gehaltene Ladung noch zu nutzen.
*Preis:* Endet das Rudel kurz vor dem Boss, fehlt dort eine Ladung bis zu 40 s.

**Life Surge nur auf die großen Finisher** (A933). Auf Stufe 26 bis 29 ist das Full Thrust, nicht Disembowel. Ein Nebenfinisher bekommt Life Surge nur, wenn Battle Litany vor dem
nächsten GCD endet und Life of the Dragon noch läuft; dann fiele der große Treffer heraus. Ohne Life of the Dragon
bleibt die Ladung auch dann (Upstreams Bedingung, beibehalten). Life Surge macht den nächsten Waffenskill kritisch; den
größten
Ertrag bringt er auf den beiden größten, Heavens' Thrust und Drakesbane (je 460 gegen 340 für Lance Barrage, für Chaotic
Spring und Wheeling Thrust von hinten und für Fang and Claw von der Flanke; Job-Guide, Patch 7.5, gelesen 19.11.2026).
Upstreams Bedingung (e7d18b6fd) ließ unter Battle Litany und Life of the Dragon jeden Nebenfinisher zu. Im Mitschnitt
vom 15.11.2026 gingen so im ersten Burst beide Ladungen auf Wheeling Thrust und Lance Barrage; Heavens' Thrust und
zweimal Drakesbane fielen ohne sie ins selbe Fenster. Der große Finisher steht nach jedem Nebenfinisher höchstens zwei
GCDs später (Lance Barrage → Heavens' Thrust, Wheeling Thrust und Fang and Claw → Drakesbane, Chaotic Spring → Wheeling
Thrust → Drakesbane), und zwei Ladungen finden in 20 s Battle Litany drei große Treffer. Im Kampf: 120 Potenz je
Fehlgriff, mal dem Aufschlag des kritischen Treffers, unter beiden Buffs.
*Optionen:* (0) Nullvariante: Upstreams Bedingung – unter Battle Litany und Life of the Dragon jeder Nebenfinisher; im
Mitschnitt gingen beide Ladungen auf Wheeling Thrust und Lance Barrage. (A) Gebaut: die großen Finisher, ein
Nebenfinisher nur im letzten GCD von Battle Litany unter Life of the Dragon. (B) Nur die großen Finisher, auch am Ende
von Battle Litany: Eine
Ladung, die bis dahin keinen findet, fiele danach ohne den Buff. *Abwägung im Kampf:* (A) stärkt: 120 Potenz mal dem
kritischen Aufschlag je vermiedenem Fehlgriff, unter beiden Buffs. Schwäche: Im letzten GCD trägt Life Surge nur einen
Nebenfinisher (340). Unter Stufe 86 steht Chaos Thrust an der Stelle von Chaotic Spring und zählt gleich (A1593).
Chance: Die Potenzen stehen im Job-Guide und folgen dem Patch. Bedrohung: [Schätzung: Verliert der
Dragoon in Battle Litany GCDs durch Bewegung, finden zwei Ladungen weniger als drei große Treffer; dann trägt die
Klausel des letzten GCD.] (0) verschenkt 120 je Fehlgriff, (B) den Buff auf der übrigen Ladung. Es überwiegt (A).
*Falsifikation:* (1) *Kein Defekt:* widerlegt am Mitschnitt vom 15.11.2026. (2) *Option falsch:* Die drei großen Treffer
in 20 s setzen die Kombofolge ohne Verlust voraus; die Bedrohung. (3) *Ausgeliefert, und nichts ändert sich?* Außerhalb
von Battle Litany und mit dem Burst aus.

### MNK

```
├ 1  Ressource   Beast-Chakra-Zustand
├ 2  Burst       Winds/Fires Reply
├ 3  Form        Formless Fist → Opo-Opo-Form
├ 4  Burst       Perfect Balance ± Solar
└ 5  Leerlauf    kein Ziel in Reichweite
```

Formen-Zustandsautomat statt linearer Combo. Die Heilslots: Konzept 02,
„Nahkämpfer (DRG · MNK · NIN · RPR · SAM · VPR)“, „Wo die Gruppe auseinanderläuft“. `CountDownAction` springt mit
Thunderclap zum Ziel, nur von außerhalb der Nahkampfreichweite (`PullGapCloser`; Konzept 02,
„Der Sprung zum Ziel am Ende des Countdowns“, A347).

**Perfect Balance in der Fläche** (allgemeine Regel: Konzept 03, „C3 · AoE-vs-ST-Verzweigung“). Was gilt: Mit der
Einstellung „Auto Use Perfect Balance (aoe aggressive PB dump …)“ (ab Werk an) setzt der Monk im Rudel Perfect Balance
nach jeder Opo-opo-Waffenfertigkeit, ohne auf das Burstfenster zu warten, sobald zwei Gegner in seiner Reichweite (3
Yalm) stehen, damit er in der Mitte des Rudels steht („position yourself in the centre of the mobs“, Upstreams
Kommentar). Zwei ist die kleinste Gruppe; darunter gilt das Burstfenster. *Grund:* Ein Rudel fällt, bevor das nächste
gerade Fenster kommt, und eine Ladung (40 s) ist am nächsten zurück. *Nicht, wenn ein Boss mitkämpft* (Rang im Spielblatt, gleich in welchem Abstand): Ein Begleiter in
3 Yalm nähme sonst beide Ladungen, die nach 80 s wieder da sind, aus dem geraden Fenster, und jeder Blitz (900 bis 1500)
fiele ohne die 15 % von Riddle of Fire und die 5 % von Brotherhood. *Der Blitz* aus diesem Perfect Balance wartet nur
auf Riddle of Fire, wenn das Rudel (ab zwei Gegnern in Reichweite) nach seiner Restzeit (Konzept 03, „Das Ende der Gruppe“) dann noch lebt; sonst geht
er sofort und trifft das Rudel, für das er gebaut wurde (900 auf den ersten, 585 auf jeden weiteren). Gehalten sperrte er dazu Perfect Balance, bis das nächste Rudel
steht. Welche GCDs er
darunter nimmt, entscheidet nicht diese Schwelle, sondern je Form der Potenzvergleich:

**Je Form die Fläche oder die Einzelziel-Aktion, was mehr bringt** (`MNK_Reborn.SinglesBeat`, A1439). Fury verfällt nicht:
Eine Aktion füllt sie (Dragon Kick, Twin Snakes, Demolish), die andere zehrt sie auf (Leaping Opo, Rising Raptor, Pouncing
Coeurl). Der Fläche steht deshalb der Schnitt aus beiden gegenüber, nicht die stärkere allein, und die Antwort hängt nicht
am augenblicklichen Stand der Fury. Ein garantierter kritischer Treffer zählt mit dem kleinsten Kritfaktor des Spiels
(1,4), eine Positional nur, wenn der Monk jetzt so steht. Auf drei Gegnern, Stufe 100, nach den Wirktexten:

| Form | Fläche auf drei | Schnitt Einzelziel | geht |
|---|---|---|---|
| Opo-Opo | Shadow of the Destroyer, garantiert kritisch: 504 | 482 | Fläche |
| Raptor | Four-point Fury: 420 | 480 | Einzelziel; Fläche ab vier (560) |
| Coeurl, Positional getroffen | Rockbreaker: 450 | 470 | Einzelziel; Fläche ab vier (600) |
| Coeurl, Positional verfehlt | Rockbreaker: 450 | 410 | Fläche |

*Stufensynchron* liegen die Einzelziel-Potenzen niedriger, die der Fläche nicht (garlandtools.org, Stufenfassungen der Wirktexte, 31.12.2026); RSR liest die Fassung der gespielten Stufe.
Auf drei Gegnern geht deshalb: Opo-Opo auf Stufe 26 bis 49 die Fläche (360 gegen 252), auf 50 bis 81 das Einzelziel (360 gegen 386, Arm of the Destroyer ist nicht garantiert
kritisch), ab 82 die Fläche; Raptor auf 45 bis 83 die Fläche (420 gegen 400), ab 84 das Einzelziel; Coeurl mit
Positional bis 91 die Fläche (450 gegen 390, ab 84 430), ab 92 das Einzelziel. The Balance
(Monk Basic Guide, „Patch Applicable: 7.4“, wörtlich gelesen 24.12.2026) nennt dieselben Schwellen: Shadow of the Destroyer
ab drei, Four-point Fury und Rockbreaker ab vier.
- *Im Kampf:* auf genau drei Gegnern 60 Potenz je Raptor-GCD mehr, 20 je Coeurl-GCD mit Positional, auf Stufe 50 bis 81 rund 26 je
  Opo-Opo-GCD; ein Gegner fällt dabei früher. Preis: Die beiden anderen Gegner behalten länger ihre LP; die Gesamtsumme
  steigt trotzdem. Auf zwei Gegnern und ab vier ändert sich nichts.
- *Optionen:* (0) Nullvariante: Fläche ab drei in jeder Form. (A) `AoeCount` 4 für Four-point Fury und Rockbreaker: eine feste
  Zahl, falsch bei verfehlter Positional und nach dem nächsten Patch. (B) Potenzvergleich aus den Wirktexten, gebaut.
- *Falsifikation:* (1) *Kein Defekt?* Widerlegt am Text von The Balance und an der Rechnung. (2) *Option falsch,* weil die
  Stapel der Coeurl-Fury zwei je Füllung sind: Der gewichtete Schnitt läge mit Positional bei 487, ohne bei 427; keine Zeile der
  Tabelle kippt. (3) *Ausgeliefert, und nichts ändert sich?* Nennt ein Text keine Potenz oder ist keine Einzelziel-Aktion
  wirkbar, geht die Fläche wie bisher ab ihrer Zahl aus der Aktionsliste, die Untergrenze bleibt.

**Chakra in die Fläche, wo sie mehr bringt** (`MNK_Reborn.SpendChakra`, A1603; allgemeine Regel: Konzept 03, „C3 · AoE-vs-ST-Verzweigung“).
Fünf Chakren gehen in Enlightenment (160 je Gegner in einer Linie) oder Howling Fist (100 je Gegner), wenn das auf den getroffenen Gegnern mehr
bringt als The Forbidden Chakra (400, bis Stufe 83 310), darunter Steel Peak (180). Die Texte des laufenden Patches entscheiden, die Zahl aus der
Aktionsliste (ab Werk 3) bleibt die Untergrenze: Enlightenment ab drei, Howling Fist (Stufe 40 bis 73) ab vier, vor The Forbidden Chakra (bis Stufe 53) ab drei.
- *Im Kampf:* Ohne den Vergleich ging im Rudel immer The Forbidden Chakra auf einen Gegner, weil es zuerst gefragt wurde und dieselben Chakren
  braucht: bei fünf Gegnern 400 statt 800 Potenz je fünf Chakren, im Rudel alle paar GCDs.
- *Optionen:* (0) Nullvariante. (A) Upstreams feste Zahl (7.5.8.36: Enlightenment immer, Howling Fist ab fünf): verschenkt auf vier Gegnern 90 Potenz
  je fünf Chakren und altert mit jedem Patch. (B) Vergleich der Wirktexte, gebaut.
- *Gegenthese:* Der einzelne Gegner fällt später. Er fällt höchstens um 400 Potenz je fünf Chakren später, die Gruppe der Gegner früher.
- „Use Howling Fist/Enlightenment as a ranged attack verses single target enemies“ gilt weiter außerhalb der Nahkampfreichweite.

Perfect Balance folgt einer Opo-opo-Waffenfertigkeit, auch Arm of the Destroyer und Shadow of the Destroyer: Sonst zählte im Rudel kein
GCD als solche, und Fire's Reply lag dort bis kurz vor seinem Ablauf. Fire's Reply geht kurz vor dem Ablauf seiner Bereitschaft auch dann, wenn Formless Fist schon liegt; sonst verfiele es.

**Six-sided Star als letzte Waffenfertigkeit** auf dem Ziel (A413; Erkennung: Konzept 03,
„Der letzte Schlag auf ein Ziel“; Option
„Use Six-sided Star as the last weaponskill before the target dies or goes untargetable", ab Werk an). Job-Guide 7.5:
780 Potenz, +80 je offenem Chakra, schließt alle Chakren, Wiederholzeit 4 s – zwei GCDs lang; das Aktionsblatt (Zeile
16476) führt kein Chakra als Kosten, The Forbidden Chakra fünf. The Balance, Monk Basic Guide:
„two GCDs is always more potency than doing one SSS", nützlich
„before running out of a big aoe, before a boss dies, or before a boss goes untargetable". Ein bereiter Fire's Reply
oder Wind's Reply geht vor.
- *Preis:* Lebt das Ziel länger, als seine Zeit bis zum Tod sagte, nimmt Six-sided Star den Platz zweier
  Waffenfertigkeiten ein. Gerechnet mit den Potenzen des Job-Guides (Positionale getroffen, kritische Treffer außer
  Acht): Die Formfertigkeiten liegen bei 320 bis 540, im Wechsel bei rund 450. Ein falscher letzter Schlag kostet rund
  120 (780 gegen zwei Formfertigkeiten), das Chakra wäre sonst zum selben Satz in The Forbidden Chakra gegangen. Ein
  richtiger gewinnt rund 330, dazu 80 je Chakra, das sonst ungenutzt bliebe. Der Gewinn überwiegt, sobald etwa jede
  vierte Vorhersage stimmt; die Zeit bis zum Tod rechnet ihren eigenen Fehler heraus.

**Chakra außerhalb der Reichweite.** Der Monk lädt Chakra, wenn kein Gegner in **seiner** Reichweite steht (3 Yalm),
auch wenn er nur für eine Mechanik herausläuft. Das beantwortet eine andere Frage als die Pause aller Jobs (Konzept 03,
„Pause im Kampf“) und bleibt, wie es ist.

**Masterful Blitz wartet nur auf ein Riddle of Fire, das kommt** (A1539). Die Voreinstellung der Option hält die Blitze ab 42 s nach dem
letzten Riddle of Fire für das nächste zurück. Sie gehen sofort, wenn keines kommt: unter Stufe 68, abgewählt oder mit ausgeschaltetem
Burst. *Im Kampf ohne diese Regel:* Auf Stufe 60 bis 67 ging kein Blitz; jeder verfiel nach 20 s mit seinen drei Chakren, die bis dahin auch
Perfect Balance sperrten. *Verworfen:* (a) den Blitz am letzten Boss freigeben, wenn Riddle of Fire erst
nach dessen Tod zurückkommt: In 300 gerechneten Kämpfen (2 bis 10 Minuten, drei GCD-Längen) lag dort nie einer. (b) Die
Voreinstellung auf sofortige Nutzung stellen – ab Stufe 68 kostete das die 15 % von Riddle of Fire.
*Preis:* Wer den Burst nur kurz ausschaltet, verliert in dieser Zeit einen aufgehobenen Blitz an die Lage ohne Riddle of Fire.

*Der Blitz verfällt 20 s nach dem dritten Chakra* (A1837; Leiste des Spiels, FFXIVClientStructs: 20 s; in 43 Mitschnitten fiel keiner von
853 Blitzen später als 19,5 s). Er wartet deshalb nur, wenn Riddle of Fire vor diesem Ende kommt (`BlitzLastsToRiddleOfFire`): nach seiner Abklingzeit
und, wenn eine Pause es zurückhält, nach deren Ende. Sonst geht er sofort; spätestens geht er mit dem letzten GCD vor dem Ablauf. *Im Kampf:* Der Boss wird in
6 s für 30 s unangreifbar, Riddle of Fire wartet darauf. Der Blitz fällt vorher mit 900 bis 1.500 Potenz; gehalten verfiele er in der Pause.

#### Perfect Balance und das Burstfenster

**Das gerade Fenster beginnt nach der Regel von The Balance** (26.10.2026, A412). The Balance (Monk Basic Guide und
Openers, „Patch Applicable: 7.4") baut jedes Burstfenster aus fünf Regeln: Riddle of Fire und Brotherhood auf
Abklingzeit und zusammen, Riddle of Fire spät eingeschoben, Perfect Balance nur nach einer Opo-opo-Waffenfertigkeit,
Formless Fist auf Opo-opo, im ungeraden Fenster ein, im geraden zwei Perfect Balance. Das gerade Fenster beginnt mit
Perfect Balance „after an opo gcd in the 3 to 1 gcd range before RoF". `MNK_Reborn` drückt ihn dort, wenn Riddle of Fire
nach dem laufenden Einschubfenster und spätestens im Einschub vor dem Masterful Blitz abklingt
(`MonkRotation.RiddleOfFireDueWithinPerfectBalance`: Stapel von Perfect Balance aus dem Statusblatt, GCD-Länge,
Einschubgrenze von RSR) und Brotherhood mit diesem Riddle of Fire kommt – schon gedrückt oder bis dahin bereit.
Kommt kein Riddle of Fire – unter seiner Stufe, abgewählt oder mit ausgeschaltetem Burst –, geht Perfect Balance nach jeder
Opo-opo-Waffenfertigkeit; sonst liefen seine Ladungen den ganzen Kampf über (A1557).

- *Ohne die Regel* (Perfect Balance nur, solange Brotherhood binnen 3 s zurückkommt; Brotherhood selbst geht bis zu 3 s
  vor Riddle of Fire hinaus): Fällt die Opo-opo-Waffenfertigkeit danach, bekommt das gerade Fenster seinen ersten
  Perfect Balance erst unter Riddle of Fire, der zweite kommt nach dem Ende von Brotherhood, und eine Ladung läuft über
  – bei 1,97 s GCD in zehn Minuten ein Masterful Blitz weniger.
- *Was es im Kampf ergibt* (`monk_balance_model.py`, ein Boss, 3 bis 15 Minuten, GCD 1,94/1,97/2,00 s, zwei Annahmen zum
  späten Einschub, Leaping Opo mit und ohne Faktor für seinen sicheren kritischen Treffer; Potenzen Job-Guide 7.5): Ohne
  die Regel lief in 44 von 156 Kombinationen mindestens eine halbe Ladung Perfect Balance über, mit ihr in keiner; ohne
  sie lag der Schaden in 100 Kombinationen darunter, bis −0,58 %, höchstens +0,03 % darüber.
- *Optionen* (A412): nichts tun; die Bedingung um „Brotherhood schon gedrückt“ erweitern und das Fenster in Sekunden
  behalten; die Fensterregel von The Balance über GCD-Positionen, gewählt. Die übrigen Teile von The Balance bewerten
  *Die Solar-Folge* und *Nicht übernommen*.
- *Gegenthesen:* *Kein Defekt* – widerlegt: Die Bedingung verfehlte das gerade Fenster, für das sie gebaut war, und eine
  Ladung lief über. *Option falsch* – stärkster Einwand: in 16 von 156 Kombinationen bis −0,03 % unter der alten Regel,
  weil ein Blitz aus Riddle of Fire rutscht, wo ein anderer unter Brotherhood kommt; hält nicht gegen 100 Kombinationen
  darüber und keine übergelaufene Ladung. Kommt Riddle of Fire später als seine Abklingzeit (kein Ziel in Reichweite),
  geht der Blitz vor ihm – derselbe Preis wie mit der alten Regel. *Ausgeliefert, und nichts ändert sich* – bei einer
  GCD-Länge, deren Takt die Opo-opo-Waffenfertigkeit nie hinter Brotherhood legt (im Modell 1,94 s); gewollt.
- *Die Solar-Folge von schwach nach stark (A963).* The Balance ordnet die drei Waffenfertigkeiten einer Solar-Folge
  „from weakest to strongest"; RSR fragt alle drei Formen und nimmt die mit der geringsten Potenz zuerst, statt fest
  Raptor, Coeurl, Opo-opo. Die Potenz liest RSR aus dem Wirktext der Fertigkeit, die die Form wählt
  (`ActionTooltip.TryHitPotency`): mit Fury der Form die „Fury Potency", sonst die Grundpotenz oder die mit getroffenem
  Positional. Der sichere kritische Treffer von Leaping Opo zählt mit dem kleinsten Kritfaktor (1,4) wie im
  Flächenvergleich: mit Fury 644 statt 460, die stärkste der drei. Eine Flächenfertigkeit zählt mit jedem Gegner, den sie trifft. *Ohne den Faktor* (156 Kombinationen): +0,034 % im
  Mittel, +0,015 % bis +0,083 %, in keinem Fall darunter; *mit ihm* +0,036 %; nach der Grundpotenz allein ohne Fury
  −0,020 %, 78 darunter – die Fury trägt den
  Gewinn. Grund im Kampf: Die stärkste Fertigkeit fällt zuletzt, tiefer in Riddle of Fire und Brotherhood.
- *Gegenthesen zur Solar-Folge* (A963): *Kein Defekt* – der Gewinn ist Promille, aber in keinem Fall darunter, und das
  Ziel ist, nicht hinter The Balance zu liegen. *Option falsch* – drei Prüfungen statt einer je GCD unter Perfect
  Balance, drei GCDs je Fenster; die Potenz kommt aus dem Zwischenspeicher je Stufe. *Ausgeliefert, und nichts ändert
  sich* – unter mehreren Zielen wählen die Formen ihre Flächenfertigkeiten, deren Potenz ebenso im Wirktext steht; ohne
  gelesenen Text bleibt die feste Folge Raptor, Coeurl, Opo-opo.
- *Nicht übernommen, mit Grund* (dasselbe Modell, gegen `MNK_Reborn` mit der Solar-Folge): Riddle of Fire spät
  eingeschoben und Perfect Balance vor Riddle of Fire im ungeraden Solar-Fenster (Basic Guide; die Grafik der
  Openers-Seite nimmt im ungeraden Fenster „the first opo within RoF") liegen je und zusammen im Mittel bei −0,003 %, 12
  Kombinationen darunter (bis −0,28 %), keine Mischung über der Solar-Folge allein. Ihr Unterschied zeigt sich nur bei
  GCD 1,97 s und wechselt mit der Kampflänge das Vorzeichen (10 min −0,28 %, 11 min +0,05 %, 13 min +0,12 %): die Lage
  der Fenster zum Kampfende, kein Merkmal im Kampf, an dem eine Regel ansetzen könnte. Unschärfe des Modells: kritische
  Treffer nur als Faktor auf Leaping Opo, der Zeitpunkt des späten Einschubs angenommen, The Forbidden Chakra und
  Auto-Angriffe nicht gerechnet.
- *Opener und The Forbidden Chakra:* Konzept 14, „Samurai und Monk“.

### NIN

```
├ 1  Burst      Trick/Mug-Fenster + Ninjutsu-Vorbedingung
├ 2  Mudra      Ausführungszustand (zweigeteilt: !IsExecuting / IsExecuting)
├ 3  AoE        Hakke Mujinsatsu / Death Blossom
├ 4  Combo      Aeolian Edge → Gust Slash → Spinning Edge
└ 5  Leerlauf   Hide-Verwaltung außerhalb Kampf
```

Der Mudra-Zustandsautomat ist die einzige Stelle im Repo, an der ein GCD über mehrere Frames „im Bau" ist.

**Phantom Kamaitachi fällt vor dem Ende seiner Bereitschaft** (Baustein: Konzept 03, „Rückfälle vor Ablauf“). Phantom
Kamaitachi wartet auf das Trick-Attack- oder Mug-Fenster; Bunshin läuft auf eigener Abklingzeit. Öffnet sich kein
Fenster vor Ablauf, fällt es im letzten GCD, nicht während einer Mudra-Ausführung.

**Ninki vor dem Überlauf** (A1603). Bhavacakra oder Hellfrog Medium gehen außerhalb ihres Fensters, sobald der nächste GCD die Leiste über 100
höbe: gemessen am Zuwachs, den sein Wirktext nennt (5 bis 15), nicht erst bei 100. Bei 100 war der Überlauf schon geschehen, je Fall bis zu 15
von 50 Ninki. *Verworfen:* Upstreams feste 90 (7.5.8.36): Vor Spinning Edge (5) gäbe sie Ninki her, das noch ins Fenster passte. Der
Zuwachs durch Bunshin (5 je Treffer des Schattens) steht in keinem Text der nächsten Aktion; unter Bunshin kann ein Rest überlaufen.

**Meisui geht erst, wenn seine 50 Ninki in die Leiste passen.** Meisui füllt 50 Ninki und hebt den nächsten Zesho Meppo von 700 auf 850, Bhavacakra
von 400 auf 550 (Wirktext). Liegen mehr als 50, geht zuvor Bhavacakra, Zesho Meppo oder die Flächenfassung, in derselben Wahl wie außerhalb. Es gilt
für jeden Anlass von Meisui: vor Ten Chi Jin, in den letzten zwei GCDs von Shadow Walker und ohne nahendes Trick-Fenster. *Im Kampf:* Mit voller Leiste verfielen sonst 50
Ninki, alle 120 s ein Zesho Meppo mit 700 Potenz. *Preis:* Meisui und das Ten Chi Jin dahinter kommen einen Einschub später. *Gegenthesen:* (1) *Der
Bonus von Meisui ginge verloren?* Nein: Die Ausgabe steht vor Meisui, der nächste Zesho Meppo danach trägt ihn. (2) *Shadow Walker läuft ab?* Die Regel beginnt zwei GCDs
vorher, mit mindestens zwei Einschüben. (3) *Bunshin fehlen danach 50 Ninki?* Nein: Meisui bringt sie. *Verworfen:* Meisui ganz sperren, solange mehr als 50 liegen (wie
Dokumori über 60): Hält Bunshin oder Mug die Ausgabe zurück, liefe Shadow Walker ab, und Meisui fiele aus.

**Doton gilt als gewirkt, sobald es liegt** (A1603). Bleibt Doton als Ziel der Mudra stehen, obwohl die Fläche schon liegt und keine Mudra
läuft, wird das Ziel gelöscht; sonst plante der Ninja kein weiteres Ninjutsu.

**Flächenwahl nach Potenz** (A345; Abgleich: Konzept 14, „AoE-Schwellen aller Jobs“). The Balance steht dort auf 7.05;
seither sind die Potenzen geändert, gerechnet ist mit 7.5. Death Blossom und Hakke Mujinsatsu gehen ab der Zahl aus den Wirktexten der Stufe (3; ab Stufe 94 4, im eigenen
Doton 3; Konzept 03, „C3 · AoE-vs-ST-Verzweigung“). Die Ninjutsu hängen nicht an dieser Zahl, sonst käme auf Stufe 100 bei drei Gegnern kein Doton; je Paar entscheidet der Vergleich:
- *Hellfrog Medium statt Bhavacakra* (unter Higi Deathfrog Medium statt Zesho Meppo): 250 (400) je Gegner gegen 400
  (700) – ab 2 Gegnern, außer Meisui hebt den Einzeltreffer auf 550 (850). AoE-Zahl 2; darüber entscheidet
  `HellfrogOutdamagesBhavacakra` mit den Tooltip-Potenzen samt Meisui-Bonus. Bei zwei Gegnern außerhalb von Meisui 100
  Potenz mehr je 50 Ninki.
- *Goka Mekkyaku statt Hyosho Ranryu* unter Kassatsu: 850 je Gegner gegen 1300, Kassatsu hebt beide gleich – ab 2
  Gegnern. `GokaOutdamagesHyosho` zählt, wen Goka von seinem Ziel aus erreicht; ohne volle AoE-Einstellung oder lesbare
  Zahl gilt Upstreams Weiche, seit 7.5.8.16 Katons Zielauswahl (`HasMudraTargets`, A1012). Bei zwei Gegnern 520 Potenz
  mehr je Kassatsu (2 × 1105 gegen 1690, mit dessen 30 %). Suiton oder Huton gehen unter Kassatsu nur vor, wenn Trick Attack binnen 10 s bereit ist, kein Shadow Walker steht
  und bis zu Trick Attack keine Mudra-Ladung frei wird: Suiton darunter kostet (1300 − 580) × 1,3 = 936 Potenz. Mit einer Ladung geht erst Goka oder Hyosho, dann Suiton; auf Trick Attack
  wartet Kassatsu in dieser Lage nicht, denn ohne Shadow Walker kommt Trick Attack nicht.
- *Doton nur, wenn die Gegner seine Dauer überleben* – die Bedingung von The Balance
  („if targets remain in it for the full duration"). `DotonOutlived` hält die Restzeit der Gruppe
  (`DataCenter.PackTimeToKill`, „Das Ende der Gruppe") gegen die Dauer aus dem Tooltip (18 s); sonst Katon. Ist die
  Restzeit unbekannt oder nennt der Tooltip keine Dauer, geht Doton nach der AoE-Zahl. WrathCombo nimmt dafür eine
  Gesundheitsschwelle des Ziels (40 %, Einstellung).
- *Katon statt Raiton:* ab Stufe 90 ab drei Gegnern (350 je Gegner gegen 740 plus den Raiju, den Raiton gewährt, 700 statt eines Kombo-GCDs); auf Stufe 35 bis 89 hat Raiton 650
  und gibt keinen Raiju, dort ab zwei (700). *Huton statt Suiton* ab drei (240 je Gegner gegen 580, unter Stufe 94 500).
- *Doton statt Raiton* ab zwei Gegnern, die seine Dauer überleben und stehen: Es trifft siebenmal zu 80, 560 je Gegner, auf zweien 1120 gegen 1040 mit Raiju, unter Stufe 90 gegen
  650. The Balance: „Use on 2+ targets if targets remain in it for the full duration.“ Es liegt nur, sobald der Ninja steht und das Rudel bleibt (Konzept 03,
  „Schadensflächen erst, wo die Gegner bleiben"); im Anlauf eines Rudels kommt Katon. Unter Ten Chi Jin gilt dasselbe; hält
  das Rudel Dotons Dauer nicht durch, geht die Folge mit Doton erst ab Katons Zahl.
- *Die Ladung für Suiton bleibt auch im Rudel:* Braucht der Ninja in den nächsten 18 s Shadow Walker, geben Katon und Doton die letzte Ladung nicht her, wie Raiton am einzelnen
  Gegner. Sonst käme Trick Attack bis zu einer Ladezeit (20 s) später, und Kunai's Bane trifft das ganze Rudel. Wartet Trick Attack selbst auf den nächsten Kampf,
  bleibt keine Ladung liegen.

**Armor Crush nur bei höchstens 3 Kazematoi** (`NIN_Reborn`, `Kazematoi < 4`). Armor Crush gibt 2 Kazematoi, die Leiste
fasst 5; darüber verfiele ein Stapel und mit ihm +100 Potenz eines Aeolian Edge. Bei mehr als 3 fällt deshalb Aeolian
Edge. Die Sperre der Basisrotation (`NinjaRotation`, Upstream) lässt Armor Crush bis 4 Kazematoi zu und bleibt so: Sie
sagt, wann er noch einen Stapel bringt, nicht, wann er der bessere Finisher ist. Beide mitgelieferten Ninja-Rotationen
(`NIN_Reborn`, `BeirutaNIN`) ziehen ihre Grenze bei 3 selbst, im Kampf ändert eine engere Sperre bei ihnen nichts; sie
nähme aber einem Druck des Spielers und einer fremden Rotation die Wahl, bei 4 an der Flanke Armor Crush mit Positional
und einem Stapel statt Aeolian Edge ohne Positional zu nehmen.
The Balance (Ninja Basic Guide): Kazematoi nicht überlaufen lassen (Konzept 14,
„Schadensausteiler: Ressourcen und Buffs“).

### RPR

```
├ 0  Leerlauf       Soulsow außerhalb des Kampfes oder ohne Gegner in Reichweite (`PrepareHarvestMoon`)
├ 1  Combo-Rettung  ablaufende Combo
├ 2  Ressource      Gluttony/Executioner
├ 3  Burst          Perfectio (`ShouldUsePerfectio`), vor dem DoT
├ 4  DoT            Death's Design (mit eigener Refresh-Config)
├ 5  Burst          Enshroud / Soul Reaver
├ 6  Ressource      Soul Scythe / Soul Slice
├ 7  AoE            Nightmare/Spinning Scythe
└ 8  Ranged         Harvest Moon / Harpe
```

Mit der Viper einer von zwei Jobs mit `HasOwnInterruptGate` (Konzept 02,
„Nahkämpfer (DRG · MNK · NIN · RPR · SAM · VPR)“, „Wo die Gruppe auseinanderläuft“), dazu ein eigener
`AntiKnockbackAbility`-Override — beides wegen Combo-Sicherheit.

**Soulsow in der Pause** (`ReaperRotation.SoulsowFitsThePause`, A271; allgemeine Erkennung: Konzept 03,
„Pause im Kampf“). Im Kampf 5 s Wirkzeit („Cast time is instant when used outside of battle"); The Balance, Reaper Basic
Guide (Patch 7.5, gelesen 18.12.2026): „Ensure to get one Harvest Moon between each pull and downtime!" Harvest Moon trifft mit 800
Potenz, jeden weiteren Gegner im Umkreis mit 480, und gibt 10 Soul (Job-Guide). RSR wirkt es, sobald es zwei oder mehr Gegner trifft, sonst, wenn der Schnitter nicht im Nahkampf
zuschlagen kann: Auf drei Gegnern bringt es 1760 gegen 480 des Kombinationsschritts, auf zweien 1280 gegen rund 490, beim Rückzug von einem Gegner 800 gegen 300 (Harpe); zwischen zwei
Rudeln ist Soulsow sofort wieder gewirkt. The Balance nennt beide Zeitpunkte („Harvest Moon when you are able to deal AoE damage with it“). *Preis:* Im Bosskampf mit einem Begleiter fehlt
es danach dem nächsten Rückzug; der Unterschied bleibt zugunsten der zwei Gegner. Mit Modul fällt
Soulsow nur, wenn die Wirkzeit vor dem vorhergesagten Ende der Pause fertig ist (`BMRDowntimeEndIn`); ohne Modul ist die
Länge der Pause unbekannt, und es fällt. Upstreams Schalter
„Prepare Harvest Moon (Soulsow) when out of combat or with no target" (5c51295bf, 13.11.2026) liegt darüber: Er schaltet
die Pause ab, die Prüfung auf die Wirkzeit bleibt (beide müssen zustimmen). Upstreams Schalter
„Only use Harvest Moon on a target with Death's Design" (ab Werk an) gilt nur, solange das Ziel in Nahkampfreichweite
ist (A743): Harvest Moon steht im Pfad hinter der Nahkampf-Kombo, er kommt also fast nur dran, wenn der Schnitter vom
Ziel weg muss – und genau dort hielt die Bedingung ihn zurück, wenn Death's Design ausgelaufen oder das Ziel neu war.
The Balance, Intermediate Guide (13.11.2026): „using it at any point in the fight will always be a gain"; Basic Guide:
„whenever you have to disengage from an enemy for longer than global cooldown". Im Nahkampf bleibt die Bedingung: Dort
hält der Schnitter Death's Design ohnehin, und die 10 % bekommt Harvest Moon dann mit.
- *Preis:* Kehrt das Ziel ohne Modul während der 5 s von Soulsow zurück, kommt der erste GCD danach bis zu einer
  Wirkzeit später. Läuft der Schnitter nur aus 25 Yalm heraus, fällt Soulsow wie Meditate, sobald er steht, und bricht
  bei der ersten Bewegung ab; dafür steht danach Harvest Moon für den nächsten Rückzug bereit.

**Communio beim letzten Lemuren-Stapel** (A1756). Communio (1.100 Potenz, 1,3 s Wirkzeit) braucht einen Lemuren-Stapel und gibt unter
Perfectio Occulta Perfectio frei (1.300). Lässt es sich nicht wirken – der Schnitter läuft, oder das Wirken hielte einen Treffer nicht
aus –, füllt Schatten des Todes (300) den GCD, auch wenn Death's Design noch läuft; der letzte Stapel bleibt liegen. Endet Enshroud, bevor
danach noch ein Communio fertig würde, geht stattdessen das Reaping (580, verstärkt 640), denn sonst verfiele der Stapel ohne Wirkung.
- *Warum nicht gleich das Reaping:* Es bringt 280 bis 340 mehr als die Füllung und kostet 1.100, mit Perfectio 2.400.
- *Gemessen (22.12.2026, Shinryu):* Communio brach beim Laufen ab, danach standen 2,5 s ohne GCD, und der Ausweg aus dem Leerlauf
  (Konzept 03) gab den letzten Stapel aus; 12 s später noch einmal, samt Perfectio.
- *Grenze:* Schaltet der Spieler Communio aus, gilt die Regel nicht, und der Stapel geht wie vor Stufe 90 an ein Reaping.

### SAM

```
├ 1  Burst      Ogi Namikiri / Kaeshi
├ 2  AoE        ≥3 Gegner: Tenka/Goken-Zweige
├ 3  AoE        Ogi, wenn sein Ziel mehr als einen Gegner trifft
├ 4  Buff       Fugetsu/Fuka-Aufrechterhaltung
├ 5  Combo      Gekko/Kasha mit Positionals
└ 6  Opener     High-End-Duty-Sonderfall
```

Einziger Job mit zweistufiger Gegnerzahl-Staffelung direkt in `GeneralGCD`: die Iaijutsu-Flächenzweige nach der Gestalt
der Flächenkombo (`AoeComboReaches`), Ogi nach den Gegnern, die sein gewähltes Ziel mit trifft (`AffectedTargets`).

**Zählung in der Gestalt der Kombo** (allgemeine Regel: Konzept 03, „C3 · AoE-vs-ST-Verzweigung“). Der Samurai zählt
nicht in Nahkampfreichweite (3 Yalm), sondern in der Gestalt seiner Flächenkombo: ab Stufe 86 Fuko, 5 Yalm um ihn;
darunter Fuga, im Spiel ein Kegel von 8 Yalm vor ihm (Job-Guide Samurai, 16.12.2026). Unter Stufe 86 zählt ein Gegner,
wenn ihn der Kegel von Fuga trifft (Konzept 03, „Der Winkel eines Kegels“) und er in den 5 Yalm von Mangetsu und Oka
steht: Nur dann treffen ihn beide Schritte der Kombo. Ein Kreis von 8 Yalm zählte Gegner neben, hinter und jenseits
davon mit, und die Kombo ginge auf weniger, als sie braucht.

**Zwei Sen ohne drittes: Tenka Goken auch am einzelnen Gegner** (A1831). Setsu bringt erst Yukikaze (Stufe 50), Tenka Goken und Kasha kommen mit
Stufe 40. Auf 40 bis 49 füllen Gekko und Kasha zwei Sen; Midare Setsugekka braucht drei, Higanbana genau eines. Blieben die zwei stehen, käme
Higanbana den ganzen Kampf nicht wieder: 200 Potenz und 50 je Tick über 60 s, 1.200 zusammen. Tenka Goken geht deshalb dort bei zwei Sen
auch auf einen Gegner. Es trifft mit 300 Potenz, so viel wie ein Komboschritt (Gyofu 200, Jinpu 300, Gekko 370, Mittel 290; Wirktexte der Endstufe), und leert
die Leiste. Dasselbe gilt, wenn Yukikaze abgewählt ist. *Preis:* die Wirkzeit eines Iaijutsu im Stand.

**Fernangriff** (allgemeine Regel: Konzept 03, „Beim Herankommen wartet der Nahkämpfer“). Enpi geht, sobald der Kampf läuft; vor Kampfbeginn
eröffnet er in High-End-Inhalten nicht (`SAM_Reborn.UseComboStarters`, `InCombat`, A1440), weil der Pull dort dem Tank gehört.
Die Warteregel rechnet seine Leiste mit: Enpi bringt 10 Kenki, Gyofu 5; 25 Kenki sind ein Shinten zu 250 Potenz (Wirktexte).
Enpi steht damit bei 200 gegen 290, die Grenze bei 1 − 200/290 = 0,31 GCD (bei 2,14 s GCD 0,66 s) statt 0,58 ohne Leiste.
- *Keine Sperre am Kampfanfang.* Upstream hielt Enpi in den ersten 15 GCDs eines High-End-Kampfs zurück (seit dem
  12.04.2026, ohne Begründung im Commit): Rund 32 s lang blieb der GCD außer Reichweite leer, je GCD 200 Potenz einschließlich Kenki.
  Der denkbare Grund, ein verlorener Stapel Meikyo Shisui im Opener, trifft nicht zu: In den Mitschnitten fielen 32 von
  270 Enpi unter Meikyo Shisui, und bei keinem der 19 mit folgender Statuszeile sank die Stapelzahl binnen 1,5 s danach
  (24.12.2026). Andere Samurai nutzen Enpi dort: 64 der 270 fielen in den ersten 35 s eines Kampfs.
- *Preis:* Steht er beim Kampfbeginn noch außer Reichweite und springt einen Augenblick später heran, wartet der erste
  Nahkampf-GCD die Wiederaufladung von Enpi ab, höchstens 90 Potenz; läuft er schon, greift die Warteregel.

**Meditate in der Pause** (allgemeine Erkennung: Konzept 03, „Pause im Kampf“). Meditate
(„Gradually increases your Kenki Gauge", nur im Kampf) fällt in der Pause; die Basiseinstellung verweigert es in
Bewegung, und es endet bei Bewegung. RSR hält es nicht wie einen Kanal (Konzept 03,
„Kanäle halten, solange sie nützen“): Die nächste Aktion beendet es absichtlich. In der Pause beendet es jede Abwehr
oder Heilung, die ohne Gegner in Reichweite fällt: die eigene Heilung (Second Wind), Tengentsu und Third Eye bei
angekündigtem Treffer auf ihn oder eigener niedriger Gesundheit. Sicherheit vor Kenki, so gewollt. Bloodbath nicht:
Es verlangt einen Gegner in Nahkampfreichweite (Konzept 02, „Bloodbath nur, wo getroffen wird“).
- *Preis:* Läuft der Samurai im Kampf aus 25 Yalm heraus, ohne dass eine Pause ist, fällt Meditate, sobald er steht. Es
  bricht bei der ersten Bewegung und kostet dann einen GCD-Takt.

**Ein bereites Kaeshi und Tendo gehen im Rudel zuerst** (A1603). Reicht die Flächenkombo, gehen Tendo Kaeshi Setsugekka und Kaeshi Setsugekka
vor der Flächenkombo, und unter Tendo geht Tendo Setsugekka statt Hagakure. Beide Kaeshi kosten nichts und verfallen nach 30 s; vorher kamen sie erst hinter der
Flächenkombo an die Reihe, die im Rudel jeden GCD nimmt. Unter Tendo ist Midare Setsugekka durch die Tendo-Fassung ersetzt, deshalb
ging mit drei Sen weder Midare noch Hagakure, und die Kombo lief mit voller Leiste weiter. *Im Kampf:* 1100 Potenz mit sicherem kritischem
Treffer (Kaeshi Setsugekka 680) auf einen Gegner statt 100 bis 120 je Gegner aus der Kombo; die Kombo läuft danach weiter. In sehr großen Rudeln brächte
sie im selben GCD mehr, doch der Kaeshi verfiele. Fehlen Fugetsu oder Fuka unter
Meikyo Shisui, geht Mangetsu oder Oka ohne ihren ersten Schritt.
Shoha geht auch, solange Ogi Namikiri bereitliegt: Ogi gibt selbst einen Stapel Meditation, bei drei Stapeln verfiele er. Ob Ogi bereitliegt,
sagt der Status Ogi Namikiri Ready.

**Ogi Namikiri fällt in der letzten Gelegenheit, wenn Higanbana ausbleibt** (Baustein: Konzept 03,
„Rückfälle vor Ablauf“). Ogi Namikiri wartet auf einem Boss auf Higanbana. Kommt Higanbana nicht — abgeschaltet, oder
„Prevent Higanbana use if theres more than one target" (ab Werk an) sperrt es über `NumberOfAllHostilesInRange`, während
der Flächenpfad von Ogi auf seinem Ziel nur einen Gegner trifft (`AffectedTargets`) —, fällt Ogi in der letzten Gelegenheit; sonst
verfiele es samt Kaeshi. Der Rückfall rechnet die Wirkzeit von Ogi mit ein.

#### Meikyo Shisui und Higanbana

**Gilt (A962): die Nutzung von The Balance.** The Balance (Samurai Basic Guide, „Patch Applicable: 7.4"; Opener-Bild
„Dawntrail Patch 7.05") nutzt Meikyo Shisui im Fenster jeder Minute, um Higanbana „right on time" zu setzen – Iaijutsu
verbraucht keinen Meikyo-Stapel –, und drückt Meikyo nach seiner „15 second rule", wenn Higanbana ausläuft, während die
Sen noch aufgebaut werden. `SAM_Reborn` tut dasselbe: Higanbana geht auch unter Meikyo. Meikyo geht nur in einer von
drei Lagen: Higanbana liegt auf dem Ziel, Fugetsu oder Fuka fehlt dir (Kampfbeginn, nach einer Pause), oder Higanbana
darf auf diesem Ziel nicht gehen – im Rudel und auf einem Gegner, der vorher fällt (*Lage ohne Higanbana*). Ein weiterer Auslöser – Higanbana im Erneuerungsfenster oder nicht auf dem
Ziel, nicht genau ein Sen, keine Kombo begonnen, und dazu Higanbana auf dem Ziel oder Fugetsu oder Fuka fehlt – nimmt
auch die letzte Ladung. Die Modellrechnung vergleicht mit der Warteregel: Meikyo wartet, solange Higanbana in sein
Erneuerungsfenster fällt. Das Erneuerungsfenster bleibt seine Einstellung (ab Werk 6 GCDs).

- *Was es im Kampf ergibt* (`samurai_balance_model.py`, ein Boss, Potenzen Job-Guide 7.5): Über 60 Kombinationen aus
  GCD-Länge (2,10, 2,14, 2,17, 2,20 s), Erneuerungsfenster (2, 4, 6 GCDs) und Kampflänge (3, 5, 7, 10, 15 min) bringt
  die Nutzung von The Balance gegenüber der Warteregel im Mittel +0,29 % Potenz, zwischen −0,59 % und +1,60 %, in 4
  Fällen weniger. Bei zehn Minuten und GCD 2,17 s liegt Higanbana 97,3 % statt 93,7 % der Zeit, 79,2 statt 15,8 s werden
  überschrieben, gleich viele Tendo und Midare, keine Ladung verfällt.
- *Warum keine Mischung:* Kein Teil allein trägt den Gewinn – nur Higanbana unter Meikyo +0,11 % im Mittel, aber bis
  −1,60 %; nur Meikyo nach The Balance −0,02 %. Und keine feste Regel erreicht in jedem Fall das Beste aus beiden: Über
  30 Fälle (GCD 2,10 bis 2,20 s, 3 bis 15 min; das Raster nennt A962 nicht, und das Modell legt diese Rechnung nicht ab,
  sie ist nicht nachrechenbar) und je fünf Erneuerungsfenster liegt die Nutzung von The Balance mit 6 GCDs im Mittel
  0,13 % unter dem Besten je Fall, die Warteregel 0,45 %. Die Fälle, in denen die Warteregel vorn lag, wechseln mit der
  GCD-Länge um Hundertstelsekunden (2,14 s: −0,43 % bei 15 min, 2,17 s: +0,77 %); das ist die Lage der Fenster
  zueinander, keine Lage im Kampf, an der eine Regel ansetzen könnte. *Preis:* in diesen Lagen bis −0,59 % gegen die
  Warteregel; nicht gegen The Balance, mit der die Rotation gleich spielt.
- *Kein fester Wert:* „15 second rule" ist der Name bei The Balance; RSR liest keine 15 s, sondern das
  Erneuerungsfenster von Higanbana – seine Einstellung in GCDs, mit der laufenden GCD-Länge. *Geprüft, seine Frage vom
  21.11.2026 („wert nicht ingame erkennbar?"):* ein Auslöser ganz aus dem Spiel, die Restzeit von Higanbana gegen die
  kürzeste Kombo bis zu genau einem Sen ohne Meikyo (2 GCDs ohne Sen, 3 mit drei, 5 mit zwei), über 90 Fälle (Raster
  ebenso weder genannt noch im Modell abgelegt) gegen das Erneuerungsfenster: im Mittel −0,004 %, in 7 Fällen bis +0,07
  %, in 3 bis −0,59 %. Er trägt nichts; es bleibt das Erneuerungsfenster, das auch Higanbana selbst liest.
- *Lage ohne Higanbana* (A1292): Unter mehreren Zielen sperrt `HiganbanaTargets` Higanbana, und auf einem Gegner, der in
  weniger als 48 s fällt, die Restzeit-Sperre (Konzept 03, „Das Ende der Gruppe“). Sie gilt auch auf einem Boss (A1483), außer in
  Savage, Extreme und Ultimate, wo Phasenwechsel die Schätzung verkürzen und erst „stirbt gleich“ sperrt. *Gerechnet*
  (`samurai_balance_model.py`, Kampflängen 20 bis 420 s, GCD 2,10 bis 2,24 s, Meikyo frei, sobald Higanbana ausbleibt):
  In Kämpfen unter 100 s bringt die Sperre rund 250 bis 340 Potenz, über alle Längen −270 bis −30, also unter
  0,1 %. Meikyo
  verlangt Higanbana auf dem Ziel deshalb nur, wo Higanbana gehen darf (`HiganbanaComes`). Sonst geht er nach denselben
  Bedingungen wie mit Higanbana, also nach einem Iaijutsu, dessen Tsubame-gaeshi bereitsteht, die letzte Ladung nur,
  wenn die nächste binnen eines GCDs da ist. *Im Kampf:* Im Rudel kommen die Flächen-Sen nach dem ersten Goken aus zwei
  statt vier Weaponskills, statt dass zwei volle Ladungen (55 s) stehen. Der Auslöser „Higanbana fällig“ verlangt
  umgekehrt, dass Higanbana kommt. *Preis:* Die Ladung, die das Rudel verbraucht, fehlt einem Boss, der binnen 55 s
  folgt; die andere bleibt ihm. Auf einem neuen Boss wartet Meikyo weiter auf das erste Higanbana.
- *Grenzen des Modells:* Positionale stets getroffen, keine Kritischen, keine Bewegung und keine Pause, Kenki
  ausgelassen, ein Ziel. Midare, Tendo, Ogi und ihre Kaeshi sind sicher kritisch; mit 1,4 statt 1 auf ihnen bringt die Nutzung von The Balance im Mittel +0,23 % (−1,13 bis
  +1,52 %), mit 1,6 +0,21 %, wieder in 4 von 60 Fällen weniger. Die Entscheidung hält.
- *Gegenthesen* (A962): *Kein Defekt* – der Gewinn liegt im Promillebereich, unter der Unschärfe des Modells; trägt
  nicht, weil das Ziel der Rückstand gegen The Balance ist und die Rotation jetzt gleich spielt. *Option falsch* – in 4
  von 60 Fällen war die Warteregel besser, bis 0,59 %; keine Bauart behält das ohne den Rückstand in den übrigen (*Warum
  keine Mischung*). *Ausgeliefert, und nichts ändert sich* – unter mehreren Zielen sperrt `HiganbanaTargets` Higanbana
  weiter (*Lage ohne Higanbana*); im Einzelzielkampf greift die Regel jede Minute.
- *Opener:* Konzept 14, „Samurai und Monk“.

#### Kenki-Verklemmung, wenn Zanshin bereit ist und nicht gehen kann

*Gilt (A925):* Mit „Zanshin Ready“ geht der Kenki-Verbrauch weiter, solange danach noch die Kosten von Zanshin bleiben –
Kenki ab Zanshins Kosten plus denen des Verbrauchers (aus dem Aktionsblatt: 50 und 25; `SAM_Reborn.AttackAbility`).
Zanshin bleibt so immer bezahlbar, und die Leiste läuft nie in die Sperre der Kombo. *Im Kampf:* Statt Auto-Attacke
kommen Shinten und die Kombo; ist Zanshin dann möglich, geht es mit den verbliebenen 50 Kenki. *Grund (seine Meldung vom
19.11.2026: „bei der trainingspuppe macht der samurai nur autoattacke über einen längeren zeitraum“):* Die Kombo-Schläge
sperren sich gegen Überlauf (`SamuraiRotation`, Upstream bd9c156b0): Hakaze, Gyofu, Jinpu, Shifu, Fuga bis 95 Kenki,
Gekko, Kasha, Mangetsu, Oka, Fuko bis 90, Yukikaze bis 85. Spart die Rotation für Zanshin jedes Kenki, solange
„Zanshin Ready“ liegt, und kann Zanshin nicht gehen – kein Ziel, außer Reichweite (8 y) –, steigt Kenki mit jedem
Kombo-Schlag bis 100; dann ist kein GCD mehr zulässig, und ausgegeben wird nichts, bis „Zanshin Ready“ abläuft (30 s).
Gemessen in seinem Mitschnitt vom 19.11.2026 (Living Memory, Build c93ec988b): 28,3 s und 15,9 s ohne GCD, beide nach
Ikishoten; die Leiste (Mitschnittzeile 31) stand ab Jinpu um 20:12:54,9 auf 100 Kenki, bis Senei um 20:13:22,5 sie auf
75 senkte; „Zanshin Ready“ lag in beiden Strecken ungenutzt (Zanshin ohne Ziel, A923).
*Klasse (alle Basisrotationen, 19.11.2026):* Leistensperren auf GCDs tragen außer dem Samurai der Krieger (Storm's Path
bis 80 Beast Gauge), der Dunkelritter (Stalwart Soul bis 80 Blood), der Ninja (Armor Crush, NIN,
„Armor Crush nur bei höchstens 3 Kazematoi“) und der Monk (Meditation unter 5 Chakra). Bei allen gibt es neben dem
gesperrten GCD einen ohne Sperre (Storm's Eye, Unleash, Aeolian Edge, die Formen); nur beim Samurai trägt jeder
Kombo-Schlag eine. Den Rest der Klasse – ein GCD, der nicht gehen kann, ohne dass eine Alternative kommt – deckt der
Ausweg aus dem Leerlauf (Konzept 03, „Dynamische Rotation: geht eine Aktion nicht, kommt eine Alternative“).
*Falsifikation:* (1) kein Defekt – widerlegt an Leiste und Spur. (2) Option falsch, Zanshin fehlt dann Kenki – nein: es
bleiben immer seine Kosten. (3) ausgeliefert, nichts ändert sich – Shinten selbst kann nicht gehen (außer
Nahkampfreichweite); dann geht auch die Kombo nicht, die Lage ist eine andere.
*Wege und Ränder (A923 bis A926):*
- *Kenki-Wege am Code:* Jeder Stand, in dem die Kombo sich sperrt (über 85, 90 oder 95 Kenki), hat einen Verbraucher
  (A925): Zanshin ab 50 (bereit), Shinten oder Kyuten ab 50, Senei oder Guren ab 25 bei laufendem Ikishoten. Keiner
  dieser Wege hängt an einer Sperre, die die Kombo zugleich hält.
- *Pull ohne Countdown (A924):* Der Countdown-Pfad liefert Meikyo Shisui (bis 14 s vor dem Pull) und True North (bis
  5 s); beide nennen keine Potenz und gehen vor dem ersten GCD. Ein Trank geht dort nicht: `UseBurstMedicine` lehnt
  außerhalb des Kampfes ohne Countdown für jede Rotation ab (A433).
- *Puppenreihe (A923):* Zanshin, Kyuten, Guren und die Flächen-Iaijutsu zählen die Nachbarpuppen als Ziele.
- *Pull-Vorbereitung:* Sie läuft nach dem Zurücksetzen von Zielvorgabe, Sonderende und Heilprüfung, die die Wahl des GCD
  gesetzt haben kann (A926).
- *Upstream-Zeilen ohne Wirkung im Kampf, belassen:* `MeleeMeditationcheck` nennt Tendo Goken doppelt; der Meikyo-Zweig
  prüft `!HasFugetsuAndFuka` ein zweites Mal, nachdem der erste Zweig dafür schon zurückkehrt.
- *Positionals:* Gekko und Kasha wählt die Rotation nach Stellung; die Stellung selbst macht BossMods Bewegungsmodul
  (Konzept 02, „Bewegung in die Seite über BossMods Bewegungsmodul“).

### VPR

```
├ 1  Burst      Ouroboros / Generation-Kette (4 Stufen)
├ 2  Ressource  Serpent's Ire / Offering
├ 3  Combo      switch über (HasGrimHunter, HasGrimSkin)
├ 4  Combo      switch über 4 Stung/Bane-Flags
└ 5  Ranged     Uncoiled Fury / Writhing Snap
```

Mit dem Reaper (Enhanced Gallows/Gibbet, Enhanced Cross/Void Reaping) einer von zwei Jobs, die `switch` über Status-Tupel verwenden statt `if`-Ketten.

**Die Stufe der Combo ist eine Zahl, kein Satz von Bits (A1695).** Die Leiste nennt, was als Nächstes folgt: 1 Vicewinder gewirkt (beide Coils offen),
2 nur noch Swiftskin's Coil, 3 nur noch Hunter's Coil, 4 bis 6 dasselbe für Vicepit und die Dens, 7 bis 10 die vier Generations; ebenso zählt
die Folge aus Serpent's Tail 1 Death Rattle, 2 Last Lash, 3 bis 6 die vier Legacies. Verglichen wird auf Gleichheit. Als Bits gelesen,
gälten bei Stufe 3 beide Coils als offen, bei Stufe 5 (ein Den ist gewirkt) beide Dens und beide Coils und bei der ersten Legacy auch
Death Rattle: RSR nennte eine Aktion, die das Spiel ablehnt. Meist verdeckt das die Reihenfolge – der gewirkte Coil ist der letzte GCD,
sein Buff der längere –, nicht aber nach einem Fernangriff zwischen beiden Coils: Dann stünde der schon gewirkte wieder zur Wahl.
`CountDownAction` springt mit Slither zum Ziel, nur von außerhalb der Nahkampfreichweite (`PullGapCloser`; Konzept 02,
„Der Sprung zum Ziel am Ende des Countdowns", A347).

---

## Physische Fernkämpfer

### BRD

```
├ 1  DoT        Iron Jaws (zwei Zweige: normal + Vorzieh-Refresh)
├ 2  Burst      Resonant Arrow / Apex / Radiant Encore / Blast Arrow
├ 3  DoT        Stormbite / Caustic Bite, wo der Biss mehr bringt als die Fläche
├ 4  AoE        Shadowbite → Wide Volley → Ladonsbite → Quick Nock
├ 5  DoT        Stormbite / Caustic Bite (je ±Level)
└ 6  Filler     Refulgent → Straight Shot → Burst Shot
```

Ein noch nicht gesetzter Biss geht vor die Fläche, solange er bis zum Fall des Gegners mehr bringt (Konzept 03,
„Fälliger DoT vor dem Flächenzauber“, A1465); unter Barrage nicht.

Slots, die nur der Barde unter den Fernkämpfern belegt (`DispelAbility`): Konzept 02,
„Physische Fernkämpfer (BRD · MCH · DNC)“, „Wo die Gruppe auseinanderläuft“.

**Soul Voice wartet auf Battle Voice.** Soul Voice bleibt bis zu 25 s bei der Schwelle
„Soul Voice Threshold for Apex Arrow" (ab Werk 100), wenn Battle Voice kommt — Apex Arrow im Burst ist mehr wert als der
Überlauf. Rechnung: Soul Voice wächst je Repertoire um 5, im Lied zu 80 % alle 3 s (The Balance, Bard Basic Guide) und mit jedem Empyreal Arrow (15 s), zusammen rund 1,7 je Sekunde; bei
7 Potenz je Punkt (Apex Arrow 140 bei 20 bis 700 bei 100) verfallen in 25 s bis zu 42 Punkte, 290 Potenz. Dagegen
treffen Apex Arrow (700) und Blast Arrow (700) unter Raging Strikes (+15 %), Radiant Finale (bis +6 %) und Battle Voice
(+20 % direkter Treffer [Schätzung: rund +5 % Schaden]) – rund 28 % auf 1400, rund 390 Potenz. *Die Frist:* In einer Simulation über 4 bis 12 Minuten (Zufall je
Tick, unter den Buffs ab 80 Punkten) bringt jede Frist zwischen 17 und 40 s gleich viel, keine Frist rund 65 Potenz je zwei Minuten weniger, 48 s rund 25, 65 s rund 530; die 25 s
liegen in der Mitte. The Balance setzt den letzten Pfeil davor rund 50 s vor Battle Voice; danach hält auch dort die volle Leiste.

**Apex Arrow und Battle Voice ohne DoT** (A1603). Apex Arrow wartet auf Iron Jaws nur, wenn ein eigener DoT auf dem Ziel liegt und mit dem
nächsten GCD endet. Fehlt er ganz – im Rudel, nach einem Zielwechsel, mit „DoT nur auf Bosse“ –, geht Apex Arrow; die Abfrage der
Restzeit nannte einen fehlenden DoT „endet gleich“ und hielt den Pfeil dort für immer (700 Potenz auf das Ziel, dazu Blast Arrow, und
die Leiste lief über). Battle Voice, und mit ihm Radiant Finale und Raging Strikes, wartet auf beide DoTs nur, wo sie gelegt werden: nicht im Rudel,
in dem Quick Nock oder Ladonsbite geht, und nicht auf einen Gegner, den die Einstellung ausnimmt (`DotsReadyForBurst`). Sonst fiel in einem
Rudel ohne DoTs kein Burst. *Preis:* Beginnt der Burst im Rudel, fehlt er einem Boss, der binnen zwei Minuten folgt – wie bei jedem
anderen Job, dessen Burst mit „Burst automatically“ auch im Rudel fällt.
Vor Mage's Ballad (Stufe 30) geht Raging Strikes auch vor Quick Nock und Wide Volley. Ob ein Lied oder eine Fähigkeit gelernt
ist, fragt der Barde samt ihrem Auftrag.

**Empyreal Arrow auf Abklingzeit.** Empyreal Arrow geht, sobald er bereit ist und ein Lied läuft; er wartet nicht auf
Raging Strikes.
- *Anforderung:* The Balance, Bard Skills Overview (wörtlich gelesen am 19.12.2026): „Try to keep Empyreal Arrow on a
  tight cooldown as much as possible without delaying GCDs.“ Im Kampf: Jeder Einsatz trifft (260 Potenz) und gibt einen
  Repertoire-Effekt des laufenden Liedes; ein Einsatz, der wartet, schiebt jeden späteren um dieselbe Zeit.
- *Nullvariante* (Upstream a1013370d, Bedingung in c79f584a5 verschärft): Empyreal Arrow geht nur, solange Raging
  Strikes abkühlt und nicht binnen 15 s wieder bereit ist. Er wartet also, solange Raging Strikes bereit steht, und in
  den letzten 15 s vor dessen Rückkehr – bei 15 s Abklingzeit fast einen ganzen Einsatz je Zwei-Minuten-Zyklus, sobald
  der Zeitplan um einen GCD verrutscht ist. Im Opener wartet er, bis beide DoTs, Battle Voice und Radiant Finale liegen
  und Raging Strikes fällt. Mit „Burst automatically“ aus drückt RSR Raging Strikes nie (`IsBurst` in der Bedingung);
  dann steht Raging Strikes dauerhaft bereit, und Empyreal Arrow geht im ganzen Kampf kein einziges Mal – auch ohne
  die 15 s, die c79f584a5 hinzufügte.
- *Optionen:* (0) Upstreams Halt. (a) Auf Abklingzeit, ohne Bedingung an Raging Strikes. (b) Halten nur, wo es keinen
  Einsatz kostet (`HoldCostsUse`, Konzept 03, „Eine Abklingzeit wartet auf einen Buff nur, wo das keinen Einsatz
  kostet“).
- *Abwägung im Kampf:* (0) gewinnt für einen gehaltenen Einsatz höchstens den Aufschlag der Buffs auf 260 Potenz (Raging
  Strikes +15 %, dazu Radiant Finale und Battle Voice) und verliert dafür bis zu einem fast ganzen Einsatz
  samt Repertoire-Effekt; mit dem Burst aus verliert er jeden. (b) hält bei 15 s Abklingzeit nur in den letzten Sekunden vor
  dem Tod des Ziels ohne Verlust und vor dem ersten Schaden eines Bosses, wo die Restzeit unbekannt ist, immer – also
  genau im Opener, gegen The Balance. (a) verliert nur den Aufschlag auf einen Einsatz, der kurz vor Raging Strikes
  fällt; jeder Einsatz bleibt.
- *Entscheidung:* (a). `BRD_Reborn.AttackAbility` drückt Empyreal Arrow, wenn ein Lied läuft. Die Bedingung an
  das Lied bleibt, weil Empyreal Arrow nur während eines Liedes Repertoire gibt (Wirktext, Spielblätter über xivapi,
  19.12.2026); die Lieder hängen an keiner Burst-Bedingung
  (`TrySongTrackAction`) und decken mit 43, 43 und 34 s die 120 s (A382). Ohne Lied wartet er nur, wenn RSR eines bis zum nächsten GCD drücken kann, also vor dem ersten; nach einer
  Wiederbelebung ist das Lied fort und kommt bis zu rund 40 s nicht zurück, und das Warten kostete bis zu zwei Einsätze zu 260 Potenz. Ein
  abgewähltes oder nicht erlerntes Lied hält ihn nie auf.
- *Kein Halt für Battle Voice bei abkühlendem Radiant Finale* (A1743). RSR drückt Battle Voice erst, wenn auch Radiant Finale bereit ist. Kühlt
  Radiant Finale noch ab, während Battle Voice bereit steht, kommt Battle Voice also in keinem Einschub bis dahin, und ein freigehaltener Platz
  bleibt leer. Radiant Finale hat 110 s Abklingzeit, Battle Voice 120 s (Spielblätter über xivapi, 01.01.2027); die Lage entsteht, wenn Radiant
  Finale mehr als 10 s nach Battle Voice fiel oder der Spieler es selbst außer der Reihe drückt. *Im Kampf:* Der Spieler drückt Radiant Finale allein in
  Sekunde 100; Battle Voice ist ab 120 bereit, Radiant Finale ab 210. Mit dem Halt fielen 90 s lang weder Empyreal Arrow noch Pitch
  Perfect, Sidewinder oder Heartbreak Shot, also allein sechs Empyreal Arrow zu 260 Potenz. *Dagegen:* Der Halt hebt die Einschübe für die
  Buffs auf. Widerlegt: Das tun die Regeln der einzelnen Aktionen (Sidewinder wartet 10 s vor Battle Voice und Radiant Finale, Heartbreak Shot
  spart seine Ladungen), und Empyreal Arrow verliert durch Warten mehr, als die Buffs ihm geben.
- *Falsifikation.* Kein Defekt? Mit dem Burst aus ging Empyreal Arrow nie, und The Balance verlangt die Abklingzeit.
  Option falsch? Brächte der Aufschlag unter den Buffs mehr als ein Einsatz, wäre Halten richtig; er bringt höchstens
  rund ein Viertel von 260 Potenz [Schätzung: Radiant Finale und Battle Voice als rund +10 %], ein Einsatz 260 Potenz
  und einen Repertoire-Effekt. Ausgeliefert, und nichts ändert sich? Widerlegt für den Burst-Schalter, an dem jede
  Halteregel davor hängt; wo eine Einwebung mit mehr Wert den Platz nimmt, ist die Verspätung gewollt. In
  der Spur nicht messbar, im ACT-Mitschnitt an den Abständen der Zeilen 21 von Empyreal Arrow (15 s plus Webeversatz,
  auch mit dem Burst aus).

### MCH

```
Hook-Profil  CountDown · GeneralGCD · Emergency · Attack · DefenseArea · DefenseSingle · HealSingle
             · DisplayRotationStatus
```

**12 Level-Ketten-Glieder** (gezählt am 02.10.2026) — mit Abstand die meisten aller Jobs. MCHs `GeneralGCD` ist fast
vollständig eine Abfolge von Aufstiegsstufen. Reassemble und die Buffs: Konzept 17.

**Doppelschach und Schachmatt gehen, sobald eine Ladung bereit ist** (A1336; darunter Gauss Round und Ricochet):
- *Regel:* Jede Ladung fällt im nächsten freien Weave, zuerst die Aktion mit mehr gespeicherter Ladezeit. RSR sammelt
  nicht für den Burst der Gruppe oder den Trank. Vorrang im Weave haben Reassemble, Laufstabilisator, Wildfire, die
  Automaton Queen und Hypercharge.
- *Mechanik* (xivapi, 23.12.2026): je drei Ladungen zu 30 s, 180 Potenz auf das erste Ziel, 30 % weniger auf jedes
  weitere. Jeder Blazing Shot (240 Potenz, fünf je Überhitzung) und Heat Blast nimmt beiden je 15 s ab. Eine
  Überhitzung gibt so 150 s Ladezeit zurück, fünf Einsätze – genau so viele, wie zwischen fünf Blazing Shots Platz
  haben. Wer mit vollen Ladungen in die Überhitzung geht, verliert die Rückgabe.
- *Gemessen* (Mitschnitt vom 09.12.2026, 39 Minuten Kampf als Maschinist, damals ohne Sammeln): 510 Einsätze, 13,0 je
  Minute, 309 Blazing Shots. 261 Einsätze (51 %) lagen in einem Raidbuff eines anderen oder im Trank, die zusammen 36 %
  der Zeit deckten, ohne die Lieder des Barden. Die Einsätze fallen also ohne jede Regel 1,42-mal so oft in ein Fenster,
  wie die Zeit es erwarten ließe: Die Überhitzung liegt im Burst.
- *Optionen, gerechnet* (`machinist_balance_model.py`, Teil 5; acht Kämpfe von 162 bis 337 s mit den Buffzeiten dieses
  Mitschnitts, je fünfmal um bis zu 6 s verschoben; Änderung am Schaden beider Aktionen gegen (0)):
  (0) sofort – geltend. (a) Bis kurz vor dem Überlaufen halten, außer in Überhitzung und Fenster: −2,6 %, weil die
  Überhitzung auf volle Ladungen trifft. (b) Nur sammeln, wenn das nächste Fenster nach der Uhr der Gruppe in höchstens
  H Sekunden kommt und vor den vollen Ladungen: H = 5 s +0,05 %, 10 bis 20 s −0,02 bis −0,09 %, 40 s −0,4 %, 60 s
  −0,8 %. (c) Sammeln, solange Heat für Wildfire zurückgehalten wird: am regelmäßigen Raster gerechnet nicht besser als
  (b) mit 20 s.
- *Abwägung:* (b) gewinnt nur, wo alle Buffs der Gruppe genau alle 120 s gemeinsam liegen (bis 1 % bei 20 s). In den
  gemessenen Kämpfen liegen sie bis zu 30 s auseinander; ein Einsatz, der auf den ersten wartet, verpasst nichts, was
  der sofortige nicht auch trifft. Der Gewinn liegt unter der Streuung des Modells, der Preis ist eine Regel, die an der
  Uhr anderer Spieler hängt.
- *Abweichung von The Balance:* Der Machinist Basic Guide (Stand Patch 7.3, gelesen am 16.12.2026) rät, für Burst und
  Trank zu sammeln, ohne einen Betrag zu nennen. Der Rat gilt für Gruppen mit gemeinsamem Raster; die Messung oben zeigt,
  dass der größte Teil davon über die Überhitzung ohnehin geschieht.
- *Lagen:* Allein, zu zweit und in Gruppen ohne Raidbuffs gibt es kein Fenster, sofort ist dort immer richtig. Unter
  Trank oder Karte des Astrologen fällt, was bereit ist. „Burst automatically“ aus hält diese Aktionen nicht: Sie sind
  keine Burst-Fähigkeiten, ihr Zurückhalten ließe sie überlaufen.
- *Falsifikation:* *Kein Defekt, das Sammeln brachte die Ladungen ins Fenster:* 27 % mehr Einsätze im Fenster, aber 4 %
  weniger insgesamt; bei 5 bis 10 % Aufschlag überwiegt der Verlust. *Option falsch, eine feste Gruppe hat das Raster:*
  zutreffend, dort bleibt bis zu 1 % des Schadens zweier Aktionen liegen; ein Mitschnitt einer solchen Gruppe zeigte
  es am Verhältnis von Einsätzen zu Zeit im Fenster. *Nichts ändert sich:* In der Überhitzung und im Fenster nicht;
  dazwischen fällt die Ladung sofort, statt auf das Fenster zu warten.
- *Prüfgrad:* Modell an gemessenen Buffzeiten, Mitschnitt vor dem Sammeln. *Vorhersage* (von Hand am nächsten Mitschnitt
  mit eigenem Doppelschach): Einsätze geteilt durch (Kampfzeit / 15 s + Blazing Shots) liegen wie am 09.12.2026 bei rund
  1,1; widerlegt unter 1,0.

**Hypercharge über Heat gegen Trash ohne Wildfire-Ausrichtung** (A169). Mit „Only use Wildfire on Boss targets" fällt
Hypercharge über Heat auf einem Nicht-Boss wie ohne Wildfire-Ausrichtung, sobald die Werkzeuge es zulassen, und nur,
wenn die Kombo die Überhitzung überdauert (Dauer aus dem Wirktext). WrathCombo macht es ebenso
(`ShouldUseHyperchargeST`; Konzept 15, „Antwort“). Grund: Ohne diese Regel hielte RSR Heat dort für ein Wildfire zurück,
das nie fällt; Hypercharge käme erst bei 100 Heat, gegen Trash gäbe es weniger Überhitzungen, und Heat liefe über.
Das gilt ebenso für Hypercharged aus Barrel Stabilizer: Die Basisrotation lässt Hypercharge mit Hypercharged ohne Heat zu (`HasHypercharged`), und derselbe Zweig nimmt es.
*Optionen:* (0) Nullvariante: Heat wartet auch gegen Trash auf Wildfire – Hypercharge erst bei 100 Heat, weniger
Überhitzungen, Heat läuft über. (A) Gebaut: gegen einen Nicht-Boss mit „Only use Wildfire on Boss targets“ wie ohne
Wildfire-Ausrichtung. (B) Nie auf Wildfire warten, auch am Boss: Die Überhitzungen fielen dort neben Wildfire. *Abwägung
im Kampf:* (A) stärkt: Gegen Trash fällt jede Überhitzung, sobald Heat und Werkzeuge es zulassen, ohne Überlauf.
Schwäche: [Schätzung: Erscheint ein Boss kurz nach einer Überhitzung gegen Trash, fehlt deren Heat seinem ersten
Wildfire.] Chance: WrathCombo macht es ebenso. Bedrohung: keine für die Sicherheit. (0) verliert Überhitzungen, (B) die
Ausrichtung am Boss. Es überwiegt (A). *Falsifikation:* (1) *Kein Defekt:* widerlegt – ohne die Regel wartet Heat auf
ein Wildfire, das gegen Trash nie fällt. (2) *Option falsch:* die Schwäche. (3) *Ausgeliefert, und nichts ändert sich?*
Ohne „Only use Wildfire on Boss targets“ und gegen einen Boss.

**Hypercharged fällt in der letzten Gelegenheit, wenn Wildfire ausbleibt** (Baustein: Konzept 03,
„Rückfälle vor Ablauf“). Hypercharged (Barrel Stabilizer, eine Überhitzung ohne Heat) wartet in den übrigen Pfaden auf
Wildfire. Wird Wildfire vor einer Pause zurückgehalten, fällt Hypercharge in der letzten Gelegenheit. Gegen Trash mit
„Only use Wildfire on Boss targets“ wartet er nicht: Dort fällt er wie Hypercharge über Heat („Hypercharge über Heat
gegen Trash ohne Wildfire-Ausrichtung“). Preis: Folgt ein Boss innerhalb der Wirkdauer von Hypercharged, fehlt die freie
Überhitzung seinem ersten Wildfire-Fenster. Liegt Reassemble für ein Werkzeug bereit, wartet der Rückfall bis nach
dessen GCD, sofern Hypercharged bis zum Einschub danach hält; sonst geht Hypercharge vor, und Reassemble landet auf
einem Blazing Shot — fünf freie Überhitzungs-Schüsse wiegen mehr. Gesperrt bleibt er während einer laufenden Überhitzung
(die Basisrotation lässt Hypercharge dort nicht zu, `!IsOverheated`).

**Queen Overdrive vor einer Pause und vor dem Fall der Gruppe.** RSR drückt Queen Overdrive (darunter Rook Overdrive) im
letzten GCD vor einer vorhergesagten Pause, wenn die Automaton Queen sonst erst in der Pause endet, und im letzten GCD vor dem
Fall der Gruppe, wenn sie länger liefe, als die Gruppe lebt (Konzept 03, „Das Ende der Gruppe“; gemessen an der
korrigierten Restzeit, *Die korrigierte Restzeit der Gruppe*: Die unkorrigierte war in 1 bis 8 s vor dem Fall im Median
um 28 bis 49 % zu lang; mit ihr fiele der letzte GCD vor dem Fall oft danach [Schätzung: am Maschinisten nicht gemessen]).
Ihr Wirktext: Ungewirkt
fällt der Abschluss „automatically immediately before shutting down" – in der Pause oder nach dem Fall der Gruppe trifft
er nichts. Die Restzeit-Sperre der Aktion (16 s, Upstream) gilt dafür nicht: Sie verweigerte den Abschluss genau dann,
wenn er nötig ist. Die Pause ist nur mit BossMod-Modul vorhergesagt; ohne Vorhersage ist sie erst bekannt, wenn sie
begonnen hat. Ebenfalls nur mit Modul verschießt der Maschinist Heat vor einer vorhergesagten Pause
(`BmrDumpBeforeDowntime`, ab Werk an).
- *Preis:* Liegt die vorhergesagte Pause später als gemeldet, verliert die Automaton Queen ihre letzten Angriffe zugunsten des
  Abschlusses.

**Die Automaton Queen auf einer fallenden Gruppe.** `MCH_Reborn` ruft sie ohne Restzeit-Sperre (Upstream seit 6d77e5089,
20.06.2025), solange nicht feststeht, dass die Batterie bis zum nächsten Kampf bleibt. Steht es fest, gilt die
Restzeit-Sperre der Automaton Queen (16 s, Upstreams Wert in der Aktion: 12 s Wirkzeit und Anlauf) gegen die Restzeit der Gruppe
(Konzept 03, „Das Ende der Gruppe“) und gegen eine vorhergesagte Pause (BossModReborn). Ob die Batterie bleibt, misst
RSR selbst (`MachinistRotation.BatteryKeptBetweenFights`): die Batterie am Ende eines Kampfes gegen die am Beginn des
nächsten im selben Gebiet, eine Spurzeile beim ersten Befund.
- *Grund:* Die Automaton Queen wirkt 12 s (Wirktext 16501) und braucht einen Anlauf bis zum ersten Schlag (Daedalus 74659a6:
  „ramps ~5s"). Fällt die Gruppe vorher, verpufft die Batterie. Bleibt sie bis zum nächsten Kampf, ist Zurückhalten
  besser; verfällt sie, ist ein Teil des Schadens besser als keiner. Ob sie bleibt, nennt kein Text (Job-Guide,
  consolegameswiki, The Balance; Daedalus behauptet es: „Battery carries to the next pull").
- *Verworfen* (A591): die Automaton Queen ohne Wissen über die Batterie zurückhalten – verfällt die Batterie, kostet der Halt
  den ganzen Schaden. Den Mittelwert der Restzeiten verwirft Konzept 03, „Das Ende der Gruppe“. *Ausgeliefert, und
  nichts ändert sich:* Bis zur ersten Messung der Batterie hält die Automaton Queen nie.

#### Auto Crossbow nur, wo es mehr bringt als Blazing Shot

Auto Crossbow fällt nur, wo es mehr bringt als Blazing Shot samt dem, was Blazing Shot nach sich zieht
(`MachinistRotation.AutoCrossbowOutdamagesBlazingShot`, gelesen von `MCH_Reborn`, A342). Blazing Shot nimmt Double Check
und Checkmate je 15 s Wiederholzeit ab, und beide treffen jeden Gegner im Umkreis von 5 Yalm um ihr Ziel; Auto Crossbow
nimmt ihnen nichts ab. Verglichen wird Auto Crossbow auf den Gegnern im Kegel mit Blazing Shot samt Überhitzungsbonus
und dem Anteil an Double Check und Checkmate, den die gekürzte Wiederholzeit kauft – auf so vielen Gegnern, wie diese
beiden von ihrem Ziel aus erreichen. Unter Stufe 92 treten Gauss Round und Ricochet an ihre Stelle, unter Stufe 68 Heat
Blast an die von Blazing Shot.

- *Woher die Zahlen kommen:* Potenzen, Abschlag je weiterem Gegner, die 15 s und der Überhitzungsbonus aus den Tooltips
  zur Laufzeit (`ActionTooltip`, englisches Blatt `ActionTransient` über Dalamuds SeString-Auswertung), die
  Wiederholzeit aus dem Spiel, die Zahl der erreichten Gegner aus der Zielwahl der beiden Aktionen. Damit folgt die
  Schwelle dem laufenden Patch und dem Stand der Gegner.
- *Was es im Kampf ergibt* (Job-Guide 7.5, `machinist_balance_model.py`): Stehen alle Gegner im Umkreis von Double Check
  und Checkmate, fällt Auto Crossbow ab 6 Gegnern; bei 3 Gegnern bringt Blazing Shot 692 gegen 540. Steht einer
  außerhalb, ab 4, stehen zwei außerhalb, ab 3. The Balance nennt dieselben Schwellen
  („Blazing Shot on 1-5, Auto Crossbow on 6+"; „If 1 target is out of range, Auto Crossbow is a gain on 4+ targets").
  Nach der AoE-Zahl allein fiele Auto Crossbow ab 3 Gegnern im Kegel – im gesammelten Rudel bis zu 22 % weniger je
  Hypercharge-GCD (A342).
- *Seine Einstellung bleibt die Untergrenze:* Die AoE-Zahl der Aktion (ab Werk 3) muss erfüllt sein, bevor verglichen
  wird. Unter 3 Gegnern gewinnt Auto Crossbow nie.
- *Rückfall:* Lässt sich eine Zahl nicht lesen, geht Auto Crossbow nach seiner AoE-Zahl allein. `DefenseTrace.log`
  schreibt je Stufe einmal, was gelesen wurde oder was fehlte.
- *Grenzen, bewusst hingenommen:* Der Vergleich nimmt an, dass Double Check und
  Checkmate ihre gewonnene Zeit auch nutzen – am Ende eines Rudels, wenn Ladungen verfallen oder Gegner sterben,
  überschätzt er Blazing Shot.
- *Optionen* (A342): (0) die AoE-Zahl allein – Auto Crossbow fällt ab 3 Gegnern im Kegel und verliert im gesammelten
  Rudel bis zu 22 % je Hypercharge-GCD; (a) die Vorgabe der AoE-Zahl auf 6 – trifft den gesammelten Fall, verfehlt den
  verteilten (ab 4 mit einem Gegner außerhalb), und Upstreams Abgleich der Vorgaben setzt dabei die gespeicherte
  Einstellung einmal zurück (`BaseAction.Config`); (b) der Vergleich zur Laufzeit, gewählt: Er trifft beide Fälle, folgt
  dem Patch und lässt die Einstellung als Untergrenze stehen.
- *Gegenthesen:* *Kein Defekt* – widerlegt durch die Rechnung, die beide Schwellen von The Balance bestätigt. *Option
  falsch* – liest die Auswertung eine Zahl nicht, gilt die AoE-Zahl wie in (0), ohne Verlust gegen sie; stufensynchron
  wertet RSR den Text auf der gespielten Stufe aus (`ActionTooltip`, `PlayerSyncedLevel`); verfallende Ladungen lassen Blazing
  Shot überschätzt (*Grenzen*). *Ausgeliefert, und nichts ändert sich* – wenn die Tooltips keine Zahl liefern, was die
  Spurzeile zeigt, und mit „Cleave“ oder ausgeschalteter AoE, wo Auto Crossbow ohnehin nicht fällt.

#### Flamethrower fällt anstelle des Füllers auf ein stehendes Rudel

Flamethrower fällt anstelle des Füllers auf ein stehendes Rudel (`MachinistRotation.FlamethrowerFits`, gelesen von
`MCH_Reborn` hinter „Use Flamethrower on a pack that stands still", ab Werk an, A380). Er trifft jeden Gegner im Kegel
vor dem Maschinisten 10 s lang jede Sekunde mit 120 Potenz (Job-Guide; die Sekunde nennt nur der deutsche Text,
„im Sekundentakt") und löst die GCD-Abklingzeit aus; jede andere Aktion, Bewegung und Drehung beendet ihn. Den Kanal
hält RSR nach Konzept 03, „Kanäle halten, solange sie nützen“.

- *Wann:* im Kampf, nicht überhitzt; auf so vielen Gegnern im Kegel, wie seine AoE-Zahl verlangt (ab Werk 3); kein
  Excavator und kein Full Metal Field bereit; Hypercharge weder nutzbar noch – bei genug Heat oder Hypercharged –
  innerhalb des Kanals wieder bereit; Air Anchor (darunter Hot Shot) und Chain Saw nicht innerhalb des Kanals bereit,
  Barrel Stabilizer und Wildfire ebenso nicht, solange Burst an ist (Wildfire nicht, wo die Rotation es ohnehin
  zurückhält: „Only use Wildfire on Boss targets" gegen ein Ziel ohne Boss-Symbol); Drill füllt seine Ladungen nicht
  innerhalb des Kanals auf. Der Kanal zählt ab dem Druck so lange, wie der Tooltip als Dauer nennt.
- *Wo:* Das Rudel steht (`DamageAreaSettled` mit dem Radius der Aktion – dieselbe Bewegungserkennung wie für
  Schadensflächen, aber nicht an deren Einstellung gebunden; die Option der Rotation trägt die Entscheidung), kein
  Flächenangriff ist angekündigt, gleich wie hart er trifft (`AreaHitAnnounced`, Konzept 13,
  „Wen die Unterdrückung erreicht“), und die Gegner überleben den Kanal, wo ihre Zeit bis zum Tod bekannt ist. Grund:
  Der Kanal bindet ihn an Ort und Blickrichtung; eine angesagte Fläche zwingt ihn zur Bewegung und kostet den Rest.
- *Warum ab drei Gegnern:* Er trifft elfmal zu 120, einmal sofort und dann jede Sekunde (The Balance, Skills Overview; consolegameswiki), 330 Potenz je Gegner und GCD-Zeit, und
  unterbricht die Autoangriffe („Cancels auto-attack upon execution“), rund 60 bis 100 Potenz je GCD-Zeit [Schätzung: Potenz eines Schusses 80 bis 100]. Was der Füller an Heat und
  Batterie einbringt, zählt gegen ihn: Batterie rund 237 Potenz je 10 (The Balance: 2660 der Automaton Queen sind rund 2367 des Spielers), Heat das, was
  Hypercharge daraus macht – 50 Heat kaufen fünf Blazing Shots (oder Auto Crossbow, wo er gewinnt) in der Zeit dreier
  Füller-GCDs, also rund 25 Potenz je Punkt auf einem Gegner, 37 auf zwei, 46 auf drei, 51 auf vier (`machinist_balance_model.py`). Auf zwei Gegnern stehen dann 660 gegen rund 650 bis
  690: kein Gewinn, dafür steht er 10 s fest und verliert den Rest, wenn er sich bewegen muss. Auf drei bleibt Flamethrower vorn (990 gegen rund 900 bis 940). The Balance: „If gauge is not
  usable, beats filler on 2+“; das ist bei RSR der Fall, wenn das Rudel fällt, bevor Heat und Batterie ausgegeben sind – dann überlebt es den Kanal ebenso wenig.
  Mit der AoE-Zahl 6 („Beats Air Anchor (incl. battery) on 6+") käme er bei RSR nie zum Zug (A380).
- *Zielwahl:* Das Spielblatt führt Flamethrower als auf den Wirkenden gezielt (`CastType` 1, Reichweite 0, Wirkradius
  12). `ActionTargetInfo` liest für diese Form die Gestalt aus dem Wirktext („in a cone before you",
  „in a straight line before you", `ActionTooltip.StatedShapeBeforeYou`) und zählt die Gegner im Kegel vor dem Spieler
  wie bei jedem anderen Kegel, den er selbst wirft. Grund: Als Aktion auf den Wirkenden hielte die Zielwahl ihn für eine
  Einzelzielaktion, suchte ein Ziel in 0 Yalm, fände keins und überginge die AoE-Zahl (A380). Unter allen
  Spieleraktionen haben nur Flamethrower und Apokalypsis (Blaumagier) diese Form (xivapi, 26.10.2026).
- *Abweichung von The Balance:* Der Guide nennt 11 s als Fenster, die Zahl seiner Treffer; der letzte fällt 10 s nach dem ersten. RSR rechnet ab dem Druck mit der
  angegebenen Dauer (10 s). Wird eine der großen Abklingzeiten genau in dieser letzten Sekunde bereit, kommt sie bis zu
  einer Sekunde später. Reassemble, Double Check und Checkmate wartet die Regel nicht ab; der Guide nennt sie nicht.
  Sie verfallen im Kanal nicht: Ladungen gehen, sobald sie bereit sind („Doppelschach und Schachmatt gehen, sobald eine
  Ladung bereit ist“), und vor dem Kanal stehen die großen Abklingzeiten, in deren Weaves die sechs Ladungen vom
  Kampfbeginn fallen. Nach dem letzten Einsatz fehlen je Aktion mindestens 60 s bis zur vollen Zahl, der Kanal dauert 10.
  Während des Kanals wartet auch Automaton Queen; Batterie verfällt dabei nicht, weil der Kanal keine einbringt.
- *Grenzen, bewusst hingenommen:* Der Kegel zählt mit 90° (Konzept 03, „Der Winkel eines Kegels“), belegt nur durch
  BossMod; das Spiel nennt ihn nicht.
- *Verworfen* (A380): die 11 s des Guides, weil sie Treffer zählen und das Spiel die Dauer im Wirktext nennt; eine
  Sperre für alle Kanäle aus derselben Erkennung, weil Meditate, Improvisation, Passage of Arms und Collective
  Unconscious je eine andere Entscheidung verlangen (Konzept 03, „Kanäle halten, solange sie nützen“).
- *Gegenthesen:* *Kein Defekt* – widerlegt: Ohne Ziel war die Aktion unerreichbar. *Option falsch* – auf zwei Gegnern
  tauschte sie Gleiches gegen Gleiches, deshalb ab drei; die Sperre hält nur RSRs eigene Aktionen, nicht die Bewegung (außer
  mit „Lock movement while casting“), Sicherheitswege gehen durch. *Ausgeliefert, und nichts ändert sich* – wo stets ein
  Gegner einen Flächenangriff wirkt, das Rudel nie zwei GCDs steht, nie drei Gegner im Kegel stehen oder die Werkzeuge dicht liegen, fällt die Regel aus,
  ohne zu schaden; `DefenseTrace.log` schreibt die Laufzeit jedes Kanals.

### DNC

```
Hook-Profil  CountDown · GeneralGCD · Emergency · Attack · DefenseArea · DefenseSingle
             · HealArea · HealSingle · MoveForward · DisplayRotationStatus
```

`DefenseSingleAbility` trägt Shield Samba (4b3c9412); der Heilslot `HealAreaAbility`: Konzept 02,
„Physische Fernkämpfer (BRD · MCH · DNC)“, „Wo die Gruppe auseinanderläuft“.

---

**Wann Last Dance auf den Burst wartet** (A1832). Standard Finish und Finishing Move geben Last Dance, 540 Potenz, 30 s haltbar. Ab 103 s
der Abklingzeit von Technical Step hält die Rotation es zurück, damit es unter Technical Finish und Devilment fällt. Das gilt nur, solange der
Tanz auch kommt (`LastDanceNeedNotWait`):
- Ist der Burst aus oder Technical Step abgewählt, geht Last Dance sofort. Sonst wartete es auf einen Tanz, den RSR nie drückt; es liefe aus, und
  das nächste Standard Finish gäbe ein neues, das ebenso verfiele: 540 Potenz je 30 s.
- Steht Technical Step bereit und geht nicht, etwa weil das Rudel zu bald fällt, geht Last Dance ebenfalls: Dieses Warten hätte kein bekanntes Ende.
- Fällt der letzte Boss, bevor Technical Step zurück ist, geht es sofort.
- Wartet der Tanz auf das Ende einer Pause oder auf den Buff eines anderen Tänzers, geht es (Konzept 03, *Der Tanz* und *Technical Step*).

**Tanzpartner neu wählen** (A186). Stirbt der Partner, endet die Partnerschaft; trägt er nach einer Wiederbelebung die
Schwäche, wählt der Tänzer ein anderes Mitglied; endet sie, wählt er erneut. Seine Vorgabe (27.09.2026):
„tanzpartner wärend todes aufheben und während des rezzdebuffs neu bewerten, wer am meisten schaden verurschachen würde. wenn rezzdebuff dann nach ablauf weg ist, erneut neu bewerten."
Die Idee, bei totem Partner neu zu wählen, stammt aus WrathCombo (Konzept 15, „V5: Tanzpartner neu wählen“). Gebaut als
`DancerRotation.DancePartnerNeedsChange` (Stufe „Tänzer": nur er hat einen Partner; A186), gelesen von `DNC_Reborn` vor
Closed Position: trifft sie zu, fällt Ending, und Closed Position wählt über die bestehende Partnerwahl neu.

- **Tod:** Ist der Partner tot oder trägt niemand mehr den Partnerstatus des Tänzers, endet die Partnerschaft sofort —
  außer während eines Tanzes, dann mit seinem Ende. Ob das Spiel den Partnerstatus beim Tod entfernt, sagt der Job-Guide
  nicht; die Regel greift in beiden Fällen.
- **Schwäche:** Trägt der Partner Weakness, Brink of Death oder Damage Down — dieselbe Menge, die die
  Partnerwahl ausschließt —, wird gewechselt, sobald ein anderes Gruppenmitglied ohne sie verfügbar ist. Ohne
  Alternative bleibt er Partner: geschwächt teilt er die Buffs noch.
- **Nach der Schwäche:** Steht ein Mitglied mit höherem Rang in der Partnerpriorität verfügbar, wird gewechselt.
  „Wer am meisten Schaden verursacht" ist diese Priorität, dieselbe Ordnung wie bei der ersten Wahl. Ein in den
  Einstellungen namentlich gewählter Partner wird nur für Tod oder Schwäche ersetzt.
- **Der namentlich gewählte Partner steht vor jedem Rang, auch im Kampf** (A1695): Der Text der Einstellung („Dance Partner Name“) lässt die
  Prioritätsliste nur gelten, wenn der Name leer ist oder niemand ihn trägt. Closed Position wählt ihn, wann immer er verfügbar ist, und steht er
  nach Tod und Schwäche wieder verfügbar da, wechselt der Tänzer zu ihm zurück wie zu einem höheren Rang. *Im Kampf:* Der gewählte Samurai
  stirbt, der Ninja übernimmt; 100 s nach der Wiederbelebung ist die Schwäche weg, und vor dem nächsten Standard Finish ist der Samurai
  wieder Partner. Ist er tot, geschwächt oder außer Reichweite, gilt die Liste.
- **Verfügbar** ist, wen auch die erste Wahl nähme; beide lesen denselben Filter, sonst wechselte die Partnerschaft alle 30 s hin und her (A211). *Ein zweiter Tänzer und dessen Partner
  zählen nach ihrem Rang mit:* Die Partnerschaften zweier Tänzer wirken nebeneinander (The Balance, Dancer Basic Guide, 31.12.2026: „Dance Partner does stack, so if you’re ever in
  a situation where you have two Dancers in a dungeon, you should partner each other.“). Schlösse man beide aus, blieben einer leichten Gruppe mit zwei Tänzern nur Tank und Heiler, und
  Standard Finish (+5 %) und Devilment gingen an den geringsten Schaden. Und nur, wer in Reichweite von Closed Position steht (30 y, Spieldaten;
  `TargetInfo.Range`). Dieselbe Grenze gilt für die Partnerwahl selbst (A223), weil nach ihr nichts mehr die Entfernung
  prüft: Ein unerreichbarer Partner ginge ans Spiel, würde abgelehnt und im nächsten Frame erneut gewählt, an der Spitze
  der oGCD-Reihenfolge des Tänzers (Schluss aus dem Code, nicht beobachtet). Ohne Mitglied in Reichweite bleibt der
  Tänzer ohne Partner, bis eines hineinkommt.
- **Zeitpunkt:** Für einen Wechsel erst, wenn Closed Position bereit ist (30 s Abklingzeit, Job-Guide) — sonst
  hätte der Tänzer bis dahin keinen Partner. Nie während eines Tanzes, damit das Finish den Partner noch
  erreicht. Ending hat 1 s Abklingzeit.
- **Was Ending dem alten Partner nimmt:** Ending beendet auf dem alten Partner im selben Augenblick Standard Finish
  (2105) und Devilment (1825); Technical Finish behält er. Der Tänzer selbst behält alles. Gemessen an 27 Ending in
  26 Mitschnitten (22.12.2026): Von 19 laufenden Standard Finish mit 8 bis 59 s Rest und zwei Devilment mit 11 und 19 s
  Rest endeten alle, von drei Technical Finish keines.
- **Wechsel eines lebenden Partners kurz vor dem nächsten Standard Finish (A1269):** Trägt der alte Partner Standard
  Finish oder Devilment von diesem Tänzer, wartet der Wechsel, bis Standard Step spätestens mit dem übernächsten GCD
  bereit ist (im Burst auch Technical Step, weil Devilment ihm folgt und den Partner mitnimmt), und bis Devilment
  abgelaufen ist. Trägt er beides nicht – nach einer Wiederbelebung immer –, wechselt der
  Tänzer sofort. Grund: Der neue Partner hat bis zum nächsten Standard Finish ohnehin nichts, weder den Schadensbonus
  noch Esprit für den Tänzer (beides gibt Standard Finish, Wirktext 16003, xivapi v2, 22.12.2026); ein früherer Wechsel nimmt dem alten also nur seinen Rest weg, ohne dass jemand etwas
  bekommt. Finishing Move teilt die Abklingzeit mit Standard Step und zählt deshalb mit. Preis: Curing Waltz heilt bis
  dahin um den alten Partner; sonst keiner, der
  Wechsel kommt höchstens 30 s später, aber der neue Partner bekommt sein erstes Standard Finish zum selben Zeitpunkt.
  Zwei Einschiebefenster statt einem, damit Ending und Closed Position beide vor dem Tanz fallen; ein Tanz ohne Partner
  gäbe Standard Finish niemandem.
- *Optionen:* (0) Nullvariante: kein Neuwählen – ein toter oder geschwächter Partner bleibt Partner, und Standard Finish
  und Devilment gehen an ihn. (A) Gebaut: seine Vorgabe, mit Wechsel bei Tod, Schwäche und nach der Schwäche. (B) Nur
  beim Tod: widerspricht seiner Vorgabe, während der Schwäche neu zu bewerten. (C) Ein Wechsel ohne Tod erst kurz vor
  dem nächsten Standard Finish: gebaut, als Zeitpunkt von (A). *Abwägung im Kampf:* (A) stärkt: Die Buffs
  liegen auf dem stärksten verfügbaren Mitglied. Schwäche, dass Ending dem alten Partner Standard Finish und Devilment
  nimmt: durch (C) beseitigt. Chance: Die Grenze von 30 y verhindert Wahlen, die das Spiel ablehnt. Bedrohung: ein zweiter
  Tänzer, dessen Partner nach jedem Wechsel wieder als besser gälte; beseitigt, weil beide Wahlen denselben Filter und dieselbe Rangliste lesen. (0) gibt die Buffs einem Toten oder Geschwächten, (B) dem Geschwächten. Es
  überwiegt (A) mit (C). *Falsifikation:* (1) *Kein Defekt:* widerlegt durch seine Vorgabe. (2)
  *Option falsch:* Der Wechsel wartete, obwohl der neue Partner früher Nutzen hätte; widerlegt, weil Closed Position ohne
  Standard Finish keinen Schadensbonus und keinen Esprit gibt. (3) *Ausgeliefert, und nichts ändert sich?* Solange der Partner lebt und keine
  Schwäche trägt, mit einem namentlich gewählten Partner außer bei Tod oder Schwäche und ohne Mitglied in 30 y.

**Folge im Kampf:** Nach der Wiederbelebung des Partners gehen Standard Finish und Devilment an ein anderes
Gruppenmitglied, bis die Schwäche endet; danach zurück an den ersten. Ein neuer Partner erhält Standard Finish
erst mit dem nächsten Standard Finish.

**Improvisation schließt sofort ab** (`DNC_Reborn`). RSR beginnt Improvisation für die Heilung nach einem Treffer und
schließt den Tanz sofort mit Improvised Finish ab: 5 % Barriere für 30 s für die Gruppe in 8 y (0 Stapel, Job-Guide).
Verloren geht nichts: Das Regen läuft nach dem Abschluss 15 s weiter (26 von 27 früh beendeten Tänzen in 27 Mitschnitten).
RSR beginnt sie nur, wo der Abschluss vor dem nächsten GCD noch passt und die Figur steht, außer ein Mitglied steht in
der kritischen Klasse (Konzept 03, „Bewegungssperre beim Wirken und die KI von BossMod“). Improvised Finish ruft
`DNC_Reborn` eigens, weil `ImprovisationPvE` den gewechselten Knopf sperrt (Konzept 14, „Antwort“).
- *Ausgeschlossen: Stapel vor einem angekündigten Treffer aufbauen (A320).* Die Barriere wächst je Stapel um einen
  Prozentpunkt der maximalen LP, der vierte um zwei (6, 7, 8, 10 %); ein Stapel kostet drei Sekunden ohne jede Aktion
  und ohne Schritt oder Drehung („Effect ends upon using another action or moving (including facing a different direction)", `ActionId.resx`). Ob der Zuwachs einen Tod
  verhindert, ist nur rechenbar, wo die Größe des Treffers bekannt ist – beim laufenden, gemessenen Wirken
  (`AnnouncedAreaShare`). Dort bleiben bis zum Snapshot drei bis fünf Sekunden, also höchstens ein Stapel: ein
  Prozentpunkt mehr, gegen drei Sekunden ohne Aktion, und nur, wenn Improvisation gerade läuft – RSR beginnt sie für die
  Heilung nach einem Treffer, nicht vor ihm. Eine Ansage von BossModReborn nennt keine Größe, dort wäre jeder Stapel
  eine Wette. Die Wahrscheinlichkeit, dass die Regel einen Tod verhindert, ist nicht messbar und nach der Rechnung
  klein; die Kosten fallen sicher an.

## Magische Fernkämpfer

### SMN

Die Zündregel von Searing Light samt ihrer Abhängigkeit von der Gruppenzusammensetzung steht in
`12-searing-light-stacking.md`.

```
├ 1  Setup      Summon Carbuncle
├ 2  Burst      Bahamut / Solar Bahamut / Dreadwyrm (je nach Stufe, auch ohne Burst)
├ 3  Primal     Slipstream / Crimson Cyclone / Crimson Strike
├ 4  Ressource  Gemshine / Precious Brilliance
├ 5  Phase      Bahamut/Phoenix/Solar-Zustand
├ 6  Burst      Brand of Purgatory / Umbral / Astral Flare
├ 7  AoE        Outburst
└ 8  Filler     Ruin III → Ruin II → Ruin  (Level-Kette)
```

**Wann die Phönix-Phase für Rekindle endet** (A137). Rekindle fällt kurz vor Phasenende auf den Wirkenden zurück, wenn
kein Ziel gefunden ist (Zielwahl: Konzept 07, „Welche Sortierung richtig ist“); das Phasenende misst die Jobleiste. Die
Phase liest `SMN_Reborn` aus `InPhoenix` und der Beschwörungszeit (`SummonTimeEndAfterGCD`), nicht aus dem Status
Firebird Trance (3229). Dieser Status macht nach seinem Wirktext Fountain of Fire und Brand of Purgatory wirkbar und
wird in den Basisrotationen sonst nur von `ModifyBrandOfPurgatoryPvP` gelesen. Dass das Spiel ihn im PvE setzt, belegt
Rekindles PvE-Wirktext: „Can only be executed while in Firebird Trance.“ Die Status-Tabelle des Spiels (xivapi,
02.10.2026) kennt genau einen Status dieses Namens, 3229, Job SMN, mit dem Wirktext
„Able to execute Fountain of Fire and Brand of Purgatory"; beide Aktionen gibt es in PvE und PvP (PvP: 29666, 41485,
xivapi, 17.12.2026). Die Jobleiste bleibt die Quelle der Phase, weil sie auch die Restzeit liefert; der Status wäre ein
gleichwertiger Zeuge. Der Vorlauf von drei GCDs ist Upstreams Zahl; das Register führt ihn als Ausnahme
(`fixed_values.json`, A340: Upstreams Zahlen auf Zeilen, die der Fork aus anderem Grund berührt). Abgeleitet aus dem
Spiel ist er nicht; fasst eine Änderung die Zeile an, braucht er seinen Loop (`code.md`, „Keine festen Werte“).

#### Wann Lux Solaris zündet

**Die Regel folgt seinen Vorgaben vom 26.09.2026** – Verbote, Umkreis, Living Dead, Überheilung, Verfall (A151) – und
steht in `SMN_Reborn.LuxSolarisDecision`, gefragt von allen drei Wegen.

**Was Lux Solaris ist.** Eine reaktive Flächenheilung um den Beschwörer (Wirktext 36997: „Restores own HP and the HP of
all nearby party members", Heilpotenz 500), wirkbar nur unter Refulgent Lux, das Summon Solar Bahamut für 30 s gewährt
(36992). **Hinweis des Auftraggebers:** Sie ist eine Point-Blank-Fläche vom Wirkenden aus, wie Holy beim Weißmagier
(Holy trifft „all nearby enemies"). Ihr Ziel ist der Wirkende; wen sie erreicht, zählt die Regel selbst
(`LuxSolarisDecision`, Punkt 2): jedes lebende Mitglied, auf das Heilung wirkt, mit einem Abstand von Trefferfläche zu
Trefferfläche bis zum Wirkradius des Blatts (`DistanceToPlayer`, `EffectRange`). Gedrückt wird sie auf den Wirkenden
(`TargetType.Self`); dieser Weg fragt die Zielwahl der Flächenheilungen um den Wirkenden (`GetCanAffects`) nicht, weil
sie ihre eigene Heilschwelle erneut anlegen und die kleine Heilung vor dem Ablauf verweigern würde. Ausgelöst wird sie
nicht über die Einstellung „Area heal around you", sondern über diese Regel; den Zweig für freundliche Flächen mit
Reichweite 0 durchläuft sie nicht (Konzept 07, „Flächenheilungen um den Wirkenden messen den Bedarf an den
Getroffenen“). Kein Schild, keine Minderung: Was sie vor einem Treffer tut, zählt nach dem Treffer nicht mehr. Sie
kostet kein MP und keinen GCD, nur einen Einschiebeplatz, und sie ist eine Beigabe — ungenutzt verfällt sie mit
Refulgent Lux.

**Die Regel, in der Reihenfolge der Prüfung:**

1. **Verbote zuerst** (Vorgabe Verbote:
   „negativvorgaben wie nicht casten, weil sonst schaden eingeht, muessen beachtet werden"). Lux Solaris fällt auf
   keinem Weg:
   - unter **Shackled Healing** (Status 4564:
     „Use of HP-restoring actions will inflict Shackles of Penitence on those nearby"), solange ein anderes
     Gruppenmitglied in der Nähe steht — die Strafe träfe die Umstehenden;
   - unter **Scalebound** (1495: „unable to heal wounds via any method save mega potions") — die Heilung wirkt nicht;
   - solange ein Dunkelritter im **Living-Dead-Fenster** gehalten wird und im Radius steht (Vorgabe Living Dead:
     „bei living death ist es aber im wahrsten sinne toedlich") — die Heilung nähme ihm den Auslöser. **Auch dann, wenn
     ein anderes Mitglied in Gefährdungsklasse 1 steht, und auch vor dem Verfall** (seine Entscheidung vom 26.09.2026):
     In Savage und Extreme ist Living Dead die Antwort auf einen Tankbuster, ein toter Tank ist meist der Wipe, und die
     Mechanik hat Vorrang vor der Heilung eines anderen Mitglieds — zumal ein Tankbuster selten mit einem Flächenangriff
     zusammenfällt und die Aggro beim Tank liegt. Lux Solaris wird aufgehoben, bis Walking Dead eintritt, und heilt dann
     mehrere einschließlich des Tanks (Punkt 2). Verfällt Refulgent Lux während der Sperre, ist das der hingenommene
     Preis. Für die Heilaktionen der Heiler bleibt Konzept 09, „Die Living-Dead-Rückhaltung“: Dort trifft eine
     Flächenheilung den Träger als Nebenwirkung, weil die Gruppe vorgeht; Lux ist eine Beigabe. **Beide Stellungen des
     Schalters:** Die Sperre folgt `IsHeldForDeathTrigger`, also `WithholdHealingForLivingDead`. Ist der Schalter aus,
     will der Spieler den Tod als Auslöser nicht — RSR zündet Living Dead dann auch als letzte Rettung (Konzept 09,
     „Lagen und richtige Handlung“) —, und Lux sperrt nicht.
2. **Nur im Radius** (Vorgabe Umkreis: „eine umkreispruefung ist immer sinnvoll"). Jeder Bedarf wird an den lebenden,
   heilbaren Mitgliedern **im Wirkradius um den Beschwörer** gemessen, nie an der ganzen Gruppe. Den Radius liefert das
   Spiel (`EffectRange`). Ist im Radius niemand verletzt, fällt nichts. **Die eigene AoE-Anzahl der Aktion gilt für
   jeden Wurf**, den Heilbefehl eingeschlossen: Ihr Einstellungstext „Targets needed to use this action" bindet, und ein
   Ziel einer Heilung ist ein Verletzter — so zählt der allgemeine Flächenheil-Zweig (`GetCanAffects` lässt bei einer
   Heilung die Vollen weg) und wendet die Zahl auf jede Verwendung an. Ab Werk 1: „jemand im Radius ist verletzt". Ein
   Dunkelritter unter **Walking Dead** zählt dabei als Verletzter (Vorgabe Living Dead:
   „lieber casten, bevor lux solaris ungenutzt verfaellt, vor allem, wenn auch noch andere gruppenmitglieder davon
   geheilt werden") — anders als bei den Heilaktionen der Heiler (Konzept 09, „Phase 2: Walking Dead“), weil Lux sonst
   verfällt.
3. **Normalfall: ohne Überheilung** (Vorgabe Überheilung). Lux Solaris fällt,
   - wenn **dem Beschwörer selbst** mindestens eine volle Heilung fehlt
     („wenn ich schaden erleide und lux solaris mich damit nicht ueberheilt, ist lux solaris korrekt angewendet"), oder
   - wenn **jedem anderen** Mitglied im Radius mindestens eine volle Heilung fehlt
     („erst lux solaris anwenden, wenn es auch bei allen anderen gruppenmitgliedern im radius nicht ueberheilt"); steht
     niemand anderes im Radius, gilt dieser Fall nicht. Die Heilmenge ist die gemessene, nicht die Potenz (Konzept 08,
     „Die Heilmenge ist gemessen, nicht aus der Potenz gerechnet“).
4. **Ausnahme: bedrohlich geringe Gesundheit** (Vorgabe Überheilung). Steht ein Mitglied im Radius in Gefährdungsklasse
   1 (Konzept 07, „Gefährdungsklassen statt einer Kette von Kurzschlüssen“: effektive Gesundheit auf oder unter
   `HealthForDyingTanks`), fällt Lux sofort, ohne Rücksicht auf Überheilung. Das Maß ist das vorhandene der Heilkette,
   keine neue Zahl.
5. **Ausnahme: kurz vor dem Verfall** (Vorgaben Verfall und Überheilung). Vor Ablauf von Refulgent Lux zählt nur, ob die
   Heilung überhaupt etwas bewirkt: Ist im Radius irgendjemand verletzt, **auch wenig**, fällt sie. Dabei wird gewichtet
   (Vorgabe Verfall: „minor heilung oder andere aktion"): Eine solche Kleinheilung nimmt keinen Platz, den eine Aktion
   braucht, die durch Aufschub an Wert verliert. Fällt Lux dadurch ungenutzt weg, ist das der geringere Verlust.
   **Erhoben (A152):** Das Verfallsfenster liegt am Ende der 30 s von Refulgent Lux, also hinter der Demi-Phase (15 s); die
   Zweige der Demi (Energy Siphon, Enkindle, Sunflare, Deathflare) greifen dort nicht. Schutzaktionen, Heiltrank und
   Heilflaggen stehen im Dispatch vor `AttackAbility`, sie verdrängt Lux nie. Es konkurrieren die Schadens-Fähigkeiten
   der Primalphase:
   - **Fester / Necrotize** (Aetherflow): verlieren durch einen Platz Aufschub nichts; ein Überlauf droht erst, wenn
     Energy Drain wieder bereitsteht, und dessen Abklingzeit läuft seit der Solar-Phase.
   - **Mountain Buster** (nur unter Titan's Favor): hängt an einem Status. Der nächste Topaz Rite überschreibt eine
     unverbrauchte Gunst: The Balance, Summoner Basic Guide (02.10.2026):
     „weave each proc immediately when you gain one, otherwise you will lose a use/'overwrite' it on the next cast of
     Topaz Rite"; der Job-Guide: „Effect of Titan's Favor ends upon execution of certain summoner actions". Zur Laufzeit
     ist es lesbar: Endet der Status vor dem nächsten Einschiebefenster, ist ein Gegner in Reichweite und ist Mountain
     Buster eingeschaltet und erlernt, verliert die Aktion durch Aufschub ihren Wert und geht vor. Ohne die letzte
     Bedingung nahme niemand den Platz, und Lux verfiele.
   - **Searing Flash** (unter Ruby's Glimmer) konkurriert kaum: Außerhalb einer Demi wirkt die Rotation es auf einen
     sterbenden Boss, unter liegendem Searing Light ohne kommende Demi und im letzten Einschiebefenster vor dem Ende von Ruby's Glimmer
     („Searing Flash vor dem Ende von Ruby's Glimmer“); ihm sonst vorzugehen
     hielte Lux für eine Aktion, die nicht kommt (A155). Die Gewichtung lautet damit, ohne neue Zahl: Die Kleinheilung
     am Verfall geht vor jede Schadens-Fähigkeit, deren Wert durch einen Platz Aufschub nicht verfällt, und hinter jede,
     deren ermöglichender Status bis zum nächsten Fenster endet. Nach dem Fenster, in dem Lux weicht, bleibt
     eines in Reserve (*Verfallsfenster*).

**Eine Entscheidung für alle Wege.** Heilflagge (`HealAreaAbility`), `AttackAbility` und `GeneralAbility` fragen
dieselbe Entscheidung (`LuxSolarisDecision`); folgte jeder Weg einer eigenen Bedingung, entschieden sie gegeneinander
(A150). Ausgenommen ist nur der **manuelle Heilbefehl**: Er ist sein ausdrücklicher Wunsch und prüft allein die Verbote
aus Punkt 1 und die AoE-Anzahl aus Punkt 2.

**Folgen der Regel, bewusst hingenommen:**
- Vor der ersten bestätigten Landung seit dem Gebietswechsel ist die Heilmenge unbekannt; dann greifen nur die Punkte 4
  und 5.
- Die Vorausheilung vor einem angekündigten Treffer („Heal ahead of an announced area cast") bedient Lux nicht, außer
  über Punkt 4 oder wenn dem Beschwörer oder jedem anderen im Radius eine volle Heilung fehlt — Lux ist reaktiv, die
  Vorausheilung bleibt Sache der Heiler.
- Ein Dunkelritter unter Walking Dead steht bei 1 HP in Gefährdungsklasse 1, solange `WithholdHealingForLivingDead` aus
  ist (ab Werk): Er gilt dann als ungeschützt (Konzept 07, „Gefährdungsklassen statt einer Kette von Kurzschlüssen“),
  und Lux fällt sofort. Ist der Schalter an, gilt er als geschützt und steht nicht in Klasse 1; Lux fällt dann über
  Punkt 3 oder 5, und er zählt dabei als Verletzter (Punkt 2). In beiden Stellungen ist das gewollt (Punkt 1, seine
  Entscheidung): die aufgehobene Heilung für mehrere, einschließlich des Tanks.
- **Der Rand des Radius bleibt großzügig gezählt** (A340). Die Zielwahl rechnet Trefferfläche zu Trefferfläche
  (`GetCanAffects` über `TargetHelper.GetTargetsByRange`, Leser: die Flächenheilungen um den Wirkenden und die Zielwahl
  daraus; Lux Solaris misst in ihrer eigenen Schleife ebenso von Trefferfläche zu Trefferfläche, `DistanceToPlayer`) und
  zählt ein Mitglied bis etwa einen Yalm jenseits des Radius mit. Für gegnerische Flächen
  auf Spielern entscheidet der Mittelpunkt des Modells (Akhmorning, „Raiding fundamentals"); ob dasselbe für eine eigene
  Heilung auf Mitglieder gilt oder ob deren Trefferfläche zählt, belegt keine Quelle (gesucht 24.10.2026). Ohne Beleg
  ändert RSR die Zählung nicht – sie könnte sonst einen Erreichten auslassen. Selbst nachmessen lässt es sich nicht
  verlässlich: Zwischen dem Moment, in dem der Server den Wirkbereich festlegt, und dem Effekt beim Client bewegen sich
  Mitglieder um mehr als dieses eine Yalm (Laufgeschwindigkeit rund 6 y/s, unbelegt). Im Kampf: Ein Mitglied am
  äußersten Rand kann mitgezählt werden, ohne geheilt zu werden.

**Verworfen, mit Grund:** der größte Einzelfehlbetrag der ganzen Gruppe als Auslöser (A150: misst außerhalb des Radius,
zündet bei einem Mitglied, übergeht den Living-Dead-Träger); die Vorhersage des Treffers (A149: für eine reaktive
Heilung unnötig); der geglättete Mittelwert der Heilmenge (ein kritischer Treffer verschob ihn).

**Verfallsfenster:** die letzten beiden freien Einschiebefenster vor dem Ende von Refulgent Lux – eines, in dem Lux geht, und eines in Reserve, falls der Platz schon vergeben ist. Wie viele
Plätze ein GCD lässt, folgt aus seiner Wirk- und Wiederholzeit (Spielblätter über xivapi, 01.01.2027): keiner hinter Ruby Rite (2,8 von 3 s) und hinter Slipstream (3 von 3,5 s), einer hinter
Emerald Rite (sofort, 1,5 s), zwei hinter Topaz Rite, Crimson Cyclone und Crimson Strike. Mountain Buster nimmt hinter jedem Topaz Rite einen davon, Searing Flash einmal einen.
*Rechnung:* Die Regel zählt vom nächsten GCD an die Zeit der kommenden Zauber ohne freien Platz (die Ruby Rites der laufenden Gunst, ein ausstehendes Slipstream) und dazu einen GCD samt
Einschub; endet Refulgent Lux davor, folgt höchstens noch ein freies Fenster (`SMN_Reborn.LuxRunsOut`). *Im Kampf:* Mit Ifrit zuerst endet die Demi nach 17,5 s, Crimson Cyclone und
Crimson Strike fallen bei 20 und 22,5 s, die Ruby Rites bei 25 und 28 s. Lux geht hinter Crimson Cyclone, in Reserve bleibt Crimson Strike. Mit Titan oder Garuda zuerst öffnet das Fenster
erst bei 25 bis 27 s. *Verworfen:* eine feste Zahl von drei GCDs (Upstreams Vorlauf, A340): Sie heilt in der Titan- und Garuda-Phase bis zu 2,5 s früher als nötig, also eher eine
Kleinigkeit, und lässt mit Ifrit zuerst nur das Fenster hinter Crimson Strike; wer es verpasst, verliert Lux oder verschiebt einen Ritus. Nur das allerletzte Fenster: ohne Reserve kostet
ein Schutz, der dort fällt, die ganze Heilung, und der Gewinn wäre ein GCD mehr Zeit, in dem jemand verletzt werden kann.

#### Searing Flash vor dem Ende von Ruby's Glimmer

**Searing Flash fällt außerhalb einer Demi, solange Searing Light noch liegt und keine Demi mehr vor dessen Ende kommt,
sonst spätestens im letzten Einschiebefenster vor dem Ende von Ruby's Glimmer** (`SearingFlashBelongsToThisBuff`, A1437;
`IsLastChanceBeforeStatusEnds(SearingFlashPvE, StatusID.RubysGlimmer)`, A234; Baustein: Konzept 03, „Rückfälle vor
Ablauf“). Kommt noch eine Demi unter dem Buff, wartet es auf sie, weil dort die Buffs der Gruppe liegen; bleibt sie aus,
geht es im letzten Fenster vor dem Ende des Buffs. Es zählt auch ein fremder Searing Light, weil er denselben Zuschlag
gibt. In der Demi und auf einen sterbenden Boss wirkt die Rotation es ohnehin (Code von Upstream, d566eda86).
- *Lage:* Searing Light gewährt Ruby's Glimmer für 30 s, Searing Light selbst wirkt 20 s; Searing Flash geht nur unter
  Ruby's Glimmer, kostet keinen GCD und trifft mit Potenz 700 das Ziel und Gegner um es (Wirktexte, xivapi v2
  ActionTransient 25801 und 36991, 18.12.2026). Als einziger Beschwörer liegt Searing Light vor Solar Bahamut, Searing
  Flash fällt in der Demi, und die Regel greift nicht. Mit weiteren Beschwörern fällt Searing Light auch in einen
  Titan- oder Ifrit-Block (Konzept 12, „Mehrere Beschwörer: das Zündfenster“); die nächste Demi liegt dann weiter weg,
  als Ruby's Glimmer hält – außer mit Ifrit als letztem Block, dem sie nach rund 18 s folgt –, und ohne die
  Regel verfiele die Aktion. Dasselbe gilt für den einzelnen Beschwörer, dessen Ladung außerhalb einer Demi fällt.
- *Im Kampf:* Außerhalb der Demi landet Searing Flash unter Searing Light statt rund 10 s nach dessen Ende: 5 % von 700,
  35 Potenz je Auftreten, dazu der Anteil fremder Buffs, die noch liegen. Es steht in der Rangfolge der Fähigkeiten hinter
  Lux Solaris, Mountain Buster und Necrotize und nimmt keiner davon den Platz. Im letzten Fenster vor Ablauf verdrängt Searing Flash nichts, was später noch ginge. Trifft es mit dem
  Verfallsfenster von Lux Solaris zusammen, geht es vor, weil sein Status bis zum nächsten Fenster endet und Lux noch
  Plätze hat (Punkt „Searing Flash“ der Lux-Regel, „Die Regel, in der Reihenfolge der Prüfung:“).
- *Optionen:* (0) Nullvariante: Upstreams Regel allein, in der Demi und auf einen sterbenden Boss – fällt Searing Light
  außerhalb einer Demi, verfällt Searing Flash, 700 Potenz je Auftreten. (A) Dazu nur das letzte Fenster vor dem Ende von
  Ruby's Glimmer: Es verfällt nicht, trifft aber ohne die eigenen 5 %. (B) Gebaut: dazu sofort unter liegendem Searing
  Light, wenn keine Demi mehr vor dessen Ende kommt. (C) Immer sofort nach Searing Light, auch kurz vor einer Demi: ein
  Einschiebeplatz vor der Beschwörung statt in ihr; das nähme den Treffer aus dem Fenster der Gruppe und gewönne nichts.
  *Abwägung im Kampf:* (B) stärkt: jeder Searing Flash unter dem Buff, und ein früher Treffer kommt auch dann an, wenn der
  Gegner in den nächsten 20 s unangreifbar wird oder fällt. Schwäche: keine gefunden. Bedrohung: Nimmt ein höherer Zweig
  jedes Fenster, greift wieder (A) (*Grenze*).
  *Falsifikation:* (1) *Kein Defekt:* widerlegt – im Titan- oder Ifrit-Block liegt die nächste Demi weiter weg, als der
  Buff hält. (2) *Option falsch,* weil eine beschworene Demi sich verspätet: Dann steht die Wiederholzeit auf bereit, und
  das letzte Fenster vor dem Ende des Buffs fängt es. (3) *Ausgeliefert, und nichts ändert sich?* Fällt Searing Light vor
  Solar Bahamut, gewollt: Searing Flash geht dann in der Demi.
- *Grenze:* Ein Fenster, das an anderer Stelle verfällt, etwa weil ein höherer Zweig den Platz nimmt, findet die
  Aktionsmatrix nicht; das zeigt erst ein Report.

#### Die Necrotize der ungeraden Minute warten auf das Zwei-Minuten-Fenster

Die Necrotize der ungeraden Minute warten auf das Zwei-Minuten-Fenster (`SMN_Reborn.AttackAbility`, A375). The Balance:
„Necrotize from your odd minute Energy Drain … should be saved for 2-minute buff windows as long as they are used before the next Energy Drain."
Energy Drain kehrt zur selben Zeit zurück wie Solar Bahamut: in der ungeraden Minute gewirkt, nach 60 s wieder bereit,
während der Demi-Takt 60 s beträgt (bei 2,50 s GCD). Gäbe RSR den Aetherflow allein nach dem Schutz gegen das Überlaufen
aus (Konzept 16, „Beschwörer, Weißmagier, Krieger, Maschinist: Regel für Regel“), fielen die beiden Necrotize jedes Mal
wenige Sekunden vor Searing Light und dem Fenster der Gruppe.
- *Die Regel:* Sind die Burst-Beschwörung (Solar Bahamut, darunter Bahamut) und Searing Light spätestens mit Energy
  Drain wieder bereit und ist die nächste große Beschwörung die des Bursts, wartet der Aetherflow; im Fenster gibt ihn
  der bestehende Zweig aus, und Energy Drain, das einen leeren Aetherflow verlangt (`ActionCheck`), folgt nach den
  beiden Necrotize, zwei Einwebungen später (rund ein GCD). Der Takt verschiebt sich dadurch einmal um diese zwei
  Einwebungen. Bei 2,50 s GCD bleibt er dann, weil Energy Drain und die Demis dieselben 60 s haben. Mit Zaubertempo werden die Demis kürzer (57 s bei 2,35 s), Energy Drain nicht: Er rückt
  je Demi um rund 3 s nach hinten und fällt nach wenigen Takten aus ihr heraus; dann geht er zwischen zwei Demis (*Energy Drain auch zwischen zwei Demis*).
- *Auch gegen einen fremden Buff in Bahamut oder Phoenix:* Läuft dort der Searing Light eines anderen, während Solar und der
  eigene Buff vor dem nächsten Energy Drain zurückkommen, bleibt der Vorrat für Solar: Beide Buffs heben um dieselben 5 %, bei Solar
  kommen die Raidbuffs der übrigen dazu. Sonst fallen die Stapel unter jedem laufenden Searing Light (Konzept 12,
  „Aetherflow, Abschlüsse und Tinktur unter dem Buff“).
- *Der Überlaufschutz* rechnet eine Einwebung je Ladung (`WillHaveOneChargeGCD(AetherflowStacks)`): Jede Ladung braucht
  einen Platz.
- *Im Kampf:* je zwei Minuten zwei Necrotize unter Searing Light (5 %) und den übrigen Buffs der Gruppe statt davor. Der
  eigene Teil: 2 × 500 Potenz × 5 % = 50 Potenz alle zwei Minuten – Promillebereich; der Teil aus den Buffs der anderen
  ist eine Annahme über sie, kein tragender Grund. Gebaut, weil es aus Spieldaten folgt. Preis: die einmalige
  Verschiebung von Energy Drain und höchstens ein GCD Warten, wo das Fenster ausbleibt (*Das Warten endet*).
- *Nicht gewartet* wird, wenn der Burst automatisch aus ist, die nächste große Beschwörung nicht die des Bursts ist (ein
  anderer Beschwörer hält sie, Konzept 12, „Mehrere Beschwörer: das Zündfenster“) oder eine der beiden später zurückkommt als Energy Drain. Stirbt ein Boss als Ziel,
  gehen die Ladungen ohne Warten; ein sterbender anderer Gegner löst nichts aus, die Ladungen bleiben für den nächsten.
- *Optionen* (A375): die Nullvariante – der Überlaufschutz allein, die Necrotize fallen vor dem Fenster; immer auf das
  Fenster warten – verschiebt Energy Drain unbegrenzt, etwa über eine Pause; das bedingte Warten, gewählt. Der
  Überlaufschutz rechnet dabei eine Einwebung je Ladung statt einer festen Zwei.
- *Gegenthesen:* *Kein Defekt* – der Gewinn ist klein, aber der Text von The Balance eindeutig, und das Warten kostet
  nichts: Der Einsatz rückt einmal um rund einen GCD. *Option falsch* – die Bedingung liest die Abklingzeit der
  Beschwörung, nicht ihr Kommen; kommt sie verspätet, wartete Energy Drain bis in die Demi. Das begrenzt *Das Warten
  endet* auf einen GCD. *Ausgeliefert, und nichts ändert sich* – mit dem Burst automatisch aus, wenn ein anderer
  Beschwörer das Fenster hält, und unter der Stufe von Searing Light.
- *Das Warten endet* (seine Meldung 20.11.2026: „beschwörer nutzt miasma-nova bzw. schmerzensflare nicht“, A952): Ist
  die Burst-Beschwörung seit einem GCD bereit und das Fenster trotzdem nicht offen, hält sie etwas anderes zurück
  (Bewegung, ein Gegner außer Reichweite, eine andere Regel), und die Ladungen gehen. Ohne dieses Ende wartete die
  Leiste unbegrenzt: Energy Drain verlangt sie leer, also stünden Miasma-Nova (Necrotize), Schwäre (Fester) und Energy
  Drain zugleich still. *Im Kampf:* höchstens ein GCD Warten über die Bereitschaft der Beschwörung hinaus, danach zwei
  Miasma-Nova und Energy Drain wie ohne Rücklage. Gezählt wird ab Kampfbeginn (A1672): Eine Beschwörung, die durch die Pause bereitstand,
  gälte sonst schon beim Pull als zurückgehalten, und Searing Light ginge ihr dort voraus.
  *Optionen:* (0) Nullvariante: kein Ende – die Leiste wartet, bis das Fenster kommt, und Miasma-Nova, Schwäre und
  Energy Drain stehen still. (A) Gebaut: ein GCD nach der Bereitschaft der Burst-Beschwörung. (B) Ein Ende erst mit der
  Bereitschaft von Energy Drain: Bis dahin stünden dieselben drei Aktionen still, und Energy Drain fiele um so viel
  später. *Abwägung im Kampf:* (A) stärkt: höchstens ein GCD Warten über die Bereitschaft hinaus. Schwäche: Kommt die
  Beschwörung nach zwei GCDs doch, fallen die Necrotize knapp vor dem Fenster, 50 Potenz je zwei Minuten (*Im Kampf* der
  Regel). Chance: Das Ende liest nur die Bereitschaft, gleich was die Beschwörung zurückhält. Bedrohung: Ob die Klemme
  seine Meldung erklärt, ist unbelegt. (0) legt drei Aktionen still, (B) verschiebt Energy Drain. Es überwiegt (A).
  *Falsifikation:* (1) *Kein Defekt:* widerlegt – ohne Ende wartet die Leiste unbegrenzt, weil Energy Drain sie leer
  verlangt. (2) *Option falsch:* die Schwäche, 50 Potenz. (3) *Ausgeliefert, und nichts ändert sich?* Wenn das Fenster
  rechtzeitig kommt oder seine Beobachtung eine andere Ursache hat.
- *Gemessen* (seine Beschwörer-Kämpfe in den Mitschnitten vom 02. bis 24.12.2026, A1576): Zwischen zwei Energieentzug
  (Energy Drain) oder Energiesiphon (Energy Siphon) ohne Tod und Kampfende dazwischen lagen in 49 von 51 Fällen höchstens
  66 s. Miasma-Nova und Schmerzensflare fallen also in jeder Minute. In den beiden übrigen lagen 103 und 104 s bei leerer Leiste
  dazwischen; das behebt der nächste Punkt.
- *Energy Drain auch zwischen zwei Demis* (A1576): Kommt Energy Drain zurück, während keine Demi steht, und ist die nächste
  weiter als einen GCD entfernt, geht es sofort (`SMN_Reborn.EnergyDrainBetweenDemis`), Energy Siphon vor einer Gruppe
  ebenso. Upstream lässt beide nur in einer Demi zu.
  *Warum:* Die Demis folgen bei 2,35 s GCD alle 57 s, Energy Drain alle 60 s. Fiel er 10 s nach dem Beginn einer Demi, ist er erst 2 s vor dem Ende der folgenden wieder bereit; nimmt dort eine
  andere Fähigkeit den Platz, wartet er auf die übernächste, 104 s nach dem letzten Einsatz. Das ist der gemessene Abstand der beiden Fälle gegen Necron: 43 s mit leerer
  Leiste, rund 860 Potenz (0,72 Einsätze zu 200 und zwei Miasma-Nova zu 500).
  *Bilanz:* Stärke: Der Takt von 60 s bleibt, gleich wann der erste Einsatz fiel. Schwäche: Der Einsatz der geraden Minute kann
  nach dem Fenster liegen; dorthin gehen dann die beiden Ladungen der ungeraden Minute, die der Aetherflow dafür aufhebt,
  also gleich viele wie zuvor. Chance: Auch vor einem Rudel ohne Demi kommt Energy Siphon auf seiner Abklingzeit. Bedrohung: Stirbt das
  letzte Ziel mit voller Leiste, verfallen zwei Miasma-Nova; das fängt der Zweig für sterbende Bosse ab.
  *Geltung:* Beschwörer ab der Stufe von Bahamut; darunter gilt die Bindung an eine Demi ohnehin nicht. Steht die nächste Demi
  innerhalb eines GCDs an, wartet Energy Drain auf sie wie zuvor, damit der Beginn des Kampfes und das Fenster unverändert
  bleiben. Wird sie länger als einen GCD zurückgehalten, wartet es nicht mehr (*Das Warten endet*).
  *Verworfen:* Energy Drain in der Demi früher zu erzwingen: Der erste Einsatz liegt spät, weil andere Fähigkeiten die
  Plätze nehmen oder die Leiste noch voll ist, und eine Pause des Bosses verschiebt ihn ebenso. Den Einsatz bis zur nächsten Demi zu
  halten (Nullvariante): kostet die 43 s.
  *Falsifikation:* (1) *Kein Defekt:* widerlegt, die Leiste war leer und die Abklingzeit seit 43 s um. (2) *Option falsch:*
  Ginge der Schaden ins Fenster verloren, wäre es so; die Ladungen dort bleiben gleich viele. (3) *Ausgeliefert, und nichts
  ändert sich?* Wo Energy Drain früh in der Demi fällt, trifft das zu; das waren 49 von 51 Fällen.
  Eine Sperre könnte sie aufheben: Upstream lässt Energy Drain ruhen, solange der Status `FurtherRuin` steht. Das Spiel vergibt aber
  immer die Zeile 2701 (`FurtherRuin_2701`, 1.129 von 1.129 Vergaben in 29 Mitschnitten), die Sperre greift also nie. *Vorhersage:* Kein Abstand über
  66 s ohne Tod, Kampfende oder ein Ziel außer Reichweite in den nächsten Beschwörer-Mitschnitten.
- *Schmerzensflare (Painflare)*, die Flächenausgabe derselben Leiste, geht auf denselben drei Wegen wie Miasma-Nova:
  Fenster, sterbendes Ziel, vor der Rückkehr von Energy Drain/Energy Siphon (gemeinsame Abklingzeit), ohne Rücklage für
  das Fenster. Mit Fenster und sterbendem Boss allein bliebe die Leiste vor einem Rudel ohne Fenster voll, Energy Siphon
  und Energy Drain aus. Ob eine dieser Klemmen seine Beobachtung erklärt, ist unbelegt (A952); in den
  Mitschnitten vom Dezember 2026 trat keine auf (*Gemessen*).

#### Eine offene Gunst verfällt mit der nächsten Beschwörung

Eine offene Gunst verfällt mit der nächsten Beschwörung; RSR hält dafür keine Beschwörung zurück (A462). Der Wirktext
sagt nur „Effect of Garuda's Favor ends upon execution of certain summoner actions" (Job-Guide, abgerufen am
30.10.2026). Welche, zeigen seine ACT-Mitschnitte vom 26. und 28.10.2026 an allen Beschwörern der Gruppen: Endet Garudas
Gunst ohne Wirbelströmung (Slipstream) oder Ifrits Gunst ohne Zinnober-Zyklon (Crimson Cyclone), dann mit der nächsten
Primal- oder Demi-Beschwörung. Bei ihm (26.10.2026, Dungeons) verfiel Slipstream 18-mal bei 69 Gunsten, Crimson Cyclone
22-mal bei 33.
- *Crimson Cyclone:* Das Ziel stand jedes Mal weiter als 3 Yalm, die Voreinstellung der Zyklon-Reichweite. Seine
  Einstellung ist nicht messbar; genutzte Zyklone bis 10,9 Yalm zeigen, dass sie größer sein kann (*Vorbehalt* unter
  „Ifrit vor, solange der Zyklon sofort folgen darf“). Ob jeder Verfall außerhalb seiner Einstellung lag und damit
  seiner Regel folgte, ist unbelegt; ein Verfall innerhalb kostete 320 Potenz (Crimson Cyclone und Crimson Strike, 1120, gegen zwei Ruin III).
- *Slipstream:* 11-mal mit der Demi, die vorgeht – The Balance:
  „Will I lose a use of a demi-primal by delaying? … Unsure: Do not delay demi-primal." 6-mal mit Ifrit, jedes Mal nach
  Bewegung, die das Wirken von Slipstream abbrach, oft zwischen zwei Gruppen; einmal ohne Folgeaktion.
- *Nicht gebaut: Ruin IV in der Garuda-Phase vor der nächsten Beschwörung.* The Balance zeigt das für eine Bewegung, die
  der Spieler kommen sieht:
  „You can use your one charge of Ruin IV to do this, then hardcast Slipstream for your next GCD." RSR kennt die Dauer
  der Bewegung nicht. Geht sie weiter, fällt Ifrit einen GCD später und die Gunst trotzdem; bewegt er sich später in der
  Ifrit-Phase noch einmal, fehlt dort Ruin IV, die einzige Sofortaktion, und der GCD bleibt leer. Steht er nach einem
  GCD, gewinnt sie Slipstream gegen den Füller am Ende des Zyklus. In seinem Mitschnitt hätte sie einen der 18 Fälle
  getroffen (19:46 Uhr: Rand des Ruins bereit, Ifrit folgte); dort brach er auch den nächsten Ruby Rite durch Bewegung
  ab, Slipstream wäre erst mit der Demi fertig geworden, und die Demi hätte dann die Ifrit-Beschwörung gekostet
  (geschlossen aus den Zeitstempeln).
- *Ist Garuda die letzte Primal-Beschwörung des Zyklus,* geht Ruin IV in Bewegung (`UseFillers`), und Slipstream folgt,
  sobald er steht: Das Attunement endet mit dem letzten Ritus (geschlossen aus seinem Mitschnitt – Ruin IV fiel 8 s nach
  der Ifrit-Beschwörung, also lange vor dem Ende der 30 s, die der Wirktext nennt).
- *Upstreams Schalter „Do not summon a new primal while attuned or holding Ifrit's/Garuda's Favor"* (444388102) *ist im
  Fork entfernt* (A500, nach seinem Maßstab, Konzept 18, „Maßstab“: die Entscheidung im Spiel ohne ihn hat keinen Nachteil). Die
  Folgeaktionen stehen in der GCD-Folge vor der nächsten Beschwörung (`UsePrimalFollowUps` vor `SummonPrimals`); der
  Schalter wirkte nur, wo Bewegung oder die Reichweite eine Folgeaktion zurückhält, und ließ den Beschwörer dann warten.
  Gerechnet in `smn_phase_potency.py` (Frage 3): mit Ifrits Gunst und dem Ziel jenseits der Zyklon-Reichweite 1640
  Potenz weniger je Runde, mit Garudas Gunst in Bewegung 280 bis 1300 weniger, mit Ifrits Attunement in Bewegung nur bei
  genau einem GCD 40 mehr.
- *Titan in Bewegung zuerst* (`PreferTitanWhileMoving`, ab Werk an: der im Kampf sinnvollere Wert, seine Vorgabe vom
  29.09.2026). `SummonPrimals` zieht Titan bei Bewegung vor, unabhängig von der eingestellten Reihenfolge: Seine Riten
  sind sofort wirksam, Ruby Rite (2,8 s) und Slipstream (3,0 s Gießzeit) brächen in Bewegung ab.
- *`AddCrimsonCyclone`* (ab Werk aus) überspringt laut seinem Optionstext und der Bedingung vor Crimson Cyclone in
  `SMN_Reborn` – `AddCrimsonCyclone || GapCloserAllowed(Ziel, CrimsonCycloneDistance)` – die Distanzprüfung: Mit ihm
  springt RSR aus beliebiger Entfernung heran. Aus gilt die kleinere der beiden Grenzen `CrimsonCycloneDistance` (ab
  Werk 3 Yalm) und „Only use damaging gap closers within this distance" (`DistanceForMoving2`), außer bei gesetztem
  Vorwärts-Befehl und im Countdown (`GapCloserAllowed`; Konzept 03, „Abstand für Sprungangriffe“).
- *Ifrit vor, solange der Zyklon sofort folgen darf* (Fork-Regel „Summon Ifrit first while Crimson Cyclone can follow",
  ab Werk an, A499). Steht er still und ist das Ziel innerhalb seiner Zyklon-Reichweite, kommt Ifrit vor der
  eingestellten Reihenfolge, nach „Prefer Titan while moving". Grund: Die Gunst endet mit der nächsten Beschwörung, und
  als letzte Primal verlor Ifrit den Zyklon mit Crimson Strike (1120 Potenz, 320 mehr als zwei Füller) meist an die Demi.
  - *Gemessen* (sein ACT-Mitschnitt vom 26.10.2026, Beschwörer, Dungeons; Spielabstand Trefferkreis zu Trefferkreis aus
    dem Radius der Zeile 261, wie RSR ihn prüft): 21 der 22 Verfälle des Zyklons lagen in den 32 Ifrit-Phasen mit der
    Demi danach. In 7 der 22 stand er bei einer früheren Beschwörung derselben Runde höchstens 3 Yalm vom Ziel (gezählt
    mit der Voreinstellung; mit seiner größeren Einstellung mehr), sechsmal bei Garuda. Die 18 Verfälle von Slipstream
    lagen in 11 von 36 Garuda-Phasen mit der Demi danach, sonst in 7 von 33.
  - *Gerechnet* (`smn_phase_potency.py`, Frage 4) je Runde, in der die Regel greift: rund +210 Potenz durch den Zyklon, −11
    durch Slipstream, weil Garuda dann zuletzt kommt; Bilanz rund +200. Gerechnet gegen den Füller, der in den freien GCDs der Runde fällt: Zyklon und Schlag (1120) statt zweier Ruin III
    (800), mal 21 von 32 verlorenen. Ohne diesen Ersatz – im Laufen, wo kein Füller geht – sind es bis +686. An jenem Abend hätte sie in 7 von 33 Runden
    gegriffen.
  - *Nicht unter Searing Light:* Im Rest des Buffs nach der Demi hält Titan mit seinen Sofortzaubern die Webfenster
    frei; Ifrit wirkt dort zweimal Ruby Rite (2,8 s). Der Vorteil Ifrits in diesem Rest wäre bei 2,50 s GCD 220 Potenz unter 5 % (Frage
    2), also elf Potenz.
  - *Nicht mit „Use Crimson Cyclone at any range":* Dann darf der Zyklon immer, und die Reihenfolge verliert ihn nie.
  - *Sicherheit:* unverändert. Der Zyklon springt nur innerhalb der Reichweite, die er selbst einstellt; die Regel
    ordnet nur die Beschwörungen. Kein Swiftcast.
  - *Vorbehalt:* Bei einigen genutzten Zyklonen jenes Abends zeigte der Mitschnitt bis 10,9 Yalm Spielabstand; seine
    Einstellung ist also vermutlich größer als die Voreinstellung 3 (nicht messbar). Mit einer größeren Reichweite
    greift die Regel öfter.
  - *Optionen:* (0) Nullvariante: die eingestellte Reihenfolge – Ifrit als letzte verlor den Zyklon in 21 von 32 Phasen
    an die Demi. (A) Gebaut: Ifrit vor, wenn er steht und das Ziel in Zyklon-Reichweite liegt, nicht unter Searing
    Light. (B) Ifrit immer zuerst: Garuda käme auch dort zuletzt und verlöre Slipstream an die Demi, wo Ifrit den Zyklon
    nicht sofort wirken könnte. (C) Keine Beschwörung, solange eine Gunst offen ist (Upstreams Schalter, entfernt): 1640
    Potenz weniger je Runde, wenn das Ziel jenseits der Zyklon-Reichweite steht. *Abwägung im Kampf:* (A) stärkt: rund +200
    Potenz je Runde, in der sie greift. Schwäche: Bewegt er sich nach der Beschwörung, fehlt der Zyklon wie ohne Regel.
    Chance: Mit seiner größeren Zyklon-Reichweite greift sie öfter (*Vorbehalt*). Bedrohung: Slipstream verliert 11 je
    Runde, weil Garuda dann zuletzt kommt. (0) verliert den Zyklon, (B) Slipstream ohne Gegenwert, (C) ganze Runden. Es
    überwiegt (A).
  - *Gegenthesen* (A499): *Kein Defekt* – widerlegt durch die Messung, Ifrit als letzte verlor den Zyklon meist an die
    Demi. *Option falsch* – bleibt er nach der Beschwörung nicht stehen, fehlt der Zyklon wie ohne die Regel; in den 7
    gezählten Runden ging er tatsächlich verloren. Garuda als letzte verliert Slipstream öfter, gerechnet unter
    *Gerechnet*. *Ausgeliefert, und nichts ändert sich* – steht er immer weit, greift die Regel nie und kostet nichts.
- *Upstreams „Dynamic primal order"* (444388102) *ist entfernt* (A500). Titan in Bewegung und Ifrit am Ziel leisten die
  beiden Fork-Regeln; ihr eigener Rest war „sonst Garuda" und kostete Titan im Rest von Searing Light 1300 gegen 800
  Potenz unter dem Buff (Frage 2, GCD 2,40 und 2,45 s; bei 2,50 s 1140 gegen 800).
- *Upstreams „Swiftcast for movement uptime"* bleibt ab Werk aus: Es verbraucht Swiftcast in der Rotation, und seine
  Regel hält Swiftcast für Wiederbelebungen. Eingeschaltet setzt es die übrigen Swiftcast-Optionen der Rotation außer
  Kraft.
- *Die Tinktur* geht wie bei jedem Job nach den Heil- und Abwehrdurchläufen und vor den Angriffsfähigkeiten (Konzept 03,
  „Im Kampf trinken“, *Platz in der Kette*), in der Burst-Demi (Konzept 12, „Aetherflow, Abschlüsse und Tinktur unter dem Buff“), sobald sie nutzbar und vorhanden
  ist (seine Vorgabe, A500, Konzept 03, „Arzneien: Tinktur, Heiltrank, Äther“). Upstreams „Use potion", „Potion timing" und
  „Only use potion during a big summon" (444388102) sind entfernt: In welchen Inhalten, entscheidet „Tincture usage";
  warum die übrigen fielen, steht in Konzept 18, „Beschwörer: Upstreams Optionen (444388102) nach dem Nachteil“.

### RDM

```
├ 1  Finisher   ManaStacks == 3
├ 2  Instant    Dualcast / Accelerate
├ 3  Burst      Resolution / Scorch
├ 4  Combo      Enchanted-Kette (je 2 Varianten: _45962 / Basis)
├ 5  Balance    WhiteMana vs BlackMana
└ 6  Filler     Verstone / Verfire / Vercure
```

Der Mana-Balance-Zweig ist die einzige Stelle im Repo, die zwei Ressourcen
gegeneinander abwägt statt eine gegen eine Schwelle.

Swiftcast bleibt für Verraise bereit. `RDM_Reborn` legt ihn nur dann auf Verthunder oder Veraero III, wenn sonst Jolt III hartgewirkt würde, wenn der Spieler „Use Swiftcast for damage“
einschaltet (ab Werk aus) oder keine Wiederbelebung möglich ist: allein, unter der Stufe von Verraise oder mit
abgeschalteter Wiederbelebung (Konzept 11, „Swiftcast bleibt für die Wiederbelebung bereit“); die Schadensrechnung steht
dort,
„Was Swiftcast dem Rotmagier an Schaden bringt, gegen die schnellere Wiederbelebung“.

**Manafication wartet auf Embolden nur, wo das keinen Einsatz kostet** (`RDM_Reborn.EmergencyAbility`, A464; Baustein:
Konzept 03, „Eine Abklingzeit wartet auf einen Buff nur, wo das keinen Einsatz kostet“). Manafication geht, wenn
Embolden liegt oder in höchstens 5 s bereit ist, und sofort, wenn das Warten darauf vor dem Tod des Ziels einen Einsatz
kostet. Ausgerichtet bleibt so jede Manafication, bis die letzte vor dem Tod des Bosses ausfiele; die geht dann sofort.
Als Einsatz zählt nur, was vor dem Tod des Ziels noch trägt: die drei Schläge und der erste Abschluss (rund 8 s aus den Wiederholzeiten). Zählt schon der Druck, wartet die Regel an der
falschen Stelle, und der letzte Einsatz geht in den toten Boss.
*Rechnung* (31.12.2026; Potenzen der Spielblätter, Kombo samt Abschlüssen 3510 gegen Füller zu 400 je 2,5 s, Prefulgence 1200, eigenes Embolden +10 %, Kampfdauer 3 bis 15 min gleich verteilt,
Prefulgence bis 30 s für Embolden gehalten; Potenz je Kampf gegen bloßes Warten): mit der Zählung ganzer Einsätze +384 bei genauer Zeit bis zum Tod, +177, +113 und +89 bei 10, 20 und
30 % Fehler; mit der Zählung des Drucks −79 bis +61. Stets auf Abklingzeit −404, ohne gehaltenes Prefulgence −602.
*Gegen The Balance:* Der Red Mage Basic Guide rät bei unbekanntem Kampfende zur Abklingzeit, weil ein verlorener Einsatz schwerer wiegt. Je Einsatz stimmt das, über die Kampfdauern
gemittelt nicht: Die zehn Sekunden Vorsprung wachsen mit jedem Einsatz, bis die Kombo ganz neben Embolden liegt. Eine Fehlvorhersage kostet höchstens den
Embolden-Anteil eines Einsatzes; die Sicherheit berührt die Regel nicht.
- *Gegenthesen* (A464): *Kein Defekt* – je nach Kampfdauer ging der letzte Einsatz verloren (110 s Abklingzeit gegen
  120 s von Embolden). *Option falsch* – die Zeit bis zum Tod ist am Kampfende ungenau; in der Rechnung bleibt die Prüfung
  auch bei 30 % Fehler vorn. *Ausgeliefert, und nichts ändert sich* – in Kämpfen unter zwei Minuten, gegen Gruppen und
  bei einem Boss, der vor null LP unangreifbar wird, wartet Manafication wie ohne die Prüfung.

#### Mana vor Embolden

Die Nahkampf-Kombo beginnt, sobald beide Mana-Leisten die Schwelle erreichen; die Entfernung entscheidet nur, ob
Enchanted Riposte das Ziel erreicht (3 Yalm). Nah am Boss beginnt sie an der Schwelle, auf Abstand erst beim Herangehen
– darum füllen sich die Leisten nur auf Abstand bis 100. Unter Manafication gilt beides nicht: Die drei Schläge reichen 30 s lang 25 Yalm weit und kosten kein Mana (Job-Guide), die
Kombo beginnt also auch auf Abstand und unter der Schwelle.
- *Die Schwelle* (ohne „Attempt to pool …“, ab Werk aus; A1478): Unter Embolden beginnt die Kombo an ihren Kosten, die RSR aus dem
  Aktionsblatt liest (Enchanted Riposte 20, Zwerchhau und Redoublement je 15; je nach Stufe 20, 35 oder 50). Davor wartet sie auf
  Embolden, solange das Mana bis dahin nicht überliefe: Sie beginnt, sobald beide Leisten 100 minus den Zuwachs bis Embolden erreichen,
  frühestens an ihren Kosten. Der Zuwachs je GCD ist die Hälfte dessen, was der stärkste Zauber laut Wirktext gibt (Veraero III 6, also 3),
  weil jeder zweite Zauber der schwache ist; der laufende GCD zählt mit. Bei 2,50 s GCD sind das 97 kurz vor Embolden, 79 bei 15 s, 61 bei 30 s und ab rund 40 s
  die Kosten. Geht Embolden nicht (Burst aus, abgeschaltet), gibt es nichts, worauf zu warten wäre: die Kosten.
- *Kampfende:* Kommt Embolden erst nach dem Tod des Ziels zurück (`BuffReturnsAfterDeath`, die korrigierte Zeit bis zum
  Fall des letzten kämpfenden Gegners wie bei `HoldCostsUse`), beginnt die Kombo an ihren Kosten.
  Ohne Messung der Zeit bis zum Tod gilt die Schwelle.
- *Grund* (seine Frage vom 20.11.2026, A953; Ursache A957): Upstreams Fassung (5dd3dac18) las die verstrichene Zeit
  statt der verbleibenden, mit denselben Grenzen. In den letzten 40 s vor Embolden galt 60, und der Fall „bis 15 s“
  griff nie, weil Embolden in seinen ersten 20 s noch läuft. Gemessen am 20.11.2026 mit dieser Fassung: Kombo um
  19:04:57 bei 67|60, 24 s vor Embolden, und um 19:07:11 bei 68|62, 10 s davor; der Rotmagier kam beide Male mit 36|40
  und 26|31 ins Fenster und hatte darunter keine Kombo ohne Manafication. Mit der verbleibenden Zeit wartet die Kombo an
  denselben Stellen bis 68 beziehungsweise 85 und fällt unter Embolden.
- *Im Modell* (`redmage_balance_model.py`, Wirktexte 21.11.2026, 39 Fälle aus GCD 2,40 bis 2,50 s und 3 bis 15 min; dazu Läufe mit 5 bis 20 %
  ausgelassener GCDs): Die Schwelle bringt mehr Kombos unter Embolden als die Regel von The Balance (50, in den letzten 15 s 73) – bei
  zehn Minuten 5 statt 3. Gegen die feste Leiter von Upstream (60, 50, 70, 90 an den Grenzen 80, 40 und 15 s) mit der Regel zum Kampfende liegt sie im
  Mittel gleichauf (+0,01 %, je Kampf -0,15 bis +1,34 %; 130 Fälle aus GCD 2,20 bis 2,50 s). Ein zu klein angesetzter Zuwachs verliert, weil Mana überläuft
  (2,6 je GCD: bis 1,7 % in einem Kampf); ein zu großer kaum (3,5: im Mittel gleich). Die Regel zum Kampfende allein bringt im Mittel 0,24 %, in Kämpfen von 4, 8 und 14 min bis 2,41 %:
  Ohne sie hielt die Kombo Mana für ein Embolden, das nach dem Tod des Ziels kam.
- *Optionen* (A1478): (0) die feste Leiter – gleich gut bei 2,50 s, aber Zahlen ohne Bezug zu GCD, Embolden und Kosten; (A) der Zuwachs aus dem Wirktext, gewählt;
  (B) den Zuwachs im Kampf messen – mehr Code, und der Fehler, den er behebt, kostet im Modell unter 0,1 %. *Bilanz:* Im Kampf ändert sich
  wenig: Mehr als 40 s vor Embolden beginnt die Kombo bei 50 statt 60, zwischen 15 und 6 s davor etwas früher als bei 90, danach später (bis 97). *Schwäche:* Auf Abstand
  kommt die Kombo erst beim Herangehen, wie zuvor.
- *Gegenthesen* (A966): *Modell zu grob* – Procs als Erwartungswert, keine Strafe für ungleiche Leisten, oGCDs
  ausgelassen; die Frage hängt an der Zahl der Kombos unter Embolden und am Kampfende, und beides bildet es ab. *Zeit
  bis zum Tod falsch geschätzt* – zu kurz geschätzt beginnt die Kombo vor Embolden, wie in Upstreams Fassung; ohne
  Messung gilt die Schwelle. *Ausgeliefert, und nichts ändert sich* – unter mehreren Gegnern oder ohne Messung bleibt die
  Schwelle allein.
- *The Balance* (Red Mage Basic Guide, Patch 7.4, vom Abrufwerkzeug gelesen, wörtliche Ausschnitte, 20.11.2026):
  „Melee combo at 50|50+ mana“; „Always save enough mana for one melee combo under buffs“; Dreifach-Kombo zu zwei
  Minuten „with 73|73 or above mana (starting 15 seconds before Embolden …)“;
  „Double combo during these buff windows if you can (92|81 mana without Manafication)“;
  „In general, avoid overcapping mana“. 100|100 ist kein Ziel. Der Pooling-Pfad (92|81 ab 30 s vorher) bleibt ab Werk
  aus und als „Experimental“ geführt.

### PCT

```
├ 1  Opener     CombatTime < 5
├ 2  Burst      Starry Muse / Star Prism
├ 3  Combo      Hammer-Kette
├ 4  Vorbereit. Motif-Zeichnung (Landscape/Creature/Weapon)
├ 5  Ressource  Paint/Comet-Cap
└ 6  Filler     12 Farbaktionen, zweistufig (II-Reihe → Basisreihe)
```

Die 12 Farbaktionen sind faktisch eine Level-Kette mit sechs parallelen
Strängen — die breiteste Filler-Struktur im Repo.

**Porträt und letzte Muse warten auf Starry Muse** (`PCT_Reborn.AttackAbility`, A1476). Ein Porträt (Mog of the Ages 1.000, Retribution of the Madeen 1.100 Potenz) und eine Muse (800)
sind unter Starry Muse 5 % mehr wert als außerhalb, und dort liegen auch die Raidbuffs der Gruppe. The Balance bereitet beide dafür vor (Basic Guide, Stand Patch 7.4, wörtlich
gelesen 24.12.2026).
- *Mechanik* (Spielblätter über xivapi, 24.12.2026): Eine Muse lädt in 40 s, drei Ladungen; jede zweite malt ein Porträt.
  Beide Porträts teilen eine Abklingzeit von 30 s: In ein Fenster von 20 s passt eines. Unter Starry Muse malt die Rotation kein
  Motiv, also passt auch höchstens die eine Muse hinein, deren Motiv schon steht. Ein neues Porträt überschreibt das wartende: In 27
  Mitschnitten folgte zweimal Winged Muse auf Fanged Muse ohne Porträt dazwischen, und beide Male kam danach nur Mog of the Ages.
- *Regel:* Mit „Burst automatically“ und Starry Muse auf der Stufe warten das Porträt, wenn Starry
  Muse innerhalb einer Abklingzeit der Porträts (30 s) zurückkommt, und die letzte Ladung der Musen, wenn sie innerhalb
  der eigenen Dauer von Starry Muse (20 s) kommt. Die Muse geht trotzdem, wenn ihre Ladungen bis dahin voll stünden
  (Konzept 03, *Ladungen, die voll stehen*). Malt die nächste Muse ein Porträt, geht zuerst das wartende; kann es noch nicht, wartet
  sie, bis ihre Ladungen voll stehen. Fällt der letzte Boss vor dem nächsten Starry Muse, wartet nichts.
- *Optionen* (`pictomancer_muse_model.py`; Potenz aus Musen und Porträts je zwei Minuten gegen „alles sofort“, Kampfende
  bekannt / nicht bekannt, Kämpfe von 150 bis 700 s):

  | Frist Porträt / Muse | Zuschlag 5 % | 15 % | 25 % |
  |---|---|---|---|
  | (A) 30 s / keine | +26 / +5 | +79 / +57 | +131 / +110 |
  | (B) keine / 30 s | +53 / -4 | +160 / +103 | +267 / +210 |
  | (C) 30 s / 30 s | +53 / -4 | +160 / +103 | +267 / +210 |
  | (F) 30 s / 20 s, gewählt | +55 / +9 | +165 / +118 | +274 / +228 |
  | (D) 60 s / 30 s | +66 / -77 | +199 / +56 | +332 / +188 |
  | (E) ohne Frist | -112 / -504 | +5 / -387 | +123 / -269 |

  Im Modell ändert die Frist des Porträts neben der der Muse nichts, weil dort das Porträt schon zur wartenden Muse gehört. Sie
  bleibt, weil das nächste Motiv im Kampf später fertig sein kann und das Porträt dann allein steht (Zeile A). (D) bringt mehr, wo das
  Kampfende bekannt ist, und verliert, wo nicht; bekannt ist es nur am letzten Boss mit gemessener Restzeit. (F) schlägt (C) in jeder Spalte: Eine Muse, die 20 bis 30 s vor
  Starry Muse kommt, lädt mit ihrer Wiederholzeit von 40 s bis ins Fenster nach, und wer sie hält, verliert sie öfter an ein Kampfende.
- *Bilanz:* Aus den eigenen 5 % 9 bis 55 Potenz je zwei Minuten mehr, auch bei unerkanntem Kampfende. *Chance:* mit Raidbuffs der Gruppe rund 120 bis 270. *Schwäche:* Endet der Kampf unerkannt
  während des Wartens, verfallen ein Porträt und eine Muse; die Frist begrenzt das auf die letzten 30 und 20 s vor Starry Muse. *Bedrohung:* ein
  Boss, der verschwindet, bevor Starry Muse fällt; Porträt und Ladung bleiben, verloren geht nur Zeit.
- *Falsifikation:* *Kein Defekt* – der Takt von 40 s bringt jede dritte Muse von selbst ins Fenster? In 27 Mitschnitten (46-mal ein
  Pictomancer mit Starry Muse, 306 Fenster) lagen 18 bis 23 % der Porträts und 6 bis 21 % der Musen darunter. *Option falsch* – im
  Fenster fehlt der Platz zum Weben? Striking Muse, Subtractive Palette, ein Porträt und eine Muse sind vier Einsätze auf neun Zauber.
  *Ausgeliefert, und nichts ändert sich* – mit dem Burst aus oder unter Stufe 70; gewollt. Tragende Annahme bleibt der ungestörte Takt gegen einen
  Gegner, den das Modell rechnet; ein Mitschnitt mit RSR auf dem Pictomancer prüft sie: Mehr als ein Drittel der Porträts liegt dann unter Starry Muse.
- *Verworfen:*
  - Hämmer für Starry Muse aufheben (`BeirutaPCT`): Striking Muse geht, sobald feststeht, dass ihre Ladungen vor Starry Muse voll stünden, im Gleichtakt
    rund 60 s vorher; Hammer Time dauert 30 s und erreicht das Fenster dann nicht.
  - Rainbow Drip mit Swiftcast auf den fallenden Boss: 1.000 Potenz statt 490 bis 940 des nächsten Zaubers, einmal je Kampf. Lebt der Boss
    länger als geschätzt, sperrt Rainbow Drip 6 s und kostet mehr als einen Zauber. Der Schalter für Swiftcast auf Rainbow Drip bleibt.

**Die Opener-Prioritäten enden mit Starry Muse** (`PCT_Reborn.UseOpenerAndPriority`, A462). In den ersten 5 s des
Kampfes gehen Holy in White und die Motive allem anderen vor. Ab Stufe 92 kommt Starry Muse erst danach; darunter schon
nach 2 s (`AttackAbility`), also mitten in diesen 5 s. Die Opener-Prioritäten gelten deshalb nur ohne Starry Muse; sonst
malte RSR dort bei leerer Leinwand ein Motiv – einen GCD ohne Schaden mitten im Burst –, obwohl dieselbe Rotation unter
Starry Muse kein Motiv malt (`DrawMotifs`). *Im Kampf:* in stufensynchronen Inhalten unter Stufe 92 fällt der erste GCD
unter Starry Muse auf Rainbow Drip, Comet in Black, die Hämmer oder die Farbausgabe statt auf ein Motiv; ab Stufe 92
ändert sich nichts. Upstream hat dieselbe Bedingung in `BeirutaPCT` gesetzt (33cd2a99b), wo die Variante „0 GCD" Starry
Muse auf jeder Stufe in diese 5 s legt; im Fork gab es den Block nur in dieser einen Rotation.
- *Optionen:* (0) Nullvariante: die Opener-Prioritäten ohne Bedingung (Upstream) – unter Stufe 92 malt RSR unter Starry
  Muse ein Motiv, einen GCD ohne Schaden im Burst. (A) Gebaut: die Prioritäten nur ohne Starry Muse. (B) Keine
  Opener-Prioritäten: Dasselbe Motiv, mit demselben GCD ohne Schaden, fiele nach hinten. Am Boss ab Stufe 92 kommt Starry Muse ohne ihr Motiv nicht, der Burst also um so viel später;
  im Rudel fehlt die Muse (800 auf die Gruppe) dem Anfang, wo noch alle Gegner leben. Steht die Leinwand, was außerhalb des Kampfs sofort geht, ändert sich nichts. *Abwägung
  im Kampf:* (A) stärkt: Unter Starry Muse fällt der erste GCD auf Schaden. Schwäche: keine benannt. Chance: dieselbe
  Bedingung wie Upstream in `BeirutaPCT`. Bedrohung: keine für die Sicherheit. (0) verliert einen GCD im Burst, (B)
  verschiebt ihn oder die Muse. Es überwiegt (A).
- *Gegenthesen* (A462): *Kein Defekt* – wo die Leinwand im Opener nie leer ist, ändert sich nichts, und die Bedingung
  kostet dort nichts. *Ausgeliefert, und nichts ändert sich* – ab Stufe 92; gewollt.
  *Option falsch:* [Schätzung: Das zurückgehaltene Motiv fällt nach Starry Muse, wo die Rotation es ohnehin malt; ein
  Verlust entsteht nicht, gemessen ist es nicht.]

**Farbe vor dem Überlaufen ausgeben** (`SpendPaint`, A1337):
- *Regel:* Ab der eingestellten Grenze geht außerhalb des Bursts Comet in Black, Holy in White nur, wenn es zwei oder mehr Gegner trifft, auch wenn mehr Farbe
  liegt als die Grenze. Am einzelnen Gegner geht Holy in White im Laufen („Use HolyInWhite or CometInBlack while
  moving“). Unter Starry Muse gibt die Grenze nichts frei. Liegt nach Starry Muse noch Hyperphantasia,
  gilt statt der eingestellten Grenze die volle Farbe von fünf.
- *Mechanik* (xivapi, 23.12.2026): Farbe geht bis fünf; Water in Blue und Thunder in Magenta geben je eine. Holy in White
  trifft mit 570 Potenz je GCD. Die drei Zauber der Reihe treffen im Mittel mit 530 und füllen dazu die Palette: Nach zwei Umläufen folgen drei subtraktive Zauber (860, 900, 940) und Comet
  in Black (940), zusammen rund 605 je 2,5 s. Holy in White kostet am einzelnen Ziel also rund 35 Potenz, auch bei voller Farbe (The Balance, Pictomancer Basic Guide: „Holy in White is a very
  slight DPS loss“); eine überlaufende Farbe ist dort kein Verlust. Ab zwei Zielen bringt es 770. Starry Muse gibt 20 s Schaden und fünf
  Stapel Hyperphantasia für 30 s; Stapel verbraucht nur, wer in seinem Feld steht, und nur dort wirken die Zauber der Reihe
  um 25 % schneller, Holy in White nicht.
- *Im Kampf:* Unter Starry Muse sind die schnelleren Zauber der Reihe besser als Holy in White. Danach zählt die Farbe
  wieder wie sonst: Wer die Grenze senkt, um früher Farbe auszugeben, bekommt mit Stapeln übrig noch bis zu 10 s
  Aufschub, wie der Text der Einstellung sagt; bei voller Farbe fällt sie trotzdem, sonst verfiele vor einer Gruppe die nächste.
- *Behoben:* Die Prüfung auf genau die eingestellte Zahl griff mit gesenkter Grenze nicht, wenn die Farbe unter Starry
  Muse darüber gestiegen war; danach lief sie bei fünf über, bis Bewegung sie verbrauchte. Je Umlauf der drei Zauber ging
  eine Farbe verloren, die Comet in Black oder einer Gruppe fehlte.
- *Optionen:* (0) Nullvariante: Text und Verhalten widersprechen sich, der Überlauf bleibt. (a) Unter Hyperphantasia nichts
  freigeben: verworfen, bei voller Farbe verfällt bis zum Ende der 30 s eine. (b) Text kürzen: verworfen, der Text
  bindet. (c) Gewählt: Die Grenze gilt dort nicht, die volle Farbe schon. (d) Holy in White am einzelnen Ziel bei voller Farbe: zwei Farben je 28 s zu Holy sind rund 0,9 %
  weniger Schaden; der Text der Einstellung nennt die zwei Gegner.
- *Falsifikation:* *Kein Defekt, ab Werk ist die Grenze fünf:* Dort ändert sich nichts, die Einstellung bietet aber eins
  bis vier an. *Option falsch, gesenkte Grenze wirkt mit „ab“ zu oft:* Jeder Einsatz senkt die Farbe um eine, bei der
  Grenze endet es. *Nichts ändert sich:* ab Werk richtig; mit gesenkter Grenze nach jedem Burst.
- *Prüfgrad:* Wirktexte und Code; im Spiel nicht beobachtet.

### BLM

Leiter gemessen am 19.12.2026.

```
├ 1  Pause     ohne Gegner in Reichweite: TryDowntimeMaintenance (Transpose und Umbral Soul), sonst nichts weiter
├ 2  Element   ohne Element TryEnterStanceFromNeutral; sonst TryAoeGCD oder TrySingleTargetGCD. Darin je Element:
│              Manafont am Ende von Astral Fire (NeedManafont), TryUsePolyglot (Überlauf, Burst; Foul nur, wo es
│              Xenoglossy übertrifft, A344)
└ 3  Bewegung  TryMovementFallbackGCD (im Laufen oder kein Zauber startbar; Firestarter in Astral Fire, A602, A983),
               zuletzt Scathe (Einstellung „Use Scathe as last-resort movement filler“, ab Werk aus)
```

Die Logik liegt in privaten Hilfsmethoden von `BLM_Reborn` (Upstream); `GeneralGCD` ruft sie nur der Reihe nach auf –
dieselbe Bauart wie die fünf nach A4a zerlegten Dateien (Konzept 04, „A4a · Zweige oberster Ebene zu benannten Stufen“).
**Pause zwischen zwei Rudeln (Stufe 1)** (A983; geprüft für alle Jobs in Konzept 03, „K6 – Aufbauende Abläufe je Job“,
*Leisten zwischen zwei Rudeln*):
- *Umbral Soul*
  „Grants Umbral Ice III and 3 Umbral Hearts, and also restores 10,000 MP when used while outside of combat. Can only be
  executed while under the effect of Umbral Ice.“ *Im Kampf ohne sie:* Endet ein Rudel in Astral Fire mit wenig MP,
  beginnt das nächste mit Blizzard III oder Transpose und einem Eisschritt, bevor Feuer geht; in Umbral Ice mit
  fehlenden Herzen ebenso mit Blizzard IV. The Balance (ebenda): „you will often be able to use Umbral Soul to get back
  to full MP with three Umbral Hearts“; Transpose „in order to swap to Umbral Ice to allow use of Umbral Soul“.
- *Regel (`BLM_Reborn`, `TryDowntimeMaintenance`, Upstream c79f584a5, 26.11.2026):* Ohne Gegner in Reichweite geht der
  Schwarzmagier in Astral Fire mit Transpose nach Umbral Ice und wirkt dort Umbral Soul, solange Umbral Ice, Herzen oder
  MP nicht voll sind – außerhalb des Kampfs 4 s (Transpose) und 1,5 s (Umbral Soul) nach seiner letzten eigenen Aktion,
  im Kampf ohne Gegner nach 2,5 s, Transpose jeweils nur, wo die Feuerphase nichts mehr wert ist (*Feuerphase halten*);
  danach nichts mehr bis zum Kampf (A983; die Fassung des Forks in `BLM_Default`, A978
  und A980, entfiel mit dieser Rotation).
- *Gegenthese 1 (der Pull kommt gerade):* Umbral Soul ist ein GCD; fällt der Pull in ihn, kommt der erste Angriff
  höchstens einen GCD später, aber mit vollen MP und drei Herzen statt eines Eisschritts im Kampf.
- *Gegenthese 2 (Astral Fire halten):* Trägt, solange die Feuerphase Flare Star noch erreicht: Astral Fire läuft nicht ab (seit Patch 7.2; Konzept 03, „K6 – Aufbauende Abläufe je Job“), und ihr
  Rest ist mehr wert als die beste Vorbereitung im Eis, gleich wie lang der Weg zum nächsten Rudel dauert. Außerhalb des Kampfs gilt deshalb dieselbe Bedingung wie in der Pause, ohne
  Manafont: Umbral Soul füllt dort alles mit einem GCD, und Manafont fehlte sonst dem nächsten Rudel. Ohne erreichbares Flare Star geht Transpose.
- *Feuerphase halten* (A1464; `BLM_Reborn.KeepsFirePhase`): Im Kampf gibt Umbral Soul je GCD nur eine Stufe und ein Herz, und
  Transpose verwirft die Astral Souls. Er bleibt deshalb in Astral Fire, solange die Feuerphase Flare Star noch erreicht,
  mit Fire IV oder über Flare; unter der Stufe von Flare Star, solange mindestens die halben MP stehen. Ist Manafont bereit, bleibt er
  ebenfalls: Steht noch MP für Despair, geht das nach der Rückkehr und Manafont danach; ist die Leiste leer, geht Manafont schon in der Pause und gibt
  volle MP, drei Herzen und Paradox, ohne einen GCD zu kosten. Sonst geht Transpose nach 2,5 s und dann Umbral Soul.
  - *Rechnung* (Wirktexte, jeder Zauber ein GCD, Feuer in Astral Fire III mal 1,8, ohne Thunder und Polyglot): Ein Umlauf
    bringt 6556 Potenz in 13 GCDs, 504 je GCD. Der Wert eines Standes ist, was der Rest des Umlaufs über diesen Schnitt
    bringt. Die fertige Vorbereitung im Eis (Umbral Ice III, drei Herzen, volle MP) steht bei 0, mit
    Paradox bei +36. In Astral Fire steht er mit Flare Star
    vor sich bei +301 (nach Fire III) bis +51 (nach dem sechsten Fire IV), also in jedem Fall besser als nach der
    besten Vorbereitung. Nach Flare Star steht er bei −344, nach Despair bei −470; dort gewinnt Umbral Soul rund 470 bis
    500 Potenz. Die Länge der Pause entscheidet deshalb nicht, und ein Modul von BossMod wird dafür nicht gefragt.
  - *Unter Stufe 100* fehlt Flare Star; der Wert fällt von +268 auf −212 und kreuzt null nach drei von sechs Fire IV, bei etwas mehr als der
    halben Leiste.
  - *Im Rudel* gilt dasselbe: Flare gibt drei Astral Souls, zwei Flare führen zu Flare Star; aus dem Eis geht davor noch ein Feuerzauber.
  - The Balance trennt nach der Länge der Pause (Black Mage Basic Guide, wörtlich gelesen 24.12.2026): „for short
    downtime you will often just be able to resume your rotation where you left off, even in Astral Fire“; Umbral Soul
    für mittlere Pausen, und vor
    der Pause Flare Star erzwingen und die MP leeren. Volle MP mit drei Herzen nennt sie nach mittleren Pausen „very high value“, auch mitten aus Astral Fire; nach der Rechnung gilt das erst ohne
    erreichbares Flare Star.
  - *Verworfen:* eine Schwelle nach der Dauer der Pause (ohne Modul unbekannt, und nach der Rechnung ohne Einfluss, solange Flare Star
    erreichbar ist); Transpose sofort statt nach 2,5 s (kurz ohne Gegner in 25 Yalm ist er auch beim Ausweichen).
  - *Preis:* Steht nur noch Despair aus und kehrt der Gegner binnen eines GCDs nach Transpose zurück, kostet das rund 40
    Potenz. Manafont in einer Pause, nach der der Kampf nicht weitergeht, ist vertan.
- *Gegenthese 3 (ausgeliefert, und nichts ändert sich):* Hält ihn der Countdown-Pfad schon vorher bereit, ändert sich
  zwischen Rudeln ohne Countdown trotzdem etwas – dort fragte niemand.
- *Gegenthese 4 (der Pull beginnt mit Feuer; A980):* „Außerhalb des Kampfs“ gilt auch im Augenblick nach dem ersten
  eigenen Treffer, bis das Kampfflag des Spiels kommt. Öffnet Fire III den Pull, stünde Astral Fire III in diesem
  Fenster ohne Kampfflag; Transpose ginge nach Umbral Ice I, Fire IV fiele weg, und ein zweites Fire III kostete einen
  GCD. *Widerlegt am Code und am Mitschnitt (A983):* Die Pflege läuft nur ohne Gegner in 25 Yalm
  (`HasHostilesInMaxRange`, `GeneralGCD`); das Ziel des Pulls steht in Reichweite des Zaubers. Und der erste eigene
  Treffer setzt die Zeit seit der letzten Aktion zurück, also warten Transpose danach 4 s und Umbral Soul 1,5 s. In
  seinen ACT-Mitschnitten vom 20. bis 25.11.2026 kam das Kampfflag nach dem ersten direkt treffenden eigenen Zauber oder
  Angriff in 269 von 269 Pulls binnen 1,5 s (höchstens 1,12 s, Median 0,63 s; Zeile 21/22 gegen Zeile 260; ein
  Schwarzmagier ist darin nicht gespielt, der Verzug hängt am Kampfflag, nicht am Job; wie viel davon die Abfrage von
  ACT beiträgt, ist unbelegt). Nicht gezählt sind 54 Pulls mit einer Beschwörung, deren Treffer erst die Begleiter
  setzen, und 3 mit Kullerklumpen (Aktion AE54 in Pilgers Pfad), davon 2 über 1,5 s (1,59 s und 7,65 s); dort hält nur
  die erste Sperre, solange das Ziel in Reichweite steht. Beginnt ein Pull ohne eigenen Treffer – der Tank zieht, der
  Schwarzmagier wirkt noch –, steht er wie zwischen zwei Rudeln, und die Regel gilt dort zu Recht.

**Mana-Brunnen (Manafont) kommt mit Thunderhead** (A820): Für jede Schwarzmagier-Rotation führt Mana-Brunnen Thunderhead
(Status 3870, deutsch „Schwarze Funken“) nicht als `StatusProvide` (`BlackMageRotation.ModifyManafontPvE`); RSR lehnt
ihn also nicht ab, solange Thunderhead steht. Thunderhead steht nach jedem Feuga (152) rund 30 s, also fast bei jeder
Verzweiflung (16505) mit 0 MP.
- *Wirkung im Kampf:* Je ausgelassenem Mana-Brunnen (158) fehlte eine Feuerphase mit Paradox, sechs Feuka, Flare-Stern
  und Verzweiflung: Feuka gibt je eine Astral Soul, Flare-Stern verlangt die volle Anzeige (sechs, Merkmal Enhanced
  Astral Fire, Stufe 100; Job-Guide und xivapi 3577, 36989, 17.12.2026), und Mana-Brunnen füllt das MP und gibt drei
  Umbral Hearts, die den Aufpreis von Lichtfeuer (Status 173) für drei Feuka aufheben. Mana-Brunnen bei stehendem
  Thunderhead frischt diesen nur auf; verloren geht höchstens ein Blitz-Zauber (Thunder, 144), der ohnehin mit dem
  nächsten Elementwechsel kommt.
- *Beleg des Fehlerbilds mit der Sperre* (ACT, Schwarzmagier an der Puppe, 15.11.2026, 7 min): Mana-Brunnen kam 2-mal
  statt bis zu 4-mal; zwischen 21:44 und 24:44 stand es bereit, und sechs Feuerphasen endeten mit Transposition (149)
  statt mit Mana-Brunnen, jedes Mal unter Thunderhead (Status 3870, Gewinn bei Feuga, Verlust beim Donner).
- *Klasse geprüft* (15.11.2026): alle `StatusProvide` der Basisrotationen. Sonst sperrt dort ein Proc derselben Aktion,
  damit er zuerst verbraucht wird (Feuer und Firestarter, Jolt und Dualcast, Kaskade und Silken Symmetry) – das ist
  gewollt. Nur bei Mana-Brunnen sperrte ein häufiger, unabhängig entstehender Status die Hauptwirkung.
  - *Optionen:* (0) Nullvariante: Upstreams Sperre – Mana-Brunnen kam an der Puppe 2-mal statt bis zu 4-mal. (A) Gebaut:
  Thunderhead sperrt Mana-Brunnen nicht. (B) Thunderhead zuerst verbrauchen: Mana-Brunnen käme erst nach einem
  Blitz-Zauber, also einen GCD später in jeder Feuerphase. *Abwägung im Kampf:* (A) stärkt: jede Feuerphase, in der
  Mana-Brunnen bereit ist, mit Paradox, sechs Feuka, Flare-Stern und Verzweiflung. Schwäche: Höchstens ein Blitz-Zauber
  geht verloren (*Wirkung im Kampf*). Chance: gilt für jede Schwarzmagier-Rotation. Bedrohung: keine für die Sicherheit.
  (0) verliert ganze Feuerphasen, (B) einen GCD je Phase. Es überwiegt (A). *Falsifikation:* (1) *Kein Defekt:*
  widerlegt am Mitschnitt vom 15.11.2026. (2) *Option falsch:* der verlorene Blitz-Zauber, benannt. (3) *Ausgeliefert,
  und nichts ändert sich?* Wenn Mana-Brunnen am Ende einer Feuerphase nicht bereit ist; das prüft die Vorhersage
  `manafont-every-cycle`.

---

**Laufen, Retrace und Ley Lines im Kampf** (A386, A602; Abgleich: Konzept 14,
„Schwarzmagier: Feuer und Eis, Ley Lines“).

*Laufen:* Läuft er ohne Bewegungssperre oder führt ihn BossMods KI, fällt nach einem bereiten Paradox (im Eis, in Astral
Fire wo es fällig ist) Xenoglossy mit 890 Potenz, vor Thunder, einem noch nicht fälligen Paradox und Firestarter;
Triplecast und Swiftcast werden erst eingewoben, wenn kein Sofortzauber mehr geht (`TryMovementFallbackGCD`; so sagt es
die Einstellung „Use Triplecast for movement“, A1700), in einer Gruppe Foul, wo es nach den Potenzen mehr trifft (A344),
statt Scathe – 100 Potenz
für 800 MP, in Astral Fire die halbe MP eines Fire IV – und statt bis zu drei Polyglot für den Überlauf zu halten
(A602). *Schwäche:* Ein Stapel, der im Laufen fällt, fehlt später im Wechsel ins Eis, wo RSR ihn zum Einweben von
Manafont oder Transpose nutzt; Manafont fällt bei 0 MP ohnehin, der Wechsel kommt mit einem gewirkten Blizzard III.
*Bedrohung:* keine für die Sicherheit – es ändert nur, welcher Schaden fällt. *Überwiegt:* der Gewinn; derselbe Stapel
hätte später nur einen GCD ersetzt, im Laufen ersetzt er einen leeren oder einen Scathe. Mit „Keep one Polyglot stack for movement“ (ab
Werk aus) bleibt der letzte Stapel dem Laufen: Im Stehen gibt ihn nur der Überlauf, das Kampfende und das Weben von Manafont aus, nicht das Warten auf
Transpose (A1700).

*Retrace:* Bleibt er dem Kreis fern, ist ohne Retrace die Ladung vertan. Retrace setzt
ihn unter ihn, wenn er einen ganzen GCD außerhalb steht (`BLM_Reborn.RetraceDue`; Laufen zählt nicht mit), ohne die Dauer (20 s) zurückzusetzen; seine Abklingzeit (40 s) lässt in dieser Dauer kein zweites Versetzen zu und dient nichts anderem.
*Warum nicht sofort:* Beim kurzen Ausweichen geht er zurück und steht wieder im Kreis; läge der Kreis dann am Ausweichplatz, wäre er erst durch Retrace verloren. The Balance trennt
ebenso: für kurze Wege zurückgehen oder Between the Lines, Retrace „for a longer duration“. *Preis:* ein GCD ohne die 15 % Tempo, rund 75 Potenz, wo er wirklich fortbleibt; geht er nach
mehr als einem GCD doch zurück, steht er außerhalb. Das sieht RSR nicht voraus.

*Ley Lines, zweite Ladung (A1603):* Sie bleibt für das Fenster der Gruppe: ein Raidbuff eines anderen liegt auf ihm oder am Ziel
(`GroupBurstWindow`), oder niemand in der Gruppe bringt einen; dazu die ersten 15 s. „Use all Ley Lines charges on cooldown“ gibt sie sofort frei. Gäbe
sie auch jeder eingeschaltete Burst frei, also immer, fielen beide Ladungen hintereinander, und die Einstellung bewirkte nichts, gegen
ihren Text („instead of pooling a charge for raid buffs“). *Verworfen:* Upstreams Fassung (7.5.8.36), die alle Raidbuffs der Gruppe zugleich
verlangt; sie überlappen nur in 37 % der Burstphasen. *Preis:* Kommt vor dem Ende kein Raidbuff mehr, läge eine Ladung brach; am Ende eines Bosses
gibt die Regel für Ladungen am Kampfende sie frei (Konzept 03, „K2 – Kampfende: Grundlagen“).
*Abweichung von The Balance:* Dort geht sie, wo ihre ganze Dauer nutzbar ist, ohne Ausrichtung. Ein Kreis bringt rund 700 Potenz (15 % Tempo über 20 s); unter 5 bis 15 % Raidbuffs sind das
35 bis 105 mehr, ein verlorener Einsatz kostet 700. Das Warten lohnt also nur, solange die Ladungen dabei nicht voll stehen (Konzept 03, *Ladungen, die voll stehen*).

*Ley Lines:* *Stärke:* der Haste-Kreis fällt, beim ersten Mal dort, wo The Balance ihn setzt, statt nie. *Schwäche:* muss er den Kreis
verlassen, ist die Ladung vertan; das kostet Schaden, keine Sicherheit – RSR hält ihn nicht im Kreis. *Bedrohung:* Ein
Spieler, der Ley Lines selbst setzt, findet die Ladung verbraucht; dann schaltet er die Einstellung ab.
*Überwiegt:* der Gewinn; die Sperre bei einem gewirkten Flächenangriff nimmt den häufigsten Fall weg, in dem der Kreis
sofort verlassen werden muss.

## Limited Jobs

### BLU

Belegt die meisten Dispatch-Slots im Repo (gezählt am 16.12.2026). `GeneralGCD` ist ein Dispatcher über benannte
Stufen (`04-concept.md`, A4a).

**Zielart:** Ohne lebenden Tank und Heiler neben ihm gilt für den Blaumagier wie für den Beastmaster die Zielart nach
Gefahr (Konzept 03, „Zielart ohne Tank und Heiler“); ein Blaumagier neben ihm zählt in der Rolle seiner Mimikry (Konzept
03, „Die Rolle eines Gruppenmitglieds: Blaumagier nach Mimikry“).

**Blaumagier: Konzept für Rotation, Synergien und Set** (sein Auftrag vom 03.11.2026: „die blaumagier rotation scheint
nicht zu funktionieren. es wird meist nur der kaktor spell genutzt, was bei highlevel sinnfrei ist … erstelle konzept im
loop"; dazu seine Vorgaben „nutze alle gelernten spells optimal aus, suche synergieeffekte" und „finde auch weitere
sinnvolle kombinationen und rotationen anhand der wirkungen der spells"; A506). Mit dem Auftrag gehört der Blaumagier
zu seinem Profil. Namen: deutsch nach den Spielblättern (xivapi, `language=de`, Zeilen-Id), Bezeichner englisch.

*Quellen* (Stand 03.11.2026):
- **Spielblätter:** alle Blaumagier-Aktionen mit Wirktext, Wirk- und Abklingzeit, Reichweite und Abklinggruppe
  (xivapi). Die Werte dieses Abschnitts stammen daraus.
- **Blue Academy** (`blue-academy.pages.dev`, „Updated for Patch 7.5 (May 16, 2026)"): Spielerquelle für den Blaumagier,
  wie The Balance für die anderen Jobs.
- **WrathCombo** 1e64c866c vom 03.11.2026, BossMod `ffxiv_bossmod` 3bbbdf5e0 vom 02.11.2026 (Rotation „xan BLU", als WIP
  geführt), UltimateCombo 7fa9359 vom 04.10.2026 (StackBLU): Werkzeugquellen, Code nur gelesen.
- **consolegameswiki**, „Blue Mage": Regeln des Sets, Stufe 80.

**Das Set** (sein Hinweis vom 03.11.2026: RSR wirke offenbar Zauber außerhalb des Sets oder schreibe es im Kampf um;
1000 Nadeln stehe bei ihm nicht im Set und werde trotzdem gewirkt):
- *Spielregel* (consolegameswiki; seit Patch 4.5, Lodestone-Patchnotes): 24 aktive Zauber; „Active actions cannot be
  changed during combat or during certain duties"; bis zu fünf gespeicherte Sets. Das Set ändert die Hotbar nicht.
  - Kein Patch bis 7.57 ändert das aktive Set: Die Patchnotes 7.5 bis 7.57 sind ausgewertet (A473); für die Patches
    davor gibt es nur eine Websuche vom 03.11.2026, die Notizen zu 7.1 bis 7.5 sind nicht einzeln gelesen.
- *RSR am Code:*
  - Es liest das Set jeden Frame (`ActionUpdater.UpdateSlots`, `GetActiveBlueMageActionInSlot`).
  - Ein Blaumagier-Zauber besteht die Grundprüfung nur im Set (`ActionBasicInfo.IsOnSlot`). Außerhalb des Sets gehen nur
    Folgezauber, die das Spiel an die Stelle eines gesetzten Zaubers legt: Weißer Tod (23268) über Eisiger Nebel,
    Göttlicher Katarakt (23274) über Barriere.
  - Das Set schreibt RSR nur Platz für Platz über `AssignBlueMageActionToSlot`: außerhalb des Kampfes in der
    Setverbesserung („Alle gelernten Zauber nutzen: das Set") und im Masked Carnivale auf seinen Klick den Satz einer
    Stufe (`22-masked-carnivale.md`). `SetBlueMageActions` ruft RSR nicht.
  - Die Aktionsliste der Einstellungen zeigt dagegen jeden Blaumagier-Zauber mit Schalter, auch die außerhalb des Sets
    (in einer Gruppe ohne Namen, `RotationUpdater.GroupActions`). Das legt nahe, RSR könne sie nutzen.
- *Andere Werkzeuge:*
  - BossMod und WrathCombo lesen das Set nur.
  - WrathCombo setzt einen Zauber auf Klick in seinem Einstellungsfenster auf einen freien Platz.
  - UltimateCombo tauscht beim Schatzkarten-Tank sechs Plätze selbst, nur außerhalb des Kampfes, ohne Ziel und ohne
    laufenden Zauber.
  - Keines schreibt das Set im Kampf.
- *Upstream hatte einen Setzer* (seine Frage, ob ältere Versionen das konnten; Versionsgeschichte):
  - 82a3891d2 vom 19.12.2024: Jede Blaumagier-Rotation nannte ihre Zauber (`ActiveActions`), und RSR setzte sie als
    aktives Set (`SetBlueMageActions`). Die Einstellung hieß „Automatically set needed Blue Mage actions" und stand unter
    den Grundeinstellungen, ab Werk an. Die Liste der damaligen Grundrotation enthielt 1000 Nadeln.
  - 4f322f30d vom 18.09.2025 („BLU auto set hotfix"): Aufruf abgeschaltet, mit dem Kommentar „disabled for now while i
    figure out what is causing it to crash to desktop". Die Einstellung wurde unter neuem Namen ab Werk aus.
  - a09dc9257 vom 24.04.2026 (Umbau des Blaumagiers, `BLU_Reborn`): Setzer und Einstellung entfernt. Seitdem gibt es
    keine solche Einstellung mehr, weder unter Extras noch anderswo.
  - *Am alten Code sichtbare Absturzursachen* (Schluss, nicht im Spiel belegt):
    - Er übergab dem Client nur so viele Ids, wie die Rotation nannte. Der Client liest für das Set aber 24 Plätze
      (`ActionManager` führt 24, `FixedSizeArray24`) und hätte dann hinter dem Feld weitergelesen.
    - Er rief im Konstruktor der Rotation. Das ist beim Laden, ohne Prüfung auf Kampf und ohne Gewähr, dass es auf dem
      Spiel-Thread lief.
- *Widerspruch, aufgelöst durch Beobachtung (A970):* Code und Spielregel sagen, 1000 Nadeln geht nur im aktiven Set.
  Seine Beobachtung vom 03.11.2026 sagte etwas anderes. In vier Blaumagier-Sitzungen mit dem Messmittel (15.11.2026
  dreimal, 20.11.2026) stand das Set in der Spur, und keine Zeile „blue mage spell outside the active set“ – RSR wirkte
  keinen Zauber außerhalb des Sets. [Schätzung: Sein aktives Set enthielt den Zauber doch, wohl einmal gesetzt von
  Upstreams altem Setzer, während gespeicherte Sets und Hotbar etwas anderes zeigten; belegt ist nur das Ausbleiben.]
  Die beiden anderen Erklärungen – die Lesung liefert etwas anderes als erwartet, ein Weg umgeht die Prüfung – fand das
  Messmittel (Stufe 0) in keiner der vier Sitzungen.

**Synergien aus den Wirktexten** (Spielblätter; wo eine Wirkung über den Text hinaus angenommen ist, steht es dabei):

| Erzeuger | Zustand | Verbraucher | Wert gegen Schallwelle (210) | Bedingung, Grenze |
|---|---|---|---|---|
| Schwarzer Rösselsprung (18311) | Bind | Weißer Rösselsprung (18310): 400, setzt Slow | +190 je GCD | Danach im Wechsel: Schwarzer 400 gegen Slow, setzt Bind. Ein Kreislauf aus 400ern, solange Bind und Slow landen. Linie 20 Yalm. Bosse sind meist dagegen immun; gemessen wird, ob der Zustand landet |
| Schlechter Atem (11388), Eisstachel (11418, 50 % Chance) | Slow | Schwarzer Rösselsprung: 400 | +190 | Linie 20 Yalm; Bosse sind meist dagegen immun |
| Aqua-Atem (11390) | Dropsy | Hochstrom (11387): 220 statt 180, Lähmung 30 s; Schneesturm (18297): gefriert | Fläche | Rudel |
| Stimme des Widders (11419) | Deep Freeze 12 s | Ultravibration (23277): tötet gefrorene Gegner; Stimme des Drachen (11420): 400 | Rudel sofort tot | Ultravibration wirkt nicht auf höherstufige und „certain others" (Bosse). Stimme des Drachen spart 8 Yalm Innenkreis aus; der Widder trifft nur 6 Yalm. Der Drache trifft dieselben Gegner also nur nach einem Stellungswechsel, den RSR nicht macht |
| Petrifikation Stufe 5 (11414), geringe Chance | Petrification | Bohrkanone (11398): 600; Ultravibration | +390 | nur Gegnerstufe als Vielfaches von 5, nicht höher als die eigene |
| Eisiger Nebel (23267) + erlittener Treffer | Touch of Frost | Weißer Tod (23268): 400, Deep Freeze | +190 | Eisiger Nebel hält 5 s; jeder Treffer darin löst aus, auch eine Raidwide auf einen Schadensausteiler. Touch of Frost hält 15 s, Weißer Tod hat keine Wirkzeit und keine eigene Abklingzeit: bis zu sechs GCDs zu 400, +930 je 90 s („Eisiger Nebel vor einem Treffer“) |
| Verwirrung (11403, Stun 6 s), Bombenwurf (11396, 3 s), Spitze Zunge (11412, 4 s), Tatami-gaeshi (23266, 3 s) | Stun | Blankes Messer (11400): 450 | Verwirrung und zweimal Messer 900 gegen 630 | Messer reicht 3 Yalm. Für ihn nicht dafür in den Nahkampf gehen (CLAUDE.md, „Spielweise"). Gegner bauen Widerstand gegen Stun auf |
| Replikator (23286) | Lightheaded 5 s | Senfbombe (23279): Schaden über Zeit nur bei Lightheaded; Replikator selbst 400 beim ersten Mal | Fläche | Wiederholung macht immun |
| Mjam Mjam Matschkuchen (34569) | Begrimed | Großes Reinemachen (34570): Regen je Gegner, bis Potenz 300 | Erhaltung | Rudel, Tank allein |
| Barriere (23273), 30 % der max. HP erlitten | Auspicious Trance | Göttlicher Katarakt: 500, unter Tank-Mimikry 1000 | Tank | Bewegung oder eine andere Aktion beendet die Barriere |
| Schwinge des Urteils (34576), viermal | Winged Redemption 10 s | Mette marcato (34574): 440 statt 220 | +230 | Die Abklingzeit der Schwinge setzt sich dreimal zurück; die vierte trifft mit 400 und startet die Abklingzeit von 90 s |
| Pfeife (18309) | +80 % auf den nächsten physischen Zauber | Dreizack (23264, 3 × 150), Schwinge (dort nur zusammen mit Kribbeln), Messer gegen Stun | lohnt ab 263 Potenz | eigener GCD. Nicht mit Borstigkeit zusammen (Harmonized/Boost) |
| Kribbeln (23265) | +100 Potenz auf den nächsten physischen Zauber, selbst 100 Potenz | Dreizack (+100 je Treffer nach Spielerpraxis, Text nennt es nicht), Schwinge | Dreizack: +400 gegen 210 | eigener GCD, 2 s |
| Borstigkeit (11393) | +50 % auf den nächsten Zauber | Matra-Magie (800 unter DPS-Mimikry), Zauberatem (Schaden über Zeit), Göttlicher Katarakt | lohnt ab 420 Potenz | vor dem Gesang der Gemarterten unter „Verstärker (D4, D8)“ |
| Mondflöte (11415) | +50 % auf allen Schaden 15 s, dann 15 s nichts | Burst („Der Burst wartet“ unter „Mondflöte“) | mit Burst rund +5000 je Fenster (Blue Academy), ohne Burst −840 | „Sicherheit“ unter „Mondflöte“ |
| Einschüchtern (11411) oder Unheimliche Aura (11421), gemeinsame Abklingzeit 60 s | +5 % erlittener Schaden (Aura nur Magie, aber Fläche) | ganze Gruppe | Gruppenwert | 15 s, passt auf das Mondflöten-Fenster |
| Äther-Mimikry (18322) | DPS / Tank / Heiler | Matra-Magie ×2; Verschlingen 70 s, Katarakt 1000, Drachenkraft 40 %, Skiltron 100; Vitakupo 500, Gobhaut 250, Exuviation 300, Stotram heilt | Rolle | Ziel ist ein anderer Spieler der Rolle in Gruppe oder Allianz, nicht man selbst (Blatt 18322). Die Rolle wählt der Spieler; RSR liest sie (`IsTank`, `IsHealer`) |
| Totalabwehr (11417) | −40 % Schaden erlitten und ausgeteilt | Goblingruß (34563): 220, von vorn 320 | Tank | nur als Tank oder allein |
| Kampfinstinkt (23276) | +100 % Schaden und Heilung, hebt die Strafe der Totalabwehr auf | alles | ×2 | nur allein in Inhalten für mehrere Spieler |
| Wetter Regen, Schauer, Gewitter | – | Pitsche, patsche (34580): 1000 statt 500 | +500 | Wetter des Gebiets; RSR wartet nicht darauf (Stufe 2, „Bewusst nicht“), zählt es aber im Wert des Mondflöten-Fensters |
| eigener Chocobo in der Gruppe | – | Choco-Meteo (23284): 300 | Fläche | |
| Untote | – | Heiligenstrahl: 500, Fläche ohne Abschlag | +290 | nach „Füllreihenfolge (D5)“; das Lernen unter Stufe 2, „Heiligenstrahl gegen Untote“ |

**Ziel-Rotation nach Rolle** (Blue Academy 7.5, WrathCombo, BossMod; die Rolle aus der Äther-Mimikry):
- *DPS, Einzelziel:* Füllzauber Schallwelle. Gesang der Gemarterten erneuern; Zauberatem (eine Wirkung je Gruppe) oder
  Ewige Flammen (34579, eine je Gruppe, bis zum Kampfende). Gesang und Monddämmerung teilen sich einen Zustand („Bluten“).
  - Zermalmender Geist (23275, 400, 30 s) auf Abklingzeit, wo sein Rückstoß niemandem schadet (unter „Zauber mit
    Rückstoß“).
  - Schwinge des Urteils mit Pfeife und Kribbeln, dann Mette marcato.
  - Quasar (18324, 300 um den Spieler, 15 Yalm) und Gewissenstritt (18325, 300 um das Ziel) teilen 60 s Abklingzeit.
    Quasar geht vor, ab einem Gegner: gleiche Potenz, ohne Sprung. Gewissenstritt bleibt für ein Set ohne Quasar und für
    ein Ziel außerhalb der 15 Yalm, innerhalb der Sprunggrenze (`GapCloserAllowed`).
  - Alle 2 Minuten das Mondflöten-Fenster. Vorher: Pfeife, Kribbeln, Zermalmender Geist. Im Fenster: Gewissenstritt (J
    Kick), Dreizack, Monddämmerung (Nightbloom), Schwinge, Federregen, Pitsche, patsche, Schwinge, Schockschlag,
    Sterblichkeit (Being Mortal), Borstigkeit, Swiftcast, viermal Surpanakha, Matra-Magie, Phantomhast. Phantomhast
    kanalisiert in Waning weiter (Blue Academy: „the damage buff snapshots"). Swiftcast aus dieser Folge nimmt RSR nicht
    (unter „Bewusst nicht“).
  - WrathCombo hält die Burst-Zauber zurück, sobald Monddämmerung in höchstens 30 s bereit ist.
- *DPS, Rudel:* Hydrosog (23282) zieht zusammen. Stimme des Widders und Ultravibration räumen das Rudel ab (Blue
  Academy, UltimateCombo). Sonst Rösselsprung-Kreislauf, Elektrogenese (18298) und die Flächenzauber.
  - Gegen einzelne Dungeon-Bosse, die für Tod verwundbar sind: Rakete (Blue Academy, mit Liste der Bosse).
- *Tank:* Totalabwehr – auch allein unter Kampfinstinkt, der ihre Strafe aufhebt; endet beides, schaltet RSR die selbst eingeschaltete
  Totalabwehr wieder aus (A1849), weil sie bis zum erneuten Einsatz hält und dem Schadensblaumagier 40 % seines Schadens nimmt und ihm mehr
  Feindseligkeit gibt. Sie bleibt, solange ihn ein Gegner angreift und kein Tank der Gruppe lebt: Dann ist er der Tank. Eine von Hand
  eingeschaltete rührt RSR nicht an. Goblingruß als Füllzauber, solange das Ziel in 3 Yalm steht (unter Totalabwehr von vorn 320, sonst
  220, ohne Wirkzeit; Wirktext 34563), außerhalb Schallwelle; Verschlingen.
  - Vor Tankbustern Barriere und Drachenkraft; Katarakt, sobald er bereit ist.
  - Drachenkraft teilt 120 s Abklingzeit mit Matra-Magie und Engelspeise (Abklinggruppe 16; Wirktexte 23280, 23285,
    23272). Unter Tank-Mimikry mit Drachenkraft im Set und unter Heiler-Mimikry mit Engelspeise im Set geht Matra-Magie
    nicht (unter „Gemeinsame Abklingzeit mit Drachenkraft und Engelspeise“).
  - Einschüchtern; Schlechter Atem als Minderung; Mjam Mjam Matschkuchen und Großes Reinemachen zur Erhaltung.
- *Heiler:* Vitakupo, Weißer Wind, Engelspeise, Stotram (Heilung), Gobhaut, Exuviation (reinigt).
  - *Gruppenheilung, Reihenfolge* (A1295, A1712): Weißer Wind, wo er reicht, sonst Engelspeise, dann Weißer Wind, Stotram,
    Exuviation. Weißer Wind heilt jeden um die aktuellen LP des Wirkers (Wirktext 11406), für 1.500 MP und ohne Abklingzeit.
    Er reicht, wenn keinem Verletzten in seinen 15 Yalm mehr fehlt, als der Blaumagier gerade an LP hat. Nach einem großen
    Treffer, der auch ihn auf 30 % bringt, gibt er jedem nur 30 %; dann geht zuerst die Engelspeise (20 Yalm). Stünde er immer
    vorn, fiele sie erst, wenn die MP fehlen. Engelspeise heilt 400 und als
    Heiler dazu 200 je Tick über 15 s (Wirktext 23272), Stotram (15 Yalm) und Exuviation (6 Yalm) je 300, Exuviation ohne
    Heiler-Mimikry nur 50. Stotram ist als Heiler immer bereit; stünde es vor der Engelspeise, fiele diese als Heilung nie. Ohne Mimikry
    brächte Exuviation vor der Engelspeise ein Achtel der Heilung für denselben GCD. *Preis:* Die Engelspeise sperrt
    Matra-Magie und Drachenkraft 120 s; bei Bedarf der Gruppe geht die Heilung vor Schaden (Spielweise des
    Auftraggebers).
- *Bewusst nicht:*
  - Swiftcast im Fenster: Er bleibt für Engelsflüstern (18317, 10 s Wirkzeit) bereit, wie bei jedem Job, der
    wiederbelebt (Spielweise des Auftraggebers; Ausnahme: Der Spieler schaltet „Raise with Swiftcast or Dualcast“ aus).
    Blue Academy setzt ihn im Fenster für einen Zauber ohne Wirkzeit ein; diesen Gewinn nimmt RSR nicht. Im Kampf:
    Stirbt jemand in den 60 s nach einem Fenster, wirkt der Blaumagier Engelsflüstern sofort statt 10 s hart. Er belebt mit
    jeder Mimikry und ohne, sobald Engelsflüstern im Set liegt (Konzept 11, „Die Bezugsmenge: wer gilt als lebender Rezzer“).
  - Schlussstich, Selbstzerstörung, Assimilation (der Blaumagier stirbt; Assimilation bleibt hinter seinem Schalter,
    ab Werk aus).
  - Bestialischer Zorn (kostet laut Wirktext 50 % der maximalen LP): nur als Option für Spieler, die Schaden vor
    Sicherheit stellen, ab Werk aus (CLAUDE.md, „Spielweise"; Option „Use Wild Rage for damage“, A941). Auch mit Option
    nur, wenn nach seinen Kosten mehr LP bleiben, als die kritische Klasse umfasst (Konzept 07, „Gefährdungsklassen statt
    einer Kette von Kurzschlüssen“): Aus 51 bis 69 % LP blieben sonst 1 bis 19 %, und der nächste Treffer ohne Ansage
    tötete. Das Spiel lässt ihn auch darunter zu und lässt 1 LP übrig (consolegameswiki, „Wild Rage“, 31.12.2026). Er geht
    nicht unter Tank- oder Heiler-Mimikry (der Heiler ist die Rettung der Gruppe; A946) und nicht, solange
    `AreaDefenseDanger` einen Treffer auf ein Mitglied meldet; er geht vor dem Füller nur, wo seine Potenz über alle
    Ziele je Zeit die Schallwelle schlägt (`OverSonicBoom`). Preis, den die Option nennt: Ein Treffer, den nichts
    ankündigt, trifft danach einen Spieler, dem die Hälfte seiner maximalen LP fehlt.

**Rachestoß: Schaden aus niedrigen LP, ohne Preis** (Befund 20.11.2026, A941)
- Wirktext (Rachestoß, 18316): Potenz 50, „Potency is increased to 500 when your HP is below 20%“. Er kostet keine LP und
  hält den Spieler nicht unten; die Heil-GCDs laufen vor `GeneralGCD` (`CustomRotation_GCD.cs`, Heilzweig vor dem
  allgemeinen Zweig), also nimmt er nur einen GCD, den die Heilregel dem Schaden überlassen hat. Darum keine Option.
- Defekt, den das behebt: Upstreams Rotation verlangte effektive LP von höchstens 20 %, seine Einstellung
  (`ModifyRevengeBlastPvE`, a1013370d) LP über 20 % – beides zugleich gilt nie, er fiel nie.
- Regel: nur, solange die LP ohne Schild unter dem Anteil liegen, den sein Text nennt (`TryStatedHealthBelow`; das Spiel
  prüft die LP, ein Schild hebt sie nicht), und nur, wo die erhöhte Potenz je Zeit den Füller schlägt (Carnivale-Faktor
  des Ziels eingerechnet). Ohne Zahl im Text fällt er nicht.
- Keine Folge aus Bestialischem Zorn: Er brächte den Spieler aus 51 bis 69 % LP unter die Schwelle, doch dort geht er nicht,
  weil danach der nächste Treffer tötet (Ziel-Rotation, „Bewusst nicht“).
- *Optionen:* (0) Nullvariante: Upstreams Bedingungen – höchstens 20 % und zugleich über 20 %, er fällt nie. (A) Gebaut:
  unter dem Anteil aus seinem Text, wo die Potenz je Zeit den Füller schlägt. (B) Ohne Vergleich mit dem Füller: gegen
  ein Ziel, das gegen Rachestoß weniger nimmt als gegen den Füller (Carnivale-Faktor), verlöre er. *Abwägung im Kampf:*
  (A) stärkt: 500 statt des Füllers in einem GCD, den die Heilregel dem Schaden überlassen hat. Schwäche: Er greift nur
  unter 20 % LP. Chance: Die Schwelle steht im Wirktext. Bedrohung: keine für die Sicherheit, er hält niemanden unten.
  (0) verschenkt ihn, (B) verliert gegen einen ungünstigen Faktor. Es überwiegt (A). *Falsifikation:* (1) *Kein Defekt:*
  widerlegt – er fiel nie. (2) *Option falsch:* Er nähme der Heilung einen GCD; widerlegt, der Heilzweig läuft vorher.
  (3) *Ausgeliefert, und nichts ändert sich?* Über 20 % LP.

**Minderung: Stumpfsinn, Kraftfeld, Absichern** (Befund 20.11.2026, A943)
- *Stumpfsinn (Addle, 7560):* „Lowers target's physical damage dealt by 5% and magic damage dealt by 10%“. Der
  Blaumagier legt es in beiden Abwehrzweigen über dieselbe Regel wie jeder andere Magier (`UseAddle`, zentral auf
  `CustomRotation`: vor vorhergesagtem Schaden oder auf einem Rudel erneuert, sonst wenn der Abwehrzweig offen ist und
  das Ziel es nicht trägt; Konzept 02, „Magische Fernkämpfer (SMN · RDM · PCT · BLM)“, „Identisch in allen vier“);
  Beschwörer, Rotmagier, Piktomant und Schwarzmagier rufen denselben Helfer.
- *Kraftfeld (34575):* 10 s „either Physical Vulnerability Down or Magic Vulnerability Down“, je 50 % weniger
  erlittener Schaden dieser Art, eigene Abklingzeit. Welche der beiden Wirkungen kommt, sagt der Text nicht (unbelegt).
  Trifft die gezogene Wirkung die Schadensart des angekündigten Treffers nicht, mindert Kraftfeld nichts; es zählt
  deshalb nicht als sichere Minderung. Es steht im Abwehrzweig für Einzelziele nach Drachenkraft, auf den Spieler
  selbst – derselbe Zweig, der für einen Tankbuster auf ihn öffnet.
- *Absichern (18306):* lenkt den Schaden, der dem Spieler gilt, 12 s auf ein Mitglied in 10 Yalm, „Does not activate with
  certain attacks“ ohne Liste. Bewusst nicht: Es verschiebt Schaden auf einen anderen, dessen Überleben RSR nicht
  vorhersagt, und welche Angriffe es nicht deckt, sagt keine Quelle (CLAUDE.md, „Spielweise“: Sicherheit der Gruppe).
- *Optionen:* (0) Nullvariante: Kraftfeld nie – ein Tankbuster auf den Spieler trifft ohne die Möglichkeit von 50 %
  weniger. (A) Gebaut: Stumpfsinn über die Regel aller Magier, Kraftfeld im Einzelabwehrzweig nach Drachenkraft,
  Absichern nie. (B) Kraftfeld als sichere Minderung: Zieht es die falsche Art, verließe sich die Abwehr auf eine
  Minderung, die nichts mindert. (C) Absichern unter Tank-Mimikry: Der Schaden ginge auf ein Mitglied, dessen Überleben
  RSR nicht vorhersagt. *Abwägung im Kampf:* (A) stärkt: Stumpfsinn wie bei jedem Magier, Kraftfeld als Zugabe am
  Tankbuster. Schwäche: Welche Art Kraftfeld zieht, ist unbelegt. Chance: Derselbe Zweig öffnet für jeden Tankbuster auf
  den Spieler. Bedrohung: Absichern bleibt ungenutzt, auch wo es einen Tod verhindern könnte. (0) lässt die Zugabe
  liegen, (B) überschätzt den Schutz, (C) verschiebt das Risiko. Es überwiegt (A). *Falsifikation:* (1) *Kein Defekt
  ohne Kraftfeld:* widerlegt – ohne Eintrag im Zweig fiele es nie. (2) *Option falsch:* die zufällige Art; deshalb zählt
  es nicht als sicher. (3) *Ausgeliefert, und nichts ändert sich?* Ohne Kraftfeld im Set und ohne Tankbuster auf den
  Spieler.

**Angriffs- und Kontrollzauber** (Befund 20.11.2026, A944). Wirktexte aus `ActionId.resx`, Wirk- und
Abklingzeiten aus dem Blatt (xivapi v2, 20.11.2026).
- *Geiststoß (Mind Blast, 11394):* 200 auf alle Gegner um den Spieler (6 Yalm), jeder weitere 50 % weniger, dazu
  Paralyse; 1 s Wirkzeit. Ein Flächenfüller wie die übrigen: in der Füllregel, wo `OverSonicBoom` ihn vorn sieht.
- *Rubin-Dynamo (Ruby Dynamics, 34571):* 220 im Kegel (12 Yalm), 2 s Wirkzeit, 30 s Abklingzeit, teilt sie mit
  Barriere (23273) und Zermalmendem Geist (23275). Sein Wirktext nennt keinen Abschlag für weitere Gegner: 440 bei zweien, 660
  bei dreien, mehr als jeder Flächenfüllzauber (220 mit halbem Abschlag, 440 bei dreien). Die gemeinsame Abklingzeit nimmt, wer über die Ziele mehr
  Potenz bringt (A1712): Zermalmender Geist mit 400 auf einem Ziel, Rubin-Dynamo ab zwei Gegnern im Kegel und überall, wo der
  Rückstoß den Zermalmenden Geist sperrt („Zauber mit Rückstoß“). Allein auf ein einzelnes Ziel geht Rubin-Dynamo nie, weil
  seine Wirkzeit länger ist als die der Schallwelle.
- *Gemeinsame Abklingzeit mit der Barriere* (A946): Unter Tank-Mimikry und mit der Barriere im Set nehmen Zermalmender
  Geist und Rubin-Dynamo die 30 s nur, wenn innerhalb ihrer Abklingzeit kein Tankbuster auf den Spieler angekündigt ist
  (`TankbusterOnMeWithin`); sonst bliebe dem Tank für den Treffer keine Barriere. Ohne Ankündigung (kein Modul, kein
  gemessener Wirkbeginn) geht der Schaden vor – sonst läge die Abklingzeit im Trash ungenutzt; der Preis: Ein
  Tankbuster, den nichts ankündigt, trifft ohne Barriere.
- *Bewusst nicht:*
  - Laserauge (34577): 220 um das Ziel (8 Yalm) und 5 Yalm Rückstoß für alle Gegner darin – der Rückstoß zerstreut das
    Rudel, auf das sein Flächenwert zählt; auf ein Ziel schlägt ihn die Schallwelle (2 s gegen 1 s Wirkzeit).
  - Eichelbombe (11392): Schlaf auf Ziel und Umgebung; der erste Treffer weckt, und RSR plant keine Kontrolle (Konzept
    14, „Antwort“, Zeile „Hilfsaktionen“). Schlaf (25880) dagegen nutzt RSR zentral, um einen gegnerischen Zauber zu
    stoppen (`StopEnemyCast`, A944).
- *Apokalypsis und Sterblichkeit* teilen 120 s Abklingzeit; welche der beiden geht, steht unter „Kanäle: Phantomhast und
  Apokalypsis“.
- *Gemeinsame Abklingzeit mit Drachenkraft und Engelspeise:* Matra-Magie bringt unter Tank- und Heiler-Mimikry 8 × 50 =
  400 statt 210, also 190 Potenz je 120 s, knapp 2 % des Füllschadens dieser Zeit (48 GCDs × 210). Dafür fehlten dem Tank
  bis zu 120 s die 40 % der Drachenkraft und dem Heiler die Engelspeise (400 auf alle, dazu 200 je Tick über 15 s). Sie
  geht deshalb dort nicht, solange der jeweilige Zauber im Set liegt. *Optionen:* (0) Matra-Magie immer; (A) gebaut:
  zurückhalten; (B) wie bei der Barriere nur bei angekündigtem Tankbuster zurückhalten. (B) trägt bei 30 s Abklingzeit;
  über 120 s reicht keine Ansage: Ein Wirkbeginn liegt Sekunden vorher, und ein Tankbuster in den nächsten zwei Minuten
  ist im Bosskampf die Regel. *Preis:* 190 Potenz je zwei Minuten. Unter DPS-Mimikry (800, mit Borstigkeit 1200) und
  ohne Mimikry geht sie wie bisher.
- *Zauber mit Rückstoß:* Zermalmender Geist (10 Yalm, 400), Proteische Welle (18296, 15 Yalm, 220 im Kegel) und
  Verfluchung des Wassers (23283, 10 Yalm, 200, stößt auch Gruppenmitglieder) nennen den Rückstoß im Wirktext, ebenso
  Laserauge, Rotation (34564, 110 um den Spieler, stößt auch Gruppenmitglieder 10 Yalm) und Nieser (11383, 20 Yalm).
  - *Regel:* Gegen einen Gegner mit Bossrang gehen sie. Gegen jeden anderen nur, wenn der Blaumagier allein kämpft und
    nur dieser eine Gegner da ist. Was laut Wirktext auch Mitglieder stößt, geht nie mit einem lebenden Mitglied in der
    Gruppe.
  - *Grund im Kampf:* Der Rückstoß trägt einen Gegner des Rudels aus den Flächen aller, aus der Reichweite der
    Nahkämpfer und vom Tank weg; er braucht rund zwei Sekunden zurück [Schätzung: Laufgeschwindigkeit 6 Yalm je
    Sekunde]. Zermalmender Geist gewinnt dagegen 190 Potenz auf den Füllzauber, bei zwei Gegnern 70 auf einen
    Flächenzauber (330), und ab drei Gegnern bringt der Flächenzauber (440) mehr.
  - *Preis:* Auf einen einzelnen Gegner ohne Bossrang in der Gruppe fehlen 190 Potenz je 30 s. Ob sich ein Gegner mit
    Bossrang stoßen lässt, ist unbelegt; Blue Academy wirkt Zermalmenden Geist im Bosskampf in fünf der
    sieben Öffner.
- *Perpetueller Strahl (18314), dann Blankes Messer:* Der Strahl (220, 3 s Wirkzeit) betäubt 1 s und übergeht den
  Betäubungswiderstand; Blankes Messer (1 s Wirkzeit, 3 Yalm) trifft ein betäubtes Ziel mit 450 statt 220. Trägt die
  Folge, bringt sie 670 Potenz in 5,5 s, 122 je Sekunde gegen 84 der Schallwelle; trägt sie nicht, 440 in 5,5 s, 80 je
  Sekunde – 22 Potenz weniger als der Füllzauber in derselben Zeit.
  - *Ob sie trägt,* entscheidet der Zeitpunkt, zu dem das Spiel die Betäubung am Ziel prüft; die Blattzeiten ergeben
    Gleichstand, keine Quelle nennt ihn, WrathCombo kombiniert beide (Werkzeugquelle, e34e8b8). RSR misst es deshalb
    selbst: Ein Messer nach dem Strahl, das weder kritisch noch direkt trifft, liegt nach dem gemessenen Schaden je Potenz
    näher an 450 oder an 220. Nach zwei Fehlschlägen ohne Erfolg geht die Folge in dieser Sitzung nicht mehr.
  - *Wann:* im Rang der Füllzauber mit ihrem Wert je Zeit, also gegen ein Ziel; ab zwei Gegnern bringt ein
    Flächenzauber mehr. Nur wenn der Spieler schon in 3 Yalm steht und das Ziel die Folge überlebt. Nach dem Strahl geht
    das Messer vor jedem anderen Angriffszauber, weil die Betäubung nur 1 s hält.
  - *Optionen:* (0) nie, bis ein Mitschnitt entscheidet: verschenkt 38 Potenz je Sekunde in jedem Nahkampf, falls sie
    trägt; (A) gebaut: messen und danach entscheiden; (B) immer. *Preis von (A):* zweimal 22 Potenz je Sitzung, falls sie
    nicht trägt, und kein Webplatz während des Strahls – eine Fähigkeit geht bis zu 3 s später.
- *Optionen der Abklingzeit der Barriere:* (0) Nullvariante: Zermalmender Geist und Rubin-Dynamo nehmen die 30 s ohne
  Bedingung – vor einem angekündigten Tankbuster bliebe dem Tank keine Barriere. (A) Gebaut: nur ohne angekündigten
  Tankbuster auf den Spieler innerhalb der Abklingzeit. (B) Unter Tank-Mimikry mit der Barriere im Set nie: Im Trash
  läge die Abklingzeit ungenutzt. *Abwägung im Kampf:* (A) stärkt: Die Barriere steht für jeden angekündigten Tankbuster
  bereit, sonst fällt der Schaden. Schwäche: Ein Tankbuster, den nichts ankündigt, trifft ohne Barriere. Chance:
  BossMod-Modul und gemessener Wirkbeginn kündigen an. Bedrohung: ein Kampf ohne Modul. (0) kostet die Barriere am
  Tankbuster, (B) den Schaden im Trash. Es überwiegt (A). *Falsifikation:* (1) *Kein Defekt:* widerlegt – ohne Bedingung
  liegt die Barriere am angekündigten Tankbuster auf Abklingzeit. (2) *Option falsch:* die Schwäche, benannt. (3)
  *Ausgeliefert, und nichts ändert sich?* Ohne Tank-Mimikry, ohne die Barriere im Set und ohne Ankündigung.

**Mjam Mjam Matschkuchen und Großes Reinemachen: Erhaltung des Tanks aus dem Rudel** (Befund 20.11.2026, A942)
- Wirktexte: Mjam Mjam Matschkuchen (34569) 100 Potenz auf Ziel und Umgebung, jeder weitere 50 % weniger, dazu Begrimed
  (10 Potenz je Tick, 9 s). Großes Reinemachen (34570) 220 auf alle nahen Gegner, jeder weitere 50 % weniger; je Gegner
  mit Begrimed ein Stapel Spick-and-span (Regen 50, mit den Stapeln bis 300, 15 s; weitere Stapel verlängern nicht),
  Begrimed endet.
- *Regel:* Großes Reinemachen, sobald ein Gegner in Reichweite die eigene Begrimed trägt und die Stapel unter der
  Höchstzahl liegen, die das Statusblatt nennt (`Status.MaxStacks`; Upstream hielt sie als feste 6). Mjam Mjam
  Matschkuchen nur unter Tank-Mimikry, nur mit Großes Reinemachen im Set und auf Stufe, nur auf mehr als einen Gegner
  (sonst bringen zwei Füller mehr Schaden und das Regen nur einen Stapel), und nur, solange Spick-and-span fehlt oder
  vor dem Ende von Mjam Mjam Matschkuchen und Großes Reinemachen ausläuft. Beide stehen nach Göttlichem Katarakt im
  Zweig für Hilfe und Schwächung. Die Setverbesserung nimmt zu einem von beiden im Set den anderen auf; einer allein
  wirkt nicht.
- *Im Kampf:* Der Tank-Blaumagier vor einem Rudel aus drei Gegnern gibt zwei GCDs mit 200 (dazu höchstens ein Tick
  Begrimed je Gegner mit 10 Potenz, weil Großes Reinemachen im nächsten GCD Begrimed beendet) und 440 Potenz statt
  zweier Flächenfüller mit je 440, also 210 bis 240 Potenz weniger, und erhält Regen mit bis zu drei Stapeln für 15 s;
  gegen einen einzelnen Boss ändert sich nichts. Ob Begrimed jeden getroffenen Gegner trifft oder nur das Ziel, ist
  unbelegt (der Wirktext sagt „Afflicts target“); trifft es nur das Ziel, gibt Großes Reinemachen einen Stapel.
- *Nicht als DPS:* Ohne Tank-Mimikry trägt das Regen keinen Druck, und zwei GCDs mit 100er-Einstieg schlagen die
  Flächenzauber nicht; Großes Reinemachen geht dort nur, wenn Begrimed schon liegt.
- *Unbelegt:* wie die Heilwirkung mit den Stapeln wächst (der Text nennt nur 50 bis 300); die Regel hängt nicht daran.
- *Optionen:* (0) Nullvariante: Upstream mit fester Höchstzahl 6 und ohne Bedingungen für Mjam Mjam Matschkuchen. (A)
  Gebaut: unter Tank-Mimikry, beide im Set, mehr als ein Gegner, Stapelgrenze aus dem Statusblatt. (B) Auch als
  Schadensausteiler: zwei GCDs mit 100er-Einstieg ohne Druck, den das Regen tragen müsste. (C) Auch gegen einen Gegner:
  Zwei Füller brächten mehr, und das Regen hätte einen Stapel. *Abwägung im Kampf:* (A) stärkt: Regen mit bis zu drei
  Stapeln für 15 s auf dem Tank im Rudel. Schwäche: 210 bis 240 Potenz weniger je Paar. Chance: Die Höchstzahl folgt dem
  Blatt. Bedrohung: Trifft Begrimed nur das Ziel, gibt es einen Stapel. (0) hält eine Zahl ohne Quelle, (B) und (C)
  zahlen Schaden ohne Erhaltung. Es überwiegt (A). *Falsifikation:* (1) *Kein Defekt ohne Regel:* nicht gemessen, ob
  ohne das Regen ein Tank fiel; die Regel steht als Erhaltung des Tanks, ihr Preis ist benannt. (2) *Option falsch:* die
  Bedrohung, unbelegt. (3) *Ausgeliefert, und nichts ändert sich?* Gegen einen Boss allein, ohne Tank-Mimikry und mit
  nur einem der beiden im Set.

**Ewige Flammen: eine Wirkung, die bis zum Tod brennt** (Befund 20.11.2026, A940). Die Ziel-Rotation nennt Ewige Flammen;
ohne Regel fehlt in jedem längeren Kampf sein Schaden über Zeit.
- *Wirktext und Blatt:* 40 Potenz je Tick, „Only one effect inflicted by this action can be active at a time", wirkt nur
  im Kampf und endet mit ihm; der Status (3643, „Flames will continue to burn until death", im Blatt dauerhaft) hat keine
  Dauer. Ein Tick alle 3 s (`DotTickTracker.TickMs`). Denselben Satz „only one effect" trägt nur noch Zauberatem; über
  alle Jobs keine weitere Aktion (Wirktexte, 20.11.2026) – die Regel sitzt deshalb beim Blaumagier.
- *Regel:* Ewige Flammen geht auf das Ziel, wenn seine Ticks bis zum geschätzten Tod mehr Potenz bringen, als der
  Füllzauber in der Zeit brächte, die Ewige Flammen belegt: Potenz × (Lebenszeit ÷ Tick) gegen die Füllpotenz je GCD,
  weil Ewige Flammen (2 s) wie die Schallwelle (1 s) je einen GCD belegt – Zeit ist je Zauber die längere von Wirkzeit
  und GCD, wie in der Füllreihenfolge; beides aus den Wirktexten, der gemessene Schaden je Potenz kürzt sich heraus. Trägt schon ein anderer
  lebender Gegner die eigene Wirkung, zieht sie nur um, wenn das Ziel um diesen Betrag mehr Ticks vor sich hat als
  der Träger – sonst kostet jeder Zielwechsel einen GCD und nimmt dem Träger seine Ticks. Ist die Lebenszeit des
  Ziels unbekannt, zählt sie als lang, wie beim Rösselsprung und dem Messer; ist die des Trägers oder des Ziels beim
  Umzug unbekannt, bleibt die Wirkung, wo sie ist. Träger ist jeder lebende Gegner, auch ein Boss, den RSR für eine Phase nicht
  angreift (`LivingEnemies`, A1850): Der Wirktext lässt nur eine Wirkung zu, und wer sie auf einen Zusatzgegner legt, nimmt sie dem Boss
  samt den Verstärkern, unter denen sie gewirkt wurde.
- *Reihenfolge:* nach dem Gesang der Gemarterten und Zauberatem, die mehr Potenz je Tick bringen und ablaufen; vor dem
  Füllzauber.
- *Eine Wirkung je Zauber, auch bei mehreren Blaumagiern:* Trägt ein lebender Gegner Ewige Flammen oder Zauberatem eines
  anderen Blaumagiers, wirkt RSR den Zauber nicht. Blue Academy, wörtlich (24.12.2026): „Only one player maintains it -
  others will overwrite it.“ Ohne die Regel legten zwei Blaumagier ihn abwechselnd übereinander, jeder für einen GCD.
  Stirbt der Träger oder läuft die fremde Wirkung ab, geht der eigene.
  *Unter Totalabwehr nicht, solange ein anderer Blaumagier in der Gruppe lebt* (A1712): Beide halten die Verstärker, unter
  denen sie gelegt wurden, also auch die 40 % weniger Schaden der Totalabwehr [Schätzung: aus „Snapshots all active buffs“
  geschlossen, nicht gemessen]. Ein Tank, der zuerst legt, sperrte sie allen anderen: bei Ewigen Flammen 24 statt 40 Potenz je
  Tick, über zehn Minuten 4.800 gegen 18.000 aus Mondflöte und Borstigkeit. Blue Academy: „NOT tanks“. Unter Kampfinstinkt, also
  allein, gilt die Sperre nicht. *Preis:* Hat der andere Blaumagier den Zauber nicht im Set, brennt er nicht. Ebenso bleibt der eigene Zauberatem auf seinem
  Träger, bis er abläuft oder der Träger fällt: Der Wirktext lässt nur eine Wirkung zu, und jedes Ziel ohne sie hätte
  sonst im Rudel jeden GCD einen neuen verlangt. *Preis:* Wirkt der Kegel von Zauberatem doch auf mehrere Gegner
  zugleich, bleibt ein später hinzugekommener ohne ihn.
- *Verstärker beim Legen:* Ein Schaden über Zeit hält die Verstärker, unter denen er gelegt wurde, über seine ganze Dauer
  (Blue Academy, wörtlich, 24.12.2026: „Snapshots all active buffs at application time“ für Ewige Flammen; Zauberatem
  „deals 120 potency every three seconds (2,400 potency per minute), rising to 3,600 when applied under Bristle“).
  - *Borstigkeit* geht vor Zauberatem und Ewige Flammen, wenn ihr halber Zuschlag auf die Ticks bis zum Ablauf oder Tod
    mehr bringt als der Füllzauber in ihrem GCD: +1200 gegen 210 bei Zauberatem über 60 s, bei Ewige Flammen ab elf
    Ticks (33 s).
  - *Mondflöte:* Beide warten auf ein geplantes Fenster wie eine Fähigkeit (unter „Mondflöte“) und zählen in seinem Wert.
    Zauberatem, der sonst in Waning abliefe, wird in den letzten GCDs von Waxing erneuert.
  - *Ewige Flammen neu legen:* Brennt sie schwächer verstärkt, als sie jetzt gelegt werden könnte, legt RSR sie in Waxing
    neu, wenn der Zuwachs über die Ticks bis zum Tod die GCDs dafür übersteigt. Ohne Verstärker gelegt bringt sie in Waxing
    unter Borstigkeit 50 Potenz mehr je Tick; die zwei GCDs, deren Füllzauber Waxing ebenfalls hebt (630 Potenz), sind
    nach 13 Ticks (39 s) wieder drin. Über zehn Minuten sind es 18.000 statt 8.000 Potenz. Ohne geschätzten Tod des Ziels
    bleibt sie liegen. Wie stark sie gelegt wurde, merkt sich RSR; nach einem Neustart des Plugins
    ist es unbekannt, und sie bleibt liegen.
- *Im Kampf anders:* Gegen einen Boss trägt Ewige Flammen vom zweiten GCD an bis zum Ende; über zehn Minuten sind das
  200 Ticks, 8.000 Potenz für einen GCD. Ein Gegner, der stirbt, bevor sich der GCD bezahlt macht, bekommt ihn nicht.
- *Setverbesserung* (A945): Ist Ewige Flammen gelernt und fehlt im Set, nimmt sie ihn nach den Kettenpartnern und vor
  den Zaubern mit Abklingzeit auf, nur auf einen freien Platz oder den eines Füllers, den RSR nicht wirkt. Grund: Er
  macht sich ab etwa sechs Ticks bezahlt (Schallwelle 210 gegen 40 je Tick), also auf jedem Ziel, das länger als
  rund 18 s lebt; ob er auf ein Ziel geht, entscheidet die Regel im Kampf, der Platz kostet sonst nichts. Als
  Schaden über Zeit ist er kein schlichter Füller (`IsPlainFiller` liest „over time“ als Bedingung) und macht später
  keinem anderen Zauber Platz.
- *Gegenthese:* „Ewige Flammen lohnt nur im Boss" – trifft die Regel, weil sie an der Lebenszeit rechnet, nicht an der
  Gegnerart.
- *Optionen:* (0) Nullvariante: keine Regel – in jedem längeren Kampf fehlt der Schaden über Zeit. (A) Gebaut: auf das
  Ziel, wenn die Ticks bis zum Tod den Füller in der belegten Zeit schlagen, Umzug nur bei mehr Ticks. (B) Immer am
  zweiten GCD, gleich wie lange das Ziel lebt: Ein Gegner, der vor sechs Ticks stirbt, kostet einen GCD. (C) Gebaut: unter
  Borstigkeit und im Fenster der Mondflöte, wo es sich rechnet (*Verstärker beim Legen*). *Abwägung im Kampf:* (A) mit (C)
  stärkt: gegen einen Boss 8.000 bis 18.000 Potenz über zehn Minuten für zwei bis vier GCDs. Chance: Die geschätzte
  Lebenszeit trennt kurze Ziele. Bedrohung: Eine unbekannte Lebenszeit zählt als lang. (0) verliert den Schaden, (B) GCDs
  an kurzen Zielen. *Falsifikation:* (1) *Kein Defekt:* widerlegt – die Ziel-Rotation nennt Ewige Flammen, ohne Regel fiel
  sie nie. (2) *Option falsch:* Hielte das Spiel die Verstärker nicht über die Dauer, kostete jedes Legen einen GCD der
  Borstigkeit und einmal das Neulegen; Blue Academy belegt es für beide Zauber. (3) *Ausgeliefert, und nichts ändert
  sich?* Ohne Ewige Flammen gelernt und gegen Ziele, die vor sechs Ticks sterben.

**Wert statt Reihenfolge** (die Behebung von D1, D3 bis D5 und D8 bis D10 als Klasse,
„Ursachen am alten Code: Befund vor Stufe 1“; Stufe 1, gebaut mit A507):
- *Schaden je Potenz:* RSR misst ihn an den eigenen Treffern, im Effekt-Handler, der jeden Treffer sieht.
  - Es zählen Zauber, deren Wirktext genau eine Potenz ohne Bedingung nennt: kein „increased", kein Schaden über Zeit,
    keine Mehrfachtreffer. Gemessen am Hauptziel, der Betrag geteilt durch die Potenz.
  - Mittel über die Treffer desselben Jobs auf derselben Stufe im selben Gebiet, neu bei einem Wechsel (A1763). Ohne den Job
    trüge ein Jobwechsel auf gleicher Stufe im selben Gebiet – Kreszentia, eine PvP-Karte zweimal hintereinander – die Treffer des
    vorigen Jobs weiter, und weil summiert und nicht gealtert wird, bis zum nächsten Gebiets- oder Stufenwechsel. Kritische, Direkttreffer und die
    Buffs, unter denen auch der Füllzauber fiele, sind darin; genau das braucht der Vergleich.
  - So steuert es sich nach Stufe, Ausrüstung, Stufensynchronisation und Kampfinstinkt nach.
- *Füllschaden:* Schaden je Potenz mal die Potenz der Schallwelle aus dem Wirktext, je GCD; ohne Schallwelle im Set die
  der Wasserkanone.
- *1000 Nadeln:* der feste Schaden aus dem Wirktext, höchstens die HP der Gegner in seiner Reichweite (er wird geteilt),
  gegen den Füllschaden über seine Wirkzeit. Ohne Messung geht er nicht.
- *Raketenwerfer, Dimensionsverschiebung:* der Anteil aus dem Wirktext mal die HP aller erreichten Gegner, gegen den
  Füllschaden über die Wirkzeit. Beim Raketenwerfer ist der Anteil das Mittel der vier zufälligen Anteile im Text.
- *Geringe Chance:* unter „Zauber mit geringer Chance“. Der Raketenwerfer nennt keine und geht nach Wert.
- *MP:* Der Raketenwerfer kostet 2.500 MP, Todesstufe 5 1.500 (Blatt 18313, 18312); vier Raketenwerfer in 10 s leeren den Vorrat.
  Beide gehen nur, wenn danach bleibt, was „MP, Minderung und Unterbrechung“ als Vorrat führt: Engelsflüstern (nur in der
  Gruppe), Weißer Wind und ein Füllzauber, je nachdem, was im Set liegt (A1712). Sonst stirbt jemand, während der Blaumagier die MP
  für die Wiederbelebung erst zurückholt.
- *Höhere Stufe:* Ein Zauber, dessen Wirktext „Has no effect on enemies whose level is higher than your own" trägt,
  geht nicht gegen einen Gegner höherer Stufe. Maßgeblich ist der Satz, nicht die Art des Schadens: 1000 Nadeln macht
  festen Schaden, trägt den Satz aber nicht (Wirktext 11397) und geht nach Wert, auch gegen einen höherstufigen Gegner –
  beim Aufleveln der einzige Fall, in dem er lohnt.
- *Gelernte Immunität:*
  - Landet ein solcher Zauber auf einer Gegnerart ohne Schaden, ohne Zustand und ohne Fehlschlag (Miss), ist die Art
    dagegen immun. RSR sperrt die Klasse für diese Art bis zum Ende der Sitzung. Ein Fehlschlag ist die geringe Chance
    und sperrt nicht. Die Meldung „Unverwundbar“ ist so die Antwort auf die Immunität der Art; sie sperrt nur dann
    nicht, wenn das Ziel einen Zustand der Unverwundbarkeit trägt, also eine Phase des Kampfes durchläuft.
    Ultravibration lernt für sich: Kreios ist gegen Tod und festen Schaden immun und fällt gefroren doch daran (Konzept 22,
    „Kontrollketten im Satz“), ein wirkungsloser Zauber der Klasse sagt über sie also nichts, und umgekehrt.
  - Ebenso für Zustände, auf zwei Wegen. Meldet das Spiel für einen gesetzten Zustand vollen Widerstand (Effektarten 52
    und 55), widersteht die Art ihm. Trifft ein Zauber mit Schaden, ohne dass der Zustand landet, den sein Wirktext ohne
    Chance verspricht, und ohne Widerstandsmeldung und Unverwundbarkeit, gilt die Art ebenso als widerstehend. Eine
    Kette, die den Zustand braucht, beginnt gegen sie nicht mehr (Rösselsprünge).
  - Ausgenommen ist ein Zustand, dessen Wirktext sagt, dass er bei wiederholter Anwendung nachlässt, bis das Ziel eine
    Weile immun ist (Lightheaded aus Replikator): Sein Widerstand sagt nichts über die Art.
  - Effektart 20, die Meldung, dass ein Zustand ohne Wirkung blieb, zählt nicht als Widerstand. Ob sie Widerstand oder
    einen schon liegenden stärkeren Zustand meldet, ist unbelegt. Als Widerstand gelesen, sperrte ein Irrtum die Kette
    für die ganze Sitzung; ungelesen kostet er einen Zauber.
  - Sitzung statt Datei: Die Tabellen auf Platte tragen Revision und Quarantäne (Konzept 13,
    „Gelernte Tabellen über Spielversionen: Revision, Absicherung, Anzeige“). Hier kostet ein Irrtum einen Zauber je Art
    und Sitzung. Im Masked Carnivale gelten zuerst die Widerstände aus dem Blatt (Konzept 22,
    „Die Kontrollfelder bedeuten Immunität“).
- *Füllreihenfolge (D5):* Schallwelle ist der Füllzauber. Ein anderer Zauber ohne eigene Abklingzeit geht vor ihr nur,
  - wenn er mindestens zwei Gegner trifft und über sie mehr Potenz je Zeit bringt (Potenz über die Ziele aus dem
    Wirktext; Zeit ist die längere von Wirkzeit und GCD), oder
  - wenn er auf einem Ziel mehr Potenz je Zeit bringt, ohne länger zu wirken. Eine längere Wirkzeit kostet Webraum für
    die vielen Fähigkeiten des Blaumagiers; darum ist Schallwelle (1 s) bei Blue Academy, WrathCombo und BossMod der
    Füllzauber, auch gegen Flammensturm mit 220 in 2 s.
  - Steht sein verstärkender Zustand schon auf dem Ziel (Bind, Slow, Stun, Petrifikation, Deep Freeze), gilt die
    verstärkte Potenz, und er geht vor ihr.
  - Ohne Schallwelle im Set lässt `OverSonicBoom` jeden Zauber durch; dann entscheidet allein der Wert je Zeit.
  - Im Masked Carnivale zählt jede Potenz mit dem Faktor des Ziels für den Zauber (Konzept 22,
    „Schwäche und Immunität der Stufe“).
  - Schlagen mehrere Zauber die Schallwelle, geht der mit dem höchsten Wert je Zeit, bei Gleichstand der frühere der Liste.
    Bei drei Gegnern steht ein Flächenzauber mit 220 und halbem Abschlag (440) vor Heiligenstrahl (300). Ohne den Rang
    ging der erste der Liste.
  - Tötet die Kette aus Stimme des Widders und Ultravibration, geht der Widder vor diesem Rang: zwei GCDs räumen das Rudel
    ab, statt dass jeder Flächenzauber, der die Schallwelle schlägt, ihn verdrängt.
  - Heiligenstrahl geht damit ab drei Gegnern (100 je Gegner gegen 210), soweit kein stärkerer Flächenzauber im Set
    ist; auf einem Ziel erst, wenn RSR dessen Art als untot gelernt hat (Stufe 2). Perpetueller
    Strahl (220 in 3 s) geht nie allein als Füllzauber, nur mit Blankem Messer danach (unter „Angriffs- und
    Kontrollzauber“).
- *Verstärker (D4, D8):*
  - Pfeife nur vor einem physischen Zauber, der damit über einen Füllzauber kommt: vor dem Dreizack (dreimal 150, +80 %:
    +360 gegen 210). Nicht vor dem Gesang der Gemarterten, einem magischen Zauber.
  - Kribbeln vor dem Dreizack, ohne Bedingung an den letzten GCD: Kribbelns eigener Status sperrt es sonst (D8).
  - *Beide vor jeder Schwinge des Urteils* (A1712), wo beide im Set liegen und der Dreizack nicht vorher dran ist: Pfeife,
    Kribbeln, Schwinge bringen (300 + 100) × 1,8 + 100 = 820 in drei GCDs gegen 300 + 2 × 210 = 720, die vierte 1.000 gegen 820,
    zusammen rund 480 je 90 s. Verstärkte Pfeife die 100 von Kribbeln nicht mit – belegt ist das nur am Dreizack –, blieben
    740 gegen 720. Einer allein lohnt nicht: Kribbeln 500 gegen 510, Pfeife 540 gegen 510. Blue Academy: „pairing each with
    Whistle and Tingle is a gain over using Sonic Boom between Reprobations“. In Waxing gehen die Würfe unverstärkt: Die drei GCDs eines
    verstärkten Wurfs bringen 273 Potenz je GCD, der bloße Wurf 300, und die Verstärker schöben die übrigen Würfe aus dem Fenster. Liegt einer
    der beiden Verstärker, geht der Wurf vor den übrigen Schadenszaubern, damit kein anderer physischer Zauber ihn verbraucht.
  - Reihenfolge Pfeife, Kribbeln, Dreizack, sobald der Dreizack in so vielen GCDs bereit ist, wie Verstärker fehlen.
  - Beide nur, wenn ein Gegner in der Reichweite des Zaubers steht, für den sie gehen (Dreizack 3 y, A1603; Schwinge 25 y). Wer aus der Ferne wirkt, legte sie sonst in jeder
    Wirkdauer neu, ohne dass der Dreizack folgte: je Mal zwei GCDs für 100 Potenz statt zweimal 210. Das gilt auch vor der Mondflöte. *Preis:* Beim
    Herankommen beginnen die Verstärker erst am Ziel; der Dreizack fällt bis zu zwei GCDs später, aber nie unverstärkt.
  - Borstigkeit bleibt vor dem Gesang (550 über die Dauer, +50 %: +275 gegen 210). Der Gesang wartet nur auf den Status
    der Borstigkeit, nicht auf den der Pfeife.
- *Bluten: Gesang, Ätherfunken und Monddämmerung* (A1712) setzen denselben Zustand; der spätere Zauber löscht die Ticks des
  früheren (Blue Academy, FAQ; `StatusID.Bleeding_1714` bei allen dreien).
  - *Gesang und Ätherfunken* gehen nicht über eine eigene laufende Monddämmerung (75 je Tick über 60 s gegen 50 über 30 s): Kurz nach ihr
    gewirkt, tauschten sie bis zu 1.500 Potenz gegen 500. Sie zählen nur die Ticks, bis Monddämmerung bereit ist, und gehen, wenn
    das mehr bringt als der Füllzauber. Die Grenze gilt nur, solange das Ziel in den 10 Yalm der Monddämmerung steht: Wer aus der Ferne
    wirkt, kann sie nicht setzen, und der Gesang bleibt sein Bluten.
  - *Monddämmerung* geht im Mondflöten-Fenster auch über einen laufenden Gesang. Außerhalb ist Warten und Überschreiben gleich
    viel wert (1.900 durch 120 s sind 16 Potenz je Sekunde, der Gesang bringt 17).
  - *Im Wert des Fensters* zählt von den dreien nur der stärkste.
- *Eisiger Nebel vor einem Treffer* (A1712): Er geht, wenn ein angekündigter Treffer den Spieler in den 5 s nach seiner Wirkzeit (2 s)
  erreicht, oder solange ihn ein Gegner angreift, weil dessen Autoangriffe in 5 s treffen (Tank, allein); danach Weißer Tod statt des
  Füllzaubers, solange Touch of Frost hält, auch auf einen schon gefrorenen Gegner. *Bilanz:* sechsmal 190 mehr als Schallwelle, ein
  GCD für den Nebel, also +930 je 90 s. *Preis:* Bleibt der Treffer aus oder schluckt ihn eine Barriere ganz [Schätzung: „if damage is
  taken“], sind 210 Potenz verloren. Er mindert nichts, geht also hinter jeder Abwehr und Heilung.
- *Tatami-gaeshi (D9):* Laut Blatt setzt es Stun für 3 s; die Rotation führt es als Stun-Zauber mit Stun als Zustand auf
  dem Ziel (`IsStunSpell`, `TargetStatusProvide`, A507). Im Masked Carnivale sperrt es die Einstellung
  „Don't use Stun actions on immune enemies" (ab Werk aus) gegen Gegner, die Stun abwehren (welche das sind: Konzept 22,
  „Die Kontrollfelder bedeuten Immunität“).

**Mondflöte** (D2, D7; Stufe 1, gebaut mit A507; seine Regel, mit der Wahrscheinlichkeit gewichtet):
- *Wert:* Das Fenster geht, wenn der Zuschlag auf das, was in Waxing fällt, den Verlust durch Waning übersteigt.
  - Zuschlag und beide Dauern stehen im Wirktext der Mondflöte (+50 %, 15 s, 15 s).
  - In Waxing fällt jeder Schadenszauber im Set mit eigener Abklingzeit länger als der GCD, der spätestens einen GCD vor
    dem Ende von Waxing bereit ist, dazu Zauberatem, Gesang der Gemarterten und Ewige Flammen, wo sie dort gelegt würden.
    Gezählt wird die ganze Potenz aus dem Wirktext: jeder Treffer (Dreizack 3 × 150, dazu Pfeife und Kribbeln im Set;
    Matra-Magie 8 × 100 unter DPS-Mimikry), die volle Surpanakha-Kette (nur mit allen Ladungen), der Schaden über Zeit
    bis zum Ablauf oder Tod, Pitsche, patsche mit 1000 bei Regen, Schauer oder Gewitter. Phantomhast und
    Apokalypsis zählen mit allen Ticks und ohne GCD, weil sie über das Ende von Waxing hinaus laufen („Kanäle: Phantomhast
    und Apokalypsis“). Teilen sich zwei die
    Abklingzeit (Gewissenstritt und Quasar, Federregen und Eruption, Monddämmerung und Beide Enden, Schockschlag und
    Bergsprenger; Wirktexte), zählt nur der stärkere.
  - Zauber mit Wirkzeit zählen nach Potenz je GCD, bis die GCDs von Waxing voll sind; für die übrigen der Füllzauber.
  - Verlust: der GCD der Mondflöte und die GCDs in Waning, je mit der Potenz des Füllzaubers; dazu, was in Waning
    stillsteht (bereit, aber gesperrt) und was bis zum Fenster gehalten wird, je mit seiner Potenz durch seine Abklingzeit
    mal die Zeit.
  - *Das beste statt des ersten Fensters:* RSR rechnet diesen Wert für einen Beginn jetzt und für jeden GCD innerhalb der
    Länge von Waxing. Ein späterer Beginn zählt um den Anteil weniger, den er vom Zyklus kostet (die längste Abklingzeit
    im Set). Die Flöte geht, wenn jetzt am meisten bringt und das Fenster im Plus liegt; sonst ist sie geplant.
  - *Einzeln warten:* Ist das Fenster geplant, wartet eine bereite Fähigkeit nur, solange die Wartezeit kürzer ist als der
    Zuschlag mal ihre Abklingzeit (bei 60 s also 30 s, bei 30 s 15 s) und sie das vor dem Tod des Ziels keinen Einsatz
    kostet (`HoldCostsUse`). Sonst geht sie sofort.
  - *Modell* (`moon_flute_model.py`, 60 bis 600 s Kampf, ein Ziel, ohne kritische Treffer und Bewegung): gegen das erste
    lohnende Fenster im Mittel 4,8 % mehr Schaden mit ganzem Set, 2,1 % ohne 120-s-Zauber, 1,3 % mit drei Zaubern, in
    keiner gerechneten Kampflänge weniger. Für den Träger von Zauberatem 4,7 bis 13,4 % im Mittel, im schlechtesten Kampf
    2,9 % weniger: Dort fällt die letzte Erneuerung kurz vor das Kampfende. Mit Zauberatem kommt die Flöte so jede Minute, wie Blue
    Academy es verlangt.
  - Kampfende: Ist der Gegner, den RSR angreift (`HostileTarget`, wie `HoldCostsUse`), der letzte in Reichweite und
    seine korrigierte Restzeit bekannt, zählt nur die Zeit bis dahin. Eine Mondflöte kurz vor dem Ende kostet dann nur
    ihren eigenen GCD.
  - Sagt BossMod in Waxing eine Downtime voraus, geht kein Fenster.
- *Der Burst wartet:* Ist die Mondflöte geplant (Wert und Sicherheit erfüllt, weder Waxing noch Waning), wartet jeder
  Schadenszauber mit eigener Abklingzeit, der Beginn der Surpanakha-Kette und der Schaden über Zeit nach der Regel unter
  „Mondflöte“ (*Einzeln warten*).
  - Vorher gehen Pfeife und Kribbeln, wenn der Dreizack in Waxing bereit ist; sie fallen so nicht in die Waxing-GCDs.
    Ohne Dreizack geht dort Borstigkeit vor, wenn in Waxing Zauberatem, Ewige Flammen oder Matra-Magie unter
    DPS-Mimikry folgt: Die Flöte verbraucht sie nicht (Blue Academy setzt in beiden ungeraden Öffnern Borstigkeit, Flöte,
    dann den verstärkten Zauber; Spielerquelle).
  - Ist die Flöte fällig und kann nicht wirken – der Spieler bewegt sich durch ihre 2 s Wirkzeit –, endet das Warten,
    sobald es mehr kostet, als das Fenster bringt: Jede gehaltene Fähigkeit kommt um die gehaltene Zeit später zurück,
    über einen langen Kampf ein Anteil eines Einsatzes je Sekunde ihrer Abklingzeit. Dann gehen alle ohne Flöte.
- *Sicherheit* (Option „Moon Flute only when it is safe", ab Werk an; seine Regel als Voreinstellung). Die Mondflöte
  geht nur, wenn alles davon zutrifft:
  - in einer Gruppe nicht unter Tank- oder Heiler-Mimikry: 15 s Waning ohne Abwehr und ohne Heilung. Allein gilt das nicht (A1712): Niemand
    sonst hängt an ihm, die Tank-Mimikry ist dort die übliche Wahl (Blue Academy, „Solo“), und ob er Waning übersteht, sagt sein eigener
    Verlauf unten;
  - kein Mitglied in der kritischen Klasse (Konzept 07, „Gefährdungsklassen statt einer Kette von Kurzschlüssen“) und
    keine angesagte Fläche, die eines hineinbrächte (`AreaDefenseDanger`, Konzept 08,
    „Die Abwehrsperren: allgemeine Schranke, Sonderregeln je Job“);
  - die eigene Gesundheit, mit ihrem gemessenen Verlauf über Waxing und Waning fortgeschrieben, bleibt über der
    kritischen Klasse;
  - BossMod sagt in Fensterlänge keinen Tankbuster auf ihn voraus und keine Raidwide, die nach dem größten Flächentreffer
    dieses Kampfs ihn oder ein Mitglied in die kritische Klasse brächte; solange der Kampf noch keinen gemessen hat, sperrt jede (A1712).
    *Grund:* Das Fenster dauert rund 30 s, und in einem Boss mit Modul liegt darin meist eine Raidwide [Schätzung, nicht über die
    Module gezählt]. Sperrte jede, ginge die Flöte dort selten, ohne Modul aber ungehindert, und es fehlten rund 5.000 Potenz je
    Fenster. Als größter Flächentreffer zählt, was ungemindert am meisten nahm und jedes lebende Mitglied traf; eine ausweichbare Fläche, in der
    nur einer stand, sagt nichts über die nächste Raidwide. Ein Treffer, den alle überleben, braucht den Blaumagier in Waning nicht: Ihm fehlen dort 15 s Stumpfsinn, Heilung und
    Engelsflüstern. *Preis:* Ist die Raidwide größer als jede davor, steht er ihr in Waning ohne diese drei gegenüber.
  - Gemessen wird die Wahrscheinlichkeit am Gesundheitsverlauf, an der Ansage und an der Zeitleiste von BossMod. Ohne
    Modul bleiben die ersten beiden; eine Raidwide, die nur die Zeitleiste kennt, sieht RSR dann nicht voraus.
  - Ein Tankbuster auf einen anderen Tank hält die Flöte nicht: Dem Tank fehlt in Waning nur Stumpfsinn des
    Blaumagiers (5 % weniger physischer, 10 % weniger magischer Schaden), den seine eigene Abwehr und die der Heiler
    tragen; dagegen steht der Gewinn des Fensters.
  - Hält sie wegen der Sicherheit, steht der Grund einmal je Wechsel im `DefenseTrace.log`, und der Burst wartet nicht.
  - Verworfen: „allein nur unter Kampfinstinkt und mit voller Gesundheit". Kampfinstinkt wirkt laut Wirktext nur in
    Inhalten für mehrere Spieler; die Bedingung sperrte die Flöte im Masked Carnivale ganz. Volle Gesundheit sagt nicht,
    ob in Waning Schaden kommt; das sagt der Verlauf, allein wie in der Gruppe.
- *Kanäle: Phantomhast und Apokalypsis.* Beide sind Fähigkeiten, die der Spieler im Stehen kanalisiert; jede weitere Aktion,
  jeder Schritt und jede Drehung beendet sie.
  - *Was sie bringen:* Beide treffen jede Sekunde einmal, jeden Gegner vor dem Spieler gleich hart. Phantomhast: fünfmal 200 in
    5 s, dazu 600 (50 % weniger ab dem zweiten Gegner) durch den zweiten Druck vor dem Ende. Apokalypsis: im Mittel zehnmal
    140 in 10 s, also 1400 je Gegner in der Linie. Den Tickabstand nennt kein Wirktext; gemessen an öffentlichen
    FFLogs-Berichten (31.12.2026): Ticks von Phantomhast bei 0,5, 1,5, 2,4, 3,5 und 4,5 s nach dem Druck, von Apokalypsis im
    Sekundentakt, neun bis elf je vollem Kanal. Die Höhe eines Ticks passt zu 140 (Median ohne kritische Treffer 1.743 gegen 2.467 der
    Schallwelle mit 210). XIV in the Shell rechnet ebenso.
  - *Über das Ende von Waxing:* Ein Kanal, der in Waxing beginnt, läuft in Waning weiter und behält den Zuschlag bis zum
    letzten Tick. Gemessen: von 20 Läufen von Apokalypsis, die Waning erreichten, liefen elf die vollen 10 s; bei
    Phantomhast, 1,6 bis 2,5 s vor Waning gedrückt, fällt in keinem der sechs Läufe mit Ticks auf beiden Seiten die Höhe
    nach dem Wechsel um das Drittel, das der Zuschlag ausmacht. Blue Academy sagt dasselbe („the damage buff snapshots“). Am Ende von Waxing kostet ein Kanal deshalb
    keinen GCD: In Waning wirkt der Spieler ohnehin nichts.
  - *Regel in Waxing:* Als letzte Aktion, sobald der nächste Füllzauber und danach ein Webplatz (gemessen, `WeaveLimit`) nicht mehr vor
    das Ende von Waxing passen, geht Apokalypsis, sonst Phantomhast. Der Webplatz gehört dazu, weil ein Kanal, der den letzten Augenblick
    verpasst, ganz ausfällt (2100), ein Füllzauber weniger dagegen 315 kostet. Früher geht nur Phantomhast, und nur wenn der zweite Druck noch in Waxing fällt, mehr
    bringt als die Füllzauber der Kanalzeit (600 gegen zweimal 210) und bis dahin nichts Stärkeres bereit wird. Sind
    beide bereit, trägt so ein Fenster beide.
  - *Regel ohne Fenster:* Phantomhast geht als letzte der Fähigkeiten, weil er alle anderen 5 s aufhält. Apokalypsis
    geht, wenn seine Ticks über die Gegner der Linie mehr bringen als alles, was er verdrängt: Sterblichkeit im Set, die
    Füllzauber der 10 s und was in dieser Zeit bereit wäre, je mit seiner Potenz durch seine Abklingzeit mal der Wartezeit.
    Auf einen Gegner heißt das: mit Sterblichkeit im Set nein (1400 gegen 800 + 840), ohne sie ja (1400 gegen 840), wenn
    nichts anderes bereitliegt; ab zwei Gegnern in der Linie meist ja.
  - *Sterblichkeit* geht in Waxing erst als letzte Aktion, wenn Apokalypsis im Set liegt und mehr bringt: Steht der Spieler
    dann nicht, geht sie, mit demselben Zuschlag. Sie ist eine Fähigkeit und steht bei den Fähigkeiten, nicht unter den
    Zaubern mit GCD, wo sie jeden Einsatz auf den Platz eines GCDs legte.
  - *Sicherheit:* Apokalypsis beginnt nicht, während ein Flächenangriff angekündigt ist (`AreaHitAnnounced`), nicht auf ein
    laufendes Rudel (`DamageAreaSettled`) und zählt nur die Ticks, die die Gegner nach ihrer geschätzten Restzeit erleben. Muss der
    Spieler weg, geht er; der Kanal endet, und der Verlust sind die restlichen Ticks. RSR hält ihn dafür nicht fest: Heilung,
    Abwehr, Unterbrechung und Wiederbelebung gehen durch (Konzept 03, „Kanäle halten, solange sie nützen“), und
    die Bewegungssperre gilt nur mit der Einstellung dafür.
  - *Option* „Use Apokalypsis where it deals more than what it holds back“, ab Werk an: Der Wert ist gerechnet und am Spiel
    gemessen; wer nie 10 s stehen will, schaltet sie aus und behält Sterblichkeit.
  - *Optionen, abgewogen:* (0) Apokalypsis nie wirken: Wer sie statt Sterblichkeit im Set hat, verschenkt 120 s lang
    560 Potenz auf einen Gegner, am Ende eines Fensters 2100. (A) Immer auf Abklingzeit: verliert mit Sterblichkeit im Set
    240 auf einen Gegner und hält bis zu zehn Fähigkeiten auf. (B) Nur am Ende von Waxing: verschenkt das Rudel. (C) gewählt:
    Wert gegen Verdrängtes, in Waxing am Ende. Phantomhast sofort bei Bereitschaft (D) blockiert ein Drittel von Waxing für
    jede andere Fähigkeit.
  - *Gegenthesen:* *Blue Academy nennt Sterblichkeit den sichereren Zauber.* Der Grund dort ist das Stehen; die Regel prüft
    Ansage und Bewegung vor dem Druck, und unterbrochen schlägt Apokalypsis am Ende von Waxing Sterblichkeit ab dem
    sechsten Tick (6 × 140 gegen 800). *Kein Defekt* – widerlegt: RSR drückte Apokalypsis nie, und Phantomhast fiel als
    dritte Fähigkeit mitten in Waxing. *Ausgeliefert, und nichts ändert sich* – trifft zu, wo Apokalypsis nicht im Set
    liegt oder der Spieler ständig läuft; die Folge von Phantomhast wirkt in jedem Set mit ihm. Wie lange ein Kanal lief, steht für
    Apokalypsis in `DefenseTrace.log`.
  - *Preis:* Am Ende von Waxing geht der Kanal vor einer Fähigkeit, die in denselben letzten Augenblicken bereit ist; sie
    wartet dann Waning ab. Trägt ein Fenster beide Kanäle, hat das nächste nach 60 s keinen, weil beide 120 s laden; Blue Academy
    verteilt sie auf zwei Fenster. Der Unterschied ist klein: Der zweite Druck von Phantomhast bringt 600, die Füllzauber seiner Zeit 420.
- *Diamantrücken (D7):* Laut Wirktext wechselt er aus Waxing sofort in Waning und macht 10 s unbeweglich, bei −90 %
  Schaden. RSR nimmt ihn am Ende von Waxing nur, wenn die eigene Gesundheit über Waning fortgeschrieben in die kritische
  Klasse fiele (`WaxingNocturneWillEnd`, `PlayerFallsInWaning`); dann wiegt der Schaden schwerer als die Bewegung. Sonst
  beendete er Waxing bis zu zwei GCDs früher, und der Spieler könnte in Waning keiner Fläche ausweichen.
- Für Spieler, die Schaden vorziehen, schaltet die Option die Sicherheitsbedingungen ab; Wert und Diamantrücken bleiben.

**Alle gelernten Zauber nutzen: das Set** (seine Vorgabe):
- Gelernt ist ein Zauber, wenn `UIState.IsUnlockLinkUnlockedOrQuestCompleted` seinen `UnlockLink` bestätigt. RSR prüft
  das schon in `ActionBasicInfo`; WrathCombo liest es ebenso.
- *Verbessern statt ersetzen* (Stufe 3, gebaut mit A509): RSR nimmt dem Spieler nichts, was er selbst drückt. Heilung,
  Abwehr, Bewegung, Mimikry, Wiederbelebung, Unterbrechung, Provokation und jeder Zauber mit einem Zusatzeffekt bleiben
  im Set. Ersetzt wird nur, was RSR auf dieser Stufe nachweislich nicht oder schlechter wirkt:
  - *Ersetzbar* ist ein Schadenszauber ohne eigene Abklingzeit, dessen Wirktext genau eine bedingungslose Potenz und
    keinen Zusatzeffekt nennt, wenn er weder der beste Füllzauber auf einem Ziel noch der beste auf mehreren ist; dazu
    ein Zauber mit festem Schaden (1000 Nadeln), der den Füllschaden nach Messung nicht schlägt (Stufe 1). Der beste
    Füllzauber auf einem Ziel weicht Schallwelle, wenn sie mehr Potenz je Sekunde bringt (Wasserkanone: 200 in 2 s
    gegen 210 in 1 s, die GCD-Länge als Untergrenze).
  - Ein Abklingzauber im Set bleibt: Welchen er dort haben will, ist seine Wahl.
  - *Hinzu kommen*, in dieser Reihenfolge, auf freie oder ersetzbare Plätze: Schallwelle als Füllzauber, wenn sie fehlt;
    die Partner der Ketten, deren einer Teil schon im Set steht (Dreizack mit Pfeife und Kribbeln, Schwinge mit Mette,
    Stimme des Widders mit Ultravibration, ein Rösselsprung mit dem anderen, Replikator mit Senfbombe, Matra-Magie und
    Zauberatem je mit Borstigkeit, Mjam Mjam Matschkuchen und Großes Reinemachen je mit dem anderen, A942); Ewige Flammen, wenn gelernt
    (A945); dann gelernte Schadenszauber mit Abklingzeit aus Abklinggruppen ohne Vertreter im Set, nach Potenz je
    Sekunde. Gezählt wird die ganze Potenz wie im Fenster der Mondflöte (alle Treffer, Ladungen, Schaden über Zeit),
    abzüglich des Füllzaubers in den GCDs, die der Zauber belegt; wer danach nichts bringt, kommt nicht hinein.
  - *Was draußen bleibt:* Findet ein gelernter Zauber mit Wert keinen Platz, nennt `DefenseTrace.log` ihn mit dem Grund
    seines Werts, einmal je Stand. So zeigt die Spur, ob das Set oder die Rotation Schaden verschenkt (A1512).
  - Ein Platz wird nur überschrieben, wenn sein Zauber nicht abklingt; UltimateCombo tauscht ebenso nur bereite Zauber.
  - *Sein Set ist seine Entscheidung:* Ändert der Spieler das Set selbst (ein gespeichertes Set geladen, ein Zauber von
    Hand gesetzt), schreibt RSR in dieser Sitzung nicht mehr hinein. Im Masked Carnivale schreibt der Verbesserer nie;
    Grund dort: Konzept 22, „Masked Carnivale: die Stufe und ihre Gegner“.
- *Schreiben* nur unter diesen Bedingungen:
  - außerhalb des Kampfes, ohne Ziel, ohne laufenden Zauber und ohne vorgemerkte Aktion, wie UltimateCombo; das gilt
    auch bei ausgeschaltetem RSR (unter „Option“);
  - auf dem Spiel-Thread, aus dem Frame-Update der Rotation, nie aus einem Konstruktor;
  - Platz für Platz über `AssignBlueMageActionToSlot`, den Weg, den WrathCombo (auf Klick) und UltimateCombo (für den
    Schatzkarten-Tank) im Betrieb nutzen; RSRs ClientStructs führt dieselbe Signatur. Nicht über `SetBlueMageActions`:
    Daran stürzte Upstreams Setzer vermutlich ab (unvollständiges Feld, „Upstream hatte einen Setzer“);
  - eine Änderung je Frame; im nächsten Frame liest RSR den Platz zurück. Steht der Zauber nicht dort, hat das Spiel
    abgelehnt, etwa in einem Inhalt, der den Wechsel verbietet: Dann schreibt RSR in diesem Gebiet nichts mehr.
  - Jede Änderung steht im `DefenseTrace.log` mit Platz, altem und neuem Zauber und Grund.
- *Option* „Improve the Blue Mage set from your learned spells" in der Rotation, ab Werk an (seine Vorgabe „nutze alle
  gelernten spells optimal aus"). Seine gespeicherten Sets im Zauberbuch bleiben; ein Klick stellt sein Set wieder her.
  Die Hotbar bleibt unberührt. Die Verbesserung läuft auch bei ausgeschaltetem RSR (A576; Konzept 03, „Vierte
  Invariante").
- *Bedrohung:* Ein Absturz beim Schreiben. Dagegen: der im Betrieb erprobte Weg, nur außerhalb des Kampfes, ein Platz je
  Frame, Rücklesen. Ob das Spiel einen Platz mit einem abklingenden Zauber ablehnt oder den Zauber verwirft, ist nicht
  belegt; RSR überschreibt einen solchen Platz nicht.
- *Masked Carnivale:* Konzept 22 – die Stufe und ihre Gegner aus den Blättern, der Satz je Stufe aus den Stufenführern,
  Schwäche und Immunität der Stufe in Kampf und Satz.

**Stufen:**
- *Stufe 0, Messung* (gebaut mit A506):
  - `DefenseTrace.log` schreibt das aktive Set des Blaumagiers, sobald es sich ändert.
  - Es schreibt jede eigene Blaumagier-Aktion, die landet, obwohl sie nicht im gelesenen Set steht; Folgezauber über
    ihren Grundplatz ausgenommen.
  - Das entscheidet seinen Hinweis zu 1000 Nadeln.
- *Stufe 1, Defekte* (gebaut mit A507): D1, D3 bis D5 und D8 bis D10 nach „Wert statt Reihenfolge"; D2 und D7 nach
  „Mondflöte". Messmittel im `DefenseTrace.log`: „moon flute comes" mit Fensterwert, Gewinn und Verlust; „moon flute
  held" mit dem Sicherheitsgrund, einmal je Wechsel; „damage per potency: first measure" je Stufe und Gebiet; „state
  resisted", „state did not land" und „fixed or lethal spell without effect" je gelernter Gegnerart.
- *Stufe 2, Synergien* (gebaut mit A508; jede Kette prüft, ob ihr Zustand landet, über `OwnHitWatch`):
  - *Rösselsprung-Kreislauf, Pfeife und Kribbeln vor dem Dreizack:* mit Stufe 1 (A507).
  - *Schwinge des Urteils → Mette marcato:* Unter Winged Redemption geht Mette (440) vor allem anderen der Abklingzeiten.
  - *Borstigkeit → Matra-Magie:* nur unter DPS-Mimikry (achtmal 100: +400 für einen GCD von 210); ohne sie achtmal 50,
    +200, weniger als der GCD. Nicht, solange die Mondflöte kommt; in Waxing geht sie.
  - *Replikator → Senfbombe:* Replikator nur auf ein Ziel ohne Lightheaded, auf dem sein letzter Treffer den
    Zustand gesetzt hat (400 statt 220); danach Senfbombe auf das Ziel unter eigenem Lightheaded (Schaden über Zeit,
    15 s), nicht zweimal hintereinander. Lightheaded nutzt sich laut Wirktext ab („Repeated use"); ein Ziel, auf dem er
    nicht mehr landet, ist für eine Weile immun, seine Art nicht. Darum je Ziel, nicht je Art, und nur für die Frist, nach der auch ein
    abgenutzter Stun wieder landet (60 s, Konzept 08; für Lightheaded selbst nicht gemessen, A1548). Danach geht ein neuer Versuch;
    landet der Zustand wieder nicht, traf er mit 220 statt 210 des Füllzaubers und kostete nichts, nur in Sets mit einem stärkeren
    Füllzauber die Differenz.
  - *Stimme des Widders → Ultravibration:* Widder nur, wo Ultravibration töten kann: Ziel nicht höherer Stufe, Art nicht
    als immun gegen die Klasse gelernt, Deep Freeze auf der Art nicht als widerstanden gelernt. Die gelernte Immunität
    sperrt Ultravibration; ohne die Bedingung am Widder bliebe sie bereit, und der Widder ginge jeden GCD.
  - *Stun → Blankes Messer:* Verwirrung (6 s Stun, kein Schaden, zwei Messer: 900 gegen 630), Tatami-gaeshi (220, 3 s,
    ein Messer) oder Bombenwurf (200, 3 s), nur wenn der Spieler schon in Messerreichweite (3 Yalm) steht, das Ziel
    nicht betäubt ist, noch betäubt werden kann (`StunWatch`) und Stun und ein Messer überlebt. Gewöhnlich als Tank-
    Mimikry im Nahkampf; RSR bewegt niemanden dafür.
  - *Petrifikation Stufe 5 → Bohrkanone, Ultravibration:* unter „Use Low Chance abilities" (Wirktext: geringe Chance),
    nur mit einer der beiden im Set nach zwei Zaubern ohne Wirkung in Folge nicht mehr gegen diese Art.
    Die Zielprüfung liest „Enemy level must be a multiple of 5" aus dem Wirktext, für Todesstufe 5 ebenso.
  - *Heiligenstrahl gegen Untote:* RSR lernt Untote je Art am Treffer: Liegt der Schaden näher an der erhöhten Potenz
    (500) als an der einfachen (100), gemessen am Schaden je Potenz, ist die Art untot; dann geht der Strahl auch auf
    einem Ziel vor Schallwelle. Es zählt nur ein Treffer, der weder kritisch noch direkt ist: Die Schwelle liegt beim
    Dreifachen des mittleren Schadens je Potenz, und ein kritischer Direkttreffer in Waxing unter Borstigkeit
    erreichte sie ohne Untote [Schätzung der Faktoren: 1,5 × 1,25 × 1,5 × 1,5 = 4,2], ein gewöhnlicher Treffer unter
    beiden Verstärkern höchstens das 2,3-Fache. Gelernt wird nur, wo er schon fiel. Eine Probe je Art, um Untote zu
    finden, geht nicht: Sie kostet auf einem Ziel 110 Potenz, und wie oft eine Art untot ist, sagt kein Blatt.
  - *Bewusst nicht:* Pitsche, patsche wartet nicht auf Regen (das Wetter wechselt nach Spielstunden, Warten kostete den
    Einsatz); Aqua-Atem → Hochstrom bleibt Flächenwert (180 bzw. 220 in 2 s schlägt Schallwelle nur auf mehreren
    Zielen).
  - *Immunität lernen nur aus Zaubern mit HP-Schaden:* Rakete, Raketenwerfer, Dimensionsverschiebung und Schweifschraube
    beantworten eine verfehlte Chance mit einem Fehlschlag. Verhängnis, Todesstufe 5, Petrifikation und Ultravibration
    setzen einen Zustand oder töten; wie das Spiel dort eine verfehlte Chance meldet, ist nicht belegt, also lehren sie
    nichts. Die gelernte Immunität sperrt aber die ganze Klasse (Schluss: Eine Art, gegen die Prozentschaden nichts
    tut, ist meist auch gegen Tod immun).
- *Stufe 3, Set* (gebaut mit A509): „Verbessern statt ersetzen"; dazu im Masked Carnivale Konzept 22,
  „Satz je Stufe aus den Stufenführern“ (A627) und „Schwäche und Immunität der Stufe“ (A647).

**Zauber mit geringer Chance** (Einstellung „Use Low Chance abilities“, ab Werk an, A1513):
- *Quellen:* Trefferquoten, die Spieler gemessen haben (Blue Academy, FAQ, Stand 03.11.2026): Todesstufe 5 90 %, Rakete
  67 %, Verhängnis 33 %, Schweifschraube 15 %; Limited-Job-Data nennt dieselben, für Schweifschraube 10 %. Der Wirktext
  sagt bei allen nur, die Chance sei gering. Wer gegen einen dieser Zauber immun ist, ist es laut Blue Academy gegen
  alle.
- *Reihenfolge* (A1712):
  - *Todesstufe 5*, weil sie fast immer trifft und alle Gegner in 6 Yalm nimmt. Sie teilt die Abklingzeit mit Ultravibration
    (Wirktexte 18312, 23277) und lädt 180 s, Ultravibration 120 s: Nach ihr fehlt die Kette aus Stimme des Widders und
    Ultravibration drei statt zwei Minuten. Liegt die Kette im Set und lässt sich ein Gegner in Reichweite einfrieren und
    töten, geht deshalb die Kette; Todesstufe 5 bleibt für die Gegner, die nicht gefrieren.
  - *Verhängnis* vor Rakete, wenn der Rest des Kampfes so lang ist, dass Rakete ihn in den 15 s von Verhängnis und einem GCD
    nicht auf einen Füllzauber halbiert – sieben Halbierungen, also gut das Hundertfache eines GCDs. Rakete nimmt immer nur die
    Hälfte dessen, was noch da ist; allein gegen einen anfälligen Boss mit den LP von 300 Füllzaubern braucht sie acht Treffer,
    bei 67 % rund zwölf Zauber, gut 30 s. Verhängnis trifft im Mittel beim dritten Zauber und tötet nach 15 s, zusammen gut 22 s,
    und überspringt die Phasen dazwischen (Blue Academy, „Why Doom Instead of Missile?“). Davor geht Rakete, bis sie an dieser Art einmal
    getroffen hat: Gegen einen immunen Boss lehrt sie die Immunität im ersten Zauber, Verhängnis verlöre dort acht bis neun GCDs; gegen einen
    anfälligen kostet das im Mittel anderthalb Zauber, und der Treffer nimmt die Hälfte. Den Rest des Kampfes misst RSR an den LP des
    Ziels durch den gemessenen Füllschaden je Sekunde mal der Zahl lebender Mitglieder; die Hochrechnung aus dem LP-Verlauf taugt dafür
    nicht, weil ein Raketentreffer sie halbiert. *Gegenquelle:* Dieselbe Seite nennt es
    im FAQ für Dungeons und Raids zu unzuverlässig; dort ist der Rest des Kampfes kürzer, weil alle Schaden machen.
  - Sonst *Rakete*: Im ersten Zauber bringt sie im Mittel so viel wie Verhängnis (ein Drittel der LP), aber sofort.
  - *Schweifschraube* und Verhängnis gegen kürzere Kämpfe nur ohne Rakete im Set.
- *Wert:* Jeder geht nur, wo die LP, die er nehmen kann, den gemessenen Füllschaden seiner Wirkzeit übersteigen. Damit
  endet die Rakete von selbst, wenn die halben LP des Ziels weniger sind als ein Füllzauber. Verhängnis braucht ein
  Ziel, das seine 15 s überlebt. Rakete geht auf das Ziel mit den meisten LP.
- *Immunität:* Rakete und Schweifschraube lehren sie mit dem ersten Zauber, der weder verfehlt noch wirkt. Bei
  Verhängnis und Petrifikation Stufe 5 ist unbelegt, wie das Spiel eine verfehlte Chance meldet. Deshalb halbiert jeder
  Zauber ohne Wirkung in Folge, auch ein Fehlschlag, den Wert des nächsten gleichen gegen diese Art; ein Treffer stellt
  ihn wieder her. Ein Boss mit den LP von 300 Füllzaubern bekommt so höchstens acht bis neun Versuche, ein Gegner mit
  denen von fünf zwei bis drei. Todesstufe 5 zählt nicht mit, ihre Abklingzeit begrenzt sie. Petrifikation, die selbst
  nichts nimmt, endet nach zwei.
- *Verworfen:* ein fester Abbruch nach zwei Versuchen für alle. Er gäbe einen anfälligen Boss gegen Verhängnis in 45 %
  der Fälle auf (0,67²), gegen Schweifschraube in 72 %.
- *Bilanz:* Stark allein und in alten Inhalten: Ein anfälliger Boss verliert mit einer Rakete im Mittel ein Drittel
  seiner LP. Schwäche: gegen eine immune Art einen GCD, mit Verhängnis oder Schweifschraube bis zu neun an einem
  Boss von 300 Füllzaubern (3 %). Chance: Todesstufe 5 räumt ein Rudel passender Stufe
  mit einem GCD. Bedrohung: keine für die Sicherheit, alle stehen hinter Heilung und Abwehr.
- *Verworfen:* Die Trefferquote als Zahl in der Rechnung. Sie steht in keinem Blatt, und der Unterschied (Faktor 1,5 bei
  Rakete) betrifft nur den letzten Zauber vor dem Tod des Ziels.

**MP, Minderung und Unterbrechung** (A1513):
- *Blutsauger und Prophezeiungsrune* bringen 500 MP bzw. 200 je Gegner (consolegameswiki, gelesen 24.12.2026; der
  Wirktext nennt keine Zahl) für 50 bzw. 100 Potenz. Schallwelle kostet 200 MP je GCD, die eigene Erholung bringt rund
  167 [Schätzung: 200 MP je 3 s]; ein Kampf nur aus Füllzaubern braucht sie nie. Beide gehen erst, wenn die MP für
  Engelsflüstern (nur in der Gruppe), Weißen Wind und einen Füllzauber nicht mehr reichen, je nachdem, was im Set
  liegt, und nur, solange Klartraum weder bereit ist noch läuft.
- *Schlechter Atem* (2 s) senkt den Schaden aller getroffenen Gegner 15 s lang um 10 %, wie Reflexion. Er geht vor
  einem angekündigten Treffer auf die Gruppe: ein GCD Füllschaden gegen ein Zehntel weniger Schaden an jedem. Liegt der
  Zustand schon, auch von einem anderen Blaumagier, wartet er; ob zwei zusammen wirkten, ist unbelegt.
- *Unterbrechen:* die Reihenfolge steht in Konzept 08, „Der Blaumagier stoppt mit eigenen Zaubern“. Nieser unterbricht laut
  Wirktext nicht und geht nicht.

**Falsifikation:**
- *Kein Defekt?* D1, D2 und D3 sind am Code und an den Blättern belegt. Die Rechnung zeigt D2 als Verlust auch an
  Schaden.
- *Option falsch?*
  - Eine feste Reihenfolge wie bei WrathCombo trüge die Burst-Logik, aber nicht die Stufen und die Lage; die
    Wertregel steuert sich nach.
  - Ein Set im Kampf umzuschreiben, verbietet das Spiel.
- *Ausgeliefert, und nichts ändert sich?*
  - Steht ein Zauber nicht im Set, bleibt jede Regel stumm. Darum misst Stufe 0 das Set, und Stufe 3 setzt es.
  - Ohne DPS-Mimikry bringt Matra-Magie die Hälfte; unter Tank- und Heiler-Mimikry bleibt ihre Abklingzeit für
    Drachenkraft und Engelspeise.
- *Stufe 1, gebaut:*
  - *Kein Defekt?* D7 bis D10 sind wie D1 bis D3 am Code und am Wirktext belegt.
  - *Option falsch?* Die Mondflöte geht nach dem Wert des Fensters, nicht zu festen Zeiten. Eine Ankerregel (nur mit
    Monddämmerung) trüge auf niedriger Stufe ohne Monddämmerung gar kein Fenster und für den Träger von Zauberatem nur
    jedes zweite. Die gierige Fassung derselben Rechnung – das erste Fenster im Plus – zieht die Flöte, bevor alle
    120-s-Fähigkeiten in Waxing passen; das Modell unter „Mondflöte“ zeigt ihren Preis.
  - *Ausgeliefert, und nichts ändert sich?*
    - Liest RSR den Wirktext der Mondflöte nicht, geht sie nicht. Das ist die sichere
      Richtung, und `DefenseTrace.log` nennt jeden Wirktext ohne Potenz einmal.
    - Ohne Messung des Schadens je Potenz geht 1000 Nadeln nicht. Die erste eigene Schallwelle misst ihn.
    - Meldet das Spiel Immunität gegen festen Schaden anders als ohne Schaden, ohne Fehlschlag und ohne
      Unverwundbarkeitsstatus, lernt RSR sie nicht; welche Antwort es gibt, ist nicht belegt. Dann wiederholt sich ein
      solcher Zauber gegen diese Art; die Zeile „fixed or lethal spell without effect" fehlt dann im Protokoll.
- *Stufe 2, gebaut:*
  - *Kein Defekt?* D11 am Code (kein Aufruf von Mette marcato; Replikator ohne Bedingung).
  - *Option falsch?* Verwirrung trägt keinen Schaden: Landet ihr Stun nicht, ist ein GCD verloren, bis `StunWatch` die
    Immunität kennt. Gegen Bosse ist das die Regel; die Bedingung „noch betäubbar" fängt den zweiten Versuch.
  - *Ausgeliefert, und nichts ändert sich?* Jede Kette braucht beide Zauber im Set; ohne Stufe 3 entscheidet sein Set.
- *Stufe 3, gebaut:*
  - *Kein Defekt?* Am Code belegt: Außerhalb des Sets besteht kein Blaumagier-Zauber die Grundprüfung, und ohne Stufe 3
    schreibt nichts das Set; ein gelernter Zauber, der fehlt, fällt nie.
  - *Option falsch?* Ein Set, das RSR ganz nach Rolle neu wählt, nähme dem Spieler Werkzeuge, die er selbst drückt
    (Bewegung, Mimikry, Zauber für eine Strategie); die Rollenseiten von Blue Academy nennen je Rolle mehr Zauber, als
    24 Plätze fassen, ohne Rangfolge. Darum nur Verbessern.
  - *Ausgeliefert, und nichts ändert sich?* Ein volles Set ohne ersetzbaren Füllzauber bleibt, wie es ist; das ist
    gewollt. Lehnt das Spiel einen Platz ab, schreibt RSR in dem Gebiet nichts mehr; die Zeile „now holds" fehlt dann.
- *Prüfgrad:* statisch an Code, Blättern, Spieler- und Werkzeugquellen; die Mondflöten-Rechnung aus Blattpotenzen. Das
  Nachziehen von Dauerschaden in Waxing ist Spielerpraxis. Im Spiel steuern sich Schaden je Potenz und gelernte
  Immunität selbst nach; Fensterwert und Haltegrund schreibt das Protokoll.

**Ursachen am alten Code: Befund vor Stufe 1** (am Code von `BLU_Reborn` und `BlueMageRotation`, A506; behoben mit A507
und A508; die geltenden Regeln stehen unter „Wert statt Reihenfolge", „Mondflöte" und Stufe 2):
- *D1, 1000 Nadeln* (Id 11397, vom Kaktor gelernt; vermutlich sein „Kaktor-Zauber"):
  - Er stand in `UseSituational` vor allen Füllzaubern. Seine einzige Bedingung war, dass das Ziel mindestens 1000 HP
    hat; auf hoher Stufe trifft das auf jedes Ziel zu.
  - Laut Blatt wirkt er 6 s und macht feste 1000 Schaden, aufgeteilt auf alle Gegner in 4 Yalm. Schallwelle (Sonic Boom,
    18308) wirkt 1 s mit Potenz 210.
  - Er lohnt nur, solange 2,4 GCDs Füllzauber weniger als 1000 Schaden machen, also weniger als rund 417 Schaden je GCD;
    das ist nur ganz unten in den Stufen der Fall.
  - Dieselbe Klasse ohne Wertvergleich: Rakete (Missile, 50 % der aktuellen HP, geringe Chance), Raketenwerfer
    (Launcher), Dimensionsverschiebung (Dimensional Shift, 5 s), Schweifschraube, Verhängnis, Todesstufe 5.
  - Rakete ging ohne den Schalter „Use Low Chance abilities", obwohl ihr Wirktext die geringe Chance nennt; der
    Raketenwerfer, dessen Text keine nennt, stand darunter.
- *D2, Mondflöte* (11415): Sie stand in `UseUtilityAndDebuffs` unter nur `InCombat`.
  - Sie gibt 15 s Waxing Nocturne (+50 % Schaden), danach 15 s Waning Nocturne. In dieser Zeit gibt es keine Aktion:
    keine Heilung, keine Abwehr, keine Wiederbelebung.
  - RSR zündete sie neu, sobald Waning endete. Ohne gesammelten Burst ist das ein Wechsel aus 15 s mit 150 % und 15 s
    mit 0 %, dazu der GCD der Flöte selbst: sechs GCDs mit 150 % auf dreizehn, im Mittel rund 69 % des Schadens.
  - Rechnung: Ohne Burst bringt ein Fenster +630 Potenz und kostet 1470 (sechs GCDs Waning und den eigenen GCD), also
    −840 je Fenster.
  - Das wiegt schwerer als D1. Die Hälfte der Kampfzeit kann der Blaumagier nichts tun.
- *D3, die beiden Rösselsprünge:*
  - Laut Blatt verstärkt Weißer Rösselsprung (18310) gegen Bind und setzt Slow. Schwarzer Rösselsprung (18311) verstärkt
    gegen Slow und setzt Bind.
  - In `BlueMageRotation` las Weißer Rösselsprung Blind statt Bind, und Schwarzer setzte Blind statt Bind.
- *D4, Pfeife* (Whistle, 18309): Sie verstärkt nur den nächsten physischen Zauber um 80 %.
  - `MaintainDoTs` setzte sie vor Gesang der Gemarterten (Song of Torment), einen magischen Zauber; dort verfiel sie.
- *D5, Füllreihenfolge:*
  - Heiligenstrahl (Saintly Beam, Potenz 100, 500 nur gegen Untote) stand ohne Prüfung auf Untote vor Schallwelle.
  - Perpetueller Strahl (Perpetual Ray, 3 s Wirkzeit) und viele Flächenzauber mit `AoeCount` 1 standen ebenfalls davor.
  - Wirkzeiten von 2 bis 3 s lassen kaum Raum zum Weben. Schallwelle (1 s) ist bei Blue Academy, WrathCombo und BossMod
    der Füllzauber.
- *D6, Surpanakha* (18323), kein Defekt: Vier Ladungen; jede verstärkt die nächste um 50 % (bis dreifach), jede andere
  Aktion bricht die Kette. RSR beginnt bei vollen Ladungen. Die Fortsetzung steht in `EmergencyAbility` vor jeder
  anderen Fähigkeit und in `EmergencyGCD` vor jedem GCD; dazwischen fällt keine andere Regel (am Code).
- *D7, Diamantrücken am Ende jedes Waxing:* `EmergencyGCD` nahm ihn, sobald Waxing in zwei GCDs endete. Laut Wirktext
  wechselt er sofort in Waning und macht 10 s unbeweglich: Waxing endete früher, und der Spieler konnte keiner Fläche
  ausweichen.
- *D8, Kribbeln:* Es sollte vor dem Dreizack gehen, verlangte aber, dass der letzte GCD schon Kribbeln war. Sein eigener
  Status sperrt es dann; es ging nie.
- *D9, Tatami-gaeshi:* Seine Einstellung nannte Kribbeln als Zustand auf dem Ziel, ein Klon aus Kribbeln; laut Blatt
  setzt es Stun.
- *D10, Einstieg in den Rösselsprung-Kreislauf:* Er übersprang die eigene Statusvoraussetzung des Spielers statt der des
  Ziels (`skipStatusNeed` statt `skipTargetStatusNeedCheck`) und ging nie; ein Rösselsprung fiel nur, wenn Bind oder
  Slow schon von anderswo auf dem Ziel standen.
  Er beginnt jetzt, wenn die 400er je Zeit über den Gegnern in der Linie den besten Füllzauber schlagen und das Ziel so
  lange lebt, dass sie den ersten Sprung einholen (A1514). Vorher ging jeder Füllzauber, der Schallwelle übertrifft,
  davor, und in einem Set mit einem solchen begann er nie.
- *D11, Mette marcato:* Die vierte Schwinge des Urteils gibt Winged Redemption (10 s, Mette 440 statt 220); RSR wirkte
  Mette nie. Replikator (Peripheral Synthesis) stand ohne Bedingung vor allen Füllzaubern (220 in 2 s), auch gegen ein
  Ziel, das gegen Lightheaded schon immun war. (Behoben mit A508, Stufe 2.)

### BST

Seit dem Upstream-Umbau (07f9f7daf, 30.09.2026) eine eigene Rotation: `GeneralGCD` mit Quelling Wave,
Shieldsplitter, Axeblade Bite und Smash Axe. Begrenzter Job seit Patch 7.56 (Höchststufe 50; eigener Soloinhalt aus Brettern
mit mehreren Kämpfen, „Crucible of the Unbroken“, ab Stufe 30); er hat ihn am 31.10.2026 genannt („z.B. Optimierung beastmaster"), damit gehört er in sein Profil.

**Äxte, Kompass und Referenzen** (A473):
- Die vier Äxte und ihre Formen bei 250 TP (Brutal Rage, Hawkish Talons, Risen Fall, Calamity) sind Waffenfertigkeiten in
  eigener Abklinggruppe 16, nicht in der GCD-Gruppe 58 (Spielblätter, xivapi: „do not share a recast timer with any
  other actions"); sie werden eingewoben, und `AttackAbility` ist ihr richtiger Platz.
- Der Innere Kompass verlangt für eine absichtliche Kombo die Richtung im Uhrzeigersinn (Volant → Rampant → Durant →
  Eldritch → Volant, offizieller Job-Guide). Die Basisschicht bildet das über die Herz-Status ab, die jede Axt verlangt
  und gewährt (`StatusNeed`/`StatusProvide`, etwa Avalanche Axe nach Volant Heart); ohne passendes Herz geht sie im
  zweiten Durchgang ohne diese Bedingung.
- Eine Referenz für die Rotation gibt es nicht: Der offizielle Job-Guide beschreibt nur Mechanik (Stand „Last Update: -"),
  The Balance führt keinen Beastmaster, icy-veins nur das Leveln. Die Reihenfolge von Äxten, Dressur und Abschlüssen
  folgt deshalb der Rechnung aus den Wirktexten und seinen Läufen seit dem 05.11.2026 (unter „Kompass: Dressur und Axt
  im Uhrzeigersinn“, „Ketten“ und „Die Rotation als Ganzes“). Die Kettenfaktoren ab der dritten Kombo stammen aus
  consolegameswiki (Gemeinschaftsquelle); alle kleineren Faktoren sind gemessen.

**Bereit, aber nicht genutzt im Crucible** (A869): Die Messzeile (Konzept 03, „Bereit, aber nicht genutzt") zählt eine
Aktion als bereit, sobald ihre Abklinggruppe frei ist. Beim Beastmaster hängt fast jede an einer weiteren Bedingung des
Spiels oder der Rotation; lange Wartezeiten der Hörner, Äxte, Dressur, Borgen, Entfesseln, Panzer und Seelenschmerz sind
deshalb kein Defekt (in fünf Kämpfen seines Uploads vom 16.11.2026 abends 26 bis 96 s). Die Bedingungen:
- *Kampfhorn I bis III:* Ein Begleiter zur Zeit; die Abklingzeit eines Horns beginnt erst mit dem Rückzug seines
  Begleiters (Wirktext). `CallNextHorn` fragt nur bei `ActiveBattlehorn == 0`; solange ein Begleiter kämpft, stehen die
  übrigen Hörner „bereit" und warten zu Recht. Die Ablehnung „Cooldown" bei freier Gruppe ist die Animationssperre nach
  dem Rückzug – bei einer freien Gruppe ohne Ladungen bleibt in `CooldownCheck` kein anderer Teil.
- *Äxte, Dressur:* Die Äxte kosten mindestens 100 eigene TP, die Dressur mindestens 100 TP des Begleiters (Wirktexte 44884,
  ab 44935). Die Instinkte (`NaturalInstinct`, `MasteredInstinct`) sind Stapel für Anspornen und Anfeuern. Ohne TP lehnt das Spiel ab („BasicCheck").
- *Entfesseln, Borgen:* nur unter Eins mit der Natur, das jedes Horn einmal gewährt; `EffectiveNature` gibt es je Horn
  einer der beiden, die andere wartet bis zum nächsten Horn.
- *Seelenschmerz, Schuppenpanzer, Gezieferpanzer:* nur unter ihrem Bund aus Borgen (Wirktext „Bedingung: Innerer
  Gezieferling aktiv"); Schuppenpanzer in Gefahr und als Abwehr, wenn Magie dich erreicht, Gezieferpanzer nur gegen Rückstoß.
- *Scheidender Schlag:* schickt den Begleiter fort; erst wenn ein anderes Horn folgen kann (R1, B6) und weder Eins mit
  der Natur noch Gefahr oder Deckung ihn hält.
- *Anspornen, Anfeuern:* Instinktstapel und TP-Grenzen. *Zähnefletschen, Provozieren:* die Deckung durch den Begleiter
  nach der Abwägung seiner und der eigenen Lebenspunkte (A530), Zähnefletschen dazu das Kampfzeichen von Brett 1. Die
  Zeile nennt den Teilgrund der Ablehnung (`BasicCheck:<Teil>`, `Cooldown:<Teil>`). Diesen Bedingungen zugeordnet sind
  beim Horn `BasicCheck:ActionCheck` (dieses Horn ist schon aktiv oder sein Platz leer) und `BasicCheck:GameStatus` (das
  Spiel sperrt es, solange ein Begleiter steht oder abzieht), bei der Axt `BasicCheck:ActionCheck` (unter 100 TP, oder
  250 TP mit der Meisterschaft der Instinkte) und `NoTarget` (kein Gegner in Reichweite); beobachtet in den Spuren vom
  05. und 06.12.2026. Jeder andere Teilgrund widerlegt die Zuordnung (Vorhersagen `bst-horn-refused-by-condition`,
      `bst-axe-refused-by-condition`, A1024).

**Die Leiste liest RSR aus ClientStructs (A621):** TP, TP des Begleiters, aktives Horn, Kompass, Kombozahl,
Verwandtschaft und Instinkte kommen aus `JobGaugeManager.Instance()->Beastmaster` (FFXIVClientStructs
`BeastmasterGauge`, in Dalamuds Verteilung vom 20.10.2026), nicht aus Upstreams eigener Kopie mit festen Abständen
(`TempGauge`, 2fe925f41, 10.09.2026; beim Vergleich am 06.11.2026 lagen beide gleich, A621). Im Kampf: Verschiebt ein
Patch die Felder, folgt RSR mit Dalamuds Aktualisierung, ohne neu gebaut zu werden – die Kopie läse falsche Bytes, und
der Beastmaster wählte Äxte, Hörner und Kombos nach Unsinn, bis jemand sie nachzöge. `TjobGauge` und `JobGauge` bleiben
für abgeleitete Rotationen, als veraltet markiert.

**Basisschicht des Beastmasters: Überspringen und Statusketten** (A510; dieselben Fehlerklassen wie beim Blaumagier,
A507, A508):
- *Überspring-Schalter:* Die Äxte, der Trick und die Finisher überspringen die eigene Voraussetzung des Spielers
  (Herz-Status, Sunstrider, Moonstalker) mit `skipStatusNeed`, Quelling Wave die des Ziels (ein Buff zum Auflösen)
  mit `skipTargetStatusNeedCheck`; beides passt.
- *Statusketten:* Die vier Äxte verlangen und gewähren die Herzen im Uhrzeigersinn ohne Lücke; die Finisher wechseln
  Sunstrider und Moonstalker.
- *Brechende Welle* (Quelling Wave, 44900): Wert, Reichweite und Platz hinter der Axtkombo unter
  „Bestienkönnen nach Borgen“, *Brechende Welle*.
- `OwnHitWatch` misst auch beim Beastmaster den Schaden je Potenz (A507; Smash Axe nennt eine bedingungslose Potenz);
  gelesen wird er für den Wert der Ausrüstung im Crucible (Konzept 21).

**Anfreunden und Analysieren** (seine Frage vom 02.11.2026, ob sich vor dem Tod eines Gegners prüfen lässt, ob man sich
mit ihm anfreunden kann, und das Talent dann so einsetzen, dass es wahrscheinlich gelingt; A483):
- *Mechanik* (Spielblätter, xivapi v2, Action 44880 und 44882, Status 4624 und 4626, LogMessage 11217–11222, 11400,
  11425, 11443, 11455; 02.11.2026):
  - *Analysieren* (`GaugePvE`; Talent ohne Wirkzeit, 30 Yalm, 3 s Abklingzeit in eigener Gruppe 18, auch vom Reittier
    am Boden; ob es Feindseligkeit erzeugt, sagt keine Quelle)
    antwortet im Chat:
    - „Mit diesem Ziel ist ein Pakt nicht möglich ...";
    - fünf Stufen von „... dürfte sehr schwierig sein" bis „... dürfte sehr einfach sein";
    - „Mit dieser Bestie hast du bereits einen Pakt geschlossen.";
    - „Du bist noch nicht stark genug ...".
  - *Anfreunden* (`CapturePvE`; Talent, 10 Yalm, 2,5 s, Attacke-Wert 100, kann das Ziel nicht kampfunfähig machen)
    markiert die Bestie für 120 s mit Freundschaftsempfänglich und dich mit Freundschaftsangebot. Der Pakt entscheidet
    sich beim Sieg über sie.
    - Die Chance ist umso größer, je niedriger ihre LP *beim Markieren* sind, und steigt, wenn ihre Stufe unter deiner
      liegt; über deiner Stufe ist kein Pakt möglich.
    - Der beste Zeitpunkt ist also der letzte vor dem tödlichen Treffer. Weil das Talent selbst nicht tötet, geht es
      auch bei 1 LP gefahrlos.
- *Gemessen:* Die Stufe von Analysieren rechnet die aktuellen LP nicht ein („Analysieren rechnet die LP nicht
  ein").
- *Nicht belegt:* ob der Sieg durch einen Mitspieler zählt; eine Prozentzahl; ob ein zweites Anfreunden die LP neu
  festhält (unter „Zweites Anfreunden“).
- *Anfreunden kostet einen GCD:* Es ist zwar ein Talent, liegt aber in der Abklinggruppe 58 der Waffenfertigkeiten
  (Action 44880, 2,5 s; xivapi v2, 02.11.2026) und ersetzt einen GCD mit 160 bis 600 durch einen mit 100.
- *Was eine Bestie ist, sagen die Blätter* (A487): Ein Gegner gehört zu einem Begleiter, wenn das Modell seiner
  Grundzeile (`BNpcBase.ModelChara`: Modell und Basis) dem Aussehen des Begleiters gleicht: `XBMPet` → `Pet` → erstes
  erlaubtes Aussehen (`PetMirage`) → `ModelChara`. In der gebauten Lumina heißen die Spalten `Pet.Unknown8`
  (`AllowedPetMirage[0]`) und `Pet.Unknown18` (zurück zu `XBMPet`); belegt am EXDSchema („latest", 17.10.2026) nach der
  Lage der Spalten und an xivapi (Baumhörnchen: Pet 48, PetMirage 10, Modell 2 und Basis 2, XBMPet 2). Anfreundbar ist
  eine Grundzeile mit dem Wert 5 in der unbenannten Spalte 10 (`BNpcBase.Unknown10`). So liest es WrathCombo
  (Werkzeugquelle); nicht jede Grundzeile mit dem Modell eines Begleiters trägt die 5. Was die Spalte bedeutet, nennt
  keine Quelle. Die freigeschalteten Begleiter führt das Spiel in `XBMManager` (`IsPetUnlocked`, mit der XBMPet-Id).

**Was gilt beim Anfreunden** (Option „Capture familiars you do not have yet", ab Werk an; A487):
- *A1 – Wen:* einen Gegner, der nach den Blättern ein Begleiter ist („Was eine Bestie ist, sagen die Blätter“), den du nach `XBMManager` noch nicht hast,
  der nicht schon von dir markiert ist (Ausnahme: das Nachmarkieren unter „Zweites Anfreunden“; Interest Captured, 4626, von dir gelegt; die Markierung eines anderen
  Beastmasters zählt nicht, denn die Chance ist je Spieler getrennt und verlangt das eigene Anfreunden – consolegameswiki,
  „Beastmaster“, Gemeinschaftsquelle, ungeprüft, gelesen 16.12.2026), nicht über deiner Stufe steht und höchstens 10 y entfernt
  ist; solange du nicht schon einen markierst (Capturing Interest, 4624, auf dir). Beide Status legst du selbst: In
  seinem Mitschnitt vom 07.12.2026 trägt jede ihrer Zeilen den Spieler als Quelle, Capturing Interest auch als Ziel;
  deshalb zählt die Rotation nur Status aus deiner Quelle. Hat das Spiel die Liste noch nicht geladen
  (`XBMManager.State`), oder lehnt es Anfreunden für dieses Ziel ab (`GetActionStatus` mit dem Ziel, ohne
  Abklingzeit), keiner.
- *A2 – Wann* (seine Vorgabe vom 04.11.2026: „anfreunden hat oberste priorität, was nützen schnelle tode der gegner,
  wenn man den kampf immer wiederholen muss, weil anfreunden und begleiter bekommen nicht klappt. daher muss die nutzung
  dieser fähigkeit so sicher sein, dass immer genug zeit bleibt, damit die fähigkeit wirkt."; A525): mit dem letzten GCD,
  dessen Markierung nach allem, was der Gegner bisher an Schaden nahm, sicher vor seinem Fall ankommt. RSR markiert,
  sobald das Warten auf den nächsten GCD ihn vor dessen Markierung fallen lassen könnte:
  - *Einbruch:* Seine LP sind höchstens so groß wie der größte Einbruch über eine so lange Spanne – Rest des laufenden
    GCD + ein GCD + Landezeit, auf ganze Abtastungen aufgerundet –, und zwar der größere von zweien:
    - *seiner:* aus seiner Gesundheitshistorie (die letzten 30 s, einmal je Sekunde abgetastet, `TimeToKillTracker`),
      beginnend mit der letzten Abtastung bei vollen LP, seine LP in diesem Augenblick als jüngster Wert. Ist sie kürzer
      als die Spanne, gilt der Einbruch seit dieser vollen Abtastung, auf die Spanne hochgerechnet.
    - *der des Gebiets:* der größte Einbruch in LP, den ein Gegner deines Kampfes in diesem Gebiet über eine so lange
      Spanne erlitten hat, seinen tödlichen Treffer eingeschlossen (die erste Abtastung nach dem Tod liest 0; der Körper
      liegt noch einen Moment), geteilt durch seine eigenen maximalen LP. Ein Gebietswechsel setzt ihn zurück. Zu deinem
      Kampf gehört ein Gegner ab dem Augenblick, in dem er dich, deine Gruppe oder deinen Begleiter angreift, und solange
      er dein Ziel ist (A1259); gezählt wird nur, was er von da an verliert. Grund: Zählte der
      Gegner, den ein fremder Spieler daneben fällt (offene Welt, FATE), machte ein einziger solcher Kill bis zum
      Gebietswechsel aus A2 ein „sofort markieren“ bei vollen LP, das unter „Verworfen“ ausgeschlossen ist. Dasselbe
      gälte für den Gegner, der sich dir erst bei 20 % zuwendet, und für einen, den du einmal kurz angewählt hast. Schlägt ein
      Fremder auf deine Bestie ein, misst das ihr eigener Einbruch. Preis: Dein erster Kill im Gebiet hat dann wieder
      keinen Gebietswert (68 % statt 99 % rechtzeitig, unter „Warum der Einbruch des Gebiets“).
  - *Oder Restzeit:* Seine korrigierte Restzeit ist nicht länger als diese Spanne.
  - Keine untere Grenze: Auch eine Markierung, die vielleicht zu spät kommt, geht noch. Weil Anfreunden nicht tötet, geht
    es auch bei 1 LP. Anfreunden steht vor jeder anderen Waffenfertigkeit der Rotation; außerhalb des Kampfes nur auf das
    Ziel, das RSR ohnehin angreift (sein aktuelles Ziel), damit es keinen anderen Gegner zieht.
  - *Warum der Einbruch des Gebiets* (sein Hinweis vom 04.11.2026:
    „anfreunden ist immer noch viel zu spät gerade bei einfachen trashmobs wie apkallu sterben die mobs viel zu
    schnell"; A527): Für die Restzeit-Schätzung hat ein Gegner bei vollen LP keine Historie (`TimeToKillTracker.Record`
    verwirft sie bei vollen LP), sie beginnt mit der ersten Abtastung nach dem ersten Treffer, eine je Sekunde, und den
    tödlichen Treffer tastet sie nie ab; für sie bleibt das so. Läse der Einbruch dieselbe Historie, markierte die Regel
    ohne sie nicht, und der erste Treffer, oft der größte Teil, fehlte im Einbruch: Ein Gegner, der zwei, drei GCDs nach
    dem ersten Treffer fällt, wäre tot, bevor die Regel etwas sieht. Darum liest der Einbruch die letzte volle Abtastung
    und, im Wert des Gebiets, den tödlichen Treffer (unter „Einbruch“). Gerechnet (`bst_capture_model.py`, 04.11.2026;
    Trash fällt 2 bis 8 s nach dem ersten Treffer, stoßweise): Mit dem eigenen Einbruch ohne den ersten Treffer
    markierte die Regel 64 % dieser Kills rechtzeitig; mit ihm, aber ohne Gelerntes – der erste Kill eines Gebiets – 68
    %; mit dem Einbruch des Gebiets 99 % ab dem zweiten Kill im Gebiet. Nachgespielt an seinem Mitschnitt vom 04.11.2026
    nachmittags (Build 59065ea56, ohne den Einbruch des Gebiets; Annahme: Anfreunden ginge zu jedem seiner GCDs ab dem
    ersten Treffer): rechtzeitig markiert hätte sie Drakon 12 von 12, Apkallu 11 von 11, Sandwurm 42 von 42, Coeurl 5
    von 5, Sandstein-Golem 7 von 8, Kolibri 3 von 5. Die Restzeit-Regel (A523) markierte in dieser Sitzung fünfmal
    selbst; siebenmal wählte sie Anfreunden auf einen Drakon, der fiel, bevor der GCD frei war. 13 Markierungen drückte
    er selbst, elf davon bei vollen LP.
  - *Preis auf Trash:* Wer schneller fällt als eine Spanne, wird schon mit dem ersten GCD markiert, im Modell bei 96 % LP:
    eine kleine Chance je Kill, aber jede weitere Bestie derselben Art ist ein neuer Versuch; ein Kill ohne Markierung hat
    keinen. Fällt ein Gegner langsamer, kommt die Markierung später, bei weniger LP. Gegen einen Boss gilt der größere der
    beiden Einbrüche; schlug die Gruppe auf Trash härter als auf ihn, markiert RSR ihn etwas früher als nach seiner
    eigenen Historie.
  - *Warum die Landezeit:* Der Pakt entscheidet sich beim Fall eines Gegners, der „Freundschaftsempfänglich" trägt
    (Status 4626, Wirktext). Die Markierung kommt nach der Wirkung von Anfreunden: 0,62 s später, in seinen Mitschnitten
    vom 02.11. (Killermantis) und 03.11.2026 (Flechten-Goobbue); 0,69 s nach dem Drücken am 04.11.2026 (Zorniger Ichor).
    Fällt er vorher, gibt es keinen Pakt. RSR misst die Landezeit selbst, vom Drücken bis zur Markierung, und nimmt die
    zuletzt gemessene. Bis zur ersten Messung gelten die 0,62 s.
  - *Warum der Einbruch, nicht nur die Restzeit:* Die Restzeit ist ein Mittel über bis zu 30 s; der Schaden kommt in
    Stößen (Dressur, Entfesseln, Kritische Treffer, eingewobene Äxte). Am Zornigen Ichor am 04.11.2026 (11:52, sein
    Mitschnitt) fiel er über 4 s im Mittel 815 LP, höchstens 1.753 (15,4 % seiner LP), also gut das Doppelte. Gerechnet
    (`bst_capture_model.py`, 04.11.2026; Annahmen dort): Bei gleichmäßigem Fall markiert die Regel alle Kills rechtzeitig
    (die Restzeit-Regel 98 %), in Stößen 99 % (76 %); beschleunigt sich der Fall in den letzten 5 s auf das 1,5-fache,
    94 bis 95 % (50 bis 51 %), auf das Doppelte 83 bis 85 % (26 bis 33 %).
  - *Der Preis:* Sie markiert früher, also bei mehr LP: im Modell bei 9 % (gleichmäßig) und 16 % (in Stößen) der LP der
    letzten 30 s, die Restzeit-Regel bei 7 bis 8 %. Am Ichor am 04.11.2026 hätte sie um 11:52:43 bei 14,7 % markiert;
    er selbst drückte um 11:52:46 bei 12,5 % (beim Ankommen der Markierung 11,7 %, A528), und der Pakt kam: Der Schleim war bis dahin nicht freigeschaltet, sonst
    hätte RSR den Ichor nicht beobachtet, und steht ab 15:06 auf seinem Horn; die Zeile „no pact" kam zu früh (A528).
    Am Nachmittag kamen Pakte bei 9,8 % (Drakon), 36 % (Coeurl), 89 % (Kolibri) und etwa 100 % LP (Sandwurm, gedrückt
    bei vollen LP; sein Mitschnitt): Auch bei vielen LP ist die Chance nicht verschwindend, auf Gegner unter seiner
    Stufe. Wie die Chance mit den LP fällt, ist nicht belegt.
    Der Wirktext sagt „umgekehrt proportional". Zusammenfassungen einer Suche nennen 12,5 % als Grenze (Gamer Escape)
    und raten zu unter 10 %, bei zähen Zielen unter 5 % (Icy Veins); beide Seiten weisen Skripte ab, ungeprüft. Ist die
    Chance wörtlich umgekehrt proportional zu den LP, bringt die späte Regel je Kill trotz ihrer Fehlschläge mehr Pakte
    (Ichor: etwa 4 % gegen 14,7 % LP beim Markieren); fällt sie nur grob mit den LP, die sichere. Seine Vorgabe entscheidet
    für die sichere: Ein verpasster Kill ist sicher verloren, eine Markierung bei mehr LP nur unwahrscheinlicher.
  - *Restzeit von jetzt:* Die korrigierte Restzeit wird einmal je Sekunde abgelegt. Gelesen wird sie abzüglich ihres
    Alters, sonst ist sie bis zu 1 s zu lang (gilt für jeden Leser, `GetCorrectedTTK`).
  - *Spur:* Wählt RSR Anfreunden, schreibt es eine Zeile mit dem Grund: größter Einbruch über die Spanne und die LP
    des Gegners, oder seine Restzeit. Danach schreibt es, wann die Markierung ankam (Landezeit), bei wie viel LP, und ob
    RSR oder er sie gedrückt hat – RSR, wenn es Anfreunden auf diesen Gegner innerhalb eines GCD vor dem Drücken gewählt
    hatte –; ob der Gegner markiert fiel und ob das Spiel den Begleiter danach als freigeschaltet führt. Das Urteil „kein
    Pakt" fällt erst, wenn der Körper des Gegners verschwunden ist oder er das Gebiet verlässt: Das Spiel trägt den Pakt
    etwa 2 s nach dem Fall ein, mit der Niederlage (Drakon, Kolibri, Coeurl am 04.11.2026); geurteilt im nächsten Frame,
    hieß es beim Schleim und beim Sandwurm „no pact", obwohl beide kamen (A528). Fällt ein Gegner, der ein fehlender
    Begleiter wäre, ohne Markierung, schreibt es auch das, mit seiner letzten Restzeit.
  - *Verworfen:*
    - „Restzeit nicht länger als ein GCD", aus der abgelegten Restzeit, ohne Landezeit: am 04.11.2026 zweimal zu spät.
      Morgens fiel Anfreunden auf den Zornigen Ichor 1,1 s vor dem Kampfende in die zweite Hälfte eines GCD; um 10:47
      wählte RSR es 1,7 s vor seinem Fall, und es ging nicht mehr hinaus (Build 0ee04305b).
    - „Der letzte GCD, dessen Markierung noch ankommt" (Landezeit < Restzeit ≤ Landezeit + ein GCD, A523): Im Modell
      verliert sie in Stößen ein Viertel der Kills.
    - Eine frühe Markierung und eine zweite später, ohne die sichere erste nach A2: Hielte das Spiel die erste LP fest,
      kostete die frühe die Chance (unter „Zweites Anfreunden“).
    - Ein fester GCD Vorlauf auf die Restzeit-Regel: bei gleichmäßigem Fall bei 15 statt 9 % LP, in Stößen nicht
      sicherer (99 %), bei Beschleunigung teils besser, teils schlechter.
    - Den Schaden am Ziel zurückhalten, bis es markiert ist: Der Begleiter schlägt weiter, und gegen einen Boss allein
      gibt es kein anderes Ziel; der Einbruch misst schon, was kommen kann.
    - Sofort markieren, wie WrathCombo (1e64c866c vom 03.11.2026, Werkzeugquelle: jedes Ziel, sobald es eine fehlende
      Bestie ist): sicher, aber bei voller LP, wo die Chance nach dem Wirktext am kleinsten ist. Ein einzelner
      Fehlschlag belegt das nicht: Seine Markierung bei 100 % um 10:57 am 04.11.2026 brachte keinen Pakt, der Sandwurm
      bei etwa 100 % einen.
    - Etwa 20 s vor dem geschätzten Tod, wie Daedalus: noch mehr LP.
- *Preis:* ein GCD je Versuch, einmal je Gegner einer Art, die du noch nicht hast; misslingt der Pakt, beim nächsten
  dieser Art. Hast du sie, nie wieder.
- *Lagen:* In der Gruppe markiert RSR ebenso. Nach consolegameswiki (Gemeinschaftsquelle, ungeprüft, 16.12.2026: „all
  beastmasters will be eligible to catch a given enemy provided they meet level requirements and they use Capture. The
  success rate is independent for each player“) zählt der Sieg der Gruppe für jeden Beastmaster, der selbst markiert
  hat; im Spiel nicht gemessen, der Preis bleibt ein GCD. Der Einbruch enthält dann den Schaden der Gruppe. Unter Stufensynchronisation zählt deine synchronisierte Stufe.
  Mehrere Bestien: eine Markierung zur Zeit. Drückt er Anfreunden selbst, markiert RSR diesen Gegner nicht mehr; der
  Pakt hängt dann an seinem Zeitpunkt.
- *Analysieren rechnet die LP nicht ein* (gemessen mit einer Sonde, die Analysieren auf eine fehlende Bestie einmal beim
  ersten Sehen und einmal nach der eigenen Markierung drückte, A546; sein Lauf vom 08.11.2026, Build b184ee7fc, A683;
  RSR führt die Sonde nicht mehr aus): Zwei Chimären antworteten beim ersten Sehen bei 100 % LP mit „nicht einfach" (3
  von 5) und nach deiner Markierung bei 6 und 7 % LP wieder mit „nicht einfach". Über 90 Prozentpunkte LP bewegten die
  Stufe in keinem der beiden Kämpfe, obwohl es fünf Stufen gibt. Die Stufe ist eine Schwierigkeit je Bestie, wie das
  Wiki sagt („intrinsic").
  - *Was daraus folgt:* Keine Regel braucht Analysieren. Die Chance hängt bei jeder Bestie gleich an ihren LP beim
    Markieren (Wirktext von Anfreunden). Der beste Zeitpunkt ist deshalb bei jeder Stufe derselbe: der letzte sichere
    (A2). Die Stufe ändert nur, wie viele Versuche es braucht, nicht wann markiert wird. RSR drückt Analysieren nicht
    (A683); eine Sonde dafür kostete je fehlender Bestie zwei Webfenster und vier Chatzeilen.
  - *Verworfen: Analysieren als Prüfung vor dem Anfreunden.* „Mit diesem Ziel ist ein Pakt nicht möglich" würde den GCD
    des Anfreundens sparen. Am 04.11.2026 kam aber jede markierte Art zum Pakt, und keine Bestie der Blätter ist als
    paktlos beobachtet. Die Prüfung kostete also an jeder fehlenden Bestie ein Webfenster und zwei Chatzeilen, für einen
    Fall, der nicht vorkam. Tritt er auf, steht er in `DefenseTrace.log` als wiederholtes „no pact" derselben Art.
  - *Messung* (seine Mitschnitte vom 04.11.2026, Chatmeldungen): Bis zum Pakt brauchte es bei Apkallu fünf
    Markierungen, bei Coeurl vier, bei Golem drei, bei Kolibri und Drakon je zwei (beim Drakon kam eine zu spät). Bei
    Schleim, Dullahan, Riesenwurm, Morbol und Treiberameise reichte je eine. Bei so wenigen Versuchen und ungleichen LP
    beim Markieren trennt die Zählung nicht zwischen gleicher und je Art verschiedener Chance (bei 10 Pakten aus 21
    Markierungen braucht eine Art mit rund 7 % Wahrscheinlichkeit fünf oder mehr Versuche; unter zehn Arten ist eine
    solche zu erwarten).
- *Zweites Anfreunden:* ein zweites Anfreunden auf eine schon von dir markierte Bestie, bei weniger LP. A1 schließt
  markierte Bestien sonst aus. consolegameswiki rät dazu, wenn du der Bestie so überlegen bist, dass jeder Schlag sie tötet:
  Das erste Anfreunden senkt sie auf wenige LP, ohne zu töten, das zweite markiert sie dort („Beastmaster", Tipps:
  „use Capture again to get a better chance before finishing it off"; Gemeinschaftsquelle, ungeprüft); der Wirktext,
  eorzeantavern und ffxiv-offduty sagen nichts dazu (04.11.2026).
  - *Gemessen:* Der Client sperrt es nicht: Am 08.11.2026 gab `GetActionStatus` für beide markierten Chimären Status 0
    zurück (A683). Ob der Server die Markierung erneuert und die LP neu festhält, ist damit nicht gemessen.
  - *Am einzelnen Versuch nicht messbar:* Die Markierung trägt keinen Wert (Statusparameter 0 bei 100 und bei 12,5 %
    LP), der Wurf ist unsichtbar; nur die Zahl der Pakte über viele Versuche trennt die Fälle.
  - *Gebaut – sicher markieren, dann nachmarkieren* (A1259): A2 markiert wie bisher. Ist die korrigierte Restzeit der
    markierten Bestie danach nicht länger als die Spanne (Rest des GCD, ein GCD, Landezeit), geht Anfreunden einmal
    erneut auf sie. *Im Kampf:* Eine Chimäre trägt die Markierung von 15 % LP; bei rund 7 % geht die zweite.
    - *Bilanz* (Modell der Kurse von `bst_capture_model.py`, 4.000 Kills je Kurs, 22.12.2026): Die zweite kommt bei 24 bis
      75 % der Kills vor dem Fall an und senkt die LP beim Markieren im Mittel von 9 bis 16 % auf 7 bis 10 %. Setzt das
      Spiel die LP neu und ist die Chance umgekehrt proportional zu ihnen, steigt sie auf das 1,4- bis 2,4-fache. Preis:
      ein GCD mit 100 statt 160 bis 600, einmal je markierter Bestie.
    - *Auch nach dem Einbruch seit der Markierung* (A1712): Weit unter deiner Stufe markiert A2 beim ersten GCD, bei vollen LP, und
      Anfreunden selbst senkt die Bestie auf wenige LP. Danach fallen ihre LP nicht mehr, eine kurze Restzeit entsteht nicht, und der
      nächste Schlag tötete sie mit der schlechtesten Markierung. Deshalb geht das zweite auch, sobald sie seit der Markierung mehr LP
      verloren hat, als ihr noch bleiben: Ein Einbruch wie dieser tötet sie. Gezählt wird ab den LP vor dem ersten Anfreunden, nicht ab der
      Ankunft der Markierung: Dessen eigener Schaden ist der Einbruch, um den es geht. Von 15 % markiert, greift das bei gut 7 %, wie die
      Restzeit; von 100 % auf 5 % gefallen, sofort. *Gegenthese:* Eine zähe Bestie, die nach der Markierung langsam unter die Hälfte ihrer
      damaligen LP fällt, bekommt das zweite, obwohl ein späteres besser träfe; es verdoppelt die Chance trotzdem und kostet den einen GCD.
    - *Falsifikation:* (1) *Kein Defekt:* Hält das Spiel die erste LP fest, bringt sie nichts und kostet den einen GCD;
      die Chance von A2 bleibt. (2) *Option falsch:* Löschte ein zweites Anfreunden die erste Markierung, bevor die neue
      ankommt, verlöre ein Fall dazwischen den Pakt; unbelegt, der Client lässt es zu. Ein Status, der erneut gelegt wird,
      läuft im Spiel sonst durch. (3) *Ausgeliefert, und nichts ändert sich?* Wer alle Begleiter hat, sieht nichts davon.
    - *Nachsteuerung:* Springt der Ablauf der Markierung nach dem zweiten Anfreunden nicht zurück, obwohl die Bestie einen
      GCD später noch steht, nimmt das Spiel es nicht an, und RSR unterlässt es für die Sitzung. Beides steht in der Spur
      („second Capture on …“).
- *Weg ohne Kampf* (ffxiv-offduty und consolegameswiki, Gemeinschaftsquellen, ungeprüft; consolegameswiki, 16.12.2026:
  „players may obtain Kornago Gourds by exchanging reward items from the Crucible of the Unbroken. Using these will
  unlock a new beast without needing to capture it“): Bestien, die nur in einem Inhalt vorkommen, gibt es gegen
  Belohnungen aus dem Crucible als Kornago-Kürbis.
- *Gegenhypothesen:*
  - Bedeutet die 5 etwas anderes, versucht RSR es an Gegnern ohne Pakt. Nach consolegameswiki („Capture can still be
    used to deal damage against enemies that cannot be captured“, Gemeinschaftsquelle, 16.12.2026) lehnt das Spiel das
    nicht ab; es kostet dann bei jedem Kill dieser Art mindestens einen GCD, dauerhaft. Erkennbar an der Zeile „no
    pact“, die sich für dieselbe Art häuft. *Keine Sperre je Art* nach einer Zahl erfolgloser Kills (A1259): Eine Art
    ohne Pakt ist nicht beobachtet (am 04.11.2026 kam jede markierte Art zum Pakt, nach bis zu fünf Markierungen), und
    keine Zahl trennt sie von einer Art mit kleiner Chance. Die Sperre träfe also die seltene, schwere Bestie, und
    Anfreunden hat Vorrang; der Preis ohne sie ist ein GCD je Kill einer Art, die es nach den Blättern nicht gibt.
  - *Kein Defekt?* Die Restzeit-Regel (A523) hätte am 04.11.2026 um 11:52 vielleicht rechtzeitig markiert; sie kam nicht
    zum Zug, weil er Anfreunden um 11:52:46 selbst drückte.
    Der gemessene Schaden am Ichor war aber stoßweise (Höchstwert über 4 s gut das Doppelte des Mittels), und dort
    verliert sie im Modell ein Viertel der Kills.
  - *Option falsch?* „Der Preis“ unter A2. Er hält als Einschränkung; nach seiner Vorgabe überwiegt die Sicherheit.
  - *Ausgeliefert, und nichts ändert sich – warum?* Ein Stoß größer als jeder der letzten 30 s (das erste Entfesseln
    nach einer Pause, Bestienkönnen) bleibt das Restrisiko, im Modell bei Verdopplung 15 bis 17 % der Kills. Der erste
    schnell fallende Gegner eines Gebiets bleibt ein Risiko, solange RSR dort noch keinen Fall gelernt hat; dann sagt die
    Zeile „unmarked, without Capture" es mit seiner letzten Restzeit.

**Belegung der Hörner in der Rotation** (seine Vorgabe vom 02.11.2026: „wieso vorschlag? es soll in die rotation
eingearbeitet werden, situationsbezogen"; A487, A488, A522):
- *Was die Rotation tut:* Im Kampf wählt sie unter den drei Begleitern seiner Hörner nach Lage (B0 bis B3). Zwischen
  den Kämpfen setzt sie die drei selbst, passend zum nächsten Kampf (B5).
- *Der Befehl* (seine Aufzeichnung vom 03.11.2026, Build a885b43bf, zehn Zuweisungen): Jede Zuweisung im Bestienbuch
  schickt der Client als `GameMain.ExecuteCommand(2420, Horn I, Horn II, Horn III, 0)`, mit den Nummern der drei
  Begleiter im Buch (XBMPet-Id); 0 leert ein Horn. Die Hornplätze zeigen die neue Belegung 10 bis 16 ms danach
  (03.11.2026), in der Probe vom 04.11.2026 nach 0,08 bis 0,38 s. Dass der Server sie entscheidet, zeigen nicht diese
  Zeiten (ein Frame trennt lokal und Server nicht), sondern die Probe im Kampf und die überschriebenen Bytes. Beim
  Öffnen des Buchs kommt `2421` ohne Werte. Damit setzt RSR die Hörner ohne das Buch, unabhängig
  von Sprache, Filter und Sortierung. Die drei Bytes im Speicher zu überschreiben, änderte dagegen nur die Anzeige des
  Clients, nicht, was der Server beim Ruf beschwört.
- *Im Kampf nimmt der Server keine Zuweisung an* (sein Protokoll vom 04.11.2026, Build ad1013fb8, eine FATE im
  Südlichen Thanalan auf Stufe 22–23; A521). Auf seine Vorgabe vom 03.11.2026 („beastmaster begleiter im kampf anpassen.
  nicht die aktuellen, sondern die beiden anderen. mal mit cooldown, mal ohne versuchen", „ich will einfach nur
  austesten, in welchen situationen der wechsel klappen könnte") versuchte RSR den Befehl im Kampf in vier Lagen – das
  Horn bereit oder abklingend, ein Begleiter draußen oder keiner –, je einfach, nach dem Öffnungsbefehl des Buchs
  (`2421`) und mit weggesteckter Waffe (seine Idee: „vielleicht muss auch einfach die kampfhaltung beendet werden").
  - *Im Kampf:* zwölf Versuche, keiner angenommen. Die Hornplätze behielten die Belegung, der Server meldete nichts.
  - *Außerhalb des Kampfes:* vier von vier angenommen, nach 0,08 bis 0,38 s, auch mit Begleiter draußen und gezogener
    Waffe.
  - Eine Probe im Kampf gibt es nicht (seine Vorgabe, 04.11.2026: „da der experimentelle
    versuch der neubelegung der hörner im kampf erfolglos war, kann der teil inkl. logging dieser funktion entfernt
    werden. nicht. dass ein anderer spieler diese option irrtümlich aktiviert, die keinen nutzen hat"); sie kostete je
    Sitzung bis zu 27 s ohne Begleiter.
- *B5 – Belegung vor dem nächsten Kampf* (sein Vorschlag vom 04.11.2026, eine Mischung aus „nach dem letzten Kampf" und
  „feste Vorlagen je Inhaltsart": „im dungeon hat man walltowall pulls für trashmobs. da sind aoe schäden am
  hilfreichsten, also wie daedalus. aber wenn man zum boss kommt, vor kampfbeginn, wechsel auf eine kombination für
  bosse/einzelgegener. zwischen den trashmob-kämpfen feststellung ob eher schutz oder dmg benötigt wird, bzw. heilung.
  wechsel wenn ausserhalb des aggrobereiches"; Option „Set the battlehorns between fights for the next one", ab Werk an):
  - *Wann:* nur außerhalb des Kampfes. „Außerhalb des Aggrobereichs" heißt für den Server: nicht im Kampf („Im Kampf
    nimmt der Server keine Zuweisung an"). Auch bei ausgeschaltetem RSR: Der Dienst bittet dann um die Gegnerliste, aus der die Wahl den
    nächsten Gegner liest (A576, A1444, Konzept 03, „Vierte Invariante"). RSR
    plant neu, sobald sich ändert, was die Wahl liest – ein Kampf endet, ein anderer Gegner wird zum nächsten, ein Boss
    taucht auf, Gebiet, Stufe oder Hörner wechseln –, und schickt eine Zuweisung nur, wenn die beste Belegung von der
    stehenden abweicht. Nicht beim Wirken, nicht tot, nicht ohne geladene Begleiterliste oder Katalog, nicht im Crucible:
    Dort leert das Spiel die Hörner nach jedem Kampf (A580), und vor jedem Kampf belegt sie K6 im Hornfenster
    (`XBMPetParty`; Konzept 21, „K6 – Hörner vor dem Kampf belegen").
  - *Seine Hand geht vor:* Ändert er die Hörner selbst, gilt seine Belegung bis zum Ende des nächsten Kampfes; solange
    das Bestienbuch offen ist, plant RSR nicht. Eine Änderung zählt als seine, wenn sie nicht die ist, die RSR zuletzt
    geschickt hat. Sonst nähme RSR ihm eine bewusste Wahl vor dem Pull im selben Augenblick wieder weg. Keine Hand ist
    die Leerung der Hörner im Crucible (unter „Wann“): RSR übernimmt jeden Stand dort ohne Wertung. Sonst gälten die
    geleerten Hörner beim Verlassen als seine Hand (Spurzeile „battlehorns changed by hand to None"), B5 setzte bis zum
    Ende des nächsten Kampfes nichts, und ein Kampf direkt nach dem Brett begänne ohne Begleiter auf den Hörnern (A696).
    Keine Hand ist auch die Wiederherstellung beim Verlassen: Seit 7.58 setzt das Spiel die Hörner von vor dem Brett
    zurück (Patchnotes vom 10.11.2026; Konzept 21, „Regeln des Spiels, die eine Strategie tragen“, „Seit 7.58“). Die
    erste Änderung nach dem Brett, die genau diese Belegung zeigt, übernimmt RSR ohne Wertung (A730); als Hand gezählt,
    hätte sie B5 bis zum Ende des nächsten Kampfes angehalten. Eine andere erste Änderung bleibt seine Hand.
    *Gegenthese:* Er stellt nach dem Brett von Hand genau die alte Belegung her. Dann übernimmt RSR sie ebenso, und B5
    plant vor dem nächsten Kampf; seine Belegung war dieselbe, die B5 vor dem Brett gesetzt oder er gewählt hatte.
    *Ausgeschlossen:* eine Frist nach dem Gebietswechsel – eine feste Zahl ohne Bezug zum Spiel.
  - *Was als Nächstes kommt:* Der nächste Gegner ist der nächste lebende Gegner, der noch nicht kämpft, in RSRs
    Gegnerliste (48 y, in Sicht). Trägt er das Boss-Symbol (`BNpcBase.Rank` 2 oder 6, `IsBossFromIcon`), kommt ein Boss:
    ein Ziel. Sonst ein Rudel: so viele Gegner, wie im letzten Kampf in diesem Gebiet zugleich gegen ihn, seine Gruppe
    oder seinen Begleiter kämpften – nicht die, die ein anderer Spieler daneben bekämpft –, mindestens so viele, wie seit
    dem letzten Kampf zusammen in Reichweite einer Fläche um einen nächsten Gegner standen. Diese Zahl steigt bis zum
    nächsten Kampf nur. Neu gelesen wechselte sie beim Gehen mit dem jeweils nächsten Gegner: Am 04.11.2026 setzte RSR in
    1,5 s sechsmal abwechselnd Vespula und Raptor (Rudel aus einem, dann aus zwei Gegnern; A523). Es entscheidet der
    Gegner mit dem kleinsten Abstand: Ein Boss weiter hinten ändert nichts, solange ein Gegner ohne Symbol näher steht;
    nach dem Rudel plant RSR neu. Preis: Folgt der Boss ohne Pause auf das Rudel, steht die Rudel-Belegung.
    - *Flächen treffen nicht das ganze Rudel* (A1260): B5 und das Hornfenster des Crucible rechnen eine Fläche als
      Treffer auf das Ziel und den gemessenen Anteil der übrigen Gegner. RSR misst ihn an jeder Dressur und jedem
      Entfesseln mit Fläche: getroffene Gegner gegen die, die gerade gegen dich, deine Gruppe oder deinen Begleiter
      kämpfen, je Radius; ein Radius mit wenigen Einsätzen lehnt sich an den Anteil aller Flächen an, und vor dem ersten
      Einsatz gilt das ganze Rudel. *Preis:* Ein Kegel und ein Kreis gleichen Radius (12 y: Foul Breath und Tail Screw) teilen sich den Wert; getrennt
      hätte jede Form noch weniger Einsätze je Sitzung, und die Anlehnung an alle Flächen glättete den Unterschied wieder.
      - *Messung* (26 Mitschnitte bis zum 22.12.2026, nur Bretter, Kämpfe mit mindestens zwei Gegnern): Ein Radius von
        8 y traf bei zwei Gegnern im Mittel 1,17 (41 Einsätze), bei dreien 1,85 (26), bei vieren 2,60 (10); 12 y traf bei
        dreien 1,89 (9); Meteor (18 y) traf 5,75 von 6,00 (4).
      - *Im Kampf:* Vor drei Gegnern zählte Entfesseln des Raptors (1.000 in 12 y) 3.000 und schlug Final Sting der
        Vespula (2.000 auf ein Ziel); erwartet sind rund 1.900. Jetzt steht der Begleiter auf dem Horn, der dort mehr
        Schaden macht. Heilen, Schützen und Aufhalten gehen weiter vor.
      - *Optionen:* (0) das ganze Rudel – überschätzt Flächen um das Anderthalbfache und mehr. (A) aus den Orten der
        Gegner vor dem Kampf rechnen – auf den Brettern stehen sie noch nicht, und das Rudel verschiebt sich mit dem
        Kampf. (B) gebaut. *Preis:* Der Anteil gilt je Sitzung; bis zu den ersten Einsätzen bleibt die alte Schätzung.
      - *Falsifikation:* (1) *Kein Defekt:* widerlegt an der Messung. (2) *Option falsch:* In einer Gruppe mit Tank trifft
        eine Fläche mehr; dann misst RSR dort mehr. (3) *Ausgeliefert, und nichts ändert sich?* Gegen Bosse, gegen einen
        einzelnen Gegner und wo ein Begleiter wegen Heilung oder Schutz gesetzt wird.
    - *Beleg zum Boss-Symbol:* Die drei Bosse der Kupferglocken-Mine tragen Rang 6, 6 und 2 (Kottos, BNpcBase 14460;
      Zorniger Ichor, 14448; Gyges der Große, 14537), ihre Gegner davor 0 (14449, 1401, 1421; xivapi v2, 04.11.2026). In
      seinem Mitschnitt vom 02.11.2026 standen die Bosse 13 bis 30 s vor dem ersten Treffer in der Objektliste.
  - *Wie viel Sicherheit:* Vor einem Boss zwei Begleiter, die heilen oder schützen, mit einem lebenden Heiler in der Gruppe einer
    (A1712); nach einer Gefahr in diesem Gebiet einer mehr – vor einem Rudel also einer, vor einem Boss drei oder zwei. Gefahr ist, was B2 so nennt (vorausberechnete
    Gesundheit unter der Linie der Fähigkeitsheilung oder Klasse 1), dazu ein Tod; sie gilt bis zum Gebietswechsel.
    - *Messgröße der Wahrscheinlichkeit:* der Boss selbst – er kämpft länger als ein Rudel und trifft mit Angriffen,
      denen man nicht ausweicht; ob das für einen bestimmten Boss gilt, misst erst der Kampf (B2) – und die Gefahr, die
      RSR in diesem Gebiet gemessen hat, also die Schadensrate gegen ihn mit allem, was die Gruppe heilt. Seine drei Tode
      vom 02.11.2026 fielen gegen Bosse, belegen die Regel aber nicht: Seine Begleiter damals heilten nicht, und auch B2
      hätte nichts rufen können (A489); in Sägerschrei kam die Gefahr im dritten Rudel, vor jedem Boss. Ein Heiler in der
      Gruppe zählt im gemessenen Teil mit; im festen Teil vor dem Boss misst ihn nichts, deshalb zählt er dort eigens.
    - *Warum mit lebendem Heiler einer genügt:* Die heilenden Dressuren heilen nur dich, und dich heilt dort schon er; die Regeln A636, A639 und
      A642 („B2 – Gefahr zuerst“) gelten aus demselben Grund nur ohne ihn. Zwei statt einem kosten am Boss im Mittel 5,7 % Schaden, wo keine Gefahr kommt.
      *Preis:* Stirbt der Heiler im Bosskampf, ist einer da statt zwei; die Hörner lassen sich im Kampf nicht umsetzen. In 36 von 324
      gerechneten Fällen deckt einer eine spätere Gefahr schlechter als deine festen Hörner. Nach der ersten Gefahr im Gebiet sind es zwei.
    - *Bis zum Gebietswechsel, nicht nur nach dem letzten Kampf:* Sonst verhinderte der sichere Begleiter die Gefahr,
      fiele beim nächsten Kampf weg und käme danach wieder; jeder zweite Kampf ohne ihn.
    - *Die Gefahr eines Gebiets über die Sitzung hinaus* (A638; sein Vorschlag vom 06.11.2026:
      „für jedes noch anstehende dungeon oder raid, wo der beastmaster noch begleiter bekommen kann, vorab eine prüfung
      der möglichen kämpfe durchgeführt werden, damit nicht immer die falschen begleiter vorab ausgesucht werden").
      RSR merkt sich je Gebiet die höchste Stufe, auf der dort eine Gefahr eintrat (gelernte Datei
      `DangerousAreas.json`, nur steigend). Betrittst du das Gebiet auf dieser Stufe oder darunter, gilt die Gefahr ab
      dem ersten Pull: vor jedem Rudel einer, vor jedem Boss drei, die heilen oder schützen – sonst erst nach der ersten
      Gefahr. Auf einer höheren Stufe weiß RSR es nicht und wartet auf die erste Gefahr. Ein Patch hebt die gemerkte
      Gefahr nicht auf (Konzept 13, „Stufe 7: Gelernte Listen außerhalb der Schadenstabellen“,
      „Gefahrgebiete des Beastmasters“): Eine Widerlegung bräuchte ruhige Kämpfe im Gebiet, und die macht der
      zusätzliche Begleiter selbst – der Messwert hinge von dem ab, was die Regel steuert; ihn wegzulassen, um zu
      messen, setzte dich der Gefahr aus, gegen die er steht. Preis: ein Begleiter mehr, der heilt oder schützt, in
      einem Gebiet, das ein Patch entschärfte, bis du es überstufst. Auf Stufe 50, der Höchststufe des
      Beastmasters, und unter Stufensynchronisation gibt es kein Überstufen; eine Gefahr dort gilt in diesem Gebiet
      weiter, auch nach besserer Ausrüstung oder in einer Gruppe mit Heiler, und kostet vor jedem Rudel den Platz eines
      Schadensbegleiters. *Bleibt so, mit Grund* (A1260): Von den acht gemerkten Gebieten seines Stands vom 22.12.2026
      tragen nur zwei Bretter des Crucible Stufe 50, und dort kehrt die Gefahr mit jedem Lauf wieder; die sechs übrigen
      sind überstuft oder Bretter niedrigerer Stufe. Ein Verfall nach gestiegenen maximalen LP brauchte eine zweite
      gelernte Tabelle für eine Lage, die nicht vorkam, und ein Futter höbe die Gefahr auf. Löschen kann sie der Spieler
      mit `DangerousAreas.json`; der Reiter „Dangerous areas“ zeigt sie nur (Konzept 13, Regel 10; seine Vorgabe A173: kein
      Knopf dafür).
      - *Im Kampf vorher:* Am 06.11.2026 betrat er Sägerschrei um 18:04; die ersten drei Kämpfe gingen ohne verlangten
        sicheren Begleiter (18:04:16: Worm, Raptor, Cu Sith), im dritten trat um 18:05:31 die Gefahr ein, ab da einer vor
        jedem Rudel und drei vor jedem Boss. Am 04.11.2026 war er schon einmal dort und starb gegen die
        Myrmidonen-Prinzessin (A530). *Nachher:* Beim nächsten Betreten auf derselben Stufe gilt die Gefahr ab dem ersten
        Pull.
      - *Warum die Stufe:* Eine Gefahr auf Stufe 25 sagt etwas über Stufe 25 und darunter; mit höherer Stufe wird ein
        Dungeon leichter, und eine Gefahr von früher hielte sonst für immer einen Schadensbegleiter vom Horn.
      - *Warum nicht vor dem ersten Lauf:* Die Spielblätter nennen je Inhalt nur den letzten Boss
        (`InstanceContent.BNpcBaseBoss`, xivapi 06.11.2026), keine Mechaniken. BossMod meldet seine Vorhersagen erst im
        Kampf; seine Module (BossModReborn 27be422, 05.11.2026, Werkzeugquelle) führen je Boss die Aktionen mit Form und
        Rolle – beim Riesen-Tunnelwurm etwa Bodenloser Sand als „raidwide", Sandsturm und Sandzyklon als Einzelziel –,
        aber keine Schadenswerte und keine Rudel. Vorab aus ihnen gelesen hätte B5 vor einem Boss nur, was es dort
        ohnehin tut: zwei, die heilen oder schützen; die Gefahr in Sägerschrei kam im dritten Rudel (unter
        „Messgröße der Wahrscheinlichkeit“). Deshalb nicht gebaut; die Gefahr eines Rudels sagt vor dem ersten Lauf
        keine Quelle voraus.
      - *Preis:* Auf dieser Stufe gehen auch die Rudel des Gebiets mit einem Schadensbegleiter weniger – wie nach
        der ersten Gefahr („Bis zum Gebietswechsel").
      - *Gegenthese (ausgeliefert, und nichts ändert sich):* Beim ersten Lauf und auf einer höheren Stufe gilt nichts
        Neues; trat die Gefahr wie am 06.11.2026 früh im Lauf ein, änderte sich nur der Anfang. Der Gewinn liegt im
        zweiten und jedem weiteren Lauf auf seiner Stufe – beim Fangen läuft er dieselben Dungeons mehrmals.
  - *Die Wahl* unter allen freigeschalteten Begleitern mit Katalogeintrag, auf der Stufe des Spielers; was ein Horn
    gerade hält, auch ein leeres, bleibt eine Wahl (sonst bliebe bei weniger Begleitern als Hörnern keine Belegung übrig):
    1. so viele, die heilen oder schützen, wie verlangt – wie B2 es liest, je Horn nach dem, wofür es One with Nature
       verbraucht; Aufhalten nach C1 zählt nur vor einem Rudel;
    2. darunter die Art, die diesen Kampf am besten deckt: vor einem Boss einer, dessen Dressur heilt – B2 hält ihn die
       ganze Gefahr draußen, ein Schutz aus Entfesseln endet nach 48 s –; vor einem Rudel einer, dessen Entfesseln es
       aufhält (C1);
    3. der meiste Schaden gegen diesen Kampf: die Dressur und, auf einem Horn, das One with Nature für Entfesseln
       verbraucht, das Entfesseln – je Attacke-Wert mal die Gegner, die seine Fläche erreicht, auf ein Ziel einmal; ein
       Mehrfachtreffer („fivefold“, „sixfold“, „sevenfold“) mit der Zahl seiner Treffer;
    4. nach einer Gefahr im Gebiet mehr, die heilen oder schützen;
    5. möglichst viele seiner Begleiter auf ihrem Horn;
    6. mehr, die heilen oder schützen, dann mehr, deren Dressur heilt.
  - *Rückzug vor dem nächsten Kampf (A681):* Steht nach einem Kampf ein Begleiter ohne One with Nature draußen, schickt
    RSR ihn außerhalb des Kampfes mit dem Begleiterbefehl „Lauf" fort (PetAction 1, englisch „Away", „Du schickst dein
    Familiar weg", xivapi v2 de). Danach ist kein Begleiter draußen: B5 setzt alle drei Hörner, und der Ruf außerhalb
    des Kampfes bringt den nächsten mit One with Nature. Ein Rückzug außerhalb des Kampfes setzt keine Abklingzeit
    („Retreat outside of combat will not affect recast timer", Wirktext 44881; Ruf 1 s, außerhalb 2 s Abklingzeit).
    - *Bedingungen:* RSR an; nicht im Kampf; du lebst und wirkst nicht. Ein Ruf gibt One with Nature (Battlehorn
      Mastery, Stufe 18), sonst brächte der neue Ruf nichts. Unter Stufe 18 gilt nur
      der zweite Zweck, ein freies Horn für B5 (A1260): Kommt ein Boss, heilt die Dressur des Begleiters draußen nicht und
      hast du einen, dessen Dressur heilt, geht der Begleiter draußen einmal je Kampf mit „Lauf“ fort. Sonst ginge er auf
      Stufe 8 bis 17 in den Boss, obwohl B5 einen heilenden setzt (unter Stufe 10 gibt es nur ein Horn, und kein
      Scheidender Schlag schickt seinen Begleiter fort, R1). Vor einem Rudel bleibt er draußen.
      Der Begleiter draußen ist nicht der deiner
      Kinship (`KinshipBattlehorn`): Ihr Ablauf steht still, solange er draußen ist, und sein Horn neu zu rufen nähme
      sie (BossMods BST-Rotation von xan, awgil/ffxiv_bossmod 6e410ef8b, 03.11.2026, Werkzeugquelle). Keine Zuweisung
      wartet auf den Server, er tritt nicht schon ab. Das Spiel nimmt den Befehl an
      (`ActionManager.GetActionStatus(PetAction, 1)` ist 0). Nicht auf einem Brett des Crucible: Dort setzt das
      Hornfenster vor jedem Kampf die Hörner, und der Begleiter draußen geht mit ihm; ein Ruf nach dem Rückzug brächte
      dort nichts, weil der Begleiter draußen ohnehin mit dem Hornfenster geht (gemessen 08.11.2026, A683).
    - *Gemessen (08.11.2026, Build b184ee7fc, zwei Sitzungen):* 30 Rückzüge, 17 außerhalb der Bretter (Sägerschrei,
      Mor Dhona) und 13 auf ihnen. Der Begleiter ging nach 0,07 bis 0,45 s. Außerhalb der Bretter kam der neue Ruf vor
      dem nächsten Pull, in einer Kette kurzer Kämpfe etwa 43 ms vor Kampfbeginn. Zweimal lehnte das Spiel im Augenblick
      des Kampfendes ab (Status 579, „Cannot execute at this time."); der Begleiter blieb.
    - *Beleg und Selbstmessung:* Dass der Befehl einen Begleiter fortschickt, belegen nur Werkzeugquellen. BossMods
      BST-Rotation schickt ihn vor dem Pull, um One with Nature zu erneuern (ab Werk an). BeastMastr
      (Zinochron/BeastMastr c52b572, 21.09.2026) nutzt den Nachbarbefehl „Heel" (PetAction 2) für Begleiter im Kampf.
      RSR misst es selbst: Steht derselbe Begleiter einen GCD nach dem Befehl noch draußen, schickt RSR ihn in dieser
      Sitzung nicht mehr (Zeile „beastmaster: Away did not retreat …" in `DefenseTrace.log`). Beginnt davor ein Kampf,
      urteilt RSR nicht: Dann kann der Kampf den Begleiter gehalten haben. Lehnt das Spiel ab, nennt die Zeile
      „beastmaster: the game refuses Away (status …)" den Grund, einmal je Sitzung. Nach „Away did not retreat“ gilt für
      die Sitzung der Ablauf ohne Rückzug („Preis“ unter „Rückzug vor dem nächsten Kampf“); eine Ablehnung des Spiels
      gilt nur für diesen Augenblick (die gemessenen, Status 579, fielen auf das Kampfende), und vor dem nächsten Kampf
      versucht RSR es wieder.
    - *Was im Kampf anders wird* (aus den Wirktexten gerechnet, nicht gemessen):
      - *Ohne Rückzug:* Der alte Begleiter geht am nächsten Pull beim ersten Webfenster mit dem Scheidenden Schlag
        (1.000, unter Lingering Vantage 1.500, 8 y). Sein Horn klingt ab da 90 s ab, und erst der nächste Ruf (1 s) bringt ein Entfesseln oder Borrow.
      - *Mit Rückzug:* Der nächste Begleiter steht am Pull mit One with Nature draußen. Sein Entfesseln – vor einem Rudel
        etwa War Cry, 750 und 15 s Betäubung – fällt einen GCD und den Ruf früher.
      - *Über den Kampf:* Jedes Horn ruft im Kampf einmal je 90 s, denn sein Rückzug startet die Abklingzeit. Ohne
        Rückzug verbraucht der alte Begleiter den Platz seines Horns mit einem Scheidenden Schlag ohne Entfesseln. Mit
        Rückzug bringt dieses Horn einen ganzen Zyklus: ein Entfesseln oder Borrow mehr. Dessen Lingering Vantage
        (Entfesseln ab Stufe 44, Borrow ab 46) hebt den Scheidenden Schlag des neuen Begleiters auf 1.500.
      - *Sicherheit:* Ein heilender, schützender oder aufhaltender Begleiter, den B5 für den Kampf gesetzt hat, wirkt
        ab dem Pull.
    - *Preis:* In einem Kampf, der endet, bevor der neue Begleiter abtritt, fehlt der Scheidende Schlag des alten am Pull
      (1.000 auf Ziel und Umstehende, unter Lingering Vantage 1.500; bei kurzen Pausen läuft es am Pull oft noch); dafür kommt das Entfesseln des neuen, das nur Schaden bringt, wenn dieses
      Entfesseln Schaden macht. In längeren Kämpfen kommt der Scheidende Schlag vom neuen Begleiter, einen Einsatz
      später. Läufst du und kommt der Pull, bevor der Ruf gelingt,
      ruft RSR im Kampf sofort; das Horn klingt nicht ab. Dann fehlt nur dieser Schlag, und das Entfesseln kommt eher
      als ohne Rückzug, weil kein Scheidender Schlag davor steht. Ohne Rückzug – Kinship, unter Stufe 18, abgelehnt, RSR
      aus – bleibt das Horn des Begleiters draußen: Was eine Zuweisung mit ihm macht, ist nicht gemessen, denn die Probe
      änderte nur Hörner ohne Begleiter draußen. Dann setzt RSR die beiden anderen, und am Pull geht er mit dem
      Scheidenden Schlag.
    - *Universell zuerst:* nur beim Beastmaster. Bei keinem anderen Job gibt ein Ruf einen Vorrat, der mit dem
      Begleiter wechselt; Beschwörer und Gelehrter rufen ohne solchen Zusatz. Die Stufen darüber bleiben leer.
    - *Gegenthesen, mit Versuch der Widerlegung:*
      - „Kein Defekt, der alte Begleiter schlägt ja zu": Der Schlag ersetzt kein Entfesseln; gerechnet unter „Was im Kampf
        anders wird“.
      - „Ein Ruf eines anderen Horns tauscht den Begleiter auch, ohne Befehl": widerlegt. Das Spiel sperrt jedes Horn,
        solange ein Begleiter steht oder abzieht (`BasicCheck:GameStatus`, Spuren vom 05. und 06.12.2026, unter
        „Bereit, aber nicht genutzt im Crucible“); nur der Rückzug macht den Platz frei.
      - „Ausgeliefert, und nichts ändert sich": wenn das Spiel den Befehl für Begleiter nicht führt. Dann schreibt RSR
        das einmal und bleibt beim Ablauf ohne Rückzug. Ebenso, wenn der Begleiter schon im Kampf abtrat, wenn er die
        Kinship trägt oder unter Stufe 18.
  - *Was im Kampf anders wird* (seine Hörner vom 02.11.2026: Gespenst – sein Entfesseln Odium heilt –, Fledermaus –
    ihre Dressur heilt –, Opo-Opo; Ergebnis des Modells unter „Gerechnet“):
    - Vor einem Rudel setzt RSR Büffel und Raptor auf die beiden Hörner, die entfesseln. War Cry trifft das Rudel mit
      750 und betäubt es 15 s, Foul Breath trifft es mit 1.000; Opo-Opo bleibt auf dem Horn, das borgt (Fläche wie die
      anderen).
    - Vor dem Boss: Fledermaus und Schleim, deren Dressur heilt; Opo-Opo steht noch draußen. Kommt die Gefahr, ruft B2
      einen der beiden und hält ihn draußen, bis sie vorbei ist.
    - War er im Dungeon schon in Gefahr, kommen vor dem Boss Pugil, Schleim und Fledermaus.
  - *Gerechnet* (`bst_assign_model.py` auf dem Zyklus von `bst_horn_model.py`, 04.11.2026; Annahmen dort benannt: die bis
    Stufe 22 fangbaren Begleiter, seine darunter, drei Rudel zu fünf je 45 s, ein Boss 150 s mit Gefahr ab 30 s):
    - Gegenüber seinen festen Hörnern auf den Rudeln +20,8 % Attacke-Wert, wenn jede Fläche alle fünf Gegner trifft, +17,4 %, wenn sie drei trifft
      (rund der gemessene Anteil, „Flächen treffen nicht das ganze Rudel“); die Belegung ist dieselbe. Am Boss +1,5 %, die Gefahr dort wie zuvor
      zu 100 % gedeckt. „Gedeckt“ heißt: Mit Beginn der Gefahr ist ein Begleiter bereit oder draußen, der heilt oder
      schützt; ob seine Heilung reicht, sagt es nicht.
    - Über 324 Fälle (Rudel 15 bis 90 s mit 2 bis 8 Gegnern, Boss 60 bis 300 s, Gefahr ab 2, 30 oder 100 s, vier
      Hornsätze): auf den Rudeln nie weniger, im Mittel 20,6 % mehr. Ohne Gefahr am Boss −5,9 % schlimmstenfalls, −1,6 % im Mittel; mit
      Gefahr bis −16,9 %, weil B2 den heilenden Begleiter draußen hält (Preis von B2, „B2 – Gefahr zuerst“). Die Gefahr nie schlechter
      gedeckt als mit seinen Hörnern, im Mittel um 0,29 des Anteils besser.
  - *Lagen:* In der offenen Welt und in FATEs ebenso: Ein Rudel ist, was zuletzt zugleich kämpfte; ein FATE-Boss mit
    Symbol gilt als Boss. In der Gruppe mit Heiler sieht RSR seltener eine Gefahr; die Rudel bleiben dann reiner Schaden.
    Unter Stufe 8 unterscheidet die Begleiter nichts (keine Dressur, Entfesseln ab 18, Borrow ab 22), und B5 setzt
    nichts um; von 8 bis 17 zählt nur die Dressur, ab 18 dazu Entfesseln, ab 22 Borrow. Unter 10 und 20 setzt RSR nur
    die Hörner, die es gibt. Unter 30 kommt Entfesseln nicht mit jedem Ruf (30 s Abklingzeit); die Wahl zählt es trotzdem, B2 prüft
    im Kampf, ob es kommt. Stufensynchronisation: auf der synchronisierten Stufe. BossModReborn liest die Regel nicht.
  - *Spur:* Jede Zuweisung schreibt eine Zeile ins `DefenseTrace.log` – was kommt (Boss mit Namen oder Rudel mit Zahl),
    die verlangte Sicherheit, je Horn alter und neuer Begleiter – und danach, ob der Server sie nahm. Ändert sich der Plan,
    ohne dass eine Zuweisung nötig ist, eine Zeile „kept". Die Zustandszeile nennt die Option.
  - *Preis:*
    - Seine eigene Belegung ändert sich zwischen den Kämpfen; wer sie selbst setzt, schaltet die Option aus.
    - Folgt der Boss ohne Pause auf ein Rudel, steht beim Boss die Rudel-Belegung, weil vor dem Rudel ein Gegner ohne
      Symbol der nächste war; B3 wählt unter ihr.
    - Ein Boss, der erst beim Betreten der Arena erscheint und sofort angreift, findet die Rudel-Belegung vor; B3 wählt
      unter ihr, und auf ein Ziel bringen Flächen-Dressuren gleich viel.
    - Entfesseln, die schwächen oder stärken (Verwundbarkeit, Gruppenstärkung), zählen nicht als Schaden, wie in B1 bis
      B3.
  - *Verworfen:*
    - Nichts setzen: auf den Rudeln 14,9 bis 17,2 % weniger als mit B5 (Gerechnet).
    - Nur nach dem letzten Kampf: Vor dem Boss stünde die Rudel-Belegung.
    - Feste Vorlagen je Inhaltsart wie bei Daedalus: Sie kennen weder seine Begleiter noch seine Stufe, und im Dungeon
      gälte „Rudel" auch für den Boss.
    - Einer statt zwei vor dem Boss: unter „Antithesen“ gerechnet und nach seiner Gewichtung verworfen; das Horn des
      einen heilenden Begleiters klingt dann ab.
    - Nur die Dressur werten: Das setzt vor ein Rudel Gespenst und Pugil, deren Entfesseln keinen Schaden macht, statt Büffel
      und Raptor; auf den Rudeln 23 % weniger als mit B5 und 7 % weniger als mit seinen festen Hörnern, die Gefahr am Boss
      ebenso gedeckt.
    - Das Horn des Begleiters draußen mit umsetzen: Was mit ihm geschieht, ist nicht gemessen. Der Rückzug vor dem
      nächsten Kampf („Rückzug vor dem nächsten Kampf“, A681) macht das Horn frei, ohne darauf angewiesen zu sein.
    - Einen Heiler in der Gruppe auch vor einem Rudel eigens zählen: Dort entscheidet allein die gemessene Gefahr, und die enthält ihn schon.
  - *Antithesen, mit Versuch der Widerlegung:*
    - „Eine Boss-Belegung bringt keinen Schaden, jede Dressur hat 500": Für die Dressur auf ein Ziel stimmt das bei 41
      der 50 Begleiter (500 bei 100 Begleiter-TP); neun bringen dort 450 und erst mit vollen Begleiter-TP mehr (1.500
      gegen 1.250; xivapi 44963 und weitere, 16.12.2026). Vor dem Boss wählt B5 nach Sicherheit, und das Entfesseln
      zählt anders: Büffels Betäubung wirkt gegen die oft immunen Bosse nicht, sein Entfesseln zählt dort nur mit seinem
      Schaden (Aufhalten nach C1 zählt nur vor einem Rudel). Hält als Einschränkung: Der Gewinn am Boss liegt in der
      gedeckten Gefahr, nicht im Schaden (+1,5 %).
    - „Zwei sichere vor jedem Boss kosten Schaden, auch wo keine Gefahr kommt": Gegenüber einem kosten sie im Mittel
      7 % Schaden am Boss, wo keine Gefahr kommt; mit einem ist dafür in 36 von 324 Fällen (11 %) eine spätere Gefahr
      schlechter gedeckt, im Grenzfall gar nicht. Gegenüber seinen festen Hörnern, die schon zwei heilende tragen, sind
      es −1,6 % im Mittel, −5,9 % schlimmstenfalls. Nicht widerlegt; nach seiner Gewichtung – Sicherheit vor Schaden –
      überwiegt die Deckung.
    - „Die Gefahr bis zum Gebietswechsel hält nach einem einzelnen Fehler einen sicheren Begleiter": trifft zu. Mit
      einem, der zugleich Fläche hat und aufhält (Büffel, Ziz, Chimäre) oder heilt (Gespenst), bleibt die Fläche der Dressur;
      es fehlt das Entfesseln des verdrängten Begleiters: beim Gespenst (Odium macht keinen Schaden) 750 bis 1.000 je getroffenem Gegner
      und Einsatz, bei Ziz und Chimäre (je 450) 300 bis 550, beim Büffel (750) nichts, wo er ohnehin auf dem Horn stünde (Wirktexte 44960, 44976, 45010,
      44986, 45002). Wer allein Einzelziel-Heiler hat, verliert auf einem Horn auch die Fläche der Dressur.
    - „Der nächste Gegner ist nicht der nächste Kampf": In der offenen Welt steht oft einer näher, den er nicht angreift;
      dann gilt seine Art. Ein Rudel zählt ab dem ersten Kampf nach dem letzten Kampf, und ein Boss in der Nähe bringt die
      Boss-Belegung, die auf ein Ziel nichts an Dressur kostet.
  - *Gegenhypothesen:*
    - Kein Gewinn: Hat er nur Einzelziel-Begleiter, oder steht das Beste schon auf den Hörnern, ändert B5 nichts; die
      Zeile „kept" zeigt es.
    - Option falsch: siehe Antithesen. Ein Gegner ohne Boss-Symbol (Elite, manche FATE-Gegner) gilt als Rudel der letzten
      Größe; B2 und B3 wählen im Kampf weiter.
    - Ausgeliefert, und er fällt trotzdem: Liegt die Schadensrate des Gegners über der Heilung der Dressur, verlängert
      die Belegung den Kampf, sie gewinnt ihn nicht. Gemessen in Sägerschrei am 04., 06. und 08.11.2026 (Verdauen 70 bis
      90 LP je Einsatz, bei fehlenden Begleiter-TP alle 30 s, A530; Fledermaus 23 bis 47 LP je Sekunde gegen 65 bis 89
      des Riesen-Tunnelwurms; A683). Dagegen wirken B2, der Heiltrank und die Wahl des Inhalts, nicht B5.
    - Ausgeliefert, und nichts ändert sich – warum? Ohne Begleiterliste oder Katalog plant RSR nicht (Zustandszeile),
      im Crucible nicht (dort K6, Konzept 21), ohne sichtbaren Gegner nicht. Folgt ein Kampf ohne Pause auf den anderen, gibt es kein Fenster
      außerhalb des Kampfes. Nimmt der Server nicht an, zeigt es die Zeile „NOT TAKEN".
- *Der Weg über das Bestienbuch* (Daedalus, ofnature/Daedalus e3a16de vom 01.11.2026, `BattlehornAssigner`,
  `BattlehornGame`; Werkzeugquelle, nach eigener Angabe im Spiel aufgezeichnet): Ein Plugin bedient das Buch wie der
  Spieler. Es öffnet das „Bestienbuch des Bändigers" (Hauptkommando, MainCommand 100), blättert über dessen Rückruf
  (`3, Seite`; 25 Begleiter je Seite in der Reihenfolge ihrer Nummer im Buch), öffnet mit `8, Kachel` das Kontextmenü
  eines Begleiters und wählt dort den Eintrag des Horns (Eintrag 0, 1, 2 für Horn I, II, III; Rückruf des Menüs
  `0, Eintrag, 0`). Nach etwa einer Sekunde liest es die Hornplätze zurück; die Zuweisung geht über den Server.
  - Ein Eintrag für das Horn, auf dem der Begleiter schon sitzt, nimmt ihn herunter.
  - Filter oder Sortierung des Buchs verschieben die Kacheln; dann landet die Wahl falsch.
  - Daedalus setzt nur außerhalb des Kampfes und erkennt den Menüeintrag am englischen Wort „Battlehorn".
- *Analogien* (seine Frage, 03.11.2026, mit seinem Hinweis auf den Blaumagier und auf BOCCHI in Kreszentia):
  - *Blaumagier in RSR:* liest das aktive Set jeden Frame und schreibt es nur außerhalb des Kampfes, Platz für Platz
    (BLU, „Das Set“, Punkt *RSR am Code*, und „Alle gelernten Zauber nutzen: das Set“).
  - *Setzer im Client:* Für den Blaumagier kennt FFXIVClientStructs Setzer (`ActionManager.SetBlueMageActions`,
    `AssignBlueMageActionToSlot`, `SwapBlueMageActionSlots`), für Kreszentia
    `PublicContentOccultCrescent.ChangeSupportJob(byte)`. Beides gilt auf b69073a vom 02.11.2026.
  - *BOCCHI* (OhKannaDuh/BOCCHI 9403174 vom 24.10.2026, AGPL-3.0, nur gelesen) ruft `ChangeSupportJob` direkt auf:
    - nur außerhalb des Kampfes und erst 4 s nach seinem Ende;
    - nicht beim Wirken, Springen oder Gebietswechsel (`PhantomJobChangeGate`);
    - danach wartet es höchstens 5 s auf den Status des neuen Phantomjobs.
  - *Für den Beastmaster:* Die Leseseite ist dieselbe. RSR liest die drei Hörner aus dem `ActionManager`
    (`BeastmasterRotation.CurrentPets`), wie das Blaumagier-Set. Die Folgeaktionen eines Begleiters hängen an seinem
    Horn wie Folgezauber an ihrem Platz. Eine Funktion wie `ChangeSupportJob` kennt der Client für die Hörner nicht;
    die Zuweisung ist ein allgemeiner Serverbefehl („Der Befehl").
  - *Was davon nutzbar ist:* Der Klick im Buch geht über `GameMain.ExecuteCommand` („Der Befehl"). RSR setzt
    die Hörner wie BOCCHI den Phantomjob nur außerhalb des Kampfes (B5) und liest die Hornplätze danach zurück.

**Aufzeichnung des Bestienbuchs** (sein Auftrag vom 02.11.2026: „bau die aufzeichnung, sie soll sich dann aktivieren,
wenn das buch auf ist, und deaktivieren, wenn es geschlossen wurde"; A488):
- *Wann:* vom Öffnen des Bestienbuchs (`XBMMonsterNotebook` aufgebaut oder gezeigt) bis zum Schließen (abgebaut oder
  verborgen). Sonst schreibt sie nichts; keine Option, sie kostet nur, solange das Buch offen ist. Ihr erster Zweck, den
  Befehl der Hornzuweisung zu finden, ist erfüllt („Der Befehl“); sie bleibt als Messmittel, falls ein Patch den Befehl
  ändert; die Datei beginnt mit jedem Laden des Plugins neu und hält so nur die laufende Sitzung (A1260) – für einen
  geänderten Befehl zählt die letzte.
- *Was, je Zeile mit Uhrzeit, Kampfstatus und den drei Hornplätzen (Nummer im Buch und Begleiter):*
  - jedes Ereignis, das ein Agent empfängt (Agent, Art, alle Werte) – das ist der Rückruf, den ein Klick im Buch oder
    im Menü auslöst;
  - jedes Klickereignis an Bestienbuch und Kontextmenü (Ereignisart, Parameter), ohne das Überfahren mit dem Zeiger
    (A989: 8.622 der 17.257 Zeilen seines Abschnitts vom 28.11.2026 um 03:09 waren MouseOver und MouseOut; dieselbe
    Auswahl wie bei der Crucible-Fensterspur);
  - jedes Kontextmenü, das aufgeht oder sich erneuert, mit allen Werten, also den Einträgen im Wortlaut des Clients;
  - jede Änderung der Hornplätze, sobald der Server sie bestätigt, und jeder Wechsel des Kampfstatus;
  - jeder Aufruf von `GameMain.ExecuteCommand` (Befehl, vier Werte, Ergebnis), auf den der Client einen Klick abbildet
    (A505). Der Abschnitt nennt am Anfang, ob der Mithörer dafür steht, und am Ende, wie viele Aufrufe kamen. Null bei
    einer Zuweisung heißt: Die Hörner gehen nicht über diesen Befehl.
- *Wo:* `BestiaryTrace.log` im Konfigurationsordner von RSR neben `DefenseTrace.log` (der Ordner, den Dalamud dem Plugin
  gibt). Jede Öffnung des Buchs beginnt einen Abschnitt mit Datum, Uhrzeit, Version und Commit; die Datei wächst,
  Löschen setzt sie zurück.
- *Was sie nicht tut:* Sie klickt nichts, sendet nichts und ändert nichts; sie hört nur zu. Auch den Befehlsaufruf
  reicht sie unverändert weiter. Der Mithörer darauf steht nur, solange das Buch offen ist.

**Fremde Werkzeuge zum Beastmaster** (seine Fragen vom 02.11.2026, ob Masterbeast, BeastHelper, BeastmasterAssist und
Daedalus RSR verbessern können; A488; Stand: Kriss-Hietala/BeastmasterAssist db9e2e3 vom 14.09.2026, MIT;
Rin-0617/BeastHelper be40a1e vom 26.10.2026, AGPL-3.0; lexxxgo/Masterbeast 712bddd vom 19.09.2026, ohne Lizenz;
ofnature/Daedalus e3a16de vom 01.11.2026, GPL-3.0 und LGPL-3.0). Alle Werkzeugquellen; Code nur gelesen.
- *Daedalus* (Rotation für alle Jobs, Beastmaster „Artemis"): der Weg über das Bestienbuch
  („Der Weg über das Bestienbuch“); Daedalus' Beobachtung zur Abklingzeit der Hörner (70 s allein), die mit dem Wirktext
  – Beginn erst mit dem Rückzug – zu R1 führte (A488); vorgefertigte Belegungen nach Inhalt (Einzelziel, Dungeon-Rudel,
  Gruppenunterstützung, Leveln) mit Begleitern, deren Wert jenseits von Schaden, Heilung und Schutz liegt (Betäubung,
  Einfrieren, Verwundbarkeit, Gruppenstärkung) – daraus C1 bis C3 unter „Was gilt" (A491). Geprüft ohne Defekt: Daedalus
  wartet nach der Dressur, bis die Aktion des Begleiters gelandet ist, weil eine sofort folgende Axt sonst vor ihr
  auflöst und die Kombo verkehrt herum schließt; in RSR verlangt die Axt nach der Dressur das Herz, das erst die
  gelandete Dressur gibt („Die Rotation als Ganzes: Wohin die TP gehen“). Anfreunden: Daedalus markiert etwa 20 s vor dem
  geschätzten Tod; für RSR verworfen unter A2, „Verworfen“ (noch mehr LP beim Markieren).
- *BeastmasterAssist* (Anzeige, keine Automatik): Empfehlungen zu den Aktionen der Kinships (Soul Crush, Scouring Ash,
  Vileskin, Scaleskin, Beastskin, Seedsower, Quelling Wave); RSR setzt alle schon ein. Neu wäre nur „TP für die
  Abschlüsse halten" (ab Stufe 50, 250 TP); gewertet unter „Die Rotation als Ganzes“: nicht immer bis 250 sparen.
- *Crucible: Bretter, Schwächen, Gegenstände:* Konzept 21, „Crucible of the Unbroken: Bretter und Kämpfe“
  (A532).
- *BeastHelper, Masterbeast*: auf den Crucible ausgerichtet (Wege über das Brett, Teamwahl über `XBMPetParty`,
  Gegenstände); für die Rotation nichts Neues.
- *WrathCombo* (d9c63e468 vom 27.10.2026): `OnLastHorn` liest die Hörner, ohne das Horn des Begleiters draußen
  auszunehmen; RSR nimmt es aus (R1).

**Begleiter nach Lage: Schaden, Heilung, Schutz** (A485). Sein Auftrag vom 02.11.2026: die Rotation mit eigenen Ideen
so ausbauen, dass die vorhandenen Begleiter passend zu Art und Zahl der Gegner möglichst viel Schaden machen, alle
Eigenschaften des Beastmasters und seiner Begleiter dafür auswerten und Synergien erzeugen. Dazu seine Fragen: ob die
Rotation die Kampfhörner wechselt, wenn ein Begleiter verschwunden ist; ob sich die Zuordnung im Kampf wechseln lässt
(„begleiter ab drei gegnern rufen, der aoes beherrscht", sein Vorschlag); ob Begleiter heilen können, dann auch der
Wechsel bei starkem Verlust an Gesundheit; ob Begleiter tanken und Feindseligkeit halten. Seine Vorgaben vom selben Tag:
Die vorhandenen Begleiter werden im Spiel erhoben, damit RSR keinen zu nutzen versucht, den er noch nicht hat; das Optimum
ist mit den vorhandenen Mitteln zu finden und zu nutzen. Stufe und Fähigkeiten des Spielers zählen mit: Er levelt den
Beastmaster noch, nicht alle Fähigkeiten stehen am Anfang zur Verfügung.

*Was der Beastmaster hat* (Spielblätter über xivapi v2: Action, ActionTransient, Trait, Status, XBMPet, Pet; 02.11.2026):
- *Eigene Kombo:* Smash Axe (160 ab Stufe 38, Merkmal Beastmastery; darunter weniger) → Axeblade Bite (500, +13 TP) →
  Shieldsplitter (600, +15 TP).
- *Instinktäxte:* vier Äxte (Volant, Rampant, Durant, Eldritch), ab 100 TP, 400 bis 1.000 mit den TP, jede gibt das Herz
  ihrer Affinität (7 s; Avalanche Rampant, Mistral Durant, Spinning Eldritch, Gale Volant). Jede verbraucht alle TP und
  trifft mit 4 Potenz je TP (400 bei 100, 1.000 bei 250; 44884). Ab 250 TP (Stufe 50) die Abschlüsse Brutal Rage,
  Hawkish Talons, Risen Fall, Calamity (1.200, Sunstrider oder Moonstalker): Sie treffen das Ziel und jeden Gegner in
  6 Yalm um es, Calamity eine Linie von 10 Yalm vor dir (44930 bis 44933), also 4,8 je TP und Ziel; sie sind
  Instinktfertigkeiten und schließen Kombos.
- *Kombos* (Job-Guide na, „Instinctual Combos", 02.11.2026): Zwei Instinktfertigkeiten – deine oder die des Begleiters –
  innerhalb von 7 s geben Zusatzschaden. Jede gibt ihr Herz für 7 s, die nächste in dieser Zeit schließt eine Kombo und
  gibt ihr eigenes Herz; jede Fertigkeit nach der ersten schließt also eine weitere Kombo, solange keine Lücke über 7 s
  entsteht. Im Uhrzeigersinn (Volant → Rampant → Durant → Eldritch → Volant) ist es eine absichtliche Kombo
  („greater additional damage"), dazu leuchtet Sunstrider oder Moonstalker; Sunstrider mit Moonstalker ist die Kombo
  Universality. Die Kettenzahl erhöht den Zusatzschaden. Wie viel eine Kombo bringt, nennt kein Wirktext – die
  Kombo-Aktionen (44910–44916) haben keinen –; gemessen steht es unter „Ketten: Rally und Rallying Cheer tragen die Kette
  weiter“. Eine Kombo mit einer Fertigkeit des Begleiters gibt einen Stapel
  Natural Instinct (ab Stufe 40, Wild Heart IV), eine mit einer eigenen einen Stapel Mastered Instinct (ab Stufe 28,
  Wild Heart III; xivapi Trait 693, 694, 16.12.2026). Rally (Stufe 28) gibt 40 TP plus 70 je Mastered Instinct, Rallying
  Cheer (Stufe 40) 30 Begleiter-TP plus 70 je Natural Instinct; je 120 s, ab Stufe 42 (Rally) und 48 (Rallying Cheer)
  90 s (44905, 44904; Trait 756, 757).
- *Kampfhörner* (2 s außerhalb, im Kampf 90 s ab dem Rückzug des Begleiters): Ein Ruf gibt One with Nature (Stufe 18):
  einmal Entfesseln oder Borrow. Ab Stufe 30 setzt der Ruf die Abklingzeit von Entfesseln zurück, ab 34 die von Borrow.
- *Dressur* (3 s): die Instinktfertigkeit des Begleiters, ab 100 Begleiter-TP, Attacke-Wert 500 bis 1.250 (bei neun
  Begleitern 450 bis 1.500) mit den Begleiter-TP; sie gibt das Herz seiner Affinität. Begleiter-TP kommen aus seinen
  automatischen Angriffen und dem Ätherschub (Stufe 8), aus Rallying Cheer und aus Bloodcurdling Caw (Kapgeier, 100 je entfernter Stärkung). Sie gehören deiner Leiste, nicht dem
  Begleiter: Nach einem Scheidenden Schlag bleiben sie stehen und stehen dem nächsten offen (494 Einsätze in den
  Mitschnitten vom 01. bis 22.12.2026, etwa 144 vor dem Schlag samt Ätherschub und 144 nach dem nächsten Ruf). Ein Begleiter
  muss deshalb vor dem Abtreten nichts ausgeben, und Rallying Cheer verliert ohne Begleiter nichts (A1536).
- *Entfesseln* (30 s) und *Borrow* (30 s): je Begleiter verschieden („Die 50 Begleiter“). Beide geben ab Stufe 44 und 46 Lingering
  Vantage für 60 s: Ein Scheidender Schlag in dieser Zeit trifft mit 1.500 statt 1.000 (Trait 749, 750). Bleibt der
  Begleiter länger – langer Einsatz im Zyklus, Gefahr, Deckung –, verfällt es, und der Schlag trifft mit 1.000. *Hingenommen* (A1260): In 26
  Mitschnitten bis zum 22.12.2026 trafen 129 von 160 Scheidenden Schlägen mit dem Bonus, 13 kamen 3 bis 26 s nach seinem
  Verfall, 18 ohne ihn. Entfesseln oder Borrow bis in die letzten 60 s vor dem Abtreten zu halten, brächte höchstens 500
  je dieser 13 Schläge und kostete Schutz, Aufhalten und Schaden am Kampfbeginn; die Restdauer eines Einsatzes ist
  vorher unbekannt.
  Borrow gibt die Kinship seiner Familie für 90 s; ihr Ablauf steht still, solange der Begleiter draußen ist.
  Abklingzeit des Beast Mode je Familie: Beastskin, Vileskin, Seedsower, Scaleskin 90 s; Scouring Ash 60 s; Soul Crush
  30 s; Cloud Skim 3 s; Quelling Wave ist ein Zauber im GCD (2,5 s; xivapi 44896 bis 44903, 16.12.2026).
  Was Entfesseln auf die Gruppe legt (Lebensentzug 21 s, −20 % Verwundbarkeit 48 s), läuft nach dem Rückzug weiter.
- *Scheidender Schlag* (10 s): Ätherschub des Begleiters auf Ziel und Umstehende (8 Yalm), danach Rückzug.
- *Shield Charge* (ab Stufe 24, 60 s, ab Stufe 36 drei Ladungen): Ansturm, Fläche 300 ab Stufe 38 (Merkmal
  Beastmastery), darunter weniger.
- *Stufen* (`Action.ClassJobLevel`, Trait; xivapi v2, 02.11.2026): Kampfhorn I ab 1, Scheidender Schlag 6, Dressur 8,
  Kampfhorn II 10, Entfesseln und One with Nature 18, Kampfhorn III 20, Borrow und Beast Mode 22, Battlehorn Mastery II
  und III 30 und 34. Die Aktionen der Begleiter haben keine eigene Stufe (`ClassJobLevel` 0); sie kommen mit Dressur,
  Entfesseln und Borrow.

*Die 50 Begleiter* (je Begleiter im Blatt `Pet` als `Abilities`: Dressur, Entfesseln, Ätherschub, Threaten; über
`XBMPet.Pet` zu finden):
- *Dressur, Form:* Einzelziel (etwa Vespula, Kobalos, Mantis, Fledermaus, Kolibri, Coeurl, Kobra, Karlabos), Kreis um
  das Ziel (Stone Throw, Drenching Blow, Fireball, Dark Thunder, Bestial Thunder II, Acorn Bomb, Bloody Caress, Cursed
  Sphere, Flying Frenzy …), Kegel (Rake, Screwdriver, Wing Cutter, Ice Breath, Heave, Boulder Clap …) oder Linie
  (Somersault Slash, Fleece Butt, Natural Needles, Beatdown, Vine Probe). Wasser, Feuer, Erde, Wind, Blitz, Eis oder
  elementneutral magisch, sonst physisch (Hieb, Stich, Schlag).
- *Dressur, die heilt:* Digest (Schleim) und Blood Drain (Fledermaus) – ein Teil des Schadens kommt dir als LP zugute.
- *Entfesseln, Schaden:* etwa Foul Breath (Raptor, Kegel 1.000), Bottomless Desert (Riesenwurm, 800 um den Begleiter),
  Breath Wing (Montisaurus, 800), Blighted Bouquet (Rafflesia, 800), Tail Screw (Karlabos, 800 um das Ziel), War Cry
  (Büffel, 750 und Betäubung), Final Sting (Vespula, 2.000 bis 3.000, danach Rückzug), Curse (Geist, 300 und 1.500 gegen
  Kranke).
- *Entfesseln, Schwächung:* Element −20 % für 60 s – Bubble Shower (Megalokrabbe, Wasser), Rockslide (Golem, Erde), Foul
  Breath (Raptor, Feuer), Charged Whisker (Coeurl, Blitz), The Ram's Voice (Chimäre, Eis), Breath Wing (Montisaurus,
  Wind); Verwundbarkeit +10 % für 30 s – Eerie Soundwave (Mantis, physisch), Necrotic Nectar (Fliegenfalle) und Peculiar
  Light (Salamander, magisch); Krankheit – Moldy Sneeze (Goobbue), White Breath (Hydra).
- *Entfesseln, Stärkung:* King's Will (Dullahan, +10 % physischer Schaden, 30 s), Frozen Heart (Eisgolem, +25 %
  magischer Schaden, 15 s), Hypodermic Hustle (Kaktor, +20 % Schaden mit Schaden über Zeit, 21 s), Scamper
  (Baumhörnchen, Tempo 15 %, 30 s).
- *Entfesseln, Heilung und Schutz:* Odium (Gespenst, Lebensentzug für alle, 21 s); Vulcanize (Kobalos) und Harden Shell
  (Adaman-Taimai) −20 % physische, Water Wall (Pugil) und Smoldering Scales (Drakon) −20 % magische Verwundbarkeit für
  48 s; Strut (Dodo) −15 % Erdschaden; Ultrasonics (Fledermaus) reinigt alle.
- *Entfesseln, Kontrolle:* Lullaby (Schaf, Schlaf um den Begleiter), War Cry (Betäubung), Petribreath und Stone Gaze
  (Versteinerung), Silkscreen und Syrup (Fessel), Formic Pheromones und Regurgitate (Verlangsamung), Pins and Nails
  (Lähmung), Bad Breath (Verlangsamung, Blindheit und Lähmung, 30 s).
- *Borrow nach Familie:* Beastkin – Beastskin (−25 % physischer Schaden, +5 % kritisch, 30 s); Vilekin – Vileskin (Block
  100 %, kein Rückstoß); Cloudkin – Cloud Skim (Bewegung in die Richtung, die der Spieler wählt, +5 % Ausweichen 60 s; RSR
  drückt ihn nie, weil er ihn aus seiner Stellung holt – CLAUDE.md, „Spielweise“ –, und 5 % Ausweichen tragen keinen
  Druck; drückt er ihn selbst, prüft Konzept 03, „Bewegungsaktionen: Landepunkt, Bewegungstyp, Zielwahl“, den Landeort; A940); Seedkin – Seedsower (Gegner −10 % Schaden, Gift); Wavekin –
  Quelling Wave (350, TP); Scalekin – Scaleskin (Barriere 8 % gegen Magie); Soulkin – Soul Crush (300; beim Unterbrechen 1.000 und 100 TP);
  Ashkin – Scouring Ash (reinigt, heilt 10 %).

*Seine Fragen, beantwortet:*
- *Wechsel nach einem verschwundenen Begleiter:* Ja; ist keiner draußen, ruft `BST_Reborn` das nächste bereite Horn.
- *Zuordnung im Kampf:* Das Spiel führt die Begleiter der drei Hörner im `ActionManager` („selected Battlehorn pets,
  XBMPet RowIds"), die freigeschalteten im `XBMManager` (50 Bits, `IsPetUnlocked`); FFXIVClientStructs b69073a vom
  02.11.2026, Werkzeugquelle. Eine Funktion, die die Zuordnung setzt, führt es dort nicht; das Buch setzt sie mit einem
  Serverbefehl. Im Kampf nimmt der Server keine Zuweisung an (gemessen, A521); zwischen den Kämpfen setzt RSR sie
  selbst (B5, „Belegung der Hörner in der Rotation").
- *Heilen:* ja, über die heilende Dressur (Schleim, Fledermaus) und Odium. Scouring Ash heilt 10 % nur, wenn es einen
  schädlichen Effekt entfernt. Schützen über Beastskin, Scaleskin und Seedsower (Borrow) sowie Vulcanize, Harden Shell,
  Water Wall und Smoldering Scales (Entfesseln); dazu Kontrolle. Strut und Formic Pheromones senken nur Elementarschaden und zählen außerhalb des Crucible nicht (C2).
- *Tanken:* nur im Crucible (consolegameswiki, „Beastmaster“, 16.12.2026:
  „duty actions that are only available in the Crucible of the Unbroken“, ab Stufe 30; die Wirktexte, xivapi v2 Action
  46750–46752, nennen den Ort nicht). Zähnefletschen (Snarl, 15 s Abklingzeit): Der Begleiter setzt Drohen (Threaten) –
  höchste Feindseligkeit für 15 s –, nimmt 45 s sämtlichen Schaden, der dir galt (dein Status „Gedeckt", seiner
  „Deckung"), und nimmt dir „Erhöhte Feindseligkeit". Provozieren (Challenge, 15 s): du stehst 30 s oben auf der Liste
  (dein Status „Erhöhte Feindseligkeit", 5586, Mitschnitt vom 13.12.2026), die Deckung endet. Beide treffen einen Gegner
  bis 25 y; ihre Abklingzeiten laufen getrennt (Konzept 21, K9, „Mechanik“, 2). Außerhalb des Crucible ist kein Weg
  belegt.
  - *In RSR:* die Einstellung „Use Snarl and Challenge …" (Upstream, im Fork ab Werk an): wer die Treffer nimmt und wo
    gekämpft wird, entscheidet Konzept 21, K9 – Untergrenze deiner LP, Fall des Begleiters, Heranholen des Gegners,
    Schutz nach den Schwellen oder dem Vergleich der LP, ab Werk Zähnefletschen nur auf dem letzten Horn, kein
    Wegschicken eines deckenden Begleiters und kein Zähnefletschen auf einen, der geht. Dazu ein Zähnefletschen gegen
    Status 2552 im ersten Kampf des ersten Bretts: Dort wehrt der Knochenritter mit Forward Guard Angriffe von vorn ab,
    nicht die der Begleiter (consolegameswiki; gemessen A734: von vorn 0 Schaden für gut 20 s), und Zähnefletschen dreht
    ihn zum Begleiter. Es gilt wie jedes Zähnefletschen nach K9, Regel 3: nur mit der Einstellung, ab Werk nur auf dem
    letzten Horn, und vor dem Endkampf nicht auf einen Begleiter, den der Endkampf braucht, außer an der Untergrenze
    deiner LP.
- *Schwächen der Gegner:* nur im Crucible, aus dem Blatt `XBMBattleDetail` (Konzept 21, „K1 – Schwäche treffen“);
  außerhalb führt das Spiel keine. Dazu die Schwächungen, die ein Begleiter selbst legt.

*Der Zyklus:* Ein Ruf gibt One with Nature, das Horn verbraucht es nach seiner Einstellung für Entfesseln oder Borrow
(„What to use One with Nature on …", ab Werk 1. und 2. Horn Entfesseln, 3. Borrow). Sobald es verbraucht ist und ein
anderes Horn bereitsteht, folgt Scheidender Schlag, dann der nächste Ruf. Steht kein Horn bereit, bleibt der Begleiter,
bis das erste wieder bereit ist (90 s nach seinem Rückzug). Über einen langen Kampf: zur Eröffnung zwei kurze Einsätze
und ein langer, danach abwechselnd ein kurzer und ein langer – in drei Minuten fünf Rufe. Die Reihenfolge ist eingestellt („First/Second/Third Horn"); die Option „Choose the battlehorn by the
situation" ordnet die bereiten Hörner nach Lage.

**Was gilt** (B0, R1, B6 und die Spurzeilen immer; B1 bis B3 und C1 bis C3 unter der Option
„Choose the battlehorn by the situation", ab Werk an):
- *B0 – Was er hat, nach Stufe* (seine Vorgaben).
  - RSR ruft nur die Begleiter der drei Hörner, wie das Spiel sie führt. Das Spiel belegt ein Horn nur mit einem
    Begleiter, den er hat. Ein leeres Horn zählt nicht, ebenso eines, das das Spiel nicht freigibt (Stufe, Abklingzeit).
  - Ein Horn wartet mit dem Scheidenden Schlag nur auf das, wofür es One with Nature verbraucht, und nur, solange diese
    Aktion kommen kann: Der Spieler hat sie (Stufe, Freischaltung), sie ist in RSR eingeschaltet, und bei Borrow läuft
    nicht schon die Kinship dieses Horns (die verweigert Borrow, und ihr Ablauf steht, solange der Begleiter draußen
    ist). Steht es auf Borrow, und Borrow kann nicht kommen (Stufe 18 bis 21, in RSR abgeschaltet, oder die Kinship dieses
    Horns läuft noch), verbraucht es One with
    Nature für Entfesseln; auf „Neither" wartet es auf nichts. Wartete jedes Horn, bis weder Entfesseln noch Borrow
    bereit ist, bliebe One with Nature stehen und hielte Entfesseln bereit, also käme kein Scheidender Schlag: Der
    Begleiter bliebe draußen, die anderen Hörner ruhten (ab Werk das dritte Horn auf Stufe 20 und 21; auf „Neither" auf
    jeder Stufe ab 18). Das ist ein Defekt, keine Wahl; deshalb steht die Regel nicht hinter der Option.
  - *Ein Entfesseln, das nicht gehen darf, hält kein Horn auf (A1708).* Fängt die Fläche des Entfesselns einen Gegner, den keine Fläche
    treffen darf (Konzept 03, „Gegner, die keine Fläche treffen darf“), wartet es. Solange kein anderes Horn bereit ist, kostet das nichts:
    Der Begleiter bliebe ohnehin, und das Ziel kann sich bewegen. Ist eines bereit, nimmt das Horn Borrow, wenn keine Kinship läuft
    (Borrow gibt die Kinship und Lingering Vantage ohne Treffer), sonst tritt der Begleiter ohne Entfesseln ab. *Abwägung:* Weiter
    zu warten hielte den Begleiter bis zum Ende des Kampfs draußen und die anderen Hörner still; das kostet mehr als ein Entfesseln
    (300 bis 1.000 Attacke-Wert gegen 1.000 bis 1.500 des Scheidenden Schlags und das Entfesseln des nächsten). *Gegenthese:* Borrow verdrängt
    eine laufende Kinship, die ein anderes Horn bringen soll. Deshalb nur, wenn keine läuft. Preis: Das Entfesseln, das auch schützt
    oder aufhält, entfällt außerhalb der kritischen Klasse mit.
  - *R1 – Abtreten nur mit Ersatz* (A488). Zwei Aktionen lassen den Begleiter abtreten: Scheidender Schlag immer;
    Entfesseln bei einem Begleiter, dessen Entfesseln es laut Wirktext tut
    („Familiar retreats from combat upon execution"; heute nur Schlussstich der Vespula, xivapi v2 Action 44954,
    language=de: 2.000 bis 3.000, steigend mit sinkenden LP des Ziels). Im Kampf beginnt die Abklingzeit eines Horns
    erst mit dem Rückzug seines Begleiters (Wirktext der Hörner:
    „During combat, recast timer cooldown will begin once your familiar has retreated", xivapi v2 ActionTransient 44881,
    44892, 44894) und dauert außerhalb des Crucible 90 s (consolegameswiki, BeastmasterAssist – Werkzeugquellen; das
    Blatt führt 2 s, den Wert außerhalb des Kampfes). Auf Brett 1 ist sie kürzer: Am 06.11.2026 (17:32 bis 17:35, ein
    Kampf ohne Pause) war Horn I 66,5 s nach seinem Scheidenden Schlag bereit, Horn III 65,7 s danach noch nicht – rund
    66 s ab dem Scheidenden Schlag, der Rückzug folgt ihm um ein bis drei Sekunden (A640; Daedalus nennt 70 s).
    Außerhalb des Crucible kam in seinen Mitschnitten (02. bis 06.11.2026) kein Horn im durchgehenden Kampf früher als
    95 s nach dem Scheidenden Schlag zurück; die 90 s widerspricht dort nichts. RSR liest die Restzeit aus dem Spiel
    (`HornRecastRemaining`), nicht aus einer Zahl. Das Horn des Begleiters draußen ist deshalb nie sein Ersatz.
    - *Gilt:* RSR setzt beide nur, wenn ein anderes Horn mit einem Begleiter bereit ist; einzige Ausnahme ist ein Begleiter, den
      der laufende Schaden über Zeit sonst fällt (B7). Ist die Belegung nicht lesbar
      (alle drei Plätze leer, obwohl einer draußen ist), zählt jedes andere bereite Horn. Schlussstich wartet dann,
      Vespula kämpft weiter und geht, sobald ein anderes Horn bereit ist; der Scheidende Schlag wartet ohnehin auf
      Entfesseln. „Only use Snarl and Challenge on Last Horn" (sie begrenzt nur
      Zähnefletschen ohne Not, Konzept 21, K9) liest dieselbe Frage: der letzte Begleiter heißt, kein
      anderes Horn ist bereit.
    - *Gilt im Endkampf eines Bretts (A624):* Fällt die Gruppe, bevor ein anderes Horn bereit wird – die gemessene Zeit,
      bis der letzte Gegner im Kampf fällt (`DataCenter.PackTimeToKill`, Konzept 03, „Das Ende der Gruppe“), gegen die
      Restzeit der Abklingzeiten der übrigen Hörner (`BeastmasterRotation.ReplacementHornReadyWithin`) –, geht
      Schlussstich, außer die Vespula deckt dich nach Zähnefletschen – aber spät (A1261): sobald die Fallzeit der Gruppe
      unter die längste Zeit sinkt, die ein Begleiter in dieser Sitzung vom Entfesseln bis zu seiner Aktion brauchte,
      plus einen GCD. Nach dem Endkampf endet das Brett, kein Horn wird mehr gebraucht (`CrucibleBoard.IsFinalFight`, wie
      bei den Gegenständen des Bretts). *Grund:* Sofort abgetreten kämpfst du bis zum Fall ohne Begleiter – ohne
      Dressur, Kombo und Deckung, auf dem Brett bis zu rund 66 s –, und Schlussstich trifft mit dem unteren Wert (2.000
      bei vollen LP des Ziels, bis 3.000 bei leeren). Gemessen macht der Begleiter draußen im Mittel 405 Schaden je
      Sekunde (W1); 48 s ohne ihn kosten rund 19.000 Schaden. *Reserve:* Muss er erst hinlaufen, vergehen bis zu 10,8 s
      (229 Fälle, 25.10.–05.11.2026); die gemessene Zeit deckt das, sobald es in der Sitzung einmal vorkam. *Preis:* Vor
      dem ersten gemessenen Entfesseln geht er sofort; fällt die Gruppe schneller als geschätzt, verfällt Schlussstich
      (2.000 bis 3.000 Potenz).
    - *Außerhalb des Endkampfs hält R1 weiter, mit Grund:* Abtreten im Kampf startet die 90 s des Horns, außerhalb
      nicht. Die Pausen zwischen seinen Kämpfen als Beastmaster waren kurz (04. und 05.11.2026: Median 7 s, 90 % unter
      75 s, 338 Pausen); das Horn fehlte dann in den nächsten Kämpfen, und ein Begleiter bringt in 60 s mehr als
      Schlussstich (Dressur, Entfesseln, Scheidender Schlag). Der Preis ist gemessen: Am 04.11.2026 kam die Vespula um
      11:48:06 gegen Kottos (9.970 LP), beide anderen Hörner liefen ab, Kottos fiel 15 s später; zwischen den Kämpfen
      belegte RSR Horn I neu (Vespula → Raptor), die Vespula verließ das Feld, Schlussstich verfiel – das Horn war frei.
      In seinen Mitschnitten vom 25.10. bis 05.11.2026: von 21 Vespula-Einsätzen endeten 4 ohne Schlussstich (A624).
    - *Nicht gebaut – Halten bis zu niedrigen LP, solange Ersatz bereit ist* (Empfehlung einer Gemeinschaft,
      „unter 25 % des Bosses", anmili2022/Beastmaster, A623): Ist ein Ersatzhorn bereit, verschiebt jedes Halten den
      ganzen Zyklus der Hörner; die Potenz steigt um höchstens 1.000 über den LP-Anteil, der in der Zeit fällt. Beispiel
      Seelenlose (19.617 LP, in seinem Mitschnitt rund 60 s): 10 s Halten bringen etwa 170 Potenz und schieben den
      nächsten Begleiter um 10 s – bei drei Einsätzen zu je rund 2.500 Potenz in 90 s rund 830. Die Empfehlung trifft
      dort zu, wo die Vespula der letzte Begleiter des Kampfes ist, im Endkampf eines Bretts; dort wartet
      Schlussstich („Gilt im Endkampf eines Bretts“).
    - *Nicht gebaut – Schlussstich erst im letzten GCD vor dem Fall* (wie Queen Overdrive, A591): Vom Entfesseln bis zur
      Aktion des Begleiters vergingen in seinen Mitschnitten im Median 0,09 s, bei 8 % über 2,5 s, bis 10,8 s, wenn er
      erst hinlaufen muss (229 Fälle, 25.10.–05.11.2026); im letzten GCD ginge jeder zwölfte verloren. Die Konstruktion
      mit der gemessenen Verzögerung steht unter „Gilt im Endkampf eines Bretts“.
    - *Ohne R1:* Genügte für den Scheidenden Schlag irgendein bereites Horn und meldete das Spiel das Horn des
      Begleiters draußen als bereit – seine Abklingzeit läuft ja noch nicht –, ginge er mit 1.000 oder 1.500, und du
      stündest bis zu 90 s ohne Begleiter: keine Dressur, keine Kombo, kein Entfesseln, keine Heilung aus ihm.
      Ob das Spiel es so meldet, ist unbelegt; die Bedingung ist in beiden Fällen richtig, für Schlussstich ohnehin.
    - *Im Endkampf auch der Scheidende Schlag* (A1712): Unter derselben Bedingung wie Schlussstich („Gilt im Endkampf eines Bretts“) und mit
      derselben gemessenen Verzögerung geht er ohne Ersatz (1.000, unter Lingering Vantage 1.500, auf Ziel und Umstehende), wenn der Begleiter dich nicht deckt
      und nicht in einer Gefahr heilt. Die Gründe gegen ihn fallen dort weg: Kein Kampf braucht das Horn mehr, und der Begleiter hätte nur noch
      Sekunden. Solange die Sitzung noch kein Entfesseln gemessen hat, wartet er bis zum letzten GCD vor dem Fall, statt wie Schlussstich
      sofort zu gehen: 1.000 Potenz sind weniger, als der Begleiter bis dahin selbst macht. *Preis:* Fällt die Gruppe schneller als
      geschätzt, verfällt er.
    - *Preis:* Der Scheidende Schlag ohne Ersatz am Ende jedes anderen Kampfes (bis 1.500) bleibt aus: Ohne Entfesseln danach
      bringt er weniger als der Begleiter, der bis zum Fall weiterkämpft und sein Horn für den nächsten Kampf frei hält
      (außerhalb des Kampfes beginnt keine Abklingzeit). Die Zeit bis zum Fall zählt jeden Gegner im Kampf, nicht nur
      das Ziel (A591); Gegner, die erst noch kommen, kennt sie nicht. Unter Stufe 10, mit einem Horn, kein
      Scheidender Schlag.
    - *Optionen:* (0) Nullvariante: abtreten ohne Ersatz, wie unter *Ohne R1* – meldet das Spiel das Horn des Begleiters
      draußen als bereit, stündest du bis zu 90 s ohne Begleiter, ohne Heilung aus ihm. (A) Gebaut: abtreten nur mit
      bereitem anderen Horn, im Endkampf eines Bretts Schlussstich nach (D). (B) Halten bis zu niedrigen LP, solange
      Ersatz bereit ist (*Nicht gebaut*): 10 s Halten bringen etwa 170 Potenz und kosten den nächsten Begleiter 10 s,
      rund 830 in 90 s. (C) Schlussstich im letzten GCD vor dem Fall: jeder zwölfte ginge verloren. (D) Im Endkampf
      abtreten, sobald die gemessene Fallzeit unter die längste gemessene Zeit vom Entfesseln bis zur Aktion des
      Begleiters plus einen GCD sinkt (gebaut, *Gilt im Endkampf eines Bretts*). *Abwägung im Kampf:* (A) stärkt:
      Der Begleiter kämpft weiter, bis ein Ersatz bereit ist, und sein Horn bleibt für den nächsten Kampf frei, weil
      außerhalb des Kampfes keine Abklingzeit beginnt. Schwäche: Am Ende eines Kampfes bleibt der Scheidende Schlag ohne
      Ersatz aus; von 21 Vespula-Einsätzen endeten 4 ohne Schlussstich. Chance: Die Restzeit der Hörner kommt aus dem
      Spiel, nicht aus einer Zahl. Bedrohung: Gegner, die erst noch kommen, kennt die Fallzeit nicht. (0) riskiert die Strecke ohne Begleiter und damit Heilung und
      Deckung, (B) verliert netto rund 660 Potenz je 90 s, (C) jeden zwölften Schlussstich. Es überwiegt (A), im
      Endkampf (D). *Falsifikation:* (1) *Kein Defekt ohne R1:* für Schlussstich widerlegt
      – er lässt den Begleiter laut Wirktext abtreten, und die Abklingzeit des Horns beginnt erst mit dem Rückzug; für
      den Scheidenden Schlag unbelegt, ob das Spiel das Horn draußen als bereit meldet, und R1 kostet dort nur den Preis
      unter *Preis*. (2) *Option falsch:* Halten außerhalb des Endkampfs kostet; widerlegt an den gemessenen Pausen
      (Median 7 s) und dem Horn, das danach fehlte. (3) *Ausgeliefert, und nichts ändert sich?* Unter Stufe 10 mit einem
      Horn, und wo bei jedem Abtreten ohnehin ein anderes Horn bereit ist. *Messweg:* ACT-Mitschnitt mit Beastmaster: je
      Ruf der Vespula eine Zeile 21 von Schlussstich vor dem Ende des Kampfes oder dem nächsten Ruf; nach jedem Abtreten
      (Zeile 21 von Scheidendem Schlag oder Schlussstich) der nächste Ruf eines Horns binnen des Rückzugs und eines GCD.
- *B1 – Katalog aus den Spieldaten.* Je Begleiter auf einem Horn: Dressur und Entfesseln aus `Pet.Abilities` (erste und
  zweite Aktion). Zum Begleiter führt `XBMPet`; die Spalte mit seiner Pet-Zeile hat in Lumina keinen Namen. Gelesen wird die
  der drei Id-Spalten (Lumina `Unknown4` bis `Unknown6`, im EXDSchema in dieser Reihenfolge Pet, Action, Location), deren
  Werte über alle Begleiter verschieden sind – die Pet-Ids (47 bis 97) sind es, Aktionen und Fundorte nicht – und deren
  Pet-Zeile Aktionen führt. Trifft das auf keine oder mehrere zu, gibt es keinen Katalog, und die eingestellte Reihenfolge
  gilt. Nur `Unknown5` und `Unknown6` zu lesen, also Action und Location, ließe den Katalog nie entstehen; dann wirkten
  B1 bis B3, C1 bis C3 und die Dressur nach Affinität nicht, und es gälte nur B0 (A520). Form und Reichweite der
  Dressur aus dem Aktionsblatt (`CastType`, `EffectRange`),
  Attacke-Wert aus dem Tooltip (`ActionTooltip`, der erste genannte, auf der Stufe des Spielers). Die Zuordnung aus den
  Blättern entsteht einmal; was ein Begleiter bringt, liest RSR erst für die Begleiter auf den Hörnern und neu mit jeder
  Stufe, auch einer synchronisierten: beim Leveln ändert sich, was eine Aktion bringt. RSR drückt die Dressur,
  sobald 100 Begleiter-TP stehen; der Mindestwert ist deshalb der, den sie meist bringt (Schluss aus dem Code, nicht
  gemessen).
  - *Heilt:* die Dressur („absorbed as beastmaster HP") oder das Entfesseln („Life Siphon").
  - *Schützt:* das Entfesseln („reducing nearby party members' … vulnerability", „… damage taken") oder das Beast Mode
    seiner Familie („damage taken", „absorbs", „Reduces damage dealt"); ein Satz, der ein Element nennt, zählt nicht (C2).
  - Was zählt, Entfesseln oder Borrow, folgt der Einstellung seines Horns (nach B0). Keine Tabelle im Code.
  - Es zählt nur, was der Spieler hat: die Dressur ab Stufe 8, Entfesseln ab 18, Borrow ab 22, jeweils mit der
    Freischaltung, wie RSR sie für jede Aktion prüft. Unter 8 bringt kein Begleiter eine Dressur; alle sind gleich, und
    die eingestellte Reihenfolge entscheidet. Entfesseln und Borrow zählen außerdem nur, wenn sie mit dem Ruf kommen: ab
    Stufe 30 und 34 setzt der Ruf ihre Abklingzeit zurück, darunter nur, wenn sie nicht gerade abklingen. Sonst käme der
    Schutz bis zu 30 s nach dem Ruf.
  - *Nicht gezählt:* Vileskin (Block 100 %, 15 s): Wie viel ein Block beim Beastmaster abfängt, ist unbelegt, und RSR
    hält Vileskin für einen Rückstoß. Scouring Ash: heilt nur, wenn es einen schädlichen Effekt entfernt.
- *B2 – Gefahr zuerst.* Fällt deine vorausberechnete Gesundheit unter die Linie, an der RSR dich mit Fähigkeiten heilt
  („HealthSingleAbility", gerechnet wie dort: bis zu einer sofort landenden Heilung), oder stehst du in Klasse 1
  (Konzept 07, „Klasse 1 vor den Rollen-Kurzschlüssen“):
  - RSR ruft unter den bereiten Hörnern zuerst einen Begleiter, der heilt oder schützt.
  - Steht einer draußen, der weder heilt noch schützt, und ein solches Horn ist bereit, geht er mit Scheidender Schlag
    (1.000 oder 1.500), und der heilende kommt. Nicht, solange er nach Snarl deinen Schaden trägt (Crucible, Status
    „Covered"): Dann nimmt er ihn dir gerade ab. Tritt er mit seinem Entfesseln ab (Vespula) und steht One with Nature,
    geht er mit Schlussstich (2.000 bis 3.000, dazu Lingering Vantage für den nächsten Scheidenden Schlag) – derselbe
    Rückzug (A624). Grund: Am 04.11.2026 um 13:16:27 ging die Vespula in der Gefahr mit dem Scheidenden Schlag, und
    Schlussstich verfiel.
  - Einer, dessen Dressur heilt, bleibt draußen, solange die Gefahr anhält: kein Scheidender Schlag für den Zyklus;
    einer, der dich nach Zähnefletschen deckt, ebenso, auch ohne Gefahr (Konzept 21, K9, „Zyklus und Deckung“). Seine
    Heilung kommt nur, solange er draußen ist. Was Entfesseln oder Borrow bringt, läuft nach dem Rückzug weiter
    („Was der Beastmaster hat“); ein Begleiter, der so schützt, geht wie im Zyklus, und der nächste Ruf ist wieder
    einer, der heilt oder schützt.
  - Hat er sein One with Nature verbraucht, bringt er in der Gefahr nichts mehr, und er geht sofort für ein bereites Horn, das heilt oder
    schützt (A1835), wie einer, der weder heilt noch schützt. Sein Schutz läuft ohne ihn weiter. Im Zyklus wartete der
    Scheidende Schlag hinter den Äxten und auf das Ende der 3 s Abklingzeit der Dressur, und die Heilung käme um diese Zeit später.
  - *Heilung und Schutz vor Schaden und TP* (A1238). In der Gefahr, oder solange die Regel „Der heilende Begleiter
    bleibt, solange du ohne ihn vor der Entlastung fällst“ ihn draußen hält, geht seine heilende Dressur, sobald sie
    bereit ist: vor den Äxten, auch während diese auf einen Abschluss warten, und ohne auf deine TP zu warten. Fehlen
    dem Begleiter TP und bringt Rallying Cheer sie auf 100, geht zuerst Rallying Cheer, auch außerhalb einer Kette.
    - *Im Kampf:* Ohne Heiler ist diese Dressur deine einzige Heilung. Vorher wartete sie im Rudel, bis der Abschluss
      bereit war (rund 40 s, rund 900 bis 1.900 LP bei der Fledermaus *[Schätzung]*).
    - *Optionen:* (0) Heilung wartet mit dem Schaden: Sie kommt erst nach der Gefahr, für die B2 ihren Begleiter rief.
      (A) Heilende Dressur immer sofort, auch ohne Gefahr: verliert die Kombo mit dem Abschluss, ohne dass jemand die
      Heilung braucht. (B) gebaut: nur in der Gefahr oder unter der Regel, die den Begleiter hält.
    - *Preis:* Der Abschluss verliert dort seine Kombo mit der Dressur, und ein Stapel von Rallying Cheer geht ohne
      Kette weg. *Falsifikation:* (1) *Kein Defekt:* widerlegt, B2 ruft den Begleiter wegen dieser Heilung. (2) *Option
      falsch:* Früher gedrückt heilte sie weniger je TP; widerlegt: Die beiden heilenden Dressuren (Schleim, Fledermaus)
      steigen genau mit den TP, 500 bei 100, 1.250 bei 250 (Wirktexte 44967, 44971). (3) *Ausgeliefert, und nichts ändert
      sich?* Mit einem lebenden Heiler oder ohne heilenden Begleiter auf den Hörnern.
  - *Scaleskin* (Barriere gegen Magie über 8 % deiner LP, 15 s, Abklingzeit 90 s; verbraucht gibt sie 85 TP) geht nur,
    wenn Magie dich erreicht (A1238): Ein magischer Zauber zielt auf dich oder seine Fläche erreicht dich, oder ein
    Gegner, der dich angreift, gehört zu einer Art, die dich in diesem Gebiet schon magisch traf. Ein angekündigter oder
    von BossMod vorhergesagter Treffer, dessen Art niemand nennt, zählt als magisch, solange kein physischer Zauber ihn
    erklärt. In der Gefahr geht sie dann vor allem anderen, sonst mit der Abwehr.
    - *Gemessen (13 Einsätze vom 05. bis 13.12.2026):* In den 15 s der Barriere traf dich dreimal Magie (209 bis 323
      Schaden), viermal nur physischer Schaden, sechsmal nichts. Ohne lebenden Heiler öffnete jeder Angriff auf dich
      die Abwehr, und die Barriere ging sofort.
    - *Optionen:* (0) sofort: zehn von 13 Barrieren verfielen. (A) nur gegen angekündigte Treffer: Magische
      Auto-Angriffe kündigt nichts an. (B) gebaut.
    - *Preis:* Der erste magische Treffer einer noch unbekannten Art landet ohne Barriere. *Falsifikation:* (1) *Kein
      Defekt:* widerlegt durch die Messung. (2) *Option falsch:* Die Kinship steht nach dem Abtreten noch 90 s; kommt
      darin keine Magie, verfällt die Barriere ungenutzt – ohne Verlust, weil sie nichts abgehalten hätte. (3)
      *Ausgeliefert, und nichts ändert sich?* Wo dich ein magischer Angreifer schon beschäftigt, geht sie wie zuvor.
    Beastskin und Seedsower:
    „Bestienkönnen nach Borgen“.
  - *Messgröße der Wahrscheinlichkeit:* deine vorausberechnete Gesundheit (`GetForecastHealthRatio`, sofort landend wie
    bei Second Wind), also die gemessene Schadensrate.
  - *Der heilende Begleiter bleibt, solange du ohne ihn vor der Entlastung fällst* (A636; sein Tod in Sägerschrei,
    06.11.2026). Ohne lebenden Heiler in der Gruppe (`DataCenter.AnyLivingHealer`) tritt ein Begleiter, dessen Dressur
    heilt, für den Zyklus (R1) nicht ab, solange du ohne seine Heilung fallen würdest, bevor Entlastung kommt – auch
    ohne Gefahr im Augenblick.
    - *Zeit bis zum Fall ohne ihn:* deine LP samt Barriere (`GetEffectiveHp`) durch den Schaden je Sekunde, den die
      Gegner im Kampf zugefügt und angekündigt haben (`EnemyDanger.Rate`, je Gegner seit seinem ersten Treffer).
      Gemessen vor jeder Heilung: Die Heilung des Begleiters steckt nicht darin. Die Rate zählt auch Treffer auf die
      übrige Gruppe und deine Begleiter; mit anderen in der Gruppe hält die Regel also eher zu früh als zu spät.
    - *Entlastung:* das Frühere von zwei Dingen – die Gegner fallen (`DataCenter.PackTimeToKill`, sobald gemessen), oder
      ein anderes Horn mit einem Begleiter, dessen Dressur heilt, ist bereit (Restzeit seiner Abklingzeit, wie das Spiel
      sie zählt). Sein eigenes Horn zählt nicht; dessen Abklingzeit beginnt erst mit seinem Abtreten.
    - *Messgröße der Wahrscheinlichkeit:* die gemessenen Schadensraten der Gegner gegen ihre gemessene Fallzeit und die
      Abklingzeiten der Hörner. Ohne Treffer der Gegner gibt es keinen Grund zum Halten. Es zählt jeder lebende Gegner im
      Kampf (`EnemyDanger.PartyStream`), auch einer, den RSR gerade nicht angreift (Konzept 07, „Die Aggro“, A1847): Hält eine
      Tötungsregel den letzten anwählbaren Gegner zurück, schlägt er weiter, und der heilende Begleiter bleibt. Dasselbe gilt,
      wo der Beastmaster fragt, ob ein Gegner ihn oder den Begleiter angreift – Schutzgegenstände, Beastskin, Scaleskin,
      Aggrotausch – und ob ein Entfesseln oder eine Dressur das ganze Rudel anhält: Ein Unverwundbarer lässt sich nicht anhalten.
    - *Danach wieder einer, der heilt* (A639). Geht er, weil ein anderes Horn mit heilender Dressur bereit ist, kommt
      dieses als nächstes. Unter derselben Bedingung – kein Heiler lebt, und du fielest ohne Heilung, bevor die Gegner
      fallen („Zeit bis zum Fall ohne ihn“ gegen `DataCenter.PackTimeToKill`, ohne Messung unendlich) – ruft RSR unter
      den bereiten Hörnern zuerst einen Begleiter, dessen Dressur heilt, in der eingestellten Reihenfolge; vor Konzept
      21, K2, und B3, nach C1 beim Pull. Ohne diese Regel behielte der heilende bei gleichem Wert den langen Einsatz
      (B3) und käme zuletzt: Dazwischen käme ein anderer für einen kurzen Einsatz (Entfesseln oder Borrow, eine Dressur,
      Scheidender Schlag), und so lange fehlte die Heilung.
      - *Im Kampf:* Gegen den Riesen-Tunnelwurm wäre die Fledermaus mit dieser Regel bis 18:13:04 geblieben, als das Horn
        des Schleims zurück war; ohne die Regel käme danach Cu Sith für einen kurzen Einsatz, erst dann der Schleim. Die
        Fledermaus heilte dort rund 23 bis 47 LP je Sekunde (Wurm 65 bis 89, Verlust mit ihr 42); ein kurzer Einsatz von
        rund 5 s (Annahme des Modells) kostete rund 100 bis 250 LP. *Nachher:* Der Schleim folgt der Fledermaus direkt.
        Eine Rechnung, nicht gemessen; er starb um 18:12:58, vor diesem Augenblick.
      - *Preis:* Der andere Begleiter kommt erst, wenn kein heilender bereit ist oder die Rechnung keinen mehr verlangt –
        in dieser Lage ein Ruf weniger; den heilenden hält dann ohnehin die Regel aus A636.
      - *Gegenthese (ausgeliefert, und nichts ändert sich):* Steht deine Gesundheit schon unter der Linie, ruft B2 ohnehin
        zuerst einen, der heilt; ist die Dressur des heilenden weniger wert als die des anderen, kommt er ohnehin
        zuerst (B3). Die Regel wirkt dazwischen: Gefahr im Verlauf, nicht im Augenblick, bei gleichem oder höherem Wert. Mit
        einem lebenden Heiler gilt sie nicht, wie die Regel aus A636.
    - *Wechsel zum heilenden Begleiter nach dem Verlauf* (A642). Unter derselben Bedingung – kein Heiler lebt, du
      fielest ohne Heilung, bevor die Gegner fallen – geht ein Begleiter, der weder heilt noch schützt, sobald ein Horn
      mit heilender Dressur bereit ist, auch ohne Gefahr im Augenblick: wie unter B2 mit Schlussstich, wenn er mit
      seinem Entfesseln abtritt, sonst – nachdem er sein One with Nature verbraucht hat (B0), denn es ist noch keine
      Gefahr da – mit dem Scheidenden Schlag; nicht, solange er dich nach Zähnefletschen deckt. Ohne diese Regel
      wechselte B2 erst, wenn deine vorausberechnete Gesundheit schon unter der Linie liegt; der heilende Begleiter käme
      damit erst mit der Gefahr und heilte von dort.
      - *Im Kampf:* Nach dem Pull steht ein Begleiter ohne Heilung draußen, die Gegner treffen dich mit 80 LP je Sekunde,
        2.400 LP tragen dich 30 s, die Gegner brauchen 50 s. Sobald das Horn des Schleims zurück ist, geht der andere, und
        der Schleim heilt ab da – nicht erst, wenn du unter der Heillinie stehst (bei 50 % rund 15 s später). Eine
        Rechnung mit gleichbleibenden Raten, nicht gemessen.
      - *Messgröße der Wahrscheinlichkeit:* dieselbe wie bei A636 – Schadensraten der Gegner gegen ihre gemessene Fallzeit.
      - *Zeitpunkt:* wie im Zyklus erst, wenn der heilende Begleiter folgen kann (B6): nicht im Laufen und nicht, wenn der Ruf ohnehin erst nach
        dem nächsten GCD ginge. *Preis:* Bleibst du nach langem Laufen stehen, kommt er um die Abtretzeit (rund 2,25 s) später als nach einem
        Schlag im Laufen; bis dahin kämpft der andere weiter, und in der Gefahr wartet nichts.
      - *Preis:* Der lange Einsatz des anderen endet früher; sein Scheidender Schlag kommt dafür früher, und der heilende
        Begleiter bringt sein eigenes One with Nature.
      - *Gegenthese (ausgeliefert, und nichts ändert sich):* Ist kein Horn mit heilender Dressur bereit, ändert sich
        nichts; ebenso, wenn der Begleiter draußen schützt – die Regel schickt nur einen, der weder heilt noch schützt; der
        schützende geht wie im Zyklus, nachdem er sein One with Nature verbraucht hat (B0, B2), und sein Schutz läuft
        nach dem Rückzug weiter –, oder wenn ein Heiler lebt.
    - *Im Kampf ohne die Regel:* Um 18:12:16, bei 2.369 von 2.785 LP (85 %), schickte RSR die Fledermaus für Cu Sith fort. Der
      Riesen-Tunnelwurm hatte bis dahin zweimal getroffen (Sandsturm 272 um 18:12:11, ein Angriff 171 um 18:12:14; zwei
      Angriffe gingen für 0 daneben): rund 89 LP je Sekunde, ohne Heilung 27 s bis zum Fall. Über den ganzen Kampf traf
      er rund 65 bis 80 LP je Sekunde (Angriffe alle 3 s mit 104 bis 179, Sandsturm 272 und 276, Sandzyklon 100 und
      129). Die Fallzeit des Wurms stand um 18:12:16 bei rund 60 s; der Verlauf widerspricht ihr: Um 18:12:58, 42 s
      später, stand er noch bei 60 % – bei gleichbleibendem Schaden seit den ersten Treffern um 18:12:11 brauchte er ab
      18:12:16 noch rund 115 s *[Schätzung: LP des Wurms zu Kampfbeginn nahe 100 % angenommen]*. Das nächste Horn mit
      heilender Dressur (Schleim, Horn I, Abklingzeit seit 18:11:34) war 48 s später bereit. Um 18:12:58 war er tot.
      *Nachher:* Die Fledermaus bleibt, Cu Sith kommt nicht. Mit ihr verlor er netto rund 42 LP je Sekunde (18:12:06 bis
      18:12:16); seine 2.369 LP tragen ihn rund 56 s, über die 48 s bis zum Horn des Schleims, mit rund 350 LP Rest. Dann
      folgt der Schleim („Danach wieder einer, der heilt“). Ob dessen Heilung den Rest des Kampfes trägt – nach dem Verlauf
      rund eine Minute –, ist nicht gerechnet; ein Heiltrank (A635) ist der Rückhalt. Das ist eine Rechnung mit
      gleichbleibenden Raten, nicht gemessen.
    - *Preis:* Solange die Regel gilt, steht der Zyklus: kein weiteres Entfesseln, kein Schaden des nächsten
      Begleiters, der Kampf dauert länger. Die Regel liest die längere Fallzeit der Gegner und hält dann weiter – gewollt,
      denn ohne die Heilung fällst du zuerst.
    - *Mit einem Heiler in der Gruppe gilt sie nicht:* Dessen Heilung steckt nicht im Schaden der Gegner, die Regel hielte
      den heilenden Begleiter sonst in fast jedem Gruppenkampf; dort gilt B2 im Augenblick.
    - *Verworfen:* (a) Deine Fallzeit aus der eigenen Gesundheitshistorie (`GetCorrectedTTK`) gegen die Fallzeit der
      Gegner: Sie enthält die Heilung des Begleiters, beginnt erst mit dem ersten Treffer und stand um 18:12:16 bei rund
      68 s gegen rund 60 s – die Fledermaus wäre trotzdem gegangen. (b) Den heilenden Begleiter immer halten (KEEP_HEALER,
      „Geprüft und nicht gebaut“ unter B3): Ohne Treffer kostet das je 90 s einen kurzen Einsatz für nichts.
    - *Gegenthese (ausgeliefert, und nichts ändert sich):* Früh im Kampf stehen wenige Treffer, die Rate schwankt. Um
      18:12:16 standen zwei; selbst mit dem gemittelten Wert des ganzen Kampfes (65 bis 80 LP je Sekunde, 30 bis 36 s)
      liegt der Fall weit vor der Entlastung (48 s). Ohne gemessene Fallzeit der Gegner zählt nur das nächste heilende
      Horn; ohne ein solches gilt unendlich, und der Begleiter bleibt, solange du fällst. Widerlegt für diesen Kampf;
      ein Kampf, in dem die ersten Treffer viel kleiner sind als die späteren, hält den Begleiter zu spät – dagegen
      steht weiter B2 im Augenblick.
  - *Ruf in der Gefahr wartet auf den heilenden oder schützenden Begleiter* (A636; Brett 1, Kampf 5, 06.11.2026). Ist in
    der Gefahr keines dieser Hörner bereit, aber eines innerhalb eines GCD (`DefaultGCDTotal`), ruft RSR kein anderes:
    auch nicht nach der eingestellten Reihenfolge (A1536): B2 schickte es im nächsten Augenblick wieder fort, und sein Horn liefe seine ganze Erholung (90 s, auf dem Brett
    rund 66 s) ohne seinen Einsatz. Die Gefahr zählt für den Ruf auch vor dem Kampf: Stehen deine LP schon unter der
    Linie – im Brett kehren sie zwischen den Kämpfen nicht zurück (Konzept 21, K10) –, kommt schon vor dem Pull einer,
    der heilt oder schützt.
    - *Im Kampf vorher:* Um 17:32:24 rief RSR vor dem Pull Morbol (B3), um 17:32:32,95 – 0,6 s nach Kampfbeginn – schickte
      B2 ihn für Lamb fort; um 17:33:45,65 rief es Morbol als „einziges bereites Horn", 1,2 s später war Lambs Horn
      bereit und Morbol ging wieder. Zweimal lief Morbols Horn seine Erholung für rund eine Sekunde Einsatz. *Nachher:* Vor dem Pull
      kommt Lamb; um 17:33:45 wartet RSR die 1,2 s auf Lamb, Morbols Horn bleibt für später.
    - *Preis:* Bis zu einem GCD ohne Begleiter, wo sonst einer eine Sekunde dastünde.
- *B3 – Der Begleiter, der bleibt, zuletzt.* Ohne Gefahr ruft RSR unter mehreren bereiten Hörnern zuerst den, dessen
  Dressur gegen die Gegner um das Ziel am wenigsten bringt – außer die Leiste trägt beim Ruf schon eine Dressur (100
  Begleiter-TP): Dann kommt zuerst der, dessen Dressur am meisten bringt.
  - *Warum die Ausnahme:* Die Begleiter-TP sind eine gemeinsame Leiste („Was der Beastmaster hat“). Ein kurzer Kampf hat
    deshalb nur eine Dressur, und sie gehört dem, der gerade draußen steht. Gerechnet (`bst_horn_model.py`, Rudel aus vier,
    ein Flächenbegleiter unter dreien): in 8 s 28 % mehr Attacke-Wert als mit dem Flächenbegleiter zuletzt, in 11 bis 20 s
    5 bis 6 % mehr. *Preis:* In Rudelkämpfen von 45 bis 90 s 4 bis 9 % weniger, weil der lange Einsatz dann einem anderen
    gehört. Die kurzen überwiegen: Außerhalb des Crucible dauern seine Kämpfe im Median 11 s, 88 % unter 60 s; auf dem Brett
    beginnt jeder Kampf mit leerer Leiste, und die Ausnahme greift am Pull nicht. *Verworfen:* den schwachen seine Dressur
    für den stärkeren aufheben zu lassen – ab 11 s gleich gut, ab 60 s 4 bis 5 % besser, aber fällt das Rudel vor dem dritten
    Ruf, fällt gar keine Dressur (8 s: −3 %), und wie lange ein Rudel lebt, ist am Pull nicht gemessen.
  - Der zuletzt gerufene bleibt, bis das erste Horn zurück ist (der lange Einsatz). Die anderen gehen nach Entfesseln oder
    Borrow und Scheidender Schlag.
  - Wert der Dressur = Treffer × Attacke-Wert; Treffer: 1 bei Einzelziel, sonst die Gegner im Kampf im Wirkradius um
    das Ziel, mindestens das Ziel. Eine ungezogene Gruppe daneben zählt nicht.
  - *Ein Rückstoß ändert weder Wert noch Zeitpunkt.* Die Dressur der Fliegenfalle (Sour Sough) und die Entfesseln Tail Chase,
    Silkscreen und Arboreal Storm werfen laut Wirktext jeden Getroffenen 15 y zurück (Aktionen 44973, 44962, 44950, 45006;
    xivapi v2, 31.12.2026). Sie zählen in B3 und B5 wie jede andere Fläche und gehen auch gegen ein Rudel.
    - *Gemessen (47 Treffer in allen Mitschnitten bis 31.12.2026, Zähler je getroffenem Gegner):* Den Rückstoß bekamen fünf, alle an
      kleinen Gegnern (Bomber, Snoll, Schössling, Vergiftende Substanz); alle fünf waren binnen 6 s tot. 42 blieben stehen,
      darunter Strix, Gargoyle, Morbol und Ochu. Alle Treffer fielen im Crucible oder an der Puppe.
    - *Optionen:* (0) gilt. (A) Ein solches Entfesseln nur gegen einen einzelnen Gegner, sonst Borrow oder der Abgang ohne es: Die
      meisten Gegner bewegt es nicht, und die Regel nähme ihnen trotzdem 450 oder 750 je Gegner. Auch wo es wirkt, kommt weniger
      heraus: Ein Rudel aus zwei verliert 1.500 Potenz des Begleiters, dir fehlt bis zur Rückkehr der Gegner rund ein GCD der Axtkombo
      (im Mittel 420), und solange sie laufen, schlagen sie niemanden. (B) Nur Silkscreen halten, das die Getroffenen dort 30 s
      fesselt: Es ist eine Linie, schiebt sie also in dieselbe Richtung; der Preis ist ein Weg von 15 y, kein zerstreutes Rudel.
    - *Warum der Blaumagier anders rechnet* („Zauber mit Rückstoß“): Dort geht statt des Zaubers der nächste Füllzauber, und
      sein Zauber bleibt bereit; hier verfällt der Einsatz aus One with Nature.
    - *Tragende Annahme:* Außerhalb des Crucible, wo mehr Gegner den Rückstoß annehmen, kehren sie binnen ein bis zwei GCDs zurück
      *[Schätzung: 15 y Weg]*; dauert es länger, kostet jeder weitere GCD dich einen Axtschlag.
  - *Tiefkühlung hebt die Dressur der Chimäre.* The Lion's Breath bringt 450, dazu 1.000 an jedem tiefgekühlten Gegner; die
    Tiefkühlung legt The Ram's Voice, das Entfesseln desselben Begleiters, 20 s auf alle um ihn (Wirktexte 45009, 45010).
    Solange Gegner sie tragen, zählt seine Dressur 1.450 je tiefgekühltem Gegner und geht mit 100 Begleiter-TP vor Axt und
    Abschluss; Rallying Cheer füllt sie auf, wo TP fehlen. Bei vier Gegnern sind das bis zu 4.000 Attacke-Wert mehr.
    - *Gemessen (13.12.2026):* Der eine tiefgekühlte Gegner, den The Lion's Breath traf, nahm zwei Schadensanteile (2.396 und
      2.105 LP); die sieben Treffer ohne Tiefkühlung brachten je einen.
    - *Der Begleiter bleibt so lange.* Solange die Tiefkühlung noch länger als einen GCD steht, wartet der Scheidende Schlag auf die
      Dressur. In den 20 s füllt sich die Leiste um rund 90 TP (22 s je Dressur), sie wird also fast immer fertig. Ohne das Warten
      ginge er mit dem nächsten bereiten Horn kurz nach dem Entfesseln, und der Zuschlag verfiele. *Preis:* Der nächste
      Begleiter kommt bis zu 20 s später, rund ein Fünftel seines Einsatzes; schon ein tiefgekühlter Gegner wiegt das mit 1.000
      Potenz auf.
  - Bei gleichem Wert behält ein Begleiter, der heilt oder schützt, den langen Einsatz; danach die eingestellte
    Reihenfolge. Von zweien, die beide heilen oder schützen, bleibt der, dessen Dressur heilt (A1238): Seine Heilung wirkt
    nur, solange er draußen ist, der Schutz aus Entfesseln oder Borrow auch nach dem Rückzug (B2). Gegen einen Gegner
    bleibt dann meist der heilende, ohne Schaden zu kosten.
  - *Kein Nachfolger auf Vorrat* (sein Vorschlag vom 06.11.2026: „Drei Begleiter, zeitlich so verteilt, dass immer ein
    Begleiter als Nachfolger gerufen werden kann. Nicht dass alle drei Begleiter kurz hintereinander gerufen und sofort
    wieder weggeschickt werden. Bringt das was, oder hat es Nachteile?"; Einordnung: Vorschlag, Prüfaufgabe; A639). Der
    Zyklus ruft weiter jedes bereite Horn; ein Nachfolger, der heilt, kommt aus B5 und der Ablösung unter B2.
    - *Was ein Nachfolger kostet:* Jeder Ruf bringt One with Nature, also ein Entfesseln oder Borrow, und beim Abtreten
      einen Scheidenden Schlag (1.000 oder 1.500 auf Ziel und Umstehende). Ein Horn, das wartet, fehlt dem Zyklus: In drei
      Minuten kommen drei Rufe statt fünf (auf dem Brett vier statt sieben, Erholung dort rund 66 s), beim Pull zwei
      statt drei, und der Begleiter draußen bleibt jedes Mal bis zu
      90 s. Gerechnet (`bst_horn_model.py`, Regel RESERVE, ohne Gefahr; Annahmen dort, darunter 200 Potenz je Sekunde
      eigener Schaden): 8 bis 11 % weniger Schaden über drei Minuten gegen ein Ziel, 23 bis 34 % weniger in einem
      Rudelkampf von 30 bis 60 s – dort fehlt ein Scheidender Schlag auf vier Gegner.
    - *Was er bringt:* Ein Nachfolger hilft in drei Lagen – in der Gefahr (B2), wenn der Begleiter draußen fällt, und
      wenn Gegner nachkommen, die ein anderer an ihrer Schwäche trifft (K2). In der Gefahr nur, wenn er heilt oder
      schützt. Welcher wartet, entschiede sonst die Reihenfolge von B3, und die ruft im Rudel einen heilenden Begleiter
      mit Einzeldressur zuerst: Auf Vorrat bliebe der mit der Flächendressur. Gerechnet (Gefahr ab einer beliebigen
      Sekunde bis zum Ende, Rudel aus vier für 40 s, dann ein Gegner): mit Puk, Vespula und Schleim im Zyklus 84 % der
      Gefahr gedeckt, mit Vorrat 55 %; mit Kobalos statt Schleim 38 % gegen 5 %. Auf Brett 1 fiel in seinen Läufen bis
      zum 06.11.2026 kein Begleiter; über alle Bretter fielen Begleiter in 8 von 223 Kämpfen (3,6 %; 11.11.–05.12.2026,
      Konzept 21, „Horn der Rückkehr“).
    - *Was schon einen Nachfolger stellt:* Vor einem Boss setzt B5 zwei Begleiter, die heilen oder schützen, nach einer
      Gefahr im Gebiet drei. Zwei mit heilender Dressur lösen einander ab: Der eine geht, wenn das Horn des anderen
      bereit ist, und der andere kommt als nächster (B2, „Danach wieder einer, der heilt"). Gerechnet (Vespula, Schleim
      und ein zweiter heilender Begleiter, ein Ziel, 180 s): Der Zyklus deckt 100 % der Gefahrenbeginne innerhalb eines
      GCD, mit fünf Rufen; mit Vorrat ebenso, mit drei Rufen und 7,6 % weniger Schaden. Steht nur einer auf den Hörnern,
      hält ihn die Regel aus A636, sobald die Treffer der Gegner dich vor ihrer Fallzeit fällen würden und kein Heiler
      lebt.
    - *Restlücke, in Kauf genommen, mit Preis:* Ein einzelner heilender Begleiter, der geht, bevor ein Gegner getroffen
      oder angekündigt hat – im Rudel ruft B3 ihn bei Einzeldressur zuerst –, fehlt danach bis zu 90 s. Das Modell kennt
      A636 nicht; seine Werte für den Zyklus sind eine Untergrenze: Mit Puk, Vespula und Schleim findet die Gefahr ihn
      im Rudelkampf in 22 % (60 s) bis 46 % (30 s) der Fälle innerhalb eines GCD. Die Lücke ist der Augenblick vor dem
      ersten Treffer, dazu jeder Kampf, dessen erste Treffer viel kleiner sind als die späteren: Dann geht er, weil du
      laut Messung nicht vor der Entlastung fielest, und steigt der Schaden danach, greift nur B2 im Augenblick.
    - *Geprüft und nicht gebaut:*
      - Sein Vorschlag wörtlich, irgendein Horn auf Vorrat: Kosten unter „Was ein Nachfolger kostet“, der Schutz hängt am Zufall der Reihenfolge, im
        Rudel sinkt er.
      - Ein Horn, das heilt oder schützt, auf Vorrat, gerufen erst in der Gefahr (Regel SAFE_RESERVE): 100 % der
        Gefahrenbeginne gedeckt, 8 bis 26 % weniger Schaden. Die Heilung beginnt aber erst, wenn deine vorausberechnete
        Gesundheit unter der Linie liegt; ein heilender Begleiter, der schon draußen ist, heilt vorher. Gegen den
        Riesen-Tunnelwurm (65 bis 89 LP je Sekunde, B2) brächte der Vorrat die Heilung später als der Zyklus mit A636.
      - Den heilenden Begleiter zuletzt rufen und bis zum Ende halten, wo Gefahr wahrscheinlich ist (Regel KEEP_HEALER):
        100 % gedeckt, wo seine Dressur heilt; nichts, wo der Begleiter nur mit dem Entfesseln schützt; 10 % weniger
        Schaden über drei Minuten, 8 bis 17 % im Rudel, wo seine Einzeldressur die Flächendressur ersetzt.
      - Beide schlössen nur die Lücke vor dem ersten Treffer und kosteten in jedem Kampf ihrer Lage einen Ruf je 90 s.
        Vor einem Rudel setzt B5 nach einer Gefahr meist einen, der es aufhält (C1), und den ruft C1 beim Pull ohnehin
        zuerst.
    - *Gegenthesen:* Kein Defekt – richtig für die Lagen mit zwei Heilenden und für die Zeit nach dem ersten Treffer;
      die Restlücke steht unter „Restlücke, in Kauf genommen, mit Preis“. Option falsch – die Varianten sind gerechnet,
      keine deckt mehr, ohne in jedem Kampf einen Ruf zu kosten. Ausgeliefert, und nichts ändert sich – hier: nichts
      ausgeliefert; die Ablösung unter B2 ändert nur, wer nach einem heilenden Begleiter kommt.
  - *Gleichmäßig verteilt statt drei beim Pull* (seine Rückfrage vom 06.11.2026: „wieso kommen in drei minuten drei rufe.
    theoretisch können in der recoveryzeit eines rufes drei rufe erfolgen. jeweils am anfang, nach 1/3, nach 2/3 und dann
    wenn recovery des ersten abgelaufen ist" und „einfach mal die möglichkeiten durchspielen"; Einordnung: Vorschlag; A640).
    Der Zyklus bleibt, wie er ist.
    - *Die Prämisse:* Die Erholung eines Horns beginnt mit dem Rückzug seines Begleiters, nicht mit dem Ruf (R1). Rufe bei
      0, 30 und 60 s brächten das erste Horn nicht bei 90 s zurück, sondern 90 s nach seinem Rückzug bei 30 s, also bei
      120 s; der dritte Begleiter bliebe von 60 bis 120 s. Reihum ohne Lücke geht es nur, wenn jeder Begleiter
      mindestens eine halbe Erholung bleibt: draußen 45 s (Rufe bei 0, 45, 90, 135 s), auf Brett 1 rund 33 s. Das sind
      drei Rufe, bis das erste Horn zurück ist, danach zwei je Erholung – so viele wie im Zyklus. Drei Rufe in drei Minuten
      gehören zum Nachfolger auf Vorrat, nicht zu dieser Verteilung.
    - *Durchgespielt* (`bst_horn_model.py`, Regeln RULES, SPREAD, EVEN, RESERVE; Puk, Vespula, Schleim; Annahmen dort,
      darunter 200 Potenz je Sekunde eigener Schaden und 5 s für einen kurzen Einsatz; Erholung 90 s draußen, 66 s auf
      dem Brett):
      - *Zyklus* (zwei kurz, einer lang): drei Rufe in den ersten 10 s, danach zwei je Erholung – draußen in drei Minuten
        fünf, auf dem Brett sieben. Ein Nachfolger steht nach dem Pull fast nie bereit (3 bis 8 % der Zeit in Kämpfen ab
        zwei Minuten). Nach dem Pull ist ohnehin immer nur ein Horn bereit; der lange Einsatz wechselt reihum zwischen
        allen drei Begleitern.
      - *Sein Takt* (EVEN, jeder eine halbe Erholung): auf lange Sicht ebenso zwei Rufe je Erholung, aber beim Pull nur
        einer. Ein Nachfolger steht 22 bis 75 % der Zeit bereit (je länger der Kampf, desto weniger: 100 % gelten nur,
        solange das dritte Horn noch nie gerufen war). Kosten in einem einzelnen Kampf, der mit drei bereiten Hörnern beginnt: in
        30 s 43 % (ein Ziel) bis 56 % (Rudel aus vier) weniger Schaden, in 60 s 11 bis 29 %, in zwei bis fünf Minuten 4 bis
        33 % – die Entfesseln und Scheidenden
        Schläge des Pulls fehlen, und im Rudel bleibt die Flächendressur nur ein Drittel der Zeit draußen.
      - *Mischform* (SPREAD, beim Pull wie im Zyklus, danach geht der Begleiter in der Mitte bis zur Rückkehr des
        übernächsten Horns statt bei der des nächsten – 45 und 45 s statt 5 und 85 s): gleich viele Rufe beim Pull, auf
        lange Sicht dieselbe Rate; ein Nachfolger steht 13 bis 32 % der Zeit bereit. Endet der Kampf mitten in einem
        solchen Abschnitt, fehlt der zweite Ruf: −2 bis −10 %, in anderen Längen ±0 bis +1 %.
      - *Nachfolger auf Vorrat* (RESERVE, „Kein Nachfolger auf Vorrat“): immer ein Nachfolger, ein Ruf je Erholung, 11 bis 32 % weniger.
    - *Bewertet im Kampf:* Der Nachfolger zählt nur, wenn er heilt oder schützt und die Gefahr dann kommt, wenn der
      Begleiter draußen fällt, oder wenn Gegner nachkommen. Vor einem Boss lösen, wo B5 zwei heilende setzt (ohne lebenden Heiler), beide
      einander ohnehin ab (B2, „Danach wieder einer, der heilt").
      - *Seine Kämpfe* (Kampfstatus des Spiels in seinen Mitschnitten vom 02. bis 06.11.2026, Kämpfe mit einem Hornruf):
        außerhalb des Crucible 225, im Median 11 s, 88 % unter 60 s. Dort folgt Kampf auf Kampf, und die Erholung eines im
        Kampf gegangenen Begleiters läuft über die Pausen weiter: Drei bereite Hörner hat nur der erste. Als Kette gerechnet
        (zwanzig Rudelkämpfe zu 11 s, 7 s Pause): Zyklus und Mischform je 28 Rufe, die Mischform 4 % mehr Schaden, sein Takt
        20 Rufe und 19 % weniger, der Vorrat 24 Rufe und 3 % weniger; bei Kämpfen von 30 s −7, −28 und −17 %. Auf Brett 1 20 Kämpfe, im Median 91 s (82 bis 127 s).
      - *Auf dem Brett* (Erholung 66 s, Kämpfe von 80 bis 150 s gemittelt): die Mischform 4,3 % (ein Ziel) bis 5,6 %
        (Rudel) weniger, ein Nachfolger in 29 statt 9 % der Zeit; sein Takt 10,8 bis 19 % weniger, Nachfolger 60 %; der
        Vorrat 15 bis 29 % weniger.
      - Der Preis ist sicher, der Gewinn hängt an seltenen Lagen: Begleiter fielen in 3,6 % der Kämpfe
        („Was er bringt“), und die Gefahr im fünften Kampf auf Brett 1 stand das Schaf (Lamb) bereit, als B2 rief. Gegen
        den Vorrat (15 bis 29 % Preis in jedem Kampf) wiegt das nicht auf *[Schätzung]*; für die Mischform (4,3 bis 5,6
        %) auch nicht: Ein Nachfolger steht in 20 Prozentpunkten der Zeit mehr bereit, bei 3,6 % Stürzen je Kampf also in
        0,7 % der Kämpfe zusätzlich. Selbst wenn er jedes Mal den ganzen Schaden der Begleiter rettete (gemessen gut ein
        Drittel des Gesamtschadens, W1), brächte das rund 0,3 % gegen 4,3 bis 5,6 % sicheren Verlust. Nicht gebaut.
    - *Gegenthesen:* Kein Gewinn durch den Takt – gerechnet bestätigt. Option falsch – die Mischform ist die einzige
      Verteilung ohne Verlust beim Pull; ihr Nutzen liegt in den Lagen, die B2 und B5 abdecken. Ausgeliefert, und nichts
      ändert sich: entfällt, nichts ausgeliefert.
- *Nutzen jenseits von Schaden, Heilung und Schutz* (A491). Die Wirktexte aller 50 Begleiter (xivapi v2, 02.11.2026)
  legen diesen Nutzen fast ganz ins Entfesseln. Die Dressur trägt nur Blind (Dodo, Riesenwurm), Gift, Rückstoß
  (Fliegenfalle; B3, „Ein Rückstoß ändert weder Wert noch Zeitpunkt“), Albtraum (Baumschrat) und eine kleine Chance auf Verhängnis (Geist). Was davon die Wahl ändert:
  - *C1 – Aufhalten zählt als Schutz gegen ein Rudel.* Ein Entfesseln, das die Gegner um das Ziel aufhält, zählt in B2
    und B3 wie eines, das schützt: Betäubung (War Cry, Büffel, 15 s um den Begleiter), Versteinerung (Petribreath, Ziz,
    21 s im Kegel), Tiefkühlung (The Ram's Voice, Chimäre, 20 s). Das Statusblatt trägt bei allen drei `LockActions`
    („preventing the execution of actions"). Das trennt nicht: Schlaf und Albtraum tragen es auch (Status 3, 423). Was
    zählt, hindert am Handeln und endet nicht mit dem nächsten Treffer; dass ein Treffer Betäubung, Versteinerung und
    Tiefkühlung nicht beendet, sagt kein Wirktext. Gemessen (27 Mitschnitte bis 22.12.2026): Von 3.413 gewöhnlichen
    Betäubungen auf Gegnern, in die Treffer fielen, liefen 3.301 voll. Die Betäubung der Begleiter hielt an einem Gegner
    15 s über vier Treffer; an den übrigen vier und bei allen drei Tiefkühlungen endete sie mit dem Tod des Gegners. Für
    Versteinerung gibt es keinen Mitschnitt (unbelegt).
    - *Bedingungen:* mindestens zwei Gegner im Kampf greifen dich an; jeder von ihnen steht in der Reichweite um das Ziel
      (Kegel wie Kreis, wie B3); keiner trägt das Boss-Symbol; bei Betäubung ist keiner immun (`StunWatch`), und auf
      keinem liegt eine Betäubung seit seiner letzten Immunität. Die nächste wäre halbiert (The Balance).
    - *Gerechnet* (`bst_control_model.py`): Hält es zwei oder drei Angreifer 15 s auf, verhindert es in jeder Gefahr
      von 10 bis 60 s mehr Schaden als −20 % Verwundbarkeit über 48 s. Bei drei Angreifern und 30 s Gefahr ist es das
      2,5-Fache. Eine halbierte Betäubung oder ein Boss unter den Angreifern kehrt das um; deshalb die Bedingungen.
    - *Am Pull zuerst* (A542): Kommt ein Rudel auf dich zu und lebt neben dir kein Tank, ruft RSR ohne Gefahr zuerst den
      Begleiter, dessen Entfesseln es aufhält, vor B3 und vor der eingestellten Reihenfolge – sofern sein Horn One with
      Nature für Entfesseln verbraucht und Entfesseln mit dem Ruf kommt. Als Angreifer zählt dann jeder Gegner im Kampf,
      gleich wen er in den ersten Augenblicken anvisiert; er wendet sich dir zu, niemand hält ihn. Grund (Südwald,
      04.11.2026, 13:25): Raptor, Büffel und Fliegenfalle brachten auf das Rudel je 500, den Gleichstand entschied die
      Reihenfolge, der Raptor verbrauchte Entfesseln für Schaden, und als 1,5 s später die Gefahr kam, lag War Cry in
      der gemeinsamen Abklingzeit – unter Stufe 30 setzt der Ruf eines Horns sie nicht zurück (Trait 754); drei Minuten
      später stand er auf Stufe 28 (A528). Er fiel in 9 s von 781 auf 57 LP und starb. Ab Stufe 30 hätte statt der
      Abklingzeit die Ablöse den Büffel um rund 3 s verzögert. Mit dem Büffel zuerst betäubt War Cry das Rudel 15 s,
      bevor es Schaden macht. Preis: der Schaden aus dem Entfesseln des anderen Begleiters kommt später. Mit Tank zählt
      nur, wer dich anvisiert.
    - *Ein Angreifer allein zählt nur, wenn belegt ist, dass das Aufhalten ihn trifft* (A1238): Auf einem Brett sagt das
      sein Widerstand im Blatt, sonst eine Betäubung, die in dieser Sitzung schon auf einem Gegner derselben Art
      landete (`StunWatch`); für Versteinerung und Tiefkühlung gibt es außerhalb der Bretter keinen solchen Beleg.
      - *Warum überhaupt:* 15 s Aufhalten verhindern bei einem Angreifer denselben Anteil seines Schadens wie bei dreien;
        das Verhältnis unter „Gerechnet“ hängt nicht an der Zahl. *Warum nicht ohne Beleg:* Ein Gegner allein ist der
        Fall des Elitegegners oder Bosses (drei Tode vom 02.11.2026, A489). Ist er verdeckt immun, steht die Gefahr ohne
        Schutz da, weil kein zweiter Angreifer die Betäubung nimmt, und der heilende Begleiter kommt zu spät.
      - *Optionen:* (0) nie: Gegen einen starken Gegner, den man betäuben kann, bleiben 15 s Schutz ungenutzt. (A)
        immer: verliert gegen den verdeckt immunen Elitegegner den Ruf in der Gefahr. (B) gebaut.
      - *Preis:* Beim ersten Gegner einer Art ohne Blatt bleibt es beim heilenden oder schützenden Begleiter. Am Pull
        („Am Pull zuerst“) zählt weiter nur ein Rudel: Ohne Gefahr kostet die Umstellung der Reihenfolge Schaden und
        verhindert den eines einzelnen Gegners. *Ausgeliefert, und nichts ändert sich?* Ohne Büffel, Ziz oder Chimäre
        auf einem Horn, und wo der einzelne Gegner ein Boss ist.
    - *Nicht gezählt:* Schlaf (Lullaby, Schaf) – der nächste Treffer weckt, und RSR greift weiter an
      (Gemeinschaftsquelle, Konzept 08, „Ein gegnerisches Wirken stoppen“). Lähmung (nur „sometimes"). Fesseln, Schwere,
      Rückstoß, Heranziehen – sie halten keinen Gegner auf, der schon an dir steht. Verhängnis und einstellige LP – nur
      eine Chance. Stone Gaze (Kobra) – trifft nur das Ziel, also nie ein Rudel. Albtraum trägt
      eine Dressur und zählt nach einer eigenen Regel („Albtraum der Dressur“).
    - *Albtraum der Dressur zählt als Aufhalten, wo er sofort kommt* (Acorn Bomb, Baumschrat; A1258). Die Dressur legt bei jedem Einsatz ab
      100 Begleiter-TP auf das Ziel und alle Gegner um es Albtraum (Status 423, handlungsunfähig, 30 s laut Wirktext). Sie ist
      das einzige Aufhalten, das nicht an One with Nature hängt: Mit einem Begleiter draußen füllt sich die Leiste in rund 22 s
      für die nächste Dressur, kürzer als der Albtraum dauert, statt einmal je 90 s.
      - *Belege:* Ein Treffer beendet ihn nicht: Am 20.12.2026 lag er 24,1 s auf zwei Trainingspuppen und lief dort ab,
        eine davon nahm in dieser Zeit 14 Treffer. Wen er trifft, sagt auf den Brettern das Gegnerblatt: Einen eigenen Widerstand
        führt es nicht, aber das Begleiterblatt (`XBMPet`) führt den Baumschrat in derselben Zustandsspalte wie das
        Schaf (Schlaf), wie es die Tiefkühlung der Chimäre unter Versteinerung führt. 17 der 116 Gegnernamen der
        Bretter widerstehen Schlaf nicht, darunter Gremlin, Keimling, Schaudermilbe, Sukkubus-Ritterin und Dämon; die vier
        Gegner, die ihn in den Mitschnitten ganz abwehrten (Borgny, Baumschrat-, Flauros-Ebenbild, Blitz-Exergon),
        widerstehen Schlaf.
      - *Gilt:* In B2, B3 und B5 zählt der Baumschrat als schützend, wo seine Dressur jeden Angreifer erreicht, der noch
        keinen Albtraum trägt, unter den Bedingungen von C1: kein Boss-Symbol, kein bekannter Widerstand (Blatt oder in
        dieser Sitzung abgewehrt), mindestens zwei Angreifer oder einer, bei dem er belegt trifft (Blatt oder in dieser
        Sitzung gelandet). Dazu muss die Dressur sofort fallen können: Die Leiste trägt 100 Begleiter-TP, oder Rallying Cheer bringt sie
        dorthin. Sonst vergehen nach dem Ruf bis zu 22 s ohne Schutz, und ein Begleiter, dessen Entfesseln mit dem Ruf
        schützt, geht vor. Solange auf einer der angreifenden Gegnerarten noch kein Albtraum gelandet ist, steht der Baumschrat zwischen
        „schützt“ und „schützt nicht“ (Rang der gesenkten Treffsicherheit, C4): Belegt ist er bisher nur an der Puppe. Vor dem
        nächsten Kampf (B5) zählt er deshalb höchstens in diesem Rang und auf einem Brett gar nicht, weil dort jeder Kampf mit
        leerer Leiste beginnt. In der
        Gefahr geht seine Dressur dann zuerst, wie eine heilende: vor Äxten und Abschluss, mit
        Anfeuern, wenn dessen TP fehlen, und der Scheidende Schlag wartet auf sie. Tragen alle Angreifer Albtraum, zählt
        er nicht mehr als schützend, und ein heilender Begleiter löst ihn ab, während sie stillstehen.
      - *Im Kampf:* Zwei Gremlin-Ebenbilder schlagen auf dich ein, du fällst unter die Heilschwelle: Der Baumschrat
        kommt, seine Dressur hält beide bis zu 30 s, und du schlägst weiter auf sie ein. *Bilanz:* Besser: kein Schaden
        von ihnen in dieser Zeit, mehr als jede Betäubung (15 s) und je Einsatz erneuerbar. Schlechter: In der Gefahr
        geht der Baumschrat vor einem Begleiter mit stärkerer Dressur; die Dressur wartet nicht auf die Kombo. Es
        überwiegt der verhinderte Schaden, wenn der Albtraum auf gewöhnlichen Gegnern so hält wie auf der Puppe; bis dahin
        kostet der Rang hinter den belegt schützenden keinen Ruf, der sicher geholfen hätte.
      - *Optionen:* (0) nicht zählen: verschenkt das längste Aufhalten im Spiel des Beastmasters. (A) auch am Pull ohne
        Gefahr zuerst rufen: Mit 100 Begleiter-TP aus dem vorigen Kampf hielte er das Rudel vom ersten Augenblick, aber nur
        unter der Annahme, die an gewöhnlichen Gegnern unbelegt ist; die Betäubung nach C1 ist belegt und geht dort vor.
        (B) gilt.
      - *Falsifikation:* (1) *Kein Defekt:* offen, keiner der 34 Mitschnitte vom 01. bis 30.12.2026 trägt einen Albtraum auf
        einem gewöhnlichen Gegner; dass ihn 17 Gegnerarten der Bretter und Rudel draußen annehmen, ist aus der Schlafspalte
        geschlossen. (2) *Option falsch:* Endet er auf einem gewöhnlichen Gegner doch mit dem Treffer, kostet
        die Regel einen Ruf, in der Gefahr also den Platz eines anderen Schutzes, und eine vorgezogene Dressur mit vollem
        Schaden; tragende Annahme, bisher nur an der
        Trainingspuppe belegt. (3) *Ausgeliefert, und nichts ändert sich?* Ohne Baumschrat auf einem Horn, gegen Bosse
        und gegen die 99 übrigen Arten.
      - *Nachsteuerung:* Jede Abwehr und jeder Treffer lernt je Gegnerart für die Sitzung (`NightmareWatch`) und schlägt
        das Blatt; verschwindet ein Albtraum, von dem noch mehr als ein GCD übrig war, obwohl der Gegner lebt, zählt die
        Art als nicht zu halten. Jeder Fall schreibt eine Zeile „nightmare on …“.
  - *C2 – Elementarschutz zählt nicht als Schutz* (eine Lesart des Katalogs B1, kein eigener Schalter). Strut (Dodo:
    Erdschaden −15 %) und Formic Pheromones (Treiberameise: Wasser-, Erd- und Eisschaden −15 %) zählen nicht als Schutz,
    obwohl ihr Text „damage taken" nennt: Gegen physischen oder nicht-elementaren Schaden halten sie nichts ab, und
    welches Element ein Gegner nutzt, sagt außerhalb des Crucible kein Blatt im Voraus. Im Crucible nennt das Blatt die
    Aktionen jedes Gegners; dort zählen sie, wo eine davon ihr Element trägt, im Rang der gesenkten Treffsicherheit (C4;
    Konzept 21, „K5 – Zustände“, Stufe 3). „damage taken" zählt nur, wenn der Satz kein Element
    nennt. Smoldering Scales (magische Verwundbarkeit −20 %) und Beastskin (physischer Schaden −25 %) bleiben Schutz.
  - *C3 – Kein Schaden für die Gruppe in der Gefahr.* Hypodermic Hustle (Kaktor) gibt jedem Gruppenmitglied in 20 y, den
    Begleitern nicht, 21 s lang +20 % Schaden, „but inflicts damage over time"; wie viel, nennt kein Text. Solange du in
    Gefahr bist oder ein lebendes Mitglied in diesem Umkreis unter seiner Heilschwelle steht, wartet dieses Entfesseln. Der Kaktor bleibt
    dann draußen, oder B2 schickt ihn für einen sicheren Begleiter weg. Preis: der Schadensbonus kommt später.
  - *C4 – Gesenkte Treffsicherheit zählt als Schutz, wo sie beziffert ist* (A644). Zwei Entfesseln nennen eine Zahl:
    Sticky Tongue (Karpfenkröte, „Reduces target's accuracy by 10%", 44996) und Ultrasonics (Fledermaus,
    „Reduces targets' accuracy by 10%", 44972; ActionTransient, xivapi v2, 07.11.2026). Die getroffenen Gegner treffen
    laut Wirktext um 10 % schlechter; wie viel Schaden das abhält, nennt keine Quelle: Es mindert nur Angriffe, die
    verfehlen können, und höchstens um ihren Anteil; ob Flächen und Zauber der Gegner verfehlen können, ist unbelegt.
    Eine Schadensminderung wie Water Wall (magische Verwundbarkeit −20 %) mindert jeden Treffer ihrer Art. Ein solches
    Entfesseln steht deshalb zwischen „schützt“ und „schützt nicht“ (A1239): In B2 kommt sein Begleiter, wenn keiner, der
    heilt, schützt oder stoppt, bereit ist oder binnen eines GCD zurückkommt; in B5 und im Hornfenster des Crucible
    füllt er einen verlangten schützenden Platz nur, wo keiner von ihnen dafür da ist; in B3 bleibt bei gleichem Wert
    zuerst der heilende, dann der schützende, dann er. Im Crucible zählt es nur gegen Gegner, die Blind nicht abwehren
    (Konzept 21, „K5 – Zustände“, Stufe 2).
    - *Im Kampf:* Zwei Hörner sind in der Gefahr bereit, Karpfenkröte und ein Begleiter mit Water Wall, die Karpfenkröte
      steht in der Reihenfolge vorn. Gleichrangig gezählt kam sie, und du nahmst jeden Zauber ungemindert; jetzt kommt
      der schützende. Ist nur sie bereit, kommt sie weiter.
    - *Optionen:* (0) gleichrangig: verdrängt belegten Schutz durch unbelegten. (A) gar nicht zählen: In der Gefahr ohne
      anderen Schutz entschiede der Schaden. (B) gebaut. *Preis:* keiner, wo sie der einzige Schutz ist, sonst kommt ihr
      Begleiter nach dem schützenden. *Falsifikation:* (1) *Kein Defekt:* widerlegt, wo beide bereit sind. (2) *Option
      falsch:* Hielten 10 % Treffsicherheit mehr ab als der andere Schutz, stünde sie zu Recht vorn; gegen −20 % auf
      jeden Treffer kann sie das nicht, gegen eine Barriere nur in einem langen Kampf. (3) *Ausgeliefert, und nichts
      ändert sich?* Ohne Karpfenkröte und Fledermaus; die Fledermaus zählt ab Stufe 8 über ihre heilende Dressur.
  - *Unverändert, mit Grund:*
    - Gruppenstärkung (King's Will, Frozen Heart, Scamper) und Verwundbarkeit oder Resistenz am Gegner: zeitlich
      ausrichten bringt gegen B3 zwischen −8,4 und ±0 % (B4, verworfen).
    - Reinigen (Ultrasonics, Fledermaus): Die Fledermaus zählt schon über ihre heilende Dressur.
    - Stärkung entfernen (Bloodcurdling Caw, Kapgeier): Welche Stärkung eines Gegners zählt, liest RSR nirgends.
    - Belegungen nach Inhalt wie bei Daedalus: Das ist die Wahl der drei Begleiter (B5, „Belegung der Hörner in der
      Rotation"), nicht die Wahl unter ihnen.
  - *Gegenhypothesen:*
    - Kein Gewinn: Ohne Rudel und ohne Gefahr ändert C1 nichts. C2 ändert nur etwas mit Dodo oder Treiberameise auf einem
      Horn.
    - Option falsch: Ein Rudel, das nicht vom Boss-Symbol erfasst wird und doch immun ist (Elitegruppen), kostet einen
      Ruf ohne Wirkung. Bei Betäubung zeigt `StunWatch` die Immunität nach dem ersten Fehlschlag; bei Versteinerung und
      Tiefkühlung bleibt das offen. Der Preis ist ein Ruf, danach kommt der nächste sichere.
    - Ausgeliefert, und nichts ändert sich: wenn er keinen Begleiter mit Kontrolle hat (Büffel ab Stufe 8 einfangbar,
      Ziz ab 16, Chimäre ab 38), Entfesseln nicht hat (vor Stufe 18) oder die Hörner auf Borrow stehen.
  - *Optionen und Abwägung im Kampf:*
    - *C1:* (0) Nullvariante: Aufhalten zählt nicht; die Wahl folgt dem Schaden und der Reihenfolge – so im Südwald am
      04.11.2026: Der Raptor verbrauchte Entfesseln, War Cry lag in der gemeinsamen Abklingzeit, er starb. (A) Gebaut:
      Aufhalten zählt als Schutz gegen ein Rudel von mindestens zwei Angreifern, am Pull zuerst. Dazu ein
      einzelner, wo belegt ist, dass es ihn trifft. (B) Gegen jeden Angreifer allein: verliert gegen verdeckt immune
      Elitegegner den Ruf. (C) Schlaf mitzählen: Der nächste Treffer weckt. Stärke von (A): 15 s Betäubung des Rudels, bevor
      es Schaden macht; gerechnet mehr verhinderter Schaden als −20 % Verwundbarkeit über 48 s in jeder Gefahr von 10
      bis 60 s. Schwäche: Der Schaden aus dem Entfesseln des anderen Begleiters kommt später. Chance: `StunWatch` zeigt
      eine Immunität nach dem ersten Fehlschlag. Bedrohung: Eine verdeckt immune Elitegruppe kostet einen Ruf. Es
      überwiegt (A); (C) zählte einen Schutz, den der nächste eigene Treffer aufhebt.
    - *C2:* (0) Nullvariante: „damage taken“ zählt immer – Dodo und Treiberameise gälten als Schutz gegen physischen und
      nicht-elementaren Schaden, und das Horn stünde in der Gefahr ohne Schutz. (A) Gebaut: Es zählt nur, wo der Satz
      kein Element nennt. (B) Im Crucible zusätzlich nach den Aktionen des Blatts (gebaut, Konzept 21, K5, Stufe 3). Stärke von (A): keine
      Scheinsicherheit. Schwäche: Außerhalb des Crucible zählt gegen Erd-, Wasser- oder Eisschaden ein wirksamer Schutz
      nicht. Bedrohung: ein Gegner, der nur mit diesem Element trifft. Es überwiegt (A).
      *Falsifikation:* (2) *Option falsch:* der Fall der Bedrohung; außerhalb des Crucible sagt kein Blatt das Element
      voraus. (3) *Ausgeliefert, und nichts ändert sich?* Ohne Dodo und Treiberameise auf einem Horn.
    - *C3:* (0) Nullvariante: Hypodermic Hustle auch in der Gefahr – +20 % Schaden der Gruppe, dazu Schaden über Zeit
      auf jedes Mitglied im Umkreis, dessen Höhe kein Text nennt, während eines davon ohnehin fällt. (A) Es wartet, solange du
      oder ein Mitglied im Umkreis in Gefahr ist. (B) Nach der Höhe des Schadens über Zeit: Keine Quelle nennt sie. Stärke von (A): kein zusätzlicher Schaden
      in der Gefahr. Schwäche: Der Schadensbonus kommt später. Chance: B2 kann den Kaktor für einen sicheren Begleiter
      wegschicken. Bedrohung: ein Mitglied, das erst nach dem Entfesseln in Gefahr gerät; es trägt den Schaden bis zu 21 s.
      Es überwiegt (A) nach „Spielweise“ (CLAUDE.md): Der
      Zusatzschaden trifft sicher, der Bonus wartet nur. *Falsifikation:* (1) *Kein Defekt ohne C3:* unbelegt, solange
      die Höhe fehlt; tragende Annahme mit Messweg: die Ticks des Status aus Hypodermic Hustle auf dir im
      ACT-Mitschnitt. (2) *Option falsch:* bei einem kleinen Schaden über Zeit verschenkte (A) den Bonus; dieselbe
      Messung entscheidet. (3) *Ausgeliefert, und nichts ändert sich?* Ohne Kaktor auf einem Horn oder ohne Gefahr.
- *B6 – Die Ablöse: Der Begleiter geht erst, wenn der Nachfolger folgen kann* (A708; sein Auftrag vom 11.11.2026:
  „innerhalb der kämpfe, wie da die beste ablöse erfolgt zwischen den hörnern").
  - *Mechanik:* Nach dem Scheidenden Schlag braucht der Begleiter rund 2,25 s, bis er fort ist (gemessen 11.11.2026 an drei
    Ablösen: Schlag im Mitschnitt, „out None" im Protokoll 2,25 bis 2,28 s später). Erst dann nimmt das Spiel den Ruf des
    nächsten Horns, eine Fähigkeit mit 1,0 s Wirkzeit (Action 44881, 44892, 44894: Cast100ms 10, xivapi v2). RSR beginnt
    sie nur vor dem Fenster, das vor dem GCD frei bleibt (`ActionHelper.AbilityClipWindow`), und nur, wo ein Wirkvorgang beginnen kann – nicht im Laufen ohne Bewegungssperre.
    Ein Ruf eines anderen Horns, solange ein Begleiter draußen ist, kommt in seinen Mitschnitten nicht vor (0 von 77
    Rufen am 11.11.2026): Das Spiel sperrt jedes Horn, solange ein Begleiter steht oder abzieht
    (Teilgrund `BasicCheck:GameStatus`, Spuren vom 05. und 06.12.2026).
  - *Gemessen (seine fünf Läufe vom 11.11.2026, 51 Ablösen des Zyklus):* Fiel der Schlag höchstens 1,0 s nach einem GCD,
    kam der Ruf im Stand 2,5 s später (Median, 21 Fälle); fiel er später im GCD, erst 4,1 s später (9 Fälle im Stand):
    Der Begleiter war fort, als das Ruffenster dieses GCD schon zu war, und der Ruf wartete auf den nächsten. Lief er
    zwischen Schlag und Ruf (21 von 51), dauerte es im Median 4,0 bis 4,4 s, im Endkampf von Lauf 1 12 s (15:07:45 bis
    15:07:57): Pugil, der Heiler, ging, er lief 10 s, und kein Horn konnte gewirkt werden. Er stand dabei bei 83 bis 80 %
    LP; in den 12 s griffen ihn zwei Gegner an, und er verlor 44 von 1.420 LP. Gekostet hat die Lücke vor allem den
    Schaden und die Heilung des Begleiters.
  - *Optionen:* (a) Nullvariante. (b) Der Schlag des Zyklus fällt nur, wenn der Begleiter fort ist, bevor das Ruffenster
    des nächsten GCD schließt; sonst nach dem nächsten GCD. (c) Der Schlag des Zyklus wartet, solange der Ruf jetzt nicht
    beginnen könnte (Laufen ohne Sperre, Gefahr am Platz unter der Sperre, BossMods Wirkgrenze). (d) Die Bewegungssperre
    für den Ruf: trägt ihn schon, wo „Lock movement while casting" an ist (der Ruf ist ein Wirkvorgang); ab Werk aus,
    seine Entscheidung (A651). (e) Ruf eines anderen Horns ohne Schlag: ausgeschlossen, das Spiel sperrt ihn
    („Mechanik“); er verschenkte zudem den Schlag (1.000 Potenz auf Ziel und Umstehende). (f) Der Ruf im späten Fenster
    des GCD: schiebt den nächsten GCD; für einen Ruf, der ohnehin mitten im GCD fällig wird, gilt das (W1), der Schlag
    des Zyklus wartet lieber mit dem Begleiter draußen.
  - *Abwägung im Kampf:* (b) *Stärken:* Der Ruf kommt zum selben Zeitpunkt wie ohne die Regel (der nächste GCD plus sein
    Fenster), der Begleiter draußen bleibt bis dahin rund 1,6 s länger und schlägt weiter zu; die Zeit ohne Begleiter
    sinkt bei den späten Schlägen im Stand (9 von 51, 18 %) von 4,1 auf 2,5 s; bei den späten im Laufen trägt (c). *Schwächen:* Sein Horn beginnt die Erholung bis zu einen GCD später (sie
    beginnt mit dem Abtreten); über einen Kampf von 60 bis 130 s ein bis drei Ablösen, je bis 2,4 s. *Bedrohungen:* Die
    Zeit bis zum Abtreten schwankt (Entfernung, Animation); RSR misst sie je Abtreten selbst und rechnet mit der längsten
    der Sitzung – zu lang gemessen heißt einen GCD später schlagen, nie eine längere Lücke. Die Regel hält höchstens
    einen GCD: Passt auch das erste Fenster des nächsten GCD nicht (ein kürzerer GCD unter Tempo, etwa Hasty Spirit des
    Bestien-Verkürzungsmittels), bringt Warten nichts, und der Schlag fällt. Rollt kein GCD (kein Ziel in Reichweite), gilt
    sie nicht: Dann nimmt das Spiel den Ruf, sobald der Begleiter fort ist. (c) *Stärken:* Wer läuft,
    behält den Begleiter, der zuschlägt, die Feindseligkeit hält und heilt; der Schlag geht nicht verloren, er fällt,
    sobald er steht. Der Fall vom Endkampf (Schlag 1,2 s nach dem GCD, dann 10 s Lauf) fällt mit (b) und (c) weg: (b)
    hält den Schlag bis nach dem nächsten GCD, da läuft er schon, und Pugil bleibt. *Schwächen:* Wer dauernd läuft,
    wechselt nicht; der Nachfolger könnte dann ohnehin nicht kommen. *Bedrohungen:* Er bleibt nach dem Schlag doch
    stehen oder läuft erst danach los – wie ohne die Regel. (d) hängt an seiner Einstellung, die RSR nicht ändert. (e), (f)
    unter „Optionen“.
  - *Gewählt:* (b) und (c) zusammen, für jeden Rückzug des Zyklus: den Scheidenden Schlag und das Entfesseln, nach dem
    der Begleiter geht (Final Sting, R1). Ebenso für den vorsorglichen Wechsel zum heilenden Begleiter (A642): Die Gefahr ist dort noch nicht
    da, und wer läuft, hätte nach dem Schlag weder den alten noch den heilenden Begleiter. Liegt deine vorausberechnete Gesundheit unter der Linie,
    gilt B2, und der Schlag fällt sofort. *Nicht* für die Ablösung in der Gefahr (B2): Dort zählt, wann der Heiler
    kommt; der Schlag im Laufen bringt ihn 2,25 s früher, sobald er steht, und eine zu lang gemessene Abtretzeit kostete
    ihn einen GCD. *Nicht* für das Entfesseln vor dem Fall des Rudels im Endkampf (A624): Dort folgt keiner.
  - *Wechselwirkungen:* B3 (der zuletzt Gerufene bleibt) und R1 (nur mit bereitem Ersatzhorn) bleiben Vorbedingung; A530
    (Deckung nach Zähnefletschen) und B2/A636 (heilender Begleiter in der Gefahr) halten und gehen vor. Konzept 21, K11
    (LP der Begleiter): ein GCD länger draußen ist ein GCD länger im Schaden – wo ein Begleiter fiele, hält K9 ihn
    ohnehin nicht im Feld. Kreszentia, Maskenkarneval: keine Hörner. Außerhalb des Crucible gilt dieselbe Regel.
  - *Ebene:* nur der Beastmaster ruft Begleiter mit einer Fähigkeit mit Wirkzeit; die Stufen darüber bleiben leer.
  - *Falsifikation:* *Kein Defekt:* widerlegt an 18 von 51 späten Schlägen (9 im Stand mit 1,6 s mehr Lücke, 9 im
    Laufen) und an den 12 s im
    Endkampf. *Option falsch:* Das Halten kostet Schaden – der Schlag fällt mit gleicher Potenz einen GCD später, der
    Ruf zur selben Zeit; es kostet nur die spätere Erholung des Horns. Die Messung der Abtretzeit trügt – sie steuert
    selbst nach, in die sichere Richtung. *Ausgeliefert, und nichts ändert sich:* Er steht fast immer und RSRs Schlag
    fiel schon früh im GCD – dann bleibt es bei 2,5 s; einen Ruf ohne Abtreten sperrt das Spiel („Mechanik“).
  - *Messmittel:* Je Abtreten des Zyklus schreibt RSR, wie lange der Begleiter bis zum Verschwinden brauchte und wie
    lange danach kein Begleiter draußen war; hält die Regel den Schlag, eine Zeile mit dem Grund, einmal je Halt.
  - *Wo der Ruf ausbleibt (A975, A1257):* *Gemessen* (Spuren und Mitschnitte vom 14. bis 22.12.2026): 334 Strecken ohne
    Begleiter im Kampf, im Median 0,9 s, 34 davon länger als 5 s, die längste 19,8 s. In diesen langen Strecken war ein
    Horn rund drei Viertel der Zeit bereit, und die Wahl lehnte es ab (chosen 0 s bis auf Bruchteile; Teilgrund
    `BasicCheck:Casting`: ein Wirkvorgang kann jetzt nicht beginnen). Meist lief er: Flächen im Endkampf, das Gargoyle- und
    das Frostdrachen-Ebenbild. In höchstens rund 59 von 233 s mit bereitem Horn stand er dabei, etwa 6,5 s am Stück gegen
    das Golem-Ebenbild (21.12., 14:35). Dort hielt den Ruf, was für Zauber gebaut ist: der gelernte Vorlauf vor dem
    eigenen Gehen (Konzept 03, „Zauberbeginn vor dem eigenen Gehen: gelernter Vorlauf und Pause“). Sein Median lag in
    diesen Sitzungen bei 5,2 bis 5,3 s, also begann in den letzten 6,3 s vor jeder Fläche an seinem Ort kein Horn, obwohl
    die Wirkzeit 1 s ist [Schätzung: dieselbe Sperre erklärt die beiden Strecken vom 21.11.2026 auf Brett 3, 18 und 19 s
    im Stand mit bereitem Horn bis zu seinem Tod; die Spur nennt den Teilgrund dort nicht].
    - *Gilt:* Der Vorlauf hält den Hornruf nicht mehr zurück. *Bilanz:* Besser wird jede Strecke im Stand vor einer Fläche:
      Der Begleiter kommt bis zu 6 s früher, schlägt zu, zieht Gegner und kann heilen. Schlechter wird, dass mehr Rufe
      durch sein Gehen brechen (bisher 22 von rund 510); ein Abbruch kostet höchstens 1 s, in der keine andere Fähigkeit
      geht, keinen GCD und kein Horn. Der Begleiter überwiegt.
    - *Der Zyklus fragt nach dem Zeitpunkt des Rufs, nicht nach jetzt:* Der Scheidende Schlag des Zyklus wartet, wenn er
      nach seinem gemessenen Vorlauf gerade dann ginge, wenn der Ruf fällig ist – der Begleiter ist erst nach der
      gemessenen Abtretzeit (rund 2,1 s) fort. Gehalten wird, wenn die Landung nach dem Abtreten kommt und vor
      „Abtreten plus Wirkzeit plus Vorlauf“; landet sie vorher, steht er zum Ruf wieder. Das Fenster ist so lang wie das
      alte (Vorlauf plus Wirkzeit, rund 6,2 s), nur um die Abtretzeit verschoben; der Zyklus wartet also nicht länger,
      sondern an der richtigen Stelle.
    - *Verworfen:* (0) nichts ändern – die Sperre schützt hier nichts, was der Abbruch kostet. (a) Den Schlag halten,
      wenn er in den letzten Sekunden lief: trennt nicht (lange Lücken nach 14 % dieser Schläge gegen 8 % der übrigen bei
      4 s Rückblick; 47 bis 84 Schläge zu halten, um 6 bis 10 lange Lücken zu treffen). (b) Den Vorlauf nur kürzen: Jede
      Länge ohne Schaden beim Abbruch ist eine Sperre ohne Grund.
    - *Falsifikation:* Kein Defekt – widerlegt durch die Standzeit mit bereitem Horn. Option falsch, weil der Ruf im
      Gehen bricht – ein Abbruch kostet keinen GCD. Ausgeliefert, und nichts ändert sich: Den größeren Teil der langen
      Strecken lief er wirklich; dort kann kein Horn wirken, und die Lücke bleibt. *Annahme:* Im Stand hielt der Vorlauf
      und nicht BossMods Wirkgrenze (12 Episoden für Kampfhorn I in derselben Spur). *Messweg:* die Zeile unten.
    - *Messmittel:* Die Ablöse misst jede Strecke ohne Begleiter; sie beginnt auch, wenn der Begleiter fällt, und zu
      Kampfbeginn ohne Begleiter – ein ausbleibender erster Ruf kostet dasselbe –, dann mit „from the pull“ in der Zeile,
      damit die Auswertung der Ablöse sie nicht mitzählt (A980). Sie zählt je Frame, ob ein Horn mit Begleiter bereit ist,
      wie lange er dabei am Stück stand, ob die Rotation es als nächste Aktion gewählt hat, ob das Tor zum Drücken dabei zu ist (vom
      laufenden Zauber bleibt mehr als der Vorlauf, oder die Animationssperre läuft; `ActionUpdater.GateClosedByCastOrLock`
      mit den Bedingungen von `CanDoAction`) und wie oft ein Ruf zu wirken beginnt. Ist die Strecke länger als ein GCD,
      steht das am Ende in ihrer Zeile – auch wenn kein Begleiter mehr kommt (Kampfende, eigener Fall). *Auswertung:*
      „chosen 0 s“ bei bereitem Horn heißt, die Wahl lehnt ab; ob im Laufen oder im Stand, sagt die Zeile „horn stretch“
      daneben mit dem längsten Stand am Stück bei bereitem Horn ohne Ruf (bis zum Fenster vor dem GCD ist es das
      Warten auf das nächste Ruffenster, darüber hält eine Sperre). Gewählt, aber das Tor zu, heißt, das Drücken wartet; gewählt, Tor offen und kein Wirkbeginn heißt,
      das Spiel oder der Server nimmt den Ruf nicht („the server rejected …“, A971). Kosten je Frame: ein Vergleich und
      vier Abfragen, nur ohne Begleiter im Kampf.
  - *Vorrang des Rufs (A800):* Ist kein Begleiter draußen, geht der Ruf des nächsten Horns vor jede andere Fähigkeit;
    davor bleibt nur Schutz in der Gefahr (Scaleskin, B2). *Gemessen (sein Lauf vom 14.11.2026, Brett 2):* Nach dem
    Abtreten kam der Nachfolger 0,9 s später, wo keine andere Fähigkeit dazwischenkam, und 3,1 bis 3,4 s später, wo RSR
    das Ruffenster vor dem nächsten GCD mit Beastskin, Rally oder Gale Axe belegte (Kampf 8: Beastskin direkt nach dem
    Abtreten, dann der GCD; Anspornen (Rally, 44905) und Hiebsturm (Gale Axe, 44889) ebenso). Der Ruf stand in
    `GeneralAbility` hinter Beastskin, und `AttackAbility` mit Rally, Rallying Cheer und Gale Axe läuft vor ihr. *Im
    Kampf:* Ohne Begleiter greifen die Gegner dich an, und sein Schaden fehlt; jede Ablöse gewinnt rund einen GCD.
    *Preis:* Beastskin (30 s, solange die Kinship steht) und die TP-Fähigkeiten (Rally, Rallying Cheer: 120 s, ab Stufe
    42 und 48 90 s) kommen ein Fenster später; Gale Axe verschiebt sich um ein Fenster. *Gegenthese:* Beastskin schützt
    dich in der Lücke. Widerlegt nur im Crucible nach Zähnefletschen: Dort zieht der zurückkehrende Begleiter die Gegner
    von dir weg. Außerhalb zieht er niemanden weg („Tanken“), und die Gegenthese hält. Deshalb gehen vor dem Ruf (A1238): in der
    Gefahr Beastskin, sobald du Schaden einstecken musst (physischer Schaden −25 %, 30 s), wie Scaleskin gegen Magie;
    und die Fähigkeiten, deren Zeitpunkt der Gegner setzt – Gezieferpanzer gegen einen angekündigten Rückstoß,
    Seelenschmerz auf einen Zauber, der sich unterbrechen lässt, Läuternde Asche zum Reinigen. Ihre Kinship läuft nach dem Rückzug des
    Begleiters weiter; die Lage tritt also genau ohne Begleiter auf, und ein Fenster später hat der Rückstoß schon
    getroffen oder die Wirkzeit des Gegners geendet. Vor Schadens- und TP-Fähigkeiten geht weiter der Ruf. *Preis:* In
    diesen Lagen kommt der nächste Begleiter ein Fenster später.
- *B7 – Der Begleiter geht, bevor ihn Schaden über Zeit fällt* (A1263; meine Ableitung aus „Sicherheit vor Schaden“):
  - *Gilt:* Nehmen die Ticks des laufenden Schadens über Zeit dem Begleiter alle LP, bevor er später noch fort wäre –
    gerechnet über einen GCD bis zum nächsten Webfenster plus die gemessene Abtretzeit (B6) –, geht er jetzt, durch den Scheidenden
    Schlag oder das Entfesseln, nach dem er abtritt. Ohne die Haltegründe des Zyklus (B6), auch ohne bereites Ersatzhorn
    und auch, während er dich nach Zähnefletschen deckt: Die Deckung endete wenige Sekunden später mit seinem Fall. Nur
    zwei Dinge gehen vor: eine bereite Dressur, die dich in der Gefahr heilt oder deine Angreifer stoppt, und seine
    Deckung, solange du an deiner LP-Grenze stehst (Konzept 21, K9 Regel 1).
  - *Nachsteuerung:* Fällt der Fortgeschickte doch noch am Gift, geht der nächste einen GCD früher, für den Rest der
    Sitzung. Als Fall zählt nur ein Tick, der mindestens so viel nimmt, wie er zuletzt noch hatte. Dass die Figur tot
    liest, zählt nicht: Das tut jeder Begleiter vom Fortschicken bis zu seinem Verschwinden (Konzept 21, K11, „Abtreten
    ist kein Fall“); jeder gelungene Rückzug hätte den nächsten sonst um einen GCD vorgezogen, ohne Grenze.
  - *Gemessen* (alle Mitschnitte bis 22.12.2026, Bretter 1 bis 5): 717 gerufene Begleiter, 12 gefallen, 4 davon an
    Schaden über Zeit, alle am 20. und 21.12. auf Brett 4 (Poison und Toxicosis der Morbol-, Ochu- und Aasbrühen-Kämpfe,
    rund 80 bis 230 LP alle 3 s). In drei der vier Fälle hatte Provozieren (K9 Regel 2) den Gegner schon weggenommen;
    gegen das Gift hilft es nicht. Zweimal war ein anderes Horn bereit, und B6 hielt den Schlag, um den Ruf ins Fenster
    zu legen; darunter fiel der Begleiter. 29 andere gingen höchstens 8 s nach einem Tick und lebten weiter; der
    früheste kam nach 49 s zurück, ohne Tick (Riesenwurm ging mit 662 LP bei 224 je Tick).
  - *Über alle 65 Einsätze mit solchen Ticks gerechnet:* Die Regel greift in sechs. Vier davon sind die vier Gefallenen;
    die zwei übrigen gingen ohnehin 5 und 9 s später im Zyklus, mit einem Tick Rest. Kein Begleiter ginge, der sonst
    länger gekämpft hätte.
  - *Warum:* Ein gefallener Begleiter fehlt in jedem weiteren Kampf des Bretts, bis ein Horn der Rückkehr ihn zurückholt, und
    kostet den Bonus dafür, dass keiner fiel; ein abgetretener schlägt zum Abschied noch zu und kommt mit seinen LP
    wieder. Fort ist er in beiden Fällen, nur wenige Sekunden früher.
  - *Optionen:* (0) Nullvariante: er fällt. (A) gebaut. (B) Ein fester LP-Anteil, unter dem er geht – ein vergifteter mit
    vielen LP ginge zu früh, einer mit starkem Gift zu spät. (C) Auch gegen Angriffe: nein, dagegen wirkt Provozieren; nach
    ihm fiel in der Spur vom 14. bis 22.12. nur einer an einem Angriff (Ausradieren, schon im Wirken, 1.099 LP auf
    einmal), den auch das Abtreten nicht mehr vermied. (D) Immer zuerst der Heiltrank: Er kostet einen Gegenstand, wo das
    Abtreten nichts kostet; er bleibt der Weg, wo kein anderes Horn bereit ist (Konzept 21, Gegenstände, Regel 7).
  - *SWOT:* *Stärke:* Der Schaden ist sicher und auf den Tick genau bekannt, die Regel spekuliert nicht. *Schwäche:* Ein
    noch nicht verbrauchtes Eins mit der Natur geht verloren, das fällt mit dem Fall ebenso weg; ohne Ersatzhorn
    greifen die Gegner dich ein paar Sekunden früher an. *Chance:* Das nächste Horn kommt früher. *Bedrohung:* Eine
    Heilung hätte ihn noch gerettet – von selbst kommt keine: Bei allen 380 gemessenen Ticks lag „LP-Regeneration
    unwirksam“ auf ihm. Überwiegt klar.
  - *Falsifikation:* *Kein Defekt:* widerlegt an vier Fällen. *Option falsch:* Das Gift läuft nach dem Abtreten weiter –
    29 Abgetretene lebten. *Ausgeliefert, und nichts ändert sich:* Der Schlag kann nicht fallen, weil kein Ziel in
    Reichweite ist; dann fällt er wie bisher. *Annahme:* Während des Abtretens (rund 2,1 s) tickt das Gift weiter; stimmt
    sie nicht, geht er höchstens einen Tick zu früh.
  - *Ebene:* Begleiter hat nur der Beastmaster; Brett und Außenwelt gleich.
- Jede Wahl und jeder Wechsel aus Gefahr schreibt eine Zeile ins `DefenseTrace.log`: Horn, Begleiter, Grund.
- *Zustandszeile* (A489): Sobald sich ändert, was diese Regeln und das Anfreunden lesen, schreibt RSR eine Zeile
  „beastmaster state": Begleiter der drei Hörner, wie RSR sie liest; das Horn draußen; die Optionen
  „Choose the battlehorn by the situation" und „Capture familiars you do not have yet"; ob Anfreunden eingeschaltet ist;
  ob das Spiel die Liste der Begleiter geladen hat; Stand des Katalogs; ob die Zielart nach Gefahr gilt, weil neben ihm
  kein Tank und kein Heiler lebt (Konzept 03, „Zielart ohne Tank und Heiler“, A525). Anlass: Am 02.11.2026 rief RSR in einer Stunde mit allen Regeln
  (b83dc3ce9) 28 Hörner, ohne dass eine Regel eine Zeile schrieb oder den Katalog anlegte. Ob die Hörner leer gelesen
  wurden, eine Option aus war oder Anfreunden gesperrt, sagen die Dateien nicht; die Zeile sagt es beim nächsten Kampf.
- *Welche Rotation läuft* (A490, für jeden Job): Ebenso möglich ist, dass gar nicht BST_Reborn lief, sondern eine
  Beastmaster-Rotation aus einer geladenen Bibliothek; sie drückte dieselben Hörner, ohne eine dieser Zeilen. Das zeigt
  die Zeile „rotation“ (Konzept 03, „Einstellungen je Job und je Rotation“, *Welche Rotation läuft*). Fehlt dann die
  Zustandszeile, obwohl BST_Reborn genannt ist, erreicht die Rotation `GeneralGCD` nicht.

*Gerechnet* (`bst_horn_model.py`: eine gemeinsame TP-Leiste, eine Dressur je 22 s mit Begleiter draußen – gemessen 2,5 je 90 s
Kampf, in denen 61 % der Zeit einer draußen stand –; Annahmen dort benannt: kurzer Einsatz 5 s, eigener Schaden 200 je
Sekunde, alle Gegner eines Rudels im Wirkradius):
- Ohne Gefahr verliert die Wahl nach B1 und B3 gegen die feste Reihenfolge über drei Minuten nie Schaden, wenn die Leiste
  leer beginnt. Bei einem Rudel, wenn der Flächenbegleiter sonst nicht zuletzt käme, sind es bis zu 1,1 % (Rudel für 40 s)
  und 3,5 bis 6,5 % (Rudel durchgehend) mehr. Trägt die Leiste am Pull schon eine Dressur, gilt die Ausnahme unter B3.
- In einer Gefahr ab 40 s ist der heilende Begleiter sofort draußen; mit der festen Reihenfolge nach 55 s, wenn er zuerst
  dran war. Beginnt die Gefahr erst, nachdem sein Horn in die Abklingzeit ging (im Modell ab 100 s), hilft keine
  Reihenfolge.
- Anteil einer Gefahr bis Kampfende, in dem ein heilender Begleiter draußen ist oder ein Schutz aus Entfesseln läuft
  (Hörner Schleim, Vespula, Kobalos und ihre Umstellungen, ein Gegner): B2 hält 60 bis 100 %, die feste Reihenfolge 0
  bis 100 %. Hielte B2 jeden schützenden Begleiter draußen, fiele der Anteil in drei von neun Fällen auf 13 bis 27 %:
  Sein Schutz läuft nach 48 s ab, und der heilende kommt nicht. Ein Fall geht gegen B2 aus (60 statt 100 %): B3 gibt dem
  sicheren Begleiter den langen Einsatz, und beginnt die Gefahr kurz nach dessen Ende, liegt sein Horn in der
  Abklingzeit.
- Preis in Schaden: Bleibt der heilende Begleiter in einer Gefahr ab Kampfbeginn draußen, fehlen die kurzen Einsätze der
  anderen, bis zu 12,6 % Attacke-Wert über den Kampf.

*Warum so:*
- Die Hornwahl ist der einzige Hebel über die Begleiter; Entfesseln oder Borrow bleibt seine Einstellung je Horn, ihr Text
  bindet.
- Sicherheit vor Schaden: Er spielt den Beastmaster meist allein (Crucible, offene Welt); dort heilt ihn meist niemand,
  die heilenden Begleiter sind seine Heilung. Mit einem lebenden Heiler gelten B2 im Augenblick und nicht A636.
- Der Wechsel kostet: Der laufende Begleiter verliert seinen Rest, sein Horn geht 90 s in die Abklingzeit. Deshalb nur aus
  Gefahr, nicht für Schaden.

*Lagen:* Pull ohne Begleiter (alle drei bereit): B3 ordnet alle drei. Ein Rudel bei langem Einsatz: der lange Einsatz
gehört dem Flächenbegleiter, wenn er beim Rufen erkannt ist; ein Wechsel nur für Fläche findet nicht statt. Beim Leveln:
unter 10 ein Horn, unter 20 zwei, keine Wahl bei einem; unter 8 keine Dressur, alle Begleiter gleich; unter 18 kein One
with Nature, also kein Entfesseln und kein Borrow, „sicher" heißt dann nur eine heilende Dressur; unter 22 kein Borrow, ein
Horn darauf entfesselt (B0); unter 30 und 34 setzt ein Ruf die Abklingzeit von Entfesseln und Borrow nicht zurück, und das
Horn wartet auf seine Aktion, höchstens deren 30 s, statt One with Nature verfallen zu lassen: Ginge es ohne Warten,
wenn beide abklingen, verfiele One with Nature; über einen Zyklus der drei Hörner bringt das Warten so bis zu drei
Entfesseln statt eines (Schluss aus dem Code, nicht gemessen). Stufensynchronisation: dieselben Grenzen auf der
synchronisierten Stufe. Option aus: die eingestellte Reihenfolge, B0 gilt. BossModReborn liest die Regel nicht.

*Belegung der Hörner:* Im Kampf wählt RSR unter den drei Begleitern der Hörner; welche drei das sind, entscheidet die
Wahl am meisten. Zwischen den Kämpfen setzt RSR sie nach dem nächsten Kampf: vor einem Rudel Flächen, vor einem Boss
zwei, die heilen oder schützen, mit lebendem Heiler einen (B5, „Belegung der Hörner in der Rotation").

*Preis:* Die Wahl liest nur, was beim Rufen steht. Ändert sich die Zahl der Gegner im langen Einsatz, bleibt der
Begleiter. Kegel und Linie zählt B3 wie einen Kreis um das Ziel (die Stellung des Begleiters ist beim Rufen unbekannt) –
bei verteilten Gegnern zu viele Treffer. Bleibt ein heilender Begleiter in der Gefahr draußen, fehlen in dieser Zeit die
kurzen Einsätze der anderen (Entfesseln, Scheidender Schlag).

*Verworfen:*
- Die Zuordnung im Kampf ändern: Der Server nimmt sie im Kampf nicht an (gemessen, A521; „Belegung der Hörner in der
  Rotation").
- Für Fläche mitten im Einsatz wechseln: kostet den Rest des laufenden und 90 s Horn.
- Eine feste Drei als Schwelle (sein Vorschlag): Die Dressur trifft je Gegner gleich stark; schon ab zwei Gegnern im
  Wirkradius bringt die Flächendressur mehr. Die Drei bleibt als sein Beispiel.
- *B4, Schwächung oder Stärkung zuerst* (Entfesseln, das die Dressur eines anderen trifft oder dich stärkt): gerechnet
  gegen B3 zwischen −8,4 % (Rudel durchgehend) und ±0 %, gegen einen Gegner −3,3 %. Die geänderte Reihenfolge verschiebt den Zyklus der Hörner mehr, als die 20 % auf
  eine Dressur bringen.
- Jeden Begleiter, der heilt oder schützt, in der Gefahr draußen halten: Ein Schutz aus
  Entfesseln läuft nach 48 s ab, und solange er draußen bleibt, kommt kein anderer (Gerechnet).
- Vileskin in der Gefahr: Was ein Block beim Beastmaster abfängt, ist unbelegt; für einen Rückstoß fehlte es dann 90 s.
- Einen Begleiter als Nachfolger zurückhalten, auch den heilenden: B3, „Kein Nachfolger auf Vorrat" (A639).
- Schwächen der Gegner außerhalb des Crucible lernen: keine Datenquelle im Voraus; aus eigenen Treffern je Element erst
  nach Treffern, die die Wahl der Hörner nicht mehr ändern.
- Eine Tabelle der 50 Begleiter im Code: veraltet mit jedem Patch, die Spielblätter haben alles.

*Gegenhypothesen:*
- Kein Gewinn: Bei einem Gegner ändert sich am Schaden nichts; gewonnen wird dort nur in der Gefahr (B2). Bei mehreren
  rechnet das Modell.
- Option falsch: siehe Verworfen.
- Ausgeliefert, und nichts ändert sich – warum? Hat er nur Einzelziel-Begleiter zugeordnet oder keinen heilenden, wählt die
  Regel nichts anderes; findet der Katalog die Pet-Spalte nicht, gilt die eingestellte Reihenfolge. Die Trace-Zeile nennt
  beides. Unter Stufe 8 wirkt nur B0 und die Reihenfolge; unter 18 schützt kein Begleiter, nur die heilende Dressur
  zählt.

**Weben, Ansturm und Abschlüsse** (A486). Seine Frage vom 02.11.2026: ob oGCDs und GCDs richtig gemischt werden, ohne
Zeitverlust, mit Weben; danach die Rotation weiter analysieren und verbessern; dazu, ob WrathCombo Erkenntnisse hat.

*Was das Spiel festlegt* (Action, ActionTransient; xivapi v2, 02.11.2026):
- *GCD* (Abklinggruppe 58, 2,5 s): Smash Axe, Axeblade Bite, Shieldsplitter, Quelling Wave (Zauber), Capture.
- *Instinktäxte und ihre Abschlüsse:* Waffenfertigkeiten in eigener Gruppe 16 (5 s); „Instinctual skills do not share a
  recast timer with any other actions". Jede Axt wird bei 250 TP (ab Stufe 50) zu ihrem Abschluss: Avalanche Axe zu
  Brutal Rage, Mistral Axe zu Hawkish Talons, Spinning Axe zu Risen Fall, Gale Axe zu Calamity; alle vier 1.200.
- *Fähigkeiten:* Dressur (3 s), Scheidender Schlag (10 s), Entfesseln, Borrow, Beast Mode, Shield Charge (drei Ladungen),
  Rally, Rallying Cheer. Die Kampfhörner sind Fähigkeiten mit 1 s Wirkzeit, die einzigen Spieler-Fähigkeiten mit
  Wirkzeit im PvE (Abfrage über alle Aktionen).
- *Ansturm mit Schaden* (`AffectsPosition`, „Rushes forward"): Shield Charge (20 y, 300 um das Ziel), Brutal Rage und
  Hawkish Talons (25 y, 1.200 um das Ziel). Risen Fall ist Brutal Rage ohne Ansturm: gleicher Wert, gleiche Affinität
  (Sunstrider), gleicher Kreis von 6 y um das Ziel, gleiche Reichweite 25 y. Calamity ist der Moonstalker-Abschluss ohne
  Ansturm, aber auf einer Linie von 10 y vor dir statt im Kreis um das Ziel.

*Wie RSR mischt und webt:* Es ordnet nach Abklinggruppe, nicht nach Aktionsart (`IsGeneralGCD`: Gruppe 58). Die Äxte und
Abschlüsse sind also oGCDs und stehen in `AttackAbility`, die Kombo und Quelling Wave in `GeneralGCD`, die übrigen
Fähigkeiten in den Fähigkeitspfaden. Zwischen zwei GCDs gilt die Webregel aller Jobs (Konzept 03,
„Weben, Animationssperre und Latenz“, *Webregel*): Eine Fähigkeit beginnt nur, wenn ihre Sperre samt erwartetem Rest
endet, bevor der GCD frei wird.

*Befunde und was gilt:*
- *W1 – Kampfhorn vor dem GCD.* Ein Horn hat 1 s Wirkzeit. Beginnt es spät im Webfenster, schiebt es den GCD um bis zu
  eine halbe Sekunde auf. *Gilt* (A1261): Das Horn geht trotzdem, sobald es fällig ist; die Grenze für Fähigkeiten mit
  Wirkzeit (Konzept 03, „Weben, Animationssperre und Latenz“, *Webregel*) gilt für die Hörner nicht. *Grund, gemessen*
  (78 Kämpfe auf den Brettern in 26 Mitschnitten bis zum 22.12.2026, 7.742 s): Der Begleiter draußen macht im Mittel 405
  Schaden je Sekunde, die eigenen GCDs 272 – ohne Fähigkeiten und automatische Angriffe, die ein Horn nicht aufschiebt.
  Wartet das Horn bis nach dem GCD, fehlt der Begleiter bis zu 1,6 s länger: rund 650 Schaden gegen höchstens 136 für
  den aufgeschobenen GCD. Es trifft Rufe, die mitten im GCD fällig werden: ein Horn wird bereit, der Begleiter fiel, du
  bleibst nach dem Laufen stehen. Die Ablöse des Zyklus schiebt weiter keinen GCD auf: Ihr Schlag fällt so, dass der Ruf
  in das nächste Fenster passt (B6), und bis dahin kämpft der Begleiter. Unmittelbar vor dem GCD (`AbilityClipWindow`)
  beginnt auch das Horn nicht. *Preis:* bis zu eine halbe Sekunde GCD je spätem Ruf.
- *W2 – Ansturm ohne Abstandsgrenze.* Shield Charge, Brutal Rage und Hawkish Talons gingen auf jeden Abstand bis 20 und
  25 y. Das widerspricht dem Text der Einstellung „Only use damaging gap closers within this distance" (Text der
  Einstellung, bindet). Im Kampf: Steht er für eine Mechanik 15 y vom Boss, trägt ihn Brutal Rage bei 250 TP zurück in
  die Fläche. *Gilt:* in jeder Beastmaster-Rotation über `GapCloserAllowed` wie jeder Gapcloser mit Schaden (Konzept 03,
  „Abstand für Sprungangriffe“: Abstand zum Ziel höchstens die Einstellung, einschließlich, ab Werk 3 y, bei 0,0 y nur
  am Ziel), oder er hat die Aktion selbst gedrückt, Vorwärts-Befehl, Countdown. Dazu der Typ `HostileMovingAttack`, der
  den Landepunkt gegen bekannte Gefahrenflächen prüft. Schildansturm nach eigener Grenze: bis zur Nahkampfreichweite des
  Jobs, unabhängig von der Einstellung, nie weiter (W5).
- *W3 – Abschluss ohne Bewegung zuerst.* Risen Fall vor Brutal Rage: gleicher Wert, kein Schritt. Zwischen Calamity und
  Hawkish Talons der, der mehr Gegner trifft (`AffectedTargets` der Zielwahl), bei Gleichstand Calamity. Die Reihenfolge
  der Affinitäten bleibt (Sunstrider vor Moonstalker); die Universality-Kombo bleibt, wo sie war. Steht er weiter als
  10 y, geht Risen Fall aus 25 y; nur Hawkish Talons wartet dann auf die Grenze aus W2.
- *W4 – Soul Crush unterbricht.* Er bringt 300, beim Unterbrechen 1.000 und 100 TP („Potency increases to 1,000 … upon
  interruption"). *Gilt:* zuerst im Unterbrechungspfad auf einen Wirker, dessen Wirken sich unterbrechen lässt; sonst
  in `AttackAbility` auf das Ziel. *Zurückgehalten* wird er, solange im laufenden Kampf ein Gegner lebt, dessen Art als
  unterbrechbarer Wirker bekannt ist (Konzept 21, K4: gelernt oder von BossModReborn genannt). *Im Kampf:* Der Administrator
  auf Brett 4 beginnt Confound; ging Seelenschmerz kurz davor als Schaden, ist die einzige Unterbrechung auf Abklingzeit, und
  12 s Verwirrung folgen, die meist töten. *Preis:* höchstens 300 je 30 s, nur in diesen Kämpfen. *Zurück in den Schaden* geht er, sobald das Halten
  nichts mehr bringt: Die Seelen-Kinship endet binnen eines GCD, das nächste Borgen ersetzt sie, oder du hast das Unterbrechen
  abgeschaltet. In jedem anderen Kampf geht er
  sofort: Dort nennt keine Quelle eine Unterbrechung, und jede verpasste Abklingzeit kostet 300.
- *W5 – Schildansturm auf ein Rudel vorn* (seine Beobachtung vom 04.11.2026: „schildansturm wird anscheinend nicht als
  aoe genutzt. selbst wenn man in der gegnergruppe steht"; seine Vorgabe vom selben Tag: „ansturm unter 3y nutzen, auf
  den gegner in der mitte der gruppe, so dass großmöglichster schaden auf die höchste gegnerzahl gewirkt werden kann";
  A524, A525). Schildansturm (Action 44893, ab Stufe 24, 60 s, ab Stufe 36 drei Ladungen) trifft das Ziel und jeden
  Gegner bis 6 y darum mit 300. *Gilt:*
  - Trifft er mehr als einen Gegner, kommt er nach den TP-Aktionen und vor Entfesseln, Borrow und Scheidendem Schlag; auf
    einen Gegner bleibt er zuletzt. Die TP gehen vor, weil ein Herz nur 7 s steht („Rang unter den übrigen Aktionen“).
  - *Eine Ladung bleibt für den Weg.* Von mehreren Ladungen geht die letzte nicht als Schaden, damit der Ansturm zum
    nächsten Rudel bereitsteht, sobald dieses liegt; der Beastmaster zieht allein von Rudel zu Rudel. Alle Ladungen gehen,
    wo bis zum Ende des Kampfes kein Weg folgt: im Crucible und solange ein Boss nach Rang kämpft (`BossInCombat`).
    Unter Stufe 36 gibt es nur eine Ladung; sie geht wie bisher.
  - *Zwei Vorgaben, beide erfüllt:* „ansturm unter 3y nutzen“ (04.11.2026) verlangt den Schaden auf das Rudel, die
    Vorgabe zu Anstürmen der Tanks (20.11.2026, Konzept 02, „Ansturm der Tanks im Kampf“) die Ladung für den Weg.
    Dass jede Ladung ins Rudel geht, verlangt keine von beiden. Von Hand, per Vorwärts-Befehl und im Countdown geht jede
    Ladung.
  - *Optionen:* (0) jede Ladung als Schaden: Schon im ersten Rudel können alle drei gehen, dann fehlt sie bis zu 60 s für den Weg.
    (A) als Schaden nur hinter einer Option, ab Werk aus, wie bei den vier Tanks: Dem Rudel fehlen je Minute 300 auf jeden
    Gegner; die Tanks verlieren dabei Schaden auf ein einzelnes Ziel, der Beastmaster eine seiner Flächen. (B) nur die Ladung,
    die sonst verfiele: Gleicher Schaden je Minute, solange immer ein Rudel steht; läuft er, während alle drei voll sind,
    verfällt Ladezeit. (C) gebaut: eine behalten; bis zu zwei stehen für das Rudel bereit, und auf dem Weg lädt er weiter.
  - *Preis:* einmal je Reihe von Rudeln ein Einsatz (300 je Gegner), denn die übrigen Ladungen laden im selben Takt nach.
    Nutzt er die gehaltene für den Weg und landet im Rudel, trifft sie dort ebenso mit 300; dann kostet sie nichts.
  - *Ein einzelner Gegner ohne Begleiter draußen* bekommt nur die Ladung, die sonst verfiele: Der Ansturm geht erst, wenn
    alle Ladungen bis zum Ende des laufenden GCD wieder voll wären, oder wenn der Kampf endet, bevor die gehaltenen
    gingen (`CanUse` ohne `usedUp`; Upstream 8f258dbc5).
  - *Falsifikation:* (1) *Kein Defekt:* Drei Ladungen reichen für den Weg auch so – nicht, wenn schon das erste
    Rudel alle drei nimmt und die nächste 60 s braucht. (2) *Option falsch:* Er nutzt den Ansturm nie für den Weg –
    dann kostet die Regel den einen Einsatz, mehr nicht. (3) *Ausgeliefert, und nichts ändert sich?* Im Crucible und am
    Boss mit Absicht; sonst nennt die Haltezeile die gehaltene Ladung.
  - Nur auf Gegner bis zur Nahkampfreichweite des Jobs (3 y, `DataCenter.JobRange`), unabhängig von der Einstellung aus
    W2 (seine Entscheidung B vom 04.11.2026: „schildansturm entscheidung b"; A529): Steht sie tiefer, etwa auf 0 y,
    springt der Schildansturm dennoch bis 3 y; steht sie höher, nie weiter als 3 y. Alle anderen Anstürme halten die
    Einstellung. Drückt er ihn selbst, per Vorwärts-Befehl oder im Countdown, gilt keine Grenze. Unter den Gegnern bis
    3 y nimmt RSR den, dessen 6 y die meisten Gegner erreichen: die Mitte der Gruppe. Bei Gleichstand ordnet die Zielart
    (ohne Tank und Heiler: wenigste LP, Konzept 03, „Zielart ohne Tank und Heiler“). Der Landepunkt wird gegen bekannte Gefahrenflächen geprüft
    (BossModReborn), bei 0 y nicht.
  - Die Einengung der Sprungziele auf die zentrale Grenze (Konzept 03, „Abstand für Sprungangriffe“) gilt für ihn nicht:
    Auch mit der Einstellung 0 y wählt er unter allen bis 3 y (A1340).
  - *Warum nicht zuletzt:* Hinter Entfesseln, Borgen und Scheidendem Schlag bliebe ihm in einem Rudelkampf von 5 bis 15 s
    kaum ein Platz (Schluss aus dem Code).
  - *Entscheidung B* (04.11.2026, A529): Seine Einstellung steht auf 0,0 y, seine Vorgabe verlangt den Ansturm bis 3 y;
    der Schildansturm folgt deshalb der eigenen Grenze („Gilt“ unter W5), alle anderen Anstürme der Einstellung.
    Verworfen (A): die Einstellung auf 3 y – sie gäbe jeden Ansturm aller Jobs bis 3 y frei. Anlass: Am 04.11.2026 lag
    er im Südwald 23 s bereit, mit mehr als einem Gegner in 3 y, und kam nicht (Build 3ec6f295b); einige Anstürme
    drückte er selbst („ich habe die fähigkeiten zwischendurch manuell ausgelöst, da sie nicht kamen"). In 79 der 1.051
    Haltezeilen des Nachmittags stand der nächste Gegner bei 0,0 y (Build 59065ea56, A528).
  - *Preis von B:* Der Schildansturm kann ihn bis zu 3 y ins Rudel ziehen, auch aus einer Stelle, an die er vor einer
    Fläche ausgewichen ist, wenn BossModReborn die Fläche nicht kennt.
  - *Haltezeile:* Liegt er bereit, mit mehr als einem Gegner in Reichweite, und kommt nicht, schreibt RSR einmal je
    Kampf und Art des Grundes (nicht je Wortlaut, weil der den Abstand nennt, der sich jeden Frame ändert; A528), woran es
    liegt – ausgeschaltet, AoE-Einstellung, die gehaltene Ladung, kein erlaubtes Ziel (mit Abstand zum nächsten
    Gegner, Nahkampfreichweite, Abstandseinstellung und „Don't pull new enemies with AoE"), oder das Ziel erreicht nur einen Gegner.
  - *Preis:* Entfesseln, Borgen oder Scheidender Schlag kommen dann einen Platz später; die 60 s des Ansturms laufen
    früher an. Steht er weiter als 3 y vom nächsten Gegner, kommt der Ansturm nicht, auch nicht als Einzelziel innerhalb
    der Abstandseinstellung.
- *Bestienkönnen nach Borgen* (seine Beobachtung vom 04.11.2026: „das jeweilige bestienkönnen habe ich auch nicht
  gesehen"; A524). Borgen gibt die Kinship der Familie des Begleiters; Bestienkönnen wird dann zur Aktion dieser Familie
  (Familie aus XBMPet, im Spiel Addon 17741–17748; deutsche Namen xivapi Action language=de):
  - *Biesthaut* (Beastkin, etwa Opo-Opo, Büffel; −25 % physischer Schaden, +5 % kritisch, 30 s; Konzept 21, Z63; A1232): sobald du
    Schaden einstecken musst – ein Gegner greift dich an, ein Treffer auf dich ist angekündigt oder ein Flächentreffer
    erreicht dich. Kommt keiner, geht sie für die kritische Trefferquote, sobald du zuschlagen kannst (Konzept 03,
    „Zuschlagen können“) und entweder die Kinship nur noch so lange steht, wie Biesthaut wirkt, oder das nächste Borgen
    ansteht, das sie ersetzt.
    - *Gemessen (27 Einsätze in 18 Mitschnitten, 22.12.2026):* Sofort gedrückt deckte sie 3.450 LP Schaden; vom ersten
      Treffer an gerechnet wären es 5.213 gewesen, die Hälfte mehr. Die Kinship steht nach dem Abtreten des Begleiters
      noch 90 s, Biesthaut nur 30 s; wer sofort drückt, verbraucht sie oft, während der Begleiter die Gegner hält.
    - *Optionen:* (0) sofort: der Schutz läuft, während niemand dich angreift. (A) nur gegen angekündigte Treffer: Der
      größte Teil deines Schadens sind Auto-Angriffe ohne Ankündigung. (B) gebaut.
    - *Preis:* Die Abklingzeit des Bestienkönnens (90 s) beginnt später; steht das nächste Borgen vorher an, kommt das
      Können des nächsten Begleiters entsprechend später. *Falsifikation:* (1) *Kein Defekt:* widerlegt durch die
      Messung. (2) *Option falsch:* Der erste Treffer landet ohne Biesthaut, wenn der Gegner dich im selben Augenblick
      zum Ziel nimmt; Preis: ein Auto-Angriff. (3) *Ausgeliefert, und nichts ändert sich?* Wo dich beim Borgen schon ein
      Gegner angreift, geht sie wie zuvor sofort.
  - *Saatsäher* (Seedkin, etwa Fliegenfalle; Gegner −10 % Schaden, Gift): sobald Borgen ihn freigibt, weil das Gift ab
    dem ersten Augenblick Schaden macht, auch gegen einen einzelnen Gegner. Er ersetzt keine andere Aktion, kostet keinen
    GCD, und −10 % Schaden über 60 s wiegen gegen einen Boss allein am meisten; die allgemeine Mindestzahl von drei Gegnern
    (Konzept 03, „C3 · AoE-vs-ST-Verzweigung“) gilt einem Flächenangriff, der einen Einzelzielangriff ersetzt, und hielte
    ihn in jedem Kampf gegen einen Boss zurück. Er trifft nur, wer in 6 y um dich steht, und liegt 60 von 90 s: Solange ein
    Gegner, der kämpft, noch außerhalb ist, wartet er, bis einer der Gegner einen GCD lang im Kreis geblieben ist
    (`DamageAreaSettled`) – bei einem heranlaufenden Rudel sind die übrigen dann da, und ein Fernkämpfer, der nie kommt, hält
    ihn nicht auf. Endet die Kinship binnen eines GCD oder ersetzt sie das nächste Borgen, geht er sofort. *Preis:* Der
    Erste eines Rudels schlägt höchstens einen GCD länger ungemindert zu; ohne das Warten blieben die übrigen bis zu 90 s
    ungemindert. Gemessen mit ihr (43 Mitschnitte bis 31.12.2026): 21 Einsätze, keiner auf
    einen Gegner allein, drei auf zwei.
  - Beide gehen vor Schildansturm und Seelenschmerz; ist kein Begleiter draußen, geht der Ruf des nächsten Horns vor
    („Vorrang des Rufs“ unter B6, dort auch, was in der Gefahr vor ihm geht). B2 und
    B5 zählen einen Seedkin auf einem Borgen-Horn als Schutz (A524).
  - *Schuppenpanzer* (Scalekin, etwa Raptor): nach B2.
  - *Seelenschmerz* (Soulkin): nach W4.
  - *Gezieferpanzer* (Vilekin, etwa Vespula) nur gegen einen Rückstoß, *Läuternde Asche* (Ashkin) nur zum Reinigen.
    *Wolkenstreich* (Cloudkin, etwa Fledermaus) drückt RSR nie („Die 50 Begleiter“, Borrow nach Familie).
  - *Brechende Welle* (Wavekin, etwa Pugil; Status Innerer Wogling, 4606; A558): zuerst gegen ein Ziel mit einer
    Stärkung, die sie entfernt (+50 TP; welche das sind, sagt das Statusblatt: Konzept 03, „Vorteile bannen: welche das Spiel entfernen lässt“). Als Schaden: Sie ist ein
    sofortiger Zauber mit 350 Potenz, +10 TP und 30 Yalm Reichweite und erhält die Kombo (Blatt `Action` 44900,
    `PreservesCombo`); die Axtkombo (Smash Axe, Axeblade Bite, Shieldsplitter) hat Nahkampfreichweite und bringt ab
    Stufe 38 160, 500 und 600 Potenz in drei GCDs, im Mittel 420 und etwa 9 TP je GCD (Wirktexte und Blatt `Action`
    44879, 44883, 44885, 44900, 05.11.2026). Eine eingeschobene Welle verschiebt die Kombo um einen GCD, am Kampfende
    fehlt einer; im Nahkampf kostet sie deshalb etwa 70 Potenz. Ohne Stärkung zum Entfernen gehört sie deshalb nur
    dorthin, wo kein Glied der Axtkombo das Ziel erreicht – er steht außerhalb der Nahkampfreichweite; dafür steht eine
    zweite Zeile hinter der Axtkombo (Upstream 2fe925f41). Sie greift nur dort (am Code bestimmt 19.12.2026): Smash Axe
    beginnt die Kombo ohne Vorbedingung, die Zeile hinter der Axtkombo erreicht RSR also nur, wenn kein Glied der
    Axtkombo einen Gegner in Nahkampfreichweite findet oder er die Axtkombo abgeschaltet hat. Im Brett kommt sie
    zusätzlich vor der Axtkombo, wenn das Ziel wasserschwach ist und ihre Potenz mal eins plus dem gemessenen
    Schwächezuschlag (Konzept 21, K1) den Kombo-Schnitt übertrifft, dieser mit dem Zuschlag gerechnet, wo ein Glied der
    Axtkombo die Schwäche trifft; alle Zahlen aus den Wirktexten. Eine Zeile je Kampf nennt beide Werte. *Gegenthese:*
    Die TP-Gewinne unterscheiden sich (10 gegen etwa 9 je GCD) und bleiben außer Betracht; vor der ersten Messung des
    Zuschlags gilt die Regel nicht.
  - Borgen kommt höchstens einmal je Ruf seines Horns, und das Horn mit Borgen ist ab Werk das dritte. In kurzen
    Kämpfen kommt es oft gar nicht an die Reihe; sein Bestienkönnen dann auch nicht.
- *Kampfzeile* (A524): Am Ende jedes Kampfes schreibt RSR, wie oft Schildansturm, Borgen und jedes Bestienkönnen kamen –
  von RSR oder von ihm, gezählt an den Wirkungen – und wie lange Schildansturm bei mehr als einem Gegner in Reichweite
  bereit lag, ohne zu kommen; die für den Weg gehaltene Ladung zählt nicht als bereit. Sie zählt die Aufzeichnung der Aktionen nach ihrer Zeit (A525).

*Was WrathCombo hat* (PunishXIV/WrathCombo d9c63e468 vom 27.10.2026, BST-Dateien zuletzt am 28.09.2026 geändert;
Werkzeugquelle, nur gelesen):
- Abschlüsse nur Risen Fall und Calamity, Brutal Rage und Hawkish Talons nie; Shield Charge nur in Nahkampfreichweite.
  Stützt W2 und W3 unabhängig.
- Die Affinität jeder Dressur als Tabelle von 50 Aktionen; daraus Dressur und Axt im Uhrzeigersinn in beide Richtungen
  (Dressur zuerst oder als zweite). RSR liest die Affinität aus dem Tooltip („Instinctual Affinity: Eldritch"), wählt die
  Axt danach („Kompass: Dressur und Axt im Uhrzeigersinn“) und rechnet sie in den Plan der TP ein.
- Anfreunden: ein Ziel als Begleiter erkannt über `BNpcBase` und Modell, freigeschaltet über
  `XBMManager.IsPetUnlocked`, laufender Versuch am Status „Interest Captured" (4626). Umgesetzt in A1 („Was gilt beim
  Anfreunden"); WrathComboʼs Weg über `Pet.AllowedPetMirage` heißt in der gebauten Lumina `Pet.Unknown8`.
- Entfesseln nicht für Vespula (Final Sting), ein Burst aus Dressur, Axt, Rally und Rallying Cheer, eine Ladung Shield
  Charge zurückgehalten: ohne Begründung in der Quelle. Die Ladung hält RSR aus eigenem Grund zurück, für den Weg zum
  nächsten Rudel (W5); das Übrige ist nicht übernommen.

*Gegenhypothesen:* W1 steht unter „Optionen und Abwägung“. W2 falsch, weil der Ansturm Schaden bringt? Den Wert hat Risen
Fall ohne Ansturm; nur Hawkish Talons über 10 y wartet. Ausgeliefert, und nichts ändert sich? Steht er im Nahkampf, ändert
W2 nichts; die Wahl von W3 schreibt keine Zeile, sie ist ohne Bewegung gleichwertig.

*Optionen und Abwägung im Kampf je Befund:*
- *W1:* (0) Die Grenze für Fähigkeiten mit Wirkzeit gilt auch für Hörner, außer in der Gefahr: kein aufgeschobener GCD,
  aber der Begleiter fehlt bei späten Rufen bis zu 1,6 s länger. (A) Gebaut: Das Horn darf immer in den GCD laufen. (B) Die
  Grenze je Begleiter nach dessen gemessenem Schaden: Der Unterschied zwischen beiden Seiten ist rund fünffach, eine
  Wahl je Begleiter änderte nichts. *Abwägung:* (A) gewinnt bis zu rund 510 Schaden je spätem Ruf außerhalb der Ablöse.
  *Falsifikation:* (1) *Kein Defekt:* widerlegt an der Messung. (2) *Option falsch,* weil der Begleiter draußen auch
  einmalige Aktionen (Entfesseln) enthält, die nur einmal je Einsatz kommen? Früher gerufen, beginnt auch seine
  Erholung früher, der ganze Zyklus rückt vor; und selbst der halbe Wert überwiegt noch. (3) *Ausgeliefert, und nichts
  ändert sich?* Wo jedes Horn am Beginn des Fensters fällig wird.
- *W2:* (0) Nullvariante: Ansturm auf jeden Abstand bis 20 und 25 y – er widerspricht dem Text der Einstellung, der
  bindet; keine Wahl. (A) Gebaut. Stärke: kein Ansturm aus einer Stelle, an die er ausgewichen ist. Schwäche: Hawkish
  Talons wartet über 10 y. Chance: Risen Fall bringt denselben Wert ohne Ansturm. Bedrohung: Der Landepunkt wird nur
  gegen bekannte Gefahrenflächen geprüft. Es überwiegt (A). *Falsifikation:* (1) *Kein Defekt:* widerlegt am Text der
  Einstellung. (2) und (3) unter „Gegenhypothesen“. *Messweg:* Abstand zwischen Spieler und Ziel aus den
  Positionsfeldern jeder Zeile 21 eines Ansturms gegen die Einstellung; ob er ihn selbst gedrückt hat, trennt der
  Mitschnitt nicht.
- *W3:* (0) Nullvariante: der Abschluss mit Ansturm gleichrangig – er bewegt ihn ohne Mehrwert. (A) Gebaut. (B) Nur nach
  der Zahl der Ziele, ohne Vorrang ohne Bewegung: bei Gleichstand der Ansturm möglich. Stärke von (A): gleicher Wert,
  kein Schritt. Schwäche: keine; Calamity trifft eine Linie vor dir statt eines Kreises um das Ziel und wird nach
  getroffenen Gegnern gewählt. Bedrohung: keine. Es überwiegt (A). *Falsifikation:* (1) *Kein Defekt:* widerlegt –
  Brutal Rage und Hawkish Talons tragen „Rushes forward“. (2) *Option falsch:* widerlegt, der Wert ist gleich. (3) unter
  „Gegenhypothesen“.
- *W4:* (0) Nullvariante: Soul Crush nur als Schaden auf das Ziel – 300 statt 1.000, kein Unterbrechen. (A) Gebaut:
  zuerst auf einen unterbrechbaren Wirker, sonst als Schaden, außer in einem Kampf mit einem bekannten unterbrechbaren Wirker,
  solange er lebt. (B) In jedem Kampf für eine Unterbrechung zurückhalten: Jede verpasste Abklingzeit kostet 300, auch wo nie
  eine kommt. (C) Nie zurückhalten: Ein Wirken kurz nach dem Einsatz findet ihn auf Abklingzeit, auch das bekannte tödliche.
  Stärke von (A): 1.000 und 100 TP mit Unterbrechen, und die bekannte Gefahr findet ihn bereit. Schwäche: Der erste Kampf
  gegen eine unbekannte Art lernt nur. Chance: Inhalte mit vielen unterbrechbaren Wirkern. Bedrohung: ein unterbrechbares
  Wirken, das weder gelernt noch genannt ist. Es überwiegt (A). *Falsifikation:* (1) *Kein Defekt:* widerlegt – der Wirktext nennt 1.000 beim Unterbrechen.
  (2) *Option falsch:* die Bedrohung; ob (B) in einem Inhalt ohne bekannten Wirker mehr bringt, ist unbelegt. (3) *Ausgeliefert, und nichts ändert sich?* Vor der Stufe von Soul Crush und ohne
  unterbrechbare Wirker.

**Kompass: Dressur und Axt im Uhrzeigersinn** (A487).

*Was gilt:* Wann eine Axt geht, entscheidet „Die Rotation als Ganzes: Wohin die TP gehen“. Welche der vier geht,
entscheidet der Kompass (`BST_Reborn.CompassAxe`):
- Steht ein Herz, die Axt, die ihm im Uhrzeigersinn folgt (ihre Bedingung ist dieses Herz). Sie schließt absichtlich.
- Steht keines, die Axt vor der Affinität der Dressur, damit die Dressur danach absichtlich schließt: vor Eldritch
  Mistral, vor Volant Spinning, vor Rampant Gale, vor Durant Avalanche.
- Fehlt diese Axt (Stufe), oder ist die Affinität unbekannt (kein Katalog), die feste Reihenfolge Gale, Spinning,
  Mistral, Avalanche.
- Kosten wie in fester Reihenfolge: eine Axt, dieselben TP, dieselbe Abklingzeit; nur welche der vier.

*Grund:* Mechanik unter „Was der Beastmaster hat“, *Kombos*. In der festen Reihenfolge Gale, Spinning, Mistral,
Avalanche schlösse die Dressur nur zufällig absichtlich: nach Gale nur mit einem Rampant-Begleiter, und Gale selbst nur
nach einem Eldritch-Herz. Die Dressur trägt die Affinität ihres Begleiters, im Tooltip „Instinctual Affinity" (Digest:
Eldritch). Die Faktoren der Werkzeugquelle und die gemessenen Werte stehen unter
„Ketten: Rally und Rallying Cheer tragen die Kette weiter“.

*Gerechnet* (`bst_compass_model.py`, erschöpfend über jedes Herz und jede Affinität, jede Stufe der Äxte): Die Regel
bringt in jedem Fall mindestens so viele absichtliche Glieder wie die feste Reihenfolge, in 12 von 20 Fällen mindestens
eines mehr (ohne Herz und Gale als Starter waren es nur bei einem Rampant-Begleiter zwei). Nichts wird schlechter, auch
nicht mit fehlenden Äxten.

*Verworfen:*
- Die Dressur zurückhalten, bis sie absichtlich schließt: Die Kette bricht nach 7 s. Absichtlich statt
  instinktiv bringt nach der Werkzeugquelle 1,5 statt 1,2, also ein Viertel mehr auf diese eine Kombo; wartet die Dressur
  länger, als das Herz steht, verliert sie dafür ihren Kettenplatz (Faktor bis 3,0) *[Schätzung, ab der dritten Kombo Faktoren des Wikis]*.
- Eine Tabelle der 50 Affinitäten (WrathCombo): Der Tooltip hat sie.

*Gegenhypothesen:* Kein Gewinn, weil der Unterschied klein ist? Gemessen ist absichtlich 1,5 statt instinktiv 1,2, ein
Viertel mehr Zusatzschaden; die Regel kostet nichts und verliert nirgends. Option falsch? Eine feste
Reihenfolge, die immer mit Gale beginnt, wäre nur bei Rampant-Begleitern gleich gut, sonst schlechter (im Modell in 12
von 20 Fällen mindestens ein absichtliches Glied weniger). Ausgeliefert, und nichts ändert sich? Mit einem
Rampant-Begleiter ist Gale auch in fester Reihenfolge die richtige Axt; ohne Katalog gilt die feste Reihenfolge.

**Ketten: Rally und Rallying Cheer tragen die Kette weiter** (A886, A1533). Das Gesetz der Kombos, auf dem
„Die Rotation als Ganzes: Wohin die TP gehen“ rechnet.

*Was gilt:* Zusatzschaden einer Kombo = Kombofaktor · Kettenfaktor · Schaden der Fertigkeit, die sie schließt, auf dem
Ziel allein.
- Kombofaktor: instinktiv 1,2, absichtlich 1,5, Universality 2,0.
- Kettenfaktor nach dem Platz in der Kette: 1,0, 1,5, 2,0, 2,5 und ab dem fünften 3,0. Gemessen sind die ersten beiden
  Plätze; die übrigen nennt nur das Community-Wiki („Beastmaster“, abgerufen 18.11.2026).
- *Gemessen* (zehn Mitschnitte des Beastmasters, 02. bis 21.12.2026; 426 von 427 Kombos mit Schaden auf drei Stellen):
  1,2, 1,5 und 2,0, als zweite Kombo der Kette 1,8, 2,25 und 3,0, samt dem kritischen oder direkten Treffer der
  schließenden Fertigkeit. Eine Kombo hat also keinen eigenen festen Wert: Sie ist so stark wie ihr Abschluss.
- *Universality beendet die Kette:* Sie nimmt Sunstrider oder Moonstalker weg und hinterlässt kein Herz; die nächste
  Fertigkeit eröffnet eine neue Kette. Gemessen an allen vier Universality-Kombos in 43 Mitschnitten (bis 31.12.2026): Mit
  ihr endete Moonstalker, kein Herz kam nach, und die nächste Kombo folgte frühestens nach mehr als 15 s. Ebenso nennt es das
  Community-Wiki („Ends combo“). Was danach an TP steht, zählt RSR deshalb nicht als Folgekombo.
- *Auffüller:* Rally und Rallying Cheer geben TP, während ein Herz steht; die Fertigkeit, die sie freigeben, schließt
  die nächste Kombo der Kette. Wie viele TP sie geben, liest RSR je Aktion aus dem Wirktext der laufenden Fassung
  (`ActionTooltip`, `RestoredByStacks`).
- *Für die Heilung ohne Kette:* In der Gefahr geht Rallying Cheer auch außerhalb einer Kette, wenn es die Dressur eines
  heilenden Begleiters freigibt (B2, „Heilung und Schutz vor Schaden und TP“).

*Folge für die Reihenfolge:* Von zwei Fertigkeiten, die eine Kombo bilden, eröffnet die schwächere, und die stärkere
schließt. Beispiel mit 100 eigenen TP (Axt 400) und 200 Begleiter-TP (Dressur rund 1.000): Axt, dann Dressur bringt
400 + 1.000 + 1,5 · 1.000 = 2.900; Dressur, dann Axt 1.000 + 400 + 1,5 · 400 = 2.000 *[Schätzung: Dressur zwischen 500
und 1.250 linear]*. Ohne diese Ordnung schloss in 74 % der gemessenen Paare die schwächere.

**Die Rotation als Ganzes: Wohin die TP gehen** (A1533; seine Vorgabe vom 18.11.2026: „aufbau einer richtigen
umfassenden schadensrotation so wie bei anderen jobs“).

*Was gilt* (`BeastmasterTPPlan`, `BST_Reborn.SpendTP`): In jedem Webeplatz spielt RSR zwei Spielweisen mit den TP, die
jetzt stehen, nach dem Gesetz der Kombos bis zum Ende ihrer Kette durch und nimmt den ersten Schritt der besseren. Ein
Schritt ist Axt, Abschluss, Dressur, Rally, Rallying Cheer oder Warten.
- *Für die Kombo von jetzt:* Die schwächere Fertigkeit eröffnet, sobald beide Seiten 100 TP haben, die stärkere
  schließt; fehlen einer Seite danach die TP, trägt ein Auffüller die Kette weiter. Steht deine Leiste ab Stufe 50 bei
  250, geht der Abschluss.
- *Für die Auffüller:* Es schließt die Seite, der noch Stapel fehlen; eine volle Seite füllt auf, sobald nichts davon
  verfällt, Rally ab Stufe 50 erst unter Sunstrider oder Moonstalker, damit der Abschluss Universality schließt.
- *Eine volle Leiste wartet nie:* Gäbe die Rechnung Warten, geht mit 250 eigenen TP die Axt, mit 250 Begleiter-TP die
  Dressur. Was darüber hereinkommt, verfiele.
- *Ohne Begleiter:* Axt oder Abschluss, sobald die TP reichen, Rally, wo nichts verfällt. Kommt gerade kein Begleiter,
  steht aber ein anderes Horn bereit, zählt er als unterwegs, und die Axt wartet auf ihn.
- *Nach der Dressur* wartet jede TP-Aktion, bis ihr Herz da ist, höchstens einen GCD: Das Herz kommt erst mit ihrem
  Treffer, und eine Axt davor schlösse keine Kombo oder nähme der Dressur ihren Platz. Gemessen (517 Dressuren, 27
  Mitschnitte bis 22.12.2026): 1,25 s nach dem Druck im Median, 2,2 s in 90 % der Fälle.
- *Geht der Schritt nicht* – du stehst außer Reichweite, oder der Begleiter ist verhindert –, wartet RSR einen GCD und
  nimmt dann die andere Seite. Eine Kombo Verzug kostet weniger als eine volle Leiste.
- *Was die Rechnung nicht fragt,* weil es im Modell höchstens ein bis zwei Prozent der TP-Potenz ändert: die Restzeit des
  Kampfes, den TP-Gewinn je Sekunde, die Zahl der Gegner um das Ziel und wie viel mehr Schaden ein Begleiter je Potenz
  macht (gemessen rund 1,36- bis 1,4-mal so viel).
- *Rang unter den übrigen Aktionen:* Die TP gehen zuerst, dann Schildansturm auf ein Rudel, Entfesseln, Borrow und
  Scheidender Schlag. Ein Herz steht 7 s; die übrigen verlieren als Schaden durch einen Webeplatz Verzug nichts. *Ausnahme:*
  In der Gefahr und am Pull nach C1 geht ein Entfesseln oder Bestienkönnen, das schützt oder die Angreifer aufhält, vor allen
  TP-Aktionen. Kämen erst Axt, Dressur und das Warten auf das Herz, fiele die Betäubung ein bis zwei GCDs später, und das Rudel
  schlüge so lange zu. Zuerst geht, was die Angreifer aufhält oder dich heilt, dann Biesthaut und Saatsäher. Am Pull ohne
  Gefahr zieht nur das Aufhalten vor; −20 % Verwundbarkeit verliert durch einen GCD Verzug kaum etwas.

*Keine Option:* Das Gesetz ist gemessen, und die Rechnung enthält beide früheren Entscheidungen – wann die Auffüller
warten und wann ein Abschluss lohnt – als Ergebnis. Ein Schalter könnte nur die schlechtere Seite wählen.

*Gerechnet* (`.github/tools/tpplan`; es übersetzt die Datei des Plugins selbst; je Stufe Kämpfe von 35 bis 300 s, ein
Fünftel der Webeplätze anderweitig belegt), Potenz aus TP gegen die Regel „Äxte ab 100 TP, Auffüller nur für die Kette“
bei einem, zwei und drei Gegnern:

| Stufe | 1 Gegner | 2 | 3 | Einzelkämpfe, die schlechter ausgehen |
|---|---|---|---|---|
| 16 | +25 % | +22 % | +19 % | 2 bis 3 % |
| 30 | +6 % | +6 % | +5 % | 9 bis 11 % |
| 45 | +25 % | +26 % | +26 % | 6 bis 7 % |
| 50 | +30 % | +20 % | +12 % | 4, 20 und 32 % |

*Kurze Kämpfe* (dasselbe Werkzeug, je zwölf Rudelkämpfe hintereinander mit 7 s Pause; außerhalb des Crucible dauert seiner im
Median 11 s): Bleiben die TP über die Pausen stehen, bringt die Rechnung bei 6, 11, 20 und 35 s auf Stufe 16 +12 bis +18 %,
auf 30 −3 bis +2 %, auf 45 −2 bis +24 %, auf 50 +7 bis +17 %. Verfielen sie jedes Mal, käme unter 35 s keine der beiden Regeln
auf 100 TP, und bei 35 s sind es ±0 bis +9 %. Das Warten auf die andere Seite kostet auch dort nichts, weil der nächste Kampf
ausgibt, was dieser übrig lässt; eine Ausnahme nach der Fallzeit braucht es nicht.

*Gewicht:* Äxte, Dressuren, Abschlüsse und Kombos machten 17,6 % des Schadens von Beastmaster und Begleiter aus (27
Mitschnitte bis 22.12.2026, nur Abschnitte als Beastmaster, Stufe 50). Auf Stufe 50 sind +12 bis +30 % davon 2 bis 5 %
des Gesamtschadens *[Schätzung]*.

*Mechanik:* „Was der Beastmaster hat“ (TP der GCD-Kombo, Äxte, Dressur, Abschlüsse, Kombos, Rally und Rallying Cheer).
- *Abschluss:* 1.200 auf jeden Gegner im Kreis um das Ziel, dazu die Kombo mit 1.200 als schließendem Schaden – nach
  einer Dressur 1,5-mal, nach einem fertigen Paar als Universality auf Platz 2 dreimal.
- *TP zwischen zwei Kämpfen* (27 Mitschnitte bis 22.12.2026): Nach einem Gebietswechsel – im Crucible jeder Kampf –
  beginnen sie bei 0 (36 von 36 ersten Äxten kamen erst nach mindestens 112 im Kampf gewonnenen TP). Im selben Gebiet
  bleiben sie mindestens teilweise stehen (17 von 195 ersten Äxten sind nur mit einem Rest erklärbar).

*Verworfen:*
- *Fester Wert je Kombo* (etwa 715 bis 920 Potenz) für die Wahl zwischen Axt und Abschluss: widerlegt durch das
  Gesetz; der Wert folgt dem Abschluss der Kombo.
- *Auf Rudeln für den Abschluss sparen:* Mit Halten verlor das Modell auch bei drei Gegnern gegen die Rechnung ohne
  Halten. Die gesparten TP fehlen als Kombos, und Rally bringt den Abschluss ohnehin.
- *Suche über alle Schrittfolgen:* Gegen einen Gegner ohne Störung besser, bei verlorenen Webeplätzen und ungenauen
  Werten nur 4 bis 7 % über der alten Regel; dazu ein Vielfaches an Rechenzeit.
- *Mit Restzeit und TP-Gewinn rechnen:* Je nach Stufe zwischen 2 % besser und 2 % schlechter als ohne sie.
- *Nur eine der beiden Spielweisen:* Die Paare allein verlieren auf Stufe 30 rund 6 % gegen die alte Regel, die
  Stapel allein sind sie.
- *Dressur vor einem Abschluss bei voller Leiste ohne Herz:* im Modell gleich; das Warten kostet, was die Kombo bringt.
- *Daedalus' feste Folge der Stufe 50* (Begleiter, du, Rallying Cheer, Begleiter, Rally, Abschluss): ein Fall der
  Rechnung, wenn Stapel und TP dafür stehen.

*SWOT:*
- Stärke: Die stärkere Fertigkeit schließt; ab Stufe 45 stehen auch mehr Kombos auf dem zweiten Platz der Kette (im
  Modell auf Stufe 50 rund 1,8-mal so viele).
- Schwäche: Ein Paar beginnt erst, wenn beide Seiten 100 TP haben. Fällt der letzte Gegner davor, bleiben bis zu 100 TP
  für den nächsten stehen; mit dem Gebietswechsel verfallen sie. Beides steckt in der Rechnung.
- Chance: Begleiter mit Dressuren von 450 bis 1.500 schließen noch stärker.
- Bedrohung: Bewegung und Mechanik nehmen Webeplätze. Das Modell nimmt ein Fünftel an *[Schätzung]*; dazu der Rückfall
  auf die andere Seite.

*Falsifikation:*
1. Kein Defekt, weil RSR schon Kombos schließt? In 381 von 426 gemessenen Kombos schloss die Axt, in 74 % der Paare die
   schwächere Fertigkeit.
2. Option falsch, weil das Modell die alte Regel zu schlecht spielt? Es setzt auf Stufe 50 je 90 s 1,8 Dressuren, 1,8
   Äxte und 0,34 Abschlüsse; gemessen sind 2,5, 2,1 und 0,25. Dressuren hat das Modell weniger als das Spiel, für beide
   Regeln gleich. Widerlegt wäre die Regel, wenn der Unterschied an der Zahl der Dressuren hinge; er kommt aus der
   Reihenfolge und besteht schon auf Stufe 16 ohne Auffüller.
3. Ausgeliefert, und nichts ändert sich? Wenn eine Seite nie 100 TP erreicht, während die andere wartet. Die Spur zeigt
   jeden Schritt („bst tp: …“ mit TP, Herz und Kettenplatz); Vorhersagen `bst-tp-second-combo` und
   `bst-tp-familiar-closes`.


**Crucible of the Unbroken:** eigenes Konzept `21-crucible.md` – Bretter, Kämpfe, Strategien K1 bis K17 und ihre
Stufen. Es baut auf den Regeln dieses Abschnitts auf (Hörner nach Lage B0 bis B5, R1, Zielart, Snarl und Challenge).

## Quantitative Auffälligkeiten

| Kennzahl | Wert | Bedeutung |
|---|---|---|
| Reborn-Rotationen mit `GeneralGCD`-Override | 23 / 23 (16.12.2026) | in jeder Reborn-Rotation überschrieben |
| Reborn-Rotationen mit `AttackAbility`-Override | 23 / 23 (16.12.2026) | in jeder Reborn-Rotation überschrieben |
| Jobs ohne `CountDownAction` | 0 (16.12.2026) | DRG und VPR mit dem Sprung zum Ziel am Pull (Konzept 02, „Der Sprung zum Ziel am Ende des Countdowns“) |
| Jobs ohne `EmergencyAbility` in der Reborn-Datei | 3: RPR, SAM, WAR (16.12.2026) | keine Lücke (Konzept 03, „Countdown und Notfallslot“) |
| Echte Aufstiegsketten | Zählung in Konzept 04, „A2 — `FirstUsable` statt Level-Ketten“ | Umbau verworfen (dort) |
| Redundantes `X.EnoughLevel && X.CanUse` | 52, davon 39 in den Reborn-Rotationen und 13 in Churin und Beiruta (16.12.2026) | redundant (Konzept 03, „C1 · Level-Kette“) |
| Swiftcast/Raise-Kurzschluss | 13 Verwendungen von `SwiftRaisePending`, vier gleichlautende private Definitionen (eine je Heiler, weil `SwiftLogic` eine Einstellung jeder Rotation ist; 16.12.2026) | Konzept 04, „B1 · Heiler — `SwiftRaisePending` · umgesetzt“ |
