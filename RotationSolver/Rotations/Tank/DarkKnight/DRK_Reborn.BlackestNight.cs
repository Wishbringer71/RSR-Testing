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

	private bool _barrierOnSelf;

	private bool _darkArtsBeforeBarrier;

	private float _streamBeforeBarrier;

	private bool _barrierBeforeFight;

	// Areas where a barrier pressed before the fight ran out unbroken: the opening blows there are too weak for it, and it
	// costs an Edge of Shadow of the opener. Nothing says how hard a boss opens before he does (concept 10, A1430).
	private static readonly HashSet<uint> _openingTooWeak = [];

	// Without the stance the boss strikes the other tank, and the barrier runs out.
	private static bool BarrierPaysInOpener => HasTankStance && !_openingTooWeak.Contains(DataCenter.TerritoryID);

	// Whether the player's own barrier broke: Dark Arts comes with the break, so it is read when the barrier goes. One
	// line per barrier in DefenseTrace.log, with the stream that came before it - the check on the rule above, without
	// anybody's reading as part of it.
	protected override void UpdateInfo()
	{
		base.UpdateInfo();
		var on = Player != null && Player.HasStatus(true, StatusHelper.FullAbsorbRewardStatus);
		var lasts = DefensiveValues.DurationOf(TheBlackestNightPvE.ID);
		if (on && !_barrierOnSelf)
		{
			_darkArtsBeforeBarrier = HasDarkArts;
			_streamBeforeBarrier = DataCenter.StreamAhead(lasts);
			_barrierBeforeFight = !DataCenter.InCombat;
		}
		else if (!on && _barrierOnSelf && DataCenter.InCombat)
		{
			if (_barrierBeforeFight && !_darkArtsBeforeBarrier && !HasDarkArts && _openingTooWeak.Add(DataCenter.TerritoryID))
			{
				DefenseTrace.Line("The Blackest Night before the fight ran out here: left out of later countdowns in this area");
			}

			DefenseTrace.Line("The Blackest Night on you "
				+ (_darkArtsBeforeBarrier ? "ended, Dark Arts was already held" : HasDarkArts ? "broke (Dark Arts)" : "ran out unbroken")
				+ $"; {_streamBeforeBarrier:P0} of max HP expected in its {lasts:F0} s, {NumberOfHostilesInRange} enemies in range");
		}

		_barrierOnSelf = on;
	}

	private bool ShouldUseBlackestNightOnSelf()
	{
		// Reprisal first. It costs nothing but its cooldown and sits near the end of this path, so while The Blackest Night
		// is off cooldown every opportunity would go to the 3000 MP action and Reprisal would land only once the barrier is
		// unavailable. In a pull that ordering is backwards; against a tankbuster it does not matter, which is why this only
		// gates the pull branch. "Done" means Reprisal will not come before the barrier: its debuff lies, or it cannot be
		// cast now (level, cooldown, switched off in RSR, kept for an announced raidwide, refused by its own check). A wait
		// for a Reprisal that never comes would keep the barrier out of every pull (concept 10, "Reprisal zuerst").
		// Arm's Length needs no such condition: it sits above the barrier in this path, so the path returns it first
		// whenever it goes, and PackSlowed holds the barrier after it.
		var reprisalDone = (HostileTarget?.HasStatus(false, StatusHelper.ReprisalStatus) ?? false)
			|| !ReprisalPvE.CanUse(out _, skipAoeCheck: true);

		// In a pull the barrier has to stand on its own: a big mitigation running alongside drops
		// the damage stream below the rate that spends it, a stun chain stops the stream outright,
		// and a slowed pack thins it for as long as the debuff lasts.
		var staggeredHeavyPull = NumberOfHostilesInRange >= BlackestNightMinHostiles
			&& !HasMajorMitigation
			&& !GroupStunRunning()
			&& !PackSlowed()
			&& reprisalDone
			&& (!BlackestNightWaitsForStream || StreamWouldBreakBarrier());

		return BlackestNightUsage switch
		{
			BlackestNightStrategy.TankbusterOrHeavyPull => TankbusterOnMe || staggeredHeavyPull,
			// Low health is an emergency, so it deliberately skips the stagger condition.
			BlackestNightStrategy.TankbusterHeavyPullOrLowHealth =>
				TankbusterOnMe || staggeredHeavyPull
				|| Player?.GetHealthRatio() <= BlackestNightHealthRatio,
			_ => true,
		};
	}

	/// <summary>
	/// Whether Bloodspiller or Quietus may spend Blood now: inside the burst, or where the Blood
	/// would not fit into the next Delirium. Outside it the Blood is pooled for the burst.
	/// </summary>
	/// <remarks>
	/// The Balance: "Use Bloodspiller under raid buffs, or to prevent overcapping on blood", and
	/// Bloodspiller "can be delayed without loss, as long as ... Blood Gauge do[es] not overcap". The
	/// property stood here unread since the rotation rework, built around a Blood cost of Living
	/// Shadow the action no longer has; Bloodspiller went out at 50 Blood whenever it could (A197).
	/// Under Delirium the two actions cost nothing (their own check lets them through then).
	/// </remarks>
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
	// tankbuster (A406).
	private bool EdgeKeepsBlackestNightMp => !TheBlackestNight || HasDarkArts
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
