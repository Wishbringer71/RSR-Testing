using ECommons.ExcelServices;
using ECommons.Logging;
namespace RotationSolver.Rotations;

public partial class CustomRotation
{
	// The probe of the downtime heal (concept 07, "Die Füllheilung"): a line per heal with its target, the target's
	// forecast health and the line, so an upload shows each one - the Praetorium case had to be read from ACT.
	// The GCD path asks every frame until the heal goes out; one line per action and target within a GCD.
	/// <summary>
	/// Remembers the downtime heal just asked for, so that IsDowntimeHeal knows its cast, and returns act unchanged.
	/// Writes a trace line with target, the target's forecast health and the line, once per action and target within a
	/// GCD, as the GCD path asks every frame until the heal goes out.
	/// </summary>
	private static IAction? TraceDowntimeHeal(IAction? act, float line)
	{
		var target = (act as IBaseAction)?.Target.Target;
		var key = (act?.ID ?? 0u, target?.GameObjectId ?? 0ul);
		var now = DateTime.UtcNow;
		_downtimeHealAsked = ((act as IBaseAction)?.AdjustedID ?? key.Item1, key.Item2, now);
		if (key != _downtimeHealTraced || (now - _downtimeHealTracedAt).TotalSeconds >= DataCenter.DefaultGCDTotal)
		{
			_downtimeHealTraced = key;
			_downtimeHealTracedAt = now;
			var health = target?.GetForecastHealthRatio(false);
			DefenseTrace.Line($"downtime heal -> {act?.Name ?? "?"} #{key.Item1}"
				+ (target != null ? $" on {target.Name.TextValue} at {health:P0}" : string.Empty)
				+ $", line {line:P0}");
		}

		return act;
	}

	private static (uint Action, ulong Target) _downtimeHealTraced;
	private static (uint Action, ulong Target, DateTime At) _downtimeHealAsked;

	/// <summary>
	/// Whether the cast that just began is the downtime heal asked for within the last GCD: its target is judged by the
	/// downtime heal's own line as well (concept 07, "Einen Heilzauber abbrechen, den andere überflüssig gemacht haben", A1406).
	/// </summary>
	internal static bool IsDowntimeHeal(uint castActionId, ulong target)
		=> _downtimeHealAsked.Action == castActionId && _downtimeHealAsked.Target == target
			&& (DateTime.UtcNow - _downtimeHealAsked.At).TotalSeconds < DataCenter.DefaultGCDTotal;

	private static (uint Action, ulong Target) _forecastHealTraced;
	private static DateTime _forecastHealTracedAt;

	// Concept 07, "Heilungen über der Schwelle" (E11, A1206): a heal spell the threshold path casts on a target - or, for an
	// area heal, a party - that stands at or above the spell's threshold went out only because the forecast reads it under
	// it at landing. One line per action and target within a GCD, with health, forecast and the correction factor, so an
	// upload shows each heal the forecast alone called for.
	private static IAction? TraceForecastHeal(IAction? act, bool area)
	{
		var target = (act as IBaseAction)?.Target.Target;
		float health, forecast, threshold;
		float? factor = null;
		if (area)
		{
			health = DataCenter.PartyMembersAverHP;
			DataCenter.ComputeForecastAreaStats(false, out forecast, out _, out _, out _);
			threshold = Service.Config.HealthAreaSpell;
		}
		else
		{
			if (target == null)
			{
				return act;
			}

			health = target.GetHealthRatio();
			forecast = target.GetForecastHealthRatio(false);
			threshold = Service.Config.HealthSingleSpell;
			factor = target.GetTtkBias();
		}

		if (health < threshold)
		{
			return act;
		}

		var key = (act?.ID ?? 0u, area ? 0ul : target!.GameObjectId);
		var now = DateTime.UtcNow;
		if (key == _forecastHealTraced && (now - _forecastHealTracedAt).TotalSeconds < DataCenter.DefaultGCDTotal)
		{
			return act;
		}

		_forecastHealTraced = key;
		_forecastHealTracedAt = now;
		DefenseTrace.Line($"heal on forecast -> {act?.Name ?? "?"} #{key.Item1}"
			+ (area ? $", party at {health:P0}" : $" on {target!.Name.TextValue} at {health:P0}")
			+ $", forecast {forecast:P0}, threshold {threshold:P0}"
			+ (factor is { } f ? $", factor {f:0.00}" : string.Empty));
		return act;
	}

