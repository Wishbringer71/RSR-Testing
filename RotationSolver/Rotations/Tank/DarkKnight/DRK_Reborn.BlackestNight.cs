using System.ComponentModel;

namespace RotationSolver.Rotations.Tank.DarkKnight;

public sealed partial class DRK_Reborn : DarkKnightRotation
{
	// The barrier breaks, and grants Dark Arts, only when it absorbs its share of maximum HP within its duration (effect
	// text: 25 % in 7 s). What the enemies striking the player now will take in that time answers whether this pull's
	// stream does that, after whatever mitigation already stood - which is what the barrier would meet (concept 10, A340,
	// A1430). Without a figure from the game it does not hold the barrier back.
	private bool StreamWouldBreakBarrier()
	{
		var share = DefensiveValues.For(TheBlackestNightPvE.ID).Barrier;
		var lasts = DefensiveValues.DurationOf(TheBlackestNightPvE.ID);
		return share <= 0f || lasts <= 0f || DataCenter.StreamAhead(lasts) >= share;
	}

	// The countdown press: at -3 s the barrier stands over the first seconds of the fight, and its cooldown ends before the
	// opener needs the weave (concept 10, "Opener und gespeicherte Stufen", A1430).
	private const float BarrierBeforePull = 3f;

	private bool _barrierOnSelf;

	private bool _darkArtsBeforeBarrier;

	private float _streamBeforeBarrier;

	private bool _barrierBeforeFight;

	// How long a stun stopped the pack under the standing barrier.
	private float _barrierStunned;

	private DateTime _barrierReadAt;

	private bool _openingRead;

	// Bosses whose blows on the player over the seconds a countdown barrier covers stayed below its share the last time:
	// there it runs out and costs an Edge of Shadow of the opener. Nothing says how hard a boss opens before he does, so
	// every fight reads it anew, with and without the barrier, and a harder opening takes him off again (A1430, A1627).
	private static readonly HashSet<uint> _openingTooWeak = [];

	// Without the stance the boss strikes the other tank, and the barrier runs out.
	/// <summary>
	/// True when The Blackest Night in the countdown pays: the tank stance is on, so the boss strikes the player, and
	/// this boss is not recorded as one whose opening blows stayed too weak to break the barrier.
	/// </summary>
	private static bool BarrierPaysInOpener => HasTankStance && !_openingTooWeak.Contains(DataCenter.StrongestEnemyName);

	// Not beside the plan while a tankbuster is aimed at another member the help would shield: the plan holds the player
	// through his hit without the barrier, and nothing says so of the other (concept 10, "Neben dem Plan geht die Barriere").
	private protected override IBaseAction? BarrierThatPaysForItself =>
		BlackestNightOnTankbusterTarget && HelpTankbusterTarget(TheBlackestNightPvE, out _) ? null : TheBlackestNightPvE;

