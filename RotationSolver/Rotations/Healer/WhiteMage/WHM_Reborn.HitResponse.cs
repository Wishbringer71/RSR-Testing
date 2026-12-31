using System.ComponentModel;

namespace RotationSolver.Rotations.Healer.WhiteMage;

public sealed partial class WHM_Reborn : WhiteMageRotation
{
	/// <summary>
	/// Whether Holy has to wait because a stronger mitigation is already carrying the pull, so the
	/// stun is worth less now than later.
	/// </summary>
	/// <remarks>
	/// The third of the three timings in concept 08: a non-Holy GCD is inserted when it has value of
	/// its own and the stun is not lost by it - because it still runs, because it no longer works,
	/// or because a stronger mitigation is carrying right now. The first two were implemented, this
	/// one was not, while the same document listed the hold as done.
	///
	/// Arm's Length applies Slow +20% to every physical attacker for 15s, and the slow raises
	/// auto-attack delay, which is where trash damage comes from - the same order as Rampart. While
	/// that runs, the stream is already thinned, and spending one of the pull's three stun
	/// applications on it burns a budget that is gone for good: 4s, then 2s, then 1s, then immunity.
	///
	/// The measure is a head count over Holy's own radius, in two halves:
	/// **more than half** the enemies in radius carry the slow, and at least
	/// <see cref="HoldHolyMinSlowedHostiles"/> of them do. The share says the stream as a whole is
	/// thinned rather than one straggler being clipped; the floor keeps a two-enemy remnant from
	/// satisfying the share by arithmetic alone.
	///
	/// The measure this replaced was total enemy output against AoeCount * 100 - the area rule
	/// restated in the unit mitigations are expressed in. It measured output instead of the stream,
	/// and in play it did nothing: its own documentation noted that it "only ever bites at exactly AoeCount
	/// enemies", because one body beyond that carries at least 80 on its own and clears the
	/// threshold however many are slowed. A wall-to-wall pull always holds more enemies than the
	/// cast needs, so the hold never fired there - which is exactly what play showed, Holy
	/// going out into a slow that had caught almost every enemy. Five enemies with four slowed came
	/// to 432 against a threshold of 300.
	///
	/// What that shows is not a wrong number but a wrong question. Output asks "is this pull still
	/// worth an area cast", and the answer is yes almost always; the rule has to ask "is the stream
	/// already being handled", and that is a share, not a sum.
	///
	/// Its earlier forms measured the wrong set rather than the wrong quantity: the first borrowed
	/// DRK_Reborn.PackSlowed's share rule, which weighs the stream reaching the tank over job range
	/// instead of what this cast would hit; the next asked for a bare majority with no floor; the
	/// next counted the enemies the slow had not reached.
	///
	/// Held for as long as the condition stands, and no longer. A held GCD falls
	/// through to the DoTs while any enemy lacks one and to Glare after that. This rule used to carry
	/// the stun-stretch rule's replacement guarantee as well, releasing Holy as soon as no DoT was
	/// left to place. That guarantee belongs to the stretch, which needs exactly one inserted GCD; a
	/// slow lasts many. Carried over, it ended every hold after one DoT per enemy while the pack was
	/// still slowed - observed: held after Arm's Length, then Holy again (A178).
	/// </remarks>
	private bool ShouldHoldHolyWhilePackSlowed()
	{
		if (!HoldHolyWhilePackSlowed)
		{
			return HoldForSlow("off", false);
		}

		var holy = HolyIiiPvE.EnoughLevel ? HolyIiiPvE : HolyPvE;
		var radius = holy.Info.EffectRange;

		// Counted at the moment the stun would land, not now: it comes more than two seconds after the cast
		// ends, so a Holy begun in the slow's last seconds stuns right behind it (concept 08, A1267).
		// And only enemies that outlive the slow by the stuns they still take: a pack that dies in it is never stunned at all
		// (measured in 50 slowed packs: half the enemies were dead 20 s after the slow began, A1658).
		var inRange = SurveyStunnableAfter(radius, StatusHelper.SlowStatus, HolyStunLandsIn(holy),
			DefensiveValues.DurationOf(holy.ID), out var slowed);

		// Nothing in radius says nothing at all - not "no slow".
		if (inRange == 0 || slowed < HoldHolyMinSlowedHostiles)
		{
			return HoldForSlow("not held - too few slowed in radius that outlive the slow", false);
		}

		// Strictly more than half, so a slow on exactly half the pack is not enough: 3 of 5 holds,
		// 3 of 6 does not, 4 of 6 does.
		if (slowed * 2 <= inRange)
		{
			return HoldForSlow("not held - half or fewer slowed in radius that outlive the slow", false);
		}

		// The condition on every hold: only suspend Holy while some enemy in radius can be stunned once
		// more. Holding keeps a stun for a moment when the stream is not already thinned; once every
		// chain is used up there is nothing left to keep, and yielding the GCD trades an area cast for
		// a single-target dot without buying anything at all.
		SurveyStuns(radius, out _, out var headroom);
		if (!headroom)
		{
			return HoldForSlow("released - nothing in radius can be stunned any more", false);
		}

		// And only while what is left is still manageable. The share says the stream is being
		// throttled; it does not say the remainder can be healed through. Holding the stun back
		// while somebody is going down stretches a throttle the party does not survive long enough
		// to benefit from.
		//
		// Manageable is measured, not set (A95): neither a set figure of enemy output nor a head count
		// of enemies is the question. A nine-enemy pull that the healing is keeping up with is
		// exactly where stretching the throttle pays, and a three-enemy pull that is killing the
		// tank is exactly where it does not. What decides is whether anyone actually falls inside
		// the GCD this hold costs, which the health trend answers per member.
		//
		// Nobody falling reads as NaN, and NaN is no death in sight rather than a short time, so a
		// party being held steady never trips this however large the pack.
		if (ObjectHelper.AnyPartyMemberFallingWithinHealWindow())
		{
			return HoldForSlow("released - a party member is falling", false);
		}

		// The old sum is kept as an optional ceiling for whoever wants one, and defaults to off.
		// Removing the setting outright would discard a value already stored in user configuration;
		// a default above zero would keep deciding on a figure nobody measured.
		if (HoldHolyMaxHostileOutput > 0)
		{
			_ = SurveyHostileOutput(radius, out var output);
			if (output > HoldHolyMaxHostileOutput)
			{
				return HoldForSlow("released - enemy output above \"Extra cap on total enemy output\"", false);
			}
		}

		return HoldForSlow("held - pack slowed", true);
	}

