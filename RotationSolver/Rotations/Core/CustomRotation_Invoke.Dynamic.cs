using Dalamud.Game.ClientState.Objects.SubKinds;
using FFXIVClientStructs.FFXIV.Client.Game;

namespace RotationSolver.Rotations;

public partial class CustomRotation
{
	private static uint _dynamicTraced;
	private static DateTime _dynamicTracedAt;

	// The GCDs this rotation has chosen by itself since it was loaded: one behind a switch the player turned off is never
	// among them (A1449).
	private readonly HashSet<uint> _ownGcds = [];
	// The fallback has stepped in and the rotation has chosen no GCD since: the same hold goes on (A1449).
	private bool _holdGoesOn;
	// GCD() gave none because RSR pauses on purpose - a channel kept, a mechanic that forbids acting - not because the
	// rotation's conditions refused every GCD (A1541).
	private bool _gcdHeldOnPurpose;

	/// <summary>
	/// Returns the rotation's own GCD and notes it as one the rotation uses; without one it returns the fallback GCD,
	/// which may be null. An action the player queued is passed on without being noted.
	/// </summary>
	private IAction? OwnGcdOrFallback(IAction? own)
	{
		if (own == null)
		{
			var fallback = DynamicFallback();
			_holdGoesOn |= fallback != null;
			return fallback;
		}

		// One the player queued says nothing about what the rotation chooses, nor that it chooses again (A1564).
		if (ReferenceEquals(own, DataCenter.CommandNextAction))
		{
			return own;
		}

		_ = _ownGcds.Add(own.ID);
		_holdGoesOn = false;
		return own;
	}

	/// <summary>
	/// Concept 03, "Dynamische Rotation: geht eine Aktion nicht, kommt eine Alternative" (A930), D2: the GCD has stood free in
	/// a fight for longer than a GCD and the rotation chose none - its own conditions hold every GCD, as the samurai's Kenki
	/// guards did for 28 s (A923, A925). Then the rotation's damage GCD goes that brings the highest potency its text states for
	/// the time it takes of the GCD and that the game takes now, asked without the rotation's own conditions but with every
	/// central check; under Perfect Balance only a weaponskill
	/// with a form (A1756). Not during a sequence a
	/// foreign GCD breaks (mudras, Ten Chi Jin, dance steps), nor while GCD() pauses on purpose (a sent step still to show, a
	/// mechanic that forbids acting, a channel kept until its hit, Guard and Recuperate in PvP; A1052, A1541), not an action that costs the life (Final Sting and
	/// Self-destruct state the highest potency), and not while a raise is due. A GCD the rotation has chosen before goes ahead
	/// of the others, and once the fallback has stepped in, the next GCD of the same hold comes without the wait (A1449).
	/// An action whose button shows another one of this rotation is passed over for that one, whose own target and movement
	/// checks count (<see cref="ShowsAnotherOwnAction"/>), and none goes that would carry the player (<see cref="Leaps"/>, A1268).
	/// </summary>
	private IBaseAction? DynamicFallback()
	{
		if (!DataCenter.InCombat)
		{
			_holdGoesOn = false;
			return null;
		}

		if (DataCenter.DefaultGCDTotal <= 0f || GcdIdleWatch.IdleSeconds <= 0f
			|| (!_holdGoesOn && GcdIdleWatch.IdleSeconds < DataCenter.DefaultGCDTotal)
			|| DataCenter.DeathTarget != null || _gcdHeldOnPurpose || Player is not { } player
			|| StatusHelper.PlayerHasStatus(true, StatusID.Mudra, StatusID.TenChiJin, StatusID.StandardStep, StatusID.TechnicalStep))
		{
			return null;
		}

		IBaseAction? best = null;
		var bestRate = 0f;
		var bestIsOwn = false;
		var opensChakra = StatusHelper.PlayerHasStatus(true, StatusID.PerfectBalance);
		IBaseAction.IgnoreRotationChecks = true;
		try
		{
			foreach (var action in AllBaseActions)
			{
				var isOwn = _ownGcds.Contains(action.ID);
				if (!action.Info.IsGeneralGCD || (bestIsOwn && !isOwn)
					|| !ActionTooltip.TryStatedPotency(action.AdjustedID, out var potency))
				{
					continue;
				}

				var rate = PotencyPerSecond(action, potency);
				if ((bestIsOwn == isOwn && rate <= bestRate)
					|| ActionTooltip.IncapacitatesSelf(action.AdjustedID) || (opensChakra && !ActionTooltip.ChangesForm(action.AdjustedID))
					|| ShowsAnotherOwnAction(action) || !action.CanUse(out _) || Leaps(action)
					|| !GameTakes(action, player))
				{
					continue;
				}

				best = action;
				bestRate = rate;
				bestIsOwn = isOwn;
			}
		}
		finally
		{
			IBaseAction.IgnoreRotationChecks = false;
		}

		if (best != null && (best.ID != _dynamicTraced || (DateTime.UtcNow - _dynamicTracedAt).TotalSeconds >= DataCenter.DefaultGCDTotal))
		{
			_dynamicTraced = best.ID;
			_dynamicTracedAt = DateTime.UtcNow;
			DefenseTrace.Line($"dynamic rotation: {best.Name} instead of none - no GCD for {GcdIdleWatch.IdleSeconds:F1} s");
		}

		return best;
	}

	/// <summary>
	/// The potency for each second the action keeps the GCD: its recast at the player's speed, at least its cast time.
	/// </summary>
	private static float PotencyPerSecond(IBaseAction action, float potency)
	{
		var recast = ActionManagerHelper.GetAdjustedRecastTime(action.AdjustedID);
		return potency / Math.Max(recast > 0f ? recast : DataCenter.DefaultGCDTotal, action.Info.CastTime);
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

	/// <summary>
	/// Returns whether the game itself would accept this action now on its chosen target, or on the player when it has
	/// none.
	/// </summary>
	private static unsafe bool GameTakes(IBaseAction action, IPlayerCharacter player)
	{
		var manager = ActionManager.Instance();
		return manager != null
			&& manager->GetActionStatus(ActionType.Action, action.AdjustedID, action.Target.Target?.GameObjectId ?? player.GameObjectId) == 0;
	}
}
