using ECommons.DalamudServices;
using ECommons.GameHelpers;
using FFXIVClientStructs.FFXIV.Client.Game.Event;
using FFXIVClientStructs.FFXIV.Client.Game.InstanceContent;

namespace RotationSolver.Engine.Helpers;

/// <summary>
/// A625 (concept 23, "Tiefe Gewölbe: Pomander"): alone in a deep dungeon, the pomanders that guard against a hit or stave
/// off a death, for every job. Against a boss Steel, Strength and Haste - before the pull once it stands in sight, so the
/// lock of each use costs no GCD; in combat the critical class takes Raising, then Witching on an attacker in its radius. Never in a party: the dungeon's inventory is shared, and what a party member
/// means to do with it is an assumption.
/// </summary>
/// <remarks>
/// A pomander is recognised by the English tooltip of its <c>DeepDungeonItem</c> row, like a status, so a protomander of
/// the same effect counts the same. Which item a slot holds comes from the <c>DeepDungeon</c> sheet's PomanderSlot column
/// for the dungeon the director names, as BossModReborn reads it; count and the active bit come from the dungeon itself.
/// <c>UsePomander</c> is hooked by BossModReborn, which queues the use and runs it - the two never use the same pomander
/// twice, since its own automation uses pomanders only against overflow.
/// </remarks>
internal static class DeepDungeonPomanders
{
	private enum Moment : byte
	{
		AgainstBoss,
		BeforeDeath,
		AgainstAttacker,
	}

	// In the order they are used: protection before damage, Raising before Witching.
	private static readonly (string Tooltip, Moment When)[] Effects =
	[
		("Decreases damage received", Moment.AgainstBoss),
		("Increases damage dealt", Moment.AgainstBoss),
		("swiftly execute", Moment.AgainstBoss),
		("raises the first party member", Moment.BeforeDeath),
		("Transforms all targets within range", Moment.AgainstAttacker),
	];

	private static readonly Dictionary<uint, (int Effect, float Radius)> _byItem = [];
	private static readonly HashSet<int> _refused = [];
	private static bool _fought;

	// Whether the last frame was free after a GCD, and whether this one is the first such frame. The report of a cast can come after
	// the first free frame, so both conditions count together.
	private static bool _wasFreeAfterGcd;
	private static bool _firstFreeAfterGcd;
	private static DateTime _usedAt = DateTime.MinValue;
	private static byte _floor;

	// Witching acts at once, and the transformed enemies still aim at you while you stay in the critical class; the next one
	// waits until you have left it.
	private static bool _witchingArmed = true;
	// As it stood before the use in flight: a pomander the game did not take leaves the moment open for another one (A1867).
	private static bool _armedBeforeUse = true;
	private static (int Slot, byte Count, DateTime At, string Name) _pending = (-1, 0, DateTime.MinValue, string.Empty);

	/// <summary>
	/// Called every frame RSR runs, from the rotation's update. Uses at most one pomander; true while one is used this frame or
	/// pending, so the dungeon's stones wait (<see cref="DeepDungeonStones"/>).
	/// </summary>
	internal static unsafe bool Use()
	{
		var framework = EventFramework.Instance();
		var dungeon = framework != null && DataCenter.IsInDeepDungeons ? framework->GetInstanceContentDeepDungeon() : null;
		var player = Player.Object;
		var free = dungeon != null && player != null && IActionHelper.IsLastActionGCD() && Free(player);
		_firstFreeAfterGcd = free && !_wasFreeAfterGcd;
		_wasFreeAfterGcd = free;
		if (dungeon == null || player == null || player.IsDead || !Service.Config.UseDeepDungeonPomanders)
		{
			_refused.Clear();
			_pending = (-1, 0, DateTime.MinValue, string.Empty);
			return false;
		}

		// A refused slot is tried again after the fight, or on the next floor.
		if ((_fought && !DataCenter.InCombat) || dungeon->Floor != _floor)
		{
			_refused.Clear();
			_pending = (-1, 0, DateTime.MinValue, string.Empty);
		}

		_fought = DataCenter.InCombat;
		_floor = dungeon->Floor;

		// A use is pending until its count falls or it shows active, at most one GCD and the lock it set (A1875); a slot the
		// game did not take is not tried again in this fight.
		if (_pending.Slot >= 0)
		{
			var held = dungeon->Items[_pending.Slot];
			if (held.Count < _pending.Count || held.IsActive)
			{
				_pending = (-1, 0, DateTime.MinValue, string.Empty);
			}
			else if ((DateTime.UtcNow - _pending.At).TotalSeconds < DataCenter.DefaultGCDTotal || !Free(player))
			{
				return true;
			}
			else
			{
				_ = _refused.Add(_pending.Slot);
				_witchingArmed = _armedBeforeUse;
				DefenseTrace.Line($"deep dungeon: {_pending.Name} (slot {_pending.Slot}) not taken by the game "
					+ $"(usable bit {held.IsUsable}) - not tried again in this fight");
				_pending = (-1, 0, DateTime.MinValue, string.Empty);
			}
		}

		if (!Alone(dungeon) || !Free(player))
		{
			return false;
		}

		var definition = Svc.Data.GetExcelSheet<Lumina.Excel.Sheets.DeepDungeon>()?.GetRowOrDefault(dungeon->DeepDungeonId);
		if (definition == null)
		{
			return false;
		}

		var slots = definition.Value.PomanderSlot;
		var boss = DataCenter.InCombat ? DataCenter.BossInCombat : BossInSight();
		var critical = DataCenter.InCombat && player.IsInCriticalClass();
		_witchingArmed |= !critical;
		for (var effect = 0; effect < Effects.Length; effect++)
		{
			var when = Effects[effect].When;
			if ((when == Moment.AgainstBoss && (!boss || !SparesTheNextGcd())) || (when != Moment.AgainstBoss && !critical))
			{
				continue;
			}

			for (var slot = 0; slot < slots.Count && slot < dungeon->Items.Length; slot++)
			{
				var item = Describe(slots[slot].RowId);
				if (item.Effect != effect || _refused.Contains(slot))
				{
					continue;
				}

				var held = dungeon->Items[slot];
				if (held.Count == 0 || held.IsActive)
				{
					continue;
				}

				if (when == Moment.AgainstAttacker && (!_witchingArmed || !AttackedWithin(player, item.Radius)))
				{
					continue;
				}

				_armedBeforeUse = _witchingArmed;
				_witchingArmed &= when != Moment.AgainstAttacker;

				_ = EnglishSheet.TryRow<Lumina.Excel.Sheets.DeepDungeonItem>(slots[slot].RowId, out var named);
				var name = named?.Name.ToString() ?? slots[slot].RowId.ToString();
				dungeon->UsePomander((uint)slot);
				NoteUse();
				_pending = (slot, held.Count, DateTime.UtcNow, name);
				DefenseTrace.Line($"deep dungeon: {name} (slot {slot}, {held.Count} held) - "
					+ (when == Moment.AgainstBoss ? (DataCenter.InCombat ? "a boss is fighting" : "a boss stands in sight before the pull")
						: when == Moment.BeforeDeath
						? "you stand in the critical class" : "you stand in the critical class and are attacked in its radius"));
				return true;
			}
		}

		return false;
	}

