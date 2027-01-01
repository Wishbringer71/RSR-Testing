using CombatRole = RotationSolver.Engine.Data.CombatRole;
namespace RotationSolver.Rotations.Limited.BlueMage;

public partial class BlueMageRotation
{
	#region Status Tracking
	/// <summary>
	/// 
	/// </summary>
	public static bool WaxingNocturneWillEnd => HasWaxingNocturne && StatusHelper.PlayerWillStatusEndGCD(2, 0, false, StatusID.WaxingNocturne);

	/// <summary>
	/// 
	/// </summary>
	public static bool HasWaxingNocturne => StatusHelper.PlayerHasStatus(true, StatusID.WaxingNocturne);

	/// <summary>
	/// 
	/// </summary>
	public static bool HasWaningNocturne => StatusHelper.PlayerHasStatus(true, StatusID.WaningNocturne);

	/// <summary>
	/// 
	/// </summary>
	public static bool HasBasicInstinct => StatusHelper.PlayerHasStatus(true, StatusID.BasicInstinct);

	/// <summary>
	/// 
	/// </summary>
	public static bool HasSurpanakhasFury => StatusHelper.PlayerHasStatus(true, StatusID.SurpanakhasFury);

	/// <summary>
	/// 
	/// </summary>
	public static bool HasHarmonizedBoost => StatusHelper.PlayerHasStatus(true, StatusID.Boost_1716) || StatusHelper.PlayerHasStatus(true, StatusID.Harmonized);

	/// <summary>
	/// 
	/// </summary>
	public static bool IsTank => StatusHelper.PlayerHasStatus(true, StatusID.AethericMimicryTank);

	/// <summary>
	/// 
	/// </summary>
	public static bool IsDPS => StatusHelper.PlayerHasStatus(true, StatusID.AethericMimicryDps);

	/// <summary>
	/// 
	/// </summary>
	public static bool IsHealer => StatusHelper.PlayerHasStatus(true, StatusID.AethericMimicryHealer);

	/// <summary>
	/// 
	/// </summary>
	public static bool NoMimicry => !IsTank && !IsDPS && !IsHealer;
	#endregion

	#region Value against the filler and the Moon Flute window (concept 01, "Blaumagier", A507)

	#region Improving the active set from the learned spells (concept 01, "Verbessern statt ersetzen", A509)

	private static int _setWrittenSlot = -1;

	#endregion

	#endregion

	/// <summary>
	/// 
	/// </summary>
	public override MedicineType MedicineType => MedicineType.Intelligence;

	// Only while it is in the set: without it he raises nobody, and nothing is kept for a raise (A1825).
	private protected sealed override IBaseAction? Raise => AngelWhisperPvE.Info.IsOnSlot ? AngelWhisperPvE : null;
	private protected sealed override IBaseAction TankStance => MightyGuardPvE;

	/// <summary>
	/// 
	/// </summary>
	public static CombatRole BlueId => IsTank ? CombatRole.Tank : IsHealer ? CombatRole.Healer : CombatRole.DPS;

	/// <summary>
	/// Gets the job role based on the current Aetheric Mimicry status.
	/// </summary>
	public new static JobRole Role => IsTank ? JobRole.Tank : IsHealer ? JobRole.Healer : JobRole.RangedMagical;

	static partial void ModifyWaterCannonPvE(ref ActionSetting setting)
	{
		setting.AttackTypeOverride = AttackType.Magic;
		setting.AspectOverride = Aspect.Water;
	}

	static partial void ModifyFlameThrowerPvE(ref ActionSetting setting)
	{
		setting.AttackTypeOverride = AttackType.Magic;
		setting.AspectOverride = Aspect.Fire;
		setting.IsFriendly = false;
		setting.CreateConfig = () => new ActionConfig()
		{
			AoeCount = 3,
		};
	}

	static partial void ModifyAquaBreathPvE(ref ActionSetting setting)
	{
		setting.AttackTypeOverride = AttackType.Magic;
		setting.AspectOverride = Aspect.Water;
		setting.TargetStatusProvide = [StatusID.Dropsy_1736];
		setting.IsFriendly = false;
		setting.CreateConfig = () => new ActionConfig()
		{
			AoeCount = 3,
		};
	}

	static partial void ModifyFlyingFrenzyPvE(ref ActionSetting setting)
	{
		// "Delivers a jumping physical attack to target" (effect text): a leap onto the target, so its path is checked and
		// it stays within the reach the player allows damaging gap closers (concept 03, A519).
		setting.SpecialType = SpecialActionType.HostileMovingAttack;
		setting.CanTarget = static t => GapCloserAllowed(t, pressed: ActionID.FlyingFrenzyPvE);
		setting.AttackTypeOverride = AttackType.Physical;
		setting.AspectOverride = Aspect.Blunt;
		setting.CreateConfig = () => new ActionConfig()
		{
			AoeCount = 3,
		};
	}

	static partial void ModifyDrillCannonsPvE(ref ActionSetting setting)
	{
		setting.AttackTypeOverride = AttackType.Physical;
		setting.AspectOverride = Aspect.Piercing;
		setting.CreateConfig = () => new ActionConfig()
		{
			AoeCount = 3,
		};
		setting.IsFriendly = false;
		setting.TargetStatusNeed = [StatusID.Petrification, StatusID.Petrification_1511, StatusID.Petrification_3007, StatusID.Petrification_4445, StatusID.Petrification];
	}

	static partial void ModifyHighVoltagePvE(ref ActionSetting setting)
	{
		setting.AttackTypeOverride = AttackType.Magic;
		setting.AspectOverride = Aspect.Lightning;
		setting.IsParalysisSpell = true;
		setting.TargetStatusProvide = [StatusID.Paralysis];
		setting.TargetStatusNeed = [StatusID.Dropsy_1736];
		setting.IsFriendly = false;
		setting.CreateConfig = () => new ActionConfig()
		{
			AoeCount = 3,
		};
	}

	static partial void ModifyLoomPvE(ref ActionSetting setting)
	{
		// "Move quickly to the specified location": placed ahead by the area-move logic, its way checked, and a press of
		// the player's own is not intercepted (concept 03, A520). As a ground heal it landed at the party or the boss.
		setting.TargetType = TargetType.Move;
		setting.SpecialType = SpecialActionType.GroundTargetMove;
		setting.AttackTypeOverride = AttackType.Magic;
		setting.AspectOverride = Aspect.Lightning;
		setting.IsFriendly = true;
		setting.CreateConfig = () => new ActionConfig()
		{
			AoeCount = 1,
		};
	}

