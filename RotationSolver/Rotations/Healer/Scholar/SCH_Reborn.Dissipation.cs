namespace RotationSolver.Rotations.Healer.Scholar;

public sealed partial class SCH_Reborn
{
	/// <summary>
	/// Whether Dissipation goes once the gauge is empty (concept 01, "Energy Drain vor Aetherflow und Dissipation", A1603):
	/// in the burst with Aetherflow recasting, and either the fairy has nothing left to give up, or the boss dies and the
	/// stacks carry over, or Chain Stratagem is on the target. Energy Drain empties the gauge for Dissipation only then - by
	/// Dissipation's recast alone it burned every stack at once while Dissipation waited for Chain Stratagem.
	/// </summary>
	private bool DissipationDue => IsBurst && AetherflowPvE.Cooldown.IsCoolingDown
		&& ((!WaitsFor(SummonSeraphPvE) && SeraphTime <= 0 && !WaitsFor(WhisperingDawnPvE) && !WaitsFor(FeyBlessingPvE))
			|| (AttackTarget is { } boss && boss.IsBossFromTTK() && boss.IsDying())
			|| (ShouldDissipate && AttackTarget?.HasStatus(true, StatusID.ChainStratagem) == true));
}
