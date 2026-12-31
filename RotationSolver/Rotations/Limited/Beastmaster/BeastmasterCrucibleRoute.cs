using ECommons;
using ECommons.DalamudServices;
using FFXIVClientStructs.FFXIV.Client.Game.Event;
using FFXIVClientStructs.FFXIV.Client.Game.InstanceContent;
using FFXIVClientStructs.FFXIV.Client.UI.Agent;
using FFXIVClientStructs.FFXIV.Component.GUI;
using Space = RotationSolver.Engine.Helpers.CrucibleRoute.Space;

namespace RotationSolver.Rotations.Limited.Beastmaster;

/// <summary>
/// K10 "Weg" of the Crucible (concept 21, A632, A656): at the next fork of the
/// board, which way to take - once the space the run stands on is done, by the player's HP and healing items, the final fight's
/// healers and the measured load of a fight, up to the next rest after the ways meet again; each way named by its side on the
/// drawn board and its spaces, the recommendation with its reason against the others.
/// </summary>
public partial class BeastmasterRotation
{
	/// <summary>One way at the next fork: its side and spaces, where it leaves the player and the healers, whether it is safe.</summary>
	public readonly record struct CrucibleRouteOption(Phrase Way, Phrase Outcome, bool Safe, bool Recommended);

	/// <summary>The ways at the next fork, left to right, the recommended one marked; empty without a fork ahead.</summary>
	public static IReadOnlyList<CrucibleRouteOption> CrucibleRouteHint { get; private set; } = [];

	/// <summary>Why the recommended way, against the others.</summary>
	public static Phrase CrucibleRouteWhy { get; private set; } = Phrase.None;

	/// <summary>From which space RSR computes, and with what load.</summary>
	public static Phrase CrucibleRouteBasis { get; private set; } = Phrase.None;

	private static string _routeTraced = string.Empty;

	// A715: the space window that showed in the frame before.
	private static Space _routeWindow = Space.None;

	// The state a way is walked with (A663: to the final fight, included): the player's share of HP, the lowest share of the
	// final fight's healers and that share as the final fight starts, how many spaces with items it passes (treasure, shop, a
	// random space), whether it passes a campsite, the space it ends on (the boss; -1 the end), and whether a fight on it
	// has no load known yet; (A671) the smoke bombs left and the move of the first enemy space the way flees with one.
	// A721: `Low` - the lowest share of HP the way takes the player to, each fight with its deepest dip on what he stands at.
	private readonly record struct RouteState(float Player, float Healer, int Items, bool Rested, int Stop, float HealerAtFinal = 1f,
		bool Unknown = false, int Escapes = 0, int FleeMove = -1, int Points = 0, float Low = 1f);

	// K15 (A689): the score of a cleared space - the board's evaluation adds 250 for an enemy space and 800 for an elite one
	// (consolegameswiki, "Crucible of the Unbroken", 11.11.2026; the elite raised from 625 in 7.57). No sheet carries them:
	// XBMScoreBonus names the bonuses without their points. A fled fight scores nothing.
	private const int EnemySpacePoints = 250;
	private const int EliteSpacePoints = 800;

