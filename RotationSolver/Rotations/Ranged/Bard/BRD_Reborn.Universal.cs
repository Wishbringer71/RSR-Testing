namespace RotationSolver.Rotations.Ranged.Bard;

public sealed partial class BRD_Reborn : BardRotation
{
	protected override bool BurstMedicineWindow => InBurstStatus;

	/// <summary>
	/// Whether no song plays and one this rotation presses comes back by the next GCD; before the fight any of them will do. A raise takes
	/// the song away for up to forty seconds, and holding Empyreal Arrow that long costs up to two uses (concept 01,
	/// "Empyreal Arrow auf Abklingzeit"). In a fight a song that is ready and still did not go holds nothing back.
	/// </summary>
	private bool SongIsNear => Song == Song.None
		&& (ComesByNextGcd(TheWanderersMinuetPvE) || ComesByNextGcd(MagesBalladPvE) || ComesByNextGcd(ArmysPaeonPvE));

	private static bool ComesByNextGcd(IBaseAction song)
		=> Presses(song) && (!InCombat || (song.Cooldown.IsCoolingDown && song.Cooldown.WillHaveOneChargeGCD()));
}
