# 04 · Umbau der Rotationsstruktur

**Leitfrage:** Welche strukturellen Umbauten am Rotationscode gelten, welche sind verworfen, und warum?

## Stand

Der strukturelle Umbau ist abgeschlossen. Umgesetzt sind A3, A2′, A4a, B1 und B3 bis B5; verworfen sind A1, A2, B2, die
Rollenebene und die Vereinfachung C1, deren Gates bleiben. Die Gründe stehen je Punkt.

| Punkt | Inhalt | Stand |
|---|---|---|
| A3 | Base-Call-Wächter in der CI | umgesetzt, `check_base_calls.py` in `build.yaml` (lokal im Pre-Push-Gate) |
| A2′ | Wächter gegen widersprüchliche Level-Prädikate | umgesetzt, `.github/tools/levelgates` vor jedem Build |
| A4a | Zweige oberster Ebene zu benannten Stufen | umgesetzt für BLU, PhantomDefault, PCT, SAM, SMN; MCH bewusst ausgelassen |
| A4b | Die Stufenliste gilt als Reihenfolge, nicht als Namensvorschrift | Konvention, angewandt |
| B1 | `SwiftRaisePending` | umgesetzt |
| B3 · B4 · B5 | Reprisal-Platzierung, Slot-Lücken der Schadensausteiler, MNK-Heilslot | umgesetzt (A7: 00bc9c6f, 4b3c9412) |
| C1 | DRG-Trait-Gates | Vereinfachung verworfen, Gates bleiben |
| A1 · A2 · B2 · Rollenebene | — | verworfen, Gründe in „Was ausgeschlossen wurde und warum“ |

**Reihenfolge nach Wirkbreite:** A wirkt auf alle Jobs, B auf eine Gruppe, C auf einen
Job. Später kommende Stufen setzen frühere voraus, nie umgekehrt.

## Strukturschwächen der Codebasis

Schwächen, die jede Rotation gleich trifft, mit ihrem Stand.

| # | Schwäche | Beleg | Stand |
|---|---|---|---|
| U1 | `GeneralGCD` ist Sammelbecken ohne Untergliederung | viele Zweige auf einer Ebene | behoben für BLU, PhantomDefault, PCT, SAM und SMN (A4a); MCH bewusst ausgelassen |
| U2 | Proaktive Logik steht in drei Methoden | Heiler-Sustain | keine Schwäche: Die Bedingung liegt in genau einem Helfer je Job; dreifach steht nur die Position, und die ist je Dispatch-Slot eine eigene Prioritätsaussage („Was ausgeschlossen wurde und warum“, A1) |
| U3 | Level-Ketten von Hand | 2 Schreibweisen, 1 realer Bug daraus | durch den Wächter A2′ geschlossen, auch mit `||` und fremdem Gate; die Ketten selbst bleiben (Konzept 03, „C1 · Level-Kette“) |
| U4 | Hook-Belegung ohne Regel | Dragoon und Viper ohne `CountDownAction` | geschlossen: beide tragen den Sprung zum Ziel am Pull (060b8fc82; Konzept 02, „Der Sprung zum Ziel am Ende des Countdowns“); die Slot-Lücken der Fernkämpfer und der Heilslot des Mönchs sind geschlossen (B4, B5); ohne eigenen Notfall sind Schnitter und Samurai, und das ist keine Lücke (Konzept 03, „Countdown und Notfallslot“) |
| U5 | Gleiche Rolle, verschiedene Orte | AoE-Schwelle an drei Orten (Konzept 03, C3) | erledigt (A391): die Schwelle steht an der AoE-Aktion; keine Laufzeitfrage (A325); die Platzierung der Reflexion ist vereinheitlicht (B3) |
| U6 | Kein Job kann sagen „ich bin fertig“ | jede Ebene muss `base.X` aufrufen; Vergessen oder Vertauschen (im Original neun Fälle, etwa `DefenseSingleGCD` → `base.DefenseAreaGCD`; Konzept 06, „3 · Was Fehlerbehebungen **in** Upstream-Code sind“) | Fehlerklasse durch den Wächter A3 in der CI geschlossen; die Kette selbst bleibt |

