using ECommons.DalamudServices;
using ECommons.GameHelpers;
using ECommons.Logging;
using FFXIVClientStructs.FFXIV.Client.Game;
using Action = Lumina.Excel.Sheets.Action;

namespace RotationSolver.Engine.Actions;

/// <summary>
/// The base action for all actions.
/// </summary>
public partial class BaseAction : IBaseAction
{
	/// <summary>
	/// Gets or sets the target to use for the action.
	/// </summary>
	/// <value>
	/// A <see cref="TargetResult"/> representing the target of the action.
	/// </value>
	public TargetResult Target { get; set; } = default;

	/// <summary>
	/// Gets the target for preview purposes.
	/// </summary>
	/// <value>
	/// A nullable <see cref="TargetResult"/> representing the preview target, or <c>null</c> if no preview target is available.
	/// </value>
	public TargetResult? PreviewTarget { get; private set; } = null;

	/// <inheritdoc/>
	public Action Action { get; }

	/// <inheritdoc/>
	public ActionTargetInfo TargetInfo { get; }

	/// <inheritdoc/>
	public ActionBasicInfo Info { get; }

	/// <inheritdoc/>
	public ActionCooldownInfo Cooldown { get; }

	ICooldown IAction.Cooldown => Cooldown;

	/// <inheritdoc/>
	public uint ID => Info.ID;

	/// <inheritdoc/>
	public uint AdjustedID => Info.AdjustedID;

	/// <inheritdoc/>
	public uint SortKey => Cooldown.CoolDownGroup;

	/// <inheritdoc/>
	public uint IconID => Info.IconID;

	/// <inheritdoc/>
	public string Name => Info.Name;

	/// <inheritdoc/>
	public string Description => string.Empty;

	/// <inheritdoc/>
	public byte Level => Info.Level;

	/// <inheritdoc/>
	public bool IsEnabled
	{
		get => Config.IsEnabled;
		set => Config.IsEnabled = value;
	}

	/// <inheritdoc/>
	public bool IsIntercepted
	{
		get => Config.IsIntercepted;
		set => Config.IsIntercepted = value;
	}

	/// <summary>
	/// 
	/// </summary>
	public bool IsRestrictedDOT
	{
		get => Config.IsRestrictedDOT;
		set => Config.IsRestrictedDOT = value;
	}

	/// <inheritdoc/>
	public bool MinHPFeature
	{
		get => Config.MinHPFeature;
		set => Config.MinHPFeature = value;
	}

	/// <inheritdoc/>
	public bool SkipPositionSafetyCheck
	{
		get => Config.SkipPositionSafetyCheck;
		set => Config.SkipPositionSafetyCheck = value;
	}

	/// <inheritdoc/>
	public float MinHPPercent
	{
		get => Config.MinHPPercent;
		set => Config.MinHPPercent = value;
	}

	/// <inheritdoc/>
	public bool EnoughLevel => Info.EnoughLevel;

	/// <inheritdoc/>
	public ActionSetting Setting { get; set; }

	private bool _defaultsInSync;

