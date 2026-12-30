namespace RotationSolver.Rotations.Tank.DarkKnight;

public partial class DarkKnightRotation
{
	private protected sealed override bool AreaCombo(out IAction? act)
	{
		return StalwartSoulPvE.CanUse(out act) || UnleashPvE.CanUse(out act);
	}

	private protected sealed override bool AreaComboPays => HoldsForOthersOrOutdamages(UnleashPvE, StalwartSoulPvE,
		HardSlashPvE, SyphonStrikePvE, SouleaterPvE);

	// Every stack of Delirium is one step of its chain or one free Bloodspiller.
	private protected sealed override bool NoRoomForAreaCombo => StacksRunOut(DeliriumStacks, StatusID.Delirium_3836)
		|| StacksRunOut(LowDeliriumStacks, StatusID.Delirium_1972);
}
