namespace RotationSolver.Rotations.Ranged.Bard;

// The Warden's Paean ahead of an affliction (concept 25, "PvP: Jobs", A1507).
public sealed partial class BRD_DefaultPvP
{
	[RotationDesc(ActionID.TheWardensPaeanPvP)]
	protected override bool DefenseSingleAbility(IAction nextGCD, out IAction? action)
	{
		return PaeanAhead(out action) || base.DefenseSingleAbility(nextGCD, out action);
	}
}
