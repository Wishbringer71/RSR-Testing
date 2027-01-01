using ECommons.Hooks.ActionEffectTypes;
using ActionSheet = Lumina.Excel.Sheets.Action;

namespace RotationSolver.Engine;

// The damage of a listed area cast that comes as a hit of its own, under another name or after a landing without damage
// (concept 13, "Ein Folgetreffer unter anderem Namen zählt innerhalb eines GCDs" and "Null ohne Verlust ist kein Schaden").
public static partial class Watcher
{
	// The last landing of a listed area cast that reached nobody in the party, and what followed it. The window belongs to the
	// enemy, so it is the unhastened global cooldown (TankbusterTable.LeastSeriesWindow). Guarded by _emptyLandingByName.
	private sealed class EmptyLanding(uint listed)
	{
		private DateTime _last = DateTime.UtcNow;
		private bool _hasNamesake;
		private string? _followedBy;

		public void NoteNamesake(uint action) => _hasNamesake |= action == listed;

		// A landing with a follow-up of its own name keeps to that one; once a hit of another name followed, only its
		// namesakes belong to the same use.
		public bool TryFollow(string name, out uint action)
		{
			action = listed;
			var now = DateTime.UtcNow;
			if (_hasNamesake || (now - _last).TotalSeconds > TankbusterTable.LeastSeriesWindow || (_followedBy != null && _followedBy != name))
			{
				return false;
			}

			_last = now;
			_followedBy = name;
			return true;
		}
	}

	private static EmptyLanding? _lastEmptyLanding;

	// Landings that took nothing from anyone, until a global cooldown has shown that no damage followed. Game thread only.
	private static readonly List<(AreaLanding Landing, bool Clean)> _harmlessLandings = [];

	// The last enemy hit without a cast of its own on two party members or more, and the last of each name.
	private static DateTime _lastCastlessGroupHit;
	private static readonly Dictionary<string, DateTime> _lastGroupHitByName = [];

	/// <summary>
	/// Whether a hit belongs to the last empty landing although it bears another name: it has no cast of its own, is no
	/// auto-attack, struck two party members or more and came within a global cooldown of the landing or of the namesake
	/// that followed it before. <paramref name="listed"/> is the listed action it belongs to.
	/// </summary>
	private static bool IsHitOfOtherName(ActionSheet action, string name, int damaged, out uint listed)
	{
		listed = 0;
		return damaged >= 2 && HasNoCastOfItsOwn(action) && _lastEmptyLanding?.TryFollow(name, out listed) == true;
	}

	private static bool HasNoCastOfItsOwn(ActionSheet action)
		=> action.Cast100ms == 0 && action.GetActionCate() != ActionCate.Autoattack;

	/// <summary>
	/// Notes when an enemy action struck two party members or more, by its name and, without a cast of its own, whatever its
	/// name: what keeps a landing without damage from being rated 0.
	/// </summary>
	private static void NoteGroupHit(ActionEffectSet set, ActionSheet action)
	{
		if (!DataCenter.InCombat || DamagedPartyMembers(set) < 2)
		{
			return;
		}

		var now = DateTime.UtcNow;
		if (HasNoCastOfItsOwn(action))
		{
			_lastCastlessGroupHit = now;
		}

		// A listed action's own landing is no follow-up of it.
		if (!OtherConfiguration.HostileCastingArea.Contains(action.RowId))
		{
			_lastGroupHitByName[action.Name.ToString()] = now;
		}
	}

	/// <summary>
	/// Rates 0 the listed casts that took nothing from two members or more and that nothing followed within a global cooldown.
	/// One whose damage came as a hit of its own stays unrated, and unrated is mitigated. Asked every frame.
	/// </summary>
	internal static void RateHarmlessLandings()
	{
		for (var i = _harmlessLandings.Count - 1; i >= 0; i--)
		{
			var (landing, clean) = _harmlessLandings[i];
			if ((DateTime.UtcNow - landing.At).TotalSeconds <= TankbusterTable.LeastSeriesWindow)
			{
				continue;
			}

			_harmlessLandings.RemoveAt(i);
			var id = landing.Listed;
			if (_lastCastlessGroupHit > landing.At || _lastGroupHitByName.GetValueOrDefault(landing.Name) > landing.At)
			{
				DefenseTrace.Line($"area cast {landing.Name} #{id}: nothing lost on {landing.WithoutLoss} party members, but a hit followed - not rated");
				continue;
			}

			if (OtherConfiguration.HostileCastingAreaPotential.ContainsKey(id))
			{
				continue;
			}

			OtherConfiguration.MeasureAreaShare(id, 0f, clean);
			MarkMeasuredUnmitigated(id);
			DataCenter.RecordAreaMeasurementOutcome(id, "measured", $" at no damage on {landing.WithoutLoss} party members");
			DefenseTrace.Line($"area cast {landing.Name} #{id}: neither health nor barrier lost on {landing.WithoutLoss} party members - rated 0 %");
		}
	}
}
