using Dalamud.Game;
using ECommons.DalamudServices;
using ECommons.GameHelpers;
using ECommons.Logging;
using Lumina.Excel.Sheets;
using System.Globalization;
using System.Text.RegularExpressions;

namespace RotationSolver.Engine.Helpers;

/// <summary>
/// The share of a hit a PvP target takes under its statuses: 0.5 under Rampart, 1.25 under Rampage (concept 25, "PvP:
/// Wechselwirkungen und Synergien", A1489). The status sheet states only the direction ("Damage taken is increased"); the
/// text of the PvP action that grants the status states the figure. Both are joined by the status' name, once a session,
/// from the client's English sheets, so a patch that changes a figure needs no change here.
/// </summary>
/// <remarks>
/// Guard counts only once it is halved (<see cref="GuardHalved"/>): a target under full Guard is chosen only by an action
/// that ignores, removes or halves it. A status whose figure no text states counts as 1, and so does every status until the
/// sheets are read.
/// </remarks>
internal static partial class PvPDamageTaken
{
	/// <summary>
	/// How a status changes the damage its bearer takes in PvP: share per stack (positive for more damage), most
	/// stacks, whether only its caster's hits count, the granting action, whether it halves Guard, and its duration in
	/// seconds.
	/// </summary>
	private readonly record struct Change(float PerStack, int MaxStacks, bool OwnOnly, uint ActionId, bool HalvesGuard, float Seconds);

	// Where an action states what a status does; the first named place wins.
	private enum Place { Heading, OwnAction, GrantingSentence }

	private const string EffectHeading = " Effect: ";

	/// <summary>
	/// What one action text says about a status: how reliable the place is where it stands, the stated percent, the
	/// most stacks, the action and its whole text.
	/// </summary>
	private readonly record struct Grant(Place Place, float Percent, int MaxStacks, uint ActionId, string Text);

	private static readonly Regex Increased = new(@"[Dd]amage taken (?:is|are) (?:also )?increased|damage taken are increased", RegexOptions.Compiled);
	private static readonly Regex Reduced = new(@"[Dd]amage taken (?:is|are) (?:also )?reduced|reducing damage taken|portion of damage taken", RegexOptions.Compiled);
	private static readonly Regex IncreasedForItsCaster = new(@"[Dd]amage taken from the [\w ]+ who applied this effect is increased", RegexOptions.Compiled);
	private static readonly Regex StatedShare = new(@"damage (?:taken|suffered) by (?<value>\d+)%", RegexOptions.Compiled);
	private static readonly Regex StatedOwnShare = new(@"damage (?:you deal|dealt to) target by (?<value>\d+)%", RegexOptions.Compiled);
	private static readonly Regex StatedStacks = new(@"\GDuration: \d+s Maximum Stacks: (?<value>\d+)", RegexOptions.Compiled);
	private static readonly Regex Whitespace = new(@"\s+", RegexOptions.Compiled);

	private static Dictionary<uint, Change>? _changes;
	// The zone of the last attempt: a failed read is tried again in the next one (A1869).
	private static int _requestedIn = -1;

	private static readonly Dictionary<ulong, float> _ofFrame = [];
	private static long _frame = long.MinValue;

	/// <summary>
	/// The factor on the player's damage against <paramref name="target"/>; 1 outside PvP. Kept for the frame: the target
	/// choice of every action asks for the same enemies. Game thread.
	/// </summary>
	public static float FactorOf(IBattleChara target)
	{
		if (!DataCenter.IsPvP || Changes() is not { } changes)
		{
			return 1f;
		}

		if (_frame != DataCenter.Frame)
		{
			_frame = DataCenter.Frame;
			_ofFrame.Clear();
		}

		if (_ofFrame.TryGetValue(target.GameObjectId, out var known))
		{
			return known;
		}

		var self = Player.Object?.GameObjectId ?? 0;
		var halved = GuardHalved(target);
		var factor = halved ? 1f - HalfGuard : 1f;
		foreach (ref readonly var status in target.GetStatuses())
		{
			if (status.StatusId != 0 && changes.TryGetValue(status.StatusId, out var change)
				&& (!change.OwnOnly || status.SourceObject.Id == self)
				// "Halves the defensive bonus of Guard instead": there its own figure does not apply.
				&& !(halved && change.HalvesGuard))
			{
				factor *= 1f + (change.PerStack * Math.Clamp((int)status.Param, 1, change.MaxStacks));
			}
		}

		_ofFrame[target.GameObjectId] = factor;
		return factor;
	}

	/// <summary>
	/// The damage that takes <paramref name="target"/> down: its HP and barrier over its factor. A halved Guard is left out
	/// for an action that ignores or removes Guard (<paramref name="throughGuard"/>).
	/// </summary>
	public static float DamageToKill(IBattleChara target, bool throughGuard = false)
	{
		var factor = FactorOf(target);
		if (throughGuard && GuardHalved(target))
		{
			factor /= 1f - HalfGuard;
		}

		return factor > 0f ? target.GetEffectiveHp() / factor : float.MaxValue;
	}

