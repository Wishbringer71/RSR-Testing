namespace RotationSolver.Engine.Actions;

public partial class ActionSetting
{
	/// <summary>
	/// Whether this friendly area hits the enemies around the player as well and so spares those an attack spares
	/// (<c>ActionTargetInfo.FinishHitsSpared</c>, concept 03, A1428).
	/// </summary>
	internal bool SparesLikeAnAttack { get; set; }
}