	/// <summary>
	/// Concept 07, "Der Heil-GCD für ein Mitglied der kritischen Klasse" (A929): with a member in the critical class the heal
	/// path first asks the rotation's area and single heal GCDs for a heal that reaches such a member - Regen, which picks
	/// among members without Regen, went to two others while the tank stood at 0 % forecast. What goes stays the rotation's
	/// choice; only the target is given. Without one that reaches the member, the heal path runs as before.
	/// </summary>
	private bool CriticalHealGcd(out IAction? act)
	{
		act = null;
		var single = DataCenter.CommandStatus.HasFlag(AutoStatus.HealSingleSpell)
			|| (DataCenter.AutoStatus.HasFlag(AutoStatus.HealSingleSpell) && CanHealSingleSpell);
		var area = DataCenter.CommandStatus.HasFlag(AutoStatus.HealAreaSpell)
			|| (DataCenter.AutoStatus.HasFlag(AutoStatus.HealAreaSpell) && CanHealAreaSpell);
		if ((!single && !area) || !CanCastHeals || CollectCriticalMembers() == 0)
		{
			return false;
		}

		// A heal the player ordered goes; one chosen here leaves a running Swiftcast to the raise.
		var swiftHeld = !DataCenter.CommandStatus.HasFlag(AutoStatus.HealSingleSpell)
			&& !DataCenter.CommandStatus.HasFlag(AutoStatus.HealAreaSpell) && RunningSwiftHeldForRaise(true);

		IBaseAction.CriticalHealTargets = _criticalMembers;
		IBaseAction.AutoHealCheck = true;
		try
		{
			if ((area && (ActiveDutyRotation?.HealAreaGCD(out act) == true || (!swiftHeld && HealAreaGCD(out act))))
				|| (single && (ActiveDutyRotation?.HealSingleGCD(out act) == true || (!swiftHeld && HealSingleGCD(out act)))))
			{
				TraceCriticalHealGcd(act);
				return true;
			}

			// The healers hold their heals back for the raise a running Swiftcast goes to. One without a cast time leaves it
			// to the raise, which follows while the Swiftcast still reaches the GCD after this one (concept 11, A1610).
			if (DataCenter.Role == JobRole.Healer && HasSwift && MergedStatus.HasFlag(AutoStatus.Raise)
				&& StatusHelper.PlayerStatusTime(true, StatusHelper.SwiftcastStatus) > WeaponRemain + WeaponTotal)
			{
				IBaseAction.InstantHealOnly = true;
				if ((area && HealAreaGCD(out act)) || (single && HealSingleGCD(out act)))
				{
					TraceCriticalHealGcd(act, " beside the Swiftcast kept for the raise");
					return true;
				}
			}
		}
		finally
		{
			IBaseAction.InstantHealOnly = false;
			IBaseAction.CriticalHealTargets = null;
			IBaseAction.AutoHealCheck = false;
		}

		act = null;
		return false;
	}

	private static (uint Action, ulong Target) _criticalHealTraced;
	private static DateTime _criticalHealTracedAt;

	// One line per heal and target within a GCD; the path asks every frame until the heal goes out.
	private static void TraceCriticalHealGcd(IAction? act, string beside = "")
	{
		var target = (act as IBaseAction)?.Target.Target;
		var key = (act?.ID ?? 0u, target?.GameObjectId ?? 0ul);
		var now = DateTime.UtcNow;
		if (key == _criticalHealTraced && (now - _criticalHealTracedAt).TotalSeconds < DataCenter.DefaultGCDTotal)
		{
			return;
		}

		_criticalHealTraced = key;
		_criticalHealTracedAt = now;
		// The critical member's health now and the correction factor beside the forecast: a forecast far under the health
		// with the factor at its limit is the forecast after one large hit (concept 07, "Heilungen über der Schwelle").
		var critical = _criticalMembers.Count > 0 ? _criticalMembers[0] : null;
		DefenseTrace.Line($"critical heal GCD{beside} -> {act?.Name ?? "?"} #{key.Item1}"
			+ (target != null ? $" on {target.Name.TextValue} at {target.GetActualHealthRatio():P0}" : string.Empty)
			+ (critical != null ? $", critical {critical.Name.TextValue} (now {critical.GetActualHealthRatio():P0}, factor "
				+ $"{critical.GetTtkBias():0.00}) at {critical.GetForecastEffectiveHpPercent()}% forecast" : string.Empty));
	}

