namespace RotationSolver.Rotations;

public partial class CustomRotation
{
	// The enemy and its count of own hits the last line named: the choice is made every frame, the line once per hit.
	private static (ulong Enemy, int Hits) _escapeTraced;
	private static readonly List<IBattleChara> _escaping = [];

	/// <summary>The next step of a tank's area combo around himself; false for every other job.</summary>
	private protected virtual bool AreaCombo(out IAction? act)
	{
		act = null;
		return false;
	}

	/// <summary>
	/// Whether another GCD in between would cost the job something it cannot use later: a running cartridge chain, or a stack
	/// of a buff that ends before its last use.
	/// </summary>
	private protected virtual bool NoRoomForAreaCombo => false;

	/// <summary>Whether a GCD in between leaves <paramref name="stacks"/> of <paramref name="status"/> too little time.</summary>
	private protected static bool StacksRunOut(byte stacks, StatusID status)
	{
		return stacks > 0 && StatusHelper.PlayerWillStatusEndGCD(stacks, 0, true, status);
	}

	/// <summary>
	/// Concept 02, "Ein Gegner, den der Tank erst einmal getroffen hat, geht vor den Einzelzielketten" (A1426): a tank's area
	/// combo in place of <paramref name="chosen"/>, where that misses an enemy about to leave him and the combo reaches it.
	/// An action that hits it anyway stays, whatever its shape.
	/// </summary>
	private bool AreaForEscapingEnemy(IAction? chosen, out IAction? act)
	{
		act = null;
		if (DataCenter.Role != JobRole.Tank || DataCenter.IsPvP || !InCombat || DataCenter.PartyMembers.Count <= 1
			|| !HasTankStance || Player is not { } player)
		{
			return false;
		}

		var chosenAction = chosen as IBaseAction;
		if (chosenAction?.Setting.IsFriendly == true)
		{
			return false;
		}

		_escaping.Clear();
		foreach (var enemy in DataCenter.AllHostileTargets)
		{
			if (enemy != null && LoosePack.MayEscape(enemy, player.GameObjectId) && !Strikes(chosenAction, enemy))
			{
				_escaping.Add(enemy);
			}
		}

		if (_escaping.Count == 0 || NoRoomForAreaCombo || !AreaCombo(out act))
		{
			act = null;
			return false;
		}

		foreach (var enemy in _escaping)
		{
			if (!Strikes(act as IBaseAction, enemy))
			{
				continue;
			}

			var traced = (enemy.GameObjectId, LoosePack.HitsOn(enemy.GameObjectId));
			if (_escapeTraced != traced)
			{
				_escapeTraced = traced;
				DefenseTrace.Line($"enmity: area first - {act?.Name} instead of {chosen?.Name ?? "nothing"}, {enemy.Name.TextValue} has "
					+ $"{traced.Item2} hits of yours and attacks {(enemy.TargetObjectId == player.GameObjectId ? "you" : "a member who is no tank")}");
			}

			return true;
		}

		act = null;
		return false;
	}

	private static bool Strikes(IBaseAction? action, IBattleChara enemy)
	{
		if (action == null)
		{
			return false;
		}

		if (action.Target.Target?.GameObjectId == enemy.GameObjectId)
		{
			return true;
		}

		foreach (var hit in action.Target.AffectedTargets ?? [])
		{
			if (hit?.GameObjectId == enemy.GameObjectId)
			{
				return true;
			}
		}

		return false;
	}
}
