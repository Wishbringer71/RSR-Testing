namespace RotationSolver.Rotations.Ranged.Bard;

[Rotation("Reborn", CombatType.PvE, GameVersion = "7.58", RotationType = RotationType.Reborn,
	Description = "Please make sure that the three song times add up to 120 seconds, Wanderers default first song for now.")]
[SourceCode(Path = "main/Rotations/Ranged/Bard/BRD_Reborn.cs")]

public sealed partial class BRD_Reborn : BardRotation
{
	#region Config Options

	[Range(1, 5, ConfigUnitType.Seconds, 0.1f)]
	[RotationConfig(CombatType.PvE, Name = "Buff Alignment Timer (Experimental, do not touch if you don't understand it)")]
	public float BuffAlignment { get; set; } = 1;

	[RotationConfig(CombatType.PvE, Name = "Only use DOTs on targets with Boss Icon")]
	public bool DOTBoss { get; set; } = false;

	[RotationConfig(CombatType.PvE, Name = "Skip DOT check for Barrage usage")]
	public bool DOTBarrage { get; set; } = false;

	[Range(80, 100, ConfigUnitType.None, 5)]
	[RotationConfig(CombatType.PvE, Name = "Soul Voice Threshold for Apex Arrow")]
	public float SoulVoiceConfig { get; set; } = 100;

	[Range(1, 45, ConfigUnitType.Seconds, 1)]
	[RotationConfig(CombatType.PvE, Name = "Wanderer's Minuet Uptime")]
	public float WANDTime { get; set; } = 43;

	[Range(0, 45, ConfigUnitType.Seconds, 1)]
	[RotationConfig(CombatType.PvE, Name = "Mage's Ballad Uptime")]
	public float MAGETime { get; set; } = 43;

	[Range(0, 45, ConfigUnitType.Seconds, 1)]
	[RotationConfig(CombatType.PvE, Name = "Army's Paeon Uptime")]
	public float ARMYTime { get; set; } = 34;

	[RotationConfig(CombatType.PvE, Name = "First Song")]
	private SongTrack FirstSong { get; set; } = SongTrack.WanderersMinuet;

	[RotationConfig(CombatType.PvE, Name = "Second Song")]
	private SongTrack SecondSong { get; set; } = SongTrack.MagesBallad;

	[RotationConfig(CombatType.PvE, Name = "Third Song")]
	private SongTrack ThirdSong { get; set; } = SongTrack.ArmysPaeon;

	[RotationConfig(CombatType.PvE, Name = "Use Warden's Paean on other players")]
	public bool BRDEsuna { get; set; } = true;

	// Off by default (A283): the defence paths run only for an announced or measured hit, so holding them in the
	// burst trades the mitigation of a hit that is coming for one weave slot of damage - against the rule that the
	// party's safety goes before damage, weighted by how likely the hit is.
	[RotationConfig(CombatType.PvE, Name = "Prevent the use of defense abilties during burst",
		Tooltip = "Holds Troubadour while your burst runs, even when an area hit or a tankbuster is announced.\n"
			+ "In a fight: on, a hit that lands inside your burst gets no mitigation from you; off, the mitigation "
			+ "goes out and takes one weave slot in the burst.")]
	private bool BurstDefense { get; set; } = false;

	private static bool OpenerDots => InCombat && CombatElapsedLess(7.5f);

	// The time left in a song when the next one starts: its duration from the game, less the uptime set above.
	private float WANDRemainTime => SongDuration(TheWanderersMinuetPvE) - WANDTime;
	private float MAGERemainTime => SongDuration(MagesBalladPvE) - MAGETime;
	private float ARMYRemainTime => SongDuration(ArmysPaeonPvE) - ARMYTime;

	private bool InBurstStatus => (!BattleVoicePvE.Info.EnoughLevelAndQuest() && HasRagingStrikes)
		|| (BattleVoicePvE.EnoughLevel && !RadiantFinalePvE.EnoughLevel && HasRagingStrikes && HasBattleVoice)
		|| (MinstrelsCodaTrait.EnoughLevel && HasRagingStrikes && HasRadiantFinale && HasBattleVoice);

	#endregion

