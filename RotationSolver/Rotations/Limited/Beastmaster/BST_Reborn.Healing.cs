namespace RotationSolver.Rotations.Limited.Beastmaster;

/// <summary>Concept 01, B2 "Heilung und Schutz vor Schaden und TP" (A1238): the healing Trick before damage and TP.</summary>
public sealed partial class BST_Reborn
{
	// What a familiar on a horn does for you, in the order B3 keeps it out at equal value: the healing of a Trick lasts only
	// while it is out, the protection of a Release or Borrow runs on after it left.
	private enum HornKept : byte
	{
		Neither,
		Protecting,
		Healing,
	}

	private HornKept KeptOn(HornOrder horn)
	{
		return TrickHealsOnHorn(horn) ? HornKept.Healing : HornIsSafe(horn) ? HornKept.Protecting : HornKept.Neither;
	}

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
