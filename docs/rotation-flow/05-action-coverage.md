# 05 · Aktions-Abdeckung — was die Jobs haben, was RSR davon benutzt

**Leitfrage:** Welche Aktionen hat ein Job, und welche davon benutzt der Baum?

## Datenquelle

Die vollständige Aktionsliste liegt maschinenlesbar im Repo:
`RotationSolver.SourceGenerators/Properties/Rotation.resx` (eingecheckt) enthält für jede Jobklasse
jede Aktion mit Anzeigename,
Aktions-ID, Kategorie (Spell / Ability / Weaponskill / Limit Break), Jobliste
und **der Spielbeschreibung im Klartext**. Der Source-Generator emittiert
daraus zur Compile-Zeit die `abstract partial class {Job}Rotation`. Erzeugt
wird die Datei offline von `RotationSolver.GameData` aus den Spieldateien.

Damit ist der Abgleich „was hat der Job" gegen „was benutzt RSR" nicht geschätzt, sondern erzeugt:
`generate_action_matrix.py` schreibt ihn je Job nach `docs/action-matrix/`, und die CI hält ihn gegen den Code
(`--check`). Die geltenden Zahlen je Job stehen in `docs/action-matrix/README.md` (Spalten „direkt",
„über andere Aktion", „ungenutzt"), der Grund je ungenutzter Aktion in der Datei des Jobs. Die Limit Breaks führt die
Matrix je Job in einem eigenen Abschnitt außerhalb der Zählung.

## Methodik und ihre Fallstricke

Eine Zählung dieser Art gilt nur unter drei Regeln. Alle drei
sind Scoping-Fragen derselben Art, und jede von ihnen verfälscht das Ergebnis in eine
andere Richtung:

| Regel | Warum | Ohne sie |
|---|---|---|
| Verwendung nur in der mitgelieferten Rotation des Jobs zählen (`{Job}_Reborn` samt Teildateien aus `layout.shipped_rotation_files`; fremde Rotationen nicht, Konzept 14, „Grenzen, bewusst hingenommen“) | Außerhalb stehen **Deklaration** (Source Generator) und Einstellung der Aktion (`Modify…PvE` in `{Job}Rotation.cs`), keine Verwendung | Jede Aktion mit eigener Einstellung gilt als benutzt, auch wenn keine Rotation sie ruft |
| Bewegungserkennung über den Wortstamm, nicht das Wort | Die Aktionstexte schreiben „Rush**es** to a target" | SAM Gyoten, PLD Intervene, DRG Elusive Jump fehlen |
| Dispatch-Overrides auf **beiden** Ebenen suchen | Die handgeschriebenen Hälften `{Job}Rotation.cs` überschreiben teils selbst | SGE erscheint als Lücke, obwohl Icarus in `SageRotation` verdrahtet ist |

Die dritte Regel ist zugleich ein inhaltlicher Befund, siehe „Zwei Ebenen der Dispatch-Overrides": Die
Verdrahtung liegt nicht überall auf derselben Ebene, und wer nur eine davon liest,
meldet Lücken, die keine sind.


## Warum „ungenutzt" meist kein Fehler ist

Was die Matrix als „ungenutzt" oder „nur gelesen" führt, ist fast vollständig richtig nicht gewirkt. Die fünf Klassen
dafür, jede Aktion darin und ihr Grund stehen in Konzept 14, „Antwort“. Was in keine fällt, steht unter
„Verbleibender Rest“.

### `AdjustedID`: der Griff und das Upgrade

`BaseAction.Use()` castet nicht die deklarierte ID, sondern `adjustId = AdjustedID` (Eigenschaft
`BaseAction.AdjustedID`, gelesen in `Use()`), und das ist `ActionManager->GetAdjustedActionId(ID)` — die vom **Spiel**
aufgelöste Ersetzung. Das gilt für beide Wege: Aktionen auf ein Ziel gehen über `UseAction`, Aktionen auf einen
Bodenpunkt (Zweig `TargetInfo.IsTargetArea`) über `UseActionLocation`, beide mit `AdjustedID` (Upstream c79f584a5,
26.11.2026; A1076).

