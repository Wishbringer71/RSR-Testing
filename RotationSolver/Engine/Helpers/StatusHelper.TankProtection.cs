using Dalamud.Game;
using Dalamud.Game.ClientState.Statuses;
using ECommons.Automation;
using ECommons.DalamudServices;
using ECommons.GameFunctions;
using ECommons.GameHelpers;
using ECommons.Logging;
using System.Text.RegularExpressions;
namespace RotationSolver.Engine.Helpers;

public static partial class StatusHelper
{
	/// <summary>
	/// Whether a Walking Dead bearer is still carried by his own attacks, and if not, why.
	/// <para>
	/// Concept 09: under Walking Dead the dark knight does not fall below 1 HP from
	/// most attacks, every weaponskill or spell he lands restores HP, and only if the restored total
	/// has not reached his maximum HP when the timer runs out is he KO'd (Living Dead's effect text,
	/// ActionId.resx 3638). So at first the party trusts him to heal himself by fighting and supports
	/// him only lightly, with a HoT. Full support comes once the timer is running out, or once it is
	/// clear he will not make it in the time left - he cannot act, no enemy in reach, or an event ahead during which
	/// he cannot attack.
	/// </para>
	/// <para>
	/// Every condition comes from the game or from the fight, none from a number of its own:
	/// <list type="bullet">
	/// <item>The lead time is the Living Dead hold's, for the same reason: a full heal decided now
	/// must still land before the window closes.</item>
	/// <item>Reach is the game's range for Hard Slash, his basic weaponskill, hitbox to hitbox.</item>
	/// <item>The event is BossModReborn's next downtime. Without a module it reads as none, and an
	/// untargetable phase is seen only once it has begun, through the reach check.</item>
	/// <item>A tank limit break on the party releases too: "most attacks" leaves room for hits that
	/// do take him below 1 HP, and those are the rare raidwides that need one (concept 09).</item>
	/// <item>The course is his health since the window was first seen, carried forward over the
	/// time left. Health is net of the damage he takes, so it understates what he has restored and
	/// the release comes early rather than late. For the first GCD there is nothing to measure yet,
	/// and he is trusted, as the rule says.</item>
	/// </list>
	/// </para>
	/// </summary>
	internal static bool WalkingDeadCarriedBySelfHeal(this IBattleChara battleChara, out string why)
	{
		var id = battleChara.GameObjectId;
		if (!battleChara.HasStatus(false, StatusID.WalkingDead))
		{
			_ = WalkingDeadSeen.Remove(id);
			why = "not under Walking Dead";
			return false;
		}

		var now = DateTime.UtcNow;
		var remaining = battleChara.StatusTime(false, StatusID.WalkingDead);
		var ratio = battleChara.GetActualHealthRatio();

		// A later window reads more time left than the one on record: start over.
		if (!WalkingDeadSeen.TryGetValue(id, out var seen) || remaining > seen.Remaining)
		{
			seen = (now, ratio, remaining);
			WalkingDeadSeen[id] = seen;
		}

		if (battleChara.WillStatusEndGCD(DeathTriggerLeadGCDs, 0, false, StatusID.WalkingDead))
		{
			why = "the timer is running out - full support";
			return false;
		}

		if (IsKeptFromActing(battleChara))
		{
			why = "he cannot act - full support";
			return false;
		}

		if (!HasEnemyInWeaponskillReach(battleChara))
		{
			why = "no enemy in reach of his weaponskills - full support";
			return false;
		}

		if (DataCenter.BMRNextDowntimeIn < remaining)
		{
			why = "a downtime is announced before the timer ends - full support";
			return false;
		}

		// "Most attacks" will not lower him below 1 HP - not all. The exception is the rare raidwide
		// the party only survives with a tank's limit break (the Alexander raids, the Warrior of Light
		// trial; concept 09). Those are few, so an ordinary raidwide must
		// not release the hold - that would undo the trust the rule asks for at every one of them.
		// The mark of the rare one is the limit break itself: once a tank's limit break status is up
		// on the party, the hit it was used for is coming, and at 1 HP he would stand in front of it
		// unprotected. Read from the party's statuses, so it needs no BossModReborn.
		if (AnyPartyMemberHasStatus(false, TankLimitBreakStatus))
		{
			why = "a tank limit break is up - full support before the hit it was used for";
			return false;
		}

		var span = (float)(now - seen.At).TotalSeconds;
		if (span < DataCenter.DefaultGCDTotal)
		{
			why = "just started, nothing to measure yet - HoT only";
			return true;
		}

		var projected = ratio + ((ratio - seen.Ratio) / span * remaining);
		if (projected < 1f)
		{
			why = $"his own course reaches {projected:P0} by the end - full support";
			return false;
		}

		why = $"carried by his own attacks, course {projected:P0} - HoT only";
		return true;
	}