Bei U6 kompiliert ein falscher Methodenname im `base`-Aufruf (`return base.Methode(out act)`) und ist im Diff
unsichtbar; deshalb schließt ihn die CI-Prüfung A3 und nicht Sorgfalt.

## Prämissen

### Merge-Kosten sind ein Argument, kein Ausschluss

Upstream wird per Git in `main` und den Arbeits-Branch gemergt und danach inhaltlich ausgewertet: welche Verbesserung,
welche Fehlerbehebung, welche Erweiterung ein Commit bringt (Skill `upstream-sync`). Ein Umbau kostet deshalb
Konfliktauflösung an jeder umgebauten Zeile, die Upstream später ändert; im Konflikt kann eine Korrektur von Upstream an
der falschen Stufe landen oder verloren gehen, und die Rotation wirkt dann die alte Reihenfolge weiter. Dieser Preis ist
für die fünf A4a-Dateien angenommen, weil benannte Stufen die Reihenfolge prüfbar machen (A4a).

Merge-Kosten sind damit ein Argument, kein Ausschluss: Eine Ablehnung, die sich **nur** auf sie stützt, wäre gegen den
Nutzen des Umbaus abzuwägen. Die Ablehnungen in „Was ausgeschlossen wurde und warum“ tragen aus anderen Gründen.

### Generierte Artefakte werden nicht von Hand geändert

```
CustomRotation                     handgeschrieben, gemeinsam
      ↓
{Job}Rotation                      partial: eine Hälfte generiert, eine handgeschrieben
      ↓
{Job}_Reborn                       handgeschrieben, je Job
```

| Artefakt | Ort | Status |
|---|---|---|
| `public partial class WhiteMageRotation` (Gauge, Job-Helfer) | `RotationSolver/Rotations/<Rolle>/<Job>/<Job>Rotation*.cs` (seit Upstream c170c9cd5 im Ordner des Jobs neben seinen Rotationen) | handgeschrieben, eingecheckt |
| `public abstract partial class WhiteMageRotation : CustomRotation` (alle Aktionen, `AllBaseActions`, `AllTraits`) | `RotationSolver.SourceGenerators/Properties/Rotation.resx`, eine Klasse je Job | **generierter Text**, eingecheckt |
| Emission zur Compile-Zeit | `StaticCodeGenerator.GenerateRotations` | – |
| Erzeugung der resx | `RotationSolver.GameData/Program.cs` → `RotationGetter` | offline, **braucht den Ordner `sqpack` des Spiels**: als erstes Argument, über `FFXIV_GAME_PATH` oder an einem der Installationsorte, die `Program.ResolveSqpackPath` absucht |

> **Umgebaut wird handgeschriebener Code. Generierte Artefakte (`Rotation.resx` und
> alles, was der Source-Generator daraus emittiert) werden nicht von Hand geändert —
> sie werden vom nächsten Lauf von `RotationSolver.GameData` überschrieben, und der
> läuft hier nicht, weil er die Spieldateien liest.**

## A · Global (alle Jobs)

### A3 · Base-Call-Prüfung in der CI

`return base.FalscheMethode(out act);` kompiliert, ist im Diff unsichtbar und ruft die falsche Basismethode, sodass der
Slot die Aktionen eines anderen Slots wirkt. Im Original standen neun solche Overrides, etwa `DefenseSingleGCD` →
`base.DefenseAreaGCD` (Konzept 06, „3 · Was Fehlerbehebungen **in** Upstream-Code sind“). Die Prüfung verlangt, dass
jede `override bool X(...)` im `base.`-Aufruf nur `X` nennt; Ausnahmen stehen in einer Allowlist mit Begründung, deren
gewünschter Zustand leer ist. Dasselbe Skript meldet eine wirkungslose Guard-Schleife: eine `for`-, `foreach`- oder
`while`-Schleife, deren Rumpf nur `if (…) continue;` ist – mit oder ohne Klammern um den Rumpf und um das `continue` –,
sodass `continue` nur die eigene innere Schleife weiterzählt statt die äußere zu überspringen; die Form des Fehlers in
`ActionTargetInfo.GetCanTargets` (ebenda). Ein Selbsttest läuft vor jeder Prüfung und belegt je Prüfung beide Seiten:
die Fehlerform schlägt an, die richtige bleibt still. Kein Laufzeitcode.

