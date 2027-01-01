namespace RotationSolver.Engine.Helpers;

/// <summary>The width of a "No Look" marker's gaze (concept 03, "Umkehrung und Auge zur Laufzeit", "Abstand beim Marker").</summary>
internal static partial class GazeWatch
{
	// From here on a "No Look" marker spared: 22 of 23 members hit looked within 60° of the eye, 39 of 40 spared at least 76°
	// beside it (six evenings, December 2026). Where its edge lies between is not known.
	private const float MarkerHalfAngleDegrees = 76f;

	/// <summary>
	/// Widens the gaze of every marker to look away from to what is known to be safe, as long as a safe direction is left
	/// then; otherwise they keep the width of a cast gaze. A marker to look at keeps its width: within it nobody was hit.
	/// </summary>
	private static void WidenMarkers(IBattleChara player, float lead)
	{
		var latest = float.NegativeInfinity;
		for (var i = 0; i < _gazers.Count; i++)
		{
			if (_gazers[i] is { From: Origin.Marker, Inverted: false } gazer)
			{
				_gazers[i] = gazer with { Half = float.DegreesToRadians(MarkerHalfAngleDegrees) };
				latest = Math.Max(latest, gazer.Left);
			}
		}

		if (float.IsNegativeInfinity(latest) || SafeRotation(player, latest + OrFrame(lead)) != null)
		{
			return;
		}

		for (var i = 0; i < _gazers.Count; i++)
		{
			if (_gazers[i] is { From: Origin.Marker, Inverted: false } gazer)
			{
				_gazers[i] = gazer with { Half = float.DegreesToRadians(DangerHalfAngleDegrees) };
			}
		}
	}
}
