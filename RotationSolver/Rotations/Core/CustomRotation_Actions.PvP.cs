using FFXIVClientStructs.FFXIV.Client.Game;

namespace RotationSolver.Rotations;

public partial class CustomRotation
{
	/// <summary>
	/// Swift lifts no crowd control, it keeps the next one off for 4 s: it goes while an enemy has the player as his target
	/// and nothing else keeps crowd control off him; the player's own press goes at once (concept 25, "PvP: Jobs", A1495).
	/// </summary>
	private static bool SwiftHelps()
	{
		return DataCenter.CommandNextAction?.ID == (uint)ActionID.SwiftPvP
			|| (Player is { } player && player.EnemiesOn() > 0 && !player.IsCrowdControlImmune());
	}

	/// <summary>
	/// Whether the barrier of Holy Sheltron pays: an enemy has the player as his target and spends it, or one stands where it
	/// bursts when nobody does (concept 25, "PvP: Jobs", A1495).
	/// </summary>
	private protected static bool HolySheltronPays()
	{
		// The burst has a row of its own in the Action sheet.
		const uint burst = 29068;
		return Player is { } player && (player.EnemiesOn() > 0 || NumberOfHostilesInRangeOf(EffectRangeOf(burst)) > 0);
	}

	/// <summary>
	/// Rampart takes half of what lands within its duration and is back after four of them: it goes when the measured course
	/// of the player's HP brings him within that time where the protecting Limit Breaks go too, or he stands in the critical
	/// class; on the player's command at once (concept 25, "PvP: Wechselwirkungen und Synergien", A1498).
	/// </summary>
	private static bool RampartPvPPays()
	{
		return DataCenter.CommandStatus.HasFlag(AutoStatus.DefenseSingle)
			|| DataCenter.CommandNextAction?.ID == (uint)ActionID.RampartPvP
			|| FallsWithin(ActionID.RampartPvP);
	}

	private static readonly System.Text.RegularExpressions.Regex Absorbs = new(@"Absorbs (?<value>\d+)% of damage dealt as HP",
		System.Text.RegularExpressions.RegexOptions.Compiled);

	/// <summary>
	/// Whether an attack that heals the player by a share of its damage may go now, where the attack it replaces costs no
	/// recast: its healing is missing, it defeats its target, or that target stands under a Guard it passes. Both figures come
	/// from its effect text (concept 25, "PvP: Jobs", A1502).
	/// </summary>
	private protected static bool AbsorbedHealingFits(IBaseAction attack)
	{
		if (Player is not { } player || attack.Target.Target is not { } target
			|| !ActionTooltip.TryStated(attack.ID, Absorbs, out var percent)
			|| !ActionTooltip.TryStatedPotency(attack.ID, out var potency))
		{
			return true;
		}

		var heals = potency * PvPDamageTaken.DamagePerPotency * PvPDamageTaken.FactorOf(target) * percent / 100f;
		return player.MaxHp - player.CurrentHp >= heals || PvPDamageTaken.Kills(attack.ID, target)
			|| target.HasStatus(false, StatusHelper.PvPGuardStatuses);
	}

	/// <summary>
	/// Whether an enemy within <paramref name="range"/> yalms has the player as his target.
	/// </summary>
	private protected static bool AttackedFromWithin(float range)
	{
		if (Player is not { } player)
		{
			return false;
		}

		foreach (var enemy in DataCenter.AllHostileTargets)
		{
			if (enemy.TargetObjectId == player.GameObjectId && enemy.DistanceToPlayer() <= range)
			{
				return true;
			}
		}

		return false;
	}

	/// <summary>
	/// Whether the player stands in the critical class, or the measured course of his HP brings him there while
	/// <paramref name="protection"/> would last by its effect text.
	/// </summary>
	private protected static bool FallsWithin(ActionID protection)
	{
		return Player is { } player && FallsWithin(player, protection);
	}

	/// <summary>
	/// <see cref="FallsWithin(ActionID)"/> for a member a healer protects.
	/// </summary>
	private protected static bool FallsWithin(IBattleChara member, ActionID protection)
	{
		return member.IsInCriticalClass() || (ActionTooltip.TryStatedDuration((uint)protection, out var lasts)
			&& member.GetHealthRatioIn(lasts) <= Service.Config.HealthForDyingTanks);
	}

