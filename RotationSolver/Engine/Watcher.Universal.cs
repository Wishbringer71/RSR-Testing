using Dalamud.Hooking;
using ECommons.DalamudServices;
using ECommons.GameHelpers;
using ECommons.Hooks;
using ECommons.Hooks.ActionEffectTypes;
using ECommons.Logging;
using FFXIVClientStructs.FFXIV.Client.Game;
using Lumina.Excel.Sheets;
using RotationSolver.Integrations.ActionTimeline;
using System.Text.RegularExpressions;

namespace RotationSolver.Engine;

public static partial class Watcher
{
	// Concept 03, "Zielart ohne Tank und Heiler" (A541, A582): an enemy's damage on the player, the party members and the
	// player's own objects, and its heals on other enemies, into its danger per second.
	/// <summary>
	/// Adds an enemy's damage on the player, party members and the player's own objects, and its heals on other
	/// enemies, to its danger per second. Also notes the hit bursts on the player and his objects, every hit on a
	/// member for the floor of heals over time, and in the Crucible what the player takes, nullifies or evades.
	/// </summary>
	private static void RecordEnemyDanger(ActionEffectSet set, IBattleChara source, IBattleChara player)
	{
		foreach (var effect in set.TargetEffects)
		{
			if (TryGetDamageEntry(effect, out var damage))
			{
				// A582: and on the player's own objects - the beastmaster's familiar takes the hits meant for him under Snarl.
				if (IsOnYourSide(effect.TargetID, player))
				{
					EnemyDanger.RecordHit(source.GameObjectId, FullAmount(damage));

					// Concept 21, K9, "Messung" (A1218): per enemy, the most it took within a GCD from the player or his own objects.
					if (StatusHelper.IsPlayerOrOwned(effect.TargetID, player.GameObjectId))
					{
						HitBurst.Record(effect.TargetID == player.GameObjectId, source.GameObjectId, FullAmount(damage),
							AttackTypeKind.IsMagic(damage.AttackType));
					}
				}

				// Concept 07, "Ohne Gefahr trägt der HoT" (A1041): every enemy hit on a member, for the floor and the end of it.
				var party = DataCenter.PartyMembers;
				for (var i = 0; i < party.Count; i++)
				{
					if (party[i] is { } hitMember && hitMember.GameObjectId == effect.TargetID && hitMember.MaxHp > 0)
					{
						HotCarry.NoteHit(effect.TargetID, FullAmount(damage) / (float)hitMember.MaxHp,
							DataCenter.TargetedPartyMembers.Contains(effect.TargetID));
						break;
					}
				}

				// K10 shop (A569): what the player takes in the Crucible, physical or magic, for the gear that guards it.
				if (effect.TargetID == player.GameObjectId && DataCenter.IsInCrucible && set.Action is { } action)
				{
					// A1016: with whether he blocked or parried it and its aspect (the upper half of the second parameter, as K1 reads it).
					// A1221: damage of 0 under a status that nullifies it is a hit Blink or Excellence took away, not one that missed.
					var amount = FullAmount(damage);
					// A1242: the element this kind of enemy strikes with, for a familiar's protection against it.
					CrucibleBoard.NoteElement((set.Source as IBattleChara)?.NameId ?? 0u, CrucibleBoard.AspectOf(damage));
					// A1223: whether Reflect turned a magic hit away is measured here, before the hit counts.
					CrucibleBoard.NoteReflect(player, action.AttackType.RowId, amount, action.RowId);
					if (amount == 0 && CrucibleBoard.Nullified(player, action.AttackType.RowId))
					{
						CrucibleBoard.RecordNullified(action.AttackType.RowId, damage.type == ActionEffectType.BlockedDamage,
							damage.type == ActionEffectType.ParriedDamage, CrucibleBoard.AspectOf(damage), action.RowId);
					}
					else
					{
						CrucibleBoard.RecordTaken(action.AttackType.RowId, amount, action.GetActionCate() == ActionCate.Autoattack,
							damage.type == ActionEffectType.BlockedDamage, damage.type == ActionEffectType.ParriedDamage,
							CrucibleBoard.AspectOf(damage), action.RowId);
					}
				}
			}
			// A1023: a physical hit the player evaded, for the statuses granted on an evasion (Ninja Suit) - a gaze looked away
			// from reads as a Miss too (Tödlicher Blick), and no evasion took it.
			else if (effect.TargetID == player.GameObjectId && DataCenter.IsInCrucible && set.Action is { } missed
				&& AttackTypeKind.IsPhysical(missed.AttackType.RowId) && effect.GetSpecificTypeEffect(ActionEffectType.Miss, out _))
			{
				CrucibleBoard.RecordEvaded();
			}
			else if (effect.GetSpecificTypeEffect(ActionEffectType.Heal, out var heal)
				&& DataCenter.AllHostileTargetIds.Contains(effect.TargetID)
				&& Svc.Objects.SearchById(effect.TargetID) is IBattleChara healed)
			{
				EnemyDanger.RecordHeal(source.GameObjectId, healed, FullAmount(heal));
			}
		}
	}

