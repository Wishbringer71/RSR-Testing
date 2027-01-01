# Rotations.Melee.Samurai.SamuraiRotation

<!-- Written by function_docs.py; changes here are overwritten. -->

Ein Typ aus Rotations.Melee.Samurai.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

## SamuraiRotation

Base class of all Samurai rotations: Sen, Kenki and Kaeshi gauge, buff times, ready checks, and the settings of every PvE and PvP action of the job. (**verlässlich**)

[SamuraiRotation.PvP.cs](../../RotationSolver/Rotations/Melee/Samurai/SamuraiRotation.PvP.cs) · [SamuraiRotation.Universal.cs](../../RotationSolver/Rotations/Melee/Samurai/SamuraiRotation.Universal.cs) · [SamuraiRotation.cs](../../RotationSolver/Rotations/Melee/Samurai/SamuraiRotation.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| ChitenPays() | Hissatsu: Chiten strikes back and marks with Kuzushi only who hits the player: it goes while an enemy has him as his target. | 1× bestätigt |
| DisplayBaseStatus() | Draws the Samurai's debug lines: Sen, Kenki, meditation stacks, Kaeshi, the two buffs and which Iaijutsu and Tsubame-gaeshi actions are ready. | beschrieben |
| FugetsuOrFukaEndsFirst | Names the buff with less time left, "Fugetsu" or "Fuka", or "Equal"; null unless both are up. The Samurai area combo renews the named one first. | beschrieben |
| FugetsuTime | = StatusHelper.PlayerStatusTime(true, StatusID.Fugetsu) | abgeleitet |
| FukaTime | = StatusHelper.PlayerStatusTime(true, StatusID.Fuka) | abgeleitet |
| HasFlower | = StatusHelper.PlayerHasStatus(true, StatusID.Fuka) | abgeleitet |
| HasFugetsu | = StatusHelper.PlayerHasStatus(true, StatusID.Fugetsu) | abgeleitet |
| HasFugetsuAndFuka | = HasFugetsu && HasFuka | abgeleitet |
| HasFuka | = StatusHelper.PlayerHasStatus(true, StatusID.Fuka) | abgeleitet |
| HasGetsu | = JobGauge.HasGetsu | abgeleitet |
| HasKa | = JobGauge.HasKa | abgeleitet |
| HasKaitenPvP | = StatusHelper.PlayerHasStatus(true, StatusID.Kaiten\_3201) | abgeleitet |
| HasMeikyoShisui | = StatusHelper.PlayerHasStatus(true, StatusID.MeikyoShisui) | abgeleitet |
| HasMoon | = StatusHelper.PlayerHasStatus(true, StatusID.Fugetsu) | abgeleitet |
| HasOgiNamikiri | = StatusHelper.PlayerHasStatus(true, StatusID.OgiNamikiriReady) | abgeleitet |
| HasSetsu | = JobGauge.HasSetsu | abgeleitet |
| HasTendo | = StatusHelper.PlayerHasStatus(true, StatusID.Tendo) | abgeleitet |
| HasTsubamegaeshiReady | = StatusHelper.PlayerHasStatus(true, StatusID.Tsubamegaeshi) | abgeleitet |
| HasZanshinReady | = StatusHelper.PlayerHasStatus(true, StatusID.ZanshinReady\_3855) | abgeleitet |
| HasZanshinReady1318 | = StatusHelper.PlayerHasStatus(true, StatusID.ZanshinReady) | abgeleitet |
| HiganbanaReady | = Service.GetAdjustedActionId(ActionID.IaijutsuPvE) == ActionID.HiganbanaPvE | abgeleitet |
| IsBursting() | = StatusHelper.PlayerHasStatus(true, StatusID.Fugetsu) && StatusHelper.PlayerHasStatus(true, StatusID.Fuka) | abgeleitet |
| IsMoonTimeLessThanFlower | = StatusHelper.PlayerStatusTime(true, StatusID.Fugetsu) \< StatusHelper.PlayerStatusTime(true, StatusID.Fuka) | abgeleitet |
| Kaeshi | = JobGauge.Kaeshi | abgeleitet |
| KaeshiGokenReady | = Service.GetAdjustedActionId(ActionID.TsubamegaeshiPvE) == ActionID.KaeshiGokenPvE | abgeleitet |
| KaeshiNamikiriReady | = Service.GetAdjustedActionId(ActionID.OgiNamikiriPvE) == ActionID.KaeshiNamikiriPvE | abgeleitet |
| KaeshiSetsugekkaReady | = Service.GetAdjustedActionId(ActionID.TsubamegaeshiPvE) == ActionID.KaeshiSetsugekkaPvE | abgeleitet |
| Kenki | = JobGauge.Kenki | abgeleitet |
| KenkiIsSpent | Whether RSR spends Kenki as fast as the combos bring it: that is Hissatsu: Shinten. Senei, Guren and Zanshin take it once or twice a minute (concept 14, "Alle Jobs: warten auf eine Aktion, die RSR nicht drückt", A1858). | beschrieben |
| MedicineType | = MedicineType.Strength | abgeleitet |
| MeditationStacks | = JobGauge.MeditationStacks | abgeleitet |
| MidareSetsugekkaReady | = Service.GetAdjustedActionId(ActionID.IaijutsuPvE) == ActionID.MidareSetsugekkaPvE | abgeleitet |
| MineuchiIsBackForChiten() | Whether Mineuchi may go on a target without Kuzushi: Chiten is over and recharges for at least as long as Mineuchi itself, so it is back for the next mark (concept 25, "PvP: Jobs", A1500). | 1× bestätigt |
| ModifyEnpiPvE(ref ActionSetting) | Settings of the action EnpiPvE: sets SpecialType. | abgeleitet |
| ModifyFugaPvE(ref ActionSetting) | Settings of the action FugaPvE: sets ActionCheck, CapOnlyWhileSpent(ref setting, static () =\> KenkiIsSpent), CreateConfig. | abgeleitet |
| ModifyFukoPvE(ref ActionSetting) | Settings of the action FukoPvE: sets ActionCheck, CapOnlyWhileSpent(ref setting, static () =\> KenkiIsSpent), CreateConfig. | abgeleitet |
| ModifyGekkoPvE(ref ActionSetting) | Settings of the action GekkoPvE: sets ComboIds, ActionCheck, CapOnlyWhileSpent(ref setting, static () =\> KenkiIsSpent). | abgeleitet |
| ModifyGekkoPvP(ref ActionSetting) | Settings of the action GekkoPvP: sets MPOverride, ActionCheck, ComboIds. | abgeleitet |
| ModifyGyofuPvE(ref ActionSetting) | Settings of the action GyofuPvE: sets ActionCheck, CapOnlyWhileSpent(ref setting, static () =\> KenkiIsSpent). | abgeleitet |
| ModifyHagakurePvE(ref ActionSetting) | Settings of the action HagakurePvE: sets ActionCheck, IsFriendly. | abgeleitet |
| ModifyHakazePvE(ref ActionSetting) | Settings of the action HakazePvE: sets ActionCheck, CapOnlyWhileSpent(ref setting, static () =\> KenkiIsSpent). | abgeleitet |
| ModifyHiganbanaPvE(ref ActionSetting) | Settings of the action HiganbanaPvE: sets ActionCheck, TargetStatusProvide, CreateConfig. | abgeleitet |
| ModifyHissatsuChitenPvP(ref ActionSetting) | Settings of the action HissatsuChitenPvP: changes nothing. | abgeleitet |
| ModifyHissatsuGurenPvE(ref ActionSetting) | Settings of the action HissatsuGurenPvE: sets ActionCheck, UnlockedByQuestID, CreateConfig. | abgeleitet |
| ModifyHissatsuGyotenPvE(ref ActionSetting) | Settings of the action HissatsuGyotenPvE: sets SpecialType, ActionCheck, CreateConfig. | abgeleitet |
| ModifyHissatsuKyutenPvE(ref ActionSetting) | Settings of the action HissatsuKyutenPvE: sets ActionCheck. | abgeleitet |
| ModifyHissatsuSeneiPvE(ref ActionSetting) | Settings of the action HissatsuSeneiPvE: sets ActionCheck. | abgeleitet |
| ModifyHissatsuShintenPvE(ref ActionSetting) | Settings of the action HissatsuShintenPvE: sets ActionCheck. | abgeleitet |
| ModifyHissatsuSotenPvP(ref ActionSetting) | Settings of the action HissatsuSotenPvP: sets StatusProvide, SpecialType, CreateConfig. | abgeleitet |
| ModifyHissatsuYatenPvE(ref ActionSetting) | Settings of the action HissatsuYatenPvE: sets ActionCheck, SpecialType, BackstepDistance. | abgeleitet |
| ModifyHyosetsuPvP(ref ActionSetting) | Settings of the action HyosetsuPvP: sets ActionCheck, StatusNeed, IsFriendly, MPOverride, CreateConfig. | abgeleitet |
| ModifyIaijutsuPvE(ref ActionSetting) | Settings of the action IaijutsuPvE: changes nothing. | abgeleitet |
| ModifyIkishotenPvE(ref ActionSetting) | Settings of the action IkishotenPvE: sets StatusProvide, ActionCheck, IsFriendly. | abgeleitet |
| ModifyJinpuPvE(ref ActionSetting) | Settings of the action JinpuPvE: sets ActionCheck, CapOnlyWhileSpent(ref setting, static () =\> KenkiIsSpent), ComboIds. | abgeleitet |
| ModifyKaeshiGokenPvE(ref ActionSetting) | Settings of the action KaeshiGokenPvE: sets StatusNeed, IsFriendly, CreateConfig. | abgeleitet |
| ModifyKaeshiNamikiriPvE(ref ActionSetting) | Settings of the action KaeshiNamikiriPvE: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifyKaeshiNamikiriPvP(ref ActionSetting) | Settings of the action KaeshiNamikiriPvP: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifyKaeshiSetsugekkaPvE(ref ActionSetting) | Settings of the action KaeshiSetsugekkaPvE: sets StatusNeed. | abgeleitet |
| ModifyKashaPvE(ref ActionSetting) | Settings of the action KashaPvE: sets ActionCheck, CapOnlyWhileSpent(ref setting, static () =\> KenkiIsSpent), ComboIds. | abgeleitet |
| ModifyKashaPvP(ref ActionSetting) | Settings of the action KashaPvP: sets MPOverride, ActionCheck, ComboIds. | abgeleitet |
| ModifyMangetsuPvE(ref ActionSetting) | Settings of the action MangetsuPvE: sets ComboIds, ActionCheck, CapOnlyWhileSpent(ref setting, static () =\> KenkiIsSpent), CreateConfig. | abgeleitet |
| ModifyMangetsuPvP(ref ActionSetting) | Settings of the action MangetsuPvP: sets ActionCheck, StatusNeed, IsFriendly, ComboIds, MPOverride, CreateConfig. | abgeleitet |
| ModifyMeditatePvE(ref ActionSetting) | Settings of the action MeditatePvE: sets UnlockedByQuestID, ActionCheck, IsFriendly. | abgeleitet |
| ModifyMeikyoShisuiPvE(ref ActionSetting) | Settings of the action MeikyoShisuiPvE: sets StatusProvide, CreateConfig, IsFriendly, RaisesOwnDamage. | abgeleitet |
| ModifyMeikyoShisuiPvP(ref ActionSetting) | Settings of the action MeikyoShisuiPvP: sets IsFriendly, ActionCheck. | abgeleitet |
| ModifyMidareSetsugekkaPvE(ref ActionSetting) | Settings of the action MidareSetsugekkaPvE: sets ActionCheck. | abgeleitet |
| ModifyMineuchiPvP(ref ActionSetting) | Settings of the action MineuchiPvP: sets TargetStatusNeed. | abgeleitet |
| ModifyOgiNamikiriPvE(ref ActionSetting) | Settings of the action OgiNamikiriPvE: sets StatusNeed, ActionCheck, CreateConfig. | abgeleitet |
| ModifyOgiNamikiriPvP(ref ActionSetting) | Settings of the action OgiNamikiriPvP: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifyOkaPvE(ref ActionSetting) | Settings of the action OkaPvE: sets ComboIds, ActionCheck, CapOnlyWhileSpent(ref setting, static () =\> KenkiIsSpent), CreateConfig. | abgeleitet |
| ModifyOkaPvP(ref ActionSetting) | Settings of the action OkaPvP: sets ActionCheck, StatusNeed, ComboIds, IsFriendly, MPOverride, CreateConfig. | abgeleitet |
| ModifyShifuPvE(ref ActionSetting) | Settings of the action ShifuPvE: sets ActionCheck, CapOnlyWhileSpent(ref setting, static () =\> KenkiIsSpent), ComboIds. | abgeleitet |
| ModifyShohaPvE(ref ActionSetting) | Settings of the action ShohaPvE: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifyTendoGokenPvE(ref ActionSetting) | Settings of the action TendoGokenPvE: sets ActionCheck, StatusNeed, IsFriendly, CreateConfig. | abgeleitet |
| ModifyTendoKaeshiGokenPvE(ref ActionSetting) | Settings of the action TendoKaeshiGokenPvE: sets StatusNeed, IsFriendly, CreateConfig. | abgeleitet |
| ModifyTendoKaeshiSetsugekkaPvE(ref ActionSetting) | Settings of the action TendoKaeshiSetsugekkaPvE: sets StatusNeed. | abgeleitet |
| ModifyTendoKaeshiSetsugekkaPvP(ref ActionSetting) | Settings of the action TendoKaeshiSetsugekkaPvP: sets ActionCheck. | abgeleitet |
| ModifyTendoSetsugekkaPvE(ref ActionSetting) | Settings of the action TendoSetsugekkaPvE: sets ActionCheck, StatusProvide, StatusNeed. | abgeleitet |
| ModifyTendoSetsugekkaPvP(ref ActionSetting) | Settings of the action TendoSetsugekkaPvP: sets ActionCheck, MPOverride. | abgeleitet |
| ModifyTengentsuPvE(ref ActionSetting) | Settings of the action TengentsuPvE: sets StatusProvide, IsFriendly, TargetType. | abgeleitet |
| ModifyTenkaGokenPvE(ref ActionSetting) | Settings of the action TenkaGokenPvE: sets ActionCheck, IsFriendly, CreateConfig. | abgeleitet |
| ModifyThirdEyePvE(ref ActionSetting) | Settings of the action ThirdEyePvE: sets StatusProvide, IsFriendly, TargetType. | abgeleitet |
| ModifyTsubamegaeshiPvE(ref ActionSetting) | Settings of the action TsubamegaeshiPvE: changes nothing. | abgeleitet |
| ModifyYukikazePvE(ref ActionSetting) | Settings of the action YukikazePvE: sets ComboIds, ActionCheck, CapOnlyWhileSpent(ref setting, static () =\> KenkiIsSpent). | abgeleitet |
| ModifyYukikazePvP(ref ActionSetting) | Settings of the action YukikazePvP: sets MPOverride, ActionCheck. | abgeleitet |
| ModifyZanshinPvE(ref ActionSetting) | Settings of the action ZanshinPvE: sets StatusNeed, ActionCheck, CreateConfig. | abgeleitet |
| ModifyZanshinPvP(ref ActionSetting) | Settings of the action ZanshinPvP: sets ActionCheck, MPOverride, CreateConfig. | abgeleitet |
| ModifyZantetsukenPvP(ref ActionSetting) | Settings of the action ZantetsukenPvP: sets TargetStatusNeed, CanTarget. | abgeleitet |
| SenCount | Returns how many of the three Sen (Getsu, Setsu, Ka) are held, 0 to 3. | beschrieben |
| TendoGokenReady | = Service.GetAdjustedActionId(ActionID.IaijutsuPvE) == ActionID.TendoGokenPvE | abgeleitet |
| TendoKaeshiGokenReady | = Service.GetAdjustedActionId(ActionID.TsubamegaeshiPvE) == ActionID.TendoKaeshiGokenPvE | abgeleitet |
| TendoKaeshiSetsugekkaReady | = Service.GetAdjustedActionId(ActionID.TsubamegaeshiPvE) == ActionID.TendoKaeshiSetsugekkaPvE | abgeleitet |
| TendoSetsugekkaReady | = Service.GetAdjustedActionId(ActionID.IaijutsuPvE) == ActionID.TendoSetsugekkaPvE | abgeleitet |
| TenkaGokenReady | = Service.GetAdjustedActionId(ActionID.IaijutsuPvE) == ActionID.TenkaGokenPvE | abgeleitet |
| TsubamegaeshiActionReady | = Service.GetAdjustedActionId(ActionID.TsubamegaeshiPvE) != ActionID.TsubamegaeshiPvE | abgeleitet |
| WillFugetsuEnd | = StatusHelper.PlayerWillStatusEnd(5, true, StatusID.Fugetsu) | abgeleitet |
| WillFukaEnd | = StatusHelper.PlayerWillStatusEnd(5, true, StatusID.Fuka) | abgeleitet |