	#region Countdown logic
	// Defines logic for actions to take during the countdown before combat starts.
	protected override IAction? CountDownAction(float remainTime)
	{
		// tincture needs to be used on -0.7s exactly
		if (remainTime <= 0.7f && UseBurstMedicine(out var act))
		{
			return act;
		}
		return base.CountDownAction(remainTime);
	}
	#endregion

	#region oGCD Logic
	[RotationDesc(ActionID.RepellingShotPvE)]
	protected override bool MoveBackAbility(IAction nextGCD, out IAction? act)
	{
		if (RepellingShotPvE.CanUse(out act))
		{
			return true;
		}

		return base.MoveBackAbility(nextGCD, out act);
	}

	protected override bool EmergencyAbility(IAction nextGCD, out IAction? act)
	{
		if (StatusHelper.PlayerHasStatus(false, StatusID.Doom))
		{
			if (TheWardensPaeanPvE.CanUse(out act))
			{
				return true;
			}
		}

		if (nextGCD.IsTheSameTo(true, StraightShotPvE, VenomousBitePvE, WindbitePvE, IronJawsPvE))
		{
			return base.EmergencyAbility(nextGCD, out act);
		}
		else if (!Presses(RagingStrikesPvE) || HasRagingStrikes)
		{
			if (((EmpyrealArrowPvE.Cooldown.IsCoolingDown && !EmpyrealArrowPvE.Cooldown.WillHaveOneChargeGCD(1)) || !Presses(EmpyrealArrowPvE)) && Repertoire != 3)
			{
				if (!StatusHelper.PlayerHasStatus(true, StatusID.HawksEye_3861) && BarragePvE.CanUse(out act))
				{
					return true;
				}
			}
		}

		return base.EmergencyAbility(nextGCD, out act);
	}

	[RotationDesc(ActionID.TheWardensPaeanPvE)]
	protected override bool DispelAbility(IAction nextGCD, out IAction? action)
	{
		if (BRDEsuna && TheWardensPaeanPvE.CanUse(out action))
		{
			return true;
		}
		return base.DispelAbility(nextGCD, out action);
	}

	[RotationDesc(ActionID.NaturesMinnePvE, ActionID.SecondWindPvE)]
	protected override bool HealSingleAbility(IAction nextGCD, out IAction? act)
	{
		if (NaturesMinnePvE.CanUse(out act))
		{
			return true;
		}

		if (SecondWindPvE.CanUse(out act))
		{
			return true;
		}

		return base.HealSingleAbility(nextGCD, out act);
	}

	[RotationDesc(ActionID.TroubadourPvE)]
	protected override bool DefenseAreaAbility(IAction nextGCD, out IAction? act)
	{
		if ((!BurstDefense || (BurstDefense && !InBurstStatus))
			&& BMRShouldRefreshBefore(BMRRaidwideIn, TroubadourPvE)
			&& TroubadourPvE.CanUse(out act, skipStatusProvideCheck: true))
		{
			return true;
		}

		if ((!BurstDefense || (BurstDefense && !InBurstStatus)) && TroubadourPvE.CanUse(out act))
		{
			return true;
		}
		return base.DefenseAreaAbility(nextGCD, out act);
	}

	[RotationDesc(ActionID.TroubadourPvE)]
	protected override bool DefenseSingleAbility(IAction nextGCD, out IAction? act)
	{
		if ((!BurstDefense || (BurstDefense && !InBurstStatus))
			&& BMRShouldRefreshBefore(BMRTankbusterIn, TroubadourPvE)
			&& TroubadourPvE.CanUse(out act, skipStatusProvideCheck: true))
		{
			return true;
		}

		// A tankbuster actually cast at us, with no BMR to time it: the 10% is the only lever there is.
		if ((!BurstDefense || (BurstDefense && !InBurstStatus)) && TroubadourPvE.CanUse(out act))
		{
			return true;
		}

		return base.DefenseSingleAbility(nextGCD, out act);
	}

	private SongTrack GetNextSongTrack(SongTrack currentSong)
	{
		if (currentSong == FirstSong)
		{
			return SecondSong;
		}

		return currentSong == SecondSong ? ThirdSong : FirstSong;
	}

