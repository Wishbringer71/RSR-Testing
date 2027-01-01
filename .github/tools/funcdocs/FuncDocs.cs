#:package Microsoft.CodeAnalysis.CSharp@5.13.0
#:property PublishAot=false
#:property JsonSerializerIsReflectionEnabledByDefault=true

// Concept 27: what function_docs.py needs to know about the code. It reads, it judges nothing.
//
//     dotnet run FuncDocs.cs scan <repository root>
//         one JSON line per function and type: key, place, fingerprint of the code, the comment above it, and the
//         description the code itself gives where it is short enough to be its own best description.
//     dotnet run FuncDocs.cs graph <repository root> <csc.json>
//         one line "caller<TAB>called" per pair, a base member counting as the caller of its override, resolved by the compiler with the generated sources. csc.json is what
//         MSBuild prints for -getItem:CscCommandLineArgs.
//     dotnet run FuncDocs.cs --self-test
using System.Collections.Concurrent;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Text;

switch (args)
{
	case ["--self-test"]:
		return SelfTest.Run();
	case ["scan", var root]:
		using (var standard = new StreamWriter(Console.OpenStandardOutput(), new UTF8Encoding(false)))
		{
			foreach (var entry in Scan.Of(Scan.Files(root), Bases.Generated(root)))
			{
				standard.WriteLine(JsonSerializer.Serialize(entry));
			}
		}

		return 0;
	case ["graph", var root, var command]:
		return Graph.Print(root, command);
	default:
		Console.Error.WriteLine("FuncDocs.cs scan <root> | graph <root> <csc.json> | --self-test");
		return 1;
}

/// <summary>One function or type. Text is the comment above it; Derived is the whole code, where it is its own best description; Order
/// is what a function that hands out an action asks, without the conditions; Above are the members of the base types it fills in, the
/// nearest first. Code is empty for the part of a partial type that adds nothing to its head, Part the namespace of such a part.</summary>
internal sealed record Entry(string Key, string Kind, string File, int Line, int Start, int Lines, string Name, string Type, string Code,
	string Text, bool Loose, string Derived, string Order, string[] Above, string? Part, int[] Concepts);

internal static class Keys
{
	/// <summary>The name a function or type is filed under, or null for anything that is neither.</summary>
	public static string? Of(MemberDeclarationSyntax member)
	{
		var type = TypeOf(member);
		var own = member switch
		{
			TypeDeclarationSyntax x => x.Identifier.Text + Arity(x.TypeParameterList),
			EnumDeclarationSyntax x => x.Identifier.Text,
			DelegateDeclarationSyntax x => x.Identifier.Text + Arity(x.TypeParameterList),
			MethodDeclarationSyntax x => Explicit(x.ExplicitInterfaceSpecifier) + x.Identifier.Text + Arity(x.TypeParameterList) + Parameters(x.ParameterList),
			ConstructorDeclarationSyntax x => (x.Modifiers.Any(SyntaxKind.StaticKeyword) ? "static " : "") + x.Identifier.Text + Parameters(x.ParameterList),
			DestructorDeclarationSyntax x => "~" + x.Identifier.Text + "()",
			OperatorDeclarationSyntax x => "operator " + x.OperatorToken.Text + Parameters(x.ParameterList),
			ConversionOperatorDeclarationSyntax x => "operator " + x.Type + Parameters(x.ParameterList),
			IndexerDeclarationSyntax x => Explicit(x.ExplicitInterfaceSpecifier) + "this[" + string.Join(", ", x.ParameterList.Parameters.Select(Type)) + "]",
			PropertyDeclarationSyntax x when HasCode(x) => Explicit(x.ExplicitInterfaceSpecifier) + x.Identifier.Text,
			EventDeclarationSyntax x => Explicit(x.ExplicitInterfaceSpecifier) + x.Identifier.Text,
			FieldDeclarationSyntax { Declaration.Variables: [{ Initializer.Value: AnonymousFunctionExpressionSyntax } x] } => x.Identifier.Text,
			_ => null,
		};
		return own is null ? null : type.Length == 0 ? own : type + "." + own;
	}

	public static bool IsType(MemberDeclarationSyntax member) => member is BaseTypeDeclarationSyntax or DelegateDeclarationSyntax;

	public static string TypeOf(SyntaxNode member) => string.Join('.', member.Ancestors().OfType<BaseTypeDeclarationSyntax>().Reverse()
		.Select(static t => t.Identifier.Text + Arity((t as TypeDeclarationSyntax)?.TypeParameterList)));

	/// <summary>The member a symbol is declared in; a field is declared by one of the variables in it.</summary>
	public static MemberDeclarationSyntax? Declared(SyntaxReference place) => place.GetSyntax() switch
	{
		MemberDeclarationSyntax x => x,
		VariableDeclaratorSyntax x => x.FirstAncestorOrSelf<FieldDeclarationSyntax>(),
		_ => null,
	};

	// An auto-property only stores, unless it holds a function; a property of an interface or an abstract one is a promise and counts.
	private static bool HasCode(PropertyDeclarationSyntax property) => property.ExpressionBody is not null
		|| property.Initializer?.Value is AnonymousFunctionExpressionSyntax
		|| property.AccessorList!.Accessors.Any(static a => a.Body is not null || a.ExpressionBody is not null)
		|| property.Parent is InterfaceDeclarationSyntax || property.Modifiers.Any(SyntaxKind.AbstractKeyword);

	private static string Arity(TypeParameterListSyntax? list) => list is null ? "" : "`" + list.Parameters.Count;

	private static string Explicit(ExplicitInterfaceSpecifierSyntax? of) => of is null ? "" : Flat(of.ToString());

