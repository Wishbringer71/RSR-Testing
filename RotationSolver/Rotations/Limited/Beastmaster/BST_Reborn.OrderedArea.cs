namespace RotationSolver.Rotations.Limited.Beastmaster;

public sealed partial class BST_Reborn
{
	/// <summary>
	/// B0 (concept 01, A1708): what the horn of the familiar out spends One with Nature on now. As set for the horn; but a
	/// Tempered Release that would catch an enemy no area may hit does not keep the familiar out once another horn is ready:
	/// then Borrow, where no Kinship runs and it can come at once, else nothing.
	/// </summary>
	private OneWithNatureOrder NatureNow
	{
		get
		{
			var nature = EffectiveNature((HornOrder)ActiveBattlehorn);
			if (nature != OneWithNatureOrder.Tempered || !HasOneWithNature || !ReplacementHornReady || !ReleaseHeldByArea)
			{
				return nature;
			}

			var borrows = KinshipBattlehorn == 0 && Presses(BorrowPvE) && !BorrowPvE.Cooldown.IsCoolingDown;
			TraceHorn($"{(HornOrder)ActiveBattlehorn} ({CurrentPet}) does not wait for its Release, which would hit an enemy no attack may: "
				+ (borrows ? "Borrow instead" : "it leaves without"));
			return borrows ? OneWithNatureOrder.Borrow : OneWithNatureOrder.Neither;
		}
	}

	// Whichever of its two actions the game offers for the Release of the familiar out.
	private bool ReleaseHeldByArea
		=> (Service.GetAdjustedActionId(ActionID.TemperedReleasePvE) == ActionID.TemperedReleasePvE_47092
				? TemperedReleasePvE_47092 : TemperedReleasePvE)
			.TargetInfo.OrderHeldEverywhere();
}
