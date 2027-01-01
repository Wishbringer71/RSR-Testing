# Rotations.Healer.Scholar

<!-- Written by function_docs.py; changes here are overwritten. -->

Basisklasse des Jobs Scholar mit seinen Aktionen und die Rotationen für ihn.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

## BeirutaSCH.ChainStratagemOpenerTiming

One of ZeroSeconds, ThreeSeconds, FiveSeconds. (abgeleitet)

[BeirutaSCH.cs](../../RotationSolver/Rotations/Healer/Scholar/BeirutaSCH.cs)

## BeirutaSCH.CountdownOpenerStrategy

Setting values for what Scholar casts during the countdown: nothing, Adloquium on one or both tanks, Adloquium spread by Deployment Tactics, or Succor / Concitation, the latter two also with Recitation. (beschrieben)

[BeirutaSCH.cs](../../RotationSolver/Rotations/Healer/Scholar/BeirutaSCH.cs)

## BeirutaSCH.CountdownTankPickStrategy

One of Stance, PriorityList. (abgeleitet)

[BeirutaSCH.cs](../../RotationSolver/Rotations/Healer/Scholar/BeirutaSCH.cs)

## BeirutaSCH.EnergyDrainStrategy

One of AllInBurst, LeaveOne, LeaveTwo, CappingOnly. (abgeleitet)

[BeirutaSCH.cs](../../RotationSolver/Rotations/Healer/Scholar/BeirutaSCH.cs)

## BeirutaSCH.PotTiming

One of Opener, TwoMinutes. (abgeleitet)

[BeirutaSCH.cs](../../RotationSolver/Rotations/Healer/Scholar/BeirutaSCH.cs)

## BeirutaSCH.ProtractionUsageStrategy

One of SignalOnly, HelpOnly, Both. (abgeleitet)

[BeirutaSCH.cs](../../RotationSolver/Rotations/Healer/Scholar/BeirutaSCH.cs)

## SCH_DefaultPVP

Concept 25, "PvP: Jobs", A1509. (1× bestätigt)

