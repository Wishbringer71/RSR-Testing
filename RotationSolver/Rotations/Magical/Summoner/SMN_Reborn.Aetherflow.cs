namespace RotationSolver.Rotations.Magical.Summoner;

public sealed partial class SMN_Reborn
{
	private static long _burstSummonReadySince;

	/// <summary>
	/// Concept 01, "Die Necrotize der ungeraden Minute warten auf das Zwei-Minuten-Fenster", "Das Warten endet" (A952):
	/// whether the burst summon has stood ready for more than a GCD without being cast - then something else holds it
	/// (movement, a target out of range, another rule), and the Aetherflow gauge no longer waits for its window. Without
	/// this end the gauge waited for good, and Energy Drain, which needs it empty, waited with it.
	/// </summary>
	/// <param name="burstSummon">Summon Solar Bahamut, below its level Summon Bahamut.</param>
	private static bool BurstSummonHeldElsewhere(IBaseAction burstSummon)
	{
		// Counted from the pull: ready through a break, it would look held at the first GCD (A1672).
		if (!InCombat || !burstSummon.Cooldown.HasOneCharge)
		{
			_burstSummonReadySince = 0;
			return false;
		}

		var now = Environment.TickCount64;
		if (_burstSummonReadySince == 0)
		{
			_burstSummonReadySince = now;
			return false;
		}

		return TimeSpan.FromMilliseconds(now - _burstSummonReadySince).TotalSeconds > WeaponTotal;
	}

	/// <summary>
	/// Concept 01, SMN, "Energy Drain auch zwischen zwei Demis" (A1576): Energy Drain, or Energy Siphon before a pack, that
	/// comes back while no demi stands goes at once, unless the next demi is due within a GCD. Bound to a demi, one use late
	/// in a demi came back after the following one had ended and waited for the one after that: 43 s with an empty gauge.
	/// </summary>
	/// <param name="demiStands">Whether a demi stands; the branch for it decides there.</param>
	/// <param name="demiHeld">Whether the next demi has been ready for more than a GCD without being cast.</param>
	/// <param name="act">The ability to use.</param>
	private bool EnergyDrainBetweenDemis(bool demiStands, bool demiHeld, out IAction? act)
	{
		act = null;
		if (demiStands || (!demiHeld && SummonBahamutPvE.Cooldown.ReadyWithin(WeaponRemain + WeaponTotal)))
		{
			return false;
		}

		return EnergySiphonPvE.CanUse(out act) || EnergyDrainPvE.CanUse(out act);
	}

	/// <summary>
	/// Concept 01, SMN, "Searing Flash vor dem Ende von Ruby's Glimmer" (A1437): whether Searing Light, anyone's, stands and
	/// no demi comes before it ends. A demi still to come carries the party's buffs as well, so Searing Flash waits for it;
	/// one that is ready and held back does not cost the buff, because the last window before its end counts too.
	/// </summary>
	private bool SearingFlashBelongsToThisBuff
	{
		get
		{
			var left = StatusHelper.PlayerStatusTime(false, StatusID.SearingLight);
			return left > 0 && (left <= DataCenter.DefaultGCDRemain + DataCenter.DefaultGCDTotal
				|| !SummonBahamutPvE.Cooldown.ReadyWithin(left));
		}
	}

	/// <summary>
	/// Concept 12, "Was in die Restzeit von Searing Light noch hineingeht" (A1436): whether Searing Light, anyone's, still
	/// covers the next GCD but ends before a Slipstream cast now would land. The buff counts when a cast lands, so the instant
	/// Emerald Rites go first and Slipstream follows once the buff is over. Not where Swiftcast stands or may be spent on it.
	/// </summary>
	private bool SlipstreamMissesSearingLight
	{
		get
		{
			if (!EmeraldAttunement || HasSwift || AddSwiftcastOnGaruda || !HasGarudaFavor)
			{
				return false;
			}

			var left = StatusHelper.PlayerStatusTime(false, StatusID.SearingLight);
			return left > WeaponRemain && left <= WeaponRemain + SlipstreamPvE.Info.CastTime;
		}
	}
}
