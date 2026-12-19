// What the revision store takes from the plugin, outside the game: the log, the trace, the system warning, the file path,
// the JSON settings and the file writer of OtherConfiguration. The file reader and the check for a file kept unread come
// from OtherConfiguration.cs itself (prepare.py writes Files.cs). Harness.Game stands in for the game version.
using Newtonsoft.Json.Converters;

namespace ECommons.Logging
{
	public static class PluginLog { public static void Warning(string s) => Harness.Log.Add("WARN " + s); }
}

namespace RotationSolver.Engine.Helpers
{
	public static class DefenseTrace { public static void Line(string s) => Harness.Log.Add(s); }

	public static class BasicWarningHelper
	{
		public static bool AddSystemWarning(string s)
		{
			Harness.Log.Add("SYSTEM " + s);
			return true;
		}
	}

	// The key filter of the Crucible's stores by rank (A1050), in the plugin's encoding: value slot 0, runs slot 1 of two.
	public static class CrucibleBoard { public static bool IsRankValueKey(uint code) => code % 2 == 0; }
}

public static class Harness
{
	public static string? Game;
	public static string Dir = "";
	public static List<string> Log = [];
}

namespace RotationSolver.Configuration
{
	internal partial class OtherConfiguration
	{
		// The stores, their tables and gates come from OtherConfiguration.cs (prepare.py writes Stores.cs): a copy here
		// missed the aimed hit store added on 05.11.2026, and the harness did not build until 18.11.2026 (A878).
		internal static bool IsWithinWholeHealth(float share) => share <= 1f;

		// The hits after a tankbuster marker (Markers.cs): a table of the plugin's OtherConfiguration.cs outside the stores.
		public static Dictionary<string, TankbusterMarkerHit> TankbusterMarkerHits = [];

		// The plugin reads the game version once per session; the marker runs move it between readings, as sessions would.
		public static void ForgetGameVersion() => _gameVersion = null;

		internal static Task SaveList(string name) => Task.CompletedTask;

		private static string GetFilePath(string name) => Path.Combine(Harness.Dir, $"{name}.json");

		private static readonly JsonSerializerSettings SerializerSettings = new() { TypeNameHandling = TypeNameHandling.None };

		private static readonly JsonSerializerSettings DeserializerSettings = new()
		{
			TypeNameHandling = TypeNameHandling.None,
			Converters = [new StringEnumConverter()],
		};

		private static bool WriteFile(string path, string json)
		{
			var tempPath = path + ".tmp";
			File.WriteAllText(tempPath, json);
			File.Move(tempPath, path, true);
			return true;
		}
	}
}
