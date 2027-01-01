namespace RotationSolver.Rotations.Healer.Scholar;

public sealed partial class SCH_Reborn : ScholarRotation
{
	/// <summary>
	/// A damage over time keeps the buffs it was applied under, so Baneful Impaction waits for the raid buffs this party
	/// has - no longer than the first of them that runs, or the own Chain Stratagem, lasts, and not on a target that falls before Impact Imminent ends
	/// (concept 01, "Baneful Impaction unter den Gruppenbuffs", A1301).
	/// </summary>
	private bool BanefulImpactionDue =>
		HasBuffs
		|| PartyBuffEndsWithinGcd(1)
		// Not in the moment after the cast, while the debuff may not be on the target yet.
		|| (!IsLastAction(ActionID.ChainStratagemPvE) && (AttackTarget?.WillStatusEndGCD(1, 0, true, StatusID.ChainStratagem) ?? true))
		|| AttackTarget?.GetTTK() < StatusHelper.PlayerStatusTime(true, StatusID.ImpactImminent);
}
