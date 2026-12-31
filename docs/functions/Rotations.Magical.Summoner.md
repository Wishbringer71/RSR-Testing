# Rotations.Magical.Summoner

<!-- Written by function_docs.py; changes here are overwritten. -->

Basisklasse des Jobs Summoner mit seinen Aktionen und die Rotationen für ihn.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

## ChurinSMN

Rotation "Churin SMN". (abgeleitet)

[ChurinSMN.cs](../../RotationSolver/Rotations/Magical/Summoner/ChurinSMN.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AttackAbility(IAction, out IAction?) | Asks in this order: TryUseSearingFlash(), TryUseAetherflow(), MountainBusterPvE, base.AttackAbility(). | abgeleitet |
| BigSummonGCDLeft | Returns how many GCDs still begin in the running demi summon, from its remaining time over Ruin's recast, rounded up past exact multiples; 0 outside a demi summon. | beschrieben |
| BigSummonTime(out IAction?) | Asks in this order: SummonSolarBahamutPvE, SummonPhoenixPvE, SummonBahamutPvE, DreadwyrmTrancePvE, AetherchargePvE. | abgeleitet |
| CanHealSingleSpell | Allows single-target GCD heals only while no healer in the party is alive, on top of the base conditions. | beschrieben |
| CountDownAction(float) | Chooses the countdown action: opener potion, Summon Carbuncle if no pet is out, Ruin within a narrow window ending one cast time before the pull, or a demi summon if one can be used. Also refreshes the summon counters. | beschrieben |
| CrimsonCycloneTargetDistance | Concept 03, "Das Ziel einer Aktion stammt aus ihrem CanUse" (A936): read where Crimson Cyclone has not been asked, its target is the one the rotation fights, not whatever its last CanUse left. | 1× bestätigt |
| CrimsonCycloneTargetTooFar | = (CrimsonCycloneTargetDistance \> CrimsonCycloneDistance) && HasIfritFavor | abgeleitet |
| DefaultPreset() | Puts the attunement and Ruin flags back to normal play while in combat. Leaves AddCrimsonCyclone, AddSwiftcastOnGaruda and SummonOrder as a preset last wrote them. | beschrieben |
| DefenseAreaAbility(IAction, out IAction?) | Asks in this order: RadiantAegisPvE, AddlePvE, base.DefenseAreaAbility(). | abgeleitet |
| DisplayRotationStatus() | Draws the status tab: demi summon and attunement counters, the remaining planned primal order of the fight preset as icons, the Ruin III counter, potion condition, main options and whether the chosen preset applies here. | beschrieben |
| EmergencyAbility(IAction, out IAction?) | Asks in this order: TryUseSwiftcast(), TryUseSearingLight(), TryUseEnergyDrain(), TryUseEnkindle(), TryUseAstralFlow(), base.EmergencyAbility(). | abgeleitet |
| FightPresetCheck(FightPreset) | True when the player is in the territory of the given Cruiserweight Savage preset or targets a training dummy; always false for None. | beschrieben |
| FirstPotionTiming | First custom potion time in seconds of combat; 0 means the opener potion. Setting it rebuilds the timing list of the shared potion manager, which only the Custom strategy reads. | beschrieben |
| GarudaAttunement(out IAction?) | Asks in this order: RuinIiiPvE, RuinIvPvE, GarudaStrategy(). | abgeleitet |
| GarudaStrategy(bool, out IAction?) | Asks in this order: SlipstreamPvE, PreciousBrillianceTime(), GemshineTime(), RuinIvPvE, SlipstreamPvE, PreciousBrillianceTime(), GemshineTime(). | abgeleitet |
| GarudaTime(out IAction?) | Asks in this order: SummonGarudaPvE, SummonGarudaIiPvE, SummonEmeraldPvE. | abgeleitet |
| GemshineTime(out IAction?) | Asks in this order: RubyRitePvE, RubyRuinIiiPvE, RubyRuinIiPvE, RubyRuinPvE, EmeraldRitePvE, EmeraldRuinIiiPvE, EmeraldRuinIiPvE, EmeraldRuinPvE, TopazRitePvE, TopazRuinIiiPvE, TopazRuinIiPvE, TopazRuinPvE. | abgeleitet |
| GeneralAbility(IAction, out IAction?) | Asks in this order: LuxSolarisPvE, RekindlePvE, base.GeneralAbility(). | abgeleitet |
| GeneralGCD(out IAction?) | Asks in this order: SummonCarbunclePvE, BigSummonTime(), PrimalsFiller(), PrimalsTime(), SummonFiller(), base.GeneralGCD(). | abgeleitet |
| GetOrderForCount(int) | Returns the primal order planned for the given demi summon of the Cruiserweight M4 Savage preset (1 is the first demi); counts outside the plan give Titan, Garuda, Ifrit. | beschrieben |
| GetPrimalsFromOrder(SummonOrderType) | Returns the three primal summon actions in the given order, for display; an unknown value gives Ifrit, Garuda, Titan. | beschrieben |
| HealAreaAbility(IAction, out IAction?) | Asks in this order: LuxSolarisPvE, base.HealAreaAbility(). | abgeleitet |
| HealSingleAbility(IAction, out IAction?) | Asks in this order: RadiantAegisPvE, RekindlePvE, base.HealSingleAbility(). | abgeleitet |
| HealSingleGCD(out IAction?) | Asks in this order: PhysickPvE, base.HealSingleGCD(). | abgeleitet |
| IfritAttunement(out IAction?) | Asks in this order: CrimsonStrikePvE, IfritStrategy(). | abgeleitet |
| IfritStrategy(bool, out IAction?) | Asks in this order: CrimsonCyclonePvE, RuinIvPvE, CrimsonCyclonePvE, RuinIvPvE, RuinIiiPvE, RuinIvPvE, CrimsonCyclonePvE, PreciousBrillianceTime(), GemshineTime(), PreciousBrillianceTime(), GemshineTime(), CrimsonCyclonePvE, RuinIvPvE … | abgeleitet |
| IfritTime(out IAction?) | Asks in this order: SummonIfritPvE, SummonIfritIiPvE, SummonRubyPvE. | abgeleitet |
| M4SInPrimals() | Decides for the current demi count of the Cruiserweight M4 Savage plan whether to weave in Ruin III or IV, skip an attunement and when Crimson Cyclone may go. Rewrites these flags and the AddCrimsonCyclone setting on every call. | beschrieben |
| M4SPreset() | Runs the Cruiserweight M4 Savage plan for this frame in combat: turns the Swiftcast-on-Garuda setting on, fixes the primal order during a demi summon and sets the primal-phase flags. | beschrieben |
| M4SPrimalsOrder() | Fills the planned primal order for the current and all later demi summons of the preset and overwrites the player's SummonOrder setting with the one for the current demi. | beschrieben |
| MoveForwardGCD(out IAction?) | Asks in this order: CrimsonCyclonePvE, base.MoveForwardGCD(). | abgeleitet |
| OpenerPotionTime | Seconds before the pull for the opener potion, kept in the shared potion manager. At 0 the potion instead goes in the first demi summon of the fight; above 0 it never goes, because the potion condition demands an active demi summon. | beschrieben |
| PotionUsageEnabled | { get =\> ChurinPotions.Enabled; set =\> ChurinPotions.Enabled = value; } | abgeleitet |
| PotionUsagePresets | { get =\> ChurinPotions.Strategy; set =\> ChurinPotions.Strategy = value; } | abgeleitet |
| PreciousBrillianceTime(out IAction?) | Asks in this order: RubyCatastrophePvE, RubyDisasterPvE, RubyOutburstPvE, EmeraldCatastrophePvE, EmeraldDisasterPvE, EmeraldOutburstPvE, TopazCatastrophePvE, TopazDisasterPvE, TopazOutburstPvE. | abgeleitet |
| PresetEnabled(FightPreset) | Applies the fight preset for this frame if it fits the territory or a dummy is targeted, else restores the default flags. Only Cruiserweight M4 Savage does anything; the other three presets are empty. | beschrieben |
| PrimalsFiller(out IAction?) | Asks in this order: PrimalsTime(), TitanAttunement(), GarudaAttunement(), IfritAttunement(). | abgeleitet |
| PrimalsTime(out IAction?) | Asks in this order: RuinIiiPvE, RuinIvPvE, TitanTime(), IfritTime(), GarudaTime(), TitanTime(), GarudaTime(), IfritTime(), GarudaTime(), TitanTime(), IfritTime(), GarudaTime(), IfritTime(), TitanTime(), IfritTime(), GarudaTime() … | abgeleitet |
| ResetCounts() | Resets the preset state for a new fight: summon and Ruin III counters, planned primal orders and the attunement and Ruin flags, back to spending both ruby attunements before Crimson Cyclone. | beschrieben |
| SecondPotionTiming | Second custom potion time in seconds of combat; 0 is treated as an opener potion. Setting it rebuilds the timing list of the shared potion manager, which only the Custom strategy reads. | beschrieben |
| SetIfritAttunementFlags(bool, bool, bool, bool) | Sets in one call when Crimson Cyclone goes relative to the ruby attunements (after both, after one, or first) and overwrites the player's setting AddCrimsonCyclone. | beschrieben |
| SetRuin3Flag(bool) | UseRuin3 = ruin3Flags; | abgeleitet |
| SetRuin4Flag(bool) | UseRuin4 = ruin4Flags; | abgeleitet |
| SetSkipAttunementFlag(bool) | SkipAttunement = skipAttunementFlag; | abgeleitet |
| SummonerGauge | = Svc.Gauges.Get\<SMNGauge\>() | abgeleitet |
| SummonFiller(out IAction?) | Asks in this order: BrandOfPurgatoryPvE, FountainOfFirePvE, AstralFlarePvE, AstralImpulsePvE, UmbralFlarePvE, UmbralImpulsePvE, RuinIvPvE, OutburstPvE, RuinIiiPvE, RuinIiPvE, RuinPvE, OutburstPvE, RuinIiiPvE, RuinIiPvE, RuinPvE, RuinIvPvE … | abgeleitet |
| SummonTimer | = SummonerGauge.SummonTimerRemaining / 1000f | abgeleitet |
| ThirdPotionTiming | Third custom potion time in seconds of combat; 0 is treated as an opener potion. Setting it rebuilds the timing list of the shared potion manager, which only the Custom strategy reads. | beschrieben |
| TitanAttunement(out IAction?) | Asks in this order: PreciousBrillianceTime(), GemshineTime(). | abgeleitet |
| TitanTime(out IAction?) | Asks in this order: SummonTitanPvE, SummonTitanIiPvE, SummonTopazPvE. | abgeleitet |
| TryUseAetherflow(out IAction?) | Asks in this order: PainflarePvE, NecrotizePvE, FesterPvE. | abgeleitet |
| TryUseAstralFlow(out IAction?) | Asks in this order: SunflarePvE, DeathflarePvE. | abgeleitet |
| TryUseEnergyDrain(out IAction?) | Asks in this order: EnergySiphonPvE, EnergyDrainPvE. | abgeleitet |
| TryUseEnkindle(out IAction?) | Asks in this order: EnkindleSolarBahamutPvE, EnkindleBahamutPvE, EnkindlePhoenixPvE. | abgeleitet |
| TryUseSearingFlash(out IAction?) | Asks in this order: SearingFlashPvE. | abgeleitet |
| TryUseSearingLight(out IAction?) | Asks in this order: SearingLightPvE. | abgeleitet |
| TryUseSwiftcast(IAction, out IAction?) | Asks in this order: SwiftcastPvE. | abgeleitet |
| UpdateCounts() | Counts demi summons and Ruin III casts for the fight presets, once per change of state, so Ruin III twice in a row counts once. Each new demi zeroes the Ruin III count and drops past planned orders; out of combat everything is reset. | beschrieben |
| UpdateCustomTimings() | ChurinPotions.CustomTimings = new Potions.CustomTimingsData { Timings = \[FirstPotionTiming, SecondPotionTiming, ThirdPotionTiming\] }; | abgeleitet |

## ChurinSMN.ChurinSMNPotions

SMN-specific potion manager that extends base potion logic with job-specific conditions. (1× bestätigt)

[ChurinSMN.cs](../../RotationSolver/Rotations/Magical/Summoner/ChurinSMN.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| IsConditionMet() | As Potions.IsConditionMet: Validates current game state conditions for potion usage True if conditions are met for potion usage  | abgeleitet |
| IsTimingValid(float) | As Potions.IsTimingValid: Checks if the given timing is valid for potion usage at the current combat time.  | abgeleitet |

## ChurinSMN.FightPreset

One of None, CruiserweightM4S, CruiserweightM3S, CruiserweightM2S, CruiserweightM1S. (abgeleitet)

[ChurinSMN.cs](../../RotationSolver/Rotations/Magical/Summoner/ChurinSMN.cs)

## ChurinSMN.SummonOrderType

One of TopazEmeraldRuby, TopazRubyEmerald, EmeraldTopazRuby, EmeraldRubyTopaz, RubyEmeraldTopaz, RubyTopazEmerald. (abgeleitet)

[ChurinSMN.cs](../../RotationSolver/Rotations/Magical/Summoner/ChurinSMN.cs)

## SMN_DefaultPvP

Rotation "Default PVP". (abgeleitet)

[SMN_Default.PVP.cs](../../RotationSolver/Rotations/Magical/Summoner/SMN_Default.PVP.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AttackAbility(IAction, out IAction?) | Asks in this order: RustPvP, PhantomDartPvP, DeathflarePvP, BrandOfPurgatoryPvP, NecrotizePvP, CrimsonCyclonePvP, base.AttackAbility(). | abgeleitet |
| DefenseSingleAbility(IAction, out IAction?) | Asks in this order: RadiantAegisPvP, base.DefenseSingleAbility(). | abgeleitet |
| GeneralGCD(out IAction?) | Asks in this order: CometPvP, SlipstreamPvP, MountainBusterPvP, CrimsonStrikePvP, AstralImpulsePvP, FountainOfFirePvP, RuinIiiPvP, base.GeneralGCD(). | abgeleitet |

## SMN_Reborn

Defines the Reborn PvE rotation of the Summoner: its options, countdown, abilities and GCDs, with the rules for Searing Light, the big summons, Lux Solaris and movement. (beschrieben)

[SMN_Reborn.Aetherflow.cs](../../RotationSolver/Rotations/Magical/Summoner/SMN_Reborn.Aetherflow.cs) · [SMN_Reborn.AreaDamage.cs](../../RotationSolver/Rotations/Magical/Summoner/SMN_Reborn.AreaDamage.cs) · [SMN_Reborn.DemiFollows.cs](../../RotationSolver/Rotations/Magical/Summoner/SMN_Reborn.DemiFollows.cs) · [SMN_Reborn.SearingLight.cs](../../RotationSolver/Rotations/Magical/Summoner/SMN_Reborn.SearingLight.cs) · [SMN_Reborn.Universal.cs](../../RotationSolver/Rotations/Magical/Summoner/SMN_Reborn.Universal.cs) · [SMN_Reborn.cs](../../RotationSolver/Rotations/Magical/Summoner/SMN_Reborn.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AttackAbility(IAction, out IAction?) | Asks in this order: SearingLightPvE, TryLuxSolaris(), EnergySiphonPvE, EnergyDrainPvE, EnkindleBahamutPvE, EnkindleSolarBahamutPvE, EnkindlePhoenixPvE, DeathflarePvE, SunflarePvE, SearingFlashPvE, MountainBusterPvE … | abgeleitet |
| BurstMedicineWindow | The burst demi, whoever's Searing Light stands there, and behind an own one still to come in it (concept 12, "Aetherflow, Abschlüsse und Tinktur unter dem Buff"): 30 s on the strongest phase. | 1× bestätigt |
| BurstSummon | The action that opens the burst at this level. All big summons share its recast (cooldown group 10). | 1× bestätigt |
| BurstSummonHeldElsewhere(IBaseAction) | Concept 01, "Die Necrotize der ungeraden Minute warten auf das Zwei-Minuten-Fenster", "Das Warten endet" (A952): whether the burst summon has stood ready for more than a GCD without being cast - then something else holds it (movement, a … | 1× bestätigt |
| CanHealSingleSpell | = base.CanHealSingleSpell && GcdHealsAllowed(GCDHeal) | abgeleitet |
| CarbuncleStands | Whether Carbuncle stands, which every big summon needs ("Can only be executed while Carbuncle is summoned"). | 1× bestätigt |
| CountDownAction(float) | Returns the pre-pull action: Summon Carbuncle whenever none is out, then Ruin once the countdown is down to its cast time plus lead; else the base's choice. | **verlässlich** |
| DefenseAreaAbility(IAction, out IAction?) | Asks in this order: RadiantAegisPvE, UseAddle(), base.DefenseAreaAbility(). | abgeleitet |
| DefenseSingleAbility(IAction, out IAction?) | Asks in this order: RadiantAegisPvE, UseAddle(), base.DefenseSingleAbility(). | abgeleitet |
| DemiComesNext | The next GCD can bring a big summon: ready by then, switched on, and Carbuncle stands, which Dreadwyrm Trance alone does not need. | 1× bestätigt |
| DemiStands | A big summon stands: Solar Bahamut, Bahamut or Phoenix, below their levels Dreadwyrm Trance. | 1× bestätigt |
| DemiWaitsForCombat | Whether the next big summon only waits for the fight to begin. Then a filler opens it: a primal would send Carbuncle away and hold the summon back for 6 to 8 s. | 1× bestätigt |
| DisplayRotationStatus() | What the Searing Light rules decide from, and what they cost, to be read during a fight - not for anybody to evaluate afterwards. | 1× bestätigt |
| EmergencyAbility(IAction, out IAction?) | Asks in this order: SwiftcastPvE, base.EmergencyAbility(). | abgeleitet |
| EnergyDrainBetweenDemis(bool, bool, out IAction?) | Concept 01, SMN, "Energy Drain auch zwischen zwei Demis" (A1576): Energy Drain, or Energy Siphon before a pack, that comes back while no demi stands goes at once, unless the next demi is due within a GCD. | 1× bestätigt |
| FallbackBlockIsWorthIt | Concept 12, "Welcher Block beim Ausweichen": Titan's block, or Ifrit's with another primal still to come this round (2960 to 4480 potency under the buff against 3320 to 3880, smn\_phase\_potency.py, question 5), or where the player stands at … | 1× bestätigt |
| GarudaTime(out IAction?) | Asks in this order: SummonGarudaIiPvE, SummonGarudaPvE, SummonEmeraldPvE. | abgeleitet |
| GemshineTime(out IAction?) | Asks in this order: RubyRitePvE, EmeraldRitePvE, TopazRitePvE, RubyRuinIiiPvE, EmeraldRuinIiiPvE, TopazRuinIiiPvE, RubyRuinIiPvE, EmeraldRuinIiPvE, TopazRuinIiPvE, RubyRuinPvE, EmeraldRuinPvE, TopazRuinPvE. | abgeleitet |
| GeneralAbility(IAction, out IAction?) | Asks in this order: TryLuxSolaris(), TryRekindle(), base.GeneralAbility(). | abgeleitet |
| GeneralGCD(out IAction?) | Asks in this order: UseSummonsAndTrances(), UsePrimalFollowUps(), UseFillers(), SummonPrimals(), UseFillers(), base.GeneralGCD(). | abgeleitet |
| HasCheaperMovementOption | Instants that cover movement without burning Swiftcast. | 1× bestätigt |
| HasSufficientMovement | Movement long enough to justify spending a resource. | 1× bestätigt |
| HasSwiftcastMovementTarget | = (AttunementCount == 0 && SlipstreamPvE.CanUse(out \_, skipCastingCheck: true)) \|\| RubyRitePvE.CanUse(out \_, skipCastingCheck: true) | abgeleitet |
| HealAreaAbility(IAction, out IAction?) | Asks in this order: TryLuxSolaris(), base.HealAreaAbility(). | abgeleitet |
| HealSingleAbility(IAction, out IAction?) | Asks in this order: TryRekindle(), base.HealSingleAbility(). | abgeleitet |
| HealSingleGCD(out IAction?) | Asks in this order: PhysickPvE, base.HealSingleGCD(). | abgeleitet |
| IfritTime(out IAction?) | Asks in this order: SummonIfritIiPvE, SummonIfritPvE, SummonRubyPvE. | abgeleitet |
| InBurstDemi | The summon that carries the burst stands: Solar Bahamut, below its level Demi-Bahamut, below that Dreadwyrm Trance - Astral Flow is Deathflare in both, which is what InBahamut reads. | **verlässlich** |
| LuxSolarisDecision(bool, out string) | Whether Lux Solaris should go out now - concept 01, "Wann Lux Solaris zündet", asked in its order: prohibitions, the radius, the heal landing in full, a member in danger, and the expiry of Refulgent Lux. | 1× bestätigt |
| Missing(IBattleChara) | = member.MaxHp \> member.CurrentHp ? member.MaxHp - member.CurrentHp : 0 | abgeleitet |
| MoveForwardGCD(out IAction?) | Asks in this order: CrimsonCyclonePvE, base.MoveForwardGCD(). | abgeleitet |
| MovingPastGrace | Ignore stutter-steps / slidecast adjustments. | 1× bestätigt |
| NoteSummonHold(string) | Counted only while the summon is actually due, so a hold reason that stands between demis does not add up. | 1× bestätigt |
| PhaseBookText(SearingPhase) | = SearingPhaseHeld(phase) ? "held" : SearingPhaseSeen(phase) ? "seen once" : "free" | abgeleitet |
| PreciousBrillianceTime(out IAction?) | Asks in this order: RubyCatastrophePvE, EmeraldCatastrophePvE, TopazCatastrophePvE, RubyDisasterPvE, EmeraldDisasterPvE, TopazDisasterPvE, RubyOutburstPvE, EmeraldOutburstPvE, TopazOutburstPvE. | abgeleitet |
| ProtectiveAbility(IAction, out IAction?) | Asks in this order: RadiantAegisPvE, base.ProtectiveAbility(). | abgeleitet |
| RadiantAegisAheadOfRaidwide | BMRRaidwideIn is already the earliest of BMR's timeline/hints/generic raidwide predictions, so unlike the raw BMRDamageIn/BMRDamageType pair this can't fire on a tankbuster meant for someone else. | 1× bestätigt |
| RadiantAegisDueBeforeDemi | Radiant Aegis "can only be executed while Carbuncle is summoned" (effect text), and a demi replaces Carbuncle for its 15 s. | 1× bestätigt |
| RaiseGCD(out IAction?) | Asks in this order: ResurrectionPvE, base.RaiseGCD(). | abgeleitet |
| SearingFlashBelongsToThisBuff | Concept 01, SMN, "Searing Flash vor dem Ende von Ruby's Glimmer" (A1437): whether Searing Light, anyone's, stands and no demi comes before it ends. | 1× bestätigt |
| SearingLightAgainstSummon() | Where the last Searing Light landed against the last big summon, from the actions the server confirmed. | 1× bestätigt |
| SearingLightComesInThisDemi | Concept 12, "Kommt der Buff erst in der laufenden Demi zurück": whether Searing Light goes later in the demi that stands, so that Enkindle and Astral Flow wait for it - 2500 potency in Solar, of which the buff adds 125. | 1× bestätigt |
| SearingLightWindowOpen | Concept 12, "Mehrere Beschwörer: das Zündfenster" and "Läuft Solar dem Buff davon": whether Searing Light may go now. | 1× bestätigt |
| ShouldHoldRaiseSwift | = (HasSwift \|\| IsLastAction(ActionID.SwiftcastPvE)) && MergedStatus.HasFlag(AutoStatus.Raise) | abgeleitet |
| ShouldSwiftcastForMovement() | True when Swiftcast should be used now to keep casting while moving: it is ready for that, Slipstream or Ruby Rite is waiting, and either the setting puts Swiftcast first or no other instant covers the movement. | beschrieben |
| SlipstreamMissesSearingLight | Concept 12, "Was in die Restzeit von Searing Light noch hineingeht" (A1436): whether Searing Light, anyone's, still covers the next GCD but ends before a Slipstream cast now would land. | 1× bestätigt |
| SolarOutrunsSearingLight | Concept 12, "Läuft Solar dem Buff davon" (A1330): whether the burst summon comes round before Searing Light does. | 1× bestätigt |
| StatusEndsBefore(StatusID, float) | True when the player has the status from himself and it ends in less than the given seconds; false when he does not have it. | beschrieben |
| SummonHeldSecondsNow | The time held this fight, including a hold that is still running. | 1× bestätigt |
| SummonPrimals(out IAction?) | Asks in this order: TitanTime(), IfritTime(), TitanTime(), GarudaTime(), IfritTime(), TitanTime(), IfritTime(), GarudaTime(), TitanTime(), IfritTime(), GarudaTime(), TitanTime(). | abgeleitet |
| SwiftcastReadyForMovement | True when Swiftcast may go for movement: the setting is on, the player has been moving in combat for more than about 1.5 s, and Swiftcast is learned, enabled, ready and not already active. | beschrieben |
| TitanTime(out IAction?) | Asks in this order: SummonTitanIiPvE, SummonTitanPvE, SummonTopazPvE. | abgeleitet |
| TraceSearingLight() | Writes for each own Searing Light the phase it went in, where it lies against the last big summon and how long it had been ready. A GCD late, when the actions the server confirmed are on record. | 1× bestätigt |
| TryLuxSolaris(bool, out IAction?) | Asks in this order: LuxSolarisDecision(), LuxSolarisPvE. | abgeleitet |
| TryRekindle(out IAction?) | Lowest percentage first, and the caster himself when there is nobody else. | 1× bestätigt |
| UpdateInfo() | Runs the base's update and then writes the player's own uses of Searing Light to the trace. | beschrieben |
| UseFillers(out IAction?) | Asks in this order: RuinIvPvE, BrandOfPurgatoryPvE, UmbralFlarePvE, AstralFlarePvE, OutburstPvE, FountainOfFirePvE, UmbralImpulsePvE, AstralImpulsePvE, RuinIiiPvE, RuinIiPvE, RuinPvE. | abgeleitet |
| UsePrimalFollowUps(out IAction?) | Asks in this order: PreciousBrillianceTime(), GemshineTime(), SlipstreamPvE, CrimsonCyclonePvE, CrimsonStrikePvE, PreciousBrillianceTime(), GemshineTime(), AetherchargePvE, RuinIvPvE. | abgeleitet |
| UseSummonsAndTrances(out IAction?) | Asks in this order: SummonCarbunclePvE, SummonBahamutPvE, DreadwyrmTrancePvE, SummonSolarBahamutPvE. | abgeleitet |

## SMN_Reborn.SummonOrderType

One of TopazEmeraldRuby, TopazRubyEmerald, EmeraldTopazRuby, RubyEmeraldTopaz. (abgeleitet)

[SMN_Reborn.cs](../../RotationSolver/Rotations/Magical/Summoner/SMN_Reborn.cs)

## SMN_Reborn.SwiftcastMovementPriority

One of LastResort, First. (abgeleitet)

[SMN_Reborn.cs](../../RotationSolver/Rotations/Magical/Summoner/SMN_Reborn.cs)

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

## SummonerRotation.SearingPhase

Which burst phase the Summoner is standing in, if any. Kinds, not positions: Solar occupies two of the four demi slots in a cycle, and whoever holds it holds both. (1× bestätigt)

[SummonerRotation.Universal.cs](../../RotationSolver/Rotations/Magical/Summoner/SummonerRotation.Universal.cs)
