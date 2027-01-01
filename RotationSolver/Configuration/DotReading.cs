namespace RotationSolver.Configuration;

/// <summary>
/// What one enemy damage over time on a party member was seen to do in one area - learned in play over every session
/// (concept 08, "Schaden über Zeit: HoT gegen DoT", A432).
/// </summary>
/// <remarks>
/// The strength is an amount of HP per tick, not a share of the member's maximum: a tank loses the same amount and a
/// smaller share, so the share is taken per member when it is read. Both figures keep the highest seen within a game
/// version, like the other learned tables: a tick a barrier swallowed in part, a tank's mitigation or a status cut short by
/// its mechanic would pull a mean below what the damage over time can do, and the reading is the one that decides before
/// the first tick has been measured - the party's safety first (A432).
/// <para>Per game version (concept 08, "Spielversion", A1043): each figure has two layers, each with its version - the
/// running one and the version before's. The first tick, or end, measured in a new version moves that figure's running
/// layer to the place before, where it holds any, and starts a new one; until it holds a reading, the one before counts. A
/// patch that weakened the damage over time would otherwise keep laying a heal over time before its first tick on every
/// application, for good - learned data must not stand unchallenged (concept 13, rule 5). A figure too
/// low costs no more than the lead before the first tick: the measured tick decides from then on, and the heal thresholds
/// hold throughout. The fields of before A1043 are the running layers, so an older RSR reads and writes them as before.</para>
/// </remarks>
internal sealed class DotReading
{
	// One layer of a figure: the game version it is of (empty before A1043, the oldest), how many readings, the highest.
	private readonly record struct Layer(string Game, int Count, float Value);

	/// <summary>Ticks measured while one instance of this status was the only enemy damage over time on the member.</summary>
	public int Ticks { get; set; }

	/// <summary>The highest of them, in HP.</summary>
	public float TickAmount { get; set; }

	/// <summary>The game version of <see cref="Ticks"/>; empty for ticks learned before A1043.</summary>
	public string TickGame { get; set; } = string.Empty;

	/// <summary>The ticks of the version before <see cref="TickGame"/> that measured any.</summary>
	public int PreviousTicks { get; set; }

	/// <summary>The highest of them, in HP.</summary>
	public float PreviousTickAmount { get; set; }

	/// <summary>Their game version.</summary>
	public string PreviousTickGame { get; set; } = string.Empty;

	/// <summary>Times the status was seen to end, from its start, where it states no end of its own.</summary>
	public int Ends { get; set; }

	/// <summary>The longest of them, in seconds.</summary>
	public float Lifetime { get; set; }

	/// <summary>The game version of <see cref="Ends"/>; empty for ends seen before A1043.</summary>
	public string EndGame { get; set; } = string.Empty;

	/// <summary>The ends of the version before <see cref="EndGame"/> that saw any.</summary>
	public int PreviousEnds { get; set; }

	/// <summary>The longest of them, in seconds.</summary>
	public float PreviousLifetime { get; set; }

	/// <summary>Their game version.</summary>
	public string PreviousEndGame { get; set; } = string.Empty;

	/// <summary>The strength that counts, with its version: the running layer once it measured a tick, else the one before.</summary>
	internal (int Ticks, float Amount, string Game) TickRead()
	{
		return Ticks > 0 ? (Ticks, TickAmount, TickGame) : (PreviousTicks, PreviousTickAmount, PreviousTickGame);
	}

	/// <summary>The lifetime that counts, with its version: the running layer once it saw an end, else the one before.</summary>
	internal (int Ends, float Lifetime, string Game) EndRead()
	{
		return Ends > 0 ? (Ends, Lifetime, EndGame) : (PreviousEnds, PreviousLifetime, PreviousEndGame);
	}

	/// <summary>One more tick, measured in <paramref name="game"/> (null while the version cannot be read).</summary>
	public void AddTick(float amount, string? game)
	{
		var (running, before) = Add(new(TickGame, Ticks, TickAmount), new(PreviousTickGame, PreviousTicks, PreviousTickAmount),
			amount, game);
		SetTick(running, before);
	}

	/// <summary>One more end, seen in <paramref name="game"/> (null while the version cannot be read).</summary>
	public void AddEnd(float seconds, string? game)
	{
		var (running, before) = Add(new(EndGame, Ends, Lifetime), new(PreviousEndGame, PreviousEnds, PreviousLifetime),
			seconds, game);
		SetEnd(running, before);
	}

	/// <summary>A copy, for a save that writes off the game thread.</summary>
	public DotReading Copy()
	{
		var copy = new DotReading();
		copy.SetTick(new(TickGame, Ticks, TickAmount), new(PreviousTickGame, PreviousTicks, PreviousTickAmount));
		copy.SetEnd(new(EndGame, Ends, Lifetime), new(PreviousEndGame, PreviousEnds, PreviousLifetime));
		return copy;
	}

