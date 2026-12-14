using System.IO;
using System.Security.Cryptography;
using System.Text.Json;
using SHADOW.Core;

namespace SHADOW;

public sealed class ConversationHistoryStore
{
    private const int MaximumMessages = 200;
    private readonly string _historyPath;

    public ConversationHistoryStore(string? historyPath = null)
    {
        _historyPath = historyPath ?? Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "SHADOW",
            "conversation-history.dat");
    }

    public IReadOnlyList<ChatMessage> Load()
    {
        if (!File.Exists(_historyPath))
            return [];

        try
        {
            var encryptedBytes = File.ReadAllBytes(_historyPath);
            var clearBytes = ProtectedData.Unprotect(
                encryptedBytes,
                optionalEntropy: null,
                scope: DataProtectionScope.CurrentUser);
            var messages = JsonSerializer.Deserialize<List<ChatMessage>>(clearBytes) ?? [];

            return messages
                .Where(IsPersistable)
                .TakeLast(MaximumMessages)
                .ToArray();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or
                                   CryptographicException or JsonException)
        {
            return [];
        }
    }

    public void Save(IEnumerable<ChatMessage> messages)
    {
        ArgumentNullException.ThrowIfNull(messages);

        var safeMessages = messages
            .Where(IsPersistable)
            .TakeLast(MaximumMessages)
            .ToArray();

        var directory = Path.GetDirectoryName(_historyPath)
            ?? throw new InvalidOperationException("Unable to resolve the conversation history directory.");
        Directory.CreateDirectory(directory);

        var clearBytes = JsonSerializer.SerializeToUtf8Bytes(safeMessages);
        var encryptedBytes = ProtectedData.Protect(
            clearBytes,
            optionalEntropy: null,
            scope: DataProtectionScope.CurrentUser);

        var temporaryPath = _historyPath + ".tmp";
        File.WriteAllBytes(temporaryPath, encryptedBytes);
        File.Move(temporaryPath, _historyPath, overwrite: true);
    }

    public void Clear()
    {
        if (File.Exists(_historyPath))
            File.Delete(_historyPath);

        var temporaryPath = _historyPath + ".tmp";
        if (File.Exists(temporaryPath))
            File.Delete(temporaryPath);
    }

    private static bool IsPersistable(ChatMessage message) =>
        message is not null &&
        (string.Equals(message.Role, "user", StringComparison.OrdinalIgnoreCase) ||
         string.Equals(message.Role, "assistant", StringComparison.OrdinalIgnoreCase)) &&
        !string.IsNullOrWhiteSpace(message.Content);
}
