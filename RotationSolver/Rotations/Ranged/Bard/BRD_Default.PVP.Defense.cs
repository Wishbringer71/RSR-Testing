namespace RotationSolver.Rotations.Ranged.Bard;

// The Warden's Paean ahead of an affliction (concept 25, "PvP: Jobs", A1507).
/// <summary>
/// Defines the default PvP rotation of the Bard: its options, abilities and GCDs. This part puts The Warden's Paean
/// ahead of an affliction under single-target defence.
/// </summary>
public sealed partial class BRD_DefaultPvP
{
	[RotationDesc(ActionID.TheWardensPaeanPvP)]
	protected override bool DefenseSingleAbility(IAction nextGCD, out IAction? action)
	{
		return PaeanAhead(out action) || base.DefenseSingleAbility(nextGCD, out action);
	}
}
