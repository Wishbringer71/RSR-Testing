# Rotations.Melee.Samurai

<!-- Written by function_docs.py; changes here are overwritten. -->

Basisklasse des Jobs Samurai mit seinen Aktionen und die Rotationen für ihn.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

## SAM_DefaultPvP

Rotation "Default PVP". (abgeleitet)

[SAM_Default.PVP.cs](../../RotationSolver/Rotations/Melee/Samurai/SAM_Default.PVP.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AttackAbility(IAction, out IAction?) | Asks in this order: HissatsuSotenPvP, ZanshinPvP, MineuchiPvP, HissatsuChitenPvP, MeikyoShisuiPvP, base.AttackAbility(). | abgeleitet |
| DefenseSingleAbility(IAction, out IAction?) | Asks in this order: HissatsuChitenPvP, base.DefenseSingleAbility(). | abgeleitet |
| EmergencyAbility(IAction, out IAction?) | Asks in this order: MeikyoShisuiPvP, BloodbathPvP, SwiftPvP, SmitePvP, HissatsuSotenPvP, base.EmergencyAbility(). | abgeleitet |
| GeneralGCD(out IAction?) | Asks in this order: TendoKaeshiSetsugekkaPvP, TendoSetsugekkaPvP, KaeshiNamikiriPvP, OgiNamikiriPvP, HyosetsuPvP, MangetsuPvP, OkaPvP, KashaPvP, GekkoPvP, YukikazePvP, base.GeneralGCD(). | abgeleitet |

## SAM_Reborn

Rotation "Reborn". (abgeleitet)

[SAM_Reborn.Universal.cs](../../RotationSolver/Rotations/Melee/Samurai/SAM_Reborn.Universal.cs) · [SAM_Reborn.cs](../../RotationSolver/Rotations/Melee/Samurai/SAM_Reborn.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AoeComboReaches | Whether the pack calls for the AoE path: as many enemies within the AoE combo's radius as its AoE count asks, the set and threshold its own targeting uses - one setting moves both (A391). | 1× bestätigt |
| AttackAbility(IAction, out IAction?) | Asks in this order: MeikyoShisuiPvE, ZanshinPvE, ShohaPvE, IkishotenPvE, HissatsuGurenPvE, HissatsuSeneiPvE, HissatsuKyutenPvE, HissatsuShintenPvE, base.AttackAbility(). | abgeleitet |
| BurstMedicineWindow | = HasOgiNamikiri \|\| HasZanshinReady \|\| (!OgiNamikiriPvE.EnoughLevel && GroupBurstWindow) | abgeleitet |
| CountDownAction(float) | Returns Meikyo Shisui once the seconds left reach the MeikyoShisuiCountdown setting, then True North in the last seconds, otherwise the base choice. | beschrieben |
| DefenseAreaAbility(IAction, out IAction?) | Asks in this order: FeintPvE, TengentsuPvE, ThirdEyePvE, base.DefenseAreaAbility(). | abgeleitet |
| DefenseSingleAbility(IAction, out IAction?) | Asks in this order: FeintPvE, TengentsuPvE, ThirdEyePvE, base.DefenseSingleAbility(). | abgeleitet |
| GeneralGCD(out IAction?) | Asks in this order: UseOgiAndHiganbana(), UseAoeFinishers(), UseAoeCombo(), UseSetsugekka(), UseSingleTargetFinishers(), UseSingleTargetBuffs(), UseComboStarters(), UseMeditateInPause(), base.GeneralGCD(). | abgeleitet |
| HealSingleAbility(IAction, out IAction?) | Asks in this order: SecondWindPvE, BloodbathPvE, base.HealSingleAbility(). | abgeleitet |
| HiganbanaComes | Checks whether Higanbana may go on the enemy you attack: not on several enemies under that option, nor, outside high-end duties, on one that falls before it pays. | beschrieben |
| MoveBackAbility(IAction, out IAction?) | Asks in this order: HissatsuYatenPvE, base.MoveBackAbility(). | abgeleitet |
| MoveForwardAbility(IAction, out IAction?) | Asks in this order: HissatsuGyotenPvE, base.MoveForwardAbility(). | abgeleitet |
| ProtectiveAbility(IAction, out IAction?) | Asks in this order: TengentsuPvE, ThirdEyePvE, base.ProtectiveAbility(). | abgeleitet |
| UseAoeCombo(out IAction?) | Asks in this order: MangetsuPvE, OkaPvE, MangetsuPvE, OkaPvE, MangetsuPvE, OkaPvE, FukoPvE, FugaPvE. | abgeleitet |
| UseAoeFinishers(out IAction?) | Asks in this order: KaeshiNamikiriPvE, TendoKaeshiSetsugekkaPvE, KaeshiSetsugekkaPvE, TendoSetsugekkaPvE, MidareSetsugekkaPvE, HagakurePvE, TendoSetsugekkaPvE, MidareSetsugekkaPvE, OgiNamikiriPvE, TendoKaeshiGokenPvE, TendoGokenPvE … | abgeleitet |
| UseComboStarters(out IAction?) | Asks in this order: HakazePvE, EnpiPvE, YukikazePvE. | abgeleitet |
| UseMeditateInPause(out IAction?) | A pause in the fight (no hostile within 25 yalms) is a GCD with nothing to strike. | 1× bestätigt |
| UseOgiAndHiganbana(out IAction?) | Asks in this order: OgiNamikiriPvE, HiganbanaPvE. | abgeleitet |
| UseSetsugekka(out IAction?) | Asks in this order: TendoSetsugekkaPvE, MidareSetsugekkaPvE, KaeshiSetsugekkaPvE, TendoKaeshiSetsugekkaPvE. | abgeleitet |
| UseSingleTargetBuffs(out IAction?) | Asks in this order: JinpuPvE, ShifuPvE, JinpuPvE, ShifuPvE, JinpuPvE, ShifuPvE, JinpuPvE, ShifuPvE, JinpuPvE, ShifuPvE. | abgeleitet |
| UseSingleTargetFinishers(out IAction?) | Asks in this order: GekkoPvE, KashaPvE, YukikazePvE, GekkoPvE, KashaPvE. | abgeleitet |

## SAM_Reborn.STtoAOEStrategy

One of Hagakure, Setsugekka. (abgeleitet)

[SAM_Reborn.cs](../../RotationSolver/Rotations/Melee/Samurai/SAM_Reborn.cs)

## SamuraiRotation

Base class of all Samurai rotations: Sen, Kenki and Kaeshi gauge, buff times, ready checks, and the settings of every PvE and PvP action of the job. (**verlässlich**)

[SamuraiRotation.PvP.cs](../../RotationSolver/Rotations/Melee/Samurai/SamuraiRotation.PvP.cs) · [SamuraiRotation.cs](../../RotationSolver/Rotations/Melee/Samurai/SamuraiRotation.cs)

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
| MedicineType | = MedicineType.Strength | abgeleitet |
| MeditationStacks | = JobGauge.MeditationStacks | abgeleitet |
| MidareSetsugekkaReady | = Service.GetAdjustedActionId(ActionID.IaijutsuPvE) == ActionID.MidareSetsugekkaPvE | abgeleitet |
| MineuchiIsBackForChiten() | Whether Mineuchi may go on a target without Kuzushi: Chiten is over and recharges for at least as long as Mineuchi itself, so it is back for the next mark (concept 25, "PvP: Jobs", A1500). | 1× bestätigt |
| ModifyEnpiPvE(ref ActionSetting) | Settings of the action EnpiPvE: sets SpecialType. | abgeleitet |
| ModifyFugaPvE(ref ActionSetting) | Settings of the action FugaPvE: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifyFukoPvE(ref ActionSetting) | Settings of the action FukoPvE: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifyGekkoPvE(ref ActionSetting) | Settings of the action GekkoPvE: sets ComboIds, ActionCheck. | abgeleitet |
| ModifyGekkoPvP(ref ActionSetting) | Settings of the action GekkoPvP: sets MPOverride, ActionCheck, ComboIds. | abgeleitet |
| ModifyGyofuPvE(ref ActionSetting) | Settings of the action GyofuPvE: sets ActionCheck. | abgeleitet |
| ModifyHagakurePvE(ref ActionSetting) | Settings of the action HagakurePvE: sets ActionCheck, IsFriendly. | abgeleitet |
| ModifyHakazePvE(ref ActionSetting) | Settings of the action HakazePvE: sets ActionCheck. | abgeleitet |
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
| ModifyJinpuPvE(ref ActionSetting) | Settings of the action JinpuPvE: sets ActionCheck, ComboIds. | abgeleitet |
| ModifyKaeshiGokenPvE(ref ActionSetting) | Settings of the action KaeshiGokenPvE: sets StatusNeed, IsFriendly, CreateConfig. | abgeleitet |
| ModifyKaeshiNamikiriPvE(ref ActionSetting) | Settings of the action KaeshiNamikiriPvE: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifyKaeshiNamikiriPvP(ref ActionSetting) | Settings of the action KaeshiNamikiriPvP: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifyKaeshiSetsugekkaPvE(ref ActionSetting) | Settings of the action KaeshiSetsugekkaPvE: sets StatusNeed. | abgeleitet |
| ModifyKashaPvE(ref ActionSetting) | Settings of the action KashaPvE: sets ActionCheck, ComboIds. | abgeleitet |
| ModifyKashaPvP(ref ActionSetting) | Settings of the action KashaPvP: sets MPOverride, ActionCheck, ComboIds. | abgeleitet |
| ModifyMangetsuPvE(ref ActionSetting) | Settings of the action MangetsuPvE: sets ComboIds, ActionCheck, CreateConfig. | abgeleitet |
| ModifyMangetsuPvP(ref ActionSetting) | Settings of the action MangetsuPvP: sets ActionCheck, StatusNeed, IsFriendly, ComboIds, MPOverride, CreateConfig. | abgeleitet |
| ModifyMeditatePvE(ref ActionSetting) | Settings of the action MeditatePvE: sets UnlockedByQuestID, ActionCheck, IsFriendly. | abgeleitet |
| ModifyMeikyoShisuiPvE(ref ActionSetting) | Settings of the action MeikyoShisuiPvE: sets StatusProvide, CreateConfig, IsFriendly, RaisesOwnDamage. | abgeleitet |
| ModifyMeikyoShisuiPvP(ref ActionSetting) | Settings of the action MeikyoShisuiPvP: sets IsFriendly, ActionCheck. | abgeleitet |
| ModifyMidareSetsugekkaPvE(ref ActionSetting) | Settings of the action MidareSetsugekkaPvE: sets ActionCheck. | abgeleitet |
| ModifyMineuchiPvP(ref ActionSetting) | Settings of the action MineuchiPvP: sets TargetStatusNeed. | abgeleitet |
| ModifyOgiNamikiriPvE(ref ActionSetting) | Settings of the action OgiNamikiriPvE: sets StatusNeed, ActionCheck, CreateConfig. | abgeleitet |
| ModifyOgiNamikiriPvP(ref ActionSetting) | Settings of the action OgiNamikiriPvP: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifyOkaPvE(ref ActionSetting) | Settings of the action OkaPvE: sets ComboIds, ActionCheck, CreateConfig. | abgeleitet |
| ModifyOkaPvP(ref ActionSetting) | Settings of the action OkaPvP: sets ActionCheck, StatusNeed, ComboIds, IsFriendly, MPOverride, CreateConfig. | abgeleitet |
| ModifyShifuPvE(ref ActionSetting) | Settings of the action ShifuPvE: sets ActionCheck, ComboIds. | abgeleitet |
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
| ModifyYukikazePvE(ref ActionSetting) | Settings of the action YukikazePvE: sets ComboIds, ActionCheck. | abgeleitet |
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
