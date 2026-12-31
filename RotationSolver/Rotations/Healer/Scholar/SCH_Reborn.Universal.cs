namespace RotationSolver.Rotations.Healer.Scholar;

public sealed partial class SCH_Reborn : ScholarRotation
{
	// A Chain Stratagem due in the same weave goes first: the party's buff does not wait for the own tincture.
	protected override bool BurstMedicineWindow => (GroupBurstWindow || AttackTarget?.HasStatus(true, StatusID.ChainStratagem) == true)
		&& !(IsBurst && ChainStratagemPvE.CanUse(out _));
}
