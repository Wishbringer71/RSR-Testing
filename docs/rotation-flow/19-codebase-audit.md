# 19 · Audit der gesamten Codebasis

**Leitfrage:** Wo weicht der Code – Upstream und Fork gleichermaßen – von seiner Absicht, vom Text seiner Einstellungen
oder von den Konzepten ab, und was ändert das im Kampf?

Sein Auftrag (05.09.2026): „Audit und Code-Review über die gesamte Codebasis" – der ganze Baum, nicht nur der Fork-Diff.
Abgearbeitet nach seiner Vorgabe vom 26.10.2026: „todo nach priorität und umsetzbarkeit in loops abarbeiten".

## Sachstand

**Das Audit ist seit dem 26.10.2026 abgeschlossen** (A414). Gelesen ist jeder Bereich der Codebasis, mit drei
Einschränkungen: die Rotationen `{Job}_Reborn` Zeile für Zeile, die übrigen Rotationen (`Churin*`, `Beiruta*`,
`RabbsBLM`) nur, wo eine zentrale Änderung sie berührt; die nur anzeigenden Fenster der Oberfläche nicht zeilenweise;
die begegnungsspezifischen Sonderfälle von Upstream gelesen, aber nicht gegen ihre Kämpfe geprüft. Was offen blieb,
nennt die Spalte „Bleibt“ je Bereich mit Grund. Der Stand gilt für den Code vom 26.10.2026: Was danach entstand, prüft
die Prüfung des eigenen Quellcodes (`docs/method/02-source-audit.md`), und neue Befunde aus dem Spiel oder aus einem
Upstream-Sync laufen über ihren eigenen Loop, nicht über dieses Konzept. Die Tabelle nennt je behobener Stelle, was
falsch war und was jetzt gilt; die Regel dazu trägt das genannte Konzept.

