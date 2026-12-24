using ECommons.ExcelServices;
using ECommons.Logging;
namespace RotationSolver.Rotations;

public partial class CustomRotation
{
	/// <summary>
	/// Whether the player is currently doing nothing (and healing).
	/// </summary>
	public static bool HealingWhileDoingNothing =>
		_nextTimeToHeal + TimeSpan.FromSeconds(DataCenter.DefaultGCDTotal) > DateTime.Now;

	private static DateTime _nextTimeToHeal = DateTime.MinValue;
	private static readonly Random _random = new();
	private static Duties.DutyRotation? ActiveDutyRotation =>
		Service.Config.UseDutyActions || DataCenter.IsInQuestBattle ? DataCenter.CurrentDutyRotation : null;

	private IAction? GCD()
	{
		var act = DataCenter.CommandNextAction;

		using (new ForceEnableScope())
		{
			if (act is IBaseAction a && a.Info.IsRealGCD && !ShouldDelayCommandAction(a)
				&& a.CanUse(out _, usedUp: true, skipAoeCheck: true, skipStatusProvideCheck: true))
			{
				return act;
			}
		}

		// Every return from here to the choice below is a pause RSR makes on purpose; the way out of a stall keeps it (A1541).
		_gcdHeldOnPurpose = true;

		if (WaitingForActionUpdate || DataCenter.MergedStatus.HasFlag(AutoStatus.NoCasting))
		{
			return null;
		}

		if (EncounterGuard.HoldsHeavenlyShield())
		{
			return null;
		}

		// The channel locks hold while the mitigation "is up for AoE mitigation" (their setting text), as the ability path
		// does: while the announced hit has not landed. Without that the GCD stayed held after the hit
		// until some ability broke the channel - up to its full 18 s.
		if (Service.Config.PldlockCasting && DataCenter.Job == Job.PLD && IsLastAction(ActionID.PassageOfArmsPvE) && StatusHelper.PlayerHasStatus(true, StatusID.PassageOfArms) && DataCenter.AreaHitPending)
		{
			return null;
		}

		if (Service.Config.AstlockCasting && DataCenter.Job == Job.AST && IsLastAction(ActionID.CollectiveUnconsciousPvE) && StatusHelper.PlayerHasStatus(true, StatusID.CollectiveUnconscious_848) && DataCenter.AreaHitPending)
		{
			return null;
		}

		if (Service.Config.BlulockCasting && DataCenter.Job == Job.BLU && IsLastAction(ActionID.PhantomFlurryPvE) && StatusHelper.PlayerHasStatus(true, StatusID.PhantomFlurry))
		{
			return null;
		}

		if (DataCenter.Job == Job.NIN && StatusHelper.PlayerHasStatus(true, StatusID.Mudra) && DataCenter.DefaultGCDRemain > 0.6f)
		{
			return null;
		}

		if (DataCenter.IsPvP && Service.Config.PvpGuardControl && HasPVPGuard)
		{
			return null;
		}

		// Only while Recuperate can go: with its MP reserve for Purify a GCD held without it would wait for nothing (concept 25,
		// "PvP: Gemeinsame Aktionen", A756).
		if (Player != null && DataCenter.IsPvP && Service.Config.PvpGcdLockControl && Presses(RecuperatePvP) && Player.GetEffectiveHpPercent() < 50f
			&& RecuperatePvPAllowed())
		{
			return null;
		}

		_gcdHeldOnPurpose = false;

		try
		{
			IBaseAction.ShouldEndSpecial = false;
			if (ActiveDutyRotation?.EmergencyGCD(act, out act) == true)
			{
				return act;
			}
			if (EmergencyGCD(act, out act))
			{
				return act;
			}

			if (DataCenter.MergedStatus.HasFlag(AutoStatus.Interrupt))
			{
				if (ActiveDutyRotation?.MyInterruptGCD(out act) == true)
				{
					return act;
				}
				if (MyInterruptGCD(out var action))
				{
					return action;
				}
			}

			// An enemy's cast stopped by the job's own
			// stun or a sleep (concept 08, "Ein gegnerisches Wirken stoppen").
			if (StopEnemyCast(out act))
			{
				return act;
			}

			// Concept 23 (A834): in a deep dungeon, a further enemy attacking him sleeps.
			if (SleepFurtherAttacker(out act))
			{
				return act;
			}

			IBaseAction.TargetOverride = TargetType.Dispel;
			if (DataCenter.CommandStatus.HasFlag(AutoStatus.Dispel))
			{
				IBaseAction.ShouldEndSpecial = true;
			}
			if (DataCenter.MergedStatus.HasFlag(AutoStatus.Dispel))
			{
				if (ActiveDutyRotation?.DispelGCD(out act) == true)
				{
					return act;
				}
				if (DispelGCD(out var action))
				{
					return action;
				}
			}
			IBaseAction.ShouldEndSpecial = false;

			IBaseAction.TargetOverride = TargetType.Provoke;
			if (DataCenter.CommandStatus.HasFlag(AutoStatus.Provoke))
			{
				IBaseAction.ShouldEndSpecial = true;
			}
			if (DataCenter.MergedStatus.HasFlag(AutoStatus.Provoke))
			{
				if (ActiveDutyRotation?.ProvokeGCD(out act) == true)
				{
					return act;
				}
				if (ProvokeGCD(out var action))
				{
					return action;
				}
			}
			IBaseAction.ShouldEndSpecial = false;

			IBaseAction.TargetOverride = TargetType.Death;
			if (Service.Config.RaisePlayerFirst && TryRaise(out act))
			{
				return act;
			}

			IBaseAction.TargetOverride = null;

			if (DataCenter.CommandStatus.HasFlag(AutoStatus.MoveForward))
			{
				IBaseAction.ShouldEndSpecial = true;
			}
			if (DataCenter.MergedStatus.HasFlag(AutoStatus.MoveForward))
			{
				IBaseAction.TargetOverride = TargetType.Move;
				if (ActiveDutyRotation?.MoveForwardGCD(out act) == true)
				{
					if (act is IBaseAction b && ObjectHelper.DistanceToPlayer(b.Target.Target) > 5)
					{
						return act;
					}
				}
				if (MoveForwardGCD(out var action))
				{
					if (action is IBaseAction b && ObjectHelper.DistanceToPlayer(b.Target.Target) > 5)
					{
						return action;
					}
				}
			}
			IBaseAction.ShouldEndSpecial = false;

			IBaseAction.TargetOverride = TargetType.Heal;
			IBaseAction.HealPathRunning = true;

			// A929 (concept 07): a member in the critical class gets the heal GCD first.
			if (CriticalHealGcd(out act))
			{
				return act;
			}

			if (DataCenter.CommandStatus.HasFlag(AutoStatus.HealAreaSpell))
			{
				IBaseAction.AllEmpty = true;
				IBaseAction.ShouldEndSpecial = true;
				if (ActiveDutyRotation?.HealAreaGCD(out act) == true)
				{
					return act;
				}

				if (CanCastHeals && HealAreaGCD(out var action))
				{
					return action;
				}
				IBaseAction.AllEmpty = false;
				IBaseAction.ShouldEndSpecial = false;
			}
			if (DataCenter.AutoStatus.HasFlag(AutoStatus.HealAreaSpell))
			{
				IBaseAction.AutoHealCheck = true;
				if (ActiveDutyRotation?.HealAreaGCD(out act) == true)
				{
					return act;
				}

				if (CanHealAreaSpell && CanCastHeals && !RunningSwiftHeldForRaise(false) && HealAreaGCD(out var action))
				{
					return TraceForecastHeal(action, true);
				}

				IBaseAction.AutoHealCheck = false;
			}

			if (DataCenter.CommandStatus.HasFlag(AutoStatus.HealSingleSpell))
			{
				IBaseAction.AllEmpty = true;
				IBaseAction.ShouldEndSpecial = true;
				if (ActiveDutyRotation?.HealSingleGCD(out act) == true)
				{
					return act;
				}

				if (CanCastHeals && HealSingleGCD(out var action))
				{
					return action;
				}
				IBaseAction.AllEmpty = false;
				IBaseAction.ShouldEndSpecial = false;
			}
			if (DataCenter.AutoStatus.HasFlag(AutoStatus.HealSingleSpell))
			{
				IBaseAction.AutoHealCheck = true;
				if (ActiveDutyRotation?.HealSingleGCD(out act) == true)
				{
					return act;
				}

				if (CanHealSingleSpell && CanCastHeals && !RunningSwiftHeldForRaise(false) && SingleOrAreaHealGcd(out var action))
				{
					return action;
				}

				IBaseAction.AutoHealCheck = false;
			}

			IBaseAction.TargetOverride = null;
			IBaseAction.HealPathRunning = false;

			if (DataCenter.CommandStatus.HasFlag(AutoStatus.DefenseArea))
			{
				IBaseAction.ShouldEndSpecial = true;
			}
			if (DataCenter.MergedStatus.HasFlag(AutoStatus.DefenseArea))
			{
				IBaseAction.AreaDefenceRunning = true;
				try
				{
					if (ActiveDutyRotation?.DefenseAreaGCD(out act) == true)
					{
						return act;
					}

					if (DefenseAreaGCD(out var action))
					{
						return action;
					}
				}
				finally
				{
					IBaseAction.AreaDefenceRunning = false;
				}
			}
			IBaseAction.ShouldEndSpecial = false;

			IBaseAction.TargetOverride = TargetType.BeAttacked;

			if (DataCenter.CommandStatus.HasFlag(AutoStatus.DefenseSingle))
			{
				IBaseAction.ShouldEndSpecial = true;
			}
			if (DataCenter.MergedStatus.HasFlag(AutoStatus.DefenseSingle))
			{
				IBaseAction.CommandedDefenceRunning = DataCenter.CommandStatus.HasFlag(AutoStatus.DefenseSingle);
				try
				{
					if (ActiveDutyRotation?.DefenseSingleGCD(out act) == true)
					{
						return act;
					}

					if (DefenseSingleGCD(out var action))
					{
						return action;
					}
				}
				finally
				{
					IBaseAction.CommandedDefenceRunning = false;
				}
			}
			IBaseAction.ShouldEndSpecial = false;

			IBaseAction.TargetOverride = TargetType.Death;
			if (!Service.Config.RaisePlayerFirst && TryRaise(out act))
			{
				return act;
			}

			IBaseAction.ShouldEndSpecial = false;
			IBaseAction.TargetOverride = null;

			if (!DataCenter.MergedStatus.HasFlag(AutoStatus.NoCasting))
			{
				// Concept 08, "Schaden über Zeit: HoT gegen DoT": a heal over time on
				// whom an enemy's damage over time alone takes below the single-heal threshold before it ends - after every
				// heal, defence and raise above, ahead of the damage GCDs.
				if (CanCastHeals && HotAgainstDot(out act))
				{
					return act;
				}

				if (ActiveDutyRotation?.GeneralGCD(out act) == true)
				{
					return act;
				}

				var chose = GeneralGCD(out var action);
				if (AreaForEscapingEnemy(chose ? action : null, out var area))
				{
					return area;
				}

				if (chose)
				{
					return action;
				}
			}

			if (Service.Config.HealWhenNothingTodo && InCombat)
			{
				if (DateTime.Now - _nextTimeToHeal > TimeSpan.FromSeconds(1))
				{
					var min = Service.Config.HealWhenNothingTodoDelay.X;
					var max = Service.Config.HealWhenNothingTodoDelay.Y;
					_nextTimeToHeal = DateTime.Now + TimeSpan.FromSeconds((_random.NextDouble() * (max - min)) + min);
				}
				else if (_nextTimeToHeal < DateTime.Now)
				{
					_nextTimeToHeal = DateTime.Now;

					// A healing threshold, so it reads the health heading for the moment the heal lands, as "Heal ahead of
					// incoming damage" states for every one - and so does the spread weighed with it, as in the area
					// thresholds (A182, A358). With that setting off both are the levels.
					DataCenter.ComputeForecastAreaStats(false, out _, out var forecastSpread, out _, out _);
					var line = Service.Config.HealWhenNothingTodoBelow;
					if (DataCenter.ForecastMinHp(false) < line)
					{
						IBaseAction.TargetOverride = TargetType.Heal;
						IBaseAction.HealPathRunning = true;

						// It heals those under its own line (concept 07, "Die Füllheilung", A477): the heal target choice
						// with its need filter, at the line instead of each action's heal ratio, so the member who opened
						// it always qualifies and nobody over it does. Without the filter Regen went on a black mage at
						// 95 % while the tank who opened the heal at 75 % already carried it.
						IBaseAction.AutoHealCheck = true;
						IBaseAction.HealRatioOverride = line;

						if (forecastSpread < Service.Config.HealthDifference)
						{
							// More than two under the line, read as the trigger reads them; it counted every member not
							// at full health, so three at 95 % opened an area heal.
							var count = 0;
							foreach (var member in DataCenter.PartyMembers)
							{
								if (member != null && member.GetHealthRatio() > 0 && member.GetForecastHealthRatio(false) < line)
								{
									count++;
								}
							}
							if (count > 2 && ActiveDutyRotation?.HealAreaGCD(out act) == true)
							{
								return TraceDowntimeHeal(act, line);
							}
							if (count > 2 && HealAreaGCD(out act))
							{
								return TraceDowntimeHeal(act, line);
							}
						}
						if (ActiveDutyRotation?.HealSingleGCD(out act) == true)
						{
							return TraceDowntimeHeal(act, line);
						}
						if (HealSingleGCD(out act))
						{
							return TraceDowntimeHeal(act, line);
						}

						IBaseAction.TargetOverride = null;
						IBaseAction.HealPathRunning = false;
						IBaseAction.AutoHealCheck = false;
						IBaseAction.HealRatioOverride = null;
					}
				}
			}
		}
		catch (Exception ex)
		{
			PluginLog.Error($"Exception in GCD method: {ex.Message}");
		}
		finally
		{
			// Ensure these are reset
			IBaseAction.ShouldEndSpecial = false;
			IBaseAction.TargetOverride = null;
			IBaseAction.HealRatioOverride = null;
			IBaseAction.AutoHealCheck = false;
			IBaseAction.AllEmpty = false;
		}

		return null;
	}