	/// <summary>
	/// Follows the run on the board every frame - the campsite, shop or treasure window that opens places it, a fight that ends
	/// finishes its space - and, when <paramref name="hint"/>, computes the hint for the next fork once the space is done.
	/// </summary>
	internal static unsafe void FollowCrucibleRoute(bool hint)
	{
		if (!DataCenter.IsInCrucible)
		{
			_routeWindow = Space.None;
			ClearRouteHint();
			return;
		}

		CrucibleRoute.NoteCombat(InCombat);

		// The window that shows, read here and not from the campsite pick, so that turning that pick off does not lose the
		// run's space. A715: and whether it opened in this frame - a second space of the same kind shows only so.
		var window = InCombat ? Space.None
			: Visible("XBMContentsItemShop") ? Space.Shop
			: Visible("XBMContentsTreasure") ? Space.Treasure
			: AgentXBMPetParty.Instance() is var pets && pets != null && ((AgentInterface*)pets)->IsAgentActive()
				&& pets->Mode == CampsiteMode && !_feedFlow && Visible("XBMPetParty") ? Space.Campsite
			: Space.None;
		if (window != Space.None)
		{
			CrucibleRoute.NoteSpace(window, window != _routeWindow);
		}

		_routeWindow = window;

		// A821: the way shows once no window of the board is open - shop, treasure, the loot of a
		// fight, campsite, result - and the player can move: each of them changes what it counts with.
		var boardWindowOpen = window != Space.None || Visible("XBMContentsBooty") || Visible("XBMResult") || Visible("XBMPetParty");

		// The way is chosen after the space's fight, with the HP that fight left (A656).
		var at = CrucibleRoute.Current;
		if (!hint || InCombat || boardWindowOpen || GenericHelpers.IsOccupied() || !CrucibleRoute.CurrentDone
			|| CrucibleRoute.Map is not { } map || at < 0 || at >= map.Next.Length
			|| map.Next[at].Count <= 1 || Player is not { MaxHp: > 0 } player
			// A1231: no way back on a board - the hint stands while the player stands at the fork.
			|| (CrucibleRoute.GroundKnown && CrucibleRoute.StandingOn() != at))
		{
			ClearRouteHint();
			return;
		}

		// The final fight's healer with the least share of HP, and its largest loss a use as a share of its HP.
		float healer = 1f, loss = 0f;
		var team = 1;
		var party = AgentXBMPetParty.Instance();
		if (party != null)
		{
			team = Math.Max(1, party->SelectedPets.AsSpan().Length);
		}

		FinalHealerShare(party, out healer, out loss);

		var self = player.CurrentHp / (float)player.MaxHp;
		var potions = HealingHeldShare();
		var loads = CrucibleBoard.Loads;
		var max = (float)player.MaxHp;
		float mean = 0f, heaviest = 0f;
		if (loads is { } measured)
		{
			mean = (float)Math.Max(0d, (measured.Mean.Damage - measured.Mean.Healed) / max);
			heaviest = (float)Math.Max(0d, (measured.Heaviest.Damage - measured.Heaviest.Healed) / max);
		}

		// Where the ways meet again: the earliest space every way reaches.
		var reach = new List<HashSet<int>>();
		foreach (var next in map.Next[at])
		{
			reach.Add(Reachable(next));
		}

		var merge = -1;
		for (var i = 0; i < map.Nodes.Length; i++)
		{
			var all = true;
			foreach (var set in reach)
			{
				all &= set.Contains(i);
			}

			if (all && (merge < 0 || map.Nodes[i].Move < map.Nodes[merge].Move))
			{
				merge = i;
			}
		}

		// A671: the smoke bombs held, and what the gear worn does on the way.
		var (escapeChance, treasureItems) = WornWayEffects();
		var start = new RouteState(self, healer, 0, false, -1, healer, Escapes: SmokeBombsHeld(), Low: self);
		var options = new List<(int Next, float Turn, Phrase Side, Phrase Way, RouteState End)>();
		foreach (var next in map.Next[at])
		{
			var turn = TurnOf(next);
			var side = SideName(turn, true);
			var fields = Fields(next);
			options.Add((next, turn ?? 0f, SideName(turn, false), side.IsEmpty ? fields : Loc.Say($"{side}: {fields}"), Walk(next, start, false, 0)));
		}

		// Left first, as the board is drawn from the start towards the final fight.
		options.Sort(static (a, b) => b.Turn.CompareTo(a.Turn));

		// A663: every way to the final fight weighed, or none - a fight with no load known leaves the old rule.
		var weighed = options.TrueForAll(static o => !o.End.Unknown);

		// Safe (A663): you live through every fight up to the final one, included, with the items held, and the final fight's
		// weakest healer outlasts a use as it starts. K15 (A689): safe without the items too, while the no-item bonus stands.
		// A716: a healer at full HP counts as outlasting it - no way brings it more. A721: by the lowest you stand on the
		// way, not by where you stand after it - a rest late on a way made up for a fall below zero before it.
		bool IsSafe(RouteState end) => end.Low + potions > 0f && HealerHoldsUse(end.HealerAtFinal, loss, true);
		bool IsSafeBare(RouteState end) => end.Low > 0f && HealerHoldsUse(end.HealerAtFinal, loss, true);

		var best = -1;
		for (var i = 0; i < options.Count; i++)
		{
			if (best < 0 || Better(options[i].End, options[best].End))
			{
				best = i;
			}
		}

		var hintList = new List<CrucibleRouteOption>();
		for (var i = 0; i < options.Count; i++)
		{
			var end = options[i].End;
			hintList.Add(new CrucibleRouteOption(options[i].Way, !weighed
				? Loc.Say($"you {self:P0}, final healers {healer:P0} now")
				: Loc.Say($"after {StopName(end.Stop)}: you ~{end.Player:P0} (+{potions:P0} in healing items), final healers ~{end.HealerAtFinal:P0} as it starts")
					+ (end.Rested ? Loc.Say(", rested") : Phrase.None) + (end.Items > 0 ? Loc.Say($", {end.Items} item(s)") : Phrase.None)
					+ (end.FleeMove >= 0 ? Loc.Say($", fleeing the fight at move {end.FleeMove} with a smoke bomb") : Phrase.None),
				weighed && IsSafe(end), i == best));
		}

		CrucibleRouteHint = hintList;
		CrucibleRouteWhy = Why();
		CrucibleRouteBasis = Loc.Say($"From the {FieldName(map.Nodes[at])} at move {map.Nodes[at].Move}, after its fight; ")
			+ (!weighed
				? Loc.Say("a fight ahead was never measured")
				: Loc.Say("each fight with the most it ever cost you - what you lost in it and how deep it took you, with your familiars' "
					+ "healing and without your own, else its damage -, all fights up to the final one"))
			+ (escapeChance > 0f
				? Loc.Say($"; your gear offers escape from {escapeChance:P0} of the enemy spaces - take it when it does, it spares the fight's damage")
				: Phrase.None);
		var traced = $"{at}:{best}";
		if (traced != _routeTraced)
		{
			_routeTraced = traced;
			DefenseTrace.Line($"crucible route: at move {map.Nodes[at].Move} recommends {options[best].Way} - "
				+ string.Join("; ", hintList.ConvertAll(static o => $"{o.Way}: {o.Outcome}{(o.Safe ? ", safe" : string.Empty)}"))
				+ $" - {CrucibleRouteWhy}");
		}

		// Among safe ways the one with more spaces with items, else the more HP; with none safe the more HP, then the healthier
		// healers. A663: spaces with items counted, so that the shop every way passes decides nothing.
		bool Better(RouteState a, RouteState b)
		{
			if (a.Unknown || b.Unknown)
			{
				var hurt = self < 1f || healer < 1f;
				return hurt ? a.Rested && !b.Rested : a.Items > b.Items;
			}

			bool safeA = IsSafe(a), safeB = IsSafe(b);
			if (safeA != safeB)
			{
				return safeA;
			}

			// K15 (A689): among safe ways the one with more points, then - while the no-item bonus stands - the one safe without
			// items, then the one with more spaces with items.
			if (safeA && a.Points != b.Points)
			{
				return a.Points > b.Points;
			}

			if (safeA && ItemBonusAtStake && IsSafeBare(a) != IsSafeBare(b))
			{
				return IsSafeBare(a);
			}

			if (safeA && a.Items != b.Items)
			{
				return a.Items > b.Items;
			}

			return a.Player != b.Player ? a.Player > b.Player : a.HealerAtFinal > b.HealerAtFinal;
		}

		// The recommended way against each other one, in what the other would have brought.
		Phrase Why()
		{
			var (_, _, side, way, end) = options[best];
			var name = side.IsEmpty ? way : side;
			if (!weighed)
			{
				return Loc.Say($"Take the {name} way: ") + (self < 1f || healer < 1f
					? Loc.Say("a fight ahead was never measured - the campsite while you or a final healer is hurt")
					: Loc.Say("a fight ahead was never measured - the way with items, nothing is hurt"));
			}

			var reasons = new List<Phrase>();
			for (var i = 0; i < options.Count; i++)
			{
				if (i == best)
				{
					continue;
				}

				var other = options[i];
				var otherName = other.Side.IsEmpty ? other.Way : Loc.Say($"the {other.Side} way");
				if (!IsSafe(end))
				{
					reasons.Add(Loc.Say($"no way is safe; this one leaves you highest (~{end.Player + potions:P0} with items after {StopName(end.Stop)})"));
				}
				else if (!IsSafe(other.End))
				{
					reasons.Add(other.End.Low + potions <= 0f
						? Loc.Say($"{otherName} would take you down to ~{other.End.Low:P0} before {StopName(other.End.Stop)} is over, with {potions:P0} in items - "
							+ $"the fights up to it can cost more than you hold")
						: Loc.Say($"{otherName} would bring a final healer to the final fight at ~{other.End.HealerAtFinal:P0}, not full and under one of its losses a use"));
				}
				else if (end.Points > other.End.Points)
				{
					reasons.Add(Loc.Say($"both ways are safe up to {StopName(end.Stop)}; this one scores {end.Points - other.End.Points} more "
						+ $"points with its fights (enemy space {EnemySpacePoints}, elite space {EliteSpacePoints})"));
				}
				else if (ItemBonusAtStake && IsSafeBare(end) && !IsSafeBare(other.End))
				{
					reasons.Add(Loc.Say($"both ways are safe up to {StopName(end.Stop)}; this one is safe without using an item, which keeps "
						+ $"the no-item bonus ({BonusWords(CrucibleBoard.ScoreBonus.EconomicEthos)}), {otherName} needs the items held"));
				}
				else if (end.Items > other.End.Items)
				{
					var kept = other.End.Rested ? Loc.Say($"{otherName} and its campsite") : otherName;
					reasons.Add(Loc.Say($"both ways are safe up to {StopName(end.Stop)}; {kept}"
						+ $" would leave you {other.End.Player - end.Player:+0%;-0%;+0%} and the final healers "
						+ $"{other.End.HealerAtFinal - end.HealerAtFinal:+0%;-0%;+0%}, this one passes {end.Items - other.End.Items} more space(s) with items"));
				}
				else
				{
					reasons.Add(Loc.Say($"both ways are safe; this one leaves you {end.Player - other.End.Player:+0%;-0%;+0%} and the final healers "
						+ $"{end.HealerAtFinal - other.End.HealerAtFinal:+0%;-0%;+0%} against {otherName} after {StopName(end.Stop)}"));
				}
			}

			return Loc.Say($"Take the {name} way: ") + Phrase.Join("; ", reasons) + Phrase.Raw(".")
				+ (end.FleeMove >= 0
					? Loc.Say($" Flee the fight at move {end.FleeMove} with a smoke bomb: it is the one that spares you most on this way.")
					: Phrase.None);
		}

		// The side of a way as the board is drawn, seen from the start towards the final fight: the sign of the turn from the
		// board's direction to the step onto the way (the grid's rows grow south, so they are turned round). None when the map
		// draws none of the spaces.
		float? TurnOf(int next)
		{
			int first = -1, last = -1;
			for (var i = 0; i < map.Nodes.Length; i++)
			{
				if (map.Nodes[i].Kind == Space.Start)
				{
					first = i;
				}
				else if (map.Nodes[i].Kind == Space.Boss)
				{
					last = i;
				}
			}

			if (first < 0 || last < 0 || !Drawn(first) || !Drawn(last) || !Drawn(at) || !Drawn(next))
			{
				return null;
			}

			float forwardX = map.Cells[last].X - map.Cells[first].X, forwardY = map.Cells[first].Y - map.Cells[last].Y;
			float stepX = map.Cells[next].X - map.Cells[at].X, stepY = map.Cells[at].Y - map.Cells[next].Y;
			return (forwardX * stepY) - (forwardY * stepX);
		}

		bool Drawn(int index) => index < map.Cells.Length && map.Cells[index].X >= 0 && map.Cells[index].Y >= 0;

		// The spaces of a way up to where the ways meet again.
		Phrase Fields(int next)
		{
			var parts = new List<Phrase>();
			var index = next;
			while (index >= 0 && index != merge && parts.Count < map.Nodes.Length)
			{
				parts.Add(FieldName(map.Nodes[index]));
				if (map.Next[index].Count != 1)
				{
					if (map.Next[index].Count > 1)
					{
						parts.Add(Loc.Say("a fork"));
					}

					break;
				}

				index = map.Next[index][0];
			}

			var way = Phrase.None;
			foreach (var part in parts)
			{
				way = way.IsEmpty ? part : Loc.Say($"{way}, then {part}");
			}

			return way;
		}

		HashSet<int> Reachable(int from)
		{
			var seen = new HashSet<int>();
			var queue = new Queue<int>();
			queue.Enqueue(from);
			while (queue.Count > 0)
			{
				var index = queue.Dequeue();
				if (index < 0 || index >= map.Nodes.Length || !seen.Add(index))
				{
					continue;
				}

				foreach (var next in map.Next[index])
				{
					queue.Enqueue(next);
				}
			}

			return seen;
		}

		Phrase StopName(int stop) => stop < 0
			? Loc.Say("the end of the board")
			: map.Nodes[stop].Kind == Space.Boss ? Loc.Say("the final fight") : Loc.Say($"the campsite at move {map.Nodes[stop].Move}");

		// A way from a space: through it and on to the final fight, included, as the sum of the coming fights decides (A663);
		// at a fork the better way, a random space at worst.
		RouteState Walk(int index, RouteState state, bool merged, int depth)
		{
			var node = map.Nodes[index];
			merged |= index == merge;
			if (node.Kind == Space.Boss)
			{
				return Apply(node.Kind, node.Battle, index, state with { HealerAtFinal = state.Healer }) with { Stop = index };
			}

			if (depth > map.Nodes.Length)
			{
				return state with { Stop = index };
			}

			if (node.Kind == Space.Random && node.Options.Count > 0)
			{
				RouteState? worst = null;
				foreach (var (kind, battle) in node.Options)
				{
					var end = Continue(index, Apply(kind, battle, index, state), merged, depth);
					if (worst is not { } w || Better(w, end))
					{
						worst = end;
					}
				}

				return worst ?? state;
			}

			// A671: at an enemy space with a smoke bomb left, fight or flee, the better of the two ways on.
			var fought = Continue(index, Apply(node.Kind, node.Battle, index, state), merged, depth);
			if (node.Kind != Space.Enemy || state.Escapes <= 0)
			{
				return fought;
			}

			var fled = Continue(index, state with
			{
				Escapes = state.Escapes - 1,
				FleeMove = state.FleeMove >= 0 ? state.FleeMove : node.Move,
			}, merged, depth);
			return Better(fled, fought) ? fled : fought;
		}

		RouteState Continue(int index, RouteState state, bool merged, int depth)
		{
			if (map.Next[index].Count == 0)
			{
				return state with { Stop = -1 };
			}

			RouteState? bestEnd = null;
			foreach (var next in map.Next[index])
			{
				var end = Walk(next, state, merged, depth + 1);
				if (bestEnd is not { } b || Better(end, b))
				{
					bestEnd = end;
				}
			}

			return bestEnd ?? state;
		}

		RouteState Apply(Space kind, uint battle, int index, RouteState state)
		{
			switch (kind)
			{
				case Space.Campsite:
					// As K10 picks (A661): familiars rest while the player's HP after it carry the heaviest way to the next rest.
					var limit = int.MaxValue;
					foreach (var camp in map.Nodes[index].Camps)
					{
						if (camp >= 0 && camp < map.Camps.Count)
						{
							limit = Math.Min(limit, map.Camps[camp]);
						}
					}

					var resting = 0;
					var need = StretchNeed(index);
					for (var n = 1; n <= limit && n <= team; n++)
					{
						if (Carries(state.Player + RestShare(n), need))
						{
							resting = n;
						}
					}

					var each = RestShare(resting);
					return state with
					{
						Player = Math.Min(1f, state.Player + each),
						Healer = resting > 0 ? Math.Min(1f, state.Healer + each) : state.Healer,
						Rested = true,
					};
				case Space.Shop:
					return state with { Items = state.Items + 1 };
				case Space.Treasure:
					return state with { Items = state.Items + treasureItems };
				// A721: a fight with what it costs you - its learned net loss for where you stand after it and its deepest dip
				// for the lowest you stand in it, both without your own healing (K15); before those were measured its
				// heaviest damage (A661); an ordinary one never measured with the mean here, and with none measured unknown; an
				// elite or final fight never measured with a full bar (A1214).
				// A663: the final fight's healer loses a use only while one would be left after it - else K11 holds it -
				// and the final fight itself takes none from the share it starts it with.
				case Space.Enemy or Space.Elite or Space.Boss:
					var fallback = CrucibleRoute.IsHeavyBattle(battle) ? 1f : loads == null ? (float?)null : kind == Space.Enemy ? mean : heaviest;
					var measured = NeedNow(battle);
					var cost = measured?.Through ?? LoadNow(battle) ?? fallback;
					var dip = measured?.Peak ?? cost;
					var fights = kind != Space.Boss && loss > 0f && state.Healer >= loss + loss;
					return state with
					{
						Low = Math.Min(state.Low, state.Player - (dip ?? 0f)),
						Player = state.Player - (cost ?? 0f),
						Healer = fights ? state.Healer - loss : state.Healer,
						Unknown = state.Unknown || cost == null,
						Points = state.Points + (kind == Space.Elite ? EliteSpacePoints : kind == Space.Enemy ? EnemySpacePoints : 0),
					};
				default:
					return state;
			}
		}

		static bool Visible(string name)
		{
			var addon = (AtkUnitBase*)Svc.GameGui.GetAddonByName(name).Address;
			return addon != null && addon->IsVisible;
		}
	}

