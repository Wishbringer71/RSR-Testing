namespace RotationSolver.Rotations.Magical.Summoner;

/// <summary>
/// Concept 12, "Wann die Beschwörung folgen kann" (A1584): whether a big summon that is ready can also go.
/// </summary>
public sealed partial class SMN_Reborn
{
	/// <summary>
	/// Whether Carbuncle stands, which every big summon needs ("Can only be executed while Carbuncle is summoned"). A primal
	/// sends it away and it is back 5.6 to 8.0 s later (259 summons); until then the summon's recast can stand ready and the
	/// summon still not go. The game's own answer decides, without the recast, which would hide it.
	/// </summary>
	private bool CarbuncleStands => DataCenter.HasPet()
		&& (!SummonBahamutPvE.Info.EnoughLevelAndQuest() || !SummonBahamutPvE.Info.RefusedByGame);

	/// <summary>
	/// Whether the next big summon only waits for the fight to begin. Then a filler opens it: a primal would send Carbuncle
	/// away and hold the summon back for 6 to 8 s. Whatever the burst setting: it holds Searing Light, no summon (A1792).
	/// </summary>
	private bool DemiWaitsForCombat => !InCombat && SummonBahamutPvE.IsEnabled
		&& SummonBahamutPvE.Info.EnoughLevelAndQuest() && CarbuncleStands
		&& SummonBahamutPvE.Cooldown.ReadyWithin(WeaponRemain);

	/// <summary>
	/// Gives Summon Carbuncle, then the big summon: Summon Bahamut, below its level Dreadwyrm Trance, then
	/// Summon Solar Bahamut. Both summons wait while Radiant Aegis is due first, and the wait is noted for the
	/// display; Dreadwyrm Trance does not wait.
	/// </summary>
	private bool UseSummonsAndTrances(out IAction? act)
	{
		if (SummonCarbunclePvE.CanUse(out act))
		{
			return true;
		}

		// A due shield holds every demi, and nothing else does (concept 12, "Die Beschwörung wartet nie auf den
		// Buff"): once the demi stands, Radiant Aegis cannot be cast for 15 s (RadiantAegisDueBeforeDemi). The
		// wait ends as soon as the shield is out or no longer due. Dreadwyrm Trance below keeps Carbuncle out
		// and is not held.
		var aegisFirst = RadiantAegisDueBeforeDemi;
		NoteSummonHold(aegisFirst ? "Radiant Aegis" : string.Empty);

		if (!aegisFirst && SummonBahamutPvE.CanUse(out act))
		{
			return true;
		}
		if (!SummonBahamutPvE.Info.EnoughLevelAndQuest() && DreadwyrmTrancePvE.CanUse(out act))
		{
			return true;
		}

		if (!aegisFirst && SummonSolarBahamutPvE.CanUse(out act))
		{
			return true;
		}

		act = null;
		return false;
	}
}
