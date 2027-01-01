# Engine.Helpers.ActionTooltip

<!-- Written by function_docs.py; changes here are overwritten. -->

Ein Typ aus Engine.Helpers.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

## ActionTooltip

An action's effect text as its tooltip shows it at the player's synced level: the client's effect text (ActionTransient, English sheet) evaluated by Dalamud's SeString evaluator. The evaluation fills in the figures a level or trait decides, which the raw text - and ActionId.resx made from it - leaves blank ("a potency of .", "Duration: s"). English whatever the client language, so a German client reads the same figures (A316, A342). What the game gives at runtime weighs more than a table fetched beforehand: it shows the patch that is running. Whether the evaluation follows a level sync is not documented; a reader whose answer depends on it says how it guards against a figure of the unsynced level. (1× bestätigt)

[ActionTooltip.AreaCount.cs](../../RotationSolver/Engine/Helpers/ActionTooltip.AreaCount.cs) · [ActionTooltip.BlueMage.cs](../../RotationSolver/Engine/Helpers/ActionTooltip.BlueMage.cs) · [ActionTooltip.RaidBuff.cs](../../RotationSolver/Engine/Helpers/ActionTooltip.RaidBuff.cs) · [ActionTooltip.cs](../../RotationSolver/Engine/Helpers/ActionTooltip.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AppliesCrowdControl(uint) | Whether the tooltip of actionId says it sets a crowd control Purify lifts on its target ("Additional Effect: Stun", Bind, Heavy, Silence, Deep Freeze, or Miracle of Nature's "Forcibly transforms target") - which a target under Resilience … | beschrieben |
| AreaAtLeastSingle(uint, int, uint) | AreaOutdamagesSingle with a tie going to the area: for a choice where the area spreads the same damage over every enemy it reaches, as a tank's spender does with enmity (A473). | 1× bestätigt |
| AreaOutdamagesSingle(uint, int, uint) | Whether area on targets enemies deals more than single on one, by the potencies their tooltips state ( TryPotencyOn). True when either cannot be read, so a caller falls back to what it did without the comparison. | 1× bestätigt |
| CareIn(string) | How an effect text cares for HP: protection first where it names both, None where it names neither. | beschrieben |
| CareOf(uint) | A1010: whether actionId heals (HP restored, healing over time, Regen) or protects (a barrier, less damage taken) or only strengthens a heal to come, by its English effect text; protection first where a text names both. | beschrieben |
| ChangesForm(uint) | Whether the tooltip of actionId says it changes the Monk's form: under Perfect Balance such a weaponskill opens a chakra, any other none. | beschrieben |
| Cleanses(uint) | Whether actionId takes a status off a member as it lands, by its English effect text (concept 07, "Reinigung oder Heilung", A1861). Kept per action. | beschrieben |
| CompareAreaToSingle(uint, int, uint, bool) | Compares the total tooltip potency of an area action on the given number of enemies with that of a single-target action on one; true when either potency cannot be read, and on a tie only with tieToArea. | beschrieben |
| DamagesEnemiesAround(uint) | Whether the effect text of actionId says the action itself deals damage to the enemies around the player, as Holy, Assize and Macrocosmos do (concept 03, "Flächen, die Gegner treffen", A826, A832). | 1× bestätigt |
| DeliversAttackAround(uint) | Whether the effect text of actionId delivers an attack to the enemies around the player, the wording of a weaponskill (Standard Finish, Tenka Goken; concept 03, A1428). Read as DamagesEnemiesAround. | 1× bestätigt |
| EvaluatedText(uint) | The evaluated text for a question whose answer does not depend on the level; null where there is none. | beschrieben |
| GaugeGain(uint) | The points actionId puts on its job's gauge, as its tooltip states them; 0 without any (A1440). | 1× bestätigt |
| GaugeGainOfAll(uint) | The points actionId puts on every gauge its tooltip names, added up (A1465). | 1× bestätigt |
| GrantsRepertoire(uint) | Whether actionId is a song: its text grants Repertoire while it runs. | 1× bestätigt |
| HandlesGuard(uint) | Whether the tooltip of actionId says it deals with Guard in PvP: it ignores it ("Ignores the effects of Guard"), removes it ("Removes target's Guard", "Removes Guard from enemies") or halves it ("Halves the defensive bonus of Guard"). | beschrieben |
| HasLowChance(uint) | Whether the text of actionId calls its chance to land low. | 1× bestätigt |
| HealsOnlyOverTime(uint) | Whether actionId heals and does so only with its ticks to come: Asylum, Aurora, Whispering Dawn, Physis, Aetherpact, Improvisation. | beschrieben |
| HealsParty(string) | = RestoresHp.IsMatch(text) && text.Contains("party members", StringComparison.Ordinal) | abgeleitet |
| HealsToo(uint) | A834: whether the effect text of actionId also heals the party - Assize, Macrocosmos, Pneuma -, kept per action. | beschrieben |
| Highest(uint, Regex) | The highest figure the pattern captures as "value" in the evaluated text; NaN when it states none. | beschrieben |
| HitsOf(uint) | How many hits one use of actionId lands on its target: three for "a threefold attack, each hit with a potency of 150", one where the text names no such count. | 1× bestätigt |
| IgnoresHigherLevel(uint) | Whether the text of actionId says it has no effect on enemies of higher level than the player: the Blue Mage's class of fixed, percentage and lethal spells (Missile, Launcher, Dimensional Shift, Tail Screw, Doom, Level 5 Death … | 1× bestätigt |
| IgnoresStunResistance(uint) | Whether the text says the action's stun lands on a target that resists stuns (Perpetual Ray). | 1× bestätigt |
| IncapacitatesSelf(uint) | Whether the tooltip of actionId says it takes the player down (Self-destruct, Final Sting). | 1× bestätigt |
| InterruptsTarget(uint) | Whether the tooltip of actionId says it interrupts its target (Flying Sardine). | 1× bestätigt |
| IsBarredWhileBound(uint) | Whether the tooltip of actionId bars it under Bind (concept 25, "PvP: Gemeinsame Aktionen", A1345). False while the text cannot be read. | beschrieben |
| KeptAnswer\`1(System.Collections.Concurrent.ConcurrentDictionary\<uint, TAnswer\>, uint, Func\<uint, string?\>, Func\<string, TAnswer\>, TAnswer) | What judge makes of the action's effect text as read gives it, kept per action in known (concept 24); unread, not kept, while there is no text to judge. | beschrieben |
| KnocksBack(uint) | Whether the text says the action knocks its targets back. | 1× bestätigt |
| KnocksMembersBack(uint) | Whether the text says the knockback takes party members too (Malediction of Water). | 1× bestätigt |
| LastsUntilReuse(uint) | Whether the effect of actionId lasts until it is used again (Mighty Guard, Wisdom of the Templar): put on once before the fight, it is there for all of it (concept 07, "Heilung außerhalb des Kampfes", A1783). Kept per action. | beschrieben |
| LaysDamageArea(uint) | Whether actionId lays a damage area as its own effect: an area that stays where it is laid and damages "any enemies who enter" it - Salted Earth, Doton - and not as the additional effect of a hit, as Slipstream's windstorm (concept 03 … | 1× bestätigt |
| LeavesDamageArea(uint) | Whether actionId leaves a damage area behind, as its own effect or as the additional effect of a hit - Salted Earth, Doton, Slipstream's windstorm. | 1× bestätigt |
| OnlyInvestigates(uint) | Whether actionId only tells something about its target and does nothing in a fight (concept 03, "Bereit, aber nicht genutzt", A1523). Read as DamagesEnemiesAround. | 1× bestätigt |
| PotencyPerGaugePoint(uint) | What a point of the gauge is worth when spenderId spends it: its stated potency over its stated cost; 0 where the tooltip states either not (A1440). | 1× bestätigt |
| RaidBuffShare(uint) | Gives what the damage buff of actionId adds to the damage under it, as a share: its stated percent, the full one where it grows by Coda or steps, else critical hits times 0.4 plus direct hits times 0.25. | beschrieben |
| RaisesDamage(uint) | Whether actionId says itself that it raises the player's damage: No Mercy, Fight or Flight, Devilment, Starry Muse, Trick Attack and Kunai's Bane carry no status whose text says it (concept 03, "K1 – Pausen: Grundlagen", A1474). | beschrieben |
| ReachesParty(uint) | Whether the damage buff of actionId reaches the party: it lies on the members, or on the enemy for whoever hits it - not only for the caster, as Kunai's Bane does. | 1× bestätigt |
| SheetText(uint) | The effect text of actionId as the English sheet has it, without the figures a level or trait decides; on any thread. Empty when the sheet has no row, null when it cannot be read. | beschrieben |
| StatedShapeBeforeYou(uint) | The shape before the player that the text of actionId names - "in a cone before you", "in a straight line before you" - for an action the sheet types as aimed at the caster, as Flamethrower and Apokalypsis are; null when it names neither … | 1× bestätigt |
| StatesDamage(uint) | Whether the text of actionId states damage - a potency, or that it deals or delivers something. | beschrieben |
| StatusDiminishes(uint) | Whether the text of actionId says its status wears off with repeated use until targets become immune for a while (Peripheral Synthesis' Lightheaded): a resisted status then says nothing about the enemy's kind. | 1× bestätigt |
| StrikesEnemiesWithoutTarget(uint) | Tells whether the effect text of actionId strikes or afflicts enemies without one as its target, by PvP wordings; ask it only of PvP actions, since 'to all enemies in a straight line' also stands in PvE texts. | beschrieben |
| Text(uint) | The evaluated effect text of actionId, empty when the sheet has no row for it or the evaluation fails. | beschrieben |
| TextMatches(uint, Regex) | Tests the action's English tooltip text against the pattern; false when the sheet or the row is missing or reading it throws. | beschrieben |
| TextState() | The job and the synced level the game evaluates an effect text with at this moment - what a kept text or a figure read from one holds for. | beschrieben |
| TryBarragePotency(uint, out float) | The potency actionId has under Barrage, as its tooltip states it; false where it names none. | 1× bestätigt |
| TryChainRise(uint, out float) | What each use raises the next one of the same action by, in percent (Surpanakha). | 1× bestätigt |
| TryControlledPotency(uint, out float) | The potency the text raises the action to on enemies under a control effect (both Knight's Tours). | 1× bestätigt |
| TryFixedDamage(uint, out float) | The fixed damage the text of actionId states ("Deals a fixed 1,000 points of physical damage"), false when it states none. | 1× bestätigt |
| TryHealthShare(uint, out float) | The share of each enemy's health the text of actionId states it deals, as a fraction: "damage equal to 30% of their current HP" gives 0.3, and "randomly dealing 50%, 30%, 20%, or 10% of their HP" the mean of the four. | 1× bestätigt |
| TryHighestComboPotency(uint, out float) | The highest combo potency the tooltip of actionId states, from its flank or rear where it names one; false where it states none. | beschrieben |
| TryHitPotency(uint, bool, bool, out float) | The potency one hit of actionId deals as its tooltip states it. | beschrieben |
| TryImpactBonus(uint, out float) | What actionId adds to Impact ("Increases the potency of Impact by 50"); false where it names nothing. | 1× bestätigt |
| TryLevelMultiple(uint, out int) | The number an enemy's level must be a multiple of for actionId to affect it ("Enemy level must be a multiple of 5", Level 5 Death and Level 5 Petrify); false when the text states none. | 1× bestätigt |
| TryMimicryPotency(uint, out float) | The potency the text raises the action to under damage mimicry (Matra Magic). | 1× bestätigt |
| TryNextSpellPotency(uint, out float) | What the action adds to each hit of the next spell, in potency (Tingle). | 1× bestätigt |
| TryNextSpellShare(uint, out float) | What the action raises the next spell by, in percent (Bristle, Whistle). | 1× bestätigt |
| TryPlainPotency(uint, out float) | The potency of actionId when its text states exactly one and no condition on it - no "when", "increased", damage over time, multiple hits, combo, positional or bonus wording - so that one hit on the main target deals that potency and … | 1× bestätigt |
| TryPotencyOn(uint, int, out float) | The potency one use of actionId deals over targets enemies, as its tooltip states it: the first enemy's potency, every further one less by the stated falloff ("30% less for all remaining enemies"), every one alike where the text states … | 1× bestätigt |
| TryRaisedPotencyLowHealth(uint, out float) | The potency the tooltip of actionId says it rises to while the player's HP is below a share ("Potency is increased to 500 when your HP is below 20%", Revenge Blast); the share itself comes from TryStatedHealthBelow. | 1× bestätigt |
| TrySecondStatedDuration(uint, out float) | The second "Duration" the text of actionId states, in seconds: the effect that follows the first one, as Moon Flute's Waning Nocturne follows its Waxing Nocturne; false when the text states fewer than two. | 1× bestätigt |
| TrySecondUsePotency(uint, out float) | The potency on the first enemy of the second use that ends a channel (Phantom Flurry). | 1× bestätigt |
| TrySideEnhancedPotency(uint, out float) | The potency actionId has from its side and under its own enhancing status together ("Flank Enhanced Potency: 620", the Reaper's Gibbet and Gallows); false where it names none. | beschrieben |
| TryStackPotency(uint, out float, out float) | The potency of the last use in a chain of stacks, and the stacks it takes (Winged Reprobation). | 1× bestätigt |
| TryStated(uint, Regex, out float) | The figure the first match of pattern captures as "value" in the text of actionId; false when the text states none. | **verlässlich** |
| TryStatedComboPotency(uint, out float) | The potency actionId deals as the next step of its combo ("Combo Potency: 160"); false when the text states none (A1426). | **verlässlich** |
| TryStatedCurePotency(uint, out float) | The healing the tooltip of actionId first states ("Cure Potency: 16,000"); in PvP one potency is one HP (concept 25, "PvP: Gemeinsame Aktionen", A756). | 1× bestätigt |
| TryStatedDamageOverTime(uint, out float, out float) | The potency of each tick and the seconds of the damage over time the tooltip of actionId states ("Additional Effect: Poison, Potency: 20, Duration: 45s"); false when it states none. | 1× bestätigt |
| TryStatedDamageUp(uint, out float) | The damage increase in percent a buff of actionId states ("increasing damage dealt by 50%"), false when it states none. | 1× bestätigt |
| TryStatedDirectHeal(uint, out float) | The potency of the heal actionId gives the moment it lands: its tooltip begins with it. False for a heal over time, and where the heal comes with an attack. | 1× bestätigt |
| TryStatedDuration(uint, out float) | The first "Duration" the text of actionId states, in seconds; false when it states none. | 1× bestätigt |
| TryStatedHealerCurePotency(uint, out float) | The healing a Blue Mage spell gives under Aetheric Mimicry: Healer, as its tooltip states it (Pom Cure 500, else 100); false when the text names none. | 1× bestätigt |
| TryStatedHealthBelow(uint, out float) | Reads the first 'HP is below N%' in the tooltip of actionId as a ratio: the share below which it defeats a target ('incapacitating foes whose HP is below 50%'), or the share of the player's own HP where the text names that (Revenge Blast). | beschrieben |
| TryStatedHealthCost(uint, out float) | The share of the player's maximum HP the tooltip of actionId says it consumes ("Consumes 50% of your maximum HP when executed", Wild Rage), as a ratio; false when it states none (concept 01, A941). | 1× bestätigt |
| TryStatedHighestKept(uint, Regex, out float) | The highest figure a pattern matches in the text, kept likewise. | beschrieben |
| TryStatedHighestPotency(uint, out float) | The potency actionId reaches at a full gauge ("Potency increases up to 1,000 as TP nears maximum", the Beastmaster's axes and Tricks); false when the text states none (A1533). | 1× bestätigt |
| TryStatedKept(uint, Regex, bool, out float) | The first figure the pattern matches, or the highest. | beschrieben |
| TryStatedKept(uint, Regex, out float) | A figure read once per action, job and level, for a check asked every frame (Revenge Blast's and Wild Rage's ActionCheck): the text does not change at a level, and a Match per frame allocates. | beschrieben |
| TryStatedManaGain(uint, out float) | The mana the text of actionId adds to a gauge of the red mage. | 1× bestätigt |
| TryStatedPeakHealth(uint, out float) | The share of its HP at which actionId reaches its highest potency on a target ("reaching its maximum value when the target has 50% HP or less"), as a ratio; false when it states none (concept 25, "PvP: Jobs", A1501). | 1× bestätigt |
| TryStatedPotency(uint, out float) | The potency the tooltip of actionId first states, without a trace line when it states none: for a reader that expects actions without potency, as a familiar's Tempered Release that only protects (B5, A522). | 1× bestätigt |
| TryStatedTotalPotency(uint, out float) | Adds up every 'potency of N' in the tooltip of actionId: an attack and the additional damage it deals after it, as Meteodrive's two hits. | beschrieben |
| TryStepPotency(uint, out float, out float) | What one step of a combo hits for: its combo potency where the tooltip states one, otherwise its potency, and what every further enemy takes after the stated falloff (A1465). False when the tooltip states no potency. | 1× bestätigt |
| TryStunnedPotency(uint, out float) | The potency the text raises the action to on a stunned target (Sharpened Knife). | 1× bestätigt |
| TryUndeadPotency(uint, out float) | The potency actionId deals against undead enemies, beside its first stated potency ("Potency increases to 500 when used against undead enemies", Saintly Beam); false when the text states none. | 1× bestätigt |
| TryWeatherPotency(uint, string, out float) | The potency the text raises the action to in one of the weathers it names, when weather - its English name - is one of them (Sea Shanty). Whole words: "Thunder" is not "thunderstorms". | 1× bestätigt |
