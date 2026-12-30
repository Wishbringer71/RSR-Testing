namespace RotationSolver.Rotations.Tank.Paladin;

public partial class PaladinRotation
{
	private protected sealed override bool AreaCombo(out IAction? act)
	{
		return ProminencePvE.CanUse(out act) || TotalEclipsePvE.CanUse(out act);
	}

	private protected sealed override bool AreaComboPays => HoldsForOthersOrOutdamages(TotalEclipsePvE, ProminencePvE,
		FastBladePvE, RiotBladePvE, RoyalAuthorityPvE.EnoughLevel ? RoyalAuthorityPvE : RageOfHalonePvE,
		AtonementPvE, SupplicationPvE, SepulchrePvE);

	// Every stack of Requiescat is one Confiteor blade or one stronger Holy Spirit.
	private protected sealed override bool NoRoomForAreaCombo => StacksRunOut(RequiescatStacks, StatusID.Requiescat);
}
