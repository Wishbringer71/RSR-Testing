using ECommons.DalamudServices;
using ECommons.GameFunctions;
using ECommons.GameHelpers;

namespace RotationSolver.Updaters;

internal static partial class StateUpdater
{
	private static bool _wasInCombat;

	private static bool CanUseHealAction =>
		// "Stop healing when enemies will die within" holds for every role, as its text states, and yields like
		// every strategic hold when a member is in the critical class or an announced hit would put one there: without
		// that, a white mage cast Holy over a tank under 20 % because the pack's time to kill dipped under eight seconds
		// (concept 18, "Heilung").
		Service.Config.AutoHeal
		&& (DataCenter.Role == JobRole.Healer || Service.Config.UseHealWhenNotAHealer)
		// PvP (concept 25, "PvP: Einschränkungen", A1488): its heals cost no MP and recharge in seconds, and no fight ends with the enemies
		// in reach, so neither a dying enemy nor the end of combat holds them back.
		&& (DataCenter.IsPvP || ((!DataCenter.InCombat || CustomRotation.IsLongerThan(Service.Config.AutoHealTimeToKill)
				|| CustomRotation.AreaDefenseDanger(out _))
			&& (DataCenter.PartyFights || Service.Config.HealOutOfCombat)));

	public static void UpdateState()
	{
		DataCenter.CommandStatus = StatusFromCmdOrCondition();
		DataCenter.AutoStatus = StatusFromAutomatic();
		if (DataCenter.InCombat)
		{
			_wasInCombat = true;
		}
		else if (_wasInCombat || (DataCenter.HasAttackedTargets && DataCenter.TimeSinceLastAction.TotalSeconds > 5))
		{
			_wasInCombat = false;
			DataCenter.ResetCombatRecords();
		}
	}

	private static AutoStatus StatusFromAutomatic()
	{
		var status = AutoStatus.None;

		if (ShouldAddNoCasting())
		{
			status |= AutoStatus.NoCasting;
		}

		if (ShouldAddDispel())
		{
			status |= AutoStatus.Dispel;
		}

		if (ShouldAddInterrupt())
		{
			status |= AutoStatus.Interrupt;
		}

		if (ShouldAddAntiKnockback())
		{
			status |= AutoStatus.AntiKnockback;
		}

		if (ShouldAddPositional())
		{
			status |= AutoStatus.Positional;
		}

		status |= StatusFromHealing();
		status |= StatusFromHealToDefeat();

		if (ShouldAddDefenseArea())
		{
			status |= AutoStatus.DefenseArea;
		}

		if (ShouldAddDefenseSingle())
		{
			status |= AutoStatus.DefenseSingle;
		}

		if (ShouldAddRaise())
		{
			status |= AutoStatus.Raise;
		}

		if (ShouldAddProvoke())
		{
			status |= AutoStatus.Provoke;
		}

		if (ShouldAddTankStance())
		{
			status |= AutoStatus.TankStance;
		}

		if (ShouldAddSpeed())
		{
			status |= AutoStatus.Speed;
		}

		return status;
	}

	private static bool ShouldAddNoCasting()
	{
		return DataCenter.IsHostileCastingStop;
	}

	private static bool ShouldAddDispel()
	{
		if (DataCenter.DispelTarget != null)
		{
			return true;
		}
		return false;
	}

	private static bool ShouldAddRaise()
	{
		return DataCenter.DeathTarget != null;
	}

