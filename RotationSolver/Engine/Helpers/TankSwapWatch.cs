using ECommons.DalamudServices;
using ECommons.GameHelpers;
using FFXIVClientStructs.FFXIV.Client.Game.UI;
namespace RotationSolver.Engine.Helpers;

/// <summary>
/// What the fight shows about a tank swap after a tankbuster on the player: whether a repeat of that
/// buster would kill him, and which other tank in the party would hold its source after a Shirk.
/// Concept 09, "Tankwechsel nach einem Tankbuster".
/// </summary>
/// <remarks>
/// <para>Detection only: nothing here reads the option or casts. The consumer
/// (<c>CustomRotation.TankSwapAbility</c>) decides, and writes the decision into the trace.</para>
///
/// <para>Whether Shirk moves the enemy at all is measured, not assumed. Its effect text moves a share
/// s of the user's enmity to the target (<see cref="DefensiveValues.EnmityTransferOf"/>, 25%), so the
/// receiver becomes the target from this side alone only when it held more than 1 - 2s of the user's
/// enmity beforehand. The party's enmity on the player's current target is in the game's own list
/// (<c>UIState.Hate</c>, the party list's enmity figures, 0 to 100 relative to the leader). Below that
/// the Shirk would change nothing about who takes the next hit and only cost the action for the
/// planned swap, so no candidate is named.</para>
///
/// <para>Self-correcting: the first auto-attack of the source after a swap Shirk shows whom it now
/// attacks. A Shirk that did not move it raises the margin the next one needs, for the rest of the
/// fight, by exactly the margin that failed.</para>
/// </remarks>
internal static partial class TankSwapWatch
{
	/// <summary>Forgets a swap target or source that is no longer the figure of its slot (A827), at the start of each pass.</summary>
	internal static void PruneStale()
	{
		if (Target != null && !Target.IsCurrent(_targetId))
		{
			Target = null;
		}

		if (ReclaimSource != null && !ReclaimSource.IsCurrent(_reclaimId))
		{
			ReclaimSource = null;
		}
	}

	// A832: the ids of the figures above, read when they were set - a figure that takes over a freed slot keeps the address.
	private static ulong _targetId, _reclaimId;

	/// <summary>
	/// The last tankbuster that hit the player: its source, action and name, the share of his maximum HP it took, and
	/// when.
	/// </summary>
	private sealed class Buster
	{
		public required ulong Source { get; init; }
		public required uint ActionId { get; init; }
		public required string Name { get; init; }
		public required float Share { get; init; }
		public required DateTime At { get; init; }
	}

	/// <summary>
	/// A tank swap by Shirk: the enemy, the tank it should go to, and the receiver's enmity after the transfer relative
	/// to the player's.
	/// </summary>
	private sealed class Pending
	{
		public required ulong Source { get; init; }
		public required ulong Receiver { get; init; }
		public required string ReceiverName { get; init; }
		public required float Ratio { get; init; }
	}

	/// <summary>
	/// An enemy to take from another tank with Provoke: source, the tank holding it, why, and whether that tank handed
	/// it over with Shirk.
	/// </summary>
	private sealed class TakeOver
	{
		public required ulong Source { get; init; }
		public required string SourceName { get; init; }
		public required ulong Holder { get; init; }
		public required string HolderName { get; init; }
		public required string Reason { get; init; }
		public required bool ByGesture { get; init; }
	}

	// The effect handler records from the game thread, the update reads on the framework thread.
	private static readonly object _gate = new();
	private static Buster? _last;
	private static Pending? _planned;
	private static Pending? _pending;
	// A swap that moved the enemy, until the player has taken it back or it is gone.
	private static Pending? _swappedAway;
	// Whether the enemy's next tankbuster has gone to the tank holding it since the swap.
	private static bool _holderTookBuster;
	// When the last hit of that tankbuster's series is due: a further one goes to whoever the enemy attacks then.
	private static DateTime _holderSeriesEnds;
	private static string _reclaimHeldWritten = string.Empty;
	private static readonly Dictionary<uint, float> _hardestShare = [];
	// What each tankbuster took of another tank this fight, as it arrived: his own mitigation is in it.
	private static readonly Dictionary<(ulong Tank, uint Action), float> _hardestOnOther = [];
	// Every vulnerability a tankbuster of this fight laid on the player: a later one without a status does not end the first.
	private static readonly HashSet<uint> _laidOnPlayer = [];
	// The after-transfer ratio receiver/player that last failed to move the source; a swap needs more.
	private static float _failedRatio = 1f;
	private static DateTime _heldWritten = DateTime.MinValue;

	// The other side of a swap (concept 09, "Tankwechsel nach einem Tankbuster"): the tankbuster each enemy last hit
	// somebody with, a co-tank's Shirk on the player while an enemy still attacks him, and the take-over chosen,
	// carried out and waiting for the enemy's next tankbuster.
	private static readonly Dictionary<ulong, uint> _lastActionBySource = [];
	private static ulong _shirkFrom;
	private static TakeOver? _takeOverNow;
	private static TakeOver? _takeOverPlanned;
	private static TakeOver? _takeOverOpen;
	// Enemies whose next tankbuster still hit the holder after a take-over: something other than the enmity fixed it.
	private static readonly HashSet<ulong> _takeOverIgnored = [];
	private static string _takeOverHeldWritten = string.Empty;

