namespace RotationSolver.Rotations.Magical.BlackMage;

public sealed partial class BLM_Reborn
{
	/// <summary>
	/// Whether the fire phase under way is worth more after a pause in combat than the best preparation in Umbral Ice
	/// (concept 01, "BLM", A1464). In combat Umbral Soul gives one stack and one heart per GCD, and Transpose drops the
	/// Astral Souls. While Flare Star is still ahead, every stand of the phase is worth more than Umbral Ice III with three
	/// hearts and full MP; after it, or without the MP for it, less - whatever the length of the pause. Below the level of
	/// Flare Star the balance turns at about half the MP. With Manafont ready the phase goes on after Despair.
	/// </summary>
	private bool KeepsFirePhase => InCombat
		&& (ManafontReady
			|| (CanUseFlareStar ? CanReachFlareStarViaFireIvST || CanReachFlareStarViaFlareST : CurrentMp >= MaxMp - CurrentMp));

	/// <summary>
	/// Manafont in a pause in combat, once the fire phase has no MP left: full MP, three hearts and Paradox before the enemy
	/// is back, and no GCD spent on ice (concept 01, "BLM", A1464).
	/// </summary>
	private bool ManafontInPause(out IAction? act)
	{
		act = null;
		return InCombat && IsDowntimeReady && NeedManafont
			&& ManafontPvE.CanUse(out act, skipStatusProvideCheck: true, skipCastingCheck: true);
	}
}
