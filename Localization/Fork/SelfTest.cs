#:project ../../RotationSolver.SourceGenerators/RotationSolver.SourceGenerators.csproj
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
#:property PublishAot=false

// Self-test of the rule behind RS008 (concept 24, "Übersetzungen: jeder heutige Text in jeder Sprache"): what the fork's
// translations must report, and what they must leave alone. cloud_build.sh runs it before the build.
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using RotationSolver.SourceGenerators;

var today = new Dictionary<string, string>(StringComparer.Ordinal)
{
	["A.Name"] = "Keep for {0}",
	["B.Name"] = "Keep for {0}",
	["C.Name"] = "First\nsecond",
	["D.Name"] = "Bahamut",
};
Dictionary<string, string> Own() => new(StringComparer.Ordinal)
{
	["Keep for {0}"] = "Für {0} aufheben",
	["First\nsecond"] = "Erstens\nzweitens",
	["Bahamut"] = "Bahamut",
};

var failed = 0;
void Expect(string what, bool holds)
{
	if (!holds)
	{
		failed++;
		Console.Error.WriteLine($"self-test FAILED: {what}");
	}
}

string? Report(Action<Dictionary<string, string>> change, Dictionary<string, string>? table = null)
{
	var own = Own();
	change(own);
	return LocalizationGenerator.AddOwn(table ?? new(StringComparer.Ordinal), own, today);
}

var complete = new Dictionary<string, string>(StringComparer.Ordinal) { ["A.Name"] = "upstream's", ["D.Name"] = "upstream's" };
Expect("a complete language reports nothing", Report(static _ => { }, complete) == null);
Expect("the fork's text goes before upstream's", complete["A.Name"] == "Für {0} aufheben");
Expect("one entry serves every place with the same text", complete["B.Name"] == "Für {0} aufheben");
Expect("an entry equal to its text keeps the English one", !complete.ContainsKey("D.Name"));
Expect("a text upstream translated needs no entry",
	Report(static own => own.Remove("Bahamut"), new(StringComparer.Ordinal) { ["D.Name"] = "upstream's" }) == null);
Expect("a text without a translation", Report(static own => own.Remove("Bahamut"))?.Contains("1 text(s) without") == true);
Expect("an entry for a text that is gone", Report(static own => own["Old text"] = "Alter Text")?.Contains("1 entry(ies) for no text") == true);
Expect("a lost placeholder", Report(static own => own["Keep for {0}"] = "Aufheben")?.Contains("1 translation(s) with other") == true);
Expect("a changed placeholder", Report(static own => own["Keep for {0}"] = "Für {1} aufheben")?.Contains("1 translation(s) with other") == true);
Expect("a lost line break", Report(static own => own["First\nsecond"] = "Erstens, zweitens")?.Contains("1 translation(s) with other") == true);

// What a window writes itself is collected as a text of the interface; what cannot be collected must be reported, not passed over.
var window = CSharpSyntaxTree.ParseText("""
	static class Loc { public static string Text(string text, params object[] values) => text; }
	class Window
	{
		const string Fixed = "A constant";
		void Draw(string name)
		{
			Loc.Text("One line");
			Loc.Text("In two " + "parts: {0}", name);
			Loc.Text(Fixed);
			Loc.Text(name);
			Loc.Text($"With {name}");
			Other.Text("Not ours");
		}
	}
	static class Other { public static string Text(string text) => text; }
	""");
var windowModel = CSharpCompilation.Create("Window", [window], [.. ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!)
	.Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries).Select(path => MetadataReference.CreateFromFile(path))])
	.GetSemanticModel(window);
var collected = window.GetRoot().DescendantNodes().Where(LocalizationKeys.IsWindowText)
	.Select(node => LocalizationKeys.WindowText(node, windowModel)).ToList();
Expect("the constants a window writes, joined parts and named ones too", collected.Take(3)
	.SequenceEqual(["One line", "In two parts: {0}", "A constant"]));
