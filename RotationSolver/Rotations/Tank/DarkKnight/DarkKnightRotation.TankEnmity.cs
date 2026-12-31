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
	/// <summary>
	/// True when a Delirium stack would be lost if another GCD went in between: the time left of either Delirium is no
	/// longer than its stacks need, one GCD each. False while stacks stand with time to spare.
	/// </summary>
	private protected sealed override bool NoRoomForAreaCombo => StacksRunOut(DeliriumStacks, StatusID.Delirium_3836)
		|| StacksRunOut(LowDeliriumStacks, StatusID.Delirium_1972);
}