	private static bool ShouldAddPositional()
	{
		PositionalWatch.UncertainOnly = false;
		if (DataCenter.Role == JobRole.Melee && ActionUpdater.NextGCDAction != null && Service.Config.AutoUseTrueNorth)
		{
			var id = ActionUpdater.NextGCDAction.ID;
			var target = ActionUpdater.NextGCDAction.Target.Target;
			if (target == null)
			{
				return false;
			}

			if (target.IsDead)
			{
				return false;
			}

			if (!target.IsValid())
			{
				return false;
			}

			if (target.Address == nint.Zero)
			{
				return false;
			}

			try
			{
				var positional = ActionUpdater.NextGCDAction.Setting.EnemyPositional;
				if (positional == EnemyPositional.None
					&& ConfigurationHelper.ActionPositional.TryGetValue((ActionID)id, out var configuredPositional))
				{
					positional = configuredPositional;
				}

				if (positional != EnemyPositional.None && target.HasPositional())
				{
					var current = target.FindEnemyPositional();
					if (current == EnemyPositional.None || target.IsDying())
					{
						return false;
					}

					// A819 (concept 02, "Positionals"): on the needed side, but within the band where the game has judged
					// against RSR's measure in this area - True North then waits for full charges.
					PositionalWatch.UncertainOnly = current == positional && PositionalWatch.InBand(target, positional);
					return current != positional || PositionalWatch.UncertainOnly;
				}
			}
			catch
			{
				return false;
			}
		}
		return false;
	}

	private static bool ShouldAddDefenseArea()
	{
		if (DataCenter.InCombat && Service.Config.UseAoeDefense && DataCenter.IsHostileCastingAOEForMyDefense && !DataCenter.IsTyrantCastingSpecialIndicator())
		{
			return true;
		}

		if (DataCenter.InCombat && Service.Config.UseAoeDefense && TankbusterHelp.AimedHitsOnSeveral()
			&& !DataCenter.IsTyrantCastingSpecialIndicator())
		{
			return true;
		}

		// The same question asked of a cast the filter above drops for being interruptible. It only
		// answers for an action whose measured share is at or above what the largest barrier absorbs,
		// so it cannot reopen the enemy-count fallback A9 removed. See IsHostileCastingLargeArea.
		//
		// MitigateBigAreaCastsEvenIfInterruptible is checked here rather than inside that property:
		// it is a decision about mitigating, and the property also answers the healing rule, which
		// must not be switched off by it.
		if (DataCenter.InCombat && Service.Config.UseAoeDefense
			&& Service.Config.MitigateBigAreaCastsEvenIfInterruptible
			&& DataCenter.LargeAreaToMitigate
			&& !DataCenter.IsTyrantCastingSpecialIndicator())
		{
			// Recorded where the decision falls, not where the cast is recognised: with the setting
			// off the recognition still runs for the healing rule, and a probe filled there would
			// claim mitigations that never happened.
			var answered = DataCenter.AnnouncedAreaAction;
			if (answered != 0)
			{
				DataCenter.MitigatedInterruptibleCast[answered] = DateTime.UtcNow;
			}
			return true;
		}

		if (DataCenter.InCombat && Service.Config.UseBmrTimeline
			&& (DataCenter.BMRNextRaidwideIn <= Service.Config.BMRRaidwideMitWindow || FacingHold.ShieldBefore(DataCenter.BMRNextRaidwideIn))
			&& DataCenter.PressReachesBeforeSnapshot(DataCenter.BMRNextRaidwideIn))
		{
			// "Skip mitigation for small area casts" promises that a learned area cast which leaves everybody
			// above the area heal line no longer raises the party mitigation. The cast path keeps that; this
			// branch opened for every prediction, so a module that predicts the same small cast raised the
			// mitigation anyway - 22 times in eleven days of traces (A299, A301). It holds now while
			// the prediction is the landing of such casts and they are still being cast; after they end, a
			// later hit may stand behind the prediction, and the branch answers as before.
			if (Service.Config.SkipMitigationForSmallAreaCasts
				&& DataCenter.BmrRaidwideIsSmallListedCast(out var share, out var actionId))
			{
				DataCenter.NoteBmrRaidwideHeld(share, actionId);
				return false;
			}

			return true;
		}

		return false;
	}