	static partial void ModifyFinalStingPvE(ref ActionSetting setting)
	{
		setting.AttackTypeOverride = AttackType.Physical;
		setting.AspectOverride = Aspect.Piercing;
		setting.ActionCheck = () => !StatusHelper.PlayerHasStatus(true, StatusID.BrushWithDeath);
		setting.CreateConfig = () => new ActionConfig()
		{
			AoeCount = 1,
		};
	}

	static partial void ModifySongOfTormentPvE(ref ActionSetting setting)
	{
		setting.AttackTypeOverride = AttackType.Magic;
		setting.AspectOverride = Aspect.Unaspected;
		setting.TargetStatusProvide = [StatusID.Bleeding_1714];
	}

	static partial void ModifyGlowerPvE(ref ActionSetting setting)
	{
		setting.AttackTypeOverride = AttackType.Magic;
		setting.AspectOverride = Aspect.Lightning;
		setting.IsParalysisSpell = true;
		setting.TargetStatusProvide = [StatusID.Paralysis];
		setting.CreateConfig = () => new ActionConfig()
		{
			AoeCount = 1,
		};
	}

	static partial void ModifyPlaincrackerPvE(ref ActionSetting setting)
	{
		setting.AttackTypeOverride = AttackType.Magic;
		setting.AspectOverride = Aspect.Earth;
		setting.IsFriendly = false;
		setting.CreateConfig = () => new ActionConfig()
		{
			AoeCount = 1,
		};
	}

	static partial void ModifyBristlePvE(ref ActionSetting setting)
	{
		setting.IsFriendly = true;
		setting.StatusProvide = [StatusID.Boost_1716, StatusID.Harmonized];
		setting.CreateConfig = () => new ActionConfig()
		{
			AoeCount = 1,
		};
	}

	static partial void ModifyWhiteWindPvE(ref ActionSetting setting)
	{
		setting.CreateConfig = () => new ActionConfig()
		{
			AoeCount = 1,
		};
	}

	static partial void ModifyLevel5PetrifyPvE(ref ActionSetting setting)
	{
		setting.AttackTypeOverride = AttackType.Magic;
		setting.AspectOverride = Aspect.Unaspected;
		setting.IsPetrificationSpell = true;
		setting.TargetStatusProvide = [StatusID.Petrification];
		setting.IsFriendly = false;
		setting.CreateConfig = () => new ActionConfig()
		{
			AoeCount = 1,
		};
	}

	static partial void ModifySharpenedKnifePvE(ref ActionSetting setting)
	{
		setting.AttackTypeOverride = AttackType.Physical;
		setting.AspectOverride = Aspect.Slashing;
		setting.TargetStatusNeed = [StatusID.Stun, StatusID.Stun_1343, StatusID.Stun_142, StatusID.Stun_149, StatusID.Stun_1513, StatusID.Stun_1521, StatusID.Stun_1522, StatusID.Stun_201, StatusID.Stun_2656, StatusID.Stun_2953, StatusID.Stun_3408, StatusID.Stun_4163, StatusID.Stun_4374, StatusID.Stun_4378, StatusID.Stun_4433, StatusID.Stun_5043];
	}

	static partial void ModifyIceSpikesPvE(ref ActionSetting setting)
	{
		setting.AttackTypeOverride = AttackType.Magic;
		setting.AspectOverride = Aspect.Ice;
		setting.StatusProvide = [StatusID.IceSpikes_1720, StatusID.VeilOfTheWhorl_1724, StatusID.Schiltron];
		setting.IsFriendly = true;
		setting.TargetType = TargetType.Self;
	}

	static partial void ModifyBloodDrainPvE(ref ActionSetting setting)
	{
		setting.AttackTypeOverride = AttackType.Magic;
		setting.AspectOverride = Aspect.Unaspected;
	}

	static partial void ModifyAcornBombPvE(ref ActionSetting setting)
	{
		setting.AttackTypeOverride = AttackType.Magic;
		setting.AspectOverride = Aspect.Unaspected;
		setting.IsSleepSpell = true;
		setting.TargetStatusProvide = [StatusID.Sleep];
		setting.CreateConfig = () => new ActionConfig()
		{
			AoeCount = 1,
		};
	}

	static partial void ModifyBombTossPvE(ref ActionSetting setting)
	{
		setting.AttackTypeOverride = AttackType.Magic;
		setting.AspectOverride = Aspect.Fire;
		setting.IsStunSpell = true;
		setting.TargetStatusProvide = [StatusID.Stun];
		setting.IsFriendly = false;
		setting.CreateConfig = () => new ActionConfig()
		{
			AoeCount = 1,
		};
	}

	static partial void ModifyOffguardPvE(ref ActionSetting setting)
	{
		setting.AttackTypeOverride = AttackType.Magic;
		setting.AspectOverride = Aspect.Unaspected;
		setting.TargetStatusProvide = [StatusID.Offguard];
	}

	static partial void ModifySelfdestructPvE(ref ActionSetting setting)
	{
		setting.AttackTypeOverride = AttackType.Magic;
		setting.AspectOverride = Aspect.Fire;
		setting.ActionCheck = () => !StatusHelper.PlayerHasStatus(true, StatusID.BrushWithDeath);
		setting.IsFriendly = false;
		setting.CreateConfig = () => new ActionConfig()
		{
			AoeCount = 1,
		};
	}

	static partial void ModifyTransfusionPvE(ref ActionSetting setting)
	{
		setting.AttackTypeOverride = AttackType.Magic;
		setting.AspectOverride = Aspect.Unaspected;
		setting.ActionCheck = () => !StatusHelper.PlayerHasStatus(true, StatusID.BrushWithDeath);
		setting.IsFriendly = true;
	}

	static partial void ModifyFazePvE(ref ActionSetting setting)
	{
		setting.AttackTypeOverride = AttackType.Magic;
		setting.AspectOverride = Aspect.Unaspected;
		setting.IsStunSpell = true;
		setting.TargetStatusProvide = [StatusID.Stun];
		setting.CreateConfig = () => new ActionConfig()
		{
			AoeCount = 1,
		};
	}

	static partial void ModifyFlyingSardinePvE(ref ActionSetting setting)
	{
		//setting.TargetType = TargetType.Interrupt;
		setting.AttackTypeOverride = AttackType.Physical;
		setting.AspectOverride = Aspect.Piercing;
		setting.IsInterruptSpell = true;
	}

