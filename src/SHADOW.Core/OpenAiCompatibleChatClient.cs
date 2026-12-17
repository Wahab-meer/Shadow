using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Runtime.CompilerServices;
using System.Text;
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
        var content = new StringBuilder();
        await foreach (var token in StreamAsync(request, options, cancellationToken))
            content.Append(token);

        if (content.Length == 0)
            throw new InvalidOperationException("The AI provider returned an empty message.");

        return new ChatResponse(content.ToString(), request.Model);
    }

    public async IAsyncEnumerable<string> StreamAsync(
        ChatRequest request,
        ChatProviderOptions options,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentNullException.ThrowIfNull(options);

        if (request.Messages.Count == 0)
            throw new ArgumentException("At least one chat message is required.", nameof(request));

        var endpoint = options.GetChatCompletionsUri();
        using var message = new HttpRequestMessage(HttpMethod.Post, endpoint);
        message.Headers.Authorization = new AuthenticationHeaderValue("Bearer", options.ApiKey);
        message.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("text/event-stream"));
        var payload = new Dictionary<string, object?>
        {
            ["model"] = string.IsNullOrWhiteSpace(request.Model) ? options.Model : request.Model,
            ["messages"] = request.Messages.Select(item => new { role = item.Role, content = item.Content }),
            ["stream"] = true
        };
        if (request.Temperature is double temperature)
            payload["temperature"] = temperature;

        message.Content = JsonContent.Create(payload, options: JsonOptions);

        using var response = await httpClient.SendAsync(
            message,
            HttpCompletionOption.ResponseHeadersRead,
            cancellationToken);
        response.EnsureSuccessStatusCode();

        await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
        using var reader = new StreamReader(stream);

        while (await reader.ReadLineAsync(cancellationToken) is { } line)
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (!line.StartsWith("data:", StringComparison.Ordinal))
                continue;

            var data = line[5..].Trim();
            if (data.Length == 0)
                continue;
            if (data == "[DONE]")
                yield break;

            using var document = JsonDocument.Parse(data);
            var root = document.RootElement;
            if (!root.TryGetProperty("choices", out var choices) ||
                choices.GetArrayLength() == 0)
                continue;

            var delta = choices[0].GetProperty("delta");
            if (!delta.TryGetProperty("content", out var tokenElement) ||
                tokenElement.ValueKind != JsonValueKind.String)
                continue;

            var token = tokenElement.GetString();
            if (!string.IsNullOrEmpty(token))
                yield return token;
        }
    }
}