	private static bool ShouldAddDefenseSingle()
	{
		// Recorded where it is decided, for SingleHitReachesPlayer and the defence trace: the pull
		// rule is the one source of this flag that is about the player and no cast or marker shows.
		DataCenter.TankPullOnPlayer = false;
		DataCenter.UnhealedUnderAttack = false;

		if (!DataCenter.InCombat || !Service.Config.UseStDefense || DataCenter.IsTyrantCastingSpecialIndicator())
		{
			return false;
		}

		// In PvP nothing announces a hit; an enemy's target is the sign of one. The conditions below are PvE's and left the
		// barriers of every job unused while a healer lived (concept 25, "PvP: Wechselwirkungen und Synergien", A1498).
		if (DataCenter.IsPvP)
		{
			return DataCenter.AnyMemberAttacked();
		}

		// No healer alive: nothing restores what the player loses but his own heals, so every hit on him is for good,
		// and the time he stays alive is the time left for a Phoenix Down or a raise -
		// within this fight; a dead player can return to the start only once nobody is in combat. Asked before the
		// other sources, which stay as they are, so that the pull rule and the hold reader see it too (A361).
		// A818: attacked means hit in this fight as well - a training dummy holds the player as its target and never hits.
		DataCenter.UnhealedUnderAttack = Service.Config.SpendDefenceWithoutHealer && !DataCenter.AnyLivingHealer(false)
			&& EnemyAttacksPlayer() && DataCenter.EnemyHitPlayerThisFight;

		// A measured cast aimed at the player, a non-tank, that calls for a defence; for a healer also one aimed at another
		// member who is no tank - his help goes to that member (concept 13, "Auf einen Nicht-Tank gezielt", A540).
		if (DataCenter.Role != JobRole.Tank && TankbusterHelp.AimedHitCallsForDefenceInParty(DataCenter.Role == JobRole.Healer))
		{
			return true;
		}

		if (DataCenter.Role == JobRole.Healer)
		{
			// A tank the hit cannot touch - Hallowed Ground or Superbolide up past it - gets nothing from
			// a mitigation on him for it (concept 09).
			if (DataCenter.IsHostileCastingToTank
				&& !(Service.Config.HoldMitigationUnderInvulnerability && TankbusterTargetsAllImpervious())
				&& HealersTankHelpIsDue())
			{
				return true;
			}

			// A member under attack and about to fall whom no heal reaches: only a barrier or mitigation keeps him up (A1641).
			if (TankbusterHelp.OnlyProtectionHelpsSomeone())
			{
				return true;
			}

			// above only covers protecting the tank, not a buster landing on us
			if (DataCenter.IsHostileCastingTankBusterAtMe)
			{
				return true;
			}

			// A BossModReborn prediction stays open even beside a covered cast: it need not say which tank it hits,
			// and a second tankbuster on the co-tank looks the same (review of A260).
			if (DataCenter.BMRTankbusterImminent)
			{
				return true;
			}
		}

		if (DataCenter.Role == JobRole.Tank)
		{
			// The pull rule asks what attacks him, as its setting says. A share of all enemies within 25 yalms that had
			// to stand at him counted unpulled packs, casters at range and the other tank's adds against him, and kept
			// the defence shut in a pull of three beside two unpulled packs of four; what a pull needs beyond the count
			// is the measured fall's question (BigMitigationHeldInPull, A393).
			var tarOnMeCount = 0;
			var attacked = false;
			var playerId = Player.Object?.GameObjectId ?? 0;
			if (playerId != 0)
			{
				foreach (var hostile in DataCenter.AllHostileTargets)
				{
					if (hostile.TargetObjectId == playerId && hostile.DistanceToPlayer() <= 3)
					{
						tarOnMeCount++;
						if (!attacked && hostile.IsEngagedByPlayer())
						{
							attacked = true;
						}
					}
				}
			}

			if (tarOnMeCount >= Service.Config.AutoDefenseNumber
				&& ObjectHelper.GetPlayerHealthRatio() <= Service.Config.HealthForAutoDefense
				&& attacked && DataCenter.EnemyHitPlayerThisFight)
			{
				DataCenter.TankPullOnPlayer = true;
				return true;

			}

			if (DataCenter.IsHostileCastingToTank)
			{
				return true;
			}

			if (DataCenter.BMRTankbusterImminent)
			{
				return true;
			}
		}

		if (DataCenter.Role is JobRole.Melee or JobRole.RangedPhysical or JobRole.RangedMagical)
		{
			// A cast actually landing on us covers the "buster went to the wrong person" case with a
			// real target, regardless of whether a tank is alive - leave this branch unrestricted.
			if (DataCenter.IsHostileCastingTankBusterAtMe)
			{
				return true;
			}

			// Who the tankbuster hits, BossModReborn states when it is the next predicted hit: its mask
			// names the targets. Only when the mask belongs to another event does the old proxy stand -
			// no tank alive to eat it. That proxy alone opened a Summoner's Radiant Aegis for a
			// tankbuster on a tank RSR did not count as one (a Duty Support tank with "Heal and raise
			// Party NPCs" off is not a party member here) (A220).
			if (DataCenter.BMRTankbusterImminent)
			{
				var hitsMe = DataCenter.BMRTankbusterHitsPlayer;
				if (hitsMe ?? DataCenter.PartyTank == null)
				{
					return true;
				}
			}
		}

		// Without a healer the player's own defence opens while an enemy attacks him, any role, not only for a
		// tankbuster or a pull; outside a tankbuster a mitigation on him goes only once it is back before the next one
		// on him is due (BaseAction, "KeptForTheNextTankbuster"): a tankbuster takes more than the auto-attacks in the
		// same window, and what covers it covers those too (A361).
		return DataCenter.UnhealedUnderAttack;
	}

