using System.Collections.Concurrent;

namespace RotationSolver.Configuration;

internal partial class Configs
{
	/// <summary>
	/// The stored value of the rotation setting <paramref name="name"/> under the choice <paramref name="choiceKey"/> for
	/// the job whose settings are read, or null; adds no entry. The generated <c>RotationConfigurations</c> reads under the current
	/// choice only (concept 03, "Jede Rotation ihre eigenen Werte", A1057).
	/// </summary>
	internal string? StoredRotationConfiguration(string choiceKey, string name)
		=> _rotationConfigurationsDict.TryGetValue(ConfigScope.Current, out var byChoice)
			&& byChoice.TryGetValue(choiceKey, out var settings)
			&& settings.TryGetValue(name, out var value)
				? value
				: null;

	/// <summary>The value of the setting under a name <paramref name="type"/> had before (<see cref="Updaters.RotationUpdater.FormerlyNamed"/>).</summary>
	internal string? FormerRotationConfiguration(Type type, bool unchosen, string name)
		=> _rotationConfigurationsDict.TryGetValue(ConfigScope.Current, out var byChoice)
			? Updaters.RotationUpdater.FormerlyNamed(byChoice, type, unchosen, name)
			: null;

	/// <summary>Stores <paramref name="value"/> for the rotation setting <paramref name="name"/> under the choice
	/// <paramref name="choiceKey"/> for that job.</summary>
	internal void StoreRotationConfiguration(string choiceKey, string name, string value)
		=> _rotationConfigurationsDict.GetOrAdd(ConfigScope.Current, static _ => new ConcurrentDictionary<string, ConcurrentDictionary<string, string>>())
			.GetOrAdd(choiceKey, static _ => new ConcurrentDictionary<string, string>())[name] = value;
}
