namespace RotationSolver.Engine.State;

/// <summary>What BossModReborn's module says about each enemy (concept 03, "BossModReborns Reihenfolge und Sperren").</summary>
internal static partial class DataCenter
{
	/// <summary>
	/// One enemy: its rank (above 0 first, 0 as any, -1 to -3 only when no other is in reach, -4 never) and whether its cast is
	/// to be interrupted or stunned.
	/// </summary>
	internal readonly record struct BmrTarget(int Priority, bool ShouldBeInterrupted, bool ShouldBeStunned);

	/// <summary>By entity id; empty without a module or with a BossModReborn before 7.5.8.40.</summary>
	internal static Dictionary<ulong, BmrTarget> BMRTargets { get; } = [];
}
