namespace RotationSolver.Rotations.Healer.Scholar;

public sealed partial class SCH_Reborn : ScholarRotation
{
	// A Chain Stratagem due in the same weave goes first: the party's buff does not wait for the own tincture.
	protected override bool BurstMedicineWindow => (GroupBurstWindow || AttackTarget?.HasStatus(true, StatusID.ChainStratagem) == true)
		&& !(IsBurst && ChainStratagemPvE.CanUse(out _));

	/// <summary>
	/// Accession, Concitation or Succor, the strongest learned first; each is asked, a player may have switched one off. Healing
	/// counts what they restore, so a barrier the scholar already carries does not hold them, nor does it when Emergency
	/// Tactics turns theirs into healing; as defence they go only for a barrier that is missing (concept 01, "Gelehrter: heilen
	/// unter der eigenen Barriere", A1853).
	/// </summary>
	private bool AreaBarrierSpell(bool heals, out IAction? act)
	{
		return AccessionPvE.CanUse(out act, skipCastingCheck: true, skipStatusProvideCheck: heals)
			|| ConcitationPvE.CanUse(out act, skipStatusProvideCheck: heals)
			|| SuccorPvE.CanUse(out act, skipStatusProvideCheck: heals);
	}
}