	/// <summary>
	/// Whether the second press of Liturgy of the Bell waits: more hits of a learned series are to come, and each heals with
	/// its stack for twice what the press gives for it (concept 08, "Der zweite Druck wartet", A1663). Not while a member is
	/// in the critical class or falling before a heal reaches him.
	/// </summary>
	/// <remarks>Ends by itself: a series whose next hit stays away longer than its learned gap is over, and the press goes.</remarks>
	private bool SecondPressWaits()
	{
		var left = LiturgyTriggersLeft;
		var waits = left > 0 && !DataCenter.AnyMemberCritical() && !ObjectHelper.AnyPartyMemberFallingWithinHealWindow();
		if (waits && !_secondPressWaits)
		{
			DefenseTrace.Line($"second press of the bell waits: {left} trigger(s) of the series to come");
		}

		_secondPressWaits = waits;
		return waits;
	}

	private bool _secondPressWaits;

	// The time until a Holy begun with the next GCD has its stun on the enemies: the GCD, the cast, and the delay the
	// session has measured between the hit and the stun.
	private static float HolyStunLandsIn(IBaseAction holy) => holy.Info.NeededStatusMargin + StunWatch.LandingDelay(holy.ID);

	// Asked every frame; the trace gets a line when a hold begins, when it ends and why, and when something other than the
	// slow itself releases Holy into a slowed pack - the cap above all, which no other line shows. An answer that swings
	// back within a GCD writes nothing, or a member on the edge of falling would fill the trace.
	private bool HoldForSlow(string outcome, bool hold)
	{
		if (outcome != _holySlowHold)
		{
			var now = DateTime.UtcNow;
			if ((hold || _holdsForSlow || outcome.StartsWith("released", StringComparison.Ordinal)) && outcome != _slowTraced
				&& (outcome != _slowTracedBefore || (now - _slowTracedAt).TotalSeconds > DataCenter.DefaultGCDTotal))
			{
				DefenseTrace.Line("White Mage, Holy and the slow: " + outcome);
				(_slowTracedBefore, _slowTraced, _slowTracedAt) = (_slowTraced, outcome, now);
			}

			_holySlowHold = outcome;
		}

		_holdsForSlow = hold;
		return hold;
	}

	private bool _holdsForSlow;
	private string? _slowTraced;
	private string? _slowTracedBefore;
	private DateTime _slowTracedAt;

	/// <inheritdoc/>
	public override void DisplayRotationStatus()
	{
		ImGui.Text("Holy while the pack is slowed: " + _holySlowHold);
	}