	// Reach is the game's range for Hard Slash, his basic weaponskill, hitbox to hitbox.
	private static bool HasEnemyInWeaponskillReach(IBattleChara darkKnight)
	{
		var reach = FFXIVClientStructs.FFXIV.Client.Game.ActionManager.GetActionRange((uint)ActionID.HardSlashPvE);
		foreach (var hostile in DataCenter.AllHostileTargets)
		{
			if (hostile != null && ObjectHelper.EdgeDistance(darkKnight, hostile) <= reach)
			{
				return true;
			}
		}

		return false;
	}

	// The length of Walking Dead by Living Dead's effect text ("Walking Dead Duration: 10s", action 3638); until it is up
	// the game reports none.
	private const float WalkingDeadSeconds = 10f;

	private static string _walkingDeadInsecure = string.Empty;

	/// <summary>
	/// Whether the healing Walking Dead asks of <paramref name="darkKnight"/> - his maximum HP within its ten seconds - is
	/// secured, so that the death his Living Dead waits for may come (concept 09, "Die Living-Dead-Rückhaltung", case 1b,
	/// A1324): he carries himself, and a healer stands ready behind him.
	/// <para>He carries himself while he can act, an enemy is in reach of his weaponskills and no downtime is announced
	/// before Walking Dead can end. Measured over three of them, each weaponskill or spell gave 28 to 30 % of his maximum HP
	/// per enemy hit, 42 to 49 % on a critical hit, and four GCDs fit in the time. The healer has to live, stand in reach of
	/// a single heal and be able to act: he takes over when the dark knight cannot hit any more.</para>
	/// </summary>
	internal static bool WalkingDeadIsSecured(IBattleChara darkKnight)
	{
		var why = WalkingDeadRisk(darkKnight);
		if (why != _walkingDeadInsecure)
		{
			_walkingDeadInsecure = why;
			DefenseTrace.Line(why.Length == 0
				? "living dead: healing held back, he carries himself and a healer stands ready"
				: $"living dead: healing goes on, {why}");
		}

		return why.Length == 0;
	}

	/// <summary>What leaves the healing of <see cref="WalkingDeadIsSecured"/> open; empty when it is secured.</summary>
	internal static string WalkingDeadRisk(IBattleChara darkKnight)
	{
		return !HasEnemyInWeaponskillReach(darkKnight)
			? "no enemy in reach of his weaponskills"
			: IsKeptFromActing(darkKnight)
			? "he cannot act"
			: DataCenter.BMRNextDowntimeIn < LivingDeadLeft(darkKnight) + WalkingDeadSeconds
			? "a downtime is announced before Walking Dead could end"
			: !HasHealerReadyFor(darkKnight)
			? "no healer in reach who can act"
			: string.Empty;
	}

	// Not pressed yet, all of it lies ahead: the plan asks before it draws Living Dead.
	private static float LivingDeadLeft(IBattleChara darkKnight)
	{
		return darkKnight.HasStatus(false, DeathTriggeredStatus)
			? darkKnight.StatusTime(false, DeathTriggeredStatus)
			: DefensiveValues.DurationOf((uint)ActionID.LivingDeadPvE);
	}

