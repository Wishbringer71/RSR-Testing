# 02 · Ablaufstruktur je Jobgruppe

Aufbauend auf `01-jobs.md`. Diese Ebene zeigt pro Gruppe, was **gleich**,
**ähnlich** und **unterschiedlich** ist. Hooks und Voreinstellungen der Tabellen am 16.12.2026 aus dem Code gemessen. Farbcode in allen Diagrammen:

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

1. **Raise-Kurzschluss ganz oben.** `SwiftRaisePending`, je Datei privat und gleichlautend (`SwiftLogic` ist eine Einstellung
   jeder Rotation)
   (jeder Heiler hat ihn zusätzlich in `HealSingleGCD` und `HealAreaGCD`). Der einzige Zweig, der die Methode verlässt, bevor
   irgendeine Rotationsentscheidung fällt.
2. **Reihenfolge AoE → DoT → Filler.** Ohne Ausnahme.
3. **Filler ist immer eine Level-Kette** (Glare/Malefic/Dosis/Broil).
4. **`CanHealSingleSpell`/`CanHealAreaSpell`** lesen dieselbe Methode, `base && GcdHealsAllowed(GCDHeal)`: Mit
   „Use GCDs to heal" aus gehen GCD-Heilungen, wenn kein anderer Heiler lebt oder ein Mitglied in der kritischen Klasse
   steht – die universelle Schicht, der jede strategische Rückhaltung weicht (Konzept 08, A360). Paladin, Rotmagier und
   Beschwörer lesen sie ebenso, keiner trägt eine eigene Kopie (A360: die wortgleichen Kopien je Job ließen die
   Gefahrenausnahme aus).

### Ähnlich, aber abweichend

| | WHM | AST | SGE | SCH |
|---|---|---|---|---|
| Kurzschlüsse | 1 (Raise mit Swiftcast) | 1 | 1 | 1 |
| Sustain-Zweig in `GeneralGCD` | Regen | Aspected Benefic | **keiner** | **keiner** |
| Pflege auf dem Tank im Pull (`TryPullUpkeepOnTank`) | Regen | Aspected Benefic | Eukr. Diagnosis | **nicht gebaut** |
| Untergrenze der Pflege (nur darüber) | `RegenHeal` 0.3 | `AspectedBeneficHeal` 0.4 | keine | – |
| `GCDHeal`-Default | **true** | **true** | false | **true** |
| Ressourcenlogik in GeneralGCD | Lily | **keine** | Phlegma | MP-Schwelle |
| Zweistufiger Cast | nein | nein | **ja** (Eukrasia) | nein |
| Pet-Verwaltung | nein | nein | nein | **ja** (Eos) |

Zu den Zeilen:
- *Kurzschluss:* Jeder Heiler hat nur den einen, Raise mit Swiftcast. Der Weißmagier hatte einen zweiten unter Thin
  Air; er wirkte Raise acht Sekunden lang hart, auch wo „Hard-cast raise" das Hartwirken abstellt (`NoHardCast`), und
  ist entfernt. Über das Hartwirken entscheidet allein der zentrale Pfad (Konzept 11; A401).
- *Sustain-Zweig:* Der Weise hat keinen eigenen. Ein Zweig, der die Barriere selbst als Erneuerungsgrund prüfte, legte
  Eukrasian Diagnosis im Pull alle paar Sekunden neu auf, weil Schaden sie verbraucht (A5); seine Barriere im Pull läuft
  über die gemeinsame Regel `TryPullUpkeepOnTank`. Der Gelehrte hat weder Zweig noch Pflege im Pull: Er hat keinen
  Sofortschild (Adloquium hat 2 s Wirkzeit), und Stehenbleiben ist erst am Ende des Wall-to-Wall vorgesehen (seine
  Präzisierung, Konzept 15, V1).
- *Untergrenze der Pflege:* Die Pflege fällt nur, solange der Tank über der Schwelle steht; darunter geht eine Heilung
  vor. Weißmagier 30 %, Astrologe 40 %. Der Weise hat keine Untergrenze, weil Eukrasian Diagnosis selbst der beste
  Sofort-GCD im Notfall ist (Konzept 15).
