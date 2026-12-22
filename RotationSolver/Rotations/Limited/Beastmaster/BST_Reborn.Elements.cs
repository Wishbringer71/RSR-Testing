namespace RotationSolver.Rotations.Limited.Beastmaster;

/// <summary>Concept 21, K5 stage 3 (A1242): Strut and Formic Pheromones against enemies that strike with their element.</summary>
public sealed partial class BST_Reborn
{
	// Before a battle: an enemy of it strikes with an element this Release takes a share off.
	private static bool WardsElementOf(FamiliarProfile familiar, CrucibleBoard.Enemy[]? battle)
	{
		if (familiar.ReleaseWardsElements == 0 || battle == null)
		{
			return false;
		}

		foreach (var enemy in battle)
		{
			if (CrucibleBoard.StrikesWith(enemy, familiar.ReleaseWardsElements))
			{
				return true;
			}
		}

		return false;
	}

	// In the fight: one of the enemies fighting now does. Outside the Crucible no element is known.
	private static bool WardsAttackersElement(FamiliarProfile familiar)
	{
		if (familiar.ReleaseWardsElements == 0 || !IsInCrucible)
		{
			return false;
		}

		foreach (var hostile in DataCenter.AllHostileTargets)
		{
			if (hostile != null && !hostile.IsDead && hostile.InCombat()
				&& CrucibleBoard.StrikesWith(hostile.NameId, familiar.ReleaseWardsElements))
			{
				return true;
			}
		}

		return false;
	}
}
