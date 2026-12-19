namespace RotationSolver.Rotations.Limited.Beastmaster;

/// <summary>
/// Concept 21, K6 and K11: what a familiar brings on a horn before the next fight, and the only Soulkin familiar the
/// reserve keeps for a later fight with an interrupt (A643, A1215).
/// </summary>
public sealed partial class BST_Reborn
{
	// What `pet` brings on `horn` before the next fight: whether it heals or protects you there (a stopping Release only
	// before a pack, C1); whether it is the kind that covers that fight best - its Trick heals before a boss, its Tempered
	// Release stops a pack; the damage of its Trick and, on a horn that spends One with Nature on it, its Tempered Release,
	// each its potency times the enemies its area reaches.
	private HornOption Option(BeastmasterPet pet, HornOrder horn, bool boss, int pack, CrucibleBoard.Enemy[]? battle = null,
		uint battleRow = 0)
	{
		if (FamiliarOf(pet) is not { } familiar)
		{
			return new HornOption(pet, false, false, 0f, false);
		}

		var nature = EffectiveNature(horn);
		var stops = !boss && familiar.ReleaseStops && familiar.ReleaseRadius > 0f && OpenToStop(familiar, battle);
		// K5 stage 2 (A644): a Release that lowers the enemies' accuracy by a stated figure protects where none resists Blind.
		var blinds = familiar.ReleaseLowersAccuracy && OpenTo(battle, CrucibleBoard.Ailment.Blind);
		var safe = SafeBy(familiar, nature, stops || blinds, releaseComes: true, borrowComes: true);
		var trickHeals = familiar.TrickHeals && TrickPvE.Info.EnoughLevelAndQuest();
		var fitting = safe && (boss ? trickHeals : stops && nature == OneWithNatureOrder.Tempered);
		var damage = TrickPvE.Info.EnoughLevelAndQuest()
			? (familiar.TrickPotency > 0f ? familiar.TrickPotency : 1f) * Hits(familiar.TrickRadius, boss, pack)
			: 0f;
		if (nature == OneWithNatureOrder.Tempered)
		{
			damage += familiar.ReleasePotency * Hits(familiar.ReleaseRadius, boss, pack);
		}

		// K6: on a board, the weakness bonus on the share of the familiar's damage whose source strikes each enemy's weakness,
		// over the battle's enemies (K1 over every source, A586).
		if (battle is { Length: > 0 })
		{
			var weak = 0f;
			foreach (var enemy in battle)
			{
				weak += WeakShare(familiar, enemy.Weakness, nature == OneWithNatureOrder.Tempered);
			}

			damage *= 1f + (CrucibleBoard.WeaknessBonus * weak / battle.Length);
		}

		// K4 (A587, A1215): a Soulkin familiar on a horn that spends One with Nature on Borrow brings Soul Crush, which
		// interrupts - worth it before a battle with an interrupt, learned or named by BossModReborn.
		var interrupts = nature == OneWithNatureOrder.Borrow && KinOf(pet) == BeastmasterKinType.Soulkin
			&& CrucibleBoard.CastsInterruptibly(battleRow);
		return new HornOption(pet, safe, fitting, damage, trickHeals, Interrupts: interrupts);
	}

	// K11 (concept 21, "Der einzige Unterbrecher für einen späteren Kampf", A643, A1215): the only Soulkin familiar of the
	// living team and its HP, when a horn spends One with Nature on Borrow, the battle about to start has no interrupt
	// and a battle still reachable on the board has one (all the board's battles while its ways are unread) - with what a
	// use costs in the dearest of those: its learned loss, unmeasured `unmeasured`; else null.
	private (BeastmasterPet Pet, uint Hp, uint Need)? SoleInterrupterAhead(uint board,
		List<(BeastmasterPet Pet, int Position, uint Hp, uint Full, int Rank)> candidates, uint battle, uint unmeasured)
	{
		if (CrucibleBoard.CastsInterruptibly(battle))
		{
			return null;
		}

		var borrowHorn = false;
		foreach (var horn in Horns)
		{
			borrowHorn |= EffectiveNature(horn) == OneWithNatureOrder.Borrow;
		}

		(BeastmasterPet Pet, uint Hp)? soul = null;
		foreach (var candidate in candidates)
		{
			if (KinOf(candidate.Pet) == BeastmasterKinType.Soulkin)
			{
				if (soul != null)
				{
					return null;
				}

				soul = (candidate.Pet, candidate.Hp);
			}
		}

		if (soul == null || !borrowHorn)
		{
			return null;
		}

		IEnumerable<uint> ahead = CrucibleRoute.BattlesAhead() is { } reachable ? reachable : CrucibleBoard.FightsOfBoard(board);
		var need = 0u;
		var found = false;
		foreach (var later in ahead)
		{
			if (later != battle && CrucibleBoard.CastsInterruptibly(later))
			{
				found = true;
				need = Math.Max(need, CrucibleBoard.UseLossIn(later) ?? unmeasured);
			}
		}

		return found ? (soul.Value.Pet, soul.Value.Hp, need) : null;
	}
}
