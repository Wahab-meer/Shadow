using System.Net;
using System.Text;
using System.Text.Json;
using SHADOW.Core;
using Xunit;

namespace SHADOW.Core.Tests;

public sealed class OpenAiCompatibleVoiceClientTests
{
    [Fact]
    public async Task TranscribesAudioUsingMultipartRequest()
    {
        var handler = new StubHandler(async (request, _) =>
        {
            Assert.Equal(HttpMethod.Post, request.Method);
            Assert.Equal("Bearer voice-key", request.Headers.Authorization?.ToString());
            Assert.Equal("https://api.example.com/v1/audio/transcriptions", request.RequestUri?.ToString());

            var multipart = Assert.IsType<MultipartFormDataContent>(request.Content);
            var parts = multipart.ToArray();
            var modelPart = Assert.Single(parts.Where(part =>
                part.Headers.ContentDisposition?.Name?.Trim('"') == "model"));
            Assert.Equal("transcription-model", await modelPart.ReadAsStringAsync());

            var filePart = Assert.Single(parts.Where(part =>
                part.Headers.ContentDisposition?.Name?.Trim('"') == "file"));
            Assert.Equal("sample.wav", filePart.Headers.ContentDisposition?.FileName?.Trim('"'));
            Assert.Equal("audio/wav", filePart.Headers.ContentType?.MediaType);
            Assert.Equal(new byte[] { 1, 2, 3, 4 }, await filePart.ReadAsByteArrayAsync());

            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("{\"text\":\"السلام علیکم\"}", Encoding.UTF8, "application/json")
            };
        });
        using var http = new HttpClient(handler);
        var client = new OpenAiCompatibleVoiceClient(http);
        using var audio = new MemoryStream([1, 2, 3, 4]);

        var text = await client.TranscribeAsync(
            audio, "sample.wav", "audio/wav", Options());

        Assert.Equal("السلام علیکم", text);
        Assert.True(audio.CanRead, "The caller-owned recording stream must remain open.");
    }

    [Fact]
    public async Task SynthesizesSpeechAndReturnsAudioBytes()
    {
        var expectedAudio = new byte[] { 82, 73, 70, 70, 1, 2, 3, 4 };
        var handler = new StubHandler(async (request, _) =>
        {
            Assert.Equal(HttpMethod.Post, request.Method);
            Assert.Equal("https://api.example.com/v1/audio/speech", request.RequestUri?.ToString());
            Assert.Equal("Bearer voice-key", request.Headers.Authorization?.ToString());

            using var payload = JsonDocument.Parse(await request.Content!.ReadAsStringAsync());
            Assert.Equal("speech-model", payload.RootElement.GetProperty("model").GetString());
            Assert.Equal("alloy", payload.RootElement.GetProperty("voice").GetString());
            Assert.Equal("Hello", payload.RootElement.GetProperty("input").GetString());
            Assert.Equal("wav", payload.RootElement.GetProperty("response_format").GetString());

            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new ByteArrayContent(expectedAudio)
            };
        });
        using var http = new HttpClient(handler);
        var client = new OpenAiCompatibleVoiceClient(http);

        var audio = await client.SynthesizeAsync("Hello", Options());

        Assert.Equal(expectedAudio, audio);
    }

    [Fact]
    public async Task RejectsInsecureRemoteVoiceProviderUrl()
    {
        var options = Options() with { BaseUrl = "http://example.com/v1" };
        using var http = new HttpClient(new StubHandler((_, _) =>
            Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK))));
        var client = new OpenAiCompatibleVoiceClient(http);

        await Assert.ThrowsAsync<ArgumentException>(() =>
            client.SynthesizeAsync("Hello", options));
    }

    private static VoiceProviderOptions Options() =>
        new("https://api.example.com/v1", "transcription-model", "speech-model", "alloy", "voice-key");

    private sealed class StubHandler(
        Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> handler) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken) => handler(request, cancellationToken);
    }
}
