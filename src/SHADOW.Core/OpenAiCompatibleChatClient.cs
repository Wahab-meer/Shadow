using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace SHADOW.Core;

public sealed class OpenAiCompatibleChatClient(HttpClient httpClient) : IChatClient
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public async Task<ChatResponse> SendAsync(
        ChatRequest request,
        ChatProviderOptions options,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentNullException.ThrowIfNull(options);

        if (request.Messages.Count == 0)
            throw new ArgumentException("At least one chat message is required.", nameof(request));

        var endpoint = options.GetChatCompletionsUri();
        using var message = new HttpRequestMessage(HttpMethod.Post, endpoint);
        message.Headers.Authorization = new AuthenticationHeaderValue("Bearer", options.ApiKey);
        message.Content = JsonContent.Create(new
        {
            model = string.IsNullOrWhiteSpace(request.Model) ? options.Model : request.Model,
            messages = request.Messages.Select(item => new { role = item.Role, content = item.Content }),
            temperature = request.Temperature
        }, options: JsonOptions);

        using var response = await httpClient.SendAsync(
            message,
            HttpCompletionOption.ResponseHeadersRead,
            cancellationToken);

        response.EnsureSuccessStatusCode();

        await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
        using var document = await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken);

        var root = document.RootElement;
        var content = root.GetProperty("choices")[0]
            .GetProperty("message")
            .GetProperty("content")
            .GetString();

        if (string.IsNullOrWhiteSpace(content))
            throw new InvalidOperationException("The AI provider returned an empty message.");

        var model = root.TryGetProperty("model", out var modelElement)
            ? modelElement.GetString() ?? request.Model
            : request.Model;

        return new ChatResponse(content, model);
    }
}
