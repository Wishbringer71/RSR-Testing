using Dalamud.Game.ClientState.Objects.SubKinds;
using ECommons.DalamudServices;
using ECommons.GameHelpers;
using FFXIVClientStructs.FFXIV.Client.Game.UI;

namespace RotationSolver.Updaters;

internal static partial class CancelCastUpdater
{
#pragma warning disable IDE0044
	private static RandomDelay _tarStopCastDelay = new(() => Service.Config.StopCastingDelay);
#pragma warning restore IDE0044
	private static uint _lastCastActionId;
	private static ulong _lastCastTargetId;

	internal static unsafe void UpdateCancelCast()
	{
		SettleEmergencyCancel();
		var player = Player.Object;
		if (player == null || !player.IsCasting || !DataCenter.State)
		{
			_singleHealCast = default;
			_ = _tarStopCastDelay.Delay(false);
			_lastCastActionId = 0;
			_lastCastTargetId = 0;
			return;
		}

		if (player.CastActionId != _lastCastActionId || player.CastTargetObjectId != _lastCastTargetId)
		{
			_ = _tarStopCastDelay.Delay(false);
			_lastCastActionId = player.CastActionId;
			_lastCastTargetId = player.CastTargetObjectId;
		}

		var castTarget = Svc.Objects.SearchById(player.CastTargetObjectId) as IBattleChara;

		var tarDead = Service.Config.UseStopCasting
			&& castTarget != null
			&& castTarget.IsEnemy()
			&& castTarget.CurrentHp == 0;

		var stopForDeadTarget = _tarStopCastDelay.Delay(tarDead);

		var tarHasRaise = castTarget != null && castTarget.HasStatus(false, StatusHelper.RaiseStatus);

		// Cancel a raise another player lands first on the same body (A294). The status above comes only once
		// that raise has landed, so until then both casts ran to the end and ours spent its MP on a body
		// already up. Both casts and their target are on screen, the party list shows them side by side.
		var raiseLandsFirstElsewhere = RaiseLandsFirstElsewhere(player, castTarget);

		// Cancel a cast that would still be under way when acting does harm: a status that damages every action lies or lands,
		// or the end of a carried one punishes acting (A439, A1284).
		var castMeetsPenalty = ActionPenaltyWatch.WouldMeetLanding(player.TotalCastTime - player.CurrentCastTime, running: true);
		if (castMeetsPenalty)
		{
			ActionPenaltyWatch.NoteHold("own cast cancelled");
		}

		var tarHasGuard = DataCenter.IsPvP && Service.Config.PvpGuardCancel
			&& castTarget != null
			&& castTarget.IsEnemy()
			&& castTarget.HasStatus(false, StatusHelper.PvPGuardStatuses)
			&& ((ActionID)player.CastActionId).GetActionFromID(true, RotationUpdater.CurrentRotationActions)
				is IBaseAction { Setting.IgnoreGuard: false } casting && !ActionTooltip.HandlesGuard(casting.ID)
			&& !PvPDamageTaken.GuardHalved(castTarget);

		var bmrForceCancelCast = Service.Config.UseBmrTimeline
			&& (DataCenter.BMRForceCancelCast || DataCenter.BMRForceCancelCastAI);

		var emergency = EmergencyHealOverCast(player);

		if (stopForDeadTarget || castMeetsPenalty || tarHasRaise || raiseLandsFirstElsewhere || tarHasGuard || bmrForceCancelCast
			|| emergency != null || ShouldStopHealing(player, castTarget))
		{
			var uiState = UIState.Instance();
			if (uiState != null)
			{
				uiState->Hotbar.CancelCast();
				OwnCancelAt = DateTime.UtcNow;
				TraceCancel(player, stopForDeadTarget ? "target dead"
					: castMeetsPenalty ? "acting does harm before it ends" : tarHasRaise ? "target already raised"
					: raiseLandsFirstElsewhere ? "another raise lands first" : tarHasGuard ? "target under Guard"
					: bmrForceCancelCast ? "BossMod asks to cancel (mechanic or its AI)"
					: emergency != null ? $"{emergency.Name} #{emergency.AdjustedID} for a member about to die" : "heal no longer needed");
			}
		}
	}

	// One line per cast RSR cancels, with the reason, so an upload tells RSR's cancels from BossMod's and the game's (A629).
	private static void TraceCancel(IBattleChara player, string reason)
	{
		if (_cancelTraced.Action == player.CastActionId && (DateTime.UtcNow - _cancelTraced.At).TotalSeconds < player.TotalCastTime)
		{
			return;
		}

		_cancelTraced = (player.CastActionId, DateTime.UtcNow);
		DefenseTrace.Line($"cast cancelled by RSR: #{player.CastActionId} after {player.CurrentCastTime:F1} of {player.TotalCastTime:F1} s - {reason}");
	}