### A2′ · Wächter gegen widersprüchliche Level-Prädikate

*Anforderung:* Kein Zweig einer Rotation, den keine Stufe von 1 bis 100 erreicht, bleibt unbemerkt. *Schaden ohne sie:*
Die Aktion darin fällt still nie; so ging Impact beim Rotmagier verloren (`!X.EnoughLevel && X.EnoughLevel`).

*Gebaut* (A1520): `.github/tools/levelgates` liest jede Datei unter den Rotationen mit dem C#-Parser und rechnet jede
Bedingung für jede Stufe durch. `X.EnoughLevel` ist ab der Stufe der Aktion wahr, darunter falsch; `X.CanUse` und
`X.Info.EnoughLevelAndQuest()` sind darunter falsch, darüber offen; der Vergleich mit `PlayerSyncedLevel()` ist bekannt;
alles andere ist offen. Damit folgt es `&&`, `||`, `!`, Klammern, `? :`, umschließenden Zweigen und einem `return` davor,
auch wenn das Gate eine andere Aktion prüft. Gemeldet wird:
- ein Zweig oder ein Teil einer Bedingung, den keine Stufe erreicht;
- eine Aktion, die nur unterhalb ihrer eigenen Stufe gefragt wird;
- eine Aktion, die eine Datei fragt, aber auf der Stufe, auf der sie gelernt wird, nirgends erreicht.

Eine Bedingung, die auf einer Stufe offen ist, gilt als erreichbar; die explizite Level-Klammer
`(X.EnoughLevel && …) || !X.EnoughLevel` und der Rückfall auf die kleinere Aktion schlagen deshalb nicht an. Die Stufen
stehen in `action_levels.json`, erzeugt aus dem Blatt `Action` des Spiels und in der CI dagegen gehalten
(`check_action_levels.py`), damit eine verschobene Stufe auffällt. Es läuft in `cloud_build.sh` vor dem Build, samt
Selbsttest beider Seiten.

*Befund des ersten Laufs (24.12.2026):* zehn tote Zweige, keiner mit Wirkung im Kampf, alle in Code von Upstream. Dazu
zwei Aktionen der fremden `RabbsBLM`, die sie erst auf Stufe 100 fragt: High Blizzard II, das sie darunter über Blizzard
II wirkt, und Triplecast, das es ab Stufe 66 gibt und das ihr darunter fehlt. Ob ihr Plan es dort braucht, entscheidet ihr
Autor; `BLM_Reborn` fragt Triplecast ab seiner Lernstufe. In den gepflegten Rotationen sind es fünf tote Zweige: dreimal
der Rückfallwert 0 für Despair unterhalb ihrer Stufe, obwohl der Zweig sie voraussetzt (`BLM_Reborn`); Raging Strikes auf Stufe 1, das es ab Stufe 4 gibt
(`BRD_Reborn`); Bow Shock ohne gelerntes Sonic Break, das früher gelernt wird (`GNB_Reborn`). Sie stehen mit Grund in
`known.json`: Sie zu löschen änderte nichts im Kampf und kostete bei jedem Merge eine Zeile. Ein Eintrag, den kein Befund
mehr braucht, schlägt an. Auf `main` meldet das Werkzeug nur: Dort kommt Upstreams Code an, bevor er bewertet ist.

*Optionen:* (0) die Suche nach demselben `X` in einer Bedingung ohne `||` – ließ Bedingungen mit `||` und fremdes Gate
offen; durch das Werkzeug ersetzt. (1) ein Ausdrucksparser in Python – ein zweiter C#-Parser neben dem des Compilers.
(2) gewählt: der Parser des Compilers. *Grenze:* Eine Stufe hinter einer Eigenschaft, einer Methode oder einer lokalen
Variablen (`OpoOpoUnlocked`) gilt als offen; ein toter Zweig dahinter bleibt ungemeldet.

