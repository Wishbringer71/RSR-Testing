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

		_poisonSent = CurrentPet;
		_poisonFell = false;
		TraceHorn($"{(HornOrder)ActiveBattlehorn} ({CurrentPet}) leaves by {(release ? "its Release" : "Parting Blow")} before its poison fells it: "
			+ $"{familiar.CurrentHp} HP, {loss} before it could be gone a GCD later{(ReplacementHornReady ? string.Empty : ", no other horn ready")}");
		return true;
	}

	// Once the familiar this rule sent off is gone: whether it was seen dead on its way out, or the team list shows 0 HP for it.
	private static void CheckPoisonRetreat()
	{
		if (_poisonSent == BeastmasterPet.None)
		{
			return;
		}

		if (ActiveBattlehorn != 0)
		{
			_poisonFell |= CurrentPet == _poisonSent && Familiar is { IsDead: true };
			return;
		}

		if (AgentHealth(_poisonSent) is { } listed)
		{
			var left = _poisonFell ? 0u : listed;
			if (left == 0u)
			{
				_poisonLeadAdded += DataCenter.DefaultGCDTotal;
			}

			DefenseTrace.Line(left == 0u
				? $"horn poison: {_poisonSent} fell before it was gone - sent off {_poisonLeadAdded:F1} s earlier from now on"
				: $"horn poison: {_poisonSent} was gone with {left} HP left");
		}

		_poisonSent = BeastmasterPet.None;
	}
}