	/// <summary>Empties the route recommendation of the Crucible map with its reason and its basis.</summary>
	private static void ClearRouteHint()
	{
		CrucibleRouteHint = [];
		CrucibleRouteWhy = Phrase.None;
		CrucibleRouteBasis = Phrase.None;
	}

	/// <summary>
	/// Returns the localized word for the side a path turns to: left for a positive turn, right for a negative one,
	/// straight on for 0, and an empty phrase when the turn is unknown.
	/// </summary>
	private static Phrase SideName(float? turn, bool heading) => turn switch
	{
		null => Phrase.None,
		> 0f => heading ? Loc.Say("Left") : Loc.Say("left"),
		< 0f => heading ? Loc.Say("Right") : Loc.Say("right"),
		_ => heading ? Loc.Say("Straight on") : Loc.Say("straight on"),
	};

	/// <summary>
	/// Returns the localized name of a board space; for a random space also the kinds it may turn into, separated by
	/// slashes.
	/// </summary>
	private static Phrase FieldName(CrucibleRoute.Node node) => node.Kind == Space.Random
		? Loc.Say($"random ({Phrase.Join(" / ", node.Options.ConvertAll(static o => FieldName(o.Kind)))})")
		: FieldName(node.Kind);

	/// <summary>
	/// Returns the localized name of a kind of board space, or the enum name in lower case for a kind without one.
	/// </summary>
	private static Phrase FieldName(Space kind) => kind switch
	{
		Space.Start => Loc.Say("start"),
		Space.Enemy => Loc.Say("fight"),
		Space.Elite => Loc.Say("elite fight"),
		Space.Boss => Loc.Say("final fight"),
		Space.Shop => Loc.Say("shop"),
		Space.Campsite => Loc.Say("campsite"),
		Space.Treasure => Loc.Say("treasure"),
		Space.Random => Loc.Say("random"),
		_ => Phrase.Raw(kind.ToString().ToLowerInvariant()),
	};