### A4a · Zweige oberster Ebene zu benannten Stufen

Gemessen am 05.09.2026 (A7) lagen über alle 31 PvE-Rotationsdateien **1239** Zweige auf oberster Ebene, im `GeneralGCD`
Median 16 und Maximum 80 (BLU). Umgebaut sind die fünf Dateien mit dem größten Nutzen: BLU, PhantomDefault, PCT, SAM,
SMN. `GeneralGCD` ist dort ein Dispatcher über benannte Stufen; eingefügt wurden nur Methodengrenzen (208 eingefügte, 5
gelöschte, 0 verschobene Zeilen; je Datei eine gelöschte Zeile, Commits 4889395f, 157a9ad3, e6428c19, e07ceb4b,
672e92ee; A7). Die gelöschte Zeile ist in allen fünf `return base.GeneralGCD(out act);`; an ihrer Stelle steht
`|| base.GeneralGCD(out act);` als letztes Glied der Kette über die Stufen. Der Basisaufruf läuft damit wie vorher als
letzter und nur, wenn keine Stufe greift; es ist die einzige geänderte Anweisung, und sie wirkt gleich, Bedingung 3 hält
(am Code bestimmt 19.12.2026).

**MCH ist bewusst ausgelassen:** Ein `return base` mitten in der Kette bricht die
ganze Methode ab; in eine Stufe verschoben liefe die nächste weiter. Das ist keine
verhaltensgleiche Extraktion.

Die Abnahmebedingungen gelten **pro Datei**; MCH scheitert an Bedingung 2:

1. Keine Extraktion über eine Local hinweg, die vor und nach der Schnittgrenze gelesen
   wird — sonst zuerst die Local in die Stufe hineinziehen.
2. Jedes `return` in der extrahierten Region prüfen, das falsch liefern kann – `return false` ebenso wie
   `return base.…(out act)` oder ein anderer Aufruf: „Stufe greift nicht"
   (unkritisch) oder „Methode abbrechen" (braucht ein `out`-Flag). Im Zweifel Datei
   überspringen.
3. Reihenfolge der Zweige bleibt exakt erhalten; der Diff zeigt nur Methodengrenzen und keine geänderte Anweisung außer
   dem Basisaufruf, der vom `return` zum letzten Glied der Kette wird und dabei gleich wirkt.
4. CI-Build grün, die beiden Wächter laufen ohnehin mit.

Die übrigen Dateien bleiben ohne benannte Stufen: Ihr Nutzen ist kleiner als bei den fünf größten. Eine Grenze in
Zweigen ist nicht hergeleitet; die Zahl 15 vom 05.09.2026 trug keine Rechnung.

### A4b · Die Stufenliste ist eine Reihenfolge, kein Namensschema

| Stufe | Bedeutung |
|---|---|
| 0 | verlässt vor jeder Rotationslogik |
| 1 | rettet einen laufenden Zustand (Combo, Buff) |
| 2 | Overcap-Schutz / Ressourcenverbrauch |
| 3 | nur im Burst-Fenster |
| 4 | Ziel-Debuff aufrechterhalten |
| 5 | an Gegneranzahl gekoppelt |
| 6 | reihenfolge-/positionsgebunden |
| 7 | Standardaktion |
| 8 | kein Ziel / außerhalb Kampf |

