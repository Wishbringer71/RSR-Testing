namespace RotationSolver.Rotations.Limited.BlueMage;

public sealed partial class BLU_Reborn
{
	private FrameCached<MoonFlutePlan?>? _flutePlan;
	private string _moonFluteHeldFor = string.Empty;
	private bool _moonFluteWasComing;
	private DateTime _moonFluteComingSince = DateTime.MinValue;
	private float _flameRaise = float.NaN;
	private float _flameRaiseCast = float.NaN;

	/// <summary>
	/// The Moon Flute window planned: in combat, neither Waxing nor Waning running, the flute in the set, a window within
	/// reach that gains, and - under <see cref="MoonFluteOnlyWhenSafe"/> - safe (concept 01, "Mondflöte", A1511). Null
	/// otherwise. Decided once per frame.
	/// </summary>
	private MoonFlutePlan? FlutePlan => (_flutePlan ??= new(DecideMoonFlute)).Value;

	/// <summary>Whether the planned Moon Flute goes with the next GCDs.</summary>
	private bool MoonFluteComing => FlutePlan is { Delay: <= 0f };

	// The trace gets a line when the flute begins to come and when the reason it is held changes.
	/// <summary>
	/// Returns the best Moon Flute window, or null out of combat, in Waxing or Waning Nocturne, without the flute in
	/// the set, without a window that gains, or while the safe-only option holds it. Traces when the flute begins to
	/// come and when the reason it is held changes.
	/// </summary>
	private MoonFlutePlan? DecideMoonFlute()
	{
		if (!InCombat)
		{
			_moonFluteHeldFor = string.Empty;
		}

		if (!InCombat || HasWaxingNocturne || HasWaningNocturne || !MoonFlutePvE.Info.IsOnSlot || !Presses(MoonFlutePvE)
			|| !TryPlanMoonFlute(out var plan))
		{
			_moonFluteWasComing = false;
			return null;
		}

		if (MoonFluteOnlyWhenSafe && !MoonFluteSafe(out var why))
		{
			if (plan.Delay <= 0f && why != _moonFluteHeldFor)
			{
				_moonFluteHeldFor = why;
				var worth = Worth(plan);
				DefenseTrace.Line($"moon flute held: {why} ({worth})");
			}

			_moonFluteWasComing = false;
			return null;
		}

		_moonFluteHeldFor = string.Empty;
		var coming = plan.Delay <= 0f;
		if (coming && !_moonFluteWasComing)
		{
			_moonFluteComingSince = DateTime.UtcNow;
			var worth = Worth(plan);
			DefenseTrace.Line($"moon flute comes: {worth}");
		}

		_moonFluteWasComing = coming;
		return plan;

		static string Worth(MoonFlutePlan plan) => $"window with {plan.Burst:F0} burst potency: +{plan.Net:F0} after {plan.Cost:F0} lost";
	}

	/// <summary>
	/// Whether <paramref name="action"/>, ready now, waits for the planned Moon Flute: while the wait is shorter than the
	/// flute's raise times its recast - then the raise brings more than the later return costs - and costs it no use before
	/// the target dies. Not once the flute has been due for so long, the player moving through its cast, that the spells
	/// held have cost what the window gains (concept 01, "Der Burst wartet", A1511).
	/// </summary>
	private bool WaitsForFlute(IBaseAction action)
	{
		var recast = action.Cooldown.RecastTimeOneChargeRaw * action.Cooldown.MaxCharges;
		return WaitsForFlute(recast) && FlutePlan is { } plan && !HoldCostsUse(action, plan.WaxingIn);
	}

	/// <summary>
	/// True when Moon Flute comes soon enough that holding a spell with this recast (seconds) pays off. False without a
	/// flute plan, or once waiting for a due flute has cost as much as its window gains.
	/// </summary>
	private bool WaitsForFlute(float recast)
		=> FlutePlan is { } plan && plan.WaxingIn < plan.Raise * recast
			&& (!_moonFluteWasComing || (float)(DateTime.UtcNow - _moonFluteComingSince).TotalSeconds * plan.HoldCostPerSecond < plan.Net);

	/// <summary>
	/// Whether Triple Trident is ready within Waxing Nocturne and reaches an enemy, so Whistle and Tingle go before the flute.
	/// </summary>
	private bool TridentInWaxing
		=> TripleTridentPvE.Info.IsOnSlot && Presses(TripleTridentPvE) && TridentReaches && TryMoonFluteText(out _, out var waxing, out _)
			&& (TripleTridentPvE.Cooldown.HasOneCharge || TripleTridentPvE.Cooldown.WillHaveOneCharge(waxing));