	/// <summary>
	/// Returns whether Stoneskin II goes: it costs a GCD and shields whoever stands near, so only while an enemy has
	/// one of them as his target, or at once on the player's own press or his single-defence command.
	/// </summary>
	private static bool StoneskinPvPPays()
	{
		return DataCenter.CommandStatus.HasFlag(AutoStatus.DefenseSingle)
			|| DataCenter.CommandNextAction?.ID == (uint)ActionID.StoneskinIiPvP
			|| DataCenter.AnyMemberAttacked(EffectRangeOf((uint)ActionID.StoneskinIiPvP));
	}

	/// <summary>
	/// Whether Recuperate may go now (concept 25, "PvP: Gemeinsame Aktionen", A756): at least its healing is missing - read
	/// from the client's effect text ("Cure Potency: 16,000"; one potency is one HP in PvP), where upstream had 15,000 from
	/// before 7.5 - and it leaves the MP for one Purify, unless the player stands in the critical class. Until A756
	/// Recuperate spent the MP to the last, and a stun after it could no longer be purified. Without a readable text the
	/// heal is unknown, and Recuperate goes only in the critical class.
	/// </summary>
	private static bool RecuperatePvPAllowed()
	{
		var player = Player;
		if (player == null || player.MaxHp == 0)
		{
			return false;
		}

		if (!ActionTooltip.TryStatedCurePotency((uint)ActionID.RecuperatePvP, out var heal))
		{
			return player.IsInCriticalClass();
		}

		return player.MaxHp - player.CurrentHp >= heal && PvPMpLeavesPurify((uint)ActionID.RecuperatePvP, player);
	}

	/// <summary>
	/// Purify for the move the player asked for and Bind bars: a move command, or an action of his own waiting in the queue
	/// (concept 25, "PvP: Gemeinsame Aktionen", *Purify*, A1345). Not where Bind ends before Purify lets another action go.
	/// </summary>
	private bool PurifyForCommandedMove(out IAction? act)
	{
		act = null;
		if (!StatusHelper.PlayerHasStatus(false, StatusID.Bind_1345)
			|| StatusHelper.PlayerWillStatusEnd(ActionManagerEx.CurrentLockTweak?.AbilityWindow((uint)ActionID.PurifyPvP) ?? 0f,
				false, StatusID.Bind_1345)
			|| !CommandedMoveBarredByBind())
		{
			return false;
		}

		return PurifyPvP.CanUse(out act);
	}

	/// <summary>
	/// Returns whether Bind keeps the player from a move they asked for: the commanded next action, or what the
	/// rotation would use for a commanded move forward or back, is barred while bound by its own tooltip.
	/// </summary>
	private bool CommandedMoveBarredByBind()
	{
		if (DataCenter.CommandNextAction is IBaseAction pressed && ActionTooltip.IsBarredWhileBound(pressed.AdjustedID))
		{
			return true;
		}

		var command = DataCenter.CommandStatus;
		if (!command.HasFlag(AutoStatus.MoveForward) && !command.HasFlag(AutoStatus.MoveBack))
		{
			return false;
		}

		// As the dispatch in Ability asks them, so the move found here is the one that follows.
		var allEmpty = IBaseAction.AllEmpty;
		IBaseAction.AllEmpty = true;
		try
		{
			return (command.HasFlag(AutoStatus.MoveForward) && MoveForwardAbility(PurifyPvP, out var move) && IsBarred(move))
				|| (command.HasFlag(AutoStatus.MoveBack) && MoveBackAbility(PurifyPvP, out move) && IsBarred(move));
		}
		finally
		{
			IBaseAction.AllEmpty = allEmpty;
		}

		static bool IsBarred(IAction? move) => move is IBaseAction action && ActionTooltip.IsBarredWhileBound(action.AdjustedID);
	}

	/// <summary>
	/// Whether spending MP on <paramref name="actionId"/> for <paramref name="target"/> leaves enough for one Purify: in PvP
	/// Recuperate, Purify and Haelan draw on the same MP, and a heal spent to the last MP leaves a stun that nothing lifts
	/// (concept 25, "PvP: Wechselwirkungen und Synergien", A757). A target in the critical class goes first: its death is
	/// certain, the stun only possible. Both costs come from the game.
	/// </summary>
	private static unsafe bool PvPMpLeavesPurify(uint actionId, IBattleChara? target)
	{
		var player = Player;
		if (player == null)
		{
			return false;
		}

		if (target != null && target.IsInCriticalClass())
		{
			return true;
		}

		var cost = ActionManager.GetActionCost(ActionType.Action, actionId, 0, 0, 0, 0);
		var purify = ActionManager.GetActionCost(ActionType.Action, (uint)ActionID.PurifyPvP, 0, 0, 0, 0);
		return player.CurrentMp >= cost + purify;
	}
}
