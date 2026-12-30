using Dalamud.Interface.Colors;

namespace RotationSolver.Rotations.Melee.Ninja;

public partial class NinjaRotation
{
	/// <inheritdoc/>
	public override MedicineType MedicineType => MedicineType.Dexterity;

	#region Job Gauge
	/// <summary>
	/// Gets the amount of Ninki available.
	/// </summary>
	public static byte Ninki => JobGauge.Ninki;

	/// <summary>
	/// Gets the current charges for Kazematoi.
	/// </summary>
	public static byte Kazematoi => JobGauge.Kazematoi;

	/// <summary>
	/// Is enough level for Jin
	/// </summary>
	public static bool HasJin => IncreaseAttackSpeedTrait.EnoughLevel;

	/// <summary>
	/// Do you need to prep or currently use shadowwalker
	/// </summary>
	public bool ShadowWalkerNeeded => ((TrickAttackPvE.EnoughLevel && TrickAttackPvE.Cooldown.WillHaveOneCharge(18)) || KunaisBanePvE.EnoughLevel && KunaisBanePvE.Cooldown.WillHaveOneCharge(18)) && SuitonPvE.EnoughLevel;

	/// <summary>
	/// Determines if Trick Attack is in its effective period.
	/// </summary>
	public bool InTrickAttack => (KunaisBanePvE.Cooldown.IsCoolingDown || TrickAttackPvE.Cooldown.IsCoolingDown) && (!KunaisBanePvE.Cooldown.ElapsedAfter(17) || !TrickAttackPvE.Cooldown.ElapsedAfter(17));

	/// <summary>
	/// Determines if Mug is in its effective period.
	/// </summary>
	public bool InMug => MugPvE.Cooldown.IsCoolingDown && !MugPvE.Cooldown.ElapsedAfter(19);

	/// <summary>
	/// Checks if no ninjutsu action is currently selected or if the Rabbit Medium has been invoked.
	/// </summary>
	public static bool NoNinjutsu => !IsExecutingMudra || RabbitMediumPvEActive;

	/// <summary>
	/// Holds the remaining amount of Delirium stacks
	/// </summary>
	public static byte RaijuStacks
	{
		get
		{
			var stacks = StatusHelper.PlayerStatusStack(true, StatusID.RaijuReady);
			return stacks == byte.MaxValue ? (byte)3 : stacks;
		}
	}
	#endregion

	#region PvE Actions Unassignable

	/// <summary>
	/// 
	/// </summary>
	public static bool RabbitMediumPvEActive => Service.GetAdjustedActionId(ActionID.NinjutsuPvE) == ActionID.RabbitMediumPvE;

	/// <summary>
	/// 
	/// </summary>
	public static bool FumaShurikenPvEReady => Service.GetAdjustedActionId(ActionID.NinjutsuPvE) == ActionID.FumaShurikenPvE;

	/// <summary>
	/// 
	/// </summary>
	public static bool KatonPvEReady => Service.GetAdjustedActionId(ActionID.NinjutsuPvE) == ActionID.KatonPvE;

	/// <summary>
	/// 
	/// </summary>
	public static bool RaitonPvEReady => Service.GetAdjustedActionId(ActionID.NinjutsuPvE) == ActionID.RaitonPvE;

	/// <summary>
	/// 
	/// </summary>
	public static bool HyotonPvEReady => Service.GetAdjustedActionId(ActionID.NinjutsuPvE) == ActionID.HyotonPvE;

	/// <summary>
	/// 
	/// </summary>
	public static bool HutonPvEReady => Service.GetAdjustedActionId(ActionID.NinjutsuPvE) == ActionID.HutonPvE;

	/// <summary>
	/// 
	/// </summary>
	public static bool DotonPvEReady => Service.GetAdjustedActionId(ActionID.NinjutsuPvE) == ActionID.DotonPvE;

	/// <summary>
	/// 
	/// </summary>
	public static bool SuitonPvEReady => Service.GetAdjustedActionId(ActionID.NinjutsuPvE) == ActionID.SuitonPvE;

	/// <summary>
	/// 
	/// </summary>
	public static bool GokaMekkyakuPvEReady => Service.GetAdjustedActionId(ActionID.NinjutsuPvE) == ActionID.GokaMekkyakuPvE;

