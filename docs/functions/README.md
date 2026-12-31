# Die Funktionen des Codes: Inhaltsverzeichnis

<!-- Written by function_docs.py; changes here are overwritten. -->

Was jede Funktion tut, wo sie steht und wie oft ihre Beschreibung am heutigen Code bestätigt ist. Regeln, Bedeutung
der Stände und Grenzen: [Konzept 27](../rotation-flow/27-function-documentation.md).

Suchen: `python3 .github/scripts/audit/function_docs.py find <Wort>`; Aufrufer und Aufgerufene einer Funktion:
`python3 .github/scripts/audit/function_docs.py show <Name>`.

- [Typen von A bis Z](types.md)
- [Von den Konzepten zum Code](concepts.md)

## Seiten

| Seite | Was dort steht | Einträge | verlässlich | 1× bestätigt | beschrieben | abgeleitet |
|---|---|---|---|---|---|---|
| [Commands](Commands.md) | Chatbefehle und Ausführung der gewählten Aktion je Frame. | 69 | 1 | 3 | 59 | 6 |
| [Configuration](Configuration.md) | Einstellungen, ihre Speicherung und Übernahme alter Namen, dazu die gelernten Tabellen auf der Platte. | 292 | 6 | 114 | 99 | 73 |
| [Configuration.RotationConfig](Configuration.RotationConfig.md) | Die Optionen einer Rotation: Typen, Anzeigegrenzen, Speichern je Rotation. | 68 | 4 | 42 | 20 | 2 |
| [Configuration.Settings](Configuration.Settings.md) | Speicher der Einstellungen mit den Ebenen Allgemein, Rolle und Job, Dateien und Chatbefehl zum Setzen. | 158 | 5 | 1 | 92 | 60 |
| [Engine](Engine.md) | Dienste des Plugins und der Beobachter der Kampfereignisse (Treffer, Wirkungen, Zustände). | 82 | 2 | 38 | 39 | 3 |
| [Engine.Actions](Engine.Actions.md) | Eine Aktion des Spiels: Grunddaten, Abklingzeit, Zielwahl und die Prüfung, ob sie jetzt einsetzbar ist. | 405 | 13 | 200 | 138 | 54 |
| [Engine.Attributes](Engine.Attributes.md) | Attribute an Rotationen, Einstellungen und Aktionen, die Fenster und Auswahl lesen. | 42 | 0 | 17 | 20 | 5 |
| [Engine.Data](Engine.Data.md) | Datentypen und Aufzählungen, die Zielwahl, Automatik und Fenster teilen. | 128 | 3 | 78 | 40 | 7 |
| [Engine.Data.Resources](Engine.Data.Resources.md) | Eingebaute Listen: Aktionen, Zustände, Gebiete, Reihenfolge der Jobs. | 4 | 0 | 0 | 4 | 0 |
| [Engine.Helpers](Engine.Helpers.md) | Gemeinsame Funktionen und Regeln: Ziele, Schaden, Heilung, Zeit bis zum Tod, Bewegung, Bestiarium, Protokolle. | 1909 | 59 | 1122 | 609 | 119 |
| [Engine.Localization](Engine.Localization.md) | Übersetzung der Texte im Fenster. | 43 | 1 | 13 | 16 | 13 |
| [Engine.State](Engine.State.md) | Zustand des Kampfes je Frame: Gruppe, Gegner, angekündigte Treffer, Zeiten, Schutz. | 434 | 12 | 163 | 142 | 117 |
| [Engine.Traits](Engine.Traits.md) | Passive Verbesserungen eines Jobs und ihre Stufe. | 7 | 1 | 5 | 1 | 0 |
| [Engine.Tweaks](Engine.Tweaks.md) | Ausgleich von Animationssperre und Abklingzeit gegen Verzögerung und Bildrate. | 35 | 1 | 21 | 12 | 1 |
| [GameData](GameData.md) | Hilfsprogramm, das Aktionen, Zustände und Rotationsgerüste aus den Spieldaten erzeugt. | 20 | 0 | 8 | 12 | 0 |
| [GameData.Getters](GameData.Getters.md) | Leser je Blatt der Spieldaten. | 42 | 1 | 20 | 20 | 1 |
| [GameData.Getters.Actions](GameData.Getters.Actions.md) | Leser der Aktionen und Erzeuger ihrer Einstellungen je Job. | 28 | 0 | 11 | 17 | 0 |
| [Integrations.ActionTimeline](Integrations.ActionTimeline.md) | Aufzeichnung der eingesetzten Aktionen für das Zeitleistenfenster und ihr Export. | 32 | 0 | 7 | 19 | 6 |
| [Integrations.IPC](Integrations.IPC.md) | Austausch mit anderen Plugins, vor allem BossMod und vnavmesh, und RSRs eigene Schnittstelle. | 82 | 2 | 8 | 48 | 24 |
| [Plugin](Plugin.md) | Einstieg des Plugins: Laden und Entladen, Fenster, Zeichnen, Meldungen. | 29 | 1 | 1 | 20 | 7 |
| [Rotations.Core](Rotations.Core.md) | Die Basisklasse aller Rotationen: Reihenfolge der Entscheidungen je GCD und Fähigkeit, gemeinsame Aktionen, Gegenstände. | 654 | 15 | 379 | 141 | 119 |
| [Rotations.Duties](Rotations.Duties.md) | Zusatzaktionen besonderer Inhalte (etwa Bozja, Tiefe Gewölbe, Kreszentia) und ihre Voreinstellung. | 417 | 7 | 87 | 88 | 235 |
| [Rotations.Healer.Astrologian](Rotations.Healer.Astrologian.md) | Basisklasse des Jobs Astrologian mit seinen Aktionen und die Rotationen für ihn. | 268 | 1 | 16 | 50 | 201 |
| [Rotations.Healer.Sage](Rotations.Healer.Sage.md) | Basisklasse des Jobs Sage mit seinen Aktionen und die Rotationen für ihn. | 271 | 0 | 15 | 71 | 185 |
| [Rotations.Healer.Scholar](Rotations.Healer.Scholar.md) | Basisklasse des Jobs Scholar mit seinen Aktionen und die Rotationen für ihn. | 274 | 1 | 18 | 56 | 199 |
| [Rotations.Healer.WhiteMage](Rotations.Healer.WhiteMage.md) | Basisklasse des Jobs White Mage mit seinen Aktionen und die Rotationen für ihn. | 226 | 3 | 23 | 46 | 154 |
| [Rotations.Limited.Beastmaster](Rotations.Limited.Beastmaster.md) | Basisklasse des Jobs Beastmaster mit seinen Aktionen und die Rotationen für ihn. | 678 | 23 | 349 | 148 | 158 |
| [Rotations.Limited.BlueMage](Rotations.Limited.BlueMage.md) | Basisklasse des Jobs Blue Mage mit seinen Aktionen und die Rotationen für ihn. | 300 | 1 | 83 | 33 | 183 |
| [Rotations.Magical.BlackMage](Rotations.Magical.BlackMage.md) | Basisklasse des Jobs Black Mage mit seinen Aktionen und die Rotationen für ihn. | 200 | 1 | 12 | 39 | 148 |
| [Rotations.Magical.Pictomancer](Rotations.Magical.Pictomancer.md) | Basisklasse des Jobs Pictomancer mit seinen Aktionen und die Rotationen für ihn. | 261 | 3 | 26 | 43 | 189 |
| [Rotations.Magical.RedMage](Rotations.Magical.RedMage.md) | Basisklasse des Jobs Red Mage mit seinen Aktionen und die Rotationen für ihn. | 206 | 1 | 6 | 29 | 170 |
| [Rotations.Magical.Summoner](Rotations.Magical.Summoner.md) | Basisklasse des Jobs Summoner mit seinen Aktionen und die Rotationen für ihn. | 294 | 2 | 41 | 30 | 221 |
| [Rotations.Melee.Dragoon](Rotations.Melee.Dragoon.md) | Basisklasse des Jobs Dragoon mit seinen Aktionen und die Rotationen für ihn. | 80 | 0 | 4 | 2 | 74 |
| [Rotations.Melee.Monk](Rotations.Melee.Monk.md) | Basisklasse des Jobs Monk mit seinen Aktionen und die Rotationen für ihn. | 187 | 2 | 22 | 20 | 143 |
| [Rotations.Melee.Ninja](Rotations.Melee.Ninja.md) | Basisklasse des Jobs Ninja mit seinen Aktionen und die Rotationen für ihn. | 248 | 2 | 18 | 41 | 187 |
| [Rotations.Melee.Reaper](Rotations.Melee.Reaper.md) | Basisklasse des Jobs Reaper mit seinen Aktionen und die Rotationen für ihn. | 134 | 0 | 15 | 7 | 112 |
| [Rotations.Melee.Samurai](Rotations.Melee.Samurai.md) | Basisklasse des Jobs Samurai mit seinen Aktionen und die Rotationen für ihn. | 124 | 1 | 4 | 5 | 114 |
| [Rotations.Melee.Viper](Rotations.Melee.Viper.md) | Basisklasse des Jobs Viper mit seinen Aktionen und die Rotationen für ihn. | 179 | 1 | 38 | 26 | 114 |
| [Rotations.Ranged.Bard](Rotations.Ranged.Bard.md) | Basisklasse des Jobs Bard mit seinen Aktionen und die Rotationen für ihn. | 190 | 1 | 13 | 42 | 134 |
| [Rotations.Ranged.Dancer](Rotations.Ranged.Dancer.md) | Basisklasse des Jobs Dancer mit seinen Aktionen und die Rotationen für ihn. | 219 | 2 | 44 | 43 | 130 |
| [Rotations.Ranged.Machinist](Rotations.Ranged.Machinist.md) | Basisklasse des Jobs Machinist mit seinen Aktionen und die Rotationen für ihn. | 148 | 0 | 16 | 26 | 106 |
| [Rotations.Tank.DarkKnight](Rotations.Tank.DarkKnight.md) | Basisklasse des Jobs Dark Knight mit seinen Aktionen und die Rotationen für ihn. | 167 | 1 | 24 | 26 | 116 |
| [Rotations.Tank.Gunbreaker](Rotations.Tank.Gunbreaker.md) | Basisklasse des Jobs Gunbreaker mit seinen Aktionen und die Rotationen für ihn. | 127 | 0 | 25 | 9 | 93 |
| [Rotations.Tank.Paladin](Rotations.Tank.Paladin.md) | Basisklasse des Jobs Paladin mit seinen Aktionen und die Rotationen für ihn. | 104 | 1 | 1 | 8 | 94 |
| [Rotations.Tank.Warrior](Rotations.Tank.Warrior.md) | Basisklasse des Jobs Warrior mit seinen Aktionen und die Rotationen für ihn. | 90 | 0 | 10 | 6 | 74 |
| [SourceGenerators](SourceGenerators.md) | Codeerzeuger im Bau: Einstellungen, Übersetzungen, eingebettete Rotationsdaten, Prüfung der Startreihenfolge. | 130 | 4 | 15 | 86 | 25 |
| [UI](UI.md) | Bausteine der Fenster: Symbole, Kopfzeilen, Tooltips, lesbarer Text. | 70 | 2 | 9 | 51 | 8 |
| [UI.MainWindow](UI.MainWindow.md) | Das Hauptfenster und seine Seiten. | 205 | 3 | 22 | 134 | 46 |
| [UI.SearchableConfigs](UI.SearchableConfigs.md) | Bedienelemente der Einstellungen im Hauptfenster, je Art eines. | 101 | 3 | 1 | 80 | 17 |
| [UI.TeachingMode](UI.TeachingMode.md) | Hervorhebung der nächsten Aktion auf der Kommandoleiste. | 58 | 2 | 1 | 49 | 6 |
| [UI.TeachingMode.ElementSpecial](UI.TeachingMode.ElementSpecial.md) | Grundlage der gezeichneten Hervorhebung. | 8 | 0 | 0 | 6 | 2 |
| [UI.Windows](UI.Windows.md) | Alle übrigen Fenster: nächste Aktion, Steuerung, Zeitleiste, Bestiarium, Overlay. | 340 | 8 | 38 | 210 | 84 |
| [Updaters](Updaters.md) | Was je Frame läuft: Ziele, Zustand, Bewegung, nächste Aktion, Automatik an und aus. | 229 | 4 | 55 | 153 | 17 |
| Zusammen | | 11096 | 207 | 3302 | 3231 | 4356 |
