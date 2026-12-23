using Dalamud.Game;
using ECommons.DalamudServices;
using Lumina.Excel.Sheets;

namespace RotationSolver.Engine.Helpers;

/// <summary>
/// The names of enemies as a window shows them (concept 24, "Begründungen, die Fenster und Protokoll zugleich tragen", A1354).
/// </summary>
internal static class EnemyNames
{
	/// <summary>
	/// The name in the client's language. The German sheet leaves its endings to the sentence - "recht[a] Klaue", "Gogo [t]
	/// Mime" - and this is the plain form, the nominative: "rechte Klaue", "Gogo der Mime". Empty without a name.
	/// </summary>
	internal static string Shown(BNpcName row)
	{
		var name = row.Singular.ExtractText();
		return Svc.ClientState.ClientLanguage == ClientLanguage.German ? Nominative(name, row.Pronoun) : name;
	}

	/// <summary><paramref name="gender"/> as the German sheet numbers it: 0 masculine, 1 feminine, 2 neuter.</summary>
	internal static string Nominative(string name, sbyte gender)
	{
		if (!name.Contains('['))
		{
			return name;
		}

		var article = gender switch { 1 => "die", 2 => "das", _ => "der" };
		var ending = name.Contains("[t]", StringComparison.Ordinal) ? "e" : gender switch { 1 => "e", 2 => "es", _ => "er" };
		return name.Replace("[t]", article, StringComparison.Ordinal).Replace("[a]", ending, StringComparison.Ordinal)
			.Replace("[p]", string.Empty, StringComparison.Ordinal);
	}
}
