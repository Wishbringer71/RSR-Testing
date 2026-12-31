namespace RotationSolver.Engine.Localization;

/// <summary>
/// A reason for two readers: English in the log (<see cref="ToString"/>), the language of the interface in a window
/// (<see cref="Shown"/>). The sentence and its values stay apart until one of them asks (concept 24, "Begründungen, die
/// Fenster und Protokoll zugleich tragen", A1306).
/// </summary>
public sealed class Phrase
{
	/// <summary>Nothing to say.</summary>
	public static readonly Phrase None = new([]);

	// Fixed: what a window shows in place of the sentence - a name, a separator; null where the sentence is translated.
	private readonly (string Sentence, object?[]? Values, string? Fixed)[] _parts;
	private string? _english;
	private string? _shown;
	private int _shownVersion = -1;

	private Phrase((string, object?[]?, string?)[] parts) => _parts = parts;

	/// <summary>True where nothing is said.</summary>
	public bool IsEmpty => _parts.Length == 0;

	/// <summary>The text in the language of the interface.</summary>
	public string Shown
	{
		get
		{
			Loc.Refresh();
			if (_shown == null || _shownVersion != Loc.Version)
			{
				_shownVersion = Loc.Version;
				_shown = Write(true);
			}

			return _shown;
		}
	}

	/// <summary>The text in English.</summary>
	public override string ToString() => _english ??= Write(false);

	/// <summary>Both one after the other.</summary>
	public static Phrase operator +(Phrase first, Phrase second)
		=> first.IsEmpty ? second : second.IsEmpty ? first : new([.. first._parts, .. second._parts]);

	/// <summary>All of them with <paramref name="separator"/> between.</summary>
	public static Phrase Join(string separator, IEnumerable<Phrase> phrases)
	{
		var between = Raw(separator);
		var joined = None;
		foreach (var phrase in phrases)
		{
			joined = joined.IsEmpty ? phrase : joined + between + phrase;
		}

		return joined;
	}

	/// <summary>A text without a translation: a name, a separator.</summary>
	public static Phrase Raw(string text) => Named(text, text);

	/// <summary>A name of the game: English in the log, as the client writes it in a window.</summary>
	public static Phrase Named(string english, string client) => english.Length == 0 ? None : new([(english, null, client)]);

	internal static Phrase Say(string sentence, object?[]? values) => sentence.Length == 0 ? None : new([(sentence, values, null)]);

	/// <summary>
	/// Joins the parts of the phrase into one text: with shown in the interface language with client names, otherwise
	/// in English. Values are put into the placeholders; phrases among them are translated along.
	/// </summary>
	private string Write(bool shown)
	{
		var text = string.Empty;
		foreach (var (sentence, values, name) in _parts)
		{
			var words = shown ? name ?? Loc.Get(sentence, sentence) : sentence;
			text += values == null ? words : string.Format(words, shown ? Array.ConvertAll(values, InLanguage) : values);
		}

		return text;
	}

	/// <summary>A phrase among the values speaks the language of the sentence it stands in.</summary>
	internal static object? InLanguage(object? value) => value is Phrase phrase ? phrase.Shown : value;
}
