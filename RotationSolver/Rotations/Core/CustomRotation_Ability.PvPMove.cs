using ECommons.DalamudServices;

namespace RotationSolver.Rotations;

public partial class CustomRotation
{
	private IBaseAction[]? _pvpMoves;

	/// <summary>
	/// The PvP actions of the job that move the player, read once: their type is set with the action (concept 25, "PvP:
	/// Bewegung").
	/// </summary>
	private IBaseAction[] PvPMoves
	{
		get
		{
			if (_pvpMoves == null)
			{
				List<IBaseAction> moves = [];
				foreach (var action in AllBaseActions)
				{
					if (action.Action.IsPvP && (IsForward(action) || IsBack(action)))
					{
						moves.Add(action);
					}
				}
				_pvpMoves = [.. moves];
			}
			return _pvpMoves;
		}
	}

	// Not a leap to a member (Guardian): it takes his damage and stays a protection.
	/// <summary>
	/// True for an action that moves the player forward: a fixed dash, a leap to an enemy, a leap to an enemy or
	/// member, or a move to a spot on the ground. False for a leap to a member only (Guardian), which takes his damage
	/// and stays a protection.
	/// </summary>
	private static bool IsForward(IBaseAction action)
		=> ActionTargetInfo.IsForwardMovingSpecialType(action.Setting.SpecialType)
			|| action.Setting.SpecialType == SpecialActionType.GroundTargetMove;

	// The placed object of these is where the player's own dash forward began (Hellsgate, Pole Star).
	/// <summary>
	/// True for an action that moves the player back: a fixed backward dash, a backstep that attacks an enemy, or a
	/// return to a placed object, which stands where the player's own dash forward began (Hellsgate, Pole Star).
	/// </summary>
	private static bool IsBack(IBaseAction action)
		=> action.Setting.SpecialType is SpecialActionType.FixedDistanceMoveBackward or SpecialActionType.HostileAttackBackstep
			or SpecialActionType.ObjectBasedMovement;

	/// <summary>
	/// The move a "Move Forward" or "Move Back" command asks for in PvP, for every job that has one (concept 25, "PvP:
	/// Bewegung", *Bewegungsbefehle*, A1349). A status the action grants or a last charge does not hold a command back. A
	/// button that carries another action (Doton on Shukuchi, Wyrmwind Thrust on Elusive Jump) moves nobody and is left out.
	/// </summary>
	private bool PvPCommandedMove(bool forward, bool gcd, out IAction? act)
	{
		act = null;
		if (!DataCenter.IsPvP)
		{
			return false;
		}

		foreach (var move in PvPMoves)
		{
			if (move.Info.IsRealGCD != gcd || (forward ? !IsForward(move) : !IsBack(move)) || move.AdjustedID != move.ID)
			{
				continue;
			}

			var type = move.Setting.SpecialType;
			// The selected enemy first: a damaging leap or a backstep takes its target like an attack otherwise.
			if (type is SpecialActionType.HostileMovingAttack or SpecialActionType.HostileMovingForward
					or SpecialActionType.HostileAttackBackstep
				&& Svc.Targets.Target is { } selected
				&& move.CanUse(out act, skipStatusProvideCheck: true, usedUp: true, skipAoeCheck: true,
					targetFilter: t => t.GameObjectId == selected.GameObjectId))
			{
				return true;
			}

			// Forward is where the player looks: without a selected target, the one in the cone of "Movement target angle".
			var target = forward && type != SpecialActionType.GroundTargetMove ? TargetType.Move : default;
			if (move.CanUse(out act, skipStatusProvideCheck: true, usedUp: true, skipAoeCheck: true, targetOverride: target))
			{
				return true;
			}
		}

		act = null;
		return false;
	}
}
