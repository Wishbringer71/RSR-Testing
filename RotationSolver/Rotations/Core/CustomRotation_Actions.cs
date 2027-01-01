namespace RotationSolver.Rotations;

public partial class CustomRotation
{
	internal static void LoadActionSetting(ref IBaseAction action)
	{
		var a = action.Action;
		action.Setting.IsFriendly = a.CanTargetAlly || a.CanTargetParty || (!a.CanTargetHostile && action.TargetInfo.EffectRange > 5);

		// An area around the player that deals damage to the enemies there is an attack, even where it heals as well
		// (Assize, Macrocosmos): the AoE settings and the enemies no area may hit apply to it (concept 03, A826).
		// In PvP the same holds for a weaponskill's "Delivers an attack" (concept 25, A1429): friendly, it went at enemies under
		// Guard and with nobody it could hurt.
		if (action.Setting.IsFriendly && !a.CanTargetAlly && !a.CanTargetParty
			&& (ActionTooltip.DamagesEnemiesAround(action.ID) || (a.IsPvP && (ActionTooltip.DeliversAttackAround(action.ID)
				|| ActionTooltip.StrikesEnemiesWithoutTarget(action.ID)))))
		{
			action.Setting.IsFriendly = false;
		}

		// The Dancer's finishes stay friendly - they end the dance and give their buff without an enemy -, but spare what an
		// area attack spares (concept 03, A1428).
		action.Setting.SparesLikeAnAttack = action.Setting.IsFriendly && ActionTooltip.DeliversAttackAround(action.ID);
	}

	#region Role Actions

	static partial void ModifyTrueNorthPvE(ref ActionSetting setting)
	{
		setting.StatusProvide = [StatusID.TrueNorth];
		setting.ActionCheck = () => !IsLastAction(ActionID.TrueNorthPvE) && (DataCenter.DefaultGCDRemain > ActionHelper.AbilityWindowFor((uint)ActionID.TrueNorthPvE) || Service.CountDownTime > 0);
	}

	static partial void ModifyShirkPvE(ref ActionSetting setting)
	{
		setting.TargetType = TargetType.Tank;
	}

	static partial void ModifyAddlePvE(ref ActionSetting setting)
	{
		setting.TargetStatusProvide = [StatusID.Addle];
		setting.StatusFromSelf = false;
	}

	static partial void ModifySwiftcastPvE(ref ActionSetting setting)
	{
		setting.StatusProvide = StatusHelper.SwiftcastStatus;
	}

	static partial void ModifyEsunaPvE(ref ActionSetting setting)
	{
		setting.TargetType = TargetType.Dispel;
	}

	static partial void ModifyLucidDreamingPvE(ref ActionSetting setting)
	{
		setting.ActionCheck = () => Player?.CurrentMp < Service.Config.LucidDreamingMpThreshold && InCombat;
	}

	static partial void ModifySecondWindPvE(ref ActionSetting setting)
	{
		setting.ActionCheck = () => ((Player?.GetForecastHealthRatio(true) < Service.Config.HealthSingleAbility) || StatusHelper.PlayerDoomNeedHealing()) && InCombat;
	}

	static partial void ModifyRampartPvE(ref ActionSetting setting)
	{
		setting.StatusProvide = StatusHelper.RampartStatus;
		setting.TargetType = TargetType.Self;
	}

	static partial void ModifyBloodbathPvE(ref ActionSetting setting)
	{
		setting.ActionCheck = () => Player?.GetForecastHealthRatio(true) < Service.Config.HealthSingleAbility && InCombat && HasHostilesInRange;
	}

	static partial void ModifyFeintPvE(ref ActionSetting setting)
	{
		setting.StatusFromSelf = false;
		setting.TargetStatusProvide = [StatusID.Feint];
	}

	static partial void ModifyReprisalPvE(ref ActionSetting setting)
	{
		setting.StatusFromSelf = false;
		setting.TargetStatusProvide = StatusHelper.ReprisalStatus;
	}

	static partial void ModifyLowBlowPvE(ref ActionSetting setting)
	{
		setting.CanTarget = o =>
		{
			// Only a cast that threatens someone (concept 03, A612): a stun on an idle enemy only pulls it. Every such cast
			// Interject does not take - not interruptible, with "Interrupt enemy casts" off, before Interject is learned or
			// while it recharges -, on an enemy a stun still holds and in time (concept 08, "Entscheidung"). On the move only a
			// cast worth stopping (A1788): the stunned enemy falls 5 s behind the pack being gathered.
			return o is IBattleChara b && b.CastActionId != 0 && (!IsMoving || SleepInterruptWatch.IsCastWorthStopping(b)) && !DataCenter.InterjectTakes(b)
				&& b.CastThreatensParty() && b.CanStillBeStopped(ActionID.LowBlowPvE) && StunWatch.TakesStun(b);
		};
	}