	static partial void ModifySnortPvE(ref ActionSetting setting)
	{
		setting.AttackTypeOverride = AttackType.Magic;
		setting.AspectOverride = Aspect.Wind;
		setting.IsFriendly = false;
		setting.IsInterruptSpell = true;
		setting.CreateConfig = () => new ActionConfig()
		{
			AoeCount = 1,
		};
		setting.ActionCheck = () =>
		{
			if (Player == null)
			{
				return false;
			}

			var playerFace = Player.GetFaceVector();
			var playerPos = Player.Position;
			const float snortRange = 6f;
			const double coneHalfAngle = Math.PI / 4; // 45 degrees each side = 90 degree cone
			foreach (var target in DataCenter.AllHostileTargets)
			{
				if (!target.CanInterrupt())
				{
					continue;
				}

				if (target.DistanceToPlayer() > snortRange)
				{
					continue;
				}

				var dir = Vector3.Normalize(target.Position - playerPos);
				var angle = playerFace.AngleTo(dir);
				if (angle <= coneHalfAngle)
				{
					return true;
				}
			}
			return false;
		};
	}

	static partial void Modify_4TonzeWeightPvE(ref ActionSetting setting)
	{
		setting.AttackTypeOverride = AttackType.Physical;
		setting.AspectOverride = Aspect.Blunt;
		setting.IsHeavySpell = true;
		setting.TargetStatusProvide = [StatusID.Heavy];
		setting.CreateConfig = () => new ActionConfig()
		{
			AoeCount = 1,
		};
	}

	static partial void ModifyTheLookPvE(ref ActionSetting setting)
	{
		setting.AttackTypeOverride = AttackType.Magic;
		setting.AspectOverride = Aspect.Unaspected;
		setting.IsFriendly = false;
		//setting.TargetType = TargetType.Provoke;
		setting.CreateConfig = () => new ActionConfig()
		{
			AoeCount = 1,
		};
	}

	static partial void ModifyBadBreathPvE(ref ActionSetting setting)
	{
		setting.AttackTypeOverride = AttackType.Magic;
		setting.AspectOverride = Aspect.Unaspected;
		setting.IsFriendly = false;
		setting.TargetStatusProvide = [StatusID.Slow, StatusID.Heavy, StatusID.Blind, StatusID.Paralysis, StatusID.Poison, StatusID.Malodorous];
		setting.CreateConfig = () => new ActionConfig()
		{
			AoeCount = 1,
		};
	}

	static partial void ModifyDiamondbackPvE(ref ActionSetting setting)
	{
		setting.StatusProvide = [StatusID.Diamondback];
		setting.IsFriendly = true;
		setting.CreateConfig = () => new ActionConfig()
		{
			AoeCount = 1,
		};
	}

	static partial void ModifyMightyGuardPvE(ref ActionSetting setting)
	{
		setting.StatusProvide = [StatusID.MightyGuard];
	}

	static partial void ModifyStickyTonguePvE(ref ActionSetting setting)
	{
		setting.AttackTypeOverride = AttackType.Physical;
		setting.AspectOverride = Aspect.Blunt;
		setting.IsStunSpell = true;
		setting.TargetStatusProvide = [StatusID.Stun];
	}

	static partial void ModifyToadOilPvE(ref ActionSetting setting)
	{
		setting.StatusProvide = [StatusID.ToadOil];
		setting.IsFriendly = true;
	}

	static partial void ModifyTheRamsVoicePvE(ref ActionSetting setting)
	{
		setting.AttackTypeOverride = AttackType.Magic;
		setting.AspectOverride = Aspect.Ice;
		setting.TargetStatusProvide = [StatusID.DeepFreeze_1731];
		setting.IsFriendly = false;
		setting.CreateConfig = () => new ActionConfig()
		{
			AoeCount = 1,
		};
	}

	static partial void ModifyTheDragonsVoicePvE(ref ActionSetting setting)
	{
		setting.AttackTypeOverride = AttackType.Magic;
		setting.AspectOverride = Aspect.Lightning;
		setting.IsParalysisSpell = true;
		setting.TargetStatusProvide = [StatusID.Paralysis];
		setting.TargetStatusNeed = [StatusID.DeepFreeze_1731];
		setting.IsFriendly = false;
		setting.CreateConfig = () => new ActionConfig()
		{
			AoeCount = 1,
		};
	}

	static partial void ModifyMissilePvE(ref ActionSetting setting)
	{
		setting.AttackTypeOverride = AttackType.Magic;
		setting.AspectOverride = Aspect.Unaspected;
		setting.TargetType = TargetType.HighHPPercent;
		setting.IsFlatDamageDeath = true;
	}

	static partial void Modify_1000NeedlesPvE(ref ActionSetting setting)
	{
		setting.AttackTypeOverride = AttackType.Physical;
		setting.AspectOverride = Aspect.Piercing;
		setting.TargetType = TargetType.LowHP;
		setting.CreateConfig = () => new ActionConfig()
		{
			AoeCount = 1,
		};
	}

	static partial void ModifyInkJetPvE(ref ActionSetting setting)
	{
		setting.AttackTypeOverride = AttackType.Magic;
		setting.AspectOverride = Aspect.Unaspected;
		setting.IsBlindSpell = true;
		setting.TargetStatusProvide = [StatusID.Blind];
		setting.IsFriendly = false;
		setting.CreateConfig = () => new ActionConfig()
		{
			AoeCount = 1,
		};
	}

	static partial void ModifyFireAngonPvE(ref ActionSetting setting)
	{
		setting.AttackTypeOverride = AttackType.Physical;
		setting.AspectOverride = Aspect.Piercing;
		setting.AdditionalAspects = [Aspect.Fire];
		setting.CreateConfig = () => new ActionConfig()
		{
			AoeCount = 1,
		};
	}

	static partial void ModifyMoonFlutePvE(ref ActionSetting setting)
	{
		setting.StatusProvide = [StatusID.WaxingNocturne];
		setting.IsFriendly = true;
	}

	static partial void ModifyTailScrewPvE(ref ActionSetting setting)
	{
		setting.AttackTypeOverride = AttackType.Magic;
		setting.AspectOverride = Aspect.Unaspected;
		setting.IsFlatDamageDeath = true;
	}

	static partial void ModifyMindBlastPvE(ref ActionSetting setting)
	{
		setting.AttackTypeOverride = AttackType.Magic;
		setting.AspectOverride = Aspect.Unaspected;
		setting.IsParalysisSpell = true;
		setting.TargetStatusProvide = [StatusID.Paralysis];
		setting.IsFriendly = false;
		setting.CreateConfig = () => new ActionConfig()
		{
			AoeCount = 2,
		};
	}