	// An enemy holding the player as its target: it attacks him, or is on its way to. Whether its hits land is the
	// health history's question, which the defence does not need to ask - a mitigation pressed a moment early still
	// covers most of its window.
	private static bool EnemyAttacksPlayer()
	{
		var playerId = Player.Object?.GameObjectId ?? 0;
		if (playerId == 0)
		{
			return false;
		}

		foreach (var hostile in DataCenter.AllHostileTargets)
		{
			if (hostile.TargetObjectId == playerId)
			{
				return true;
			}
		}

		return false;
	}

	private static bool NonHealerHealLogic()
	{
		if (Service.Config.OnlyHealAsNonHealIfNoHealers && DataCenter.Role != JobRole.Healer && DataCenter.AnyLivingHealer(false))
		{
			return false;
		}
		return true;
	}

	private static AutoStatus StatusFromHealing()
	{
		if (!DataCenter.HPNotFull || !CanUseHealAction || DataCenter.IsTyrantCastingSpecialIndicator())
		{
			return AutoStatus.None;
		}

		if (!NonHealerHealLogic())
		{
			return AutoStatus.None;
		}

		var status = AutoStatus.None;

		var doomNeedHealingCount = 0;
		foreach (var member in DataCenter.PartyMembers)
		{
			if (member.DoomNeedHealing())
			{
				doomNeedHealingCount++;
			}
		}

		var canUseHealSpell = !DataCenter.IsInM9S || !StatusHelper.PlayerHasStatus(false, StatusHelper.HellInACellStatus);

		// The ability flags look ahead only as far as the animation lock, the spell flags by the rest
		// of the GCD and a cast: an off-GCD heal decided now lands now (A213).
		var singleAbilityCount = ShouldHealSingle(
			Service.Config.HealthSingleAbility,
			Service.Config.HealthSingleAbilityHot, true);

		var singleSpellCount = canUseHealSpell
			? ShouldHealSingle(
				Service.Config.HealthSingleSpell,
				Service.Config.HealthSingleSpellHot, false)
			: 0;

		// Upstream c79f584a5: "Only heal yourself as a non-healer" - the option's text leaves the party's area heals out.
		var onlyHealSelf = Service.Config.OnlyHealSelfWhenNoHealer
			&& DataCenter.Role != JobRole.Healer;

		var partyCount = DataCenter.PartyMembers.Count;
		var areaHotRatio = AreaHotRatio(partyCount);

		// Established once, read by both flags. Each recognition walks every casting enemy, and this
		// method asks for the ability flag and the spell flag; reading it per flag put two full passes
		// in every update, and with the defence branch a third. Same correction upstream just made for
		// partyCount and areaHotRatio one line above.
		//
		// One question for both flags since A292: a heal before the hit is called for when the hit would
		// leave somebody in danger, whether the heal is an ability or a spell. Asked at the flags' own
		// thresholds before, it fired on a full party before any raidwide big enough to cross them.
		var endangered = string.Empty;
		var healAheadOfHit = AnnouncedAreaCastIsUpForHealing()
			&& DataCenter.AnnouncedHitCallsForHealFirst(out endangered);

		// The probe a test in play needs: healing that arrives before a raidwide looks exactly
		// like healing that arrives for any other reason, so without this the rule cannot be told
		// apart from its own absence. Recorded per action, because the question runs every frame, and
		// written to the trace once per announcement: the trace of 14.10.2026 showed the hits and the
		// defence but not the heals sent ahead of them (A292).
		var announced = healAheadOfHit ? DataCenter.AnnouncedAreaAction : 0u;
		if (announced != 0)
		{
			DataCenter.HealedAheadOfAreaCast[announced] = DateTime.UtcNow;
			if (announced != _healAheadTraced)
			{
				var name = Service.GetSheet<Lumina.Excel.Sheets.Action>().GetRowOrDefault(announced)?.Name.ToString() ?? "?";
				DefenseTrace.Line($"heal ahead of {name} #{announced}: it would leave {endangered} in danger, "
					+ $"hit {DataCenter.AnnouncedAreaShare:P0} of max HP");
			}
		}

		_healAheadTraced = announced;

		if (!onlyHealSelf)
		{
			// The counts that call for an area heal leave out a member an area heal brings nothing (concept 07, A544, A1609).
			var areaAbilityCount = ShouldHealSingle(Service.Config.HealthSingleAbility, Service.Config.HealthSingleAbilityHot, true, true);
			var areaSpellCount = canUseHealSpell
				? ShouldHealSingle(Service.Config.HealthSingleSpell, Service.Config.HealthSingleSpellHot, false, true)
				: 0;

			if (doomNeedHealingCount > 1 || areaAbilityCount > 2
				|| healAheadOfHit
				|| ShouldHealArea(partyCount, Service.Config.HealthAreaAbility, Service.Config.HealthAreaAbilityHot, areaHotRatio, true))
			{
				status |= AutoStatus.HealAreaAbility;
			}

			if (canUseHealSpell && (doomNeedHealingCount > 1 || areaSpellCount > 2
				|| healAheadOfHit
				|| ShouldHealArea(partyCount, Service.Config.HealthAreaSpell, Service.Config.HealthAreaSpellHot, areaHotRatio, false)))
			{
				status |= AutoStatus.HealAreaSpell;
			}
		}

		if (onlyHealSelf)
		{
			var selfDoomed = StatusHelper.PlayerDoomNeedHealing();

			if (selfDoomed || ShouldHealSelf(Service.Config.HealthSingleAbility, Service.Config.HealthSingleAbilityHot, true))
			{
				status |= AutoStatus.HealSingleAbility;
			}

			if (canUseHealSpell && (selfDoomed || ShouldHealSelf(Service.Config.HealthSingleSpell, Service.Config.HealthSingleSpellHot, false)))
			{
				status |= AutoStatus.HealSingleSpell;
			}
		}
		else
		{
			if (doomNeedHealingCount > 0 || singleAbilityCount > 0)
			{
				status |= AutoStatus.HealSingleAbility;
			}

			if (canUseHealSpell && (doomNeedHealingCount > 0 || singleSpellCount > 0))
			{
				status |= AutoStatus.HealSingleSpell;
			}
		}

		return status;
	}

