using Microsoft.CodeAnalysis;

namespace RotationSolver.SourceGenerators;

public static partial class LocalizationKeys
{
	// A rotation's options: the row's name and its note, under the class that declares the property.
	private static void CollectRotationConfig(ISymbol symbol, List<KeyValuePair<string, string>> output)
	{
		if (symbol.ContainingType == null || FindAttribute(symbol, RotationConfigAttribute) is not { } option)
		{
			return;
		}

		foreach (var argument in option.NamedArguments)
		{
			if (argument.Key is "Name" or "Tooltip" && argument.Value.Value is string text && text.Length > 0)
			{
				output.Add(new KeyValuePair<string, string>($"{TypeKey(symbol.ContainingType)}.{symbol.Name}.{argument.Key}", text));
			}
		}
	}
}
