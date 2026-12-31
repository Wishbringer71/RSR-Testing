using Dalamud.Game.ClientState.Conditions;
using Dalamud.Game.Config;
using ECommons;
using ECommons.DalamudServices;
using ECommons.ExcelServices;
using ECommons.GameFunctions;
using ECommons.GameHelpers;
using ECommons.Logging;
using FFXIVClientStructs.FFXIV.Client.Game;
using FFXIVClientStructs.FFXIV.Client.Game.Character;
using FFXIVClientStructs.FFXIV.Client.Game.Control;
using FFXIVClientStructs.FFXIV.Client.Game.Fate;
using FFXIVClientStructs.FFXIV.Client.Game.UI;
using Lumina.Excel.Sheets;
using System.Collections.Concurrent;
using System.Collections.Frozen;
using Action = Lumina.Excel.Sheets.Action;
using Buddy = FFXIVClientStructs.FFXIV.Client.Game.UI.Buddy;
using CharacterManager = FFXIVClientStructs.FFXIV.Client.Game.Character.CharacterManager;
using CombatRole = RotationSolver.Engine.Data.CombatRole;

namespace RotationSolver.Engine.State;

internal static partial class DataCenter
{
	/// <summary>
	/// Whether a tankbuster lock-on VFX that is not on the learned list of markers without a hit sits on
	/// <paramref name="objectId"/>. A marker fixes whom its tankbuster hits, whatever the enmity (concept 09,
	/// "Wann eine Herausforderung den Treffer noch umlenkt").
	/// </summary>
	internal static bool IsTankbusterVfxOn(ulong objectId)
	{
		if (VfxDataQueue == null || VfxDataQueue.IsEmpty)
		{
			return false;
		}

		foreach (var s in VfxDataQueue)
		{
			if (s.ObjectId != objectId || string.IsNullOrEmpty(s.Path))
			{
				continue;
			}

			if (IsTankbusterMarkerPath(s.Path) && !IsFalsifiedTankbusterMarker(s.Path))
			{
				return true;
			}
		}
		return false;
	}

	public static bool IsHostileStop(IBattleChara h)
	{
		return IsHostileCastingStopBase(h, static act => OtherConfiguration.HostileCastingStop.Contains(act.RowId));
	}

	/// <summary>
	/// Gets the sheet row of the action the character is casting; false, with an empty row, when there is none.
	/// </summary>
	private static bool TryGetCastAction(IBattleChara h, out Action action)
	{
		var row = Service.GetSheet<Action>().GetRowOrDefault(h.CastActionId);
		action = row ?? default;
		return row is { RowId: not 0 };
	}

	/// <summary>True when any queued visual effect passes the given check; false for an empty queue.</summary>
	public static bool IsCastingVfx(ConcurrentQueue<VfxNewData> vfxData, Func<VfxNewData, bool> isVfx)
	{
		if (vfxData == null || vfxData.IsEmpty)
		{
			return false;
		}

		foreach (var data in vfxData)
		{
			if (isVfx(data))
			{
				return true;
			}
		}
		return false;
	}

	/// <summary>
	/// True while a stack marker for several hits in a row is queued, on anyone, the player's own party or not. False
	/// without a player.
	/// </summary>
	public static bool IsCastingMultiHit()
	{
		return IsCastingVfx(VfxDataQueue, s =>
		{
			if (!Player.Available || Player.Object == null)
			{
				return false;
			}

			if (string.IsNullOrEmpty(s.Path))
			{
				return false;
			}

			foreach (var p in MultiHitSharedPaths)
			{
				if (s.Path.StartsWith(p, PathCmp))
				{
					return true;
				}
			}

			return false;
		});
	}

	/// <summary>
	/// Whether a tankbuster marker stands on a member of the party (<see cref="TankbusterTargetIds"/>).
	/// </summary>
	/// <remarks>
	/// For every role, a tank too: his single-target defence also carries his help for the marked member -
	/// Intervention, Nascent Flash, The Blackest Night, Heart of Corundum, Reprisal - and what protects only himself
	/// asks <see cref="SingleHitReachesPlayer"/> (A233). Until A328 a tank counted only a marker on himself, a
	/// condition from the time his single-target defence was his own mitigation alone (upstream a89f402d0), and a
	/// marker on the co-tank opened nothing. A marker on someone outside the party - another alliance group's tank -
	/// hits none of us, as for the area markers (A220).
	/// </remarks>
	public static bool IsCastingTankVfx()
	{
		lock (_tankbusterLock)
		{
			return TankbusterTargetIds.Count > 0;
		}
	}

