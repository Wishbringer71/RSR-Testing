# Rotations.Melee.Ninja

<!-- Written by function_docs.py; changes here are overwritten. -->

Basisklasse des Jobs Ninja mit seinen Aktionen und die Rotationen für ihn.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

## BeirutaNIN

Rotation "BeirutaNIN". (abgeleitet)

[BeirutaNIN.cs](../../RotationSolver/Rotations/Melee/Ninja/BeirutaNIN.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AttackAbility(IAction, out IAction?) | Asks in this order: base.AttackAbility(), TenChiJinPvE, BunshinPvE, TryUseRaidBuff(), DreamWithinADreamPvE, AssassinatePvE, TryUseNinkiSpender(), TenriJindoPvE, TryUseNinkiSpender(), MoveForwardAbility(), base.AttackAbility(). | abgeleitet |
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
| DoDoton(out IAction?) | Asks in this order: ExecuteStandardQueuedNinjutsu(). | abgeleitet |
| DoFumaShuriken(out IAction?) | Asks in this order: ExecuteStandardQueuedNinjutsu(). | abgeleitet |
| DoGokaMekkyaku(out IAction?) | Asks in this order: GokaMekkyakuPvE, TenPvE\_18805, ChiPvE\_18806. | abgeleitet |
| DoHuton(out IAction?) | Asks in this order: ExecuteStandardQueuedNinjutsu(). | abgeleitet |
| DoHyoshoRanryu(out IAction?) | Asks in this order: HyoshoRanryuPvE, JinPvE\_18807, ChiPvE\_18806. | abgeleitet |
| DoHyoton(out IAction?) | Asks in this order: ExecuteStandardQueuedNinjutsu(). | abgeleitet |
| DoKaton(out IAction?) | Asks in this order: ExecuteStandardQueuedNinjutsu(). | abgeleitet |
| DoRabbitMedium(out IAction?) | Asks in this order: RabbitMediumPvE. | abgeleitet |
| DoRaiton(out IAction?) | Asks in this order: ExecuteStandardQueuedNinjutsu(). | abgeleitet |
| DoSuiton(out IAction?) | Asks in this order: ExecuteStandardQueuedNinjutsu(). | abgeleitet |
| DoTenChiJin(out IAction?) | Asks in this order: FumaShurikenPvE\_18875, FumaShurikenPvE\_18873, KatonPvE\_18876, RaitonPvE\_18877, SuitonPvE\_18881, DotonPvE\_18880. | abgeleitet |
| DotonDef | Recipe for Doton: Ten, Jin, Chi, then the cast without a check for enemy count. Built anew on every read. | beschrieben |
| EmergencyAbility(IAction, out IAction?) | Asks in this order: RabbitMediumPvE, base.EmergencyAbility(), KassatsuPvE, MeisuiPvE, TenriJindoPvE, UseBurstMedicine(), TryUseRaidBuff(), TryUseBurstBuff(), MugPvE, DokumoriPvE, base.EmergencyAbility(). | abgeleitet |
| EnoughAndEnabled(IBaseAction) | = a.EnoughLevel && a.IsEnabled | abgeleitet |
| EnoughWeaveTime | = WeaponRemain \> DataCenter.CalculatedActionAhead && WeaponRemain \< WeaponTotal | abgeleitet |
| ExecuteStandardQueuedNinjutsu(NinjutsuExecutionDef, out IAction?) | Picks the next mudra or the final cast of the recipe if it is the queued ninjutsu, judged by what the mudras form so far. | beschrieben |
| FumaDef | Recipe for Fuma Shuriken: Ten, then the cast. Built anew on every read. | beschrieben |
| GeneralGCD(out IAction?) | Asks in this order: PhantomKamaitachiPvE, FleetingRaijuPvE, DoTenChiJin(), DoRabbitMedium(), DoGokaMekkyaku(), DoHuton(), DoDoton(), DoKaton(), DoHyoshoRanryu(), DoSuiton(), DoHyoton(), DoRaiton(), DoFumaShuriken(), base.GeneralGCD() … | abgeleitet |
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
| MoveForwardGCD(out IAction?) | Asks in this order: ForkedRaijuPvE, base.MoveForwardGCD(). | abgeleitet |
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
| S(out IAction?, IBaseAction) | Asks in this order: x. | abgeleitet |
| SA(out IAction?, IBaseAction) | Asks in this order: x. | abgeleitet |
| SetNinjutsu(IBaseAction) | Queues the ninjutsu to execute next. Does nothing when a failed mudra sequence (Rabbit Medium) is showing or the last action was a mudra or a Ten Chi Jin shuriken with something already queued. | beschrieben |
| ShouldClearQueuedNinjutsu() | True when the queued ninjutsu is outdated: a ninjutsu was just cast, Shadow Walker or Kassatsu changed, or its reason or enemy count no longer holds. Those last checks are skipped while mudras are being pressed. | beschrieben |
| ShouldQueueBurstPrepSuitonOrHuton | = IsBurst && !IsShadowWalking && !HasTenChiJin && !HasKassatsu && ( !BurstActionIsCoolingDown \|\| BurstActionRecastRemain \< BurstPrepThreshold ) | abgeleitet |
| ShouldSpendDamageMudraNow | = TenPvE.CanUse(out \_, usedUp: true) && TenPvE.Cooldown.WillHaveXChargesGCD(2, 2) | abgeleitet |
| ShouldUseAoeNinkiSpender() | = IsTargetAoeAtLeast(HellfrogMediumPvE, NinkiSpenderAoeThreshold) | abgeleitet |
| ShouldUseDisengageNinjutsuFallback | = UseRaitonDisengageFallback && CurrentTarget != null && CurrentTarget.DistanceToPlayer() \> RaitonFallbackMinDistance | abgeleitet |
| ShouldUsePotionNow() | True when the burst potion fits: potions enabled, in combat, Shadow Walker up, and the buff of the chosen preset ready within 5 seconds: Dokumori or Kunai's Bane. Below either's level both presets go by Mug. | beschrieben |
| SU(out IAction?, IBaseAction) | Asks in this order: x. | abgeleitet |
| SuitonDef | Recipe for Suiton: Ten, Chi, Jin, then the cast. Built anew on every read. | beschrieben |
| TryQueueBurstPrepSuitonOrHuton(bool) | Queues Huton (with hutonAoe) or Suiton to open Kunai's Bane or Trick Attack, when that preparation is due and a mudra charge is left. Returns whether one was queued; it presses nothing. | beschrieben |
| TryQueueDisengageFallbackNinjutsu(bool) | Queues Katon or Raiton while the target is beyond the configured distance, with burst on, after the opening and without Kassatsu, Ten Chi Jin or pending burst preparation. Returns whether one was queued. | beschrieben |
| TryUseAoeOrSingleTarget(bool, ActionExecutor, ActionExecutor, ActionExecutor, ActionExecutor, out IAction?) | Asks in this order: aoe1(), aoe2(), st1(), st2(). | abgeleitet |
| TryUseBurstBuff(out IAction?) | Asks in this order: TrickAttackPvE, KunaisBanePvE, MeisuiPvE. | abgeleitet |
| TryUseNinkiSpender(out IAction?) | Asks in this order: TryUseAoeOrSingleTarget(), DeathfrogMediumPvE, HellfrogMediumPvE, ZeshoMeppoPvE, BhavacakraPvE. | abgeleitet |
| TryUseRaidBuff(out IAction?) | Asks in this order: MugPvE, DokumoriPvE. | abgeleitet |

## BeirutaNIN.ActionExecutor

Signature of a step that tries to pick an action: true with the action, false with null. Used by the ninjutsu table and the AoE or single-target chooser. (beschrieben)

[BeirutaNIN.cs](../../RotationSolver/Rotations/Melee/Ninja/BeirutaNIN.cs)

## BeirutaNIN.BurstTimingOption

One of StandardFourthGcd, StandardThirdGcd, AlignmentFourthGcd, Umad. (abgeleitet)

[BeirutaNIN.cs](../../RotationSolver/Rotations/Melee/Ninja/BeirutaNIN.cs)

## BeirutaNIN.NinjutsuExecutionDef

Recipe for one ninjutsu: the queued action it answers, the check that the mudras already form it, its final cast and the mudra steps leading there. Read by ExecuteStandardQueuedNinjutsu. (beschrieben)

[BeirutaNIN.cs](../../RotationSolver/Rotations/Melee/Ninja/BeirutaNIN.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| NinjutsuExecutionDef(IBaseAction, Func\<bool\>, ActionExecutor, StepDef\[\]) | Stores the parts of a ninjutsu recipe. Steps are tried in the given order and the first whose condition holds is pressed. | beschrieben |

## BeirutaNIN.NINPotionPreset

One of Standard0611, Standard0510. (abgeleitet)

[BeirutaNIN.cs](../../RotationSolver/Rotations/Melee/Ninja/BeirutaNIN.cs)

## BeirutaNIN.StepDef

One mudra step of a ninjutsu: the state in which it is due and the mudra to press then. Held in NinjutsuExecutionDef.Steps. (beschrieben)

[BeirutaNIN.cs](../../RotationSolver/Rotations/Melee/Ninja/BeirutaNIN.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| StepDef(Func\<bool\>, ActionExecutor) | Stores the condition under which the step is due and the executor that presses its mudra. | beschrieben |

## NIN_DefaultPvP

Rotation "Default PVP". (abgeleitet)

[NIN_Default.PVP.cs](../../RotationSolver/Rotations/Melee/Ninja/NIN_Default.PVP.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AttackAbility(IAction, out IAction?) | Asks in this order: base.AttackAbility(), DokumoriPvP, BunshinPvP, ThreeMudraPvP, base.AttackAbility(). | abgeleitet |
| DefenseSingleAbility(IAction, out IAction?) | Asks in this order: base.DefenseSingleAbility(). | abgeleitet |
| EmergencyAbility(IAction, out IAction?) | Asks in this order: base.EmergencyAbility(), BloodbathPvP, SwiftPvP, SmitePvP, base.EmergencyAbility(). | abgeleitet |
| GeneralGCD(out IAction?) | Asks in this order: AssassinatePvP, ZeshoMeppoPvP, NinjutsuPvP(), FleetingRaijuPvP, HutonPvP, FumaShurikenPays(), AeolianEdgePvP, GustSlashPvP, SpinningEdgePvP, FumaShurikenPvP, base.GeneralGCD(). | abgeleitet |

## NIN_Reborn

Rotation "Reborn". (abgeleitet)

[NIN_Reborn.Universal.cs](../../RotationSolver/Rotations/Melee/Ninja/NIN_Reborn.Universal.cs) · [NIN_Reborn.cs](../../RotationSolver/Rotations/Melee/Ninja/NIN_Reborn.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AttackAbility(IAction, out IAction?) | Defines attack abilities to use during combat, overriding the base class implementation. | 1× bestätigt |
| BurstMedicineWindow | True while the effect of Trick Attack or Kunai's Bane runs and no ninjutsu is being prepared, by mudra or under Ten Chi Jin, where the game lets only ninjutsu through; a Rabbit Medium counts as none. The tincture waits for this. | beschrieben |
| CanPrepare(IBaseAction) | = action.IsEnabled && action.Info.EnoughLevelAndQuest() | abgeleitet |
| ChoiceNinjutsu() | Logic for choosing which ninjutsu action to set up next, based on various game state conditions. | 1× bestätigt |
| ClearNinjutsu() | Clears the ninjutsu action aim, effectively resetting any planned ninjutsu action. | 1× bestätigt |
| CountDownAction(float) | Logic to determine the action to take during the countdown phase before combat starts. | 1× bestätigt |
| DisplayRotationStatus() | Draws the ninjutsu state for the diagnostics display: the aim cleared last, the current aim and the action the Ninjutsu button shows now. | beschrieben |
| DoDoton(out IAction?) | Asks in this order: DotonPvE, ChiPvE\_18806, JinPvE\_18807, FirstTen. | abgeleitet |
| DoFumaShuriken(out IAction?) | Asks in this order: FumaShurikenPvE, FirstTen. | abgeleitet |
| DoGokaMekkyaku(out IAction?) | Asks in this order: GokaMekkyakuPvE, TenPvE\_18805, ChiPvE\_18806. | abgeleitet |
| DoHuton(out IAction?) | Asks in this order: HutonPvE, TenPvE\_18805, JinPvE\_18807, FirstChi. | abgeleitet |
| DoHyoshoRanryu(out IAction?) | Asks in this order: HyoshoRanryuPvE, JinPvE\_18807, ChiPvE\_18806. | abgeleitet |
| DoHyoton(out IAction?) | Asks in this order: HyotonPvE, JinPvE\_18807, FirstChi. | abgeleitet |
| DoKaton(out IAction?) | Asks in this order: KatonPvE, TenPvE\_18805, FirstChi. | abgeleitet |
| DoRabbitMedium(out IAction?) | Asks in this order: RabbitMediumPvE. | abgeleitet |
| DoRaiton(out IAction?) | Asks in this order: RaitonPvE, ChiPvE\_18806, FirstTen. | abgeleitet |
| DoSuiton(out IAction?) | Asks in this order: SuitonPvE, JinPvE\_18807, ChiPvE\_18806, FirstTen. | abgeleitet |
| DoTenChiJin(out IAction?) | Asks in this order: FumaShurikenPvE\_18875, FumaShurikenPvE\_18873, KatonPvE\_18876, RaitonPvE\_18877, SuitonPvE\_18881, DotonPvE\_18880. | abgeleitet |
| DotonCurrent | = AdjustId(ActionID.NinjutsuPvE) == ActionID.DotonPvE | abgeleitet |
| EmergencyAbility(IAction, out IAction?) | Determines the emergency abilities to use, overriding the base class implementation. | 1× bestätigt |
| EmergencyGCD(IAction?, out IAction?) | Asks in this order: RabbitMediumPvE, DoTenChiJin(), DoRabbitMedium(), DoGokaMekkyaku(), DoHuton(), DoDoton(), DoKaton(), DoHyoshoRanryu(), DoSuiton(), DoHyoton(), DoRaiton(), DoFumaShuriken(), base.EmergencyGCD(). | abgeleitet |
| FirstChi | = HasKassatsu ? ChiPvE\_18806 : ChiPvE | abgeleitet |
| FirstTen | = HasKassatsu ? TenPvE\_18805 : TenPvE | abgeleitet |
| FumaShurikenCurrent | = AdjustId(ActionID.NinjutsuPvE) == ActionID.FumaShurikenPvE | abgeleitet |
| GeneralGCD(out IAction?) | Asks in this order: PhantomKamaitachiPvE, FleetingRaijuPvE, ForkedRaijuPvE, base.GeneralGCD(), HakkeMujinsatsuPvE, DeathBlossomPvE, AeolianEdgePvE, ArmorCrushPvE, AeolianEdgePvE, ArmorCrushPvE, AeolianEdgePvE, ArmorCrushPvE, GustSlashPvE … | abgeleitet |
| GokaMekkyakuCurrent | = AdjustId(ActionID.NinjutsuPvE) == ActionID.GokaMekkyakuPvE | abgeleitet |
| HasMudraTargets(IBaseAction) | = action.TargetInfo.FindTarget(false, true, true, default) != null | abgeleitet |
| HealSingleAbility(IAction, out IAction?) | Asks in this order: SecondWindPvE, BloodbathPvE, base.HealSingleAbility(). | abgeleitet |
| HoldAutomaticAbilities | = WaitingForActionUpdate \|\| (\_ninActionAim != null && !NoActiveNinjutsu && !RabbitMediumCurrent) | abgeleitet |
| HoldEnhancedKassatsu | True while an enhanced Kassatsu ninjutsu waits for Trick Attack or Kunai's Bane: no mudra under way, Kassatsu lasts at least two more GCDs and the trick comes back before Kassatsu runs out. Does not check that Kassatsu is up. | beschrieben |
| HutonCurrent | = AdjustId(ActionID.NinjutsuPvE) == ActionID.HutonPvE | abgeleitet |
| HyoshoRanryuCurrent | = AdjustId(ActionID.NinjutsuPvE) == ActionID.HyoshoRanryuPvE | abgeleitet |
| HyotonCurrent | = AdjustId(ActionID.NinjutsuPvE) == ActionID.HyotonPvE | abgeleitet |
| KassatsuWindow | = InTrickAttack \|\| !TrickComes \|\| (IsShadowWalking && TrickAttackPvE.Cooldown.WillHaveOneCharge(5)) | abgeleitet |
| KatonCurrent | = AdjustId(ActionID.NinjutsuPvE) == ActionID.KatonPvE | abgeleitet |
| KeepKassatsuinBurst | = !StatusHelper.PlayerWillStatusEndGCD(2, 0, true, StatusID.Kassatsu) && HasKassatsu && !InTrickAttack && !IsExecutingMudra && !\_sawActiveNinjutsu && TrickComes | abgeleitet |
| MoveForwardGCD(out IAction?) | Defines logic for actions to take when moving forward during combat. This attribute associates the method with the Forked Raiju PvE action, indicating it's a relevant ability when considering movement-based actions. | 1× bestätigt |
| NoActiveNinjutsu | = AdjustId(ActionID.NinjutsuPvE) == ActionID.NinjutsuPvE | abgeleitet |
| OnFrameUpdate() | Keeps the ninjutsu aim current each frame: clears it when the ninjutsu went out, failed as Rabbit Medium, lost Kassatsu or combat ended, and chooses a new one with enemies in maximum range (out of combat only with CombatMudra and full … | beschrieben |
| RabbitMediumCurrent | = AdjustId(ActionID.NinjutsuPvE) == ActionID.RabbitMediumPvE | abgeleitet |
| RaitonCurrent | = AdjustId(ActionID.NinjutsuPvE) == ActionID.RaitonPvE | abgeleitet |
| SetNinjutsu(IBaseAction) | Sets the ninjutsu to aim for and forgets the last sent step when the aim changes; ignored for null, during Rabbit Medium and while mudras for an existing aim are already under way. | beschrieben |
| SuitonCurrent | = AdjustId(ActionID.NinjutsuPvE) == ActionID.SuitonPvE | abgeleitet |
| SuitonWindow | = ShadowWalkerNeeded && TrickAttackPvE.Cooldown.WillHaveOneCharge(10) | abgeleitet |
| TrickAction | = KunaisBanePvE.EnoughLevel ? KunaisBanePvE : TrickAttackPvE | abgeleitet |
| TrickComes | Whether RSR opens the window at all: Trick Attack or Kunai's Bane learned, switched on and the burst on, and a Ninjutsu that grants the Shadow Walker they need. | 1× bestätigt |
| TrickWaits | Trick Attack or Kunai's Bane waits for the next fight: Suiton and Kassatsu, which only prepare it, wait with it (concept 14, "Ninja: das Fenster um Kunai's Bane", A1292). | 1× bestätigt |
| TryUseAction(IAction) | Sends the action to the game; for a mudra or the aimed ninjutsu it returns false without sending while the same step is still waiting for the game's answer, and records step, time and ninjutsu stage of each successful press. | beschrieben |
| WaitingForActionUpdate | = \_dispatchedStep != null && Environment.TickCount64 - \_dispatchedAt \< MudraUpdateTimeoutMs && AdjustId(ActionID.NinjutsuPvE) == \_stageAtDispatch | abgeleitet |

## NinjaRotation

Provides the Ninja base for rotations: gauge values, mudra and replaced-action checks, area against single-target choices by potency, and the settings of its PvE and PvP actions. (beschrieben)

[NinjaRotation.PvP.cs](../../RotationSolver/Rotations/Melee/Ninja/NinjaRotation.PvP.cs) · [NinjaRotation.cs](../../RotationSolver/Rotations/Melee/Ninja/NinjaRotation.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| DeathfrogMediumPvEReady | = Service.GetAdjustedActionId(ActionID.HellfrogMediumPvE) == ActionID.DeathfrogMediumPvE | abgeleitet |
| DefenseAreaAbility(IAction, out IAction?) | Asks in this order: FeintPvE, base.DefenseAreaAbility(). | abgeleitet |
| DefenseSingleAbility(IAction, out IAction?) | Asks in this order: ShadeShiftPvE, FeintPvE, base.DefenseSingleAbility(). | abgeleitet |
| DisplayBaseStatus() | Draws the Ninja's debug lines: Ninki, Kazematoi, burst windows, Raiju stacks and which ninjutsu and follow-up actions are ready. | beschrieben |
| DotonOutlived | Whether the enemies live through Doton's duration, its tooltip's "Duration": The Balance, Ninja Basic Guide, "Use on 2+ targets if targets remain in it for the full duration". | 1× bestätigt |
| DotonPvEReady | = Service.GetAdjustedActionId(ActionID.NinjutsuPvE) == ActionID.DotonPvE | abgeleitet |
| FumaShurikenPays(out IAction?) | Fuma Shuriken hits little harder than the combo and is all that reaches a target at range: with someone in melee reach it goes only where a charge would be lost, or to finish. | 1× bestätigt |
| FumaShurikenPvEReady | = Service.GetAdjustedActionId(ActionID.NinjutsuPvE) == ActionID.FumaShurikenPvE | abgeleitet |
| GokaMekkyakuPvEReady | = Service.GetAdjustedActionId(ActionID.NinjutsuPvE) == ActionID.GokaMekkyakuPvE | abgeleitet |
| GokaOutdamagesHyosho(bool) | Whether Kassatsu's ninjutsu should be Goka Mekkyaku rather than Hyosho Ranryu: Goka on the enemies its own target selection reaches deals more than Hyosho on one (Kassatsu raises both alike). | 1× bestätigt |
| HasDoton | = StatusHelper.PlayerHasStatus(true, StatusID.Doton) | abgeleitet |
| HasHidden | = StatusHelper.PlayerHasStatus(true, StatusID.Hidden\_1316) | abgeleitet |
| HasJin | Is enough level for Jin | 1× bestätigt |
| HasKassatsu | = StatusHelper.PlayerHasStatus(true, StatusID.Kassatsu) | abgeleitet |
| HasPhantomKamaitachi | = StatusHelper.PlayerHasStatus(true, StatusID.PhantomKamaitachiReady) | abgeleitet |
| HasRaijuReady | = StatusHelper.PlayerHasStatus(true, StatusID.RaijuReady) | abgeleitet |
| HasTenChiJin | = StatusHelper.PlayerHasStatus(true, StatusID.TenChiJin) | abgeleitet |
| HellfrogOutdamagesBhavacakra(int) | Whether Hellfrog Medium (Deathfrog Medium under Higi) on targets enemies deals more than Bhavacakra (Zesho Meppo) on one - raised under Meisui to the figure its tooltip names. | 1× bestätigt |
| HutonPvEReady | = Service.GetAdjustedActionId(ActionID.NinjutsuPvE) == ActionID.HutonPvE | abgeleitet |
| HyoshoRanryuPvEReady | = Service.GetAdjustedActionId(ActionID.NinjutsuPvE) == ActionID.HyoshoRanryuPvE | abgeleitet |
| HyotonPvEReady | = Service.GetAdjustedActionId(ActionID.NinjutsuPvE) == ActionID.HyotonPvE | abgeleitet |
| InMug | Determines if Mug is in its effective period. | 1× bestätigt |
| InTrickAttack | Determines if Trick Attack is in its effective period. | **verlässlich** |
| IsBursting() | Returns true while InTrickAttack holds, the window after Trick Attack or Kunai's Bane; read by the phantom actions as the job's burst window. | beschrieben |
| IsExecutingMudra | = StatusHelper.PlayerHasStatus(true, StatusID.Mudra) \|\| StatusHelper.PlayerHasStatus(true, StatusID.TenChiJin) | abgeleitet |
| IsHidden | = StatusHelper.PlayerHasStatus(true, StatusID.Hidden) | abgeleitet |
| IsShadowWalking | = StatusHelper.PlayerHasStatus(true, StatusID.ShadowWalker) | abgeleitet |
| KatonPvEReady | = Service.GetAdjustedActionId(ActionID.NinjutsuPvE) == ActionID.KatonPvE | abgeleitet |
| Kazematoi | Gets the current charges for Kazematoi. | 1× bestätigt |
| MedicineType | = MedicineType.Dexterity | abgeleitet |
| ModifyAeolianEdgePvP(ref ActionSetting) | Settings of the action AeolianEdgePvP: changes nothing. | abgeleitet |
| ModifyArmorCrushPvE(ref ActionSetting) | Settings of the action ArmorCrushPvE: sets UnlockedByQuestID, ComboIds, ActionCheck. | abgeleitet |
| ModifyAssassinatePvE(ref ActionSetting) | Settings of the action AssassinatePvE: changes nothing. | abgeleitet |
| ModifyAssassinatePvP(ref ActionSetting) | Settings of the action AssassinatePvP: sets ActionCheck, IgnoreGuard. | abgeleitet |
| ModifyBhavacakraPvE(ref ActionSetting) | Settings of the action BhavacakraPvE: sets ActionCheck. | abgeleitet |
| ModifyBunshinPvE(ref ActionSetting) | Settings of the action BunshinPvE: sets ActionCheck, StatusProvide. | abgeleitet |
| ModifyBunshinPvP(ref ActionSetting) | Settings of the action BunshinPvP: changes nothing. | abgeleitet |
| ModifyChiPvE(ref ActionSetting) | Settings of the action ChiPvE: sets ActionCheck, UnlockedByQuestID, IsFriendly, IsMudra, CreateConfig. | abgeleitet |
| ModifyChiPvE\_18806(ref ActionSetting) | Settings of the action ChiPvE\_18806: sets ActionCheck, UnlockedByQuestID, IsFriendly, IsMudra, CreateConfig. | abgeleitet |
| ModifyDeathBlossomPvE(ref ActionSetting) | Settings of the action DeathBlossomPvE: sets CreateConfig. | abgeleitet |
| ModifyDeathfrogMediumPvE(ref ActionSetting) | Settings of the action DeathfrogMediumPvE: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifyDokumoriPvE(ref ActionSetting) | Settings of the action DokumoriPvE: sets ActionCheck, TargetStatusProvide, StatusFromSelf, CreateConfig, IsFriendly. | abgeleitet |
| ModifyDokumoriPvP(ref ActionSetting) | Settings of the action DokumoriPvP: sets CreateConfig. | abgeleitet |
| ModifyDotonPvE(ref ActionSetting) | Settings of the action DotonPvE: sets ActionCheck, StatusProvide, UnlockedByQuestID, TargetType, CreateConfig. | abgeleitet |
| ModifyDotonPvP(ref ActionSetting) | Settings of the action DotonPvP: sets ActionCheck, MPOverride, CreateConfig. | abgeleitet |
| ModifyDreamWithinADreamPvE(ref ActionSetting) | Settings of the action DreamWithinADreamPvE: sets UnlockedByQuestID, ActionCheck. | abgeleitet |
| ModifyFleetingRaijuPvE(ref ActionSetting) | Settings of the action FleetingRaijuPvE: sets ActionCheck. | abgeleitet |
| ModifyFleetingRaijuPvP(ref ActionSetting) | Settings of the action FleetingRaijuPvP: sets ActionCheck, MPOverride, SpecialType, CanTarget. | abgeleitet |
| ModifyForkedRaijuPvE(ref ActionSetting) | Settings of the action ForkedRaijuPvE: sets ActionCheck, SpecialType. | abgeleitet |
| ModifyForkedRaijuPvP(ref ActionSetting) | Settings of the action ForkedRaijuPvP: sets ActionCheck, MPOverride, SpecialType, CanTarget. | abgeleitet |
| ModifyFumaShurikenPvE(ref ActionSetting) | Settings of the action FumaShurikenPvE: sets ActionCheck, MPOverride, UnlockedByQuestID, CreateConfig. | abgeleitet |
| ModifyFumaShurikenPvP(ref ActionSetting) | Settings of the action FumaShurikenPvP: changes nothing. | abgeleitet |
| ModifyGokaMekkyakuPvE(ref ActionSetting) | Settings of the action GokaMekkyakuPvE: sets ActionCheck, UnlockedByQuestID, CreateConfig. | abgeleitet |
| ModifyGokaMekkyakuPvP(ref ActionSetting) | Settings of the action GokaMekkyakuPvP: sets ActionCheck, MPOverride, CreateConfig. | abgeleitet |
| ModifyGustSlashPvE(ref ActionSetting) | Settings of the action GustSlashPvE: sets ComboIds. | abgeleitet |
| ModifyGustSlashPvP(ref ActionSetting) | Settings of the action GustSlashPvP: changes nothing. | abgeleitet |
| ModifyHakkeMujinsatsuPvE(ref ActionSetting) | Settings of the action HakkeMujinsatsuPvE: sets ComboIds, UnlockedByQuestID, CreateConfig. | abgeleitet |
| ModifyHellfrogMediumPvE(ref ActionSetting) | Settings of the action HellfrogMediumPvE: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifyHidePvE(ref ActionSetting) | Settings of the action HidePvE: sets StatusProvide, ActionCheck, IsFriendly. | abgeleitet |
| ModifyHollowNozuchiPvE(ref ActionSetting) | Settings of the action HollowNozuchiPvE: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifyHollowNozuchiPvP(ref ActionSetting) | Settings of the action HollowNozuchiPvP: changes nothing. | abgeleitet |
| ModifyHutonPvE(ref ActionSetting) | Settings of the action HutonPvE: sets ActionCheck, UnlockedByQuestID, CreateConfig. | abgeleitet |
| ModifyHutonPvP(ref ActionSetting) | Settings of the action HutonPvP: sets ActionCheck, MPOverride, IsFriendly. | abgeleitet |
| ModifyHyoshoRanryuPvE(ref ActionSetting) | Settings of the action HyoshoRanryuPvE: sets ActionCheck, UnlockedByQuestID. | abgeleitet |
| ModifyHyoshoRanryuPvP(ref ActionSetting) | Settings of the action HyoshoRanryuPvP: sets ActionCheck, MPOverride. | abgeleitet |
| ModifyHyotonPvE(ref ActionSetting) | Settings of the action HyotonPvE: sets ActionCheck, UnlockedByQuestID. | abgeleitet |
| ModifyJinPvE(ref ActionSetting) | Settings of the action JinPvE: sets ActionCheck, UnlockedByQuestID, IsFriendly, IsMudra, CreateConfig. | abgeleitet |
| ModifyJinPvE\_18807(ref ActionSetting) | Settings of the action JinPvE\_18807: sets ActionCheck, UnlockedByQuestID, IsFriendly, IsMudra, CreateConfig. | abgeleitet |
| ModifyKassatsuPvE(ref ActionSetting) | Settings of the action KassatsuPvE: sets StatusProvide, ActionCheck, UnlockedByQuestID, IsFriendly. | abgeleitet |
| ModifyKatonPvE(ref ActionSetting) | Settings of the action KatonPvE: sets ActionCheck, UnlockedByQuestID, CreateConfig. | abgeleitet |
| ModifyKunaisBanePvE(ref ActionSetting) | Settings of the action KunaisBanePvE: sets ActionCheck, TargetStatusProvide, CreateConfig. | abgeleitet |
| ModifyMeisuiPvE(ref ActionSetting) | Settings of the action MeisuiPvE: sets StatusNeed, StatusProvide, ActionCheck, IsFriendly. | abgeleitet |
| ModifyMeisuiPvP(ref ActionSetting) | Settings of the action MeisuiPvP: sets ActionCheck, MPOverride. | abgeleitet |
| ModifyMugPvE(ref ActionSetting) | Settings of the action MugPvE: sets UnlockedByQuestID, ActionCheck, TargetStatusProvide, StatusFromSelf, CreateConfig, IsFriendly. | abgeleitet |
| ModifyNinjutsuPvE(ref ActionSetting) | Settings of the action NinjutsuPvE: changes nothing. | abgeleitet |
| ModifyPhantomKamaitachiPvE(ref ActionSetting) | Settings of the action PhantomKamaitachiPvE: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifyRabbitMediumPvE(ref ActionSetting) | Settings of the action RabbitMediumPvE: sets ActionCheck, IsFriendly. | abgeleitet |
| ModifyRaitonPvE(ref ActionSetting) | Settings of the action RaitonPvE: sets ActionCheck, UnlockedByQuestID. | abgeleitet |
| ModifyShadeShiftPvE(ref ActionSetting) | Settings of the action ShadeShiftPvE: sets StatusProvide, IsFriendly. | abgeleitet |
| ModifyShukuchiPvE(ref ActionSetting) | Settings of the action ShukuchiPvE: sets TargetType, SpecialType, UnlockedByQuestID. | abgeleitet |
| ModifyShukuchiPvP(ref ActionSetting) | Settings of the action ShukuchiPvP: sets TargetType, SpecialType. | abgeleitet |
| ModifySpinningEdgePvE(ref ActionSetting) | Settings of the action SpinningEdgePvE: changes nothing. | abgeleitet |
| ModifySpinningEdgePvP(ref ActionSetting) | Settings of the action SpinningEdgePvP: changes nothing. | abgeleitet |
| ModifySuitonPvE(ref ActionSetting) | Settings of the action SuitonPvE: sets ActionCheck, UnlockedByQuestID, StatusProvide. | abgeleitet |
| ModifyTenChiJinPvE(ref ActionSetting) | Settings of the action TenChiJinPvE: sets ActionCheck, StatusProvide, UnlockedByQuestID, IsFriendly. | abgeleitet |
| ModifyTenPvE(ref ActionSetting) | Settings of the action TenPvE: sets ActionCheck, UnlockedByQuestID, IsFriendly, RaisesOwnDamage, IsMudra, CreateConfig. | abgeleitet |
| ModifyTenPvE\_18805(ref ActionSetting) | Settings of the action TenPvE\_18805: sets ActionCheck, UnlockedByQuestID, IsFriendly, IsMudra, CreateConfig. | abgeleitet |
| ModifyTenriJindoPvE(ref ActionSetting) | Settings of the action TenriJindoPvE: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifyThreeMudraPvP(ref ActionSetting) | Settings of the action ThreeMudraPvP: changes nothing. | abgeleitet |
| ModifyThrowingDaggerPvE(ref ActionSetting) | Settings of the action ThrowingDaggerPvE: sets UnlockedByQuestID, SpecialType. | abgeleitet |
| ModifyTrickAttackPvE(ref ActionSetting) | Settings of the action TrickAttackPvE: sets StatusNeed, TargetStatusProvide, StatusFromSelf, CreateConfig. | abgeleitet |
| ModifyZeshoMeppoPvE(ref ActionSetting) | Settings of the action ZeshoMeppoPvE: sets ActionCheck. | abgeleitet |
| ModifyZeshoMeppoPvP(ref ActionSetting) | Settings of the action ZeshoMeppoPvP: sets ActionCheck, MPOverride. | abgeleitet |
| MoveForwardAbility(IAction, out IAction?) | Asks in this order: ShukuchiPvE, base.MoveForwardAbility(). | abgeleitet |
| NinjaRotation() | Assigns each ninjutsu the mudra sequence that leads to it; the two Kassatsu ninjutsu use the Kassatsu versions of the mudras from the first step. | beschrieben |
| NinjutsuPvP(out IAction?) | One ninjutsu per Three Mudra, never the same twice in a row: Huton where the measured course of the player's HP brings him into the critical class within its duration, Meisui on himself below his threshold, then the damage - Hyosho Ranryu … | 1× bestätigt |
| Ninki | Gets the amount of Ninki available. | 1× bestätigt |
| NoNinjutsu | Checks if no ninjutsu action is currently selected or if the Rabbit Medium has been invoked. | 1× bestätigt |
| RabbitMediumPvEActive | = Service.GetAdjustedActionId(ActionID.NinjutsuPvE) == ActionID.RabbitMediumPvE | abgeleitet |
| RaijuStacks | Returns the remaining Raiju Ready stacks; 3 while the status is only just being applied. | beschrieben |
| RaitonPvEReady | = Service.GetAdjustedActionId(ActionID.NinjutsuPvE) == ActionID.RaitonPvE | abgeleitet |
| ShadowWalkerNeeded | Do you need to prep or currently use shadowwalker | **verlässlich** |
| SuitonPvEReady | = Service.GetAdjustedActionId(ActionID.NinjutsuPvE) == ActionID.SuitonPvE | abgeleitet |
| TenriJindoPvEReady | = Service.GetAdjustedActionId(ActionID.TenChiJinPvE) == ActionID.TenriJindoPvE && !HasTenChiJin | abgeleitet |
| ZeshoMeppoPvEReady | = Service.GetAdjustedActionId(ActionID.BhavacakraPvE) == ActionID.ZeshoMeppoPvE | abgeleitet |
