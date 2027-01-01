using Dalamud.Game.ClientState.Conditions;
using Dalamud.Game.ClientState.Objects.Enums;
using Dalamud.Game.ClientState.Objects.SubKinds;
using ECommons;
using ECommons.ExcelServices;
using ECommons.Logging;
using FFXIVClientStructs.FFXIV.Client.Game;
using FFXIVClientStructs.FFXIV.Client.Game.Event;
using FFXIVClientStructs.FFXIV.Client.System.Framework;
using FFXIVClientStructs.FFXIV.Common.Component.BGCollision;
using System.Text.RegularExpressions;
using ECommons.DalamudServices;
using ECommons.GameFunctions;
using ECommons.GameHelpers;
using Lumina.Excel.Sheets;
using System.Collections.Concurrent;

namespace RotationSolver.Engine.Helpers;

public static partial class ObjectHelper
{
	/// <summary>
	/// Returns every tether in the zone, each once: the game keeps it on the figure it starts from.
	/// </summary>
	public static IReadOnlyList<TetherInfo> GetAllTethers()
	{
		var result = new List<TetherInfo>();
		foreach (var obj in Svc.Objects)
		{
			if (obj is ICharacter chara)
			{
				result.AddRange(chara.GetTethers(true));
			}
		}
		return result;
	}

	/// <summary>
	/// Returns tethers where the object is either source or target.
	/// </summary>
	public static IReadOnlyList<TetherInfo> GetTethersFor(this IGameObject obj)
	{
		return obj is ICharacter chara ? chara.GetTethers() : [];
	}

	/// <summary>
	/// Returns outgoing tethers (where object is source).
	/// </summary>
	public static IReadOnlyList<TetherInfo> GetOutgoingTethers(this IGameObject obj)
	{
		return obj is ICharacter chara ? chara.GetTethers(true) : [];
	}

	/// <summary>
	/// Returns incoming tethers (where object is target).
	/// </summary>
	public static IReadOnlyList<TetherInfo> GetIncomingTethers(this IGameObject obj)
	{
		var result = new List<TetherInfo>();
		foreach (var tether in GetTethersFor(obj))
		{
			if (!tether.IsSource)
			{
				result.Add(tether);
			}
		}
		return result;
	}

	/// <summary>
	/// Returns true if the specified battleChara is tethered to the player.
	/// </summary>
	public static bool IsTetheredToPlayer(this IBattleChara battleChara)
	{
		return Player.Object is { } player && battleChara.IsTetheredToSpecificTarget(player);
	}

	/// <summary>
	/// Returns true if a tether runs between the two, whichever of them it starts from.
	/// </summary>
	public static bool IsTetheredToSpecificTarget(this IBattleChara battleChara, IBattleChara checkedtarget)
	{
		return battleChara != null && checkedtarget != null
			&& (HasTetherTo(battleChara, checkedtarget) || HasTetherTo(checkedtarget, battleChara));
	}

	internal static bool CanInterrupt(this IBattleChara battleChara)
	{
		if (battleChara == null)
		{
			return false;
		}

		unsafe
		{
			if (battleChara.Struct() == null)
			{
				return false;
			}
		}

		// Any shape and length the press still catches (concept 03, "Unterbrechen, Betäuben, Provozieren: welcher Gegner",
		// A1667): a cone lands as hard as a raidwide on whoever stands in it, and an interrupt has no other use.
		var baseCheck = battleChara.IsCasting && battleChara.IsCastInterruptible && battleChara.CanStillBeStopped();
		if (!baseCheck)
		{
			return false;
		}

		if (!Service.Config.InterruptibleMoreCheck)
		{
			return false;
		}

		// Concept 03, "Unterbrechen, Betäuben, Provozieren: welcher Gegner" (A612): an enemy outside the fight aims its
		// cast at nobody; stopping it protects no one and pulls it.
		return battleChara.CastThreatensParty();
	}

