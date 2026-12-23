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
	private static readonly Dictionary<ulong, int> _areasOn = [];

	/// <summary>Whether the player is a tank in his stance and not in the critical class, which the hit turned back would fell.</summary>
	internal static bool TankMayRecall(IBattleChara player)
	{
		if (!DataCenter.InCombat)
		{
			_areasOn.Clear();
			return false;
		}

		return DataCenter.Role == JobRole.Tank && !DataCenter.IsPvP && CustomRotation.HasTankStance && !player.IsInCriticalClass();
	}

	/// <summary>Whether this enemy attacks a party member who is no tank, and fewer than two areas went to fetch it.</summary>
	internal static bool IsLoose(IBattleChara enemy)
	{
		if (AttacksNoTank(enemy))
		{
			return !_areasOn.TryGetValue(enemy.GameObjectId, out var areas) || areas <= 1;
		}

		if (enemy.TargetObjectId == Player.Object?.GameObjectId && _areasOn.Remove(enemy.GameObjectId))
		{
			DefenseTrace.Line($"tank area: {enemy.Name.TextValue} came back to you, spikes taken along");
		}

		return false;
	}

	/// <summary>
	/// An own weaponskill or spell landed on several enemies: where it hit one with spikes, it counts for each loose one it
	/// hit.
	/// </summary>
	internal static void NoteArea(List<IBattleChara> hit)
	{
		var spikes = false;
		foreach (var enemy in hit)
		{
			spikes |= DataCenter.CounteringHostiles.Contains(enemy);
		}

		if (!spikes || Player.Object is not { } player || !TankMayRecall(player))
		{
			return;
		}

		foreach (var enemy in hit)
		{
			if (!IsLoose(enemy))
			{
				continue;
			}

			_ = _areasOn.TryGetValue(enemy.GameObjectId, out var areas);
			_areasOn[enemy.GameObjectId] = ++areas;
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
