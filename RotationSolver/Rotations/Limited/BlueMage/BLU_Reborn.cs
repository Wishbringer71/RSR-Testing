namespace RotationSolver.Rotations.Limited.BlueMage;

[Rotation("Reborn", CombatType.PvE, GameVersion = "7.58")]
[SourceCode(Path = "main/Rotations/Limited/BlueMage/BLU_Reborn.cs")]

public sealed partial class BLU_Reborn : BlueMageRotation
{
	[RotationConfig(CombatType.PvE, Name = "Use Basic Instinct")]
	public bool UseBasicInstinct { get; set; } = true;

	[RotationConfig(CombatType.PvE, Name = "Use Mighty Guard")]
	public bool UseMightyGuard { get; set; } = true;

	[RotationConfig(CombatType.PvE, Name = "Spam Gobskin, keeping its status active")]
	public bool GobskinSpam { get; set; } = true;

	[RotationConfig(CombatType.PvE, Name = "Use Transfusion to heal")]
	public bool UseTransfusion { get; set; } = false;

	[RotationConfig(CombatType.PvE, Name = "Use Bad Breath for AOE mitigation",
		Tooltip = "In a fight: before a hit on the party, Bad Breath lowers the damage of the enemies before you by 10% for 15 s, for one spell of damage.\nOff: only to interrupt a cast.")]
	public bool UseBadBreath { get; set; } = true;

	[RotationConfig(CombatType.PvE, Name = "Use Low Chance abilities",
		Tooltip = "In a fight: Level 5 Death, Missile, Doom and Tail Screw go where the HP they can take beat the filler.\nEach try without effect halves what the next is worth against that kind of enemy.\nOff: none of them.")]
	public bool LowChance { get; set; } = true;

	[RotationConfig(CombatType.PvE, Name = "Use Wild Rage for damage",
		Tooltip = "In a fight: Wild Rage hits a pack at the HP cost its effect text states. Skipped as tank or healer, and while a hit is announced.")]
	public bool UseWildRage { get; set; } = false;

	[RotationConfig(CombatType.PvE, Name = "Moon Flute only when it is safe: not as tank or healer in a party, no member in danger, no dangerous raidwide or tankbuster on you within its window",
		Tooltip = "In a fight: Moon Flute also waits as tank or healer of a party, while a member is or would be in danger, and before an announced tankbuster.\n"
			+ "Before a predicted raidwide when one as large as the largest of this fight would endanger a member, or none was seen yet.\nOff: only its damage value decides.")]
	public bool MoonFluteOnlyWhenSafe { get; set; } = true;

	[RotationConfig(CombatType.PvE, Name = "Use Apokalypsis where it deals more than what it holds back",
		Tooltip = "In a fight: Apokalypsis goes on enemies in a line, or as the last action before Waning Nocturne, while you stand still.\n"
			+ "Not while an area hit is announced. Moving ends it.\nOff: Being Mortal takes the recast they share.")]
	public bool UseApokalypsis { get; set; } = true;

	[RotationConfig(CombatType.PvE, Name = "Improve the Blue Mage set from your learned spells",
		Tooltip = "In a fight: out of combat, RSR fills free slots and unused fillers of your active set with "
			+ "learned spells it can cast, like Sonic Boom.\nOnce you change the set yourself, RSR leaves it "
			+ "alone.\nOff: your set stays as you made it.")]
	public bool ImproveBlueMageSet { get; set; } = true;

	/// <inheritdoc/>
	// A576: out of combat whether RSR is on or not - before, only in the 30 s after a fight until RSR turned itself off.
	protected override void UpdateServices()
	{
		base.UpdateServices();
		if (ImproveBlueMageSet)
		{
			ImproveActiveSet();
		}
	}

	#region Countdown logic

	protected override IAction? CountDownAction(float remainTime)
	{
		return base.CountDownAction(remainTime);
	}

	#endregion

	#region Emergency Logic

	protected override bool EmergencyAbility(IAction nextGCD, out IAction? act)
	{
		if (IsLastAbility(false, SurpanakhaPvE) && SurpanakhaPvE.Cooldown.HasOneCharge && SurpanakhaPvE.CanUse(out act, usedUp: true))
		{
			return true;
		}

		return base.EmergencyAbility(nextGCD, out act);
	}