	/// <summary>
	/// Returns the PvP damage-taken table by status id, or null until it is read. The first call starts the reading in
	/// the background; if that fails, it stays null for the session.
	/// </summary>
	private static Dictionary<uint, Change>? Changes()
	{
		var zone = (int)DataCenter.TerritoryID;
		if (_changes == null && Interlocked.Exchange(ref _requestedIn, zone) != zone)
		{
			// Off the game thread: the pass over both sheets is longer than a frame.
			_ = System.Threading.Tasks.Task.Run(static () =>
			{
				try
				{
					if (Read() is not { } read)
					{
						return;
					}

					Volatile.Write(ref _changes, read);
					DefenseTrace.Line($"PvP damage taken: {read.Count} states with their figure from the action texts");
				}
				catch (Exception ex)
				{
					PluginLog.Warning($"Could not read the PvP damage-taken states: {ex.Message}");
				}
			});
		}

		return Volatile.Read(ref _changes);
	}

	/// <summary>
	/// Builds the PvP damage-taken table from the client's English action and status texts, joined by the status name;
	/// statuses without a stated figure are left out. Also stores Guard's share and duration and the counter figures.
	/// Null when a sheet could not be read.
	/// </summary>
	private static Dictionary<uint, Change>? Read()
	{
		Dictionary<uint, Change> changes = [];
		if (!EnglishSheet.TrySheet<Lumina.Excel.Sheets.Action>(out var actions) || !EnglishSheet.TrySheet<ActionTransient>(out var texts)
			|| !EnglishSheet.TrySheet<Lumina.Excel.Sheets.Status>(out var statuses))
		{
			return null;
		}

		List<(uint Id, string Name, string Text)> pvp = [];
		foreach (var row in actions)
		{
			if (row.IsPvP && texts.TryGetRow(row.RowId, out var text))
			{
				var plain = Whitespace.Replace(text.Description.ToString(), " ");
				if (StatedShare.IsMatch(plain) || StatedOwnShare.IsMatch(plain) || StatedCounter.IsMatch(plain))
				{
					var action = row.Name.ToString();
					pvp.Add((row.RowId, action, plain));
					if (action == "Guard")
					{
						_guardShare = Share(Figure(StatedShare.Match(plain)));
						_guardSeconds = Seconds(plain);
					}
				}
			}
		}

		foreach (var row in statuses)
		{
			ReadCounter(row.RowId, row.Name.ToString(), pvp);
			var text = Whitespace.Replace(row.Description.ToString(), " ");
			var ownOnly = IncreasedForItsCaster.IsMatch(text);
			var increased = ownOnly || Increased.IsMatch(text);
			if (!increased && !Reduced.IsMatch(text))
			{
				continue;
			}

			var name = row.Name.ToString();
			if (name.Length == 0 || name == "Guard")
			{
				continue;
			}

			Grant? best = null;
			foreach (var (actionId, actionName, actionText) in pvp)
			{
				if (GrantedBy(name, actionId, actionName, actionText, ownOnly) is { } grant && (best is not { } known || grant.Place < known.Place))
				{
					best = grant;
				}
			}

			if (best is { } found)
			{
				var share = Share(found.Percent);
				changes[row.RowId] = new Change(increased ? share : -share, found.MaxStacks, ownOnly, found.ActionId,
					HalvesGuard.IsMatch(found.Text), Seconds(found.Text));
			}
		}

		return changes;
	}

	// Where an action's text states what the status does: under its own heading ("Catalyze Effect: ..."), in the text of the
	// action of the same name (Rampart), or after the sentence that grants it ("Grants Protect to self ..."). The nearest
	// of the three wins.
	private static Grant? GrantedBy(string status, uint actionId, string actionName, string text, bool ownOnly)
	{
		Place place;
		int start, end = text.Length;
		var heading = text.IndexOf(status + EffectHeading, StringComparison.Ordinal);
		if (heading >= 0)
		{
			place = Place.Heading;
			start = heading;
			var after = heading + status.Length + EffectHeading.Length;
			end = Math.Min(IndexOrEnd(text, " Additional Effect: ", after), IndexOrEnd(text, " Duration: ", after));
		}
		else if (IsActionOf(status, actionName))
		{
			place = Place.OwnAction;
			start = 0;
		}
		else
		{
			var granted = Regex.Match(text, @"(?:Grants|[Aa]fflicts target with|Creates an?) [^.]*?" + Regex.Escape(status) + @"\b",
				RegexOptions.CultureInvariant);
			if (!granted.Success)
			{
				return null;
			}

			place = Place.GrantingSentence;
			start = granted.Index + granted.Length;
		}

		var share = (ownOnly ? StatedOwnShare : StatedShare).Match(text, start, end - start);
		if (!share.Success)
		{
			return null;
		}

		var stacks = StatedStacks.Match(text, Math.Min(text.Length, share.Index + share.Length + 1));
		return new Grant(place, Figure(share), stacks.Success ? Math.Max(1, (int)Figure(stacks)) : 1, actionId, text);
	}

	// Rampart grants Rampart, Hissatsu: Chiten grants Chiten.
	private static bool IsActionOf(string status, string actionName)
	{
		return actionName == status || actionName.EndsWith(": " + status, StringComparison.Ordinal);
	}

	/// <summary>
	/// Returns the position of a part in the text from the given index on, or the text's length when it does not occur.
	/// </summary>
	private static int IndexOrEnd(string text, string part, int from)
	{
		var index = text.IndexOf(part, from, StringComparison.Ordinal);
		return index < 0 ? text.Length : index;
	}

	private static float Share(float percent) => percent / 100f;

	private static float Figure(Match match)
	{
		return float.Parse(match.Groups["value"].Value, CultureInfo.InvariantCulture);
	}
}
