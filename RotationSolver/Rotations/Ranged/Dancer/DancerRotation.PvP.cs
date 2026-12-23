namespace RotationSolver.Rotations.Ranged.Dancer;

public partial class DancerRotation
{
	static partial void ModifyContradancePvP(ref ActionSetting setting)
	{
		// One enemy is enough by default: a charmed enemy is out of the fight, and a full gauge
		// that waits for a third enemy charges no further (concept 25, "PvP: Limit Break", A1348).
		setting.CreateConfig = () => new ActionConfig()
		{
			AoeCount = 1,
		};
	}
}