	private static Song SongTrackToSong(SongTrack track)
	{
		return track switch
		{
			SongTrack.WanderersMinuet => Song.WanderersMinuet,
			SongTrack.MagesBallad => Song.MagesBallad,
			SongTrack.ArmysPaeon => Song.ArmysPaeon,
			_ => Song.None,
		};
	}

	private bool TrySongTrackAction(SongTrack track, out IAction? act)
	{
		act = null;
		return track switch
		{
			SongTrack.WanderersMinuet => TheWanderersMinuetPvE.CanUse(out act),
			SongTrack.MagesBallad => MagesBalladPvE.CanUse(out act),
			SongTrack.ArmysPaeon => ArmysPaeonPvE.CanUse(out act),
			_ => false,
		};
	}

	protected override bool GeneralAbility(IAction nextGCD, out IAction? act)
	{
		if (!InCombat)
		{
			return base.GeneralAbility(nextGCD, out act);
		}

		if (Song != Song.None)
		{
			var currentSongTrack = Song switch
			{
				Song.WanderersMinuet => SongTrack.WanderersMinuet,
				Song.MagesBallad => SongTrack.MagesBallad,
				Song.ArmysPaeon => SongTrack.ArmysPaeon,
				_ => SongTrack.WanderersMinuet,
			};

			var nextSongTrack = GetNextSongTrack(currentSongTrack);
			var nextSong = SongTrackToSong(nextSongTrack);

			var remainTime = currentSongTrack switch
			{
				SongTrack.WanderersMinuet => WANDRemainTime,
				SongTrack.MagesBallad => MAGERemainTime,
				SongTrack.ArmysPaeon => ARMYRemainTime,
				_ => 0,
			};

			if (TrySongTrackAction(nextSongTrack, out act) && SongEndAfter(remainTime))
			{
				if (nextSong == Song.WanderersMinuet)
				{
					if (Song != Song.None || StatusHelper.PlayerHasStatus(true, StatusID.ArmysEthos))
					{
						if (!IsLastAbility(ActionID.ArmysPaeonPvE) && !IsLastAbility(ActionID.MagesBalladPvE))
						{
							return true;
						}
					}
				}
				else if (nextSong == Song.MagesBallad)
				{
					if (Song == Song.WanderersMinuet && (Repertoire == 0 || !HasHostilesInMaxRange))
					{
						if (!IsLastAbility(ActionID.ArmysPaeonPvE) && !IsLastAbility(ActionID.TheWanderersMinuetPvE))
						{
							return true;
						}
					}
					else if (Song == Song.ArmysPaeon && TheWanderersMinuetPvE.Cooldown.IsCoolingDown)
					{
						if (!IsLastAbility(ActionID.ArmysPaeonPvE) && !IsLastAbility(ActionID.TheWanderersMinuetPvE))
						{
							return true;
						}
					}
				}
				else if (nextSong == Song.ArmysPaeon)
				{
					if (TheWanderersMinuetPvE.EnoughLevel)
					{
						if (SongEndAfter(remainTime))
						{
							if (!IsLastAbility(ActionID.MagesBalladPvE) && !IsLastAbility(ActionID.TheWanderersMinuetPvE))
							{
								return true;
							}
						}

						if (SongEndAfter(2) && MagesBalladPvE.Cooldown.IsCoolingDown && Song == Song.WanderersMinuet)
						{
							if (!IsLastAbility(ActionID.MagesBalladPvE) && !IsLastAbility(ActionID.TheWanderersMinuetPvE))
							{
								return true;
							}
						}
					}
					else if (SongEndAfter(2))
					{
						if (!IsLastAbility(ActionID.MagesBalladPvE) && !IsLastAbility(ActionID.TheWanderersMinuetPvE))
						{
							return true;
						}
					}
				}
			}
		}

		if (TryOpeningSong(out act))
		{
			return true;
		}

		return base.GeneralAbility(nextGCD, out act);
	}

	private bool TryOpeningSong(out IAction? act)
	{
		act = null;
		if (!InCombat || Song != Song.None)
		{
			return false;
		}

		return TrySongTrackAction(FirstSong, out act)
			|| TrySongTrackAction(SecondSong, out act)
			|| TrySongTrackAction(ThirdSong, out act);
	}

