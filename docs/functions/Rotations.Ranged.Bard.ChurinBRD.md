# Rotations.Ranged.Bard.ChurinBRD

<!-- Written by function_docs.py; changes here are overwritten. -->

Ein Typ aus Rotations.Ranged.Bard.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

## ChurinBRD

Rotation "Churin BRD", a BardRotation. (abgeleitet)

[ChurinBRD.cs](../../RotationSolver/Rotations/Ranged/Bard/ChurinBRD.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| ArmyRemainTime | = SongMaxDuration - ArmyTime | abgeleitet |
| ArmyTime | = GetSongUptime(33f, 36f, CustomArmyTime) | abgeleitet |
| AttackAbility(IAction, out IAction?) | As CustomRotation.AttackAbility: The ability that attacks an enemy. | Auszug |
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
| EmergencyAbility(IAction, out IAction?) | As CustomRotation.EmergencyAbility: Determines if an emergency ability can be used. | Auszug |
| EmpyrealArrowTimingCheck | Decides whether the song phase allows Empyreal Arrow: always with the standard cycles, by phase in the 3-6-9 cycle, and never with custom song timings. | beschrieben |
| FirstPotionTiming | First custom potion time in seconds of combat; 0 means the opener potion. Setting it rebuilds the timing list of the shared potion manager, which only the Custom strategy reads. | beschrieben |
| GeneralAbility(IAction, out IAction?) | As CustomRotation.GeneralAbility: The ability that can be used anywhere. Asks in this order, each under conditions of its own: TryUseSong(), base.GeneralAbility(). | Auszug |
| GeneralGCD(out IAction?) | As CustomRotation.GeneralGCD: Attempts to use the General GCD action. | Auszug |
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
| TryUseAoE(out IAction?) | Gives the area GCD: with Barrage or Hawk's Eye up and no damage-over-time effect due, only Shadowbite (Wide Volley below its level), without falling back to the plain attack; otherwise Ladonsbite or Quick Nock. | beschrieben |
| TryUseApexArrow(out IAction?) | Gives Apex Arrow when Soul Voice should be spent: from 80, in The Wanderer's Minuet only in the burst at 100 or in its last 3 GCDs, in Mage's Ballad at 100 without a due Iron Jaws or once 18 s or less of the song remain. | beschrieben |
| TryUseArmys(out IAction?) | Gives Army's Paeon when the running song has reached its uptime: after Mage's Ballad, in the standard cycles also after the Minuet or without a song while the others are on recast. | beschrieben |
| TryUseBarrage(out IAction?) | Gives Barrage in the burst when it can be woven. While Hawk's Eye is up it waits, until the burst has 3 GCDs or less left. False in sandbag mode. | beschrieben |
| TryUseBattleVoice(out IAction?) | Gives Battle Voice with the burst on and all burst buffs enabled, in The Wanderer's Minuet or in the frame the burst switch changed. | beschrieben |
| TryUseBlastArrow(out IAction?) | Gives Blast Arrow while Apex Arrow has turned into it, but lets Iron Jaws or a missing damage-over-time effect go first. | beschrieben |
| TryUseBloodletterVariant(out IAction?, bool) | Gives the first usable of Rain of Death, Heartbreak Shot and Bloodletter; usedUp allows the last charge. | beschrieben |
| TryUseBurst(out IAction?) | Gives the GCD while all burst buffs of the level are up (Raging Strikes, Battle Voice, Radiant Finale), in the order Radiant Encore, Apex Arrow, Blast Arrow, Resonant Arrow, Iron Jaws, then the filler and the base rotation. | beschrieben |
| TryUseDoTs(out IAction?) | Applies Stormbite, then Caustic Bite (Windbite and Venomous Bite below their level), where the target lacks them. Renews one about to end only below the level of Iron Jaws. False without a target or on one the boss-only option excludes. | beschrieben |
| TryUseEmpyrealArrow(out IAction?) | Gives Empyreal Arrow while a song plays, when it is off recast, fits before the next GCD and the song cycle allows it: always in the standard cycles; in 3-6-9 depending on song and burst; never with the custom cycle. False in sandbag mode. | beschrieben |
| TryUseFiller(out IAction?) | Gives the filler GCD: the area attack first, then with Barrage or Hawk's Eye and no damage-over-time effect due Refulgent Arrow (Straight Shot below its level), else Burst Shot. | beschrieben |
| TryUseHeartBreakShot(out IAction?) | Decides when Bloodletter charges go. | beschrieben |
| TryUseIronJaws(out IAction?) | Gives Iron Jaws when one of the two damage-over-time effects on the target ends within a GCD plus 0.5 s outside the burst, or in the last GCD of the burst if Iron Jaws was not the last GCD. | 1× bestätigt |
| TryUseMagesBallad(out IAction?) | Gives Mage's Ballad when it is its turn: late in the weave after The Wanderer's Minuet once its Repertoire is spent or no enemy is in range, after Army's Paeon while the Minuet is on recast, or without a song while one of the others is. | beschrieben |
| TryUsePitchPerfect(out IAction?) | Gives Pitch Perfect in The Wanderer's Minuet: at 3 Repertoire, at 2 when Empyreal Arrow is ready within a GCD, or with any amount as the song reaches its uptime early in the weave. | beschrieben |
| TryUseRadiantEncore(out IAction?) | Gives Radiant Encore while Radiant Finale is up and all burst buffs of the level run. | beschrieben |
| TryUseRadiantFinale(out IAction?) | Gives Radiant Finale with the burst on and all burst buffs enabled, in The Wanderer's Minuet or in the frame the burst switch changed. | beschrieben |
| TryUseRagingStrikes(out IAction?) | Gives Raging Strikes late in the weave once every other burst buff in the list for the level (Battle Voice, Radiant Finale) is up, or at once in that slot when the level has none. | beschrieben |
| TryUseResonantArrow(out IAction?) | Gives Resonant Arrow when it is ready or the burst runs; its only caller asks it inside the burst, so a Resonant Arrow left over after the burst is not asked here. | beschrieben |
| TryUseSideWinder(out IAction?) | Gives Sidewinder when ready before the next GCD and it can be woven: in the burst, below the level of Radiant Finale, or while Raging Strikes is on recast. | beschrieben |
| TryUseSong(out IAction?) | Gives the next song when none plays or the running one has reached its configured uptime, asking The Wanderer's Minuet, Mage's Ballad and Army's Paeon in that order; each decides itself whether it is its turn. | beschrieben |
| TryUseWanderersMinuet(out IAction?) | Gives The Wanderer's Minuet when it is its turn: as the first song of the opener in the weave slot the cycle asks for, after Army's Paeon has reached its uptime, or without a song while both others are on recast. | beschrieben |
| UpdateCustomTimings() | ChurinPotions.CustomTimings = new Potions.CustomTimingsData { Timings = \[FirstPotionTiming, SecondPotionTiming, ThirdPotionTiming\] }; | abgeleitet |
| WandRemainTime | = SongMaxDuration - WandTime | abgeleitet |
| WandTime | = GetSongUptime(42f, 42f, CustomWandTime) | abgeleitet |
| WeaponAhead | = WeaponRemain + DataCenter.CalculatedActionAhead | abgeleitet |
| WouldUseDoTs | True when Stormbite or Caustic Bite is missing on the current target, or running out while Iron Jaws is not learnt; respects the boss-only option. | beschrieben |
| WouldUseIronJaws | True when Iron Jaws is due: both damage-over-time effects are on the target and one runs out by about the next GCD outside the burst, or the burst buffs are about to end. | beschrieben |