Diese Liste ist eine Gliederung, keine Prioritätsaussage über alle Jobs. Welche Stufe vorgeht, legt jeder Job fest:
Gegen drei und mehr Gegner geht beim Dragoon die Flächen-Combo vor der Pflege des Ziel-Debuffs (The Balance, Dragoon
Basic Guide, wörtlich gelesen 17.12.2026:
„Once you have three or more targets, you should cycle through your Coerthan Torment combo and eschew all others“), bei
den Heilern die Fläche vor dem DoT, bei den Nahkämpfern die Combo vor der Fläche (Konzept 02,
„Gruppenvergleich in einer Tabelle“). Gemeinsam ist nur Stufe 0 (verlässt vor jeder Logik) und Stufe 8 (kein Ziel).
Ausgeschlossen ist eine feste Reihenfolge für alle, weil sie je Gegnerzahl und Rolle wechselt. **Der Name ist die
Information des Jobs.** `BLM_Reborn` zeigt es: Seine Helfer heißen `TryEnterStanceFromNeutral`,
`TryDowntimeMaintenance`, `TryMovementFallbackGCD`, `TryUsePolyglot` — `TryDowntimeMaintenance` sagt mehr als ein Name
der Taxonomie wie IceRecovery, und eine erzwungene Taxonomie würde die Datei verschlechtern. Beides in einen Bezeichner
zu zwingen wäre der Fehler; die Reihenfolge ist gemeinsam, der Name gehört dem Job.

Fork-eigener Code folgt der Konvention — `ShouldSustainMitigationDebuff`, `TrySustain…OnTank`, `UseAddle`,
`SwiftRaisePending` sind genau solche benannten Stufen mit Domänennamen.

## B · Gruppenebene

Kein B-Punkt führt eine neue Vererbung ein. B1 ist eine private Eigenschaft je Heilerdatei; B3 bis B5 ordnen Aktionen
den Slots zu.

### B1 · Heiler — `SwiftRaisePending` · umgesetzt

13 wortgleiche Kopien (gezählt am 20.08.2026) von
`(HasSwift || IsLastAction(SwiftcastPvE)) && SwiftLogic && MergedStatus.HasFlag(AutoStatus.Raise)` in vier Dateien →
eine private Eigenschaft `SwiftRaisePending` je Heilerdatei (ae51e6c3); wo sie gelesen wird, steht in Konzept 02,
„Heiler (WHM · AST · SGE · SCH)“. Was sie fragt, liegt auf `CustomRotation` (`RunningSwiftKeptForRaise`); je Datei bleibt nur
die Verknüpfung mit `SwiftLogic`, einer Option jeder Heilerrotation, die eine zentrale Fassung mitziehen müsste. Die Option ist als Name in der gespeicherten
Konfiguration ein Vertrag.

### B3 · Tanks — Reprisal-Platzierung · umgesetzt

Alle vier Tanks führen Reflexion in `DefenseAreaAbility` und in `DefenseSingleAbility` (00bc9c6f, A7). Wann sie am
Tankbuster zurückgehalten wird, regelt Konzept 08, „Gegner-Debuffs am Tankbuster und am Raidwide“.

### B4 · Physische Fernkämpfer — Slot-Mengen · umgesetzt

Die Lücken sind geschlossen (4b3c9412): Maschinist und Barde haben Second Wind in `HealSingleAbility`, der Tänzer
`DefenseSingleAbility` mit Shield Samba. Die übrige Belegung ihrer Slots führt Konzept 02,
„Physische Fernkämpfer (BRD · MCH · DNC)“.

### B5 · Melee — MNK-Heilslot · umgesetzt

Second Wind und Bloodbath stehen beim Mönch in `HealSingleAbility` (4b3c9412), nicht mehr in `HealAreaAbility`. Die
übrige Belegung seiner Slots führt Konzept 02, „Nahkämpfer (DRG · MNK · NIN · RPR · SAM · VPR)“.

## C · Jobebene

Nach der Zuordnung zu A4a bleibt von C ein einziger eigenständiger Punkt.

| Job | Punkt | Zuordnung |
|---|---|---|
| BLU · PhantomDefault · PCT · SAM · SMN | 80 / 33 / 32 / 27 / 23 Zweige (gezählt am 05.09.2026, A7) | A4a, umgesetzt |
| MCH | 23 Zweige (ebenso) | A4a, bewusst ausgelassen |
| DRG | `Trait.EnoughLevel`/`!Trait…`-Paare | Vereinfachung verworfen |
| DRG · VPR | `CountDownAction` nur mit dem Sprung zum Ziel | geschlossen (Konzept 02, „Der Sprung zum Ziel am Ende des Countdowns“) |
| RPR · SAM · WAR | kein `EmergencyAbility` in der Reborn-Datei | keine Lücke (Konzept 03, „Countdown und Notfallslot“) |

