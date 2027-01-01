using ECommons.DalamudServices;
using ECommons.GameHelpers;
using Lumina.Data.Files;
using Lumina.Data.Parsing.Layer;
using Lumina.Excel.Sheets;

namespace RotationSolver.Engine.Helpers;

/// <summary>
/// K10 "Standort auf dem Boden" (concept 21, A1231): the board is walked, so the space the player stands on tells which way of
/// a fork was taken where the window that opened fits both.
/// </summary>
/// <remarks>
/// The territory's <c>planmap.lgb</c> holds one pop point per space but the start on its <c>LVD_ROUTE…</c> layers (Daedalus
/// ee0fb359 walks all five boards by them). The drawn board's columns are the points' distinct x values, west to east, its rows
/// their distinct z values, north to south.
/// </remarks>
internal static partial class CrucibleRoute
{
	// The points of the board last asked for, per space (null: the start), and half the least distance between two of them -
	// nearer than that to one space is nearer to it than to any other. Null points: unread, unfitting or contradicted.
	private static (uint Board, Vector2?[]? Points, float Reach) _ground = (0, null, 0f);

	/// <summary>Whether the ground tells where the player stands on the board of this run.</summary>
	internal static bool GroundKnown => _lastBattle.Board != 0 && Boards.TryGetValue(_lastBattle.Board, out var route)
		&& Ground(_lastBattle.Board, route).Points != null;

	/// <summary>The space of the run's board the player stands on by the ground; -1 between spaces, in an arena or while the ground is unknown.</summary>
	internal static int StandingOn()
	{
		if (_lastBattle.Board == 0 || Player.Object is not { } player || !Boards.TryGetValue(_lastBattle.Board, out var route)
			|| Ground(_lastBattle.Board, route) is not { Points: { } points } ground)
		{
			return -1;
		}

		var at = new Vector2(player.Position.X, player.Position.Z);
		for (var i = 0; i < points.Length; i++)
		{
			if (points[i] is { } point && Vector2.Distance(point, at) < ground.Reach)
			{
				return i;
			}
		}

		return -1;
	}

	/// <summary>
	/// A window of <paramref name="kind"/> opened, and of the spaces ahead only <paramref name="space"/> fits it: a ground that
	/// puts the player on one that cannot be of that kind contradicts the game and is not read again for this board.
	/// </summary>
	private static void CheckGround(Board route, int space, Space kind)
	{
		if (StandingOn() is var on && on >= 0 && on != space && !CanBe(route.Nodes[on], kind))
		{
			_ground = (_lastBattle.Board, null, 0f);
			DefenseTrace.Line($"crucible route: the ground puts you on space {on}, the window on space {space} - the ground is not used on this board");
		}
	}

	/// <summary>
	/// Returns the spaces' places on the ground for the board, read once and kept until another board is asked; points
	/// are null when the ground could not be read or was dropped as contradicting the game.
	/// </summary>
	private static (uint Board, Vector2?[]? Points, float Reach) Ground(uint board, Board route)
	{
		if (_ground.Board != board)
		{
			_ground = ReadGround(board, route);
			DefenseTrace.Line($"crucible route: board {board} - " + (_ground.Points == null ? "no spaces on the ground"
				: $"{route.Nodes.Length - 1} spaces on the ground, you stand on one within {_ground.Reach:F1} yalms"));
		}

		return _ground;
	}

