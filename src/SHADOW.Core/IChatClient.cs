namespace SHADOW.Core;

public interface IChatClient
{
    Task<ChatResponse> SendAsync(
        ChatRequest request,
        ChatProviderOptions options,
        CancellationToken cancellationToken = default);

    IAsyncEnumerable<string> StreamAsync(
        ChatRequest request,
        ChatProviderOptions options,
        CancellationToken cancellationToken = default);
}
