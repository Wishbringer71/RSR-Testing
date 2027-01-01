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
	/// Whether the area combo may start on the enemies its opener was just chosen for, asked after the opener's
	/// <c>CanUse</c> (concept 02, "Allein und ohne Haltung: die Flächen-Combo nach ihrem Schaden", A1619).
	/// </summary>
	private protected virtual bool AreaComboPays => true;

	/// <summary>
	/// The answer of <see cref="AreaComboPays"/>: always while the tank holds a further enemy for others - his stance, a
	/// party, an enemy no other tank holds -, since every hit on it keeps it on him; else where the area combo deals at least the single-target
	/// <paramref name="chain"/> per GCD, by the tooltips at the player's level. True where a text states no potency.
	/// </summary>
	private protected static bool HoldsForOthersOrOutdamages(IBaseAction opener, IBaseAction second, params ReadOnlySpan<IBaseAction> chain)
	{
		if (HasTankStance && DataCenter.PartyMembers.Count > 1 && LoosePack.AnyToHold(opener.Target.AffectedTargets, HostileTarget))
		{
			return true;
		}

		return !TryPotencyPerGcd(out var area, opener, second) || !TryPotencyPerGcd(out var single, chain)
			|| area * (opener.Target.AffectedTargets?.Length ?? 1) >= single;
	}

	/// <summary>The mean potency of the learned steps of a combo on one enemy, each by its combo potency where it has one.</summary>
	private protected static bool TryPotencyPerGcd(out float mean, params ReadOnlySpan<IBaseAction> steps)
	{
		mean = 0f;
		var learned = 0;
		foreach (var step in steps)
		{
			if (!step.EnoughLevel)
			{
				continue;
			}

			if (!ActionTooltip.TryStatedComboPotency(step.ID, out var potency) && !ActionTooltip.TryStatedPotency(step.ID, out potency))
			{
				return false;
			}

			mean += potency;
			learned++;
		}

		if (learned == 0)
		{
			return false;
		}

		mean /= learned;
		return true;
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

	/// <summary>
	/// Whether <see cref="AreaForEscapingEnemy"/> takes this enemy in the same GCD, so the ranged attack on it waits: the area
	/// combo raises enmity as much and hits everybody around (concept 02, A1620).
	/// </summary>
	private bool AreaFetches(IBattleChara enemy)
	{
		return InCombat && DataCenter.PartyMembers.Count > 1 && !NoRoomForAreaCombo && LoosePack.IsLoose(enemy)
			&& AreaCombo(out var area) && Strikes(area as IBaseAction, enemy);
	}

	/// <summary>
	/// Returns whether this action would hit the enemy, as its target or among its affected targets; false without an
	/// action.
	/// </summary>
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