	/// <summary>
	/// Whether Holy has to wait because its stun would strand a barrier that pays off only when it
	/// is spent in full.
	/// </summary>
	/// <remarks>
	/// The Blackest Night grants Dark Arts only when its barrier - 25% of maximum HP over 7s - is
	/// absorbed completely (action 7393), and nothing at all when it is not. Stopping the damage
	/// stream for four of those seven seconds is therefore not a saving but a double loss: the
	/// barrier expires unspent, and the stun budget - about seven seconds per pull before the
	/// enemies turn immune - is gone with it. What the stun prevents does not buy that back, because
	/// in a wall-to-wall pull the damage it stops is the damage the barrier was absorbing anyway, on
	/// the same target: the enemies are on the tank, which is who holds the barrier.
	///
	/// This does not wait on the dark knight's rule, which holds the barrier back while a group stun
	/// runs. Both states expire on their own - the stun after four seconds, the barrier after seven
	/// - so neither side can hold the other indefinitely. They yield to whichever landed first, and
	/// when neither is up both simply go.
	///
	/// Limits keep the cost bounded, and the cost is real: Holy is the only area spell this job
	/// has, so a held GCD falls through to single-target damage. Once every enemy in radius is
	/// immune the cast can no longer interrupt anything and goes out normally, which ends the hold
	/// for the rest of the pull; and a barrier that is over before this cast lands is not worth
	/// waiting for.
	///
	/// Another is danger: the hold ends while a member is about to fall before a heal arrives.
	///
	/// The last is the tank role. The barrier can sit on anyone - the action reads "self or
	/// target party member", and the dark knight's party branch aims it at the lowest HP - but the
	/// case this rule exists for is the one where the barrier and the stun protect the same person:
	/// the pull is on the tank, so the damage is too. On a damage dealer carrying the barrier, the
	/// stun is likelier to be what keeps them alive, and holding it back would trade a life for a
	/// resource.
	/// </remarks>
	private bool ShouldHoldHolyForBarrier()
	{
		// A stun is four seconds without any damage. While a member is about to fall before a heal arrives it is worth more
		// than the barrier's reward, as under the Slow.
		var due = HoldHolyForBlackestNight && BarrierOutlastsHolyStun();
		var falling = due && ObjectHelper.AnyPartyMemberFallingWithinHealWindow();
		var hold = due && !falling;
		if (hold != _holdsForBarrier)
		{
			DefenseTrace.Line("White Mage, Holy and The Blackest Night: "
				+ (hold ? "held - the barrier outlasts the landing of the stun" : falling ? "released - a party member is falling" : "free again"));
			_holdsForBarrier = hold;
		}

		return hold;
	}

	private bool _holdsForBarrier;

	/// <summary>
	/// True when a tank's full-absorb barrier will still stand when the next Holy's stun lands, with at least the
	/// configured number of enemies in Holy's radius, one of them still stunnable. Always false in a boss fight.
	/// </summary>
	private bool BarrierOutlastsHolyStun()
	{
		// Group pulls only: in a boss fight the rule does not apply.
		// There the damage arrives as scripted single hits that break the barrier on their own
		// whatever the stun does, so holding Holy would give up its damage for a reward that is not
		// at risk; with companions in the radius the boss's rank tells. Counted in Holy's radius, as the setting states: the stun reaches only what the
		// cast hits, and enemies beyond it are no pack whose stream it would cut.
		var holy = HolyIiiPvE.EnoughLevel ? HolyIiiPvE : HolyPvE;
		var inRadius = SurveyStuns(holy.Info.EffectRange, out _, out _, out var headroom);
		if (inRadius < StretchHolyMinHostiles || !headroom || DataCenter.BossInFight)
		{
			return false;
		}

		var party = PartyMembers;
		if (party == null)
		{
			return false;
		}

		var lands = HolyStunLandsIn(holy);
		foreach (var member in party)
		{
			if (member == null || !member.IsJobCategory(JobRole.Tank))
			{
				continue;
			}

			// isFromSelf false: the barrier belongs to the dark knight, not to this healer.
			if (member.HasStatus(false, StatusHelper.FullAbsorbRewardStatus)
				&& !member.WillStatusEnd(lands, false, StatusHelper.FullAbsorbRewardStatus))
			{
				return true;
			}
		}

		return false;
	}

	public override bool CanHealSingleSpell => base.CanHealSingleSpell && GcdHealsAllowed(GCDHeal);

	public override bool CanHealAreaSpell => base.CanHealAreaSpell && GcdHealsAllowed(GCDHeal);
}
