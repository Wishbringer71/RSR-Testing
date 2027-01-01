# Rotations.Ranged.Bard

<!-- Written by function_docs.py; changes here are overwritten. -->

Basisklasse des Jobs Bard mit seinen Aktionen und die Rotationen für ihn.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

## BardRotation.SongTrack

One of None = 0, MagesBallad = 1, ArmysPaeon = 2, WanderersMinuet = 3. (abgeleitet)

[BardRotation.cs](../../RotationSolver/Rotations/Ranged/Bard/BardRotation.cs)

## BRD_DefaultPvP

Defines the default PvP rotation of the Bard: its options, abilities and GCDs. This part puts The Warden's Paean ahead of an affliction under single-target defence. (beschrieben)

[BRD_Default.PVP.Defense.cs](../../RotationSolver/Rotations/Ranged/Bard/BRD_Default.PVP.Defense.cs) · [BRD_Default.PVP.cs](../../RotationSolver/Rotations/Ranged/Bard/BRD_Default.PVP.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AttackAbility(IAction, out IAction?) | As CustomRotation.AttackAbility: The ability that attacks an enemy. Asks in this order, each under conditions of its own: RepellingShotPvP, SilentNocturnePvP, EagleEyeShotPvP, EncoreOfLightPvP, base.AttackAbility(). | Auszug |
| DefenseSingleAbility(IAction, out IAction?) | = PaeanAhead(out action) \|\| base.DefenseSingleAbility(nextGCD, out action) | abgeleitet |
| EmergencyAbility(IAction, out IAction?) | As CustomRotation.EmergencyAbility: Determines if an emergency ability can be used. Asks in this order, each under conditions of its own: TheWardensPaeanPvP, PurifyPvP, BraveryPvP, DervishPvP, base.EmergencyAbility(). | Auszug |
| EmergencyGCD(IAction?, out IAction?) | As CustomRotation.EmergencyGCD: Attempts to use the Emergency GCD action. Asks in this order, each under conditions of its own: TheWardensPaeanPvP, PurifyPvP, base.EmergencyGCD(). | Auszug |
| GeneralGCD(out IAction?) | As CustomRotation.GeneralGCD: Attempts to use the General GCD action. Asks in this order, each under conditions of its own: ApexArrowPvP, HarmonicArrowPays(), PitchPerfectPvP, BlastArrowPvP, ApexArrowPvP, PowerfulShotPvP, base.GeneralGCD(). | Auszug |

## BRD_Reborn

Rotation "Reborn", a BardRotation. (abgeleitet)

[BRD_Reborn.Dots.cs](../../RotationSolver/Rotations/Ranged/Bard/BRD_Reborn.Dots.cs) · [BRD_Reborn.Universal.cs](../../RotationSolver/Rotations/Ranged/Bard/BRD_Reborn.Universal.cs) · [BRD_Reborn.cs](../../RotationSolver/Rotations/Ranged/Bard/BRD_Reborn.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| ARMYRemainTime | = SongDuration(ArmysPaeonPvE) - ARMYTime | abgeleitet |
| AttackAbility(IAction, out IAction?) | As CustomRotation.AttackAbility: The ability that attacks an enemy. | Auszug |
| BetterBloodletterLogic(out IAction?) | Spends Bloodletter charges, the last included, only while the own burst buffs run. Asked in the order Rain of Death, Heartbreak Shot, Bloodletter, so a pack that meets Rain of Death's target count takes the area hit. | beschrieben |
| BiteBeatsArea(IBaseAction, out IAction?) | Gives the bite when its target does not carry it yet and it brings more than Ladonsbite or Quick Nock would on everything they hit. False on a target the boss-only option excludes, and when either action cannot be used. | beschrieben |
| BiteLiesOrNeverComes(IBaseAction, IBaseAction, StatusID\[\]) | Whether the burst has to wait for this bite no longer: it lies on the target, or RSR never lays it, switched off or not learned (concept 14, "Alle Jobs: warten auf eine Aktion, die RSR nicht drückt", A1858). | beschrieben |
| BurstMedicineWindow | = InBurstStatus | abgeleitet |
| CanUseApexArrow(out IAction) | Decides when Apex Arrow goes. | beschrieben |
| ComesByNextGcd(IBaseAction) | = Presses(song) && (!InCombat \|\| (song.Cooldown.IsCoolingDown && song.Cooldown.WillHaveOneChargeGCD())) | abgeleitet |
| CountDownAction(float) | Defines logic for actions to take during the countdown before combat starts. | **verlässlich** |
| DefenseAreaAbility(IAction, out IAction?) | As CustomRotation.DefenseAreaAbility: The ability that defends an area. Asks in this order, each under conditions of its own: RefreshBeforeHit(), TroubadourPvE, base.DefenseAreaAbility(). | Auszug |
| DefenseSingleAbility(IAction, out IAction?) | As CustomRotation.DefenseSingleAbility: The ability that defends a single character. Asks in this order, each under conditions of its own: RefreshBeforeHit(), TroubadourPvE, base.DefenseSingleAbility(). | Auszug |
| DispelAbility(IAction, out IAction?) | As CustomRotation.DispelAbility: Determines if a dispel ability can be used. Asks in this order, each under conditions of its own: TheWardensPaeanPvE, base.DispelAbility(). | Auszug |
| DotGoesBeforeArea(out IAction?) | A bite that is not on its target yet, ahead of the area attack where it brings more until the enemy falls: behind it, no boss with adds ever got one (concept 03, "Fälliger DoT vor dem Flächenzauber", A1465). | 1× bestätigt |
| DotsReadyForBurst | Both bites where they are laid at all; a pack and an enemy the settings leave out get none (concept 01, A1603). | beschrieben |
| EmergencyAbility(IAction, out IAction?) | As CustomRotation.EmergencyAbility: Determines if an emergency ability can be used. Asks in this order, each under conditions of its own: TheWardensPaeanPvE, base.EmergencyAbility(), BarragePvE, base.EmergencyAbility(). | Auszug |
| FillerArea | The area attack that fills a GCD on a pack at this level: what a damage over time there displaces. | beschrieben |
| GeneralAbility(IAction, out IAction?) | As CustomRotation.GeneralAbility: The ability that can be used anywhere. Asks in this order, each under conditions of its own: base.GeneralAbility(), TrySongTrackAction(), TryOpeningSong(), base.GeneralAbility(). | Auszug |
| GeneralGCD(out IAction?) | As CustomRotation.GeneralGCD: Attempts to use the General GCD action. | Auszug |
| GetNextSongTrack(SongTrack) | Returns the song that follows in the configured order of FirstSong, SecondSong and ThirdSong; any song that is neither first nor second leads back to FirstSong. | beschrieben |
| HasHawksEye | The game's Hawk's Eye, where RSR presses Refulgent Arrow or, before it is learned, Straight Shot: switched off, it stands its whole time and would keep Burst Shot back (concept 14, "Alle Jobs: warten auf eine Aktion, die RSR nicht drückt" … | beschrieben |
| HealSingleAbility(IAction, out IAction?) | As CustomRotation.HealSingleAbility: The ability that heals a single character. Asks in this order, each under conditions of its own: NaturesMinnePvE, SecondWindPvE, base.HealSingleAbility(). | Auszug |
| InBurstStatus | Every buff that comes at all is up: one not learned, switched off or held with the burst is not waited for (concept 14, A1858). | beschrieben |
| MAGERemainTime | = SongDuration(MagesBalladPvE) - MAGETime | abgeleitet |
| MoveBackAbility(IAction, out IAction?) | As CustomRotation.MoveBackAbility: The ability that makes the character move back. Asks in this order, each under conditions of its own: RepellingShotPvE, base.MoveBackAbility(). | Auszug |
| OpenerDots | = InCombat && CombatElapsedLess(7.5f) | abgeleitet |
| SongIsNear | Whether no song plays and one this rotation presses comes back by the next GCD; before the fight any of them will do. | beschrieben |
| SongTrackToSong(SongTrack) | Converts the configured song choice to the gauge's Song value; Song.None for an unknown choice. | beschrieben |
| TryOpeningSong(out IAction?) | Starts a song in combat while none plays: the first available of the player's first, second and third song. | beschrieben |
| TrySongTrackAction(SongTrack, out IAction?) | Turns an entry of the song order into its action: The Wanderer's Minuet, Mage's Ballad or Army's Paeon. False when that song cannot be sung now. | beschrieben |
| WANDRemainTime | The time left in a song when the next one starts: its duration from the game, less the uptime set above. | 1× bestätigt |

## ChurinBRD.ChurinBRDPotions

BRD-specific potion manager that extends base potion logic with job-specific conditions. (1× bestätigt)

[ChurinBRD.cs](../../RotationSolver/Rotations/Ranged/Bard/ChurinBRD.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| IsConditionMet() | Tells whether the fight stands where a tincture is wanted. | beschrieben |
| IsTimingValid(float) | Tells whether a tincture set for this combat time (seconds) may go now: from that time on for 59 s. | beschrieben |

## ChurinBRD.SongTiming

One of Standard, AdjustedStandard, Cycle369, Custom. (abgeleitet)

[ChurinBRD.cs](../../RotationSolver/Rotations/Ranged/Bard/ChurinBRD.cs)

## ChurinBRD.WandererWeave

One of Early, Late. (abgeleitet)

[ChurinBRD.cs](../../RotationSolver/Rotations/Ranged/Bard/ChurinBRD.cs)
