# Rotations.Core

<!-- Written by function_docs.py; changes here are overwritten. -->

Die Basisklasse aller Rotationen: Reihenfolge der Entscheidungen je GCD und Fähigkeit, gemeinsame Aktionen, Gegenstände.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

## CustomRotation

Represents a custom rotation for a specific job. (beschrieben)

[CustomRotation.WaitsFor.cs](../../RotationSolver/Rotations/Core/CustomRotation.WaitsFor.cs) · [CustomRotation.WhileMoving.cs](../../RotationSolver/Rotations/Core/CustomRotation.WhileMoving.cs) · [CustomRotation_Ability.CastStop.cs](../../RotationSolver/Rotations/Core/CustomRotation_Ability.CastStop.cs) · [CustomRotation_Ability.HealTarget.cs](../../RotationSolver/Rotations/Core/CustomRotation_Ability.HealTarget.cs) · [CustomRotation_Ability.Positional.cs](../../RotationSolver/Rotations/Core/CustomRotation_Ability.Positional.cs) · [CustomRotation_Ability.Protective.cs](../../RotationSolver/Rotations/Core/CustomRotation_Ability.Protective.cs) · [CustomRotation_Ability.PvPMove.cs](../../RotationSolver/Rotations/Core/CustomRotation_Ability.PvPMove.cs) · [CustomRotation_Ability.TankProtection.cs](../../RotationSolver/Rotations/Core/CustomRotation_Ability.TankProtection.cs) · [CustomRotation_Ability.Universal.cs](../../RotationSolver/Rotations/Core/CustomRotation_Ability.Universal.cs) · [CustomRotation_Ability.cs](../../RotationSolver/Rotations/Core/CustomRotation_Ability.cs) · [CustomRotation_Actions.FullSwing.cs](../../RotationSolver/Rotations/Core/CustomRotation_Actions.FullSwing.cs) · [CustomRotation_Actions.PvP.cs](../../RotationSolver/Rotations/Core/CustomRotation_Actions.PvP.cs) · [CustomRotation_Actions.cs](../../RotationSolver/Rotations/Core/CustomRotation_Actions.cs) · [CustomRotation_BMRTimeline.cs](../../RotationSolver/Rotations/Core/CustomRotation_BMRTimeline.cs) · [CustomRotation_BasicInfo.cs](../../RotationSolver/Rotations/Core/CustomRotation_BasicInfo.cs) · [CustomRotation_DefenseHold.cs](../../RotationSolver/Rotations/Core/CustomRotation_DefenseHold.cs) · [CustomRotation_GCD.AreaDamage.cs](../../RotationSolver/Rotations/Core/CustomRotation_GCD.AreaDamage.cs) · [CustomRotation_GCD.AreaHeal.cs](../../RotationSolver/Rotations/Core/CustomRotation_GCD.AreaHeal.cs) · [CustomRotation_GCD.HealTarget.cs](../../RotationSolver/Rotations/Core/CustomRotation_GCD.HealTarget.cs) · [CustomRotation_GCD.HitResponse.cs](../../RotationSolver/Rotations/Core/CustomRotation_GCD.HitResponse.cs) · [CustomRotation_GCD.TankEnmity.cs](../../RotationSolver/Rotations/Core/CustomRotation_GCD.TankEnmity.cs) · [CustomRotation_GCD.TankPickUp.cs](../../RotationSolver/Rotations/Core/CustomRotation_GCD.TankPickUp.cs) · [CustomRotation_GCD.cs](../../RotationSolver/Rotations/Core/CustomRotation_GCD.cs) · [CustomRotation_Invoke.Dynamic.cs](../../RotationSolver/Rotations/Core/CustomRotation_Invoke.Dynamic.cs) · [CustomRotation_Invoke.Pull.cs](../../RotationSolver/Rotations/Core/CustomRotation_Invoke.Pull.cs) · [CustomRotation_Invoke.cs](../../RotationSolver/Rotations/Core/CustomRotation_Invoke.cs) · [CustomRotation_Items.BurstMedicine.cs](../../RotationSolver/Rotations/Core/CustomRotation_Items.BurstMedicine.cs) · [CustomRotation_Items.Universal.cs](../../RotationSolver/Rotations/Core/CustomRotation_Items.Universal.cs) · [CustomRotation_Items.cs](../../RotationSolver/Rotations/Core/CustomRotation_Items.cs) · [CustomRotation_LateBuff.cs](../../RotationSolver/Rotations/Core/CustomRotation_LateBuff.cs) · [CustomRotation_LimitBreak.PvP.Members.cs](../../RotationSolver/Rotations/Core/CustomRotation_LimitBreak.PvP.Members.cs) · [CustomRotation_LimitBreak.PvP.cs](../../RotationSolver/Rotations/Core/CustomRotation_LimitBreak.PvP.cs) · [CustomRotation_LimitBreak.cs](../../RotationSolver/Rotations/Core/CustomRotation_LimitBreak.cs) · [CustomRotation_OtherInfo.Channels.cs](../../RotationSolver/Rotations/Core/CustomRotation_OtherInfo.Channels.cs) · [CustomRotation_OtherInfo.HitResponse.cs](../../RotationSolver/Rotations/Core/CustomRotation_OtherInfo.HitResponse.cs) · [CustomRotation_OtherInfo.Roles.cs](../../RotationSolver/Rotations/Core/CustomRotation_OtherInfo.Roles.cs) · [CustomRotation_OtherInfo.Universal.cs](../../RotationSolver/Rotations/Core/CustomRotation_OtherInfo.Universal.cs) · [CustomRotation_OtherInfo.cs](../../RotationSolver/Rotations/Core/CustomRotation_OtherInfo.cs) · [CustomRotation_Tankbuster.cs](../../RotationSolver/Rotations/Core/CustomRotation_Tankbuster.cs) · [CustomRotation_TerritoryInfo.cs](../../RotationSolver/Rotations/Core/CustomRotation_TerritoryInfo.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Ability(IAction, out IAction?, bool) | Asks in this order: a, i, EmergencyHealAheadOfGcd(), InvulnerabilityAgainstReportedDeath(), KeepPlacedAreaOffIdleEnemies(), EmergencyAbility(), TankbusterPlanAbility(), TankSwapAbility(), TankSwapBackAbility(), MyInterruptAbility() … | abgeleitet |
| AbilityHotAnswers(IBaseAction, int, float) | An ability answers while its heal over time runs, or once it is back before the damage ends and before the cleanses, one GCD per bearer, would be through. It costs no GCD. | beschrieben |
| AbsorbedHealingFits(IBaseAction) | Whether an attack that heals the player by a share of its damage may go now, where the attack it replaces costs no recast: its healing is missing, it defeats its target, or that target stands under a Guard it passes. | beschrieben |
| ActiveDutyRotation | = Service.Config.UseDutyActions \|\| DataCenter.IsInQuestBattle ? DataCenter.CurrentDutyRotation : null | abgeleitet |
| AddJobBuffs(Job, byte, ref bool) | Adds a job's raid buffs and debuffs to the list of tracked buffs, once per job. Radiant Finale is added once when a Bard is of the level for it. | beschrieben |
| AdjustId(ActionID) | Treats one action as another. | beschrieben |
| AdjustId(uint) | Returns the id of the action the game currently puts in place of the given one, or that id itself when nothing replaces it. | beschrieben |
| After(float, List\<PlanCandidate\>, int, out float, out int) | Returns the share of maximum health a hit still takes under the chosen bundle: reduced by its mitigations, then by its barriers, never below 0. Also gives the bundle's cost and size. | beschrieben |
| AliveOtherPartyMemberCount | Counts the party members who are alive, without the player. | beschrieben |
| AliveTime | How long the player has been alive. WARNING: Do Not make this method the main of your rotation. | beschrieben |
| AllActions | All actions of this rotation. | beschrieben |
| AllBools | All bools of this rotation. | beschrieben |
| AllBytesOrInt | All bytes or integers of this rotation. | beschrieben |
| AllFloats | All floats of this rotation. | beschrieben |
| AllHostileTargets | All hostile Targets. This is all attackable targets. | beschrieben |
| AllianceMembers | Alliance members. | beschrieben |
| AllTargets | All targets. This includes both hostile and friendly targets. | beschrieben |
| AnimationLock | = DataCenter.AnimationLock | abgeleitet |
| AnnouncedAreaHitCostsMoreThanATank | Whether the measured area cast now coming costs the group more, by the figures, than the one tank a tankbuster kills without a needed member: it kills a healer, with whom the party falls, or more than one member - or anyone, while your … | beschrieben |
| AntiKnockback(JobRole, IAction, out IAction?) | Asks in this order: AntiKnockbackAbility(), ArmsLengthPvE, SurecastPvE, ArmsLengthPvE. | abgeleitet |
| AntiKnockbackAbility(IAction, out IAction?) | Determines if an anti-knockback ability can be used. True if the anti-knockback ability can be used; otherwise, false. | beschrieben |
| AnyAwakeAttacker() | Whether an awake enemy attacks the party: the fight a sleeper is kept out of goes on. | beschrieben |
| AnyOtherLivingRaiser() | Is anyone besides the player still standing who could take this raise? | beschrieben |
| AnyTriggerInEffect(IBaseAction\[\], bool) | A trigger is in effect from its use until the duration its own effect text states, and only while it has no charge back - a trigger that still holds a charge does not stretch, as the job rules had it before. | beschrieben |
| AnyTriggerOn(IBattleChara?, IBaseAction\[\]) | Whether a trigger in effect lies on the chosen target. | beschrieben |
| AreaCombo(out IAction?) | The next step of a tank's area combo around himself; false for every other job. | beschrieben |
| AreaComboPays | Whether the area combo may start on the enemies its opener was just chosen for, asked after the opener's CanUse (concept 02, "Allein und ohne Haltung: die Flächen-Combo nach ihrem Schaden", A1619). | beschrieben |
| AreaDefenseDanger(out string) | Whether an area defense must not wait: the single-target danger below, any living member in the heal chain's critical class ( ObjectHelper.IsInCriticalClass(IBattleChara), concept 07), or the announced area cast, as measured, would put an … | beschrieben |
| AreaDefenseStretched(string, IBaseAction\[\]) | The stretching of a job's own defense: after one of triggers the rest waits until that trigger's effect has run out, so two hits in a row both get something instead of the first getting everything. | beschrieben |
| AreaFetches(IBattleChara) | Whether AreaForEscapingEnemy takes this enemy in the same GCD, so the ranged attack on it waits: the area combo raises enmity as much and hits everybody around (concept 02, A1620). | beschrieben |
| AreaForEscapingEnemy(IAction?, out IAction?) | Concept 02, "Ein Gegner, den der Tank erst einmal getroffen hat, geht vor den Einzelzielketten" (A1426): a tank's area combo in place of chosen, where that misses an enemy about to leave him and the combo reaches it. | beschrieben |
| AreaHealBeatsSingle(IBaseAction?, IBaseAction?, out float, out float) | Returns whether the area heal restores more in total than the single heal, counted without overhealing, while it also reaches the single heal's target and lifts them out of need. | beschrieben |
| AreaHitOnMe | Whether the area hit behind the area-defence flag reaches the player himself. The flag asks whether the party is hit, for party mitigations; an action that protects only the player asks this as well (concept 13). | beschrieben |
| AreaReachesNewMob(IBattleChara, float) | Whether an area action of radius around center would reach an enemy that is not fighting yet while "Don't pull new enemies with AoE" is on, or in a deep dungeon "Deep dungeons: damage doesn't pull new enemies" (A834). | beschrieben |
| AreaWorthOver(IBaseAction, IBaseAction) | Whether area, after its CanUse chose where it lands, deals at least the potency of single on one target over the enemies it reaches, by the tooltips of the running patch (their first stated potency, a stated falloff applied). | beschrieben |
| ArmsLengthSlowSeconds | How long Arm's Length's Slow lasts on an enemy that struck: the second duration its effect text states, after the one of the knockback guard. A text that cannot be read answers the guard's duration. | beschrieben |
| ArmsLengthSlowsPull(bool, int) | Arm's Length for its Slow on a group pull - the rule for every tank, first built for the Dark Knight (A53) and lifted to the tank level (A194): each tank carries the same option and passes it in, with the hostile count that marks a pull … | beschrieben |
| ArrivesAt(IBattleChara, float, float) | What a doubled Southern Cross brings within radius of centre: to each member what he lacks, to each enemy the share his statuses let through. | beschrieben |
| Arriving(float, IBattleChara) | What of a heal arrives at him, in HP: less under a status that lowers healing, and no more than he lacks. | beschrieben |
| AttackAbility(IAction, out IAction?) | The ability that attacks an enemy. True if the ability can be used; otherwise, false. | beschrieben |
| AttackedFromWithin(float) | Whether an enemy within range yalms has the player as his target. | beschrieben |
| AttackSpellMayYield() | Whether the player is casting an attack spell that may be broken off for an emergency heal ability: more of it left than the action lead, and a member in the critical class whom a hit reaches before the ability could follow the cast … | beschrieben |
| AttacksSomeoneCritical(IBattleChara) | Returns whether this enemy targets the player or a living party member who is in the critical health class. False when it targets anyone else or nobody. | beschrieben |
| AttackTarget | The enemy you attack (concept 03, "Der Gegner, den du angreifst", A1334): your target in the game where that is an enemy, else the living enemy the rotation last acted on. | beschrieben |
| AutoHealAreaAbility(IAction, out IAction?) | The automatic area heal abilities, the duty's before the job's, with the heal target order and the need filter. The caller has set the heal path's target override. | beschrieben |
| AutoHealSingleAbility(IAction, out IAction?) | The automatic single heal abilities, the duty's before the job's, with the heal target order and the need filter. The caller has set the heal path's target override. | beschrieben |
| AutoState | Is RSR enabled. | beschrieben |
| AutoStatus | The automatic status, which is checked from RS. | beschrieben |
| AverageTTK | Average time to kill for all targets. | beschrieben |
| BarrierThatPaysForItself | The job's barrier that refunds its cost once a hit has spent it, if it has one: The Blackest Night's Dark Arts. Null for every other tank; their barriers and mitigations are gone for the next tankbuster once pressed. | beschrieben |
| BestBundle(List\<PlanCandidate\>, float, float, bool, bool, int, out float) | The cheapest bundle that leaves less than the budget and whose members fit into the presses left, ties to the smaller one; -1 when none does. | beschrieben |
| BigMitigationForTankbuster(IBaseAction, StatusID, IBaseAction, StatusID, out IAction?) | The big mitigation, or Rampart while that one is spent, first on a tankbuster aimed at the player: one BossModReborn predicts, a marker on him or a listed cast at him. | beschrieben |
| BigMitigationHeldInPull(IBaseAction, float) | Whether a tank's mitigation waits in a pull: "Hold mitigation in a pull until your health needs it" is on, the defence stands open by the pull alone, and the player's health, at the rate measured net of every heal and mitigation, stays at … | beschrieben |
| BitCount(int) | = mask \< 0 ? int.MaxValue : System.Numerics.BitOperations.PopCount((uint)mask) | abgeleitet |
| BMRActive | Whether BossModReborn has an active boss module loaded for the current encounter. | beschrieben |
| BMRDamageIn | Seconds until the next predicted damage event from BMR's active components. This is more precise than timeline data but has a shorter lookahead window. Returns float.MaxValue if no damage is predicted. | beschrieben |
| BMRDamageType | The type of the next predicted damage event (0=None, 1=Tankbuster, 2=Raidwide, 3=Shared). | beschrieben |
| BMRDowntimeEndIn | Seconds until the boss becomes targetable again (downtime ends). Returns float.MaxValue if no downtime end is predicted. | beschrieben |
| BMRDowntimeIn | Seconds until the boss becomes untargetable (downtime starts). Returns float.MaxValue if no downtime is predicted. | beschrieben |
| BMRDowntimeWithin(float) | True when BMR reports downtime within the specified seconds. Always false when BMR is inactive, or when the user has UseBmrTimeline disabled. | **verlässlich** |
| BMRKnockbackIn | Seconds until the next knockback event according to BMR's timeline. Returns float.MaxValue if no knockback is predicted. | beschrieben |
| BMRRaidwideIn | Seconds until the next raidwide damage event according to BMR's timeline. Returns float.MaxValue if no raidwide is predicted. | beschrieben |
| BMRRaidwideWithin(float) | True when BMR reports a raidwide within the specified seconds. Always false when BMR is inactive, or when the user has UseBmrTimeline disabled. | beschrieben |
| BMRShouldRefreshBefore(float, float, bool, IBattleChara?, IBaseAction?, StatusID\[\]) | True when a status will expire before a predicted BMR event lands, so it should be refreshed now rather than on cooldown. The 0.6s floor matches StateUpdater's own guards. Always false when BMR is inactive or UseBmrTimeline is off. | beschrieben |
| BMRShouldRefreshBefore(float, float, bool, IBattleChara?, StatusID\[\]) | As above, for callers that do not name the action they would spend. | beschrieben |
| BMRShouldRefreshBefore(float, IBaseAction) | As above, for an action that declares on itself which statuses already do its job on the player ( ActionSetting.StatusProvide), and whether only its own count ( ActionSetting.StatusFromSelf). | beschrieben |
| BMRTankbusterIn | Seconds until the next tankbuster event according to BMR's timeline. Returns float.MaxValue if no tankbuster is predicted. | beschrieben |
| BMRTankbusterWithin(float) | True when BMR reports a tankbuster within the specified seconds. Always false when BMR is inactive, or when the user has UseBmrTimeline disabled. | beschrieben |
| BMRVulnerableEndIn | Seconds until the vulnerability window ends. Returns float.MaxValue if no vulnerability end is predicted. | beschrieben |
| BMRVulnerableIn | Seconds until the boss becomes vulnerable (takes extra damage). Returns float.MaxValue if no vulnerability window is predicted. | beschrieben |
| BMRVulnWithin(float) | True when BMR reports a vulnerability window within the specified seconds. Always false when BMR is inactive, or when the user has UseBmrTimeline disabled. | beschrieben |
| BuffReturnsAfterDeath(IBaseAction) | Whether buff comes back only after the current target dies: its recast ends at or after the target's corrected time to kill. | beschrieben |
| BurstMedicineAheadOfAttacks(out IAction?) | Asks in this order: UseBurstMedicine(). | abgeleitet |
| BurstMedicineWindow | Whether the rotation's burst window for a tincture is open in the running fight. | beschrieben |
| CanCastHeals | = !StatusHelper.PlayerHealingPunished() | abgeleitet |
| CanEarlyWeave | Indicates whether the player can currently execute an early weave, i.e. | beschrieben |
| CanHealAreaAbility | Whether or not the player can use AOE heal oGCDs. | beschrieben |
| CanHealAreaSpell | Whether or not the player can use AOE heal GCDs. | beschrieben |
| CanHealSingleAbility | Whether or not the player can use ST heal oGCDs. | beschrieben |
| CanHealSingleSpell | Whether or not the player can use ST heal GCDs. | beschrieben |
| CanHitPositional(EnemyPositional, IBattleChara) | Is player in position to hit the positional? | beschrieben |
| CanLateWeave | Indicates whether the player can currently execute a late weave. | beschrieben |
| CanSleep(IBattleChara, IBaseAction) | What bars a sleep on this enemy, first or renewed: a sleep of the player's on it not shown yet, its kind or the sleeps it took this fight (SleepInterruptWatch), and in the casters' area an enemy not fighting yet or one no attack may hit … | beschrieben |
| CanStrikeNow | Whether you can strike now: in combat, a hostile within your job's range, BossMod neither moving you nor forbidding your spot, and no hit you dodge landing on you within a GCD. | beschrieben |
| CanUseWhileMoving(IBaseAction, out IAction?) | The same question as CanUse for a call whose own option says it goes while the player moves: "Use them while moving", the switch for every beneficial area on the ground, does not hold it (concept 07, "Bodenflächen dort, wo die Gruppe … | beschrieben |
| CanWeave | Safely verifies that the player is in the middle of a GCD and has enough time to weave an oGCD. | beschrieben |
| CastStartBlocked | True while no spell with a cast time can start and none is instant: the player moves without the movement lock, BossMod moves him or cancels casts, a knockback runs, no-casting is commanded, or the job's shortest cast meets BossMod's cast … | beschrieben |
| CheaperHealCover(IBaseAction, IBattleChara, bool) | The share of target's maximum HP cheaper restores if it can go to him now: its smallest heal measured in this area ( DataCenter.GetObservedHealPerCast); zero when it cannot go to him or has not been measured, which leaves the last resort … | beschrieben |
| ChooseLastResort(IBaseAction, IBattleChara?, IBaseAction, bool) | The last resort lastResort for target, or the job's cheaper instant heal cheaper in its place where its measured heal covers what is missing - Tetragrammaton for Benediction, Lustrate for Excogitation, Druochole for Taurochole, Celestial … | beschrieben |
| CollectCriticalMembers() | The party members in the heal chain's critical class, into \_criticalMembers; their number. | beschrieben |
| CombatElapsedLess(float) | Whether the battle lasted less than time seconds WARNING: Do Not make this method the main of your rotation. False through a fight that was on before the plugin loaded: its start is not known, and its opener is past. | beschrieben |
| CombatElapsedLessGCD(int) | Returns whether the fight has lasted at most this many GCDs; true out of combat too, false through a fight that began before the plugin loaded. WARNING: Do Not make this method the main of your rotation. | beschrieben |
| CombatTime | How long combat has been going. WARNING: Do Not make this method the main of your rotation. | beschrieben |
| CommandedMoveBarredByBind() | Returns whether Bind keeps the player from a move they asked for: the commanded next action, or what the rotation would use for a commanded move forward or back, is barred while bound by its own tooltip. | beschrieben |
| CommandStatus | The CMD status, which is checked from the player. | beschrieben |
| Condition | Condition. | beschrieben |
| CostsTheTincture(BaseItem, float?) | Whether an HP potion would still be on its recast when the tincture's burst begins; not while that is not known. | beschrieben |
| CountDownAction(float) | The action in countdown. | beschrieben |
| CountDownAhead | The count down ahead. | beschrieben |
| CreateSystemWarning(string) | Creates a system warning to display to the end-user. | beschrieben |
| CriticalHealGcd(out IAction?) | Concept 07, "Der Heil-GCD für ein Mitglied der kritischen Klasse" (A929): with a member in the critical class the heal path first asks the rotation's area and single heal GCDs for a heal that reaches such a member - Regen, which picks … | beschrieben |
| CurrentMp | Player's MP. | beschrieben |
| CurrentTarget | The player's target, or null if no valid target. (null clears the target) | beschrieben |
| CustomRotation() | Sets the job icon and collects the rotation's configurable options. | beschrieben |
| DamageAreaSettled(IBaseAction, IBattleChara?) | Whether a damage area laid now would hold its enemies: around centre - or the player, where none is given - at least one enemy has been inside the area's radius throughout the last GCD, and no fewer are inside it now than, of those still … | **verlässlich** |
| DamageAreaSettled(Vector3?, float) | = centre is { } at && HostileMovement.AreaHolds(at, radius, DataCenter.AllHostileTargets) | abgeleitet |
| DamageWindowOpen | A damage window is open: a raid buff another member was seen to set in this fight lies on the player, or one that raises the damage an enemy takes lies on the enemy you attack, or the player is under a tincture (Medicated). | beschrieben |
| DashDamageTarget | Concept 02, "Ansturm der Tanks im Kampf" (A954): whether a tank's dash may go for damage - only at a boss, where no pack follows before it dies; in a dungeon or an alliance raid the charge is kept for the way to the next pack. | beschrieben |
| DeadTime | How long the player has been dead. WARNING: Do Not make this method the main of your rotation. | beschrieben |
| DefenceSpentWithoutHealer | No healer alive, with "Without a living healer, spend your defence to stay alive longer" on: nothing restores what the player loses, so neither the pull hold below nor the fixed spacing of the big mitigation and Rampart keeps anything - a … | beschrieben |
| DefenseAreaAbility(IAction, out IAction?) | The ability that defends an area. True if the ability can be used; otherwise, false. | beschrieben |
| DefenseAreaGCD(out IAction?) | Attempts to use the Defense Area GCD action. True if the action can be used; otherwise, false. | beschrieben |
| DefenseSingleAbility(IAction, out IAction?) | The ability that defends a single character. True if the ability can be used; otherwise, false. | beschrieben |
| DefenseSingleGCD(out IAction?) | Attempts to use the Defense Single GCD action. True if the action can be used; otherwise, false. | beschrieben |
| DescribeHpPotionsHeld() | A530/A531: why each HP potion in the bag does not go out now, for the trace line of a player in the critical class - the first stopping condition of each, as the diagnostics window shows it. | beschrieben |
| Description | = \_description ??= GetType().GetCustomAttribute\<RotationAttribute\>()?.Description ?? string.Empty | abgeleitet |
| DispelAbility(IAction, out IAction?) | Determines if an interrupt ability can be used. True if the interrupt ability can be used; otherwise, false. | beschrieben |
| DispelGCD(out IAction?) | Attempts to use the Dispel GCD action. True if the action can be used; otherwise, false. | beschrieben |
| DisplayBaseStatus() | ImGui.TextWrapped($"If you want to display some extra information on this panel, please override the {nameof(DisplayBaseStatus)} method!"); | abgeleitet |
| DisplayRotationStatus() | ImGui.TextWrapped($"If you want to display some extra information on this panel, please override the {nameof(DisplayRotationStatus)} method!"); | abgeleitet |
| DotWorthWhileCastBlocked(IBaseAction, IBattleChara?) | Whether a damage over time on target is worth putting on again before it is due, because no spell with a cast time can start ( CastStartBlocked) and the GCD would otherwise stay empty. | beschrieben |
| DynamicFallback() | Concept 03, "Dynamische Rotation: geht eine Aktion nicht, kommt eine Alternative" (A930), D2: the GCD has stood free in a fight for longer than a GCD and the rotation chose none - its own conditions hold every GCD, as the samurai's Kenki … | beschrieben |
| EarlyDotBeatsInstant(IBaseAction, IBaseAction, IBaseAction, IBattleChara?) | Whether a damage over time put on again before it is due, while no spell with a cast time can start, deals more than instant, the attack that needs no cast: the share of filler it saves against the potency the instant states (the scholar's … | beschrieben |
| EarlyDotGains(IBaseAction, IBattleChara?, out float) | Returns whether renewing a damage over time before it is due gains anything while no cast can start, and the share of its duration gained (0..1). | beschrieben |
| EffectDurationOfAction(uint) | Returns how many seconds an action's defensive effect lasts, by the action itself or else by its trait; 0 when neither is known. | beschrieben |
| EffectGoneFromPlayer(IBaseAction) | An effect works until it is gone, not always for the time its text states: Shake It Off and Divine Veil give 30 s, and the area attack they were pressed for takes the barrier with it; Liturgy of the Bell ends at its second press or its … | beschrieben |
| EffectRangeOf(uint) | Returns the radius of an action's area in yalms from the game's sheet; 0 when the row is missing. | beschrieben |
| EmergencyAbility(IAction, out IAction?) | Determines if an emergency ability can be used. True if the emergency ability can be used; otherwise, false. | beschrieben |
| EmergencyGCD(IAction?, out IAction?) | Attempts to use the Emergency GCD action. True if the action can be used; otherwise, false. | beschrieben |
| EmergencyHealAheadOfGcd(IAction, out IAction?) | A heal ability ahead of a due GCD for a party member in the critical class (concept 07, "Die Notfallheilung zwischen zwei Zaubern"). | beschrieben |
| EmergencyHealOverCast() | The emergency heal ability the running attack spell is broken off for, or null: reported in this update, with a charge, and reaching the member on whom the hit is due. | beschrieben |
| EnemyDebuffHeldInPull(IBaseAction) | The same hold for a debuff that lowers what the enemies deal, Reprisal. Asked in CanUse, not where a rotation presses it, so that every rotation follows it. | beschrieben |
| EnoughWeaveTime | Checks if there is enough remaining time in the current GCD to execute an off-global action without clipping. | beschrieben |
| EventidePaysForHisHp(IBaseAction) | Eventide's potency rises with the player's HP and takes all but one of them: both grow alike with his health, so at any health it pays as an attack where the rise over the enemies it strikes covers his maximum HP. | beschrieben |
| FallRisk(uint) | Hallowed Ground and Superbolide keep the hit off. | beschrieben |
| FallsBeforeTheNextWeave() | With no healer alive the player falls before the next weave window (the forecast of the potion's own threshold): the tincture is lost with the player, so the potion goes. | beschrieben |
| FallsWithin(ActionID) | Whether the player stands in the critical class, or the measured course of his HP brings him there while protection would last by its effect text. | beschrieben |
| FallsWithin(IBattleChara, ActionID) | FallsWithin(ActionID) for a member a healer protects. | beschrieben |
| FightEndsWithin(int, IBaseAction?) | Whether the last boss leaves room for no more weaponskills than count: what a gauge without a window of its own still holds goes now, one per weaponskill. Concept 03, "K2 – Kampfende: Grundlagen" (A1304). True when the fight ends with them. | beschrieben |
| FillerHealDue | Whether the filler heal ("Use GCD heals when there's nothing else to do") would heal now: the party's forecast minimum lies under its line. | beschrieben |
| FindAreaDanger(out string) | Returns whether a living party member is in the critical health class, or the announced area hit would put an unprotected one there. Gives the reason as text for the trace, empty when there is no danger. | beschrieben |
| FindNeeded(List\<PlanCandidate\>, int, List\<PlanCandidate\>, List\<PlanCandidate\>, float, float, int) | The plan's members and the own mitigation standing or on its way that the hit cannot be survived without - no bundle without it survives, the invulnerability not counted as a replacement (concept 09, "Andere Pfade, die dem Plan ein Glied … | beschrieben |
| FindSingleDanger(out string) | Returns whether the player or a tank in the party is in the critical health class, or a measured tankbuster aimed at an unprotected tank would put them there. Gives the reason as text and writes one trace line per tankbuster. | beschrieben |
| FullSwingHelps(IBattleChara) | Whether Full Swing helps against enemy (concept 25, "PvP: Wechselwirkungen und Synergien", A1346): its knockback takes the enemy out of every melee's reach, the tank's own included, and one blow lost to that weighs as much as its damage. | beschrieben |
| GameTakes(IBaseAction, IPlayerCharacter) | Returns whether the game itself would accept this action now on its chosen target, or on the player when it has none. | beschrieben |
| GapCloserAllowed(IBattleChara?, float, ActionID) | Whether an attack that carries the player onto target may go out: the target stands closer than "Only use damaging gap closers within this distance" and within rotationLimit, a rotation's own limit for that attack - or the player asked for … | beschrieben |
| GCD() | Picks the next GCD in fixed order: the player's command, emergency, interrupt, dispel, provoke, move, heal, defence, damage, then a filler heal; raises come before the move or after defence, by RaisePlayerFirst. | beschrieben |
| GcdHealsAllowed(bool) | Whether a rotation's GCD heals may go while its "Use GCDs to heal" is off: when no other healer is alive - a healer leaves them to the co-healer, a tank or damage dealer to the healers - or when those healers do not keep up, a living … | beschrieben |
| GcdHotAnswers(IBaseAction, int, float) | A GCD heal over time answers while RSR casts it against a damage over time ( HotAgainstDot), and takes fewer GCDs than the cleanses: one for each of its own durations the damage still runs, against one per bearer. | beschrieben |
| GCDTime(uint, float) | Time from GCD. | beschrieben |
| GeneralAbility(IAction, out IAction?) | The ability that can be used anywhere. True if the ability can be used; otherwise, false. | beschrieben |
| GeneralGCD(out IAction?) | Attempts to use the General GCD action. True if the action can be used; otherwise, false. | beschrieben |
| GeneralUsingAbility(JobRole, IAction, out IAction?) | Asks in this order: SecondWindPvE, BloodbathPvE, LucidDreamingPvE, SecondWindPvE. | abgeleitet |
| GetCurrentMitigationPercent() | Calculates the current cumulative mitigation percentage applied to an imminent AoE or raid-wide hit. | beschrieben |
| GroupBurstWindow | The tincture's window for a job without a burst of its own, or without one at the synced level (concept 03, "Im Kampf trinken", A1454): a raid buff another member set lies on the player or on the enemy attacked; any time when nobody in the … | beschrieben |
| GroupHealOverTimeAnswers(int, float) | Whether the job's heal over time for the party answers a damage over time borne by bearers members for left more seconds, so that the healer does not cleanse them one by one (concept 07, "Wann der Gruppen-HoT des Jobs die Reinigung … | beschrieben |
| HardCastBeatsWaitingForSwiftcast | For the two modes that promise "cooldown is higher than raise cast time": is starting the hard cast now better than waiting for Swiftcast? | beschrieben |
| HasBuffs | Determines whether the player has any active buffs or the hostile target has any active debuffs from the predefined list of status effects. | beschrieben |
| HasChocobo | True if the player has their chocobo companion out. | beschrieben |
| HasCompanion | Has the comapnion now. | beschrieben |
| HasHostilesInMaxRange | Is there any hostile target in 25 yalms? | beschrieben |
| HasHostilesInRange | Is there any hostile target in range? 25 for ranged jobs and healer, 3 for melee and tank. | beschrieben |
| HasMajorMitigation | Whether one of the big personal mitigations is already running on the player. | beschrieben |
| HasOwnAntiKnockbackGate | Whether this job's AntiKnockbackAbility override already gates the same shared role-fallback anti-knockback action (e.g. | beschrieben |
| HasOwnArmsLengthPullRule | Whether this rotation's DefenseSingleAbility already runs ArmsLengthSlowsPull with its own option and holds. | beschrieben |
| HasOwnInterruptGate | Whether this job's InterruptAbility override already gates the same shared role-fallback interrupt action (e.g. | beschrieben |
| HasPVPGuard | = StatusHelper.PlayerHasStatus(true, StatusHelper.PvPGuardStatuses) \|\| (IsLastAction(ActionID.GuardPvP) && TimeSinceLastActionCapped \< 0.5f) | abgeleitet |
| HasRefused(List\<PlanCandidate\>, int) | Returns whether the bundle holds a mitigation marked as refused. Each bit of the mask stands for one candidate. | beschrieben |
| HasReserved(List\<PlanCandidate\>, int) | Returns whether the bundle holds a mitigation that another rule keeps back for something else. Each bit of the mask stands for one candidate. | beschrieben |
| HasSwift | Does player have swift cast, dual cast or triple cast. State | beschrieben |
| HasTankInvuln | = StatusHelper.PlayerHasStatus(true, StatusHelper.NoNeedHealingStatus) | abgeleitet |
| HasTankStance | = StatusHelper.PlayerHasStatus(true, StatusHelper.TankStanceStatus) | abgeleitet |
| HasVariantCure | = StatusHelper.PlayerHasStatus(true, StatusID.VariantCureSet) | abgeleitet |
| HasWeaved() | Have you already weaved an oGCD since the last GCD. | beschrieben |
| HealAreaAbility(IAction, out IAction?) | The ability that heals an area. True if the ability can be used; otherwise, false. | beschrieben |
| HealAreaGCD(out IAction?) | Attempts to use the Heal Area GCD action. True if the action can be used; otherwise, false. | beschrieben |
| HealAtOnceForCriticalMember(IAction, out IAction?, out IBattleChara?) | The heal ability that heals or protects a party member in the critical class the moment it lands, from the job's own automatic heal paths. | beschrieben |
| HealerLimitBreakReason(IBaseAction, float) | A healer's Limit Break heals everyone within its range after its cast, and at level 3 raises the dead: more than one member about to die - a single heal saves one -, or a member to raise. | beschrieben |
| HealForResourceWaitsForAreaHit(bool) | Whether a heal spent to keep a resource from overflowing, not because anyone lacks health, should wait: area damage on the party is announced and has not landed, and the resource is not lost within the next GCD ( lostWithinGcd). | beschrieben |
| HealingWhileDoingNothing | Whether the player is currently doing nothing (and healing). | beschrieben |
| HealSingleAbility(IAction, out IAction?) | The ability that heals a single character. True if the ability can be used; otherwise, false. | beschrieben |
| HealSingleGCD(out IAction?) | Offers the single-target heal GCD of a rotation, for a rotation to override; the base offers none and returns false. True when one can be used. | beschrieben |
| HealthAreaAbility | = Service.Config.HealthAreaAbility | abgeleitet |
| HealthAreaAbilityHot | = Service.Config.HealthAreaAbilityHot | abgeleitet |
| HealthAreaSpell | = Service.Config.HealthAreaSpell | abgeleitet |
| HealthAreaSpellHot | = Service.Config.HealthAreaSpellHot | abgeleitet |
| HealthForDyingTanks | = Service.Config.HealthForDyingTanks | abgeleitet |
| HealthSingleAbility | = Service.Config.HealthSingleAbility | abgeleitet |
| HealthSingleAbilityHot | = Service.Config.HealthSingleAbilityHot | abgeleitet |
| HealthSingleSpell | = Service.Config.HealthSingleSpell | abgeleitet |
| HealthSingleSpellHot | = Service.Config.HealthSingleSpellHot | abgeleitet |
| HelpTakesNeededMember(IBaseAction) | Whether help, aimed at another member, takes away something the plan needs: the same button with no second charge (The Blackest Night, Heart of Corundum, Oblation on its last charge), the same recast group (Nascent Flash and … | beschrieben |
| HelpTankbusterTarget(IBaseAction, out IAction?, Func\<IBattleChara, bool\>?, bool) | help on another party member a tankbuster is aimed at - marker or targeted cast (DataCenter.IsTankbusterAimedAt) -, never on the player, whom his own defence and its options cover. | beschrieben |
| HelpWinsTriage(IBattleChara) | The triage for every help of a tank that takes a member what he needs himself - Nascent Flash, Heart of Corundum, Intervention (concept 09, "Die Triage: wer verzichtet, wenn beide es brauchen"): a healer in the critical class wins, as the … | beschrieben |
| HitDueBeforeCastEnds(IBattleChara) | = Player is { } player && DataCenter.HitDueWithin(member, player.TotalCastTime - player.CurrentCastTime + ActionHelper.AbilityClipWindow) | abgeleitet |
| HitSeriesHitsLeft | How many more hits of a learned series on the party the player would still take - a series running, or one an enemy cast announces within the next GCD; 0 when none. | beschrieben |
| HoldAreaDefense(bool, string) | Whether a strategic hold of an area defense stands. wanted is the job's own reason to hold; the hold yields when the party is in danger ( AreaDefenseDanger). True while the hold stands. | beschrieben |
| HoldAreaDefenseForDamage(bool, string) | HoldAreaDefense for a hold that keeps a weave free for damage: it delays the defence and never drops it. | beschrieben |
| HoldAutomaticAbilities | = WaitingForActionUpdate | abgeleitet |
| HoldCapsCharges(IBaseAction, float) | Whether holding action for holdSeconds lets all its charges stand full before the hold ends: the recharge stops there, and every second at the maximum is recast lost that pushes each later use back. | beschrieben |
| HoldCostsFullUse(IBaseAction, float, float) | HoldCostsUse for an effect that lasts effectSeconds: only uses whose effect runs in full before the target falls count, and a hold after which none does costs one (A1293). | beschrieben |
| HoldCostsUse(IBaseAction, float) | Whether holding action for holdSeconds costs it a use before the hostile target dies: fewer of its recasts fit into the target's corrected time to kill after the hold than without it - The Balance's test for aligning a cooldown with a buff … | beschrieben |
| HoldDefenceForTankbuster() | Whether the rated defence aimed at the player is held this cycle, and what of it stays free. | beschrieben |
| HoldPartyHeal(bool, string) | Whether a strategic hold of a heal the player casts on the party stands. | beschrieben |
| HoldSelfHeal(bool, string) | Whether a strategic hold of a heal the player casts on itself stands; it yields when the player is in the critical class. The same universal layer as the defense holds, for the one member such a heal can reach. True while the hold stands. | beschrieben |
| HoldsForOthersOrOutdamages(IBaseAction, IBaseAction, ReadOnlySpan\<IBaseAction\>) | The answer of AreaComboPays: always while the tank holds enemies for others - his stance, a party -, since every hit on a further enemy keeps it on him; else where the area combo deals at least the single-target chain per GCD, by the … | beschrieben |
| HoldSingleDefense(bool, string) | Whether a strategic hold of a single-target defense stands; it yields when the player or a tank is in danger ( SingleDefenseDanger). True while the hold stands. | beschrieben |
| HoldSingleDefenseForDamage(bool, string) | HoldSingleDefense for a hold that keeps a weave free for damage, with the same limit as HoldAreaDefenseForDamage. A pull without a tankbuster has no last weave: there the hold yields to danger alone. True while the hold stands. | beschrieben |
| HoldsLimitBreakPvP | Whether the job keeps its Limit Break in PvP for an own action that is about to come back and belongs with it. | beschrieben |
| HolySheltronPays() | Whether the barrier of Holy Sheltron pays: an enemy has the player as his target and spends it, or one stands where it bursts when nobody does (concept 25, "PvP: Jobs", A1495). | beschrieben |
| HostileOutputPercent(IBattleChara) | What share of its damage output a hostile still has, in percent, given the throttles on it. | beschrieben |
| HostileTarget | The last attacked hostile target. | beschrieben |
| HotAgainstDot(out IAction?) | A heal over time on a party member whom an enemy's damage over time alone takes below the single-heal threshold before a heal over time laid now would run out (concept 08, "Schaden über Zeit: HoT gegen DoT", A432). | beschrieben |
| HotAgainstDotByJob(out IAction?) | The job's heals over time against an enemy's damage over time, through TryHotAgainstDot. | beschrieben |
| HpPotions | = Consumables.HpPotions | abgeleitet |
| ICustomRotation.Configs | = \_configs | abgeleitet |
| ICustomRotation.IsInBurstWindow | = IsBursting() | abgeleitet |
| IgnorePvPInvincibility | = Service.Config.IgnorePvPInvincibility | abgeleitet |
| InClearedDuty | Whether the player has cleared the duty they are in, as the game keeps it (A779): a cleared duty is farmed, one not yet cleared is learned with wipes. A rotation may weigh a tincture in the opener by it; outside an instanced duty false. | beschrieben |
| InCombat | Is in combat. | beschrieben |
| InCombatPause | A pause in the fight: in combat, and no hostile within 25 yalms - nothing to strike, the boss untargetable or gone. | beschrieben |
| InRangeOfPet(float) | Counts how many party members (alive and not full HP) are within range of the pet. | **verlässlich** |
| InSleepArea(IBattleChara, IBattleChara, float) | = Vector3.Distance(other.Position, centre.Position) - other.HitboxRadius \<= radius | abgeleitet |
| InterruptAbility(IAction, out IAction?) | Determines if an interrupt ability can be used. True if the interrupt ability can be used; otherwise, false. | beschrieben |
| Invoke(out IAction?) | Asks in this order: LimitBreakWhenAlone(), Ability(). | abgeleitet |
| InvokeServices() | Calls UpdateServices for an enabled rotation; a failure is logged once and stops nothing else. | beschrieben |
| Invulnerability | The tank's own invulnerability - Hallowed Ground, Holmgang, Living Dead, Superbolide - for the rules that need to know whether it can still save him. Null for every other job. | beschrieben |
| InvulnerabilityAgainstReportedDeath(out IAction?) | Concept 09, "Ein gemeldeter Treffer, der tötet" (A617): the damage the game has reported on the tank and not yet taken ( ReportedDamage), which is what his barrier leaves of it, reaches his HP - his invulnerability goes now, in the moment … | beschrieben |
| InvulnerabilityCovers(TankbusterForecast.Cast, bool) | Whether an invulnerability on the player covers cast - lasts over InvulnerabilityHorizon, from now -: its status, or - between the own press and the status showing - its record ( PendingStands). | beschrieben |
| InvulnerabilityCovers(TankbusterForecast.Cast, float, bool) | Returns whether an invulnerability protects the player for the given number of seconds, by its status or by a use whose status has not shown yet. | beschrieben |
| InvulnerabilityCoversEveryCast(TankbusterPlan) | An invulnerability that outlasts every cast now coming at the player covers them all. The casts' times are taken to now, like the plan's. | beschrieben |
| InvulnerabilityHorizon(TankbusterForecast.Cast, float) | H\_I (concept 09, A454): how long an invulnerability has to last, from now, to cover cast - until the series' last hit, or where none can reach that far, as far as one pressed at the last GCD reaches. | beschrieben |
| InvulnerabilityReadyBy(float) | Whether the invulnerability is available within seconds: everything RSR's own check would refuse it for that is known beforehand - learned and unlocked, enabled, on a slot, the action's time-to-kill threshold - and off cooldown by then. | beschrieben |
| InvulnerabilityTakesOver | Whether your invulnerability can take the measured tankbuster over from a member the plan loses. | beschrieben |
| InvulnerabilityUsable(out IBaseAction?) | Whether RSR would use the tank's invulnerability for the next hit whatever it is: it exists for the job, is learned at the current level, enabled, and its threshold (HealthForDyingTanks) is above zero. | beschrieben |
| IsBack(IBaseAction) | The placed object of these is where the player's own dash forward began (Hellsgate, Pole Star). | beschrieben |
| IsBurst | In the burst status. | beschrieben |
| IsBursting() | Gets whether this rotation is in burst window | beschrieben |
| IsCasting | = Player?.IsCasting ?? false | abgeleitet |
| IsCastingMultiHit | = DataCenter.IsCastingMultiHit() | abgeleitet |
| IsDead | Check if the player is dead. | beschrieben |
| IsDowntimeHeal(uint, ulong) | Whether the cast that just began is the downtime heal asked for within the last GCD: its target is judged by the downtime heal's own line as well (concept 07, "Einen Heilzauber abbrechen, den andere überflüssig gemacht haben", A1406). | beschrieben |
| IsEmergencyHealAhead(IAction?) | Whether action is the emergency heal ability reported in this update. | beschrieben |
| IsEnabled | As ITexture.IsEnabled: Gets or sets a value indicating whether the texture is enabled.  | abgeleitet |
| IsEvenMinute() | Determines if the current combat time is within an even minute. | beschrieben |
| IsFinishingBlow(uint) | = limitBreak is PvPLimitBreakRow.MarksmansSpite or PvPLimitBreakRow.Meteodrive or PvPLimitBreakRow.SeitonTenchu or PvPLimitBreakRow.Zantetsuken | abgeleitet |
| IsForward(IBaseAction) | Not a leap to a member (Guardian): it takes his damage and stays a protection. | beschrieben |
| IsFullParty | Whether the number of party members is 8. | beschrieben |
| IsGaugeLimitBreak(IBaseAction) | Whether the Limit Break button holds a Limit Break of the gauge: its own action, or one it turns into that its text names by the full gauge - Summon Phoenix after Summon Bahamut. | beschrieben |
| IsInAllianceRaid | Is player in a normal or chaotic Alliance Raid. | beschrieben |
| IsInCOD | Is player in COD duty. | beschrieben |
| IsInCountdown | = Service.CountDownTime \> 0 && !DataCenter.InCombat | abgeleitet |
| IsInDMU | Is player in DMU duty. | beschrieben |
| IsInDSR | Is player in DSR duty. | beschrieben |
| IsInDuty | Is player in any instanced duty. | beschrieben |
| IsInFRU | Is player in FRU duty. | beschrieben |
| IsInHighEndDuty | Is player in high-end duty, savage, extrene or ultimate. | beschrieben |
| IsInTEA | Is player in TEA duty. | beschrieben |
| IsInTerritory(ushort) | Is in specified territory. True if the player is in the specified territory; otherwise, false. | beschrieben |
| IsInTOP | Is player in TOP duty. | **verlässlich** |
| IsInUCoB | Is player in UCoB duty. | beschrieben |
| IsInUwU | Is player in UwU duty. | beschrieben |
| IsJobstoneless | IsPGL. | beschrieben |
| IsLastAbility(bool, ReadOnlySpan\<IAction\>) | Last used Ability. WARNING: Do Not make this method the main of your rotation. | beschrieben |
| IsLastAbility(ReadOnlySpan\<ActionID\>) | Last used Ability. WARNING: Do Not make this method the main of your rotation. | beschrieben |
| IsLastAction(bool, ReadOnlySpan\<IAction\>) | Last used Action. WARNING: Do Not make this method the main of your rotation. | beschrieben |
| IsLastAction(ReadOnlySpan\<ActionID\>) | Last used Action. WARNING: Do Not make this method the main of your rotation. | beschrieben |
| IsLastBoss | = DataCenter.NoFightFollowsInThisDuty && HostileTarget is { } target && target.IsBossFromIcon() | abgeleitet |
| IsLastChanceBeforeStatusEnds(IBaseAction, StatusID\[\]) | True in the last decision in which action still goes off inside the window of statusIDs. | beschrieben |
| IsLastComboAction(bool, ReadOnlySpan\<IAction\>) | Last used Combo Action. WARNING: Do Not make this method the main of your rotation. | beschrieben |
| IsLastComboAction(ReadOnlySpan\<ActionID\>) | Last used Combo Action. WARNING: Do Not make this method the main of your rotation. | beschrieben |
| IsLastGCD(bool, ReadOnlySpan\<IAction\>) | Last used GCD. WARNING: Do Not make this method the main of your rotation. | beschrieben |
| IsLastGCD(ReadOnlySpan\<ActionID\>) | Last used GCD. WARNING: Do Not make this method the main of your rotation. | beschrieben |
| IsLongerThan(float) | Whether the hostiles in combat last longer than time: the time until the last of them falls ( DataCenter.PackTimeToKill, concept 03, "Das Ende der Gruppe", A591). True while no fall is measured yet. Is Longer. | beschrieben |
| IsMagicalDamageIncoming | = DataCenter.IsMagicalDamageIncoming() | abgeleitet |
| IsManual | Is RSR in manual mode. | beschrieben |
| IsMoving | Check the player is moving, such as running, walking or jumping. | beschrieben |
| IsNoActionCombo() | = IActionHelper.IsNoActionCombo() | abgeleitet |
| IsPhysicalDamageIncoming | = DataCenter.IsPhysicalDamageIncoming() | abgeleitet |
| IsProvokeCandidate(ulong) | Returns whether the object with this id is among the enemies a tank should provoke now. | beschrieben |
| IsTimeToKillMeasured(IBattleChara?) | Whether a time to kill of target is measured: its health falls on balance, by the corrected forecast the rules read. | beschrieben |
| IsWithinFirst15SecondsOfEvenMinute() | Determines if the current combat time is within the first 15 seconds of an even minute. | beschrieben |
| Job | = \_job ??= GetType().GetCustomAttribute\<JobsAttribute\>()?.Jobs\[0\] ?? Job.ADV | abgeleitet |
| KeepPlacedAreaOffIdleEnemies(out IAction?) | An ability that keeps an area the player has placed - one that bursts on every enemy in reach later - from reaching an enemy not fighting yet, ahead of the emergency abilities: a pack pulled onto the party costs more than any of them gains … | beschrieben |
| KeepsPartyHelpForRaidwide(IBaseAction) | Whether what helps every member at a raidwide and only the one struck at a tankbuster stays back in the single defence for the raidwide BossModReborn announces, for every role: a debuff that lowers what the enemy deals - Reprisal, Feint … | beschrieben |
| Language | Client Language. | beschrieben |
| LastNextGCDChange | The DateTime when the last NextGCD action change occurred. DateTime.MinValue if never changed. | beschrieben |
| LastNextGCDId | The AdjustedID of the last NextGCD action when it changed (0 if none). | beschrieben |
| LastPullTime | Seconds the last combat in this territory lasted; 0 when the last combat was elsewhere or there was none (A779). A pull that wiped early tells a rotation that the opener of the next one may wipe early too. | beschrieben |
| LastResortOnFigure(IBaseAction, out IAction?) | The last resort on the figure only healing defeats that misses most, while the healing the figures receive does not finish them before the end of their cast (concept 07, "Heilziele außerhalb der Gruppe", A1640). | beschrieben |
| LastWeaponskillBefore(IBattleChara, float) | Whether the weaponskill chosen now is the last whose effect still finds target alive lands seconds after it goes off: by its time to kill, corrected by how wrong the forecast has been lately, it outlives that after the next weaponskill … | **verlässlich** |
| LastWeaponskillOnTarget | Whether the weaponskill chosen now is the last one that lands on the hostile target RSR attacks: the one after it could begin only once the target has died - by its time to kill, corrected by how wrong the forecast has been lately, and … | beschrieben |
| LaterWeaveWithin(float) | The next weave opens after the coming GCD: its cast, where it has one, then the measured spacing of two presses, and that spacing once more for an ability that goes ahead of the defence there. | beschrieben |
| LateWeaveWindow | The threshold (in seconds) that defines the start of a late weave window. | beschrieben |
| LeapDistance(IBaseAction) | How far a leap chosen in the GCD slot on the command carries the player. One onto the ground is measured to its spot: with nobody in the cone its target is the player himself (concept 03, "Bewegung zu einem Ort am Boden", A1564). | beschrieben |
| Leaps(IBaseAction) | Whether action would carry the player: how far a leap may go is the rotation's own setting, which the fallback does not ask. At the target a leap moves nobody and is only damage. | beschrieben |
| LeavesRaiseItsTime(IBaseAction) | Whether ability, spent for a raise that follows, leaves the raise its time (concept 11, "Thin Air vor der Wiederbelebung, wo es ihr keine Zeit nimmt", A1617): Swiftcast is out already or not wanted, or both still go before the GCD. | beschrieben |
| LimitBreak1 | = null | abgeleitet |
| LimitBreak2 | = null | abgeleitet |
| LimitBreak3 | = null | abgeleitet |
| LimitBreakLevel | The level of the LB. | beschrieben |
| LimitBreakPvP | = null | abgeleitet |
| LimitBreakWhenAlone(out IAction?) | Offers the job's Limit Break at full gauge (or the last fight's full bars) with no other player in the party: damage dealers without an announced hit or critical HP, tanks against one, a big pull or with no healer left, healers with … | beschrieben |
| LiveComboTime | How long is remaining on the Combo Timer. WARNING: Do not make this method the main logic of your rotation. | **verlässlich** |
| LoadActionSetting(ref IBaseAction) | Marks a new action as friendly or hostile from its target data and tooltip. | beschrieben |
| LockBound(int) | = LockBounds\[Math.Clamp(level, 1, LockBounds.Length) - 1\] | abgeleitet |
| LogErrorOnce(string) | Writes the message to the error log unless it is the same as the last one written. | beschrieben |
| LongestRange(ActionID\[\]) | Returns the longest cast range in yalms among these actions from the game's sheet; 0 when none is found. | beschrieben |
| LowestHealthPartyMember | Returns the living party member with the lowest health share, the player included; the player wins a tie. Null when the player is missing or nobody lives. | beschrieben |
| LucidRefillsFrom(uint) | The MP from which one Lucid Dreaming fills the bar again, never above the player's line for it: over it MP are to spare for what heals and raises do not need (concept 18, "Wiederbelebung, Verbrauchsgüter, MP", A1482). | **verlässlich** |
| MayHardCastRaise | Whether "Hard-cast raise" lets a raise go without Swiftcast now. | beschrieben |
| MeasureLimitBreakDuration() | A tank's Limit Break puts a status of its own name on him; the first time it is seen from him after the use, its time left is the duration. Not seen within the window: the use did not go out. | beschrieben |
| MeasureLimitBreakLock(LimitBreakController\*) | Once the bar has fallen after RSR chose a Limit Break, the first animation lock after its cast is its lock. | beschrieben |
| Medicines | = Consumables.Medicines | abgeleitet |
| MedicineType | Gets the type of medicine. | beschrieben |
| MeleeWorthWaitingFor(IBaseAction, IBaseAction, IBaseAction?) | Whether a melee job's ranged attack should wait because the player is closing on his target: reaching the range of the combo starter in t seconds, waiting pays while t \< GCD \* (1 - ranged potency / starter potency) - the whole sequence … | beschrieben |
| MergedStatus | The merged status, which contains AutoState and CommandStatus. | beschrieben |
| MitigationDeadline(TankbusterForecast.Cast) | Seconds from now until the last moment a mitigation pressed for cast still reaches the server before the snapshot at the end of the cast: the cast's rest less the measured round trip of a press (concept 09, "Spielerweite Sperre und Frist" … | beschrieben |
| MitigationDebuffDuration | The duration of Reprisal's debuff at the player's synced level, from the game - the figure Addle and Feint share with it today ( MitigationDebuffDurationOf). | beschrieben |
| MitigationDebuffDurationOf(StatusID\[\]) | The duration at the player's synced level of the enemy mitigation debuff the given statuses belong to: the action that lays them ( DefensiveValues.MitigatingStatusesByActionId) and its duration from the game ( DefensiveValues.DurationOf). | beschrieben |
| MitigationSparesNothing() | Whether a mitigation on the tank would spare nothing now: Hallowed Ground or Superbolide keeps every hit off him, or Holmgang, Walking Dead or Undead Rebirth keeps him above zero while he stands at the line his invulnerability goes at. | beschrieben |
| MobsTime | How long each mob has been in combat. | beschrieben |
| ModifyAddlePvE(ref ActionSetting) | Settings of the action AddlePvE: sets TargetStatusProvide, StatusFromSelf. | abgeleitet |
| ModifyBloodbathPvE(ref ActionSetting) | Settings of the action BloodbathPvE: sets ActionCheck. | abgeleitet |
| ModifyBloodbathPvP(ref ActionSetting) | Settings of the action BloodbathPvP: sets ActionCheck, StatusNeed. | abgeleitet |
| ModifyBraveryPvP(ref ActionSetting) | Settings of the action BraveryPvP: sets StatusNeed, TargetStatusProvide, StatusFromSelf, IsFriendly. | abgeleitet |
| ModifyCometPvP(ref ActionSetting) | Settings of the action CometPvP: sets StatusNeed, IsFriendly, CreateConfig. | abgeleitet |
| ModifyDervishPvP(ref ActionSetting) | Settings of the action DervishPvP: sets StatusNeed, StatusProvide, CreateConfig. | abgeleitet |
| ModifyDiabrosisPvP(ref ActionSetting) | Settings of the action DiabrosisPvP: sets StatusNeed, CreateConfig. | abgeleitet |
| ModifyEagleEyeShotPvP(ref ActionSetting) | Settings of the action EagleEyeShotPvP: sets StatusNeed, IgnoreGuard. | abgeleitet |
| ModifyEsunaPvE(ref ActionSetting) | Settings of the action EsunaPvE: sets TargetType. | abgeleitet |
| ModifyFeintPvE(ref ActionSetting) | Settings of the action FeintPvE: sets StatusFromSelf, TargetStatusProvide. | abgeleitet |
| ModifyFullSwingPvP(ref ActionSetting) | Settings of the action FullSwingPvP: sets StatusNeed, CanTarget, IgnoreGuard. | abgeleitet |
| ModifyGuardPvP(ref ActionSetting) | Settings of the action GuardPvP: sets ActionCheck, IsFriendly, TargetType. | abgeleitet |
| ModifyHaelanPvP(ref ActionSetting) | Settings of the action HaelanPvP: sets StatusNeed, CanTarget. | abgeleitet |
| ModifyIsleSprintPvE(ref ActionSetting) | Settings of the action IsleSprintPvE: sets StatusProvide. | abgeleitet |
| ModifyLegSweepPvE(ref ActionSetting) | A boss, an enemy worn out by stuns and a cast that ends before the stun holds are not stopped by Leg Sweep, in the interrupt as in the stop below; its recast would be missing for the next caster (concept 08, "Entscheidung", A1667, A1686). | beschrieben |
| ModifyLowBlowPvE(ref ActionSetting) | Settings of the action LowBlowPvE: sets CanTarget. | abgeleitet |
| ModifyLucidDreamingPvE(ref ActionSetting) | Settings of the action LucidDreamingPvE: sets ActionCheck. | abgeleitet |
| ModifyPelotonPvE(ref ActionSetting) | Settings of the action PelotonPvE: sets ActionCheck. | abgeleitet |
| ModifyPhantomDartPvP(ref ActionSetting) | Settings of the action PhantomDartPvP: sets StatusNeed. | abgeleitet |
| ModifyPurifyPvP(ref ActionSetting) | Settings of the action PurifyPvP: sets ActionCheck, IsFriendly, TargetType, IgnoresBadStatus. | abgeleitet |
| ModifyRampagePvP(ref ActionSetting) | Settings of the action RampagePvP: sets StatusNeed, CreateConfig. | abgeleitet |
| ModifyRampartPvE(ref ActionSetting) | Settings of the action RampartPvE: sets StatusProvide, TargetType. | abgeleitet |
| ModifyRampartPvP(ref ActionSetting) | Settings of the action RampartPvP: sets StatusNeed, ActionCheck. | abgeleitet |
| ModifyRecuperatePvP(ref ActionSetting) | Settings of the action RecuperatePvP: sets ActionCheck, IsFriendly, TargetType. | abgeleitet |
| ModifyReprisalPvE(ref ActionSetting) | Settings of the action ReprisalPvE: sets StatusFromSelf, TargetStatusProvide. | abgeleitet |
| ModifyRustPvP(ref ActionSetting) | Settings of the action RustPvP: sets StatusNeed, CreateConfig. | abgeleitet |
| ModifySecondWindPvE(ref ActionSetting) | Settings of the action SecondWindPvE: sets ActionCheck. | abgeleitet |
| ModifyShirkPvE(ref ActionSetting) | Settings of the action ShirkPvE: sets TargetType. | abgeleitet |
| ModifySmitePvP(ref ActionSetting) | Settings of the action SmitePvP: sets StatusNeed, IsFriendly, TargetType, IgnoreGuard. | abgeleitet |
| ModifySprintPvE(ref ActionSetting) | Settings of the action SprintPvE: sets StatusProvide. | abgeleitet |
| ModifySprintPvP(ref ActionSetting) | Settings of the action SprintPvP: sets StatusProvide, IsFriendly. | abgeleitet |
| ModifyStandardissueElixirPvP(ref ActionSetting) | Settings of the action StandardissueElixirPvP: sets ActionCheck, IsFriendly, TargetType. | abgeleitet |
| ModifyStoneskinIiPvP(ref ActionSetting) | Settings of the action StoneskinIiPvP: sets StatusNeed, ActionCheck, CreateConfig. | abgeleitet |
| ModifySwiftcastPvE(ref ActionSetting) | Settings of the action SwiftcastPvE: sets StatusProvide. | abgeleitet |
| ModifySwiftPvP(ref ActionSetting) | Settings of the action SwiftPvP: sets StatusNeed, ActionCheck. | abgeleitet |
| ModifyTrueNorthPvE(ref ActionSetting) | Settings of the action TrueNorthPvE: sets StatusProvide, ActionCheck. | abgeleitet |
| MoveBackAbility(IAction, out IAction?) | The ability that makes the character move back. True if the ability can be used; otherwise, false. | beschrieben |
| MoveForwardAbility(IAction, out IAction?) | The ability that makes the character move forward. True if the ability can be used; otherwise, false. | beschrieben |
| MoveForwardGCD(out IAction?) | Attempts to use the Move Forward GCD action. True if the action can be used; otherwise, false. | beschrieben |
| MovingTime | How long the player has been moving. WARNING: Do Not make this method the main of your rotation. | beschrieben |
| MpPotions | = Consumables.MpPotions | abgeleitet |
| MultiHitAhead(bool, bool) | Whether a tool limited to multihit party stacks may go now: a multihit stack marker, or - each under its own switch - a learned series still hitting ( HitSeriesHitsLeft) whose damage still to come would take the party under the area … | beschrieben |
| MyInterruptAbility(JobRole, IAction, out IAction?) | Asks in this order: InterruptAbility(), InterjectPvE, LegSweepPvE, HeadGrazePvE. | abgeleitet |
| MyInterruptGCD(out IAction?) | Attempts to use the Interrupt GCD action. True if the action can be used; otherwise, false. | beschrieben |
| Name | As ITexture.Name: Gets the name of the texture.  | abgeleitet |
| Names(IBaseAction\[\]) | Joins the names of the actions with a plus sign for the trace; "nothing left" when there are none. | beschrieben |
| NeedHotAgainstDot(float, float) | The decision over what DotOnParty sees coming: whom it takes below his single-heal threshold from above it - with the exclusions and the protected threshold of the single-heal decision; one already below is the heal thresholds' case, and … | beschrieben |
| NeedsHelpHimself(IBaseAction, IBaseAction, bool) | Whether a tank needs for himself what help on another member would take - the same button, recast group or gauge (concept 09, "Die Triage: wer verzichtet, wenn beide es brauchen"): he is about to die, a pull is on him, or a tankbuster on … | beschrieben |
| NextAbilityToNextGCD | Time from next ability to next GCD | beschrieben |
| NextAction | = ActionUpdater.NextAction | abgeleitet |
| NextBarComesTooLate(LimitBreakController\*, int, out string) | In the last fight of the duty the enemies fall before the next bar is full: what is full now goes, or it is lost with the fight. | beschrieben |
| NextGCDAction | = ActionUpdater.NextGCDAction | abgeleitet |
| NoRoomForAreaCombo | Whether another GCD in between would cost the job something it cannot use later: a running cartridge chain, or a stack of a buff that ends before its last use. | beschrieben |
| NoteLimitBreakFill(LimitBreakController\*) | Follows how fast the limit break gauge fills in this fight, by its first and latest rise. Starts over outside combat, when the number of bars changes or when the gauge drops. | beschrieben |
| NoteLimitBreakReported() | The Limit Break LimitBreakWhenAlone chose is the action reported: one trace line per use, and the lock and a tank's duration are measured from here. | beschrieben |
| NoteVictory() | The duty is completed: the fight running, or the one that just ended, was won. A wipe says nothing about how long the next victory takes (concept 03, "Opener oder später, alle Jobs"). | beschrieben |
| NotInCombatDelay | Is out of combat. | beschrieben |
| NumberOfAllHostilesInMaxRange | How many hostile targets in max range (25 yalms) regardless of job. This is all can attack. | beschrieben |
| NumberOfAllHostilesInRange | How many hostile targets in range? 25 for ranged jobs and healer, 3 for melee and tank. This is all can attack. | beschrieben |
| NumberOfHostilesInMaxRange | How many hostile targets in max range (25 yalms) regardless of job | beschrieben |
| NumberOfHostilesInRange | How many hostile targets in range? 25 for ranged jobs and healer, 3 for melee and tank. | beschrieben |
| NumberOfHostilesInRangeOf(float) | Returns the number of hostile targets within the specified range from the player. The number of hostile targets within the given range. | beschrieben |
| OnFrameUpdate() | Does nothing. | abgeleitet |
| OnlyLowersWhatEnemiesDeal(IBaseAction) | Reprisal, Feint, Addle, Dismantle: a debuff on the enemy and nothing on the bearer. | beschrieben |
| OnMembers(IBaseAction) | Returns a version of this action that is aimed at party members instead of enemies. It is created once per action and reused. | beschrieben |
| OnTerritoryChanged() | Handles actions when the territory changes. | beschrieben |
| OtherPlayerInParty(IBattleChara) | Returns whether the party holds a real player other than this one; NPC companions do not count. | beschrieben |
| OwnEffectStatusesOf(uint) | The beneficial statuses bearing the action's own name, read once from the English sheets. | beschrieben |
| OwnGcdOrFallback(IAction?) | Returns the rotation's own GCD and notes it as one the rotation uses; without one it returns the fallback GCD, which may be null. An action the player queued is passed on without being noted. | beschrieben |
| OwnHealGcdGoes() | Whether the heal path of this GCD would cast a heal, asked of the rotation and the duty's phantom job under the same conditions as the path itself. | beschrieben |
| PackSlowed() | Whether the pack in reach is slowed - at least two enemies and at least half of them. | beschrieben |
| PartyBuffDuration | Gets the duration (remaining time in seconds) of the status effect (buff or debuff) that will expire last among all active ones. | beschrieben |
| PartyComposition | Gets the party's class/job composition as a read-only list. | beschrieben |
| PartyMembers | Party member. | beschrieben |
| PartyMembersAverHP | Average HP in party members. | beschrieben |
| PartyMembersForecastAverHP(bool) | PartyMembersAverHP carried forward to the moment a heal begun now would land, each member at the health he is heading for - what a healing threshold on the party's average reads, as "Heal ahead of incoming damage" states for every healing … | beschrieben |
| PartyMembersHP | party members HP. | beschrieben |
| PartyMembersMinHP | Min HP in party members. | beschrieben |
| PartyTank | The party's living tank, the one in stance where there are two; null if there is none. | beschrieben |
| PauseEndIn | Seconds until the running pause ends, where BossModReborn's timeline names it; null where nobody knows. | beschrieben |
| PendingStands(uint, bool, TankbusterForecast.Cast, bool) | Whether an own action whose status has not shown yet stands at the hit (concept 09, "Wann eine eigene Abwehr als stehend zählt"): gone out inside its window for this cast - from the plan, another path or by hand, as the forecast noted at … | beschrieben |
| Pick(List\<PlanCandidate\>, int) | Returns the actions of the chosen bundle; each bit of the mask stands for one candidate. | beschrieben |
| PlanCandidates(TankbusterForecast.Cast, float, out List\<PlanCandidate\>, out List\<PlanCandidate\>) | The own mitigations that can still act on the hit: learned, enabled, usable by their own checks (resources included), off cooldown by one GCD before the hit, lasting more than two GCD (their window has to open before the last GCD), rated … | beschrieben |
| PlanCoversEveryHit(TankbusterPlan) | Whether the plan's tankbuster is the only one known to be coming at the player: no other cast at him, measured or not, and no BossModReborn tankbuster predicted before it. | **verlässlich** |
| Player | This is the player. | beschrieben |
| PlayerRegenerates() | Whether a Rehabilitation runs on the player - the regeneration of a content potion, any of the status rows of that name, read from the English sheet so the client language does not matter (A613). | beschrieben |
| Presses(IBaseAction, bool) | Whether RSR presses action at all: learned, switched on, and where it belongs to the burst, the burst on. What only prepares it, or keeps clear of it, asks this (concept 14, "Alle Jobs: warten auf eine Aktion, die RSR nicht drückt", A1540). | beschrieben |
| PressForTankbuster(IBaseAction, TankbusterPlan, float, string, out IAction?, bool, bool) | Asks in this order: action. | abgeleitet |
| PressSlots(float, float) | How many presses fit before the deadline: the first once what holds them back now ends, each next one after the spacing a press keeps (measured). Before the first measurement the plan does not count them (int.MaxValue). | beschrieben |
| ProcessFrame() | Runs the rotation's per-frame update and that of the active duty rotation, without tracing. Does nothing while the rotation is disabled; an exception is logged once. | beschrieben |
| ProtectiveAbility(IAction, out IAction?) | Protection and healing the rotation decides by a condition of its own, without the heal or defence flag: the player's health under the action's threshold, a raidwide announced on him, a running series of hits on the party. | beschrieben |
| ProvokeAbility(IAction, out IAction?) | Determines if a provoke ability can be used. True if the provoke ability can be used; otherwise, false. | beschrieben |
| ProvokeGCD(out IAction?) | Picks a GCD that pulls enemies to the player while provoking is due; returns false here, for a job's rotation to override. | beschrieben |
| PruneStaleTankbusterPlan() | Drops a plan whose cast's source is no longer the figure of its slot (A827), at the start of each pass. | beschrieben |
| PullDash(float, IBaseAction, IBaseAction, out IAction?) | The dash of PullGapCloser without its setting, for a rotation whose own opener option asks for it (concept 02, "Ansturm der Tanks im Kampf", A1295). | beschrieben |
| PullDefenseOnly | Whether the single-target defence stands open by the tank's pull rule alone: no tankbuster or listed cast aimed at a tank, no BossModReborn tankbuster, and no command of the player's. | beschrieben |
| PullGapCloser(float, IBaseAction, IBaseAction, out IAction?) | The melee's dash at the end of a countdown: in its last PullDashLead seconds, when the target - an enemy - stands beyond the range of reach, the job's opening weaponskill. | beschrieben |
| PullPreparation(IAction?) | Concept 03, "Den Kampf eröffnen", pull without a countdown (A924): out of combat, without a countdown, and with a GCD chosen against an enemy - the pull is due -, the rotation's own countdown path is asked as if the countdown ended now … | beschrieben |
| PurifyForCommandedMove(out IAction?) | Purify for the move the player asked for and Bind bars: a move command, or an action of his own waiting in the queue (concept 25, "PvP: Gemeinsame Aktionen", \*Purify\*, A1345). Not where Bind ends before Purify lets another action go. | beschrieben |
| PvPCommandedMove(bool, bool, out IAction?) | The move a "Move Forward" or "Move Back" command asks for in PvP, for every job that has one (concept 25, "PvP: Bewegung", \*Bewegungsbefehle\*, A1349). | beschrieben |
| PvPGuardOrShield(out IAction?) | The player's protection at "Use Guard below this HP", by his health forecast to the landing of an action begun now, as for the heal targets (concept 25, "PvP: Gemeinsame Aktionen", A756). | beschrieben |
| PvPLimitBreak(out IAction?) | The job's own Limit Break in PvP, once the game allows it (a full gauge), with the condition of its kind (concept 25, "PvP: Limit Break", A756). | beschrieben |
| PvPLimitBreakFor(out IAction?) | Asks in this order: limitBreak, SouthernCross(), limitBreak, OnMembers(limitBreak), limitBreak. | abgeleitet |
| PvPMoves | The PvP actions of the job that move the player, read once: their type is set with the action (concept 25, "PvP: Bewegung"). | beschrieben |
| PvPMpLeavesPurify(uint, IBattleChara?) | Whether spending MP on actionId for target leaves enough for one Purify: in PvP Recuperate, Purify and Haelan draw on the same MP, and a heal spent to the last MP leaves a stun that nothing lifts (concept 25, "PvP: Wechselwirkungen und … | beschrieben |
| PvPShieldLimitBreak(out IAction?) | The job's shielding Limit Break (concept 25, "PvP: Wechselwirkungen und Synergien", A757): Phalanx (10 s impervious, the party 33 % less damage), Mesotes (damage from outside its zone negated) and Sky High (4 s out of reach, then a 24,000 … | beschrieben |
| RaidwideAfterEffectBeforeRecast(IBaseAction, float) | Whether a party tool used now would miss the raidwide BossModReborn announces: the raidwide lands after the tool's effect has run out and before the tool is ready again. Detection only; the consumer decides. | beschrieben |
| Raise | = null | abgeleitet |
| RaiseAction | The job's raise, for the MP it keeps back ( ActionBasicInfo.LeavesMpForRaise, A469). | beschrieben |
| RaiseFollows | Whether a raise follows within a GCD, with a member to raise: Swiftcast runs and goes to it, Swiftcast is ready for it, or it may be cast without, standing (concept 01, WHM, A1603). For what is spent ahead of the raise, as Thin Air. | beschrieben |
| RaiseGCD(out IAction?) | Offers the raise GCD of a rotation, for a rotation to override; the base offers none and returns false. True when one can be used. | beschrieben |
| RaiseGoes | Whether a raise with a cast time waits that Swiftcast would send out with the next GCD ( RaiseThatGoes). | beschrieben |
| RaiseMPMinimum | = Service.Config.LessMPNoRaise | abgeleitet |
| RaiseSpell(out IAction?, bool) | Asks in this order: RaiseGCD(), SwiftcastBeforeGcd(). | abgeleitet |
| RaiseThatGoes() | The raise that would go out now if Swiftcast ran, the content's or the rotation's, whichever the dispatch asks first; null when none would. | beschrieben |
| RaiseYieldsTo(IAction) | Whether the raise lets nextGCD go first: a heal that saves a life, unless "raise first" or the player's own raise command keeps the raise ahead (concept 11, A1368). Swiftcast waits for it, and so does what the next spell would spend. | beschrieben |
| RampartPvPPays() | Rampart takes half of what lands within its duration and is back after four of them: it goes when the measured course of the player's HP brings him within that time where the protecting Limit Breaks go too, or he stands in the critical … | beschrieben |
| RampartTakesPredictedTankbuster(IBaseAction, StatusID) | Whether Rampart goes out for a predicted tankbuster: only when the job's big mitigation does not take it - one of the two per tankbuster, plus the short ones (The Balance, "one of Rampart or your 40% cooldown, plus your short cooldown"). | beschrieben |
| ReachedCriticalMember(IBaseAction) | The member in the critical class this heal reaches, as its target or among those an area heal covers. | beschrieben |
| ReachOf(uint) | Returns an action's cast range in yalms from the game's sheet; 0 when the row is missing. | beschrieben |
| Record(string, string, bool, string) | One entry per scope and rule: several jobs ask the same rule for area and single-target defense in one frame, and the two can answer differently. | beschrieben |
| RecordActions | The actions that were used by player successfully. The first one is the latest successfully used one. WARNING: Do Not make this method the main of your rotation. | beschrieben |
| RecuperatePvPAllowed() | Whether Recuperate may go now (concept 25, "PvP: Gemeinsame Aktionen", A756): at least its healing is missing - read from the client's effect text ("Cure Potency: 16,000"; one potency is one HP in PvP), where upstream had 15,000 from … | beschrieben |
| RefusalLeft(TankbusterForecast.Cast, uint, float) | Seconds until a refusal of the action for this cast runs out; zero when none runs. | beschrieben |
| Refused(TankbusterForecast.Cast, uint, float) | = RefusalLeft(cast, actionId, gcd) \> 0f | abgeleitet |
| ResetTinctureHoldOnNewPull() | Forgets which reason for a missing tincture was last written to the trace, when a new pull has begun. | beschrieben |
| Role | = \_role ??= Svc.Data.GetExcelSheet\<ClassJob\>()!.GetRow((uint)Job)!.GetJobRole() | abgeleitet |
| RunningSwiftGoesToRaise | Whether a raise takes the Swiftcast or Dualcast already running. | beschrieben |
| RunningSwiftHeldForRaise(bool) | The GCD heal of a raiser who is no healer waits while the running Swiftcast or Dualcast goes to a raise that would be chosen now (concept 11, "Zustand von Spontaneität", A1279); the healers carry their own lock with their own option. | beschrieben |
| RunningSwiftKeptForRaise | Whether a running Swiftcast is kept for a raise that would go now, so no heal, defence or damage GCD spends it - only while the raise takes it; otherwise the next spell spends it, and it does not run out unused (A504). | beschrieben |
| SavedForNothing(IBaseAction) | Whether a gauge saved for window is lost with the boss: no fight follows this one and the window comes back only after the boss dies. | beschrieben |
| SavesALife(IAction?) | Concept 03, "Zielkreis von Hand: RSR drückt nicht dazwischen" (A1204): whether action saves a life and so goes past a circle the player is placing - the emergency heal ability, the invulnerability or tankbuster means in LifeSavingAhead, or … | beschrieben |
| SecondsSinceLastNextGCDChange | Seconds elapsed since the last NextGCD change. Returns a large value if never changed. | beschrieben |
| SetPlan(TankbusterPlan) | Makes this the current tankbuster plan and writes it to the trace. | beschrieben |
| ShorterStated(float, IBaseAction?) | The shorter of shortest and the duration level's effect text states; 0 counts as none. | **verlässlich** |
| ShouldDelayCommandAction(IBaseAction) | = false | abgeleitet |
| ShouldSkipAction() | = DataCenter.CommandStatus.HasFlag(AutoStatus.Raise) && Role is JobRole.Healer && (HasSwift \|\| IsLastAction(ActionID.SwiftcastPvE)) | abgeleitet |
| ShouldSustainMitigationDebuff(StatusID\[\]) | Whether an enemy mitigation debuff (Addle/Feint/Reprisal) is due for a proactive refresh: either BMR predicts damage landing after the debuff would have expired, or enough hostiles are in range to keep it up without a prediction to time it … | beschrieben |
| ShowsAnotherOwnAction(IBaseAction) | Whether the button of action shows another action this rotation has of its own. | beschrieben |
| ShowStatus | Gets a value indicating whether to show the status to the users. | beschrieben |
| SingleDefenseDanger(out string) | Whether a single-target defense must not wait: the player or a tank stands in the critical class, or the tankbuster aimed at a tank, as measured, would put him there. | beschrieben |
| SingleDefenseStretched(IBaseAction, string, IBaseAction\[\]) | AreaDefenseStretched for single-target defense, asked once defense has chosen its target: it waits while that target carries the effect of one of triggers laid by the player, which carries the next hit on him. | beschrieben |
| SingleDefenseStretched(string, IBaseAction\[\]) | The stretch of single-target defense asked before any target is chosen: it holds while a trigger is in effect at all, also for a member who does not carry it. True while the stretch holds. | beschrieben |
| SingleOrAreaHealGcd(out IAction?) | Concept 07, "Die Fläche statt der Einzelheilung, wo sie mehr heilt" (A1481): the heal GCD where only the single-target threshold calls for one. | beschrieben |
| SleepArea(IBattleChara, float, out int, out int) | What a sleep with an area on this centre does: how many awake attackers in it, the centre included, fall asleep and stay so, and how many sleepers in it it would shorten. | beschrieben |
| SleepFurtherAttacker(out IAction?) | Concept 23, "Tiefe Gewölbe: Gegnerkontrolle" (A834, A836): in a deep dungeon, a healer or caster whose party two or more awake enemies attack puts one that is not fought (the player's target, a party tank's) to sleep - not one about to … | beschrieben |
| SleepOn(IBattleChara, IBaseAction, out IAction?) | The sleep on this one enemy, aimed past the lists of targets: a sleeper is not in them and counts as untouchable there, which holds for damage, not for a sleep (concept 23, "Tiefe Gewölbe: Gegnerkontrolle", A837). | beschrieben |
| SleepTryAllowed(out string) | Whether a sleep that is only a try - on a lock taken over from an earlier game version (concept 13, rule 6) or on a cast no sleep is proven to stop (concept 08, A1666) - may take this GCD: for a healer no heal spell is due and nobody … | beschrieben |
| SlowableHostilesInRange() | The hostiles in reach that Arm's Length's Slow is for: not bosses. | beschrieben |
| SlowDelayIncrease | How much longer a slowed enemy takes between attacks. | beschrieben |
| SouthernCross(IBaseAction, out IAction?) | Southern Cross heals members and strikes enemies alike, twice as much at its centre. | beschrieben |
| SpeedAbility(IAction, out IAction?) | The ability that speeds up the character. True if the ability can be used; otherwise, false. | beschrieben |
| StacksRunOut(byte, StatusID) | Whether a GCD in between leaves stacks of status too little time. | beschrieben |
| StaggeredBigMitigation(IBaseAction, IBaseAction, out IAction?) | The tank's big mitigation - upgraded once learned, else big - and Rampart outside an announced hit, the part every tank rotation carried as its own copy. | beschrieben |
| StandingFallRisk() | What leaves the tank dead or near it after a hit under the invulnerability that stands on him: Living Dead, or Holmgang, with nothing to fill him up after the fall ( FallRisk). | beschrieben |
| StandsAtImpact(IBaseAction, IBattleChara, TankbusterForecast.Cast) | Whether the action's effect already stands over the horizon - on the player or, for a debuff, on the caster or the enemy a casting helper belongs to -, from whoever put it there; read from the status list itself (no predicted status). | beschrieben |
| StatedSlow(ActionID) | Returns the slow an action's tooltip states as a share (0..1); 0 when the text cannot be read. | beschrieben |
| StateEnabled | = DataCenter.State | abgeleitet |
| StatusList() | Populates the Buffs list with the raid buffs and debuffs of every job in the party, or of the player's job when solo. The list is rebuilt at most once per frame. | beschrieben |
| StatusRefreshGcdCountOf(StatusID\[\]) | The horizon the action laying these statuses names in its own setting, "Number of GCDs before the DOT/Status effect is reapplied" - the test CanUse makes when its status check is not skipped. | beschrieben |
| StaysAsleep(IBattleChara) | Whether a sleep on this attacker, awake or renewed, holds: not fought (the next attack wakes it), not about to die, no damage over time (its next tick wakes it), not hit by the party within the last GCD and not woken early this fight (G7) … | beschrieben |
| StoneskinPvPPays() | Stoneskin II costs a GCD and shields whoever stands near: it goes while an enemy has one of them as his target (concept 25, "PvP: Wechselwirkungen und Synergien", A1498). | beschrieben |
| StopEnemyCast(out IAction?) | Stops the cast of an enemy that is not a boss - an area attack reaching the party, any cast the game marks interruptible, a cast on one target a sleep has stopped before, or a cast seen to lay a harmful status on a member or to strengthen … | beschrieben |
| StopEnemyCastByJob(IBattleChara, float, float, out IAction?) | The job's own way to stop enemy's cast, tried before a sleep: a stun that reaches it in time (concept 08, "Ein gegnerisches Wirken stoppen"). | beschrieben |
| StopEnemyCastByStun(out IAction?) | Concept 08, "Entscheidung", Nahkämpfer (A996): the melee's Leg Sweep on a non-boss enemy's cast worth stopping (SleepInterruptWatch.IsCastWorthStopping) that the interrupt does not take - one the game does not mark interruptible, or any … | beschrieben |
| StopLag() | The time from the end of an own cast to its effect, as last measured for a sleep - before the first, the measured round trip of a press. Read by every stop of an enemy's cast (concept 08, "Entscheidung"). | beschrieben |
| StopMovingElapsedLess(float) | WARNING: Do Not make this method the main of your rotation. | beschrieben |
| StopMovingElapsedLessGCD(int) | WARNING: Do Not make this method the main of your rotation. | beschrieben |
| StopMovingTime | How long the player has been standing still. WARNING: Do Not make this method the main of your rotation. | beschrieben |
| Strikes(IBaseAction?, IBattleChara) | Returns whether this action would hit the enemy, as its target or among its affected targets; false without an action. | beschrieben |
| SurveyHostileOutput(float, out int) | Counts the hostiles within radius and sums what output they still have. | beschrieben |
| SurveyHostiles\`1(float, ref T) | The walk the area surveys share (concept 24, A825): every hostile within radius of the player is counted and handed to tally. A struct tally keeps it free of closures and allocation. How many hostiles were inside the radius. | beschrieben |
| SurveyHostileStatus(float, StatusID\[\], out int) | Counts the hostiles within radius and how many of them carry any of statuses. | beschrieben |
| SurveyLandedStuns(float, out int) | How many hostiles inside radius stand stunned now, without the stuns still on their way that SurveyStuns(float, out bool, out bool) counts: those enemies still strike. How many hostiles were inside the radius. | beschrieben |
| SurveyStunnableAfter(float, StatusID\[\], float, float, out int) | As SurveyHostileStatus, counting only the enemies that carry the status until outlasts seconds from now and outlive it by the stuns they still take, fullStun seconds the first. | beschrieben |
| SurveyStuns(float, out bool, out bool) | Surveys the stun state of the hostiles an area action would actually hit. How many hostiles were inside the radius. Zero means neither flag says anything. | beschrieben |
| SurveyStuns(float, out int, out bool, out bool) | As SurveyStuns(float, out bool, out bool), and additionally reports how many of the hostiles inside the radius are stunned. | beschrieben |
| SwiftcastBeforeGcd(out IAction?) | Swiftcast for a waiting raise, named by the GCD path only once no ability fits before the GCD any more (concept 11, "Im späten Webfenster, nicht im ersten"): named earlier, it would be the next GCD for every ability that reads it, and go … | beschrieben |
| SwiftcastComingForRaise | Is the rotation still going to spend Swiftcast on the raise? | beschrieben |
| SwiftcastForDamage | Whether damage may take Swiftcast: where nothing is held for a raise, or where the player chose it explicitly. | beschrieben |
| SwiftcastKeptForRaise | Swiftcast is held for this job's raise: the raise and Swiftcast are learned at the current level, and the player raises with Swiftcast ("Raise with Swiftcast or Dualcast") and has someone to raise. | beschrieben |
| SwiftHelps() | Swift lifts no crowd control, it keeps the next one off for 4 s: it goes while an enemy has the player as his target and nothing else keeps crowd control off him; the player's own press goes at once (concept 25, "PvP: Jobs", A1495). | beschrieben |
| TankApproachingMobGroup(int, int) | Whether the party's tank is within gap-closer range of enough hostiles to be pulling them, used to time tank sustain across a dungeon wall-to-wall. | beschrieben |
| TankAreaDefenseStretched(IBaseAction\[\]) | The tanks' stage of the stretch: Reprisal and the job's party mitigation take turns over a run of area attacks instead of both falling on the first - The Balance stacks them for a big hit and spreads them over several, and the measured … | beschrieben |
| TankbusterCallsForPotion() | Whether a tankbuster on its way to the player calls for a potion above the potion's own threshold (concept 08, "HP-Trank im Notfall", A1664): one the tankbuster table measured only when it would leave the player in the critical class; one … | beschrieben |
| TankbusterOnMe | Whether a tankbuster is aimed at the player: a lock-on VFX or a cast from the learned list landing now, or one BMR predicts inside the mitigation window that reaches him (its mask; without one, for a tank, A220). | beschrieben |
| TankbusterOnMeWithin(float) | Whether a tankbuster on the player lands within seconds and can hurt him - the question for an own cooldown whose effect lasts that long: a lock-on VFX or a listed tankbuster cast on him, or one BossModReborn announces within that time. | beschrieben |
| TankbusterPlanAbility(out IAction?) | The plan carried out: each planned mitigation once the hit is no further away than its own duration less one GCD (drawn earlier it would run out first; the GCD is the time the hit needs to arrive), the invulnerability likewise. | beschrieben |
| TankbusterPlanActive | Whether a plan stands for a measured tankbuster cast at you (any state). | beschrieben |
| TankbusterPlanNeeds(IBaseAction?) | Whether the plan for the measured tankbuster coming at you cannot do without action: a member no other surviving bundle replaces, or own mitigation standing or on its way that the hit would not be survived without (concept 09, K1-K4). | beschrieben |
| TankGapCloserRangeYalms | The reach of the four tank gap closers (Intervene, Onslaught, Shadowstride, Trajectory), the longest of them from the action sheet - 20 yalms for each today (A340). | beschrieben |
| TankLimitBreakDuration(IBaseAction) | How long the status of a tank's Limit Break stands: measured on its first own use, else as its effect text states it, else the shortest any level of the job states (the job texts of level 3 are empty). | beschrieben |
| TankLimitBreakReason(IBattleChara, IBaseAction, float) | A tank's Limit Break lowers the damage of everyone within its range, the tank too, and has no cast: it answers the defence's own calls - an announced hit on the party, or one on him that his invulnerability does not cover - while its … | beschrieben |
| TankRangedPickUp(IBaseAction, out IAction?) | Concept 02, "Ein Gegner auf einem Nicht-Tank, während Herausforderung abklingt" (A1035): a tank's ranged attack on an enemy that attacks a member who is no tank, while Provoke does not come back within this GCD. | beschrieben |
| TankStance | = null | abgeleitet |
| TankSwapAbility(out IAction?) | Concept 09, "Tankwechsel nach einem Tankbuster": after a tankbuster that leaves the player in danger of dying to the next one, and with his invulnerability not available, Shirk goes to the tank TankSwapWatch names - the one that will then … | beschrieben |
| TankSwapBackAbility(out IAction?) | The other half of the swap: the enemy the swap handed to the co-tank is provoked back only after the co-tank has taken its next tankbuster, once the debuff and the critical state are over - and, while the co-tank carries no vulnerability … | beschrieben |
| Target | The player's target. WARNING: Do not use if there is more than one target, this is not the actions target, it is the players current hard target. Try to use IBaseAction.Target or HostileTarget instead after using this. | beschrieben |
| TerritoryContentType | Type of the content player is in. | beschrieben |
| TimeSinceLastAction | How much time has passed since the last action was used. WARNING: Do Not make this method the main of your rotation. | **verlässlich** |
| TimeSinceLastActionCapped | Returns the number of seconds since the last action was changed, capped at 10 seconds. | beschrieben |
| TinctureAllowedHere | Whether "Tincture usage" allows a tincture in this content. | beschrieben |
| TinctureBagsUnwritten() | Whether a reason about the bags (none held, switched off) can still be written in this pull. | beschrieben |
| TinctureDueIn() | Under "Hold HP and MP potions for the tincture" (A502, A1453): the seconds until the burst the tincture goes in, NaN when it would come at a time not known, null when none would come or the option is off. | beschrieben |
| Tinctures(float, float, float, float, float) | How many tinctures a fight of \<length\> seconds holds when the first goes at \<first\> and each next one at the first burst (every \<cadence\> seconds) after the recast. | beschrieben |
| TinctureSeconds() | The longest effect of the tinctures known (all last the same today); 0 before the item list is read - then every ask after another is a new burst, as with no tincture to cover them. | beschrieben |
| TinctureWaitsForLaterBurst(float, float) | Whether the tincture of the pull's first burst waits for a later burst (concept 03, A780, A781). | beschrieben |
| ToString() | = \_displayName ??= GetType().GetCustomAttribute\<RotationAttribute\>()?.Name ?? GetType().Name | abgeleitet |
| TraceAreaInstead(IAction, float, float) | One line per action within a GCD; the path asks every frame until the heal goes out. | beschrieben |
| TraceCriticalHealGcd(IAction?, string) | One line per heal and target within a GCD; the path asks every frame until the heal goes out. | **verlässlich** |
| TraceDowntimeHeal(IAction?, float) | The probe of the downtime heal (concept 07, "Die Füllheilung"): a line per heal with its target, the target's forecast health and the line, so an upload shows each one - the Praetorium case had to be read from ACT. | beschrieben |
| TraceEmergencyHeal(IBaseAction?, IBattleChara, IAction, string?) | One trace line per heal and target, or per member left without one, and GCD: the emergency heal reported ahead of the GCD, or a member in the critical class for whom no heal ability could go. | beschrieben |
| TraceFallAvoided(TankbusterForecast.Cast, string) | Writes to the trace, once per tankbuster, that Living Dead or Holmgang stands but its aftermath is not secured, so the plan mitigates as well. Does nothing when there is no risk. | beschrieben |
| TraceForecastHeal(IAction?, bool) | Concept 07, "Heilungen über der Schwelle" (E11, A1206): a heal spell the threshold path casts on a target - or, for an area heal, a party - that stands at or above the spell's threshold went out only because the forecast reads it under it … | beschrieben |
| TraceHealBehindDefence(IAction?, IAction?) | Traces, once per pair and GCD, that defence took the weave of heal. | beschrieben |
| TraceHotAgainstDot(IBaseAction, IBattleChara?) | One line in DefenseTrace.log per heal over time this path lays, on the target or for the party - at most once per GCD for the same action and target, since the decision is asked on every update until it goes. | beschrieben |
| TracePlan(TankbusterPlan) | One line per change of what the plan spends; the figures ride along but do not make a new line. The line is built only on a change. | beschrieben |
| TraceTinctureHold(TinctureHold) | Writes once per pull and reason why the tincture was held. Formats the line only when the reason changes: the rule asks every frame in a burst. | beschrieben |
| TriggerInEffect(IBaseAction) | Returns whether the player's use of this mitigation is still running: used within its stated effect duration, with no charge back yet. False when its duration is unknown or the level is too low. | beschrieben |
| TrueNorthDue | The seconds before the next GCD at which RSR turns to True North for a side the player does not stand on, 0 without a charge or with the automatic use off (concept 02, "Nur ein Schritt, der ankommt", A1613). | beschrieben |
| TryChargedBarrierAtCap(IBaseAction, out IAction?) | A single-target barrier with charges that sits at its last charge: onto the member an enemy is attacking, where none of its barrier stands. | beschrieben |
| TryHealAmounts(uint, uint, out float, out float) | What each heal restores to one member: the smallest full heal measured in this area; with only one of them measured, the other by the ratio of the potencies both tooltips state. | beschrieben |
| TryHotAgainstDot(IBaseAction, IBaseAction?, out IAction?) | group where more than one member within its reach needs a heal over time against an enemy's damage over time - a single one covers exactly one member, so from the second on the group one saves a GCD -, else single on the lowest of them who … | **verlässlich** |
| TryInvoke(out IAction?, out IAction?) | As ICustomRotation.TryInvoke: Tries to use this rotation. Asks in this order: Invoke(). | abgeleitet |
| TryPotencyPerGcd(out float, ReadOnlySpan\<IBaseAction\>) | The mean potency of the learned steps of a combo on one enemy, each by its combo potency where it has one. | beschrieben |
| TryPullUpkeepOnTank(IBaseAction, int, int, float, IBaseAction?, StatusID\[\]?, out IAction?) | A healer's pull upkeep: an instant HoT or barrier kept on the tank through a dungeon pull and renewed as soon as it runs out or is used up. | beschrieben |
| TryPvPEmergency(out IAction?) | Asks in this order: PurifyPvP, PurifyForCommandedMove(), PvPGuardOrShield(), RecuperatePvP, StandardissueElixirPvP. | abgeleitet |
| TryRaise(out IAction?) | Asks in this order: RaiseSpell(), UsePhoenixDown(). | abgeleitet |
| TryUseAction(IAction) | = action.Use() | abgeleitet |
| UpdateActions(JobRole) | Fills the action properties the control window shows: heal, defence, dispel, raise, positional and movement for the given role. | beschrieben |
| UpdateDefenseActions(out IAction?) | Asks in this order: DefenseAreaGCD(), DefenseSingleGCD(), DefenseAreaAbility(), DefenseSingleAbility(). | abgeleitet |
| UpdateDispelAndRaiseActions(JobRole, out IAction?) | Asks in this order: DispelGCD(), RaiseSpell(). | abgeleitet |
| UpdateHealingActions(JobRole, out IAction?) | Asks in this order: HealAreaGCD(), HealSingleGCD(), HealAreaAbility(), HealSingleAbility(). | abgeleitet |
| UpdateInfo() | Updates the custom fields. | beschrieben |
| UpdateMovementActions(out IAction?) | Asks in this order: MoveForwardAbility(), MoveBackAbility(), SpeedAbility(). | abgeleitet |
| UpdatePositionalActions(JobRole, out IAction?) | Asks in this order: TrueNorthPvE, ShirkPvE, AntiKnockback(). | abgeleitet |
| UpdatePreview() | Works out the actions the control window shows for each command, only while that window draws them. Nothing is executed; an error is logged once. | beschrieben |
| UpdateServices() | Services outside the rotation, called every frame the player is loaded - whether RSR is on or off, in an area transition and in a cutscene too, after the frame's lists are built. | beschrieben |
| UpdateTankbusterPlan() | Concept 09, "Gemessener Tankbuster: das geringste Mittel": against a tankbuster the table has measured, the least means that survives it without risk. | beschrieben |
| UseAddle(out IAction?) | Addle for every job that has it, in the defense branches (concept 02, "Identisch in allen vier"; the Blue Mage too, concept 01, A943): refreshed ahead of predicted damage or held up on a pack ( ShouldSustainMitigationDebuff, which counts … | beschrieben |
| UseBurstMedicine(out IAction?, bool) | Uses the burst medicines. True if a burst medicine was used; otherwise, false. | beschrieben |
| UsedWithin(uint, float) | The record is newest first and ordered by time, so the walk stops at the first entry older than the window. It is cleared with the fight, and so is every stretch. | beschrieben |
| UseHpPotion(IAction, float?, out IAction?) | Asks in this order: a. | abgeleitet |
| UseMpPotion(IAction, float?, out IAction?) | Asks in this order: a. | abgeleitet |
| UsePhoenixDown(IAction, out IAction?) | Uses a Phoenix Down. True if a Phoenix Down can be used; otherwise, false. | beschrieben |
| Value(PlanCandidate, float) | What a member takes off the hit by itself: its share of the predicted hit, and its barrier. | beschrieben |
| WaitingForActionUpdate | = false | abgeleitet |
| WaitsBehindDefence(IAction?) | Whether act, chosen by an automatic heal path, heals only over time and waits a weave for the open defence: the mitigation has a deadline, the heal over time has none (concept 08, "Heilung vor dem angekündigten Treffer", A1687). | beschrieben |
| WaitsFor(IBaseAction, bool, float) | Whether an action held back until partner has gone still has to wait. | beschrieben |
| WeaponElapsed | = DataCenter.DefaultGCDElapsed | abgeleitet |
| WeaponRemain | = DataCenter.DefaultGCDRemain | abgeleitet |
| WeaponTotal | = DataCenter.DefaultGCDTotal | abgeleitet |
| WindowOpensAt(float, TankbusterForecast.Cast, float, bool) | The rest of the cast at which the window of an action of the plan opens: from then it lasts until the series' last hit - its duration lasts less a GCD for the first hit to arrive and less the series' span (concept 09, invariant 5, "H\_S" … | beschrieben |
| WithLateBuff(AbilityStep, IAction, ref IAction?) | A step of the rotation's own abilities with the buff that goes late (concept 03, "Der eigene Verstärker spät im GCD", A1475): when the step answers with a buff that covers one GCD more later in this GCD, it is asked again without it, and … | beschrieben |
| Without(List\<PlanCandidate\>, int) | Returns a copy of the list without the candidate at this index. | beschrieben |

## CustomRotation.AbilityStep

Stands for one step of the ability choice that answers with an action or false; lets the late-buff rule ask the same step a second time without the held buff. (beschrieben)

[CustomRotation_LateBuff.cs](../../RotationSolver/Rotations/Core/CustomRotation_LateBuff.cs)

## CustomRotation.Consumables

Holds the tinctures, MP potions and HP potions from the game's item sheet, read once on first use. (**verlässlich**)

[CustomRotation_Items.cs](../../RotationSolver/Rotations/Core/CustomRotation_Items.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| static Consumables() | Collects from the item sheet every tincture with a known attribute, every MP potion, and every HP potion including the regenerating ones of special content. Later sheet rows come first. | beschrieben |

## CustomRotation.IHostileTally

One question asked of each hostile inside the radius of SurveyHostiles{T}. (beschrieben)

[CustomRotation_OtherInfo.Universal.cs](../../RotationSolver/Rotations/Core/CustomRotation_OtherInfo.Universal.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Count(IBattleChara) | Takes one hostile inside the surveyed radius into the tally. | beschrieben |

## CustomRotation.LandedStunTally

Counts how many hostiles in the surveyed radius carry a stun, from any source. (beschrieben)

[CustomRotation_OtherInfo.Universal.cs](../../RotationSolver/Rotations/Core/CustomRotation_OtherInfo.Universal.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Count(IBattleChara) | Adds one when the hostile carries a stun from any source. | beschrieben |

## CustomRotation.LastResortChoice

What the last resort question answers for one target (concept 07, "Der letzte Ausweg"). (beschrieben)

[CustomRotation_OtherInfo.HitResponse.cs](../../RotationSolver/Rotations/Core/CustomRotation_OtherInfo.HitResponse.cs)

## CustomRotation.OutlivingTally

Carries the status until the stun would land, and lives long enough to be stunned after it: until the status ends, the stuns it still takes and the GCD in which they pay for the wait (concept 08, "Wozu die Aussetzbedingungen da sind"). (beschrieben)

[CustomRotation_OtherInfo.Universal.cs](../../RotationSolver/Rotations/Core/CustomRotation_OtherInfo.Universal.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Count(IBattleChara) | Counts the hostile when it carries the status past the given time and lives long enough after it for the stuns it still takes and one more GCD. An enemy whose time to kill is unknown does not count. | beschrieben |

## CustomRotation.OutputTally

Adds up the damage output in percent of the hostiles in the surveyed radius, 100 for an enemy that is not weakened. (beschrieben)

[CustomRotation_OtherInfo.Universal.cs](../../RotationSolver/Rotations/Core/CustomRotation_OtherInfo.Universal.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Count(IBattleChara) | = Output += HostileOutputPercent(hostile) | abgeleitet |

## CustomRotation.PlanCandidate

Reserved: a member another rule keeps for something else - Reprisal for the raidwide announced after its effect and before its recast (K6). It goes only when no bundle without it survives. (beschrieben)

[CustomRotation_Tankbuster.cs](../../RotationSolver/Rotations/Core/CustomRotation_Tankbuster.cs)

## CustomRotation.PlanState

The states of concept 09, "Die Zustände je Wirken", that a plan can be in. (beschrieben)

[CustomRotation_Tankbuster.cs](../../RotationSolver/Rotations/Core/CustomRotation_Tankbuster.cs)

## CustomRotation.Potions

Lightweight potion manager focused purely on condition tracking and timing presets. (beschrieben)

[CustomRotation_ChurinHelpers.cs](../../RotationSolver/Rotations/Core/CustomRotation_ChurinHelpers.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| CanUseAtTime() | Checks if potion can be used at the current combat time. Validates timing against the configured strategy and windows. True if potion can be used at this time | **verlässlich** |
| GetTimingsArray() | Gets the timing array based on the current strategy. This method encapsulates the strategy-to-timings mapping to eliminate duplication. Array of timing values in seconds for the current strategy. | beschrieben |
| IsConditionMet() | Validates current game state conditions for potion usage True if conditions are met for potion usage | beschrieben |
| IsOpenerPotion(float) | Checks if the specified timing represents an opener potion (timing == 0) True if the timing is 0 (opener), false otherwise | beschrieben |
| IsTimingValid(float) | Checks if the given timing is valid for potion usage at the current combat time. | beschrieben |
| ShouldUsePotion(CustomRotation, out IAction?, bool) | Main method to check if potion should be used based on conditions and timing True if both conditions and timing are met for potion usage | beschrieben |

## CustomRotation.Potions.CustomTimingsData

Struct to hold custom potion timings (**verlässlich**)

[CustomRotation_ChurinHelpers.cs](../../RotationSolver/Rotations/Core/CustomRotation_ChurinHelpers.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| CustomTimingsData() | Initializes a new instance of the CustomTimings struct | beschrieben |

## CustomRotation.PotionStrategy

Simplified potion strategy for timing-based potion usage (beschrieben)

[CustomRotation_ChurinHelpers.cs](../../RotationSolver/Rotations/Core/CustomRotation_ChurinHelpers.cs)

## CustomRotation.PvPLimitBreakRow

Rows of the Action sheet for the PvP Limit Breaks with a condition of their own. The generated \`ActionID\` names none of them: each job's base creates its Limit Break from the row number, as \`(ActionID)29415\`. (beschrieben)

[CustomRotation_LimitBreak.PvP.cs](../../RotationSolver/Rotations/Core/CustomRotation_LimitBreak.PvP.cs)

## CustomRotation.StatusInfo

Describes a raid buff or debuff that rotations track: its name, the job it comes from, its kind and its status ids. (beschrieben)

[CustomRotation_OtherInfo.cs](../../RotationSolver/Rotations/Core/CustomRotation_OtherInfo.cs)

## CustomRotation.StatusTally

Counts how many hostiles in the surveyed radius carry one of the given statuses, from any source. (beschrieben)

[CustomRotation_OtherInfo.Universal.cs](../../RotationSolver/Rotations/Core/CustomRotation_OtherInfo.Universal.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Count(IBattleChara) | Adds one when the hostile carries one of the given statuses from any source. | beschrieben |

## CustomRotation.StatusType

One of Buff, Debuff. (abgeleitet)

[CustomRotation_OtherInfo.cs](../../RotationSolver/Rotations/Core/CustomRotation_OtherInfo.cs)

## CustomRotation.StunTally

Counts the hostiles in the surveyed radius that are stunned or about to be, and notes whether any of them can still be stunned. (beschrieben)

[CustomRotation_OtherInfo.Universal.cs](../../RotationSolver/Rotations/Core/CustomRotation_OtherInfo.Universal.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Count(IBattleChara) | Counts the hostile when it is stunned or a stun that has hit is about to land, and notes whether it can still be stunned. | beschrieben |

## CustomRotation.TankbusterPlan

What the plan spends on the soonest measured tankbuster cast at the player. (beschrieben)

[CustomRotation_Tankbuster.cs](../../RotationSolver/Rotations/Core/CustomRotation_Tankbuster.cs)

## CustomRotation.TinctureHold

Why the general rule held a tincture in a fight (concept 03, "Warum keine kam", A881). (beschrieben)

[CustomRotation_Items.Universal.cs](../../RotationSolver/Rotations/Core/CustomRotation_Items.Universal.cs)

## ICustomRotation

Represents a custom rotation with various properties and methods. (beschrieben)

[ICustomRotation.cs](../../RotationSolver/Rotations/Core/ICustomRotation.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| ActionAntiKnockbackAbility | The ability against knockback the control window shows; null when none fits. | beschrieben |
| ActionDefenseAreaAbility | The ability for the party's defence that the control window shows for the Defense Area command; null when none fits. | beschrieben |
| ActionDefenseAreaGCD | The GCD for the party's defence that the control window shows for the Defense Area command; null when none fits. | beschrieben |
| ActionDefenseSingleAbility | The ability for defending one member that the control window shows for the Defense Single command; null when none fits. | beschrieben |
| ActionDefenseSingleGCD | The GCD for defending one member that the control window shows for the Defense Single command; null when none fits. | beschrieben |
| ActionDispelStancePositionalAbility | The ability the control window shows for the shared dispel, stance and positional command: True North for melee, the tank stance for tanks, null for every other role. | beschrieben |
| ActionDispelStancePositionalGCD | The dispel GCD of a healer, shown by the control window while someone can be dispelled; null for every other role. | beschrieben |
| ActionHealAreaAbility | The area heal ability the control window shows for the Heal Area command; null when none fits, and for a healer while everyone is at full health. | beschrieben |
| ActionHealAreaGCD | The area heal GCD the control window shows for the Heal Area command; null when none fits, and for a healer while everyone is at full health. | beschrieben |
| ActionHealSingleAbility | The single heal ability the control window shows for the Heal Single command; null when none fits, and for a healer while everyone is at full health. | beschrieben |
| ActionHealSingleGCD | The single heal GCD the control window shows for the Heal Single command; null when none fits, and for a healer while everyone is at full health. | beschrieben |
| ActionMoveBackAbility | The ability that carries the player back, as the control window shows it for the Move Back command; null when none fits. | beschrieben |
| ActionMoveForwardAbility | The ability that carries the player forward, as the control window shows it for the Move Forward command; null when none fits. | beschrieben |
| ActionMoveForwardGCD | The GCD that carries the player forward, as the control window shows it for the Move Forward command; null when none fits. | beschrieben |
| ActionRaiseShirkAbility | Shirk for a tank, as the control window shows it for the shared raise and shirk command; null for every other role. | beschrieben |
| ActionRaiseShirkGCD | The raise GCD of a healer, shown by the control window while someone can be raised; null for every other role. | beschrieben |
| ActionSpeedAbility | The movement speed ability the control window shows for the Speed command; null when none fits. | beschrieben |
| AllActions | Gets all actions, including base and item actions, associated with this rotation. | beschrieben |
| AllBaseActions | Gets all base actions associated with this rotation. | beschrieben |
| AllBools | Gets all boolean properties associated with this rotation. | beschrieben |
| AllBytesOrInt | Gets all byte or integer properties associated with this rotation. | beschrieben |
| AllFloats | Gets all float properties associated with this rotation. | beschrieben |
| AllTraits | Gets all traits associated with this rotation. | beschrieben |
| AverageCountOfCombatTimeUsing | Gets the average count of non-recommended members using this rotation during combat time. | beschrieben |
| AverageCountOfLastUsing | Gets the average count of non-recommended members using this rotation. | beschrieben |
| Configs | Holds the rotation's configurable options as the settings window shows and stores them. | beschrieben |
| CreateSystemWarning(string) | Creates a system warning to display to the end-user. | beschrieben |
| DisplayBaseStatus() | Displays the rotation status on the window. | beschrieben |
| DisplayRotationStatus() | Displays the rotation status on the window. | beschrieben |
| IsInBurstWindow | Gets whether the rotation reports its burst window through IsBursting. Always true for a job whose base class does not define its own window. | beschrieben |
| IsValid | Gets a value indicating whether this rotation is valid. | beschrieben |
| Job | Gets the job associated with this rotation. | beschrieben |
| MaxCountOfCombatTimeUsing | Gets the maximum count of non-recommended members using this rotation during combat time. | beschrieben |
| MaxCountOfLastUsing | Gets the maximum count of non-recommended members using this rotation. | beschrieben |
| MedicineType | Gets the type of medicine associated with this rotation. | beschrieben |
| OnTerritoryChanged() | Occurs when the territory changes or the rotation changes. | beschrieben |
| ProcessFrame() | Runs the rotation's work for one frame, before the next action is chosen. | beschrieben |
| Role | Gets the role associated with this rotation. | beschrieben |
| ShowStatus | Gets a value indicating whether to show the status on the formal page. | beschrieben |
| TryInvoke(out IAction?, out IAction?) | Tries to use this rotation. True if the rotation was successfully invoked; otherwise, false. | beschrieben |
| WhyNotValid | Gets the reason why this rotation is not valid. | beschrieben |