	static partial void ModifyDoomPvE(ref ActionSetting setting)
	{
		setting.AttackTypeOverride = AttackType.Magic;
		setting.AspectOverride = Aspect.Unaspected;
		setting.TargetStatusProvide = [StatusID.Doom_1738];
		// "Has no effect on enemies whose level is higher than your own" - the fixed-or-lethal class (A507).
		setting.IsFlatDamageDeath = true;
	}

	static partial void ModifyPeculiarLightPvE(ref ActionSetting setting)
	{
		setting.AttackTypeOverride = AttackType.Magic;
		setting.AspectOverride = Aspect.Unaspected;
		setting.TargetStatusProvide = [StatusID.PeculiarLight];
		setting.IsFriendly = false;
		setting.CreateConfig = () => new ActionConfig()
		{
			AoeCount = 3,
		};
	}

	static partial void ModifyFeatherRainPvE(ref ActionSetting setting)
	{
		setting.AttackTypeOverride = AttackType.Magic;
		setting.AspectOverride = Aspect.Wind;
		setting.TargetStatusProvide = [StatusID.Windburn_1723];
		setting.IsFriendly = false;
		setting.CreateConfig = () => new ActionConfig()
		{
			AoeCount = 1,
		};
	}

	static partial void ModifyEruptionPvE(ref ActionSetting setting)
	{
		setting.AttackTypeOverride = AttackType.Magic;
		setting.AspectOverride = Aspect.Fire;
		setting.CreateConfig = () => new ActionConfig()
		{
			AoeCount = 1,
		};
	}

	static partial void ModifyMountainBusterPvE(ref ActionSetting setting)
	{
		setting.AttackTypeOverride = AttackType.Physical;
		setting.AspectOverride = Aspect.Blunt;
		setting.AdditionalAspects = [Aspect.Earth];
		setting.IsFriendly = false;
		setting.CreateConfig = () => new ActionConfig()
		{
			AoeCount = 1,
		};
	}

	static partial void ModifyShockStrikePvE(ref ActionSetting setting)
	{
		setting.AttackTypeOverride = AttackType.Magic;
		setting.AspectOverride = Aspect.Lightning;
		setting.CreateConfig = () => new ActionConfig()
		{
			AoeCount = 1,
		};
	}

	static partial void ModifyGlassDancePvE(ref ActionSetting setting)
	{
		setting.AttackTypeOverride = AttackType.Magic;
		setting.AspectOverride = Aspect.Ice;
		setting.IsFriendly = false;
		setting.CreateConfig = () => new ActionConfig()
		{
			AoeCount = 1,
		};
	}

	static partial void ModifyVeilOfTheWhorlPvE(ref ActionSetting setting)
	{
		setting.AttackTypeOverride = AttackType.Magic;
		setting.AspectOverride = Aspect.Water;
		setting.StatusProvide = [StatusID.IceSpikes_1720, StatusID.VeilOfTheWhorl_1724, StatusID.Schiltron];
		setting.TargetType = TargetType.Self;
		setting.IsFriendly = true;
		setting.CreateConfig = () => new ActionConfig()
		{
			AoeCount = 1,
		};
	}

	static partial void ModifyAlpineDraftPvE(ref ActionSetting setting)
	{
		setting.AttackTypeOverride = AttackType.Magic;
		setting.AspectOverride = Aspect.Wind;
		setting.CreateConfig = () => new ActionConfig()
		{
			AoeCount = 1,
		};
	}

	static partial void ModifyProteanWavePvE(ref ActionSetting setting)
	{
		setting.AttackTypeOverride = AttackType.Magic;
		setting.AspectOverride = Aspect.Water;
		setting.IsFriendly = false;
		setting.CreateConfig = () => new ActionConfig()
		{
			AoeCount = 1,
		};
	}

	static partial void ModifyNortherliesPvE(ref ActionSetting setting)
	{
		setting.AttackTypeOverride = AttackType.Magic;
		setting.AspectOverride = Aspect.Ice;
		setting.TargetStatusNeed = [StatusID.Dropsy_1736];
		setting.IsFriendly = false;
		setting.CreateConfig = () => new ActionConfig()
		{
			AoeCount = 1,
		};
	}

	static partial void ModifyElectrogenesisPvE(ref ActionSetting setting)
	{
		setting.AttackTypeOverride = AttackType.Magic;
		setting.AspectOverride = Aspect.Lightning;
		setting.IsFriendly = false;
		setting.CreateConfig = () => new ActionConfig()
		{
			AoeCount = 1,
		};
	}

	static partial void ModifyKaltstrahlPvE(ref ActionSetting setting)
	{
		setting.AttackTypeOverride = AttackType.Physical;
		setting.AspectOverride = Aspect.Slashing;
		setting.IsFriendly = false;
		setting.CreateConfig = () => new ActionConfig()
		{
			AoeCount = 1,
		};
	}

	static partial void ModifyAbyssalTransfixionPvE(ref ActionSetting setting)
	{
		setting.AttackTypeOverride = AttackType.Physical;
		setting.AspectOverride = Aspect.Piercing;
		setting.IsParalysisSpell = true;
		setting.TargetStatusProvide = [StatusID.Paralysis];
	}

	static partial void ModifyChirpPvE(ref ActionSetting setting)
	{
		setting.AttackTypeOverride = AttackType.Magic;
		setting.AspectOverride = Aspect.Unaspected;
		setting.IsSleepSpell = true;
		setting.TargetStatusProvide = [StatusID.Sleep];
		setting.CreateConfig = () => new ActionConfig()
		{
			AoeCount = 1,
		};
	}

	static partial void ModifyEerieSoundwavePvE(ref ActionSetting setting)
	{
		setting.AttackTypeOverride = AttackType.Magic;
		setting.AspectOverride = Aspect.Unaspected;
		setting.RemovesBenefit = true;
		setting.IsFriendly = false;
		setting.CreateConfig = () => new ActionConfig()
		{
			AoeCount = 1,
		};
	}

	static partial void ModifyPomCurePvE(ref ActionSetting setting)
	{
		setting.IsFriendly = true;
		setting.GCDSingleHeal = true;
	}

	static partial void ModifyGobskinPvE(ref ActionSetting setting)
	{
		setting.AttackTypeOverride = AttackType.Magic;
		setting.AspectOverride = Aspect.Unaspected;
		setting.StatusProvide = [StatusID.Gobskin];
		setting.CreateConfig = () => new ActionConfig()
		{
			AoeCount = 1,
		};
	}

