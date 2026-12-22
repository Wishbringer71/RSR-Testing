namespace RotationSolver.Rotations.Limited.Beastmaster;

/// <summary>Concept 01, B2 "Heilung und Schutz vor Schaden und TP" (A1238): the healing Trick before damage and TP.</summary>
public sealed partial class BST_Reborn
{
	// What a familiar on a horn does for you, in the order B3 keeps it out at equal value: the healing of a Trick lasts only
	// while it is out, the protection of a Release or Borrow runs on after it left.
	private enum HornKept : byte
	{
		Neither,
		WardsPartly,
		Protecting,
		Healing,
	}

	private HornKept KeptOn(HornOrder horn)
	{
		return TrickHealsOnHorn(horn) ? HornKept.Healing
			: HornIsSafe(horn) ? HornKept.Protecting
			: WardsPartlyOnHorn(horn) ? HornKept.WardsPartly
			: HornKept.Neither;
	}

	// C4 (A644, A1239, A1242): the horn's Release comes with the call and keeps off a part of the damage no source puts a
	// figure on: it lowers the attackers' accuracy, where that lands, or on a board takes 15 % off an element one of them
	// strikes with. So it counts only where nothing that heals or protects does.
	private bool WardsPartlyOnHorn(HornOrder horn)
	{
		return FamiliarOf(PetOnHorn(horn)) is { } familiar && EffectiveNature(horn) == OneWithNatureOrder.Tempered
			&& (BattlehornMasteryIiTrait.EnoughLevel || !TemperedReleasePvE.Cooldown.IsCoolingDown)
			&& (LowersAttackersAccuracy(familiar) || WardsAttackersElement(familiar));
	}

	// C4 in danger: the first ready horn that keeps off a part of the damage, while none that heals or protects is ready or
	// back within a GCD.
	private HornOrder? FirstPartlyWardingHorn()
	{
		if (FirstSafeReadyHorn() != null || SafeHornReadyWithin(DataCenter.DefaultGCDTotal))
		{
			return null;
		}

		foreach (var horn in ConfiguredHornOrder())
		{
			if (HornReady(horn) && WardsPartlyOnHorn(horn))
			{
				return horn;
			}
		}

		return null;
	}

	private const string PartlyReason = "you are in danger, it keeps off a part of the damage and none that heals or protects is ready";

	// The familiar out heals you with its Trick, and you need it: you are in danger, or without it you would fall before
	// relief comes (A636).
	private bool HealingTrickOwed => HornBySituation && ActiveBattlehorn != 0
		&& ((InDanger && TrickHealsOnHorn((HornOrder)ActiveBattlehorn)) || HealerFamiliarHolds());

	// The healing Trick owed goes as soon as it is ready - not behind the axes, their wait for the finisher or your TP -,
	// and Rallying Cheer when its TP are what the Trick lacks.
	private bool HealingTrickNow(out IAction? act)
	{
		act = null;
		if (!HealingTrickOwed)
		{
			return false;
		}

		if (PetTPCount >= TrickTPNeed)
		{
			if (!IsLastAction(true, PartingBlowPvE) && TrickPvE.CanUse(out act, skipStatusNeed: true))
			{
				TraceHorn($"healing Trick of {CurrentPet} goes first: you need it, familiar TP {PetTPCount}");
				return true;
			}

			return false;
		}

		if (PetTPCount + RallyingCheerTPRestore >= TrickTPNeed && RallyingCheerPvE.CanUse(out act))
		{
			TraceHorn($"Rallying Cheer for the healing Trick of {CurrentPet}: familiar TP {PetTPCount} + {RallyingCheerTPRestore}");
			return true;
		}

		return false;
	}
}