	private static bool ShouldHealArea(int partyCount, float healArea, float healAreaHot, float ratio, bool instant)
	{
		if (partyCount <= 2)
		{
			return false;
		}

		//
		// "Heal ahead of incoming damage" says every healing threshold reads the health a member is
		// heading for; these two read the level unless they take the forecast figures. Those are
		// computed apart from the level ones, which have many other readers, and equal them with the
		// setting off.
		DataCenter.ComputeForecastAreaStats(instant, out var average, out var difference, out var lowestAverage, out var lowestDifference);
		var threshold = Lerp(healArea, healAreaHot, ratio);
		return (partyCount > DataCenter.LightPartySize
			? lowestDifference < Service.Config.HealthDifference
				&& lowestAverage < threshold
			: difference < Service.Config.HealthDifference
				&& average < threshold)
			// Concept 07, "Ohne Gefahr trägt der HoT" (A1041): only for a member not left to his heal over time.
			&& AnyBelowNotCarried(threshold, instant);
	}

	private static bool ShouldAddAntiKnockback()
	{
		var why = AntiKnockbackReason();
		// A701 (concept 13): one trace line each time the flag opens, with the way that opened it.
		if (why != null && _antiKnockbackWhy == null)
		{
			DefenseTrace.Line($"anti-knockback: {why}");
		}

		_antiKnockbackWhy = why;
		return why != null;
	}