	private static bool CanCastHeals => !StatusHelper.PlayerHealingPunished();

	/// <summary>
	/// The GCD heal of a raiser who is no healer waits while the running Swiftcast or Dualcast goes to a raise that would
	/// be chosen now (concept 11, "Zustand von Spontaneität", A1279); the healers carry their own lock with their own
	/// option. A Red Mage gets Dualcast back with the next spell, so a member about to die is healed first, and a figure
	/// only healing defeats is healed ahead of its deadline.
	/// </summary>
	/// <param name="critical">Whether the heal is for a member in the critical class.</param>
	private bool RunningSwiftHeldForRaise(bool critical)
	{
		if (DataCenter.Role == JobRole.Healer || Raise == null || !(HasSwift || IsLastAction(ActionID.SwiftcastPvE)) || !RunningSwiftGoesToRaise
			|| (critical && DataCenter.Job == Job.RDM) || HealToDefeat.CallsForNonHealer)
		{
			return false;
		}

		// Whether the rotation would raise now: it may hold the raise back in its burst, and then the heal is free.
		return RaiseThatGoes() != null;
	}

	/// <summary>
	/// Is the rotation still going to spend Swiftcast on the raise?
	///
	/// Not <c>SwiftcastPvE.Cooldown.IsCoolingDown</c>, which answers a different question and leaves
	/// the hard cast branches a state they cannot get out of. For a healer this rotation
	/// spends Swiftcast on the raise path alone - the two other triggers in CustomRotation_Ability
	/// are gated on JobRole.RangedMagical - so with RaisePlayerBySwift off it is never spent, never
	/// enters recovery, the hard cast branch would never fire, and nobody would be raised at all. The setting
	/// only promises not to spend Swiftcast on raises, not to stop raising.
	///
	/// With the setting on, `!SwiftcastComingForRaise` equals `IsCoolingDown` in every
	/// combination; it differs only for setting-off with Swiftcast ready, which is exactly the
	/// state in which that question raises nobody.
	///
	/// <c>EnoughLevel</c> closes the same hole one level down. <c>IsCoolingDown</c> reads the recast
	/// timer (<see cref="ActionIdHelper.IsCoolingDown"/>), and an action the player cannot cast at
	/// all has no timer running - so a raiser below Swiftcast's level, or synced under it in older
	/// content, reads as "Swiftcast is ready" forever. With the setting on that would shut every hard cast
	/// branch while the Swiftcast path itself fails on CanUse, and nobody would be raised by either.
	/// Raise comes well before Swiftcast, so the gap is a real span of levels rather than a corner
	/// case. At full level EnoughLevel is true and nothing changes. The same holds for a Swiftcast switched off (A1540).
	/// </summary>
	private bool SwiftcastComingForRaise =>
		Service.Config.RaisePlayerBySwift
		&& SwiftcastPvE.EnoughLevel && SwiftcastPvE.IsEnabled
		&& !SwiftcastPvE.Cooldown.IsCoolingDown;

	/// <summary>
	/// For the two modes that promise "cooldown is higher than raise cast time": is starting the
	/// hard cast now better than waiting for Swiftcast?
	///
	/// It is when the rotation is not spending Swiftcast on raises at all, when Swiftcast is not
	/// available to this player in the first place (same reason as in
	/// <see cref="SwiftcastComingForRaise"/>), or when the wait is longer than the cast itself.
	/// This cannot simply read <c>!SwiftcastComingForRaise</c>: that is true for any running
	/// cooldown and would drop the very comparison these two modes exist for.
	///
	/// It lives here rather than four times in the dispatch because the four copies are the same
	/// decision - the previous gap was in all four of them at once.
	/// </summary>
	private bool HardCastBeatsWaitingForSwiftcast =>
		!Service.Config.RaisePlayerBySwift
		|| !SwiftcastPvE.EnoughLevel || !SwiftcastPvE.IsEnabled
		|| (SwiftcastPvE.Cooldown.IsCoolingDown && Raise != null
			&& Raise.Info.CastTime < SwiftcastPvE.Cooldown.RecastTimeRemainOneCharge);