	/// <summary>
	/// 
	/// </summary>
	public static bool HyoshoRanryuPvEReady => Service.GetAdjustedActionId(ActionID.NinjutsuPvE) == ActionID.HyoshoRanryuPvE;

	/// <summary>
	/// 
	/// </summary>
	public static bool DeathfrogMediumPvEReady => Service.GetAdjustedActionId(ActionID.HellfrogMediumPvE) == ActionID.DeathfrogMediumPvE;

	/// <summary>
	/// 
	/// </summary>
	public static bool ZeshoMeppoPvEReady => Service.GetAdjustedActionId(ActionID.BhavacakraPvE) == ActionID.ZeshoMeppoPvE;

	/// <summary>
	/// 
	/// </summary>
	public static bool TenriJindoPvEReady => Service.GetAdjustedActionId(ActionID.TenChiJinPvE) == ActionID.TenriJindoPvE && !HasTenChiJin;
	#endregion

	/// <summary>
	/// 
	/// </summary>
	public static bool HasKassatsu => StatusHelper.PlayerHasStatus(true, StatusID.Kassatsu);

	/// <summary>
	/// 
	/// </summary>
	public static bool HasRaijuReady => StatusHelper.PlayerHasStatus(true, StatusID.RaijuReady);

	/// <summary>
	/// 
	/// </summary>
	public static bool HasHidden => StatusHelper.PlayerHasStatus(true, StatusID.Hidden_1316);

	/// <summary>
	/// 
	/// </summary>
	public static bool IsExecutingMudra => StatusHelper.PlayerHasStatus(true, StatusID.Mudra) || StatusHelper.PlayerHasStatus(true, StatusID.TenChiJin);

	/// <summary>
	/// 
	/// </summary>
	public static bool HasDoton => StatusHelper.PlayerHasStatus(true, StatusID.Doton);

	/// <summary>
	/// 
	/// </summary>
	public static bool IsShadowWalking => StatusHelper.PlayerHasStatus(true, StatusID.ShadowWalker);

	/// <summary>
	/// 
	/// </summary>
	public static bool HasPhantomKamaitachi => StatusHelper.PlayerHasStatus(true, StatusID.PhantomKamaitachiReady);

	/// <summary>
	/// 
	/// </summary>
	public static bool HasTenChiJin => StatusHelper.PlayerHasStatus(true, StatusID.TenChiJin);

	/// <summary>
	/// 
	/// </summary>
	public static bool IsHidden => StatusHelper.PlayerHasStatus(true, StatusID.Hidden);

	#region Area or single target, by the tooltips' potencies
	private static readonly System.Text.RegularExpressions.Regex MeisuiBonus =
		new(@"Meisui Bonus: Potency is increased to (?<value>\d[\d,]*)", System.Text.RegularExpressions.RegexOptions.Compiled);

	/// <summary>
	/// Whether Hellfrog Medium (Deathfrog Medium under Higi) on <paramref name="targets"/> enemies deals more than
	/// Bhavacakra (Zesho Meppo) on one - raised under Meisui to the figure its tooltip names. Both cost the same 50
	/// Ninki. At level 100: from two enemies, unless Meisui raises the single hit (concept 01,
	/// "Flächenwahl nach Potenz", A345).
	/// </summary>
	/// <param name="targets">The enemies Hellfrog Medium would hit.</param>
	/// <returns>True when it deals more, or a figure cannot be read.</returns>
	protected bool HellfrogOutdamagesBhavacakra(int targets)
	{
		var area = HellfrogMediumPvE.AdjustedID;
		var single = BhavacakraPvE.AdjustedID;
		if (!ActionTooltip.TryPotencyOn(area, targets, out var areaTotal) || !ActionTooltip.TryPotencyOn(single, 1, out var singleTotal))
		{
			return true;
		}

		if (StatusHelper.PlayerHasStatus(true, StatusID.Meisui) && ActionTooltip.TryStated(single, MeisuiBonus, out var raised))
		{
			singleTotal = raised;
		}

		return areaTotal > singleTotal;
	}

