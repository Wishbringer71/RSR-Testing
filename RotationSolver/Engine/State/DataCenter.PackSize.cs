using RotationSolver.Engine.Data;
using static RotationSolver.Configuration.ConfigTypes;

namespace RotationSolver.Engine.State;

// Concept 03, "Einzelangriffe nach der Größe des Rudels".
internal static partial class DataCenter
{
	private static readonly FrameCached<bool> _packForAreaAttacks = new(FindPackForAreaAttacks);

	/// <summary>
	/// True when enough fighting enemies stand together for one of the player's enabled and learned area GCDs: as many
	/// as it asks for, within its radius around one of them in job range. Always false unless area actions are set to
	/// Full.
	/// </summary>
	internal static bool PackForAreaAttacks => _packForAreaAttacks.Value;

	/// <summary>
	/// True when, for one of the player's enabled and learned area GCDs, enough fighting enemies stand within its
	/// radius around one of them that is in job range. False unless area actions are set to Full.
	/// </summary>
	private static bool FindPackForAreaAttacks()
	{
		var actions = CurrentRotation?.AllBaseActions;
		if (actions == null || Service.Config.AoEType != AoEType.Full)
		{
			return false;
		}

		var largest = 0;
		var radius = -1;
		foreach (var action in actions)
		{
			if (action.Setting.IsFriendly || action.Info.EffectRange == 0 || action.Config.AoeCount <= 1
				|| action.Action.IsPvP != IsPvP || !action.Info.IsRealGCD || !action.EnoughLevel || !action.IsEnabled)
			{
				continue;
			}

			if (action.Info.EffectRange != radius)
			{
				radius = action.Info.EffectRange;
				largest = LargestPack(radius);
			}

			if (largest >= AreaCount.Of(action))
			{
				return true;
			}
		}

		return false;
	}

	// The most fighting enemies within a radius of one of them, that one included; the centre within the player's reach.
	private static int LargestPack(float radius)
	{
		var enemies = AllHostileTargets;
		var largest = 0;
		foreach (var centre in enemies)
		{
			if (NotFightingYet(centre) || centre.DistanceToPlayer() > JobRange)
			{
				continue;
			}

			var count = 0;
			foreach (var enemy in enemies)
			{
				if (!NotFightingYet(enemy) && Vector3.Distance(centre.Position, enemy.Position) - enemy.HitboxRadius <= radius)
				{
					count++;
				}
			}

			largest = Math.Max(largest, count);
		}

		return largest;
	}
}