	private bool TridentReaches => NumberOfHostilesInRangeOf(TripleTridentPvE.Info.Range) > 0;

	/// <summary>
	/// Whether a spell Bristle pays for opens Waxing Nocturne: Breath of Magic or Mortal Flame that is due, Matra Magic.
	/// </summary>
	private bool BoostedSpellInWaxing
	{
		get
		{
			if (BreathOfMagicPvE.Info.IsOnSlot && Presses(BreathOfMagicPvE) && ActionTooltip.TryStatedDuration(BreathOfMagicPvE.ID, out var lasts)
				&& BristlePays(PotencyOverTime(BreathOfMagicPvE, lasts)) && OwnBearer(StatusID.BreathOfMagic) == null
				&& !LeftToAnotherBlueMage(StatusID.BreathOfMagic))
			{
				return true;
			}

			return (MortalFlamePvE.Info.IsOnSlot && Presses(MortalFlamePvE) && OwnBearer(StatusID.MortalFlame_3643) == null && !LeftToAnotherBlueMage(StatusID.MortalFlame_3643))
				|| (MatraMagicPvE.Info.IsOnSlot && Presses(MatraMagicPvE) && MayTakeSharedRecast(MatraMagicPvE) && MatraMagicPvE.Cooldown.HasOneCharge && BristlePays(MatraPotency));
		}
	}

	private static float WaxingLeft => StatusHelper.PlayerStatusTime(true, StatusID.WaxingNocturne);

	/// <summary>Whether Bristle adds more to a spell of that potency than the filler brings in Bristle's GCD.</summary>
	private bool BristlePays(float potency) => TryFiller(out var filler, out _) && BristleGain(potency) > filler;

	// The damage over time the player's spells lay, the strongest first, so that a Bristle cast for one is not taken by a
	// weaker one (concept 01, "Verstärker beim Legen", A1511).
	private bool MaintainDoTs(out IAction? act)
	{
		return UseBreathOfMagic(out act) || UseMortalFlame(out act) || UseSongOfTorment(out act)
			|| (!NightbloomJustFell && AetherialSparkPvE.CanUse(out act) && BleedingPays(AetherialSparkPvE));
	}

	/// <summary>
	/// Gives Breath of Magic, or Bristle before it where that pays. Laid fresh when no enemy carries it, unless it
	/// waits for a planned Moon Flute; renewed on its bearer only in the last GCDs of Waxing Nocturne when it would end
	/// before Waning does. False without it in the set or while it is left to another Blue Mage.
	/// </summary>
	private bool UseBreathOfMagic(out IAction? act)
	{
		act = null;
		if (!BreathOfMagicPvE.Info.IsOnSlot || LeftToAnotherBlueMage(StatusID.BreathOfMagic)
			|| !ActionTooltip.TryStatedDuration(BreathOfMagicPvE.ID, out var lasts))
		{
			return false;
		}

		var bearer = OwnBearer(StatusID.BreathOfMagic);
		if (bearer != null)
		{
			// Renewed in the last GCDs of Waxing where it would run out before Waning ends.
			var needed = SpellTime(BristlePvE) + SpellTime(BreathOfMagicPvE) + WeaponRemain;
			if (!HasWaxingNocturne || WaxingLeft > needed + WeaponTotal || !TryMoonFluteText(out _, out _, out var waning)
				|| bearer.StatusTime(true, StatusID.BreathOfMagic) > WaxingLeft + waning
				|| !BreathOfMagicPvE.CanUse(out act, skipStatusProvideCheck: true)
				|| BreathOfMagicPvE.Target.Target?.EntityId != bearer.EntityId)
			{
				return false;
			}
		}
		else if (WaitsForFlute(lasts) || !BreathOfMagicPvE.CanUse(out act))
		{
			return false;
		}

		return Boost(BreathOfMagicPvE, PotencyOverTime(BreathOfMagicPvE, SecondsLeft(BreathOfMagicPvE, lasts)), ref act);
	}

