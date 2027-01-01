namespace RotationSolver.Engine.State;

/// <summary>What BossModReborn says about each enemy, the player's facing and his spot (concept 03).</summary>
internal static partial class DataCenter
{
	/// <summary>
	/// One enemy: its rank (above 0 first, 0 as any, -1 to -3 only when no other is in reach, -4 never) and whether its cast is
	/// to be interrupted or stunned.
	/// </summary>
	internal readonly record struct BmrTarget(int Priority, bool ShouldBeInterrupted, bool ShouldBeStunned);

	/// <summary>By entity id; empty without a module or with a BossModReborn before 7.5.8.40.</summary>
	internal static Dictionary<ulong, BmrTarget> BMRTargets { get; } = [];

	/// <summary>A facing the player must not have in <paramref name="In"/> seconds: its centre and half width in radians.</summary>
	internal readonly record struct BmrDirection(float Center, float HalfWidth, float In);

	/// <summary>
	/// BossModReborn's forbidden directions (concept 03, "BossModReborns verbotene Richtungen"); empty without one and before
	/// 7.5.8.40.
	/// </summary>
	internal static List<BmrDirection> BMRDirections { get; } = [];

	/// <summary>
	/// Seconds until a zone BossModReborn forbids on the player's spot turns active, 0 outside the arena
	/// (<see cref="BMROutsideArena"/>), float.MaxValue when none lies there; null when it does not say (concept 03,
	/// "Bewegungssperre beim Wirken und die KI von BossMod").
	/// </summary>
	internal static float? BMRSpotActivation { get; set; }

	/// <summary>
	/// The spot lies outside the arena as the module draws it: some edges kill, others are floor like the rest. It lets go of the
	/// player, which costs nothing, and holds no spell or channel back.
	/// </summary>
	internal static bool BMROutsideArena { get; set; }

	/// <summary>
	/// Seconds the player may still stand before BossMod's AI has to walk its path; null from a BossModReborn before 7.5.8.40.
	/// </summary>
	internal static float? BMRNaviLeeway { get; set; }
}
