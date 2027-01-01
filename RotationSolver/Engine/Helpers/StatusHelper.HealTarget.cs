using Dalamud.Game.ClientState.Statuses;
using ECommons.Automation;
using ECommons.DalamudServices;
using ECommons.GameFunctions;
using ECommons.GameHelpers;
using ECommons.Logging;
namespace RotationSolver.Engine.Helpers;

public static partial class StatusHelper
{
	/// <summary>
	/// Concept 07, "Reinigung oder Heilung" (A574): whether this status turns into something worse when it runs out, by its
	/// own text in the English status sheet - a Deep Freeze, a Sleep, a detonation. A status that ends in death answers no
	/// here; <see cref="EndsInDeath"/> holds it. A sheet that cannot be read answers no.
	/// </summary>
	internal static bool TurnsWorseOnExpiry(StatusID statusId)
	{
		return !EndsInDeath(statusId) && _turnsWorse.GetOrAdd((uint)statusId, static key =>
		{
			try
			{
				var sheet = Svc.Data.GetExcelSheet<Lumina.Excel.Sheets.Status>(Dalamud.Game.ClientLanguage.English);
				return sheet != null && sheet.TryGetRow(key, out var row) && WorseOnExpiry.IsMatch(row.Description.ToString());
			}
			catch (Exception)
			{
				return false;
			}
		});
	}

	private static readonly System.Collections.Concurrent.ConcurrentDictionary<uint, bool> _holdsActions = new();
	private static readonly System.Text.RegularExpressions.Regex HeldWording = new("unable to (execute actions|act\\b)|preventing the (execution of|use of any) actions|unable to use abilities",
		System.Text.RegularExpressions.RegexOptions.IgnoreCase | System.Text.RegularExpressions.RegexOptions.CultureInvariant);
	private static readonly System.Text.RegularExpressions.Regex AsleepWording = new("drowsiness|sleep", System.Text.RegularExpressions.RegexOptions.IgnoreCase | System.Text.RegularExpressions.RegexOptions.CultureInvariant);

	/// <summary>
	/// Concept 07, "Reinigung oder Heilung" (A1366): whether this status keeps its bearer from his actions, by its own text in
	/// the English status sheet - a stun, a paralysis, a petrification, Amnesia, which takes a tank's abilities and with them
	/// every mitigation. A sleep answers no: the next hit wakes him. A sheet that cannot be read answers no.
	/// </summary>
	internal static bool HoldsActionsUntilCleansed(StatusID statusId)
	{
		return TextHolds(_holdsActions, statusId, HeldWording);
	}

	private static readonly System.Collections.Concurrent.ConcurrentDictionary<uint, bool> _holdsInPlace = new();

	// Not "sometimes preventing": a paralysed member walks out of an area.
	private static readonly System.Text.RegularExpressions.Regex InPlaceWording = new("unable to (execute actions|act\\b)|(?<!sometimes )preventing the execution of actions",
		System.Text.RegularExpressions.RegexOptions.IgnoreCase | System.Text.RegularExpressions.RegexOptions.CultureInvariant);

	/// <summary>
	/// Concept 07, "Festgesetzt vor dem nächsten Angriff" (A1642): whether this status keeps its bearer from acting and
	/// walking, by its own text in the English status sheet - a petrification, a stun, a Deep Freeze. He stands in the next
	/// attack everyone else leaves. A sleep answers no, and so does a sheet that cannot be read.
	/// </summary>
	internal static bool HoldsInPlaceUntilCleansed(StatusID statusId)
	{
		return TextHolds(_holdsInPlace, statusId, InPlaceWording);
	}

	private static readonly System.Collections.Concurrent.ConcurrentDictionary<uint, bool> _stopsRegeneration = new();

	private static readonly System.Text.RegularExpressions.Regex NoRegenerationWording = new("HP regeneration (has (also )?stopped|is nullified)",
		System.Text.RegularExpressions.RegexOptions.IgnoreCase | System.Text.RegularExpressions.RegexOptions.CultureInvariant);

	/// <summary>
	/// Concept 07, "Heilung außerhalb des Kampfes" (A1647): whether this status turns the natural regeneration off, by its own
	/// text in the English status sheet - the Auto-heal Penalty of deep dungeon floors. A sheet that cannot be read answers no.
	/// </summary>
	internal static bool StopsRegeneration(uint statusId)
	{
		return TextHolds(_stopsRegeneration, (StatusID)statusId, NoRegenerationWording);
	}

