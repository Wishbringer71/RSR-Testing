namespace RotationSolver.Rotations.Healer.WhiteMage;

public sealed partial class WHM_Reborn : WhiteMageRotation
{
	/// <summary>
	/// The share of <paramref name="target"/>'s maximum HP Tetragrammaton restores if it can go to him now: its smallest
	/// heal measured in this area (<see cref="DataCenter.GetObservedHealPerCast"/>); zero when it cannot go to him or has
	/// not been measured, which leaves Benediction as before (concept 07, "Der letzte Ausweg", A1040).
	/// </summary>
	private float TetragrammatonCover(IBattleChara? target)
	{
		if (target == null || target.MaxHp == 0 || !TetragrammatonPvE.CanUse(out _, usedUp: true)
			|| TetragrammatonPvE.Target.Target?.GameObjectId != target.GameObjectId)
		{
			return 0f;
		}

		return DataCenter.GetObservedHealPerCast(TetragrammatonPvE.ID) / target.MaxHp;
	}
}
