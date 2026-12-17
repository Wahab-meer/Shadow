using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace SHADOW.Core;

public sealed class OpenAiCompatibleVoiceClient(HttpClient httpClient) : IVoiceClient
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public async Task<string> TranscribeAsync(
        Stream audio,
        string fileName,
        string contentType,
        VoiceProviderOptions options,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(audio);
        ArgumentNullException.ThrowIfNull(options);

        if (!audio.CanRead)
            throw new ArgumentException("The audio stream must be readable.", nameof(audio));
        if (string.IsNullOrWhiteSpace(fileName) ||
            fileName.Contains('\r') || fileName.Contains('\n'))
            throw new ArgumentException("A valid audio file name is required.", nameof(fileName));
        if (!MediaTypeHeaderValue.TryParse(contentType, out var mediaType) || mediaType is null)
            throw new ArgumentException("A valid audio content type is required.", nameof(contentType));

        // Copy the caller-owned stream so disposing the HTTP request never disposes
        // a stream that belongs to the caller (for example, a microphone recording buffer).
        using var audioBuffer = new MemoryStream();
        await audio.CopyToAsync(audioBuffer, cancellationToken);

        using var form = new MultipartFormDataContent();
        using var audioContent = new ByteArrayContent(audioBuffer.ToArray());
        audioContent.Headers.ContentType = mediaType;
        form.Add(audioContent, "file", Path.GetFileName(fileName));
        form.Add(new StringContent(options.TranscriptionModel), "model");

        using var request = new HttpRequestMessage(HttpMethod.Post, options.GetAudioTranscriptionsUri())
        {
            Content = form
        };
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", options.ApiKey);

        using var response = await httpClient.SendAsync(
            request,
            HttpCompletionOption.ResponseHeadersRead,
            cancellationToken);
        response.EnsureSuccessStatusCode();

        await using var responseStream = await response.Content.ReadAsStreamAsync(cancellationToken);
        using var payload = await JsonDocument.ParseAsync(responseStream, cancellationToken: cancellationToken);
        if (!payload.RootElement.TryGetProperty("text", out var textElement) ||
            textElement.ValueKind != JsonValueKind.String ||
            string.IsNullOrWhiteSpace(textElement.GetString()))
            throw new InvalidOperationException("The speech provider returned no transcription text.");

        return textElement.GetString()!;
    }

    public async Task<byte[]> SynthesizeAsync(
        string text,
        VoiceProviderOptions options,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(options);
        if (string.IsNullOrWhiteSpace(text))
            throw new ArgumentException("Text to synthesize is required.", nameof(text));

        using var request = new HttpRequestMessage(HttpMethod.Post, options.GetAudioSpeechUri())
        {
            Content = JsonContent.Create(new
            {
                model = options.SpeechModel,
                voice = options.Voice,
                input = text,
                response_format = "wav"
            }, options: JsonOptions)
        };
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", options.ApiKey);

        using var response = await httpClient.SendAsync(
            request,
            HttpCompletionOption.ResponseHeadersRead,
            cancellationToken);
        response.EnsureSuccessStatusCode();

        var audio = await response.Content.ReadAsByteArrayAsync(cancellationToken);
        if (audio.Length == 0)
            throw new InvalidOperationException("The speech provider returned an empty audio response.");

        return audio;
    }
}
