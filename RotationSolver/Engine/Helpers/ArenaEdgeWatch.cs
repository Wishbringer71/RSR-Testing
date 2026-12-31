using ECommons.DalamudServices;
using ECommons.GameHelpers;
using ECommons.Hooks.ActionEffectTypes;

namespace RotationSolver.Engine.Helpers;

/// <summary>
/// Concept 03, "Arenagrenzen ohne BossMod-Modul" (A935): the first runtime contact with a death wall - an enemy ring with
/// no cast and no name in the action sheet that reaches a party member. Written once per action and area, with how far the
/// member stood from the ring's source and how far the ring reaches, so the learning rule by sectors can be built on what
/// the game shows. Nothing decides on it yet.
/// </summary>
internal static class ArenaEdgeWatch
{
	private static readonly HashSet<uint> _traced = [];

	/// <summary>
	/// Writes one trace line per action and area when an enemy ring without a name and without a cast time hits a party
	/// member: the member's distance to the source and the ring's range in yalms. Nothing decides on it.
	/// </summary>
	internal static void ObserveLanding(ActionEffectSet set)
	{
		if (set.Action is not { } action || action.CastType != (byte)CastType.Donut || action.Cast100ms != 0
			|| !action.Name.IsEmpty || set.Source is not IBattleChara source || !source.IsEnemySideFigure()
			|| _traced.Contains(action.RowId))
		{
			return;
		}

		foreach (var effect in set.TargetEffects)
		{
			if (Svc.Objects.SearchById(effect.TargetID) is not IBattleChara member || !member.IsParty())
			{
				continue;
			}

			_ = _traced.Add(action.RowId);
			var who = member.GameObjectId == Player.Object?.GameObjectId ? "you" : member.ClassJob.Value.Abbreviation.ToString();
			DefenseTrace.Line($"arena edge: nameless ring #{action.RowId} without cast reached {who} "
				+ $"{Vector3.Distance(member.Position, source.Position):F1} y from its source, which reaches {action.EffectRange} y");
			return;
		}
	}

	internal static void AreaChanged() => _traced.Clear();
}
