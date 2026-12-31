# Rotations.Ranged.Bard

<!-- Written by function_docs.py; changes here are overwritten. -->

Basisklasse des Jobs Bard mit seinen Aktionen und die Rotationen für ihn.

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

## BardRotation.SongTrack

One of None, MagesBallad, ArmysPaeon, WanderersMinuet. (abgeleitet)

[BardRotation.cs](../../RotationSolver/Rotations/Ranged/Bard/BardRotation.cs)

## BRD_DefaultPvP

Defines the default PvP rotation of the Bard: its options, abilities and GCDs. This part puts The Warden's Paean ahead of an affliction under single-target defence. (beschrieben)

[BRD_Default.PVP.Defense.cs](../../RotationSolver/Rotations/Ranged/Bard/BRD_Default.PVP.Defense.cs) · [BRD_Default.PVP.cs](../../RotationSolver/Rotations/Ranged/Bard/BRD_Default.PVP.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AttackAbility(IAction, out IAction?) | Asks in this order: RepellingShotPvP, SilentNocturnePvP, EagleEyeShotPvP, EncoreOfLightPvP, base.AttackAbility(). | abgeleitet |
| DefenseSingleAbility(IAction, out IAction?) | Asks in this order: PaeanAhead(), base.DefenseSingleAbility(). | abgeleitet |
| EmergencyAbility(IAction, out IAction?) | Asks in this order: TheWardensPaeanPvP, PurifyPvP, BraveryPvP, DervishPvP, base.EmergencyAbility(). | abgeleitet |
| EmergencyGCD(IAction?, out IAction?) | Asks in this order: TheWardensPaeanPvP, PurifyPvP, base.EmergencyGCD(). | abgeleitet |
| GeneralGCD(out IAction?) | Asks in this order: ApexArrowPvP, HarmonicArrowPays(), PitchPerfectPvP, BlastArrowPvP, ApexArrowPvP, PowerfulShotPvP, base.GeneralGCD(). | abgeleitet |

## BRD_Reborn

Rotation "Reborn". (abgeleitet)

[BRD_Reborn.Dots.cs](../../RotationSolver/Rotations/Ranged/Bard/BRD_Reborn.Dots.cs) · [BRD_Reborn.Universal.cs](../../RotationSolver/Rotations/Ranged/Bard/BRD_Reborn.Universal.cs) · [BRD_Reborn.cs](../../RotationSolver/Rotations/Ranged/Bard/BRD_Reborn.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| ARMYRemainTime | = SongDuration(ArmysPaeonPvE) - ARMYTime | abgeleitet |
| AttackAbility(IAction, out IAction?) | Asks in this order: TryOpeningSong(), BattleVoicePvE, RadiantFinalePvE, RagingStrikesPvE, base.AttackAbility(), EmpyrealArrowPvE, PitchPerfectPvE, SidewinderPvE, RainOfDeathPvE, HeartbreakShotPvE, BloodletterPvE, RainOfDeathPvE … | abgeleitet |
| BetterBloodletterLogic(out IAction?) | Asks in this order: HeartbreakShotPvE, RainOfDeathPvE, BloodletterPvE. | abgeleitet |
| BiteBeatsArea(IBaseAction, out IAction?) | Asks in this order: bite. | abgeleitet |
| BurstMedicineWindow | = InBurstStatus | abgeleitet |
| CanUseApexArrow(out IAction) | Asks in this order: ApexArrowPvE, QuickNockPvE, LadonsbitePvE. | abgeleitet |
| CountDownAction(float) | Defines logic for actions to take during the countdown before combat starts. | **verlässlich** |
| DefenseAreaAbility(IAction, out IAction?) | Asks in this order: TroubadourPvE, base.DefenseAreaAbility(). | abgeleitet |
| DefenseSingleAbility(IAction, out IAction?) | Asks in this order: TroubadourPvE, base.DefenseSingleAbility(). | abgeleitet |
| DispelAbility(IAction, out IAction?) | Asks in this order: TheWardensPaeanPvE, base.DispelAbility(). | abgeleitet |
| DotGoesBeforeArea(out IAction?) | A bite that is not on its target yet, ahead of the area attack where it brings more until the enemy falls: behind it, no boss with adds ever got one (concept 03, "Fälliger DoT vor dem Flächenzauber", A1465). | 1× bestätigt |
| DotsReadyForBurst | Both bites where they are laid at all; a pack and an enemy the settings leave out get none (concept 01, A1603). | 1× bestätigt |
| EmergencyAbility(IAction, out IAction?) | Asks in this order: TheWardensPaeanPvE, base.EmergencyAbility(), BarragePvE, base.EmergencyAbility(). | abgeleitet |
| GeneralAbility(IAction, out IAction?) | Asks in this order: base.GeneralAbility(), TrySongTrackAction(), TryOpeningSong(), base.GeneralAbility(). | abgeleitet |
| GeneralGCD(out IAction?) | Asks in this order: IronJawsPvE, ResonantArrowPvE, CanUseApexArrow(), RadiantEncorePvE, BlastArrowPvE, DotGoesBeforeArea(), ShadowbitePvE, WideVolleyPvE, LadonsbitePvE, QuickNockPvE, StormbitePvE, CausticBitePvE, WindbitePvE … | abgeleitet |
| GetNextSongTrack(SongTrack) | Returns the song that follows in the configured order of FirstSong, SecondSong and ThirdSong; any song that is neither first nor second leads back to FirstSong. | beschrieben |
| HealSingleAbility(IAction, out IAction?) | Asks in this order: NaturesMinnePvE, SecondWindPvE, base.HealSingleAbility(). | abgeleitet |
| InBurstStatus | True while the Bard's burst buffs the player's level offers are up together: Raging Strikes, with Battle Voice and Radiant Finale added once learned. | beschrieben |
| MAGERemainTime | = SongDuration(MagesBalladPvE) - MAGETime | abgeleitet |
| MoveBackAbility(IAction, out IAction?) | Asks in this order: RepellingShotPvE, base.MoveBackAbility(). | abgeleitet |
| OpenerDots | = InCombat && CombatElapsedLess(7.5f) | abgeleitet |
| SongTrackToSong(SongTrack) | Converts the configured song choice to the gauge's Song value; Song.None for an unknown choice. | beschrieben |
| TryOpeningSong(out IAction?) | Asks in this order: TrySongTrackAction(). | abgeleitet |
| TrySongTrackAction(SongTrack, out IAction?) | Asks in this order: TheWanderersMinuetPvE, MagesBalladPvE, ArmysPaeonPvE. | abgeleitet |
| WANDRemainTime | The time left in a song when the next one starts: its duration from the game, less the uptime set above. | 1× bestätigt |

## ChurinBRD

Rotation "Churin BRD". (abgeleitet)

[ChurinBRD.cs](../../RotationSolver/Rotations/Ranged/Bard/ChurinBRD.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| ArmyRemainTime | = SongMaxDuration - ArmyTime | abgeleitet |
| ArmyTime | = GetSongUptime(33f, 36f, CustomArmyTime) | abgeleitet |
| AttackAbility(IAction, out IAction?) | Asks in this order: TryUseRadiantFinale(), TryUseBattleVoice(), TryUseRagingStrikes(), TryUseHeartBreakShot(), TryUseSideWinder(), base.AttackAbility(). | abgeleitet |
| BurstActions | Returns the burst buffs known at the player's level: Raging Strikes, Battle Voice, Radiant Finale. Built on first read and never refreshed on this instance, even if the level changes. | beschrieben |
| BurstEndGCD(uint) | = StatusHelper.PlayerHasStatus(true, BurstStatus) && StatusHelper.PlayerWillStatusEndGCD(gcdCount, DataCenter.CalculatedActionAhead, true, BurstStatus) | abgeleitet |
| BurstStatus | Returns the statuses of the burst buffs known at the player's level (Raging Strikes, Battle Voice, Radiant Finale). Built from BurstActions on first read and never refreshed on this instance. | beschrieben |
| CanBurst | True when burst is switched on, at least one burst buff is learnt and every learnt one is enabled in the action settings. | beschrieben |
| CanBurstChanged | True once after CanBurst has flipped in either direction since the last read. Reading it stores the new state, so the next read returns false. | beschrieben |
| CanDoTMobs | = !DoTsBoss \|\| TargetIsBoss | abgeleitet |
| CanSpendSoulVoice | True when Apex Arrow should go, always with at least 80 Soul Voice: in Wanderer's Minuet during the burst at 100 or near its end, in Mage's Ballad at 100 unless Iron Jaws is due or with 18 s or less of song left. | beschrieben |
| CanUseArmysPaeon | True when Army's Paeon may start under the chosen song cycle, normally after Mage's Ballad has run its time. With custom song timings it is always false unless Sandbag Mode is on. | beschrieben |
| CanUseBattleVoice | True when the order of burst buffs lets Battle Voice go: before Radiant Finale in the first standard cycle, otherwise after it, in Wanderer's Minuet or once just after burst became possible. Always false with custom song timings. | beschrieben |
| CanUseEmpyrealArrow | True when Empyreal Arrow is off cooldown and enough of the GCD is left to weave it. The later checks on its remaining recast can never give true. | beschrieben |
| CanUseEnhancedFiller | = (HasBarrage \|\| HasHawksEye) && !IsLastGCD(ActionID.RefulgentArrowPvE, ActionID.StraightShotPvE) | abgeleitet |
| CanUseMagesBallad | True when Mage's Ballad may start: late in the weave after Wanderer's Minuet with its Repertoire spent, after Army's Paeon while Wanderer's Minuet is on cooldown, or without a song once another song has been used. | beschrieben |
| CanUseRadiantFinale | True when the order of burst buffs lets Radiant Finale go: in Wanderer's Minuet, or outside it once just after burst became possible. After the first cycle it leads Battle Voice; with custom song timings it is always false. | beschrieben |
| CanUseWanderersMinuet | True when The Wanderer's Minuet may start: as the first song in the weave slot of the chosen cycle, after Army's Paeon has run its time, or without a song while both others are on cooldown. | beschrieben |
| CausticBite | = field ??= CausticBitePvE.EnoughLevel ? CausticBitePvE : VenomousBitePvE | abgeleitet |
| CountDownAction(float) | Chooses the countdown action: opener potion, Heartbreak Shot shortly before the pull in the 3-6-9 cycle if enabled, and a damage-over-time shot at the pull. Marks the fight as being in its first song cycle. | beschrieben |
| DisplayRotationStatus() | Draws the status tab: GCD and weave timing, Empyreal Arrow's recast against the GCD, both damage-over-time effects on the target and whether the burst is running. | beschrieben |
| DoTActions | = field ??= \[Stormbite, CausticBite\] | abgeleitet |
| DoTsEnding(IBaseAction) | True when the player's effect from this action is on the current target and runs out within one GCD plus a short buffer; false when it is not there at all. | beschrieben |
| ElapsedIsMoreThanGCD(IBaseAction) | True when the action is on cooldown and was used more than one GCD length ago; false when it is ready. | beschrieben |
| EmergencyAbility(IAction, out IAction?) | Asks in this order: TryUseEmpyrealArrow(), TryUseBarrage(), TryUsePitchPerfect(), base.EmergencyAbility(). | abgeleitet |
| EmpyrealArrowTimingCheck | Decides whether the song phase allows Empyreal Arrow: always with the standard cycles, by phase in the 3-6-9 cycle, and never with custom song timings. | beschrieben |
| FirstPotionTiming | First custom potion time in seconds of combat; 0 means the opener potion. Setting it rebuilds the timing list of the shared potion manager, which only the Custom strategy reads. | beschrieben |
| GeneralAbility(IAction, out IAction?) | Asks in this order: TryUseSong(), base.GeneralAbility(). | abgeleitet |
| GeneralGCD(out IAction?) | Asks in this order: TryUseIronJaws(), TryUseDoTs(), TryUseBurst(), TryUseApexArrow(), TryUseBlastArrow(), TryUseFiller(), base.GeneralGCD(). | abgeleitet |
| GetSongUptime(float, float, float) | = SongTimings switch { SongTiming.Standard or SongTiming.AdjustedStandard =\> standard, SongTiming.Cycle369 =\> cycle369, SongTiming.Custom =\> custom, \_ =\> 0f } | abgeleitet |
| InBurst | True while every burst buff known at the player's level is active on him from himself, so only the overlap of all of them counts; false when none is learnt. | beschrieben |
| InOddMinuteWindow | = InMages && SongTime \> 15f | abgeleitet |
| Is369 | = SongTimings == SongTiming.Cycle369 | abgeleitet |
| IsCustom | = SongTimings == SongTiming.Custom | abgeleitet |
| IsInSandbagMode | True with Sandbag Mode on while the burst buffs are on cooldown and it is not a burst inside Wanderer's Minuet; the damage actions then hold back. | beschrieben |
| IsMedicated | = StatusHelper.PlayerHasStatus(true, StatusID.Medicated) && !StatusHelper.PlayerWillStatusEnd(0f, true, StatusID.Medicated) | abgeleitet |
| IsStandardTiming | = SongTimings is SongTiming.Standard or SongTiming.AdjustedStandard | abgeleitet |
| MageRemainTime | = SongMaxDuration - MageTime | abgeleitet |
| MageTime | = GetSongUptime(42f, 39f, CustomMageTime) | abgeleitet |
| OpenerPotionTime | Seconds before the pull for the opener potion, kept in the shared potion manager. At 0 the potion goes in the first Wanderer's Minuet of the fight instead. | beschrieben |
| PotionUsageEnabled | { get =\> ChurinPotions.Enabled; set =\> ChurinPotions.Enabled = value; } | abgeleitet |
| PotionUsagePresets | { get =\> ChurinPotions.Strategy; set =\> ChurinPotions.Strategy = value; } | abgeleitet |
| RecastIsLessThanGCD(IBaseAction) | True when the action is ready or returns within one GCD length. | beschrieben |
| SecondPotionTiming | Second custom potion time in seconds of combat; 0 is treated as an opener potion. Setting it rebuilds the timing list of the shared potion manager, which only the Custom strategy reads. | beschrieben |
| ShouldBlockSongSwap(ActionID, ActionID) | = !EnableSandbagMode && (IsLastAbility(prev1) \|\| IsLastAbility(prev2)) | abgeleitet |
| ShouldSwapSong | True when no song plays or the running one has reached its configured uptime; leaving Army's Paeon also needs the late weave window. | beschrieben |
| SongList | Returns the songs known at the player's level in priority order: The Wanderer's Minuet, Mage's Ballad, Army's Paeon. Built on first read and never refreshed on this instance. | beschrieben |
| Stormbite | = field ??= StormbitePvE.EnoughLevel ? StormbitePvE : WindbitePvE | abgeleitet |
| TargetHasDoT(IBaseAction) | = CurrentTarget != null && action.Setting.TargetStatusProvide != null && CurrentTarget.HasStatus(true, action.Setting.TargetStatusProvide) | abgeleitet |
| TargetIsBoss | True when the current target is a boss by its rank or by its estimated time to kill; false without a target. | beschrieben |
| ThirdPotionTiming | Third custom potion time in seconds of combat; 0 is treated as an opener potion. Setting it rebuilds the timing list of the shared potion manager, which only the Custom strategy reads. | beschrieben |
| TryUseAoE(out IAction?) | Asks in this order: procAoE, LadonsbitePvE, QuickNockPvE. | abgeleitet |
| TryUseApexArrow(out IAction?) | Asks in this order: ApexArrowPvE. | abgeleitet |
| TryUseArmys(out IAction?) | Asks in this order: ArmysPaeonPvE. | abgeleitet |
| TryUseBarrage(out IAction?) | Asks in this order: BarragePvE. | abgeleitet |
| TryUseBattleVoice(out IAction?) | Asks in this order: BattleVoicePvE. | abgeleitet |
| TryUseBlastArrow(out IAction?) | Asks in this order: BlastArrowPvE. | abgeleitet |
| TryUseBloodletterVariant(out IAction?, bool) | Asks in this order: RainOfDeathPvE, HeartbreakShotPvE, BloodletterPvE. | abgeleitet |
| TryUseBurst(out IAction?) | Asks in this order: TryUseRadiantEncore(), TryUseApexArrow(), TryUseBlastArrow(), TryUseResonantArrow(), TryUseIronJaws(), TryUseFiller(), base.GeneralGCD(). | abgeleitet |
| TryUseDoTs(out IAction?) | Asks in this order: Stormbite, CausticBite, Stormbite, CausticBite. | abgeleitet |
| TryUseEmpyrealArrow(out IAction?) | Asks in this order: EmpyrealArrowPvE. | abgeleitet |
| TryUseFiller(out IAction?) | Asks in this order: TryUseAoE(), procArrow, BurstShotPvE. | abgeleitet |
| TryUseHeartBreakShot(out IAction?) | Asks in this order: HeartbreakShotPvE, TryUseBloodletterVariant(). | abgeleitet |
| TryUseIronJaws(out IAction?) | Asks in this order: IronJawsPvE. | abgeleitet |
| TryUseMagesBallad(out IAction?) | Asks in this order: MagesBalladPvE. | abgeleitet |
| TryUsePitchPerfect(out IAction?) | Asks in this order: PitchPerfectPvE. | abgeleitet |
| TryUseRadiantEncore(out IAction?) | Asks in this order: RadiantEncorePvE. | abgeleitet |
| TryUseRadiantFinale(out IAction?) | Asks in this order: RadiantFinalePvE. | abgeleitet |
| TryUseRagingStrikes(out IAction?) | Asks in this order: RagingStrikesPvE. | abgeleitet |
| TryUseResonantArrow(out IAction?) | Asks in this order: ResonantArrowPvE. | abgeleitet |
| TryUseSideWinder(out IAction?) | Asks in this order: SidewinderPvE. | abgeleitet |
| TryUseSong(out IAction?) | Asks in this order: TryUseWanderersMinuet(), TryUseMagesBallad(), TryUseArmys(). | abgeleitet |
| TryUseWanderersMinuet(out IAction?) | Asks in this order: TheWanderersMinuetPvE. | abgeleitet |
| UpdateCustomTimings() | ChurinPotions.CustomTimings = new Potions.CustomTimingsData { Timings = \[FirstPotionTiming, SecondPotionTiming, ThirdPotionTiming\] }; | abgeleitet |
| WandRemainTime | = SongMaxDuration - WandTime | abgeleitet |
| WandTime | = GetSongUptime(42f, 42f, CustomWandTime) | abgeleitet |
| WeaponAhead | = WeaponRemain + DataCenter.CalculatedActionAhead | abgeleitet |
| WouldUseDoTs | True when Stormbite or Caustic Bite is missing on the current target, or running out while Iron Jaws is not learnt; respects the boss-only option. | beschrieben |
| WouldUseIronJaws | True when Iron Jaws is due: both damage-over-time effects are on the target and one runs out by about the next GCD outside the burst, or the burst buffs are about to end. | beschrieben |

## ChurinBRD.ChurinBRDPotions

BRD-specific potion manager that extends base potion logic with job-specific conditions. (1× bestätigt)

[ChurinBRD.cs](../../RotationSolver/Rotations/Ranged/Bard/ChurinBRD.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| IsConditionMet() | As Potions.IsConditionMet: Validates current game state conditions for potion usage True if conditions are met for potion usage  | abgeleitet |
| IsTimingValid(float) | As Potions.IsTimingValid: Checks if the given timing is valid for potion usage at the current combat time.  | abgeleitet |

## ChurinBRD.SongTiming

One of Standard, AdjustedStandard, Cycle369, Custom. (abgeleitet)

[ChurinBRD.cs](../../RotationSolver/Rotations/Ranged/Bard/ChurinBRD.cs)

## ChurinBRD.WandererWeave

One of Early, Late. (abgeleitet)

[ChurinBRD.cs](../../RotationSolver/Rotations/Ranged/Bard/ChurinBRD.cs)