	// The way that calls for the anti-knockback actions now, in words; null for none.
	private static string? AntiKnockbackReason()
	{
		if (DataCenter.InCombat && DataCenter.IsInWindurst && StatusHelper.PlayerHasStatus(false, StatusID.WesterlyWinds) && StatusHelper.PlayerWillStatusEndGCD(2, 0, false, StatusID.WesterlyWinds))
		{
			return "Westerly Winds end within two GCDs (Windurst)";
		}

		if (DataCenter.InCombat && DataCenter.IsInWindurst && StatusHelper.PlayerHasStatus(false, StatusID.EasterlyWinds) && StatusHelper.PlayerWillStatusEndGCD(2, 0, false, StatusID.EasterlyWinds))
		{
			return "Easterly Winds end within two GCDs (Windurst)";
		}

		if (DataCenter.InCombat && Service.Config.UseKnockback && DataCenter.AreHostilesCastingKnockback)
		{
			return DataCenter.KnockbackReachingPlayer is { } cast
				? $"{cast.Action.Name.ToString()} #{cast.Action.RowId} by {cast.Caster.Name.TextValue} reaches you, listed knockback, lands in {DataCenter.KnockbackIn:F1} s"
				: "a listed knockback reaches you";
		}

		if (DataCenter.InCombat && Service.Config.UseBmrTimeline
			&& DataCenter.KnockbackCallsNow(DataCenter.BMRNextKnockbackIn, Service.Config.BMRKnockbackWindow))
		{
			return $"BossMod's timeline: a knockback in {DataCenter.BMRNextKnockbackIn:F1} s ({DataCenter.BMRActiveModuleName ?? "no module"}), whom it hits unnamed";
		}

		return null;
	}

	private static bool ShouldAddProvoke()
	{
		// "Provoke when there is another tank in the party" is asked where ProvokeTarget is chosen, for the
		// cases it names (ObjectHelper.CanProvoke); the co-tank rescue follows its own setting.
		return DataCenter.ProvokeTarget != null
			&& (DataCenter.InCombat || Service.Config.ProvokeAnything)
			&& (DataCenter.Role == JobRole.Tank || StatusHelper.PlayerHasStatus(true, StatusID.VariantUltimatumSet));
	}

	private static bool ShouldAddInterrupt()
	{
		return DataCenter.InCombat && DataCenter.InterruptTarget != null && Service.Config.InterruptibleMoreCheck;
	}

	private static bool ShouldAddTankStance()
	{
		return Service.Config.AutoTankStance && DataCenter.Role == JobRole.Tank && !CustomRotation.HasTankStance && !AnyOtherPartyTankWithStance();
	}

	private static bool ShouldAddSpeed()
	{
		if (DataCenter.IsPvP && DataCenter.IsMoving && Service.Config.PvpAllowSprintWithoutTarget && Svc.Targets.Target == null)
		{
			return true;
		}

		if (DataCenter.IsMoving && DataCenter.NotInCombatDelay && DataCenter.IsInDuty && Service.Config.AutoSpeedOutOfCombat)
		{
			return true;
		}

		if (DataCenter.IsMoving && DataCenter.NotInCombatDelay && !DataCenter.IsInDuty && Service.Config.AutoSpeedOutOfCombatNoDuty)
		{
			return true;
		}

		if (Service.Config.AutoSprintWithTank && DataCenter.IsMoving
			&& DataCenter.Role != JobRole.Tank
			&& !StatusHelper.PlayerHasStatus(false, StatusID.Sprint)
			&& AnyPartyTankSprinting())
		{
			return true;
		}

		return false;
	}

