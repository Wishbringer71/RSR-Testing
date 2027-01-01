using ECommons.ExcelServices;
using ECommons.DalamudServices;
using ECommons.GameHelpers;
using FFXIVClientStructs.FFXIV.Client.Game;
using FFXIVClientStructs.FFXIV.Client.Game.UI;

namespace RotationSolver.Engine.Actions;

public readonly partial struct ActionBasicInfo
{
	/// <summary>
	/// How long a status the action needs has to last from now: until the action goes off and its cast
	/// ends. A GCD is chosen ahead of time (<see cref="DataCenter.CalculatedActionAhead"/>) and goes off
	/// when the GCD rolls, so the time left on it counts; the cast time is the adjusted one, zero under
	/// Swiftcast or Dualcast.
	/// </summary>
	public readonly float NeededStatusMargin => (NeedsInstantCast ? 0f : CastTime) + (IsRealGCD ? DataCenter.DefaultGCDRemain : 0f);

	// Whether the action needs one of the statuses that take its cast time away (Verraise): with it there is no cast to
	// outlast, and Swiftcast's 10 s would never cover the 10 s cast (concept 11, A1630).
	private readonly bool NeedsInstantCast => ReferenceEquals(_action.Setting.StatusNeed, StatusHelper.SwiftcastStatus);

	/// <summary>
	/// True when nothing would keep a cast of this action from beginning now, also when it needs no cast. False while
	/// no cast may start at all, the player walks where that breaks or endangers it, by his measured walking it costs
	/// more than an instant, BossMod's limit is below it, or a landing penalty or avoidable hit comes first.
	/// </summary>
	internal bool CastCouldStartNow => !NeedsCasting(false);

	/// <summary>
	/// Whether this is an ability whose cast time fits between two GCDs (in PvE the battlehorns, 1 s). Walking that breaks it
	/// costs no GCD and leaves the ability ready, so the learned forecast of the player's walking does not hold it back
	/// (concept 03, "Zauberbeginn vor dem eigenen Gehen").
	/// </summary>
	private bool CastsBetweenGcds => !IsRealGCD && CastTime < DataCenter.DefaultGCDTotal;

	/// <summary>
	/// Whether BossMod needs the player to move before a cast of this length could end (<c>Hints.MaxCastTime</c>: "maximal
	/// time we can spend casting before we need to move"). It is set from the AI's leeway on its path by BossMod's movement
	/// module, and to zero while a knockback is pending, while casts are held, or under an instants-only cast strategy; a
	/// longer cast would be broken by the move, or, under the movement lock, hold the player past the leeway. While the
	/// player holds a movement key, BossMod's zero only reflects that key, and the movement lock decides as the player set it
	/// (concept 03, "Bewegungssperre beim Wirken und die KI von BossMod"). One trace line per episode.
	/// </summary>
	internal static bool ExceedsBossModCastLimit(float castTime, string name)
	{
		var limit = DataCenter.BMRMaxCastTime;
		if (!BossModCastLimitRefuses(castTime))
		{
			if (limit == float.MaxValue)
			{
				_tracedCastLimit = float.MaxValue;
			}

			return false;
		}

		if (_tracedCastLimit == float.MaxValue)
		{
			_tracedCastLimit = limit;
			DefenseTrace.Line($"BossMod's cast limit of {limit:F2} s holds longer casts; first held: {name}, {castTime:F2} s");
		}

		return true;
	}

	/// <summary>The test of <see cref="ExceedsBossModCastLimit"/>, without its trace line.</summary>
	private static bool BossModCastLimitRefuses(float castTime)
		=> castTime > DataCenter.BMRMaxCastTime && !DataCenter.BMRMoveRequested;

	/// <summary>
	/// True when even the rotation's shortest cast cannot start: it exceeds BossMod's cast limit, would run when a
	/// status that damages every action lands, the player walks under the movement lock into danger, an avoidable hit
	/// lands before its end, or by his measured walking it costs more than an instant. An instant GCD is due then.
	/// </summary>
	internal static bool NoCastFitsNow()
	{
		var limited = DataCenter.BMRMaxCastTime < float.MaxValue && !DataCenter.BMRMoveRequested;
		var landing = ActionPenaltyWatch.LandsOnPlayerIn() < float.MaxValue;
		var walkingLocked = !DataCenter.NoPoslock && DataCenter.IsMoving;
		var certainHit = MovementLock.CertainDodgeableWithin(float.MaxValue);
		var shortest = ShortestCastNow();
		// Concept 03, A880, A1339: every spell costs more than an instant by the player's measured leads or pauses.
		var forecast = shortest < float.MaxValue && MovementLock.LetsWalk(shortest) && MoveForecast.Refuses(shortest);
		if (!limited && !landing && !walkingLocked && certainHit is null && !forecast)
		{
			return false;
		}

		return shortest < float.MaxValue
			&& ((limited && BossModCastLimitRefuses(shortest)) || (landing && ActionPenaltyWatch.WouldMeetLanding(shortest))
				|| (walkingLocked && MovementLock.SpellLetsGo(shortest)) || (certainHit is { } hit && shortest >= hit.LandsIn)
				|| forecast);
	}

	// The game frame ShortestCastNow last answered for, and its answer: CastStartBlocked is read several times a frame.
	private static DateTime _shortestCastFrame;

	// The shortest cast time among the rotation's enabled GCDs at the player's level, as the game adjusts it now (a proc that
	// makes a spell instant takes it out); float.MaxValue when the rotation has none. Once per game frame.
	private static float ShortestCastNow()
	{
		var frame = Svc.Framework.LastUpdate;
		if (frame == _shortestCastFrame)
		{
			return _shortestCast;
		}

		_shortestCastFrame = frame;
		_shortestCast = float.MaxValue;
		var actions = DataCenter.CurrentRotation?.AllBaseActions;
		if (actions == null)
		{
			return _shortestCast;
		}

		var shortest = float.MaxValue;

		foreach (var action in actions)
		{
			if (!action.Info.IsGeneralGCD || !action.EnoughLevel || !action.IsEnabled)
			{
				continue;
			}

			var cast = action.Info.CastTime;
			if (cast > 0f && cast < shortest)
			{
				shortest = cast;
			}
		}

		_shortestCast = shortest;
		return shortest;
	}

	/// <summary>
	/// Whether no spell with a cast time may start now, whatever the spell: no-casting is commanded, a knockback runs, the
	/// player moves without the movement lock, BossMod walks him to the end of a death counter, or its AI moves or cancels. The Swiftcast-type statuses are checked by
	/// the caller (concept 03, "C6").
	/// </summary>
	internal static bool CastStartBlockedNow(bool skipCastingCheck)
		=> DataCenter.SpecialType == SpecialCommandType.NoCasting
			|| (DateTime.UtcNow > DataCenter.KnockbackStart && DateTime.UtcNow < DataCenter.KnockbackFinished)
			|| (DataCenter.NoPoslock && (DataCenter.IsMoving || DataCenter.BMRMoveRequested) && !skipCastingCheck)
			|| DataCenter.BMRForceCancelCast || DataCenter.BMRForceCancelCastAI || DataCenter.BMRIsMoving
			|| DeathCounterMove.HoldsCasts;

	/// <summary>
	/// The part of <see cref="BasicCheck"/> that refused last, as a fixed string <c>BasicCheck:&lt;part&gt;</c>, for the reason
	/// <c>CanUse</c> reports (concept 03, "Bereit, aber nicht genutzt", A855): "BasicCheck" alone covers some twenty checks,
	/// and the trace line of a cooldown that stood ready could not say which one held it. Game thread, like the check.
	/// </summary>
	internal static string BasicRefusal { get; private set; } = "BasicCheck";

	// Set at the start of BasicCheck and by each named refusal.

	/// <summary>
	/// Records which part of the basic check refused, for the reason CanUse reports, and always returns false.
	/// </summary>
	private static bool RefuseBasic(string part)
	{
		BasicRefusal = part;
		return false;
	}

	private static readonly System.Collections.Concurrent.ConcurrentDictionary<uint, bool> _ownDamageBuff = new();
	private static readonly System.Collections.Concurrent.ConcurrentDictionary<uint, DateTime> _downtimeHoldTracedUntil = new();

	/// <summary>
	/// True in combat while an own damage buff waits because a downtime BossMod predicts with its end falls into its
	/// window, or no enemy is in reach, and waiting brings more of it onto the target; attacks of its window wait too.
	/// Also true for the buff LateBuff holds until later in this GCD, without any downtime. Traces each hold.
	/// </summary>
	private bool HeldForDowntime()
	{
		if (!DataCenter.InCombat)
		{
			return false;
		}

		if (LateBuff.Held == ID)
		{
			return true;
		}

		if (!DataCenter.HasHostilesInRange && !DataCenter.IsPvP && IsOwnDamageWindow(out var lasts, out var comesBack)
			&& DowntimeHold.Waits(_action, lasts, comesBack, 0f, DataCenter.DefaultGCDTotal, DataCenter.HasHostilesInMaxRange, out var reason))
		{
			TraceHold($"reach hold: {Name} ({reason}) waits - no enemy within {DataCenter.JobRange:F0} y, "
				+ $"{(GroupBurstWatch.AnySeen ? "in a group" : "alone")}", lasts);
			return true;
		}

		var downtimeIn = DataCenter.BMRNextDowntimeIn;
		var downtimeEndIn = DataCenter.BMRNextDowntimeEndIn;
		if (downtimeIn == float.MaxValue || downtimeEndIn == float.MaxValue || downtimeEndIn <= downtimeIn)
		{
			return false;
		}

		string line;
		if (IsOwnDamageWindow(out var window, out var recast) || DowntimeHold.IsDance(_action, out window, out recast))
		{
			if (downtimeIn >= DowntimeHold.Opens(_action) + window || !DowntimeHold.Waits(_action, window, recast, downtimeIn, downtimeEndIn, false, out var why))
			{
				return false;
			}

			line = $"downtime hold: {Name} ({why}) waits - pause in {downtimeIn:F1} s for {downtimeEndIn - downtimeIn:F1} s, "
				+ $"its window is {window:F0} s, {(GroupBurstWatch.AnySeen ? "in a group" : "alone")}";
		}
		else if (DowntimeHold.WaitsWithBuff(_action, downtimeIn, downtimeEndIn))
		{
			line = $"downtime hold with the buff: {Name} waits - pause in {downtimeIn:F1} s for {downtimeEndIn - downtimeIn:F1} s";
		}
		else
		{
			return false;
		}

		TraceHold(line, downtimeEndIn);
		return true;
	}

	// One line per hold: the next one for this action only after the time the hold lasts at most.
	private void TraceHold(string line, float seconds)
	{
		var now = DateTime.UtcNow;
		if (!_downtimeHoldTracedUntil.TryGetValue(AdjustedID, out var until) || now > until)
		{
			_downtimeHoldTracedUntil[AdjustedID] = now.AddSeconds(seconds);
			DefenseTrace.Line(line);
		}
	}

	/// <summary>
	/// A buff that opens a window: it ends before its action is back. One that is kept up all the time (Storm's Eye, Darkside,
	/// Standard Finish) and a finish of a dance that already runs have none, nor has a song, whose worth is the Repertoire.
	/// </summary>
	internal bool IsOwnDamageWindow(out float window, out float recast)
	{
		recast = 0f;
		if (!IsOwnDamageBuff() || !ActionTooltip.TryStatedDuration(AdjustedID, out window))
		{
			window = 0f;
			return false;
		}

		recast = _action.Cooldown.RecastTimeOneChargeRaw;
		return window < recast && !ActionTooltip.GrantsRepertoire(AdjustedID);
	}

	// Keyed by the action and where it waits (A1034): a hold traced in the open world kept the one in a sanctuary out of the
	// trace until the next fight, so a teleport into a city after a hold outside showed no sanctuary line.
	private static readonly System.Collections.Concurrent.ConcurrentDictionary<(uint Id, bool Danger), bool> _outOfCombatHealTraced = new();

	// The pull upkeep asked for in this frame: a heal over time or a barrier on the tank walking into a pack.
	private static (uint Id, long Frame) _pullUpkeep;

	/// <summary>
	/// Lets this action pass the out-of-combat hold for the running frame. Only the healers' pull upkeep asks for it, after
	/// its own conditions - enemies around the tank, MP above the raise's reserve - are met: it costs no cooldown and no
	/// gauge, and its barrier is meant for the first hit (concept 02, "Eine Regel für alle Heiler", A1651).
	/// </summary>
	internal readonly void PullUpkeepDue() => _pullUpkeep = (AdjustedID, DataCenter.Frame);

	/// <summary>
	/// Concept 07, "Heilung außerhalb des Kampfes" (A915, A1010): out of combat the natural regeneration gives 10 % of max HP per tick, so whatever heals or protects waits
	/// for the fight - where enemies can attack, in a duty or the open world, but a heal over time cast as a GCD without a
	/// recast of its own and paid with MP or nothing, and a barrier or less damage taken while a countdown runs (before the
	/// pull); in a sanctuary (a city, an inn, a residential area: no enemy attacks there) everything. Not while a member
	/// carries damage over time or Doom, and where a status turns the regeneration off not for a heal that is a GCD without a
	/// recast of its own and costs MP (A1647), nor the pull upkeep on the tank (<see cref="PullUpkeepDue"/>), nor what lasts until it is used again; not in the Crucible, where the familiars carry their losses, and never for an
	/// action that deals damage.
	/// </summary>
	private bool OutOfCombatHealHeld()
	{
		if (DataCenter.PartyFights)
		{
			_outOfCombatHealTraced.Clear();
			return false;
		}

		var care = ActionTooltip.CareOf(AdjustedID);
		if (DataCenter.IsPvP || DataCenter.IsInCrucible || DotOnParty.AnyDot || _pullUpkeep == (AdjustedID, DataCenter.Frame) || care == ActionTooltip.CareKind.None
			|| ActionTooltip.LastsUntilReuse(AdjustedID) || ActionTooltip.TryStatedPotency(AdjustedID, out _))
		{
			return false;
		}

		var danger = !InSanctuary();
		var plainHealOverTime = danger && IsGeneralGCD && (MPNeed > 0 || _action.Action.PrimaryCostValue == 0) && GrantsHealOverTime();
		// Nothing fills the party up between two fights there; a cooldown or a gauge would be missing in the pull.
		var onlyHealingFills = danger && IsGeneralGCD && MPNeed > 0 && care == ActionTooltip.CareKind.Heal && AnyMemberWithoutRegeneration();
		var beforePull = danger && care is ActionTooltip.CareKind.Protect or ActionTooltip.CareKind.Amplify && Service.CountDownTime > 0f;
		if (plainHealOverTime || onlyHealingFills || beforePull || AnyMemberDoomed())
		{
			return false;
		}

		if (_outOfCombatHealTraced.TryAdd((AdjustedID, danger), true))
		{
			DefenseTrace.Line(danger
				? $"out-of-combat heal held: {Name} waits for the fight - natural regeneration and a heal over time cover the "
					+ "time until the next enemy"
				: $"out-of-combat heal held: {Name} waits - in a sanctuary no enemy attacks, natural regeneration fills your HP");
		}

		return true;

		// The game's flag for a sanctuary, where the rest bonus counts (FFXIVClientStructs TerritoryInfo.InSanctuary,
		// MapRangeFlag1.RestBonusEffective): no enemy attacks there.
		static unsafe bool InSanctuary()
		{
			var territory = FFXIVClientStructs.FFXIV.Client.Game.UI.TerritoryInfo.Instance();
			return territory != null && territory->InSanctuary;
		}

		static bool AnyMemberWithoutRegeneration()
		{
			foreach (var member in DataCenter.PartyMembers)
			{
				if (StatusHelper.Carries(member, StatusHelper.StopsRegeneration))
				{
					return true;
				}
			}

			return false;
		}

		static bool AnyMemberDoomed()
		{
			foreach (var member in DataCenter.PartyMembers)
			{
				if (member.DoomNeedHealing())
				{
					return true;
				}
			}

			return false;
		}
	}

	// Concept 03, "Folgeaktion auf demselben Knopf": an action that gives a status is chosen for that status. While the
	// status stands, the game can show another action of its own recast group on the same button - the second press of
	// Liturgy of the Bell, Stellar Detonation, Microcosmos, Detonator - and cooldown and status are read through that
	// adjusted id, so the action passed and the press fired the follow-up: all 39 second presses of the bell in the traces
	// of 05.-16.12.2026 came from choosing the bell again. Neither the refresh window nor a skipped status check makes
	// that press a refresh. A trait upgrade shares the recast group of the action it replaces and is left alone.
	private readonly unsafe bool IsFollowUpShown()
	{
		var setting = _action.Setting;
		if (setting.StatusProvide is not { Length: > 0 } && setting.TargetStatusProvide is not { Length: > 0 })
		{
			return false;
		}

		var adjusted = AdjustedID;
		if (adjusted == ID)
		{
			return false;
		}

		var manager = ActionManager.Instance();
		return manager != null
			&& manager->GetRecastGroup((int)ActionType.Action, ID) != manager->GetRecastGroup((int)ActionType.Action, adjusted);
	}

	// Whether the action lays a heal over time on its target, on itself or on the party, by the statuses' own texts.
	private bool GrantsHealOverTime()
	{
		return AnyHealOverTime(_action.Setting.TargetStatusProvide) || AnyHealOverTime(_action.Setting.StatusProvide);

		static bool AnyHealOverTime(StatusID[]? statuses)
		{
			if (statuses == null)
			{
				return false;
			}

			foreach (var status in statuses)
			{
				if (StatusHelper.IsAnyHealOverTime(status))
				{
					return true;
				}
			}

			return false;
		}
	}

	/// <summary>
	/// Concept 03, "Den Kampf eröffnen", pull without a countdown (A924): whether this action may go before the first GCD of a pull without a
	/// countdown - it states no damage and does not move the player; an attack or a gap closer is the pull itself.
	/// </summary>
	private bool PreparesPull()
		=> !ActionTooltip.TryStatedPotency(AdjustedID, out _) && _action.Setting.SpecialType == SpecialActionType.None;

	// A status the action gives that raises your damage, critical or direct hit rate, or the damage the target takes - by
	// its English text, as the group's raid buffs are known (K3).
	private bool IsOwnDamageBuff()
	{
		if (_ownDamageBuff.TryGetValue(AdjustedID, out var known))
		{
			return known;
		}

		var buff = GivesDamageBuff(_action.Setting) || ActionTooltip.RaisesDamage(AdjustedID);

		// A no from a text that could not be read is one of the moment: kept, the buff would count as none for the session.
		if (buff || ActionTooltip.Text(AdjustedID).Length > 0)
		{
			_ownDamageBuff[AdjustedID] = buff;
		}

		return buff;
	}

	/// <summary>
	/// Whether a status in <paramref name="setting"/> raises the damage of the one who carries it, or the damage the target takes.
	/// </summary>
	internal static bool GivesDamageBuff(ActionSetting setting)
	{
		return AnyRaises(setting.StatusProvide, false) || AnyRaises(setting.TargetStatusProvide, true);

		static bool AnyRaises(StatusID[]? statuses, bool onEnemy)
		{
			if (statuses == null)
			{
				return false;
			}

			foreach (var status in statuses)
			{
				if (onEnemy ? StatusHelper.RaisesDamageTaken(status) : StatusHelper.RaisesDamageDealt(status))
				{
					return true;
				}
			}

			return false;
		}
	}

	/// <summary>
	/// Concept 03, "Ein Gruppen-Schadensbuff wartet, bis der laufende ganz abgelaufen ist": whether a living member this action
	/// reaches carries the same damage buff from another, or is about to. The player does not carry it when he was dead or out of
	/// range as it went out, and his own copy would replace it on everyone else. By the same lead as on the player himself.
	/// </summary>
	internal readonly bool ReplacesBuffOnMember()
	{
		var setting = _action.Setting;
		if (setting.StatusFromSelf || IsRealGCD || !GivesDamageBuff(setting) || !ActionTooltip.ReachesParty(AdjustedID))
		{
			return false;
		}

		var members = DataCenter.PartyMembers;
		if (members == null)
		{
			return false;
		}

		foreach (var member in members)
		{
			if (member != null && !member.IsDead && !member.IsPlayer() && member.DistanceToPlayer() <= _action.TargetInfo.EffectRange
				&& (ArrivingStatuses.Blocks(false, member, setting.StatusProvide)
					|| !member.WillStatusEndGCD(_action.Config.StatusRefreshGcdCount, 0, false, setting.StatusProvide)))
			{
				return true;
			}
		}

		return false;
	}

	/// <summary>
	/// Returns the kinds of attack this action is: magic where the sheet or the setting says 5, the job's own for 0,
	/// breath and limit break, else physical - from range as well for a job that only shoots, for a red or blue mage's
	/// physical action beyond melee reach and for a tank's or melee's thrown attack; additional types are added. None
	/// for an action whose text states no damage.
	/// </summary>
	internal readonly AttackKinds AttackKinds
	{
		get
		{
			if (!ActionTooltip.StatesDamage(ID))
			{
				return AttackKinds.None;
			}

			var kinds = KindsOf(_action.Setting.AttackTypeOverride is { } set ? (uint)set : _action.Action.AttackType.RowId);
			foreach (var more in _action.Setting.AdditionalAttackTypes ?? [])
			{
				kinds |= KindsOf((uint)more);
			}

			// A1424: a tank's or melee's thrown attack counts as one from range, whatever his job: "Reflecting damage dealt by
			// ranged attacks" turned back a Gunbreaker's Lightning Shot and none of 95 melee hits.
			if (_action.Setting.SpecialType == SpecialActionType.MeleeRangedAttack && (kinds & AttackKinds.Physical) != AttackKinds.None)
			{
				kinds |= AttackKinds.Ranged;
			}

			// A1746: a red or blue mage's physical action of melee reach (Engagement) is no attack from range.
			if ((kinds & AttackKinds.Ranged) != AttackKinds.None && !ObjectHelper.PlayerShootsOnly && Range <= (sbyte)ActionManager.GetActionRange((uint)ActionID.HardSlashPvE))
			{
				kinds &= ~AttackKinds.Ranged;
			}

			return kinds;
		}
	}

	/// <summary>
	/// True while the game's status for the action, asked without recast and running cast, is one of the refusals in
	/// ConfigurationHelper.BadStatusAction (place, class, not learned, unmet requirement, no charges), or there is no
	/// action manager. Other refusals, such as too little MP, a status affliction or range, read as false.
	/// </summary>
	internal readonly unsafe bool RefusedByGame
	{
		get
		{
			var manager = ActionManager.Instance();
			return manager == null || Array.IndexOf(ConfigurationHelper.BadStatusAction,
				(ActionStatus)manager->GetActionStatus(ActionType.Action, AdjustedID, checkRecastActive: false, checkCastingActive: false)) >= 0;
		}
	}

	/// <summary>
	/// Maps an attack type of the game's sheet to attack kinds: magic for magic, the player's job's own kinds for
	/// unknown, darkness and limit breaks, the job's physical kinds for the rest.
	/// </summary>
	private static AttackKinds KindsOf(uint attackType)
	{
		return attackType switch
		{
			(uint)AttackType.Magic => AttackKinds.Magic,
			(uint)AttackType.Unknown or (uint)AttackType.Darkness or (uint)AttackType.LimitBreak => ObjectHelper.PlayerAttackKinds,
			_ => ObjectHelper.PlayerPhysicalKinds,
		};
	}
}