	/// <inheritdoc/>
	public ActionConfig Config
	{
		get
		{
			if (!Service.Config.RotationActionConfig.TryGetValue(ID, out var value) || DataCenter.ResetActionConfigs)
			{
				value = Setting.CreateConfig?.Invoke() ?? new ActionConfig();
				Service.Config.RotationActionConfig[ID] = value;
				_defaultsInSync = false;

				if (!Action.ClassJob.IsValid)
				{
					if (Service.Config.InDebug)
					{
						PluginLog.Debug($"ClassJob is not valid for Action ID: {ID}");
					}
					return value;
				}

				_ = Action.ClassJob.Value;
			}

			if (_defaultsInSync)
			{
				return value;
			}

			var changed = false;

			var defaultAoe = DefaultConfig.AoeCount;
			if (!value.AoeResetDone || value.AppliedDefaultAoeCount != defaultAoe)
			{
				if (!value.AoeResetDone || FollowsDefault(value.AoeCount, value.AppliedDefaultAoeCount))
				{
					value.AoeCount = defaultAoe;
				}

				value.AppliedDefaultAoeCount = defaultAoe;
				value.AoeResetDone = true;
				changed = true;
			}

			var defaultStatusRefresh = DefaultConfig.StatusRefreshGcdCount;
			if (value.AppliedDefaultStatusRefreshGcdCount != defaultStatusRefresh)
			{
				if (FollowsDefault(value.StatusRefreshGcdCount, value.AppliedDefaultStatusRefreshGcdCount))
				{
					value.StatusRefreshGcdCount = defaultStatusRefresh;
				}

				value.AppliedDefaultStatusRefreshGcdCount = defaultStatusRefresh;
				changed = true;
			}

			changed |= SyncTimeToKill(value);

			if (changed)
			{
				Service.Config.RotationActionConfig[ID] = value;
			}

			_defaultsInSync = true;
			return value;
		}
	}

	/// <summary>
	/// The default constructor
	/// </summary>
	/// <param name="actionID">action id</param>
	/// <param name="isDutyAction">is this action a duty action</param>
	public BaseAction(ActionID actionID, bool isDutyAction = false)
	{
		Action = Service.GetSheet<Action>().GetRow((uint)actionID);
		TargetInfo = new(this);
		Info = new(this, isDutyAction);
		Cooldown = new(this);

		Setting = new();
	}

