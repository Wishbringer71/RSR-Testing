using ECommons.DalamudServices;
using ECommons.ExcelServices;

namespace RotationSolver.Rotations;

public partial class CustomRotation
{
	/// <summary>
	/// The heal ability <see cref="EmergencyHealAheadOfGcd"/> reported in this update, or null; cleared in
	/// <see cref="TryInvoke"/>. Only this one ability goes past the locks of the last half second before the GCD and
	/// past a GCD the game has already queued (concept 07, "Hinter dem eingereihten GCD", A1036).
	/// </summary>
	internal static IAction? EmergencyHealAhead { get; private set; }

	/// <summary>Whether <paramref name="action"/> is the emergency heal ability reported in this update.</summary>
	internal static bool IsEmergencyHealAhead(IAction? action)
		=> action != null && ReferenceEquals(action, EmergencyHealAhead);

	/// <summary>
	/// The tank's invulnerability against a reported death or the means of the tankbuster plan chosen in this update, or
	/// null; cleared in <see cref="TryInvoke"/>. Besides the heals in <see cref="SavesALife"/>, the only actions that go
	/// past a ground-target circle the player is placing.
	/// </summary>
	internal static IAction? LifeSavingAhead { get; private set; }

	/// <summary>
	/// Concept 03, "Zielkreis von Hand: RSR drückt nicht dazwischen" (A1204): whether <paramref name="action"/> saves a life
	/// and so goes past a circle the player is placing - the emergency heal ability, the invulnerability or tankbuster means
	/// in <see cref="LifeSavingAhead"/>, or a friendly action that heals or protects by its effect text and reaches a member
	/// in the critical class. Everything else costs only damage, resources or a heal without a death near.
	/// </summary>
	internal static bool SavesALife(IAction? action)
	{
		if (action == null)
		{
			return false;
		}

		if (ReferenceEquals(action, EmergencyHealAhead) || ReferenceEquals(action, LifeSavingAhead))
		{
			return true;
		}

		return action is IBaseAction care && care.Setting.IsFriendly
			&& ActionTooltip.CareOf(care.AdjustedID) is ActionTooltip.CareKind.Heal or ActionTooltip.CareKind.Protect
			&& CollectCriticalMembers() > 0 && ReachedCriticalMember(care) != null;
	}

	/// <summary>
	/// A heal ability ahead of a due GCD for a party member in the critical class (concept 07, "Die Notfallheilung
	/// zwischen zwei Zaubern"). After a hard cast the time left to the GCD is its recast less its cast, at most half a
	/// second for every 2.0-s heal at any spell speed, and the locks in Ability and DoAction keep that half second free:
	/// a healer chaining Cure II never reached Benediction while the tank fell to 43 HP (01.11.2026, A478). Reported
	/// instead of the GCD, the ability is pressed as soon as its own animation lock allows, past the locks of the last
	/// half second and past a GCD already in the game's queue (A1036), and the GCD follows after its animation lock. Which ability and on whom stays with the job's heal paths
	/// and their own conditions; it goes ahead only if it reaches a member in the critical class, because the delayed
	/// GCD is worth it only for the one who would otherwise fall.
	/// </summary>
	private bool EmergencyHealAheadOfGcd(IAction nextGCD, out IAction? act)
	{
		if (HealAtOnceForCriticalMember(nextGCD, out act, out var reached))
		{
			TraceEmergencyHeal(act as IBaseAction, reached!, nextGCD);
			EmergencyHealAhead = act;
			return true;
		}

		foreach (var member in _criticalMembers)
		{
			// A531: for the player, what each potion in the bag waits for - the configuration the upload lacks.
			TraceEmergencyHeal(null, member, nextGCD, member.GameObjectId == Player?.GameObjectId ? DescribeHpPotionsHeld() : null);
		}
		return false;
	}