### C1 · DRG-Trait-Paare — der Fund, der die Vereinfachung blockiert

In `DRG_Reborn.cs` steht mehrfach dasselbe Muster:

```csharp
if (LanceMasteryIiTrait.EnoughLevel)  { if (HeavensThrustPvE.CanUse(out act)) return true; }
if (!LanceMasteryIiTrait.EnoughLevel) { if (FullThrustPvE.CanUse(out act))    return true; }
```

Die naheliegende Vereinfachung ist, die Gates zu streichen — `CanUse` prüft
`EnoughLevel` bereits selbst (`ActionBasicInfo.BasicCheck`). Soweit Combo und Reichweite reichen, wirkte die ordnende
Form gleich: Heavens' Thrust und Full Thrust haben dieselbe Vorgängeraktion und dieselbe Reichweite (xivapi, Action 84
und 25771, 17.12.2026), und `FullThrustPvE` wirkt ab Stufe 86 über `AdjustedID` Heavens' Thrust, keine
Vorgängeraktion.

**Entscheidung: Die Gates bleiben.** Grund ist die Einstellung je Aktion: Schaltet der Spieler Heavens' Thrust in der
Aktionsliste ab, fiele ohne Gate `FullThrustPvE` ein und drückte über `AdjustedID` doch Heavens' Thrust; seine
Einstellung wirkte nicht mehr (A7: „Gates redundant, schützen aber die Per-Aktion-Config“). Ausgeschlossen ist die
Streichung, weil sie diese Einstellung umginge. Wie `BaseAction.Use()` die Id auflöst, steht in Konzept 05,
„`AdjustedID`: der Griff und das Upgrade“.

## Was ausgeschlossen wurde und warum

**Eine Rollenebene in der Vererbung.** Ausgeschlossen, und der Grund ist unabhängig von
Merge-Kosten: Die Basisklasse `: CustomRotation` steht im **generierten** Teil der
`partial class`, und jeder Teil, der eine Basisklasse nennt, muss dieselbe nennen (C#-Spezifikation, partielle Typen;
Fehler CS0263) — ein `: HealerRotation` in der handgeschriebenen Hälfte ist deshalb ein Compilefehler. Sie zu ändern hieße,
`Rotation.resx` von Hand zu editieren, was der nächste Generatorlauf wortlos
überschreibt; und neu erzeugen kann dieser Branch die resx nicht, weil der Generator
die hier fehlenden Spieldateien liest. Unabhängig davon leistet eine Rollenebene
nichts, was ein rollenbenannter Helfer auf `CustomRotation` nicht auch leistet.

**A1 — ein `SustainGCD`-Slot im Dispatch.** Weißmagier und Astrologe halten ihre Heilung über Zeit auf dem Tank
aufrecht (Regen, Aspected Benefic), jeder aus drei Methoden; Weiser und Gelehrter haben keinen solchen Zweig (Konzept
02, „Ähnlich, aber abweichend“). Ausgeschlossen, weil die drei Aufrufstellen **keine Duplikate** sind. Die *Bedingung*
liegt seit `6b40600` in genau
einem Helfer je Job; was dreifach dasteht, ist die **Position**, und die ist bewusst
verschieden:

| Methode | Position | Aussage |
|---|---|---|
| `GeneralGCD` | zuerst | Sustain schlägt Schaden |
| `HealSingleGCD` | nach reaktivem HoT, vor der Direktheilung (beim Weißmagier Cure II) | Sustain schlägt Direktheilung, aber nicht den reaktiven HoT |
| `HealAreaGCD` | zuletzt | Sustain verliert gegen jede AoE-Heilung |

