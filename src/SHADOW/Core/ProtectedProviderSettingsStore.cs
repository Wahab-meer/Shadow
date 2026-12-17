using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace SHADOW.Core;

/// <summary>
/// Stores provider settings under the current Windows user profile using DPAPI.
/// The API key is never written to disk in plaintext.
/// </summary>
public sealed class ProtectedProviderSettingsStore
{
    private static readonly byte[] Entropy = Encoding.UTF8.GetBytes("SHADOW.ProviderSettings.v1");
    private readonly string _filePath;

    public ProtectedProviderSettingsStore(string? filePath = null)
    {
        _filePath = filePath ?? Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "SHADOW",
            "provider-settings.dat");
    }

    public bool Exists => File.Exists(_filePath);

    public void Save(ChatProviderOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);
        options.Validate();

        var payload = JsonSerializer.SerializeToUtf8Bytes(new StoredSettings(
            options.BaseUri.AbsoluteUri,
            options.Model,
            options.ApiKey));

        byte[] protectedBytes;
        try
        {
            protectedBytes = ProtectedData.Protect(
                payload, Entropy, DataProtectionScope.CurrentUser);
        }
        finally
        {
            CryptographicOperations.ZeroMemory(payload);
        }

        var directory = Path.GetDirectoryName(_filePath)
            ?? throw new InvalidOperationException("Settings path must include a directory.");
        Directory.CreateDirectory(directory);

        var temporaryPath = _filePath + ".tmp";
        try
        {
            File.WriteAllBytes(temporaryPath, protectedBytes);
            File.Move(temporaryPath, _filePath, overwrite: true);
        }
        finally
        {
            CryptographicOperations.ZeroMemory(protectedBytes);
            if (File.Exists(temporaryPath))
                File.Delete(temporaryPath);
        }
    }

    public ChatProviderOptions? Load()
    {
        if (!File.Exists(_filePath))
            return null;

        var protectedBytes = File.ReadAllBytes(_filePath);
        byte[]? payload = null;
        try
        {
            payload = ProtectedData.Unprotect(
                protectedBytes, Entropy, DataProtectionScope.CurrentUser);
            var stored = JsonSerializer.Deserialize<StoredSettings>(payload)
                ?? throw new InvalidDataException("Saved provider settings are empty.");

            var options = new ChatProviderOptions
            {
                BaseUri = new System.Uri(stored.BaseUri, System.UriKind.Absolute),
                Model = stored.Model,
                ApiKey = stored.ApiKey
            };
            options.Validate();
            return options;
        }
        finally
        {
            CryptographicOperations.ZeroMemory(protectedBytes);
            if (payload is not null)
                CryptographicOperations.ZeroMemory(payload);
        }
    }

    public void Delete()
    {
        if (File.Exists(_filePath))
            File.Delete(_filePath);
    }

    private sealed record StoredSettings(string BaseUri, string Model, string ApiKey);
}
