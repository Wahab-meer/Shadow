namespace SHADOW.Core;

public sealed record VoiceProviderOptions(
    string BaseUrl,
    string TranscriptionModel,
    string SpeechModel,
    string Voice,
    string ApiKey)
{
    public Uri GetAudioTranscriptionsUri() => BuildEndpoint("audio/transcriptions");

    public Uri GetAudioSpeechUri() => BuildEndpoint("audio/speech");

    private Uri BuildEndpoint(string relativePath)
    {
        if (!Uri.TryCreate(BaseUrl.TrimEnd('/') + "/", UriKind.Absolute, out var baseUri))
            throw new ArgumentException("The provider URL must be an absolute URL.", nameof(BaseUrl));

        if (baseUri.Scheme != Uri.UriSchemeHttps &&
            !(baseUri.Scheme == Uri.UriSchemeHttp &&
              (baseUri.Host.Equals("localhost", StringComparison.OrdinalIgnoreCase) ||
               baseUri.Host.Equals("127.0.0.1", StringComparison.OrdinalIgnoreCase))))
            throw new ArgumentException("Provider URLs must use HTTPS. HTTP is allowed only for localhost.", nameof(BaseUrl));

        if (string.IsNullOrWhiteSpace(ApiKey))
            throw new ArgumentException("An API key is required.", nameof(ApiKey));

        if (string.IsNullOrWhiteSpace(TranscriptionModel))
            throw new ArgumentException("A transcription model is required.", nameof(TranscriptionModel));

        if (string.IsNullOrWhiteSpace(SpeechModel))
            throw new ArgumentException("A speech model is required.", nameof(SpeechModel));

        if (string.IsNullOrWhiteSpace(Voice))
            throw new ArgumentException("A speech voice is required.", nameof(Voice));

        return new Uri(baseUri, relativePath);
    }
}

public interface IVoiceClient
{
    Task<string> TranscribeAsync(
        Stream audio,
        string fileName,
        string contentType,
        VoiceProviderOptions options,
        CancellationToken cancellationToken = default);

    Task<byte[]> SynthesizeAsync(
        string text,
        VoiceProviderOptions options,
        CancellationToken cancellationToken = default);
}