Drei Positionen sind drei Prioritätsaussagen. Ein zentraler Slot kann nur eine davon ausdrücken und löscht die anderen
beiden stillschweigend — Informationsverlust, nicht Entdopplung. Konkret: Zieht man den Sustain-Aufruf bei WHM aus
`HealSingleGCD` heraus, gewinnt Cure II diese GCD, und der Sustain verhungert wieder, sobald der Tank Schaden nimmt.
Deshalb führt „Strukturschwächen der Codebasis“ (U2) die Wiederholung nicht als Schwäche: Sie ist der Preis dafür, dass
ein Job seine Prioritäten pro Dispatch-Slot selbst setzen kann.

**A2 — `FirstUsable` statt Level-Ketten.** Ausgeschlossen an der Messung. Von **65** echten Aufstiegsketten in 16
Dateien (gezählt am 20.08.2026) sind nur **25** gleichförmig konvertierbar. Die übrigen 40 scheitern daran, dass die
Gate-Aktion oft eine **andere** ist als die gecastete (`!SummonIfritPvE… && RubyRuinPvE.CanUse`) und dass der
Prädikat-Typ innerhalb derselben Kette zwischen `EnoughLevel` und `Info.EnoughLevelAndQuest()` wechselt. Eine
Konvertierung der 25 gleichförmigen Ketten (gut ein Drittel) ersetzt *ein* Idiom durch *zwei* — das Gegenteil des Ziels
— und die Fehlerklasse bliebe an 40 Stellen bestehen. A2′ fängt sie ohne Produktivcode,
auch bei fremdem Gate und `||`.

**B2 — `TryRangedPull(out act)` für Tanks.** Ausgeschlossen, weil es nichts zu teilen
gibt: Die vier Endzweige stehen bereits in der minimalen Form, der einzige Unterschied
ist der Aktionsname, und der ist die eigentliche Information. Ein gemeinsamer Helfer
bräuchte je Job ein `protected override IBaseAction RangedPull => TomahawkPvE;` —
gleiche Zeilenzahl, ein zusätzliches abstraktes Mitglied auf `CustomRotation`, und beim
Lesen ein Sprung in die Basisklasse für eine Information, die vorher direkt dastand.

## Prüfmittel und Prüfgrad

| Ebene | Möglich | Nicht möglich |
|---|---|---|
| Statisch | Beide Wächter laufen in der CI und finden ihre Fehlerklassen in der beschriebenen Form (A3, A2′); A4a-Diffs zeigen, dass nur Methodengrenzen eingefügt wurden | A2′: eine Stufe hinter einer Eigenschaft, Methode oder Variablen |
| Kompilierung | CI | — |
| Laufzeit | — | — |

Alle Zahlen sind aus dem Code gezählt, alle Wirkungen statisch hergeleitet. Für A3, A2′, A4a und B1 genügt das, weil sie
verhaltensgleich sind. B3, B4 und B5 ändern das Verhalten im Kampf: Sie schließen je eine Lücke, in der vorher keine
Aktion fiel. Statisch belegt ist nur, dass die Aktion im Slot steht. Anforderungen, Abwägung und Falsifikation, wann sie
fällt, tragen die Konzepte der Regeln: für Reflexion Konzept 08, „Gegner-Debuffs am Tankbuster und am Raidwide“, für
Shield Samba Konzept 08, „Eine fremde Minderung derselben Familie zählt wie die eigene“, für Second Wind und Bloodbath
Konzept 02, „Identisch in allen sechs“ (Nahkämpfer) und „Identisch in allen drei“ (Physische Fernkämpfer). Second Wind
belegt einen Webe-Platz nur unter der Heilschwelle: Seine Aktionsprüfung verlangt im Kampf die vorhergesagte Gesundheit
unter `HealthSingleAbility` oder einen Zustand, der erst mit voller Gesundheit endet (`DoomHealStatus`;
`ModifySecondWindPvE` in `CustomRotation_Actions.cs`), und kein Aufruf in den Rotationen umgeht sie (am Code bestimmt
19.12.2026).