	/// <summary>
	/// Rebuilds <see cref="TankbusterTargetIds"/>: every living party member a tankbuster marker stands on that is not
	/// on the learned list of markers without a hit. Once per frame, after the party list (TargetUpdater).
	/// </summary>
	/// <remarks>
	/// Recognition only - whom the marker names, for every role. Until A328 the list was filled as a side effect of
	/// <see cref="IsCastingTankVfx"/> under its condition that a tank counts only a marker on himself (upstream
	/// e34a801fe built the list into that answer): a tank's list never held the co-tank, so Heart of Corundum and
	/// Aurora "on tankbuster targets" never reached him. It was also rebuilt only when the state updater asked that
	/// answer - not for a damage dealer, not with single-target defence off, not after the pull rule had opened the
	/// flag - and could name a marker that had gone.
	/// </remarks>
	internal static void UpdateTankbusterTargets()
	{
		// Named in the meantime: from here on the defence follows the mask, and a hit says nothing about the scene.
		if (BMRTankbusterHitsPlayer != null)
		{
			_unnamedTankbusterLandsBy = 0;
		}

		lock (_tankbusterLock)
		{
			TankbusterTargetIds.Clear();
			var party = PartyMembers;
			if (VfxDataQueue == null || VfxDataQueue.IsEmpty || party == null || party.Count == 0)
			{
				return;
			}

			foreach (var s in VfxDataQueue)
			{
				// The path first: the learned list is looked up in lower case, a new string per effect.
				if (string.IsNullOrEmpty(s.Path) || !IsTankbusterMarkerPath(s.Path) || IsFalsifiedTankbusterMarker(s.Path))
				{
					continue;
				}

				// Against the party, a handful of members, not the object table, which is searched in full for
				// every id (A325).
				for (var i = 0; i < party.Count; i++)
				{
					var member = party[i];
					if (member.GameObjectId == s.ObjectId)
					{
						if (!member.IsDead && !TankbusterTargetIds.Contains(member.GameObjectId))
						{
							TankbusterTargetIds.Add(member.GameObjectId);
						}

						break;
					}
				}
			}
		}
	}

	/// <summary>
	/// Whether a known tankbuster is aimed at <paramref name="member"/>: a tankbuster marker on him
	/// (<see cref="TankbusterTargetIds"/>), or an enemy casting at him an action on the tankbuster list or one the
	/// tankbuster table has measured; or a BossModReborn tankbuster that names him (<see cref="BMRTankbusterNames"/>).
	/// </summary>
	/// <remarks>
	/// Recognition: whom the tankbuster is aimed at, decided by no option and no threshold. A targeted cast keeps
	/// the target it had at its start (concept 09, "Wann eine Herausforderung den Treffer noch umlenkt"); it counts
	/// in the window of every cast-based tankbuster (<see cref="IsHostileCastingBase"/>, the GCD before the last), so
	/// a press made in it reaches the server before the snapshot. Not the unlisted reading that opens a tank's
	/// single-target defence - an enemy casting at the one it attacks: it matches every uninterruptible trash cast at
	/// the tank holding a pull, harmless for his free mitigation, wrong for help that costs MP or gauge (C10,
	/// <c>CustomRotation.TankbusterOnMe</c>). A measured tankbuster is known from its second cast on.
	/// </remarks>
	internal static bool IsTankbusterAimedAt(IBattleChara member)
	{
		if (member == null)
		{
			return false;
		}

		var id = member.GameObjectId;
		lock (_tankbusterLock)
		{
			if (TankbusterTargetIds.Contains(id))
			{
				return true;
			}
		}

		var casters = AreaCasters;
		if (casters != null)
		{
			for (var i = 0; i < casters.Count; i++)
			{
				if (IsKnownTankbusterCastAt(casters[i], id))
				{
					return true;
				}
			}
		}

		return BMRTankbusterNames(member);
	}

