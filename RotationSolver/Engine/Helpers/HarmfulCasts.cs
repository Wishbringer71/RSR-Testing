namespace RotationSolver.Engine.Helpers;

/// <summary>What an enemy action was seen to do when it landed (concept 08, "Andere schädliche Wirkungen", A995).</summary>
[Flags]
internal enum HarmfulCast
{
	/// <summary>Nothing seen.</summary>
	None = 0,

	/// <summary>It laid a detrimental status on a member or on one of the player's objects.</summary>
	HarmsMember = 1,

	/// <summary>It put a beneficial status on an enemy, or healed one.</summary>
	AidsEnemy = HarmsMember << 1,

	/// <summary>
	/// Learned since A1001, from statuses the game shows only. An entry without it was learned when hidden statuses counted
	/// too; the store leaves it out on load and on save (<see cref="HarmfulCasts.LearnedShown"/>).
	/// </summary>
	Shown = AidsEnemy << 1,

	/// <summary>
	/// The enemy it strengthened or healed was another than its caster: a landing that reached no other enemy says nothing
	/// about it (concept 13, "Stufe 7"). Comes with <see cref="AidsEnemy"/>; an entry from before this mark lacks it until
	/// the next such landing.
	/// </summary>
	AidsOther = Shown << 1,
}

/// <summary>
/// The enemy actions whose landing harmed beyond an area on the party: a detrimental status on a member, a beneficial status
/// on an enemy, a heal of one - harm beyond the hit that is worth avoiding where it can be. The action sheet names no status an enemy action lays on its target, so the landing is
/// the only source; the effect handler reports it, and <see cref="SleepInterruptWatch.IsCastWorthStopping"/> reads it.
/// </summary>
/// <remarks>
/// Over game versions (concept 13, "Stufe 7", A1049): a mark the running version refutes - the action reached where what
/// it was learned for would show at least twice without it, never with it, and more often than it was seen with it
/// before - opens no try any more (<see cref="OtherConfiguration.HarmfulCastSightings"/>). Without that a stop that succeeds came back with every cast
/// of an action a patch made harmless; a sleep that does not stop it is locked for the sleep as every other
/// (<see cref="SleepInterruptWatch.IsUnstoppable"/>).
/// </remarks>
internal static class HarmfulCasts
{
	/// <summary>Whether a stored value was learned from shown statuses only (A1001) - the store keeps no other.</summary>
	internal static bool LearnedShown(int value) => (value & (int)HarmfulCast.Shown) != 0;

	/// <summary>
	/// Returns the marks of what actionId was seen to do; HarmfulCast.None before its first such landing and also while
	/// the running game version refutes what was learned.
	/// </summary>
	/// <param name="actionId">The enemy's action.</param>
	internal static HarmfulCast Of(uint actionId)
	{
		lock (OtherConfiguration.HarmfulCastsGate)
		{
			return OtherConfiguration.HarmfulEnemyCasts.TryGetValue(actionId, out var marks)
				&& !SightingRules.IsRefuted(OtherConfiguration.HarmfulCastSightings, actionId)
				? (HarmfulCast)marks
				: HarmfulCast.None;
		}
	}