	#endregion

	#region Move oGCD Logic

	protected override bool MoveForwardAbility(IAction nextGCD, out IAction? act)
	{
		return base.MoveForwardAbility(nextGCD, out act);
	}

	protected override bool MoveBackAbility(IAction nextGCD, out IAction? act)
	{
		return base.MoveBackAbility(nextGCD, out act);
	}

	protected override bool SpeedAbility(IAction nextGCD, out IAction? act)
	{
		return base.SpeedAbility(nextGCD, out act);
	}

	#endregion

	#region Heal/Defense oGCD Logic

	protected override bool HealAreaAbility(IAction nextGCD, out IAction? act)
	{
		return base.HealAreaAbility(nextGCD, out act);
	}

	protected override bool HealSingleAbility(IAction nextGCD, out IAction? act)
	{
		return base.HealSingleAbility(nextGCD, out act);
	}

	// Addle as for every caster (concept 01, "Minderung", A943).
	[RotationDesc(ActionID.AddlePvE)]
	protected override bool DefenseAreaAbility(IAction nextGCD, out IAction? act)
	{
		return UseAddle(out act) || base.DefenseAreaAbility(nextGCD, out act);
	}

	[RotationDesc(ActionID.AddlePvE)]
	protected override bool DefenseSingleAbility(IAction nextGCD, out IAction? act)
	{
		return UseAddle(out act) || base.DefenseSingleAbility(nextGCD, out act);
	}

	#endregion

	#region oGCD Logic

	protected override bool AttackAbility(IAction nextGCD, out IAction? act)
	{
		if (IsLastAbility(true, SurpanakhaPvE) && SurpanakhaPvE.CanUse(out act, usedUp: true))
		{
			return true;
		}

		// The second use ends the channel, so it goes before any other ability would (concept 01, "Kanäle: Phantomhast und
		// Apokalypsis", A1683).
		if (PhantomFlurryPvE_23289.CanUse(out act) && StatusHelper.PlayerWillStatusEnd(1, true, StatusID.PhantomFlurry))
		{
			return true;
		}

		if (WaxingIsClosing && (UseApokalypsisNow(out act) || UseBeingMortal(out act) || PhantomFlurryPvE.CanUse(out act)))
		{
			return true;
		}

		// Each ability waits for a planned Moon Flute on its own account (concept 01, "Der Burst wartet", A1511).
		if (!WaitsForFlute(SurpanakhaPvE) && SurpanakhaPvE.Cooldown.CurrentCharges == SurpanakhaPvE.Cooldown.MaxCharges && SurpanakhaPvE.CanUse(out act, usedUp: true))
		{
			return true;
		}

		if (!WaitsForFlute(SeaShantyPvE) && SeaShantyPvE.CanUse(out act))
		{
			return true;
		}

		if (!WaitsForFlute(FeatherRainPvE) && FeatherRainPvE.CanUse(out act))
		{
			return true;
		}

		if (!WaitsForFlute(EruptionPvE) && EruptionPvE.CanUse(out act))
		{
			return true;
		}

		if (!WaitsForFlute(MountainBusterPvE) && MountainBusterPvE.CanUse(out act))
		{
			return true;
		}

		if (!WaitsForFlute(ShockStrikePvE) && ShockStrikePvE.CanUse(out act))
		{
			return true;
		}

		if (!WaitsForFlute(GlassDancePvE) && GlassDancePvE.CanUse(out act))
		{
			return true;
		}

		if (VeilOfTheWhorlPvE.CanUse(out act))
		{
			return true;
		}

		if (!WaitsForFlute(QuasarPvE) && QuasarPvE.CanUse(out act))
		{
			return true;
		}

		if (!WaitsForFlute(JKickPvE) && JKickPvE.CanUse(out act))
		{
			return true;
		}

		if (!WaitsForFlute(BothEndsPvE) && BothEndsPvE.CanUse(out act))
		{
			return true;
		}

		if (!WaitsForFlute(NightbloomPvE) && NightbloomPvE.CanUse(out act))
		{
			return true;
		}

		if (UseApokalypsisNow(out act) || UseBeingMortal(out act) || UsePhantomFlurry(out act))
		{
			return true;
		}

		return base.AttackAbility(nextGCD, out act);
	}

