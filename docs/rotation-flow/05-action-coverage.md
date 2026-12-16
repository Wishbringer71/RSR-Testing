# 05 · Aktions-Abdeckung — was die Jobs haben, was RSR davon benutzt

## Datenquelle

Die vollständige Aktionsliste liegt maschinenlesbar im Repo:
`RotationSolver.SourceGenerators/Properties/Rotation.resx` (eingecheckt) enthält für jede Jobklasse
jede Aktion mit Anzeigename,
Aktions-ID, Kategorie (Spell / Ability / Weaponskill / Limit Break), Jobliste
und **der Spielbeschreibung im Klartext**. Der Source-Generator emittiert
daraus zur Compile-Zeit die `abstract partial class {Job}Rotation`. Erzeugt
wird die Datei offline von `RotationSolver.GameData` aus den Spieldateien.

Damit ist der Abgleich „was hat der Job" gegen „was benutzt RSR" nicht
geschätzt, sondern gezählt.

## Methodik und ihre Fallstricke

Die Zahlen im Abschnitt „Zahlen" (Zählung vom 05.09.2026, Archiv #69) gelten unter drei Regeln, die diese Art Messung braucht. Alle drei
sind Scoping-Fragen derselben Art, und jede von ihnen verfälscht das Ergebnis in eine
andere Richtung:

| Regel | Warum | Ohne sie |
|---|---|---|
| Verwendung nur in den Rotationen der Jobordner zählen (`layout.shipped_rotation_files`, fremde dazu) | Außerhalb stehen **Deklaration** (Source Generator) und Einstellung der Aktion (`Modify…PvE` in `{Job}Rotation.cs`), keine Verwendung | Jede Aktion mit eigener Einstellung gilt als benutzt, auch wenn keine Rotation sie ruft |
| Bewegungserkennung über den Wortstamm, nicht das Wort | Die Aktionstexte schreiben „Rush**es** to a target" | SAM Gyoten, PLD Intervene, DRG Elusive Jump fehlen |
| Dispatch-Overrides auf **beiden** Ebenen suchen | Die handgeschriebenen Basic-Partials überschreiben teils selbst | SGE erscheint als Lücke, obwohl Icarus längst verdrahtet ist |

Die dritte Regel ist zugleich ein inhaltlicher Befund, siehe „Zwei Ebenen der Dispatch-Overrides": Die
Verdrahtung liegt nicht überall auf derselben Ebene, und wer nur eine davon liest,
meldet Lücken, die keine sind.

## Zahlen

Zählung vom 05.09.2026, vor dem Beastmaster: Seine Aktionen kamen danach in die Datenquelle und sind hier nicht
gezählt.

| | |
|---|---|
| Jobklassen mit generierten Aktionen | 22 |
| PvE-Aktionen gesamt | **1076** |
| davon in der Hauptrotation des Jobs verwendet | **879** |
| nur in einer ExtraRotation verwendet | 20 |
| nirgends verwendet | **177** |

## Warum „ungenutzt" meist kein Fehler ist

Die 177 zerfallen fast vollständig in Klassen, in denen Nichtverwendung
richtig ist:

| Klasse | Anzahl | Warum korrekt |
|---|---|---|
| Limit Breaks | 63 | RSR setzt PvE-Limit-Breaks nur ohne anderen Spieler in der Gruppe (A628), über die Stufe, die das Spiel nennt (`LimitBreak1` bis `LimitBreak3`), nicht über die Aktion je Job (Konzept 03, „Limit Break allein“) |
| Pet-/Automaton-Aktionen | 49 | Beschreibung sagt selbst „cannot be assigned to a hotbar" — SMN-Demi-Angriffe, MCH-Queen, SCH-Faerie |
| Stance-Abbruch (`Release*`) | 4 | RSR bricht Tank-Stances nicht ab |
| Morph-Platzhalter | 3 | VPR `SerpentsTail`/`Twinfang`/`Twinblood` — „Changes to … when requirements are met"; RSR ruft die Zielaktion |
| Rest | 74 | s. u. |

