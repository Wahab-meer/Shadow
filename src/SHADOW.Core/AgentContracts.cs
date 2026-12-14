namespace SHADOW.Core;

public sealed record AgentDescriptor(string Id, string Name, string Description);

public sealed record AgentRequest(
    string Input,
    IReadOnlyList<ChatMessage> History,
    string? PreferredAgentId = null);

public interface IAgent
{
    AgentDescriptor Descriptor { get; }

    bool CanHandle(AgentRequest request);

    IAsyncEnumerable<string> ExecuteAsync(
        AgentRequest request,
        CancellationToken cancellationToken = default);
}

public sealed class AgentRegistry
{
    private readonly Dictionary<string, IAgent> _agents = new(StringComparer.OrdinalIgnoreCase);

    public void Register(IAgent agent)
    {
        ArgumentNullException.ThrowIfNull(agent);
        var id = agent.Descriptor.Id?.Trim();

        if (string.IsNullOrWhiteSpace(id))
            throw new ArgumentException("An agent must have a non-empty identifier.", nameof(agent));

        if (!_agents.TryAdd(id, agent))
            throw new InvalidOperationException($"An agent with identifier '{id}' is already registered.");
    }

    public IAgent Resolve(AgentRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (string.IsNullOrWhiteSpace(request.Input))
            throw new ArgumentException("An agent request must include user input.", nameof(request));

        if (!string.IsNullOrWhiteSpace(request.PreferredAgentId))
        {
            if (!_agents.TryGetValue(request.PreferredAgentId, out var preferred))
                throw new InvalidOperationException($"The requested agent '{request.PreferredAgentId}' is not registered.");

            if (!preferred.CanHandle(request))
                throw new InvalidOperationException($"The requested agent '{request.PreferredAgentId}' cannot handle this request.");

            return preferred;
        }

        return _agents.Values.FirstOrDefault(agent => agent.CanHandle(request))
            ?? throw new InvalidOperationException("No registered agent can handle this request.");
    }
}

public sealed class AgentOrchestrator(AgentRegistry registry)
{
    public IAsyncEnumerable<string> StreamAsync(
        AgentRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(registry);
        var agent = registry.Resolve(request);
        return agent.ExecuteAsync(request, cancellationToken);
    }
}
