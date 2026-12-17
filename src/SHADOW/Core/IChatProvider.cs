namespace SHADOW.Core;

/// <summary>Provider-neutral streaming contract for online or local chat runtimes.</summary>
public interface IChatProvider
{
    IAsyncEnumerable<string> StreamReplyAsync(
        IReadOnlyList<ChatMessage> conversation,
        CancellationToken cancellationToken = default);
}
