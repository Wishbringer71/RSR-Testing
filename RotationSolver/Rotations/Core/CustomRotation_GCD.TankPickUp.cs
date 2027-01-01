using ECommons.DalamudServices;
using ECommons.ExcelServices;

namespace RotationSolver.Rotations;

public partial class CustomRotation
{
	// A1035: the enemy the last pick-up line named, and when the pick-up was last asked; cleared once the enemy is no longer to
	// be provoked or the question paused for a GCD (Provoke's status flag off), so a later turn is traced again.
	private static ulong _pickUpTraced;
	private static DateTime _pickUpAskedAt = DateTime.MinValue;

	// Kept as one delegate: CanUse runs every frame.
	private static readonly Func<IBattleChara, bool> AttacksMemberNoTank = static enemy =>
		Svc.Objects.SearchById(enemy.TargetObjectId) is IBattleChara victim && !victim.IsJobCategory(JobRole.Tank)
		&& !LoosePack.IsLedInVain(enemy);

	/// <summary>
	/// Concept 02, "Ein Gegner auf einem Nicht-Tank, während Herausforderung abklingt" (A1035): a tank's ranged attack
	/// on an enemy that attacks a member who is no tank, while Provoke does not come back within this GCD. The tank's
	/// own <c>ProvokeGCD</c> names its ranged attack; the target is the first provoke candidate in its reach that
	/// attacks such a member - an enemy to be taken from a co-tank stays Provoke's. The ranged attacks keep the combo
	/// (sheet <c>PreservesCombo</c>). Where the area combo reaches the enemy it goes first, twice at most; an enemy whose
	/// enmity the tank leads already gets neither (A1620).
	/// </summary>
	protected bool TankRangedPickUp(IBaseAction ranged, out IAction? act)
	{
		act = null;
		var now = DateTime.UtcNow;
		if (_pickUpTraced != 0 && (!IsProvokeCandidate(_pickUpTraced) || (now - _pickUpAskedAt).TotalSeconds > DataCenter.DefaultGCDTotal))
		{
			_pickUpTraced = 0;
		}

		_pickUpAskedAt = now;

		if (DataCenter.Role != JobRole.Tank || DataCenter.IsPvP || DataCenter.ProvokeCandidates.Count == 0)
		{
			return false;
		}

		// Without his stance the attack does not lift him over the healer's enmity (A1390).
		if (!HasTankStance)
		{
			return false;
		}

		// Provoke, when it comes within this GCD, sets the enemy at the top of the enmity list by itself.
		if (Presses(ProvokePvE) && ProvokePvE.Cooldown.ReadyWithin(DataCenter.DefaultGCDRemain))
		{
			return false;
		}

		if (!ranged.CanUse(out act, targetFilter: AttacksMemberNoTank))
		{
			return false;
		}

		if (ranged.Target.Target is not { } enemy)
		{
			return true;
		}

		if (AreaFetches(enemy))
		{
			act = null;
			return false;
		}

		if (enemy.GameObjectId != _pickUpTraced)
		{
			_pickUpTraced = enemy.GameObjectId;
			DefenseTrace.Line($"tank ranged pick-up: {ranged.Name} on {enemy.Name.TextValue} - it attacks a member who is no tank, your enmity {(enemy.OwnEnmity() is { } own ? $"{own} %" : "none yet")}, "
				+ $"Provoke ready in {(Presses(ProvokePvE) ? ProvokePvE.Cooldown.RecastTimeRemainOneCharge : 0f):F0} s");
		}

		return true;
	}

	/// <summary>Returns whether the object with this id is among the enemies a tank should provoke now.</summary>
	private static bool IsProvokeCandidate(ulong id)
	{
		foreach (var candidate in DataCenter.ProvokeCandidates)
		{
			if (candidate.GameObjectId == id)
			{
				return true;
			}
		}

		return false;
	}
}
