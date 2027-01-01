using System.Globalization;
using System.Text.RegularExpressions;

namespace RotationSolver.Engine.Helpers;

internal static partial class ActionTooltip
{
	private static readonly Regex StatedBarragePotency = new(@"Barrage Potency: (?<value>\d[\d,]*)", RegexOptions.Compiled);
	private static readonly Regex StatedSideEnhancedPotency = new(@"(?:Flank|Rear) Enhanced Potency: (?<value>\d[\d,]*)", RegexOptions.Compiled);
	private static readonly Regex StatedImpactBonus = new(@"potency of Impact by (?<value>\d+)", RegexOptions.Compiled);

	/// <summary>
	/// What one step of a combo hits for: its combo potency where the tooltip states one, otherwise its potency, and what
	/// every further enemy takes after the stated falloff (A1465). False when the tooltip states no potency.
	/// </summary>
	public static bool TryStepPotency(uint actionId, out float first, out float further)
	{
		further = 0f;
		if (!TryStatedKept(actionId, StatedComboPotency, out first) && !TryStatedKept(actionId, StatedPotency, out first))
		{
			return false;
		}

		further = TryStatedKept(actionId, StatedFalloff, out var falloff) ? first * (1f - (falloff / 100f)) : first;
		return true;
	}

	/// <summary>
	/// The highest combo potency the tooltip of <paramref name="actionId"/> states, from its flank or rear where it names
	/// one; false where it states none.
	/// </summary>
	public static bool TryHighestComboPotency(uint actionId, out float potency)
	{
		return TryStatedHighestKept(actionId, StatedComboPotency, out potency);
	}

	/// <summary>The points <paramref name="actionId"/> puts on every gauge its tooltip names, added up (A1465).</summary>
	public static float GaugeGainOfAll(uint actionId)
	{
		var sum = 0f;
		foreach (Match match in StatedGaugeGain.Matches(Text(actionId)))
		{
			sum += int.Parse(match.Groups["value"].ValueSpan, CultureInfo.InvariantCulture);
		}

		return sum;
	}

	/// <summary>The potency <paramref name="actionId"/> has under Barrage, as its tooltip states it; false where it names none.</summary>
	public static bool TryBarragePotency(uint actionId, out float potency)
	{
		return TryStatedKept(actionId, StatedBarragePotency, out potency);
	}

	/// <summary>
	/// The potency <paramref name="actionId"/> has from its side and under its own enhancing status together ("Flank Enhanced
	/// Potency: 620", the Reaper's Gibbet and Gallows); false where it names none.
	/// </summary>
	public static bool TrySideEnhancedPotency(uint actionId, out float potency)
	{
		return TryStatedKept(actionId, StatedSideEnhancedPotency, out potency);
	}

	/// <summary>What <paramref name="actionId"/> adds to Impact ("Increases the potency of Impact by 50"); false where it names nothing.</summary>
	public static bool TryImpactBonus(uint actionId, out float bonus)
	{
		return TryStatedKept(actionId, StatedImpactBonus, out bonus);
	}
}