	/// <summary>
	/// Whether Kassatsu's ninjutsu should be Goka Mekkyaku rather than Hyosho Ranryu: Goka on the enemies its own
	/// target selection reaches deals more than Hyosho on one (Kassatsu raises both alike). At level 100 from two enemies.
	/// Where the AoE setting is not full or a figure cannot be read, <paramref name="fallback"/> answers, the
	/// rotation's former test.
	/// </summary>
	/// <param name="fallback">The answer without the comparison.</param>
	/// <returns>True when Goka Mekkyaku deals more.</returns>
	protected bool GokaOutdamagesHyosho(bool fallback)
	{
		if (Service.Config.AoEType != Configuration.ConfigTypes.AoEType.Full)
		{
			return fallback;
		}

		var targets = GokaMekkyakuPvE.TargetInfo.FindTarget(true, true, true, default)?.AffectedTargets.Length ?? 0;
		if (targets < 1 || !ActionTooltip.TryPotencyOn(GokaMekkyakuPvE.ID, targets, out var goka)
			|| !ActionTooltip.TryPotencyOn(HyoshoRanryuPvE.ID, 1, out var hyosho))
		{
			return fallback;
		}

		return goka > hyosho;
	}

	/// <summary>
	/// Whether the enemies live through Doton's duration, its tooltip's "Duration": The Balance, Ninja Basic Guide,
	/// "Use on 2+ targets if targets remain in it for the full duration". Read against the time until the last hostile
	/// in combat falls (concept 03, "Das Ende der Gruppe", A591); true while that is unknown or the duration cannot be
	/// read, as before.
	/// </summary>
	protected bool DotonOutlived => !DataCenter.IsPackTimeToKillKnown
		|| !ActionTooltip.TryStatedDuration(DotonPvE.ID, out var duration)
		|| DataCenter.PackTimeToKill >= duration;
	#endregion

	#region Draw Debug
	/// <inheritdoc/>
	public override void DisplayBaseStatus()
	{
		ImGui.Text($"Ninki: {Ninki}");
		ImGui.Text($"Kazematoi: {Kazematoi}");
		ImGui.Text($"HasJin: {HasJin}");
		ImGui.Text($"InTrickAttack: {InTrickAttack}");
		ImGui.Text($"InMug: {InMug}");
		ImGui.Text($"NoNinjutsu: {NoNinjutsu}");
		ImGui.Text($"RaijuStacks: {RaijuStacks}");
		ImGui.Text($"ShadowWalkerNeeded: {ShadowWalkerNeeded}");
		ImGui.TextColored(ImGuiColors.DalamudViolet, "PvE Actions");
		ImGui.Text("FumaShurikenPvEReady: " + FumaShurikenPvEReady.ToString());
		ImGui.Text("KatonPvEReady: " + KatonPvEReady.ToString());
		ImGui.Text("RaitonPvEReady: " + RaitonPvEReady.ToString());
		ImGui.Text("HyotonPvEReady: " + HyotonPvEReady.ToString());
		ImGui.Text("HutonPvEReady: " + HutonPvEReady.ToString());
		ImGui.Text("DotonPvEReady: " + DotonPvEReady.ToString());
		ImGui.Text("SuitonPvEReady: " + SuitonPvEReady.ToString());
		ImGui.Text("GokaMekkyakuPvEReady: " + GokaMekkyakuPvEReady.ToString());
		ImGui.Text("HyoshoRanryuPvEReady: " + HyoshoRanryuPvEReady.ToString());
		ImGui.Text("DeathfrogMediumPvEReady: " + DeathfrogMediumPvEReady.ToString());
		ImGui.Text("ZeshoMeppoPvEReady: " + ZeshoMeppoPvEReady.ToString());
		ImGui.Text("TenriJindoPvEReady: " + TenriJindoPvEReady.ToString());
	}
	#endregion

	#region Mudra
	static partial void ModifyTenPvE(ref ActionSetting setting)
	{
		setting.ActionCheck = () => !RabbitMediumPvEActive && !IsLastAction(ActionID.TenPvE, ActionID.TenPvE_18805);
		setting.UnlockedByQuestID = 65748;
		setting.IsFriendly = true;
		setting.RaisesOwnDamage = true;
		setting.IsMudra = true;
		setting.CreateConfig = () => new ActionConfig()
		{
			ShouldCheckStatus = false,
			IsIntercepted = false,
		};
	}

	static partial void ModifyTenPvE_18805(ref ActionSetting setting)
	{
		setting.ActionCheck = () => !RabbitMediumPvEActive && !IsLastAction(ActionID.TenPvE, ActionID.TenPvE_18805);
		setting.UnlockedByQuestID = 65748;
		setting.IsFriendly = true;
		setting.IsMudra = true;
		setting.CreateConfig = () => new ActionConfig()
		{
			ShouldCheckStatus = false,
			IsIntercepted = false
		};
	}

