using ECommons.GameHelpers;
using RotationSolver.Integrations.IPC;

namespace RotationSolver.Updaters;

/// <summary>Reads BossModReborn's predicted hits into <see cref="DataCenter.BMRHits"/> (concept 08, "Die ganze Trefferliste").</summary>
internal static partial class BossModUpdater
{
	/// <summary>
	/// Fills <see cref="DataCenter.BMRHits"/>: every predicted hit with those it names, or, from a BossModReborn before
	/// 7.5.8.40, what its single values tell. <paramref name="nextIn"/>, <paramref name="nextType"/> and <paramref
	/// name="nextPlayers"/> describe its soonest hit; hits already due are left out.
	/// </summary>
	private static void ReadHits(float nextIn, PredictedDamageType nextType, ulong nextPlayers)
	{
		var hits = DataCenter.BMRHits;
		hits.Clear();
		// The version that renamed its functions brought the list; the one before would refuse every call with an exception.
		if (!BossModIpc.HasPresets && BMRTimeline_IPCSubscriber.GetPredictedDamage is { } list)
		{
			try
			{
				var playerId = Player.Object?.EntityId ?? 0;
				foreach (var hit in BMRTimeline_IPCSubscriber.ReadList<BMRTimeline_IPCSubscriber.PredictedDamage>(list()))
				{
					if (DiscardPastEvent(hit.In) < float.MaxValue && Enum.TryParse<PredictedDamageType>(hit.Type, out var type))
					{
						hits.Add(new(type, hit.In, hit.Players.Contains(playerId), CountParty(hit.Players), hit.Players));
					}
				}

				return;
			}
			catch (Exception ex)
			{
				LogIpcError("Hints.GetPredictedDamage", ex);
				hits.Clear();
			}
		}

		// Its mask of those hit belongs to the soonest hit: bit 0 is the player (PartyState.PlayerSlot), 0 to 7 his party.
		if (nextIn < float.MaxValue)
		{
			hits.Add(new(nextType, nextIn, (nextPlayers & 1ul) != 0ul, BitOperations.PopCount((uint)(byte)nextPlayers), null));
		}

		AddUnnamed(PredictedDamageType.Raidwide, BMRTimeline_IPCSubscriber.NextRaidwideDamageIn, "Hints.NextRaidwideDamageIn");
		AddUnnamed(PredictedDamageType.Tankbuster, BMRTimeline_IPCSubscriber.NextTankbusterDamageIn, "Hints.NextTankbusterDamageIn");

		// The first hit of a kind other than the soonest: when it comes, not whom it hits.
		void AddUnnamed(PredictedDamageType type, Func<float>? next, string endpoint)
		{
			var hitIn = nextType == type && nextIn < float.MaxValue ? float.MaxValue : NormalizeTimer(SafeCall(next, float.MaxValue, endpoint));
			if (hitIn < float.MaxValue)
			{
				hits.Add(new(type, hitIn, null, 0, null));
			}
		}
	}

	/// <summary>How many of the player's party, himself included, are among these entity ids.</summary>
	private static int CountParty(List<ulong> ids)
	{
		var count = 0;
		var party = DataCenter.PartyMembers;
		for (var i = 0; i < party.Count; i++)
		{
			count += ids.Contains(party[i].EntityId) ? 1 : 0;
		}

		return count;
	}
}
