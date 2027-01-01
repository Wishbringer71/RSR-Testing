using System.ComponentModel;

namespace RotationSolver.Rotations.Healer.WhiteMage;

public sealed partial class WHM_Reborn : WhiteMageRotation
{
	protected override bool ProtectiveAbility(IAction nextGCD, out IAction? act)
	{
		// The bell into a series already hitting, or just before its first hit when a cast announces it: every further
		// hit of it triggers the bell (A349, A365).
		// Only into a series heavy enough to take the party under the area threshold (concept 08, "Die Menge der Serie").
		if (LiturgyOnSeries && LiturgyTriggersLeft > 0
			&& LiturgyOfTheBellPvE.CanUse(out act, skipAoeCheck: true) && HitSeries.CallsForPartyHeal(out var why))
		{
			DefenseTrace.Decision($"bell into a hit series, {why}", act);
			return true;
		}

		return base.ProtectiveAbility(nextGCD, out act);
	}

	protected override bool BurstMedicineWindow => HasPresenceOfMind || (!Presses(PresenceOfMindPvE) && GroupBurstWindow);

	/// <summary>
	/// What goes in place of a lily heal the heal path just chose. In full bloom Afflatus Misery goes first and the lily a GCD later, which keeps its
	/// blood lily: that lands about when a Cure II begun now would. Nobody waits who is in the critical class or whom an
	/// announced hit would put there first, or whom the player ordered healed, nor where Misery finds no target (concept 01,
	/// "Eine Lilie bei voller Blutlilie", A1852, A1863).
	/// </summary>
	private void MiseryBeforeLily(ref IAction? act)
	{
		if (BloodLily >= AfflatusMiseryPvE.Action.PrimaryCostValue && IBaseAction.CriticalHealTargets == null
			&& !DataCenter.CommandStatus.HasFlag(AutoStatus.HealSingleSpell) && !DataCenter.CommandStatus.HasFlag(AutoStatus.HealAreaSpell)
			&& AfflatusMiseryPvE.CanUse(out var misery, skipAoeCheck: true)
			&& !(act is IBaseAction lily && LaterHealComesTooLate(lily)))
		{
			act = misery;
		}
	}

	/// <summary>No GCD method spends the Swiftcast kept for a raise, while the option for it is on.</summary>
	private bool SwiftRaisePending => SwiftLogic && RunningSwiftKeptForRaise;

	/// <summary>The target falls before Presence of Mind is back, so no window comes that Afflatus Misery could wait for
	/// (concept 01, "Afflatus Misery am Ende eines Kampfs", A1298). False while no time to kill is measured.</summary>
	private bool NoBurstWindowLeft =>
		HostileTarget is { } target && target.GetTTK() < PresenceOfMindPvE.Cooldown.RecastTimeRemainOneCharge;

	/// <summary>Thin Air for the raise that follows: where it costs the raise no time, or where the MP do not pay for this
	/// raise and another one - then the charge is worth the animation lock the raise comes later by (concept 11, "Thin Air vor
	/// der Wiederbelebung, wo es ihr keine Zeit nimmt", A1617).</summary>
	private bool ThinAirAheadOfRaise(IAction nextGCD) =>
		!RaiseYieldsTo(nextGCD) && (LeavesRaiseItsTime(ThinAirPvE) || CurrentMp < RaisePvE.Info.MPNeed + ActionBasicInfo.RaiseReserve(RaisePvE));

	[RotationDesc(ActionID.AetherialShiftPvE)]
	protected override bool MoveForwardAbility(IAction nextGCD, out IAction? act)
	{
		if (AetherialShiftPvE.CanUse(out act))
		{
			return true;
		}

		return base.MoveForwardAbility(nextGCD, out act);
	}

	/// <summary>
	/// MP has fallen to where Lucid Dreaming would be cast, and Lucid cannot answer it: it is on
	/// cooldown, not yet learned, or switched off. Thin Air is then the only MP relief left, which is
	/// what ThinAirOnMpPressureOnly reserves it for. The threshold is Lucid's own configured one
	/// rather than a second value, so both sides of the decision read the same number.
	/// </summary>
	private bool UnderMpPressure =>
		CurrentMp < Service.Config.LucidDreamingMpThreshold
		&& (!LucidDreamingPvE.EnoughLevel || !LucidDreamingPvE.IsEnabled
			|| LucidDreamingPvE.Cooldown.IsCoolingDown);

	/// <summary>
	/// Proactive wall-to-wall sustain: keep Regen up on the tank as they commit to a pull. Called from
	/// GeneralGCD, HealSingleGCD and HealAreaGCD alike - the outer dispatch reaches the two heal methods
	/// first, so a raised heal-need flag would otherwise starve the check in GeneralGCD for a whole
	/// pull. Never fires at or below <see cref="RegenHeal"/>, leaving a genuine emergency to Cure II /
	/// Cure. The rule itself is the healers' shared one, TryPullUpkeepOnTank.
	/// </summary>
	private bool TrySustainRegenOnTank(out IAction? act)
	{
		act = null;
		return UsePreRegen
			&& TryPullUpkeepOnTank(RegenPvE, PreRegenMinHostiles, PreRegenMinWallToWallHostiles,
				RegenHeal, RaisePvE, null, out act);
	}

