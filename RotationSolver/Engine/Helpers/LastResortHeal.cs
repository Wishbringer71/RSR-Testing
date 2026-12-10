using ECommons.GameFunctions;
using Action = Lumina.Excel.Sheets.Action;

namespace RotationSolver.Engine.Helpers;

/// <summary>
/// What the last-resort heal of every healer - Benediction, Excogitation as a heal, Taurochole as a heal, the last charge of
/// Essential Dignity - needs to know beyond the next hit itself: how long a member's raise protection window still runs,
/// and which measured hits proved larger than their figure in this area (concept 07, "Der letzte Ausweg", A1040).
/// </summary>
/// <remarks>
/// <para>The raise protection (Transcendent, status 418) ends with the first action its bearer begins. What lands before
/// its natural end is covered, or lost by his own early attack - the owner's rule of 10.12.2026: "nicht für den selbst
/// verschuldeten frühzeitigen angriff". So the window is kept from the status, until its original end, even after the
/// status fell.</para>
/// <para>Learning: when the rule held the heal back because a measured hit looked survivable, the hit is noted; is the
/// member dead or in the critical class a GCD after it landed, that action counts as unmeasured in this area from then
/// on, which is the behaviour without the rule (<c>code.md</c>, "Entscheidung zur Laufzeit").</para>
/// </remarks>
internal static class LastResortHeal
{
	private readonly record struct Hold(uint ActionId, DateTime LandsAt, uint HealId);

	private static readonly Dictionary<ulong, DateTime> _raiseWindowEnds = [];
	private static readonly Dictionary<(ulong Member, uint Action), Hold> _holds = [];
	private static readonly HashSet<uint> _underestimated = [];
	private static readonly List<ulong> _ended = [];
	private static readonly List<(ulong Member, uint Action)> _scored = [];

	/// <summary>Once per frame, after the party list: the raise windows, and the holds whose hit has landed.</summary>
	internal static void Update()
	{
		var now = DateTime.Now;
		var party = DataCenter.PartyMembers;
		for (var i = 0; i < party.Count; i++)
		{
			var member = party[i];
			if (member != null && !member.IsDead && member.HasStatus(false, StatusID.Transcendent))
			{
				_raiseWindowEnds[member.GameObjectId] = now.AddSeconds(member.StatusTime(false, StatusID.Transcendent));
			}
		}

		_ended.Clear();
		foreach (var (id, end) in _raiseWindowEnds)
		{
			if (end <= now)
			{
				_ended.Add(id);
			}
		}

		foreach (var id in _ended)
		{
			_ = _raiseWindowEnds.Remove(id);
		}

		ScoreHolds(now, party);
	}

	/// <summary>Forgets everything but the actions learned in this area: out of a party, or out of combat.</summary>
	internal static void Clear()
	{
		_raiseWindowEnds.Clear();
		_holds.Clear();
	}

	/// <summary>A new area: what was learned about its hits does not hold elsewhere.</summary>
	internal static void AreaChanged()
	{
		Clear();
		_underestimated.Clear();
	}

	/// <summary>
	/// Seconds until <paramref name="member"/>'s raise protection would end by itself; zero when he was not raised within
	/// it. Kept after an early action ended the status.
	/// </summary>
	internal static float RaiseWindowLeft(IBattleChara member)
	{
		return member != null && _raiseWindowEnds.TryGetValue(member.GameObjectId, out var end)
			? Math.Max(0f, (float)(end - DateTime.Now).TotalSeconds)
			: 0f;
	}

	/// <summary>Whether a hit by <paramref name="actionId"/> left a member near death in this area although its figure said otherwise.</summary>
	internal static bool IsUnderestimated(uint actionId) => _underestimated.Contains(actionId);

	/// <summary>
	/// The last-resort heal <paramref name="healId"/> was held back for <paramref name="member"/> because the measured hit
	/// <paramref name="actionId"/>, landing in <paramref name="landsIn"/> seconds, looked survivable. Written once per
	/// member and hit.
	/// </summary>
	internal static void NoteHeld(IBattleChara member, uint actionId, float landsIn, uint healId)
	{
		var key = (member.GameObjectId, actionId);
		if (_holds.ContainsKey(key))
		{
			return;
		}

		_holds[key] = new Hold(actionId, DateTime.Now.AddSeconds(landsIn), healId);
		DefenseTrace.Line($"last-resort heal held: {NameOf(healId)} for {member.Name.TextValue} at {member.GetHealthRatio():P0},"
			+ $" {NameOf(actionId)} #{actionId} in {landsIn:F1} s measured survivable");
	}

	private static void ScoreHolds(DateTime now, IReadOnlyList<IBattleChara> party)
	{
		if (_holds.Count == 0)
		{
			return;
		}

		// A GCD after the landing: the hit has been counted against his health, and the heals the rule left him had their turn.
		var grace = TimeSpan.FromSeconds(DataCenter.DefaultGCDTotal);
		_scored.Clear();
		foreach (var (key, hold) in _holds)
		{
			if (now < hold.LandsAt + grace)
			{
				continue;
			}

			_scored.Add(key);
			IBattleChara? member = null;
			for (var i = 0; i < party.Count; i++)
			{
				if (party[i]?.GameObjectId == key.Member)
				{
					member = party[i];
					break;
				}
			}

			if (member == null || (!member.IsDead && !member.IsInCriticalClass()))
			{
				continue;
			}

			_ = _underestimated.Add(hold.ActionId);
			DefenseTrace.Line($"last-resort heal hold underestimated: {NameOf(hold.ActionId)} #{hold.ActionId} left {member.Name.TextValue}"
				+ $" {(member.IsDead ? "dead" : $"at {member.GetHealthRatio():P0}")} without {NameOf(hold.HealId)};"
				+ " it counts as unmeasured in this area");
		}

		foreach (var key in _scored)
		{
			_ = _holds.Remove(key);
		}
	}

	private static string NameOf(uint actionId)
		=> Service.GetSheet<Action>().GetRowOrDefault(actionId)?.Name.ExtractText() ?? "?";
}
