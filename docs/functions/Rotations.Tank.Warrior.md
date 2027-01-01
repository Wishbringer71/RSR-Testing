# Rotations.Tank.Warrior

<!-- Written by function_docs.py; changes here are overwritten. -->

Basisklasse des Jobs Warrior mit seinen Aktionen und die Rotationen für ihn.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

## WAR_DefaultPvP

Rotation "Default PVP", a WarriorRotation. (abgeleitet)

[WAR_Default.PVP.cs](../../RotationSolver/Rotations/Tank/Warrior/WAR_Default.PVP.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AttackAbility(IAction, out IAction?) | As CustomRotation.AttackAbility: The ability that attacks an enemy. Asks in this order, each under conditions of its own: BloodwhettingPvP, PrimalWrathPvP, RampagePvP, FullSwingPvP, BlotaPvP, OnslaughtPvP, OrogenyPvP, base.AttackAbility(). | Auszug |
| DefenseSingleAbility(IAction, out IAction?) | As CustomRotation.DefenseSingleAbility: The ability that defends a single character. Asks in this order, each under conditions of its own: RampartPvP, BloodwhettingPvP, base.DefenseSingleAbility(). | Auszug |
| GeneralGCD(out IAction?) | As CustomRotation.GeneralGCD: Attempts to use the General GCD action. | Auszug |

## WAR_Reborn

Rotation "Reborn", a WarriorRotation. (abgeleitet)

[WAR_Reborn.Protective.cs](../../RotationSolver/Rotations/Tank/Warrior/WAR_Reborn.Protective.cs) · [WAR_Reborn.TankProtection.cs](../../RotationSolver/Rotations/Tank/Warrior/WAR_Reborn.TankProtection.cs) · [WAR_Reborn.Universal.cs](../../RotationSolver/Rotations/Tank/Warrior/WAR_Reborn.Universal.cs) · [WAR_Reborn.cs](../../RotationSolver/Rotations/Tank/Warrior/WAR_Reborn.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AttackAbility(IAction, out IAction?) | As CustomRotation.AttackAbility: The ability that attacks an enemy. | Auszug |
| BloodwhettingForDefense | Whether the single-target defence casts Bloodwhetting (Raw Intuition before level 82): the one condition, read by that path and by the Nascent Flash hold, so the two cannot disagree (A226). | 1× bestätigt |
| BloodwhettingOrRawIntuition(out IAction?) | = BloodwhettingPvE.CanUse(out act) \|\| (!BloodwhettingPvE.Info.EnoughLevelAndQuest() && RawIntuitionPvE.CanUse(out act)) | abgeleitet |
| BurstMedicineWindow | = StatusHelper.PlayerHasStatus(true, StatusID.PrimalRendReady, StatusID.InnerRelease, StatusID.Berserk) | abgeleitet |
| CountDownAction(float) | Returns Tomahawk at the very end of the countdown, otherwise the base choice. remainTime is in seconds. | beschrieben |
| DefenseAreaAbility(IAction, out IAction?) | As CustomRotation.DefenseAreaAbility: The ability that defends an area. Asks in this order, each under conditions of its own: base.DefenseAreaAbility(), ShakeItOffPvE, UseReprisal(), base.DefenseAreaAbility(). | Auszug |
| DefenseSingleAbility(IAction, out IAction?) | As CustomRotation.DefenseSingleAbility: The ability that defends a single character. | Auszug |
| GeneralAbility(IAction, out IAction?) | As CustomRotation.GeneralAbility: The ability that can be used anywhere. Asks in this order, each under conditions of its own: BloodwhettingOrRawIntuition(), base.GeneralAbility(). | Auszug |
| GeneralGCD(out IAction?) | As CustomRotation.GeneralGCD: Attempts to use the General GCD action. | Auszug |
| HasOwnArmsLengthPullRule | = true | abgeleitet |
| HealSingleAbility(IAction, out IAction?) | As CustomRotation.HealSingleAbility: The ability that heals a single character. Asks in this order, each under conditions of its own: ShakeItOffPvE, NascentFlashCanUse(), base.HealSingleAbility(). | Auszug |
| HoldShakeItOffForTankbuster() | Returns whether Shake It Off waits at a raidwide: while the tankbuster plan needs a mitigation it dispels, while Damnation or Vengeance runs for a tankbuster that lands before it ends, or in a pull without a boss while such a mitigation … | beschrieben |
| HoldShakeItOffInHeal() | Whether Shake It Off waits in the single-target heal: a party tool spent for one member below the heal threshold (concept 09, "Krieger: die übrige Abwehr", rule 6). | 1× bestätigt |
| IsBurstStatus | = !StatusHelper.PlayerWillStatusEndGCD(0, 0, false, StatusID.InnerStrength) | abgeleitet |
| NascentFlashCanUse(out IAction?, bool, bool) | Picks a party member under the Nascent Flash threshold: by the lowest HP%, optionally healers only, or by the heal target order (concept 07). | 1× bestätigt |
| NascentFlashForOther(out IAction?) | Nascent Flash on another member a tankbuster is aimed at, after his own defence and Bloodwhetting, with which it shares the cooldown (concept 09, "Hilfe für das Ziel eines Tankbusters"). The Balance: "Most often on the co-tank". | 1× bestätigt |
| NascentFlashForTankbuster(out IAction?) | Nascent Flash on another member a tankbuster is aimed at: while he needs Bloodwhetting himself, only on a member who wins the triage, as for the heal path. | 1× bestätigt |
| NeedsBloodwhettingHimself() | Whether the warrior needs Bloodwhetting himself, which Nascent Flash on someone else would put on its shared cooldown (concept 09, "Krieger: Urimpuls für sich oder Urflackern für andere"). | 1× bestätigt |
| ProtectiveAbility(IAction, out IAction?) | The own healing below its thresholds, ahead of the burst's attack abilities (concept 03, "Schutz und Eigenheilung nach eigener Schwelle gehen vor den Schaden"). | beschrieben |
| ShakeItOffTakesNeeded() | Whether Shake It Off would dispel what the tankbuster plan cannot do without - Damnation, Vengeance, Bloodwhetting, Raw Intuition or Thrill of Battle, standing or pressed and still on its way (concept 09, K1). | 1× bestätigt |

## WAR_Reborn.NascentFlashTargetStrategy

One of LowestHP, HealerFirst, HealerOnly, ByDanger. (abgeleitet)

[WAR_Reborn.cs](../../RotationSolver/Rotations/Tank/Warrior/WAR_Reborn.cs)