	static partial void ModifyPelotonPvE(ref ActionSetting setting)
	{
		setting.ActionCheck = () =>
		{
			if (!NotInCombatDelay)
			{
				return false;
			}

			var players = PartyMembers.GetObjectInRadius(20);

			var anyInCombat = false;
			var anyWillStatusEnd = false;
			foreach (var p in players)
			{
				if (ObjectHelper.InCombat(p))
				{
					anyInCombat = true;
				}

				if (p.WillStatusEnd(3, false, StatusID.Peloton))
				{
					anyWillStatusEnd = true;
				}

				if (anyInCombat && anyWillStatusEnd)
				{
					break;
				}
			}
			return !anyInCombat && anyWillStatusEnd;
		};
	}

	static partial void ModifySprintPvE(ref ActionSetting setting)
	{
		setting.StatusProvide = [StatusID.SprintPenalty, StatusID.Dualcast];
	}

	static partial void ModifyIsleSprintPvE(ref ActionSetting setting)
	{
		setting.StatusProvide = [StatusID.Dualcast];
	}

	#endregion

	#region PvP
	static partial void ModifyStandardissueElixirPvP(ref ActionSetting setting)
	{
		setting.ActionCheck = () => (!HasHostilesInMaxRange || StatusHelper.PlayerHasStatus(false, StatusID.Covered_1301))
			&& (Player?.CurrentMp <= Player?.MaxMp / 3f || Player?.CurrentHp <= Player?.MaxHp / 3f)
			&& !IsLastAction(ActionID.StandardissueElixirPvP) && Player.TimeAlive() > 5f;
		setting.IsFriendly = true;
		setting.TargetType = TargetType.Self;
	}

	static partial void ModifyRecuperatePvP(ref ActionSetting setting)
	{
		setting.ActionCheck = () => RecuperatePvPAllowed() && Player?.TimeAlive() > 5f;
		setting.IsFriendly = true;
		setting.TargetType = TargetType.Self;
	}

	static partial void ModifyGuardPvP(ref ActionSetting setting)
	{
		setting.ActionCheck = () => Player?.TimeAlive() > 5f;
		setting.IsFriendly = true;
		setting.TargetType = TargetType.Self;
	}

	static partial void ModifyPurifyPvP(ref ActionSetting setting)
	{
		setting.ActionCheck = () => StatusHelper.PlayerHasStatus(false, StatusHelper.PurifyPvPStatuses);
		setting.IsFriendly = true;
		setting.TargetType = TargetType.Self;
		setting.IgnoresBadStatus = true;
	}

	static partial void ModifySprintPvP(ref ActionSetting setting)
	{
		setting.StatusProvide = [StatusID.Sprint_1342];
		setting.IsFriendly = true;
	}

	static partial void ModifyDervishPvP(ref ActionSetting setting)
	{
		setting.StatusNeed = [StatusID.PvPRoleActionDervish];
		setting.StatusProvide = [StatusID.Dervish];
		setting.CreateConfig = () => new ActionConfig()
		{
			AoeCount = 1,
		};
	}

	static partial void ModifyBraveryPvP(ref ActionSetting setting)
	{
		setting.StatusNeed = [StatusID.PvPRoleActionBravery];
		// Whom it goes on: ActionTargetInfo.KeepBraveryTarget (concept 25, "PvP: Wechselwirkungen und Synergien", A1494).
		setting.TargetStatusProvide = [StatusID.Bravery];
		setting.StatusFromSelf = false;
		setting.IsFriendly = true;
	}

	static partial void ModifyEagleEyeShotPvP(ref ActionSetting setting)
	{
		setting.StatusNeed = [StatusID.PvPRoleActionEagleEyeShot];
		setting.IgnoreGuard = true;
	}

	static partial void ModifyCometPvP(ref ActionSetting setting)
	{
		setting.StatusNeed = [StatusID.PvPRoleActionComet];
		setting.IsFriendly = false;
		setting.CreateConfig = () => new ActionConfig()
		{
			AoeCount = 1,
		};
	}

	static partial void ModifyRustPvP(ref ActionSetting setting)
	{
		setting.StatusNeed = [StatusID.PvPRoleActionRust];
		setting.CreateConfig = () => new ActionConfig()
		{
			AoeCount = 1,
		};
	}

	static partial void ModifyPhantomDartPvP(ref ActionSetting setting)
	{
		setting.StatusNeed = [StatusID.PvPRoleActionPhantomDart];
	}

	static partial void ModifyRampagePvP(ref ActionSetting setting)
	{
		setting.StatusNeed = [StatusID.PvPRoleActionRampage];
		setting.CreateConfig = () => new ActionConfig()
		{
			AoeCount = 1,
		};
	}

