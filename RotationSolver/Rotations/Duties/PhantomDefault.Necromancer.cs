namespace RotationSolver.Rotations.Duties;

/// <summary>
/// The spells of the Phantom Necromancer and Drain Touch (concept 03, "Die Uhr für die Phantom-Angriffe", A1745). Each
/// spell costs a tenth of the HP and dooms the caster for 10 s; only full HP end that Doom.
/// </summary>
public sealed partial class PhantomDefault
{
	// When the Doom last seen on the player runs out, and the territory in which one of them killed him.
	private long _doomEndsAtMs;
	private uint _doomKilledIn;

	private bool DrainTouchGoesFirst => DrainTouchStatusStrategyUsage != DrainTouchStatusStrategy.NoDrainTouch;

	/// <summary>
	/// Whether a spell of the Necromancer may doom the player: at full HP, with no such Doom running and a living healer in
	/// the party, the player included. A death within a GCD of the moment such a Doom ran out shows that nobody heals it
	/// here in time, and then none goes in this territory any more.
	/// </summary>
	private bool SurvivesOwnDoom()
	{
		var now = Environment.TickCount64;
		if (Player is not { } player)
		{
			return false;
		}

		if (StatusHelper.FullHealingDeadline(player) is var deadline && deadline < float.MaxValue)
		{
			_doomEndsAtMs = now + (long)TimeSpan.FromSeconds(deadline).TotalMilliseconds;
			return false;
		}

		if (_doomEndsAtMs != 0)
		{
			if (Math.Abs(TimeSpan.FromMilliseconds(DataCenter.LastOwnDeathTick - _doomEndsAtMs).TotalSeconds) <= DataCenter.DefaultGCDTotal)
			{
				_doomKilledIn = DataCenter.TerritoryID;
				DefenseTrace.Line("phantom necromancer: not healed to full in time - its spells stay off in this territory");
			}

			_doomEndsAtMs = 0;
		}

		return _doomKilledIn != DataCenter.TerritoryID && DataCenter.AnyLivingHealer(excludeSelf: false)
			&& player.CurrentHp >= player.MaxHp;
	}

	/// <summary>
	/// Casts the spell <see cref="FindNecromancerSpell"/> names, as the setting wants it: under Drain Touch; without it, once
	/// Drain Touch is back at most a GCD after the spell; or under it where it is back within a GCD. False for other
	/// phantom jobs.
	/// </summary>
	private bool UseNecromancer(out IAction? act)
	{
		act = null;
		if (NecromancerLevel <= 0 || !FindNecromancerSpell(out var spell))
		{
			return false;
		}

		var drainTouchNear = DrainTouchDPS && DrainTouchPvE.IsEnabled && DrainTouchPvE.EnoughLevel;
		var goes = DrainTouchStatusStrategyUsage switch
		{
			DrainTouchStatusStrategy.DrainTouchOnly => HasDrainTouch,
			DrainTouchStatusStrategy.NoDrainTouch => !HasDrainTouch && (!drainTouchNear || DrainTouchPvE.Cooldown.ReadyWithin(DataCenter.DefaultGCDRemain + DataCenter.DefaultGCDTotal)),
			_ => HasDrainTouch || !drainTouchNear || !DrainTouchPvE.Cooldown.ReadyWithin(DataCenter.DefaultGCDTotal),
		};
		if (goes)
		{
			act = spell;
			DefenseTrace.Decision("phantom necromancer spell", spell);
		}

		return goes;
	}

	/// <summary>
	/// Drain Touch for damage, tied to the spells it belongs to: at once under their Doom, which it helps to heal, and when no
	/// spell is due; with a spell due before it where the setting wants the potency, otherwise behind it. A spell saved for the
	/// job's burst is due only when Drain Touch would not be back by then.
	/// </summary>
	private bool UseDrainTouchWithSpells(out IAction? act)
	{
		act = null;
		return DrainTouchDPS && NecromancerLevel > 0
			&& (DrainTouchGoesFirst || StatusHelper.PlayerDoomNeedHealing() || !FindNecromancerSpell(out _)
				|| (ShouldHoldBurst() && !(AimClock.SecondsToNext <= DrainTouchPvE.Cooldown.RecastTimeOneChargeRaw)))
			&& DrainTouchPvE.CanUse(out act);
	}

	// The phantom level a spell needs stands in its own check.
	private static bool Learnt(IBaseAction spell)
	{
		return spell.Setting.ActionCheck?.Invoke() != false;
	}

	/// <summary>The spell the Necromancer would cast now, by the weakness of its target; none while it could kill the caster.</summary>
	private bool FindNecromancerSpell(out IAction? act)
	{
		act = null;
		if (!SurvivesOwnDoom())
		{
			return false;
		}

		if (ChaosDrivePvE.CanUse(out act) || HellWindPvE.CanUse(out act) || DeepFreezePvE.CanUse(out act) || DoomsdayPvE.CanUse(out act))
		{
			return true;
		}

		// Without a match to a weakness Deep Freeze goes only where the spell for the target's weakness is not learnt yet.
		return DeepFreezePvE.CanUse(out act, skipTargetStatusNeedCheck: true)
			&& (!Learnt(HellWindPvE)
				|| (!Learnt(ChaosDrivePvE) && StatusHelper.HasStatus(DeepFreezePvE.Target.Target, false, StatusID.LightningWeakness))
				|| StatusHelper.HasStatus(DeepFreezePvE.Target.Target, false, StatusID.FireWeakness));
	}
}