	// How far the party is under heals over time, for the area thresholds: the mean over the living members of each
	// one's own ratio. The player's own area HoT stood for the party before, from a list (A442): a ground HoT placed by
	// the co-healer away from the player, Kerachole or Celestial Opposition counted for nothing, and a single Regen
	// on the player would have counted for everybody. Where the HoT lies is what the members carry.
	private static float PartyHealingOfTimeRatio()
	{
		var sum = 0f;
		var living = 0;
		foreach (var member in DataCenter.PartyMembers)
		{
			if (member != null && !member.IsDead && member.MaxHp > 0)
			{
				sum += GetHealingOfTimeRatio(member);
				living++;
			}
		}

		return living == 0 ? 0f : sum / living;
	}

	private static float GetHealingOfTimeRatio(IBattleChara target)
	{
		const float buffWholeTime = 15;

		var buffTime = target.HealOverTimeLeft();

		return Math.Min(1, buffTime / buffWholeTime);
	}

	private static int ShouldHealSingle(float healSingle, float healSingleHot, bool instant, bool restorable = false)
	{
		var count = 0;
		foreach (var member in DataCenter.PartyMembers)
		{
			if (ShouldHealSingle(member, healSingle, healSingleHot, instant, restorable))
			{
				count++;
			}
		}
		return count;
	}

	private static bool ShouldHealSelf(float healSingle, float healSingleHot, bool instant)
	{
		if (Player.Object == null)
		{
			return false;
		}

		if (DataCenter.IsPvP && StatusHelper.PlayerHasStatus(false, StatusID.Mounted))
		{
			return false;
		}

		var doomed = StatusHelper.PlayerDoomNeedHealing();

		var ratio = doomed ? 0f : GetHealingOfTimeRatio(Player.Object);

		// Outside the Doom case this is the health the player is heading for by the time a heal
		// begun now would land - identical to the current ratio while HealAheadOfDamage is off, or
		// while the trend is not downward.
		var h = doomed ? 0.2f : ObjectHelper.GetForecastPlayerHealthRatio(instant);

		// "Zero" here means a corpse, and it has to be asked of the real health. The forecast
		// reaches zero for somebody who is alive and about to die - the very case this exists for -
		// and reading it here would suppress the heal exactly then.
		if (ObjectHelper.GetPlayerHealthRatio() == 0)
		{
			return false;
		}

		// The exclusions, the hold for a death trigger - relevant here for a dark knight running a rotation that heals
		// itself - and the protected threshold, for a tank healing itself while riding its own invulnerability: the same
		// as for every member (ObjectHelper.TryHealSingleThreshold, A432).
		if (!Player.Object.TryHealSingleThreshold(Lerp(healSingle, healSingleHot, ratio), out var threshold) || h >= threshold)
		{
			return false;
		}

		// Concept 07, "Ohne Gefahr trägt der HoT": this question sets the single heal flags under "Only heal yourself as a
		// non-healer", so it leaves the player to his heal over time as the party's flags leave a member.
		if (HotCarry.CarriesOutOfDanger(Player.Object))
		{
			HotCarry.NoteLeftAlone(Player.Object);
			return false;
		}

		return true;
	}

