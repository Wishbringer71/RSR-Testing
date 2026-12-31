namespace RotationSolver.Rotations.Limited.Beastmaster;

/// <summary>
/// Concept 01, B7 (A1263): a familiar the damage over time on it would fell leaves before that. Challenge takes the enemies off it, not the
/// poison; fallen it misses every fight left on the board, sent off it comes back with the HP it left with.
/// </summary>
public sealed partial class BST_Reborn
{
	// The familiar last sent off by this rule, until it is gone, and the time added ahead for the rest of the session once one
	// fell all the same.
	private static BeastmasterPet _poisonSent = BeastmasterPet.None;
	private static bool _poisonFell;
	private static bool _poisonGoing;
	private static uint _poisonHp;
	private static DateTime _poisonTick = DateTime.MinValue;
	private static float _poisonLeadAdded;

	// What the ticks take from the familiar before it could be gone, if it is sent off a GCD later: one GCD to the next weave
	// window plus the measured time of a retreat (B6) - a GCD while none has been measured.
	private static uint PoisonBeforeGone => FamiliarDot.Ahead(Familiar, DataCenter.DefaultGCDTotal + _poisonLeadAdded
		+ (_leaveSeconds > 0f ? _leaveSeconds : DataCenter.DefaultGCDTotal));

	// For the potion's mark (concept 21, items, rule 7): with another horn ready the retreat costs nothing, so no potion goes for the poison.
	private static uint PoisonForPotion => ReplacementHornReady ? 0u : PoisonBeforeGone;

	// Without the holds of the cycle: gone it is either way, only a few seconds sooner. While you are at your floor (K9 rule 1) it goes
	// on covering you until it falls.
	private bool LeaveBeforePoison(out IAction? act)
	{
		act = null;
		var familiar = Familiar;
		if (familiar == null || familiar.IsDead || familiar.CurrentHp == 0 || ActiveBattlehorn == 0 || FamiliarLeaving)
		{
			return false;
		}

		var loss = PoisonBeforeGone;
		if (loss < familiar.CurrentHp || (IsCoveredByFamiliar && Player is { } player && player.GetHealthRatio() <= PlayerHpFloor))
		{
			return false;
		}

		var release = ReleaseRetreatsFamiliar && HasOneWithNature
			&& EffectiveNature((HornOrder)ActiveBattlehorn) == OneWithNatureOrder.Tempered && TemperedReleaseNow(out act);
		if (!release && !PartingBlowPvE.CanUse(out act))
		{
			return false;
		}

		if (_poisonSent == CurrentPet)
		{
			return true;
		}

		_poisonSent = CurrentPet;
		_poisonFell = false;
		_poisonGoing = false;
		_poisonHp = familiar.CurrentHp;
		_poisonTick = FamiliarDot.Last.At;
		TraceHorn($"{(HornOrder)ActiveBattlehorn} ({CurrentPet}) leaves by {(release ? "its Release" : "Parting Blow")} before its poison fells it: "
			+ $"{familiar.CurrentHp} HP, {loss} before it could be gone a GCD later{(ReplacementHornReady ? string.Empty : ", no other horn ready")}");
		return true;
	}

	// Whether the poison felled the familiar this rule sent off after all: a tick that took at least what it had last. That it reads
	// as dead says nothing - every familiar does from being sent off until it is gone (A637).
	/// <summary>
	/// Follows the familiar the poison rule sent off: notes whether a tick took at least the HP it had last and, once
	/// it is gone, sends the next one off a GCD earlier if the poison felled it. That it reads as dead proves nothing.
	/// Drops the watch when the retreat was not used and is no longer due.
	/// </summary>
	private static void CheckPoisonRetreat(bool leaving)
	{
		if (_poisonSent == BeastmasterPet.None)
		{
			return;
		}

		if (ActiveBattlehorn != 0 && CurrentPet == _poisonSent)
		{
			var (at, amount) = FamiliarDot.Last;
			if (at != _poisonTick)
			{
				_poisonTick = at;
				_poisonFell |= amount >= _poisonHp;
			}

			if (Familiar is { CurrentHp: > 0 and var hp })
			{
				_poisonHp = hp;
			}

			_poisonGoing |= leaving;

			// Proposed, not used, and no longer due: a cure or the end of the poison.
			if (!_poisonGoing && !_poisonFell && PoisonBeforeGone < _poisonHp)
			{
				_poisonSent = BeastmasterPet.None;
			}

			return;
		}

		if (_poisonFell)
		{
			_poisonLeadAdded += DataCenter.DefaultGCDTotal;
			DefenseTrace.Line($"horn poison: {_poisonSent} fell before it was gone - sent off {_poisonLeadAdded:F1} s earlier from now on");
		}
		else if (_poisonGoing)
		{
			DefenseTrace.Line($"horn poison: {_poisonSent} was gone with {_poisonHp} HP left");
		}

		_poisonSent = BeastmasterPet.None;
	}
}
