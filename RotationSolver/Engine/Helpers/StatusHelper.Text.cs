using System.Collections.Concurrent;
using ECommons.DalamudServices;
using Lumina.Excel.Exceptions;
using StatusRow = Lumina.Excel.Sheets.Status;

namespace RotationSolver.Engine.Helpers;

public static partial class StatusHelper
{
	private static bool _noEnglishSheet;

	/// <summary>
	/// What <paramref name="judge"/> makes of the status's row in the English status sheet, kept per status in
	/// <paramref name="known"/>; the one reader for every question about a status's English words (concept 24). A status
	/// without a row answers with the default and is kept; a read that failed answers with the default and is tried again next
	/// time. A client without English sheets answers every question with the default and is asked once.
	/// </summary>
	private static TAnswer RowAnswer<TArgument, TAnswer>(ConcurrentDictionary<uint, TAnswer> known, uint statusId,
		TArgument argument, Func<StatusRow, TArgument, TAnswer> judge) where TAnswer : struct
	{
		if (known.TryGetValue(statusId, out var answer))
		{
			return answer;
		}

		if (_noEnglishSheet)
		{
			return default;
		}

		try
		{
			var sheet = Svc.Data.GetExcelSheet<StatusRow>(Dalamud.Game.ClientLanguage.English);
			return sheet == null ? default : known[statusId] = sheet.TryGetRow(statusId, out var row) ? judge(row, argument) : default;
		}
		catch (UnsupportedLanguageException)
		{
			_noEnglishSheet = true;
			return default;
		}
		catch (Exception)
		{
			return default;
		}
	}

	/// <summary>
	/// Whether the status bears exactly this name in the English status sheet, whatever language the client shows.
	/// </summary>
	internal static bool NamedInEnglish(ConcurrentDictionary<uint, bool> known, uint statusId, string name)
		=> RowAnswer(known, statusId, name, static (row, name) => row.Name.ToString() == name);

	/// <summary>
	/// What <paramref name="judge"/> makes of the status's own English effect text and the argument, kept per status in
	/// <paramref name="known"/>; the default when the sheet cannot be read.
	/// </summary>
	private static TAnswer TextAnswer<TArgument, TAnswer>(ConcurrentDictionary<uint, TAnswer> known, uint statusId,
		TArgument argument, Func<string, TArgument, TAnswer> judge) where TAnswer : struct
		=> RowAnswer(known, statusId, (argument, judge), static (row, asked) => asked.judge(row.Description.ToString(), asked.argument));

	/// <summary>
	/// What <paramref name="judge"/> makes of the status's English effect text when it needs nothing besides the text.
	/// </summary>
	internal static TAnswer TextAnswer<TAnswer>(ConcurrentDictionary<uint, TAnswer> known, uint statusId,
		Func<string, TAnswer> judge) where TAnswer : struct
		=> TextAnswer(known, statusId, judge, static (text, judge) => judge(text));

	/// <summary>
	/// Whether the status's English effect text contains any of the phrases, in any case.
	/// </summary>
	private static bool TextSaysAny(ConcurrentDictionary<uint, bool> known, StatusID statusId, string[] phrases)
		=> TextAnswer(known, (uint)statusId, phrases, static (text, phrases) =>
		{
			foreach (var phrase in phrases)
			{
				if (text.Contains(phrase, StringComparison.OrdinalIgnoreCase))
				{
					return true;
				}
			}

			return false;
		});
}
