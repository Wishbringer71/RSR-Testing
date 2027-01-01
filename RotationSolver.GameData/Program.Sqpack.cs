namespace RotationSolver.GameData;

/// <summary>Where the game data is read from.</summary>
public partial class Program
{
	/// <summary>
	/// The game's sqpack directory, or null when none of the sources names an existing one.
	/// </summary>
	/// <remarks>
	/// Where the game sits is a fact about the machine, not about the repository. A constant here
	/// holds for exactly one installation and fails everywhere else with a Lumina exception that
	/// names neither the path nor the remedy, so the caller gets an explicit answer instead.
	/// <para>
	/// Order: the argument beats the environment variable, which beats the usual install
	/// locations, which beat the constant, the last resort. Each candidate may name the game folder or sqpack itself,
	/// because both spellings are what a person has at hand.
	/// </para>
	/// </remarks>
	private static string? ResolveSqpackPath(string[] args)
	{
		string?[] candidates =
		[
			args.Length > 0 ? args[0] : null,
			Environment.GetEnvironmentVariable("FFXIV_GAME_PATH"),
			@"C:\Program Files (x86)\SquareEnix\FINAL FANTASY XIV - A Realm Reborn\game",
			@"C:\Program Files (x86)\Steam\steamapps\common\FINAL FANTASY XIV Online\game",
			@"C:\Spiele\SquareEnix\FINAL FANTASY XIV - A Realm Reborn\game",
			@"C:\FF14\game\sqpack",
		];

		foreach (var candidate in candidates)
		{
			if (string.IsNullOrWhiteSpace(candidate))
			{
				continue;
			}

			var trimmed = candidate.Trim().Trim('"');
			// Accept either spelling: the game folder, or the sqpack folder inside it.
			var direct = Path.Combine(trimmed, "sqpack");
			if (Directory.Exists(direct))
			{
				return direct;
			}

			if (Directory.Exists(trimmed) &&
				string.Equals(Path.GetFileName(trimmed.TrimEnd(Path.DirectorySeparatorChar)),
					"sqpack", StringComparison.OrdinalIgnoreCase))
			{
				return trimmed;
			}
		}

		return null;
	}
}