	static partial void ModifyMagicHammerPvE(ref ActionSetting setting)
	{
		setting.AttackTypeOverride = AttackType.Magic;
		setting.AspectOverride = Aspect.Unaspected;
		// No StatusProvide = [Conked]: Conked is the debuff on the target, and StatusProvide is read
		// against the player. Nor would a lockout on the target help: Magic Hammer is a 250-potency area attack that also restores 1000 MP, used
		// from BLU_Reborn.UseFiller. Conked is its side effect, not its purpose, so a lockout while
		// Conked is up would cost damage and MP to avoid refreshing a debuff nobody waits on.

		setting.CreateConfig = () => new ActionConfig()
		{
			AoeCount = 1,
		};
	}

	static partial void ModifyAvailPvE(ref ActionSetting setting)
	{
		//setting.StatusProvide = [StatusID.Avail];
	}

	static partial void ModifyFrogLegsPvE(ref ActionSetting setting)
	{
		setting.AttackTypeOverride = AttackType.Magic;
		setting.AspectOverride = Aspect.Unaspected;
		setting.TargetType = TargetType.Provoke;
		setting.CreateConfig = () => new ActionConfig()
		{
			AoeCount = 1,
		};
	}

	static partial void ModifySonicBoomPvE(ref ActionSetting setting)
	{
		setting.AttackTypeOverride = AttackType.Magic;
		setting.AspectOverride = Aspect.Wind;
	}

	static partial void ModifyWhistlePvE(ref ActionSetting setting)
	{
		setting.StatusProvide = [StatusID.Boost_1716, StatusID.Harmonized];
		setting.IsFriendly = true;
	}

	static partial void ModifyWhiteKnightsTourPvE(ref ActionSetting setting)
	{
		setting.AttackTypeOverride = AttackType.Magic;
		setting.AspectOverride = Aspect.Unaspected;
		setting.IsSlowSpell = true;
		setting.TargetStatusProvide = [StatusID.Slow];
		// Effect text: "Potency is increased to 400 when enemies are bound. The Bind effect is also removed." (A507)
		setting.TargetStatusNeed = [StatusID.Bind];
		setting.CreateConfig = () => new ActionConfig()
		{
			AoeCount = 1,
		};
	}

	static partial void ModifyBlackKnightsTourPvE(ref ActionSetting setting)
	{
		setting.AttackTypeOverride = AttackType.Magic;
		setting.AspectOverride = Aspect.Unaspected;
		// Effect text: "Additional Effect: Bind" (A507); it was read as Blind.
		setting.IsBindSpell = true;
		setting.TargetStatusProvide = [StatusID.Bind];
		setting.TargetStatusNeed = [StatusID.Slow];
		setting.CreateConfig = () => new ActionConfig()
		{
			AoeCount = 1,
		};
	}

	static partial void ModifyLevel5DeathPvE(ref ActionSetting setting)
	{
		setting.AttackTypeOverride = AttackType.Magic;
		setting.AspectOverride = Aspect.Unaspected;
		setting.IsFriendly = false;
		setting.IsFlatDamageDeath = true;
		setting.CreateConfig = () => new ActionConfig()
		{
			AoeCount = 1,
		};
	}

	static partial void ModifyLauncherPvE(ref ActionSetting setting)
	{
		setting.AttackTypeOverride = AttackType.Magic;
		setting.AspectOverride = Aspect.Unaspected;
		setting.IsFriendly = false;
		setting.IsFlatDamageDeath = true;
		setting.CreateConfig = () => new ActionConfig()
		{
			AoeCount = 1,
		};
	}

	static partial void ModifyPerpetualRayPvE(ref ActionSetting setting)
	{
		setting.AttackTypeOverride = AttackType.Magic;
		setting.AspectOverride = Aspect.Unaspected;
		setting.IsStunSpell = true;
		setting.TargetStatusProvide = [StatusID.Stun];
	}

	static partial void ModifyCactguardPvE(ref ActionSetting setting)
	{
		setting.TargetStatusProvide = [StatusID.Cactguard];
		setting.TargetType = TargetType.BeAttacked;
	}

	static partial void ModifyRevengeBlastPvE(ref ActionSetting setting)
	{
		setting.AttackTypeOverride = AttackType.Physical;
		setting.AspectOverride = Aspect.Blunt;
		// Its raised potency needs HP below the share its text states; the old "> 0.2" never met the rotation's "<= 20" (A941).
		setting.ActionCheck = static () => HealthBelowStated(ActionID.RevengeBlastPvE);
	}

	static partial void ModifyAngelWhisperPvE(ref ActionSetting setting)
	{
		setting.TargetType = TargetType.Death;
	}

	static partial void ModifyExuviationPvE(ref ActionSetting setting)
	{
		setting.CreateConfig = () => new ActionConfig()
		{
			AoeCount = 1,
		};
	}

	static partial void ModifyRefluxPvE(ref ActionSetting setting)
	{
		setting.AttackTypeOverride = AttackType.Magic;
		setting.AspectOverride = Aspect.Lightning;
		setting.IsHeavySpell = true;
		setting.TargetStatusProvide = [StatusID.Heavy];
	}

	static partial void ModifyDevourPvE(ref ActionSetting setting)
	{
		setting.AttackTypeOverride = AttackType.Magic;
		setting.AspectOverride = Aspect.Unaspected;
		setting.StatusProvide = [StatusID.HpBoost_2120];
	}

	static partial void ModifyCondensedLibraPvE(ref ActionSetting setting)
	{
		setting.AttackTypeOverride = AttackType.Magic;
		setting.AspectOverride = Aspect.Unaspected;
		setting.TargetStatusProvide = [StatusID.PhysicalAttenuation, StatusID.AstralAttenuation, StatusID.UmbralAttenuation];
	}

	static partial void ModifyAethericMimicryPvE(ref ActionSetting setting)
	{
		setting.IsFriendly = true;
		setting.TargetType = TargetType.MimicryTarget;
		setting.StatusProvide =
			[StatusID.AethericMimicryDps, StatusID.AethericMimicryHealer, StatusID.AethericMimicryTank];
	}

	static partial void ModifySurpanakhaPvE(ref ActionSetting setting)
	{
		setting.AttackTypeOverride = AttackType.Magic;
		setting.AspectOverride = Aspect.Earth;
		setting.IsFriendly = false;
		setting.CreateConfig = () => new ActionConfig()
		{
			AoeCount = 1,
		};
	}