	/// <summary>
	/// Whether "Hard-cast raise" lets a raise go without Swiftcast now. The two "only healer" modes are the two others plus
	/// "the other healers are dead"; the plain one inherits the Swiftcast reservation of HardCastNormal - every mode's text
	/// starts "Raise while Swiftcast is on cooldown".
	/// </summary>
	private bool MayHardCastRaise => Service.Config.HardCastRaiseType switch
	{
		HardCastRaiseType.HardCastNormal => !SwiftcastComingForRaise,
		HardCastRaiseType.HardCastSwiftCooldown => HardCastBeatsWaitingForSwiftcast,
		HardCastRaiseType.HardCastOnlyHealer => !SwiftcastComingForRaise && !AnyOtherLivingRaiser(),
		HardCastRaiseType.HardCastOnlyHealerSwiftCooldown => HardCastBeatsWaitingForSwiftcast && !AnyOtherLivingRaiser(),
		_ => false,
	};

	/// <summary>
	/// Returns whether a raise can follow, for what is spent ahead of it, as Thin Air: Swiftcast runs and goes to it,
	/// Swiftcast is ready for it, or it may be cast without, standing. Does not check that there is a member to raise;
	/// the caller does.
	/// </summary>
	private protected bool RaiseFollows => HasSwift
		? RunningSwiftGoesToRaise
		: SwiftcastComingForRaise || (MayHardCastRaise && !IsMoving);

	/// <summary>
	/// Whether <paramref name="ability"/>, spent for a raise that follows, leaves the raise its time (concept 11, "Thin Air vor
	/// der Wiederbelebung, wo es ihr keine Zeit nimmt", A1617): Swiftcast is out already or not wanted, or both still go
	/// before the GCD.
	/// </summary>
	private protected bool LeavesRaiseItsTime(IBaseAction ability) => HasSwift || IsLastAction(ActionID.SwiftcastPvE)
		|| !SwiftcastComingForRaise || WeaponRemain > ActionHelper.AbilityWindowFor(ability.AdjustedID)
			+ ActionHelper.AbilityWindowFor((uint)ActionID.SwiftcastPvE);

	/// <summary>
	/// Whether the raise lets <paramref name="nextGCD"/> go first: a heal that saves a life, unless "raise first" or the
	/// player's own raise command keeps the raise ahead (concept 11, A1368). Swiftcast waits for it, and so does what the
	/// next spell would spend.
	/// </summary>
	private protected static bool RaiseYieldsTo(IAction nextGCD) => !Service.Config.RaisePlayerFirst
		&& !DataCenter.CommandStatus.HasFlag(AutoStatus.Raise) && SavesALife(nextGCD);

	/// <summary>
	/// Whether a raise takes the Swiftcast or Dualcast already running. With "Raise with Swiftcast or Dualcast" on, always.
	/// Off, the setting's text holds and the next spells spend it - until it would run out unused: when the next GCD is
	/// its last chance, it goes into the raise: what would be wasted is used first, as the
	/// bell and Lux Solaris are used before they run out (A504).
	/// </summary>
	protected bool RunningSwiftGoesToRaise => Service.Config.RaisePlayerBySwift
		|| (HasSwift && StatusHelper.PlayerStatusTime(true, StatusHelper.SwiftcastStatus) < WeaponRemain + WeaponTotal);

	/// <summary>
	/// A heal over time on a party member whom an enemy's damage over time, with the announced hits of known size, takes below the
	/// single-heal threshold before a heal over time laid now would run out (concept 08, "Schaden über Zeit: HoT gegen DoT", A432). Healers only, with the job's own heals over time
	/// (<see cref="HotAgainstDotByJob"/>); who needs one, and the measurement behind it, is DotOnParty's.
	/// </summary>
	private bool HotAgainstDot(out IAction? act)
	{
		act = null;
		// The master switch and the heal stop of the automatic heals hold here as for the heal flags (StateUpdater).
		return Service.Config.HotAgainstDot && Service.Config.AutoHeal && !DataCenter.IsPvP && DataCenter.InCombat
			&& DataCenter.Role == JobRole.Healer && !DataCenter.IsTyrantCastingSpecialIndicator() && DotOnParty.AnyDot
			&& HotAgainstDotByJob(out act);
	}

