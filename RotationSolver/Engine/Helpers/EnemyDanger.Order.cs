namespace RotationSolver.Engine.Helpers;

/// <summary>
/// Concept 03, "Vorwissen und Kampfzeit" (A582, A674, A1531): the danger that orders the targets. An enemy's hits count over
/// the time it fights, not from its first hit - else the one that has just hit for the first time outranks everything -, and
/// for the length of a GCD it carries what its kind, or the other enemies of the fight, showed.
/// </summary>
internal static partial class EnemyDanger
{
	// The enemy's own danger per second for the order of the targets, with a hit its fall still prevents, and its relative
	// uncertainty. What it dealt and one GCD of what is expected of it, over the time it fights and that GCD.
	private static float OwnDanger(IBattleChara enemy, out float uncertainty)
	{
		var hits = 0;
		var dealt = 0d;
		var fought = 0d;
		if (_bySource.TryGetValue(enemy.GameObjectId, out var record))
		{
			hits = record.Hits;
			dealt = record.Damage + record.HealGain;
			fought = Math.Max((End(record) - record.Engaged).TotalSeconds, 0d);
		}

		double weight = DataCenter.DefaultGCDTotal;
		var rate = Expected(enemy, out var expected, out var basis, out _)
			? (float)((dealt + (expected * weight)) / (fought + weight))
			: (float)(dealt / Math.Max(fought, weight));

		var preventable = CanFallBeforeCastEnds(enemy);
		var cast = preventable ? AnnouncedRate(enemy) : 0f;
		uncertainty = cast > 0f || hits + basis == 0 ? 0f : 1f / MathF.Sqrt(hits + basis);
		return rate + cast + (preventable ? ReviveRate(enemy) : 0f);
	}

	// The danger per second an enemy shows on average while it fights, at least a GCD.
	private static double RateSinceEngaged(Record record)
	{
		return (record.Damage + record.HealGain)
			/ Math.Max((End(record) - record.Engaged).TotalSeconds, DataCenter.DefaultGCDTotal);
	}

	// What is expected of an enemy before its own hits tell: its kind's danger in this area, else that of the other enemies
	// of this fight; the number of hits it stands on. False when neither has hit.
	private static bool Expected(IBattleChara enemy, out float rate, out int basis, out bool ofKind)
	{
		ofKind = KindRate(enemy, out rate, out basis);
		return ofKind || Estimate(enemy, out rate, out basis);
	}

	// The mean danger of the other enemies of the fight that have hit, each scaled in the Crucible by the sheet's rating of
	// this enemy over its own where the sheet rates both.
	private static bool Estimate(IBattleChara enemy, out float estimate, out int basis)
	{
		estimate = 0f;
		basis = 0;
		var sum = 0f;
		var count = 0;
		var own = CrucibleBoard.SheetDanger(enemy.NameId);
		foreach (var other in DataCenter.AllHostileTargets)
		{
			if (other.GameObjectId == enemy.GameObjectId || !_bySource.TryGetValue(other.GameObjectId, out var record)
				|| record.Hits == 0)
			{
				continue;
			}

			var rate = (float)RateSinceEngaged(record);
			var theirs = CrucibleBoard.SheetDanger(other.NameId);
			sum += own > 0f && theirs > 0f ? rate * own / theirs : rate;
			count++;
			basis += record.Hits;
		}

		if (count == 0 || sum <= 0f)
		{
			return false;
		}

		estimate = sum / count;
		return true;
	}
}