- *`GCDHeal` ab Werk:* Beim Astrologen an, weil „Heal over time against an enemy's damage over time“ den Schalter
  mitliest und neben einem zweiten Heiler sonst nie griffe (A433). Beim Weisen aus: Er hat keinen GCD-HoT, jene Regel
  liest den Schalter bei ihm nicht. Mit dem Schalter aus heilt der Weise neben einem lebenden zweiten Heiler per GCD
  nur ein Mitglied in der kritischen Klasse („Identisch in allen vier“, Punkt 4). Warum seine übrigen GCD-Heilungen
  dort ab Werk aus bleiben, begründet kein Archiveintrag; offen (TODO, „Weiser: ‚Use GCDs to heal‘ ab Werk aus“).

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
     ihn). Seit die Ausgaben unter ihrer Lohn-Schwelle auf dem Ziel bleiben („Ausgaben in der Fläche erst, wo sie
     mindestens so viel bringen“), ist die Combo bei zwei und drei Gegnern die GCD-Quelle für Feindseligkeit am
     zweiten Gegner.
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
4. **Kein Raise; GCD-Heilung nur beim Paladin** (Clemency, `HealSingleGCD`).
5. **Reflexion in Flächen- und Einzelabwehr** nach der zentralen Regel für Gegner-Debuffs
   (`ShouldSustainMitigationDebuff`); Paladin und Krieger haben sie in der Flächenabwehr wie Dunkelritter und
   Revolverklinge (00bc9c6f). Am Tankbuster wartet sie (`HoldReprisalForRaidwide`), wenn die eigene große Minderung
   oder Schutzwall läuft und ein Raidwide nach deren Ende und vor Reflexions Bereitschaft angesagt ist; sie weicht bei
   Gefährdungsklasse 1 (Konzept 08, „Gegner-Debuffs am Tankbuster und am Raidwide“; A244).
6. **Abtausch im Pull nach der eigenen Regel, nie auf einen Boss** (`HasOwnArmsLengthPullRule`): Abtausch mindert den
   Treffer nicht, der ihn auslöst; sein Wert ist die Verlangsamung der folgenden Angriffe eines Rudels. Die Pull-Regel
   zählt deshalb keine Bosse, und die zentrale Rückfallstufe wirkt ihn nur für Rotationen ohne eigene Pull-Regel
   (A236).

### Wo die Gruppe auseinanderläuft

| | PLD | WAR | DRK | GNB |
|---|---|---|---|---|
| `EmergencyAbility` | ✓ Reborn | ✓ Basisschicht (Holmgang) | ✓ Basis + Reborn | ✓ Basis + Reborn |
| `HealSingleGCD` | ✓ Clemency | – | – | – |
| `HealSingleAbility` | – | ✓ | ✓ | ✓ |
| `MyInterruptGCD` | ✓ | – | – | – |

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

Die Stufen der Krieger-Zeilen folgen dem Job-Guide: Inner Beast wird mit Stufe 54 zu Fell Cleave, Steel Cyclone
mit 60 zu Decimate, Chaotic Cyclone kommt mit 72, Inner Chaos mit 80. Zwischen 72 und 79 steht ein sicher kritischer
Direkttreffer gegen einen gewöhnlichen Treffer; der Vergleich aus den Wirktexten rechnet nur die Potenz. [Schätzung:
Mit dem Faktor eines kritischen Direkttreffers, rund 1,75, läge der Gleichstand dort bei zwei Gegnern.]

The Balance stimmt für den Krieger überein (Decimate und Chaotic Cyclone ab 4, Orogeny ab 3; Stand des Guides 7.4,
27.12.2025, an 7.5 nicht angepasst – die Rechnung aus den Wirktexten von 7.5 kommt auf dieselben Zahlen). **Im Kampf:**
Unter der Zahl der Tabelle bleiben Inner Release und die Blut-Ausgaben auf dem Ziel – bei zwei Gegnern Fell Cleave 580
statt Decimate 360, Inner Chaos 700 statt Chaotic Cyclone 400. Die Feindseligkeit auf dem zweiten und dritten Gegner
hält die Flächen-Combo: Sie läuft zwischen den Ausgaben weiter, trifft jeden Gegner und trägt zusätzliche
Feindseligkeit („Identisch in allen vier“, Punkt 3). *Preis:* Unter Inner Release gehen bis zu vier GCDs in Folge auf
ein Ziel (drei Fell Cleave und Inner Chaos). [Schätzung: Die Haltung und die Flächen-Combo davor und danach halten die
übrigen Gegner in dieser Zeit; gemessen ist es nicht.] Ab der Zahl der Tabelle gehen die Ausgaben in die Fläche.

**Nicht geändert:** Paladin – Holy Circle und Holy Spirit sind unter Divine Might (250/500) und Requiescat (350/700),
wo sie in der Rotation fallen, bei zwei Gegnern gleich stark; die Revolverklinge vergleicht so (A471; Fated Circle
300 gegen Burst Strike 420, ab 2). Die Abyssal Drain des Dunkelritters vergleicht schon so (A391).

### Feindseligkeit im Pull: die Revolverklinge gibt ihre Patronen in der Fläche aus

