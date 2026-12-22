using System.Globalization;
using System.Text;

namespace SHADOW.Core;

public enum CommandKind
{
    Unknown,
    TellTime,
    TellDate,
    OpenApplication,
    OpenBrowser,
    Cancel
}

public sealed record CommandIntent(
    CommandKind Kind,
    string OriginalText,
    string? Target = null);

/// <summary>
/// Deterministic, offline first-pass intent recognition for common English and
/// Roman Urdu desktop commands. This class does not execute operating-system actions.
/// </summary>
public sealed class CommandInterpreter
{
    private static readonly Dictionary<string, string> Applications = new(StringComparer.Ordinal)
    {
        ["calculator"] = "calculator",
        ["calc"] = "calculator",
        ["calculation"] = "calculator",
        ["notepad"] = "notepad",
        ["note pad"] = "notepad",
        ["file explorer"] = "explorer",
        ["explorer"] = "explorer",
        ["files"] = "explorer"
    };

    public CommandIntent Interpret(string? input)
    {
        var original = input ?? string.Empty;
        var text = Normalize(original);
        if (text.Length == 0)
            return new(CommandKind.Unknown, original);

        if (Matches(text, "stop", "cancel", "ruko", "bas karo", "band karo", "abort"))
            return new(CommandKind.Cancel, original);

        if (Matches(text, "time", "what time is it", "tell me the time", "waqt batao", "time batao", "kitne bajay", "kitna time hua"))
            return new(CommandKind.TellTime, original);

        if (Matches(text, "date", "today date", "today's date", "what is the date", "tareekh batao", "aaj ki tareekh", "aaj ki date"))
            return new(CommandKind.TellDate, original);

        if (Matches(text, "open browser", "browser kholo", "chrome kholo", "internet kholo", "open internet"))
            return new(CommandKind.OpenBrowser, original, "browser");

        foreach (var pair in Applications)
        {
            if (text == $"open {pair.Key}" ||
                text == $" kholo {pair.Key}".Trim() ||
                text == $"{pair.Key} kholo" ||
                text == $"open {pair.Key} please" ||
                text == $"please open {pair.Key}")
            {
                return new(CommandKind.OpenApplication, original, pair.Value);
            }
        }

        return new(CommandKind.Unknown, original);
    }

    private static bool Matches(string value, params string[] phrases) =>
        phrases.Any(phrase => value == phrase);

    private static string Normalize(string value)
    {
        var decomposed = value.Trim().ToLowerInvariant().Normalize(NormalizationForm.FormD);
        var builder = new StringBuilder(decomposed.Length);
        foreach (var character in decomposed)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(character) == UnicodeCategory.NonSpacingMark)
                continue;

            builder.Append(char.IsLetterOrDigit(character) ? character : ' ');
        }

        return string.Join(' ', builder.ToString()
            .Split(' ', StringSplitOptions.RemoveEmptyEntries));
    }
}
