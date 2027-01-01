# Rotations.Melee.Ninja.NinjaRotation

<!-- Written by function_docs.py; changes here are overwritten. -->

Ein Typ aus Rotations.Melee.Ninja.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

## NinjaRotation

Provides the Ninja base for rotations: gauge values, mudra and replaced-action checks, area against single-target choices by potency, and the settings of its PvE and PvP actions. (beschrieben)

[NinjaRotation.PvP.cs](../../RotationSolver/Rotations/Melee/Ninja/NinjaRotation.PvP.cs) · [NinjaRotation.Universal.cs](../../RotationSolver/Rotations/Melee/Ninja/NinjaRotation.Universal.cs) · [NinjaRotation.cs](../../RotationSolver/Rotations/Melee/Ninja/NinjaRotation.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| DeathfrogMediumPvEReady | = Service.GetAdjustedActionId(ActionID.HellfrogMediumPvE) == ActionID.DeathfrogMediumPvE | abgeleitet |
| DefenseAreaAbility(IAction, out IAction?) | As CustomRotation.DefenseAreaAbility: The ability that defends an area. Asks in this order, each under conditions of its own: UseFeint(), base.DefenseAreaAbility(). | Auszug |
| DefenseSingleAbility(IAction, out IAction?) | As CustomRotation.DefenseSingleAbility: The ability that defends a single character. Asks in this order, each under conditions of its own: ShadeShiftPvE, UseFeint(), base.DefenseSingleAbility(). | Auszug |
| DisplayBaseStatus() | Draws the Ninja's debug lines: Ninki, Kazematoi, burst windows, Raiju stacks and which ninjutsu and follow-up actions are ready. | beschrieben |
| DokumoriRunsOver | Whether the 40 Ninki of Dokumori would run over a gauge Bhavacakra spends, Hellfrog Medium before Bhavacakra is learned (A1866). With the spender switched off it goes at any Ninki. | beschrieben |
| DotonOutlived | Whether the enemies live through Doton's duration, its tooltip's "Duration": The Balance, Ninja Basic Guide, "Use on 2+ targets if targets remain in it for the full duration". | 1× bestätigt |
| DotonPvEReady | = Service.GetAdjustedActionId(ActionID.NinjutsuPvE) == ActionID.DotonPvE | abgeleitet |
| FumaShurikenPays(out IAction?) | Fuma Shuriken hits little harder than the combo and is all that reaches a target at range: with someone in melee reach it goes only where a charge would be lost, or to finish. | 1× bestätigt |
| FumaShurikenPvEReady | = Service.GetAdjustedActionId(ActionID.NinjutsuPvE) == ActionID.FumaShurikenPvE | abgeleitet |
| GokaMekkyakuPvEReady | = Service.GetAdjustedActionId(ActionID.NinjutsuPvE) == ActionID.GokaMekkyakuPvE | abgeleitet |
| GokaOutdamagesHyosho(bool) | Whether Kassatsu's ninjutsu should be Goka Mekkyaku rather than Hyosho Ranryu: Goka on the enemies its own target selection reaches deals more than Hyosho on one (Kassatsu raises both alike). | 1× bestätigt |
| HasDoton | = StatusHelper.PlayerHasStatus(true, StatusID.Doton) | abgeleitet |
| HasHidden | = StatusHelper.PlayerHasStatus(true, StatusID.Hidden\_1316) | abgeleitet |
| HasJin | Is enough level for Jin | 1× bestätigt |
| HasKassatsu | = StatusHelper.PlayerHasStatus(true, StatusID.Kassatsu) | abgeleitet |
| HasPhantomKamaitachi | = StatusHelper.PlayerHasStatus(true, StatusID.PhantomKamaitachiReady) | abgeleitet |
| HasRaijuReady | = StatusHelper.PlayerHasStatus(true, StatusID.RaijuReady) | abgeleitet |
| HasTenChiJin | = StatusHelper.PlayerHasStatus(true, StatusID.TenChiJin) | abgeleitet |
| HellfrogOutdamagesBhavacakra(int) | Whether Hellfrog Medium (Deathfrog Medium under Higi) on targets enemies deals more than Bhavacakra (Zesho Meppo) on one - raised under Meisui to the figure its tooltip names. | 1× bestätigt |
| HutonPvEReady | = Service.GetAdjustedActionId(ActionID.NinjutsuPvE) == ActionID.HutonPvE | abgeleitet |
| HyoshoRanryuPvEReady | = Service.GetAdjustedActionId(ActionID.NinjutsuPvE) == ActionID.HyoshoRanryuPvE | abgeleitet |
| HyotonPvEReady | = Service.GetAdjustedActionId(ActionID.NinjutsuPvE) == ActionID.HyotonPvE | abgeleitet |
| InMug | Determines if Mug is in its effective period. | 1× bestätigt |
| InTrickAttack | Determines if Trick Attack is in its effective period. | **verlässlich** |
| IsBursting() | Returns true while InTrickAttack holds, the window after Trick Attack or Kunai's Bane; read by the phantom actions as the job's burst window. | beschrieben |
| IsExecutingMudra | = StatusHelper.PlayerHasStatus(true, StatusID.Mudra) \|\| StatusHelper.PlayerHasStatus(true, StatusID.TenChiJin) | abgeleitet |
| IsHidden | = StatusHelper.PlayerHasStatus(true, StatusID.Hidden) | abgeleitet |
| IsShadowWalking | = StatusHelper.PlayerHasStatus(true, StatusID.ShadowWalker) | abgeleitet |
| KatonPvEReady | = Service.GetAdjustedActionId(ActionID.NinjutsuPvE) == ActionID.KatonPvE | abgeleitet |
| Kazematoi | Gets the current charges for Kazematoi. | 1× bestätigt |
| KazematoiFullForAeolianEdge | Whether Armor Crush would run over the five Kazematoi while Aeolian Edge still spends them. | beschrieben |
| MedicineType | = MedicineType.Dexterity | abgeleitet |
| ModifyAeolianEdgePvP(ref ActionSetting) | Settings of the action AeolianEdgePvP: changes nothing. | abgeleitet |
| ModifyArmorCrushPvE(ref ActionSetting) | Settings of the action ArmorCrushPvE: sets UnlockedByQuestID, ComboIds, ActionCheck. | abgeleitet |
| ModifyAssassinatePvE(ref ActionSetting) | Settings of the action AssassinatePvE: changes nothing. | abgeleitet |
| ModifyAssassinatePvP(ref ActionSetting) | Settings of the action AssassinatePvP: sets ActionCheck, IgnoreGuard. | abgeleitet |
| ModifyBhavacakraPvE(ref ActionSetting) | Settings of the action BhavacakraPvE: sets ActionCheck. | abgeleitet |
| ModifyBunshinPvE(ref ActionSetting) | Settings of the action BunshinPvE: sets ActionCheck, StatusProvide. | abgeleitet |
| ModifyBunshinPvP(ref ActionSetting) | Settings of the action BunshinPvP: changes nothing. | abgeleitet |
| ModifyChiPvE(ref ActionSetting) | Settings of the action ChiPvE: sets ActionCheck, UnlockedByQuestID, IsFriendly, IsMudra, CreateConfig. | abgeleitet |
| ModifyChiPvE\_18806(ref ActionSetting) | Settings of the action ChiPvE\_18806: sets ActionCheck, UnlockedByQuestID, IsFriendly, IsMudra, CreateConfig. | abgeleitet |
| ModifyDeathBlossomPvE(ref ActionSetting) | Settings of the action DeathBlossomPvE: sets CreateConfig. | abgeleitet |
| ModifyDeathfrogMediumPvE(ref ActionSetting) | Settings of the action DeathfrogMediumPvE: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifyDokumoriPvE(ref ActionSetting) | Settings of the action DokumoriPvE: sets ActionCheck, TargetStatusProvide, StatusFromSelf, CreateConfig, IsFriendly. | abgeleitet |
| ModifyDokumoriPvP(ref ActionSetting) | Settings of the action DokumoriPvP: sets CreateConfig. | abgeleitet |
| ModifyDotonPvE(ref ActionSetting) | Settings of the action DotonPvE: sets ActionCheck, StatusProvide, UnlockedByQuestID, TargetType, CreateConfig. | abgeleitet |
| ModifyDotonPvP(ref ActionSetting) | Settings of the action DotonPvP: sets ActionCheck, MPOverride, CreateConfig. | abgeleitet |
| ModifyDreamWithinADreamPvE(ref ActionSetting) | Settings of the action DreamWithinADreamPvE: sets UnlockedByQuestID, ActionCheck. | abgeleitet |
| ModifyFleetingRaijuPvE(ref ActionSetting) | Settings of the action FleetingRaijuPvE: sets ActionCheck. | abgeleitet |
| ModifyFleetingRaijuPvP(ref ActionSetting) | Settings of the action FleetingRaijuPvP: sets ActionCheck, MPOverride, SpecialType, CanTarget. | abgeleitet |
| ModifyForkedRaijuPvE(ref ActionSetting) | Settings of the action ForkedRaijuPvE: sets ActionCheck, SpecialType. | abgeleitet |
| ModifyForkedRaijuPvP(ref ActionSetting) | Settings of the action ForkedRaijuPvP: sets ActionCheck, MPOverride, SpecialType, CanTarget. | abgeleitet |
| ModifyFumaShurikenPvE(ref ActionSetting) | Settings of the action FumaShurikenPvE: sets ActionCheck, MPOverride, UnlockedByQuestID, CreateConfig. | abgeleitet |
| ModifyFumaShurikenPvP(ref ActionSetting) | Settings of the action FumaShurikenPvP: changes nothing. | abgeleitet |
| ModifyGokaMekkyakuPvE(ref ActionSetting) | Settings of the action GokaMekkyakuPvE: sets ActionCheck, UnlockedByQuestID, CreateConfig. | abgeleitet |
| ModifyGokaMekkyakuPvP(ref ActionSetting) | Settings of the action GokaMekkyakuPvP: sets ActionCheck, MPOverride, CreateConfig. | abgeleitet |
| ModifyGustSlashPvE(ref ActionSetting) | Settings of the action GustSlashPvE: sets ComboIds. | abgeleitet |
| ModifyGustSlashPvP(ref ActionSetting) | Settings of the action GustSlashPvP: changes nothing. | abgeleitet |
| ModifyHakkeMujinsatsuPvE(ref ActionSetting) | Settings of the action HakkeMujinsatsuPvE: sets ComboIds, UnlockedByQuestID, CreateConfig. | abgeleitet |
| ModifyHellfrogMediumPvE(ref ActionSetting) | Settings of the action HellfrogMediumPvE: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifyHidePvE(ref ActionSetting) | Settings of the action HidePvE: sets StatusProvide, ActionCheck, IsFriendly. | abgeleitet |
| ModifyHollowNozuchiPvE(ref ActionSetting) | Settings of the action HollowNozuchiPvE: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifyHollowNozuchiPvP(ref ActionSetting) | Settings of the action HollowNozuchiPvP: changes nothing. | abgeleitet |
| ModifyHutonPvE(ref ActionSetting) | Settings of the action HutonPvE: sets ActionCheck, UnlockedByQuestID, CreateConfig. | abgeleitet |
| ModifyHutonPvP(ref ActionSetting) | Settings of the action HutonPvP: sets ActionCheck, MPOverride, IsFriendly. | abgeleitet |
| ModifyHyoshoRanryuPvE(ref ActionSetting) | Settings of the action HyoshoRanryuPvE: sets ActionCheck, UnlockedByQuestID. | abgeleitet |
| ModifyHyoshoRanryuPvP(ref ActionSetting) | Settings of the action HyoshoRanryuPvP: sets ActionCheck, MPOverride. | abgeleitet |
| ModifyHyotonPvE(ref ActionSetting) | Settings of the action HyotonPvE: sets ActionCheck, UnlockedByQuestID. | abgeleitet |
| ModifyJinPvE(ref ActionSetting) | Settings of the action JinPvE: sets ActionCheck, UnlockedByQuestID, IsFriendly, IsMudra, CreateConfig. | abgeleitet |
| ModifyJinPvE\_18807(ref ActionSetting) | Settings of the action JinPvE\_18807: sets ActionCheck, UnlockedByQuestID, IsFriendly, IsMudra, CreateConfig. | abgeleitet |
| ModifyKassatsuPvE(ref ActionSetting) | Settings of the action KassatsuPvE: sets StatusProvide, ActionCheck, UnlockedByQuestID, IsFriendly. | abgeleitet |
| ModifyKatonPvE(ref ActionSetting) | Settings of the action KatonPvE: sets ActionCheck, UnlockedByQuestID, CreateConfig. | abgeleitet |
| ModifyKunaisBanePvE(ref ActionSetting) | Settings of the action KunaisBanePvE: sets ActionCheck, TargetStatusProvide, CreateConfig. | abgeleitet |
| ModifyMeisuiPvE(ref ActionSetting) | Settings of the action MeisuiPvE: sets StatusNeed, StatusProvide, ActionCheck, IsFriendly. | abgeleitet |
| ModifyMeisuiPvP(ref ActionSetting) | Settings of the action MeisuiPvP: sets ActionCheck, MPOverride. | abgeleitet |
| ModifyMugPvE(ref ActionSetting) | Settings of the action MugPvE: sets UnlockedByQuestID, ActionCheck, TargetStatusProvide, StatusFromSelf, CreateConfig, IsFriendly. | abgeleitet |
| ModifyNinjutsuPvE(ref ActionSetting) | Settings of the action NinjutsuPvE: changes nothing. | abgeleitet |
| ModifyPhantomKamaitachiPvE(ref ActionSetting) | Settings of the action PhantomKamaitachiPvE: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifyRabbitMediumPvE(ref ActionSetting) | Settings of the action RabbitMediumPvE: sets ActionCheck, IsFriendly. | abgeleitet |
| ModifyRaitonPvE(ref ActionSetting) | Settings of the action RaitonPvE: sets ActionCheck, UnlockedByQuestID. | abgeleitet |
| ModifyShadeShiftPvE(ref ActionSetting) | Settings of the action ShadeShiftPvE: sets StatusProvide, IsFriendly. | abgeleitet |
| ModifyShukuchiPvE(ref ActionSetting) | Settings of the action ShukuchiPvE: sets TargetType, SpecialType, UnlockedByQuestID. | abgeleitet |
| ModifyShukuchiPvP(ref ActionSetting) | Settings of the action ShukuchiPvP: sets TargetType, SpecialType. | abgeleitet |
| ModifySpinningEdgePvE(ref ActionSetting) | Settings of the action SpinningEdgePvE: changes nothing. | abgeleitet |
| ModifySpinningEdgePvP(ref ActionSetting) | Settings of the action SpinningEdgePvP: changes nothing. | abgeleitet |
| ModifySuitonPvE(ref ActionSetting) | Settings of the action SuitonPvE: sets ActionCheck, UnlockedByQuestID, StatusProvide. | abgeleitet |
| ModifyTenChiJinPvE(ref ActionSetting) | Settings of the action TenChiJinPvE: sets ActionCheck, StatusProvide, UnlockedByQuestID, IsFriendly. | abgeleitet |
| ModifyTenPvE(ref ActionSetting) | Settings of the action TenPvE: sets ActionCheck, UnlockedByQuestID, IsFriendly, RaisesOwnDamage, IsMudra, CreateConfig. | abgeleitet |
| ModifyTenPvE\_18805(ref ActionSetting) | Settings of the action TenPvE\_18805: sets ActionCheck, UnlockedByQuestID, IsFriendly, IsMudra, CreateConfig. | abgeleitet |
| ModifyTenriJindoPvE(ref ActionSetting) | Settings of the action TenriJindoPvE: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifyThreeMudraPvP(ref ActionSetting) | Settings of the action ThreeMudraPvP: changes nothing. | abgeleitet |
| ModifyThrowingDaggerPvE(ref ActionSetting) | Settings of the action ThrowingDaggerPvE: sets UnlockedByQuestID, SpecialType. | abgeleitet |
| ModifyTrickAttackPvE(ref ActionSetting) | Settings of the action TrickAttackPvE: sets StatusNeed, TargetStatusProvide, StatusFromSelf, CreateConfig. | abgeleitet |
| ModifyZeshoMeppoPvE(ref ActionSetting) | Settings of the action ZeshoMeppoPvE: sets ActionCheck. | abgeleitet |
| ModifyZeshoMeppoPvP(ref ActionSetting) | Settings of the action ZeshoMeppoPvP: sets ActionCheck, MPOverride. | abgeleitet |
| MoveForwardAbility(IAction, out IAction?) | = ShukuchiPvE.CanUse(out act) \|\| base.MoveForwardAbility(nextGCD, out act) | abgeleitet |
| NinjaRotation() | Assigns each ninjutsu the mudra sequence that leads to it; the two Kassatsu ninjutsu use the Kassatsu versions of the mudras from the first step. | beschrieben |
| NinjutsuPvP(out IAction?) | One ninjutsu per Three Mudra, never the same twice in a row: Huton where the measured course of the player's HP brings him into the critical class within its duration, Meisui on himself below his threshold, then the damage - Hyosho Ranryu … | 1× bestätigt |
| Ninki | Gets the amount of Ninki available. | 1× bestätigt |
| NoNinjutsu | Checks if no ninjutsu action is currently selected or if the Rabbit Medium has been invoked. | 1× bestätigt |
| RabbitMediumPvEActive | = Service.GetAdjustedActionId(ActionID.NinjutsuPvE) == ActionID.RabbitMediumPvE | abgeleitet |
| RaijuStacks | Returns the remaining Raiju Ready stacks; 3 while the status is only just being applied. | beschrieben |
| RaitonPvEReady | = Service.GetAdjustedActionId(ActionID.NinjutsuPvE) == ActionID.RaitonPvE | abgeleitet |
| ShadowWalkerNeeded | Do you need to prep or currently use shadowwalker | **verlässlich** |
| SuitonPvEReady | = Service.GetAdjustedActionId(ActionID.NinjutsuPvE) == ActionID.SuitonPvE | abgeleitet |
| TenriJindoPvEReady | = Service.GetAdjustedActionId(ActionID.TenChiJinPvE) == ActionID.TenriJindoPvE && !HasTenChiJin | abgeleitet |
| ZeshoMeppoPvEReady | = Service.GetAdjustedActionId(ActionID.BhavacakraPvE) == ActionID.ZeshoMeppoPvE | abgeleitet |