	/// <summary>
	/// Gives Mortal Flame, or Bristle before it where that pays, and remembers the damage raise it was cast with. Fresh
	/// it goes where it pays and no planned Moon Flute is worth waiting for; on its bearer it is laid again only in
	/// Waxing Nocturne when the stronger ticks until death outweigh the filler lost. False right after its own cast.
	/// </summary>
	private bool UseMortalFlame(out IAction? act)
	{
		act = null;
		if (!MortalFlamePvE.Info.IsOnSlot)
		{
			return false;
		}

		// The raise it burns with is that of its cast; the hit confirms it.
		var justCast = IsLastGCD(true, MortalFlamePvE);
		var bearer = OwnBearer(StatusID.MortalFlame_3643);
		if (justCast && !float.IsNaN(_flameRaiseCast))
		{
			_flameRaise = _flameRaiseCast;
			_flameRaiseCast = float.NaN;
		}
		else if (!justCast && bearer == null)
		{
			_flameRaise = float.NaN;
		}

		if (justCast)
		{
			return false;
		}

		var boosted = StatusHelper.PlayerHasStatus(true, StatusID.Boost_1716);
		var raise = 1f;
		if (HasWaxingNocturne && WaxingLeft > SpellTime(MortalFlamePvE) + WeaponRemain && TryMoonFluteText(out var damageUp, out _, out _))
		{
			raise += damageUp / 100f;
		}

		var strongest = raise * (1f + BristleGain(1f));
		var relay = false;
		if (bearer != null && raise > 1f && !float.IsNaN(_flameRaise) && TryFiller(out var filler, out _))
		{
			// Laid again where the stronger ticks until the bearer's death pay for the GCDs, whose filler Waxing raises too.
			// Without an estimated death it stays: it already burns.
			var ttk = bearer.GetCorrectedTTK();
			var gcds = boosted || strongest <= raise ? 1 : 1 + 1;
			relay = !float.IsNaN(ttk) && (strongest - _flameRaise) * PotencyOverTime(MortalFlamePvE, ttk) > gcds * filler * raise;
		}

		if (relay)
		{
			if (!MortalFlamePvE.CanUse(out act, skipStatusProvideCheck: true) || MortalFlamePvE.Target.Target?.EntityId != bearer?.EntityId)
			{
				return false;
			}
		}
		else if ((FlutePlan is { } plan && WaitsForFlute(plan.Cycle)) || !MortalFlamePvE.CanUse(out act) || !MortalFlamePays(MortalFlamePvE))
		{
			return false;
		}

		var total = PotencyOverTime(MortalFlamePvE, SecondsLeft(MortalFlamePvE, float.PositiveInfinity));
		if (!Boost(MortalFlamePvE, total, ref act))
		{
			return false;
		}

		if (act == MortalFlamePvE)
		{
			_flameRaiseCast = boosted ? strongest : raise;
		}

		return true;
	}

	/// <summary>
	/// Gives Song of Torment, or Bristle before it when the effect on the target runs out by the time both are cast and
	/// Bristle pays or its boost is already up. False without it in the set, while Moon Flute is coming or worth waiting
	/// for, right after Nightbloom, or where Nightbloom would replace it before its ticks pay.
	/// </summary>
	private bool UseSongOfTorment(out IAction? act)
	{
		act = null;
		var statuses = SongOfTormentPvE.Setting.TargetStatusProvide ?? [];

		// While the flute comes, a Bristle cast for the spell after it is not for the Song.
		if (!SongOfTormentPvE.Info.IsOnSlot || MoonFluteComing || !ActionTooltip.TryStatedDuration(SongOfTormentPvE.ID, out var lasts)
			|| WaitsForFlute(lasts) || NightbloomJustFell)
		{
			return false;
		}

		var boosted = StatusHelper.PlayerHasStatus(true, StatusID.Boost_1716);
		if (SongOfTormentPvE.CanUse(out act, skipStatusProvideCheck: true) && SongOfTormentPvE.Target.Target is { } target
			&& target.StatusTime(true, statuses) <= WeaponRemain + SpellTime(BristlePvE) + SpellTime(SongOfTormentPvE)
			&& (boosted || BristlePays(PotencyOverTime(SongOfTormentPvE, Math.Min(SecondsLeft(SongOfTormentPvE, lasts), NightbloomReplacesIn(target)))))
			&& BleedingPays(SongOfTormentPvE))
		{
			return boosted || BristlePvE.CanUse(out act) || SongOfTormentPvE.CanUse(out act);
		}

		return SongOfTormentPvE.CanUse(out act) && BleedingPays(SongOfTormentPvE);
	}

	// Its Bleeding shows on the targets only once the hit has landed; until then the other two would replace it unseen.
	private bool NightbloomJustFell
		=> NightbloomPvE.Info.IsOnSlot && NightbloomPvE.Cooldown.IsCoolingDown && NightbloomPvE.Cooldown.RecastTimeElapsedRaw <= WeaponTotal;