	/// <summary>
	/// The enemy to take from a co-tank in danger, or who handed it over with Shirk; 0 when none. Facts only - the
	/// setting is the consumer's (<c>ObjectHelper.CanProvoke</c>).
	/// </summary>
	public static ulong TakeOverSourceId { get; private set; }

	/// <summary>Why <see cref="TakeOverSourceId"/> is to be taken, for the trace.</summary>
	public static string TakeOverReason { get; private set; } = string.Empty;

	/// <summary>The tank a Shirk would hand the buster's source to, or null when none would hold it.</summary>
	public static IBattleChara? Target { get; private set; }

	/// <summary>Why the player is in danger after the buster, or empty when he is not.</summary>
	public static string Danger { get; private set; } = string.Empty;

	/// <summary>The receiver's figures for the trace line, or why there is none.</summary>
	public static string Detail { get; private set; } = string.Empty;

	/// <summary>
	/// Whether the player is in danger after a tankbuster right now - the state in which nothing may
	/// take the enemy back to him: provoke back only once the debuff and the critical state are over.
	/// </summary>
	public static bool PlayerInDanger { get; private set; }

	/// <summary>
	/// The enemy a swap handed to the co-tank, once the player is out of danger again; null otherwise.
	/// Whether his invulnerability is back is the consumer's question.
	/// </summary>
	public static IBattleChara? ReclaimSource { get; private set; }

	/// <summary>
	/// Beside <see cref="ReclaimSource"/>: the tank it now attacks carries a vulnerability and the player none, so the next
	/// tankbuster is safer with the player (concept 09, "Tankwechsel nach einem Tankbuster", A1612).
	/// </summary>
	public static bool HolderVulnerable { get; private set; }

	/// <summary>
	/// Whether a vulnerability a tankbuster of this fight laid on the player still stands in <paramref name="seconds"/> - one of a
	/// failed mechanic does not count (concept 09, "Tankwechsel nach einem Tankbuster", A1612).
	/// </summary>
	internal static bool TankbusterLeavesPlayerVulnerableIn(float seconds)
	{
		lock (_gate)
		{
			if (Player.Object is not { } player)
			{
				return false;
			}

			foreach (var status in _laidOnPlayer)
			{
				if (player.StatusTime(false, (StatusID)status) > seconds)
				{
					return true;
				}
			}

			return false;
		}
	}

	/// <summary>The source of the last tankbuster on the player while the danger holds.</summary>
	public static ulong DangerSource => Danger.Length > 0 && _last != null ? _last.Source : 0;

	/// <summary>
	/// The enemy whose enmity list decides where the tankbuster of <paramref name="source"/> goes: for a helper nobody can
	/// target the one enemy of its name (A1616), otherwise the figure itself.
	/// </summary>
	internal static ulong HolderOfEnmity(IBattleChara source)
	{
		return (TankbusterTable.DebuffCarrierOf(source) ?? source).GameObjectId;
	}

	/// <summary>
	/// An enemy action that is not an auto-attack reached the player. Called from the effect handler,
	/// on the game thread. <paramref name="markedForPlayer"/>: a tankbuster marker on the player stood
	/// for this hit and is not on the learned list of markers without one; <paramref name="listed"/>: the hit is on the
	/// tankbuster list. <paramref name="actionId"/> is the id the tankbuster table keeps it under - its cast's, where one
	/// explains the hit (A454).
	/// </summary>
	public static void RecordHitOnPlayer(uint actionId, string name, ulong source, float share, bool markedForPlayer, bool listed,
		List<uint> appliedStatuses)
	{
		lock (_gate)
		{
			if (!markedForPlayer && !listed)
			{
				return;
			}

			_lastActionBySource[source] = actionId;
			SettleTakeOver(source, Player.Object?.GameObjectId ?? 0, name);

			List<uint> vulnerabilities = [];
			foreach (var status in appliedStatuses)
			{
				if (StatusHelper.IsTankbusterVulnerability(status))
				{
					vulnerabilities.Add(status);
					_ = _laidOnPlayer.Add(status);
				}
			}

			_last = new Buster
			{
				Source = source,
				ActionId = actionId,
				Name = name,
				Share = share,
				At = DateTime.UtcNow,
			};

			if (!_hardestShare.TryGetValue(actionId, out var hardest) || share > hardest)
			{
				_hardestShare[actionId] = share;
			}

			NoteLeastShare(actionId, share);
			DefenseTrace.Line($"tankbuster on you: {name} #{actionId} for {share:P0} of max HP"
				+ (vulnerabilities.Count > 0 ? $", vulnerability {Describe(vulnerabilities)}" : string.Empty));
		}
	}

	/// <summary>
	/// An auto-attack from <paramref name="source"/> reached <paramref name="target"/>. Settles an open
	/// swap Shirk: the auto-attack goes to whoever holds the enemy now.
	/// </summary>
	public static void RecordAutoAttack(ulong source, ulong target)
	{
		lock (_gate)
		{
			if (_pending is not { } pending || pending.Source != source)
			{
				return;
			}

			_pending = null;
			if (target == pending.Receiver)
			{
				Moved(pending);
				return;
			}

			if (target == Player.Object?.GameObjectId)
			{
				if (pending.Ratio > _failedRatio)
				{
					_failedRatio = pending.Ratio;
				}

				DefenseTrace.Line($"tank swap did not move the enemy: it still attacks you; the next one needs more than"
					+ $" {_failedRatio:F2} of your enmity after the transfer");
			}
		}
	}