| Bereich | Gelesen | Behoben (Archiv, Konzept mit dem Stand) | Bleibt, mit Grund |
|---|---|---|---|
| Alle Bäume, mechanisch | Scans (A8), zweiter Durchgang mit allen Prüfskripten (A82) | – | Was davon weiterläuft, steht in `run_ci_checks.py` |
| Rotationsbäume, Konfiguration, Oberfläche, Kommandos, IPC, BossMod-Updater | A10 | – | – |
| Fork-Commits einzeln | A286–A290 | – | – |
| `DataCenter`, mechanisch | 26.10.2026 | – | Mitglieder ohne Leser im Baum: öffentliche Werte, die abgeleitete Rotationen lesen dürfen (`IsOnStaging`, `IsInM12S`, `IsInTheAquapolis`, `IsInDeepDungeons`, `SylphManagementFinished`, `PartyMembersDifferHP`, `LowestPartyMembersDifferHP`), `AreaMeasurementTally` als öffentliche Sicht neben der gelesenen Textform; `RaidTimeRaw` intern ohne Leser, Rest einer Zeitleisten-Funktion von Upstream (`57ad3f81d`, 27.02.2024): Adressat Upstream, nicht gelöscht, weil der Fork sonst einen Konflikt in fremdem Code trägt und nichts im Kampf gewinnt |
| `DataCenter`, inhaltlich | 26.10.2026, jede Region | Die Pull-Regel der Tanks verlangte neben Gegnerzahl und Gesundheitsschwelle einen Anteil (Gegner in Jobreichweite geteilt durch Gegner in 25 Yalm über 0,3): Standen viele unbeteiligte Gegner in der Nähe, blieb die Abwehr zu. Der Anteil ist entfernt (A393, Konzept 09, „Die Abwehr im Pull“). Der Spread-Marker von Aetherletting stand auch unter den Stacks; die Markerarten sind getrennt (A394, Konzept 13, „Marker“). Die Pull-Rückhaltung der großen Minderung fiel bei jedem Trash-Zauber auf sein Ziel; die Ausnahme gilt nur noch für bekannte Tankbuster (A395, Konzept 09). Drei Stellen ohne Wirkung im Kampf berichtigt: die Beschreibung von `AreaCastIsWorthMitigating` stand über einer anderen Methode, der Kommentar an `IsAreaCastEnemy` nannte nur die Flächenliste statt aller gelesenen Listen, und `ResetBmrData` ließ zwei Werte stehen, die nur die Debug-Ansicht zeigte (A396) | Die Liste der Allianzraids deckt sich mit den Spielblättern (`TerritoryIntendedUse` 8, 26.10.2026) und altert mit dem nächsten Allianzraid; die Fähigkeitsprüfung über das Blatt wäre die Konstruktion ohne Pflege, ohne Wirkung im Kampf, Adressat Upstream. Begegnungsspezifische Sonderfälle von Upstream (M10S, M11S, Orbonne, Lakshmi, Lich) gelesen, nicht gegen die Kämpfe geprüft: Sie gelten nur in ihrem Gebiet. Quellen für die Prüfung wären die BossMod-Module und FFLogs-Reports dieser Kämpfe; sie sind dafür nicht ausgewertet (TODO, „Begegnungsspezifische Sonderfälle von Upstream ungeprüft“) |
| `BaseAction`, `ActionBasicInfo`, `ActionCooldownInfo` | 26.10.2026 | `JustUsedAfter` hielt eine bereite Aktion für eben benutzt, weil es den Füllstand der Abklingzeit las: Der Viper gab Uncoiled Fury aus, solange Serpent's Ire bereit lag, und der Monk hielt Perfect Balance im ungeraden Burst mit zwei vollen Ladungen zurück. Jetzt misst es die Zeit seit dem letzten Druck aus dem Aktionsprotokoll (A397) | – |
| `ActionTargetInfo` | 26.10.2026 | Bodenflächen lagen an der Arenamitte statt an der Gruppe; jetzt liegen sie an der Stelle, die mehr Mitglieder deckt (A398, Konzept 07). Linien mit Ziel wurden nach der Blickrichtung gezählt; jetzt zum Ziel hin (A399, Konzept 03, C3) | `FindTargetByType`: Die Zielarten Heilung, angegriffen, Reinigung, Provokation, Tankwechsel, Tank und Tankbuster führen die Konzepte 07 und 09 gegen den Code; hier ohne eigenen Befund (A400). Ninja: Die Sperre vor Ten Chi Jin fragt die verstrichene Abklingzeit von Ten, das Ladungen hat, und ist deshalb nie wahr; Wirkung höchstens eine verfallende Mudra-Aufladung im Promillebereich, Code von Upstream, nicht geändert (A400) |
| Heiler und Tanks | 26.10.2026, jede Rotation vollständig | Weißmagier: Thin Air wirkte Raise hart, gleich was „Hard-cast raise“ sagte (A401, Konzept 11). Swiftcast ging beim Beschwörer und beim Rotmagier an „Raise with Swiftcast or Dualcast“ vorbei auf die Wiederbelebung; jetzt entscheidet nur diese Einstellung (A402, Konzept 11). Astrologe: „Prioritize Essential Dignity“ hielt die GCD-Heilungen auch dann zurück, wenn die letzte Ladung auf Gefahr wartete (A403, Konzept 07); „Prioritize Microcosmos over all other healing“ hielt Oracle und den Trank mit zurück (A404, Konzept 08). Weiser: Taurochole, für Gefahr zurückgehalten, hielt Druochole mit zurück (A405, Konzept 07). Dunkelritter: „Keep at least 3000 MP“ galt nicht, wenn Darkside auslief (A406, Konzept 10) | – |
| Damage Dealer | 26.10.2026, jede Rotation | Samurai: Feint fiel unter der eigenen Gesundheitsschwelle, ohne Treffer in Sicht (A408, Konzept 08). Schnitter, Viper, Samurai: Einschubsperren galten auch auf Sicherheitspfaden, ohne die allgemeine Schranke (A409, Konzept 08). Monk: Das gerade Burstfenster verlor seinen ersten Perfect Balance (A412; Konzept 01, MNK, „Perfect Balance und das Burstfenster“); Six-sided Star fällt als letzte Waffenfertigkeit, bevor das Ziel stirbt oder unangreifbar wird, ohne die Chakra-Bedingung, die das Spiel nicht kennt (A413; Konzept 01, MNK, „Six-sided Star als letzte Waffenfertigkeit“) | Pictomancer: Der Text von „Paint overcap protection limit“ sagt, die Grenze gelte unter Hyperphantasia nicht; der Code setzt sie nur unter Starry Muse aus. Hyperphantasia (30 s) kann Starry Muse (20 s) überdauern, dann greift die Grenze entgegen dem Text. Ab Werk (Grenze 5, die volle Leiste) entsteht kein Unterschied, nur bei gesenkter Grenze. Verhalten und Einstellungstext weichen damit voneinander ab; offen (TODO, „Pictomancer: Farbgrenze unter Hyperphantasia“; A411). Burst- und Beschwörungslogik des Beschwörers führt Konzept 12 gegen den Code |
| Rotationsoptionen, Klassensuchen | 26.10.2026 | – | Jede Rotationsoption hat einen Leser, jede einschränkende Option wird an allen Aufrufstellen ihrer Aktion gefragt, Bewegungsaktionen im Schadenspfad laufen über die zentrale Sprungprüfung (A358) |
| Oberfläche | 26.10.2026, `SearchableConfigs`, `MainWindow_Actions`, `MainWindow_List`, Steuerfenster | „Reset to Default Value.“ (A407, Konzept 18) | Nur anzeigend und ohne Wirkung im Kampf, nicht zeilenweise gelesen: Diagnose-, Zeitleisten-, Lehr-, Tutorial-, Änderungs- und Osterei-Fenster |

## Methode

- Je Bereich zuerst, was ein Prüfskript mit Selbsttest fassen kann – eine Fehlerklasse, die sich wiederholen kann,
  gehört in die CI. Dann Lesen gegen die Konzepte: was eine Stelle ausdrücken soll, ob sie es tut, was es im Kampf
  ändert.
- Ein Befund bekommt seinen eigenen Loop und seinen Archiveintrag; dieses Konzept nennt den Stand je Bereich, nicht die
  Geschichte der Befunde.
- Reihenfolge nach Wirkung im Kampf: zuerst, was jeder Job durchläuft (`DataCenter`, `BaseAction`,
  `ActionTargetInfo`), dann die Rotationen – Heiler und Tanks vor den Damage Dealern, weil Sicherheit der Gruppe vor
  Schaden geht –, zuletzt die Oberfläche.