	private static DateTime _downtimeHealTracedAt = DateTime.MinValue;

	private bool TryRaise(out IAction? act)
	{
		act = null;
		if (!DataCenter.MergedStatus.HasFlag(AutoStatus.Raise) || !DataCenter.CanRaise())
		{
			return false;
		}

		if (RaiseSpell(out act, false))
		{
			return true;
		}

		// The two "only healer" modes are the two others plus "the other healers are dead"; the plain one inherits
		// the Swiftcast reservation of HardCastNormal - every mode's text starts "Raise while Swiftcast is on cooldown".
		var mayHardCast = Service.Config.HardCastRaiseType switch
		{
			HardCastRaiseType.HardCastNormal => !SwiftcastComingForRaise,
			HardCastRaiseType.HardCastSwiftCooldown => HardCastBeatsWaitingForSwiftcast,
			HardCastRaiseType.HardCastOnlyHealer => !SwiftcastComingForRaise && !AnyOtherLivingRaiser(),
			HardCastRaiseType.HardCastOnlyHealerSwiftCooldown => HardCastBeatsWaitingForSwiftcast && !AnyOtherLivingRaiser(),
			_ => false,
		};

		if (mayHardCast && RaiseSpell(out act, true))
		{
			return true;
		}

		if (DataCenter.CommandStatus.HasFlag(AutoStatus.Raise))
		{
			IBaseAction.ShouldEndSpecial = true;
		}
		var usedPhoenix = UsePhoenixDown(AddlePvE, out act);
		IBaseAction.ShouldEndSpecial = false;
		return usedPhoenix;
	}

