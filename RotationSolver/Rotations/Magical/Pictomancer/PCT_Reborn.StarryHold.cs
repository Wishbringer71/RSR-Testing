namespace RotationSolver.Rotations.Magical.Pictomancer;

public sealed partial class PCT_Reborn
{
	/// <summary>
	/// The portrait and the last charge of the muses go under Starry Muse, where the raid buffs lie too (concept 01, "PCT",
	/// A1476), while it is no further off than the recast the portraits share. The bound keeps the loss small when a fight ends
	/// unseen (pictomancer_muse_model.py). They wait not when the last boss falls before it comes back.
	/// </summary>
	private bool CreaturesWaitForStarry
	{
		get
		{
			var held = (MooglePortraitReady || MadeenPortraitReady ? 1 : 0) + (CreatureMotifDrawn && LivingMusePvE.Cooldown.HasOneCharge ? 1 : 0);
			return held > 0 && IsBurst && !HasStarryMuse && StarryMusePvE.EnoughLevel && StarryMusePvE.IsEnabled
				&& ScenicMusePvE.Cooldown.RecastTimeRemainOneCharge <= MogOfTheAgesPvE.Cooldown.RecastTimeOneChargeRaw
				&& !SavedForNothing(ScenicMusePvE) && !FightEndsWithin(held);
		}
	}
}
