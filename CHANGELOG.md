# Changelog

Changes in this fork that an author of a derived rotation has to act on, kept because the version number cannot carry
them.

No package is built: since upstream 7.5.7.11 a rotation is built inside this solution, against the public types of
the plugin (since upstream 7.5.8.5 under `RotationSolver.Engine`, `RotationSolver.Configuration` and
`RotationSolver.Rotations`, before that `RotationSolver.Basic`). `Directory.Build.props` ties `<Version>` to the
upstream release the fork is based on; the fork marker `+wsh<n>` stands in the informational version, which the
settings window shows. The numeric part follows upstream, not this fork's own compatibility, so a breaking change to
the public surface has nowhere to show up under Semantic Versioning's rules. That is what this file is for.

Entries below the unreleased section start with the first release that carries one; earlier releases
are not reconstructed here.

## Unreleased

## 7.5.8.37+wsh1

### Changed in RotationSolver: `BeastmasterRotation.HornReady`

False for a battlehorn that is switched off, and with it `ReplacementHornReady`: RSR does not call with it, so no rule counts on its familiar.

### Removed in RotationSolver: `PhantomDefault.SaveInvulnForStarfall`

The game does not let the Phantom Oracle's Invulnerability take its caster. It now goes to a party member: the target of a tankbuster, or one about to fall.

### New in RotationSolver: `CustomRotation.UseFeint`, `UseReprisal`, `SustainMitigationDebuff`, `RefreshBeforeHit`

`UseFeint` and `UseReprisal` do for Feint and Reprisal what `UseAddle` does for Addle: laid ahead of predicted damage or
held up on a pack, otherwise whenever the defense branch opened. `SustainMitigationDebuff` is the first half alone, for a
rotation that holds the two back for different reasons. `RefreshBeforeHit` lays Troubadour, Tactician or Shield Samba
again ahead of a predicted hit.

### Changed in RotationSolver: eight protections on a member read the target's status from anyone

`CanUse` of Divine Benison, Aquaveil, Exaltation, Haima, Krasis, The Blackest Night, Heart of Stone and Heart of Corundum now fails on a target that
carries the same status from another player. Haima, Krasis and the two Hearts state it in `TargetStatusProvide` instead of `StatusProvide`.

### New in RotationSolver: `BlueMageRotation.WhiteWindFillsEveryone`

True while White Wind, which heals by the caster's current HP, fills every hurt member in its reach. `HealthAboveStatedCost` now asks for HP above
the critical class after the cost, and `MoonFluteSafe` lets a predicted raidwide pass when one as large as the largest of this fight endangers nobody.

### New in RotationSolver: `CustomRotation.FinishesComboFirst`

`FinishesComboFirst(area, finisher)` is true while the last step of a begun single target combo brings more than the area attack that would break it.
Ask it before the area attack and skip that one while it is true.

### Changed in RotationSolver: `CustomRotation.CanStrikeNow` ignores the edge of BossMod's arena

Standing outside the arena BossMod draws no longer makes it false by itself: a module may draw it smaller than the floor. A zone on your spot,
a hit only a step avoids and a marker still do, within a GCD.

### New in RotationSolver: `DefensiveValue.EnemyAgainst`

`DefensiveValue.EnemyAgainst(attackType)` gives the share an attacker deals less of a hit of that type, as `SelfAgainst` does for the bearer.

### Changed in RotationSolver: `BMRRaidwideIn` counts stacks, and the answers name everyone hit

`CustomRotation.BMRRaidwideIn` and `BMRRaidwideWithin` count a stack on the party too, and with BossModReborn 7.5.8.40 or later a raidwide behind a single-target hit.
`TankbusterOnMeWithin`, `NeedsHelpHimself` and the tank plan ask for the first tankbuster that names the player, however far ahead.
`BMRDamageIn` and `BMRDamageType` are unchanged.

### Changed in RotationSolver: `CustomRotation.GetCurrentMitigationPercent` counts an uncertain hit at the lower values

Addle, Feint, Dark Missionary and Heart of Light count at their higher value only while the enemies cast an attack of that damage school alone. With
nobody casting, both schools at once, or breath and sound, they count at the lower one, and effects against magic damage only do not count.
Before, everything that was not magical counted as physical.

### New in RotationSolver: `BlueMageRotation.ExuviationReachesDispelTarget`

True while the member to cleanse stands within Exuviation's reach. Ask it before using Exuviation as a cleanse, with `targetOverride: TargetType.Self`:
the spell takes no target, and without the member in reach it does nothing for him.

### Changed in RotationSolver: `CanBeHealed` reads the longest protection

`StatusHelper.CanBeHealed` and `StatusHelper.PlayerCanBeHealed` are false while any invulnerability lasts beyond two GCDs. Before, the one that ended first decided.

### Changed in RotationSolver: the Viper gauge states exclude each other

`ViperRotation.DreadActive`, `SwiftskinsCoilOnly`, `HuntersCoilOnly`, `PitActive`, `SwiftskinsDenOnly`, `HuntersDenOnly`, `DeathRattleReady`, `LastLashReady`,
`FirstLegacyReady`, `SecondLegacyReady`, `ThirdLegacyReady` and `FourthLegacyReady` are each true for one gauge value only. `NODREADalt` follows them.
`NoHone` is true only without Honed Steel and without Honed Reavers.

### Changed in RotationSolver: `SwiftcastForDamage` on Red Mage and `DancePartnerNeedsChange`

`RDM_Reborn.SwiftcastForDamage` is false while a raise would take Swiftcast. `DancerRotation.DancePartnerNeedsChange` returns to the named partner once he is available again.

### Changed in RotationSolver: roles read Aetheric Mimicry in a list too

`TargetFilter.GetJobCategory` and `TargetFilter.PlayerJobCategory` count a blue mage in the role of his Aetheric Mimicry, as `IsJobCategory` does.

### Changed in RotationSolver: tethers are found

`ObjectHelper.GetAllTethers`, `GetTethersFor`, `GetOutgoingTethers`, `GetIncomingTethers`, `IsTetheredToPlayer` and `IsTetheredToSpecificTarget` read the tethers
from the game. Before, they looked for members the library does not have, so the lists were always empty and the checks always false.

### Changed in RotationSolver: `IsAreaCastToStop` is gone, `FinisherReady` follows the gauge

`SleepInterruptWatch.IsAreaCastToStop` had no reader left; ask `SleepInterruptWatch.IsCastToStop` before a sleep and `SleepInterruptWatch.IsCastWorthStopping`
before any other stop. `BeastmasterRotation.FinisherReady` asks both gauges for what Brutal Rage costs, read from the game, instead of a fixed 100.

## 7.5.8.36+wsh1

### Changed in RotationSolver: every time the plugin hands out is universal time

`CustomRotation.LastNextGCDChange`, `ActionRec.UsedTime`, `DamageRec.ReceiveTime`, `NextAct.DeadTime`, `TimelineExport.ExportedAt` and every other `DateTime` carry
UTC. `CustomRotation.SecondsSinceLastNextGCDChange` returns what it did. Compare a time with `DateTime.UtcNow`; the build bans `DateTime.Now`, `DateTime.Today` and `DateTimeOffset.Now`.

### Changed in RotationSolver: `ApokalypsisPvE` asks for a player who stands

`BlueMageRotation.ApokalypsisPvE` cannot be used while the player moves, as `PhantomFlurryPvE`: a step ends the channel. It is not offered again
while its own effect runs.

### Changed in RotationSolver: a dispel asks the game which benefit can be removed

`OccultDispelPvE`, `QuellingWavePvE` and `EerieSoundwavePvE` go to an enemy carrying a benefit the status sheet marks as removable. They no longer
carry a `TargetStatusNeed`, and `StatusHelper.PhantomDispellable` is no longer read. `skipTargetStatusNeedCheck` on `CanUse` skips the new condition too.

### Changed in RotationSolver: a friendly action without a target type goes to the member most in danger

`TargetType.Big`, the default of `ActionSetting.TargetType`, picked the ally with the largest hitbox and then the most HP. For a
friendly action it now picks by the heal target order; hostile actions are unchanged. An action meant for the player or a tank
names it: `TargetType.Self`, `TargetType.Tank`.

### Changed in RotationSolver: `CustomRotation.HelpTankbusterTarget` lost `tanksOnly`, `CustomRotation.NeedsHelpHimself` is new

`HelpTankbusterTarget` takes any other member a tankbuster is aimed at; a `targetFilter` of your own on `CanUse` narrows it.
`NeedsHelpHimself(help, own, usedInDefence)` tells whether a tank needs for himself what help on another would take.

### Added to RotationSolver: `CustomRotation.BigMitigationForTankbuster` and `CustomRotation.MitigationSparesNothing`

The first presses the tank's big mitigation, or Rampart while that one is spent, for a predicted, marked or cast tankbuster on the
player; ask it ahead of the short ones. The second is true while the player cannot lose anything a mitigation would spare: under
Hallowed Ground or Superbolide, or kept above zero at the health his invulnerability goes at.

### Changed in RotationSolver: the invulnerability against damage already reported

The ability chain presses it only for Warrior and Dark Knight. Hallowed Ground and Superbolide let a hit through that was reported
before their press.

### Changed in RotationSolver: `SwiftcastKeptForRaise`, `VerraisePvE` and when Swiftcast goes for a raise

`CustomRotation.SwiftcastKeptForRaise` is false, and so `SwiftcastForDamage` true by default, while nobody is with the player
whom he could raise. `VerraisePvE.CanUse` accepts Swiftcast and every other status that makes a spell instant, not only
Dualcast. Before it presses Swiftcast for a raise, the base class asks the rotation's own `RaiseGCD` for a raise that would be
instant: a rotation that returns none there, as in its burst, keeps Swiftcast too.
`ActionBasicInfo.NeededStatusMargin` leaves the cast time out where the needed status makes the action instant.

### Added to RotationSolver: `CustomRotation.ProtectiveAbility` and `DutyRotation.ProtectiveAbility`

The ability chain asks both behind every flagged heal and defence and ahead of the tincture and `AttackAbility`. A rotation puts
protection there that hangs on a condition of its own, such as the player's health under a threshold. Both default to `false`;
what a rotation keeps in `GeneralAbility` still goes behind the attack abilities.

### Added to RotationSolver: `CustomRotation.BurstMedicineWindow`

A rotation overrides it to say when its burst window for a tincture is open in the fight. The ability chain then calls
`UseBurstMedicine` itself, behind defence and heals and ahead of `AttackAbility`; the rotation needs no call of its own except
in the countdown. The default is `false`, so a rotation that calls `UseBurstMedicine` itself keeps its own place.

