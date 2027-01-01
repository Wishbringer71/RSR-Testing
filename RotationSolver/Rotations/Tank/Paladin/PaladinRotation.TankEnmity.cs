namespace RotationSolver.Rotations.Tank.Paladin;

public partial class PaladinRotation
{
	private protected sealed override bool AreaCombo(out IAction? act)
	{
		return ProminencePvE.CanUse(out act) || TotalEclipsePvE.CanUse(out act);
	}

	/// <summary>
	/// True when Total Eclipse and Prominence should be used: always in tank stance with a party, else when their mean
	/// potency on the enemies hit is at least that of the single-target weaponskills, or a potency is not stated.
	/// </summary>
	private protected sealed override bool AreaComboPays => HoldsForOthersOrOutdamages(TotalEclipsePvE, ProminencePvE,
		FastBladePvE, RiotBladePvE, RoyalAuthorityPvE.EnoughLevel ? RoyalAuthorityPvE : RageOfHalonePvE,
		AtonementPvE, SupplicationPvE, SepulchrePvE);

	// Every stack of Requiescat is one Confiteor blade or one stronger Holy Spirit.
	/// <summary>
	/// True when a stack of Requiescat would be lost if another GCD went in between: its time left is no longer than
	/// its stacks need, one GCD each. False while stacks stand with time to spare.
	/// </summary>
	private protected sealed override bool NoRoomForAreaCombo => StacksRunOut(RequiescatStacks, StatusID.Requiescat);
}