	/// <summary>
	/// The heal ability that heals or protects a party member in the critical class the moment it lands, from the job's own
	/// automatic heal paths. A heal over time alone is refused there (<see cref="IBaseAction.HealsAtOnceOnly"/>): Asylum
	/// brings 100 potency every three seconds to a member who falls before the next heal lands (concept 07, "Die
	/// Notfallheilung zwischen zwei Zaubern", A1687). Asked ahead of the GCD that is due, and first in the ordinary weave.
	/// </summary>
	private bool HealAtOnceForCriticalMember(IAction nextGCD, out IAction? act, out IBattleChara? reached)
	{
		act = null;
		reached = null;
		if (CollectCriticalMembers() == 0)
		{
			return false;
		}

		IBaseAction.TargetOverride = TargetType.Heal;
		IBaseAction.HealPathRunning = true;
		IBaseAction.HealsAtOnceOnly = true;
		try
		{
			// The area heal first, as in the heal path; one that misses the member leaves the single heal its turn.
			if ((AutoHealAreaAbility(nextGCD, out act) && act is IBaseAction area && (reached = ReachedCriticalMember(area)) != null)
				|| (AutoHealSingleAbility(nextGCD, out act) && act is IBaseAction single && (reached = ReachedCriticalMember(single)) != null))
			{
				return true;
			}
		}
		finally
		{
			IBaseAction.TargetOverride = null;
			IBaseAction.HealPathRunning = false;
			IBaseAction.AutoHealCheck = false;
			IBaseAction.HealsAtOnceOnly = false;
		}

		act = null;
		return false;
	}

	private static (uint Heal, uint Defence) _healWaitTraced;
	private static DateTime _healWaitTracedAt;

	/// <summary>
	/// Whether <paramref name="act"/>, chosen by an automatic heal path, heals only over time and waits a weave for the open
	/// defence: the mitigation has a deadline, the heal over time has none (concept 08, "Heilung vor dem angekündigten
	/// Treffer", A1687). <see cref="Ability"/> returns it once the defence has nothing.
	/// </summary>
	private static bool WaitsBehindDefence(IAction? act)
		=> (DataCenter.MergedStatus & (AutoStatus.DefenseArea | AutoStatus.DefenseSingle)) != 0
			&& act is IBaseAction heal && ActionTooltip.HealsOnlyOverTime(heal.AdjustedID);

	/// <summary>Traces, once per pair and GCD, that <paramref name="defence"/> took the weave of <paramref name="heal"/>.</summary>
	private static void TraceHealBehindDefence(IAction? heal, IAction? defence)
	{
		if (heal == null || defence == null)
		{
			return;
		}

		var now = DateTime.UtcNow;
		if (_healWaitTraced == (heal.ID, defence.ID) && (now - _healWaitTracedAt).TotalSeconds < DataCenter.DefaultGCDTotal)
		{
			return;
		}

		_healWaitTraced = (heal.ID, defence.ID);
		_healWaitTracedAt = now;
		DefenseTrace.Line($"heal over time waits a weave: {heal.Name} #{heal.ID} behind {defence.Name} #{defence.ID}");
	}

	/// <summary>
	/// Whether the player is casting an attack spell that may be broken off for an emergency heal ability: more of it left
	/// than the action lead, and a member in the critical class whom a hit reaches before the ability could follow the cast
	/// (concept 07, "Ein Angriffszauber weicht der Notfallheilung", A1649). A heal or a raise under way is kept, and so is
	/// the spell under a status that harms the members around whoever uses an ability.
	/// </summary>
	private static bool AttackSpellMayYield()
	{
		if (!Service.Config.StopAttackSpellForEmergency || !Service.Config.UseAbility || !DataCenter.InCombat
			|| StatusHelper.PlayerHasStatus(false, StatusID.ShackledAbilities) || Player is not { IsCasting: true } player
			|| player.TotalCastTime - player.CurrentCastTime <= DataCenter.CalculatedActionAhead
			|| ((ActionID)player.CastActionId).GetActionFromID(true, Updaters.RotationUpdater.CurrentRotationActions,
				Updaters.RotationUpdater.CurrentDutyRotationActions) is not IBaseAction { Setting.IsFriendly: false }
			|| CollectCriticalMembers() == 0)
		{
			return false;
		}

		foreach (var member in _criticalMembers)
		{
			if (HitDueBeforeCastEnds(member))
			{
				return true;
			}
		}

		return false;
	}

	private static bool HitDueBeforeCastEnds(IBattleChara member)
		=> Player is { } player
			&& DataCenter.HitDueWithin(member, player.TotalCastTime - player.CurrentCastTime + ActionHelper.AbilityClipWindow);

	/// <summary>
	/// The emergency heal ability the running attack spell is broken off for, or null: reported in this update, with a
	/// charge, and reaching the member on whom the hit is due.
	/// </summary>
	internal static IBaseAction? EmergencyHealOverCast()
		=> EmergencyHealAhead is IBaseAction heal && heal.Cooldown.HasOneCharge && AttackSpellMayYield()
			&& ReachedCriticalMember(heal) is { } member && HitDueBeforeCastEnds(member) ? heal : null;