### Changed in RotationSolver: `IBaseAction.CanUse` of a party damage buff asks the other members too

The signature stays. An ability that gives the party a damage buff and heeds the buff of others (`StatusFromSelf = false`:
Searing Light, Arcane Circle, Battle Litany and the like) is now also refused while a living member within its radius carries
that buff from somebody else. `skipStatusProvideCheck: true` fires it anyway.

### Changed in RotationSolver: `SummonerRotation.AllSearingPhasesHeld` judges a phase when it ends

The signatures stay. A burst phase counts as taken when another's Searing Light stood in it at any time, not only on entering
it, and is judged once it is over.

### Changed in RotationSolver: `IBaseAction.CanUse` of Leg Sweep and Low Blow

Both are refused on an enemy whose stun resistance is worn out, Leg Sweep on a boss as well; Low Blow also when it would land after
the cast it is meant to stop.

### Changed in RotationSolver: tank mitigations no longer ask for an enemy on the player

`CanUse` of Vengeance, Raw Intuition, Equilibrium, Shadow Wall and Dark Missionary asked `ObjectHelper.PlayerIsTargetOnSelf`. A
rotation that relied on it asks it itself.

### Changed in RotationSolver: `CustomRotation.HoldSingleDefense` ends for a measured tankbuster

The signature stays. A hold no longer applies while a tankbuster aimed at a tank would, as measured, leave that tank at or under
`HealthForDyingTanks`.

### Changed in RotationSolver: some charges go before a boss dies

`IBaseAction.CanUse` no longer keeps a charge of Ley Lines, Life Surge, Meikyo Shisui or Ten back for later when the fight ends
first.

## 7.5.8.33+wsh1

### Changed in RotationSolver: when `IBaseAction.CanUse` renews a single-target heal over time

The signature stays. A GCD whose `TargetStatusProvide` names a heal over time (Regen, Aspected Benefic) is refused while the
running one still ticks and released on the last GCD that loses no tick; `StatusRefreshGcdCount` no longer counts for it.
`skipTargetStatusNeedCheck` and `skipStatusProvideCheck` work as before.

### Changed in RotationSolver: `TimeToKill` of Searing Light and Starry Muse is 10

Both waited for nothing before; like the other party damage buffs they are now refused when the pack falls within 10 s.
`skipTTKCheck: true` fires them anyway.

### Changed in RotationSolver: True North, Lightspeed and `RampartTakesPredictedTankbuster` after their own use

The signatures stay. Their check against a second use before the status shows asked whether the action was the last ability;
it now asks for the last action, so the next GCD ends it. Use `IsLastAction` for such a check: `IsLastAbility` stays true until
another ability is used, however long ago the status ended. True North also reads the measured window before the GCD instead of a
fixed 0.63 s.

## 7.5.8.30+wsh1

### Changed in RotationSolver: `IBaseAction.CanUse` on the player waits for the status the action gives

The signature stays. An action whose target is the player - `TargetType.Self` as its own type or as `targetOverride` - is
now refused while the status in its `TargetStatusProvide` still stands on the player, as it is on any other target.
`skipStatusProvideCheck: true` renews it on purpose.

### Removed in RotationSolver: `BST_Reborn.KeepRefillsForChains`, `BST_Reborn.HoldAxesForFinisher`

The rotation works out from the gauges when Rally and Rallying Cheer carry a chain and when a finisher is worth more, so
neither question is left to a setting.

### New in RotationSolver: `ActionTooltip.TryStatedHighestPotency`

The potency an action reaches at a full gauge, where its text states one ("Potency increases up to ...").

### Removed in RotationSolver: `StatusHelper.HasSurvivingShield`

Nothing in this solution called it. The same question - does a barrier still stand in some seconds - is
`battleChara.GetObjectShield() > 0 && !battleChara.WillStatusEnd(seconds, false, StatusHelper.ShieldStatus)`.

### Changed in RotationSolver: `CustomRotation.GetCurrentMitigationPercent` counts Sacred Soil on the members in it

The signature stays. It read status 298, which lies on the Scholar alone and only below level 78; it now reads 299, which
every member standing in the area carries.

### Changed in RotationSolver: `CustomRotation.StaggeredBigMitigation` spaces the two only by their statuses

The signature stays. Rampart no longer waits 30 seconds after the big mitigation, nor the big one 60 seconds after
Rampart: each goes once it is ready and the other's status is gone.

### Removed in RotationSolver: `BLU_Reborn.DevourHealThreshold`, `BLU_Reborn.TheMissileKnowsWhereItIs`, `BLU_Reborn.MPGainNeed`, `BLU_Reborn.UseSnort`

Devour's threshold had no effect, Missile and the spells that restore MP now go by what they are worth in the fight, and
Snort does not interrupt.

### Changed in RotationSolver: `BLU_Reborn.UseBadBreath`, `BLU_Reborn.LowChance`

Both are on by default. A saved value stays.

### Removed in RotationSolver: `BlueMageRotation.MoonFluteWindowWorth`, `BlueMageRotation.BurstHoldCostPerSecond`

The Moon Flute is planned over every start within Waxing's length instead of judged at the current GCD only, inside the
plugin (`TryPlanMoonFlute`). A rotation that asked the two weighs its window with `TryMoonFluteText` and `TryFiller`.
`MortalFlamePays` is false while another player's Mortal Flame burns on an enemy. Quasar's `AoeCount` defaults to 1.

### Changed in RotationSolver: `WHM_DefaultPVP.AquaveilEsuna`

On by default instead of off, and it now also covers the barrier of Aquaveil for a member whose HP is falling.

### New in RotationSolver: `WHM_DefaultPVP.DefenseSingleAbility`, `SCH_DefaultPVP.DefenseSingleAbility`, `SCH_DefaultPVP.HealSingleAbility`

Overrides of the default PvP rotations: Aquaveil as a barrier, Deployment Tactics to spread Galvanize, and Summon Seraph for a single hurt
member. A rotation derived from one of them that overrides the same method calls `base` to keep them.

### New in RotationSolver: `DNC_DefaultPvP.EnAvantForDamage`

A setting of the PvP rotation, off by default: En Avant goes for the stronger combo it grants, with its last charge kept.

### New in RotationSolver: `Configs.AutoOnWhenRespawnedPvP`

RSR turned off by "Turn off when you die in PvP" comes back on when the player returns to the match, on by default.
`Configs.AutoHeal` and `Configs.UseHealWhenNotAHealer` now hold in PvP too, and `Configs.UseHpPotions` and
`Configs.UseMpPotions` are left to the game's own answer there.

`CustomRotation.AreaDefenseStretched` (and `TankAreaDefenseStretched` with it) also lets the rest of the area defense go
when the announced hit takes at least what a large shield absorbs, as measured. Before, only danger to a member ended it.

### Changed in RotationSolver: `PCT_DefaultPvP.TempuraThreshold`

Defaults to 1 instead of 0.8: the barrier absorbs as much at any health, and in PvP the single-target defence now opens only while an enemy
targets someone. A saved value stays.

### Changed in RotationSolver: `WillHaveOneCharge` of a held damage buff

`ActionCooldownInfo.WillHaveOneCharge` (and `WillHaveOneChargeGCD`) answers false for an own damage buff that waits for the end
of an announced downtime, until that end is within the time asked for. A burst that starts because its buff is about to come
back waits with it. `HasOneCharge` and `IsCoolingDown` are unchanged.

### Changed in RotationSolver: `ActionConfig.AoeCount` of filler area attacks

`CanUse` of a filler area attack (healers, Bard, Dancer, Machinist, Summoner, Red Mage, Ninja, Reaper) now asks for the number of
enemies on which it beats its single target counterpart at the level played, by the potencies of the tooltips. `AoeCount`
counts there only when it differs from the default the rotation provides in `CreateConfig`.

### Changed in RotationSolver: `UseBurstMedicine` in a countdown

`UseBurstMedicine` answers false in a countdown while the burst is held ("Burst automatically" off and no burst command).
`BLM_Reborn.UsePotion` is removed; "Tincture usage" alone decides whether a tincture goes.

### Changed in RotationSolver: `CustomRotation.DotWorthWhileCastBlocked` takes no filler

`DotWorthWhileCastBlocked(dot, target)` weighs what an early refresh saves against the MP the healer has spent; the MP of the
filler no longer count. Drop the second argument of the call. With a full MP bar it now answers true at any time left.

### Changed in RotationSolver: `CustomRotation.CombatTime` in a fight that was on when the plugin loaded

The start of such a fight is not known. `CombatTime` then counts from 120 s at the load instead of 0, so a comparison for the
opener answers no in the middle of a fight; the count of even and odd minutes is unchanged.

### New in RotationSolver: `ActionTooltip.CareKind.Amplify`

`ActionTooltip.CareOf` answers `Amplify` for an action that only strengthens a heal to come (Zoe, Krasis, Soteria, Synastry,
Recitation, Emergency Tactics, the Arrow, Mantra); it answered `None` before. Code that compares with `None` to find a heal or a barrier
has to ask for `Heal` or `Protect`. `CanUse` refuses such an action out of combat, except during a countdown.

### Changed in RotationSolver: what `BMRShouldRefreshBefore` waits for

With `Hold a predicted mitigation while a small cast is running` on, `BMRShouldRefreshBefore` answers false only while the
small listed area cast the raidwide prediction appeared with is still being cast. It no longer waits when `predictedIn` is a
tankbuster's, or when the small cast on screen is not the predicted hit. The signatures are unchanged.

### Changed in RotationSolver: the base class moves the player in PvP

`MoveForwardAbility`, `MoveBackAbility` and `MoveForwardGCD` of `CustomRotation` now cast the job's own movement action in
PvP, chosen by its `SpecialActionType`; in PvE they do nothing as before. The default PvP rotations of Samurai, Dragoon,
Summoner and Viper no longer override them. A derived PvP rotation that ends its override with `return base...` gets the
move as its last choice and needs no entry of its own.

### New in RotationSolver: `AttackTarget`

`AttackTarget` on `CustomRotation`: your target in the game where that is an enemy, else the living enemy the rotation last
acted on. `CurrentTarget` and `Target` are unchanged and name whatever the player has selected, a party member too; a
rotation that asks them for the boss, its time to kill or its debuff holds its burst while a party member is selected.
`DamageWindowOpen` and `MeleeWorthWaitingFor` read `AttackTarget`.

### Changed in RotationSolver: `BigMitigationHeldInPull` takes the length of the effect meant; Reprisal is held centrally

