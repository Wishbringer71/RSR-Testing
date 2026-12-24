namespace RotationSolver.Engine.Helpers;

internal static partial class GroupBurstWatch
{
	/// <summary>
	/// Every raid buff seen in this fight, for the forecast around a downtime that ends in <paramref name="downtimeEnd"/> s
	/// (concept 03, "K1, erster Schritt – Grundlagen", A1466). One whose recast is not measured yet counts with
	/// <paramref name="ownRecast"/>; one more than a GCD overdue is held or gone and counts from the end of the downtime.
	/// </summary>
	internal static void CollectBuffs(List<DowntimeHold.RaidBuff> into, float ownRecast, float downtimeEnd)
	{
		Sync();
		into.Clear();
		var now = DataCenter.CombatTimeRaw;
		foreach (var use in _uses)
		{
			var share = ActionTooltip.RaidBuffShare(use.Action);
			if (share <= 0f || !ActionTooltip.TryStatedDuration(use.Action, out var lasts))
			{
				continue;
			}

			var recast = use.Recast > 0f ? use.Recast : ownRecast;
			var since = now - use.UsedAt;
			var first = since < lasts ? -since
				: since <= recast + DataCenter.DefaultGCDTotal ? Math.Max(0f, recast - since)
				: downtimeEnd;
			into.Add(new(share, first, lasts, recast));
		}
	}
}