	/// <summary>
	/// Records that a Shirk moved the enemy to the other tank, so that taking it back can be judged from here on, and
	/// traces it. Called with the lock held.
	/// </summary>
	private static void Moved(Pending pending)
	{
		_swappedAway = pending;
		_holderTookBuster = false;
		_reclaimHeldWritten = string.Empty;
		DefenseTrace.Line($"tank swap moved the enemy: it now attacks {pending.ReceiverName}");
	}

	/// <summary>
	/// A tankbuster from <paramref name="source"/> reached <paramref name="target"/>, someone other than
	/// the player. After a swap this is the moment the enemy may come back: the swap follows the
	/// rhythm of the busters, and taking it back before the holder's buster would hand the player the
	/// next one himself and leave the co-tank's cooldowns unspent. <paramref name="share"/>: what it took of his maximum HP,
	/// kept as the measure of the next one on him.
	/// </summary>
	public static void RecordBusterOnOther(ulong source, ulong target, string name, uint actionId, float share)
	{
		lock (_gate)
		{
			if (share > 0f && (!_hardestOnOther.TryGetValue((target, actionId), out var hardest) || share > hardest))
			{
				_hardestOnOther[(target, actionId)] = share;
			}

			_lastActionBySource[source] = actionId;
			SettleTakeOver(source, target, name);

			// The holder: the receiver, or whoever the enemy attacks now if it has moved on.
			if (_swappedAway is { } away && away.Source == source && !_holderTookBuster
				&& (target == away.Receiver || Svc.Objects.SearchById(source) is IBattleChara enemy && enemy.TargetObjectId == target))
			{
				_holderTookBuster = true;
				_holderSeriesEnds = DateTime.UtcNow.AddSeconds(TankbusterTable.SeriesSpan(actionId));
				var holder = Svc.Objects.SearchById(target)?.Name.TextValue ?? "the co-tank";
				DefenseTrace.Line($"tankbuster on {holder}: {name} - the enemy may come back once you are safe");
			}
		}
	}

	/// <summary>
	/// A party member's Shirk reached the player. Handing the enemy back to him is decided by his measured
	/// danger, which covers the case without this signal. While an enemy still attacks him, the Shirk is a request
	/// to take it: a tank who shirks away does not want the next tankbuster.
	/// </summary>
	public static void RecordShirkOnPlayer(ulong from, string name)
	{
		lock (_gate)
		{
			_shirkFrom = from;
		}

		DefenseTrace.Line($"{name} shirked to you");
	}

	/// <summary>The consumer pressed Provoke on <see cref="TakeOverSourceId"/>.</summary>
	public static void TakeOverChosen()
	{
		lock (_gate)
		{
			_takeOverPlanned = _takeOverNow;
		}
	}

	// The enemy's next tankbuster after a take-over shows whether it followed the enmity. One that still hit the
	// holder had its target fixed some other way; on an announcement that enemy is not taken again this fight. The
	// other tank's own Shirk still counts - it is a request, not a reading of the fight.
	private static void SettleTakeOver(ulong source, ulong struck, string name)
	{
		_shirkFrom = 0;
		if (_takeOverOpen is not { } open || open.Source != source)
		{
			return;
		}

		_takeOverOpen = null;
		if (struck == Player.Object?.GameObjectId)
		{
			DefenseTrace.Line($"take-over held: you took {name} instead of {open.HolderName}");
		}
		else if (struck == open.Holder)
		{
			if (!open.ByGesture)
			{
				_ = _takeOverIgnored.Add(source);
			}

			DefenseTrace.Line($"take-over did not move {name}: it still hit {open.HolderName}, its target was fixed some other way"
				+ (open.ByGesture ? string.Empty : $"; no further take-over from {open.SourceName} on an announcement this fight"));
		}
	}

	/// <summary>Writes why the enemy is not yet taken back, once per reason and swap.</summary>
	public static void TraceReclaimHeld(string why)
	{
		lock (_gate)
		{
			if (_swappedAway == null || _reclaimHeldWritten == why)
			{
				return;
			}

			_reclaimHeldWritten = why;
			DefenseTrace.Line($"tank swap back waits: {why}");
		}
	}

	/// <summary>The consumer chose Shirk on <paramref name="receiver"/> for a swap.</summary>
	public static void PlanSwapShirk(ulong source, IBattleChara receiver, float ratio)
	{
		lock (_gate)
		{
			_planned = new Pending { Source = source, Receiver = receiver.GameObjectId, ReceiverName = receiver.Name.TextValue, Ratio = ratio };
		}
	}

	/// <summary>
	/// The player's Shirk went out. Only now is the swap open to be settled: a choice the game never
	/// carried out must not count against the margin.
	/// </summary>
	public static void ShirkLanded()
	{
		lock (_gate)
		{
			if (_planned != null)
			{
				_pending = _planned;
				_planned = null;
			}
		}
	}

