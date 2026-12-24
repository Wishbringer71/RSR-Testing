namespace RotationSolver.Engine.Actions;

public partial struct ActionTargetInfo
{
	/// <summary>
	/// Whether Deployment Tactics on <paramref name="center"/> gives the living members in its radius more new barrier than
	/// they already carry, and the barrier lasts until an announced party hit lands (concept 01, "Deployment Tactics nur mit
	/// jemandem, der den Schild bekommt", A1512).
	/// </summary>
	/// <remarks>
	/// Measured on 41 uses in 27 recordings: a smaller Galvanize of the same Scholar is replaced (33 of 33), one as large or
	/// larger stays as it is, on one of another Scholar nothing lands, and the spread passes on the time that is left.
	/// Catalyze is as large as Galvanize and is not spread, so it halves the shield read. The game names only the sum of all
	/// barriers: another job's barrier on a member counts as already carried.
	/// </remarks>
	private static bool DeploymentPays(IBattleChara center)
	{
		// The radius from the game's own action row; without it nothing can be counted, and the spread goes.
		if (Service.GetSheet<Lumina.Excel.Sheets.Action>().GetRowOrDefault((uint)ActionID.DeploymentTacticsPvE) is not { EffectRange: > 0 } deployment)
		{
			return true;
		}

		var hitIn = MovementLock.AnnouncedPartyHitIn(out _);
		if (hitIn < float.MaxValue && center.StatusTime(true, StatusID.Galvanize) <= hitIn)
		{
			return false;
		}

		var spread = (float)center.GetObjectShield();
		if (center.HasStatus(true, StatusID.Catalyze))
		{
			spread /= 1 + 1;
		}

		var gained = 0f;
		var carried = 0f;
		foreach (var member in DataCenter.PartyMembers)
		{
			if (member == null || member.IsDead || member.GameObjectId == center.GameObjectId
				|| Vector3.Distance(center.Position, member.Position) - member.HitboxRadius > deployment.EffectRange)
			{
				continue;
			}

			if (!member.HasStatus(false, StatusID.Galvanize))
			{
				gained += spread;
				continue;
			}

			var has = member.HasStatus(true, StatusID.Galvanize) ? Math.Min(spread, member.GetObjectShield()) : spread;
			carried += has;
			gained += spread - has;
		}

		return gained > carried;
	}
}
