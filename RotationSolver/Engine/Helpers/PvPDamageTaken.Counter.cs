using ECommons.GameHelpers;
using System.Collections.Concurrent;
using System.Text.RegularExpressions;

namespace RotationSolver.Engine.Helpers;

/// <remarks>
/// What an enemy turns back per attack in PvP, where the texts state it - Nebula and Chiten 4,000, Wreath of Ice 3,000 - and
/// whether hitting him is still the better trade (concept 25, "PvP: Einschränkungen", A1491).
/// </remarks>
internal static partial class PvPDamageTaken
{
	private static readonly Regex StatedCounter = new(@"Counter Potency: (?<value>\d[\d,]*)|potency of (?<value>\d[\d,]*) every time you suffer damage", RegexOptions.Compiled);

	// Chiten also puts Kuzushi on who hits its bearer, and Zantetsuken kills whoever carries it.
	private static readonly Regex MarksAttacker = new(@"Afflicts target with", RegexOptions.Compiled);

	// "deals damage equal to 100% of their maximum HP" (Zantetsuken).
	private static readonly Regex TakesAllHp = new(@"100% of (?:their|its|target's) maximum HP", RegexOptions.Compiled);

	// "Afflicts target with Meteodrive, and deals additional damage with a potency of 12,000": the target cannot act against it.
	private static readonly Regex SecondHit = new(@"Afflicts target with [^,.]+, and deals additional damage", RegexOptions.Compiled);

	private static readonly ConcurrentDictionary<uint, (float Potency, bool Marks)> _counters = new();

	/// <summary>
	/// The player's damage per potency, from his own hits with the target's statuses taken out; one HP a potency before the
	/// first (concept 25, "PvP: Limit Break", A759).
	/// </summary>
	public static float DamagePerPotency
	{
		get
		{
			var perPotency = OwnHitWatch.DamagePerPotency;
			return float.IsNaN(perPotency) ? 1f : perPotency;
		}
	}

	/// <summary>
	/// Looks for the PvP action that states a countering status' figure and stores its counter potency and whether it
	/// also marks the attacker; stores nothing when the status counters no attack or no text states a figure.
	/// </summary>
	private static void ReadCounter(uint statusId, string name, List<(uint Id, string Name, string Text)> pvp)
	{
		if (name.Length == 0 || StatusHelper.CounteredAttacks(statusId) == AttackKinds.None)
		{
			return;
		}

		foreach (var (_, actionName, text) in pvp)
		{
			if ((IsActionOf(name, actionName) || text.Contains(name + EffectHeading, StringComparison.Ordinal))
				&& StatedCounter.Match(text) is { Success: true } counter)
			{
				_counters[statusId] = (Figure(counter), MarksAttacker.IsMatch(text));
				return;
			}
		}
	}

	/// <summary>
	/// Whether <paramref name="actionId"/> is worth its counter on <paramref name="target"/>: it kills him and the player
	/// outlives the counter; or nobody else it may hit stands within <paramref name="range"/>, it takes more than it costs,
	/// the counter puts no mark on the player and leaves him above the critical class. A counter without a stated figure is
	/// never worth it. Game thread.
	/// </summary>
	public static bool CounterPays(uint actionId, float range, IBattleChara target)
	{
		if (Player.Object is not { } player || Changes() == null)
		{
			return false;
		}

		var potency = 0f;
		var marks = false;
		foreach (ref readonly var status in target.GetStatuses())
		{
			if (status.StatusId == 0 || StatusHelper.CounteredAttacks(status.StatusId) == AttackKinds.None)
			{
				continue;
			}

			if (!_counters.TryGetValue(status.StatusId, out var counter))
			{
				return false;
			}

			potency += counter.Potency;
			marks |= counter.Marks;
		}

		var cost = potency * FactorOf(player);
		var health = player.GetEffectiveHp();
		if (health <= cost)
		{
			return false;
		}

		if (Kills(actionId, target))
		{
			return true;
		}

		return !marks && health - cost > Service.Config.HealthForDyingTanks * player.MaxHp
			&& ActionTooltip.TryStatedPotency(actionId, out var stated)
			&& stated * DamagePerPotency * FactorOf(target) > cost
			&& !AnotherWithin(range, target);
	}

	/// <summary>
	/// Whether <paramref name="actionId"/> defeats <paramref name="target"/> with its stated potency, by the share of HP its
	/// text names, or by taking all of it - that one asks for its own condition elsewhere (Kuzushi).
	/// </summary>
	public static bool Kills(uint actionId, IBattleChara target)
	{
		return !target.OutlivesHit(0f)
			&& (((SecondHit.IsMatch(ActionTooltip.Text(actionId))
						? ActionTooltip.TryStatedTotalPotency(actionId, out var potency)
						: ActionTooltip.TryStatedPotency(actionId, out potency))
					&& DamageToKill(target, ActionTooltip.HandlesGuard(actionId)) <= potency * DamagePerPotency)
				|| (ActionTooltip.TryStatedHealthBelow(actionId, out var below) && target.GetHealthRatio() < below)
				|| (TakesAllHp.IsMatch(ActionTooltip.Text(actionId)) && DiesToAllHisHp(target)));
	}

	/// <summary>
	/// Whether <paramref name="actionId"/> gains nothing more by waiting for <paramref name="target"/> to lose HP: it
	/// defeats him, or he stands where its text puts its highest potency (concept 25, "PvP: Jobs", A1501).
	/// </summary>
	public static bool AtItsPeak(uint actionId, IBattleChara target)
	{
		return !ActionTooltip.TryStatedPeakHealth(actionId, out var peak) || target.GetHealthRatio() <= peak || Kills(actionId, target);
	}

	/// <summary>
	/// Whether damage equal to all of his maximum HP defeats <paramref name="target"/>: nothing reduces it, a barrier absorbs
	/// it (Zantetsuken; concept 25, "PvP: Limit Break", A1492).
	/// </summary>
	public static bool DiesToAllHisHp(IBattleChara target)
	{
		return target.GetEffectiveHp() <= target.MaxHp;
	}

	/// <summary>
	/// True when an enemy other than the target stands within the range (yalms) that the player could hit instead: it
	/// counters no attack and is not under a full Guard.
	/// </summary>
	private static bool AnotherWithin(float range, IBattleChara target)
	{
		foreach (var other in DataCenter.AllHostileTargets)
		{
			if (other.GameObjectId != target.GameObjectId && other.DistanceToPlayer() <= range
				&& !DataCenter.CounteringHostiles.Contains(other) && (GuardLeft(other) <= 0f || GuardHalved(other)))
			{
				return true;
			}
		}

		return false;
	}
}
