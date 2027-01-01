# Rotations.Limited.BlueMage.BlueMageRotation

<!-- Written by function_docs.py; changes here are overwritten. -->

Ein Typ aus Rotations.Limited.BlueMage.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

## BlueMageRotation

Base of the Blue Mage rotations: exposes Aetheric Mimicry and burst statuses, derives the role from the mimicry, corrects spell data and holds the spell set and Moon Flute planning. (beschrieben)

[BlueMageCarnivaleSet.cs](../../RotationSolver/Rotations/Limited/BlueMage/BlueMageCarnivaleSet.cs) · [BlueMageRotation.Carnivale.cs](../../RotationSolver/Rotations/Limited/BlueMage/BlueMageRotation.Carnivale.cs) · [BlueMageRotation.Channels.cs](../../RotationSolver/Rotations/Limited/BlueMage/BlueMageRotation.Channels.cs) · [BlueMageRotation.HealTarget.cs](../../RotationSolver/Rotations/Limited/BlueMage/BlueMageRotation.HealTarget.cs) · [BlueMageRotation.HitResponse.cs](../../RotationSolver/Rotations/Limited/BlueMage/BlueMageRotation.HitResponse.cs) · [BlueMageRotation.Jobs.cs](../../RotationSolver/Rotations/Limited/BlueMage/BlueMageRotation.Jobs.cs) · [BlueMageRotation.LowChance.cs](../../RotationSolver/Rotations/Limited/BlueMage/BlueMageRotation.LowChance.cs) · [BlueMageRotation.MoonFlute.cs](../../RotationSolver/Rotations/Limited/BlueMage/BlueMageRotation.MoonFlute.cs) · [BlueMageRotation.Universal.cs](../../RotationSolver/Rotations/Limited/BlueMage/BlueMageRotation.Universal.cs) · [BlueMageRotation.cs](../../RotationSolver/Rotations/Limited/BlueMage/BlueMageRotation.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AddBasics(int, Dictionary\<uint, IBaseAction\>, uint\[\], List\<CarnivalePick\>) | A kind of the basics no point covers yet gets a point of its own, so "Apply" keeps or adds it: the best of its kind in the set, else the best learned. | beschrieben |
| AddChains(int, CarnivaleSets.Pick\[\], Dictionary\<uint, IBaseAction\>, uint\[\], List\<CarnivalePick\>) | Spells for a weakness to control no point of the guide uses (concept 22, "Kontrollketten im Satz", A1514): where the stage names neither Ultravibration nor a required point, the Ram's Voice and Ultravibration for an enemy open to … | beschrieben |
| AddCoverageFillers(int, Dictionary\<uint, IBaseAction\>, uint\[\], List\<CarnivalePick\>) | A762 (concept 22, "Jeder Gegner braucht einen Zauber, der ihn trifft"): an enemy of the stage immune to every damaging spell of the proposal gets a recommended point: the filler with the most damage per time on it, first of those in the … | 1× bestätigt |
| AddOverTime(IBaseAction, StatusID, float) | A damage over time without a recast is ready when its own effect ends. Only one Breath of Magic runs at a time, so its bearer decides; Song of Torment is asked at the enemy RSR attacks. | beschrieben |
| AddWeaknessFillers(int, CarnivaleSets.Pick\[\], Dictionary\<uint, IBaseAction\>, uint\[\], List\<CarnivalePick\>) | A647: an element an enemy of the stage is weak to and no filler point of the guide names gets a recommended point - the learned filler of that element (a GCD without a recast of its own, a potency in its text) with the most potency per … | 1× bestätigt |
| AddWindowSpell(WindowSpell) | Adds a spell to the Moon Flute window list; of several in the same recast group only the one with the highest potency stays. | beschrieben |
| AnotherPlayerBurns(StatusID) | Whether a living enemy carries another player's status: only one Breath of Magic and one Mortal Flame run at a time, and a second Blue Mage's replaces the first (concept 01, "Ewige Flammen", A1511). | 1× bestätigt |
| ApokalypsisPays() | Whether Apokalypsis brings more than what it holds back, over the enemies its CanUse chose and at most until they fall: Being Mortal, which shares its recast, and - unless Waxing Nocturne is closing - the best filler for the length of the … | 1× bestätigt |
| BadBreathStopsCast(IBattleChara, float, float, out IAction?) | Bad Breath, whose text says it interrupts, on a cast the game marks interruptible, when it lands in time: where Flying Sardine is not in the set or cannot go (concept 01, "MP, Minderung und Unterbrechung", A1513). | 1× bestätigt |
| BeingMortalPotency() | Returns what Being Mortal deals over the enemies in its reach, at least one counted even when none is there, whether or not it is ready; 0 where it is not in the set, switched off or its text states no potency. | beschrieben |
| BestFiller(Dictionary\<uint, IBaseAction\>, Aspect?, uint) | The learned filler - a GCD without a recast of its own, with a potency in its text - with the most potency per time times its factor on the enemy (none when immune, the weakness factor when weak; an enemy of 0 is no enemy, factor 1), of … | 1× bestätigt |
| BestOf(Dictionary\<uint, IBaseAction\>, uint\[\], Func\<IBaseAction, float?\>) | The learned spell of the greatest worth, one in the set before any other; null when none has a worth. | beschrieben |
| BlueId | = IsTank ? CombatRole.Tank : IsHealer ? CombatRole.Healer : CombatRole.DPS | abgeleitet |
| Boosted(int, float, float, float, float, bool) | Bristle before the spell, where its raise is worth more than the filler in its GCD. | beschrieben |
| BristleGain(float) | What Bristle adds to a spell of that potency; 0 without Bristle in the set or a figure in its text. | 1× bestätigt |
| CanDie(IBattleChara) | = !MaskedCarnivaleHelper.LostOn(target, CarnivaleControl.FlatOrDeath) | abgeleitet |
| CarnivaleApplying | Whether the set is being written for a stage; the improver waits meanwhile. | 1× bestätigt |
| CarnivaleFactor(IBaseAction, IBattleChara?) | What a target does to an action's damage in the Masked Carnivale, from the briefing sheet: 0 when it is immune to the action's element or attack type, the measured OwnHitWatch.WeaknessFactor when it is weak to it, else 1; 1 outside the … | 1× bestätigt |
| ChannelPotency(IBaseAction, float) | What the ticks of channel deal to one enemy within seconds, at most over the channel's length; 0 where its text states no figure. | 1× bestätigt |
| CollectWindowSpells(float) | Fills the list of spells worth casting in a Moon Flute window: ready time, recast, casts needed and potency beyond the filler, best per GCD first. Covers slotted damage spells on longer recasts and damage over time. | beschrieben |
| CooldownValue(IBaseAction) | The potency a second a damaging spell with a recast of its own brings over a long fight: all its hits, charges and damage over time, as the Moon Flute's window counts them, less the filler in the GCDs it takes, over the recast. | 1× bestätigt |
| CurrentWeather | The weather over the player by its English name, as the effect texts name it; empty where the game names none. | 1× bestätigt |
| DisplayBaseStatus() | ImGui.TextWrapped($"Aetheric Mimicry Role: {BlueId}"); | abgeleitet |
| DoomOutpacesMissile(IBattleChara) | Whether Doom beats Missile on this enemy: Missile has worked on its kind, which is then open to Doom too, and so much of the fight is left that halving it with every GCD until Doom would kill leaves more than one filler. | beschrieben |
| ElementName(Aspect) | Returns the word for an element in the window's text: fire, ice, wind, earth, lightning or water; for any other aspect the enum's own name. | beschrieben |
| EnemyName(Lumina.Excel.Sheets.AOZContentBriefingBNpc) | Returns the enemy's display name, or "enemy" with its id when the sheet has none. | beschrieben |
| ExuviationReachesDispelTarget | Whether the member to cleanse stands in Exuviation's reach around the player: the spell takes no target, so it goes out on the player, and without the member in reach it does nothing for him (concept 07, "Wer reinigt", A1694). | beschrieben |
| FillerDamageOver(float) | The damage the filler would deal in seconds, by the damage per potency measured on the player's own hits ( OwnHitWatch.DamagePerPotency); NaN while nothing is measured. | 1× bestätigt |
| FillerFactorOn(IBaseAction) | The filler's factor on the target a fixed or percentage spell would hit: Sonic Boom's or Water Cannon's; against an enemy immune to it another filler goes at the plain rate (A647). | 1× bestätigt |
| FillerRate(IBaseAction) | The potency per second action brings over the enemies its CanUse chose, 0 where its text states none: the order among the fillers. | 1× bestätigt |
| FixedDamageBeatsFiller(IBaseAction) | Whether a spell of fixed damage - 1000 Needles - deals more than the filler in the time it takes: the fixed damage its text states, at most the health of the enemies it reaches since they share it, against the measured filler damage over … | 1× bestätigt |
| FlurryFitsInWaxing(bool) | Whether Phantom Flurry goes early in Waxing Nocturne: its second use still falls into it, that use brings more than the fillers in the channel's time, and nothing stronger than the filler comes ready within it. | 1× bestätigt |
| FreeSlot(uint\[\]) | Returns the index of a spell set slot to write to: an empty one, else the last whose spell neither the stage's stored sets nor the proposal use; -1 when every slot is needed. | beschrieben |
| HasBasicInstinct | = StatusHelper.PlayerHasStatus(true, StatusID.BasicInstinct) | abgeleitet |
| HasHarmonizedBoost | = StatusHelper.PlayerHasStatus(true, StatusID.Boost\_1716) \|\| StatusHelper.PlayerHasStatus(true, StatusID.Harmonized) | abgeleitet |
| HasSurpanakhasFury | = StatusHelper.PlayerHasStatus(true, StatusID.SurpanakhasFury) | abgeleitet |
| HasWaningNocturne | = StatusHelper.PlayerHasStatus(true, StatusID.WaningNocturne) | abgeleitet |
| HasWaxingNocturne | = StatusHelper.PlayerHasStatus(true, StatusID.WaxingNocturne) | abgeleitet |
| HealthAboveStatedCost(ActionID) | Whether the share of maximum HP the text of action says it consumes (Wild Rage, 50%) leaves the player's HP, shields left out, above the critical class (concept 07). False without a figure in the text. | beschrieben |
| HealthBelowStated(ActionID) | Whether the player's HP, shields left out, is below the share the text of action states ("when your HP is below 20%", Revenge Blast): the game reads HP, a shield does not lift it. False without a figure in the text. | 1× bestätigt |
| HealthReached(IBaseAction, bool) | The current health of the enemies an action reaches as its CanUse chose them. | beschrieben |
| HealthShareBeatsFiller(IBaseAction) | Whether a spell dealing a share of each enemy's health - Launcher, Dimensional Shift - deals more than the filler in the time it takes: the share its text states (the mean, where it names several at random) of the health of the enemies it … | 1× bestätigt |
| HealWorth(IBaseAction) | The healing per time of a heal without a recast of its own and without damage, under Aetheric Mimicry: Healer, which the basics take along; 0 for White Wind, which heals by the player's own HP and states no potency. | 1× bestätigt |
| Hurts(uint, List\<CarnivalePick\>) | Whether a damaging spell of the proposal is not one the enemy is immune to. | 1× bestätigt |
| HurtsWith(uint, uint) | True when the spell has a stated potency above 0 and the enemy kind is not immune to it; an unknown resistance counts as no immunity. | beschrieben |
| ImmuneNote(int, uint) | Returns a note naming the enemies of the stage, with their act, that are immune to the spell. Empty when none is, for a spell that states no damage, and for one that interrupts. | beschrieben |
| ImproveActiveSet() | Writes one improvement of the spell set per call, out of combat, into a free slot, one with a filler or fixed-damage spell RSR does not cast, or, for Sonic Boom, a weaker best filler. | beschrieben |
| IsDamageChannel(IBaseAction) | Whether action is a damage channel: ticks while the player stands, ended by any action. | 1× bestätigt |
| IsDPS | = StatusHelper.PlayerHasStatus(true, StatusID.AethericMimicryDps) | abgeleitet |
| IsFiller(IBaseAction) | A spell to cast again and again: a GCD without a recast of its own that does not take the player down. | 1× bestätigt |
| IsHealer | = StatusHelper.PlayerHasStatus(true, StatusID.AethericMimicryHealer) | abgeleitet |
| IsPhysicalAbility(IBaseAction) | = action.Info.IsAbility && AttackTypeKind.IsPhysical(action.Action.AttackType.RowId) && ActionTooltip.StatesDamage(action.ID) | abgeleitet |
| IsPlainFiller(IBaseAction) | A spell RSR uses only as a filler: no recast of its own, one plain potency in its text and no additional effect, interrupt or enmity - so taking it out costs nothing a better filler does not give. | 1× bestätigt |
| IsTank | = StatusHelper.PlayerHasStatus(true, StatusID.AethericMimicryTank) | abgeleitet |
| KnockbackHarmless(IBaseAction) | Whether the knockback action states in its text throws nobody out of the fight's order: true without one; on enemies of boss rank; on any other only while the player fights it alone. | 1× bestätigt |
| LaysBleeding(IBaseAction) | = spell.Setting.TargetStatusProvide is { } statuses && Array.IndexOf(statuses, StatusID.Bleeding\_1714) \>= 0 | abgeleitet |
| LeavesMpReserve(IBaseAction) | Whether casting action for damage leaves the MP the set may need at once: Launcher costs 2,500 and Level 5 Death 1,500, and without the reserve a raise waits for the MP to come back (A1750). | beschrieben |
| LeftToAnotherBlueMage(StatusID) | Whether RSR leaves a damage over time only one of which runs to another Blue Mage: his already burns, or the player would lay it under Mighty Guard, whose 40% less damage it keeps for its whole time, while another Blue Mage of the party … | beschrieben |
| LifeBeatsFiller(IBaseAction) | Whether the lives of the enemies a lethal spell reaches are worth more than the filler in the time it takes. Asked after its CanUse chose its targets. | 1× bestätigt |
| MatraPotency | The potency of all hits of Matra Magic, under damage mimicry its raised one. | 1× bestätigt |
| MayTakeGateRecast(IBaseAction) | Whether a spell sharing its recast with Chelonian Gate - the Rose of Destruction, Ruby Dynamics - may take it: always, except under tank mimicry with the gate in the set while a tankbuster on the player is announced within that recast … | 1× bestätigt |
| MayTakeSharedRecast(IBaseAction) | Whether action may take the recast it shares with a defence: the Rose and Ruby Dynamics Chelonian Gate's ( MayTakeGateRecast), Matra Magic that of Dragon Force under tank and of Angel's Snack under healer mimicry - 120 s for 190 potency … | 1× bestätigt |
| MedicineType | = MedicineType.Intelligence | abgeleitet |
| Modify\_1000NeedlesPvE(ref ActionSetting) | Settings of the action \_1000NeedlesPvE: sets AttackTypeOverride, AspectOverride, TargetType, CreateConfig. | abgeleitet |
| Modify\_4TonzeWeightPvE(ref ActionSetting) | Settings of the action \_4TonzeWeightPvE: sets AttackTypeOverride, AspectOverride, IsHeavySpell, TargetStatusProvide, CreateConfig. | abgeleitet |
| ModifyAbyssalTransfixionPvE(ref ActionSetting) | Settings of the action AbyssalTransfixionPvE: sets AttackTypeOverride, AspectOverride, IsParalysisSpell, TargetStatusProvide. | abgeleitet |
| ModifyAcornBombPvE(ref ActionSetting) | Settings of the action AcornBombPvE: sets AttackTypeOverride, AspectOverride, IsSleepSpell, TargetStatusProvide, CreateConfig. | abgeleitet |
| ModifyAetherialSparkPvE(ref ActionSetting) | Settings of the action AetherialSparkPvE: sets AttackTypeOverride, AspectOverride, TargetStatusProvide, CreateConfig. | abgeleitet |
| ModifyAethericMimicryPvE(ref ActionSetting) | Settings of the action AethericMimicryPvE: sets IsFriendly, TargetType, StatusProvide. | abgeleitet |
| ModifyAlpineDraftPvE(ref ActionSetting) | Settings of the action AlpineDraftPvE: sets AttackTypeOverride, AspectOverride, CreateConfig. | abgeleitet |
| ModifyAngelsSnackPvE(ref ActionSetting) | Settings of the action AngelsSnackPvE: sets StatusProvide, CreateConfig. | abgeleitet |
| ModifyAngelWhisperPvE(ref ActionSetting) | Settings of the action AngelWhisperPvE: sets TargetType. | abgeleitet |
| ModifyApokalypsisPvE(ref ActionSetting) | Settings of the action ApokalypsisPvE: sets AttackTypeOverride, AspectOverride, IsFriendly, ActionCheck, StatusProvide, CreateConfig. | abgeleitet |
| ModifyAquaBreathPvE(ref ActionSetting) | Settings of the action AquaBreathPvE: sets AttackTypeOverride, AspectOverride, TargetStatusProvide, IsFriendly, CreateConfig. | abgeleitet |
| ModifyAvailPvE(ref ActionSetting) | Settings of the action AvailPvE: changes nothing. | abgeleitet |
| ModifyBadBreathPvE(ref ActionSetting) | Settings of the action BadBreathPvE: sets AttackTypeOverride, AspectOverride, IsFriendly, TargetStatusProvide, CreateConfig. | abgeleitet |
| ModifyBasicInstinctPvE(ref ActionSetting) | Settings of the action BasicInstinctPvE: sets IsFriendly, StatusProvide, ActionCheck. | abgeleitet |
| ModifyBeingMortalPvE(ref ActionSetting) | Settings of the action BeingMortalPvE: sets AttackTypeOverride, AspectOverride, IsFriendly, CreateConfig. | abgeleitet |
| ModifyBlackKnightsTourPvE(ref ActionSetting) | Settings of the action BlackKnightsTourPvE: sets AttackTypeOverride, AspectOverride, IsBindSpell, TargetStatusProvide, TargetStatusNeed, CreateConfig. | abgeleitet |
| ModifyBlazePvE(ref ActionSetting) | Settings of the action BlazePvE: sets AttackTypeOverride, AspectOverride, CreateConfig. | abgeleitet |
| ModifyBloodDrainPvE(ref ActionSetting) | Settings of the action BloodDrainPvE: sets AttackTypeOverride, AspectOverride. | abgeleitet |
| ModifyBombTossPvE(ref ActionSetting) | Settings of the action BombTossPvE: sets AttackTypeOverride, AspectOverride, IsStunSpell, TargetStatusProvide, IsFriendly, CreateConfig. | abgeleitet |
| ModifyBothEndsPvE(ref ActionSetting) | Settings of the action BothEndsPvE: sets AttackTypeOverride, AspectOverride, IsFriendly, CreateConfig. | abgeleitet |
| ModifyBreathOfMagicPvE(ref ActionSetting) | Settings of the action BreathOfMagicPvE: sets AttackTypeOverride, AspectOverride, TargetStatusProvide, IsFriendly, CreateConfig. | abgeleitet |
| ModifyBristlePvE(ref ActionSetting) | Settings of the action BristlePvE: sets IsFriendly, StatusProvide, CreateConfig. | abgeleitet |
| ModifyCactguardPvE(ref ActionSetting) | Settings of the action CactguardPvE: sets TargetStatusProvide, TargetType. | abgeleitet |
| ModifyCandyCanePvE(ref ActionSetting) | Settings of the action CandyCanePvE: sets AttackTypeOverride, AspectOverride, TargetStatusProvide, CreateConfig. | abgeleitet |
| ModifyChelonianGatePvE(ref ActionSetting) | Settings of the action ChelonianGatePvE: sets IsFriendly, TargetType, StatusProvide, CreateConfig. | abgeleitet |
| ModifyChirpPvE(ref ActionSetting) | Settings of the action ChirpPvE: sets AttackTypeOverride, AspectOverride, IsSleepSpell, TargetStatusProvide, CreateConfig. | abgeleitet |
| ModifyChocoMeteorPvE(ref ActionSetting) | Settings of the action ChocoMeteorPvE: sets AttackTypeOverride, AspectOverride, CreateConfig. | abgeleitet |
| ModifyColdFogPvE(ref ActionSetting) | Settings of the action ColdFogPvE: sets StatusProvide, TargetType, IsFriendly. | abgeleitet |
| ModifyCondensedLibraPvE(ref ActionSetting) | Settings of the action CondensedLibraPvE: sets AttackTypeOverride, AspectOverride, TargetStatusProvide. | abgeleitet |
| ModifyConvictionMarcatoPvE(ref ActionSetting) | Settings of the action ConvictionMarcatoPvE: sets AttackTypeOverride, AspectOverride, IsFriendly, CreateConfig. | abgeleitet |
| ModifyDeepCleanPvE(ref ActionSetting) | Settings of the action DeepCleanPvE: sets AttackTypeOverride, AspectOverride, TargetStatusNeed, ActionCheck, IsFriendly, CreateConfig. | abgeleitet |
| ModifyDevourPvE(ref ActionSetting) | Settings of the action DevourPvE: sets AttackTypeOverride, AspectOverride, StatusProvide. | abgeleitet |
| ModifyDiamondbackPvE(ref ActionSetting) | Settings of the action DiamondbackPvE: sets StatusProvide, IsFriendly, CreateConfig. | abgeleitet |
| ModifyDimensionalShiftPvE(ref ActionSetting) | Settings of the action DimensionalShiftPvE: sets AttackTypeOverride, AspectOverride, IsFriendly, IsFlatDamageDeath, CreateConfig. | abgeleitet |
| ModifyDivinationRunePvE(ref ActionSetting) | Settings of the action DivinationRunePvE: sets AttackTypeOverride, AspectOverride, CreateConfig, IsFriendly. | abgeleitet |
| ModifyDivineCataractPvE(ref ActionSetting) | Settings of the action DivineCataractPvE: sets AttackTypeOverride, AspectOverride, StatusNeed, RequiredBluSlotActionId, IsFriendly, CreateConfig. | abgeleitet |
| ModifyDoomPvE(ref ActionSetting) | Settings of the action DoomPvE: sets AttackTypeOverride, AspectOverride, TargetStatusProvide, IsFlatDamageDeath. | abgeleitet |
| ModifyDragonForcePvE(ref ActionSetting) | Settings of the action DragonForcePvE: sets StatusProvide, TargetType, IsFriendly. | abgeleitet |
| ModifyDrillCannonsPvE(ref ActionSetting) | Settings of the action DrillCannonsPvE: sets AttackTypeOverride, AspectOverride, CreateConfig, IsFriendly, TargetStatusNeed. | abgeleitet |
| ModifyEerieSoundwavePvE(ref ActionSetting) | Settings of the action EerieSoundwavePvE: sets AttackTypeOverride, AspectOverride, RemovesBenefit, IsFriendly, CreateConfig. | abgeleitet |
| ModifyElectrogenesisPvE(ref ActionSetting) | Settings of the action ElectrogenesisPvE: sets AttackTypeOverride, AspectOverride, IsFriendly, CreateConfig. | abgeleitet |
| ModifyEruptionPvE(ref ActionSetting) | Settings of the action EruptionPvE: sets AttackTypeOverride, AspectOverride, CreateConfig. | abgeleitet |
| ModifyExuviationPvE(ref ActionSetting) | Settings of the action ExuviationPvE: sets CreateConfig. | abgeleitet |
| ModifyFazePvE(ref ActionSetting) | Settings of the action FazePvE: sets AttackTypeOverride, AspectOverride, IsStunSpell, TargetStatusProvide, CreateConfig. | abgeleitet |
| ModifyFeatherRainPvE(ref ActionSetting) | Settings of the action FeatherRainPvE: sets AttackTypeOverride, AspectOverride, TargetStatusProvide, IsFriendly, CreateConfig. | abgeleitet |
| ModifyFeculentFloodPvE(ref ActionSetting) | Settings of the action FeculentFloodPvE: sets AttackTypeOverride, AspectOverride, CreateConfig. | abgeleitet |
| ModifyFinalStingPvE(ref ActionSetting) | Settings of the action FinalStingPvE: sets AttackTypeOverride, AspectOverride, ActionCheck, CreateConfig. | abgeleitet |
| ModifyFireAngonPvE(ref ActionSetting) | Settings of the action FireAngonPvE: sets AttackTypeOverride, AspectOverride, AdditionalAspects, CreateConfig. | abgeleitet |
| ModifyFlameThrowerPvE(ref ActionSetting) | Settings of the action FlameThrowerPvE: sets AttackTypeOverride, AspectOverride, IsFriendly, CreateConfig. | abgeleitet |
| ModifyFlyingFrenzyPvE(ref ActionSetting) | Settings of the action FlyingFrenzyPvE: sets SpecialType, CanTarget, AttackTypeOverride, AspectOverride, CreateConfig. | abgeleitet |
| ModifyFlyingSardinePvE(ref ActionSetting) | Settings of the action FlyingSardinePvE: sets AttackTypeOverride, AspectOverride, IsInterruptSpell. | abgeleitet |
| ModifyForceFieldPvE(ref ActionSetting) | Settings of the action ForceFieldPvE: sets AttackTypeOverride, AspectOverride, IsFriendly, TargetType. | abgeleitet |
| ModifyFrogLegsPvE(ref ActionSetting) | Settings of the action FrogLegsPvE: sets AttackTypeOverride, AspectOverride, TargetType, CreateConfig. | abgeleitet |
| ModifyGlassDancePvE(ref ActionSetting) | Settings of the action GlassDancePvE: sets AttackTypeOverride, AspectOverride, IsFriendly, CreateConfig. | abgeleitet |
| ModifyGlowerPvE(ref ActionSetting) | Settings of the action GlowerPvE: sets AttackTypeOverride, AspectOverride, IsParalysisSpell, TargetStatusProvide, CreateConfig. | abgeleitet |
| ModifyGoblinPunchPvE(ref ActionSetting) | Settings of the action GoblinPunchPvE: sets AttackTypeOverride, AspectOverride, StatusNeed. | abgeleitet |
| ModifyGobskinPvE(ref ActionSetting) | Settings of the action GobskinPvE: sets AttackTypeOverride, AspectOverride, StatusProvide, CreateConfig. | abgeleitet |
| ModifyHighVoltagePvE(ref ActionSetting) | Settings of the action HighVoltagePvE: sets AttackTypeOverride, AspectOverride, IsParalysisSpell, TargetStatusProvide, TargetStatusNeed, IsFriendly, CreateConfig. | abgeleitet |
| ModifyHydroPullPvE(ref ActionSetting) | Settings of the action HydroPullPvE: sets AttackTypeOverride, AspectOverride, IsFriendly, CreateConfig. | abgeleitet |
| ModifyIceSpikesPvE(ref ActionSetting) | Settings of the action IceSpikesPvE: sets AttackTypeOverride, AspectOverride, StatusProvide, IsFriendly, TargetType. | abgeleitet |
| ModifyInkJetPvE(ref ActionSetting) | Settings of the action InkJetPvE: sets AttackTypeOverride, AspectOverride, IsBlindSpell, TargetStatusProvide, IsFriendly, CreateConfig. | abgeleitet |
| ModifyJKickPvE(ref ActionSetting) | Settings of the action JKickPvE: sets SpecialType, CanTarget, AttackTypeOverride, AspectOverride, ActionCheck, CreateConfig. | abgeleitet |
| ModifyKaltstrahlPvE(ref ActionSetting) | Settings of the action KaltstrahlPvE: sets AttackTypeOverride, AspectOverride, IsFriendly, CreateConfig. | abgeleitet |
| ModifyLaserEyePvE(ref ActionSetting) | Settings of the action LaserEyePvE: sets AttackTypeOverride, AspectOverride, IsFriendly, CreateConfig. | abgeleitet |
| ModifyLauncherPvE(ref ActionSetting) | Settings of the action LauncherPvE: sets AttackTypeOverride, AspectOverride, IsFriendly, IsFlatDamageDeath, CreateConfig. | abgeleitet |
| ModifyLevel5DeathPvE(ref ActionSetting) | Settings of the action Level5DeathPvE: sets AttackTypeOverride, AspectOverride, IsFriendly, IsFlatDamageDeath, CreateConfig. | abgeleitet |
| ModifyLevel5PetrifyPvE(ref ActionSetting) | Settings of the action Level5PetrifyPvE: sets AttackTypeOverride, AspectOverride, IsPetrificationSpell, TargetStatusProvide, IsFriendly, CreateConfig. | abgeleitet |
| ModifyLoomPvE(ref ActionSetting) | Settings of the action LoomPvE: sets TargetType, SpecialType, AttackTypeOverride, AspectOverride, IsFriendly, CreateConfig. | abgeleitet |
| ModifyMagicHammerPvE(ref ActionSetting) | Settings of the action MagicHammerPvE: sets AttackTypeOverride, AspectOverride, CreateConfig. | abgeleitet |
| ModifyMaledictionOfWaterPvE(ref ActionSetting) | Settings of the action MaledictionOfWaterPvE: sets AttackTypeOverride, AspectOverride, IsFriendly, ActionCheck, CreateConfig. | abgeleitet |
| ModifyMatraMagicPvE(ref ActionSetting) | Settings of the action MatraMagicPvE: sets AttackTypeOverride, AspectOverride. | abgeleitet |
| ModifyMightyGuardPvE(ref ActionSetting) | Settings of the action MightyGuardPvE: sets StatusProvide. | abgeleitet |
| ModifyMindBlastPvE(ref ActionSetting) | Settings of the action MindBlastPvE: sets AttackTypeOverride, AspectOverride, IsParalysisSpell, TargetStatusProvide, IsFriendly, CreateConfig. | abgeleitet |
| ModifyMissilePvE(ref ActionSetting) | Settings of the action MissilePvE: sets AttackTypeOverride, AspectOverride, TargetType, IsFlatDamageDeath. | abgeleitet |
| ModifyMoonFlutePvE(ref ActionSetting) | Settings of the action MoonFlutePvE: sets StatusProvide, IsFriendly. | abgeleitet |
| ModifyMortalFlamePvE(ref ActionSetting) | Settings of the action MortalFlamePvE: sets AttackTypeOverride, AspectOverride, TargetStatusProvide, IsFriendly, CreateConfig. | abgeleitet |
| ModifyMountainBusterPvE(ref ActionSetting) | Settings of the action MountainBusterPvE: sets AttackTypeOverride, AspectOverride, AdditionalAspects, IsFriendly, CreateConfig. | abgeleitet |
| ModifyMustardBombPvE(ref ActionSetting) | Settings of the action MustardBombPvE: sets AttackTypeOverride, AspectOverride, CreateConfig. | abgeleitet |
| ModifyNightbloomPvE(ref ActionSetting) | Settings of the action NightbloomPvE: sets AttackTypeOverride, AspectOverride, IsFriendly, TargetStatusProvide, CreateConfig. | abgeleitet |
| ModifyNortherliesPvE(ref ActionSetting) | Settings of the action NortherliesPvE: sets AttackTypeOverride, AspectOverride, TargetStatusNeed, IsFriendly, CreateConfig. | abgeleitet |
| ModifyOffguardPvE(ref ActionSetting) | Settings of the action OffguardPvE: sets AttackTypeOverride, AspectOverride, TargetStatusProvide. | abgeleitet |
| ModifyPeatPeltPvE(ref ActionSetting) | Settings of the action PeatPeltPvE: sets AttackTypeOverride, AspectOverride, TargetStatusProvide, IsFriendly, CreateConfig. | abgeleitet |
| ModifyPeculiarLightPvE(ref ActionSetting) | Settings of the action PeculiarLightPvE: sets AttackTypeOverride, AspectOverride, TargetStatusProvide, IsFriendly, CreateConfig. | abgeleitet |
| ModifyPeripheralSynthesisPvE(ref ActionSetting) | Settings of the action PeripheralSynthesisPvE: sets AttackTypeOverride, AspectOverride, CreateConfig. | abgeleitet |
| ModifyPerpetualRayPvE(ref ActionSetting) | Settings of the action PerpetualRayPvE: sets AttackTypeOverride, AspectOverride, IsStunSpell, TargetStatusProvide. | abgeleitet |
| ModifyPhantomFlurryPvE(ref ActionSetting) | Settings of the action PhantomFlurryPvE: sets AttackTypeOverride, AspectOverride, IsFriendly, ActionCheck, StatusProvide, CreateConfig. | abgeleitet |
| ModifyPhantomFlurryPvE\_23289(ref ActionSetting) | Settings of the action PhantomFlurryPvE\_23289: sets AttackTypeOverride, AspectOverride, IsFriendly, ActionCheck, StatusNeed, CreateConfig. | abgeleitet |
| ModifyPlaincrackerPvE(ref ActionSetting) | Settings of the action PlaincrackerPvE: sets AttackTypeOverride, AspectOverride, IsFriendly, CreateConfig. | abgeleitet |
| ModifyPomCurePvE(ref ActionSetting) | Settings of the action PomCurePvE: sets IsFriendly, GCDSingleHeal. | abgeleitet |
| ModifyProteanWavePvE(ref ActionSetting) | Settings of the action ProteanWavePvE: sets AttackTypeOverride, AspectOverride, IsFriendly, CreateConfig. | abgeleitet |
| ModifyQuasarPvE(ref ActionSetting) | Settings of the action QuasarPvE: sets AttackTypeOverride, AspectOverride, IsFriendly, CreateConfig. | abgeleitet |
| ModifyRefluxPvE(ref ActionSetting) | Settings of the action RefluxPvE: sets AttackTypeOverride, AspectOverride, IsHeavySpell, TargetStatusProvide. | abgeleitet |
| ModifyRehydrationPvE(ref ActionSetting) | Settings of the action RehydrationPvE: sets IsFriendly, TargetType. | abgeleitet |
| ModifyRevengeBlastPvE(ref ActionSetting) | Settings of the action RevengeBlastPvE: sets AttackTypeOverride, AspectOverride, ActionCheck. | abgeleitet |
| ModifyRightRoundPvE(ref ActionSetting) | Settings of the action RightRoundPvE: sets AttackTypeOverride, AspectOverride, ActionCheck, IsFriendly, CreateConfig. | abgeleitet |
| ModifyRubyDynamicsPvE(ref ActionSetting) | Settings of the action RubyDynamicsPvE: sets AttackTypeOverride, AspectOverride, IsFriendly, CreateConfig. | abgeleitet |
| ModifySaintlyBeamPvE(ref ActionSetting) | Settings of the action SaintlyBeamPvE: sets AttackTypeOverride, AspectOverride, CreateConfig. | abgeleitet |
| ModifySchiltronPvE(ref ActionSetting) | Settings of the action SchiltronPvE: sets AttackTypeOverride, AspectOverride, StatusProvide, IsFriendly, TargetType. | abgeleitet |
| ModifySeaShantyPvE(ref ActionSetting) | Settings of the action SeaShantyPvE: sets AttackTypeOverride, AspectOverride, IsFriendly, CreateConfig. | abgeleitet |
| ModifySelfdestructPvE(ref ActionSetting) | Settings of the action SelfdestructPvE: sets AttackTypeOverride, AspectOverride, ActionCheck, IsFriendly, CreateConfig. | abgeleitet |
| ModifySharpenedKnifePvE(ref ActionSetting) | Settings of the action SharpenedKnifePvE: sets AttackTypeOverride, AspectOverride, TargetStatusNeed. | abgeleitet |
| ModifyShockStrikePvE(ref ActionSetting) | Settings of the action ShockStrikePvE: sets AttackTypeOverride, AspectOverride, CreateConfig. | abgeleitet |
| ModifySnortPvE(ref ActionSetting) | Settings of the action SnortPvE: sets AttackTypeOverride, AspectOverride, IsFriendly, IsInterruptSpell, CreateConfig, ActionCheck. | abgeleitet |
| ModifySongOfTormentPvE(ref ActionSetting) | Settings of the action SongOfTormentPvE: sets AttackTypeOverride, AspectOverride, TargetStatusProvide. | abgeleitet |
| ModifySonicBoomPvE(ref ActionSetting) | Settings of the action SonicBoomPvE: sets AttackTypeOverride, AspectOverride. | abgeleitet |
| ModifyStickyTonguePvE(ref ActionSetting) | Settings of the action StickyTonguePvE: sets AttackTypeOverride, AspectOverride, IsStunSpell, TargetStatusProvide. | abgeleitet |
| ModifyStotramPvE(ref ActionSetting) | Settings of the action StotramPvE: sets AttackTypeOverride, AspectOverride, IsFriendly, ActionCheck, CreateConfig. | abgeleitet |
| ModifyStotramPvE\_23416(ref ActionSetting) | Settings of the action StotramPvE\_23416: sets IsFriendly, ActionCheck, CreateConfig. | abgeleitet |
| ModifySurpanakhaPvE(ref ActionSetting) | Settings of the action SurpanakhaPvE: sets AttackTypeOverride, AspectOverride, IsFriendly, CreateConfig. | abgeleitet |
| ModifyTailScrewPvE(ref ActionSetting) | Settings of the action TailScrewPvE: sets AttackTypeOverride, AspectOverride, IsFlatDamageDeath. | abgeleitet |
| ModifyTatamigaeshiPvE(ref ActionSetting) | Settings of the action TatamigaeshiPvE: sets AttackTypeOverride, AspectOverride, IsStunSpell, TargetStatusProvide, CreateConfig. | abgeleitet |
| ModifyTheDragonsVoicePvE(ref ActionSetting) | Settings of the action TheDragonsVoicePvE: sets AttackTypeOverride, AspectOverride, IsParalysisSpell, TargetStatusProvide, TargetStatusNeed, IsFriendly, CreateConfig. | abgeleitet |
| ModifyTheLookPvE(ref ActionSetting) | Settings of the action TheLookPvE: sets AttackTypeOverride, AspectOverride, IsFriendly, CreateConfig. | abgeleitet |
| ModifyTheRamsVoicePvE(ref ActionSetting) | Settings of the action TheRamsVoicePvE: sets AttackTypeOverride, AspectOverride, TargetStatusProvide, IsFriendly, CreateConfig. | abgeleitet |
| ModifyTheRoseOfDestructionPvE(ref ActionSetting) | Settings of the action TheRoseOfDestructionPvE: sets AttackTypeOverride, AspectOverride, CreateConfig. | abgeleitet |
| ModifyTinglePvE(ref ActionSetting) | Settings of the action TinglePvE: sets AttackTypeOverride, AspectOverride, StatusProvide, CreateConfig. | abgeleitet |
| ModifyToadOilPvE(ref ActionSetting) | Settings of the action ToadOilPvE: sets StatusProvide, IsFriendly. | abgeleitet |
| ModifyTransfusionPvE(ref ActionSetting) | Settings of the action TransfusionPvE: sets AttackTypeOverride, AspectOverride, ActionCheck, IsFriendly. | abgeleitet |
| ModifyTripleTridentPvE(ref ActionSetting) | Settings of the action TripleTridentPvE: sets AttackTypeOverride, AspectOverride. | abgeleitet |
| ModifyUltravibrationPvE(ref ActionSetting) | Settings of the action UltravibrationPvE: sets AttackTypeOverride, AspectOverride, TargetStatusNeed, IsFriendly, IsFlatDamageDeath, CreateConfig. | abgeleitet |
| ModifyVeilOfTheWhorlPvE(ref ActionSetting) | Settings of the action VeilOfTheWhorlPvE: sets AttackTypeOverride, AspectOverride, StatusProvide, TargetType, IsFriendly, CreateConfig. | abgeleitet |
| ModifyWaterCannonPvE(ref ActionSetting) | Settings of the action WaterCannonPvE: sets AttackTypeOverride, AspectOverride. | abgeleitet |
| ModifyWhistlePvE(ref ActionSetting) | Settings of the action WhistlePvE: sets StatusProvide, IsFriendly. | abgeleitet |
| ModifyWhiteDeathPvE(ref ActionSetting) | Settings of the action WhiteDeathPvE: sets AttackTypeOverride, AspectOverride, StatusNeed, RequiredBluSlotActionId, TargetStatusProvide. | abgeleitet |
| ModifyWhiteKnightsTourPvE(ref ActionSetting) | Settings of the action WhiteKnightsTourPvE: sets AttackTypeOverride, AspectOverride, IsSlowSpell, TargetStatusProvide, TargetStatusNeed, CreateConfig. | abgeleitet |
| ModifyWhiteWindPvE(ref ActionSetting) | Settings of the action WhiteWindPvE: sets CreateConfig. | abgeleitet |
| ModifyWildRagePvE(ref ActionSetting) | Settings of the action WildRagePvE: sets AttackTypeOverride, AspectOverride, ActionCheck, IsFriendly, CreateConfig. | abgeleitet |
| ModifyWingedReprobationPvE(ref ActionSetting) | Settings of the action WingedReprobationPvE: sets AttackTypeOverride, AspectOverride, StatusProvide, CreateConfig. | abgeleitet |
| MoonFluteSafe(out string) | True while nothing endangers the player or party over Waxing and Waning Nocturne: no tank or healer mimicry in a party, no member in or put into the critical class, no fall of the own health into it, within that time no tankbuster on the … | beschrieben |
| MortalFlamePays(IBaseAction) | Decides whether Mortal Flame pays on the target its CanUse chose: its ticks until the estimated death must outweigh the filler in its cast, beyond those left on an own bearer when it would move. | beschrieben |
| MpReserve | What the set may need at once: a filler, Angel Whisper in a party and White Wind, as far as they are in it. | beschrieben |
| MpRunsShort | Whether the MP no longer cover what the set may need at once - Angel Whisper in a party, White Wind, a filler - and Lucid Dreaming brings none: only then a spell that restores MP is worth the filler it replaces (concept 01, "MP, Minderung … | beschrieben |
| NameReplaced(List\<CarnivalePick\>, uint\[\]) | What "Apply" would take out: its own search for a slot, run over a copy of the set. | 1× bestätigt |
| NoMimicry | = !IsTank && !IsDPS && !IsHealer | abgeleitet |
| NoteLeftOut(List\<(IBaseAction Spell, float Value, string Why)\>, Dictionary\<uint, IBaseAction\>) | Writes to the trace which learned spells of value found no slot, or that all have one, only when that list changed since the last line. Does nothing while a spell in the set recasts, since its slot cannot be judged then. | beschrieben |
| OutlivesDoom(IBattleChara) | True while the target can die to such a spell in the Masked Carnivale stage and is not expected to fall before Doom runs out, since Doom kills only then. An unknown time to kill or duration counts as outliving it. | beschrieben |
| OverSonicBoom(IBaseAction) | Checks whether a spell without a recast goes before Sonic Boom: more potency per time over the enemies it reaches, and on one target only without a longer cast, unless a Masked Carnivale target is weaker to it than to Sonic Boom. | beschrieben |
| OwnBearer(StatusID) | The living enemy that carries the player's own status, null when none does. | 1× bestätigt |
| PeatPeltOpensDeepClean(IBaseAction) | Whether Peat Pelt opens a Deep Clean for the tank (concept 01, "Mjam Mjam Matschkuchen und Großes Reinemachen", A942): Deep Clean in the set and at level, Peat Pelt reaching more than one enemy, and Spick-and-span missing or ending before … | 1× bestätigt |
| PlainFillerRate(int) | The best potency a second a plain filler of the set brings on that many enemies. | 1× bestätigt |
| PlayerFallsInWaning | Whether the player's health, carried forward over what is left of Waxing Nocturne and the whole of Waning Nocturne, falls into the critical class: the one case for Diamondback at the end of Waxing, which turns it into Waning at once and … | 1× bestätigt |
| PlayerFallsWithin(float) | Whether the player's own health, carried forward by its measured trend over seconds, falls into the heal chain's critical class (concept 07). False while health is not falling on balance, true once the forecast time to death has run out. | beschrieben |
| PotencyOverTime(IBaseAction, float) | The potency spell deals over seconds of its damage over time, its first hit included where its text states one beside the ticks. | 1× bestätigt |
| Propose(int, uint\[\]) | Returns the points for a stage: per point of its guide the first learned spell, else a learned one of the kind it asks for, else what is missing, and every learned physical ability where it asks for those; then RSR's own points for … | beschrieben |
| Raise | Only while it is in the set: without it he raises nobody, and nothing is kept for a raise (A1825). | beschrieben |
| RaisedPotencyBeatsFiller(IBaseAction) | Whether Revenge Blast at its raised potency beats the filler in the time it takes, its target's Carnivale factor counted (concept 01, "Rachestoß", A941). Asked after its CanUse, whose check holds the HP below the stated share. | 1× bestätigt |
| RamsVoiceOpensUltravibration | Whether the enemy RSR attacks can be frozen by the Ram's Voice, in whose reach it stands, and killed by Ultravibration: both in the set, not of higher level, no kind seen to be unaffected by either (concept 01, "Synergien", A508). | beschrieben |
| RequestCarnivaleSet() | The window's "Apply": the proposal's spells that are not in the set yet, written one slot per frame. | 1× bestätigt |
| Role | Gets the job role based on the current Aetheric Mimicry status. | 1× bestätigt |
| ShiftCarnivaleStage(int) | The window's buttons: another stage than the one read from the briefing. | 1× bestätigt |
| SpellName(uint, uint) | Returns the spell's name from the game sheet, or "spell" with its book number when it has none. | beschrieben |
| SpellOf(uint) | Spellbook number -\> action, through AozActionTransient (Number) and AozAction (Action), which share their rows. | **verlässlich** |
| SpellTime(IBaseAction) | The time a spell takes of the player's: its cast, or the GCD where that is longer. | 1× bestätigt |
| SpickAndSpanMaxStacks | The most stacks of Spick-and-span the Status sheet allows, 0 without a row (Deep Clean then never goes). | 1× bestätigt |
| StageEnemies(int) | The enemies of each act of a Masked Carnivale stage, from the sheets (concept 22, "Die Gegner einer Stufe stehen in den Blättern", A627, A647): the AOZContent row whose Order is the stage names per act a fight type and a row - fight type 1 … | 1× bestätigt |
| StageNames() | The stage names in the client's language: the Masked Carnivale's duties, ordered by their content. | 1× bestätigt |
| StandIn(CarnivaleSets.Kind, uint, Dictionary\<uint, IBaseAction\>, uint\[\]) | A learned spell that does what the example does (concept 22, "Ersatz derselben Art", A1354), the most of it first and one in the set before any other. None puts the player down (Self-destruct, Final Sting). | beschrieben |
| StopEnemyCastByJob(IBattleChara, float, float, out IAction?) | Flying Sardine stops a cast the game marks interruptible, at once and with "Interrupt enemy casts" on; else Bad Breath or a stun of the set that can land in time (concept 08, "Der Blaumagier stoppt mit eigenen Zaubern", A1356). | 1× bestätigt |
| StunStopsCast(IBattleChara, float, float, out IAction?) | A stun of the set that ends the enemy's cast before it goes off: those that deal damage first, Sticky Tongue last, as it draws the enemy in. | beschrieben |
| TankStance | = MightyGuardPvE | abgeleitet |
| TicksAhead(IBattleChara) | The ticks of a damage over time until the enemy's estimated death; without an estimate the enemy counts as long-lived. | 1× bestätigt |
| TicksIn(float) | = MathF.Floor(seconds / (float)TimeSpan.FromMilliseconds(DotTickTracker.TickMs).TotalSeconds) | abgeleitet |
| TryFiller(out float, out float) | The filler's potency as its effect text states it, and the time it takes; false without a filler in the set or a figure in its text. | 1× bestätigt |
| TryMoonFluteText(out float, out float, out float) | Moon Flute's Waxing and Waning Nocturne and the damage it adds, from its effect text; false when the text states them not. | 1× bestätigt |
| TryPlanMoonFlute(out MoonFlutePlan) | The Moon Flute window that gains most among those that begin with the next GCD or up to Waxing's length later (concept 01, "Mondflöte", A1511; the figures: moon\_flute\_model.py). | beschrieben |
| TryPlanSetChange(uint\[\], out int, out IBaseAction, out string) | Finds the next single change that improves the active Blue Mage spell set: a missing filler, chain partner or damage cooldown, and the slot it goes to. Uses only empty slots or fillers RSR would not cast; false when nothing improves. | beschrieben |
| TryWindowPotency(IBaseAction, float, out float, out int) | The whole potency of one use, or of the chain a use begins, on one enemy, with the enhancers the set holds for it. | 1× bestätigt |
| UpdateCarnivaleSet() | While the Masked Carnivale briefing window is open, follows the selected stage, builds the spell proposal for it and writes queued spells into the active set. Clears everything when the window is closed. | beschrieben |
| UpdateServices() | Runs the base's per-frame services and then refreshes the Masked Carnivale spell set proposal. | beschrieben |
| UseLowChance(out IAction?) | Picks a spell of low chance that beats the filler in its time: Level 5 Death, while the MP the set may need at once stay and Ultravibration, which shares its recast, has nothing to kill, then Missile, and Doom before it in a long fight … | beschrieben |
| ValueFiller | The filler the value rules weigh against: Sonic Boom, else Water Cannon, whichever is in the active set; null with neither. | 1× bestätigt |
| WaxingIsClosing | Whether no further filler and a weave slot after it fit before Waxing Nocturne ends: a channel begun now costs no GCD, since Waning bars every action, and keeps Waxing's raise to its last tick (concept 01, "Kanäle: Phantomhast und … | 1× bestätigt |
| WaxingNocturneWillEnd | = HasWaxingNocturne && StatusHelper.PlayerWillStatusEndGCD(2, 0, false, StatusID.WaxingNocturne) | abgeleitet |
| WeakEnemy(IReadOnlyList\<List\<Lumina.Excel.Sheets.AOZContentBriefingBNpc\>\>, Aspect) | The first enemy of the stage weak to the element, with its act; null when none is. | 1× bestätigt |
| WhiteWindFillsEveryone | Whether White Wind, which heals everyone in reach by the caster's current HP, fills every hurt member there (concept 01, "Gruppenheilung, Reihenfolge"). | beschrieben |
| WindowBurst(float, float, float, float, float, float, out int, out float) | What falls into a Waxing that begins at start, and what the spells held for it or barred in Waning cost. Of the spells that lay Bleeding only the first that fits counts. | beschrieben |
| WorthAs(Basic, IBaseAction) | How well the spell serves as this kind of the basics; null when it is not of the kind. | 1× bestätigt |
| WorthAs(CarnivaleSets.Kind, IBaseAction, Lumina.Excel.Sheets.Action) | How much of what the kind asks for the spell gives; null when it is not of the kind. | 1× bestätigt |
| WriteCarnivaleSet() | One slot per frame, out of combat and not between areas, read back before the next: free slots first, then from the last slot backwards the slots whose spell no point of the stage names. | 1× bestätigt |