	static partial void ModifyChiPvE(ref ActionSetting setting)
	{
		setting.ActionCheck = () => !RabbitMediumPvEActive && !IsLastAction(ActionID.ChiPvE, ActionID.ChiPvE_18806);
		setting.UnlockedByQuestID = 65750;
		setting.IsFriendly = true;
		setting.IsMudra = true;
		setting.CreateConfig = () => new ActionConfig()
		{
			ShouldCheckStatus = false,
			IsIntercepted = false
		};
	}

	static partial void ModifyChiPvE_18806(ref ActionSetting setting)
	{
		setting.ActionCheck = () => !RabbitMediumPvEActive && !IsLastAction(ActionID.ChiPvE, ActionID.ChiPvE_18806);
		setting.UnlockedByQuestID = 65750;
		setting.IsFriendly = true;
		setting.IsMudra = true;
		setting.CreateConfig = () => new ActionConfig()
		{
			ShouldCheckStatus = false,
			IsIntercepted = false
		};
	}

	static partial void ModifyJinPvE(ref ActionSetting setting)
	{
		setting.ActionCheck = () => !RabbitMediumPvEActive && !IsLastAction(ActionID.JinPvE, ActionID.JinPvE_18807);
		setting.UnlockedByQuestID = 65768;
		setting.IsFriendly = true;
		setting.IsMudra = true;
		setting.CreateConfig = () => new ActionConfig()
		{
			ShouldCheckStatus = false,
			IsIntercepted = false
		};
	}

	static partial void ModifyJinPvE_18807(ref ActionSetting setting)
	{
		setting.ActionCheck = () => !RabbitMediumPvEActive && !IsLastAction(ActionID.JinPvE, ActionID.JinPvE_18807);
		setting.UnlockedByQuestID = 65768;
		setting.IsFriendly = true;
		setting.IsMudra = true;
		setting.CreateConfig = () => new ActionConfig()
		{
			ShouldCheckStatus = false,
			IsIntercepted = false
		};
	}
	#endregion

	#region PvE Actions

	static partial void ModifyRabbitMediumPvE(ref ActionSetting setting)
	{
		setting.ActionCheck = () => RabbitMediumPvEActive;
		setting.IsFriendly = true;
	}

	static partial void ModifySpinningEdgePvE(ref ActionSetting setting)
	{

	}

	static partial void ModifyShadeShiftPvE(ref ActionSetting setting)
	{
		setting.StatusProvide = [StatusID.ShadeShift];
		setting.IsFriendly = true;
	}

	static partial void ModifyGustSlashPvE(ref ActionSetting setting)
	{
		setting.ComboIds = [ActionID.SpinningEdgePvE];
	}

	static partial void ModifyHidePvE(ref ActionSetting setting)
	{
		setting.StatusProvide = [StatusID.Hidden];
		setting.ActionCheck = () => !InCombat;
		setting.IsFriendly = true;
	}

	static partial void ModifyThrowingDaggerPvE(ref ActionSetting setting)
	{
		setting.UnlockedByQuestID = 65680;
		setting.SpecialType = SpecialActionType.MeleeRangedAttack;
	}

	static partial void ModifyMugPvE(ref ActionSetting setting)
	{
		setting.UnlockedByQuestID = 65681;
		setting.ActionCheck = () => IsLongerThan(10);
		setting.TargetStatusProvide = [StatusID.Mug];
		setting.StatusFromSelf = false;
		setting.CreateConfig = () => new ActionConfig()
		{
			TimeToKill = 10,
		};
		setting.IsFriendly = false;
	}

	static partial void ModifyTrickAttackPvE(ref ActionSetting setting)
	{
		setting.StatusNeed = [StatusID.ShadowWalker, StatusID.Hidden];
		setting.TargetStatusProvide = [StatusID.TrickAttack_3254];
		setting.StatusFromSelf = true;
		setting.CreateConfig = () => new ActionConfig()
		{
			TimeToKill = 10,
		};
	}

	static partial void ModifyNinjutsuPvE(ref ActionSetting setting)
	{

	}

	static partial void ModifyDeathBlossomPvE(ref ActionSetting setting)
	{
		setting.CreateConfig = () => new ActionConfig()
		{
			AoeCount = 3,
		};
	}

