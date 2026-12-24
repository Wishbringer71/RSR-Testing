namespace RotationSolver.Rotations.Healer.Astrologian;

public partial class AstrologianRotation
{
	static partial void ModifyCelestialRiverPvP(ref ActionSetting setting)
	{
		// One enemy is enough by default: the party deals 30 % more and that enemy 30 % less, and a full gauge
		// that waits for a third enemy charges no further (concept 25, "PvP: Limit Break", A1348).
		setting.CreateConfig = () => new ActionConfig()
		{
			AoeCount = 1,
		};
	}
}
