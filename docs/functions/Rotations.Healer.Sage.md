# Rotations.Healer.Sage

<!-- Written by function_docs.py; changes here are overwritten. -->

Basisklasse des Jobs Sage mit seinen Aktionen und die Rotationen für ihn.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

## BeirutaSGE.CountdownShieldStrategy

One of None, EukrasianPrognosis, ZoeEukrasianPrognosis, EukrasianDiagnosisKardionTank, EukrasianDiagnosisBothTanks. (abgeleitet)

[BeirutaSGE.cs](../../RotationSolver/Rotations/Healer/Sage/BeirutaSGE.cs)

## BeirutaSGE.KardiaSwapMode

One of None, TanksOnly, Everyone. (abgeleitet)

[BeirutaSGE.cs](../../RotationSolver/Rotations/Healer/Sage/BeirutaSGE.cs)

## BeirutaSGE.OpenerStrategy

One of ToxikonOpener, PneumaOpener. (abgeleitet)

[BeirutaSGE.cs](../../RotationSolver/Rotations/Healer/Sage/BeirutaSGE.cs)

## BeirutaSGE.PhlegmaOpenerTiming

One of ZeroSeconds, ThreeSeconds, SixSeconds. (abgeleitet)

[BeirutaSGE.cs](../../RotationSolver/Rotations/Healer/Sage/BeirutaSGE.cs)

## BeirutaSGE.PotTiming

One of Opener, TwoMinutes. (abgeleitet)

[BeirutaSGE.cs](../../RotationSolver/Rotations/Healer/Sage/BeirutaSGE.cs)

## BeirutaSGE.SwiftcastMovementPriority

One of LastResort = 0, First = 2. (abgeleitet)

[BeirutaSGE.cs](../../RotationSolver/Rotations/Healer/Sage/BeirutaSGE.cs)

## BeirutaSGE.TaurocholeUsage

One of Off, TanksOnly, Anyone. (abgeleitet)

[BeirutaSGE.cs](../../RotationSolver/Rotations/Healer/Sage/BeirutaSGE.cs)

## BeirutaSGE.ZoeUsage

One of AutoPneuma, SignalOnly. (abgeleitet)

[BeirutaSGE.cs](../../RotationSolver/Rotations/Healer/Sage/BeirutaSGE.cs)

## SGE_DefaultPVP

Rotation "Default PVP", a SageRotation. (abgeleitet)