	/// <summary>
	/// Is anyone besides the player still standing who could take this raise?
	///
	/// This is what the "only healer" hard cast modes mean to ask: hard casting costs eight seconds
	/// of GCD and is only worth it when nobody else can do it instead. The branches used to build
	/// two sets of party healers and compare their sizes, which counted healers rather than raisers,
	/// excluded the player from both - so a lone healer compared 0 == 0 behind a "&gt; 0" guard and
	/// never hard cast at all - and could not express "nobody else" in the first place.
	///
	/// The reference set lives in <see cref="DataCenter.AnyLivingRaiser(bool, bool)"/>, shared with
	/// the Phoenix Down decision, which asks the same question with the player counted.
	///
	/// Healers only, as the option texts bind: every one of these modes says "other <i>healers</i>
	/// are dead" in its own option text, and the
	/// wider raiser set would hold the hard cast back because a Summoner is alive - an assumption
	/// about what a stranger is going to do with a corpse. In an eight-man party with one healer
	/// down that is the difference between the dead player getting up now and waiting on somebody
	/// else. The feather keeps the wide set; there the option text says raiser.
	/// </summary>
	private static bool AnyOtherLivingRaiser()
	{
		return DataCenter.AnyLivingRaiser(excludeSelf: true, healersOnly: true);
	}

