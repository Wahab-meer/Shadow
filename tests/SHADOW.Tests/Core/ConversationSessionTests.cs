using Microsoft.VisualStudio.TestTools.UnitTesting;
using SHADOW.Core;

namespace SHADOW.Tests.Core;

[TestClass]
public sealed class ConversationSessionTests
{
    [TestMethod]
    public async Task SendAsync_StreamsReplyAndRetainsCompletedTurn()
    {
        var session = new ConversationSession(new StubProvider("Hello ", "SHADOW"));
        var deltas = new List<string>();

        await foreach (var delta in session.SendAsync("Hi"))
            deltas.Add(delta);

        CollectionAssert.AreEqual(new[] { "Hello ", "SHADOW" }, deltas);
        var history = session.GetHistory();
        Assert.AreEqual(2, history.Count);
        Assert.AreEqual("user", history[0].Role);
        Assert.AreEqual("Hi", history[0].Content);
        Assert.AreEqual("assistant", history[1].Role);
        Assert.AreEqual("Hello SHADOW", history[1].Content);
    }

    [TestMethod]
    public async Task SendAsync_RejectsBlankUserMessage()
    {
        var session = new ConversationSession(new StubProvider("unused"));
        await Assert.ThrowsExceptionAsync<ArgumentException>(async () =>
        {
            await foreach (var _ in session.SendAsync("  ")) { }
        });
        Assert.AreEqual(0, session.GetHistory().Count);
    }

    [TestMethod]
    public async Task SendAsync_PreservesUserTurnWhenProviderFails()
    {
        var session = new ConversationSession(new FailingProvider());

        await Assert.ThrowsExceptionAsync<HttpRequestException>(async () =>
        {
            await foreach (var _ in session.SendAsync("Please help")) { }
        });

        var history = session.GetHistory();
        Assert.AreEqual(1, history.Count);
        Assert.AreEqual("user", history[0].Role);
    }

    private sealed class StubProvider(params string[] deltas) : IChatProvider
    {
        public async IAsyncEnumerable<string> StreamReplyAsync(
            IReadOnlyList<ChatMessage> conversation,
            [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            foreach (var delta in deltas)
            {
                cancellationToken.ThrowIfCancellationRequested();
                yield return delta;
                await Task.Yield();
            }
        }
    }

    private sealed class FailingProvider : IChatProvider
    {
        public async IAsyncEnumerable<string> StreamReplyAsync(
            IReadOnlyList<ChatMessage> conversation,
            [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            await Task.Yield();
            throw new HttpRequestException("Simulated provider failure.");
#pragma warning disable CS0162
            yield break;
#pragma warning restore CS0162
        }
    }
}