	// Concept 08, "Andere schädliche Wirkungen" (A995): what a landing of a cast enemy action did beyond its damage - a
	// detrimental status on the player, a member or his objects; a beneficial status on an enemy, the caster included, or a
	// heal of one. An action without a cast time is never cast and never stopped, so it teaches nothing.
	private static void ObserveHarmfulCast(ActionEffectSet set, IBattleChara source, IBattleChara player)
	{
		if (set.Action is not { Cast100ms: > 0 } action)
		{
			return;
		}

		var statuses = Service.GetSheet<Lumina.Excel.Sheets.Status>();
		var marks = HarmfulCast.None;
		var shown = 0u;
		var reached = HarmfulCast.None;
		var harmedOutside = false;
		var aimedAt = TankbusterTable.AimedAtPlayer(source.GameObjectId, action.RowId);
		foreach (var effect in set.TargetEffects)
		{
			var onYourSide = IsOnYourSide(effect.TargetID, player);
			var onEnemy = !onYourSide && DataCenter.AllHostileTargetIds.Contains(effect.TargetID);
			if (!onYourSide && !onEnemy)
			{
				harmedOutside = harmedOutside || LaysHarmfulStatus(effect, statuses);
				continue;
			}

			// Stage 7 (concept 13, A1049): where each mark could have shown. A status on a member only where the hit did
			// damage - turned away by an invulnerability, an evasion or a resistance, it may have kept the status off - and, of
			// a cast aimed at a player, only on him: it may lay the status on its target alone. Aid to the caster on any target,
			// since a status on it comes with the entry of whoever the effect names; aid to another enemy on one.
			reached |= HarmfulCast.AidsEnemy
				| (onEnemy && effect.TargetID != source.GameObjectId ? HarmfulCast.AidsOther : HarmfulCast.None)
				| (onYourSide && (aimedAt == 0 || aimedAt == effect.TargetID) && HasDamage(effect) ? HarmfulCast.HarmsMember : HarmfulCast.None);

			effect.ForEach(entry =>
			{
				var found = HarmfulCast.None;
				// Review A1001: only a status the game shows - the mechanics' hidden ones carry no icon, some of them category 1.
				if (entry.type is ActionEffectType.ApplyStatusEffectTarget or ActionEffectType.ApplyStatusEffectSource && entry.value != 0
					&& statuses.GetRowOrDefault(entry.value) is { Icon: not 0 } status)
				{
					// A status on the source lies on the enemy that cast it, whoever the effect names.
					var onCaster = entry.type == ActionEffectType.ApplyStatusEffectSource;
					found = status.StatusCategory == (byte)StatusCategory.Detrimental && onYourSide && !onCaster ? HarmfulCast.HarmsMember
						: status.StatusCategory == (byte)StatusCategory.Beneficial && (onEnemy || onCaster)
							? AidOf(onCaster || effect.TargetID == source.GameObjectId)
						: HarmfulCast.None;
				}
				else if (entry.type == ActionEffectType.Heal && onEnemy && FullAmount(entry) > 0)
				{
					found = AidOf(effect.TargetID == source.GameObjectId);
				}

				if ((found & ~marks) != HarmfulCast.None)
				{
					marks |= found;
					shown = entry.type == ActionEffectType.Heal ? 0u : entry.value;
				}
			});
		}

		// A harmful status on a player outside the party shows that the action still lays one.
		HarmfulCasts.Learn(action, source.Name.TextValue, marks, shown, harmedOutside ? reached & ~HarmfulCast.HarmsMember : reached);
	}

	/// <summary>The mark of a beneficial status on an enemy or a heal of one: on the caster itself or on another enemy.</summary>
	private static HarmfulCast AidOf(bool onCaster)
		=> onCaster ? HarmfulCast.AidsEnemy : HarmfulCast.AidsEnemy | HarmfulCast.AidsOther;

