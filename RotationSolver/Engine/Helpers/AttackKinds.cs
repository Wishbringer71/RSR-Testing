namespace RotationSolver.Engine.Helpers;

/// <summary>
/// The kinds of attack a status turns back on its attackers, and the kinds an action or a job attacks with (concept 03,
/// "Gegner mit Stacheln", A588, A1335).
/// </summary>
[Flags]
internal enum AttackKinds : byte
{
	None = 0,

	/// <summary>Physical attacks: a disciple of war's, and every action whose sheet row says so.</summary>
	Physical = 1,

	/// <summary>Magic attacks: a disciple of magic's, and every action whose sheet row says so; "-aspected" reflections count here.</summary>
	Magic = Physical << 1,

	/// <summary>Physical attacks from range: a physical attack of a job in the ranged role. A spell is not one.</summary>
	Ranged = Magic << 1,

	/// <summary>Every attack.</summary>
	Any = Physical | Magic | Ranged,
}
