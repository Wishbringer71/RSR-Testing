namespace RotationSolver.Engine.Actions;

public partial struct ActionTargetInfo
{
	/// <summary>
	/// Concept 03, "Gegner mit Stacheln" (A571): whether this action reaches an enemy kept out of the hostile list for its
	/// spikes. It does when it removes every status of that enemy that turns the player's kind of attack back - a dispel
	/// that left one of them would still take the reflection on the next hit. Only for an action that names statuses to
	/// remove (Quelling Wave on Blaze Spikes and Needles Out).
	/// </summary>
	private readonly bool RemovesSpikesOf(IBattleChara tar)
	{
		var need = action.Setting.TargetStatusNeed;
		if (need is not { Length: > 0 } || !DataCenter.SpikedHostiles.Contains(tar))
		{
			return false;
		}

		var mine = ObjectHelper.PlayerAttackKinds;
		var removes = false;
		foreach (ref readonly var status in tar.GetStatuses())
		{
			if (status.StatusId == 0 || (StatusHelper.CounteredAttacks(status.StatusId) & mine) == AttackKinds.None)
			{
				continue;
			}

			if (Array.IndexOf(need, (StatusID)status.StatusId) < 0)
			{
				return false;
			}

			removes = true;
		}

		return removes;
	}
}