	/// <summary>
	/// True when the status' English effect text matches the wording and does not describe a sleep; false when the
	/// sheet cannot be read. Answers are kept in the table given, failures included.
	/// </summary>
	private static bool TextHolds(System.Collections.Concurrent.ConcurrentDictionary<uint, bool> known, StatusID statusId,
		System.Text.RegularExpressions.Regex wording)
	{
		return known.GetOrAdd((uint)statusId, static (key, wording) =>
		{
			try
			{
				var sheet = Svc.Data.GetExcelSheet<Lumina.Excel.Sheets.Status>(Dalamud.Game.ClientLanguage.English);
				if (sheet == null || !sheet.TryGetRow(key, out var row))
				{
					return false;
				}

				var text = row.Description.ToString();
				return wording.IsMatch(text) && !AsleepWording.IsMatch(text);
			}
			catch (Exception)
			{
				return false;
			}
		}, wording);
	}

	/// <summary>
	/// True when the status's English text contains "KO" or "death". Among cleansable statuses those are the ones that
	/// kill their bearer when they run out (Doom, Necrosis, Throttle), so a cleanse saves a life; others that merely
	/// mention it, such as Living Dead, answer yes too. A sheet that cannot be read answers no.
	/// </summary>
	internal static bool EndsInDeath(StatusID statusId)
	{
		return _endsInDeath.GetOrAdd((uint)statusId, static key =>
		{
			try
			{
				var sheet = Svc.Data.GetExcelSheet<Lumina.Excel.Sheets.Status>(Dalamud.Game.ClientLanguage.English);
				if (sheet == null || !sheet.TryGetRow(key, out var row))
				{
					return false;
				}

				// "KO" as the game writes it, in capitals; "death" in any case.
				var text = row.Description.ToString();
				return text.Contains("KO", StringComparison.Ordinal) || text.Contains("death", StringComparison.OrdinalIgnoreCase);
			}
			catch (Exception)
			{
				return false;
			}
		});
	}

	/// <summary>
	/// Whether any of these statuses deals damage over time, by its own text in the English status sheet
	/// ("Sustaining damage over time.", "Toxins are causing damage over time.", "Sustaining lightning damage over
	/// time."). Read from the game, so every job's damage over time counts, including those no rotation flags
	/// (A295). A sheet that cannot be read answers no.
	/// </summary>
	internal static bool IsDamageOverTime(ReadOnlySpan<StatusID> statusIDs)
	{
		foreach (var id in statusIDs)
		{
			if (TextSays(_damageOverTime, id, "damage over time"))
			{
				return true;
			}
		}

		return false;
	}

	/// <summary>
	/// Whether this status heals over time, by its own text in the English status sheet ("Regenerating HP over time.",
	/// "Self and nearby party members are regenerating HP over time.") - 84 statuses of every job, the healers' and the
	/// tanks' own (xivapi, 27.10.2026; A432). A sheet that cannot be read answers no.
	/// </summary>
	internal static bool IsHealOverTime(StatusID statusId)
	{
		return TextSays(_healOverTime, statusId, "regenerating HP over time");
	}

	/// <summary>
	/// Whether this status heals over time for the heal thresholds: by its own text (<see cref="IsHealOverTime"/>), or
	/// as one of <see cref="AreaHots"/> and <see cref="SingleHots"/> - kept as the fallback for a status whose text says
	/// it another way and for a sheet that cannot be read.
	/// </summary>
	internal static bool IsAnyHealOverTime(StatusID statusId)
	{
		return IsHealOverTime(statusId) || Array.IndexOf(AreaHots, statusId) >= 0 || Array.IndexOf(SingleHots, statusId) >= 0;
	}

	/// <summary>
	/// Whether this status is a healing area on the ground, by its own text in the English status sheet ("A veil of succor
	/// is healing party members in the area.": Asylum, Sacred Soil, Collective Unconscious). The one who laid it carries
	/// it, a member standing in it does not: what heals him shows in the tick, which names this status (concept 07, "Ein
	/// laufender HoT senkt die Heilschwellen", A1521).
	/// </summary>
	internal static bool IsHealingArea(StatusID statusId)
	{
		return TextSays(_healingArea, statusId, "is healing party members");
	}

