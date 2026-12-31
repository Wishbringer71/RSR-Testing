namespace RotationSolver.Rotations.Tank.Warrior;

public partial class WarriorRotation
{
	private protected sealed override bool AreaCombo(out IAction? act)
	{
		return MythrilTempestPvE.CanUse(out act) || OverpowerPvE.CanUse(out act);
	}

	private protected sealed override bool AreaComboPays => HoldsForOthersOrOutdamages(OverpowerPvE, MythrilTempestPvE,
		HeavySwingPvE, MaimPvE, StormsPathPvE);

	// Every stack of Inner Release or Berserk is one spender or one critical direct hit.
	private protected sealed override bool NoRoomForAreaCombo => StacksRunOut(InnerReleaseStacks, StatusID.InnerRelease)
		|| StacksRunOut(BerserkStacks, StatusID.Berserk);
}
