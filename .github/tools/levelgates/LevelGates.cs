#:package Microsoft.CodeAnalysis.CSharp@5.13.0
#:property PublishAot=false
#:property JsonSerializerIsReflectionEnabledByDefault=true

// Concept 04, "A2′ · Wächter gegen widersprüchliche Level-Prädikate": a branch of a rotation that no level from 1 to 100
// reaches. The action in it silently never goes, and nothing fails - Impact was lost that way for the Red Mage.
//
// Every condition is worked out for every level: X.EnoughLevel is known, X.CanUse and X.Info.EnoughLevelAndQuest() are
// false below the action's level and open above, a comparison with PlayerSyncedLevel() is known, anything else is
// open - a literal too, which is a switch somebody set by hand.
// An open condition counts as reachable, so the ordinary level brackets and fallbacks are no finding.
//
//     dotnet run LevelGates.cs <rotations folder> <action_levels.json> <known.json>
//     dotnet run LevelGates.cs --self-test
//
// known.json holds the findings that stay, each with its reason; an entry no finding needs any more fails too.
using System.Text.Json;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

if (args is ["--self-test"])
{
	return SelfTest.Run();
}

if (args is not [var folder, var levelFile, var knownFile])
{
	Console.Error.WriteLine("LevelGates.cs <rotations folder> <action_levels.json> <known.json>, or --self-test");
	return 1;
}

var levels = JsonSerializer.Deserialize<Dictionary<string, int>>(File.ReadAllText(levelFile))!;
var known = JsonSerializer.Deserialize<List<Known>>(File.ReadAllText(knownFile))!;
var used = new HashSet<Known>();
var failed = 0;
foreach (var file in Directory.EnumerateFiles(folder, "*.cs", SearchOption.AllDirectories).Order(StringComparer.Ordinal))
{
	var path = Path.GetRelativePath(folder, file).Replace('\\', '/');
	foreach (var (line, what) in Gates.Of(File.ReadAllText(file), levels))
	{
		if (known.FirstOrDefault(k => k.File == path && k.Finding == what && k.Reason.Trim().Length > 0) is { } entry)
		{
			used.Add(entry);
			continue;
		}

		failed++;
		Console.WriteLine($"{path}:{line}: {what}");
	}
}

foreach (var entry in known.Where(k => !used.Contains(k)))
{
	failed++;
	Console.WriteLine($"known.json: no finding needs this entry any more, remove it: {entry.File}: {entry.Finding}");
}

Console.WriteLine($"level gates: {failed} finding(s), {used.Count} known.");
return failed > 0 ? 1 : 0;

internal sealed record Known(string File, string Finding, string Reason);

internal enum Answer { No, Yes, Open }

internal sealed class Gates(Dictionary<string, int> levels)
{
	// The highest level an action is learned at: above it no condition changes any more.
	private readonly int _top = levels.Values.Max();
	private readonly List<(SyntaxNode Node, string What)> _found = [];
	private readonly Dictionary<string, (SyntaxNode First, bool[] At)> _asked = [];

	public static List<(int Line, string What)> Of(string source, Dictionary<string, int> levels)
	{
		var gates = new Gates(levels);
		foreach (var node in CSharpSyntaxTree.ParseText(source).GetRoot().DescendantNodes())
		{
			if (node is BlockSyntax { Parent: BaseMethodDeclarationSyntax or AccessorDeclarationSyntax or LocalFunctionStatementSyntax or AnonymousFunctionExpressionSyntax } body)
			{
				gates.Statement(body, gates.All());
			}
			else if (node is ArrowExpressionClauseSyntax arrow)
			{
				gates.Expression(arrow.Expression, gates.All());
			}
		}

		foreach (var (action, (first, at)) in gates._asked)
		{
			// Asked somewhere at a later level, but nowhere at the level it is learned.
			if (levels[action] >= 1 && at.Contains(true) && !at[levels[action]])
			{
				gates._found.Add((first, $"{action} is learned at level {levels[action]} and first asked at level {Array.IndexOf(at, true)}"));
			}
		}

		return [.. gates._found.Select(static f => (f.Node.GetLocation().GetLineSpan().StartLinePosition.Line + 1, f.What))];
	}

	private bool[] All()
	{
		var at = new bool[_top + 1];
		Array.Fill(at, true, 1, _top);
		return at;
	}

	private static bool Any(bool[] at) => at.Contains(true);

	private static bool[] Either(bool[] a, bool[] b) => [.. a.Zip(b, static (x, y) => x || y)];

	/// <summary>The levels of <paramref name="at"/> at which the condition can come out other than <paramref name="not"/>.</summary>
	private bool[] Unless(ExpressionSyntax condition, bool[] at, Answer not)
		=> [.. at.Select((here, level) => here && Ask(condition, level) != not)];

