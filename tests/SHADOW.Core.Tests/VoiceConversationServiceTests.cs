using SHADOW.Core;
using Xunit;

namespace SHADOW.Core.Tests;

public sealed class VoiceConversationServiceTests
{
    [Fact]
    public async Task ProcessesSpeechThroughTranscriptionChatAndSynthesis()
    {
        var calls = new List<string>();
        var voice = new FakeVoiceClient(calls);
        var chat = new FakeChatClient(calls);
        var service = new VoiceConversationService(voice, chat);
        using var audio = new MemoryStream([4, 5, 6]);
        var history = new[] { new ChatMessage("assistant", "Welcome") };

        var result = await service.ProcessAsync(
            audio, "recording.wav", "audio/wav",
            VoiceOptions(), ChatOptions(), history);

        Assert.Equal("السلام علیکم", result.Transcript);
        Assert.Equal("وعلیکم السلام", result.Response.Content);
        Assert.Equal(new byte[] { 9, 8, 7 }, result.SpeechAudio);
        Assert.Equal(new[] { "transcribe", "chat", "synthesize" }, calls);
        Assert.Equal(new[]
        {
            new ChatMessage("assistant", "Welcome"),
            new ChatMessage("user", "السلام علیکم")
        }, chat.LastRequest!.Messages);
    }

    [Fact]
    public async Task DoesNotCallChatOrSynthesisWhenTranscriptionIsEmpty()
    {
        var calls = new List<string>();
        var service = new VoiceConversationService(
            new FakeVoiceClient(calls, transcript: " "),
            new FakeChatClient(calls));
        using var audio = new MemoryStream([1]);

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.ProcessAsync(
                audio, "recording.wav", "audio/wav",
                VoiceOptions(), ChatOptions(), []));

        Assert.Equal(new[] { "transcribe" }, calls);
    }

    [Fact]
    public async Task HonorsCancellationBeforeStartingTheVoicePipeline()
    {
        var calls = new List<string>();
        var service = new VoiceConversationService(
            new FakeVoiceClient(calls),
            new FakeChatClient(calls));
        using var audio = new MemoryStream([1]);
        using var cancellation = new CancellationTokenSource();
        await cancellation.CancelAsync();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            service.ProcessAsync(
                audio, "recording.wav", "audio/wav",
                VoiceOptions(), ChatOptions(), [], cancellation.Token));

        Assert.Empty(calls);
    }

    private static VoiceProviderOptions VoiceOptions() =>
        new("https://voice.example.com/v1", "transcribe", "speech", "voice", "key");

    private static ChatProviderOptions ChatOptions() =>
        new("https://chat.example.com/v1", "chat-model", "key");

    private sealed class FakeVoiceClient(
        List<string> calls,
        string transcript = "السلام علیکم") : IVoiceClient
    {
        public Task<string> TranscribeAsync(
            Stream audio, string fileName, string contentType,
            VoiceProviderOptions options, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            calls.Add("transcribe");
            return Task.FromResult(transcript);
        }

        public Task<byte[]> SynthesizeAsync(
            string text, VoiceProviderOptions options, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            calls.Add("synthesize");
            return Task.FromResult(new byte[] { 9, 8, 7 });
        }
    }

    private sealed class FakeChatClient(List<string> calls) : IChatClient
    {
        public ChatRequest? LastRequest { get; private set; }

        public Task<ChatResponse> SendAsync(
            ChatRequest request, ChatProviderOptions options,
            CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            calls.Add("chat");
            LastRequest = request;
            return Task.FromResult(new ChatResponse("وعلیکم السلام", "chat-model"));
        }

        public async IAsyncEnumerable<string> StreamAsync(
            ChatRequest request, ChatProviderOptions options,
            [System.Runtime.CompilerServices.EnumeratorCancellation]
            CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            yield return (await SendAsync(request, options, cancellationToken)).Content;
        }
    }
}
