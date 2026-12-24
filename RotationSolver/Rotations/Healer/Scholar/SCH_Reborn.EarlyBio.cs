namespace RotationSolver.Rotations.Healer.Scholar;

public sealed partial class SCH_Reborn : ScholarRotation
{
	/// <summary>
	/// While no spell with a cast time can start: Biolysis before it is due, where the later Broil it saves is worth more than
	/// Ruin II now - its last nine seconds or so at level 100 - and before Ruin II is learned where the MP allow it (concept 03,
	/// "Ein DoT vor seiner Zeit", A1450).
	/// </summary>
	private bool EarlyBio(float hpToOutlast, out IAction? act)
	{
		var bio = BiolysisPvE.EnoughLevel ? BiolysisPvE : BioIiPvE.EnoughLevel ? BioIiPvE : BioPvE;
		if (!CastStartBlocked || !bio.CanUse(out act, skipStatusProvideCheck: true)
			|| !BallparkAllows(bio.Target.Target, hpToOutlast))
		{
			act = null;
			return false;
		}

		var broil = BroilIvPvE.EnoughLevel ? BroilIvPvE : BroilIiiPvE.EnoughLevel ? BroilIiiPvE
			: BroilIiPvE.EnoughLevel ? BroilIiPvE : BroilPvE;
		return RuinIiPvE.EnoughLevel
			? EarlyDotBeatsInstant(bio, broil, RuinIiPvE, bio.Target.Target)
			: DotWorthWhileCastBlocked(bio, bio.Target.Target);
	}
}
