namespace RotationSolver.Rotations.Limited.Beastmaster;

/// <summary>Concept 01, Beastmaster: the trace lines of the horns and the state, and what is followed on every frame.</summary>
public sealed partial class BST_Reborn
{
	// One line per decision: the choice is asked every frame until the familiar is out.
	private static void TraceHorn(string line)
	{
		var now = DateTime.UtcNow;
		if (line == _lastHornTrace && (now - _lastHornTraceAt).TotalSeconds < DataCenter.DefaultGCDTotal)
		{
			return;
		}

		_lastHornTrace = line;
		_lastHornTraceAt = now;
		DefenseTrace.Line(line);
	}

	private static string _lastHornTrace = string.Empty;
	private static DateTime _lastHornTraceAt = DateTime.MinValue;

	// A530: whether the hold for this cover has been written once.
	private static bool _coverHoldTraced;

	// A530: the enemy and the time of the last Capture line.
	private static ulong _captureTracedId;
	private static DateTime _captureTracedAt = DateTime.MinValue;

	// What the horn choice and Capture read (concept 01, "Zustandszeile", A489).
	private readonly record struct BeastmasterState(BeastmasterPet First, BeastmasterPet Second, BeastmasterPet Third,
		HornOrder Out, bool BySituation, bool BetweenFights, bool Capture, bool CaptureEnabled, bool ListLoaded, string Catalog,
		bool LeastHpFirst);

	private static BeastmasterState? _lastState;

	// One line whenever that changes. On 02.11.2026 RSR called 28 horns in an hour with every rule built (b83dc3ce9) and
	// no rule wrote a line or built the catalog; the files could not tell empty slots from a switch that was off.
	private void TraceState()
	{
		var state = new BeastmasterState(PetOnHorn(HornOrder.FirstBattlehorn), PetOnHorn(HornOrder.SecondBattlehorn),
			PetOnHorn(HornOrder.ThirdBattlehorn), (HornOrder)ActiveBattlehorn, HornBySituation, HornsBetweenFights, CaptureFamiliars,
			CapturePvE.IsEnabled, FamiliarListLoaded, FamiliarCatalogState, DataCenter.NoTankNoHealerBeside);
		if (state == _lastState)
		{
			return;
		}

		_lastState = state;
		DefenseTrace.Line($"beastmaster state: horns {state.First}, {state.Second}, {state.Third} | out {state.Out}"
			+ $" | choose by the situation {state.BySituation} | set between fights {state.BetweenFights}"
			+ $" | capture {state.Capture}, action enabled {state.CaptureEnabled}"
			+ $" | familiar list loaded {state.ListLoaded} | catalog {state.Catalog}"
			+ $" | least HP first (no tank, no healer beside you) {state.LeastHpFirst}");
	}

	/// <summary>
	/// Runs the per-frame upkeep of the Beastmaster rotation: capture, familiar hits, enmity, relief, poison and
	/// retreat tracking, Crucible items and familiar revival as far as switched on, TP recording on a board, and the
	/// fight counter.
	/// </summary>
	protected override void UpdateInfo()
	{
		base.UpdateInfo();

		// A2 (A523): the mark of Capture, its landing and the pact, followed while Capture is on.
		if (CaptureFamiliars)
		{
			WatchCapture();
		}

		FollowFamiliarHits(FamiliarLeaving);
		FollowEnmity();
		FollowRelief();
		CheckPoisonRetreat(FamiliarLeaving);
		RetreatBeforeNextFight();
		if ((UseCrucibleSafetyItems || UseCrucibleDamageItems) && DataCenter.State)
		{
			UseCrucibleItems(Service.Config.UseHpPotionsPercent, FamiliarLossAhead(Familiar),
				Math.Max(FamiliarLossAhead(Familiar, true), PoisonForPotion), UseCrucibleSafetyItems,
				UseCrucibleDamageItems);
		}
		// A1019: a fallen familiar revived on the board, between fights.
		if (UseCrucibleSafetyItems && DataCenter.State && !InCombat)
		{
			ReviveFallenFamiliar();
		}

		// A1026: the TP gauge, for what TP accumulation and recovery bring.
		if (DataCenter.IsInCrucible)
		{
			CrucibleBoard.RecordPlayerTP((int)TPCount);
		}

		CountFight();
	}

	// A681: the reasons the game has refused Away for, each traced once.
	private static readonly HashSet<uint> _awayRefusals = [];

	// A576: what happens between fights, RSR on or off - "Turn off after combat ends" turned RSR off 30 s after each fight,
	// and the Crucible's horn screen, team screen, campsite and shop came later; none of them ran.
	protected override void UpdateServices()
	{
		base.UpdateServices();

		// A804, A806: the goal of the run, read by the team recommendation.
		// The old setting is removed on the first frame of this build, before any button could set the goal; the combo of
		// the new one has stored its default by then, so its presence tells nothing.
		if (Service.Config.RotationConfigurations.Remove(LaggingSettingBefore, out var lagging)
			&& string.Equals(lagging, bool.FalseString, StringComparison.OrdinalIgnoreCase))
		{
			_ = ChooseCrucibleGoal(this, CrucibleGoal.Score);
			Service.Config.Save();
		}

		CrucibleGoalNow = CrucibleGoal;

		// B5 (A522): the judgement of a sent assignment every frame, in combat or not.
		_ = BattlehornAssignmentPending;
		// Stage 1 of the Crucible (A548) and what the fights here showed (B5): in a fight they read the hostile list, which
		// is built only while RSR is on or an automatic start is set; out of a fight they follow the board and the area.
		if (!InCombat || DataCenter.HostileListLive)
		{
			FollowCrucible();
			RecordFight();
		}

		// K8 step 3 (A714): Reraise, followed whether RSR is on or off.
		FollowReraise();

		// A change by hand, then, out of combat, the horns for the next fight; B5 reads the next enemy from the hostile list.
		WatchHand();
		if (HornsBetweenFights)
		{
			// The next enemy is read from the list, which nobody builds while RSR and its automatic start are off (A1444).
			if (!InCombat && !IsInCrucible && !_heldByHand)
			{
				DataCenter.AskForHostileList();
			}

			if (DataCenter.HostileListLive)
			{
				AssignBetweenFights();
			}

			SetHornsOnHornScreen();
			RefreshFinalPlan();
		}

		FollowTeamRequest(CrucibleGoal);
		FollowCrucibleStart();
		FollowCampsite(PickCampsiteRest);
		FollowCrucibleShop(RecommendCrucibleShop);
		FollowCrucibleTreasure(RecommendCrucibleTreasure);
		FollowCrucibleSpoils(RecommendCrucibleTreasure);
		FollowCrucibleRoute(RecommendCrucibleRoute);
	}
}