[SGE_Default.PVP.cs](../../RotationSolver/Rotations/Healer/Sage/SGE_Default.PVP.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AttackAbility(IAction, out IAction?) | As CustomRotation.AttackAbility: The ability that attacks an enemy. Asks in this order, each under conditions of its own: DiabrosisPvP, ToxikonIiPvP, ToxikonPvP, base.AttackAbility(). | Auszug |
| DefenseSingleGCD(out IAction?) | As CustomRotation.DefenseSingleGCD: Attempts to use the Defense Single GCD action. Asks in this order, each under conditions of its own: StoneskinIiPvP, base.DefenseSingleGCD(). | Auszug |
| EmergencyAbility(IAction, out IAction?) | As CustomRotation.EmergencyAbility: Determines if an emergency ability can be used. Asks in this order, each under conditions of its own: KardiaPvP, base.EmergencyAbility(). | Auszug |
| GeneralGCD(out IAction?) | As CustomRotation.GeneralGCD: Attempts to use the General GCD action. Asks in this order, each under conditions of its own: PsychePvP, PneumaPvP, PhlegmaIiiPvP, EukrasiaPvP, DosisIiiPvP, base.GeneralGCD(). | Auszug |
| HealSingleGCD(out IAction?) | As CustomRotation.HealSingleGCD: Offers the single-target heal GCD of a rotation, for a rotation to override; the base offers none and returns false. Asks in this order, each under conditions of its own: HaelanPvP, base.HealSingleGCD(). | Auszug |

## SGE_Reborn

Rotation "Reborn", a SageRotation. (abgeleitet)

[SGE_Reborn.Toxikon.cs](../../RotationSolver/Rotations/Healer/Sage/SGE_Reborn.Toxikon.cs) · [SGE_Reborn.Universal.cs](../../RotationSolver/Rotations/Healer/Sage/SGE_Reborn.Universal.cs) · [SGE_Reborn.cs](../../RotationSolver/Rotations/Healer/Sage/SGE_Reborn.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AttackAbility(IAction, out IAction?) | As CustomRotation.AttackAbility: The ability that attacks an enemy. Asks in this order, each under conditions of its own: PsychePvE, base.AttackAbility(). | Auszug |
| BurstMedicineWindow | = GroupBurstWindow | abgeleitet |
| CanHealAreaSpell | = base.CanHealAreaSpell && GcdHealsAllowed(GCDHeal) | abgeleitet |
| CanHealSingleSpell | = base.CanHealSingleSpell && GcdHealsAllowed(GCDHeal) | abgeleitet |
| ChoiceEukrasia() | Chooses the spell the next Eukrasia is for: party shield, single shield, pull or pause barrier, Eukrasian Dyskrasia, then Eukrasian Dosis. Keeps the earlier choice when nothing fits. | beschrieben |
| ClearEukrasia() | Clears the planned Eukrasian action, remembering it as the last one, with its target and mark. Out of combat with no enemy in reach it also takes the Eukrasia status off the player. Does nothing while no action is planned. | beschrieben |
| CountDownAction(float) | Picks the pre-pull action by the seconds left: the opener's Pneuma or Toxikon, the tincture, and Eukrasia with the Dosis as its follow-up in the last five seconds. Falls back to the base countdown. | beschrieben |
| CountdownDosisAim() | Returns the highest Eukrasian Dosis that is learned and enabled; null when there is none. | beschrieben |
| DefenseAreaAbility(IAction, out IAction?) | As CustomRotation.DefenseAreaAbility: The ability that defends an area. Asks in this order, each under conditions of its own: base.DefenseAreaAbility(), PhysisIiPvE, PanhaimaPvE, KeracholePvE, HolosPvE, base.DefenseAreaAbility(). | Auszug |
| DefenseSingleAbility(IAction, out IAction?) | As CustomRotation.DefenseSingleAbility: The ability that defends a single character. Asks in this order, each under conditions of its own: HaimaPvE, TaurocholePvE, PanhaimaPvE, KeracholePvE, HolosPvE, base.DefenseSingleAbility(). | Auszug |
| DisplayRotationStatus() | Draws the current Eukrasia target spell and the last one dropped as text. | beschrieben |
| DoEukrasianDiagnosis(out IAction?) | Works off a planned Eukrasian Diagnosis: presses Eukrasia first while it is not up, then the spell itself, on the kind of target kept with the plan. | beschrieben |
| DoEukrasianDosis(out IAction?) | Carries out a queued Eukrasian Dosis: Eukrasia while that is not up, then the spell itself. | beschrieben |
| DoEukrasianDosisIi(out IAction?) | Carries out a queued Eukrasian Dosis II: Eukrasia while that is not up, then the spell itself. | beschrieben |
| DoEukrasianDosisIii(out IAction?) | Works off a planned Eukrasian Dosis III: presses Eukrasia first while it is not up, then the spell itself, also before it is due when it was planned because no cast can start. | beschrieben |
| DoEukrasianDyskrasia(out IAction?) | Works off a planned Eukrasian Dyskrasia: presses Eukrasia first while it is not up, then the spell itself. Returns false when another Eukrasian action or none is planned, or when neither can be used. | beschrieben |
| DoEukrasianPrognosis(out IAction?) | Works off a planned Eukrasian Prognosis: presses Eukrasia first while it is not up, then the spell itself. Returns false when another Eukrasian action or none is planned, or when neither can be used. | beschrieben |
| DoEukrasianPrognosisIi(out IAction?) | Works off a planned Eukrasian Prognosis II: presses Eukrasia first while it is not up, then the spell itself. Returns false when another Eukrasian action or none is planned, or when neither can be used. | beschrieben |
| DosisWhileCastBlocked() | Returns whether renewing the level's Eukrasian Dosis before it is due pays now, because no spell with a cast time can start. | beschrieben |
| EmergencyAbility(IAction, out IAction?) | As CustomRotation.EmergencyAbility: Determines if an emergency ability can be used. Asks in this order, each under conditions of its own: ZoePvE, base.EmergencyAbility(). | Auszug |
| EukrasianDosisAtLevel | Returns the Eukrasian Dosis of the current level: Eukrasian Dosis III, II or the first one, whichever is the highest learned. | beschrieben |
| GeneralAbility(IAction, out IAction?) | As CustomRotation.GeneralAbility: The ability that can be used anywhere. Asks in this order, each under conditions of its own: DruocholePvE, KardiaPvE, RhizomataPvE, SoteriaPvE, base.GeneralAbility(). | Auszug |
| GeneralGCD(out IAction?) | As CustomRotation.GeneralGCD: Attempts to use the General GCD action. | Auszug |
| HealAreaAbility(IAction, out IAction?) | As CustomRotation.HealAreaAbility: The ability that heals an area. Asks in this order, each under conditions of its own: PepsisPvE, KeracholePvE, IxocholePvE, PhysisIiPvE, PhysisPvE, HolosPvE, base.HealAreaAbility(). | Auszug |
| HealAreaGCD(out IAction?) | As CustomRotation.HealAreaGCD: Attempts to use the Heal Area GCD action. | Auszug |
| HealSingleAbility(IAction, out IAction?) | As CustomRotation.HealSingleAbility: The ability that heals a single character. | Auszug |
| HealSingleGCD(out IAction?) | As CustomRotation.HealSingleGCD: Offers the single-target heal GCD of a rotation, for a rotation to override; the base offers none and returns false. | Auszug |
| KrasisAhead(IBaseAction, ref IAction?) | Puts Krasis on the tank ahead of the ability that heals them, in act's place; always true, the heal follows in the next weave. | 1× bestätigt |
| OnFrameUpdate() | Decides each frame which spell the next Eukrasia is for. Keeps the countdown's choice until it is used up or the countdown was cancelled, and drops Eukrasia when it stands in combat for 2 seconds with no GCD coming. | beschrieben |
| OwnBarriers() | Counts the party members who carry an Eukrasian Diagnosis barrier from the player. | beschrieben |
| PauseBarrierDue(out TargetType) | In a pause of the fight a barrier costs no damage, and once it breaks it grants the Toxikon that fills a GCD in a later move (concept 03, "K6 – Aufbauende Abläufe je Job", A1472): the tank first, whose barrier breaks on the first hits … | 1× bestätigt |
| ProtectiveAbility(IAction, out IAction?) | As CustomRotation.ProtectiveAbility: Protection and healing the rotation decides by a condition of its own, without the heal or defence flag: the player's health under the action's threshold, a raidwide announced on him, a running series … | Auszug |
| PullBarrierDue() | Out of combat ClearEukrasia takes Eukrasia off again while no enemy is in reach of the sage, so the pre-pull barrier waits until one is - otherwise Eukrasia would be pressed and removed in turn. | 1× bestätigt |
| RaiseGCD(out IAction?) | As CustomRotation.RaiseGCD: Offers the raise GCD of a rotation, for a rotation to override; the base offers none and returns false. Asks in this order, each under conditions of its own: EgeiroPvE, base.RaiseGCD(). | Auszug |
| SetEukrasia(IBaseAction) | Sets the Eukrasian action planned next and clears the mark for a Dosis renewed while no cast can start. Does nothing when the action is null or while the last GCD used was the action planned so far. | beschrieben |
| SwiftRaisePending | No GCD method spends the Swiftcast kept for a raise, while the option for it is on. | 1× bestätigt |
| TargetsHit(IBaseAction) | A single-target action lists no affected enemies and hits its target. | 1× bestätigt |
| ToxikonOver(IBaseAction, ref IAction?) | Puts Toxikon in the place of the filler that is about to go, where it deals more: against a pack it always does, and kept for movement alone it stayed on a full gauge while Dyskrasia, instant itself, took every GCD. | 1× bestätigt |

## SGE_Reborn.OpenerStrategy

One of ToxikonOpener, PneumaOpener. (abgeleitet)

[SGE_Reborn.cs](../../RotationSolver/Rotations/Healer/Sage/SGE_Reborn.cs)
