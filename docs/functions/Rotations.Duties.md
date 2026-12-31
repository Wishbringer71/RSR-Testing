# Rotations.Duties

<!-- Written by function_docs.py; changes here are overwritten. -->

Zusatzaktionen besonderer Inhalte (etwa Bozja, Tiefe Gewölbe, Kreszentia) und ihre Voreinstellung.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

## BozjaReborn

Rotation "Bozja Reborn". (abgeleitet)

[BozjaDefault.cs](../../RotationSolver/Rotations/Duties/BozjaDefault.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| DefenseAreaGCD(out IAction?) | Asks in this order: LostStoneskinIiPvE, base.DefenseAreaGCD(). | abgeleitet |
| DefenseSingleGCD(out IAction?) | Asks in this order: LostStoneskinPvE, base.DefenseSingleGCD(). | abgeleitet |
| GeneralAbility(IAction, out IAction?) | Asks in this order: BannerOfHonedAcuityPvE, BannerOfHonoredSacrificePvE, LostFontOfPowerPvE, LostFontOfMagicPvE, LostFocusPvE, LostChainspellPvE, base.GeneralAbility(). | abgeleitet |
| GeneralGCD(out IAction?) | Asks in this order: LostSeraphStrikePvE, LostSlashPvE, LostSpellforgePvE, LostSteelstingPvE, LostBurstPvE, LostRampagePvE, LostBraveryPvE, LostBubblePvE, LostShellIiPvE, LostShellPvE, LostProtectIiPvE, LostProtectPvE, LostFlareStarPvE … | abgeleitet |
| HealAreaAbility(IAction, out IAction?) | Asks in this order: LostFullCurePvE, base.HealAreaAbility(). | abgeleitet |
| HealAreaGCD(out IAction?) | Asks in this order: LostCureIiiPvE, LostCureIvPvE, LostFullCurePvE, base.HealAreaGCD(). | abgeleitet |
| HealSingleAbility(IAction, out IAction?) | Asks in this order: LostCureIiPvE, base.HealSingleAbility(). | abgeleitet |
| HealSingleGCD(out IAction?) | Asks in this order: LostCurePvE, base.HealSingleGCD(). | abgeleitet |
| RaiseGCD(out IAction?) | Asks in this order: LostArisePvE, LostSacrificePvE, base.RaiseGCD(). | abgeleitet |

## BozjaRotation

Serves as the empty base class of the duty rotations for the Bozjan Southern Front, Delubrum Reginae and Zadnor; it adds nothing to DutyRotation but those territories. (beschrieben)

[BozjaRotation.cs](../../RotationSolver/Rotations/Duties/BozjaRotation.cs)

## DeepDungeonDefault

Rotation "Deep Dungeon". (abgeleitet)

[DeepDungeonDefault.cs](../../RotationSolver/Rotations/Duties/DeepDungeonDefault.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| EmergencyGCD(IAction?, out IAction?) | Concept 23, "Tiefe Gewölbe: Verwandlung" (A614): transformed, the job's actions are locked, so the attack of the form goes first. Which form the player has is not read: the game allows only the actions of the form he has. | 1× bestätigt |
| MoveForwardGCD(out IAction?) | Rocky Roll dashes 25 yalms forward: only on a move-forward command, as every damaging dash from afar. | 1× bestätigt |
| PlayerIsTransformed() | Returns whether the player carries a Transfiguration status and so has a deep dungeon form's own attacks. The status ids are read once from the English status sheet. | beschrieben |
| TraceTransformation() | One line per transformation in DefenseTrace.log: which attacks of the forms the game allows at its start, so an upload shows whether the chain holds. The form is recognised by the status name on the English sheet. | 1× bestätigt |

## DeepDungeonRotation

Marks the base for duty rotations that run in the deep dungeons; its territories are listed in its attribute. (beschrieben)

[DeepDungeonRotation.cs](../../RotationSolver/Rotations/Duties/DeepDungeonRotation.cs)

## DutyRotation

Represents the base class for duty rotations. (1× bestätigt)

[BozjaRotation.cs](../../RotationSolver/Rotations/Duties/BozjaRotation.cs) · [DeepDungeonRotation.cs](../../RotationSolver/Rotations/Duties/DeepDungeonRotation.cs) · [DutyRotation.HealTarget.cs](../../RotationSolver/Rotations/Duties/DutyRotation.HealTarget.cs) · [DutyRotation.Protective.cs](../../RotationSolver/Rotations/Duties/DutyRotation.Protective.cs) · [DutyRotation.cs](../../RotationSolver/Rotations/Duties/DutyRotation.cs) · [EmanationRotation.cs](../../RotationSolver/Rotations/Duties/EmanationRotation.cs) · [HardboiledRotation.cs](../../RotationSolver/Rotations/Duties/HardboiledRotation.cs) · [MonsterHunterRotation.cs](../../RotationSolver/Rotations/Duties/MonsterHunterRotation.cs) · [OrbonneRotation.cs](../../RotationSolver/Rotations/Duties/OrbonneRotation.cs) · [PhantomRotation.cs](../../RotationSolver/Rotations/Duties/PhantomRotation.cs) · [VariantRotation.cs](../../RotationSolver/Rotations/Duties/VariantRotation.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| ActivePhantomJob | Gets the name of the current active Phantom Job, or None if none are active. test | 1× bestätigt |
| AllActions | The duty actions of this rotation that can be used here: those in the game's duty action slots and, in a quest battle, those the rotation names itself. Builds a new array on every read. | beschrieben |
| AloaloIsland | = DataCenter.AloaloIsland | abgeleitet |
| AntiKnockbackAbility(IAction, out IAction?) | Offers a duty ability against knockback, asked before the job's own while one is due. Returns false here, for a duty's rotation to override. | beschrieben |
| ArkveldEX | = DataCenter.ArkveldEX | abgeleitet |
| ArkveldNormal | = DataCenter.ArkveldNormal | abgeleitet |
| AttackAbility(IAction, out IAction?) | Offers a duty ability for damage, asked before the job's own and only while hostiles are in range. Returns false here, for a duty's rotation to override. | beschrieben |
| AutoState | Is RSR enabled. | 1× bestätigt |
| AutoStatus | The automatic status, which is checked from RS. | 1× bestätigt |
| BardLevel | = GetPhantomLevel(PhantomJob.Bard) | abgeleitet |
| BerserkerLevel | = GetPhantomLevel(PhantomJob.Berserker) | abgeleitet |
| BlackMageLevel | = GetPhantomLevel(PhantomJob.BlackMage) | abgeleitet |
| BlueMageLevel | = GetPhantomLevel(PhantomJob.BlueMage) | abgeleitet |
| CannoneerLevel | = GetPhantomLevel(PhantomJob.Cannoneer) | abgeleitet |
| ChemistLevel | = GetPhantomLevel(PhantomJob.Chemist) | abgeleitet |
| CommandStatus | The CMD status, which is checked from the player. | 1× bestätigt |
| DancerLevel | = GetPhantomLevel(PhantomJob.Dancer) | abgeleitet |
| DefenseAreaAbility(IAction, out IAction?) | Offers a duty ability that protects the party, asked before the job's own while area defence is due. Returns false here, for a duty's rotation to override. | beschrieben |
| DefenseAreaGCD(out IAction?) | Offers a duty GCD that protects the party, asked before the job's own while area defence is due. Returns false here, for a duty's rotation to override. | beschrieben |
| DefenseSingleAbility(IAction, out IAction?) | Offers a duty ability that protects one member, asked before the job's own while single defence is due. Returns false here, for a duty's rotation to override. | beschrieben |
| DefenseSingleGCD(out IAction?) | Offers a duty GCD that protects one member, asked before the job's own while single defence is due. Returns false here, for a duty's rotation to override. | beschrieben |
| DispelAbility(IAction, out IAction?) | Offers a duty ability that removes a harmful status, asked while a dispel is due. Returns false here, for a duty's rotation to override. | beschrieben |
| DispelGCD(out IAction?) | Offers a duty GCD that removes a harmful status, asked before the job's own while a dispel is due. Returns false here, for a duty's rotation to override. | beschrieben |
| DisplayDutyStatus() | Draws the duty actions' statuses, slots and charges as text in the main window, for the duty the player is in: Orbonne, the Monster Hunter trials, the Occult Crescent or a variant dungeon. Draws nothing elsewhere. | beschrieben |
| Dispose() | Releases all resources used by the DutyRotation class. | 1× bestätigt |
| Dispose(bool) | Does nothing. | abgeleitet |
| DragoonLevel | = GetPhantomLevel(PhantomJob.Dragoon) | abgeleitet |
| DutyRotation() | Configs = new RotationConfigSet(this); | abgeleitet |
| EmergencyAbility(IAction, out IAction?) | Offers a duty ability ahead of the job's emergency abilities; not asked during a no-casting phase. Returns false here, for a duty's rotation to override. | beschrieben |
| EmergencyGCD(IAction?, out IAction?) | Offers a duty GCD ahead of everything the job's rotation would choose; gets the player's commanded action, which may be null. Returns false here, for a duty's rotation to override. | beschrieben |
| FreelancerLevel | = GetPhantomLevel(PhantomJob.Freelancer) | abgeleitet |
| GeneralAbility(IAction, out IAction?) | Offers a duty ability that fits at any time, asked near the end of the ability choice, with or without enemies. Returns false here, for a duty's rotation to override. | beschrieben |
| GeneralGCD(out IAction?) | Offers a duty GCD for damage, asked before the job's own once heals, defence and raises have nothing to do. Returns false here, for a duty's rotation to override. | beschrieben |
| GeomancerLevel | = GetPhantomLevel(PhantomJob.Geomancer) | abgeleitet |
| GetActionProperties(Type) | Returns the properties of a duty rotation type that carry an action id, with those ids; found by reflection once per type. | beschrieben |
| GetPhantomJob() | Returns the player's active phantom job; None outside the Occult Crescent or without one. | beschrieben |
| GetPhantomLevel(PhantomJob) | Returns the level of a phantom job, 0 unless it is the active one. Must not be called with None, which lies outside the array. | beschrieben |
| GladiatorLevel | = GetPhantomLevel(PhantomJob.Gladiator) | abgeleitet |
| HasBlessing | Able to execute Blessing. | 1× bestätigt |
| HasCleansing | Able to execute Cleansing. | 1× bestätigt |
| HasDrainTouch | = StatusHelper.PlayerHasStatus(true, StatusID.DrainTouch) | abgeleitet |
| HasFissionChamber | = StatusHelper.PlayerHasStatus(true, StatusID.FissionChamber) | abgeleitet |
| HasGuiltyAsCharged | = StatusHelper.PlayerHasStatus(true, StatusID.GuiltyAsCharged) | abgeleitet |
| HasHostilesInMaxRange | Is there any hostile target in 25 yalms? | **verlässlich** |
| HasHostilesInRange | Is there any hostile target in range? 25 for ranged jobs and healer, 3 for melee and tank. | 1× bestätigt |
| HasLockoutStatus | True while something important to the main rotation runs that Duty Actions must not interrupt: a status of RotationLockoutStatus in combat, or the red mage's melee combo, also out of combat and without any status. | beschrieben |
| HasPhantomJudgment | Able to execute Phantom Judgment. | 1× bestätigt |
| HasStarfall | Able to execute Starfall. | 1× bestätigt |
| HasSwift | Does player have swift cast, dual cast or triple cast. | 1× bestätigt |
| HasTankInvuln | = CustomRotation.HasTankInvuln | abgeleitet |
| HasTankStance | = CustomRotation.HasTankStance | abgeleitet |
| HealAreaAbility(IAction, out IAction?) | Offers a duty ability that heals the party, asked before the job's own while an area heal is due. Returns false here, for a duty's rotation to override. | beschrieben |
| HealAreaGCD(out IAction?) | Offers a duty GCD that heals the party, asked before the job's own. Returns false here, for a duty's rotation to override. | beschrieben |
| HealSingleAbility(IAction, out IAction?) | Offers a duty ability that heals one member, asked before the job's own while a single heal is due. Returns false here, for a duty's rotation to override. | beschrieben |
| HealSingleGCD(out IAction?) | Offers a duty GCD that heals one member, asked before the job's own. Returns false here, for a duty's rotation to override. | beschrieben |
| HeavenlySwordHasVulnerabilityInCone() | Returns whether an enemy with a Vulnerability Down status stands where Heavenly Sword would strike: 6 yalms plus its hitbox, within 60 degrees of the player's facing. | **verlässlich** |
| HostileTarget | Gets the hostile target. | 1× bestätigt |
| InBurstWindow() | = DataCenter.CurrentRotation?.IsInBurstWindow == true | abgeleitet |
| InCombat | Check if in combat. | 1× bestätigt |
| InOrbonne | = DataCenter.Orbonne | abgeleitet |
| InterruptAbility(IAction, out IAction?) | Offers a duty ability that interrupts an enemy's cast, asked before the job's own while an interrupt is due. Returns false here, for a duty's rotation to override. | **verlässlich** |
| InVariantDungeon | = DataCenter.InVariantDungeon | abgeleitet |
| IsAgriasCastingJudgementBlade | = DataCenter.IsAgriasCastingSpecialIndicator() | abgeleitet |
| IsBLM | = DataCenter.Job == Job.BLM | abgeleitet |
| IsBurst | True while the rotation may burst: the setting AutoBurst is on or a burst command runs. It does not say that a burst is running now. | beschrieben |
| IsInMeleeCombo | True while the last combo action belongs to Red Mage's melee combo: Riposte, Zwerchhau, Redoublement with their enchanted versions, Verholy, Verflare or Scorch. | beschrieben |
| IsLastComboAction(ReadOnlySpan\<ActionID\>) | Last used Combo Action. WARNING: Do Not make this method the main of your rotation. | 1× bestätigt |
| IsManual | Is RSR in manual mode. | 1× bestätigt |
| IsMoving | = DataCenter.IsMoving | abgeleitet |
| IsPLD | = DataCenter.Job == Job.PLD | abgeleitet |
| IsRDM | = DataCenter.Job == Job.RDM | abgeleitet |
| KnightLevel | = GetPhantomLevel(PhantomJob.Knight) | abgeleitet |
| MergedStatus | Returns the merged status flags: those of AutoStatus and CommandStatus together. | beschrieben |
| ModifyAetherialGainPvE(ref ActionSetting) | Modifies the settings for Aetherial Gain. | beschrieben |
| ModifyBannerOfFirmResolvePvE(ref ActionSetting) | Settings of the action BannerOfFirmResolvePvE: sets IsFriendly, TargetType, StatusProvide. | abgeleitet |
| ModifyBannerOfHonedAcuityPvE(ref ActionSetting) | Settings of the action BannerOfHonedAcuityPvE: sets IsFriendly, TargetType, StatusProvide, ActionCheck. | abgeleitet |
| ModifyBannerOfHonoredSacrificePvE(ref ActionSetting) | Settings of the action BannerOfHonoredSacrificePvE: sets IsFriendly, TargetType, StatusProvide, ActionCheck. | abgeleitet |
| ModifyBannerOfNobleEndsPvE(ref ActionSetting) | Settings of the action BannerOfNobleEndsPvE: sets IsFriendly, TargetType, StatusProvide, ActionCheck. | abgeleitet |
| ModifyBannerOfSolemnClarityPvE(ref ActionSetting) | Settings of the action BannerOfSolemnClarityPvE: sets IsFriendly, TargetType, StatusProvide, ActionCheck. | abgeleitet |
| ModifyBannerOfTirelessConvictionPvE(ref ActionSetting) | Settings of the action BannerOfTirelessConvictionPvE: sets IsFriendly, TargetType, StatusProvide. | abgeleitet |
| ModifyBattleBellPvE(ref ActionSetting) | Modifies the settings for Battle Bell. | 1× bestätigt |
| ModifyBigBurstPvE(ref ActionSetting) | Settings of the action BigBurstPvE: sets IsTransformationAction. | abgeleitet |
| ModifyBladeblitzPvE(ref ActionSetting) | Modifies the settings for Bladeblitz. | beschrieben |
| ModifyBlazingSpellbladePvE(ref ActionSetting) | Modifies the settings for Blazing Spellblade. | beschrieben |
| ModifyBlessedRainPvE(ref ActionSetting) | Modifies the settings for Blessed Rain. | beschrieben |
| ModifyBlessingPvE(ref ActionSetting) | Modifies the settings for Blessing. | 1× bestätigt |
| ModifyChaosDrivePvE(ref ActionSetting) | Settings of the action ChaosDrivePvE: sets ActionCheck, IsFriendly, AspectOverride, TargetStatusNeed, StatusFromSelf, MPOverride, CreateConfig. | abgeleitet |
| ModifyCleansingPvE(ref ActionSetting) | Modifies the settings for Cleansing. | 1× bestätigt |
| ModifyCloudyCaressPvE(ref ActionSetting) | Modifies the settings for Cloudy Caress. | beschrieben |
| ModifyCounterstancePvE(ref ActionSetting) | Modifies the settings for Counterstance. | 1× bestätigt |
| ModifyDancePvE(ref ActionSetting) | Modifies the settings for Dance. | beschrieben |
| ModifyDarkCannonPvE(ref ActionSetting) | Modifies the settings for Dark Cannon. | beschrieben |
| ModifyDeadlyBlowPvE(ref ActionSetting) | Modifies the settings for Deadly Blow. | 1× bestätigt |
| ModifyDeepFreezePvE(ref ActionSetting) | Settings of the action DeepFreezePvE: sets ActionCheck, IsFriendly, AspectOverride, TargetStatusNeed, StatusFromSelf, MPOverride, CreateConfig. | abgeleitet |
| ModifyDefendPvE(ref ActionSetting) | Modifies the settings for Defend. | beschrieben |
| ModifyDoomsdayPvE(ref ActionSetting) | Settings of the action DoomsdayPvE: sets ActionCheck, IsFriendly, AspectOverride, MPOverride, CreateConfig. | abgeleitet |
| ModifyDrainTouchPvE(ref ActionSetting) | Settings of the action DrainTouchPvE: sets ActionCheck, IsFriendly, StatusProvide, AspectOverride, CreateConfig. | abgeleitet |
| ModifyEarthenWallPvE(ref ActionSetting) | Settings of the action EarthenWallPvE: sets ActionCheck, IsFriendly, StatusProvide, CreateConfig. | abgeleitet |
| ModifyFinisherPvE(ref ActionSetting) | Modifies the settings for Finisher. | beschrieben |
| ModifyFlameScrollPvE(ref ActionSetting) | Settings of the action FlameScrollPvE: sets ActionCheck, IsFriendly, TargetStatusNeed, StatusFromSelf, CreateConfig. | abgeleitet |
| ModifyFumaShurikenPvE(ref ActionSetting) | Settings of the action FumaShurikenPvE: sets ActionCheck, IsFriendly. | abgeleitet |
| ModifyHastyMiragePvE(ref ActionSetting) | Modifies the settings for Hasty Mirage. | beschrieben |
| ModifyHeavenlyJudgePvE(ref ActionSetting) | Settings of the action HeavenlyJudgePvE: sets IsTransformationAction. | abgeleitet |
| ModifyHeavenlyShieldPvE(ref ActionSetting) | Settings of the action HeavenlyShieldPvE: sets IsFriendly, TargetType, StatusNeed, ActionCheck, CreateConfig. | abgeleitet |
| ModifyHeavenlySwordPvE(ref ActionSetting) | Settings of the action HeavenlySwordPvE: sets IsFriendly, StatusNeed, ActionCheck, CreateConfig. | abgeleitet |
| ModifyHellfirePvE(ref ActionSetting) | Settings of the action HellfirePvE: sets ActionCheck, IsFriendly, AspectOverride, TargetStatusNeed, StatusFromSelf, CreateConfig. | abgeleitet |
| ModifyHellWindPvE(ref ActionSetting) | Settings of the action HellWindPvE: sets ActionCheck, IsFriendly, AspectOverride, TargetStatusNeed, StatusFromSelf, MPOverride, CreateConfig. | abgeleitet |
| ModifyHerosRimePvE(ref ActionSetting) | Modifies the settings for Hero's Rime. | 1× bestätigt |
| ModifyHolyCannonPvE(ref ActionSetting) | Modifies the settings for Holy Cannon. | beschrieben |
| ModifyHolySpellbladePvE(ref ActionSetting) | Modifies the settings for Holy Spellblade. | beschrieben |
| ModifyIainukiPvE(ref ActionSetting) | Modifies the settings for Iainuki. | 1× bestätigt |
| ModifyImagePvE(ref ActionSetting) | Settings of the action ImagePvE: sets ActionCheck, IsFriendly, StatusProvide, TargetType. | abgeleitet |
| ModifyInquiringMindPvE(ref ActionSetting) | Settings of the action InquiringMindPvE: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifyInvulnerabilityPvE(ref ActionSetting) | Modifies the settings for Invulnerability. | 1× bestätigt |
| ModifyJitterbugPvE(ref ActionSetting) | Modifies the settings for Jitterbug. | beschrieben |
| ModifyJudgmentBoltPvE(ref ActionSetting) | Settings of the action JudgmentBoltPvE: sets ActionCheck, IsFriendly, AspectOverride, TargetStatusNeed, StatusFromSelf, CreateConfig. | abgeleitet |
| ModifyLancePvE(ref ActionSetting) | Settings of the action LancePvE: sets ActionCheck, IsFriendly, StatusProvide, CreateConfig. | abgeleitet |
| ModifyLightningScrollPvE(ref ActionSetting) | Settings of the action LightningScrollPvE: sets ActionCheck, IsFriendly, TargetStatusNeed, StatusFromSelf, CreateConfig. | abgeleitet |
| ModifyLongReachPvE(ref ActionSetting) | Modifies the settings for Long Reach. | beschrieben |
| ModifyLostAethershieldPvE(ref ActionSetting) | Settings of the action LostAethershieldPvE: sets StatusFromSelf, IsFriendly, TargetType, StatusProvide, CreateConfig. | abgeleitet |
| ModifyLostArisePvE(ref ActionSetting) | Settings of the action LostArisePvE: sets IsFriendly, TargetType. | abgeleitet |
| ModifyLostAssassinationPvE(ref ActionSetting) | Settings of the action LostAssassinationPvE: sets IsFriendly, TargetType, CreateConfig. | abgeleitet |
| ModifyLostBanishIiiPvE(ref ActionSetting) | Settings of the action LostBanishIiiPvE: sets IsFriendly, CreateConfig. | abgeleitet |
| ModifyLostBloodRagePvE(ref ActionSetting) | Settings of the action LostBloodRagePvE: sets IsFriendly, TargetType, StatusProvide, ActionCheck. | abgeleitet |
| ModifyLostBraveryPvE(ref ActionSetting) | Settings of the action LostBraveryPvE: sets StatusFromSelf, IsFriendly, TargetStatusProvide. | abgeleitet |
| ModifyLostBubblePvE(ref ActionSetting) | Settings of the action LostBubblePvE: sets StatusFromSelf, IsFriendly, TargetStatusProvide. | abgeleitet |
| ModifyLostBurstPvE(ref ActionSetting) | Settings of the action LostBurstPvE: sets IsFriendly, StatusFromSelf, TargetStatusNeed, TargetStatusProvide, CreateConfig. | abgeleitet |
| ModifyLostChainspellPvE(ref ActionSetting) | Settings of the action LostChainspellPvE: sets IsFriendly, TargetType, StatusProvide, ActionCheck. | abgeleitet |
| ModifyLostCureIiiPvE(ref ActionSetting) | Settings of the action LostCureIiiPvE: sets IsFriendly, CreateConfig. | abgeleitet |
| ModifyLostCureIiPvE(ref ActionSetting) | Settings of the action LostCureIiPvE: sets IsFriendly. | abgeleitet |
| ModifyLostCureIvPvE(ref ActionSetting) | Settings of the action LostCureIvPvE: sets IsFriendly, CreateConfig. | abgeleitet |
| ModifyLostCurePvE(ref ActionSetting) | Settings of the action LostCurePvE: sets IsFriendly, GCDSingleHeal. | abgeleitet |
| ModifyLostDeathPvE(ref ActionSetting) | Settings of the action LostDeathPvE: sets IsFriendly, TargetType. | abgeleitet |
| ModifyLostDervishPvE(ref ActionSetting) | Settings of the action LostDervishPvE: sets StatusFromSelf, IsFriendly, TargetType, StatusProvide, CreateConfig. | abgeleitet |
| ModifyLostDispelPvE(ref ActionSetting) | Settings of the action LostDispelPvE: sets IsFriendly. | abgeleitet |
| ModifyLostExcellencePvE(ref ActionSetting) | Settings of the action LostExcellencePvE: sets IsFriendly, TargetType, StatusProvide, ActionCheck. | abgeleitet |
| ModifyLostFairTradePvE(ref ActionSetting) | Settings of the action LostFairTradePvE: sets IsFriendly. | abgeleitet |
| ModifyLostFlareStarPvE(ref ActionSetting) | Settings of the action LostFlareStarPvE: sets IsFriendly, StatusFromSelf, TargetStatusProvide, CreateConfig. | abgeleitet |
| ModifyLostFocusPvE(ref ActionSetting) | Settings of the action LostFocusPvE: sets TargetType, IsFriendly, StatusProvide. | abgeleitet |
| ModifyLostFontOfMagicPvE(ref ActionSetting) | Settings of the action LostFontOfMagicPvE: sets TargetType, IsFriendly, StatusProvide, ActionCheck. | abgeleitet |
| ModifyLostFontOfPowerPvE(ref ActionSetting) | Settings of the action LostFontOfPowerPvE: sets TargetType, IsFriendly, StatusProvide, ActionCheck. | abgeleitet |
| ModifyLostFontOfSkillPvE(ref ActionSetting) | Settings of the action LostFontOfSkillPvE: sets IsFriendly, TargetType. | abgeleitet |
| ModifyLostFullCurePvE(ref ActionSetting) | Settings of the action LostFullCurePvE: sets IsFriendly, CreateConfig. | abgeleitet |
| ModifyLostImpetusPvE(ref ActionSetting) | Settings of the action LostImpetusPvE: sets IsFriendly, TargetType, StatusProvide, SpecialType, CreateConfig. | abgeleitet |
| ModifyLostIncensePvE(ref ActionSetting) | Settings of the action LostIncensePvE: sets IsFriendly, StatusProvide. | abgeleitet |
| ModifyLostManawallPvE(ref ActionSetting) | Settings of the action LostManawallPvE: sets IsFriendly, TargetType, StatusProvide. | abgeleitet |
| ModifyLostParalyzeIiiPvE(ref ActionSetting) | Settings of the action LostParalyzeIiiPvE: sets IsFriendly, TargetStatusProvide, CreateConfig. | abgeleitet |
| ModifyLostPerceptionPvE(ref ActionSetting) | Settings of the action LostPerceptionPvE: sets IsFriendly, TargetType, ActionCheck, CreateConfig. | abgeleitet |
| ModifyLostProtectIiPvE(ref ActionSetting) | Settings of the action LostProtectIiPvE: sets StatusFromSelf, IsFriendly, TargetStatusProvide. | abgeleitet |
| ModifyLostProtectPvE(ref ActionSetting) | Settings of the action LostProtectPvE: sets StatusFromSelf, IsFriendly, TargetStatusProvide. | abgeleitet |
| ModifyLostRampagePvE(ref ActionSetting) | Settings of the action LostRampagePvE: sets IsFriendly, StatusFromSelf, TargetStatusNeed, TargetStatusProvide, CreateConfig. | abgeleitet |
| ModifyLostReflectPvE(ref ActionSetting) | Settings of the action LostReflectPvE: sets StatusFromSelf, IsFriendly, TargetStatusProvide. | abgeleitet |
| ModifyLostRendArmorPvE(ref ActionSetting) | Settings of the action LostRendArmorPvE: sets IsFriendly, TargetStatusProvide, CreateConfig. | abgeleitet |
| ModifyLostReraisePvE(ref ActionSetting) | Settings of the action LostReraisePvE: sets IsFriendly, TargetType, StatusFromSelf, TargetStatusProvide. | abgeleitet |
| ModifyLostSacrificePvE(ref ActionSetting) | Settings of the action LostSacrificePvE: sets IsFriendly, TargetType. | abgeleitet |
| ModifyLostSeraphStrikePvE(ref ActionSetting) | Settings of the action LostSeraphStrikePvE: sets IsFriendly, StatusProvide, CreateConfig. | abgeleitet |
| ModifyLostShellIiPvE(ref ActionSetting) | Settings of the action LostShellIiPvE: sets StatusFromSelf, IsFriendly, TargetStatusProvide. | abgeleitet |
| ModifyLostShellPvE(ref ActionSetting) | Settings of the action LostShellPvE: sets StatusFromSelf, IsFriendly, TargetStatusProvide. | abgeleitet |
| ModifyLostSlashPvE(ref ActionSetting) | Settings of the action LostSlashPvE: sets IsFriendly, CreateConfig. | abgeleitet |
| ModifyLostSpellforgePvE(ref ActionSetting) | Settings of the action LostSpellforgePvE: sets StatusFromSelf, IsFriendly, TargetStatusNeed, TargetStatusProvide. | abgeleitet |
| ModifyLostStealthPvE(ref ActionSetting) | Settings of the action LostStealthPvE: sets IsFriendly, TargetType, StatusProvide, ActionCheck. | abgeleitet |
| ModifyLostSteelstingPvE(ref ActionSetting) | Settings of the action LostSteelstingPvE: sets StatusFromSelf, IsFriendly, TargetStatusNeed, TargetStatusProvide. | abgeleitet |
| ModifyLostStoneskinIiPvE(ref ActionSetting) | Settings of the action LostStoneskinIiPvE: sets StatusFromSelf, IsFriendly, TargetStatusProvide. | abgeleitet |
| ModifyLostStoneskinPvE(ref ActionSetting) | Settings of the action LostStoneskinPvE: sets StatusFromSelf, IsFriendly, TargetStatusProvide. | abgeleitet |
| ModifyLostSwiftPvE(ref ActionSetting) | Settings of the action LostSwiftPvE: sets IsFriendly, TargetType, StatusProvide. | abgeleitet |
| ModifyMagicShellPvE(ref ActionSetting) | Modifies the settings for Magic Shell. | beschrieben |
| ModifyMegaflarePvE(ref ActionSetting) | Settings of the action MegaflarePvE: sets ActionCheck, IsFriendly, CreateConfig. | abgeleitet |
| ModifyMegaPotionPvE(ref ActionSetting) | Modifies the settings for MegaPotionPvE. | 1× bestätigt |
| ModifyMegaPotionPvE\_44247(ref ActionSetting) | Modifies the settings for MegaPotionPvE\_44247, the Mega Potion of the Arkveld fight. Unlike MegaPotionPvE it asks for no status. | beschrieben |
| ModifyMesmerizePvE(ref ActionSetting) | Modifies the settings for Mesmerize. | beschrieben |
| ModifyMightyMarchPvE(ref ActionSetting) | Modifies the settings for Mighty March. | 1× bestätigt |
| ModifyMineuchiPvE(ref ActionSetting) | Modifies the settings for Mineuchi. | 1× bestätigt |
| ModifyMistyMiragePvE(ref ActionSetting) | Modifies the settings for Misty Mirage. | beschrieben |
| ModifyMoltingPythonPvE(ref ActionSetting) | Settings of the action MoltingPythonPvE: sets IsFriendly, IsQuestBattleAction, CreateConfig. | abgeleitet |
| ModifyMysteryWaltzPvE(ref ActionSetting) | Modifies the settings for Mystery Waltz. | beschrieben |
| ModifyNightStallionPvE(ref ActionSetting) | Settings of the action NightStallionPvE: sets IsFriendly, IsQuestBattleAction, CreateConfig. | abgeleitet |
| ModifyOccultAeroIiiPvE(ref ActionSetting) | Settings of the action OccultAeroIiiPvE: sets ActionCheck, IsFriendly, AspectOverride, CreateConfig. | abgeleitet |
| ModifyOccultAeroIiPvE(ref ActionSetting) | Settings of the action OccultAeroIiPvE: sets ActionCheck, IsFriendly, AspectOverride, CreateConfig. | abgeleitet |
| ModifyOccultAeroPvE(ref ActionSetting) | Settings of the action OccultAeroPvE: sets ActionCheck, IsFriendly, AspectOverride, CreateConfig. | abgeleitet |
| ModifyOccultAquaBreathPvE(ref ActionSetting) | Settings of the action OccultAquaBreathPvE: sets ActionCheck, IsFriendly, CreateConfig. | abgeleitet |
| ModifyOccultBlinkPvE(ref ActionSetting) | Settings of the action OccultBlinkPvE: sets ActionCheck, IsFriendly, StatusProvide. | abgeleitet |
| ModifyOccultBlizzardIiiPvE(ref ActionSetting) | Settings of the action OccultBlizzardIiiPvE: sets ActionCheck, IsFriendly, TargetStatusNeed, StatusFromSelf, CreateConfig. | abgeleitet |
| ModifyOccultBlizzardIiPvE(ref ActionSetting) | Settings of the action OccultBlizzardIiPvE: sets ActionCheck, IsFriendly, AspectOverride, StatusFromSelf, TargetStatusNeed, CreateConfig. | abgeleitet |
| ModifyOccultChakraPvE(ref ActionSetting) | Modifies the settings for Occult Chakra. | 1× bestätigt |
| ModifyOccultCometPvE(ref ActionSetting) | Modifies the settings for Occult Comet. | 1× bestätigt |
| ModifyOccultCounterPvE(ref ActionSetting) | Modifies the settings for Occult Counter. | 1× bestätigt |
| ModifyOccultCureIiiPvE(ref ActionSetting) | Settings of the action OccultCureIiiPvE: sets ActionCheck, IsFriendly. | abgeleitet |
| ModifyOccultCureIiPvE(ref ActionSetting) | Settings of the action OccultCureIiPvE: sets ActionCheck, IsFriendly, GCDSingleHeal. | abgeleitet |
| ModifyOccultCureIiPvE\_49093(ref ActionSetting) | Settings of the action OccultCureIiPvE\_49093: sets ActionCheck, IsFriendly, GCDSingleHeal, CreateConfig. | abgeleitet |
| ModifyOccultDispelPvE(ref ActionSetting) | Modifies the settings for Occult Dispel. | 1× bestätigt |
| ModifyOccultElixirPvE(ref ActionSetting) | Modifies the settings for Occult Elixir. | 1× bestätigt |
| ModifyOccultEtherPvE(ref ActionSetting) | Modifies the settings for Occult Ether. | 1× bestätigt |
| ModifyOccultFalconPvE(ref ActionSetting) | Modifies the settings for Occult Falcon. | 1× bestätigt |
| ModifyOccultFeatherfootPvE(ref ActionSetting) | Modifies the settings for Occult Featherfoot. | 1× bestätigt |
| ModifyOccultFireIiiPvE(ref ActionSetting) | Settings of the action OccultFireIiiPvE: sets ActionCheck, IsFriendly, TargetStatusNeed, StatusFromSelf, CreateConfig. | abgeleitet |
| ModifyOccultFireIiPvE(ref ActionSetting) | Settings of the action OccultFireIiPvE: sets ActionCheck, IsFriendly, AspectOverride, StatusFromSelf, TargetStatusNeed, CreateConfig. | abgeleitet |
| ModifyOccultFlarePvE(ref ActionSetting) | Settings of the action OccultFlarePvE: sets ActionCheck, IsFriendly, CreateConfig. | abgeleitet |
| ModifyOccultHealPvE(ref ActionSetting) | Modifies the settings for Occult Heal. | 1× bestätigt |
| ModifyOccultHolyPvE(ref ActionSetting) | Settings of the action OccultHolyPvE: sets ActionCheck, IsFriendly, CreateConfig. | abgeleitet |
| ModifyOccultJumpPvE(ref ActionSetting) | Settings of the action OccultJumpPvE: sets ActionCheck, IsFriendly, StatusProvide, CreateConfig. | abgeleitet |
| ModifyOccultLibraPvE(ref ActionSetting) | Settings of the action OccultLibraPvE: sets ActionCheck, IsFriendly, StatusFromSelf, CanTarget, TargetStatusProvide, CreateConfig. | abgeleitet |
| ModifyOccultMageMasherPvE(ref ActionSetting) | Modifies the settings for Occult Mage Masher. | 1× bestätigt |
| ModifyOccultMightyGuardPvE(ref ActionSetting) | Settings of the action OccultMightyGuardPvE: sets ActionCheck, IsFriendly, StatusProvide, CreateConfig. | abgeleitet |
| ModifyOccultMissilePvE(ref ActionSetting) | Settings of the action OccultMissilePvE: sets ActionCheck, IsFriendly, CanTarget, CreateConfig. | abgeleitet |
| ModifyOccultPotionPvE(ref ActionSetting) | Modifies the settings for Occult Potion. | 1× bestätigt |
| ModifyOccultQuickPvE(ref ActionSetting) | Modifies the settings for Occult Quick. | 1× bestätigt |
| ModifyOccultRaisePvE(ref ActionSetting) | Settings of the action OccultRaisePvE: sets ActionCheck, IsFriendly. | abgeleitet |
| ModifyOccultResuscitationPvE(ref ActionSetting) | Modifies the settings for Occult Resuscitation. | 1× bestätigt |
| ModifyOccultSlowgaPvE(ref ActionSetting) | Modifies the settings for Occult Slowga. | 1× bestätigt |
| ModifyOccultSprintPvE(ref ActionSetting) | Modifies the settings for Occult Sprint. | 1× bestätigt |
| ModifyOccultThunderIiiPvE(ref ActionSetting) | Settings of the action OccultThunderIiiPvE: sets ActionCheck, IsFriendly, TargetStatusNeed, StatusFromSelf, CreateConfig. | abgeleitet |
| ModifyOccultThunderIiPvE(ref ActionSetting) | Settings of the action OccultThunderIiPvE: sets ActionCheck, IsFriendly, AspectOverride, StatusFromSelf, TargetStatusNeed, CreateConfig. | abgeleitet |
| ModifyOccultToadPvE(ref ActionSetting) | Settings of the action OccultToadPvE: sets ActionCheck, IsFriendly, TargetStatusProvide, CreateConfig. | abgeleitet |
| ModifyOccultTreasuresightPvE(ref ActionSetting) | Modifies the settings for Occult Treasuresight. | 1× bestätigt |
| ModifyOccultUnicornPvE(ref ActionSetting) | Modifies the settings for Occult Unicorn. | 1× bestätigt |
| ModifyOccultWhiteWindPvE(ref ActionSetting) | Settings of the action OccultWhiteWindPvE: sets ActionCheck, IsFriendly, CreateConfig. | abgeleitet |
| ModifyOffensiveAriaPvE(ref ActionSetting) | Modifies the settings for Offensive Aria. | **verlässlich** |
| ModifyPhantomAimPvE(ref ActionSetting) | Modifies the settings for Phantom Aim. | 1× bestätigt |
| ModifyPhantomDoomPvE(ref ActionSetting) | Modifies the settings for Phantom Doom. | 1× bestätigt |
| ModifyPhantomFirePvE(ref ActionSetting) | Modifies the settings for Phantom Fire. | 1× bestätigt |
| ModifyPhantomGuardPvE(ref ActionSetting) | Modifies the settings for Phantom Guard. | 1× bestätigt |
| ModifyPhantomJudgmentPvE(ref ActionSetting) | Modifies the settings for Phantom Judgment. | 1× bestätigt |
| ModifyPhantomKickPvE(ref ActionSetting) | Modifies the settings for Phantom Kick. | 1× bestätigt |
| ModifyPhantomRejuvenationPvE(ref ActionSetting) | Modifies the settings for Phantom Rejuvenation. | 1× bestätigt |
| ModifyPhantomSwordDancePvE(ref ActionSetting) | Modifies the settings for Phantom Sword Dance. | beschrieben |
| ModifyPilferWeaponPvE(ref ActionSetting) | Modifies the settings for Pilfer Weapon. | 1× bestätigt |
| ModifyPledgePvE(ref ActionSetting) | Modifies the settings for Pledge. | **verlässlich** |
| ModifyPrayPvE(ref ActionSetting) | Modifies the settings for Pray. | 1× bestätigt |
| ModifyPredictPvE(ref ActionSetting) | Modifies the settings for Predict. | 1× bestätigt |
| ModifyPulpFissionPvE(ref ActionSetting) | Settings of the action PulpFissionPvE: sets ActionCheck, IsFriendly, IsQuestBattleAction, StatusNeed, MPOverride, CreateConfig. | abgeleitet |
| ModifyPummelPvE(ref ActionSetting) | Settings of the action PummelPvE: sets IsTransformationAction. | abgeleitet |
| ModifyQuickstepPvE(ref ActionSetting) | Modifies the settings for Quickstep. | beschrieben |
| ModifyRagePvE(ref ActionSetting) | Modifies the settings for Rage. | 1× bestätigt |
| ModifyRecuperationPvE(ref ActionSetting) | Settings for Recuperation: from Phantom Oracle level 2, not on a member who carries it, and only on one it cleanses. | beschrieben |
| ModifyRevivePvE(ref ActionSetting) | Modifies the settings for Revive. | 1× bestätigt |
| ModifyRingingRespitePvE(ref ActionSetting) | Modifies the settings for Ringing Respite. | 1× bestätigt |
| ModifyRockyRollPvE(ref ActionSetting) | Settings of the action RockyRollPvE: sets IsTransformationAction, TargetType, IsFriendly, SpecialType, BackstepDistance. | abgeleitet |
| ModifyRomeosBalladPvE(ref ActionSetting) | Modifies the settings for Romeo's Ballad. | 1× bestätigt |
| ModifyRotosmashPvE(ref ActionSetting) | Settings of the action RotosmashPvE: sets IsTransformationAction. | abgeleitet |
| ModifyShirahadoriPvE(ref ActionSetting) | Modifies the settings for Shirahadori. | 1× bestätigt |
| ModifyShockCannonPvE(ref ActionSetting) | Modifies the settings for Shock Cannon. | beschrieben |
| ModifyShootHarderPvE(ref ActionSetting) | Settings of the action ShootHarderPvE: sets IsFriendly, IsQuestBattleAction, CreateConfig. | abgeleitet |
| ModifyShootHardPvE(ref ActionSetting) | Settings of the action ShootHardPvE: sets IsFriendly, IsQuestBattleAction, CreateConfig. | abgeleitet |
| ModifySilverCannonPvE(ref ActionSetting) | Modifies the settings for Silver Cannon. | beschrieben |
| ModifySmokePvE(ref ActionSetting) | Settings of the action SmokePvE: sets ActionCheck, IsFriendly, StatusProvide, TargetType. | abgeleitet |
| ModifySmokingGunPvE(ref ActionSetting) | Settings of the action SmokingGunPvE: sets IsFriendly, IsQuestBattleAction, CreateConfig. | abgeleitet |
| ModifyStarfallPvE(ref ActionSetting) | Modifies the settings for Starfall. | **verlässlich** |
| ModifySteadfastStancePvE(ref ActionSetting) | Modifies the settings for Steadfast Stance. | beschrieben |
| ModifyStealPvE(ref ActionSetting) | Modifies the settings for Steal. | 1× bestätigt |
| ModifyStepForthPvE(ref ActionSetting) | Settings of the action StepForthPvE: sets ActionCheck, IsFriendly, CreateConfig. | abgeleitet |
| ModifyStepForthPvE\_50473(ref ActionSetting) | Settings of the action StepForthPvE\_50473: sets ActionCheck, IsFriendly, CreateConfig. | abgeleitet |
| ModifyStepForthPvE\_50474(ref ActionSetting) | Settings of the action StepForthPvE\_50474: sets ActionCheck, IsFriendly, CreateConfig. | abgeleitet |
| ModifyStepForthPvE\_50475(ref ActionSetting) | Settings of the action StepForthPvE\_50475: sets ActionCheck, IsFriendly, CreateConfig. | abgeleitet |
| ModifyStepForthPvE\_50476(ref ActionSetting) | Settings of the action StepForthPvE\_50476: sets ActionCheck, IsFriendly, CreateConfig. | abgeleitet |
| ModifySunbathPvE(ref ActionSetting) | Modifies the settings for Sunbath. | beschrieben |
| ModifySunderingSpellbladePvE(ref ActionSetting) | Modifies the settings for Sundering Spellblade. | 1× bestätigt |
| ModifySuspendPvE(ref ActionSetting) | Modifies the settings for Suspend. | 1× bestätigt |
| ModifyTemptingTangoPvE(ref ActionSetting) | Modifies the settings for Tempting Tango. | beschrieben |
| ModifyTheShortGoodbyePvE(ref ActionSetting) | Settings of the action TheShortGoodbyePvE: sets IsFriendly, IsQuestBattleAction, CreateConfig. | abgeleitet |
| ModifyThickSkinPvE(ref ActionSetting) | Settings of the action ThickSkinPvE: sets IsFriendly, IsQuestBattleAction, StatusProvide, TargetType, CreateConfig. | abgeleitet |
| ModifyThunderstormPvE(ref ActionSetting) | Settings of the action ThunderstormPvE: sets ActionCheck, IsFriendly, AspectOverride, TargetStatusNeed, StatusFromSelf, CreateConfig. | abgeleitet |
| ModifyTrapDetectionPvE(ref ActionSetting) | Modifies the settings for Trap Detection. | 1× bestätigt |
| ModifyVariantCurePvE(ref ActionSetting) | Modifies the settings for Variant Cure PvE. | 1× bestätigt |
| ModifyVariantCurePvE\_33862(ref ActionSetting) | Modifies the settings for Variant Cure PvE with ID 33862. | 1× bestätigt |
| ModifyVariantCurePvE\_46939(ref ActionSetting) | Modifies the settings for Variant Cure PvE with ID 46939. | beschrieben |
| ModifyVariantEagleEyeShotPvE(ref ActionSetting) | Settings of the action VariantEagleEyeShotPvE: sets StatusNeed, TargetType, CreateConfig. | abgeleitet |
| ModifyVariantRaiseIiPvE(ref ActionSetting) | Modifies the settings for Variant Raise II PvE. No status is asked for: the text of Variant Raise Set names Variant Raise alone. | beschrieben |
| ModifyVariantRaisePvE(ref ActionSetting) | Modifies the settings for Variant Raise PvE. | beschrieben |
| ModifyVariantRampartPvE(ref ActionSetting) | Settings of the action VariantRampartPvE: sets StatusNeed, TargetType, StatusProvide. | abgeleitet |
| ModifyVariantRampartPvE\_33864(ref ActionSetting) | Settings of the action VariantRampartPvE\_33864: sets StatusNeed, TargetType, StatusProvide. | abgeleitet |
| ModifyVariantRampartPvE\_46941(ref ActionSetting) | Settings of the action VariantRampartPvE\_46941: sets StatusNeed, TargetType, StatusProvide. | abgeleitet |
| ModifyVariantSpiritDartPvE(ref ActionSetting) | Settings of the action VariantSpiritDartPvE: sets StatusNeed, TargetStatusProvide, CreateConfig. | abgeleitet |
| ModifyVariantSpiritDartPvE\_33863(ref ActionSetting) | Settings of the action VariantSpiritDartPvE\_33863: sets StatusNeed, TargetStatusProvide, CreateConfig. | abgeleitet |
| ModifyVariantSpiritDartPvE\_46940(ref ActionSetting) | Settings of the action VariantSpiritDartPvE\_46940: sets StatusNeed, TargetStatusProvide, CreateConfig. | abgeleitet |
| ModifyVariantUltimatumPvE(ref ActionSetting) | Settings of the action VariantUltimatumPvE: sets StatusNeed, TargetType, StatusProvide, CreateConfig. | abgeleitet |
| ModifyVigilancePvE(ref ActionSetting) | Modifies the settings for Vigilance. | 1× bestätigt |
| ModifyVoidFireIiPvE(ref ActionSetting) | Settings of the action VoidFireIiPvE: sets IsTransformationAction. | abgeleitet |
| ModifyVrilPvE(ref ActionSetting) | Modifies the settings for Vril PvE. | 1× bestätigt |
| ModifyVrilPvE\_9345(ref ActionSetting) | Modifies the settings for Vril PvE with ID 9345. | **verlässlich** |
| ModifyWeatherPvE(ref ActionSetting) | Does nothing: Weather is no action of its own, so nothing is set for it. | beschrieben |
| ModifyWisdomOnTheWindsPvE(ref ActionSetting) | Settings of the action WisdomOnTheWindsPvE: sets ActionCheck, TargetType, IsFriendly. | abgeleitet |
| ModifyWreckingBallPvE(ref ActionSetting) | Settings of the action WreckingBallPvE: sets IsTransformationAction. | abgeleitet |
| ModifyZeninagePvE(ref ActionSetting) | Modifies the settings for Zeninage. | 1× bestätigt |
| MonkLevel | = GetPhantomLevel(PhantomJob.Monk) | abgeleitet |
| MountRokkon | = DataCenter.MountRokkon | abgeleitet |
| MoveBackAbility(IAction, out IAction?) | Offers a duty ability that carries the player back, asked before the job's own on that command. Returns false here, for a duty's rotation to override. | beschrieben |
| MoveForwardAbility(IAction, out IAction?) | Offers a duty ability that carries the player forward, asked before the job's own on that command and never under Bind. Returns false here, for a duty's rotation to override. | beschrieben |
| MoveForwardGCD(out IAction?) | Offers a duty GCD that carries the player forward; the caller takes it only when it leaps more than 5 yalms. Returns false here, for a duty's rotation to override. | beschrieben |
| MyInterruptGCD(out IAction?) | Offers a duty GCD that interrupts an enemy's cast, asked before the job's own while an interrupt is due. Returns false here, for a duty's rotation to override. | beschrieben |
| MysticKnightLevel | = GetPhantomLevel(PhantomJob.MysticKnight) | abgeleitet |
| NecromancerLevel | = GetPhantomLevel(PhantomJob.Necromancer) | abgeleitet |
| NeedsViperBuffs | = DataCenter.Job == Job.VPR && (!ViperRotation.HasHunterAndSwift \|\| ViperRotation.WillSwiftEnd \|\| ViperRotation.WillHunterEnd) | abgeleitet |
| NinjaLevel | = GetPhantomLevel(PhantomJob.Ninja) | abgeleitet |
| NumberOfAllHostilesInMaxRange | How many hostile targets in max range (25 yalms) regardless of job. This is all can attack. | 1× bestätigt |
| NumberOfAllHostilesInRange | How many hostile targets in range? 25 for ranged jobs and healer, 3 for melee and tank. This is all can attack. | 1× bestätigt |
| NumberOfHostilesInMaxRange | How many hostile targets in max range (25 yalms) regardless of job | 1× bestätigt |
| NumberOfHostilesInRange | How many hostile targets in range? 25 for ranged jobs and healer, 3 for melee and tank. | 1× bestätigt |
| NumberOfHostilesInRangeOf(float) | Returns the number of hostile targets within the specified range from the player. The number of hostile targets within the given range. | 1× bestätigt |
| OnFrameUpdate() | Does nothing. | abgeleitet |
| OracleLevel | = GetPhantomLevel(PhantomJob.Oracle) | abgeleitet |
| PartyMembersAverHP | = DataCenter.PartyMembersAverHP | abgeleitet |
| PartyMembersForecastAverHP(bool) | PartyMembersAverHP carried forward to the moment a heal begun now would land, as "Heal ahead of incoming damage" promises for every healing threshold; with that setting off it is the same value (A519). | 1× bestätigt |
| Player | This is the player. | 1× bestätigt |
| ProtectiveAbility(IAction, out IAction?) | Protection and healing by a condition of the duty's own, asked ahead of the attack abilities, as CustomRotation.ProtectiveAbility. True if the ability can be used; otherwise, false. | 1× bestätigt |
| ProvokeAbility(IAction, out IAction?) | Offers a duty ability that takes an enemy's attention, asked before the job's own while provoking is due. Returns false here, for a duty's rotation to override. | beschrieben |
| ProvokeGCD(out IAction?) | Offers a duty GCD that takes an enemy's attention, asked before the job's own while provoking is due. Returns false here, for a duty's rotation to override. | beschrieben |
| QuestBattleActionIds | The specific duty action IDs that belong to this duty rotation. | 1× bestätigt |
| RaiseGCD(out IAction?) | Offers a duty GCD that raises a fallen player, asked before the job's own raise. Returns false here, for a duty's rotation to override. | beschrieben |
| RangerLevel | = GetPhantomLevel(PhantomJob.Ranger) | abgeleitet |
| RathalosEX | = DataCenter.RathalosEX | abgeleitet |
| RathalosNormal | = DataCenter.RathalosNormal | abgeleitet |
| RecuperationCleanses(IBattleChara) | Whether Recuperation cleanses this member: it takes a status only when it runs out itself, so one of his has to last longer than it, and a job with a cleanse of its own takes the status with its next one before that (concept 07, "Wer … | beschrieben |
| RedMageLevel | = GetPhantomLevel(PhantomJob.RedMage) | abgeleitet |
| RefreshPhantomLevels() | Reads the active phantom job and its level from the player's own statuses, at most about once per frame. Outside the Occult Crescent all levels become 0 and the job None. | beschrieben |
| SamuraiLevel | = GetPhantomLevel(PhantomJob.Samurai) | abgeleitet |
| SildihnSubterrane | = DataCenter.SildihnSubterrane | abgeleitet |
| SpeedAbility(IAction, out IAction?) | Offers a duty ability that speeds up movement, asked before the job's own. Returns false here, for a duty's rotation to override. | beschrieben |
| SummonerLevel | = GetPhantomLevel(PhantomJob.Summoner) | abgeleitet |
| TheMerchantsTale | = DataCenter.TheMerchantsTale | abgeleitet |
| TheMerchantsTaleAdvanced | = DataCenter.TheMerchantsTaleAdvanced | abgeleitet |
| ThiefLevel | = GetPhantomLevel(PhantomJob.Thief) | abgeleitet |
| TimeMageLevel | = GetPhantomLevel(PhantomJob.TimeMage) | abgeleitet |
| TryRecuperationSeconds(out float) | Reads how long Recuperation runs before it cleanses, from its effect text; false where the text names no duration. | beschrieben |
| WhiteMageLevel | = GetPhantomLevel(PhantomJob.WhiteMage) | abgeleitet |

## DutyRotation.PhantomJob

Lists the phantom jobs of the Occult Crescent; None stands for no phantom job or another area. Its numbers index the array of phantom levels. (beschrieben)

[DutyRotation.cs](../../RotationSolver/Rotations/Duties/DutyRotation.cs)

## EmanationDefault

Rotation "Beauty's Wicked Wiles". (abgeleitet)

[EmanationDefault.cs](../../RotationSolver/Rotations/Duties/EmanationDefault.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| DisplayDutyStatus() | Draws as text whether the two Vril actions are on a slot and how many charges they have. | beschrieben |
| EmergencyAbility(IAction, out IAction?) | Asks in this order: VrilPvE, VrilPvE\_9345, base.EmergencyAbility(). | abgeleitet |

## EmanationRotation

Serves as the empty base class of the duty rotations for the Emanation trial and its extreme version; it adds nothing to DutyRotation but those territories. (beschrieben)

[EmanationRotation.cs](../../RotationSolver/Rotations/Duties/EmanationRotation.cs)

## HardboiledDefault

Rotation "Hardboiled Reborn". (abgeleitet)

[HardboiledDefault.cs](../../RotationSolver/Rotations/Duties/HardboiledDefault.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| DefenseAreaGCD(out IAction?) | Asks in this order: ThickSkinPvE, base.DefenseAreaGCD(). | abgeleitet |
| DisplayDutyStatus() | Draws as text, for each of the duty's own actions such as Shoot Hard and Thick Skin, whether it is on a slot and how many charges it has. | beschrieben |
| EmergencyAbility(IAction, out IAction?) | Asks in this order: MoltingPythonPvE, base.EmergencyAbility(). | abgeleitet |
| GeneralAbility(IAction, out IAction?) | Asks in this order: NightStallionPvE, base.GeneralAbility(). | abgeleitet |
| GeneralGCD(out IAction?) | Asks in this order: TheShortGoodbyePvE, PulpFissionPvE, SmokingGunPvE, ShootHarderPvE, ShootHardPvE, base.GeneralGCD(). | abgeleitet |
| HealSingleGCD(out IAction?) | Asks in this order: ThickSkinPvE, base.HealSingleGCD(). | abgeleitet |

## HardboiledRotation

Serves as base for the rotation of the Hardboiled quest battle and names its actions, which replace the normal hotbar and so are not found in the duty action slots. (beschrieben)

[HardboiledRotation.cs](../../RotationSolver/Rotations/Duties/HardboiledRotation.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| QuestBattleActionIds | As DutyRotation.QuestBattleActionIds: The specific duty action IDs that belong to this duty rotation.  | abgeleitet |

## MonsterHunterDefault

Rotation "Monster Hunter". (abgeleitet)

[MonsterHunterDefault.Protective.cs](../../RotationSolver/Rotations/Duties/MonsterHunterDefault.Protective.cs) · [MonsterHunterDefault.cs](../../RotationSolver/Rotations/Duties/MonsterHunterDefault.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| ProtectiveAbility(IAction, out IAction?) | Offers the Mega Potion of the Rathalos or Arkveld fight ahead of the attack abilities when the player's forecast health is at or below its threshold. | beschrieben |

## MonsterHunterRotation

Serves as the empty base class of the duty rotations for the Monster Hunter fights (Rathalos, Arkveld); it adds nothing to DutyRotation but those territories. (beschrieben)

[MonsterHunterRotation.cs](../../RotationSolver/Rotations/Duties/MonsterHunterRotation.cs)

## OrbonneDefault

Rotation "Orbonne Monastery". (abgeleitet)

[OrbonneDefault.HeavenlyShield.cs](../../RotationSolver/Rotations/Duties/OrbonneDefault.HeavenlyShield.cs) · [OrbonneDefault.cs](../../RotationSolver/Rotations/Duties/OrbonneDefault.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| EmergencyAbility(IAction, out IAction?) | Concept 03, "Sonderaktionen und Ausnahmen einzelner Kämpfe" (A1486): before the party's mitigation. The shield takes the whole hit, and any action after it breaks it. | 1× bestätigt |
| GeneralAbility(IAction, out IAction?) | Asks in this order: HeavenlyShieldPvE, base.GeneralAbility(). | abgeleitet |
| GeneralGCD(out IAction?) | Asks in this order: HeavenlySwordPvE, base.GeneralGCD(). | abgeleitet |

## OrbonneRotation

Serves as the empty base class of the duty rotations for the Orbonne Monastery; it adds nothing to DutyRotation but that territory. (beschrieben)

[OrbonneRotation.cs](../../RotationSolver/Rotations/Duties/OrbonneRotation.cs)

## PhantomDefault

Serves as the default rotation of the phantom jobs of the Occult Crescent: offers their attacks, heals, raises, mitigation, interrupts and dispels by the options set. Phantom Aim waits for the job's next burst when that costs no use over the rest of the fight. (beschrieben)

[PhantomDefault.BurstAlignment.cs](../../RotationSolver/Rotations/Duties/PhantomDefault.BurstAlignment.cs) · [PhantomDefault.Oracle.cs](../../RotationSolver/Rotations/Duties/PhantomDefault.Oracle.cs) · [PhantomDefault.cs](../../RotationSolver/Rotations/Duties/PhantomDefault.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AttackAbility(IAction, out IAction?) | Asks in this order: base.AttackAbility(), PhantomDoomPvE, StealPvE, DrainTouchPvE, OccultLibraPvE, MesmerizePvE, PilferWeaponPvE, OccultCounterPvE, base.AttackAbility(), DrainTouchPvE, LancePvE, FumaShurikenPvE, LightningScrollPvE … | abgeleitet |
| DefenseAreaAbility(IAction, out IAction?) | Asks in this order: base.DefenseAreaAbility(), ImagePvE, QuickstepPvE, SteadfastStancePvE, DefendPvE, MightyMarchPvE, OccultUnicornPvE, PhantomRejuvenationPvE, OccultMageMasherPvE, TrapDetectionPvE, ShirahadoriPvE … | abgeleitet |
| DefenseAreaGCD(out IAction?) | Asks in this order: base.DefenseAreaGCD(), OccultMightyGuardPvE, OccultToadPvE, EarthenWallPvE, CloudyCaressPvE, BlessedRainPvE, base.DefenseAreaGCD(). | abgeleitet |
| DefenseSingleAbility(IAction, out IAction?) | Asks in this order: base.DefenseSingleAbility(), DefendPvE, OccultBlinkPvE, PledgePvE, PhantomGuardPvE, InvulnerabilityPvE, ShirahadoriPvE, base.DefenseSingleAbility(). | abgeleitet |
| DefenseSingleGCD(out IAction?) | Asks in this order: base.DefenseSingleGCD(), PrayPvE, base.DefenseSingleGCD(). | abgeleitet |
| DispelAbility(IAction, out IAction?) | Asks in this order: base.DispelAbility(), RecuperationPvE, base.DispelAbility(). | abgeleitet |
| DisplayDutyStatus() | Draws the base duty status and, for a phantom Oracle, how many cards are left in the prediction. | beschrieben |
| EmergencyAbility(IAction, out IAction?) | Asks in this order: VigilancePvE, HandleOraclePrediction(), base.EmergencyAbility(). | abgeleitet |
| EmergencyGCD(IAction?, out IAction?) | Asks in this order: HandleOraclePrediction(), base.EmergencyGCD(). | abgeleitet |
| GeneralAbility(IAction, out IAction?) | Asks in this order: base.GeneralAbility(), SmokePvE, MagicShellPvE, DefendPvE, BattleBellPvE, RingingRespitePvE, HerosRimePvE, OffensiveAriaPvE, PhantomAimPvE, DancePvE, OccultSprintPvE, SuspendPvE, OccultEtherPvE, OccultChakraPvE … | abgeleitet |
| GeneralGCD(out IAction?) | Asks in this order: base.GeneralGCD(), UseUtility(), UseNecromancer(), UseRedMage(), UseBlueMage(), UseSummoner(), UseBlackMage(), UseOtherPhantomJobs(), base.GeneralGCD(). | abgeleitet |
| GetActivePredictionCard() | Returns the phantom Oracle action whose prediction status the player carries now; null when there is none. | beschrieben |
| GetStatusForAction(IBaseAction) | Returns the prediction status that belongs to a phantom Oracle card; None for any other action. | beschrieben |
| HandleOraclePrediction(IAction?, out IAction?) | Asks in this order: StarfallPvE, InvulnerabilityPvE, CleansingPvE, card, \_currentCard. | abgeleitet |
| HealAreaAbility(IAction, out IAction?) | Asks in this order: base.HealAreaAbility(), BlessingPvE, PhantomJudgmentPvE, OccultElixirPvE, base.HealAreaAbility(). | abgeleitet |
| HealAreaGCD(out IAction?) | Asks in this order: base.HealAreaGCD(), OccultWhiteWindPvE, OccultCureIiiPvE, SunbathPvE, CloudyCaressPvE, base.HealAreaGCD(). | abgeleitet |
| HealSingleAbility(IAction, out IAction?) | Asks in this order: base.HealSingleAbility(), OccultHealPvE, BlessingPvE, PhantomJudgmentPvE, OccultPotionPvE, OccultChakraPvE, base.HealSingleAbility(). | abgeleitet |
| HealSingleGCD(out IAction?) | Asks in this order: base.HealSingleGCD(), OccultResuscitationPvE, OccultCureIiPvE\_49093, OccultCureIiPvE, PrayPvE, base.HealSingleGCD(). | abgeleitet |
| HoldForOwnWindow() | Under "Save Phantom Attacks": the job's own window is closed. Notes since when it stands open, so it is asked on every pass over the attacks. | 1× bestätigt |
| HoldsAimForBurst() | Whether a ready Phantom Aim waits for the burst: not in a burst now, the next one due in w s by the measured cadence, and waiting costs no use that runs in full before the hostile target falls ( CustomRotation.HoldCostsFullUse). | 1× bestätigt |
| InterruptAbility(IAction, out IAction?) | Asks in this order: base.InterruptAbility(), OccultFalconPvE, CleansingPvE, RomeosBalladPvE, base.InterruptAbility(). | abgeleitet |
| MoveForwardAbility(IAction, out IAction?) | Asks in this order: base.MoveForwardAbility(), OccultFeatherfootPvE, base.MoveForwardAbility(). | abgeleitet |
| MyInterruptGCD(out IAction?) | Asks in this order: base.MyInterruptGCD(), MineuchiPvE, base.MyInterruptGCD(). | abgeleitet |
| OnFrameUpdate() | UpdateOraclePrediction(); | abgeleitet |
| OwnBlazingEnds | True for a Mystic Knight whose own Blazing Spellblade buff is missing or ends within the refresh the action asks of its target's debuff. Another Mystic Knight's debuff on the target does not stand for it. | beschrieben |
| OwnWindowIsShort | Whether the job's own window ( CustomRotation.IsBursting) is a burst: open for no longer than a tincture lasts. Upstream's own version always answers yes, and several jobs name a buff they never let fall. | 1× bestätigt |
| RaiseGCD(out IAction?) | Asks in this order: base.RaiseGCD(), OccultRaisePvE, RevivePvE, base.RaiseGCD(). | abgeleitet |
| ResetDeck() | Fills the phantom Oracle's deck with all four cards and forgets the current one. | beschrieben |
| ShouldHoldBurst() | Returns whether phantom attacks should be saved: SaveForBurstWindow is on and the job's rotation is not in its burst window. | beschrieben |
| StarfallWaitsForRejuvenation() | Returns whether Starfall should wait because a running Phantom Rejuvenation will heal the player later than the next GCD and before the Starfall card runs out. Writes one trace line per wait. | beschrieben |
| UpdateOraclePrediction() | Follows the phantom Oracle's prediction: fills the deck when the first card shows, and takes a card out once the next one follows. Clears everything without a card or without the Oracle job. | beschrieben |
| UseBlackMage(out IAction?) | Asks in this order: OccultFlarePvE, OccultFireIiiPvE, OccultBlizzardIiiPvE, OccultThunderIiiPvE, OccultBlizzardIiiPvE, OccultFireIiiPvE. | abgeleitet |
| UseBlueMage(out IAction?) | Asks in this order: OccultMissilePvE, OccultAquaBreathPvE, OccultAeroIiiPvE, OccultAeroIiPvE, OccultAeroPvE. | abgeleitet |
| UseNecromancer(out IAction?) | Asks in this order: ChaosDrivePvE, HellWindPvE, DeepFreezePvE, DoomsdayPvE, DeepFreezePvE. | abgeleitet |
| UseOtherPhantomJobs(out IAction?) | Asks in this order: OccultJumpPvE, OccultHolyPvE, DeadlyBlowPvE, OccultQuickPvE, BlazingSpellbladePvE, HolySpellbladePvE, SunderingSpellbladePvE, PhantomSwordDancePvE, TemptingTangoPvE, JitterbugPvE, MysteryWaltzPvE, FinisherPvE … | abgeleitet |
| UseRedMage(out IAction?) | Asks in this order: OccultBlizzardIiPvE, OccultThunderIiPvE, OccultFireIiPvE. | abgeleitet |
| UseSummoner(out IAction?) | Asks in this order: MegaflarePvE, ThunderstormPvE, JudgmentBoltPvE, HellfirePvE, ThunderstormPvE, JudgmentBoltPvE, HellfirePvE. | abgeleitet |
| UseUtility(out IAction?) | Asks in this order: AetherialGainPvE, HastyMiragePvE, OccultDispelPvE. | abgeleitet |
| WaitsForBurst(IBaseAction) | Under "Save Phantom Attacks", for a job whose window is no burst: attack waits for the burst the clock expects (a gap as long as a tincture lasts) when it loses no use over the time the target has left - ⌊R/r⌋ = ⌊(R − w)/r⌋ with r its … | 1× bestätigt |

## PhantomDefault.DarkShockCannonImmuneStrategy

One of DarkCannon, ShockCannon. (abgeleitet)

[PhantomDefault.cs](../../RotationSolver/Rotations/Duties/PhantomDefault.cs)

## PhantomDefault.DarkShockCannonStrategy

One of DarkCannon, ShockCannon. (abgeleitet)

[PhantomDefault.cs](../../RotationSolver/Rotations/Duties/PhantomDefault.cs)

## PhantomDefault.DrainTouchStatusStrategy

One of DrainTouchOnly, NoDrainTouch, EitherDrainTouch. (abgeleitet)

[PhantomDefault.cs](../../RotationSolver/Rotations/Duties/PhantomDefault.cs)

## PhantomJobExtensions

Holds the extension that gives phantom jobs their Chinese names. (beschrieben)

[PhantomRotation.cs](../../RotationSolver/Rotations/Duties/PhantomRotation.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| CNString(DutyRotation.PhantomJob) | Returns the Chinese name of a phantom job; jobs without one, such as Ninja or White Mage, return their English enum name. | beschrieben |

## PhantomRotation

Represents a rotation for phantom duties in the game. (1× bestätigt)

[PhantomRotation.cs](../../RotationSolver/Rotations/Duties/PhantomRotation.cs)

## VariantDefault

Rotation "Variant Default". (abgeleitet)

[VariantDefault.cs](../../RotationSolver/Rotations/Duties/VariantDefault.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AttackAbility(IAction, out IAction?) | Asks in this order: VariantEagleEyeShotPvE, VariantSpiritDartPvE\_46940, VariantSpiritDartPvE\_33863, VariantSpiritDartPvE, base.AttackAbility(). | abgeleitet |
| DefenseSingleAbility(IAction, out IAction?) | Asks in this order: VariantRampartPvE\_46941, VariantRampartPvE\_33864, VariantRampartPvE, base.DefenseSingleAbility(). | abgeleitet |
| GeneralAbility(IAction, out IAction?) | Asks in this order: VariantRampartPvE\_46941, VariantRampartPvE\_33864, VariantRampartPvE, VariantUltimatumPvE, base.GeneralAbility(). | abgeleitet |
| HealSingleGCD(out IAction?) | Asks in this order: VariantCurePvE\_46939, VariantCurePvE\_33862, VariantCurePvE, base.HealSingleGCD(). | abgeleitet |
| ProvokeAbility(IAction, out IAction?) | Asks in this order: VariantUltimatumPvE, base.ProvokeAbility(). | abgeleitet |
| RaiseGCD(out IAction?) | Asks in this order: VariantRaisePvE, VariantRaiseIiPvE, base.RaiseGCD(). | abgeleitet |

## VariantRotation

Represents a rotation for variant duties in the game. (1× bestätigt)

[VariantRotation.cs](../../RotationSolver/Rotations/Duties/VariantRotation.cs)
