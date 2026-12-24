namespace RotationSolver.Rotations.Healer.Scholar;

// Concept 25, "PvP: Jobs", A1509.
public partial class SCH_DefaultPVP
{
	// Deployment Tactics on a member spreads Galvanize; the last charge stays for Biolysis.
	[RotationDesc(ActionID.DeploymentTacticsPvP)]
	protected override bool DefenseSingleAbility(IAction nextGCD, out IAction? action)
	{
		return (DeploymentTacticsPvP.IsEnabled && OnMembers(DeploymentTacticsPvP).CanUse(out action, skipAoeCheck: true, targetFilter: SpreadsGalvanize))
			|| base.DefenseSingleAbility(nextGCD, out action);
	}

	// Seraph heals whom it finds, so one member in need is enough.
	[RotationDesc(ActionID.SummonSeraphPvP)]
	protected override bool HealSingleAbility(IAction nextGCD, out IAction? action)
	{
		return SummonSeraphPvP.CanUse(out action, usedUp: true) || base.HealSingleAbility(nextGCD, out action);
	}
}
