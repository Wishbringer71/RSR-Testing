using ECommons.Hooks.ActionEffectTypes;
using RotationSolver.Rotations.Limited.Beastmaster;

namespace RotationSolver.Engine.Helpers;

/// <summary>
/// Concept 01, B5 "Flächen treffen nicht das ganze Rudel" (A1260): which share of the other enemies fighting your side an
/// area of the familiar reaches beside its target, measured with every Trick and Tempered Release of this session; and how
/// long its Release takes to come.
/// </summary>
internal static class FamiliarAreas
{
	/// <summary>
	/// Counts over uses of a familiar's area: how many other enemies were in the fight and how many of them it reached.
	/// </summary>
	private struct Reach
	{
		public int Others;
		public int Reached;
	}

	private static readonly Dictionary<float, Reach> _byRadius = [];
	private static Reach _all;
	private static DateTime _releasedAt = DateTime.MinValue;

	/// <summary>
	/// The longest time of this session from Tempered Release to the familiar's action, in seconds - it may have to run
	/// there first; 0 while none has been measured (concept 01, R1, A1261).
	/// </summary>
	internal static float LongestReleaseDelay { get; private set; }

	/// <summary>Counts one action of the player's familiar. Called by the effect handler with every set.</summary>
	internal static void Observe(ActionEffectSet set, ulong playerId)
	{
		if (set.Action is not { } action || set.Source is not IBattleChara source)
		{
			return;
		}

		if (source.GameObjectId == playerId)
		{
			if (action.RowId is (uint)ActionID.TemperedReleasePvE or (uint)ActionID.TemperedReleasePvE_47092)
			{
				_releasedAt = DateTime.UtcNow;
			}

			return;
		}

		if (source.OwnerId != playerId
			|| BeastmasterRotation.FamiliarOf(BeastmasterRotation.CurrentPet) is not { } familiar)
		{
			return;
		}

		if (action.RowId == familiar.ReleaseId && _releasedAt != DateTime.MinValue)
		{
			LongestReleaseDelay = Math.Max(LongestReleaseDelay, (float)(DateTime.UtcNow - _releasedAt).TotalSeconds);
			_releasedAt = DateTime.MinValue;
		}

		var radius = action.RowId == familiar.TrickId ? familiar.TrickRadius
			: action.RowId == familiar.ReleaseId ? familiar.ReleaseRadius
			: 0f;
		if (radius <= 0f)
		{
			return;
		}

		var hits = 0;
		foreach (var effect in set.TargetEffects)
		{
			if (DataCenter.AllHostileTargetIds.Contains(effect.TargetID))
			{
				hits++;
			}
		}

		// A Release for the party reaches no enemy, and one enemy alone tells nothing of the others.
		var others = Math.Max(BeastmasterRotation.EnemiesFighting(), hits) - 1;
		if (hits == 0 || others <= 0)
		{
			return;
		}

		var seen = _byRadius.GetValueOrDefault(radius);
		seen.Others += others;
		seen.Reached += hits - 1;
		_byRadius[radius] = seen;
		_all.Others += others;
		_all.Reached += hits - 1;
		DefenseTrace.Line($"familiar area {action.Name.ToString()} in {radius:F0} y: {hits} of {others + 1} enemies - share of the "
			+ $"others counted now {ShareOfOthers(radius):P0}");
	}

	/// <summary>
	/// The share of the other enemies an area of <paramref name="radius"/> reaches: its own uses, held against the share of
	/// all areas as one more enemy, and that against the whole pack.
	/// </summary>
	internal static float ShareOfOthers(float radius)
	{
		var seen = _byRadius.GetValueOrDefault(radius);
		return Settle(seen, Settle(_all, 1f));
	}

	private static float Settle(Reach reach, float start)
	{
		return (start + reach.Reached) / (1 + reach.Others);
	}
}
