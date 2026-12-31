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
| [Commands](Commands.md) | Chatbefehle und Ausführung der gewählten Aktion je Frame. | 68 | 1 | 0 | 61 | 6 |
| [Configuration](Configuration.md) | Einstellungen, ihre Speicherung und Übernahme alter Namen, dazu die gelernten Tabellen auf der Platte. | 289 | 6 | 0 | 210 | 73 |
| [Configuration.RotationConfig](Configuration.RotationConfig.md) | Die Optionen einer Rotation: Typen, Anzeigegrenzen, Speichern je Rotation. | 68 | 4 | 0 | 62 | 2 |
| [Configuration.Settings](Configuration.Settings.md) | Speicher der Einstellungen mit den Ebenen Allgemein, Rolle und Job, Dateien und Chatbefehl zum Setzen. | 158 | 5 | 0 | 93 | 60 |
| [Engine](Engine.md) | Dienste des Plugins und der Beobachter der Kampfereignisse (Treffer, Wirkungen, Zustände). | 82 | 2 | 0 | 77 | 3 |
| [Engine.Actions](Engine.Actions.md) | Eine Aktion des Spiels: Grunddaten, Abklingzeit, Zielwahl und die Prüfung, ob sie jetzt einsetzbar ist. | 401 | 13 | 0 | 334 | 54 |
| [Engine.Attributes](Engine.Attributes.md) | Attribute an Rotationen, Einstellungen und Aktionen, die Fenster und Auswahl lesen. | 42 | 0 | 0 | 37 | 5 |
| [Engine.Data](Engine.Data.md) | Datentypen und Aufzählungen, die Zielwahl, Automatik und Fenster teilen. | 128 | 3 | 0 | 118 | 7 |
| [Engine.Data.Resources](Engine.Data.Resources.md) | Eingebaute Listen: Aktionen, Zustände, Gebiete, Reihenfolge der Jobs. | 4 | 0 | 0 | 4 | 0 |
| [Engine.Helpers](Engine.Helpers.md) | Gemeinsame Funktionen und Regeln: Ziele, Schaden, Heilung, Zeit bis zum Tod, Bewegung, Bestiarium, Protokolle. | 1909 | 59 | 0 | 1731 | 119 |
| [Engine.Localization](Engine.Localization.md) | Übersetzung der Texte im Fenster. | 43 | 1 | 0 | 29 | 13 |
| [Engine.State](Engine.State.md) | Zustand des Kampfes je Frame: Gruppe, Gegner, angekündigte Treffer, Zeiten, Schutz. | 431 | 12 | 0 | 302 | 117 |
| [Engine.Traits](Engine.Traits.md) | Passive Verbesserungen eines Jobs und ihre Stufe. | 7 | 1 | 0 | 6 | 0 |
| [Engine.Tweaks](Engine.Tweaks.md) | Ausgleich von Animationssperre und Abklingzeit gegen Verzögerung und Bildrate. | 35 | 1 | 0 | 33 | 1 |
| [GameData](GameData.md) | Hilfsprogramm, das Aktionen, Zustände und Rotationsgerüste aus den Spieldaten erzeugt. | 20 | 0 | 0 | 20 | 0 |
| [GameData.Getters](GameData.Getters.md) | Leser je Blatt der Spieldaten. | 42 | 1 | 0 | 40 | 1 |
| [GameData.Getters.Actions](GameData.Getters.Actions.md) | Leser der Aktionen und Erzeuger ihrer Einstellungen je Job. | 28 | 0 | 0 | 28 | 0 |
| [Integrations.ActionTimeline](Integrations.ActionTimeline.md) | Aufzeichnung der eingesetzten Aktionen für das Zeitleistenfenster und ihr Export. | 32 | 0 | 0 | 26 | 6 |
| [Integrations.IPC](Integrations.IPC.md) | Austausch mit anderen Plugins, vor allem BossMod und vnavmesh, und RSRs eigene Schnittstelle. | 82 | 2 | 0 | 56 | 24 |
| [Plugin](Plugin.md) | Einstieg des Plugins: Laden und Entladen, Fenster, Zeichnen, Meldungen. | 29 | 1 | 0 | 21 | 7 |
| [Rotations.Core](Rotations.Core.md) | Die Basisklasse aller Rotationen: Reihenfolge der Entscheidungen je GCD und Fähigkeit, gemeinsame Aktionen, Gegenstände. | 653 | 15 | 0 | 519 | 119 |
| [Rotations.Duties](Rotations.Duties.md) | Zusatzaktionen besonderer Inhalte (etwa Bozja, Tiefe Gewölbe, Kreszentia) und ihre Voreinstellung. | 416 | 7 | 0 | 174 | 235 |
| [Rotations.Healer.Astrologian](Rotations.Healer.Astrologian.md) | Basisklasse des Jobs Astrologian mit seinen Aktionen und die Rotationen für ihn. | 268 | 1 | 0 | 66 | 201 |
| [Rotations.Healer.Sage](Rotations.Healer.Sage.md) | Basisklasse des Jobs Sage mit seinen Aktionen und die Rotationen für ihn. | 271 | 0 | 0 | 86 | 185 |
| [Rotations.Healer.Scholar](Rotations.Healer.Scholar.md) | Basisklasse des Jobs Scholar mit seinen Aktionen und die Rotationen für ihn. | 274 | 1 | 0 | 74 | 199 |
| [Rotations.Healer.WhiteMage](Rotations.Healer.WhiteMage.md) | Basisklasse des Jobs White Mage mit seinen Aktionen und die Rotationen für ihn. | 226 | 3 | 0 | 69 | 154 |
| [Rotations.Limited.Beastmaster](Rotations.Limited.Beastmaster.md) | Basisklasse des Jobs Beastmaster mit seinen Aktionen und die Rotationen für ihn. | 677 | 23 | 0 | 496 | 158 |
| [Rotations.Limited.BlueMage](Rotations.Limited.BlueMage.md) | Basisklasse des Jobs Blue Mage mit seinen Aktionen und die Rotationen für ihn. | 299 | 1 | 0 | 115 | 183 |
| [Rotations.Magical.BlackMage](Rotations.Magical.BlackMage.md) | Basisklasse des Jobs Black Mage mit seinen Aktionen und die Rotationen für ihn. | 200 | 1 | 0 | 51 | 148 |
| [Rotations.Magical.Pictomancer](Rotations.Magical.Pictomancer.md) | Basisklasse des Jobs Pictomancer mit seinen Aktionen und die Rotationen für ihn. | 261 | 3 | 0 | 69 | 189 |
| [Rotations.Magical.RedMage](Rotations.Magical.RedMage.md) | Basisklasse des Jobs Red Mage mit seinen Aktionen und die Rotationen für ihn. | 206 | 1 | 0 | 35 | 170 |
| [Rotations.Magical.Summoner](Rotations.Magical.Summoner.md) | Basisklasse des Jobs Summoner mit seinen Aktionen und die Rotationen für ihn. | 295 | 2 | 0 | 71 | 222 |
| [Rotations.Melee.Dragoon](Rotations.Melee.Dragoon.md) | Basisklasse des Jobs Dragoon mit seinen Aktionen und die Rotationen für ihn. | 80 | 0 | 0 | 6 | 74 |
| [Rotations.Melee.Monk](Rotations.Melee.Monk.md) | Basisklasse des Jobs Monk mit seinen Aktionen und die Rotationen für ihn. | 187 | 2 | 0 | 42 | 143 |
| [Rotations.Melee.Ninja](Rotations.Melee.Ninja.md) | Basisklasse des Jobs Ninja mit seinen Aktionen und die Rotationen für ihn. | 248 | 2 | 0 | 59 | 187 |
| [Rotations.Melee.Reaper](Rotations.Melee.Reaper.md) | Basisklasse des Jobs Reaper mit seinen Aktionen und die Rotationen für ihn. | 134 | 0 | 0 | 22 | 112 |
| [Rotations.Melee.Samurai](Rotations.Melee.Samurai.md) | Basisklasse des Jobs Samurai mit seinen Aktionen und die Rotationen für ihn. | 124 | 1 | 0 | 9 | 114 |
| [Rotations.Melee.Viper](Rotations.Melee.Viper.md) | Basisklasse des Jobs Viper mit seinen Aktionen und die Rotationen für ihn. | 179 | 1 | 0 | 64 | 114 |
| [Rotations.Ranged.Bard](Rotations.Ranged.Bard.md) | Basisklasse des Jobs Bard mit seinen Aktionen und die Rotationen für ihn. | 190 | 1 | 0 | 55 | 134 |
| [Rotations.Ranged.Dancer](Rotations.Ranged.Dancer.md) | Basisklasse des Jobs Dancer mit seinen Aktionen und die Rotationen für ihn. | 218 | 2 | 0 | 86 | 130 |
| [Rotations.Ranged.Machinist](Rotations.Ranged.Machinist.md) | Basisklasse des Jobs Machinist mit seinen Aktionen und die Rotationen für ihn. | 148 | 0 | 0 | 42 | 106 |
| [Rotations.Tank.DarkKnight](Rotations.Tank.DarkKnight.md) | Basisklasse des Jobs Dark Knight mit seinen Aktionen und die Rotationen für ihn. | 167 | 1 | 0 | 50 | 116 |
| [Rotations.Tank.Gunbreaker](Rotations.Tank.Gunbreaker.md) | Basisklasse des Jobs Gunbreaker mit seinen Aktionen und die Rotationen für ihn. | 127 | 0 | 0 | 34 | 93 |
| [Rotations.Tank.Paladin](Rotations.Tank.Paladin.md) | Basisklasse des Jobs Paladin mit seinen Aktionen und die Rotationen für ihn. | 104 | 1 | 0 | 9 | 94 |
| [Rotations.Tank.Warrior](Rotations.Tank.Warrior.md) | Basisklasse des Jobs Warrior mit seinen Aktionen und die Rotationen für ihn. | 90 | 0 | 0 | 16 | 74 |
| [SourceGenerators](SourceGenerators.md) | Codeerzeuger im Bau: Einstellungen, Übersetzungen, eingebettete Rotationsdaten, Prüfung der Startreihenfolge. | 130 | 4 | 0 | 101 | 25 |
| [UI](UI.md) | Bausteine der Fenster: Symbole, Kopfzeilen, Tooltips, lesbarer Text. | 70 | 2 | 0 | 60 | 8 |
| [UI.MainWindow](UI.MainWindow.md) | Das Hauptfenster und seine Seiten. | 204 | 3 | 0 | 155 | 46 |
| [UI.SearchableConfigs](UI.SearchableConfigs.md) | Bedienelemente der Einstellungen im Hauptfenster, je Art eines. | 101 | 3 | 0 | 81 | 17 |
| [UI.TeachingMode](UI.TeachingMode.md) | Hervorhebung der nächsten Aktion auf der Kommandoleiste. | 58 | 2 | 0 | 50 | 6 |
| [UI.TeachingMode.ElementSpecial](UI.TeachingMode.ElementSpecial.md) | Grundlage der gezeichneten Hervorhebung. | 8 | 0 | 0 | 6 | 2 |
| [UI.Windows](UI.Windows.md) | Alle übrigen Fenster: nächste Aktion, Steuerung, Zeitleiste, Bestiarium, Overlay. | 340 | 8 | 0 | 248 | 84 |
| [Updaters](Updaters.md) | Was je Frame läuft: Ziele, Zustand, Bewegung, nächste Aktion, Automatik an und aus. | 226 | 4 | 0 | 205 | 17 |
| Zusammen | | 11077 | 207 | 0 | 6513 | 4357 |
