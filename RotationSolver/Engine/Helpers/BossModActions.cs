namespace RotationSolver.Engine.Helpers;

/// <summary>
/// Concept 13, "Flächenanzeige: eine richtige Anzeige je Wirken" (A1479): the actions the running BossMod module knows. A
/// module lists every action of its fight in an enum AID of its own namespace; what it lists without drawing it has judged
/// - an ally's attack, a movement, a cast without damage. BossMod's interface does not hand the list out, so it is read once
/// per module from the loaded assembly.
/// </summary>
internal static class BossModActions
{
	private const string ListName = "AID";
	private static string? _module;
	private static HashSet<uint>? _known;

	/// <summary>Whether the running module lists the action; null when no module runs or its list is not readable.</summary>
	internal static bool? Knows(uint actionId)
	{
		var module = DataCenter.BMRHasActiveModule ? DataCenter.BMRActiveModuleType : null;
		if (string.IsNullOrEmpty(module))
		{
			return null;
		}

		if (_module != module)
		{
			_module = module;
			_known = Read(module);
			DefenseTrace.Line(_known == null
				? $"area display: the actions of {module} are not readable - every cast is left to it"
				: $"area display: {module} lists {_known.Count} actions - the others are drawn as without a module");
		}

		return _known?.Contains(actionId);
	}

	/// <summary>
	/// Returns the action ids of the AID enum in the given BossMod module type's namespace, taken from the loaded
	/// assembly last in order that has the type; null when the type or a uint enum of that name is missing or reading
	/// throws.
	/// </summary>
	private static HashSet<uint>? Read(string module)
	{
		try
		{
			// After an update two builds of BossMod can be loaded; the later one runs.
			Type? type = null;
			foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
			{
				type = assembly.GetType(module) ?? type;
			}

			if (type?.Assembly.GetType($"{type.Namespace}.{ListName}") is not { IsEnum: true } list
				|| list.GetEnumUnderlyingType() != typeof(uint))
			{
				return null;
			}

			return [.. (uint[])list.GetEnumValuesAsUnderlyingType()];
		}
		catch (Exception)
		{
			return null;
		}
	}
}
