namespace SHADOW.Core;

public sealed record ChatMessage(string Role, string Content);

public sealed record ChatRequest(
    string Model,
    IReadOnlyList<ChatMessage> Messages,
    double? Temperature = null);

public sealed record ChatResponse(string Content, string Model);

public sealed record ChatProviderOptions(
    string BaseUrl,
    string Model,
    string ApiKey)
{
    public Uri GetChatCompletionsUri()
    {
        if (!Uri.TryCreate(BaseUrl.TrimEnd('/') + "/", UriKind.Absolute, out var baseUri))
            throw new ArgumentException("The provider URL must be an absolute URL.", nameof(BaseUrl));

        if (baseUri.Scheme != Uri.UriSchemeHttps &&
            !(baseUri.Scheme == Uri.UriSchemeHttp &&
              (baseUri.Host.Equals("localhost", StringComparison.OrdinalIgnoreCase) ||
               baseUri.Host.Equals("127.0.0.1", StringComparison.OrdinalIgnoreCase))))
            throw new ArgumentException("Provider URLs must use HTTPS. HTTP is allowed only for localhost.", nameof(BaseUrl));

        if (string.IsNullOrWhiteSpace(Model))
            throw new ArgumentException("A model name is required.", nameof(Model));

        if (string.IsNullOrWhiteSpace(ApiKey))
            throw new ArgumentException("An API key is required.", nameof(ApiKey));

        return new Uri(baseUri, "chat/completions");
    }
}
