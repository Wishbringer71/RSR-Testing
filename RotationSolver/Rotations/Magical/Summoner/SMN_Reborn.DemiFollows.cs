namespace RotationSolver.Rotations.Magical.Summoner;

/// <summary>
/// Concept 12, "Ein Beschwörer: Zündung vor der Burst-Beschwörung", point 4 (A1584): Searing Light goes ahead of a big summon
/// only where that summon can follow.
/// </summary>
public sealed partial class SMN_Reborn
{
	private DateTime _searingAheadAt = DateTime.MinValue;

	/// <summary>
	/// Whether Carbuncle stands, which every big summon needs ("Can only be executed while Carbuncle is summoned"). A primal
	/// sends it away and it is back 5.6 to 8.0 s later (259 summons); until then the summon's recast can stand ready and the
	/// summon still not go. The game's own answer decides, without the recast, which would hide it.
	/// </summary>
	private bool CarbuncleStands => DataCenter.HasPet()
		&& (!SummonBahamutPvE.Info.EnoughLevelAndQuest() || !SummonBahamutPvE.Info.RefusedByGame);

	/// <summary>
	/// Whether the next big summon only waits for the fight to begin. Then a filler opens it: a primal would send Carbuncle
	/// away and hold the summon back for 6 to 8 s.
	/// </summary>
	private bool DemiWaitsForCombat => !InCombat && SummonBahamutPvE.IsEnabled && (IsBurst || !NextBigSummonIsBurst)
		&& SummonBahamutPvE.Info.EnoughLevelAndQuest() && CarbuncleStands
		&& SummonBahamutPvE.Cooldown.ReadyWithin(WeaponRemain);

	private void NoteSearingAhead(bool aheadOfSummon)
	{
		_searingAheadAt = aheadOfSummon ? DateTime.Now : DateTime.MinValue;
	}

	/// <summary>Writes how long Searing Light ran before the summon it was fired for, once per summon.</summary>
	private void TraceSearingAhead()
	{
		if (_searingAheadAt == DateTime.MinValue || !(InBahamut || InPhoenix || InSolarBahamut))
		{
			return;
		}

		if (HasSearingLight)
		{
			DefenseTrace.Line($"Searing Light ahead of the summon: {(DateTime.Now - _searingAheadAt).TotalSeconds:F1} s");
		}

		_searingAheadAt = DateTime.MinValue;
	}
}