	/// <summary>
	/// True when a living healer of the party, the player included, stands within Cure range of the member and can act;
	/// the player does not count while his healing is punished.
	/// </summary>
	private static bool HasHealerReadyFor(IBattleChara member)
	{
		var reach = FFXIVClientStructs.FFXIV.Client.Game.ActionManager.GetActionRange((uint)ActionID.CurePvE);
		foreach (var healer in DataCenter.PartyMembers)
		{
			if (healer != null && !healer.IsDead && healer.IsJobCategory(JobRole.Healer)
				&& ObjectHelper.EdgeDistance(healer, member) <= reach
				&& !IsKeptFromActing(healer)
				&& !(healer.IsPlayer() && PlayerHealingPunished()))
			{
				return true;
			}
		}

		return false;
	}

	/// <summary>True when the character carries a status that locks its actions, however long it lasts.</summary>
	private static bool IsKeptFromActing(IBattleChara member)
	{
		foreach (ref readonly var status in member.GetStatuses())
		{
			if (LocksActions(status, 0f))
			{
				return true;
			}
		}

		return false;
	}

	/// <summary>When each bearer's Walking Dead was first seen, with his health and the time left then.</summary>
	private static readonly Dictionary<ulong, (DateTime At, float Ratio, float Remaining)> WalkingDeadSeen = [];

	/// <summary>
	/// Is the fall to zero still the likely continuation for a bearer at this health?
	///
	/// The lead time above buys the heal enough runway to land, and it pays for that with the one
	/// thing the hold exists to protect: it can cancel a death that would still have arrived inside
	/// the window. That price is only acceptable where the death was not coming anyway, and the
	/// requirement is exactly that - the lead time must never heal the bearer out of a death
	/// they were going to reach.
	///
	/// So the lead time is suspended while the bearer stands at or below
	/// <c>HealthForDyingTanks</c>: that is the tree's own expression of "this tank is about to fall"
	/// - the value at which the tank rotations fire the invulnerability in the first place - and at
	/// that depth under a running stream the zero arrives before the window closes. Above it the
	/// death is not coming, the buff is going to lapse unused, and the heal should be under way
	/// before the bearer is mortal again.
	///
	/// Nothing is lost in the suspended case: once Living Dead does lapse, the hold is gone with it
	/// and the bearer is an ordinary heal target again. What he cannot do is be healed over the
	/// threshold while the trigger is still reachable.
	/// </summary>
	/// <remarks>
	/// Below that value the lead time still releases once nothing can bring the zero any more (concept 09, "Grenzen der
	/// Living-Dead-Regel", A1325): no enemy attacks him, none casts at the party's area, and BossModReborn announces no
	/// raidwide before Living Dead ends. Held on, the heal would start with the lapse and land up to two GCDs later.
	/// </remarks>
	private static bool DeathStillLikely(IBattleChara bearer, float healthRatio)
	{
		return Service.Config != null && healthRatio <= Service.Config.HealthForDyingTanks
			&& (TankSwapWatch.AnyAttacking(bearer) || DataCenter.IsHostileCastingAOE
				|| DataCenter.BMRNextRaidwideIn <= bearer.StatusTime(false, DeathTriggeredStatus));
	}

	private static HashSet<uint>? _amnesiaIds;

