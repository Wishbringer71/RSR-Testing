namespace RotationSolver.Rotations.Magical.Summoner;

public partial class SummonerRotation
{
	// Megaflare strikes the enemies around the place Demi-Bahamut appears at, so it goes where they stand. One is enough by
	// default: a full gauge that waits for a third enemy charges no further (concept 25, "PvP: Limit Break", A1496).
	static partial void ModifySummonBahamutPvP(ref ActionSetting setting)
	{
		setting.IsFriendly = false;
		setting.CreateConfig = () => new ActionConfig()
		{
			AoeCount = 1,
		};
	}
}