	private bool RaiseSpell(out IAction? act, bool mustUse)
	{
		act = null;

		if (DataCenter.CanRaise())
		{
			if (DataCenter.CommandStatus.HasFlag(AutoStatus.Raise))
			{
				IBaseAction.ShouldEndSpecial = true;
				if (ActiveDutyRotation?.RaiseGCD(out act) == true)
				{
					return true;
				}

				if (RaiseGCD(out act))
				{
					return true;
				}
			}
			IBaseAction.ShouldEndSpecial = false;

			if (DataCenter.AutoStatus.HasFlag(AutoStatus.Raise))
			{
				if (ActiveDutyRotation?.RaiseGCD(out act) == true)
				{
					return true;
				}

				if (RaiseGCD(out act))
				{
					if (HasSwift || IsLastAction(ActionID.SwiftcastPvE))
					{
						if (RunningSwiftGoesToRaise)
						{
							return true;
						}

						// The next spells spend it, as "Raise with Swiftcast or Dualcast" off says; a hard cast now would
						// spend it on the raise all the same (A504).
						act = null;
						return false;
					}

					// Only once no ability fits before the GCD any more (concept 11, "Im späten Webfenster, nicht im ersten"): named earlier, Swiftcast
					// would be the next GCD for every ability that reads it, and go in the first weave window instead of the late
					// one kept for it. Upstream names it from the death on, having no such window.
					if (Service.Config.RaisePlayerBySwift && !SwiftcastPvE.Cooldown.IsCoolingDown && WeaponRemain <= ActionHelper.AbilityClipWindow && SwiftcastPvE.CanUse(out act))
					{
						return true;
					}

					if (mustUse && !IsMoving)
					{
						return true;
					}
				}
			}

			return false;
		}
		return false;
	}