	/// <summary>
	/// Reads the spaces' places from the current zone's planmap.lgb - the pop ranges in its route layers - and matches
	/// them to the board's grid. Returns no points when the file is missing, they do not fit or reading fails.
	/// </summary>
	private static (uint Board, Vector2?[]? Points, float Reach) ReadGround(uint board, Board route)
	{
		var none = (board, (Vector2?[]?)null, 0f);
		try
		{
			var bg = Svc.Data.GetExcelSheet<TerritoryType>().GetRowOrDefault(Svc.ClientState.TerritoryType)?.Bg.ToString() ?? string.Empty;
			var level = bg.IndexOf("/level/", StringComparison.Ordinal);
			if (level < 0 || Svc.Data.GetFile<LgbFile>($"bg/{bg[..level]}/level/planmap.lgb") is not { } file)
			{
				return none;
			}

			var points = new List<Vector2>();
			foreach (var layer in file.Layers)
			{
				if (!layer.Name.StartsWith("LVD_ROUTE", StringComparison.Ordinal))
				{
					continue;
				}

				foreach (var thing in layer.InstanceObjects)
				{
					if (thing.Object is LayerCommon.PopRangeInstanceObject)
					{
						points.Add(new Vector2(thing.Transform.Translation.X, thing.Transform.Translation.Z));
					}
				}
			}

			return Fit(route, points) is { } placed ? (board, placed, Reach(placed)) : none;
		}
		catch (Exception ex)
		{
			DefenseTrace.Line($"crucible route: the board's ground was not read - {ex.Message}");
			return none;
		}
	}

	/// <summary>Every space but the start on its point - its column's x and its row's z -, each point taken once; null when they do not fit.</summary>
	private static Vector2?[]? Fit(Board route, List<Vector2> points)
	{
		SortedSet<int> columns = [], rows = [];
		var spaces = 0;
		for (var i = 0; i < route.Nodes.Length; i++)
		{
			if (route.Nodes[i].Kind == Space.Start)
			{
				continue;
			}

			if (route.Cells[i].X < 0)
			{
				return null;
			}

			_ = columns.Add(route.Cells[i].X);
			_ = rows.Add(route.Cells[i].Y);
			spaces++;
		}

		var xs = Steps(points.ConvertAll(static p => p.X), columns.Count);
		var zs = Steps(points.ConvertAll(static p => p.Y), rows.Count);
		if (points.Count != spaces || xs == null || zs == null)
		{
			return null;
		}

		List<int> column = [.. columns], row = [.. rows];
		var placed = new Vector2?[route.Nodes.Length];
		var free = new List<Vector2>(points);
		for (var i = 0; i < placed.Length; i++)
		{
			if (route.Nodes[i].Kind == Space.Start)
			{
				continue;
			}

			int x = column.IndexOf(route.Cells[i].X), z = row.IndexOf(route.Cells[i].Y);
			var found = free.FindIndex(p => xs.FindIndex(s => s.Contains(p.X)) == x && zs.FindIndex(s => s.Contains(p.Y)) == z);
			if (found < 0)
			{
				return null;
			}

			placed[i] = free[found];
			free.RemoveAt(found);
		}

		return placed;
	}

	// The values in `count` groups, ascending, cut at the widest gaps: the points of one row stand on nearly one line. Null
	// with too few values, or where a group would be wider than the gap that ends it.
	private static List<HashSet<float>>? Steps(List<float> values, int count)
	{
		values.Sort();
		if (count <= 0 || values.Count < count)
		{
			return null;
		}

		var gaps = new List<float>();
		for (var i = 1; i < values.Count; i++)
		{
			gaps.Add(values[i] - values[i - 1]);
		}

		gaps.Sort(static (a, b) => b.CompareTo(a));
		var least = count > 1 ? gaps[count - 2] : float.MaxValue;
		var groups = new List<HashSet<float>> { new() { values[0] } };
		var start = values[0];
		for (var i = 1; i < values.Count; i++)
		{
			if (values[i] - values[i - 1] >= least)
			{
				groups.Add([]);
				start = values[i];
			}
			else if (values[i] - start >= least)
			{
				return null;
			}

			_ = groups[^1].Add(values[i]);
		}

		return groups.Count == count ? groups : null;
	}

	/// <summary>
	/// Returns half the smallest distance between two placed spaces in yalms, within which the player counts as
	/// standing on one; half of float.MaxValue with fewer than two.
	/// </summary>
	private static float Reach(Vector2?[] placed)
	{
		var least = float.MaxValue;
		for (var i = 0; i < placed.Length; i++)
		{
			for (var j = i + 1; j < placed.Length; j++)
			{
				if (placed[i] is { } a && placed[j] is { } b)
				{
					least = Math.Min(least, Vector2.Distance(a, b));
				}
			}
		}

		return least / 2f;
	}
}
