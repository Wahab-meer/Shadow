using System.Runtime.CompilerServices;
using System.Text;

namespace SHADOW.Core;

/// <summary>
/// Serializes turns for one conversation and retains completed messages in memory.
/// Persistence and UI concerns deliberately remain outside this core service.
/// </summary>
public sealed class ConversationSession
{
    private readonly IChatProvider _provider;
    private readonly List<ChatMessage> _messages = new();
    private readonly SemaphoreSlim _turnGate = new(1, 1);
    private readonly object _sync = new();

    public ConversationSession(IChatProvider provider)
    {
        _provider = provider ?? throw new ArgumentNullException(nameof(provider));
    }

    public IReadOnlyList<ChatMessage> GetHistory()
    {
        lock (_sync)
            return _messages.ToArray();
    }

    public async IAsyncEnumerable<string> SendAsync(
        string userText,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(userText))
            throw new ArgumentException("A user message is required.", nameof(userText));

        await _turnGate.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            ChatMessage userMessage = ChatMessage.Create("user", userText);
            ChatMessage[] requestHistory;
            lock (_sync)
            {
                _messages.Add(userMessage);
                requestHistory = _messages.ToArray();
            }

            var answer = new StringBuilder();
            await foreach (var delta in _provider
                .StreamReplyAsync(requestHistory, cancellationToken)
                .WithCancellation(cancellationToken)
                .ConfigureAwait(false))
            {
                if (string.IsNullOrEmpty(delta))
                    continue;

                answer.Append(delta);
                yield return delta;
            }

            if (answer.Length > 0)
            {
                lock (_sync)
                    _messages.Add(ChatMessage.Create("assistant", answer.ToString()));
            }
        }
        finally
        {
            _turnGate.Release();
        }
    }
}
