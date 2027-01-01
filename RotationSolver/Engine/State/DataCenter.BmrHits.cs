using ECommons.GameHelpers;

namespace RotationSolver.Engine.State;

/// <summary>
/// Every hit BossModReborn predicts, with whom it hits (concept 08, "Wann eine BossModReborn-Vorhersage ihn betrifft",
/// "Die ganze Trefferliste").
/// </summary>
internal static partial class DataCenter
{
	/// <summary>
	/// One predicted hit: its kind, the seconds until it lands, whether it hits the player (null: not named), how many of the
	/// party it hits, and the entity ids of those hit (null: BossModReborn before 7.5.8.40 names only the player).
	/// </summary>
	internal readonly record struct BmrHit(PredictedDamageType Type, float In, bool? HitsPlayer, int PartyHit, List<ulong>? Members)
	{
		/// <summary>
		/// Whether this is an area hit on the player's party: a raidwide or a stack that hits the player or more than one
		/// member, or that names nobody. A tower, a bait or a charge on one other member is none.
		/// </summary>
		internal bool IsAreaHitOnParty => Type is PredictedDamageType.Raidwide or PredictedDamageType.Shared
			&& (HitsPlayer != false || PartyHit > 1);
	}

	/// <summary>The predicted hits still to come, soonest first; read anew with every reading of BossModReborn.</summary>
	internal static List<BmrHit> BMRHits { get; } = [];

	/// <summary>The soonest predicted hit on the player's party as a whole; null without one.</summary>
	internal static BmrHit? BMRNextAreaHit
	{
		get
		{
			for (var i = 0; i < BMRHits.Count; i++)
			{
				if (BMRHits[i].IsAreaHitOnParty)
				{
					return BMRHits[i];
				}
			}

			return null;
		}
	}

	/// <summary>The soonest predicted tankbuster of the list, whomever it hits; null without one.</summary>
	internal static BmrHit? BMRNextListedTankbuster
	{
		get
		{
			for (var i = 0; i < BMRHits.Count; i++)
			{
				if (BMRHits[i].Type == PredictedDamageType.Tankbuster)
				{
					return BMRHits[i];
				}
			}

			return null;
		}
	}

	/// <summary>
	/// Whether BossModReborn says whom its next tankbuster hits. Not where its timeline, which names nobody, announces one
	/// more than a GCD ahead of the first in the list: that is another hit. Within a GCD one defence answers both.
	/// </summary>
	internal static bool BMRTankbusterTargetsKnown => BMRNextListedTankbuster is { HitsPlayer: not null } listed
		&& listed.In <= BMRNextTankbusterIn + DefaultGCDTotal;

	/// <summary>
	/// Seconds until the first predicted tankbuster that hits the player, or that names nobody; float.MaxValue when every one
	/// is somebody else's. Where the next one's targets are unknown (<see cref="BMRTankbusterTargetsKnown"/>) it is the next
	/// tankbuster, and the reader decides whose it is.
	/// </summary>
	internal static float BMRTankbusterOnPlayerIn
	{
		get
		{
			if (!BMRTankbusterTargetsKnown)
			{
				return BMRNextTankbusterIn;
			}

			for (var i = 0; i < BMRHits.Count; i++)
			{
				if (BMRHits[i].Type == PredictedDamageType.Tankbuster && BMRHits[i].HitsPlayer != false)
				{
					return BMRHits[i].In;
				}
			}

			return float.MaxValue;
		}
	}

	/// <summary>
	/// Seconds until the next predicted tankbuster to take as one on the player; float.MaxValue without one. One that names its
	/// targets counts where it names him. One that names nobody counts for a tank, unless the scene points to the other tank
	/// (<see cref="UnnamedTankbusterIsForAnotherTank"/>, A1373), and for anyone else only when no tank is in the party (A220).
	/// </summary>
	internal static float BMRTankbusterTakenOnPlayerIn
		=> BMRTankbusterTargetsKnown || (Role == JobRole.Tank ? !UnnamedTankbusterIsForAnotherTank : PartyTank == null)
			? BMRTankbusterOnPlayerIn
			: float.MaxValue;