	private static string Parameters(ParameterListSyntax list) => "(" + string.Join(", ", list.Parameters.Select(Type)) + ")";

	private static string Type(ParameterSyntax parameter)
	{
		var how = parameter.Modifiers.Where(static m => m.IsKind(SyntaxKind.OutKeyword) || m.IsKind(SyntaxKind.RefKeyword) || m.IsKind(SyntaxKind.InKeyword));
		return Flat(string.Concat(how.Select(static m => m.Text + " ")) + parameter.Type);
	}

	public static string Flat(string text) => Regex.Replace(text, @"\s+", " ").Trim();
}

internal static class Scan
{
	// More than this is no description but the code again.
	private const int ShortTokens = 45;
	private const int ShortText = 160;

	public static IEnumerable<(string Path, string Text)> Files(string root) => Directory.EnumerateDirectories(root, "RotationSolver*")
		.SelectMany(static folder => Directory.EnumerateFiles(folder, "*.cs", SearchOption.AllDirectories))
		.Select(path => (Path: System.IO.Path.GetRelativePath(root, path).Replace('\\', '/'), Full: path))
		.Where(static f => !f.Path.Contains("/obj/") && !f.Path.Contains("/bin/"))
		.OrderBy(static f => f.Path, StringComparer.Ordinal)
		.Select(static f => (f.Path, File.ReadAllText(f.Full)))
		.Where(static f => !f.Item2.AsSpan(0, Math.Min(400, f.Item2.Length)).Contains("<auto-generated", StringComparison.Ordinal));

	public static List<Entry> Of(IEnumerable<(string Path, string Text)> files, IEnumerable<(string Type, string Base)>? generated = null)
	{
		var options = new CSharpParseOptions(LanguageVersion.Preview, DocumentationMode.Parse);
		var trees = files.ToList().AsParallel().AsOrdered().Select(f => CSharpSyntaxTree.ParseText(f.Text, options, f.Path)).ToList();
		var bases = Bases.Of(trees, generated ?? []);
		return [.. trees.AsParallel().AsOrdered().SelectMany(tree => One(tree, bases))];
	}

	private static List<Entry> One(SyntaxTree tree, Bases bases)
	{
		List<Entry> found = [];
		foreach (var member in tree.GetRoot().DescendantNodes().OfType<MemberDeclarationSyntax>())
		{
			if (Keys.Of(member) is not { } key)
			{
				continue;
			}

			var isType = Keys.IsType(member);
			var (text, loose) = Comments.Of(member);
			var span = tree.GetLineSpan(member.Span);
			var type = Keys.TypeOf(member);
			// The generators and the data reader each carry a class Util of their own.
			found.Add(new(Project(tree.FilePath) + key, isType ? "type" : "function", tree.FilePath, tree.GetLineSpan(NameOf(member).Span).StartLinePosition.Line + 1,
				span.StartLinePosition.Line + 1, span.EndLinePosition.Line - span.StartLinePosition.Line + 1, type.Length == 0 ? key : key[(type.Length + 1)..], type,
				Head(member) is { } head ? Fingerprint(head) : "", text, loose,
				isType ? DerivedType(member) : Derived(member), isType ? "" : Order(member), isType ? [] : bases.Above(member),
				isType && member.Modifiers.Any(SyntaxKind.PartialKeyword) ? member.Ancestors().OfType<BaseNamespaceDeclarationSyntax>().FirstOrDefault()?.Name.ToString() ?? "" : null,
				Comments.Concepts(member, isType)));
		}

		return found;
	}

	private static string Project(string path) => path.StartsWith("RotationSolver.", StringComparison.Ordinal) ? path["RotationSolver.".Length..path.IndexOf('/')] + ":" : "";

	private static SyntaxToken NameOf(MemberDeclarationSyntax member) => member switch
	{
		BaseTypeDeclarationSyntax x => x.Identifier,
		DelegateDeclarationSyntax x => x.Identifier,
		MethodDeclarationSyntax x => x.Identifier,
		PropertyDeclarationSyntax x => x.Identifier,
		ConstructorDeclarationSyntax x => x.Identifier,
		FieldDeclarationSyntax x => x.Declaration.Variables[0].Identifier,
		_ => member.GetFirstToken(),
	};

