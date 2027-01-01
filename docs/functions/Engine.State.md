# Engine.State

<!-- Written by function_docs.py; changes here are overwritten. -->

Zustand des Kampfes je Frame: Gruppe, Gegner, angekündigte Treffer, Zeiten, Schutz.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

## DataCenter.AreaShape

A920 (concept 13, "Flächenanzeige: eine richtige Anzeige je Wirken"): a circle or a line as the game lays it for an enemy cast - a line from the caster in the direction the game keeps (A766), a circle on the place the game keeps, on the target it names (moving with it) or around the caster, a cross as two bars through the caster. The reach is measured without the struck member's hitbox. Null for a cone by its omen and a ring with its inner circle, which only the hit test knows. (beschrieben)

[DataCenter.Universal.cs](../../RotationSolver/Engine/State/DataCenter.Universal.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Reaches(in Spot) | True when the member's hitbox touches the circle, the line or one of a cross's two bars. A circle that follows a target is measured from where that target stands now. | beschrieben |

## DataCenter.BmrDirection

A facing the player must not have in In seconds: its centre and half width in radians. (beschrieben)

[DataCenter.BmrTargets.cs](../../RotationSolver/Engine/State/DataCenter.BmrTargets.cs)

## DataCenter.BmrHit

One predicted hit: its kind, the seconds until it lands, whether it hits the player (null: not named), how many of the party it hits, and the entity ids of those hit (null: BossModReborn before 7.5.8.40 names only the player). (beschrieben)

[DataCenter.BmrHits.cs](../../RotationSolver/Engine/State/DataCenter.BmrHits.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| IsAreaHitOnParty | Whether this is an area hit on the player's party: a raidwide or a stack that hits the player or more than one member, or that names nobody. A tower, a bait or a charge on one other member is none. | beschrieben |

## DataCenter.BmrRaidwideCast

One enemy cast a BossModReborn raidwide prediction came with (A301). (1× bestätigt)

[DataCenter.Universal.cs](../../RotationSolver/Engine/State/DataCenter.Universal.cs)

## DataCenter.BmrTarget

One enemy: its rank (above 0 first, 0 as any, -1 to -3 only when no other is in reach, -4 never) and whether its cast is to be interrupted or stunned. (beschrieben)

[DataCenter.BmrTargets.cs](../../RotationSolver/Engine/State/DataCenter.BmrTargets.cs)

## DataCenter.DefenseHoldDecision

One decision of a defense hold. (1× bestätigt)

[DataCenter.AreaDamage.cs](../../RotationSolver/Engine/State/DataCenter.AreaDamage.cs)

## DataCenter.HealLanding

How the last measured cast of a healing action landed: the share of what it restored that met missing health, whether any target was reported a larger amount than it was missing (the packet reports the gross heal), how many targets were confirmed and how many were not. (1× bestätigt)

[DataCenter.AreaDamage.cs](../../RotationSolver/Engine/State/DataCenter.AreaDamage.cs)

## DataCenter.MoveSafetyRefusal

One refusal of the movement safety check. (1× bestätigt)

[DataCenter.AreaDamage.cs](../../RotationSolver/Engine/State/DataCenter.AreaDamage.cs)

## DataCenter.PendingHealTarget

Holds one target of a heal cast that waits for confirmation: its id, the reported amount and its health and maximum when the effect was seen. It counts as confirmed only once its health rises by what the heal can have added; one already healed or damaged in between never is. (beschrieben)

[DataCenter.AreaDamage.cs](../../RotationSolver/Engine/State/DataCenter.AreaDamage.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Expected | = Math.Min(Amount, MissingBefore) | abgeleitet |
| MissingBefore | = MaxHp \> HpAtEffect ? MaxHp - HpAtEffect : 0 | abgeleitet |

## DataCenter.SelfCentredHealWeighing

One weighing of an area heal centred on the caster. (1× bestätigt)

[DataCenter.AreaDamage.cs](../../RotationSolver/Engine/State/DataCenter.AreaDamage.cs)

## DataCenter.Spot

A place an area may reach: a member where he stands, or where he would land. (beschrieben)

[DataCenter.Universal.cs](../../RotationSolver/Engine/State/DataCenter.Universal.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Of(IBattleChara) | The place a figure stands on, with its hitbox. | beschrieben |
