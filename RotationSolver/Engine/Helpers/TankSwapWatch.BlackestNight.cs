namespace RotationSolver.Engine.Helpers;

/// <summary>
/// The least a tankbuster took from the player this fight (concept 10, "Neben dem Plan geht die Barriere", A1627): a
/// barrier that breaks refunds its cost, so one that every hit of this tankbuster would have broken goes beside the plan.
/// </summary>
internal static partial class TankSwapWatch
{
	// Per action, the least of the hits before the last one, and the last one, whose absorbed part arrives after its report.
	private static readonly Dictionary<uint, (float Before, float Reported, float Last)> _leastShare = [];

	/// <summary>
	/// The least share of his maximum HP one hit of tankbuster <paramref name="actionId"/> took from the player this fight,
	/// after the mitigation that stood and with what barriers took; 0 before the first.
	/// </summary>
	internal static float LeastShareOnPlayer(uint actionId)
	{
		lock (_gate)
		{
			return _leastShare.TryGetValue(actionId, out var least) ? Math.Min(least.Before, least.Last) : 0f;
		}
	}

	// A hit an invulnerability keeps off says nothing about what the next one brings.
	/// <summary>
	/// Records the share of maximum HP this tankbuster's latest hit took from the player, beside the least of the hits
	/// before it. Does nothing while the player is impervious: a hit an invulnerability keeps off says nothing about
	/// what the next one brings.
	/// </summary>
	private static void NoteLeastShare(uint actionId, float share)
	{
		if (TankbusterForecast.PlayerImpervious)
		{
			return;
		}

		var before = _leastShare.TryGetValue(actionId, out var least) ? Math.Min(least.Before, least.Last) : float.MaxValue;
		_leastShare[actionId] = (before, share, share);
	}

	/// <summary>
	/// Adds what a barrier took of the last hit of <paramref name="actionId"/>, known only after its report. A part that belongs
	/// to an earlier hit of a series is left out: the least stays too low, and the barrier stays with the plan.
	/// </summary>
	internal static void AddAbsorbedToLeastShare(uint actionId, float reported, float absorbed)
	{
		lock (_gate)
		{
			if (_leastShare.TryGetValue(actionId, out var least) && least.Reported == reported && least.Last == reported)
			{
				_leastShare[actionId] = least with { Last = reported + absorbed };
			}
		}
	}
}
