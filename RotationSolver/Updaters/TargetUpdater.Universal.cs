using ECommons.DalamudServices;
using ECommons.ExcelServices;
using ECommons.GameFunctions;
using ECommons.GameHelpers;
using ECommons.Logging;
namespace RotationSolver.Updaters;

internal static partial class TargetUpdater
{
	// What barriers took of the hits applied since the last frame (concept 13, "Der geschluckte Teil eines Treffers",
	// A1281), after the damage on its way was read.
	/// <summary>
	/// Updates, once the damage on its way was read, what barriers took of the hits applied since the last frame. Also
	/// lets the damage-over-time planner watch the arrival of its effects, rates the listed casts that took nothing and
	/// that nothing followed, and closes the area hit series that have ended.
	/// </summary>
	private static void UpdateAbsorbedDamage()
	{
		AbsorbedDamage.Update();
		DotPlanner.WatchArrival();
		Watcher.RateHarmlessLandings();
		Watcher.CloseEndedAreaSeries();
	}

	/// <summary>
	/// The seconds a status has to last so that the player's cleanse still takes it: past the next GCD and the second its
	/// effect needs, and for a job without a cleanse of its own as long as Recuperation runs. Without its stated duration none
	/// lasts long enough.
	/// </summary>
	private static float CleansableFrom()
	{
		var next = 1 + DataCenter.DefaultGCDRemain;
		if (DataCenter.JobCleanses)
		{
			return next;
		}

		return Rotations.Duties.DutyRotation.TryRecuperationSeconds(out var seconds) ? Math.Max(next, seconds) : float.PositiveInfinity;
	}

	/// <summary>
	/// Puts the corpses into the order of the party list the player sees, from its top or its bottom. Whoever is not in it
	/// (the alliance, players outside the party) follows in the order given; without a list everybody does (concept 11,
	/// "Die Reihenfolge ist die der angezeigten Gruppenliste").
	/// </summary>
	private static void SortByPartyList(List<IBattleChara> corpses, bool fromBottom)
	{
		// Stable and in place: a handful of corpses at most.
		for (var i = 1; i < corpses.Count; i++)
		{
			var corpse = corpses[i];
			var place = Place(corpse);
			var j = i - 1;
			for (; j >= 0 && Place(corpses[j]) > place; j--)
			{
				corpses[j + 1] = corpses[j];
			}

			corpses[j + 1] = corpse;
		}

		int Place(IBattleChara corpse) => PartyListPlace(corpse) is { } shown ? fromBottom ? -shown : shown : int.MaxValue;
	}

	/// <summary>
	/// The place of a member in the party list as the player sees it, 0 at the top; null for whoever is not in it. The
	/// client keeps the player himself first in its own array, so the place is the entry's index, not its position there.
	/// </summary>
	private static unsafe int? PartyListPlace(IBattleChara member)
	{
		var hud = FFXIVClientStructs.FFXIV.Client.UI.Agent.AgentHUD.Instance();
		if (hud == null)
		{
			return null;
		}

		for (var i = 0; i < hud->PartyMemberCount && i < hud->PartyMembers.Length; i++)
		{
			ref var entry = ref hud->PartyMembers[i];
			if (entry.EntityId == member.EntityId)
			{
				return entry.Index;
			}
		}

		return null;
	}

	// A corpse another player is already raising goes last: while one nobody cares for lies there, the own raise is that one's,
	// and both stand up (concept 11, "Zeitlicher Ablauf: Wirken, Landen, Annehmen", A1630). Not the tank without whom nobody of
	// the party holds the enemy: he comes first, and up to seven seconds sooner than by the other's cast.
	private static void DropCaredFor(List<IBattleChara> corpses)
	{
		var uncared = false;
		foreach (var corpse in corpses)
		{
			uncared |= !DataCenter.RaisedByOthers.ContainsKey(corpse.GameObjectId);
		}

		if (!uncared)
		{
			return;
		}

		_ = NoTankHoldsForTheParty(corpses, out var tank);
		for (var i = corpses.Count - 1; i >= 0; i--)
		{
			if (!ReferenceEquals(corpses[i], tank) && DataCenter.RaisedByOthers.ContainsKey(corpses[i].GameObjectId))
			{
				corpses.RemoveAt(i);
			}
		}
	}