	/// <summary>
	/// Whether BossModReborn's imminent tankbuster names <paramref name="member"/> (concept 09, "Wen eine Vorhersage außer
	/// dir nennt", A1357): the player by bit 0 of its mask, another living tank of the party once <see
	/// cref="BMRTankbusterNamesEveryOtherTank"/>.
	/// </summary>
	private static bool BMRTankbusterNames(IBattleChara member)
	{
		return Player.Object is { } player && player.GameObjectId == member.GameObjectId
			? BMRTankbusterHitsPlayer == true
			: BMRTankbusterNamesEveryOtherTank && !member.IsDead && member.IsJobCategory(JobRole.Tank);
	}

	/// <summary>
	/// Whether BossModReborn's imminent tankbuster names at least as many party members beside the player as the party has
	/// other living tanks. A tankbuster is for the tanks, so those it names are they. Which of its slots holds whom is not
	/// asked: a slot is kept until its member leaves and then filled anew, so the order cannot be told from here.
	/// </summary>
	private static bool BMRTankbusterNamesEveryOtherTank
	{
		get
		{
			if (BMRTankbusterHitsPlayer == null)
			{
				return false;
			}

			// Bits 1 to 7 are the party beside the player; from 8 on come other alliances and friendly figures.
			var named = System.Numerics.BitOperations.PopCount(BMRNextDamagePlayers & 0xFE);
			var tanks = 0;
			var playerId = Player.Object?.GameObjectId ?? 0;
			var party = PartyMembers;
			for (var i = 0; i < party.Count; i++)
			{
				if (party[i] is { IsDead: false } member && member.GameObjectId != playerId && member.IsJobCategory(JobRole.Tank))
				{
					tanks++;
				}
			}

			return tanks > 0 && named >= tanks;
		}
	}

	private static readonly FrameCached<bool> _unnamedTankbusterIsForAnotherTank = new(FindUnnamedTankbusterForAnotherTank);

	// Until when the tankbuster the rule gave to the other tank lands, on the stopwatch's clock; and the territory in
	// which one so given hit the player after all.
	private static long _unnamedTankbusterLandsBy;
	private static uint _unnamedTankbusterMissedIn;

	/// <summary>
	/// Whether BossModReborn's imminent tankbuster, whose mask still belongs to an earlier event, is taken to be another
	/// living tank's: a marker or known tankbuster cast is aimed at another member and none at the player or in reach of
	/// him, or, without such a sign, no enemy attacks the player and one attacks the other tank (concept 13, "Unbekannte
	/// Maske beim Tank", A1373). False again in a territory where one so taken hit him.
	/// </summary>
	private static bool UnnamedTankbusterIsForAnotherTank => _unnamedTankbusterIsForAnotherTank.Value;

	/// <summary>
	/// True when BossModReborn predicts a tankbuster without a usable target and the scene points to another tank.
	/// Remembers when it lands, so a hit on the player after all is noticed, and stays false in an area where that has
	/// happened.
	/// </summary>
	private static bool FindUnnamedTankbusterForAnotherTank()
	{
		if (Player.Object is not { } player || !BMRTankbusterImminent || BMRTankbusterHitsPlayer != null
			|| _unnamedTankbusterMissedIn == TerritoryID || !SceneNamesAnotherTank(player))
		{
			return false;
		}

		var now = System.Diagnostics.Stopwatch.GetTimestamp();
		if (now > _unnamedTankbusterLandsBy)
		{
			DefenseTrace.Line($"unnamed tankbuster in {BMRNextTankbusterIn:F1} s taken for the other tank's");
		}

		_unnamedTankbusterLandsBy = now + (long)((BMRNextTankbusterIn + DefaultGCDTotal) * System.Diagnostics.Stopwatch.Frequency);
		return true;
	}