	private string? Action(ExpressionSyntax expression)
	{
		var name = expression switch
		{
			IdentifierNameSyntax id => id.Identifier.Text,
			MemberAccessExpressionSyntax { Expression: ThisExpressionSyntax or BaseExpressionSyntax } member => member.Name.Identifier.Text,
			_ => null,
		};
		return name != null && levels.ContainsKey(name) ? name : null;
	}

	// Called: X.<method>(...) with X an action of the game, or X.Info.<method>(...).
	private string? Called(InvocationExpressionSyntax call, string method)
		=> call.Expression is MemberAccessExpressionSyntax member && member.Name.Identifier.Text == method ? Action(WithoutInfo(member.Expression)) : null;

	private static ExpressionSyntax WithoutInfo(ExpressionSyntax expression)
		=> expression is MemberAccessExpressionSyntax { Name.Identifier.Text: "Info" } info ? info.Expression : expression;

	private Answer Ask(ExpressionSyntax expression, int level)
	{
		switch (expression)
		{
			case ParenthesizedExpressionSyntax inner:
				return Ask(inner.Expression, level);
			case PrefixUnaryExpressionSyntax negation when negation.IsKind(SyntaxKind.LogicalNotExpression):
				return Ask(negation.Operand, level) switch { Answer.No => Answer.Yes, Answer.Yes => Answer.No, _ => Answer.Open };
			case BinaryExpressionSyntax both when both.IsKind(SyntaxKind.LogicalAndExpression):
				return Joined(Ask(both.Left, level), Ask(both.Right, level), Answer.No, Answer.Yes);
			case BinaryExpressionSyntax either when either.IsKind(SyntaxKind.LogicalOrExpression):
				return Joined(Ask(either.Left, level), Ask(either.Right, level), Answer.Yes, Answer.No);
			case ConditionalExpressionSyntax choice:
				var (yes, no) = (Ask(choice.WhenTrue, level), Ask(choice.WhenFalse, level));
				return Ask(choice.Condition, level) switch { Answer.Yes => yes, Answer.No => no, _ => yes == no ? yes : Answer.Open };
			case MemberAccessExpressionSyntax { Name.Identifier.Text: "EnoughLevel" } gate when Action(WithoutInfo(gate.Expression)) is { } action:
				return level >= levels[action] ? Answer.Yes : Answer.No;
			case InvocationExpressionSyntax call when (Called(call, "CanUse") ?? Called(call, "EnoughLevelAndQuest")) is { } action:
				return level < levels[action] ? Answer.No : Answer.Open;
			case BinaryExpressionSyntax compare when IsLevel(compare.Left) && Number(compare.Right) is { } number:
				return Compared(compare.Kind(), level, number);
			default:
				return Answer.Open;
		}
	}

	private static Answer Joined(Answer left, Answer right, Answer decides, Answer needsBoth)
		=> left == decides || right == decides ? decides : left == needsBoth && right == needsBoth ? needsBoth : Answer.Open;

	private static bool IsLevel(ExpressionSyntax expression)
		=> expression is InvocationExpressionSyntax { Expression: MemberAccessExpressionSyntax { Name.Identifier.Text: "PlayerSyncedLevel" } };

	private int? Number(ExpressionSyntax expression) => expression switch
	{
		LiteralExpressionSyntax { Token.Value: int number } => number,
		MemberAccessExpressionSyntax { Name.Identifier.Text: "Level" } member when Action(WithoutInfo(member.Expression)) is { } action => levels[action],
		_ => null,
	};

	private static Answer Compared(SyntaxKind kind, int level, int number)
	{
		bool? holds = kind switch
		{
			SyntaxKind.LessThanExpression => level < number,
			SyntaxKind.LessThanOrEqualExpression => level <= number,
			SyntaxKind.GreaterThanExpression => level > number,
			SyntaxKind.GreaterThanOrEqualExpression => level >= number,
			SyntaxKind.EqualsExpression => level == number,
			SyntaxKind.NotEqualsExpression => level != number,
			_ => null,
		};
		return holds is { } known ? known ? Answer.Yes : Answer.No : Answer.Open;
	}

