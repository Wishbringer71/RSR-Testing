namespace RotationSolver.Rotations.Melee.Ninja;

public sealed partial class NIN_Reborn
{
	// Under Ten Chi Jin the game lets only ninjutsu through.
	protected override bool BurstMedicineWindow => InTrickAttack && NoNinjutsu;

	/// <summary>
	/// Whether RSR opens the window at all: Trick Attack or Kunai's Bane learned, switched on and the burst on, and a
	/// Ninjutsu that grants the Shadow Walker they need. What waits for the window or prepares it goes without it otherwise
	/// (concept 14, "Alle Jobs: warten auf eine Aktion, die RSR nicht drückt", A1557).
	/// </summary>
	private bool TrickComes => Presses(TrickAction, inBurst: true) && CanPrepare(JinPvE) && (CanPrepare(SuitonPvE) || CanPrepare(HutonPvE));

	/// <summary>
	/// Trick Attack or Kunai's Bane waits for the next fight: Suiton and Kassatsu, which only prepare it, wait with it
	/// (concept 14, "Ninja: das Fenster um Kunai's Bane", A1292).
	/// </summary>
	private bool TrickWaits => !InTrickAttack && TrickComes && TrickAction.HeldForTheNextFight(AttackTarget);
}
