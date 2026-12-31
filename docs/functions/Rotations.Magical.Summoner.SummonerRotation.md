# Rotations.Magical.Summoner.SummonerRotation

<!-- Written by function_docs.py; changes here are overwritten. -->

Ein Typ aus Rotations.Magical.Summoner.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

## SummonerRotation

Base of the Summoner rotations: exposes the job gauge, summon and attunement timers and own statuses, names Resurrection as the raise, keeps the Searing Light phase record, and sets the use conditions of the Summoner actions. (beschrieben)

[SummonerRotation.PvP.cs](../../RotationSolver/Rotations/Magical/Summoner/SummonerRotation.PvP.cs) · [SummonerRotation.SearingLight.cs](../../RotationSolver/Rotations/Magical/Summoner/SummonerRotation.SearingLight.cs) · [SummonerRotation.Universal.cs](../../RotationSolver/Rotations/Magical/Summoner/SummonerRotation.Universal.cs) · [SummonerRotation.cs](../../RotationSolver/Rotations/Magical/Summoner/SummonerRotation.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AetherFlags | = JobGauge.AetherFlags | abgeleitet |
| AetherflowStacks | = JobGauge.AetherflowStacks | abgeleitet |
| AllSearingPhasesHeld | Is every burst phase held by somebody who keeps coming back? | 1× bestätigt |
| AnotherSummonerInParty | Is there another Summoner in the party who could cast Searing Light? | 1× bestätigt |
| AnyPrimalReady | = IsIfritReady \|\| IsGarudaReady \|\| IsTitanReady | abgeleitet |
| AttunementCount | = JobGauge.AttunementCount | abgeleitet |
| AttunementTimerRemaining | = JobGauge.AttunementTimerRemaining | abgeleitet |
| AttunementType | = JobGauge.AttunementType | abgeleitet |
| AttunmentTime | = AttunmentTimeRaw - DataCenter.DefaultGCDRemain | abgeleitet |
| AttunmentTimeEndAfter(float) | = AttunmentTime \<= time | abgeleitet |
| AttunmentTimeEndAfterGCD(uint, float) | = AttunmentTimeEndAfter(GCDTime(gcdCount, offset)) | abgeleitet |
| AttunmentTimeRaw | = JobGauge.AttunementTimerRemaining / 1000f | abgeleitet |
| BahamutBurst | True while burst is allowed, Searing Light is enabled and a big summon is out: any of the three once Solar Bahamut is learned, only Bahamut before that, and always before Summon Bahamut is learned. | beschrieben |
| BigSummonOnButton | Returns the phase the big summon button currently stands for: Solar Bahamut, Phoenix or Bahamut; None when it shows anything else. | beschrieben |
| BigSummonOnGauge | = SummonSolarBahamutPvE.EnoughLevel && IsSolarBahamutReady ? SearingPhase.Solar : JobGauge.IsPhoenixReady ? SearingPhase.Phoenix : SearingPhase.Bahamut | abgeleitet |
| BookSlot(SearingPhase) | Where a phase is booked. | 1× bestätigt |
| BurstPhaseHeldByAnother | Did somebody else's Searing Light stand at any time in the own last burst window (Solar Bahamut, below its level Demi-Bahamut), or does it stand in the current one? | 1× bestätigt |
| CanBurst | = MergedStatus.HasFlag(AutoStatus.Burst) && SearingLightPvE.IsEnabled | abgeleitet |
| CheckDemiNames(SearingPhase) | Holds the names gauge and button gave in the slot ahead of the summon against the demi that came. | 1× bestätigt |
| CurrentSearingPhase | = InPhoenix ? SearingPhase.Phoenix : InBahamut ? SearingPhase.Bahamut : InSolarBahamut ? SearingPhase.Solar : SearingPhase.None | abgeleitet |
| DisplayBaseStatus() | Draws the Summoner's summon and attunement timers, Aetherflow, which primals and big summons are ready or active, and button replacements as ImGui text. | beschrieben |
| EmeraldAttunement | = JobGauge.AttunementType == SummonAttunement.Garuda && JobGauge.AttunementCount \> 0 | abgeleitet |
| EnkindlePhoenixPvEReady | = Service.GetAdjustedActionId(ActionID.EnkindleBahamutPvE) == ActionID.EnkindlePhoenixPvE | abgeleitet |
| GarudaActive | = JobGauge.AttunementType == SummonAttunement.Garuda | abgeleitet |
| HasAetherflowStacks | = JobGauge.HasAetherflowStacks | abgeleitet |
| HasAnyAttunement | = EmeraldAttunement \|\| RubyAttunement \|\| TopazAttunement | abgeleitet |
| HasAnyFavor | = HasGarudaFavor \|\| HasIfritFavor \|\| HasTitanFavor | abgeleitet |
| HasAnySearingLight | Is a Searing Light on the player at all, no matter who cast it? | 1× bestätigt |
| HasCrimsonStrike | = StatusHelper.PlayerHasStatus(true, StatusID.CrimsonStrikeReady\_4403) | abgeleitet |
| HasFurtherRuin | = StatusHelper.PlayerHasStatus(true, StatusID.FurtherRuin\_2701) | abgeleitet |
| HasGarudaFavor | = StatusHelper.PlayerHasStatus(true, StatusID.GarudasFavor) | abgeleitet |
| HasIfritFavor | = StatusHelper.PlayerHasStatus(true, StatusID.IfritsFavor) | abgeleitet |
| HasRadiantAegis | = StatusHelper.PlayerHasStatus(true, StatusID.RadiantAegis) | abgeleitet |
| HasSearingLight | = StatusHelper.PlayerHasStatus(true, StatusID.SearingLight) | abgeleitet |
| HasSummon | = DataCenter.HasPet() && SummonTimeEndAfterGCD() | abgeleitet |
| HasTitanFavor | = StatusHelper.PlayerHasStatus(true, StatusID.TitansFavor) | abgeleitet |
| IfritActive | = JobGauge.AttunementType == SummonAttunement.Ifrit | abgeleitet |
| InBahamut | = Service.GetAdjustedActionId(ActionID.AstralFlowPvE) == ActionID.DeathflarePvE | abgeleitet |
| InBigSummon | = !SummonBahamutPvE.EnoughLevel \|\| InBahamut \|\| InPhoenix \|\| InSolarBahamut | abgeleitet |
| InPhoenix | = Service.GetAdjustedActionId(ActionID.AstralFlowPvE) == ActionID.RekindlePvE | abgeleitet |
| InSolar | = DataCenter.PlayerSyncedLevel() == 100 ? !InBahamut && !InPhoenix && InSolarBahamut : InBahamut && !InPhoenix | abgeleitet |
| InSolarBahamut | = Service.GetAdjustedActionId(ActionID.AstralFlowPvE) == ActionID.SunflarePvE | abgeleitet |
| IsBahamutReady | Does the gauge name Demi-Bahamut as the next big summon? Dalamud's own answer only reads the Phoenix bit and so says yes while the gauge names Solar Bahamut ahead of Demi-Bahamut. | 1× bestätigt |
| IsGarudaReady | = JobGauge.IsGarudaReady | abgeleitet |
| IsIfritReady | = JobGauge.IsIfritReady | abgeleitet |
| IsPhoenixReady | Does the gauge name Demi-Phoenix as the next big summon? The Phoenix bit is also set while the gauge names the Solar Bahamut ahead of Phoenix, which Dalamud's own answer counts as Phoenix. | 1× bestätigt |
| IsSolarBahamutReady | = JobGauge.AetherFlags.HasFlag((AetherFlags)8) \|\| JobGauge.AetherFlags.HasFlag((AetherFlags)12) | abgeleitet |
| IsTitanReady | = JobGauge.IsTitanReady | abgeleitet |
| MedicineType | = MedicineType.Intelligence | abgeleitet |
| ModifyAetherchargePvE(ref ActionSetting) | Settings of the action AetherchargePvE: sets ActionCheck. | abgeleitet |
| ModifyAkhMornPvE(ref ActionSetting) | Settings of the action AkhMornPvE: sets CreateConfig. | abgeleitet |
| ModifyAstralFlarePvE(ref ActionSetting) | Settings of the action AstralFlarePvE: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifyAstralFlowPvE(ref ActionSetting) | Settings of the action AstralFlowPvE: sets UnlockedByQuestID. | abgeleitet |
| ModifyAstralImpulsePvE(ref ActionSetting) | Settings of the action AstralImpulsePvE: sets ActionCheck. | abgeleitet |
| ModifyAstralImpulsePvP(ref ActionSetting) | Settings of the action AstralImpulsePvP: sets ActionCheck. | abgeleitet |
| ModifyBrandOfPurgatoryPvE(ref ActionSetting) | Settings of the action BrandOfPurgatoryPvE: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifyBrandOfPurgatoryPvP(ref ActionSetting) | Settings of the action BrandOfPurgatoryPvP: sets StatusNeed, MPOverride, IsFriendly, CreateConfig. | abgeleitet |
| ModifyCrimsonCyclonePvE(ref ActionSetting) | Settings of the action CrimsonCyclonePvE: sets SpecialType, StatusProvide, StatusNeed, CreateConfig. | abgeleitet |
| ModifyCrimsonCyclonePvP(ref ActionSetting) | Settings of the action CrimsonCyclonePvP: sets SpecialType, StatusProvide, CreateConfig, CanTarget. | abgeleitet |
| ModifyCrimsonStrikePvE(ref ActionSetting) | Settings of the action CrimsonStrikePvE: sets StatusNeed, CreateConfig. | abgeleitet |
| ModifyCrimsonStrikePvP(ref ActionSetting) | Settings of the action CrimsonStrikePvP: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifyDeathflarePvE(ref ActionSetting) | Settings of the action DeathflarePvE: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifyDeathflarePvP(ref ActionSetting) | Settings of the action DeathflarePvP: sets StatusNeed, MPOverride, IsFriendly, CreateConfig. | abgeleitet |
| ModifyDreadwyrmTrancePvE(ref ActionSetting) | Settings of the action DreadwyrmTrancePvE: sets ActionCheck, UnlockedByQuestID. | abgeleitet |
| ModifyEmeraldCatastrophePvE(ref ActionSetting) | Settings of the action EmeraldCatastrophePvE: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifyEmeraldDisasterPvE(ref ActionSetting) | Settings of the action EmeraldDisasterPvE: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifyEmeraldOutburstPvE(ref ActionSetting) | Settings of the action EmeraldOutburstPvE: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifyEmeraldRitePvE(ref ActionSetting) | Settings of the action EmeraldRitePvE: sets ActionCheck. | abgeleitet |
| ModifyEmeraldRuinIiiPvE(ref ActionSetting) | Settings of the action EmeraldRuinIiiPvE: sets ActionCheck. | abgeleitet |
| ModifyEmeraldRuinIiPvE(ref ActionSetting) | Settings of the action EmeraldRuinIiPvE: sets ActionCheck. | abgeleitet |
| ModifyEmeraldRuinPvE(ref ActionSetting) | Settings of the action EmeraldRuinPvE: sets ActionCheck. | abgeleitet |
| ModifyEnergyDrainPvE(ref ActionSetting) | Settings of the action EnergyDrainPvE: sets StatusProvide, ActionCheck. | abgeleitet |
| ModifyEnergySiphonPvE(ref ActionSetting) | Settings of the action EnergySiphonPvE: sets StatusProvide, ActionCheck, UnlockedByQuestID. | abgeleitet |
| ModifyEnkindleBahamutPvE(ref ActionSetting) | Settings of the action EnkindleBahamutPvE: sets ActionCheck. | abgeleitet |
| ModifyEnkindlePhoenixPvE(ref ActionSetting) | Settings of the action EnkindlePhoenixPvE: sets ActionCheck. | abgeleitet |
| ModifyEnkindleSolarBahamutPvE(ref ActionSetting) | Settings of the action EnkindleSolarBahamutPvE: sets ActionCheck. | abgeleitet |
| ModifyEverlastingFlightPvE(ref ActionSetting) | Settings of the action EverlastingFlightPvE: sets CreateConfig. | abgeleitet |
| ModifyEverlastingFlightPvP(ref ActionSetting) | Settings of the action EverlastingFlightPvP: sets CreateConfig. | abgeleitet |
| ModifyExodusPvE(ref ActionSetting) | Settings of the action ExodusPvE: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifyFesterPvE(ref ActionSetting) | Settings of the action FesterPvE: sets ActionCheck. | abgeleitet |
| ModifyFountainOfFirePvE(ref ActionSetting) | Settings of the action FountainOfFirePvE: sets ActionCheck. | abgeleitet |
| ModifyFountainOfFirePvP(ref ActionSetting) | Settings of the action FountainOfFirePvP: sets ActionCheck. | abgeleitet |
| ModifyGemshinePvE(ref ActionSetting) | Settings of the action GemshinePvE: changes nothing. | abgeleitet |
| ModifyLuxSolarisPvE(ref ActionSetting) | Settings of the action LuxSolarisPvE: sets StatusNeed, CreateConfig. | abgeleitet |
| ModifyLuxwavePvE(ref ActionSetting) | Settings of the action LuxwavePvE: changes nothing. | abgeleitet |
| ModifyMegaflarePvP(ref ActionSetting) | Settings of the action MegaflarePvP: sets CreateConfig. | abgeleitet |
| ModifyMountainBusterPvE(ref ActionSetting) | Settings of the action MountainBusterPvE: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifyMountainBusterPvP(ref ActionSetting) | Settings of the action MountainBusterPvP: sets CreateConfig, TargetStatusProvide, StatusProvide. | abgeleitet |
| ModifyNecrotizePvE(ref ActionSetting) | Settings of the action NecrotizePvE: sets ActionCheck. | abgeleitet |
| ModifyNecrotizePvP(ref ActionSetting) | Settings of the action NecrotizePvP: sets StatusProvide. | abgeleitet |
| ModifyOutburstPvE(ref ActionSetting) | Settings of the action OutburstPvE: sets ActionCheck. | abgeleitet |
| ModifyPainflarePvE(ref ActionSetting) | Settings of the action PainflarePvE: sets ActionCheck, UnlockedByQuestID. | abgeleitet |
| ModifyPhysickPvE(ref ActionSetting) | Settings of the action PhysickPvE: sets GCDSingleHeal. | abgeleitet |
| ModifyRadiantAegisPvE(ref ActionSetting) | Settings of the action RadiantAegisPvE: sets ActionCheck, StatusProvide, IsFriendly. | abgeleitet |
| ModifyRadiantAegisPvP(ref ActionSetting) | Settings of the action RadiantAegisPvP: sets StatusProvide. | abgeleitet |
| ModifyRekindlePvE(ref ActionSetting) | Settings of the action RekindlePvE: sets ActionCheck. | abgeleitet |
| ModifyResurrectionPvE(ref ActionSetting) | Settings of the action ResurrectionPvE: sets ActionCheck. | abgeleitet |
| ModifyRevelationPvE(ref ActionSetting) | Settings of the action RevelationPvE: sets CreateConfig. | abgeleitet |
| ModifyRubyCatastrophePvE(ref ActionSetting) | Settings of the action RubyCatastrophePvE: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifyRubyDisasterPvE(ref ActionSetting) | Settings of the action RubyDisasterPvE: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifyRubyOutburstPvE(ref ActionSetting) | Settings of the action RubyOutburstPvE: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifyRubyRitePvE(ref ActionSetting) | Settings of the action RubyRitePvE: sets ActionCheck. | abgeleitet |
| ModifyRubyRuinIiiPvE(ref ActionSetting) | Settings of the action RubyRuinIiiPvE: sets ActionCheck. | abgeleitet |
| ModifyRubyRuinIiPvE(ref ActionSetting) | Settings of the action RubyRuinIiPvE: sets ActionCheck. | abgeleitet |
| ModifyRubyRuinPvE(ref ActionSetting) | Settings of the action RubyRuinPvE: sets ActionCheck. | abgeleitet |
| ModifyRuinIiiPvE(ref ActionSetting) | Settings of the action RuinIiiPvE: sets UnlockedByQuestID, ActionCheck. | abgeleitet |
| ModifyRuinIiiPvP(ref ActionSetting) | Settings of the action RuinIiiPvP: changes nothing. | abgeleitet |
| ModifyRuinIiPvE(ref ActionSetting) | Settings of the action RuinIiPvE: sets UnlockedByQuestID, ActionCheck. | abgeleitet |
| ModifyRuinIvPvE(ref ActionSetting) | Settings of the action RuinIvPvE: sets StatusNeed, CreateConfig. | abgeleitet |
| ModifyRuinIvPvP(ref ActionSetting) | Settings of the action RuinIvPvP: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifyRuinPvE(ref ActionSetting) | Settings of the action RuinPvE: sets ActionCheck. | abgeleitet |
| ModifyScarletFlamePvE(ref ActionSetting) | Settings of the action ScarletFlamePvE: changes nothing. | abgeleitet |
| ModifySearingFlashPvE(ref ActionSetting) | Settings of the action SearingFlashPvE: sets StatusNeed, CreateConfig. | abgeleitet |
| ModifySearingLightPvE(ref ActionSetting) | Settings of the action SearingLightPvE: sets StatusProvide, StatusFromSelf, TargetType, ActionCheck, TimeToKillBefore, CreateConfig. | abgeleitet |
| ModifySlipstreamPvE(ref ActionSetting) | Settings of the action SlipstreamPvE: sets ActionCheck, StatusNeed, StatusProvide, CreateConfig. | abgeleitet |
| ModifySlipstreamPvP(ref ActionSetting) | Settings of the action SlipstreamPvP: sets CreateConfig, TargetStatusProvide. | abgeleitet |
| ModifySummonBahamutPvE(ref ActionSetting) | Settings of the action SummonBahamutPvE: sets ActionCheck, UnlockedByQuestID. | abgeleitet |
| ModifySummonBahamutPvP(ref ActionSetting) | Megaflare strikes the enemies around the place Demi-Bahamut appears at, so it goes where they stand. One is enough by default: a full gauge that waits for a third enemy charges no further (concept 25, "PvP: Limit Break", A1496). | 1× bestätigt |
| ModifySummonCarbunclePvE(ref ActionSetting) | Settings of the action SummonCarbunclePvE: sets ActionCheck. | abgeleitet |
| ModifySummonEmeraldPvE(ref ActionSetting) | Settings of the action SummonEmeraldPvE: sets StatusProvide, ActionCheck. | abgeleitet |
| ModifySummonGarudaIiPvE(ref ActionSetting) | Settings of the action SummonGarudaIiPvE: sets ActionCheck. | abgeleitet |
| ModifySummonGarudaPvE(ref ActionSetting) | Settings of the action SummonGarudaPvE: sets ActionCheck, UnlockedByQuestID. | abgeleitet |
| ModifySummonIfritIiPvE(ref ActionSetting) | Settings of the action SummonIfritIiPvE: sets ActionCheck. | abgeleitet |
| ModifySummonIfritPvE(ref ActionSetting) | Settings of the action SummonIfritPvE: sets ActionCheck, UnlockedByQuestID. | abgeleitet |
| ModifySummonPhoenixPvE(ref ActionSetting) | Settings of the action SummonPhoenixPvE: sets ActionCheck. | abgeleitet |
| ModifySummonRubyPvE(ref ActionSetting) | Settings of the action SummonRubyPvE: sets StatusProvide, ActionCheck. | abgeleitet |
| ModifySummonSolarBahamutPvE(ref ActionSetting) | Settings of the action SummonSolarBahamutPvE: sets ActionCheck, UnlockedByQuestID. | abgeleitet |
| ModifySummonTitanIiPvE(ref ActionSetting) | Settings of the action SummonTitanIiPvE: sets ActionCheck. | abgeleitet |
| ModifySummonTitanPvE(ref ActionSetting) | Settings of the action SummonTitanPvE: sets ActionCheck, UnlockedByQuestID. | abgeleitet |
| ModifySummonTopazPvE(ref ActionSetting) | Settings of the action SummonTopazPvE: sets ActionCheck, UnlockedByQuestID. | abgeleitet |
| ModifySunflarePvE(ref ActionSetting) | Settings of the action SunflarePvE: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifyTopazCatastrophePvE(ref ActionSetting) | Settings of the action TopazCatastrophePvE: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifyTopazDisasterPvE(ref ActionSetting) | Settings of the action TopazDisasterPvE: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifyTopazOutburstPvE(ref ActionSetting) | Settings of the action TopazOutburstPvE: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifyTopazRitePvE(ref ActionSetting) | Settings of the action TopazRitePvE: sets ActionCheck. | abgeleitet |
| ModifyTopazRuinIiiPvE(ref ActionSetting) | Settings of the action TopazRuinIiiPvE: sets ActionCheck. | abgeleitet |
| ModifyTopazRuinIiPvE(ref ActionSetting) | Settings of the action TopazRuinIiPvE: sets ActionCheck. | abgeleitet |
| ModifyTopazRuinPvE(ref ActionSetting) | Settings of the action TopazRuinPvE: sets ActionCheck. | abgeleitet |
| ModifyTridisasterPvE(ref ActionSetting) | Settings of the action TridisasterPvE: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifyUmbralFlarePvE(ref ActionSetting) | Settings of the action UmbralFlarePvE: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifyUmbralImpulsePvE(ref ActionSetting) | Settings of the action UmbralImpulsePvE: sets ActionCheck. | abgeleitet |
| ModifyWyrmwavePvE(ref ActionSetting) | Settings of the action WyrmwavePvE: changes nothing. | abgeleitet |
| MountainBusterPvEReady | = Service.GetAdjustedActionId(ActionID.AstralFlowPvE) == ActionID.MountainBusterPvE\_25836 | abgeleitet |
| NextBigSummonIsBurst | Is the next big summon the burst one - Solar Bahamut where it exists, Demi-Bahamut below? | 1× bestätigt |
| NoAttunement | = !RubyAttunement && !EmeraldAttunement && !TopazAttunement | abgeleitet |
| NoElementalSummon | = JobGauge.AttunementType == SummonAttunement.None && !InPhoenix && !InBahamut && !InSolarBahamut | abgeleitet |
| NoPrimalReady | = !IsIfritReady && !IsGarudaReady && !IsTitanReady | abgeleitet |
| Raise | = ResurrectionPvE | abgeleitet |
| ReturnSummon | = JobGauge.ReturnSummon | abgeleitet |
| RubyAttunement | = JobGauge.AttunementType == SummonAttunement.Ifrit && JobGauge.AttunementCount \> 0 | abgeleitet |
| SearingPhaseHeld(SearingPhase) | Was this phase occupied by a foreign Searing Light the last two times? | 1× bestätigt |
| SearingPhaseSeen(SearingPhase) | Was this phase occupied the last time - one sighting, not yet a pattern? For the rotation status, so the tester can see what the rule decides from. | 1× bestätigt |
| SummonPhoenixPvEReady | = Service.GetAdjustedActionId(ActionID.SummonBahamutPvE) == ActionID.SummonPhoenixPvE | abgeleitet |
| SummonTime | = SummonTimeRaw - DataCenter.DefaultGCDRemain | abgeleitet |
| SummonTimeEndAfter(float) | = SummonTime \<= time | abgeleitet |
| SummonTimeEndAfterGCD(uint, float) | = SummonTimeEndAfter(GCDTime(gcdCount, offset)) | abgeleitet |
| SummonTimeRaw | = JobGauge.SummonTimerRemaining / 1000f | abgeleitet |
| SummonTimerRemaining | = JobGauge.SummonTimerRemaining | abgeleitet |
| TitanActive | = JobGauge.AttunementType == SummonAttunement.Titan | abgeleitet |
| TopazAttunement | = JobGauge.AttunementType == SummonAttunement.Titan && JobGauge.AttunementCount \> 0 | abgeleitet |
| UpdateInfo() | Runs the base's update and then the record of the summon phases in which another Summoner's Searing Light was up. | beschrieben |
| UpdateSearingPhaseBook() | Keeps the phase book in combat and clears it outside. | beschrieben |