	/// <summary>The party members in the heal chain's critical class, into <see cref="_criticalMembers"/>; their number.</summary>
	private static int CollectCriticalMembers()
	{
		_criticalMembers.Clear();
		foreach (var member in DataCenter.PartyMembers)
		{
			if (member != null && !member.IsDead && member.MaxHp > 0 && member.IsInCriticalClass())
			{
				_criticalMembers.Add(member);
			}
		}

		return _criticalMembers.Count;
	}

	/// <summary>
	/// The member in the critical class this heal reaches, as its target or among those an area heal covers.
	/// </summary>
	private static IBattleChara? ReachedCriticalMember(IBaseAction heal)
	{
		var result = heal.Target;
		foreach (var member in _criticalMembers)
		{
			if (result.Target?.GameObjectId == member.GameObjectId)
			{
				return member;
			}

			if (result.AffectedTargets == null)
			{
				continue;
			}

			foreach (var affected in result.AffectedTargets)
			{
				if (affected?.GameObjectId == member.GameObjectId)
				{
					return member;
				}
			}
		}

		return null;
	}

	/// <summary>
	/// Whether the same heal a GCD later would come too late for a member it reaches now, as its target or among those an
	/// area heal covers (<see cref="DataCenter.HitComesBeforeALaterHeal"/>, A1863).
	/// </summary>
	private protected static bool LaterHealComesTooLate(IBaseAction heal)
	{
		var result = heal.Target;
		if (result.Target is { } target && DataCenter.HitComesBeforeALaterHeal(target))
		{
			return true;
		}

		if (result.AffectedTargets == null)
		{
			return false;
		}

		foreach (var member in result.AffectedTargets)
		{
			if (DataCenter.HitComesBeforeALaterHeal(member))
			{
				return true;
			}
		}

		return false;
	}

	private static readonly Dictionary<(uint Action, ulong Target), DateTime> _emergencyHealTraced = [];

	private static readonly List<(uint Action, ulong Target)> _staleTraceKeys = [];

	/// <summary>
	/// Whether this job's <see cref="InterruptAbility"/> override already gates the same shared
	/// role-fallback interrupt action (e.g. LegSweep) with its own combo-safety condition. When true,
	/// <see cref="MyInterruptAbility"/> skips its generic per-role fallback for that action instead of
	/// retrying it ungated after the job's own gate declined it.
	/// </summary>
	protected virtual bool HasOwnInterruptGate => false;

	/// <summary>
	/// Whether this job's <see cref="AntiKnockbackAbility"/> override already gates the same shared
	/// role-fallback anti-knockback action (e.g. Arm's Length) with its own combo-safety condition.
	/// When true, <see cref="AntiKnockback"/> skips its generic per-role fallback for that action
	/// instead of retrying it ungated after the job's own gate declined it.
	/// </summary>
	protected virtual bool HasOwnAntiKnockbackGate => false;

	/// <summary>
	/// Whether this rotation's <see cref="DefenseSingleAbility"/> already runs
	/// <see cref="ArmsLengthSlowsPull"/> with its own option and holds. When true, the single defence
	/// does not retry Arm's Length as its last resort, which would cast it past a declined option or a
	/// hold such as the Dark Knight's barrier.
	/// </summary>
	protected virtual bool HasOwnArmsLengthPullRule => false;

	/// <summary>
	/// Swiftcast is held for this job's raise: the raise and Swiftcast are learned at the current level, and the player
	/// raises with Swiftcast ("Raise with Swiftcast or Dualcast") and has someone to raise. A503: damage comes far more often
	/// than a raise, so a Swiftcast spent on damage is rarely there when someone dies.
	/// </summary>
	protected bool SwiftcastKeptForRaise => Service.Config.RaisePlayerBySwift && Raise is { EnoughLevel: true } && SwiftcastPvE.EnoughLevel
		&& DataCenter.SomeoneToRaise;

	/// <summary>
	/// A raise would go out now if Swiftcast ran, and the player raises with it: no damage switch of a rotation takes it
	/// first (concept 11, "Swiftcast bleibt für die Wiederbelebung bereit", A1695).
	/// </summary>
	private protected bool SwiftcastWaitsForRaise => Service.Config.RaisePlayerBySwift && RaiseGoes;

