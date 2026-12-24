namespace RotationSolver.Rotations.Tank.Gunbreaker;

public partial class GunbreakerRotation
{
	static partial void ModifyRelentlessRushPvP(ref ActionSetting setting)
	{
		// One enemy is enough by default: each enemy takes its hits, and the 25 % less damage holds, and a full gauge
		// that waits for a third enemy charges no further (concept 25, "PvP: Limit Break", A1348).
		setting.CreateConfig = () => new ActionConfig()
		{
			AoeCount = 1,
		};
	}

	/// <summary>
	/// Rough Divide grants No Mercy: it goes ahead of Gnashing Fang and Fated Circle, whose follow-ups gain most from it, or
	/// where a charge would be lost. The last charge stays for the player's movement command (concept 25, "PvP: Jobs", A1506).
	/// </summary>
	private protected bool RoughDividePays(IAction nextGCD, out IAction? act)
	{
		act = null;
		return !StatusHelper.PlayerHasStatus(true, StatusID.NoMercy_3042)
			&& (nextGCD.IsTheSameTo(true, ActionID.GnashingFangPvP, ActionID.FatedCirclePvP)
				|| RoughDividePvP.Cooldown.WillHaveXChargesGCD(RoughDividePvP.Cooldown.MaxCharges, 1))
			&& RoughDividePvP.CanUse(out act);
	}
}
