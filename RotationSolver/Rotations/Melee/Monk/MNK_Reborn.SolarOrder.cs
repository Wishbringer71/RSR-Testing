namespace RotationSolver.Rotations.Melee.Monk;

public sealed partial class MNK_Reborn
{
	/// <summary>
	/// Picks the next weaponskill of a Solar sequence: of the forms it still lacks, the one of least stated potency
	/// with its form's Fury, so the strongest falls last. Leaping Opo's certain critical hit is left out. One without a
	/// stated potency counts as strongest; ties keep the order raptor, coeurl, opo-opo.
	/// </summary>
	private bool WeakestSolarStep(out IAction? act)
	{
		act = null;
		var least = float.MaxValue;
		if (!BeastChakrasContains(BeastChakra.Raptor) && RaptorForm(out var raptor))
		{
			TakeIfWeaker(raptor, RaptorFury > 0, ref act, ref least);
		}

		if (!BeastChakrasContains(BeastChakra.Coeurl) && CoerlForm(out var coeurl))
		{
			TakeIfWeaker(coeurl, CoeurlFury > 0, ref act, ref least);
		}

		if (!BeastChakrasContains(BeastChakra.OpoOpo) && OpoOpoForm(out var opo))
		{
			TakeIfWeaker(opo, OpoOpoFury > 0, ref act, ref least);
		}

		return act != null;
	}

	/// <summary>
	/// Replaces act and least with the candidate when none is chosen yet or its tooltip potency is lower than least; a
	/// null candidate changes nothing, and one without a stated potency counts as float.MaxValue.
	/// </summary>
	private static void TakeIfWeaker(IAction? candidate, bool fury, ref IAction? act, ref float least)
	{
		if (candidate == null)
		{
			return;
		}

		var potency = ActionTooltip.TryHitPotency(candidate.AdjustedID, fury, out var stated) ? stated : float.MaxValue;
		if (act == null || potency < least)
		{
			act = candidate;
			least = potency;
		}
	}
}
