# Rotations.Tank.DarkKnight

<!-- Written by function_docs.py; changes here are overwritten. -->

Basisklasse des Jobs Dark Knight mit seinen Aktionen und die Rotationen für ihn.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

## ChurinDRK

Rotation "ChurinDRK", a DarkKnightRotation. (abgeleitet)

[ChurinDRK.cs](../../RotationSolver/Rotations/Tank/DarkKnight/ChurinDRK.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AttackAbility(IAction, out IAction?) | = TryUseSaltedEarth(out act) \|\| TryUseShadowbringer(out act) \|\| TryUseEdgeOfShadow(out act) \|\| base.AttackAbility(nextGCD, out act) | abgeleitet |
| CanBurst | = MergedStatus.HasFlag(AutoStatus.Burst) && LivingShadowPvE.IsEnabled | abgeleitet |
| CountDownAction(float) | Returns the countdown action: the potion first; without Facepull The Blackest Night from 3 s if the stance is on, then Unmend beyond 3 yalms or Hard Slash within; with Facepull Shadowstride, then Hard Slash. Otherwise the base countdown. | beschrieben |
| CurrentParty | Holds a list of party members. Setting it stores the given list, then refills that same list from the live party if the two differ, with the player alone as the last resort. Nothing in the plugin uses it. | beschrieben |
| DefenseAreaAbility(IAction, out IAction?) | As CustomRotation.DefenseAreaAbility: The ability that defends an area. Asks in this order, each under conditions of its own: DarkMissionaryPvE, ReprisalPvE, TheBlackestNightPvE, base.DefenseAreaAbility(). | Auszug |
| DefenseSingleAbility(IAction, out IAction?) | As CustomRotation.DefenseSingleAbility: The ability that defends a single character. | Auszug |
| DisplayRotationStatus() | Draws the status tab: Disesteem, burst and odd-minute window, potion state, combo and Delirium stacks, seconds until the next planned potion and whether this is high-end content. | beschrieben |
| EmergencyAbility(IAction, out IAction?) | As CustomRotation.EmergencyAbility: Determines if an emergency ability can be used. | Auszug |
| FirstPotionTiming | First custom potion time in seconds of combat; 0 means the opener potion. Setting it rebuilds the timing list of the shared potion manager, which only the Custom strategy reads. | beschrieben |
| GeneralGCD(out IAction?) | = TryUseDisesteem(out act) \|\| TryUseBlood(out act) \|\| TryUseDeliriumCombo(out act) \|\| TryUseFiller(out act) \|\| base.GeneralGCD(out act) | abgeleitet |
| HasDisesteem | = StatusHelper.PlayerHasStatus(true, StatusID.Scorn) | abgeleitet |
| InBurstWindow | = LivingShadowPvE.EnoughLevel && ShadowTime is \> 2.5f and \<= 20f \|\| !LivingShadowPvE.EnoughLevel \|\| HasBuffs | abgeleitet |
| InOddWindow(IBaseAction) | = action.Cooldown.IsCoolingDown && action.Cooldown.ElapsedAfter(30f) && !action.Cooldown.ElapsedAfter(90f) | abgeleitet |
| IsMedicated | = StatusHelper.PlayerHasStatus(true, StatusID.Medicated) && !StatusHelper.PlayerWillStatusEnd(0, true, StatusID.Medicated) | abgeleitet |
| MoveForwardAbility(IAction, out IAction?) | = ShadowstridePvE.CanUse(out act) \|\| base.MoveForwardAbility(nextGCD, out act) | abgeleitet |
| NoCombo | = !IsLastGCD(ActionID.HardSlashPvE, ActionID.SyphonStrikePvE) | abgeleitet |
| OpenerPotionTime | Seconds before the pull for the opener potion, kept in the shared potion manager. At 0 the potion goes within the first 5 GCDs of the fight instead, before Darkside is up. | beschrieben |
| PotionUsageEnabled | { get =\> \_churinPotions.Enabled; set =\> \_churinPotions.Enabled = value; } | abgeleitet |
| PotionUsagePresets | { get =\> \_churinPotions.Strategy; set =\> \_churinPotions.Strategy = value; } | abgeleitet |
| SecondPotionTiming | Second custom potion time in seconds of combat; 0 is treated as an opener potion. Setting it rebuilds the timing list of the shared potion manager, which only the Custom strategy reads. | beschrieben |
| ShouldUseBlood(BloodStrategy, IBattleChara?) | Decides whether Bloodspiller or Quietus may go now. Automatic wants a target in melee range, Darkside, no open combo, and Delirium far off, party buffs or nearly full Blood; Conserve only the buffs or full Blood, Asap only enough Blood. | beschrieben |
| ShouldUseMp(MpStrategy) | Decides whether MP may be spent now on Edge or Flood of Darkness, and in this rotation also on The Blackest Night. Optimal goes by MP, Delirium and burst window, the others by a fixed amount. Always false below Flood of Shadow's level. | beschrieben |
| ThirdPotionTiming | Third custom potion time in seconds of combat; 0 is treated as an opener potion. Setting it rebuilds the timing list of the shared potion manager, which only the Custom strategy reads. | beschrieben |
| TryUseBlood(out IAction?) | Spends 50 Blood when the Blood strategy allows it: Quietus before Bloodspiller, or only the one the strategy names. False below 50 Blood and while the Delirium stacks of the Scarlet Delirium combo are up. | beschrieben |
| TryUseCarveAndSpit(out IAction?) | Gives Abyssal Drain, else Carve and Spit: in the burst window below 9000 MP, outside it only while Delirium is on recast for more than 20 s. | beschrieben |
| TryUseDelirium(out IAction?) | Gives Delirium after the first GCD of the fight, or Blood Weapon below its level. False with the burst off, above 70 Blood, or when Delirium or Blood Weapon is disabled. | beschrieben |
| TryUseDeliriumCombo(out IAction?) | Gives the Delirium GCDs: Impalement, then Torcleaver, Comeuppance and Scarlet Delirium, whichever step is ready; in the first 3 GCDs of a fight only between combos. | beschrieben |
| TryUseDisesteem(out IAction?) | Gives Disesteem while Scorn is up in the burst window, but only between combos: after Souleater, under Delirium with 9600 MP or more, or when the target is more than 3 yalms away, that last case also in mid-combo. False otherwise. | beschrieben |
| TryUseEdgeOfShadow(out IAction?) | Spends MP when the MP strategy allows it: Flood of Darkness if enough targets are hit, else Edge of Darkness. The two force strategies do not change that order, and below the level of Flood of Shadow nothing is spent. | beschrieben |
| TryUseFiller(out IAction?) | Gives the basic combo, area before single and later steps first, then Unmend. False while Delirium stacks are up below 9600 MP after the first 3 GCDs of the fight, so the Delirium GCDs go instead. | beschrieben |
| TryUseLivingShadow(out IAction?) | Gives Living Shadow with the burst on, in combat, after the first GCD and only while Darkside runs. | 1× bestätigt |
| TryUseSaltedEarth(out IAction?) | Gives Salt and Darkness while Salted Earth lies, in the burst window only below 6000 MP; otherwise Salted Earth. | beschrieben |
| TryUseShadowbringer(out IAction?) | Gives Shadowbringer in the burst window after MP has been spent: the first of two charges below 5000 MP, the last below 3000 MP. Outside that it spends one charge only when the second returns within a GCD. The target count is ignored. | beschrieben |
| UpdateCustomTimings() | \_churinPotions.CustomTimings = new Potions.CustomTimingsData { Timings = \[FirstPotionTiming, SecondPotionTiming, ThirdPotionTiming\] }; | abgeleitet |

## ChurinDRK.BloodStrategy

One of Automatic, Asap, Conserve, OnlyBloodspiller, OnlyQuietus. (abgeleitet)

[ChurinDRK.cs](../../RotationSolver/Rotations/Tank/DarkKnight/ChurinDRK.cs)

## ChurinDRK.ChurinDRKPotions

DRK-specific potion manager that extends base potion logic with job-specific conditions. (1× bestätigt)

[ChurinDRK.cs](../../RotationSolver/Rotations/Tank/DarkKnight/ChurinDRK.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| IsConditionMet() | Tells whether any configured tincture time is due. An opener tincture with an opener time of 0 is due once the first GCD rolls and Darkside is not up; every other time asks IsTimingValid. | beschrieben |
| IsTimingValid(float) | Tells whether a tincture set for this combat time (seconds) may go now: within 5 s before or after it and only right after Hard Slash. | 1× bestätigt |
| NextPotionTime | Returns the seconds until the next planned potion of the chosen strategy, opener excluded. 0 means none: potions are off or all planned times have passed. | beschrieben |

## ChurinDRK.MpStrategy

Player option for when MP goes into Edge or Flood of Darkness: by burst timing, at a fixed MP amount, only near the cap, or whenever affordable. ShouldUseMp reads it, and it also gates The Blackest Night. (beschrieben)

[ChurinDRK.cs](../../RotationSolver/Rotations/Tank/DarkKnight/ChurinDRK.cs)

## DRK_DefaultPvP

Rotation "Default PVP", a DarkKnightRotation. (abgeleitet)

[DRK_Default.PVP.cs](../../RotationSolver/Rotations/Tank/DarkKnight/DRK_Default.PVP.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AttackAbility(IAction, out IAction?) | As CustomRotation.AttackAbility: The ability that attacks an enemy. Asks in this order, each under conditions of its own: RampagePvP, FullSwingPvP, SaltedEarthPvP, PlungePvP, ShadowbringerPvP, SaltAndDarknessPvP, base.AttackAbility(). | Auszug |
| DefenseSingleAbility(IAction, out IAction?) | As CustomRotation.DefenseSingleAbility: The ability that defends a single character. Asks in this order, each under conditions of its own: RampartPvP, TheBlackestNightPvP, base.DefenseSingleAbility(). | Auszug |
| EmergencyAbility(IAction, out IAction?) | As CustomRotation.EmergencyAbility: Determines if an emergency ability can be used. Asks in this order, each under conditions of its own: TheBlackestNightPvP, base.EmergencyAbility(). | Auszug |
| GeneralGCD(out IAction?) | As CustomRotation.GeneralGCD: Attempts to use the General GCD action. | Auszug |

## DRK_Reborn

Rotation "Reborn", a DarkKnightRotation. (abgeleitet)

[DRK_Reborn.BlackestNight.cs](../../RotationSolver/Rotations/Tank/DarkKnight/DRK_Reborn.BlackestNight.cs) · [DRK_Reborn.HealTarget.cs](../../RotationSolver/Rotations/Tank/DarkKnight/DRK_Reborn.HealTarget.cs) · [DRK_Reborn.TankProtection.cs](../../RotationSolver/Rotations/Tank/DarkKnight/DRK_Reborn.TankProtection.cs) · [DRK_Reborn.Universal.cs](../../RotationSolver/Rotations/Tank/DarkKnight/DRK_Reborn.Universal.cs) · [DRK_Reborn.cs](../../RotationSolver/Rotations/Tank/DarkKnight/DRK_Reborn.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AreaStunBeingCastOnPack(int) | A party member casting an action that stuns in a radius around them (A560: a cast time, an effect radius, not aimed at a spot, and "Stun Duration" in its text - today Holy and Holy III; Occult Falcon is instant and aimed at a spot, so its … | 1× bestätigt |
| AttackAbility(IAction, out IAction?) | As CustomRotation.AttackAbility: The ability that attacks an enemy. | Auszug |
| BarrierAnswersDanger() | Against a tankbuster, and with the low-health strategy in an emergency. It takes more than any lesser mitigation, so it goes ahead of them. | 1× bestätigt |
| BarrierBreaksInPull | The barrier on a pull that breaks it: enough enemies, no own mitigation beside it, no stun that stops the stream and no Slow that thins it, and by the measured stream the break itself. | 1× bestätigt |
| BarrierPaysInOpener | True when The Blackest Night in the countdown pays: the tank stance is on, so the boss strikes the player, and this boss is not recorded as one whose opening blows stayed too weak to break the barrier. | beschrieben |
| BarrierThatPaysForItself | Not beside the plan while a tankbuster is aimed at another member the help would shield: the plan holds the player through his hit without the barrier, and nothing says so of the other (concept 10, "Neben dem Plan geht die Barriere"). | 1× bestätigt |
| BarrierWaitsToBeSpent(bool) | Returns whether damage mitigation should wait so that a barrier of The Blackest Night breaks: a pack strikes its bearer, a healer lives, no boss or tankbuster is there and he is above HealthForDyingTanks. | beschrieben |
| BurstMedicineWindow | = Presses(LivingShadowPvE) ? InTwoMIsBurst : HasDelirium \|\| StatusHelper.PlayerHasStatus(true, StatusID.BloodWeapon) | abgeleitet |
| CanHealSingleAbility | Indicates whether the Dark Knight can heal using a single ability. | 1× bestätigt |
| CanUseOnLowestBelow(IBaseAction, float, bool, out IAction?) | "Use ... | 1× bestätigt |
| CheckDarkSide | True when Edge or Flood of Darkness may be spent now: Darkside ends within three GCDs and the MP for The Blackest Night stays, Dark Arts is held in the burst or under the barrier, the burst's other weaves are spent and that MP stays, or … | beschrieben |
| CountDownAction(float) | Returns the countdown action: Provoke when its option and the tank stance are on, the burst medicine in the last second, The Blackest Night on the player where it pays, then Unmend or Shadowstride by the opener option. | beschrieben |
| DarksideOrMpRunsOut | The two reasons to spend MP in the first GCDs of a fight as well, where the other weaves wait for the opener's buffs. | 1× bestätigt |
| DefenseAreaAbility(IAction, out IAction?) | As CustomRotation.DefenseAreaAbility: The ability that defends an area. Asks in this order, each under conditions of its own: CanUseOnLowestBelow(), DarkMissionaryPvE, ReprisalPvE, OblationPvE, base.DefenseAreaAbility(). | Auszug |
| DefenseSingleAbility(IAction, out IAction?) | As CustomRotation.DefenseSingleAbility: The ability that defends a single character. | Auszug |
| EdgeKeepsBlackestNightMp | "Keep at least 3000 MP" keeps what The Blackest Night costs: Edge or Flood spends only what lies above it, both costs read from the game. | 1× bestätigt |
| EdgeOrFlood(out IAction?) | Flood of Darkness, or Flood of Shadow where it has replaced it, only where it deals at least Edge on the enemies it reaches - from 3 at patch 7.5 (concept 02, "Ausgaben in der Fläche erst, wo sie mindestens so viel bringen"; A473). | 1× bestätigt |
| EmergencyAbility(IAction, out IAction?) | Offers Edge or Flood of Darkness in the first three GCDs of the fight right after Unmend or Hard Slash, otherwise what the base rotation offers. | beschrieben |
| GeneralGCD(out IAction?) | As CustomRotation.GeneralGCD: Attempts to use the General GCD action. | Auszug |
| GroupStunRunning() | Whether an area stun is currently keeping the damage stream down, or the next one of a chain is visibly on its way. | 1× bestätigt |
| HasOwnArmsLengthPullRule | = true | abgeleitet |
| HealSingleAbility(IAction, out IAction?) | = base.HealSingleAbility(nextGCD, out act) | abgeleitet |
| HelpForTankbusterTarget(out IAction?) | On another member a tankbuster is aimed at, after his own defence and the barrier on himself (concept 09, "Hilfe für das Ziel eines Tankbusters"). | 1× bestätigt |
| HoldMitigationForBarrier(bool, bool) | Hold a damage mitigation because a barrier is waiting to be spent - group pulls only. | 1× bestätigt |
| InTwoMIsBurst | Determines if currently in a burst phase based on cooldowns of key abilities. | 1× bestätigt |
| IsGroupStun(int, int) | = stunned \>= 2 && stunned \* 2 \>= inRange | abgeleitet |
| MoveForwardAbility(IAction, out IAction?) | As CustomRotation.MoveForwardAbility: The ability that makes the character move forward. Asks in this order, each under conditions of its own: ShadowstridePvE, base.MoveForwardAbility(). | Auszug |
| MpOverflowsNextGcd | The most one GCD brings is 1400 MP: 600 from Syphon Strike or Stalwart Soul, 600 from a stack of Blood Weapon, 200 from the natural recovery (measured, 12./13.12.2026; the tooltips state no figure). | 1× bestätigt |
| OwnLesserMitigationRuns | The Oblation, Dark Mind, Dark Missionary or Reprisal of the player himself: each lowers the stream that has to break the barrier. Another tank's Reprisal does not count; when it goes is not his to say, and the measured stream has it. | 1× bestätigt |
| PackStrikes(IBattleChara) | Whether as many enemies in the player's reach as make a pull attack the member. | 1× bestätigt |
| ReadOpening(float) | Once per fight, when the seconds a countdown barrier would have covered are over: what the enemies took from the player, with what barriers took. | 1× bestätigt |
| ShouldUseArmsLengthOnPull() | Whether Arm's Length is worth spending on the pull rather than kept for a knockback. | 1× bestätigt |
| StreamWouldBreakBarrier() | The barrier breaks, and grants Dark Arts, only when it absorbs its share of maximum HP within its duration (effect text: 25 % in 7 s). | 1× bestätigt |
| StunsAroundCaster(Lumina.Excel.Sheets.Action) | Returns whether an action has a cast time, stuns by its text and hits an area not aimed at a spot on the ground, as Holy does; remembered per action id. | beschrieben |
| UpdateInfo() | Follows each frame the player's Blackest Night and writes a trace line when it ends in combat, broken or not. Also reads the fight's opening blows, which records or clears the boss as too weak for a countdown barrier. | beschrieben |
| UseBlood | True when Bloodspiller or Quietus may spend Blood now: below Delirium's level, under Delirium, inside the burst, when the Blood would not fit into the next Delirium, or when saving it for Delirium would lose it. | beschrieben |
| WaitsForOwnMitigation | In a pull the barrier stands alone. A big mitigation holds it for its whole duration, a lesser one while nobody is in danger and a healer carries the stream; otherwise the barrier goes at once (concept 10, "Keine eigene Minderung", A1627). | 1× bestätigt |

## DRK_Reborn.BlackestNightStrategy

One of WheneverDefensesOpen, TankbusterOrHeavyPull, TankbusterHeavyPullOrLowHealth. (abgeleitet)

[DRK_Reborn.TankProtection.cs](../../RotationSolver/Rotations/Tank/DarkKnight/DRK_Reborn.TankProtection.cs)

## DRK_Reborn.OpenerActionStrategy

One of Unmend, Shadowstride. (abgeleitet)

[DRK_Reborn.cs](../../RotationSolver/Rotations/Tank/DarkKnight/DRK_Reborn.cs)
