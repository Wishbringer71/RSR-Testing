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
}

/// <summary>
/// The enemy actions whose landing harmed beyond an area on the party: a detrimental status on a member, a beneficial status
/// on an enemy, a heal of one (his note of 30.11.2026: "es gibt aber auch andere negative effekte, die man vermeiden
/// möchte, falls das möglich ist"). The action sheet names no status an enemy action lays on its target, so the landing is
/// the only source; the effect handler reports it, and <see cref="SleepInterruptWatch.IsCastWorthStopping"/> reads it.
/// </summary>
/// <remarks>
/// No lock in the sense of concept 13, and so no layer per game version: a mark only opens a try, and a sleep that does not
/// stop the action locks it for the sleep as every other (<see cref="SleepInterruptWatch.IsUnstoppable"/>).
/// </remarks>
internal static class HarmfulCasts
{
	/// <summary>Whether a stored value was learned from shown statuses only (A1001) - the store keeps no other.</summary>
	internal static bool LearnedShown(int value) => (value & (int)HarmfulCast.Shown) != 0;

	/// <summary>What <paramref name="actionId"/> was seen to do; <see cref="HarmfulCast.None"/> before its first such landing.</summary>
	/// <param name="actionId">The enemy's action.</param>
	/// <returns>The marks learned for it.</returns>
	internal static HarmfulCast Of(uint actionId)
	{
		lock (OtherConfiguration.HarmfulCastsGate)
		{
			return OtherConfiguration.HarmfulEnemyCasts.TryGetValue(actionId, out var marks) ? (HarmfulCast)marks : HarmfulCast.None;
		}
	}

	/// <summary>
	/// A landing of <paramref name="action"/> by <paramref name="sourceName"/> did <paramref name="marks"/>: stored, saved and
	/// written to the trace when it adds a mark, else nothing. Called by the effect handler, on the game thread.
	/// </summary>
	/// <param name="action">The enemy's action.</param>
	/// <param name="sourceName">Its caster, for the trace.</param>
	/// <param name="marks">What the landing did.</param>
	/// <param name="status">The status that showed it; 0 for a heal.</param>
	internal static void Learn(Lumina.Excel.Sheets.Action action, string sourceName, HarmfulCast marks, uint status)
	{
		if (marks == HarmfulCast.None)
		{
			return;
		}

		HarmfulCast added;
		lock (OtherConfiguration.HarmfulCastsGate)
		{
			var before = OtherConfiguration.HarmfulEnemyCasts.GetValueOrDefault(action.RowId);
			added = marks & ~(HarmfulCast)before & ~HarmfulCast.Shown;
			if (added == HarmfulCast.None)
			{
				return;
			}

			OtherConfiguration.HarmfulEnemyCasts[action.RowId] = before | (int)marks | (int)HarmfulCast.Shown;
		}

		_ = OtherConfiguration.SaveHarmfulEnemyCasts();

		var shown = status == 0 ? "a heal"
			: $"{Service.GetSheet<Lumina.Excel.Sheets.Status>().GetRowOrDefault(status)?.Name.ExtractText()} #{status}";
		var what = added switch
		{
			HarmfulCast.HarmsMember => "lays a harmful status on a member",
			HarmfulCast.AidsEnemy => "strengthens or heals an enemy",
			_ => "lays a harmful status on a member and strengthens or heals an enemy",
		};
		// A1008: a helper's action can carry no name (#44823 of Eald'narche); the line then still names it.
		var name = action.Name.ExtractText();
		// A1012: the line says what the stop does with the mark (IsKnownHarmful) - a harmful status counts only on a single
		// target; an area cast is stopped as any area attack, where it reaches the party.
		var stops = added.HasFlag(HarmfulCast.AidsEnemy) || SleepInterruptWatch.IsOnOneTarget(action.RowId)
			? " - its casts are worth stopping from now on"
			: " - an area cast: stopped only where it reaches the party, as any area attack";
		DefenseTrace.Line($"learned: {(name.Length == 0 ? "unnamed" : name)} #{action.RowId} of {sourceName} {what} ({shown})" + stops);
	}
}