	/// <summary>The code without comments and white space, so that a moved or reformatted function keeps its description.</summary>
	private static string Fingerprint(IEnumerable<SyntaxToken> tokens) =>
		Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(string.Join(' ', tokens.Select(static t => t.Text)))))[..12];

	/// <summary>
	/// What a description rests on. A function: all of it. An enum: its names and values. A type without functions: all of it, since only
	/// its fields say what it is. Any other type: its name, parameters, base types and constraints, for its body is the functions' matter;
	/// attributes are left out, because a rotation's names the version of the game. Null for a part of a partial type that adds none of these.
	/// </summary>
	private static IEnumerable<SyntaxToken>? Head(MemberDeclarationSyntax member)
	{
		switch (member)
		{
			case EnumDeclarationSyntax x:
				return x.Members.SelectMany(static m => (m.EqualsValue?.DescendantTokens() ?? []).Prepend(m.Identifier)).Concat(x.BaseList?.DescendantTokens() ?? []).Prepend(x.Identifier);
			case TypeDeclarationSyntax x:
				var isPart = x.Modifiers.Any(SyntaxKind.PartialKeyword);
				if (!isPart && !x.DescendantNodes().OfType<MemberDeclarationSyntax>().Any(static m => !Keys.IsType(m) && Keys.Of(m) is not null))
				{
					return x.DescendantTokens();
				}

				var more = new SyntaxNode?[] { x.TypeParameterList, x.ParameterList, x.BaseList }.Concat(x.ConstraintClauses)
					.OfType<SyntaxNode>().SelectMany(static n => n.DescendantTokens()).ToList();
				return isPart && more.Count == 0 ? null : more.Prepend(x.Identifier);
			default:
				return member.DescendantTokens();
		}
	}

	private static string DerivedType(MemberDeclarationSyntax member)
	{
		if (member is EnumDeclarationSyntax { Members.Count: > 0 and <= 6 } small)
		{
			return "One of " + string.Join(", ", small.Members.Select(static m => Keys.Flat(m.Identifier.Text + " " + m.EqualsValue))) + ".";
		}

		// A rotation says in its attribute what it is.
		var rotation = member.AttributeLists.SelectMany(static l => l.Attributes).FirstOrDefault(static a => a.Name.ToString() is "Rotation");
		return rotation is null ? "" : "Rotation " + Keys.Flat(rotation.ArgumentList?.Arguments.FirstOrDefault()?.ToString() ?? "")
			+ ((member as BaseTypeDeclarationSyntax)?.BaseList is { } list ? ", a " + Keys.Flat(list.Types.ToString()) : "") + ".";
	}

	private static string Derived(MemberDeclarationSyntax member)
	{
		if (member is MethodDeclarationSyntax { Identifier.Text: var name, ParameterList.Parameters: [{ Type: { } only } setting] } method
			&& name.StartsWith("Modify", StringComparison.Ordinal) && only.ToString() == "ActionSetting")
		{
			// What a condition of the action does when it is asked is no setting of it.
			var root = setting.Identifier.Text + ".";
			var done = method.DescendantNodes(static n => n is not AnonymousFunctionExpressionSyntax).OfType<ExpressionStatementSyntax>()
				.Select(static s => s.Expression).Concat(method.ExpressionBody is { } arrow ? [arrow.Expression] : [])
				.Select(e => e is AssignmentExpressionSyntax a && Keys.Flat(a.Left.ToString()) is var left && left.StartsWith(root, StringComparison.Ordinal)
					? left[root.Length..] : Keys.Flat(e.ToString())).Distinct().ToList();
			return $"Settings of the action {name["Modify".Length..]}: " + (done.Count == 0 ? "changes nothing." : "sets " + string.Join(", ", done) + ".");
		}

		return Short(member) ?? "";
	}

	/// <summary>
	/// What a function that hands out an action asks, in the order it asks: the actions, the choosing functions it hands the question on
	/// to, and an action it gives without asking. Empty for any other function and for one that is short enough to be shown whole.
	/// </summary>
	private static string Order(MemberDeclarationSyntax member)
	{
		if (member is not MethodDeclarationSyntax method || Short(member) is not null
			|| method.ParameterList.Parameters.FirstOrDefault(static p => p.Modifiers.Any(SyntaxKind.OutKeyword) && p.Type?.ToString() is "IAction" or "IAction?")?.Identifier.Text is not { } given)
		{
			return "";
		}

		// The names under which the chosen action reaches the caller: the parameter, and what is assigned to it.
		var assigned = member.DescendantNodes().OfType<AssignmentExpressionSyntax>().Where(a => a.Left is IdentifierNameSyntax { Identifier.Text: var to } && to == given).ToList();
		var names = assigned.Select(static a => a.Right).OfType<IdentifierNameSyntax>().Select(static x => x.Identifier.Text).Append(given).ToHashSet();
		List<string> asked = [];
		foreach (var node in member.DescendantNodes())
		{
			var what = node switch
			{
				InvocationExpressionSyntax call when call.ArgumentList.Arguments.FirstOrDefault(static a => a.RefKindKeyword.IsKind(SyntaxKind.OutKeyword)) is { } handed => Asked(call, handed, names),
				AssignmentExpressionSyntax a when assigned.Contains(a) && a.Right is not (IdentifierNameSyntax or LiteralExpressionSyntax or DefaultExpressionSyntax or PostfixUnaryExpressionSyntax) => Keys.Flat(a.Right.ToString()),
				AssignmentExpressionSyntax { Right: IdentifierNameSyntax { Identifier.Text: var action } } a when assigned.Contains(a) && char.IsUpper(action[0]) => action,
				_ => null,
			};
			if (what is not null && (asked.Count == 0 || asked[^1] != what))
			{
				asked.Add(what);
			}
		}

		return asked.Count == 0 ? "" : "Asks in this order, each under conditions of its own: " + string.Join(", ", asked) + ".";
	}

	private static string? Asked(InvocationExpressionSyntax call, ArgumentSyntax handed, HashSet<string> names)
	{
		// "x?.F(…)" holds x above the call.
		var (on, name) = call.Expression switch
		{
			MemberAccessExpressionSyntax x => (x.Expression, x.Name.ToString()),
			MemberBindingExpressionSyntax x => (call.Ancestors().OfType<ConditionalAccessExpressionSyntax>().First().Expression, x.Name.ToString()),
			SimpleNameSyntax x => ((ExpressionSyntax?)null, x.ToString()),
			_ => (null, null),
		};
		if (name is null)
		{
			return null;
		}

		if (name == "CanUse" && on is not null and not BaseExpressionSyntax)
		{
			return Origin(on);
		}

		var into = handed.Expression switch
		{
			IdentifierNameSyntax x => x.Identifier.Text,
			DeclarationExpressionSyntax { Designation: SingleVariableDesignationSyntax x } => x.Identifier.Text,
			_ => "",
		};
		return names.Contains(into) ? (on is null ? "" : Keys.Flat(on.ToString()) + ".") + name + "()" : null;
	}

	/// <summary>An action, named by the list a loop takes it from or by the value a local name was given: the local name says nothing.</summary>
	private static string Origin(ExpressionSyntax action)
	{
		if (action is IdentifierNameSyntax { Identifier.Text: var local } && char.IsLower(local[0]))
		{
			foreach (var above in action.Ancestors().OfType<StatementSyntax>())
			{
				if (above is ForEachStatementSyntax each && each.Identifier.Text == local)
				{
					return "each of " + Keys.Flat(each.Expression.ToString());
				}

				if (above.Parent is BlockSyntax block && block.Statements.TakeWhile(s => s != above).OfType<LocalDeclarationStatementSyntax>()
					.SelectMany(static s => s.Declaration.Variables).FirstOrDefault(v => v.Identifier.Text == local)?.Initializer is { } value)
				{
					return Keys.Flat(value.Value.ToString()) is { Length: <= ShortText / 2 } short_ ? short_ : local;
				}
			}
		}

		return Keys.Flat(action.ToString());
	}

	/// <summary>The code itself, where it is one expression or one statement and fits a line.</summary>
	private static string? Short(MemberDeclarationSyntax member)
	{
		var code = member switch
		{
			ConstructorDeclarationSyntax { Initializer: { } first, Body.Statements.Count: 0 } => first.ToString(),
			ConstructorDeclarationSyntax { Initializer: { } first, Body.Statements: [ExpressionStatementSyntax one] } => first + " { " + one + " }",
			ConstructorDeclarationSyntax { Initializer: { } first, ExpressionBody: { } arrow } => first + " => " + arrow.Expression,
			BaseMethodDeclarationSyntax { ExpressionBody: { } arrow } => "= " + arrow.Expression,
			BaseMethodDeclarationSyntax { Body: { Statements.Count: 0 } } => "Does nothing.",
			BaseMethodDeclarationSyntax { Body: { Statements: [ReturnStatementSyntax { Expression: { } value }] } } => "= " + value,
			BaseMethodDeclarationSyntax { Body: { Statements: [ExpressionStatementSyntax one] } } => one.ToString(),
			PropertyDeclarationSyntax { Initializer.Value: AnonymousFunctionExpressionSyntax held } => "= " + held,
			FieldDeclarationSyntax { Declaration.Variables: [{ Initializer.Value: AnonymousFunctionExpressionSyntax held }] } => "= " + held,
			PropertyDeclarationSyntax { ExpressionBody: { } arrow } => "= " + arrow.Expression,
			PropertyDeclarationSyntax { AccessorList.Accessors: [{ Keyword.Text: "get" } only] } => only switch
			{
				{ ExpressionBody: { } arrow } => "= " + arrow.Expression,
				{ Body.Statements: [ReturnStatementSyntax { Expression: { } value }] } => "= " + value,
				_ => null,
			},
			PropertyDeclarationSyntax { AccessorList: { } both } when both.Accessors.All(static a => a.ExpressionBody is not null) => both.ToString(),
			_ => null,
		};
		if (code is null || member.DescendantTokens().Count() > ShortTokens)
		{
			return null;
		}

		code = Keys.Flat(Regex.Replace(code, @"//[^\n]*", ""));
		return code.Length <= ShortText ? code : null;
	}
}

