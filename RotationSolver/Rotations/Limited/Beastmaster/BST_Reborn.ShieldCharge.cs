namespace RotationSolver.Rotations.Limited.Beastmaster;

/// <summary>
/// Concept 01, Beastmaster, W5 "Schildansturm auf ein Rudel vorn" (A1529): one charge of Shield Charge stays for the way to
/// the next pack, the others are damage.
/// </summary>
public sealed partial class BST_Reborn
{
	// The way to a next pack can follow this fight: not on a board of the Crucible, whose battles start apart, and not
	// while a boss fights - no pack follows before it falls.
	private static bool ShieldChargeWayFollows => !IsInCrucible && !DataCenter.BossInCombat;

	// Whether a charge may go as damage. With a single charge (below level 36) there is none to keep beside it.
	private bool ShieldChargeFree
		=> ShieldChargePvE.Cooldown.MaxCharges <= 1
			|| ShieldChargePvE.Cooldown.CurrentCharges > 1
			|| !ShieldChargeWayFollows;

	// W5 (A525, A528): Shield Charge stands ready with more than one enemy within reach and does not go - why, once per
	// fight and kind of reason, with the values at that moment. On 04.11.2026 it stood so for 23 s in a pull in the South
	// Shroud, and the files could not say why; the line then came 1,051 times in one afternoon, because the distance it
	// names changed every frame.
	/// <summary>
	/// Traces why Shield Charge stands ready with more than one enemy within reach and does not go, with the values at
	/// that moment: a line each time the kind of reason changes, so a kind that comes back is written again. The memory
	/// starts anew with each fight.
	/// </summary>
	private void WatchChargeHeld()
	{
		if (!InCombat || !ShieldChargePvE.EnoughLevel || !ShieldChargePvE.Cooldown.HasOneCharge || NumberOfHostilesInRange <= 1)
		{
			return;
		}

		string kind;
		string why;
		if (!ShieldChargePvE.IsEnabled)
		{
			kind = why = "the action is switched off in RSR";
		}
		else if (Service.Config.AoEType != RotationSolver.Configuration.ConfigTypes.AoEType.Full)
		{
			kind = "AoE setting";
			why = $"the AoE setting is {Service.Config.AoEType}";
		}
		else if (!ShieldChargeFree)
		{
			kind = "kept";
			why = "the last charge is kept for the way to the next pack";
		}
		else if (!ShieldChargePvE.CanUse(out _, usedUp: true))
		{
			var nearest = float.MaxValue;
			foreach (var hostile in DataCenter.AllHostileTargets)
			{
				if (hostile != null && !hostile.IsDead)
				{
					nearest = Math.Min(nearest, hostile.DistanceToPlayer());
				}
			}

			kind = "no target";
			why = $"no target it may take: nearest enemy {nearest:F1} y, melee range {DataCenter.JobRange:F0} y, no new "
				+ $"enemies {Service.Config.NoNewHostiles}, else BossModReborn's dash check or the action's own conditions";
		}
		else
		{
			kind = "reach";
			why = $"its target reaches {ShieldChargePvE.Target.AffectedTargets?.Length ?? 0} enemy";
		}

		if (kind != _chargeHeld)
		{
			_chargeHeld = kind;
			DefenseTrace.Line($"Shield Charge held with {NumberOfHostilesInRange} enemies in range: {why}");
		}
	}
}