	/// <summary>
	/// "Stop single-target GCD heals once the target is above the threshold": the target of the heal being cast needed it
	/// when the cast began, healing by another has landed on him since, his health is above what it was then, and he no
	/// longer needs it (concept 07, "Einen Heilzauber abbrechen, den andere überflüssig gemacht haben", A545).
	/// </summary>
	/// <remarks>
	/// <para>It used to ask whether anybody still called for a heal spell. That flag reads the forecast as well, and the
	/// forecast drops out as soon as a falling trend levels off - with nobody healed, a heal begun for a predicted
	/// danger was broken off and begun again at the next hit. It also broke off casts that are no threshold heal at
	/// all: a barrier on a tank at full health, such as the Adloquium before Recitation runs out (A314). Both stayed
	/// hidden while the setting had no effect; it only reaches the casts since upstream 7.5.7.5 (A332).</para>
	///
	/// <para>Then it took any rise of the target's health for healing, and the own heal in flight for a need met. The
	/// option's text names another healer's healing. In one evening's log ten of eleven "heal stopped" came after the
	/// cast's own effect had arrived - the server had resolved it, the game ignored the cancel and the heal landed in
	/// full -, set off by the tick of natural regeneration (1 % of maximum HP) and the own heal counted ahead. So a cast whose
	/// own effect has arrived is no longer judged, and only healing by another counts (<see cref="HealFromOthers"/>).</para>
	/// </remarks>
	private static bool ShouldStopHealing(IPlayerCharacter player, IBattleChara? castTarget)
	{
		if (!Service.Config.StopHealingAfterThresholdExperimental2 || castTarget == null
			|| ((ActionID)player.CastActionId).GetActionFromID(true, RotationUpdater.CurrentRotationActions, RotationUpdater.CurrentDutyRotationActions)
				is not IBaseAction { Setting.GCDSingleHeal: true })
		{
			return false;
		}

		// A cast is new when it is not the one recorded or its bar has started over.
		if (_singleHealCast.Action != player.CastActionId || _singleHealCast.Target != castTarget.GameObjectId
			|| player.CurrentCastTime < _singleHealCast.Elapsed)
		{
			var downtime = CustomRotation.IsDowntimeHeal(player.CastActionId, castTarget.GameObjectId);
			_singleHealCast = (player.CastActionId, castTarget.GameObjectId, player.CurrentCastTime, NeedsHeal(castTarget, downtime), castTarget.CurrentHp,
				DateTime.UtcNow.AddSeconds(-player.CurrentCastTime), false, false, HealFromOthers.LandedTotal(castTarget.GameObjectId), downtime);
			return false;
		}

		_singleHealCast.Elapsed = player.CurrentCastTime;

		// The cast's own effect has arrived while its bar still runs: resolved, nothing left to stop.
		if ((uint)DataCenter.LastAction == player.CastActionId
			&& DataCenter.TimeSinceLastAction.TotalSeconds < player.CurrentCastTime)
		{
			return false;
		}

		if (!DataCenter.InCombat
			|| DataCenter.CommandNextAction?.AdjustedID == player.CastActionId
			|| !_singleHealCast.NeededAtStart || castTarget.CurrentHp <= _singleHealCast.HpAtStart
			|| NeedsHeal(castTarget, _singleHealCast.Downtime))
		{
			return false;
		}

		// The healing of others has to be what ends his need: he would still have it without them (A1318).
		HealFromOthers.Follow(castTarget);
		if (!HealFromOthers.LandedSince(castTarget.GameObjectId, _singleHealCast.Start) || !OthersMadeItNeedless(castTarget))
		{
			if (!_singleHealCast.Kept)
			{
				_singleHealCast.Kept = true;
				DefenseTrace.Line($"heal kept: {castTarget.Name.TextValue} rose from {_singleHealCast.HpAtStart} to "
					+ $"{castTarget.CurrentHp} HP during the cast, above the single heal threshold, not by the healing of others");
			}

			return false;
		}

		if (!_singleHealCast.Traced)
		{
			_singleHealCast.Traced = true;
			DefenseTrace.Line($"heal stopped: {castTarget.Name.TextValue} healed by others from {_singleHealCast.HpAtStart} to "
				+ $"{castTarget.CurrentHp} HP after {player.CurrentCastTime:F1} of {player.TotalCastTime:F1} s cast, above the "
				+ "single heal threshold");
		}

		return true;
	}
}
