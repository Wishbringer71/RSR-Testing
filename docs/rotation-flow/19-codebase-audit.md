# 19 · Audit der gesamten Codebasis

**Leitfrage:** Wo weicht der Code – Upstream und Fork gleichermaßen – von seiner Absicht, vom Text seiner Einstellungen
oder von den Konzepten ab, und was ändert das im Kampf?

Sein Auftrag (05.09.2026): „Audit und Code-Review über die gesamte Codebasis" – der ganze Baum, nicht nur der Fork-Diff.
Abgearbeitet nach seiner Vorgabe vom 26.10.2026: „todo nach priorität und umsetzbarkeit in loops abarbeiten".

## Sachstand

**Das Audit ist abgeschlossen** (A414): jeder Bereich der Codebasis gelesen, die Rotationen `{Job}_Reborn` Zeile für
Zeile, die übrigen Rotationen (`Churin*`, `Beiruta*`, `RabbsBLM`) nur, wo eine zentrale Änderung sie berührt. Neue
Befunde aus dem Spiel oder aus einem Upstream-Sync laufen über ihren eigenen Loop, nicht über dieses Konzept. Der Stand
jeder behobenen Stelle steht im genannten Konzept, Befund und Behebung im Archiv.

| Bereich | Gelesen | Behoben (Archiv, Konzept mit dem Stand) | Bleibt, mit Grund |
|---|---|---|---|
| Alle Bäume, mechanisch | Scans (A8), zweiter Durchgang mit allen Prüfskripten (A82) | – | Was davon weiterläuft, steht in `run_ci_checks.py` |
| Rotationsbäume, Konfiguration, Oberfläche, Kommandos, IPC, BossMod-Updater | A10 | – | – |
| Fork-Commits einzeln | A286–A290 | – | – |
| `DataCenter`, mechanisch | 26.10.2026 | – | Mitglieder ohne Leser im Baum: öffentliche Werte, die abgeleitete Rotationen lesen dürfen (`IsOnStaging`, `IsInM12S`, `IsInTheAquapolis`, `IsInDeepDungeons`, `SylphManagementFinished`, `PartyMembersDifferHP`, `LowestPartyMembersDifferHP`), `AreaMeasurementTally` als öffentliche Sicht neben der gelesenen Textform; `RaidTimeRaw` intern ohne Leser, Rest einer Zeitleisten-Funktion von Upstream (`57ad3f81d`, 27.02.2024): Adressat Upstream, nicht gelöscht, weil der Fork sonst einen Konflikt in fremdem Code trägt und nichts im Kampf gewinnt |
| `DataCenter`, inhaltlich | 26.10.2026, jede Region | Pull-Regel der Tanks (A393, Konzept 09, „Die Abwehr im Pull“); Spread-Marker unter den Stacks (A394, Konzept 13, „Marker“); Pull-Rückhaltung der großen Minderung (A395, Konzept 09); drei Stellen ohne Wirkung im Kampf (A396) | Die Liste der Allianzraids deckt sich mit den Spielblättern (`TerritoryIntendedUse` 8, 26.10.2026) und altert mit dem nächsten Allianzraid; die Fähigkeitsprüfung über das Blatt wäre die Konstruktion ohne Pflege, ohne Wirkung im Kampf, Adressat Upstream. Begegnungsspezifische Sonderfälle von Upstream (M10S, M11S, Orbonne, Lakshmi, Lich) gelesen, nicht gegen die Kämpfe geprüft: Sie gelten nur in ihrem Gebiet und lassen sich hier nicht belegen |
| `BaseAction`, `ActionBasicInfo`, `ActionCooldownInfo` | 26.10.2026 | `JustUsedAfter` (A397) | – |
| `ActionTargetInfo` | 26.10.2026 | Bodenflächen an die Stelle, die mehr Mitglieder deckt (A398, Konzept 07); Linien mit Ziel zum Ziel hin gezählt (A399, Konzept 03, C3) | `FindTargetByType`: die Zielarten, die die Konzepte 07 und 09 gegen den Code führen, stehen dort (A400) |
| Heiler und Tanks | 26.10.2026, jede Rotation vollständig | Thin Air (A401, Konzept 11); Swiftcast auf die Wiederbelebung (A402); Essential Dignity (A403, Konzept 07); „Prioritize Microcosmos over all other healing“ (A404, Konzept 08); Taurochole und Druochole (A405, Konzept 07); „Keep at least 3000 MP“ (A406, Konzept 10) | – |
| Damage Dealer | 26.10.2026, jede Rotation | Feint des Samurai (A408, Konzept 08); Einschubsperren auf Sicherheitspfaden (A409, Konzept 08); Perfect Balance im geraden Burstfenster (A412, Konzept 14); Six-sided Star (A413) | Pictomancer: Text und Code der Farbgrenze gehen unter Hyperphantasia auseinander, ohne eindeutige Lesart (A411). Burst- und Beschwörungslogik des Beschwörers führt Konzept 12 gegen den Code |
| Rotationsoptionen, Klassensuchen | 26.10.2026 | – | Jede Rotationsoption hat einen Leser, jede einschränkende Option wird an allen Aufrufstellen ihrer Aktion gefragt, Bewegungsaktionen im Schadenspfad laufen über die zentrale Sprungprüfung (A358) |
| Oberfläche | 26.10.2026, `SearchableConfigs`, `MainWindow_Actions`, `MainWindow_List`, Steuerfenster | „Reset to Default Value.“ (A407, Konzept 18) | Nur anzeigend und ohne Wirkung im Kampf, nicht zeilenweise gelesen: Diagnose-, Zeitleisten-, Lehr-, Tutorial-, Änderungs- und Osterei-Fenster |

## Methode

- Je Bereich zuerst, was ein Prüfskript mit Selbsttest fassen kann – eine Fehlerklasse, die sich wiederholen kann,
  gehört in die CI. Dann Lesen gegen die Konzepte: was eine Stelle ausdrücken soll, ob sie es tut, was es im Kampf
  ändert.
- Ein Befund bekommt seinen eigenen Loop und seinen Archiveintrag; dieses Konzept nennt den Stand je Bereich, nicht die
  Geschichte der Befunde.
- Reihenfolge nach Wirkung in seinem Profil: zuerst, was jeder Job durchläuft (`DataCenter`, `BaseAction`,
  `ActionTargetInfo`), dann die Rotationen seiner häufigen Jobs, zuletzt die Oberfläche.
