using ECommons.DalamudServices;
using ECommons.Hooks.ActionEffectTypes;

namespace RotationSolver.Engine.Helpers;

/// <summary>
/// Observes when the group's raid buffs come, from other members' actions: one that raises the damage dealt on more
/// than two members, or the damage an enemy takes. It comes back after the sheet's recast, a GCD after the measured gap
/// between two uses. Own burst buffs, tinctures and the downtime forecast read it.
/// </summary>
internal static partial class GroupBurstWatch
{
	/// <summary>
	/// One raid buff use of another member in this fight: caster, status, action, the combat second it was used, its
	/// recast in seconds and whether it lies on an enemy.
	/// </summary>
	private sealed class Use
	{
		internal ulong Caster;
		internal uint Status;
		internal uint Action;
		internal float UsedAt;
		internal float Recast;
		internal bool OnEnemy;
	}

	private static readonly List<Use> _uses = [];

	// The scan of one target's effect entries, without a closure per call: Observe runs on the game's thread only.
	private static bool _onMember;
	private static uint _found;
	/// <summary>
	/// Reads one effect entry of a target and keeps, in _found, the first status it applies that raises the damage
	/// dealt when the target is a party member, or the damage taken when it is an enemy. _onMember tells which and is
	/// set, with _found cleared, before each target. A static callback, so no closure is created per action.
	/// </summary>
	private static readonly Action<EffectEntry> FindRaidStatus = static entry =>
	{
		if (_found == 0 && entry.type == ActionEffectType.ApplyStatusEffectTarget && entry.value != 0
			&& (_onMember ? StatusHelper.RaisesDamageDealt((StatusID)entry.value) : StatusHelper.RaisesDamageTaken((StatusID)entry.value)))
		{
			_found = entry.value;
		}
	};
	private static float _lastPullSeen = float.NaN;
	private static float _combatSeen = float.MaxValue;

	/// <summary>
	/// Returns the seconds until the earliest raid buff of the group observed in this fight comes back, 0 while one is
	/// up to a GCD overdue; NaN while none is observed, none has a known recast, or all are more than a GCD overdue.
	/// </summary>
	internal static float NextIn
	{
		get
		{
			Sync();
			var now = DataCenter.CombatTimeRaw;
			var next = float.NaN;
			foreach (var use in _uses)
			{
				// More than a GCD overdue: it did not come (a member died, or held it), and nothing should wait for it - as
				// BurstClock.SecondsToNext.
				var due = use.UsedAt + use.Recast - now;
				if (use.Recast > 0f && due >= -DataCenter.DefaultGCDTotal)
				{
					next = float.IsNaN(next) ? Math.Max(0f, due) : Math.Min(next, Math.Max(0f, due));
				}
			}

			return next;
		}
	}

	/// <summary>
	/// Concept 12 (A974): whether another member has set a raid buff in this fight - the two-minute grid a buff of one's own can
	/// fall on. Without one there is no grid, and a buff fired on cooldown falls beside every burst phase.
	/// </summary>
	internal static bool AnySeen
	{
		get
		{
			Sync();
			return _uses.Count > 0;
		}
	}

	/// <summary>
	/// Concept 03, K6 (A1078): whether a raid buff another member was seen to set in this fight lies now on
	/// <paramref name="player"/>, or - for one that raises the damage an enemy takes - on <paramref name="target"/>. Only
	/// statuses seen as raid buffs count; the bard's songs, a five-second aura renewed on the members, were never among them
	/// (A977). The first use of a buff counts already: it is observed from the effect that lays its status.
	/// </summary>
	internal static bool ActiveOn(IBattleChara? player, IBattleChara? target)
	{
		Sync();
		foreach (var use in _uses)
		{
			var holder = use.OnEnemy ? target : player;
			if (holder != null && holder.HasStatus(false, (StatusID)use.Status))
			{
				return true;
			}
		}

		return false;
	}

	/// <summary>Every action effect: a raid buff of another member of the party, in combat.</summary>
	internal static void Observe(ActionEffectSet set, ulong playerId)
	{
		if (!DataCenter.InCombat || set.Action is not { } action || set.Source is not IBattleChara source
			|| source.GameObjectId == playerId || !IsMember(source.GameObjectId))
		{
			return;
		}

		if (!LaysRaidBuff(set, source.GameObjectId, out var status, out var members, out var onEnemy))
		{
			return;
		}

		Sync();
		var now = DataCenter.CombatTimeRaw;
		var recast = action.Recast100ms / 10f;
		// A use is the caster's action where the sheet gives its recast; an action that is itself a GCD (the four Technical
		// Finishes) is the caster's status, so its uses meet across the finishes for the measured gap.
		var byAction = recast > DataCenter.DefaultGCDTotal;
		Use? known = null;
		foreach (var use in _uses)
		{
			if (use.Caster == source.GameObjectId && (byAction ? use.Action == action.RowId : use.Status == status))
			{
				known = use;
			}
		}

		if (known == null)
		{
			known = new Use { Caster = source.GameObjectId, Status = status, Action = action.RowId, UsedAt = float.NaN };
			_uses.Add(known);
		}

		// The action's own recast where it is more than a GCD; else the measured gap since the last use.
		var measured = !float.IsNaN(known.UsedAt) ? now - known.UsedAt : 0f;
		known.Recast = byAction ? recast : measured;
		known.UsedAt = now;
		known.Action = action.RowId;
		known.Status = status;
		known.OnEnemy = onEnemy;

		var next = NextIn;
		var job = source.ClassJob.Value.Abbreviation.ToString();
		DefenseTrace.Line($"group burst: {(job.Length > 0 ? job : "NPC")} used {action.Name.ToString()}, status #{status} "
			+ (onEnemy ? "on the enemy" : $"on {members} members")
			+ $", recast {(known.Recast > 0f ? $"{known.Recast:F0} s" : "unknown")} - next group buff in "
			+ (float.IsNaN(next) ? "unknown" : $"{next:F0} s"));
	}

	// A raid buff in the effect: laid on an enemy, or on more members than the caster and one other - Standard Finish reaches the
	// dancer and the partner, a card one member.
	private static bool LaysRaidBuff(ActionEffectSet set, ulong casterId, out uint status, out int members, out bool onEnemy)
	{
		status = 0;
		members = 0;
		onEnemy = false;
		foreach (var effect in set.TargetEffects)
		{
			_onMember = IsMember(effect.TargetID);
			_found = 0;
			effect.ForEach(FindRaidStatus);
			if (_found != 0)
			{
				// A status laid on another than the caster names the buff, so its own status (Embolden's 1239) does not.
				if (status == 0 || effect.TargetID != casterId)
				{
					status = _found;
				}

				members += _onMember ? 1 : 0;
				onEnemy |= !_onMember;
			}
		}

		if (status == 0 || (!onEnemy && members <= 2))
		{
			return false;
		}

		return true;
	}

	/// <summary>True when the object id belongs to a party member.</summary>
	private static bool IsMember(ulong id)
	{
		foreach (var member in DataCenter.PartyMembers)
		{
			if (member.GameObjectId == id)
			{
				return true;
			}
		}

		return false;
	}

	// A new fight starts the list anew: a lower combat time or another last pull (as BurstClock).
	private static void Sync()
	{
		var now = DataCenter.InCombat ? DataCenter.CombatTimeRaw : 0f;
		if (now < _combatSeen || DataCenter.LastPullSeconds != _lastPullSeen)
		{
			_lastPullSeen = DataCenter.LastPullSeconds;
			_uses.Clear();
		}

		_combatSeen = now;
	}
}
