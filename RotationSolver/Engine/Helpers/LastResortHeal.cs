using ECommons.GameFunctions;
using ECommons.Hooks.ActionEffectTypes;
using Action = Lumina.Excel.Sheets.Action;

namespace RotationSolver.Engine.Helpers;

/// <summary>
/// What the last-resort heal of every healer - Benediction, Excogitation as a heal, Taurochole as a heal, the last charge of
/// Essential Dignity - needs to know beyond the next hit itself: how long a member's raise protection window still runs,
/// and which measured hits proved larger than their figure in this area (concept 07, "Der letzte Ausweg", A1040).
/// </summary>
/// <remarks>
/// <para>The raise protection (Transcendent, status 418) ends with the first action its bearer begins. What lands before
/// its natural end is covered, or lost by his own early attack, which the last resort does not answer: the window is then
/// kept until its original end, even after the status fell. Ended by anything but an attack - a heal, a raise, a pet - it is
/// over with the status, and hits count again (A1653).</para>
/// <para>Learning: when the rule held the heal back because measured hits looked survivable, each of them is noted; is the
/// member dead or near death as he stands (<see cref="ObjectHelper.StandsNearDeath"/>) at any frame from a hit's landing
/// until a GCD after it, that action counts as unmeasured in this area from then on, which is the behaviour without the
/// rule (<c>code.md</c>, "Entscheidung zur Laufzeit"). Not the critical class, which reads the forecast: it failed holds on
/// members at 65 to 100 % of their health, and the cheaper heal then counted no more in the area (A1568). Every frame, not the last only: a member dropped to a few percent and caught by the heal then freed stands
/// above the line at the end, and the hold would repeat. A hold that rested on a cheaper heal covering what was missing
/// (Tetragrammaton before Benediction) is scored the same way: does it fail, that cover counts no more in this area.
/// When the fight ends, a hold whose hit has landed fails if the member is dead; the others lapse unscored (concept 07,
/// "Lernen im Spiel").</para>
/// </remarks>
internal static class LastResortHeal
{
	/// <summary>
	/// One occasion on which a last-resort heal was held back: the enemy action expected (0 when a cheaper heal was
	/// trusted to cover the gap), when it lands, and the heal kept back. Scored after the landing.
	/// </summary>
	private readonly record struct Hold(uint ActionId, DateTime LandsAt, uint HealId);

	private static readonly Dictionary<ulong, DateTime> _raiseWindowEnds = [];
	private static readonly HashSet<ulong> _attackedEarly = [];
	private static readonly Dictionary<(ulong Member, uint Action), Hold> _holds = [];
	private static readonly HashSet<uint> _underestimated = [];
	private static readonly HashSet<uint> _coverFailed = [];
	private static readonly List<ulong> _ended = [];
	private static readonly List<(ulong Member, uint Action)> _scored = [];
	private static readonly HashSet<(ulong Member, uint Action)> _freed = [];