	protected override bool InterruptAbility(IAction nextGCD, out IAction? act)
	{
		return base.InterruptAbility(nextGCD, out act);
	}

	protected override bool DispelAbility(IAction nextGCD, out IAction? act)
	{
		return base.DispelAbility(nextGCD, out act);
	}

	protected override bool AntiKnockbackAbility(IAction nextGCD, out IAction? act)
	{
		return base.AntiKnockbackAbility(nextGCD, out act);
	}

	protected override bool ProvokeAbility(IAction nextGCD, out IAction? act)
	{
		return base.ProvokeAbility(nextGCD, out act);
	}

	protected override bool GeneralAbility(IAction nextGCD, out IAction? act)
	{

		return base.GeneralAbility(nextGCD, out act);
	}

	#endregion

	#region GCD Logic

	protected override bool EmergencyGCD(IAction? nextGCD, out IAction? act)
	{
		if ((IsLastAbility(true, SurpanakhaPvE) || (SurpanakhaPvE.Cooldown.CurrentCharges == SurpanakhaPvE.Cooldown.MaxCharges && !WaitsForFlute(SurpanakhaPvE)))
			&& SurpanakhaPvE.CanUse(out act, usedUp: true))
		{
			return true;
		}

		// Diamondback turns Waxing into Waning at once and roots the player for its duration (effect text): only when the
		// player's health, carried forward over Waning, would fall into the critical class (concept 01, "Diamantrücken", A507).
		if (WaxingNocturneWillEnd && PlayerFallsInWaning && DiamondbackPvE.CanUse(out act))
		{
			return true;
		}

		if (UseMightyGuard && (IsTank || HasBasicInstinct))
		{
			if (MightyGuardPvE.CanUse(out act))
			{
				return true;
			}
		}

		if (UseBasicInstinct && BasicInstinctPvE.CanUse(out act))
		{
			return true;
		}

		if (EerieSoundwavePvE.CanUse(out act))
		{
			return true;
		}

		return base.EmergencyGCD(nextGCD, out act);
	}

	protected override bool ProvokeGCD(out IAction? act)
	{
		if (TheLookPvE.CanUse(out act, targetOverride: TargetType.Provoke, skipAoeCheck: true))
		{
			return true;
		}

		if (BadBreathPvE.CanUse(out act, targetOverride: TargetType.Provoke, skipAoeCheck: true))
		{
			return true;
		}

		if (StickyTonguePvE.CanUse(out act, targetOverride: TargetType.Provoke))
		{
			return true;
		}

		if (FrogLegsPvE.CanUse(out act))
		{
			return true;
		}

		return base.ProvokeGCD(out act);
	}

	protected override bool MyInterruptGCD(out IAction? act)
	{
		// Instant and an interrupt, where a stun needs its cast time and an enemy that is not immune (concept 08, A1356).
		if (FlyingSardinePvE.CanUse(out act, targetOverride: TargetType.Interrupt))
		{
			return true;
		}

		foreach (var enemy in DataCenter.InterruptCandidates)
		{
			if (BadBreathStopsCast(enemy, enemy.TotalCastTime - enemy.CurrentCastTime, StopLag(), out act)
				|| StunStopsCast(enemy, enemy.TotalCastTime - enemy.CurrentCastTime, StopLag(), out act))
			{
				return true;
			}
		}

		return base.MyInterruptGCD(out act);
	}

	protected override bool GeneralGCD(out IAction? act)
	{
		return UseUtilityAndDebuffs(out act)
			|| MaintainDoTs(out act)
			|| SpendCooldowns(out act)
			|| UseSituational(out act)
			|| UseFiller(out act)
			|| base.GeneralGCD(out act);
	}

	protected override bool RaiseGCD(out IAction? act)
	{
		if (AngelWhisperPvE.CanUse(out act))
		{
			return true;
		}

		return base.RaiseGCD(out act);
	}

