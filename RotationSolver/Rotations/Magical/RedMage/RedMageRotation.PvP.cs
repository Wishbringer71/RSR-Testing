namespace RotationSolver.Rotations.Magical.RedMage;

public partial class RedMageRotation
{
	// The sheet allows a member as its target too, which made it look for members only; on a member it goes by
	// CustomRotation.SouthernCross (concept 25, "PvP: Limit Break", A1496).
	static partial void ModifySouthernCrossPvP(ref ActionSetting setting)
	{
		setting.IsFriendly = false;
	}
}
