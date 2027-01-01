namespace RotationSolver.Engine.Actions;

public readonly partial struct ActionCooldownInfo
{
	/// <summary>
	/// True while one charge stands ready within seconds from now; a negative span asks for now. WillHaveOneCharge
	/// counts from the next GCD, so a span that counts from now would add the rest of the GCD twice there. False while
	/// DowntimeHold keeps the action back for longer than that span.
	/// </summary>
	/// <param name="seconds">Seconds from now; a negative span asks for now.</param>
	internal bool ReadyWithin(float seconds)
	{
		return WillHaveOneCharge(Math.Max(0f, seconds) - DataCenter.DefaultGCDRemain);
	}

	/// <summary>
	/// Concept 03, "Bodenaktionen und Notfallheilungen erst, wenn sie ganz bereit sind" (A1717): whether one charge is back to
	/// the full, which <see cref="HasOneCharge"/> reports half a second early, as the game does for its queue. What goes out
	/// through UseActionLocation is not queued, and the server refuses it in that half second ("Not yet ready.", 582).
	/// </summary>
	internal unsafe bool ChargeReturned
	{
		get
		{
			var detail = CoolDownDetail;
			return detail == null || !detail->IsActive || detail->Elapsed >= Math.Min(detail->Total / FullCharges, RecastTimeOneChargeRaw);
		}
	}

	/// <summary>
	/// The part of <see cref="CooldownCheck"/> that refused last, as a fixed string <c>Cooldown:&lt;part&gt;</c>, for the reason
	/// <c>CanUse</c> reports (concept 03, "Bereit, aber nicht genutzt", A855): the animation lock after every action, no
	/// charge, charges kept for later and the recast itself all read "Cooldown" before, and the trace line of a cooldown
	/// that stood ready could not tell a lock of a frame from a hold of a minute. Game thread, like the check.
	/// </summary>
	internal static string CooldownRefusal { get; private set; } = "Cooldown";

	// Set at the start of CooldownCheck and by each named refusal.

	// Seconds until every charge the player's synced level has is back. The game's recast also counts the charges of the levels
	// above it, which never come there; with them a charge ready since long reads as one still missing.
	private float RemainToFull => RecastTimeRemain - ((FullCharges - MaxCharges) * RecastTimeOneChargeRaw);

	/// <summary>
	/// Records which part of the cooldown check refused, for the reason CanUse reports, and always returns false.
	/// </summary>
	private static bool RefuseCooldown(string part)
	{
		CooldownRefusal = part;
		return false;
	}

	private static readonly System.Collections.Concurrent.ConcurrentDictionary<uint, float> _fightEndTraced = new();

	/// <summary>
	/// Concept 03, "F · Über den Augenblick hinaus", K2 (A916): charges kept for later go when the boss - the last enemy in
	/// range - dies by its corrected time to kill before they would cap and before the own damage buff opens another window (A1467); kept, they
	/// would be lost with the fight. Not for friendly actions whose last charge waits for danger, nor for any movement action,
	/// damaging dashes included: their kept charge is the way to the next pack, and a boss halfway through a duty is not its
	/// end. An attack on several enemies keeps its charge too while another fight follows (A1761): on three enemies of the
	/// next pack it brings more than twice what it brings on the boss. The boss is the enemy RSR attacks, not the game's target, which for a healer is often a member.
	/// </summary>
	private bool FightEndsBeforeKeptChargesGo()
	{
		if ((_action.Setting.IsFriendly && !_action.Setting.RaisesOwnDamage) || _action.Setting.SpecialType != SpecialActionType.None
			|| (!_action.Setting.IsFriendly && !_action.TargetInfo.IsSingleTarget && !DataCenter.NoFightFollowsInThisDuty)
			|| CustomRotation.NumberOfHostilesInRange > 1 || DataCenter.HostileTarget is not { } target || !target.IsBossFromTTK())
		{
			return false;
		}

		var ttk = target.GetCorrectedTTK();
		if (float.IsNaN(ttk) || ttk >= RemainToFull || OwnWindows.OpensBefore(ttk, out var burstIn))
		{
			return false;
		}

		// A rotation keeps charges for its own damage buff; without one at this level, for the burst its clock measures.
		if (float.IsNaN(burstIn))
		{
			burstIn = CustomRotation.TinctureClock.SecondsToNext;
			if (ttk >= burstIn)
			{
				return false;
			}
		}

		var id = _action.Info.AdjustedID;
		var fight = DataCenter.CombatTimeRaw;
		if (!_fightEndTraced.TryGetValue(id, out var tracedAt) || fight < tracedAt)
		{
			_fightEndTraced[id] = fight;
			DefenseTrace.Line($"fight end: {_action.Info.Name} charges released - the boss falls in {ttk:F1} s, before they cap "
				+ $"in {RemainToFull:F1} s and before the burst ({(float.IsNaN(burstIn) ? "unknown" : $"{burstIn:F0} s")})");
		}

		return true;
	}
}