Daraus folgt: **die Basisaktion ist der Griff, das Upgrade löst das Spiel auf.** `ArtOfWarPvE.CanUse()` feuert ab Stufe
82 Art of War II. Deshalb braucht keine Rotation die Upgrades `ArtOfWarIiPvE`, `HighFireIiPvE`, `HighBlizzardIiPvE`,
`DosisIiPvE`/`DosisIiiPvE`, `PhlegmaIiPvE`/`PhlegmaIiiPvE`, `DyskrasiaIiPvE`, `JoltIiPvE`/`JoltIiiPvE`, `GyofuPvE` und
`ShadowOfTheDestroyerPvE`; dass die Matrix eines davon als ungenutzt führt, ist keine Lücke. Nennt eine Rotation ein
Upgrade doch – der Schwarzmagier High Blizzard II und High Fire II hinter ihrer Stufenprüfung, der Weise seine
Dosis-Kette, der Samurai Gyofu neben Hakaze in der Abfrage der letzten Waffenfertigkeit, dazu fremde Rotationen –, wirkt
dieselbe Aktion, die der Griff auflöste: eine zweite Schreibweise, kein Fehler. Die Abfrage der letzten Aktion mit
`isAdjust: true` vergleicht ebenfalls die aufgelösten Ids (`IActionHelper.IsLastGCD`), Gyofu daneben ist dort also
überzählig, nicht nötig.

**Die Fehlerklasse liegt woanders:** Nicht die *Aktion*, sondern die **Annahme über sie** veraltet mit
dem Upgrade. Der Status heißt nach dem Upgrade anders (Thunder → High Thunder),
die Potenz ändert sich, die Combo-Bedingung kann sich
ändern. Wer nach `X` sucht, findet solche Fehler nicht; wer nach „Statusliste
neben `X.CanUse` vollständig?" sucht, schon.

Dieselbe Erkenntnis trifft die level-gestaffelten Ketten: wo SCH je Stufe zwischen
`RuinPvE`/`BroilPvE`/`BroilIiPvE`/`BroilIiiPvE`/`BroilIvPvE` unterscheidet, tut das Spiel dasselbe von allein.
Entbehrlich werden die Ketten dadurch nicht ohne Weiteres: Ein Gate schützt die Einstellung je Aktion – ist die höhere
Stufe abgeschaltet, drückte der ungegatete Aufruf der niederen über `AdjustedID` doch die höhere. Für DRG ist die
Vereinfachung deshalb verworfen (Konzept 04, „C1 · DRG-Trait-Paare — der Fund, der die Vereinfachung blockiert“).

## Zwei Ebenen der Dispatch-Overrides

Dispatch-Overrides liegen in **zwei** Schichten, ohne erkennbare Regel:

| Ebene | Beispiele |
|---|---|
| `RotationSolver/Rotations/<Rolle>/<Job>/{Job}Rotation.cs` (handgeschriebene Hälfte) | NIN `MoveForwardAbility`, SGE `MoveForwardAbility`, WAR `MoveForwardAbility`/`MoveForwardGCD`/`EmergencyAbility`, DRK/GNB `EmergencyAbility` (Invuln) |
| `RotationSolver/Rotations/<Rolle>/<Job>/{Job}_Reborn.cs` | alle übrigen — SAM, RPR, MNK, VPR, DRG, PLD, DRK, DNC, RDM, PCT, BLM |

Konkrete Folge, nicht nur Kosmetik:

- **Invulnerability** ist bei DRK, GNB und WAR in der Basisschicht verdrahtet (`EmergencyAbility`, gegated auf
  `Service.Config.HealthForDyingTanks`), bei **PLD** dagegen in `PLD_Reborn.EmergencyAbility` mit eigener Logik. Welche
  Aktion die Unverwundbarkeit ist, nennt für alle vier die Basisschicht (`Invulnerability`, A255), und der Tankwechsel
  liest daraus, ob sie noch retten kann. Die reaktive Unverwundbarkeit hat zwei Gates: beim PLD `HallowedWithCover`,
  daneben bei allen die Schwelle `HealthForDyingTanks`. Vier Tanks, dieselbe Fähigkeitsklasse, zwei Orte und zwei Gates.
  Zusätzlich zieht sie der Tankbuster-Plan (`CustomRotation.TankbusterPlanAbility`, A260 und folgende), ohne die
  Schwelle, wenn kein Bündel eigener Abwehr einen gemessenen Tankbuster übersteht (Konzept 09).
- Beim Lesen einer `{Job}_Reborn.cs` ist nicht erkennbar, ob ein Slot leer ist oder eine Ebene tiefer belegt. Wer nur
  die Reborn-Datei liest, meldet deshalb Lücken (Abschnitt „Methodik und ihre Fallstricke“, dritte Regel).

## Bewegungsfähigkeiten

