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
		if (!burstSummon.Cooldown.HasOneCharge)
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
		if (demiStands || (!demiHeld && SummonBahamutPvE.Cooldown.WillHaveOneCharge(WeaponRemain + WeaponTotal)))
		{
			return false;
		}

		return EnergySiphonPvE.CanUse(out act) || EnergyDrainPvE.CanUse(out act);
	}

	/// <summary>
	/// Concept 12, "Läuft Solar dem Buff davon" (A957): the demi summons' recast shortens with spell speed, so below a
	/// 2.50 s GCD Solar Bahamut comes before Searing Light and the buff turns ready outside the phase. A lone Summoner with
	/// burst on then fires it on cooldown (The Balance: "Searing Light should be used on cooldown") instead of holding it up
	/// to a whole cycle for the next Solar. Not while the burst summon comes by the next GCD - that wait is the burst rule's
	/// own - and not with another Summoner in the party, where the phase book decides.
	/// </summary>
	/// <param name="burstSummonReady">Whether the summon that opens the burst is ready by the next GCD.</param>
	private bool SearingLightOnCooldownAlone(bool burstSummonReady)
	{
		// Out of combat its own check holds it (ModifySearingLightPvE: InCombat). A974: only where the group's raid buffs come
		// in this fight - the grid "on cooldown" aligns with; without them it fell beside every burst phase.
		return IsBurst && !burstSummonReady && !AnotherSummonerInParty && SearingLightPvE.EnoughLevel && GroupBurstWatch.AnySeen;
	}

	/// <summary>
	/// Concept 12 (A974, Searing Light off the burst phase): a lone Summoner in a fight without the
	/// group's raid buffs fires the buff that came loose from Solar in the next burst phase - any big summon, or the slot just
	/// before one - not on cooldown beside them (Pilgrim's Traverse: 17 to 32 s ahead of Solar). Solar keeps the first claim:
	/// the burst summon still waits up to a GCD for the buff. With another Summoner in the party the same holds while Solar
	/// outruns the buff (A1330); there the wait for the next Solar would cost up to 95 s of the buff every third cycle.
	/// </summary>
	/// <param name="burstSummonReady">Whether the summon that opens the burst is ready by the next GCD - then the burst rule
	/// decides; before Bahamut or Phoenix, which share its recast, it does not.</param>
	/// <param name="inOrBeforeDemi">Whether a big summon stands, or one comes by the next GCD.</param>
	private bool SearingLightInAnyDemi(bool burstSummonReady, bool inOrBeforeDemi)
	{
		return IsBurst && !burstSummonReady && inOrBeforeDemi && SearingLightPvE.EnoughLevel
			&& (AnotherSummonerInParty ? SolarOutrunsSearingLight : !GroupBurstWatch.AnySeen);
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
				|| !SummonBahamutPvE.Cooldown.WillHaveOneCharge(left));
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

	/// <summary>
	/// Concept 12, "Läuft Solar dem Buff davon" (A1330): whether the burst summon comes round before Searing Light does. It is
	/// every second demi, and the demis' recast shortens with spell speed while the buff's does not. At a 2.50 s GCD both take
	/// 120 s and a loose charge would never return to Solar by itself; below it Solar moves towards the charge every cycle.
	/// </summary>
	private bool SolarOutrunsSearingLight
	{
		get
		{
			var demi = SummonSolarBahamutPvE.EnoughLevel ? SummonSolarBahamutPvE : SummonBahamutPvE;
			var betweenDemis = demi.Cooldown.RecastTimeOneChargeRaw;
			return betweenDemis + betweenDemis < SearingLightPvE.Cooldown.RecastTimeOneChargeRaw;
		}
	}
}