**Sachstand:** Im Pull wirkt die Revolverklinge ihre Einzelzielaktionen nur noch, wo die Fläche nicht mehr bringt
(A471): Eine Patrone geht auf Fated Circle statt Burst Strike, sobald dessen Gegnerzahl erreicht ist (ab Werk 2);
Gnashing Fang beginnt nicht, wenn Fated Circle drei oder mehr Gegner erreicht; Sonic Break fällt nicht bei sechs und
mehr, bei vier und fünf nur, wenn das Ziel nach seiner gemessenen Restzeit die ganze Wirkdauer des DoT lebt, bei drei
die halbe. Die Referenz (The Balance, Gunbreaker Basic Guide, Stand 17.12.2025 für Patch 7.4, wörtlich gelesen
17.12.2026) nennt: Fated Circle ab zwei Zielen, „Stop using Gnashing Fang on 3 or more targets",
„Use Sonic Break on up to 5 targets", bei vier Zielen nur mit voller, bei drei mit mindestens halber Wirkdauer. Die volle
Wirkdauer auch bei fünf Zielen zu verlangen ist eine eigene Ableitung: Was bei vier die volle Dauer braucht, braucht
sie bei fünf erst recht. *Nachrechnung an den Wirktexten von 7.5:* Die Gnashing-Fang-Kette bringt mit Continuation
2280 Potenz auf einem Gegner (440, 500, 560 und 220, 260, 300) in drei GCDs und einer Patrone; dieselben drei GCDs und
die Patrone bringen in der Fläche 680 je Gegner (Fated Circle 300, Fated Brand 120, Demon Slice 100, Demon Slaughter
160) und eine neue Patrone aus Demon Slaughter. Ohne die neue Patrone liegt der Gleichstand zwischen drei und vier
Gegnern (2040 und 2720 gegen 2280), mit ihr [Schätzung: Wert der Patrone ein Fated Circle mit Fated Brand abzüglich
des ersetzten Füll-GCD] bei drei, der Zahl der Referenz. Die Zahlen zu Sonic Break sind aus den Wirktexten nicht
hergeleitet; sie stehen als Zahlen der Referenz.

**Der Hinweis.** Ein Bekannter, von ihm weitergegeben (31.10.2026): Unter RSR (Upstream) erzeuge die Revolverklinge
bei Flächen und bei einzelnen Gegnern weniger Feindseligkeit als die anderen Tanks. Sein Zusatz, ebenfalls ein Hinweis
(31.10.2026): „gerade bei wall to wall pulls, wenn die gunblade in die gegnergruppe rennt, dauert es gefühlt länger,
dass sie bei allen gegnern aggro hat, als bei den anderen tankklassen. und beim weiterziehen zur nächsten gegnergruppe
scheint sie schneller wieder die aggro zu verlieren, wenn die damagedealer beim laufen schaden auf die gegner machen."
Der Teil „bei einzelnen Gegnern“ des Bekannten ist weder erklärt noch behoben: Am einzelnen Gegner folgt die
Feindseligkeit dem Schaden und der Haltung, und Royal Guard trägt denselben Wirktext wie die Haltungen der drei
anderen Tanks („Significantly increases enmity generation“, Job-Guide). Eine Ursache für diesen Teil ist nicht belegt;
offen (TODO, „Revolverklinge: Feindseligkeit unter Stufe 72 und am einzelnen Gegner“).

**Ursache am Code.** `GNB_Reborn.GeneralGCD` prüfte Burst Strike, die Gnashing-Fang-Kette (Gnashing Fang, Savage Claw,
Wicked Talon) und Sonic Break vor Fated Circle und der Flächen-Combo, ohne die Gegner zu zählen. Unter No Mercy – im
Pull fast immer gleich zu Beginn – gingen so [Schätzung: aus der Reihenfolge, nicht gemessen: fünf bis sechs von acht]
GCDs auf einen einzigen Gegner; die übrigen bekamen Feindseligkeit nur aus Double Down, Bow Shock und den
Rand-Treffern von Reign of Beasts. Eine Aktion auf ein Ziel erzeugt nur bei diesem Ziel Feindseligkeit. Die anderen
Tanks prüfen ihre Flächenversion zuerst und wirken sie ab ihrer Lohn-Schwelle („Ausgaben in der Fläche erst, wo sie
mindestens so viel bringen“); darunter hält ihre Flächen-Combo die Gegner, die zwischen den Ausgaben weiterläuft: Krieger Chaotic Cyclone und Decimate vor Inner Chaos und Fell Cleave,
Mythril Tempest vor Storm's Path; Paladin Holy Circle vor Holy Spirit, Prominence vor Royal Authority (seine
Atonement-Kette entsteht nur aus Royal Authority, die er im Pull nicht wirkt); Dunkelritter Quietus vor Bloodspiller,
Impalement vor Scarlet Delirium, Stalwart Soul vor Souleater. Die Revolverklinge war der Einzelfall der Gruppe, deshalb
sitzt die Korrektur in ihrer Rotation, nicht in der Tankschicht.

