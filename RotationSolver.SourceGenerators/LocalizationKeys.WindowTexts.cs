using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace RotationSolver.SourceGenerators;

public static partial class LocalizationKeys
{
	/// <summary>
	/// True for a call written as Loc.Text(...) or Loc.Say(...) with at least one argument: a text a window writes
	/// itself, whose English text is its own key. Only the form of the call is tested; whether the argument can be
	/// collected is decided by WindowText.
	/// </summary>
	public static bool IsWindowText(SyntaxNode node)
		=> node is InvocationExpressionSyntax
		{
			ArgumentList.Arguments.Count: > 0,
			Expression: MemberAccessExpressionSyntax
			{
				Expression: IdentifierNameSyntax { Identifier.ValueText: "Loc" },
				Name.Identifier.ValueText: "Text" or "Say",
			},
		};

	/// <summary>
	/// The text of such a call, or null where nothing can be collected: the argument is no constant, and for <c>Loc.Say</c>
	/// no interpolated string either.
	/// </summary>
	public static string? WindowText(SyntaxNode node, SemanticModel model)
	{
		var call = (InvocationExpressionSyntax)node;
		var argument = call.ArgumentList.Arguments[0].Expression;
		if (model.GetConstantValue(argument) is { HasValue: true, Value: string text })
		{
			return text;
		}

		var sentence = new StringBuilder();
		var values = 0;
		return ((MemberAccessExpressionSyntax)call.Expression).Name.Identifier.ValueText == "Say" && AddSentence(argument, sentence, ref values)
			? sentence.ToString()
			: null;
	}

	/// <summary>
	/// The key PhraseHandler builds while the plugin runs: the words, and {n} with the format of each value. Interpolated
	/// strings joined by + are one sentence to the compiler, and here too.
	/// </summary>
	private static bool AddSentence(ExpressionSyntax expression, StringBuilder sentence, ref int values)
	{
		if (expression is BinaryExpressionSyntax { RawKind: (int)SyntaxKind.AddExpression } sum)
		{
			return AddSentence(sum.Left, sentence, ref values) && AddSentence(sum.Right, sentence, ref values);
		}

		if (expression is not InterpolatedStringExpressionSyntax interpolated)
		{
			return false;
		}

		foreach (var content in interpolated.Contents)
		{
			if (content is InterpolatedStringTextSyntax words)
			{
				var text = words.TextToken.ValueText.Replace("{{", "{").Replace("}}", "}");
				_ = sentence.Append(text.Replace("{", "{{").Replace("}", "}}"));
			}
			else if (content is InterpolationSyntax value)
			{
				_ = sentence.Append('{').Append(values++);
				_ = value.AlignmentClause == null ? sentence : sentence.Append(',').Append(value.AlignmentClause.Value);
				_ = value.FormatClause == null ? sentence : sentence.Append(':').Append(value.FormatClause.FormatStringToken.ValueText);
				_ = sentence.Append('}');
			}
		}

		return true;
	}

	/// <summary>A sentence of values and marks alone has no words to translate.</summary>
	public static bool HasWords(string text)
	{
		var inValue = false;
		foreach (var letter in text)
		{
			inValue = letter == '{' || (inValue && letter != '}');
			if (!inValue && char.IsLetter(letter))
			{
				return true;
			}
		}

		return false;
	}

	/// <summary>
	/// Adds the text of every Loc.Text and Loc.Say call in the compilation, as its own key; silently skips calls whose
	/// text cannot be read at compile time or has no words.
	/// </summary>
	private static void CollectWindowTexts(Compilation compilation, List<KeyValuePair<string, string>> output)
	{
		foreach (var tree in compilation.SyntaxTrees)
		{
			SemanticModel? model = null;
			foreach (var node in tree.GetRoot().DescendantNodes())
			{
				if (IsWindowText(node) && WindowText(node, model ??= compilation.GetSemanticModel(tree)) is { } text && HasWords(text))
				{
					output.Add(new KeyValuePair<string, string>(text, text));
				}
			}
		}
	}
}
