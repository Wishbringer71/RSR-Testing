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

	/// <summary>Whether the enhanced single-target reap can go from its side now and deals more than the area on all it hits.</summary>
	private static bool BeatsFromItsSide(IBaseAction single, EnemyPositional side, IBaseAction area)
	{
		return ActionTooltip.TrySideEnhancedPotency(single.ID, out var potency)
			&& ActionTooltip.TryPotencyOn(area.ID, area.Target.AffectedTargets?.Length ?? 1, out var total) && potency > total
			&& single.CanUse(out _, skipComboCheck: true)
			&& single.Target.Target is { } target && CanHitPositional(side, target);
	}
}