/// <summary>Finds the members an override fills in, by the names in the base lists.</summary>
internal sealed class Bases
{
	private readonly Dictionary<string, List<string>> _above = [];
	private readonly Dictionary<string, string> _members = [];

	/// <summary>The base types only the written-out code of the generators names: a job's rotation is a CustomRotation there.</summary>
	public static IEnumerable<(string Type, string Base)> Generated(string root) => Directory.EnumerateDirectories(root, "RotationSolver*")
		.SelectMany(static folder => Directory.EnumerateFiles(folder, "*.resx", SearchOption.AllDirectories))
		.SelectMany(static path => Regex.Matches(File.ReadAllText(path), @"\bpartial class (?<type>\w+)\s*:\s*(?<above>\w+)"))
		.Select(static m => (m.Groups["type"].Value, m.Groups["above"].Value)).Distinct();

	public static Bases Of(IEnumerable<SyntaxTree> trees, IEnumerable<(string Type, string Base)> generated)
	{
		var bases = new Bases();
		foreach (var (type, above) in generated)
		{
			bases._above[type] = [above];
		}

		foreach (var type in trees.SelectMany(static t => t.GetRoot().DescendantNodes().OfType<TypeDeclarationSyntax>()))
		{
			var above = bases._above.TryGetValue(type.Identifier.Text, out var known) ? known : bases._above[type.Identifier.Text] = [];
			above.AddRange(type.BaseList?.Types.Select(static b => Simple(b.Type)) ?? []);
			foreach (var member in type.Members)
			{
				if (Name(member) is { } name && Keys.Of(member) is { } key)
				{
					bases._members.TryAdd(type.Identifier.Text + "." + name, key);
				}
			}
		}

		return bases;
	}

	/// <summary>The keys of the members this one overrides or takes its documentation from, the nearest first; none for any other.</summary>
	public string[] Above(MemberDeclarationSyntax member)
	{
		if (!(member.Modifiers.Any(SyntaxKind.OverrideKeyword) || Comments.Inherits(member)) || Name(member) is not { } name || member.Parent is not TypeDeclarationSyntax type)
		{
			return [];
		}

		List<string> found = [];

		var next = new Queue<string>(_above.GetValueOrDefault(type.Identifier.Text, []));
		HashSet<string> seen = [type.Identifier.Text];
		while (next.TryDequeue(out var one))
		{
			if (!seen.Add(one))
			{
				continue;
			}

			if (_members.TryGetValue(one + "." + name, out var key))
			{
				found.Add(key);
			}

			foreach (var above in _above.GetValueOrDefault(one, []))
			{
				next.Enqueue(above);
			}
		}

		return [.. found];
	}