**Im Kampf.** Im Wall-to-wall-Pull trifft jede Patrone jetzt alle Gegner im Umkreis (Fated Circle und sein Folgeangriff
Fated Brand), und ohne Gnashing-Fang-Kette bleiben die GCDs auf der Flächen-Combo: Die Gegner, an denen die Damage
Dealer ziehen, bekommen von der Revolverklinge laufend Feindseligkeit, beim Hineinlaufen wie beim Weiterziehen. Gegen
zwei Gegner bleibt Gnashing Fang; gegen einen ändert sich nichts. Schaden: nach der Referenz die bessere Wahl, also kein
Preis. *Schwäche:* Die Gegner werden über Fated Circles Reichweite um die Revolverklinge gezählt; ein Rudel, das noch
heranläuft, zählt erst, wenn es dort steht – dann beginnt Gnashing Fang womöglich auf dem ersten Gegner und läuft zu
Ende. Gezählt wird bei jeder Wahl des nächsten GCD über die Zielsuche von Demon Slice (`EnemiesAroundMe`); ist es in
der Aktionsliste abgeschaltet oder steht „AoE usage“ auf Off, zählt die Rotation keinen Gegner und wirkt wie vorher.
Ist die Restzeit des Ziels unbekannt oder die Wirkdauer aus dem Wirktext nicht lesbar, fällt Sonic Break bei drei bis
fünf Gegnern wie ohne Zählung (`SonicBreakWorthIn`). *Bedrohung:* Wer die Gegnerzahl von Fated Circle hochsetzt, bekommt Burst
Strike länger, wie er es einstellt.

*Unter Stufe 72 (ohne Fated Circle)* zählt die Rotation die Gegner nicht, und es gilt die alte Reihenfolge: Burst
Strike (ab Stufe 30), Sonic Break (ab 54) und die Gnashing-Fang-Kette (ab 60) stehen vor der Flächen-Combo. In
stufensynchronen Dungeons bis Stufe 71 besteht das Fehlerbild des Hinweises damit fort. Der Schaden spricht dort
länger für die Kette als ab Stufe 72: ohne Continuation (Stufe 60–69) 1500 Potenz auf einem Gegner in drei GCDs gegen
130 je Gegner und GCD aus der Flächen-Combo, also 1170 bei drei und 1560 bei vier Gegnern; mit Continuation (Stufe
70–71) 2280 gegen dieselben Werte. Die Abwägung der Feindseligkeit auf allen Gegnern gegen diesen Schaden ist für
diese Stufen nicht getroffen; offen (TODO, „Revolverklinge: Feindseligkeit unter Stufe 72 und am einzelnen Gegner“).

---

## Melee (DRG · MNK · NIN · RPR · SAM · VPR)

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

1. **Feint-Sustain** über `ShouldSustainMitigationDebuff(StatusID.Feint)` in
   `DefenseAreaAbility` **und** `DefenseSingleAbility` — eine Zeile pro Stelle, zwölf Stellen gesamt; beim Ninja
   in der versiegelten `NinjaRotation`.
2. **Ranged-Fallback am Ende** (Piercing Talon, Writhing Snap, Harpe …); der Mönch hat keinen.
3. **`HealSingleAbility`** (Second Wind/Bloodbath) bei allen sechs.

### Wo die Gruppe auseinanderläuft

