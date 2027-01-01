namespace RotationSolver.Configuration;

internal partial class OtherConfiguration
{
	/// <summary>Whether the running game version refuted the reading of this cast as a gaze of this kind.</summary>
	internal static bool IsGazeRefuted(uint actionId, bool inverted)
		=> RefutedGazes.Count > 0 && RefutedGazes.TryGetValue(actionId, out var refuted) && refuted.Inverted == inverted
			&& refuted.Game == GameVersion;

	/// <summary>
	/// Keeps over a restart that the packet of this cast refuted its reading. Without a readable game version nothing is
	/// kept: nothing would tell when to ask again.
	/// </summary>
	internal static void NoteGazeRefuted(uint actionId, bool inverted)
	{
		if (GameVersion is { } game)
		{
			RefutedGazes[actionId] = new RefutedGaze(game, inverted);
			_ = SaveList(nameof(RefutedGazes));
		}
	}
}
