using System.ComponentModel;

namespace RotationSolver.Rotations.Tank.Gunbreaker;

public sealed partial class GNB_Reborn : GunbreakerRotation
{
	protected override bool BurstMedicineWindow => HasNoMercy;

	protected override bool HasOwnArmsLengthPullRule => true;

	// The reference's count once Fated Circle is learned, before that by the damage of both.
	private bool GnashingFangStartsIn(int pack)
	{
		return FatedCirclePvE.EnoughLevel ? pack < ReferencePack : ChainOutdamagesAreaCombo(pack);
	}

	// A cartridge on Fated Circle where its own count of enemies is met (2 by default, the reference's too), otherwise on
	// Burst Strike: the same spend, one hit on everybody around instead of a bigger one on the target. Before Fated Circle is
	// learned, Burst Strike only where it deals more than the area combo on this pack (A1426).
	private bool CartridgeSpender(int pack, out IAction? act)
	{
		if (FatedCirclePvE.CanUse(out act))
		{
			return true;
		}

		return (FatedCirclePvE.EnoughLevel || OutdamagesAreaCombo(pack, ActionID.BurstStrikePvE)) && BurstStrikePvE.CanUse(out act);
	}

	// The Gnashing Fang chain with its continuations once learned, for the count of enemies below Fated Circle.
	private bool ChainOutdamagesAreaCombo(int pack)
	{
		var extra = 0f;
		if (ContinuationPvE.EnoughLevel)
		{
			foreach (var follow in (ReadOnlySpan<ActionID>)[ActionID.JugularRipPvE, ActionID.AbdomenTearPvE, ActionID.EyeGougePvE])
			{
				_ = ActionTooltip.TryStatedPotency((uint)follow, out var potency);
				extra += potency;
			}
		}

		return OutdamagesAreaCombo(pack, extra, ActionID.GnashingFangPvE, ActionID.SavageClawPvE, ActionID.WickedTalonPvE);
	}

	private bool OutdamagesAreaCombo(int pack, ActionID single)
	{
		return OutdamagesAreaCombo(pack, 0f, single);
	}

	// Whether these GCDs on one enemy, with what their follow-ups add, deal more than as many GCDs of the Demon Slice combo on
	// the pack, by the tooltips of the running patch; true where a text states no potency, which keeps the single target.
	private bool OutdamagesAreaCombo(int pack, float extra, params ReadOnlySpan<ActionID> singles)
	{
		if (!TryPotencyPerGcd(out var area, DemonSlicePvE, DemonSlaughterPvE))
		{
			return true;
		}

		var total = extra;
		foreach (var single in singles)
		{
			if (!ActionTooltip.TryStatedPotency((uint)single, out var potency))
			{
				return true;
			}

			total += potency;
		}

		return total > area * pack * singles.Length;
	}
}
