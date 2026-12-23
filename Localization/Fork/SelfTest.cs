#:project ../../RotationSolver.SourceGenerators/RotationSolver.SourceGenerators.csproj
#:package Microsoft.CodeAnalysis.CSharp@5.13.0

// Self-test of the rule behind RS008 (concept 24, "Übersetzungen: jeder heutige Text in jeder Sprache"): what the fork's
// translations must report, and what they must leave alone. cloud_build.sh runs it before the build.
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

if (failed > 0)
{
	return 1;
}

Console.WriteLine("self-test ok: a missing, an outdated and a broken translation are reported; a complete language, a name that "
	+ "stays as it is and a text upstream translated are not");
return 0;
