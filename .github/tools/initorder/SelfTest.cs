#:project ../../../RotationSolver.SourceGenerators/RotationSolver.SourceGenerators.csproj
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
#:property PublishAot=false

// Self-test of RS010 (concept 24, "Prüfungen der Struktur und Messung im Kampf"): which start values of a static member
// must be refused, and which are fine whatever order the build lists the files in. cloud_build.sh runs it before the build.
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using RotationSolver.SourceGenerators;

var core = AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!.ToString()!.Split(Path.PathSeparator)
	.Where(static path => Path.GetFileName(path) is "System.Runtime.dll" or "System.Private.CoreLib.dll" or "System.Collections.dll")
	.Select(static path => MetadataReference.CreateFromFile(path));
var failed = 0;

async Task<string[]> Reported(params string[] files)
{
	var trees = files.Select(static (text, i) => CSharpSyntaxTree.ParseText("using System; using System.Collections.Generic;\n" + text, path: $"{i}.cs"));
	var compilation = CSharpCompilation.Create("t", trees, core, new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
	var broken = compilation.GetDiagnostics().Where(static d => d.Severity == DiagnosticSeverity.Error).ToArray();
	if (broken.Length > 0)
	{
		throw new InvalidOperationException($"the test's own source does not compile: {broken[0]}");
	}

	var found = await compilation.WithAnalyzers([new StaticStartOrderAnalyzer()]).GetAllDiagnosticsAsync();
	// AD0001 is the analyzer itself throwing: a rule that fails reports nothing else.
	return [.. found.Where(static d => d.Id is "RS010" or "AD0001").Select(static d => $"{d.Id} {d.GetMessage()}")];
}

async Task Refused(string what, params string[] files) => Expect(what, await Reported(files) is [var one] && one.StartsWith("RS010"));
async Task Passes(string what, params string[] files) => Expect(what, await Reported(files) is []);
void Expect(string what, bool holds)
{
	if (!holds)
	{
		failed++;
		Console.Error.WriteLine($"self-test FAILED: {what}");
	}
}

const string Seven = "partial class C { static int Seven = 7; }";
await Refused("a read across partial files", "partial class C { static int A = Seven + 1; }", Seven);
await Refused("the same with the files in the other order", Seven, "partial class C { static int A = Seven + 1; }");
await Refused("a read of a later line", "class C { static int A = Seven + 1; static int Seven = 7; }");
await Refused("a property's start value", "partial class C { static int A { get; } = Seven; }", Seven);
await Refused("a read of a property with a start value", "partial class C { static int A = B; }", "partial class C { static int B { get; } = 2; }");
await Refused("a read through a method", "partial class C { static int A = Twice(); static int Twice() => Seven * 2; }", Seven);
await Refused("a read through a method of another class", "partial class C { static int A = D.Twice(); internal static int Of() => Seven; }",
	Seven, "static class D { internal static int Twice() => C.Of() * 2; }");
await Refused("a read through a computed property", "partial class C { static int A = Twice; static int Twice => Seven * 2; }", Seven);
await Refused("a read through a constructor", "partial class C { static C A = new(); int _x; C() { _x = Seven; } }", Seven);
await Refused("a read through an instance's start value", "partial class C { static C A = new(); int _x = Seven; }", Seven);
await Refused("a read in a collection", "partial class C { static List<int> A = [1, Seven]; }", Seven);
await Refused("a read by the arguments of a lambda's neighbour", "partial class C { static (Func<int>, int) A = (() => Seven, Seven); }", Seven);

await Passes("a read of an earlier line", "class C { static int Seven = 7; static int A = Seven + 1; }");
await Passes("a constant of another file", "partial class C { static int A = Seven + 1; }", "partial class C { const int Seven = 7; }");
await Passes("a lambda reads when it is called", "partial class C { static Func<int> A = () => Seven; }", Seven);
await Passes("a method handed over reads when it is called", "partial class C { static Func<int> A = Get; static int Get() => Seven; }", Seven);
await Passes("the name alone", "partial class C { static string A = nameof(Seven); }", Seven);
await Passes("a member without a start value", "partial class C { static int A = B; }", "partial class C { static int B; }");
await Passes("another class's start value", "class C { static int A = D.B; }", "class D { internal static int B = 2; }");
await Passes("a start value of an instance", "partial class C { int _a = Seven; }", Seven);
await Passes("methods that call each other", "class C { static int A = F(1); static int F(int n) => n > 3 ? n : G(n); static int G(int n) => F(n + 1); }");

if (failed == 0)
{
	Console.WriteLine("self-test ok: start values that depend on the order of the files or read a later line are refused, directly and through calls; the rest passes");
}

return failed == 0 ? 0 : 1;