	/// <summary>
	/// How long the heal over time running longest on <paramref name="battleChara"/> lasts, from any source - the healer's,
	/// the co-healer's, a tank's own (Aurora), a ground effect's (Kerachole); <see cref="float.MaxValue"/> while an action
	/// that lays one is on its way to it, or for one without an end; 0 when none runs.
	/// </summary>
	/// <remarks>
	/// The lists alone left out Kerachole's and Celestial Opposition's regeneration and the tanks' own, and the heal
	/// thresholds treated a member under them as if nothing ticked (A442). The longest, not the earliest to end: a member
	/// keeps regenerating for as long as one still runs. A healing area counts by its ticks on the member; its caster's own
	/// status counts unless the area heals others while it leaves him out.
	/// </remarks>
	internal static float HealOverTimeLeft(this IBattleChara battleChara)
	{
		if (DataCenter.InEffectTime && DataCenter.ApplyStatus.TryGetValue(battleChara.GameObjectId, out var pending)
			&& IsAnyHealOverTime((StatusID)pending))
		{
			return float.MaxValue;
		}

		var longest = 0f;
		foreach (ref readonly var status in battleChara.GetStatuses())
		{
			if (status.StatusId != 0 && (IsHealingArea((StatusID)status.StatusId)
				? !DotOnParty.StandsOutside(battleChara.EntityId, status.StatusId)
				: IsAnyHealOverTime((StatusID)status.StatusId)))
			{
				longest = Math.Max(longest, LeftOrLasting(battleChara, in status));
			}
		}

		return Math.Max(longest, DotOnParty.HealingAreaLeft(battleChara.EntityId));
	}

	// Whether the status's own text in the English sheet holds the phrase, once per status and phrase.
	private static bool TextSays(System.Collections.Concurrent.ConcurrentDictionary<uint, bool> known, StatusID statusId, string phrase)
	{
		return known.GetOrAdd((uint)statusId, static (key, phrase) =>
		{
			try
			{
				var sheet = Svc.Data.GetExcelSheet<Lumina.Excel.Sheets.Status>(Dalamud.Game.ClientLanguage.English);
				return sheet != null && sheet.TryGetRow(key, out var row)
					&& row.Description.ToString().Contains(phrase, StringComparison.OrdinalIgnoreCase);
			}
			catch (Exception)
			{
				return false;
			}
		}, phrase);
	}

	/// <summary>
	/// Whether any of <paramref name="statusIDs"/> covers the next GCD and the one after it, the GCD in which a cast heal
	/// lands (concept 07, "Geschützte zuletzt: das Vorzeichen der Schutzprüfung").
	/// </summary>
	internal static bool OutlastsNextHeal(this IBattleChara battleChara, ReadOnlySpan<StatusID> statusIDs)
		=> battleChara.AnyOutlasts(DataCenter.GCDTime(2), statusIDs);

	/// <summary>
	/// Whether any of <paramref name="statusIDs"/> on <paramref name="battleChara"/> is still up after <paramref name="seconds"/>:
	/// the longest counts, since each protects by itself, where <see cref="StatusTime"/> names the shortest (concept 07,
	/// "Geschützte zuletzt: das Vorzeichen der Schutzprüfung", A1695). A status just being applied and one without an end count.
	/// </summary>
	internal static bool AnyOutlasts(this IBattleChara battleChara, float seconds, ReadOnlySpan<StatusID> statusIDs)
	{
		if (battleChara == null)
		{
			return false;
		}

		if (HasApplyStatus(battleChara, statusIDs))
		{
			return true;
		}

		foreach (ref readonly var status in battleChara.GetStatuses())
		{
			if (status.StatusId != 0 && ContainsId(status.StatusId, statusIDs) && LeftOrLasting(battleChara, in status) > seconds)
			{
				return true;
			}
		}

		return false;
	}

	/// <summary>
	/// Whether <paramref name="battleChara"/> stands under an <see cref="InvulnerabilityStatus"/> that is
	/// still up in <paramref name="seconds"/>.
	/// </summary>
	internal static bool InvulnerableThrough(this IBattleChara battleChara, float seconds)
	{
		return battleChara.AnyOutlasts(seconds, InvulnerabilityStatus);
	}

	/// <summary>
	/// Whether <paramref name="battleChara"/> stands under an <see cref="ImperviousStatus"/> that is
	/// still up in <paramref name="seconds"/>.
	/// </summary>
	internal static bool ImperviousThrough(this IBattleChara battleChara, float seconds)
	{
		return battleChara.AnyOutlasts(seconds, ImperviousStatus);
	}

