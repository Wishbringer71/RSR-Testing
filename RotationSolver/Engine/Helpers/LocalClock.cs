namespace RotationSolver.Engine.Helpers;

/// <summary>
/// The time of day for what a person reads: windows, logs, file names. It jumps by an hour when the clocks change, so no
/// delay or duration is measured with it; those use DateTime.UtcNow, and the build bans DateTime.Now (concept 24, "Uhren:
/// Dauern in Weltzeit, Anzeigen in Ortszeit", A1675).
/// </summary>
internal static class LocalClock
{
	internal static DateTime Now => DateTime.UtcNow.ToLocalTime();
}
