using ECommons.Hooks.ActionEffectTypes;

namespace RotationSolver.Engine.Helpers;

/// <summary>
/// Cleanses other players have landed on the party whose status still shows (concept 07, "Reinigung oder Heilung",
/// "Fremde Reinigung zählt", A1644). Esuna has no cast to read ahead, but the status goes only about a second after the
/// effect; in between a cleanse of the player's own would find nothing left to take.
/// </summary>
internal static class CleanseByOthers
{
	/// <summary>
	/// A cleanse of others on one member: when it landed, how many dispellable statuses the member had then and how
	/// many of them are awaited to go.
	/// </summary>
	private readonly record struct Landed(DateTime At, int Before, int Count);

	private static readonly Dictionary<ulong, Landed> _landed = [];

	/// <summary>Notes a cleanse by another player on a party member. The caller leaves out the player's own actions.</summary>
	internal static void Note(ActionEffectSet set)
	{
		if ((ActionID)(set.Action?.RowId ?? 0) is not (ActionID.EsunaPvE or ActionID.TheWardensPaeanPvE))
		{
			return;
		}

		foreach (var effect in set.TargetEffects)
		{
			var party = DataCenter.PartyMembers;
			for (var i = 0; i < party.Count; i++)
			{
				if (party[i] is not { } member || member.GameObjectId != effect.TargetID)
				{
					continue;
				}

				var pending = Pending(member);
				_landed[member.GameObjectId] = new Landed(DateTime.UtcNow, Dispellable(member), pending + 1);
				break;
			}
		}
	}

	/// <summary>
	/// How many of the statuses on <paramref name="member"/> are about to go to cleanses others landed. A cleanse whose
	/// status did not go within a GCD took nothing.
	/// </summary>
	internal static int Pending(IBattleChara member)
	{
		if (_landed.Count == 0 || !_landed.TryGetValue(member.GameObjectId, out var landed))
		{
			return 0;
		}

		var pending = landed.Count - Math.Max(0, landed.Before - Dispellable(member));
		if (pending > 0 && (DateTime.UtcNow - landed.At).TotalSeconds < DataCenter.DefaultGCDTotal)
		{
			return pending;
		}

		_ = _landed.Remove(member.GameObjectId);
		return 0;
	}

	/// <summary>Forgets every landing: on leaving an area, where nothing of it carries over.</summary>
	internal static void Clear()
	{
		_landed.Clear();
	}

	/// <summary>
	/// Counts the statuses on the member that the game marks as dispellable and that still have time left; one that
	/// shows no remaining time is not counted.
	/// </summary>
	private static int Dispellable(IBattleChara member)
	{
		var count = 0;
		foreach (ref readonly var status in member.GetStatuses())
		{
			if (StatusHelper.CanDispel(status, 0f))
			{
				count++;
			}
		}

		return count;
	}
}
