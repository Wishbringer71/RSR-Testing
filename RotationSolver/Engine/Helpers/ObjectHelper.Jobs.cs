using Dalamud.Game.ClientState.Conditions;
using Dalamud.Game.ClientState.Objects.Enums;
using Dalamud.Game.ClientState.Objects.SubKinds;
using ECommons;
using ECommons.DalamudServices;
using ECommons.ExcelServices;
using ECommons.GameFunctions;
using ECommons.GameHelpers;
using ECommons.Logging;
using FFXIVClientStructs.FFXIV.Client.Game;
using FFXIVClientStructs.FFXIV.Client.Game.Event;
using FFXIVClientStructs.FFXIV.Client.System.Framework;
using FFXIVClientStructs.FFXIV.Common.Component.BGCollision;
using Lumina.Excel.Sheets;
using System.Collections.Concurrent;
using System.Text;
using System.Text.RegularExpressions;

namespace RotationSolver.Engine.Helpers;

public static partial class ObjectHelper
{
	// Concept 21, K12 (A572): the zu piece and its eggs (BNpcName rows; Daedalus 74659a6, in the field).
	private const uint ZuPieceNameId = 14572;

	/// <summary>
	/// Concept 21, K12 (A572): a zu egg while a zu piece lives and "Crucible of the Unbroken - Zu logic" is on - no target,
	/// and no area attack may catch it.
	/// </summary>
	internal static bool IsGuardedZuEgg(this IBattleChara battleChara)
	{
		return Service.Config.CrucibleZu && DataCenter.IsInCrucible && Array.IndexOf(ZuEggNameIds, battleChara.NameId) >= 0
			&& AnyLivingHostile(ZuPieceNameId);
	}

	/// <summary>
	/// Returns the living party member who holds the aggro that weighs most: the highest sum of maximum HP of the
	/// enemies targeting him, at equal HP the measured danger per second. For a member who is no tank an enemy counts
	/// only while it casts nothing. Null while no enemy counts, and at a tie.
	/// </summary>
	internal static IBattleChara? MemberHoldingAggro()
	{
		IBattleChara? best = null;
		double bestHp = 0, bestRate = 0;
		var tie = false;
		foreach (var member in DataCenter.PartyMembers)
		{
			if (member == null || member.IsDead)
			{
				continue;
			}

			var tank = member.IsJobCategory(JobRole.Tank);
			double rate = 0, hp = 0;
			foreach (var enemy in DataCenter.AllHostileTargets)
			{
				if (enemy != null && enemy.TargetObjectId == member.GameObjectId && (tank || !enemy.IsCasting))
				{
					rate += EnemyDanger.Rate(enemy, out _, out _);
					hp += enemy.MaxHp;
				}
			}

			if (hp > bestHp || (hp == bestHp && rate > bestRate))
			{
				(best, bestHp, bestRate, tie) = (member, hp, rate, false);
			}
			else if (hp == bestHp && rate == bestRate && best != null)
			{
				tie = true;
			}
		}

		return tie ? null : best;
	}

	/// <summary>
	/// True for a battle NPC of the enemy side - combatants, their parts and the invisible helpers that cast for bosses
	/// - whether or not it can be targeted. Pets, chocobos and party NPCs are not.
	/// </summary>
	internal static bool IsEnemySideFigure(this IBattleChara battleChara)
	{
		return battleChara != null
			&& battleChara.ObjectKind == ObjectKind.BattleNpc
			&& battleChara.GetBattleNPCSubKind() is BattleNpcSubKind.Combatant or BattleNpcSubKind.BNpcPart
				or BattleNpcSubKind.None or HelperSubKind
			&& !battleChara.IsParty();
	}

	/// <summary>
	/// The battle NPC kind of a boss's invisible helpers. FFXIVClientStructs names no kind 11; BossModReborn calls it
	/// <c>Helper</c> (<c>ActorType.Helper = 0x20B</c>, battle NPC kind 11), and every unread hit on the player in the
	/// traces of 19.-22.10.2026 came from an untargetable figure of this kind (A334).
	/// </summary>
	private const BattleNpcSubKind HelperSubKind = (BattleNpcSubKind)11;
}