	static partial void ModifyAssassinatePvE(ref ActionSetting setting)
	{

	}

	static partial void ModifyShukuchiPvE(ref ActionSetting setting)
	{
		// "Move quickly to the specified location", cast on Move Forward (MoveForwardAbility): placed ahead by the area-move
		// logic, its way checked, a press of the player's own not intercepted. Untyped it went to the hostile area
		// placement, onto enemies (concept 03, A520).
		setting.TargetType = TargetType.Move;
		setting.SpecialType = SpecialActionType.GroundTargetMove;
		setting.UnlockedByQuestID = 65752;
	}

	static partial void ModifyKassatsuPvE(ref ActionSetting setting)
	{
		setting.StatusProvide = [StatusID.Kassatsu];
		setting.ActionCheck = () => !StatusHelper.PlayerHasStatus(true, StatusID.TenChiJin);
		setting.UnlockedByQuestID = 65770;
		setting.IsFriendly = true;
	}

	static partial void ModifyHakkeMujinsatsuPvE(ref ActionSetting setting)
	{
		setting.ComboIds = [ActionID.DeathBlossomPvE];
		setting.UnlockedByQuestID = 67220;
		setting.CreateConfig = () => new ActionConfig()
		{
			AoeCount = 3,
		};
	}

	static partial void ModifyArmorCrushPvE(ref ActionSetting setting)
	{
		setting.UnlockedByQuestID = 67221;
		setting.ComboIds = [ActionID.GustSlashPvE];
		setting.ActionCheck = () => Kazematoi <= 4;
	}

	static partial void ModifyDreamWithinADreamPvE(ref ActionSetting setting)
	{
		setting.UnlockedByQuestID = 67222;
		setting.ActionCheck = () => !HasTenChiJin;
	}

	static partial void ModifyHellfrogMediumPvE(ref ActionSetting setting)
	{
		setting.ActionCheck = () => Ninki >= 50 && !HasTenChiJin;
		setting.CreateConfig = () => new ActionConfig()
		{
			// Two: 250 (400) on each of two enemies out-damages Bhavacakra's 400 (Zesho Meppo's 700) at level 100;
			// HellfrogOutdamagesBhavacakra weighs the tooltips on top, Meisui included (A345).
			AoeCount = 2,
		};
	}

	static partial void ModifyDokumoriPvE(ref ActionSetting setting)
	{
		setting.ActionCheck = () => Ninki <= 60 && IsLongerThan(10) && !HasTenChiJin;
		setting.TargetStatusProvide = [StatusID.Dokumori];
		setting.StatusFromSelf = false;
		setting.CreateConfig = () => new ActionConfig()
		{
			TimeToKill = 10,
			AoeCount = 1,
		};
		setting.IsFriendly = false;
	}

	static partial void ModifyBhavacakraPvE(ref ActionSetting setting)
	{
		setting.ActionCheck = () => Ninki >= 50 && !HasTenChiJin;
	}

	static partial void ModifyTenChiJinPvE(ref ActionSetting setting)
	{
		setting.ActionCheck = () => !HasKassatsu;
		setting.StatusProvide = [StatusID.TenChiJin, StatusID.TenriJindoReady];
		setting.UnlockedByQuestID = 68488;
		setting.IsFriendly = true;
	}

	static partial void ModifyMeisuiPvE(ref ActionSetting setting)
	{
		setting.StatusNeed = [StatusID.ShadowWalker];
		setting.StatusProvide = [StatusID.Meisui];
		setting.ActionCheck = () => !HasKassatsu && InCombat && !HasTenChiJin;
		setting.IsFriendly = true;
	}

	static partial void ModifyBunshinPvE(ref ActionSetting setting)
	{
		setting.ActionCheck = () => Ninki >= 50 && !HasTenChiJin;
		setting.StatusProvide = [StatusID.Bunshin, StatusID.PhantomKamaitachiReady];
	}

	static partial void ModifyPhantomKamaitachiPvE(ref ActionSetting setting)
	{
		setting.ActionCheck = () => HasPhantomKamaitachi;
		setting.CreateConfig = () => new ActionConfig()
		{
			AoeCount = 1,
		};
	}

	static partial void ModifyHollowNozuchiPvE(ref ActionSetting setting)
	{
		setting.ActionCheck = () => HasDoton;
		setting.CreateConfig = () => new ActionConfig()
		{
			AoeCount = 1,
		};
	}