	static partial void ModifyQuasarPvE(ref ActionSetting setting)
	{
		setting.AttackTypeOverride = AttackType.Magic;
		setting.AspectOverride = Aspect.Unaspected;
		setting.IsFriendly = false;
		setting.CreateConfig = () => new ActionConfig()
		{
			AoeCount = 1,
		};
	}

	static partial void ModifyJKickPvE(ref ActionSetting setting)
	{
		// A leap onto the target like Flying Frenzy (effect text), up to 25 yalms (concept 03, A519).
		setting.SpecialType = SpecialActionType.HostileMovingAttack;
		setting.CanTarget = static t => GapCloserAllowed(t, pressed: ActionID.JKickPvE);
		setting.AttackTypeOverride = AttackType.Physical;
		setting.AspectOverride = Aspect.Blunt;
		setting.ActionCheck = () => !StatusHelper.PlayerHasStatus(false, StatusID.Bind);
		setting.CreateConfig = () => new ActionConfig()
		{
			AoeCount = 1,
		};
	}

	static partial void ModifyTripleTridentPvE(ref ActionSetting setting)
	{
		setting.AttackTypeOverride = AttackType.Physical;
		setting.AspectOverride = Aspect.Piercing;
	}

	static partial void ModifyTinglePvE(ref ActionSetting setting)
	{
		setting.AttackTypeOverride = AttackType.Magic;
		setting.AspectOverride = Aspect.Lightning;
		setting.StatusProvide = [StatusID.Tingling];
		setting.CreateConfig = () => new ActionConfig()
		{
			AoeCount = 1,
		};
	}

	static partial void ModifyTatamigaeshiPvE(ref ActionSetting setting)
	{
		setting.AttackTypeOverride = AttackType.Magic;
		setting.AspectOverride = Aspect.Unaspected;
		// Effect text: "Additional Effect: Stun, Duration: 3s" (A507); the setting named Tingle's own status.
		setting.IsStunSpell = true;
		setting.TargetStatusProvide = [StatusID.Stun];
		setting.CreateConfig = () => new ActionConfig()
		{
			AoeCount = 1,
		};
	}

	static partial void ModifyColdFogPvE(ref ActionSetting setting)
	{
		setting.StatusProvide = [StatusID.ColdFog];
		setting.TargetType = TargetType.Self;
		setting.IsFriendly = true;
	}

	static partial void ModifyWhiteDeathPvE(ref ActionSetting setting)
	{
		setting.AttackTypeOverride = AttackType.Magic;
		setting.AspectOverride = Aspect.Ice;
		setting.StatusNeed = [StatusID.TouchOfFrost];
		setting.RequiredBluSlotActionId = 23267; // ColdFogPvE
		setting.TargetStatusProvide = [StatusID.DeepFreeze_1731];
	}

	static partial void ModifyStotramPvE(ref ActionSetting setting)
	{
		setting.AttackTypeOverride = AttackType.Magic;
		setting.AspectOverride = Aspect.Unaspected;
		setting.IsFriendly = false;
		setting.ActionCheck = () => !IsHealer;
		setting.CreateConfig = () => new ActionConfig()
		{
			AoeCount = 3,
		};
	}

	static partial void ModifyStotramPvE_23416(ref ActionSetting setting)
	{
		setting.IsFriendly = true;
		setting.ActionCheck = () => IsHealer;
		setting.CreateConfig = () => new ActionConfig()
		{
			AoeCount = 1,
		};
	}

	static partial void ModifySaintlyBeamPvE(ref ActionSetting setting)
	{
		setting.AttackTypeOverride = AttackType.Magic;
		setting.AspectOverride = Aspect.Unaspected;
		setting.CreateConfig = () => new ActionConfig()
		{
			AoeCount = 1,
		};
	}

	static partial void ModifyFeculentFloodPvE(ref ActionSetting setting)
	{
		setting.AttackTypeOverride = AttackType.Magic;
		setting.AspectOverride = Aspect.Earth;
		setting.CreateConfig = () => new ActionConfig()
		{
			AoeCount = 1,
		};
	}

	static partial void ModifyAngelsSnackPvE(ref ActionSetting setting)
	{
		setting.StatusProvide = [StatusID.AngelsSnack];
		setting.CreateConfig = () => new ActionConfig()
		{
			AoeCount = 1,
		};
	}

	static partial void ModifyChelonianGatePvE(ref ActionSetting setting)
	{
		setting.IsFriendly = true;
		setting.TargetType = TargetType.Self;
		setting.StatusProvide = [StatusID.ChelonianGate];
		setting.CreateConfig = () => new ActionConfig()
		{
			AoeCount = 1,
		};
	}

	static partial void ModifyDivineCataractPvE(ref ActionSetting setting)
	{
		setting.AttackTypeOverride = AttackType.Magic;
		setting.AspectOverride = Aspect.Water;
		setting.StatusNeed = [StatusID.AuspiciousTrance];
		setting.RequiredBluSlotActionId = 23273; // ChelonianGatePvE
		setting.IsFriendly = false;
		setting.CreateConfig = () => new ActionConfig()
		{
			AoeCount = 1,
		};
	}

	static partial void ModifyTheRoseOfDestructionPvE(ref ActionSetting setting)
	{
		setting.AttackTypeOverride = AttackType.Magic;
		setting.AspectOverride = Aspect.Unaspected;
		setting.CreateConfig = () => new ActionConfig()
		{
			AoeCount = 1,
		};
	}

	static partial void ModifyBasicInstinctPvE(ref ActionSetting setting)
	{
		setting.IsFriendly = true;
		setting.StatusProvide = [StatusID.BasicInstinct];
		setting.ActionCheck = () => IsInDuty && AliveOtherPartyMemberCount == 0 && DataCenter.Territory?.ContentType != TerritoryContentType.TheMaskedCarnivale;
	}

	static partial void ModifyUltravibrationPvE(ref ActionSetting setting)
	{
		setting.AttackTypeOverride = AttackType.Magic;
		setting.AspectOverride = Aspect.Unaspected;
		setting.TargetStatusNeed = [StatusID.DeepFreeze_1731, StatusID.Petrification];
		setting.IsFriendly = false;
		setting.IsFlatDamageDeath = true;
		setting.CreateConfig = () => new ActionConfig()
		{
			AoeCount = 1,
		};
	}

	static partial void ModifyBlazePvE(ref ActionSetting setting)
	{
		setting.AttackTypeOverride = AttackType.Magic;
		setting.AspectOverride = Aspect.Ice;
		setting.CreateConfig = () => new ActionConfig()
		{
			AoeCount = 1,
		};
	}