	// Whether the player's own barrier broke: Dark Arts comes with the break, so it is read when the barrier goes. One
	// line per barrier in DefenseTrace.log, with the stream that came before it and the stun under it - the check on the
	// rules of this file, without anybody's reading as part of it.
	/// <summary>
	/// Follows each frame the player's Blackest Night and writes a trace line when it ends in combat, broken or not.
	/// Also reads the fight's opening blows, which records or clears the boss as too weak for a countdown barrier.
	/// </summary>
	protected override void UpdateInfo()
	{
		base.UpdateInfo();
		var on = Player != null && Player.HasStatus(true, StatusHelper.FullAbsorbRewardStatus);
		var lasts = DefensiveValues.DurationOf(TheBlackestNightPvE.ID);
		var now = DateTime.UtcNow;
		if (on && !_barrierOnSelf)
		{
			_darkArtsBeforeBarrier = HasDarkArts;
			_streamBeforeBarrier = DataCenter.StreamAhead(lasts);
			_barrierBeforeFight = !DataCenter.InCombat;
			_barrierStunned = 0f;
		}
		else if (on)
		{
			var inRange = SurveyLandedStuns(DataCenter.JobRange, out var stunned);
			if (IsGroupStun(stunned, inRange))
			{
				_barrierStunned += (float)(now - _barrierReadAt).TotalSeconds;
			}
		}
		else if (_barrierOnSelf && DataCenter.InCombat)
		{
			var broke = !_darkArtsBeforeBarrier && HasDarkArts;
			if (_barrierBeforeFight && broke)
			{
				_openingRead = true;
				_ = _openingTooWeak.Remove(DataCenter.StrongestEnemyName);
			}

			DefenseTrace.Line("The Blackest Night on you "
				+ (_darkArtsBeforeBarrier ? "ended, Dark Arts was already held" : broke ? "broke (Dark Arts)" : "ran out unbroken")
				+ $"; {_streamBeforeBarrier:P0} of max HP expected in its {lasts:F0} s, {NumberOfHostilesInRange} enemies in range"
				+ $", pack stunned for {_barrierStunned:F1} s of it");
		}

		_barrierOnSelf = on;
		_barrierReadAt = now;
		ReadOpening(lasts);
	}

	// Once per fight, when the seconds a countdown barrier would have covered are over: what the enemies took from the
	// player, with what barriers took. A boss who did not strike him in them - a late pull, another tank ahead - says
	// nothing, and the last answer stays.
	private void ReadOpening(float lasts)
	{
		if (!DataCenter.InCombat)
		{
			_openingRead = false;
			return;
		}

		var covered = lasts - BarrierBeforePull;
		if (_openingRead || covered <= 0f || DataCenter.CombatTimeRaw < covered)
		{
			return;
		}

		_openingRead = true;
		var boss = DataCenter.StrongestEnemyName;
		var share = DefensiveValues.For(TheBlackestNightPvE.ID).Barrier;
		if (boss == 0 || share <= 0f || !HasTankStance)
		{
			return;
		}

		var taken = DataCenter.StreamTaken(covered, boss, out var struck);
		if (!struck)
		{
			return;
		}

		var weak = taken < share;
		if (weak ? _openingTooWeak.Add(boss) : _openingTooWeak.Remove(boss))
		{
			DefenseTrace.Line($"The Blackest Night in the countdown: enemy {boss} took {taken:P0} of your max HP in its first {covered:F0} s, "
				+ (weak ? "left out of his next countdown" : "back in his next countdown"));
		}
	}

	private static bool IsGroupStun(int stunned, int inRange) => stunned >= 2 && stunned * 2 >= inRange;

	// The Oblation, Dark Mind, Dark Missionary or Reprisal of the player himself: each lowers the stream that has to break
	// the barrier. Another tank's Reprisal does not count; when it goes is not his to say, and the measured stream has it.
	private static bool OwnLesserMitigationRuns =>
		(Player?.HasStatus(true, StatusID.Oblation, StatusID.DarkMind, StatusID.DarkMissionary) ?? false)
		|| (HostileTarget?.HasStatus(true, StatusHelper.ReprisalStatus) ?? false);

	// In a pull the barrier stands alone. A big mitigation holds it for its whole duration, a lesser one while nobody is in
	// danger and a healer carries the stream; otherwise the barrier goes at once (concept 10, "Keine eigene Minderung", A1627).
	private static bool WaitsForOwnMitigation =>
		HasMajorMitigation || HoldSingleDefense(DataCenter.AnyLivingHealer(false) && OwnLesserMitigationRuns, "Dark Knight: the barrier stands alone in a pull");

	// The barrier on a pull that breaks it: enough enemies, no own mitigation beside it, no stun that stops the stream and
	// no Slow that thins it, and by the measured stream the break itself. It goes ahead of the lesser mitigations, which
	// then cover the seconds after it instead of the same ones (concept 10, "Die Barriere geht im Pull zuerst", A1627).
	private bool BarrierBreaksInPull =>
		BlackestNightUsage != BlackestNightStrategy.WheneverDefensesOpen
		&& NumberOfHostilesInRange >= BlackestNightMinHostiles
		&& !GroupStunRunning()
		&& !PackSlowed()
		&& (!BlackestNightWaitsForStream || StreamWouldBreakBarrier())
		&& !WaitsForOwnMitigation;

