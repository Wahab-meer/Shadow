namespace SHADOW.Core;

public sealed record VoiceConversationResult(
    string Transcript,
    ChatResponse Response,
    byte[] SpeechAudio);

public sealed class VoiceConversationService(
    IVoiceClient voiceClient,
    IChatClient chatClient)
{
    public async Task<VoiceConversationResult> ProcessAsync(
        Stream audio,
        string fileName,
        string contentType,
        VoiceProviderOptions voiceOptions,
        ChatProviderOptions chatOptions,
        IReadOnlyList<ChatMessage> conversationHistory,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(voiceClient);
        ArgumentNullException.ThrowIfNull(chatClient);
        ArgumentNullException.ThrowIfNull(conversationHistory);
        ArgumentNullException.ThrowIfNull(voiceOptions);
        ArgumentNullException.ThrowIfNull(chatOptions);

        var transcript = await voiceClient.TranscribeAsync(
            audio, fileName, contentType, voiceOptions, cancellationToken);
        if (string.IsNullOrWhiteSpace(transcript))
            throw new InvalidOperationException("Speech recognition returned an empty transcript.");

        var messages = conversationHistory
            .Append(new ChatMessage("user", transcript))
            .ToArray();

        var response = await chatClient.SendAsync(
            new ChatRequest(chatOptions.Model, messages),
            chatOptions,
            cancellationToken);
        if (string.IsNullOrWhiteSpace(response.Content))
            throw new InvalidOperationException("The chat provider returned an empty response.");

        var speech = await voiceClient.SynthesizeAsync(
            response.Content, voiceOptions, cancellationToken);

        return new VoiceConversationResult(transcript, response, speech);
    }
}
