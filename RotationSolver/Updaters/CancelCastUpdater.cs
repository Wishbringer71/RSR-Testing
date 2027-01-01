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
			_healCast = default;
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

	private static bool ShouldStopHealing(IPlayerCharacter player, IBattleChara? castTarget) => HealMadeNeedlessByOthers(player, castTarget);
}
