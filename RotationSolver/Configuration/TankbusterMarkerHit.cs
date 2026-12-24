namespace RotationSolver.Configuration;

/// <summary>
/// What followed a tankbuster marker in <see cref="OtherConfiguration.TankbusterMarkerHits"/>: the action whose hit
/// confirmed the marker and the time from the marker to that hit (concept 09, A340).
/// </summary>
internal sealed class TankbusterMarkerHit
{
	/// <summary>The action that hit the marked member first, not counting party-wide actions.</summary>
	public uint ActionId { get; set; }

	/// <summary>
	/// Seconds from the marker's appearance to that hit, the shortest seen for this action: a defence timed by it
	/// comes early rather than late.
	/// </summary>
	public float Delay { get; set; }

	/// <summary>
	/// The longest time to the hit seen for this action, in seconds: until then the plan stays open for it (concept 09,
	/// "Ein Marker ohne Wirken", A1321). Zero in a file from before it was kept; read it through <see cref="Latest"/>.
	/// </summary>
	public float Longest { get; set; }

	/// <summary>Seconds after the marker until which its hit can still come: never before <see cref="Delay"/>.</summary>
	[Newtonsoft.Json.JsonIgnore]
	public float Latest => Math.Max(Delay, Longest);

	/// <summary>
	/// The marker's last appearance here brought no hit. One such miss is a phase change or a broken cast; a second in a row
	/// puts the marker on the list of those without a hit (concept 09, "Selbstkorrektur statt Zählschwelle", A1322).
	/// </summary>
	public bool Missed { get; set; }

	/// <summary>
	/// The game version in which <see cref="Delay"/> was last confirmed; null for an entry from a file before stage 6 or
	/// a version that could not be read (concept 13, "Stufe 6", Markertreffer).
	/// </summary>
	public string? Game { get; set; }

	/// <summary>The other game version whose later readings are being gathered to refute <see cref="Delay"/>, or null.</summary>
	public string? LaterGame { get; set; }

	/// <summary>How many readings in a row in <see cref="LaterGame"/> came later than <see cref="Delay"/> beyond the tolerance.</summary>
	public int LaterReadings { get; set; }

	/// <summary>The shortest of those readings, in seconds: the delay that replaces the old one once they refute it.</summary>
	public float LaterShortest { get; set; }

	/// <summary>The longest of those readings, in seconds: they refute only while they lie within the tolerance of each other.</summary>
	public float LaterLongest { get; set; }
}
