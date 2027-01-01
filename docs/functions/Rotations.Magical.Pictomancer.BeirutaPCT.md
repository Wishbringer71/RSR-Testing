# Rotations.Magical.Pictomancer.BeirutaPCT

<!-- Written by function_docs.py; changes here are overwritten. -->

Ein Typ aus Rotations.Magical.Pictomancer.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

## BeirutaPCT

Rotation "BeirutaPCT", a PictomancerRotation. (abgeleitet)

[BeirutaPCT.cs](../../RotationSolver/Rotations/Magical/Pictomancer/BeirutaPCT.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AdjustForStarryEntry(IAction) | Swaps the chosen GCD when it would block Starry Muse: a subtractive spell for Holy, a too long cast for a white combo spell that leaves room, else Holy. Returns the action unchanged when Starry Muse is not due or nothing fits. | beschrieben |
| AttackAbility(IAction, out IAction?) | As CustomRotation.AttackAbility: The ability that attacks an enemy. | Auszug |
| AutoDefenseBlockedForBurst | = BurstDefense && InOrNearBurst | abgeleitet |
| BurstPrepLeadTime | Returns the seconds needed to use up the hammers and repaint before a burst: remaining stacks, missing motifs including the weapon, and a two-GCD margin. | beschrieben |
| Can112Start | True when the 112 sequence may start: setting and burst on, Starry Muse far away, a fresh Subtractive Palette on a single target, not used within two minutes, and enough filler to outlast the combo buff. | beschrieben |
| ChooseGeneralGCD(out IAction?) | Order of all GCDs outside special holds: single 112, a swiftcast motif, Holy or a creature motif in the first 5 s, the Starry Muse GCDs, Star Prism, hammers while moving or before they run out, an instant Rainbow Drip, planned motifs, Holy … | beschrieben |
| CometCastAllowed | = !HasStarryMuse \|\| HasHyperphantasia \|\| IsQueuedByUser(CometInBlackPvE) | abgeleitet |
| CountDownAction(float) | Returns Rainbow Drip timed to the pull, Fire in Red below level 92, or opener Starry Muse. Null for short countdowns started by others while that setting is on, else the base action. | beschrieben |
| CreatureMotifs | = \_creatureMotifs ??= \[ PomMotifPvE, WingMotifPvE, ClawMotifPvE, MawMotifPvE, \] | abgeleitet |
| CreatureMotifWanted | = LivingMusePvE.Cooldown.HasOneCharge \|\| LivingMusePvE.Cooldown.RecastTimeRemainOneCharge \<= CreatureMotifPvE.Info.CastTime \* 1.7f | abgeleitet |
| DefenseAreaAbility(IAction, out IAction?) | As CustomRotation.DefenseAreaAbility: The ability that defends an area. Asks in this order, each under conditions of its own: TemperaCoatPvE, TemperaGrassaPvE, AddlePvE, base.DefenseAreaAbility(). | Auszug |
| DefenseSingleAbility(IAction, out IAction?) | As CustomRotation.DefenseSingleAbility: The ability that defends a single character. Asks in this order, each under conditions of its own: TemperaCoatPvE, base.DefenseSingleAbility(). | Auszug |
| EmergencyAbility(IAction, out IAction?) | As CustomRotation.EmergencyAbility: Determines if an emergency ability can be used. Asks in this order, each under conditions of its own: SwiftcastPvE, StrikingMusePvE, StarryMusePvE, base.EmergencyAbility(). | Auszug |
| Estimate112FillerSeconds() | Estimates the seconds of GCDs outside the combo that hammers, paintings, Comet and the allowed Holy can fill. Counts one extra Living Muse when it is already at full charges. | beschrieben |
| FillerCombo | Holds the basic combo spells in order of preference: area versions before single target, and within each the subtractive before the normal colours. Built once on first use. | beschrieben |
| GeneralAbility(IAction, out IAction?) | As CustomRotation.GeneralAbility: The ability that can be used anywhere. Asks in this order, each under conditions of its own: SwiftcastPvE, TemperaCoatPvE, TemperaGrassaPvE, TryPotion(), base.GeneralAbility(). | Auszug |
| GeneralGCD(out IAction?) | As CustomRotation.GeneralGCD: Attempts to use the General GCD action. Asks in this order, each under conditions of its own: SwiftcastPvE, RainbowDripPvE, ChooseGeneralGCD(), AdjustForStarryEntry(act). | Auszug |
| HammerSpendTime | = HammerStacks \* HammerGcd | abgeleitet |
| HammersReachBurst | = IsBurst && StarryIn + HammerSpendTime + 1f \<= HammerTimeRemain | abgeleitet |
| HammersReservedForBurst | = HasHammerTime && StarryComing && HammersReachBurst | abgeleitet |
| HammerTimeRemain | = HasHammerTime ? StatusHelper.PlayerStatusTime(true, StatusID.HammerTime) : 0f | abgeleitet |
| HasAetherhuesI | = StatusHelper.PlayerHasStatus(true, StatusID.Aetherhues) | abgeleitet |
| HasAetherhuesII | = StatusHelper.PlayerHasStatus(true, StatusID.AetherhuesIi) | abgeleitet |
| HasCheaperMovementOption | True when something other than a swiftcast motif can cover movement: hammers not reserved for burst, Rainbow Bright, Starstruck, or Comet or Holy without touching the paint reserve. | beschrieben |
| HasComboActive | = HasAetherhuesI \|\| HasAetherhuesII | abgeleitet |
| HasHealerGroundMit | True while the player stands under a Sage's Kerachole or a Scholar's Sacred Soil from anyone. | beschrieben |
| HasInspiration | = StatusHelper.PlayerHasStatus(true, StatusID.Inspiration) | abgeleitet |
| HasSufficientMovement | = InCombat && IsMoving && MovingTime \> MovementTimeThreshold | abgeleitet |
| HoldPaletteForStarry | True when Subtractive Palette should wait because Starry Muse comes up within the time of three subtractive spells plus the motifs still to paint. | beschrieben |
| HolyCometAllowedByPaintReserve | = !(IsBurst && !HasStarryMuse && StarryIn \<= PaintReserveWindow && Paint \<= PaintReserveAmount) | abgeleitet |
| InLongRecastWeaveWindow | True during the extra weave time after a GCD with a recast longer than normal, until the point at which a standard GCD would send the next action. False out of combat. | beschrieben |
| InOrNearBurst | = HasStarryMuse \|\| (IsBurst && StarryMusePvE.EnoughLevel && StarryIn \<= NearBurstDefenseLead) | abgeleitet |
| IsMovementPreferredNextGCD(IAction) | True when the next GCD is Holy, Comet, a hammer, Star Prism or Rainbow Drip, for which Swiftcast for movement would be wasted. False for null. | beschrieben |
| IsPotted | = StatusHelper.PlayerHasStatus(true, StatusID.Medicated) | abgeleitet |
| IsQueuedByUser(IBaseAction) | = DataCenter.CommandNextAction is IBaseAction queued && queued.ID == action.ID | abgeleitet |
| LandscapeNeededFirst | = IsBurst && !LandscapeMotifDrawn && StarryMusePvE.EnoughLevel && StarryIn \<= LandscapeFirstLead | abgeleitet |
| LeavesWeaveSlotFor(IBaseAction, float) | True when, after the given GCD, Starry Muse (ready in the given seconds) still fits before the next one, counting the spell's cast time unless it would be instant. | beschrieben |
| LivingCapIn | = TimeToChargeCap(LivingMusePvE, LivingMusePvE.Cooldown.MaxCharges) | abgeleitet |
| MogHeldAfterFanged | = !HasStarryMuse && \_fangedUsedInStarryAtMs != 0 && Environment.TickCount64 - \_fangedUsedInStarryAtMs \< MogHoldAfterFangedMs | abgeleitet |
| MotifCastAllowed(IBaseAction) | = HasSwift \|\| \_motifCheckForSwift \|\| StopMovingTime \>= MotifStandStillSeconds \|\| IsQueuedByUser(motif) | abgeleitet |
| MotifReadyForSwift(Func\<bool\>) | Runs the given motif check with the stand-still requirement switched off, as if Swiftcast were up, and returns its result. | beschrieben |
| MotifsToPaintBeforeStarry | Returns how many motifs (0 to 3) still have to be painted before Starry Muse: landscape, weapon unless hammers are up, and creature only if a Living Muse charge will be ready by then. | beschrieben |
| MoveForwardAbility(IAction, out IAction?) | As CustomRotation.MoveForwardAbility: The ability that makes the character move forward. Asks in this order, each under conditions of its own: SmudgePvE, base.MoveForwardAbility(). | Auszug |
| MovingPastGrace | = InCombat && IsMoving && MovingTime \> MovementGraceSeconds | abgeleitet |
| MuseDelayActive | = MuseDelayAfterStarry \> 0f && StarryUsedWithin(MuseDelayAfterStarry) | abgeleitet |
| NeedsStrikingMovementRescue(IAction) | True when Striking Muse should be used for instant hammers on the move: sustained movement, no hammers or Swiftcast up, next GCD not Holy or Comet, and neither the charge nor the hammers are needed for the coming burst. | beschrieben |
| OpenerAdjustTime | = OpenWindow == OpenWindowMode.ZeroGcd ? 0 : (DataCenter.PlayerSyncedLevel() \< 92 ? 2 : 5) | abgeleitet |
| OpenerWeaveHold | = \_openerBuffSentMs != 0 && Environment.TickCount64 - \_openerBuffSentMs \< OpenerWeaveHoldMs && IsLastGCD(false, RainbowDripPvE, FireInRedPvE) | abgeleitet |
| PotionAllowedFor(int) | = UsePotion && burstNumber \>= (FirstPotion == FirstPotionTiming.SecondBurst ? 2 : 1) | abgeleitet |
| PottedCreatureMotifWanted | True when the creature motif should be painted under a potion outside burst: past the opener, no creature drawn, and a Living Muse charge ready by the time the painting is done. | beschrieben |
| PreserveLivingForBurst | = CombatTime \> OpenerSeconds && IsBurst && !HasStarryMuse && StarryIn \<= LivingPreserveLead && LivingMusePvE.Cooldown.CurrentCharges \<= 1 | abgeleitet |
| PreserveStrikingForStarry | True when the only Striking Muse charge must be kept because the next one would return too late for the coming Starry Muse. Never true where Striking Muse has a single charge at most. | beschrieben |
| RainbowDripCastAllowed | = !RainbowDripSwift \|\| !InCombat \|\| HasRainbowBright \|\| HasSwift | abgeleitet |
| RainbowDripFinisherDue | True when the finisher setting is on and the hostile target is a boss whose estimated time to kill is under about two seconds. False without an estimate. | beschrieben |
| RainbowDripSwiftPending | True when Swiftcast must come before a Rainbow Drip in combat, because the player queued one with the always-Swiftcast setting or the boss finisher is due. False with Rainbow Bright or Swiftcast already up. | beschrieben |
| ShouldDelayCommandAction(IBaseAction) | = action.ID == RainbowDripPvE.ID && !RainbowDripCastAllowed | abgeleitet |
| ShouldDumpHammers | True when hammers should be spent outside Starry Muse: under a potion unless reserved, before their time or the next Striking Muse charge is lost, or when they cannot last to the coming burst. | beschrieben |
| ShouldHoldGcdForStarry() | True when no GCD should be sent so that Starry Muse can go first: it is ready or nearly so and the GCD is about to roll. Gives up after about a second of idling, tracked in a field. | beschrieben |
| ShouldSpendBlackForPalette | True when Comet should be cast to clear Monochrome Tones so that Subtractive Palette can be used: enough gauge, outside Starry Muse, and near a burst only when the gauge would overflow. | beschrieben |
| ShouldSwiftcastForMovement(IAction) | True when Swiftcast should go on a motif while moving: outside Starry Muse, a motif is needed, and the next GCD does not already cover the movement. Last resort also requires that no cheaper option exists. | beschrieben |
| ShouldSwiftcastPottedMotif | = PottedCreatureMotifWanted && !HasSwift && !IsLastAction(ActionID.SwiftcastPvE) && MotifReadyForSwift(() =\> TryCreatureMotif(skipCastingCheck: true, out \_)) | abgeleitet |
| ShouldUseStrikingOutsideBurst(IAction) | True when Striking Muse should go without waiting for a burst: charges about to cap outside Starry Muse, filler needed in the 112 sequence, or instant hammers needed while moving. | beschrieben |
| StarryComing | = IsBurst && !HasStarryMuse && StarryMusePvE.EnoughLevel | abgeleitet |
| StarryEntryPending | = InCombat && StarryComing && LandscapeMotifDrawn && CombatTime \> OpenerAdjustTime | abgeleitet |
| StarryIdleWeaveOpen | = StarryEntryPending && DataCenter.DefaultGCDRemain \<= 0f | abgeleitet |
| StarryIn | = HasStarryMuse ? 0f : StarryMusePvE.Cooldown.RecastTimeRemainOneCharge | abgeleitet |
| StarryReadyAfterNextGcd | = StarryMusePvE.Cooldown.IsCoolingDown ? MathF.Max(0f, StarryMusePvE.Cooldown.RecastTimeRemainOneCharge) : 0f | abgeleitet |
| StarryUsedWithin(float) | = \_starryUsedAtMs != 0 && Environment.TickCount64 - \_starryUsedAtMs \< seconds \* 1000f | abgeleitet |
| StarryWaitingToWeave | = StarryEntryPending && !StarryMusePvE.Cooldown.IsCoolingDown | abgeleitet |
| StrikingCapIn | = TimeToChargeCap(SteelMusePvE, MaxStrikingMuse) | abgeleitet |
| StrikingHammersReachBurst | = StarryComing && StarryIn + (HammerStackCount \* HammerGcd) + 1f \<= HammerTimeDuration | abgeleitet |
| SubtractiveCombo | = \_subtractiveCombo ??= \[ ThunderIiInMagentaPvE, StoneIiInYellowPvE, BlizzardIiInCyanPvE, ThunderInMagentaPvE, StoneInYellowPvE, BlizzardInCyanPvE, \] | abgeleitet |
| SubtractiveInks | = SubtractiveCombo | abgeleitet |
| SubtractiveStacksHeld | = HasSubtractivePalette ? StatusHelper.PlayerStatusStack(true, StatusID.SubtractivePalette) : 0 | abgeleitet |
| SwiftcastReadyForMovement | True when Swiftcast is enabled for movement, off cooldown and not already up, and the player has been moving long enough. | beschrieben |
| TimeToChargeCap(IBaseAction, int) | Returns the seconds until the muse has the given number of charges, 0 when it already has them. | beschrieben |
| TrackCountdown() | Reads the game's countdown window, keeps the length it started with, and marks it as short and foreign when it was started by someone else with about five seconds or less. Resets when no countdown runs. | beschrieben |
| TrackStarryBursts() | Counts how many times Starry Muse has come up in this fight, read by the potion timing; resets out of combat. | beschrieben |
| Try112FillerGCD(out IAction?) | Filler between the two Blizzard in Cyan casts of the single 112: hammers, hammer or creature motif, Comet, then Holy up to the set number of white paint spent since the start. False when none is left. | beschrieben |
| Try112GCD(out IAction?) | State machine of the optional single 112: one Blizzard in Cyan, fillers until the combo status has run out, then a second Blizzard in Cyan, at most once per 120 s. | 1× bestätigt |
| TryBurstGCD(bool, out IAction?) | GCD under Starry Muse. | beschrieben |
| TryCappingMotif(bool, out IAction?) | Paints a motif so that its muse does not sit at full charges: hammer or creature, each only if not drawn and its muse would be full within 14 s (10 s lead plus 4 s of painting). The hammer is also left out while Hammer Time runs. | beschrieben |
| TryCometInBlack(out IAction?, bool) | Comet in Black under the rotation's own rule: during Starry Muse only with Hyperphantasia up, unless the player queued it. False when that or the action's own check refuses. | beschrieben |
| TryCreatureMotif(bool, out IAction?) | First creature motif that can be painted now, asked in the order Pom, Wing, Claw, Maw; each also needs the standing-still rule for motifs. | beschrieben |
| TryFirstUsable(IBaseAction\[\], bool, out IAction?) | Gives the first action of the list that can be used now, in list order; the list order is thus the priority. Gives null and false when none can. | beschrieben |
| TryHammerChain(out IAction?) | The hammer combo step that is available now, asked from the last to the first: Polishing Hammer, Hammer Brush, Hammer Stamp. | beschrieben |
| TryLivingMuse(out IAction?) | Living Muse by creature, last charge included: only with burst on, not while a charge is kept for Starry Muse, the set delay after it runs or it waits to be woven. | beschrieben |
| TryMotif(IBaseAction, bool, out IAction?) | A motif under the rotation's own rule for casting: Swiftcast up, a check whether Swiftcast would pay, the player standing still for the set seconds, or the motif queued by hand. Then the action's own check decides. | beschrieben |
| TryNeededMotif(bool, out IAction?) | Any motif that can be painted: first one whose muse is about to cap, then hammer (not under Hammer Time or a potion) or creature, last the landscape, which waits while Starry Muse or Hyperphantasia runs. | beschrieben |
| TryOpenerStarry(float, out IAction?) | Offers Starry Muse on the player in the last moments of the countdown if the zero-second opener is chosen and burst is on. On success stamps its use and starts the opener weave hold. | beschrieben |
| TryOrderedMotif(bool, bool, bool, out IAction?) | Picks between hammer and creature motif, each only if the caller allows it. The hammer goes first, the creature first once Living Muse holds 2 charges. | beschrieben |
| TryPlannedMotif(out IAction?) | Motif by plan between bursts; none while Starry Muse or Hyperphantasia runs. | beschrieben |
| TryPotion(out IAction?) | Asks for the burst tincture in combat: in the first 5 s under Hammer Time, when Starry Muse is due within 5 s with burst on, or while it runs. The option for the first potion decides whether the first burst counts or only the second onward. | beschrieben |
| TryPrePullPaint(out IAction?) | Paints before the pull whatever is missing, regardless of cooldowns: hammer or creature, then the landscape unless Hyperphantasia or a potion runs. Last an instant Rainbow Drip under Rainbow Bright. | beschrieben |
| TryRainbowBrightDrip(out IAction?) | Rainbow Drip only while Rainbow Bright makes it instant; false without that status. | beschrieben |
| TryStarPrism(out IAction?) | = StarPrismPvE.CanUse(out act) && HasStarstruck | abgeleitet |
| UpdateInfo() | Runs the per-update tracking of Starry Muse bursts and of the countdown, then the base update. | beschrieben |
| WeaponMotifWanted | True when the hammer motif is worth painting: Steel Muse has or will have a charge when the cast ends, or Starry Muse is within the burst preparation window. | beschrieben |
| WeaponPaintAllowed | = !HasHammerTime && !IsPotted | abgeleitet |
| WeaveBlocked | = OpenerWeaveHold \|\| IsLastGCD(false, SubtractiveInks) \|\| (HasInspiration && IActionHelper.IsLastActionAbility() && IsLastGCD(false, StarPrismPvE)) | abgeleitet |
| WhiteCombo | = \_whiteCombo ??= \[ WaterIiInBluePvE, AeroIiInGreenPvE, FireIiInRedPvE, WaterInBluePvE, AeroInGreenPvE, FireInRedPvE, \] | abgeleitet |
| WhitePaintUsedIn112 | = Math.Max(0, \_112PaintAtStart - Paint - (\_112BlackAtStart && !HasMonochromeTones ? 1 : 0)) | abgeleitet |