	private static string? Name(MemberDeclarationSyntax member) => member switch
	{
		MethodDeclarationSyntax x => x.Identifier.Text + "/" + x.ParameterList.Parameters.Count,
		PropertyDeclarationSyntax x => x.Identifier.Text,
		_ => null,
	};

	private static string Simple(TypeSyntax type) => type switch
	{
		QualifiedNameSyntax x => x.Right.Identifier.Text,
		SimpleNameSyntax x => x.Identifier.Text,
		_ => type.ToString(),
	};
}

internal static class Comments
{
	/// <summary>The text above a member: its documentation comment, else the block of // lines that touches it.</summary>
	public static (string Text, bool Loose) Of(MemberDeclarationSyntax member)
	{
		var trivia = member.GetLeadingTrivia();
		foreach (var doc in trivia.Select(static t => t.GetStructure()).OfType<DocumentationCommentTriviaSyntax>())
		{
			var parts = doc.Content.OfType<XmlElementSyntax>().ToLookup(static e => e.StartTag.Name.ToString(), static e => Plain(e.Content));
			var text = string.Join(' ', new[] { "summary", "value", "returns", "remarks" }.SelectMany(tag => parts[tag]).Where(static t => t.Length > 0));
			if (text.Length > 0)
			{
				return (text, false);
			}
		}

		List<string> lines = [];
		var breaks = 0;
		foreach (var one in trivia.Reverse())
		{
			if (one.IsKind(SyntaxKind.EndOfLineTrivia))
			{
				if (++breaks > 1)
				{
					break;
				}
			}
			else if (one.IsKind(SyntaxKind.SingleLineCommentTrivia))
			{
				breaks = 0;
				lines.Insert(0, one.ToString().TrimStart('/').Trim());
			}
			else if (!one.IsKind(SyntaxKind.WhitespaceTrivia))
			{
				break;
			}
		}

		// Code somebody switched off, a rule of dashes and a one-word divider describe nothing.
		var loose = Keys.Flat(string.Join(' ', lines));
		var isText = loose.Count(static c => c == ' ') >= 2 && !lines.Any(static l => l.EndsWith(';') || l.EndsWith('{') || l == "}") && !loose.StartsWith("--") && !loose.StartsWith("==");
		return isText ? (loose, true) : ("", false);
	}

	public static bool Inherits(MemberDeclarationSyntax member) => member.GetLeadingTrivia().Select(static t => t.GetStructure())
		.OfType<DocumentationCommentTriviaSyntax>().Any(static d => d.DescendantNodes().OfType<XmlEmptyElementSyntax>().Any(static e => e.Name.ToString() == "inheritdoc"));

	/// <summary>The concepts the comments above and inside a function name; for a type only those above it.</summary>
	public static int[] Concepts(MemberDeclarationSyntax member, bool headOnly) =>
	[
		.. (headOnly ? member.GetLeadingTrivia() : member.DescendantTrivia().Where(static t => t.IsKind(SyntaxKind.SingleLineCommentTrivia)
				|| t.IsKind(SyntaxKind.MultiLineCommentTrivia) || t.IsKind(SyntaxKind.SingleLineDocumentationCommentTrivia)))
			.SelectMany(static t => Regex.Matches(t.ToFullString(), @"[Cc]oncepts? (\d\d)(?:(?:,| and) (\d\d))*"))
			.SelectMany(static m => m.Groups[2].Captures.Prepend<Capture>(m.Groups[1]))
			.Select(static c => int.Parse(c.Value)).Distinct().Order(),
	];

	private static string Plain(SyntaxList<XmlNodeSyntax> content)
	{
		var text = new StringBuilder();
		foreach (var node in content)
		{
			switch (node)
			{
				case XmlTextSyntax x:
					foreach (var token in x.TextTokens)
					{
						text.Append(token.IsKind(SyntaxKind.XmlTextLiteralNewLineToken) ? " " : token.ValueText);
					}

					break;
				case XmlEmptyElementSyntax x:
					text.Append(' ').Append(string.Concat(x.Attributes.Select(static a => a switch
					{
						XmlCrefAttributeSyntax c => c.Cref.ToString(),
						XmlNameAttributeSyntax n => n.Identifier.ToString(),
						XmlTextAttributeSyntax t => string.Concat(t.TextTokens),
						_ => "",
					})));
					break;
				case XmlElementSyntax x:
					text.Append(' ').Append(Plain(x.Content));
					break;
			}
		}

		return Regex.Replace(Keys.Flat(text.ToString()), @" (?=[.,;:)](?:\s|$))", "");
	}
}

internal static class Graph
{
	public static int Print(string root, string command)
	{
		var project = Path.Combine(root, "RotationSolver");
		var arguments = JsonDocument.Parse(File.ReadAllText(command)).RootElement.GetProperty("Items").GetProperty("CscCommandLineArgs")
			.EnumerateArray().Select(static x => x.GetProperty("Identity").GetString()!);
		var line = CSharpCommandLineParser.Default.Parse(arguments, project, null);
		var trees = line.SourceFiles.AsParallel().AsOrdered()
			.Select(f => CSharpSyntaxTree.ParseText(SourceText.From(File.ReadAllText(f.Path), Encoding.UTF8), line.ParseOptions, f.Path)).ToArray();
		Compilation bare = CSharpCompilation.Create("graph", trees, line.MetadataReferences.Select(r => MetadataReference.CreateFromFile(Path.Combine(project, r.Reference))), line.CompilationOptions);
		var generators = line.AnalyzerReferences.Select(r => new AnalyzerFileReference(Path.GetFullPath(Path.Combine(project, r.FilePath)), new Loader()))
			.SelectMany(static r => r.GetGenerators(LanguageNames.CSharp));
		CSharpGeneratorDriver.Create(generators, line.AdditionalFiles.Select(static f => (AdditionalText)new Extra(f.Path)), (CSharpParseOptions)line.ParseOptions)
			.RunGeneratorsAndUpdateCompilation(bare, out var whole, out _);
		var (pairs, missed) = Pairs(whole, whole.SyntaxTrees);
		foreach (var (from, to) in pairs)
		{
			Console.WriteLine(from + "\t" + to);
		}

		// Without the references of the build nothing resolves, and an empty list of callers would read as "nobody calls it".
		Console.Error.WriteLine($"{pairs.Count} pairs, {missed.Count} names unresolved");
		return missed.Count * 100 > pairs.Count ? 1 : 0;
	}