### `AdjustedID` erklärt den größten Teil des Rests

`BaseAction.Use()` castet nicht die deklarierte ID, sondern
`adjustId = AdjustedID` (Eigenschaft `BaseAction.AdjustedID`, gelesen in `Use()`), und das ist
`ActionManager->GetAdjustedActionId(ID)` — die vom **Spiel** aufgelöste
Ersetzung. Ausnahme sind Aktionen auf einen Bodenpunkt: Dort wirkt `Use()` die deklarierte `ID` und bricht ab, wenn
das Spiel sie ersetzt hat (`BaseAction.Use()`, Zweig `TargetInfo.IsTargetArea`).

Daraus folgt: **die Basisaktion ist der Griff, das Upgrade löst das Spiel
auf.** `ArtOfWarPvE.CanUse()` feuert ab Stufe 82 Art of War II. Deshalb ist es
richtig und nicht lückenhaft, dass `ArtOfWarIiPvE`, `HighFireIiPvE`,
`HighBlizzardIiPvE`, `DosisIiPvE`/`DosisIiiPvE`, `PhlegmaIiPvE`/`PhlegmaIiiPvE`,
`DyskrasiaIiPvE`, `JoltIiPvE`/`JoltIiiPvE`, `GyofuPvE` und
`ShadowOfTheDestroyerPvE` nirgends vorkommen.

**Die echte Fehlerklasse liegt woanders**, und der Fork hat sie schon zweimal
getroffen: nicht die *Aktion*, sondern die **Annahme über sie** veraltet mit
dem Upgrade. Der Status heißt nach dem Upgrade anders (Thunder → High Thunder),
die Potenz ändert sich, die Combo-Bedingung kann sich
ändern. Wer nach `X` sucht, findet solche Fehler nicht; wer nach „Statusliste
neben `X.CanUse` vollständig?" sucht, schon.

Dieselbe Erkenntnis trifft die level-gestaffelten Ketten: wo SCH sechs Zweige
zwischen `RuinPvE`/`BroilPvE`/`BroilIiPvE`/`BroilIiiPvE`/`BroilIvPvE`
unterscheidet, tut das Spiel dasselbe von allein. Entbehrlich werden die Ketten dadurch nicht ohne Weiteres: Sie
unterscheiden sich vom ungegateten Aufruf, sobald `CanUse` der höheren Stufe aus einem anderen Grund als dem Level
scheitert. Für DRG ist die Vereinfachung deshalb verworfen (Zielkonzept, C1).

## Zwei Ebenen der Dispatch-Overrides

Dispatch-Overrides liegen in **zwei** Schichten, ohne erkennbare Regel:

| Ebene | Beispiele |
|---|---|
| `RotationSolver/Rotations/<Rolle>/<Job>/{Job}Rotation.cs` (handgeschriebene Hälfte) | NIN `MoveForwardAbility`, SGE `MoveForwardAbility`, WAR `MoveForwardAbility`/`MoveForwardGCD`/`EmergencyAbility`, DRK/GNB `EmergencyAbility` (Invuln) |
| `RotationSolver/Rotations/<Rolle>/<Job>/{Job}_Reborn.cs` | alle übrigen — SAM, RPR, MNK, VPR, DRG, PLD, DRK, DNC, RDM, PCT, BLM |

Konkrete Folge, nicht nur Kosmetik:

- **Invulnerability** ist bei DRK, GNB und WAR in der Basisschicht verdrahtet
  (`EmergencyAbility`, gegated auf `Service.Config.HealthForDyingTanks`), bei
  **PLD** dagegen in `PLD_Reborn.EmergencyAbility` mit eigener Logik. Welche Aktion
  die Unverwundbarkeit ist, nennt für alle vier die Basisschicht (A255)
  (`Invulnerability`), und der Tankwechsel liest daraus, ob sie noch retten kann. Die reaktive Unverwundbarkeit hat
  zwei Gates: beim PLD `HallowedWithCover`, daneben bei allen die Schwelle `HealthForDyingTanks`. Vier Tanks, dieselbe
  Fähigkeitsklasse, zwei Orte und zwei Gates. Zusätzlich zieht sie der Tankbuster-Plan
  (`CustomRotation.TankbusterPlanAbility`, A260 und folgende), ohne die Schwelle, wenn kein Bündel eigener Abwehr einen
  gemessenen Tankbuster übersteht (Konzept 09).
