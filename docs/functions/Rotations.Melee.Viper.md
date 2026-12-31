# Rotations.Melee.Viper

<!-- Written by function_docs.py; changes here are overwritten. -->

Basisklasse des Jobs Viper mit seinen Aktionen und die Rotationen für ihn.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

## ViperRotation

Provides the Viper base for rotations: gauge values, combo states, statuses, replaced-action checks and the settings of its PvE and PvP actions. (beschrieben)

[ViperRotation.PvP.cs](../../RotationSolver/Rotations/Melee/Viper/ViperRotation.PvP.cs) · [ViperRotation.cs](../../RotationSolver/Rotations/Melee/Viper/ViperRotation.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AnguineTributeStacks | Gets value indicating the use of 1st, 2nd, 3rd, 4th generation and Ouroboros. | 1× bestätigt |
| BacklashPays() | Backlash comes by itself when Snake Scales ends. Pressing it earlier pays only with an enemy in its reach and nothing left to wait for: the barrier is spent (its highest damage), nobody attacks the player any more, or it defeats one. | 1× bestätigt |
| BloodiedMawPvEReady | = Service.GetAdjustedActionId(ActionID.ReavingMawPvE) == ActionID.BloodiedMawPvE | abgeleitet |
| DeathRattleReady | Checks bit 1 of the Serpent Combo value: true with Death Rattle ready, but also with First or Third Legacy, the Twins or the Uncoiled follow-ups ready. | beschrieben |
| DisplayBaseStatus() | Draws the Viper's debug lines: gauge values, dread combo and serpent combo state, buff times and every venom and follow-up status. | beschrieben |
| DreadActive | Checks bit 1 of the Dread Combo value: true after Vicewinder with both Coils to come, but also after Swiftskin's Coil, after Hunter's Den and in two of the Reawaken steps. | beschrieben |
| DreadCombo | Gets the last Weaponskill used in DreadWinder/Pit of Dread combo. Dreadwinder = 1, HuntersCoil, SwiftskinsCoil, PitOfDread, HuntersDen, SwiftskinsDen | 1× bestätigt |
| EnemiesInBacklash | = NumberOfHostilesInRangeOf(EffectRangeOf((uint)ActionID.BacklashPvP)) | abgeleitet |
| FirstGenReady | = (byte)JobGauge.DreadCombo == 7 | abgeleitet |
| FirstLegacyReady | True while First Legacy is ready, and also while the Twins are. | beschrieben |
| FlanksbaneFangPvEReady | = Service.GetAdjustedActionId(ActionID.ReavingFangsPvE) == ActionID.FlanksbaneFangPvE | abgeleitet |
| FlankstingStrikePvEReady | = Service.GetAdjustedActionId(ActionID.SteelFangsPvE) == ActionID.FlankstingStrikePvE | abgeleitet |
| FourthGenReady | = (byte)JobGauge.DreadCombo == 10 | abgeleitet |
| FourthLegacyReady | True while Fourth Legacy is ready, and also while the Twins are. | beschrieben |
| HasBane | Indicates if the player has upcoming Bane attack. | 1× bestätigt |
| HasFellHuntersVenom | Indicates if the player has Fellhunters Venom. | 1× bestätigt |
| HasFellSkinsVenom | Indicates if the player has Fellskins Venom. | 1× bestätigt |
| HasFlank | Indicates if the player has upcoming Flanks attack. | 1× bestätigt |
| HasFlanksbane | True while the player has Flanksbane Venom, for the coming Flank attack. | beschrieben |
| HasFlankstung | True while the player has Flankstung Venom, for the coming Flank attack. | beschrieben |
| HasGrimHunter | Indicates if the player has Grimhunters Venom. | 1× bestätigt |
| HasGrimSkin | Indicates if the player has Grimskins Venom. | 1× bestätigt |
| HasHind | Indicates if the player has upcoming Hind attack. | 1× bestätigt |
| HasHindsbane | Indicates if the player has upcoming Hind attack. | 1× bestätigt |
| HasHindstung | Indicates if the player has upcoming Hind attack. | 1× bestätigt |
| HasHunterAndSwift | Indicates if both Hunters Instinct and Swiftscaled are active. | 1× bestätigt |
| HasHunterVenom | Indicates if the player has Hunters Venom. | 1× bestätigt |
| HasNoVenom | Indicates if the player has no venom prepped. | 1× bestätigt |
| HasPoisedBlood | Indicates if the player has Poised For Twinblood. | 1× bestätigt |
| HasPoisedFang | Indicates if the player has Poised For Twinfang. | 1× bestätigt |
| HasReadyToReawaken | True while Ready to Reawaken stands, which lets Reawaken go without its Serpent Offering cost; Reawaken with 50 Serpent Offering is not covered. | beschrieben |
| HasReavers | Indicates if the player has Honed Reavers. | 1× bestätigt |
| HasReawakenedActive | True while the player is Reawakened. | beschrieben |
| HasSteel | Indicates if the player has Honed Steel. | 1× bestätigt |
| HasSting | True while the player has Hindstung or Flankstung Venom, for the coming Sting attack. | beschrieben |
| HasSwiftVenom | True while the player has Swiftskin's Venom. | beschrieben |
| HindsbaneFangPvEReady | = Service.GetAdjustedActionId(ActionID.ReavingFangsPvE) == ActionID.HindsbaneFangPvE | abgeleitet |
| HindstingStrikePvEReady | = Service.GetAdjustedActionId(ActionID.SteelFangsPvE) == ActionID.HindstingStrikePvE | abgeleitet |
| HunterOrSwiftEndsFirst | Returns which status ends first while both are active: "Hunter" for Hunter's Instinct, "Swift" for Swiftscaled, "Equal" when both end together; null when not both are active. | beschrieben |
| HuntersBitePvEReady | = Service.GetAdjustedActionId(ActionID.SteelMawPvE) == ActionID.HuntersBitePvE | abgeleitet |
| HuntersCoilOnly | True while the Dread Combo gauge reads 3, after Swiftskin's Coil, with only Hunter's Coil left, and also at 7, the first generation under Reawaken: HasFlag tests bits of a value that counts up. | beschrieben |
| HuntersDenOnly | True after Swiftskin's Den, with only Hunter's Den to come, and also at the first Reawaken step. | beschrieben |
| HuntersStingPvEReady | = Service.GetAdjustedActionId(ActionID.SteelFangsPvE) == ActionID.HuntersStingPvE | abgeleitet |
| HuntersTime | Time left on Hunters Instinct. | 1× bestätigt |
| IsBursting() | Returns true while both Hunter's Instinct and Swiftscaled are up, the job's standing buffs rather than a burst window; read by the phantom actions. | beschrieben |
| IsHunter | Indicates if the player has Hunters Instinct. | 1× bestätigt |
| IsSwift | Indicates if the player has Swiftscaled. | 1× bestätigt |
| JaggedMawPvEReady | = Service.GetAdjustedActionId(ActionID.SteelMawPvE) == ActionID.JaggedMawPvE | abgeleitet |
| LastLashReady | Checks bit 2 of the Serpent Combo value: true with Last Lash ready, but also with First or Fourth Legacy or the Twins ready. | beschrieben |
| MaxAnguine | Gets Max stacks of Anguine Tribute. | 1× bestätigt |
| MaxRattling | Gets Max stacks of Rattling Coil. | 1× bestätigt |
| MedicineType | = MedicineType.Dexterity | abgeleitet |
| ModifyBacklashPvP(ref ActionSetting) | Settings of the action BacklashPvP: sets ActionCheck, MPOverride, CreateConfig. | abgeleitet |
| ModifyBarbarousBitePvP(ref ActionSetting) | Settings of the action BarbarousBitePvP: changes nothing. | abgeleitet |
| ModifyBloodcoilPvP(ref ActionSetting) | Settings of the action BloodcoilPvP: changes nothing. | abgeleitet |
| ModifyBloodiedMawPvE(ref ActionSetting) | Settings of the action BloodiedMawPvE: sets ActionCheck, StatusProvide, CreateConfig. | abgeleitet |
| ModifyDeathRattlePvE(ref ActionSetting) | Settings of the action DeathRattlePvE: sets ActionCheck. | abgeleitet |
| ModifyDeathRattlePvP(ref ActionSetting) | Settings of the action DeathRattlePvP: sets ActionCheck, IgnoreGuard, MPOverride. | abgeleitet |
| ModifyFirstGenerationPvE(ref ActionSetting) | Settings of the action FirstGenerationPvE: sets ActionCheck, StatusNeed, CreateConfig. | abgeleitet |
| ModifyFirstGenerationPvP(ref ActionSetting) | Settings of the action FirstGenerationPvP: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifyFirstLegacyPvE(ref ActionSetting) | Settings of the action FirstLegacyPvE: sets ActionCheck, StatusNeed, CreateConfig. | abgeleitet |
| ModifyFirstLegacyPvP(ref ActionSetting) | Settings of the action FirstLegacyPvP: sets ActionCheck, IgnoreGuard, MPOverride, CreateConfig. | abgeleitet |
| ModifyFlanksbaneFangPvE(ref ActionSetting) | Settings of the action FlanksbaneFangPvE: sets ActionCheck, StatusProvide. | abgeleitet |
| ModifyFlankstingStrikePvE(ref ActionSetting) | Settings of the action FlankstingStrikePvE: sets ActionCheck, StatusProvide. | abgeleitet |
| ModifyFourthGenerationPvE(ref ActionSetting) | Settings of the action FourthGenerationPvE: sets ActionCheck, StatusNeed, CreateConfig. | abgeleitet |
| ModifyFourthGenerationPvP(ref ActionSetting) | Settings of the action FourthGenerationPvP: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifyFourthLegacyPvE(ref ActionSetting) | Settings of the action FourthLegacyPvE: sets ActionCheck, StatusNeed, CreateConfig. | abgeleitet |
| ModifyFourthLegacyPvP(ref ActionSetting) | Settings of the action FourthLegacyPvP: sets ActionCheck, IgnoreGuard, MPOverride, CreateConfig. | abgeleitet |
| ModifyFuriousBacklashPvP(ref ActionSetting) | Settings of the action FuriousBacklashPvP: sets CreateConfig. | abgeleitet |
| ModifyHindsbaneFangPvE(ref ActionSetting) | Settings of the action HindsbaneFangPvE: sets ActionCheck, StatusProvide. | abgeleitet |
| ModifyHindstingStrikePvE(ref ActionSetting) | Settings of the action HindstingStrikePvE: sets ActionCheck, StatusProvide. | abgeleitet |
| ModifyHuntersBitePvE(ref ActionSetting) | Settings of the action HuntersBitePvE: sets ActionCheck, StatusProvide, CreateConfig. | abgeleitet |
| ModifyHuntersCoilPvE(ref ActionSetting) | Settings of the action HuntersCoilPvE: sets ActionCheck. | abgeleitet |
| ModifyHuntersDenPvE(ref ActionSetting) | Settings of the action HuntersDenPvE: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifyHuntersStingPvE(ref ActionSetting) | Settings of the action HuntersStingPvE: sets ActionCheck, StatusProvide, CreateConfig. | abgeleitet |
| ModifyHuntersStingPvP(ref ActionSetting) | Settings of the action HuntersStingPvP: changes nothing. | abgeleitet |
| ModifyJaggedMawPvE(ref ActionSetting) | Settings of the action JaggedMawPvE: sets ActionCheck, StatusProvide, CreateConfig. | abgeleitet |
| ModifyLastLashPvE(ref ActionSetting) | Settings of the action LastLashPvE: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifyOuroborosPvE(ref ActionSetting) | Settings of the action OuroborosPvE: sets ActionCheck, StatusNeed, CreateConfig. | abgeleitet |
| ModifyOuroborosPvP(ref ActionSetting) | Settings of the action OuroborosPvP: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifyPiercingFangsPvP(ref ActionSetting) | Settings of the action PiercingFangsPvP: changes nothing. | abgeleitet |
| ModifyRattlingCoilPvP(ref ActionSetting) | Settings of the action RattlingCoilPvP: changes nothing. | abgeleitet |
| ModifyRavenousBitePvP(ref ActionSetting) | Settings of the action RavenousBitePvP: changes nothing. | abgeleitet |
| ModifyReavingFangsPvE(ref ActionSetting) | Settings of the action ReavingFangsPvE: sets ActionCheck, StatusProvide. | abgeleitet |
| ModifyReavingMawPvE(ref ActionSetting) | Settings of the action ReavingMawPvE: sets ActionCheck, StatusProvide, CreateConfig. | abgeleitet |
| ModifyReawakenPvE(ref ActionSetting) | Settings of the action ReawakenPvE: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifySanguineFeastPvP(ref ActionSetting) | Settings of the action SanguineFeastPvP: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifySecondGenerationPvE(ref ActionSetting) | Settings of the action SecondGenerationPvE: sets ActionCheck, StatusNeed, CreateConfig. | abgeleitet |
| ModifySecondGenerationPvP(ref ActionSetting) | Settings of the action SecondGenerationPvP: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifySecondLegacyPvE(ref ActionSetting) | Settings of the action SecondLegacyPvE: sets ActionCheck, StatusNeed, CreateConfig. | abgeleitet |
| ModifySecondLegacyPvP(ref ActionSetting) | Settings of the action SecondLegacyPvP: sets ActionCheck, IgnoreGuard, MPOverride, CreateConfig. | abgeleitet |
| ModifySerpentsIrePvE(ref ActionSetting) | Settings of the action SerpentsIrePvE: sets ActionCheck, StatusProvide. | abgeleitet |
| ModifySerpentsTailPvE(ref ActionSetting) | Settings of the action SerpentsTailPvE: changes nothing. | abgeleitet |
| ModifySerpentsTailPvP(ref ActionSetting) | Settings of the action SerpentsTailPvP: sets CreateConfig. | abgeleitet |
| ModifySlitherPvE(ref ActionSetting) | Settings of the action SlitherPvE: sets SpecialType, IsFriendly. | abgeleitet |
| ModifySlitherPvP(ref ActionSetting) | Settings of the action SlitherPvP: sets SpecialType, ActionCheck. | abgeleitet |
| ModifySnakeScalesPvP(ref ActionSetting) | Settings of the action SnakeScalesPvP: sets ActionCheck. | abgeleitet |
| ModifySteelFangsPvE(ref ActionSetting) | Settings of the action SteelFangsPvE: sets ActionCheck. | abgeleitet |
| ModifySteelFangsPvP(ref ActionSetting) | Settings of the action SteelFangsPvP: changes nothing. | abgeleitet |
| ModifySteelMawPvE(ref ActionSetting) | Settings of the action SteelMawPvE: sets ActionCheck, StatusProvide, CreateConfig. | abgeleitet |
| ModifySwiftskinsBitePvE(ref ActionSetting) | Settings of the action SwiftskinsBitePvE: sets ActionCheck, StatusProvide, CreateConfig. | abgeleitet |
| ModifySwiftskinsCoilPvE(ref ActionSetting) | Settings of the action SwiftskinsCoilPvE: sets ActionCheck. | abgeleitet |
| ModifySwiftskinsDenPvE(ref ActionSetting) | Settings of the action SwiftskinsDenPvE: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifySwiftskinsStingPvE(ref ActionSetting) | Settings of the action SwiftskinsStingPvE: sets ActionCheck, StatusProvide. | abgeleitet |
| ModifySwiftskinsStingPvP(ref ActionSetting) | Settings of the action SwiftskinsStingPvP: changes nothing. | abgeleitet |
| ModifyThirdGenerationPvE(ref ActionSetting) | Settings of the action ThirdGenerationPvE: sets ActionCheck, StatusNeed, CreateConfig. | abgeleitet |
| ModifyThirdGenerationPvP(ref ActionSetting) | Settings of the action ThirdGenerationPvP: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifyThirdLegacyPvE(ref ActionSetting) | Settings of the action ThirdLegacyPvE: sets ActionCheck, StatusNeed, CreateConfig. | abgeleitet |
| ModifyThirdLegacyPvP(ref ActionSetting) | Settings of the action ThirdLegacyPvP: sets ActionCheck, IgnoreGuard, MPOverride, CreateConfig. | abgeleitet |
| ModifyTwinbloodBitePvE(ref ActionSetting) | Settings of the action TwinbloodBitePvE: sets ActionCheck. | abgeleitet |
| ModifyTwinbloodBitePvP(ref ActionSetting) | Settings of the action TwinbloodBitePvP: sets ActionCheck, IgnoreGuard, MPOverride. | abgeleitet |
| ModifyTwinbloodPvE(ref ActionSetting) | Settings of the action TwinbloodPvE: changes nothing. | abgeleitet |
| ModifyTwinbloodThreshPvE(ref ActionSetting) | Settings of the action TwinbloodThreshPvE: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifyTwinfangBitePvE(ref ActionSetting) | Settings of the action TwinfangBitePvE: sets ActionCheck. | abgeleitet |
| ModifyTwinfangBitePvP(ref ActionSetting) | Settings of the action TwinfangBitePvP: sets ActionCheck, IgnoreGuard, MPOverride. | abgeleitet |
| ModifyTwinfangPvE(ref ActionSetting) | Settings of the action TwinfangPvE: changes nothing. | abgeleitet |
| ModifyTwinfangThreshPvE(ref ActionSetting) | Settings of the action TwinfangThreshPvE: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifyUncoiledFuryPvE(ref ActionSetting) | Settings of the action UncoiledFuryPvE: sets ActionCheck, StatusProvide, CreateConfig. | abgeleitet |
| ModifyUncoiledFuryPvP(ref ActionSetting) | Settings of the action UncoiledFuryPvP: sets CreateConfig. | abgeleitet |
| ModifyUncoiledTwinbloodPvE(ref ActionSetting) | Settings of the action UncoiledTwinbloodPvE: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifyUncoiledTwinbloodPvP(ref ActionSetting) | Settings of the action UncoiledTwinbloodPvP: sets ActionCheck, IgnoreGuard, MPOverride, CreateConfig. | abgeleitet |
| ModifyUncoiledTwinfangPvE(ref ActionSetting) | Settings of the action UncoiledTwinfangPvE: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifyUncoiledTwinfangPvP(ref ActionSetting) | Settings of the action UncoiledTwinfangPvP: sets ActionCheck, IgnoreGuard, MPOverride, CreateConfig. | abgeleitet |
| ModifyVicepitPvE(ref ActionSetting) | Settings of the action VicepitPvE: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifyVicewinderPvE(ref ActionSetting) | Settings of the action VicewinderPvE: sets ActionCheck. | abgeleitet |
| ModifyWrithingSnapPvE(ref ActionSetting) | Settings of the action WrithingSnapPvE: sets SpecialType. | abgeleitet |
| NoAbilityReady | True while no follow-up ability of Serpent's Tail, Twinfang or Twinblood is ready. | beschrieben |
| NODREAD | True while the gauge names no Vicewinder or Vicepit combo step; false during one and also during the generations of Reawaken. | beschrieben |
| NODREADalt | = !DreadActive && !SwiftskinsCoilOnly && !HuntersCoilOnly | abgeleitet |
| NoHone | True while at least one of Honed Steel and Honed Reavers is missing, so also with one of them active; false only with both. | beschrieben |
| PitActive | True while the Vicepit combo runs, whether both Dens are still to come or only one, and also at the first Reawaken step. | beschrieben |
| RattlingCoilPays() | Rattling Coil brings back Uncoiled Fury and Snake Scales: it goes with both spent, no charge left to overwrite. | 1× bestätigt |
| RattlingCoilStacks | Gets how many uses of uncoiled fury the player has. | 1× bestätigt |
| ReavingFangsPvEReady | = Service.GetAdjustedActionId(ActionID.ReavingFangsPvE) == ActionID.ReavingFangsPvE | abgeleitet |
| ReavingMawPvEReady | = Service.GetAdjustedActionId(ActionID.ReavingMawPvE) == ActionID.ReavingMawPvE | abgeleitet |
| SecondGenReady | = (byte)JobGauge.DreadCombo == 8 | abgeleitet |
| SecondLegacyReady | Checks bit 4 of the Serpent Combo value: true with Second Legacy ready, but also with Third or Fourth Legacy or the Twins ready. | beschrieben |
| SerpentCombo | Gets current ability for Serpent's Tail. NONE = 0, DEATHRATTLE = 1, LASTLASH = 2, FIRSTLEGACY = 3, SECONDLEGACY = 4, THIRDLEGACY = 5, FOURTHLEGACY = 6, TWINSREADY = 7, THRESHREADY = 8, UNCOILEDREADY = 9 | **verlässlich** |
| SerpentComboByte | = (byte)JobGauge.SerpentCombo | abgeleitet |
| SerpentOffering | Gets Serpent Offering stacks and gauge. | 1× bestätigt |
| SnakeScalesPays() | Snake Scales halves the damage and strikes back around the player, and holds him in place for its 4 s: it goes while an enemy has him as his target and one stands where Backlash lands, or - with Guard gone - when his HP fall that far … | 1× bestätigt |
| SteelFangsPvEReady | = Service.GetAdjustedActionId(ActionID.SteelFangsPvE) == ActionID.SteelFangsPvE | abgeleitet |
| SteelMawPvEReady | = Service.GetAdjustedActionId(ActionID.SteelMawPvE) == ActionID.SteelMawPvE | abgeleitet |
| SwiftskinsBitePvEReady | = Service.GetAdjustedActionId(ActionID.ReavingMawPvE) == ActionID.SwiftskinsBitePvE | abgeleitet |
| SwiftskinsCoilOnly | Checks bit 2 of the Dread Combo value: true after Hunter's Coil with only Swiftskin's Coil to come, but also after Swiftskin's Coil, after Swiftskin's Den and in two of the Reawaken steps. | beschrieben |
| SwiftskinsDenOnly | True after Hunter's Den, with only Swiftskin's Den to come, and also at the first Reawaken step. | beschrieben |
| SwiftskinsStingPvEReady | = Service.GetAdjustedActionId(ActionID.ReavingFangsPvE) == ActionID.SwiftskinsStingPvE | abgeleitet |
| SwiftTime | Time left on Swiftscaled. | 1× bestätigt |
| ThirdGenReady | = (byte)JobGauge.DreadCombo == 9 | abgeleitet |
| ThirdLegacyReady | True while Third Legacy is ready, and also while the Twins are. | beschrieben |
| ThreshAbilityReady | Indicates if base Thresh oGCDs are ready. | 1× bestätigt |
| TwinAbilityReady | Indicates if base Twins oGCDs are ready. | 1× bestätigt |
| UncoiledAbilityReady | Indicates if base Uncoiled oGCDs are ready. | 1× bestätigt |
| UncoiledFuryRefills | With Rattling Coil ready no charge of Uncoiled Fury is kept back for an enemy out of reach. | 1× bestätigt |
| VicepitHasCharges | Returns true if Vicepit has at least one charge. | 1× bestätigt |
| VicewinderHasCharges | Returns true if Vicewinder has at least one charge. | 1× bestätigt |
| WillHunterEnd | = StatusHelper.PlayerWillStatusEnd(5, true, StatusID.HuntersInstinct) | abgeleitet |
| WillSwiftEnd | = StatusHelper.PlayerWillStatusEnd(5, true, StatusID.Swiftscaled) | abgeleitet |

## VPR_DefaultPvP

Rotation "Default PVP". (abgeleitet)

[VPR_Default.PVP.cs](../../RotationSolver/Rotations/Melee/Viper/VPR_Default.PVP.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AttackAbility(IAction, out IAction?) | Asks in this order: BacklashPvP, SnakeScalesPvP, FourthLegacyPvP, ThirdLegacyPvP, SecondLegacyPvP, FirstLegacyPvP, TwinbloodBitePvP, TwinfangBitePvP, DeathRattlePvP, base.AttackAbility(). | abgeleitet |
| DefenseSingleAbility(IAction, out IAction?) | Asks in this order: SnakeScalesPvP, base.DefenseSingleAbility(). | abgeleitet |
| EmergencyAbility(IAction, out IAction?) | Asks in this order: UncoiledTwinbloodPvP, UncoiledTwinfangPvP, RattlingCoilPvP, BloodbathPvP, SwiftPvP, SmitePvP, base.EmergencyAbility(). | abgeleitet |
| GeneralGCD(out IAction?) | Asks in this order: FourthGenerationPvP, ThirdGenerationPvP, SecondGenerationPvP, FirstGenerationPvP, OuroborosPvP, SanguineFeastPvP, BloodcoilPvP, UncoiledFuryPvP, RavenousBitePvP, SwiftskinsStingPvP, PiercingFangsPvP, BarbarousBitePvP … | abgeleitet |

## VPR_Reborn

Rotation "Reborn". (abgeleitet)

[VPR_Reborn.Universal.cs](../../RotationSolver/Rotations/Melee/Viper/VPR_Reborn.Universal.cs) · [VPR_Reborn.cs](../../RotationSolver/Rotations/Melee/Viper/VPR_Reborn.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AntiKnockbackAbility(IAction, out IAction?) | A knockback and an interruptible cast are timed threats: they wait for a weave that does not clip, not for the follow-up abilities to be spent (A409). The same check as the timed Feint above. | 1× bestätigt |
| AttackAbility(IAction, out IAction?) | Asks in this order: SerpentsIrePvE, base.AttackAbility(). | abgeleitet |
| BurstMedicineWindow | From 5 seconds before Serpent's Ire comes off cooldown on, and while it stands ready (A342). | 1× bestätigt |
| CountDownAction(float) | The Balance's opener dashes with Slither at -0.5 s; only from beyond melee range (A347). | 1× bestätigt |
| DefenseAreaAbility(IAction, out IAction?) | Asks in this order: SerpentsIrePvE, FeintPvE, base.DefenseAreaAbility(). | abgeleitet |
| DefenseSingleAbility(IAction, out IAction?) | Asks in this order: SerpentsIrePvE, FeintPvE, base.DefenseSingleAbility(). | abgeleitet |
| DisplayRotationStatus() | Draws whether no combo action is stored and which coil weaponskill the rotation has locked in. | beschrieben |
| EmergencyAbility(IAction, out IAction?) | Asks in this order: FourthLegacyPvE, ThirdLegacyPvE, SecondLegacyPvE, FirstLegacyPvE, UncoiledTwinfangPvE, UncoiledTwinbloodPvE, UncoiledTwinfangPvE, UncoiledTwinbloodPvE, TwinfangThreshPvE, TwinbloodThreshPvE, TwinfangThreshPvE … | abgeleitet |
| GeneralGCD(out IAction?) | Asks in this order: UncoiledFuryPvE, WrithingSnapPvE, base.GeneralGCD(), OuroborosPvE, FourthGenerationPvE, ThirdGenerationPvE, SecondGenerationPvE, FirstGenerationPvE, ReawakenPvE, UncoiledFuryPvE, SwiftskinsDenPvE, HuntersDenPvE … | abgeleitet |
| HasOwnAntiKnockbackGate | = true | abgeleitet |
| HasOwnInterruptGate | = true | abgeleitet |
| HealSingleAbility(IAction, out IAction?) | Asks in this order: SecondWindPvE, BloodbathPvE, base.HealSingleAbility(). | abgeleitet |
| InterruptAbility(IAction, out IAction?) | Asks in this order: LegSweepPvE, base.InterruptAbility(). | abgeleitet |
| MoveForwardAbility(IAction, out IAction?) | Asks in this order: SlitherPvE, base.MoveForwardAbility(). | abgeleitet |
