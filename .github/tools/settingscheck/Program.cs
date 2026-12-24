// settingscheck <plugin folder> <Dalamud folder> <work folder> [settings file]
//
// Four questions to the settings store the plugin was built with (concept 24, "Schreiben von Dateien: verweigert ist kein
// Fehler"):
//   1. Does its schema build - every setting in one node that exists, no key twice, no retired key used again?
//   2. Does every default survive the store's own validation? One outside its range would be pulled in at the first load.
//   3. Does a file of the format before nodes keep every value - each setting set off its default, per job where it is kept
//      per job, of the current version and of an older one - and does the new file read back as it was written?
//   4. Does a text without settings count as none, so that restoring it changes nothing?
// Self-test: a file with one value taken out must be reported with exactly that setting.
using System.Collections;
using System.Reflection;
using System.Runtime.Loader;

const BindingFlags All = BindingFlags.Static | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
if (args is not [var pluginFolder, var dalamudFolder, var work, .. var given])
{
	Console.WriteLine("usage: settingscheck <plugin folder> <Dalamud folder> <work folder> [settings file]");
	return 1;
}

string[] folders = [pluginFolder, dalamudFolder];
AssemblyLoadContext.Default.Resolving += (context, name) =>
{
	foreach (var folder in folders)
	{
		var file = Path.Combine(folder, name.Name + ".dll");
		if (File.Exists(file))
		{
			return context.LoadFromAssemblyPath(Path.GetFullPath(file));
		}
	}
	return null;
};

var plugin = AssemblyLoadContext.Default.LoadFromAssemblyPath(Path.GetFullPath(Path.Combine(pluginFolder, "RotationSolver.dll")));
Type Own(string name) => plugin.GetType("RotationSolver.Configuration." + name, true);

// The store logs through ECommons, which needs a log of Dalamud's.
var log = AssemblyLoadContext.Default.LoadFromAssemblyName(new AssemblyName("ECommons")).GetType("ECommons.DalamudServices.Svc", true).GetProperty("Log", All);
log.SetValue(null, typeof(DispatchProxy).GetMethods().First(m => m.Name == "Create" && m.GetGenericArguments() is [_, _])
	.MakeGenericMethod(log.PropertyType, typeof(QuietLog)).Invoke(null, null));

var json = AssemblyLoadContext.Default.LoadFromAssemblyName(new AssemblyName("Newtonsoft.Json")).GetType("Newtonsoft.Json.JsonConvert", true);
var configs = Own("Configs");
var schema = Own("ConfigSchema");
var values = Own("ConfigValues");
var storeType = Own("ConfigStore");
schema.GetMethod("Build", All).Invoke(null, null);
var settings = ((IEnumerable)schema.GetProperty("Settings", All).GetValue(null)).Cast<object>().ToList();

object Call(object setting, string method, params object[] arguments) => setting.GetType().GetMethod(method, All).Invoke(setting, arguments);
object Read(object setting, string property) => setting.GetType().GetProperty(property, All).GetValue(setting);
string Text(object value) => (string)values.GetMethod("ToJson", All).Invoke(null, [value]);
object Parse(string text) => json.GetMethod("DeserializeObject", [typeof(string), typeof(Type)]).Invoke(null, [text, configs]);
object Load(string file) => storeType.GetMethod("LoadFrom", All).Invoke(null, [file, new[] { file }, null]);
object Validate(object setting, object value) => values.GetMethod("Validate", All).Invoke(null, [setting, value, null]);
string Written(object store)
{
	_ = storeType.GetMethod("DetectChanges", All).Invoke(store, [true, false]);
	return (string)storeType.GetMethod("Serialize", All).Invoke(store, null);
}

// Every stored value of a configuration: its path, with the job where it is kept per job.
Dictionary<string, string> Values(object config)
{
	var found = new Dictionary<string, string>();
	foreach (var setting in settings)
	{
		var path = (string)Read(setting, "Path");
		if ((string)Read(setting, "Key") == "SpacingDefaultUpdated")
		{
			// The store's own mark that it moved the old default spacing; every load sets it.
			continue;
		}

		if (!(bool)Read(setting, "Scoped"))
		{
			found[path] = Text(Call(setting, "Get", config));
			continue;
		}

		foreach (var job in (IEnumerable)Call(setting, "ScopeKeys", config))
		{
			object[] arguments = [config, job, null];
			if ((bool)Call(setting, "TryGetScope", arguments) && Text(arguments[^1]) is var text && text != (string)Read(setting, "DefaultJson"))
			{
				found[$"{path}[{job}]"] = text;
			}
		}
	}
	return found;
}

List<string> Differences(string file)
{
	var before = Values(Parse(File.ReadAllText(file)));
	var store = Load(file);
	var after = Values(storeType.GetProperty("Config", All).GetValue(store));
	List<string> found = [];
	foreach (var key in before.Keys.Union(after.Keys))
	{
		var old = before.GetValueOrDefault(key, "default");
		var now = after.GetValueOrDefault(key, "default");
		if (old != now)
		{
			found.Add($"{key}: {old[..Math.Min(80, old.Length)]} -> {now[..Math.Min(80, now.Length)]}");
		}
	}

	var copy = file + ".new.json";
	File.WriteAllText(copy, Written(store));
	if (Written(Load(copy)) != File.ReadAllText(copy))
	{
		found.Add("the new file does not read back as it was written");
	}
	return found;
}

