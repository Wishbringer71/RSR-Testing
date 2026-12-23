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
}