	/// <summary>
	/// Whether the job's heal over time for the party answers a damage over time borne by <paramref name="bearers"/> members
	/// for <paramref name="left"/> more seconds, so that the healer does not cleanse them one by one (concept 07, "Wann der
	/// Gruppen-HoT des Jobs die Reinigung ersetzt", A565, A1371).
	/// </summary>
	internal virtual bool GroupHealOverTimeAnswers(int bearers, float left) => false;

	/// <summary>
	/// A GCD heal over time answers while RSR casts it against a damage over time (<see cref="HotAgainstDot"/>), and takes
	/// fewer GCDs than the cleanses: one for each of its own durations the damage still runs, against one per bearer. At the
	/// same number the cleanses win, which take all of the damage for less MP (A1643).
	/// </summary>
	private protected bool GcdHotAnswers(IBaseAction hot, int bearers, float left)
	{
		return hot.EnoughLevel && hot.IsEnabled && Service.Config.HotAgainstDot && Service.Config.AutoHeal && CanHealAreaSpell
			&& left <= (bearers - 1) * DefensiveValues.DurationOf(hot.ID);
	}

	/// <summary>
	/// An ability answers while its heal over time runs, or once it is back before the damage ends and before the cleanses,
	/// one GCD per bearer, would be through. It costs no GCD.
	/// </summary>
	private protected static bool AbilityHotAnswers(IBaseAction hot, int bearers, float left)
	{
		return hot.EnoughLevel && hot.IsEnabled
			&& (hot.Cooldown.ReadyWithin(Math.Min(bearers * DataCenter.DefaultGCDTotal, left))
				|| hot.Cooldown.RecastTimeElapsedRaw < DefensiveValues.DurationOf(hot.ID));
	}

	/// <summary>
	/// <paramref name="group"/> where more than one member within its reach needs a heal over time against an enemy's
	/// damage over time - a single one covers exactly one member, so from the second on the group one saves a GCD -,
	/// else <paramref name="single"/> on the lowest of them who does not carry it yet. Each is asked with its own
	/// duration, read from its effect text.
	/// </summary>
	/// <remarks>
	/// Both are GCD heals and ask the rotation's own permission for them (<see cref="CanHealAreaSpell"/>,
	/// <see cref="CanHealSingleSpell"/>) - with "Use GCDs to heal" off, a healer leaves them to the other healer.
	/// </remarks>
	/// <param name="single">The job's heal over time on one target.</param>
	/// <param name="group">The job's heal over time on the party, or null.</param>
	/// <param name="act">The action to use.</param>
	/// <returns>True when one of them goes.</returns>
	protected bool TryHotAgainstDot(IBaseAction single, IBaseAction? group, out IAction? act)
	{
		act = null;
		if (group is { EnoughLevel: true } && CanHealAreaSpell)
		{
			NeedHotAgainstDot(DefensiveValues.DurationOf(group.ID), group.Info.EffectRange);
			if (DataCenter.HotAgainstDotMembers.Count > 1 && group.CanUse(out act, skipAoeCheck: true))
			{
				TraceHotAgainstDot(group, null);
				return true;
			}
		}

		if (!single.EnoughLevel || !CanHealSingleSpell)
		{
			return false;
		}

		// No reach of its own here: the target choice keeps to the members the action reaches.
		NeedHotAgainstDot(DefensiveValues.DurationOf(single.ID), float.MaxValue);
		if (DataCenter.HotAgainstDotMembers.Count == 0 || !single.CanUse(out act, targetOverride: TargetType.HotAgainstDot))
		{
			return false;
		}

		TraceHotAgainstDot(single, single.Target.Target);
		return true;
	}

	private static (uint Action, ulong Target, DateTime At) _hotAgainstDotTraced;

