namespace RotationSolver.Rotations.Magical.RedMage;

public partial class RedMageRotation
{
	// The sheet allows a member as its target too, which made it look for members only; on a member it goes by
	// CustomRotation.SouthernCross (concept 25, "PvP: Limit Break", A1496).
	/// <summary>
	/// Sets Southern Cross to aim at enemies: the sheet also allows a member as its target, which made it look for
	/// members only. On a member it goes by CustomRotation.SouthernCross.
	/// </summary>
	static partial void ModifySouthernCrossPvP(ref ActionSetting setting)
	{
		setting.IsFriendly = false;
	}
}
