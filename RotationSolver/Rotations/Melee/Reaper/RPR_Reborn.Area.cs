namespace RotationSolver.Rotations.Melee.Reaper;

public sealed partial class RPR_Reborn
{
	/// <summary>
	/// Whether Guillotine or Executioner's Guillotine, asked after its <c>CanUse</c>, goes ahead of the single-target reaps:
	/// unless Gallows or Gibbet beats it on the enemies it hits; that takes its
	/// enhancing status and its side, where the Reaper stands already or True North counts for it (concept 14,
	/// "AoE-Schwellen aller Jobs", A1739). Without both the area brings more from the number of enemies it asks for.
	/// </summary>
	private static bool AreaReapPays(IBaseAction area, IBaseAction gallows, IBaseAction gibbet)
	{
		return !(HasEnhancedGallows && BeatsFromItsSide(gallows, EnemyPositional.Rear, area))
			&& !(HasEnhancedGibbet && BeatsFromItsSide(gibbet, EnemyPositional.Flank, area));
	}

	/// <summary>
	/// Whether Communio can still be cast before Enshroud ends if this GCD goes to another action. While it can, the last
	/// shroud is kept for it: Communio and the Perfectio it may open bring far more than a Reaping (concept 01, "Communio beim
	/// letzten Lemuren-Stapel", A1756).
	/// </summary>
	private bool CommunioStillComes => CommunioPvE.EnoughLevel && CommunioPvE.IsEnabled
		&& StatusHelper.PlayerStatusTime(true, StatusID.Enshrouded)
			>= DataCenter.DefaultGCDRemain + DataCenter.DefaultGCDTotal + CommunioPvE.Info.CastTime;

	/// <summary>
	/// Harvest Moon, as an area attack on the number of enemies it asks for or on whatever it can reach. In melee reach it asks for Death's Design where the
	/// option does; out of it, it is the ranged GCD of a Reaper who keeps away, and waiting for a debuff that cannot be
	/// applied from there loses it (concept 14, "Schnitter", A743).
	/// </summary>
	private bool HarvestMoonGoes(bool onSeveral, out IAction? act)
	{
		return HarvestMoonPvE.CanUse(out act, skipAoeCheck: !onSeveral) && InCombat && !HasSoulReaver
			&& HarvestMoonPvE.Target.Target is { } target
			&& (!HarvestMoonNeedsDD || target.HasStatus(true, StatusID.DeathsDesign) || target.DistanceToPlayer() > ShadowOfDeathPvE.Info.Range);
	}

	/// <summary>Whether the enhanced single-target reap can go from its side now and deals more than the area on all it hits.</summary>
	private static bool BeatsFromItsSide(IBaseAction single, EnemyPositional side, IBaseAction area)
	{
		return ActionTooltip.TrySideEnhancedPotency(single.ID, out var potency)
			&& ActionTooltip.TryPotencyOn(area.ID, area.Target.AffectedTargets?.Length ?? 1, out var total) && potency > total
			&& single.CanUse(out _, skipComboCheck: true)
			&& single.Target.Target is { } target && CanHitPositional(side, target);
	}
}