	/// <summary>Whether the effect lays a detrimental status the game shows on its target.</summary>
	private static bool LaysHarmfulStatus(TargetEffect effect, Lumina.Excel.ExcelSheet<Lumina.Excel.Sheets.Status> statuses)
	{
		var found = false;
		effect.ForEach(entry => found |= entry.type == ActionEffectType.ApplyStatusEffectTarget && entry.value != 0
			&& statuses.GetRowOrDefault(entry.value) is { Icon: not 0, StatusCategory: (byte)StatusCategory.Detrimental });
		return found;
	}

	// The player, a party member, or an object the player owns.
	private static bool IsOnYourSide(ulong id, IBattleChara player)
	{
		if (StatusHelper.IsPlayerOrOwned(id, player.GameObjectId))
		{
			return true;
		}

		var party = DataCenter.PartyMembers;
		for (var i = 0; i < party.Count; i++)
		{
			if (party[i]?.GameObjectId == id)
			{
				return true;
			}
		}

		return false;
	}

	// Whether the action reached the player, a party member or an object of the player's.
	private static bool ReachedYourSide(ActionEffectSet set, IBattleChara player)
	{
		foreach (var effect in set.TargetEffects)
		{
			if (ReachedTarget(effect) && IsOnYourSide(effect.TargetID, player))
			{
				return true;
			}
		}

		return false;
	}

	/// <summary>
	/// Gets the first damage entry an action has on a target; false, with an empty entry, when it did no damage there.
	/// Further damage entries are not returned.
	/// </summary>
	private static bool TryGetDamageEntry(TargetEffect effect, out EffectEntry entry)
	{
		var found = false;
		EffectEntry first = default;
		effect.ForEach(e =>
		{
			if (!found && IsDamageEntry(e.type))
			{
				found = true;
				first = e;
			}
		});
		entry = first;
		return found;
	}

	// Whether the effect on this target carries damage of any kind.
	private static bool HasDamage(TargetEffect effect)
	{
		var damaged = false;
		effect.ForEach(e => damaged |= IsDamageEntry(e.type));
		return damaged;
	}

	// Whether the action reached this target at all: damage of any kind, or a hit that an
	// invulnerability, an evasion or a resistance turned away. Each of these says the action was aimed
	// at the member and connected; only the absence of all of them says it did not. A tankbuster taken
	// under Hallowed Ground or Holmgang is still a tankbuster.
	private static bool ReachedTarget(TargetEffect effect)
	{
		var reached = false;
		effect.ForEach(e => reached |= IsDamageEntry(e.type) || e.type is ActionEffectType.Invulnerable
			or ActionEffectType.PartialInvulnerable or ActionEffectType.Miss or ActionEffectType.FullResist);
		return reached;
	}

	// Whether a set comes from the enemy side: an enemy on the hostile list, or a figure of the enemy side
	// (ObjectHelper.IsEnemySideFigure) that nobody can target - the helpers that resolve casts, a boss off the
	// field - or whose action reached a party member. A guard is a combatant as well, and is told apart by the
	// second: it never reaches the party. Read as untargetable combatants only, the parts and helpers of other
	// kinds went unread everywhere below (trace of 18.10.2026, A327); without the helper kind, the helpers of trials
	// and raids still did (A334).
	// A818: whether an enemy's packet dealt damage to the player - the fight's proof that he is attacked, not only held.
	/// <summary>
	/// Notes in combat that an enemy's action dealt damage to the player: proof for this fight that he is attacked, not
	/// only held. Also notes the hits the head markers announced (<see cref="NoteMarkerHits"/>).
	/// </summary>
	private static void NoteHitOnPlayer(ActionEffectSet set, IBattleChara player)
	{
		if (!DataCenter.InCombat || !IsHostileSource(set))
		{
			return;
		}

		foreach (var effect in set.TargetEffects)
		{
			if (effect.TargetID == player.GameObjectId && TryGetDamageEntry(effect, out _))
			{
				DataCenter.EnemyHitPlayerThisFight = true;
				break;
			}
		}

		NoteMarkerHits(set);
	}

