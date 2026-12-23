namespace RotationSolver.Rotations.Healer.Scholar;

public partial class ScholarRotation
{
	static partial void ModifySeraphismPvP(ref ActionSetting setting)
	{
		// One enemy is enough by default: its effects are on the player alone, and a full gauge
		// that waits for a third enemy charges no further (concept 25, "PvP: Limit Break", A1348).
		setting.CreateConfig = () => new ActionConfig()
		{
			AoeCount = 1,
		};
	}
}