	/// <summary>
	/// The merge a save applies with the file, per figure: running is the layer of the newest version, before it the newest
	/// older layer that holds readings; layers of one version join at their higher values. So a save lowers nothing within
	/// a version and brings no reading from two versions back to the place before.
	/// </summary>
	public static DotReading Higher(DotReading first, DotReading second)
	{
		var merged = new DotReading();
		var (tick, tickBefore) = Merge(new(first.TickGame, first.Ticks, first.TickAmount),
			new(first.PreviousTickGame, first.PreviousTicks, first.PreviousTickAmount),
			new(second.TickGame, second.Ticks, second.TickAmount),
			new(second.PreviousTickGame, second.PreviousTicks, second.PreviousTickAmount));
		merged.SetTick(tick, tickBefore);
		var (end, endBefore) = Merge(new(first.EndGame, first.Ends, first.Lifetime),
			new(first.PreviousEndGame, first.PreviousEnds, first.PreviousLifetime),
			new(second.EndGame, second.Ends, second.Lifetime),
			new(second.PreviousEndGame, second.PreviousEnds, second.PreviousLifetime));
		merged.SetEnd(end, endBefore);
		return merged;
	}

	// A reading in another version than the running layer's moves it to the place before, where it holds any; an unreadable
	// version moves nothing, and its reading joins the running layer.
	private static (Layer Running, Layer Before) Add(Layer running, Layer before, float value, string? game)
	{
		if (game != null && game != running.Game)
		{
			if (running.Count > 0)
			{
				before = running;
			}

			running = new(game, 0, 0f);
		}

		return (running with { Count = running.Count + 1, Value = Math.Max(running.Value, value) }, before);
	}

	/// <summary>
	/// Joins the two layers of two readings: the newest game version becomes the running layer and the newest older
	/// version with readings the one before. Layers of one version keep the higher count and the higher value.
	/// </summary>
	private static (Layer Running, Layer Before) Merge(Layer a, Layer b, Layer c, Layer d)
	{
		// Running: the layer of the newer version of the two running ones; of one version, both joined.
		var order = string.CompareOrdinal(a.Game, c.Game);
		var running = order == 0 ? Join(a, c) : order > 0 ? a : c;
		var before = new Layer(string.Empty, 0, 0f);
		foreach (var layer in (ReadOnlySpan<Layer>)[a, b, c, d])
		{
			if (layer.Count == 0)
			{
				continue;
			}

			var age = string.CompareOrdinal(layer.Game, running.Game);
			if (age == 0)
			{
				// Of the running version, wherever it stood: its readings stay with it.
				running = Join(running, layer);
			}
			else if (age < 0)
			{
				var against = before.Count == 0 ? 1 : string.CompareOrdinal(layer.Game, before.Game);
				before = against > 0 ? layer : against == 0 ? Join(before, layer) : before;
			}
		}

		return (running, before);
	}

	// Two layers of one version: the readings counted as the larger count, the higher value kept.
	private static Layer Join(Layer one, Layer other)
	{
		return new(one.Game, Math.Max(one.Count, other.Count), Math.Max(one.Value, other.Value));
	}

	/// <summary>Writes the running and the previous layer of the tick strength into the stored properties.</summary>
	private void SetTick(Layer running, Layer before)
	{
		(TickGame, Ticks, TickAmount) = (running.Game, running.Count, running.Value);
		(PreviousTickGame, PreviousTicks, PreviousTickAmount) = (before.Game, before.Count, before.Value);
	}

	/// <summary>Writes the running and the previous layer of the status lifetime into the stored properties.</summary>
	private void SetEnd(Layer running, Layer before)
	{
		(EndGame, Ends, Lifetime) = (running.Game, running.Count, running.Value);
		(PreviousEndGame, PreviousEnds, PreviousLifetime) = (before.Game, before.Count, before.Value);
	}
}

/// <summary>The enemy damage over time learned in one area, by status id.</summary>
internal sealed class DotArea
{
	/// <summary>The readings, by status id.</summary>
	public Dictionary<uint, DotReading> Statuses { get; set; } = [];

	/// <summary>A deep copy, for a save that writes off the game thread.</summary>
	public DotArea Copy()
	{
		var copy = new DotArea();
		foreach (var (id, reading) in Statuses)
		{
			copy.Statuses[id] = reading.Copy();
		}

		return copy;
	}

	/// <summary>Every status of both, each by <see cref="DotReading.Higher"/> - the merge a save applies with the file.</summary>
	public static DotArea Merge(DotArea first, DotArea second)
	{
		var merged = first.Copy();
		foreach (var (id, reading) in second.Statuses)
		{
			merged.Statuses[id] = merged.Statuses.TryGetValue(id, out var known)
				? DotReading.Higher(known, reading)
				: reading.Copy();
		}

		return merged;
	}
}
