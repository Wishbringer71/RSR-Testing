# Rotations.Magical.Summoner.ChurinSMN

<!-- Written by function_docs.py; changes here are overwritten. -->

Ein Typ aus Rotations.Magical.Summoner.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

## ChurinSMN

Rotation "Churin SMN", a SummonerRotation. (abgeleitet)

[ChurinSMN.cs](../../RotationSolver/Rotations/Magical/Summoner/ChurinSMN.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AttackAbility(IAction, out IAction?) | As CustomRotation.AttackAbility: The ability that attacks an enemy. Asks in this order, each under conditions of its own: TryUseSearingFlash(), TryUseAetherflow(), MountainBusterPvE, base.AttackAbility(). | Auszug |
| BigSummonGCDLeft | Returns how many GCDs still begin in the running demi summon, from its remaining time over Ruin's recast, rounded up past exact multiples; 0 outside a demi summon. | beschrieben |
| BigSummonTime(out IAction?) | Picks the demi the gauge names next: Solar Bahamut, then Phoenix, then Bahamut; below Summon Bahamut's level Dreadwyrm Trance, below that Aethercharge. | beschrieben |
| CanHealSingleSpell | Allows single-target GCD heals only while no healer in the party is alive, on top of the base conditions. | beschrieben |
| CountDownAction(float) | Chooses the countdown action: opener potion, Summon Carbuncle if no pet is out, Ruin within a narrow window ending one cast time before the pull, or a demi summon if one can be used. Also refreshes the summon counters. | beschrieben |
| CrimsonCycloneTargetDistance | Concept 03, "Das Ziel einer Aktion stammt aus ihrem CanUse" (A936): read where Crimson Cyclone has not been asked, its target is the one the rotation fights, not whatever its last CanUse left. | 1× bestätigt |
| CrimsonCycloneTargetTooFar | = (CrimsonCycloneTargetDistance \> CrimsonCycloneDistance) && HasIfritFavor | abgeleitet |
| DefaultPreset() | Puts the attunement and Ruin flags back to normal play while in combat. Leaves AddCrimsonCyclone, AddSwiftcastOnGaruda and SummonOrder as a preset last wrote them. | beschrieben |
| DefenseAreaAbility(IAction, out IAction?) | As CustomRotation.DefenseAreaAbility: The ability that defends an area. Asks in this order, each under conditions of its own: RadiantAegisPvE, AddlePvE, base.DefenseAreaAbility(). | Auszug |
| DisplayRotationStatus() | Draws the status tab: demi summon and attunement counters, the remaining planned primal order of the fight preset as icons, the Ruin III counter, potion condition, main options and whether the chosen preset applies here. | beschrieben |
| EmergencyAbility(IAction, out IAction?) | As CustomRotation.EmergencyAbility: Determines if an emergency ability can be used. | Auszug |
| FightPresetCheck(FightPreset) | True when the player is in the territory of the given Cruiserweight Savage preset or targets a training dummy; always false for None. | beschrieben |
| FirstPotionTiming | First custom potion time in seconds of combat; 0 means the opener potion. Setting it rebuilds the timing list of the shared potion manager, which only the Custom strategy reads. | beschrieben |
| GarudaAttunement(out IAction?) | Runs Garuda's phase while her attunement or favor lasts and no other primal's does. | beschrieben |
| GarudaStrategy(bool, out IAction?) | Decides Slipstream against the gem spells. | beschrieben |
| GarudaTime(out IAction?) | Summons Garuda in the highest rank usable once the gauge has her ready. Closed while Titan's or Ifrit's favor is unspent. | beschrieben |
| GemshineTime(out IAction?) | Picks the single-target gem spell of the running attunement, the highest rank first. Gives false without an attunement stack and while InBigSummon is true, which below Summon Bahamut's level is always. | beschrieben |
| GeneralAbility(IAction, out IAction?) | As CustomRotation.GeneralAbility: The ability that can be used anywhere. Asks in this order, each under conditions of its own: LuxSolarisPvE, RekindlePvE, base.GeneralAbility(). | Auszug |
| GeneralGCD(out IAction?) | As CustomRotation.GeneralGCD: Attempts to use the General GCD action. Asks in this order, each under conditions of its own: SummonCarbunclePvE, BigSummonTime(), PrimalsFiller(), PrimalsTime(), SummonFiller(), base.GeneralGCD(). | Auszug |
| GetOrderForCount(int) | Returns the primal order planned for the given demi summon of the Cruiserweight M4 Savage preset (1 is the first demi); counts outside the plan give Titan, Garuda, Ifrit. | beschrieben |
| GetPrimalsFromOrder(SummonOrderType) | Returns the three primal summon actions in the given order, for display; an unknown value gives Ifrit, Garuda, Titan. | beschrieben |
| HealAreaAbility(IAction, out IAction?) | = LuxSolarisPvE.CanUse(out act) \|\| base.HealAreaAbility(nextGCD, out act) | abgeleitet |
| HealSingleAbility(IAction, out IAction?) | As CustomRotation.HealSingleAbility: The ability that heals a single character. Asks in this order, each under conditions of its own: RadiantAegisPvE, RekindlePvE, base.HealSingleAbility(). | Auszug |
| HealSingleGCD(out IAction?) | As CustomRotation.HealSingleGCD: Offers the single-target heal GCD of a rotation, for a rotation to override; the base offers none and returns false. Asks in this order, each under conditions of its own: PhysickPvE, base.HealSingleGCD(). | Auszug |
| IfritAttunement(out IAction?) | Runs Ifrit's phase while his attunement, favor or a ready Crimson Strike lasts and no other primal's does. A ready Crimson Strike goes before everything; else IfritStrategy decides, after the fight preset has updated its flags. | beschrieben |
| IfritStrategy(bool, out IAction?) | Orders Ifrit's phase. | beschrieben |
| IfritTime(out IAction?) | Summons Ifrit in the highest rank usable once the gauge has him ready. Closed while Titan's or Garuda's favor is unspent. | beschrieben |
| M4SInPrimals() | Decides for the current demi count of the Cruiserweight M4 Savage plan whether to weave in Ruin III or IV, skip an attunement and when Crimson Cyclone may go. Rewrites these flags and the AddCrimsonCyclone setting on every call. | beschrieben |
| M4SPreset() | Runs the Cruiserweight M4 Savage plan for this frame in combat: turns the Swiftcast-on-Garuda setting on, fixes the primal order during a demi summon and sets the primal-phase flags. | beschrieben |
| M4SPrimalsOrder() | Fills the planned primal order for the current and all later demi summons of the preset and overwrites the player's SummonOrder setting with the one for the current demi. | beschrieben |
| MoveForwardGCD(out IAction?) | = CrimsonCyclonePvE.CanUse(out act) \|\| base.MoveForwardGCD(out act) | abgeleitet |
| OpenerPotionTime | Seconds before the pull for the opener potion, kept in the shared potion manager. At 0 the potion instead goes in the first demi summon of the fight; above 0 it never goes, because the potion condition demands an active demi summon. | beschrieben |
| PotionUsageEnabled | { get =\> ChurinPotions.Enabled; set =\> ChurinPotions.Enabled = value; } | abgeleitet |
| PotionUsagePresets | { get =\> ChurinPotions.Strategy; set =\> ChurinPotions.Strategy = value; } | abgeleitet |
| PreciousBrillianceTime(out IAction?) | Picks the area gem spell of the running attunement, the highest rank first. | beschrieben |
| PresetEnabled(FightPreset) | Applies the fight preset for this frame if it fits the territory or a dummy is targeted, else restores the default flags. Only Cruiserweight M4 Savage does anything; the other three presets are empty. | beschrieben |
| PrimalsFiller(out IAction?) | Picks the GCD of the running attunement or a waiting favor, asking Titan, then Garuda, then Ifrit; each closes itself for a foreign attunement or favor. | beschrieben |
| PrimalsTime(out IAction?) | Picks the next primal in the order of the setting, falling to the next one when the first is not ready. | beschrieben |
| ResetCounts() | Resets the preset state for a new fight: summon and Ruin III counters, planned primal orders and the attunement and Ruin flags, back to spending both ruby attunements before Crimson Cyclone. | beschrieben |
| SecondPotionTiming | Second custom potion time in seconds of combat; 0 is treated as an opener potion. Setting it rebuilds the timing list of the shared potion manager, which only the Custom strategy reads. | beschrieben |
| SetIfritAttunementFlags(bool, bool, bool, bool) | Sets in one call when Crimson Cyclone goes relative to the ruby attunements (after both, after one, or first) and overwrites the player's setting AddCrimsonCyclone. | beschrieben |
| SetRuin3Flag(bool) | UseRuin3 = ruin3Flags; | abgeleitet |
| SetRuin4Flag(bool) | UseRuin4 = ruin4Flags; | abgeleitet |
| SetSkipAttunementFlag(bool) | SkipAttunement = skipAttunementFlag; | abgeleitet |
| SummonerGauge | = Svc.Gauges.Get\<SMNGauge\>() | abgeleitet |
| SummonFiller(out IAction?) | Picks the filler: inside a demi its own area then single spell; outside only with no primal waiting, no favor and no attunement. | beschrieben |
| SummonTimer | = SummonerGauge.SummonTimerRemaining / 1000f | abgeleitet |
| ThirdPotionTiming | Third custom potion time in seconds of combat; 0 is treated as an opener potion. Setting it rebuilds the timing list of the shared potion manager, which only the Custom strategy reads. | beschrieben |
| TitanAttunement(out IAction?) | Spends Titan's attunement, area gem spell before the single one. Closed during another primal's attunement or favor, and without a stack left it gives nothing even while Titan's Favor still waits. | 1× bestätigt |
| TitanTime(out IAction?) | Summons Titan in the highest rank usable once the gauge has him ready. Closed while Garuda's or Ifrit's favor is unspent, so their big spell is not lost. | beschrieben |
| TryUseAetherflow(out IAction?) | Spends an Aetherflow stack, Painflare before Necrotize or Fester. From Searing Light's level on only under Searing Light, and inside a demi only with four GCDs or fewer left; below that level whenever a stack is there. | beschrieben |
| TryUseAstralFlow(out IAction?) | Presses Sunflare or Deathflare once three GCDs or fewer are left in the demi. Phoenix's Rekindle is not handled here, so it gives false in Phoenix and outside a demi. | beschrieben |
| TryUseEnergyDrain(out IAction?) | Refills Aetherflow, area version first, only with no stack left. | beschrieben |
| TryUseEnkindle(out IAction?) | Presses the running demi's Enkindle once three GCDs or fewer are left in it, not at the summon. Gives false outside a demi. | 1× bestätigt |
| TryUseSearingFlash(out IAction?) | Presses Searing Flash under Searing Light, either outside a demi or with two GCDs or fewer left in one, so that it follows the demi's own abilities. | beschrieben |
| TryUseSearingLight(out IAction?) | Presses Searing Light with five GCDs or fewer left in a demi, any of the three once Solar Bahamut is learned, only Bahamut below that. Needs burst switched on and Searing Light enabled; below Summon Bahamut's level it also goes outside one. | beschrieben |
| TryUseSwiftcast(IAction, out IAction?) | Decides whether Swiftcast goes for the coming GCD, each case behind its own option: Resurrection, low-level Ruby Ruin and Ruby Outburst, Ruby Rite below Elemental Mastery, Slipstream in Garuda's attunement. | beschrieben |
| UpdateCounts() | Counts demi summons and Ruin III casts for the fight presets, once per change of state, so Ruin III twice in a row counts once. Each new demi zeroes the Ruin III count and drops past planned orders; out of combat everything is reset. | beschrieben |
| UpdateCustomTimings() | ChurinPotions.CustomTimings = new Potions.CustomTimingsData { Timings = \[FirstPotionTiming, SecondPotionTiming, ThirdPotionTiming\] }; | abgeleitet |