	/// <summary>
	/// Seconds until the first predicted tankbuster that names this member; float.MaxValue when none does, also where
	/// BossModReborn names nobody.
	/// </summary>
	internal static float BMRTankbusterOnIn(IBattleChara member)
	{
		var isPlayer = Player.Object is { } player && player.EntityId == member.EntityId;
		for (var i = 0; i < BMRHits.Count; i++)
		{
			var hit = BMRHits[i];
			if (hit.Type == PredictedDamageType.Tankbuster
				&& (isPlayer ? hit.HitsPlayer == true : hit.Members?.Contains(member.EntityId) == true))
			{
				return hit.In;
			}
		}

		return float.MaxValue;
	}

	/// <summary>
	/// Seconds until the first predicted tankbuster to expect on this member; float.MaxValue without one. The one that names
	/// him, or one that names nobody where he is a tank; on the player as <see cref="BMRTankbusterTakenOnPlayerIn"/> reads
	/// it. A BossModReborn before 7.5.8.40 names only the player: one that is not his may be this tank's (concept 09,
	/// "Wessen Ansage zählt", A1785).
	/// </summary>
	internal static float BMRTankbusterExpectedOnIn(IBattleChara member)
	{
		if (Player.Object is { } player && player.EntityId == member.EntityId)
		{
			return BMRTankbusterTakenOnPlayerIn;
		}

		var tank = member.IsJobCategory(JobRole.Tank);
		if (!BMRTankbusterTargetsKnown)
		{
			return tank ? BMRNextTankbusterIn : float.MaxValue;
		}

		for (var i = 0; i < BMRHits.Count; i++)
		{
			var hit = BMRHits[i];
			if (hit.Type == PredictedDamageType.Tankbuster
				&& (hit.Members?.Contains(member.EntityId) ?? (tank && hit.HitsPlayer != true)))
			{
				return hit.In;
			}
		}

		return float.MaxValue;
	}

	/// <summary>
	/// Whether BossModReborn's tankbuster inside the mitigation window names <paramref name="member"/> (concept 09, "Wen eine
	/// Vorhersage außer dir nennt", A1357). Of another member an older BossModReborn says nothing: false.
	/// </summary>
	private static bool BMRTankbusterNames(IBattleChara member)
	{
		return BMRTankbusterImminent && !member.IsDead && BMRTankbusterOnIn(member) <= Service.Config.BMRTankbusterMitWindow;
	}

	/// <summary>
	/// Whether BossModReborn announces a tankbuster inside the mitigation window without saying whom of the party it hits: only
	/// its timeline names it, a BossModReborn before 7.5.8.40 names the player alone, or one it names is outside the party. It
	/// may then be a hit on a member no other source shows (concept 09, "Zielwahl", A1796).
	/// </summary>
	internal static bool BMRTankbusterLeavesTargetOpen
	{
		get
		{
			if (!BMRTankbusterImminent)
			{
				return false;
			}

			if (!BMRTankbusterTargetsKnown)
			{
				return true;
			}

			for (var i = 0; i < BMRHits.Count; i++)
			{
				var hit = BMRHits[i];
				if (hit.Type == PredictedDamageType.Tankbuster && hit.In <= Service.Config.BMRTankbusterMitWindow
					&& (hit.Members is not { Count: > 0 } members || members.Count > hit.PartyHit))
				{
					return true;
				}
			}

			return false;
		}
	}

	/// <summary>
	/// For the trace: whom of the party beside the player the next tankbuster names - "names every other tank" where each
	/// other living tank is among them, otherwise their number; empty when it names no other.
	/// </summary>
	private static string BMRTankbusterNamesOthers()
	{
		if (BMRNextListedTankbuster is not { Members: { } members })
		{
			return string.Empty;
		}

		int named = 0, tanks = 0, namedTanks = 0;
		var playerId = Player.Object?.EntityId ?? 0;
		var party = PartyMembers;
		for (var i = 0; i < party.Count; i++)
		{
			if (party[i] is not { IsDead: false } member || member.EntityId == playerId)
			{
				continue;
			}

			var isNamed = members.Contains(member.EntityId);
			var isTank = member.IsJobCategory(JobRole.Tank);
			named += isNamed ? 1 : 0;
			tanks += isTank ? 1 : 0;
			namedTanks += isNamed && isTank ? 1 : 0;
		}

		return named == 0 ? string.Empty : tanks > 0 && namedTanks == tanks ? ", names every other tank" : $", names {named} other";
	}
}