	// restorable: counted for the area heal, unless one brings him nothing (concept 07, A544, A1609).
	private static bool ShouldHealSingle(IBattleChara target, float healSingle, float healSingleHot, bool instant,
		bool restorable = false, bool leaveToHot = true, float without = 0f)
	{
		if (target == null)
		{
			return false;
		}

		if (DataCenter.IsPvP && StatusHelper.HasStatus(target, false, StatusID.Mounted))
		{
			return false;
		}

		var ratio = target.DoomNeedHealing() ? 0f : GetHealingOfTimeRatio(target);

		// Forecast rather than current: a level threshold crossed at a steep rate leaves less time
		// than the heal it triggers needs to arrive. Identical to the current ratio while
		// HealAheadOfDamage is off, or while the member's trend is not downward.
		var h = target.GetForecastHealthRatio(instant);
		if (restorable)
		{
			h = HealReduction.AreaHealRatio(target, h);
		}

		// Healing that lands for nothing is still excluded outright - NoNeedHealingStatus mixes
		// that case in with genuine invulnerabilities, and only the latter get the softer
		// treatment below.
		// "Zero" here means a corpse, and it has to be asked of the real health. The forecast
		// reaches zero for somebody who is alive and about to die - the very case this exists for -
		// and reading it here would suppress the heal exactly then.
		var actual = target.GetHealthRatio();
		if (actual == 0)
		{
			return false;
		}

		if (without != 0f)
		{
			h *= Math.Max(0f, actual - without) / actual;
		}

		// Living Dead is waiting for its bearer to die, and a heal above zero takes that away - not
		// a wasted cast but the loss of the trigger. Off by default: RSR also fires Living Dead as
		// a last-ditch save, and under that usage the death is not wanted at all. The hold releases
		// itself with enough lead time for a heal to land, after which the normal threshold applies.
		// A protective status lowers the threshold instead of removing it: suppressing the flag
		// outright meant that a protected tank who was the only wounded member got no healing at
		// all, and the two-GCD release before expiry is not enough time to bring one back up from
		// a few percent. Both, with the exclusions, are ObjectHelper.TryHealSingleThreshold's, which
		// the heal over time against damage over time shares (A432).
		if (!target.TryHealSingleThreshold(Lerp(healSingle, healSingleHot, ratio), out var threshold))
		{
			return false;
		}

		if (h >= threshold)
		{
			return false;
		}

		// Concept 07, "Ohne Gefahr trägt der HoT" (A1041): out of danger, his heal over time does the healing. Asked only
		// below the threshold, so the member is watched and noted only where a heal is really held back for him.
		if (leaveToHot && HotCarry.CarriesOutOfDanger(target))
		{
			HotCarry.NoteLeftAlone(target);
			return false;
		}

		return true;
	}

	private static float Lerp(float a, float b, float ratio)
	{
		return a + ((b - a) * ratio);
	}

	private static AutoStatus StatusFromCmdOrCondition()
	{
		var status = DataCenter.SpecialType switch
		{
			SpecialCommandType.NoCasting => AutoStatus.NoCasting,
			SpecialCommandType.HealArea => AutoStatus.HealAreaSpell
								| AutoStatus.HealAreaAbility,
			SpecialCommandType.HealSingle => AutoStatus.HealSingleSpell
								| AutoStatus.HealSingleAbility,
			SpecialCommandType.DefenseArea => AutoStatus.DefenseArea,
			SpecialCommandType.DefenseSingle => AutoStatus.DefenseSingle,
			SpecialCommandType.DispelStancePositional => AutoStatus.Dispel
								| AutoStatus.TankStance
								| AutoStatus.Positional,
			SpecialCommandType.RaiseShirk => AutoStatus.Raise
								| AutoStatus.Shirk,
			SpecialCommandType.MoveForward => AutoStatus.MoveForward,
			SpecialCommandType.MoveBack => AutoStatus.MoveBack,
			SpecialCommandType.AntiKnockback => AutoStatus.AntiKnockback,
			SpecialCommandType.Burst => AutoStatus.Burst,
			SpecialCommandType.Speed => AutoStatus.Speed,
			SpecialCommandType.Intercepting => AutoStatus.Intercepting,
			_ => AutoStatus.None,
		};

		if (!status.HasFlag(AutoStatus.Burst) && Service.Config.AutoBurst)
		{
			status |= AutoStatus.Burst;
		}

		return status;
	}

	internal static int CountPartyTanks()
	{
		var count = 0;
		foreach (var member in DataCenter.PartyMembers)
		{
			if (member.IsJobCategory(JobRole.Tank))
			{
				count++;
			}
		}
		return count;
	}

	private static bool AnyOtherPartyTankWithStance()
	{
		var playerId = Player.Object?.GameObjectId ?? 0;
		foreach (var member in DataCenter.PartyMembers)
		{
			if (member.GameObjectId != playerId && member.IsJobCategory(JobRole.Tank) && member.CurrentHp != 0
				&& member.HasStatus(false, StatusHelper.TankStanceStatus))
			{
				return true;
			}
		}
		return false;
	}

	private static bool AnyPartyTankSprinting()
	{
		foreach (var member in DataCenter.PartyMembers)
		{
			if (member.IsJobCategory(JobRole.Tank) && member.HasStatus(false, StatusID.Sprint))
			{
				return true;
			}
		}
		return false;
	}
}