	/// <summary>
	/// True when another living tank is in the party and a marker or known tankbuster cast is aimed at another member,
	/// or, without such a sign, enemies attack another tank and none the player. False once a tankbuster is cast at the
	/// player or reaches him.
	/// </summary>
	private static bool SceneNamesAnotherTank(IBattleChara player)
	{
		if (IsHostileCastingTankBusterAtMe)
		{
			return false;
		}

		var otherTank = false;
		var aimedAtOther = false;
		var party = PartyMembers;
		for (var i = 0; i < party.Count; i++)
		{
			if (party[i] is not { IsDead: false } member || member.GameObjectId == player.GameObjectId)
			{
				continue;
			}

			otherTank |= member.IsJobCategory(JobRole.Tank);
			lock (_tankbusterLock)
			{
				aimedAtOther |= TankbusterTargetIds.Contains(member.GameObjectId);
			}

			var casters = AreaCasters;
			for (var c = 0; casters != null && c < casters.Count; c++)
			{
				if (IsKnownTankbusterCastAt(casters[c], member.GameObjectId))
				{
					if (CastReachesPlayer(casters[c]))
					{
						return false;
					}

					aimedAtOther = true;
				}
			}
		}

		return otherTank && (aimedAtOther || EnemiesAttackAnotherTankOnly(player.GameObjectId));
	}

	/// <summary>
	/// True when an enemy attacks another living tank of the party and none attacks the player. Enemies on other
	/// members do not matter.
	/// </summary>
	private static bool EnemiesAttackAnotherTankOnly(ulong playerId)
	{
		var attacked = false;
		var hostiles = AllHostileTargets;
		for (var i = 0; hostiles != null && i < hostiles.Count; i++)
		{
			if (hostiles[i] is not { IsDead: false } enemy || enemy.TargetObjectId == 0)
			{
				continue;
			}

			if (enemy.TargetObjectId == playerId)
			{
				return false;
			}

			for (var m = 0; !attacked && m < PartyMembers.Count; m++)
			{
				attacked = PartyMembers[m] is { IsDead: false } member && member.GameObjectId == enemy.TargetObjectId
					&& member.IsJobCategory(JobRole.Tank);
			}
		}

		return attacked;
	}

	/// <summary>
	/// A tankbuster hit the player: one the rule had given to the other tank ends that reading for the territory.
	/// Not when the mask named him in the meantime, which his defence then followed.
	/// </summary>
	internal static void CheckUnnamedTankbuster(string action)
	{
		if (System.Diagnostics.Stopwatch.GetTimestamp() > _unnamedTankbusterLandsBy)
		{
			return;
		}

		_unnamedTankbusterLandsBy = 0;
		_unnamedTankbusterMissedIn = TerritoryID;
		DefenseTrace.Line($"unnamed tankbuster taken for the other tank's hit you: {action}; an unnamed one counts as yours here from now on");
	}

	/// <summary>
	/// Whether every tankbuster aimed at <paramref name="member"/> lands while he stands under Hallowed Ground or
	/// Superbolide: each has a hit that is timed, a cast or a BossModReborn prediction, and the invulnerability lasts past
	/// it. False with a marker on him, which states no landing time, and when nothing is aimed at him.
	/// </summary>
	/// <remarks>
	/// For the decision under "hold mitigation under invulnerability" (a tank the hit cannot touch gets nothing from a
	/// mitigation on him), as the healer's own hold reads it (StateUpdater): the
	/// end of the cast plus one GCD for the hit to arrive.
	/// </remarks>
	internal static bool ImperviousPastAimedTankbuster(IBattleChara member)
	{
		if (member == null)
		{
			return false;
		}

		var id = member.GameObjectId;
		lock (_tankbusterLock)
		{
			if (TankbusterTargetIds.Contains(id))
			{
				return false;
			}
		}

		var latest = LastTankbusterCastLandsWithin(id, false);
		if (BMRTankbusterNames(member))
		{
			latest = Math.Max(latest, BMRNextTankbusterIn + DefaultGCDTotal);
		}

		return latest >= 0f && member.ImperviousThrough(latest);
	}

	// Seconds until the last known tankbuster cast at this member has landed: the rest of its cast, one GCD for the hit to
	// arrive and, where asked, the span of its series. Negative without one.
	private static float LastTankbusterCastLandsWithin(ulong id, bool withSeries)
	{
		var latest = -1f;
		var casters = AreaCasters;
		if (casters == null)
		{
			return latest;
		}

		for (var i = 0; i < casters.Count; i++)
		{
			var h = casters[i];
			if (IsKnownTankbusterCastAt(h, id))
			{
				latest = Math.Max(latest, h.TotalCastTime - h.CurrentCastTime + DefaultGCDTotal
					+ (withSeries ? TankbusterTable.SeriesSpan(h.CastActionId) : 0f));
			}
		}

		return latest;
	}