[SCH_Default.PVP.Defense.cs](../../RotationSolver/Rotations/Healer/Scholar/SCH_Default.PVP.Defense.cs) · [SCH_Default.PVP.cs](../../RotationSolver/Rotations/Healer/Scholar/SCH_Default.PVP.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AttackAbility(IAction, out IAction?) | As CustomRotation.AttackAbility: The ability that attacks an enemy. Asks in this order, each under conditions of its own: DiabrosisPvP, DeploymentTacticsPvP, ExpedientPvP, base.AttackAbility(). | Auszug |
| DefenseSingleAbility(IAction, out IAction?) | Deployment Tactics on a member spreads Galvanize; the last charge stays for Biolysis. | 1× bestätigt |
| DefenseSingleGCD(out IAction?) | As CustomRotation.DefenseSingleGCD: Attempts to use the Defense Single GCD action. Asks in this order, each under conditions of its own: StoneskinIiPvP, AdloquiumPvP, base.DefenseSingleGCD(). | Auszug |
| EmergencyAbility(IAction, out IAction?) | As CustomRotation.EmergencyAbility: Determines if an emergency ability can be used. Asks in this order, each under conditions of its own: ChainStratagemPvP, base.EmergencyAbility(). | Auszug |
| GeneralGCD(out IAction?) | As CustomRotation.GeneralGCD: Attempts to use the General GCD action. Asks in this order, each under conditions of its own: BiolysisPvP, AccessionPvP, SeraphicHaloPvP, BroilIvPvP, base.GeneralGCD(). | Auszug |
| HealAreaAbility(IAction, out IAction?) | As CustomRotation.HealAreaAbility: The ability that heals an area. Asks in this order, each under conditions of its own: SummonSeraphPvP, base.HealAreaAbility(). | Auszug |
| HealSingleAbility(IAction, out IAction?) | Seraph heals whom it finds, so one member in need is enough. | 1× bestätigt |
| HealSingleGCD(out IAction?) | As CustomRotation.HealSingleGCD: Offers the single-target heal GCD of a rotation, for a rotation to override; the base offers none and returns false. | Auszug |

## SCH_Reborn

Rotation "Reborn", a ScholarRotation. (abgeleitet)

[SCH_Reborn.BanefulImpaction.cs](../../RotationSolver/Rotations/Healer/Scholar/SCH_Reborn.BanefulImpaction.cs) · [SCH_Reborn.Dissipation.cs](../../RotationSolver/Rotations/Healer/Scholar/SCH_Reborn.Dissipation.cs) · [SCH_Reborn.EarlyBio.cs](../../RotationSolver/Rotations/Healer/Scholar/SCH_Reborn.EarlyBio.cs) · [SCH_Reborn.HealTarget.cs](../../RotationSolver/Rotations/Healer/Scholar/SCH_Reborn.HealTarget.cs) · [SCH_Reborn.HitResponse.cs](../../RotationSolver/Rotations/Healer/Scholar/SCH_Reborn.HitResponse.cs) · [SCH_Reborn.ShieldSpread.cs](../../RotationSolver/Rotations/Healer/Scholar/SCH_Reborn.ShieldSpread.cs) · [SCH_Reborn.Universal.cs](../../RotationSolver/Rotations/Healer/Scholar/SCH_Reborn.Universal.cs) · [SCH_Reborn.cs](../../RotationSolver/Rotations/Healer/Scholar/SCH_Reborn.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AreaBarrierSpell(bool, out IAction?) | Accession, Concitation or Succor, the strongest learned first; each is asked, a player may have switched one off. | beschrieben |
| AttackAbility(IAction, out IAction?) | As CustomRotation.AttackAbility: The ability that attacks an enemy. Asks in this order, each under conditions of its own: BanefulImpactionPvE, ChainStratagemPvE, DissipationPvE, EnergyDrainPvE, AetherflowPvE, base.AttackAbility(). | Auszug |
| BallparkAllows(IBattleChara?, float) | The ballpark estimate stands in only while no time to kill is measured for the target; a measured one the targeting already weighs against the action's own time to kill (A387). | 1× bestätigt |
| BanefulImpactionDue | A damage over time keeps the buffs it was applied under, so Baneful Impaction waits for the raid buffs this party has - no longer than the first of them that runs, or the own Chain Stratagem, lasts, and not on a target that falls before … | beschrieben |
| BurstMedicineWindow | A Chain Stratagem due in the same weave goes first: the party's buff does not wait for the own tincture. | **verlässlich** |
| CanHealAreaSpell | = base.CanHealAreaSpell && GcdHealsAllowed(GCDHeal) | abgeleitet |
| CanHealSingleSpell | = base.CanHealSingleSpell && GcdHealsAllowed(GCDHeal) | abgeleitet |
| CountDownAction(float) | Picks the pre-pull action: the fairy first, then by the seconds left Recitation, Adloquium on a tank and Deployment Tactics, the tincture, and Ruin so that it lands at the pull. Falls back to the base countdown. | beschrieben |
| DefenseAreaAbility(IAction, out IAction?) | As CustomRotation.DefenseAreaAbility: The ability that defends an area. | Auszug |
| DefenseAreaGCD(out IAction?) | As CustomRotation.DefenseAreaGCD: Attempts to use the Defense Area GCD action. Asks in this order, each under conditions of its own: base.DefenseAreaGCD(), SpreadShieldGCD(), base.DefenseAreaGCD(), AreaBarrierSpell(), base.DefenseAreaGCD(). | Auszug |
| DefenseSingleAbility(IAction, out IAction?) | As CustomRotation.DefenseSingleAbility: The ability that defends a single character. Asks in this order, each under conditions of its own: ProtractionPvE, ExcogitationPvE, ShouldUseSacredSoil(), base.DefenseSingleAbility(). | Auszug |
| DisplayRotationStatus() | ImGui.Text($"Max Targets to apply Bio to rather than spamming AoW: {GetAoWBreakevenTargets() - 1}"); | abgeleitet |
| DissipationDue | Whether Dissipation goes once the gauge is empty (concept 01, "Energy Drain vor Aetherflow und Dissipation", A1603): in the burst with Aetherflow recasting, and either the fairy has nothing left to give up, or the boss dies and the stacks … | beschrieben |
| EarlyBio(float, out IAction?) | While no spell with a cast time can start: Biolysis before it is due, where the later Broil it saves is worth more than Ruin II now - its last nine seconds or so at level 100 - and before Ruin II is learned where the MP allow it (concept … | 1× bestätigt |
| EmergencyAbility(IAction, out IAction?) | As CustomRotation.EmergencyAbility: Determines if an emergency ability can be used. | Auszug |
| ExcogitationAsLastResort(out IAction?) | Excogitation, after its CanUse chose the target, as a heal: with "Excogitation as a heal only as the last resort" only for what the smaller heals in the time left do not answer, and Lustrate in its place where its measured heal covers that … | 1× bestätigt |
| GeneralGCD(out IAction?) | As CustomRotation.GeneralGCD: Attempts to use the General GCD action. | Auszug |
| GetAoWBreakevenTargets() | Returns the number of nearby enemies from which Art of War is preferred over the damage over time, by level and lowered by DotOffsetMobs; 100 before Art of War is learned. | beschrieben |
| HealAreaAbility(IAction, out IAction?) | As CustomRotation.HealAreaAbility: The ability that heals an area. | Auszug |
| HealAreaGCD(out IAction?) | As CustomRotation.HealAreaGCD: Attempts to use the Heal Area GCD action. Asks in this order, each under conditions of its own: base.HealAreaGCD(), AreaBarrierSpell(), base.HealAreaGCD(). | Auszug |
| HealSingleAbility(IAction, out IAction?) | As CustomRotation.HealSingleAbility: The ability that heals a single character. | Auszug |
| HealSingleGCD(out IAction?) | As CustomRotation.HealSingleGCD: Offers the single-target heal GCD of a rotation, for a rotation to override; the base offers none and returns false. | Auszug |
| PartyNeedsFairy | Whether the healing the fairy and her abilities give is called for while Dissipation would keep her away: an area hit within its duration, or a heal RSR wants now. | beschrieben |
| ProtectiveAbility(IAction, out IAction?) | As CustomRotation.ProtectiveAbility: Protection and healing the rotation decides by a condition of its own, without the heal or defence flag: the player's health under the action's threshold, a raidwide announced on him, a running series … | Auszug |
| RaiseGCD(out IAction?) | As CustomRotation.RaiseGCD: Offers the raise GCD of a rotation, for a rotation to override; the base offers none and returns false. Asks in this order, each under conditions of its own: ResurrectionPvE, base.RaiseGCD(). | Auszug |
| RecitationMakesExcogitationCheaper(IBattleChara?) | Whether the running Recitation makes Excogitation the cheaper heal than Lustrate for target: it then costs no Aetherflow and is a sure critical, while Lustrate still costs one. | 1× bestätigt |
| ShieldSpreadDue | Whether a predicted raidwide is just far enough away for Recitation, Adloquium on the scholar and Deployment Tactics: the barrier spread is about twice the one of Concitation, but it needs the next two GCDs (concept 01, "Kritisches … | beschrieben |
| ShieldSpreadPending | The critical barrier lies on the scholar and Deployment Tactics has not spread it yet. Ends with the next GCD, so a spread that does not come holds Concitation back once at most. | 1× bestätigt |
| ShouldUseRecitation(IAction) | Returns whether Recitation should go now: Excogitation is ready and a living, unprotected tank is low enough for it or a single-target defence is asked for; Indomitability is ready and the party's average HP is low; or the next GCD is … | beschrieben |
| ShouldUseSacredSoil(out IAction?) | Gives Sacred Soil when movement allows it: against a target counted as a boss, with that option on, also while moving; otherwise only after standing still for the set seconds, where 0 means no wait. | beschrieben |
| SpeedAbility(IAction, out IAction?) | As CustomRotation.SpeedAbility: The ability that speeds up the character. Asks in this order, each under conditions of its own: ExpedientPvE, base.SpeedAbility(). | Auszug |
| SpreadShieldAbility(out IAction?) | The abilities around the spread barrier: Recitation while the spread is due and not yet prepared, then Deployment Tactics on the scholar once the critical Adloquium lies on him. | beschrieben |
| SpreadShieldGCD(out IAction?) | Adloquium on the scholar himself under Recitation, when a predicted raidwide leaves just enough time to spread the barrier. False without Recitation. | beschrieben |
| SwiftRaisePending | No GCD method spends the Swiftcast kept for a raise, while the option for it is on. | 1× bestätigt |

## SCH_Reborn.DeploymentTacticsUsageStrategy

One of CatalyzeOnly, CatalyzeOrGalvanize. (abgeleitet)

[SCH_Reborn.cs](../../RotationSolver/Rotations/Healer/Scholar/SCH_Reborn.cs)
