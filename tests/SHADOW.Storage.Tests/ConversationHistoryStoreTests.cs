using System.Text;
using SHADOW;
using SHADOW.Core;
using Xunit;

namespace SHADOW.Storage.Tests;

public sealed class ConversationHistoryStoreTests
{
    [Fact]
    public void SavesEncryptedHistoryAndRestoresAllowedMessages()
    {
        var path = CreateTemporaryPath();
        try
        {
            var store = new ConversationHistoryStore(path);
            ChatMessage[] messages =
            [
                new("user", "private conversation text"),
                new("system", "do not persist system messages"),
                new("assistant", "Assalam-o-alaikum")
            ];

            store.Save(messages);

            var encryptedFile = File.ReadAllBytes(path);
            Assert.DoesNotContain("private conversation text", Encoding.UTF8.GetString(encryptedFile));
            Assert.Equal(
                new[] { messages[0], messages[2] },
                store.Load());
        }
        finally
        {
            DeleteTemporaryFiles(path);
        }
    }

    [Fact]
    public void KeepsOnlyTheMostRecentTwoHundredMessages()
    {
        var path = CreateTemporaryPath();
        try
        {
            var store = new ConversationHistoryStore(path);
            var messages = Enumerable.Range(0, 205)
                .Select(index => new ChatMessage("user", $"message-{index}"))
                .ToArray();

            store.Save(messages);

            var restored = store.Load();
            Assert.Equal(200, restored.Count);
            Assert.Equal("message-5", restored[0].Content);
            Assert.Equal("message-204", restored[^1].Content);
        }
        finally
        {
            DeleteTemporaryFiles(path);
        }
    }

    [Fact]
    public void ClearRemovesEncryptedHistory()
    {
        var path = CreateTemporaryPath();
        try
        {
            var store = new ConversationHistoryStore(path);
            store.Save([new ChatMessage("user", "hello")]);

            store.Clear();

            Assert.False(File.Exists(path));
            Assert.Empty(store.Load());
        }
        finally
        {
            DeleteTemporaryFiles(path);
        }
    }

    [Fact]
    public void MissingHistoryReturnsAnEmptyCollection()
    {
        var path = CreateTemporaryPath();
        try
        {
            Assert.Empty(new ConversationHistoryStore(path).Load());
        }
        finally
        {
            DeleteTemporaryFiles(path);
        }
    }

    private static string CreateTemporaryPath() =>
        Path.Combine(Path.GetTempPath(), $"shadow-history-{Guid.NewGuid():N}.dat");

    private static void DeleteTemporaryFiles(string path)
    {
        if (File.Exists(path))
            File.Delete(path);
        if (File.Exists(path + ".tmp"))
            File.Delete(path + ".tmp");
    }
}