	/// <summary>
	/// The player's Provoke reached <paramref name="target"/>. On the enemy handed over, before the co-tank took his
	/// tankbuster, it is the player's own choice, not an enemy the swap failed to move (A1616). On any other the swap goes on:
	/// forgotten there, the boss never came back by itself (A1672).
	/// </summary>
	public static void ProvokeLanded(ulong target)
	{
		lock (_gate)
		{
			if (!_holderTookBuster && _swappedAway?.Source == target)
			{
				_swappedAway = null;
			}
		}
	}

	/// <summary>Writes why a danger has no receiver, once per tankbuster.</summary>
	public static void TraceHeld(string why)
	{
		lock (_gate)
		{
			if (_last == null || _heldWritten == _last.At)
			{
				return;
			}

			_heldWritten = _last.At;
			DefenseTrace.Line($"tank swap held: {Danger}; {why}");
		}
	}

	/// <summary>Recomputes the danger and the receiver. Called once per framework cycle.</summary>
	public static unsafe void Update()
	{
		lock (_gate)
		{
			Target = null;
			Danger = string.Empty;
			Detail = string.Empty;
			PlayerInDanger = false;
			ReclaimSource = null;
			HolderVulnerable = false;
			TakeOverSourceId = 0;
			TakeOverReason = string.Empty;

			if (!DataCenter.InCombat)
			{
				_last = null;
				_planned = null;
				_pending = null;
				_swappedAway = null;
				_hardestShare.Clear();
				_leastShare.Clear();
				_laidOnPlayer.Clear();
				_hardestOnOther.Clear();
				_failedRatio = 1f;
				_lastActionBySource.Clear();
				_shirkFrom = 0;
				_takeOverNow = _takeOverPlanned = _takeOverOpen = null;
				_takeOverIgnored.Clear();
				_takeOverHeldWritten = string.Empty;
				return;
			}

			var player = Player.Object;
			if (player == null)
			{
				return;
			}

			// Raised, he carries Weakness and the co-tank stands: the swap ended with his death (A1616).
			if (player.IsDead)
			{
				_planned = _pending = _swappedAway = null;
				return;
			}

			SettleSwapHeld(player);

			// The same reading as below, needed before it for the take-over: nothing goes to a player in danger.
			if (_last != null && Svc.Objects.SearchById(_last.Source) is IBattleChara lastSource && !lastSource.IsDead
				&& lastSource.IsTargetable && !player.HasStatus(false, StatusHelper.NoNeedHealingStatus) && !player.HasStatus(false, StatusID.WalkingDead))
			{
				PlayerInDanger = DangerOf(player).Length > 0;
			}

			if (DataCenter.Role == JobRole.Tank)
			{
				UpdateTakeOver(player);
			}

			if (_last == null)
			{
				return;
			}

			// The enemy's own target shows a moved swap at once; the auto-attack check is the fallback.
			if (_pending is { } open && Svc.Objects.SearchById(open.Source) is IBattleChara swung
				&& swung.TargetObjectId == open.Receiver)
			{
				_pending = null;
				Moved(open);
			}

			if (Svc.Objects.SearchById(_last.Source) is not IBattleChara source || source.IsDead || !source.IsTargetable)
			{
				return;
			}

			// Nothing to save while the player cannot die.
			if (player.HasStatus(false, StatusHelper.NoNeedHealingStatus) || player.HasStatus(false, StatusID.WalkingDead))
			{
				return;
			}

			Danger = DangerOf(player);
			PlayerInDanger = Danger.Length > 0;
			if (!PlayerInDanger)
			{
				UpdateReclaim(player);

				// Out of danger by his health, and still a repeat no health would meet: reason to hand the enemy over, none to
				// leave it with a co-tank who dies (concept 09, "Eine Linie, die Heilung erreicht", A1615).
				if (source.TargetObjectId != player.GameObjectId || !LethalAtFullHealth(player, source))
				{
					return;
				}

				Danger = $"only an invulnerability or a barrier met {_last.Name}";
			}

			// With the next tankbuster announced healing has until its cast begins, and a vulnerability counts only when it
			// lasts until then (concept 09, "Erst abgeben, wenn die Heilung es nicht mehr richtet", A1616).
			var hitIn = AnnouncedTankbusterIn();
			if (hitIn < float.MaxValue && !TankbusterLeavesPlayerVulnerableIn(hitIn) && !TimeToTakeOver(_last.ActionId, hitIn))
			{
				Detail = $"healing can still lift you, the next tankbuster is announced in {hitIn:F0} s";
				return;
			}

			var transfer = DefensiveValues.EnmityTransferOf((uint)ActionID.ShirkPvE);
			if (transfer <= 0f)
			{
				Detail = "Shirk's effect text states no enmity share";
				return;
			}

			var hate = &UIState.Instance()->Hate;
			if (hate->HateTargetId != source.EntityId)
			{
				Detail = $"your target is not {source.Name.TextValue}, so the party's enmity on it cannot be read";
				return;
			}

			float mine = 0f;
			Dictionary<uint, float> enmity = [];
			for (var i = 0; i < hate->HateArrayLength; i++)
			{
				var info = hate->HateInfo[i];
				if (info.EntityId == 0)
				{
					continue;
				}

				enmity[info.EntityId] = info.Enmity;
				if (info.EntityId == player.EntityId)
				{
					mine = info.Enmity;
				}
			}

			if (mine <= 0f)
			{
				Detail = "your own enmity on the enemy is not in the list";
				return;
			}

			IBattleChara? best = null;
			var bestLoad = int.MaxValue;
			var bestHealth = 0f;
			var bestRatio = 0f;
			var bestEnmity = 0f;
			var anyTank = false;
			var why = string.Empty;

			foreach (var member in DataCenter.PartyMembers)
			{
				if (member == null || member.GameObjectId == player.GameObjectId || !member.IsJobCategory(JobRole.Tank))
				{
					continue;
				}

				anyTank = true;
				if (member.IsDead || !member.IsTargetable)
				{
					why = $"{member.Name.TextValue} is dead or cannot be targeted";
					continue;
				}

				if (member.CarriesTankbusterVulnerability())
				{
					why = $"{member.Name.TextValue} carries a vulnerability too";
					continue;
				}

				// The other tank may be the one in danger - he may even
				// have shirked to you for it. Handing him the enemy back would trade one death for another.
				if (member.CurrentHp + member.GetObjectShield() <= ExpectedShare(member, source) * Math.Max(1u, member.MaxHp))
				{
					why = $"{member.Name.TextValue} would not survive a repeat either";
					continue;
				}

				var theirs = enmity.TryGetValue(member.EntityId, out var value) ? value : 0f;
				var top = 0f;
				foreach (var pair in enmity)
				{
					if (pair.Key != player.EntityId && pair.Key != member.EntityId && pair.Value > top)
					{
						top = pair.Value;
					}
				}

				var after = theirs + (transfer * mine);
				var yoursAfter = mine * (1f - transfer);
				var ratio = yoursAfter > 0f ? after / yoursAfter : float.MaxValue;
				if (ratio <= _failedRatio || after < top)
				{
					why = $"{member.Name.TextValue} holds {theirs:F0}% against your {mine:F0}%, too little to keep the enemy after a Shirk";
					continue;
				}

				var load = 0;
				foreach (var hostile in DataCenter.AllHostileTargets)
				{
					if (hostile != null && hostile.TargetObjectId == member.GameObjectId)
					{
						load++;
					}
				}

				var health = member.GetHealthRatio();
				if (best == null || load < bestLoad || (load == bestLoad && health > bestHealth))
				{
					best = member;
					bestLoad = load;
					bestHealth = health;
					bestRatio = ratio;
					bestEnmity = theirs;
				}
			}

			if (best == null)
			{
				Detail = anyTank ? why : "no other tank in the party";
				return;
			}

			Target = best;
			_targetId = best.GameObjectId;
			Ratio = bestRatio;
			Detail = $"{best.Name.TextValue} holds {bestEnmity:F0}% against your {mine:F0}%, attacked by {bestLoad}, {bestHealth:P0} HP";
		}
	}