	static partial void ModifyForkedRaijuPvE(ref ActionSetting setting)
	{
		setting.ActionCheck = () => HasRaijuReady;
		// "Rushes target": the gap-closing form of Fleeting Raiju.
		setting.SpecialType = SpecialActionType.HostileMovingAttack;
	}

	static partial void ModifyFleetingRaijuPvE(ref ActionSetting setting)
	{
		setting.ActionCheck = () => HasRaijuReady;
	}

	static partial void ModifyKunaisBanePvE(ref ActionSetting setting)
	{
		setting.ActionCheck = () => (IsHidden || IsShadowWalking) && !HasTenChiJin;
		setting.TargetStatusProvide = [StatusID.KunaisBane];
		setting.CreateConfig = () => new ActionConfig()
		{
			AoeCount = 1,
			// Trick Attack's threshold: Kunai's Bane replaces it from level 92 with the same 60 s recast and the same 10 %
			// for 15 s, and went onto a pack about to fall without it (A606).
			TimeToKill = 10,
		};
	}

	static partial void ModifyDeathfrogMediumPvE(ref ActionSetting setting)
	{
		setting.ActionCheck = () => Ninki <= 50 && DeathfrogMediumPvEReady && !HasTenChiJin;
		setting.CreateConfig = () => new ActionConfig()
		{
			// Two: 250 (400) on each of two enemies out-damages Bhavacakra's 400 (Zesho Meppo's 700) at level 100;
			// HellfrogOutdamagesBhavacakra weighs the tooltips on top, Meisui included (A345).
			AoeCount = 2,
		};
	}

	static partial void ModifyZeshoMeppoPvE(ref ActionSetting setting)
	{
		setting.ActionCheck = () => Ninki <= 50 && ZeshoMeppoPvEReady && !HasTenChiJin;
	}

	static partial void ModifyTenriJindoPvE(ref ActionSetting setting)
	{
		setting.ActionCheck = () => TenriJindoPvEReady;
		setting.CreateConfig = () => new ActionConfig()
		{
			AoeCount = 1,
		};
	}

	/// <summary>
	///  
	/// </summary>
	public NinjaRotation()
	{
		FumaShurikenPvE.Setting.Ninjutsu = [TenPvE];
		KatonPvE.Setting.Ninjutsu = [ChiPvE, TenPvE_18805];
		RaitonPvE.Setting.Ninjutsu = [TenPvE, ChiPvE_18806];
		HyotonPvE.Setting.Ninjutsu = [ChiPvE, JinPvE_18807];
		HutonPvE.Setting.Ninjutsu = [ChiPvE, JinPvE_18807, TenPvE_18805];
		DotonPvE.Setting.Ninjutsu = [TenPvE, JinPvE_18807, ChiPvE_18806];
		SuitonPvE.Setting.Ninjutsu = [TenPvE, ChiPvE_18806, JinPvE_18807];
		GokaMekkyakuPvE.Setting.Ninjutsu = [ChiPvE_18806, TenPvE_18805];
		HyoshoRanryuPvE.Setting.Ninjutsu = [ChiPvE_18806, JinPvE_18807];
	}

	static partial void ModifyFumaShurikenPvE(ref ActionSetting setting)
	{
		setting.ActionCheck = () => FumaShurikenPvEReady;
		setting.MPOverride = () => 0;
		setting.UnlockedByQuestID = 65748; // Ten quest
		setting.CreateConfig = () => new ActionConfig()
		{
			AoeCount = 1,
		};
	}

	static partial void ModifyKatonPvE(ref ActionSetting setting)
	{
		setting.ActionCheck = () => KatonPvEReady;
		setting.UnlockedByQuestID = 65750; // Chi quest
		setting.CreateConfig = () => new ActionConfig()
		{
			AoeCount = 3,
		};
	}

	static partial void ModifyRaitonPvE(ref ActionSetting setting)
	{
		setting.ActionCheck = () => RaitonPvEReady;
		setting.UnlockedByQuestID = 65750;
	}

	static partial void ModifyHyotonPvE(ref ActionSetting setting)
	{
		setting.ActionCheck = () => HyotonPvEReady;
		setting.UnlockedByQuestID = 65768; // Jin quest
	}