	static partial void ModifyMustardBombPvE(ref ActionSetting setting)
	{
		setting.AttackTypeOverride = AttackType.Magic;
		setting.AspectOverride = Aspect.Fire;
		setting.CreateConfig = () => new ActionConfig()
		{
			AoeCount = 1,
		};
	}

	static partial void ModifyDragonForcePvE(ref ActionSetting setting)
	{
		setting.StatusProvide = [StatusID.DragonForce];
		setting.TargetType = TargetType.Self;
		setting.IsFriendly = true;
	}

	static partial void ModifyAetherialSparkPvE(ref ActionSetting setting)
	{
		setting.AttackTypeOverride = AttackType.Magic;
		setting.AspectOverride = Aspect.Unaspected;
		setting.TargetStatusProvide = [StatusID.Bleeding_1714];
		setting.CreateConfig = () => new ActionConfig()
		{
			AoeCount = 1,
		};
	}

	static partial void ModifyHydroPullPvE(ref ActionSetting setting)
	{
		setting.AttackTypeOverride = AttackType.Magic;
		setting.AspectOverride = Aspect.Water;
		setting.IsFriendly = false;
		setting.CreateConfig = () => new ActionConfig()
		{
			AoeCount = 1,
		};
	}

	static partial void ModifyMaledictionOfWaterPvE(ref ActionSetting setting)
	{
		setting.AttackTypeOverride = AttackType.Magic;
		setting.AspectOverride = Aspect.Water;
		setting.IsFriendly = false;
		setting.ActionCheck = () => InCombat;
		setting.CreateConfig = () => new ActionConfig()
		{
			AoeCount = 1,
		};
	}

	static partial void ModifyChocoMeteorPvE(ref ActionSetting setting)
	{
		setting.AttackTypeOverride = AttackType.Magic;
		setting.AspectOverride = Aspect.Unaspected;
		setting.CreateConfig = () => new ActionConfig()
		{
			AoeCount = 1,
		};
	}

	static partial void ModifyMatraMagicPvE(ref ActionSetting setting)
	{
		setting.AttackTypeOverride = AttackType.Magic;
		setting.AspectOverride = Aspect.Unaspected;
	}

	static partial void ModifyPeripheralSynthesisPvE(ref ActionSetting setting)
	{
		setting.AttackTypeOverride = AttackType.Physical;
		setting.AspectOverride = Aspect.Blunt;
		// StatusProvide and StatusNeed both held Lightheaded_2501 here, and both are read against
		// the player, who never carries it - it is the debuff this spell puts on its target. The
		// StatusNeed half therefore blocked the action outright: IsStatusNeeded reports true
		// whenever the status is absent, so PeripheralSynthesisPvE.CanUse could not succeed without
		// skipStatusNeed. BLU_Reborn passed a different skip flag at each of its two call sites,
		// and the one in SpendCooldowns picked skipStatusProvideCheck - that line could never fire.
		//
		// Neither belongs on the target side either. Lightheaded raises this spell's potency from
		// 220 to 400 while it is up, so a lockout would suppress the action exactly when it is
		// strongest, and a requirement would prevent the first cast that applies it.

		setting.CreateConfig = () => new ActionConfig()
		{
			AoeCount = 1,
		};
	}

	static partial void ModifyBothEndsPvE(ref ActionSetting setting)
	{
		setting.AttackTypeOverride = AttackType.Physical;
		setting.AspectOverride = Aspect.Blunt;
		setting.IsFriendly = false;
		setting.CreateConfig = () => new ActionConfig()
		{
			AoeCount = 1,
		};
	}

	static partial void ModifyPhantomFlurryPvE(ref ActionSetting setting)
	{
		setting.AttackTypeOverride = AttackType.Physical;
		setting.AspectOverride = Aspect.Blunt;
		setting.IsFriendly = false;
		setting.ActionCheck = () => !IsMoving;
		setting.StatusProvide = [StatusID.PhantomFlurry];
		setting.CreateConfig = () => new ActionConfig()
		{
			AoeCount = 1,
		};
	}

	static partial void ModifyPhantomFlurryPvE_23289(ref ActionSetting setting)
	{
		setting.AttackTypeOverride = AttackType.Physical;
		setting.AspectOverride = Aspect.Blunt;
		setting.IsFriendly = false;
		setting.ActionCheck = () => !IsMoving;
		setting.StatusNeed = [StatusID.PhantomFlurry];
		setting.CreateConfig = () => new ActionConfig()
		{
			AoeCount = 1,
		};
	}

	static partial void ModifyNightbloomPvE(ref ActionSetting setting)
	{
		setting.AttackTypeOverride = AttackType.Magic;
		setting.AspectOverride = Aspect.Unaspected;
		setting.IsFriendly = false;
		setting.TargetStatusProvide = [StatusID.Bleeding_1714];
		setting.CreateConfig = () => new ActionConfig()
		{
			AoeCount = 1,
		};
	}

	static partial void ModifyGoblinPunchPvE(ref ActionSetting setting)
	{
		setting.AttackTypeOverride = AttackType.Physical;
		setting.AspectOverride = Aspect.Blunt;
		setting.StatusNeed = [StatusID.MightyGuard];
	}

	static partial void ModifyRightRoundPvE(ref ActionSetting setting)
	{
		//Need data
		setting.AttackTypeOverride = AttackType.Physical;
		setting.AspectOverride = Aspect.Blunt;
		setting.ActionCheck = () => InCombat;
		setting.IsFriendly = false;
		setting.CreateConfig = () => new ActionConfig()
		{
			AoeCount = 1,
		};
	}

	static partial void ModifySchiltronPvE(ref ActionSetting setting)
	{
		setting.AttackTypeOverride = AttackType.Magic;
		setting.AspectOverride = Aspect.Unaspected;
		setting.StatusProvide = [StatusID.IceSpikes_1720, StatusID.VeilOfTheWhorl_1724, StatusID.Schiltron];
		setting.IsFriendly = true;
		setting.TargetType = TargetType.Self;
	}

	static partial void ModifyRehydrationPvE(ref ActionSetting setting)
	{
		setting.IsFriendly = true;
		setting.TargetType = TargetType.Self;
	}

	static partial void ModifyBreathOfMagicPvE(ref ActionSetting setting)
	{
		setting.AttackTypeOverride = AttackType.Magic;
		setting.AspectOverride = Aspect.Unaspected;
		setting.TargetStatusProvide = [StatusID.BreathOfMagic];
		setting.IsFriendly = false;
		setting.CreateConfig = () => new ActionConfig()
		{
			AoeCount = 1,
		};
	}