| | DRG | MNK | NIN | RPR | SAM | VPR |
|---|---|---|---|---|---|---|
| `CountDownAction` | ✓ (Sprung zum Ziel) | ✓ (mit Sprung zum Ziel) | ✓ | ✓ | ✓ | ✓ (Sprung zum Ziel) |
| `EmergencyAbility` | ✓ | ✓ | ✓ | – (keine job-eigene Notfallaktion) | – (keine job-eigene Notfallaktion) | ✓ |
| `HealAreaAbility` | – | **✓** (Earth's Reply, Mantra) | – | – | – | – |
| `HasOwnInterruptGate` | – | – | – | ✓ | – | ✓ |
| Combo-Form | if-Kette | Automat | if-Kette | if-Kette | if-Kette | switch |
| Trait-Duplikate (`if (X.EnoughLevel)` und `if (!X.EnoughLevel)`) | ✓ | – | – | – | – | – |

Der Mönch führt Second Wind und Bloodbath in `HealSingleAbility` (4b3c9412); `HealAreaAbility` trägt seine
Gruppenheilungen.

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
- *Geometrie:* Um die Mitte des Ziels liegen vier Sektoren zu 90°, bezogen auf seine Blickrichtung: vorn, zwei
  Flanken, hinten. Die Grenze hinten/Flanke liegt 45° neben der Rückseite. Gemessen wird von der Mitte des Ziels zur
  Mitte des Spielers. Belegt in vier Werkzeugen, übereinstimmend: RSR `FindEnemyPositional` (cos 45°), BossModReborn
  `AIHints.GoalSingleTarget` und `GoToPositional`, Avarice `Util` (90–135° Flanke, 135–180° hinten), Resonant. Dazu
  Gemeinschaftsquellen: Square-Enix-Forum („epicenter" des Zielkreises), akhmorning („Position = Mitte des Modells").
  Kein Spielblatt nennt den Winkel. An der Grenze hinten/Flanke der Trainingspuppe stimmt das Urteil des Spiels mit
  RSRs 45°-Grenze überein, gemessen bei 0,2° in der Flanke und 0,1° hinten („Messung an der Puppe“); die Grenze des
  Spiels liegt dort also höchstens 0,2° neben RSRs. Die anderen drei Grenzen und andere Ziele sind nicht gemessen.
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
    - *Rang gegenüber Verstärkungen* (Job-Guide, Patch 7.5): Eine Verstärkung der anderen Aktion geht der Stellung
      vor, wo sie mindestens den Positionsbonus bringt. Schnitter: Gibbet und Gallows 500, von der Seite 560,
      verstärkt 560, verstärkt von der Seite 620; jede gibt die Verstärkung der anderen. Steht er in der Flanke und
      trägt Enhanced Gallows, bringen zwei GCDs nach Stellung zweimal Gibbet = 1120, nach Verstärkung Gallows 560 und
      danach Gibbet 620 = 1180. Viper: Das Gift erhöht den Abschluss um 100, die Seite um 60 (340, von der Seite 400).
      Welche Seite der Abschluss braucht, legt der zweite Schritt der Combo fest – Hunter's Sting führt zu den beiden
      Abschlüssen von der Flanke, Swiftskin's Sting zu den beiden von hinten; der vergiftete Abschluss von der falschen
      Seite bringt 440, ein unvergifteter von der richtigen 400. Ninja: Aeolian Edge nur mit Kazematoi, Armor Crush nur
      unter vollen Stapeln (Konzept 14); die Stellung wählt nur dazwischen.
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
    (`= delegate { }`) überschrieb ihn; BossModReborn kannte dann nur die Seite von seinem Start [Schätzung: „Any“,
    weil dann kein GCD ansteht]. Andere Ereignisfelder mit eigenem Initialisierer gibt es im Fork nicht.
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
  - kein tödlicher Zähler läuft (dessen Bewegung hat Vorrang, Konzept 03, „Tödlicher Zähler“);
  - BossMods KI ist in diesem Kampf nicht gegangen (A990: ab ihrem ersten Ziel bis Kampfende, Konzept 03, „Tödlicher
    Zähler“);
  - kein Blick steht an (Konzept 13, Blickwache: im Standardmodus dreht Gehen die Figur; ob BossMods Bewegung die
    Blickrichtung hält, ist unbelegt);
  - kein Zwangsmarsch steht an (Konzept 13, „Blickrichtung halten vor einem Zwangsmarsch“);
  - keine andere Voreinstellung von ihm ist aktiv.
- *Im Fenster:* RSR legt einmal je Sitzung die Voreinstellung „RSR Positionals“ an („Automatic movement“: Ziel
  Pathfind; „Goes to specified positional“: Kantenpuffer 0,5 y), setzt deren Seite als vorübergehende Strategie auf die
  des GCD und aktiviert sie; am Ende des Fensters deaktiviert RSR sie wieder. Er bleibt danach stehen, wo er ist. Ab
  BossModReborn 7.5.8.16 führt BossMods KI die Voreinstellung aus und schaltet sich dafür selbst ein, nur für das
  Fenster; ihr Ziel zählt dann nicht als „die KI geht“ (Konzept 03, „Tödlicher Zähler“, „BossModReborn ab 7.5.8.16“,
  A1054). Mit BossMods „Use Rotation Solver Reborn's positional“ (`AIConfig.FollowRSRDesiredPositional`, ab Werk an;
  BossModReborn 7a157cc, 13.12.2026) nimmt das Modul statt der Strategie RSRs gemeldete Seite
  (`GoToPositional.Execute`); beide sind dieselbe, denn das Fenster nimmt seine Seite aus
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
- *Lernregel (B3b):* bleibt; eine Erweiterung an der Kante entfällt. Mit 0,5 y Puffer steht er nicht mehr an der
  Kante, und ein Urteil nach dem kleinsten gelernten Bonus täuscht, wo ein Buff die Potenz ändert (Kazematoi).

*Optionen (nach der unabhängigen Prüfung, A928):*
- *N, True North allein:* an der Puppe ohne Ladung bei fast jedem zweiten Demolieren („Messung an der Puppe“).
- *B1, eigener Hook auf die Gehsteuerung:* ausgearbeitet in A926, von der Prüfung angegriffen mit drei Befunden hoher
  Schwere: unbegrenzter Weg bis um das Ziel herum, keine Erkennung eines Treffers durch den Schritt, Sondermodi
  (Stillstand, Fehlleitung) nicht abgedeckt; dazu eine Signatur, die nach einem Patch eine falsche Funktion treffen
  kann, eine unfertige Verkettung mit BossMods eigenem Hook und Lücken in der Nachbildung seiner Eingabeprüfung. Jede
  dieser Lücken ist in BossMods `MovementOverride` und `NormalMovement` schon gelöst. Verworfen: Es baute nach, was in
  seinem Spiel schon läuft, mit eigenem Absturzrisiko.
- *B2a, BossMods KI:* bewegt, wenn er sie einschaltet; dann folgt sie RSRs Seite (`FollowRSRDesiredPositional`,
  „Wer sie liest“).