	// Against a tankbuster, and with the low-health strategy in an emergency. It takes more than any lesser mitigation, so it
	// goes ahead of them.
	private bool BarrierAnswersDanger()
	{
		return BlackestNightUsage switch
		{
			BlackestNightStrategy.TankbusterOrHeavyPull => TankbusterOnMe,
			// Low health is an emergency, so it waits for nothing.
			BlackestNightStrategy.TankbusterHeavyPullOrLowHealth =>
				TankbusterOnMe || Player?.GetActualHealthRatio() <= BlackestNightHealthRatio,
			_ => false,
		};
	}

	/// <summary>
	/// True when Bloodspiller or Quietus may spend Blood now: below Delirium's level, under Delirium, inside the burst,
	/// when the Blood would not fit into the next Delirium, or when saving it for Delirium would lose it. Otherwise the
	/// Blood is pooled for the burst.
	/// </summary>
	private bool UseBlood
	{
		get
		{
			if (!DeliriumPvE.EnoughLevel || DeliriumStacks > 0 || LowDeliriumStacks > 0)
			{
				return true;
			}

			if (StatusHelper.PlayerHasStatus(true, StatusID.Delirium_1972, StatusID.Delirium_3836) || InTwoMIsBurst)
			{
				return true;
			}

			return Blood > BloodPoolLimit || SavedForNothing(DeliriumPvE);
		}
	}

	// "Keep at least 3000 MP" keeps what The Blackest Night costs: Edge or Flood spends only what lies above it, both
	// costs read from the game. Darkside running out spent the reserve too, and the barrier was missing for the next
	// tankbuster (A406). Before it is learned there is nothing to keep (A1855).
	private bool EdgeKeepsBlackestNightMp => !TheBlackestNight || HasDarkArts || !TheBlackestNightPvE.Info.EnoughLevelAndQuest()
		|| CurrentMp >= TheBlackestNightPvE.Info.MPNeed + EdgeOfDarknessPvE.Info.MPNeed;

	// The most one GCD brings is 1400 MP: 600 from Syphon Strike or Stalwart Soul, 600 from a stack of Blood Weapon, 200 from
	// the natural recovery (measured, 12./13.12.2026; the tooltips state no figure). Below this line nothing runs over
	// before the next weave slot, above it an Edge is lost. Lower would spend MP the burst wants (concept 10, "Der MP-Haushalt").
	private static bool MpOverflowsNextGcd => CurrentMp >= 8500;

	// The two reasons to spend MP in the first GCDs of a fight as well, where the other weaves wait for the opener's buffs.
	private bool DarksideOrMpRunsOut => InCombat && (MpOverflowsNextGcd || (DarkSideEndAfterGCD(3) && EdgeKeepsBlackestNightMp));

	// Flood of Darkness, or Flood of Shadow where it has replaced it, only where it deals at least Edge on the enemies it
	// reaches - from 3 at patch 7.5 (concept 02, "Ausgaben in der Fläche erst, wo sie mindestens so viel bringen"; A473). Its
	// AoE count stays the lower bound. Before Edge is learned Flood goes on one enemy too: nothing else grants Darkside (A1603).
	private bool EdgeOrFlood(out IAction? act)
	{
		var edge = EdgeOfDarknessPvE.Info.EnoughLevelAndQuest();
		return (FloodOfDarknessPvE.CanUse(out act, skipAoeCheck: !edge) && (!edge || AreaWorthOver(FloodOfDarknessPvE, EdgeOfDarknessPvE)))
			|| EdgeOfDarknessPvE.CanUse(out act);
	}
}
