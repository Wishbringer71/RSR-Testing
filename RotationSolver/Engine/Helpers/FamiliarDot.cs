namespace RotationSolver.Engine.Helpers;

/// <summary>
/// Concept 01, B7 (A1263): the damage over time on your familiar, read from its last tick - the game reports one aggregated tick per
/// target every three seconds (<see cref="DotTickTracker"/>) -, and what it takes until a moment ahead.
/// </summary>
internal static class FamiliarDot
{
	private static uint _entity;
	private static uint _amount;
	private static DateTime _at = DateTime.MinValue;

	/// <summary>The last tick on your familiar: when, and what it took.</summary>
	internal static (DateTime At, uint Amount) Last => (_at, _amount);

	/// <summary>An aggregated damage-over-time tick on <paramref name="entityId"/>; kept while it is your familiar.</summary>
	internal static void Record(uint entityId, uint amount)
	{
		if (DataCenter.GetPet() is { } pet && pet.EntityId == entityId)
		{
			_entity = entityId;
			_amount = amount;
			_at = DateTime.UtcNow;
		}
	}

	/// <summary>
	/// What the ticks take from <paramref name="familiar"/> within <paramref name="seconds"/>, at the size of the last one and for as long as a
	/// damage over time still runs on it; 0 before the first tick and once none has come for two tick lengths.
	/// </summary>
	internal static uint Ahead(IBattleChara? familiar, float seconds)
	{
		if (familiar == null || familiar.EntityId != _entity || _amount == 0u
			|| (DateTime.UtcNow - _at).TotalMilliseconds > DotTickTracker.TickMs + DotTickTracker.TickMs)
		{
			return 0u;
		}

		var left = 0f;
		foreach (ref readonly var status in familiar.GetStatuses())
		{
			if (status.StatusId != 0 && StatusHelper.IsDamageOverTime([(StatusID)status.StatusId]))
			{
				// One without an end runs on.
				left = Math.Max(left, Math.Min(StatusHelper.LeftOrLasting(familiar, in status), seconds));
			}
		}

		return left <= 0f ? 0u : (uint)MathF.Ceiling(familiar.DotTicksBetween(0f, Math.Min(seconds, left))) * _amount;
	}
}
