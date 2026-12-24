using System.Diagnostics;
using SHADOW.Core;

namespace SHADOW.Desktop;

/// <summary>
/// Executes only the small, explicit set of desktop actions recognized by
/// CommandInterpreter. Unknown text is never passed to the operating system.
/// </summary>
public sealed class DesktopCommandExecutor
{
    private static readonly IReadOnlyDictionary<string, string> AllowedApplications =
        new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["calculator"] = "calc.exe",
            ["notepad"] = "notepad.exe",
            ["explorer"] = "explorer.exe"
        };

    private readonly CommandInterpreter _interpreter = new();

    public string Execute(string? spokenOrTypedText)
    {
        var intent = _interpreter.Interpret(spokenOrTypedText);

        return intent.Kind switch
        {
            CommandKind.TellTime => $"Abhi waqt {DateTime.Now.ToString("h:mm tt")} hai.",
            CommandKind.TellDate => $"Aaj {DateTime.Now.ToString("dddd, d MMMM yyyy")} hai.",
            CommandKind.OpenApplication => OpenApplication(intent.Target),
            CommandKind.OpenBrowser => OpenBrowser(),
            CommandKind.Cancel => "Theek hai. Koi naya action start nahi kiya gaya.",
            _ => "Maaf kijiye, yeh command abhi samajh nahi aayi. Aap dobara keh sakte hain."
        };
    }

    private static string OpenApplication(string? target)
    {
        if (!OperatingSystem.IsWindows())
            return "Desktop application launch is available on Windows only.";

        if (target is null || !AllowedApplications.TryGetValue(target, out var executable))
            return "Yeh application abhi approved launch list mein nahi hai.";

        try
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = executable,
                UseShellExecute = true
            });
            return $"{target} open kar raha hoon.";
        }
        catch (Exception exception) when (exception is InvalidOperationException or System.ComponentModel.Win32Exception)
        {
            return $"{target} open nahi ho saka. Windows ne launch request reject kar di.";
        }
    }

    private static string OpenBrowser()
    {
        if (!OperatingSystem.IsWindows())
            return "Browser launch is available on Windows only.";

        try
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = "https://www.google.com",
                UseShellExecute = true
            });
            return "Default browser open kar raha hoon.";
        }
        catch (Exception exception) when (exception is InvalidOperationException or System.ComponentModel.Win32Exception)
        {
            return "Default browser open nahi ho saka.";
        }
    }
}