	/// <summary>Once per frame, after the party list: the raise windows, and the holds whose hit has landed.</summary>
	internal static void Update()
	{
		var now = DateTime.UtcNow;
		var party = DataCenter.PartyMembers;
		for (var i = 0; i < party.Count; i++)
		{
			var member = party[i];
			if (member == null || member.IsDead)
			{
				continue;
			}

			if (!member.HasStatus(false, StatusID.Transcendent))
			{
				// The protection fell with the first action begun: an attack being cast shows here, an instant one came as its effect.
				if (_raiseWindowEnds.ContainsKey(member.GameObjectId) && !_attackedEarly.Contains(member.GameObjectId))
				{
					if (member.IsCasting && IsAttack(member.CastActionId))
					{
						_ = _attackedEarly.Add(member.GameObjectId);
					}
					else
					{
						_ = _raiseWindowEnds.Remove(member.GameObjectId);
					}
				}
			}
			else
			{
				_raiseWindowEnds[member.GameObjectId] = now.AddSeconds(StatusHelper.TimedStatusLeft(member, (uint)StatusID.Transcendent));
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
			_ = _attackedEarly.Remove(id);
		}

		// Out of combat no hit is coming. A hold whose hit has landed is scored on the member's death - he may have died of it
		// and the party a moment later, before the GCD after it; a wipe of another cause scores one hit too many, the side
		// without the rule. The holds whose hit has not landed lapse unscored.
		var ended = !DataCenter.InCombat;
		ScoreHolds(now, party, ended);
		if (ended)
		{
			_holds.Clear();
			_freed.Clear();
		}
	}

	/// <summary>Forgets everything but what was learned in this area: out of a party.</summary>
	internal static void Clear()
	{
		_raiseWindowEnds.Clear();
		_attackedEarly.Clear();
		_holds.Clear();
		_freed.Clear();
	}

	/// <summary>
	/// Notes that a member attacked under the raise protection: an own action with a stated damage potency, landing
	/// while his window is kept, so RaiseWindowLeft keeps the window until its natural end. Returns nothing.
	/// </summary>
	internal static void ObserveAction(ActionEffectSet set)
	{
		if (_raiseWindowEnds.Count > 0 && set.Source is { } source && set.Action is { } action
			&& _raiseWindowEnds.ContainsKey(source.GameObjectId) && IsAttack(action.RowId))
		{
			_ = _attackedEarly.Add(source.GameObjectId);
		}
	}

	// By its effect text: an action that states a damage potency.
	private static bool IsAttack(uint actionId) => ActionTooltip.TryStatedPotency(actionId, out _);

	/// <summary>
	/// The last-resort heal <paramref name="healId"/> is free for <paramref name="member"/> because the unlisted area cast
	/// <paramref name="actionId"/>, landing in <paramref name="landsIn"/> seconds, reaches him with no measured size
	/// (concept 07, "Ungelistete Flächenwürfe im letzten Ausweg", A1077). Written once per member and action in a fight.
	/// </summary>
	internal static void NoteFreed(IBattleChara member, uint actionId, float landsIn, uint healId)
	{
		if (!_freed.Add((member.GameObjectId, actionId)))
		{
			return;
		}

		DefenseTrace.Line($"last-resort heal freed: {NameOf(healId)} for {member.Name.TextValue} at {member.GetActualHealthRatio():P0},"
			+ $" {NameOf(actionId)} #{actionId} unlisted, reaches {member.Name.TextValue} in {landsIn:F1} s, size unmeasured");
	}

	/// <summary>A new area: what was learned about its hits does not hold elsewhere.</summary>
	internal static void AreaChanged()
	{
		Clear();
		_underestimated.Clear();
		_coverFailed.Clear();
	}

	/// <summary>
	/// Seconds until <paramref name="member"/>'s raise protection would end by itself; zero when he was not raised within
	/// it. Kept after an early attack of his ended the status, not after another action.
	/// </summary>
	internal static float RaiseWindowLeft(IBattleChara member)
	{
		return member != null && _raiseWindowEnds.TryGetValue(member.GameObjectId, out var end)
			? Math.Max(0f, (float)(end - DateTime.UtcNow).TotalSeconds)
			: 0f;
	}

	/// <summary>Whether a hit by <paramref name="actionId"/> left a member near death in this area although its figure said otherwise.</summary>
	internal static bool IsUnderestimated(uint actionId) => _underestimated.Contains(actionId);

	/// <summary>Whether the cheaper heal held back the last resort <paramref name="healId"/> in this area and the member still came near death.</summary>
	internal static bool CoverFailed(uint healId) => _coverFailed.Contains(healId);

	/// <summary>
	/// The last-resort heal <paramref name="healId"/> was held back for <paramref name="member"/> because the cheaper heal the
	/// job has ready covers <paramref name="cover"/> of his maximum HP against <paramref name="shortfall"/>. Scored when a
	/// heal GCD begun now would have landed, plus a GCD; written once per member while it stands.
	/// </summary>
	internal static void NoteCovered(IBattleChara member, uint healId, float cover, float shortfall)
	{
		var key = (member.GameObjectId, 0u);
		if (_holds.ContainsKey(key))
		{
			return;
		}

		_holds[key] = new Hold(0, DateTime.UtcNow.AddSeconds(DataCenter.DefaultGCDRemain + DataCenter.DefaultGCDTotal), healId);
		DefenseTrace.Line($"last-resort heal covered: {NameOf(healId)} for {member.Name.TextValue} at {member.GetActualHealthRatio():P0},"
			+ $" the cheaper heal covers {cover:P0} of {shortfall:P0} missing");
	}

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

		_holds[key] = new Hold(actionId, DateTime.UtcNow.AddSeconds(landsIn), healId);
		DefenseTrace.Line($"last-resort heal held: {NameOf(healId)} for {member.Name.TextValue} at {member.GetActualHealthRatio():P0},"
			+ $" {NameOf(actionId)} #{actionId} in {landsIn:F1} s measured survivable");
	}

	/// <summary>
	/// Judges each held-back last-resort heal from its hit's landing until a GCD later: if the member is dead or near
	/// death (after combat only dead counts), its action counts as underestimated, or the cheaper heal as failed cover,
	/// for this area. Drops every judged hold.
	/// </summary>
	private static void ScoreHolds(DateTime now, IReadOnlyList<IBattleChara> party, bool ended)
	{
		if (_holds.Count == 0)
		{
			return;
		}

		// From the landing until a GCD after it: the hit has been counted against his health, and the heals the rule left him
		// had their turn. Near death at any frame in between fails the hold.
		var grace = TimeSpan.FromSeconds(DataCenter.DefaultGCDTotal);
		_scored.Clear();
		foreach (var (key, hold) in _holds)
		{
			if (now < hold.LandsAt)
			{
				continue;
			}

			var over = now >= hold.LandsAt + grace;
			IBattleChara? member = null;
			for (var i = 0; i < party.Count; i++)
			{
				if (party[i]?.GameObjectId == key.Member)
				{
					member = party[i];
					break;
				}
			}

			// Out of combat no hit follows: only death counts then.
			if (member == null || (!member.IsDead && (ended || !member.StandsNearDeath())))
			{
				if (over || member == null)
				{
					_scored.Add(key);
				}

				continue;
			}

			_scored.Add(key);

			if (hold.ActionId == 0)
			{
				_ = _coverFailed.Add(hold.HealId);
				DefenseTrace.Line($"last-resort heal cover failed: {member.Name.TextValue}"
					+ $" {(member.IsDead ? "dead" : $"at {member.GetReportedEffectiveHpPercent() / 100f:P0}")} without {NameOf(hold.HealId)};"
					+ " the cheaper heal counts no more in this area");
				continue;
			}

			_ = _underestimated.Add(hold.ActionId);
			DefenseTrace.Line($"last-resort heal hold underestimated: {NameOf(hold.ActionId)} #{hold.ActionId} left {member.Name.TextValue}"
				+ $" {(member.IsDead ? "dead" : $"at {member.GetReportedEffectiveHpPercent() / 100f:P0}")} without {NameOf(hold.HealId)};"
				+ " it counts as unmeasured in this area");
		}

		foreach (var key in _scored)
		{
			_ = _holds.Remove(key);
		}
	}

	private static string NameOf(uint actionId)
		=> Service.GetSheet<Action>().GetRowOrDefault(actionId)?.Name.ToString() ?? "?";
}