	// The decision over what DotOnParty sees coming: whom it takes below his single-heal threshold from above it - with
	// the exclusions and the protected threshold of the single-heal decision; one already below is the heal thresholds'
	// case: the damage over time is no longer what takes him there -, within reach, and not one whose damage over
	// time Esuna is about to clear. Lowest first, into DataCenter.HotAgainstDotMembers for the target choice.
	private static void NeedHotAgainstDot(float hotSeconds, float range)
	{
		_hotAgainstDotThresholds.Clear();
		List<IBattleChara> members = [];
		var normal = Service.Config.HealthSingleSpell;
		var esuna = DataCenter.MergedStatus.HasFlag(AutoStatus.Dispel) ? DataCenter.DispelTarget : null;
		foreach (var (member, low) in DotOnParty.Project(hotSeconds))
		{
			if (member.DistanceToPlayer() > range || !member.TryHealSingleThreshold(normal, out var threshold) || low >= threshold
				|| member.GetHealthRatio() < threshold
				|| (esuna?.GameObjectId == member.GameObjectId && DotOnParty.OnlyDispellable(member)))
			{
				continue;
			}

			members.Add(member);
			_hotAgainstDotThresholds[member.GameObjectId] = threshold;
		}

		DataCenter.HotAgainstDotMembers = members;
	}

	// One line in DefenseTrace.log per heal over time this path lays, on the target or for the party - at most once per
	// GCD for the same action and target, since the decision is asked on every update until it goes. The job stands
	// for the member, not his name.
	private static void TraceHotAgainstDot(IBaseAction action, IBattleChara? target)
	{
		var now = DateTime.UtcNow;
		var targetId = target?.GameObjectId ?? 0;
		if (_hotAgainstDotTraced.Action == action.ID && _hotAgainstDotTraced.Target == targetId
			&& (now - _hotAgainstDotTraced.At).TotalSeconds < DataCenter.DefaultGCDTotal)
		{
			return;
		}

		_hotAgainstDotTraced = (action.ID, targetId, now);
		var text = new System.Text.StringBuilder($"heal over time against damage over time: {action.Name}");
		foreach (var member in DataCenter.HotAgainstDotMembers)
		{
			if ((target != null && member.GameObjectId != target.GameObjectId) || !DotOnParty.TryWeighed(member, out var w))
			{
				continue;
			}

			_ = text.Append($" | {DotOnParty.JobOf(member)} at {member.CurrentHp / (float)member.MaxHp:P0},"
				+ $" {w.Tick:F0} HP per tick ({(w.Measured ? "measured" : "learned in this area")}),"
				+ $" {w.Ticks} tick(s) within {w.Window:F1} s, heals over time on him {w.HotTick} HP x {w.HotTicks:F0},"
				+ (w.Announced > 0f ? $" announced hits {w.Announced:P0}," : string.Empty)
				+ $" lowest ahead {w.Low:P0} under {_hotAgainstDotThresholds.GetValueOrDefault(member.GameObjectId):P0}");
		}

		DefenseTrace.Line(text.ToString());
	}

	/// <summary>
	/// Is anyone besides the player still standing who could take this raise?
	///
	/// This is what the "only healer" hard cast modes mean to ask: hard casting costs eight seconds
	/// of GCD and is only worth it when nobody else can do it instead. Comparing the sizes of two
	/// sets of party healers does not answer it: that counts healers rather than raisers and, with the
	/// player in neither set, leaves a lone healer without a hard cast.
	///
	/// The reference set lives in <see cref="DataCenter.AnyLivingRaiser(bool, bool)"/>, shared with
	/// the Phoenix Down decision, which asks the same question with the player counted.
	///
	/// Healers only, as the option texts bind: every one of these modes says "other <i>healers</i>
	/// are dead" in its own option text, and the
	/// wider raiser set would hold the hard cast back because a Summoner is alive - an assumption
	/// about what a stranger is going to do with a corpse. In an eight-man party with one healer
	/// down that is the difference between the dead player getting up now and waiting on somebody
	/// else. The feather keeps the wide set; there the option text says raiser.
	/// </summary>
	private static bool AnyOtherLivingRaiser()
	{
		return DataCenter.AnyLivingRaiser(excludeSelf: true, healersOnly: true);
	}
}