	private void Expression(SyntaxNode? node, bool[] at)
	{
		if (node == null || !Any(at))
		{
			return;
		}

		switch (node)
		{
			case AnonymousFunctionExpressionSyntax function:
				// Runs whenever it is called, not where it stands; one with a block is walked from the root.
				Expression(function.ExpressionBody, All());
				return;
			case BinaryExpressionSyntax both when both.IsKind(SyntaxKind.LogicalAndExpression):
				Expression(both.Left, at);
				Part(both.Right, at, both.Left, Answer.No);
				return;
			case BinaryExpressionSyntax either when either.IsKind(SyntaxKind.LogicalOrExpression):
				Expression(either.Left, at);
				Part(either.Right, at, either.Left, Answer.Yes);
				return;
			case ConditionalExpressionSyntax choice:
				Expression(choice.Condition, at);
				Part(choice.WhenTrue, at, choice.Condition, Answer.No);
				Part(choice.WhenFalse, at, choice.Condition, Answer.Yes);
				return;
			case InvocationExpressionSyntax call when Called(call, "CanUse") is { } action:
				bool[] able = [.. at.Select((here, level) => here && level >= levels[action])];
				if (!Any(able))
				{
					_found.Add((call, $"{action} (level {levels[action]}) is asked only {Span(at)}"));
				}

				_asked[action] = _asked.TryGetValue(action, out var before) ? (before.First, Either(before.At, able)) : (call, able);
				Expression(call.ArgumentList, at);
				return;
		}

		foreach (var child in node.ChildNodes())
		{
			Expression(child, at);
		}
	}

	// The part of an expression evaluated only where the condition before it does not come out as `stops`.
	private void Part(ExpressionSyntax part, bool[] at, ExpressionSyntax condition, Answer stops)
	{
		var reached = Unless(condition, at, stops);
		if (Any(reached))
		{
			Expression(part, reached);
		}
		else if (!Told(condition))
		{
			_found.Add((part, $"{Short(condition)} is always {(stops == Answer.Yes ? "true" : "false")} {Span(at)}, so never reached: {Short(part)}"));
		}
	}

	// A condition with a finding inside is not reported a second time.
	private bool Told(ExpressionSyntax condition)
		=> condition.DescendantNodesAndSelf().Any(node => _found.Exists(f => f.Node == node));

	/// <summary>Walks a statement; returns the levels at which the one after it is reached.</summary>
	private bool[] Statement(StatementSyntax statement, bool[] at)
	{
		switch (statement)
		{
			case BlockSyntax block:
				foreach (var inner in block.Statements)
				{
					if (inner is LocalFunctionStatementSyntax)
					{
						continue;
					}

					if (!Any(at))
					{
						_found.Add((inner, $"never reached: {Short(inner)}"));
						return at;
					}

					at = Statement(inner, at);
				}

				return at;
			case IfStatementSyntax branch:
				Expression(branch.Condition, at);
				var (then, otherwise) = (Unless(branch.Condition, at, Answer.No), Unless(branch.Condition, at, Answer.Yes));
				if (Any(then))
				{
					then = Statement(branch.Statement, then);
				}
				else if (!Told(branch.Condition))
				{
					_found.Add((branch, $"never true {Span(at)}: {Short(branch.Condition)}"));
				}

				if (branch.Else is { } other)
				{
					if (Any(otherwise))
					{
						otherwise = Statement(other.Statement, otherwise);
					}
					else if (!Told(branch.Condition))
					{
						_found.Add((other, $"else never reached, always true {Span(at)}: {Short(branch.Condition)}"));
					}
				}

				return Either(then, otherwise);
			case ReturnStatementSyntax or ThrowStatementSyntax or BreakStatementSyntax or ContinueStatementSyntax or GotoStatementSyntax:
				foreach (var child in statement.ChildNodes())
				{
					Expression(child, at);
				}

				return new bool[_top + 1];
			case SwitchStatementSyntax choice:
				Expression(choice.Expression, at);
				foreach (var section in choice.Sections)
				{
					var here = at;
					foreach (var inner in section.Statements)
					{
						here = Any(here) ? Statement(inner, here) : here;
					}
				}

				return at;
			default:
				// Loops, try, using and the rest: what stands inside is reached where the statement is, and so is what follows.
				foreach (var child in statement.ChildNodes())
				{
					switch (child)
					{
						case StatementSyntax inner:
							Statement(inner, at);
							break;
						case CatchClauseSyntax handler:
							Statement(handler.Block, at);
							break;
						case FinallyClauseSyntax last:
							Statement(last.Block, at);
							break;
						default:
							Expression(child, at);
							break;
					}
				}

				return at;
		}
	}

	/// <summary>The first line of it, enough to find it by; known.json holds the same text.</summary>
	private static string Short(SyntaxNode node) => node.ToString().Split('\n')[0].Trim();

	private static string Span(bool[] at) => $"at level {Array.IndexOf(at, true)}-{Array.LastIndexOf(at, true)}";
}

internal static class SelfTest
{
	private static readonly Dictionary<string, int> Levels = new() { ["Low"] = 10, ["Mid"] = 40, ["High"] = 66 };
	private static int _failed;

