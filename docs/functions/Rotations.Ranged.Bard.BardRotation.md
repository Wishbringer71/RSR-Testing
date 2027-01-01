# Rotations.Ranged.Bard.BardRotation

<!-- Written by function_docs.py; changes here are overwritten. -->

Ein Typ aus Rotations.Ranged.Bard.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

## BardRotation

Provides the Bard base for rotations: gauge values, song durations, statuses and the settings of its PvE and PvP actions. (beschrieben)

[BardRotation.Dots.cs](../../RotationSolver/Rotations/Ranged/Bard/BardRotation.Dots.cs) · [BardRotation.PvP.cs](../../RotationSolver/Rotations/Ranged/Bard/BardRotation.PvP.cs) · [BardRotation.cs](../../RotationSolver/Rotations/Ranged/Bard/BardRotation.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| BiteDot(ActionID) | What a bite brings, by its effect text: with it the planner keeps the bite off an enemy that falls before it beats the shot in its place (concept 14, "DoTs des Barden", A1294). | 1× bestätigt |
| BlastArrowPvEReady | = Service.GetAdjustedActionId(ActionID.ApexArrowPvE) == ActionID.BlastArrowPvE | abgeleitet |
| BloodletterMax | = EnhancedBloodletterTrait.EnoughLevel ? (byte)3 : (byte)2 | abgeleitet |
| DisplayBaseStatus() | Draws the Bard's debug lines: Repertoire, current and last song with its time, Soul Voice, Bloodletter charges and whether Blast Arrow is ready. | beschrieben |
| Dot(ActionID, float, Func\<float\>) | Builds the effect the DoT planner weighs a Bard DoT by: its duration in seconds, its hit and tick potency, and as filler the potency of Burst Shot, or Heavy Shot below its level. | beschrieben |
| HarmonicArrowPays(out IAction?) | Harmonic Arrow spends every charge at once and brings most per charge with all of them: it goes at the cap or a GCD before it, and earlier when the charges there are defeat the target. | 1× bestätigt |
| HasBarrage | True while the player's own Barrage effect is active on the player; says nothing about whether the action can go. | beschrieben |
| HasBattleVoice | True while the player's own Battle Voice effect is active on the player; says nothing about whether the action can go. | beschrieben |
| HasHawksEye | True while the player has Hawk's Eye, the proc that frees the stronger shot. | beschrieben |
| HasRadiantFinale | True while the player's own Radiant Finale effect is active on the player; says nothing about whether the action can go. | beschrieben |
| HasRagingStrikes | True while the player's own Raging Strikes effect is active on the player; says nothing about whether the action can go. | beschrieben |
| HasResonantArrow | = StatusHelper.PlayerHasStatus(true, StatusID.ResonantArrowReady) | abgeleitet |
| InArmys | = Song == Song.ArmysPaeon | abgeleitet |
| InMages | = Song == Song.MagesBallad | abgeleitet |
| InWanderers | = Song == Song.WanderersMinuet | abgeleitet |
| IronJawsDot() | Iron Jaws sets both timers back: its own hit and the ticks of the pair the level gives. | 1× bestätigt |
| LastSong | Gets the type of song that was last played | 1× bestätigt |
| MedicineType | = MedicineType.Dexterity | abgeleitet |
| ModifyApexArrowPvE(ref ActionSetting) | Settings of the action ApexArrowPvE: sets StatusProvide, ActionCheck, CreateConfig. | abgeleitet |
| ModifyApexArrowPvP(ref ActionSetting) | Settings of the action ApexArrowPvP: sets ActionCheck, StatusProvide, CreateConfig. | abgeleitet |
| ModifyArmysPaeonPvE(ref ActionSetting) | Settings of the action ArmysPaeonPvE: sets StatusProvide, ActionCheck, TargetType, UnlockedByQuestID, IsFriendly. | abgeleitet |
| ModifyBarragePvE(ref ActionSetting) | Settings of the action BarragePvE: sets IsFriendly, StatusProvide. | abgeleitet |
| ModifyBattleVoicePvE(ref ActionSetting) | Settings of the action BattleVoicePvE: sets StatusProvide, StatusFromSelf, TargetType, UnlockedByQuestID, CreateConfig. | abgeleitet |
| ModifyBlastArrowPvE(ref ActionSetting) | Settings of the action BlastArrowPvE: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifyBlastArrowPvP(ref ActionSetting) | Settings of the action BlastArrowPvP: sets StatusNeed, CreateConfig. | abgeleitet |
| ModifyBloodletterPvE(ref ActionSetting) | Settings of the action BloodletterPvE: changes nothing. | abgeleitet |
| ModifyBurstShotPvE(ref ActionSetting) | Settings of the action BurstShotPvE: sets StatusProvide. | abgeleitet |
| ModifyCausticBitePvE(ref ActionSetting) | Settings of the action CausticBitePvE: sets TargetStatusProvide, Dot, StatusProvide, CreateConfig. | abgeleitet |
| ModifyEmpyrealArrowPvE(ref ActionSetting) | Settings of the action EmpyrealArrowPvE: sets UnlockedByQuestID. | abgeleitet |
| ModifyEncoreOfLightPvP(ref ActionSetting) | Settings of the action EncoreOfLightPvP: sets StatusNeed, MPOverride, CreateConfig. | abgeleitet |
| ModifyHeartbreakShotPvE(ref ActionSetting) | Settings of the action HeartbreakShotPvE: changes nothing. | abgeleitet |
| ModifyHeavyShotPvE(ref ActionSetting) | Settings of the action HeavyShotPvE: sets StatusProvide. | abgeleitet |
| ModifyIronJawsPvE(ref ActionSetting) | Settings of the action IronJawsPvE: sets TargetStatusProvide, Dot, StatusProvide, CanTarget, UnlockedByQuestID, CreateConfig. | abgeleitet |
| ModifyLadonsbitePvE(ref ActionSetting) | Settings of the action LadonsbitePvE: sets StatusProvide, CreateConfig. | abgeleitet |
| ModifyMagesBalladPvE(ref ActionSetting) | Settings of the action MagesBalladPvE: sets StatusProvide, ActionCheck, TargetType, UnlockedByQuestID, IsFriendly. | abgeleitet |
| ModifyNaturesMinnePvE(ref ActionSetting) | Settings of the action NaturesMinnePvE: sets StatusProvide, CreateConfig. | abgeleitet |
| ModifyPitchPerfectPvE(ref ActionSetting) | Settings of the action PitchPerfectPvE: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifyPitchPerfectPvP(ref ActionSetting) | Settings of the action PitchPerfectPvP: sets StatusNeed, CreateConfig. | abgeleitet |
| ModifyPowerfulShotPvP(ref ActionSetting) | Settings of the action PowerfulShotPvP: sets ActionCheck. | abgeleitet |
| ModifyQuickNockPvE(ref ActionSetting) | Settings of the action QuickNockPvE: sets StatusProvide, CreateConfig. | abgeleitet |
| ModifyRadiantEncorePvE(ref ActionSetting) | Settings of the action RadiantEncorePvE: sets StatusNeed, CreateConfig. | abgeleitet |
| ModifyRadiantFinalePvE(ref ActionSetting) | Settings of the action RadiantFinalePvE: sets ActionCheck, StatusProvide, StatusFromSelf, TargetType, CreateConfig. | abgeleitet |
| ModifyRagingStrikesPvE(ref ActionSetting) | Settings of the action RagingStrikesPvE: sets IsFriendly, StatusProvide, CreateConfig. | abgeleitet |
| ModifyRainOfDeathPvE(ref ActionSetting) | Settings of the action RainOfDeathPvE: sets UnlockedByQuestID, CreateConfig. | abgeleitet |
| ModifyRefulgentArrowPvE(ref ActionSetting) | Settings of the action RefulgentArrowPvE: sets StatusNeed, UnlockedByQuestID. | abgeleitet |
| ModifyRepellingShotPvE(ref ActionSetting) | Settings of the action RepellingShotPvE: sets UnlockedByQuestID, SpecialType, BackstepDistance. | abgeleitet |
| ModifyRepellingShotPvP(ref ActionSetting) | Settings of the action RepellingShotPvP: sets SpecialType, BackstepDistance. | abgeleitet |
| ModifyResonantArrowPvE(ref ActionSetting) | Settings of the action ResonantArrowPvE: sets StatusNeed, CreateConfig. | abgeleitet |
| ModifyShadowbitePvE(ref ActionSetting) | Settings of the action ShadowbitePvE: sets StatusNeed, CreateConfig. | abgeleitet |
| ModifySidewinderPvE(ref ActionSetting) | Settings of the action SidewinderPvE: sets UnlockedByQuestID. | abgeleitet |
| ModifySilentNocturnePvP(ref ActionSetting) | Settings of the action SilentNocturnePvP: sets StatusProvide, TargetStatusProvide. | abgeleitet |
| ModifyStormbitePvE(ref ActionSetting) | Settings of the action StormbitePvE: sets TargetStatusProvide, Dot, StatusProvide, CreateConfig. | abgeleitet |
| ModifyStraightShotPvE(ref ActionSetting) | Settings of the action StraightShotPvE: sets StatusNeed. | abgeleitet |
| ModifyTheWanderersMinuetPvE(ref ActionSetting) | Settings of the action TheWanderersMinuetPvE: sets StatusProvide, ActionCheck, TargetType, UnlockedByQuestID, IsFriendly. | abgeleitet |
| ModifyTheWardensPaeanPvE(ref ActionSetting) | Settings of the action TheWardensPaeanPvE: sets StatusProvide, UnlockedByQuestID, TargetType. | abgeleitet |
| ModifyTheWardensPaeanPvP(ref ActionSetting) | Settings of the action TheWardensPaeanPvP: sets TargetStatusNeed, IsFriendly, TargetType. | abgeleitet |
| ModifyTroubadourPvE(ref ActionSetting) | Settings of the action TroubadourPvE: sets StatusProvide, StatusFromSelf, CreateConfig. | abgeleitet |
| ModifyVenomousBitePvE(ref ActionSetting) | Settings of the action VenomousBitePvE: sets TargetStatusProvide, Dot, CreateConfig. | abgeleitet |
| ModifyWideVolleyPvE(ref ActionSetting) | Settings of the action WideVolleyPvE: sets StatusNeed, CreateConfig. | abgeleitet |
| ModifyWindbitePvE(ref ActionSetting) | Settings of the action WindbitePvE: sets TargetStatusProvide, Dot, UnlockedByQuestID, CreateConfig. | abgeleitet |
| NoSong | = Song == Song.None | abgeleitet |
| PaeanAhead(out IAction?) | The Warden's Paean ahead of the affliction: its barrier nullifies the next one and then lowers the damage the player takes, so it goes while an enemy has him as his target. | 1× bestätigt |
| Repertoire | Gets the amount of Repertoire accumulated | 1× bestätigt |
| Song | Gets the type of song that is active NONE = 0, MAGE = 1, ARMY = 2, WANDERER = 3 | 1× bestätigt |
| SongDuration(IBaseAction) | How long song lasts: the "Duration" its tooltip states at the player's level, the generated table where the tooltip states none (A382). The song's duration in seconds. | 1× bestätigt |
| SongEndAfter(float) | = SongTime \<= time | abgeleitet |
| SongEndAfterGCD(uint, float) | = SongEndAfter(GCDTime(gctCount, offset)) | abgeleitet |
| SongTime | Gets the time left on the current song in seconds, less the rest of the running GCD, so what remains when the next GCD can go; negative when the song ends before that. | beschrieben |
| SongTimeRaw | = JobGauge.SongTimer / 1000f | abgeleitet |
| SoulVoice | Gets the amount of Soul Voice accumulated | 1× bestätigt |
| Stated(ActionID) | = ActionTooltip.TryStatedPotency((uint)action, out var potency) ? potency : 0f | abgeleitet |
| StrikesPotency(int) | Returns the total potency Harmonic Arrow deals with that many charges, from the per-strike potencies its tooltip states; the potency stated first when that count is not listed, 0 when none is stated. | beschrieben |
