# Rotations.Tank.Paladin

<!-- Written by function_docs.py; changes here are overwritten. -->

Basisklasse des Jobs Paladin mit seinen Aktionen und die Rotationen für ihn.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

## PaladinRotation

Base class of all Paladin rotations: Oath Gauge, status and ready checks, Hallowed Ground as invulnerability, and the settings of every PvE and PvP action of the job. (beschrieben)

[PaladinRotation.TankEnmity.cs](../../RotationSolver/Rotations/Tank/Paladin/PaladinRotation.TankEnmity.cs) · [PaladinRotation.TankPickUp.cs](../../RotationSolver/Rotations/Tank/Paladin/PaladinRotation.TankPickUp.cs) · [PaladinRotation.cs](../../RotationSolver/Rotations/Tank/Paladin/PaladinRotation.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AreaCombo(out IAction?) | Asks in this order: ProminencePvE, TotalEclipsePvE. | abgeleitet |
| AreaComboPays | True when Total Eclipse and Prominence should be used: always in tank stance with a party, else when their mean potency on the enemies hit is at least that of the single-target weaponskills, or a potency is not stated. | beschrieben |
| BladeOfFaithReady | = Service.GetAdjustedActionId(ActionID.ConfiteorPvE) == ActionID.BladeOfFaithPvE | abgeleitet |
| BladeOfHonorReady | = Service.GetAdjustedActionId(ActionID.ImperatorPvE) == ActionID.BladeOfHonorPvE | abgeleitet |
| BladeOfTruthPvPReady | = Service.GetAdjustedActionId(ActionID.BladeOfFaithPvP) == ActionID.BladeOfTruthPvP | abgeleitet |
| BladeOfTruthReady | = Service.GetAdjustedActionId(ActionID.ConfiteorPvE) == ActionID.BladeOfTruthPvE | abgeleitet |
| BladeOfValorPvPReady | = Service.GetAdjustedActionId(ActionID.BladeOfFaithPvP) == ActionID.BladeOfValorPvP | abgeleitet |
| BladeOfValorReady | = Service.GetAdjustedActionId(ActionID.ConfiteorPvE) == ActionID.BladeOfValorPvE | abgeleitet |
| CanHealAreaAbility | = false | abgeleitet |
| ConfiteorPvPReady | = Service.GetAdjustedActionId(ActionID.ImperatorPvP) == ActionID.ConfiteorPvP | abgeleitet |
| DisplayBaseStatus() | Draws the Paladin's debug lines: Requiescat stacks, Oath Gauge, status flags and which steps of the Confiteor and Atonement combos are ready. | beschrieben |
| HasAtonementReady | = StatusHelper.PlayerHasStatus(true, StatusID.AtonementReady) | abgeleitet |
| HasConfiteorReady | = StatusHelper.PlayerHasStatus(true, StatusID.ConfiteorReady) | abgeleitet |
| HasDivineMight | = StatusHelper.PlayerHasStatus(true, StatusID.DivineMight) | abgeleitet |
| HasFightOrFlight | = StatusHelper.PlayerHasStatus(true, StatusID.FightOrFlight) | abgeleitet |
| Invulnerability | = HallowedGroundPvE | abgeleitet |
| IsBursting() | Returns true while Fight or Flight is up or still more than 15 seconds from being ready; false only shortly before it returns and while it stands ready unused. Read by the phantom actions. | beschrieben |
| MedicineType | = MedicineType.Strength | abgeleitet |
| ModifyAtonementPvE(ref ActionSetting) | Settings of the action AtonementPvE: sets ActionCheck, StatusProvide. | abgeleitet |
| ModifyAtonementPvP(ref ActionSetting) | Settings of the action AtonementPvP: sets StatusNeed, MPOverride. | abgeleitet |
| ModifyBladeOfFaithPvE(ref ActionSetting) | Settings of the action BladeOfFaithPvE: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifyBladeOfFaithPvP(ref ActionSetting) | Settings of the action BladeOfFaithPvP: sets StatusNeed, MPOverride, CreateConfig. | abgeleitet |
| ModifyBladeOfHonorPvE(ref ActionSetting) | Settings of the action BladeOfHonorPvE: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifyBladeOfTruthPvE(ref ActionSetting) | Settings of the action BladeOfTruthPvE: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifyBladeOfTruthPvP(ref ActionSetting) | Settings of the action BladeOfTruthPvP: sets CreateConfig. | abgeleitet |
| ModifyBladeOfValorPvE(ref ActionSetting) | Settings of the action BladeOfValorPvE: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifyBladeOfValorPvP(ref ActionSetting) | Settings of the action BladeOfValorPvP: sets CreateConfig. | abgeleitet |
| ModifyBulwarkPvE(ref ActionSetting) | Settings of the action BulwarkPvE: sets StatusProvide, IsFriendly. | abgeleitet |
| ModifyCircleOfScornPvE(ref ActionSetting) | Settings of the action CircleOfScornPvE: sets TargetStatusProvide, CreateConfig. | abgeleitet |
| ModifyClemencyPvE(ref ActionSetting) | Settings of the action ClemencyPvE: sets UnlockedByQuestID, IsFriendly, GCDSingleHeal. | abgeleitet |
| ModifyConfiteorPvE(ref ActionSetting) | Settings of the action ConfiteorPvE: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifyConfiteorPvP(ref ActionSetting) | Settings of the action ConfiteorPvP: sets ActionCheck, CreateConfig. | abgeleitet |
| ModifyCoverPvE(ref ActionSetting) | Settings of the action CoverPvE: sets StatusProvide, TargetStatusProvide, ActionCheck, UnlockedByQuestID, TargetType, IsFriendly. | abgeleitet |
| ModifyDivineVeilPvE(ref ActionSetting) | Settings of the action DivineVeilPvE: sets UnlockedByQuestID, StatusProvide, IsFriendly. | abgeleitet |
| ModifyExpiacionPvE(ref ActionSetting) | Settings of the action ExpiacionPvE: sets CreateConfig. | abgeleitet |
| ModifyFastBladePvE(ref ActionSetting) | Settings of the action FastBladePvE: changes nothing. | abgeleitet |
| ModifyFastBladePvP(ref ActionSetting) | Settings of the action FastBladePvP: changes nothing. | abgeleitet |
| ModifyFightOrFlightPvE(ref ActionSetting) | Settings of the action FightOrFlightPvE: sets StatusProvide, CreateConfig, IsFriendly. | abgeleitet |
| ModifyGoringBladePvE(ref ActionSetting) | Settings of the action GoringBladePvE: sets UnlockedByQuestID, StatusNeed. | abgeleitet |
| ModifyGuardianPvE(ref ActionSetting) | Settings of the action GuardianPvE: sets StatusProvide, TargetType, IsFriendly. | abgeleitet |
| ModifyGuardianPvP(ref ActionSetting) | Settings of the action GuardianPvP: sets StatusNeed, TargetType, IsFriendly, SpecialType. | abgeleitet |
| ModifyHallowedGroundPvE(ref ActionSetting) | Settings of the action HallowedGroundPvE: sets StatusProvide, UnlockedByQuestID, ActionCheck, IsFriendly. | abgeleitet |
| ModifyHolyCirclePvE(ref ActionSetting) | Settings of the action HolyCirclePvE: sets CreateConfig. | abgeleitet |
| ModifyHolySheltronPvE(ref ActionSetting) | Settings of the action HolySheltronPvE: sets ActionCheck, StatusProvide, UnlockedByQuestID, TargetType, IsFriendly. | abgeleitet |
| ModifyHolySheltronPvP(ref ActionSetting) | Settings of the action HolySheltronPvP: sets IsFriendly. | abgeleitet |
| ModifyHolySpiritPvE(ref ActionSetting) | Settings of the action HolySpiritPvE: changes nothing. | abgeleitet |
| ModifyHolySpiritPvP(ref ActionSetting) | Settings of the action HolySpiritPvP: changes nothing. | abgeleitet |
| ModifyImperatorPvE(ref ActionSetting) | Settings of the action ImperatorPvE: sets StatusProvide, CreateConfig. | abgeleitet |
| ModifyImperatorPvP(ref ActionSetting) | Settings of the action ImperatorPvP: sets CreateConfig. | abgeleitet |
| ModifyIntervenePvE(ref ActionSetting) | Settings of the action IntervenePvE: sets SpecialType, CanTarget. | abgeleitet |
| ModifyIntervenePvP(ref ActionSetting) | Settings of the action IntervenePvP: sets SpecialType, CanTarget. | abgeleitet |
| ModifyInterventionPvE(ref ActionSetting) | Settings of the action InterventionPvE: sets ActionCheck, StatusFromSelf, TargetStatusNeed, TargetStatusProvide. | abgeleitet |
| ModifyIronWillPvE(ref ActionSetting) | Settings of the action IronWillPvE: sets IsFriendly. | abgeleitet |
| ModifyPassageOfArmsPvE(ref ActionSetting) | Settings of the action PassageOfArmsPvE: sets StatusProvide, UnlockedByQuestID, IsFriendly. | abgeleitet |
| ModifyProminencePvE(ref ActionSetting) | Settings of the action ProminencePvE: sets StatusProvide, ComboIds, UnlockedByQuestID, CreateConfig. | abgeleitet |
| ModifyRageOfHalonePvE(ref ActionSetting) | Settings of the action RageOfHalonePvE: sets ComboIds. | abgeleitet |
| ModifyReleaseIronWillPvE(ref ActionSetting) | Settings of the action ReleaseIronWillPvE: sets IsFriendly. | abgeleitet |
| ModifyRequiescatPvE(ref ActionSetting) | Settings of the action RequiescatPvE: sets StatusProvide, CreateConfig. | abgeleitet |
| ModifyRiotBladePvE(ref ActionSetting) | Settings of the action RiotBladePvE: sets ComboIds. | abgeleitet |
| ModifyRiotBladePvP(ref ActionSetting) | Settings of the action RiotBladePvP: sets ComboIds. | abgeleitet |
| ModifyRoyalAuthorityPvE(ref ActionSetting) | Settings of the action RoyalAuthorityPvE: sets StatusProvide, ComboIds, UnlockedByQuestID. | abgeleitet |
| ModifyRoyalAuthorityPvP(ref ActionSetting) | Settings of the action RoyalAuthorityPvP: sets ComboIds. | abgeleitet |
| ModifySentinelPvE(ref ActionSetting) | Settings of the action SentinelPvE: sets StatusProvide, TargetType, IsFriendly. | abgeleitet |
| ModifySepulchrePvE(ref ActionSetting) | Settings of the action SepulchrePvE: sets ActionCheck. | abgeleitet |
| ModifySepulchrePvP(ref ActionSetting) | Settings of the action SepulchrePvP: sets StatusNeed, MPOverride. | abgeleitet |
| ModifySheltronPvE(ref ActionSetting) | Settings of the action SheltronPvE: sets ActionCheck, StatusProvide, UnlockedByQuestID, TargetType, IsFriendly. | abgeleitet |
| ModifyShieldBashPvE(ref ActionSetting) | Settings of the action ShieldBashPvE: sets TargetStatusProvide, TargetType. | abgeleitet |
| ModifyShieldLobPvE(ref ActionSetting) | Settings of the action ShieldLobPvE: sets SpecialType, UnlockedByQuestID. | abgeleitet |
| ModifyShieldSmitePvP(ref ActionSetting) | Settings of the action ShieldSmitePvP: sets CreateConfig. | abgeleitet |
| ModifySpiritsWithinPvE(ref ActionSetting) | Settings of the action SpiritsWithinPvE: sets UnlockedByQuestID. | abgeleitet |
| ModifySupplicationPvE(ref ActionSetting) | Settings of the action SupplicationPvE: sets ActionCheck, StatusProvide. | abgeleitet |
| ModifySupplicationPvP(ref ActionSetting) | Settings of the action SupplicationPvP: sets StatusNeed, MPOverride. | abgeleitet |
| ModifyTotalEclipsePvE(ref ActionSetting) | Settings of the action TotalEclipsePvE: sets CreateConfig. | abgeleitet |
| NoRoomForAreaCombo | True when a stack of Requiescat would be lost if another GCD went in between: its time left is no longer than its stacks need, one GCD each. False while stacks stand with time to spare. | beschrieben |
| OathGauge | Gets the current level of the Oath gauge. | **verlässlich** |
| ProvokeGCD(out IAction?) | Offers Shield Lob on an enemy that attacks a member who is no tank while Provoke does not come back within this GCD. False without the tank stance, in PvP, without an enemy to provoke, or where the area combo fetches that enemy. | beschrieben |
| RequiescatStacks | Holds the remaining amount of Requiescat stacks | 1× bestätigt |
| SepulchreReady | = Service.GetAdjustedActionId(ActionID.AtonementPvE) == ActionID.SepulchrePvE | abgeleitet |
| SupplicationReady | = Service.GetAdjustedActionId(ActionID.AtonementPvE) == ActionID.SupplicationPvE | abgeleitet |
| TankStance | = IronWillPvE | abgeleitet |

## PLD_DefaultPvP

Rotation "Default PVP". (abgeleitet)

[PLD_Default.PVP.cs](../../RotationSolver/Rotations/Tank/Paladin/PLD_Default.PVP.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AttackAbility(IAction, out IAction?) | Asks in this order: HolySheltronPvP, RampagePvP, FullSwingPvP, ImperatorPvP, IntervenePvP, base.AttackAbility(). | abgeleitet |
| DefenseSingleAbility(IAction, out IAction?) | Asks in this order: RampartPvP, HolySheltronPvP, base.DefenseSingleAbility(). | abgeleitet |
| GeneralAbility(IAction, out IAction?) | Asks in this order: GuardianPvP, base.GeneralAbility(). | abgeleitet |
| GeneralGCD(out IAction?) | Asks in this order: ShieldSmitePvP, BladeOfFaithPvP, BladeOfTruthPvP, BladeOfValorPvP, ConfiteorPvP, HolySpiritPvP, AtonementPvP, SupplicationPvP, SepulchrePvP, RoyalAuthorityPvP, RiotBladePvP, FastBladePvP, HolySpiritPvP … | abgeleitet |

## PLD_DefaultPvP.GuardianUsage

One of NoGuardianUse, GuardianFree, HallowedGuardianFree. (abgeleitet)

[PLD_Default.PVP.cs](../../RotationSolver/Rotations/Tank/Paladin/PLD_Default.PVP.cs)

## PLD_Reborn

Rotation "Reborn". (abgeleitet)

[PLD_Reborn.TankProtection.cs](../../RotationSolver/Rotations/Tank/Paladin/PLD_Reborn.TankProtection.cs) · [PLD_Reborn.Universal.cs](../../RotationSolver/Rotations/Tank/Paladin/PLD_Reborn.Universal.cs) · [PLD_Reborn.cs](../../RotationSolver/Rotations/Tank/Paladin/PLD_Reborn.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AttackAbility(IAction, out IAction?) | Asks in this order: BladeOfHonorPvE, CircleOfScornPvE, ExpiacionPvE, SpiritsWithinPvE, IntervenePvE, base.AttackAbility(). | abgeleitet |
| BurstMedicineWindow | = HasFightOrFlight | abgeleitet |
| CanHealSingleSpell | = base.CanHealSingleSpell && GcdHealsAllowed(GCDHeal) | abgeleitet |
| CountDownAction(float) | Returns Holy Spirit once the seconds left fall below its cast time plus CountDownAhead, before that Divine Veil with DivineVeilCountdown on, otherwise the base choice. | beschrieben |
| DefenseAreaAbility(IAction, out IAction?) | Asks in this order: base.DefenseAreaAbility(), DivineVeilPvE, PassageOfArmsPvE, ReprisalPvE, base.DefenseAreaAbility(). | abgeleitet |
| DefenseSingleAbility(IAction, out IAction?) | Asks in this order: ArmsLengthPvE, BigMitigationForTankbuster(), BulwarkPvE, UseOath(), StaggeredBigMitigation(), ReprisalPvE, HelpTankbusterTarget(), base.DefenseSingleAbility(). | abgeleitet |
| DisplayRotationStatus() | ImGui.Text($"Use Oath: {UseOath(out \_)}"); | abgeleitet |
| EmergencyAbility(IAction, out IAction?) | Asks in this order: HallowedGroundPvE, InterventionBelow(), CoverPvE, FightOrFlightPvE, ImperatorPvE, RequiescatPvE, base.EmergencyAbility(). | abgeleitet |
| GeneralAbility(IAction, out IAction?) | Asks in this order: UseOath(), base.GeneralAbility(). | abgeleitet |
| GeneralGCD(out IAction?) | Asks in this order: ConfiteorPvE, GoringBladePvE, AtonementPvE, RageOfHalonePvE, TotalEclipsePvE, RiotBladePvE, FastBladePvE, RageOfHalonePvE, SupplicationPvE, HolySpiritPvE, RageOfHalonePvE, SepulchrePvE, HolyCirclePvE, ProminencePvE … | abgeleitet |
| HasOwnArmsLengthPullRule | = true | abgeleitet |
| HealSingleGCD(out IAction?) | Asks in this order: ClemencyPvE, base.HealSingleGCD(). | abgeleitet |
| InterventionBelow(float, bool, out IAction?) | Offers Intervention on the member most in danger at or below the threshold; without alsoWithoutStance only on members in tank stance. | beschrieben |
| MoveForwardAbility(IAction, out IAction?) | Asks in this order: IntervenePvE, base.MoveForwardAbility(). | abgeleitet |
| MyInterruptGCD(out IAction?) | Asks in this order: ShieldBashPvE, base.MyInterruptGCD(). | abgeleitet |
| UseOath(out IAction?) | Asks in this order: InterventionBelow(), HolySheltronPvE, SheltronPvE. | abgeleitet |
