using System.ComponentModel;

namespace RotationSolver.Rotations.Tank.Gunbreaker;

public sealed partial class GNB_Reborn : GunbreakerRotation
{
	protected override bool BurstMedicineWindow => HasNoMercy;

	protected override bool HasOwnArmsLengthPullRule => true;

	// The enemies around the gunbreaker, where Fated Circle and the Demon Slice combo strike: counted by Demon Slice,
	// which needs no cartridge and is learned at level 10, so Sonic Break is weighed with an empty gauge too.
	/// <summary>
	/// Returns the enemies around the gunbreaker, where Fated Circle and the Demon Slice combo strike, counted by Demon
	/// Slice's own target selection, so an empty gauge does not matter. 0 when Demon Slice cannot be used, for example
	/// while it is switched off or not learned.
	/// </summary>
	private int EnemiesAroundMe()
	{
		return DemonSlicePvE.CanUse(out _, skipComboCheck: true, skipAoeCheck: true) ? DemonSlicePvE.Target.AffectedTargets.Length : 0;
	}

	// The reference's count once Fated Circle is learned, before that by the damage of both.
	private bool GnashingFangStartsIn(int pack)
	{
		return FatedCirclePvE.EnoughLevel ? pack < 3 : ChainOutdamagesAreaCombo(pack);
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

	// Sonic Break by the reference's counts: up to 5 enemies; at 4 and 5 only where the target it was just chosen for lives
	// its whole stated duration by its measured time to kill, at 3 half of it; while that time is unknown, as before. Its
	// damage over time sits on one enemy, so in a large pack the GCD gives the others nothing. Asked after CanUse, which
	// picks that target.
	private bool SonicBreakWorthIn(int pack)
	{
		if (pack < 3)
		{
			return true;
		}

		if (pack > 5)
		{
			return false;
		}

		var ttk = SonicBreakPvE.Target.Target?.GetCorrectedTTK() ?? float.NaN;
		if (float.IsNaN(ttk) || !ActionTooltip.TryStatedDuration(SonicBreakPvE.ID, out var duration))
		{
			return true;
		}

		return ttk >= (pack == 3 ? duration / 2f : duration);
	}
}
