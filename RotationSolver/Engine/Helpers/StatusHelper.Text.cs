using System.Collections.Concurrent;
using ECommons.DalamudServices;
using Lumina.Excel.Exceptions;
using StatusRow = Lumina.Excel.Sheets.Status;

namespace RotationSolver.Engine.Helpers;

public static partial class StatusHelper
{
	private static bool _noEnglishSheet;

	/// <summary>
	/// What <paramref name="judge"/> makes of the status's own effect text in the English status sheet, kept per status in
	/// <paramref name="known"/>; the one reader for every question of this kind (concept 24). A status without a row answers
	/// with the default and is kept; a read that failed answers with the default and is tried again next time. A client
	/// without English sheets answers every question with the default and is asked once.
	/// </summary>
	internal static TAnswer TextAnswer<TArgument, TAnswer>(ConcurrentDictionary<uint, TAnswer> known, uint statusId,
		TArgument argument, Func<string, TArgument, TAnswer> judge) where TAnswer : struct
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
			return sheet == null ? default
				: known[statusId] = sheet.TryGetRow(statusId, out var row) ? judge(row.Description.ToString(), argument) : default;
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