	/// <inheritdoc/>
	public bool CanUse(out IAction act, bool skipStatusProvideCheck = false, bool skipStatusNeed = false, bool skipTargetStatusNeedCheck = false, bool skipComboCheck = false, bool skipCastingCheck = false,
	bool usedUp = false, bool skipAoeCheck = false, bool skipTTKCheck = false, byte gcdCountForAbility = 0, bool checkActionManagerDirectly = false, TargetType targetOverride = default, Func<IBattleChara, bool>? targetFilter = null)
	{
		act = this;

		ActionTracer.Try(this);

		if (IBaseAction.ActionPreview)
		{
			skipCastingCheck = true;
		}
		else
		{
			Setting.EndSpecial = IBaseAction.ShouldEndSpecial;
		}

		if (IBaseAction.AllEmpty)
		{
			usedUp = true;
		}

		if (!Info.BasicCheck(skipStatusProvideCheck, skipStatusNeed, skipComboCheck, skipCastingCheck, checkActionManagerDirectly, targetOverride))
		{
			return ActionTracer.Reject(this, ActionBasicInfo.BasicRefusal);
		}

		if (!Cooldown.CooldownCheck(usedUp, gcdCountForAbility))
		{
			return ActionTracer.Reject(this, ActionCooldownInfo.CooldownRefusal);
		}

		// An ability with a cast time ends its cast before the window kept free ahead of the GCD, as that window keeps
		// every other ability's start: a battlehorn (1 s) called late between two GCDs ran into the next one and pushed it
		// back. Without a GCD to clip (IgnoreClipping) it goes as before, and so does a cast as long as the GCD or longer,
		// which would never end before the window: the Elixir in PvP, 4.5 s (concept 01, W1, A486, A755).
		if (!IBaseAction.IgnoreClipping && !Info.IsRealGCD && Info.CastTime > 0f && Info.CastTime < DataCenter.DefaultGCDTotal
			&& DataCenter.DefaultGCDRemain > 0f
			&& DataCenter.DefaultGCDRemain - Info.CastTime <= ActionHelper.AbilityClipWindow)
		{
			return ActionTracer.Reject(this, "CastRunsIntoGCD");
		}

		if (Setting.SpecialType == SpecialActionType.MeleeRangedAttack && DashLanding.CarriedToTarget())
		{
			return ActionTracer.Reject(this, "MeleeRangedAfterMove");
		}

		if (!skipTTKCheck)
		{
			if (!DataCenter.IsPvP || (DataCenter.IsPvP && !Service.Config.IgnorePvPttk))
			{
				if (!IsTimeToKillValid())
				{
					return ActionTracer.Reject(this, "TTKBelowThreshold");
				}
			}
		}
		_skipsTimeToKill = skipTTKCheck || (DataCenter.IsPvP && Service.Config.IgnorePvPttk);
		PreviewTarget = TargetInfo.FindTarget(skipAoeCheck, skipStatusProvideCheck, skipTargetStatusNeedCheck, targetOverride, targetFilter);
		_skipsTimeToKill = false;
		if (PreviewTarget == null)
		{
			return ActionTracer.Reject(this, "NoTarget");
		}

		if (IBaseAction.AimedAt is { } aimed)
		{
			PreviewTarget = new TargetResult(aimed, [aimed], aimed.Position);
		}

		// A1035 (concept 03, "Flächen, die Gegner treffen, und Gegner, die noch nicht kämpfen"): every path of a friendly area that deals
		// damage - only on yourself, at the tank, the usual spot - meets the pull guard at the spot it chose.
		if (PreviewTarget.Value.Position is { } spot && TargetInfo.PullsAt(spot))
		{
			return ActionTracer.Reject(this, "PullsNewEnemies");
		}

		// A1428 (same section): a Dancer's finish counts as friendly and hits every enemy around him.
		if (Setting.IsFriendly && Setting.SparesLikeAnAttack && TargetInfo.FinishHitsSpared())
		{
			return ActionTracer.Reject(this, "HitsSparedEnemies");
		}

		// A930 (concept 03, "Dynamische Rotation", D1): what the game refused on this target waits until the game takes it.
		if (!TargetInfo.IsTargetArea
			&& DynamicRotation.StillRefused(this, PreviewTarget.Value.Target?.GameObjectId ?? Player.Object?.GameObjectId ?? 0))
		{
			return ActionTracer.Reject(this, "RefusedByGame");
		}

		// A929 (concept 07): while the heal path asks only for the member in the critical class, no other target.
		if (IBaseAction.CriticalHealTargets is { } critical && !ReachesAny(PreviewTarget.Value, critical))
		{
			return ActionTracer.Reject(this, "MissesTheCriticalMember");
		}

		// A1610 (concept 11): beside a Swiftcast kept for a raise only a heal that leaves it.
		if (IBaseAction.InstantHealOnly && !LeavesSwiftcastAndHealsNow)
		{
			return ActionTracer.Reject(this, "SpendsTheSwiftcastKeptForTheRaise");
		}

		// A1687 (concept 07): for a member who falls before a heal lands, no heal over time alone.
		if (IBaseAction.HealsAtOnceOnly && ActionTooltip.HealsOnlyOverTime(AdjustedID))
		{
			return ActionTracer.Reject(this, "HealsOnlyOverTime");
		}

		// A defence that protects only the player is spent only on a hit that reaches him. "Only the
		// player" is read from the game data and the target: it lands on him and has no effect radius -
		// Rampart, Damnation, Arm's Length, a barrier aimed at himself - while Reprisal, Shake It Off or
		// Heart of Corundum on the other tank reach beyond him and stay free (concept 13, A233).
		if (IBaseAction.SelfProtectionHitsMe == false && Info.EffectRange == 0
			&& PreviewTarget.Value.Target is { } protectedOne && Player.Object is { } self
			&& protectedOne.GameObjectId == self.GameObjectId)
		{
			return ActionTracer.Reject(this, "ProtectsOnlyYouAndTheHitMissesYou");
		}

		// An outward mitigation in the single defence - Reprisal, which lowers what the enemies around the player deal -
		// when the hit misses him and goes only to members whose tankbuster needs nothing from him: under Hallowed Ground
		// past it, or a measured hit small enough (TankbusterHelp). Help aimed at those members stays out by the target
		// selection; this is the same decision for what aims at no member. A BossModReborn prediction without a target
		// keeps the action in (A374, A1796).
		if (IBaseAction.SelfProtectionHitsMe == false && !IBaseAction.ForceEnable && !IBaseAction.AreaDefenceRunning
			&& !IBaseAction.HealPathRunning && !IBaseAction.CommandedDefenceRunning && Info.EffectRange > 0
			&& DefensiveValues.For(ID) != default && TankbusterHelp.OnlyForMembersNeedingNothing())
		{
			return ActionTracer.Reject(this, "NoTankbusterHereNeedsIt");
		}

		// In the single defence, what helps every member at a raidwide - a debuff on the enemy, a mitigation around the player -
		// waits for the one announced beyond it while whoever the tankbuster strikes is covered without it. The tankbuster plan answers the same question with its own figures, and what it
		// spends goes (concept 08, "Gegner-Debuffs am Tankbuster und am Raidwide", A1319, A1604).
		if (IBaseAction.SelfProtectionHitsMe != null && !IBaseAction.ForceEnable && !IBaseAction.AreaDefenceRunning
			&& !IBaseAction.HealPathRunning && !IBaseAction.CommandedDefenceRunning
			&& IBaseAction.AllowedDefenceOnSelf?.Contains(ID) != true && CustomRotation.KeepsPartyHelpForRaidwide(this))
		{
			return ActionTracer.Reject(this, "KeptForTheRaidwide");
		}

		// In a pull such a debuff waits, like every mitigation but the short one, until the player's measured fall needs it
		// (concept 09, "Die Abwehr im Pull", A1331).
		if (IBaseAction.SelfProtectionHitsMe != null && !IBaseAction.ForceEnable && !IBaseAction.AreaDefenceRunning
			&& !IBaseAction.HealPathRunning && !IBaseAction.CommandedDefenceRunning && CustomRotation.EnemyDebuffHeldInPull(this))
		{
			return ActionTracer.Reject(this, "WaitsForTheMeasuredFall");
		}

		// While a kept channel runs - Flamethrower, Apokalypsis, Chelonian Gate - any other action ends it (effect texts). What
		// a safety path asks for - a heal, the defence, an interrupt, a cleanse, a raise, a provoke, a knockback guard -, the
		// channel's follow-up and what the player presses still go: safety comes first (A380, A733).
		if (DataCenter.KeptChannelRunning && !IBaseAction.ForceEnable && !SafetyMayEndAChannel(ID)
			&& !DataCenter.IsFollowUpOfKeptChannel(ID))
		{
			return ActionTracer.Reject(this, "KeepsTheChannel");
		}

		// While the tankbuster plan or an invulnerability makes it unneeded, no rated defence aimed at the
		// player goes out beyond what the plan spends - own mitigation, own barrier, Reprisal around him
		// alike - from whichever path the rotation spends it. Help aimed at another member stays free, so do
		// the heal paths (Heart of Corundum heals a tank Superbolide left at 1 HP), the single defence while
		// the player commands it, and in the area defence what reaches beyond the player (concept 09, "Gemessener Tankbuster: das geringste
		// Mittel").
		if (IBaseAction.HoldDefenceOnSelf && !IBaseAction.ForceEnable
			&& !IBaseAction.HealPathRunning && !IBaseAction.CommandedDefenceRunning
			&& (Info.EffectRange == 0 || !IBaseAction.AreaDefenceRunning)
			&& IBaseAction.AllowedDefenceOnSelf?.Contains(ID) != true
			&& PreviewTarget.Value.Target is { } heldOne && Player.Object is { } holder
			&& heldOne.GameObjectId == holder.GameObjectId
			&& DefensiveValues.For(ID) != default)
		{
			return ActionTracer.Reject(this, "HeldForTheInvulnerability");
		}

		// No healer alive and nothing but an attack on the player opening the defence: a rated defence aimed at him
		// goes only once it is back before the next tankbuster on him is due - the hit takes more than the auto-attacks
		// in the same window, and what covers it covers those too (A361). The same exceptions as the hold above.
		if (IBaseAction.KeepDefenceForTankbusterIn is { } due && !IBaseAction.ForceEnable
			&& !IBaseAction.HealPathRunning && !IBaseAction.CommandedDefenceRunning
			&& (Info.EffectRange == 0 || !IBaseAction.AreaDefenceRunning)
			&& PreviewTarget.Value.Target is { } keptOne && Player.Object is { } keeper
			&& keptOne.GameObjectId == keeper.GameObjectId
			&& DefensiveValues.For(ID) != default
			&& !BackBefore(due))
		{
			return ActionTracer.Reject(this, "KeptForTheNextTankbuster");
		}

		// Help aimed at another member that takes away what the tankbuster plan cannot do without - the
		// same button, recast group or gauge - waits for the plan's member, unless the member it helps wins
		// the triage: a healer in the critical class, or a tank there while the player is not (concept 09,
		// "Andere Pfade, die dem Plan ein Glied nehmen", K2-K4). A command is the player's own decision.
		if (!IBaseAction.ForceEnable && Setting.IsFriendly
			&& PreviewTarget.Value.Target is { } helped && Player.Object is { } helper
			&& helped.GameObjectId != helper.GameObjectId
			&& CustomRotation.HelpTakesNeededMember(this) && !CustomRotation.HelpWinsTriage(helped))
		{
			return ActionTracer.Reject(this, "TakesWhatTheTankbusterPlanNeeds");
		}

		// A damage area of its own stays where it is laid; a pack still on the move walks out of it (concept 03, A350). Laid at the player's feet or around the target, as the action's range says. An
		// action reached only through another button - a ninjutsu, a step of Ten Chi Jin - cannot sit on a hotbar
		// (IsPlayerAction): it is decided where its sequence begins, and the rotation asks there. An area that is only the
		// additional effect of a hit is weighed by the rotation against the hit (ActionTooltip.LaysDamageArea).
		if (Service.Config.DamageAreasWhereEnemiesStay && !IBaseAction.ForceEnable && Action.IsPlayerAction
			&& ActionTooltip.LaysDamageArea(ID)
			&& !CustomRotation.DamageAreaSettled(Info.Range > 0 ? PreviewTarget.Value.Target?.Position : Player.Object?.Position,
				Info.EffectRange))
		{
			return ActionTracer.Reject(this, "EnemiesInTheAreaNotSettled");
		}

		Target = PreviewTarget.Value;

		if (IBaseAction.ProtectivePathRunning)
		{
			_ = IBaseAction.ProtectiveChoices.Add(ID);
		}

		ActionTracer.Accept(this);
		return true;
	}

