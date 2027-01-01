# Rotations.Melee.Reaper.ReaperRotation

<!-- Written by function_docs.py; changes here are overwritten. -->

Ein Typ aus Rotations.Melee.Reaper.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

## ReaperRotation

Base class of all Reaper rotations: soul gauges, status and ready checks, and the settings of every PvE and PvP action of the job. (beschrieben)

[ReaperRotation.PvP.cs](../../RotationSolver/Rotations/Melee/Reaper/ReaperRotation.PvP.cs) · [ReaperRotation.Universal.cs](../../RotationSolver/Rotations/Melee/Reaper/ReaperRotation.Universal.cs) · [ReaperRotation.cs](../../RotationSolver/Rotations/Melee/Reaper/ReaperRotation.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AreaFiller() | Average potency per GCD of the Spinning Scythe combo, per target. | 1× bestätigt |
| BridgesToCommunio(out IAction?) | On the last stack of Enshrouded a moving player loses Communio and Perfectio to a reaping: Harvest Moon fills the GCD instead while Enshrouded outlasts one more (concept 25, "PvP: Jobs", A1501). | 1× bestätigt |
| CrossReapingPvEReady | = Service.GetAdjustedActionId(ActionID.GallowsPvE) == ActionID.CrossReapingPvE | abgeleitet |
| DisplayBaseStatus() | Draws the Reaper's debug lines: Enshroud time, soul gauges, status flags and which replaced actions are ready. | beschrieben |
| EnshroudedTiemRemaining | = JobGauge.EnshroudedTimeRemaining | abgeleitet |
| EnshroudPressed | = DataCenter.CurrentRotation is not ReaperRotation reaper \|\| Presses(reaper.EnshroudPvE) | abgeleitet |
| ExecutionersGallowsPvEReady | = Service.GetAdjustedActionId(ActionID.GallowsPvE) == ActionID.ExecutionersGallowsPvE | abgeleitet |
| ExecutionersGibbetPvEReady | = Service.GetAdjustedActionId(ActionID.GibbetPvE) == ActionID.ExecutionersGibbetPvE | abgeleitet |
| ExecutionersGuillotinePvEReady | = Service.GetAdjustedActionId(ActionID.GuillotinePvE) == ActionID.ExecutionersGuillotinePvE | abgeleitet |
| GrimReapingPvEReady | = Service.GetAdjustedActionId(ActionID.GuillotinePvE) == ActionID.GrimReapingPvE | abgeleitet |
| HarvestMoonPays(out IAction?) | Harvest Moon keeps its last charge for a target at its highest potency, or for a moment without anyone in melee reach. | 1× bestätigt |
| HarvestMoonPvEReady | = Service.GetAdjustedActionId(ActionID.SoulsowPvE) == ActionID.HarvestMoonPvE | abgeleitet |
| HarvestMoonRunsOver | Whether the 10 Soul of Harvest Moon would run over a gauge Blood Stalk or Gluttony spends. | beschrieben |
| HasArcaneCircle | = StatusHelper.PlayerHasStatus(true, StatusID.ArcaneCircle) | abgeleitet |
| HasBloodsownCircleOther | Grants Immortal Sacrifice to the reaper who applied this effect when duration expires | 1× bestätigt |
| HasBloodsownCircleSelf | Able to gain stacks of Immortal Sacrifice from party members under the effect of your Circle of Sacrifice | 1× bestätigt |
| HasDeathWarrantPvP | = StatusHelper.PlayerHasStatus(true, StatusID.DeathWarrant\_4308) | abgeleitet |
| HasEnhancedCrossReaping | = StatusHelper.PlayerHasStatus(true, StatusID.EnhancedCrossReaping) | abgeleitet |
| HasEnhancedGallows | = StatusHelper.PlayerHasStatus(true, StatusID.EnhancedGallows) | abgeleitet |
| HasEnhancedGibbet | = StatusHelper.PlayerHasStatus(true, StatusID.EnhancedGibbet) | abgeleitet |
| HasEnhancedVoidReaping | = StatusHelper.PlayerHasStatus(true, StatusID.EnhancedVoidReaping) | abgeleitet |
| HasEnshrouded | = StatusHelper.PlayerHasStatus(true, StatusID.Enshrouded) | abgeleitet |
| HasEnshroudedPvP | = StatusHelper.PlayerHasStatus(true, StatusID.Enshrouded\_2863) | abgeleitet |
| HasExecutioner | = StatusHelper.PlayerHasStatus(true, StatusID.Executioner) | abgeleitet |
| HasIdealHost | True while the player has Ideal Host, which lets Enshroud go without its Shroud cost; Enshroud with 50 Shroud is not covered. | beschrieben |
| HasImmortalSacrifice | Able to execute Plentiful Harvest | 1× bestätigt |
| HasImmortalSacrificePvP | PvP version of Immortal Sacrifice | 1× bestätigt |
| HasOblatio | = StatusHelper.PlayerHasStatus(true, StatusID.Oblatio) | abgeleitet |
| HasPerfectioParata | = StatusHelper.PlayerHasStatus(true, StatusID.PerfectioParata) | abgeleitet |
| HasSoulReaver | = StatusHelper.PlayerHasStatus(true, StatusID.SoulReaver) | abgeleitet |
| HasSoulsow | = StatusHelper.PlayerHasStatus(true, StatusID.Soulsow) | abgeleitet |
| HoldsLimitBreakPvP | Tenebrae Lemurum opens the job's densest damage: with Death Warrant back within its own duration, waiting for it covers more than the seconds cost (concept 25, "PvP: Jobs", A1501). | 1× bestätigt |
| LemureShroud | = JobGauge.LemureShroud | abgeleitet |
| LemuresScythePvEReady | = Service.GetAdjustedActionId(ActionID.GrimSwathePvE) == ActionID.LemuresScythePvE | abgeleitet |
| LemuresSlicePvEReady | = Service.GetAdjustedActionId(ActionID.BloodStalkPvE) == ActionID.LemuresSlicePvE | abgeleitet |
| MedicineType | = MedicineType.Strength | abgeleitet |
| ModifyArcaneCirclePvE(ref ActionSetting) | Settings of the action ArcaneCirclePvE: sets StatusProvide, StatusFromSelf, TargetType, CreateConfig. | abgeleitet |
| ModifyArcaneCrestPvE(ref ActionSetting) | Settings of the action ArcaneCrestPvE: sets StatusProvide, IsFriendly. | abgeleitet |
| ModifyArcaneCrestPvP(ref ActionSetting) | Settings of the action ArcaneCrestPvP: sets IsFriendly. | abgeleitet |
| ModifyBloodStalkPvE(ref ActionSetting) | Settings of the action BloodStalkPvE: sets StatusProvide, ActionCheck. | abgeleitet |
| ModifyCommunioPvE(ref ActionSetting) | Settings of the action CommunioPvE: sets StatusProvide, ActionCheck. | abgeleitet |
| ModifyCommunioPvP(ref ActionSetting) | Settings of the action CommunioPvP: sets StatusNeed, CreateConfig. | abgeleitet |
| ModifyCrossReapingPvE(ref ActionSetting) | Settings of the action CrossReapingPvE: sets ActionCheck. | abgeleitet |
| ModifyCrossReapingPvP(ref ActionSetting) | Settings of the action CrossReapingPvP: sets StatusNeed, ActionCheck. | abgeleitet |
| ModifyDeathWarrantPvP(ref ActionSetting) | Settings of the action DeathWarrantPvP: sets StatusProvide. | abgeleitet |
| ModifyEnshroudPvE(ref ActionSetting) | Settings of the action EnshroudPvE: sets ActionCheck, UnlockedByQuestID. | abgeleitet |
| ModifyExecutionersGallowsPvE(ref ActionSetting) | Settings of the action ExecutionersGallowsPvE: sets ActionCheck. | abgeleitet |
| ModifyExecutionersGibbetPvE(ref ActionSetting) | Settings of the action ExecutionersGibbetPvE: sets ActionCheck. | abgeleitet |
| ModifyExecutionersGuillotinePvE(ref ActionSetting) | Settings of the action ExecutionersGuillotinePvE: sets ActionCheck. | abgeleitet |
| ModifyExecutionersGuillotinePvP(ref ActionSetting) | Settings of the action ExecutionersGuillotinePvP: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifyFateSealedPvP(ref ActionSetting) | Settings of the action FateSealedPvP: sets IgnoreGuard, StatusNeed. | abgeleitet |
| ModifyGallowsPvE(ref ActionSetting) | Settings of the action GallowsPvE: sets ActionCheck. | abgeleitet |
| ModifyGibbetPvE(ref ActionSetting) | Settings of the action GibbetPvE: sets ActionCheck. | abgeleitet |
| ModifyGluttonyPvE(ref ActionSetting) | Settings of the action GluttonyPvE: sets StatusProvide, ActionCheck. | abgeleitet |
| ModifyGrimReapingPvE(ref ActionSetting) | Settings of the action GrimReapingPvE: sets ActionCheck. | abgeleitet |
| ModifyGrimSwathePvE(ref ActionSetting) | Settings of the action GrimSwathePvE: sets StatusProvide, ActionCheck. | abgeleitet |
| ModifyGrimSwathePvP(ref ActionSetting) | Settings of the action GrimSwathePvP: sets CreateConfig. | abgeleitet |
| ModifyGuillotinePvE(ref ActionSetting) | Settings of the action GuillotinePvE: sets ActionCheck. | abgeleitet |
| ModifyHarpePvE(ref ActionSetting) | Settings of the action HarpePvE: sets SpecialType. | abgeleitet |
| ModifyHarvestMoonPvE(ref ActionSetting) | Settings of the action HarvestMoonPvE: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifyHarvestMoonPvP(ref ActionSetting) | Settings of the action HarvestMoonPvP: sets CreateConfig. | abgeleitet |
| ModifyHellsEgressPvE(ref ActionSetting) | Settings of the action HellsEgressPvE: sets StatusProvide, IsFriendly, SpecialType, BackstepDistance. | abgeleitet |
| ModifyHellsIngressPvE(ref ActionSetting) | Settings of the action HellsIngressPvE: sets StatusProvide, IsFriendly, SpecialType, BackstepDistance. | abgeleitet |
| ModifyHellsIngressPvP(ref ActionSetting) | Settings of the action HellsIngressPvP: sets SpecialType, IsFriendly, BackstepDistance. | abgeleitet |
| ModifyInfernalSlicePvE(ref ActionSetting) | Settings of the action InfernalSlicePvE: sets ActionCheck. | abgeleitet |
| ModifyInfernalSlicePvP(ref ActionSetting) | Settings of the action InfernalSlicePvP: sets MPOverride. | abgeleitet |
| ModifyLemuresScythePvE(ref ActionSetting) | Settings of the action LemuresScythePvE: sets ActionCheck. | abgeleitet |
| ModifyLemuresSlicePvE(ref ActionSetting) | Settings of the action LemuresSlicePvE: sets ActionCheck. | abgeleitet |
| ModifyLemuresSlicePvP(ref ActionSetting) | Settings of the action LemuresSlicePvP: sets ActionCheck, StatusNeed, CreateConfig. | abgeleitet |
| ModifyNightmareScythePvE(ref ActionSetting) | Settings of the action NightmareScythePvE: sets ActionCheck. | abgeleitet |
| ModifyPerfectioPvE(ref ActionSetting) | Settings of the action PerfectioPvE: sets ActionCheck. | abgeleitet |
| ModifyPerfectioPvP(ref ActionSetting) | Settings of the action PerfectioPvP: sets StatusNeed, IsFriendly, TargetType, IgnoreGuard, CreateConfig. | abgeleitet |
| ModifyPlentifulHarvestPvE(ref ActionSetting) | Settings of the action PlentifulHarvestPvE: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifyPlentifulHarvestPvP(ref ActionSetting) | Settings of the action PlentifulHarvestPvP: sets CreateConfig. | abgeleitet |
| ModifyRegressPvE(ref ActionSetting) | Settings of the action RegressPvE: sets ActionCheck, SpecialType, ObjectBasedMovementObjectOID, IsFriendly. | abgeleitet |
| ModifyRegressPvP(ref ActionSetting) | Settings of the action RegressPvP: sets ActionCheck, SpecialType, ObjectBasedMovementObjectOID, IsFriendly, CreateConfig. | abgeleitet |
| ModifySacrificiumPvE(ref ActionSetting) | Settings of the action SacrificiumPvE: sets ActionCheck. | abgeleitet |
| ModifyShadowOfDeathPvE(ref ActionSetting) | Settings of the action ShadowOfDeathPvE: sets TargetStatusProvide, Dot, ActionCheck, CreateConfig. | abgeleitet |
| ModifySlicePvE(ref ActionSetting) | Settings of the action SlicePvE: sets ActionCheck. | abgeleitet |
| ModifySlicePvP(ref ActionSetting) | Settings of the action SlicePvP: sets MPOverride. | abgeleitet |
| ModifySoulScythePvE(ref ActionSetting) | Settings of the action SoulScythePvE: sets ActionCheck. | abgeleitet |
| ModifySoulSlicePvE(ref ActionSetting) | Settings of the action SoulSlicePvE: sets ActionCheck. | abgeleitet |
| ModifySoulsowPvE(ref ActionSetting) | Settings of the action SoulsowPvE: sets StatusProvide, ActionCheck, IsFriendly. | abgeleitet |
| ModifySpinningScythePvE(ref ActionSetting) | Settings of the action SpinningScythePvE: sets ActionCheck. | abgeleitet |
| ModifyTenebraeLemurumPvP(ref ActionSetting) | Settings of the action TenebraeLemurumPvP: sets CreateConfig. | abgeleitet |
| ModifyUnveiledGallowsPvE(ref ActionSetting) | Settings of the action UnveiledGallowsPvE: sets ActionCheck. | abgeleitet |
| ModifyUnveiledGibbetPvE(ref ActionSetting) | Settings of the action UnveiledGibbetPvE: sets ActionCheck. | abgeleitet |
| ModifyVoidReapingPvE(ref ActionSetting) | Settings of the action VoidReapingPvE: sets ActionCheck. | abgeleitet |
| ModifyVoidReapingPvP(ref ActionSetting) | Settings of the action VoidReapingPvP: sets StatusNeed, ActionCheck. | abgeleitet |
| ModifyWaxingSlicePvE(ref ActionSetting) | Settings of the action WaxingSlicePvE: sets ActionCheck. | abgeleitet |
| ModifyWaxingSlicePvP(ref ActionSetting) | Settings of the action WaxingSlicePvP: sets MPOverride. | abgeleitet |
| ModifyWhorlOfDeathPvE(ref ActionSetting) | Settings of the action WhorlOfDeathPvE: sets ActionCheck, TargetStatusProvide, Dot, CreateConfig. | abgeleitet |
| NotInActiveCombo | = !HasSoulReaver && !HasEnshrouded && !HasExecutioner | abgeleitet |
| PerfectioPvEReady | = Service.GetAdjustedActionId(ActionID.CommunioPvE) == ActionID.PerfectioPvE | abgeleitet |
| PerfectioRunsOut | Perfectio waits for a target its text defeats, but not past its own time: its area damage would be lost with it. | 1× bestätigt |
| PlentifulHarvestPays(out IAction?) | Plentiful Harvest on the target that carries the player's Death Warrant, which deals a share of it again; else on any, unless the next Death Warrant is worth the wait: the share it adds to one target against the part of a use lost on every … | 1× bestätigt |
| RegressPvEEgressReady | = Service.GetAdjustedActionId(ActionID.HellsEgressPvE) == ActionID.RegressPvE | abgeleitet |
| RegressPvEIngressReady | = Service.GetAdjustedActionId(ActionID.HellsIngressPvE) == ActionID.RegressPvE | abgeleitet |
| SacrificiumPvEReady | = Service.GetAdjustedActionId(ActionID.GluttonyPvE) == ActionID.SacrificiumPvE | abgeleitet |
| Shroud | = JobGauge.Shroud | abgeleitet |
| ShroudRunsOver | Whether 10 more Shroud would run over a gauge Enshroud spends. | beschrieben |
| SingleTargetFiller() | Average potency per GCD of the Slice combo at the current level, for Death's Design break-even checks. | 1× bestätigt |
| Soul | = JobGauge.Soul | abgeleitet |
| SoulIsSpent | = DataCenter.CurrentRotation is not ReaperRotation reaper \|\| Presses(reaper.BloodStalkPvE) \|\| Presses(reaper.GluttonyPvE) | abgeleitet |
| SoulSliceRunsOver | Whether the 50 Soul of Soul Slice and Soul Scythe would run over a gauge Blood Stalk or Gluttony spends. | beschrieben |
| SoulsowFitsThePause | Whether Soulsow's cast fits a pause in the fight: in combat with no hostile in reach ( CustomRotation.InCombatPause), and, where BossModReborn predicts the end of the downtime, done before it. | 1× bestätigt |
| UnveiledGallowsPvEReady | = Service.GetAdjustedActionId(ActionID.BloodStalkPvE) == ActionID.UnveiledGallowsPvE | abgeleitet |
| UnveiledGibbetPvEReady | = Service.GetAdjustedActionId(ActionID.BloodStalkPvE) == ActionID.UnveiledGibbetPvE | abgeleitet |
| VoidReapingPvEReady | = Service.GetAdjustedActionId(ActionID.GibbetPvE) == ActionID.VoidReapingPvE | abgeleitet |
| VoidShroud | = JobGauge.VoidShroud | abgeleitet |
| WaitsForDeathWarrant() | Returns whether Plentiful Harvest should wait for the next Death Warrant: its added damage share outweighs the use time lost on all targets struck. False when Death Warrant is on the target already, disabled or states no share. | beschrieben |
| WillDeathWarrantPvPEnd | = StatusHelper.PlayerWillStatusEndGCD(1, 0, true, StatusID.DeathWarrant\_4308) | abgeleitet |
