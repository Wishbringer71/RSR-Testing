using System.Text.RegularExpressions;

namespace RotationSolver.Rotations.Ranged.Bard;

// Harmonic Arrow and The Warden's Paean in PvP (concept 25, "PvP: Jobs", A1507).
public partial class BardRotation
{
	private static readonly Regex StrikesStated = new(@"(?<strikes>\d+) Charge Potency: (?<value>[\d,]+) per strike", RegexOptions.Compiled);

	/// <summary>
	/// Harmonic Arrow spends every charge at once and brings most per charge with all of them: it goes at the cap or a GCD
	/// before it, and earlier when the charges there are defeat the target.
	/// </summary>
	private protected bool HarmonicArrowPays(out IAction? act)
	{
		return HarmonicArrowPvP.CanUse(out act, usedUp: true)
			&& (HarmonicArrowPvP.Cooldown.WillHaveXChargesGCD(HarmonicArrowPvP.Cooldown.MaxCharges, 1)
				|| (HarmonicArrowPvP.Target.Target is { } target && !target.OutlivesHit(0f)
					&& PvPDamageTaken.DamageToKill(target, false)
						<= StrikesPotency(HarmonicArrowPvP.Cooldown.CurrentCharges) * PvPDamageTaken.DamagePerPotency));
	}

	/// <summary>
	/// The Warden's Paean ahead of the affliction: its barrier nullifies the next one and then lowers the damage the player
	/// takes, so it goes while an enemy has him as his target.
	/// </summary>
	private protected bool PaeanAhead(out IAction? act)
	{
		act = null;
		return Player?.EnemiesOn() > 0
			&& TheWardensPaeanPvP.CanUse(out act, skipTargetStatusNeedCheck: true, targetOverride: TargetType.Self);
	}

	/// <summary>
	/// Returns the total potency Harmonic Arrow deals with that many charges, from the per-strike potencies its tooltip
	/// states; the potency stated first when that count is not listed, 0 when none is stated.
	/// </summary>
	private static float StrikesPotency(int charges)
	{
		foreach (Match match in StrikesStated.Matches(ActionTooltip.Text((uint)ActionID.HarmonicArrowPvP)))
		{
			if (int.TryParse(match.Groups["strikes"].Value, out var strikes) && strikes == charges
				&& float.TryParse(match.Groups["value"].Value.Replace(",", string.Empty), System.Globalization.CultureInfo.InvariantCulture, out var potency))
			{
				return strikes * potency;
			}
		}

		return ActionTooltip.TryStatedPotency((uint)ActionID.HarmonicArrowPvP, out var single) ? single : 0f;
	}
}
