# Rotations.Ranged.Machinist.ChurinMCH

<!-- Written by function_docs.py; changes here are overwritten. -->

Ein Typ aus Rotations.Ranged.Machinist.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

## ChurinMCH

Rotation "Churin MCH", a MachinistRotation. (abgeleitet)

[ChurinMCH.cs](../../RotationSolver/Rotations/Ranged/Machinist/ChurinMCH.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AreToolsComingOffCooldown() | True when Air Anchor or Chain Saw is ready or back within 8 seconds, Drill at one charge regains its second in that time, or Excavator can be used, so Hypercharge waits. | beschrieben |
| AttackAbility(IAction, out IAction?) | As CustomRotation.AttackAbility: The ability that attacks an enemy. Asks in this order, each under conditions of its own: TryUseReassemble(), TryUsePingPong(), TryUseBarrelStabilizer(), base.AttackAbility(). | Auszug |
| BurstSoon | = WildfirePvE.Cooldown.IsCoolingDown && WildfirePvE.Cooldown.WillHaveOneCharge(40) | abgeleitet |
| CanDoubleHypercharge | = HasHypercharged && Heat \>= 50 | abgeleitet |
| CountDownAction(float) | Prepares the pull: Reassemble in the last 5 seconds and Air Anchor at the pull, with a potion first if its condition holds. Resets the Queen tracking. | beschrieben |
| EmergencyAbility(IAction, out IAction?) | As CustomRotation.EmergencyAbility: Determines if an emergency ability can be used. | Auszug |
| FirstPotionTiming | First custom potion time in seconds of combat; 0 means the opener potion. Setting it rebuilds the timing list of the potion manager, which only the Custom strategy reads. | beschrieben |
| GeneralGCD(out IAction?) | As CustomRotation.GeneralGCD: Attempts to use the General GCD action. | Auszug |
| InFiller | = !AreToolsComingOffCooldown() && !BurstSoon && WildfirePvE.Cooldown.IsCoolingDown && WildfirePvE.Cooldown.ElapsedAfter(30) | abgeleitet |
| InOddMinuteWindow | = !InTwoMinuteWindow && AirAnchorPvE.Cooldown.IsCoolingDown && AirAnchorPvE.Cooldown.WillHaveOneChargeGCD(1) | abgeleitet |
| InTwoMinuteWindow | True shortly before the two-minute burst: Wildfire on cooldown and back within 5 GCDs, Air Anchor on cooldown and back within 1. False when either is ready. Used as a potion condition. | beschrieben |
| IsBurstWindow() | True when Hypercharge belongs to the burst: right after Full Metal Field or Wildfire, while Wildfire runs, for the second Hypercharge after Blazing Shot, or with high heat and the free Hypercharge up after the tools. | beschrieben |
| IsHeatOvercapRisk() | = Heat \>= 95 | abgeleitet |
| IsMedicated | = StatusHelper.PlayerHasStatus(true, StatusID.Medicated) \|\| !StatusHelper.PlayerWillStatusEnd(0, true, StatusID.Medicated) | abgeleitet |
| IsOptimalHeatThreshold() | True with 50 or more heat in the first minute of the fight or in the filler phase; false when Wildfire returns within 40 seconds, so heat is saved for it. | beschrieben |
| IsWildfireTargetAllowed() | = !WildfireBoss \|\| (WildfirePvE.Target.Target?.IsBossFromIcon() ?? false) | abgeleitet |
| OnTerritoryChanged() | Resets the Queen tracking on a zone change. | beschrieben |
| OpenerPotionTime | Seconds before the pull for the opener potion, kept in the potion manager. It has no effect in a normal countdown, because the potion condition requires Air Anchor to be on cooldown. | beschrieben |
| PotionUsageEnabled | { get =\> \_churinPotions.Enabled; set =\> \_churinPotions.Enabled = value; } | abgeleitet |
| PotionUsagePresets | { get =\> \_churinPotions.Strategy; set =\> \_churinPotions.Strategy = value; } | abgeleitet |
| RecastTime | = ActionManager.GetAdjustedRecastTime(ActionType.Action, (uint)ActionID.HeatedCleanShotPvE, false) / 1000.00 | abgeleitet |
| ResetQueenTracking() | Puts the Queen battery plan back to its first step and clears the fallback limits; a robot already out does not count as a new summon. | beschrieben |
| SecondPotionTiming | Second custom potion time in seconds of combat; 0 is treated as an opener potion. Setting it rebuilds the timing list of the potion manager, which only the Custom strategy reads. | beschrieben |
| SetActToNull(out IAction?) | Sets the action to null and returns false, as the common ending of the TryUse methods. | beschrieben |
| ShouldUseHypercharge() | True when Hypercharge is wanted: no tool returns soon, and a burst window is open, the heat threshold for this phase is met or heat is about to cap. The action itself is not checked. | beschrieben |
| ThirdPotionTiming | Third custom potion time in seconds of combat; 0 is treated as an opener potion. Setting it rebuilds the timing list of the potion manager, which only the Custom strategy reads. | beschrieben |
| TryUseAirAnchor(out IAction?) | Uses Air Anchor once it is learned with its trait, before that Hot Shot. Adds no condition of its own on Battery or burst. | beschrieben |
| TryUseAOEGCDs(out IAction?) | Gives the pack GCD outside Overheated: Bioblaster, spending its last charge too, while moving only if that option is on, then Spread Shot. How many enemies they need is decided by the actions' own checks. | beschrieben |
| TryUseBarrelStabilizer(out IAction?) | = BarrelStabilizerPvE.CanUse(out act) \|\| SetActToNull(out act) | abgeleitet |
| TryUseChainSaw(out IAction?) | Uses Chain Saw whenever its own check allows; no condition on Battery, burst or a waiting Excavator is added. | beschrieben |
| TryUseCheckmate(out IAction?) | Uses Checkmate only at full charges, when nothing of it is recharging, to keep it from overcapping. Spending below that is left to TryUsePingPong. | beschrieben |
| TryUseCombo(out IAction?) | Saves a combo about to lapse: outside Overheated, with one to two GCDs left on the combo timer, it uses Clean Shot after Slug Shot or Slug Shot after Split Shot. The ordinary combo is left to TryUseFillerGCD. | beschrieben |
| TryUseDoubleCheck(out IAction?) | Uses Double Check only at full charges, when nothing of it is recharging, to keep it from overcapping. Spending below that is left to TryUsePingPong. | beschrieben |
| TryUseDrill(out IAction?) | Decides whether a Drill charge goes. | beschrieben |
| TryUseExcavator(out IAction?) | Uses Excavator at once when Wildfire is ready within a GCD. | beschrieben |
| TryUseFillerGCD(out IAction?) | Gives the single-target combo outside Overheated, the latest step first: Heated Clean Shot, Heated Slug Shot, Heated Split Shot, then the base rotation's GCD. | beschrieben |
| TryUseFullMetalField(out IAction?) | Uses Full Metal Field as the last tool before Wildfire: Air Anchor and Chain Saw on cooldown, Drill below 2 charges and no Excavator waiting, and Wildfire ready, back within a GCD or the last ability used. False otherwise. | beschrieben |
| TryUseHypercharge(out IAction?) | Core hypercharge decision logic | 1× bestätigt |
| TryUseOverheatedGCD(out IAction?) | Gives the GCD while Overheated with a charge left: Auto Crossbow when its own check finds enough enemies, else Heat Blast. False outside Overheated. | beschrieben |
| TryUsePingPong(out IAction?) | Spends the two charge abilities evenly: Checkmate, then Double Check at full charges, else Ricochet or Gauss Round, whichever has recharged longer, Ricochet on a tie and Gauss Round alone before Ricochet is learned. | beschrieben |
| TryUseQueen(out IAction?) | Decides when the Rook Autoturret or Automaton Queen goes, in combat with none out: at 60 Battery right after Excavator in the first 15 s, then when the last summon and the present Battery match the current step of the planned sequence. | beschrieben |
| TryUseReassemble(IAction, out IAction?) | Puts Reassemble on a strong tool: Excavator, also right after Chain Saw, Drill when a second Reassemble charge is near or after the last Heat Blast under a potion, and Air Anchor before Chain Saw is learned. | beschrieben |
| TryUseTools(out IAction?) | Picks the strong single-target tool outside Overheated: Air Anchor (Hot Shot before it), Drill, Chain Saw, then Excavator, each with its own conditions. | beschrieben |
| TryUseWildfire(out IAction?) | Decides when Wildfire goes, on a boss only if that option is on. | beschrieben |
| UpdateCustomTimings() | \_churinPotions.CustomTimings = new Potions.CustomTimingsData { Timings = \[FirstPotionTiming, SecondPotionTiming, ThirdPotionTiming\] }; | abgeleitet |
| UpdateQueenStep() | Advances the planned Queen step by one each time the robot appears. Must run every frame in combat before UpdateQueenStepPair. | beschrieben |
| UpdateQueenStepPair() | Compares the last summon's battery and the current battery with the planned Queen step and sets \_foundQueenStepPair on an exact match. After a 50-battery summon it also sets the battery limits of the fallback. | beschrieben |