	/// <summary>
	/// A landing of <paramref name="action"/> by <paramref name="sourceName"/> did <paramref name="marks"/>: stored, saved and
	/// written to the trace when it adds a mark. Every landing with a mark is a sighting with it, and a landing of a learned
	/// action that reached where each learned mark would show (<paramref name="reached"/>) and did nothing of it a sighting
	/// without (concept 13, "Stufe 7", A1049). Called by the effect handler, on the game thread.
	/// </summary>
	/// <param name="action">The enemy's action.</param>
	/// <param name="sourceName">Its caster, for the trace.</param>
	/// <param name="marks">What the landing did.</param>
	/// <param name="status">The status that showed it; 0 for a heal.</param>
	/// <param name="reached">The marks this landing could have shown: a harmful status where it hit the player, a member or one
	/// of his objects with damage - its target, where the cast was aimed at a player -, aid to its caster where it reached
	/// any target, aid to another enemy where it reached one.</param>
	internal static void Learn(Lumina.Excel.Sheets.Action action, string sourceName, HarmfulCast marks, uint status, HarmfulCast reached)
	{
		var game = OtherConfiguration.GameVersion;
		var name = action.Name.ToString();
		if (marks == HarmfulCast.None)
		{
			if (reached != HarmfulCast.None && game != null)
			{
				SeenWithout(action.RowId, name, sourceName, reached, game);
			}

			return;
		}

		HarmfulCast added;
		bool lifted;
		lock (OtherConfiguration.HarmfulCastsGate)
		{
			var before = OtherConfiguration.HarmfulEnemyCasts.GetValueOrDefault(action.RowId);
			lifted = SightingRules.SeenWith(OtherConfiguration.HarmfulCastSightings, action.RowId, before != 0, game);
			added = marks & ~(HarmfulCast)before & ~HarmfulCast.Shown;
			if (added != HarmfulCast.None)
			{
				OtherConfiguration.HarmfulEnemyCasts[action.RowId] = before | (int)marks | (int)HarmfulCast.Shown;
			}
		}

		_ = OtherConfiguration.SaveHarmfulCastSightings();
		if (lifted)
		{
			DefenseTrace.Line($"{(name.Length == 0 ? "unnamed" : name)} #{action.RowId} of {sourceName} harmed again - no longer refuted,"
				+ " its casts are worth stopping");
		}

		if (added == HarmfulCast.None)
		{
			return;
		}

		_ = OtherConfiguration.SaveHarmfulEnemyCasts();
		added &= ~HarmfulCast.AidsOther;
		if (added == HarmfulCast.None)
		{
			return;
		}

		var shown = status == 0 ? "a heal"
			: $"{Service.GetSheet<Lumina.Excel.Sheets.Status>().GetRowOrDefault(status)?.Name.ToString()} #{status}";
		var what = added switch
		{
			HarmfulCast.HarmsMember => "lays a harmful status on a member",
			HarmfulCast.AidsEnemy => "strengthens or heals an enemy",
			_ => "lays a harmful status on a member and strengthens or heals an enemy",
		};
		// A1008: a helper's action can carry no name (#44823 of Eald'narche); the line then still names it.
		// A1012: the line says what the stop does with the mark (IsKnownHarmful) - a harmful status counts only on a single
		// target; an area cast is stopped as any area attack, where it reaches the party.
		var stops = added.HasFlag(HarmfulCast.AidsEnemy) || SleepInterruptWatch.IsOnOneTarget(action.RowId)
			? " - its casts are worth stopping from now on"
			: " - an area cast: stopped only where it reaches the party, as any area attack";
		DefenseTrace.Line($"learned: {(name.Length == 0 ? "unnamed" : name)} #{action.RowId} of {sourceName} {what} ({shown})" + stops);
	}

	// A landing of a learned action that did nothing it was learned for (concept 13, "Stufe 7", A1049): a sighting without only
	// where it reached the place of every learned mark - a landing on enemies alone says nothing about a status on members.
	private static void SeenWithout(uint actionId, string name, string sourceName, HarmfulCast reached, string game)
	{
		bool refuted;
		lock (OtherConfiguration.HarmfulCastsGate)
		{
			if (!OtherConfiguration.HarmfulEnemyCasts.TryGetValue(actionId, out var learned)
				|| ((HarmfulCast)learned & (HarmfulCast.HarmsMember | HarmfulCast.AidsEnemy | HarmfulCast.AidsOther) & ~reached) != HarmfulCast.None)
			{
				return;
			}

			refuted = SightingRules.SeenWithout(OtherConfiguration.HarmfulCastSightings, actionId, game);
		}

		_ = OtherConfiguration.SaveHarmfulCastSightings();
		if (refuted)
		{
			DefenseTrace.Line($"{(name.Length == 0 ? "unnamed" : name)} #{actionId} of {sourceName} landed in game {game} without"
				+ " harm more often than it harmed before - refuted, its casts are no longer worth stopping");
		}
	}
}
