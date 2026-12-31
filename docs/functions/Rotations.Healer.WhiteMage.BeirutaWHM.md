# Rotations.Healer.WhiteMage.BeirutaWHM

<!-- Written by function_docs.py; changes here are overwritten. -->

Ein Typ aus Rotations.Healer.WhiteMage.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

## BeirutaWHM

Rotation "BeirutaWHM", a WhiteMageRotation. (abgeleitet)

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
| AttackAbility(IAction, out IAction?) | As CustomRotation.AttackAbility: The ability that attacks an enemy. Asks in this order, each under conditions of its own: PresenceOfMindPvE, AssizePvE, SwiftcastPvE, base.AttackAbility(). | Auszug |
| BenedictionAvailable | = BenedictionPvE.EnoughLevel && BenedictionPvE.IsEnabled && !BenedictionPvE.Cooldown.IsCoolingDown | abgeleitet |
| BenedictionHealValue | = UseCustomHPThreshold ? BenedictionHeal : 0.15f | abgeleitet |
| BenedictionModeValue | = UseCustomHPThreshold ? BenedictionMode : BenedictionUsage.Off | abgeleitet |
| BenedictionTankOnlyValue | = !UseCustomHPThreshold \|\| BenedictionTankOnly | abgeleitet |
| BurstEndingForGlareIv | True when the first raid buff to end leaves only enough GCDs for the remaining Glare IV stacks plus a few spare ones. | beschrieben |
| BurstLilyPrepWanted | True when lilies should be spent now so that Misery is ready for raid buffs: burst is near, or running with two Blood Lilies. Only while Misery is held; may spend the last lily if one Blood Lily is missing. | beschrieben |
| CanCastHealSpell | = !MovingPastGrace \|\| HasSwift | abgeleitet |
| CanRunHealEngine | = Service.Config.AutoHeal && InCombat && !HasHealingLockout | abgeleitet |
| CanUseCurrentDia(out IAction?, bool) | The damage over time of the level: Dia, before it Aero II, before that Aero. With skipStatusProvideCheck it goes even while the old one still runs. | beschrieben |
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
| DefenseAreaAbility(IAction, out IAction?) | As CustomRotation.DefenseAreaAbility: The ability that defends an area. Asks in this order, each under conditions of its own: TryRaidwideBenison(), base.DefenseAreaAbility(). | Auszug |
| DefenseSingleAbility(IAction, out IAction?) | As CustomRotation.DefenseSingleAbility: The ability that defends a single character. Asks in this order, each under conditions of its own: TryTankMitigation(), base.DefenseSingleAbility(). | Auszug |
| EffectiveHpRatio(IBattleChara) | = BeirutaHealModel.EffectiveHpRatio(member, WardMode, LandingHotPotency(member)) | abgeleitet |
| EmergencyAbility(IAction, out IAction?) | As CustomRotation.EmergencyAbility: Determines if an emergency ability can be used. | Auszug |
| EmergencyGCD(IAction?, out IAction?) | As CustomRotation.EmergencyGCD: Attempts to use the Emergency GCD action. Asks in this order, each under conditions of its own: BeirutaAccretion.TryUseOn(), base.EmergencyGCD(). | Auszug |
| EnemyAggroTank | Returns the tank in the party that the player's current target is targeting; null without a target or when it targets someone else. | beschrieben |
| FindCureIiiCenter(float) | Returns the member around whom Cure III would hit the most injured, needing at least the AoE minimum below the threshold (0..1). Null when no place reaches it or it would fill an Accretion debuff out of order. | beschrieben |
| FindLowest(float, Func\<IBattleChara, bool\>) | Returns the living party member with the lowest HP ratio within the range (yalms) that passes the filter, skipping heal-blocked members; null when none fits. | beschrieben |
| GeneralGCD(out IAction?) | As CustomRotation.GeneralGCD: Attempts to use the General GCD action. | Auszug |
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
| RaiseGCD(out IAction?) | As CustomRotation.RaiseGCD: Offers the raise GCD of a rotation, for a rotation to override; the base offers none and returns false. Asks in this order, each under conditions of its own: RaisePvE, base.RaiseGCD(). | Auszug |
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
| TryAoeHealGCD(bool, out IAction?) | Group heal GCD for 3 or more injured within 20 yalms. | beschrieben |
| TryAquaveilOn(IBattleChara, out IAction?) | Offers Aquaveil on the given target unless it already has one from anyone. False with a null action otherwise. | beschrieben |
| TryBenediction(out IAction?) | Offers Benediction by the usage setting: on a member in Walking Dead if chosen, then on the lowest member below the threshold, tanks only by default, without fresh mitigation. False when set to Off, as it is without custom healing settings. | beschrieben |
| TryBenisonOn(IBattleChara, out IAction?) | Offers Divine Benison on the given target, spending the last charge if needed, unless it already has one from anyone. | beschrieben |
| TryHealAbility(out IAction?) | Healing abilities, with automatic healing on, in combat and without Liturgy of the Bell. | beschrieben |
| TryHealGCD(out IAction?) | Healing GCDs, with automatic healing on, in combat and without Liturgy of the Bell. | beschrieben |
| TryMovementGCD(out IAction?) | Instant GCDs after 0.3 s of movement, not under Swiftcast. | beschrieben |
| TryRaidwideBenison(out IAction?) | Divine Benison, last charge included, on the lowest member within 30 yalms who is no tank and carries none yet. | beschrieben |
| TryTankMitigation(IBattleChara?, out IAction?) | Divine Benison, else Aquaveil, on the given tank if that shield does not lie on him yet. False for null, a non-tank, one out of 30 yalms, or one that healing cannot help now (invulnerable, Living Dead, Holmgang with more than 1 s left). | beschrieben |
| TryTetragrammatonOn(IBattleChara, out IAction?) | Offers Tetragrammaton on the given target, spending the last charge if needed. False under Living Dead or when the heal would fill an Accretion debuff out of order. | beschrieben |
| TryThinAir(IAction, out IAction?) | Thin Air for a raise, Medica III, Cure III or a spell of at least the set MP; the last charge goes only as the option allows. | beschrieben |
| UpdateInfo() | Runs the per-update tracking: Ward Mode toast and switch-off on death, and raidwide preparation. | beschrieben |