	/// <summary>
	/// Seconds until Nightbloom would replace a Bleeding laid on that enemy now: when it is ready, or when the flute it waits for
	/// begins. Without end while it is not in the set or the enemy stands outside its reach around the player.
	/// </summary>
	private float NightbloomReplacesIn(IBattleChara target)
	{
		if (!NightbloomPvE.Info.IsOnSlot || !Presses(NightbloomPvE) || target.DistanceToPlayer() > NightbloomPvE.TargetInfo.EffectRange)
		{
			return float.PositiveInfinity;
		}

		var ready = NightbloomPvE.Cooldown.HasOneCharge ? 0f : NightbloomPvE.Cooldown.RecastTimeRemainOneChargeRaw;
		return WaitsForFlute(NightbloomPvE) && FlutePlan is { } plan ? Math.Max(ready, plan.WaxingIn) : ready;
	}

	/// <summary>
	/// Whether the Bleeding of <paramref name="spell"/>, asked after its <c>CanUse</c>, brings more than the filler until it
	/// ends, its target dies or Nightbloom replaces it (concept 01, "Bluten").
	/// </summary>
	private bool BleedingPays(IBaseAction spell)
	{
		return spell.Target.Target is not { } target || !TryFiller(out var filler, out _) || !ActionTooltip.TryStatedDuration(spell.ID, out var lasts)
			|| PotencyOverTime(spell, Math.Min(SecondsLeft(spell, lasts), NightbloomReplacesIn(target))) > filler;
	}

	// Bristle before the spell its CanUse has just allowed, where it pays and, in Waxing, both still fit.
	private bool Boost(IBaseAction spell, float potency, ref IAction? act)
	{
		if (BristlePays(potency) && (!HasWaxingNocturne || WaxingLeft > WeaponRemain + SpellTime(BristlePvE) + SpellTime(spell))
			&& BristlePvE.CanUse(out var bristle))
		{
			act = bristle;
		}

		return act != null;
	}

	// How long the spell's effect runs on the target its CanUse chose: its duration, or until that target dies.
	private static float SecondsLeft(IBaseAction spell, float lasts)
	{
		var ttk = spell.Target.Target?.GetCorrectedTTK() ?? float.NaN;
		return float.IsNaN(ttk) ? lasts : Math.Min(lasts, ttk);
	}

	/// <summary>
	/// Whether a stun from <paramref name="stun"/> pays through <paramref name="knife"/>: Knife in the set, the target already
	/// within Knife's reach (RSR moves nobody for damage), not stunned now, still able to be stunned (<see cref="StunWatch"/>)
	/// or the stun ignoring that,
	/// and living through the stun and one Knife where its time to kill is known.
	/// </summary>
	private bool KnifeCanFollow(IBaseAction stun, IBaseAction knife)
	{
		if (!knife.Info.IsOnSlot || !Presses(knife) || !stun.Info.IsOnSlot || AttackTarget is not { } target
			|| target.DistanceToPlayer() > knife.Info.Range
			|| (!StunWatch.CanStillBeStunned(target) && !ActionTooltip.IgnoresStunResistance(stun.ID))
			|| target.HasStatus(false, StatusHelper.StunStatus))
		{
			return false;
		}

		var ttk = target.GetCorrectedTTK();
		return float.IsNaN(ttk) || ttk > SpellTime(stun) + SpellTime(knife);
	}

	/// <summary>
	/// Whether the Knight's Tour cycle should begin with <paramref name="opener"/>, chosen by its <c>CanUse</c>: the other
	/// tour is in the set, the target takes Bind and Slow, the raised tours bring more potency per second over the enemies in
	/// the line than <paramref name="best"/>, and the target lives long enough for them to make up for the weaker opener
	/// (concept 01, "D10, Einstieg in den Rösselsprung-Kreislauf", A1514).
	/// </summary>
	private bool KnightsTourCanBegin(IBaseAction opener, IBaseAction payoff, float best)
	{
		if (!payoff.Info.IsOnSlot || !Presses(payoff) || opener.Target.Target is not { } target
			|| OwnHitWatch.Resists(target, StatusID.Bind) || OwnHitWatch.Resists(target, StatusID.Slow)
			|| MaskedCarnivaleHelper.LostOn(target, CarnivaleControl.Bind) || MaskedCarnivaleHelper.LostOn(target, CarnivaleControl.Slow)
			|| !ActionTooltip.TryControlledPotency(opener.ID, out var raised) || !ActionTooltip.TryPotencyOn(opener.ID, 1, out var plain))
		{
			return false;
		}

		var opens = FillerRate(opener);
		var pays = opens * raised / plain;
		if (pays <= best)
		{
			return false;
		}

		var payoffs = Math.Max(1f, (best - opens) / (pays - best));
		var ttk = target.GetCorrectedTTK();
		return float.IsNaN(ttk) || ttk > SpellTime(opener) + (payoffs * SpellTime(payoff));
	}

}