Expect("an argument that is no constant is reported", collected.Count == 5 && collected[3] == null && collected[4] == null);

// A reason keeps its sentence as written in the code; the generator and the running plugin must make the same key of it.
var handler = CSharpSyntaxTree.ParseText(File.ReadAllText(Path.Combine(Folder(), "../../RotationSolver/Engine/Localization/PhraseHandler.cs")));
var reasons = CSharpSyntaxTree.ParseText("""
	using System.Collections.Generic;
	using RotationSolver.Engine.Localization;
	static class Loc
	{
		public static readonly List<string> Keys = [];
		public static string Say(string text) { Keys.Add(text); return text; }
		public static string Say(PhraseHandler text) { Keys.Add(text.Key); return text.Key; }
	}
	static class Reasons
	{
		public static List<string> Keys(string name, double share, int count)
		{
			Loc.Say("No value");
			Loc.Say("No value, " + "two parts");
			Loc.Say($"{name} heals {share:P0}");
			Loc.Say($"{share:+0%;-0%;+0%} of {count,4} for {(count > 1 ? name : "you")}, "
				+ $"then {share * 2:0.00}");
			Loc.Say($"braces {{kept}} \"{name}\"");
			Loc.Say($"{name}: {count}");
			return Loc.Keys;
		}
	}
	""");
var reasonsBuild = CSharpCompilation.Create("Reasons",
	[CSharpSyntaxTree.ParseText("global using System; global using System.Collections.Generic;"), handler, reasons],
	[.. ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!)
		.Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries).Select(path => MetadataReference.CreateFromFile(path))],
	new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
using var built = new MemoryStream();
var emitted = reasonsBuild.Emit(built);
Expect("the reasons build: " + string.Join("; ", emitted.Diagnostics.Where(static d => d.Severity == DiagnosticSeverity.Error)), emitted.Success);
if (emitted.Success)
{
	var running = (List<string>)System.Reflection.Assembly.Load(built.ToArray()).GetType("Reasons")!.GetMethod("Keys")!.Invoke(null, ["Mia", 0.5, 2])!;
	var reasonsModel = reasonsBuild.GetSemanticModel(reasons);
	var derived = reasons.GetRoot().DescendantNodes().Where(LocalizationKeys.IsWindowText)
		.Select(node => LocalizationKeys.WindowText(node, reasonsModel)).ToList();
	Expect($"the same key while building and while running: {string.Join(" | ", derived)} / {string.Join(" | ", running)}",
		running.Count == 6 && derived.SequenceEqual(running));
	Expect("a value stands as a placeholder with its format", running[3] == "{0:+0%;-0%;+0%} of {1,4} for {2}, then {3:0.00}");
	Expect("a sentence without words needs no translation", LocalizationKeys.HasWords(running[2]) && !LocalizationKeys.HasWords(running[5]));
}

var mixed = CSharpSyntaxTree.ParseText("""
	static class Loc { public static string Say(string text) => text; }
	class Mixed { void Say(string name) { Loc.Say(name); Loc.Say(name + $" fell"); } }
	""");
var mixedModel = CSharpCompilation.Create("Mixed", [mixed]).GetSemanticModel(mixed);
Expect("a reason that is no sentence is reported", mixed.GetRoot().DescendantNodes().Where(LocalizationKeys.IsWindowText)
	.All(node => LocalizationKeys.WindowText(node, mixedModel) == null));

static string Folder([System.Runtime.CompilerServices.CallerFilePath] string file = "") => Path.GetDirectoryName(file)!;

if (failed > 0)
{
	return 1;
}

Console.WriteLine("self-test ok: a missing, an outdated and a broken translation are reported; a complete language, a name that "
	+ "stays as it is and a text upstream translated are not; a window's own texts are collected, one that is no constant is reported; "
	+ "a reason has the same key while building and while running");
return 0;