`BigMitigationHeldInPull(mitigation, lasts = 0)` on `CustomRotation`: `lasts` names the seconds of the effect the hold is
about where it is not the first one the text states, as Arm's Length's Slow. In the single defence of a pull a debuff that
only lowers what the enemies deal (Reprisal) now answers false in `CanUse` until the measured fall needs it, for every tank
rotation, and `ArmsLengthSlowsPull` does the same. A derived rotation that presses Camouflage, Bulwark, Dark Mind or
Oblation on itself gets the hold by asking `BigMitigationHeldInPull` first.

### Removed in RotationSolver: `CustomRotation.HoldReprisalForRaidwide`

The rule now stands in `CanUse` for every rotation and for every debuff on the enemy (Reprisal, Feint, Addle, Dismantle):
drop the call. In the single defence such an action answers false while the raidwide BossModReborn announces would miss it
and everyone the tankbuster strikes is covered without it.

### Added in RotationSolver: `HoldAreaDefenseForDamage`, `HoldSingleDefenseForDamage`

Both on `CustomRotation`, beside `HoldAreaDefense` and `HoldSingleDefense`, for a hold that keeps a weave free for damage:
it stands only while a later weave is still free before the announced hit and leaves the last one to the defence. The older
two are unchanged and stay right for a hold that is about the defence itself, such as spreading it over several hits.

### Added in RotationSolver: `Phrase`; changed: the reasons of the Crucible and Masked Carnivale windows

`RotationSolver.Engine.Localization.Phrase` is a text for two readers: `ToString()` gives it in English for the log,
`Shown` in the language of the interface; `IsEmpty` replaces the check of the length, `+` and `Phrase.Join` put two
together, `Phrase.Raw` and `Phrase.Named` make one of a name.

These public members were `string` and are a `Phrase` now. Take `Shown` where a window shows them, `ToString()` for the
former text: in `BeastmasterRotation` `CrucibleRouteWhy`, `CrucibleRouteBasis`, `CrucibleCampSummary`,
`CrucibleCampOutcome`, `CrucibleFeedTarget`, `CrucibleTreasureStatus`, `CrucibleShopBasis`, `CrucibleShopStatus`,
`CrucibleFeedNote`, `CrucibleGoalWhyNot`, `CrucibleTeamSizeNote`, `CrucibleTeamStatus` and the `out` parameter of
`CanStartCrucibleBoard`; in the records `CrucibleRouteOption` (`Way`, `Outcome`), `CrucibleOfferVerdict` (`Verdict`),
`CrucibleCampPick`, `CrucibleShopPick`, `CrucibleSellAdvice`, `CrucibleFeedPick` and `CrucibleTeamPick` (`Why`); in `BlueMageRotation`
`CarnivaleStatus`, and `Text` of the record `CarnivalePick`, whose new
`Replaces` names the spell that gives way when the set is written.

### Changed in RotationSolver: `BlueMageRotation` stops casts with its own spells

`BlueMageRotation` overrides `StopEnemyCastByJob`: Flying Sardine on a cast the game marks interruptible, else a stun of the
set that lands in time, both before Sleep. A derived rotation that overrides it calls the base to keep that.

### Added in RotationSolver: `CustomRotation.DamageWindowOpen`

`public static bool DamageWindowOpen` tells whether a damage window is open now: a raid buff that another party member
was seen to set in this fight lies on the player, or one that raises the damage an enemy takes lies on the current
target, or the player is Medicated. The player's own raid buffs and the bard's songs do not count. `IsBurst` does not
answer this: with `Burst automatically` on (the default) it is always true.

### Added in RotationSolver: `CustomRotation.SavedForNothing` and `CustomRotation.FightEndsWithin`

`protected static bool SavedForNothing(IBaseAction window)` tells whether a gauge saved for the window of an action is
lost: the last boss of the duty dies, by its corrected time to kill, before the action comes back.
`protected static bool FightEndsWithin(int count)` tells whether that boss leaves room for no more than `count`
weaponskills. Both are false at every other boss and while no time to kill is measured. Gauge a rotation saves for its
burst goes when one of them is true.

### Added in RotationSolver: `CustomRotation.CanStrikeNow`

`public static bool CanStrikeNow` tells whether the player can strike now: in combat, a hostile within the job's range,
BossMod neither moving the player nor forbidding the spot, and no hit to dodge landing within a GCD. Ask it before a buff
that raises damage for some seconds; it answers for this moment, not for the buff's whole time.

### Added in RotationSolver: `TargetingType.HighHPInPacks`

A new last value of `TargetingType`: the highest HP first while enough enemies stand together for one of the player's own
area GCDs, the lowest HP first below that. The numbers of the other values are unchanged. It is the first entry of the
target list of a new configuration.

### Added in RotationSolver: `ActionConfig.AppliedDefaultTimeToKill`; an action that gives its target a status keeps its `TimeToKill`

`TimeToKill` in `CreateConfig` now counts for an action with `TargetStatusProvide` too; before, it was reset to 0. The
default is not asked of the boss of a trial or an eight-player raid, nor of a dungeon's last boss. `skipTTKCheck: true` now also skips the check of the
single target. A stored `TimeToKill`, `AoeCount` or `StatusRefreshGcdCount` follows a changed default only while it still
is the old default; `AppliedDefaultTimeToKill` records it.

### Behaviour change in RotationSolver: `SurveyStuns` and `StunWatch`

`headroom` of `CustomRotation.SurveyStuns` is now true when an enemy in the radius can be stunned once more, whether or
not it is stunned at the moment; before, a stunned enemy did not count. `StunWatch.CanStillBeStunned` answers no once
three stuns have hit an enemy, and a stun the game reports as without effect no longer counts as immunity.
`StunWatch.StunLeft` includes the time a stun still takes to land, and `StunWatch.Applications` counts stuns in flight.

### Changed in RotationSolver: `StatusHelper.GuardWastedStatuses`

Hardened Scales is no longer in the list: it halves the damage, and Guard may go under it.
### Changed in RotationSolver: `CustomRotation.FightEndsWithin`, `CustomRotation.DashDamageTarget`, `ObjectHelper.IsBossFromTTK`

- `FightEndsWithin(count, weaponskill)` takes the weaponskill that spends the gauge, for one that takes longer than an ordinary GCD (optional, null as before).
- `IsBossFromTTK` answers true for every enemy with a boss rank in the game's sheet, whatever its time to kill.
- `DashDamageTarget` asks that rank alone; an enemy without it no longer takes a tank's dash for damage.

## 7.5.8.25+wsh1

No public or protected member of a public type was added, changed or removed. Four changes alter behaviour that a
derived rotation inherits:

### Behaviour change in RotationSolver: rotation options under the running rotation's key

`RotationConfigBase` reads and writes a rotation's options under the key of the rotation that runs. When the chosen
rotation of a job could not be loaded and another one ran in its place, that one read and wrote the chosen one's stored
values for every setting of the same name. A rotation now sees only its own stored values, or its defaults.

### Behaviour change in RotationSolver: an emergency press ahead of the queue waits for a charge

`BaseAction` presses an emergency ability ahead of the queue only once a charge is there. Before, an ability whose charge
returned within the remaining GCD was pressed and refused by the server ("Not yet ready").

### Behaviour change in RotationSolver: `AstrologianRotation` sets off Earthly Star before an idle enemy walks in

`CustomRotation` gained a step ahead of the emergency abilities, `KeepPlacedAreaOffIdleEnemies` (`private protected
virtual`, so not overridable outside this assembly). `AstrologianRotation` fills it: where the pull guard spares enemies
not fighting yet, it uses Stellar Detonation while such an enemy is outside the star and would reach its edge within a
GCD. A rotation derived from `AstrologianRotation` gets this step; every other rotation is unchanged.

### Behaviour change in RotationSolver: Provoke only for the own party