	/// <summary>
	/// Attempts to use the Interrupt GCD action.
	/// </summary>
	/// <param name="act">The action to be performed.</param>
	/// <returns>True if the action can be used; otherwise, false.</returns>
	protected virtual bool MyInterruptGCD(out IAction? act)
	{
		act = null;
		return false;
	}

	private static readonly Dictionary<ulong, float> _hotAgainstDotThresholds = [];

	// The locks taken over from an earlier game version that the sleep chosen last tries.
	private readonly List<SleepLockKey> _sleepTries = [];

	/// <summary>
	/// Attempts to use the Raise GCD action.
	/// </summary>
	/// <param name="act">The action to be performed.</param>
	/// <returns>True if the action can be used; otherwise, false.</returns>
	protected virtual bool RaiseGCD(out IAction? act)
	{
		act = null;
		return false;
	}

	/// <summary>
	/// Attempts to use the Dispel GCD action.
	/// </summary>
	/// <param name="act">The action to be performed.</param>
	/// <returns>True if the action can be used; otherwise, false.</returns>
	protected virtual bool DispelGCD(out IAction? act)
	{
		act = null;
		if (ShouldSkipAction())
		{
			return false;
		}

		if (DataCenter.CommandStatus.HasFlag(AutoStatus.Dispel))
		{
			IBaseAction.ShouldEndSpecial = true;
		}
		if (!HasSwift && EsunaPvE.CanUse(out act))
		{
			return true;
		}

		IBaseAction.ShouldEndSpecial = false;
		return false;
	}

