namespace SHADOW.Core;

/// <summary>Runtime-only configuration. Never commit API keys or user secrets.</summary>
public sealed record ChatProviderOptions
{
    public required Uri BaseUri { get; init; }
    public required string Model { get; init; }
    public required string ApiKey { get; init; }

    public void Validate()
    {
        if (!BaseUri.IsAbsoluteUri ||
            (BaseUri.Scheme != Uri.UriSchemeHttps &&
             !(BaseUri.Scheme == Uri.UriSchemeHttp && BaseUri.IsLoopback)))
            throw new ArgumentException("Use HTTPS, or HTTP only for a local loopback model endpoint.", nameof(BaseUri));

        if (string.IsNullOrWhiteSpace(Model))
            throw new ArgumentException("A model name is required.", nameof(Model));

        if (string.IsNullOrWhiteSpace(ApiKey))
            throw new ArgumentException("An API key is required. Local providers may use a placeholder key if their server ignores it.", nameof(ApiKey));
    }
}