	static partial void ModifyHutonPvE(ref ActionSetting setting)
	{
		setting.ActionCheck = () => HutonPvEReady && !IsShadowWalking;
		setting.UnlockedByQuestID = 65768;
		setting.CreateConfig = () => new ActionConfig()
		{
			AoeCount = 3,
		};
	}

	static partial void ModifyDotonPvE(ref ActionSetting setting)
	{
		setting.ActionCheck = () => DotonPvEReady;
		setting.StatusProvide = [StatusID.Doton];
		setting.UnlockedByQuestID = 65768;
		setting.TargetType = TargetType.Self;
		setting.CreateConfig = () => new ActionConfig()
		{
			AoeCount = 3,
		};
	}

	static partial void ModifySuitonPvE(ref ActionSetting setting)
	{
		setting.ActionCheck = () => SuitonPvEReady;
		setting.UnlockedByQuestID = 65768;
		setting.StatusProvide = [StatusID.ShadowWalker];
	}

	static partial void ModifyGokaMekkyakuPvE(ref ActionSetting setting)
	{
		setting.ActionCheck = () => HasKassatsu;
		setting.UnlockedByQuestID = 65770;
		setting.CreateConfig = () => new ActionConfig()
		{
			AoeCount = 1,
		};
	}

	static partial void ModifyHyoshoRanryuPvE(ref ActionSetting setting)
	{
		setting.ActionCheck = () => HasKassatsu;
		setting.UnlockedByQuestID = 65770;
	}
	#endregion

	#region PvP Actions
	static partial void ModifySpinningEdgePvP(ref ActionSetting setting)
	{
	}

	static partial void ModifyGustSlashPvP(ref ActionSetting setting)
	{
	}

	static partial void ModifyAeolianEdgePvP(ref ActionSetting setting)
	{
	}

	static partial void ModifyFumaShurikenPvP(ref ActionSetting setting)
	{
	}

	static partial void ModifyDokumoriPvP(ref ActionSetting setting)
	{
		setting.CreateConfig = () => new ActionConfig()
		{
			AoeCount = 1,
		};
	}

	static partial void ModifyThreeMudraPvP(ref ActionSetting setting)
	{
	}

	static partial void ModifyBunshinPvP(ref ActionSetting setting)
	{
	}

	static partial void ModifyZeshoMeppoPvP(ref ActionSetting setting)
	{
		setting.ActionCheck = () => Service.GetAdjustedActionId(ActionID.SpinningEdgePvP) == ActionID.ZeshoMeppoPvP;
		setting.MPOverride = () => 0;
	}

	static partial void ModifyAssassinatePvP(ref ActionSetting setting)
	{
		setting.ActionCheck = () => Service.GetAdjustedActionId(ActionID.SpinningEdgePvP) == ActionID.AssassinatePvP;
		setting.IgnoreGuard = true;
	}

	static partial void ModifyForkedRaijuPvP(ref ActionSetting setting)
	{
		setting.ActionCheck = () => Service.GetAdjustedActionId(ActionID.SpinningEdgePvP) == ActionID.ForkedRaijuPvP &&
									!StatusHelper.PlayerHasStatus(true, StatusID.SealedForkedRaiju);
		setting.MPOverride = () => 0;
		// "Rushes target" (effect text): a jump onto the target, held by the gap closer limit as in PvE (concept 25, "PvP: Bewegung", A756).
		setting.SpecialType = SpecialActionType.HostileMovingAttack;
		// Within the reach the player allows damaging gap closers, as Intervene in PvE (A358; concept 25, A756).
		setting.CanTarget = static t => GapCloserAllowed(t, pressed: ActionID.ForkedRaijuPvP);
	}

	static partial void ModifyFleetingRaijuPvP(ref ActionSetting setting)
	{
		setting.ActionCheck = () => Service.GetAdjustedActionId(ActionID.SpinningEdgePvP) == ActionID.FleetingRaijuPvP;
		setting.MPOverride = () => 0;
		// "Rushes target" (effect text): a jump onto the target, held by the gap closer limit as in PvE (concept 25, "PvP: Bewegung", A756).
		setting.SpecialType = SpecialActionType.HostileMovingAttack;
		// Within the reach the player allows damaging gap closers, as Intervene in PvE (A358; concept 25, A756).
		setting.CanTarget = static t => GapCloserAllowed(t, pressed: ActionID.FleetingRaijuPvP);
	}

