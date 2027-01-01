# Rotations.Duties

<!-- Written by function_docs.py; changes here are overwritten. -->

Zusatzaktionen besonderer Inhalte (etwa Bozja, Tiefe Gewölbe, Kreszentia) und ihre Voreinstellung.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

## BozjaReborn

Rotation "Bozja Reborn", a BozjaRotation. (abgeleitet)

[BozjaDefault.cs](../../RotationSolver/Rotations/Duties/BozjaDefault.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| DefenseAreaGCD(out IAction?) | As DutyRotation.DefenseAreaGCD: Offers a duty GCD that protects the party, asked before the job's own while area defence is due. Asks in this order, each under conditions of its own: LostStoneskinIiPvE, base.DefenseAreaGCD(). | Auszug |
| DefenseSingleGCD(out IAction?) | As DutyRotation.DefenseSingleGCD: Offers a duty GCD that protects one member, asked before the job's own while single defence is due. Asks in this order, each under conditions of its own: LostStoneskinPvE, base.DefenseSingleGCD(). | Auszug |
| GeneralAbility(IAction, out IAction?) | As DutyRotation.GeneralAbility: Offers a duty ability that fits at any time, asked near the end of the ability choice, with or without enemies. | Auszug |
| GeneralGCD(out IAction?) | As DutyRotation.GeneralGCD: Offers a duty GCD for damage, asked before the job's own once heals, defence and raises have nothing to do. | Auszug |
| HealAreaAbility(IAction, out IAction?) | As DutyRotation.HealAreaAbility: Offers a duty ability that heals the party, asked before the job's own while an area heal is due. Asks in this order, each under conditions of its own: LostFullCurePvE, base.HealAreaAbility(). | Auszug |
| HealAreaGCD(out IAction?) | As DutyRotation.HealAreaGCD: Offers a duty GCD that heals the party, asked before the job's own. Asks in this order, each under conditions of its own: LostCureIiiPvE, LostCureIvPvE, LostFullCurePvE, base.HealAreaGCD(). | Auszug |
| HealSingleAbility(IAction, out IAction?) | As DutyRotation.HealSingleAbility: Offers a duty ability that heals one member, asked before the job's own while a single heal is due. Asks in this order, each under conditions of its own: LostCureIiPvE, base.HealSingleAbility(). | Auszug |
| HealSingleGCD(out IAction?) | As DutyRotation.HealSingleGCD: Offers a duty GCD that heals one member, asked before the job's own. Asks in this order, each under conditions of its own: LostCurePvE, base.HealSingleGCD(). | Auszug |
| RaiseGCD(out IAction?) | As DutyRotation.RaiseGCD: Offers a duty GCD that raises a fallen player, asked before the job's own raise. Asks in this order, each under conditions of its own: LostArisePvE, LostSacrificePvE, base.RaiseGCD(). | Auszug |

## BozjaRotation

Serves as the empty base class of the duty rotations for the Bozjan Southern Front, Delubrum Reginae and Zadnor; it adds nothing to DutyRotation but those territories. (beschrieben)

[BozjaRotation.cs](../../RotationSolver/Rotations/Duties/BozjaRotation.cs)

## DeepDungeonDefault

Rotation "Deep Dungeon", a DeepDungeonRotation. (abgeleitet)

[DeepDungeonDefault.cs](../../RotationSolver/Rotations/Duties/DeepDungeonDefault.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| EmergencyGCD(IAction?, out IAction?) | Concept 23, "Tiefe Gewölbe: Verwandlung" (A614): transformed, the job's actions are locked, so the attack of the form goes first. Which form the player has is not read: the game allows only the actions of the form he has. | 1× bestätigt |
| MoveForwardGCD(out IAction?) | Rocky Roll dashes 25 yalms forward: only on a move-forward command, as every damaging dash from afar. | 1× bestätigt |
| PlayerIsTransformed() | Returns whether the player carries a Transfiguration status and so has a deep dungeon form's own attacks. The name is read from the English sheet, so the client language does not matter. | beschrieben |
| TraceTransformation() | One line per transformation in DefenseTrace.log: which attacks of the forms the game allows at its start, so an upload shows whether the chain holds. The form is recognised by the status name on the English sheet. | 1× bestätigt |

## DeepDungeonRotation

Marks the base for duty rotations that run in the deep dungeons; its territories are listed in its attribute. (beschrieben)

[DeepDungeonRotation.cs](../../RotationSolver/Rotations/Duties/DeepDungeonRotation.cs)

## DutyRotation.PhantomJob

Lists the phantom jobs of the Occult Crescent; None stands for no phantom job or another area. Its numbers index the array of phantom levels. (beschrieben)

[DutyRotation.cs](../../RotationSolver/Rotations/Duties/DutyRotation.cs)

## EmanationDefault

Rotation "Beauty's Wicked Wiles", a EmanationRotation. (abgeleitet)

[EmanationDefault.cs](../../RotationSolver/Rotations/Duties/EmanationDefault.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| DisplayDutyStatus() | Draws as text whether the two Vril actions are on a slot and how many charges they have. | beschrieben |
| EmergencyAbility(IAction, out IAction?) | As DutyRotation.EmergencyAbility: Offers a duty ability ahead of the job's emergency abilities; not asked during a no-casting phase. Asks in this order, each under conditions of its own: VrilPvE, VrilPvE\_9345, base.EmergencyAbility(). | Auszug |

## EmanationRotation

Serves as the empty base class of the duty rotations for the Emanation trial and its extreme version; it adds nothing to DutyRotation but those territories. (beschrieben)

[EmanationRotation.cs](../../RotationSolver/Rotations/Duties/EmanationRotation.cs)

## HardboiledDefault

Rotation "Hardboiled Reborn", a HardboiledRotation. (abgeleitet)

[HardboiledDefault.cs](../../RotationSolver/Rotations/Duties/HardboiledDefault.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| DefenseAreaGCD(out IAction?) | As DutyRotation.DefenseAreaGCD: Offers a duty GCD that protects the party, asked before the job's own while area defence is due. Asks in this order, each under conditions of its own: ThickSkinPvE, base.DefenseAreaGCD(). | Auszug |
| DisplayDutyStatus() | Draws as text, for each of the duty's own actions such as Shoot Hard and Thick Skin, whether it is on a slot and how many charges it has. | beschrieben |
| EmergencyAbility(IAction, out IAction?) | As DutyRotation.EmergencyAbility: Offers a duty ability ahead of the job's emergency abilities; not asked during a no-casting phase. Asks in this order, each under conditions of its own: MoltingPythonPvE, base.EmergencyAbility(). | Auszug |
| GeneralAbility(IAction, out IAction?) | As DutyRotation.GeneralAbility: Offers a duty ability that fits at any time, asked near the end of the ability choice, with or without enemies. Asks in this order, each under conditions of its own: NightStallionPvE, base.GeneralAbility(). | Auszug |
| GeneralGCD(out IAction?) | As DutyRotation.GeneralGCD: Offers a duty GCD for damage, asked before the job's own once heals, defence and raises have nothing to do. | Auszug |
| HealSingleGCD(out IAction?) | As DutyRotation.HealSingleGCD: Offers a duty GCD that heals one member, asked before the job's own. Asks in this order, each under conditions of its own: ThickSkinPvE, base.HealSingleGCD(). | Auszug |

## HardboiledRotation

Serves as base for the rotation of the Hardboiled quest battle and names its actions, which replace the normal hotbar and so are not found in the duty action slots. (beschrieben)

[HardboiledRotation.cs](../../RotationSolver/Rotations/Duties/HardboiledRotation.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| QuestBattleActionIds | The eight actions of this quest battle. They replace the player's normal hotbars instead of the duty action slots, so the duty rotation finds them by this list and not by the slots. | beschrieben |

## MonsterHunterDefault

Rotation "Monster Hunter", a MonsterHunterRotation. (abgeleitet)

[MonsterHunterDefault.Protective.cs](../../RotationSolver/Rotations/Duties/MonsterHunterDefault.Protective.cs) · [MonsterHunterDefault.cs](../../RotationSolver/Rotations/Duties/MonsterHunterDefault.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| ProtectiveAbility(IAction, out IAction?) | Offers the Mega Potion of the Rathalos or Arkveld fight ahead of the attack abilities when the player's forecast health is at or below its threshold. | beschrieben |

## MonsterHunterRotation

Serves as the empty base class of the duty rotations for the Monster Hunter fights (Rathalos, Arkveld); it adds nothing to DutyRotation but those territories. (beschrieben)

[MonsterHunterRotation.cs](../../RotationSolver/Rotations/Duties/MonsterHunterRotation.cs)

## OrbonneDefault

Rotation "Orbonne Monastery", a OrbonneRotation. (abgeleitet)

[OrbonneDefault.HeavenlyShield.cs](../../RotationSolver/Rotations/Duties/OrbonneDefault.HeavenlyShield.cs) · [OrbonneDefault.cs](../../RotationSolver/Rotations/Duties/OrbonneDefault.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| EmergencyAbility(IAction, out IAction?) | Concept 03, "Sonderaktionen und Ausnahmen einzelner Kämpfe" (A1486): before the party's mitigation. The shield takes the whole hit, and any action after it breaks it. | 1× bestätigt |
| GeneralAbility(IAction, out IAction?) | As DutyRotation.GeneralAbility: Offers a duty ability that fits at any time, asked near the end of the ability choice, with or without enemies. Asks in this order, each under conditions of its own: HeavenlyShieldPvE, base.GeneralAbility(). | Auszug |
| GeneralGCD(out IAction?) | As DutyRotation.GeneralGCD: Offers a duty GCD for damage, asked before the job's own once heals, defence and raises have nothing to do. Asks in this order, each under conditions of its own: HeavenlySwordPvE, base.GeneralGCD(). | Auszug |

## OrbonneRotation

Serves as the empty base class of the duty rotations for the Orbonne Monastery; it adds nothing to DutyRotation but that territory. (beschrieben)

[OrbonneRotation.cs](../../RotationSolver/Rotations/Duties/OrbonneRotation.cs)

## PhantomDefault.DarkShockCannonImmuneStrategy

One of DarkCannon, ShockCannon. (abgeleitet)

[PhantomDefault.cs](../../RotationSolver/Rotations/Duties/PhantomDefault.cs)

## PhantomDefault.DarkShockCannonStrategy

One of DarkCannon, ShockCannon. (abgeleitet)

[PhantomDefault.cs](../../RotationSolver/Rotations/Duties/PhantomDefault.cs)

## PhantomDefault.DrainTouchStatusStrategy

One of DrainTouchOnly, NoDrainTouch, EitherDrainTouch. (abgeleitet)

[PhantomDefault.cs](../../RotationSolver/Rotations/Duties/PhantomDefault.cs)

## PhantomJobExtensions

Holds the extension that gives phantom jobs their Chinese names. (beschrieben)

[PhantomRotation.cs](../../RotationSolver/Rotations/Duties/PhantomRotation.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| CNString(DutyRotation.PhantomJob) | Returns the Chinese name of a phantom job; jobs without one, such as Ninja or White Mage, return their English enum name. | beschrieben |

## PhantomRotation

Represents a rotation for phantom duties in the game. (1× bestätigt)

[PhantomRotation.cs](../../RotationSolver/Rotations/Duties/PhantomRotation.cs)

## VariantDefault

Rotation "Variant Default", a VariantRotation. (abgeleitet)

[VariantDefault.cs](../../RotationSolver/Rotations/Duties/VariantDefault.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AttackAbility(IAction, out IAction?) | As DutyRotation.AttackAbility: Offers a duty ability for damage, asked before the job's own and only while hostiles are in range. | Auszug |
| DefenseSingleAbility(IAction, out IAction?) | As DutyRotation.DefenseSingleAbility: Offers a duty ability that protects one member, asked before the job's own while single defence is due. | Auszug |
| GeneralAbility(IAction, out IAction?) | As DutyRotation.GeneralAbility: Offers a duty ability that fits at any time, asked near the end of the ability choice, with or without enemies. | Auszug |
| HealSingleGCD(out IAction?) | As DutyRotation.HealSingleGCD: Offers a duty GCD that heals one member, asked before the job's own. Asks in this order, each under conditions of its own: VariantCurePvE\_46939, VariantCurePvE\_33862, VariantCurePvE, base.HealSingleGCD(). | Auszug |
| ProvokeAbility(IAction, out IAction?) | As DutyRotation.ProvokeAbility: Offers a duty ability that takes an enemy's attention, asked before the job's own while provoking is due. Asks in this order, each under conditions of its own: VariantUltimatumPvE, base.ProvokeAbility(). | Auszug |
| RaiseGCD(out IAction?) | As DutyRotation.RaiseGCD: Offers a duty GCD that raises a fallen player, asked before the job's own raise. Asks in this order, each under conditions of its own: VariantRaisePvE, VariantRaiseIiPvE, base.RaiseGCD(). | Auszug |

## VariantRotation

Represents a rotation for variant duties in the game. (1× bestätigt)

[VariantRotation.cs](../../RotationSolver/Rotations/Duties/VariantRotation.cs)