	/// <summary>The after-transfer ratio of the current <see cref="Target"/>.</summary>
	public static float Ratio { get; private set; }

	// The enemy a swap moved is back on the player before the co-tank took its tankbuster, and he did not hand it back: the
	// margin was too small, the next swap needs more. While it casts, its target is the cast's, not its enmity's. A co-tank
	// who died ends the swap; the rule for an enemy on a non-tank takes over (concept 09, "Tankwechsel nach einem
	// Tankbuster", A1616).
	private static void SettleSwapHeld(IBattleChara player)
	{
		if (_swappedAway is not { } away)
		{
			return;
		}

		if (Svc.Objects.SearchById(away.Receiver) is IBattleChara { IsDead: true })
		{
			_swappedAway = null;
			return;
		}

		if (_holderTookBuster || _shirkFrom == away.Receiver || Svc.Objects.SearchById(away.Source) is not IBattleChara source
			|| source.IsDead || source.IsCasting || source.TargetObjectId != player.GameObjectId)
		{
			return;
		}

		_swappedAway = null;
		_failedRatio = Math.Max(_failedRatio, away.Ratio);
		DefenseTrace.Line($"tank swap undone: {source.Name.TextValue} came back to you before its next tankbuster; the next one"
			+ $" needs more than {_failedRatio:F2} of your enmity after the transfer");
	}

	/// <summary>
	/// Decides whether the enemy handed to the co-tank may be taken back: after he took its tankbuster and the series
	/// is over, and not while an invulnerability covers him. Sets ReclaimSource and HolderVulnerable; forgets the swap
	/// when the enemy is gone or back.
	/// </summary>
	private static void UpdateReclaim(IBattleChara player)
	{
		if (_swappedAway is not { } away)
		{
			return;
		}

		if (Svc.Objects.SearchById(away.Source) is not IBattleChara source || source.IsDead || !source.IsTargetable)
		{
			_swappedAway = null;
			return;
		}

		if (source.TargetObjectId == player.GameObjectId)
		{
			if (!source.IsCasting)
			{
				_swappedAway = null;
			}

			return;
		}

		if (!_holderTookBuster)
		{
			TraceReclaimHeld($"{away.ReceiverName} has not taken a tankbuster from {source.Name.TextValue} yet");
			return;
		}

		var holder = Svc.Objects.SearchById(source.TargetObjectId) as IBattleChara;

		// His invulnerability takes the next hit; taken back, it would run out unused.
		if (holder != null && holder.ImperviousThrough(DataCenter.DefaultGCDTotal))
		{
			TraceReclaimHeld($"{holder.Name.TextValue} is impervious");
			return;
		}

		// The rest of a series goes to whoever the enemy attacks at each hit.
		if (DateTime.UtcNow < _holderSeriesEnds)
		{
			TraceReclaimHeld($"the series on {away.ReceiverName} is not over");
			return;
		}

		ReclaimSource = source;
		_reclaimId = source.GameObjectId;
		var announced = AnnouncedTankbusterIn();
		HolderVulnerable = !player.CarriesTankbusterVulnerability() && holder != null
			&& holder.TankbusterVulnerabilityRemaining() > (announced == float.MaxValue ? 0f : announced);
	}