	/// <summary>
	/// What the one tankbuster aimed at <paramref name="member"/> takes and leaves him, by the tankbuster table, as shares
	/// of his maximum HP: <paramref name="share"/> under the mitigation that still stands at the hit
	/// (<see cref="TankbusterTable.PredictedShare"/>), <paramref name="left"/> his HP now plus the barriers that still
	/// stand then, less that share. <paramref name="actionId"/> names the hit. False when this cannot be said: nothing or
	/// more than one tankbuster aimed at him, a hit the table has not measured, a marker with neither a cast nor a learned
	/// hit, a BossModReborn prediction on him, or a member who is not a tank - the table rates hits on tanks (A312).
	/// </summary>
	/// <remarks>
	/// Recognition, the footing of the tankbuster plan (concept 09, "Die Rechnung"): the highest measured sum of a cast's
	/// hits, HP now, only what stands until its last hit - the cast's rest plus one GCD plus the series' span -, no heal
	/// that might come. The hit is a cast at him, a
	/// tankbuster cast at no other member while a marker stands on him, or with a marker and no such cast the hit learned
	/// after the same marker in this area (<see cref="TankbusterMarkerWatch.LearnedHitOn"/>), counted without what lies
	/// on an enemy, as the plan counts it. For help from others: whether it is called for is the reader's question (A373).
	/// </remarks>
	internal static bool AimedTankbusterLeaves(IBattleChara member, out uint actionId, out float share, out float left)
	{
		actionId = 0;
		share = 0f;
		left = 0f;
		if (member == null || member.IsDead || member.MaxHp == 0 || !member.IsJobCategory(JobRole.Tank)
			|| (Player.Object is { } player && player.GameObjectId == member.GameObjectId && BMRTankbusterHitsPlayer == true))
		{
			return false;
		}

		if (!TryGetAimedTankbuster(member, out actionId, out var attacker, out var remaining))
		{
			return false;
		}

		// What mitigates the hit has to stand until the series' last hit (concept 09, "H_S", A454).
		var horizon = remaining + DefaultGCDTotal + TankbusterTable.SeriesSpan(actionId);
		share = TankbusterTable.PredictedShare(actionId, member, attacker, horizon);
		if (share <= 0f)
		{
			return false;
		}

		var maxHp = (float)member.MaxHp;
		left = (member.CurrentHp / maxHp) + TankbusterForecast.BarrierAt(member, horizon, maxHp) - share;
		return true;
	}

	/// <summary>
	/// How often over <paramref name="member"/> has what the tankbuster aimed at him takes: his HP and the barrier that
	/// stands at the hit, over the measured hit under his mitigation and the attacker's, as in the tankbuster plan. Below one
	/// it kills him. A hit the table has not measured counts as his whole maximum HP, the same for everyone. Of several
	/// members aimed at, the help goes to the lowest (concept 09, "Hilfe für das Ziel eines Tankbusters", A1314).
	/// </summary>
	internal static float TankbusterReserve(IBattleChara member)
	{
		if (member.MaxHp == 0)
		{
			return float.MaxValue;
		}

		_ = TryGetAimedTankbuster(member, out var actionId, out var attacker, out var remaining);
		var horizon = remaining + DefaultGCDTotal + TankbusterTable.SeriesSpan(actionId);
		var share = TankbusterTable.PredictedShare(actionId, member, attacker, horizon);
		if (share <= 0f)
		{
			share = TankbusterTable.MitigationFactor(actionId, member, attacker, horizon) / (1f + TankbusterTable.MaxHpRaise(member, horizon));
		}

		var maxHp = (float)member.MaxHp;
		var has = (member.CurrentHp / maxHp) + TankbusterForecast.BarrierAt(member, horizon, maxHp);
		return share > 0f ? has / share : float.MaxValue;
	}