	/// <summary>
	///
	/// </summary>
	protected virtual bool ProvokeGCD(out IAction? act)
	{
		act = null;
		return false;
	}

	/// <summary>
	/// Attempts to use the Emergency GCD action.
	/// </summary>
	/// <param name="nextGCD">The next GCD action.</param>
	/// <param name="act">The action to be performed.</param>
	/// <returns>True if the action can be used; otherwise, false.</returns>
	protected virtual bool EmergencyGCD(IAction? nextGCD, out IAction? act)
	{
		return TryPvPEmergency(out act);
	}

	/// <summary>
	/// Attempts to use the Move Forward GCD action.
	/// </summary>
	/// <param name="act">The action to be performed.</param>
	/// <returns>True if the action can be used; otherwise, false.</returns>
	[RotationDesc(DescType.MoveForwardGCD)]
	protected virtual bool MoveForwardGCD(out IAction? act)
	{
		return PvPCommandedMove(forward: true, gcd: true, out act);
	}

	/// <summary>
	/// Attempts to use the Heal Single GCD action.
	/// </summary>
	/// <param name="act">The action to be performed.</param>
	/// <returns>True if the action can be used; otherwise, false.</returns>
	[RotationDesc(DescType.HealSingleGCD)]
	protected virtual bool HealSingleGCD(out IAction? act)
	{
		act = null;
		return false;
	}

	/// <summary>
	/// Attempts to use the Heal Area GCD action.
	/// </summary>
	/// <param name="action">The action to be performed.</param>
	/// <returns>True if the action can be used; otherwise, false.</returns>
	[RotationDesc(DescType.HealAreaGCD)]
	protected virtual bool HealAreaGCD(out IAction? action)
	{
		action = null;
		return false;
	}

	/// <summary>
	/// Attempts to use the Defense Single GCD action.
	/// </summary>
	/// <param name="act">The action to be performed.</param>
	/// <returns>True if the action can be used; otherwise, false.</returns>
	[RotationDesc(DescType.DefenseSingleGCD)]
	protected virtual bool DefenseSingleGCD(out IAction? act)
	{
		act = null;
		return false;
	}

	/// <summary>
	/// Attempts to use the Defense Area GCD action.
	/// </summary>
	/// <param name="act">The action to be performed.</param>
	/// <returns>True if the action can be used; otherwise, false.</returns>
	[RotationDesc(DescType.DefenseAreaGCD)]
	protected virtual bool DefenseAreaGCD(out IAction? act)
	{
		act = null;
		return false;
	}

	/// <summary>
	/// Attempts to use the General GCD action.
	/// </summary>
	/// <param name="act">The action to be performed.</param>
	/// <returns>True if the action can be used; otherwise, false.</returns>
	protected virtual bool GeneralGCD(out IAction? act)
	{
		act = null;
		return false;
	}

	private bool ShouldSkipAction()
	{
		return DataCenter.CommandStatus.HasFlag(AutoStatus.Raise) && Role is JobRole.Healer && (HasSwift || IsLastAction(ActionID.SwiftcastPvE));
	}
}
