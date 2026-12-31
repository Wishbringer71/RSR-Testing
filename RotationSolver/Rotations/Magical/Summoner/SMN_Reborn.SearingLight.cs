namespace RotationSolver.Rotations.Magical.Summoner;

/// <summary>
/// Concept 12: when Searing Light goes. A summon states no potency, and the first damage of its phase comes a GCD later, so the
/// buff goes in the weave slot behind the summon: up before that damage, with its 20 s reaching one GCD further than from the slot
/// ahead of it. No summon waits for the buff.
/// </summary>
public sealed partial class SMN_Reborn
{
	/// <summary>A big summon stands: Solar Bahamut, Bahamut or Phoenix, below their levels Dreadwyrm Trance.</summary>
	private static bool DemiStands => InBahamut || InPhoenix || InSolarBahamut;

	/// <summary>
	/// The summon that carries the burst stands: Solar Bahamut, below its level Demi-Bahamut, below that Dreadwyrm Trance -
	/// Astral Flow is Deathflare in both, which is what InBahamut reads.
	/// </summary>
	private bool InBurstDemi => SummonSolarBahamutPvE.EnoughLevel ? InSolarBahamut : InBahamut;

	/// <summary>The action that opens the burst at this level. All big summons share its recast (cooldown group 10).</summary>
	private IBaseAction BurstSummon => SummonSolarBahamutPvE.EnoughLevel ? SummonSolarBahamutPvE
		: SummonBahamutPvE.Info.EnoughLevelAndQuest() ? SummonBahamutPvE
		: DreadwyrmTrancePvE;

	/// <summary>
	/// The next GCD can bring a big summon: ready by then, switched on, and Carbuncle stands, which Dreadwyrm Trance alone does
	/// not need.
	/// </summary>
	private bool DemiComesNext => !DemiStands
		&& (Presses(BurstSummon) || Presses(SummonBahamutPvE))
		&& BurstSummon.Cooldown.ReadyWithin(WeaponRemain)
		&& (!SummonBahamutPvE.Info.EnoughLevelAndQuest() || CarbuncleStands);

	/// <summary>
	/// Concept 12, "Mehrere Beschwörer: das Zündfenster" and "Läuft Solar dem Buff davon": whether Searing Light may go now.
	/// In the burst demi always. In another demi alone, or with a second Summoner once he holds the burst demi, or while Solar comes round
	/// before the buff does. Between two demis alone where the raid buffs of others come in this fight, the grid "on cooldown"
	/// aligns with; with a second Summoner under such a buff while nobody holds the burst demi, or in a primal block once every
	/// burst phase is held. Never between them onto a running Searing Light: it would replace the rest of it. With a demi next
	/// it waits that one GCD and goes behind it, no longer: a summon held by something else does not hold the buff.
	/// </summary>
	private bool SearingLightWindowOpen
	{
		get
		{
			if (!IsBurst)
			{
				return false;
			}

			if (DemiStands)
			{
				return InBurstDemi || !AnotherSummonerInParty || BurstPhaseHeldByAnother || SolarOutrunsSearingLight;
			}

			if (HasAnySearingLight || (DemiComesNext && !BurstSummonHeldElsewhere(BurstSummon)))
			{
				return false;
			}

			if (!AnotherSummonerInParty)
			{
				return GroupBurstWatch.AnySeen;
			}

			return (!BurstPhaseHeldByAnother && GroupBurstWatch.ActiveOn(Player, AttackTarget))
				|| (AllSearingPhasesHeld && FallbackBlockIsWorthIt);
		}
	}

	/// <summary>
	/// Concept 12, "Welcher Block beim Ausweichen": Titan's block, or Ifrit's with another primal still to come this round (2960
	/// to 4480 potency under the buff against 3320 to 3880, smn_phase_potency.py, question 5), or where the player stands at
	/// the target: 0 yalms, hitbox to hitbox, so Crimson Cyclone moves nobody out of a safe spot. The movement check of
	/// the gap closer reads the same measure.
	/// </summary>
	private bool FallbackBlockIsWorthIt => TitanActive
		|| (IfritActive && (AnyPrimalReady || (HostileTarget != null && ActionTargetInfo.StandsAtTarget(HostileTarget))));

