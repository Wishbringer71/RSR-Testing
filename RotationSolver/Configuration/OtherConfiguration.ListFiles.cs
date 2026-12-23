using ECommons.Logging;
using Newtonsoft.Json.Linq;

namespace RotationSolver.Configuration;

internal sealed partial class OtherConfiguration
{
	/// <summary>
	/// Reads a list in upstream's format (7.5.8.29): the data in an envelope, the last written state beside it and the state
	/// before that as <c>.bak</c>. A file that is there but
	/// unreadable is set aside, and the newer readable copy is taken. A missing file stays missing: it was deleted by hand,
	/// and no copy brings it back (concept 13, rule 7).
	/// </summary>
	private static T? ReadList<T>(string path) where T : class
	{
		if (ConfigFiles.RecoverFromDowngrade(path, IsListEnvelope) is { } downgraded)
		{
			ConfigStore.Report($"An older version of Rotation Solver Reborn replaced {Path.GetFileName(path)}. The list this version saved last was restored, and the older file was kept as {Path.GetFileName(downgraded)}.");
		}

		if (!File.Exists(path))
		{
			return null;
		}

		return ReadFile<T>(path) ?? ReadFile<T>(ConfigFiles.StandardCopyPath(path)) ?? ReadFile<T>(ConfigFiles.BackupPath(path));
	}

	/// <summary>The content of a list file, in upstream's envelope or, as before 7.5.8.29 and in the learned tables, without.</summary>
	private static T? ParseList<T>(string text) where T : class
	{
		if (!IsListEnvelope(text))
		{
			return JsonConvert.DeserializeObject<T>(text, DeserializerSettings);
		}

		var envelope = JObject.Parse(text);
		if ((int)envelope["Version"]! > ListFileVersion)
		{
			PluginLog.Warning("A list comes from a newer version of Rotation Solver Reborn.");
		}

		return envelope["Data"]!.ToObject<T>(JsonSerializer.Create(DeserializerSettings));
	}

	/// <summary>Writes a list in upstream's format, with the state before it and a second copy of this one beside it.</summary>
	private static bool WriteList(string path, string json)
		=> WriteFile(path, $"{{\n  \"Version\": {ListFileVersion},\n  \"Data\": {json}\n}}\n", keepCopies: true);
}
