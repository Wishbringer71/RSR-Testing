namespace RotationSolver.Rotations.Melee.Dragoon;

// Concept 01, "Im Rudel ohne Power Surge, Life Surge auf die Fläche" (A1538).
public sealed partial class DRG_Reborn
{
	// Until Sonic Thrust is learned nothing in a pack grants Power Surge: waiting for it would hold every ability all pack long.
	private bool PackGivesNoPowerSurge(IAction nextGCD)
	{
		return !SonicThrustPvE.EnoughLevel && nextGCD.IsTheSameTo(true, DoomSpikePvE);
	}

	// The strongest area step learned: Life Surge makes it a critical hit on every enemy it strikes.
	private bool IsLastPackStep(IAction nextGCD)
	{
		return nextGCD.IsTheSameTo(true, CoerthanTormentPvE.EnoughLevel ? CoerthanTormentPvE
			: SonicThrustPvE.EnoughLevel ? SonicThrustPvE
			: DoomSpikePvE);
	}
}