	/// <summary>
	/// Concept 12, "Kommt der Buff erst in der laufenden Demi zurück": whether Searing Light goes later in the demi that stands, so
	/// that Enkindle and Astral Flow wait for it - 2500 potency in Solar, of which the buff adds 125. Only while two GCDs of the
	/// demi are left after it, room for the buff and both of them, and only on an enemy that lives that long. A buff held for an
	/// announced downtime comes back with its end, and one that would replace another Summoner's copy on a member not in this
	/// demi: waiting for either lost both finishers or the tincture's phase (A1672).
	/// </summary>
	private bool SearingLightComesInThisDemi
	{
		get
		{
			if (!DemiStands || HasAnySearingLight || !Presses(SearingLightPvE) || !SearingLightWindowOpen)
			{
				return false;
			}

			var back = Math.Max(SearingLightPvE.Cooldown.RecastTimeRemainOneChargeRaw, DowntimeHold.HeldFor(SearingLightPvE));
			var roomBehindIt = WeaponTotal + WeaponTotal;
			return back <= SummonTimeRaw - roomBehindIt
				&& !(AttackTarget?.GetTTK() < back + roomBehindIt)
				&& !SearingLightPvE.HeldForTheNextFight(AttackTarget) && !SearingLightPvE.Info.ReplacesBuffOnMember();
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
			var betweenDemis = BurstSummon.Cooldown.RecastTimeOneChargeRaw;
			return betweenDemis + betweenDemis < SearingLightPvE.Cooldown.RecastTimeOneChargeRaw;
		}
	}

	private DateTime _searingReadySince = DateTime.MinValue;
	private DateTime _searingUpSince = DateTime.MinValue;
	private string _searingLine = string.Empty;

	/// <summary>Runs the base's update and then writes the player's own uses of Searing Light to the trace.</summary>
	protected override void UpdateInfo()
	{
		base.UpdateInfo();
		TraceSearingLight();
	}

	/// <summary>
	/// Writes for each own Searing Light the phase it went in, where it lies against the last big summon and how long it had
	/// been ready. A GCD late, when the actions the server confirmed are on record.
	/// </summary>
	private void TraceSearingLight()
	{
		var now = DateTime.UtcNow;
		if (!HasSearingLight)
		{
			_searingUpSince = DateTime.MinValue;
			_searingReadySince = !InCombat || !SearingLightPvE.Cooldown.HasOneCharge ? DateTime.MinValue
				: _searingReadySince == DateTime.MinValue ? now
				: _searingReadySince;
			return;
		}

		if (_searingUpSince == DateTime.MinValue)
		{
			_searingUpSince = now;
			var ready = _searingReadySince == DateTime.MinValue ? 0 : (now - _searingReadySince).TotalSeconds;
			_searingLine = $"Searing Light in {CurrentSearingPhase}, ready for {ready:F1} s: ";
		}
		else if (_searingLine.Length > 0 && (now - _searingUpSince).TotalSeconds > WeaponTotal)
		{
			DefenseTrace.Line(_searingLine + SearingLightAgainstSummon());
			_searingLine = string.Empty;
		}
	}

	// Where the last Searing Light landed against the last big summon, from the actions the server
	// confirmed. "Before the first demi GCD" is what the rule is for; after it, the first Umbral
	// Impulse went out unbuffed - a buff too far behind for the summon to wait for.
	private static string SearingLightAgainstSummon()
	{
		// Newest first, so the first match of each is the latest.
		ActionRec? summon = null;
		ActionRec? searing = null;
		var records = DataCenter.RecordActions;
		foreach (var rec in records)
		{
			var id = (ActionID)rec.Action.RowId;
			if (summon == null
				&& id is ActionID.SummonSolarBahamutPvE or ActionID.SummonBahamutPvE or ActionID.SummonPhoenixPvE
					or ActionID.DreadwyrmTrancePvE)
			{
				summon = rec;
			}
			else if (searing == null && id == ActionID.SearingLightPvE)
			{
				searing = rec;
			}
		}

		if (summon == null || searing == null)
		{
			return "not seen yet";
		}

		var offset = (searing.UsedTime - summon.UsedTime).TotalSeconds;
		if (offset < 0)
		{
			return $"{-offset:F1} s before the summon";
		}

		var gcdBetween = false;
		foreach (var rec in records)
		{
			if (rec.UsedTime > summon.UsedTime && rec.UsedTime < searing.UsedTime
				&& rec.Action.GetActionCate() is ActionCate.Spell or ActionCate.Weaponskill)
			{
				gcdBetween = true;
				break;
			}
		}

		return $"{offset:F1} s after the summon, "
			+ (gcdBetween ? "AFTER the first demi GCD" : "before the first demi GCD");
	}
}