	protected override bool AttackAbility(IAction nextGCD, out IAction? act)
	{
		if (TryOpeningSong(out act))
		{
			return true;
		}

		// The tincture in the burst whenever it is usable and at hand; where is "Tincture usage" alone (A500). Before, only in the countdown.
		if (InBurstStatus && InCombat && UseBurstMedicine(out act))
		{
			return true;
		}

		if (IsBurst && Song != Song.None && MagesBalladPvE.Info.EnoughLevelAndQuest())
		{
			if (((!Presses(RadiantFinalePvE) && !RagingStrikesPvE.Cooldown.IsCoolingDown)
					|| (WaitsFor(RadiantFinalePvE) && RagingStrikesPvE.EnoughLevel && (!RagingStrikesPvE.Cooldown.IsCoolingDown || RagingStrikesPvE.Cooldown.WillHaveOneCharge(BuffAlignment))))
					&& DotsReadyForBurst && BattleVoicePvE.CanUse(out act))
			{
				return true;
			}

			if ((StatusHelper.PlayerHasStatus(true, StatusID.BattleVoice)
					|| (!Presses(BattleVoicePvE) && RagingStrikesPvE.Cooldown.WillHaveOneCharge(BuffAlignment)))
				&& RadiantFinalePvE.CanUse(out act))
			{
				return true;
			}

			if ((HasRadiantFinale || !Presses(RadiantFinalePvE)) && (HasBattleVoice || !Presses(BattleVoicePvE))
				&& RagingStrikesPvE.CanUse(out act))
			{
				return true;
			}
		}
		else if (IsBurst && !MagesBalladPvE.Info.EnoughLevelAndQuest())
		{
			if (!StraightShotPvE.EnoughLevel && RagingStrikesPvE.CanUse(out act))
			{
				return true;
			}

			if (nextGCD.IsTheSameTo(true, StraightShotPvE, WideVolleyPvE, QuickNockPvE) && RagingStrikesPvE.CanUse(out act))
			{
				return true;
			}
		}

		if (RadiantFinalePvE.EnoughLevel && RadiantFinalePvE.Cooldown.IsCoolingDown && WaitsFor(BattleVoicePvE, inBurst: true))
		{
			return base.AttackAbility(nextGCD, out act);
		}

		// On cooldown, not held for Raging Strikes: with a 15 s recast nearly every wait costs a use, and with the burst
		// off Raging Strikes is never pressed (concept 01, "Empyreal Arrow auf Abklingzeit"). Repertoire only comes while
		// a song plays.
		if (Song != Song.None && EmpyrealArrowPvE.CanUse(out act))
		{
			return true;
		}

		if (PitchPerfectPvE.CanUse(out act, skipAoeCheck: true, skipComboCheck: true))
		{
			if (SongEndAfter(3) && Repertoire > 0)
			{
				return true;
			}

			if (Repertoire == 3)
			{
				return true;
			}

			if (Repertoire == 2 && EmpyrealArrowPvE.Cooldown.WillHaveOneChargeGCD() && RadiantFinalePvE.Cooldown.IsCoolingDown)
			{
				return true;
			}
		}

		if (SidewinderPvE.EnoughLevel)
		{
			if (!WaitsFor(BattleVoicePvE, inBurst: true, notWithin: 10)
				&& !WaitsFor(RadiantFinalePvE, inBurst: true, notWithin: 10)
				&& !WaitsFor(RagingStrikesPvE, inBurst: true))
			{
				if (SidewinderPvE.CanUse(out act))
				{
					return true;
				}
			}
		}

		// Bloodletter Overcap protection
		if (BloodletterPvE.Cooldown.WillHaveXCharges(BloodletterMax, 3f))
		{
			if (RainOfDeathPvE.CanUse(out act, usedUp: true))
			{
				return true;
			}

			if (HeartbreakShotPvE.CanUse(out act, usedUp: true))
			{
				return true;
			}

			if (BloodletterPvE.CanUse(out act, usedUp: true))
			{
				return true;
			}
		}

		// Prevents Bloodletter bumpcapping when MAGE is the song due to Repetoire procs
		if (BloodletterPvE.Cooldown.WillHaveXCharges(BloodletterMax, 7.5f) && Song == Song.MagesBallad)
		{
			if (RainOfDeathPvE.CanUse(out act, usedUp: true))
			{
				return true;
			}

			if (HeartbreakShotPvE.CanUse(out act, usedUp: true))
			{
				return true;
			}

			if (BloodletterPvE.CanUse(out act, usedUp: true))
			{
				return true;
			}
		}

		if (BetterBloodletterLogic(out act))
		{
			return true;
		}

		return base.AttackAbility(nextGCD, out act);
	}
	#endregion

