# Rotations.Magical.Summoner.SMN_Reborn

<!-- Written by function_docs.py; changes here are overwritten. -->

Ein Typ aus Rotations.Magical.Summoner.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

## SMN_Reborn

Defines the Reborn PvE rotation of the Summoner: its options, countdown, abilities and GCDs, with the rules for Searing Light, the big summons, Lux Solaris and movement. (beschrieben)

[SMN_Reborn.Aetherflow.cs](../../RotationSolver/Rotations/Magical/Summoner/SMN_Reborn.Aetherflow.cs) · [SMN_Reborn.AreaDamage.cs](../../RotationSolver/Rotations/Magical/Summoner/SMN_Reborn.AreaDamage.cs) · [SMN_Reborn.DemiFollows.cs](../../RotationSolver/Rotations/Magical/Summoner/SMN_Reborn.DemiFollows.cs) · [SMN_Reborn.LuxSolaris.cs](../../RotationSolver/Rotations/Magical/Summoner/SMN_Reborn.LuxSolaris.cs) · [SMN_Reborn.SearingLight.cs](../../RotationSolver/Rotations/Magical/Summoner/SMN_Reborn.SearingLight.cs) · [SMN_Reborn.Universal.cs](../../RotationSolver/Rotations/Magical/Summoner/SMN_Reborn.Universal.cs) · [SMN_Reborn.cs](../../RotationSolver/Rotations/Magical/Summoner/SMN_Reborn.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AttackAbility(IAction, out IAction?) | As CustomRotation.AttackAbility: The ability that attacks an enemy. | Auszug |
| BurstMedicineWindow | The burst demi, whoever's Searing Light stands there, and behind an own one still to come in it (concept 12, "Aetherflow, Abschlüsse und Tinktur unter dem Buff"): 30 s on the strongest phase. | 1× bestätigt |
| BurstSummon | The action that opens the burst at this level. All big summons share its recast (cooldown group 10). | 1× bestätigt |
| BurstSummonHeldElsewhere(IBaseAction) | Concept 01, "Die Necrotize der ungeraden Minute warten auf das Zwei-Minuten-Fenster", "Das Warten endet" (A952): whether the burst summon has stood ready for more than a GCD without being cast - then something else holds it (movement, a … | 1× bestätigt |
| CanHealSingleSpell | = base.CanHealSingleSpell && GcdHealsAllowed(GCDHeal) | abgeleitet |
| CarbuncleStands | Whether Carbuncle stands, which every big summon needs ("Can only be executed while Carbuncle is summoned"). | 1× bestätigt |
| CountDownAction(float) | Returns the pre-pull action: Summon Carbuncle whenever none is out, then Ruin once the countdown is down to its cast time plus lead; else the base's choice. | **verlässlich** |
| DefenseAreaAbility(IAction, out IAction?) | As CustomRotation.DefenseAreaAbility: The ability that defends an area. Asks in this order, each under conditions of its own: RadiantAegisPvE, UseAddle(), base.DefenseAreaAbility(). | Auszug |
| DefenseSingleAbility(IAction, out IAction?) | As CustomRotation.DefenseSingleAbility: The ability that defends a single character. Asks in this order, each under conditions of its own: RadiantAegisPvE, UseAddle(), base.DefenseSingleAbility(). | Auszug |
| DemiComesNext | The next GCD can bring a big summon: ready by then, switched on, and Carbuncle stands, which Dreadwyrm Trance alone does not need. | 1× bestätigt |
| DemiStands | A big summon stands: Solar Bahamut, Bahamut or Phoenix, below their levels Dreadwyrm Trance. | 1× bestätigt |
| DemiWaitsForCombat | Whether the next big summon only waits for the fight to begin. Then a filler opens it: a primal would send Carbuncle away and hold the summon back for 6 to 8 s. Whatever the burst setting: it holds Searing Light, no summon (A1792). | beschrieben |
| DisplayRotationStatus() | What the Searing Light rules decide from, and what they cost, to be read during a fight - not for anybody to evaluate afterwards. | 1× bestätigt |
| EmergencyAbility(IAction, out IAction?) | As CustomRotation.EmergencyAbility: Determines if an emergency ability can be used. Asks in this order, each under conditions of its own: SwiftcastPvE, base.EmergencyAbility(). | Auszug |
| EnergyDrainBetweenDemis(bool, bool, out IAction?) | Concept 01, SMN, "Energy Drain auch zwischen zwei Demis" (A1576): Energy Drain, or Energy Siphon before a pack, that comes back while no demi stands goes at once, unless the next demi is due within a GCD. | 1× bestätigt |
| FallbackBlockIsWorthIt | Concept 12, "Welcher Block beim Ausweichen": Titan's block, or Ifrit's with another primal still to come this round (2960 to 4480 potency under the buff against 3320 to 3880, smn\_phase\_potency.py, question 5), or where the player stands at … | 1× bestätigt |
| GarudaTime(out IAction?) | Gives the Garuda summon of the level: Summon Garuda II, below it Summon Garuda, below that or without its quest Summon Emerald. | beschrieben |
| GemshineTime(out IAction?) | Gives the single-target spell of the running attunement, the highest rank first (Rite, Ruin III, Ruin II, Ruin) and within a rank Ruby, Emerald, Topaz. The lowest rank only while the matching primal is not yet learned. | 1× bestätigt |
| GeneralAbility(IAction, out IAction?) | As CustomRotation.GeneralAbility: The ability that can be used anywhere. Asks in this order, each under conditions of its own: TryLuxSolaris(), TryRekindle(), base.GeneralAbility(). | Auszug |
| GeneralGCD(out IAction?) | As CustomRotation.GeneralGCD: Attempts to use the General GCD action. Asks in this order, each under conditions of its own: UseSummonsAndTrances(), UsePrimalFollowUps(), UseFillers(), SummonPrimals(), UseFillers(), base.GeneralGCD(). | Auszug |
| HasCheaperMovementOption | Instants that cover movement without burning Swiftcast. | 1× bestätigt |
| HasSufficientMovement | Movement long enough to justify spending a resource. | 1× bestätigt |
| HasSwiftcastMovementTarget | = (AttunementCount == 0 && SlipstreamPvE.CanUse(out \_, skipCastingCheck: true)) \|\| RubyRitePvE.CanUse(out \_, skipCastingCheck: true) | abgeleitet |
| HealAreaAbility(IAction, out IAction?) | As CustomRotation.HealAreaAbility: The ability that heals an area. Asks in this order, each under conditions of its own: TryLuxSolaris(), base.HealAreaAbility(). | Auszug |
| HealSingleAbility(IAction, out IAction?) | As CustomRotation.HealSingleAbility: The ability that heals a single character. Asks in this order, each under conditions of its own: TryRekindle(), base.HealSingleAbility(). | Auszug |
| HealSingleGCD(out IAction?) | As CustomRotation.HealSingleGCD: Offers the single-target heal GCD of a rotation, for a rotation to override; the base offers none and returns false. Asks in this order, each under conditions of its own: PhysickPvE, base.HealSingleGCD(). | Auszug |
| IfritTime(out IAction?) | Gives the Ifrit summon of the level: Summon Ifrit II, below it Summon Ifrit, below that or without its quest Summon Ruby. | 1× bestätigt |
| InBurstDemi | The summon that carries the burst stands: Solar Bahamut, below its level Demi-Bahamut, below that Dreadwyrm Trance - Astral Flow is Deathflare in both, which is what InBahamut reads. | **verlässlich** |
| LuxRunsOut | Whether at most one GCD with room for an ability still follows before Refulgent Lux ends: Lux Solaris then takes this window and keeps the next one in reserve (concept 01, "Wann Lux Solaris zündet", expiry window). | beschrieben |
| LuxSolarisDecision(bool, out string) | Whether Lux Solaris should go out now - concept 01, "Wann Lux Solaris zündet", asked in its order: prohibitions, the radius, the heal landing in full, a member in danger, and the expiry of Refulgent Lux. | beschrieben |
| Missing(IBattleChara) | = member.MaxHp \> member.CurrentHp ? member.MaxHp - member.CurrentHp : 0 | abgeleitet |
| MoveForwardGCD(out IAction?) | As CustomRotation.MoveForwardGCD: Attempts to use the Move Forward GCD action. Asks in this order, each under conditions of its own: CrimsonCyclonePvE, base.MoveForwardGCD(). | Auszug |
| MovingPastGrace | Ignore stutter-steps / slidecast adjustments. | 1× bestätigt |
| NoteSummonHold(string) | Counted only while the summon is actually due, so a hold reason that stands between demis does not add up. | 1× bestätigt |
| PhaseBookText(SearingPhase) | = SearingPhaseHeld(phase) ? "held" : SearingPhaseSeen(phase) ? "seen once" : "free" | abgeleitet |
| PreciousBrillianceTime(out IAction?) | Gives the area spell of the running attunement, the highest rank first (Catastrophe, Disaster, Outburst) and within a rank Ruby, Emerald, Topaz. The target count is left to each action. | beschrieben |
| ProtectiveAbility(IAction, out IAction?) | As CustomRotation.ProtectiveAbility: Protection and healing the rotation decides by a condition of its own, without the heal or defence flag: the player's health under the action's threshold, a raidwide announced on him, a running series … | Auszug |
| RadiantAegisAheadOfRaidwide | BMRRaidwideIn is already the earliest of BMR's timeline/hints/generic raidwide predictions, so unlike the raw BMRDamageIn/BMRDamageType pair this can't fire on a tankbuster meant for someone else. | 1× bestätigt |
| RadiantAegisDueBeforeDemi | Radiant Aegis "can only be executed while Carbuncle is summoned" (effect text), and a demi replaces Carbuncle for its 15 s. | 1× bestätigt |
| RaiseGCD(out IAction?) | As CustomRotation.RaiseGCD: Offers the raise GCD of a rotation, for a rotation to override; the base offers none and returns false. Asks in this order, each under conditions of its own: ResurrectionPvE, base.RaiseGCD(). | Auszug |
| SearingFlashBelongsToThisBuff | Concept 01, SMN, "Searing Flash vor dem Ende von Ruby's Glimmer" (A1437): whether Searing Light, anyone's, stands and no demi comes before it ends. | 1× bestätigt |
| SearingLightAgainstSummon() | Where the last Searing Light landed against the last big summon, from the actions the server confirmed. | 1× bestätigt |
| SearingLightComesInThisDemi | Concept 12, "Kommt der Buff erst in der laufenden Demi zurück": whether Searing Light goes later in the demi that stands, so that Enkindle and Astral Flow wait for it - 2500 potency in Solar, of which the buff adds 125. | 1× bestätigt |
| SearingLightWindowOpen | Concept 12, "Mehrere Beschwörer: das Zündfenster" and "Läuft Solar dem Buff davon": whether Searing Light may go now. | 1× bestätigt |
| ShouldSwiftcastForMovement() | True when Swiftcast should be used now to keep casting while moving: it is ready for that, Slipstream or Ruby Rite is waiting, and either the setting puts Swiftcast first or no other instant covers the movement. | beschrieben |
| SlipstreamMissesSearingLight | Concept 12, "Was in die Restzeit von Searing Light noch hineingeht" (A1436): whether Searing Light, anyone's, still covers the next GCD but ends before a Slipstream cast now would land. | 1× bestätigt |
| SolarOutrunsSearingLight | Concept 12, "Läuft Solar dem Buff davon" (A1330): whether the burst summon comes round before Searing Light does. | 1× bestätigt |
| StatusEndsBefore(StatusID, float) | True when the player has the status from himself and it ends in less than the given seconds; false when he does not have it. | beschrieben |
| SummonHeldSecondsNow | The time held this fight, including a hold that is still running. | 1× bestätigt |
| SummonPrimals(out IAction?) | Gives the next primal outside the Bahamut, Phoenix and Solar Bahamut phases. | beschrieben |
| SwiftcastReadyForMovement | True when Swiftcast may go for movement: the setting is on, the player has been moving in combat for more than about 1.5 s, and Swiftcast is learned, enabled, ready and not already active. | beschrieben |
| TitanTime(out IAction?) | Gives the Titan summon of the level: Summon Titan II, below it Summon Titan, below that or without its quest Summon Topaz. | beschrieben |
| TraceSearingLight() | Writes for each own Searing Light the phase it went in, where it lies against the last big summon and how long it had been ready. A GCD late, when the actions the server confirmed are on record. | 1× bestätigt |
| TryLuxSolaris(bool, out IAction?) | Gives Lux Solaris on the caster when LuxSolarisDecision says it should go, and keeps its reason and the time of the last choice for the status display. False when the decision holds it or the action itself cannot be used. | beschrieben |
| TryRekindle(out IAction?) | Lowest percentage first, and the caster himself when there is nobody else. | 1× bestätigt |
| UpdateInfo() | Runs the base's update and then writes the player's own uses of Searing Light to the trace. | beschrieben |
| UseFillers(out IAction?) | Gives the filler GCD: Ruin IV once no primal or demi is left out and no attunement remains, then the area spells, then the single-target ones, each with the demi versions first and the plain Ruin or Outburst of the level last. | beschrieben |
| UsePrimalFollowUps(out IAction?) | Gives the GCDs a primal leaves behind: Slipstream, Crimson Cyclone when standing and close enough or allowed by option, Crimson Strike, then the attunement spells, area before single. | beschrieben |
| UseSummonsAndTrances(out IAction?) | Gives Summon Carbuncle, then the big summon: Summon Bahamut, below its level Dreadwyrm Trance, then Summon Solar Bahamut. | beschrieben |