// A value of the setting's type that is not its default and lies in its range; none for a type not varied here.
object Other(object setting, object value)
{
	var range = Read(setting, "Range");
	var low = range == null ? 0f : (float)Read(range, "MinValue");
	var high = range == null ? 1f : (float)Read(range, "MaxValue");
	object other = value switch
	{
		bool flag => !flag,
		int number => number == (int)high ? (int)low : (int)high,
		float number => number == high ? low : high,
		string text => text + "x",
		Enum entry => Enum.GetValues(entry.GetType()).Cast<object>().FirstOrDefault(e => !e.Equals(entry)),
		System.Numerics.Vector2 pair => pair.Y == high ? new System.Numerics.Vector2(low, low) : new System.Numerics.Vector2(low, high),
		_ => null,
	};
	return other == null ? null : Validate(setting, other);
}

var failed = 0;
void Fail(string line)
{
	Console.WriteLine(line);
	failed++;
}

var varied = Activator.CreateInstance(configs, true);
var count = 0;
foreach (var setting in settings)
{
	var kind = Read(setting, "Kind").ToString();
	if (kind == "JobChoice")
	{
		continue;
	}

	var standard = Call(setting, "CreateDefault");
	if (Text(Validate(setting, standard)) != (string)Read(setting, "DefaultJson"))
	{
		Fail($"{Read(setting, "Path")}: the default {Read(setting, "DefaultJson")} becomes {Text(Validate(setting, standard))} on load");
	}

	// The spacing at its old default is moved to the new one by the import.
	if (Other(setting, standard) is not { } other || Read(setting, "Key") is "SpacingDefaultUpdated" or "UiPaddingScale")
	{
		continue;
	}

	count++;
	if (kind == "Job")
	{
		var job = setting.GetType().GetMethod("SetScope", All).GetParameters()[1].ParameterType;
		_ = Call(setting, "SetScope", varied, Enum.Parse(job, "PLD"), other);
	}
	else
	{
		_ = Call(setting, "Set", varied, other);
	}
}

var whole = (string)json.GetMethod("SerializeObject", [typeof(object)]).Invoke(null, [varied]);
var current = (int)configs.GetField("CurrentVersion", All).GetValue(null);
foreach (var version in new[] { current, current - 1 })
{
	var file = Path.Combine(work, $"version{version}.json");
	File.WriteAllText(file, whole.Replace($"\"Version\":{current}", $"\"Version\":{version}"));
	foreach (var line in Differences(file))
	{
		Fail($"file of version {version}: {line}");
	}
}

// Self-test: the comparison must see a value the import did not carry over.
{
	const string Taken = "InterruptDelay";
	var file = Path.Combine(work, "selftest.json");
	File.WriteAllText(file, whole);
	var before = Values(Parse(whole));
	var lost = Parse(whole);
	var taken = settings.Single(s => (string)Read(s, "Key") == Taken);
	_ = Call(taken, "Set", lost, Call(taken, "CreateDefault"));
	var seen = Values(lost).Where(v => before[v.Key] != v.Value).Select(v => v.Key).ToList();
	if (seen.Count != 1 || !seen[0].EndsWith(Taken))
	{
		Fail($"self-test failed: a lost {Taken} was reported as [{string.Join(", ", seen)}]");
	}
}

{
	var standard = Written(Load(Path.Combine(work, "selftest.json")));
	foreach (var (text, holds, what) in new[]
	{
		(whole, true, "the format before nodes"), (standard, true, "the present format"), (null, false, "no text"), ("{}", false, "an empty object"),
		(whole[..^1], false, "a file cut short"), ("{\"Version\":\"x\"}", false, "a version that is no number"),
	})
	{
		if ((bool)configs.GetMethod("IsSettingsFile", All).Invoke(null, [text]) != holds)
		{
			Fail($"{what} counts as {(holds ? "no settings" : "settings")}, a restore would act on that");
		}
	}
}

foreach (var settingsFile in given)
{
	var file = Path.Combine(work, "given.json");
	File.Copy(settingsFile, file, true);
	var found = Differences(file);
	found.ForEach(Fail);
	Console.WriteLine($"{Path.GetFileName(settingsFile)}: {Values(Parse(File.ReadAllText(file))).Count} values, {found.Count} changed");
}

Console.WriteLine($"{settings.Count} settings in {((ICollection)schema.GetProperty("Nodes", All).GetValue(null)).Count} nodes; {count} set off their default and "
	+ $"carried over from a file of version {current} and {current - 1}; {failed} finding(s)");
return failed == 0 ? 0 : 1;

public class QuietLog : DispatchProxy
{
	protected override object Invoke(MethodInfo method, object[] arguments)
		=> method.ReturnType.IsValueType && method.ReturnType != typeof(void) ? Activator.CreateInstance(method.ReturnType) : null;
}