	static partial void ModifyWildRagePvE(ref ActionSetting setting)
	{
		setting.AttackTypeOverride = AttackType.Physical;
		setting.AspectOverride = Aspect.Blunt;
		// The cost its text states, against HP without shields: a shield does not pay it (A941).
		setting.ActionCheck = static () => HealthAboveStatedCost(ActionID.WildRagePvE);
		setting.IsFriendly = false;
		setting.CreateConfig = () => new ActionConfig()
		{
			AoeCount = 1,
		};
	}

	static partial void ModifyPeatPeltPvE(ref ActionSetting setting)
	{
		setting.AttackTypeOverride = AttackType.Magic;
		setting.AspectOverride = Aspect.Earth;
		setting.TargetStatusProvide = [StatusID.Begrimed];
		setting.IsFriendly = false;
		setting.CreateConfig = () => new ActionConfig()
		{
			AoeCount = 1,
		};
	}

	static partial void ModifyDeepCleanPvE(ref ActionSetting setting)
	{
		setting.AttackTypeOverride = AttackType.Physical;
		setting.AspectOverride = Aspect.Blunt;
		setting.TargetStatusNeed = [StatusID.Begrimed];
		// The ceiling the Status sheet gives instead of a fixed 6 (A942).
		setting.ActionCheck = static () => StatusHelper.PlayerStatusStack(true, StatusID.Spickandspan) < SpickAndSpanMaxStacks;
		setting.IsFriendly = false;
		setting.CreateConfig = () => new ActionConfig()
		{
			AoeCount = 1,
		};
	}

	static partial void ModifyRubyDynamicsPvE(ref ActionSetting setting)
	{
		//Need data
		setting.AttackTypeOverride = AttackType.Physical;
		setting.AspectOverride = Aspect.Slashing;
		setting.IsFriendly = false;
		setting.CreateConfig = () => new ActionConfig()
		{
			AoeCount = 1,
		};
	}

	static partial void ModifyDivinationRunePvE(ref ActionSetting setting)
	{
		setting.AttackTypeOverride = AttackType.Magic;
		setting.AspectOverride = Aspect.Unaspected;
		setting.CreateConfig = () => new ActionConfig()
		{
			AoeCount = 3,
		};
		setting.IsFriendly = false;
	}

	static partial void ModifyDimensionalShiftPvE(ref ActionSetting setting)
	{
		setting.AttackTypeOverride = AttackType.Magic;
		setting.AspectOverride = Aspect.Unaspected;
		setting.IsFriendly = false;
		// "Has no effect on enemies whose level is higher than your own" - the fixed-or-lethal class (A507).
		setting.IsFlatDamageDeath = true;
		setting.CreateConfig = () => new ActionConfig()
		{
			AoeCount = 1,
		};
	}

	static partial void ModifyConvictionMarcatoPvE(ref ActionSetting setting)
	{
		//Need data
		setting.AttackTypeOverride = AttackType.Magic;
		setting.AspectOverride = Aspect.Unaspected;
		setting.IsFriendly = false;
		setting.CreateConfig = () => new ActionConfig()
		{
			AoeCount = 1,
		};
	}

	static partial void ModifyForceFieldPvE(ref ActionSetting setting)
	{
		//Need data
		setting.AttackTypeOverride = AttackType.Magic;
		setting.AspectOverride = Aspect.Unaspected;
		setting.IsFriendly = true;
		setting.TargetType = TargetType.Self;
	}

	static partial void ModifyWingedReprobationPvE(ref ActionSetting setting)
	{
		setting.AttackTypeOverride = AttackType.Physical;
		setting.AspectOverride = Aspect.Piercing;
		setting.StatusProvide = [StatusID.WingedReprobation, StatusID.WingedRedemption];
		setting.CreateConfig = () => new ActionConfig()
		{
			AoeCount = 1,
		};
	}

	static partial void ModifyLaserEyePvE(ref ActionSetting setting)
	{
		//Need data
		setting.AttackTypeOverride = AttackType.Magic;
		setting.AspectOverride = Aspect.Unaspected;
		setting.IsFriendly = false;
		setting.CreateConfig = () => new ActionConfig()
		{
			AoeCount = 1,
		};
	}

	static partial void ModifyCandyCanePvE(ref ActionSetting setting)
	{
		setting.AttackTypeOverride = AttackType.Magic;
		setting.AspectOverride = Aspect.Unaspected;
		setting.TargetStatusProvide = [StatusID.CandyCane];
		setting.CreateConfig = () => new ActionConfig()
		{
			AoeCount = 1,
		};
	}

	static partial void ModifyMortalFlamePvE(ref ActionSetting setting)
	{
		setting.AttackTypeOverride = AttackType.Magic;
		setting.AspectOverride = Aspect.Fire;
		// The status the spell lays (sheet: "Flames will continue to burn until death", permanent); 2136 of the same name
		// is a duty mechanic (concept 01, "Ewige Flammen", A940).
		setting.TargetStatusProvide = [StatusID.MortalFlame_3643];
		setting.IsFriendly = false;
		setting.CreateConfig = () => new ActionConfig()
		{
			AoeCount = 1,
		};
	}

	static partial void ModifySeaShantyPvE(ref ActionSetting setting)
	{
		//Need data
		setting.AttackTypeOverride = AttackType.Magic;
		setting.AspectOverride = Aspect.Water;
		setting.IsFriendly = false;
		setting.CreateConfig = () => new ActionConfig()
		{
			AoeCount = 1,
		};
	}

	static partial void ModifyApokalypsisPvE(ref ActionSetting setting)
	{
		setting.AttackTypeOverride = AttackType.Magic;
		setting.AspectOverride = Aspect.Unaspected;
		setting.IsFriendly = false;
		setting.ActionCheck = () => !IsMoving;
		setting.StatusProvide = [StatusID.Apokalypsis];
		setting.CreateConfig = () => new ActionConfig()
		{
			AoeCount = 1,
		};
	}

	static partial void ModifyBeingMortalPvE(ref ActionSetting setting)
	{
		setting.AttackTypeOverride = AttackType.Magic;
		setting.AspectOverride = Aspect.Unaspected;
		setting.IsFriendly = false;
		setting.CreateConfig = () => new ActionConfig()
		{
			AoeCount = 1,
		};
	}

	/// <summary>
	///
	/// </summary>
	public override void DisplayBaseStatus()
	{
		ImGui.TextWrapped($"Aetheric Mimicry Role: {BlueId}");
	}
}
