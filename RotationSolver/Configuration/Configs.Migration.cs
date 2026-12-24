namespace RotationSolver.Configuration;

internal partial class Configs
{
	/// <summary>
	/// Carries the settings of a file of the format before nodes over field by field, whatever its <see cref="Version"/>: the
	/// stored values were read into today's type by name, so a setting that still exists keeps its value, a new one takes its
	/// default and a removed one is dropped. Upstream resets a file of another version to the defaults (A389).
	/// </summary>
	/// <param name="oldConfigs">The configuration as read from the file.</param>
	/// <returns>The same configuration at the current version.</returns>
	internal static Configs Migrate(Configs oldConfigs)
	{
		oldConfigs.Version = CurrentVersion;

		// The fork's own steps, counted apart from upstream's Version, so an upstream bump neither skips nor repeats them.
		if (oldConfigs.ForkVersion < 1)
		{
			// The interrupt and provoke delays still at upstream's old default of 0.5 to 1 s, unread from 2024 until A338,
			// are cut to the fork's default of none (A500): the delay is optional, and one never set is none.
			var oldDefault = new Vector2(0.5f, 1f);
			if (oldConfigs.InterruptDelay == oldDefault)
			{
				oldConfigs.InterruptDelay = Vector2.Zero;
			}

			if (oldConfigs.ProvokeDelay == oldDefault)
			{
				oldConfigs.ProvokeDelay = Vector2.Zero;
			}

			oldConfigs.ForkVersion = 1;
		}

		if (oldConfigs.ForkVersion < 2)
		{
			// The old file wrote every default out, so a value still at upstream's default was never chosen; it takes the
			// fork's (concept 18, A1484): a raise and the sprint after a fight that wait for nothing, and Lucid Dreaming at
			// a line where a healer keeps the MP of a raise.
			if (oldConfigs.RaiseDelay2 == new Vector2(3f, 3f))
			{
				oldConfigs.RaiseDelay2 = Vector2.Zero;
			}

			if (oldConfigs.NotInCombatDelay == new Vector2(2f, 3f))
			{
				oldConfigs.NotInCombatDelay = Vector2.Zero;
			}

			const int oldLucidLine = 6000;
			foreach (var line in oldConfigs.LucidDreamingMpThresholdScopes)
			{
				if (line.Value == oldLucidLine)
				{
					_ = oldConfigs.LucidDreamingMpThresholdScopes.TryRemove(line);
				}
			}

			oldConfigs.ForkVersion = 2;
		}

		return oldConfigs;
	}
}
