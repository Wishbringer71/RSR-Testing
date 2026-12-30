namespace RotationSolver.Engine.Actions;

public partial class ActionSetting
{
	/// <summary>
	/// A friendly action with charges that only raises or prepares the player's own damage: a charge kept back waits for the
	/// next burst, not for danger, so it goes before a boss dies like a damaging one (concept 03, "K2 – Kampfende:
	/// Grundlagen", A1603).
	/// </summary>
	internal bool RaisesOwnDamage { get; set; }
}