	private static List<(int Line, string What)> Read(string body) => Gates.Of($"class C {{ bool M(out object act) {{\n{body}\nreturn false; }} }}", Levels);

	private static void Dead(string what, string body)
	{
		if (Read(body).Count != 1)
		{
			_failed++;
			Console.Error.WriteLine($"self-test FAILED, not reported once: {what}: {string.Join(" / ", Read(body))}");
		}
	}

	private static void Fine(string what, string body)
	{
		if (Read(body) is [_, ..] found)
		{
			_failed++;
			Console.Error.WriteLine($"self-test FAILED, reported though reachable: {what}: {string.Join(" / ", found)}");
		}
	}

	public static int Run()
	{
		Dead("both polarities of one action", "if (!High.EnoughLevel && High.EnoughLevel) { return true; }");
		Dead("an action asked only without its own level", "if (!High.EnoughLevel && High.CanUse(out act)) { return true; }");
		Dead("the quest form of the gate", "if (!High.Info.EnoughLevelAndQuest() && Low.EnoughLevel && !Low.EnoughLevel) { return true; }");
		Dead("a foreign gate below the action's level", "if (!Mid.EnoughLevel && High.CanUse(out act)) { return true; }");
		Dead("a dead arm of ||", "if (Burst || (!Mid.EnoughLevel && High.CanUse(out act))) { return true; }");
		Dead("a foreign gate around it", "if (!Mid.EnoughLevel) { if (Burst && High.CanUse(out act)) { return true; } }");
		Dead("the else of a foreign gate", "if (Mid.EnoughLevel) { Go(); } else if (High.CanUse(out act)) { return true; }");
		Dead("behind a return for every level it has", "if (Mid.EnoughLevel) { return true; } if (High.CanUse(out act)) { return true; }");
		Dead("a level compared as a number", "if (DataCenter.PlayerSyncedLevel() < 58 && High.CanUse(out act)) { return true; }");
		Dead("a level compared with an action's", "if (DataCenter.PlayerSyncedLevel() < Mid.Level && High.CanUse(out act)) { return true; }");
		Dead("a choice no level takes", "if (High.EnoughLevel) { var x = Mid.EnoughLevel ? 1 : 0; }");
		Dead("a condition always true before the rest", "if (High.EnoughLevel && (Mid.EnoughLevel || Burst)) { return true; }");
		Dead("inside a loop", "foreach (var x in y) { if (!Mid.EnoughLevel && High.CanUse(out act)) { return true; } }");
		Dead("inside a local function", "bool F() { return !Mid.EnoughLevel && High.CanUse(out _); }");
		Dead("inside a function with a block", "Run(() => { return !Mid.EnoughLevel && High.CanUse(out _); });");
		Dead("asked first at a later level than learned", "if (High.EnoughLevel && Low.CanUse(out act)) { return true; }");

		Fine("the level bracket", "if ((High.EnoughLevel && Burst) || !High.EnoughLevel) { return true; }");
		Fine("the fallback to the smaller action", "if (High.CanUse(out act)) { return true; } if (!High.EnoughLevel && Low.CanUse(out act)) { return true; }");
		Fine("the fallback behind a gate and a return", "if (High.EnoughLevel) { return High.CanUse(out act); } if (Low.CanUse(out act)) { return true; }");
		Fine("a quest may be missing above the level", "if (Mid.EnoughLevel && !Mid.Info.EnoughLevelAndQuest() && Low.CanUse(out act)) { return true; } if (Low.CanUse(out act)) { return true; }");
		Fine("a gate below the action's own", "if (Low.EnoughLevel && High.CanUse(out act)) { return true; }");
		Fine("a condition the level does not decide", "if (Burst && !Burst2 && High.CanUse(out act)) { return true; }");
		Fine("the same action asked elsewhere from its level on", "if (High.EnoughLevel && Low.CanUse(out act)) { return true; } if (Low.CanUse(out act)) { return true; }");
		Fine("a loop left early", "while (Burst) { if (Mid.EnoughLevel) { break; } Go(); } if (High.CanUse(out act)) { return true; }");
		Fine("a name that is no action", "if (!Other.EnoughLevel && Other.CanUse(out act)) { return true; }");
		Fine("a literal switch", "if (false && High.CanUse(out act)) { return true; } if (High.CanUse(out act)) { return true; }");

		Console.WriteLine(_failed == 0
			? "self-test ok: a branch no level reaches is reported in &&, ||, choices, loops, functions, behind foreign gates and returns; level brackets, fallbacks and open conditions are not"
			: $"{_failed} self-test case(s) failed");
		return _failed == 0 ? 0 : 1;
	}
}
