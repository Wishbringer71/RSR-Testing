namespace RotationSolver.Rotations.Ranged.Dancer;

public sealed partial class DNC_Reborn
{
	/// <summary>How long a dance waits for its finish; both dances state the same.</summary>
	private float DanceSeconds => ActionTooltip.TryStatedDuration(StandardStepPvE.ID, out var seconds) ? seconds : 0f;

	private bool ReturnKnownWithinDance => PauseEndIn is { } end && end <= DanceSeconds;

	/// <summary>
	/// In a pause of the fight the steps cost no attack, and the finish waits for the returning enemy (concept 03,
	/// "K6 – Aufbauende Abläufe je Job", A1472). A finish that runs out before the return only delays the next dance, by at
	/// most the rest of its recast, so the dance goes without a prediction too; where one says the enemy comes back after
	/// this dance but before the next is ready, it waits.
	/// </summary>
	private bool DanceFitsThePause => InCombatPause
		&& (PauseEndIn is not { } end || end <= DanceSeconds || end >= StandardStepPvE.Cooldown.RecastTimeOneChargeRaw);
}