	#region GCD Logic
	protected override bool GeneralGCD(out IAction? act)
	{
		if (IronJawsPvE.CanUse(out act))
		{
			return true;
		}

		if (IronJawsPvE.CanUse(out act, skipStatusProvideCheck: true) && (IronJawsPvE.Target.Target?.WillStatusEnd(30, true, IronJawsPvE.Setting.TargetStatusProvide ?? []) ?? false))
		{
			if (StatusHelper.PlayerHasStatus(true, StatusID.BattleVoice, StatusID.RadiantFinale, StatusID.RagingStrikes) && StatusHelper.PlayerWillStatusEndGCD(1, 1, true, StatusID.BattleVoice, StatusID.RadiantFinale, StatusID.RagingStrikes))
			{
				return true;
			}
		}

		if (ResonantArrowPvE.CanUse(out act))
		{
			return true;
		}

		if (CanUseApexArrow(out act))
		{
			return true;
		}

		if (RadiantEncorePvE.CanUse(out act, skipComboCheck: true))
		{
			if (InBurstStatus)
			{
				return true;
			}
		}

		if (BlastArrowPvE.CanUse(out act))
		{
			if (!HasRagingStrikes)
			{
				return true;
			}

			if (HasRagingStrikes && !WaitsFor(BarragePvE))
			{
				return true;
			}
		}

		if (DotGoesBeforeArea(out act))
		{
			return true;
		}

		//aoe
		if (ShadowbitePvE.CanUse(out act))
		{
			return true;
		}

		if (WideVolleyPvE.CanUse(out act))
		{
			return true;
		}

		if (LadonsbitePvE.CanUse(out act) && !HasHawksEye && !HasBarrage)
		{
			return true;
		}

		if (QuickNockPvE.CanUse(out act) && !HasHawksEye && !HasBarrage)
		{
			return true;
		}

		if (StormbitePvE.EnoughLevel)
		{
			if (StormbitePvE.CanUse(out act, skipStatusProvideCheck: OpenerDots))
			{
				if ((DOTBoss && StormbitePvE.Target.Target.IsBossFromIcon()) || !DOTBoss)
				{
					if (StormbitePvE.Target.Target.HasStatus(true, StatusID.Stormbite) == false)
					{
						return true;
					}
				}
			}
		}
		if (CausticBitePvE.EnoughLevel)
		{
			if (CausticBitePvE.CanUse(out act, skipStatusProvideCheck: OpenerDots))
			{
				if ((DOTBoss && CausticBitePvE.Target.Target.IsBossFromIcon()) || !DOTBoss)
				{
					if (CausticBitePvE.Target.Target.HasStatus(true, StatusID.CausticBite) == false)
					{
						return true;
					}
				}
			}
		}

		if (!StormbitePvE.EnoughLevel)
		{
			if (WindbitePvE.CanUse(out act))
			{
				if ((DOTBoss && WindbitePvE.Target.Target.IsBossFromIcon()) || !DOTBoss)
				{
					if (IronJawsPvE.EnoughLevel && WindbitePvE.Target.Target.HasStatus(true, StatusID.Windbite) == false)
					{
						return true;
					}
					if (!IronJawsPvE.EnoughLevel)
					{
						return true;
					}
				}
			}
		}
		if (!CausticBitePvE.EnoughLevel)
		{
			if (VenomousBitePvE.CanUse(out act))
			{
				if ((DOTBoss && VenomousBitePvE.Target.Target.IsBossFromIcon()) || !DOTBoss)
				{
					if (IronJawsPvE.EnoughLevel && VenomousBitePvE.Target.Target.HasStatus(true, StatusID.VenomousBite) == false)
					{
						return true;
					}
					if (!IronJawsPvE.EnoughLevel)
					{
						return true;
					}
				}
			}
		}

		if (RefulgentArrowPvE.CanUse(out act, skipComboCheck: true))
		{
			return true;
		}

		if (!RefulgentArrowPvE.Info.EnoughLevelAndQuest() && StraightShotPvE.CanUse(out act))
		{
			return true;
		}

		if (BurstShotPvE.CanUse(out act) && !HasHawksEye && !HasBarrage)
		{
			return true;
		}

		if (HeavyShotPvE.CanUse(out act) && !HasHawksEye && !HasBarrage)
		{
			return true;
		}

		return base.GeneralGCD(out act);
	}
	#endregion