	static partial void ModifyRampartPvP(ref ActionSetting setting)
	{
		setting.StatusNeed = [StatusID.PvPRoleActionRampart];
		setting.ActionCheck = RampartPvPPays;
	}

	static partial void ModifyFullSwingPvP(ref ActionSetting setting)
	{
		setting.StatusNeed = [StatusID.PvPRoleActionFullSwing];
		setting.CanTarget = FullSwingHelps;
		setting.IgnoreGuard = true;
	}

	static partial void ModifyHaelanPvP(ref ActionSetting setting)
	{
		setting.StatusNeed = [StatusID.PvPRoleActionHaelan];
		setting.CanTarget = static t => PvPMpLeavesPurify((uint)ActionID.HaelanPvP, t);
	}

	static partial void ModifyStoneskinIiPvP(ref ActionSetting setting)
	{
		setting.StatusNeed = [StatusID.PvPRoleActionStoneskinIi];
		setting.ActionCheck = StoneskinPvPPays;
		setting.CreateConfig = () => new ActionConfig()
		{
			AoeCount = 1,
		};
	}

	static partial void ModifyDiabrosisPvP(ref ActionSetting setting)
	{
		setting.StatusNeed = [StatusID.PvPRoleActionDiabrosis];
		setting.CreateConfig = () => new ActionConfig()
		{
			AoeCount = 1,
		};
	}

	static partial void ModifyBloodbathPvP(ref ActionSetting setting)
	{
		setting.ActionCheck = () => Player.TimeAlive() > 5;
		setting.StatusNeed = [StatusID.PvPRoleActionBloodbath];
	}

	static partial void ModifySwiftPvP(ref ActionSetting setting)
	{
		setting.StatusNeed = [StatusID.PvPRoleActionSwift];
		setting.ActionCheck = SwiftHelps;
	}

	static partial void ModifySmitePvP(ref ActionSetting setting)
	{
		setting.StatusNeed = [StatusID.PvPRoleActionSmite];
		setting.IsFriendly = false;
		setting.TargetType = TargetType.LowHPPercent;
		setting.IgnoreGuard = true;
	}

	#endregion
	private protected virtual IBaseAction? Raise => null;

	/// <summary>The job's raise, for the MP it keeps back (<c>ActionBasicInfo.LeavesMpForRaise</c>, A469).</summary>
	internal IBaseAction? RaiseAction => Raise;
	private protected virtual IBaseAction? TankStance => null;

	private protected virtual IBaseAction? LimitBreak1 => null;
	private protected virtual IBaseAction? LimitBreak2 => null;
	private protected virtual IBaseAction? LimitBreak3 => null;
	private protected virtual IBaseAction? LimitBreakPvP => null;

	/// <summary>
	/// All actions of this rotation.
	/// </summary>
	public virtual IAction[] AllActions
	{
		get
		{
			var list = new List<IAction>();

			foreach (var i in AllBaseActions)
			{
				if (i.Action.IsInJob())
				{
					list.Add(i);
				}
			}
			foreach (var i in Medicines)
			{
				if (i.HasIt)
				{
					list.Add(i);
				}
			}
			foreach (var i in MpPotions)
			{
				if (i.HasIt)
				{
					list.Add(i);
				}
			}
			foreach (var i in HpPotions)
			{
				if (i.HasIt)
				{
					list.Add(i);
				}
			}
			foreach (var i in AllItems)
			{
				if (i.HasIt)
				{
					list.Add(i);
				}
			}
			return [.. list];
		}
	}

	/// <summary>
	/// All traits of this action.
	/// </summary>
	public virtual IBaseTrait[] AllTraits { get; } = [];

	private PropertyInfo[]? _allBools;

	/// <summary>
	/// All bools of this rotation.
	/// </summary>
	public PropertyInfo[] AllBools => _allBools ??= GetType().GetStaticProperties<bool>();

	private PropertyInfo[]? _allBytes;

	/// <summary>
	/// All bytes or integers of this rotation.
	/// </summary>
	public PropertyInfo[] AllBytesOrInt
	{
		get
		{
			if (_allBytes != null)
			{
				return _allBytes;
			}

			var bytes = GetType().GetStaticProperties<byte>();
			var ints = GetType().GetStaticProperties<int>();

			var result = new PropertyInfo[bytes.Length + ints.Length];
			Array.Copy(bytes, 0, result, 0, bytes.Length);
			Array.Copy(ints, 0, result, bytes.Length, ints.Length);

			_allBytes = result;
			return _allBytes;
		}
	}

	private PropertyInfo[]? _allFloats;

	/// <summary>
	/// All floats of this rotation.
	/// </summary>
	public PropertyInfo[] AllFloats => _allFloats ??= GetType().GetStaticProperties<float>();
}