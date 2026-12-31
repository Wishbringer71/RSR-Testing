namespace RotationSolver.Rotations.Melee.Ninja;

public sealed partial class NIN_Reborn
{
	// Under Ten Chi Jin the game lets only ninjutsu through.
	/// <summary>
	/// True while the effect of Trick Attack or Kunai's Bane runs and no ninjutsu is being prepared, by mudra or under
	/// Ten Chi Jin, where the game lets only ninjutsu through; a Rabbit Medium counts as none. The tincture waits for
	/// this.
	/// </summary>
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
