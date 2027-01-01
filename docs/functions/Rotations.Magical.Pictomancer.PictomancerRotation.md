# Rotations.Magical.Pictomancer.PictomancerRotation

<!-- Written by function_docs.py; changes here are overwritten. -->

Ein Typ aus Rotations.Magical.Pictomancer.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

## PictomancerRotation

Base of the Pictomancer rotations: exposes paint, palette, canvas and creature flags, own statuses and button replacements, and sets the use conditions of the Pictomancer actions. (beschrieben)

[PictomancerRotation.PvP.cs](../../RotationSolver/Rotations/Magical/Pictomancer/PictomancerRotation.PvP.cs) · [PictomancerRotation.Universal.cs](../../RotationSolver/Rotations/Magical/Pictomancer/PictomancerRotation.Universal.cs) · [PictomancerRotation.cs](../../RotationSolver/Rotations/Magical/Pictomancer/PictomancerRotation.cs)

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
| IsClawMuseReady | Is Claw ready | beschrieben |
| IsHammerMuseReady | Is Hammer ready | 1× bestätigt |
| IsMawMotifReady | Is Maw Motif ready | 1× bestätigt |
| IsMawMuseReady | Is Maw ready | 1× bestätigt |
| IsPomMotifReady | Is Pom Motif ready | 1× bestätigt |
| IsPomMuseReady | Is Pom ready | beschrieben |
| IsStarryMuseReady | Is Starry ready | 1× bestätigt |
| IsWingMotifReady | Is Wing Motif ready | 1× bestätigt |
| IsWingMuseReady | Is Wing ready | beschrieben |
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
| TonesKeptForComet | Whether Monochrome Tones stands for a Comet in Black RSR casts. With the comet switched off the status never leaves and holds nothing back (concept 14, "Alle Jobs: warten auf eine Aktion, die RSR nicht drückt", A1858). | beschrieben |
| WaterIiInBluePvEReady | = Service.GetAdjustedActionId(ActionID.FireIiInRedPvE) == ActionID.WaterIiInBluePvE && !HasSubtractivePalette | abgeleitet |
| WaterInBluePvEReady | = Service.GetAdjustedActionId(ActionID.FireInRedPvE) == ActionID.WaterInBluePvE && !HasSubtractivePalette | abgeleitet |
| WeaponMotifDrawn | True while the weapon motif is drawn on the canvas. | beschrieben |
| WingedMusePvEReady | = Service.GetAdjustedActionId(ActionID.LivingMusePvE) == ActionID.WingedMusePvE | abgeleitet |
| WingMotifPvEReady | = Service.GetAdjustedActionId(ActionID.CreatureMotifPvE) == ActionID.WingMotifPvE | abgeleitet |
