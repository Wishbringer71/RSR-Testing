namespace RotationSolver.Rotations.Magical.Summoner;

public sealed partial class SMN_Reborn
{
	/// <summary>
	/// Gives Lux Solaris on the caster when <see cref="LuxSolarisDecision"/> says it should go, and keeps its reason and the
	/// time of the last choice for the status display. False when the decision holds it or the action itself cannot be used.
	/// </summary>
	private bool TryLuxSolaris(bool manual, out IAction? act)
	{
		act = null;
		if (!LuxSolarisDecision(manual, out _luxWhy))
		{
			return false;
		}

		// Aimed at the caster: Lux Solaris is point-blank, and the decision has already measured the
		// need in its radius. Aimed as a heal, the targeting would ask its own heal ratio again and
		// turn down the small heal the expiry rule allows.
		if (!LuxSolarisPvE.CanUse(out act, targetOverride: TargetType.Self))
		{
			_luxWhy += " - but the action itself is not usable (disabled, level, cooldown)";
			return false;
		}

		_luxLastChoice = $"{_luxWhy} ({LocalClock.Now:HH:mm:ss})";
		return true;
	}

	/// <summary>
	/// Whether Lux Solaris should go out now - concept 01, "Wann Lux Solaris zündet", asked in
	/// its order: prohibitions, the radius, the heal landing in full, a member in
	/// danger, and the expiry of Refulgent Lux.
	/// </summary>
	private bool LuxSolarisDecision(bool manual, out string why)
	{
		if (!StatusHelper.PlayerHasStatus(true, StatusID.RefulgentLux))
		{
			why = "no Refulgent Lux";
			return false;
		}

		// 1. Prohibitions. A heal that punishes the people around, or cannot heal at all.
		if (StatusHelper.PlayerHealingPunished())
		{
			why = "held: Scalebound, or Shackled Healing with others nearby";
			return false;
		}

		// 2. The radius. Point-blank around the caster; the game gives the radius.
		var radius = LuxSolarisPvE.TargetInfo.EffectRange;
		List<IBattleChara> inRadius = [];
		foreach (var member in PartyMembers)
		{
			if (member != null && !member.IsDead && member.DistanceToPlayer() <= radius
				&& !member.HealingDoesNothing())
			{
				inRadius.Add(member);
			}
		}

		// Living Dead waiting for its trigger comes before everything, even a member in danger and
		// the expiry: in Savage and Extreme it answers a tankbuster, and a dead tank is the wipe.
		// Lux Solaris waits for Walking Dead and then heals several at once, the tank among them.
		foreach (var member in inRadius)
		{
			if (member.IsHeldForDeathTrigger())
			{
				why = $"held: {member.Name} waits for Living Dead to trigger";
				return false;
			}
		}

		// The action's own AoE count, "Number of targets needed to use this action". The setting text
		// binds, and for a heal a target is a hurt member: the self-centred heal path in
		// ActionTargetInfo counts them so (GetCanAffects drops the full ones), for every use, the heal
		// command included. By default it is 1 - "somebody in the radius is hurt".
		var hurt = 0;
		foreach (var member in inRadius)
		{
			if (member.CurrentHp < member.MaxHp)
			{
				hurt++;
			}
		}

		var asked = Math.Max(1, (int)LuxSolarisPvE.Config.AoeCount);
		if (hurt < asked)
		{
			why = hurt == 0
				? "nobody in the radius is hurt"
				: $"waiting: {hurt} hurt in the radius, its AoE count asks for {asked}";
			return false;
		}

		if (manual)
		{
			why = "manual heal command";
			return true;
		}

		// 3. The heal lands in full: on the caster, or on everyone else in the radius. The amount is
		// measured, not derived from the potency; 0 means not measured since the last zone change.
		var heal = DataCenter.GetObservedHealPerCast((uint)ActionID.LuxSolarisPvE);
		if (heal > 0)
		{
			if (Player != null && Missing(Player) >= heal)
			{
				why = "your own missing health takes a full heal";
				return true;
			}

			// "Bei allen anderen gruppenmitgliedern im radius": the others, not the caster - the
			// caster's own case is the line above, and counting him here made this test a copy of it. With nobody
			// else in the radius there is nobody to measure, and the test does not hold.
			var others = 0;
			var everyoneTakesItAll = true;
			foreach (var member in inRadius)
			{
				if (member.GameObjectId == Player?.GameObjectId)
				{
					continue;
				}

				others++;
				if (Missing(member) < heal)
				{
					everyoneTakesItAll = false;
					break;
				}
			}

			if (others > 0 && everyoneTakesItAll)
			{
				why = "everyone else in the radius takes a full heal";
				return true;
			}
		}

		// 4. A member in danger: the heal chain's own critical class (concept 07), unprotected and at
		// or below HealthForDyingTanks in effective health. A Walking Dead bearer at 1 HP counts.
		foreach (var member in inRadius)
		{
			if (member.IsInCriticalClass())
			{
				why = $"{member.Name} is in danger";
				return true;
			}
		}

		// 5. Refulgent Lux about to run out: any heal beats none. It gives way only to a damage
		// ability whose enabling status ends before the next weave window - that one loses its value
		// by waiting, a small heal does not lose much. In this window (after the demi phase) that is
		// Mountain Buster under Titan's Favor, and Searing Flash in its last window before Ruby's Glimmer
		// ends (concept 01, "Searing Flash vor dem Ende von Ruby's Glimmer") - only while there is an
		// enemy to hit and the action is enabled and learnt, otherwise nothing would take the slot. Not
		// CanUse: that would also write the action's target into the target state.
		if (LuxRunsOut)
		{
			var nextWindow = DataCenter.DefaultGCDRemain + DataCenter.DefaultGCDTotal;
			if (HasHostilesInRange && MountainBusterPvE.IsEnabled && MountainBusterPvE.EnoughLevel
				&& StatusEndsBefore(StatusID.TitansFavor, nextWindow))
			{
				why = "Refulgent Lux runs out - one slot for Mountain Buster first, its Titan's Favor ends sooner";
				return false;
			}

			if (HasHostilesInRange && SearingFlashPvE.IsEnabled && SearingFlashPvE.EnoughLevel
				&& StatusEndsBefore(StatusID.RubysGlimmer, nextWindow))
			{
				why = "Refulgent Lux runs out - one slot for Searing Flash first, its Ruby's Glimmer ends sooner";
				return false;
			}

			why = "Refulgent Lux runs out and someone in the radius is hurt";
			return true;
		}

		why = heal > 0
			? "waiting: a full heal would still overheal someone in the radius"
			: "waiting: heal not measured since the last zone change";
		return false;
	}

	/// <summary>
	/// Whether at most one GCD with room for an ability still follows before Refulgent Lux ends: Lux Solaris then takes this
	/// window and keeps the next one in reserve (concept 01, "Wann Lux Solaris zündet", expiry window). GCDs that leave no
	/// room - the Ruby Rites and Slipstream still to come - are skipped, so that with Ifrit first it goes behind Crimson
	/// Cyclone.
	/// </summary>
	private bool LuxRunsOut
	{
		get
		{
			var left = DataCenter.DefaultGCDRemain + DataCenter.DefaultGCDTotal + ActionHelper.AbilityClipWindow
				+ (RubyAttunement ? AttunementCount * SecondsWithoutRoom(RubyRitePvE) : 0f)
				+ (HasGarudaFavor ? SecondsWithoutRoom(SlipstreamPvE) : 0f);
			return StatusHelper.PlayerWillStatusEnd(left, true, StatusID.RefulgentLux);

			static float SecondsWithoutRoom(IBaseAction spell)
			{
				var recast = spell.Cooldown.RecastTimeOneChargeRaw;
				return recast - spell.Info.CastTime <= ActionHelper.AbilityClipWindow ? recast : 0f;
			}
		}
	}
}
