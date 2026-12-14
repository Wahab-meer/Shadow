using System.IO;
using System.Security.Cryptography;
using System.Text.Json;
using SHADOW.Core;

namespace SHADOW;

public sealed class ProviderSettingsStore
{
    private readonly string _settingsPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "SHADOW",
        "provider-settings.dat");

    public ChatProviderOptions? Load()
    {
        if (!File.Exists(_settingsPath))
            return null;

        try
        {
            var protectedBytes = File.ReadAllBytes(_settingsPath);
            var clearBytes = ProtectedData.Unprotect(
                protectedBytes,
                optionalEntropy: null,
                scope: DataProtectionScope.CurrentUser);

            return JsonSerializer.Deserialize<ChatProviderOptions>(clearBytes);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or
                                   CryptographicException or JsonException)
        {
            return null;
        }
    }

    public void Save(ChatProviderOptions settings)
    {
        ArgumentNullException.ThrowIfNull(settings);
        _ = settings.GetChatCompletionsUri();

        var directory = Path.GetDirectoryName(_settingsPath)
            ?? throw new InvalidOperationException("Unable to resolve the settings directory.");
        Directory.CreateDirectory(directory);

        var clearBytes = JsonSerializer.SerializeToUtf8Bytes(settings);
        var protectedBytes = ProtectedData.Protect(
            clearBytes,
            optionalEntropy: null,
            scope: DataProtectionScope.CurrentUser);

        var temporaryPath = _settingsPath + ".tmp";
        File.WriteAllBytes(temporaryPath, protectedBytes);
        File.Move(temporaryPath, _settingsPath, overwrite: true);
    }
}
