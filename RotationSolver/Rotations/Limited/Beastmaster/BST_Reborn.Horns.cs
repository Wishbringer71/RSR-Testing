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
		var trickStops = !boss && familiar.TrickStops && familiar.TrickRadius > 0f && OpenTo(battle, CrucibleBoard.Ailment.Sleep);
		var safe = SafeBy(familiar, nature, stops, trickStops, releaseComes: true, borrowComes: true);
		// K5 stages 2 and 3 (A644, A1239, A1242): a Release that lowers the enemies' accuracy by a stated figure, where none
		// resists Blind, or that takes a share off an element one of them strikes with, fills a required place only where none
		// that heals or protects does.
		var partly = !safe && nature == OneWithNatureOrder.Tempered
			&& ((familiar.ReleaseLowersAccuracy && OpenTo(battle, CrucibleBoard.Ailment.Blind)) || WardsElementOf(familiar, battle));
		var trickHeals = familiar.TrickHeals && TrickPvE.Info.EnoughLevelAndQuest();
		var fitting = safe && (boss ? trickHeals : trickStops || (stops && nature == OneWithNatureOrder.Tempered));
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
		return new HornOption(pet, safe, fitting, damage, trickHeals, Interrupts: interrupts, WardsPartly: partly);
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

	// K6, K14 (A662): a familiar as the horn choice weighs it on a board - its share of HP, synced rank, whether its HP
	// outlast the largest loss of a use on this board, and its feed: damage times its feed's pace (damage dealt, haste,
	// critical hit rate; A830), the loss times (1 - its Damage Taken). The same for the battle about to start and for the
	// final fight's plan.
	private HornOption BoardOption(BeastmasterPet pet, HornOrder horn, bool boss, int pack, CrucibleBoard.Enemy[] enemies,
		uint hp, uint full, int rank, uint battle = 0)
	{
		var (dealt, taken) = FeedFactors(pet);
		var option = Option(pet, horn, boss, pack, enemies, battle);
		return option with
		{
			// K16 (A711, A1225): the part of the estimate its Trick and Release carry corrected by the familiar's measured
			// damage per potency in this fight against what the estimate expects of those two, over the same ratio of the
			// others measured there; its auto-attack and Parting Blow keep the estimate.
			Damage = option.Damage * dealt * Corrected(MeasuredPart(pet, horn, enemies),
				CrucibleBoard.FamiliarHitFactor(battle, pet, familiar => ExpectedPerPotency(familiar, enemies))),
			Health = hp / (float)full,
			Rank = rank,
			Lasts = LossPerUse(battle) is var loss && (loss == 0u || hp > loss * taken),
		};
	}

	// K16 (A711, A1225): the factor the estimate lays on the potency of a familiar's measured sources, Trick and Release,
	// against these enemies - the weakness bonus on the share of those two that strikes each enemy's weakness; the
	// auto-attack is not measured per potency and stays out of it.
	private static float ExpectedPerPotency(BeastmasterPet pet, CrucibleBoard.Enemy[] enemies)
	{
		if (FamiliarOf(pet) is not { } familiar || enemies.Length == 0)
		{
			return 1f;
		}

		var weak = 0f;
		foreach (var enemy in enemies)
		{
			weak += WeakShare(familiar, enemy.Weakness, true, measured: true);
		}

		return 1f + (CrucibleBoard.WeaknessBonus * weak / enemies.Length);
	}

	// K16 (A1225): the share of a familiar's estimated damage on this horn that its Trick and Release carry - their shares
	// of familiar damage with the bonus of the weakness they strike, over all its sources with theirs (K1); 1 while the
	// shares are unknown or there are no enemies to weigh.
	private float MeasuredPart(BeastmasterPet pet, HornOrder horn, CrucibleBoard.Enemy[] enemies)
	{
		var shares = CrucibleBoard.FamiliarDamageShares;
		var release = EffectiveNature(horn) == OneWithNatureOrder.Tempered;
		var measured = shares.Trick + (release ? shares.Release : 0f);
		var all = measured + shares.Auto + shares.Parting;
		if (FamiliarOf(pet) is not { } familiar || enemies.Length == 0 || measured <= 0f || all <= 0f)
		{
			return 1f;
		}

		float weakMeasured = 0f, weakAll = 0f;
		foreach (var enemy in enemies)
		{
			weakMeasured += WeakShare(familiar, enemy.Weakness, release, measured: true);
			weakAll += WeakShare(familiar, enemy.Weakness, release);
		}

		var bonus = CrucibleBoard.WeaknessBonus;
		return measured * (1f + (bonus * weakMeasured / enemies.Length)) / (all * (1f + (bonus * weakAll / enemies.Length)));
	}

	// K16 (A1225): the estimate with the measured factor on the part its measured sources carry, the rest as estimated.
	private static float Corrected(float part, float factor) => (part * factor) + 1f - part;
}
