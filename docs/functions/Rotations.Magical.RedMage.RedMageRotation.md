# Rotations.Magical.RedMage.RedMageRotation

<!-- Written by function_docs.py; changes here are overwritten. -->

Ein Typ aus Rotations.Magical.RedMage.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

## RedMageRotation

Base of the Red Mage rotations: exposes both mana gauges, mana stacks and own statuses, names Verraise as the resurrection, works out the mana wanted for the melee combo, and sets the use conditions of the Red Mage actions. (beschrieben)

[RedMageRotation.Mana.cs](../../RotationSolver/Rotations/Magical/RedMage/RedMageRotation.Mana.cs) · [RedMageRotation.PvP.cs](../../RotationSolver/Rotations/Magical/RedMage/RedMageRotation.PvP.cs) · [RedMageRotation.cs](../../RotationSolver/Rotations/Magical/RedMage/RedMageRotation.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| BlackMana | = JobGauge.BlackMana | abgeleitet |
| BlackWhiteEqual | = WhiteMana == BlackMana | abgeleitet |
| CanGrandImpact | = StatusHelper.PlayerHasStatus(true, StatusID.GrandImpactReady) | abgeleitet |
| CanInstantCast | = HasSwift | abgeleitet |
| CanMagickedSwordplay | = StatusHelper.PlayerHasStatus(true, StatusID.MagickedSwordplay) | abgeleitet |
| CanPrefulgence | = StatusHelper.PlayerHasStatus(true, StatusID.PrefulgenceReady) | abgeleitet |
| CanUseFlare | = MoreBlackMana && JobGauge.BlackMana - JobGauge.WhiteMana \< 18 | abgeleitet |
| CanUseHoly | = MoreWhiteMana && JobGauge.WhiteMana - JobGauge.BlackMana \< 18 | abgeleitet |
| CanVerBoth | = CanVerStone && CanVerFire | abgeleitet |
| CanVerEither | = CanVerFire \|\| CanVerStone | abgeleitet |
| CanVerFire | = StatusHelper.PlayerHasStatus(true, StatusID.VerfireReady) | abgeleitet |
| CanVerStone | = StatusHelper.PlayerHasStatus(true, StatusID.VerstoneReady) | abgeleitet |
| DisplayBaseStatus() | Draws both mana gauges, mana stacks, Embolden's cooldown and the mana thresholds of the melee combo as ImGui text. | beschrieben |
| EnoughManaComboNoPooling | True while Magicked Swordplay is up or both gauges reach ManaNeededNoPooling, one threshold for both colours: the cost of the combo, more while Embolden is still to come. | beschrieben |
| EnoughManaComboPooling | Enough mana for starting melee, respecting asymmetric pooling. | 1× bestätigt |
| HasAccelerate | = StatusHelper.PlayerHasStatus(true, StatusID.Acceleration) | abgeleitet |
| HasDualcast | = StatusHelper.PlayerHasStatus(true, StatusID.Dualcast) | abgeleitet |
| HasEmbolden | = StatusHelper.PlayerHasStatus(true, StatusID.Embolden) | abgeleitet |
| HasEmbolden2 | = StatusHelper.PlayerHasStatus(true, StatusID.Embolden\_1297) | abgeleitet |
| HasEnoughManaFor1Combo | = BlackMana \>= 20 && WhiteMana \>= 20 | abgeleitet |
| HasEnoughManaFor23Combo | = BlackMana \>= 15 && WhiteMana \>= 15 | abgeleitet |
| HasEnoughManaFor4Combo | = BlackMana \>= 5 && WhiteMana \>= 5 | abgeleitet |
| HasManafication | = StatusHelper.PlayerHasStatus(true, StatusID.Manafication) | abgeleitet |
| HasThornedFlourish | = StatusHelper.PlayerHasStatus(true, StatusID.ThornedFlourish) | abgeleitet |
| IsInMeleeCombo | True when the last combo action still has a follow-up at this level: Zwerchhau and Redoublement also need the mana or Magicked Swordplay, then Verholy or Verflare, Scorch and Resolution. | beschrieben |
| ManaHeldForEmbolden(int) | The mana the combo waits for before Embolden (concept 01, "Mana vor Embolden", A1478): it goes once both gauges would run over until Embolden returns, at its cost at the earliest. | 1× bestätigt |
| ManaNeeded() | Backward-compatible aggregate for callers that still use a single threshold. Returns the max of both per-color needs to remain conservative. | 1× bestätigt |
| ManaNeededBlack() | Black mana counterpart for asymmetric pooling. | **verlässlich** |
| ManaNeededNoPooling() | Returns the mana per color from which the melee combo goes: its cost at the current level, or more while Embolden is still to come, up to the point where both gauges would overflow before it returns. | beschrieben |
| ManaNeededWhite() | Returns the white mana asked for before the melee combo: 20 before Zwerchhau, 35 before Redoublement, 50 before Embolden. | beschrieben |
| ManaStacks | = JobGauge.ManaStacks | abgeleitet |
| ManaStacksMaxed | = JobGauge.ManaStacks == 3 | abgeleitet |
| MedicineType | = MedicineType.Intelligence | abgeleitet |
| ModifyAccelerationPvE(ref ActionSetting) | Settings of the action AccelerationPvE: sets StatusProvide. | abgeleitet |
| ModifyContreSixtePvE(ref ActionSetting) | Settings of the action ContreSixtePvE: sets CreateConfig. | abgeleitet |
| ModifyCorpsacorpsPvE(ref ActionSetting) | Settings of the action CorpsacorpsPvE: sets SpecialType, IsFriendly, TargetType. | abgeleitet |
| ModifyCorpsacorpsPvP(ref ActionSetting) | Settings of the action CorpsacorpsPvP: sets TargetStatusProvide, SpecialType, CanTarget. | abgeleitet |
| ModifyDisplacementPvE(ref ActionSetting) | Settings of the action DisplacementPvE: sets SpecialType, BackstepDistance. | abgeleitet |
| ModifyDisplacementPvP(ref ActionSetting) | Settings of the action DisplacementPvP: sets StatusProvide, SpecialType, BackstepDistance. | abgeleitet |
| ModifyEmboldenPvE(ref ActionSetting) | Settings of the action EmboldenPvE: sets StatusProvide, StatusFromSelf, TargetType, CreateConfig. | abgeleitet |
| ModifyEmboldenPvP(ref ActionSetting) | Settings of the action EmboldenPvP: sets StatusProvide, CreateConfig. | abgeleitet |
| ModifyEnchantedMoulinetDeuxPvE(ref ActionSetting) | Settings of the action EnchantedMoulinetDeuxPvE: sets ActionCheck, ComboIds, CreateConfig. | abgeleitet |
| ModifyEnchantedMoulinetPvE(ref ActionSetting) | Settings of the action EnchantedMoulinetPvE: sets ActionCheck. | abgeleitet |
| ModifyEnchantedMoulinetTroisPvE(ref ActionSetting) | Settings of the action EnchantedMoulinetTroisPvE: sets ActionCheck, ComboIds, CreateConfig. | abgeleitet |
| ModifyEnchantedRedoublementPvE(ref ActionSetting) | Settings of the action EnchantedRedoublementPvE: sets ActionCheck, ComboIds. | abgeleitet |
| ModifyEnchantedRedoublementPvE\_45962(ref ActionSetting) | Settings of the action EnchantedRedoublementPvE\_45962: sets ActionCheck, ComboIds, CreateConfig. | abgeleitet |
| ModifyEnchantedRedoublementPvP(ref ActionSetting) | Settings of the action EnchantedRedoublementPvP: sets ActionCheck, IgnoreGuard. | abgeleitet |
| ModifyEnchantedReprisePvE(ref ActionSetting) | Settings of the action EnchantedReprisePvE: sets ActionCheck. | abgeleitet |
| ModifyEnchantedRipostePvE(ref ActionSetting) | Settings of the action EnchantedRipostePvE: sets ActionCheck. | abgeleitet |
| ModifyEnchantedRipostePvE\_45960(ref ActionSetting) | Settings of the action EnchantedRipostePvE\_45960: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifyEnchantedRipostePvP(ref ActionSetting) | Settings of the action EnchantedRipostePvP: sets ActionCheck, StatusProvide, IgnoreGuard. | abgeleitet |
| ModifyEnchantedZwerchhauPvE(ref ActionSetting) | Settings of the action EnchantedZwerchhauPvE: sets ActionCheck, ComboIds. | abgeleitet |
| ModifyEnchantedZwerchhauPvE\_45961(ref ActionSetting) | Settings of the action EnchantedZwerchhauPvE\_45961: sets ActionCheck, ComboIds, CreateConfig. | abgeleitet |
| ModifyEnchantedZwerchhauPvP(ref ActionSetting) | Settings of the action EnchantedZwerchhauPvP: sets ActionCheck, IgnoreGuard. | abgeleitet |
| ModifyEngagementPvE(ref ActionSetting) | Settings of the action EngagementPvE: changes nothing. | abgeleitet |
| ModifyFlechePvE(ref ActionSetting) | Settings of the action FlechePvE: changes nothing. | abgeleitet |
| ModifyFortePvP(ref ActionSetting) | Settings of the action FortePvP: sets StatusProvide. | abgeleitet |
| ModifyGrandImpactPvE(ref ActionSetting) | Settings of the action GrandImpactPvE: sets StatusNeed, CreateConfig. | abgeleitet |
| ModifyGrandImpactPvP(ref ActionSetting) | Settings of the action GrandImpactPvP: sets StatusNeed, MPOverride, CreateConfig. | abgeleitet |
| ModifyImpactPvE(ref ActionSetting) | Settings of the action ImpactPvE: sets CreateConfig. | abgeleitet |
| ModifyJoltIiiPvE(ref ActionSetting) | Settings of the action JoltIiiPvE: sets ActionCheck. | abgeleitet |
| ModifyJoltIiiPvP(ref ActionSetting) | Settings of the action JoltIiiPvP: sets StatusProvide, CreateConfig. | abgeleitet |
| ModifyJoltIiPvE(ref ActionSetting) | Settings of the action JoltIiPvE: sets ActionCheck. | abgeleitet |
| ModifyJoltPvE(ref ActionSetting) | Settings of the action JoltPvE: sets StatusProvide, ActionCheck. | abgeleitet |
| ModifyMagickBarrierPvE(ref ActionSetting) | Settings of the action MagickBarrierPvE: sets CreateConfig. | abgeleitet |
| ModifyManaficationPvE(ref ActionSetting) | Settings of the action ManaficationPvE: sets ActionCheck, CreateConfig, UnlockedByQuestID, IsFriendly. | abgeleitet |
| ModifyMoulinetPvE(ref ActionSetting) | Settings of the action MoulinetPvE: sets CreateConfig. | abgeleitet |
| ModifyPrefulgencePvE(ref ActionSetting) | Settings of the action PrefulgencePvE: sets StatusNeed, CreateConfig. | abgeleitet |
| ModifyPrefulgencePvP(ref ActionSetting) | Settings of the action PrefulgencePvP: sets StatusNeed, MPOverride, CreateConfig. | abgeleitet |
| ModifyRedoublementPvE(ref ActionSetting) | Settings of the action RedoublementPvE: sets ComboIds. | abgeleitet |
| ModifyReprisePvE(ref ActionSetting) | Settings of the action ReprisePvE: changes nothing. | abgeleitet |
| ModifyResolutionPvE(ref ActionSetting) | Settings of the action ResolutionPvE: sets ComboIds, CreateConfig. | abgeleitet |
| ModifyResolutionPvP(ref ActionSetting) | Settings of the action ResolutionPvP: sets TargetStatusProvide, CreateConfig. | abgeleitet |
| ModifyRipostePvE(ref ActionSetting) | Settings of the action RipostePvE: changes nothing. | abgeleitet |
| ModifyScatterPvE(ref ActionSetting) | Settings of the action ScatterPvE: sets CreateConfig. | abgeleitet |
| ModifyScorchPvE(ref ActionSetting) | Settings of the action ScorchPvE: sets ComboIds, CreateConfig. | abgeleitet |
| ModifyScorchPvP(ref ActionSetting) | Settings of the action ScorchPvP: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifySouthernCrossPvP(ref ActionSetting) | Sets Southern Cross to aim at enemies: the sheet also allows a member as its target, which made it look for members only. On a member it goes by CustomRotation.SouthernCross. | beschrieben |
| ModifyVeraeroIiiPvE(ref ActionSetting) | Settings of the action VeraeroIiiPvE: sets StatusProvide. | abgeleitet |
| ModifyVeraeroIiPvE(ref ActionSetting) | Settings of the action VeraeroIiPvE: changes nothing. | abgeleitet |
| ModifyVeraeroPvE(ref ActionSetting) | Settings of the action VeraeroPvE: sets StatusProvide. | abgeleitet |
| ModifyVercurePvE(ref ActionSetting) | Settings of the action VercurePvE: sets StatusProvide, GCDSingleHeal. | abgeleitet |
| ModifyVerfirePvE(ref ActionSetting) | Settings of the action VerfirePvE: sets StatusNeed. | abgeleitet |
| ModifyVerflarePvE(ref ActionSetting) | Settings of the action VerflarePvE: sets ActionCheck, ComboIds, CreateConfig. | abgeleitet |
| ModifyVerholyPvE(ref ActionSetting) | Settings of the action VerholyPvE: sets UnlockedByQuestID, ActionCheck, ComboIds, CreateConfig. | abgeleitet |
| ModifyVerraisePvE(ref ActionSetting) | Settings of the action VerraisePvE: sets StatusNeed, ActionCheck. | abgeleitet |
| ModifyVerstonePvE(ref ActionSetting) | Settings of the action VerstonePvE: sets StatusNeed. | abgeleitet |
| ModifyVerthunderIiiPvE(ref ActionSetting) | Settings of the action VerthunderIiiPvE: sets StatusProvide. | abgeleitet |
| ModifyVerthunderIiPvE(ref ActionSetting) | Settings of the action VerthunderIiPvE: changes nothing. | abgeleitet |
| ModifyVerthunderPvE(ref ActionSetting) | Settings of the action VerthunderPvE: sets StatusProvide. | abgeleitet |
| ModifyViceOfThornsPvE(ref ActionSetting) | Settings of the action ViceOfThornsPvE: sets StatusNeed, CreateConfig. | abgeleitet |
| ModifyViceOfThornsPvP(ref ActionSetting) | Settings of the action ViceOfThornsPvP: sets StatusNeed, MPOverride, CreateConfig. | abgeleitet |
| ModifyZwerchhauPvE(ref ActionSetting) | Settings of the action ZwerchhauPvE: sets ComboIds. | abgeleitet |
| MoreBlackMana | = BlackMana \>= WhiteMana | abgeleitet |
| MoreWhiteMana | Is WhiteMana larger than BlackMana | 1× bestätigt |
| Raise | = VerraisePvE | abgeleitet |
| VerEndsFirst | Names which proc runs out first, "VerStone" or "VerFire", or "Equal" for the same time left; null unless both are up. | beschrieben |
| VerFireTime | Time left on VerFire. | 1× bestätigt |
| VerStoneTime | Time left on VerStone. | 1× bestätigt |
| WhiteMana | = JobGauge.WhiteMana | abgeleitet |