	/// <summary>Returns the first list without the statuses of the second, in the same order.</summary>
	private static StatusID[] Without(StatusID[] list, StatusID[] removed)
	{
		List<StatusID> kept = [];
		foreach (var status in list)
		{
			if (Array.IndexOf(removed, status) < 0)
			{
				kept.Add(status);
			}
		}

		return [.. kept];
	}

	/// <summary>
	/// Whether <paramref name="battleChara"/> is inside a death-triggered window that still has room
	/// for the death to arrive - that is, <see cref="DeathTriggeredStatus"/> is up and not about to
	/// expire.
	/// <para>
	/// The clock has to be read on this list alone. <see cref="CanBeHealed"/> measures the
	/// longest status across all of <see cref="NoNeedHealingStatus"/>, so an unrelated long
	/// invulnerability on the same target would report the window as open after Living Dead has
	/// ended.
	/// </para>
	/// <para>
	/// Two GCDs of lead time, and they are measured to the *decision*, not to the heal landing:
	/// worst case the current GCD has to run out and a cast has to finish on top of it, which is two
	/// GCDs on its own, so anything shorter lands the heal after the window has already closed and
	/// the bearer is mortal again. Against Living Dead's ten seconds (ActionId.resx, action 3638:
	/// "Living Dead Duration: 10s") that is roughly half the window. The GCD itself is the player's
	/// real one - <see cref="DataCenter.DefaultGCDTotal"/> reads the recast the game reports, so
	/// spell speed shortens both the lead time and the runway it buys.
	/// </para>
	/// <para>
	/// The lead time is suspended while the death is still reachable, see
	/// <see cref="DeathStillLikely"/>. Without that, the runway is bought with the very outcome the
	/// hold exists to produce: a bearer deep enough to fall would be healed back over the line and
	/// Living Dead would lapse unused, having cost the tank his invulnerability for nothing.
	/// </para>
	/// <para>
	/// An instant heal would land immediately and make a shorter lead time safe, but which heal is
	/// about to be cast is a rotation decision that this layer cannot see, let alone enforce.
	/// </para>
	/// </summary>
	public static bool InDeathTriggerWindow(this IBattleChara battleChara)
	{
		return battleChara.HasStatus(false, DeathTriggeredStatus)
			&& (DeathStillLikely(battleChara, battleChara.GetActualHealthRatio())
				|| !battleChara.WillStatusEndGCD(DeathTriggerLeadGCDs, 0, false, DeathTriggeredStatus));
	}

	/// <summary>
	/// True while the player is under Living Dead with time left for the death to come: more than two GCDs remain, or
	/// he is low enough that it is still likely.
	/// </summary>
	public static bool PlayerInDeathTriggerWindow()
	{
		return PlayerHasStatus(false, DeathTriggeredStatus)
			&& ((Player.Object is { } player && DeathStillLikely(player, ObjectHelper.GetPlayerHealthRatio()))
				|| !PlayerWillStatusEndGCD(DeathTriggerLeadGCDs, 0, false, DeathTriggeredStatus));
	}

	/// <summary>
	/// Whether a heal from the player would be punished or wasted right now: Scalebound (1495:
	/// "unable to heal wounds via any method save mega potions"), or Shackled Healing (4564: "Use of
	/// HP-restoring actions will inflict Shackles of Penitence on those nearby") while anyone else is
	/// near. The same test the heal dispatch in CustomRotation_Ability and CustomRotation_GCD applies,
	/// including its 21 yalms; here so that a heal asked from outside that dispatch - Lux Solaris,
	/// Rekindle - obeys it too.
	/// </summary>
	internal static bool PlayerHealingPunished()
	{
		return PlayerHasStatus(false, StatusID.Scalebound)
			|| (PlayerHasStatus(false, StatusID.ShackledHealing) && DataCenter.NumberOfPartyMembersInRangeOf(21) != 1);
	}

	/// <summary>How early the death-trigger hold releases; see <see cref="InDeathTriggerWindow"/>.</summary>
	private const uint DeathTriggerLeadGCDs = 2;

