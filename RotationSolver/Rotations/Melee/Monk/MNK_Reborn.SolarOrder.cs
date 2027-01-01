namespace RotationSolver.Rotations.Melee.Monk;

public sealed partial class MNK_Reborn
{
	/// <summary>
	/// Picks the next weaponskill of a Solar sequence: of the forms it still lacks, the one of least stated potency
	/// with its form's Fury, so the strongest falls last. A certain critical hit counts with the least critical factor, an
	/// area weaponskill with every enemy it strikes. One without a stated potency counts as strongest; ties keep the order raptor, coeurl, opo-opo.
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
	/// Replaces act and least with the candidate when none is chosen yet or it deals less than least (<see cref="FormHit"/>, on every
	/// enemy it strikes); a null candidate changes nothing, and one without a stated potency counts as float.MaxValue.
	/// </summary>
	private static void TakeIfWeaker(IAction? candidate, bool fury, ref IAction? act, ref float least)
	{
		if (candidate is not IBaseAction weaponskill)
		{
			return;
		}

		var potency = FormHit(weaponskill, fury, true, out var hit)
			? hit * Math.Max(1, weaponskill.Target.AffectedTargets?.Length ?? 1)
			: float.MaxValue;
		if (act == null || potency < least)
		{
			act = candidate;
			least = potency;
		}
	}
}