The provoke target the engine chooses (`ProvokeTarget`, read by the tank rotations' Provoke) no longer names an enemy
because it attacks a player outside the party or a figure such a player owns; trust companions and escorts still count.

## 7.5.8.19+wsh1

### Addition to RotationSolver: a tank's ranged pick-up while Provoke recovers

New protected member of `CustomRotation`: `TankRangedPickUp(IBaseAction ranged, out IAction? act)` uses `ranged` on the
first provoke candidate in its reach that attacks a member who is no tank, while Provoke does not come back within this
GCD; an enemy to be taken from a co-tank stays Provoke's. `DarkKnightRotation`, `GunbreakerRotation`, `PaladinRotation`
and `WarriorRotation` now override `ProvokeGCD` with it (Unmend, Lightning Shot, Shield Lob, Tomahawk). A rotation
derived from one of them that does not override `ProvokeGCD` gets this GCD; one that overrides it keeps its own. No
signature changed or went away.

## 7.5.8.16+wsh1

### Addition to RotationSolver: the sell advice of a Crucible shop

New public members of `BeastmasterRotation`: `CrucibleShopSells`, what the open shop advises selling, empty while no
shop is open; each entry a `CrucibleSellAdvice` with the piece's name, the tokens it brings, why, and its row and
whether it is gear. No signature changed or went away.

## 7.5.8.12+wsh2

The code of 7.5.8.12+wsh1, which was published without its package.

### Removal from RotationSolver: `BlackMageRotation.PolyglotWhileCastBlocked`

Upstream replaced `BLM_Default` with `BLM_Reborn`, whose movement fallback now spends Polyglot, and Foul only where it
out-damages Xenoglossy, also when no cast can start. The protected helper `PolyglotWhileCastBlocked(out IAction? act)`
had no caller left and is gone. A derived rotation that called it can ask `CastStartBlocked` and use `XenoglossyPvE` or
`FoulPvE` itself; the potency comparison it made (`ActionTooltip`) is internal to the plugin.

## 7.5.8.7+wsh1

### Addition to RotationSolver: the spoils of a Crucible fight

New public members of `BeastmasterRotation`: `CrucibleSpoilsOpen`, whether the spoils of a fight are open and the
recommendation runs; `CrucibleSpoilsTakeAll`, whether every piece left is worth taking and fits; and
`CrucibleSpoilsOffers`, every piece left as a `CrucibleOfferVerdict`, those to take marked, empty while no spoils are
open. No signature changed or went away.

## 7.5.8.5+wsh1

### Change in RotationSolver: the TP of Rallying Cheer

`BeastmasterRotation.RallyingCheerTPRestore` now gives 30 TP plus 70 per stack of Natural Instinct, as Rallying Cheer's
effect text states; it gave Rally's 40 plus 70 before. It and `RallyTPRestore` read their figures from the action's
effect text at the synced level and fall back to `TPRestoredByStacks`, which is unchanged. A rotation that compares
`RallyingCheerTPRestore` with a TP threshold sees 10 less than before. Nothing else changes.

## 7.5.8.3+wsh1

### Addition to RotationSolver: whether the duty is cleared

New public members of `CustomRotation`: `InClearedDuty`, whether the player has cleared the instanced duty they are in,
as the game keeps it (`UIState.IsInstanceContentCompleted`), false outside an instanced duty; and `LastPullTime`, the
seconds the last combat in this territory lasted, 0 when it was elsewhere. Nothing existing changes.

### Addition to RotationSolver: the goal of a Crucible run

New public enum `CrucibleGoal` (`Level`, `SafeWin`, `Score`) and new members of `BeastmasterRotation`:
`CrucibleGoalSetting`, the name of the stored setting; `CrucibleGoalNow`, the goal chosen; `CrucibleGoalPlayed`, the goal
played on this board; `CrucibleGoalsOffered`, which goals hold on it; `CrucibleGoalWhyNot`, why the chosen one is not
played; `ChooseCrucibleGoal(rotation, goal)`, which stores a choice; and `CrucibleTeamRequestRunning`, whether a team
request is being applied. Nothing existing changes.

### Addition to RotationSolver: Masked Carnivale and PvP Guard

New public enum `CarnivaleControl` and `MaskedCarnivaleHelper.IsImmuneTo(target, control)`, whether a Carnivale enemy
is immune to a control effect; `StatusHelper.PvPGuardStatuses` and `StatusHelper.GuardWastedStatuses`, the status rows
of PvP Guard and those under which Guard is wasted. Nothing existing changes.

## 7.5.8.2+wsh1

### Addition to RotationSolver: what the Crucible windows read

New public members of `BeastmasterRotation`: `CrucibleTreasureOffers`, each treasure offer as a `CrucibleOfferVerdict`
(sheet row, name, verdict, whether it is recommended); `CrucibleTeamSizeNote`, why the team has the size it has; and
`CrucibleRouteWhy`, the reason for the recommended way at a fork. No signature changed or went away.

## 7.5.7.15+wsh1

### Addition to RotationSolver: deep dungeon transformations

New on `ActionSetting`: `IsTransformationAction` marks an attack of a deep dungeon transformation (Manticore, Succubus,
Kuribu, Dreadnaught, Bomb, Mudball). Such an action stands on no duty slot and carries no level or unlock of the job;
its basic check asks only whether the game allows it now (A614).

### Addition to RotationSolver: what a Carnivale enemy does to an action

New on `MaskedCarnivaleHelper`: `ResistanceTo(IBattleChara?, IBaseAction?)` and `ResistanceTo(uint, Action)` - immune,
weak or normal from the `AOZContentBriefingBNpc` sheet, by the action's elements and its attack type, so an enemy
immune to blunt is immune to a physical spell such as Revenge Blast (A647).

### Addition to RotationSolver: the Beastmaster's Crucible recommendations

New public members of `BeastmasterRotation` that the recommendation windows read and drive: the campsite
(`CrucibleCampOpen`, `CrucibleCampSummary`, `CrucibleCampRecommendation` of `CrucibleCampPick`, `CrucibleCampOutcome`,
`CrucibleFeedTarget`, `RequestCrucibleCamp()`), the route at the next fork (`CrucibleRouteHint` of
`CrucibleRouteOption`, `CrucibleRouteBasis`), the shop (`CrucibleShopPick`, `CrucibleFeedPick`, `RequestCrucibleShop()`),
the team (`CrucibleTeamPick`, `RequestCrucibleTeam(List<BeastmasterPet>)`) and the treasure (`RequestCrucibleTreasure()`).
Each request carries out the window's button: the shop buys the recommended rows one at a time, each checked before the
next; the team changes one familiar at a time, leavers first; the treasure takes the recommended offer; the campsite
selects its recommendation, while resting stays the player's click.

## 7.5.7.14+wsh1

### Addition to RotationSolver: Swiftcast kept for the raise

New on `CustomRotation`: `SwiftcastKeptForRaise` (the job's raise and Swiftcast learned and "Raise with Swiftcast or
Dualcast" on), the overridable `SwiftcastForDamage` (its negation by default; Red Mage overrides it with its "Use
Swiftcast for damage" switch) and `RunningSwiftGoesToRaise`. A rotation that spends Swiftcast on damage asks
`SwiftcastForDamage` first (A503, A504).

### Behaviour change in RotationSolver: `BeastmasterRotation.OnLastHorn`

`OnLastHorn` now reads "no other horn holding a familiar is ready" (`ReplacementHornReady`) instead of "no horn is
ready": in combat a horn's recast starts only when its familiar retreats, so the horn of the familiar out never
replaces it (A488). New public statics beside it: `FamiliarOf`, `PetOnHorn`, `HornReady`, `TrickValue`,
`StopsAttackers`, `CapturableFamiliar`, `FamiliarUnlocked`, `CaptureDue`, `ReleaseRetreatsFamiliar`,
`ReleaseHurtsPartyFamiliar`, `FamiliarCatalogState`.

### Addition to RotationSolver: the Blue Mage's value helpers

New protected members of `BlueMageRotation` for weighing a spell against the filler and the Moon Flute window:
`ValueFiller`, `SpellTime`, `TryFiller`, `FillerDamageOver`, `FixedDamageBeatsFiller`, `HealthShareBeatsFiller`,
`OverSonicBoom`, `PlayerFallsWithin`, `TryMoonFluteText`, `MoonFluteWindowWorth`, `BurstHoldCostPerSecond`,
`MoonFluteSafe`, `PlayerFallsInWaning` and `ImproveActiveSet`, which writes the active set out of combat (A507-A510).
Behind them the internal `OwnHitWatch` (damage per potency, learned immunity per enemy kind). The Knight's Tours now
need and give Bind instead of Blind, Tatami-gaeshi gives Stun, Doom and Dimensional Shift carry
`IsFlatDamageDeath`.

### Addition to RotationSolver: an area spender only where it deals at least the single one

New: `CustomRotation.AreaWorthOver(IBaseAction area, IBaseAction single)` - after the area version's `CanUse`, whether
it deals at least the potency of the single-target version on one enemy over the enemies it reaches, by the tooltips of
the running patch (first stated potency, stated falloff applied), a tie going to the area; true when a tooltip states no
potency. Behind it `ActionTooltip.AreaAtLeastSingle`, internal. Warrior and Dark Knight ask it for their spenders, so
Decimate, Chaotic Cyclone, Orogeny, Quietus, Flood of Shadow and Impalement go out only from the count where they pay
(A473); their AoE count stays the lower bound.

## 7.5.7.13+wsh1

### Dependency of RotationSolver: RebornMaterial 7.5.7.5

RebornMaterial goes from 7.5.7.2 to 7.5.7.5: 7.5.7.3 from upstream 518b3503f, 7.5.7.4 and 7.5.7.5 in this fork first and
in upstream 7.5.7.12 since. 7.5.7.4 holds a window font through the frame it is drawn in, 7.5.7.5 reads the text scale
once a frame; nothing a rotation calls changed.

### Structure of RotationSolver.Basic: folded into RotationSolver

From upstream 7.5.7.11: the project `RotationSolver.Basic` is gone; its sources live under `RotationSolver/Basic` in the
plugin project, with their namespaces unchanged, and `latest.zip` no longer carries `RotationSolver.Basic.dll`, its
`.pdb` or its `.xml`. A rotation is built as part of the solution, as the plugin loads rotations from its own assembly
only. The public surface is the same except `IconSet.Init()`, which is removed together with the SVG conversion and the
`Svg` dependency; `PhantomRotation` is abstract.

### Behaviour change in RotationSolver.Basic: no cast that a status damaging every action would meet

An action with a cast time is no longer usable (`CanUse` returns false) while an enemy cast is coming that will lay a
status damaging every action - Pyretic, Causality - on the player before the cast would end, counted with the measured
round trip; outside PvP. The enemy casts are learned in play, from every landing that lays such a status of the
`NoCastingStatus` list on the player or a party member, and kept in `ActionPenaltyCasts.json` beside the other learned
tables; BossModReborn's imminent Pyretic mode counts as well. A rotation that needs a cast in that window gets an instant
action or none.

### Addition to RotationSolver.Basic: the single-target stretch asks the chosen target

`CustomRotation.SingleDefenseStretched(IBaseAction defense, string rule, params IBaseAction[] triggers)` is new and
protected: asked after `defense.CanUse` has chosen its target, it holds only while that target carries the effect of a
trigger in effect, laid by the player (a beneficial status named like the action), and for every target within a GCD of
the trigger's press or for a trigger without such a status. The White Mage and Astrologian rotations of this repository
use it: under a tankbuster on both tanks Aquaveil goes on the tank without Divine Benison at once.
`SingleDefenseStretched(string rule, params IBaseAction[] triggers)` stays with its behaviour - held while a trigger is
in effect anywhere - and is marked obsolete; move a call to the new overload after the `CanUse` of the defense it holds.

### Behaviour change in RotationSolver.Basic: area hits are learned unmitigated and read under the mitigation standing

The learned share of each area action (`HostileCastingAreaPotential.json`) is stored scaled back to unmitigated - divided
by the mitigation that stood on the member and on the caster by the figures of the effect texts, as the tankbuster table
does - and read as that figure times the mitigation still standing when the cast lands, on the least protected member.
`DataCenter.AnnouncedAreaShare` and `DataCenter.AnnouncedHitIsSmall` answer for that expected hit: a raidwide measured
under three mitigations no longer reads small, and one other players have already mitigated reads smaller. Readings
stored before stay as they are and are read as before, without the mitigation standing now taken off them, until the
action is measured again (`AreaPotentialUnmitigated.json` lists the actions measured since).

### Behaviour change in RotationSolver.Basic: every running heal over time lowers the heal thresholds

The "Targets with Heal-over-Time" thresholds take any status whose own text says it regenerates HP over time, from any
source, with `StatusHelper.AreaHots` and `SingleHots` kept as a fallback and unchanged: Kerachole's Kerakeia, Celestial
Opposition, Aurora, Knight's Benediction and the rest count now. The single thresholds read the longest such status on
the member; the area thresholds read the mean over the living members instead of the player's own area heal over time.
`AutoStatus.HealSingleSpell`, `HealSingleAbility`, `HealAreaSpell` and `HealAreaAbility` follow. A heal action counts as
granting a heal over time on a Walking Dead target by the same recognition.

### Behaviour change and addition in RotationSolver.Basic: the time an enemy has left

`CustomRotation.IsTimeToKillMeasured` and `LastWeaponskillOnTarget` read the corrected time to kill, which was kept for
party members only, so for an enemy the first was always false and the second fired only before a downtime
BossModReborn predicts. The forecast is now kept for every hostile, and both answer for enemies as documented.

New: `CustomRotation.HoldCostsUse(IBaseAction action, float holdSeconds)` - whether holding a cooldown that long costs it
a use before the current target dies, by that time to kill; false while none is measured or while other hostiles are in
range.

### Behaviour change and addition in RotationSolver.Basic: the raise's MP, series for every healer

The basic check of every action now holds a hostile action that costs MP, for a job that can raise, in combat and in a
party, while the raise's cost - or `Configs.LessMPNoRaise` where that is higher - would not be left after it
(`Configs.KeepMpForRaise`, on by default). Heals, the raise itself and free casts are untouched.

New: `CustomRotation.HitSeriesHitsLeft` - the hits a learned series on the party still brings, counted as Liturgy of
the Bell counts them - and the protected `MultiHitAhead(bool alsoSeries, bool alsoDanger)` for a tool limited to
multihit party stacks.

## 7.5.7.10+wsh1

### Dependency of RotationSolver.Basic: RebornMaterial 7.5.7.2

From upstream 7.5.7.9 and 7.5.7.10: RebornMaterial goes from 7.5.7.0 to 7.5.7.1 and 7.5.7.2, System.Drawing.Common to
10.0.14. Every reference RotationSolver.Basic and RotationSolver make into it resolves against the current Dalamud
distribution (checked with RefCheck on 28.10.2026).

### Addition to RotationSolver.Basic: a heal over time against an enemy's damage over time

New in the GCD order, after every heal, defence and raise and ahead of the damage GCDs: `CustomRotation.HotAgainstDotByJob`
(protected virtual, false by default), overridden by `WhiteMageRotation` and `AstrologianRotation` through the protected
helper `CustomRotation.TryHotAgainstDot(single, group, out act)`. A rotation derived from either now lays Regen or Aspected
Benefic, and Medica III, Medica II, Helios Conjunction or Aspected Helios, where an enemy's damage over time alone takes
a member below `HealthSingleSpell` from above it, under the new setting `Configs.HotAgainstDot` (on by default) and the
rotation's own `CanHealSingleSpell` and `CanHealAreaSpell`; override `HotAgainstDotByJob` to change or stop it.
`TargetType` gains `HotAgainstDot`, appended after `TankSwap`, so every existing value keeps its number. The learned
figures are kept in `DotOnParty.json` beside the other learned tables.

### Addition to RotationSolver.Basic: `ActionConfig.ShouldCheckTargetStatus` is back

The fork had removed it as unused; it belongs to upstream's package surface, so a rotation built against upstream that
sets it compiles again. On by default: a target status an action needs (`TargetStatusNeed`) is checked as before; set it
to false in the action's config to skip that check. `ShouldCheckStatus` keeps gating the provided status only.

### Behaviour change in RotationSolver.Basic: burst medicine only in combat or under a countdown

`CustomRotation.UseBurstMedicine` now returns false out of combat unless a countdown is running
(`Service.CountDownTime`). A rotation that drank a tincture before the pull from a trigger that also holds out of
combat no longer does; a tincture in the countdown goes as before.

### Behaviour change in RotationSolver.Basic: a sleep stops every cast known to be stoppable

`SleepInterruptWatch.IsCastWorthStopping` now takes any cast the game marks interruptible (`IsCastInterruptible`),
without the melee interrupt's limits and setting (`ObjectHelper.CanInterrupt`), and a single-target cast a sleep has
stopped before (`SleepOutcomes`), besides an area attack that reaches the party. A resistance is learned from every
target of the player's own sleep, not only from the one the rule aimed at.

### Behaviour change in RotationSolver.Basic: Phoenix Down waits for a cast it can finish

`CustomRotation.UsePhoenixDown` no longer reports the feather while the player moves, while a tankbuster on him lands
within its cast (Item sheet, 8 s) and a request's round trip, or while his corrected time to kill is shorter than the cast.
The ordinary HP potion waits while a feather raise is due and the player outlives that cast, unless a tankbuster is on
its way to him; both share one recast.

### Behaviour change in RotationSolver.Basic: help for a measured tankbuster by its size

The `Tankbuster` and attacked target types no longer pick another member whose one measured tankbuster takes less than
the largest stated barrier and leaves him at or above `HealthSingleSpell` with what stands at the hit, under
`HoldMitigationUnderInvulnerability`, outside heal paths, area defence and a commanded single defence. In the single
defence the attacked fallback no longer takes back a member the tankbuster filter passed over. `BaseAction.CanUse`
refuses a rated mitigation with an effect radius in the single defence (`NoTankbusterHereNeedsIt`) while the hit misses
the player, every tankbuster aimed at a member is one he needs nothing for, and BossModReborn predicts none.

### Addition to RotationSolver.Basic: `CustomRotation.TryChargedBarrierAtCap`

A protected helper for healers: a single-target barrier with charges at its last charge goes onto the member an
enemy is attacking, where none of its barrier stands, with a defence trace line.

### Behaviour change in RotationSolver.Basic: actions aimed at the caster with a shape before him

`ActionTargetInfo.IsSingleTarget` is false for an action the sheet types as aimed at the caster (cast type 1, range 0)
with an effect range whose effect text names a cone or a straight line before him - Flamethrower and Apokalypsis. Such
an action now takes the targeting of a cone or line cast from the player, counts the enemies before him against its
AoE count and shows that count in the action settings. `BaseAction.CanUse` refuses every action but the safety paths
and the player's own press while the player's Flamethrower channel reaches an enemy (`KeepsTheFlamethrowerChannel`),
and a tincture waits the same way.

### Addition to RotationSolver.Basic: `MachinistRotation.FlamethrowerFits`

A protected helper for Machinist rotations: whether Flamethrower beats the filler now by The Balance's rule - no tool,
Wildfire, Barrel Stabilizer or Hypercharge comes ready during the channel, the pack stands and lives through it. The
default AoE count of Flamethrower is 2 (was 6).

### Addition to RotationSolver.Basic: `BardRotation.SongDuration`

A protected helper: a song's duration from its tooltip, the generated table where the tooltip states none.

### Behaviour change in RotationSolver.Basic: Ley Lines waits for an enemy's area cast

`BlackMageRotation`'s Ley Lines is no longer usable while a hostile casts an area attack (`DataCenter.IsHostileCastingAOE`).

### Addition to RotationSolver.Basic: `CustomRotation.IsTimeToKillMeasured`

A public helper: whether a time to kill is measured for an enemy (its health falls on balance, by the corrected
forecast), for a rotation's own estimate to stand in only before one is.

### Behaviour change in RotationSolver.Basic: no clipping window without a GCD

`CustomRotation`'s ability path skips the half-second window before the GCD when `Invoke` found no GCD to cast
(`IBaseAction.IgnoreClipping`, read again for the first time since upstream removed its reader).

### Behaviour change in RotationSolver.Basic: `Configs.Migrate` keeps the stored values

A configuration of another `Configs.CurrentVersion` keeps every setting that still exists, by name, instead of
falling back to the defaults; `Restore()` migrates a backup of another version instead of refusing it. The plugin
keeps the file as `RotationSolver_Version<n>.json` before such a change, and an unreadable one as
`RotationSolver_Unreadable.json` before the defaults replace it.

### Behaviour change in RotationSolver.Basic: `ICooldown.JustUsedAfter` is false for an action not used

`JustUsedAfter(time)` read the recast gauge alone, which stands full on a ready action - zero after the modulo - so an
action off cooldown counted as just used, and a charge action after its second use counted from the first. It now
reads the time since the player's last use from his action record where the action is in it, and otherwise the
running recast; an action whose recast is not running was not just used. A rotation that asked it as "not used in the
last x seconds" now gets that for a ready action too.

### Behaviour change in RotationSolver.Basic: ground-targeted beneficial actions cover the most party members

With the new setting "Place them where they cover the most party members" (on by default), the target of a friendly
ground-targeted action - after "Always place them on yourself" and "Place them on the party tank" - is the spot at a
party member in range whose area covers the most of them, whenever that covers more than the usual placement
(stored point, arena centre, boss, a point by the attacked member). Off, the placement is as before.

### Behaviour change in RotationSolver.Basic: a line with a target is counted towards the target

The AoE count of a straight-line action aimed at an enemy (`CastType` 4 with a range - Doom Spike, Chain Saw, Apex
Arrow, Shadowbringer) runs from the player towards that target again, as the game fires it, instead of along the
player's facing at the moment of the check. A line without a target keeps the facing.

### Behaviour change in RotationSolver.Basic: no Swiftcast on a raise against "Raise with Swiftcast or Dualcast"

`CustomRotation.EmergencyAbility` puts Swiftcast on a caster's spell of five seconds or more; it now leaves out the
job's own raise while "Raise with Swiftcast or Dualcast" is off. A derived rotation calling the base pass no longer
swiftcasts Resurrection or Verraise against that setting.

### Addition to RotationSolver.Basic: `MonkRotation.PerfectBalanceMaxStacks` and `RiddleOfFireDueWithinPerfectBalance`

`PerfectBalanceMaxStacks` is the stack count Perfect Balance grants, from the status sheet (zero when the sheet does not
say). `RiddleOfFireDueWithinPerfectBalance` is whether Riddle of Fire comes off cooldown after the current weave window
and in time to be woven before the Masterful Blitz of a Perfect Balance pressed now - The Balance's "3 to 1 gcd range
before RoF"; false below its level.

### Addition to RotationSolver.Basic: `CustomRotation.LastWeaponskillOnTarget`

Whether the weaponskill chosen now is the last that lands on the current target: the next one could begin only after the
target has died (corrected time to kill, while it is the last hostile in range) or after the downtime BossModReborn's
timeline predicts has begun.

### Behaviour change in RotationSolver.Basic: Six-sided Star needs no open chakra

`MonkRotation`'s Six-sided Star no longer requires an open chakra; the game charges none (Action sheet). A derived
rotation that calls it - `ChurinMNK` under its health threshold - now uses it without chakra as well.

## 7.5.7.8+wsh1

### Dependency of RotationSolver.Basic: RebornMaterial 7.5.7.0

From upstream 7.5.7.8: RebornMaterial goes from 7.5.6.2 to 7.5.7.0 (LGPL-3.0). Additions only - `M3TopAppBar`,
`M3Draw.WindowBackdrop`, `M3WindowFold.BeginContent` and others -; the stored `M3.Settings` type is unchanged.

### Behaviour change in RotationSolver.Basic: an area share of 0 means measured without damage

`OtherConfiguration.HostileCastingAreaPotential` now holds 0 for a listed area cast whose landing put a damage entry of
zero on at least two party members, none of them carrying a barrier. A missing entry still means unrated; before, 0 was
never stored and read as unrated too.

### Behaviour change in RotationSolver.Basic: `LiturgyTriggersLeft` counts an announced series

`WhiteMageRotation.LiturgyTriggersLeft` also counts a series learned in `HitSeriesOnPlayer` whose first hit is announced:
an enemy cast of that action that reaches the player and lands within the next GCD gives its learned count, unless a
series of the same action already runs. A derived White Mage rotation that lays Liturgy of the Bell on it now lays it
just before the first hit instead of at it.

### Behaviour change in RotationSolver.Basic: several tankbuster targets, the help goes to the least protected

`TargetType.Tankbuster` and `TargetType.BeAttacked` pick, among several members a tankbuster is aimed at, the one with
the fewest damage-reducing effects standing - a rated mitigation or a barrier, from anyone; one target, or all equal, as
before. A healer's or tank's single-target help over a tankbuster on both tanks now spreads over them instead of
landing on one.

### Behaviour change in RotationSolver.Basic: a sleep counts as stopping a cast only when no effect follows

`SleepInterruptWatch` waits a GCD after a cast bar that ends early: the cast's effect means it went off. Before, an
early end alone counted as a stop, and client cast bars end early on their own.

### Removed in RotationSolver.Basic: two settings without a reader

`Configs.SwiftcastBuffer` and `Configs.TargetColor` are gone: nothing had read them since 2025 and 2024, so the
settings window offered two switches that did nothing. A derived rotation that reads either no longer compiles; neither
had an effect to replace.

### Behaviour change in RotationSolver.Basic: without a living healer the defence is spent to stay alive

New on `DataCenter`: `AnyLivingHealer(excludeSelf)` and `UnhealedUnderAttack`. With "Without a living healer, spend your
defence to stay alive longer" on (default), and no healer of the party alive, the single-target defence opens while an
enemy attacks the player, for every role; outside a tankbuster a rated defence aimed at the player is refused while it
would not be back before the next tankbuster on him is due (`ActionTracer` reason "KeptForTheNextTankbuster"). For
tanks `StaggeredBigMitigation` drops the pull hold and the fixed spacing then, and the tankbuster plan no longer holds
the rest of the defence beside its set. A derived rotation's defence path runs more often in that situation, through
the same `CanUse` checks.

### RotationSolver.Basic: a rotation's GCD heals yield to danger

New on `CustomRotation`: `GcdHealsAllowed(useGcdHeals)`, for a rotation that leaves its GCD heals to the healers - true
when no other healer is alive or a living member is in the critical class. The seven default rotations with
"Use GCDs to heal" read it.

### RotationSolver.Basic: a tank's big mitigation and Rampart in one place

New on `CustomRotation`: `StaggeredBigMitigation(big, upgraded, out act)`, the big mitigation and Rampart outside an
announced hit as the four default tank rotations carried them, and `BigMitigationHeldInPull(mitigation)`, the hold of
"Hold the big mitigation and Rampart in a pull until your health needs them". A derived tank rotation that keeps its
own copy of the old block is not affected by the setting; calling the method gives it the hold.

### Behaviour change in RotationSolver.Basic: Intervene keeps to the damaging gap closer distance

`PaladinRotation` gives `IntervenePvE` a `Setting.CanTarget` that admits a target only closer than "Only use damaging gap
closers within this distance", unless a move-forward command, the player's own press of the action or the countdown is
active. A derived Paladin rotation that used Intervene as a long-range gap closer outside the move-forward path gets it
only within that distance. New on `CustomRotation`: `GapCloserAllowed(target, rotationLimit)`, the same check for any
leap onto a target, with a rotation's own limit on top; and `PartyMembersForecastAverHP(instant)`, the party's average
health at the moment a heal begun now would land, for a party-average healing threshold under "Heal ahead of incoming
damage" (equal to `PartyMembersAverHP` with that setting off).

### Behaviour change in RotationSolver.Basic: damage areas wait until the enemies stay in them

`BaseAction.CanUse` refuses an action whose effect text lays a damage area of its own ("any enemies who enter") and that
can sit on a hotbar - Salted Earth - until, around where it lands, at least one enemy has been within its effect range
for the last GCD and no fewer living enemies are within it than were at the start of that GCD, no enemy out of combat
stands within it or, in a duty that is not a field operation, within a party tank's area attack reach, and none of those
within it or at a tank came into combat within that GCD. Governed by the new setting
`DamageAreasWhereEnemiesStay` ("Lay damage areas only where the enemies stay", on by default). `CustomRotation.DamageAreaSettled(IBaseAction area, IBattleChara?
centre = null)` is new and protected for rotations that decide such an area elsewhere: `NIN_Reborn` asks it when the
mudras for Doton begin, `SMN_Reborn` before Slipstream while Emerald Rites are left. `ActionTooltip.LeavesDamageArea`
and `ActionTooltip.TryStatedDuration` are new (internal); `NinjaRotation` and `TraitDurations` read the stated duration
through the latter.

### RotationSolver.Basic: Liturgy of the Bell into a series of hits

`WhiteMageRotation.LiturgyTriggersLeft` is new and protected: the triggers a bell laid now would still collect from an
enemy attack hitting the player and another party member in a series, learned per action in `HitSeriesOnPlayer.json`.
`WHM_Reborn` gains two sub-options of its multihit limit, both on.

### Behaviour change in RotationSolver.Basic: the area table rates a series of hits

A listed area cast that lands again within its own cast time adds its shares per member; the table stores the highest
sum, at most a whole maximum HP. Readers of `HostileCastingAreaPotential` and `DataCenter.AnnouncedAreaShare` see the
larger figure for such casts.

### Behaviour change in RotationSolver.Basic: a melee's dash at the end of a countdown

`CustomRotation.PullGapCloser(float remainTime, IBaseAction dash, IBaseAction reach, out IAction? act)` is new and
protected: in a countdown's last half second it uses `dash` when the hard target is an enemy beyond the range of
`reach`, and only if the dash goes to that target. Governed by the new setting `PullGapCloser` ("Dash to the target at
the end of the countdown when out of melee range", on by default). `MNK_Reborn` now uses Thunderclap through it - no
longer in range, no longer to a party focus target -, and `VPR_Reborn` (Slither) and `DRG_Reborn` (Winged Glide) gain
a `CountDownAction` that does the same.

### RotationSolver.Basic: the Ninja weighs its area actions

`NinjaRotation` gains three protected members: `HellfrogOutdamagesBhavacakra(int targets)` (Meisui's raise included),
`GokaOutdamagesHyosho(bool fallback)` (counts the enemies Goka Mekkyaku reaches) and `DotonOutlived` (the hostiles'
average time to kill against Doton's duration). Hellfrog Medium and Deathfrog Medium default to an AoE count of two.
`NIN_Reborn` asks all three.

### Behaviour change in RotationSolver.Basic: Foul's AoE count is two

`BlackMageRotation`'s Foul now defaults to an AoE count of two instead of three: on two enemies it out-damages
Xenoglossy at level 100. A rotation that calls `FoulPvE.CanUse` before Xenoglossy uses it on two enemies; the two
bundled Black Mage rotations also compare the tooltips' potencies before they do.

### RotationSolver.Basic: the Machinist weighs Auto Crossbow against Blazing Shot

`MachinistRotation.AutoCrossbowOutdamagesBlazingShot(int coneTargets)` is new and protected: true when Auto Crossbow on
that many enemies deals more than Blazing Shot (Heat Blast below its level) with the recast it takes off Double Check
and Checkmate (Gauss Round and Ricochet), reaching as many enemies as their own target selection finds. The figures
come from the tooltips at the synced level; where one cannot be read it answers true. `MCH_Reborn` asks it after
`AutoCrossbowPvE.CanUse`.

### Behaviour change in RotationSolver.Basic: `DataCenter.DPSTaken` counts only hits that did damage

The damage record behind `DataCenter.DPSTaken` no longer takes a zero for every enemy action that missed the player. Its
span runs from the first to the last damaging hit within five seconds, so the rate reads higher where misses used to
widen it; in a large party the fixed-size record now covers more than a few seconds.

### RotationSolver.Basic: tanks spread Reprisal and the party tool over area attacks

`CustomRotation.TankAreaDefenseStretched(params IBaseAction[] partyTools)` is new and protected: true while Reprisal or
one of the given party tools still works, with "Spread Reprisal and the party mitigation over a run of area attacks"
on and no member in danger. The four tank rotations ask it before Reprisal and their party tool.
`AreaDefenseStretched` now ends a stretch once the trigger's effect is gone from the player - a beneficial status named
like the action, a GCD after the press -, instead of always after the duration its text states: a barrier used up, Liturgy
of the Bell released by its second press. An action without such a status, Reprisal on the enemy, keeps its duration;
`SingleDefenseStretched` is unchanged.

### Behaviour change in RotationSolver.Basic: an enemy's cast is stopped by the job's stun first, and what sleeps show is kept

The healers' and casters' stop of an enemy cast (`Configs.SleepToStopAreaCasts`, name unchanged) now also covers casts
the game marks interruptible, and asks the job first: `CustomRotation.StopEnemyCastByJob` is new and protected virtual,
and `WhiteMageRotation` overrides it with Holy or Holy III. `CustomRotation.AreaReachesNewMob` is new: whether an area
action would reach an enemy that is not fighting yet while `Configs.NoNewHostiles` is on.

`SleepInterruptWatch` keeps what it learns over every session, in three learned tables beside the area table, and works
out its conclusions from them at each decision. New public members: `IsCastWorthStopping` (any stop), `IsCastToStop`
(a sleep), `IsUnstoppable` and `LandingMargin`. `CanStillBeSlept` also refuses an enemy of a kind that resisted, an enemy slept as often in this fight
as its kind takes, and one a sleep has just landed on. `IsAreaCastToStop` refuses an action stored as unstoppable
instead of one that went off this session.

### Behaviour change in RotationSolver.Basic: a boss's invisible helpers are read as the enemy side

The enemy-side recognition behind the effect handler and `DataCenter.AreaCasters` takes battle NPCs of sub kind 11, the
kind BossModReborn calls Helper. A derived rotation reading `DataCenter.AreaCasters` sees their casts.

### Behaviour change in RotationSolver.Basic: `InterruptDelay` and `ProvokeDelay` default to no delay

Both settings are read again (the target update applies them before choosing `DataCenter.InterruptTarget` and
`DataCenter.ProvokeTarget`); their defaults change from 0.5–1 s to 0–0 s. A configuration saved earlier keeps its value.

### RotationSolver.Basic: the enemy mitigation debuffs' duration comes from the game

`CustomRotation.MitigationDebuffDurationOf(params StatusID[])` is new: the duration at the player's synced level of the
debuff the statuses belong to, read through `DefensiveValues.DurationOf` of the action that lays them.
`MitigationDebuffDuration` stays and returns Reprisal's; it no longer carries the 10 s / 15 s from level 98 written in.

### Behaviour change in RotationSolver.Basic: a marker on a party member keeps the default window

`VfxNewData.Duration` is the remaining cast time of the figure an effect sits on only when that figure is on the enemy
side; for a party member or another player it is zero, so `DataCenter.VfxDataQueue` keeps the effect for the default
window. Before, a marker on a member who was casting lasted only for the rest of that member's own cast. A derived
rotation reading the queue sees such markers for the full window.

## 7.5.7.6+wsh1

### Behaviour change in RotationSolver.Basic: tankbuster targets follow whom a tankbuster is aimed at

`TargetType.Tankbuster` picks, among the action's own candidates, a member a known tankbuster is aimed at - a
tankbuster marker on him, a cast at him of a listed or measured tankbuster, or for the player BossModReborn's mask -,
the player first. It used to read only the marker list, which for a tank held only a marker on himself, and fell back
to a list entry the action could not take. `TargetType.BeAttacked`, which the single-target and area defence set for
every friendly action without its own target, narrows to such a member when one is among the candidates; otherwise it
chooses as before. Under `Configs.HoldMitigationUnderInvulnerability` both leave out a member who takes every
tankbuster aimed at him under Hallowed Ground or Superbolide. A derived rotation whose friendly single-target
mitigation goes through these target types now puts it on the tankbuster's target. `CustomRotation.HelpTankbusterTarget`
is new: an action on another member a tankbuster is aimed at, never on the player.

### Added to RotationSolver.Basic: a sleep on an enemy's area cast (experimental)

The GCD path of a healer or caster puts Repose or Sleep on an enemy that is not a boss and casts an area attack
reaching the party, while enough of the cast is left, under `Configs.SleepToStopAreaCasts` (on by default). It runs
before dispel, provoke, raise and heal; a derived rotation that wants the GCD for something else can switch the
option off. `SleepInterruptWatch` is new and public: what such a sleep did, which enemy kinds resisted and which casts
went on. `JobFilterType.Sleep` is appended to the enum.

### Removed upstream in RotationSolver.Basic: members folded into upstream's 7.5.7.5 rework

Upstream 7.5.7.5 (merged into this fork on 22.10.2026) removed these public members; the fork passes the removal on.
A derived rotation that uses one of them no longer compiles.

- `BaseAction.AnimationLockTime`, `ActionHelper.AnimationLockTime` and `ActionManagerHelper.AnimationLock` - read
  `Player.AnimationLock` (ECommons) or `DataCenter.AnimationLock` instead.
- `DataCenter.DistanceToPet` is `ObjectHelper.DistanceToPet` now.
- `OtherConfiguration.Init` - `InitAsync` is the entry point.
- `ConfigurationHelper.BadStatusAbility` and `BadStatusGCD`, `DataCenter.BMRDebugTimelineWalk`, and the constants
  `Service.AUTOCOMMAND` and `OFFCOMMAND`, without replacement.
- `ActionManagerEx.UpdateTweaks`, `UseActionWithTweaks` and `UseActionLocationWithTweaks`, and the struct
  `OffsetDelay`. The animation lock and cooldown delay tweaks now hook the client's action manager, so they apply to
  every action, whoever uses it; an ordinary `ActionManager.UseAction` is enough.
- `ActionConfig.GCDSingleHeal` is `ActionSetting.GCDSingleHeal` now: set it in the action's `Modify…` method rather
  than through `CreateConfig`. Saved action settings that still carry the key load as before - the serializer ignores
  it.
- `TargetHelper.GetTargetsByCastAndEffect` and both `GetTargetsUsableByAction` overloads - use `GetTargetsByRange`.
- The 30 encounter immunity extensions on `ObjectHelper` (`IsYmirImmune`, `IsM9SavageImmune`, `IsTOPImmune` and the
  rest) - `ObjectHelper.IsSpecialImmune` answers for all of them - and `ObjectHelper.IsBroPriority`, the M10S target
  priority, which the target selection now reads internally.

`TargetType.Capture`, also removed upstream, stays in this fork, unused: without it the value of `TargetType.TankSwap`
after it would shift for a rotation built against this package.

### Behaviour change in RotationSolver.Basic: `DataCenter.AnyLivingRaiser` counts the alliance under `AllOutOfDuty`

Since upstream 7.5.7.5 `DataCenter.AllianceMembers` holds the alliance whatever `RaiseType` is set, and strangers
outside a duty are kept apart. `AnyLivingRaiser` left `RaiseType.AllOutOfDuty` out because the list held them; under
that mode it now counts living alliance raisers as it does under `RaiseType.All`. A derived rotation that holds a hard
cast or a Phoenix Down on it waits for them as well.

## 7.5.7.3+wsh1

### Dependency: ECommons 3.2.1.26

RotationSolver.Basic now references ECommons 3.2.1.26. It reads the action type of an effect header as the one
byte the game gives it; up to 3.2.1.25 it read four bytes, and an item used with a target came through
`ActionEffectSet` as an action of the same number. A rotation built against RotationSolver.Basic needs ECommons
3.2.1.26 or later.

### Behaviour change: a damage over time chooses its target by HP, then by expiry

`ActionTargetInfo.FindTarget` now orders the candidates of a damage-over-time action itself: the one whose own
damage over time runs out first, a missing one counting as run out, and among equals the one with the most HP. The
targeting type (`DataCenter.TargetingType`, by default "Low HP") no longer decides there. It applies only where the
status check chose the candidates and no target override or command is given; `Configs.DotTargetByHpThenExpiry`
switches it off.

### Behaviour change: `TargetFilter.GetDeath` leaves out the dead someone else is raising

`GetDeath` now also skips a dead member another player is casting a raise on at that moment, recognised by the
action's `DeadTargetBehaviour`. The body was a candidate until the `Raise` status landed, which made two healers
cast on it. A rotation that picks its raise target through `GetDeath` or `DataCenter.DeathTarget` leaves such a
body to the other caster. `GetDeath` also leaves out a body carrying `Raise_1140`, the second id of the Raise
status, through the new `StatusHelper.RaiseStatus`.

### Behaviour change: the area heal flags rise ahead of an announced area hit only when it endangers someone

`AutoStatus.HealAreaAbility` and `AutoStatus.HealAreaSpell` used to rise before an announced, measured area hit
whenever it would push anyone below the area heal thresholds, which a raidwide of a quarter or a third of the
health did from full health. They now rise ahead of it only when it would leave an unprotected member at or below
`HealthForDyingTanks` with health still missing (`DataCenter.AnnouncedHitCallsForHealFirst`); otherwise the flags
follow the health after the hit. A rotation that heals on these flags heals after such a hit, not before it.
`CustomRotation.HealForResourceWaitsForAreaHit` is new: a heal spent only against a resource overflow can ask it
to wait until an announced area hit has landed.

### Behaviour change in RotationSolver.Basic: `CustomRotation.TankbusterOnMe` asks whom BossModReborn's tankbuster hits

`TankbusterOnMe` was true for every tankbuster BossModReborn predicted inside the mitigation window, whoever it
targeted. It now counts a prediction only when it reaches the player: BossModReborn's mask names him, or, without a
mask for that event, the player is a tank or the party has no living tank. A cast at the player or a tankbuster
marker on him counts as before. A derived rotation that spent a self-defence on `TankbusterOnMe` no longer does so
for a tankbuster on the other tank. The signature is unchanged.

### Behaviour change in RotationSolver.Basic: `DefensiveValues` reads four more mitigation phrasings

The generator now reads a mitigation that names its bearer ahead of "damage taken" ("Reduces target party member's
damage taken by 10%", "Reduces target's damage taken by 10%"), the one-hit form ("Reduces the amount of damage taken by
the next attack"), and a mitigation of one damage type ("Reduces magic damage taken by 10%"), carried as
`SelfPhysical`/`SelfMagical` with the other type at 0. `ByActionId` and `MitigationByStatusId` gain Intervention,
Third Eye, Taurochole, Magick Barrier, Fey Illumination and their statuses, among others. `DurationOf` for Tengentsu is
now 4 s, the duration of its own reduction, where it gave the 9 s of Tengentsu's Foresight; Lost Font of Magic and Lost
Font of Power give 15 s instead of 30 s for the same reason. No signature changes.

### Added to RotationSolver.Basic: trait-set damage reductions in `DefensiveValues`; statuses rated by their own text

`DefensiveValues.For` now gives the share a trait sets where the effect text leaves it blank - Troubadour, Tactician and
Shield Samba, 15 % from level 98 - read in the game first and from the new `TraitMitigationByActionId` otherwise
(`TraitShareOf`). `DefensiveValues.TryStatus` answers for a status from `MitigationByStatusId` or, for those three
actions' statuses (`TraitMitigatingActionByStatusId`), from the trait. `MitigationByStatusId` and
`MitigatingStatusesByActionId` now hold only statuses whose own text states a reduction or a raised maximum HP; a
status that merely shares an action's name (Temperance's heal over time, Aquaveil's barrier, Nebula's reflection, an
older form of the action) no longer carries its figure. A derived rotation that read those statuses as the mitigation
standing no longer does. No signature changes.

## 7.5.7.1+wsh1

### Added to RotationSolver.Basic: `AttackType.Shot` and `DefensiveValues.MitigationByStatusId`

`AttackType` gains `Shot = 4`, the game's AttackType row 4 (physical), which `ActionBasicInfo.AttackType`
already produced as an unnamed value. `DefensiveValues.MitigationByStatusId` maps a status to the mitigation
the action that grants it states in its effect text. Both are additive; no ordinal changed.

### Added to RotationSolver.Basic: `DefensiveValues.MitigatingStatusesByActionId`

`DefensiveValues.MitigatingStatusesByActionId` maps a defensive action to the statuses its effect text is tied
to, so a reader can tell whether that mitigation already stands. Additive.

A tank's `CanUse` now returns false for any action that carries a mitigation or barrier figure
(`DefensiveValues`), targets the player and is not part of the current tankbuster plan, while a plan for a measured
tankbuster runs or Hallowed Ground or Superbolide covers the coming hit (option "Spend only the mitigation a
measured tankbuster needs", on by default). This holds in every method of a derived rotation, not only the defence
methods; the heal paths stay free, inside `DefenseAreaAbility`/`DefenseAreaGCD` actions with an effect radius stay
free, and a commanded action is never held. `TankbusterTable.PredictedShare` and `MitigationFactor` are internal
and gained an optional horizon.

### Added to RotationSolver.Basic: `CustomRotation.Invulnerability`

`protected virtual IBaseAction? Invulnerability`, null by default; the four tank base rotations return
Hallowed Ground, Holmgang, Living Dead and Superbolide. The tank-swap rule reads it to know whether the
invulnerability could still save the player. A derived tank rotation built on its job's base class inherits
the right value; one that derives from `CustomRotation` directly can override it. `TargetType` gains
`TankSwap` at the end, so existing ordinals are unchanged.

### Removed upstream in RotationSolver.Basic: the cooldown window and the package

Both came with upstream's UI rework (merged into this fork on 04.10.2026); the fork passes them on
unchanged.

- **Removed** `IAction.IsOnCooldownWindow`, together with `ActionConfig.IsOnCooldownWindow`,
  `ItemConfig.IsOnCooldownWindow` and the implementations on `BaseAction` and `BaseItem`. The
  cooldown window they configured is gone. A derived rotation that reads or sets the property no
  longer compiles; one that implements `IAction` itself loses a member it no longer has to provide.
  Saved action settings that still carry the key load as before - the serializer ignores it.
- **No package any more.** `RotationSolver.Basic` is `IsPackable=false`, so no `.nupkg` is built
  and the pre-release label described above has nothing to label at present. Compile against
  `RotationSolver.Basic.dll` from the plugin's `latest.zip`.

### Renamed upstream in RotationSolver.Basic: `CanBeHealed`

Upstream 7.5.7.1 renamed `StatusHelper.NoNeedHealingInvuln(this IBattleChara)` to `CanBeHealed` and
`StatusHelper.PlayerNoNeedHealingInvuln()` to `PlayerCanBeHealed()`; the fork passes the rename on. The meaning
is unchanged - true while no invulnerability lasts beyond two GCDs, so also when none is up at all - and the new
name reads the way the method answers. A derived rotation that calls the old name no longer compiles; replace it
by the new one without inverting anything. A caller that negated the old name because it read "needs no healing"
was picking the protected members: read the call again rather than keep the negation.

### Behaviour change in RotationSolver.Basic: `DataCenter.DefaultGCDTotal` between GCDs

Between GCDs - out of range, between pulls, before the first GCD of a fight - the property returned 0, because
the game reports the GCD group's total only while its timer runs. It now returns the last length the game
reported, and before the first GCD the adjusted recast of a weaponskill. The signature is unchanged. Code that
took 0 to mean "no GCD is running" has to ask `DefaultGCDRemain` or the recast timer instead; code that divides
by it or measures windows in GCDs now gets a length where it used to get 0.

## 7.5.6.9+wsh1

### Behaviour change in RotationSolver.Basic: the raise dispatch

No signature changed, but a derived rotation that relies on the raise path sees different actions
come out of it.

- `CustomRotation.RaiseSpell` no longer hands **Swiftcast** back from the GCD path. It reports the
  raise itself and lets the ability path weave the instant in front of it. The old form picked
  Swiftcast only while `WeaponRemain <= 0.5f`, which is exactly the window
  `RSCommands_Actions.DoAction` refuses every ability in — and `WeaponRemain` is
  `DefaultGCDRemain`, so the two conditions excluded one another. The action reached the preview
  window and was never cast. A rotation that overrode nothing is fixed by this; one that reads the
  GCD path's output expecting an ability there will now see a GCD.
- The Swiftcast weave in `EmergencyAbility` matches against the job's own `Raise` instead of the
  four-id list `RaisePvE, EgeiroPvE, ResurrectionPvE, AscendPvE`. Red Mage's Verraise and Blue
  Mage's Angel Whisper were missing from that list and now weave like the rest. A derived rotation
  that sets `Raise` gets the weave automatically; one that raises with an action it does not
  declare as `Raise` loses it, and should declare it.
- The hard cast branches ask whether Swiftcast is still coming for the raise instead of whether it
  is in recovery. With `RaisePlayerBySwift` off, nothing ever spent Swiftcast on a raise, so it
  never entered recovery, so the hard cast branch never fired either and nothing was raised at all
  — although the setting only promises not to spend Swiftcast on raises.

Documented in `docs/rotation-flow/11-raise-dispatch.md`. `.github/scripts/audit/scan17.py` guards
the class in CI: it reads the ability window out of the execution gate and fails when the GCD path
picks an ability inside it.

### Changed in RotationSolver.Basic

`StatusHelper.NoNeedHealingStatus` still exists with the same signature, but its contents changed,
so a derived rotation reading it sees different behaviour without any compile error to warn it.

- **Removed** `HpRecoveryDown` and `Mounted`. Neither is an invulnerability: the first only reduces
  incoming healing, the second nullifies HP recovery outright. Anything asking this list "can the
  bearer be killed right now" was getting a wrong answer for both. `Mounted` moved to the new
  `StatusHelper.HealingIneffectiveStatus`, which is what the target selection excludes.
- **Added** `HallowedGround`, `HallowedGround_1302` and `UndeadRebirth`. The first two were simply
  missing, so paladins were treated as unprotected; the third is the success phase of Living Dead.
- **Added** `StatusHelper.DeathTriggeredStatus` and `HealingIneffectiveStatus` as separate lists,
  plus `InDeathTriggerWindow`/`PlayerInDeathTriggerWindow`. All additive.
- **Added** `CustomRotation.TankbusterOnMe` — a tankbuster landing on the player, either detected
  (lock-on VFX or an action from the learned list) or predicted by BMR inside the mitigation window.
  Additive. It deliberately excludes `IsHostileCastingToTank`, which counts any enemy casting at its
  own target and therefore fires on ordinary trash casts for whoever holds the pull.
- **Added** `CustomRotation.HasMajorMitigation` (`protected static`), which reads
  `StatusHelper.RampartStatus` on the player. It names the condition under which an absorbing
  barrier is wasted in a pull: a big mitigation running alongside it drops the incoming damage below
  the rate that would spend the barrier. Additive.

A rotation that reads `NoNeedHealingStatus` to decide whether to skip a heal keeps working; one
that relied on `HpRecoveryDown` or `Mounted` being in there has to name them itself now.

`StatusHelper.ShieldStatus` grew from 22 ids to 60, again without a signature change. The list
decides, through `HasSurvivingShield` and `GetEffectiveHpPercent`, whether a shield counts toward a
target's effective health; an id that is missing inverts the answer rather than blurring it, because
`WillStatusEnd` reports an absent status as ending. Added were the 21 missing siblings of ids
already listed, Celestial Intersection, and the barriers whose PvE action creates one: Shake It Off,
Seraphic Veil, Neutral Sect, The Spire, Improvised Finish, Divine Caress, plus the Occult Crescent
party barriers. A derived rotation that reads the list sees more ids and therefore fewer targets
counted as unshielded.

`StatusHelper.RampartStatus` and `StatusHelper.ReprisalStatus` gained ids the same way, again
without a signature change, after `.github/scripts/audit/scan14.py` asked the sibling question of
every list rather than of the barriers alone.

- `RampartStatus` **added** `Rampart_1191`, `Rampart_1978`, `Rampart_4168` and
  `HallowedGround_1302`. `Rampart_1978` is the form a tank carries from level 94, so the most
  common mitigation in the game was invisible to every reader of the list — including the
  `StatusProvide` staggering that keeps Shadow Wall and Shadowed Vigil off a running Rampart.
- `ReprisalStatus` **added** `Reprisal_2101`, the form Enhanced Reprisal upgrades into at level 98
  (15% for 15s). `ReprisalPvE` carries the list as `TargetStatusProvide`, so the guard against
  re-applying the debuff never saw it on an end-game tank's target.

Both are inclusions, not removals: a derived rotation reading either list gets `true` in states
where it previously got `false`, and nothing that used to match stops matching.

- **Added** `StatusHelper.SlowStatus`, all twelve ids the game files under that display name,
  Slow+ included. Additive. Its effect text names the auto-attack delay alongside cast and recast
  time, which is what makes a slowed pack a throttled damage stream rather than a caster nuisance —
  the reason a rule can read it at all.
- **Added** `CustomRotation.SurveyHostileStatus(float, StatusID[], out int)` (`protected static`),
  a plain "how many hostiles in radius carry one of these" counter. Additive, and deliberately
  separate from `SurveyStuns`, which carries stun-specific reasoning (resistance, headroom) that no
  other effect needs.
- **Added** `StatusHelper.FullAbsorbRewardStatus`, holding The Blackest Night alone. Additive, and
  deliberately not a subset of `ShieldStatus` for callers to filter: it answers a different
  question. Every other barrier is pure protection, where an unspent remainder is a good outcome;
  this one grants Dark Arts only when the barrier is absorbed in full, so letting it expire wastes
  its cost. A rotation that would otherwise stop the damage stream — the white mage's Holy stun is
  the first caller — needs that distinction, not "is any shield up".

### Removed from RotationSolver.Basic

Both members were part of the shipped `7.5.5.41+wsh1` package. Code that overrides or reads them no
longer compiles; stored user configuration is unaffected, because Dalamud skips members it does not
recognise when deserialising.

- `CustomRotation.HasHostileCountAoeMitigation` (`public virtual bool`). Setting it kept
  `AutoStatus.DefenseArea` raised for the whole of any pull with four or more enemies in range, and
  that flag opens a job's entire defensive chain rather than the one sustain line it was named for.
  Mitigation now needs a detected area cast or a predicted raidwide again, which left the flag
  without readers. There is no replacement to migrate to. The declaration in `ICustomRotation` went
  with it, but that one was `internal` and never part of the package surface.
- `ActionConfig.ShouldCheckTargetStatus`. It had no UI and no setter, so it stayed at its default of
  `true` and made `ShouldCheckStatus` — the checkbox users actually see — unable to take effect. The
  per-action status check now runs off `ShouldCheckStatus` on both the player and the target side.