	/// <summary>
	/// Concept 07, "Reinigung oder Heilung" (A573): whether this status ends only once its bearer is fully healed, by its
	/// own text in the English status sheet ("Effect dissipates once fully healed": Doom 1769 and 5473, Gradual
	/// Petrification 1628, Accretion 1604; "… upon being healed by an amount that totals your maximum HP": True Walking Dead
	/// 2303, A1396; xivapi, 23.12.2026). A sheet that cannot be read answers no.
	/// </summary>
	internal static bool EndsWhenFullyHealed(uint statusId)
	{
		return _endsWhenFullyHealed.GetOrAdd(statusId, static key =>
		{
			try
			{
				var sheet = Svc.Data.GetExcelSheet<Lumina.Excel.Sheets.Status>(Dalamud.Game.ClientLanguage.English);
				if (sheet == null || !sheet.TryGetRow(key, out var row))
				{
					return false;
				}

				var text = row.Description.ToString();
				return text.Contains("dissipates once fully healed", StringComparison.OrdinalIgnoreCase)
					|| text.Contains("dissipates upon being healed", StringComparison.OrdinalIgnoreCase);
			}
			catch (Exception)
			{
				return false;
			}
		});
	}

	private static readonly System.Collections.Concurrent.ConcurrentDictionary<uint, bool> _deathCounter = new();

	/// <summary>
	/// Concept 03, "Tödlicher Zähler" (A990): a status whose English text says the counter kills when it reaches zero -
	/// 22 rows of the sheet on 29.11.2026, Doom among them - that Esuna cannot end (<c>CanDispel</c>) and healing to full HP
	/// does not end (RSR's healing takes those, <see cref="EndsWhenFullyHealed"/>): 13 rows.
	/// </summary>
	internal static bool IsDeathCounter(uint statusId)
	{
		if (_deathCounter.TryGetValue(statusId, out var known))
		{
			return known;
		}

		// Review A1001: only a read that worked is kept - a sheet not ready or a failed read is asked again next time.
		try
		{
			var sheet = Svc.Data.GetExcelSheet<Lumina.Excel.Sheets.Status>(Dalamud.Game.ClientLanguage.English);
			if (sheet == null)
			{
				return false;
			}

			if (!sheet.TryGetRow(statusId, out var row))
			{
				return _deathCounter[statusId] = false;
			}

			var text = row.Description.ToString();
			// Review A990: a counter Esuna ends goes to the healers' cleanse; walking for it would follow any goal zone of the
			// module, the cure's or another mechanic's.
			return _deathCounter[statusId] = text.Contains("death when", StringComparison.OrdinalIgnoreCase)
				&& text.Contains("counter reaches zero", StringComparison.OrdinalIgnoreCase)
				&& !row.CanDispel && !EndsWhenFullyHealed(statusId);
		}
		catch (Exception)
		{
			return false;
		}
	}

	// A573: whether the character carries a status that ends only at full HP.
	private static bool HasStatusEndedByFullHealing(IBattleChara character)
	{
		return Carries(character, static id => EndsWhenFullyHealed(id));
	}

	/// <summary>
	/// Seconds until <paramref name="character"/> dies of a status only full HP ends - Doom 1769 and 5473, True Walking Dead -;
	/// <see cref="float.MaxValue"/> without one (concept 07, "Der letzte Ausweg", A1646).
	/// </summary>
	internal static float FullHealingDeadline(IBattleChara character)
	{
		var soonest = float.MaxValue;
		foreach (ref readonly var status in character.GetStatuses())
		{
			if (status.StatusId != 0 && status.RemainingTime > 0f && status.RemainingTime < soonest
				&& EndsWhenFullyHealed(status.StatusId) && EndsInDeath((StatusID)status.StatusId))
			{
				soonest = status.RemainingTime;
			}
		}

		return soonest;
	}

	private static ulong _playerOwnedFor;

	private static uint _playerOwnedIn;

	/// <summary>
	/// <see cref="NoteOwnedObjects"/> while RSR is off and no automatic start is set, at the pace the hostile list is built
	/// then: a familiar replaced in that time leaves its status standing, and turned on again, RSR would take a Carbuncle's
	/// Radiant Aegis for another player's and lay a second one over it (concept 03, "Vom Spieler", A1442).
	/// </summary>
	internal static void NoteOwnedObjectsWhileOff()
	{
		var now = Environment.TickCount64;
		if (now - _ownedNotedOffAt < Updaters.TargetUpdater.AutoOnTargetIntervalMs)
		{
			return;
		}

		_ownedNotedOffAt = now;
		NoteOwnedObjects();
	}