Vollständige Erhebung aller PvE-Aktionen, deren Spielbeschreibung eine Ortsänderung nennt, gegen die Belegung von
`MoveForwardAbility` und `MoveBackAbility`. Beide Slots laufen nur bei gesetztem `AutoStatus.MoveForward` oder
`MoveBack` (Flaggenprüfung vor beiden Aufrufen in `CustomRotation.Ability`) und können die Schadensrotation deshalb
nicht stören; die drei direkten Aufrufer in `NIN_Reborn`, `WAR_Reborn` und `BeirutaNIN` prüfen dieselbe Flagge (geprüft
29.09.2026). Die Erhebung umfasst nur PvE-Aktionen; PvP steht unter „In PvP“.

| Job | Aktion | Richtung | Verdrahtet in |
|---|---|---|---|
| GNB | Trajectory (2 Ladungen) | vor | `GNB_Reborn.MoveForwardAbility` (644b30074) |
| WHM | Aetherial Shift | vor | `WHM_Reborn.MoveForwardAbility` (644b30074) |
| BRD | Repelling Shot | zurück | `BRD_Reborn.MoveBackAbility` (644b30074) |
| SGE | Icarus | vor | `SageRotation.MoveForwardAbility` (Basisschicht) |
| BLM · DNC · DRK · DRG · MNK · NIN · PCT · RPR · RDM · SAM · SMN · VPR · WAR · PLD | — | — | in der Rotation des Jobs |
| AST · MCH · SCH | keine Aktion mit Ortsänderung in PvE (Wirktexte, xivapi ActionTransient, 18.12.2026; Glittering Ruby und Glittering Topaz bewegen nur Carbuncle) | – | – |
| BLU · BST · Phantomjobs | Sprünge auf das Ziel, feste Sprünge, Bewegung zu einem Ort | vor | Basisrotation und Inhaltsrotation (`PhantomDefault`), Konzept 03, „Welche Aktion bewegt, sagen die Blätter" und „Bewegung zu einem Ort am Boden" |

Jede Aktion, deren Spielbeschreibung eine Ortsänderung nennt, ist damit verdrahtet.

**In PvP** (am Code und an xivapi bestimmt 19.12.2026: alle Aktionen mit `AffectsPosition`, dazu Elusive Jump, dem das
Merkmal fehlt; Konzept 25, „PvP: Prüfmittel“): Im Bewegungsslot liegen nur Crimson Cyclone des Beschwörers (vor), High
Jump (vor) und Elusive Jump (zurück) des Dragoon und Hissatsu: Soten des Samurai (vor); die Viper überschreibt
`MoveForwardAbility`, ruft darin aber nur die Basis. Als Schaden oder Schutz, nicht auf einen Bewegungsbefehl, gehen
Onslaught und Primal Rend, Plunge, Rough Divide, Repelling Shot, Seraph Strike, Forked Raiju und Fleeting Raiju sowie
Guardian. Nie gewirkt werden Aetherial Manipulation, Corps-a-corps, Displacement, En Avant, Epicycle, Hell's Ingress,
Icarus, Intervene, Regress, Retrograde, Shukuchi, Slither, Smudge und Thunderclap. Im Kampf: Auf einen Vorwärts- oder
Rückzugsbefehl in PvP bewegt RSR nur Beschwörer, Dragoon und Samurai; jeder andere Job bleibt stehen, wo der Befehl ihn
bewegen soll (*Defekt*, TODO, „Bewegungsbefehle in PvP: nur Beschwörer, Dragoon und Samurai bewegen“).

SAM `HissatsuYatenPvE` liegt in `SAM_Reborn.MoveBackAbility` (f90c7bf7, A7). Es ist keine reine
Bewegungsfähigkeit, sondern eine Schadensaktion mit Rücksprung, die zusätzlich Enhanced Enpi gewährt. Im
Rückzugsslot fällt es nur bei gesetztem `AutoStatus.MoveBack`, also nur, wenn ein Rückzug ohnehin gewollt ist.

Was eine Bewegungsaktion darf – Landepunkt, Arenagrenzen, Bewegungstyp, Bewegung zu einem Ort, kein Fernangriff nach
einem Sprung – gilt für jeden Job und steht in Konzept 03, „Bewegungsaktionen: Landepunkt, Bewegungstyp, Zielwahl“.

## Verbleibender Rest

Nach Abzug der fünf Klassen und der Upgrade-Griffe bleiben Aktionen, für die keiner dieser Gründe greift; sie sind an
eine Rotationsentscheidung gebunden, nicht an eine Codeentscheidung. Die Liste je Job erzeugt die Matrix, die Bewertung
je Kandidat steht in Konzept 14, „Die übrigen Kandidaten, bewertet“.