	// Raising works on the floor: the next death is caught already.
	internal static unsafe bool RaisingStands(InstanceContentDeepDungeon* dungeon, Lumina.Excel.Sheets.DeepDungeon definition)
	{
		var slots = definition.PomanderSlot;
		for (var slot = 0; slot < slots.Count && slot < dungeon->Items.Length; slot++)
		{
			var effect = Describe(slots[slot].RowId).Effect;
			if (effect >= 0 && Effects[effect].When == Moment.BeforeDeath && dungeon->Items[slot].IsActive)
			{
				return true;
			}
		}

		return false;
	}

	// No animation lock and no cast: the game takes a pomander or a stone only then.
	internal static unsafe bool Free(IBattleChara player)
	{
		var actions = FFXIVClientStructs.FFXIV.Client.Game.ActionManager.Instance();
		return actions != null && actions->AnimationLock <= 0f && !player.IsCasting;
	}

	/// <summary>
	/// Whether a use now delays the next GCD as little as it can. Each use locks the actions for about 2.1 s (BossMod's figure); in the
	/// first free moment after a GCD that lock runs into its recast, at the end of the recast it would delay the next GCD by all of it.
	/// One use per GCD, pomanders and stones together: the moment after its lock is free again, and a second one would push the next
	/// GCD by its whole lock (A1561). Outside combat, or with no recast running and nobody to strike, there is nothing to wait for.
	/// A rescue never asks.
	/// </summary>
	internal static bool SparesTheNextGcd()
	{
		return !DataCenter.InCombat
			|| (DataCenter.DefaultGCDRemain <= 0f && !DataCenter.HasHostilesInMaxRange)
			|| (_firstFreeAfterGcd && DateTime.UtcNow - _usedAt > DataCenter.TimeSinceLastAction);
	}

	/// <summary>A pomander or a stone went out.</summary>
	internal static void NoteUse() => _usedAt = DateTime.UtcNow;

	// Which of the effects an item has, and the radius of its action; -1 for none of them. Kept per item once its row is read.
	private static (int Effect, float Radius) Describe(uint itemId)
	{
		if (_byItem.TryGetValue(itemId, out var known))
		{
			return known;
		}

		var described = (Effect: -1, Radius: 0f);
		if (!EnglishSheet.TryRow<Lumina.Excel.Sheets.DeepDungeonItem>(itemId, out var read))
		{
			return described;
		}

		if (read is { } row)
		{
			var tooltip = row.Tooltip.ToString();
			for (var effect = 0; effect < Effects.Length; effect++)
			{
				if (tooltip.Contains(Effects[effect].Tooltip, StringComparison.OrdinalIgnoreCase))
				{
					described = (effect, row.Action.ValueNullable?.EffectRange ?? 0);
					break;
				}
			}
		}

		_byItem[itemId] = described;
		return described;
	}

	// The dungeon's own party record and RSR's party list must both say alone.
	internal static unsafe bool Alone(InstanceContentDeepDungeon* dungeon)
	{
		if (DataCenter.PartyMembers.Count > 1)
		{
			return false;
		}

		var members = 0;
		foreach (var member in dungeon->Party)
		{
			if (member.EntityId is not 0 and not 0xE0000000)
			{
				members++;
			}
		}

		return members <= 1;
	}

	// Out of combat: an enemy with a boss icon in the list of enemies (in sight, within its range), the pull still to come.
	internal static bool BossInSight()
	{
		foreach (var hostile in DataCenter.AllHostileTargets)
		{
			if (hostile != null && !hostile.IsDead && hostile.IsBossFromIcon())
			{
				return true;
			}
		}

		return false;
	}

	// An enemy that is no boss, fighting, aimed at you and within the radius.
	private static bool AttackedWithin(IBattleChara player, float radius)
	{
		foreach (var hostile in DataCenter.LivingEnemies)
		{
			if (hostile != null && !hostile.IsDead && hostile.InCombat() && !hostile.IsBossFromIcon()
				&& hostile.TargetObjectId == player.GameObjectId && hostile.DistanceToPlayer() <= radius)
			{
				return true;
			}
		}

		return false;
	}
}
