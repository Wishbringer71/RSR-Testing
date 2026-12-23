namespace RotationSolver.Rotations.Melee.Ninja;

public sealed partial class NIN_Reborn
{
	/// <summary>
	/// Trick Attack or Kunai's Bane waits for the next fight: Suiton and Kassatsu, which only prepare it, wait with it
	/// (concept 14, "Ninja: das Fenster um Kunai's Bane", A1292).
	/// </summary>
	private bool TrickWaits => !InTrickAttack && TrickAction.IsEnabled && TrickAction.HeldForTheNextFight(CurrentTarget);
}
