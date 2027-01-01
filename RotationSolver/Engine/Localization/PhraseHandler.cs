using System.Runtime.CompilerServices;
using System.Text;

namespace RotationSolver.Engine.Localization;

/// <summary>
/// Takes an interpolated string apart: the sentence with a placeholder for each value, and the values. The sentence is the
/// key of the translation; the source generator derives the same key from the code (LocalizationKeys.WindowTexts.cs, held
/// together by Localization/Fork/SelfTest.cs).
/// </summary>
[InterpolatedStringHandler]
internal readonly ref struct PhraseHandler(int literalLength, int formattedCount)
{
	private readonly StringBuilder _key = new(literalLength + (formattedCount * 4));
	private readonly List<object?> _values = new(formattedCount);

	public string Key => _key.ToString();

	public object?[] Values => [.. _values];

	public void AppendLiteral(string text) => _ = _key.Append(text.Replace("{", "{{").Replace("}", "}}"));

	public void AppendFormatted(object? value) => Append(value, string.Empty);

	public void AppendFormatted(object? value, string? format) => Append(value, ":" + format);

	public void AppendFormatted(object? value, int alignment) => Append(value, "," + alignment);

	public void AppendFormatted(object? value, int alignment, string? format) => Append(value, "," + alignment + ":" + format);

	/// <summary>
	/// Adds a numbered placeholder with the given alignment and format to the translation key and stores the value for
	/// it.
	/// </summary>
	private void Append(object? value, string shape)
	{
		_ = _key.Append('{').Append(_values.Count).Append(shape).Append('}');
		_values.Add(value);
	}
}