	// Per enemy the provoke waits for: the member it turned to, and since when (A500). Per enemy since every action chooses
	// among all of them (A612); one shared record would restart with each enemy read and never see a strike.
	private static readonly Dictionary<ulong, (ulong Member, DateTime Since)> _provokeTurns = [];

	/// <summary>
	/// Whether the provoke on <paramref name="enemy"/> must go now, whatever its delay says: the enemy attacks a tank (the
	/// provoke takes it from a co-tank, where waiting risks him) or nobody, or it can strike the member it turned to from
	/// where it stands, casts at him, or has struck him since it turned.
	/// </summary>
	private static bool ProvokeCannotWait(IBattleChara enemy)
	{
		if (Svc.Objects.SearchById(enemy.TargetObjectId) is not IBattleChara member || member.IsJobCategory(JobRole.Tank))
		{
			return true;
		}

		if (!_provokeTurns.TryGetValue(enemy.GameObjectId, out var turn) || turn.Member != member.GameObjectId)
		{
			turn = (member.GameObjectId, DateTime.UtcNow);
			_provokeTurns[enemy.GameObjectId] = turn;
		}

		return DataCenter.CanStrike(enemy, member) || DataCenter.LastStrikeByEnemy.TryGetValue(enemy.GameObjectId, out var strike)
			&& strike.Target == member.GameObjectId && strike.At >= turn.Since;
	}

	// Keeps the turn of each enemy that still qualifies for a provoke and drops the others, so an enemy that qualifies
	// again later starts a new turn.
	private static void ForgetProvokeTurns()
	{
		if (_provokeTurns.Count == 0)
		{
			return;
		}

		List<ulong>? gone = null;
		foreach (var id in _provokeTurns.Keys)
		{
			var stillQualifies = false;
			foreach (var enemy in _provokeQualified)
			{
				if (enemy.GameObjectId == id)
				{
					stillQualifies = true;
					break;
				}
			}

			if (!stillQualifies)
			{
				(gone ??= []).Add(id);
			}
		}

		if (gone != null)
		{
			foreach (var id in gone)
			{
				_ = _provokeTurns.Remove(id);
			}
		}
	}

	// Concept 11, "Vorgabe des Auftraggebers (25.09.2026)" (A1278): a tank of the own party lies and none stands to hold the
	// enemy, so he is raised ahead of a healer. One already raised, who has only to accept, stands. Dead tanks of other
	// alliance groups say nothing here: a tank of some group holds the enemy, and the list does not name their group.
	private static bool NoTankHoldsForTheParty(List<IBattleChara> dead, out IBattleChara? own)
	{
		own = null;
		var party = DataCenter.PartyMembers;
		for (var i = 0; i < party.Count; i++)
		{
			var member = party[i];
			if (member != null && member.IsJobCategory(JobRole.Tank)
				&& (!member.IsDead || member.HasStatus(false, StatusHelper.RaiseStatus)))
			{
				return false;
			}
		}

		foreach (var corpse in dead)
		{
			if (corpse.IsJobCategory(JobRole.Tank) && corpse.IsParty())
			{
				own = corpse;
				return true;
			}
		}

		return false;
	}

	// The qualifying enemies that may be acted on now: all of them once the delay has run, otherwise those that cannot wait.
	private static void FillReady(List<IBattleChara> ready, List<IBattleChara> qualified, bool delayRunOut,
		Func<IBattleChara, bool> cannotWait)
	{
		ready.Clear();
		foreach (var enemy in qualified)
		{
			if (delayRunOut || cannotWait(enemy))
			{
				ready.Add(enemy);
			}
		}
	}

	// Of several casts an interrupt could take, the one BossModReborn's module names goes first; the others keep their order.
	private static void NamedInterruptsFirst(List<IBattleChara> casters)
	{
		var named = 0;
		for (var i = 0; i < casters.Count; i++)
		{
			var caster = casters[i];
			if (BossModOrder.ShouldBeInterrupted(caster))
			{
				casters.RemoveAt(i);
				casters.Insert(named++, caster);
			}
		}
	}
}
