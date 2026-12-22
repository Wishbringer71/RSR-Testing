using Dalamud.Game.ClientState.Objects.SubKinds;
using FFXIVClientStructs.FFXIV.Client.Game;

namespace RotationSolver.Rotations;

public partial class CustomRotation
{
	private static uint _dynamicTraced;
	private static DateTime _dynamicTracedAt;

	/// <summary>
	/// Concept 03, "Dynamische Rotation: geht eine Aktion nicht, kommt eine Alternative" (A930), D2: the GCD has stood free in
	/// a fight for longer than a GCD and the rotation chose none - its own conditions hold every GCD, as the samurai's Kenki
	/// guards did for 28 s (A923, A925). Then the rotation's damage GCD with the highest potency its text states goes that the
	/// game takes now, asked without the rotation's own conditions but with every central check. Not during a sequence a
	/// foreign GCD breaks (mudras, Ten Chi Jin, dance steps), nor while the rotation waits for a step it has sent to show
	/// (<see cref="WaitingForActionUpdate"/>, under which GCD() holds on purpose; D2 would bypass that hold, A1052), not for limited jobs (Final Sting and Self-destruct state the
	/// highest potency and cost the life), not in PvP, and not while a raise is due.
	/// An action whose button shows another one of this rotation is passed over for that one, whose own target and movement
	/// checks count (<see cref="ShowsAnotherOwnAction"/>), and none goes that would carry the player (<see cref="Leaps"/>, A1268).
	/// </summary>
	private IBaseAction? DynamicFallback()
	{
		if (!DataCenter.InCombat || DataCenter.IsPvP || DataCenter.DefaultGCDTotal <= 0f
			|| GcdIdleWatch.IdleSeconds < DataCenter.DefaultGCDTotal || DataCenter.DeathTarget != null || WaitingForActionUpdate
			|| Player is not { } player || player.ClassJob.Value.IsLimitedJob
			|| StatusHelper.PlayerHasStatus(true, StatusID.Mudra, StatusID.TenChiJin, StatusID.StandardStep, StatusID.TechnicalStep))
		{
			return null;
		}

		IBaseAction? best = null;
		var bestPotency = 0f;
		IBaseAction.IgnoreRotationChecks = true;
		try
		{
			foreach (var action in AllBaseActions)
			{
				if (!action.Info.IsGeneralGCD || !ActionTooltip.TryStatedPotency(action.AdjustedID, out var potency)
					|| potency <= bestPotency || ShowsAnotherOwnAction(action) || !action.CanUse(out _) || Leaps(action)
					|| !GameTakes(action, player))
				{
					continue;
				}

				best = action;
				bestPotency = potency;
			}
		}
		finally
		{
			IBaseAction.IgnoreRotationChecks = false;
		}

		if (best != null && (best.ID != _dynamicTraced || (DateTime.Now - _dynamicTracedAt).TotalSeconds >= DataCenter.DefaultGCDTotal))
		{
			_dynamicTraced = best.ID;
			_dynamicTracedAt = DateTime.Now;
			DefenseTrace.Line($"dynamic rotation: {best.Name} instead of none - no GCD for {GcdIdleWatch.IdleSeconds:F1} s");
		}

		return best;
	}

	/// <summary>
	/// Whether the button of <paramref name="action"/> shows another action this rotation has of its own. Pressed is what the
	/// button shows, checked would be the button: Astral Flow aims at the player and has no cast time, and under Ifrit's Favor
	/// it sent Crimson Cyclone at the player, past the check that held the dash (A1268).
	/// </summary>
	private bool ShowsAnotherOwnAction(IBaseAction action)
	{
		var shown = action.AdjustedID;
		if (shown == action.ID)
		{
			return false;
		}

		foreach (var other in AllBaseActions)
		{
			if (other.ID == shown)
			{
				return true;
			}
		}

		return false;
	}

	/// <summary>
	/// Whether <paramref name="action"/> would carry the player: how far a leap may go is the rotation's own setting, which
	/// the fallback does not ask. At the target a leap moves nobody and is only damage.
	/// </summary>
	private static bool Leaps(IBaseAction action)
		=> action.Setting.SpecialType switch
		{
			SpecialActionType.None or SpecialActionType.MeleeRangedAttack => false,
			SpecialActionType.HostileMovingAttack => action.Target.Target is not { } target || !ActionTargetInfo.StandsAtTarget(target),
			_ => true,
		};

	private static unsafe bool GameTakes(IBaseAction action, IPlayerCharacter player)
	{
		var manager = ActionManager.Instance();
		return manager != null
			&& manager->GetActionStatus(ActionType.Action, action.AdjustedID, action.Target.Target?.GameObjectId ?? player.GameObjectId) == 0;
	}
}