	/// <summary>
	/// The other side of a swap (concept 09, "Tankwechsel nach einem Tankbuster"):
	/// an enemy attacking another tank of the party is to be taken from him when he shirked to the player (D), or when
	/// BossModReborn announces the next tankbuster and he would take it still vulnerable or not survive it by his
	/// health trend (B). Only before the hit's target is fixed: a cast at him or a marker on him can no longer be
	/// turned away, so B holds then - his own request does not.
	/// </summary>
	private static void UpdateTakeOver(IBattleChara player)
	{
		_takeOverNow = null;

		// A request lasts while an enemy still attacks him; once it moved - to the player or anyone - it is done.
		if (_shirkFrom != 0 && (Svc.Objects.SearchById(_shirkFrom) is not IBattleChara shirker || shirker.IsDead
			|| !AnyAttacking(shirker)))
		{
			_shirkFrom = 0;
		}

		// A take-over carried out: open once the enemy attacks the player, gone with the enemy.
		if (_takeOverPlanned is { } planned)
		{
			if (Svc.Objects.SearchById(planned.Source) is not IBattleChara taken || taken.IsDead)
			{
				_takeOverPlanned = null;
			}
			else if (taken.TargetObjectId == player.GameObjectId)
			{
				_takeOverOpen = planned;
				_takeOverPlanned = null;
				DefenseTrace.Line($"took {planned.SourceName} over from {planned.HolderName} ({planned.Reason})");
			}
		}

		// Back on the holder before its next tankbuster - his stance outweighed the provoke, or he took it back: no
		// reading about its target, so it is not counted against the enemy; a danger left opens a new take-over.
		if (_takeOverOpen is { } open)
		{
			if (Svc.Objects.SearchById(open.Source) is not IBattleChara kept || kept.IsDead)
			{
				_takeOverOpen = null;
			}
			else if (kept.TargetObjectId == open.Holder)
			{
				_takeOverOpen = null;
				DefenseTrace.Line($"take-over undone: {open.SourceName} went back to {open.HolderName} before its next tankbuster");
			}
		}

		var hitIn = AnnouncedTankbusterIn();

		var anyHeld = false;
		foreach (var member in DataCenter.PartyMembers)
		{
			if (member == null || member.GameObjectId == player.GameObjectId || member.IsDead || !member.IsJobCategory(JobRole.Tank))
			{
				continue;
			}

			var source = AttackerOf(member, player, out var several);
			if (source == null && !several)
			{
				continue;
			}

			var asked = member.GameObjectId == _shirkFrom;
			var reason = asked ? $"{member.Name.TextValue} shirked to you" : DangerAt(member, source, hitIn);
			if (reason.Length == 0)
			{
				continue;
			}

			var held = TakeOverHeld(member, source, player, asked, hitIn, several);
			if (held.Length > 0)
			{
				anyHeld = true;
				// Once per holder and reason: the danger line carries times that change every frame.
				var key = $"{member.GameObjectId}:{held}";
				if (_takeOverHeldWritten != key)
				{
					_takeOverHeldWritten = key;
					DefenseTrace.Line($"take-over from {member.Name.TextValue} held: {reason}; {held}");
				}

				continue;
			}

			_takeOverNow = new TakeOver
			{
				Source = source!.GameObjectId,
				SourceName = source.Name.TextValue,
				Holder = member.GameObjectId,
				HolderName = member.Name.TextValue,
				Reason = reason,
				ByGesture = asked,
			};
			TakeOverSourceId = source.GameObjectId;
			TakeOverReason = reason;
			_takeOverHeldWritten = string.Empty;
			return;
		}

		// Nothing held this cycle: the next hold is written again.
		if (!anyHeld)
		{
			_takeOverHeldWritten = string.Empty;
		}
	}

	// Seconds until the tankbuster BossModReborn announces next; float.MaxValue without one.
	private static float AnnouncedTankbusterIn()
	{
		return Service.Config.UseBmrTimeline && DataCenter.BMRNextTankbusterIn is > 0f and < float.MaxValue
			? DataCenter.BMRNextTankbusterIn
			: float.MaxValue;
	}

	// The enemy attacking the holder: the player's own target when it is one of them, otherwise the only one. Several
	// without the player's target among them leave it open - BossModReborn names no caster for its announcement.
	private static IBattleChara? AttackerOf(IBattleChara holder, IBattleChara player, out bool several)
	{
		several = false;
		IBattleChara? only = null;
		var count = 0;
		foreach (var hostile in DataCenter.AllHostileTargets)
		{
			if (hostile == null || hostile.IsDead || hostile.TargetObjectId != holder.GameObjectId)
			{
				continue;
			}

			if (hostile.GameObjectId == player.TargetObjectId)
			{
				return hostile;
			}

			only = hostile;
			count++;
		}

		several = count > 1;
		return count == 1 ? only : null;
	}

