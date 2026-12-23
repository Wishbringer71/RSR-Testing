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
		act = null;
		if (CollectCriticalMembers() == 0)
		{
			return false;
		}

		IBaseAction.TargetOverride = TargetType.Heal;
		IBaseAction.HealPathRunning = true;
		try
		{
			// The area heal first, as in the heal path; one that misses the member leaves the single heal its turn.
			if ((AutoHealAreaAbility(nextGCD, out act) && act is IBaseAction area && ReachedCriticalMember(area) is { } byArea
					&& TraceEmergencyHeal(area, byArea, nextGCD))
				|| (AutoHealSingleAbility(nextGCD, out act) && act is IBaseAction single && ReachedCriticalMember(single) is { } bySingle
					&& TraceEmergencyHeal(single, bySingle, nextGCD)))
			{
				EmergencyHealAhead = act;
				return true;
			}
		}
		finally
		{
			IBaseAction.TargetOverride = null;
			IBaseAction.HealPathRunning = false;
			IBaseAction.AutoHealCheck = false;
		}

		act = null;
		foreach (var member in _criticalMembers)
		{
			// A531: for the player, what each potion in the bag waits for - the configuration the upload lacks.
			TraceEmergencyHeal(null, member, nextGCD, member.GameObjectId == Player?.GameObjectId ? DescribeHpPotionsHeld() : null);
		}
		return false;
	}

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
	/// raises with Swiftcast ("Raise with Swiftcast or Dualcast"). A503: damage comes far more often
	/// than a raise, so a Swiftcast spent on damage is rarely there when someone dies.
	/// </summary>
	protected bool SwiftcastKeptForRaise => Service.Config.RaisePlayerBySwift && Raise is { EnoughLevel: true } && SwiftcastPvE.EnoughLevel;

	/// <summary>
	/// Whether damage may take Swiftcast: where nothing is held for a raise, or where the player chose it explicitly.
	/// A rotation with its own damage switch for Swiftcast adds that switch here; every damage use of Swiftcast asks
	/// this, not <see cref="SwiftcastKeptForRaise"/> (A503).
	/// </summary>
	protected virtual bool SwiftcastForDamage => !SwiftcastKeptForRaise;

	/// <summary>
	/// Is a raise waiting, and would it actually go out once the cast time is gone?
	///
	/// Both halves matter. Without the pending check Swiftcast would be spent whenever it happens
	/// to be ready; without the castable check it would be spent on a raise that then fails on MP,
	/// range or level, and the charge is gone for nothing.
	///
	/// The target override is not decoration. Raise actions declare no target type of their own -
	/// they are merely IsFriendly - and their target comes from TargetType.Death, which only the
	/// GCD path sets. Asking CanUse here without it would search the wrong set, and CanUse assigns
	/// Target as a side effect, so a stray call would also leave the action pointing somewhere
	/// else. The previous value is restored rather than cleared, because this runs inside the
	/// ability dispatcher, which sets overrides of its own around its branches.
	/// </summary>
	private bool RaisePendingAndCastable()
	{
		if (Raise == null || Raise.Info.CastTime <= 0 || !DataCenter.MergedStatus.HasFlag(AutoStatus.Raise) || HasSwift)
		{
			return false;
		}

		var previousOverride = IBaseAction.TargetOverride;
		IBaseAction.TargetOverride = TargetType.Death;
		try
		{
			return Raise.CanUse(out _);
		}
		finally
		{
			IBaseAction.TargetOverride = previousOverride;
		}
	}

	/// <summary>
	/// The tank's own invulnerability - Hallowed Ground, Holmgang, Living Dead, Superbolide - for the
	/// rules that need to know whether it can still save him. Null for every other job.
	/// </summary>
	protected virtual IBaseAction? Invulnerability => null;
}