	/// <summary>
	/// Seconds until every tankbuster aimed at <paramref name="member"/> has landed, its series included; zero when none is
	/// aimed at him, and <see cref="float.MaxValue"/> when a marker on him states no time.
	/// </summary>
	internal static float AimedTankbustersLandWithin(IBattleChara member)
	{
		if (TryGetAimedTankbuster(member, out var actionId, out _, out var remaining))
		{
			return remaining + DefaultGCDTotal + TankbusterTable.SeriesSpan(actionId);
		}

		var id = member.GameObjectId;
		lock (_tankbusterLock)
		{
			if (TankbusterTargetIds.Contains(id))
			{
				return float.MaxValue;
			}
		}

		var predicted = BMRTankbusterNames(member) ? BMRNextTankbusterIn + DefaultGCDTotal : 0f;
		return Math.Max(predicted, LastTankbusterCastLandsWithin(id, true));
	}

	// The one tankbuster aimed at this member, cast at him or by his marker, or the hit learned after the marker; false
	// without one and where several are.
	private static bool TryGetAimedTankbuster(IBattleChara member, out uint actionId, out IBattleChara? attacker, out float remaining)
	{
		actionId = 0;
		attacker = null;
		remaining = 0f;
		var id = member.GameObjectId;
		bool marked;
		lock (_tankbusterLock)
		{
			marked = TankbusterTargetIds.Contains(id);
		}

		var hits = 0;
		var casters = AreaCasters;
		if (casters != null)
		{
			for (var i = 0; i < casters.Count; i++)
			{
				var h = casters[i];
				if (h == null || !h.IsValid() || !h.IsCasting
					|| (!OtherConfiguration.HostileCastingTank.Contains(h.CastActionId) && !TankbusterForecast.IsLearned(h.CastActionId))
					|| (h.CastTargetObjectId != id && !(marked && !IsOtherPartyMember(h.CastTargetObjectId, id))))
				{
					continue;
				}

				hits++;
				actionId = h.CastActionId;
				attacker = h;
				remaining = h.TotalCastTime - h.CurrentCastTime;
			}
		}

		if (hits == 0 && marked && TankbusterMarkerWatch.LearnedHitOn(id, out var learned, out var learnedIn, out _))
		{
			hits = 1;
			actionId = learned;
			remaining = learnedIn;
		}

		if (hits == 1)
		{
			return true;
		}

		actionId = 0;
		attacker = null;
		remaining = 0f;
		return false;
	}

	// Whether this object is a party member other than the one with exceptId: a cast aimed at him is his.
	private static bool IsOtherPartyMember(ulong objectId, ulong exceptId)
	{
		if (objectId == 0 || objectId == exceptId)
		{
			return false;
		}

		var party = PartyMembers;
		for (var i = 0; i < party.Count; i++)
		{
			if (party[i] is { } m && m.GameObjectId == objectId)
			{
				return true;
			}
		}

		return false;
	}

	// When help for a member was last held back for a small measured tankbuster, per member and action: one trace line
	// per hit, as the area skip writes one per cast (A334).
	private static readonly ConcurrentDictionary<(ulong, uint), DateTime> _tankbusterHelpHeld = new();

	/// <summary>
	/// Writes once per hit that help for <paramref name="member"/> is held back: the measured tankbuster
	/// <paramref name="actionId"/> takes <paramref name="share"/> and leaves him <paramref name="left"/> of his maximum HP.
	/// </summary>
	internal static void NoteTankbusterHelpHeld(IBattleChara member, uint actionId, float share, float left, float line)
	{
		var key = (member.GameObjectId, actionId);
		var now = DateTime.UtcNow;
		if (_tankbusterHelpHeld.TryGetValue(key, out var last) && (now - last).TotalSeconds <= DefaultGCDTotal)
		{
			_tankbusterHelpHeld[key] = now;
			return;
		}

		_tankbusterHelpHeld[key] = now;

		// A739 (concept 24, "Speicher"): an entry is read only within a GCD; the older ones go when a new hit is written,
		// so the store holds the hits of the last moments, not every enemy and action of the session.
		foreach (var (heldKey, at) in _tankbusterHelpHeld)
		{
			if ((now - at).TotalSeconds > DefaultGCDTotal)
			{
				_ = _tankbusterHelpHeld.TryRemove(heldKey, out _);
			}
		}

		var name = Service.GetSheet<Action>().GetRowOrDefault(actionId)?.Name.ToString() ?? "?";
		DefenseTrace.Line($"tankbuster help held: {name} #{actionId} on {member.Name.TextValue} takes {share:P0} of max HP"
			+ $" and leaves {left:P0}, above the single heal line {line:P0} and under a large shield");
	}

