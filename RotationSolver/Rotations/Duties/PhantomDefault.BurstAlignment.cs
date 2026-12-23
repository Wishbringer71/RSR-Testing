namespace RotationSolver.Rotations.Duties;

/// <summary>
/// Concept 03, "Der Burst des Jobs als Uhr" (A885): Phantom Aim waits
/// for the job's next burst when waiting costs no use over the rest of the fight.
/// </summary>
public sealed partial class PhantomDefault
{
	[RotationConfig(CombatType.PvE, Name = "Hold Phantom Aim for your burst while that costs no use in the fight",
		Tooltip = "In a fight: Phantom Aim waits for your job's next burst when the time your target has left "
			+ "gives the same number of Aims either way.\nOff: Aim goes whenever it is ready.")]
	public bool AimWaitsForBurst { get; set; } = true;

	// The bursts as a buff of Phantom Aim's length sees them: a new one after a gap longer than Aim lasts.
	private static readonly BurstClock AimClock = new(() => DefensiveValues.DurationOf((uint)ActionID.PhantomAimPvE));

	// The hold written in this fight: the pull it began in, its combat second and the wait it expected.
	private bool _aimHoldWritten;
	private float _aimHoldPull;
	private float _aimHoldAt;
	private float _aimHoldWait;

	/// <summary>
	/// Whether a ready Phantom Aim waits for the burst: not in a burst now, the next one due in w s by the measured
	/// cadence, and waiting costs no use that runs in full before the hostile target falls
	/// (<see cref="CustomRotation.HoldCostsFullUse"/>). Then every use lands in a burst and none is lost. With further enemies in
	/// range or no measured time to kill it waits too: the fight goes on after the target, or its end is unknown.
	/// </summary>
	private bool HoldsAimForBurst()
	{
		if (_aimHoldWritten && DataCenter.LastPullSeconds != _aimHoldPull)
		{
			_aimHoldWritten = false;
			DefenseTrace.Line($"phantom aim: hold ended with the fight, {DataCenter.LastPullSeconds - _aimHoldAt:F0} s after it began,"
				+ $" with the burst due {_aimHoldWait:F1} s after it");
		}

		if (!AimWaitsForBurst || BurstClock.InBurstNow)
		{
			_aimHoldWritten = false;
			return false;
		}

		var wait = AimClock.SecondsToNext;
		if (float.IsNaN(wait) || wait <= 0f || CustomRotation.HoldCostsFullUse(PhantomAimPvE, wait, DefensiveValues.DurationOf((uint)ActionID.PhantomAimPvE)))
		{
			// Released (or never held): Aim goes now, and a later hold in this fight writes its own line.
			_aimHoldWritten = false;
			return false;
		}

		if (!_aimHoldWritten)
		{
			_aimHoldWritten = true;
			_aimHoldPull = DataCenter.LastPullSeconds;
			_aimHoldAt = DataCenter.CombatTimeRaw;
			_aimHoldWait = wait;
			var remaining = HostileTarget?.GetCorrectedTTK() ?? float.NaN;
			var fight = float.IsNaN(remaining) ? "fight end not measured" : $"fight {remaining:F0} s left";
			DefenseTrace.Line($"phantom aim: held for the burst in {wait:F1} s | {fight} | cadence {AimClock.Cadence:F0} s"
				+ $" | {DataCenter.Job}");
		}

		return true;
	}

	// A1293 (concept 03, "Die Uhr für die Phantom-Angriffe"): since when the job's own burst window stands open, in this
	// pull; NaN while it is closed.
	private float _windowOpenSince = float.NaN;
	private float _windowPull;
	private bool _attackHoldWritten;

	/// <summary>
	/// Whether the job's own window (<see cref="CustomRotation.IsBursting"/>) is a burst: open for no longer than a tincture
	/// lasts. Upstream's own version always answers yes, and several jobs name a buff they never let fall.
	/// </summary>
	private bool OwnWindowIsShort => !float.IsNaN(_windowOpenSince)
		&& DataCenter.CombatTimeRaw - _windowOpenSince <= CustomRotation.TinctureSeconds();

	/// <summary>
	/// Under "Save Phantom Attacks": the job's own window is closed. Notes since when it stands open, so it is asked on
	/// every pass over the attacks.
	/// </summary>
	private bool HoldForOwnWindow()
	{
		if (!InBurstWindow())
		{
			_windowOpenSince = float.NaN;
		}
		else if (float.IsNaN(_windowOpenSince) || DataCenter.LastPullSeconds != _windowPull)
		{
			_windowOpenSince = DataCenter.CombatTimeRaw;
			_windowPull = DataCenter.LastPullSeconds;
		}

		return ShouldHoldBurst();
	}

	/// <summary>
	/// Under "Save Phantom Attacks", for a job whose window is no burst: <paramref name="attack"/> waits for the burst the
	/// clock expects (a gap as long as a tincture lasts) when it loses no use over the time the target has left -
	/// ⌊R/r⌋ = ⌊(R − w)/r⌋ with r its recast. Each attack is judged by itself.
	/// </summary>
	private bool WaitsForBurst(IBaseAction attack)
	{
		if (!SaveForBurstWindow || !InCombat || OwnWindowIsShort || BurstClock.InBurstNow)
		{
			_attackHoldWritten = false;
			return false;
		}

		var wait = CustomRotation.TinctureClock.SecondsToNext;
		var remaining = HostileTarget?.GetCorrectedTTK() ?? float.NaN;
		var recast = attack.Cooldown.RecastTimeOneChargeRaw;
		if (float.IsNaN(wait) || wait <= 0f || float.IsNaN(remaining) || wait > remaining || recast <= 0f
			|| MathF.Floor((remaining - wait) / recast) < MathF.Floor(remaining / recast))
		{
			return false;
		}

		if (!_attackHoldWritten)
		{
			_attackHoldWritten = true;
			DefenseTrace.Line($"phantom attacks: held for the burst in {wait:F1} s | {(ActionID)attack.ID} | fight {remaining:F0} s left | {DataCenter.Job}");
		}

		return true;
	}

	/// <summary>
	/// The player's own Blazing Spellblade buff ends within the refresh the action asks of its target's debuff. Another
	/// Mystic Knight's debuff on the target does not stand for it (concept 03, "Phantom-Debuffs, die ein anderer schon hält").
	/// </summary>
	private bool OwnBlazingEnds => MysticKnightLevel > 0
		&& StatusHelper.PlayerWillStatusEndGCD(BlazingSpellbladePvE.Config.StatusRefreshGcdCount, 0, true, StatusID.BlazingSpellblade);
}