	/// <summary>
	/// Whether damage may take Swiftcast: where nothing is held for a raise, or where the player chose it explicitly.
	/// A rotation with its own damage switch for Swiftcast adds that switch here; every damage use of Swiftcast asks
	/// this, not <see cref="SwiftcastKeptForRaise"/> (A503).
	/// </summary>
	protected virtual bool SwiftcastForDamage => !SwiftcastKeptForRaise;

	/// <summary>
	/// The raise that would go out now if Swiftcast ran, the content's or the rotation's, whichever the dispatch asks
	/// first; null when none would. Asked before Swiftcast is spent for it and before a running one is kept for it: a raise
	/// that fails on MP, range or level, or that the rotation holds back in its burst, takes no Swiftcast (concept 11, "Im
	/// Laufen und vor einer Fläche: gefragt wird die sofortige Wiederbelebung", A1628, A1630).
	///
	/// The target override is not decoration. Raise actions declare no target type of their own -
	/// they are merely IsFriendly - and their target comes from TargetType.Death, which only the
	/// GCD path sets. Asking CanUse here without it would search the wrong set, and CanUse assigns
	/// Target as a side effect, so a stray call would also leave the action pointing somewhere
	/// else. The previous values are restored rather than cleared, because this runs inside the
	/// ability and heal dispatchers, which set overrides of their own around their branches.
	/// </summary>
	private IBaseAction? RaiseThatGoes()
	{
		if (!DataCenter.MergedStatus.HasFlag(AutoStatus.Raise) || !DataCenter.CanRaise())
		{
			return null;
		}

		var (target, critical, healCheck) = (IBaseAction.TargetOverride, IBaseAction.CriticalHealTargets, IBaseAction.AutoHealCheck);
		IBaseAction.TargetOverride = TargetType.Death;
		IBaseAction.CriticalHealTargets = null;
		IBaseAction.AutoHealCheck = false;
		IBaseAction.AsWithSwiftcast = true;
		try
		{
			return (ActiveDutyRotation?.RaiseGCD(out var act) == true || RaiseGCD(out act))
				&& act is IBaseAction raise && raise.Info.RaiseAction ? raise : null;
		}
		finally
		{
			IBaseAction.AsWithSwiftcast = false;
			IBaseAction.TargetOverride = target;
			IBaseAction.CriticalHealTargets = critical;
			IBaseAction.AutoHealCheck = healCheck;
		}
	}

	/// <summary>Whether a raise with a cast time waits that Swiftcast would send out with the next GCD (<see cref="RaiseThatGoes"/>).</summary>
	private bool RaiseGoes => !HasSwift && RaiseThatGoes() is { Info.CastTime: > 0 };

	/// <summary>
	/// Swiftcast for a waiting raise, named by the GCD path only once no ability fits before the GCD any more (concept 11,
	/// "Im späten Webfenster, nicht im ersten"): named earlier, it would be the next GCD for every ability that reads it, and
	/// go in the first weave window instead of the late one kept for it. Upstream names it from the death on, having no such
	/// window.
	/// </summary>
	private bool SwiftcastBeforeGcd(out IAction? act)
	{
		act = null;
		return Service.Config.RaisePlayerBySwift && !SwiftcastPvE.Cooldown.IsCoolingDown && WeaponRemain <= ActionHelper.AbilityClipWindow
			&& RaiseGoes && SwiftcastPvE.CanUse(out act);
	}

	/// <summary>
	/// Whether a running Swiftcast is kept for a raise that would go now, so no heal, defence or damage GCD spends it - only
	/// while the raise takes it; otherwise the next spell spends it, and it does not run out unused (A504). An instant heal for
	/// a member about to die leaves it to the raise and goes (A1610). The healers' rotations join it with their option
	/// (concept 11, "Abwehr-GCDs warten wie die Heilung, solange Spontaneität für den Toten läuft", A1628).
	/// </summary>
	private protected bool RunningSwiftKeptForRaise => (HasSwift || IsLastAction(ActionID.SwiftcastPvE))
		&& RunningSwiftGoesToRaise && !IBaseAction.InstantHealOnly && RaiseThatGoes() != null;

	/// <summary>
	/// The tank's own invulnerability - Hallowed Ground, Holmgang, Living Dead, Superbolide - for the
	/// rules that need to know whether it can still save him. Null for every other job.
	/// </summary>
	protected virtual IBaseAction? Invulnerability => null;
}