- *B2b, BossMods „Automatic movement“, von RSR nur im Fenster der Seite eingeschaltet:* Gewählt.
  - Stärken: Gefahrenkarte und Wegsuche von BossMod; Sondermodi (Pyretic, Stillstand, Rückstoß) über „Special“;
    Fehlleitung und Vorrang seiner Taste in BossMods Hook; das Ziel ist das nächste Stück der Seite mit 0,5 y Puffer –
    ein Weg um die Kante, nicht um das Ziel. [Schätzung: BossMods Wegsuche nimmt das nächste Feld höchsten Werts, also
    den kürzesten Weg in die Seite.]
  - Schwächen: Nur mit BossMod; steht eine eigene Voreinstellung von ihm aktiv, fasst RSR sie nicht an (dann N). Im
    Fenster weicht BossMods Wegsuche auch Flächen aus – eine Bewegung aus der Gefahr, nie in sie, soweit BossMods
    Karte die Gefahr kennt („Tragende Annahmen“, A3).
  - Bedrohung: BossMod ändert Namen von Modul, Spur oder Option; dann lehnt `Presets.Create` ab, die Spur schreibt es
    einmal, und es gilt N.

**Sein Vorschlag (15.11.2026): an der Grenze minimal „zittern“, damit er für die Rotation immer richtig steht**

Seit dem 19.11.2026 seine Vorgabe (A926). Optionen: N (nur Wahl nach Stellung und True North), B1 RSR bewegt selbst, B2
BossModReborn bewegt nach RSRs Seite, B3 RSR schärft Seite und True North und misst das Urteil des Spiels (gebaut), B4
nur Anzeige. Rückbau von B3: nichts wird gespeichert; ohne die Teile gilt N.

