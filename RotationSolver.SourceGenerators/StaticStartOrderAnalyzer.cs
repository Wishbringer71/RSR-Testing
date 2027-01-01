using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;
using System.Collections.Immutable;

namespace RotationSolver.SourceGenerators;

/// <summary>
/// Refuses a start value of a static member that reads another start value of its class from another file, or from
/// further down in the same file (RS010, concept 24, "Prüfungen der Struktur und Messung im Kampf"). Start values run in
/// the order of the text and across partial files in the order the build lists them, which differs between Windows and
/// Linux: read too early, a member is still null or 0, and the class throws when it is first used or works on with 0.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class StaticStartOrderAnalyzer : DiagnosticAnalyzer
{
	private static readonly DiagnosticDescriptor Descriptor = new(
		"RS010",
		"Start value reads a member that may not have its own yet",
		"The start value of '{0}' reads '{1}', which gets its own in {2}; put both in one file, the one read first",
		"Initialization",
		DiagnosticSeverity.Error,
		true);

	/// <inheritdoc/>
	public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics { get; } = [Descriptor];

	/// <summary>
	/// Registers the check for every field and property start value, generated code included, and allows it to run in
	/// parallel.
	/// </summary>
	public override void Initialize(AnalysisContext context)
	{
		context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.Analyze | GeneratedCodeAnalysisFlags.ReportDiagnostics);
		context.EnableConcurrentExecution();
		context.RegisterOperationAction(Check, OperationKind.FieldInitializer, OperationKind.PropertyInitializer);
	}

	/// <summary>
	/// Reports RS010 for a static start value that reads, directly or through code it calls, a static member of the
	/// same class whose own start value stands in another file or further down. Constants, instance members and the
	/// member itself are left out.
	/// </summary>
	private static void Check(OperationAnalysisContext context)
	{
		var owners = context.Operation switch
		{
			IFieldInitializerOperation field => field.InitializedFields.CastArray<ISymbol>(),
			IPropertyInitializerOperation property => property.InitializedProperties.CastArray<ISymbol>(),
			_ => [],
		};

		foreach (var owner in owners)
		{
			if (!owner.IsStatic || owner is IFieldSymbol { IsConst: true })
			{
				continue;
			}

			var walk = new Walk(owner.ContainingType, context.Compilation, context.CancellationToken);
			walk.Visit(context.Operation);
			var tree = context.Operation.Syntax.SyntaxTree;
			var start = context.Operation.Syntax.SpanStart;
			foreach (var read in walk.Read)
			{
				var place = StartValue(read, context.CancellationToken);
				if (place == null || SymbolEqualityComparer.Default.Equals(read, owner)
					|| (place.SyntaxTree == tree && place.SpanStart < start))
				{
					continue;
				}

				var where = place.SyntaxTree == tree ? "a later line" : "another file";
				context.ReportDiagnostic(Diagnostic.Create(Descriptor, context.Operation.Syntax.GetLocation(), owner.Name, read.Name, where));
			}
		}
	}

	/// <summary>
	/// Returns the syntax of the start value a field or property is declared with, or null when it has none or is
	/// declared in another assembly.
	/// </summary>
	private static SyntaxNode? StartValue(ISymbol member, CancellationToken cancel)
	{
		foreach (var reference in member.DeclaringSyntaxReferences)
		{
			switch (reference.GetSyntax(cancel))
			{
				case VariableDeclaratorSyntax { Initializer: { } field }:
					return field;
				case PropertyDeclarationSyntax { Initializer: { } property }:
					return property;
			}
		}

		return null;
	}

	/// <summary>What a start value reads when it runs: its own text and every method, property and constructor of this
	/// project it calls. The body of a lambda and a method handed over read only once they are called.</summary>
	private sealed class Walk(INamedTypeSymbol type, Compilation compilation, CancellationToken cancel) : OperationWalker
	{
		private readonly HashSet<ISymbol> _entered = new(SymbolEqualityComparer.Default);

		public HashSet<ISymbol> Read { get; } = new(SymbolEqualityComparer.Default);

		public override void VisitAnonymousFunction(IAnonymousFunctionOperation operation) { }

		public override void VisitLocalFunction(ILocalFunctionOperation operation) { }

		public override void VisitMethodReference(IMethodReferenceOperation operation) { }

		public override void VisitNameOf(INameOfOperation operation) { }

		/// <summary>
		/// Notes a field the start value reads, unless it is a constant, and walks on into the operands.
		/// </summary>
		public override void VisitFieldReference(IFieldReferenceOperation operation)
		{
			if (!operation.Field.IsConst)
			{
				Note(operation.Field);
			}

			base.VisitFieldReference(operation);
		}

		/// <summary>
		/// Notes a property the start value uses and follows the code of both its accessors, whether it is read or
		/// written.
		/// </summary>
		public override void VisitPropertyReference(IPropertyReferenceOperation operation)
		{
			Note(operation.Property);
			Enter(operation.Property);
			base.VisitPropertyReference(operation);
		}

		/// <summary>Follows the body of the called method, then walks on into its target and arguments.</summary>
		public override void VisitInvocation(IInvocationOperation operation)
		{
			Enter(operation.TargetMethod);
			base.VisitInvocation(operation);
		}

		/// <summary>
		/// Follows the constructor and the start values of the created type's instance members, then walks on into the
		/// arguments.
		/// </summary>
		public override void VisitObjectCreation(IObjectCreationOperation operation)
		{
			if (operation.Constructor is { } constructor)
			{
				Enter(constructor);
				EnterInstance(constructor.ContainingType);
			}

			base.VisitObjectCreation(operation);
		}

		/// <summary>
		/// Adds the member to Read when it is static and belongs to the type being checked; ignores every other member.
		/// </summary>
		private void Note(ISymbol member)
		{
			if (member.IsStatic && SymbolEqualityComparer.Default.Equals(member.ContainingType.OriginalDefinition, type.OriginalDefinition))
			{
				_ = Read.Add(member.OriginalDefinition);
			}
		}

		// The start values an instance is built with run before its constructor.
		private void EnterInstance(INamedTypeSymbol built)
		{
			built = built.OriginalDefinition;
			if (built.DeclaringSyntaxReferences.IsEmpty || !_entered.Add(built))
			{
				return;
			}

			foreach (var member in built.GetMembers())
			{
				if (!member.IsStatic && member is IFieldSymbol or IPropertySymbol && StartValue(member, cancel) is { } value)
				{
					Run(value);
				}
			}
		}

		/// <summary>
		/// Follows the source of a called method, constructor, local function or property, once per member; does
		/// nothing for code outside this project.
		/// </summary>
		private void Enter(ISymbol called)
		{
			called = called.OriginalDefinition;
			if (called.DeclaringSyntaxReferences.IsEmpty || !_entered.Add(called))
			{
				return;
			}

			foreach (var reference in called.DeclaringSyntaxReferences)
			{
				switch (reference.GetSyntax(cancel))
				{
					case BaseMethodDeclarationSyntax method:
						Run((SyntaxNode?)method.Body ?? method.ExpressionBody);
						Run((method as ConstructorDeclarationSyntax)?.Initializer);
						break;
					case LocalFunctionStatementSyntax local:
						Run((SyntaxNode?)local.Body ?? local.ExpressionBody);
						break;
					case BasePropertyDeclarationSyntax property:
						Run((property as PropertyDeclarationSyntax)?.ExpressionBody ?? (property as IndexerDeclarationSyntax)?.ExpressionBody);
						foreach (var accessor in property.AccessorList?.Accessors ?? default)
						{
							Run((SyntaxNode?)accessor.Body ?? accessor.ExpressionBody);
						}

						break;
				}
			}
		}

		/// <summary>
		/// Walks the operations of a piece of code; does nothing for null or for code of another compilation.
		/// </summary>
		private void Run(SyntaxNode? body)
		{
			if (body != null && compilation.ContainsSyntaxTree(body.SyntaxTree))
			{
				Visit(compilation.GetSemanticModel(body.SyntaxTree).GetOperation(body, cancel));
			}
		}
	}
}
