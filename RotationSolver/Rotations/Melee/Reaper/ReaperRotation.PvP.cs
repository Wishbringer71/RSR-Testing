namespace RotationSolver.Rotations.Melee.Reaper;

public partial class ReaperRotation
{
	static partial void ModifyTenebraeLemurumPvP(ref ActionSetting setting)
	{
		// One enemy is enough by default: the five stacks of Enshrouded come whatever stands around, and a full gauge
		// that waits for a third enemy charges no further (concept 25, "PvP: Limit Break", A1348).
		setting.CreateConfig = () => new ActionConfig()
		{
			AoeCount = 1,
		};
	}
}
