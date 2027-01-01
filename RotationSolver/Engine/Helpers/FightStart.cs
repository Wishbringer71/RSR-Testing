using Dalamud.Game.ClientState.Objects.SubKinds;

namespace RotationSolver.Engine.Helpers;

/// <summary>
/// When each enemy in sight was first seen fighting (concept 03, "Ein Kampf, der vor dem Laden begann", A1755): the pull is
/// the enemy's, not the player's combat status, which comes on anew for who is raised in the middle of a fight or joins one.
/// </summary>
internal static class FightStart
{
	// Began is zero for an enemy seen idle; Known is false for one that was fighting and hurt when first seen.
	private static readonly Dictionary<ulong, (long Began, bool Known, int Round)> _seen = [];
	private static readonly List<ulong> _gone = [];
	private static long _lastRound;
	private static int _round;

	/// <summary>
	/// Reads the combat flag of every target in sight, once each time the target list is built. After more than a GCD without
	/// a reading everything seen is forgotten: a fight can have ended and begun anew in between.
	/// </summary>
	internal static void Frame(long now)
	{
		if (ReadingsLapsed(now))
		{
			_seen.Clear();
		}

		_lastRound = now;
		_round++;
		var targets = DataCenter.AllTargets;
		var count = 0;
		for (var i = 0; i < targets.Count; i++)
		{
			var target = targets[i];
			if (target is IPlayerCharacter || target.GameObjectId == 0)
			{
				continue;
			}

			count++;
			var first = !_seen.TryGetValue(target.GameObjectId, out var entry);
			if (target.IsDead || !target.InCombat())
			{
				entry = (0, true, _round);
			}
			else if (entry.Began == 0)
			{
				entry = (now, !first || target.CurrentHp >= target.MaxHp, _round);
			}
			else
			{
				entry.Round = _round;
			}

			_seen[target.GameObjectId] = entry;
		}

		if (_seen.Count == count)
		{
			return;
		}

		_gone.Clear();
		foreach (var (id, entry) in _seen)
		{
			if (entry.Round != _round)
			{
				_gone.Add(id);
			}
		}

		for (var i = 0; i < _gone.Count; i++)
		{
			_ = _seen.Remove(_gone[i]);
		}
	}

	/// <summary>Whether more than a GCD has passed since the targets were last read.</summary>
	private static bool ReadingsLapsed(long now) => TimeSpan.FromMilliseconds(now - _lastRound).TotalSeconds > DataCenter.DefaultGCDTotal;

	/// <summary>
	/// The earliest moment an enemy that now fights the party was seen fighting. False while none is in sight or the targets
	/// were not read within the last GCD; training dummies do not count.
	/// </summary>
	/// <param name="began">The tick of that moment.</param>
	/// <param name="known">False when one of them was fighting and hurt when first seen: the fight began sooner.</param>
	internal static bool TryFind(out long began, out bool known)
	{
		began = long.MaxValue;
		known = true;
		if (ReadingsLapsed(Environment.TickCount64))
		{
			return false;
		}

		var targets = DataCenter.AllTargets;
		for (var i = 0; i < targets.Count; i++)
		{
			var target = targets[i];
			if (_seen.TryGetValue(target.GameObjectId, out var entry) && entry.Began != 0
				&& !target.IsDummy() && target.IsEnemy() && FightsParty(target))
			{
				began = Math.Min(began, entry.Began);
				known &= entry.Known;
			}
		}

		return began != long.MaxValue;
	}

	/// <summary>
	/// Whether this fighting enemy fights the party: on the player's enemy list, a member as its target, or in a duty without
	/// strangers, where every enemy in combat does. A target alone is not enough elsewhere: there it is often a stranger.
	/// </summary>
	private static bool FightsParty(IBattleChara enemy)
	{
		if ((DataCenter.IsInDuty && !DataCenter.IsInFieldOperations) || enemy.OwnEnmity() is not null)
		{
			return true;
		}

		var members = DataCenter.PartyMembers;
		for (var i = 0; i < members.Count; i++)
		{
			if (members[i].GameObjectId == enemy.TargetObjectId)
			{
				return true;
			}
		}

		return false;
	}
}