	/// <summary>True when a living enemy of the hostile list currently targets this character.</summary>
	internal static bool AnyAttacking(IBattleChara holder)
	{
		foreach (var hostile in DataCenter.AllHostileTargets)
		{
			if (hostile != null && !hostile.IsDead && hostile.TargetObjectId == holder.GameObjectId)
			{
				return true;
			}
		}

		return false;
	}

	// The hardest tankbuster measured of this enemy, on this target: BossModReborn announces a time, not an action (concept 09,
	// "Womit B rechnet", A1367). The one it last hit with counts beside those kept under its name and area.
	private static float HardestExpectedOn(IBattleChara target, IBattleChara source, out uint action)
	{
		action = 0;
		var hardest = 0f;
		if (_lastActionBySource.TryGetValue(source.GameObjectId, out var last))
		{
			hardest = ShareToMeet(last, target, source);
			action = last;
		}

		foreach (var known in LearnedSources.TankbustersOf(source))
		{
			var share = ShareToMeet(known, target, source);
			if (share > hardest)
			{
				hardest = share;
				action = known;
			}
		}

		return hardest;
	}

	// What one action is expected to take of him: as it arrived on him this fight, his mitigation in it, which he mostly
	// presses during the cast; before that the table's figure. One his whole health does not meet tells nothing about his
	// health: the line at which RSR takes a tank for dying then (A1616). Zero for an action not measured.
	private static float ShareToMeet(uint action, IBattleChara target, IBattleChara? source)
	{
		if (!(target.GameObjectId == Player.Object?.GameObjectId
				? _hardestShare.TryGetValue(action, out var measured)
				: _hardestOnOther.TryGetValue((target.GameObjectId, action), out measured))
			|| measured <= 0f)
		{
			measured = TankbusterTable.PredictedShare(action, target, source);
		}

		return measured < 1f ? measured : Service.Config.HealthForDyingTanks;
	}

	// Two GCDs before the cast of the tankbuster reckoned with: earlier the healing can still lift him over the line, and
	// from the start of the cast its target is fixed. Without a cast time its start is unknown, and it is time at once.
	private static bool TimeToTakeOver(uint action, float hitIn)
	{
		return !Svc.Data.GetExcelSheet<Lumina.Excel.Sheets.Action>().TryGetRow(action, out var row) || row.Cast100ms == 0
			|| hitIn <= row.CastSeconds() + (2 * DataCenter.DefaultGCDTotal);
	}

	// Why the holder is in danger at the announced tankbuster, or empty. Vulnerable when it lands; or, for the
	// hardest tankbuster known of this enemy, his health at that moment by its measured trend (GetHealthRatioIn) with
	// his shield not above what the table expects it to take from him. A vulnerability with nothing announced is
	// returned too, so the trace can say why nothing happens.
	private static string DangerAt(IBattleChara holder, IBattleChara? source, float hitIn)
	{
		var vulnerable = holder.TankbusterVulnerabilityRemaining();
		if (hitIn == float.MaxValue)
		{
			return vulnerable > 0f ? $"{holder.Name.TextValue} is vulnerable" : string.Empty;
		}

		if (vulnerable > hitIn)
		{
			return $"{holder.Name.TextValue} would take the tankbuster announced in {hitIn:F1} s still vulnerable";
		}

		if (source != null && HardestExpectedOn(holder, source, out var action) is > 0f and var share)
		{
			var maxHp = Math.Max(1u, holder.MaxHp);
			var standing = (holder.GetHealthRatioIn(hitIn) * maxHp) + holder.GetObjectShield();
			if (standing <= share * maxHp)
			{
				return $"{holder.Name.TextValue} would not survive #{action} ({share:P0} of max HP) in {hitIn:F1} s"
					+ $" at {standing / maxHp:P0}";
			}
		}

		return string.Empty;
	}

