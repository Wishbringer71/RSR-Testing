using System.Collections.Concurrent;

namespace RotationSolver.Configuration;

internal partial class Configs
{
	/// <summary>
	/// The stored value of the rotation setting <paramref name="name"/> under the choice <paramref name="choiceKey"/> for
	/// the player's job, or null; adds no entry. The generated <c>RotationConfigurations</c> reads under the current
	/// choice only (concept 03, "Jede Rotation ihre eigenen Werte", A1057).
	/// </summary>
	internal string? StoredRotationConfiguration(string choiceKey, string name)
		=> _rotationConfigurationsDict.TryGetValue(DataCenter.Job, out var byChoice)
			&& byChoice.TryGetValue(choiceKey, out var settings)
			&& settings.TryGetValue(name, out var value)
				? value
				: null;

	/// <summary>Stores <paramref name="value"/> for the rotation setting <paramref name="name"/> under the choice
	/// <paramref name="choiceKey"/> for the player's job.</summary>
	internal void StoreRotationConfiguration(string choiceKey, string name, string value)
		=> _rotationConfigurationsDict.GetOrAdd(DataCenter.Job, static _ => new ConcurrentDictionary<string, ConcurrentDictionary<string, string>>())
			.GetOrAdd(choiceKey, static _ => new ConcurrentDictionary<string, string>())[name] = value;
}
