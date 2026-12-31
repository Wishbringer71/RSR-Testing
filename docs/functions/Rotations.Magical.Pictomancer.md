# Rotations.Magical.Pictomancer

<!-- Written by function_docs.py; changes here are overwritten. -->

Basisklasse des Jobs Pictomancer mit seinen Aktionen und die Rotationen für ihn.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

## BeirutaPCT

Rotation "BeirutaPCT". (abgeleitet)

[BeirutaPCT.cs](../../RotationSolver/Rotations/Magical/Pictomancer/BeirutaPCT.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AdjustForStarryEntry(IAction) | Swaps the chosen GCD when it would block Starry Muse: a subtractive spell for Holy, a too long cast for a white combo spell that leaves room, else Holy. Returns the action unchanged when Starry Muse is not due or nothing fits. | beschrieben |
| AttackAbility(IAction, out IAction?) | Asks in this order: StrikingMusePvE, SubtractivePalettePvE, StrikingMusePvE, RetributionOfTheMadeenPvE, MogOfTheAgesPvE, TryLivingMuse(), base.AttackAbility(). | abgeleitet |
| AutoDefenseBlockedForBurst | = BurstDefense && InOrNearBurst | abgeleitet |
| BurstPrepLeadTime | Returns the seconds needed to use up the hammers and repaint before a burst: remaining stacks, missing motifs including the weapon, and a two-GCD margin. | beschrieben |
| Can112Start | True when the 112 sequence may start: setting and burst on, Starry Muse far away, a fresh Subtractive Palette on a single target, not used within two minutes, and enough filler to outlast the combo buff. | beschrieben |
| ChooseGeneralGCD(out IAction?) | Asks in this order: Try112GCD(), TryCreatureMotif(), TryNeededMotif(), HolyInWhitePvE, TryCreatureMotif(), TryBurstGCD(), TryStarPrism(), TryHammerChain(), TryRainbowBrightDrip(), TryPrePullPaint(), TryPlannedMotif(), TryCometInBlack() … | abgeleitet |
| CometCastAllowed | = !HasStarryMuse \|\| HasHyperphantasia \|\| IsQueuedByUser(CometInBlackPvE) | abgeleitet |
| CountDownAction(float) | Returns Rainbow Drip timed to the pull, Fire in Red below level 92, or opener Starry Muse. Null for short countdowns started by others while that setting is on, else the base action. | beschrieben |
| CreatureMotifs | = \_creatureMotifs ??= \[ PomMotifPvE, WingMotifPvE, ClawMotifPvE, MawMotifPvE, \] | abgeleitet |
| CreatureMotifWanted | = LivingMusePvE.Cooldown.HasOneCharge \|\| LivingMusePvE.Cooldown.RecastTimeRemainOneCharge \<= CreatureMotifPvE.Info.CastTime \* 1.7f | abgeleitet |
| DefenseAreaAbility(IAction, out IAction?) | Asks in this order: TemperaCoatPvE, TemperaGrassaPvE, AddlePvE, base.DefenseAreaAbility(). | abgeleitet |
| DefenseSingleAbility(IAction, out IAction?) | Asks in this order: TemperaCoatPvE, base.DefenseSingleAbility(). | abgeleitet |
| EmergencyAbility(IAction, out IAction?) | Asks in this order: SwiftcastPvE, StrikingMusePvE, StarryMusePvE, base.EmergencyAbility(). | abgeleitet |
| Estimate112FillerSeconds() | Estimates the seconds of GCDs outside the combo that hammers, paintings, Comet and the allowed Holy can fill. Counts one extra Living Muse when it is already at full charges. | beschrieben |
| FillerCombo | Holds the basic combo spells in order of preference: area versions before single target, and within each the subtractive before the normal colours. Built once on first use. | beschrieben |
| GeneralAbility(IAction, out IAction?) | Asks in this order: SwiftcastPvE, TemperaCoatPvE, TemperaGrassaPvE, TryPotion(), base.GeneralAbility(). | abgeleitet |
| GeneralGCD(out IAction?) | Asks in this order: SwiftcastPvE, RainbowDripPvE, ChooseGeneralGCD(). | abgeleitet |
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
| MoveForwardAbility(IAction, out IAction?) | Asks in this order: SmudgePvE, base.MoveForwardAbility(). | abgeleitet |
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
| Try112FillerGCD(out IAction?) | Asks in this order: TryHammerChain(), TryOrderedMotif(), TryCometInBlack(), HolyInWhitePvE. | abgeleitet |
| Try112GCD(out IAction?) | Asks in this order: BlizzardInCyanPvE, Try112FillerGCD(), BlizzardInCyanPvE. | abgeleitet |
| TryBurstGCD(bool, out IAction?) | Asks in this order: TryCometInBlack(), TryStarPrism(), TryHammerChain(), TryRainbowBrightDrip(), TryFirstUsable(), TryCometInBlack(), TryFirstUsable(), TryStarPrism(), TryHammerChain(), TryRainbowBrightDrip(). | abgeleitet |
| TryCappingMotif(bool, out IAction?) | Asks in this order: TryOrderedMotif(). | abgeleitet |
| TryCometInBlack(out IAction?, bool) | Asks in this order: CometInBlackPvE. | abgeleitet |
| TryCreatureMotif(bool, out IAction?) | Asks in this order: TryMotif(). | abgeleitet |
| TryFirstUsable(IBaseAction\[\], bool, out IAction?) | Asks in this order: action. | abgeleitet |
| TryHammerChain(out IAction?) | Asks in this order: PolishingHammerPvE, HammerBrushPvE, HammerStampPvE. | abgeleitet |
| TryLivingMuse(out IAction?) | Asks in this order: RetributionOfTheMadeenPvE, PomMusePvE, WingedMusePvE, MogOfTheAgesPvE, ClawedMusePvE, FangedMusePvE. | abgeleitet |
| TryMotif(IBaseAction, bool, out IAction?) | Asks in this order: motif. | abgeleitet |
| TryNeededMotif(bool, out IAction?) | Asks in this order: TryCappingMotif(), TryOrderedMotif(), TryMotif(). | abgeleitet |
| TryOpenerStarry(float, out IAction?) | Offers Starry Muse on the player in the last moments of the countdown if the zero-second opener is chosen and burst is on. On success stamps its use and starts the opener weave hold. | beschrieben |
| TryOrderedMotif(bool, bool, bool, out IAction?) | Asks in this order: TryCreatureMotif(), TryMotif(), TryCreatureMotif(). | abgeleitet |
| TryPlannedMotif(out IAction?) | Asks in this order: TryCappingMotif(), TryMotif(), TryOrderedMotif(). | abgeleitet |
| TryPotion(out IAction?) | Asks in this order: UseBurstMedicine(). | abgeleitet |
| TryPrePullPaint(out IAction?) | Asks in this order: TryOrderedMotif(), TryMotif(), TryRainbowBrightDrip(). | abgeleitet |
| TryRainbowBrightDrip(out IAction?) | Asks in this order: RainbowDripPvE. | abgeleitet |
| TryStarPrism(out IAction?) | Asks in this order: StarPrismPvE. | abgeleitet |
| UpdateInfo() | Runs the per-update tracking of Starry Muse bursts and of the countdown, then the base update. | beschrieben |
| WeaponMotifWanted | True when the hammer motif is worth painting: Steel Muse has or will have a charge when the cast ends, or Starry Muse is within the burst preparation window. | beschrieben |
| WeaponPaintAllowed | = !HasHammerTime && !IsPotted | abgeleitet |
| WeaveBlocked | = OpenerWeaveHold \|\| IsLastGCD(false, SubtractiveInks) \|\| (HasInspiration && IActionHelper.IsLastActionAbility() && IsLastGCD(false, StarPrismPvE)) | abgeleitet |
| WhiteCombo | = \_whiteCombo ??= \[ WaterIiInBluePvE, AeroIiInGreenPvE, FireIiInRedPvE, WaterInBluePvE, AeroInGreenPvE, FireInRedPvE, \] | abgeleitet |
| WhitePaintUsedIn112 | = Math.Max(0, \_112PaintAtStart - Paint - (\_112BlackAtStart && !HasMonochromeTones ? 1 : 0)) | abgeleitet |

## BeirutaPCT.FirstPotionTiming

One of Opener, SecondBurst. (abgeleitet)

[BeirutaPCT.cs](../../RotationSolver/Rotations/Magical/Pictomancer/BeirutaPCT.cs)

## BeirutaPCT.OpenWindowMode

One of Balance, ZeroGcd. (abgeleitet)

[BeirutaPCT.cs](../../RotationSolver/Rotations/Magical/Pictomancer/BeirutaPCT.cs)

## BeirutaPCT.Phase112

One of None, Armed, Filler, Second. (abgeleitet)

[BeirutaPCT.cs](../../RotationSolver/Rotations/Magical/Pictomancer/BeirutaPCT.cs)

## BeirutaPCT.SwiftcastMovementPriority

One of LastResort, First. (abgeleitet)

[BeirutaPCT.cs](../../RotationSolver/Rotations/Magical/Pictomancer/BeirutaPCT.cs)

## PCT_DefaultPvP

Rotation "Default PvP". (abgeleitet)

[PCT_Default.PVP.cs](../../RotationSolver/Rotations/Magical/Pictomancer/PCT_Default.PVP.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AttackAbility(IAction, out IAction?) | Asks in this order: RustPvP, PhantomDartPvP, TemperaGrassaPvP, PomMusePvP, WingedMusePvP, ClawedMusePvP, FangedMusePvP, SubtractivePalettePvP, ReleaseSubtractivePalettePvP, base.AttackAbility(). | abgeleitet |
| DefenseSingleAbility(IAction, out IAction?) | Asks in this order: TemperaCoatPvP, TemperaGrassaPvP, base.DefenseSingleAbility(). | abgeleitet |
| GeneralGCD(out IAction?) | Asks in this order: CometPvP, StarPrismPvP, MogOfTheAgesPvP, RetributionOfTheMadeenPvP, HolyInWhitePvP, CometInBlackPvP, PomMotifPvP, WingMotifPvP, ClawMotifPvP, MawMotifPvP, FireInRedPvP, base.GeneralGCD(). | abgeleitet |

## PCT_Reborn

Rotation "Reborn". (abgeleitet)

[PCT_Reborn.StarryHold.cs](../../RotationSolver/Rotations/Magical/Pictomancer/PCT_Reborn.StarryHold.cs) · [PCT_Reborn.Universal.cs](../../RotationSolver/Rotations/Magical/Pictomancer/PCT_Reborn.Universal.cs) · [PCT_Reborn.cs](../../RotationSolver/Rotations/Magical/Pictomancer/PCT_Reborn.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AttackAbility(IAction, out IAction?) | Asks in this order: StarryMusePvE, StrikingMusePvE, SubtractivePalettePvE, WingedMusePvE, FangedMusePvE, RetributionOfTheMadeenPvE, MogOfTheAgesPvE, StrikingMusePvE, base.AttackAbility(), FangedMusePvE, PomMusePvE, WingedMusePvE … | abgeleitet |
| BurstMedicineWindow | = HasStarryMuse | abgeleitet |
| CountDownAction(float) | Defines logic for actions to take during the countdown before combat starts. | 1× bestätigt |
| CreaturesWaitForStarry | The portrait and the last charge of the muses go under Starry Muse, where the raid buffs lie too (concept 01, "PCT", A1476), while it is no further off than the recast the portraits share. | 1× bestätigt |
| DefenseAreaAbility(IAction, out IAction?) | Asks in this order: TemperaCoatPvE, TemperaGrassaPvE, UseAddle(), base.DefenseAreaAbility(). | abgeleitet |
| DefenseSingleAbility(IAction, out IAction?) | Asks in this order: TemperaCoatPvE, UseAddle(), base.DefenseSingleAbility(). | abgeleitet |
| DrawMotifs(out IAction?) | Asks in this order: PomMotifPvE, WingMotifPvE, ClawMotifPvE, MawMotifPvE, HammerMotifPvE, StarrySkyMotifPvE, RainbowDripPvE, StarrySkyMotifPvE, PomMotifPvE, WingMotifPvE, ClawMotifPvE, MawMotifPvE, HammerMotifPvE. | abgeleitet |
| DrawMotifWithSwiftcast(out IAction?) | Asks in this order: PomMotifPvE, WingMotifPvE, ClawMotifPvE, MawMotifPvE, HammerMotifPvE, StarrySkyMotifPvE. | abgeleitet |
| EmergencyAbility(IAction, out IAction?) | Asks in this order: SwiftcastPvE, base.EmergencyAbility(). | abgeleitet |
| GeneralAbility(IAction, out IAction?) | Asks in this order: TemperaGrassaPvE, base.GeneralAbility(). | abgeleitet |
| GeneralGCD(out IAction?) | Asks in this order: UseOpenerAndPriority(), DrawMotifs(), PaintWhileMoving(), DrawMotifWithSwiftcast(), SpendPaint(), RefreshMotifsAsFallback(), base.GeneralGCD(). | abgeleitet |
| InBurstStatus | = StatusHelper.PlayerHasStatus(true, StatusID.StarryMuse) | abgeleitet |
| MoveForwardAbility(IAction, out IAction?) | Asks in this order: SmudgePvE, base.MoveForwardAbility(). | abgeleitet |
| PaintWhileMoving(out IAction?) | Asks in this order: PolishingHammerPvE, HammerBrushPvE, HammerStampPvE, CometInBlackPvE, HolyInWhitePvE. | abgeleitet |
| RefreshMotifsAsFallback(out IAction?) | Asks in this order: PomMotifPvE, WingMotifPvE, ClawMotifPvE, MawMotifPvE, HammerMotifPvE, StarrySkyMotifPvE. | abgeleitet |
| SpendPaint(out IAction?) | Asks in this order: CometInBlackPvE, HolyInWhitePvE, CometInBlackPvE, ThunderIiInMagentaPvE, StoneIiInYellowPvE, BlizzardIiInCyanPvE, WaterIiInBluePvE, AeroIiInGreenPvE, FireIiInRedPvE, ThunderInMagentaPvE, StoneInYellowPvE … | abgeleitet |
| UseOpenerAndPriority(out IAction?) | Asks in this order: HolyInWhitePvE, PomMotifPvE, WingMotifPvE, ClawMotifPvE, MawMotifPvE, RainbowDripPvE, CometInBlackPvE, StarPrismPvE, PolishingHammerPvE, HammerBrushPvE, HammerStampPvE. | abgeleitet |

## PictomancerRotation

Base of the Pictomancer rotations: exposes paint, palette, canvas and creature flags, own statuses and button replacements, and sets the use conditions of the Pictomancer actions. (beschrieben)

[PictomancerRotation.PvP.cs](../../RotationSolver/Rotations/Magical/Pictomancer/PictomancerRotation.PvP.cs) · [PictomancerRotation.cs](../../RotationSolver/Rotations/Magical/Pictomancer/PictomancerRotation.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AeroIiInGreenPvEReady | = Service.GetAdjustedActionId(ActionID.FireIiInRedPvE) == ActionID.AeroIiInGreenPvE && !HasSubtractivePalette | abgeleitet |
| AeroInGreenPvEReady | = Service.GetAdjustedActionId(ActionID.FireInRedPvE) == ActionID.AeroInGreenPvE && !HasSubtractivePalette | abgeleitet |
| CanvasFlags | Which canvas flags are present. Pom = 1, Wing = 2, Claw = 4, Maw = 8, Weapon = 0x10, Landscape = 0x20, these are the motif flags | 1× bestätigt |
| ClawedMusePvEReady | = Service.GetAdjustedActionId(ActionID.LivingMusePvE) == ActionID.ClawedMusePvE | abgeleitet |
| ClawMotifPvEReady | = Service.GetAdjustedActionId(ActionID.CreatureMotifPvE) == ActionID.ClawMotifPvE | abgeleitet |
| CreatureFlags | Which creature flags are present. Pom = 1, Wings = 2, Claw = 4, MooglePortait = 0x10, MadeenPortrait = 0x20, these are the small paintings above Maw/Pom | 1× bestätigt |
| CreatureMotifDrawn | True while a creature motif is drawn on the canvas. | beschrieben |
| DisplayBaseStatus() | Draws the Pictomancer gauge, motif and muse flags, statuses and stacks, and which button replacements are active, as ImGui text. | beschrieben |
| FangedMusePvEReady | = Service.GetAdjustedActionId(ActionID.LivingMusePvE) == ActionID.FangedMusePvE | abgeleitet |
| HammerBrushPvEReady | = Service.GetAdjustedActionId(ActionID.HammerStampPvE) == ActionID.HammerBrushPvE | abgeleitet |
| HammerMotifPvEReady | = Service.GetAdjustedActionId(ActionID.WeaponMotifPvE) == ActionID.HammerMotifPvE | abgeleitet |
| HammerStacks | Holds the remaining amount of HammerTime stacks | 1× bestätigt |
| HasAetherhues | Indicates if the player has Aetherhues. | **verlässlich** |
| HasAetherhues2 | Indicates if the player has Aetherhues II. | 1× bestätigt |
| HasHammerTime | Indicates if the player has Hammer Time. | 1× bestätigt |
| HasHyperphantasia | Indicates if the player has Hyperphantasia. | 1× bestätigt |
| HasMonochromeTones | Indicates if the player has Monochrome Tones. | 1× bestätigt |
| HasRainbowBright | Indicates if the player has Rainbow Bright. | **verlässlich** |
| HasStarryMuse | Indicates if the player has Starry Muse. | 1× bestätigt |
| HasStarstruck | True while the player has Starstruck. | beschrieben |
| HasSubtractivePalette | Indicates if the player has Subtractive Palette. | 1× bestätigt |
| HasSubtractiveSpectrum | Indicates if the player has Subtractive Spectrum. | 1× bestätigt |
| HolyHealsPvP | Whether a charge of Holy in White and Comet in Black, which they share, goes to the healing: at least the cure Holy in White states is missing (concept 25, "PvP: Jobs", A1508). | 1× bestätigt |
| IsClawMotifReady | Is Claw Motif ready | 1× bestätigt |
| IsClawMuseReady | True while the canvas holds the Claw motif, so Clawed Muse can be used. | beschrieben |
| IsHammerMuseReady | Is Hammer ready | 1× bestätigt |
| IsMawMotifReady | Is Maw Motif ready | 1× bestätigt |
| IsMawMuseReady | Is Maw ready | 1× bestätigt |
| IsPomMotifReady | Is Pom Motif ready | 1× bestätigt |
| IsPomMuseReady | True while the canvas holds the Pom motif, so Pom Muse can be used. | beschrieben |
| IsStarryMuseReady | Is Starry ready | 1× bestätigt |
| IsWingMotifReady | Is Wing Motif ready | 1× bestätigt |
| IsWingMuseReady | True while the canvas holds the Wing motif, so Winged Muse can be used. | beschrieben |
| LandscapeMotifDrawn | True while the landscape motif is drawn on the canvas. | beschrieben |
| Level100 | Determines if player is max level or not | 1× bestätigt |
| MadeenPortraitReady | True while the Madeen portrait is ready to use. | beschrieben |
| MawMotifPvEReady | = Service.GetAdjustedActionId(ActionID.CreatureMotifPvE) == ActionID.MawMotifPvE | abgeleitet |
| MaxStrikingMuse | Number of max charges Striking Muse can have | 1× bestätigt |
| MedicineType | = MedicineType.Intelligence | abgeleitet |
| ModifyAdventOfChocobastionPvP(ref ActionSetting) | Settings of the action AdventOfChocobastionPvP: sets CreateConfig. | abgeleitet |
| ModifyAeroIiInGreenPvE(ref ActionSetting) | Settings of the action AeroIiInGreenPvE: sets ActionCheck, StatusProvide, CreateConfig. | abgeleitet |
| ModifyAeroInGreenPvE(ref ActionSetting) | Settings of the action AeroInGreenPvE: sets ActionCheck, StatusProvide. | abgeleitet |
| ModifyAeroInGreenPvP(ref ActionSetting) | Settings of the action AeroInGreenPvP: sets StatusNeed, StatusProvide, CreateConfig. | abgeleitet |
| ModifyBlizzardIiInCyanPvE(ref ActionSetting) | Settings of the action BlizzardIiInCyanPvE: sets ActionCheck, StatusProvide, CreateConfig. | abgeleitet |
| ModifyBlizzardInCyanPvE(ref ActionSetting) | Settings of the action BlizzardInCyanPvE: sets ActionCheck, StatusProvide. | abgeleitet |
| ModifyBlizzardInCyanPvP(ref ActionSetting) | Settings of the action BlizzardInCyanPvP: sets StatusNeed, StatusProvide, CreateConfig. | abgeleitet |
| ModifyClawedMusePvE(ref ActionSetting) | Settings of the action ClawedMusePvE: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifyClawedMusePvP(ref ActionSetting) | Settings of the action ClawedMusePvP: sets StatusNeed, MPOverride, StatusProvide, CreateConfig. | abgeleitet |
| ModifyClawMotifPvE(ref ActionSetting) | Settings of the action ClawMotifPvE: sets ActionCheck. | abgeleitet |
| ModifyClawMotifPvP(ref ActionSetting) | Settings of the action ClawMotifPvP: sets StatusNeed, MPOverride, StatusProvide, CreateConfig, IsFriendly. | abgeleitet |
| ModifyCometInBlackPvE(ref ActionSetting) | Settings of the action CometInBlackPvE: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifyCometInBlackPvP(ref ActionSetting) | Settings of the action CometInBlackPvP: sets StatusNeed, CreateConfig. | abgeleitet |
| ModifyCreatureMotifPvE(ref ActionSetting) | Settings of the action CreatureMotifPvE: changes nothing. | abgeleitet |
| ModifyCreatureMotifPvP(ref ActionSetting) | Settings of the action CreatureMotifPvP: sets CreateConfig. | abgeleitet |
| ModifyFangedMusePvE(ref ActionSetting) | Settings of the action FangedMusePvE: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifyFangedMusePvP(ref ActionSetting) | Settings of the action FangedMusePvP: sets StatusNeed, MPOverride, StatusProvide, CreateConfig. | abgeleitet |
| ModifyFireIiInRedPvE(ref ActionSetting) | Settings of the action FireIiInRedPvE: sets ActionCheck, StatusProvide, CreateConfig. | abgeleitet |
| ModifyFireInRedPvE(ref ActionSetting) | Settings of the action FireInRedPvE: sets ActionCheck, StatusProvide. | abgeleitet |
| ModifyFireInRedPvP(ref ActionSetting) | Settings of the action FireInRedPvP: sets CreateConfig. | abgeleitet |
| ModifyHammerBrushPvE(ref ActionSetting) | Settings of the action HammerBrushPvE: sets ActionCheck, ComboIds, CreateConfig. | abgeleitet |
| ModifyHammerMotifPvE(ref ActionSetting) | Settings of the action HammerMotifPvE: sets ActionCheck. | abgeleitet |
| ModifyHammerStampPvE(ref ActionSetting) | Settings of the action HammerStampPvE: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifyHolyInWhitePvE(ref ActionSetting) | Settings of the action HolyInWhitePvE: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifyHolyInWhitePvP(ref ActionSetting) | Settings of the action HolyInWhitePvP: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifyLandscapeMotifPvE(ref ActionSetting) | Settings of the action LandscapeMotifPvE: changes nothing. | abgeleitet |
| ModifyLivingMusePvE(ref ActionSetting) | Settings of the action LivingMusePvE: sets ActionCheck. | abgeleitet |
| ModifyLivingMusePvP(ref ActionSetting) | Settings of the action LivingMusePvP: sets CreateConfig. | abgeleitet |
| ModifyMawMotifPvE(ref ActionSetting) | Settings of the action MawMotifPvE: sets ActionCheck. | abgeleitet |
| ModifyMawMotifPvP(ref ActionSetting) | Settings of the action MawMotifPvP: sets StatusNeed, MPOverride, StatusProvide, CreateConfig, IsFriendly. | abgeleitet |
| ModifyMogOfTheAgesPvE(ref ActionSetting) | Settings of the action MogOfTheAgesPvE: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifyMogOfTheAgesPvP(ref ActionSetting) | Settings of the action MogOfTheAgesPvP: sets StatusNeed, MPOverride, TargetStatusProvide, CreateConfig. | abgeleitet |
| ModifyPolishingHammerPvE(ref ActionSetting) | Settings of the action PolishingHammerPvE: sets ActionCheck, ComboIds, CreateConfig. | abgeleitet |
| ModifyPomMotifPvE(ref ActionSetting) | Settings of the action PomMotifPvE: sets ActionCheck. | abgeleitet |
| ModifyPomMotifPvP(ref ActionSetting) | Settings of the action PomMotifPvP: sets StatusNeed, MPOverride, StatusProvide, CreateConfig, IsFriendly. | abgeleitet |
| ModifyPomMusePvE(ref ActionSetting) | Settings of the action PomMusePvE: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifyPomMusePvP(ref ActionSetting) | Settings of the action PomMusePvP: sets StatusNeed, MPOverride, StatusProvide, CreateConfig. | abgeleitet |
| ModifyRainbowDripPvE(ref ActionSetting) | Settings of the action RainbowDripPvE: sets CreateConfig. | abgeleitet |
| ModifyRetributionOfTheMadeenPvE(ref ActionSetting) | Settings of the action RetributionOfTheMadeenPvE: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifyRetributionOfTheMadeenPvP(ref ActionSetting) | Settings of the action RetributionOfTheMadeenPvP: sets StatusNeed, MPOverride, CreateConfig. | abgeleitet |
| ModifyScenicMusePvE(ref ActionSetting) | Settings of the action ScenicMusePvE: changes nothing. | abgeleitet |
| ModifySmudgePvE(ref ActionSetting) | Settings of the action SmudgePvE: sets IsFriendly, SpecialType, BackstepDistance. | abgeleitet |
| ModifySmudgePvP(ref ActionSetting) | Settings of the action SmudgePvP: sets SpecialType, BackstepDistance, StatusProvide, CreateConfig, IsFriendly. | abgeleitet |
| ModifyStarPrismPvE(ref ActionSetting) | Settings of the action StarPrismPvE: sets StatusNeed, CreateConfig. | abgeleitet |
| ModifyStarPrismPvP(ref ActionSetting) | Settings of the action StarPrismPvP: sets StatusNeed, MPOverride, StatusProvide, CreateConfig. | abgeleitet |
| ModifyStarryMusePvE(ref ActionSetting) | Settings of the action StarryMusePvE: sets ActionCheck, StatusProvide, StatusFromSelf, TargetType, TimeToKillBefore, CreateConfig. | abgeleitet |
| ModifyStarrySkyMotifPvE(ref ActionSetting) | Settings of the action StarrySkyMotifPvE: sets ActionCheck. | abgeleitet |
| ModifySteelMusePvE(ref ActionSetting) | Settings of the action SteelMusePvE: changes nothing. | abgeleitet |
| ModifyStoneIiInYellowPvE(ref ActionSetting) | Settings of the action StoneIiInYellowPvE: sets ActionCheck, StatusProvide, CreateConfig. | abgeleitet |
| ModifyStoneInYellowPvE(ref ActionSetting) | Settings of the action StoneInYellowPvE: sets ActionCheck, StatusProvide. | abgeleitet |
| ModifyStoneInYellowPvP(ref ActionSetting) | Settings of the action StoneInYellowPvP: sets StatusNeed, StatusProvide, CreateConfig. | abgeleitet |
| ModifyStrikingMusePvE(ref ActionSetting) | Settings of the action StrikingMusePvE: sets ActionCheck. | abgeleitet |
| ModifySubtractivePalettePvE(ref ActionSetting) | Settings of the action SubtractivePalettePvE: sets ActionCheck, StatusProvide. | abgeleitet |
| ModifySubtractivePalettePvP(ref ActionSetting) | Settings of the action SubtractivePalettePvP: sets ActionCheck, StatusProvide, CreateConfig, IsFriendly. | abgeleitet |
| ModifyTemperaCoatPvE(ref ActionSetting) | Settings of the action TemperaCoatPvE: sets StatusProvide. | abgeleitet |
| ModifyTemperaCoatPvP(ref ActionSetting) | Settings of the action TemperaCoatPvP: sets StatusProvide, CreateConfig, IsFriendly. | abgeleitet |
| ModifyTemperaGrassaPvE(ref ActionSetting) | Settings of the action TemperaGrassaPvE: sets StatusNeed, StatusProvide, CreateConfig. | abgeleitet |
| ModifyTemperaGrassaPvP(ref ActionSetting) | Settings of the action TemperaGrassaPvP: sets StatusNeed, StatusProvide, CreateConfig. | abgeleitet |
| ModifyThunderIiInMagentaPvE(ref ActionSetting) | Settings of the action ThunderIiInMagentaPvE: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifyThunderInMagentaPvE(ref ActionSetting) | Settings of the action ThunderInMagentaPvE: sets ActionCheck. | abgeleitet |
| ModifyThunderInMagentaPvP(ref ActionSetting) | Settings of the action ThunderInMagentaPvP: sets StatusNeed, CreateConfig. | abgeleitet |
| ModifyWaterIiInBluePvE(ref ActionSetting) | Settings of the action WaterIiInBluePvE: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifyWaterInBluePvE(ref ActionSetting) | Settings of the action WaterInBluePvE: sets ActionCheck. | abgeleitet |
| ModifyWaterInBluePvP(ref ActionSetting) | Settings of the action WaterInBluePvP: sets StatusNeed, CreateConfig. | abgeleitet |
| ModifyWeaponMotifPvE(ref ActionSetting) | Settings of the action WeaponMotifPvE: changes nothing. | abgeleitet |
| ModifyWingedMusePvE(ref ActionSetting) | Settings of the action WingedMusePvE: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifyWingedMusePvP(ref ActionSetting) | Settings of the action WingedMusePvP: sets StatusNeed, MPOverride, StatusProvide, CreateConfig. | abgeleitet |
| ModifyWingMotifPvE(ref ActionSetting) | Settings of the action WingMotifPvE: sets ActionCheck. | abgeleitet |
| ModifyWingMotifPvP(ref ActionSetting) | Settings of the action WingMotifPvP: sets StatusNeed, MPOverride, StatusProvide, CreateConfig, IsFriendly. | abgeleitet |
| MooglePortraitReady | True while the Moogle portrait is ready to use. | beschrieben |
| OtherMemberAttackedPvP | Whether an enemy has another living member in reach of Tempera Grassa as his target: two of its barriers take more than the one of Tempera Coat. | 1× bestätigt |
| Paint | Number of paint the player has. | 1× bestätigt |
| PaletteGauge | Returns the current value of the Palette Gauge, which Subtractive Palette spends. | beschrieben |
| PaletteWantedPvP | Whether Subtractive Palette is to be on: for a charge of Comet in Black, which has no cast time, unless that charge goes to the healing; without a charge while standing, as its other spells have a cast time. | 1× bestätigt |
| PolishingHammerPvEReady | = Service.GetAdjustedActionId(ActionID.HammerStampPvE) == ActionID.PolishingHammerPvE | abgeleitet |
| PomMotifPvEReady | = Service.GetAdjustedActionId(ActionID.CreatureMotifPvE) == ActionID.PomMotifPvE | abgeleitet |
| PomMusePvEReady | = Service.GetAdjustedActionId(ActionID.LivingMusePvE) == ActionID.PomMusePvE | abgeleitet |
| RetributionOfTheMadeenPvEReady | = Service.GetAdjustedActionId(ActionID.MogOfTheAgesPvE) == ActionID.RetributionOfTheMadeenPvE | abgeleitet |
| StarryMusePvEReady | = Service.GetAdjustedActionId(ActionID.ScenicMusePvE) == ActionID.StarryMusePvE | abgeleitet |
| StarrySkyMotifPvEReady | = Service.GetAdjustedActionId(ActionID.LandscapeMotifPvE) == ActionID.StarrySkyMotifPvE | abgeleitet |
| StoneIiInYellowPvEReady | = Service.GetAdjustedActionId(ActionID.BlizzardIiInCyanPvE) == ActionID.StoneIiInYellowPvE && HasSubtractivePalette | abgeleitet |
| StoneInYellowPvEReady | = Service.GetAdjustedActionId(ActionID.BlizzardInCyanPvE) == ActionID.StoneInYellowPvE && HasSubtractivePalette | abgeleitet |
| StrikingMusePvEReady | = Service.GetAdjustedActionId(ActionID.SteelMusePvE) == ActionID.StrikingMusePvE | abgeleitet |
| SubtractiveStacks | Holds the remaining amount of SubtractivePalette stacks | **verlässlich** |
| TemperaCoatEndsPvP | Whether Tempera Coat runs out within a GCD: Tempera Grassa then turns what is left of it into a new barrier. | 1× bestätigt |
| ThunderIiInMagentaPvEReady | = Service.GetAdjustedActionId(ActionID.BlizzardIiInCyanPvE) == ActionID.ThunderIiInMagentaPvE && HasSubtractivePalette | abgeleitet |
| ThunderInMagentaPvEReady | = Service.GetAdjustedActionId(ActionID.BlizzardInCyanPvE) == ActionID.ThunderInMagentaPvE && HasSubtractivePalette | abgeleitet |
| WaterIiInBluePvEReady | = Service.GetAdjustedActionId(ActionID.FireIiInRedPvE) == ActionID.WaterIiInBluePvE && !HasSubtractivePalette | abgeleitet |
| WaterInBluePvEReady | = Service.GetAdjustedActionId(ActionID.FireInRedPvE) == ActionID.WaterInBluePvE && !HasSubtractivePalette | abgeleitet |
| WeaponMotifDrawn | True while the weapon motif is drawn on the canvas. | beschrieben |
| WingedMusePvEReady | = Service.GetAdjustedActionId(ActionID.LivingMusePvE) == ActionID.WingedMusePvE | abgeleitet |
| WingMotifPvEReady | = Service.GetAdjustedActionId(ActionID.CreatureMotifPvE) == ActionID.WingMotifPvE | abgeleitet |
