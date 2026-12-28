using Dalamud.Interface.ManagedFontAtlas;
using ECommons.DalamudServices;
using RebornMaterial;
using System.Text;

namespace RotationSolver.Engine.Localization;

// The font of the language list, which names each language in its own script (concept 24, "Speicher").
internal static partial class Loc
{
	// RebornMaterial adds the ideographic space to its extra glyphs as well.
	private const char BlankGlyph = '\u3000';

	private static IFontAtlas? _languageNameAtlas;
	private static IFontHandle? _languageNameFont;
	private static float _languageNameScale;

	/// <summary>
	/// The body font with the characters of the language names, for the time the list is drawn. The first call loads it
	/// in an atlas of its own, so no other window changes its font; it stays until the plugin unloads. Null while it
	/// loads: the list then shows in the current font.
	/// </summary>
	public static IDisposable? PushLanguageNames()
	{
		var scale = M3.TextScale;
		if (_languageNameFont == null || _languageNameScale != scale)
		{
			_languageNameFont?.Dispose();
			_languageNameScale = scale;
			_languageNameAtlas ??= Svc.PluginInterface.UiBuilder.CreateFontAtlas(FontAtlasAutoRebuildMode.Async, debugName: "LanguageNames");
			// Collected here: the fonts are built on another thread, and the texts read the settings.
			var glyphs = LanguageNameGlyphs();
			_languageNameFont = _languageNameAtlas.NewDelegateFontHandle(e => e.OnPreBuild(tk => AddLanguageNames(tk, scale, glyphs)));
		}

		return _languageNameFont.Available ? _languageNameFont.Push() : null;
	}

	private static ushort[] LanguageNameGlyphs()
	{
		var names = new StringBuilder().Append(BlankGlyph);
		foreach (var language in Enum.GetValues<PluginLanguage>())
		{
			if (Script(language) != null)
			{
				_ = names.Append(language.GetDescription());
			}
		}

		return names.ToString().ToGlyphRange(false, false);
	}

	private static void AddLanguageNames(IFontAtlasBuildToolkitPreBuild toolkit, float scale, ushort[] glyphs)
	{
		// The first variant of the file, the Japanese one: it holds every character of the names, and the game font next to
		// it is Japanese as well.
		var size = Svc.PluginInterface.UiBuilder.FontDefaultSizePx * scale;
		_ = toolkit.AddDalamudAssetFont(Dalamud.DalamudAsset.NotoSansCjkRegular, new SafeFontConfig
		{
			SizePx = size,
			GlyphRanges = glyphs,
			MergeFont = toolkit.AddDalamudDefaultFont(size),
		});
	}
}