	// An enemy - a helper too - casting at the member with this id an action on the tankbuster list or one the
	// tankbuster table has measured, in the window of the cast recognition.
	private static bool IsKnownTankbusterCastAt(IBattleChara? h, ulong id)
	{
		if (h == null || h.CastTargetObjectId != id)
		{
			return false;
		}

		return IsHostileCastingBase(h, act => OtherConfiguration.HostileCastingTank.Contains(act.RowId)
			|| TankbusterForecast.IsLearned(act.RowId));
	}

	/// <summary>
	/// Would a press made now reach the server before a hit BossModReborn predicts <paramref name="hitIn"/> seconds
	/// ahead? Its time is the end of the cast or the moment the action goes off (<c>CastFinishAt</c> in its components,
	/// the transition of the flagged state in its timeline; BossModReborn be8ff77) - the snapshot, where a mitigation
	/// has to stand. A press goes out once the animation lock, an own cast or a block on every ability ends, and takes
	/// the measured round trip to arrive (concept 09, "Spielerweite Sperre und Frist", the deadline of the tankbuster
	/// plan). Before the first measurement only the time until it can go out counts.
	/// </summary>
	internal static bool PressReachesBeforeSnapshot(float hitIn)
	{
		if (hitIn is <= 0f or >= float.MaxValue)
		{
			return false;
		}

		var free = ObjectHelper.GetInstantHealLeadTime();
		if (StatusHelper.PlayerAbilitiesLocked(out var lockedFor))
		{
			free = Math.Max(free, lockedFor);
		}

		return hitIn - Math.Max(0f, TankbusterForecast.RoundTrip) > free;
	}

	/// <summary>Whether a VFX path is one of the tankbuster markers, before the learned exclusions.</summary>
	internal static bool IsTankbusterMarkerPath(string path)
	{
		foreach (var p in TankbusterPaths)
		{
			if (path.StartsWith(p, PathCmp))
			{
				return true;
			}
		}

		return false;
	}

	/// <summary>
	/// Whether the marker entry <paramref name="key"/> is locked as "no tankbuster" in the running game version (concept
	/// 13, "Stufe 4", 4a): a lock from an earlier version, or from before stage 4, is a hypothesis and does not hold - the
	/// marker counts as a tankbuster until it goes without a hit again. Nothing holds while the version cannot be read.
	/// </summary>
	internal static bool MarkerLockHolds(string key, bool trace = true)
	{
		if (!OtherConfiguration.TankbusterMarkerWithoutHit.Contains(key))
		{
			return false;
		}

		if (OtherConfiguration.GameVersion is { } game && OtherConfiguration.TankbusterMarkerWithoutHitGame.TryGetValue(key, out var seen)
			&& seen == game)
		{
			return true;
		}

		if (trace && _markerLocksTakenOver.TryAdd(key, 0))
		{
			DefenseTrace.Line($"tankbuster marker {key}: no hit seen in an earlier game version only - counted as a tankbuster"
				+ " until it goes without a hit in this one");
		}

		return false;
	}

	// The number that follows <key> in <path>, digits only.
	private static bool DigitsAfter(string path, string key, out int number)
	{
		number = 0;
		var start = path.IndexOf(key, StringComparison.Ordinal);
		if (start < 0)
		{
			return false;
		}

		start += key.Length;
		var end = start;
		while (end < path.Length && char.IsAsciiDigit(path[end]))
		{
			end++;
		}

		return end > start && int.TryParse(path.AsSpan(start, end - start), System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture, out number);
	}

	// Whether a marker sits on the player or a member of his own party, Duty Support companions
	// included whatever the NPC party setting says: they share the stack as a player would.
	private static bool IsOwnPartyMarker(ulong objectId)
	{
		var player = Player.Object;
		if (player != null && objectId == player.GameObjectId)
		{
			return true;
		}

		return Svc.Objects.SearchById(objectId) is IBattleChara marked
			&& (marked.IsParty() || marked.IsNpcPartyMember());
	}

	// Fields only this part reads; they read no other static at start, so no order binds them to another file (concept 24).
	private static readonly ConcurrentDictionary<string, byte> _markerLocksTakenOver = new();
}