	// Why the take-over does not go, or empty.
	private static string TakeOverHeld(IBattleChara holder, IBattleChara? source, IBattleChara player, bool asked, float hitIn, bool several)
	{
		if (source == null)
		{
			return several ? $"several enemies attack {holder.Name.TextValue}, and BossModReborn names no caster" : "no enemy attacks him";
		}

		if (asked ? !holder.CanBeHealed() : holder.ImperviousThrough(hitIn))
		{
			return $"{holder.Name.TextValue} is impervious through it";
		}

		// Both in danger: neither hands over, neither provokes - as on the player's side.
		if (PlayerInDanger)
		{
			return "you are in danger yourself";
		}

		if (asked ? player.CarriesTankbusterVulnerability() : player.TankbusterVulnerabilityRemaining() > hitIn)
		{
			return "you are vulnerable yourself";
		}

		if (asked)
		{
			return string.Empty;
		}

		if (hitIn == float.MaxValue)
		{
			return "no next tankbuster announced";
		}

		if (holder.TankbusterVulnerabilityRemaining() <= hitIn && HardestExpectedOn(holder, source, out var expected) > 0f
			&& !TimeToTakeOver(expected, hitIn))
		{
			return "healing can still lift him before its cast begins";
		}

		if (HardestExpectedOn(player, source, out _) is > 0f and var share)
		{
			var maxHp = Math.Max(1u, player.MaxHp);
			if ((player.GetHealthRatioIn(hitIn) * maxHp) + player.GetObjectShield() <= share * maxHp)
			{
				return "you would not survive it yourself";
			}
		}

		if (DataCenter.BMRNextDamageType == PredictedDamageType.Tankbuster && DataCenter.BMRNextDamageIn is > 0f and < float.MaxValue
			&& DataCenter.BMRNextDamageHitsPlayer)
		{
			return "the announced tankbuster hits you anyway";
		}

		// Any cast aimed at him, from its start: its target is fixed until it resolves. The tankbuster recognition
		// (DataCenter.IsHostileCastingTank) answers only in the last GCD before the hit, too late to hold here - a
		// provoke during the cast would change nothing about it and its hit would count against the enemy below.
		if (source.IsCasting && source.CastTargetObjectId == holder.GameObjectId)
		{
			return $"{source.Name.TextValue} is already casting at him, and that cast's target is fixed";
		}

		if (DataCenter.IsTankbusterVfxOn(holder.GameObjectId))
		{
			return $"a tankbuster marker on {holder.Name.TextValue} fixes its target";
		}

		if (_takeOverIgnored.Contains(source.GameObjectId))
		{
			return $"{source.Name.TextValue}'s tankbuster still hit him after the last take-over";
		}

		return string.Empty;
	}

	/// <summary>
	/// Returns the hardest share of maximum HP (0..1 and above) the last tankbuster's action took from the player this
	/// fight, else that of the last hit. Needs a recorded tankbuster.
	/// </summary>
	private static float HardestShare()
	{
		var last = _last!;
		return _hardestShare.TryGetValue(last.ActionId, out var share) ? share : last.Share;
	}

	/// <summary>
	/// The whole of a tankbuster recorded on the player, <paramref name="share"/> of his maximum HP, once it is known what his
	/// barrier took of it: a repeat may find no barrier (A1281).
	/// </summary>
	internal static void RaiseHardestShare(uint actionId, float share)
	{
		lock (_gate)
		{
			if (_hardestShare.TryGetValue(actionId, out var hardest) && share > hardest)
			{
				_hardestShare[actionId] = share;
			}
		}
	}

	/// <summary>
	/// What a repeat of the last tankbuster is expected to take from <paramref name="target"/>: the higher
	/// of the hardest share measured on the player this fight and the learned table's prediction for this
	/// target under the mitigation standing now (<see cref="TankbusterTable"/>, carried across sessions
	/// and learned from every player hit). Only a share below his whole health counts, one healing can lift him over; where
	/// one reaches it, the line at which RSR takes a tank for dying is the least (concept 09, "Eine Linie, die Heilung
	/// erreicht", A1615).
	/// </summary>
	private static float ExpectedShare(IBattleChara target, IBattleChara? source)
	{
		if (_hardestOnOther.ContainsKey((target.GameObjectId, _last!.ActionId)))
		{
			return ShareToMeet(_last.ActionId, target, source);
		}

		var measured = HardestShare();
		var predicted = TankbusterTable.PredictedShare(_last.ActionId, target, source);
		return measured < 1f && predicted < 1f
			? Math.Max(measured, predicted)
			: Math.Max(Service.Config.HealthForDyingTanks, measured < 1f ? measured : predicted < 1f ? predicted : 0f);
	}

	// A repeat takes his whole health whatever he stands at: nothing but an invulnerability or a barrier carried the last one.
	private static bool LethalAtFullHealth(IBattleChara player, IBattleChara source)
	{
		var measured = HardestShare();
		return measured >= 1f || (measured <= 0f && TankbusterTable.PredictedShare(_last!.ActionId, player, source) >= 1f);
	}

	/// <summary>
	/// Returns why the player is in danger after a tankbuster - a vulnerability it left is still on him, or a repeat
	/// would kill him at his present HP and barrier - or an empty text when he is not. Needs a recorded tankbuster.
	/// </summary>
	private static string DangerOf(IBattleChara player)
	{
		var last = _last!;

		foreach (var status in _laidOnPlayer)
		{
			if (player.HasStatus(false, (StatusID)status))
			{
				return $"a tankbuster left you with {Describe([status])}";
			}
		}

		var hardest = ExpectedShare(player, Svc.Objects.SearchById(last.Source) as IBattleChara);
		var maxHp = Math.Max(1u, player.MaxHp);
		var standing = player.CurrentHp + player.GetObjectShield();
		if (standing <= hardest * maxHp)
		{
			return $"a repeat of {last.Name} ({hardest:P0} of max HP) would kill you at {(float)standing / maxHp:P0}";
		}

		return string.Empty;
	}

	/// <summary>
	/// Lists statuses for the trace as "name #id", separated by commas; only the id when the sheet has no row.
	/// </summary>
	private static string Describe(List<uint> statuses)
	{
		var sheet = Service.GetSheet<Lumina.Excel.Sheets.Status>();
		var names = new List<string>(statuses.Count);
		foreach (var id in statuses)
		{
			names.Add(sheet.TryGetRow(id, out var row) ? $"{row.Name.ToString()} #{id}" : $"#{id}");
		}

		return string.Join(", ", names);
	}
}
