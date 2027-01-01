namespace RotationSolver.Rotations.Limited.BlueMage;

public partial class BlueMageRotation
{
	/// <summary>
	/// Picks a spell of low chance that beats the filler in its time: Level 5 Death, while the MP the set may need at
	/// once stay and Ultravibration, which shares its recast, has nothing to kill, then Missile, and Doom before it in a
	/// long fight against a kind Missile has worked on. Tail Screw and Doom elsewhere go only without Missile in the set.
	/// Last comes Level 5 Petrify, not weighed against the filler, while Drill Cannons or Ultravibration is in the set and
	/// it was not twice in vain on that kind.
	/// </summary>
	private protected bool UseLowChance(out IAction? act)
	{
		if (!RamsVoiceOpensUltravibration && Level5DeathPvE.CanUse(out act) && LeavesMpReserve(Level5DeathPvE) && LifeBeatsFiller(Level5DeathPvE))
		{
			return true;
		}

		if (MissilePvE.Info.IsOnSlot && DoomPvE.CanUse(out act, targetOverride: TargetType.HighHP, targetFilter: DoomOutpacesMissile) && LifeBeatsFiller(DoomPvE))
		{
			return true;
		}

		if (MissilePvE.CanUse(out act, targetOverride: TargetType.HighHP, targetFilter: CanDie) && HealthShareBeatsFiller(MissilePvE))
		{
			return true;
		}

		if (!MissilePvE.Info.IsOnSlot)
		{
			if (DoomPvE.CanUse(out act, targetOverride: TargetType.HighHP, targetFilter: OutlivesDoom) && LifeBeatsFiller(DoomPvE))
			{
				return true;
			}

			if (TailScrewPvE.CanUse(out act, targetOverride: TargetType.HighHP, targetFilter: CanDie) && LifeBeatsFiller(TailScrewPvE))
			{
				return true;
			}
		}

		// Petrification opens Drill Cannons at 600 and Ultravibration; the target check reads the level it asks for
		// (concept 01, Synergien, A508).
		if ((DrillCannonsPvE.Info.IsOnSlot || UltravibrationPvE.Info.IsOnSlot)
			&& Level5PetrifyPvE.CanUse(out act, targetFilter: static t => OwnHitWatch.TriesInVain(t, (uint)ActionID.Level5PetrifyPvE) <= 1))
		{
			return true;
		}

		act = null;
		return false;
	}

	/// <summary>
	/// Whether the enemy RSR attacks can be frozen by the Ram's Voice, in whose reach it stands, and killed by Ultravibration:
	/// both in the set, not of higher level, no kind seen to be unaffected by either (concept 01, "Synergien", A508).
	/// </summary>
	private protected bool RamsVoiceOpensUltravibration
		=> UltravibrationPvE.Info.IsOnSlot && TheRamsVoicePvE.Info.IsOnSlot && Presses(TheRamsVoicePvE) && WaitsFor(UltravibrationPvE)
			&& AttackTarget is { } target && target.Level <= DataCenter.PlayerSyncedLevel()
			&& target.DistanceToPlayer() <= TheRamsVoicePvE.TargetInfo.EffectRange
			&& !OwnHitWatch.FlatOrLethalDoesNothing(target, UltravibrationPvE.ID) && !OwnHitWatch.Resists(target, StatusID.DeepFreeze_1731)
			&& !MaskedCarnivaleHelper.LostOn(target, CarnivaleControl.Petrification);

	/// <summary>
	/// Whether Doom beats Missile on this enemy: Missile has worked on its kind, which is then open to Doom too, and so much of
	/// the fight is left that halving it with every GCD until Doom would kill leaves more than one filler. What is left is the
	/// enemy's HP over the measured filler damage of every living member; the forecast of its death would halve with each
	/// Missile that lands (concept 01, "Zauber mit geringer Chance", A1751).
	/// </summary>
	private bool DoomOutpacesMissile(IBattleChara target)
	{
		if (!OutlivesDoom(target) || !OwnHitWatch.HasWorked(target, MissilePvE.ID) || !ActionTooltip.TryStatedDuration(DoomPvE.ID, out var runs))
		{
			return false;
		}

		var members = 0;
		foreach (var member in PartyMembers)
		{
			members += member.IsDead ? 0 : 1;
		}

		var halvings = MathF.Floor((runs + SpellTime(DoomPvE)) / SpellTime(MissilePvE));
		return target.CurrentHp / float.Exp2(halvings) > FillerDamageOver(SpellTime(MissilePvE)) * Math.Max(1, members);
	}

	private static bool CanDie(IBattleChara target) => !MaskedCarnivaleHelper.LostOn(target, CarnivaleControl.FlatOrDeath);

	// Doom kills when it runs out: an enemy that falls before gives nothing for it.
	/// <summary>
	/// True while the target can die to such a spell in the Masked Carnivale stage and is not expected to fall before
	/// Doom runs out, since Doom kills only then. An unknown time to kill or duration counts as outliving it.
	/// </summary>
	private static bool OutlivesDoom(IBattleChara target)
		=> CanDie(target) && !(ActionTooltip.TryStatedDuration((uint)ActionID.DoomPvE, out var lasts) && target.GetCorrectedTTK() <= lasts);

	/// <summary>
	/// Whether the lives of the enemies a lethal spell reaches are worth more than the filler in the time it takes. Asked
	/// after its <c>CanUse</c> chose its targets.
	/// </summary>
	private bool LifeBeatsFiller(IBaseAction action)
	{
		var filler = FillerDamageOver(SpellTime(action)) * FillerFactorOn(action);
		return !float.IsNaN(filler) && HealthReached(action, true) > filler;
	}

	/// <summary>
	/// Whether the MP no longer cover what the set may need at once - Angel Whisper in a party, White Wind, a filler - and
	/// Lucid Dreaming brings none: only then a spell that restores MP is worth the filler it replaces (concept 01, "MP,
	/// Minderung und Unterbrechung", A1513).
	/// </summary>
	private protected bool MpRunsShort
	{
		get
		{
			if (Player == null || StatusHelper.PlayerHasStatus(true, StatusID.LucidDreaming)
				|| (Presses(LucidDreamingPvE) && LucidDreamingPvE.Cooldown.HasOneCharge))
			{
				return false;
			}

			return Player.CurrentMp < MpReserve;
		}
	}

	// What the set may need at once: a filler, Angel Whisper in a party and White Wind, as far as they are in it.
	private uint MpReserve
	{
		get
		{
			var need = WaterCannonPvE.Info.MPNeed;
			if (SonicBoomPvE.Info.IsOnSlot)
			{
				need = Math.Max(need, SonicBoomPvE.Info.MPNeed);
			}

			if (AngelWhisperPvE.Info.IsOnSlot && DataCenter.PartyMembers.Count > 1)
			{
				need += AngelWhisperPvE.Info.MPNeed;
			}

			if (WhiteWindPvE.Info.IsOnSlot)
			{
				need += WhiteWindPvE.Info.MPNeed;
			}

			return need;
		}
	}

	/// <summary>
	/// Whether casting <paramref name="action"/> for damage leaves the MP the set may need at once: Launcher costs 2,500 and
	/// Level 5 Death 1,500, and without the reserve a raise waits for the MP to come back (A1750).
	/// </summary>
	private protected bool LeavesMpReserve(IBaseAction action)
	{
		return Player is { } player && player.CurrentMp >= action.Info.MPNeed + MpReserve;
	}
}
