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

	/// <summary>
	/// Kassatsu runs without Shadow Walker, and a mudra charge is there before Trick Attack or Kunai's Bane comes back: the
	/// strong ninjutsu takes Kassatsu now and Suiton follows on that charge. Without such a charge Suiton takes Kassatsu
	/// (concept 01, "Flächenwahl nach Potenz").
	/// </summary>
	private bool SuitonFollowsKassatsu => !IsShadowWalking
		&& TenPvE.Cooldown.ReadyWithin(TrickAttackPvE.Cooldown.RecastTimeRemainOneCharge);

	/// <summary>
	/// The enemies around the Ninja live through Doton's duration and stay in the patch; a pack still following its tank walks
	/// out of it (concept 03, "Schadensflächen erst, wo die Gegner bleiben", A345, A350).
	/// </summary>
	private bool DotonHolds => DotonOutlived && (!Service.Config.DamageAreasWhereEnemiesStay || DamageAreaSettled(DotonPvE));
}
