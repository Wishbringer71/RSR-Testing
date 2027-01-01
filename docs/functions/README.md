# Die Funktionen des Codes: Inhaltsverzeichnis

<!-- Written by function_docs.py; changes here are overwritten. -->

Was jede Funktion tut, wo sie steht und wie oft ihre Beschreibung am heutigen Code bestätigt ist. Regeln, Bedeutung
der Stände und Grenzen: [Konzept 27](../rotation-flow/27-function-documentation.md).

Suchen: `python3 .github/scripts/audit/function_docs.py find <Wort>`; Aufrufer und Aufgerufene einer Funktion:
`python3 .github/scripts/audit/function_docs.py show <Name>`.

- [Typen von A bis Z](types.md)
- [Von den Konzepten zum Code](concepts.md)

## Seiten

| Seite | Was dort steht | Einträge | verlässlich | 1× bestätigt | beschrieben | Auszug | abgeleitet |
|---|---|---|---|---|---|---|---|
| [Commands](Commands.md) | Chatbefehle und Ausführung der gewählten Aktion je Frame. | 4 | 0 | 1 | 3 | 0 | 0 |
| [Commands.RSCommands](Commands.RSCommands.md) | Typ aus Commands | 65 | 1 | 2 | 56 | 0 | 6 |
| [Configuration](Configuration.md) | Einstellungen, ihre Speicherung und Übernahme alter Namen, dazu die gelernten Tabellen auf der Platte. | 175 | 5 | 75 | 76 | 0 | 19 |
| [Configuration.OtherConfiguration](Configuration.OtherConfiguration.md) | Typ aus Configuration | 127 | 1 | 28 | 45 | 0 | 53 |
| [Configuration.RotationConfig](Configuration.RotationConfig.md) | Die Optionen einer Rotation: Typen, Anzeigegrenzen, Speichern je Rotation. | 68 | 4 | 42 | 20 | 0 | 2 |
| [Configuration.Settings](Configuration.Settings.md) | Speicher der Einstellungen mit den Ebenen Allgemein, Rolle und Job, Dateien und Chatbefehl zum Setzen. | 117 | 4 | 0 | 60 | 0 | 53 |
| [Configuration.Settings.ConfigStore](Configuration.Settings.ConfigStore.md) | Typ aus Configuration.Settings | 41 | 1 | 1 | 32 | 0 | 7 |
| [Engine](Engine.md) | Dienste des Plugins und der Beobachter der Kampfereignisse (Treffer, Wirkungen, Zustände). | 27 | 0 | 8 | 14 | 0 | 5 |
| [Engine.Actions](Engine.Actions.md) | Eine Aktion des Spiels: Grunddaten, Abklingzeit, Zielwahl und die Prüfung, ob sie jetzt einsetzbar ist. | 223 | 8 | 97 | 80 | 0 | 38 |
| [Engine.Actions.ActionBasicInfo](Engine.Actions.ActionBasicInfo.md) | Typ aus Engine.Actions | 76 | 2 | 51 | 18 | 0 | 5 |
| [Engine.Actions.ActionTargetInfo](Engine.Actions.ActionTargetInfo.md) | Typ aus Engine.Actions | 137 | 3 | 44 | 74 | 0 | 16 |
| [Engine.Attributes](Engine.Attributes.md) | Attribute an Rotationen, Einstellungen und Aktionen, die Fenster und Auswahl lesen. | 42 | 0 | 17 | 20 | 0 | 5 |
| [Engine.Data](Engine.Data.md) | Datentypen und Aufzählungen, die Zielwahl, Automatik und Fenster teilen. | 129 | 3 | 76 | 43 | 0 | 7 |
| [Engine.Data.Resources](Engine.Data.Resources.md) | Eingebaute Listen: Aktionen, Zustände, Gebiete, Reihenfolge der Jobs. | 4 | 0 | 0 | 4 | 0 | 0 |
| [Engine.Helpers](Engine.Helpers.md) | Gemeinsame Funktionen und Regeln: Ziele, Schaden, Heilung, Zeit bis zum Tod, Bewegung, Bestiarium, Protokolle. | 1309 | 32 | 622 | 564 | 0 | 91 |
| [Engine.Helpers.ActionTooltip](Engine.Helpers.ActionTooltip.md) | Typ aus Engine.Helpers | 87 | 2 | 54 | 30 | 0 | 1 |
| [Engine.Helpers.CrucibleBoard](Engine.Helpers.CrucibleBoard.md) | Typ aus Engine.Helpers | 187 | 8 | 139 | 36 | 0 | 4 |
| [Engine.Helpers.CrucibleRoute](Engine.Helpers.CrucibleRoute.md) | Typ aus Engine.Helpers | 44 | 1 | 28 | 13 | 0 | 2 |
| [Engine.Helpers.GazeWatch](Engine.Helpers.GazeWatch.md) | Typ aus Engine.Helpers | 76 | 2 | 24 | 48 | 0 | 2 |
| [Engine.Helpers.ObjectHelper](Engine.Helpers.ObjectHelper.md) | Typ aus Engine.Helpers | 184 | 4 | 69 | 99 | 0 | 12 |
| [Engine.Helpers.StatusHelper](Engine.Helpers.StatusHelper.md) | Typ aus Engine.Helpers | 128 | 2 | 50 | 66 | 0 | 10 |
| [Engine.Localization](Engine.Localization.md) | Übersetzung der Texte im Fenster. | 43 | 1 | 13 | 16 | 0 | 13 |
| [Engine.State](Engine.State.md) | Zustand des Kampfes je Frame: Gruppe, Gegner, angekündigte Treffer, Zeiten, Schutz. | 16 | 0 | 5 | 9 | 0 | 2 |
| [Engine.State.DataCenter](Engine.State.DataCenter.md) | Typ aus Engine.State | 460 | 8 | 129 | 206 | 0 | 117 |
| [Engine.Traits](Engine.Traits.md) | Passive Verbesserungen eines Jobs und ihre Stufe. | 7 | 1 | 5 | 1 | 0 | 0 |
| [Engine.Tweaks](Engine.Tweaks.md) | Ausgleich von Animationssperre und Abklingzeit gegen Verzögerung und Bildrate. | 35 | 1 | 20 | 13 | 0 | 1 |
| [Engine.Watcher](Engine.Watcher.md) | Typ aus Engine | 70 | 1 | 22 | 46 | 0 | 1 |
| [GameData](GameData.md) | Hilfsprogramm, das Aktionen, Zustände und Rotationsgerüste aus den Spieldaten erzeugt. | 20 | 0 | 6 | 14 | 0 | 0 |
| [GameData.Getters](GameData.Getters.md) | Leser je Blatt der Spieldaten. | 42 | 1 | 20 | 21 | 0 | 0 |
| [GameData.Getters.Actions](GameData.Getters.Actions.md) | Leser der Aktionen und Erzeuger ihrer Einstellungen je Job. | 28 | 0 | 11 | 17 | 0 | 0 |
| [Integrations.ActionTimeline](Integrations.ActionTimeline.md) | Aufzeichnung der eingesetzten Aktionen für das Zeitleistenfenster und ihr Export. | 32 | 0 | 7 | 19 | 0 | 6 |
| [Integrations.IPC](Integrations.IPC.md) | Austausch mit anderen Plugins, vor allem BossMod und vnavmesh, und RSRs eigene Schnittstelle. | 83 | 2 | 6 | 51 | 0 | 24 |
| [Plugin](Plugin.md) | Einstieg des Plugins: Laden und Entladen, Fenster, Zeichnen, Meldungen. | 29 | 1 | 1 | 20 | 0 | 7 |
| [Rotations.Core](Rotations.Core.md) | Die Basisklasse aller Rotationen: Reihenfolge der Entscheidungen je GCD und Fähigkeit, gemeinsame Aktionen, Gegenstände. | 33 | 3 | 14 | 14 | 0 | 2 |
| [Rotations.Core.CustomRotation](Rotations.Core.CustomRotation.md) | Typ aus Rotations.Core | 608 | 10 | 310 | 190 | 0 | 98 |
| [Rotations.Core.ICustomRotation](Rotations.Core.ICustomRotation.md) | Typ aus Rotations.Core | 42 | 0 | 16 | 26 | 0 | 0 |
| [Rotations.Duties](Rotations.Duties.md) | Zusatzaktionen besonderer Inhalte (etwa Bozja, Tiefe Gewölbe, Kreszentia) und ihre Voreinstellung. | 53 | 0 | 6 | 14 | 23 | 10 |
| [Rotations.Duties.DutyRotation](Rotations.Duties.DutyRotation.md) | Typ aus Rotations.Duties | 326 | 7 | 76 | 69 | 0 | 174 |
| [Rotations.Duties.PhantomDefault](Rotations.Duties.PhantomDefault.md) | Typ aus Rotations.Duties | 49 | 0 | 2 | 27 | 18 | 2 |
| [Rotations.Healer.Astrologian](Rotations.Healer.Astrologian.md) | Basisklasse des Jobs Astrologian mit seinen Aktionen und die Rotationen für ihn. | 39 | 0 | 2 | 4 | 20 | 13 |
| [Rotations.Healer.Astrologian.AstrologianRotation](Rotations.Healer.Astrologian.AstrologianRotation.md) | Typ aus Rotations.Healer.Astrologian | 95 | 1 | 14 | 3 | 0 | 77 |
| [Rotations.Healer.Astrologian.BeirutaAST](Rotations.Healer.Astrologian.BeirutaAST.md) | Typ aus Rotations.Healer.Astrologian | 135 | 0 | 0 | 61 | 9 | 65 |
| [Rotations.Healer.Sage](Rotations.Healer.Sage.md) | Basisklasse des Jobs Sage mit seinen Aktionen und die Rotationen für ihn. | 15 | 0 | 0 | 0 | 5 | 10 |
| [Rotations.Healer.Sage.BeirutaSGE](Rotations.Healer.Sage.BeirutaSGE.md) | Typ aus Rotations.Healer.Sage | 149 | 0 | 1 | 71 | 7 | 70 |
| [Rotations.Healer.Sage.SageRotation](Rotations.Healer.Sage.SageRotation.md) | Typ aus Rotations.Healer.Sage | 69 | 0 | 9 | 7 | 0 | 53 |
| [Rotations.Healer.Sage.SGE_Reborn](Rotations.Healer.Sage.SGE_Reborn.md) | Typ aus Rotations.Healer.Sage | 44 | 0 | 6 | 22 | 12 | 4 |
| [Rotations.Healer.Scholar](Rotations.Healer.Scholar.md) | Basisklasse des Jobs Scholar mit seinen Aktionen und die Rotationen für ihn. | 51 | 1 | 9 | 12 | 19 | 10 |
| [Rotations.Healer.Scholar.BeirutaSCH](Rotations.Healer.Scholar.BeirutaSCH.md) | Typ aus Rotations.Healer.Scholar | 153 | 0 | 3 | 62 | 7 | 81 |
| [Rotations.Healer.Scholar.ScholarRotation](Rotations.Healer.Scholar.ScholarRotation.md) | Typ aus Rotations.Healer.Scholar | 75 | 0 | 6 | 7 | 0 | 62 |
| [Rotations.Healer.WhiteMage](Rotations.Healer.WhiteMage.md) | Basisklasse des Jobs White Mage mit seinen Aktionen und die Rotationen für ihn. | 52 | 2 | 11 | 6 | 19 | 14 |
| [Rotations.Healer.WhiteMage.BeirutaWHM](Rotations.Healer.WhiteMage.BeirutaWHM.md) | Typ aus Rotations.Healer.WhiteMage | 111 | 0 | 0 | 43 | 7 | 61 |
| [Rotations.Healer.WhiteMage.WhiteMageRotation](Rotations.Healer.WhiteMage.WhiteMageRotation.md) | Typ aus Rotations.Healer.WhiteMage | 66 | 0 | 11 | 9 | 0 | 46 |
| [Rotations.Limited.Beastmaster](Rotations.Limited.Beastmaster.md) | Basisklasse des Jobs Beastmaster mit seinen Aktionen und die Rotationen für ihn. | 84 | 6 | 38 | 28 | 0 | 12 |
| [Rotations.Limited.Beastmaster.BeastmasterRotation](Rotations.Limited.Beastmaster.BeastmasterRotation.md) | Typ aus Rotations.Limited.Beastmaster | 482 | 6 | 204 | 146 | 0 | 126 |
| [Rotations.Limited.Beastmaster.BST_Reborn](Rotations.Limited.Beastmaster.BST_Reborn.md) | Typ aus Rotations.Limited.Beastmaster | 140 | 4 | 56 | 63 | 9 | 8 |
| [Rotations.Limited.BlueMage](Rotations.Limited.BlueMage.md) | Basisklasse des Jobs Blue Mage mit seinen Aktionen und die Rotationen für ihn. | 6 | 0 | 3 | 1 | 0 | 2 |
| [Rotations.Limited.BlueMage.BLU_Reborn](Rotations.Limited.BlueMage.BLU_Reborn.md) | Typ aus Rotations.Limited.BlueMage | 67 | 0 | 13 | 26 | 13 | 15 |
| [Rotations.Limited.BlueMage.BlueMageRotation](Rotations.Limited.BlueMage.BlueMageRotation.md) | Typ aus Rotations.Limited.BlueMage | 243 | 1 | 51 | 45 | 0 | 146 |
| [Rotations.Magical.BlackMage](Rotations.Magical.BlackMage.md) | Basisklasse des Jobs Black Mage mit seinen Aktionen und die Rotationen für ihn. | 46 | 0 | 2 | 14 | 12 | 18 |
| [Rotations.Magical.BlackMage.BlackMageRotation](Rotations.Magical.BlackMage.BlackMageRotation.md) | Typ aus Rotations.Magical.BlackMage | 93 | 1 | 8 | 7 | 0 | 77 |
| [Rotations.Magical.BlackMage.BLM_Reborn](Rotations.Magical.BlackMage.BLM_Reborn.md) | Typ aus Rotations.Magical.BlackMage | 66 | 0 | 2 | 46 | 8 | 10 |
| [Rotations.Magical.Pictomancer](Rotations.Magical.Pictomancer.md) | Basisklasse des Jobs Pictomancer mit seinen Aktionen und die Rotationen für ihn. | 27 | 0 | 1 | 8 | 10 | 8 |
| [Rotations.Magical.Pictomancer.BeirutaPCT](Rotations.Magical.Pictomancer.BeirutaPCT.md) | Typ aus Rotations.Magical.Pictomancer | 103 | 0 | 1 | 47 | 7 | 48 |
| [Rotations.Magical.Pictomancer.PictomancerRotation](Rotations.Magical.Pictomancer.PictomancerRotation.md) | Typ aus Rotations.Magical.Pictomancer | 133 | 3 | 24 | 13 | 0 | 93 |
| [Rotations.Magical.RedMage](Rotations.Magical.RedMage.md) | Basisklasse des Jobs Red Mage mit seinen Aktionen und die Rotationen für ihn. | 25 | 0 | 0 | 6 | 12 | 7 |
| [Rotations.Magical.RedMage.BeirutaRDM](Rotations.Magical.RedMage.BeirutaRDM.md) | Typ aus Rotations.Magical.RedMage | 85 | 0 | 1 | 34 | 9 | 41 |
| [Rotations.Magical.RedMage.RedMageRotation](Rotations.Magical.RedMage.RedMageRotation.md) | Typ aus Rotations.Magical.RedMage | 101 | 1 | 6 | 8 | 0 | 86 |
| [Rotations.Magical.Summoner](Rotations.Magical.Summoner.md) | Basisklasse des Jobs Summoner mit seinen Aktionen und die Rotationen für ihn. | 12 | 0 | 2 | 2 | 3 | 5 |
| [Rotations.Magical.Summoner.ChurinSMN](Rotations.Magical.Summoner.ChurinSMN.md) | Typ aus Rotations.Magical.Summoner | 60 | 0 | 3 | 38 | 7 | 12 |
| [Rotations.Magical.Summoner.SMN_Reborn](Rotations.Magical.Summoner.SMN_Reborn.md) | Typ aus Rotations.Magical.Summoner | 60 | 2 | 25 | 17 | 12 | 4 |
| [Rotations.Magical.Summoner.SummonerRotation](Rotations.Magical.Summoner.SummonerRotation.md) | Typ aus Rotations.Magical.Summoner | 163 | 0 | 11 | 7 | 0 | 145 |
| [Rotations.Melee.Dragoon](Rotations.Melee.Dragoon.md) | Basisklasse des Jobs Dragoon mit seinen Aktionen und die Rotationen für ihn. | 15 | 0 | 1 | 0 | 11 | 3 |
| [Rotations.Melee.Dragoon.DragoonRotation](Rotations.Melee.Dragoon.DragoonRotation.md) | Typ aus Rotations.Melee.Dragoon | 65 | 0 | 3 | 2 | 0 | 60 |
| [Rotations.Melee.Monk](Rotations.Melee.Monk.md) | Basisklasse des Jobs Monk mit seinen Aktionen und die Rotationen für ihn. | 39 | 1 | 4 | 14 | 12 | 8 |
| [Rotations.Melee.Monk.ChurinMNK](Rotations.Melee.Monk.ChurinMNK.md) | Typ aus Rotations.Melee.Monk | 52 | 0 | 4 | 26 | 4 | 18 |
| [Rotations.Melee.Monk.MonkRotation](Rotations.Melee.Monk.MonkRotation.md) | Typ aus Rotations.Melee.Monk | 99 | 1 | 14 | 4 | 0 | 80 |
| [Rotations.Melee.Ninja](Rotations.Melee.Ninja.md) | Basisklasse des Jobs Ninja mit seinen Aktionen und die Rotationen für ihn. | 12 | 0 | 0 | 5 | 4 | 3 |
| [Rotations.Melee.Ninja.BeirutaNIN](Rotations.Melee.Ninja.BeirutaNIN.md) | Typ aus Rotations.Melee.Ninja | 80 | 0 | 0 | 33 | 4 | 43 |
| [Rotations.Melee.Ninja.NIN_Reborn](Rotations.Melee.Ninja.NIN_Reborn.md) | Typ aus Rotations.Melee.Ninja | 55 | 0 | 5 | 27 | 3 | 20 |
| [Rotations.Melee.Ninja.NinjaRotation](Rotations.Melee.Ninja.NinjaRotation.md) | Typ aus Rotations.Melee.Ninja | 108 | 2 | 10 | 7 | 2 | 87 |
| [Rotations.Melee.Reaper](Rotations.Melee.Reaper.md) | Basisklasse des Jobs Reaper mit seinen Aktionen und die Rotationen für ihn. | 33 | 0 | 3 | 10 | 12 | 8 |
| [Rotations.Melee.Reaper.ReaperRotation](Rotations.Melee.Reaper.ReaperRotation.md) | Typ aus Rotations.Melee.Reaper | 113 | 0 | 12 | 7 | 0 | 94 |
| [Rotations.Melee.Samurai](Rotations.Melee.Samurai.md) | Basisklasse des Jobs Samurai mit seinen Aktionen und die Rotationen für ihn. | 29 | 0 | 3 | 10 | 12 | 4 |
| [Rotations.Melee.Samurai.SamuraiRotation](Rotations.Melee.Samurai.SamuraiRotation.md) | Typ aus Rotations.Melee.Samurai | 98 | 1 | 2 | 4 | 0 | 91 |
| [Rotations.Melee.Viper](Rotations.Melee.Viper.md) | Basisklasse des Jobs Viper mit seinen Aktionen und die Rotationen für ihn. | 20 | 0 | 3 | 1 | 12 | 4 |
| [Rotations.Melee.Viper.ViperRotation](Rotations.Melee.Viper.ViperRotation.md) | Typ aus Rotations.Melee.Viper | 161 | 1 | 35 | 27 | 0 | 98 |
| [Rotations.Ranged.Bard](Rotations.Ranged.Bard.md) | Basisklasse des Jobs Bard mit seinen Aktionen und die Rotationen für ihn. | 43 | 1 | 3 | 16 | 13 | 10 |
| [Rotations.Ranged.Bard.BardRotation](Rotations.Ranged.Bard.BardRotation.md) | Typ aus Rotations.Ranged.Bard | 73 | 0 | 9 | 10 | 0 | 54 |
| [Rotations.Ranged.Bard.ChurinBRD](Rotations.Ranged.Bard.ChurinBRD.md) | Typ aus Rotations.Ranged.Bard | 79 | 0 | 1 | 49 | 4 | 25 |
| [Rotations.Ranged.Dancer](Rotations.Ranged.Dancer.md) | Basisklasse des Jobs Dancer mit seinen Aktionen und die Rotationen für ihn. | 35 | 0 | 12 | 10 | 9 | 4 |
| [Rotations.Ranged.Dancer.ChurinDNC](Rotations.Ranged.Dancer.ChurinDNC.md) | Typ aus Rotations.Ranged.Dancer | 89 | 0 | 12 | 42 | 3 | 32 |
| [Rotations.Ranged.Dancer.DancerRotation](Rotations.Ranged.Dancer.DancerRotation.md) | Typ aus Rotations.Ranged.Dancer | 98 | 2 | 20 | 10 | 0 | 66 |
| [Rotations.Ranged.Machinist](Rotations.Ranged.Machinist.md) | Basisklasse des Jobs Machinist mit seinen Aktionen und die Rotationen für ihn. | 28 | 0 | 5 | 13 | 8 | 2 |
| [Rotations.Ranged.Machinist.ChurinMCH](Rotations.Ranged.Machinist.ChurinMCH.md) | Typ aus Rotations.Ranged.Machinist | 48 | 0 | 1 | 31 | 3 | 13 |
| [Rotations.Ranged.Machinist.MachinistRotation](Rotations.Ranged.Machinist.MachinistRotation.md) | Typ aus Rotations.Ranged.Machinist | 74 | 0 | 8 | 6 | 0 | 60 |
| [Rotations.Tank.DarkKnight](Rotations.Tank.DarkKnight.md) | Basisklasse des Jobs Dark Knight mit seinen Aktionen und die Rotationen für ihn. | 85 | 0 | 19 | 32 | 12 | 22 |
| [Rotations.Tank.DarkKnight.DarkKnightRotation](Rotations.Tank.DarkKnight.DarkKnightRotation.md) | Typ aus Rotations.Tank.DarkKnight | 82 | 1 | 3 | 8 | 1 | 69 |
| [Rotations.Tank.Gunbreaker](Rotations.Tank.Gunbreaker.md) | Basisklasse des Jobs Gunbreaker mit seinen Aktionen und die Rotationen für ihn. | 27 | 0 | 4 | 5 | 11 | 7 |
| [Rotations.Tank.Gunbreaker.GunbreakerRotation](Rotations.Tank.Gunbreaker.GunbreakerRotation.md) | Typ aus Rotations.Tank.Gunbreaker | 101 | 0 | 18 | 8 | 1 | 74 |
| [Rotations.Tank.Paladin](Rotations.Tank.Paladin.md) | Basisklasse des Jobs Paladin mit seinen Aktionen und die Rotationen für ihn. | 23 | 0 | 0 | 3 | 13 | 7 |
| [Rotations.Tank.Paladin.PaladinRotation](Rotations.Tank.Paladin.PaladinRotation.md) | Typ aus Rotations.Tank.Paladin | 81 | 1 | 1 | 6 | 0 | 73 |
| [Rotations.Tank.Warrior](Rotations.Tank.Warrior.md) | Basisklasse des Jobs Warrior mit seinen Aktionen und die Rotationen für ihn. | 26 | 0 | 7 | 3 | 9 | 7 |
| [Rotations.Tank.Warrior.WarriorRotation](Rotations.Tank.Warrior.WarriorRotation.md) | Typ aus Rotations.Tank.Warrior | 65 | 0 | 2 | 5 | 1 | 57 |
| [SourceGenerators](SourceGenerators.md) | Codeerzeuger im Bau: Einstellungen, Übersetzungen, eingebettete Rotationsdaten, Prüfung der Startreihenfolge. | 130 | 4 | 15 | 86 | 0 | 25 |
| [UI](UI.md) | Bausteine der Fenster: Symbole, Kopfzeilen, Tooltips, lesbarer Text. | 70 | 2 | 8 | 52 | 0 | 8 |
| [UI.MainWindow](UI.MainWindow.md) | Das Hauptfenster und seine Seiten. | 12 | 0 | 1 | 10 | 0 | 1 |
| [UI.MainWindow.MainWindow](UI.MainWindow.MainWindow.md) | Typ aus UI.MainWindow | 194 | 3 | 21 | 125 | 0 | 45 |
| [UI.SearchableConfigs](UI.SearchableConfigs.md) | Bedienelemente der Einstellungen im Hauptfenster, je Art eines. | 101 | 3 | 1 | 80 | 0 | 17 |
| [UI.TeachingMode](UI.TeachingMode.md) | Hervorhebung der nächsten Aktion auf der Kommandoleiste. | 58 | 2 | 1 | 49 | 0 | 6 |
| [UI.TeachingMode.ElementSpecial](UI.TeachingMode.ElementSpecial.md) | Grundlage der gezeichneten Hervorhebung. | 8 | 0 | 0 | 6 | 0 | 2 |
| [UI.Windows](UI.Windows.md) | Alle übrigen Fenster: nächste Aktion, Steuerung, Zeitleiste, Bestiarium, Overlay. | 223 | 5 | 37 | 135 | 0 | 46 |
| [UI.Windows.FirstStartTutorialWindow](UI.Windows.FirstStartTutorialWindow.md) | Typ aus UI.Windows | 61 | 1 | 0 | 53 | 0 | 7 |
| [UI.Windows.FullControlWindow](UI.Windows.FullControlWindow.md) | Typ aus UI.Windows | 56 | 2 | 0 | 30 | 0 | 24 |
| [Updaters](Updaters.md) | Was je Frame läuft: Ziele, Zustand, Bewegung, nächste Aktion, Automatik an und aus. | 251 | 4 | 46 | 180 | 0 | 21 |
| Zusammen | | 11476 | 184 | 2974 | 4277 | 412 | 3629 |
