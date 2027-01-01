using ECommons.GameHelpers;

namespace RotationSolver.Engine.Helpers;

/// <summary>
/// When healing by anyone but the player and his objects last landed on a party member (concept 07, "Einen Heilzauber
/// abbrechen, den andere überflüssig gemacht haben", A545).
/// </summary>
/// <remarks>
/// <para>An action's effect arrives before the health it brings - measured, a Cure's 1.0 s and Storm's
/// Path's 1.5 s before the rise. So a heal is held from its effect until the member's health has risen by it, counted
/// from the lowest health since; that moment is its landing, and a heal reported before a cast began still lands during
/// it. A heal over time arrives as one tick for all of them, without its sources (cactbot LogGuide, line 24): it lands
/// with the tick, and counts as another's while the member carries a heal over time that is not the player's. Natural
/// regeneration - 1 % of maximum HP per server tick in combat, measured in the same log - comes with neither, and the
/// player's own heals and his objects' are never recorded.</para>
///
/// <para>This answers what landed; whether that ends a heal of the player's is the decision's, in
/// <c>CancelCastUpdater</c>.</para>
/// </remarks>
internal static class HealFromOthers
{
	// A heal reported and not yet seen in the health: how much it can add, at most what was missing, the lowest health
	// since its effect, from which its rise is counted, and when it was reported. One that does not show within a GCD was
	// taken by a hit at the same moment; kept, a later rise by another heal would pass for it (A1548).
	private readonly record struct Held(uint Expected, uint Lowest, DateTime At)
	{
		public bool Lost => (DateTime.UtcNow - At).TotalSeconds > DataCenter.DefaultGCDTotal;
	}

	private static readonly Dictionary<ulong, Held> _held = [];
	private static readonly Dictionary<ulong, (DateTime At, uint Total)> _landed = [];

	/// <summary>
	/// An action of another reported <paramref name="amount"/> of healing on <paramref name="member"/>. Effect handler,
	/// game thread.
	/// </summary>
	internal static void RecordEffect(IBattleChara member, uint amount)
	{
		var hp = member.CurrentHp;
		var max = member.MaxHp;
		var expected = Math.Min(amount, max > hp ? max - hp : 0u);
		if (expected == 0)
		{
			return;
		}

		var id = member.GameObjectId;
		if (_held.TryGetValue(id, out var held) && !held.Lost)
		{
			// A second heal before the first showed: both rise from the lowest health, together at most to the maximum.
			var lowest = Math.Min(held.Lowest, hp);
			_held[id] = new Held(Math.Min(held.Expected + expected, max > lowest ? max - lowest : 0u), lowest, DateTime.UtcNow);
		}
		else
		{
			_held[id] = new Held(expected, hp, DateTime.UtcNow);
		}
	}

	/// <summary>
	/// Records a heal-over-time tick on the party member entityId (ActorControl 0x604): the aggregated one with
	/// statusId 0, a ground effect's with its status. It lands now, as another's while he carries such a heal that is
	/// not the player's, or, for a status he does not carry, while only others' copies of it are in the party.
	/// </summary>
	internal static void RecordTick(uint entityId, uint statusId, uint amount)
	{
		var playerId = Player.Object?.GameObjectId ?? 0;
		if (playerId == 0)
		{
			return;
		}

		foreach (var member in DataCenter.PartyMembers)
		{
			if (member == null || member.EntityId != entityId)
			{
				continue;
			}

			if (CarriesHealOverTimeOfOthers(member, statusId, playerId))
			{
				Land(member.GameObjectId, amount);
			}

			return;
		}
	}

	/// <summary>
	/// True when a heal over time tick on the member can come from someone else: he carries the status - any heal over
	/// time for id 0 - from another than the player, or he carries none and only others' copies are in the party.
	/// </summary>
	private static bool CarriesHealOverTimeOfOthers(IBattleChara member, uint statusId, ulong playerId)
	{
		var carried = false;
		foreach (ref readonly var status in member.GetStatuses())
		{
			if (status.StatusId == 0)
			{
				continue;
			}

			var matches = statusId != 0
				? status.StatusId == statusId
				: StatusHelper.IsAnyHealOverTime((StatusID)status.StatusId);
			if (matches && !StatusHelper.IsPlayerOrOwned(status.SourceObject.ObjectId, playerId))
			{
				return true;
			}

			carried |= matches;
		}

		return !carried && statusId != 0 && OnlyOthersCarry(statusId, playerId);
	}

	// A tick whose status the member himself does not carry - a healing area's, Kardia's: another's while a member carries
	// that status from another and nobody carries the player's.
	private static bool OnlyOthersCarry(uint statusId, ulong playerId)
	{
		var others = false;
		foreach (var member in DataCenter.PartyMembers)
		{
			foreach (ref readonly var status in member.GetStatuses())
			{
				if (status.StatusId != statusId)
				{
					continue;
				}

				if (StatusHelper.IsPlayerOrOwned(status.SourceObject.ObjectId, playerId))
				{
					return false;
				}

				others = true;
			}
		}

		return others;
	}

	/// <summary>
	/// Follows <paramref name="member"/>'s health: a held heal lands once his health has risen by it since its effect. Called
	/// wherever party health is read (DataCenter.RefinedHP) and by the rule that asks.
	/// </summary>
	internal static void Follow(IBattleChara member)
	{
		if (_held.Count == 0 || !_held.TryGetValue(member.GameObjectId, out var held))
		{
			return;
		}

		var hp = member.CurrentHp;
		if (hp == 0 || held.Lost)
		{
			// He fell before it showed: it will not land, and the raise would read as its rise.
			_ = _held.Remove(member.GameObjectId);
			return;
		}

		var lowest = held.Lowest;
		if (HealPrediction.HasLanded(hp, member.MaxHp, ref lowest, held.Expected))
		{
			_ = _held.Remove(member.GameObjectId);
			Land(member.GameObjectId, held.Expected);
		}
		else if (lowest != held.Lowest)
		{
			_held[member.GameObjectId] = held with { Lowest = lowest };
		}
	}

	/// <summary>Whether healing by another landed on the member <paramref name="id"/> at or after <paramref name="since"/>.</summary>
	internal static bool LandedSince(ulong id, DateTime since)
	{
		return _landed.TryGetValue(id, out var landed) && landed.At >= since;
	}

	/// <summary>
	/// Returns the HP healing by another has landed on the member id in this fight, 0 without any; the difference of
	/// two readings is what landed between them. Ticks count in full, an action's heal at most with what was missing
	/// when it was reported.
	/// </summary>
	internal static uint LandedTotal(ulong id) => _landed.TryGetValue(id, out var landed) ? landed.Total : 0u;

	private static void Land(ulong id, uint amount)
	{
		_landed[id] = (DateTime.UtcNow, LandedTotal(id) + amount);
	}

	/// <summary>Forgets every held and landed heal: at the end of a fight and on a change of area.</summary>
	internal static void Clear()
	{
		_held.Clear();
		_landed.Clear();
	}
}
