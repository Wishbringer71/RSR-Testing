# 02 · Ablaufstruktur je Jobgruppe

**Leitfrage:** Was ist je Jobgruppe im Ablauf **gleich**, **ähnlich** und **unterschiedlich**, und welche Regeln gelten
für eine ganze Rolle (Heiler, Tanks, Nahkämpfer, physische Fernkämpfer, Magier)? Aufbauend auf `01-jobs.md`. Hooks und
Voreinstellungen der Tabellen am 16.12.2026 aus dem Code gemessen. Farbcode in allen Diagrammen:

- durchgezogen = bei jedem Job der Gruppe vorhanden
- gestrichelt = bei einigen Jobs der Gruppe vorhanden
- Raute = Verzweigung, an der sich die Jobs unterscheiden

---

## Heiler (WHM · AST · SGE · SCH)

```mermaid
flowchart TD
    A[GeneralGCD] --> B{Raise ansteht<br/>und Swiftcast bereit?}
    B -- ja --> C[Kurzschluss: base / RaiseGCD]
    B -- nein --> D{Sustain-Zweig<br/>vorhanden?}
    D -- "WHM AST" --> E[TrySustain…OnTank]
    D -- "SGE SCH" --> F[kein Sustain-Zweig]
    E --> G[Job-Ressource]
    F --> G
    G --> H[AoE-Zweig]
    H --> I[DoT-Kette]
    I --> J[Filler-Level-Kette]
    J --> K[base.GeneralGCD]

    style C fill:#4a3,color:#fff
    style E fill:#36c,color:#fff
    style F fill:#a33,color:#fff
```

### Identisch in allen vier

1. **Raise-Kurzschluss ganz oben.** `SwiftRaisePending` ist je Datei privat und gleichlautend definiert, weil
   `SwiftLogic` eine Einstellung jeder Rotation ist; jeder Heiler prüft ihn zusätzlich in `HealSingleGCD` und
   `HealAreaGCD`. Der einzige Zweig, der die Methode verlässt, bevor irgendeine Rotationsentscheidung fällt.
