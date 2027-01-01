# Configuration.OtherConfiguration

<!-- Written by function_docs.py; changes here are overwritten. -->

Ein Typ aus Configuration.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

## OtherConfiguration

Holds the lists and learned tables kept in files beside the settings - action, status and territory lists, job orders, everything learned in play - and loads, merges, saves and resets them. (beschrieben)

[OtherConfiguration.CastStop.cs](../../RotationSolver/Configuration/OtherConfiguration.CastStop.cs) · [OtherConfiguration.Crucible.cs](../../RotationSolver/Configuration/OtherConfiguration.Crucible.cs) · [OtherConfiguration.Gazes.cs](../../RotationSolver/Configuration/OtherConfiguration.Gazes.cs) · [OtherConfiguration.LearnedSources.cs](../../RotationSolver/Configuration/OtherConfiguration.LearnedSources.cs) · [OtherConfiguration.ListFiles.cs](../../RotationSolver/Configuration/OtherConfiguration.ListFiles.cs) · [OtherConfiguration.Revision.cs](../../RotationSolver/Configuration/OtherConfiguration.Revision.cs) · [OtherConfiguration.SleepOutcomes.cs](../../RotationSolver/Configuration/OtherConfiguration.SleepOutcomes.cs) · [OtherConfiguration.cs](../../RotationSolver/Configuration/OtherConfiguration.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AimedHitConfirmed(uint) | The same for the table of aimed hits on non-tanks ( AreaShareConfirmed). | 1× bestätigt |
| AimedHitRevisionSnapshot() | A copy of the revisions of the table of aimed hits on non-tanks, as AreaRevisionSnapshot. | 1× bestätigt |
| AimedHitRevisionState | What the revisions of the hits aimed at members who are no tanks hold now, for the trace's head line. | beschrieben |
| AreaRevisionSnapshot() | A copy of the area table's revisions and the running game version, for the list window (concept 13, "Stufe 5"). | 1× bestätigt |
| AreaRevisionState | What the area table's revisions hold now, for the trace's head line. | 1× bestätigt |
| AreaShareConfirmed(uint) | Whether the running game version has confirmed the area table's figure for actionId: one clean reading at least in the running layer. | 1× bestätigt |
| CopyActionPenaltyCasts() | Returns a copy of the enemy casts seen to lay a status that damages every action, with that status, taken under their lock, for saving. | beschrieben |
| CopyAimedHitPotential() | Returns a copy of the learned table of aimed hits on members who are no tanks, taken under its lock, for saving. | beschrieben |
| CopyCrucibleCampPools() | Returns a copy of the healing a campsite rest shares out per Crucible board, in percent of maximum HP, taken under its lock, for saving. | beschrieben |
| CopyCrucibleFamiliarHits() | Returns a copy of the damage and potency of the hits Crucible familiars dealt, summed over all sessions, taken under its lock, for saving. | beschrieben |
| CopyCrucibleFamiliarLoss() | Returns a copy of the learned HP losses of Crucible familiars, taken under its lock, for saving. | beschrieben |
| CopyCrucibleFightLoads() | Returns a copy of the heaviest damage the player took per Crucible fight, in percent of maximum HP, taken under its lock, for saving. | beschrieben |
| CopyCrucibleFightNet() | Returns a copy of the learned net HP losses of the player in Crucible fights, taken under its lock, for saving. | beschrieben |
| CopyDangerousAreas() | Returns a copy of the highest player level at which each area proved dangerous, taken under its lock, for saving. | beschrieben |
| CopyDotStore() | Deep, under the gate: the readings change on the game thread while the save writes off it. | 1× bestätigt |
| CopyHarmfulCasts() | Returns a copy of the learned harmful enemy casts, taken under their lock, for a save off the game thread. | beschrieben |
| CopyHarmfulCastSightings() | Returns a deep copy of the sightings of harmful enemy casts, taken under their lock, for a save off the game thread. | beschrieben |
| CopyHitSeries() | Returns a copy of the learned number of hits per enemy hit series, taken under its lock, for saving. | beschrieben |
| CopyInterruptibleKinds() | Returns a copy of the enemy kinds seen to cast something interruptible, taken under its lock, for saving. | beschrieben |
| CopyLearnedActionSources() | Returns a copy of the enemy and area recorded for each learned action, taken under its lock, for a save off the game thread. | beschrieben |
| CopyPenaltySightings() | Returns a deep copy of the sightings of casts that lay an action-punishing status, taken under their lock, for saving. | beschrieben |
| CopySleepLocks() | Returns a copy of the marks on learned sleep limits and actions, taken under the lock of the sleep tables, for saving. | beschrieben |
| CopySleepOutcomes() | Returns a deep copy of the sleep outcomes, taken under their lock: the readings change on the game thread while the save writes off it. | beschrieben |
| CopySleepStore\`1(Dictionary\<uint, T\>) | Returns a copy of one of the sleep tables, taken under their common lock; the entries themselves are not copied. | beschrieben |
| CopyTankbusterPotential() | Returns a copy of the learned tankbuster table, taken under its lock, for saving. | beschrieben |
| CopyUnder\`1(object, Dictionary\<uint, T\>) | A copy of a learned store taken under its lock, for the save that runs beside the game thread. | 1× bestätigt |
| CountEntriesOnDisk\`1(string) | Returns how many entries the named table's file holds, read fresh from disk to check a save; -1 when the file is missing or unreadable. | beschrieben |
| CrucibleRevisionState | What the revisions of the Crucible's values by rank hold now, for the trace's head line. | 1× bestätigt |
| DropBeyondWholeHealth(Dictionary\<uint, float\>) | Removes every area share that is not finite, negative or above a whole maximum HP from the passed table and returns how many went. | beschrieben |
| DropHarmfulCastsLearnedHidden(Dictionary\<uint, int\>) | Removes the entries learned before only shown statuses counted from the passed table and returns how many went. | beschrieben |
| GameVersion | The running game version with its expansions, read once it can be read; null until then. For the locks of stage 4, which hold only in the version that saw them (concept 13, rule 6). | **verlässlich** |
| GetChangesPath(string) | Returns the path of a list's file in the ListChanges folder of the plugin's configuration directory; for an empty name the folder itself. | beschrieben |
| GetFile(string) | Returns the store with that name, matched exactly; throws an ArgumentException when there is none. | beschrieben |
| GetFilePath(string) | = Path.Combine(Svc.PluginInterface.ConfigDirectory.FullName, $"{name}.json") | abgeleitet |
| HitSeriesShareConfirmed(uint) | Whether the running game version has confirmed the learned damage of a series of actionId with a whole series, as AreaShareConfirmed: asked before the figure holds a party heal tool back. | 1× bestätigt |
| InitAsync(CancellationToken) | Loads every stored list and learned table in parallel on pool threads and creates the folder for the list changes; ends when all are loaded. | beschrieben |
| IsGazeRefuted(uint, bool) | Whether the running game version refuted the reading of this cast as a gaze of this kind. | beschrieben |
| IsLearnedAction(uint) | Whether one of the stores whose key is an enemy action holds action. | 1× bestätigt |
| IsListEnvelope(string) | True when the text is a JSON object with exactly an integer Version and a Data field, the wrapped list format. Throws when the text is no JSON. | beschrieben |
| IsValidAreaShare(float) | Whether an area share is one the table can hold: finite, not negative, at most a whole maximum HP (A298). | 1× bestätigt |
| IsVersionText(string?) | True for a text of ASCII digits and dots with at least one digit; false for null or empty. | beschrieben |
| IsWithinWholeHealth(float) | Whether a learned area share is one the measurement stores: at most the member's whole maximum HP. | 1× bestätigt |
| KeptUnread(string, string, bool, object?) | A file that was there when the load began and is still there unread: held by another program, or unreadable and not set aside. | 1× bestätigt |
| MarkLoaded(string) | \_loadedStores\[name\] = true; | abgeleitet |
| MeasureAimedHit(uint, TankbusterReading, bool) | One stored series of a cast aimed at a non-tank into its table's revisions (A540). | 1× bestätigt |
| MeasureAreaSeriesSpan(uint, float, bool) | One reading of how long a listed area series hit after its first landing, in seconds, into its revisions; clean for a whole series, at its end, as MeasureHitSeries. | 1× bestätigt |
| MeasureAreaShare(uint, float, bool) | Puts one area reading - the share a landing measured, or the rating 0 of an action without a value - into the table's revisions and saves. | beschrieben |
| MeasureCrucibleByRank(CrucibleRankStore, uint, int, bool) | One reading of a value at a rank (its key from CrucibleBoard.RankKey, slot Value) into the revision of its store (concept 13, "Stufe 7", A1050); the store sets the table and saves it. | 1× bestätigt |
| MeasureHitSeries(uint, int, int, float, bool, bool) | One reading of a series of hits on the player into its revisions (concept 13, "Stufe 6"): how many hits it counted, the longest gap between two of them in milliseconds, and the damage all its hits did to him, unmitigated (concept 08, "Die … | beschrieben |
| MeasureMarkerHit(string, uint, float, out string?) | One hit of actionId delay seconds after the tankbuster marker of key into TankbusterMarkerHits (concept 09, A340; concept 13, "Stufe 6", Markertreffer). | beschrieben |
| MeasureTankbuster(uint, TankbusterReading, bool) | One stored tankbuster series into the table's revisions; the entry is set under TankbusterPotentialGate. | 1× bestätigt |
| NoteGazeRefuted(uint, bool) | Keeps over a restart that the packet of this cast refuted its reading. Without a readable game version nothing is kept: nothing would tell when to ask again. | beschrieben |
| NoteSpread(TankbusterMarkerHit, float, string?) | Adds the reading to the shortest and longest delay of the running game version and returns whether they now lie further apart than a set delay scatters. Not in a version that cannot be read. | beschrieben |
| ParseList\`1(string) | The content of a list file, in upstream's envelope or, as before 7.5.8.29 and in the learned tables, without. | 1× bestätigt |
| ReadFile\`1(string) | Reads and parses a list file, wrapped or not. Returns null when it is missing, held by another program or unreadable; an unreadable one is renamed to .corrupt and reported as a system warning. | beschrieben |
| ReadGameVersion() | Returns the client's game version joined with its expansion versions by slashes, or null while the main version cannot be read. Expansion slots without a valid version are left out; a failure is logged once per session. | beschrieben |
| ReadList\`1(string, string, out bool) | Reads a list in upstream's format (7.5.8.29): the data in an envelope, the last written state beside it and the state before that as .bak (concept 24, "Schreiben von Dateien: verweigert ist kein Fehler"). | 1× bestätigt |
| RecordOccultWeakness(uint, StatusID) | Records a weakness seen on an enemy in the table of the present Occult Crescent zone, in memory only. Returns true when it was new; false for id 0, an enemy with a built-in weakness, or outside both zones. | beschrieben |
| ResetAdloquiumTankPriority() | = ResetFile(nameof(AdloquiumTankPriority)) | abgeleitet |
| ResetDancePartnerPriority() | = ResetFile(nameof(DancePartnerPriority)) | abgeleitet |
| ResetDangerousStatus() | = ResetFile(nameof(DangerousStatus)) | abgeleitet |
| ResetFile(string) | Returns the list to its built-in or empty state and saves it in the background, even when its load had failed this session. | beschrieben |
| ResetHostileCastingArea() | = ResetFile(nameof(HostileCastingArea)) | abgeleitet |
| ResetHostileCastingKnockback() | = ResetFile(nameof(HostileCastingKnockback)) | abgeleitet |
| ResetHostileCastingStop() | = ResetFile(nameof(HostileCastingStop)) | abgeleitet |
| ResetHostileCastingTank() | = ResetFile(nameof(HostileCastingTank)) | abgeleitet |
| ResetInvincibleStatus() | = ResetFile(nameof(InvincibleStatus)) | abgeleitet |
| ResetKardiaTankPriority() | = ResetFile(nameof(KardiaTankPriority)) | abgeleitet |
| ResetNoCastingStatus() | = ResetFile(nameof(NoCastingStatus)) | abgeleitet |
| ResetOccultWeaknessRecords() | Empties the weaknesses recorded for enemies of both Occult Crescent zones, in memory and in their files, whether the files were loaded in this session or not. | beschrieben |
| ResetPriorityStatus() | = ResetFile(nameof(PriorityStatus)) | abgeleitet |
| ResetTheBalancePriority() | = ResetFile(nameof(TheBalancePriority)) | abgeleitet |
| ResetTheSpearPriority() | = ResetFile(nameof(TheSpearPriority)) | abgeleitet |
| Save() | Writes every stored list and learned table: takes the content on the calling thread, then writes one after another on a pool thread. A failed write is logged and does not stop the others; stores that were not loaded are left out. | beschrieben |
| SaveActionPenaltyCasts() | = SaveList(nameof(ActionPenaltyCasts)) | abgeleitet |
| SaveActionPenaltySightings() | = SaveList(nameof(ActionPenaltySightings)) | abgeleitet |
| SaveAdloquiumTankPriority() | = SaveList(nameof(AdloquiumTankPriority)) | abgeleitet |
| SaveAreaPotentialUnmitigated() | = SaveList(nameof(AreaPotentialUnmitigated)) | abgeleitet |
| SaveBeneficialPositions() | = SaveList(nameof(BeneficialPositions)) | abgeleitet |
| SaveCrucibleCampPools() | = SaveList(nameof(CrucibleCampPools)) | abgeleitet |
| SaveCrucibleFamiliarHits() | = SaveList(nameof(CrucibleFamiliarHits)) | abgeleitet |
| SaveCrucibleFamiliarHitsByRank() | = SaveList(nameof(CrucibleFamiliarHitsByRank)) | abgeleitet |
| SaveCrucibleFamiliarLoss() | = SaveList(nameof(CrucibleFamiliarLoss)) | abgeleitet |
| SaveCrucibleFamiliarLossByRank() | = SaveList(nameof(CrucibleFamiliarLossByRank)) | abgeleitet |
| SaveCrucibleFamiliarRank() | K7 of the Crucible (concept 21, "Leveln", A799): writes the familiars' true ranks. | 1× bestätigt |
| SaveCrucibleFamiliarRuns() | Z29 of the Crucible (concept 21, "Score mit Risiko", A1062): writes the runs kept per board. | 1× bestätigt |
| SaveCrucibleFightLoads() | = SaveList(nameof(CrucibleFightLoads)) | abgeleitet |
| SaveCrucibleFightLoadsByRank() | = SaveList(nameof(CrucibleFightLoadsByRank)) | abgeleitet |
| SaveCrucibleFightNet() | = SaveList(nameof(CrucibleFightNet)) | abgeleitet |
| SaveCrucibleFightNetByRank() | = SaveList(nameof(CrucibleFightNetByRank)) | abgeleitet |
| SaveCrucibleHpPoints() | A1011 of the Crucible (concept 21, "Gerade der LP-Punkte"): writes what a board's result gave for the HP at the end. | 1× bestätigt |
| SaveCrucibleSpoilsYield() | K13 of the Crucible (concept 21, "Plätze über das Brett", A1009): writes what the spoils of a fight brought. | 1× bestätigt |
| SaveDancePartnerPriority() | = SaveList(nameof(DancePartnerPriority)) | abgeleitet |
| SaveDangerousAreas() | = SaveList(nameof(DangerousAreas)) | abgeleitet |
| SaveDotOnParty() | = SaveList(nameof(DotOnParty)) | abgeleitet |
| SaveHarmfulCastSightings() | = SaveList(nameof(HarmfulCastSightings)) | abgeleitet |
| SaveHarmfulEnemyCasts() | = SaveList(nameof(HarmfulEnemyCasts)) | abgeleitet |
| SaveHostileCastingArea() | = SaveList(nameof(HostileCastingArea)) | abgeleitet |
| SaveHostileCastingKnockback() | = SaveList(nameof(HostileCastingKnockback)) | abgeleitet |
| SaveHostileCastingTank() | = SaveList(nameof(HostileCastingTank)) | abgeleitet |
| SaveInterruptibleCasterKinds() | = SaveList(nameof(InterruptibleCasterKinds)) | abgeleitet |
| SaveKardiaTankPriority() | = SaveList(nameof(KardiaTankPriority)) | abgeleitet |
| SaveLearnedActionSources() | = SaveList(nameof(LearnedActionSources)) | abgeleitet |
| SaveList(string) | Writes the store with that name: takes its content on the calling thread and writes on a pool thread. Throws for an unknown name; a store not loaded this session is not written. | beschrieben |
| SaveNoHostileNames() | = SaveList(nameof(NoHostileNames)) | abgeleitet |
| SaveNoProvokeNames() | = SaveList(nameof(NoProvokeNames)) | abgeleitet |
| SaveNorthHornWeaknessRecords() | = SaveList(nameof(NorthHornWeaknessRecords)) | abgeleitet |
| SaveRotationSolverRecord() | = SaveList(nameof(RotationSolverRecord)) | abgeleitet |
| SaveSleepDiminishing() | = SaveList(nameof(SleepDiminishing)) | abgeleitet |
| SaveSleepLocks() | = SaveList(nameof(SleepLocks)) | abgeleitet |
| SaveSleepOutcomes() | = SaveList(nameof(SleepOutcomes)) | abgeleitet |
| SaveSleepResistantKinds() | = SaveList(nameof(SleepResistantKinds)) | abgeleitet |
| SaveSouthHornWeaknessRecords() | = SaveList(nameof(SouthHornWeaknessRecords)) | abgeleitet |
| SaveTankbusterMarkerHits() | = SaveList(nameof(TankbusterMarkerHits)) | abgeleitet |
| SaveTankbusterMarkerWithoutHit() | = Task.WhenAll(SaveList(nameof(TankbusterMarkerWithoutHit)), SaveList(nameof(TankbusterMarkerWithoutHitGame))) | abgeleitet |
| SaveTheBalancePriority() | = SaveList(nameof(TheBalancePriority)) | abgeleitet |
| SaveTheSpearPriority() | = SaveList(nameof(TheSpearPriority)) | abgeleitet |
| SaveTracked\`1(Dictionary\<uint, T\>, string, Func\<T, T, T\>, Action\<string\>, object, string, Func\<T, bool\>?) | Saves a table learned in play: joins every entry of the file into the snapshot by higher, leaving out what keep rejects, writes it, reads it back and copies it as the backup. | beschrieben |
| SeriesRevisionState | What the revisions of the hit series, their gaps and the area series spans hold now, for the trace's head line. | 1× bestätigt |
| TankbusterConfirmed(uint) | The same for the tankbuster table ( AreaShareConfirmed). | 1× bestätigt |
| TankbusterRevisionSnapshot() | A copy of the tankbuster table's revisions, as AreaRevisionSnapshot. | 1× bestätigt |
| TankbusterRevisionState | What the tankbuster table's revisions hold now, for the trace's head line. | 1× bestätigt |
| TryReadEntriesOnDisk\`1(string, out Dictionary\<uint, T\>?) | False when the file exists but could not be read; true with null when there is none. | 1× bestätigt |
| WasLoaded(string) | True when the store finished loading in this session; otherwise logs that it will not be saved and returns false. | beschrieben |
| WriteFile(string, string, bool) | Writes a file with one writer at a time per path, retrying refused attempts with a pause, so only for pool threads. Returns whether the file holds the text; on request it also keeps the previous state and a second copy beside it. | beschrieben |
| WriteList(string, string) | Writes a list in upstream's format, with the state before it and a second copy of this one beside it. | 1× bestätigt |
