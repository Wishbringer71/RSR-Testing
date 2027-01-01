# Rotations.Melee.Ninja.NIN_Reborn

<!-- Written by function_docs.py; changes here are overwritten. -->

Ein Typ aus Rotations.Melee.Ninja.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

## NIN_Reborn

Concept 01, NIN, "Meisui geht erst, wenn seine 50 Ninki in die Leiste passen" and "Flächenwahl nach Potenz" (A1764). (beschrieben)

[NIN_Reborn.Ninki.cs](../../RotationSolver/Rotations/Melee/Ninja/NIN_Reborn.Ninki.cs) · [NIN_Reborn.Universal.cs](../../RotationSolver/Rotations/Melee/Ninja/NIN_Reborn.Universal.cs) · [NIN_Reborn.cs](../../RotationSolver/Rotations/Melee/Ninja/NIN_Reborn.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AttackAbility(IAction, out IAction?) | Defines attack abilities to use during combat, overriding the base class implementation. | beschrieben |
| BurstMedicineWindow | True while the effect of Trick Attack or Kunai's Bane runs and no ninjutsu is being prepared, by mudra or under Ten Chi Jin, where the game lets only ninjutsu through; a Rabbit Medium counts as none. The tincture waits for this. | beschrieben |
| CanPrepare(IBaseAction) | = action.IsEnabled && action.Info.EnoughLevelAndQuest() | abgeleitet |
| ChoiceNinjutsu() | Sets the next ninjutsu to aim for. | beschrieben |
| ClearNinjutsu() | Clears the ninjutsu action aim, effectively resetting any planned ninjutsu action. | 1× bestätigt |
| CountDownAction(float) | Logic to determine the action to take during the countdown phase before combat starts. | 1× bestätigt |
| DisplayRotationStatus() | Draws the ninjutsu state for the diagnostics display: the aim cleared last, the current aim and the action the Ninjutsu button shows now. | beschrieben |
| DoDoton(out IAction?) | Carries out a queued Doton one press at a time, read from what the Ninjutsu button shows: Ten, Jin, Chi, then the Ninjutsu. | beschrieben |
| DoFumaShuriken(out IAction?) | Carries out a queued Fuma Shuriken one press at a time, read from what the Ninjutsu button shows: Ten, then the Ninjutsu. Drops the aim when the mudras failed into Rabbit Medium. Not begun while Kassatsu is kept for the Trick Attack window. | beschrieben |
| DoGokaMekkyaku(out IAction?) | Carries out a queued Goka Mekkyaku, the pack's Ninjutsu under Kassatsu, one press at a time from what the Ninjutsu button shows: Chi, Ten, then the Ninjutsu. | beschrieben |
| DoHuton(out IAction?) | Carries out a queued Huton one press at a time, read from what the Ninjutsu button shows: Chi, Jin, Ten, then the Ninjutsu. | beschrieben |
| DoHyoshoRanryu(out IAction?) | Carries out a queued Hyosho Ranryu under Kassatsu one press at a time, read from what the Ninjutsu button shows: Chi, Jin, then the Ninjutsu. | beschrieben |
| DoHyoton(out IAction?) | Carries out a queued Hyoton one press at a time, read from what the Ninjutsu button shows: Chi, Jin, then the Ninjutsu. Drops the aim when the mudras failed into Rabbit Medium. Not begun while Kassatsu is kept for the Trick Attack window. | beschrieben |
| DoKaton(out IAction?) | Carries out a queued Katon one press at a time, read from what the Ninjutsu button shows: Chi, Ten, then the Ninjutsu. Drops the aim when the mudras failed into Rabbit Medium. Not begun while Kassatsu is kept for the Trick Attack window. | beschrieben |
| DoRabbitMedium(out IAction?) | Clears up after a failed mudra: while the Ninjutsu button shows Rabbit Medium it uses that, and if it cannot be used drops the queued Ninjutsu so that a new one can be chosen. False in every other state. | beschrieben |
| DoRaiton(out IAction?) | Carries out a queued Raiton one press at a time, read from what the Ninjutsu button shows: Ten, Chi, then the Ninjutsu. Drops the aim when the mudras failed into Rabbit Medium. Not begun while Kassatsu is kept for the Trick Attack window. | beschrieben |
| DoSuiton(out IAction?) | Carries out a queued Suiton one press at a time, read from what the Ninjutsu button shows: Ten, Chi, Jin, then the Ninjutsu. | beschrieben |
| DoTenChiJin(out IAction?) | Gives the next of the three steps under Ten Chi Jin, read from what the mudra buttons show. | beschrieben |
| DotonCurrent | = AdjustId(ActionID.NinjutsuPvE) == ActionID.DotonPvE | abgeleitet |
| DotonHolds | The enemies around the Ninja live through Doton's duration and stay in the patch; a pack still following its tank walks out of it (concept 03, "Schadensflächen erst, wo die Gegner bleiben", A345, A350). | beschrieben |
| EmergencyAbility(IAction, out IAction?) | Determines the emergency abilities to use, overriding the base class implementation. | beschrieben |
| EmergencyGCD(IAction?, out IAction?) | As CustomRotation.EmergencyGCD: Attempts to use the Emergency GCD action. | Auszug |
| FirstChi | = HasKassatsu ? ChiPvE\_18806 : ChiPvE | abgeleitet |
| FirstTen | = HasKassatsu ? TenPvE\_18805 : TenPvE | abgeleitet |
| FumaShurikenCurrent | = AdjustId(ActionID.NinjutsuPvE) == ActionID.FumaShurikenPvE | abgeleitet |
| GeneralGCD(out IAction?) | As CustomRotation.GeneralGCD: Attempts to use the General GCD action. | Auszug |
| GokaMekkyakuCurrent | = AdjustId(ActionID.NinjutsuPvE) == ActionID.GokaMekkyakuPvE | abgeleitet |
| HasMudraTargets(IBaseAction) | = action.TargetInfo.FindTarget(false, true, true, default) != null | abgeleitet |
| HealSingleAbility(IAction, out IAction?) | As CustomRotation.HealSingleAbility: The ability that heals a single character. Asks in this order, each under conditions of its own: SecondWindPvE, BloodbathPvE, base.HealSingleAbility(). | Auszug |
| HoldAutomaticAbilities | = WaitingForActionUpdate \|\| (\_ninActionAim != null && !NoActiveNinjutsu && !RabbitMediumCurrent) | abgeleitet |
| HoldEnhancedKassatsu | True while an enhanced Kassatsu ninjutsu waits for Trick Attack or Kunai's Bane: no mudra under way, Kassatsu lasts at least two more GCDs and the trick comes back before Kassatsu runs out. | beschrieben |
| HutonCurrent | = AdjustId(ActionID.NinjutsuPvE) == ActionID.HutonPvE | abgeleitet |
| HyoshoRanryuCurrent | = AdjustId(ActionID.NinjutsuPvE) == ActionID.HyoshoRanryuPvE | abgeleitet |
| HyotonCurrent | = AdjustId(ActionID.NinjutsuPvE) == ActionID.HyotonPvE | abgeleitet |
| KassatsuWindow | = InTrickAttack \|\| !TrickComes \|\| (IsShadowWalking && TrickAttackPvE.Cooldown.WillHaveOneCharge(5)) | abgeleitet |
| KatonCurrent | = AdjustId(ActionID.NinjutsuPvE) == ActionID.KatonPvE | abgeleitet |
| KeepKassatsuinBurst | True while a Ninjutsu other than the enhanced ones, Suiton and Huton waits under Kassatsu for Trick Attack or Kunai's Bane: outside the trick, no mudra under way, Kassatsu lasting at least two more GCDs and the trick to come. | beschrieben |
| MeisuiWithRoom(out IAction?) | Meisui, and ahead of it a spender while its 50 Ninki do not fit on the gauge: they would be lost, and the spender after Meisui carries its higher potency all the same. With no spender usable Meisui goes at once, before Shadow Walker ends. | beschrieben |
| MoveForwardGCD(out IAction?) | Defines logic for actions to take when moving forward during combat. This attribute associates the method with the Forked Raiju PvE action, indicating it's a relevant ability when considering movement-based actions. | 1× bestätigt |
| NinkiOverflowsWith(uint) | Whether the gauge, with what actionId puts on it by its tooltip, would pass its maximum. | beschrieben |
| NoActiveNinjutsu | = AdjustId(ActionID.NinjutsuPvE) == ActionID.NinjutsuPvE | abgeleitet |
| OnFrameUpdate() | Keeps the ninjutsu aim current each frame: clears it when the ninjutsu went out, failed as Rabbit Medium, lost Kassatsu or combat ended, and chooses a new one with enemies in maximum range (out of combat only with CombatMudra and full … | beschrieben |
| RabbitMediumCurrent | = AdjustId(ActionID.NinjutsuPvE) == ActionID.RabbitMediumPvE | abgeleitet |
| RaitonCurrent | = AdjustId(ActionID.NinjutsuPvE) == ActionID.RaitonPvE | abgeleitet |
| SetNinjutsu(IBaseAction) | Sets the ninjutsu to aim for and forgets the last sent step when the aim changes; ignored for null, during Rabbit Medium and while mudras for an existing aim are already under way. | beschrieben |
| SpendNinki(out IAction?) | Spends 50 Ninki: Hellfrog Medium or its upgrade where it deals more to the enemies it reaches, else Bhavacakra or its upgrade. False when neither can go. | beschrieben |
| SuitonCurrent | = AdjustId(ActionID.NinjutsuPvE) == ActionID.SuitonPvE | abgeleitet |
| SuitonFollowsKassatsu | Kassatsu runs without Shadow Walker, and a mudra charge is there before Trick Attack or Kunai's Bane comes back: the strong ninjutsu takes Kassatsu now and Suiton follows on that charge. | beschrieben |
| SuitonWindow | = ShadowWalkerNeeded && TrickAttackPvE.Cooldown.WillHaveOneCharge(10) | abgeleitet |
| TrickAction | = KunaisBanePvE.EnoughLevel ? KunaisBanePvE : TrickAttackPvE | abgeleitet |
| TrickComes | Whether RSR opens the window at all: Trick Attack or Kunai's Bane learned, switched on and the burst on, and a Ninjutsu that grants the Shadow Walker they need. | 1× bestätigt |
| TrickWaits | Trick Attack or Kunai's Bane waits for the next fight: Suiton and Kassatsu, which only prepare it, wait with it (concept 14, "Ninja: das Fenster um Kunai's Bane", A1292). | 1× bestätigt |
| TryUseAction(IAction) | Sends the action to the game; for a mudra or the aimed ninjutsu it returns false without sending while the same step is still waiting for the game's answer, and records step, time and ninjutsu stage of each successful press. | beschrieben |
| WaitingForActionUpdate | = \_dispatchedStep != null && Environment.TickCount64 - \_dispatchedAt \< MudraUpdateTimeoutMs && AdjustId(ActionID.NinjutsuPvE) == \_stageAtDispatch | abgeleitet |
