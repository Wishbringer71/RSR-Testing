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

	/// <inheritdoc/>
	public override void Initialize(AnalysisContext context)
	{
		context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.Analyze | GeneratedCodeAnalysisFlags.ReportDiagnostics);
		context.EnableConcurrentExecution();
		context.RegisterOperationAction(Check, OperationKind.FieldInitializer, OperationKind.PropertyInitializer);
	}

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

		public override void VisitFieldReference(IFieldReferenceOperation operation)
		{
			if (!operation.Field.IsConst)
			{
				Note(operation.Field);
			}

			base.VisitFieldReference(operation);
		}

		public override void VisitPropertyReference(IPropertyReferenceOperation operation)
		{
			Note(operation.Property);
			Enter(operation.Property);
			base.VisitPropertyReference(operation);
		}

		public override void VisitInvocation(IInvocationOperation operation)
		{
			Enter(operation.TargetMethod);
			base.VisitInvocation(operation);
		}

		public override void VisitObjectCreation(IObjectCreationOperation operation)
		{
			if (operation.Constructor is { } constructor)
			{
				Enter(constructor);
				EnterInstance(constructor.ContainingType);
			}

			base.VisitObjectCreation(operation);
		}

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

		private void Run(SyntaxNode? body)
		{
			if (body != null && compilation.ContainsSyntaxTree(body.SyntaxTree))
			{
				Visit(compilation.GetSemanticModel(body.SyntaxTree).GetOperation(body, cancel));
			}
		}
	}
}
