using System.Runtime.CompilerServices;
using SHADOW.Core;
using Xunit;

namespace SHADOW.Core.Tests;

public sealed class AgentOrchestratorTests
{
    [Fact]
    public void ResolvesThePreferredRegisteredAgent()
    {
        var registry = new AgentRegistry();
        var chat = new TestAgent("chat", canHandle: true);
        var coder = new TestAgent("coder", canHandle: true);
        registry.Register(chat);
        registry.Register(coder);

        var selected = registry.Resolve(new AgentRequest("hello", [], "coder"));

        Assert.Same(coder, selected);
    }

    [Fact]
    public void RejectsDuplicateAgentIdentifiers()
    {
        var registry = new AgentRegistry();
        registry.Register(new TestAgent("chat", canHandle: true));

        Assert.Throws<InvalidOperationException>(() =>
            registry.Register(new TestAgent("CHAT", canHandle: true)));
    }

    [Fact]
    public void RejectsRequestsWithoutAnEligibleAgent()
    {
        var registry = new AgentRegistry();
        registry.Register(new TestAgent("coder", canHandle: false));

        Assert.Throws<InvalidOperationException>(() =>
            registry.Resolve(new AgentRequest("hello", [])));
    }

    [Fact]
    public async Task OrchestratorStreamsFromTheResolvedAgent()
    {
        var registry = new AgentRegistry();
        registry.Register(new TestAgent("conversation", canHandle: true, ["Assalam", "-o-alaikum"]));
        var orchestrator = new AgentOrchestrator(registry);
        var received = new List<string>();

        await foreach (var token in orchestrator.StreamAsync(
            new AgentRequest("Salam", [], "conversation")))
            received.Add(token);

        Assert.Equal(new[] { "Assalam", "-o-alaikum" }, received);
    }

    private sealed class TestAgent(
        string id,
        bool canHandle,
        string[]? chunks = null) : IAgent
    {
        public AgentDescriptor Descriptor { get; } = new(id, id, "Test agent");

        public bool CanHandle(AgentRequest request) => canHandle;

        public async IAsyncEnumerable<string> ExecuteAsync(
            AgentRequest request,
            [EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            foreach (var chunk in chunks ?? ["test"])
            {
                cancellationToken.ThrowIfCancellationRequested();
                yield return chunk;
                await Task.Yield();
            }
        }
    }
}
