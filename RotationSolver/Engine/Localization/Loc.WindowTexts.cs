namespace RotationSolver.Engine.Localization;

// Texts a window writes itself (concept 24, "Übersetzungen: jeder heutige Text in jeder Sprache", A1305). The generator
// collects the constant argument; the English text is the key.
internal static partial class Loc
{
	/// <summary>The text in the language of the interface. The argument has to be a constant.</summary>
	public static string Text(string english) => Get(english, english);

	/// <summary>The same with values in the placeholders, which each language puts where its sentence needs them.</summary>
	public static string Text(string english, params object?[] values) => string.Format(Get(english, english), Array.ConvertAll(values, Phrase.InLanguage));

	/// <summary>
	/// A reason that goes to a window and to the log (<see cref="Phrase"/>). The argument has to be a constant or an
	/// interpolated string; the sentence without its values is the key.
	/// </summary>
	public static Phrase Say(string english) => Phrase.Say(english, null);

	/// <inheritdoc cref="Say(string)"/>
	public static Phrase Say(PhraseHandler sentence) => Phrase.Say(sentence.Key, sentence.Values);
}

/// <summary>
/// A list with texts that is built once: on the first read, and again when the language changes. Built at load it would
/// stay in the language of that moment.
/// </summary>
internal sealed class PerLanguage<T>(Func<T> build)
{
	private T _value = default!;
	private int _version = -1;

	/// <summary>
	/// Returns the built value, building it on the first read and again whenever the interface language has changed
	/// since; otherwise the kept one.
	/// </summary>
	public T Value
	{
		get
		{
			Loc.Refresh();
			if (_version != Loc.Version)
			{
				_version = Loc.Version;
				_value = build();
			}

			return _value;
		}
	}
}