	/// <summary>
	/// Whether this GCD should go to something other than Holy because the stun of the last one outlasts the
	/// landing of the next.
	/// </summary>
	/// <remarks>
	/// A stun from Holy lasts four seconds and its recast is two and a half. A second Holy cast straight away hits
	/// part of the pack before the first stun has landed there (it lands 2.1 to 2.9 s after the hit): on those enemies
	/// it runs alongside the first and uses up one of three stuns; on the others it does nothing. Another spell in
	/// between puts the second stun after the first: 7.8 instead of 7.0 s per enemy at a 2.5 s recast (28 logs,
	/// concept 08, A1285; .github/scripts/audit/stun_coverage.py).
	///
	/// The question is whether a Holy started now would land while the last one's stun still runs.
	/// Holy has a cast time and its stun comes a measured while after the cast lands (StunWatch), so the
	/// running stun is compared with the time to the next one, not with zero: after the 2s application the next cast lands after the stun
	/// anyway, and holding there would spend a GCD for nothing. That yields exactly one GCD per pull.
	///
	/// The stun of a Holy that has just finished casting may not be in the enemies' status lists yet
	/// when the next GCD is chosen - the next GCD is free one second after the cast lands (cast 1.5 s,
	/// recast 2.5 s; 0.8 s under Presence of Mind), and the lists can lag behind that. StunWatch knows it from the effect set, at the length the halving gives
	/// that application, and knows the enemies the cast found immune. Until A272 an enemy that was
	/// neither stunned nor carrying a resistance status counted as about to receive a full four
	/// seconds; the game shows no such status for the halving, so every pack that could no longer be
	/// stunned held the next Holy all the same (trace of 04-10 October: 134 of 180 decisions).
	///
	/// Nothing else is weighed. The held GCD goes to a DoT where one is due and to Glare otherwise;
	/// the damage lost is not set against the stun, because keeping the party alive ranks above
	/// dealing damage. Whether Holy is worth casting at all stays with Holy's own area check. The one
	/// condition above every hold applies here too: once nothing in the radius can be stunned any
	/// more, there is nothing to stretch. Only stuns that Holy put on are read: a longer one of a tank on a single
	/// enemy would hold Holy while the rest of the pack already moves again.
	/// </remarks>
	private bool ShouldStretchHolyStun()
	{
		if (!StretchHolyStun)
		{
			return false;
		}

		// "Between the first and the second Holy": only the GCD right after a Holy is held. After the
		// spell in between, the next Holy goes out whatever is running.
		if (!IsLastGCD(true, HolyPvE, HolyIiiPvE))
		{
			return false;
		}

		var holy = HolyIiiPvE.EnoughLevel ? HolyIiiPvE : HolyPvE;
		var radius = holy.Info.EffectRange;
		var stunLasts = LongestHolyStunInRadius(radius, out var application);
		var lands = WeaponRemain + ((ActionID)holy.ID).GetCastTime() + StunWatch.LandingDelay(holy.ID);

		// Each outcome is written to DefenseTrace.log with its reason: a second Holy went out at once,
		// and which case let it through is not readable from the code.
		if (stunLasts <= 0)
		{
			TraceStretch("not held: the last Holy stunned nothing in its radius");
			return false;
		}

		if (stunLasts <= lands)
		{
			TraceStretch($"not held: the stun ends in {stunLasts:F1}s, before the stun of a Holy cast now lands in {lands:F1}s");
			return false;
		}

		TraceStretch($"held: the stun runs {stunLasts:F1}s (application {application}), that of a Holy cast now would land inside it in {lands:F1}s");
		return true;
	}

	/// <summary>
	/// The longest stun of a Holy still running on a hostile inside the radius, including one that has hit and
	/// not landed yet (<see cref="StunWatch.StunLeftBy"/>).
	/// </summary>
	/// <param name="radius">How far around the player hostiles are counted, in yalms.</param>
	/// <param name="application">Which application of a stun the longest one is, zero when unknown.</param>
	private float LongestHolyStunInRadius(float radius, out int application)
	{
		application = 0;
		var longest = 0f;
		var hostiles = DataCenter.AllHostileTargets;
		if (hostiles == null)
		{
			return 0f;
		}

		for (int i = 0, n = hostiles.Count; i < n; i++)
		{
			var hostile = hostiles[i];
			if (hostile == null || hostile.DistanceToPlayer() > radius)
			{
				continue;
			}

			var left = StunWatch.StunLeftBy(hostile, HolyPvE.ID, HolyIiiPvE.ID);
			if (left > longest)
			{
				longest = left;
				application = StunWatch.Applications(hostile);
			}
		}

		return longest;
	}

	// The GCD path asks every frame; a line is written when the outcome changes or once a GCD has passed.
	// The outcome is compared without its figures: compared with them, every frame read as a change, and
	// the trace of 16.10.2026 holds about ten such lines a second, over half the file (A297).
	private void TraceStretch(string outcome)
	{
		var now = DateTime.UtcNow;
		var kind = StretchFigures.Replace(outcome, "#");
		if (kind == _lastStretchTrace && (now - _lastStretchTraceAt).TotalSeconds < DataCenter.DefaultGCDTotal)
		{
			return;
		}

		_lastStretchTrace = kind;
		_lastStretchTraceAt = now;
		DefenseTrace.Line("White Mage, Holy stretch " + outcome);
	}

	/// <summary>
	/// The due damage over time ahead of Holy, where it brings more than Holy on everything in its radius - and only while
	/// no enemy there can be stunned any more: a stun still to land is protection and goes first (concept 08, "Aktionen mit
	/// doppelter Wirkung", A1288).
	/// </summary>
	private bool DotGoesBeforeHoly(out IAction? act)
	{
		act = null;
		var holy = HolyIiiPvE.EnoughLevel ? HolyIiiPvE : HolyPvE;
		SurveyStuns(holy.Info.EffectRange, out _, out var headroom);
		var dot = DiaPvE.EnoughLevel ? DiaPvE : AeroIiPvE.EnoughLevel ? AeroIiPvE : AeroPvE;
		return !headroom && DotPlanner.BeatsArea(dot, holy) && dot.CanUse(out act);
	}
}
