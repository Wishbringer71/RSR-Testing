namespace RotationSolver.Rotations.Limited.Beastmaster;

/// <summary>Concept 01, "Bestienkönnen nach Borgen": when the Beast Mode action Borrow left goes.</summary>
public sealed partial class BST_Reborn
{
	// A1232: Beastskin takes a quarter off physical damage and adds critical hits for 30 s, its kinship stands for 90 s
	// after the familiar left - so it goes once you have to take damage: an enemy attacks you, a hit on you is announced or
	// an area hit reaches you. Without one it goes for the critical hits while you can strike, once the kinship stands no
	// longer than Beastskin would, or the next Borrow is due, which replaces it.
	private bool BeastskinReaches
	{
		get
		{
			if (Player is not { } player)
			{
				return false;
			}

			if (HitAnnouncedOn(player) || EnemyAttacks(player) || DataCenter.AreaHitReachesPlayer)
			{
				return true;
			}

			var borrowDue = HasOneWithNature && ActiveBattlehorn != 0
				&& EffectiveNature((HornOrder)ActiveBattlehorn) == OneWithNatureOrder.Borrow;
			return (borrowDue || StatusHelper.PlayerStatusTime(true, StatusID.BeastKinship, StatusID.BeastKinship_4644)
					<= DefensiveValues.DurationOf((uint)ActionID.BeastskinPvE))
				&& CanStrikeNow;
		}
	}
}