	protected override bool DispelGCD(out IAction? act)
	{
		if (ExuviationReachesDispelTarget && ExuviationPvE.CanUse(out act, targetOverride: TargetType.Self))
		{
			return true;
		}

		return base.DispelGCD(out act);
	}

	protected override bool MoveForwardGCD(out IAction? act)
	{
		if (LoomPvE.CanUse(out act))
		{
			return true;
		}

		return base.MoveForwardGCD(out act);
	}

	protected override bool HealSingleGCD(out IAction? act)
	{
		if (UseTransfusion)
		{
			if (TransfusionPvE.CanUse(out act))
			{
				return true;
			}
		}

		if (RehydrationPvE.CanUse(out act))
		{
			return true;
		}

		if (PomCurePvE.CanUse(out act))
		{
			return true;
		}

		return base.HealSingleGCD(out act);
	}

	protected override bool HealAreaGCD(out IAction? act)
	{
		if (WhiteWindFillsEveryone && WhiteWindPvE.CanUse(out act))
		{
			return true;
		}

		if (AngelsSnackPvE.CanUse(out act, skipStatusProvideCheck: !IsHealer))
		{
			return true;
		}

		if (WhiteWindPvE.CanUse(out act))
		{
			return true;
		}

		if (StotramPvE_23416.CanUse(out act))
		{
			return true;
		}

		if (ExuviationPvE.CanUse(out act))
		{
			return true;
		}

		return base.HealAreaGCD(out act);
	}

	protected override bool DefenseSingleGCD(out IAction? act)
	{
		if (DiamondbackPvE.CanUse(out act))
		{
			return true;
		}

		if (ToadOilPvE.CanUse(out act))
		{
			return true;
		}

		if (DragonForcePvE.CanUse(out act))
		{
			return true;
		}

		// Halves one of the two kinds of damage for 10 s; which one its text does not say (concept 01, "Minderung", A943).
		if (ForceFieldPvE.CanUse(out act, targetOverride: TargetType.Self))
		{
			return true;
		}

		if (IsTank)
		{
			if (CactguardPvE.CanUse(out act, targetOverride: TargetType.Self))
			{
				return true;
			}
		}

		if (CactguardPvE.CanUse(out act))
		{
			return true;
		}

		if (ChelonianGatePvE.CanUse(out act, targetOverride: TargetType.Self))
		{
			return true;
		}

		return base.DefenseSingleGCD(out act);
	}

	protected override bool DefenseAreaGCD(out IAction? act)
	{
		if (UseBadBreath)
		{
			// Whether two Blue Mages' damage downs add up is not known: one is enough.
			if (BadBreathPvE.CanUse(out act, targetOverride: TargetType.HighHP, skipAoeCheck: true,
				targetFilter: static t => !t.HasStatus(false, StatusID.Malodorous)))
			{
				return true;
			}
		}

		if (IsHealer)
		{
			if (AngelsSnackPvE.CanUse(out act))
			{
				return true;
			}
		}

		if (GobskinPvE.CanUse(out act))
		{
			return true;
		}

		if (ColdFogPvE.CanUse(out act))
		{
			return true;
		}

		return base.DefenseAreaGCD(out act);
	}

	#endregion

	#region Extra Methods

	public override bool CanHealSingleSpell
	{
		get
		{
			var aliveHealerCount = 0;
			var healers = PartyMembers.GetJobCategory(JobRole.Healer);
			foreach (var h in healers)
			{
				if (!h.IsDead)
				{
					aliveHealerCount++;
				}
			}

			return base.CanHealSingleSpell && (IsHealer || aliveHealerCount == 0);
		}
	}
	public override bool CanHealAreaSpell
	{
		get
		{
			var aliveHealerCount = 0;
			var healers = PartyMembers.GetJobCategory(JobRole.Healer);
			foreach (var h in healers)
			{
				if (!h.IsDead)
				{
					aliveHealerCount++;
				}
			}

			return base.CanHealAreaSpell && (IsHealer || aliveHealerCount == 0);
		}
	}
	#endregion
}