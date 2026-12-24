namespace RotationSolver.Rotations.Limited.BlueMage;

public partial class BlueMageRotation
{
	/// <summary>
	/// The spells whose effect text calls their chance low, by what they can take from the enemies against the filler in the
	/// same time (concept 01, "Zauber mit geringer Chance", A1513). Level 5 Death first: it nearly always lands, reaches all
	/// around, and its recast limits a failed try. Missile next; Doom and Tail Screw only without it in the set, as they
	/// bring no more on average.
	/// </summary>
	private protected bool UseLowChance(out IAction? act)
	{
		if (Level5DeathPvE.CanUse(out act) && LifeBeatsFiller(Level5DeathPvE))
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

	private static bool CanDie(IBattleChara target) => !MaskedCarnivaleHelper.LostOn(target, CarnivaleControl.FlatOrDeath);

	// Doom kills when it runs out: an enemy that falls before gives nothing for it.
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
				|| (LucidDreamingPvE.EnoughLevel && LucidDreamingPvE.Cooldown.HasOneCharge))
			{
				return false;
			}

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

			return Player.CurrentMp < need;
		}
	}
}
