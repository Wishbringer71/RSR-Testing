using Microsoft.CodeAnalysis;
using System.Collections.Immutable;

namespace RotationSolver.SourceGenerators;

public partial class LocalizationGenerator
{
	private static readonly DiagnosticDescriptor NoConstantDescriptor = new(
		"RS009",
		"Window text is no constant",
		"Loc.Text takes the English text as a constant and values as placeholders, Loc.Say a constant or interpolated strings; anything else stays untranslated",
		"Localization",
		DiagnosticSeverity.Error,
		true);

	/// <summary>
	/// Collects the texts of all Loc.Text and Loc.Say calls as entries that are their own key, leaving out texts
	/// without words. Reports error RS009 for each call whose text is neither a constant nor, for Loc.Say, an
	/// interpolated string.
	/// </summary>
	private static IncrementalValueProvider<ImmutableArray<EntryList>> WindowTexts(IncrementalGeneratorInitializationContext context)
	{
		var calls = context.SyntaxProvider.CreateSyntaxProvider(
			static (node, _) => LocalizationKeys.IsWindowText(node),
			static (ctx, _) => (Text: LocalizationKeys.WindowText(ctx.Node, ctx.SemanticModel), Place: ctx.Node.GetLocation()));

		context.RegisterSourceOutput(calls.Where(static call => call.Text == null),
			static (spc, call) => spc.ReportDiagnostic(Diagnostic.Create(NoConstantDescriptor, call.Place)));

		return calls.Where(static call => call.Text != null && LocalizationKeys.HasWords(call.Text))
			.Select(static (call, _) => new EntryList([new KeyValuePair<string, string>(call.Text!, call.Text!)]))
			.Collect();
	}

	// The fork's own translations, keyed by the English text itself (concept 24, "Übersetzungen: jeder heutige Text in
	// jeder Sprache").
	/// <summary>
	/// True when the file lies directly in a folder named Fork, in any letter case: it then holds the fork's own
	/// translations, keyed by the English text itself.
	/// </summary>
	private static bool IsForkFile(string path)
		=> string.Equals(System.IO.Path.GetFileName(System.IO.Path.GetDirectoryName(path) ?? string.Empty), "Fork", StringComparison.OrdinalIgnoreCase);

	/// <summary>
	/// Lays the fork's translations over upstream's and says what is missing: a text of today without a translation, an
	/// entry whose text is gone, a placeholder or line break the translation lost. An entry equal to its English text says
	/// that it stays as it is.
	/// </summary>
	public static string? AddOwn(Dictionary<string, string> table, Dictionary<string, string> own, IReadOnlyDictionary<string, string> current)
	{
		List<string> open = [], broken = [];
		var unused = new HashSet<string>(own.Keys, StringComparer.Ordinal);
		foreach (var entry in current)
		{
			if (own.TryGetValue(entry.Value, out var text))
			{
				if (unused.Remove(entry.Value) && Shape(text) != Shape(entry.Value))
				{
					broken.Add(entry.Value);
				}

				if (text == entry.Value)
				{
					_ = table.Remove(entry.Key);
				}
				else
				{
					table[entry.Key] = text;
				}
			}
			else if (!table.ContainsKey(entry.Key) && !open.Contains(entry.Value))
			{
				open.Add(entry.Value);
			}
		}

		List<string> parts = [];
		Add(open, "text(s) without a translation");
		Add([.. unused], "entry(ies) for no text of today");
		Add(broken, "translation(s) with other placeholders or line breaks");
		return parts.Count == 0 ? null : string.Join("; ", parts);

		void Add(List<string> texts, string what)
		{
			if (texts.Count > 0)
			{
				parts.Add($"{texts.Count} {what}, first \"{texts[0].Replace("\n", "\\n")}\"");
			}
		}
	}

	/// <summary>
	/// Returns a comparison key of a text: its placeholders with format, sorted, followed by the number of line breaks.
	/// Two texts with the same key use the same values and lines in any order.
	/// </summary>
	private static string Shape(string text)
	{
		List<string> placeholders = [];
		for (var i = text.IndexOf('{'); i >= 0; i = text.IndexOf('{', i + 1))
		{
			var end = text.IndexOf('}', i);
			if (end > i)
			{
				placeholders.Add(text.Substring(i, end - i + 1));
			}
		}

		placeholders.Sort(StringComparer.Ordinal);
		return string.Concat(placeholders) + text.Count(static c => c == '\n');
	}
}