- *B1, RSR bewegt selbst* (die Gehrichtung ersetzen wie BossMods `MovementOverride`, oder Tasten senden):
  - Stärke: wirkt ohne BossMod.
  - Schwächen:
    - RSR hat keine Gefahrenkarte. Ein Schritt über die Grenze kann in eine Fläche führen oder unter Pyretic schaden.
    - Der Schritt bricht Zauber und Kanäle: Iaijutsu, Harpe, Communio, Meditate. Ten Chi Jin endet laut Wirktext
      nicht durch Bewegung (Job-Guide, Patch 7.5).
    - Er kämpft gegen BossMods KI und gegen seine eigene Bewegungstaste.
  - Bedrohung: seine Vorgabe, nichts zu empfehlen, was ihn für Schaden aus einer sicheren Position holt; Konzept 13,
    B6 („RSR dreht, bewegt aber nie").
  - Bilanz: verworfen; BossMods Bewegungsmodul leistet den Schritt ohne eigenen Hook („Bewegung in die Seite über
    BossMods Bewegungsmodul“, B1 dort).
- *B2, BossModReborn bewegt:*
  - Stärke: genau sein Vorschlag. Mit „Stand at positional edges" geht BossMod nur über die Kante, und nur wo der
    Platz sicher ist.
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
- *B4, nur Anzeige:* zeigt, bewegt nicht. Avarice gibt es schon und liest RSRs Seite; RSR baut keine eigene.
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
- Bilanz: Ausgleich, kein Gewinn; nicht gebaut. Mit BossMods KI gibt es den Fall ohne Gefahr kaum, weil sie ihn vor
  dem letzten Webfenster hinstellt.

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
- Monk: Demolieren zehnmal im Abstand von 17,6 bis 37 s, sechsmal mit True North (Treffer, 14 %) und viermal ohne (0 %,
  verfehlt); Tigerpeitschenhieb bei +0,2° stets Treffer. True North lädt eine Ladung je 45 s; bei diesem Abstand
  bleibt fast jedes zweite Demolieren ohne Ladung.
- Samurai: an derselben Stelle −0,1° vor der Flanke. Gekko bei +0,1° hinten stets 61 %; Kasha ohne True North dreimal
  56 % gegen 61 % mit – verfehlt, aber als „unknown“ gelesen.
- *Geometrie bestätigt:* Beide Urteile des Spiels stimmen mit RSRs Grenze überein (45°, Mitte zu Mitte): 0,2° in der
  Flanke gilt als Flanke, 0,1° hinten als hinten. Die Grenze des Spiels liegt an dieser Stelle also höchstens 0,2°
  neben RSRs; die drei anderen Grenzen und andere Ziele sind damit nicht gemessen. `ShouldAddPositional`
  (`FindEnemyPositional`, cos 45°) und `PositionalWatch` (`SideMargin`) messen dieselbe Grenze. True North fehlte
  allein an den Ladungen.
- Die Lernregel (B3b) urteilt nur über Drücke „tief“ in einer Seite; an der Kante blieb das Band 0,0°.

**Angriffe auf die Bauart (unabhängige Prüfung, A928) und ihre Antwort**

| Befund | Antwort |
|---|---|
| B1 Weg unbegrenzt | BossMods Ziel ist die nächste Stelle der Seite; Weg und Ort prüft seine Wegsuche. Nicht behoben: Ein Höchstweg fehlt („Was gilt“, „Kein Höchstweg“) |
| B2 schädlicher Fehlschlag nicht erkannt | Treffer im Fenster zählt als Fehlschlag (Selbstkontrolle) |
| B3 Stillstand, Fehlleitung fehlen | BossMods „Special“ und sein Hook decken sie |
| B4 nur Endpunkt geprüft | BossMods Wegsuche plant über die Karte |
| B5 Signatur nach Patch | kein eigener Hook |
| B6 Modul und Schnittstelle übersehen | Grundlage der Bauart (B2b) |
| B7 Verkettung der Hooks | kein eigener Hook; KI und fremde Voreinstellung gehen vor |
| B8 Lernregel mit Buffs | Erweiterung entfällt |
| B9 Abbruch als Fehlschlag | nur Verfehlen auf der Seite und Treffer im Fenster zählen |
| B10 Anker nur positionaler Druck | Fenster hängt am nächsten GCD, nicht am vorigen Druck |
| B11 Trick Attack | positionaler oGCD hält das Fenster zu |
| B12 Abstand aus falschem Maß | Kantenpuffer 0,5 y wie BossMods Option (bei 5 y Abstand 5,7°). Eine Drehung des Ziels über den Puffer hinaus verfehlt beim ersten Mal; erst danach deckt True North bei vollen Ladungen, weil das Band auf diesen Abstand gewachsen ist (B3c) |
| B13 Rückstoß im Schritt | BossMods „Special“ |
| B14 Eingabeprüfung | BossMods Hook |

**Falsifikation der Bewegung**
- (1) *Kein Defekt:* widerlegt am Mitschnitt (viermal Demolieren mit 0 %, dreimal Kasha mit 56 %; „Messung an der
  Puppe“).
- (2) *Option falsch:* nicht widerlegt, sondern begrenzt. BossMod bewegt ihn in eine Fläche, die es nicht kennt; die
  Selbstkontrolle stellt erst nach dem Treffer ab. Restpreis: ein Treffer je Ziel, zwei je Gebiet, in einer Fläche,
  die BossMods Karte nicht führt – in schweren Inhalten kann ein Treffer töten. Der Vergleich mit BossMods KI trägt
  nicht: Die KI schaltet er selbst ein, diese Bewegung ist ab Werk an. Die Hypothese steht als tragende Annahme A3.
- (3) *Ausgeliefert, nichts ändert sich – warum?* Eine der Voraussetzungen fehlt (BossMod fehlt oder lehnt die
  Voreinstellung ab, seine KI geht, eine eigene Voreinstellung ist aktiv, das Ziel dreht sich mit ihm), oder die
  Selbstkontrolle hat für das Ziel oder das Gebiet abgestellt – auch nach einem Treffer oder Verfehlen ohne Bezug zum
  Schritt („Selbstkontrolle“, Schwächen). Jeder Fall schreibt seinen Grund einmal in die Spur.

**Anforderungen (seine Vorgaben → Kriterium → Ort → Beleg heute → Messweg)**

| # | Vorgabe | prüfbares Kriterium | Ort | Beleg heute | Messweg |
|---|---|---|---|---|---|
| P1 | Minimale Bewegung in die richtige Stellung (15.11., 19.11.) | Ziel ist die nächste Stelle der Seite mit 0,5 y Puffer; nach dem Fenster keine Bewegung | „Was gilt“, Fenster | BossMod-Quelltext | „positional move: … pressed …° inside its side, true north no - hit“ |
| P2 | Sicherheit vor Schaden | Weg und Ziel aus BossMods Gefahrenkarte; kein Fenster unter seiner KI oder fremden Voreinstellung | Voraussetzungen | BossMod-Quelltext | „positional move: not now - <Grund>“ mit „BossMod's AI walks you in this fight“ oder „your BossMod preset <Name> is active“ |
| P3 | Kein Supergau, im Spiel lernen (14.11.) | nach einem Fehlschlag kein Fenster für das Ziel, nach dem zweiten im Gebiet keines | Selbstkontrolle | statisch | „positional move: stopped for this target/area - …“ |
| P4 | Seine Taste geht vor (Spielweise) | Eingabe von ihm überstimmt BossMods Bewegung | BossMods Hook | BossMod-Quelltext | – |
| P5 | Alle Nahkämpfer (Universell zuerst) | jeder GCD in `ActionPositional`; positionale oGCDs halten das Fenster | Fenster | Code | Zeilen bei MNK, SAM, DRG, RPR, VPR, NIN |
| P6 | Nichts, was ihn für Schaden aus einer sicheren Position holt (Spielweise), mit P1 als seiner Ausnahme | Bewegung nur an der Kante, mit Höchstweg; nur wo die Sicherheit des Schritts belegt ist | Fenster, Voraussetzungen | nicht erfüllt: kein Höchstweg („Kein Höchstweg“), kein Modul des Kampfes verlangt (A3) | – (offen, TODO) |

P1 ist nur zum Teil erfüllt: Das Ziel ist die nächste Stelle der Seite, der Weg dorthin ist nicht begrenzt; der
Messweg zeigt die Ankunft, nicht das Stehenbleiben nach dem Fenster (A2). P4 hat keinen Messweg.

**Tragende Annahmen**
- A1: Modul-, Spur- und Optionsnamen gelten in seinem BossMod wie in 8d5ff8e21. Prüfung: `Presets.Create` antwortet
  „false“, die Spur schreibt „BossMod refused the preset“.
- A2: Deaktivieren hält die Bewegung im selben Frame an. Bis BossModReborn 7.5.8.15 [Schätzung: BossMods Modul läuft
  nur aus der aktiven Voreinstellung]; ab 7.5.8.16 am Quelltext: `Presets.ClearActive` schaltet die von der
  Voreinstellung eingeschaltete KI aus und leert ihr Ziel im selben Aufruf (`SwitchToIdle`, `Controller.Clear`).
  Prüfung: unbelegt – keine Spurzeile misst die Stellung nach dem Fenster, und deshalb gibt es keine Vorhersage.
  Hält die Annahme nicht, bewegt BossMod ihn nach dem Fenster weiter („Absturz“ nennt die Folge für eine verbliebene
  Voreinstellung).
- A3: BossMods Karte führt die Gefahren am Weg. Sicher ist das nur mit dem Modul des Kampfes (Konzept 03, „Tödlicher
  Zähler“: die Mechanik kennt nur das Modul); was die Karte ohne Modul enthält, ist unbelegt. Die Voraussetzungen
  verlangen kein Modul. Hält die Annahme nicht – neuer Inhalt, Sonderinhalt, Kampf ohne Modul –, führt das Fenster ihn
  für den Positionsbonus 0,5 y und mehr über die Kante, etwa in einen Rückenkegel; erst der Treffer stellt ab
  („Falsifikation der Bewegung“, 2). Prüfung: Spurzeile „positional move: stopped for this target - …“ nach einem
  Treffer im Fenster. Offen (TODO, „Bewegung in die Seite: Höchstweg, Kampf ohne BossMod-Modul, Fehlschläge ohne
  Bezug zum Schritt“).

**Wechselwirkungen**
- *Bewegungssperre beim Wirken (Konzept 03):* BossMods Gehen für Positionals fällt zwischen die GCDs. Die
  Nahkämpfer wirken kaum (Iaijutsu, Harpe); dort hält BossMod über `MaxCastTime`.
- *Blickwache (Konzept 13):* Sie dreht und bewegt nicht. True North dreht nichts.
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

Die verbleibenden Unterschiede folgen den Aktionen, die nur ein Job hat (Curing Waltz, Improvisation, Warden's
Paean, En Avant, Repelling Shot). Was allen dreien zusteht, haben alle drei: Maschinist und Barde wirken Second Wind,
der Tänzer hat die Einzelabwehr mit Shield Samba (4b3c9412, A7).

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
| Automat liegt in | benannten Stufen (A4a) | `GeneralGCD` | benannten Stufen (A4a) | benannten Stufen (`TryEnterStanceFromNeutral`, `TryAoeGCD`, `TrySingleTargetGCD`, `TryMovementFallbackGCD`; ohne Gegner in Reichweite `TryDowntimeMaintenance`) |
| `HealSingleGCD` | ✓ | ✓ | – | – |
| `RaiseGCD` | ✓ | ✓ | – | – |
| `MoveForwardGCD` | ✓ | – | – | – |

SMN, PCT und BLM gliedern ihren Automaten in benannte Stufen (A4a), RDM führt ihn in `GeneralGCD`. Der Unterschied ist
Ablauforganisation, nicht Job-Komplexität.

---

## Gruppenvergleich in einer Tabelle

| Gruppe | gemeinsame Makrostruktur | echte Abweichungen | unbegründete Abweichungen |
|---|---|---|---|
| Heiler | Kurzschluss → Sustain → Ressource → AoE → DoT → Filler | Eukrasia, Pet, Karten; Gelehrter ohne Pflege im Pull (kein Sofortschild, Stehenbleiben erst am Ende des Wall-to-Wall, Konzept 15) | – |
| Tanks | Ressource → AoE/ST → Combo → Ranged-Fallback | – | Unverwundbarkeit an zwei Orten (Konzept 05) |
| Melee | Burst → Combo → AoE → Ranged-Fallback | Mudra, Formen, Positionals | – (DRG, MNK und VPR haben den Sprung zum Ziel im Countdown, 060b8fc82, `04`, „Der Sprung zum Ziel am Ende des Countdowns“) |
| Phys. Ranged | DoT/Ressource → Burst → AoE/ST | Tänze (DNC) | – |
| Mag. Ranged | Automat → Filler | Elementphasen | RDM führt den Automaten inline, die anderen drei in Stufen |