	static partial void ModifyHyoshoRanryuPvP(ref ActionSetting setting)
	{
		setting.ActionCheck = () => Service.GetAdjustedActionId(ActionID.FumaShurikenPvP) == ActionID.HyoshoRanryuPvP &&
									!StatusHelper.PlayerHasStatus(true, StatusID.SealedHyoshoRanryu);
		setting.MPOverride = () => 0;
	}

	static partial void ModifyGokaMekkyakuPvP(ref ActionSetting setting)
	{
		setting.ActionCheck = () => Service.GetAdjustedActionId(ActionID.DokumoriPvP) == ActionID.GokaMekkyakuPvP &&
									!StatusHelper.PlayerHasStatus(true, StatusID.SealedGokaMekkyaku);
		setting.MPOverride = () => 0;
		setting.CreateConfig = () => new ActionConfig()
		{
			AoeCount = 1,
		};
	}

	static partial void ModifyMeisuiPvP(ref ActionSetting setting)
	{
		setting.ActionCheck = () => Service.GetAdjustedActionId(ActionID.ThreeMudraPvP) == ActionID.MeisuiPvP &&
									!StatusHelper.PlayerHasStatus(true, StatusID.SealedMeisui);
		setting.MPOverride = () => 0;
	}

	static partial void ModifyHutonPvP(ref ActionSetting setting)
	{
		setting.ActionCheck = () => Service.GetAdjustedActionId(ActionID.BunshinPvP) == ActionID.HutonPvP &&
									!StatusHelper.PlayerHasStatus(true, StatusID.SealedHuton);
		setting.MPOverride = () => 0;
		setting.IsFriendly = true;
	}

	static partial void ModifyHollowNozuchiPvP(ref ActionSetting setting)
	{
		//this isn't a real action
	}

	static partial void ModifyDotonPvP(ref ActionSetting setting)
	{
		setting.ActionCheck = () => Service.GetAdjustedActionId(ActionID.ShukuchiPvP) == ActionID.DotonPvP;
		setting.MPOverride = () => 0;
		setting.CreateConfig = () => new ActionConfig()
		{
			AoeCount = 1,
		};
	}

	static partial void ModifyShukuchiPvP(ref ActionSetting setting)
	{
		// "Move quickly to the specified location" (effect text), as Shukuchi in PvE (concept 03, A520; concept 25, A756).
		setting.TargetType = TargetType.Move;
		setting.SpecialType = SpecialActionType.GroundTargetMove;
	}
	#endregion

	/// <inheritdoc/>
	[RotationDesc(ActionID.ShukuchiPvE)]
	protected sealed override bool MoveForwardAbility(IAction nextGCD, out IAction? act)
	{
		return ShukuchiPvE.CanUse(out act) || base.MoveForwardAbility(nextGCD, out act);
	}

	/// <inheritdoc/>
	[RotationDesc(ActionID.FeintPvE)]
	protected sealed override bool DefenseAreaAbility(IAction nextGCD, out IAction? act)
	{
		if (ShouldSustainMitigationDebuff(StatusID.Feint)
			&& !StatusHelper.PlayerHasStatus(true, StatusID.Mudra)
			&& FeintPvE.CanUse(out act, skipStatusProvideCheck: true))
		{
			return true;
		}

		return (FeintPvE.CanUse(out act) && !StatusHelper.PlayerHasStatus(true, StatusID.Mudra)) || base.DefenseAreaAbility(nextGCD, out act);
	}

	/// <inheritdoc/>
	[RotationDesc(ActionID.ShadeShiftPvE, ActionID.FeintPvE)]
	protected override bool DefenseSingleAbility(IAction nextGCD, out IAction? act)
	{
		if (ShadeShiftPvE.CanUse(out act))
		{
			return true;
		}

		if (ShouldSustainMitigationDebuff(StatusID.Feint)
			&& !StatusHelper.PlayerHasStatus(true, StatusID.Mudra)
			&& FeintPvE.CanUse(out act, skipStatusProvideCheck: true))
		{
			return true;
		}

		if (!StatusHelper.PlayerHasStatus(true, StatusID.Mudra) && FeintPvE.CanUse(out act))
		{
			return true;
		}

		return base.DefenseSingleAbility(nextGCD, out act);
	}

	public override bool IsBursting()
	{
		if (InTrickAttack)
		{
			return true;
		}
		return false;
	}
}