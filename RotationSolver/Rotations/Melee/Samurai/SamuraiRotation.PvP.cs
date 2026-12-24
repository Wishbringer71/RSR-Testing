namespace RotationSolver.Rotations.Melee.Samurai;

public partial class SamuraiRotation
{
	static partial void ModifyZantetsukenPvP(ref ActionSetting setting)
	{
		// "If target is afflicted with Kuzushi, deals damage equal to 100% of their maximum HP": chosen among the enemies that
		// carry it, not checked on whichever target the targeting type gave (concept 25, "PvP: Limit Break", A761).
		setting.TargetStatusNeed = [StatusID.Kuzushi];

		// A barrier absorbs that damage: who holds more HP and barrier than his maximum HP survives it (A1492).
		setting.CanTarget = PvPDamageTaken.DiesToAllHisHp;
	}

	/// <summary>
	/// Hissatsu: Chiten strikes back and marks with Kuzushi only who hits the player: it goes while an enemy has him as his
	/// target. Without one, Zanshin alone pays for it with an enemy in reach - but not with a full gauge, whose Zantetsuken
	/// needs that mark (concept 25, "PvP: Jobs", A1500). On the player's command at once.
	/// </summary>
	private protected static bool ChitenPays()
	{
		return DataCenter.CommandStatus.HasFlag(AutoStatus.DefenseSingle) || Player?.EnemiesOn() > 0
			|| (HasHostilesInRange && LimitBreakLevel == 0);
	}

	/// <summary>
	/// Whether Mineuchi may go on a target without Kuzushi: Chiten is over and recharges for at least as long as Mineuchi
	/// itself, so it is back for the next mark (concept 25, "PvP: Jobs", A1500).
	/// </summary>
	private protected bool MineuchiIsBackForChiten()
	{
		return !StatusHelper.PlayerHasStatus(true, StatusID.Chiten)
			&& HissatsuChitenPvP.Cooldown.RecastTimeRemain >= MineuchiPvP.Cooldown.RecastTimeOneChargeRaw;
	}
}
