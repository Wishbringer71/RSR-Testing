# Rotations.Melee.Ninja.BeirutaNIN

<!-- Written by function_docs.py; changes here are overwritten. -->

Ein Typ aus Rotations.Melee.Ninja.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

## BeirutaNIN

Rotation "BeirutaNIN", a NinjaRotation. (abgeleitet)

[BeirutaNIN.cs](../../RotationSolver/Rotations/Melee/Ninja/BeirutaNIN.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AttackAbility(IAction, out IAction?) | As CustomRotation.AttackAbility: The ability that attacks an enemy. | Auszug |
| BurstActionIsCoolingDown | = KunaisBanePvE.EnoughLevel ? KunaisBanePvE.Cooldown.IsCoolingDown : TrickAttackPvE.Cooldown.IsCoolingDown | abgeleitet |
| BurstActionRecastRemain | = KunaisBanePvE.EnoughLevel ? KunaisBanePvE.Cooldown.RecastTimeRemain : TrickAttackPvE.Cooldown.RecastTimeRemain | abgeleitet |
| BurstBuffOpenTiming | Returns the seconds of combat before Kunai's Bane or Trick Attack may be used, by the chosen opener; the ranged Raiton or Katon fallback waits for the same time. | beschrieben |
| C(ActionID) | = IsCurrentNinjutsu(a) | abgeleitet |
| CanLateWeave | = WeaponRemain \<= LateWeaveWindow && EnoughWeaveTime | abgeleitet |
| CanQueueDoton | True when a new Doton makes sense: none is running or was just cast, the player stands still, Jin can be used and Ten Chi Jin does not return within 6 seconds. Does not count enemies. | beschrieben |
| CanQueueFuma | = ReadyTen(FumaShurikenPvE) && (!RaitonPvE.EnoughLevel \|\| HasRaijuExactly3) | abgeleitet |
| CanQueueHuton | = HutonPvE.EnoughLevel && JinPvE.Info.IsQuestUnlocked() && HutonPvE.IsEnabled | abgeleitet |
| CanQueueKaton | = ReadyChiAoe(KatonPvE) | abgeleitet |
| CanQueueRaiton | = ReadyChiAoe(RaitonPvE) && HasRaijuLessThan3 | abgeleitet |
| CanQueueSuiton | True when Suiton is learnt, enabled and its mudra quest done, and the burst action it prepares is enabled: Kunai's Bane, or Trick Attack below that level. Does not check charges. | beschrieben |
| ChoiceNinjutsu(out IAction?) | Chooses which ninjutsu to queue: Kassatsu upgrades first, then burst preparation, the out-of-range fallback and burst or charge-cap damage. Always returns false with a null action; its result is the queue entry. | beschrieben |
| ClearNinjutsu() | Empties the ninjutsu queue and remembers the cleared entry for the status display. | beschrieben |
| CountDownAction(float) | Prepares Suiton during the countdown from the configured second and holds the finished cast until the pull. Between that second and 6 s it uses Hide to restore mudra charges; above 6 s it clears the queued ninjutsu. | beschrieben |
| DisplayRotationStatus() | Draws the status tab: queued and last cleared ninjutsu, burst and Kassatsu timing, mudra charges, which AoE counts reach 3 and the queueing conditions. | beschrieben |
| DoDoton(out IAction?) | = ExecuteStandardQueuedNinjutsu(DotonDef, out act) | abgeleitet |
| DoFumaShuriken(out IAction?) | = ExecuteStandardQueuedNinjutsu(FumaDef, out act) | abgeleitet |
| DoGokaMekkyaku(out IAction?) | Carries out a queued Goka Mekkyaku one press at a time, read from what the Ninjutsu button shows: Chi, Ten, then the Ninjutsu. | beschrieben |
| DoHuton(out IAction?) | = ExecuteStandardQueuedNinjutsu(HutonDef, out act) | abgeleitet |
| DoHyoshoRanryu(out IAction?) | Carries out a queued Hyosho Ranryu one press at a time, read from what the Ninjutsu button shows: Chi, Jin, then the Ninjutsu. | beschrieben |
| DoHyoton(out IAction?) | = ExecuteStandardQueuedNinjutsu(HyotonDef, out act) | abgeleitet |
| DoKaton(out IAction?) | = ExecuteStandardQueuedNinjutsu(KatonDef, out act) | abgeleitet |
| DoRabbitMedium(out IAction?) | Clears up after a failed mudra: while the Ninjutsu button shows Rabbit Medium it uses that, and if it cannot be used drops the queued Ninjutsu so that a new one can be chosen. False in every other state. | beschrieben |
| DoRaiton(out IAction?) | = ExecuteStandardQueuedNinjutsu(RaitonDef, out act) | abgeleitet |
| DoSuiton(out IAction?) | = ExecuteStandardQueuedNinjutsu(SuitonDef, out act) | abgeleitet |
| DoTenChiJin(out IAction?) | Gives the next of the three steps under Ten Chi Jin, read from what the mudra buttons show. | beschrieben |
| DotonDef | Recipe for Doton: Ten, Jin, Chi, then the cast without a check for enemy count. Built anew on every read. | beschrieben |
| EmergencyAbility(IAction, out IAction?) | As CustomRotation.EmergencyAbility: Determines if an emergency ability can be used. | Auszug |
| EnoughAndEnabled(IBaseAction) | = a.EnoughLevel && a.IsEnabled | abgeleitet |
| EnoughWeaveTime | = WeaponRemain \> DataCenter.CalculatedActionAhead && WeaponRemain \< WeaponTotal | abgeleitet |
| ExecuteStandardQueuedNinjutsu(NinjutsuExecutionDef, out IAction?) | Picks the next mudra or the final cast of the recipe if it is the queued ninjutsu, judged by what the mudras form so far. | beschrieben |
| FumaDef | Recipe for Fuma Shuriken: Ten, then the cast. Built anew on every read. | beschrieben |
| GeneralGCD(out IAction?) | As CustomRotation.GeneralGCD: Attempts to use the General GCD action. | Auszug |
| GetSelfAoeCount(IBaseAction) | Returns the number of enemies within the action's effect radius around the player, using its range when it has no effect radius. | beschrieben |
| GetTargetAoeCount(IBaseAction) | Returns the most enemies one use of the action could hit, trying every visible enemy in range as the centre and counting those whose hitbox its effect radius reaches. 0 when there is none; costs a pairwise pass over all enemies. | beschrieben |
| HasMeisui | = StatusHelper.PlayerHasStatus(true, StatusID.Meisui) | abgeleitet |
| HasRaijuExactly3 | = StatusHelper.PlayerHasStatus(true, StatusID.RaijuReady) && StatusHelper.PlayerStatusStack(true, StatusID.RaijuReady) == 3 | abgeleitet |
| HasRaijuLessThan3 | = !StatusHelper.PlayerHasStatus(true, StatusID.RaijuReady) \|\| StatusHelper.PlayerStatusStack(true, StatusID.RaijuReady) \< 3 | abgeleitet |
| HutonDef | Recipe for Huton: Chi, Jin, Ten, then the cast without a check for enemy count. Built anew on every read. | beschrieben |
| HyotonDef | Recipe for Hyoton: Chi, Jin, then the cast. Nothing in this rotation queues Hyoton, so it never runs. | beschrieben |
| InBurstPhase | = InCombat && BurstActionRecastRemain \> 45f | abgeleitet |
| IsCurrentNinjutsu(ActionID) | = AdjustId(ActionID.NinjutsuPvE) == id | abgeleitet |
| IsSelfAoe3Plus(IBaseAction) | = GetSelfAoeCount(action) \>= AoeThreshold | abgeleitet |
| IsSelfAoe3PlusForTcj() | = IsSelfAoe3Plus(DeathBlossomPvE) \|\| IsSelfAoe3Plus(HakkeMujinsatsuPvE) \|\| IsSelfAoe3Plus(DotonPvE) | abgeleitet |
| IsTargetAoe3Plus(IBaseAction) | = GetTargetAoeCount(action) \>= AoeThreshold | abgeleitet |
| IsTargetAoeAtLeast(IBaseAction, int) | = GetTargetAoeCount(action) \>= threshold | abgeleitet |
| KassatsuExpiringSoon | = HasKassatsu && StatusHelper.PlayerWillStatusEndGCD(2, 0, true, StatusID.Kassatsu) | abgeleitet |
| KatonDef | Recipe for Katon: Chi, Ten, then the cast without a check for enemy count. Built anew on every read. | beschrieben |
| KeepKassatsuinBurst | = !StatusHelper.PlayerWillStatusEndGCD(2, 0, true, StatusID.Kassatsu) && HasKassatsu && !InBurstPhase && !IsExecutingMudra | abgeleitet |
| LateWeaveWindow | = WeaponTotal \* 0.4f | abgeleitet |
| MoveForwardGCD(out IAction?) | As CustomRotation.MoveForwardGCD: Attempts to use the Move Forward GCD action. Asks in this order, each under conditions of its own: ForkedRaijuPvE, base.MoveForwardGCD(). | Auszug |
| NinkiSpenderAoeThreshold | = HasMeisui ? 3 : 2 | abgeleitet |
| NoActiveNinjutsu | = IsCurrentNinjutsu(ActionID.NinjutsuPvE) | abgeleitet |
| Q(IBaseAction) | = \_ninActionAim == a | abgeleitet |
| QueueStandardDamageNinjutsu(bool, bool) | Queues a damage ninjutsu: Doton or Katon for groups, else Raiton, or Fuma Shuriken when Raiton is not learnt or 3 Raiju stacks are up. Queues nothing if a group is near but neither AoE option is possible, or while Suiton or Huton is due. | beschrieben |
| RabbitMediumCurrent | = IsCurrentNinjutsu(ActionID.RabbitMediumPvE) | abgeleitet |
| RaidBuffOpenTiming | Returns the seconds of combat before Dokumori or Mug may be used, by the chosen opener. | beschrieben |
| RaitonDef | Recipe for Raiton: Ten, Chi, then the cast. Built anew on every read. | beschrieben |
| ReadyChiAoe(IBaseAction) | = EnoughAndEnabled(a) && ChiPvE.Info.IsQuestUnlocked() | abgeleitet |
| ReadyTen(IBaseAction) | = EnoughAndEnabled(a) && TenPvE.Info.IsQuestUnlocked() | abgeleitet |
| RefreshNinjutsuChoice() | Updates the queued ninjutsu: chooses one in combat with an enemy in maximum range, and clears the queue out of combat. | beschrieben |
| S(out IAction?, IBaseAction) | = x.CanUse(out a) | abgeleitet |
| SA(out IAction?, IBaseAction) | = x.CanUse(out a, skipAoeCheck: true) | abgeleitet |
| SetNinjutsu(IBaseAction) | Queues the ninjutsu to execute next. Does nothing when a failed mudra sequence (Rabbit Medium) is showing or the last action was a mudra or a Ten Chi Jin shuriken with something already queued. | beschrieben |
| ShouldClearQueuedNinjutsu() | True when the queued ninjutsu is outdated: a ninjutsu was just cast, Shadow Walker or Kassatsu changed, or its reason or enemy count no longer holds. Those last checks are skipped while mudras are being pressed. | beschrieben |
| ShouldQueueBurstPrepSuitonOrHuton | = IsBurst && !IsShadowWalking && !HasTenChiJin && !HasKassatsu && ( !BurstActionIsCoolingDown \|\| BurstActionRecastRemain \< BurstPrepThreshold ) | abgeleitet |
| ShouldSpendDamageMudraNow | = TenPvE.CanUse(out \_, usedUp: true) && TenPvE.Cooldown.WillHaveXChargesGCD(2, 2) | abgeleitet |
| ShouldUseAoeNinkiSpender() | = IsTargetAoeAtLeast(HellfrogMediumPvE, NinkiSpenderAoeThreshold) | abgeleitet |
| ShouldUseDisengageNinjutsuFallback | = UseRaitonDisengageFallback && CurrentTarget != null && CurrentTarget.DistanceToPlayer() \> RaitonFallbackMinDistance | abgeleitet |
| ShouldUsePotionNow() | True when the burst potion fits: potions enabled, in combat, Shadow Walker up, and the buff of the chosen preset ready within 5 seconds: Dokumori or Kunai's Bane. Below either's level both presets go by Mug. | beschrieben |
| SU(out IAction?, IBaseAction) | = x.CanUse(out a, usedUp: true) | abgeleitet |
| SuitonDef | Recipe for Suiton: Ten, Chi, Jin, then the cast. Built anew on every read. | beschrieben |
| TryQueueBurstPrepSuitonOrHuton(bool) | Queues Huton (with hutonAoe) or Suiton to open Kunai's Bane or Trick Attack, when that preparation is due and a mudra charge is left. Returns whether one was queued; it presses nothing. | beschrieben |
| TryQueueDisengageFallbackNinjutsu(bool) | Queues Katon or Raiton while the target is beyond the configured distance, with burst on, after the opening and without Kassatsu, Ten Chi Jin or pending burst preparation. Returns whether one was queued. | beschrieben |
| TryUseAoeOrSingleTarget(bool, ActionExecutor, ActionExecutor, ActionExecutor, ActionExecutor, out IAction?) | Asks two choices in order, the pack pair when the flag is set, otherwise the single-target pair, and gives the first that can go. It never falls from one pair to the other, so with the flag set nothing of the single-target pair is asked. | beschrieben |
| TryUseBurstBuff(out IAction?) | Uses Kunai's Bane, or Trick Attack before it is learned, once the fight is as old as the opener setting asks and, if the option is on, in the late weave. | beschrieben |
| TryUseNinkiSpender(out IAction?) | Spends Ninki on the form for the number of enemies: Deathfrog Medium, then Hellfrog Medium when enough stand together, otherwise Zesho Meppo, then Bhavacakra. | beschrieben |
| TryUseRaidBuff(out IAction?) | Uses Dokumori, or Mug before it is learned, once auto-burst is on and the fight is as old as the opener setting asks: 4 s for the standard openers, 6 s for the alignment, 0 for the UMAD opener. False before that. | beschrieben |
