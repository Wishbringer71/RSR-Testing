namespace RotationSolver.Rotations.Healer.Sage;

public partial class SageRotation
{
	private static (ulong Member, DateTime Since) _kardiaAggro;

	/// <summary>
	/// Kardia is due while no member carries the player's Kardion, or while another living member than its bearer has
	/// held the aggro that weighs most for a GCD (concept 01, SGE, "Kardia folgt der Aggro", A567, A1362).
	/// </summary>
	private static bool KardiaDue()
	{
		IBattleChara? bearer = null;
		foreach (var m in DataCenter.PartyMembers)
		{
			if (m.HasStatus(true, StatusID.Kardion))
			{
				bearer = m;
				break;
			}
		}

		if (bearer == null)
		{
			return true;
		}

		if (ObjectHelper.MemberHoldingAggro() is not { } holding || holding.GameObjectId == bearer.GameObjectId)
		{
			_kardiaAggro = default;
			return false;
		}

		if (_kardiaAggro.Member != holding.GameObjectId)
		{
			_kardiaAggro = (holding.GameObjectId, DateTime.UtcNow);
		}

		return (DateTime.UtcNow - _kardiaAggro.Since).TotalSeconds >= DataCenter.DefaultGCDTotal;
	}
}
