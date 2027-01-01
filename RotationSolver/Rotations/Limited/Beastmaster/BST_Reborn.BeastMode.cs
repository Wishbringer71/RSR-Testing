namespace RotationSolver.Rotations.Limited.Beastmaster;

/// <summary>Concept 01, "Bestienkönnen nach Borgen": when the Beast Mode action Borrow left goes.</summary>
public sealed partial class BST_Reborn
{
	// A1232: Beastskin takes a quarter off physical damage and adds critical hits for 30 s, its kinship stands for 90 s
	// after the familiar left - so it goes once you have to take damage: an enemy attacks you, a hit on you is announced or
	// an area hit reaches you. Without one it goes for the critical hits while you can strike, once the kinship stands no
	// longer than Beastskin would, or the next Borrow is due, which replaces it.
	private bool BeastskinReaches
	{
		get
		{
			if (Player is not { } player)
			{
				return false;
			}

			if (HitAnnouncedOn(player) || DataCenter.AnyEnemyAttacks(player.GameObjectId) || DataCenter.AreaHitReachesPlayer)
			{
				return true;
			}

			return KinshipGoesWithin(DefensiveValues.DurationOf((uint)ActionID.BeastskinPvE), StatusID.BeastKinship, StatusID.BeastKinship_4644)
				&& CanStrikeNow;
		}
	}

	// A1766: Seedsower reaches only who stands around you and lies 60 s of its 90 s recast, so while an enemy in the fight is
	// still outside it waits until one has stayed inside for a GCD - a pack running at you is there by then, a ranged
	// enemy that never comes holds nothing up - or until its kinship is about to go.
	private bool SeedsowerReaches
	{
		get
		{
			if (KinshipGoesWithin(DataCenter.DefaultGCDTotal, StatusID.SeedKinship, StatusID.SeedKinship_4647))
			{
				return true;
			}

			var reach = SeedsowerPvE.Info.EffectRange;
			foreach (var enemy in DataCenter.AllHostileTargets)
			{
				if (enemy is { IsDead: false } && enemy.IsEngaged() && enemy.DistanceToPlayer() > reach)
				{
					return DamageAreaSettled(SeedsowerPvE);
				}
			}

			return true;
		}
	}

	// Whether the kinship whose Beast Mode action waits is lost within `seconds`: it ends, or the next Borrow is due, which
	// replaces it.
	private bool KinshipGoesWithin(float seconds, params StatusID[] kinship)
	{
		return (HasOneWithNature && ActiveBattlehorn != 0
				&& EffectiveNature((HornOrder)ActiveBattlehorn) == OneWithNatureOrder.Borrow)
			|| StatusHelper.PlayerStatusTime(true, kinship) <= seconds;
	}

	// W4 (A1747): Soul Crush stays for the cast to interrupt while an enemy fights whose kind casts interruptibly - used as
	// damage shortly before, the board's only interrupt is on its 30 s recast. Not once the kinship goes anyway, nor with
	// interrupts switched off.
	private bool SoulCrushKept => Service.Config.InterruptibleMoreCheck && CrucibleBoard.InterruptibleCasterFights
		&& !KinshipGoesWithin(DataCenter.DefaultGCDTotal, StatusID.SoulKinship, StatusID.SoulKinship_4650);

	// A1238: Scaleskin's barrier takes magic only and stands 15 s on a 90 s recast, so it goes once magic reaches you: a
	// magic cast aimed at you or whose area reaches you, or an enemy attacking you whose kind has hit you with magic in this
	// area. A hit announced without a kind counts as magic while no physical cast explains it.
	private static bool ScaleskinReaches
	{
		get
		{
			if (Player is not { } player)
			{
				return false;
			}

			var area = DataCenter.AreaHitReachesPlayer;
			var physical = false;
			var casters = DataCenter.AreaCasters;
			for (var i = 0; i < casters.Count; i++)
			{
				if (casters[i] is { IsCasting: true } caster && (area || caster.CastTargetObjectId == player.GameObjectId)
					&& Service.GetSheet<Lumina.Excel.Sheets.Action>()?.GetRowOrDefault(caster.CastActionId) is { } action)
				{
					if (AttackTypeKind.IsMagic(action.AttackType.RowId))
					{
						return true;
					}

					physical |= AttackTypeKind.IsPhysical(action.AttackType.RowId);
				}
			}

			foreach (var hostile in DataCenter.LivingEnemies)
			{
				if (hostile != null && !hostile.IsDead && hostile.TargetObjectId == player.GameObjectId
					&& HitBurst.HitsPlayerWithMagic(hostile))
				{
					return true;
				}
			}

			return !physical && (area || HitAnnouncedOn(player) || DataCenter.BMRTankbusterReachesPlayer);
		}
	}

	// B6 "Vorrang des Rufs" (A1238): what goes before the call of the next horn while no familiar is out - in danger
	// Beastskin, and the Beast Mode actions whose moment the enemy sets: against a knockback, on a cast that can be
	// interrupted, to cleanse. Their kinship runs on after the familiar left, so the need falls into that very gap.
	private bool BeforeTheCall(out IAction? act)
	{
		act = null;
		if (ActiveBattlehorn != 0)
		{
			return false;
		}

		if (HornBySituation && InDanger && BeastskinReaches && BeastskinPvE.CanUse(out act))
		{
			TraceHorn("Beastskin before the call: you are in danger");
			return true;
		}

		if (DataCenter.MergedStatus.HasFlag(AutoStatus.AntiKnockback) && VileskinPvE.CanUse(out act))
		{
			TraceHorn("Vileskin before the call: a knockback is announced");
			return true;
		}

		var wasFor = IBaseAction.TargetOverride;
		try
		{
			IBaseAction.TargetOverride = TargetType.Interrupt;
			if (DataCenter.MergedStatus.HasFlag(AutoStatus.Interrupt) && SoulCrushPvE.CanUse(out act))
			{
				TraceHorn("Soul Crush before the call: a cast can be interrupted");
				return true;
			}

			IBaseAction.TargetOverride = TargetType.Dispel;
			if (DataCenter.MergedStatus.HasFlag(AutoStatus.Dispel) && ScouringAshPvE.CanUse(out act))
			{
				TraceHorn("Scouring Ash before the call: a status can be removed");
				return true;
			}
		}
		finally
		{
			IBaseAction.TargetOverride = wasFor;
		}

		return false;
	}
}
