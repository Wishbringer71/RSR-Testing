# Rotations.Healer.Scholar.ScholarRotation

<!-- Written by function_docs.py; changes here are overwritten. -->

Ein Typ aus Rotations.Healer.Scholar.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

## ScholarRotation

Base of the Scholar rotations: exposes the job gauge (Aetherflow, Fairy Gauge, Seraph timer), own statuses and button replacements, and sets the use conditions and targeting of the Scholar actions. (beschrieben)

[ScholarRotation.HealTarget.cs](../../RotationSolver/Rotations/Healer/Scholar/ScholarRotation.HealTarget.cs) · [ScholarRotation.PvP.cs](../../RotationSolver/Rotations/Healer/Scholar/ScholarRotation.PvP.cs) · [ScholarRotation.cs](../../RotationSolver/Rotations/Healer/Scholar/ScholarRotation.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AccessionReady | = Service.GetAdjustedActionId(ActionID.ConcitationPvE) == ActionID.AccessionPvE | abgeleitet |
| AnotherWithout(IReadOnlyList\<IBattleChara\>, IBattleChara, StatusID) | True when at least one living character other than the centre stands within the effect radius of Deployment Tactics (PvP) around it and lacks the given status applied by the player. | beschrieben |
| BiolysisPays | Whether Biolysis may go: strengthened by Recitation, or while Expedient, which grants it, stays away longer than the gap Biolysis leaves between its own damage and its recast. | 1× bestätigt |
| DisplayBaseStatus() | Draws the Scholar gauge values, fairy state, replaced spells, the current Excogitation target and the cooldown state of Recitation, Excogitation, Whispering Dawn and Fey Blessing as ImGui text. | beschrieben |
| FairyDismissed | = JobGauge.DismissedFairy \> 0 | abgeleitet |
| FairyGauge | = JobGauge.FairyGauge | abgeleitet |
| GroupHealOverTimeAnswers(int, float) | Whispering Dawn, while the fairy is out (concept 07, "Wann der Gruppen-HoT des Jobs die Reinigung ersetzt", A1371). | 1× bestätigt |
| HasAetherflow | = JobGauge.Aetherflow \> 0 | abgeleitet |
| HasDissipation | Has Dissipation. | 1× bestätigt |
| HasEmergencyTactics | Has EmergencyTactics. | 1× bestätigt |
| HasImpactImminent | Has Impact Imminent. | 1× bestätigt |
| HasRecitation | Has Recitation. | 1× bestätigt |
| ManifestationReady | = Service.GetAdjustedActionId(ActionID.AdloquiumPvE) == ActionID.ManifestationPvE | abgeleitet |
| MedicineType | = MedicineType.Mind | abgeleitet |
| ModifyAccessionPvE(ref ActionSetting) | Settings of the action AccessionPvE: sets ActionCheck, StatusProvide, StatusFromSelf, IsFriendly, CreateConfig. | abgeleitet |
| ModifyAccessionPvP(ref ActionSetting) | Settings of the action AccessionPvP: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifyAdloquiumPvE(ref ActionSetting) | Settings of the action AdloquiumPvE: sets StatusFromSelf, TargetStatusProvide, IsFriendly, GCDSingleHeal, UnlockedByQuestID. | abgeleitet |
| ModifyAdloquiumPvP(ref ActionSetting) | Settings of the action AdloquiumPvP: changes nothing. | abgeleitet |
| ModifyAetherflowPvE(ref ActionSetting) | Settings of the action AetherflowPvE: sets ActionCheck, IsFriendly. | abgeleitet |
| ModifyAetherpactPvE(ref ActionSetting) | Settings of the action AetherpactPvE: sets ActionCheck, UnlockedByQuestID. | abgeleitet |
| ModifyArtOfWarIiPvE(ref ActionSetting) | Settings of the action ArtOfWarIiPvE: sets CreateConfig. | abgeleitet |
| ModifyArtOfWarPvE(ref ActionSetting) | Settings of the action ArtOfWarPvE: sets CreateConfig. | abgeleitet |
| ModifyBanefulImpactionPvE(ref ActionSetting) | Settings of the action BanefulImpactionPvE: sets StatusNeed, CreateConfig. | abgeleitet |
| ModifyBioIiPvE(ref ActionSetting) | Settings of the action BioIiPvE: sets TargetStatusProvide, Dot, CreateConfig. | abgeleitet |
| ModifyBiolysisPvE(ref ActionSetting) | Settings of the action BiolysisPvE: sets TargetStatusProvide, Dot, CreateConfig. | abgeleitet |
| ModifyBiolysisPvP(ref ActionSetting) | Settings of the action BiolysisPvP: changes nothing. | abgeleitet |
| ModifyBioPvE(ref ActionSetting) | Settings of the action BioPvE: sets TargetStatusProvide, Dot, CreateConfig. | abgeleitet |
| ModifyBroilIiiPvE(ref ActionSetting) | Settings of the action BroilIiiPvE: changes nothing. | abgeleitet |
| ModifyBroilIiPvE(ref ActionSetting) | Settings of the action BroilIiPvE: changes nothing. | abgeleitet |
| ModifyBroilIvPvE(ref ActionSetting) | Settings of the action BroilIvPvE: changes nothing. | abgeleitet |
| ModifyBroilIvPvP(ref ActionSetting) | Settings of the action BroilIvPvP: changes nothing. | abgeleitet |
| ModifyBroilPvE(ref ActionSetting) | Settings of the action BroilPvE: sets UnlockedByQuestID. | abgeleitet |
| ModifyChainStratagemPvE(ref ActionSetting) | Settings of the action ChainStratagemPvE: sets ActionCheck, TargetStatusProvide, StatusFromSelf, CreateConfig, IsFriendly. | abgeleitet |
| ModifyChainStratagemPvP(ref ActionSetting) | Settings of the action ChainStratagemPvP: sets IsFriendly, IgnoreGuard. | abgeleitet |
| ModifyConcitationPvE(ref ActionSetting) | Settings of the action ConcitationPvE: sets StatusProvide, StatusFromSelf, IsFriendly, CreateConfig. | abgeleitet |
| ModifyConsolationPvE(ref ActionSetting) | Settings of the action ConsolationPvE: sets ActionCheck, IsFriendly. | abgeleitet |
| ModifyDeploymentTacticsPvE(ref ActionSetting) | Settings of the action DeploymentTacticsPvE: sets TargetType, UnlockedByQuestID, CreateConfig, ActionCheck. | abgeleitet |
| ModifyDeploymentTacticsPvP(ref ActionSetting) | Settings of the action DeploymentTacticsPvP: sets CreateConfig, IsFriendly, TargetStatusNeed. | abgeleitet |
| ModifyDissipationPvE(ref ActionSetting) | Settings of the action DissipationPvE: sets StatusProvide, ActionCheck, UnlockedByQuestID, IsFriendly. | abgeleitet |
| ModifyDissolveUnionPvE(ref ActionSetting) | Settings of the action DissolveUnionPvE: sets IsFriendly. | abgeleitet |
| ModifyEmergencyTacticsPvE(ref ActionSetting) | Settings of the action EmergencyTacticsPvE: sets StatusProvide, UnlockedByQuestID, IsFriendly, HealsWithNextGcd. | abgeleitet |
| ModifyEnergyDrainPvE(ref ActionSetting) | Settings of the action EnergyDrainPvE: sets ActionCheck. | abgeleitet |
| ModifyExcogitationPvE(ref ActionSetting) | Settings of the action ExcogitationPvE: sets ActionCheck. | abgeleitet |
| ModifyExpedientPvE(ref ActionSetting) | Settings of the action ExpedientPvE: sets StatusProvide, CreateConfig. | abgeleitet |
| ModifyExpedientPvP(ref ActionSetting) | Settings of the action ExpedientPvP: sets CreateConfig. | abgeleitet |
| ModifyFeyBlessingPvE(ref ActionSetting) | Settings of the action FeyBlessingPvE: sets ActionCheck, IsFriendly. | abgeleitet |
| ModifyFeyIlluminationPvE(ref ActionSetting) | Settings of the action FeyIlluminationPvE: sets ActionCheck, IsFriendly, CreateConfig. | abgeleitet |
| ModifyIndomitabilityPvE(ref ActionSetting) | Settings of the action IndomitabilityPvE: sets ActionCheck, UnlockedByQuestID, CreateConfig. | abgeleitet |
| ModifyLustratePvE(ref ActionSetting) | Settings of the action LustratePvE: sets ActionCheck, UnlockedByQuestID. | abgeleitet |
| ModifyManifestationPvE(ref ActionSetting) | Settings of the action ManifestationPvE: sets ActionCheck, TargetStatusProvide, StatusFromSelf, IsFriendly, GCDSingleHeal. | abgeleitet |
| ModifyPhysickPvE(ref ActionSetting) | Settings of the action PhysickPvE: sets IsFriendly, GCDSingleHeal. | abgeleitet |
| ModifyProtractionPvE(ref ActionSetting) | Settings of the action ProtractionPvE: sets StatusProvide. | abgeleitet |
| ModifyRecitationPvE(ref ActionSetting) | Settings of the action RecitationPvE: sets StatusProvide, IsFriendly. | abgeleitet |
| ModifyResurrectionPvE(ref ActionSetting) | Settings of the action ResurrectionPvE: sets IsFriendly, ActionCheck. | abgeleitet |
| ModifyRuinIiPvE(ref ActionSetting) | Settings of the action RuinIiPvE: changes nothing. | abgeleitet |
| ModifyRuinPvE(ref ActionSetting) | Settings of the action RuinPvE: changes nothing. | abgeleitet |
| ModifySacredSoilPvE(ref ActionSetting) | Settings of the action SacredSoilPvE: sets ActionCheck, UnlockedByQuestID, IsFriendly, CreateConfig. | abgeleitet |
| ModifySeraphicHaloPvP(ref ActionSetting) | Settings of the action SeraphicHaloPvP: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifySeraphicVeilPvP(ref ActionSetting) | Settings of the action SeraphicVeilPvP: sets CreateConfig. | abgeleitet |
| ModifySeraphismPvE(ref ActionSetting) | Settings of the action SeraphismPvE: sets ActionCheck, IsFriendly. | abgeleitet |
| ModifySeraphismPvP(ref ActionSetting) | Settings of the action SeraphismPvP: sets CreateConfig. | abgeleitet |
| ModifySuccorPvE(ref ActionSetting) | Settings of the action SuccorPvE: sets StatusFromSelf, StatusProvide, IsFriendly, UnlockedByQuestID, CreateConfig. | abgeleitet |
| ModifySummonEosPvE(ref ActionSetting) | Settings of the action SummonEosPvE: sets ActionCheck, IsFriendly. | abgeleitet |
| ModifySummonSeraphPvE(ref ActionSetting) | Settings of the action SummonSeraphPvE: sets ActionCheck, IsFriendly. | abgeleitet |
| ModifySummonSeraphPvP(ref ActionSetting) | Settings of the action SummonSeraphPvP: sets IsFriendly, CreateConfig. | abgeleitet |
| ModifyWhisperingDawnPvE(ref ActionSetting) | Settings of the action WhisperingDawnPvE: sets ActionCheck, IsFriendly, CreateConfig. | abgeleitet |
| Raise | = ResurrectionPvE | abgeleitet |
| SCHAetherFlowStacks | = JobGauge.Aetherflow | abgeleitet |
| SeraphTime | = SeraphTimeRaw - DataCenter.DefaultGCDRemain | abgeleitet |
| SeraphTimeRaw | = JobGauge.SeraphTimer / 1000f | abgeleitet |
| SingleTargetFiller() | Returns the potency of the best single-target filler at the player's current level (Ruin up to Broil IV), for DoT break-even checks. | beschrieben |
| SpreadsBiolysis | Whether another enemy stands in reach of Deployment Tactics around the target and does not carry the player's Biolysis. | beschrieben |
| SpreadsGalvanize | Whether the member carries the player's Galvanize and another in reach of Deployment Tactics around him does not. | beschrieben |
| WithoutGalvanize | Whether the member lacks the player's Galvanize. | beschrieben |
