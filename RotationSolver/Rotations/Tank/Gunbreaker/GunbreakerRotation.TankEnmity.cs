namespace RotationSolver.Rotations.Tank.Gunbreaker;

public partial class GunbreakerRotation
{
	private protected sealed override bool AreaCombo(out IAction? act)
	{
		return DemonSlaughterPvE.CanUse(out act) || DemonSlicePvE.CanUse(out act);
	}

	// A combo step in between ends the cartridge chain; Sonic Break and Reign of Beasts end with their readiness.
	private protected sealed override bool NoRoomForAreaCombo => InGnashingFang || InReignCombo
		|| (HasReadyToBreak && IsLastChanceBeforeStatusEnds(SonicBreakPvE, StatusID.ReadyToBreak))
		|| (HasReadyToReign && IsLastChanceBeforeStatusEnds(ReignOfBeastsPvE, StatusID.ReadyToReign));
}