	public static (List<(string From, string To)> Pairs, List<string> Missed) Pairs(Compilation whole, IEnumerable<SyntaxTree> trees)
	{
		var pairs = new ConcurrentDictionary<(string, string), bool>();
		var missed = new ConcurrentBag<string>();
		Parallel.ForEach(trees, tree =>
		{
			var model = whole.GetSemanticModel(tree);
			foreach (var member in tree.GetRoot().DescendantNodes().OfType<MemberDeclarationSyntax>())
			{
				if (Keys.IsType(member) || member is BaseNamespaceDeclarationSyntax or GlobalStatementSyntax)
				{
					continue;
				}

				// A field or an auto-property calls through its start value; it is no function and is named as itself.
				var from = Keys.Of(member) ?? Keys.TypeOf(member) + "." + (member switch
				{
					PropertyDeclarationSyntax x => x.Identifier.Text,
					BaseFieldDeclarationSyntax x => x.Declaration.Variables[0].Identifier.Text,
					_ => "?",
				});
				// Whoever calls the member of a base class or an interface reaches the one that fills it in.
				if (Keys.Of(member) is not null && model.GetDeclaredSymbol(member) is { } own)
				{
					foreach (var above in FilledIn(own))
					{
						if (above.DeclaringSyntaxReferences is [var place, ..] && Keys.Declared(place) is { } promise && Keys.Of(promise) is { } name)
						{
							pairs.TryAdd((name, from), true);
						}
					}
				}

				foreach (var node in member.DescendantNodes())
				{
					// A value read as another type calls the operator that turns it into one.
					if (node is ExpressionSyntax value && model.GetConversion(value) is { IsUserDefined: true, MethodSymbol: { } operation })
					{
						Add(from, operation);
					}

					if (node is not (SimpleNameSyntax or BaseObjectCreationExpressionSyntax or ConstructorInitializerSyntax or ElementAccessExpressionSyntax or BinaryExpressionSyntax))
					{
						continue;
					}

					var info = model.GetSymbolInfo(node);
					if (info.Symbol is null)
					{
						if (info.CandidateReason is not (CandidateReason.None or CandidateReason.MemberGroup))
						{
							missed.Add(node.ToString());
						}

						continue;
					}

					Add(from, info.Symbol);
				}
			}
		});
		return ([.. pairs.Keys.OrderBy(static p => p.Item1, StringComparer.Ordinal).ThenBy(static p => p.Item2, StringComparer.Ordinal)], [.. missed]);

		void Add(string from, ISymbol called)
		{
			foreach (var place in called.DeclaringSyntaxReferences)
			{
				if (Keys.Declared(place) is { } target && !Keys.IsType(target) && Keys.Of(target) is { } to && to != from)
				{
					pairs.TryAdd((from, to), true);
				}
			}
		}
	}

	private static IEnumerable<ISymbol> FilledIn(ISymbol own)
	{
		var overridden = own switch { IMethodSymbol x => x.OverriddenMethod, IPropertySymbol x => (ISymbol?)x.OverriddenProperty, _ => null };
		return (overridden is null ? [] : new[] { overridden }).Concat(own.ContainingType.AllInterfaces.SelectMany(static i => i.GetMembers())
			.Where(promise => SymbolEqualityComparer.Default.Equals(own.ContainingType.FindImplementationForInterfaceMember(promise), own)));
	}

	private sealed class Loader : IAnalyzerAssemblyLoader
	{
		public void AddDependencyLocation(string fullPath) { }
		public Assembly LoadFromPath(string fullPath) => Assembly.LoadFrom(fullPath);
	}

	private sealed class Extra(string path) : AdditionalText
	{
		public override string Path => path;
		public override SourceText? GetText(CancellationToken cancellationToken = default) => SourceText.From(File.ReadAllText(path), Encoding.UTF8);
	}
}

internal static class SelfTest
{
	private static int _failed;