	#region Extra Methods
	// Both bites where they are laid at all; a pack and an enemy the settings leave out get none (concept 01, A1603).
	private bool DotsReadyForBurst => DOTBarrage
		|| (DOTBoss && AttackTarget?.IsBossFromIcon() != true)
		|| (AttackTarget?.HasStatus(true, StatusID.Windbite, StatusID.Stormbite) == true && AttackTarget?.HasStatus(true, StatusID.VenomousBite, StatusID.CausticBite) == true)
		|| QuickNockPvE.CanUse(out _, skipStatusProvideCheck: true)
		|| LadonsbitePvE.CanUse(out _, skipStatusProvideCheck: true);

	private bool CanUseApexArrow(out IAction act)
	{
		if (!ApexArrowPvE.CanUse(out act))
		{
			return false;
		}

		if (QuickNockPvE.CanUse(out _) && SoulVoice >= SoulVoiceConfig)
		{
			return true;
		}

		if (LadonsbitePvE.CanUse(out _) && SoulVoice >= SoulVoiceConfig)
		{
			return true;
		}

		// Iron Jaws first, but only for a bite that is there: a missing one reads as ending too (concept 01, A1603).
		if (AttackTarget?.HasStatus(true, StatusID.Windbite, StatusID.Stormbite, StatusID.VenomousBite, StatusID.CausticBite) == true
			&& AttackTarget.WillStatusEndGCD(1, 1, true, StatusID.Windbite, StatusID.Stormbite, StatusID.VenomousBite, StatusID.CausticBite))
		{
			return false;
		}

		// From this Soul Voice on Blast Arrow follows.
		if (SoulVoice >= 80 && SavedForNothing(RagingStrikesPvE))
		{
			return true;
		}

		if (Song == Song.WanderersMinuet && SoulVoice >= 80 && !HasRagingStrikes && Presses(RagingStrikesPvE, inBurst: true))
		{
			return false;
		}

		if (SoulVoice >= SoulVoiceConfig && WaitsFor(BattleVoicePvE, inBurst: true, notWithin: 25))
		{
			return false;
		}

		if (SoulVoice >= 80 && HasRagingStrikes && StatusHelper.PlayerWillStatusEnd(10, false, StatusID.RagingStrikes))
		{
			return true;
		}

		if (SoulVoice >= SoulVoiceConfig && HasRagingStrikes && HasBattleVoice)
		{
			return true;
		}

		if (Song == Song.MagesBallad && SoulVoice >= 80 && SongEndAfter(22) && !SongEndAfter(18))
		{
			return true;
		}

		if (!HasRagingStrikes && SoulVoice >= SoulVoiceConfig)
		{
			return true;
		}

		return false;
	}

	private bool BetterBloodletterLogic(out IAction? act)
	{

		if (HeartbreakShotPvE.CanUse(out act, usedUp: true))
		{
			if (InBurstStatus)
			{
				return true;
			}
		}

		if (RainOfDeathPvE.CanUse(out act, usedUp: true))
		{
			if (InBurstStatus)
			{
				return true;
			}
		}

		if (BloodletterPvE.CanUse(out act, usedUp: true))
		{
			if (InBurstStatus)
			{
				return true;
			}
		}
		return false;
	}
	#endregion
}