	/// <summary>
	/// The head markers an enemy's action resolves, for the movement lock (A1338): those on everyone it reached. Not an
	/// auto-attack; and of an action that reached every living member of several only the marker on the one it was aimed at.
	/// A raidwide between a marker and its hit would otherwise hold the player in the group as the spread comes, while a stack
	/// everybody came to is aimed at the marked member.
	/// </summary>
	private static void NoteMarkerHits(ActionEffectSet set)
	{
		if (!DataCenter.AnyMarkerPending || set.Action?.GetActionCate() == ActionCate.Autoattack)
		{
			return;
		}

		var living = 0;
		foreach (var member in DataCenter.PartyMembers)
		{
			living += member is { IsDead: false } ? 1 : 0;
		}

		if (living > 1 && DamagedPartyMembers(set) >= living)
		{
			DataCenter.NoteMarkerHit(set.Target?.GameObjectId ?? 0);
			return;
		}

		foreach (var effect in set.TargetEffects)
		{
			if (ReachedTarget(effect))
			{
				DataCenter.NoteMarkerHit(effect.TargetID);
			}
		}
	}

	/// <summary>
	/// True when the action comes from an enemy, or from an enemy-side figure that is untargetable or whose action
	/// reached a party member.
	/// </summary>
	private static bool IsHostileSource(ActionEffectSet set)
	{
		return set.Source is IBattleChara source
			&& (source.IsEnemy()
				|| (source.IsEnemySideFigure() && (!source.IsTargetable || DamagedPartyMembers(set) > 0)));
	}

	// How many targets the action reached, party or not, each once.
	private static int ReachedTargets(ActionEffectSet set)
	{
		_reachedTargets.Clear();
		foreach (var effect in set.TargetEffects)
		{
			if (ReachedTarget(effect))
			{
				_ = _reachedTargets.Add(effect.TargetID);
			}
		}

		return _reachedTargets.Count;
	}

	// How many party members this set reached, for the trace line of an area landing: "missed you" with
	// party members reached says he stood out of it; with none, the set carried no hit at all and the
	// damage came another way (trace of 01.10.2026, A242).
	private static int DamagedPartyMembers(ActionEffectSet set)
	{
		var count = 0;
		var party = DataCenter.PartyMembers;
		foreach (var effect in set.TargetEffects)
		{
			if (!ReachedTarget(effect))
			{
				continue;
			}

			for (var i = 0; i < party.Count; i++)
			{
				if (party[i]?.GameObjectId == effect.TargetID)
				{
					count++;
					break;
				}
			}
		}

		return count;
	}

	// What a set did to stuns, target by target, for StunWatch: a stun put on, a stun the game reports as
	// fully resisted, one it reports as without effect while a longer stun runs, and damage - an action that
	// stunned before and now only damages has met immunity.
	/// <summary>
	/// Passes to StunWatch what a set did to stuns, target by target: a stun put on, one fully resisted, or damage,
	/// with whether the game reported a stun as without effect because a longer one runs; an action that stunned before
	/// and now only damages has met immunity. Notes Nightmare put on or resisted for NightmareWatch as well.
	/// </summary>
	private static void ObserveStuns(ActionEffectSet set)
	{
		if (set.Action is not { } action || set.TargetEffects.Length == 0)
		{
			return;
		}

		List<StunWatch.Observation>? found = null;
		foreach (var effect in set.TargetEffects)
		{
			bool applied = false, resisted = false, outlasted = false, damaged = false;
			effect.ForEach(e =>
			{
				if (e.value == (uint)StatusID.Nightmare && e.type is (ActionEffectType.ApplyStatusEffectTarget
					or ActionEffectType.FullResistStatus or ActionEffectType.FullResistStatus2))
				{
					NightmareWatch.Observe(effect.TargetID, e.type == ActionEffectType.ApplyStatusEffectTarget);
				}
				else if (e.type == ActionEffectType.ApplyStatusEffectTarget && IsStun(e.value))
				{
					applied = true;
				}
				// ECommons names two effect types for a fully resisted status (52 and 55); WrathCombo's table
				// gives 55 for a resisted Low Blow stun. Either one counts.
				else if (e.type is ActionEffectType.FullResistStatus or ActionEffectType.FullResistStatus2
					&& IsStun(e.value))
				{
					resisted = true;
				}
				else if (e.type == ActionEffectType.StatusNoEffect && IsStun(e.value))
				{
					outlasted = true;
				}
				else if (IsDamageEntry(e.type))
				{
					damaged = true;
				}
			});

			if (applied || resisted || damaged)
			{
				(found ??= []).Add(new StunWatch.Observation(effect.TargetID, applied, resisted, outlasted, damaged));
			}
		}

		if (found != null)
		{
			StunWatch.Observe(action.RowId, found);
		}
	}
}
