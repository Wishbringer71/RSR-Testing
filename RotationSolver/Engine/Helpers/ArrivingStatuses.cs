using ECommons.Hooks.ActionEffectTypes;

namespace RotationSolver.Engine.Helpers;

/// <summary>
/// Concept 03, "Ein Gruppen-Schadensbuff wartet, bis der laufende ganz abgelaufen ist" (A1581): the statuses actions of others
/// have just laid and the status lists do not show yet. An action reaches the client 0.8 to 2.0 s before its status does (3,105
/// receivers in ten logs, median 1.3 s); in between a second copy goes over the first. Read only by the refusal of an action
/// that counts the copies of others - whoever asks whether a status works now must not see it early. Game thread.
/// </summary>
internal static class ArrivingStatuses
{
	// By receiver and status: the tick count until which it counts as arriving.
	private static readonly Dictionary<(ulong Receiver, uint Status), long> _until = [];

	// The scan of one target's effect entries, without a closure per call.
	private static ulong _receiver;
	private static ulong _source;
	private static long _expires;
	private static readonly Action<EffectEntry> Note = static entry =>
	{
		if (entry.value != 0 && entry.type is ActionEffectType.ApplyStatusEffectTarget or ActionEffectType.ApplyStatusEffectSource)
		{
			_until[(entry.type == ActionEffectType.ApplyStatusEffectSource ? _source : _receiver, entry.value)] = _expires;
		}
	};

	/// <summary>Every action effect: the statuses another than the player lays, for one GCD.</summary>
	internal static void Observe(ActionEffectSet set, ulong playerId)
	{
		if (set.Source is not { } source || source.GameObjectId == playerId)
		{
			return;
		}

		var now = Environment.TickCount64;
		foreach (var (key, until) in _until)
		{
			if (until <= now)
			{
				_ = _until.Remove(key);
			}
		}

		_source = source.GameObjectId;
		_expires = now + (long)TimeSpan.FromSeconds(DataCenter.DefaultGCDTotal).TotalMilliseconds;
		foreach (var effect in set.TargetEffects)
		{
			_receiver = effect.TargetID;
			effect.ForEach(Note);
		}
	}

	/// <summary>
	/// Whether one of <paramref name="statuses"/> is on its way to <paramref name="receiver"/>, for an action that counts the
	/// copies of others; <paramref name="onlyOwn"/> is its <c>StatusFromSelf</c>.
	/// </summary>
	internal static bool Blocks(bool onlyOwn, IBattleChara receiver, StatusID[]? statuses)
	{
		if (onlyOwn || statuses == null || _until.Count == 0)
		{
			return false;
		}

		foreach (var status in statuses)
		{
			if (Arrives(receiver, status))
			{
				return true;
			}
		}

		return false;
	}

	/// <summary>Whether <paramref name="status"/> is on its way to <paramref name="receiver"/> from another than the player.</summary>
	internal static bool Arrives(IBattleChara receiver, StatusID status)
	{
		return _until.TryGetValue((receiver.GameObjectId, (uint)status), out var until) && until > Environment.TickCount64;
	}
}