	internal static bool IsDummy(this IBattleChara battleChara)
	{
		return battleChara?.NameId == 541;
	}

	/// <summary>
	/// Checks if the target is immune due to any special mob/boss.
	/// </summary>
	/// <param name="battleChara">The object to check.</param>
	/// <returns>True if the target is immune due to any special mechanic; otherwise, false.</returns>
	public static bool IsSpecialImmune(this IBattleChara battleChara)
	{
		return EncounterImmunity.IsImmune(battleChara);
	}

	/// <summary>
	/// Whether the enemy is a boss: by its rank in the game's sheet (<see cref="IsBossFromIcon"/>), without a boss rank by
	/// its time to kill. The estimate alone missed a boss in a third of the seconds of its fight (concept 18, A1483).
	/// </summary>
	/// <param name="battleChara">the object.</param>
	/// <returns></returns>
	public static bool IsBossFromTTK(this IBattleChara battleChara)
	{
		if (battleChara == null)
		{
			return false;
		}

		if (Service.Config.DummyBoss && battleChara.IsDummy())
		{
			return true;
		}

		return battleChara.IsBossFromIcon() || battleChara.GetTTK(true) >= Service.Config.BossTimeToKill;
	}

	/// <summary>
	/// Is target a boss depends on the icon.
	/// </summary>
	/// <param name="battleChara">the object.</param>
	/// <returns></returns>
	public static bool IsBossFromIcon(this IBattleChara battleChara)
	{
		if (battleChara == null)
		{
			return false;
		}

		if (Service.Config.DummyBoss && battleChara.IsDummy())
		{
			return true;
		}

		return Svc.Data.GetExcelSheet<BNpcBase>().TryGetRow(battleChara.BaseId, out var dataRow) && dataRow.Rank is 2 or 6;
	}

	/// <summary>
	/// Returns object's calculated shield value.
	/// </summary>
	/// <param name="battleChara"></param>
	/// <returns></returns>
	public static uint GetObjectShield(this IBattleChara battleChara)
	{
		return battleChara is ICharacter character && character.MaxHp > 0 && character.ShieldPercentage > 0
			? (uint)((ulong)character.MaxHp * character.ShieldPercentage / 100)
			: 0;
	}

	/// <summary>
	/// Returns object's calculated effective HP.
	/// </summary>
	/// <param name="battleChara"></param>
	/// <returns></returns>
	public static uint GetEffectiveHp(this IBattleChara battleChara)
	{
		return battleChara is ICharacter
			? battleChara.CurrentHp + GetObjectShield(battleChara)
			: 0;
	}

	/// <summary>
	/// Returns object's calculated effective HP as a percentage of Max HP, rounded down to the nearest whole number.
	/// </summary>
	/// <param name="battleChara"></param>
	/// <returns>Effective HP percentage (0-100). Returns 0 if MaxHp is 0 or not an ICharacter.</returns>
	public static int GetEffectiveHpPercent(this IBattleChara battleChara)
	{
		if (battleChara is not ICharacter character || character.MaxHp == 0)
		{
			return 0;
		}

		var effectiveHp = character.CurrentHp + GetObjectShield(battleChara);
		return (int)Math.Floor((float)effectiveHp / character.MaxHp * 100f);
	}

	/// <summary>
	/// Is object dying.
	/// </summary>
	/// <param name="battleChara"></param>
	/// <returns></returns>
	public static bool IsDying(this IBattleChara battleChara)
	{
		return battleChara != null && !battleChara.IsDummy() && (battleChara.GetTTK() <= Service.Config.DyingTimeToKill || battleChara.GetHealthRatio() < Service.Config.IsDyingConfig);
	}

	internal static unsafe bool InCombat(this IBattleChara battleChara)
	{
		return battleChara != null && battleChara.Struct() != null && battleChara.Struct()->Character.InCombat;
	}
}
