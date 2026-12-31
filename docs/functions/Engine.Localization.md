# Engine.Localization

<!-- Written by function_docs.py; changes here are overwritten. -->

Übersetzung der Texte im Fenster.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

## Loc

The font of the language list, which names each language in its own script (concept 24, "Speicher"). (beschrieben)

[Loc.LanguageNames.cs](../../RotationSolver/Engine/Localization/Loc.LanguageNames.cs) · [Loc.WindowTexts.cs](../../RotationSolver/Engine/Localization/Loc.WindowTexts.cs) · [Loc.cs](../../RotationSolver/Engine/Localization/Loc.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AddLanguageNames(IFontAtlasBuildToolkitPreBuild, float, ushort\[\]) | Adds the default font at the given scale to the font atlas and merges in the given glyphs from the CJK font, so the language list can show every name in its own script. | beschrieben |
| ApplyFonts() | Hands the interface fonts the extra characters the current language's texts need, only for Chinese, Japanese and Korean; other languages clear them. Does nothing until the language changes again. | beschrieben |
| Code(PluginLanguage) | Returns the language code under which the text table is stored; "en" for English, Auto and anything unknown. | beschrieben |
| FromDalamud(string?) | Maps Dalamud's language code to an interface language, ignoring case. An unknown or missing code gives Simplified Chinese on a Chinese game client and English elsewhere. | beschrieben |
| Get(string, string) | Returns the text for the key in the current interface language, or the English text given when there is no table or no entry. Picks up a changed language first. | beschrieben |
| GetClientLanguage() | = DalamudReflector.TryGetDalamudStartInfo(out var startInfo, Svc.PluginInterface) ? startInfo.Language.ToString() : Svc.ClientState.ClientLanguage.ToString() | abgeleitet |
| GetDalamudLanguage() | Returns Dalamud's interface language code, or null when the plugin interface is missing or cannot be read. | beschrieben |
| IsChineseClient | = \_chineseClient ??= GetClientLanguage() is "Chinese" or "ChineseSimplified" | abgeleitet |
| LanguageNameGlyphs() | Builds the glyph range for the names of the languages written in Chinese, Japanese or Korean script, plus the ideographic space. | beschrieben |
| Name\`1(T) | Returns the translated display name of an enum value, or the member's identifier when there is no translation. | beschrieben |
| PushLanguageNames() | The body font with the characters of the language names, for the time the list is drawn. | beschrieben |
| Refresh() | Checks whether the language setting or Dalamud's language has changed and, if so, loads the matching text table, sets Current and raises Version, by which readers notice the change. Cheap when nothing changed. | beschrieben |
| Say(PhraseHandler) | = Phrase.Say(sentence.Key, sentence.Values) | abgeleitet |
| Say(string) | A reason that goes to a window and to the log ( Phrase). The argument has to be a constant or an interpolated string; the sentence without its values is the key. | beschrieben |
| Script(PluginLanguage) | Returns the CJK script whose extra glyphs a language needs; null for languages the default font covers. | beschrieben |
| Text(string) | The text in the language of the interface. The argument has to be a constant. | beschrieben |
| Text(string, object?\[\]) | The same with values in the placeholders, which each language puts where its sentence needs them. | beschrieben |
| TypeKey(Type) | = \_typeKeys.GetOrAdd(type, static t =\> t.DeclaringType == null ? t.Name : TypeKey(t.DeclaringType) + "." + t.Name) | abgeleitet |

## PerLanguage`1

A list with texts that is built once: on the first read, and again when the language changes. Built at load it would stay in the language of that moment. (beschrieben)

[Loc.WindowTexts.cs](../../RotationSolver/Engine/Localization/Loc.WindowTexts.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Value | Returns the built value, building it on the first read and again whenever the interface language has changed since; otherwise the kept one. | beschrieben |

## Phrase

A reason for two readers: English in the log ( ToString), the language of the interface in a window ( Shown). The sentence and its values stay apart until one of them asks (concept 24, "Begründungen, die Fenster und Protokoll zugleich tragen", A1306). (beschrieben)

[Phrase.cs](../../RotationSolver/Engine/Localization/Phrase.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| InLanguage(object?) | A phrase among the values speaks the language of the sentence it stands in. | beschrieben |
| IsEmpty | True where nothing is said. | beschrieben |
| Join(string, IEnumerable\<Phrase\>) | All of them with separator between. | beschrieben |
| Named(string, string) | A name of the game: English in the log, as the client writes it in a window. | beschrieben |
| operator +(Phrase, Phrase) | Both one after the other. | beschrieben |
| Phrase((string, object?\[\]?, string?)\[\]) | = \_parts = parts | abgeleitet |
| Raw(string) | A text without a translation: a name, a separator. | beschrieben |
| Say(string, object?\[\]?) | = sentence.Length == 0 ? None : new(\[(sentence, values, null)\]) | abgeleitet |
| Shown | The text in the language of the interface. | beschrieben |
| ToString() | The text in English. | **verlässlich** |
| Write(bool) | Joins the parts of the phrase into one text: with shown in the interface language with client names, otherwise in English. Values are put into the placeholders; phrases among them are translated along. | beschrieben |

## PhraseHandler

Takes an interpolated string apart: the sentence with a placeholder for each value, and the values. The sentence is the key of the translation; the source generator derives the same key from the code (LocalizationKeys.WindowTexts.cs, held together by Localization/Fork/SelfTest.cs). (beschrieben)

[PhraseHandler.cs](../../RotationSolver/Engine/Localization/PhraseHandler.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Append(object?, string) | Adds a numbered placeholder with the given alignment and format to the translation key and stores the value for it. | beschrieben |
| AppendFormatted(object?) | = Append(value, string.Empty) | abgeleitet |
| AppendFormatted(object?, int) | = Append(value, "," + alignment) | abgeleitet |
| AppendFormatted(object?, int, string?) | = Append(value, "," + alignment + ":" + format) | abgeleitet |
| AppendFormatted(object?, string?) | = Append(value, ":" + format) | abgeleitet |
| AppendLiteral(string) | = \_ = \_key.Append(text.Replace("{", "{{").Replace("}", "}}")) | abgeleitet |
| Key | = \_key.ToString() | abgeleitet |
| Values | = \[.. \_values\] | abgeleitet |

## PluginLanguage

The languages the interface can be shown in; Auto follows Dalamud's own language setting. The descriptions are the names shown in the settings. (beschrieben)

[Loc.cs](../../RotationSolver/Engine/Localization/Loc.cs)
