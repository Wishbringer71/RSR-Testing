using RotationSolver.Rotations.Limited.Beastmaster;
using Dalamud.Interface;
using ECommons.DalamudServices;
using RebornMaterial;
namespace RotationSolver.UI.Windows;

/// <summary>
/// Shows, while a Crucible board's team screen is open and the beastmaster rotation runs, the goal of the runs to
/// choose, the recommended team with reasons, and a button that applies it, or Start once the team matches, which
/// starts the board. Nothing changes without a click.
/// </summary>
internal sealed class CrucibleTeamWindow : RecommendationWindow
{
	/// <summary>
	/// Creates the Crucible team window under its fixed title; it opens and closes with DrawConditions, asked by
	/// RecommendationWindow.
	/// </summary>
	public CrucibleTeamWindow() : base("RSR - Crucible team")
	{
	}

	public override bool DrawConditions()
	{
		return Svc.ClientState.IsLoggedIn && DataCenter.CurrentRotation is BeastmasterRotation
			&& BeastmasterRotation.CrucibleTeamRecommendation.Count > 0;
	}

	// A804: the goals of a run, in the order of CrucibleGoal.
	private static M3Segment[] Goals => _goalsPerLanguage.Value;

	private static readonly PerLanguage<M3Segment[]> _goalsPerLanguage = new(static () => [
		new(Loc.Text("Level"), Tooltip: Loc.Text("Every familiar up to the board's cap, the lowest first; above it only while the team is endangered. With none here, the next board that levels them.")),
		new(Loc.Text("Safe win"), Tooltip: Loc.Text("The full team, the lowest as long as passing is safe; stronger ones while it is endangered or unmeasured.")),
		new(Loc.Text("Score"), Tooltip: Loc.Text("The strongest, as few as are not endangered; a team of one kin where it scores more.")),
	]);

	// A821: the segments of the goals offered on this board, rebuilt only when the offer changes.
	private (bool Level, bool SafeWin, bool Score) _offered;
	private readonly List<M3Segment> _shown = [];
	private readonly List<CrucibleGoal> _shownGoals = [];
	private M3Segment[] _shownArray = [];

	/// <summary>
	/// Draws the Crucible team window: the goals offered on this board, the recommended team with who stays, joins or
	/// leaves and why, and one button. Picking a goal saves the settings. The button applies the team, or starts the
	/// board once the team matches and the board can start; no request is sent without a click.
	/// </summary>
	protected override void DrawContent()
	{
		using (Section("crucible_goal", Loc.Text("Goal of the runs"), FontAwesomeIcon.Flag, Loc.Text("Kept until you change it; the team follows it, the board always plays safe, then for points")))
		{
			// A821: only the goals that hold on this board, the one played on it marked; the chosen one stays saved.
			var offered = BeastmasterRotation.CrucibleGoalsOffered;
			if (offered != _offered)
			{
				_offered = offered;
				_shown.Clear();
				_shownGoals.Clear();
				for (var i = 0; i < Goals.Length; i++)
				{
					if ((CrucibleGoal)i switch { CrucibleGoal.Level => offered.Level, CrucibleGoal.Score => offered.Score, _ => offered.SafeWin })
					{
						_shown.Add(Goals[i]);
						_shownGoals.Add((CrucibleGoal)i);
					}
				}

				_shownArray = [.. _shown];
			}

			var played = BeastmasterRotation.CrucibleGoalPlayed;
			var picked = Choice("##crucible_goal", _shownArray, _shownGoals.IndexOf(played));
			if (picked >= 0 && picked < _shownGoals.Count && _shownGoals[picked] != BeastmasterRotation.CrucibleGoalNow
				&& DataCenter.CurrentRotation is { } rotation && BeastmasterRotation.ChooseCrucibleGoal(rotation, _shownGoals[picked]))
			{
				Service.Config.Save();
			}

			Note(Goals[(int)played].Tooltip ?? string.Empty);
			if (!BeastmasterRotation.CrucibleGoalWhyNot.IsEmpty)
			{
				Note(BeastmasterRotation.CrucibleGoalWhyNot.Shown);
			}
		}

		var picks = BeastmasterRotation.CrucibleTeamRecommendation;
		var team = BeastmasterRotation.CrucibleTeamNow();
		var wanted = new List<BeastmasterPet>();
		using (Section("crucible_team", Loc.Text("Team for this board"), FontAwesomeIcon.Users, Loc.Text("{0} familiars", picks.Count)))
		{
			using (var list = List("##crucible_team_picks", picks.Count))
			{
				for (var i = 0; i < picks.Count; i++)
				{
					list.Item(i);
					var pick = picks[i];
					wanted.Add(pick.Pet);
					Line(BeastmasterRotation.FamiliarName(pick.Pet), pick.InTeam ? Loc.Text("in team") : Loc.Text("joins"), pick.InTeam ? M3Severity.Info : M3Severity.Success);
					Note(pick.Why.Shown);
				}
			}

			// A816: who leaves has no reason of its own (the reason stands with who joins) - one line for all of them.
			var leaving = new List<string>();
			foreach (var member in team)
			{
				if (!wanted.Contains(member))
				{
					leaving.Add(BeastmasterRotation.FamiliarName(member));
				}
			}

			if (leaving.Count > 0)
			{
				Line(string.Join(", ", leaving), Loc.Text("leaves"), M3Severity.Warning);
			}

			if (!BeastmasterRotation.CrucibleTeamSizeNote.IsEmpty)
			{
				Note(BeastmasterRotation.CrucibleTeamSizeNote.Shown);
			}
		}

		Footer();

		// A821: with the team as recommended there is nothing to apply - "Start" starts the board, with the event the
		// game's start button sends, measured in a trace (A846, concept 21, K7).
		var ready = picks.Count > 0 && !BeastmasterRotation.CrucibleTeamRequestRunning && team.Count == wanted.Count
			&& wanted.TrueForAll(team.Contains);
		var whyNoStart = Phrase.None;
		if (ready && BeastmasterRotation.CanStartCrucibleBoard(out whyNoStart))
		{
			if (Action("##crucible_team_start", Loc.Text("Start"), FontAwesomeIcon.Play, true))
			{
				BeastmasterRotation.StartCrucibleBoard();
			}
		}
		else if (ready)
		{
			Line(Loc.Text("Team ready"), whyNoStart.Shown, M3Severity.Success);
		}
		else if (Action("##crucible_team_apply", Loc.Text("Apply"), FontAwesomeIcon.Check, picks.Count > 0))
		{
			BeastmasterRotation.RequestCrucibleTeam(wanted);
		}

		Note(BeastmasterRotation.CrucibleTeamStatus.Shown);
	}
}
