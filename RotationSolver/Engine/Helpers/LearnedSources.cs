namespace RotationSolver.Engine.Helpers;

/// <summary>
/// Which enemy used a learned action last, and where, for the learned tables' tabs (concept 13, "Stufe 5: Anzeige", A1350):
/// action names repeat across bosses, and a row without its enemy and area does not say what it is about. Noted for every
/// enemy action of the session, written once at the end of a fight and only for the actions a store holds.
/// </summary>
internal static class LearnedSources
{
	private static readonly Dictionary<uint, LearnedSource> _seen = [];

	// Counts what changes _seen: an action seen again under another enemy or in another area leaves its size as it was.
	private static int _seenVersion;

	/// <summary>An enemy used an action: at its landing, or where a sleep stopped it and it never lands.</summary>
	internal static void Note(uint action, IBattleChara enemy)
	{
		var area = DataCenter.TerritoryID;
		var name = enemy.NameId;
		// A figure without a name does not take away the name the same area already gave.
		if (name == 0 && Of(action) is { } known && known.Area == area)
		{
			name = known.Enemy;
		}

		var source = new LearnedSource(name, area);
		if (_seen.TryGetValue(action, out var before) && before == source)
		{
			return;
		}

		_seen[action] = source;
		_seenVersion++;
	}

	/// <summary>Enemy and area of an action, null where it was not seen since they are recorded.</summary>
	internal static LearnedSource? Of(uint action)
	{
		if (_seen.TryGetValue(action, out var seen))
		{
			return seen;
		}

		lock (OtherConfiguration.LearnedSourcesGate)
		{
			return OtherConfiguration.LearnedActionSources.TryGetValue(action, out var stored) ? stored : null;
		}
	}

	private static readonly List<uint> _tankbusters = [];
	private static readonly List<uint> _measured = [];
	private static (LearnedSource Enemy, int Measured, int Stored, int Seen) _tankbustersFor;

	/// <summary>
	/// The measured tankbusters of an enemy of this name in this area. By name, because a boss's hits often come from an
	/// untargetable copy that carries it. Empty for an enemy without a name.
	/// </summary>
	internal static List<uint> TankbustersOf(IBattleChara enemy)
	{
		var wanted = new LearnedSource(enemy.NameId, DataCenter.TerritoryID);
		var measured = TankbusterTable.MeasuredCount;
		int stored;
		lock (OtherConfiguration.LearnedSourcesGate)
		{
			stored = OtherConfiguration.LearnedActionSources.Count;
		}

		var key = (wanted, measured, stored, _seenVersion);
		if (_tankbustersFor == key)
		{
			return _tankbusters;
		}

		_tankbustersFor = key;
		_tankbusters.Clear();
		if (enemy.NameId == 0)
		{
			return _tankbusters;
		}

		TankbusterTable.CopyMeasured(_measured);
		foreach (var action in _measured)
		{
			if (Of(action) == wanted)
			{
				_tankbusters.Add(action);
			}
		}

		return _tankbusters;
	}

	/// <summary>
	/// Writes what the fight added. What was seen stays for the session: a series is measured after its last hit, which can be
	/// after the end of the fight, and its action is written at the end of the next.
	/// </summary>
	internal static void EndFight()
	{
		var changed = false;
		foreach (var (action, source) in _seen)
		{
			if (!OtherConfiguration.IsLearnedAction(action))
			{
				continue;
			}

			lock (OtherConfiguration.LearnedSourcesGate)
			{
				if (!OtherConfiguration.LearnedActionSources.TryGetValue(action, out var stored) || stored != source)
				{
					OtherConfiguration.LearnedActionSources[action] = source;
					changed = true;
				}
			}
		}

		if (changed)
		{
			_ = OtherConfiguration.SaveLearnedActionSources();
		}
	}
}