2. **Reihenfolge AoE → DoT → Filler.** Ohne Ausnahme.
3. **Filler ist immer eine Level-Kette** (Glare/Malefic/Dosis/Broil).
4. **`CanHealSingleSpell`/`CanHealAreaSpell`** lesen dieselbe Methode, `base && GcdHealsAllowed(GCDHeal)`: Mit
   „Use GCDs to heal" aus gehen GCD-Heilungen, wenn kein anderer Heiler lebt oder ein Mitglied in der kritischen Klasse
   steht – die universelle Schicht, der jede strategische Rückhaltung weicht (Konzept 18, „Sachstand“,
   „Use GCDs to heal" weicht der Gefahr; A360). Paladin, Rotmagier und Beschwörer lesen sie ebenso, keiner trägt eine
   eigene Kopie (A360: die wortgleichen Kopien je Job ließen die Gefahrenausnahme aus).

### Ähnlich, aber abweichend

| | WHM | AST | SGE | SCH |
|---|---|---|---|---|
| Kurzschlüsse | 1 (Raise mit Swiftcast) | 1 | 1 | 1 |
| Sustain-Zweig in `GeneralGCD` | Regen | Aspected Benefic | **keiner** | **keiner** |
| Pflege auf dem Tank im Pull (`TryPullUpkeepOnTank`) | Regen | Aspected Benefic | Eukr. Diagnosis | **keine** (verworfen) |
| Untergrenze der Pflege (nur darüber) | `RegenHeal` 0.3 | `AspectedBeneficHeal` 0.4 | keine | – |
| `GCDHeal`-Default | **true** | **true** | false | **true** |
| Ressourcenlogik in GeneralGCD | Lily | **keine** | Phlegma | MP-Schwelle |
| Zweistufiger Cast | nein | nein | **ja** (Eukrasia) | nein |
| Pet-Verwaltung | nein | nein | nein | **ja** (Eos) |

Zu den Zeilen:
- *Kurzschluss:* Jeder Heiler hat nur den einen, Raise mit Swiftcast; über das Hartwirken entscheidet allein der
  zentrale Pfad (Konzept 11, „`HardCastRaiseType`“).
- *Sustain-Zweig:* Der Weise hat keinen eigenen; seine Barriere im Pull läuft über die gemeinsame Regel
  `TryPullUpkeepOnTank` und wird nach seiner Vorgabe bei Ablauf und bei Verbrauch erneuert (Konzept 01, „SGE“). Der
  Gelehrte hat weder Zweig noch Pflege im Pull; die Gründe und der verworfene Vorab-HoT über die Fee stehen in Konzept
  15, „V1: Vorbeugender HoT oder Schild auf den Tank im Pull“, „Die Regel“.
- *Untergrenze der Pflege:* Die Pflege fällt nur, solange der Tank über der Schwelle steht; darunter geht eine Heilung
  vor. Weißmagier 30 %, Astrologe 40 %. Der Weise hat keine Untergrenze (Grund: Konzept 15, „Die Regel“).
- *`GCDHeal` ab Werk:* Gründe je Heiler: Konzept 18, „Sachstand“ („Use GCDs to heal" weicht der Gefahr). Mit dem
  Schalter aus heilt der Weise neben einem lebenden zweiten Heiler per GCD nur ein Mitglied in der kritischen Klasse
  („Identisch in allen vier“, Punkt 4); warum er dort ab Werk aus steht, begründet kein Archiveintrag – offen (TODO,
  „Weiser: „Use GCDs to heal“ ab Werk aus“).

### Wo die Gruppe wirklich auseinanderläuft

Im Aufbau an drei Stellen: **Eukrasia-Vorstufe** (SGE), **Pet** (SCH) und
**Kartenlogik** (AST, komplett außerhalb `GeneralGCD`). Alles andere ist
dieselbe Leiter mit anderen Aktionsnamen; die Unterschiede in Pflege und Voreinstellung stehen in der Tabelle.

---

## Tanks (PLD · WAR · DRK · GNB)

```mermaid
flowchart TD
    A[GeneralGCD] --> B[Ressource: Kartuschen / Blut / Beast Gauge]
    B --> C{Gegneranzahl}
    C -- "≥ AoeCount" --> D[AoE-Combo]
    C -- "sonst" --> E[ST-Combo]
    D --> F[Ranged-Pull-Fallback]
    E --> F
    F --> G[base.GeneralGCD]

    H[DefenseAreaAbility] --> J[Reprisal-Sustain]
    L[DefenseSingleAbility] --> J

    style J fill:#36c,color:#fff
```

### Identisch in allen vier

1. **Ressource → AoE/ST-Verzweigung → Combo → Ranged-Fallback.** Gleiche
   Makrostruktur, gleiche Reihenfolge.
2. **Ranged-Pull-Fallback am Ende von `GeneralGCD`**, direkt vor `base`, nur
   durch das eigene `CanUse` gegated: Tomahawk (WAR), Lightning Shot (GNB),
   Shield Lob (PLD), Unmend (DRK). Vier strukturgleiche Zeilen.
3. **Flächen-Combo ab zwei Gegnern**: `AoeCount = 2` für Overpower, Unleash, Total Eclipse und Demon Slice, bei
   allen vier ausdrücklich gesetzt (allgemeine Voreinstellung 3); je Aktion einstellbar über „Targets needed to use
   this action“. Die Zahl ist eine Sicherheitsregel mit Preis:
   - *Nutzen:* Jeder Füll-GCD trifft beide Gegner, und die Flächen-Aktionen tragen laut Wirktext zusätzliche
     Feindseligkeit (Job-Guide, Patch 7.5: Overpower, Mythril Tempest, Total Eclipse, Prominence, Unleash, Stalwart
     Soul, Demon Slice und Demon Slaughter mit erhöhter Feindseligkeit als Zusatzeffekt; die Einzelziel-Combos ohne
     ihn). Weil die Ausgaben unter ihrer Lohn-Schwelle auf dem Ziel bleiben
     („Ausgaben in der Fläche erst, wo sie mindestens so viel bringen“), ist die Combo bei zwei und drei Gegnern die
     GCD-Quelle für Feindseligkeit am zweiten Gegner.
   - *Preis gegen genau zwei Gegner*, Potenz je Füll-GCD nach den Wirktexten, Leisten und Folgeaktionen ungerechnet:
     Krieger 250 statt 360 (Overpower 110 und Mythril Tempest 140 je Gegner gegen Heavy Swing 240, Maim 340, Storm's
     Path 500), Dunkelritter 280 statt 387 (Unleash 120, Stalwart Soul 160 gegen Hard Slash 300, Syphon Strike 380,
     Souleater 480), Revolverklinge 260 statt 380 (Demon Slice 100, Demon Slaughter 160 gegen Keen Edge 300, Brutal
     Shell 380, Solid Barrel 460), Paladin 340 gegen 337 (Total Eclipse 120, Prominence 220 gegen Fast Blade 220, Riot
     Blade 330, Royal Authority 460; die Atonement-Kette, die nur aus Royal Authority entsteht, ungerechnet).
   - *Abweichung von der Referenz:* The Balance setzt die Flächen-Combo erst ab drei Zielen an (Warrior Basic Guide,
     Zusammenfassung der Zielzahlen: bei zwei oder weniger Zielen Storm's Eye und Storm's Path; Gunbreaker Basic Guide:
     Demon-Slaughter-Combo ab drei; beide Stand Patch 7.4, wörtlich gelesen 17.12.2026). Die Referenz rechnet auf
     Schaden.
   - *Maß der Wahrscheinlichkeit:* zwei Gegner in 5 y um den Tank.
   - Herkunft der Zahl und eine Bilanz gegen den Preis sind nicht dokumentiert; offen (TODO, „Tanks: Flächen-Combo ab
     zwei Gegnern“).
4. **Kein Raise.** Die GCD-Heilung des Paladins steht unter „Wo die Gruppe auseinanderläuft“.
5. **Reflexion in Flächen- und Einzelabwehr** nach der zentralen Regel für Gegner-Debuffs
   (`ShouldSustainMitigationDebuff`), bei allen vier. Am Tankbuster wartet sie (`HoldReprisalForRaidwide`), wenn die
   eigene große Minderung oder Schutzwall läuft und ein Raidwide nach deren Ende und vor Reflexions Bereitschaft
   angesagt ist; sie weicht bei Gefährdungsklasse 1 (Konzept 08, „Gegner-Debuffs am Tankbuster und am Raidwide“; A244).
6. **Abtausch (Arm’s Length) im Pull für seine Verlangsamung, nie auf einen Boss** (`ArmsLengthSlowsPull`, A194, A236):
   Option „Use Arm's Length on a pull for its Slow", je Tank, ab Werk an. Abtausch mindert den Treffer nicht, der ihn
   auslöst; sein Wert ist die Verlangsamung der folgenden Angriffe eines Rudels, und an einem Boss-Tankbuster bringt er
   nichts (sein Hinweis vom 01.10.2026, Boss allein in der Arena). Ein Pull sind so viele Gegner in Reichweite wie die
   globale Zahl „Use tank mitigation when this many enemies target you" der Abwehr (Dunkelritter: seine Barrierenzahl,
   dazu die Barrierenrückhaltung); Bosse zählen nicht (`SlowableHostilesInRange`). Nicht, solange die Gruppe schon
   verlangsamt ist, und nicht, solange BossModReborn einen Rückstoß nach Wirkende (6 s, Wirktext) und vor Ende der
   Abklingzeit ankündigt (A212, A219); einen Rückstoß innerhalb der Wirkung deckt der Einsatz mit ab. Ohne Modul gibt es
   keine Ankündigung: Abtausch fällt im Pull, und ein Rückstoß in den folgenden 120 s (Abklingzeit, Wirktext) trifft
   ohne ihn – der Preis der Option in Inhalten ohne Modul. Die zentrale Rückfallstufe der Einzelabwehr wirkt ihn nur für
   Rotationen ohne eigene Pull-Regel (`HasOwnArmsLengthPullRule`) und nur unter derselben Bedingung. Er kostet nur die
   eigene Abklingzeit und wirkt bei jedem Tank gleich; eine Rückhaltung ist er nicht (Konzept 08,
   „Die Abwehrsperren: allgemeine Schranke, Sonderregeln je Job“).

### Wo die Gruppe auseinanderläuft

| | PLD | WAR | DRK | GNB |
|---|---|---|---|---|
| `EmergencyAbility` | ✓ Reborn | ✓ Basisschicht (Holmgang) | ✓ Basis + Reborn | ✓ Basis + Reborn |
| `HealSingleGCD` | ✓ Clemency | – | – | – |
| `HealSingleAbility` | – | ✓ | ✓ | ✓ |
| `MyInterruptGCD` | ✓ | – | – | – |

### Ansturm der Tanks im Kampf

Ein Ansturm mit Ladungen geht bei jedem Tank im Kampf als Schaden nur hinter einer Option, ab Werk aus, und auch
eingeschaltet nur gegen einen Boss (`IsBossFromIcon`, `IsBossFromTTK`); ohne sie bleibt er der Bewegung
(`MoveForwardAbility`). Betroffen sind Intervene (Paladin, „Use Intervene for damage in combat“) und Onslaught (Krieger,
„Use both stacks of Onslaught during burst while standing still“ und „… when its about to overcap …“); Trajectory
(Revolverklinge) und Shadowstride (Dunkelritter) nutzen die Rotationen nur zur Bewegung.
- *Grund* (seine Vorgabe, 20.11.2026, A954):
  „warum werden bei tanks auch die anstürmeffekte im nahkampf als angriff genutzt? … gerade bei wall to wall pulls rennt doch der tank zur nächsten gruppe und nutzt dafür das heranspringen. das ist durch den verbrauch im kampf weg … wenn überhaupt, dann solche nutzungen im kampf als option, aber eben nicht per default an.“
  Seine Präzisierung desselben Tages:
  „bei kämpfen direkt beim endboss mag das manchmal klappen, da keine großen wege, aber nicht bei dungeon instanzen, ally-raid“.
  Bis zum Tod eines Bosses folgt kein Rudel, für das die Ladung fehlen könnte.
- *Im Kampf:* Im Burst fehlen dem Paladin bis zu zwei Intervene, dem Krieger bis zu drei Onslaught an Schaden (The
  Balance gibt sie dort aus); dafür springt der Tank nach dem Rudel mit voller Ladung zum nächsten. Wer den Schaden am
  Boss will, schaltet die Option ein (CLAUDE.md, „Spielweise“). Abgleich mit The Balance: Konzept 14, „Tanks“.

*Loop-Ertrag, der fehlt:* Die Voreinstellung ist seine Vorgabe; Optionen mit Nullvariante (die Rotationen von Upstream,
die den Ansturm als Schaden ausgaben), die Falsifikation und ein Messweg für den Sprung mit voller Ladung zum nächsten
Rudel sind nicht geführt (TODO, „Konzept 01: Optionen und Falsifikation für eingreifende Regeln“).

### Ausgaben in der Fläche erst, wo sie mindestens so viel bringen

**Sachstand:** Die Ausgabe-Aktionen von Krieger und Dunkelritter gehen in die Fläche erst, wo sie auf den Gegnern in
ihrer Reichweite mindestens so viel Potenz bringen wie die Einzelversion auf einem – nach den Wirktexten des laufenden
Patches (`CustomRotation.AreaWorthOver`, `ActionTooltip.AreaAtLeastSingle`; A473). Die Gegnerzahl der Aktion bleibt
die Untergrenze („Targets needed to use this action"). Bei Gleichstand geht die Fläche: gleicher Schaden,
Feindseligkeit auf allen. Die Flächen-Combo (Overpower, Unleash, Total Eclipse, Demon Slice) bleibt bei 2 Gegnern für
die Feindseligkeit („Identisch in allen vier").

| Paar (Wirktext, Patch 7.5) | Lohnt ab |
|---|---|
| Krieger: Decimate 180 gegen Fell Cleave 580 | 4 |
| Krieger: Chaotic Cyclone 200 gegen Inner Chaos 700 (beide kritisch direkt) | 4 |
| Krieger: Orogeny 150 gegen Upheaval 420 | 3 |
| Krieger: Chaotic Cyclone 200 (kritisch direkt) gegen Fell Cleave 580 (Stufe 72–79, vor Inner Chaos) | nach Potenz 3 |
| Krieger: Steel Cyclone 160 gegen Fell Cleave 580 (Stufe 54–59) | 4 |
| Krieger: Steel Cyclone 160 gegen Inner Beast 330 (Stufe 45–53) | 3 |
| Dunkelritter: Quietus 240 gegen Bloodspiller 600 | 3 |
| Dunkelritter: Flood of Shadow 160 gegen Edge of Shadow 460 (darunter Flood/Edge of Darkness 100/300) | 3 |
| Dunkelritter: Impalement 300 gegen Torcleaver 820 (der stärkste Schritt der Delirium-Combo) | 3 |

Die Stufen der Krieger-Zeilen folgen dem Job-Guide: Inner Beast wird mit Stufe 54 zu Fell Cleave, Steel Cyclone mit 60
zu Decimate, Chaotic Cyclone kommt mit 72, Inner Chaos mit 80. Zwischen 72 und 79 steht ein sicher kritischer
Direkttreffer gegen einen gewöhnlichen Treffer; der Vergleich aus den Wirktexten rechnet nur die Potenz. [Schätzung: Mit
dem Faktor eines kritischen Direkttreffers, rund 1,75, läge der Gleichstand dort bei zwei Gegnern.] Offen (TODO,
„Tanks: Flächen-Combo ab zwei Gegnern“).

The Balance stimmt für den Krieger überein (Decimate und Chaotic Cyclone ab 4, Orogeny ab 3; Stand des Guides 7.4,
27.12.2025, an 7.5 nicht angepasst – die Rechnung aus den Wirktexten von 7.5 kommt auf dieselben Zahlen). **Im Kampf:**
Unter der Zahl der Tabelle bleiben Inner Release und die Blut-Ausgaben auf dem Ziel – bei zwei Gegnern Fell Cleave 580
statt Decimate 360, Inner Chaos 700 statt Chaotic Cyclone 400. Die Feindseligkeit auf dem zweiten und dritten Gegner
hält die Flächen-Combo: Sie läuft zwischen den Ausgaben weiter, trifft jeden Gegner und trägt zusätzliche
Feindseligkeit („Identisch in allen vier“, Punkt 3). *Preis:* Unter Inner Release gehen bis zu vier GCDs in Folge auf
ein Ziel (drei Fell Cleave und Inner Chaos). [Schätzung: Die Haltung und die Flächen-Combo davor und danach halten die
übrigen Gegner in dieser Zeit; gemessen ist es nicht.] Ab der Zahl der Tabelle gehen die Ausgaben in die Fläche.

**Ohne eigene Lohn-Schwelle:** Paladin – Holy Circle und Holy Spirit sind unter Divine Might (250/500) und Requiescat
(350/700), wo sie in der Rotation fallen, bei zwei Gegnern gleich stark. Die Abyssal Drain des Dunkelritters vergleicht
nach derselben Rechnung (A391). Die Revolverklinge folgt derselben Rechnung mit eigener Zählung im Pull (Fated Circle
300 gegen Burst Strike 420, ab 2; Konzept 01, „GNB“, „Feindseligkeit im Pull: Patronen in der Fläche“).

*Loop-Ertrag, der fehlt:* Für diese Regel und für die Flächen-Combo ab zwei Gegnern („Identisch in allen vier“, Punkt 3)
führt das Konzept keine Optionen mit Nullvariante, keine Falsifikation und keine Anforderungen mit Messweg; offen (TODO,
„Tanks: Optionen, Falsifikation und Anforderungen der Flächenregeln“).

### Ein Gegner auf einem Nicht-Tank, während Herausforderung abklingt

*Was gilt (A1035):* Greift ein Gegner ein Mitglied an, das kein Tank ist, und steht er unter den Provozieren-Zielen
(`DataCenter.ProvokeCandidates`, Konzept 03, „Unterbrechen, Betäuben, Provozieren: welcher Gegner“), während
Herausforderung (Provoke) in diesem GCD nicht bereit wird, nimmt der Tank ihn mit seinem Fernangriff: Shield Lob
(Paladin), Tomahawk (Krieger), Unmend (Dunkelritter), Lightning Shot (Revolverklinge). Ein Gegner, den RSR einem Co-Tank
abnehmen soll (`TakesEnemyFromCoTank`), bleibt Herausforderung vorbehalten. Wie jeder Fernangriff nimmt er nur Ziele ab
3 y (`MeleeRangedAttack`); ein Gegner neben dem Tank bleibt seinen Nahkampf-GCDs. Die Bedingung sitzt einmal für die
Rolle (`CustomRotation.TankRangedPickUp`); jeder Tank nennt nur seinen Fernangriff (`ProvokeGCD`).
*Spieldaten (xivapi v2, 09.12.2026, wörtlich gelesen):* alle vier Waffenfertigkeit oder Zauber mit 20 y Reichweite und
`PreservesCombo` (die Kombo bricht nicht); Tomahawk:
„Delivers a ranged attack with a potency of 150. Additional Effect: Increased enmity“.
*Anlass:* Daedalus a6d3148 (08.12.2026, Werkzeugquelle, eine Notiz): ein Gegner auf einem Heiler bekam nicht den
Fernangriff des Tanks. Am Code bestätigt: `ProvokeGCD` setzte außer dem Blaumagier keine Rotation um; der Fernangriff
stand nur am Ende der GCD-Folge, ohne Ziel aus der Provozieren-Liste.
*Optionen:* (0) Nullvariante: Bis Herausforderung zurück ist (bis 30 s), schlägt der Gegner den Heiler, außer er fällt.
(a) Gewählt. (b) Auch bei bereiter Herausforderung: ein GCD Schaden weniger für eine Feindschaft, die Herausforderung
allein schon an die Spitze setzt. (c) Den Gegner nur als Ziel der normalen GCD-Folge vorziehen: Nahkampf-GCDs erreichen
ihn auf 20 y nicht, und der Tank müsste das Rudel verlassen.
*Abwägung im Kampf:* Ein Rudel im Dungeon, einer der Gegner wendet sich dem Heiler zu, Herausforderung lief vor 10 s auf
einen anderen. Mit (a) trifft ihn im nächsten GCD der Fernangriff mit erhöhter Feindschaft, und die Kombo läuft danach
weiter. Der Fernangriff geht in jedem GCD erneut auf den Gegner, solange er einen Nicht-Tank angreift, unter den
Provozieren-Zielen steht und Herausforderung in diesem GCD nicht bereit wird; die Spur schreibt je Gegner eine Zeile.
Preis je GCD: ein GCD von 100 (Shield Lob) oder 150 Potenz (Tomahawk, Unmend, Lightning Shot; xivapi v2, 16.12.2026)
statt des fälligen GCD – im Rudel statt eines Flächen-GCD auf alle Gegner, der auch deren Feindschaft hält; höchstens 12
GCDs (30 s Abklingzeit von Herausforderung bei 2,5 s GCD). Nicht gewählt: nur ein Versuch je Gegner – hält der erste
Treffer ihn nicht, bliebe er bis zu 30 s auf dem Heiler. Sicherheit vor Schaden: Der Heiler nimmt die Schläge eines
Gegners bis 30 s lang, in der Wahrscheinlichkeit, dass er angegriffen wird – die misst die Liste selbst.
*Gegenthesen:*
- (1) „Ein Treffer holt den Gegner nicht zurück.“ Unbelegt in Zahlen; die Feindschaft eines Tanks in Haltung ist höher
  als die der Heilung, und der Fernangriff kommt jeden GCD wieder, solange der Gegner auf dem Nicht-Tank steht. Die Spur
  zeigt, ob er wechselt („tank ranged pick-up: …“, dann kein weiterer für ihn, bis er nicht mehr zu provozieren ist oder
  die Frage einen GCD lang ruhte).
- (2) „Der Tank verliert sein Rudel.“ Nein: Der Fernangriff bewegt ihn nicht, und die Kombo bleibt.
- (3) Ausgeliefert, und nichts ändert sich: wenn „Provoke“ in den Statusflaggen aus ist (`AutoStatus.Provoke`); dann
  gilt auch Herausforderung nicht.

*Offen, mit Preis* (TODO, „Fernangriff des Tanks: ohne Haltung und mit zweitem Tank“): Die Widerlegung von Gegenthese
(1) setzt die Haltung voraus; die Regel nennt sie nicht als Bedingung. Ohne Haltung – ein zweiter Tank, Haltung von Hand
aus – hebt der Fernangriff die Feindschaft kaum, und er wiederholte sich bis zu 12 GCDs ohne Wirkung, während der Heiler
weiter geschlagen wird. Die Lage „zwei Tanks in der Gruppe“ (Option „Provoke when there is another tank in the party“)
behandelt der Abschnitt nicht. Konstruktion: den Fernangriff nur mit eigener Haltung; bei zwei Tanks dieselbe Option wie
für Herausforderung.

---

## Nahkämpfer (DRG · MNK · NIN · RPR · SAM · VPR)

```mermaid
flowchart TD
    A[GeneralGCD] --> B{Combo-Ablauf<br/>gefährdet?}
    B -- "RPR" --> C[Combo-Rettung]
    B -- nein --> D[Burst-Fenster]
    C --> D
    D --> E{Combo-Darstellung}
    E -- "DRG SAM NIN RPR" --> F[if-Kette]
    E -- "VPR" --> G[switch über Status-Tupel]
    E -- "MNK" --> H[Formen-Automat]
    F --> I[AoE-Zweig]
    G --> I
    H --> I
    I --> J[Ranged-Fallback]
    J --> K[base.GeneralGCD]

    style G fill:#4a3,color:#fff
    style H fill:#4a3,color:#fff
```

### Identisch in allen sechs

1. **Feint-Sustain** über `ShouldSustainMitigationDebuff(StatusID.Feint)` in `DefenseAreaAbility` **und**
   `DefenseSingleAbility` bei jedem der sechs; beim Ninja in der versiegelten `NinjaRotation`.
2. **`HealSingleAbility`** (Second Wind/Bloodbath) bei allen sechs; beim Mönch trägt `HealAreaAbility` dazu Earth's Reply (Flächenheilung, Potenz 300, nur unter Earth's
   Rumination) und Mantra (+10 % empfangene Heilung für 15 s, heilt selbst nicht; xivapi 36944 und 65, 17.12.2026).

### Bloodbath nur, wo getroffen wird

Bloodbath wandelt nur ausgeteilten körperlichen Schaden in LP („Converts a portion of physical damage dealt into HP“, 20
s) und bringt ohne Gegner in Reichweite nichts; fällt es dort, fehlt es danach 90 s, und beim Samurai beendet es
Meditate (Konzept 01, SAM, „Meditate in der Pause“). Das gilt für jeden Nahkämpfer: Bloodbath lohnt nur, wo in seinen 20
s getroffen wird. *Defekt* (TODO, „Blutbad ohne Gegner in Reichweite“): Heute fällt es auch ohne Gegner in Reichweite.
Konstruktion: Bloodbath nur mit einem Gegner in Reichweite der eigenen Angriffe; Preis der Konstruktion: Kommt ein
Gegner erst kurz danach heran, fällt Bloodbath einen Anlauf später.

### Wo die Gruppe auseinanderläuft

| | DRG | MNK | NIN | RPR | SAM | VPR |
|---|---|---|---|---|---|---|
| `CountDownAction` | ✓ (Sprung zum Ziel) | ✓ (mit Sprung zum Ziel) | ✓ | ✓ | ✓ | ✓ (Sprung zum Ziel) |
| `EmergencyAbility` | ✓ | ✓ | ✓ | – (keine job-eigene Notfallaktion) | – (keine job-eigene Notfallaktion) | ✓ |
| `HealAreaAbility` | – | **✓** (Earth's Reply, Mantra) | – | – | – | – |
| `HasOwnInterruptGate` | – | – | – | ✓ | – | ✓ |
| Combo-Form | if-Kette | Automat | if-Kette | if-Kette | if-Kette | switch |
| Trait-Duplikate (`if (X.EnoughLevel)` und `if (!X.EnoughLevel)`) | ✓ | – | – | – | – | – |
| Ranged-Fallback am Ende (Piercing Talon, Writhing Snap, Harpe …) | ✓ | – | ✓ | ✓ | ✓ | ✓ |

### Der Sprung zum Ziel am Ende des Countdowns

**Monk, Viper und Dragoon springen in der letzten halben Sekunde des Countdowns ans Ziel, wenn es außerhalb der
Nahkampfreichweite steht; in Reichweite nicht** (`CustomRotation.PullGapCloser`, A347). Monk mit Thunderclap, Viper mit
Slither, Dragoon mit Winged Glide; alle drei treffen nicht und bewegen nur. Einstellung
„Dash to the target at the end of the countdown when out of melee range", ab Werk an. Nahkampfreichweite ist die
Reichweite der ersten Waffenfertigkeit des Jobs aus dem Spiel (3 y), gemessen von Trefferkreis zu Trefferkreis wie die
Anzeige des Spiels.

- *Seine Angaben (25.10.2026):*
  „Ich spiele bislang keinen monk, also weiß ich es nicht. Monk ist nahkämpfer, daher sollte er im angriffsrange stehen." – Hinweis. „Gerade wenn man Gegner explizit bei Wall-to-wall so anspringt, dass man mittig für aoe Angriffe rauskommt, kann es Sinn machen." – Vorschlag, geprüft unter „Sein Vorschlag Wall-to-wall“.
- *Quellen:* The Balance, Viper-Opener (Patch 7.55): Slither bei −0,5 s. Gunbreaker:
  „Trajectory can be used at -0.66s to replace Lightning Shot". Monk Basic Guide:
  „uptime should be your top priority … how physically close you are to an enemy". Dragoon Basic Guide: Winged Glide
  „does not deal damage so you can use it freely whenever you need to gapclose longer distances". Job-Guide 7.5:
  Thunderclap und Slither „Rush to a targeted enemy's or party member's location.", Winged Glide
  „Rush to a targeted enemy's location", 20 y (ActionTransient 25762, 34646, 36951, xivapi v2, 16.12.2026).
- *Im Kampf* (`melee_gapcloser_model.py`; Laufgeschwindigkeit und Animationssperre nennt keine Quelle, gerechnet mit 5–7
  y/s und 0,5–0,9 s): Steht er zum Pull 8 y entfernt, fällt die erste Waffenfertigkeit zu Fuß 0,8 s später, bei 12 y 1,5
  s, bei 20 y 2,8 s; mit dem Sprung 0–0,4 s später. Knapp außerhalb der Reichweite, bis 4–6 y je nach Annahme, kostet
  der Sprung bis 0,4 s mehr als die Schritte (Mitte der Annahmen 0,2 s); das Modell rechnet den Weg ab dem Pull, ohne
  die Zeit, bis er losläuft. Upstreams Monk sprang auch in Reichweite – eine Ladung und bis 0,4 s Animationssperre für
  nichts – und mit gesetztem Fokus auf einem Gruppenmitglied zu diesem; beides entfällt.
- *Warum seine Regel zur Bewegung nicht dagegen steht:* Sie schließt aus, ihn für Schaden aus einer sicheren Position zu
  holen. Zum Pull hat der Gegner noch nichts gewirkt, und die Position eines Nahkämpfers ist dann am Ziel (sein
  Hinweis). Wer zum Pull bewusst Abstand hält – ein Gegner, der zum Kampfbeginn springt oder zurückstößt –, schaltet die
  Einstellung ab. Vor dem Sprung prüft „Check where movement actions land" (ab Werk an) den Landepunkt gegen die
  Gefahrenzonen von BossModReborn und den Boden von vnavmesh (Konzept 03, „Sicherheit des Landepunkts“, A934). *Offen,
  mit Preis* (TODO, „Sprünge der Nahkämpfer: Landeseite am Pull, Wall-to-wall als Option“): Der Sprung endet am
  Trefferkreis des Ziels auf der Seite, von der er kommt; am Pull ist das die Seite der wartenden Gruppe, vor dem Boss,
  bis der Tank ihn dreht. Ohne Modul kennt die Landeprüfung keinen Frontalangriff, und zum Pull hat ein Modul noch keine
  Gefahrenzone gemeldet. Preis: Ein Frontalangriff als erste Aktion des Bosses trifft den Nahkämpfer, der vorn gelandet
  ist; wie oft Bosse so eröffnen, ist unbelegt.
- *Nicht gebaut:* eine Schwelle an der Stelle, ab der der Sprung schneller ist als die Schritte. Sie bräuchte die
  Laufgeschwindigkeit und die Animationssperre des Sprungs, die keine Quelle nennt; messen ließen sich beide erst aus
  früheren Sprüngen und Wegen. Der Unterschied ist höchstens 0,4 s einmal je Pull, der Gewinn darüber Sekunden.
- *Nicht einbezogen:* Samurai (Gyoten kostet 10 Kenki, zum Pull keine), Reaper (Hell's Ingress springt 15 y in
  Blickrichtung, nicht zum Ziel), Ninja (Shukuchi zielt auf einen Ort), Tanks (ihr Pull ist eine eigene Regel:
  Fernangriff kurz vor dem Pull, beim Dark Knight The Blackest Night und Unmend, Konzept 03,
  „Countdown und Notfallslot“).

**Sein Vorschlag Wall-to-wall: offen; RSR springt im Kampf nur auf seinen Befehl.** Ein Sprung auf einen Gegner eines
gesammelten Rudels bringt die Flächenangriffe (5 y um den Spieler) an fast alle: Modell, 5 Gegner im Umkreis 4 y, im
Mittel 4,6 bis 4,8 erreicht, beim Halt am ersten erreichbaren Gegner 2,5; der Sprung zum mittigsten Gegner bringt
gegenüber dem eigenen Ziel nur bei lockeren Rudeln mehr (6 y: 4,1 gegen 3,4). Auf seinen Befehl (Vorwärtsbewegung)
springt RSR zum Ziel und holt damit den Großteil. Automatisch im Kampf landet der Sprung wie am Pull auf der Seite, von
der er kommt, vor Gegnern, die zum Tank schauen („Warum seine Regel zur Bewegung nicht dagegen steht“); wie oft
Trash-Gruppen frontal angreifen, ist unbelegt. *Offen, mit Preis* (TODO,
„Sprünge der Nahkämpfer: Landeseite am Pull, Wall-to-wall als Option“): Seine Sicherheitsregel trägt die Voreinstellung,
nicht das Verwerfen: Wo ein Spieler Schaden gegen Sicherheit anders gewichten kann, wird die Wahl eine Option mit seiner
Regel als Voreinstellung (CLAUDE.md, „Spielweise“); für Anstürme mit Ladungen im Kampf gilt ebenso
„als Option, ab Werk aus“. Optionen: (0) nur auf Befehl (Nullvariante); (a) eine Option, ab Werk aus, für den Sprung in
ein gebundenes Rudel, mit der Landeprüfung und dem Preis ohne Modul im Text der Option; (b) Verwerfen mit einem Grund,
der nicht seine Regel ist. Im Kampf: Wer im Rudelzug mittig herauskommen will, hat ohne Option nur den Befehl, und beim
Halt am ersten Gegner erreichen die Flächen im Modell 2,5 statt 4,6 bis 4,8 von 5 Gegnern.

### Positionals: wo stehen, wer bewegt, wann True North

Geltender Stand (A819, A926, A928): RSR wählt nach Stellung, wirft True North, wenn der nächste GCD sein Positional
verfehlen würde oder der Spieler so knapp an der Grenze steht, dass das Spiel schon einmal anders geurteilt hat (B3c),
und meldet die gebrauchte Seite nur, wo ein Schritt etwas bringt (B3a). Bewegen tut BossModReborn: mit seiner KI, sonst
schaltet RSR sein Modul „Automatic movement“ für das Fenster der Seite ein („Bewegung in die Seite über BossMods
Bewegungsmodul“). Seine Vorgabe dazu: minimale Bewegung in die richtige Stellung (sein Vorschlag vom 15.11., seit dem
19.11.2026 Vorgabe, A926). Sie ist die Ausnahme von „nichts, was ihn für Schaden aus einer sicheren Position holt“
(seine Spielweise): Er hat die Bewegung selbst verlangt, als „Zittern“ an der Kante zwischen hinten und Flanke
(43–47°), nicht als Lauf um das Ziel. Wo die gebaute Regel darüber hinausgeht, steht unter „Anforderungen“, P6.

**Grundlagen**
- *Geometrie:* Um die Mitte des Ziels liegen vier Sektoren zu 90°, bezogen auf seine Blickrichtung: vorn, zwei Flanken,
  hinten. Die Grenze hinten/Flanke liegt 45° neben der Rückseite. Gemessen wird von der Mitte des Ziels zur Mitte des
  Spielers. Belegt in vier Werkzeugen, übereinstimmend: RSR `FindEnemyPositional` (cos 45°), BossModReborn
  `AIHints.GoalSingleTarget` und `GoToPositional`, Avarice `Util` (90–135° Flanke, 135–180° hinten), Resonant. Dazu
  Gemeinschaftsquellen: Square-Enix-Forum („epicenter" des Zielkreises), akhmorning („Position = Mitte des Modells").
  Kein Spielblatt nennt den Winkel. An der Grenze hinten/Flanke der Trainingspuppe stimmt das Urteil des Spiels mit RSRs
  45°-Grenze überein; Werte und Umfang: „Messung an der Puppe“.
- *Wer Positionals hat (7.x):* alle sechs Nahkämpfer, jeder mit beiden Seiten
  (`ConfigurationHelper.ActionPositional`; consolegameswiki, Kategorie „Positional actions"; Avarice
  `PositionalPotencies`):

  | Job | hinten | Flanke |
  |---|---|---|
  | DRG | Chaos Thrust/Chaotic Spring, Wheeling Thrust | Fang and Claw |
  | MNK | Demolish | Snap Punch/Pouncing Coeurl |
  | NIN | Aeolian Edge, Trick Attack | Armor Crush |
  | RPR | Gallows, Executioner's Gallows | Gibbet, Executioner's Gibbet |
  | SAM | Gekko | Kasha |
  | VPR | Hindsting Strike, Hindsbane Fang, Swiftskin's Coil | Flanksting Strike, Flanksbane Fang, Hunter's Coil |

  Die Regel sitzt auf der Ebene Nahkämpfer; keine Untergruppe weicht ab, Heiler, Tanks und Fernkämpfer haben keine.
  Blaumagier, Goblin Punch (120 Potenz, 220 von vorn; unter Mighty Guard 220 und 320; xivapi v2, `ActionTransient`
  34563, gelesen 17.12.2026): RSR meldet dafür keine Seite und bewegt nicht (meine Ableitung). Grund: Vorn stehen der
  Tank und die Kegel des Gegners; ein Schritt dorthin holte ihn für den Bonus aus einer sicheren Stellung. Hält er den
  Gegner selbst – allein oder unter Mighty Guard als Tank –, steht er ohnehin vorn, und der Bonus fällt von selbst.
  True North hat der Blaumagier nicht. Erfasst, nicht bearbeitet: Sonderinhalte (Lost Assassination).
- *Kein Positional:* Gegner mit `IsOmnidirectional` (BNpcBase) und Gegner unter Directional Disregard (Status 3808)
  werden von überall voll getroffen. So lesen es RSR (`HasPositional`), BossModReborn (`Actor.Omnidirectional`) und
  WrathCombo (`TargetNeedsPositionals`).
  - *Sein Hinweis (15.11.2026):* Endbosse am Rand der Arena, hinter die man nicht kommt, brauchen weder Positional
    noch True North.
  - Am Blatt geprüft (xivapi v2, 15.11.2026), Stichprobe von fünf:
    - rundum markiert, alle drei am Rand: Zodiark (BNpcBase 12877), Valigarmanda (16664), Cloud of Darkness im
      Chaotic (17950);
    - nicht markiert, beide in der Mitte: Rubicante (15756), Hydaelyn (13549).
  - Für einen rundum markierten Gegner wirft RSR kein True North, wählt frei und meldet keine Seite.
- *Wann geurteilt wird:*
  - Die Aktionsanfrage trägt Blickrichtung und Richtung zum Ziel, nicht den Ort (BossMod `ClientIPC.ActionRequest`).
    Der Server urteilt also mit dem Ort, den der Client zuletzt gemeldet hat.
  - Sofortige Waffenfertigkeiten urteilen beim Drücken (akhmorning, Gemeinschaftsquelle).
  - Positionsmeldungen gehen in festen Takten; das Square-Enix-Forum nennt 0,3 s, unbestätigt.
  - Schluss (abgeleitet): Ein Schritt muss vor dem Drücken beendet und gemeldet sein.
- *Ob es traf:* Der Schadenseintrag trägt im dritten Parameter den Bonus in Prozent der Gesamtpotenz, Kombo und
  Positional zusammen (Avarice `Memory`, xivanalysis `bonusPercent`). Ein eigenes Kennzeichen für das Positional gibt
  es nicht. Avarice und xivanalysis führen die Werte je Aktion, Stufe und Buff in Tabellen von Hand.
- *Vorbilder* (Stand je Klon, 15.11.2026):
  - Avarice (PunishXIV, cbf6a9c): Stellungslinien, Trefferrückmeldung als Bild, Ton und Chat, Statistik. Liest die
    Seite aus RSRs `DesiredPositionalChanged` und aus WrathCombo.
  - Positional Assistant (VariableVixen, bbbde44): Linien um das Ziel.
  - Resonant (aulus-asina, 8a27d1a): Sektoren, Nahkampfkreise 2,1 y und 3 y, Hitbox des Spielers.
  - PixelPerfect (Haplo064, 162c07c): Hitbox und Ringe.
  - BossModReborn (35a908ad7) und BossMod (c50e67f3): Stellungshinweis in der Welt (`ShowPositionals`), Bewegung durch
    KI und Modul.
  - WrathCombo (a457838): „Dynamic True North" mit Ladungsrückhalt (`RPR_ST_TrueNorthDynamicHoldCharge`).
  - Splatoon zeichnet nur und ist kein Positionswerkzeug.
- *Was RSR tut:*
  - Wahl nach Stellung bei SAM, RPR, VPR und NIN: Unter Aktionen, die sonst gleich viel bringen, geht die zuerst,
    für die er gerade richtig steht (`CanHitPositional`). DRG und MNK folgen ihrer festen Folge.
    - *Rang gegenüber Verstärkungen* (Job-Guide, Patch 7.5): Eine Verstärkung der anderen Aktion geht der Stellung vor,
      wo sie mindestens den Positionsbonus bringt. Schnitter: Gibbet und Gallows 500, von der Seite 560, verstärkt 560,
      verstärkt von der Seite 620; jede gibt die Verstärkung der anderen. Steht er in der Flanke und trägt Enhanced
      Gallows, bringen zwei GCDs nach Stellung zweimal Gibbet = 1120, nach Verstärkung Gallows 560 und danach Gibbet 620
      = 1180. Viper: Das Gift erhöht den Abschluss um 100, die Seite um 60 (340, von der Seite 400). Welche Seite der
      Abschluss braucht, legt der zweite Schritt der Combo fest – Hunter's Sting führt zu den beiden Abschlüssen von der
      Flanke, Swiftskin's Sting zu den beiden von hinten; der vergiftete Abschluss von der falschen Seite bringt 440,
      ein unvergifteter von der richtigen 400. Ninja: Aeolian Edge nur mit Kazematoi, Armor Crush nur bei höchstens 3
      Kazematoi (er gibt 2, die Leiste fasst 5; Konzept 01, NIN, „Armor Crush nur bei höchstens 3 Kazematoi“); die
      Stellung wählt nur dazwischen.
    - Frei nach Stellung sind Gekko und Kasha sowie Hunter's Coil und Swiftskin's Coil: Beide fallen ohnehin, die
      Reihenfolge kostet nichts.
    - Ob die Rotationen von Schnitter und Viper diesen Rang halten, ist nicht dokumentiert; offen (TODO, „Nahkämpfer:
      Wahl nach Stellung gegen Verstärkung der anderen Aktion“).
  - True North im letzten Webfenster, wenn der nächste GCD sein Positional verfehlen würde
    (`StateUpdater.ShouldAddPositional`, Option „Use True North“ unter „Use oGCD abilities“), dazu bei vollen Ladungen im
    Unsicherheitsband (B3c).
  - Die Seite des nächsten GCD geht als `DesiredPositional` über IPC hinaus, jeden Frame neu bestimmt und ohne Seite,
    wo True North deckt oder das Ziel kein Positional hat (B3a).
  - `PositionalWatch` misst das Urteil des Spiels je positionaler Aktion (B3b).
  - `PositionalMove` schaltet BossMods Bewegungsmodul für das Fenster der Seite ein („Bewegung in die Seite über
    BossMods Bewegungsmodul“).
- *Wer sie liest:*
  - BossModReborn bewegt den Spieler dorthin. Das tut ihre KI („Follow target", Schalter „Use Rotation Solver
    Reborn's positional", Feld `FollowRSRDesiredPositional`, ab Werk an) oder ihr Modul
    „Misc AI: Goes to specified positional" mit dem Kantenpuffer („Edge buffer“): an der Kante
    („Stand at positional edges") oder 0,5, 1,5 oder 3 y nach innen (Namen und Werte an BossModReborn e124067,
    16.12.2026). Beide lesen RSRs Seite über
    `RotationSolverReborn.ActionUpdater.DesiredPositionalChanged`; BossModReborn fragt `GetDesiredPositional` nur einmal
    beim eigenen Start (`BossMod/Framework/RSR.cs`, d73435e, 28.11.2026).
  - Das Ereignis kommt mit Upstream b515647b7 (28.11.2026) an (A985): Ein statischer Konstruktor von `ActionUpdater`
    ruft `EzIPC.Init` nach allen Feldinitialisierern. Stand der Aufruf in einem Feldinitialisierer, setzte `Init` den
    Auslöser per Reflexion (ECommons a097352, `EzIPC.cs`), und der spätere Initialisierer des Ereignisfelds
    (`= delegate { }`) überschrieb ihn; BossModReborn kannte dann nur die Seite von seinem Start [Schätzung: „Any“, weil
    dann kein GCD ansteht]. Weitere Ereignisfelder mit eigenem Initialisierer hatte der Fork bei der Zählung am
    28.11.2026 nicht (A985).
  - Ihre Navigation stellt Sicherheit vor Uptime vor Positional (`NavigationDecision`).

**Die beste Stellung**
- *Seine Frage (15.11.2026):* „wahrscheinlich hinten im 45 grad winkel".
- Bestätigt: auf der Diagonale hinten, der Grenze zwischen hinten und Flanke. Von dort liegt jede Seite einen
  Bruchteil eines Schritts entfernt.
  - Der Weg ist Abstand zur Mitte mal Winkel. Bei 5 y Abstand sind 43° bis 47° rund 0,35 y, bei 6 y/s
    Laufgeschwindigkeit 0,06 s.
  - Je näher an der Mitte, desto kürzer der Weg.
- *Grenze 1:* Dreht das Ziel – Tankwechsel, der Tank zieht es –, wandert die Grenze mit. Genau auf ihr kippt jede
  kleine Drehung die Seite.
- *Grenze 2:* Die Mechanik bestimmt den Platz (Schweif, Rückenkegel, Verteilung); Sicherheit geht vor.

**Bewegung in die Seite über BossMods Bewegungsmodul (A928)**

*Was gilt (gebaut, A928, Ebene Nahkämpfer; `PositionalMove`, Option „Move into positionals through BossMod“ unter
„Use oGCD abilities“, ab Werk an nach seiner Vorgabe zu Voreinstellungen – neue Regeln werden getestet; aus gilt N):*
- *Fenster:* Der nächste GCD ist positional, True North deckt ihn nicht, sein Ziel hat ein Positional und dreht sich
  nicht mit ihm, und er steht nicht auf der gebrauchten Seite (`FindEnemyPositional`, Mitte zu Mitte; dieser Grund geht
  nicht in die Spur). Ein offenes Fenster bleibt, auch wenn er die Seite erreicht,
  bis zum Druck dieses GCD oder bis eine Bedingung fällt. *Dreht sich mit* heißt gemessen, nicht angenommen (A948): Als
  drehend gilt ein Gegner, solange er ihn als Ziel hält und seine Blickrichtung sich in diesem Gebiet seit dem ersten
  Sehen geändert hat. Das Halten als Ziel allein sperrt nicht: Die Trainingspuppe hält im Kampf ihren Angreifer als
  Ziel (A818), dreht sich aber nie, und an ihr übt er Positionals. Dreht sich ein Gegner erst während des Fensters mit,
  zählt er ab dann als drehend: Das laufende Fenster endet beim nächsten Blick auf die Bedingung, und es öffnet keines,
  solange er ihn als Ziel hält – der Preis ist ein Schritt, den ein mitdrehender Gegner einmal zunichtemacht. Hält der
  Gegner ihn nicht mehr als Ziel, öffnen wieder Fenster: Ein gezielter Zauber auf ihn macht aus einem Boss keinen
  Gegner, der sich dauerhaft mitdreht. Ein positionaler oGCD, der vor diesem GCD ansteht (Trick Attack), hält das
  Fenster zu, bis er gedrückt ist.
- *Kein Höchstweg:* Das Fenster öffnet aus jeder Stellung außerhalb der gebrauchten Seite, auch von vorn, und es
  bleibt offen, wenn sich das Ziel im Fenster zu einem anderen Spieler dreht. Von der Mitte vorn bis zur Grenze hinten
  sind es 135°, bei 5 y Abstand 11,8 y Weg, bei 6 y/s rund 2 s – ein Lauf um das Ziel, kein Zittern an der Kante. Seine
  Vorgabe verlangt die minimale Bewegung; ein Höchstweg fehlt („Anforderungen“, P1 und P6; TODO, „Bewegung in die
  Seite: Höchstweg, Kampf ohne BossMod-Modul, Fehlschläge ohne Bezug zum Schritt“).
- *Voraussetzungen*, in dieser Reihenfolge geprüft, der erste fehlende Grund geht einmal in die Spur („not now –
  <Grund>“):
  - kein Fehlschlag an diesem Ziel und kein zweiter in diesem Gebiet (Selbstkontrolle);
  - das Ziel dreht sich nicht mit ihm;
  - BossMod läuft und hat die Voreinstellung nicht abgelehnt;
  - kein tödlicher Zähler läuft (dessen Bewegung hat Vorrang, Konzept 03,
    „Tödlicher Zähler: BossMod führt dich zur Heilung“);
  - BossMods KI ist in diesem Kampf nicht gegangen (A990: ab ihrem ersten Ziel bis Kampfende, Konzept 03,
    „Bewegung über BossMods Voreinstellungen“, „Die KI in diesem Kampf“);
  - kein Blick steht an (Konzept 03, „Anforderungen und tragende Annahmen (Blickwache)“, B6: im Standardmodus dreht
    Gehen die Figur; ob BossMods Bewegung die Blickrichtung hält, ist unbelegt);
  - kein Zwangsmarsch steht an (Konzept 03, „Blickrichtung halten vor einem Zwangsmarsch“);
  - keine andere Voreinstellung von ihm ist aktiv.
- *Im Fenster:* RSR legt einmal je Sitzung die Voreinstellung „RSR Positionals“ an („Automatic movement“: Ziel Pathfind;
  „Goes to specified positional“: Kantenpuffer 0,5 y), setzt deren Seite als vorübergehende Strategie auf die des GCD
  und aktiviert sie; am Ende des Fensters deaktiviert RSR sie wieder. Er bleibt danach stehen, wo er ist. Ab
  BossModReborn 7.5.8.16 führt BossMods KI die Voreinstellung aus und schaltet sich dafür selbst ein, nur für das
  Fenster; ihr Ziel zählt dann nicht als „die KI geht“ (Konzept 03, „Bewegung über BossMods Voreinstellungen“,
  „BossModReborn ab 7.5.8.16“, A1054). Mit BossMods „Use Rotation Solver Reborn's positional“
  (`AIConfig.FollowRSRDesiredPositional`, ab Werk an; BossModReborn 7a157cc, 13.12.2026) nimmt das Modul statt der
  Strategie RSRs gemeldete Seite (`GoToPositional.Execute`); beide sind dieselbe, denn das Fenster nimmt seine Seite aus
  `ActionUpdater.DesiredPositional`. Die Strategie trägt die Seite, wo er den Schalter abstellt. Ohne das Ereignis
  („Wer sie liest“, A985) las das Modul die Seite von BossMods Start und blieb bei „Any“ untätig.
- *Selbstkontrolle* (code.md, „Entscheidung zur Laufzeit“):
  - Fehlschlag ist: Er stand beim Druck ohne True North auf der Seite, und das Spiel verfehlt trotzdem; oder ein
    gegnerischer Treffer, der nicht die ganze Gruppe trifft (kein Raidwide), erreicht ihn im Fenster. Nicht: BossMod
    hielt ihn an (Gefahr), er ging selbst, das Ziel drehte sich.
  - Erster Fehlschlag: keine Fenster mehr für dieses Ziel. Zweiter im Gebiet: keine bis zum Gebietswechsel; dann gilt N.
  - *Schwäche, der Treffer:* Er zählt auch, wenn er mit dem Schritt nichts zu tun hat – ein Verteil- oder
    Sammelmarker, ein gezielter Zauber auf ihn, der Kegel eines Tankbusters. In einem Kampf mit häufigem gezieltem
    Schaden stellt der erste solche Treffer die Bewegung für den Boss ab, der zweite für das Gebiet, und er verfehlt
    wieder jedes Positional ohne Ladung.
  - *Schwäche, das Verfehlen:* Der Server urteilt mit dem zuletzt gemeldeten Ort („Wann geurteilt wird“). Erreicht er
    die Seite erst im letzten Meldetakt vor dem Druck, verfehlt das Spiel, und das zählt als Fehlschlag, obwohl der
    Schritt richtig war. Eine Vorlaufzeit vor dem Druck verlangt das Fenster nicht.
  - Beide Schwächen sind offen (TODO, „Bewegung in die Seite: Höchstweg, Kampf ohne BossMod-Modul, Fehlschläge ohne
    Bezug zum Schritt“).
  - Spur: „positional move: BossMod walks you to the <Seite> for <Aktion>“, „positional move: <Aktion> pressed <x>°
    inside its side, true north yes/no - hit/miss/unknown“, „positional move: off for <Aktion> - <Grund>“, „positional
    move: not now - <Grund>“ (einmal je Grund), „positional move: stopped for this target - <Grund>“ und „positional
    move: stopped for this area - <Grund>, the second time“. Lehnt BossMod die Voreinstellung ab: „positional move:
    BossMod refused the preset RSR Positionals - its modules or options have other names now“. Hat BossMod keine
    Preset-Schnittstelle (ältere Fassung), fragt RSR beim nächsten Fenster erneut.
- *Absturz:* Bleibt „RSR Positionals“ aktiv, weil eine Sitzung ohne Schließen endete, schaltet RSR sie beim ersten Lauf
  mit BossMod einmal ab (Spur: „positional move: RSR Positionals was still active from an earlier session - switched
  off“) – sonst wiche BossMod bis zum Abschalten von Hand selbständig aus.
- *Lernregel (B3b):* urteilt nur über Drücke tief in einer Seite, nicht an der Grenze. Ein Urteil an der Grenze braucht
  die Bewegung nicht: Mit 0,5 y Puffer steht er nicht an der Kante, und ein Urteil nach dem kleinsten gelernten Bonus
  täuschte, wo ein Buff die Potenz ändert (Kazematoi).

*Optionen:*
- *N, True North allein:* an der Puppe ohne Ladung bei fast jedem zweiten Demolieren (Demolish, Action 66;
  „Messung an der Puppe“).
- *B1, RSR bewegt selbst* (eigener Hook auf die Gehsteuerung wie BossMods `MovementOverride`, oder Tasten senden):
  - Stärke: wirkt ohne BossMod.
  - Schwächen: RSR hat keine Gefahrenkarte; ein Schritt über die Grenze kann in eine Fläche führen oder unter Pyretic
    schaden. Der Weg reicht unbegrenzt bis um das Ziel herum; ein Treffer durch den Schritt wird nicht erkannt;
    Sondermodi (Stillstand, Fehlleitung) sind nicht abgedeckt. Der Schritt bricht Zauber und Kanäle (Iaijutsu, Harpe,
    Communio, Meditate; Ten Chi Jin endet laut Wirktext nicht durch Bewegung, Job-Guide, Patch 7.5). Er kämpft gegen
    BossMods KI und gegen seine eigene Bewegungstaste. Dazu eine Signatur, die nach einem Patch eine falsche Funktion
    treffen kann, eine Verkettung mit BossMods eigenem Hook und eine Nachbildung seiner Eingabeprüfung.
  - Bedrohung: seine Vorgabe, nichts zu empfehlen, was ihn für Schaden aus einer sicheren Position holt; Konzept 03,
    „Anforderungen und tragende Annahmen (Blickwache)“, B6 („Die Blickwache dreht, bewegt aber nie“).
  - Bilanz: verworfen. Jede dieser Lücken ist in BossMods `MovementOverride` und `NormalMovement` gelöst; B1 baute nach,
    was in seinem Spiel schon läuft, mit eigenem Absturzrisiko.
- *B2a, BossMods KI:* bewegt, wenn er sie einschaltet; dann folgt sie RSRs Seite (`FollowRSRDesiredPositional`,
  „Wer sie liest“).
- *B2b, BossMods „Automatic movement“, von RSR nur im Fenster der Seite eingeschaltet:* Gewählt.
  - Stärken: Gefahrenkarte und Wegsuche von BossMod; Sondermodi (Pyretic, Stillstand, Rückstoß) über „Special“;
    Fehlleitung und Vorrang seiner Taste in BossMods Hook; das Ziel ist das nächste Stück der Seite mit 0,5 y Puffer –
    ein Weg um die Kante, nicht um das Ziel. [Schätzung: BossMods Wegsuche nimmt das nächste Feld höchsten Werts, also
    den kürzesten Weg in die Seite.]
  - Schwächen: Nur mit BossMod; steht eine eigene Voreinstellung von ihm aktiv, fasst RSR sie nicht an (dann N). Im
    Fenster weicht BossMods Wegsuche auch Flächen aus – eine Bewegung aus der Gefahr, nie in sie, soweit BossMods Karte
    die Gefahr kennt („Tragende Annahmen“, T3).
  - Bedrohung: BossMod ändert Namen von Modul, Spur oder Option; dann lehnt `Presets.Create` ab, die Spur schreibt es
    einmal, und es gilt N.
- *B3, RSR schärft Seite und True North und misst das Urteil des Spiels:* gebaut, gilt neben jeder Variante; im
  Einzelnen unter „Seine Vorgabe: an der Grenze minimal „zittern“, damit er für die Rotation immer richtig steht“.
- *B4, nur Anzeige:* zeigt, bewegt nicht. Avarice gibt es schon und liest RSRs Seite; RSR baut keine eigene.

**Seine Vorgabe: an der Grenze minimal „zittern“, damit er für die Rotation immer richtig steht** (sein Vorschlag vom
15.11.2026, seine Vorgabe seit dem 19.11.2026, A926)

Die Optionen stehen unter „Bewegung in die Seite über BossMods Bewegungsmodul“, *Optionen*; hier B2 und B3 im Einzelnen.
Rückbau von B3: nichts wird gespeichert; ohne die Teile gilt N.

- *B2 (B2a und B2b), BossModReborn bewegt:*
  - Stärke: genau seine Vorgabe. Das Modul geht nur bis in die Seite – mit „Stand at positional edges" bis an die Kante,
    mit dem Puffer, den RSR setzt, 0,5 y darüber hinaus –, und nur wo BossMods Karte den Platz als sicher führt
    („Tragende Annahmen“, T3).
  - Schwäche (a), ohne B3a: Unter True North und vor einem Ziel ohne Positional meldet RSR eine Seite.
    - BossMods KI prüft True North nicht (`AIBehaviour`, nur das Modul prüft es) und läuft umsonst.
    - Avarice zeigt eine Seite, die nichts bringt.
  - Schwäche (b): Genau an der Kante kann eine kleine Drehung des Ziels zwischen Drücken und Urteil die Seite kippen.
    Ob das vorkommt, ist unbelegt; B3b misst es.
- *B3, RSR schärft Seite und True North* (gebaut) – beseitigt B2(a), macht B2(b) messbar und steuert nach:
  - *B3a:*
    - `DesiredPositional` meldet keine Seite, solange True North den nächsten GCD noch deckt oder das Ziel kein
      Positional hat. Der Wert wird jeden Frame neu bestimmt, nicht nur beim Wechsel des GCD.
    - `CanHitPositional` gilt unter True North für beide Seiten; die Wahl nach Stellung folgt dann der Reihenfolge der
      Rotation.
  - *B3b, Urteil des Spiels* (`PositionalWatch`):
    - Gemessen wird beim Drücken jeder positionalen Aktion, auch seiner eigenen: gebrauchte Seite, Abstand zur Grenze
      in Grad, True North.
    - Das wird mit dem Bonus aus dem Schadenseintrag verglichen.
    - Die Bonuswerte lernt RSR selbst, ohne Tabelle, je Aktion, Kombostand und Stufe:
      - Ein Wert unter True North oder tief in der richtigen Seite (näher an ihrer Mitte als an der Grenze) ist ein
        Treffer.
      - Ein Wert tief in der falschen Seite ohne True North ist ein Fehlschlag.
      - Ein Wert in beiden Mengen urteilt nicht.
  - *B3c, Unsicherheitsband:*
    - Urteilt das Spiel gegen RSRs Messung, wächst ein Band auf diesen Abstand zur Grenze. Das gilt für einen
      Fehlschlag mit richtiger Messung ebenso wie für einen Treffer mit falscher.
    - Steht der Spieler für den nächsten GCD auf der richtigen Seite, aber innerhalb des Bands, wirft RSR True North
      nur bei vollen Ladungen. Eine Ladung bleibt so für die Mechanik.
    - Das Band gilt bis zum nächsten Gebietswechsel.
  - Stärken: kein Lauf umsonst, Treffer werden messbar, die Kante wird sicherer.
  - Schwäche: B3c verbraucht eine Ladung, die sonst bis zur Aufladung stehen bliebe. Der Puffer sinkt von 2 auf 1, bis
    sie zurück ist.
  - Bedrohung: Ein Ausreißer – das Ziel dreht genau beim Drücken – weitet das Band für das Gebiet. Preis: True North
    bei vollen Ladungen öfter als nötig, nie die letzte Ladung.
- Abgleich: Sein Ziel ist „immer richtig stehen". B2 bewegt, B3 sorgt dafür, dass die Bewegung nur kommt, wo sie
  etwas bringt, und dass ein Fehlurteil an der Kante True North auslöst. Keine stille Verengung: Ohne BossMods
  Bewegung bleibt die Wahl nach Stellung, True North und B3c.

**Sein Hinweis (15.11.2026): True North, wenn der Platz durch Gefahren belegt ist**
- So wirkt die Regel. Steht er im letzten Webfenster nicht auf der Seite des nächsten GCD, wirft RSR True North,
  solange eine Ladung da ist – ob die Fläche dort belegt ist oder aus einem anderen Grund.
- *Gegenthese:* Ladungen für belegte Flächen aufheben und ohne Gefahr nicht werfen (wie WrathCombos Ladungsrückhalt).
  Kampfbeispiel, DRG ohne Bewegung durch die KI:
  - Ohne Rückhalt: einmal ohne Gefahr zu spät, True North geht von 2 auf 1. Dann belegt eine Fläche den Rücken 12 s
    lang; True North deckt 10 s, ein GCD verfehlt.
  - Mit Rückhalt: der erste GCD verfehlt, die Fläche wird mit zwei Ladungen gedeckt.
  - Beide Wege kosten einen Fehlschlag. Der Rückhalt gewinnt nur bei einer Gefahr, die kurz nach einem Fehlwurf kommt
    und länger dauert als eine Wirkdauer. Er verliert in jedem Fall, in dem keine Gefahr folgt.
- Bilanz: Ausgleich, kein Gewinn; verworfen. Mit BossMods KI gibt es den Fall ohne Gefahr kaum, weil sie ihn vor dem
  letzten Webfenster hinstellt.

**Messung an der Puppe (seine Spur, 19.11.2026, Living Memory; A926)**
- Weder BossMods KI noch eine Voreinstellung mit „Automatic movement“ war aktiv: Er stand still auf der Diagonale
  hinten, 0,2° in der Flanke. Ohne `PositionalMove` bewegt ihn niemand.
- *Am Quelltext (BossModReborn 8d5ff8e21, 15.11.2026):*
  - „Goes to specified positional“ (`GoToPositional`) legt nur ein Zielgebiet in die Hinweise (`GoalZones`), mit einem
    Kantenpuffer von 0, 0,5, 1,5 oder 3 y. Bewegt wird daraus von einem von zwei Wegen: der KI (`AIController`) oder dem
    Modul „Automatic movement“ (`NormalMovement`, Ziel „Pathfind“), das ohne KI läuft, solange es in der aktiven
    Voreinstellung (Preset) steht.
  - Andere Plugins steuern Voreinstellungen über IPC: `Presets.Create`, `Presets.SetActive`, `Presets.ClearActive`,
    `Presets.GetActive`, `Presets.AddTransientStrategy`.
- Monk: Demolieren (Demolish, Action 66) zehnmal im Abstand von 17,6 bis 37 s, sechsmal mit True North (Treffer, 14 %)
  und viermal ohne (0 %, verfehlt); Tigerpeitschenhieb (Pouncing Coeurl, Action 36947) bei +0,2° stets Treffer. True
  North lädt eine Ladung je 45 s; bei diesem Abstand bleibt fast jedes zweite Demolieren ohne Ladung.
- Samurai: an derselben Stelle −0,1° vor der Flanke. Gekko bei +0,1° hinten stets 61 %; Kasha ohne True North dreimal
  56 % gegen 61 % mit – verfehlt, aber als „unknown“ gelesen.
- *Geometrie bestätigt:* Beide Urteile des Spiels stimmen mit RSRs Grenze überein (45°, Mitte zu Mitte): 0,2° in der
  Flanke gilt als Flanke, 0,1° hinten als hinten. Die Grenze des Spiels liegt an dieser Stelle also höchstens 0,2°
  neben RSRs; die drei anderen Grenzen und andere Ziele sind damit nicht gemessen. `ShouldAddPositional`
  (`FindEnemyPositional`, cos 45°) und `PositionalWatch` (`SideMargin`) messen dieselbe Grenze. True North fehlte
  allein an den Ladungen.
- Die Lernregel (B3b) urteilt nur über Drücke „tief“ in einer Seite; an der Kante blieb das Band 0,0°.

**Gegenthesen zur Bauart und ihre Antwort**

| Gegenthese | Antwort |
|---|---|
| E1 Weg unbegrenzt | BossMods Ziel ist die nächste Stelle der Seite; Weg und Ort prüft seine Wegsuche. Nicht behoben: Ein Höchstweg fehlt („Was gilt“, „Kein Höchstweg“) |
| E2 schädlicher Fehlschlag nicht erkannt | Treffer im Fenster zählt als Fehlschlag (Selbstkontrolle) |
| E3 Stillstand, Fehlleitung fehlen | BossMods „Special“ und sein Hook decken sie |
| E4 nur Endpunkt geprüft | BossMods Wegsuche plant über die Karte |
| E5 Signatur nach Patch | kein eigener Hook |
| E6 Modul und Schnittstelle übersehen | Grundlage der Bauart (B2b) |
| E7 Verkettung der Hooks | kein eigener Hook; KI und fremde Voreinstellung gehen vor |
| E8 Ein Urteil der Lernregel an der Grenze täuscht unter Buffs | Die Lernregel urteilt nur tief in einer Seite („Lernregel (B3b)“) |
| E9 Ein abgebrochenes Fenster zählte als Fehlschlag | Nur Verfehlen auf der Seite und Treffer im Fenster zählen |
| E10 Das Fenster hinge am vorigen positionalen Druck | Es hängt am nächsten GCD |
| E11 Trick Attack | positionaler oGCD hält das Fenster zu |
| E12 Abstand aus falschem Maß | Kantenpuffer 0,5 y wie BossMods Option (bei 5 y Abstand 5,7°). Eine Drehung des Ziels über den Puffer hinaus verfehlt beim ersten Mal; erst danach deckt True North bei vollen Ladungen, weil das Band auf diesen Abstand gewachsen ist (B3c) |
| E13 Rückstoß im Schritt | BossMods „Special“ |
| E14 Eingabeprüfung | BossMods Hook |

**Falsifikation der Bewegung**
- (1) *Kein Defekt:* widerlegt am Mitschnitt (viermal Demolieren mit 0 %, dreimal Kasha mit 56 %; „Messung an der
  Puppe“).
- (2) *Option falsch:* nicht widerlegt, sondern begrenzt. BossMod bewegt ihn in eine Fläche, die es nicht kennt; die
  Selbstkontrolle stellt erst nach dem Treffer ab. Restpreis: ein Treffer je Ziel, zwei je Gebiet, in einer Fläche, die
  BossMods Karte nicht führt – in schweren Inhalten kann ein Treffer töten. Der Vergleich mit BossMods KI trägt nicht:
  Die KI schaltet er selbst ein, diese Bewegung ist ab Werk an. Die Hypothese steht als tragende Annahme T3.
- (3) *Ausgeliefert, nichts ändert sich – warum?* Eine der Voraussetzungen fehlt (BossMod fehlt oder lehnt die
  Voreinstellung ab, seine KI geht, eine eigene Voreinstellung ist aktiv, das Ziel dreht sich mit ihm), oder die
  Selbstkontrolle hat für das Ziel oder das Gebiet abgestellt – auch nach einem Treffer oder Verfehlen ohne Bezug zum
  Schritt („Selbstkontrolle“, Schwächen). Jeder Fall schreibt seinen Grund einmal in die Spur.

**Anforderungen (seine Vorgaben → Kriterium → Ort → Beleg → Messweg)**

| # | Vorgabe | prüfbares Kriterium | Ort | Beleg | Messweg |
|---|---|---|---|---|---|
| P1 | Minimale Bewegung in die richtige Stellung (15.11., 19.11.) | Ziel ist die nächste Stelle der Seite mit 0,5 y Puffer; nach dem Fenster keine Bewegung | „Was gilt“, Fenster | BossMod-Quelltext | „positional move: … pressed …° inside its side, true north no - hit“ |
| P2 | Sicherheit vor Schaden | Weg und Ziel aus BossMods Gefahrenkarte; kein Fenster unter seiner KI oder fremden Voreinstellung | Voraussetzungen | BossMod-Quelltext | „positional move: not now - <Grund>“ mit „BossMod's AI walks you in this fight“ oder „your BossMod preset <Name> is active“ |
| P3 | Kein Supergau, im Spiel lernen (14.11.) | nach einem Fehlschlag kein Fenster für das Ziel, nach dem zweiten im Gebiet keines | Selbstkontrolle | statisch | „positional move: stopped for this target/area - …“ |
| P4 | Seine Taste geht vor (Spielweise) | Eingabe von ihm überstimmt BossMods Bewegung | BossMods Hook | BossMod-Quelltext | – |
| P5 | Alle Nahkämpfer (Universell zuerst) | jeder GCD in `ActionPositional`; positionale oGCDs halten das Fenster | Fenster | Code | Zeilen bei MNK, SAM, DRG, RPR, VPR, NIN |
| P6 | Nichts, was ihn für Schaden aus einer sicheren Position holt (Spielweise), mit P1 als seiner Ausnahme | Bewegung nur an der Kante, mit Höchstweg; nur wo die Sicherheit des Schritts belegt ist | Fenster, Voraussetzungen | nicht erfüllt: kein Höchstweg („Kein Höchstweg“), kein Modul des Kampfes verlangt (T3) | – (offen, TODO, „Bewegung in die Seite: Höchstweg, Kampf ohne BossMod-Modul, Fehlschläge ohne Bezug zum Schritt“) |

P1 ist nur zum Teil erfüllt: Das Ziel ist die nächste Stelle der Seite, der Weg dorthin ist nicht begrenzt; der Messweg
zeigt die Ankunft, nicht das Stehenbleiben nach dem Fenster (T2). P4 hat keinen Messweg; offen (TODO,
„Bewegung in die Seite: Höchstweg, Kampf ohne BossMod-Modul, Fehlschläge ohne Bezug zum Schritt“).

**Tragende Annahmen**
- T1: Modul-, Spur- und Optionsnamen gelten in seinem BossMod wie in e124067 (16.12.2026). Prüfung: `Presets.Create`
  antwortet „false“, die Spur schreibt „BossMod refused the preset“.
- T2: Deaktivieren hält die Bewegung im selben Frame an. Bis BossModReborn 7.5.8.15 [Schätzung: BossMods Modul läuft nur
  aus der aktiven Voreinstellung]; ab 7.5.8.16 am Quelltext: `Presets.ClearActive` schaltet die von der Voreinstellung
  eingeschaltete KI aus und leert ihr Ziel im selben Aufruf (`SwitchToIdle`, `Controller.Clear`). Prüfung: unbelegt –
  keine Spurzeile misst die Stellung nach dem Fenster, und deshalb gibt es keine Vorhersage; offen (TODO,
  „Bewegung in die Seite: Höchstweg, Kampf ohne BossMod-Modul, Fehlschläge ohne Bezug zum Schritt“). Hält die Annahme
  nicht, bewegt BossMod ihn nach dem Fenster weiter („Absturz“ nennt die Folge für eine verbliebene Voreinstellung).
- T3: BossMods Karte führt die Gefahren am Weg. Sicher ist das nur mit dem Modul des Kampfes (Konzept 03,
  „Tödlicher Zähler: BossMod führt dich zur Heilung“: die Mechanik kennt nur das Modul); was die Karte ohne Modul
  enthält, ist unbelegt. Die Voraussetzungen verlangen kein Modul. Hält die Annahme nicht – neuer Inhalt, Sonderinhalt,
  Kampf ohne Modul –, führt das Fenster ihn für den Positionsbonus 0,5 y und mehr über die Kante, etwa in einen
  Rückenkegel; erst der Treffer stellt ab („Falsifikation der Bewegung“, 2). Prüfung: Spurzeile
  „positional move: stopped for this target - …“ nach einem Treffer im Fenster. Offen (TODO,
  „Bewegung in die Seite: Höchstweg, Kampf ohne BossMod-Modul, Fehlschläge ohne Bezug zum Schritt“).

**Wechselwirkungen**
- *Bewegungssperre beim Wirken (Konzept 03, „Bewegungssperre beim Wirken und die KI von BossMod“):* BossMods Gehen für
  Positionals fällt zwischen die GCDs. Die Nahkämpfer wirken kaum (Iaijutsu, Harpe); dort hält BossMod über
  `MaxCastTime`.
- *Blickwache (Konzept 03, „Anforderungen und tragende Annahmen (Blickwache)“):* Sie dreht und bewegt nicht. True North
  dreht nichts.
- *Avarice:* liest dasselbe Signal und zeigt unter True North keine Seite.

**Falsifikation von B3**
- *Kein Defekt:* B3a widerlegt die These am Code: Die KI lief unter True North umsonst (BossModReborn
  `AIBehaviour`). B3c ebenso: An der Kante bleibt ein Fehlurteil des Spiels ohne Antwort.
- *Option falsch:* Das Band lerne aus Zufall. Dagegen: Nur ein Urteil des Spiels gegen RSRs Messung weitet es, und es
  verbraucht nur Ladungen, die sonst stünden.
- *Ausgeliefert, nichts ändert sich – warum?* Wenn nie ein Bonuswert gelernt wird, weil er nie True North nutzt und
  nie tief in einer Seite steht. Dann bleibt das Band null und B3c wirkt nicht; B3a wirkt davon unabhängig. Die
  Spurzeile mit „unknown" zeigt den Fall.

**Messweg**
- Je positionale Aktion eine Spurzeile „positional: <Aktion> needs <Seite> …, <Abstand>° inside …, true north
  yes/no – hit/miss/unknown (bonus n%), band b°".
- Vorhersage `positional-learns` (A819): Nach einer Zeile mit True North und einem Treffer folgt für dieselbe Aktion
  eine Zeile „hit" ohne True North.

---

## Physische Fernkämpfer (BRD · MCH · DNC)

```mermaid
flowchart TD
    A[GeneralGCD] --> B[DoT / Ressourcen-Erhalt]
    B --> C[Burst-Fenster]
    C --> D{Gegneranzahl}
    D -- AoE --> E[AoE-Level-Kette]
    D -- ST --> F[ST-Level-Kette]
    E --> G[base.GeneralGCD]
    F --> G

    H[Gruppen-Mitigation] -.-> I{welche Aktion}
    I -- BRD --> J[Troubadour]
    I -- MCH --> K[Tactician]
    I -- DNC --> L[Shield Samba]

    style J fill:#36c,color:#fff
    style K fill:#36c,color:#fff
    style L fill:#36c,color:#fff
```

### Identisch in allen drei

1. **Gruppen-Minderung** (Troubadour/Tactician/Shield Samba) —
   dieselbe Rolle, dieselbe Dauer (15 s), dieselbe BMR-Auslösung (`BMRShouldRefreshBefore` vor Raidwide und
   Tankbuster). Die drei sind eine Familie: Die neue ersetzt die stehende, gleich von wem, und aufgefrischt wird nur,
   wenn keine der drei den angekündigten Treffer noch abdeckt (Konzept 08, „Eine fremde Minderung derselben Familie
   zählt wie die eigene", A592).
2. **Level-Ketten dominieren den Filler.**
3. **Kein Raise, keine GCD-Heilung; Second Wind in `HealSingleAbility` bei allen drei.**

### Wo die Gruppe auseinanderläuft

| | BRD | MCH | DNC |
|---|---|---|---|
| `HealAreaAbility` | – | – | **✓** (Curing Waltz, Improvisation) |
| `DispelAbility` | **✓** (Warden's Paean) | – | – |
| `MoveForwardAbility` | – | – | ✓ (En Avant) |
| `MoveBackAbility` | ✓ (Repelling Shot) | – | – |

Die Unterschiede folgen den Aktionen, die nur ein Job hat (Curing Waltz, Improvisation, Warden's Paean, En Avant,
Repelling Shot).

---

## Magische Fernkämpfer (SMN · RDM · PCT · BLM)

```mermaid
flowchart TD
    A[GeneralGCD] --> B{Phasen-/Zustandsautomat}
    B -- "BLM" --> C[Stufen: Haltung aus neutral, Fläche, Einzelziel, Bewegung]
    B -- "SMN" --> D[Bahamut / Phoenix / Solar]
    B -- "RDM" --> E[Mana-Balance]
    B -- "PCT" --> F[Motif / Muse]
    C --> G[Filler]
    D --> G
    E --> G
    F --> G
    G --> H[base.GeneralGCD]

    style C fill:#4a3,color:#fff
```

### Identisch in allen vier

1. **Addle-Sustain** über `UseAddle` (`ShouldSustainMitigationDebuff(StatusID.Addle)`, sonst Addle ohne Ziel-Status)
   in beiden Defense-Slots; derselbe Helfer beim Blaumagier (A943).
2. **Ein Zustandsautomat als Kern**, Filler nur als Rest.

### Wo die Gruppe auseinanderläuft

| | SMN | RDM | PCT | BLM |
|---|---|---|---|---|
| Automat liegt in | benannten Stufen (Konzept 04, „A4a · Zweige oberster Ebene zu benannten Stufen“) | `GeneralGCD` | benannten Stufen (ebenso) | benannten Stufen (`TryEnterStanceFromNeutral`, `TryAoeGCD`, `TrySingleTargetGCD`, `TryMovementFallbackGCD`; ohne Gegner in Reichweite `TryDowntimeMaintenance`) |
| `HealSingleGCD` | ✓ | ✓ | – | – |
| `RaiseGCD` | ✓ | ✓ | – | – |
| `MoveForwardGCD` | ✓ | – | – | – |

SMN, PCT und BLM gliedern ihren Automaten in benannte Stufen, RDM führt ihn in `GeneralGCD`. Der Unterschied ist
Ablauforganisation, nicht Job-Komplexität.

---

## Gruppenvergleich in einer Tabelle

| Gruppe | gemeinsame Makrostruktur | echte Abweichungen | unbegründete Abweichungen |
|---|---|---|---|
| Heiler | Kurzschluss → Sustain → Ressource → AoE → DoT → Filler | Eukrasia, Pet, Karten; Gelehrter ohne Pflege im Pull (Konzept 15, „V1: Vorbeugender HoT oder Schild auf den Tank im Pull“) | – |
| Tanks | Ressource → AoE/ST → Combo → Ranged-Fallback | – | Unverwundbarkeit an zwei Orten (Konzept 05, „Zwei Ebenen der Dispatch-Overrides“) |
| Nahkämpfer | Burst → Combo → AoE → Ranged-Fallback | Mudra, Formen, Positionals | – (DRG, MNK und VPR haben den Sprung zum Ziel im Countdown, 060b8fc82, „Der Sprung zum Ziel am Ende des Countdowns“) |
| Phys. Ranged | DoT/Ressource → Burst → AoE/ST | Tänze (DNC) | – |
| Mag. Ranged | Automat → Filler | Elementphasen | RDM führt den Automaten inline, die anderen drei in Stufen |
