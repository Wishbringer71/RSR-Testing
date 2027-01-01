namespace RotationSolver.Rotations.Ranged.Machinist;

// Concept 14, "Maschinist": what the potencies say on several enemies.
public sealed partial class MCH_Reborn
{
	/// <summary>
	/// Picks the GCD while Bioblaster can go: Excavator and Chain Saw first, which bring more on any number of enemies,
	/// then Air Anchor while Bioblaster reaches no more than the number it asks for (660 potency and 20 Battery against 300
	/// on each), otherwise Bioblaster. Ask Bioblaster for <c>CanUse</c> first.
	/// </summary>
	private bool ToolOnPack(out IAction? act)
	{
		return ExcavatorPvE.CanUse(out act)
			|| ChainSawPvE.CanUse(out act)
			|| (HotShotMasteryTrait.EnoughLevel && BioblasterPvE.Target.AffectedTargets.Length <= BioblasterPvE.Config.AoeCount && AirAnchorPvE.CanUse(out act))
			|| BioblasterPvE.CanUse(out act, usedUp: true);
	}
}
