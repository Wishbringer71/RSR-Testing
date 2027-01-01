namespace RotationSolver.Rotations.Melee.Ninja;

// Concept 01, NIN, "Meisui geht erst, wenn seine 50 Ninki in die Leiste passen" and "Flächenwahl nach Potenz" (A1764).
public sealed partial class NIN_Reborn
{
	/// <summary>The gauge holds no more.</summary>
	private const byte NinkiMax = 100;

	/// <summary>Whether the gauge, with what actionId puts on it by its tooltip, would pass its maximum.</summary>
	private static bool NinkiOverflowsWith(uint actionId) => Ninki + ActionTooltip.GaugeGain(actionId) > NinkiMax;

	/// <summary>
	/// Spends 50 Ninki: Hellfrog Medium or its upgrade where it deals more to the enemies it reaches, else Bhavacakra or
	/// its upgrade. False when neither can go.
	/// </summary>
	private bool SpendNinki(out IAction? act)
	{
		return (HellfrogMediumPvE.CanUse(out act, skipAoeCheck: !BhavacakraPvE.EnoughLevel)
				&& (!BhavacakraPvE.EnoughLevel || HellfrogOutdamagesBhavacakra(HellfrogMediumPvE.Target.AffectedTargets.Length)))
			|| BhavacakraPvE.CanUse(out act);
	}

	/// <summary>
	/// Meisui, and ahead of it a spender while its 50 Ninki do not fit on the gauge: they would be lost, and the spender after
	/// Meisui carries its higher potency all the same. With no spender usable Meisui goes at once, before Shadow Walker ends.
	/// </summary>
	private bool MeisuiWithRoom(out IAction? act)
	{
		if (!MeisuiPvE.CanUse(out act))
		{
			return false;
		}

		if (NinkiOverflowsWith(MeisuiPvE.ID) && SpendNinki(out var spender))
		{
			act = spender;
		}

		return true;
	}
}
