# Rotations.Magical.BlackMage.BLM_Reborn

<!-- Written by function_docs.py; changes here are overwritten. -->

Ein Typ aus Rotations.Magical.BlackMage.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

## BLM_Reborn

Rotation "Reborn", a BlackMageRotation. (abgeleitet)

[BLM_Reborn.Pause.cs](../../RotationSolver/Rotations/Magical/BlackMage/BLM_Reborn.Pause.cs) · [BLM_Reborn.Retrace.cs](../../RotationSolver/Rotations/Magical/BlackMage/BLM_Reborn.Retrace.cs) · [BLM_Reborn.Universal.cs](../../RotationSolver/Rotations/Magical/BlackMage/BLM_Reborn.Universal.cs) · [BLM_Reborn.cs](../../RotationSolver/Rotations/Magical/BlackMage/BLM_Reborn.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AoeTargetCount | = \_cachedAoeTargetCount | abgeleitet |
| AttackAbility(IAction, out IAction?) | As CustomRotation.AttackAbility: The ability that attacks an enemy. Asks in this order, each under conditions of its own: AmplifierPvE, LeyLinesPvE, RetracePvE, LucidDreamingPvE, base.AttackAbility(). | Auszug |
| BurstMedicineWindow | True while the player is in Astral Fire and a raid buff window, Ley Lines or the first 10 s of the fight run, except when Ley Lines can still go in the same weave, which then go first. | beschrieben |
| CanBridgeDoubleFlareStarViaManafont | True when Manafont is ready and the current MP reach five Astral Soul stacks, so that its refill completes the Flare Star. False at the opener's Despair-before-Manafont point and once Flare Star is earned. | beschrieben |
| CanCastMoreFireST | True while the single-target fire phase still has a cast to make with the current MP: a pending Flare Star, Fire IV, Flare, Paradox or Despair, or Fire at low level. | beschrieben |
| CanReachDoubleFlareStarPostManafont | = CanUseFlareStar && AstralSoulStacks \> 0 && AstralSoulStacks \< 6 && CurrentMp \>= (uint)MpForFireIvs(12 - AstralSoulStacks, UmbralHearts) | abgeleitet |
| CanReachFlareStarViaFireIvST | = CanUseFlareStar && (AstralSoulStacks \>= 6 \|\| CurrentMp \>= (uint)MpForFireIvs(6 - AstralSoulStacks, UmbralHearts) \|\| CanBridgeDoubleFlareStarViaManafont) | abgeleitet |
| CanReachFlareStarViaFlareST | True when Flare Star is out of reach with Fire IV alone but the MP suffice for Fire IV up to three Astral Soul stacks plus one Flare. | beschrieben |
| CanUseFlareStar | = FlareStarPvE.EnoughLevel && Service.Config.AoEType != ConfigTypes.AoEType.Off | abgeleitet |
| CountDownAction(float) | Returns the pre-pull action by the seconds left: burst medicine just before the opening cast, then, if the setting is on, Fire III or at low level Fire timed to land at the pull; else the base's choice. | beschrieben |
| DefenseAreaAbility(IAction, out IAction?) | As CustomRotation.DefenseAreaAbility: The ability that defends an area. Asks in this order, each under conditions of its own: UseAddle(), ManawardPvE, base.DefenseAreaAbility(). | Auszug |
| DefenseSingleAbility(IAction, out IAction?) | As CustomRotation.DefenseSingleAbility: The ability that defends a single character. Asks in this order, each under conditions of its own: ManawardPvE, UseAddle(), base.DefenseSingleAbility(). | Auszug |
| DisplayRotationStatus() | Draws the rotation's own state as ImGui text: area target count, MP and gauge stacks, and which Flare Star, Paradox, Manafont and Transpose conditions hold. | beschrieben |
| EmergencyAbility(IAction, out IAction?) | As CustomRotation.EmergencyAbility: Determines if an emergency ability can be used. | Auszug |
| FireIvCost | = UmbralHearts \> 0 ? HeartFireIvCost : BaseFireIvCost | abgeleitet |
| GeneralAbility(IAction, out IAction?) | As CustomRotation.GeneralAbility: The ability that can be used anywhere. Asks in this order, each under conditions of its own: TriplecastPvE, SwiftcastPvE, RetracePvE, base.GeneralAbility(). | Auszug |
| GeneralGCD(out IAction?) | As CustomRotation.GeneralGCD: Attempts to use the General GCD action. | Auszug |
| GetAoeTargetCount(IBaseAction) | Returns the most enemies one cast of the area action could hit without pulling new ones; in manual mode counted around the current target only. With area actions limited in the settings it returns 1 or 0 for any hostile in range. | beschrieben |
| HasPendingFlareStar | = CanUseFlareStar && AstralSoulStacks \>= 6 | abgeleitet |
| IsAltFlarePreManafontDespair | True at the one point of the alternative Flare opener where Despair goes before Manafont: early in combat, Manafont ready, four Astral Soul stacks and MP for Despair but at most one full-cost Fire IV. | beschrieben |
| IsAoeMode | True when enough enemies stand together for the area rotation: 2 or 3, depending on the spells and traits known at the current level. | beschrieben |
| IsDowntimeReady | True during downtime: out of combat once enough seconds have passed since the last action, in combat once no hostile has been there for a while. | beschrieben |
| IsThunderAction(IAction) | True when the action is any spell of the Thunder line, single-target or area, in its adjusted form. | beschrieben |
| KeepsFirePhase | Whether the fire phase under way is worth more after a pause than the best preparation in Umbral Ice (concept 01, "BLM", A1464). | beschrieben |
| ManafontInPause(out IAction?) | Manafont in a pause in combat, once the fire phase has no MP left: full MP, three hearts and Paradox before the enemy is back, and no GCD spent on ice (concept 01, "BLM", A1464). | 1× bestätigt |
| ManafontReady | = WaitsFor(ManafontPvE) | abgeleitet |
| MaxPolyglotStacks | = EnhancedPolyglotIiTrait.EnoughLevel ? 3 : EnhancedPolyglotTrait.EnoughLevel ? 2 : 1 | abgeleitet |
| MoveBackAbility(IAction, out IAction?) | As CustomRotation.MoveBackAbility: The ability that makes the character move back. Asks in this order, each under conditions of its own: BetweenTheLinesPvE, base.MoveBackAbility(). | Auszug |
| MoveForwardAbility(IAction, out IAction?) | As CustomRotation.MoveForwardAbility: The ability that makes the character move forward. Asks in this order, each under conditions of its own: AetherialManipulationPvE, base.MoveForwardAbility(). | Auszug |
| MpForFireIvs(int, int) | Returns the MP that the given number of Fire IV casts costs in Astral Fire, with one Umbral Heart halving the cost of each cast while they last; 0 for no casts. | beschrieben |
| NeedManafont | True when Manafont is ready in Astral Fire and the MP no longer pay for the next fire spell of the current single-target or area rotation. False while a Flare Star is pending, and in the area rotation while Freeze is learned but not Flare. | beschrieben |
| NeedsThunderRefreshSoon() | True when any enemy in range that lives long enough lacks the player's Thunder effect or loses it within 3 s. False until Thunder II is learned. | beschrieben |
| NoteStandOutsideLeyLines() | Keeps since when you stand still outside your running Ley Lines; moving or entering the circle starts it anew. | beschrieben |
| OnTerritoryChanged() | Resets the no-enemies timer and the stored area target count on a zone change. | beschrieben |
| PolyglotSparesMovement | Whether spending a Polyglot stack leaves the one "Keep one Polyglot stack for movement" keeps; always with the option off. | beschrieben |
| ReadyToGoIceST | = !IsAoeMode && InAstralFire && !NeedManafont && !CanCastMoreFireST | abgeleitet |
| ReadyToTransposeToFireST | True when the ice phase is complete and Firestarter is up, so Transpose can start the fire phase: maximum ice stacks, full MP, three Umbral Hearts if learned and no Paradox left. Single target only. | beschrieben |
| RetraceDue | Retrace is due once you stand a whole GCD outside your Ley Lines: after a short dodge you walk back into the circle, and one moved to the place you dodged to would be lost by that (concept 01, "Laufen, Retrace und Ley Lines im Kampf"). | beschrieben |
| ShouldCastAfParadox | True when Paradox in Astral Fire leaves enough MP for what is planned after it: the Fire IV casts to the next Flare Star, the Manafont bridge, Flare or Despair. False without Paradox or with Flare Star already earned. | beschrieben |
| ShouldUseAoeThunder | True when enough enemies stand together for the area Thunder spell: 3 while Thunder III is the best one known, else 2. | beschrieben |
| SpendsLastLeyLines | True while Ley Lines may spend its last charge: the option to use both charges is on, another member's raid buff runs (one is enough, all at once overlap too rarely) or nobody in the party brings one, or the first 15 s of the fight run. | beschrieben |
| TryAoeGCD(out IAction?) | Dispatches the GCD against a pack by the highest spells learned: Umbral Hearts with Flare, Flare, Freeze, Blizzard III, Fire II, each with an ice and a fire routine. | beschrieben |
| TryAoeLv18FireGCD(out IAction?) | Pack GCD in Astral Fire at the levels with Fire II but without Blizzard III: Thunder when due, Fire II while MP pays for it, then Manafont if the phase needs it, else Transpose to ice. | beschrieben |
| TryAoeLv18IceGCD(out IAction?) | Pack GCD in Umbral Ice at the levels with Fire II but without Blizzard III: Thunder when due, Blizzard II until MP is full, then Transpose to fire. If Transpose cannot go, Blizzard II continues. | beschrieben |
| TryAoeLv35FireGCD(out IAction?) | Pack GCD in Astral Fire at the levels with Blizzard III but without Freeze: Thunder when due, Fire II while MP pays for it, Manafont if the phase needs it, then Blizzard II, which changes to ice without Transpose. | beschrieben |
| TryAoeLv35IceGCD(out IAction?) | Pack GCD in Umbral Ice at the levels with Blizzard III but without Freeze: Blizzard II up to full ice stacks, Thunder when due, Blizzard II until MP is full, then Fire II, which changes to fire without Transpose. | beschrieben |
| TryAoeLv40FireGCD(out IAction?) | Pack GCD in Astral Fire at the levels with Freeze but without Flare: after Thunder it leaves fire at once by Transpose, since damage at these levels comes from Freeze in ice. | beschrieben |
| TryAoeLv40IceGCD(out IAction?) | Pack GCD in Umbral Ice at the levels with Freeze but without Flare: Thunder when due, else Freeze again and again. Transpose to fire goes only without Thunderhead while an enemy's Thunder is missing or ends within 3 s. | beschrieben |
| TryAoeLv50FireGCD(out IAction?) | Pack GCD in Astral Fire at the levels with Flare but without Umbral Hearts: Thunder when due, Fire II while 800 MP remain for Flare after it, then Flare, then Manafont if the phase needs it, and Transpose to ice below 800 MP. | beschrieben |
| TryAoeLv50IceGCD(out IAction?) | Pack GCD in Umbral Ice at the levels with Flare but without Umbral Hearts: Thunder when due, Freeze until 3800 MP, then Transpose to fire, with Freeze as filler while Transpose is on its recast. | 1× bestätigt |
| TryAoeModernFireGCD(out IAction?) | Pack GCD in Astral Fire with Umbral Hearts and Flare learned: a ready Flare Star (while moving nothing else), then Flare alone as long as 800 MP remain. | beschrieben |
| TryAoeModernIceGCD(out IAction?) | Pack GCD in Umbral Ice with Umbral Hearts and Flare learned. | beschrieben |
| TryCastAoeBlizzard(out IAction?) | Area ice spell of the level: High Blizzard II once learned, else Blizzard II. The target-count check is skipped, so the caller must have decided that an area spell is right. | beschrieben |
| TryCastAoeFire(out IAction?) | Area fire spell of the level: High Fire II once learned, else Fire II. The target-count check is skipped, so the caller must have decided that an area spell is right. | beschrieben |
| TryDowntimeMaintenance(out IAction?) | Upkeep while no enemy is in maximum range. | beschrieben |
| TryEnterStanceFromNeutral(out IAction?) | First GCD with neither Astral Fire nor Umbral Ice. | beschrieben |
| TryMovementFallbackGCD(out IAction?) | Last choice in combat with an enemy in range while moving or while no cast can start. | beschrieben |
| TrySingleTargetFireGCD(out IAction?) | Single-target GCD in Astral Fire from Blizzard III on. | beschrieben |
| TrySingleTargetGCD(out IAction?) | Dispatches the single-target GCD: below Blizzard III to the low-level ice or fire routine, from Blizzard III on to the full ones, ice while in Umbral Ice and fire otherwise. | beschrieben |
| TrySingleTargetIceGCD(out IAction?) | Single-target GCD in Umbral Ice from Blizzard III on: first full ice stacks, then a Polyglot about to overcap, hearts (Blizzard IV) or MP (Blizzard), Thunder, Paradox and Polyglot. | beschrieben |
| TryStLv30FireGCD(out IAction?) | Single-target GCD in Astral Fire before Blizzard III is learned: Thunder when due, Fire while MP pays for it, then Manafont if the phase needs it, last Transpose to ice. | beschrieben |
| TryStLv30IceGCD(out IAction?) | Single-target GCD in Umbral Ice before Blizzard III is learned: Thunder when due, Blizzard until MP is full, then Transpose to fire. If Transpose cannot go, Blizzard continues. | beschrieben |
| TryUsePolyglot(out IAction?, bool) | Spends a Polyglot stack when forced, about to overcap (its timer or Amplifier), in a damage window or in own burst under Ley Lines with no Flare Star waiting, or when the last boss leaves no more GCDs than stacks. | beschrieben |
| TryUseThunder(out IAction?, bool, bool) | Picks the Thunder spell for one target or a pack and decides whether it goes; needs Thunderhead and never follows another Thunder. | beschrieben |
| UpdateInfo() | Every frame: counts the enemies one Flare would hit at best and passes that count, and whether the area line is played on them, to the base class for the worth of an area Thunder; then notes since when you stand still outside your Ley … | beschrieben |