	private static readonly Dictionary<uint, bool> _unableToExecuteActions = [];
	private static readonly object _unableGate = new();
	private static readonly Regex UnableWording = new("unable to execute actions", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

	/// <summary>
	/// Whether the status's own effect text in the client's English sheet says the bearer is "unable to execute actions",
	/// whatever language the client shows: Out of the Action without the LockActions flag, Fetters 3755, Bonds of Loathing
	/// and twelve transformations (Toad, Imp, Piggy ...), 17 rows without the flag (concept 03, A971). False when the sheet
	/// cannot be read.
	/// </summary>
	internal static bool UnableToExecuteActions(uint statusId)
	{
		lock (_unableGate)
		{
			if (_unableToExecuteActions.TryGetValue(statusId, out var known))
			{
				return known;
			}

			var result = false;
			try
			{
				var sheet = Svc.Data.GetExcelSheet<Lumina.Excel.Sheets.Status>(ClientLanguage.English);
				result = sheet != null && sheet.TryGetRow(statusId, out var row) && UnableWording.IsMatch(row.Description.ToString());
			}
			catch (Exception)
			{
				// A sheet that cannot be read answers nothing; the LockActions flag still holds.
				result = false;
			}

			_unableToExecuteActions[statusId] = result;
			return result;
		}
	}

	/// <summary>
	/// Whether the player can use no ability right now, and for how much longer: a status that holds every action as
	/// <see cref="LocksActions"/> reads it - LockActions in the client's status sheet (a stun, sleep, petrification and some
	/// 260 others), Out of the Action, or "unable to execute actions" in the English effect text (A971) -, or Amnesia, which
	/// blocks every ability without that flag ("Unable to use abilities"; rows 5, 1092 and 4210, recognised by the
	/// generator's names from the English sheet, so the client language does not matter).
	/// <paramref name="rest"/> is the longest remaining time among them, 0 when none names an end. Recognition
	/// only: the readers decide (concept 09, "Spielerweite Sperre und Frist").
	/// </summary>
	internal static bool PlayerAbilitiesLocked(out float rest)
	{
		rest = 0f;
		_amnesiaIds ??= IdsByNamePrefix("Amnesia");
		var locked = false;
		foreach (ref readonly var status in Player.Object.GetStatuses())
		{
			if (status.StatusId == 0)
			{
				continue;
			}

			if (_amnesiaIds.Contains(status.StatusId) || LocksActions(status, -1f))
			{
				locked = true;
				rest = Math.Max(rest, status.RemainingTime);
			}
		}

		return locked;
	}

	private static HashSet<uint>? _vulnerabilityUpIds;

	/// <summary>
	/// The game's "damage taken is increased" debuffs, recognised by the names the generator gives them
	/// from the status sheet (Vulnerability Up, Physical and Magic Vulnerability Up) rather than by a
	/// hand-kept id list. The names are the English sheet names, so the client language does not matter.
	/// </summary>
	internal static bool IsVulnerabilityUp(uint statusId)
	{
		_vulnerabilityUpIds ??= IdsByNamePrefix("VulnerabilityUp", "PhysicalVulnerabilityUp", "MagicVulnerabilityUp");
		return _vulnerabilityUpIds.Contains(statusId);
	}

	private static HashSet<uint>? _resistanceDownIds;

	// Resistance downs a tankbuster laid on a tank in this area, and the area they were seen in.
	private static readonly HashSet<uint> _tankbusterResistanceDown = [];
	private static uint _tankbusterResistanceDownIn;

	/// <summary>
	/// Notes the resistance downs among <paramref name="applied"/>, the statuses a tankbuster laid on a tank. Some bosses ask
	/// for a tank swap with one instead of a vulnerability; those of ordinary enemies' areas say nothing about the next
	/// tankbuster and stay out (concept 09, "Die Resistenzsenkung als Wechselzeichen", A1379).
	/// </summary>
	internal static void NoteTankbusterStatuses(List<uint> applied)
	{
		if (_tankbusterResistanceDownIn != DataCenter.TerritoryID)
		{
			_tankbusterResistanceDown.Clear();
			_tankbusterResistanceDownIn = DataCenter.TerritoryID;
		}

		_resistanceDownIds ??= IdsByName(static name => name.Contains("ResistanceDown", StringComparison.Ordinal));
		for (var i = 0; i < applied.Count; i++)
		{
			if (_resistanceDownIds.Contains(applied[i]))
			{
				_ = _tankbusterResistanceDown.Add(applied[i]);
			}
		}
	}

	/// <summary>
	/// Whether a status makes the next tankbuster hit harder: a vulnerability, or a resistance down a tankbuster laid in this
	/// area (<see cref="NoteTankbusterStatuses"/>).
	/// </summary>
	internal static bool IsTankbusterVulnerability(uint statusId)
	{
		return IsVulnerabilityUp(statusId)
			|| (_tankbusterResistanceDownIn == DataCenter.TerritoryID && _tankbusterResistanceDown.Contains(statusId));
	}

	private static HashSet<uint> IdsByNamePrefix(params string[] prefixes)
	{
		return IdsByName(name => Array.Exists(prefixes, prefix => name.StartsWith(prefix, StringComparison.Ordinal)));
	}

	/// <summary>
	/// Returns the ids of all statuses whose English identifier in the code meets the condition; it looks at the names,
	/// not at the game's sheet.
	/// </summary>
	private static HashSet<uint> IdsByName(Func<string, bool> wanted)
	{
		HashSet<uint> ids = [];
		foreach (var value in Enum.GetValues<StatusID>())
		{
			if (wanted(value.ToString()))
			{
				_ = ids.Add((uint)value);
			}
		}

		return ids;
	}

	/// <summary>Whether <paramref name="battleChara"/> carries any vulnerability debuff.</summary>
	internal static bool CarriesVulnerabilityUp(this IBattleChara battleChara)
	{
		return Carries(battleChara, IsVulnerabilityUp);
	}

	/// <summary>Whether <paramref name="battleChara"/> carries what makes the next tankbuster hit harder.</summary>
	internal static bool CarriesTankbusterVulnerability(this IBattleChara battleChara)
	{
		return Carries(battleChara, IsTankbusterVulnerability);
	}

	/// <summary>
	/// Seconds the longest status that makes the next tankbuster hit harder (<see cref="IsTankbusterVulnerability"/>) still
	/// runs on <paramref name="battleChara"/>: 0 without one, <see cref="float.MaxValue"/> for one that names no end.
	/// </summary>
	internal static float TankbusterVulnerabilityRemaining(this IBattleChara battleChara)
	{
		var longest = 0f;
		foreach (ref readonly var status in battleChara.GetStatuses())
		{
			if (status.StatusId == 0 || !IsTankbusterVulnerability(status.StatusId))
			{
				continue;
			}

			longest = Math.Max(longest, LeftOrLasting(battleChara, in status));
		}

		return longest;
	}

	private static HashSet<uint>? _damageUpIds;

	/// <summary>
	/// The game's "damage dealt is increased" statuses - Damage Up, Physical and Magic Damage Up - by the
	/// generator's names from the status sheet, as <see cref="IsVulnerabilityUp"/> does for the debuffs.
	/// </summary>
	internal static bool IsDamageUp(uint statusId)
	{
		_damageUpIds ??= IdsByNamePrefix("DamageUp", "PhysicalDamageUp", "MagicDamageUp");
		return _damageUpIds.Contains(statusId);
	}

	/// <summary>Whether <paramref name="battleChara"/> carries any damage-up status.</summary>
	internal static bool CarriesDamageUp(this IBattleChara battleChara)
	{
		return Carries(battleChara, IsDamageUp);
	}

	// Status lists this part reads; they read no other static at start, so no order binds them to another file (concept 24).
	/// <summary>
	/// Every status the game data lists under the name Reprisal with the same effect text. Which of
	/// them the role action applies at a given level is not verifiable from the data alone, so every
	/// Reprisal check looks for any of them.
	/// <para>
	/// <c>Reprisal_2101</c> is scoped to PLD WAR DRK GNB rather than to the shared role, which is the
	/// signature of the form a trait upgrades into - Enhanced Reprisal at level 98 extends the
	/// duration to 15s. It leaves the reduction at 10%: an earlier version of this note claimed 15%
	/// without naming a source, and the Lodestone entry says otherwise. Its absence made every reader of this list blind to
	/// the version an end-game tank actually applies: <c>ReprisalPvE</c> carries this list as
	/// <c>TargetStatusProvide</c>, so the guard against re-applying it never saw the debuff, and the
	/// mitigation surveys that read it counted a reprised pull as unmitigated.
	/// </para>
	/// <para>
	/// Kept out: no id under this name carries a different effect text, so the list is complete as
	/// long as no new one appears. <c>.github/scripts/audit/scan14.py</c> reports one that does.
	/// </para>
	/// </summary>
	public static StatusID[] ReprisalStatus { get; } =
	[
		StatusID.Reprisal,
		StatusID.Reprisal_1193,
		StatusID.Reprisal_2101,
	];

	/// <summary>The four tanks' level 3 limit breaks (Status.resx: "Damage taken is reduced").</summary>
	private static readonly StatusID[] TankLimitBreakStatus =
	[
		StatusID.LastBastion,
		StatusID.LandWaker,
		StatusID.DarkForce,
		StatusID.GunmetalSoul,
	];
}