	private static long _ownedNotedOffAt;

	/// <summary>
	/// Whether <paramref name="objectId"/> is the player or an object the player owns or has owned in this area - pet,
	/// summons, companions -, read from the same ids as the "from self" test of the statuses.
	/// </summary>
	internal static bool IsPlayerOrOwned(ulong objectId, ulong playerId)
	{
		if (objectId == playerId)
		{
			return true;
		}

		if (_playerOwnedTick == long.MinValue || DataCenter.Frame != _playerOwnedTick
			|| _playerOwnedFor != playerId || _playerOwnedIn != DataCenter.TerritoryID)
		{
			NoteOwnedObjects();
		}

		return _playerOwned.Contains(objectId);
	}

	// Status lists this part reads; they read no other static at start, so no order binds them to another file (concept 24).
	private static readonly System.Collections.Concurrent.ConcurrentDictionary<uint, bool> _damageOverTime = new();

	private static readonly System.Collections.Concurrent.ConcurrentDictionary<uint, bool> _endsInDeath = new();

	private static readonly System.Collections.Concurrent.ConcurrentDictionary<uint, bool> _turnsWorse = new();

	// What happens when the status runs out or stays: "When this effect expires, you will experience a Deep Freeze."
	// (Freezing), "Will succumb to Sleep when effect expires." (Half-asleep), "If not cured, you will transform into a
	// tonberry." (Nymian Plague), "... only a matter of time before it detonates." (Aetherochemical Bomb); xivapi, 05.11.2026.
	private static readonly System.Text.RegularExpressions.Regex WorseOnExpiry = new(
		@"when (?:this )?effect expires|if not cured|before it detonates",
		System.Text.RegularExpressions.RegexOptions.IgnoreCase | System.Text.RegularExpressions.RegexOptions.CultureInvariant);

	private static readonly System.Collections.Concurrent.ConcurrentDictionary<uint, bool> _healOverTime = new();
	private static readonly System.Collections.Concurrent.ConcurrentDictionary<uint, bool> _healingArea = new();

	/// <summary>
	/// The subset of <see cref="NoNeedHealingStatus"/> under which a hit does no damage at all - the
	/// status texts read "Impervious to most attacks" (Hallowed Ground, Superbolide). Holmgang, Living
	/// Dead, Walking Dead and Undead Rebirth are not in it: under them a hit still takes HP, down to 1,
	/// so a mitigation still decides how much HP is left when they end.
	/// </summary>
	internal static StatusID[] ImperviousStatus { get; } =
	[
		StatusID.Superbolide,
		StatusID.HallowedGround,
		StatusID.HallowedGround_1302,
	];

	/// <summary>
	/// Statuses under which a heal lands for nothing at all, as opposed to merely being less urgent.
	/// A target carrying one of these is not a healing candidate: the cast would be spent and the
	/// target left exactly as it was. Mounted's own description says HP recovery is "nullified".
	/// <para>
	/// Deliberately narrower than <see cref="NoNeedHealingStatus"/>, which mixes this case in with
	/// genuine invulnerabilities. Those postpone the need for healing, they do not remove it - a
	/// Superbolide gunbreaker sits at 1 HP and needs healing more than anyone, just not this second.
	/// Only a status that nullifies healing outright belongs here; HpRecoveryDown, which merely
	/// reduces it, does not.
	/// </para>
	/// </summary>
	/// <remarks>
	/// The statuses whose description says healing does nothing, searched in the status sheet (A516):
	/// <see cref="StatusID.Mounted"/> (1420), "HP recovery and beneficial effects conferred by actions are nullified";
	/// <see cref="StatusID.TheWormsCurse"/> (1419), "HP regeneration is nullified", the tether of the Reiryu in Shinryu
	/// (Unreal) - Lux Solaris was seen to heal its bearers for 0 three times;
	/// <see cref="StatusID.PrimordialCrust"/> (1605), "all HP recovery is nullified". Mounted_1520 is "Riding atop a
	/// Rathalos" and says nothing about healing, so it is deliberately absent - a shared identifier is not evidence of a
	/// shared effect.
	/// </remarks>
	public static StatusID[] HealingIneffectiveStatus { get; } =
	[
		StatusID.Mounted,
		StatusID.TheWormsCurse,
		StatusID.PrimordialCrust,
	];
}
