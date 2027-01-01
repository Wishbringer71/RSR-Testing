# Rotations.Melee.Samurai

<!-- Written by function_docs.py; changes here are overwritten. -->

Basisklasse des Jobs Samurai mit seinen Aktionen und die Rotationen für ihn.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

## SAM_DefaultPvP

Rotation "Default PVP", a SamuraiRotation. (abgeleitet)

[SAM_Default.PVP.cs](../../RotationSolver/Rotations/Melee/Samurai/SAM_Default.PVP.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AttackAbility(IAction, out IAction?) | As CustomRotation.AttackAbility: The ability that attacks an enemy. Asks in this order, each under conditions of its own: HissatsuSotenPvP, ZanshinPvP, MineuchiPvP, HissatsuChitenPvP, MeikyoShisuiPvP, base.AttackAbility(). | Auszug |
| DefenseSingleAbility(IAction, out IAction?) | As CustomRotation.DefenseSingleAbility: The ability that defends a single character. Asks in this order, each under conditions of its own: HissatsuChitenPvP, base.DefenseSingleAbility(). | Auszug |
| EmergencyAbility(IAction, out IAction?) | As CustomRotation.EmergencyAbility: Determines if an emergency ability can be used. Asks in this order, each under conditions of its own: MeikyoShisuiPvP, BloodbathPvP, SwiftPvP, SmitePvP, HissatsuSotenPvP, base.EmergencyAbility(). | Auszug |
| GeneralGCD(out IAction?) | As CustomRotation.GeneralGCD: Attempts to use the General GCD action. | Auszug |

## SAM_Reborn

Rotation "Reborn", a SamuraiRotation. (abgeleitet)

[SAM_Reborn.Universal.cs](../../RotationSolver/Rotations/Melee/Samurai/SAM_Reborn.Universal.cs) · [SAM_Reborn.cs](../../RotationSolver/Rotations/Melee/Samurai/SAM_Reborn.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AoeComboReaches | Whether the pack calls for the AoE path: as many enemies as the AoE combo asks for stand where it hits. | beschrieben |
| AttackAbility(IAction, out IAction?) | As CustomRotation.AttackAbility: The ability that attacks an enemy. | Auszug |
| BurstMedicineWindow | = HasOgiNamikiri \|\| SamuraiRotation.HasZanshinReady \|\| (!OgiNamikiriPvE.EnoughLevel && GroupBurstWindow) | abgeleitet |
| CountDownAction(float) | Returns Meikyo Shisui once the seconds left reach the MeikyoShisuiCountdown setting, then True North in the last seconds, otherwise the base choice. | beschrieben |
| DefenseAreaAbility(IAction, out IAction?) | As CustomRotation.DefenseAreaAbility: The ability that defends an area. Asks in this order, each under conditions of its own: SustainMitigationDebuff(), FeintPvE, TengentsuPvE, ThirdEyePvE, base.DefenseAreaAbility(). | Auszug |
| DefenseSingleAbility(IAction, out IAction?) | As CustomRotation.DefenseSingleAbility: The ability that defends a single character. Asks in this order, each under conditions of its own: SustainMitigationDebuff(), FeintPvE, TengentsuPvE, ThirdEyePvE, base.DefenseSingleAbility(). | Auszug |
| GeneralGCD(out IAction?) | As CustomRotation.GeneralGCD: Attempts to use the General GCD action. | Auszug |
| HasZanshinReady | The game's Zanshin Ready, where RSR presses Zanshin. Switched off, the status stands its whole time and would keep Shoha, Kenki and the defence back (concept 14, "Alle Jobs: warten auf eine Aktion, die RSR nicht drückt", A1858). | beschrieben |
| HealSingleAbility(IAction, out IAction?) | As CustomRotation.HealSingleAbility: The ability that heals a single character. Asks in this order, each under conditions of its own: SecondWindPvE, BloodbathPvE, base.HealSingleAbility(). | Auszug |
| HiganbanaComes | Checks whether Higanbana may go on the enemy you attack: not on several enemies under that option, nor, outside high-end duties, on one that falls before it pays. | beschrieben |
| MoveBackAbility(IAction, out IAction?) | As CustomRotation.MoveBackAbility: The ability that makes the character move back. Asks in this order, each under conditions of its own: HissatsuYatenPvE, base.MoveBackAbility(). | Auszug |
| MoveForwardAbility(IAction, out IAction?) | As CustomRotation.MoveForwardAbility: The ability that makes the character move forward. Asks in this order, each under conditions of its own: HissatsuGyotenPvE, base.MoveForwardAbility(). | Auszug |
| ProtectiveAbility(IAction, out IAction?) | As CustomRotation.ProtectiveAbility: Protection and healing the rotation decides by a condition of its own, without the heal or defence flag: the player's health under the action's threshold, a raidwide announced on him, a running series … | Auszug |
| TsubamegaeshiActionReady | The follow-up of the last iaijutsu is ready and RSR presses it. Switched off, it stands its whole time and no new combo would begin (concept 14, A1858). | beschrieben |
| UseAoeCombo(out IAction?) | Area combo GCD: with both buffs up it renews the one that ends first, Mangetsu for Fugetsu and Oka for Fuka; otherwise it lays the missing one, Fugetsu first. | beschrieben |
| UseAoeFinishers(out IAction?) | Finishers ahead of the area combo. | beschrieben |
| UseComboStarters(out IAction?) | Last GCD choices: Hakaze to begin a combo, not under Meikyo Shisui or with a Kaeshi ready; Enpi from range, in high-end duties only in combat and, unless Enhanced Enpi is up, not while closing in is worth more; Yukikaze under Meikyo Shisui … | 1× bestätigt |
| UseMeditateInPause(out IAction?) | A pause in the fight (no hostile within 25 yalms) is a GCD with nothing to strike. | 1× bestätigt |
| UseOgiAndHiganbana(out IAction?) | Ogi Namikiri with both buffs up, on a boss only once Higanbana runs on it or will not come; in any case before Ogi Namikiri Ready runs out. | beschrieben |
| UseSetsugekka(out IAction?) | Spends three Sen on Tendo Setsugekka or Midare Setsugekka, else repeats the last one with its Kaeshi. False when none is ready. | 1× bestätigt |
| UseSingleTargetBuffs(out IAction?) | Second combo hit for one target. | beschrieben |
| UseSingleTargetFinishers(out IAction?) | Third combo hits for one target. | beschrieben |

## SAM_Reborn.STtoAOEStrategy

One of Hagakure, Setsugekka. (abgeleitet)

[SAM_Reborn.cs](../../RotationSolver/Rotations/Melee/Samurai/SAM_Reborn.cs)
