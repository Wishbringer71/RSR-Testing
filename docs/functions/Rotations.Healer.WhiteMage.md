# Rotations.Healer.WhiteMage

<!-- Written by function_docs.py; changes here are overwritten. -->

Basisklasse des Jobs White Mage mit seinen Aktionen und die Rotationen für ihn.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

## BeirutaWHM

Rotation "BeirutaWHM". (abgeleitet)

[BeirutaWHM.cs](../../RotationSolver/Rotations/Healer/WhiteMage/BeirutaWHM.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AccretionAreaSafe(System.Numerics.Vector3, float, float) | = !AccretionGroupHealBlocked && BeirutaAccretion.AreaSafe(PartyMembers, center, radius, healHp) | abgeleitet |
| AccretionGroupHealBlocked | = BeirutaAccretion.GroupHealBlocked(PartyMembers) | abgeleitet |
| AccretionTargetSafe(IBattleChara, float) | = !BeirutaAccretion.WouldFillOutOfOrder(PartyMembers, target, healHp) | abgeleitet |
| AnyCritical(float) | True when any living, not heal-blocked party member within the range (yalms) is below the critical HP ratio. | beschrieben |
| AoeHealGcdPending | = BeirutaHealWindow.GcdJustUsed(ActionID.MedicaIiiPvE, ActionID.MedicaIiPvE, ActionID.MedicaPvE, ActionID.CureIiiPvE, ActionID.AfflatusRapturePvE) | abgeleitet |
| AoeHealGcdWanted(out bool) | Returns whether an AoE heal GCD is needed and tells if it is an emergency. False while healing is off or locked, a co-healer's big heal is due or one was just cast; outside Ward Mode Presence of Mind allows only emergencies. | beschrieben |
| AoeNeeded(float, float) | = CountInjured(range, threshold) \>= AoeInjuredCount | abgeleitet |
| AoeThreshold(float, float, float) | = BeirutaHealModel.Threshold(potency, HealBoost, WardMode, UseCustomHPThreshold, customWardOff, PartyMembers, wardOffCap) | abgeleitet |
| AttackAbility(IAction, out IAction?) | Asks in this order: PresenceOfMindPvE, AssizePvE, SwiftcastPvE, base.AttackAbility(). | abgeleitet |
| BenedictionAvailable | = BenedictionPvE.EnoughLevel && BenedictionPvE.IsEnabled && !BenedictionPvE.Cooldown.IsCoolingDown | abgeleitet |
| BenedictionHealValue | = UseCustomHPThreshold ? BenedictionHeal : 0.15f | abgeleitet |
| BenedictionModeValue | = UseCustomHPThreshold ? BenedictionMode : BenedictionUsage.Off | abgeleitet |
| BenedictionTankOnlyValue | = !UseCustomHPThreshold \|\| BenedictionTankOnly | abgeleitet |
| BurstEndingForGlareIv | True when the first raid buff to end leaves only enough GCDs for the remaining Glare IV stacks plus a few spare ones. | beschrieben |
| BurstLilyPrepWanted | True when lilies should be spent now so that Misery is ready for raid buffs: burst is near, or running with two Blood Lilies. Only while Misery is held; may spend the last lily if one Blood Lily is missing. | beschrieben |
| CanCastHealSpell | = !MovingPastGrace \|\| HasSwift | abgeleitet |
| CanRunHealEngine | = Service.Config.AutoHeal && InCombat && !HasHealingLockout | abgeleitet |
| CanUseCurrentDia(out IAction?, bool) | Asks in this order: DiaPvE, AeroIiPvE, AeroPvE. | abgeleitet |
| CanUseMovementHeal | = !InDamageBurst && !HasHealingLockout | abgeleitet |
| CastAoeHealWanted | True when a cast AoE heal (Medica or Cure III) is needed and Afflatus Rapture cannot cover it with any lily, the emergency one included. | beschrieben |
| CoHealerBigHealSoon | True when a large delayed Astrologian heal is about to land: a living member has Giant Dominance or Macrocosmos, or Earthly Dominance with only seconds left. | beschrieben |
| CountDownAction(float) | Turns Ward Mode off and returns the pre-pull action by remaining time: potion, Stone timed to the pull, or Regen and Divine Benison on the stance tank if chosen. Null during the first second of a countdown, else the base action. | beschrieben |
| CountdownDelayPassed(float) | Returns true once the same countdown has been seen for about a second. Restarts the wait when calls stop for half a second or the remaining time jumps up, so it writes the tracking fields on every call. | beschrieben |
| CountInjured(float, float) | Counts living party members within the range (yalms) who are not heal-blocked and count as injured: under half HP, or effective HP including incoming HoTs below the threshold (0..1). | beschrieben |
| CountsAsInjured(IBattleChara, float) | = member.GetHealthRatio() \< BeirutaHealModel.AlwaysInjuredHp \|\| EffectiveHpRatio(member) \< threshold | abgeleitet |
| CureIiiHp | = AoeThreshold(CureIiiPotency, CureIIIHeal, CureIiiWardOffCap) | abgeleitet |
| CurrentTargetDiaMissingOrEnding(float) | True when the current target lacks the player's own Dia (Aero II, Aero) of the highest learned rank or it ends within the given seconds. False without a target. | beschrieben |
| CurrentTetragrammatonThreshold | = TetragrammatonPvE.Cooldown.CurrentCharges \>= 2 ? TetragrammatonSecondValue : TetragrammatonLastValue | abgeleitet |
| DefenseAreaAbility(IAction, out IAction?) | Asks in this order: TryRaidwideBenison(), base.DefenseAreaAbility(). | abgeleitet |
| DefenseSingleAbility(IAction, out IAction?) | Asks in this order: TryTankMitigation(), base.DefenseSingleAbility(). | abgeleitet |
| EffectiveHpRatio(IBattleChara) | = BeirutaHealModel.EffectiveHpRatio(member, WardMode, LandingHotPotency(member)) | abgeleitet |
| EmergencyAbility(IAction, out IAction?) | Asks in this order: TryAccretionAbility(), TryThinAir(), UseBurstMedicine(), PresenceOfMindPvE, TryHealAbility(), base.EmergencyAbility(). | abgeleitet |
| EmergencyGCD(IAction?, out IAction?) | Asks in this order: base.EmergencyGCD(). | abgeleitet |
| EnemyAggroTank | Returns the tank in the party that the player's current target is targeting; null without a target or when it targets someone else. | beschrieben |
| FindCureIiiCenter(float) | Returns the member around whom Cure III would hit the most injured, needing at least the AoE minimum below the threshold (0..1). Null when no place reaches it or it would fill an Accretion debuff out of order. | beschrieben |
| FindLowest(float, Func\<IBattleChara, bool\>) | Returns the living party member with the lowest HP ratio within the range (yalms) that passes the filter, skipping heal-blocked members; null when none fits. | beschrieben |
| GeneralGCD(out IAction?) | Asks in this order: base.GeneralGCD(), TryHealGCD(), AfflatusMiseryPvE, GlareIvPvE, HolyIiiPvE, HolyPvE, CanUseCurrentDia(), TryMovementGCD(), GlareIiiPvE, GlarePvE, StoneIvPvE, StoneIiiPvE, StoneIiPvE, StonePvE, base.GeneralGCD(). | abgeleitet |
| HasCheaperMovementOption | = HasSacredSight \|\| MovementRaptureUseful \|\| MovementSolaceUseful \|\| MovementMiseryUseful \|\| MovementDiaDue | abgeleitet |
| HasFreshBigMitigation(IBattleChara) | True when the member has one of the listed tank cooldowns (Rampart or a 30-40% mitigation) that was pressed only seconds ago, judged from the status time left. | beschrieben |
| HasHealingLockout | = HasLiturgyOfTheBell | abgeleitet |
| HasLiturgyOfTheBell | = StatusHelper.PlayerHasStatus(true, StatusID.LiturgyOfTheBell) | abgeleitet |
| HasSacredSight | = SacredSightStacks \> 0 | abgeleitet |
| HasSingleHealLockoutStatus(IBattleChara) | = target.HasStatus(false, StatusID.LivingDead) | abgeleitet |
| HasSufficientMovement | = InCombat && IsMoving && MovingTime \> MovementTimeThreshold | abgeleitet |
| HealBoost | = StatusHelper.PlayerHasStatus(true, StatusID.Temperance) ? TemperanceBoost : 1f | abgeleitet |
| HoldAoeForCoHealer | = CoHealerBigHealSoon && !AnyCritical(PartyHealRange) | abgeleitet |
| InDamageBurst | = HasPresenceOfMind \|\| IsPartyBurst | abgeleitet |
| IsFreshMitigatingTank(IBattleChara) | = IsTankMember(member) && !IsHealBlocked(member) && HasFreshBigMitigation(member) | abgeleitet |
| IsHealableInRange(IBattleChara?, float) | = member != null && !member.IsDead && member.DistanceToPlayer() \<= range | abgeleitet |
| IsHealBlocked(IBattleChara) | True when healing the member is pointless: Hallowed Ground, Superbolide or Living Dead is up, or Holmgang has more than about a second left. Walking Dead does not block. | beschrieben |
| IsJustOffHolmgang(IBattleChara) | = member.HasStatus(false, HolmgangStatus) && member.StatusTime(false, HolmgangStatus) \<= UndeadReleaseSeconds | abgeleitet |
| IsMovementPreferredNextGCD(IAction) | True when the next GCD is Misery, Glare IV, a lily heal, Regen or a rank of Dia, so Swiftcast for movement would be wasted. False for null. | beschrieben |
| IsPartyBurst | True while raid buffs are running: the current target has Chain Stratagem or Dokumori, or any party member carries one of the listed raid buffs. | beschrieben |
| IsTankMember(IBattleChara) | = member.IsJobCategory(JobRole.Tank) | abgeleitet |
| KeepEmergencyLilyValue | = !UseCustomHPThreshold \|\| KeepEmergencyLily | abgeleitet |
| LandingHotPotency(IBattleChara) | = MedicaHotPending && IsHealableInRange(member, PartyHealRange) && !member.HasStatus(false, MedicaHotStatus) ? MedicaHotCountedPotency : 0f | abgeleitet |
| LilyAvailable(bool) | = Lily \> (KeepEmergencyLilyValue && !emergency ? 1 : 0) | abgeleitet |
| LilyCapping | = BloodLily \< 3 && (Lily \>= 3 \|\| (Lily == 2 && LilyAfter(LilyCapSoonSeconds))) | abgeleitet |
| LilyRich | = Lily \>= LilyRichCount | abgeleitet |
| MedicaHotPending | = BeirutaHealWindow.GcdJustUsed(ActionID.MedicaIiiPvE, ActionID.MedicaIiPvE) | abgeleitet |
| MedicaHp | = WardMode ? BeirutaHealModel.RoundToFive(BeirutaHealModel.FullUseHp(MedicaDirectPotency, HealBoost)) : AoeThreshold(MedicaCountedPotency, MedicaHeal) | abgeleitet |
| MedicaSafe | = Player != null && AccretionAreaSafe(Player.Position, PartyHealRange, MedicaHealHp) | abgeleitet |
| MiseryDumpSafe | True when Misery held for raid buffs can be spent now because enough lilies will come back to rebuild three Blood Lilies before the next Presence of Mind. False when nothing is held or burst is off. | beschrieben |
| MiseryHoldActive | = HoldMiseryForBurst && RaidBuffJobInParty | abgeleitet |
| MovementDiaDue | = HasSufficientMovement && CurrentTargetDiaMissingOrEnding(MovingDiaRefreshSeconds) | abgeleitet |
| MovementMiseryUseful | = (!MiseryHoldActive \|\| MiseryDumpSafe) && OpenerTimingPassed && BloodLily \>= 3 && AfflatusMiseryPvE.CanUse(out \_, skipAoeCheck: true) | abgeleitet |
| MovementRaptureUseful | True when Afflatus Rapture is a useful instant on the move: outside burst, enough members hurt, usable, and a lily to spare beyond the one kept for emergencies. | beschrieben |
| MovementRegenTarget() | Returns who gets a movement Regen: the lowest injured tank without the player's Regen, else the lowest member below the movement threshold whom it would not fill out of Accretion order; null if none. | beschrieben |
| MovementRegenUseful | = CanUseMovementHeal && RegenPvE.EnoughLevel && RegenPvE.IsEnabled && MovementRegenTarget() != null | abgeleitet |
| MovementSolaceTarget() | = FindLowest(SingleHealRange, static m =\> m.GetHealthRatio() \< MovementHealHp && AccretionTargetSafe(m, SolaceHealHp)) | abgeleitet |
| MovementSolaceUseful | = CanUseMovementHeal && LilyAvailable(false) && AfflatusSolacePvE.EnoughLevel && AfflatusSolacePvE.IsEnabled && BloodLily \< 3 && MovementSolaceTarget() != null | abgeleitet |
| MovingPastGrace | = InCombat && IsMoving && MovingTime \> MovementGraceSeconds | abgeleitet |
| NonTankTopUp | Returns the lowest non-tank worth a single top-up heal in Ward Mode once all non-tanks in range are shielded. Null outside Ward Mode, or when enough are low for an AoE heal. | beschrieben |
| OnTerritoryChanged() | Turns Ward Mode off on a zone change, then runs the base handling. | beschrieben |
| OpenerTimingPassed | = InCombat && !CombatElapsedLess(PresenceOfMindOpenerSeconds) | abgeleitet |
| PartyHasMedicaHot | True when a Medica II or III was just cast or is being cast, or at least half of the living members in range carry the player's Medica HoT. | beschrieben |
| PresenceOfMindAllowed | = IsBurst && OpenerTimingPassed | abgeleitet |
| PresenceOfMindOpenerSeconds | = PresenceOfMindOpener switch { PresenceOfMindOpenerTiming.ZeroSeconds =\> 0f, PresenceOfMindOpenerTiming.ThreeSeconds =\> 3f, \_ =\> 6f, } | abgeleitet |
| RaidBuffJobInParty | True when a party member plays one of the listed raid-buff jobs, dead or alive. Astrologian is not listed, although Divination counts as a raid buff elsewhere. | beschrieben |
| RaiseGCD(out IAction?) | Asks in this order: RaisePvE, base.RaiseGCD(). | abgeleitet |
| RaptureHp | = AoeThreshold(RapturePotency, RaptureHeal, RaptureWardOffCap) | abgeleitet |
| RaptureSafe | = Player != null && AccretionAreaSafe(Player.Position, PartyHealRange, RaptureHealHp) | abgeleitet |
| SacredSightExpiring | True when Sacred Sight would run out before its remaining stacks and a few spare GCDs are cast; the margin is larger in Ward Mode. | beschrieben |
| SecondsToNextBurst | = PresenceOfMindPvE.EnoughLevel && PresenceOfMindPvE.Cooldown.IsCoolingDown ? PresenceOfMindPvE.Cooldown.RecastTimeRemainOneCharge : 0f | abgeleitet |
| ShortestBurstRemaining | Returns the remaining seconds of the raid buff that ends first, over the target's debuffs and the party's buffs; MaxValue when none is running. | beschrieben |
| ShouldHoldRaiseSwift | = (HasSwift \|\| IsLastAction(ActionID.SwiftcastPvE)) && MergedStatus.HasFlag(AutoStatus.Raise) | abgeleitet |
| ShouldSwiftcastForMovement(IAction) | Decides whether Swiftcast goes on the next GCD while moving. The heal-only priority wants a needed cast AoE heal and no pending raise; the others skip instants, and last resort also requires that no cheaper instant exists. | beschrieben |
| ShouldUseGlareIv | = BurstEndingForGlareIv \|\| SacredSightExpiring \|\| MovingPastGrace \|\| TargetDying | abgeleitet |
| ShouldUseMisery() | Decides whether Afflatus Misery goes now, given three Blood Lilies and the opener delay passed: at once on a dying target, in raid buffs or when safely rebuildable if held, otherwise in burst or while moving. | beschrieben |
| ShouldUsePotionInCombat | True when a combat potion may go: enabled, in combat, burst on, past the first 30 seconds if the two-minute timing is chosen, and Presence of Mind up or ready within 5 seconds. | beschrieben |
| SolaceTankHealValue | = UseCustomHPThreshold ? SolaceTankHeal : 0.5f | abgeleitet |
| SwiftcastAvailableForMovement | = UseSwiftcastForMovement && !HasSwift && SwiftcastPvE.EnoughLevel && SwiftcastPvE.IsEnabled && !SwiftcastPvE.Cooldown.IsCoolingDown && !ShouldHoldRaiseSwift | abgeleitet |
| SwiftcastReadyForMovement | = SwiftcastAvailableForMovement && HasSufficientMovement && MovingTime \> MovementTimeThreshold + MovementLeadSeconds | abgeleitet |
| TargetDying | = CurrentTarget != null && CurrentTarget.IsDying() | abgeleitet |
| TetragrammatonLastValue | = UseCustomHPThreshold ? TetragrammatonLast : 0.6f | abgeleitet |
| TetragrammatonReady | = TetragrammatonPvE.EnoughLevel && TetragrammatonPvE.IsEnabled && TetragrammatonPvE.Cooldown.HasOneCharge | abgeleitet |
| TetragrammatonSecondValue | = UseCustomHPThreshold ? TetragrammatonSecond : 0.7f | abgeleitet |
| TryAccretionAbility(out IAction?) | Offers a single heal for the member whose Accretion debuff must be filled next: Benediction, then Tetragrammaton once Benediction is unavailable. False with the top-up setting off or without such a member. | beschrieben |
| TryAoeHealGCD(bool, out IAction?) | Asks in this order: AfflatusRapturePvE, MedicaIiiPvE, MedicaIiPvE, AfflatusRapturePvE. | abgeleitet |
| TryAquaveilOn(IBattleChara, out IAction?) | Offers Aquaveil on the given target unless it already has one from anyone. False with a null action otherwise. | beschrieben |
| TryBenediction(out IAction?) | Offers Benediction by the usage setting: on a member in Walking Dead if chosen, then on the lowest member below the threshold, tanks only by default, without fresh mitigation. False when set to Off, as it is without custom healing settings. | beschrieben |
| TryBenisonOn(IBattleChara, out IAction?) | Offers Divine Benison on the given target, spending the last charge if needed, unless it already has one from anyone. | beschrieben |
| TryHealAbility(out IAction?) | Asks in this order: TryBenediction(), TryTetragrammatonOn(), TryRaidwideBenison(), TryTankMitigation(), TryBenisonOn(), TryTetragrammatonOn(). | abgeleitet |
| TryHealGCD(out IAction?) | Asks in this order: AoeHealGcdWanted(), TryAoeHealGCD(), AfflatusRapturePvE. | abgeleitet |
| TryMovementGCD(out IAction?) | Asks in this order: AfflatusRapturePvE, AfflatusMiseryPvE, GlareIvPvE, CanUseCurrentDia(). | abgeleitet |
| TryRaidwideBenison(out IAction?) | Asks in this order: TryBenisonOn(). | abgeleitet |
| TryTankMitigation(IBattleChara?, out IAction?) | Asks in this order: TryBenisonOn(), TryAquaveilOn(). | abgeleitet |
| TryTetragrammatonOn(IBattleChara, out IAction?) | Offers Tetragrammaton on the given target, spending the last charge if needed. False under Living Dead or when the heal would fill an Accretion debuff out of order. | beschrieben |
| TryThinAir(IAction, out IAction?) | Asks in this order: ThinAirPvE. | abgeleitet |
| UpdateInfo() | Runs the per-update tracking: Ward Mode toast and switch-off on death, and raidwide preparation. | beschrieben |

## BeirutaWHM.BenedictionUsage

One of Off, CriticalOnly, CriticalAndWalkingDead. (abgeleitet)

[BeirutaWHM.cs](../../RotationSolver/Rotations/Healer/WhiteMage/BeirutaWHM.cs)

## BeirutaWHM.CountdownShieldStrategy

One of None, TankRegenBenison. (abgeleitet)

[BeirutaWHM.cs](../../RotationSolver/Rotations/Healer/WhiteMage/BeirutaWHM.cs)

## BeirutaWHM.PotTiming

One of Opener, TwoMinutes. (abgeleitet)

[BeirutaWHM.cs](../../RotationSolver/Rotations/Healer/WhiteMage/BeirutaWHM.cs)

## BeirutaWHM.PresenceOfMindOpenerTiming

One of ZeroSeconds, ThreeSeconds, SixSeconds. (abgeleitet)

[BeirutaWHM.cs](../../RotationSolver/Rotations/Healer/WhiteMage/BeirutaWHM.cs)

## BeirutaWHM.SwiftcastMovementPriority

One of LastResort, First, HealOnly. (abgeleitet)

[BeirutaWHM.cs](../../RotationSolver/Rotations/Healer/WhiteMage/BeirutaWHM.cs)

## BeirutaWHM.ThinAirUsageStrategy

One of UseAllCharges, ReserveLastChargeForRaise, ReserveLastCharge. (abgeleitet)

[BeirutaWHM.cs](../../RotationSolver/Rotations/Healer/WhiteMage/BeirutaWHM.cs)

## WhiteMageRotation

Base of the White Mage rotations: exposes lilies, Blood Lily and Sacred Sight stacks, the lily timer and own statuses, names Raise as the resurrection, and sets the use conditions of the White Mage actions. (beschrieben)

[WhiteMageRotation.HitResponse.cs](../../RotationSolver/Rotations/Healer/WhiteMage/WhiteMageRotation.HitResponse.cs) · [WhiteMageRotation.cs](../../RotationSolver/Rotations/Healer/WhiteMage/WhiteMageRotation.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| BloodLily | Represents the number of Blood Lily stacks. | 1× bestätigt |
| DisplayBaseStatus() | Draws the Sacred Sight stacks, the seconds to the next lily, and the lily and Blood Lily counts as ImGui text. | beschrieben |
| GroupHealOverTimeAnswers(int, float) | Medica II, later Medica III (concept 07, "Wann der Gruppen-HoT des Jobs die Reinigung ersetzt", A1371). | 1× bestätigt |
| HasPresenceOfMind | Player has Presence Of Mind. | 1× bestätigt |
| HasThinAir | Player has Thin Air. | 1× bestätigt |
| HotAgainstDotByJob(out IAction?) | Regen against an enemy's damage over time on one member; Medica III, below its level Medica II, on more than one (concept 08, "Schaden über Zeit: HoT gegen DoT", A432). | 1× bestätigt |
| IsBursting() | True while Presence of Mind is active or still more than 15 s from ready; false when it is about to be ready or is ready and unused. | beschrieben |
| Lily | Represents the number of Lily stacks. | 1× bestätigt |
| LilyAfter(float) | Determines if the next lily comes within the specified time. True if the next lily comes within the specified time; otherwise, false. | beschrieben |
| LilyAfterGCD(uint, float) | Determines if the next lily comes within a specified number of GCDs and an optional offset. True if the next lily comes within the specified number of GCDs and offset; otherwise, false. | beschrieben |
| LilyTime | Gets the Lily timer value adjusted by the default GCD remain. Returns the time remaining until the next lily is generated. | 1× bestätigt |
| LilyTimeRaw | Gets the raw Lily timer value in seconds remaining until the next lily. Lily timer counts up from 0 to 20000ms, so we subtract from 20 to get remaining time. | 1× bestätigt |
| LiturgyMaxStacks | How many stacks the bell starts with, from the game's status sheet; zero when the sheet does not say. | 1× bestätigt |
| LiturgyTriggersLeft | Returns the triggers a Liturgy of the Bell laid now would still collect from a learned series on the player and another member: one running, less the hits landed, or one an enemy cast announces within the next GCD, in full. | beschrieben |
| MedicineType | = MedicineType.Mind | abgeleitet |
| ModifyAeroIiPvE(ref ActionSetting) | Settings of the action AeroIiPvE: sets TargetStatusProvide, Dot, CreateConfig. | abgeleitet |
| ModifyAeroPvE(ref ActionSetting) | Settings of the action AeroPvE: sets TargetStatusProvide, Dot, CreateConfig. | abgeleitet |
| ModifyAetherialShiftPvE(ref ActionSetting) | Settings of the action AetherialShiftPvE: sets TargetType, IsFriendly, SpecialType, BackstepDistance. | abgeleitet |
| ModifyAfflatusMiseryPvE(ref ActionSetting) | Settings of the action AfflatusMiseryPvE: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifyAfflatusMiseryPvP(ref ActionSetting) | Settings of the action AfflatusMiseryPvP: sets CreateConfig. | abgeleitet |
| ModifyAfflatusRapturePvE(ref ActionSetting) | Settings of the action AfflatusRapturePvE: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifyAfflatusSolacePvE(ref ActionSetting) | Settings of the action AfflatusSolacePvE: sets ActionCheck. | abgeleitet |
| ModifyAquaveilPvE(ref ActionSetting) | Settings of the action AquaveilPvE: sets TargetStatusProvide. | abgeleitet |
| ModifyAquaveilPvP(ref ActionSetting) | Settings of the action AquaveilPvP: sets TargetStatusNeed, IsFriendly, TargetType. | abgeleitet |
| ModifyAssizePvE(ref ActionSetting) | Settings of the action AssizePvE: sets UnlockedByQuestID, CreateConfig. | abgeleitet |
| ModifyAsylumPvE(ref ActionSetting) | Settings of the action AsylumPvE: sets UnlockedByQuestID, IsFriendly, CreateConfig. | abgeleitet |
| ModifyBenedictionPvE(ref ActionSetting) | Settings of the action BenedictionPvE: sets UnlockedByQuestID. | abgeleitet |
| ModifyCureIiiPvE(ref ActionSetting) | Settings of the action CureIiiPvE: sets CreateConfig, UnlockedByQuestID. | abgeleitet |
| ModifyCureIiiPvP(ref ActionSetting) | Settings of the action CureIiiPvP: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifyCureIiPvE(ref ActionSetting) | Settings of the action CureIiPvE: sets UnlockedByQuestID, GCDSingleHeal. | abgeleitet |
| ModifyCureIiPvP(ref ActionSetting) | Settings of the action CureIiPvP: changes nothing. | abgeleitet |
| ModifyCurePvE(ref ActionSetting) | Settings of the action CurePvE: sets GCDSingleHeal. | abgeleitet |
| ModifyDiaPvE(ref ActionSetting) | Settings of the action DiaPvE: sets TargetStatusProvide, Dot, CreateConfig. | abgeleitet |
| ModifyDivineBenisonPvE(ref ActionSetting) | Settings of the action DivineBenisonPvE: sets TargetStatusProvide. | abgeleitet |
| ModifyDivineCaressPvE(ref ActionSetting) | Settings of the action DivineCaressPvE: sets StatusNeed, CreateConfig. | abgeleitet |
| ModifyGlareIiiPvE(ref ActionSetting) | Settings of the action GlareIiiPvE: changes nothing. | abgeleitet |
| ModifyGlareIiiPvP(ref ActionSetting) | Settings of the action GlareIiiPvP: changes nothing. | abgeleitet |
| ModifyGlareIvPvE(ref ActionSetting) | Settings of the action GlareIvPvE: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifyGlareIvPvP(ref ActionSetting) | Settings of the action GlareIvPvP: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifyGlarePvE(ref ActionSetting) | Settings of the action GlarePvE: changes nothing. | abgeleitet |
| ModifyHolyIiiPvE(ref ActionSetting) | Settings of the action HolyIiiPvE: sets IsFriendly, CreateConfig. | abgeleitet |
| ModifyHolyPvE(ref ActionSetting) | Settings of the action HolyPvE: sets IsFriendly, UnlockedByQuestID, CreateConfig. | abgeleitet |
| ModifyLiturgyOfTheBellPvE(ref ActionSetting) | Settings of the action LiturgyOfTheBellPvE: sets StatusProvide, CreateConfig. | abgeleitet |
| ModifyLiturgyOfTheBellPvE\_28509(ref ActionSetting) | The second press: the button the game shows while the bell stands. | 1× bestätigt |
| ModifyMedicaIiiPvE(ref ActionSetting) | Settings of the action MedicaIiiPvE: sets StatusProvide, CreateConfig. | abgeleitet |
| ModifyMedicaIiPvE(ref ActionSetting) | Settings of the action MedicaIiPvE: sets StatusProvide, CreateConfig. | abgeleitet |
| ModifyMedicaPvE(ref ActionSetting) | Settings of the action MedicaPvE: sets CreateConfig. | abgeleitet |
| ModifyMiracleOfNaturePvP(ref ActionSetting) | Settings of the action MiracleOfNaturePvP: changes nothing. | abgeleitet |
| ModifyPlenaryIndulgencePvE(ref ActionSetting) | Settings of the action PlenaryIndulgencePvE: sets UnlockedByQuestID, StatusProvide, CreateConfig. | abgeleitet |
| ModifyPresenceOfMindPvE(ref ActionSetting) | Settings of the action PresenceOfMindPvE: sets ActionCheck, CreateConfig, UnlockedByQuestID, StatusProvide, IsFriendly. | abgeleitet |
| ModifyRaisePvE(ref ActionSetting) | Settings of the action RaisePvE: sets ActionCheck. | abgeleitet |
| ModifyRegenPvE(ref ActionSetting) | Settings of the action RegenPvE: sets TargetStatusProvide, UnlockedByQuestID, TargetType. | abgeleitet |
| ModifySeraphStrikePvP(ref ActionSetting) | Settings of the action SeraphStrikePvP: sets SpecialType, CreateConfig, CanTarget. | abgeleitet |
| ModifyStoneIiiPvE(ref ActionSetting) | Settings of the action StoneIiiPvE: sets UnlockedByQuestID. | abgeleitet |
| ModifyStoneIiPvE(ref ActionSetting) | Settings of the action StoneIiPvE: changes nothing. | abgeleitet |
| ModifyStoneIvPvE(ref ActionSetting) | Settings of the action StoneIvPvE: changes nothing. | abgeleitet |
| ModifyStonePvE(ref ActionSetting) | Settings of the action StonePvE: changes nothing. | abgeleitet |
| ModifyTemperancePvE(ref ActionSetting) | Settings of the action TemperancePvE: sets StatusProvide, IsFriendly. | abgeleitet |
| ModifyTetragrammatonPvE(ref ActionSetting) | Settings of the action TetragrammatonPvE: sets UnlockedByQuestID. | abgeleitet |
| ModifyThinAirPvE(ref ActionSetting) | Settings of the action ThinAirPvE: sets UnlockedByQuestID, StatusProvide, IsFriendly. | abgeleitet |
| Raise | = RaisePvE | abgeleitet |
| SacredSightStacks | Gets the remaining number of Sacred Sight stacks. | 1× bestätigt |
| SingleTargetFiller() | Returns the potency of the best single-target filler at the player's current level (Stone up to Glare III), for DoT break-even checks. | beschrieben |
| StopEnemyCastByJob(IBattleChara, float, float, out IAction?) | Holy or Holy III stops an enemy's cast by stunning it - and every other enemy in its radius that can still be stunned. | 1× bestätigt |
| ThinAirState() | True while the player has Thin Air or used it as the last action, so the time until the status appears is covered. | beschrieben |

## WHM_DefaultPVP

Rotation "Default PVP". (abgeleitet)

[WHM_Default.PVP.Defense.cs](../../RotationSolver/Rotations/Healer/WhiteMage/WHM_Default.PVP.Defense.cs) · [WHM_Default.PVP.cs](../../RotationSolver/Rotations/Healer/WhiteMage/WHM_Default.PVP.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AttackAbility(IAction, out IAction?) | Asks in this order: MiracleOfNaturePvP, SeraphStrikePvP, DiabrosisPvP, base.AttackAbility(). | abgeleitet |
| DefenseSingleAbility(IAction, out IAction?) | Without an affliction to lift, Aquaveil is a barrier for whom the measured course of HP brings into the critical class (concept 25, "PvP: Jobs", A1509). | 1× bestätigt |
| DefenseSingleGCD(out IAction?) | Asks in this order: StoneskinIiPvP, base.DefenseSingleGCD(). | abgeleitet |
| EmergencyAbility(IAction, out IAction?) | Asks in this order: AquaveilPvP, PurifyPvP, base.EmergencyAbility(). | abgeleitet |
| EmergencyGCD(IAction?, out IAction?) | Asks in this order: AquaveilPvP, PurifyPvP, base.EmergencyGCD(). | abgeleitet |
| GeneralGCD(out IAction?) | Asks in this order: AfflatusMiseryPvP, GlareIvPvP, GlareIiiPvP, base.GeneralGCD(). | abgeleitet |
| HealSingleGCD(out IAction?) | Asks in this order: HaelanPvP, CureIiiPvP, CureIiPvP, base.HealSingleGCD(). | abgeleitet |

## WHM_Reborn

Rotation "Reborn". (abgeleitet)

[WHM_Reborn.HitResponse.cs](../../RotationSolver/Rotations/Healer/WhiteMage/WHM_Reborn.HitResponse.cs) · [WHM_Reborn.Universal.cs](../../RotationSolver/Rotations/Healer/WhiteMage/WHM_Reborn.Universal.cs) · [WHM_Reborn.cs](../../RotationSolver/Rotations/Healer/WhiteMage/WHM_Reborn.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AttackAbility(IAction, out IAction?) | Asks in this order: PresenceOfMindPvE, AssizePvE, base.AttackAbility(). | abgeleitet |
| BarrierOutlastsHolyStun() | True when a tank's full-absorb barrier will still stand when the next Holy's stun lands, with at least the configured number of enemies in Holy's radius, one of them still stunnable. Always false in a boss fight. | beschrieben |
| BurstMedicineWindow | = HasPresenceOfMind \|\| (!Presses(PresenceOfMindPvE) && GroupBurstWindow) | abgeleitet |
| CanHealAreaSpell | = base.CanHealAreaSpell && GcdHealsAllowed(GCDHeal) | abgeleitet |
| CanHealSingleSpell | = base.CanHealSingleSpell && GcdHealsAllowed(GCDHeal) | abgeleitet |
| CountDownAction(float) | Returns the pre-pull action by the seconds left: Stone once its cast time plus lead is reached, burst medicine under 3 s, and between 5 and 3 s Regen or Divine Benison on the tank if the setting is on; else the base's choice. | beschrieben |
| DefenseAreaAbility(IAction, out IAction?) | Asks in this order: base.DefenseAreaAbility(), LiturgyOfTheBellPvE, PlenaryIndulgencePvE, TemperancePvE, DivineCaressPvE, AreaDefenseDanger(), LiturgyOfTheBellPvE, base.DefenseAreaAbility(). | abgeleitet |
| DefenseSingleAbility(IAction, out IAction?) | Asks in this order: DivineBenisonPvE, AquaveilPvE, base.DefenseSingleAbility(). | abgeleitet |
| DisplayRotationStatus() | ImGui.Text("Holy while the pack is slowed: " + \_holySlowHold); | abgeleitet |
| DotGoesBeforeHoly(out IAction?) | The due damage over time ahead of Holy, where it brings more than Holy on everything in its radius - and only while no enemy there can be stunned any more: a stun still to land is protection and goes first (concept 08, "Aktionen mit … | 1× bestätigt |
| EmergencyAbility(IAction, out IAction?) | Asks in this order: ThinAirPvE, DivineCaressPvE, PlenaryIndulgencePvE, base.EmergencyAbility(). | abgeleitet |
| GeneralAbility(IAction, out IAction?) | Asks in this order: DivineCaressPvE, TryChargedBarrierAtCap(), base.GeneralAbility(). | abgeleitet |
| GeneralGCD(out IAction?) | Asks in this order: base.GeneralGCD(), TrySustainRegenOnTank(), AfflatusMiseryPvE, AfflatusRapturePvE, AfflatusSolacePvE, GlareIvPvE, AfflatusRapturePvE, DotGoesBeforeHoly(), HolyIiiPvE, HolyPvE, DiaPvE, AeroIiPvE, AeroPvE, GlareIiiPvE … | abgeleitet |
| HealAreaAbility(IAction, out IAction?) | Asks in this order: LiturgyOfTheBellPvE\_28509, AsylumPvE, base.HealAreaAbility(). | abgeleitet |
| HealAreaGCD(out IAction?) | Asks in this order: base.HealAreaGCD(), AfflatusRapturePvE, MedicaIiiPvE, MedicaIiPvE, CureIiiPvE, MedicaPvE, TrySustainRegenOnTank(), base.HealAreaGCD(). | abgeleitet |
| HealSingleAbility(IAction, out IAction?) | Asks in this order: BenedictionPvE, TetragrammatonPvE, LastResortOnFigure(), base.HealSingleAbility(), CanUseWhileMoving(), DivineBenisonPvE, TetragrammatonPvE, base.HealSingleAbility(). | abgeleitet |
| HealSingleGCD(out IAction?) | Asks in this order: base.HealSingleGCD(), AfflatusSolacePvE, RegenPvE, CureIiPvE, CurePvE, TrySustainRegenOnTank(), CureIiPvE, CurePvE, base.HealSingleGCD(). | abgeleitet |
| HoldForSlow(string, bool) | Asked every frame; the trace gets a line when a hold begins, when it ends and why, and when something other than the slow itself releases Holy into a slowed pack - the cap above all, which no other line shows. | 1× bestätigt |
| HolyStunLandsIn(IBaseAction) | The time until a Holy begun with the next GCD has its stun on the enemies: the GCD, the cast, and the delay the session has measured between the hit and the stun. | **verlässlich** |
| LongestHolyStunInRadius(float, out int) | The longest stun of a Holy still running on a hostile inside the radius, including one that has hit and not landed yet ( StunWatch.StunLeftBy). | 1× bestätigt |
| MoveForwardAbility(IAction, out IAction?) | Asks in this order: AetherialShiftPvE, base.MoveForwardAbility(). | abgeleitet |
| NoBurstWindowLeft | The target falls before Presence of Mind is back, so no window comes that Afflatus Misery could wait for (concept 01, "Afflatus Misery am Ende eines Kampfs", A1298). False while no time to kill is measured. | **verlässlich** |
| ProtectiveAbility(IAction, out IAction?) | Asks in this order: LiturgyOfTheBellPvE, base.ProtectiveAbility(). | abgeleitet |
| RaiseGCD(out IAction?) | Asks in this order: RaisePvE, base.RaiseGCD(). | abgeleitet |
| SecondPressWaits() | Whether the second press of Liturgy of the Bell waits: more hits of a learned series are to come, and each heals with its stack for twice what the press gives for it (concept 08, "Der zweite Druck wartet", A1663). | 1× bestätigt |
| ShouldHoldHolyForBarrier() | Whether Holy has to wait because its stun would strand a barrier that pays off only when it is spent in full. | 1× bestätigt |
| ShouldHoldHolyWhilePackSlowed() | Returns whether Holy waits because a slow already thins the pull: more than half the enemies in its radius, and at least the set minimum, still carry it when the stun would land and outlive it. | beschrieben |
| ShouldStretchHolyStun() | Whether this GCD should go to something other than Holy because the stun of the last one outlasts the landing of the next. | 1× bestätigt |
| SwiftRaisePending | No GCD method spends the Swiftcast kept for a raise, while the option for it is on. | 1× bestätigt |
| ThinAirAheadOfRaise(IAction) | Thin Air for the raise that follows: where it costs the raise no time, or where the MP do not pay for this raise and another one - then the charge is worth the animation lock the raise comes later by (concept 11, "Thin Air vor der … | 1× bestätigt |
| TraceStretch(string) | The GCD path asks every frame; a line is written when the outcome changes or once a GCD has passed. | **verlässlich** |
| TrySustainRegenOnTank(out IAction?) | Proactive wall-to-wall sustain: keep Regen up on the tank as they commit to a pull. | 1× bestätigt |
| UnderMpPressure | MP has fallen to where Lucid Dreaming would be cast, and Lucid cannot answer it: it is on cooldown, not yet learned, or switched off. | 1× bestätigt |

## WHM_Reborn.ThinAirUsageStrategy

One of UseAllCharges, ReserveLastChargeForRaise, ReserveLastCharge. (abgeleitet)

[WHM_Reborn.cs](../../RotationSolver/Rotations/Healer/WhiteMage/WHM_Reborn.cs)
