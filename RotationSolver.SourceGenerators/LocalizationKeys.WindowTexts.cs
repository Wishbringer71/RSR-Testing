using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace RotationSolver.SourceGenerators;

public static partial class LocalizationKeys
{
	/// <summary>
	/// A text a window writes itself: the constant first argument of <c>Loc.Text</c>. The English text
	/// is its own key (concept 24, "Übersetzungen: jeder heutige Text in jeder Sprache").
	/// </summary>
	public static bool IsWindowText(SyntaxNode node)
		=> node is InvocationExpressionSyntax
		{
			ArgumentList.Arguments.Count: > 0,
			Expression: MemberAccessExpressionSyntax
			{
				Expression: IdentifierNameSyntax { Identifier.ValueText: "Loc" },
				Name.Identifier.ValueText: "Text",
			},
		};

	/// <summary>The text of such a call, or null where the argument is no constant and nothing can be collected.</summary>
	public static string? WindowText(SyntaxNode node, SemanticModel model)
		=> model.GetConstantValue(((InvocationExpressionSyntax)node).ArgumentList.Arguments[0].Expression) is { HasValue: true, Value: string text }
			? text
			: null;

	private static void CollectWindowTexts(Compilation compilation, List<KeyValuePair<string, string>> output)
	{
		foreach (var tree in compilation.SyntaxTrees)
		{
			SemanticModel? model = null;
			foreach (var node in tree.GetRoot().DescendantNodes())
			{
				if (IsWindowText(node) && WindowText(node, model ??= compilation.GetSemanticModel(tree)) is { } text)
				{
					output.Add(new KeyValuePair<string, string>(text, text));
				}
			}
		}
	}
}
