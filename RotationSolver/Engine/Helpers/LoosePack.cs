using ECommons.GameHelpers;
using RotationSolver.Updaters;

namespace RotationSolver.Engine.Helpers;

/// <summary>
/// Concept 03, "Gegner, die keine Fläche treffen darf" (A1423): the enemies a tank's area around himself fetches back from
/// members who are no tank although it also hits an enemy with spikes, and whether it does. One that two such areas did not
/// turn is no reason for another.
/// </summary>
internal static class LoosePack
{
	private static readonly Dictionary<ulong, (int Areas, bool Spikes)> _areasOn = [];

	// Own damaging actions on each enemy in this fight, auto-attacks left out, and the enemies held on the player by two of
	// them (concept 02, "Ein Gegner, den der Tank erst einmal getroffen hat, geht vor den Einzelzielketten"; A1426).
	private static readonly Dictionary<ulong, int> _hitsOn = [];
	private static readonly HashSet<ulong> _held = [];

	/// <summary>Whether the player is a tank in his stance and not in the critical class, which the hit turned back would fell.</summary>
	internal static bool TankMayRecall(IBattleChara player)
	{
		if (!DataCenter.InCombat)
		{
			Forget();
			return false;
		}

		return DataCenter.Role == JobRole.Tank && !DataCenter.IsPvP && CustomRotation.HasTankStance && !player.IsInCriticalClass();
	}

	private static void Forget()
	{
		_areasOn.Clear();
		_hitsOn.Clear();
		_held.Clear();
	}

	/// <summary>
	/// Concept 02, "Ein Gegner, den der Tank erst einmal getroffen hat, geht vor den Einzelzielketten" (A1426): whether this
	/// enemy is about to leave the tank - it attacks a member who is no tank, or it attacks him and he has hit it at most
	/// once. Measured on 1,644 enemies in 30 logs: after one hit 26 of 750 left the tank, after two 11 of 770.
	/// </summary>
	internal static bool MayEscape(IBattleChara enemy, ulong playerId)
	{
		var id = enemy.GameObjectId;
		if (IsLoose(enemy))
		{
			if (_held.Remove(id))
			{
				DefenseTrace.Line($"enmity: {enemy.Name.TextValue} turned to a member after {HitsOn(id)} hits of yours");
			}

			return true;
		}

		if (enemy.TargetObjectId != playerId)
		{
			return false;
		}

		if (HitsOn(id) <= 1)
		{
			return true;
		}

		_ = _held.Add(id);
		return false;
	}

	/// <summary>How many own damaging actions hit this enemy in this fight.</summary>
	internal static int HitsOn(ulong id)
	{
		return _hitsOn.TryGetValue(id, out var hits) ? hits : 0;
	}

	/// <summary>An own action other than an auto-attack dealt damage to these enemies.</summary>
	internal static void NoteHits(List<IBattleChara> hit)
	{
		foreach (var enemy in hit)
		{
			_hitsOn[enemy.GameObjectId] = HitsOn(enemy.GameObjectId) + 1;
		}
	}

	/// <summary>A fight is over: the counts belong to it.</summary>
	internal static void Update()
	{
		if (!DataCenter.InCombat && (_hitsOn.Count > 0 || _areasOn.Count > 0))
		{
			Forget();
		}
	}

	/// <summary>Whether this enemy attacks a party member who is no tank, and fewer than two areas went to fetch it.</summary>
	internal static bool IsLoose(IBattleChara enemy)
	{
		if (AttacksNoTank(enemy))
		{
			return !_areasOn.TryGetValue(enemy.GameObjectId, out var noted) || noted.Areas <= 1;
		}

		if (enemy.TargetObjectId == Player.Object?.GameObjectId && _areasOn.Remove(enemy.GameObjectId, out var fetched)
			&& fetched.Spikes)
		{
			DefenseTrace.Line($"tank area: {enemy.Name.TextValue} came back to you, spikes taken along");
		}

		return false;
	}

	/// <summary>
	/// An own weaponskill or spell with an area landed: it counts for each loose enemy it hit, and is traced where it also hit
	/// one with spikes.
	/// </summary>
	internal static void NoteArea(List<IBattleChara> hit)
	{
		var spikes = false;
		foreach (var enemy in hit)
		{
			spikes |= DataCenter.CounteringHostiles.Contains(enemy);
		}

		if (Player.Object is null || !CustomRotation.HasTankStance)
		{
			return;
		}

		foreach (var enemy in hit)
		{
			if (!IsLoose(enemy))
			{
				continue;
			}

			_ = _areasOn.TryGetValue(enemy.GameObjectId, out var noted);
			var areas = noted.Areas + 1;
			_areasOn[enemy.GameObjectId] = (areas, spikes || noted.Spikes);
			if (!spikes)
			{
				continue;
			}

			DefenseTrace.Line(areas <= 1
				? $"tank area: hits an enemy with spikes to fetch {enemy.Name.TextValue} from a member who is no tank"
				: $"tank area: {enemy.Name.TextValue} still attacks a member after one area - no further one for it after this");
		}
	}

	private static bool AttacksNoTank(IBattleChara enemy)
	{
		if (enemy.TargetObjectId == 0)
		{
			return false;
		}

		foreach (var member in DataCenter.PartyMembers)
		{
			if (member != null && !member.IsDead && member.GameObjectId == enemy.TargetObjectId)
			{
				return !member.IsJobCategory(JobRole.Tank);
			}
		}

		return false;
	}
}