- Beim Lesen einer `{Job}_Reborn.cs` ist nicht erkennbar, ob ein Slot leer ist
  oder eine Ebene tiefer belegt. Genau daran ist die Messung gescheitert (Abschnitt „Methodik und ihre Fallstricke“,
  dritte Regel).

## Bewegungsfähigkeiten

Vollständige Erhebung aller Aktionen, deren Spielbeschreibung eine Ortsänderung
nennt, gegen die Belegung von `MoveForwardAbility` / `MoveBackAbility` (beide
laufen laut `CustomRotation.Ability` (die Flaggenprüfung vor beiden Aufrufen) **nur** bei gesetztem
`AutoStatus.MoveForward`/`MoveBack`, können die Schadensrotation also nicht
stören; die drei direkten Aufrufer in `NIN_Reborn`, `WAR_Reborn` und `BeirutaNIN`
prüfen dieselbe Flagge, geprüft 29.09.2026):

| Job | Aktion | Richtung | Verdrahtet in |
|---|---|---|---|
| GNB | Trajectory (2 Ladungen) | vor | `GNB_Reborn.MoveForwardAbility` (644b30074) |
| WHM | Aetherial Shift | vor | `WHM_Reborn.MoveForwardAbility` (644b30074) |
| BRD | Repelling Shot | zurück | `BRD_Reborn.MoveBackAbility` (644b30074) |
| SGE | Icarus | vor | `SageRotation.MoveForwardAbility` (Basisschicht) |
| BLM · DNC · DRK · DRG · MNK · NIN · PCT · RPR · RDM · SAM · SMN · VPR · WAR · PLD | — | — | in der Rotation des Jobs |
| BLU · BST · Phantomjobs | Sprünge auf das Ziel, feste Sprünge, Bewegung zu einem Ort | vor | Basisrotation und Inhaltsrotation (`PhantomDefault`), Konzept 03, „Welche Aktion bewegt, sagen die Blätter" und „Bewegung zu einem Ort am Boden" |

Jede Aktion, deren Spielbeschreibung eine Ortsänderung nennt, ist damit verdrahtet.

SAM `HissatsuYatenPvE` liegt in `SAM_Reborn.MoveBackAbility` (f90c7bf7, A7). Es ist keine reine
Bewegungsfähigkeit, sondern eine Schadensaktion mit Rücksprung, die zusätzlich Enhanced Enpi gewährt. Im
Rückzugsslot fällt es nur bei gesetztem `AutoStatus.MoveBack`, also nur, wenn ein Rückzug ohnehin gewollt ist.

Was eine Bewegungsaktion darf – Landepunkt, Arenagrenzen, Bewegungstyp, Bewegung zu einem Ort, kein Fernangriff nach
einem Sprung – gilt für jeden Job und steht in Konzept 03, „Bewegungsaktionen: Landepunkt, Bewegungstyp, Zielwahl“.

## Verbleibender Rest — offene Kandidaten

Nach Abzug von Limit Breaks, Pet-Aktionen, Stance-Abbrüchen,
Morph-Platzhaltern und Upgrade-Griffen bleiben Aktionen, für die keiner dieser
Gründe greift. Ihre Einzelprüfung steht im Archiv (#69, abgearbeitet); die heutige
Einordnung je Job, erzeugt statt gezählt, steht in `14-action-dependency-matrix.md`
und `docs/action-matrix/`. Keine davon ist ungeprüft nachgerüstet — jede braucht
eine Rotationsentscheidung, keine Codeentscheidung.