	public static int Run()
	{
		// Every source file of every project is read, none that is written by a build.
		var folder = Directory.CreateTempSubdirectory("funcdocs");
		foreach (var path in new[] { "RotationSolver/Rotations/Healer/A.cs", "RotationSolver.GameData/B.cs", "RotationSolver/obj/C.cs", "Other/D.cs" })
		{
			var full = Path.Combine(folder.FullName, path);
			Directory.CreateDirectory(Path.GetDirectoryName(full)!);
			File.WriteAllText(full, "class X { }");
		}

		File.WriteAllText(Path.Combine(folder.FullName, "RotationSolver/R.resx"), "<value>public abstract partial class M : B\n{</value>");
		Expect("a base type only the generated code names", Bases.Generated(folder.FullName).ToList() is [("M", "B")]);
		File.WriteAllText(Path.Combine(folder.FullName, "RotationSolver/E.cs"), "// <auto-generated/>\nclass X { }");
		Expect("the files that are read", Scan.Files(folder.FullName).Select(static f => f.Path).ToList() is ["RotationSolver.GameData/B.cs", "RotationSolver/Rotations/Healer/A.cs"]);
		folder.Delete(true);

		const string Base = "class B { /// <summary>Says when. More.</summary>\n public virtual bool When(int a) { if (a > 1) { return true; } return false; } }";
		var big = "{ if (a > 1) { return true; } return false; }";

		// The fingerprint: what the function does changes it, how it is written down does not.
		var plain = Code("class C { bool F(int a) " + big + " }", "C.F(int)");
		Expect("white space and comments keep the fingerprint", plain == Code("class C\n{\n\t// new\n\tbool F(int a) " + big.Replace("return true", "/* x */ return  true") + "\n}", "C.F(int)"));
		Expect("a changed number changes it", plain != Code("class C { bool F(int a) " + big.Replace("> 1", "> 2") + " }", "C.F(int)"));
		Expect("a changed attribute changes it", plain != Code("class C { [Obsolete] bool F(int a) " + big + " }", "C.F(int)"));
		Expect("two names are not one", Code("class C { object F() { return new D(); } }", "C.F()") != Code("class C { object F() { return newD(); } }", "C.F()"));

		// Keys: overloads, explicit members and nested types stay apart.
		var keys = Scan.Of([("a.cs", "namespace N; class C<T> { class D { D() { } static D() { } int this[int i] => 1; } void F(out int a, List<int> b) { a = 1; } void I.F() { } int Auto { get; set; } int P => 1; int f; } interface I { void F(); int Q { get; } }")]).Select(static e => e.Key).ToList();
		foreach (var key in new[] { "C`1", "C`1.D", "C`1.D.D()", "C`1.D.static D()", "C`1.D.this[int]", "C`1.F(out int, List<int>)", "C`1.I.F()", "C`1.P", "I.F()", "I.Q" })
		{
			Expect("key " + key, keys.Contains(key));
		}

		Expect("another project keeps its own names", Scan.Of([("RotationSolver.GameData/Util.cs", "class Util { }")]).Single().Key == "GameData:Util");
		Expect("a field and an auto-property are no function", !keys.Contains("C`1.f") && !keys.Contains("C`1.Auto"));

		// Texts.
		Expect("the documentation comment is the text", Text("/// <summary>Reads <see cref=\"X\"/>, then <c>y</c>.</summary>\n/// <returns>One.</returns>") == ("Reads X, then y. One.", false));
		Expect("an empty summary is none", Text("/// <summary>\n/// \n/// </summary>") == ("", false));
		Expect("the // block that touches it counts, as loose", Text("// Not this one here.\n\n// Says what\n// it does.") == ("Says what it does.", true));
		Expect("a comment a blank line away does not", Text("// Says what it does.\n\n") == ("", false));
		Expect("switched-off code does not", Text("// var a = 1;\n// return a + 1;") == ("", false));

		// What the code says of itself.
		Expect("an expression", Derived("int F(int a) => a + 1;") == "= a + 1");
		Expect("a single return", Derived("int F(int a) { return a + 1; }") == "= a + 1");
		Expect("an empty body", Derived("void F(int a) { }") == "Does nothing.");
		Expect("a longer body says nothing", Derived("bool F(int a) " + big) == "");
		Expect("an expression that fills more than a line says nothing", Derived("int F(int a) => a" + string.Concat(Enumerable.Repeat("+a", 25)) + ";") == "");
		Expect("a promise without a body says nothing", Derived("abstract int F(int a);") == "");
		Expect("the settings of an action", Derived("static void ModifyRuinPvE(ref ActionSetting setting) { setting.StatusProvide = [A]; setting.ActionCheck = () => B; setting.StatusProvide = []; }", "ModifyRuinPvE(ref ActionSetting)")
			== "Settings of the action RuinPvE: sets StatusProvide, ActionCheck.");
		Expect("settings beside an assignment are shown too, a condition's body is not", Derived("static void ModifyX(ref ActionSetting setting) { setting.A.B = 1; Log(2); setting.C = () => { x = 1; Go(); return true; }; }", "ModifyX(ref ActionSetting)")
			== "Settings of the action X: sets A.B, Log(2), C.");
		Expect("so is a setting made by an expression", Derived("static void ModifyX(ref ActionSetting setting) => setting.A = 1;", "ModifyX(ref ActionSetting)") == "Settings of the action X: sets A.");
		Expect("a constructor shows what it hands to its base", Derived("C(int a) : base(a) { B = a; }", "C(int)") == ": base(a) { B = a; }" && Derived("C(int a) : this(a, 1) { }", "C(int)") == ": this(a, 1)");
		Expect("a field and an auto-property that hold a function are one", Derived("static readonly Func<int, int> F = a => a + 1;", "F") == "= a => a + 1" && Derived("static Func<int> F { get; } = () => 1;", "F") == "= () => 1");

		// The order: every way an action is asked or given, and nothing else.
		const string Asks = "Asks in this order, each under conditions of its own: ";
		Expect("the order in which actions are asked", Order("if (A.CanUse(out act)) return true; if (X && B.CanUse(out act, usedUp: true)) return true; if (B.CanUse(out act)) return true; if (Burst(out act)) return true; return base.F(out act);")
			== Asks + "A, B, Burst(), base.F().");
		Expect("one asked through ?. or a helper counts", Order("if (Duty?.F(out act) == true) return true; if (Helper.Try(1, out act)) return true; if (Other(out var got)) { act = got; return true; } return false;")
			== Asks + "Duty.F(), Helper.Try(), Other().");
		Expect("what is read and not handed on does not", Order("if (Map.TryGetValue(1, out var found) && A.CanUse(out act)) return true; return false;") == Asks + "A.");
		Expect("an action given without asking counts, taking one back does not", Order("act = null; if (X) { act = StonePvE; return true; } act = Best(1); act = default; act = null!; return true;") == Asks + "StonePvE, Best(1).");
		Expect("an action of a loop or a local is named by where it comes from", Order("foreach (var a in Potions) { if (a.CanUse(out act)) return true; } var b = Pick(); if (b.CanUse(out act)) return true; return false;") == Asks + "each of Potions, Pick().");
		Expect("a function that only reads an action's readiness is no choice", Of("bool F(int a) { if (A.CanUse(out _)) { return true; } return false; }", "F(int)") is { Derived: "", Order: "" });
		var over = Scan.Of([("a.cs", Base), ("b.cs", "class M : B { } class C : M { public override bool When(int a) " + big + " }")]).Single(static e => e.Key == "C.When(int)");
		Expect("an override knows what it fills in and has no description by that", over is { Derived: "", Above: ["B.When(int)"] });
		Expect("also over a base type the generated code names", Scan.Of([("a.cs", Base), ("b.cs", "partial class M { } class C : M { public override bool When(int a) " + big + " }")], [("M", "B")]).Single(static e => e.Key == "C.When(int)").Above is ["B.When(int)"]);
		Expect("a member of the same name that overrides nothing does not", Scan.Of([("a.cs", Base), ("b.cs", "class C : B { public new bool When(int a) " + big + " }")]).Single(static e => e.Key == "C.When(int)").Above is []);

		// Types: what the description rests on.
		Expect("a record's parameters", Code("record R(int A) { int F() => A; }", "R") != Code("record R(float A) { int F() => 1; }", "R"));
		Expect("a base type", Code("class C : A { int F() => 1; }", "C") != Code("class C : B { int F() => 1; }", "C"));
		Expect("a field of a type without functions", Code("struct S { int A; }", "S") != Code("struct S { int A; int B; }", "S"));
		Expect("the value of an enum", Code("enum E { A = 1, B }", "E") != Code("enum E { A = 2, B }", "E"));
		Expect("not a function's body, nor an attribute", Code("[X(1)] class C : A { int F() => 1; }", "C") == Code("[X(2)] class C : A { int F() => 2; }", "C"));
		Expect("a part that adds nothing to the head says so", Code("namespace N { partial class C { int F() => 1; } }", "C") == "" && Code("partial class C : A { }", "C") != "");
		Expect("a part names its namespace, a whole type none", Scan.Of([("a.cs", "namespace N; partial class C { } class D { }")]).Select(static e => e.Part).ToList() is ["N", null] or [null, "N"]);
		Expect("a concept named inside", Scan.Of([("a.cs", "class C { int F() { // concept 08, \"X\" and concepts 07 and 13\n return 1; } }")]).Single(static e => e.Key == "C.F()").Concepts is [7, 8, 13]);

		// Calls: the overload that is meant, not the name.
		var core = AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!.ToString()!.Split(Path.PathSeparator).Where(static p => Path.GetFileName(p) is "System.Runtime.dll" or "System.Private.CoreLib.dll").Select(static p => MetadataReference.CreateFromFile(p));
		var tree = CSharpSyntaxTree.ParseText("static class E { public static int Twice(this int a) => a * 2; public static int Any<T>(this T a) => 1; } class C { int F(int a) => a; int F(string a) => 1; int G() => F(1); int H() => 3.Twice(); int I() => Nowhere(1); int J() => 3.Any(); int K() => K(); } abstract class P { public abstract int V(); } interface I { int W(); } class T { public static implicit operator int(T a) => 1; int Y(T a) => 1 + a; static readonly System.Func<int, int> L = a => a; int Z() => L(1); } class Q : P, I { public override int V() => 1; int I.W() => 2; int X() => 3; }");
		var (pairs, missed) = Graph.Pairs(CSharpCompilation.Create("t", [tree], core, new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary)), [tree]);
		Expect("the overload called", pairs.Contains(("C.G()", "C.F(int)")) && !pairs.Contains(("C.G()", "C.F(string)")));
		Expect("a function that calls itself is not its own caller", !pairs.Contains(("C.K()", "C.K()")));
		Expect("a base and an interface member lead to what fills them in", pairs.Contains(("P.V()", "Q.V()")) && pairs.Contains(("I.W()", "Q.I.W()")) && !pairs.Any(static p => p.To == "Q.X()"));
		Expect("a value turned into another type calls its operator", pairs.Contains(("T.Y(T)", "T.operator int(T)")));
		Expect("a function held in a field", pairs.Contains(("T.Z()", "T.L")));
		Expect("an extension called on its value", pairs.Contains(("C.H()", "E.Twice(int)")) && pairs.Contains(("C.J()", "E.Any`1(T)")));

		Console.WriteLine(_failed == 0 ? "funcdocs self-test ok" : $"funcdocs self-test: {_failed} FAILED");
		return _failed == 0 ? 0 : 1;
	}

	private static string Order(string body) => Of("bool F(out IAction? act) { " + body + " }", "F(out IAction?)").Order;

	private static string Code(string text, string key) => Scan.Of([("a.cs", text)]).Single(e => e.Key == key).Code;

	private static (string, bool) Text(string above) =>
		Scan.Of([("a.cs", "class C {\n" + above + "\nbool F(int a) { if (a > 1) { return true; } return false; } }")]).Where(static e => e.Key == "C.F(int)").Select(static e => (e.Text, e.Loose)).Single();

	private static string Derived(string member, string name = "F(int)") => Of(member, name).Derived;

	private static Entry Of(string member, string name) => Scan.Of([("a.cs", "class C { " + member + " }")]).Single(e => e.Key == "C." + name);

	private static void Expect(string what, bool holds)
	{
		if (!holds)
		{
			_failed++;
			Console.Error.WriteLine($"self-test FAILED: {what}");
		}
	}
}
