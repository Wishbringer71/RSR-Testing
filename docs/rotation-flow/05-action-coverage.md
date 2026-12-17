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
geschätzt, sondern erzeugt: `generate_action_matrix.py` schreibt ihn je Job nach `docs/action-matrix/`, und die CI
hält ihn gegen den Code (`--check`).

## Methodik und ihre Fallstricke

Eine Zählung dieser Art gilt nur unter drei Regeln. Alle drei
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

Die geltenden Zahlen je Job stehen in `docs/action-matrix/README.md` (Spalten „direkt", „über andere Aktion",
„ungenutzt"), der Grund je ungenutzter Aktion in der Datei des Jobs. Die Limit Breaks führt die Matrix je Job in einem
eigenen Abschnitt außerhalb der Zählung.

## Warum „ungenutzt" meist kein Fehler ist

Was die Matrix als „ungenutzt" oder „nur gelesen" führt, ist fast vollständig richtig nicht gewirkt. Es zerfällt in
fünf Klassen: Behälter (der Knopf wird zu einer anderen Aktion, RSR ruft die Zielaktion), Begleiter und Automatik
(Wirktext „cannot be assigned to a hotbar"), Limit Breaks (RSR wirkt den der vollen Leiste nur ohne anderen Spieler in
der Gruppe, über die Stufe, nicht über die Aktion je Job), Hilfsaktionen (Rescue, Leg Graze, Foot Graze, das Ablegen
der Tankhaltung: Sie greifen in die Lage eines Mitspielers oder der Gruppe ein) und den gesperrten Knopfwechsel
(Detonator). Die Klassen mit jeder Aktion und ihrem Grund stehen in Konzept 14, „Antwort“. Was in keine fällt, steht
unter „Verbleibender Rest — offene Kandidaten".

### `AdjustedID`: der Griff und das Upgrade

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

**Die Fehlerklasse liegt woanders:** Nicht die *Aktion*, sondern die **Annahme über sie** veraltet mit
dem Upgrade. Der Status heißt nach dem Upgrade anders (Thunder → High Thunder),
die Potenz ändert sich, die Combo-Bedingung kann sich
ändern. Wer nach `X` sucht, findet solche Fehler nicht; wer nach „Statusliste
neben `X.CanUse` vollständig?" sucht, schon.

Dieselbe Erkenntnis trifft die level-gestaffelten Ketten: wo SCH sechs Zweige
zwischen `RuinPvE`/`BroilPvE`/`BroilIiPvE`/`BroilIiiPvE`/`BroilIvPvE`
unterscheidet, tut das Spiel dasselbe von allein. Entbehrlich werden die Ketten dadurch nicht ohne Weiteres: Ein
Gate schützt die Einstellung je Aktion – ist die höhere Stufe abgeschaltet, drückte der ungegatete Aufruf der niederen
über `AdjustedID` doch die höhere. Für DRG ist die Vereinfachung deshalb verworfen (Konzept 04, „C1 · DRG-Trait-Paare — der Fund, der die Vereinfachung blockiert“).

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

Nach Abzug der fünf Klassen und der Upgrade-Griffe bleiben Aktionen, für die keiner dieser
Gründe greift. Die Bewertung je Kandidat steht in `14-action-dependency-matrix.md`, „Die übrigen Kandidaten,
bewertet"; die Liste je Job erzeugt die Matrix. Keine davon wird ungeprüft nachgerüstet — jede braucht
eine Rotationsentscheidung, keine Codeentscheidung.