	private bool IsTimeToKillValid()
	{
		// Concept 03, "Das Ende der Gruppe" (A591): until the last hostile in combat falls, not the average one.
		return !HeldForTheNextFight(null);
	}

	/// <inheritdoc/>
	public unsafe bool Use()
	{
		if (Player.Object == null)
		{
			return false;
		}

		var actionManager = ActionManager.Instance();
		if (actionManager == null)
		{
			return false;
		}

		var target = Target;
		var adjustId = AdjustedID;
		if (TargetInfo.IsTargetArea)
		{
			// UseActionLocation is not queued: before the full recast the server refuses it (ChargeReturned). Asked again next frame.
			if (!target.Position.HasValue || !Cooldown.ChargeReturned)
			{
				return false;
			}

			var loc = target.Position.Value;
			return actionManager->UseActionLocation(ActionType.Action, adjustId, Player.Object.GameObjectId, &loc);
		}

		var targetId = target.Target?.GameObjectId ?? Player.Object.GameObjectId;
		if (targetId == 0 || Svc.Objects.SearchById(targetId) == null)
		{
			return false;
		}

		var used = actionManager->UseAction(ActionType.Action, adjustId, targetId);
		if (used)
		{
			RecordOwnPress(adjustId, targetId);
		}

		return used;
	}

	/// <inheritdoc/>
	public override string ToString()
	{
		return Name;
	}

}