	// A671: the smoke bombs held in the board's inventory.
	private static unsafe int SmokeBombsHeld()
	{
		var director = EventFramework.Instance() is var framework && framework != null ? framework->GetInstanceContentDirector() : null;
		if (director == null || director->InstanceContentType != InstanceContentType.CrucibleOfTheUnbroken)
		{
			return 0;
		}

		var crucible = (InstanceContentCrucibleOfTheUnbroken*)director;
		var count = 0;
		for (var slot = 0; slot < crucible->Inventory.Length; slot++)
		{
			if (TryItem(crucible, slot, CrucibleItemKind.Escape, out _))
			{
				count++;
			}
		}

		return count;
	}

	// The healing items held for the player, as a share of his HP (K8's reading of their effect text).
	private static unsafe float HealingHeldShare()
	{
		var director = EventFramework.Instance() is var framework && framework != null ? framework->GetInstanceContentDirector() : null;
		if (director == null || director->InstanceContentType != InstanceContentType.CrucibleOfTheUnbroken)
		{
			return 0f;
		}

		var crucible = (InstanceContentCrucibleOfTheUnbroken*)director;
		var share = 0f;
		for (var slot = 0; slot < crucible->Inventory.Length; slot++)
		{
			if (TryItem(crucible, slot, CrucibleItemKind.Heal, out var item))
			{
				share += item.Value;
			}
			else if (TryItem(crucible, slot, CrucibleItemKind.MaxHp, out var tonic))
			{
				// A973: the Beast Tonic heals its share below the line (K8, rule 1).
				share += tonic.HealShare;
			}
		}

		return share;
	}
}
