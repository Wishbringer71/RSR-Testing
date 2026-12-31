# Rotations.Melee.Viper

<!-- Written by function_docs.py; changes here are overwritten. -->

Basisklasse des Jobs Viper mit seinen Aktionen und die Rotationen für ihn.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

## ViperRotation

Snake Scales, Backlash and Rattling Coil in PvP (concept 25, "PvP: Jobs", A1499). (beschrieben)

[ViperRotation.PvP.cs](../../RotationSolver/Rotations/Melee/Viper/ViperRotation.PvP.cs) · [ViperRotation.cs](../../RotationSolver/Rotations/Melee/Viper/ViperRotation.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AnguineTributeStacks | Gets value indicating the use of 1st, 2nd, 3rd, 4th generation and Ouroboros. | beschrieben |
| BacklashPays() | Backlash comes by itself when Snake Scales ends. Pressing it earlier pays only with an enemy in its reach and nothing left to wait for: the barrier is spent (its highest damage), nobody attacks the player any more, or it defeats one. | beschrieben |
| BloodiedMawPvEReady | = Service.GetAdjustedActionId(ActionID.ReavingMawPvE) == ActionID.BloodiedMawPvE | abgeleitet |
| DeathRattleReady | Indicates if base Death Rattle oGCD is ready. | beschrieben |
| DisplayBaseStatus() | Draws the Viper's debug lines: gauge values, dread combo and serpent combo state, buff times and every venom and follow-up status. | beschrieben |
| DreadActive | Indicates that the player has Dread Combo active and both HuntersCoil and SwiftskinsCoil available. | beschrieben |
| DreadCombo | Gets the last Weaponskill used in DreadWinder/Pit of Dread combo. Dreadwinder = 1, HuntersCoil, SwiftskinsCoil, PitOfDread, HuntersDen, SwiftskinsDen | beschrieben |
| EnemiesInBacklash | = NumberOfHostilesInRangeOf(EffectRangeOf((uint)ActionID.BacklashPvP)) | abgeleitet |
| FirstGenReady | = (byte)JobGauge.DreadCombo == 7 | abgeleitet |
| FirstLegacyReady | Indicates if base First Legacy oGCD is ready. | beschrieben |
| FlanksbaneFangPvEReady | = Service.GetAdjustedActionId(ActionID.ReavingFangsPvE) == ActionID.FlanksbaneFangPvE | abgeleitet |
| FlankstingStrikePvEReady | = Service.GetAdjustedActionId(ActionID.SteelFangsPvE) == ActionID.FlankstingStrikePvE | abgeleitet |
| FourthGenReady | = (byte)JobGauge.DreadCombo == 10 | abgeleitet |
| FourthLegacyReady | Indicates if base Fourth Legacy oGCD is ready. | beschrieben |
| HasBane | Indicates if the player has upcoming Bane attack. | beschrieben |
| HasFellHuntersVenom | Indicates if the player has Fellhunters Venom. | beschrieben |
| HasFellSkinsVenom | Indicates if the player has Fellskins Venom. | beschrieben |
| HasFlank | Indicates if the player has upcoming Flanks attack. | beschrieben |
| HasFlanksbane | Indicates if the player has upcoming Hind attack. | beschrieben |
| HasFlankstung | Indicates if the player has upcoming Hind attack. | beschrieben |
| HasGrimHunter | Indicates if the player has Grimhunters Venom. | beschrieben |
| HasGrimSkin | Indicates if the player has Grimskins Venom. | beschrieben |
| HasHind | Indicates if the player has upcoming Hind attack. | beschrieben |
| HasHindsbane | Indicates if the player has upcoming Hind attack. | beschrieben |
| HasHindstung | Indicates if the player has upcoming Hind attack. | beschrieben |
| HasHunterAndSwift | Indicates if both Hunters Instinct and Swiftscaled are active. | beschrieben |
| HasHunterVenom | Indicates if the player has Hunters Venom. | beschrieben |
| HasNoVenom | Indicates if the player has no venom prepped. | beschrieben |
| HasPoisedBlood | Indicates if the player has Poised For Twinblood. | beschrieben |
| HasPoisedFang | Indicates if the player has Poised For Twinfang. | beschrieben |
| HasReadyToReawaken | Indicates if the player can use Reawakened. | beschrieben |
| HasReavers | Indicates if the player has Honed Reavers. | beschrieben |
| HasReawakenedActive | Indicates if the player can use Reawakened. | beschrieben |
| HasSteel | Indicates if the player has Honed Steel. | beschrieben |
| HasSting | Indicates if the player has upcoming Bane attack. | beschrieben |
| HasSwiftVenom | Indicates if the player has Hunters Venom. | beschrieben |
| HindsbaneFangPvEReady | = Service.GetAdjustedActionId(ActionID.ReavingFangsPvE) == ActionID.HindsbaneFangPvE | abgeleitet |
| HindstingStrikePvEReady | = Service.GetAdjustedActionId(ActionID.SteelFangsPvE) == ActionID.HindstingStrikePvE | abgeleitet |
| HunterOrSwiftEndsFirst | Returns which status will end first when both Hunters Instinct and Swiftscaled are active. Returns "Hunter" if Hunters Instinct ends first, "Swift" if Swiftscaled ends first, or null if not both are active. | beschrieben |
| HuntersBitePvEReady | = Service.GetAdjustedActionId(ActionID.SteelMawPvE) == ActionID.HuntersBitePvE | abgeleitet |
| HuntersCoilOnly | True while the Dread Combo gauge reads 3, after Swiftskin's Coil, with only Hunter's Coil left, and also at 7, the first generation under Reawaken: HasFlag tests bits of a value that counts up. | beschrieben |
| HuntersDenOnly | Indicates that the player has Pit Combo active and only HuntersDen available. | beschrieben |
| HuntersStingPvEReady | = Service.GetAdjustedActionId(ActionID.SteelFangsPvE) == ActionID.HuntersStingPvE | abgeleitet |
| HuntersTime | Time left on Hunters Instinct. | beschrieben |
| IsBursting() | Returns true while both Hunter's Instinct and Swiftscaled are up, the job's standing buffs rather than a burst window; read by the phantom actions. | beschrieben |
| IsHunter | Indicates if the player has Hunters Instinct. | beschrieben |
| IsSwift | Indicates if the player has Swiftscaled. | beschrieben |
| JaggedMawPvEReady | = Service.GetAdjustedActionId(ActionID.SteelMawPvE) == ActionID.JaggedMawPvE | abgeleitet |
| LastLashReady | Indicates if base Last Lash oGCD is ready. | beschrieben |
| MaxAnguine | Gets Max stacks of Anguine Tribute. | beschrieben |
| MaxRattling | Gets Max stacks of Rattling Coil. | beschrieben |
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
| NoAbilityReady | Gets Max stacks of Anguine Tribute. | beschrieben |
| NODREAD | Indicates that the player is not in a Dread Combo. | beschrieben |
| NODREADalt | = !DreadActive && !SwiftskinsCoilOnly && !HuntersCoilOnly | abgeleitet |
| NoHone | Indicates if the player does not have Honed Reavers or Honed Steel. | beschrieben |
| PitActive | Indicates that the player has Pit Combo active and both HuntersDen and SwiftskinsDen available. | beschrieben |
| RattlingCoilPays() | Rattling Coil brings back Uncoiled Fury and Snake Scales: it goes with both spent, no charge left to overwrite. | beschrieben |
| RattlingCoilStacks | Gets how many uses of uncoiled fury the player has. | beschrieben |
| ReavingFangsPvEReady | = Service.GetAdjustedActionId(ActionID.ReavingFangsPvE) == ActionID.ReavingFangsPvE | abgeleitet |
| ReavingMawPvEReady | = Service.GetAdjustedActionId(ActionID.ReavingMawPvE) == ActionID.ReavingMawPvE | abgeleitet |
| SecondGenReady | = (byte)JobGauge.DreadCombo == 8 | abgeleitet |
| SecondLegacyReady | Indicates if base Second Legacy oGCD is ready. | beschrieben |
| SerpentCombo | Gets current ability for Serpent's Tail. NONE = 0, DEATHRATTLE = 1, LASTLASH = 2, FIRSTLEGACY = 3, SECONDLEGACY = 4, THIRDLEGACY = 5, FOURTHLEGACY = 6, TWINSREADY = 7, THRESHREADY = 8, UNCOILEDREADY = 9 | **verlässlich** |
| SerpentComboByte | = (byte)JobGauge.SerpentCombo | abgeleitet |
| SerpentOffering | Gets Serpent Offering stacks and gauge. | beschrieben |
| SnakeScalesPays() | Snake Scales halves the damage and strikes back around the player, and holds him in place for its 4 s: it goes while an enemy has him as his target and one stands where Backlash lands, or - with Guard gone - when his HP fall that far … | beschrieben |
| SteelFangsPvEReady | = Service.GetAdjustedActionId(ActionID.SteelFangsPvE) == ActionID.SteelFangsPvE | abgeleitet |
| SteelMawPvEReady | = Service.GetAdjustedActionId(ActionID.SteelMawPvE) == ActionID.SteelMawPvE | abgeleitet |
| SwiftskinsBitePvEReady | = Service.GetAdjustedActionId(ActionID.ReavingMawPvE) == ActionID.SwiftskinsBitePvE | abgeleitet |
| SwiftskinsCoilOnly | Indicates that the player has Dread Combo active and only SwiftskinsCoil available. | beschrieben |
| SwiftskinsDenOnly | Indicates that the player has Pit Combo active and only SwiftskinsDen available. | beschrieben |
| SwiftskinsStingPvEReady | = Service.GetAdjustedActionId(ActionID.ReavingFangsPvE) == ActionID.SwiftskinsStingPvE | abgeleitet |
| SwiftTime | Time left on Swiftscaled. | beschrieben |
| ThirdGenReady | = (byte)JobGauge.DreadCombo == 9 | abgeleitet |
| ThirdLegacyReady | Indicates if base Third Legacy oGCD is ready. | beschrieben |
| ThreshAbilityReady | Indicates if base Thresh oGCDs are ready. | beschrieben |
| TwinAbilityReady | Indicates if base Twins oGCDs are ready. | beschrieben |
| UncoiledAbilityReady | Indicates if base Uncoiled oGCDs are ready. | beschrieben |
| UncoiledFuryRefills | With Rattling Coil ready no charge of Uncoiled Fury is kept back for an enemy out of reach. | beschrieben |
| VicepitHasCharges | Returns true if Vicepit has at least one charge. | beschrieben |
| VicewinderHasCharges | Returns true if Vicewinder has at least one charge. | beschrieben |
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
| AntiKnockbackAbility(IAction, out IAction?) | A knockback and an interruptible cast are timed threats: they wait for a weave that does not clip, not for the follow-up abilities to be spent (A409). The same check as the timed Feint above. | beschrieben |
| AttackAbility(IAction, out IAction?) | Asks in this order: SerpentsIrePvE, base.AttackAbility(). | abgeleitet |
| BurstMedicineWindow | From 5 seconds before Serpent's Ire comes off cooldown on, and while it stands ready (A342). | beschrieben |
| CountDownAction(float) | The Balance's opener dashes with Slither at -0.5 s; only from beyond melee range (A347). | beschrieben |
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
